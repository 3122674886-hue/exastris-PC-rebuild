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
def is_type_ptr(val):
    o = v2o(val)
    if o is None or o + 12 > len(d): return False
    w, = struct.unpack_from("<I", d, o+8)
    typ = (w >> 16) & 0xFF
    return 1 <= typ <= 0x20 and (w & 0xFFFF) < 0x10000
def array_score(va, count):
    o = v2o(va)
    if o is None: return 0
    n = min(count, 400)
    ok = 0
    for i in range(n):
        p, = struct.unpack_from("<Q", d, o + i*8)
        if is_type_ptr(p): ok += 1
    return ok / n
hits = []
dstart = 0x6588160; dsz = 0x709600
do = v2o(dstart)
end = do + dsz - 16
pos = do
while pos < end:
    v, = struct.unpack_from("<I", d, pos)
    if 40000 <= v <= 60000:
        for delta in (4, 8):
            if pos + delta + 8 <= len(d):
                p, = struct.unpack_from("<Q", d, pos+delta)
                sc = array_score(p, v)
                if sc > 0.9:
                    hits.append((o2v(pos), v, p, sc, delta))
    pos += 4
print("hits:", len(hits))
for h in hits[:20]:
    print("count@%#x = %d ptr=%#x score=%.3f delta=%d" % h)
