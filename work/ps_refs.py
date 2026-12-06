"""Resolve the external references of ParticleSystemRenderer (class 199).

Each 272-byte renderer carries PPtrs whose fileID indexes the CAB's 215-entry externals
table.  This script walks them, maps CAB -> bundle, and reports which object each one
points at, so we can tell whether the particle meshes/materials are reachable.

    python work/ps_refs.py --limit 4
"""
import argparse
import json
import os
import sqlite3
import struct
import sys

ROOT = r'D:\Desktop\ExAstris'
sys.path[:0] = [os.path.join(ROOT, 'work'), os.path.join(ROOT, 'pylibs')]

import exa_ab  # noqa: E402
exa_ab.install()
import UnityPy  # noqa: E402
import mesh_probe as M  # noqa: E402

BUNDLE = 'assets/res/maps/c01/chunks/c01_railwaystation.prefab.ab'
DB = os.path.join(ROOT, 'out', 'p2', 'exastris.sqlite')
NAMES = os.path.join(ROOT, 'out', 'p2', 'pidname.json')


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--bundle', default=BUNDLE)
    ap.add_argument('--limit', type=int, default=4)
    a = ap.parse_args()

    names = json.load(open(NAMES, encoding='utf-8'))
    con = sqlite3.connect(f'file:{DB}?mode=ro', uri=True)
    cab_bundle = {c.lower(): b for c, b in con.execute('select cab, bundle from cab')}

    env = UnityPy.load(M.bundle_path(a.bundle))
    externals = None
    for f in env.files.values():
        for cab, sf in getattr(f, 'files', {}).items():
            externals = [(i.path or '').split('/')[-2] for i in getattr(sf, 'externals', [])]
            break
        break
    print(f'externals={len(externals or [])}')

    done = 0
    for o in env.objects:
        if o.class_id != 199:
            continue
        raw = o.get_raw_data()
        print(f'\n--- 199 path_id={o.path_id} bytes={len(raw)}')
        seen = set()
        for off in range(0, len(raw) - 12, 4):
            fid = struct.unpack_from('<i', raw, off)[0]
            pid = struct.unpack_from('<q', raw, off + 4)[0]
            if not (1 <= fid <= len(externals or [])) or abs(pid) < 1000:
                continue
            cab = externals[fid - 1]
            bundle = cab_bundle.get(cab.lower(), '')
            key = f'{bundle[:-3]}|{pid}' if bundle.endswith('.ab') else f'{bundle}|{pid}'
            name = names.get(key, '')
            tag = (fid, pid, name)
            if tag in seen:
                continue
            seen.add(tag)
            print(f'  @{off:3d} fid={fid:3d} pid={pid:>22} {bundle[:60]} -> {name or "(unnamed/miss)"}')
        done += 1
        if done >= a.limit:
            break


if __name__ == '__main__':
    main()
