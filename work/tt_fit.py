"""Fit serialized field layouts to real object bytes.

IL2CPP metadata gives us every field *name and type* of a class but not its
accessibility, so we cannot tell a serialized field from a private one without
[SerializeField].  What we do have is ground truth: the exact byte size of every
instance, and the bytes themselves.

For a class whose instances all share one size L, the layout is one choice of
"include / skip" per field, in declaration order, with Unity's alignment rules.
That is a small subset-sum problem; we solve it with DP (state = field index x
current offset), then score the surviving candidates by decoding real instances:
a wrong layout almost always produces an impossible PPtr, a bogus string length
or a size mismatch at the end.
"""
import sys, os, sqlite3, struct, collections, itertools

ROOT = r'D:\Desktop\ExAstris'
sys.path.insert(0, os.path.join(ROOT, 'work'))
from mdata import Meta
from tt_tree import TreeBuilder, align_up, layout

DB = os.path.join(ROOT, 'out', 'p2', 'exastris.sqlite')
HOT = os.path.join(ROOT, 'raw', 'files', 'Download', 'ab')
APK = os.path.join(ROOT, 'raw', 'apk_ab')
HEADER = 32


# --------------------------------------------------------------------- decode
def decode_field(node, b, pos, pids, depth=0):
    """Decode one field; returns (newpos, violations, value)."""
    if depth > 8:
        return pos + node.size, 1, None
    k = node.kind
    if k == 'prim':
        n = node.size
        if pos + n > len(b):
            return len(b) + 1, 1, None
        v = struct.unpack_from({1: '<b', 2: '<h', 4: '<i', 8: '<q'}[n], b, pos)[0]
        return pos + n, 0, v
    if k == 'string':
        if pos + 4 > len(b):
            return len(b) + 1, 1, None
        n = struct.unpack_from('<i', b, pos)[0]
        if n < 0 or n > 4096 or pos + 4 + n > len(b):
            return len(b) + 1, 1, None
        raw = b[pos + 4:pos + 4 + n]
        try:
            s = raw.decode('utf-8')
        except UnicodeDecodeError:
            return len(b) + 1, 1, None
        end = align_up(pos + 4 + n, 4)
        if end > len(b):
            return len(b) + 1, 1, None
        if any(b[pos + 4 + n:end]):
            return end, 1, s
        return end, 0, s
    if k == 'pptr':
        if pos + 12 > len(b):
            return len(b) + 1, 1, None
        fid, pid = struct.unpack_from('<iq', b, pos)
        bad = 0
        if fid == 0 and pid != 0 and pids is not None and pid not in pids:
            bad = 1
        return pos + 12, bad, (fid, pid)
    if k == 'array':
        if pos + 4 > len(b):
            return len(b) + 1, 1, None
        n = struct.unpack_from('<i', b, pos)[0]
        if n < 0 or n > 4096:
            return len(b) + 1, 1, None
        pos += 4
        bad = 0
        for _ in range(n):
            pos, v, _ = decode_field(node.elem, b, pos, pids, depth + 1)
            bad += v
            if pos > len(b):
                return pos, bad + 1, None
        return pos, bad, n
    if k == 'struct':
        pos = align_up(pos, node.align)
        bad = 0
        for ch in node.children:
            pos = align_up(pos, ch.align)
            pos, v, _ = decode_field(ch, b, pos, pids, depth + 1)
            bad += v
            if pos > len(b):
                return pos, bad + 1, None
        return pos, bad, None
    return pos + node.size, 1, None


def decode_header(b, pids):
    """-> (fields_start, violations, name)"""
    if len(b) < HEADER:
        return None, 1, ''
    pos = 28
    n = struct.unpack_from('<i', b, pos)[0]
    if n < 0 or n > 512 or pos + 4 + n > len(b):
        return None, 1, ''
    raw = b[pos + 4:pos + 4 + n]
    try:
        name = raw.decode('utf-8')
    except UnicodeDecodeError:
        return None, 1, ''
    return align_up(pos + 4 + n, 4), 0, name


