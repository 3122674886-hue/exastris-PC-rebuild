import urllib.request, re, sys
url = "https://pypi.tuna.tsinghua.edu.cn/simple/unitypy/"
try:
    html = urllib.request.urlopen(url, timeout=15).read().decode("utf-8", "replace")
    links = re.findall(r'href="([^"]+)"', html)
    print("index ok, links:", len(links))
    for l in links[-5:]: print("  ", l)
except Exception as e:
    print("ERR", type(e).__name__, e)
