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

PAD = {"v": 4}


def port(r, pad, depth=0):
    d = {}
    d["field"] = r.string()
    d["node"] = r.pptr()
    d["type"] = r.string()
    n = r.i32()
    conns = []
    for _ in range(max(0, min(n, 64))):
        c = {"field": r.string(), "node": r.pptr()}
        k = r.i32()
        c["reroute"] = [r.f32() for _ in range(2 * max(0, min(k, 256)))]
        conns.append(c)
    d["dir"] = r.i32(); d["ctype"] = r.i32(); d["tcons"] = r.i32(); d["dyn"] = r.u8()
    if pad:
        r.pad(4)
    return d


def portdict(r, pad):
    nk = r.i32(); keys = [r.string() for _ in range(max(0, min(nk, 256)))]
    nv = r.i32(); vals = [port(r, pad) for _ in range(max(0, min(nv, 256)))]
    return {"keys": keys, "values": vals}


env = UnityPy.load(r"D:\Desktop\ExAstris\raw\apk_ab\assets\res\scriptableobjects\xnode.ab")
sc = {}
for o in env.objects:
    if o.type.name == "MonoScript":
        try:
            d = o.read(); sc[o.path_id] = d.m_ClassName
        except Exception:
            pass

bodies = []
for o in env.objects:
    if o.type.name != "MonoBehaviour":
        continue
    raw = o.get_raw_data()
    pid, = struct.unpack_from("<q", raw, 20)
    if sc.get(pid) != "SwitchConditionNode":
        continue
    L, = struct.unpack_from("<i", raw, 28)
    bodies.append(raw[((32 + L + 3) & ~3):])

print("samples", len(bodies))
for pad in (4, 0):
    exact = 0
    resid = {}
    for b in bodies[:60]:
        r = sodecode.Reader(b, 4)
        r.o = 20
        try:
            portdict(r, pad)
        except Exception:
            resid["err"] = resid.get("err", 0) + 1
            continue
        d = len(b) - r.o
        resid[d] = resid.get(d, 0) + 1
        if d == 12:
            exact += 1
    print("pad" if pad else "nopad", "exact", exact, "resid", sorted(resid.items(), key=lambda x: -x[1])[:5])
