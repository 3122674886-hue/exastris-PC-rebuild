import io, sys, re
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs")
from capstone import Cs, CS_ARCH_AARCH64, CS_MODE_ARM

MAP = r"D:\Desktop\ExAstris\work\ghidra_map.tsv"
OUT = r"D:\Desktop\ExAstris\work\ghidra_map2.tsv"
d = open(r"D:\Desktop\ExAstris\work\native\libil2cpp.so", "rb").read()
md = Cs(CS_ARCH_AARCH64, CS_MODE_ARM)
rows = []
bad = 0
with io.open(MAP, encoding="utf-8") as f:
    for line in f:
        p = line.rstrip("\n").split("\t")
        if len(p) < 3:
            continue
        rva = int(p[0], 16)
        ok = False
        try:
            for ins in md.disasm(d[rva:rva + 8], rva):
                ok = ins.mnemonic not in (".byte", ".long", "invalid")
                break
        except Exception:
            ok = False
        if not ok:
            bad += 1
            p[1] = "#SKIP"
        rows.append(p)
with io.open(OUT, "w", encoding="utf-8", newline="\n") as f:
    for p in rows:
        f.write("\t".join(p) + "\n")
print("rows", len(rows), "skip", bad)
