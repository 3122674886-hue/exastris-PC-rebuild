import sys, traceback
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs")
sys.path.insert(0, r"D:\Desktop\ExAstris\work")
import exa_ab
exa_ab.install()
import UnityPy

p = r"D:\Desktop\ExAstris\raw\apk_ab\assets\artres\gatherables\meshes\ms_dandelion.fbx.ab"
env = UnityPy.load(p)
o = [x for x in env.objects if x.type.name == "Mesh"][0]
st = o.serialized_type
print("class_id", st.class_id, "node?", bool(st.node))
node = o.node if hasattr(o, "node") else None
print("obj node:", node)
try:
    d = o.read_typetree()
    print("ok", list(d)[:8])
except Exception:
    traceback.print_exc()

# inspect the typetree used
from UnityPy.helpers.Tpk import get_typetree_node
from UnityPy.enums import ClassIDType
n = get_typetree_node(ClassIDType.Mesh, o.version)
print("TPK node:", n)
