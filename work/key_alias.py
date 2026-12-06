import glob, json, os, collections

ROOT = r"D:\Desktop\ExAstris"
store = {}
for p in glob.glob(os.path.join(ROOT, r"out\gamedata\l10n\*.json")):
    if os.path.basename(p).startswith("_"):
        continue
    for r in json.load(open(p, encoding="utf-8")):
        k = r.get("key")
        if k:
            store.setdefault(k, r)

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

pref = collections.Counter(k.split("_")[0] for k in uniq)
print("missing unique", len(uniq))
print("prefixes", pref.most_common(10))

prefixes = ["CT", "CG", "DLG", "dialogue", "DIALOGUE", "EM", "BK"]
resolved = 0
still = []
for k in uniq:
    head, _, tail = k.partition("_")
    got = None
    for p2 in prefixes:
        if p2 == head:
            continue
        cand = p2 + "_" + tail
        if cand in store:
            got = cand
            break
    if got:
        resolved += 1
    else:
        still.append(k)
print("resolvable via prefix swap", resolved, "still", len(still))

# try case-insensitive and '001'->'002' style numeric shifts
low = {}
for k in store:
    low.setdefault(k.lower(), k)
ci = sum(1 for k in still if k.lower() in low)
print("of the rest, case-insensitive", ci)
print("sample still:", still[:6])
# distribution of last segment numbers
nums = collections.Counter(k.rsplit("_", 1)[-1] for k in still)
print("tail tokens", nums.most_common(6))
