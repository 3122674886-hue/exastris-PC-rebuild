import struct, sys
sys.path.insert(0, r"D:\Desktop\ExAstris\work")
from typeres import IL2Cpp
P = r"D:\Desktop\ExAstris\work\native\libil2cpp.so"
d = open(P, "rb").read()
segs = [(0x0,0x0,0x657815c),(0x6578160,0x6588160,0x709600),(0x6c90000,0x6ed0000,0x2df0),(0x6c90000,0x6ee0000,0x47f8),(0x6c94000,0x6ee8000,0x4f2c)]
def v2o(va):
    for off, vaddr, sz in segs:
        if vaddr <= va < vaddr+sz: return off + (va - vaddr)
    return None
def cstr(va, maxlen=64):
    o = v2o(va)
    if o is None: return None
    e = d.find(b"\x00", o, o+maxlen)
    if e < 0: return None
    s = d[o:e]
    if not s or any(c < 0x20 or c > 0x7e for c in s): return None
    return s.decode("ascii")
ARR_VA = 0x6c8fe48
pos = v2o(ARR_VA)
il = IL2Cpp()
H = struct.unpack_from("<62i", il.meta, 8)
io, to = H[40], H[38]
img = []
for i in range(H[41]//40):
    v = struct.unpack_from("<10i", il.meta, io + i*40)
    name, tstart, tcount = il.s(v[0]), v[2], v[3]
    lo = None; hi = None
    for ti in range(tstart, tstart+tcount):
        ints = struct.unpack_from("<16i", il.meta, to + ti*88)
        u16 = struct.unpack_from("<8H", il.meta, to + ti*88 + 64)
        ms, mc = ints[9], u16[0]
        if ms >= 0 and mc:
            lo = ms if lo is None else min(lo, ms)
            hi = ms + mc if hi is None else max(hi, ms + mc)
    img.append((name, lo, hi, (hi-lo) if lo is not None else 0))
print("images with methods:", sum(1 for x in img if x[3] > 0))
mods = []
for k in range(200):
    v, = struct.unpack_from("<Q", d, pos + k*8)
    o = v2o(v)
    if o is None or o + 24 > len(d): break
    nameptr, cnt, ptrs = struct.unpack_from("<QqQ", d, o)
    mods.append((k, cstr(nameptr), cnt, ptrs, nameptr))
print("modules read:", len(mods))
none_names = [m for m in mods if not m[1]]
print("modules without readable name:", len(none_names), [(m[0], m[2], hex(m[4])) for m in none_names][:10])
print("sum counts:", sum(m[2] for m in mods))
