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
lower = list(dict.fromkeys(k for k in uniq if k.split("_")[0].isupper() is False))

schemes = {}

def try_scheme(name, fn):
    hits = 0
    for k in uniq:
        c = fn(k)
        if c and c in store:
            hits += 1
    schemes[name] = hits


try_scheme("upper", lambda k: k.upper())
try_scheme("DLG_upper_rest", lambda k: "DLG_" + k.split("_", 1)[1].upper() if "_" in k else None)
try_scheme("CT_upper_rest", lambda k: "CT_" + k.split("_", 1)[1].upper() if "_" in k else None)
try_scheme("CT_rest", lambda k: "CT_" + k.split("_", 1)[1] if "_" in k else None)
try_scheme("strip_first_upper", lambda k: k.split("_", 1)[1].upper() if "_" in k else None)
try_scheme("as_is_upper_prefix", lambda k: k.split("_", 1)[0].upper() + "_" + k.split("_", 1)[1] if "_" in k else None)

print("missing", len(uniq), "lower-ish", len(lower))
for n, h in sorted(schemes.items(), key=lambda x: -x[1]):
    print("  %-22s %d" % (n, h))
print("sample lower", lower[:5])
