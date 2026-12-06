import sys, os, glob, struct, collections, json
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs")
sys.path.insert(0, r"D:\Desktop\ExAstris\work")
import exa_ab; exa_ab.install()
import UnityPy

ROOT = r"D:\Desktop\ExAstris"
bundles = sorted(glob.glob(ROOT + r"\raw\files\Download\ab\**\*.ab", recursive=True))
cnt = collections.Counter()
seen = 0
for p in bundles[:600]:
    try:
        env = UnityPy.load(p)
    except Exception:
        continue
    scripts = {}
    mbs = []
    for o in env.objects:
        if o.type.name == "MonoScript":
            try:
                d = o.read()
                scripts[o.path_id] = (getattr(d, "m_ClassName", "") or "", getattr(d, "m_AssemblyName", "") or "")
            except Exception:
                pass
        elif o.type.name == "MonoBehaviour":
            mbs.append(o)
    for o in mbs:
        raw = o.get_raw_data()
        if len(raw) < 28:
            continue
        pid, = struct.unpack_from("<q", raw, 20)
        c = scripts.get(pid)
        if c:
            cnt[c[0] + " (" + c[1].replace(".dll", "") + ")"] += 1
    seen += 1
print("bundles scanned", seen, "distinct classes", len(cnt))
for name, n in cnt.most_common(40):
    print("%6d  %s" % (n, name))
json.dump({k: v for k, v in cnt.items()}, open(ROOT + r"\work\gs_classes.json", "w", encoding="utf-8"), ensure_ascii=False, indent=0)
