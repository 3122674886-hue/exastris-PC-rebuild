import json, os, sqlite3, collections
ROOT = r'D:\Desktop\ExAstris'
rep = json.load(open(os.path.join(ROOT, 'out', 'p2', 'tt', 'fit_report.json'), encoding='utf-8'))
db = sqlite3.connect(os.path.join(ROOT, 'out', 'p2', 'exastris.sqlite'))
cnt = {f'{ns}.{cls}'.lstrip('.'): n for cls, ns, n in
       db.execute('select cls, ns, count(*) from mb group by cls, ns')}
tot = sum(cnt.values())
by = collections.Counter(); byc = collections.Counter()
for key, n in cnt.items():
    st = rep.get(key, {}).get('status', 'no_sample')
    by[st] += n; byc[st] += 1
print(f'mb objects {tot}, classes {len(cnt)}, report entries {len(rep)}')
for st, n in by.most_common():
    print(f'  {st:<16} {n:>7} objs {100*n/tot:5.1f}%   {byc[st]:>4} classes')

# a `gap` layout only types part of the record; report how much is left unknown,
# object-weighted, so a big number here reads as a warning rather than a win
gap_objs = gap_bytes = 0
for key, n in cnt.items():
    rec = rep.get(key) or {}
    if rec.get('status') not in ('gap', 'gap_partial'):
        continue
    gap_objs += n
    gap_bytes += (rec.get('gap') or 0) * n
if gap_objs:
    print(f'  gap classes: {gap_objs} objs, mean unexplained {gap_bytes / gap_objs:.0f} B/object')
print('\ntop classes not ok:')
for key, n in sorted(cnt.items(), key=lambda kv: -kv[1])[:25]:
    st = rep.get(key, {}).get('status', 'no_sample')
    if st not in ('ok', 'empty'):
        print(f'  {n:>6} {st:<16} {key}')
