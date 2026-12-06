import os, collections
ROOT = r"D:\Desktop\ExAstris\out\assets"
noext = []
for root, dirs, files in os.walk(ROOT):
    for f in files:
        if "." not in f or f.rsplit(".", 1)[-1].lower() not in ("json","raw","png","obj","txt","ttf","wav","ogg","mp4","shader"):
            noext.append(os.path.join(root, f))
print("noext:", len(noext))
for p in noext[:6]:
    print(" ", os.path.getsize(p), os.path.basename(p)[:90])
names = collections.Counter(os.path.splitext(os.path.basename(p))[1] for p in noext)
print(names.most_common(5))
