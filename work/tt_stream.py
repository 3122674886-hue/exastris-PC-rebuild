"""Streaming layout solver.

The fixed-size DP cannot handle classes whose fields contain strings or lists,
because those consume a variable number of bytes.  This solver decodes the
actual byte stream instead: a state is (field index, byte offset), "skip" keeps
the offset, "include" consumes bytes according to what the field's type says is
there (string length, list count, ...).  Every path that lands exactly on the
object's end is a candidate layout; candidates must survive every sampled
instance of the class.

The search is bounded on purpose: offsets above the object length are pruned and
the number of explored states per field is capped, so a pathological class
degrades to "unsolved" instead of hanging.
"""
import sys, os, struct
ROOT = r'D:\Desktop\ExAstris'
sys.path.insert(0, os.path.join(ROOT, 'work'))
from tt_tree import align_up

MAX_STATES_PER_LAYER = 40000
MAX_SOLUTIONS = 400
# Off by default: allowing a zero run before the type table let sloppy layouts win
# on 2,400+ objects (ok 75.1% -> 73.6%, weak 0.0% -> 5.0%).  Keep it as an
# experiment switch, not a default.
ZERO_TAIL = False

# `polyarray` elements name their own class; the fitter installs a resolver
# `full_name -> TypeNode (struct with that class' fields) | None` here.
RESOLVE = None


def set_resolver(fn):
    global RESOLVE
    RESOLVE = fn


def _poly_offsets(node, b, pos, depth):
    """Candidate end offsets for an array of class elements.

    Unity writes either inline base-class fields, or a length-prefixed type name
    followed by the *concrete* class' fields; both are tried and the DP picks
    whichever lands on the object's end.
    """
    n = len(b)
    if pos + 4 > n or depth > 8:
        return []
    cnt = struct.unpack_from('<i', b, pos)[0]
    if cnt < 0 or cnt > 8192:
        return []
    out = []
    p = pos + 4
    for _ in range(cnt):
        p = consume(node.elem, b, p, depth + 1)
        if p is None:
            break
    else:
        out.append(p)
    if RESOLVE is not None and cnt <= 512:
        p = pos + 4
        for _ in range(cnt):
            if p + 4 > n:
                break
            ln = struct.unpack_from('<i', b, p)[0]
            if ln < 0 or ln > 512 or p + 4 + ln > n:
                break
            try:
                name = b[p + 4:p + 4 + ln].decode('utf-8')
            except UnicodeDecodeError:
                break
            np = align_up(p + 4 + ln, 4)
            sub = RESOLVE(name)
            if sub is None:
                break
            p = consume(sub, b, np, depth + 1)
            if p is None:
                break
        else:
            if p not in out:
                out.append(p)
    return out


def consume(node, b, pos, depth=0):
    """Decode one field from the stream.  Returns new offset or None if impossible."""
    if depth > 8:
        return None
    k = node.kind
    n = len(b)
    if k == 'prim':
        return pos + node.size if pos + node.size <= n else None
    if k == 'string':
        if pos + 4 > n:
            return None
        ln = struct.unpack_from('<i', b, pos)[0]
        if ln < 0 or ln > 8192 or pos + 4 + ln > n:
            return None
        return align_up(pos + 4 + ln, 4)
    if k == 'pptr':
        return pos + 12 if pos + 12 <= n else None
    if k == 'array':
        if pos + 4 > n:
            return None
        cnt = struct.unpack_from('<i', b, pos)[0]
        if cnt < 0 or cnt > 8192:
            return None
        p = pos + 4
        for _ in range(cnt):
            p = consume(node.elem, b, p, depth + 1)
            if p is None or p > n:
                return None
        return p
    if k == 'typeref':
        # managed-reference table: int32 count, then (class, namespace, assembly)
        if pos + 4 > n:
            return None
        cnt = struct.unpack_from('<i', b, pos)[0]
        if cnt < 0 or cnt > 256:
            return None
        p = pos + 4
        for _ in range(cnt):
            for _ in range(3):
                if p + 4 > n:
                    return None
                ln = struct.unpack_from('<i', b, p)[0]
                if ln < 0 or ln > 512 or p + 4 + ln > n:
                    return None
                p = align_up(p + 4 + ln, 4)
        return p
    if k == 'polyarray':
        opts = _poly_offsets(node, b, pos, depth)
        return opts[0] if opts else None
    if k == 'opaque':
        # unresolved field marker: it carries no known bytes, so the DP either
        # skips it or consumes zero.  Anything it really occupies shows up as a
        # gap the next field cannot cross, which keeps the class unsolved rather
        # than silently swallowing real data.
        return pos
    if k == 'struct':
        p = align_up(pos, node.align)
        for ch in node.children:
            p = align_up(p, ch.align)
            p = consume(ch, b, p, depth + 1)
            if p is None or p > n:
                return None
        return p
    return None


