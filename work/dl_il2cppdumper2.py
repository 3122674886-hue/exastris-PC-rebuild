import urllib.request, tarfile, io, os
base = r"D:\Desktop\ExAstris\work\tools"
dest = os.path.join(base, "Il2CppDumper")
u = "https://codeload.github.com/Perfare/Il2CppDumper/tar.gz/refs/heads/master"
req = urllib.request.Request(u, headers={"User-Agent": "curl/8"})
data = urllib.request.urlopen(req, timeout=120).read()
tf = tarfile.open(fileobj=io.BytesIO(data), mode="r:gz")
n = 0
for m in tf.getmembers():
    if not m.isfile():
        continue
    parts = m.name.split("/")[1:]
    if any(p.startswith(".") or p == "" for p in parts):
        continue
    out = os.path.join(dest, *parts)
    os.makedirs(os.path.dirname(out), exist_ok=True)
    with open(out, "wb") as f:
        f.write(tf.extractfile(m).read())
    n += 1
print("wrote", n, "files to", dest)
for root, dirs, files in os.walk(dest):
    lvl = root[len(dest):].count(os.sep)
    if lvl <= 1:
        print(root[len(dest):] or ".", "->", sorted(files)[:8])
