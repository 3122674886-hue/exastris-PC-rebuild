r"""Refit the post grade offline instead of rendering Unity over and over.

The composite pass is a known, monotone chain:

    g   = pow(aces(pow(c, 2.2) * E), 1/2.2)
    sat = lerp(luma(g), g, S)
    out = L + sat * (1 - L) * H

so an existing render can be inverted back to `c` and re-graded with new
parameters without touching the engine.  No numpy in this environment, so the
search runs on a random subsample of pixels with coordinate descent.

    python work/fit_grade.py --render tmp/sky/e24c/c01_railwaystation_show_1.png
"""
import argparse
import random

from PIL import Image

W = (0.2126, 0.7152, 0.0722)


def aces(x):
    a, b, c, d, e = 2.51, 0.03, 2.43, 0.59, 0.14
    return min(1.0, max(0.0, (x * (a * x + b)) / (x * (c * x + d) + e)))


def aces_inv(y):
    lo, hi = 0.0, 40.0
    for _ in range(30):
        mid = 0.5 * (lo + hi)
        if aces(mid) < y:
            lo = mid
        else:
            hi = mid
    return 0.5 * (lo + hi)


def to_c(px, E, L, H, S):
    luma = px[0] * W[0] + px[1] * W[1] + px[2] * W[2]
    out = []
    for v in px:
        nosat = luma + (v - luma) / max(S, 1e-3)
        g = (nosat - L) / max((1.0 - L) * H, 1e-4)
        g = min(1.0, max(0.0, g))
        lin = aces_inv(g ** 2.2)
        c = (max(lin, 0.0) / max(E, 1e-4)) ** (1.0 / 2.2)
        out.append(c)
    return out


def grade(c, E, L, H, S):
    g = []
    for v in c:
        lin = (max(v, 0.0) ** 2.2) * E
        g.append(aces(lin) ** (1.0 / 2.2))
    luma = g[0] * W[0] + g[1] * W[1] + g[2] * W[2]
    g = [luma + (v - luma) * S for v in g]
    return [min(1.0, max(0.0, L + v * (1.0 - L) * H)) for v in g]


def stats(pixels):
    lum = sorted(p[0] * W[0] + p[1] * W[1] + p[2] * W[2] for p in pixels)
    n = len(lum)
    mean = sum(lum) / n
    sat = sum(max(p) - min(p) for p in pixels) / n
    return dict(mean=mean, p25=lum[int(n * 0.25)], p50=lum[n // 2],
                p95=lum[int(n * 0.95)], sat=sat)


def load(path, size):
    im = Image.open(path).convert('RGB').resize((size, size * 9 // 16), Image.BILINEAR)
    return [[v / 255.0 for v in px] for px in im.getdata()]


def cost(s, t):
    return (abs(s['mean'] - t['mean']) * 3 + abs(s['p25'] - t['p25']) * 2
            + abs(s['p50'] - t['p50']) * 3 + abs(s['p95'] - t['p95']) * 2
            + abs(s['sat'] - t['sat']) * 2)


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--render', required=True)
    ap.add_argument('--ref', default=r'tmp/ref/rail_0.png')
    ap.add_argument('--cur', default='0.24,0.11,0.92,1.75')
    ap.add_argument('--samples', type=int, default=4000)
    a = ap.parse_args()

    E, L, H, S = (float(v) for v in a.cur.split(','))
    random.seed(7)
    ren = load(a.render, 640)
    ref = load(a.ref, 640)
    sub = random.sample(ren, min(a.samples, len(ren)))
    target = stats(random.sample(ref, min(a.samples, len(ref))))
    print('ref stats ', {k: round(v, 3) for k, v in target.items()})

    c = [to_c(p, E, L, H, S) for p in sub]
    rt = stats([grade(q, E, L, H, S) for q in c])
    print('roundtrip', {k: round(v, 3) for k, v in rt.items()})

    def evaluate(p):
        return cost(stats([grade(q, *p) for q in c]), target)

    best = (evaluate((E, L, H, S)), (E, L, H, S))
    steps = [(0.04, 0, 0, 0), (0, 0.03, 0, 0), (0, 0, 0.04, 0), (0, 0, 0, 0.25)]
    for _ in range(6):
        improved = False
        for si, st in enumerate(steps):
            for sign in (1, -1):
                p = list(best[1])
                p[si] += sign * st[si]
                if p[0] <= 0.02 or p[0] > 1.2 or not (0.0 <= p[1] < 0.6) or p[3] <= 0.2:
                    continue
                cst = evaluate(tuple(p))
                if cst < best[0] - 1e-5:
                    best = (cst, tuple(p))
                    improved = True
        if not improved:
            break
    cst, p = best
    s = stats([grade(q, *p) for q in c])
    print(f'best cost {cst:.4f}  E={p[0]:.3f} L={p[1]:.3f} H={p[2]:.3f} S={p[3]:.3f}')
    print('  ->', {k: round(v, 3) for k, v in s.items()})
    out = core(full := [to_c(q, E, L, H, S) for q in ren], p)
    img = Image.new('RGB', (640, 360))
    img.putdata([tuple(int(min(1, max(0, v)) * 255) for v in px) for px in out])
    img.save('tmp/sky/fit_grade_preview.png')
    print('wrote tmp/sky/fit_grade_preview.png')


def core(c, p):
    return [grade(q, *p) for q in c]


if __name__ == '__main__':
    main()
