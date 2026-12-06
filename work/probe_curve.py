import sys, os, struct
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs"); sys.path.insert(0, r"D:\Desktop\ExAstris\work")
import exa_ab; exa_ab.install(); import UnityPy
ROOT = r"D:\Desktop\ExAstris"
import glob
hits = 0
for p in sorted(glob.glob(ROOT + r"\raw\apk_ab\assets\res\scriptableobjects\*.ab")):
    env = UnityPy.load(p)
    scripts = {}
    for o in env.objects:
        if o.type.name == "MonoScript":
            try:
                d = o.read(); scripts[o.path_id] = d.m_ClassName
            except Exception: pass
    for o in env.objects:
        if o.type.name != "MonoBehaviour": continue
        raw = o.get_raw_data()
        if len(raw) < 44: continue
        pid, = struct.unpack_from("<q", raw, 20)
        if scripts.get(pid) != "LipAnimCurve": continue
        nlen, = struct.unpack_from("<i", raw, 28)
        name = raw[32:32+nlen].decode("utf-8", "replace")
        start = (32 + nlen + 3) & ~3
        body = raw[start:]
        print("==", os.path.basename(p), name, "body", len(body))
        print("  hex", body[:64].hex())
        cnt, = struct.unpack_from("<i", body, 0)
        print("  count", cnt)
        off = 4
        for ci in range(min(cnt, 3)):
            nk, = struct.unpack_from("<i", body, off)
            print("   curve%d numKeys=%d at %d" % (ci, nk, off))
            off += 4
            for k in range(min(max(nk,0), 2)):
                vals = struct.unpack_from("<5f", body, off) if off+20 <= len(body) else None
                print("     key", k, "5f", vals, "raw", body[off:off+20].hex())
                off += 20
            print("     tail3", struct.unpack_from("<3i", body, off) if off+12 <= len(body) else None)
            off += 12
        print("  consumed", off)
        hits += 1
        break
    if hits >= 3: break
