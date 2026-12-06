"""Export the VFX meshes that ParticleSystemRenderers point at.

The particle renderers keep their mesh and material in *external* bundles
(`assets/artres/vfx/fx_models/ms_ring010.fbx.ab` and friends), so the scene builder
cannot see them.  This script resolves those references from `tmp/ps_refs.json`,
pulls each mesh out of its bundle with the same decoder the map meshes use
(`mesh_export4.parse_mesh` + `mesh_bin.build`), and writes one `EXMS` file per mesh.

    python work/ps_mesh_export.py --refs tmp/ps_refs.json --out D:\tools\test\ps_meshes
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
import mesh_export4 as E  # noqa: E402
import mesh_bin as B  # noqa: E402


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--refs', default=os.path.join(ROOT, 'tmp', 'ps_refs.json'))
    ap.add_argument('--out', default=r'D:\tools\test\ps_meshes')
    a = ap.parse_args()

    rows = (json.load(open(a.refs, encoding='utf-8')).get('particle_renderers') or [])
    wanted = {}
    for r in rows:
        mesh = r.get('mesh') or {}
        if mesh.get('bundle') and mesh.get('name'):
            wanted[(mesh['bundle'], mesh['path_id'])] = mesh['name']
    print(f'unique particle meshes={len(wanted)}')

    os.makedirs(a.out, exist_ok=True)
    by_bundle = {}
    for (bundle, pid), name in wanted.items():
        by_bundle.setdefault(bundle, []).append((pid, name))

    ok = fail = 0
    for bundle, items in by_bundle.items():
        path = M.bundle_path(bundle)
        if not path:
            print(f'  ! missing bundle {bundle}')
            fail += len(items)
            continue
        env = UnityPy.load(path)
        objs = {o.path_id: o for o in env.objects if o.class_id == 43}
        for pid, name in items:
            o = objs.get(pid)
            if o is None:
                print(f'  ! {name}: mesh {pid} not in bundle')
                fail += 1
                continue
            try:
                m = E.parse_mesh(o.get_raw_data())
                vd = E.vertex_bytes(m, None)
                got = B.build(vd, m['chans'], m['vcount']) if vd else None
            except Exception as e:                      # noqa: BLE001 - report and continue
                print(f'  ! {name}: {type(e).__name__} {e}')
                fail += 1
                continue
            if not got:
                print(f'  ! {name}: vertex streams did not decode')
                fail += 1
                continue
            P, N, T, T1 = got
            idx = bytes(m.get('m_IndexBuffer') or b'')
            wide = (m.get('m_IndexFormat') or 0) != 0
            icount = len(idx) // (4 if wide else 2)
            indices = (struct.unpack_from(f'<{icount}I', idx, 0) if wide
                       else struct.unpack_from(f'<{icount}H', idx, 0))
            safe = ''.join(c if c.isalnum() or c in '-_.' else '_' for c in name)
            B.write(os.path.join(a.out, safe + '.bin'), name, P, N, T, indices, T1)
            ok += 1
    print(f'exported={ok} failed={fail}')


if __name__ == '__main__':
    main()
