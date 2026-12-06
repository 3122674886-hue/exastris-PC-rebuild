import struct
P = r"D:\Desktop\ExAstris\work\native\libil2cpp.so"
d = open(P, "rb").read()
segs = [(0x0,0x0,0x657815c),(0x6578160,0x6588160,0x709600),(0x6c90000,0x6ed0000,0x2df0),(0x6c90000,0x6ee0000,0x47f8),(0x6c94000,0x6ee8000,0x4f2c)]
def o2v(off):
    for o, vaddr, sz in segs:
        if o <= off < o+sz: return vaddr + (off - o)
    return None
dseg_off, dsz = 0x6578160, 0x709600
NEED = 16769*8
runs = []
pos = dseg_off
cur = None
end = dseg_off + dsz - 8
while pos < end:
    v, = struct.unpack_from("<Q", d, pos)
    if v == 0:
        if cur is None: cur = pos
    else:
        if cur is not None and pos - cur >= NEED:
            runs.append((cur, pos - cur))
        cur = None
    pos += 8
if cur is not None and end - cur >= NEED:
    runs.append((cur, end - cur))
print("zero runs >= need:", len(runs))
for st, ln in runs[:10]:
    print("va=%#x len=%d (%.1f KB)" % (o2v(st), ln, ln/1024))
