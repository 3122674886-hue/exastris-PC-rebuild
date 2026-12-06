import glob, json, collections

c = collections.Counter()
tot = 0
for p in glob.glob(r"D:\Desktop\ExAstris\out\gamedata\graphs\*\*.json"):
    try:
        d = json.load(open(p, encoding="utf-8"))
    except Exception:
        continue
    for n in d.get("nodes") or []:
        tot += 1
        t = (n.get("$type") or "").split(".")[-1]
        c[t] += 1
print("nodes", tot, "types", len(c))
for k, v in c.most_common(18):
    print("  %-32s %d" % (k, v))
