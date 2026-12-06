import urllib.request, os, time, zipfile, shutil
u = "https://mirrors.tuna.tsinghua.edu.cn/Adoptium/21/jdk/x64/windows/OpenJDK21U-jdk_x64_windows_hotspot_21.0.13.1_2.zip"
dest = r"D:\Desktop\ExAstris\work\jdk21.zip"
if os.path.exists(dest):
    os.remove(dest)
t0 = time.time()
with urllib.request.urlopen(urllib.request.Request(u, headers={"User-Agent": "curl"}), timeout=60) as r, open(dest, "wb") as f:
    total = int(r.headers.get("content-length") or 0)
    while True:
        chunk = r.read(1 << 20)
        if not chunk:
            break
        f.write(chunk)
print("downloaded", os.path.getsize(dest), "of", total, "in %.0fs" % (time.time() - t0))
out = r"D:\Desktop\ExAstris\work\jdk21"
if os.path.isdir(out):
    shutil.rmtree(out)
os.makedirs(out, exist_ok=True)
with zipfile.ZipFile(dest) as z:
    z.extractall(out)
print("extracted:", os.listdir(out))
