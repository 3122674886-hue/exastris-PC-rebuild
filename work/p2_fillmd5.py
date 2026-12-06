"""Fill md5 for the files behind duplicated asset paths (the dedup pass only
hashed size-collision groups, so a few hundred container assets were left blank)."""
import sqlite3, os, hashlib

ROOT = r'D:\Desktop\ExAstris'
DB = os.path.join(ROOT, 'out', 'p2', 'exastris.sqlite')
ASSETS = os.path.join(ROOT, 'out', 'assets')

con = sqlite3.connect(DB)
rows = con.execute('''SELECT DISTINCT f.path FROM file f JOIN asset a ON a.file=f.path
                      WHERE f.md5 IS NULL''').fetchall()
print('files to hash', len(rows))
n = 0
for (p,) in rows:
    fp = os.path.join(ASSETS, p.replace('/', os.sep))
    try:
        with open(fp, 'rb') as f:
            h = hashlib.md5(f.read()).hexdigest()
    except OSError as e:
        print('  skip', p, e)
        continue
    con.execute('UPDATE file SET md5=? WHERE path=?', (h, p))
    n += 1
con.commit()
print('hashed', n)
