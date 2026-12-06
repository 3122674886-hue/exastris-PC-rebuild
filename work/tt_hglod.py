import sys, os, json, struct
ROOT = r'D:\Desktop\ExAstris'
sys.path.insert(0, os.path.join(ROOT, 'work'))
from tt_tree import align_up

def s(b, p):
    n = struct.unpack_from('<I', b, p)[0]
    return n, b[p+4:p+4+n].decode('utf-8', 'replace')

blobs = []
for line in open(os.path.join(ROOT, 'out', 'p2', 'tt', 'samples.jsonl'), encoding='utf-8'):
    r = json.loads(line)
    if r['cls'] == 'HGLodGroup':
        blobs.append(bytes.fromhex(r['hex']))
blobs.sort(key=len)
for b in blobs:
    print(f'\nL={len(b)}')
    pos = 32
    # hypothesis: int priority, pptr storage(12), int m_lods count, elements
    pr = struct.unpack_from('<i', b, pos)[0]; pos += 4
    fid, pid = struct.unpack_from('<Iq', b, pos); pos += 12
    cnt = struct.unpack_from('<i', b, pos)[0]; pos += 4
    print(f'  priority={pr} storage=({fid},{pid}) m_lods count={cnt}')
    if not (0 <= cnt <= 64):
        print('  !! bad count'); continue
    for i in range(cnt):
        dis = struct.unpack_from('<f', b, pos)[0]; pos += 4
        n, path = s(b, pos); pos = align_up(pos + 4 + n, 4)
        m = struct.unpack_from('<i', b, pos)[0]; pos += 4
        ids = []
        if 0 <= m < 64:
            ids = list(struct.unpack_from(f'<{m}i', b, pos)); pos += 4 * m
        print(f'   lod[{i}] dis={dis:.2f} path={path[-40:]!r} rmap={m} {ids[:4]}')
    rest = len(b) - pos
    print(f'  consumed to {pos}, left {rest}')
    print('  tail:', b[pos:pos+64].hex())
