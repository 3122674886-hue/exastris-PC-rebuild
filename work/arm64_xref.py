"""Find AArch64 code that references a given VA: ADRP + ADD imm12 pattern.

Pure python, no deps. Scans the executable PT_LOAD only.
"""
import struct, sys, time

P = r"D:\Desktop\ExAstris\work\native\libil2cpp.so"
TARGETS = {}
TARGETS["global-metadata.dat"] = 0x5627A08

d = open(P, "rb").read()
n = len(d)

# executable segment from earlier probe
CODE_OFF, CODE_VA, CODE_SZ = 0x0, 0x0, 0x657815C


def find_refs(va_target, span=6):
    page = va_target & ~0xFFF
    hits = []
    lo, hi = CODE_OFF, CODE_OFF + CODE_SZ - 4
    words = struct.unpack_from("<%dI" % ((hi - lo) // 4), d, lo)
    base_va = CODE_VA
    for i, w in enumerate(words):
        if (w & 0x9F000000) != 0x90000000:
            continue
        rd = w & 0x1F
        immlo = (w >> 29) & 0x3
        immhi = (w >> 5) & 0x7FFFF
        imm = ((immhi << 2) | immlo)
        if imm & (1 << 20):
            imm -= 1 << 21
        pc = base_va + i * 4
        tgt = (pc & ~0xFFF) + (imm << 12)
        if tgt != page:
            continue
        for j in range(1, span + 1):
            if i + j >= len(words):
                break
            w2 = words[i + j]
            if (w2 & 0xFF800000) == 0x91000000 and ((w2 >> 5) & 0x1F) == rd:
                imm12 = (w2 >> 10) & 0xFFF
                sh = (w2 >> 22) & 0x3
                add_va = tgt + (imm12 << (12 if sh == 1 else 0))
                if add_va == va_target:
                    hits.append((pc, pc + j * 4, w, w2))
                    break
    return hits


for name, tgt in TARGETS.items():
    t0 = time.time()
    hits = find_refs(tgt)
    print(f"{name} @ {tgt:#x}: {len(hits)} refs  ({time.time()-t0:.1f}s)")
    for pc, pad, w, w2 in hits[:40]:
        print(f"   adrp@{pc:#x} add@{pad:#x}  {w:08x} {w2:08x}")
