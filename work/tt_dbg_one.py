import sys, os, sqlite3
ROOT = r'D:\Desktop\ExAstris'
for p in (os.path.join(ROOT, 'pylibs'), os.path.join(ROOT, 'work')):
    sys.path.insert(0, p)
import exa_ab; exa_ab.install()
import UnityPy
DB = os.path.join(ROOT, 'out', 'p2', 'exastris.sqlite')
b = 'assets/res/maps/c00/chunks/c00_poi_accidentpoint.prefab.ab'
p = os.path.join(ROOT, 'raw', 'files', 'Download', 'ab', b)
con = sqlite3.connect(f'file:{DB}?mode=ro', uri=True)
rows = con.execute('select path_id, size from mb where bundle=? and cls=? limit 3', (b, 'HGLodGroup')).fetchall()
print('db rows', rows)
env = UnityPy.load(p)
n114 = 0; pids = set()
for o in env.objects:
    if o.class_id == 114:
        n114 += 1
        pids.add(o.path_id)
print('class114 in bundle', n114, 'db HGLodGroup rows', con.execute('select count(*) from mb where bundle=? and cls=?', (b,'HGLodGroup')).fetchone())
print('db rows pids present', sum(1 for pid,_ in rows if pid in pids))
for pid, sz in rows:
    for o in env.objects:
        if o.path_id == pid and o.class_id == 114:
            d = o.get_raw_data()
            print('pid', pid, 'db size', sz, 'raw', len(d), d[:40].hex())
            break
