import sqlite3, os
DB = r'D:\Desktop\ExAstris\out\p2\exastris.sqlite'
con = sqlite3.connect(f'file:{DB}?mode=ro', uri=True, timeout=5)
print('md5 filled', con.execute('SELECT COUNT(*) FROM file WHERE md5 IS NOT NULL').fetchone()[0],
      '/', con.execute('SELECT COUNT(*) FROM file').fetchone()[0])
print('biggest duplicate-size groups:')
for r in con.execute('SELECT size, COUNT(*) c FROM file GROUP BY size HAVING c>1 ORDER BY size DESC LIMIT 10'):
    print('   size', r[0], 'x', r[1])
print('largest files overall:')
for r in con.execute('SELECT path, size FROM file ORDER BY size DESC LIMIT 5'):
    print('  ', r)
