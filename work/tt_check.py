"""First validation pass: does an "all serializable fields" layout reproduce the
observed object sizes?

For every MonoBehaviour class we know (a) its metadata field list and (b) the
byte sizes of its actual instances.  Classes whose instances all share one size
are the cleanest test: payload = 32-byte header (empty name) + fields.
"""
import sys, os, json, sqlite3, collections
ROOT = r'D:\Desktop\ExAstris'
sys.path.insert(0, os.path.join(ROOT, 'work'))
from mdata import Meta
from tt_tree import TreeBuilder, align_up

DB = os.path.join(ROOT, 'out', 'p2', 'exastris.sqlite')
HEADER = 32


def main():
    m = Meta()
    tb = TreeBuilder(m)
    con = sqlite3.connect(f'file:{DB}?mode=ro', uri=True)
    bycls = collections.defaultdict(list)
    for cls, size, c in con.execute("""SELECT cls, size, COUNT(*) FROM mb
                                       WHERE cls IS NOT NULL GROUP BY cls, size"""):
        bycls[cls].append((size, c))

    fixed = {c: v[0][0] for c, v in bycls.items() if len(v) == 1}
    print(f'classes {len(bycls)}, fixed-size {len(fixed)}')

    ok, bad = [], []
    for cls, obs in sorted(fixed.items(), key=lambda kv: kv[1]):
        td = tb.by_name(cls)
        if td < 0:
            bad.append((cls, obs, 'class not in metadata'))
            continue
        fields = tb.fields_of(td)
        size, _align = 0, 1
        from tt_tree import layout
        size, _ = layout(fields)
        pred = align_up(HEADER + size, 4)
        if pred == obs:
            ok.append((cls, obs, len(fields)))
        else:
            bad.append((cls, obs, f'pred {pred} fields {len(fields)}'))
    print(f'\nexact size match: {len(ok)}/{len(fixed)}')
    print('\n--- matches (sample) ---')
    for cls, obs, nf in ok[:10]:
        print(f'  {obs:>5}B {nf:>2}f {cls}')
    print('\n--- mismatches (first 30, closest first) ---')
    for cls, obs, why in sorted(bad, key=lambda x: abs(int(str(x[2]).split()[1]) - x[1]) if str(x[2]).startswith('pred') else 999)[:30]:
        print(f'  obs {obs:>5} {why:<28} {cls}')


if __name__ == '__main__':
    main()
