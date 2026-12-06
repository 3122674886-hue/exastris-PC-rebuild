"""Fit layouts using the streaming solver, then validate by decoding samples."""
import sys, os, json, collections, time
ROOT = r'D:\Desktop\ExAstris'
sys.path.insert(0, os.path.join(ROOT, 'work'))
from mdata import Meta
from tt_tree import TreeBuilder, dump_node
from tt_fit import decode_header, score_layout
from tt_stream import solve_stream, layout_of

SAMPLES = os.path.join(ROOT, 'out', 'p2', 'tt', 'samples.jsonl')
REPORT = os.path.join(ROOT, 'out', 'p2', 'tt', 'fit_report.json')


def load_samples():
    by = collections.defaultdict(list)
    for line in open(SAMPLES, encoding='utf-8'):
        r = json.loads(line)
        by[(r['cls'], r['ns'])].append(bytes.fromhex(r['hex']))
    return by


def main():
    m = Meta()
    tb = TreeBuilder.with_overrides(m, os.path.join(ROOT, 'work', 'tt_overrides.json'))
    samples = load_samples()
    only = sys.argv[1] if len(sys.argv) > 1 else None
    report = {}
    stats = collections.Counter()
    t0 = time.time()
    for (cls, ns), blobs in sorted(samples.items()):
        if only and cls != only:
            continue
        td = tb.resolve(cls, ns)
        if td < 0:
            stats['no metadata'] += 1
            continue
        fields = tb.fields_of(td)
        if not fields:
            # no serializable fields at all: the object must be bare
            ok = all(len(b) - (decode_header(b, None)[0] or 0) == 0 for b in blobs)
            stats['empty ok' if ok else 'empty bad'] += 1
            report[(ns + '.' + cls).lstrip('.')] = {'status': 'empty' if ok else 'empty_mismatch'}
            if only:
                print(f'{cls}: {len(fields)} fields, sizes {[len(b) for b in blobs]}')
            continue
        # anchor on the smallest instance: variant fields contribute least there
        blobs_sorted = sorted(blobs, key=len)
        anchor = blobs_sorted[0]
        start = decode_header(anchor, None)[0]
        if start is None:
            stats['bad header'] += 1
            continue
        # A layout has to be the same for every instance, so take the
        # intersection of the per-instance solution sets.
        sols = None
        per_instance = []
        for b in blobs_sorted:
            st = decode_header(b, None)[0]
            if st is None:
                continue
            s = set(solve_stream(fields, b, st, limit=4000))
            per_instance.append(s)
            sols = s if sols is None else (sols & s)
            if not sols:
                break
        sols = sorted(sols or [])
        if only:
            print(f'\n{cls} L={len(anchor)} start={start} fields={len(fields)} raw_solutions={len(sols)}')
            for i, f in enumerate(fields):
                print(f'   [{i:>2}] {f.name:<28} {f.kind:<6} size={f.size:<4} align={f.align}')
        if not sols:
            stats['no solution'] += 1
            report[(ns + '.' + cls).lstrip('.')] = {'status': 'no_solution', 'fields': len(fields), 'L': len(anchor)}
            continue
        scored = []
        for inc in sols[:200]:
            lay = layout_of(fields, inc)
            bad, exact = score_layout(lay, blobs, None)
            # among layouts that consume every sample exactly, keep the one
            # that drops the fewest fields: dropping is always available, so
            # an "exact" answer with most fields skipped explains nothing.
            scored.append((bad, -exact, -len(lay), inc))
        scored.sort(key=lambda x: (x[0], x[1], x[2]))
        bad, neg_exact, _neg_n, best = scored[0]
        lay = layout_of(fields, best)
        status = 'ok' if bad == 0 and -neg_exact == len(blobs) else ('weak' if bad <= 2 else 'poor')
        stats[status] += 1
        report[(ns + '.' + cls).lstrip('.')] = {
            'status': status, 'candidates': len(sols), 'bad': bad,
            'exact': -neg_exact, 'instances': len(blobs),
            'dropped': len(fields) - len(lay),
            'fields': [f.name for f in lay],
            'tree': [dump_node(f) for f in lay],
        }
        if only:
            print('  best:', [f.name for f in lay])
            print(f'  bad={bad} exact={-neg_exact}/{len(blobs)} candidates={len(sols)} -> {status}')
    print('\n', dict(stats), f'{time.time()-t0:.0f}s')
    if not only:
        with open(REPORT, 'w', encoding='utf-8') as f:
            json.dump(report, f, ensure_ascii=False, indent=1)
        print('wrote', REPORT)


if __name__ == '__main__':
    main()
