r"""Search (header, stride, offset) for the vertex attribute block that holds normals.

Sizes suggest an 8-byte prefix and 40 bytes per vertex, but stream layout may differ
per mesh (some meshes are split into two streams, some interleaved).  Normals are the
only attribute we can verify absolutely - a unit vector - so use them as the probe and
report what wins per mesh.
"""
import json, math, os, struct, sys

ROOT = r'D:\Desktop\ExAstris'
sys.path[:0] = [os.path.join(ROOT, 'pylibs'), os.path.join(ROOT, 'work')]
import exa_ab; exa_ab.install()
import UnityPy
import mesh_probe as M
import mesh_export4 as E


def load(meshname, rev):
    key = rev[meshname][0]
    b, pid = key.rsplit('|', 1)
    env = UnityPy.load(M.bundle_path(b + '.ab'))
    for o in env.objects:
        if o.class_id == 43 and str(o.path_id) == pid:
            m = E.parse_mesh(o.get_raw_data())
            return m, E.vertex_bytes(m, None)
    return None, None


def unit_frac(vd, vc, base, stride, off, fmt='<3e', size=6):
    ok = n = 0
    for i in range(vc):
        o = base + i * stride + off
        if o + size > len(vd):
            break
        x, y, z = struct.unpack_from(fmt, vd, o)
        if not all(abs(v) < 1e3 for v in (x, y, z)):
            n += 1
            continue
        L = math.sqrt(x * x + y * y + z * z)
        if abs(L - 1) < 0.01:
            ok += 1
        n += 1
    return (ok / n if n else 0.0), n


def main():
    names = json.load(open(os.path.join(ROOT, 'out', 'p2', 'pidname.json'), encoding='utf-8'))
    rev = {}
    for k, v in names.items():
        rev.setdefault(v, []).append(k)
    for meshname in sys.argv[1:]:
        m, vd = load(meshname, rev)
        if not vd:
            print(meshname, 'no data'); continue
        vc = m['vcount']
        best = []
        for base in range(0, 17, 2):
            for stride in (28, 32, 36, 40, 44, 48):
                for off in range(0, 20, 2):
                    f, n = unit_frac(vd, vc, base, stride, off)
                    if f > 0.9:
                        best.append((round(f, 3), base, stride, off))
        best.sort(reverse=True)
        print(f'{meshname} vc={vc} len={len(vd)}: ' +
              (', '.join(f'{f}@h{b}/s{s}/{o}' for f, b, s, o in best[:4]) or 'NONE'))


if __name__ == '__main__':
    main()
