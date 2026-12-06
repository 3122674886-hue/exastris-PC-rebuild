"""Streaming solver that tolerates a few unknown bytes between fields.

Some classes serialise a field that the IL2CPP metadata does not show (an engine
base field we skip too eagerly, an obfuscated field, a version difference).  The
exact solver then reports "no solution" for the whole class, which is the wrong
conclusion: every field except one is usually fine.

This variant lets the stream jump forward by a small multiple of 4 at field
boundaries, at the cost of a gap.  Gaps are minimised first when ranking, so the
answer stays "the fields we know, plus N unknown bytes" instead of "anything".
"""
import sys, os, struct
ROOT = r'D:\Desktop\ExAstris'
if os.path.join(ROOT, 'work') not in sys.path:
    sys.path.insert(0, os.path.join(ROOT, 'work'))
from tt_tree import align_up
from tt_stream import consume

MAX_STATES = 200000
MAX_SOLUTIONS = 2000


def solve_gap(fields, blob, start, max_gap=48, step=4, limit=MAX_SOLUTIONS):
    """-> list of (gap_bytes, includes) that consume the blob exactly."""
    L = len(blob)
    k = len(fields)
    nsteps = max_gap // step
    # layer i -> {(offset, steps_used): [(prev_offset, prev_steps, action)]}
    layers = [dict() for _ in range(k + 1)]
    layers[0][(start, 0)] = None
    for i in range(k):
        f = fields[i]
        nxt = layers[i + 1]
        for (off, used), _ in layers[i].items():
            nxt.setdefault((off, used), []).append((off, used, ('skip', 0)))
            p = align_up(off, f.align)
            q = consume(f, blob, p)
            if q is not None and q <= L:
                nxt.setdefault((q, used), []).append((off, used, ('take', p - off)))
            for g in range(1, nsteps + 1):
                if used + g <= nsteps:
                    off2 = off + g * step
                    if off2 <= L:
                        nxt.setdefault((off2, used + g), []).append((off, used, ('gap', g * step)))
            if len(nxt) > MAX_STATES:
                return []
    ends = [(off, used) for (off, used) in layers[k] if align_up(off, 4) == L]
    ends.sort()
    sols = []
    stack = [(k, off, used, []) for off, used in ends]
    while stack and len(sols) < limit:
        i, off, used, acc = stack.pop()
        if i == 0:
            sols.append((used * step, tuple(reversed(acc))))
            continue
        for prev_off, prev_used, action in layers[i].get((off, used)) or []:
            stack.append((i - 1, prev_off, prev_used, acc + [action]))
    return sols


def includes_of(actions):
    return tuple(a[0] == 'take' for a in actions)


def gaps_of(actions):
    return [a[1] for a in actions if a[0] == 'gap']
