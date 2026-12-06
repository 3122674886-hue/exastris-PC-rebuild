"""Print per-field offsets for both readers on one object.

    python work/tt_dbg_fields.py <bundle> <full.class.Name> [path_id]
"""
import json, os, sys
ROOT = r'D:\Desktop\ExAstris'
for p in (os.path.join(ROOT, 'pylibs'), os.path.join(ROOT, 'work')):
    if p not in sys.path:
        sys.path.insert(0, p)
import exa_ab; exa_ab.install()
import UnityPy
import tt_verify_unity as V
from tt_decode import TT, read_field, align_up, decode_object

NODES = V.NODES


def main():
    bundle, cls = sys.argv[1], sys.argv[2]
    want = int(sys.argv[3]) if len(sys.argv) > 3 else None
    path = next(os.path.join(b, bundle) for b in (V.HOT, V.APK)
                if os.path.exists(os.path.join(b, bundle)))
    env = UnityPy.load(path)
    for o in env.objects:
        if o.class_id != 114:
            continue
        if want is not None and o.path_id != want:
            continue
        blob = o.get_raw_data()
        try:
            probe = decode_object(blob, TT[cls]['fields'])
        except Exception:
            continue
        if '_trailing' in probe:
            continue
        print('object', o.path_id, 'len', len(blob))
        print('--- tree reader ---')
        p = 32
        for f in TT[cls]['fields']:
            q = align_up(p, max(1, f.get('align', 1)))
            print(f'  {f["name"]:26s} {f["kind"]:6s} start {q:5d}', end='')
            v, p = read_field(f, blob, p)
            print(f' end {p:5d}  {str(v)[:60]}')
        print('--- node reader ---')
        nodes = NODES[cls]
        top, _ = V.children(nodes, 0, 0)
        p = 0
        for i in top:
            n = nodes[i]
            start = p
            v, p = V.read(nodes, i, blob, p)
            print(f'  {n["m_Name"]:26s} {n["m_Type"]:12s} {start:5d}..{p:5d} {str(v)[:60]}')
        return


if __name__ == '__main__':
    main()
