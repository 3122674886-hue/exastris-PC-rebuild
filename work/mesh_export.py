r"""Export a game Mesh to OBJ straight from its bytes -- no TypeTree, no AssetRipper.

The layout was walked byte-by-byte (see out/p2/tt/README.md):
  0                 m_Name (string)
  ..                m_SubMeshes vector: firstByte/indexCount/topology/baseVertex/
                    firstVertex/vertexCount + localAABB(24)
  ..                m_Shapes (0,0), bindpose/bone hashes, compression flags, index format
  ..                m_IndexBuffer: size + bytes
  ..                m_VertexData: vertexCount, 14 x (stream, offset, format, dim),
                    dataSize + raw vertex buffer

    python work/mesh_export.py <bundle.ab> --out obj_dir [--limit N]
"""
import argparse, os, struct, sys

ROOT = r'D:\Desktop\ExAstris'
for p in (os.path.join(ROOT, 'pylibs'), os.path.join(ROOT, 'work')):
    if p not in sys.path:
        sys.path.insert(0, p)

import exa_ab; exa_ab.install()
import UnityPy

FMT = {0: ('f', 4), 1: ('e', 2), 2: ('B', 1), 3: ('b', 1), 4: ('H', 2), 5: ('h', 2),
       6: ('B', 1), 7: ('b', 1), 8: ('H', 2), 9: ('h', 2), 10: ('I', 4), 11: ('i', 4)}


def rd_str(b, p):
    n = struct.unpack_from('<i', b, p)[0]
    if n < 0 or n > 4096 or p + 4 + n > len(b):
        raise ValueError(f'bad string len {n} @{p}')
    return b[p + 4:p + 4 + n].decode('utf-8', 'replace'), p + 4 + ((n + 3) // 4 * 4)


def parse_mesh(b):
    p = 0
    name, p = rd_str(b, p)
    nsub = struct.unpack_from('<i', b, p)[0]; p += 4
    subs = []
    for _ in range(nsub):
        fst, icnt, topo, basev, fv, vc = struct.unpack_from('<IIIIII', b, p); p += 24
        p += 24  # localAABB
        subs.append(dict(idx_count=icnt, vertex_count=vc, first_byte=fst, first_vertex=fv, base_vertex=basev))
    shapes_vc, shapes_ch = struct.unpack_from('<2i', b, p); p += 8
    # bindpose vector, bone hashes vector, root hash, compression/isReadable/keepV/keepI bytes, index format
    p += 36                       # bindpose/bone hashes/root hash/flags/index format (all zero here)
    idx_size = struct.unpack_from('<i', b, p)[0]; p += 4
    idx = b[p:p + idx_size]; p += idx_size
    vtx_count = struct.unpack_from('<i', b, p)[0]; p += 4
    nch = struct.unpack_from('<i', b, p)[0]; p += 4
    chans = [struct.unpack_from('<4B', b, p + 4 * i) for i in range(nch)]
    p += 4 * nch
    data_size = struct.unpack_from('<i', b, p)[0]; p += 4
    data = b[p:p + data_size]
    return dict(name=name, subs=subs, idx=idx, idx16=True, vtx_count=vtx_count,
                chans=chans, data=data, shapes=(shapes_vc, shapes_ch))


def chan_values(data, chan, n, streams):
    stream, off, fmt, dim = chan
    base, stride = streams[stream]
    code, size = FMT.get(fmt, ('f', 4))
    out = []
    for i in range(n):
        vals = []
        for d in range(dim):
            o = base + i * stride + off + d * size
            vals.append(struct.unpack_from('<' + code, data, o)[0])
        out.append(vals)
    return out


def to_obj(m, path):
    chans = m['chans']
    # stream strides from the highest offset+size per stream
    streams = {}
    for stream, off, fmt, dim in chans:
        code, size = FMT.get(fmt, ('f', 4))
        end = off + dim * size
        b0, st = streams.get(stream, (0, 0))
        streams[stream] = (b0, max(st, end))
    # vertex data is stream 0 block then stream 1 block ...; compute block starts
    starts, cur = {}, 0
    for s in sorted(streams):
        starts[s] = cur
        cur += streams[s][1] * m['vtx_count']
    streams = {s: (starts[s], streams[s][1]) for s in streams}

    pos = chan_values(m['data'], chans[0], m['vtx_count'], streams)
    idx = struct.unpack_from('<%dH' % (len(m['idx']) // 2), m['idx'])
    with open(path, 'w', encoding='utf-8') as f:
        f.write('# %s\n' % m['name'])
        for v in pos:
            f.write('v %.5f %.5f %.5f\n' % (v[0], v[1], v[2]))
        for i in range(0, len(idx) - 2, 3):
            f.write('f %d %d %d\n' % (idx[i] + 1, idx[i + 1] + 1, idx[i + 2] + 1))
    return len(pos), len(idx)


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('bundle')
    ap.add_argument('--out', required=True)
    ap.add_argument('--limit', type=int, default=0)
    a = ap.parse_args()
    os.makedirs(a.out, exist_ok=True)
    env = UnityPy.load(a.bundle)
    done = 0
    for o in env.objects:
        if o.class_id != 43:
            continue
        try:
            m = parse_mesh(o.get_raw_data())
        except Exception as e:
            print('skip', o.path_id, type(e).__name__, str(e)[:60])
            continue
        fn = os.path.join(a.out, (m['name'] or str(o.path_id)) + '.obj')
        nv, ni = to_obj(m, fn)
        print(f"{m['name']}: verts={nv} idx={ni} -> {fn}")
        done += 1
        if a.limit and done >= a.limit:
            break
    print('meshes', done)


if __name__ == '__main__':
    main()
