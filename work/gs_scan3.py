import sys, os, glob, struct, collections, json
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs")
sys.path.insert(0, r"D:\Desktop\ExAstris\work")
import exa_ab; exa_ab.install()
import UnityPy
ROOT = r"D:\Desktop\ExAstris"
pat = [ROOT + r"\raw\**\assets\data\*.ab", ROOT + r"\raw\**\assets\res\scriptableobjects\**\*.ab"]
files = []
for p in pat: files += glob.glob(p, recursive=True)
files = sorted(set(files))
print("files", len(files))
for f in files:
    print(" ", os.path.relpath(f, ROOT), os.path.getsize(f))
cnt = collections.Counter()
for f in files:
    try:
        env = UnityPy.load(f)
    except Exception as e:
        print(" load fail", f, e); continue
    scripts = {}
    n_mb = 0
    for o in env.objects:
        if o.type.name == "MonoScript":
            try:
                d = o.read(); scripts[o.path_id] = d.m_ClassName
            except Exception: pass
        elif o.type.name == "MonoBehaviour":
            n_mb += 1
            raw = o.get_raw_data()
            if len(raw) >= 28:
                pid, = struct.unpack_from("<q", raw, 20)
                cnt[scripts.get(pid, "?")] += 1
print("classes", len(cnt), "objects", sum(cnt.values()))
for k, v in cnt.most_common(30): print("%6d %s" % (v, k))
