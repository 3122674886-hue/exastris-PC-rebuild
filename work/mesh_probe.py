r"""Decode game Mesh objects with the official Unity 2020 Mesh TypeTree.

The hand-written header walk in mesh_export3.py guesses byte counts.  We have the engine
tree from the TPK (`out/p2/tt/mesh_tree_2020.json`, 238 nodes), so decode Mesh payloads
field by field with the tree and report, per mesh: size, submesh count, bones, compression,
vertex count, channel table, inline data size and stream pointer.

    python work/mesh_probe.py <bundles.txt> [--limit N] [--json out.jsonl]
    python work/mesh_probe.py bundle.ab --hex
"""
import argparse, gc, json, os, struct, sys
ROOT = r'D:\Desktop\ExAstris'
for p in (os.path.join(ROOT, 'pylibs'), os.path.join(ROOT, 'work')):
    if p not in sys.path:
        sys.path.insert(0, p)
import exa_ab; exa_ab.install()
import UnityPy

HOT = os.path.join(ROOT, 'raw', 'files', 'Download', 'ab')
APK = os.path.join(ROOT, 'raw', 'apk_ab')
TREE = json.load(open(os.path.join(ROOT, 'out', 'p2', 'tt', 'mesh_tree_2020.json'),
                      encoding='utf-8'))
NODES = [{'m_Level': lv, 'm_Type': t, 'm_Name': n, 'm_MetaFlag': f} for lv, t, n, f in TREE]

PRIM = {'UInt8': ('B', 1), 'SInt8': ('b', 1), 'char': ('B', 1), 'UInt16': ('H', 2),
        'SInt16': ('h', 2), 'int': ('i', 4), 'unsigned int': ('I', 4),
        'float': ('f', 4), 'SInt64': ('q', 8), 'UInt64': ('Q', 8), 'double': ('d', 8),
        'bool': ('B', 1)}


def kids_of(i):
    lv = NODES[i]['m_Level']
    out, j = [], i + 1
    while j < len(NODES) and NODES[j]['m_Level'] > lv:
        if NODES[j]['m_Level'] == lv + 1:
            out.append(j)
        j += 1
    return out


KIDS = {i: kids_of(i) for i in range(len(NODES))}


def set_tree(tree):
    """Point the walker at another class tree: [[level, type, name, metaflag], ...]."""
    global NODES, KIDS
    NODES = [{'m_Level': lv, 'm_Type': t, 'm_Name': n, 'm_MetaFlag': f} for lv, t, n, f in tree]
    KIDS = {i: kids_of(i) for i in range(len(NODES))}
    return NODES



def read(i, b, p):
    v, p = _read(i, b, p)
    if NODES[i]['m_MetaFlag'] & 0x4000:
        p = (p + 3) & ~3
    return v, p


def _read(i, b, p):
    t, kids = NODES[i]['m_Type'], KIDS[i]
    if t == 'string':
        n = struct.unpack_from('<i', b, p)[0]; p += 4
        if n < 0 or p + n > len(b):
            raise ValueError(f'bad string len {n} @{p - 4}')
        s = b[p:p + n].decode('utf-8', 'replace')
        # Unity pads string bytes to a 4-byte boundary (store_bytes align in
        # UnityEngine.StringConverter), which is what the Array's 0x4000 flag means.
        return s, (p + n + 3) & ~3
    if t == 'vector':
        arr = kids[0]
        ak = KIDS[arr]
        n = struct.unpack_from('<i', b, p)[0]; p += 4
        if n < 0 or n > 10_000_000:
            raise ValueError(f'bad vector len {n} @{p - 4}')
        elem = ak[1]
        out = []
        for _ in range(n):
            v, p = read(elem, b, p)
            out.append(v)
        # the Array node itself may be 0x4000: pad once after the whole block
        if NODES[arr]['m_MetaFlag'] & 0x4000:
            p = (p + 3) & ~3
        return out, p
    if t == 'TypelessData':
        # int size + raw bytes (NOT a vector: the data node is a leaf)
        n = struct.unpack_from('<i', b, p)[0]; p += 4
        if n < 0 or p + n > len(b):
            raise ValueError(f'bad typeless len {n} @{p - 4}')
        return b[p:p + n], p + n
    if t in PRIM:
        f, sz = PRIM[t]
        return struct.unpack_from('<' + f, b, p)[0], p + sz
    if t.startswith('PPtr'):
        return {'file': struct.unpack_from('<i', b, p)[0],
                'path': struct.unpack_from('<q', b, p + 4)[0]}, p + 12
    obj = {}
    for k in kids:
        obj[NODES[k]['m_Name']], p = read(k, b, p)
    return obj, p


