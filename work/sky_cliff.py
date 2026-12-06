r"""Lift the cliff skyline out of probe 06 and composite it over the clean sky.

The probe band is a 128px bake: used as a full colour plate it goes mushy, and the
station's marble pavilion sits right in the middle of it.  But the cliffs are the
only thing in that band that is *darker* than the sky around it, while the marble
(and the fog shells, and the cloud deck) are brighter.  So instead of pasting the
band, this script extracts a luminance silhouette and paints the cliff colour over
the already-clean panorama.  The pavilion drops out with the rest of the bright
geometry instead of having to be masked.

    python work/sky_cliff.py --out tmp/sky/sky_cliff.png
"""
import argparse
import math
import os

from PIL import Image, ImageFilter, ImageStat

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SKY = os.path.join(ROOT, 'tmp', 'sky')
BAND = os.path.join(SKY, 'cube', 'RP_C01_POI_RailwayStation_1_Reflection_Probe_06_Ref_pano.png')
CAP = os.path.join(SKY, 'sky_pano.png')
W, H = 2048, 1024


def luma(c):
    return 0.2126 * c[0] + 0.7152 * c[1] + 0.0722 * c[2]


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--out', default=os.path.join(SKY, 'sky_cliff.png'))
    ap.add_argument('--cap', default=CAP)
    ap.add_argument('--band', default=BAND)
    ap.add_argument('--src_lo', type=float, default=2.0)
    ap.add_argument('--src_hi', type=float, default=30.0)
    ap.add_argument('--band_lo', type=float, default=4.0)
    ap.add_argument('--band_hi', type=float, default=30.0)
    ap.add_argument('--gain', type=float, default=1.15)
    ap.add_argument('--rel', type=float, default=0.86, help='cliff = luma below rel * local sky')
    ap.add_argument('--soft', type=float, default=2.0)
    a = ap.parse_args()

    cap = Image.open(a.cap).convert('RGB').resize((W, H), Image.BICUBIC)
    band = Image.open(a.band).convert('RGB').resize((W, H), Image.BICUBIC)
    band = band.point(lambda v: 255.0 * (max(0.0, v) / 255.0) ** (1 / 2.2))
    band = band.point(lambda v: min(255, int(v * a.gain)))

    # sky level per column: the bright end of that column's band is the cloud deck
    gray = band.convert('L')
    gp = gray.load()
    y_hi = int((90.0 - a.band_hi) / 180.0 * H)
    y_lo = int((90.0 - a.band_lo) / 180.0 * H)
    sky = []
    for i in range(W):
        col = sorted(gp[i, j] for j in range(y_hi, y_lo))
        sky.append(col[int(len(col) * 0.92)] if col else 0)
    mask = Image.new('L', (W, H), 0)
    mp = mask.load()
    for j in range(y_hi, y_lo):
        for i in range(W):
            v = gp[i, j]
            lim = sky[i] * a.rel
            if v < lim:
                mp[i, j] = min(255, int((lim - v) * 6))
    mask = mask.filter(ImageFilter.MaxFilter(3)).filter(ImageFilter.GaussianBlur(a.soft))
    print('  cliff coverage', round(sum(1 for v in mask.getdata() if v > 32) * 100.0 / (W * H), 2), '%')

    # colour plate: sampled from the band, weighted by the mask
    out = cap.copy()
    op, bp, mp = out.load(), band.load(), mask.load()
    cliff_mean, n = [0.0, 0.0, 0.0], 0
    for j in range(y_hi, y_lo):
        src_lat = a.src_lo + (90.0 - (j + 0.5) / H * 180.0 - a.band_lo) * (a.src_hi - a.src_lo) / (a.band_hi - a.band_lo)
        sj = int(max(0, min(H - 1, (90.0 - src_lat) / 180.0 * H)))
        for i in range(W):
            m = mp[i, j] / 255.0
            if m <= 0.0:
                continue
            c = bp[i, sj]
            base = op[i, j]
            op[i, j] = tuple(int(base[k] * (1 - m) + c[k] * m) for k in range(3))
            if m > 0.8:
                for k in range(3):
                    cliff_mean[k] += c[k]
                n += 1
    if n:
        print('  cliff mean', [round(v / n) for v in cliff_mean])

    big = out.resize((4096, 2048), Image.BICUBIC).filter(
        ImageFilter.UnsharpMask(radius=1.4, percent=45, threshold=2))
    big.save(a.out)
    big.resize((1365, 683)).save(os.path.splitext(a.out)[0] + '_prev.png')
    print('wrote', a.out, big.size)


if __name__ == '__main__':
    main()
