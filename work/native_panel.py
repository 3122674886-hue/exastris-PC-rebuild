"""Compose the before/after panels for out/p4/*.png and print the numbers.

usage:  python work/native_panel.py out.png "capA|a.png" "capB|b.png" ["capC|c.png"]
The third panel may be the literal word "diff", which is |A-B| * 3 against a mid-grey so a
one-level change is visible; the mean |dB| over 0..255 is printed for every pair.
"""
import sys

import numpy as np
from PIL import Image, ImageDraw, ImageFont

FONT = 'C:/Windows/Fonts/consola.ttf'
BAND = 30


def load(path):
    return np.asarray(Image.open(path).convert('RGB')).astype(np.float32)


def main():
    argv = [a for a in sys.argv[1:] if a != '--v']
    vertical = '--v' in sys.argv
    out = argv[0]
    items = []
    for spec in argv[1:]:
        cap, path = spec.rsplit('|', 1)
        items.append((cap, path))
    imgs = []
    for cap, path in items:
        if path == 'diff':
            if len(imgs) < 2:
                raise SystemExit('diff needs two earlier panels')
            d = np.abs(imgs[0][0] - imgs[1][0]) * 3.0
            arr = np.clip(128.0 + d, 0, 255).astype(np.uint8)
            imgs.append((np.asarray(Image.fromarray(arr)), cap))
        else:
            imgs.append((load(path), cap))
    h, w = imgs[0][0].shape[:2]
    for a, cap in imgs:
        if a.shape[:2] != (h, w):
            raise SystemExit('panel size mismatch %s %s' % (cap, a.shape[:2]))
    if vertical:
        canvas = Image.new('RGB', (w, (h + BAND) * len(imgs)), (24, 24, 24))
    else:
        canvas = Image.new('RGB', (w * len(imgs), h + BAND), (24, 24, 24))
    dr = ImageDraw.Draw(canvas)
    try:
        f = ImageFont.truetype(FONT, 20)
    except Exception:
        f = ImageFont.load_default()
    for i, (a, cap) in enumerate(imgs):
        x, y = (0, i * (h + BAND)) if vertical else (i * w, 0)
        canvas.paste(Image.fromarray(a.astype(np.uint8)), (x, y + BAND))
        dr.text((x + 10, y + 5), cap, fill=(235, 235, 235), font=f)
    canvas.save(out)
    print('wrote %s (%dx%d)' % (out, canvas.width, canvas.height))
    for i in range(len(imgs)):
        for j in range(i + 1, len(imgs)):
            a, b = imgs[i][0], imgs[j][0]
            d = np.abs(a - b)
            print('  %-28s vs %-28s mean|d|=%.2f/255 (%.1f%%) max=%.0f px>8: %d'
                  % (imgs[i][1][:28], imgs[j][1][:28], d.mean(), d.mean() / 255 * 100, d.max(),
                     int((d.max(axis=2) > 8).sum())))


if __name__ == '__main__':
    main()
