import zipfile, glob, os, sys

TARGET = r"D:\Desktop\ExAstris\pylibs"
os.makedirs(TARGET, exist_ok=True)

wheels = sys.argv[1:] or sorted(glob.glob(r"D:\Desktop\ExAstris\work\wheels\*.whl"))
for w in wheels:
    with zipfile.ZipFile(w) as z:
        n = 0
        for info in z.infolist():
            name = info.filename
            if name.endswith("/"):
                continue
            # skip dist-info and data dirs
            if ".dist-info/" in name or ".data/" in name:
                continue
            dest = os.path.join(TARGET, name)
            os.makedirs(os.path.dirname(dest), exist_ok=True)
            with z.open(info) as src, open(dest, "wb") as out:
                out.write(src.read())
            n += 1
        print(f"{os.path.basename(w)}: {n} files")
print("done ->", TARGET)
