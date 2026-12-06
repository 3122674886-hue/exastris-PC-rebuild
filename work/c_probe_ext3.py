import sys, os, json
P = r'D:\Desktop\ExAstris\pylibs'
W = r'D:\Desktop\ExAstris\work'
for p in (P, W):
    if p not in sys.path:
        sys.path.insert(0, p)
import exa_ab
exa_ab.install()
import UnityPy

HOT = r'D:\Desktop\ExAstris\raw\files\Download\ab'
APK = r'D:\Desktop\ExAstris\raw\apk_ab'
cat = json.load(open(r'D:\Desktop\ExAstris\out\catalog.json', encoding='utf-8'))
for b in cat['assetPathArray'][::50][:60]:
    p1 = os.path.join(HOT, b.replace('/', os.sep))
    p = p1 if os.path.exists(p1) else None
    if not p:
        continue
    env = UnityPy.load(p)
    bf = list(env.files.values())[0]
    for cab, sf in bf.files.items():
        ex = sf.externals
        if ex:
            print('BUNDLE', b)
            print('TYPE', type(ex), 'LEN', len(ex))
            print('REPR', repr(ex[:3])[:800])
            sys.exit(0)
