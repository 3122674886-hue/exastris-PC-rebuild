import sys, os, struct
ROOT = r'D:\Desktop\ExAstris'
sys.path.insert(0, os.path.join(ROOT, 'work'))
from mdata import Meta
from tt_tree import TreeBuilder

m = Meta()
tb = TreeBuilder(m)
td = tb.resolve('HGLodGroup')
for fname, ti, tok in m.fields(td):
    if fname not in ('m_lods', 'storageIdList'):
        continue
    data, attrs, sw = m.type_of_index(ti)
    o = m.v2o(data)
    print(f'\n{fname}: data=0x{data:x} off=0x{o:x} sw={sw}')
    raw = m.so[o:o + 32]
    print('  raw', raw.hex())
    q0, q1, q2 = struct.unpack_from('<3Q', raw, 0)
    print(f'  q0=0x{q0:x} q1=0x{q1:x} q2=0x{q2:x}')
    for label, v in (('q0', q0), ('q1', q1)):
        vo = m.v2o(v)
        print(f'  {label} off', vo)
        if vo is None:
            continue
        r2 = m.so[vo:vo + 32]
        print('    ', r2.hex())
        print('     i32', struct.unpack_from('<8i', r2))
        print('     q  ', [hex(x) for x in struct.unpack_from('<4Q', r2)])
