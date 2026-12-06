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
shown = 0
for o in env.objects:
    if o.type.name != "MonoBehaviour": continue
    raw = o.get_raw_data()
    pid, = struct.unpack_from("<q", raw, 20)
    if scripts.get(pid) != "LipAnimCurve": continue
    nlen, = struct.unpack_from("<i", raw, 28)
    start = (32 + nlen + 3) & ~3
    body = raw[start:]
    cnt, = struct.unpack_from("<i", body, 0)
    # assume 16-byte keys, 12-byte tail; solve k_i greedily by scanning for tail pattern (3 small ints)
    off = 4
    ks = []
    for ci in range(cnt):
        nk, = struct.unpack_from("<i", body, off)
        if not (0 <= nk < 2000):
            print("  stop: bad nk", nk, "at", off); break
        off += 4 + nk*16
        tail = struct.unpack_from("<3i", body, off)
        ks.append((nk, tail))
        off += 12
    print("name", raw[32:32+nlen].decode('utf-8','replace'), "count", cnt, "curves", ks, "consumed", off, "of", len(body))
    shown += 1
    if shown >= 4: break
