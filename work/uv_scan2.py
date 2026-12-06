r"""Score candidate UV channels in a mesh's vertex buffer.

A usable UV set should (a) vary, (b) sit in a modest range (0..8 covers tiling), and
(c) repeat consistently between vertices that share a face.  We rank (base, offset,
format) triples for the whole scene and look for a layout that a majority of meshes
agree on, instead of guessing one mesh at a time.
"""
import json, os, struct, sys

ROOT = r'D:\Desktop\ExAstris'
sys.path[:0] = [os.path.join(ROOT, 'pylibs'), os.path.join(ROOT, 'work')]
import exa_ab; exa_ab.install()
import UnityPy
import mesh_probe as M
import mesh_export4 as E

FORMATS = {'f16': ('e', 2), 'f32': ('f', 4), 's16': ('h', 2), 's8': ('b', 1)}


def load(meshname, names, rev):
    key = rev[meshname][0]
    b, pid = key.rsplit('|', 1)
    env = UnityPy.load(M.bundle_path(b + '.ab'))
    for o in env.objects:
        if o.class_id == 43 and str(o.path_id) == pid:
            m = E.parse_mesh(o.get_raw_data())
            return m, E.vertex_bytes(m, None)
    return None, None


def uv_score(vd, vc, stride, base, off, fmt, sample=200):
    ch, size = FORMATS[fmt]
    scale = 32767.0 if fmt == 's16' else (127.0 if fmt == 's8' else 1.0)
    us, vs = [], []
    for i in range(0, vc, max(1, vc // sample)):
        o = base + i * stride + off
        if o + size * 2 > len(vd):
            return None
        u, v = struct.unpack_from('<' + ch * 2, vd, o)
        us.append(u / scale); vs.append(v / scale)
    if not us:
        return None
    span_u = max(us) - min(us)
    span_v = max(vs) - min(vs)
    within = sum(1 for u, v in zip(us, vs) if -16 <= u <= 16 and -16 <= v <= 16) / len(us)
    if within < 0.95:
        return 0.0
    if span_u < 0.05 or span_v < 0.05:      # constant channel = not a UV
        return 0.0
    return min(1.0, within) * (min(span_u, 4.0) + min(span_v, 4.0)) / 8.0


def scan(meshname, names, rev, top=6):
    m, vd = load(meshname, names, rev)
    if not vd:
        print(f'{meshname}: no data'); return
    vc = m['vcount']; stride = len(vd) // vc
    res = []
    for base in sorted({0, 12 * vc}):
        if base + vc * stride > len(vd) + stride:
            continue
        for off in range(0, stride - 4, 2):
            for fmt in FORMATS:
                s = uv_score(vd, vc, stride, base, off, fmt)
                if s and s > 0.15:
                    res.append((round(s, 3), base, off, fmt))
    res.sort(reverse=True)
    print(f'{meshname} vc={vc} stride={stride}: ' + (
        ', '.join(f'{s}@base{b}+{o}/{f}' for s, b, o, f in res[:top]) or 'none'))


if __name__ == '__main__':
    names = json.load(open(os.path.join(ROOT, 'out', 'p2', 'pidname.json'), encoding='utf-8'))
    rev = {}
    for k, v in names.items():
        rev.setdefault(v, []).append(k)
    for nm in (sys.argv[1:] or ['MS_C01_Chair_001_LOD0',
                                'MS_C01_RS_Station_Room_A_Wall_001_01',
                                'MS_C01_RS_Station_Track_001_01',
                                'MS_C01_RS_Station_Ground_001_01',
                                'MS_C03_Stele_001']):
        scan(nm, names, rev)
