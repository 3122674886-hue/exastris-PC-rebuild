import json, os, collections, zipfile
root = r"D:\Desktop\ExAstris\raw\files"
m = json.load(open(os.path.join(root, "Download", "files_list.json"), encoding="utf-8"))
base = os.path.join(root, "Download")
apk = zipfile.ZipFile(r"D:\Desktop\ExAstris\raw\base.apk")
apk_names = set(apk.namelist())

missing = []
for e in m["fileDatas"]:
    rel = e["fileName"]
    p = os.path.join(base, rel.replace("/", os.sep))
    if not os.path.exists(p):
        missing.append(rel)

c = collections.Counter()
for p in missing:
    c["/".join(p.split("/")[:3])] += 1
print("missing by prefix:")
for k, v in c.most_common(20): print(f"  {v:7d}  {k}")

# cross check against APK
in_apk = 0
not_anywhere = []
for p in missing:
    if ("assets/" + p) in apk_names:
        in_apk += 1
    else:
        not_anywhere.append(p)
print(f"\nmissing but present in APK: {in_apk}/{len(missing)}")
print(f"missing and NOT in APK: {len(not_anywhere)}")
for x in not_anywhere[:20]: print("   ", x)
