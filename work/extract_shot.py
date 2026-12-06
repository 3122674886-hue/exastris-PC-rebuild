import json, base64, os
p = r"D:\Desktop\ExAstris\out\logs\rea_evidence.json"
doc = json.load(open(p, encoding="utf-8"))
found = []
def walk(o):
    if isinstance(o, dict):
        for v in o.values():
            walk(v)
    elif isinstance(o, list):
        for v in o: walk(v)
    elif isinstance(o, str) and len(o) > 5000 and o.startswith("iVBOR"):
        found.append(o)
walk(doc)
print("png payloads:", len(found))
dest = r"D:\Desktop\ExAstris\out\logs\viewer_shot.png"
open(dest, "wb").write(base64.b64decode(found[-1]))
print("wrote last ->", dest, os.path.getsize(dest))
