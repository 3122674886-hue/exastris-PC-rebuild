import struct, sys
sys.path.insert(0, r"D:\Desktop\ExAstris\work")
from typeres import IL2Cpp
il = IL2Cpp()
d = il.meta
H = struct.unpack_from("<62i", d, 8)
sl_off, sl_sz = H[0], H[1]
sld_off, sld_sz = H[2], H[3]
print("stringLiteral:", sl_off, sl_sz, "count", sl_sz//8, "data:", sld_off, sld_sz)
lits = []
for i in range(sl_sz//8):
    length, idx = struct.unpack_from("<Ii", d, sl_off + i*8)
    if idx < 0 or idx >= sld_sz: lits.append(None); continue
    raw = d[sld_off+idx: sld_off+idx+length]
    try: s = raw.decode("utf-8")
    except Exception: s = raw.decode("utf-8", "replace")
    lits.append(s)
print("first literals:", [l for l in lits[:8]])
nz = sum(1 for l in lits if l is not None)
print("non-null literals:", nz)
