"""Sample the exported tree and sanity-check each output kind."""
import os, json, random, collections
from PIL import Image

ROOT = r"D:\Desktop\ExAstris\out\assets"
by_ext = collections.defaultdict(list)
for root, dirs, files in os.walk(ROOT):
    for f in files:
        ext = os.path.splitext(f)[1].lower()
        by_ext[ext].append(os.path.join(root, f))
for ext in sorted(by_ext, key=lambda e: -len(by_ext[e])):
    print(f"{ext or '(none)':8s} {len(by_ext[ext]):8d}")

random.seed(7)


def sample(ext, n=40):
    files = by_ext.get(ext, [])
    return random.sample(files, min(n, len(files)))


for ext in (".png", ".obj", ".json", ".ttf", ".wav"):
    ok = bad = 0
    errs = []
    for p in sample(ext):
        try:
            if ext == ".png":
                im = Image.open(p)
                im.load()
                w, h = im.size
                ok += 1
            elif ext == ".obj":
                with open(p, "r", encoding="utf-8", errors="replace") as f:
                    head = f.read(4000)
                if head.lstrip().startswith(("#", "v ", "o ", "g ")) or "\nv " in head:
                    ok += 1
                else:
                    bad += 1
                    errs.append(head[:80])
            elif ext == ".json":
                json.load(open(p, encoding="utf-8", errors="replace"))
                ok += 1
            elif ext == ".ttf":
                with open(p, "rb") as f:
                    magic = f.read(4)
                ok += 1 if magic in (b"\x00\x01\x00\x00", b"OTTO", b"true") else 0
                bad += 0 if magic in (b"\x00\x01\x00\x00", b"OTTO", b"true") else 1
            elif ext == ".wav":
                with open(p, "rb") as f:
                    magic = f.read(12)
                ok += 1 if magic[:4] == b"RIFF" else 0
                bad += 0 if magic[:4] == b"RIFF" else 1
        except Exception as e:
            bad += 1
            errs.append(f"{type(e).__name__}: {e}")
    print(f"sample {ext}: ok={ok} bad={bad} {errs[:2]}")
