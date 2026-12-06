"""Semantic validation of a candidate layout.

A layout that consumes every sample byte-exactly can still be *wrong*: drop two
PPtrs and the remaining fields shift onto the wrong offsets while the total size
still matches.  The bytes then decode into plausible-looking garbage --
`m_PreviousPriority: -1491291.8`, a bool that is 7, a negative unsigned int.

This module decodes a layout with type awareness and reports two counters:

  hard -- the value cannot be what the type says it is
          (non-finite float, dangling PPtr, string bytes that are not UTF-8)
  soft -- the value is legal but implausible
          (bool outside 0/1, negative unsigned, float magnitude > 1e6,
           denormal-sized float, control characters, path field without a slash)

Fitters should minimise (hard, soft) before they start counting dropped fields,
because dropping is always free and a "compact" wrong answer is worthless.
"""
import math
import struct

PRIM = {
    'bool': ('bool', 1),
    'char': ('<H', 2),
    'sbyte': ('<b', 1), 'byte': ('<B', 1),
    'short': ('<h', 2), 'ushort': ('<H', 2),
    'int': ('<i', 4), 'uint': ('<I', 4),
    'long': ('<q', 8), 'ulong': ('<Q', 8),
    'float': ('<f', 4), 'double': ('<d', 8),
    'System.IntPtr': ('<q', 8), 'System.UIntPtr': ('<Q', 8),
}

UNSIGNED = {'byte', 'ushort', 'uint', 'ulong', 'System.UIntPtr', 'char'}
FLOATS = {'float', 'double'}
PATHY = ('path', 'Path', 'AssetPath', 'assetPath', 'prefab', 'Prefab')


def align_up(x, a):
    if a <= 1:
        return x
    return (x + a - 1) // a * a


def _float_bad(v):
    if not math.isfinite(v):
        return 2, 0
    if abs(v) > 1e6:
        return 0, 2
    if v != 0.0 and abs(v) < 1e-6:
        return 0, 1
    return 0, 0


