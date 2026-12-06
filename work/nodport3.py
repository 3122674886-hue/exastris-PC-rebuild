import sys, struct
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs"); sys.path.insert(0, r"D:\Desktop\ExAstris\work")
import exa_ab; exa_ab.install(); import UnityPy

class R:
    def __init__(s, b, o=0): s.b=b; s.o=o
    def u8(s): v=s.b[s.o]; s.o+=1; return v
    def i32(s): v=struct.unpack_from("<i", s.b, s.o)[0]; s.o+=4; return v
    def i64(s): v=struct.unpack_from("<q", s.b, s.o)[0]; s.o+=8; return v
    def f32(s): v=struct.unpack_from("<f", s.b, s.o)[0]; s.o+=4; return v
    def align(s, n=4): s.o = (s.o + n - 1) & ~(n - 1)
    def string(s):
        n = s.i32()
        if n < 0 or n > 4096: raise ValueError("bad strlen %d at %d" % (n, s.o-4))
        v = s.b[s.o:s.o+n].decode("utf-8", "replace"); s.o += n; s.align(4); return v
    def pptr(s):
        fid = s.i32(); pid = s.i64(); return (fid, pid)

def nodeport(r, depth=0):
    if depth > 8: raise ValueError("deep")
    d = {}
    d["field"] = r.string()
    d["node"] = r.pptr()
    d["type"] = r.string()
    n = r.i32()
    if n < 0 or n > 64: raise ValueError("bad conns %d at %d" % (n, r.o-4))
    conns = []
    for _ in range(n):
        c = {"field": r.string(), "node": r.pptr()}
        m = r.i32()
        if m < 0 or m > 512: raise ValueError("bad reroute %d at %d" % (m, r.o-4))
        c["reroute"] = [(r.f32(), r.f32()) for _ in range(m)]
        conns.append(c)
    d["conns"] = conns
    d["dir"] = r.i32(); d["ctype"] = r.i32(); d["tcons"] = r.i32(); d["dyn"] = r.u8(); r.align(4)
    return d

env = UnityPy.load(r"D:\Desktop\ExAstris\raw\apk_ab\assets\res\scriptableobjects\xnode.ab")
scripts = {}
for o in env.objects:
    if o.type.name == "MonoScript":
        try: d=o.read(); scripts[o.path_id]=d.m_ClassName
        except Exception: pass
ok = 0
for o in env.objects:
    if o.type.name != "MonoBehaviour": continue
    raw = o.get_raw_data()
    pid, = struct.unpack_from("<q", raw, 20)
    if scripts.get(pid) != "MathNode": continue
    L, = struct.unpack_from("<i", raw, 28)
    body = raw[((32+L+3)&~3):]
    r = R(body, 20)
    k = r.i32(); keys = [r.string() for _ in range(k)]
    n = r.i32()
    ports = []
    try:
        for i in range(n):
            ports.append(nodeport(r))
    except Exception as e:
        print("ERR", e, "at", r.o, "of", len(body)); continue
    ok += 1
    print("keys", keys, "ports", [p["field"] for p in ports], "conns", [len(p["conns"]) for p in ports], "consumed", r.o, "/", len(body))
print("decoded", ok)
