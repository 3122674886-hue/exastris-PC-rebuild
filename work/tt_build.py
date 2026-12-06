"""Aggregate tt_scan shards into sqlite tables `script` and `mb`, then report.

script(bundle, path_id, cls, ns, asm, name)
mb(bundle, path_id, size, script_file, script_pid, cls, ns, asm)
  cls/ns/asm are filled when script_file == 0 (script lives in the same file).
"""
import sqlite3, json, os, collections, glob, time

ROOT = r'D:\Desktop\ExAstris'
DB = os.path.join(ROOT, 'out', 'p2', 'exastris.sqlite')
TT = os.path.join(ROOT, 'out', 'p2', 'tt')


def main():
    con = sqlite3.connect(DB)
    con.execute('PRAGMA journal_mode=WAL')
    con.execute('PRAGMA synchronous=OFF')
    con.executescript('''
    CREATE TABLE IF NOT EXISTS script(
      bundle TEXT, path_id INTEGER, cls TEXT, ns TEXT, asm TEXT, name TEXT,
      PRIMARY KEY(bundle, path_id)) WITHOUT ROWID;
    CREATE TABLE IF NOT EXISTS mb(
      bundle TEXT, path_id INTEGER, size INTEGER, script_file INTEGER, script_pid INTEGER,
      cls TEXT, ns TEXT, asm TEXT,
      PRIMARY KEY(bundle, path_id)) WITHOUT ROWID;
    CREATE INDEX IF NOT EXISTS mb_cls ON mb(cls);
    ''')
    t0 = time.time()
    ns = ms = 0
    bad = 0
    for fp in sorted(glob.glob(os.path.join(TT, 'scan_*.jsonl'))):
        srows, mrows = [], []
        for line in open(fp, encoding='utf-8'):
            r = json.loads(line)
            if r.get('err'):
                bad += 1
                continue
            b = r['b']
            for pid, cls, ns_, asm, name in r['s']:
                srows.append((b, pid, cls, ns_, asm, name))
            for pid, size, fid, spid in r['m']:
                mrows.append((b, pid, size, fid, spid))
        con.executemany('INSERT OR REPLACE INTO script VALUES(?,?,?,?,?,?)', srows)
        con.executemany('INSERT OR REPLACE INTO mb VALUES(?,?,?,?,?,NULL,NULL,NULL)', mrows)
        ns += len(srows)
        ms += len(mrows)
        con.commit()
        print(f'  {os.path.basename(fp)}: {len(srows)} scripts, {len(mrows)} mb', flush=True)
    print(f'scripts {ns}, monobehaviours {ms}, bundles failed {bad}, {time.time()-t0:.0f}s')
    # resolve same-file scripts
    con.execute('''UPDATE mb SET (cls, ns, asm) = (
        SELECT s.cls, s.ns, s.asm FROM script s WHERE s.bundle=mb.bundle AND s.path_id=mb.script_pid)
        WHERE script_file = 0''')
    con.commit()
    q = lambda s: con.execute(s).fetchone()[0]
    print('mb total          ', q('SELECT COUNT(*) FROM mb'))
    print('  same-file refs  ', q('SELECT COUNT(*) FROM mb WHERE script_file=0'))
    print('  external refs   ', q('SELECT COUNT(*) FROM mb WHERE script_file<>0'))
    print('  resolved to cls ', q('SELECT COUNT(*) FROM mb WHERE cls IS NOT NULL'))
    print('  unresolved      ', q('SELECT COUNT(*) FROM mb WHERE cls IS NULL AND script_file=0'))
    print('distinct classes  ', q('SELECT COUNT(DISTINCT cls) FROM mb WHERE cls IS NOT NULL'))
    print('\ntop classes:')
    for r in con.execute('SELECT cls, COUNT(*) c FROM mb WHERE cls IS NOT NULL GROUP BY 1 ORDER BY c DESC LIMIT 15'):
        print(f'  {r[1]:>7} {r[0]}')
    print('\ntop unresolved script_pathIDs (same-file):')
    for r in con.execute('''SELECT bundle, script_pid, COUNT(*) c FROM mb WHERE cls IS NULL AND script_file=0
                            GROUP BY script_pid ORDER BY c DESC LIMIT 8'''):
        print('  ', r)
    con.commit()
    con.close()


if __name__ == '__main__':
    main()
