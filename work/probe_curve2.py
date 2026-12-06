import sys, os, struct, glob
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs"); sys.path.insert(0, r"D:\Desktop\ExAstris\work")
import exa_ab; exa_ab.install(); import UnityPy
ROOT = r"D:\Desktop\ExAstris"
env = UnityPy.load(ROOT + r"\raw\apk_ab\assets\res\scriptableobjects\dialogue.ab")
scripts = {}
for o in env.objects:
    if o.type.name == "MonoScript":
        try:
            d = o.read(); scripts[o.path_id] = d.m_ClassName
        except Exception: pass
for o in env.objects:
    if o.type.name != "MonoBehaviour": continue
    raw = o.get_raw_data()
    pid, = struct.unpack_from("<q", raw, 20)
    if scripts.get(pid) != "LipAnimCurve": continue
    nlen, = struct.unpack_from("<i", raw, 28)
    start = (32 + nlen + 3) & ~3
    body = raw[start:]
    print("body", len(body))
    for i in range(0, len(body), 4):
        w, = struct.unpack_from("<i", body, i)
        f, = struct.unpack_from("<f", body, i)
        print("%4d  %08x  int=%11d  f=%12.6g" % (i, w & 0xFFFFFFFF, w, f))
    break
