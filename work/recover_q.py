"""Print quality/size for a batch of RVA candidates (one per line: rva [label])."""
import os
import sys

ROOT = r"D:\Desktop\ExAstris"
REC = os.path.join(ROOT, "out", "il2cpp", "recover")


def norm(x):
    return hex(int(x, 16))


def load(name):
    d = {}
    with open(os.path.join(REC, name), encoding="utf-8") as f:
        for line in f:
            p = line.rstrip("\n").split("\t")
            d[norm(p[0])] = p
    return d


pid, did = load("pseudo_idx.tsv"), load("disasm_idx.tsv")
sym = {}
with open(os.path.join(REC, "rva2sym.tsv"), encoding="utf-8") as f:
    for line in f:
        p = line.rstrip("\n").split("\t")
        sym[norm(p[0])] = p[1]

for raw in sys.argv[1:]:
    rva = norm(raw if raw.lower().startswith("0x") else "0x" + raw)
    p, d = pid.get(rva), did.get(rva)
    q = "-"
    if p:
        q = (p[5] if len(p) > 5 else "OK")
        q = q.split(":")[0] + ("(%d)" % (int(p[3]) - int(p[2])) if q in ("OK", "WARN") else "")
    print("%-12s %-46s pseudo=%-10s disasm=%s" % (
        rva, sym.get(rva, "?"), q, (int(d[3]) - int(d[2])) if d else "-"))