def score_layout(fields, instances, pids):
    """Decode every instance with this layout.  Returns (violations, exact_end_count)."""
    total_bad = 0
    exact = 0
    for b in instances:
        start, bad, _ = decode_header(b, pids)
        if start is None:
            total_bad += 3
            continue
        pos, vb, _ = (start, 0, None)
        # position fields
        for f in fields:
            pos = align_up(pos, f.align)
            pos, v, _ = decode_field(f, b, pos, pids)
            vb += v
            if pos > len(b):
                vb += 2
                break
        total_bad += vb + (0 if align_up(pos, 4) == len(b) else 2)
        if vb == 0 and align_up(pos, 4) == len(b):
            exact += 1
    return total_bad, exact


# ----------------------------------------------------------------------- solve
def solve(fields, L, start=HEADER, limit=200):
    """DP over (index, offset) to find include/skip choices whose layout ends at L."""
    k = len(fields)
    # state: (i, off) -> predecessor (i-1, prev_off, included)
    cur = {start: None}
    layers = [cur]
    for i in range(k):
        f = fields[i]
        nxt = {}
        for off, _ in cur.items():
            # skip
            nxt.setdefault(off, (i, off, False))
            # include
            o2 = align_up(off, f.align) + f.size
            if o2 <= L:
                nxt.setdefault(o2, (i, off, True))
        layers.append(nxt)
        cur = nxt
        if not cur:
            return []
    ends = [off for off in cur if align_up(off, 4) == L]
    sols = []
    for end in ends:
        # reconstruct up to `limit` variants: greedy single path per end for now
        path = []
        off = end
        for i in range(k, 0, -1):
            layer = layers[i]
            pred = layer[off]
            _pi, poff, inc = pred
            path.append(inc)
            off = poff
        path.reverse()
        sols.append([f for f, inc in zip(fields, path) if inc])
        if len(sols) >= limit:
            break
    return sols


def best_fit(cls, instances, pids, tb, L, verbose=False):
    td = tb.by_name(cls)
    if td < 0:
        return None, 'no metadata'
    fields = tb.fields_of(td)
    if any(f.kind in ('string', 'array') or (f.kind == 'struct' and _has_var(f)) for f in fields):
        return None, 'variable-size fields'
    sols = solve(fields, L)
    if not sols:
        return None, f'no layout sums to {L} (k={len(fields)})'
    scored = []
    for s in sols:
        bad, exact = score_layout(s, instances, pids)
        scored.append((bad, -exact, s))
    scored.sort(key=lambda x: (x[0], x[1]))
    bad, neg_exact, best = scored[0]
    return best, f'{len(sols)} solutions, best bad={bad} exact={-neg_exact}/{len(instances)}'


def _has_var(node):
    if node.kind in ('string', 'array'):
        return True
    return any(_has_var(c) for c in node.children)


if __name__ == '__main__':
    m = Meta()
    tb = TreeBuilder(m)
    con = sqlite3.connect(f'file:{DB}?mode=ro', uri=True)
    rows = con.execute("""SELECT cls, COUNT(DISTINCT size) ns, MIN(size), COUNT(*) n
                          FROM mb WHERE cls IS NOT NULL GROUP BY cls""").fetchall()
    fixed = [(c, lo) for c, ns, lo, n in rows if ns == 1]
    print('fixed-size classes:', len(fixed))
    probe = sys.argv[1] if len(sys.argv) > 1 else None
    targets = [(c, L) for c, L in fixed if c == probe] if probe else fixed[:int(sys.argv[2]) if len(sys.argv) > 2 else 20]
    for cls, L in targets:
        td = tb.by_name(cls)
        fields = tb.fields_of(td) if td >= 0 else []
        print(f'\n{cls}  L={L}  fields={len(fields)}')
        for f in fields:
            print(f'    {f.name:<28} {f.kind:<7} size={f.size:<3} align={f.align}')
        sols = solve(fields, L)
        print(f'  solutions: {len(sols)}')
        for s in sols[:3]:
            print('    ->', [f.name for f in s])
