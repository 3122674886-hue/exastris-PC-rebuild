import urllib.request, json, gzip, io
base = "http://127.0.0.1:8777"
for p in ["/viewer/", "/viewer/app.js", "/viewer/style.css", "/viewer/data/index.json"]:
    try:
        r = urllib.request.urlopen(base + p, timeout=10)
        data = r.read()
        print(p, r.status, len(data), r.headers.get("Content-Type"))
    except Exception as e:
        print(p, "ERR", e)
man = json.load(urllib.request.urlopen(base + "/viewer/data/index.json", timeout=10))
print("shards:", len(man["shards"]), "items:", man["totalItems"])
s0 = man["shards"][0]["file"]
raw = urllib.request.urlopen(base + "/viewer/data/" + s0, timeout=30).read()
arr = json.loads(gzip.decompress(raw))
print(s0, "gzb", len(raw), "items", len(arr), "sample:", arr[0], arr[-1])
