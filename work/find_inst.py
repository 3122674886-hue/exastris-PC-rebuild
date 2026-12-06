import sys, os, glob, struct
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs"); sys.path.insert(0, r"D:\Desktop\ExAstris\work")
import exa_ab; exa_ab.install(); import UnityPy
ROOT = r"D:\Desktop\ExAstris"
bundles = sorted(glob.glob(ROOT + r"\raw\files\Download\ab\**\*.ab", recursive=True))
targets = {"SkillNumericalData", "Macro", "CameraConfig", "DataTableBase"}
found = []
for p in bundles[:4000]:
    try:
        env = UnityPy.load(p)
    except Exception:
        continue
    scripts = {}
    mbs = []
    for o in env.objects:
        if o.type.name == "MonoScript":
            try:
                d = o.read(); scripts[o.path_id] = d.m_ClassName
            except Exception: pass
        elif o.type.name == "MonoBehaviour":
            mbs.append(o)
    for o in mbs:
        raw = o.get_raw_data()
        if len(raw) < 28: continue
        pid, = struct.unpack_from("<q", raw, 20)
        cn = scripts.get(pid)
        if cn in targets:
            found.append((os.path.relpath(p, ROOT), cn, o.path_id, len(raw)))
            print("HIT", cn, os.path.basename(p), "len", len(raw))
    if len(found) >= 6:
        break
print("scanned", min(len(bundles), 4000), "hits", len(found))
