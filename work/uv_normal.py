r"""Find the normal channel by comparing candidate vectors against geometry.

We already trust positions and indices (the OBJ export looks right), so for every
triangle we can compute its face normal and, per vertex, the area-weighted average of
the adjacent face normals.  A real normal channel must agree with that within a few
degrees; random bytes will not.  Once the normal channel is located, the remaining
4-byte channel in a 40-byte vertex is almost certainly UV0.
"""
import json, math, os, struct, sys

ROOT = r'D:\Desktop\ExAstris'
sys.path[:0] = [os.path.join(ROOT, 'pylibs'), os.path.join(ROOT, 'work')]
import exa_ab; exa_ab.install()
import UnityPy
import mesh_probe as M
import mesh_export4 as E

FMT = {'f16x3': ('e', 2, 3), 'f16x4': ('e', 2, 4), 'f32x3': ('f', 4, 3),
       'f32x4': ('f', 4, 4), 's8x3': ('b', 1, 3), 's16x3': ('h', 2, 3)}


def load(meshname, rev):
    key = rev[meshname][0]
    b, pid = key.rsplit('|', 1)
    env = UnityPy.load(M.bundle_path(b + '.ab'))
    for o in env.objects:
        if o.class_id == 43 and str(o.path_id) == pid:
            m = E.parse_mesh(o.get_raw_data())
            return m, E.vertex_bytes(m, None)
    return None, None


def geometry(vd, m):
    vc = m['vcount']
    pos = [struct.unpack_from('<3f', vd, i * 12) for i in range(vc)]
    # indices come from the same stream tail for these meshes: rebuild from the mesh file
    return pos


def face_normals(pos, tris):
    acc = [None] * len(pos)
    for i in range(0, len(tris) - 2, 3):
        a, b, c = tris[i], tris[i + 1], tris[i + 2]
        if max(a, b, c) >= len(pos):
            continue
        p0, p1, p2 = pos[a], pos[b], pos[c]
        u = [p1[k] - p0[k] for k in range(3)]
        v = [p2[k] - p0[k] for k in range(3)]
        n = [u[1] * v[2] - u[2] * v[1], u[2] * v[0] - u[0] * v[2], u[0] * v[1] - u[1] * v[0]]
        ln = math.sqrt(sum(x * x for x in n))
        if ln < 1e-9:
            continue
        n = [x / ln for x in n]
        for idx in (a, b, c):
            acc[idx] = n if acc[idx] is None else [acc[idx][k] + n[k] for k in range(3)]
    return acc


def norm(v):
    ln = math.sqrt(sum(x * x for x in v)) or 1.0
    return [x / ln for x in v]


def main():
    names = json.load(open(os.path.join(ROOT, 'out', 'p2', 'pidname.json'), encoding='utf-8'))
    rev = {}
    for k, v in names.items():
        rev.setdefault(v, []).append(k)
    bins = os.path.join(ROOT, 'tmp', 'meshes')
    for meshname in (sys.argv[1:] or ['MS_C01_Chair_001_LOD0',
                                      'MS_C01_RS_Station_Room_A_Wall_001_01',
                                      'MS_C01_RS_Station_Track_001_01']):
        m, vd = load(meshname, rev)
        if not vd:
            continue
        b = open(os.path.join(bins, meshname + '.bin'), 'rb').read()
        magic, vc, ic, flags = struct.unpack_from('<IIIi', b, 0)
        pos = [struct.unpack_from('<3f', b, 16 + i * 12) for i in range(vc)]
        p = 16 + vc * 12 + (vc * 12 if flags & 1 else 0) + (vc * 8 if flags & 2 else 0)
        tris = list(struct.unpack_from('<%dI' % ic, b, p))
        acc = face_normals(pos, tris)
        stride = len(vd) // vc
        scored = []
        for base in (0, 12 * vc):
            for off in range(0, stride - 8, 2):
                for name, (ch, size, dim) in FMT.items():
                    if off + size * 3 > stride:
                        continue
                    err = n = 0
                    for i in range(0, vc, max(1, vc // 150)):
                        if acc[i] is None:
                            continue
                        o = base + i * stride + off
                        if o + size * 3 > len(vd):
                            break
                        try:
                            vec = struct.unpack_from('<' + ch * dim, vd, o)[:3]
                        except struct.error:
                            break
                        vec = [float(x) for x in vec]
                        ln = math.sqrt(sum(x * x for x in vec))
                        if ln < 1e-6:
                            err += 90; n += 1; continue
                        vec = [x / ln for x in vec]
                        ref = norm(acc[i])
                        dot = max(-1.0, min(1.0, sum(vec[k] * ref[k] for k in range(3))))
                        err += math.degrees(math.acos(dot)); n += 1
                    if n:
                        scored.append((err / n, base, off, name, n))
        scored.sort()
        best = ', '.join(f'{e:.1f}deg@base{ba}+{o}/{nm}' for e, ba, o, nm, _ in scored[:4])
        print(f'{meshname} vc={vc} stride={stride} tris={ic // 3}: {best or "none"}')


if __name__ == '__main__':
    main()
