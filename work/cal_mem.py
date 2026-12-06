import sys, os, gc, time
WORK = r"D:\Desktop\ExAstris\work"
sys.path.insert(0, WORK)
import export  # noqa: E402

jobs = sorted(export.collect())
pick = [j for j in jobs[700::1000]][:15]
print("picked", len(pick), "bundles")
for i, job in enumerate(pick, 1):
    st = export.process(job)
    gc.collect()
    ws, commit = export.mem_commit_mb()
    print(f"{i:3d} ws={ws:8.1f}MB commit={commit:8.1f}MB  files={st['files']:3d} types={len(st['types'])}  {job[1][:70]}", flush=True)
