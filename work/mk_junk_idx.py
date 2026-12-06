import io
rvas = []
for line in io.open(r"D:\Desktop\ExAstris\work\junk_test.txt", encoding="utf-8"):
    line = line.strip()
    if line:
        rvas.append(int(line, 16))
idx = {}
with io.open(r"D:\Desktop\ExAstris\work\ghidra_map.tsv", encoding="utf-8") as f:
    for i, line in enumerate(f):
        p = line.split("\t")
        if len(p) >= 3:
            idx[int(p[0], 16)] = i
out = [idx[r] for r in rvas if r in idx]
io.open(r"D:\Desktop\ExAstris\work\junk_idx.txt", "w", encoding="utf-8").write("\n".join(map(str, out)))
print("indices", len(out))
