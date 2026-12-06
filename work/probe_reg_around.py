import struct
P = r"D:\Desktop\ExAstris\work\native\libil2cpp.so"
d = open(P, "rb").read()
segs = [(0x0,0x0,0x657815c),(0x6578160,0x6588160,0x709600),(0x6c90000,0x6ed0000,0x2df0),(0x6c90000,0x6ee0000,0x47f8),(0x6c94000,0x6ee8000,0x4f2c)]
def v2o(va):
    for off, vaddr, sz in segs:
        if vaddr <= va < vaddr+sz: return off + (va - vaddr)
    return None
base = 0x6899DA0
o = v2o(base)
print("qwords around base:")
for k in range(-6, 18):
    off = o + k*8
    v, = struct.unpack_from("<q", d, off)
    tag = ""
    if 1000 < v < 5_000_000:
        tag = "count?"
    elif v and v2o(v) is not None and v > 0x6588160:
        tag = "ptr->data"
    print(k, hex(base + k*8), v, tag)
