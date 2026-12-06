import urllib.request, json, sys

urls = [
    "https://api.github.com/repos/vgmstream/vgmstream/releases/latest",
    "https://github.com/vgmstream/vgmstream/releases/latest",
    "https://registry.npmjs.org/three",
    "https://pypi.tuna.tsinghua.edu.cn/simple/vgmstream/",
]
for u in urls:
    try:
        req = urllib.request.Request(u, headers={"User-Agent": "Mozilla/5.0"})
        with urllib.request.urlopen(req, timeout=20) as r:
            data = r.read(400)
        print(f"OK   {u} -> {len(data)} bytes: {data[:120]!r}")
    except Exception as e:
        print(f"FAIL {u} -> {type(e).__name__}: {str(e)[:90]}")