def decode(node, b, pos, ctx, depth=0):
    """Decode one field.  -> (pos, hard, soft, value)"""
    if depth > 10:
        return pos + node.size, 1, 0, None
    k = node.kind
    n = len(b)
    if k == 'prim':
        name = (node.cls or 'int').strip()
        fmt, sz = PRIM.get(name, ('<i', node.size or 4))
        if pos + sz > n:
            return n + 1, 1, 0, None
        raw = b[pos:pos + sz]
        if fmt == 'bool':
            v = raw[0]
            return pos + 1, 0, (0 if v in (0, 1) else 1), v
        v = struct.unpack(fmt, raw)[0]
        if name in FLOATS:
            h, s = _float_bad(v)
            return pos + sz, h, s, v
        if name in UNSIGNED and name != 'char' and v < 0:
            return pos + sz, 0, 2, v
        if name == 'char' and (v > 0x10FFFF or (v < 0x20 and v not in (9, 10, 13))):
            return pos + sz, 0, 1, v
        return pos + sz, 0, 0, v
    if k == 'string':
        if pos + 4 > n:
            return n + 1, 1, 0, None
        ln = struct.unpack_from('<i', b, pos)[0]
        if ln < 0 or ln > 8192 or pos + 4 + ln > n:
            return n + 1, 1, 0, None
        raw = b[pos + 4:pos + 4 + ln]
        try:
            s = raw.decode('utf-8')
        except UnicodeDecodeError:
            return n + 1, 1, 0, None
        soft = 0
        if any(ord(c) < 0x20 and c not in '\t\n\r' for c in s):
            soft += 1
        if ctx.get('pathy') and s and '/' not in s:
            soft += 1
        return align_up(pos + 4 + ln, 4), 0, soft, s
    if k == 'pptr':
        if pos + 12 > n:
            return n + 1, 1, 0, None
        fid, pid = struct.unpack_from('<iq', b, pos)
        hard = 0
        if pid not in (0, -1):
            if fid == 0:
                if pid not in ctx['pids']:
                    hard = 1
            else:
                target = ctx.get('pptr_target')
                if target is not None:
                    pids = target(fid)
                    if pids is not None and pid not in pids:
                        hard = 1
        soft = 0
        declared = (node.cls or '').rsplit('.', 1)[-1]
        class_of = ctx.get('class_of')
        if class_of is not None and declared not in ('', 'Object', 'Component', 'Behaviour',
                                                     'MonoBehaviour', 'ScriptableObject', 'GameObject'):
            actual = class_of(fid, pid)
            if actual and actual.rsplit('.', 1)[-1] != declared:
                soft = 1
        return pos + 12, hard, soft, (fid, pid)
    if k == 'typeref':
        if pos + 4 > n:
            return n + 1, 1, 0, None
        cnt = struct.unpack_from('<i', b, pos)[0]
        if cnt < 0 or cnt > 256:
            return n + 1, 1, 0, None
        p = pos + 4
        soft = 0
        for _ in range(cnt):
            for _ in range(3):
                if p + 4 > n:
                    return n + 1, 1, 0, None
                ln = struct.unpack_from('<i', b, p)[0]
                if ln < 0 or ln > 512 or p + 4 + ln > n:
                    return n + 1, 1, 0, None
                raw = b[p + 4:p + 4 + ln]
                try:
                    s = raw.decode('utf-8')
                except UnicodeDecodeError:
                    return n + 1, 1, 0, None
                if any(ord(ch) < 0x20 for ch in s):
                    soft += 1
                p = align_up(p + 4 + ln, 4)
        return p, 0, soft, None
    if k == 'opaque':
        return pos, 0, 0, None
    if k == 'polyarray':
        if pos + 4 > n:
            return n + 1, 1, 0, None
        cnt = struct.unpack_from('<i', b, pos)[0]
        if cnt < 0 or cnt > 8192:
            return n + 1, 1, 0, None
        # typed elements: length-prefixed class name, then that class' fields
        p = pos + 4
        typed = ctx.get('poly_resolve')
        if typed is not None and cnt <= 512:
            q = p
            soft = 0
            ok = True
            for _ in range(cnt):
                if q + 4 > n:
                    ok = False
                    break
                ln = struct.unpack_from('<i', b, q)[0]
                if ln < 0 or ln > 512 or q + 4 + ln > n:
                    ok = False
                    break
                try:
                    nm = b[q + 4:q + 4 + ln].decode('utf-8')
                except UnicodeDecodeError:
                    ok = False
                    break
                q = align_up(q + 4 + ln, 4)
                sub = typed(nm)
                if sub is None:
                    ok = False
                    break
                q, h, s2, _v = decode(sub, b, q, ctx, depth + 1)
                if h:
                    ok = False
                    break
                soft += s2
            if ok:
                return q, 0, soft, None
        # inline elements
        p = pos + 4
        for _ in range(cnt):
            p, h, _s, _v = decode(node.elem, b, p, ctx, depth + 1)
            if h:
                return n + 1, 1, 0, None
        return p, 0, 0, None
    if k == 'array':
        if pos + 4 > n:
            return n + 1, 1, 0, None
        cnt = struct.unpack_from('<i', b, pos)[0]
        if cnt < 0 or cnt > 4096:
            return n + 1, 1, 0, None
        p = pos + 4
        hard = soft = 0
        vals = []
        for _ in range(cnt):
            p, h, s, v = decode(node.elem, b, p, ctx, depth + 1)
            hard += h
            soft += s
            if p > n:
                return p, hard + 1, soft, None
            if depth == 0:
                vals.append(v)
        return p, hard, soft, (cnt, vals)
    if k == 'struct':
        p = align_up(pos, node.align)
        hard = soft = 0
        for ch in node.children:
            p = align_up(p, ch.align)
            p, h, s, _ = decode(ch, b, p, ctx, depth + 1)
            hard += h
            soft += s
            if p > n:
                return p, hard + 1, soft, None
        return p, hard, soft, None
    return pos + node.size, 1, 0, None


def score(fields, b, start, pids, pptr_target=None, class_of=None):
    """Decode every field of one object.  -> (hard, soft, exact_end)"""
    ctx = {'pids': pids}
    if pptr_target is not None:
        ctx['pptr_target'] = pptr_target
    if class_of is not None:
        ctx['class_of'] = class_of
    pos = start
    hard = soft = 0
    for f in fields:
        pos = align_up(pos, f.align)
        p, h, s, _ = decode(f, b, pos, ctx)
        hard += h
        soft += s
        if p > len(b):
            return hard + 2, soft, False
        pos = p
    exact = align_up(pos, 4) == len(b)
    return hard, soft, exact
