r"""Binary vertex buffer export with the attribute layout this build actually uses.

Layout (verified against geometry: with this layout 100% of normals and tangents come out
unit length and every uv pair is well formed):

    stream 0: position  float32x3   offset 0, stride 12
    stream 1: stride 28
        +0   normal   float16x4     (channel 1; its declared dimension is 52, a build quirk)
        +8   tangent  float16x4     (channel 2, w = handedness)
        +16  uv0      float16x2     (channel 4)
        +20  uv1      float32x2     (channel 5, the Bakery lightmap UV)

Every stream starts on a 16 byte boundary inside the vertex blob, so stream 1 begins at
align16(12*vcount), not at 12*vcount.  The old exporter assumed the streams were packed
back to back and then tried to recover the difference with a +/-16 byte window search on
the normal channel; that search silently picked the wrong offset for some meshes (the
station stairs ended up with a degenerate uv1 and rendered as one flat colour).  The
declared m_Channels offsets are exact once the stream starts are aligned, so no search
is needed any more.

File format ('EXMS'):
    <IIIi  magic, vertexCount, indexCount, flags   (flags bit0 = normals, bit1 = uv0)
    pos   float32 x3 x vcount
    norm  float32 x3 x vcount   (if flag)
    uv    float32 x2 x vcount   (if flag)
    index uint32 x icount
"""
import argparse, math, os, struct, sys

ROOT = r'D:\Desktop\ExAstris'
for p in (os.path.join(ROOT, 'pylibs'), os.path.join(ROOT, 'work')):
    if p not in sys.path:
        sys.path.insert(0, p)
import exa_ab; exa_ab.install()
import UnityPy
import mesh_probe as M
import mesh_export4 as E

MAGIC = 0x45584D53  # 'EXMS'
SZ = {0: 4, 1: 2, 2: 1, 3: 1, 4: 2, 5: 2, 6: 1, 7: 1, 8: 2, 9: 2, 10: 4, 11: 4}
ALIGN = 16          # every vertex stream starts on a 16 byte boundary in the blob


def streams_of(chans):
    st = {}
    for s, off, fmt, dim in chans:
        if dim == 0:
            continue
        d = 4 if dim == 52 else dim          # 52 is not a real dimension, treat as float16x4
        st[s] = max(st.get(s, 0), off + d * SZ.get(fmt, 4))
    return st


