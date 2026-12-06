import sys, struct, glob, os
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs"); sys.path.insert(0, r"D:\Desktop\ExAstris\work")
import exa_ab; exa_ab.install(); import UnityPy
ROOT = r"D:\Desktop\ExAstris"
cands = glob.glob(ROOT + r"\raw\apk_ab\assets\**\*.ab", recursive=True)
picked = []
for p in cands:
    try:
        env = UnityPy.load(p)
    except Exception:
        continue
    for o in env.objects:
        if o.type.name == "AnimationClip":
            raw = o.get_raw_data()
            picked.append((p, o.path_id, len(raw), raw))
    if len(picked) >= 3:
        break
for p, pid, n, raw in picked[:3]:
    print(os.path.basename(p), "pid", pid, "size", n)
    print("  hex:", raw[:48].hex(" "))
    try:
        L = struct.unpack_from("<i", raw, 0)[0]
        print("  name:", raw[4:4+L].decode("utf-8", "replace") if 0 < L < 200 else None, "len", L)
    except Exception as e:
        print("  name err", e)
