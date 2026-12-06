import sys, struct
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs"); sys.path.insert(0, r"D:\Desktop\ExAstris\work")
import exa_ab; exa_ab.install(); import UnityPy
env = UnityPy.load(r"D:\Desktop\ExAstris\raw\apk_ab\assets\res\scriptableobjects\xnode.ab")
scripts = {}
for o in env.objects:
    if o.type.name == "MonoScript":
        try: d=o.read(); scripts[o.path_id]=d.m_ClassName
        except Exception: pass
for o in env.objects:
    if o.type.name != "MonoBehaviour": continue
    raw = o.get_raw_data()
    pid, = struct.unpack_from("<q", raw, 20)
    if scripts.get(pid) != "MathNode": continue
    L, = struct.unpack_from("<i", raw, 28)
    body = raw[((32+L+3)&~3):]
    for off in range(176, 340, 4):
        w, = struct.unpack_from("<i", body, off)
        s = None
        if 0 < w < 200:
            chunk = body[off+4:off+4+w]
            try:
                t = chunk.decode("utf-8")
                if all(32 <= ord(c) < 127 for c in t): s = t
            except Exception: pass
        print("%3d %08x %12d %s" % (off, w & 0xFFFFFFFF, w, ("'" + s + "'") if s else ""))
    break
