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
print('bf.files type', type(bf.files), len(bf.files))
if isinstance(bf.files, dict):
    for k, v in bf.files.items():
        print('  key', repr(k), '->', type(v).__name__)
        sf = v
        break
else:
    sf = bf.files[0]
print('sf', type(sf).__name__)
print('sf attrs', [a for a in dir(sf) if not a.startswith('_')])
try:
    print('externals', [(e.path, e.guid, e.type) for e in sf.externals][:8])
except Exception as e:
    print('ext err', type(e).__name__, e)
objs = list(sf.objects)
print('objects', len(objs))
o = objs[0]
print('obj type', o.type.name, 'class_id', o.type.class_id, 'path_id', o.path_id)
print('obj attrs', [a for a in dir(o) if not a.startswith('_')])
