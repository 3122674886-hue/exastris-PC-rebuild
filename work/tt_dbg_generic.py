import sys, os, struct
ROOT = r'D:\Desktop\ExAstris'
sys.path.insert(0, os.path.join(ROOT, 'work'))
from mdata import Meta
from tt_tree import TreeBuilder

m = Meta()
tb = TreeBuilder(m)

td = tb.resolve('HGLodGroup')
for fname, ti, tok in m.fields(td):
    if fname not in ('m_lods', 'm_lightmapData', 'storageIdList'):
        continue
    print(f'\nfield {fname} ti={ti} name={m.type_name(ti)}')
    t = m.type_of_index(ti)
    print('  type_of_index ->', t)
    gtd, args = tb.generic_of(ti)
    print('  generic_of ->', gtd, m.name(gtd) if 0 <= gtd < m.n_types else None, args)
    for kind, val in args:
        o = m.v2o(val) if kind == 'ptr' else None
        print('   arg', kind, hex(val), 'off', o, m.type_at(o) if o else None)
        if o:
            d, a, w = m.type_at(o)
            print('     -> name', m.name(d) if 0 <= d < m.n_types else '?', 'kind', hex(w))

# inspect lightmapData type
for fname, ti, tok in m.fields(td):
    if fname == 'm_lightmapData':
        t = m.type_of_index(ti)
        print('\nm_lightmapData type', t)
        d, a, w = t
        if 0 <= d < m.n_types:
            sub = d
            print('  typedef', m.name(sub), 'parent', m.name(m.parent(sub)) if m.parent(sub) >= 0 else None)
            for fn, fti, _ in m.fields(sub):
                print('    field', fn, m.type_name(fti))
            node = tb.size_align_of_class(sub, 0)
            print('  node', node, 'size', node.size if node else None, 'children', node.children if node else None)
