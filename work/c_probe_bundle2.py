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
print('files obj:', type(env.files))
fs = env.files
print('  names:', getattr(fs, 'names', None) if not isinstance(fs, dict) else list(fs)[:3])
for name, f in (fs.items() if isinstance(fs, dict) else []):
    print('file', name, type(f).__name__)
    print('  attrs', [a for a in dir(f) if not a.startswith('_')])
    try:
        print('  externals', [(e.path, e.guid, e.type) for e in f.externals][:5])
    except Exception as e:
        print('  ext err', type(e).__name__, e)
    break
# try first serialized file directly
for f in (fs if not isinstance(fs, dict) else fs.values()):
    print('obj file', type(f).__name__, getattr(f, 'name', '?'))
