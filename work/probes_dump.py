"""Dump ReflectionProbes with their real box size, resolution and clip planes.

The UnityPy typetree for class 215 does not match this build (it wants 360 bytes but the
objects here are a different shape), so the fields are read at the offsets verified by
`tmp/probe_hex.py`:

    16 int   m_Type          20 int  m_Mode        32 int  m_Resolution
    36 int   flags (bit0 m_HDR, bit1 m_BoxProjection)
    40 float3 m_Size         52 float3 m_BoxOffset
    68 float m_NearClip      72 float m_FarClip    76 float m_ShadowDistance

and the owning GameObject comes from the PPtr at offset 4.

    python work/probes_dump.py --out tmp/probes_rail.json
"""
import argparse
import json
import os
import struct
import sys

ROOT = r'D:\Desktop\ExAstris'
sys.path[:0] = [os.path.join(ROOT, 'work'), os.path.join(ROOT, 'pylibs')]

import exa_ab  # noqa: E402
exa_ab.install()
import UnityPy  # noqa: E402
import mesh_probe as M  # noqa: E402
from lights_dump import world_of  # noqa: E402

BUNDLE = 'assets/res/maps/c01/chunks/c01_railwaystation.prefab.ab'
ROOT_GO = 'C01_RailwayStation'


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--bundle', default=BUNDLE)
    ap.add_argument('--out', default=os.path.join(ROOT, 'tmp', 'probes_rail.json'))
    a = ap.parse_args()

    env = UnityPy.load(M.bundle_path(a.bundle))
    tr, names = {}, {}
    for o in env.objects:
        if o.class_id == 4:
            try:
                tr[o.path_id] = o.read_typetree()
            except Exception:
                pass
        elif o.class_id == 1:
            try:
                names[o.path_id] = o.read_typetree().get('m_Name', '')
            except Exception:
                pass

    root_pid, root = None, (0.0, 0.0, 0.0)
    for pid, t in tr.items():
        if names.get((t.get('m_GameObject') or {}).get('m_PathID'), '') == ROOT_GO:
            root_pid = pid
            root, _, _ = world_of(t, tr)
            break

    def top_of(pid):
        t, depth = tr.get(pid), 0
        while t is not None and depth < 64:
            father = (t.get('m_Father') or {}).get('m_PathID')
            if not father or father not in tr:
                return pid
            pid, t, depth = father, tr[father], depth + 1
        return pid

    go2tr = {}
    for pid, t in tr.items():
        g = (t.get('m_GameObject') or {}).get('m_PathID')
        if g and g not in go2tr:
            go2tr[g] = pid

    probes = []
    for o in env.objects:
        if o.class_id != 215:
            continue
        raw = o.get_raw_data()
        if len(raw) < 80:
            continue
        g = struct.unpack_from('<q', raw, 4)[0]
        tp = go2tr.get(g)
        if tp is None:
            continue
        pos, _, _ = world_of(tr[tp], tr)
        if top_of(tp) != root_pid:
            pos = [pos[i] + root[i] for i in range(3)]
        ptype, mode = struct.unpack_from('<ii', raw, 16)
        res = struct.unpack_from('<i', raw, 32)[0]
        flags = struct.unpack_from('<i', raw, 36)[0]
        size = struct.unpack_from('<3f', raw, 40)
        off = struct.unpack_from('<3f', raw, 52)
        near, far = struct.unpack_from('<2f', raw, 68)
        probes.append({
            'name': names.get(g, ''),
            'pos': [round(v, 2) for v in pos],
            'size': [round(v, 2) for v in size],
            'offset': [round(v, 2) for v in off],
            'resolution': int(res),
            'type': int(ptype),
            'mode': int(mode),
            'hdr': bool(flags & 1),
            'boxProjection': bool(flags & 2),
            'near': round(near, 3),
            'far': round(far, 1),
        })

    json.dump({'probes': probes}, open(a.out, 'w', encoding='utf-8'), indent=1)
    print(f'probes={len(probes)} biggest='
          f'{max(probes, key=lambda p: p["size"][0] * p["size"][2])["size"] if probes else None}')


if __name__ == '__main__':
    main()
