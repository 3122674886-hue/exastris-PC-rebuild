import os, sqlite3, collections, json
ROOT = r'D:\Desktop\ExAstris'
DB = os.path.join(ROOT, 'out', 'p2', 'exastris.sqlite')
con = sqlite3.connect(f'file:{DB}?mode=ro', uri=True)
for cls in ('HGLodGroup', 'SnapDownTool', 'None'):
    rows = con.execute('select bundle, count(*) from mb where cls=? group by bundle order by 2 desc limit 5', (cls,)).fetchall()
    print(cls, rows)
    for b, n in rows[:2]:
        for base in (os.path.join(ROOT, 'raw', 'files', 'Download', 'ab'), os.path.join(ROOT, 'raw', 'apk_ab')):
            p = os.path.join(base, b)
            print('   ', p, os.path.exists(p))
