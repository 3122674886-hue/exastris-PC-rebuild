import urllib.request, tarfile, io, os, gzip
base = r"D:\Desktop\ExAstris\work\tools"
os.makedirs(base, exist_ok=True)
urls = [
    "https://codeload.github.com/Perfare/Il2CppDumper/tar.gz/refs/heads/master",
    "https://codeload.github.com/Perfare/Il2CppDumper/tar.gz/refs/heads/main",
]
for u in urls:
    try:
        print("GET", u)
        req = urllib.request.Request(u, headers={"User-Agent": "curl/8"})
        data = urllib.request.urlopen(req, timeout=120).read()
        print("bytes", len(data))
        tf = tarfile.open(fileobj=io.BytesIO(data), mode="r:gz")
        names = tf.getnames()
        print("entries", len(names), names[:5])
        tf.extractall(os.path.join(base, "_dl"))
        break
    except Exception as e:
        print("FAIL", type(e).__name__, e)
