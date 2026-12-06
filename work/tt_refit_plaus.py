"""Re-pick the field subset for classes whose decoded values look impossible.

`tt_fit6` ranks candidate layouts by byte fit only: how many samples the layout
explains, then how many leading fields it keeps.  Two different field subsets can
consume the same bytes - an `int UID` and a `float samples` are both 4 bytes - and the
fitter has no way to tell which one the class actually serialises.  `tt_field_audit.py`
shows the damage: 15.3% of samples contain a float bit-pattern read as an int.

This pass keeps the byte layout fixed and asks a different question: among the subsets
that decode the class' samples *exactly*, which one produces the fewest impossible
values?  Only classes the audit flags are touched, and an entry is replaced only when
the new layout is strictly more plausible.

    python work/tt_refit_plaus.py --dry        # report only
    python work/tt_refit_plaus.py --apply
"""
import argparse
import collections
import json
import os
import sys

ROOT = r'D:\Desktop\ExAstris'
for p in (os.path.join(ROOT, 'work'),):
    if p not in sys.path:
        sys.path.insert(0, p)
import tt_decode as D          # noqa: E402
import tt_fit6 as F6           # noqa: E402
import tt_sem as S             # noqa: E402
import tt_field_audit as AUD   # noqa: E402

TT = os.path.join(ROOT, 'out', 'p2', 'tt', 'typetree.json')
SAMPLES = os.path.join(ROOT, 'out', 'p2', 'tt', 'samples.jsonl')
FLOATS = ('float', 'double', 'half')
INTS = ('int', 'uint', 'short', 'ushort', 'long', 'ulong', 'byte', 'sbyte')
CTX = {}

# int values that are really a float's bit pattern for 0.001 .. 1e4
BITLO, BITHI = 0x3A83126F, 0x461C4000


def ctx():
    if not CTX:
        import sqlite3
        m = F6.Meta()
        tb = F6.TreeBuilder.with_overrides(m, os.path.join(ROOT, 'work', 'tt_overrides.json'))
        pids = F6.Pids()
        CTX.update(tb=tb, pids=pids,
                   ext=F6.Externals(pids),
                   con=sqlite3.connect('file:%s?mode=ro' % os.path.join(ROOT, 'out', 'p2', 'exastris.sqlite'), uri=True))
        F6.set_resolver(F6.make_poly_resolver(tb))
    return CTX


def badval(node, v, name):
    t = (node.cls or '').strip()
    if node.kind == 'prim':
        if t in FLOATS and isinstance(v, (int, float)) and not isinstance(v, bool):
            if v != 0 and abs(v) < 1e-30:
                return 1
            if isinstance(v, float) and (v != v or v in (float('inf'), float('-inf'))):
                return 1
        elif t in INTS and isinstance(v, int) and not isinstance(v, bool):
            if abs(v) > 10 ** 7 and not any(h in (name or '').lower() for h in AUD.MASK_HINT):
                return 1 if (BITLO <= abs(v) <= BITHI) else 1
    elif node.kind == 'struct' and isinstance(v, dict):
        n = 0
        for k2, v2 in v.items():
            if isinstance(v2, (int, float)) and v2 != 0 and abs(v2) < 1e-30:
                n += 1
        return n
    return 0


