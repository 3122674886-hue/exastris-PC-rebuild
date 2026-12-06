import struct, sys, os
sys.path.insert(0, r"D:\Desktop\ExAstris\work"); sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs")
from rva import Rva
r = Rva()
H = struct.unpack_from("<62i", r.meta, 8)
mo, io = H[10], H[40]
rows = []
for i in range(H[41] // 40):
    v = struct.unpack_from("<10i", r.meta, io + i*40)
    name = r.il.s(v[0])
    im = r.images[i]
    if not im or not im.get('n'): continue
    for k in range(im["lo"], im["hi"]):
        rva = r.of(k)
        if not rva: continue
        nm, decl = struct.unpack_from("<2i", r.meta, mo + k*32)
        tname = r.il.tdef_name(decl) or "?"
        mname = r.il.s(nm)
        rows.append((rva, f"{tname}::{mname}", name))
rows.sort()
out = r"D:\Desktop\ExAstris\work\ghidra_map.tsv"
with open(out, "w", encoding="utf-8") as f:
    for rva, label, asm in rows:
        f.write(f"0x{rva:x}\t{label}\t{asm}\n")
print("rows", len(rows), "->", out, os.path.getsize(out))

