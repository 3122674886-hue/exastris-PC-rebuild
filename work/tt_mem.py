import sys, time
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs"); sys.path.insert(0, r"D:\Desktop\ExAstris\work")
from TypeTreeGeneratorAPI import TypeTreeGenerator
so = open(r"D:\Desktop\ExAstris\work\native\libil2cpp_patched.so", "rb").read()
md = open(r"D:\Desktop\ExAstris\work\mem_meta\global-metadata.dat", "rb").read()
print("so", len(so), "md", len(md))
t0 = time.time()
g = TypeTreeGenerator("2020.3.45f1")
try:
    g.load_il2cpp(so, md)
    print("loaded il2cpp in %.1fs" % (time.time() - t0))
except Exception as e:
    print("FAIL", type(e).__name__, str(e)[:200])
    raise SystemExit
for cls in ("ChatterDialogueTree", "MathNode", "AnimationClip"):
    try:
        n = g.get_nodes("Assembly-CSharp.dll", cls)
        print(cls, "nodes:", len(n) if n else n)
    except Exception as e:
        print(cls, "ERR", type(e).__name__, str(e)[:120])
