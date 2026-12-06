"""P2 / M1 step 1 - scan every AssetBundle and record its Unity identities.

For each bundle we keep, per object: pathID, class id, class name. For the
bundle itself: the CAB name(s), the serialized-file externals (which point at
CAB names of dependency bundles), and the AssetBundle container map
(assetPath -> pathID). That is the raw material for the GUID/identity library:
the bundle stores asset *paths* and *pathIDs*, never Unity GUIDs (verified:
FileIdentifier.guid is 16 zero bytes), so the GUID has to be derived from the
asset path by us, deterministically.

Runtime: run with the DSH bundled python 3.12 (pylibs are cp312).
"""
import sys, os, json, time
from concurrent.futures import ProcessPoolExecutor

ROOT = r'D:\Desktop\ExAstris'
for p in (os.path.join(ROOT, 'pylibs'), os.path.join(ROOT, 'work')):
    if p not in sys.path:
        sys.path.insert(0, p)

HOT = os.path.join(ROOT, 'raw', 'files', 'Download', 'ab')
APK = os.path.join(ROOT, 'raw', 'apk_ab')
OUT = os.path.join(ROOT, 'out', 'p2', 'scan')


def _init():
    import exa_ab
    exa_ab.install()


def scan_one(job):
    bundle, src = job
    rec = {'b': bundle, 'src': src[0], 'size': os.path.getsize(src[1]) if os.path.exists(src[1]) else 0}
    t0 = time.time()
    try:
        import UnityPy
        env = UnityPy.load(src[1])
        bf = list(env.files.values())[0]
        rec['cabs'] = list(bf.files.keys()) if isinstance(bf.files, dict) else []
        objs = []
        ext = []
        for o in env.objects:
            try:
                objs.append([o.path_id, int(o.class_id), o.type.name])
            except Exception:
                objs.append([o.path_id, 0, '?'])
            try:
                for e in (o.assets_file.externals or []):
                    part = str(getattr(e, 'path', '')).split('/')
                    cabname = part[2] if len(part) > 2 else str(getattr(e, 'path', ''))
                    if cabname and cabname not in ext:
                        ext.append(cabname)
            except Exception:
                pass
        cont = []
        try:
            for k, v in env.container.items():
                try:
                    cid = int(v.type)
                except Exception:
                    cid = 0
                cont.append([k, v.path_id, cid])
        except Exception:
            pass
        rec['objs'] = objs
        rec['ext'] = ext
        rec['cont'] = cont
        rec['ok'] = 1
    except Exception as e:
        rec['ok'] = 0
        rec['err'] = f'{type(e).__name__}: {str(e)[:160]}'
    rec['ms'] = int((time.time() - t0) * 1000)
    return rec


def collect():
    cat = json.load(open(os.path.join(ROOT, 'out', 'catalog.json'), encoding='utf-8'))
    jobs = []
    for b in cat['assetPathArray']:
        rel = b.replace('/', os.sep)
        p = os.path.join(HOT, rel)
        if os.path.exists(p):
            jobs.append((b, ('hot', p)))
            continue
        p = os.path.join(APK, rel)
        if os.path.exists(p):
            jobs.append((b, ('apk', p)))
    return jobs


def main():
    os.makedirs(OUT, exist_ok=True)
    shards = int(sys.argv[1]) if len(sys.argv) > 1 else 6
    only = sys.argv[2] if len(sys.argv) > 2 else ''
    jobs = collect()
    print(f'bundles found: {len(jobs)}', flush=True)
    if only:
        jobs = [j for j in jobs if j[0].startswith(only)]
        print(f'filtered: {len(jobs)}', flush=True)
    t0 = time.time()
    done = 0
    with ProcessPoolExecutor(max_workers=shards, initializer=_init) as ex:
        for shard in range(shards):
            part = jobs[shard::shards]
            fp = os.path.join(OUT, f'shard_{shard}.jsonl')
            with open(fp, 'w', encoding='utf-8') as f:
                for rec in ex.map(scan_one, part, chunksize=8):
                    f.write(json.dumps(rec, ensure_ascii=False) + '\n')
                    done += 1
                    if done % 1000 == 0:
                        el = time.time() - t0
                        print(f'  {done}/{len(jobs)} {done/el:.1f} b/s eta {(len(jobs)-done)/max(done/el,0.01)/60:.1f} min',
                              flush=True)
    print(f'DONE {done} in {time.time()-t0:.0f}s', flush=True)


if __name__ == '__main__':
    main()
