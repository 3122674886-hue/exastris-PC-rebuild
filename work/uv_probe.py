r"""Scan one mesh's vertex buffer for the offset that holds a unit-length normal.

The channel table says normals live in stream 1, but neither "stream 1 starts after
12*vcount bytes" nor "everything is interleaved from 0" yields unit normals, so this
brute-forces (base, offset, format) and ranks candidates by how many vertices come out
with |n| ~= 1.  Run on a few meshes to find the pattern, then generalise.

    python work/uv_probe.py MS_C01_Chair_001_LOD0 MS_C01_RS_Station_Room_A_Wall_001_01
"""
import json, math, os, struct, sys

ROOT = r'D:\Desktop\ExAstris'
sys.path[:0] = [os.path.join(ROOT, 'pylibs'), os.path.join(ROOT, 'work')]
import exa_ab; exa_ab.install()
import UnityPy
import mesh_probe as M
import mesh_export4 as E

FMT = {
    'f16x3': ('<3e', 6),
    'f16x4': ('<4e', 8),
    'f32x3': ('<3f', 12),
    'f32x4': ('<4f', 16),
    's16x4': ('<4h', 8),
    's8x4':  ('<4b', 4),
}


def load(meshname):
    names = json.load(open(os.path.join(ROOT, 'out', 'p2', 'pidname.json'), encoding='utf-8'))
    keys = [k for k, v in names.items() if v == meshname]
    b, pid = keys[0].rsplit('|', 1)
    env = UnityPy.load(M.bundle_path(b + '.ab'))
    for o in env.objects:
        if o.class_id == 43 and str(o.path_id) == pid:
            m = E.parse_mesh(o.get_raw_data())
            return m, E.vertex_bytes(m, None)


def unit_frac(vd, vc, stride, base, off, fmt, sample=120):
    code, size = FMT[fmt]
    scale = 32767.0 if fmt.startswith('s16') else (127.0 if fmt.startswith('s8') else 1.0)
    good = tot = 0
    for i in range(0, vc, max(1, vc // sample)):
        o = base + i * stride + off
        if o + size > len(vd):
            return 0.0, 0
        n = struct.unpack_from(code, vd, o)
        n = [x / scale for x in n[:3]]
        ln = math.sqrt(sum(x * x for x in n))
        tot += 1
        if abs(ln - 1.0) < 0.02:
            good += 1
    return good / max(tot, 1), tot


def scan(meshname):
    m, vd = load(meshname)
    vc, stride = m['vcount'], len(vd) // m['vcount']
    print(f'\n{meshname}  vc={vc} stride={stride} bytes={len(vd)}')
    res = []
    for base in (0, 12 * vc, 16 * vc):
        if base >= len(vd):
            continue
        for off in range(0, stride - 2, 2):
            for fmt in FMT:
                f, tot = unit_frac(vd, vc, stride, base, off, fmt)
                if f > 0.5:
                    res.append((f, base, off, fmt))
    res.sort(reverse=True)
    for f, base, off, fmt in res[:8]:
        print(f'   {f*100:5.1f}%  base={base:6d} off={off:2d} {fmt}')
    if not res:
        print('   no candidate above 50%')


if __name__ == '__main__':
    for name in (sys.argv[1:] or ['MS_C01_Chair_001_LOD0', 'MS_C01_RS_Station_Room_A_Wall_001_01',
                                  'MS_C01_RS_Station_Track_001_01']):
        scan(name)
