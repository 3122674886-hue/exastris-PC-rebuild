import io, glob, re
hdr = re.compile(r"^// (.+?)  RVA 0x([0-9A-F]+)$")
clean = set()
for p in glob.glob(r"D:\Desktop\ExAstris\out\il2cpp\pseudo\*.c"):
    cur = None; body = []
    def flush():
        if cur is not None:
            b = "".join(body)
            if "halt_baddata" not in b and "Bad instruction" not in b:
                clean.add(cur)
    for line in io.open(p, "r", encoding="utf-8", errors="replace"):
        m = hdr.match(line)
        if m:
            flush(); cur = int(m.group(2), 16); body = []
        elif cur is not None:
            body.append(line)
    flush()
print("clean", len(clean))
idx = []
with io.open(r"D:\Desktop\ExAstris\work\ghidra_map.tsv", encoding="utf-8") as f:
    for i, line in enumerate(f):
        p = line.split("\t")
        if len(p) >= 3:
            r = int(p[0], 16)
            if r not in clean:
                idx.append(i)
io.open(r"D:\Desktop\ExAstris\work\todo_idx3.txt", "w", encoding="utf-8").write("\n".join(map(str, idx)))
print("need patched pass", len(idx))
