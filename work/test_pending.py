import sys, os, time, traceback
WORK = r"D:\Desktop\ExAstris\work"
sys.path.insert(0, WORK)
import export

jobs = sorted(export.collect())
target = [j for j in jobs if "p_mst_nightbeast_skill05_lod0" in j[1]][0]
print("src:", target[0], os.path.exists(target[0]), os.path.getsize(target[0]) if os.path.exists(target[0]) else -1)
t = time.time()
try:
    env = UnityPy = None
    import UnityPy as U
    env = U.load(target[0])
    print("load ok", time.time() - t, "objs", len(list(env.objects)))
except Exception:
    traceback.print_exc()
st = export.process(target)
print("stats files", st.get("files"), "errors", st.get("errors", [])[:3], "types", st.get("types"))
print("bdir exists:", os.path.isdir(export.bundle_dir(target[1])))
print("marker:", os.path.exists(os.path.join(export.bundle_dir(target[1]), ".done")))
