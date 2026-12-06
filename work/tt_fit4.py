"""Layout fitting, drop-first variant.

The exhaustive stream solver enumerates solutions in byte order and truncates on
complex classes (thousands of equally-sized paths), which loses the true layout.
This variant enumerates include-first with a small drop budget instead, so the
"almost everything is serialized" case is found immediately, and intersects the
candidate sets across sampled instances of the same class.
"""
import sys, os, json, collections, time
ROOT = r'D:\Desktop\ExAstris'
sys.path.insert(0, os.path.join(ROOT, 'work'))
from mdata import Meta
from tt_tree import TreeBuilder
from tt_fit import decode_header, score_layout
from tt_drop import search_layouts

SAMPLES = os.path.join(ROOT, 'out', 'p2', 'tt', 'samples.jsonl')
REPORT = os.path.join(ROOT, 'out', 'p2', 'tt', 'fit_report.json')


def load_samples():
    by = collections.defaultdict(list)
    for line in open(SAMPLES, encoding='utf-8'):
        r = json.loads(line)
        by[(r['cls'], r['ns'])].append(bytes.fromhex(r['hex']))
    return by


def fit_class(tb, cls, ns, blobs, budget=8, limit=400):
    td = tb.resolve(cls, ns)
    if td < 0:
        return None, 'no_metadata', []
    fields = tb.fields_of(td)
    if not fields:
        ok = all(len(b) == (decode_header(b, None)[0] or -1) for b in blobs)
        return ('empty' if ok else 'empty_mismatch'), ('empty' if ok else 'empty_mismatch'), []
    common = None
    for b in blobs:
        st = decode_header(b, None)[0]
        if st is None:
            return None, 'bad_header', fields
        sols = {inc for _d, inc in search_layouts(fields, b, st, budget=budget, limit=limit)}
        common = sols if common is None else (common & sols)
        if not common:
            # widen the budget once before giving up
            sols = {inc for _d, inc in search_layouts(fields, b, st, budget=budget * 2, limit=limit * 4)}
            common = sols if common is None else (common & sols)
            if not common:
                return None, 'no_common_layout', fields
    scored = []
    for inc in common:
        lay = [f for f, i in zip(fields, inc) if i]
        bad, exact = score_layout(lay, blobs, None)
        scored.append((bad, -exact, inc.count(False), lay))
    scored.sort(key=lambda x: (x[0], x[1], x[2]))
    bad, neg_exact, drops, lay = scored[0]
    status = 'ok' if bad == 0 and -neg_exact == len(blobs) else ('weak' if bad <= 2 else 'poor')
    return status, status, lay


def main():
    m = Meta()
    tb = TreeBuilder(m)
    samples = load_samples()
    only = sys.argv[1] if len(sys.argv) > 1 else None
    report, stats = {}, collections.Counter()
    t0 = time.time()
    for (cls, ns), blobs in sorted(samples.items()):
        if only and cls != only:
            continue
        status, why, lay = fit_class(tb, cls, ns, blobs)
        stats[status or why] += 1
        report[(ns + '.' + cls).lstrip('.')] = {
            'status': status or why,
            'fields': [f.name for f in (lay or [])],
        }
        if only:
            print(f'{cls}: {status or why}')
            td = tb.resolve(cls, ns)
            for f in (tb.fields_of(td) if td >= 0 else []):
                mark = 'KEEP' if any(f is g for g in (lay or [])) else 'drop'
                print(f'   {mark} {f.name:<28} {f.kind:<6} size={f.size:<4} align={f.align}')
    print('\n', dict(stats), f'{time.time()-t0:.0f}s')
    if not only:
        with open(REPORT, 'w', encoding='utf-8') as f:
            json.dump(report, f, ensure_ascii=False, indent=1)
        print('wrote', REPORT)


if __name__ == '__main__':
    main()
