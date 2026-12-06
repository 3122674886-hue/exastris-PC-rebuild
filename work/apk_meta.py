import zipfile, json, os, io, sys
p = r"D:\Desktop\ExAstris\raw\base.apk"
out = r"D:\Desktop\ExAstris\work\apk_meta"
os.makedirs(out, exist_ok=True)
z = zipfile.ZipFile(p)

for name in ["assets/bin/Data/ScriptingAssemblies.json",
             "assets/bin/Data/RuntimeInitializeOnLoads.json",
             "assets/bin/Data/boot.config",
             "assets/sundry/allsvc.json",
             "assets/ab/ab.json"]:
    try:
        data = z.read(name)
    except KeyError:
        print("MISSING", name); continue
    base = os.path.basename(name)
    with open(os.path.join(out, base), "wb") as f:
        f.write(data)
    print(f"{name}: {len(data)} bytes -> {base}")

# quick looks
sa = json.load(open(os.path.join(out, "ScriptingAssemblies.json"), encoding="utf-8"))
print("\nScriptingAssemblies count:", len(sa.get("names", [])))
print("first 30:", sa.get("names", [])[:30])

try:
    boot = open(os.path.join(out, "boot.config"), encoding="utf-8", errors="replace").read()
    print("\n--- boot.config ---\n" + boot)
except Exception as e:
    print(e)

try:
    svc = json.load(open(os.path.join(out, "allsvc.json"), encoding="utf-8"))
    print("\n--- allsvc keys ---", list(svc.keys())[:20] if isinstance(svc, dict) else type(svc))
    print(json.dumps(svc, ensure_ascii=False)[:3000])
except Exception as e:
    print("allsvc parse error", e)
