import struct, sys
sys.path.insert(0, r"D:\Desktop\ExAstris\work")
from typeres import IL2Cpp
il = IL2Cpp()
d = il.meta
H = struct.unpack_from("<62i", d, 8)
mo = H[10]
n = H[11]//32
for i in range(0, 12):
    nm, decl, ret, pstart, gcont, token, flags, iflags, slot, pcount = struct.unpack_from("<5iI4H", d, mo + i*32)
    print(i, il.s(nm), hex(token), "flags=%#06x iflags=%#06x slot=%d pc=%d" % (flags, iflags, slot, pcount))
