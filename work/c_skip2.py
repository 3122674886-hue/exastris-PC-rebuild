import sqlite3, os
DB = r'D:\Desktop\ExAstris\out\p2\exastris.sqlite'
con = sqlite3.connect(f'file:{DB}?mode=ro', uri=True)
for b in ('assets/artres/characters/hero_04/animation/face/face_eye/ani_hero_04_scene_assisteyes.fbx.ab',
          'assets/res/prefabs/sceneitem/locomotion/p_itemmesh_um_prince.prefab.ab'):
    r = con.execute('SELECT path, src, nobj, ok FROM bundle WHERE path=?', (b,)).fetchone()
    nf = con.execute('SELECT COUNT(*) FROM file WHERE bundle=?', (b,)).fetchone()[0]
    print(b, '->', r, 'files', nf)
print('total bundles', con.execute('SELECT COUNT(*) FROM bundle').fetchone()[0])
print('files with bundle null', con.execute('SELECT COUNT(*) FROM file WHERE bundle IS NULL').fetchone()[0])
