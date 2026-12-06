import struct, sys, json
sys.path.insert(0, r"D:\Desktop\ExAstris\work")
from typeres import IL2Cpp
P = r"D:\Desktop\ExAstris\work\native\libil2cpp.so"
d = open(P, "rb").read()
segs = [(0x0,0x0,0x657815c),(0x6578160,0x6588160,0x709600),(0x6c90000,0x6ed0000,0x2df0),(0x6c90000,0x6ee0000,0x47f8),(0x6c94000,0x6ee8000,0x4f2c)]
def v2o(va):
    for off, vaddr, sz in segs:
        if vaddr <= va < vaddr+sz: return off + (va - vaddr)
    return None
def name_of(va):
    o = v2o(va)
    if o is None: return None
    raw = d[o:o+72]
    z = raw.find(b"\x00")
    if 0 < z <= 64:
        s = raw[:z]
        if all(0x20 <= c <= 0x7e for c in s): return s.decode("ascii")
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
    img.append({"name": name, "lo": lo, "hi": hi, "n": (hi-lo) if lo is not None else 0})
pos = v2o(0x6c8fe48)
mods = []
for k in range(104):
    v, = struct.unpack_from("<Q", d, pos + k*8)
    o = v2o(v)
    nameptr, cnt, ptrs = struct.unpack_from("<QqQ", d, o)
    mods.append({"name": name_of(nameptr), "n": cnt, "ptrs": ptrs, "idx": k})
by_name = {m["name"].lower(): m for m in mods if m["name"]}
used = set()
matched = 0
unmatched_img = []
for im in img:
    if im["n"] == 0:
        im["mod"] = None
        continue
    m = by_name.get(im["name"].lower())
    if m and m["idx"] not in used:
        im["mod"] = m; used.add(m["idx"]); matched += 1
    else:
        unmatched_img.append(im)
print("name-matched images:", matched, "remaining:", len(unmatched_img))
rest_mods = [m for m in mods if m["idx"] not in used]
from collections import defaultdict
by_cnt = defaultdict(list)
for m in rest_mods: by_cnt[m["n"]].append(m)
amb = []; resolved = 0
for im in unmatched_img:
    cands = [m for m in by_cnt.get(im["n"], []) if m["idx"] not in used]
    if len(cands) == 1:
        im["mod"] = cands[0]; used.add(cands[0]["idx"]); resolved += 1
    else:
        im["mod"] = None; amb.append((im["name"], im["n"], len(cands)))
print("count-resolved:", resolved, "ambiguous:", len(amb))
print("ambiguous sample:", amb[:10])
