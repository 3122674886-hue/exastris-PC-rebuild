"""Merge Ghidra pseudocode shards (pseudoA..pseudoD) into per-assembly .c files."""
import io
import glob
import json
import os
import re

WORK = r"D:\Desktop\ExAstris\work"
OUT = r"D:\Desktop\ExAstris\out\il2cpp\pseudo"
HDR = re.compile(r"^/\* (.+?)  \|  (.+?)  \|  RVA 0x([0-9a-f]+)(.*?)\*/")


def collect():
    blocks = {}
    for d in ("pseudoA", "pseudoB", "pseudoC", "pseudoD"):
        for p in sorted(glob.glob(os.path.join(WORK, d, "shard*.c"))):
            cur = None
            buf = []
            with io.open(p, "r", encoding="utf-8", errors="replace") as f:
                for line in f:
                    m = HDR.match(line)
                    if m:
                        if cur:
                            blocks.setdefault(cur[2], (cur, buf))
                        asm, label, rva, tail = m.group(1), m.group(2), int(m.group(3), 16), m.group(4)
                        if "DECOMP FAILED" in tail or "SKIPPED" in tail:
                            cur, buf = None, []
                        else:
                            cur, buf = (asm, label, rva), []
                        continue
                    if cur is not None:
                        buf.append(line)
            if cur:
                blocks.setdefault(cur[2], (cur, buf))
    return blocks


def main():
    blocks = collect()
    os.makedirs(OUT, exist_ok=True)
    by_asm = {}
    for rva, ((asm, label, _), buf) in blocks.items():
        by_asm.setdefault(asm, []).append((rva, label, "".join(buf).strip()))
    total = 0
    idx = []
    for asm, items in sorted(by_asm.items()):
        items.sort()
        safe = re.sub(r"[^A-Za-z0-9_.-]", "_", asm)
        path = os.path.join(OUT, safe + ".c")
        with io.open(path, "w", encoding="utf-8", newline="\n") as f:
            for rva, label, body in items:
                f.write("// %s  RVA 0x%X\n// %s\n%s\n\n" % (asm, rva, label, body))
                idx.append("%X\t%s\t%s" % (rva, asm, label))
        total += len(items)
    with io.open(os.path.join(OUT, "index.tsv"), "w", encoding="utf-8", newline="\n") as f:
        f.write("\n".join(idx) + "\n")
    with io.open(os.path.join(OUT, "stats.json"), "w", encoding="utf-8") as f:
        json.dump({"functions": total, "assemblies": len(by_asm),
                   "files": {a: len(v) for a, v in sorted(by_asm.items())}}, f, indent=1)
    print("merged", total, "functions into", len(by_asm), "files")


if __name__ == "__main__":
    main()
