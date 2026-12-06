import sys, os, json, struct
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs"); sys.path.insert(0, r"D:\Desktop\ExAstris\work")
import exa_ab; exa_ab.install(); import UnityPy
import mdata, sodecode
m = mdata.Meta(); by={}
for i in range(m.n_types): by.setdefault(m.name(i), i)
tidx = by["XNode.CommonNode.MathNode"]
ROOT = r"D:\Desktop\ExAstris"
for rel in [r"raw\apk_ab\assets\res\scriptableobjects\xnode.ab"]:
    env = UnityPy.load(os.path.join(ROOT, rel))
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
        if len(raw) < 32: continue
        pid, = struct.unpack_from("<q", raw, 20)
        if scripts.get(pid) != "MathNode": continue
        nlen, = struct.unpack_from("<i", raw, 28)
        start = (32 + nlen + 3) & ~3
        body = raw[start:]
        r = sodecode.Reader(body, 4)
        dec = sodecode.Decoder(m, 4)
        try:
            val = dec.decode_value(r, None, 0) if False else dec.decode_class(r, tidx)
            print("name", raw[32:32+nlen].decode('utf-8','replace'), "len", len(body), "consumed", r.o, json.dumps(val, ensure_ascii=False))
        except Exception as e:
            print("ERR", e, body.hex())
        shown += 1
        if shown >= 6: break
