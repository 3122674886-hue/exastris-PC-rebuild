"""Dump every Light in a chunk prefab with its world transform.

The chunk carries 132 light components; the scene rebuild only ever created meshes, so the
station has had no lamps at all.  This walks the Transform hierarchy (the same one
`scene_dump2.py` uses) and resolves each light's world position/rotation.

    python work/lights_dump.py --bundle assets/res/maps/c01/chunks/c01_railwaystation.prefab.ab \
                               --out tmp/lights_rail.json
"""
import argparse
import json
import os
import sys

ROOT = r'D:\Desktop\ExAstris'
for p in (os.path.join(ROOT, 'pylibs'), os.path.join(ROOT, 'work')):
    if p not in sys.path:
        sys.path.insert(0, p)

import exa_ab
exa_ab.install()
import UnityPy
import mesh_probe as M


def quat_to_matrix(q):
    x, y, z, w = q
    return [
        [1 - 2 * (y * y + z * z), 2 * (x * y - z * w), 2 * (x * z + y * w)],
        [2 * (x * y + z * w), 1 - 2 * (x * x + z * z), 2 * (y * z - x * w)],
        [2 * (x * z - y * w), 2 * (y * z + x * w), 1 - 2 * (x * x + y * y)],
    ]


def compose(t):
    """Transform dict -> (pos, quat, scale)."""
    p = t.get('m_LocalPosition') or {}
    r = t.get('m_LocalRotation') or {}
    s = t.get('m_LocalScale') or {}
    return ([p.get('x', 0.0), p.get('y', 0.0), p.get('z', 0.0)],
            [r.get('x', 0.0), r.get('y', 0.0), r.get('z', 0.0), r.get('w', 1.0)],
            [s.get('x', 1.0), s.get('y', 1.0), s.get('z', 1.0)])


def world_of(t, transforms, depth=0):
    """Accumulate the parent chain into a world (pos, quat, scale)."""
    pos, quat, scale = compose(t)
    if depth > 64:
        return pos, quat, scale
    father = t.get('m_Father') or {}
    pid = father.get('m_PathID')
    if not pid or pid not in transforms:
        return pos, quat, scale
    fp, fq, fs = world_of(transforms[pid], transforms, depth + 1)
    # parent * local
    import math
    fx, fy, fz, fw = fq
    lx, ly, lz, lw = quat
    w = fw * lw - fx * lx - fy * ly - fz * lz
    x = fw * lx + fx * lw + fy * lz - fz * ly
    y = fw * ly - fx * lz + fy * lw + fz * lx
    z = fw * lz + fx * ly - fy * lx + fz * lw
    m = quat_to_matrix(fq)
    sx, sy, sz = scale
    wp = [
        fp[0] + m[0][0] * pos[0] * fs[0] + m[0][1] * pos[1] * fs[1] + m[0][2] * pos[2] * fs[2],
        fp[1] + m[1][0] * pos[0] * fs[0] + m[1][1] * pos[1] * fs[1] + m[1][2] * pos[2] * fs[2],
        fp[2] + m[2][0] * pos[0] * fs[0] + m[2][1] * pos[1] * fs[1] + m[2][2] * pos[2] * fs[2],
    ]
    ws = [fs[0] * sx, fs[1] * sy, fs[2] * sz]
    return wp, [x, y, z, w], ws


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--bundle', required=True)
    ap.add_argument('--out', required=True)
    ap.add_argument('--root', default='', help='name of the chunk root object to use as the world offset')
    a = ap.parse_args()

    env = UnityPy.load(M.bundle_path(a.bundle))
    transforms, gos = {}, {}
    lights = []
    for o in env.objects:
        if o.class_id == 4:          # Transform
            try:
                transforms[o.path_id] = o.read_typetree()
            except Exception:
                pass
        elif o.class_id == 1:        # GameObject
            try:
                gos[o.path_id] = o.read_typetree().get('m_Name', '')
            except Exception:
                pass
        elif o.class_id == 108:      # Light
            try:
                lights.append((o.path_id, o.read_typetree()))
            except Exception:
                pass

    # The prop subtrees hang off parents that live in another file, so their chain ends at a
    # local root near the origin.  Everything is authored relative to the chunk root, so add
    # that root's world position to every light.
    root_offset = [0.0, 0.0, 0.0]
    if a.root:
        for pid, t in transforms.items():
            n = gos.get((t.get('m_GameObject') or {}).get('m_PathID'), '')
            if n == a.root:
                root_offset, _, _ = world_of(t, transforms)
                print('chunk root %s at %s' % (n, [round(v, 1) for v in root_offset]))
                break

    # GameObject -> its Transform (first Transform whose m_GameObject matches)
    go_to_tr = {}
    for pid, t in transforms.items():
        g = (t.get('m_GameObject') or {}).get('m_PathID')
        if g and g not in go_to_tr:
            go_to_tr[g] = pid

    out = []
    for pid, d in lights:
        g = (d.get('m_GameObject') or {}).get('m_PathID')
        tr = go_to_tr.get(g)
        if not tr or tr not in transforms:
            continue
        pos, quat, scale = world_of(transforms[tr], transforms)
        pos = [pos[i] + root_offset[i] for i in range(3)]
        col = d.get('m_Color') or {}
        out.append({
            'name': gos.get(g, ''),
            'type': int(d.get('m_Type', 2)),
            'color': [round(col.get('r', 1.0), 4), round(col.get('g', 1.0), 4), round(col.get('b', 1.0), 4)],
            'intensity': round(float(d.get('m_Intensity', 1.0)), 4),
            'range': round(float(d.get('m_Range', 10.0)), 4),
            'spot': round(float(d.get('m_SpotAngle', 30.0)), 4),
            'shadows': int((d.get('m_Shadows') or {}).get('m_Type', 0)),
            'pos': [round(v, 3) for v in pos],
            'rot': [round(v, 5) for v in quat],
            'scale': [round(v, 3) for v in scale],
        })

    json.dump({'bundle': a.bundle, 'lights': out}, open(a.out, 'w', encoding='utf-8'), indent=1)
    kinds = {}
    for r in out:
        kinds[r['type']] = kinds.get(r['type'], 0) + 1
    print('lights=%d byType=%s -> %s' % (len(out), kinds, a.out))


if __name__ == '__main__':
    main()
