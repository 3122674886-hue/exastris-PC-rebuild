import json, os
out = r"D:\Desktop\ExAstris\work\apk_meta"
sa = json.load(open(os.path.join(out, "ScriptingAssemblies.json"), encoding="utf-8"))
names = sa.get("names", [])
game = [n for n in names if not n.startswith("UnityEngine") and not n.startswith("Unity.")]
print("total:", len(names))
print("non-Unity assemblies (%d):" % len(game))
for n in game: print("  ", n)

ab = json.load(open(os.path.join(out, "ab.json"), encoding="utf-8"))
print("\n--- ab.json type:", type(ab))
if isinstance(ab, dict):
    print("keys:", list(ab.keys())[:10])
    for k, v in list(ab.items())[:6]:
        print(" ", k, type(v), (len(v) if hasattr(v, '__len__') else ''))
elif isinstance(ab, list):
    print("len:", len(ab)); print(json.dumps(ab[0], ensure_ascii=False)[:800])
