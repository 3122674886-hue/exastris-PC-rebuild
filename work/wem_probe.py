import os, glob, collections
root = r"D:\Desktop\ExAstris\raw\files\Download\ab"
# find wem in APK-extracted tree instead
wems = glob.glob(r"D:\Desktop\ExAstris\raw\apk_sb\**\*.wem", recursive=True)
print("apk_sb wems:", len(wems))
if not wems:
    print("no wem under raw/apk_sb; listing raw dirs")
    for d in sorted(os.listdir(r"D:\Desktop\ExAstris\raw")):
        print("  ", d)
else:
    c = collections.Counter()
    for w in wems[:200]:
        with open(w, "rb") as f:
            h = f.read(16)
        c[h[:4]] += 1
    print(c.most_common(6))
    w = wems[0]
    with open(w, "rb") as f:
        print(w, os.path.getsize(w))
        print(f.read(64).hex(" "))
