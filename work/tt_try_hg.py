import sys, os
ROOT = r'D:\Desktop\ExAstris'
sys.path.insert(0, os.path.join(ROOT, 'work'))
from mdata import Meta
from tt_tree import TreeBuilder
from tt_fit5 import load_samples, fit
m = Meta()
tb = TreeBuilder.with_overrides(m, os.path.join(ROOT, 'work', 'tt_overrides.json'))
S = load_samples()
for name in ('HGLodGroup', 'HGLod'):
    if (name, '') not in S:
        print(name, 'no samples'); continue
    st, why, lay = fit(tb, name, '', S[(name, '')], drop_budget=2)
    print(name, st or why, [f.name for f in (lay or [])] if lay else None)
    td = tb.resolve(name, '')
    print('   fields:', [(f.name, f.kind, f.size) for f in tb.fields_of(td)])
