import sys
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs")
from capstone import Cs, CS_ARCH_AARCH64, CS_MODE_ARM
d = open(r"D:\Desktop\ExAstris\work\native\libil2cpp.so","rb").read()
md = Cs(CS_ARCH_AARCH64, CS_MODE_ARM); md.skipdata = True
start = 0x024D48E0
n = 0
for i in md.disasm(d[start:start+0x160], start):
    print("%08X  %-9s %s" % (i.address, i.mnemonic, i.op_str))
    n += 1
    if i.mnemonic == "ret" and n > 12: break
