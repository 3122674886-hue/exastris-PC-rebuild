"""Probe: does a gap-tolerant solve explain a class that the exact solver cannot?"""
import sys, os, json, collections

ROOT = r'D:\Desktop\ExAstris'
for p in (os.path.join(ROOT, 'work'), os.path.join(ROOT, 'pylibs')):
    if p not in sys.path:
        sys.path.insert(0, p)

from mdata import Meta
from tt_tree import TreeBuilder
from tt_fit import decode_header
from tt_gap import solve_gap, includes_of, gaps_of


def main():
    cls = sys.argv[1]
    per = int(sys.argv[2]) if len(sys.argv) > 2 else 6
    max_gap = int(sys.argv[3]) if len(sys.argv) > 3 else 48
    m = Meta()
    tb = TreeBuilder.with_overrides(m, os.path.join(ROOT, 'work', 'tt_overrides.json'))
    rows = [json.loads(l) for l in open(os.path.join(ROOT, 'out', 'p2', 'tt', 'samples.jsonl'), encoding='utf-8')]
    rows = [r for r in rows if r['cls'] == cls][:per]
    if not rows:
        print('no samples for', cls)
        return
    td = tb.resolve(cls, rows[0]['ns'])
    fields = tb.fields_of(td)
    print(f'{cls}: {len(fields)} fields, samples {[r["size"] for r in rows]}')
    inter = None
    for r in rows:
        blob = bytes.fromhex(r['hex'])
        start = decode_header(blob, None)[0]
        sols = solve_gap(fields, blob, start, max_gap=max_gap)
        keys = {}
        for gap, acts in sols:
            keys.setdefault(includes_of(acts), gap)
        print(f'  size {r["size"]}: {len(sols)} solutions, {len(keys)} distinct include-sets, '
              f'min gap {min((g for g in keys.values()), default=None)}')
        inter = set(keys) if inter is None else (inter & set(keys))
        if not inter:
            print('  intersection empty')
            return
    print('  common include-sets:', len(inter))
    fields_names = [f.name for f in fields]
    for inc in list(inter)[:3]:
        names = [n for n, i in zip(fields_names, inc) if i]
        print('   keep', len(names), 'of', len(fields_names), '->', names[:8], '...')
    # How many fields does the best common solution keep?
    best = max(inter, key=lambda inc: sum(inc))
    print('  best kept:', sum(best), '/', len(fields), [n for n, i in zip(fields_names, best) if i][:12])


if __name__ == '__main__':
    main()
