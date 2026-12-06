import struct
P = r"D:\Desktop\ExAstris\work\native\libil2cpp.so"
d = open(P, "rb").read()
segs = [(0x0,0x0,0x657815c),(0x6578160,0x6588160,0x709600),(0x6c90000,0x6ed0000,0x2df0),(0x6c90000,0x6ee0000,0x47f8),(0x6c94000,0x6ee8000,0x4f2c)]
CODE_END = 0x657815c
def v2o(va):
    for off, vaddr, sz in segs:
        if vaddr <= va < vaddr+sz: return off + (va - vaddr)
    return None
def o2v(off):
    for o, vaddr, sz in segs:
        if o <= off < o+sz: return vaddr + (off - o)
    return None
def module_ok(va):
    o = v2o(va)
    if o is None or o + 24 > len(d): return None
    nameptr, cnt, ptrs = struct.unpack_from("<QqQ", d, o)
    if not (8 <= cnt <= 60000): return None
    po = v2o(ptrs)
    if po is None or po + 8*8 > len(d): return None
    good = 0
    for k in range(8):
        p, = struct.unpack_from("<Q", d, po + k*8)
        if 0 < p < CODE_END: good += 1
    if good < 8: return None
    return cnt, ptrs
hits = []
dseg_off, dsz = 0x6588160, 0x709600
end = dseg_off + dsz - 8
pos = dseg_off
while pos < end:
    v, = struct.unpack_from("<Q", d, pos)
    if 0x6588160 <= v < 0x6c91760:
        m = module_ok(v)
        if m: hits.append((o2v(pos), v, m[0], m[1]))
    pos += 8
print("pointer-to-module hits:", len(hits))
for h in hits[:15]:
    print("at=%#x mod=%#x count=%d ptrs=%#x" % h)
