import sys, struct, collections, os
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs")
sys.path.insert(0, r"D:\Desktop\ExAstris\work")
import exa_ab; exa_ab.install()
import UnityPy
import mdata

m = mdata.Meta()
by_name = {}
for i in range(m.n_types):
    by_name.setdefault(m.name(i), i)

ROOT = r"D:\Desktop\ExAstris"
for f in [r"raw\apk_ab\assets\data\skill.ab", r"raw\apk_ab\assets\res\scriptableobjects\gameplay.ab", r"raw\apk_ab\assets\res\scriptableobjects\config.ab"]:
    p = os.path.join(ROOT, f)
    env = UnityPy.load(p)
    scripts = {}
    for o in env.objects:
        if o.type.name == "MonoScript":
            try:
                d = o.read(); scripts[o.path_id] = d.m_ClassName
            except Exception: pass
    cnt = collections.Counter()
    for o in env.objects:
        if o.type.name != "MonoBehaviour": continue
        raw = o.get_raw_data()
        if len(raw) < 28: continue
        pid, = struct.unpack_from("<q", raw, 20)
        cnt[scripts.get(pid, "?")] += 1
    print("==", os.path.basename(f), sum(cnt.values()), "objects")
    for k, v in cnt.most_common(12):
        i = by_name.get(k)
        nf = len(m.fields(i)) if i is not None else -1
        print("   %5d  %-42s fields=%d" % (v, k, nf))
