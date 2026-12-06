r"""Export a Unity Cubemap (class 89) - the baked reflection probe EXRs.

The railway station's whole environment (sky included) was baked into
    Assets/ArtRes/Env/C01/C01_POI_RailwayStation_CG/Maps/ReflectionProbes/
    RP_C01_POI_RailwayStation_CG_Reflection Probe_01_Ref.exr
which ships as a 128x128 ASTC cubemap inside the 6-face/mip chain of the
bundle's .resS stream.  Flipping it into an equirect panorama gives us the one
piece of *original* sky colour that the game actually stores.

  python work/cubemap_export.py --out tmp/sky/cube <bundle> [...]
  python work/cubemap_export.py --list

Output per asset: <safe>_f0..f5.png (+X -X +Y -Y +Z -Z) and <safe>_pano.png.
Pure Python (no numpy in this interpreter).
"""
import argparse
import math
import os
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
sys.path[:0] = [os.path.join(ROOT, 'pylibs'), os.path.join(ROOT, 'work')]

import exa_ab; exa_ab.install()
import UnityPy
import texture2ddecoder
from PIL import Image
import mesh_probe as M
import mesh_export4 as E

ASTC = {47: (6, 6), 48: (4, 4), 49: (8, 8), 50: (6, 6), 51: (6, 6)}


def payload(d):
    data = d.get('image data') or b''
    if isinstance(data, dict):
        data = data.get('data') or b''
    data = bytes(data)
    sd = d.get('m_StreamData') or {}
    if not data and sd.get('size'):
        res = E.bundle_res(sd.get('path') or '')
        if res:
            off, size = int(sd.get('offset', 0)), int(sd['size'])
            data = res[off:off + size]
    return data


def mip_bytes(w, h, fmt):
    bw, bh = ASTC[fmt]
    return max(1, (w + bw - 1) // bw) * max(1, (h + bh - 1) // bh) * 16


def face_buffers(data, w, h, mips, fmt, layout='face', mip=0):
    chain = sum(mip_bytes(max(1, w >> i), max(1, h >> i), fmt) for i in range(mips))
    cw, ch = max(1, w >> mip), max(1, h >> mip)
    off = sum(mip_bytes(max(1, w >> i), max(1, h >> i), fmt) for i in range(mip))
    size = mip_bytes(cw, ch, fmt)
    if layout == 'face':
        bufs = [data[f * chain + off:f * chain + off + size] for f in range(6)]
    else:
        level = sum(6 * mip_bytes(max(1, w >> i), max(1, h >> i), fmt) for i in range(mip))
        bufs = [data[level + f * size:level + (f + 1) * size] for f in range(6)]
    return bufs, cw, ch


def decode_faces(bufs, w, h, fmt):
    bw, bh = ASTC[fmt]
    faces = []
    for b in bufs:
        raw = texture2ddecoder.decode_astc(b, w, h, bw, bh)
        img = Image.frombytes('RGBA', (w, h), raw, 'raw', 'BGRA').convert('RGB')
        faces.append(img)                      # Unity rows are bottom-up
    return faces


def face_px(faces, f, u, v, w, h):
    """u,v in [-1,1] on face f (Unity cube, rows bottom-up)."""
    x = (u * 0.5 + 0.5) * (w - 1)
    y = (v * 0.5 + 0.5) * (h - 1)          # v up in image space (bottom-up image)
    x0, y0 = int(math.floor(x)), int(math.floor(y))
    x1, y1 = min(x0 + 1, w - 1), min(y0 + 1, h - 1)
    fx, fy = x - x0, y - y0
    d = faces[f].load()
    c00, c01 = d[x0, y0], d[x1, y0]
    c10, c11 = d[x0, y1], d[x1, y1]
    return tuple(
        c00[k] * (1 - fx) * (1 - fy) + c01[k] * fx * (1 - fy) +
        c10[k] * (1 - fx) * fy + c11[k] * fx * fy for k in range(3))


def pano(faces, w, h, out_w=None):
    W = out_w or w * 8
    H = W // 2
    im = Image.new('RGB', (W, H))
    px = im.load()
    for j in range(H):
        lat = math.pi / 2 - (j + 0.5) / H * math.pi
        cl, sl = math.cos(lat), math.sin(lat)
        for i in range(W):
            lon = (i + 0.5) / W * 2 * math.pi - math.pi
            dx, dy, dz = cl * math.sin(lon), sl, cl * math.cos(lon)
            ax, ay, az = abs(dx), abs(dy), abs(dz)
            if ax >= ay and ax >= az:
                if dx > 0:
                    f, u, v = 0, -dz / ax, -dy / ax
                else:
                    f, u, v = 1, dz / ax, -dy / ax
            elif ay >= az:
                if dy > 0:
                    f, u, v = 2, dx / ay, dz / ay
                else:
                    f, u, v = 3, dx / ay, -dz / ay
            else:
                if dz > 0:
                    f, u, v = 4, dx / az, -dy / az
                else:
                    f, u, v = 5, -dx / az, -dy / az
            px[i, j] = tuple(int(min(255, max(0, c))) for c in face_px(faces, f, u, v, w, h))
    return im


def export(target, out_dir):
    path = M.bundle_path(target if target.endswith('.ab') else target + '.ab')
    env = UnityPy.load(path)
    n = 0
    for o in env.objects:
        if o.class_id != 89:
            continue
        try:
            d = o.read_typetree()
        except Exception as e:
            print('  FAIL tree', e)
            continue
        w, h = int(d['m_Width']), int(d['m_Height'])
        fmt = int(d['m_TextureFormat'])
        mips = int(d.get('m_MipCount') or 1)
        data = payload(d)
        name = d.get('m_Name') or str(o.path_id)
        print(f'  {name} {w}x{h} fmt={fmt} mips={mips} stream={len(data)}')
        if fmt not in ASTC or not data:
            print('  SKIP unsupported')
            continue
        safe = ''.join(c if c.isalnum() or c in '-_.' else '_' for c in name)
        done = False
        for layout in ('face', 'level'):
            bufs, cw, ch = face_buffers(data, w, h, mips, fmt, layout)
            if any(len(b) != mip_bytes(cw, ch, fmt) for b in bufs):
                print('  layout', layout, 'truncated'); continue
            faces = decode_faces(bufs, cw, ch, fmt)
            for i, f in enumerate(faces):
                f.save(os.path.join(out_dir, f'{safe}_f{i}.png'))
            p = pano(faces, cw, ch)
            p.save(os.path.join(out_dir, f'{safe}_pano.png'))
            print('  ok layout', layout, 'pano', p.size)
            n += 1
            done = True
            break
        if not done:
            print('  FAIL', name)
    return n


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--out', default=os.path.join(ROOT, 'tmp', 'sky', 'cube'))
    ap.add_argument('--list', action='store_true')
    ap.add_argument('targets', nargs='*')
    a = ap.parse_args()
    os.makedirs(a.out, exist_ok=True)
    if a.list:
        import sqlite3
        con = sqlite3.connect(f'file:{os.path.join(ROOT, "out", "p2", "exastris.sqlite")}?mode=ro', uri=True)
        for r in con.execute("select asset_path, bundle from asset where class_name='Cubemap' order by 1"):
            print(r[0], '|', r[1])
        return
    for t in a.targets:
        print(t)
        print('  exported', export(t, a.out))
    print('wrote', a.out)


main()
