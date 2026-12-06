import sys, os, collections
WORK = r"D:\Desktop\ExAstris\work"
sys.path.insert(0, WORK)
import export

jobs = sorted(export.collect())
c = collections.Counter()
for j in jobs:
    bdir = export.bundle_dir(j[1])
    state = "done" if os.path.exists(os.path.join(bdir, ".done")) else (
        "skip" if os.path.exists(os.path.join(bdir, ".skip")) else "todo")
    c[(j[1].split("\\")[0].split("/")[0], state)] += 1
for k, v in sorted(c.items()):
    print(k, v)
# index parity of todo
idx = [i for i, j in enumerate(jobs)
       if not os.path.exists(os.path.join(export.bundle_dir(j[1]), ".done"))]
print("todo count:", len(idx), "first:", idx[:5], "mod3:", collections.Counter(i % 3 for i in idx))
