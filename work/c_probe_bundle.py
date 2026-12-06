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
t0 = time.time()
env = UnityPy.load(src)
print('load', round(time.time() - t0, 3), 's')
c = env.container
print('container type', type(c), 'len', len(c))
for i, (k, v) in enumerate(c.items()):
    print(' ', repr(k), '->', type(v).__name__, getattr(v, 'path_id', None), getattr(v, 'type', None))
    if i > 5:
        break
objs = list(env.objects)
print('objects', len(objs))
for o in objs[:6]:
    print('  obj', o.type.name, o.path_id, o.reader.byte_size if hasattr(o, 'reader') else '')
files = list(env.files.values()) if isinstance(env.files, dict) else env.files
print('files', type(env.files), len(files))
f0 = files[0]
print('f0', type(f0).__name__, [m for m in dir(f0) if not m.startswith('_')][:40])
try:
    print('externals', f0.externals[:3] if hasattr(f0, 'externals') else None)
except Exception as e:
    print('ext err', e)
try:
    print('unity_version', f0.unity_version if hasattr(f0, 'unity_version') else '')
except Exception as e:
    print('ver err', e)
print('t', round(time.time() - t0, 2))
