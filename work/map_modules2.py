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
mods = []
for k in range(200):
    v, = struct.unpack_from("<Q", d, pos + k*8)
    o = v2o(v)
    if o is None or o + 24 > len(d): break
    nameptr, cnt, ptrs = struct.unpack_from("<QqQ", d, o)
    if not (8 <= cnt <= 300000) or v2o(ptrs) is None: break
    mods.append((cstr(nameptr), cnt, ptrs, v))
print("modules:", len(mods), "sum:", sum(m[1] for m in mods))
for m in mods[:8]:
    print("  name=%r count=%d ptrs=%#x" % (m[0], m[1], m[2]))
