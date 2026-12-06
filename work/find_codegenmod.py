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
name = b"Assembly-CSharp.dll\x00"
positions = []
i = d.find(name)
while i >= 0:
    positions.append(i); i = d.find(name, i+1)
print("string occurrences:", len(positions), [hex(o2v(p)) for p in positions][:10])
# find pointers to those VAs in RW data
targets = {o2v(p) for p in positions}
found = []
dseg_off, dseg_va, dsz = 0x6578160, 0x6588160, 0x709600
end = dseg_off + dsz - 8
pos = dseg_off
while pos < end:
    v, = struct.unpack_from("<Q", d, pos)
    if v in targets:
        cnt, = struct.unpack_from("<Q", d, pos+8)
        ptr, = struct.unpack_from("<Q", d, pos+16)
        found.append((pos, o2v(pos), v, cnt, ptr))
    pos += 8
print("module structs found:", len(found))
for f in found[:5]:
    print("off=%#x va=%#x name=%#x count=%d pointers=%#x" % f)
