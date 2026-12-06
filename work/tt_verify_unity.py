"""Verify the emitted Unity TypeTree nodes by decoding with them.

A node list is only worth handing to an importer if it decodes the same bytes
the same way our own layout tree does.  This script reads
out/p2/tt/typetree_unity.json, walks it exactly like a TypeTree reader would
(level indentation decides nesting), decodes a sample of real MonoBehaviour
payloads and diffs the result against work/tt_decode.py.

    python work/tt_verify_unity.py [bundles=12]
"""
import gc, json, os, sys
ROOT = r'D:\Desktop\ExAstris'
for p in (os.path.join(ROOT, 'pylibs'), os.path.join(ROOT, 'work')):
    if p not in sys.path:
        sys.path.insert(0, p)
import exa_ab; exa_ab.install()
import UnityPy
import sqlite3
from tt_decode import TT, decode_object

HOT = os.path.join(ROOT, 'raw', 'files', 'Download', 'ab')
APK = os.path.join(ROOT, 'raw', 'apk_ab')
DB = os.path.join(ROOT, 'out', 'p2', 'exastris.sqlite')
NODES = json.load(open(os.path.join(ROOT, 'out', 'p2', 'tt', 'typetree_unity.json'),
                       encoding='utf-8'))['Assembly-CSharp']

PRIM_SIZE = {'UInt8': 1, 'SInt8': 1, 'char': 1, 'SInt16': 2, 'UInt16': 2,
             'int': 4, 'unsigned int': 4, 'float': 4, 'SInt64': 8,
             'UInt64': 8, 'double': 8}
PRIM_FMT = {'UInt8': '<B', 'SInt8': '<b', 'char': '<B', 'SInt16': '<h',
            'UInt16': '<H', 'int': '<i', 'unsigned int': '<I', 'float': '<f',
            'SInt64': '<q', 'UInt64': '<Q', 'double': '<d'}


def children(nodes, i, level):
    """Direct children of nodes[i] (level+1), skipping their own subtrees."""
    out, j = [], i + 1
    while j < len(nodes) and nodes[j]['m_Level'] > level:
        if nodes[j]['m_Level'] == level + 1:
            out.append(j)
        j += 1
    return out, j



_ALIGN_CACHE = {}


def align_of(nodes, i):
    """Natural alignment of a node, derived the way Unity derives it."""
    if i in _ALIGN_CACHE:
        return _ALIGN_CACHE[i]
    node = nodes[i]
    t = node['m_Type']
    if t in PRIM_SIZE:
        a = PRIM_SIZE[t]
    elif t.startswith('PPtr<') or t in ('string', 'vector'):
        a = 4
    else:
        kids, _ = children(nodes, i, node['m_Level'])
        a = max([4] + [align_of(nodes, k) for k in kids])
    _ALIGN_CACHE[i] = a
    return a


def read(nodes, i, blob, p):
    v, p = _read(nodes, i, blob, p)
    # kAlignBytes: the *next* value starts on a 4-byte boundary
    if nodes[i]['m_MetaFlag'] & 0x4000:
        p = (p + 3) & ~3
    return v, p


def _read(nodes, i, blob, p):
    node = nodes[i]
    t = node['m_Type']
    kids, _ = children(nodes, i, node['m_Level'])
    if t == 'string':
        # string -> Array(Array) -> int size, char data
        arr = kids[0]
        akids, _ = children(nodes, arr, nodes[arr]['m_Level'])
        n = int.from_bytes(blob[p:p + 4], 'little', signed=True)
        p += 4
        s = blob[p:p + n].decode('utf-8', 'replace')
        p += n
        return s, p
    if t == 'vector':
        arr = kids[0]
        akids, _ = children(nodes, arr, nodes[arr]['m_Level'])
        n = int.from_bytes(blob[p:p + 4], 'little', signed=True)
        p += 4
        elem = akids[1]
        out = []
        ea = align_of(nodes, elem)
        for _ in range(n):
            if ea > 1:
                p = (p + ea - 1) & ~(ea - 1)   # elements start at their own alignment
            v, p = read(nodes, elem, blob, p)
            out.append(v)
        return out, p
    if t.startswith('PPtr<'):
        fid = int.from_bytes(blob[p:p + 4], 'little', signed=True)
        pid = int.from_bytes(blob[p + 4:p + 12], 'little', signed=True)
        return {'file': fid, 'path': pid}, p + 12
    if t in PRIM_FMT:
        import struct
        v, = struct.unpack_from(PRIM_FMT[t], blob, p)
        return v, p + PRIM_SIZE[t]
    # struct: read the children in order
    obj = {}
    for k in kids:
        obj[nodes[k]['m_Name']], p = read(nodes, k, blob, p)
    return obj, p


def decode_with_nodes(cls, blob):
    nodes = NODES[cls]
    # header: root MonoBehaviour at level 0, fields at level 1
    top, _ = children(nodes, 0, 0)
    p, out = 0, {}
    for i in top:
        out[nodes[i]['m_Name']], p = read(nodes, i, blob, p)
    p = (p + 3) & ~3          # the root MonoBehaviour node is 0x4000-aligned
    if p != len(blob):
        out['_trailing'] = len(blob) - p
    return out





