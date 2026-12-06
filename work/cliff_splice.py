r"""Splice the cliff rocks into the railway-station scene build.

The station chunk carries no rock geometry at all (see HANDOVER 6-2), so the wall
behind it has to be assembled from the map's own rock meshes.  This script does the
four edits the Unity builder needs and nothing else:

    D:\tools\test\meshes\MS_C01_Rock_003_01_LOD1.bin     mesh (EXMS dump)
    D:\tools\test\tex\T_C01_Rock_003_01_DO.png           albedo
    D:\tools\test\materials_array.json                   + M_C01_Rock_003_01
    D:\tools\test\rail_nodes2.json                       + the cliff instances

`rail_nodes2.base.json` keeps the pre-cliff node list so the scene can be rebuilt
without the rocks again:

    python work/cliff_splice.py --apply
    python work/cliff_splice.py --revert
"""
import argparse
import json
import os
import shutil

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
T = r'D:\tools\test'
MESH = 'MS_C01_Rock_003_01_LOD1'
MAT = 'M_C01_Rock_003_01'
TEX = 'T_C01_Rock_003_01_DO.png'


def load(p):
    with open(p, encoding='utf-8') as f:
        return json.load(f)


def save(p, d):
    with open(p, 'w', encoding='utf-8') as f:
        json.dump(d, f, ensure_ascii=False, indent=1)


def apply():
    os.makedirs(os.path.join(T, 'meshes'), exist_ok=True)
    os.makedirs(os.path.join(T, 'tex'), exist_ok=True)
    shutil.copy2(os.path.join('tmp', 'meshes_rock', MESH + '.bin'), os.path.join(T, 'meshes', MESH + '.bin'))
    shutil.copy2(os.path.join('tmp', 'tex_cliff', TEX), os.path.join(T, 'tex', TEX))

    arr_p = os.path.join(T, 'materials_array.json')
    arr = load(arr_p)
    if not any(it['name'] == MAT for it in arr['items']):
        arr['items'].extend(load('tmp/cliff_array.json')['items'])
        save(arr_p, arr)

    nodes_p = os.path.join(T, 'rail_nodes2.json')
    base_p = os.path.join(T, 'rail_nodes2.base.json')
    if not os.path.exists(base_p):
        shutil.copy2(nodes_p, base_p)
    doc = load(base_p)
    cliff = load(os.path.join(ROOT, 'work', 'cliff_layout.json'))['nodes']
    doc['nodes'] = [n for n in doc['nodes'] if not n.get('name', '').startswith('P_C01_Cliff_')] + cliff
    doc['total'] = len(doc['nodes'])
    save(nodes_p, doc)
    print(f'applied: {len(cliff)} cliff nodes, total {doc["total"]}')


def revert():
    nodes_p = os.path.join(T, 'rail_nodes2.json')
    base_p = os.path.join(T, 'rail_nodes2.base.json')
    shutil.copy2(base_p, nodes_p)
    print('reverted to', base_p)


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--apply', action='store_true')
    ap.add_argument('--revert', action='store_true')
    a = ap.parse_args()
    if a.apply:
        apply()
    elif a.revert:
        revert()
    else:
        print(__doc__)


if __name__ == '__main__':
    main()
