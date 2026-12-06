import urllib.request, re, os, io, tarfile, zipfile, shutil, sys

MIRROR = "https://pypi.tuna.tsinghua.edu.cn"
OUT = r"D:\Desktop\ExAstris\work\wheels"
TGT = r"D:\Desktop\ExAstris\pylibs"
os.makedirs(OUT, exist_ok=True)

def links(pkg):
    h = urllib.request.urlopen(f"{MIRROR}/simple/{pkg}/", timeout=25).read().decode("utf8", "replace")
    out = []
    for l in re.findall(r'href="([^"]+)"', h):
        u = l.split("#")[0]
        if u.startswith("../../"):
            u = MIRROR + "/" + u[6:]
        out.append(u)
    return out

def vkey(v):
    parts = re.findall(r"\d+|[a-zA-Z]+", v)
    return [(0, int(p), "") if p.isdigit() else (1, 0, p.lower()) for p in parts]

def best(pkg, pred):
    c = []
    for u in links(pkg):
        fn = os.path.basename(u)
        if pred(fn):
            m = re.match(r"^(?P<n>[^-]+)-(?P<v>[^-]+)", fn)
            if m:
                c.append((vkey(m.group("v")), u))
    c.sort(key=lambda x: x[0])
    return c[-1][1] if c else None

def dl(u):
    fn = os.path.join(OUT, os.path.basename(u))
    if not (os.path.exists(fn) and os.path.getsize(fn) > 500):
        open(fn, "wb").write(urllib.request.urlopen(urllib.request.Request(u, headers={"User-Agent": "pip/26"}), timeout=180).read())
    return fn

def extract_wheel(fn):
    n = 0
    with zipfile.ZipFile(fn) as z:
        for i in z.infolist():
            if i.filename.endswith("/") or ".dist-info/" in i.filename or ".data/" in i.filename:
                continue
            d = os.path.join(TGT, i.filename)
            os.makedirs(os.path.dirname(d), exist_ok=True)
            open(d, "wb").write(z.read(i))
            n += 1
    return n

def extract_sdist(fn):
    n = 0
    with tarfile.open(fn) as t:
        members = [m for m in t.getmembers() if m.isfile()]
        # find package root: the dir containing setup.py (strip 1 leading component)
        for m in members:
            parts = m.name.split("/")
            if len(parts) < 2:
                continue
            rel = "/".join(parts[1:])
            # only package/py files at top level of sdist
            if not (rel.endswith(".py") or "/" in rel):
                continue
            if rel.startswith(("tests/", "test/", "docs/")):
                continue
            d = os.path.join(TGT, rel.replace("/", os.sep))
            os.makedirs(os.path.dirname(d), exist_ok=True)
            f = t.extractfile(m)
            if f:
                open(d, "wb").write(f.read())
                n += 1
    return n

specs = [
    ("tpk-ar", lambda fn: fn.endswith(".tar.gz")),
    ("fmod-toolkit", lambda fn: fn.endswith("win_amd64.whl")),
    ("typetreegeneratorapi", lambda fn: fn.endswith("win_amd64.whl")),
]
for pkg, pred in specs:
    try:
        u = best(pkg, pred)
        if not u:
            print(f"{pkg}: NOT FOUND"); continue
        fn = dl(u)
        n = extract_sdist(fn) if fn.endswith((".tar.gz", ".zip")) else extract_wheel(fn)
        print(f"{pkg}: {os.path.basename(fn)} -> {n} files")
    except Exception as e:
        print(f"{pkg}: ERR {type(e).__name__} {e}")
