import os, sys, random, collections
sys.path.insert(0, r"D:\Desktop\ExAstris\work")
from mybundle import Bundle, decompress

root = r"D:\Desktop\ExAstris\raw\files\Download\ab"
files = []
for d, _, fs in os.walk(root):
    for f in fs:
        if f.endswith(".ab"):
            p = os.path.join(d, f)
            files.append((os.path.getsize(p), p))
files.sort()
random.seed(7)
sample = files[:3] + random.sample(files[len(files)//3:], 25)
flagstat = collections.Counter()
ok = 0
for sz, p in sample:
    rel = os.path.relpath(p, root)
    try:
        b = Bundle(open(p, "rb").read())
    except Exception as e:
        print(f"FAIL hdr {sz/1024:9.1f}K {rel}: {type(e).__name__} {str(e)[:50]}")
        continue
    fl = collections.Counter(x[2] for x in b.blocks)
    flagstat.update(fl)
    try:
        raws = b.raw_files()
        # check each raw file looks like SerializedFile
        sig_ok = 0
        for name, blob in raws:
            if len(blob) >= 20:
                ms = int.from_bytes(blob[0:4], "big")
                ver = int.from_bytes(blob[8:12], "big")
                if 0 < ms < len(blob) and 0 < ver < 100:
                    sig_ok += 1
        ok += 1
        print(f"OK   {sz/1024:9.1f}K blkflags={dict(fl)} nodes={len(b.nodes)} sf_ok={sig_ok}/{len(raws)} {rel[:70]}")
    except Exception as e:
        print(f"FAIL blk {sz/1024:9.1f}K blkflags={dict(fl)} {rel[:60]}: {type(e).__name__} {str(e)[:60]}")
print("\nblock flag totals:", dict(flagstat), "ok:", ok, "/", len(sample))
