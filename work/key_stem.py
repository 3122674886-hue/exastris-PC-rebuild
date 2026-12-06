import glob, json, os

ROOT = r"D:\Desktop\ExAstris"
store = {}
for p in glob.glob(os.path.join(ROOT, r"out\gamedata\l10n\*.json")):
    if os.path.basename(p).startswith("_"):
        continue
    for r in json.load(open(p, encoding="utf-8")):
        k = r.get("key")
        if k:
            store.setdefault(k, r)
    st = [k for k in store]
    if len(st) > 100:
        break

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
uniq = list(dict.fromkeys(missing))

stem_hit = 0
examples = []
for k in uniq:
    stem = k.rsplit("_", 1)[0].lower()
    hits = [s for s in store if s.lower().startswith(stem + "_")]
    if hits:
        stem_hit += 1
        if len(examples) < 5:
            examples.append((k, hits[0], (store[hits[0]].get("Chinese") or "")[:20]))
print("missing", len(uniq), "stem hits", stem_hit)
for e in examples:
    print("  ", e)

# how many store keys have same 'family' as missing but different tail number
