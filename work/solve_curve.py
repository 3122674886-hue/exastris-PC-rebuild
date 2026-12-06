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
bodies = []
for o in env.objects:
    if o.type.name != "MonoBehaviour": continue
    raw = o.get_raw_data()
    if len(raw) < 40: continue
    pid, = struct.unpack_from("<q", raw, 20)
    if scripts.get(pid) != "LipAnimCurve": continue
    nlen, = struct.unpack_from("<i", raw, 28)
    start = (32 + nlen + 3) & ~3
    bodies.append(raw[start:])
print("bodies", len(bodies))
for S in range(12, 41):
    for T in (12, 8, 0):
        good = 0
        for body in bodies:
            try:
                cnt, = struct.unpack_from("<i", body, 0)
                if not (1 <= cnt <= 64): break
                o = 4
                for _ in range(cnt):
                    nk, = struct.unpack_from("<i", body, o)
                    if not (0 <= nk <= 200): raise ValueError
                    o += 4 + nk * S
                    if o + T > len(body): raise ValueError
                    o += T
                if o == len(body):
                    good += 1
            except Exception:
                pass
        if good > len(bodies) * 0.5:
            print("S=%d T=%d good=%d/%d" % (S, T, good, len(bodies)))
