import struct
P = r"D:\Desktop\ExAstris\work\native\libil2cpp.so"
d = open(P, "rb").read()
segs = [(0x0,0x0,0x657815c),(0x6578160,0x6588160,0x709600),(0x6c90000,0x6ed0000,0x2df0),(0x6c90000,0x6ee0000,0x47f8),(0x6c94000,0x6ee8000,0x4f2c)]
def v2o(va):
    for off, vaddr, sz in segs:
        if vaddr <= va < vaddr+sz: return off + (va - vaddr)
    return None
TABLE_VA = 0x671ea98
TABLE_OFF = v2o(TABLE_VA)
COUNT = 57101
def rd(va):
    o = v2o(va)
    if o is None: return None
    return o
def get_type(i):
    if i < 0 or i >= COUNT: return None
    p, = struct.unpack_from("<Q", d, TABLE_OFF + i*8)
    o = rd(p)
    if o is None: return None
    data, = struct.unpack_from("<Q", d, o)
    w, = struct.unpack_from("<I", d, o+8)
    return data, (w & 0xFFFF), (w >> 16) & 0xFF, (w >> 24) & 0x3F
for i in (32223, 43630, 46910, 38648, 32096, 41136, 41149, 35809, 0, 1, 2, 3, 4, 5):
    print(i, get_type(i))
