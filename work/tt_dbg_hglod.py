import sys, os, json, collections, struct
ROOT = r'D:\Desktop\ExAstris'
sys.path.insert(0, os.path.join(ROOT, 'work'))
from mdata import Meta
from tt_tree import TreeBuilder, align_up
from tt_fit import decode_header
from tt_stream import solve_stream, consume

SAMPLES = os.path.join(ROOT, 'out', 'p2', 'tt', 'samples.jsonl')
blobs = collections.defaultdict(list)
for line in open(SAMPLES, encoding='utf-8'):
    r = json.loads(line)
    blobs[(r['cls'], r['ns'])].append(bytes.fromhex(r['hex']))

m = Meta()
tb = TreeBuilder(m)
probe = sys.argv[1] if len(sys.argv) > 1 else 'HGLodGroup'
bl = blobs[(probe, '')]
print(probe, 'instances', len(bl), 'sizes', [len(b) for b in bl])
td = tb.resolve(probe)
fields = tb.fields_of(td)
for b in sorted(bl, key=len)[:4]:
    st = decode_header(b, None)[0]
    sols = solve_stream(fields, b, st, limit=4000)
    print(f'  len={len(b)} start={st} solutions={len(sols)}')
b = sorted(bl, key=len)[0]
st = decode_header(b, None)[0]
print('\nhexdump of smallest:')
for i in range(st, len(b), 16):
    chunk = b[i:i+16]
    print(f'  {i:>4} {chunk.hex()}  ' + ''.join(chr(c) if 32 <= c < 127 else '.' for c in chunk))
# greedy single pass with all fields included
pos = st
print('\nall-included walk:')
for f in fields:
    p = align_up(pos, f.align)
    q = consume(f, b, p)
    print(f'   {f.name:<28} at {p:>4} -> {q}')
    if q is None:
        break
    pos = q
