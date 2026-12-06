import sys, struct, glob
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs")
sys.path.insert(0, r"D:\Desktop\ExAstris\work")
import exa_ab; exa_ab.install(); import UnityPy
import mdata, sodecode

m = mdata.Meta()
by = {}
for i in range(m.n_types):
    by.setdefault(m.name(i), i)
dec = sodecode.Decoder(m, 4)
tidx = by["XNode.CommonNode.MathNode"]
fields = dec.fields_of(tidx)

env = UnityPy.load(r"D:\Desktop\ExAstris\raw\apk_ab\assets\res\scriptableobjects\xnode.ab")
sc = {}
for o in env.objects:
    if o.type.name == "MonoScript":
        try:
            d = o.read(); sc[o.path_id] = d.m_ClassName
        except Exception:
            pass
for o in env.objects:
    if o.type.name != "MonoBehaviour":
        continue
    raw = o.get_raw_data()
    pid, = struct.unpack_from("<q", raw, 20)
    if sc.get(pid) != "MathNode":
        continue
    L, = struct.unpack_from("<i", raw, 28)
    body = raw[((32 + L + 3) & ~3):]
    r = sodecode.Reader(body, 4)
    for (fname, fti, _tok) in fields:
        snap = r.o
        v = dec.decode_value(r, fti, 0, fname)
        print("%-12s %4d -> %4d  %s" % (fname, snap, r.o, type(v).__name__))
        if fname == "ports":
            print("     keys:", (v or {}).get("keys") if isinstance(v, dict) else v)
    break
