"""Export ScriptableObject (MonoBehaviour) instances to JSON using metadata field order."""
import sys, os, glob, json, struct, time, collections

sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs")
sys.path.insert(0, r"D:\Desktop\ExAstris\work")
import exa_ab; exa_ab.install()
import UnityPy
import mdata, sodecode

ROOT = r"D:\Desktop\ExAstris"
DEST = os.path.join(ROOT, r"out\gamedata\so")


def safe(s):
    return "".join(ch if (ch.isalnum() or ch in "._-") else "_" for ch in s)[:80]


def main():
    meta = mdata.Meta()
    by = {}
    for i in range(meta.n_types):
        by.setdefault(meta.name(i), i)
    gmap = {}
    gp = os.path.join(ROOT, r"work\scripts_map.json")
    if os.path.exists(gp):
        gmap = json.load(open(gp, encoding="utf-8"))

    files = sorted(glob.glob(ROOT + r"\raw\apk_ab\assets\res\scriptableobjects\*.ab"))
    files += sorted(glob.glob(ROOT + r"\raw\files\Download\ab\assets\res\scriptableobjects\*.ab"))
    files += sorted(glob.glob(ROOT + r"\raw\apk_ab\assets\data\*.ab"))

    stats = collections.Counter()
    t0 = time.time()
    per_class = collections.Counter()
    for p in files:
        try:
            env = UnityPy.load(p)
        except Exception:
            stats["bundle_fail"] += 1
            continue
        rel = os.path.relpath(p, ROOT).replace("\\", "/")
        scripts = {}
        for o in env.objects:
            if o.type.name == "MonoScript":
                try:
                    d = o.read()
                    scripts[o.path_id] = d.m_ClassName
                except Exception:
                    pass
        for o in env.objects:
            if o.type.name != "MonoBehaviour":
                continue
            raw = o.get_raw_data()
            if len(raw) < 32:
                continue
            pid, = struct.unpack_from("<q", raw, 20)
            cn = scripts.get(pid) or gmap.get(str(o.path_id), [None])[0] if gmap else scripts.get(pid)
            if not cn:
                stats["noclass"] += 1
                continue
            tidx = by.get(cn)
            if tidx is None:
                cand = [k for k in by if k.endswith("." + cn)]
                tidx = by[cand[0]] if len(cand) == 1 else None
            if tidx is None:
                stats["nocls_meta"] += 1
                continue
            nlen, = struct.unpack_from("<i", raw, 28)
            if nlen < 0 or nlen > 1000 or 32 + nlen > len(raw):
                stats["badname"] += 1
                continue
            name = raw[32:32 + nlen].decode("utf-8", "replace")
            start = (32 + nlen + 3) & ~3
            body = raw[start:]
            dec = sodecode.Decoder(meta, 4)
            r = sodecode.Reader(body, 4)
            outdir = os.path.join(DEST, cn)
            os.makedirs(outdir, exist_ok=True)
            try:
                val = dec.decode_class(r, tidx)
                rec = {"_bundle": rel, "_class": cn, "_name": name, "_consumed": r.o, "_size": len(body), "data": val}
                fn = os.path.join(outdir, safe(name) + "_" + str(o.path_id) + ".json")
                json.dump(rec, open(fn, "w", encoding="utf-8"), ensure_ascii=False, indent=1)
                stats["ok" if r.o == len(body) else "partial"] += 1
                per_class[cn] += 1
            except Exception as e:
                stats["err"] += 1
                os.makedirs(os.path.join(DEST, "_errors"), exist_ok=True)
                fn = os.path.join(DEST, "_errors", safe(cn) + "_" + str(o.path_id) + ".json")
                json.dump({"_bundle": rel, "_class": cn, "_name": name, "error": str(e)[:200],
                           "_hex": body[:256].hex()}, open(fn, "w", encoding="utf-8"), ensure_ascii=False)
    print(dict(stats), "%.0fs" % (time.time() - t0))
    print("classes:", len(per_class))
    for k, v in per_class.most_common(15):
        print("  ", v, k)


if __name__ == "__main__":
    main()
