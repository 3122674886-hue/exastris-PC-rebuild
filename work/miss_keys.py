import glob, json, os, random

ROOT = r"D:\Desktop\ExAstris"
store = {}
for p in glob.glob(os.path.join(ROOT, r"out\gamedata\l10n\*.json")):
    if os.path.basename(p).startswith("_"):
        continue
    try:
        rows = json.load(open(p, encoding="utf-8"))
    except Exception:
        continue
    if isinstance(rows, list):
        for r in rows:
            if r.get("key"):
                store.setdefault(r["key"], r)

missing = []
for d in glob.glob(os.path.join(ROOT, r"out\gamedata\graphs\*")):
    for f in glob.glob(os.path.join(d, "*.json")):
        try:
            g = json.loads(open(f, encoding="utf-8").read())
        except Exception:
            continue
        for n in g.get("nodes") or []:
            k = n.get("key")
            if isinstance(k, str) and k and k not in store:
                missing.append(k)
print("missing", len(missing), "unique", len(set(missing)))
for k in list(dict.fromkeys(missing))[:8]:
    print("  ", k)
prefix = {}
for k in missing:
    prefix[k.rsplit("_", 1)[0]] = prefix.get(k.rsplit("_", 1)[0], 0) + 1
print("top prefixes:", sorted(prefix.items(), key=lambda x: -x[1])[:6])
