import zipfile
apk = zipfile.ZipFile(r"D:\Desktop\ExAstris\raw\base.apk")
for n in ["assets/bin/Data/globalgamemanagers", "assets/bin/Data/level0", "assets/bin/Data/globalgamemanagers.assets.split0"]:
    try:
        d = apk.read(n)
    except KeyError:
        print("missing", n); continue
    print(f"\n### {n}  size={len(d)}")
    for row in range(0, 48, 16):
        print("   ", d[row:row+16].hex(" "))
