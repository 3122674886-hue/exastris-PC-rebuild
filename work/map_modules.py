import struct, sys
sys.path.insert(0, r"D:\Desktop\ExAstris\work")
from typeres import IL2Cpp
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
def cstr(va, maxlen=64):
    o = v2o(va)
    if o is None: return None
    e = d.find(b"\x00", o, o+maxlen)
    if e < 0: return None
    s = d[o:e]
    if not s or any(c < 0x20 or c > 0x7e for c in s): return None
    return s.decode("ascii")
ARR = 0x6c8fe48
mods = []
pos = ARR
while True:
    v, = struct.unpack_from("<Q", d, pos)
    o = v2o(v)
    if o is None or o + 24 > len(d): break
    nameptr, cnt, ptrs = struct.unpack_from("<QqQ", d, o)
    if not (8 <= cnt <= 300000) or v2o(ptrs) is None: break
    mods.append((cstr(nameptr), cnt, ptrs, v))
    pos += 8
print("modules:", len(mods), "total methods:", sum(m[1] for m in mods))
for m in mods[:6]:
    print("  ", m[0], m[1], hex(m[2]))
il = IL2Cpp()
H = struct.unpack_from("<62i", il.meta, 8)
io, _ = H[40], H[41]
to = H[38]
# per-image method ranges from type definitions
rows = []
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
    rows.append((name, lo, hi, (hi - lo) if lo is not None else 0))
print("images:", len(rows), "sum method ranges:", sum(r[3] for r in rows))
for r in rows[:6]:
    print("  ", r)
