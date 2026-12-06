import sys, struct, random
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs")
sys.path.insert(0, r"D:\Desktop\ExAstris\work")
from capstone import Cs, CS_ARCH_AARCH64, CS_MODE_ARM
from rva import Rva
r = Rva()
d = r.d
md = Cs(CS_ARCH_AARCH64, CS_MODE_ARM)
md.skipdata = True
keys = sorted(r.rva)
random.seed(7)
sample = random.sample(keys, 2000)
plain = junk = 0
junk_ranges = []
for k in sample:
    rva = r.rva[k]
    ins = list(md.disasm(d[rva:rva+4], rva))
    if ins and ins[0].mnemonic != '.byte':
        plain += 1
    else:
        junk += 1
print("sample:", len(sample), "valid insn:", plain, "junk:", junk, "=> junk %.1f%%" % (100*junk/len(sample)))
# estimate whole-file encrypted share by scanning for the repeating dword
pat = bytes.fromhex("d3556f87")
print("pattern d3556f87 count:", d.count(pat))
