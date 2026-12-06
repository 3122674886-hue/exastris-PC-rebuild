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
    img.append([name, lo, hi, (hi-lo) if lo is not None else 0])
pos = v2o(0x6c8fe48)
by_count = {}
for k in range(104):
    v, = struct.unpack_from("<Q", d, pos + k*8)
    o = v2o(v)
    nameptr, cnt, ptrs = struct.unpack_from("<QqQ", d, o)
    by_count.setdefault(cnt, []).append((ptrs, v))
bad = 0; ok = 0; zero = 0
for name, lo, hi, n in img:
    if not n: continue
    cands = by_count.get(n, [])
    if len(cands) != 1:
        print("ambiguous", name, n, len(cands)); continue
    ptrs = cands[0][0]
    po = v2o(ptrs)
    inrange = 0; z = 0
    for i in range(n):
        p, = struct.unpack_from("<Q", d, po + i*8)
        if p == 0: z += 1
        elif 0 < p < CODE_END: inrange += 1
        else: bad += 1
    ok += inrange; zero += z
    if name.startswith(("mscorlib", "Assembly-CSharp")):
        print(name, "n=", n, "inrange=", inrange, "zero=", z)
print("total ok:", ok, "zero:", zero, "bad:", bad)
