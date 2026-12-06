import sys, time
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs")
from capstone import Cs, CS_ARCH_AARCH64, CS_MODE_ARM
d = open(r"D:\Desktop\ExAstris\work\native\libil2cpp.so","rb").read()
md = Cs(CS_ARCH_AARCH64, CS_MODE_ARM); md.skipdata = True
t0 = time.time()
hits = []
code = d[:0x657815c]
for i in md.disasm(code, 0):
    ops = i.op_str
    if "#0x4181" in ops:
        hits.append((i.address, i.mnemonic, ops))
        if len(hits) > 40: break
print("elapsed %.1fs hits %d" % (time.time()-t0, len(hits)))
for h in hits[:20]:
    print("%08X  %s %s" % h)
