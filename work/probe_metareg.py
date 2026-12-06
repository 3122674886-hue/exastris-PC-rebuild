import struct
P = r"D:\Desktop\ExAstris\work\native\libil2cpp.so"
d = open(P, "rb").read()
segs = [(0x0,0x0,0x657815c),(0x6578160,0x6588160,0x709600),(0x6c90000,0x6ed0000,0x2df0),(0x6c90000,0x6ee0000,0x47f8),(0x6c94000,0x6ee8000,0x4f2c)]
def v2o(va):
    for off, vaddr, sz in segs:
        if vaddr <= va < vaddr+sz: return off + (va - vaddr)
    return None
base = 0x6899DA0  # typesCount / types
o = v2o(base)
for k in range(5):
    cnt, ptr = struct.unpack_from("<qQ", d, o + k*16)
    label = ["types", "methodSpecs", "fieldOffsets", "typeDefSizes", "metadataUsages"][k]
    print(label, "count=", cnt, "ptr=", hex(ptr), "v2o ok:", v2o(ptr) is not None if ptr else None)
