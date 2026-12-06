import sys, os, time
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs")
sys.path.insert(0, r"D:\Desktop\ExAstris\work")
import exa_ab
exa_ab.install()
import UnityPy
from UnityPy.helpers.TypeTreeGenerator import TypeTreeGenerator

t0 = time.time()
gen = TypeTreeGenerator("2020.3.45f1")
il2cpp = open(r"D:\Desktop\ExAstris\work\native\libil2cpp.so", "rb").read()
meta = open(r"D:\Desktop\ExAstris\raw\files\il2cpp\Metadata\global-metadata.dat", "rb").read()
gen.load_il2cpp(il2cpp, meta)
print(f"generator ready in {time.time()-t0:.1f}s")

p = r"D:\Desktop\ExAstris\raw\files\Download\ab\assets\res\maps\c02\hlod\c02_undergroundmarket\hlod0\p_undergroundmarket_rock_hlod_32_rock.prefab.ab"
env = UnityPy.load(p)
env.typetree_generator = gen
for o in env.objects:
    if o.type.name == "MonoBehaviour":
        try:
            d = o.read()
            print("MonoBehaviour read OK:", type(d).__name__, "script:", getattr(d, "m_Script", None))
            print("  keys sample:", list(d.__dict__.keys())[:12] if hasattr(d, "__dict__") else "n/a")
            break
        except Exception as e:
            print("MB read fail:", type(e).__name__, str(e)[:150])