def decode_mesh(b):
    p, out = 0, {}
    for k in KIDS[0]:
        out[NODES[k]['m_Name']], p = read(k, b, p)
    return out, len(b) - p


def bundle_path(b):
    for base in (HOT, APK):
        q = os.path.join(base, b)
        if os.path.exists(q):
            return q
    return os.path.abspath(b) if os.path.exists(b) else None


def brief(m):
    vd = m.get('m_VertexData') or {}
    cm = m.get('m_CompressedMesh') or {}
    sd = m.get('m_StreamData') or {}
    return dict(name=m.get('m_Name'),
                nsub=len(m.get('m_SubMeshes') or []),
                bindpose=len(m.get('m_BindPose') or []),
                bonehash=len(m.get('m_BoneNameHashes') or []),
                rootbone=m.get('m_RootBoneNameHash'),
                shapes={k: len(v or []) for k, v in (m.get('m_Shapes') or {}).items()},
                compression=m.get('m_MeshCompression'),
                readable=m.get('m_IsReadable'),
                idxfmt=m.get('m_IndexFormat'),
                idxlen=len(m.get('m_IndexBuffer') or []),
                vcount=vd.get('m_VertexCount'),
                chans=[tuple(c.values()) for c in vd.get('m_Channels') or []],
                datasize=len((vd.get('m_DataSize') or {}).get('data') or []),
                cverts=(cm.get('m_Vertices') or {}).get('m_NumItems'),
                ctris=(cm.get('m_Triangles') or {}).get('m_NumItems'),
                stream=dict(off=sd.get('offset'), size=sd.get('size'),
                            path=(sd.get('path') or '')),
                subs=[s.get('indexCount') for s in m.get('m_SubMeshes') or []],
                firstidx=[s.get('firstByte') for s in m.get('m_SubMeshes') or []])


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('target', help='bundle.ab or a txt file with one bundle per line')
    ap.add_argument('--limit', type=int, default=0)
    ap.add_argument('--json', default='')
    ap.add_argument('--hex', action='store_true')
    ap.add_argument('--class-id', type=int, default=43)
    a = ap.parse_args()

    if a.target.endswith('.txt'):
        names = [l.strip() for l in open(a.target, encoding='utf-8') if l.strip()]
    else:
        names = [a.target]
    recs = []
    for b in names:
        path = bundle_path(b)
        if not path:
            print('MISS', b); continue
        env = UnityPy.load(path)
        n = 0
        for o in env.objects:
            if o.class_id != a.class_id:
                continue
            try:
                blob = o.get_raw_data()
            except Exception as e:
                print('RAWFAIL', b, o.path_id, e); continue
            if a.hex and n < 2:
                print(f'mesh size={len(blob)} path_id={o.path_id}')
                print('hex', blob[:160].hex())
            try:
                m, trail = decode_mesh(blob)
            except Exception as e:
                print(f'DECFAIL {b.split("/")[-1][:30]} pid={o.path_id} len={len(blob)} '
                      f'{type(e).__name__}: {e}')
                continue
            n += 1
            rec = dict(bundle=b, path_id=o.path_id, len=len(blob), trail=trail, **brief(m))
            recs.append(rec)
            st = rec['stream']
            print(f"{b.split('/')[-1][:30]:30s} {str(rec['name'])[:44]:44s} len={rec['len']:6d} "
                  f"sub={rec['nsub']} bp={rec['bindpose']} bh={rec['bonehash']} cm={rec['compression']} "
                  f"v={rec['vcount']} ch={len(rec['chans'])} ds={rec['datasize']} "
                  f"so={st['off']} ss={st['size']} tr={rec['trail']}")
        print(f'-- {b}: meshes={n}')
        del env; gc.collect()
        if a.limit and len(recs) >= a.limit:
            break
    if a.json:
        with open(a.json, 'w', encoding='utf-8', newline='\n') as f:
            for r in recs:
                f.write(json.dumps(r, ensure_ascii=False) + '\n')
    print('total', len(recs))


if __name__ == '__main__':
    main()
