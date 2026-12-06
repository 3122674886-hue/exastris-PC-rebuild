import urllib.request, re, zipfile, io, os, subprocess
u = "https://pypi.tuna.tsinghua.edu.cn/simple/capstone/"
h = urllib.request.urlopen(urllib.request.Request(u, headers={"User-Agent":"pip/24"}), timeout=60).read().decode("utf-8","replace")
links = [l.split("#")[0] for l in re.findall(r'href="([^"]+)"', h)]
rel = [l for l in links if "cp38-abi3-win_amd64" in l and l.endswith(".whl")][-1]
url = "https://pypi.tuna.tsinghua.edu.cn/simple/capstone/" + rel
print("url", url)
data = urllib.request.urlopen(urllib.request.Request(url, headers={"User-Agent":"pip/24"}), timeout=180).read()
print("bytes", len(data))
dest = r"D:\Desktop\ExAstris\pylibs"
z = zipfile.ZipFile(io.BytesIO(data))
n = 0
for m in z.namelist():
    if m.endswith("/") or ".dist-info" in m or "/data/" in m:
        continue
    out = os.path.join(dest, m)
    os.makedirs(os.path.dirname(out), exist_ok=True)
    with open(out, "wb") as f:
        f.write(z.read(m))
    n += 1
print("extracted", n)
r = subprocess.run([r"C:\Users\ASUS\.dsh\dsh-runtimes\dsh-primary-runtime\dependencies\python\python.exe","-c",
                    "import sys; sys.path.insert(0,r'%s'); import capstone; print('capstone', capstone.__version__)" % dest],
                   capture_output=True, text=True)
print("test:", r.stdout.strip(), r.stderr.strip()[:300])
