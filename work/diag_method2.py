import struct, sys
sys.path.insert(0, r"D:\Desktop\ExAstris\work")
from typeres import IL2Cpp
il = IL2Cpp()
d = il.meta
H = struct.unpack_from("<62i", d, 8)
mo = H[10]; n = H[11]//32
hits = 0
for i in range(n):
    nm, decl, ret, pstart, gcont, token, flags, iflags, slot, pcount = struct.unpack_from("<5iI4H", d, mo + i*32)
    name = il.s(nm)
    if name in ("get_clipCaps", "CreatePlayable"):
        print(i, name, hex(token), "flags=%#06x" % flags, "iflags=%#06x" % iflags, "slot", slot)
        hits += 1
        if hits > 7: break
