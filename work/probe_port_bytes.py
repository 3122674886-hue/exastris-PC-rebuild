import sys, struct
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs"); sys.path.insert(0, r"D:\Desktop\ExAstris\work")
import exa_ab; exa_ab.install(); import UnityPy
ROOT = r"D:\Desktop\ExAstris"
env = UnityPy.load(ROOT + r"\raw\apk_ab\assets\res\scriptableobjects\xnode.ab")
scripts = {}
for o in env.objects:
    if o.type.name == "MonoScript":
        try:
            d = o.read(); scripts[o.path_id] = (d.m_ClassName, getattr(d,"m_Namespace","") or "")
        except Exception: pass
for o in env.objects:
    if o.type.name != "MonoBehaviour": continue
    raw = o.get_raw_data()
    pid, = struct.unpack_from("<q", raw, 20)
    cn, ns = scripts.get(pid, (None, ""))
    if cn != "MathNode": continue
    nlen, = struct.unpack_from("<i", raw, 28)
    body = raw[((32 + nlen + 3) & ~3):]
    print("len", len(body))
    for i in range(52, 200, 4):
        w, = struct.unpack_from("<i", body, i)
        try:
            s = body[i+4:i+4+w].decode("utf-8")
            s = s if all(32 <= ord(c) < 127 for c in s) else None
        except Exception:
            s = None
        print("%3d %08x int=%12d %s" % (i, w & 0xFFFFFFFF, w, ("str:'"+s+"'") if s else ""))
    break
