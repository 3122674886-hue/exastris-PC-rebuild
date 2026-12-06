import sys, os
ROOT = r'D:\Desktop\ExAstris'
sys.path.insert(0, os.path.join(ROOT, 'work'))
from mdata import Meta

m = Meta()
print('types', m.n_types, 'fields', m.n_fields)

def find(full):
    for i in range(m.n_types):
        if m.name(i) == full:
            return i
    for i in range(m.n_types):
        if m.name(i).endswith('.' + full) or m.name(i) == full:
            return i
    return -1

for probe in ('WayPoint', 'SnapDownTool', 'UIBindText', 'HGLodGroup', 'HGLodGroupBase'):
    i = find(probe)
    if i < 0:
        print(probe, 'NOT FOUND')
        continue
    chain = m.ancestors(i)
    print(f'\n== {m.name(i)} (typedef {i}) chain: ' + ' <- '.join(m.name(c) for c in chain))
    for k, t in enumerate(reversed(chain)):
        fs = m.fields(t)
        print(f'   [{m.name(t)}] {len(fs)} fields')
        for name, ti, tok in fs[:20]:
            print(f'      {name:<24} {m.type_name(ti)}')
