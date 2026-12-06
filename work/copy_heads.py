import glob, os, shutil

ROOT = r"D:\Desktop\ExAstris"
SRC = os.path.join(ROOT, r"out\assets")
DST = os.path.join(ROOT, r"demo\data\ui\heads")
os.makedirs(DST, exist_ok=True)

heads = sorted(glob.glob(os.path.join(SRC, "**", "ui", "icons", "heads", "0*.png"), recursive=True))
print("heads", len(heads))
copied = []
for p in heads:
    n = os.path.basename(p).split("_")[0]
    dst = os.path.join(DST, f"{n}.png")
    if not os.path.exists(dst):
        shutil.copyfile(p, dst)
    copied.append(n)

enemy = sorted(glob.glob(os.path.join(SRC, "**", "ui", "icons", "heads", "Enemy_*.png"), recursive=True))
print("enemy heads", len(enemy))
for p in enemy[:3]:
    n = os.path.basename(p).split("_")[0]
    dst = os.path.join(DST, f"e_{n}.png")
    if not os.path.exists(dst):
        shutil.copyfile(p, dst)

print("copied", sorted(os.listdir(DST)))
