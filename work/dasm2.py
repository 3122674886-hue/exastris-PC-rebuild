import sys
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs")
import capstone
from capstone import Cs
P = r"D:\Desktop\ExAstris\work\native\libil2cpp.so"
d = open(P,"rb").read()
md = Cs(capstone.CS_ARCH_AARCH64, 0)
md.skipdata = True
code = d[0x1560fe4:0x1560fe4+0x300]
n=0
for ins in md.disasm(code, 0x1560fe4):
    print(f"{ins.address:08x}  {ins.mnemonic:<8} {ins.op_str}")
    n+=1
    if n>110: break
