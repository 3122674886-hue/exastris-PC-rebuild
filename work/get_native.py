import zipfile, os, time
apk = zipfile.ZipFile(r"D:\Desktop\ExAstris\raw\base.apk")
out = r"D:\Desktop\ExAstris\work\native"
os.makedirs(out, exist_ok=True)
want = [n for n in apk.namelist() if n.endswith(("libil2cpp.so", "libunity.so", "libmain.so"))]
for n in want:
    dst = os.path.join(out, os.path.basename(n))
    if os.path.exists(dst) and os.path.getsize(dst) == apk.getinfo(n).file_size:
        print("have", dst); continue
    t = time.time()
    with apk.open(n) as src, open(dst, "wb") as f:
        while True:
            chunk = src.read(1 << 20)
            if not chunk:
                break
            f.write(chunk)
    print(f"{dst} {os.path.getsize(dst)/1e6:.1f} MB in {time.time()-t:.1f}s")

gm = r"D:\Desktop\ExAstris\raw\files\il2cpp\Metadata\global-metadata.dat"
print("metadata:", gm, os.path.exists(gm), os.path.getsize(gm) if os.path.exists(gm) else 0)
