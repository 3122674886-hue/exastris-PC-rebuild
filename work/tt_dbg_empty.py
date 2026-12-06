import json, os, sqlite3, collections
ROOT = r'D:\Desktop\ExAstris'
rep = json.load(open(os.path.join(ROOT, 'out', 'p2', 'tt', 'fit_report.json'), encoding='utf-8'))
con = sqlite3.connect(f'file:{os.path.join(ROOT,"out","p2","exastris.sqlite")}?mode=ro', uri=True)
cnt = {(c, n or ''): k for c, n, k in con.execute('select cls, ns, count(*) from mb group by cls, ns')}
rows = []
for key, v in rep.items():
    if v['status'] in ('empty', 'empty_mismatch'):
        rows.append((v.get('objs', 0), key, v['status']))
for n, key, st in sorted(rows, reverse=True)[:14]:
    print(f'{n:>6} {st:<15} {key}')
