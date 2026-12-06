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
paths = cat['assetPathArray']
print('bundles', len(paths))
loaded = ext_nonempty = 0
samples = []
for b in paths[::50][:200]:
    p1 = os.path.join(HOT, b.replace('/', os.sep))
    p2 = os.path.join(APK, b.replace('/', os.sep))
    p = p1 if os.path.exists(p1) else (p2 if os.path.exists(p2) else None)
    if not p:
        continue
    try:
        env = UnityPy.load(p)
        bf = list(env.files.values())[0]
        loaded += 1
        for cab, sf in bf.files.items():
            if sf.externals:
                ext_nonempty += 1
                if len(samples) < 3:
                    samples.append((b, [dict(e) if not isinstance(e, dict) else e for e in sf.externals[:3]]))
                break
    except Exception as e:
        pass
print('loaded', loaded, 'with externals', ext_nonempty)
for s in samples:
    print(json.dumps(s, ensure_ascii=False, default=str)[:600])
