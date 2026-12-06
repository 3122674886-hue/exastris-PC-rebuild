"""P2 / M1 - build the identity + provenance + dedup database.

Inputs (all already on disk):
  out/p2/scan/shard_*.jsonl          per-bundle Unity identities (p2_scan.py)
  out/assets/{hot,apk}/**            extracted files, named <name>_<pathID>.<ext>
  raw/files/Download/files_list.json hot-update manifest (19,500 .ab md5s)
  out/catalog.json                   bundle list + bundle-level dependencies

Output:
  out/p2/exastris.sqlite             tables: bundle, object, asset, dep, cab, file
  out/p2/bundles.jsonl               flat bundle index (for humans)
  out/p2/assets.jsonl                container assets with derived GUIDs
  out/p2/report.txt                  numbers for the handover doc

GUID scheme (documented, deterministic):
  asset  : md5("exastris:asset:" + asset_path.lower())        -> 32 hex
  object : md5("exastris:obj:" + bundle + ":" + str(path_id)) -> 32 hex
The bundle itself never carries Unity GUIDs (FileIdentifier.guid is 16 zero
bytes in every sampled serialized file), so a derived, stable GUID is the only
option; the mapping table is the deliverable, not the numbers.
"""
import sys, os, json, sqlite3, hashlib, time, re, argparse

ROOT = r'D:\Desktop\ExAstris'
P2 = os.path.join(ROOT, 'out', 'p2')
SCAN = os.path.join(P2, 'scan')
DB = os.path.join(P2, 'exastris.sqlite')
ASSETS = os.path.join(ROOT, 'out', 'assets')
MANIFEST = os.path.join(ROOT, 'raw', 'files', 'Download', 'files_list.json')
PID_RE = re.compile(r'_(-?\d+)$')


def guid_asset(path):
    return hashlib.md5(('exastris:asset:' + path.lower()).encode('utf-8')).hexdigest()


def guid_object(bundle, pid):
    return hashlib.md5(('exastris:obj:' + bundle + ':' + str(pid)).encode('utf-8')).hexdigest()


def db_open():
    con = sqlite3.connect(DB)
    con.execute('PRAGMA journal_mode=WAL')
    con.execute('PRAGMA synchronous=OFF')
    con.execute('PRAGMA cache_size=-400000')
    con.execute('PRAGMA temp_store=MEMORY')
    con.executescript('''
    CREATE TABLE IF NOT EXISTS bundle(
      path TEXT PRIMARY KEY, src TEXT, size INTEGER, cabs TEXT,
      nobj INTEGER, ncont INTEGER, next INTEGER, ok INTEGER, err TEXT,
      md5 TEXT, msize INTEGER);
    CREATE TABLE IF NOT EXISTS object(
      bundle TEXT, path_id INTEGER, class_id INTEGER, class_name TEXT,
      PRIMARY KEY(bundle, path_id)) WITHOUT ROWID;
    CREATE TABLE IF NOT EXISTS asset(
      asset_path TEXT, guid TEXT, bundle TEXT, path_id INTEGER,
      class_id INTEGER, class_name TEXT, file TEXT,
      PRIMARY KEY(asset_path, bundle)) WITHOUT ROWID;
    CREATE TABLE IF NOT EXISTS dep(
      bundle TEXT, dep_cab TEXT, dep_bundle TEXT, PRIMARY KEY(bundle, dep_cab)) WITHOUT ROWID;
    CREATE TABLE IF NOT EXISTS cab(cab TEXT PRIMARY KEY, bundle TEXT) WITHOUT ROWID;
    CREATE TABLE IF NOT EXISTS file(
      path TEXT PRIMARY KEY, bundle TEXT, path_id INTEGER, ext TEXT, size INTEGER,
      md5 TEXT, dup_of TEXT) WITHOUT ROWID;
    CREATE INDEX IF NOT EXISTS file_bundle_pid ON file(bundle, path_id);
    CREATE INDEX IF NOT EXISTS file_size ON file(size);
    CREATE INDEX IF NOT EXISTS file_md5 ON file(md5);
    ''')
    return con


