import urllib.request, re, sys
for pkg in ["tpk-ar", "tpk", "fmod-toolkit", "typetreegeneratorapi"]:
    try:
        h = urllib.request.urlopen(f"https://pypi.tuna.tsinghua.edu.cn/simple/{pkg}/", timeout=20).read().decode("utf8", "replace")
        ls = [l.split("#")[0].split("/")[-1] for l in re.findall(r'href="([^"]+)"', h)]
        print(pkg, len(ls), ls[-4:])
    except Exception as e:
        print(pkg, "ERR", type(e).__name__, e)
