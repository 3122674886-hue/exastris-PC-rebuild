"""Layout fitting with permutation tolerance.

Plain order-preserving search cannot explain classes whose TypeTree order
differs from the metadata order (typically two neighbouring lists where the
first is empty, so the swap is invisible).  This pass allows a bounded number
of out-of-order picks and keeps the include sequence that survives every
sampled instance of the class.
"""
import sys, os, json, collections, time
ROOT = r'D:\Desktop\ExAstris'
sys.path.insert(0, os.path.join(ROOT, 'work'))
from mdata import Meta
from tt_tree import TreeBuilder, dump_node
from tt_fit import decode_header, score_layout
from tt_drop import search_perm

SAMPLES = os.path.join(ROOT, 'out', 'p2', 'tt', 'samples.jsonl')
REPORT = os.path.join(ROOT, 'out', 'p2', 'tt', 'fit_report.json')


def load_samples():
    by = collections.defaultdict(list)
    for line in open(SAMPLES, encoding='utf-8'):
        r = json.loads(line)
        by[(r['cls'], r['ns'])].append(bytes.fromhex(r['hex']))
    return by


def fit(tb, cls, ns, blobs, drop_budget=4, window=2, max_ooo=2):
    td = tb.resolve(cls, ns)
    if td < 0:
        return None, 'no_metadata', None
    fields = tb.fields_of(td)
    if not fields:
        ok = all(decode_header(b, None)[0] == len(b) for b in blobs)
        return ('empty' if ok else 'empty_mismatch'), None, []
    common = None
    for b in blobs:
        st = decode_header(b, None)[0]
        if st is None:
            return None, 'bad_header', fields
        sols = {}
        for ooo, route in search_perm(fields, b, st, drop_budget, window, max_ooo, limit=400):
            seq = tuple(fi for fi, inc in route if inc)
            sols[seq] = min(sols.get(seq, 99), ooo)
        common = sols if common is None else {k: max(v, sols[k]) for k, v in common.items() if k in sols}
        if not common:
            return None, 'no_common_layout', fields
    best = None
    for seq, ooo in common.items():
        lay = [fields[i] for i in seq]
        bad, exact = score_layout(lay, blobs, None)
        key = (bad, -exact, ooo)
        if best is None or key < best[0]:
            best = (key, lay)
    (bad, neg, _ooo), lay = best
    if bad == 0 and -neg == len(blobs):
        status = 'ok'
    elif bad <= 2:
        status = 'weak'
    else:
        status = 'poor'
    return status, status, lay


def main():
    db = os.path.join(ROOT, 'out', 'p2', 'exastris.sqlite')
    import sqlite3
    con = sqlite3.connect(f'file:{db}?mode=ro', uri=True)
    counts = {(cls, ns or ''): n for cls, ns, n in
              con.execute('select cls, ns, count(*) from mb group by cls, ns')}
    m = Meta(); tb = TreeBuilder.with_overrides(m, os.path.join(ROOT, 'work', 'tt_overrides.json'))
    samples = load_samples()
    only = sys.argv[1] if len(sys.argv) > 1 else None
    report = {}
    if not only:
        try:
            report = json.load(open(REPORT, encoding='utf-8'))
        except Exception:
            report = {}
    stats = collections.Counter()
    t0 = time.time()
    todo = [k for k in samples if not only or k[0] == only]
    for cls, ns in sorted(todo):
        if only is None and report.get((ns + '.' + cls).lstrip('.'), {}).get('status') in (
                'ok', 'weak', 'empty', 'empty ok'):
            continue
        status, why, lay = fit(tb, cls, ns, samples[(cls, ns)])
        st = status or why
        stats[st] += 1
        report[(ns + '.' + cls).lstrip('.')] = {
            'status': st,
            'fields': [f.name for f in (lay or [])],
            'tree': [dump_node(f) for f in (lay or [])],
            'objs': counts.get((cls, ns), 0),
        }
        if only:
            print(f'{cls}: {st}  ({time.time()-t0:.1f}s)')
            for f in (lay or []):
                print(f'   {f.name:<30} {f.kind:<6} size={f.size:<4} align={f.align}')
    print(dict(stats), f'{time.time()-t0:.0f}s')
    if not only:
        json.dump(report, open(REPORT, 'w', encoding='utf-8'), ensure_ascii=False, indent=1)
        print('wrote', REPORT)


if __name__ == '__main__':
    main()
