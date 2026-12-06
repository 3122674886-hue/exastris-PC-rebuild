import sys, struct, json
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs"); sys.path.insert(0, r"D:\Desktop\ExAstris\work")
import exa_ab; exa_ab.install(); import UnityPy
import mdata, sodecode
ROOT = r"D:\Desktop\ExAstris"
m = mdata.Meta(); by={}
for i in range(m.n_types): by.setdefault(m.name(i),i)
dec = sodecode.Decoder(m, 4)
env = UnityPy.load(ROOT + r"\raw\apk_ab\assets\res\scriptableobjects\xnode.ab")
scripts = {}
for o in env.objects:
    if o.type.name == "MonoScript":
        try:
            d = o.read(); scripts[o.path_id] = (d.m_ClassName, getattr(d,"m_Namespace","") or "")
        except Exception: pass
for o in env.objects:
    if o.type.name != "MonoBehaviour": continue
    raw = o.get_raw_data()
    pid, = struct.unpack_from("<q", raw, 20)
    cn, ns = scripts.get(pid, (None, ""))
    if cn != "MathNode": continue
    nlen, = struct.unpack_from("<i", raw, 28)
    start = (32 + nlen + 3) & ~3
    body = raw[start:]
    tidx = by[ns + "." + cn]
    ports_field = [f for f in m.fields(tidx) if f[0] == "ports"]
    nf = [f for f in dec.fields_of_all(tidx) if f[0] == "ports"][0]
    for off in (12, 16, 20, 24):
        r = sodecode.Reader(body, 4); r.o = off
        try:
            v = dec.decode_value(r, nf[1], 0, "ports")
            print("off", off, "consumed to", r.o, "of", len(body), json.dumps(v, ensure_ascii=False)[:220])
        except Exception as e:
            print("off", off, "ERR", str(e)[:90], "at", r.o)
    break
