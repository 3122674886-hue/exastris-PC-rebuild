import sys, os, struct, glob
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs"); sys.path.insert(0, r"D:\Desktop\ExAstris\work")
import exa_ab; exa_ab.install(); import UnityPy
ROOT = r"D:\Desktop\ExAstris"
best = []
for p in sorted(glob.glob(ROOT + r"\raw\apk_ab\assets\res\scriptableobjects\*.ab")):
    try: env = UnityPy.load(p)
    except Exception: continue
    scripts = {}
    for o in env.objects:
        if o.type.name == "MonoScript":
            try:
                d = o.read(); scripts[o.path_id] = d.m_ClassName
            except Exception: pass
    for o in env.objects:
        if o.type.name != "MonoBehaviour": continue
        raw = o.get_raw_data()
        if len(raw) < 40: continue
        pid, = struct.unpack_from("<q", raw, 20)
        if scripts.get(pid) != "LipAnimCurve": continue
        nlen, = struct.unpack_from("<i", raw, 28)
        start = (32 + nlen + 3) & ~3
        body = raw[start:]
        cnt, = struct.unpack_from("<i", body, 0)
        best.append((len(body), cnt, body, raw[32:32+nlen].decode('utf-8','replace')))
best.sort()
for L, cnt, body, name in best[:3]:
    print("==", name, "len", L, "count", cnt)
    print("  ", body.hex())
