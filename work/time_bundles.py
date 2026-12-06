import sys, os, time
WORK = r"D:\Desktop\ExAstris\work"
sys.path.insert(0, WORK)
import export

jobs = sorted(export.collect())
start = int(sys.argv[1]) if len(sys.argv) > 1 else 7650
n = int(sys.argv[2]) if len(sys.argv) > 2 else 8
sel = [jobs[i] for i in range(start, min(start + n * 3, len(jobs)), 3)]
for j in sel:
    t = time.time()
    st = export.process(j)
    dt = time.time() - t
    print(f"{dt:7.2f}s files={st['files']:3d} objs={st['objects']:4d} err={len(st.get('errors',[])):3d} "
          f"skip={st.get('skipped', False)}  {j[1][-70:]}", flush=True)
    if dt > 30:
        break
