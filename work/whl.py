import urllib.request, re
def idx(pkg):
    url = f"https://pypi.tuna.tsinghua.edu.cn/simple/{pkg}/"
    try:
        html = urllib.request.urlopen(url, timeout=15).read().decode("utf-8", "replace")
    except Exception as e:
        return [f"ERR {e}"]
    return re.findall(r'href="([^"]+)"', html)

for pkg in ["unitypy", "texture2ddecoder", "etcpak", "astc-encoder-py", "lz4", "brotli", "pycryptodome"]:
    links = idx(pkg)
    best = [l for l in links if "none-any" in l or "cp312" in l]
    print(f"{pkg}: {len(links)} files, {len(best)} usable(cp312/none-any)")
    for l in best[-3:]:
        print("   ", l.split('/')[-1][:100])
