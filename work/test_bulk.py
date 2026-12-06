import sys, os, glob, struct, collections, json
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs"); sys.path.insert(0, r"D:\Desktop\ExAstris\work")
import exa_ab; exa_ab.install(); import UnityPy
import mdata, sodecode
m = mdata.Meta(); by = {}
for i in range(m.n_types): by.setdefault(m.name(i), i)
ROOT = r"D:\Desktop\ExAstris"
stats = collections.Counter(); errs = collections.Counter(); okcls = collections.Counter()
files = sorted(glob.glob(ROOT + r"\raw\apk_ab\assets\res\scriptableobjects\*.ab")) + sorted(glob.glob(ROOT + r"\raw\files\Download\ab\assets\res\scriptableobjects\*.ab"))
for p in files:
    try: env = UnityPy.load(p)
    except Exception: continue
    scripts = {}
    for o in env.objects:
        if o.type.name == "MonoScript":
            try:
                d = o.read(); scripts[o.path_id] = d.m_ClassName
            except Exception: pass
    for o in env.objects:
        if o.type.name != "MonoBehaviour": continue
        raw = o.get_raw_data()
        if len(raw) < 32: continue
        pid, = struct.unpack_from("<q", raw, 20)
        cn = scripts.get(pid)
        tidx = by.get(cn) if cn else None
        if tidx is None: stats["noclass"] += 1; continue
        nlen, = struct.unpack_from("<i", raw, 28)
        if nlen < 0 or nlen > 1000: stats["badname"] += 1; continue
        start = (32 + nlen + 3) & ~3
        body = raw[start:]
        dec = sodecode.Decoder(m, 4); r = sodecode.Reader(body, 4)
        try:
            dec.decode_class(r, tidx)
            if r.o == len(body):
                stats["ok"] += 1; okcls[cn] += 1
            else:
                stats["short"] += 1; errs["short:" + cn] += 1
        except Exception as e:
            stats["err"] += 1; errs["%s|%s" % (cn, str(e)[:40])] += 1
print(dict(stats))
print("top errs:")
for k, v in errs.most_common(12): print("  ", v, k)
print("top ok:")
for k, v in okcls.most_common(8): print("  ", v, k)
