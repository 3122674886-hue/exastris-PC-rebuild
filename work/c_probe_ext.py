import sys, os, json, random
P = r'D:\Desktop\ExAstris\pylibs'
W = r'D:\Desktop\ExAstris\work'
for p in (P, W):
    if p not in sys.path:
        sys.path.insert(0, p)
import exa_ab
exa_ab.install()
import UnityPy

HOT = r'D:\Desktop\ExAstris\raw\files\Download\ab'
cat = json.load(open(r'D:\Desktop\ExAstris\out\catalog.json', encoding='utf-8'))
deps = cat['abDependenciesDict']
print('dep bundles', len(deps))
count = 0
for bundle, d in deps:
    if not d:
        continue
    p = os.path.join(HOT, bundle.replace('/', os.sep))
    if not os.path.exists(p):
        continue
    try:
        env = UnityPy.load(p)
    except Exception as e:
        print('load fail', bundle, e)
        continue
    bf = list(env.files.values())[0]
    for cab, sf in bf.files.items():
        ex = sf.externals
        if ex:
            print('==', bundle)
            print('   deps', list(d)[:4])
            for e in ex[:6]:
                print('   ext', e)
            count += 1
            break
    if count >= 4:
        break
    if sum(1 for _ in ()) > 0:
        pass
print('done', count)
