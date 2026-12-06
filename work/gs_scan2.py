import sys, os, glob, struct, collections, json
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs")
sys.path.insert(0, r"D:\Desktop\ExAstris\work")
import exa_ab; exa_ab.install()
import UnityPy
ROOT = r"D:\Desktop\ExAstris"
alls = sorted(glob.glob(ROOT + r"\raw\files\Download\ab\assets\res\scriptableobjects\**\*.ab", recursive=True))
print("so bundles", len(alls))
cnt = collections.Counter()
for p in alls:
    try:
        env = UnityPy.load(p)
    except Exception:
        continue
    scripts = {}
    for o in env.objects:
        if o.type.name == "MonoScript":
            try:
                d = o.read(); scripts[o.path_id] = d.m_ClassName
            except Exception: pass
        elif o.type.name == "MonoBehaviour":
            raw = o.get_raw_data()
            if len(raw) >= 28:
                pid, = struct.unpack_from("<q", raw, 20)
                if pid in scripts: cnt[scripts[pid]] += 1
print("distinct", len(cnt))
for name, n in cnt.most_common(50):
    print("%6d  %s" % (n, name))
json.dump(dict(cnt), open(ROOT + r"\work\gs_so_classes.json", "w", encoding="utf-8"), ensure_ascii=False, indent=0)
