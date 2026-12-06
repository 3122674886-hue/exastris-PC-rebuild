import sys, os, json, time
P = r'D:\Desktop\ExAstris\pylibs'
W = r'D:\Desktop\ExAstris\work'
for p in (P, W):
    if p not in sys.path:
        sys.path.insert(0, p)
import exa_ab
exa_ab.install()
import UnityPy

src = r'D:\Desktop\ExAstris\raw\files\Download\ab\assets\artres\characters\animal\al_1002\ac_al_1002.controller.ab'
env = UnityPy.load(src)
bf = list(env.files.values())[0]
print('bundle version', bf.version, bf.version_engine, bf.version_player)
print('cab', bf.cab_file)
print('inner files', len(bf.files))
for sf in bf.files:
    print(' serialized', sf.name, 'attrs:', [a for a in dir(sf) if not a.startswith('_')][:30])
    try:
        print('  externals', [(e.path, e.guid, e.type) for e in sf.externals][:6])
    except Exception as e:
        print('  ext err', type(e).__name__, e)
    print('  objects', len(sf.objects))
    for o in sf.objects[:4]:
        print('   ', o.type.name, o.type.class_id if hasattr(o.type, 'class_id') else '?', o.path_id, type(o.reader).__name__)
        break
    break
