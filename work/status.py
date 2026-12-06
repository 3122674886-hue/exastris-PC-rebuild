import sys, os
WORK = r"D:\Desktop\ExAstris\work"
sys.path.insert(0, WORK)
import export

jobs = sorted(export.collect())
done = skip = todo = 0
todo_bytes = 0
missing = []
for j in jobs:
    bdir = export.bundle_dir(j[1])
    if os.path.exists(os.path.join(bdir, ".done")):
        done += 1
    elif os.path.exists(os.path.join(bdir, ".skip")):
        skip += 1
    else:
        todo += 1
        todo_bytes += os.path.getsize(j[0])
        if len(missing) < 5:
            missing.append(j[1])
print(f"total={len(jobs)} done={done} skip={skip} todo={todo} todo={todo_bytes/1e9:.2f}GB")
for m in missing:
    print("  pending:", m)
