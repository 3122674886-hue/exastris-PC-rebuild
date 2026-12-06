import json, glob, collections, os
c = collections.Counter()
bycls = collections.Counter()
for p in glob.glob(r"D:\Desktop\ExAstris\out\gamedata\so\_errors\*.json"):
    try: d = json.load(open(p, encoding="utf-8"))
    except Exception: continue
    c[d.get("error","")[:60]] += 1
    bycls[d.get("_class","")] += 1
print("top errors:")
for k, v in c.most_common(8): print("  ", v, k)
print("top failing classes:")
for k, v in bycls.most_common(10): print("  ", v, k)
