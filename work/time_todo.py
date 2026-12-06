import sys, os, time
WORK = r"D:\Desktop\ExAstris\work"
sys.path.insert(0, WORK)
import export

jobs = sorted(export.collect())
todo = []
for i, j in enumerate(jobs):
    if i % 3:
        continue
    bdir = export.bundle_dir(j[1])
    if not os.path.exists(os.path.join(bdir, ".done")) and not os.path.exists(os.path.join(bdir, ".skip")):
        todo.append((i, j))
print("remaining for shard 0/3:", len(todo), "first index", todo[0][0] if todo else None)
for i, j in todo[:5]:
    t = time.time()
    st = export.process(j)
    dt = time.time() - t
    print(f"#{i} {dt:7.2f}s files={st['files']:3d} objs={st['objects']:4d} err={len(st.get('errors', [])):3d} "
          f"{j[1][-70:]}", flush=True)
    if dt > 60:
        print("SLOW - stop")
        break
