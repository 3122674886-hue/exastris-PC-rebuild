import struct, sys, random
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs"); sys.path.insert(0, r"D:\Desktop\ExAstris\work")
from capstone import Cs, CS_ARCH_AARCH64, CS_MODE_ARM
from rva import Rva
r = Rva()
d = r.d
md = Cs(CS_ARCH_AARCH64, CS_MODE_ARM); md.skipdata = True
meta = open(r"D:\Desktop\ExAstris\work\meta_dec2\global-metadata.dat","rb").read()
H = struct.unpack_from("<62i", meta, 8)
sl_off, sl_sz, sld_off, sld_sz = H[0], H[1], H[2], H[3]
def lit(i):
    if not (0 <= i < sl_sz//8): return None
    length, idx = struct.unpack_from("<Ii", meta, sl_off + i*8)
    if idx < 0 or length < 0 or idx + length > sld_sz: return None
    raw = meta[sld_off+idx: sld_off+idx+length]
    try: return raw.decode("utf-8")
    except Exception: return None
keys = sorted(r.rva)
random.seed(11)
sample = random.sample([k for k in keys if r.images[0]["lo"] <= k < r.images[0]["hi"]], 300)
hit = 0; total = 0; shown = 0
for k in sample:
    rva = r.rva[k]
    ins_list = []
    for ins in md.disasm(d[rva:rva+160], rva):
        if ins.mnemonic == ".byte": break
        ins_list.append((ins.mnemonic, ins.op_str, ins.address))
        if ins.mnemonic == "ret" or len(ins_list) > 40: break
    for i in range(len(ins_list)-1):
        mn, ops, _ = ins_list[i]
        if mn.startswith("mov") and ops.startswith("w0, #0x"):
            nxt = ins_list[i+1]
            if nxt[0] == "bl":
                imm = int(ops.split("#")[1], 16)
                s = lit(imm)
                if s and s.isprintable() and len(s) > 2:
                    total += 1
                    if shown < 6:
                        print("idx=%#x lit=%r" % (imm, s[:50])); shown += 1
print("sites:", total)
