import urllib.request, json

UA = {"User-Agent": "Mozilla/5.0", "Accept": "*/*"}
hosts = [
    "https://codeload.github.com/vgmstream/vgmstream/zip/refs/heads/master",
    "https://raw.githubusercontent.com/vgmstream/vgmstream/master/README.md",
    "https://objects.githubusercontent.com/",
    "https://cdn.jsdelivr.net/npm/three@0.187.0/package.json",
    "https://unpkg.com/three@0.187.0/package.json",
    "https://registry.npmmirror.com/three/latest",
    "https://registry.npmjs.org/-/v1/search?text=vgmstream&size=5",
]
for u in hosts:
    try:
        req = urllib.request.Request(u, headers=UA)
        with urllib.request.urlopen(req, timeout=15) as r:
            b = r.read(200)
        print(f"OK   {u[:70]:70s} {b[:90]!r}")
    except Exception as e:
        print(f"FAIL {u[:70]:70s} {type(e).__name__}: {str(e)[:60]}")
