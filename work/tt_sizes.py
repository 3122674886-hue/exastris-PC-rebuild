import sqlite3, collections, sys
DB = r'D:\Desktop\ExAstris\out\p2\exastris.sqlite'
con = sqlite3.connect(f'file:{DB}?mode=ro', uri=True)
rows = con.execute("""SELECT cls, size, COUNT(*) FROM mb WHERE cls IS NOT NULL
                      GROUP BY cls, size""").fetchall()
bycls = collections.defaultdict(list)
for cls, size, c in rows:
    bycls[cls].append((size, c))
tot = sum(c for v in bycls.values() for _, c in v)
print('classes', len(bycls), 'instances', tot)
fixed = [(c, v) for c, v in bycls.items() if len(v) == 1]
print('classes with a single size:', len(fixed))
print('\n--- smallest fixed-size classes ---')
for cls, v in sorted(fixed, key=lambda kv: kv[1][0][0])[:25]:
    print(f'  {v[0][0]:>5} B x{v[0][1]:>6}  {cls}')
print('\n--- classes with widest size spread (likely arrays/strings) ---')
for cls, v in sorted(bycls.items(), key=lambda kv: -len(kv[1]))[:10]:
    sizes = sorted(s for s, _ in v)
    print(f'  {cls:<50} {len(v):>4} distinct sizes, min {sizes[0]}, max {sizes[-1]}, n={sum(c for _, c in v)}')
print('\n--- specific classes ---')
for probe in ('UIBindText', 'HGLodGroup', 'Blackboard', 'SnapDownTool', 'WayPoint'):
    v = bycls.get(probe)
    if not v:
        continue
    sizes = sorted(v)
    print(f'  {probe}: {len(v)} distinct, min {sizes[0][0]}, max {sizes[-1][0]}, '
          f'count {sum(c for _, c in v)}, top {sorted(v, key=lambda x: -x[1])[:5]}')
