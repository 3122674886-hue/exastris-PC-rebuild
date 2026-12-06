"""Tile one record with a subset of fields in any order, bounded and memoised.

Used to check whether the *known* fields can explain a byte range at all: if they
cannot, no amount of solver cleverness will fix the class and the gap is in the
field list itself.
"""
import os
import sys

ROOT = r'D:\Desktop\ExAstris'
sys.path.insert(0, os.path.join(ROOT, 'work'))

from tt_tree import align_up
from tt_stream import consume


def tile(fields, blob, start, end, limit=5, node_budget=300000):
    k = len(fields)
    full = (1 << k) - 1
    out = []
    dead = set()
    budget = [node_budget]

    def rec(pos, used, order):
        if len(out) >= limit or budget[0] <= 0:
            return
        if pos == end and used == full:
            out.append(tuple(order))
            return
        key = (pos, used)
        if key in dead:
            return
        budget[0] -= 1
        moved = False
        for i in range(k):
            if used >> i & 1:
                continue
            f = fields[i]
            p = align_up(pos, f.align)
            if p >= end and f.size:
                continue
            q = consume(f, blob, p)
            if q is None or q <= p or q > end:
                continue
            moved = True
            before = len(out)
            rec(q, used | (1 << i), order + [(i, p, q)])
            if len(out) > before:
                return
        if not moved:
            dead.add(key)

    rec(start, 0, [])
    return out, budget[0]


if __name__ == '__main__':
    import json
    from mdata import Meta
    from tt_tree import TreeBuilder
    from tt_fit import decode_header

    cls = sys.argv[1]
    skip = int(sys.argv[2]) if len(sys.argv) > 2 else 0
    end = int(sys.argv[3]) if len(sys.argv) > 3 else None
    m = Meta()
    tb = TreeBuilder.with_overrides(m, os.path.join(ROOT, 'work', 'tt_overrides.json'))
    for line in open(os.path.join(ROOT, 'out', 'p2', 'tt', 'samples.jsonl'), encoding='utf-8'):
        r = json.loads(line)
        if r['cls'] != cls:
            continue
        blob = bytes.fromhex(r['hex'])
        start = decode_header(blob, None)[0]
        td = tb.resolve(r['cls'], r['ns'])
        fields = tb.fields_of(td)[skip:]
        target = end if end is not None else len(blob)
        sols, left = tile(fields, blob, start, target)
        print(f'{cls}: fields={len(fields)} {start}..{target} solutions={len(sols)} budget_left={left}')
        for order in sols[:2]:
            for i, a, b in order:
                print(f'   {fields[i].name:32s} {a:4d}..{b:4d}  {fields[i].kind}')
            print('   ---')
        break