def load_manifest():
    d = json.load(open(MANIFEST, encoding='utf-8'))
    m = {}
    for x in d['fileDatas']:
        n = x['fileName']
        if n.startswith('ab/'):
            m[n[3:]] = (x['md5'], x['size'])
    return m, d.get('versionId'), d.get('time')


def step_scan(con):
    shards = sorted(f for f in os.listdir(SCAN) if f.endswith('.jsonl'))
    if not shards:
        print('no scan shards in', SCAN)
        return
    man, ver, ts = load_manifest()
    print(f'manifest: {len(man)} bundles, version {ver} ({ts})')
    t0 = time.time()
    rows, cabs, deps = [], [], []
    n_ok = n_bad = 0
    for sh in shards:
        with open(os.path.join(SCAN, sh), encoding='utf-8') as f:
            for line in f:
                r = json.loads(line)
                b = r['b']
                md5, msize = man.get(b, ('', 0))
                ok = r.get('ok', 0)
                n_ok += ok
                n_bad += (1 - ok)
                c = r.get('cabs') or []
                for cab in c:
                    if cab and not cab.endswith('.resS'):
                        cabs.append((cab, b))
                rows.append((b, r['src'], r.get('size', 0), json.dumps(c, ensure_ascii=False),
                             len(r.get('objs') or []), len(r.get('cont') or []),
                             len(r.get('ext') or []), ok, r.get('err', ''), md5, msize))
                objs = r.get('objs') or []
                con.executemany('INSERT OR REPLACE INTO object VALUES (?,?,?,?)',
                                [(b, pid, cid, cn) for pid, cid, cn in objs])
                cn_of = {pid: cn for pid, cid, cn in objs}
                cont = [(ap, guid_asset(ap), b, pid, cid, cn_of.get(pid, ''), None)
                        for ap, pid, cid in (r.get('cont') or [])]
                con.executemany('INSERT OR REPLACE INTO asset VALUES (?,?,?,?,?,?,?)', cont)
                deps.extend((b, e) for e in (r.get('ext') or []))
        con.commit()
        print(f'  scanned {sh} rows={len(rows)}', flush=True)
    con.executemany('INSERT OR REPLACE INTO bundle VALUES (?,?,?,?,?,?,?,?,?,?,?)', rows)
    con.executemany('INSERT OR REPLACE INTO cab VALUES (?,?)', cabs)
    con.executemany('INSERT OR REPLACE INTO dep VALUES (?,?,NULL)', deps)
    con.execute('UPDATE dep SET dep_bundle=(SELECT bundle FROM cab WHERE cab.cab=dep.dep_cab)')
    con.commit()
    print(f'scan rows {len(rows)} ok={n_ok} bad={n_bad} in {time.time()-t0:.0f}s')
    print('deps resolved:', con.execute('SELECT COUNT(*) FROM dep WHERE dep_bundle IS NOT NULL').fetchone()[0],
          '/', con.execute('SELECT COUNT(*) FROM dep').fetchone()[0])


def step_files(con):
    """Walk the extracted tree; map every file to (bundle, pathID)."""
    t0 = time.time()
    base_map = {p.lower(): p for (p,) in con.execute('SELECT path FROM bundle')}
    print('bundles in db', len(base_map))
    batch = []
    n = 0
    for src in ('hot', 'apk'):
        root = os.path.join(ASSETS, src)
        if not os.path.isdir(root):
            continue
        for dp, dn, fn in os.walk(root):
            rel = os.path.relpath(dp, root).replace(os.sep, '/')
            if rel == '.':
                rel = ''
            b = base_map.get((rel + '.ab').lower()) or base_map.get(rel.lower())
            for f in fn:
                if f.startswith('.'):
                    continue
                stem, ext = os.path.splitext(f)
                m = PID_RE.search(stem)
                pid = int(m.group(1)) if m else None
                fp = os.path.join(dp, f)
                try:
                    sz = os.path.getsize(fp)
                except OSError:
                    continue
                batch.append((src + '/' + rel + '/' + f if rel else src + '/' + f, b, pid,
                              ext.lower().lstrip('.'), sz, None, None))
                n += 1
                if len(batch) >= 50000:
                    con.executemany('INSERT OR REPLACE INTO file VALUES (?,?,?,?,?,?,?)', batch)
                    batch.clear()
                    print(f'  files {n} {n/(time.time()-t0):.0f}/s', flush=True)
    if batch:
        con.executemany('INSERT OR REPLACE INTO file VALUES (?,?,?,?,?,?,?)', batch)
    con.commit()
    print(f'files {n} in {time.time()-t0:.0f}s')
    print('unlinked', con.execute('SELECT COUNT(*) FROM file WHERE bundle IS NULL').fetchone()[0])


