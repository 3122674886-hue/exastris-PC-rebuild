"""Instrumented copy of step_hash: where does the time go?"""
import sqlite3, os, hashlib, time, sys

ROOT = r'D:\Desktop\ExAstris'
DB = os.path.join(ROOT, 'out', 'p2', 'exastris.sqlite')
ASSETS = os.path.join(ROOT, 'out', 'assets')

con = sqlite3.connect(DB)
con.execute('PRAGMA journal_mode=WAL')
con.execute('PRAGMA synchronous=OFF')
con.execute('PRAGMA cache_size=-400000')
print('indexes:', [r[0] for r in con.execute("SELECT name FROM sqlite_master WHERE type='index'")])
plan = con.execute('EXPLAIN QUERY PLAN SELECT path FROM file WHERE size=? AND md5 IS NULL', (56,)).fetchall()
print('plan:', plan)

t0 = time.time()
sizes = [r[0] for r in con.execute('SELECT size, COUNT(*) c FROM file GROUP BY size HAVING c>1 ORDER BY c DESC')]
print('groups', len(sizes), 'in', round(time.time() - t0, 2), 's')

n = 0
for i, sz in enumerate(sizes[:30]):
    t1 = time.time()
    rows = con.execute('SELECT path FROM file WHERE size=? AND md5 IS NULL', (sz,)).fetchall()
    t2 = time.time()
    upd = []
    for (p,) in rows:
        fp = os.path.join(ASSETS, p.replace('/', os.sep))
        try:
            with open(fp, 'rb') as f:
                h = hashlib.md5(f.read()).hexdigest()
            upd.append((h, p))
        except OSError:
            continue
        n += 1
    t3 = time.time()
    con.executemany('UPDATE file SET md5=? WHERE path=?', upd)
    con.commit()
    t4 = time.time()
    print(f'  group {i} size={sz} rows={len(rows)} query={t2-t1:.2f}s hash={t3-t2:.2f}s write={t4-t3:.2f}s', flush=True)
print('total files', n, 'wall', round(time.time() - t0, 1))
