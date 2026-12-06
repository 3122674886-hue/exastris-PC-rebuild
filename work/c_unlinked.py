import sqlite3, json, collections, os
DB = r'D:\Desktop\ExAstris\out\p2\exastris.sqlite'
con = sqlite3.connect(DB)
print('files', con.execute('SELECT COUNT(*) FROM file').fetchone()[0])
print('unlinked', con.execute('SELECT COUNT(*) FROM file WHERE bundle IS NULL').fetchone()[0])
rows = con.execute('SELECT path FROM file WHERE bundle IS NULL LIMIT 15').fetchall()
for (p,) in rows:
    print('  ', p)
# depth histogram of unlinked
c = collections.Counter(p[0].count('/') for p in rows)
print('unlinked dir depth sample:', dict(c))
print('--- ext of unlinked ---')
print(con.execute('SELECT ext, COUNT(*) c FROM file WHERE bundle IS NULL GROUP BY ext ORDER BY c DESC LIMIT 10').fetchall())
