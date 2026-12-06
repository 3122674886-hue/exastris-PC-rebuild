"""Read one array's elements with the node reader, printing offsets.

    python work/tt_dbg_elem.py <bundle> <Class> <fieldName>
"""
import os, sys
ROOT = r'D:\Desktop\ExAstris'
for p in (os.path.join(ROOT, 'pylibs'), os.path.join(ROOT, 'work')):
    if p not in sys.path:
        sys.path.insert(0, p)
import exa_ab; exa_ab.install()
import UnityPy
import tt_verify_unity as V
from tt_decode import TT, decode_object, align_up

NODES = V.NODES


def main():
    bundle, cls, field = sys.argv[1], sys.argv[2], sys.argv[3]
    nodes = NODES[cls]
    # find the vector node for the field at level 1
    idx = next(i for i, n in enumerate(nodes)
               if n['m_Level'] == 1 and n['m_Name'] == field)
    kids, _ = V.children(nodes, idx, 1)
    arr = kids[0]
    akids, _ = V.children(nodes, arr, nodes[arr]['m_Level'])
    elem = akids[1]
    print('vector', idx, 'array', arr, 'size node', akids[0], 'elem', elem,
          'align_of(elem)', V.align_of(nodes, elem))
    path = next(os.path.join(b, bundle) for b in (V.HOT, V.APK)
                if os.path.exists(os.path.join(b, bundle)))
    env = UnityPy.load(path)
    for o in env.objects:
        if o.class_id != 114:
            continue
        blob = o.get_raw_data()
        try:
            probe = decode_object(blob, TT[cls]['fields'])
        except Exception:
            continue
        if '_trailing' in probe:
            continue
        print('object', o.path_id, 'len', len(blob))
        p = 0
        top, _ = V.children(nodes, 0, 0)
        for i in top:
            n = nodes[i]
            if n['m_Name'] == field:
                start = p
                count_at = p
                n_count = int.from_bytes(blob[p:p + 4], 'little', signed=True)
                print('  field starts', p, 'count', n_count)
                p += 4
                for k in range(n_count):
                    q = align_up(p, V.align_of(nodes, elem))
                    if q != p:
                        print('    pad', p, '->', q)
                    v, p = V.read(nodes, elem, blob, p)
                    print(f'    elem[{k}] {q}..{p} len {p-q}', str(v)[:70])
                print('  field ends', p)
                continue
            v, p = V.read(nodes, i, blob, p)
        return


if __name__ == '__main__':
    main()
