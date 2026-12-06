import sys, struct
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs")
sys.path.insert(0, r"D:\Desktop\ExAstris\work")
from capstone import Cs, CS_ARCH_AARCH64, CS_MODE_ARM
d = open(r"D:\Desktop\ExAstris\work\native\libil2cpp.so","rb").read()
md = Cs(CS_ARCH_AARCH64, CS_MODE_ARM)
md.skipdata = True
for rva in (0x03B69CD4, 0x03B69E90, 0x0268D494, 0x0243E0EC):
    print("== 0x%X" % rva)
    for ins in md.disasm(d[rva:rva+40], rva):
        print("   %#x  %s %s" % (ins.address, ins.mnemonic, ins.op_str))
        break
    for ins in md.disasm(d[rva:rva+24], rva):
        print("      %#x  %s %s" % (ins.address, ins.mnemonic, ins.op_str))
