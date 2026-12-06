"""Permutation solver: the blob is the class' fields in an order we do not know.

`tt_stream.solve_stream` assumes Unity writes fields in declaration order and
only lets a field be dropped.  For several classes that assumption is simply
false: LocomotionState_RootMotionTurn puts `playSpeedParameter` before a PPtr
that metadata insists comes earlier, and SceneItemSpawnNode never lands on its
declared order at all.

So this solver treats the record as a *bag* of field encodings that has to tile
the bytes exactly.  It is a DFS over (offset, used-field bitmask) with a node
budget, which is fine for the 10-30 field classes that actually need it, and it
returns the concrete (field, offset) order so the caller can still score it.
"""
import os
import sys

ROOT = r'D:\Desktop\ExAstris'
sys.path.insert(0, os.path.join(ROOT, 'work'))

from tt_tree import align_up
from tt_stream import consume


class Budget(Exception):
    pass


def solve_perm(fields, blob, start, node_budget=400000, limit=200):
    """-> list of [(field_index, offset), ...] that tile blob[start:] exactly."""
    n = len(blob)
    end = align_up(n, 4)
    k = len(fields)
    all_used = (1 << k) - 1
    out = []
    dead = {}
    nodes = [0]

    def rec(pos, used, order):
        nodes[0] += 1
        if nodes[0] > node_budget:
            raise Budget()
        if used == all_used:
            if pos == end:
                out.append(tuple(order))
            return
        if pos >= end or len(out) >= limit:
            return
        key = (pos, used)
        if key in dead:
            return
        progressed = False
        for i in range(k):
            if used >> i & 1:
                continue
            f = fields[i]
            p = align_up(pos, f.align)
            if p >= end and f.size:
                continue
            q = consume(f, blob, p)
            if q is None or q < p or q > end:
                continue
            if q == p and f.kind not in ('opaque',):
                # a field that consumes nothing cannot be what fills the record
                continue
            progressed = True
            before = len(out)
            rec(q, used | (1 << i), order + [(i, p)])
            if len(out) > before:
                return                      # first hit per state is enough
        if not progressed:
            dead[key] = True

    try:
        rec(start, 0, [])
    except Budget:
        pass
    return out


def layout_of_order(fields, order):
    return [fields[i] for i, _p in order]


if __name__ == '__main__':
    import json
    from mdata import Meta
    from tt_tree import TreeBuilder
    from tt_fit import decode_header

    m = Meta()
    tb = TreeBuilder.with_overrides(m, os.path.join(ROOT, 'work', 'tt_overrides.json'))
    want = sys.argv[1] if len(sys.argv) > 1 else 'SceneItemSpawnNode'
    for line in open(os.path.join(ROOT, 'out', 'p2', 'tt', 'samples.jsonl'), encoding='utf-8'):
        r = json.loads(line)
        if r['cls'] != want:
            continue
        blob = bytes.fromhex(r['hex'])
        start = decode_header(blob, None)[0]
        td = tb.resolve(r['cls'], r['ns'])
        fields = tb.fields_of(td)
        sols = solve_perm(fields, blob, start, limit=3)
        print(f'{want} len={len(blob)} start={start} fields={len(fields)} solutions={len(sols)}')
        for order in sols[:3]:
            print('  ', [(fields[i].name, f'@{p}') for i, p in order])
        break
