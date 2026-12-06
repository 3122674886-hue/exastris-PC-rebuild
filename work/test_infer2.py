import sys, os, struct, json, time
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs"); sys.path.insert(0, r"D:\Desktop\ExAstris\work")
import exa_ab; exa_ab.install(); import UnityPy
import mdata, sodecode, layout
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
    full = (ns + "." + cn) if ns else cn
    tidx = by.get(full)
    nlen, = struct.unpack_from("<i", raw, 28)
    start = (32 + nlen + 3) & ~3
    body = raw[start:]
    cands = dec.fields_of_all(tidx)
    print("full", full, "tidx", tidx, "cands", [(f[0], m.type_name(f[1])) for f in cands], "body", len(body))
    inf = layout.Inferencer(dec)
    t0 = time.time()
    vals, mask = inf.infer(body, tidx, max_nodes=200000)
    print("  %.1fs nodes=%d ->" % (time.time()-t0, inf.nodes), "OK" if vals is not None else "FAIL", json.dumps(vals, ensure_ascii=False)[:200] if vals else "")
    break
