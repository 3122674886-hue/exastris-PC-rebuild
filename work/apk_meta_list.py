import zipfile
z = zipfile.ZipFile(r"D:\Desktop\ExAstris\raw\base.apk")
names = [n for n in z.namelist() if "metadata" in n.lower() or "il2cpp" in n.lower()]
for n in names[:40]:
    i = z.getinfo(n)
    print(i.file_size, n)
print("total", len(names))
