r"""Locate UV0 by edge continuity.

For a real UV channel, the two ends of a shared edge are close together in UV space
(texel density is continuous), so mean |dUV| across mesh edges is a small fraction of
the channel's own range.  Random bytes at the wrong offset score near 0.5 because
adjacent vertices are uncorrelated.  This avoids needing normals, which this build
apparently does not store.
"""
import json, math, os, struct, sys

ROOT = r'D:\Desktop\ExAstris'
sys.path[:0] = [os.path.join(ROOT, 'pylibs'), os.path.join(ROOT, 'work')]
import exa_ab; exa_ab.install()
import UnityPy
import mesh_probe as M
import mesh_export4 as E

FMT = {'f16': ('e', 2), 'f32': ('f', 4), 's16': ('h', 2)}
SCALE = {'f16': 1.0, 'f32': 1.0, 's16': 1 / 32767.0}


def load(meshname, rev):
    key = rev[meshname][0]
    b, pid = key.rsplit('|', 1)
    env = UnityPy.load(M.bundle_path(b + '.ab'))
    for o in env.objects:
        if o.class_id == 43 and str(o.path_id) == pid:
            m = E.parse_mesh(o.get_raw_data())
            return m, E.vertex_bytes(m, None)
    return None, None


def edges_from_bin(b):
    magic, vc, ic, flags = struct.unpack_from('<IIIi', b, 0)
    p = 16 + vc * 12 + (vc * 12 if flags & 1 else 0) + (vc * 8 if flags & 2 else 0)
    tris = list(struct.unpack_from('<%dI' % ic, b, p))
    es = set()
    for i in range(0, len(tris) - 2, 3):
        a, c, d = tris[i], tris[i + 1], tris[i + 2]
        for u, v in ((a, c), (c, d), (d, a)):
            es.add((min(u, v), max(u, v)))
    return vc, sorted(es)


def score(vd, vc, stride, edges, base, off, fmt, max_edges=250):
    ch, size = FMT[fmt]
    sc = SCALE[fmt]
    vals = {}
    for i in range(vc):
        o = base + i * stride + off
        if o + size * 2 > len(vd):
            return None
        u, v = struct.unpack_from('<' + ch * 2, vd, o)
        vals[i] = (u * sc, v * sc)
    us = [v[0] for v in vals.values()]; vs = [v[1] for v in vals.values()]
    span = max(max(us) - min(us), max(vs) - min(vs))
    if span < 0.02 or span > 1e4:
        return None
    step = max(1, len(edges) // max_edges)
    tot = n = 0
    for a, c in edges[::step]:
        if a >= vc or c >= vc:
            continue
        tot += math.hypot(vals[a][0] - vals[c][0], vals[a][1] - vals[c][1])
        n += 1
    if not n:
        return None
    return (tot / n) / span, span


def main():
    names = json.load(open(os.path.join(ROOT, 'out', 'p2', 'pidname.json'), encoding='utf-8'))
    rev = {}
    for k, v in names.items():
        rev.setdefault(v, []).append(k)
    bins = os.path.join(ROOT, 'tmp', 'meshes')
    for meshname in (sys.argv[1:] or ['MS_C01_Chair_001_LOD0',
                                      'MS_C01_RS_Station_Room_A_Wall_001_01',
                                      'MS_C01_RS_Station_Track_001_01',
                                      'MS_C01_RS_Station_Ground_001_01']):
        m, vd = load(meshname, rev)
        b = open(os.path.join(bins, meshname + '.bin'), 'rb').read()
        vc, edges = edges_from_bin(b)
        stride = len(vd) // vc
        out = []
        for base in (0, 12 * vc):
            for off in range(0, stride - 4, 2):
                for fmt in FMT:
                    r = score(vd, vc, stride, edges, base, off, fmt)
                    if r and r[0] < 0.25:
                        out.append((round(r[0], 4), round(r[1], 2), base, off, fmt))
        out.sort()
        print(f'{meshname} vc={vc} stride={stride} edges={len(edges)}: ' +
              (', '.join(f'{r}@b{ba}+{o}/{f}' for r, sp, ba, o, f in out[:5]) or 'none'))


if __name__ == '__main__':
    main()
