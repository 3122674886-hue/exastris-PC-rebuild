import sys
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs")
from capstone import *
d = open(r"D:\Desktop\ExAstris\work\native\libil2cpp.so","rb").read()
md = Cs(CS_ARCH_AARCH64, CS_MODE_ARM); md.skipdata = True
for off in (0x152b81c, 0x162b81c):
    print(hex(off), d[off:off+16].hex(" "))
    for i, ins in enumerate(md.disasm(d[off:off+32], off)):
        print("   ", hex(ins.address), ins.mnemonic, ins.op_str)
        if i > 3: break
