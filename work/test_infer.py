import sys, os, struct, glob, json
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs"); sys.path.insert(0, r"D:\Desktop\ExAstris\work")
import exa_ab; exa_ab.install(); import UnityPy
import mdata, sodecode, layout
ROOT = r"D:\Desktop\ExAstris"
m = mdata.Meta(); by={}
for i in range(m.n_types): by.setdefault(m.name(i),i)
dec = sodecode.Decoder(m, 4); inf = layout.Inferencer(dec)
env = UnityPy.load(ROOT + r"\raw\apk_ab\assets\res\scriptableobjects\xnode.ab")
scripts = {}
for o in env.objects:
    if o.type.name == "MonoScript":
        try:
            d = o.read(); scripts[o.path_id] = d.m_ClassName
        except Exception: pass
targets = {"CompareIntNode", "MathNode"}
done = 0
for o in env.objects:
    if o.type.name != "MonoBehaviour": continue
    raw = o.get_raw_data()
    pid, = struct.unpack_from("<q", raw, 20)
    cn = scripts.get(pid)
    if cn not in targets: continue
    nlen, = struct.unpack_from("<i", raw, 28)
    start = (32 + nlen + 3) & ~3
    body = raw[start:]
    tidx = by.get(cn) or by.get([k for k in by if k.endswith("."+cn)][0])
    vals, mask = inf.infer(body, tidx)
    name = raw[32:32+nlen].decode("utf-8", "replace")
    print(cn, name, "size", len(body), "nodes", inf.nodes, "->", "OK" if vals is not None else "FAIL",
          json.dumps(vals, ensure_ascii=False)[:160] if vals else "")
    done += 1
    if done >= 6: break
