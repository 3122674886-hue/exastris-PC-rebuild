import struct
P = r"D:\Desktop\ExAstris\work\native\libil2cpp.so"
d = open(P, "rb").read()
segs = [(0x0,0x0,0x657815c),(0x6578160,0x6588160,0x709600),(0x6c90000,0x6ed0000,0x2df0),(0x6c90000,0x6ee0000,0x47f8),(0x6c94000,0x6ee8000,0x4f2c)]
def v2o(va):
    for off, vaddr, sz in segs:
        if vaddr <= va < vaddr+sz: return off + (va - vaddr)
    return None
base_off = 0x6b44738
for i in (0,1,2,3,100,1000,20000):
    ptr, = struct.unpack_from("<Q", d, base_off + i*8)
    o = v2o(ptr)
    raw = d[o:o+16]
    print(i, hex(ptr), raw.hex(), "u32@8=%#x u32@12=%#x" % (struct.unpack_from("<I", raw, 8)[0], struct.unpack_from("<I", raw, 12)[0]))