def layout_plaus(lay, blob):
    start, bad, _ = F6.decode_header(blob, None)
    if start is None:
        return 999
    pos = start
    hits = 0
    for f in lay:
        from tt_tree import align_up
        pos = align_up(pos, f.align)
        p, _h, _s, v = S.decode(f, blob, pos, {'pids': set()})
        if p > len(blob):
            return 999
        hits += badval(f, v, f.name)
        pos = p
    return hits


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--apply', action='store_true')
    ap.add_argument('--dry', action='store_true')
    ap.add_argument('--classes', type=int, default=0, help='limit (0 = all flagged)')
    a = ap.parse_args()
    tt = json.load(open(TT, encoding='utf-8'))
    samples = collections.defaultdict(list)
    for line in open(SAMPLES, encoding='utf-8'):
        r = json.loads(line)
        samples[(r['cls'], r['ns'] or '')].append(bytes.fromhex(r['hex']))
    c = ctx()

    # which classes the audit flags
    flagged = []
    for key, v in tt.items():
        fields = v.get('fields') or []
        if not fields or v.get('variants'):
            continue
        cls = key.split('.')[-1]
        ns = key[:-len(cls) - 1] if key.endswith('.' + cls) else ''
        blobs = samples.get((cls, ns), [])
        if not blobs:
            continue
        try:
            hits = sum(1 for b in blobs if AUD.walk_hits(fields, b))
        except Exception:
            continue
        if hits:
            flagged.append((key, cls, ns, blobs, hits))
    print('flagged classes: %d' % len(flagged))
    if a.classes:
        flagged = flagged[:a.classes]

    improved = 0
    total_gain = 0
    for key, cls, ns, blobs, before_hits in flagged:
        td = c['tb'].resolve(cls, ns)
        if td < 0:
            continue
        meta = c['tb'].fields_of(td)
        if not meta:
            continue
        sets = []
        usable = []
        for b in blobs:
            st = F6.decode_header(b, None)[0]
            if st is None:
                continue
            s = set(F6.solve_stream(meta, b, st, limit=4000))
            if not s:
                continue
            sets.append(s)
            usable.append(b)
        if not sets:
            continue
        common = set.intersection(*sets) if len(sets) > 1 else sets[0]
        if not common:
            continue
        best = None
        for inc in list(common)[:3000]:
            lay = F6.layout_of(meta, inc)
            # must still consume every sample exactly
            ok = True
            for b in usable:
                st = F6.decode_header(b, None)[0]
                h, _s, ex = S.score(lay, b, st, set())
                if h or not ex:
                    ok = False
                    break
            if not ok:
                continue
            plaus = sum(layout_plaus(lay, b) for b in usable)
            dropped = len(meta) - len(lay)
            cand = (plaus, dropped, inc, lay)
            if best is None or cand[:2] < best[:2]:
                best = cand
        if best is None:
            continue
        cur = tt[key]['fields']
        cur_plaus = 0
        for b in usable:
            cur_plaus += _cur_plaus(cur, b)
        # `badval` scores individual values, tt_field_audit scores whole samples: a
        # candidate can win on the former and lose on the latter (that is how
        # VegetationChangePriorityOnBounds went from 0 to 2 flagged samples).  The
        # acceptance run is the audit, so never take a candidate that regresses it.
        cur_bad = _audit_bad(cur, usable)
        best_bad = _audit_bad([F6.dump_node(f) for f in best[3]], usable)
        if best_bad > cur_bad:
            print('   skip %-49s audit %d -> %d samples flagged'
                  % (key, cur_bad, best_bad))
            continue
        if best[0] < cur_plaus:
            improved += 1
            total_gain += cur_plaus - best[0]
            print('   %-50s plaus %d -> %d  (fields %d -> %d)'
                  % (key, cur_plaus, best[0], len(cur), len(best[3])))
            if a.apply:
                tt[key]['fields'] = [F6.dump_node(f) for f in best[3]]
                tt[key]['size'] = F6.tree_size(best[3]) if hasattr(F6, 'tree_size') else tt[key]['size']
                tt[key]['refit'] = 'plaus'
    print('improved: %d, implausible values removed: %d' % (improved, total_gain))
    if a.apply and improved:
        json.dump(tt, open(TT, 'w', encoding='utf-8'), ensure_ascii=False, indent=1)
        print('wrote', TT)


def _audit_bad(fields, blobs):
    """Number of samples tt_field_audit would flag with this layout."""
    n = 0
    for b in blobs:
        try:
            if AUD.walk_hits(fields, b):
                n += 1
        except Exception:
            n += 1
    return n


def _cur_plaus(fields, blob):
    """Plausibility of the tree as currently stored (dict nodes)."""
    try:
        v = D.decode_object(blob, fields)
    except Exception:
        return 999
    hits = []
    AUD.walk(fields, v, '', hits)
    return len(hits)


if __name__ == '__main__':
    main()
