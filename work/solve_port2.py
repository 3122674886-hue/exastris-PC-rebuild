import sys, struct, glob
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs")
sys.path.insert(0, r"D:\Desktop\ExAstris\work")
import exa_ab; exa_ab.install(); import UnityPy
import mdata, sodecode

m = mdata.Meta()
by = {}
for i in range(m.n_types):
    by.setdefault(m.name(i), i)


def port(r, mode, depth=0):
    if depth > 3:
        raise ValueError("deep")
    d = {"field": r.string(), "node": r.pptr(), "type": r.string()}
    n = r.i32()
    if n < 0 or n > 64:
        raise ValueError("bad conns")
    conns = []
    for _ in range(n):
        c = {"field": r.string(), "node": r.pptr()}
        if mode == "inline":
            c["port"] = port(r, mode, depth + 1)
        k = r.i32()
        if k < 0 or k > 256:
            raise ValueError("bad reroute")
        c["reroute"] = [r.f32() for _ in range(2 * k)]
        conns.append(c)
    d["conns"] = conns
    d["dir"] = r.i32(); d["ctype"] = r.i32(); d["tcons"] = r.i32(); d["dyn"] = r.u8(); r.pad(4)
    return d


def portdict(r, mode):
    nk = r.i32(); keys = [r.string() for _ in range(max(0, min(nk, 256)))]
    nv = r.i32(); vals = [port(r, mode) for _ in range(max(0, min(nv, 256)))]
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

for mode in ("skip", "inline"):
    resid = {}
    for b in bodies[:120]:
        r = sodecode.Reader(b, 4)
        r.o = 20
        try:
            portdict(r, mode)
        except Exception:
            resid["err"] = resid.get("err", 0) + 1
            continue
        d = len(b) - r.o
        resid[d] = resid.get(d, 0) + 1
    print(mode, sorted(resid.items(), key=lambda x: -x[1])[:5])
