"""Decode MonoBehaviour payloads with the fitted TypeTree description.

    python work/tt_decode.py <bundle-relative-path> [--out file.json] [--class Name]

Reads out/p2/tt/typetree.json (see work/tt_export.py) and walks the raw bytes of
every MonoBehaviour whose script class is fitted, producing JSON values:

    PPtr      -> {"file": n, "path": id}
    string    -> str
    array     -> list
    struct    -> object
    prim      -> int / float / bool
"""
import json, os, struct, sys
ROOT = r'D:\Desktop\ExAstris'
for p in (os.path.join(ROOT, 'pylibs'), os.path.join(ROOT, 'work')):
    if p not in sys.path:
        sys.path.insert(0, p)
import exa_ab; exa_ab.install()
import UnityPy

TT = json.load(open(os.path.join(ROOT, 'out', 'p2', 'tt', 'typetree.json'), encoding='utf-8'))
HOT = os.path.join(ROOT, 'raw', 'files', 'Download', 'ab')
APK = os.path.join(ROOT, 'raw', 'apk_ab')


def align_up(v, a):
    return (v + a - 1) & ~(a - 1)


def read_string(b, p):
    n, = struct.unpack_from('<I', b, p)
    if n > 4096:
        raise ValueError(f'string length {n} at {p}')
    return b[p + 4:p + 4 + n].decode('utf-8', 'replace'), align_up(p + 4 + n, 4)


def read_field(node, b, p):
    kind = node['kind']
    if kind == 'prim':
        t = node.get('type', 'int')
        if t == 'bool':
            return bool(b[p]), p + 1
        if t in ('float',):
            return struct.unpack_from('<f', b, p)[0], p + 4
        if t in ('int',):
            return struct.unpack_from('<i', b, p)[0], p + 4
        if t in ('uint',):
            return struct.unpack_from('<I', b, p)[0], p + 4
        if t in ('long',):
            return struct.unpack_from('<q', b, p)[0], p + 8
        if t in ('ulong',):
            return struct.unpack_from('<Q', b, p)[0], p + 8
        if t in ('short',):
            return struct.unpack_from('<h', b, p)[0], p + 2
        if t in ('ushort',):
            return struct.unpack_from('<H', b, p)[0], p + 2
        if t in ('byte', 'sbyte', 'char'):
            return b[p], p + 1
        if t == 'double':
            return struct.unpack_from('<d', b, p)[0], p + 8
        return b[p:p + node['size']].hex(), p + node['size']
    if kind == 'string':
        return read_string(b, p)
    if kind == 'raw':
        # Unfitted tail: the fitter verified every field before it, but the last
        # `size` bytes have no layout yet (see tt_fit6 gap mode).  Skip them so the
        # known fields stay decodable instead of dropping the whole class.
        return b[p:p + node['size']].hex(), p + node['size']
    if kind == 'raw_rest':
        # Same, but the class has several size variants, so the tail runs to the end.
        return b[p:].hex(), len(b)
    if kind == 'typeref':
        # Managed-reference table (same layout as work/tt_stream.consume): int32 count
        # followed by `count` x (class, namespace, assembly) length-prefixed, 4-aligned
        # strings.  Before this existed the whole class failed to decode, and
        # tt_field_audit silently skipped every sample that hit the marker.
        n, = struct.unpack_from('<i', b, p)
        p += 4
        if n < 0 or n > 256:
            raise ValueError(f'typeref count {n} at {p-4}')
        out = []
        for _ in range(n):
            trip = []
            for _ in range(3):
                s, p = read_string(b, p)
                trip.append(s)
            out.append(trip)
        return out, p
    if kind == 'opaque':
        # unresolved marker: carries no bytes (see tt_stream.consume)
        return None, p
    if kind == 'pptr':
        fid, = struct.unpack_from('<i', b, p)
        pid, = struct.unpack_from('<q', b, p + 4)
        return {'file': fid, 'path': pid}, p + 12
    if kind == 'array':
        n, = struct.unpack_from('<i', b, p)
        p += 4
        if n < 0 or n > 100000:
            raise ValueError(f'array length {n} at {p-4}')
        el = node['elem']
        out = []
        for _ in range(n):
            p = align_up(p, max(1, el.get('align', 4)))
            v, p = read_field(el, b, p)
            out.append(v)
        return out, p
    if kind == 'struct':
        obj = {}
        for f in node['fields']:
            p = align_up(p, max(1, f.get('align', 1)))
            v, p = read_field(f, b, p)
            obj[f['name']] = v
        return obj, p
    raise ValueError(f'unknown kind {kind}')


def decode_object(blob, fields):
    """MonoBehaviour header (m_GameObject, m_Enabled, m_Script, m_Name) + fields."""
    p = 0
    go, p = read_field({'kind': 'pptr', 'size': 12, 'align': 4}, blob, p)
    enabled = blob[p]
    p = align_up(p + 1, 4)                      # m_Enabled
    sc, p = read_field({'kind': 'pptr', 'size': 12, 'align': 4}, blob, p)
    name, p = read_string(blob, p)
    out = {'_gameObject': go, '_enabled': bool(enabled), '_script': sc, '_name': name}
    for f in fields:
        p = align_up(p, max(1, f.get('align', 1)))
        v, p = read_field(f, blob, p)
        out[f['name']] = v
    if align_up(p, 4) != len(blob):
        out['_trailing'] = len(blob) - p
    return out


def main():
    rel = sys.argv[1]
    out_path = None
    only = None
    for i, a in enumerate(sys.argv):
        if a == '--out':
            out_path = sys.argv[i + 1]
        elif a == '--class':
            only = sys.argv[i + 1]
    path = None
    for base in (HOT, APK):
        p = os.path.join(base, rel)
        if os.path.exists(p):
            path = p
            break
    if path is None:
        raise SystemExit(f'bundle not found: {rel}')
    import sqlite3
    con = sqlite3.connect(f'file:{os.path.join(ROOT, "out", "p2", "exastris.sqlite")}?mode=ro', uri=True)
    cls_of = {(b, pid): ((ns + '.' + cls).lstrip('.') if ns else cls)
              for b, pid, cls, ns in con.execute(
                  'select bundle, path_id, cls, ns from mb where bundle=? and cls is not null', (rel,))}
    env = UnityPy.load(path)
    res, ok, fail = [], 0, 0
    for o in env.objects:
        if o.class_id != 114:
            continue
        key = cls_of.get((rel, o.path_id))
        if not key or key not in TT:
            continue
        if only and only not in key:
            continue
        try:
            blob = o.get_raw_data()
            res.append({'path_id': o.path_id, 'class': key,
                        'data': decode_object(blob, TT[key]['fields'])})
            ok += 1
        except Exception as e:
            fail += 1
            if fail <= 3:
                print(f'  decode fail pid={o.path_id} {key}: {e}')
    print(f'decoded {ok} objects, {fail} failed')
    if out_path:
        json.dump(res, open(out_path, 'w', encoding='utf-8'), ensure_ascii=False, indent=1)
        print('wrote', out_path)
    for r in res[:2]:
        print(json.dumps(r, ensure_ascii=False, indent=1)[:1200])


if __name__ == '__main__':
    main()
