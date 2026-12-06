import urllib.request, json

def get(u, timeout=30, head=False):
    req = urllib.request.Request(u, headers={"User-Agent": "Mozilla/5.0", "Accept": "*/*"})
    if head:
        req.get_method = lambda: "HEAD"
    with urllib.request.urlopen(req, timeout=timeout) as r:
        return r.status, r.geturl(), r.read(2048) if not head else b""

st, url, body = get("https://api.github.com/repos/vgmstream/vgmstream/releases/latest")
rel = json.loads(body.decode())
print("release:", rel["tag_name"], "assets:", len(rel["assets"]))
for a in rel["assets"][:12]:
    print(f"  {a['name']:40s} {a['size']/1e6:8.2f} MB  {a['browser_download_url'][:90]}")
