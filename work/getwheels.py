import urllib.request, re, os, sys, zipfile, io

MIRROR = "https://pypi.tuna.tsinghua.edu.cn"
OUT = r"D:\Desktop\ExAstris\work\wheels"
os.makedirs(OUT, exist_ok=True)

def index_url(pkg):
    return f"{MIRROR}/simple/{pkg}/"

def get_links(pkg):
    html = urllib.request.urlopen(index_url(pkg), timeout=20).read().decode("utf-8", "replace")
    links = re.findall(r'href="([^"]+)"', html)
    out = []
    for l in links:
        u = l.split("#")[0]
        if u.startswith("../../"):
            u = MIRROR + "/" + u[6:]
        out.append((u, l.split("#")[-1]))
    return out

def pick(pkg, tags=("cp312-cp312-win_amd64", "cp312-abi3-win_amd64", "cp37-abi3-win_amd64", "none-any")):
    links = get_links(pkg)
    # newest version first: filename sort desc by version-ish
    for tag in tags:
        cands = [x for x in links if tag in os.path.basename(x[0])]
        if cands:
            cands.sort(key=lambda x: os.path.basename(x[0]))
            return cands[-1]
    return None

def fetch(pkg, url):
    fn = os.path.join(OUT, os.path.basename(url))
    if os.path.exists(fn) and os.path.getsize(fn) > 1000:
        return fn
    req = urllib.request.Request(url, headers={"User-Agent": "pip/26"})
    data = urllib.request.urlopen(req, timeout=120).read()
    open(fn, "wb").write(data)
    return fn

if __name__ == "__main__":
    for pkg in sys.argv[1:]:
        try:
            p = pick(pkg)
            if not p:
                print(f"{pkg}: NO WHEEL"); continue
            fn = fetch(pkg, p[0])
            print(f"{pkg}: {os.path.basename(fn)}  {os.path.getsize(fn)/1e6:.2f} MB")
        except Exception as e:
            print(f"{pkg}: ERR {type(e).__name__} {e}")
