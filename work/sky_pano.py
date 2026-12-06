r"""Build the sky panorama the game never shipped as a Texture2D.

The railway station chunk carries 11 baked reflection probes
(`RP_C01_POI_RailwayStation_1_Reflection Probe_0x_Ref`).  Four of them stand
outdoors and their cubemaps contain the real, sampled sky: gradient, cumulus
layout, the ring arcs and the haze band.  This script merges those four into a
single equirect panorama and exports:

  tmp/sky/sky_pano.png          4096x2048 equirect (display-referred)
  tmp/sky/sky_pano_prev.png     1365x683 preview
  tmp/sky/sky_pano_stats.json   sky/horizon colour stats for shader tuning

  python work/sky_pano.py [--probes 01_Ref,04_Ref,...] [--out tmp/sky]

Geometry (cliffs, plaza, buildings) is removed by an elevation gate plus a
relative-luminance filter: below `--horizon` degrees the panorama fades to the
horizon colour so the real scene's own terrain meets it.
"""
import argparse
import json
import math
import os
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
sys.path[:0] = [os.path.join(ROOT, 'pylibs'), os.path.join(ROOT, 'work')]

from PIL import Image, ImageFilter

CUBE_DIR = os.path.join(ROOT, 'tmp', 'sky', 'cube')
OUTDOOR = ['01_Ref', '04_Ref', '05_Ref', '06_Ref']


def face_files(tag, stem=None):
    stem = stem or f'RP_C01_POI_RailwayStation_1_Reflection_Probe_{tag}'
    fs = []
    for i in range(6):
        p = os.path.join(CUBE_DIR, f'{stem}_f{i}.png')
        if not os.path.exists(p):
            return None
        fs.append(Image.open(p).convert('RGB'))
    return fs


def sample_face(img, u, v):
    """u,v in [-1,1]; Unity cubemap rows are stored bottom-up."""
    w, h = img.size
    x = (u * 0.5 + 0.5) * (w - 1)
    y = (1 - (v * 0.5 + 0.5)) * (h - 1)
    x0, y0 = max(0, min(w - 2, int(x))), max(0, min(h - 2, int(y)))
    fx, fy = x - x0, y - y0
    px = img.load()
    a, b = px[x0, y0], px[x0 + 1, y0]
    c, d = px[x0, y0 + 1], px[x0 + 1, y0 + 1]
    return tuple(
        (a[k] * (1 - fx) + b[k] * fx) * (1 - fy) + (c[k] * (1 - fx) + d[k] * fx) * fy
        for k in range(3))


def cube_color(faces, dx, dy, dz):
    ax, ay, az = abs(dx), abs(dy), abs(dz)
    if ax >= ay and ax >= az:
        if dx > 0:
            f, u, v = 0, -dz / ax, -dy / ax
        else:
            f, u, v = 1, dz / ax, dy / ax
    elif ay >= az:
        if dy > 0:
            f, u, v = 2, dx / ay, dz / ay
        else:
            f, u, v = 3, dx / ay, dz / ay
    else:
        if dz > 0:
            f, u, v = 4, dx / az, -dy / az
        else:
            f, u, v = 5, -dx / az, -dy / az
    return sample_face(faces[f], u, v)


HAZE_COLOR = (205.0, 219.0, 232.0)


