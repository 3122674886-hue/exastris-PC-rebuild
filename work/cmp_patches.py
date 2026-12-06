r"""Compare material families by colour classification, not by fixed rectangles.

Both images are framed differently, so a rectangle that lands on marble in one lands on
the floor in the other.  Instead classify every pixel of the lower two thirds into a few
material families and report the mean within each family; the classifier is identical on
both sides, so the comparison is fair even though the composition is not.

    python work/cmp_patches.py --ours tmp/sky/r5b/c01_railwaystation_show_1.png
"""
import argparse

from PIL import Image

FAMILIES = [
    ('blue floor', lambda r, g, b, l, s: (b - r) > 0.10 and l < 0.72),
    ('white marble', lambda r, g, b, l, s: l > 0.66 and s < 0.07),
    ('mid grey', lambda r, g, b, l, s: 0.32 < l < 0.58 and s < 0.09),
    ('sky', lambda r, g, b, l, s: (b - r) > 0.06 and l > 0.45),
]


def classify(path, sky_only=False):
    im = Image.open(path).convert('RGB').resize((480, 270))
    px = im.load()
    acc = {name: [[0.0, 0.0, 0.0], 0] for name, _ in FAMILIES}
    for y in range(0 if sky_only else 90, 270):
        for x in range(480):
            r, g, b = (v / 255.0 for v in px[x, y])
            l = 0.213 * r + 0.715 * g + 0.072 * b
            s = max(r, g, b) - min(r, g, b)
            for name, test in FAMILIES:
                if test(r, g, b, l, s):
                    a = acc[name]
                    a[0][0] += r
                    a[0][1] += g
                    a[0][2] += b
                    a[1] += 1
    out = {}
    for name, (tot, n) in acc.items():
        out[name] = ([round(v / n, 3) for v in tot] if n else None, n)
    return out


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--ref', default=r'tmp/ref/rail_0.png')
    ap.add_argument('--ours', required=True)
    a = ap.parse_args()
    ref = classify(a.ref)
    our = classify(a.ours)
    total = sum(v[1] for v in ref.values()) or 1
    print(f'{"family":14s} {"REF mean":>22s} {"share":>7s} {"OURS mean":>22s} {"share":>7s}   delta')
    for name, _ in FAMILIES:
        mr, nr = ref[name]
        mo, no = our[name]
        d = [round(x - y, 3) for x, y in zip(mo, mr)] if mr and mo else '-'
        print(f'{name:14s} {str(mr):>22s} {nr / total:6.1%} {str(mo):>22s} {no / total:6.1%}   {d}')


if __name__ == '__main__':
    main()
