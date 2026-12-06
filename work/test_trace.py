import sys, os, json, struct
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs"); sys.path.insert(0, r"D:\Desktop\ExAstris\work")
import exa_ab; exa_ab.install(); import UnityPy
import mdata, sodecode
m = mdata.Meta()
by = {}
for i in range(m.n_types): by.setdefault(m.name(i), i)
print("FocusArmData fields:")
fa = by.get("FocusArmData")
if fa is not None:
    for f in m.fields(fa): print("   ", f[0], m.type_name(f[1]))
ROOT = r"D:\Desktop\ExAstris"
env = UnityPy.load(os.path.join(ROOT, r"raw\apk_ab\assets\res\scriptableobjects\config.ab"))
for o in env.objects:
    if o.type.name != "MonoBehaviour": continue
    raw = o.get_raw_data()
    nlen, = struct.unpack_from("<i", raw, 28)
    start = (32 + nlen + 3) & ~3
    body = raw[start:]
    dec = sodecode.Decoder(m, 4); r = sodecode.Reader(body, 4)
    print("body", len(body), body[:24].hex())
    for (fname, fti, _tok) in dec.fields_of(by["CameraConfig"]):
        o0 = r.o
        try:
            v = dec.decode_value(r, fti, 0, fname)
            s = json.dumps(v, ensure_ascii=False)
        except Exception as e:
            print("  %-30s ERR %s at %d" % (fname, e, o0)); break
        print("  %-30s %3d->%3d %s" % (fname, o0, r.o, s[:70]))
    print("left", len(body) - r.o, body[r.o:r.o+40].hex())
    break
