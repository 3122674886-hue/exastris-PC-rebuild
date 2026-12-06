import sys, os, glob, json
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs")
sys.path.insert(0, r"D:\Desktop\ExAstris\work")
import exa_ab; exa_ab.install()
import UnityPy

ROOT = r"D:\Desktop\ExAstris"
bundles = sorted(glob.glob(ROOT + r"\raw\files\Download\ab\**\*.ab", recursive=True))
print("bundles", len(bundles))
found = 0
for p in bundles:
    try:
        env = UnityPy.load(p)
    except Exception as e:
        continue
    ms = {}
    mbs = []
    for o in env.objects:
        t = o.type.name
        if t == "MonoScript":
            ms[o.path_id] = o
        elif t == "MonoBehaviour":
            mbs.append(o)
    if not mbs:
        continue
    print("==", os.path.relpath(p, ROOT))
    for pid, o in list(ms.items())[:5]:
        try:
            d = o.read()
            print("  script", pid, getattr(d, "m_ClassName", "?"), getattr(d, "m_AssemblyName", "?"))
        except Exception as e:
            print("  script", pid, "ERR", e)
    for o in mbs[:3]:
        raw = o.get_raw_data()
        print("  mb", o.path_id, "len", len(raw), raw[:32].hex())
        try:
            d = o.read()
            print("   read ok", d.m_Name)
        except Exception as e:
            print("   read fail", type(e).__name__, str(e)[:80])
    found += 1
    if found >= 4:
        break
