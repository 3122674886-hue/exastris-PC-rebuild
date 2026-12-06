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
    r = sodecode.Reader(body, 4); r.o = 20
    npd = by["NodePortDictionary"]
    fk = [f for f in m.fields(npd) if f[0] == "keys"][0]
    fv = [f for f in m.fields(npd) if f[0] == "values"][0]
    try:
        keys = dec.decode_value(r, fk[1], 0, "keys")
        print("keys", keys, "now at", r.o)
    except Exception as e:
        print("keys ERR", e); raise SystemExit
    try:
        vals = dec.decode_value(r, fv[1], 0, "values")
        print("values ok, at", r.o, json.dumps(vals, ensure_ascii=False)[:300])
    except Exception as e:
        print("values ERR", type(e).__name__, str(e)[:120], "at", r.o)
        npo = by["XNode.NodePort"]
        print("NodePort fields:")
        for f in m.fields(npo):
            d,a,sw = m.type_of_index(f[1])
            extra = ""
            if sw == 0x15:
                b, ar = dec.generic_info(d)
                extra = " base=%s args=%s" % (b, [(m.name(x) if 0<=x<m.n_types else hex(x)) for x in ar])
            print("   ", f[0], "sw=%#x" % sw, m.type_name(f[1]), extra)
    break
