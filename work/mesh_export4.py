r"""Export meshes with the official Unity 2020 TypeTree (no hand-walked offsets).

Why this exists: `mesh_export3.py` hard-codes the header between m_SubMeshes and
m_IndexBuffer (8 + 36 bytes), which only holds for meshes with no shapes/bones and
silently misreads the rest.  This version walks `out/p2/tt/mesh_tree_2020.json`
(the engine tree from TPK) up to m_VertexData, then takes the vertex bytes from
either the inline m_DataSize or the .resS stream named by m_StreamData.

    python work/mesh_export4.py <bundle|bundles.txt> --out D:/tools/test/objs [--limit N]
"""
import argparse, os, struct, sys
ROOT = r'D:\Desktop\ExAstris'
for p in (os.path.join(ROOT, 'pylibs'), os.path.join(ROOT, 'work')):
    if p not in sys.path:
        sys.path.insert(0, p)
import exa_ab; exa_ab.install()
import UnityPy
import mesh_probe as M
import sqlite3

FMT = {0: ('f', 4), 1: ('e', 2), 2: ('B', 1), 3: ('b', 1), 4: ('H', 2), 5: ('h', 2),
       6: ('B', 1), 7: ('b', 1), 8: ('H', 2), 9: ('h', 2), 10: ('I', 4), 11: ('i', 4)}

_CAB = None
_CACHE = {}


def cab_map():
    global _CAB
    if _CAB is None:
        con = sqlite3.connect('file:out/p2/exastris.sqlite?mode=ro', uri=True)
        _CAB = {c.lower(): b for c, b in con.execute('select cab, bundle from cab')}
    return _CAB


def res_bytes(env):
    for bf in env.files.values():
        for k, v in getattr(bf, 'files', {}).items():
            if k.endswith('.resS'):
                try:
                    return bytes(v)
                except Exception:
                    return v.read()
    return None


def bundle_res(path):
    cab = path.split('/')[-1].replace('.resS', '').lower()
    b = cab_map().get(cab)
    if not b:
        return None
    p = M.bundle_path(b)
    if p:
        if True:
            if p in _CACHE:
                return _CACHE[p]
            try:
                d = res_bytes(UnityPy.load(p))
            except Exception:
                d = None
            _CACHE[p] = d
            if len(_CACHE) > 30:
                _CACHE.clear()
            return d
    return None


def parse_mesh(b):
    """Tree-walk up to m_VertexData, then locate the stream by searching the tail."""
    out, p = {}, 0
    for k in M.KIDS[0]:
        name = M.NODES[k]['m_Name']
        v, p2 = M.read(k, b, p)
        p = p2
        if name == 'm_VertexData':
            vd = v
            out['vcount'] = vd['m_VertexCount']
            out['chans'] = [tuple(c.values()) for c in vd['m_Channels']]
            ds = vd.get('m_DataSize') or b''
            if isinstance(ds, dict):
                ds = ds.get('data') or b''
            out['inline'] = bytes(ds)
            break
        out[name] = v
    i = b.rfind(b'archive:/')
    if i >= 0:
        out['off'] = struct.unpack_from('<Q', b, i - 16)[0]
        out['stream_size'] = struct.unpack_from('<I', b, i - 8)[0]
        out['path'] = b[i:b.find(b'\x00', i)].decode('utf-8', 'replace')
    else:
        out['off'] = out['stream_size'] = 0
        out['path'] = ''
    return out


def vertex_bytes(m, res):
    if m['inline']:
        return m['inline']
    if not m['path'] or not m['stream_size']:
        return None
    if not res:
        res = bundle_res(m['path'])
    if not res:
        return None
    return res[m['off']:m['off'] + m['stream_size']]


def write_obj(fn, name, vd, chans, idx, idxfmt, vcount):
    streams = {}
    for s, off, fmt, dim in chans:
        code, size = FMT.get(fmt, ('f', 4))
        end = off + dim * size
        b0, st = streams.get(s, (0, 0))
        streams[s] = (b0, max(st, end))
    starts, cur = {}, 0
    for s in sorted(streams):
        starts[s] = cur
        cur += streams[s][1]
    stream, off0, fmt, dim = chans[0]
    code, size = FMT.get(fmt, ('f', 4))
    base = starts[stream]
    stride = streams[stream][1]
    n = len(idx) // (2 if idxfmt == 0 else 4)
    with open(fn, 'w', encoding='utf-8') as f:
        f.write('# %s\n' % name)
        for i in range(vcount):
            x, y, z = struct.unpack_from('<3' + code, vd, base + i * stride + off0)
            f.write('v %.4f %.4f %.4f\n' % (x, y, z))
        for i in range(0, n - 2, 3):
            a, b, c = (i, i + 1, i + 2)
            if idxfmt == 0:
                fa, fb, fc = struct.unpack_from('<3H', idx, 2 * i)
            else:
                fa, fb, fc = struct.unpack_from('<3I', idx, 4 * i)
            f.write('f %d %d %d\n' % (fa + 1, fb + 1, fc + 1))
    return n // 3


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('target')
    ap.add_argument('--out', required=True)
    ap.add_argument('--limit', type=int, default=0)
    ap.add_argument('--skip-existing', action='store_true')
    a = ap.parse_args()
    os.makedirs(a.out, exist_ok=True)
    names = ([l.strip() for l in open(a.target, encoding='utf-8') if l.strip()]
             if a.target.endswith('.txt') else [a.target])
    total = 0
    for b in names:
        path = b if os.path.isabs(b) and os.path.exists(b) else M.bundle_path(b)
        if not path:
            print('MISS', b)
            continue
        env = UnityPy.load(path)
        res = res_bytes(env)
        n = 0
        for o in env.objects:
            if o.class_id != 43:
                continue
            try:
                m = parse_mesh(o.get_raw_data())
            except Exception as e:
                print(f'PARSEFAIL {os.path.basename(b)[:30]} pid={o.path_id} {type(e).__name__}: {e}')
                continue
            if m.get('m_MeshCompression'):
                print(f'SKIPCOMP {m.get("m_Name")} compression={m["m_MeshCompression"]}')
                continue
            vd = vertex_bytes(m, res)
            if not vd:
                print(f'NODATA {m.get("m_Name")} inline={len(m["inline"])} path={m["path"][:20]}')
                continue
            fn = os.path.join(a.out, (m.get('m_Name') or str(o.path_id)) + '.obj')
            if a.skip_existing and os.path.exists(fn):
                continue
            try:
                tris = write_obj(fn, m.get('m_Name'), vd, m['chans'],
                                 bytes(m.get('m_IndexBuffer') or b''), m.get('m_IndexFormat') or 0,
                                 m['vcount'])
            except Exception as e:
                print(f'WRITEFAIL {m.get("m_Name")} {type(e).__name__}: {e}')
                continue
            print(f'{m.get("m_Name")}: v={m["vcount"]} tris={tris} inline={len(m["inline"])} off={m["off"]}')
            n += 1
            total += 1
            if a.limit and total >= a.limit:
                break
        print(f'-- {b}: meshes={n}')
        del env
        if a.limit and total >= a.limit:
            break
    print('total', total)


if __name__ == '__main__':
    main()