def step_link(con):
    t0 = time.time()
    con.execute('''UPDATE asset SET file=(SELECT f.path FROM file f
                   WHERE f.bundle=asset.bundle AND f.path_id=asset.path_id LIMIT 1)''')
    con.commit()
    got = con.execute('SELECT COUNT(*) FROM asset WHERE file IS NOT NULL').fetchone()[0]
    tot = con.execute('SELECT COUNT(*) FROM asset').fetchone()[0]
    print(f'asset files linked {got}/{tot} in {time.time()-t0:.0f}s')


def _md5_file(args):
    fp, rel = args
    try:
        h = hashlib.md5()
        with open(fp, 'rb') as f:
            while True:
                b = f.read(1 << 20)
                if not b:
                    break
                h.update(b)
        return (h.hexdigest(), rel)
    except OSError:
        return (None, rel)


def step_hash(con, limit=0, threads=24):
    """Content hash for size groups that actually collide.

    Single-threaded this runs at ~500 files/s on this box because every open
    pays a Defender/metadata latency; 24 threads get ~10k/s, which is what
    makes a 1.37M-file pass practical.
    """
    from concurrent.futures import ThreadPoolExecutor
    t0 = time.time()
    sizes = [r[0] for r in con.execute(
        'SELECT size, COUNT(*) c FROM file GROUP BY size HAVING c>1 ORDER BY c DESC')]
    tot = sum(con.execute('SELECT COUNT(*) FROM file WHERE size=? AND md5 IS NULL', (s,)).fetchone()[0]
              for s in sizes[:50])
    print('size groups with duplicates:', len(sizes), '(first 50 groups hold', tot, 'files)', flush=True)
    done = 0
    for sz in sizes:
        rows = [r[0] for r in con.execute('SELECT path FROM file WHERE size=? AND md5 IS NULL', (sz,))]
        if not rows:
            continue
        jobs = [(os.path.join(ASSETS, p.replace('/', os.sep)), p) for p in rows]
        with ThreadPoolExecutor(max_workers=threads) as ex:
            buf = []
            for md5, rel in ex.map(_md5_file, jobs, chunksize=64):
                if md5:
                    buf.append((md5, rel))
                if len(buf) >= 50000:
                    con.executemany('UPDATE file SET md5=? WHERE path=?', buf)
                    con.commit()
                    buf.clear()
            if buf:
                con.executemany('UPDATE file SET md5=? WHERE path=?', buf)
        con.commit()
        done += len(rows)
        el = time.time() - t0
        print(f'  hashed {done} files, group size={sz}, {done/max(el,0.01):.0f} f/s', flush=True)
        if limit and done >= limit:
            break
    con.execute('''UPDATE file SET dup_of=(
        SELECT f2.path FROM file f2 WHERE f2.md5=file.md5 AND f2.md5 IS NOT NULL
        ORDER BY LENGTH(f2.path), f2.path LIMIT 1)
        WHERE md5 IS NOT NULL''')
    con.commit()
    print('hash pass done', done, 'files in', round(time.time() - t0), 's')


