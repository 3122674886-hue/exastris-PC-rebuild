import sys
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs")
from capstone import Cs, CS_ARCH_AARCH64, CS_MODE_ARM
d = open(r"D:\Desktop\ExAstris\work\native\libil2cpp.so","rb").read()
md = Cs(CS_ARCH_AARCH64, CS_MODE_ARM); md.skipdata = True
for rva in (0x1ad65fc, 0x1ad66cc):
    print("== 0x%X" % rva)
    n = 0
    for ins in md.disasm(d[rva:rva+120], rva):
        print("   %08X  %-9s %s" % (ins.address, ins.mnemonic, ins.op_str))
        n += 1
        if ins.mnemonic in ("ret",) or n > 24: break
