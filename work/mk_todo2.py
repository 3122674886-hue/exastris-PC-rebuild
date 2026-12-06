import io, re, glob
map_rows = []
with io.open(r"D:\Desktop\ExAstris\work\ghidra_map.tsv", encoding="utf-8") as f:
    for line in f:
        p = line.rstrip("\n").split("\t")
        if len(p) >= 3:
            map_rows.append(int(p[0], 16))
idx_of = {r: i for i, r in enumerate(map_rows)}
done = set()
for pat in (r"D:\Desktop\ExAstris\work\pseudoA\shard*.c", r"D:\Desktop\ExAstris\work\pseudoB\shard*.c", r"D:\Desktop\ExAstris\work\pseudoC\shard*.c"):
    for p in glob.glob(pat):
        with io.open(p, "r", encoding="utf-8", errors="replace") as f:
            for line in f:
                m = re.match(r"^/\* .*RVA 0x([0-9a-f]+)", line)
                if m:
                    i = idx_of.get(int(m.group(1), 16))
                    if i is not None:
                        done.add(i)
rem = [i for i in range(len(map_rows)) if i not in done]
with io.open(r"D:\Desktop\ExAstris\work\todo_idx2.txt", "w", encoding="utf-8") as f:
    f.write("\n".join(str(i) for i in rem))
print("todo2", len(rem), "done", len(done))
