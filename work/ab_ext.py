import os, collections
root = r"D:\Desktop\ExAstris\raw\files\Download\ab"
c = collections.Counter(); sz = collections.Counter()
for d, _, fs in os.walk(root):
    for f in fs:
        ext = os.path.splitext(f)[1].lower() or "(none)"
        p = os.path.join(d, f)
        c[ext] += 1
        try: sz[ext] += os.path.getsize(p)
        except OSError: pass
print("hot-update ab tree:")
for k, v in c.most_common(20):
    print(f"  {k:12s} {v:7d} files  {sz[k]/1e6:9.1f} MB")

# check first 8 bytes of a few non-.ab files
print("\nsample magics:")
seen = set()
for d, _, fs in os.walk(root):
    for f in fs:
        ext = os.path.splitext(f)[1].lower()
        if ext in seen: continue
        seen.add(ext)
        p = os.path.join(d, f)
        with open(p, "rb") as fh: head = fh.read(16)
        print(f"  {ext:12s} {head[:16]!r}")
        if len(seen) > 8: break
    if len(seen) > 8: break
