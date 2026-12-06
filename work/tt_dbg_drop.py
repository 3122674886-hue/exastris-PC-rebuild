import sys, os, json, collections, time
ROOT = r'D:\Desktop\ExAstris'
sys.path.insert(0, os.path.join(ROOT, 'work'))
from mdata import Meta
from tt_tree import TreeBuilder
from tt_fit import decode_header, score_layout
from tt_drop import search_layouts, solve_multi_instance

SAMPLES = os.path.join(ROOT, 'out', 'p2', 'tt', 'samples.jsonl')
blobs = collections.defaultdict(list)
for line in open(SAMPLES, encoding='utf-8'):
    r = json.loads(line)
    blobs[(r['cls'], r['ns'])].append(bytes.fromhex(r['hex']))

m = Meta(); tb = TreeBuilder(m)
probe = sys.argv[1] if len(sys.argv) > 1 else 'HGLodGroup'
bl = blobs[(probe, '')]
td = tb.resolve(probe); fields = tb.fields_of(td)
print(probe, 'instances', [len(b) for b in bl], 'fields', len(fields))
t0 = time.time()
best = None
for budget in (4, 8, 16):
    res = solve_multi_instance(fields, bl, budget=budget, limit=300)
    print(f'  budget={budget}: {len(res)} consistent layouts, {time.time()-t0:.1f}s')
    if res:
        for inc, d in res[:5]:
            lay = [f for f, i in zip(fields, inc) if i]
            bad, exact = score_layout(lay, bl, None)
            print(f'    drops={d} bad={bad} exact={exact}/{len(bl)}: ' + ','.join(f.name for f in lay))
        break
