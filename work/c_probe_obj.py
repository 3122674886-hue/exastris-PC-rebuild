import sys, os, json
ROOT = r'D:\Desktop\ExAstris'
for p in (os.path.join(ROOT, 'pylibs'), os.path.join(ROOT, 'work')):
    if p not in sys.path:
        sys.path.insert(0, p)
import exa_ab
exa_ab.install()
import UnityPy

p = os.path.join(ROOT, r'raw\files\Download\ab\assets\artres\characters\animal\al_1103\materials\m_tpose_al_1103_1.mat.ab')
env = UnityPy.load(p)
print('objects', len(env.objects))
o = env.objects[0] if isinstance(env.objects, list) else list(env.objects)[0]
print('obj attrs', [a for a in dir(o) if not a.startswith('_')])
print('type', o.type.name, o.type.class_id, 'pid', o.path_id)
af = getattr(o, 'assets_file', None)
print('assets_file', type(af).__name__)
print('  name', getattr(af, 'name', None))
try:
    print('  externals', af.externals)
except Exception as e:
    print('  ext err', e)
try:
    print('  objects len', len(af.objects))
except Exception as e:
    print('  objs err', e)
