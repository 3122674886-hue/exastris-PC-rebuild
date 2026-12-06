r"""Emit the world-position -> mesh table that binds our meshes onto the native prefab.

The AssetRipper export keeps the real GameObject hierarchy and component transforms but
replaces every Mesh reference with one placeholder guid, so `MeshFilter.m_Mesh` cannot be
used to decide which mesh belongs to which object.  Transforms, however, survive, and our
own chunk dump knows every node's world position - so position is the join key.

    python work/native_posmap.py --nodes D:/tools/test/rail_nodes2.json \
        --out D:/tools/test/native_posmap.txt
"""
import argparse
import json


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--nodes', default=r'D:/tools/test/rail_nodes2.json')
    ap.add_argument('--out', default=r'D:/tools/test/native_posmap.txt')
    ap.add_argument('--digits', type=int, default=2)
    a = ap.parse_args()
    nodes = json.load(open(a.nodes, encoding='utf-8'))['nodes']
    lines = []
    for n in nodes:
        m = n.get('mesh')
        if not m:
            continue
        w = n['w']
        key = ','.join('%.*f' % (a.digits, v) for v in w)
        lines.append('%s|%s' % (key, m))
    open(a.out, 'w', encoding='utf-8').write('\n'.join(lines))
    print('wrote %s: %d rows, %d distinct positions'
          % (a.out, len(lines), len({l.split('|')[0] for l in lines})))


if __name__ == '__main__':
    main()
