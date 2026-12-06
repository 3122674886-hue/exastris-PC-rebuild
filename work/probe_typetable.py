import struct
P = r"D:\Desktop\ExAstris\work\native\libil2cpp.so"
d = open(P, "rb").read()
segs = [(0x0,0x0,0x657815c),(0x6578160,0x6588160,0x709600),(0x6c90000,0x6ed0000,0x2df0),(0x6c90000,0x6ee0000,0x47f8),(0x6c94000,0x6ee8000,0x4f2c)]
def v2o(va):
    for off, vaddr, sz in segs:
        if vaddr <= va < vaddr+sz: return off + (va - vaddr)
    return None
def o2v(off):
    for o, vaddr, sz in segs:
        if o <= off < o+sz: return vaddr + (off - o)
    return None
base_va = 0x6b54738
base_off = v2o(base_va)
print("array file off", hex(base_off))
def entry(va):
    o = v2o(va)
    if o is None or o+12 > len(d): return None
    data, w = struct.unpack_from("<QI", d, o)
    return data, (w & 0xFFFF), (w >> 16) & 0xFF, (w >> 24) & 0x3F, (w >> 30) & 1
for i in list(range(8)) + [100, 1000, 20000, 24660, 24666, 24667, 24668, 24670]:
    ptr, = struct.unpack_from("<Q", d, base_off + i*8)
    e = entry(ptr)
    print(i, hex(ptr), e)
