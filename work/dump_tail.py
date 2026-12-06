import sys, struct, glob
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs"); sys.path.insert(0, r"D:\Desktop\ExAstris\work")
import exa_ab; exa_ab.install(); import UnityPy
ROOT = r"D:\Desktop\ExAstris"
def scripts_of(env):
    s = {}
    for o in env.objects:
        if o.type.name == "MonoScript":
            try: d = o.read(); s[o.path_id] = d.m_ClassName
            except Exception: pass
    return s
p = ROOT + r"\raw\apk_ab\assets\res\scriptableobjects\dialogue.ab"
env = UnityPy.load(p); sc = scripts_of(env)
for o in env.objects:
    if o.type.name != "MonoBehaviour": continue
    raw = o.get_raw_data()
    pid, = struct.unpack_from("<q", raw, 20)
    if sc.get(pid) != "ChatterDialogueTree": continue
    L, = struct.unpack_from("<i", raw, 28)
    body = raw[((32 + L + 3) & ~3):]
    print("len", len(body))
    for off in range(2380, len(body), 4):
        w, = struct.unpack_from("<i", body, off)
        f, = struct.unpack_from("<f", body, off)
        print("%4d %08x %12d %10.3f" % (off, w & 0xFFFFFFFF, w, f))
    break
