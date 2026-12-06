import sys, struct, glob, os, json, collections
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs"); sys.path.insert(0, r"D:\Desktop\ExAstris\work")
import exa_ab; exa_ab.install(); import UnityPy
import mdata, sodecode

ROOT = r"D:\Desktop\ExAstris"
OUT = os.path.join(ROOT, r"out\gamedata\graphs")
m = mdata.Meta()
by = {}
for i in range(m.n_types):
    by.setdefault(m.name(i), i)
dec = sodecode.Decoder(m, 4)

def scripts_of(env):
    s = {}
    for o in env.objects:
        if o.type.name == "MonoScript":
            try:
                d = o.read(); s[o.path_id] = (d.m_ClassName, d.m_Namespace)
            except Exception: pass
    return s

stats = collections.Counter()
saved = 0
for p in glob.glob(ROOT + r"\raw\apk_ab\assets\res\scriptableobjects\*.ab") + glob.glob(ROOT + r"\raw\apk_ab\assets\data\*.ab"):
    try:
        env = UnityPy.load(p)
    except Exception:
        continue
    sc = scripts_of(env)
    for o in env.objects:
        if o.type.name != "MonoBehaviour": continue
        raw = o.get_raw_data()
        try:
            pid, = struct.unpack_from("<q", raw, 20)
            cn, ns = sc.get(pid, (None, None))
            if not cn: continue
            full = (ns + "." + cn) if ns else cn
            tidx = by.get(full)
            if tidx is None: continue
            fields = dec.fields_of(tidx)
            if not fields or fields[0][0] != "_serializedGraph": continue
            L, = struct.unpack_from("<i", raw, 28)
            body = raw[((32 + L + 3) & ~3):]
            r = sodecode.Reader(body, 4)
            txt = r.string()
            stats[full] += 1
            d = os.path.join(OUT, cn)
            os.makedirs(d, exist_ok=True)
            nm = raw[32:32 + L].decode("utf-8", "replace") or ("pid%d" % pid)
            safe = "".join(c if c.isalnum() or c in "._- " else "_" for c in nm)[:80]
            with open(os.path.join(d, safe + ".json"), "w", encoding="utf-8") as f:
                f.write(txt)
            saved += 1
        except Exception:
            stats["__err"] += 1
            continue
print("saved", saved)
for k, v in stats.most_common(20): print("  ", v, k)
