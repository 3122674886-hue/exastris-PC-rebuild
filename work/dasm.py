"""Disassemble an AArch64 VA range of libil2cpp.so with capstone (6.x naming)."""
import sys, os

P = r"D:\Desktop\ExAstris\work\native\libil2cpp.so"
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs")
import capstone
from capstone import Cs

ARCH = getattr(capstone, "CS_ARCH_AARCH64", None)
MODE = getattr(capstone, "CS_MODE_LITTLE_ENDIAN", 0)

d = open(P, "rb").read()
LOADS = [(0x0, 0x0, 0x657815C), (0x6578160, 0x6588160, 0x709600),
         (0x6C90000, 0x6ED0000, 0x2DF0), (0x6C90000, 0x6EE0000, 0x47F8),
         (0x6C94000, 0x6EE8000, 0x4F2C)]


def v2o(va):
    for off, pv, fs in LOADS:
        if pv <= va < pv + fs:
            return off + (va - pv)
    return None


md = Cs(ARCH, MODE)
md.detail = True


def dis(va_start, length, show_bytes=False):
    off = v2o(va_start)
    if off is None:
        print("VA not mapped", hex(va_start))
        return
    code = d[off:off + length]
    for ins in md.disasm(code, va_start):
        extra = ""
        m = ins.mnemonic
        if m in ("b", "bl", "cbz", "cbnz", "tbz", "tbnz", "adr", "adrp", "ldr") and ins.operands:
            op = ins.operands[-1]
            try:
                if op.type == 2 and op.imm:
                    extra = "   -> " + hex(op.imm)
            except Exception:
                pass
        bs = " ".join("%02x" % b for b in ins.bytes) if show_bytes else ""
        print(f"{ins.address:08x}  {bs:<12} {m:<8} {ins.op_str}{extra}")


if __name__ == "__main__":
    start = int(sys.argv[1], 16)
    ln = int(sys.argv[2], 16) if len(sys.argv) > 2 else 0x200
    dis(start, ln, show_bytes="--bytes" in sys.argv)
