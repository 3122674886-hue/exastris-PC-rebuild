import glob, json, os

ROOT = r"D:\Desktop\ExAstris"
found = 0
for p in glob.glob(os.path.join(ROOT, r"out\gamedata\graphs\*\*.json")):
    try:
        d = json.load(open(p, encoding="utf-8"))
    except Exception:
        continue
    for n in d.get("nodes") or []:
        t = n.get("$type") or ""
        if t.endswith("MathNode") or t.endswith("CompareIntNode") or t.endswith("SwitchConditionNode"):
            print(os.path.basename(p), "node keys:", list(n.keys()))
            print("  sample:", json.dumps({k: n[k] for k in list(n)[:8]}, ensure_ascii=False)[:400])
            found += 1
            break
    if found >= 3:
        break
print("found", found)
