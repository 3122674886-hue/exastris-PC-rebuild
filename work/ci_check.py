import glob, json, os
ROOT = r"D:\Desktop\ExAstris"
store = {}
for p in glob.glob(os.path.join(ROOT, r"out\gamedata\l10n\*.json")):
    if os.path.basename(p).startswith("_"): continue
    try: rows = json.load(open(p, encoding="utf-8"))
    except Exception: continue
    if isinstance(rows, list):
        for r in rows:
            if r.get("key"): store.setdefault(r["key"], r)
low = {k.lower(): k for k in store}
print("tables keys", len(store), "lower", len(low))
missing = []
for d in glob.glob(os.path.join(ROOT, r"out\gamedata\graphs\*")):
    for f in glob.glob(os.path.join(d, "*.json")):
        try: g = json.loads(open(f, encoding="utf-8").read())
        except Exception: continue
        for n in g.get("nodes") or []:
            k = n.get("key")
            if isinstance(k, str) and k and k not in store:
                missing.append(k)
uniq = list(dict.fromkeys(missing))
ci = sum(1 for k in uniq if k.lower() in low)
print("missing unique", len(uniq), "case-insensitive hits", ci)
print("sample miss", uniq[:3])
print("sample hit", [k for k in uniq if k.lower() in low][:3])
# check if any table contains keys starting CT_
ct = [k for k in store if k.upper().startswith("CT_")]
print("CT_ keys", len(ct), ct[:3])
