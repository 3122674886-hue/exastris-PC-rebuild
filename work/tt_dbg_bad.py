import sys, os, json, collections
ROOT = r'D:\Desktop\ExAstris'
sys.path.insert(0, os.path.join(ROOT, 'work'))
from mdata import Meta
from tt_tree import TreeBuilder, align_up
from tt_fit import decode_header
from tt_stream import consume
from tt_fit4 import load_samples, fit_class

m = Meta(); tb = TreeBuilder(m)
samples = load_samples()
rep = json.load(open(os.path.join(ROOT, 'out', 'p2', 'tt', 'fit_report.json'), encoding='utf-8'))
bad = [k for k, v in rep.items() if v['status'] == 'no_common_layout']
print('no_common_layout:', len(bad))
import itertools
for key in bad[:6]:
    ns, _, cls = key.rpartition('.')
    blobs = samples[(cls, ns)]
    td = tb.resolve(cls, ns)
    fields = tb.fields_of(td)
    print(f'\n== {key}  td={td}  sizes={sorted(len(b) for b in blobs)}  fields={len(fields)}'
          f'  meta={m.name(td) if td>=0 else None}')
    for f in fields:
        print(f'    {f.name:<30} {f.kind:<7} size={f.size:<4} align={f.align}')
    b = sorted(blobs, key=len)[0]
    st = decode_header(b, None)[0]
    pos = st
    print(f'  walk from {st}, L={len(b)}:')
    for f in fields:
        p = align_up(pos, f.align)
        q = consume(f, b, p)
        print(f'    {f.name:<28} @{p:>5} -> {q}')
        if q is None or q > len(b):
            break
        pos = q
