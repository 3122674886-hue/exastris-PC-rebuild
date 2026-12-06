"""Disassemble IL2CPP methods, taking code from the process memory image where the
on-disk bytes are still TPRT-encrypted (memory page differs from the file)."""
import argparse
import os
import struct
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs")

from capstone import Cs, CS_ARCH_AARCH64, CS_MODE_ARM  # noqa: E402

from rva import Rva  # noqa: E402

OUT = r"D:\Desktop\ExAstris\out\il2cpp\disasm"
MEMIMG = r"D:\Desktop\ExAstris\work\mem_code\guest_400023200000.bin"
PAGE = 4096

md = Cs(CS_ARCH_AARCH64, CS_MODE_ARM)
md.skipdata = True


class Dumper:
    def __init__(self):
        self.r = Rva()
        self.d = bytearray(self.r.d)
        self.mem = open(MEMIMG, "rb").read()
        n = min(len(self.mem), len(self.d))
        self.pages = {}
        for p in range(0, n, PAGE):
            seg_m = self.mem[p:p + PAGE]
            seg_f = self.d[p:p + PAGE]
            if len(seg_m) == len(seg_f) and seg_m != seg_f:
                self.pages[p] = True
                self.d[p:p + PAGE] = seg_m
        self.decrypted_pages = len(self.pages)
        H = struct.unpack_from("<62i", self.r.meta, 8)
        self.mo = H[10]
        self.il = self.r.il
        self.label = {}
        for k in self.r.rva:
            nm, decl, ret, pstart, gcont, token, flags, iflags, slot, pcount = \
                struct.unpack_from("<5iI4H", self.r.meta, self.mo + k * 32)
            tname = self.il.tdef_name(decl) or "?"
            self.label[self.r.rva[k]] = f"{tname}::{self.il.s(nm)}"
        self.by_rva = sorted(self.r.rva.items(), key=lambda kv: kv[1])

    def from_mem(self, rva):
        return (rva & ~(PAGE - 1)) in self.pages

    def end_of(self, rva):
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
        for ins in md.disasm(bytes(self.d[rva:end]), rva):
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
    ap.add_argument("--assembly")
    ap.add_argument("--rva")
    ap.add_argument("--max", type=int, default=0)
    args = ap.parse_args()

    dp = Dumper()
    r = dp.r
    print(f"decrypted pages overlaid: {dp.decrypted_pages} "
          f"({dp.decrypted_pages * PAGE / 1048576:.1f} MB)")

    if args.rva:
        rva = int(args.rva, 16)
        lines, junk = dp.disasm(rva)
        src = "mem" if dp.from_mem(rva) else "file"
        print(f"// RVA 0x{rva:X}  {dp.label.get(rva, '')}  [{src}]  {'JUNK' if junk else ''}")
        print("\n".join(lines))
        return

    os.makedirs(OUT, exist_ok=True)
    H = struct.unpack_from("<62i", r.meta, 8)
    io = H[40]
    total_plain = total_junk = total_mem = 0
    for i in range(H[41] // 40):
        v = struct.unpack_from("<10i", r.meta, io + i * 40)
        name = r.il.s(v[0])
        if args.assembly and name != args.assembly:
            continue
        im = r.images[i]
        if not im["n"]:
            continue
        buf = [f"// {name}  {im['n']} methods", ""]
        plain = junk = frommem = 0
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
            src = ""
            if dp.from_mem(rva):
                frommem += 1
                total_mem += 1
                src = "  [mem]"
            buf.append(f"// 0x{token:08X}  {label}  (RVA 0x{rva:X}){src}")
            buf.extend(lines)
            buf.append("")
        safe = name.replace("/", "_").replace("\\", "_")
        path = os.path.join(OUT, safe + ".asm")
        with open(path, "w", encoding="utf-8") as f:
            f.write("\n".join(buf))
        print(f"{name}: {plain} disassembled ({frommem} from memory), {junk} still junk "
              f"-> {os.path.getsize(path)/1e6:.1f} MB")
    print(f"TOTAL plain={total_plain} junk={total_junk} from_mem={total_mem}")


if __name__ == "__main__":
    main()
