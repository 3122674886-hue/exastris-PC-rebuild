import sys, os, json
P = r'D:\Desktop\ExAstris\pylibs'
W = r'D:\Desktop\ExAstris\work'
for p in (P, W):
    if p not in sys.path:
        sys.path.insert(0, p)
import exa_ab
exa_ab.install()
import UnityPy

p = r'D:\Desktop\ExAstris\raw\files\Download\ab\assets\artres\characters\hero_01\materials\m_hero_01_hair_sp0.mat.ab'
env = UnityPy.load(p)
bf = list(env.files.values())[0]
sf = list(bf.files.values())[0]
for e in sf.externals:
    print(type(e).__name__, getattr(e, '__dict__', None) or [a for a in dir(e) if not a.startswith('_')])
    break
e = sf.externals[0]
for a in ('path', 'guid', 'type'):
    try:
        v = getattr(e, a)
        print(a, '=', repr(v), type(v))
    except Exception as ex:
        print(a, 'ERR', ex)
print('--- cab names in this bundle ---')
print(list(bf.files.keys()))
print('--- container of a dep bundle ---')
