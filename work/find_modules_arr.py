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
def cstr(va, maxlen=80):
    o = v2o(va)
    if o is None: return None
    e = d.find(b"\x00", o, o+maxlen)
    if e < 0: return None
    s = d[o:e]
    if not s or any(c < 0x20 or c > 0x7e for c in s): return None
    return s.decode("ascii")
def is_module(va):
    o = v2o(va)
    if o is None or o + 24 > len(d): return None
    nameptr, cnt, ptrs = struct.unpack_from("<QqQ", d, o)
    nm = cstr(nameptr)
    if not nm: return None
    if not (0 < cnt < 300000): return None
    if v2o(ptrs) is None: return None
    return nm, cnt, ptrs
# scan for array of pointers to module structs
dseg_off, dsz = 0x6588160, 0x709600
best = []
pos = dseg_off
run_start = None; run = 0
end = dseg_off + dsz - 8
while pos < end:
    v, = struct.unpack_from("<Q", d, pos)
    m = is_module(v) if v else None
    if m:
        if run_start is None: run_start = pos; run = 0
        run += 1
    else:
        if run >= 30: best.append((run_start, run))
        run_start = None; run = 0
    pos += 8
if run >= 30: best.append((run_start, run))
best.sort(key=lambda b: -b[1])
print("module-array candidates:", len(best))
for st, ln in best[:6]:
    print("va=%#x len=%d" % (o2v(st), ln))
    for k in range(min(ln, 3)):
        v, = struct.unpack_from("<Q", d, st + k*8)
        print("   ", is_module(v))
