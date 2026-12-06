"""Disassemble IL2CPP methods using the RVA table.

Uses the resolved method pointers (rva.py) and capstone; `bl` targets are annotated
with the declared type/method name when the target is itself a known method start.
"""
import argparse
import os
import struct
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs")

from capstone import Cs, CS_ARCH_AARCH64, CS_MODE_ARM  # noqa: E402

from rva import Rva  # noqa: E402

OUT = r"D:\Desktop\ExAstris\out\il2cpp\disasm"

md = Cs(CS_ARCH_AARCH64, CS_MODE_ARM)
md.skipdata = True
md.detail = False


class Dumper:
    def __init__(self):
        self.r = Rva()
        self.d = self.r.d
        H = struct.unpack_from("<62i", self.r.meta, 8)
        self.mo = H[10]
        self.to = H[38]
        self.il = self.r.il
        # method index -> label
        self.label = {}
        for k in self.r.rva:
            nm, decl, ret, pstart, gcont, token, flags, iflags, slot, pcount = \
                struct.unpack_from("<5iI4H", self.r.meta, self.mo + k * 32)
            tname = self.il.tdef_name(decl) or "?"
            self.label[self.r.rva[k]] = f"{tname}::{self.il.s(nm)}"
        self.by_rva = sorted(self.r.rva.items(), key=lambda kv: kv[1])

    def end_of(self, rva):
        # next method start above rva (within 0x2000) else rva + 0x800
        lo, hi = 0, len(self.by_rva) - 1
        nxt = None
        while lo <= hi:
            mid = (lo + hi) // 2
            if self.by_rva[mid][1] <= rva:
                lo = mid + 1
            else:
                nxt = self.by_rva[mid][1]
                hi = mid - 1
        if nxt is not None and nxt - rva <= 0x2000:
            return nxt
        return rva + 0x800

    def disasm(self, rva, limit_insn=400):
        end = self.end_of(rva)
        out = []
        for ins in md.disasm(self.d[rva:end], rva):
            if ins.mnemonic == ".byte":
                return out, True
            line = f"    {ins.address:08X}  {ins.mnemonic:<10} {ins.op_str}"
            if ins.mnemonic in ("bl", "b") and ins.op_str.startswith("#0x"):
                try:
                    tgt = int(ins.op_str[1:], 16)
                except ValueError:
                    tgt = None
                if tgt is not None and tgt in self.label:
                    line += f"   ; {self.label[tgt]}"
            out.append(line)
            if len(out) >= limit_insn:
                break
            if ins.mnemonic == "ret":
                break
        return out, False


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--assembly", help="only this assembly (e.g. Assembly-CSharp.dll)")
    ap.add_argument("--rva", help="disassemble a single rva (hex)")
    ap.add_argument("--max", type=int, default=0, help="limit functions per assembly")
    args = ap.parse_args()

    dp = Dumper()
    r = dp.r

    if args.rva:
        rva = int(args.rva, 16)
        lines, junk = dp.disasm(rva)
        print(f"// RVA 0x{rva:X}  {dp.label.get(rva, '')}  {'JUNK/encrypted' if junk else ''}")
        print("\n".join(lines))
        return

    os.makedirs(OUT, exist_ok=True)
    H = struct.unpack_from("<62i", r.meta, 8)
    io = H[40]
    total_plain = total_junk = 0
    for i in range(H[41] // 40):
        v = struct.unpack_from("<10i", r.meta, io + i * 40)
        name = r.il.s(v[0])
        if args.assembly and name != args.assembly:
            continue
        im = r.images[i]
        if not im["n"]:
            continue
        buf = [f"// {name}  {im['n']} methods", ""]
        plain = junk = 0
        count = 0
        for k in range(im["lo"], im["hi"]):
            rva = r.of(k)
            if not rva:
                continue
            nm, decl, ret, pstart, gcont, token, flags, iflags, slot, pcount = \
                struct.unpack_from("<5iI4H", r.meta, dp.mo + k * 32)
            label = dp.label.get(rva, "")
            lines, is_junk = dp.disasm(rva)
            if is_junk or not lines:
                junk += 1
                total_junk += 1
                continue
            plain += 1
            total_plain += 1
            buf.append(f"// 0x{token:08X}  {label}  (RVA 0x{rva:X})")
            buf.extend(lines)
            buf.append("")
            count += 1
            if args.max and count >= args.max:
                break
        safe = name.replace("/", "_").replace("\\", "_")
        path = os.path.join(OUT, safe + ".asm")
        with open(path, "w", encoding="utf-8") as f:
            f.write("\n".join(buf))
        print(f"{name}: {plain} disassembled, {junk} protected -> {os.path.getsize(path)/1e6:.1f} MB")
    print(f"TOTAL plain={total_plain} junk={total_junk}")


if __name__ == "__main__":
    main()
