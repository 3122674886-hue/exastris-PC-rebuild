"""Dump a method's pseudo body (and optional disasm) with a callee legend.

Usage: python work/recover_show.py 0x2EEB924 [--disasm] [--max 400]
"""
import argparse
import os
import re
import sys

ROOT = r"D:\Desktop\ExAstris"
IL2CPP = os.path.join(ROOT, "out", "il2cpp")
REC = os.path.join(IL2CPP, "recover")


def norm(x):
    return hex(int(x, 16))


def load(name):
    d = {}
    with open(os.path.join(REC, name), encoding="utf-8") as f:
        for line in f:
            p = line.rstrip("\n").split("\t")
            d[norm(p[0])] = p
    return d


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("rva", nargs="+")
    ap.add_argument("--disasm", action="store_true")
    ap.add_argument("--max", type=int, default=500)
    a = ap.parse_args()
    for one in a.rva:
        dump_one(one, a)


def dump_one(one, a):
    print("")
    print("#### %s" % one)
    rva = norm(one if one.lower().startswith("0x") else "0x" + one)
    pid, did = load("pseudo_idx.tsv"), load("disasm_idx.tsv")
    sym = {}
    with open(os.path.join(REC, "rva2sym.tsv"), encoding="utf-8") as f:
        for line in f:
            p = line.rstrip("\n").split("\t")
            sym[norm(p[0])] = p[1]

    body = ""
    p = pid.get(rva)
    if p and not (len(p) > 5 and p[5].startswith("FAIL")):
        fp = os.path.join(IL2CPP, "pseudo", p[1])
        s, e = int(p[2]), int(p[3])
        with open(fp, encoding="utf-8", errors="replace") as f:
            lines = f.readlines()
        body = "".join(lines[s - 1:min(e, s - 1 + a.max)])
        print("--- PSEUDO %s..%s (q=%s) ---" % (s, e, p[5] if len(p) > 5 else "OK"))
        print(body)
    else:
        print("--- PSEUDO: %s ---" % ("FAIL" if p else "MISSING"))
    if a.disasm:
        d = did.get(rva)
        if d:
            fp = os.path.join(IL2CPP, "disasm", d[1])
            s, e = int(d[2]), int(d[3])
            with open(fp, encoding="utf-8", errors="replace") as f:
                lines = f.readlines()
            print("--- DISASM %s..%s ---" % (s, e))
            print("".join(lines[s - 1:min(e, s - 1 + a.max)]))
        else:
            print("--- DISASM: MISSING ---")

    # callee legend. Ghidra loaded the image at +0x1000000, so call targets in the
    # pseudo body are real_rva + 0x100000; try both.
    calls = sorted(set(re.findall(r"func_(0x[0-9a-fA-F]+)", body)))
    if calls:
        print("--- CALLEES ---")
        for c in calls:
            raw = int(c, 16)
            for cand in (raw, raw - 0x100000):
                k = hex(cand)
                if k in sym:
                    print("  %-10s %s%s" % (c, sym[k], "" if cand == raw else "   [+0x1000000 bias]"))
                    break
            else:
                print("  %-10s ?" % c)


if __name__ == "__main__":
    main()