def build(probes, W, H, clip_deg, haze_amt=0.55, shape=0.45, proxy=None, horizon_deg=12.0):
    """Upper sky from the bakes, lower sky as a smooth analytic haze.

    The probes also captured the white SkyCube_Fog shells and the plaza, so only
    the cap above `clip_deg` is trustworthy.  The cap is kept per-column; every
    row below it is a single global gradient (per-column would smear the clouds
    into vertical streaks), derived from the median colour of the clean cap.
    """
    cubes = []
    for tag in probes:
        fs = face_files(tag)
        if fs is None:
            print('  missing faces for', tag)
            continue
        cubes.append((tag, fs))
    print('  probes:', [t for t, _ in cubes])
    lat_c = math.radians(clip_deg)
    lat_h = math.radians(horizon_deg)
    lat_blend = math.radians(min(89.0, clip_deg + 10.0))
    pfaces = None
    if proxy:
        pfaces = [Image.open(os.path.join(CUBE_DIR, f'{proxy}_f{i}.png')).convert('RGB') for i in range(6)]
    rows = {}
    for j in range(H):
        lat = math.pi / 2 - (j + 0.5) / H * math.pi
        if lat <= lat_c and (pfaces is None or lat <= lat_h):
            continue
        cl, sl = math.cos(lat), math.sin(lat)
        row = []
        for i in range(W):
            lon = (i + 0.5) / W * 2 * math.pi - math.pi
            dx, dy, dz = cl * math.sin(lon), sl, cl * math.cos(lon)
            cols = [cube_color(fs, dx, dy, dz) for _, fs in cubes]
            col = max(cols, key=lambda c: 0.213 * c[0] + 0.715 * c[1] + 0.072 * c[2])
            if pfaces is not None and lat < lat_c + math.radians(4):
                # the station bakes have the fog shells here; borrow the sky from
                # the cinematic probe, fading over 4 degrees into the cap
                w = max(0.0, min(1.0, (lat - lat_c) / math.radians(4)))
                pc = cube_color(pfaces, dx, dy, dz)
                pl = 0.213 * pc[0] + 0.715 * pc[1] + 0.072 * pc[2]
                sky = (pl > 95) and not (pc[1] > pc[0] + 10 and pc[1] >= pc[2])
                if sky:
                    col = [col[k] * w + pc[k] * (1 - w) for k in range(3)]
                elif w >= 1.0:
                    pass
                else:
                    col = None
            row.append(col)
        # fill geometry holes of a proxy row from the valid neighbours (linear pass)
        if any(c is None for c in row):
            nxt = [None] * W
            last = None
            for i in range(W - 1, -1, -1):
                if row[i] is not None:
                    last = i
                nxt[i] = last
            prev = None
            for i in range(W):
                if row[i] is not None:
                    prev = i
                    continue
                lo, hi = prev, nxt[i]
                if lo is None and hi is None:
                    continue
                if lo is None:
                    row[i] = list(row[hi])
                elif hi is None:
                    row[i] = list(row[lo])
                else:
                    t = (i - lo) / (hi - lo)
                    row[i] = [row[lo][k] * (1 - t) + row[hi][k] * t for k in range(3)]
            if any(c is None for c in row):
                continue
        rows[j] = row

    def median_row(j):
        out = []
        for i in range(W):
            out.append(tuple(sorted(rows[j][i][k] for _ in range(1))[0] for k in range(3)))
        return out

    prof = {}
    for j, row in rows.items():
        med = []
        for k in range(3):
            v = sorted(c[k] for c in row)
            med.append(v[len(v) // 2])
        prof[j] = med

    lat_of = lambda j: math.pi / 2 - (j + 0.5) / H * math.pi
    j_cap = max(rows)                       # row closest to the cap edge
    # per-column profile a little above the edge, median over rows + wide box blur:
    # smooth enough that the haze below it cannot streak, still follows the sky
    band = [j for j in rows if abs(lat_of(j) - math.radians(clip_deg + 4)) < math.radians(4)]
    if not band:
        band = [j_cap]
    cap_prof = []
    for i in range(W):
        ch = []
        for k in range(3):
            v = sorted(rows[j][i][k] for j in band)
            ch.append(v[len(v) // 2])
        cap_prof.append(ch)
    win = 40
    smooth = []
    for i in range(W):
        acc = [0.0, 0.0, 0.0]
        for d in range(-win, win + 1):
            c = cap_prof[(i + d) % W]
            for k in range(3):
                acc[k] += c[k]
        smooth.append([v / (2 * win + 1) for v in acc])
    cap_prof = smooth
    hc = HAZE_COLOR
    cap_col = [sum(c[k] for c in cap_prof) / W for k in range(3)]
    haze = [cap_col[k] * (1 - haze_amt) + hc[k] * haze_amt for k in range(3)]

    im = Image.new('RGB', (W, H))
    px = im.load()
    for j in range(H):
        lat = lat_of(j)
        if j in rows:
            row = rows[j]
            w = 1.0
            if lat < lat_blend and lat > lat_c:
                w = (lat - lat_c) / (lat_blend - lat_c)    # 0 at edge -> 1 above
                w = max(0.0, min(1.0, w))
            for i in range(W):
                c = row[i]
                col = [c[k] * w + prof[j][k] * (1 - w) for k in range(3)]
                px[i, j] = tuple(int(max(0, min(255, v))) for v in col)
        else:
            t = max(0.0, min(1.0, lat / lat_c)) ** shape
            for i in range(W):
                c = cap_prof[i]
                col = [haze[k] * (1 - t) + c[k] * t for k in range(3)]
                px[i, j] = tuple(int(max(0, min(255, v))) for v in col)
    # the reconstructed band below the cap is a smooth sky: blur it horizontally
    # so residue of the per-column profile cannot show up as vertical streaks once
    # the post grade stretches the contrast
    for j in range(H):
        lat = lat_of(j)
        if lat >= lat_c - math.radians(2):
            continue
        row = im.crop((0, j, W, j + 1))
        k = max(3, int(W * 0.06)) | 1
        row = row.filter(ImageFilter.BoxBlur((k, 0)))
        im.paste(row, (0, j))
    out = im.filter(ImageFilter.GaussianBlur(0.7))
    return out, [round(v, 1) for v in haze]


def stats(im, label):
    w, h = im.size
    top = im.crop((0, 0, w, h // 3))
    s = top.resize((256, 85)).getdata()
    vals = sorted(0.213 * r + 0.715 * g + 0.072 * b for r, g, b in s)
    n = len(vals)
    out = {'mean': sum(vals) / n / 255}
    for q in (5, 25, 50, 75, 95):
        out[f'p{q}'] = vals[int(n * q / 100)] / 255
    print(f'  {label} sky-upper-third {out}')
    return out


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--probes', default=','.join(OUTDOOR))
    ap.add_argument('--out', default=os.path.join(ROOT, 'tmp', 'sky'))
    ap.add_argument('--width', type=int, default=1024, help='working width')
    ap.add_argument('--final', type=int, default=4096)
    ap.add_argument('--clip', type=float, default=46.0, help='below this elevation the sky is rebuilt as haze')
    ap.add_argument('--haze', type=float, default=0.55)
    ap.add_argument('--gamma', type=float, default=2.2, help='linear -> display for the bake')
    ap.add_argument('--haze_color', default='205,219,232')
    ap.add_argument('--proxy', default='')
    ap.add_argument('--horizon', type=float, default=12.0)
    ap.add_argument('--gain', default='1,1,1', help='per-channel display gain for the cap')
    a = ap.parse_args()
    global HAZE_COLOR
    HAZE_COLOR = tuple(float(v) for v in a.haze_color.split(','))
    os.makedirs(a.out, exist_ok=True)
    probes = [p if p.endswith('Ref') else p + '_Ref' for p in a.probes.split(',') if p]
    im, hz = build(probes, a.width, a.width // 2, a.clip, a.haze, proxy=a.proxy or None, horizon_deg=a.horizon)
    im.save(os.path.join(a.out, 'sky_pano_work.png'))
    print('  horizon colour', hz)
    im = im.point(lambda v: 255.0 * (max(0.0, v) / 255.0) ** (1.0 / a.gamma))
    gain = [float(v) for v in a.gain.split(',')]
    if gain != [1.0, 1.0, 1.0]:
        px = im.load()
        W2, H2 = im.size
        for y in range(H2):
            lat = math.pi / 2 - (y + 0.5) / H2 * math.pi
            g = 1.0
            for x in range(W2):
                r, gg, b = px[x, y]
                px[x, y] = (int(min(255, r * (1 + (gain[0] - 1) * g))),
                            int(min(255, gg * (1 + (gain[1] - 1) * g))),
                            int(min(255, b * (1 + (gain[2] - 1) * g))))
    big = im.resize((a.final, a.final // 2), Image.BICUBIC)
    big = big.filter(ImageFilter.UnsharpMask(radius=2.2, percent=55, threshold=1))
    big.save(os.path.join(a.out, 'sky_pano.png'))
    big.resize((1365, 683)).save(os.path.join(a.out, 'sky_pano_prev.png'))
    st = stats(big, 'pano')
    st['horizon'] = [round(v, 1) for v in hz]
    json.dump(st, open(os.path.join(a.out, 'sky_pano_stats.json'), 'w'), indent=1)
    print('  wrote', os.path.join(a.out, 'sky_pano.png'), big.size)


if __name__ == '__main__':
    main()
