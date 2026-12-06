import sqlite3, os, hashlib, time
ROOT = r'D:\Desktop\ExAstris'
DB = os.path.join(ROOT, 'out', 'p2', 'exastris.sqlite')
ASSETS = os.path.join(ROOT, 'out', 'assets')
con = sqlite3.connect(f'file:{DB}?mode=ro', uri=True)
rows = con.execute('SELECT path FROM file WHERE size=56 LIMIT 500').fetchall()
t0 = time.time()
ok = 0
for (p,) in rows:
    fp = os.path.join(ASSETS, p.replace('/', os.sep))
    try:
        with open(fp, 'rb') as f:
            h = hashlib.md5(f.read()).hexdigest()
        ok += 1
    except OSError as e:
        if ok == 0:
            print('first error', e, fp)
el = time.time() - t0
print(f'{ok}/{len(rows)} in {el:.2f}s = {len(rows)/max(el,1e-9):.0f} files/s')
print('sample path', rows[0][0])
