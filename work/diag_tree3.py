import sys, struct, json, collections, traceback
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs"); sys.path.insert(0, r"D:\Desktop\ExAstris\work")
import exa_ab; exa_ab.install(); import UnityPy
import mdata, sodecode
ROOT = r"D:\Desktop\ExAstris"
m = mdata.Meta(); by = {}
for i in range(m.n_types): by.setdefault(m.name(i), i)
dec = sodecode.Decoder(m, 4)

def scripts_of(env):
    s = {}
    for o in env.objects:
        if o.type.name == "MonoScript":
            try:
                d = o.read(); s[o.path_id] = d.m_ClassName
            except Exception: pass
    return s

target = "AI.DialogueTrees.CustomGraph.ChatterDialogueTree"
shown = 0
import glob
for p in glob.glob(ROOT + r"\raw\apk_ab\assets\res\scriptableobjects\*.ab"):
    env = UnityPy.load(p)
    sc = scripts_of(env)
    for o in env.objects:
        if o.type.name != "MonoBehaviour": continue
        raw = o.get_raw_data()
        pid, = struct.unpack_from("<q", raw, 20)
        cn = sc.get(pid)
        if cn != target: continue
        L, = struct.unpack_from("<i", raw, 28)
        body = raw[((32 + L + 3) & ~3):]
        tidx = by[target.split(".")[-1]] if target.split(".")[-1] in by else by[target]
        fields = dec.fields_of(tidx)
        print("class", target, "body", len(body), "fields", len(fields))
        r = sodecode.Reader(body, 4)
        for (fname, fti, _tok) in fields:
            start = r.o
            try:
                v = dec.decode_value(r, fti, 0, fname)
                mark = "ok"
            except Exception as e:
                mark = "ERR %s" % e
            print("  %-24s %4d -> %4d  %s" % (fname, start, r.o, mark))
            if mark.startswith("ERR"):
                break
        shown += 1
        break
    if shown: break


