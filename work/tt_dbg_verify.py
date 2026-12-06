"""Find the first offset where the node list and the layout tree disagree.

    python work/tt_dbg_verify.py <bundle> <Class> [objectIndex]

Both decoders walk the same bytes; the tree decoder is the one that was fitted
against real payloads, so the node walk is wrong exactly where they diverge.
"""
import json, os, struct, sys
ROOT = r'D:\Desktop\ExAstris'
for p in (os.path.join(ROOT, 'pylibs'), os.path.join(ROOT, 'work')):
    if p not in sys.path:
        sys.path.insert(0, p)
import exa_ab; exa_ab.install()
import UnityPy
import tt_verify_unity as V
from tt_decode import TT, align_up

NODES = V.NODES


def tree_walk(fields, blob, p, out, path=''):
    """Same order of operations as tt_decode.read_field, but recorded."""
    for f in fields:
        a = max(1, f.get('align', 1))
        start = p
        p = align_up(p, a)
        kind = f['kind']
        if kind == 'string':
            n, = struct.unpack_from('<I', blob, p)
            p = align_up(p + 4 + n, 4)
        elif kind == 'array':
            n, = struct.unpack_from('<i', blob, p)
            p += 4
            for _ in range(n):
                p = tree_walk([f['elem']], blob, p, out, f'{path}.{f["name"]}[]')
        elif kind == 'pptr':
            p += 12
        elif kind == 'prim':
            p += f['size']
        else:
            p = tree_walk(f['fields'], blob, p, out, f'{path}.{f["name"]}')
        out.append((f'{path}.{f["name"]}', start, p))
    return p


def node_walk(nodes, i, blob, p, out, path=''):
    node = nodes[i]
    name, t = node['m_Name'], node['m_Type']
    start = p
    kids, _ = V.children(nodes, i, node['m_Level'])
    if t == 'string':
        n, = struct.unpack_from('<I', blob, p)
        p += 4 + n
    elif t == 'vector':
        arr = kids[0]
        akids, _ = V.children(nodes, arr, nodes[arr]['m_Level'])
        n, = struct.unpack_from('<i', blob, p)
        p += 4
        for _ in range(n):
            p = (p + 3) & ~3
            p = node_walk(nodes, akids[1], blob, p, out, f'{path}.{name}[]')
    elif t.startswith('PPtr<'):
        p += 12
    elif t in V.PRIM_SIZE:
        p += V.PRIM_SIZE[t]
    else:
        for k in kids:
            p = node_walk(nodes, k, blob, p, out, f'{path}.{name}')
    if node['m_MetaFlag'] & 0x4000:
        p = align_up(p, 4)
    out.append((f'{path}.{name}', start, p))
    return p


def main():
    bundle, cls = sys.argv[1], sys.argv[2]
    idx = int(sys.argv[3]) if len(sys.argv) > 3 else 0
    path = next(os.path.join(base, bundle) for base in (V.HOT, V.APK)
                if os.path.exists(os.path.join(base, bundle)))
    env = UnityPy.load(path)
    hit = 0
    for o in env.objects:
        if o.class_id != 114:
            continue
        blob = o.get_raw_data()
        if len(blob) < 40:
            continue
        hit += 1
        if hit <= idx:
            continue
        print('object', o.path_id, 'len', len(blob))
        nodes = NODES[cls]
        top, _ = V.children(nodes, 0, 0)
        nout, pn = [], 0
        err = None
        try:
            for i in top:
                pn = node_walk(nodes, i, blob, pn, nout)
        except Exception as e:
            err = e
        tout = []
        pt = tree_walk(TT[cls]['fields'], blob, 32, tout)
        if err:
            print('node walk failed:', type(err).__name__, err)
            for row in nout[-6:]:
                print('  N', row)
            print('  --- tree around there ---')
            for row in tout[:12]:
                print('  T', row)
        print(f'node walk ended {pn} / tree walk ended {pt} / blob {len(blob)}')
        for (n1, s1, e1), (n2, s2, e2) in zip(nout, tout):
            if (s1, e1) != (s2, e2):
                print(f'first divergence: node {n1} {s1}..{e1}   tree {n2} {s2}..{e2}')
                break
        else:
            print('walks agree on every node')
        for row in nout[-8:]:
            print('  N', row)
        for row in tout[-8:]:
            print('  T', row)
        return


if __name__ == '__main__':
    main()
