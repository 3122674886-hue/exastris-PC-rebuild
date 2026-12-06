"""Layout search with per-field plausibility pruning.

The plain streaming solver accepts any byte sequence a field's type can encode,
so a class with a few runtime-only fields explodes into thousands of layouts and
the intersection over samples is empty.  Pruning on "could this value be real?"
inside the search (instead of scoring after it) keeps the same answers but makes
the candidate sets small enough to intersect.

Checks are deliberately cheap and conservative -- they only reject values that
cannot be game data:
    bool     -> byte must be 0 or 1
    float    -> finite, |v| < 1e6, not denormal-sized
    string   -> UTF-8, no control characters, length <= 2048
    array    -> count <= 4096
    PPtr     -> fileID within the file's external table (0 = same file)
"""
import sys, os, struct, math
ROOT = r'D:\Desktop\ExAstris'
if os.path.join(ROOT, 'work') not in sys.path:
    sys.path.insert(0, os.path.join(ROOT, 'work'))
from tt_tree import align_up

MAX_STATES_PER_LAYER = 40000
MAX_SOLUTIONS = 400

UNSIGNED = {'byte', 'ushort', 'uint', 'ulong'}
FLOATISH = {'float', 'double'}


def _float_ok(v):
    if v != v or v in (float('inf'), float('-inf')):
        return False
    a = abs(v)
    if a == 0:
        return True
    return 1e-6 <= a < 1e6


def _bytes_ok(bs):
    try:
        s = bs.decode('utf-8')
    except UnicodeDecodeError:
        return False
    return all(ch == '\t' or ch == '\n' or ch == '\r' or ord(ch) >= 0x20 for ch in s)


def consume_checked(node, b, pos, ctx, depth=0, strict=False):
    """Like consume(), but rejects values that cannot be game data."""
    if depth > 8:
        return None
    k = node.kind
    n = len(b)
    if k == 'prim':
        end = pos + node.size
        if end > n:
            return None
        cls = (node.cls or '').strip()
        if cls == 'bool':
            if b[pos] > 1:
                return None
        elif strict and cls in FLOATISH and node.size == 4:
            v = struct.unpack_from('<f', b, pos)[0]
            if not _float_ok(v):
                return None
        elif strict and cls in FLOATISH and node.size == 8:
            v = struct.unpack_from('<d', b, pos)[0]
            if not _float_ok(v):
                return None
        return end
    if k == 'string':
        if pos + 4 > n:
            return None
        ln = struct.unpack_from('<i', b, pos)[0]
        if ln < 0 or ln > 2048 or pos + 4 + ln > n:
            return None
        if ln and not _bytes_ok(b[pos + 4:pos + 4 + ln]):
            return None
        return align_up(pos + 4 + ln, 4)
    if k == 'pptr':
        if pos + 12 > n:
            return None
        fid = struct.unpack_from('<i', b, pos)[0]
        n_ext = ctx.get('n_ext') or 0
        if fid < 0 or fid > n_ext:
            return None
        return pos + 12
    if k == 'array':
        if pos + 4 > n:
            return None
        cnt = struct.unpack_from('<i', b, pos)[0]
        if cnt < 0 or cnt > 4096:
            return None
        p = pos + 4
        for _ in range(cnt):
            p = consume_checked(node.elem, b, p, ctx, depth + 1, strict)
            if p is None or p > n:
                return None
        return p
    if k == 'struct':
        p = align_up(pos, node.align)
        for ch in node.children:
            p = align_up(p, ch.align)
            p = consume_checked(ch, b, p, ctx, depth + 1, strict)
            if p is None or p > n:
                return None
        return p
    return None


def solve_checked(fields, blob, start, ctx, limit=MAX_SOLUTIONS, strict=False):
    """Included-field index tuples that consume the blob exactly, plausibly."""
    L = len(blob)
    k = len(fields)
    layers = [dict() for _ in range(k + 1)]
    layers[0][start] = None
    for i in range(k):
        f = fields[i]
        nxt = layers[i + 1]
        for off in layers[i]:
            if off not in nxt:
                nxt[off] = []
            nxt[off].append((off, False))
            p = align_up(off, f.align)
            q = consume_checked(f, blob, p, ctx, strict=strict)
            if q is not None and q <= L:
                if q not in nxt:
                    nxt[q] = []
                nxt[q].append((off, True))
            if len(nxt) > MAX_STATES_PER_LAYER:
                break
        if not nxt:
            return []
    sols = []
    for off in layers[k]:
        if align_up(off, 4) != L:
            continue
        stack = [(k, off, [])]
        while stack and len(sols) < limit:
            i, o, acc = stack.pop()
            if i == 0:
                sols.append(tuple(reversed(acc)))
                continue
            for prev, included in layers[i].get(o) or []:
                stack.append((i - 1, prev, acc + [included]))
        if len(sols) >= limit:
            break
    return sols
