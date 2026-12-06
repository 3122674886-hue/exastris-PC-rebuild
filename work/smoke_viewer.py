import json, gzip, urllib.request, os
B="http://127.0.0.1:8777"
def get(u):
    with urllib.request.urlopen(B+u, timeout=30) as r:
        return r.status, r.read()
st, body = get("/viewer/")
print("index.html", st, len(body), b"<title>" in body)
st, body = get("/viewer/style.css"); print("style.css", st, len(body))
st, body = get("/viewer/app.js"); print("app.js", st, len(body))
st, body = get("/viewer/vendor/three.module.js"); print("three.module.js", st, len(body))
st, body = get("/viewer/vendor/three.core.js"); print("three.core.js", st, len(body))
st, body = get("/viewer/data/index.json"); man=json.loads(body); print("index.json", st, len(body), man["totalItems"], "items", len(man["shards"]), "shards")
st, body = get("/viewer/data/s0.json.gz"); shard=json.loads(gzip.decompress(body)); print("s0", st, len(body), "->", len(shard), "items; first:", shard[0])
rel = shard[0][0]
st, body = get("/"+rel); print("asset", rel, st, len(body))
# sample a png and an obj
pngs=[x for x in shard if x[1]==0][:1]; objs=[x for x in shard if x[1]==1][:1]
for x in pngs+objs:
    st, b = get("/"+x[0]); print("sample", x[0], st, len(b), b[:4])
