"""Run the layout solver over every fixed-size MonoBehaviour class and report
how well the candidate field set can explain the real byte sizes.
"""
import sys, os, sqlite3, collections, time
ROOT = r'D:\Desktop\ExAstris'
sys.path.insert(0, os.path.join(ROOT, 'work'))
from mdata import Meta
from tt_tree import TreeBuilder
from tt_fit import solve, DB, _has_var

def main():
    m = Meta()
    tb = TreeBuilder(m)
    con = sqlite3.connect(f'file:{DB}?mode=ro', uri=True)
    bycls = collections.defaultdict(list)
    for cls, ns, size, c in con.execute("""SELECT cls, ns, size, COUNT(*) FROM mb
                                          WHERE cls IS NOT NULL GROUP BY cls, ns, size"""):
        bycls[(cls, ns or '')].append((size, c))
    fixed = {k: v[0][0] for k, v in bycls.items() if len(v) == 1}
    print(f'classes {len(bycls)}  fixed-size {len(fixed)}')

    stats = collections.Counter()
    zero, unique, many, var, nometa = [], [], [], [], []
    t0 = time.time()
    for (cls, ns), L in sorted(fixed.items(), key=lambda kv: kv[1]):
        td = tb.resolve(cls, ns)
        if td < 0:
            nometa.append(cls)
            stats['no metadata'] += 1
            continue
        fields = [f for f in tb.fields_of(td)]
        if any(f.kind in ('string', 'array') or _has_var(f) for f in fields):
            var.append(cls)
            stats['variable fields'] += 1
            continue
        sols = solve(fields, L, limit=50)
        if not sols:
            zero.append((cls, L, len(fields)))
            stats['0 solutions'] += 1
        elif len(sols) == 1:
            unique.append((cls, L, len(fields), sols[0]))
            stats['1 solution'] += 1
        else:
            many.append((cls, L, len(fields), len(sols)))
            stats['>1 solution'] += 1
    print(f'\nsolved in {time.time()-t0:.1f}s')
    for k, v in stats.most_common():
        print(f'  {k:<18} {v}')

    print('\n--- classes where no subset of fields fits the size ---')
    for cls, L, k in zero[:20]:
        print(f'  L={L:<6} k={k:<3} {cls}')
    print('\n--- variable-size classes (strings/arrays, need byte scoring) ---')
    for cls in var[:10]:
        print('  ', cls)
    print('\n--- unique solutions (sample) ---')
    for cls, L, k, sol in unique[:12]:
        print(f'  L={L:<5} k={k:<2} {cls}: ' + ', '.join(f.name for f in sol))

if __name__ == '__main__':
    main()
