import struct, sys
sys.path.insert(0, r"D:\Desktop\ExAstris\work")
from typeres import IL2Cpp
il = IL2Cpp()
d = il.meta
H = struct.unpack_from("<62i", d, 8)
to = H[38]
def show(ti):
    b = to + ti*88
    ints = struct.unpack_from("<16i", d, b)
    u16 = struct.unpack_from("<8H", d, b+64)
    nm = il.s(ints[0]); ns = il.s(ints[1])
    print(f"=== {ti} {ns}.{nm} u16={u16}")
    print("   ints:", ints)
    for k in (2, 5, 6):
        print(f"   ints[{k}]={ints[k]} as type -> {il.type_name(ints[k])}")
show(12145)
show(12146)
# find a class with ': Behaviour' parent expectations
for ti in (12144, 12147, 12150):
    show(ti)
