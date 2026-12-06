import sys, os, struct
ROOT = r'D:\Desktop\ExAstris'
sys.path.insert(0, os.path.join(ROOT, 'work'))
from mdata import Meta, GENERICINST

m = Meta()
print('segments:', [(hex(o), hex(v), hex(s)) for o, v, s in m.segs])

ptr = None
for i in range(m.n_types):
    for fname, ti, tok in m.fields(i):
        t = m.type_of_index(ti)
        if t and t[2] == GENERICINST:
            ptr = t[0]
            break
    if ptr:
        break
print('generic class ptr VA', hex(ptr), 'offset', m.v2o(ptr))

def show(va, n=48, label=''):
    o = m.v2o(va)
    if o is None:
        print(f'  {label} {hex(va)} -> not mapped')
        return None
    raw = m.so[o:o + n]
    print(f'  {label} {hex(va)} off=0x{o:x}: {raw.hex()}')
    print(f'     q: {[hex(x) for x in struct.unpack_from("<%dQ" % (n // 8), raw)]}')
    print(f'     i: {struct.unpack_from("<%di" % (n // 4), raw)}')
    return raw

raw = show(ptr, 32, 'Il2CppGenericClass')
q0, q1, q2 = struct.unpack_from('<3Q', raw, 0)
for label, v in (('q0', q0), ('q1', q1), ('q2', q2)):
    if v:
        show(v, 32, label + '->')

# try treating q0 as Il2CppTypeDefinition* (nameIndex int32)
for label, v in (('q0', q0), ('q1', q1)):
    o = m.v2o(v)
    if o is None:
        continue
    nm, ns = struct.unpack_from('<ii', m.so, o)
    print(f'  {label} as TypeDefinition: name={m.s(nm)!r} ns={m.s(ns)!r}')

# try treating q1 as GenericInst {u32 argc; Il2CppType** argv}
o = m.v2o(q1)
if o is not None:
    argc, = struct.unpack_from('<I', m.so, o)
    argv, = struct.unpack_from('<Q', m.so, o + 8)
    print(f'  q1 as GenericInst: argc={argc} argv={hex(argv)}')
    if 0 < argc < 8:
        for k in range(argc):
            ap, = struct.unpack_from('<Q', m.so, m.v2o(argv) + k * 8)
            ao = m.v2o(ap)
            d, a, w = m.type_at(ao)
            print(f'     arg{k}: typeVA={hex(ap)} data={d} attrs={a} kind=0x{w:x} -> {m.type_name_by_ptr(ap) if hasattr(m, "type_name_by_ptr") else ""}')
