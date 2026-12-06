import sys, os, json, struct
ROOT = r'D:\Desktop\ExAstris'
def au(x, a=4): return (x + a - 1) // a * a
blobs = []
for line in open(os.path.join(ROOT, 'out', 'p2', 'tt', 'samples.jsonl'), encoding='utf-8'):
    r = json.loads(line)
    if r['cls'] == 'HGLodGroup':
        blobs.append(bytes.fromhex(r['hex']))
blobs.sort(key=len)
for b in blobs:
    print(f'\nL={len(b)}')
    pos = 32
    pr = struct.unpack_from('<i', b, pos)[0]; pos += 4
    print(f'  priority={pr} storage={struct.unpack_from("<Iq", b, pos)}'); pos += 12
    print(f'  @48 int={struct.unpack_from("<i", b, pos)[0]}'); pos += 4
    cnt = struct.unpack_from('<i', b, pos)[0]; pos += 4
    print(f'  m_lods count={cnt}')
    for i in range(cnt):
        dis = struct.unpack_from('<f', b, pos)[0]; pos += 4
        n = struct.unpack_from('<I', b, pos)[0]
        p = b[pos+4:pos+4+n].decode('utf-8', 'replace'); pos = au(pos + 4 + n)
        m = struct.unpack_from('<i', b, pos)[0]; pos += 4
        ids = list(struct.unpack_from(f'<{m}i', b, pos)) if 0 <= m < 64 else None
        if ids: pos += 4 * m
        print(f'   lod[{i}] dis={dis:.2f} path=...{p[-38:]!r} rmap({m})={ids[:3] if ids is not None else "BAD"}')
    print(f'  consumed {pos}, left {len(b)-pos}: {b[pos:pos+48].hex()}')
