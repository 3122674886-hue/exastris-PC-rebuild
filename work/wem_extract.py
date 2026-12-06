import zipfile, os
apk = r"D:\Desktop\ExAstris\raw\base.apk"
out = r"D:\Desktop\ExAstris\work\wem_test"
os.makedirs(out, exist_ok=True)
zf = zipfile.ZipFile(apk)
wems = [n for n in zf.namelist() if n.endswith(".wem")]
for n in wems[:3] + wems[len(wems) // 2:len(wems) // 2 + 2]:
    dst = os.path.join(out, os.path.basename(n))
    with zf.open(n) as s, open(dst, "wb") as f:
        f.write(s.read())
    print("extracted", dst, os.path.getsize(dst))
