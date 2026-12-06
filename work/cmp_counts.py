import struct, sys
from collections import Counter
sys.path.insert(0, r"D:\Desktop\ExAstris\work")
from typeres import IL2Cpp
P = r"D:\Desktop\ExAstris\work\native\libil2cpp.so"
d = open(P, "rb").read()
segs = [(0x0,0x0,0x657815c),(0x6578160,0x6588160,0x709600),(0x6c90000,0x6ed0000,0x2df0),(0x6c90000,0x6ee0000,0x47f8),(0x6c94000,0x6ee8000,0x4f2c)]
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
    img.append((name, lo, hi, (hi-lo) if lo is not None else 0))
pos = v2o(0x6c8fe48)
mods = []
for k in range(104):
    v, = struct.unpack_from("<Q", d, pos + k*8)
    o = v2o(v) if v else None
    if o is None:
        mods.append(None); continue
    nameptr, cnt, ptrs = struct.unpack_from("<QqQ", d, o)
    mods.append((cnt, ptrs))
print("modules:", len([m for m in mods if m]))
imc = Counter(x[3] for x in img)
mc = Counter(m[0] for m in mods if m)
print("image counts sum:", sum(imc.values()), "module counts sum:", sum(mc.values()))
print("counts equal multiset:", imc == mc)
common = [(c, imc[c], mc.get(c, 0)) for c in sorted(set(imc) | set(mc)) if imc.get(c) != mc.get(c)]
print("mismatched counts (count, in_images, in_modules):", common[:12], "total mismatches:", len(common))
