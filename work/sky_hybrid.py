r"""Compose a sky panorama that keeps the real cliff wall but drops the duplicated station.

`sky_pano.png` (built from the outdoor bakes) is clean above ~46 degrees and then a
reconstructed haze, because the bakes also captured the white SkyCube_Fog shells lower
down.  `Reflection_Probe_06` stands higher up, so between roughly 15 and 45 degrees it
sees the surrounding cliffs and sky without the station floor in front of them.

This script stitches: probe-06 band for the horizon, `sky_pano.png` for the cap, and the
analytic haze below the band.  Output is an equirect used directly as the skybox.

    python work/sky_hybrid.py [--out tmp/sky/sky_hybrid.png]
"""
import argparse
import math
import os

from PIL import Image, ImageFilter

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SKY = os.path.join(ROOT, 'tmp', 'sky')
BAND = os.path.join(SKY, 'cube', 'RP_C01_POI_RailwayStation_1_Reflection_Probe_06_Ref_pano.png')
CAP = os.path.join(SKY, 'sky_pano.png')
W, H = 2048, 1024
HAZE = (196.0, 208.0, 220.0)


def srgb_band(path):
    im = Image.open(path).convert('RGB').resize((W, H), Image.BICUBIC)
    # the bakes are linear radiance, the pano pipeline already applied gamma to the cap
    return im.point(lambda v: 255.0 * (max(0.0, v) / 255.0) ** (1 / 2.2))


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--out', default=os.path.join(SKY, 'sky_hybrid.png'))
    ap.add_argument('--band_lo', type=float, default=2.0, help='below this: haze')
    ap.add_argument('--band_hi', type=float, default=34.0, help='above this: cap only')
    ap.add_argument('--band_gain', type=float, default=0.90)
    ap.add_argument('--src_lo', type=float, default=12.0, help='source elevation mapped to band_lo')
    ap.add_argument('--src_hi', type=float, default=46.0, help='source elevation mapped to band_hi')
    a = ap.parse_args()

    cap = Image.open(CAP).convert('RGB').resize((W, H), Image.BICUBIC)
    band = srgb_band(BAND).point(lambda v: min(255, int(v * a.band_gain)))
    out = Image.new('RGB', (W, H))
    cp, bp, op = cap.load(), band.load(), out.load()

    for j in range(H):
        lat = 90.0 - (j + 0.5) / H * 180.0
        for i in range(W):
            if lat >= a.band_hi:
                op[i, j] = cp[i, j]
            elif lat > a.band_lo:
                src_lat = a.src_lo + (lat - a.band_lo) * (a.src_hi - a.src_lo) / (a.band_hi - a.band_lo)
                sj = int(max(0, min(H - 1, (90.0 - src_lat) / 180.0 * H)))
                b_src = bp[i, sj]
                # cross-fade into the cap so the seam between the two sources disappears
                if lat >= a.band_hi - 6.0:
                    t = (lat - (a.band_hi - 6.0)) / 6.0
                elif lat <= a.band_lo + 6.0:
                    t = 0.0
                else:
                    t = 0.0
                c, b = cp[i, j], b_src
                op[i, j] = tuple(int(c[k] * t + b[k] * (1 - t)) for k in range(3))
            else:
                # haze, pulled from the bottom of the band so the join is continuous
                jb = min(H - 1, int((90.0 - a.band_lo) / 180.0 * H))
                b = bp[i, jb]
                t = max(0.0, min(1.0, (lat - (a.band_lo - 12.0)) / 12.0)) ** 0.45 if lat > a.band_lo - 12.0 else 0.0
                op[i, j] = tuple(int(HAZE[k] * (1 - t) + b[k] * t) for k in range(3))

    out = out.filter(ImageFilter.GaussianBlur(0.8))
    big = out.resize((4096, 2048), Image.BICUBIC).filter(
        ImageFilter.UnsharpMask(radius=1.6, percent=45, threshold=2))
    big.save(a.out)
    big.resize((1365, 683)).save(os.path.join(SKY, 'sky_hybrid_prev.png'))
    print('wrote', a.out, big.size)


if __name__ == '__main__':
    main()
