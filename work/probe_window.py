import sys
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs")
from capstone import Cs, CS_ARCH_AARCH64, CS_MODE_ARM
mem = open(r"D:\Desktop\ExAstris\work\mem_code\guest_400023200000.bin","rb").read()
f = open(r"D:\Desktop\ExAstris\work\native\libil2cpp.so","rb").read()
md = Cs(CS_ARCH_AARCH64, CS_MODE_ARM); md.skipdata = True
for off in (0xf71000, 0xf81000, 0x2000000):
    print("=== off %#x" % off)
    for tag, buf in (("file", f), ("mem ", mem)):
        n = 0; ok = 0
        for ins in md.disasm(buf[off:off+0x400], off):
            if ins.mnemonic == ".byte": break
            n += 1
        print("  %s first insns %d" % (tag, n))
    for ins in list(md.disasm(mem[off:off+0x60], off))[:6]:
        print("    mem %08X %-8s %s" % (ins.address, ins.mnemonic, ins.op_str))
    for ins in list(md.disasm(f[off:off+0x60], off))[:4]:
        print("    fil %08X %-8s %s" % (ins.address, ins.mnemonic, ins.op_str))
