import sys, collections, os, struct
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs"); sys.path.insert(0, r"D:\Desktop\ExAstris\work")
import exa_ab; exa_ab.install(); import UnityPy
ROOT = r"D:\Desktop\ExAstris"
for f in [r"raw\apk_ab\assets\data\skill.ab", r"raw\apk_ab\assets\res\scriptableobjects\gameplay.ab"]:
    env = UnityPy.load(os.path.join(ROOT, f))
    c = collections.Counter(o.type.name for o in env.objects)
    print("==", os.path.basename(f), dict(c))
    for o in env.objects:
        if o.type.name == "TextAsset":
            try:
                d = o.read(); nm = getattr(d, "m_Name", "")
                data = bytes(d.m_Script)
                print("   TextAsset", nm, len(data), data[:80])
            except Exception as e:
                print("   TextAsset err", e)
