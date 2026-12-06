import json, hashlib, os, sys, collections
root = r"D:\Desktop\ExAstris\raw\files"
man = os.path.join(root, "Download", "files_list.json")
m = json.load(open(man, encoding="utf-8"))
print("versionId:", m.get("versionId"), "platform:", m.get("platform"), "time:", m.get("time"))

base = os.path.join(root, "Download")
fileDatas = m.get("fileDatas", [])
print("fileDatas entries:", len(fileDatas), "zipDatas:", len(m.get("zipDatas", [])))

def md5(p, chunk=1 << 20):
    h = hashlib.md5()
    with open(p, "rb") as f:
        while True:
            b = f.read(chunk)
            if not b: break
            h.update(b)
    return h.hexdigest()

ok = bad = missing = 0
bad_list = []
total = 0
for i, e in enumerate(fileDatas):
    rel = e["fileName"].replace("/", os.sep)
    p = os.path.join(base, rel)
    total += 1
    if not os.path.exists(p):
        missing += 1; bad_list.append(("MISSING", rel)); continue
    if os.path.getsize(p) != e["size"]:
        bad += 1; bad_list.append(("SIZE", rel, os.path.getsize(p), e["size"])); continue
    if md5(p) != e["md5"]:
        bad += 1; bad_list.append(("MD5", rel)); continue
    ok += 1
    if total % 2000 == 0:
        print(f"  ...{total}/{len(fileDatas)}", flush=True)

print(f"\nfileDatas: ok={ok} bad={bad} missing={missing} total={len(fileDatas)}")
for x in bad_list[:20]: print("  ", x)

# zip extraction presence check
print("\n--- zipDatas (extracted dirs) ---")
for z in m.get("zipDatas", []):
    name = z["fileName"]
    guess = name[:-4] if name.endswith(".zip") else name
    cand = []
    for d, _, fs in os.walk(base):
        pass
    print(f"  {name:32s} md5={z['md5']} size={z['size']/1e6:8.1f}MB")
