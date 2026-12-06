r"""Export any Texture2D by walking the engine TypeTree, for objects UnityPy refuses to read.

`T_POI_RailwayStation_1_Terrain_001_0*_Mask` (the 4-splat control map) fails inside
UnityPy with "Expected to read 244 bytes, but only read 626440" because the object is
streamed: its 244-byte header must be parsed and the pixels fetched from the .resS by
hand.  This script parses the header with the official Texture2D tree and decodes the
payload itself.

    python work/tex_export2.py --names "T_POI_RailwayStation_1_Terrain_001_01_Mask" ...
    python work/tex_export2.py --all-slots M_RailwayStation_1_001_T4M M_RailwayStation_1_002_T4M
"""
import argparse, json, os, struct, sys

ROOT = r'D:\Desktop\ExAstris'
sys.path[:0] = [os.path.join(ROOT, 'pylibs'), os.path.join(ROOT, 'work')]
import exa_ab; exa_ab.install()
import UnityPy
import texture2ddecoder
from PIL import Image
from UnityPy.helpers.Tpk import get_typetree_node
import mesh_probe as M
import mesh_export4 as E

# Unity TextureFormat -> (decoder, block size)
KNOWN_FORMATS = set(range(0, 120))
ASTC = {48: (4, 4), 49: (5, 5), 50: (6, 6), 51: (8, 8), 52: (10, 10), 53: (12, 12)}
SIMPLE = {4: 'bc1', 5: 'bc2', 10: 'bc3', 12: 'etc2', 47: 'etc2a8', 45: 'bc7'}


def texture_dict(o, version):
    raw = o.get_raw_data()
    tree = [[n.m_Level, n.m_Type, n.m_Name, n.m_MetaFlag] for n in get_typetree_node(28, version).traverse()]
    M.set_tree(tree)
    out, p = {}, 0
    for k in M.KIDS[0]:
        name = M.NODES[k]['m_Name']
        v, p = M.read(k, raw, p)
        out[name] = v
    return out


def manual_texture(raw):
    """Read the Texture2D header by hand: this build writes an unaligned name and then
    pads to 4 bytes, so the typetree walk drifts.  Layout (2020.3):
        int32 nameLen + name, pad4, 8 bytes unknown, w, h, completeSize, pad,
        format, mipCount, ... , stream{ i64 offset, u32 size, string path }
    """
    namelen = struct.unpack_from('<i', raw, 0)[0]
    base = ((4 + namelen + 3) // 4) * 4 + 8
    w, h, complete, _pad, fmt, mips = struct.unpack_from('<iiiiii', raw, base)
    i = raw.find(b'archive:/')
    if i < 0:
        return None
    off = struct.unpack_from('<Q', raw, i - 16)[0]
    size = struct.unpack_from('<I', raw, i - 8)[0]
    plen = struct.unpack_from('<i', raw, i - 4)[0]
    path = raw[i:i + plen].decode('utf-8', 'replace').split(chr(0))[0]
    if not (0 < w <= 8192 and 0 < h <= 8192 and fmt in KNOWN_FORMATS):
        return None
    return {'m_Width': w, 'm_Height': h, 'm_TextureFormat': fmt, 'm_MipCount': mips,
            'm_CompleteImageSize': complete, 'image data': b'',
            'm_StreamData': {'offset': off, 'size': size, 'path': path}}


def decode(d, env):
    w, h = int(d['m_Width']), int(d['m_Height'])
    fmt = int(d['m_TextureFormat'])
    data = d.get('image data') or b''
    if isinstance(data, dict):
        data = data.get('data') or b''
    data = bytes(data)
    sd = d.get('m_StreamData') or {}
    if not data and sd.get('size'):
        res = E.bundle_res(sd.get('path') or '')
        if res:
            data = res[int(sd.get('offset', 0)):int(sd.get('offset', 0)) + int(sd['size'])]
    if not data:
        return None, fmt, w, h
    if fmt in ASTC:
        bw, bh = ASTC[fmt]
        raw = texture2ddecoder.decode_astc(data, w, h, bw, bh)
        return Image.frombytes('RGBA', (w, h), raw, 'raw', 'BGRA'), fmt, w, h
    if fmt in SIMPLE:
        call = getattr(texture2ddecoder, 'decode_' + SIMPLE[fmt])
        raw = call(data, w, h)
        return Image.frombytes('RGBA', (w, h), raw, 'raw', 'BGRA'), fmt, w, h
    return None, fmt, w, h


def export(name, out_dir, names, cache):
    keys = [k for k, v in names.items() if v == name]
    if not keys:
        return None
    b, pid = keys[0].rsplit('|', 1)
    if b not in cache:
        cache[b] = UnityPy.load(M.bundle_path(b + '.ab'))
    env = cache[b]
    for o in env.objects:
        if o.class_id == 28 and str(o.path_id) == pid:
            d = None
            try:
                d = texture_dict(o, o.version)
            except Exception:
                d = manual_texture(o.get_raw_data())
            if d is None:
                print(f'  FAIL {name}: header unparsed')
                return None
            try:
                img, fmt, w, h = decode(d, env)
            except Exception as e:
                print(f'  FAIL {name}: {type(e).__name__} {e}')
                return None
            if img is None:
                print(f'  FAIL {name}: format {fmt} {w}x{h} unsupported')
                return None
            safe = ''.join(c if c.isalnum() or c in '-_.' else '_' for c in name)
            img.save(os.path.join(out_dir, safe + '.png'))
            print(f'  ok {name} {w}x{h} fmt={fmt}')
            return safe + '.png'
    return None


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--names', default=os.path.join(ROOT, 'out', 'p2', 'pidname.json'))
    ap.add_argument('--mats', default=os.path.join(ROOT, 'tmp', 'materials.json'))
    ap.add_argument('--out', default=os.path.join(ROOT, 'tmp', 'tex'))
    ap.add_argument('--all-slots', nargs='*', default=[])
    ap.add_argument('textures', nargs='*')
    a = ap.parse_args()
    os.makedirs(a.out, exist_ok=True)
    names = json.load(open(a.names, encoding='utf-8'))
    cache = {}

    wanted = list(a.textures)
    extra = {}
    if a.all_slots:
        mats = json.load(open(a.mats, encoding='utf-8'))
        for mname in a.all_slots:
            for slot, tex in (mats.get(mname, {}).get('slots') or {}).items():
                if tex and tex not in wanted:
                    wanted.append(tex)
                    extra.setdefault(mname, {})[slot] = tex
    for t in wanted:
        export(t, a.out, names, cache)
    if extra:
        json.dump(extra, open(os.path.join(ROOT, 'tmp', 'terrain_slots.json'), 'w', encoding='utf-8'),
                  ensure_ascii=False, indent=1)
        print('slots ->', os.path.join(ROOT, 'tmp', 'terrain_slots.json'))


if __name__ == '__main__':
    main()
