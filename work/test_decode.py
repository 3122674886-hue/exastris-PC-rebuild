import sys, os, json
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs"); sys.path.insert(0, r"D:\Desktop\ExAstris\work")
import exa_ab; exa_ab.install(); import UnityPy
import mdata, sodecode
m = mdata.Meta()
by_name = {}
for i in range(m.n_types):
    by_name.setdefault(m.name(i), i)
ROOT = r"D:\Desktop\ExAstris"
env = UnityPy.load(os.path.join(ROOT, r"raw\apk_ab\assets\res\scriptableobjects\config.ab"))
for o in env.objects:
    if o.type.name != "MonoBehaviour":
        continue
    raw = o.get_raw_data()
    nlen, = __import__("struct").unpack_from("<i", raw, 28)
    start = 32 + nlen
    start = (start + 3) & ~3
    body = raw[start:]
    for align in (4, 8):
        dec = sodecode.Decoder(m, align=align)
        r = sodecode.Reader(body, align)
        try:
            val = dec.decode_class(r, by_name["CameraConfig"])
            print("align", align, "consumed", r.o, "of", len(body), "OK" if r.o == len(body) else "MISMATCH")
            if r.o == len(body):
                print(json.dumps(val, ensure_ascii=False)[:500])
                break
        except Exception as e:
            print("align", align, "ERR", type(e).__name__, e, "at", r.o)