def registry_starts(blob):
    """Offsets whose managed-reference table runs exactly to the end of the blob."""
    n = len(blob)
    out = []
    for s in range(0, n - 3, 4):
        cnt = struct.unpack_from('<i', blob, s)[0]
        if cnt < 0 or cnt > 64:
            continue
        p = s + 4
        ok = True
        for _ in range(cnt):
            for _ in range(3):
                if p + 4 > n:
                    ok = False
                    break
                ln = struct.unpack_from('<i', blob, p)[0]
                if ln < 0 or ln > 512 or p + 4 + ln > n:
                    ok = False
                    break
                p = align_up(p + 4 + ln, 4)
            if not ok:
                break
        if ok and p == n:
            out.append(s)
    return out


def solve_stream(fields, blob, start, limit=MAX_SOLUTIONS, allow_gap=0, max_gap=256):
    """Include-tuples that consume the blob exactly.

    `allow_gap` lets a single stretch of bytes go unexplained, which is what
    stripped types and managed-reference tables look like from the outside.  It
    is off by default and the caller reports such classes separately, because a
    layout with a hole is weaker evidence than one without.
    """
    L = len(blob)
    k = len(fields)
    # layer i -> {(offset, gap_used): [(prev_key, included?)]}
    layers = [dict() for _ in range(k + 1)]
    layers[0][(start, False)] = []
    for i in range(k):
        f = fields[i]
        cur = layers[i]
        nxt = layers[i + 1]
        if allow_gap:
            # gap transitions stay inside the layer: the field list is untouched,
            # only the offset jumps
            extra = {}
            for (off, gused) in list(cur):
                if gused:
                    continue
                top = min(L, off + max_gap)
                for off2 in range(off + 4, top + 1, 4):
                    extra.setdefault((off2, True), []).append(((off, gused), None))
            for key, preds in extra.items():
                cur.setdefault(key, []).extend(preds)
        for (off, gused) in cur:
            key = (off, gused)
            if key not in nxt:
                nxt[key] = []
            nxt[key].append((key, False))
            if len(nxt) > MAX_STATES_PER_LAYER:
                break
            p = align_up(off, f.align)
            if f.kind == 'polyarray':
                qs = _poly_offsets(f, blob, p, 0)
            elif f.kind == 'typeref' and allow_gap:
                qs = (consume(f, blob, p),) + tuple(
                    s for s in registry_starts(blob) if s > p)
            else:
                q = consume(f, blob, p)
                qs = () if q is None else (q,)
            for q in qs:
                if q is not None and q <= L:
                    nxt.setdefault((q, gused), [])
                    nxt[(q, gused)].append((key, True))
    # A managed-reference object ends with its type table; some classes also keep a
    # fixed run of zero bytes in front of it (observed 8/20/24 B on the spawn nodes).
    # Accept that run only when it is entirely zero and short, so it cannot hide
    # real data.
    regs = [r for r in registry_starts(blob)] if ZERO_TAIL else []
    ends = []
    for key in layers[k]:
        q = align_up(key[0], 4)
        if q == L:
            ends.append(key)
            continue
        for r in regs:
            if q <= r <= q + 32 and not any(blob[q:r]):
                ends.append(key)
                break
    sols = []
    stack = [(k, key, []) for key in ends]
    seen = 0
    while stack and len(sols) < limit and seen < 200000:
        seen += 1
        i, key, acc = stack.pop()
        if i == 0:
            inc = tuple(a for a in reversed(acc) if a is not None)
            if len(inc) == k:
                sols.append(inc)
            continue
        preds = layers[i].get(key) or []
        for prev, inc in preds:
            stack.append((i - 1, prev, acc + [inc]))
    return sols



def layout_of(fields, includes):
    """Field nodes in order, filtered by an include tuple."""
    return [f for f, inc in zip(fields, includes) if inc]
