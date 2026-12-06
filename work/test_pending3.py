import sys, os, json, traceback
WORK = r"D:\Desktop\ExAstris\work"
sys.path.insert(0, WORK)
import export

jobs = sorted(export.collect())
pend = [(j, export.bundle_dir(j[1])) for j in jobs
        if not os.path.exists(os.path.join(export.bundle_dir(j[1]), ".done"))]
print("pending:", len(pend))
j, bdir = pend[0]
print("rel:", j[1])
print("src:", j[0], os.path.exists(j[0]))
print("bdir:", bdir, "exists:", os.path.isdir(bdir))
if os.path.isdir(bdir):
    print("  contents:", os.listdir(bdir)[:5])
    print("  has .done:", os.path.exists(os.path.join(bdir, ".done")))
t0 = __import__("time").time()
st = export.process(j)
print("processed in %.2fs" % (__import__("time").time() - t0), "files=", st.get("files"), "errs=", st.get("errors", [])[:2])
print("marker now:", os.path.exists(os.path.join(bdir, ".done")))