def eq(a, b):
    """Unity bools are one byte; the tree reader shows bool, the node reader the byte."""
    if isinstance(a, bool) or isinstance(b, bool):
        return bool(a) == bool(b)
    if isinstance(a, dict) and isinstance(b, dict):
        return a.keys() == b.keys() and all(eq(a[k], b[k]) for k in a)
    if isinstance(a, list) and isinstance(b, list):
        return len(a) == len(b) and all(eq(x, y) for x, y in zip(a, b))
    return a == b


def norm(v):
    """bool is 1 byte in Unity; compare it as an integer."""
    if isinstance(v, bool):
        return int(v)
    if isinstance(v, dict):
        return {k: norm(x) for k, x in v.items()}
    if isinstance(v, list):
        return [norm(x) for x in v]
    return v


def first_diff(a, b, path=''):
    if type(a) is not type(b) and not (isinstance(a, (int, float)) and isinstance(b, (int, float))):
        return f'{path}: type {type(a).__name__} vs {type(b).__name__}'
    if isinstance(a, dict):
        for k in a:
            if k not in b:
                return f'{path}.{k}: only in nodes ({a[k]!r})'
            d = first_diff(a[k], b[k], f'{path}.{k}')
            if d:
                return d
        for k in b:
            if k not in a:
                return f'{path}.{k}: only in tree ({b[k]!r})'
        return None
    if isinstance(a, list):
        if len(a) != len(b):
            return f'{path}: len {len(a)} vs {len(b)}'
        for i, (x, y) in enumerate(zip(a, b)):
            d = first_diff(x, y, f'{path}[{i}]')
            if d:
                return d
        return None
    if isinstance(b, bool) and isinstance(a, int):
        return None if bool(a) == b else f'{path}: {a!r} vs {b!r}'
    if a != b:
        return f'{path}: {a!r} vs {b!r}'
    return None


def main():
    want = int(sys.argv[1]) if len(sys.argv) > 1 else 12
    con = sqlite3.connect(f'file:{DB}?mode=ro', uri=True)
    bundles = [b for (b,) in con.execute('select distinct bundle from mb where cls is not null')]
    picked = bundles[::max(1, len(bundles) // want)][:want]
    stat = {'objects': 0, 'same': 0, 'diff': 0, 'fail': 0}
    for b in picked:
        path = next((os.path.join(base, b) for base in (HOT, APK)
                     if os.path.exists(os.path.join(base, b))), None)
        if path is None:
            continue
        cls_of = {(bb, pid): ((ns + '.' + cls).lstrip('.') if ns else cls)
                  for bb, pid, cls, ns in con.execute(
                      'select bundle, path_id, cls, ns from mb where bundle=? and cls is not null', (b,))}
        env = UnityPy.load(path)
        for o in env.objects:
            if o.class_id != 114:
                continue
            cls = cls_of.get((b, o.path_id))
            if not cls or cls not in NODES:
                continue
            stat['objects'] += 1
            try:
                blob = o.get_raw_data()
            except Exception:
                stat['fail'] += 1
                continue
            try:
                via_tree = decode_object(blob, TT[cls]['fields'])
                if '_trailing' not in via_tree:
                    stat['tree_exact'] = stat.get('tree_exact', 0) + 1
            except Exception:
                stat['tree_fail'] = stat.get('tree_fail', 0) + 1
                continue
            try:
                via_nodes = decode_with_nodes(cls, blob)
            except Exception as e:
                stat['fail'] += 1
                if stat['fail'] <= 3:
                    print('fail', b, cls, type(e).__name__, e)
                continue
            a = {k: v for k, v in via_nodes.items() if k not in ('_trailing', 'm_Enabled')}
            rename = {'_gameObject': 'm_GameObject', '_script': 'm_Script', '_name': 'm_Name'}
            bb = {rename.get(k, k): v for k, v in via_tree.items()
                  if k not in ('_trailing', '_enabled')}
            if eq(a, bb) and via_nodes.get('_trailing', 0) == via_tree.get('_trailing', 0):
                stat['same'] += 1
            else:
                stat['diff'] += 1
                if stat['diff'] <= 6:
                    d = first_diff(norm(a), norm(bb))
                    if d is None:
                        ja = json.dumps(a, sort_keys=True)
                        jb = json.dumps(bb, sort_keys=True)
                        n = next((i for i, (x, y) in enumerate(zip(ja, jb)) if x != y), 0)
                        d = f'json@{n}: {ja[max(0,n-60):n+60]!r} vs {jb[max(0,n-60):n+60]!r}'
                    print('diff', cls, o.path_id, '|', d)
                    print('  trail', via_nodes.get('_trailing'), via_tree.get('_trailing'))
        del env
        gc.collect()
    print(json.dumps(stat, indent=1))


if __name__ == '__main__':
    main()
