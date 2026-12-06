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
name = b"Assembly-CSharp\x00"
pos = 0; occ = []
while True:
    i = d.find(name, pos)
    if i < 0: break
    occ.append(i); pos = i + 1
print("occ:", [hex(x) for x in occ], [hex(o2v(x)) for x in occ])
va_set = {o2v(x) for x in occ}
dseg_off, dsz = 0x6578160, 0x709600
end = dseg_off + dsz - 8
pos = dseg_off
hits = []
while pos < end:
    v, = struct.unpack_from("<Q", d, pos)
    if v in va_set:
        cnt, = struct.unpack_from("<Q", d, pos + 8)
        ptr, = struct.unpack_from("<Q", d, pos + 16)
        hits.append((o2v(pos), v, cnt, ptr))
    pos += 8
print("module candidates:", len(hits))
for h in hits[:8]:
    print("va=%#x nameva=%#x count=%d ptr=%#x" % h)
