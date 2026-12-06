import sys
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs")
sys.path.insert(0, r"D:\Desktop\ExAstris\work")
import exa_ab
exa_ab.install()
import UnityPy

p = r"D:\Desktop\ExAstris\raw\apk_ab\assets\artres\gatherables\meshes\ms_dandelion.fbx.ab"
env = UnityPy.load(p)
for o in env.objects:
    print(o.type.name, "pid", o.path_id, "byte_start", o.byte_start, "byte_size", o.byte_size,
          "tree", "yes" if o.serialized_type.node else "NO")
sf = None
for o in env.objects:
    sf = o.assets_file
    break
print("file size on disk", __import__("os").path.getsize(p))
print("sf header", sf.header.version, sf.header.data_offset if hasattr(sf.header, "data_offset") else "?")
print("name:", sf.name if hasattr(sf, "name") else "?")
print("objects count", len(sf.objects))
