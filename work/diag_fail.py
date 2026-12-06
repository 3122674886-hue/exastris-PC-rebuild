import io, os, sys
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs")
p = r"D:\Desktop\ExAstris\work\pseudo_t2.c"
bad = good = 0
with io.open(p, "r", encoding="utf-8", errors="replace") as f:
    for line in f:
        if line.startswith("/* ") and "RVA 0x" in line:
            if "DECOMP FAILED" in line:
                bad += 1
                if bad <= 3: print("FAIL:", line.strip()[:150])
            else:
                good += 1
print("good", good, "bad", bad)
from capstone import *
d = open(r"D:\Desktop\ExAstris\work\native\libil2cpp_patched.so","rb").read()
md = Cs(CS_ARCH_AARCH64, CS_MODE_ARM); md.skipdata = True
off = 0x162df9c
print("bytes", d[off:off+24].hex(" "))
for i, ins in enumerate(md.disasm(d[off:off+120], off)):
    print("   ", hex(ins.address), ins.mnemonic, ins.op_str)
    if i > 8: break
