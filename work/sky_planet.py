r"""Render a stylised ringed gas giant as a transparent quad texture (dev art).

Why: the original plaza view has a huge ringed planet in the sky.  It is not in this
chunk (no planet mesh, no planet texture) and the 128 px probe panorama only keeps
the cloud band, so the sky in our rebuild is empty where the reference is dominated
by the planet.  This draws a stand-in so the composition can be compared; it is
explicitly hand-made art, toggleable with EXA_PLANET=0.

    python work/sky_planet.py out/p5/planet.png [--size 1024]
"""
import argparse
import math

from PIL import Image, ImageDraw, ImageFilter

ROOT = 'D:/Desktop/ExAstris'


def band_color(t):
    # pale cyan-white top, deeper teal-blue equator, warm haze at the bottom
    stops = [(0.00, (0.93, 0.97, 1.00)),
             (0.30, (0.72, 0.86, 0.96)),
             (0.52, (0.42, 0.66, 0.90)),
             (0.72, (0.58, 0.78, 0.93)),
             (1.00, (0.86, 0.93, 0.99))]
    for i in range(len(stops) - 1):
        t0, c0 = stops[i]
        t1, c1 = stops[i + 1]
        if t0 <= t <= t1:
            k = (t - t0) / (t1 - t0)
            return tuple(c0[j] + (c1[j] - c0[j]) * k for j in range(3))
    return stops[-1][1]


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('out', nargs='?', default=ROOT + '/out/p5/planet.png')
    ap.add_argument('--size', type=int, default=1024)
    a = ap.parse_args()

    S = a.size
    img = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)

    cx, cy = S * 0.5, S * 0.52
    R = S * 0.40

    # rings first (behind the planet), drawn as nested ellipses
    for i in range(140):
        t = i / 139.0
        rad = R * (1.28 + 0.55 * t)
        alpha = int(150 * (1.0 - t) ** 1.5)
        if alpha <= 2:
            continue
        col = (235, 244, 252, alpha)
        d.ellipse([cx - rad, cy - rad * 0.30, cx + rad, cy + rad * 0.30],
                  outline=col, width=max(1, int(S * 0.004)))

    # planet body with latitude bands
    body = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    bd = ImageDraw.Draw(body)
    for y in range(int(cy - R), int(cy + R) + 1):
        t = (y - (cy - R)) / (2 * R)
        r_, g_, b_ = band_color(t)
        # wobble the banding so it does not read as a gradient
        w = 0.04 * math.sin(t * 26.0) + 0.02 * math.sin(t * 61.0)
        r_, g_, b_ = [max(0.0, min(1.0, c + w)) for c in (r_, g_, b_)]
        bd.line([(0, y), (S, y)], fill=(int(r_ * 255), int(g_ * 255), int(b_ * 255), 255))
    mask = Image.new('L', (S, S), 0)
    md = ImageDraw.Draw(mask)
    md.ellipse([cx - R, cy - R, cx + R, cy + R], fill=255)
    img.paste(body, (0, 0), mask)

    # limb darkening + a soft terminator so the disc does not look like a sticker
    glow = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    gd = ImageDraw.Draw(glow)
    for i in range(70):
        t = i / 69.0
        rad = R * (1.0 - 0.55 * t)
        alpha = int(70 * (1.0 - t) ** 2)
        if alpha <= 1:
            continue
        gd.ellipse([cx - rad, cy - rad, cx + rad, cy + rad],
                   outline=(190, 225, 255, alpha), width=max(2, int(S * 0.02)))
    glow = glow.filter(ImageFilter.GaussianBlur(S * 0.02))
    img = Image.alpha_composite(img, glow)

    img.save(a.out)
    print('wrote', a.out, img.size)


main()
