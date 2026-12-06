import sys, os
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs")
sys.path.insert(0, r"D:\Desktop\ExAstris\work")
import exa_ab
exa_ab.install()

import UnityPy
from UnityPy.files import SerializedFile

paths = [
    r"D:\Desktop\ExAstris\raw\files\Download\ab\assets\res\maps\c02\hlod\c02_undergroundmarket\hlod0\p_undergroundmarket_rock_hlod_32_rock.prefab.ab",
    r"D:\Desktop\ExAstris\raw\files\Download\ab\assets\artres\characters\p_char_hero01_lod0.prefab.ab",
]
for p in paths:
    if not os.path.exists(p):
        print("skip", p); continue
    print("\n###", os.path.basename(p))
    env = UnityPy.load(p)
    for name, f in env.files.items():
        if not isinstance(f, SerializedFile):
            print("  container:", type(f).__name__, name)
            continue
        print(f"  SF v{f.header.version} unity={f.unity_version} objects={len(f.objects)}")
        for oid, o in list(f.objects.items())[:10]:
            tt = getattr(o, "serialized_type", None)
            node = getattr(tt, "node", None) if tt else None
            print(f"    {oid} class={tt.class_id if tt else '?'} node={'yes' if node else 'NO'}")
