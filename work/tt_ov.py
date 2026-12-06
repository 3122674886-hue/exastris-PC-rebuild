"""Inspect one class before writing a manual override.

    python work/tt_ov.py <Class> [--hex N]
"""
import sys, os, json, struct

ROOT = r'D:\Desktop\ExAstris'
for p in (os.path.join(ROOT, 'work'), os.path.join(ROOT, 'pylibs')):
    if p not in sys.path:
        sys.path.insert(0, p)

from mdata import Meta
from tt_tree import TreeBuilder, align_up
from tt_fit import decode_header

SIZES = ('int', 'uint', 'float', 'SInt64')


def dump(blob, start=32, width=16):
    for off in range(start, len(blob), 32):
        chunk = blob[off:off + 32]
        asc = ''.join(chr(c) if 32 <= c < 127 else '.' for c in chunk)
        print(f'  @{off:03d} {asc}')
    for off in range(start, len(blob), width):
        chunk = blob[off:off + width]
        words = []
        for i in range(0, len(chunk), 4):
            if i + 4 > len(chunk):
                break
            raw = chunk[i:i + 4]
            i32 = struct.unpack('<i', raw)[0]
            f32 = struct.unpack('<f', raw)[0]
            words.append(f'{i32:>12d}/{f32:>12.4g}')
        print(f'  @{off:03d} ' + ' | '.join(words))


def main():
    cls = sys.argv[1]
    want_hex = '--hex' in sys.argv
    m = Meta()
    tb = TreeBuilder.with_overrides(m, os.path.join(ROOT, 'work', 'tt_overrides.json'))
    rows = [json.loads(l) for l in open(os.path.join(ROOT, 'out', 'p2', 'tt', 'samples.jsonl'),
                                       encoding='utf-8')]
    mine = [r for r in rows if r['cls'] == cls]
    if not mine:
        print('no samples for', cls)
        return
    td = tb.resolve(cls, mine[0]['ns'])
    print(f'{cls}  tdef={td}  samples={len(mine)}  sizes={sorted({r["size"] for r in mine})}')
    print('  serialisable fields (base classes first):')
    for i, node in enumerate(tb.fields_of(td)):
        print(f'   [{i:2d}] {node.name:<34} {node.kind:<7} '
              f'{node.size:<5} {node.align:<3} {node.cls or ""}')
    if want_hex:
        for r in sorted(mine, key=lambda x: x['size'])[:2]:
            blob = bytes.fromhex(r['hex'])
            print(f'\n  --- size {r["size"]} bundle {r["b"]}')
            dump(blob)


if __name__ == '__main__':
    main()
