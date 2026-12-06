import sys, struct, glob
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs"); sys.path.insert(0, r"D:\Desktop\ExAstris\work")
import exa_ab; exa_ab.install(); import UnityPy
import mdata, sodecode

ROOT = r"D:\Desktop\ExAstris"
m = mdata.Meta(); by = {}
for i in range(m.n_types): by.setdefault(m.name(i), i)
dec = sodecode.Decoder(m, 4)
TARGET = "AI.DialogueTrees.CustomGraph.ChatterDialogueTree"
SHORT = TARGET.split(".")[-1]
tidx = by[TARGET]

def scripts_of(env):
    s = {}
    for o in env.objects:
        if o.type.name == "MonoScript":
            try:
                d = o.read(); s[o.path_id] = d.m_ClassName
            except Exception: pass
    return s

for p in glob.glob(ROOT + r"\raw\apk_ab\assets\res\scriptableobjects\*.ab"):
    env = UnityPy.load(p)
    sc = scripts_of(env)
    for o in env.objects:
        if o.type.name != "MonoBehaviour": continue
        raw = o.get_raw_data()
        pid, = struct.unpack_from("<q", raw, 20)
        if sc.get(pid) != SHORT: continue
        L, = struct.unpack_from("<i", raw, 28)
        body = raw[((32 + L + 3) & ~3):]
        print("file", p.split("\\")[-1], "body", len(body))
        fields = dec.fields_of(tidx)
        r = sodecode.Reader(body, 4)
        for (fname, fti, _tok) in fields:
            start = r.o
            try:
                v = dec.decode_value(r, fti, 0, fname)
                mark = "ok"
            except Exception as e:
                mark = "ERR %s" % str(e)[:60]
            print("  %-26s %5d -> %5d  %s" % (fname, start, r.o, mark))
            if mark.startswith("ERR"):
                break
        raise SystemExit
