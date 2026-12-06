import sqlite3
DB = r'D:\Desktop\ExAstris\out\p2\exastris.sqlite'
con = sqlite3.connect(f'file:{DB}?mode=ro', uri=True)
q = '''SELECT b.path, b.src,
              (SELECT COUNT(*) FROM object o WHERE o.bundle=b.path AND o.class_name='MonoScript') ms,
              (SELECT COUNT(*) FROM object o WHERE o.bundle=b.path AND o.class_name='MonoBehaviour') mb
       FROM bundle b
       WHERE ms > 0 AND mb > 0
       ORDER BY ms DESC LIMIT 12'''
for r in con.execute(q):
    print(r)
print('--- totals ---')
for r in con.execute("SELECT class_name, COUNT(*) FROM object WHERE class_name IN ('MonoScript','MonoBehaviour') GROUP BY 1"):
    print(r)
