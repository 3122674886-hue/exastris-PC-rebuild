import sys, os, traceback
WORK = r"D:\Desktop\ExAstris\work"
sys.path.insert(0, WORK)
import export

jobs = sorted(export.collect())
pend = [j for j in jobs if "p_mst_nightbeast_skill02_d02" in j[1]]
print("matches:", len(pend))
for j in pend[:2]:
    print("src:", j[0], "exists:", os.path.exists(j[0]))
    try:
        st = export.process(j)
        print("  ok files=", st.get("files"), "errs=", st.get("errors", [])[:2], "skip=", st.get("skipped"))
        print("  marker now:", os.path.exists(os.path.join(export.bundle_dir(j[1]), ".done")))
    except Exception:
        traceback.print_exc()
        print("  EXCEPTION -> no marker")
