import urllib.request, re, os, sys

MIRROR = "https://pypi.tuna.tsinghua.edu.cn"
OUT = r"D:\Desktop\ExAstris\work\wheels"
os.makedirs(OUT, exist_ok=True)

TAGS = ["cp312-cp312-win_amd64", "cp312-abi3-win_amd64", "cp37-abi3-win_amd64", "py3-none-any", "none-any"]

def vkey(v):
    parts = re.findall(r"\d+|[a-zA-Z]+", v)
    out = []
    for p in parts:
        out.append((0, int(p), "") if p.isdigit() else (1, 0, p.lower()))
    return out

def links(pkg):
    html = urllib.request.urlopen(f"{MIRROR}/simple/{pkg}/", timeout=25).read().decode("utf-8", "replace")
    out = []
    for l in re.findall(r'href="([^"]+)"', html):
        u = l.split("#")[0]
        if u.startswith("../../"):
            u = MIRROR + "/" + u[6:]
        out.append(u)
    return out

def best(pkg):
    cands = []
    for u in links(pkg):
        fn = os.path.basename(u)
        if not fn.endswith(".whl") or not any(t in fn for t in TAGS):
            continue
        m = re.match(r"^(?P<n>[^-]+)-(?P<v>[^-]+)-", fn)
        if m:
            cands.append((vkey(m.group("v")), u))
    if not cands:
        return None
    cands.sort(key=lambda x: x[0])
    return cands[-1][1]

if __name__ == "__main__":
    for pkg in sys.argv[1:]:
        try:
            u = best(pkg)
            if not u:
                print(f"{pkg}: NO WHEEL"); continue
            fn = os.path.join(OUT, os.path.basename(u))
            if not (os.path.exists(fn) and os.path.getsize(fn) > 1000):
                data = urllib.request.urlopen(urllib.request.Request(u, headers={"User-Agent": "pip/26"}), timeout=180).read()
                open(fn, "wb").write(data)
            print(f"{pkg}: {os.path.basename(fn)} {os.path.getsize(fn)/1e6:.2f} MB")
        except Exception as e:
            print(f"{pkg}: ERR {type(e).__name__} {e}")
