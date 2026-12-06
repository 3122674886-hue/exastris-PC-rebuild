import urllib.request, json, os, tarfile, io

UA = {"User-Agent": "Mozilla/5.0"}
OUT = r"D:\Desktop\ExAstris\work\tools"
os.makedirs(OUT, exist_ok=True)


def meta(name):
    req = urllib.request.Request(f"https://registry.npmjs.org/{name}", headers=UA)
    with urllib.request.urlopen(req, timeout=30) as r:
        return json.loads(r.read().decode())


def grab(name, dest):
    m = meta(name)
    latest = m["dist-tags"]["latest"]
    url = m["versions"][latest]["dist"]["tarball"]
    print(f"{name}@{latest} -> {url}")
    req = urllib.request.Request(url, headers=UA)
    with urllib.request.urlopen(req, timeout=120) as r:
        data = r.read()
    pkg = os.path.join(dest, name.replace("/", "__"))
    os.makedirs(pkg, exist_ok=True)
    with tarfile.open(fileobj=io.BytesIO(data)) as tf:
        tf.extractall(pkg)
    print(f"  extracted {len(data)/1e6:.2f} MB -> {pkg}")
    return pkg, latest, m["versions"][latest]


if __name__ == "__main__":
    for name in ["ww2ogg-ts", "three"]:
        pkg, ver, info = grab(name, OUT)
        root = os.path.join(pkg, "package")
        print("  files:", sorted(os.listdir(root))[:15])
        if name == "ww2ogg-ts":
            print("  bin:", info.get("bin"), "main:", info.get("main"))
