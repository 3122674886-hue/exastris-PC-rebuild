import zipfile, os
apk = r"D:\Desktop\ExAstris\raw\base.apk"
zf = zipfile.ZipFile(apk)
wems = [n for n in zf.namelist() if n.endswith(".wem")]
print("wems in apk:", len(wems))
print("sample names:", wems[:3])
for n in wems[:3]:
    with zf.open(n) as f:
        h = f.read(64)
    print(f"\n{n} ({zf.getinfo(n).file_size} bytes)")
    print("  hex:", h[:48].hex(" "))
    print("  asc:", "".join(chr(b) if 32 <= b < 127 else "." for b in h[:48]))
