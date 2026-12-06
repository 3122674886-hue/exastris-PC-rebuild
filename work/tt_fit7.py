"""Second pass over the classes the order-preserving fitter gave up on.

`tt_fit6` assumes Unity writes the fields in declaration order.  Some classes
clearly do not (LocomotionState_RootMotionTurn, SceneItemSpawnNode), so this pass
re-runs only the `no_solution` ones through `tt_perm.solve_perm`, which is free
to place the fields in any order as long as the bytes tile exactly.

    python work/tt_fit7.py            # measure, write out/p2/tt/fit_report_perm.json
"""
import collections
import json
import os
import sys
import time

ROOT = r'D:\Desktop\ExAstris'
for p in (os.path.join(ROOT, 'work'), os.path.join(ROOT, 'pylibs')):
    if p not in sys.path:
        sys.path.insert(0, p)

from mdata import Meta
from tt_tree import TreeBuilder
from tt_fit import decode_header
import tt_fit6
from tt_perm import solve_perm, layout_of_order
import tt_sem

REPORT = os.path.join(ROOT, 'out', 'p2', 'tt', 'fit_report.json')
OUT = os.path.join(ROOT, 'out', 'p2', 'tt', 'fit_report_perm.json')


def main():
    report = json.load(open(REPORT, encoding='utf-8'))
    todo = {k: v for k, v in report.items() if v.get('status') == 'no_solution'}
    print(f'no_solution classes: {len(todo)}')

    m = Meta()
    tb = TreeBuilder.with_overrides(m, os.path.join(ROOT, 'work', 'tt_overrides.json'))
    samples = tt_fit6.load_samples()
    pids_of = tt_fit6.Pids()
    ext_of = tt_fit6.Externals(pids_of)

    by_key = {(ns + '.' + cls).lstrip('.'): (cls, ns) for (cls, ns) in samples}
    stats = collections.Counter()
    out = {}
    t0 = time.time()
    for key, rec in sorted(todo.items()):
        if key not in by_key:
            stats['no sample'] += 1
            continue
        cls, ns = by_key[key]
        td = tb.resolve(cls, ns)
        if td < 0:
            stats['no metadata'] += 1
            continue
        fields = tb.fields_of(td)
        pairs = sorted(samples[(cls, ns)], key=lambda t: len(t[0]))
        per_sample = []
        for b, s, prod in pairs:
            st = decode_header(b, None)[0]
            if st is None:
                continue
            orders = solve_perm(fields, b, st, limit=40)
            if orders:
                per_sample.append((b, s, prod, orders))
        if not per_sample:
            stats['perm no solution'] += 1
            continue
        # the same field order has to explain (nearly) every sample
        cnt = collections.Counter()
        for _b, _s, _p, orders in per_sample:
            for o in orders:
                cnt[tuple(i for i, _pos in o)] += 1
        best, support = cnt.most_common(1)[0]
        usable = [(b, s, p) for b, s, p, orders in per_sample
                  if any(tuple(i for i, _pos in o) == best for o in orders)]
        order = [(i, None) for i in best]
        lay = layout_of_order(fields, order)
        hard = soft = exact = 0
        for b, s, prod in usable:
            st = decode_header(b, None)[0]
            resolver = ext_of.resolver(s) if s else None
            c_of = ext_of.class_of(s) if s else None
            h, so, ex = tt_sem.score(lay, b, st, pids_of(s) if s else set(), resolver, c_of)
            hard += h
            soft += so
            exact += 1 if (ex and h == 0) else 0
        if hard == 0 and exact == len(usable):
            status = 'ok' if support == len(per_sample) else 'partial'
        else:
            status = 'poor'
        stats[status] += 1
        out[key] = {
            'status': status, 'hard': hard, 'soft': soft, 'exact': exact,
            'instances': len(usable), 'sampled': len(pairs), 'reordered': True,
            'order': [fields[i].name for i in best],
            'fields': [f.name for f in lay],
            'tree': [tt_fit6.dump_node(f) for f in lay],
        }
    json.dump(out, open(OUT, 'w', encoding='utf-8'), ensure_ascii=False, indent=1)
    print(' ', dict(stats), f'{time.time() - t0:.0f}s ->', OUT)


if __name__ == '__main__':
    main()
