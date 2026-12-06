"""Layout search by minimal dropping.

Unity serializes *most* fields of a class, so the true layout is usually the
all-included one minus a handful of fields (private without [SerializeField], or
types Unity cannot serialize).  Searching from there is far cheaper and far more
accurate than enumerating every subset:

    walk the fields in declaration order, each one either consumes bytes
    ("include") or not ("skip"); skipping costs one unit of a small budget.

Every complete walk that lands exactly on the object's end is a candidate; the
winner is the one with the fewest drops that decodes cleanly on every sampled
instance of the class.
"""
import sys, os, struct
ROOT = r'D:\Desktop\ExAstris'
sys.path.insert(0, os.path.join(ROOT, 'work'))
from tt_tree import align_up
from tt_stream import consume


def search_layouts(fields, blob, start, budget=6, limit=200, max_nodes=400000):
    """-> list of include tuples (bool per field), ordered include-first."""
    L = len(blob)
    k = len(fields)
    out = []
    nodes = [0]

    def rec(i, pos, drops, inc):
        if len(out) >= limit or nodes[0] > max_nodes:
            return
        nodes[0] += 1
        if i == k:
            if align_up(pos, 4) == L:
                out.append((drops, tuple(inc)))
            return
        f = fields[i]
        p = align_up(pos, f.align)
        q = consume(f, blob, p)
        if q is not None and q <= L:
            inc.append(True)
            rec(i + 1, q, drops, inc)
            inc.pop()
        if drops < budget:
            inc.append(False)
            rec(i + 1, pos, drops + 1, inc)
            inc.pop()

    rec(0, start, 0, [])
    out.sort(key=lambda x: x[0])
    return out


def solve_multi_instance(fields, blobs, budget=6, limit=200):
    """Intersect the per-instance candidate sets; returns [(drops, tuple)]."""
    from tt_fit import decode_header
    common = None
    for b in blobs:
        st = decode_header(b, None)[0]
        if st is None:
            return []
        sols = {inc for _d, inc in search_layouts(fields, b, st, budget, limit)}
        common = sols if common is None else (common & sols)
        if not common:
            return []
    drops = {}
    for inc in common:
        drops[inc] = inc.count(False)
    return sorted(drops.items(), key=lambda kv: kv[1])


def search_perm(fields, blob, start, drop_budget=4, window=2, max_ooo=2,
                limit=200, max_nodes=300000):
    """Like search_layouts, but lets a field slip a few places later.

    Two adjacent lists of the same type are indistinguishable while one of them
    is empty, so the metadata order and the TypeTree order can differ without
    any visible evidence.  Allowing a bound number of out-of-order picks covers
    that case.  Returns [(order tuple of field indices, include flags)].
    """
    L = len(blob)
    k = len(fields)
    out = []
    nodes = [0]

    def rec(rem, pos, drops, ooo, route):
        if len(out) >= limit or nodes[0] > max_nodes:
            return
        nodes[0] += 1
        if not rem:
            if align_up(pos, 4) == L:
                out.append((ooo, tuple(route)))
            return
        for slot in range(min(window + 1, len(rem))):
            if slot and ooo >= max_ooo:
                break
            fi = rem[slot]
            f = fields[fi]
            p = align_up(pos, f.align)
            q = consume(f, blob, p)
            if q is not None and q <= L:
                rest = rem[:slot] + rem[slot + 1:]
                rec(rest, q, drops, ooo + 1 if slot else ooo, route + [(fi, True)])
                if len(out) >= limit or nodes[0] > max_nodes:
                    return
            if drops < drop_budget:
                rest = rem[:slot] + rem[slot + 1:]
                rec(rest, pos, drops + 1, ooo + 1 if slot else ooo, route + [(fi, False)])

    rec(tuple(range(k)), start, 0, 0, [])
    return out
