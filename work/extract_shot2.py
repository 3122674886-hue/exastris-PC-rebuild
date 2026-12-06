import json, base64, os
p = r"D:\Desktop\ExAstris\out\logs\rea_evidence.json"
doc = json.load(open(p, encoding="utf-8"))
found = []
def walk(o):
    if isinstance(o, dict):
        for v in o.values(): walk(v)
    elif isinstance(o, list):
        for v in o: walk(v)
    elif isinstance(o, str) and len(o) > 5000 and o.startswith("iVBOR"):
        found.append(o)
walk(doc)
print("payloads:", len(found))
for i, b in enumerate(found):
    raw = base64.b64decode(b)
    dest = rf"D:\Desktop\ExAstris\out\logs\shot_{i}_{len(raw)}.png"
    open(dest, "wb").write(raw)
    print(i, len(raw), dest)