def _unit_frac(vd, vcount, base, stride, off, limit=64):
    ok = n = 0
    step = max(1, vcount // limit)
    for i in range(0, vcount, step):
        o = base + i * stride + off
        if o + 6 > len(vd):
            break
        x, y, z = struct.unpack_from('<3e', vd, o)
        L = (x * x + y * y + z * z) ** 0.5
        n += 1
        if abs(L - 1.0) < 0.02:
            ok += 1
    return ok / max(n, 1)


def build(vd, chans, vcount):
    """-> (positions, normals, uv0, uv1) as lists of float tuples, or None.

    Channels are read by their m_Channels index (0 position, 1 normal, 4 uv0, 5 uv1) at
    the declared offset of a 16 byte aligned stream start.
    """
    if not vd or not vcount:
        return None
    st = streams_of(chans)
    if 0 not in st:
        return None
    starts, cur = {}, 0
    for s in sorted(st):
        cur = (cur + ALIGN - 1) // ALIGN * ALIGN
        starts[s] = cur
        cur += st[s] * vcount
    if cur > len(vd):
        return None

    def read(ci, ncomp, min_dim):
        if ci >= len(chans):
            return None
        s, off, fmt, dim = chans[ci]
        if dim < min_dim or s not in starts:
            return None
        size = SZ.get(fmt, 4)
        code = 'f' if fmt == 0 else ('e' if fmt == 1 else None)
        if code is None:
            return None
        base, stride = starts[s], st[s]
        rows = []
        for i in range(vcount):
            o = base + i * stride + off
            if o + ncomp * size > len(vd):
                return None
            rows.append(struct.unpack_from('<%d%s' % (ncomp, code), vd, o))
        return rows

    P = read(0, 3, 3)
    N = read(1, 3, 3)
    T = read(4, 2, 2)
    T1 = read(5, 2, 2)
    if N:
        out = []
        for x, y, z in N:
            L = (x * x + y * y + z * z) ** 0.5 or 1.0
            out.append((x / L, y / L, z / L))
        N = out
    def _finite(rows):
        if not rows:
            return None
        for r in rows:
            for v in r:
                if not math.isfinite(v):
                    return None
        return rows

    P = _finite(P)
    N = _finite(N)
    T = _finite(T)
    T1 = _finite(T1)
    # A lightmap UV far outside 0..1 is never legitimate, so drop the channel instead of
    # feeding garbage into Unity's uv1.
    if T1 and max(max(abs(u), abs(v)) for u, v in T1) > 8.0:
        T1 = None
    if P is None:
        return None
    return P, N, T, T1


def write(path, name, P, N, T, indices, T1=None, subs=None):
    flags = (1 if N else 0) | (2 if T else 0) | (4 if T1 else 0)
    with open(path, 'wb') as f:
        f.write(struct.pack('<IIIi', MAGIC, len(P), len(indices), flags))
        f.write(struct.pack('<%df' % (len(P) * 3), *[c for v in P for c in v]))
        if N:
            f.write(struct.pack('<%df' % (len(N) * 3), *[c for v in N for c in v]))
        if T:
            f.write(struct.pack('<%df' % (len(T) * 2), *[c for v in T for c in v]))
        if T1:
            f.write(struct.pack('<%df' % (len(T1) * 2), *[c for v in T1 for c in v]))
        f.write(struct.pack('<%dI' % len(indices), *indices))
        # trailing sub-mesh table: (start index, index count) per material slot.  Readers
        # that predate it simply stop after the index buffer.
        if subs:
            f.write(struct.pack('<I', len(subs)))
            for st, cnt in subs:
                f.write(struct.pack('<II', st, cnt))


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('bundles')
    ap.add_argument('--out', default=os.path.join(ROOT, 'tmp', 'meshes'))
    a = ap.parse_args()
    os.makedirs(a.out, exist_ok=True)
    n = 0
    for line in open(a.bundles, encoding='utf-8'):
        bundle = line.strip()
        if not bundle:
            continue
        p = M.bundle_path(bundle)
        if not p:
            continue
        env = UnityPy.load(p)
        for o in env.objects:
            if o.class_id != 43:
                continue
            try:
                m = E.parse_mesh(o.get_raw_data())
                vd = E.vertex_bytes(m, None)
                got = build(vd, m['chans'], m['vcount']) if vd else None
            except Exception as e:
                print(f'FAIL {bundle}: {type(e).__name__} {e}')
                continue
            if not got:
                continue
            P, N, T, T1 = got
            idx = bytes(m.get('m_IndexBuffer') or b'')
            fmt = m.get('m_IndexFormat') or 0
            icount = len(idx) // (2 if fmt == 0 else 4)
            indices = (struct.unpack_from('<%dH' % icount, idx, 0) if fmt == 0
                       else struct.unpack_from('<%dI' % icount, idx, 0))
            name = m.get('m_Name') or str(o.path_id)
            safe = ''.join(c if c.isalnum() or c in '-_.' else '_' for c in name)
            bpe = 2 if fmt == 0 else 4
            subs = []
            for sm in (m.get('m_SubMeshes') or []):
                st = int(int(sm.get('firstByte') or 0) / bpe)
                cnt = int(sm.get('indexCount') or 0)
                if cnt > 0 and st + cnt <= icount:
                    subs.append((st, cnt))
            if subs and sum(c for _, c in subs) != icount:
                subs = []                      # partial coverage would drop triangles
            write(os.path.join(a.out, safe + '.bin'), name, P, N, T, indices, T1, subs)
            n += 1
    print(f'exported={n}')


if __name__ == '__main__':
    main()
