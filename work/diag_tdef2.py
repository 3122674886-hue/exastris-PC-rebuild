import struct, sys
sys.path.insert(0, r"D:\Desktop\ExAstris\work")
from typeres import IL2Cpp
il = IL2Cpp()
d = il.meta
H = struct.unpack_from("<62i", d, 8)
to = H[38]
def ints_of(ti):
    return struct.unpack_from("<16i", d, to + ti*88)
def show(ti, tag=""):
    ints = ints_of(ti)
    u16 = struct.unpack_from("<8H", d, to + ti*88 + 64)
    print(f"=== {ti} {il.s(ints[0])} ns={il.s(ints[1])!r} {tag}")
    print("   ints:", ints)
    print("   u16:", u16)
    for k in (2, 3, 4, 5, 6):
        v = ints[k]
        print(f"     [{k}]={v} -> {il.type_name(v) if v >= 0 else '-'}")
# find a nested type: type whose declaring >= 0 under some slot guess: [4] != own byval
found = 0
for ti in range(il.n_types):
    ints = ints_of(ti)
    if ints[4] >= 0 and ints[4] != ints[2]:
        show(ti, "candidate nested (ints[4]!=byval)")
        found += 1
        if found >= 4: break
show(41140, "resolve ints[4] source")
