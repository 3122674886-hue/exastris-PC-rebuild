"""Apply the reconstructed in-game post chain to a display-referred image.

Mirrors Assets/Shaders/ExAstrisPost.shader pass 3 (bloom omitted) so an offline
panorama shows what the renderer actually outputs.
"""
import sys
from PIL import Image

EXPOSURE = float(sys.argv[1]) if len(sys.argv) > 1 else 0.62
LIFT = 0.10
HIGH = 0.86


def aces(x):
    a, b, c, d, e = 2.51, 0.03, 2.43, 0.59, 0.14
    v = (x * (a * x + b)) / (x * (c * x + d) + e)
    return min(1.0, max(0.0, v))


def grade(src, dst, prev):
    im = Image.open(src).convert('RGB')
    px = im.load()
    w, h = im.size
    for y in range(h):
        for x in range(w):
            out = []
            for v in px[x, y]:
                c = pow(v / 255.0, 2.2) * EXPOSURE
                c = pow(aces(c), 1 / 2.2)
                out.append(int(round(255 * min(1.0, LIFT + c * (1 - LIFT) * HIGH))))
            px[x, y] = tuple(out)
    im.save(dst)
    im.resize((1365, 683)).save(prev)
    print('wrote', dst, im.size)


if __name__ == '__main__':
    grade('tmp/sky/sky_pano.png', 'tmp/sky/ours_pano.png', 'tmp/sky/ours_pano_prev.png')
