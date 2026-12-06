import sys, struct
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs")
sys.path.insert(0, r"D:\Desktop\ExAstris\work")
import exa_ab
exa_ab.install()
import UnityPy

p = r"D:\Desktop\ExAstris\raw\apk_ab\assets\artres\gatherables\meshes\ms_dandelion.fbx.ab"
env = UnityPy.load(p)
for o in env.objects:
    d = o.get_raw_data() if hasattr(o, "get_raw_data") else None
    print(o.type.name, o.byte_size, "raw len", len(d) if d else None)
    if d:
        print("  head:", d[:48].hex(" "))
        print("  ascii:", "".join(chr(b) if 32 <= b < 127 else "." for b in d[:48]))
