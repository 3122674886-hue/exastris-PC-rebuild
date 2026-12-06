import urllib.request, re
u = "https://mirrors.tuna.tsinghua.edu.cn/Adoptium/21/jdk/x64/windows/"
try:
    h = urllib.request.urlopen(u, timeout=20).read().decode("utf-8", "replace")
    zips = sorted(set(re.findall(r'href="([^"]+\.zip)"', h)))
    print("found", len(zips))
    for z in zips[-5:]:
        print(" ", z)
except Exception as e:
    print("FAIL", type(e).__name__, str(e)[:100])
