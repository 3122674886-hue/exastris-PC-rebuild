r"""Recolour the HLOD rock atlas so it survives being lit a second time.

The HLOD rock albedo is a FullFactorBake (sun + GI already in the pixels).  Our scene lights
it again with the station's directional light, which pushes the painted grass islands from
an olive green to a loud chartreuse while leaving the rock slightly too neutral.  Two knobs
compensate without touching geometry:

  --desat K   blend the *green* pixels K of the way to their own luminance (kills the neon)
  --gain R,G,B per-channel gain applied to every pixel (restores the reference's blue cast)

Originals are kept once as `<name>.orig.png`; re-running always starts from the original.

    python work/cliff_recolor.py --desat 0.35 --gain 1.0,1.0,1.0
"""
import argparse
import glob
import os
import shutil

import numpy as np
from PIL import Image

TEX = r'D:\tools\test\tex'


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--desat', type=float, default=0.0)
    ap.add_argument('--gain', default='1,1,1')
    a = ap.parse_args()
    gain = np.array([float(v) for v in a.gain.split(',')], dtype=np.float32)
    files = sorted(glob.glob(os.path.join(TEX, 'T_Rock_HLOD_*_D*.png')))
    files = [f for f in files if not f.endswith('.orig.png')]
    for f in files:
        orig = f[:-4] + '.orig.png'
        if not os.path.exists(orig):
            shutil.copy2(f, orig)
        im = Image.open(orig).convert('RGB')
        px = np.asarray(im, dtype=np.float32) / 255.0
        if a.desat > 0:
            g = px[:, :, 1]
            mask = (g > px[:, :, 0] * 1.04) & (g > px[:, :, 2] * 1.12)
            lum = (px @ np.array([0.299, 0.587, 0.114], dtype=np.float32))[:, :, None]
            px[mask] = px[mask] * (1 - a.desat) + lum[mask] * a.desat
        px = np.clip(px * gain, 0.0, 1.0)
        out = Image.fromarray((px * 255.0 + 0.5).astype(np.uint8))
        out.save(f)
    print('recoloured', len(files), 'textures')


if __name__ == '__main__':
    main()
