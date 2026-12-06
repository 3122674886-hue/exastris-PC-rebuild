r"""Reverse-lookup the bundles that own meshes a scene chunk refers to.

Selecting bundles by `cabs like '%resS%'` misses some, so instead we go from the mesh
name back through the pathID index (bundle|pathID -> asset name) to the owning bundle.

    python work/find_mesh_bundles.py <nodes.json> --out missing_bundles.txt
"""
import argparse, json, os, sys

ROOT = r'D:\Desktop\ExAstris'
NAMES = os.path.join(ROOT, 'out', 'p2', 'pidname.json')
OBJS = r'D:\tools\test\objs'


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('nodes')
    ap.add_argument('--out', required=True)
    ap.add_argument('--names', default=NAMES)
    ap.add_argument('--objs', default=OBJS)
    a = ap.parse_args()

    doc = json.load(open(a.nodes, encoding='utf-8'))
    needed = {n['mesh'] for n in doc['nodes'] if n.get('mesh')}
    have = {f[:-4] for f in os.listdir(a.objs) if f.endswith('.obj')}
    missing = {m for m in needed if m not in have}
    print(f'needed={len(needed)} have={len(needed & have)} missing={len(missing)}')

    names = json.load(open(a.names, encoding='utf-8'))
    want = {m.lower(): m for m in missing}
    bundles = {}
    for key, name in names.items():
        low = (name or '').lower()
        if low in want:
            bundle, pid = key.rsplit('|', 1)
            bundles.setdefault(bundle, set()).add(low)
    print(f'missing meshes found in index: {len({m for v in bundles.values() for m in v})}')

    out = sorted(bundles)
    with open(a.out, 'w', encoding='utf-8', newline='\n') as f:
        for b in out:
            f.write(b + '.ab\n')
    print(f'bundles={len(out)} -> {a.out}')
    covered = {m for v in bundles.values() for m in v}
    still = missing - {want[m] for m in covered}
    print(f'still unknown after lookup: {len(still)}')
    for m in sorted(still)[:8]:
        print('  ?', m)


if __name__ == '__main__':
    main()
