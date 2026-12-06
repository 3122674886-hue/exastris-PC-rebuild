import sqlite3, os, json
DB = r'D:\Desktop\ExAstris\out\p2\exastris.sqlite'
con = sqlite3.connect(f'file:{DB}?mode=ro', uri=True)
print('bundles with 0 extracted files:')
for r in con.execute('''SELECT b.path, b.src, b.nobj FROM bundle b
                        WHERE NOT EXISTS (SELECT 1 FROM file f WHERE f.bundle=b.path)
                        ORDER BY b.nobj DESC'''):
    print('  ', r)
print('bundles with 0 objects:', con.execute('SELECT COUNT(*) FROM bundle WHERE nobj=0').fetchone()[0])
# find the .skip dirs
ROOT = r'D:\Desktop\ExAstris\out\assets'
hits = []
for src in ('hot', 'apk'):
    for dp, dn, fn in os.walk(os.path.join(ROOT, src)):
        if '.skip' in fn:
            hits.append(dp.replace(ROOT, ''))
print('skip dirs:', hits)
