#!/usr/bin/env python
"""Round-8 comparison: native probe vs main scene render at the same camera pose.

Produces the three panels (native / main / signed diff), the whole-frame mean|delta|
and a per-region breakdown (sky band, horizon band, ground band, left/centre/right
columns sit inside those bands).  Everything is read from the two PNGs only -- no
engine involvement -- so the numbers are reproducible from the files alone.

usage: python work/native_compare.py A.png B.png out_prefix [--json out.json]
"""
import json
import sys

import numpy as np
from PIL import Image


def load(path):
    im = Image.open(path).convert('RGB')
    return np.asarray(im, dtype=np.float32) / 255.0


def regions(a, b, names):
    """Bands are defined in display pixels: sky = top 30%, horizon = 30-45%, ground = rest.
    Columns split the frame 1/3-2/3.  A region's mean is over its own pixels only."""
    h, w = a.shape[:2]
    d = np.abs(a - b).mean(axis=2)
    out = {}
    bands = {'sky': (0.00, 0.30), 'horizon': (0.30, 0.45), 'ground': (0.45, 1.00)}
    for nm, (y0, y1) in bands.items():
        sl = slice(int(h * y0), int(h * y1))
        out[nm] = float(d[sl].mean())
        out[nm + '_a'] = float(a[sl].mean())
        out[nm + '_b'] = float(b[sl].mean())
    for nm, (x0, x1) in {'left': (0.0, 1 / 3), 'mid': (1 / 3, 2 / 3), 'right': (2 / 3, 1.0)}.items():
        sl = slice(int(w * x0), int(w * x1))
        out[nm] = float(d[:, sl].mean())
    return d, out


def write_diff(a, b, path, gain=3.0):
    """Signed difference lifted into visible range: grey = equal, red = A brighter,
    blue = B brighter.  gain scales the residual so small errors stay legible."""
    diff = (a - b) * gain
    img = np.zeros_like(a)
    grey = 0.5 + diff.mean(axis=2) * 0.5
    img[..., 0] = np.clip(grey + diff[..., 0] * 0.5, 0, 1)
    img[..., 1] = np.clip(grey, 0, 1)
    img[..., 2] = np.clip(grey - diff[..., 0] * 0.5, 0, 1)
    Image.fromarray((img * 255).astype(np.uint8)).save(path)


def main():
    if len(sys.argv) < 4:
        print(__doc__)
        return 1
    pa, pb, pre = sys.argv[1], sys.argv[2], sys.argv[3]
    a, b = load(pa), load(pb)
    if a.shape != b.shape:
        print('size mismatch', a.shape, b.shape)
        return 2
    d, out = regions(a, b, None)
    whole = float(d.mean())
    p99 = float(np.percentile(d, 99))
    print('whole-frame mean|d| = %.4f  (%.1f/255)' % (whole, whole * 255))
    print('p99 |d| = %.4f' % p99)
    for k in ('sky', 'horizon', 'ground'):
        print('  %-8s mean|d|=%.4f  A=%.3f  B=%.3f' % (k, out[k], out[k + '_a'], out[k + '_b']))
    for k in ('left', 'mid', 'right'):
        print('  %-8s mean|d|=%.4f' % (k, out[k]))
    write_diff(a, b, pre + '_diff.png')
    panel = np.concatenate([a, b], axis=1)
    Image.fromarray((panel * 255).astype(np.uint8)).save(pre + '_pair.png')
    # 3-up: native | main | diff
    diffim = np.asarray(Image.open(pre + '_diff.png').convert('RGB'), dtype=np.float32) / 255.0
    tri = np.concatenate([a, b, diffim], axis=1)
    Image.fromarray((tri * 255).astype(np.uint8)).save(pre + '_panel.png')
    payload = {'a': pa, 'b': pb, 'whole': whole, 'p99': p99, 'regions': out,
               'size': [a.shape[1], a.shape[0]]}
    if '--json' in sys.argv:
        p = sys.argv[sys.argv.index('--json') + 1]
        with open(p, 'w', encoding='utf-8') as fh:
            json.dump(payload, fh, indent=1)
        print('wrote', p)
    return 0


if __name__ == '__main__':
    sys.exit(main())
