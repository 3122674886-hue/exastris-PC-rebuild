import glob, json

p = r"D:\Desktop\ExAstris\out\gamedata\graphs\ChatterDialogueTree\CDT_C01_VI_General_BounceBack.json"
j = json.load(open(p, encoding="utf-8"))
for n in j["nodes"]:
    t = n.get("$type") or ""
    if "Localization" in t or "Statement" in t:
        print(t)
        for k, v in n.items():
            print("   ", k, "=", str(v)[:110])
        break
else:
    print("no localization node; first node keys:", list(j["nodes"][0].keys()))
