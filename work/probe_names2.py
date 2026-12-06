import struct
P = r"D:\Desktop\ExAstris\work\native\libil2cpp.so"
d = open(P, "rb").read()
segs = [(0x0,0x0,0x657815c),(0x6578160,0x6588160,0x709600),(0x6c90000,0x6ed0000,0x2df0),(0x6c90000,0x6ee0000,0x47f8),(0x6c94000,0x6ee8000,0x4f2c)]
def v2o(va):
    for off, vaddr, sz in segs:
        if vaddr <= va < vaddr+sz: return off + (va - vaddr)
    return None
def name_of(va):
    o = v2o(va)
    if o is None: return None
    raw = d[o:o+72]
    # plain
    z = raw.find(b"\x00")
    if 0 < z <= 64:
        s = raw[:z]
        if all(0x20 <= c <= 0x7e for c in s):
            return s.decode("ascii"), "plain"
    # xor 0x0e
    out = bytearray()
    for b in raw:
        c = b ^ 0x0E
        if c == 0: break
        if not (0x20 <= c <= 0x7e): return None
        out.append(c)
    if out: return out.decode("ascii"), "xor0e"
    return None
pos = v2o(0x6c8fe48)
found = 0
for k in range(104):
    v, = struct.unpack_from("<Q", d, pos + k*8)
    o = v2o(v)
    nameptr, cnt, ptrs = struct.unpack_from("<QqQ", d, o)
    r = name_of(nameptr)
    if k < 12 or not r:
        print(k, r, "count=", cnt, "ptr=", hex(nameptr))
    if r: found += 1
print("readable names:", found, "/104")
