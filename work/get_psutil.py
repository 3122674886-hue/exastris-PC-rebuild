import urllib.request, json, os, zipfile, io, sys

MIRROR = "https://pypi.tuna.tsinghua.edu.cn/simple"
PKG = "psutil"
DEST = r"D:\Desktop\ExAstris\pylibs"


def find():
    url = f"{MIRROR}/{PKG}/"
    req = urllib.request.Request(url, headers={"User-Agent": "Mozilla/5.0"})
    with urllib.request.urlopen(req, timeout=30) as r:
        html = r.read().decode("utf-8", "replace")
    import re
    cands = re.findall(r'href="([^"]+)"', html)
    cands = [c for c in cands if c.endswith(".whl") and "cp312" in c and "win_amd64" in c]
    return cands[-1].split("#")[0]


def main():
    link = find()
    if not link.startswith("http"):
        link = MIRROR + "/" + PKG + "/" + link
    print("wheel:", link)
    req = urllib.request.Request(link, headers={"User-Agent": "Mozilla/5.0"})
    with urllib.request.urlopen(req, timeout=120) as r:
        data = r.read()
    print("size", len(data))
    zf = zipfile.ZipFile(io.BytesIO(data))
    n = 0
    for name in zf.namelist():
        if name.endswith("/") or ".dist-info/" in name or name.startswith("psutil/tests/"):
            continue
        if name.endswith((".pyd", ".py")) or name in ("psutil/__init__.py",):
            with open(os.path.join(DEST, name), "wb") as f:
                f.write(zf.read(name))
            n += 1
    print("wrote", n, "files")


if __name__ == "__main__":
    main()
