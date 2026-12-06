r"""Compose the sky panorama's horizon band from the high probe, with the station painted out.

`sky_pano.py` is trustworthy only above ~46 degrees: lower down the station's own
bakes caught the white SkyCube_Fog shells, so it synthesises flat haze.  Probe 06
stands above the plaza, and between roughly 13 and 34 degrees it sees the real
cliff wall and the cloud deck instead of the roofs.  That band is lifted into the
panorama here.

The band also caught the station's marble pavilion and a row of columns.  Rendered
marble is almost neutral (saturation < 0.09) while cloud and cliff are not
(> 0.12), so the pavilion is a large low-saturation blob that can be masked and
replaced by the surrounding sky/rock.  Everything below `--band_lo` continues as
haze, the same way `sky_pano.py` builds it.

Output is the 4096x2048 equirect the skybox consumes:

    python work/sky_hybrid2.py --out tmp/sky/sky_hybrid2.png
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


def sat(c):
    mx, mn = max(c), min(c)
    return 0.0 if mx == 0 else (mx - mn) / mx


def station_mask(im, smax, vmin, lat_lo, lat_hi):
    """Binary mask of the low-saturation marble, opened to drop speckle."""
    w, h = im.size
    px = im.load()
    m = Image.new('L', (w, h), 0)
    mp = m.load()
    y_hi = int((90.0 - lat_hi) / 180.0 * h)
    y_lo = int((90.0 - lat_lo) / 180.0 * h)
    for j in range(y_hi, y_lo):
        for i in range(w):
            c = px[i, j]
            if sat(c) < smax and max(c) / 255.0 > vmin:
                mp[i, j] = 255
    m = m.filter(ImageFilter.MinFilter(5)).filter(ImageFilter.MaxFilter(7))
    return m


def fill_from_row_median(im, mask, win=48):
    """Replace masked pixels with the median of the unmasked ones nearby in the row."""
    import bisect
    w, h = im.size
    px, mp = im.load(), mask.load()
    for j in range(h):
        row = [i for i in range(w) if not mp[i, j]]
        if not row or len(row) == w:
            continue
        for i in range(w):
            if not mp[i, j]:
                continue
            lo = bisect.bisect_left(row, i - win)
            hi = bisect.bisect_right(row, i + win)
            near = row[lo:hi]
            if len(near) < 4:
                near = row
            cols = [px[k, j] for k in near]
            px[i, j] = tuple(int(sorted(c[c_i] for c in cols)[len(cols) // 2]) for c_i in range(3))
    return im


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--out', default=os.path.join(SKY, 'sky_hybrid2.png'))
    ap.add_argument('--cap', default=CAP)
    ap.add_argument('--band', default=BAND)
    ap.add_argument('--src_lo', type=float, default=13.0, help='band source elevation at --band_lo')
    ap.add_argument('--src_hi', type=float, default=34.0, help='band source elevation at --band_hi')
    ap.add_argument('--band_lo', type=float, default=4.0, help='below this: haze')
    ap.add_argument('--band_hi', type=float, default=36.0, help='above this: the clean cap')
    ap.add_argument('--gain', type=float, default=0.95)
    ap.add_argument('--mask_s', type=float, default=0.09)
    ap.add_argument('--mask_v', type=float, default=0.35)
    ap.add_argument('--mask_lat', type=float, default=24.0)
    ap.add_argument('--haze_color', default='196,208,220')
    a = ap.parse_args()
    haze_col = tuple(float(v) for v in a.haze_color.split(','))

    cap = Image.open(a.cap).convert('RGB').resize((W, H), Image.BICUBIC)
    band = Image.open(a.band).convert('RGB').resize((W, H), Image.BICUBIC)
    # the bakes are linear radiance; the pano pipeline already gamma'd the cap
    band = band.point(lambda v: 255.0 * (max(0.0, v) / 255.0) ** (1 / 2.2))
    band = band.point(lambda v: min(255, int(v * a.gain)))

    mask = station_mask(band, a.mask_s, a.mask_v, a.band_lo - 1.0, a.mask_lat + 2.0)
    n = sum(1 for v in mask.getdata() if v)
    print(f'  station mask {n} px ({100.0 * n / (W * H):.2f}% of the pano)')
    band = fill_from_row_median(band, mask)
    # soften the patch before it is upscaled
    soft = band.filter(ImageFilter.GaussianBlur(2.0))
    band = Image.composite(soft, band, mask)

    out = Image.new('RGB', (W, H))
    cp, bp, op = cap.load(), band.load(), out.load()
    for j in range(H):
        lat = 90.0 - (j + 0.5) / H * 180.0
        if lat >= a.band_hi:
            for i in range(W):
                op[i, j] = cp[i, j]
            continue
        if lat > a.band_lo:
            src_lat = a.src_lo + (lat - a.band_lo) * (a.src_hi - a.src_lo) / (a.band_hi - a.band_lo)
            sj = int(max(0, min(H - 1, (90.0 - src_lat) / 180.0 * H)))
            t_cap = 0.0
            if lat >= a.band_hi - 6.0:
                t_cap = (lat - (a.band_hi - 6.0)) / 6.0
            t_bot = 1.0
            if lat <= a.band_lo + 3.0:
                t_bot = (lat - a.band_lo) / 3.0
            for i in range(W):
                c, b = cp[i, j], bp[i, sj]
                col = [b[k] * (1 - t_cap) + c[k] * t_cap for k in range(3)]
                if t_bot < 1.0:
                    jb = min(H - 1, int((90.0 - a.band_lo) / 180.0 * H))
                    hz = bp[i, jb]
                    col = [hz[k] * (1 - t_bot) + col[k] * t_bot for k in range(3)]
                op[i, j] = tuple(int(max(0, min(255, v))) for v in col)
            continue
        jb = min(H - 1, int((90.0 - a.band_lo) / 180.0 * H))
        t = max(0.0, min(1.0, (lat - (a.band_lo - 14.0)) / 14.0)) ** 0.5 if lat > a.band_lo - 14.0 else 0.0
        for i in range(W):
            b = bp[i, jb]
            op[i, j] = tuple(int(haze_col[k] * (1 - t) + b[k] * t) for k in range(3))

    out = out.filter(ImageFilter.GaussianBlur(0.6))
    big = out.resize((4096, 2048), Image.BICUBIC).filter(
        ImageFilter.UnsharpMask(radius=1.6, percent=55, threshold=2))
    big.save(a.out)
    big.resize((1365, 683)).save(os.path.splitext(a.out)[0] + '_prev.png')
    print('wrote', a.out, big.size)


if __name__ == '__main__':
    main()
