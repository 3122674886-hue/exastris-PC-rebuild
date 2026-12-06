"""Layout fitting against real payload bytes (v2).

Differences from the size-only solver:
  * the header length is read from each payload (object names are not always
    empty), so the field area starts at a per-instance offset;
  * a layout must fit *every* sampled instance of the class;
  * candidates are scored by decoding: impossible PPtrs, bogus string lengths
    and size mismatches are penalised, so a size-correct but wrong choice loses.

Usage:  python work/tt_fit2.py            # fit all classes, write report
        python work/tt_fit2.py <Class>    # inspect one class
"""
import sys, os, json, struct, collections, sqlite3
ROOT = r'D:\Desktop\ExAstris'
sys.path.insert(0, os.path.join(ROOT, 'work'))
from mdata import Meta
from tt_tree import TreeBuilder, align_up
from tt_fit import decode_field, decode_header, score_layout, solve, _has_var

DB = os.path.join(ROOT, 'out', 'p2', 'exastris.sqlite')
SAMPLES = os.path.join(ROOT, 'out', 'p2', 'tt', 'samples.jsonl')
REPORT = os.path.join(ROOT, 'out', 'p2', 'tt', 'fit_report.json')


def load_samples():
    by = collections.defaultdict(list)
    for line in open(SAMPLES, encoding='utf-8'):
        r = json.loads(line)
        by[(r['cls'], r['ns'])].append(bytes.fromhex(r['hex']))
    return by


def field_start(b):
    start, bad, _name = decode_header(b, None)
    return start if start is not None else None


def solve_multi(fields, starts_and_L, limit=400):
    """Find include/skip choices that end exactly at L for every instance."""
    sols = None
    for start, L in starts_and_L:
        s = solve(fields, L, start=start, limit=limit)
        if not s:
            return []
        key = [tuple(id(f) for f in sol) for sol in s]
        if sols is None:
            sols = dict(zip(key, s))
        else:
            sols = {k: v for k, v in sols.items() if k in set(key)}
        if not sols:
            return []
    return list(sols.values())


def main():
    m = Meta()
    tb = TreeBuilder(m)
    samples = load_samples()
    print('classes with samples:', len(samples))

    only = sys.argv[1] if len(sys.argv) > 1 else None
    report = {}
    stats = collections.Counter()
    for (cls, ns), blobs in sorted(samples.items()):
        if only and cls != only:
            continue
        td = tb.resolve(cls, ns)
        if td < 0:
            stats['no metadata'] += 1
            continue
        fields = tb.fields_of(td)
        starts = [(field_start(b), len(b)) for b in blobs]
        if any(s[0] is None for s in starts):
            stats['bad header'] += 1
            continue
        uniq = sorted(set(starts))
        sols = solve_multi(fields, uniq)
        if only:
            print(f'\n{cls}  L={uniq[0][1]}  start={uniq[0][0]}  fields={len(fields)}  solutions={len(sols)}')
            for f in fields:
                print(f'    {f.name:<30} {f.kind:<8} size={f.size:<4} align={f.align}')
            for s in sols[:6]:
                print('   cand:', [f.name for f in s])
        if not sols:
            stats['no solution'] += 1
            report[f'{ns}.{cls}'] = {'status': 'no_solution', 'fields': len(fields)}
            continue
        scored = []
        for s in sols:
            bad, exact = score_layout(s, blobs, None)
            scored.append((bad, -exact, s))
        scored.sort(key=lambda x: (x[0], x[1]))
        bad, neg_exact, best = scored[0]
        status = 'ok' if bad == 0 and -neg_exact == len(blobs) else ('weak' if bad <= 1 else 'poor')
        stats[status] += 1
        report[f'{ns}.{cls}'] = {
            'status': status, 'candidates': len(sols), 'bad': bad,
            'exact': -neg_exact, 'instances': len(blobs),
            'fields': [f.name for f in best],
        }
        if only:
            print('  best:', [f.name for f in best], 'bad', bad, 'exact', -neg_exact, '/', len(blobs))

    if not only:
        print('\n', dict(stats))
        with open(REPORT, 'w', encoding='utf-8') as f:
            json.dump(report, f, ensure_ascii=False, indent=1)
        print('wrote', REPORT)


if __name__ == '__main__':
    main()
