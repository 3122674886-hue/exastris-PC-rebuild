import urllib.request, json, os

UA = {"User-Agent": "Mozilla/5.0", "Accept": "*/*"}

def fetch(u, timeout=60, limit=None):
    req = urllib.request.Request(u, headers=UA)
    with urllib.request.urlopen(req, timeout=timeout) as r:
        if limit:
            return r.read(limit)
        return r.read()

rel = json.loads(fetch("https://api.github.com/repos/vgmstream/vgmstream/releases/latest").decode())
print("release:", rel["tag_name"], "assets:", len(rel["assets"]))
for a in rel["assets"]:
    print(f"  {a['name']:42s} {a['size']/1e6:8.2f} MB")

win = [a for a in rel["assets"] if "win" in a["name"].lower() and a["name"].endswith(".zip")]
if win:
    a = win[0]
    print("\ntrying download:", a["browser_download_url"])
    try:
        data = fetch(a["browser_download_url"], timeout=120)
        out = r"D:\Desktop\ExAstris\work\tools\vgmstream-win.zip"
        os.makedirs(os.path.dirname(out), exist_ok=True)
        open(out, "wb").write(data)
        print("OK saved", out, len(data) / 1e6, "MB")
    except Exception as e:
        print("FAIL", type(e).__name__, str(e)[:200])
