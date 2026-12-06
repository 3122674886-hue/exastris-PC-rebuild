import sys, struct
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs"); sys.path.insert(0, r"D:\Desktop\ExAstris\work")
import exa_ab; exa_ab.install(); import UnityPy
p = r"D:\Desktop\ExAstris\raw\apk_ab\assets\artres\gatherables\ac_gatherable_sprayflower.controller.ab"
import glob
c = [x for x in glob.glob(r"D:\Desktop\ExAstris\raw\apk_ab\assets\**\ac_gatherable_sprayflower.controller.ab", recursive=True)]
p = c[0]
env = UnityPy.load(p)
for o in env.objects:
    if o.type.name != "AnimationClip":
        continue
    raw = o.get_raw_data()
    L = struct.unpack_from("<i", raw, 0)[0]
    off = (4 + L + 3) & ~3
    print("size", len(raw), "name", raw[4:4+L].decode("utf-8","replace"), "body@", off)
    print("first 12 ints:", [struct.unpack_from("<i", raw, off + i*4)[0] for i in range(12)])
    print("float@+64..80:", [round(struct.unpack_from("<f", raw, off+64+i*4)[0],3) for i in range(4)])
    break
