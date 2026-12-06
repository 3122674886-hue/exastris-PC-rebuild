import urllib.request, re
u = "https://pypi.tuna.tsinghua.edu.cn/simple/capstone/"
req = urllib.request.Request(u, headers={"User-Agent": "pip/24"})
h = urllib.request.urlopen(req, timeout=60).read().decode("utf-8", "replace")
links = [l.split("#")[0] for l in re.findall(r'href="([^"]+)"', h)]
print("total links", len(links))
win = [l for l in links if "win_amd64" in l]
print("win_amd64:", len(win))
for l in win[-10:]:
    print("  ", l.split("/")[-1])
