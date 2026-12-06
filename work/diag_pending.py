import sys, os
WORK = r"D:\Desktop\ExAstris\work"
sys.path.insert(0, WORK)
import export

jobs = sorted(export.collect())
pend = []
for j in jobs:
    bdir = export.bundle_dir(j[1])
    if not os.path.exists(os.path.join(bdir, ".done")) and not os.path.exists(os.path.join(bdir, ".skip")):
        pend.append((j, bdir))
print("pending:", len(pend))
with_files = [p for p in pend if os.path.isdir(p[1]) and os.listdir(p[1])]
print("pending but dir has content:", len(with_files))
for j, bdir in with_files[:5]:
    print("  ", j[1])
    for f in os.listdir(bdir)[:4]:
        print("      ", f)
for j, bdir in pend[:3]:
    print("sample pending:", j[1])
    print("   dir exists:", os.path.isdir(bdir))
