import struct, sys
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs"); sys.path.insert(0, r"D:\Desktop\ExAstris\work")
from capstone import Cs, CS_ARCH_AARCH64, CS_MODE_ARM
from rva import Rva
r = Rva(); d = r.d
md = Cs(CS_ARCH_AARCH64, CS_MODE_ARM); md.skipdata = True
meta = open(r"D:\Desktop\ExAstris\work\meta_dec2\global-metadata.dat","rb").read()
H = struct.unpack_from("<62i", meta, 8)
sl_off, sl_sz, sld_off, sld_sz = H[0], H[1], H[2], H[3]
mo = H[10]
def lit(i):
    if not (0 <= i < sl_sz//8): return None
    length, idx = struct.unpack_from("<Ii", meta, sl_off + i*8)
    if idx < 0 or length < 0 or idx + length > sld_sz: return None
    try: return meta[sld_off+idx: sld_off+idx+length].decode("utf-8")
    except Exception: return None
im = r.images[-1]
lo, hi = im["lo"], im["hi"]
print("scanning", im["name"], lo, hi)
sites = 0; good = 0; shown = 0
for k in range(lo, hi):
    rva = r.rva.get(k)
    if not rva: continue
    ins = []
    for i in md.disasm(d[rva:rva+120], rva):
        if i.mnemonic == ".byte": break
        ins.append((i.mnemonic, i.op_str))
        if i.mnemonic == "ret" or len(ins) > 30: break
    for i in range(len(ins)-1):
        mn, ops = ins[i]
        if mn in ("mov", "movz") and ops.startswith("w0, #0x"):
            for j in range(i+1, min(i+4, len(ins))):
                if ins[j][0] == "bl":
                    imm = int(ops.split("#")[1], 16)
                    s = lit(imm)
                    if s and len(s) > 2:
                        sites += 1
                        if s.isprintable():
                            good += 1
                            if shown < 12:
                                nm, decl = struct.unpack_from("<2i", meta, mo + k*32)
                                print("%s::%s -> %r" % (r.il.tdef_name(decl), r.il.s(nm), s[:55]))
                                shown += 1
                    break
print("sites:", sites, "printable:", good)
