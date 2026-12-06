import sqlite3
DB = r'D:\Desktop\ExAstris\out\p2\exastris.sqlite'
con = sqlite3.connect(DB)
q = lambda s: con.execute(s).fetchone()
print('files', q('SELECT COUNT(*) FROM file')[0])
print('distinct sizes', q('SELECT COUNT(DISTINCT size) FROM file')[0])
print('files in duplicate-size groups',
      q('SELECT SUM(c) FROM (SELECT COUNT(*) c FROM file GROUP BY size HAVING c>1)')[0])
print('bytes in duplicate-size groups',
      round(q('SELECT SUM(c*size) FROM (SELECT size, COUNT(*) c FROM file GROUP BY size HAVING c>1)')[0] / 1048576, 1), 'MB')
print('total bytes', round(q('SELECT SUM(size) FROM file')[0] / 1048576, 1), 'MB')
print('top repeated sizes:')
for r in con.execute('SELECT size, COUNT(*) c FROM file GROUP BY size HAVING c>1 ORDER BY c DESC LIMIT 10'):
    print('   size', r[0], 'x', r[1])
print('assets', q('SELECT COUNT(*) FROM asset')[0], 'linked', q('SELECT COUNT(*) FROM asset WHERE file IS NOT NULL')[0])