def step_report(con):
    def q1(sql, *a):
        return con.execute(sql, a).fetchone()
    nb = q1('SELECT COUNT(*) FROM bundle')[0]
    nok = q1('SELECT COUNT(*) FROM bundle WHERE ok=1')[0]
    nobj = q1('SELECT COUNT(*) FROM object')[0]
    nasset = q1('SELECT COUNT(*) FROM asset')[0]
    nuniq = q1('SELECT COUNT(DISTINCT asset_path) FROM asset')[0]
    nfile = q1('SELECT COUNT(*) FROM file')[0]
    nlinked = q1('SELECT COUNT(*) FROM file WHERE bundle IS NOT NULL')[0]
    dup = q1('SELECT COUNT(*) FROM file WHERE dup_of IS NOT NULL AND dup_of<>path')[0]
    dupsz = q1('SELECT COALESCE(SUM(size),0) FROM file WHERE dup_of IS NOT NULL AND dup_of<>path')[0]
    mism = q1('SELECT COUNT(*) FROM bundle WHERE md5<>"" AND msize>0 AND size<>msize')[0]
    types = con.execute('SELECT class_name, COUNT(*) c FROM object GROUP BY class_name ORDER BY c DESC LIMIT 20').fetchall()
    asrc = dict(con.execute('SELECT src, COUNT(*) FROM bundle GROUP BY src').fetchall())
    nman = q1('SELECT COUNT(*) FROM bundle WHERE md5<>?', '')[0]
    ndeps = q1('SELECT COUNT(DISTINCT bundle) FROM dep')[0]
    ndep_ok = q1('SELECT COUNT(*) FROM dep WHERE dep_bundle IS NOT NULL')[0]
    out = [
        f'bundles          {nb} (parsed ok {nok}), by source {asrc}',
        f'  manifest md5   {nman}, size mismatch {mism}',
        f'  with externals {ndeps}, resolved {ndep_ok}',
        f'objects          {nobj}',
        f'container assets {nasset} ({nuniq} distinct paths)',
        f'files            {nfile} (linked {nlinked}, {100*nlinked/max(nfile,1):.1f}%)',
        f'duplicate files  {dup}, reclaimable {dupsz/1048576:.1f} MB',
        'top classes      ' + ', '.join(f'{t}:{c}' for t, c in types),
    ]
    txt = '\n'.join(out)
    print(txt)
    open(os.path.join(P2, 'report.txt'), 'w', encoding='utf-8').write(txt + '\n')


def step_export(con):
    import gzip
    with open(os.path.join(P2, 'bundles.jsonl'), 'w', encoding='utf-8') as f:
        for r in con.execute('SELECT path,src,size,md5,nobj,ncont,next,ok FROM bundle ORDER BY path'):
            f.write(json.dumps({'bundle': r[0], 'src': r[1], 'size': r[2], 'md5': r[3],
                                'objects': r[4], 'container': r[5], 'external': r[6], 'ok': r[7]},
                               ensure_ascii=False) + '\n')
    with open(os.path.join(P2, 'assets.jsonl'), 'w', encoding='utf-8') as f:
        for r in con.execute('SELECT asset_path,guid,bundle,path_id,class_name,file FROM asset ORDER BY asset_path'):
            f.write(json.dumps({'asset': r[0], 'guid': r[1], 'bundle': r[2], 'path_id': r[3],
                                'class': r[4], 'file': r[5]}, ensure_ascii=False) + '\n')
    # portable provenance list: one TSV line per extracted file
    n = 0
    with gzip.open(os.path.join(P2, 'files.tsv.gz'), 'wt', encoding='utf-8') as f:
        f.write('path\tbundle\tsource\tpath_id\text\tsize\tmd5\tdup_of\n')
        for r in con.execute('''SELECT f.path, f.bundle, b.src, f.path_id, f.ext, f.size, f.md5, f.dup_of
                                FROM file f LEFT JOIN bundle b ON b.path=f.bundle ORDER BY f.path'''):
            f.write('\t'.join('' if v is None else str(v) for v in r) + '\n')
            n += 1
    print(f'exported bundles.jsonl + assets.jsonl + files.tsv.gz ({n} rows)')


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('steps', nargs='+', help='any of: scan files link hash report export all')
    args = ap.parse_args()
    steps = args.steps
    if 'all' in steps:
        steps = ['scan', 'files', 'link', 'hash', 'report', 'export']
    con = db_open()
    for s in steps:
        print(f'== {s}', flush=True)
        {'scan': step_scan, 'files': step_files, 'link': step_link,
         'hash': step_hash, 'report': step_report, 'export': step_export}[s](con)
    con.commit()
    con.close()


if __name__ == '__main__':
    main()
