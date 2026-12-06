import sys, struct, glob, traceback
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs")
sys.path.insert(0, r"D:\Desktop\ExAstris\work")
import exa_ab; exa_ab.install(); import UnityPy
import mdata, sodecode

ROOT = r"D:\Desktop\ExAstris"
m = mdata.Meta()
by = {}
for i in range(m.n_types):
    by.setdefault(m.name(i), i)
dec = sodecode.Decoder(m, 4)
TARGET = "XNode.CommonNode.SwitchConditionNode"
if TARGET not in by:
    cands = [k for k in by if k.endswith("SwitchConditionNode")]
    print("candidates", cands[:5])
    TARGET = cands[0]
tidx = by[TARGET]


def scripts_of(env):
    s = {}
    for o in env.objects:
        if o.type.name == "MonoScript":
            try:
                d = o.read(); s[o.path_id] = d.m_ClassName
            except Exception:
                pass
    return s


for p in glob.glob(ROOT + r"\raw\apk_ab\assets\res\scriptableobjects\*.ab"):
    env = UnityPy.load(p)
    sc = scripts_of(env)
    for o in env.objects:
        if o.type.name != "MonoBehaviour":
            continue
        raw = o.get_raw_data()
        pid, = struct.unpack_from("<q", raw, 20)
        if sc.get(pid) != "SwitchConditionNode":
            continue
        L, = struct.unpack_from("<i", raw, 28)
        body = raw[((32 + L + 3) & ~3):]
        print("class", TARGET, "body", len(body), "file", p.split("\\")[-1])
        fields = dec.fields_of(tidx)
        print("fields:", [f[0] for f in fields])
        r = sodecode.Reader(body, 4)
        for (fname, fti, _tok) in fields:
            start = r.o
            try:
                dec.decode_value(r, fti, 0, fname)
                mk = "ok"
            except Exception as e:
                mk = "ERR %s" % str(e)[:50]
            print("  %-16s %4d -> %4d  %s" % (fname, start, r.o, mk))
            if mk.startswith("ERR"):
                break
        raise SystemExit

