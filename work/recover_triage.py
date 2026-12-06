#!/usr/bin/env python3
"""Quick triage: for each RVA print a one-line verdict + a 3-line body preview.

Usage: python work/recover_triage.py 0x2EEC17C 0x1EB7CEC ...
Reads out/il2cpp/recover/pseudo_idx.tsv (rva -> file/start/end) and
disasm_idx.tsv, so it never loads the 140 MB pseudo files whole.
"""
import sys, os, json

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
PS = os.path.join(ROOT, "out", "il2cpp", "pseudo")
DS = os.path.join(ROOT, "out", "il2cpp", "disasm")


def norm(x):
    return hex(int(x, 16)) if isinstance(x, str) else hex(int(x))


def load_idx(path):
    out = {}
    with open(path, encoding="utf-8") as f:
        for line in f:
            p = line.rstrip("\n").split("\t")
            if len(p) < 5:
                continue
            out.setdefault(norm(p[0]), []).append(p)
    return out


def read_range(fname, start, end):
    start, end = int(start), int(end)
    with open(fname, encoding="utf-8", errors="replace") as f:
        for i, line in enumerate(f, 1):
            if i < start:
                continue
            if i > end:
                break
            yield line.rstrip("\n")


def main():
    pidx = load_idx(os.path.join(ROOT, "out", "il2cpp", "recover", "pseudo_idx.tsv"))
    didx = load_idx(os.path.join(ROOT, "out", "il2cpp", "recover", "disasm_idx.tsv"))
    for arg in sys.argv[1:]:
        rva = norm(arg)
        print("=" * 70)
        print("RVA", arg)
        p = pidx.get(rva)
        if p:
            for e in p:
                fname, start, end, header, quality = e[1], e[2], e[3], e[4], e[5]
                if quality.startswith("FAIL"):
                    print("  pseudo: DECOMP FAILED")
                    continue
                body = list(read_range(os.path.join(PS, fname), start, end))
                tl = (body[2].strip() if len(body) > 2 else "")
                halt = any("halt_baddata" in b for b in body)
                print(f"  pseudo: {header}  lines={len(body)}  {'HALT-STUB' if halt else 'code'}  ret={tl[:40]}")
                prev = [b for b in body[3:] if b.strip()][:4]
                for b in prev:
                    print("     |", b[:110])
        else:
            print("  pseudo: none")
        d = didx.get(rva)
        if d:
            for e in d:
                print(f"  disasm: {e[2]}..{e[3]} ({int(e[3])-int(e[2])} lines)  {e[4][:60]}")
        else:
            print("  disasm: none")


if __name__ == "__main__":
    main()
