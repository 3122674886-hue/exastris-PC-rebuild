import sys, os, json
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs"); sys.path.insert(0, r"D:\Desktop\ExAstris\work")
import exa_ab; exa_ab.install(); import UnityPy
ROOT = r"D:\Desktop\ExAstris"
src = os.path.join(ROOT, r"raw\apk_ab\assets\data\skill.ab")
out = os.path.join(ROOT, r"out\gamedata\skill")
os.makedirs(out, exist_ok=True)
env = UnityPy.load(src)
n = 0
samples = []
for o in env.objects:
    if o.type.name != "TextAsset":
        continue
    d = o.read()
    name = getattr(d, "m_Name", "") or ("ta_%d" % o.path_id)
    s = d.m_Script
    if isinstance(s, str):
        data = s.encode("utf-8", "surrogateescape")
    else:
        data = bytes(s)
    fn = os.path.join(out, name if name.endswith(".json") else name + ".json")
    open(fn, "wb").write(data)
    n += 1
    if len(samples) < 3:
        samples.append((name, len(data), data[:200]))
print("saved", n)
for s in samples:
    print(s[0], s[1], s[2][:180])
