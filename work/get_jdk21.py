import urllib.request, os, zipfile, time
u = "https://api.adoptium.net/v3/binary/latest/21/ga/windows/x64/jdk/hotspot/normal/eclipse"
dest = r"D:\Desktop\ExAstris\work\jdk21.zip"
t0 = time.time()
req = urllib.request.Request(u, headers={"User-Agent": "curl"})
with urllib.request.urlopen(req, timeout=60) as r, open(dest, "wb") as f:
    total = int(r.headers.get("content-length") or 0)
    done = 0
    while True:
        chunk = r.read(1 << 20)
        if not chunk: break
        f.write(chunk); done += len(chunk)
print("downloaded", os.path.getsize(dest), "in %.0fs" % (time.time()-t0))
out = r"D:\Desktop\ExAstris\work\jdk21"
os.makedirs(out, exist_ok=True)
with zipfile.ZipFile(dest) as z:
    z.extractall(out)
print("extracted to", out, os.listdir(out))
