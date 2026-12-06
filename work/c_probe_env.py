import sys, os, json
P = r'D:\Desktop\ExAstris\pylibs'
W = r'D:\Desktop\ExAstris\work'
for p in (P, W):
    if p not in sys.path:
        sys.path.insert(0, p)
import exa_ab
exa_ab.install()
import UnityPy
print('UnityPy', getattr(UnityPy, '__version__', '?'))
from UnityPy.environment import Environment
print([m for m in dir(Environment) if not m.startswith('_')])
