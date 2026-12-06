import sys, os, struct
ROOT = r'D:\Desktop\ExAstris'
sys.path.insert(0, os.path.join(ROOT, 'work'))
from mdata import Meta, GENERICINST, CLASS, VALUETYPE, PRIM

m = Meta()
# locate List`1 / Dictionary`2 typedef indices
cand = {}
for i in range(m.n_types):
    n = m.name(i)
    if n in ('System.Collections.Generic.List`1', 'System.Collections.Generic.Dictionary`2',
             'System.Collections.Generic.HashSet`1'):
        cand[n] = i
print('generic defs:', cand)

hits = 0
for i in range(m.n_types):
    for fname, ti, tok in m.fields(i):
        t = m.type_of_index(ti)
        if not t:
            continue
        data, attrs, sw = t
        if sw != GENERICINST:
            continue
        o = m.v2o(data)
        if o is None:
            continue
        raw = m.so[o:o + 40]
        print(f'\nclass {m.name(i)} field {fname} GENERICINST ptr=0x{data:x}')
        print('  raw:', raw.hex())
        print('  as i32:', struct.unpack_from('<10i', raw))
        print('  as q:', [hex(x) for x in struct.unpack_from('<5Q', raw)])
        # candidate interpretations
        td32, = struct.unpack_from('<i', raw, 0)
        td64, = struct.unpack_from('<q', raw, 0)
        print('  td32=', td32, m.name(td32) if 0 <= td32 < m.n_types else '<oor>')
        print('  td64=', td64, m.name(td64) if 0 <= td64 < m.n_types else '<oor>')
        hits += 1
        if hits >= 4:
            raise SystemExit
