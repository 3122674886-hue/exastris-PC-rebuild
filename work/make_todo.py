"""Freeze the current pending-bundle list so N workers shard the same ordering."""
import sys, os, json
WORK = r"D:\Desktop\ExAstris\work"
sys.path.insert(0, WORK)
import export

jobs = sorted(export.collect())
pend = [list(j) for j in jobs
        if not os.path.exists(os.path.join(export.bundle_dir(j[1]), ".done"))
        and not os.path.exists(os.path.join(export.bundle_dir(j[1]), ".skip"))]
dest = os.path.join(r"D:\Desktop\ExAstris\out\logs", "todo_list.json")
with open(dest, "w", encoding="utf-8") as f:
    json.dump(pend, f)
print(f"frozen {len(pend)} pending bundles -> {dest}")
