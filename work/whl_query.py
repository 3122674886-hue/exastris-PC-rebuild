import urllib.request, re, json, os, sys
MIRROR = "https://pypi.tuna.tsinghua.edu.cn/simple/{}"
def idx(name):
    u = MIRROR.format(name)
    req = urllib.request.Request(u, headers={"User-Agent": "pip/24"})
    h = urllib.request.urlopen(req, timeout=60).read().decode("utf-8", "replace")
    return h
for name in ("capstone",):
    h = idx(name)
    links = re.findall(r'href="([^"]+)"', h)
    cands = [l for l in links if "cp312" in l and "win_amd64" in l and l.endswith(".whl")]
    print(name, "cp312 win wheels:", len(cands))
    for l in cands[-6:]:
        print("  ", l.split("/")[-1].split("#")[0])
