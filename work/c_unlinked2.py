import sqlite3
DB = r'D:\Desktop\ExAstris\out\p2\exastris.sqlite'
con = sqlite3.connect(DB)
for pat in ('%shaders%',):
    for r in con.execute('SELECT path, src, nobj, ok FROM bundle WHERE path LIKE ? LIMIT 10', (pat,)):
        print(r)
print('--- sample linked file in shaders dir ---')
for r in con.execute("SELECT path, bundle FROM file WHERE path LIKE 'apk/assets/shaders/%' LIMIT 3"):
    print(r)
print('--- does bundle assets/shaders.ab exist? ---')
print(con.execute("SELECT COUNT(*) FROM bundle WHERE path='assets/shaders.ab'").fetchone())
