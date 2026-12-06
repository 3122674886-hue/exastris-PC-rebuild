import io, re, glob, json
map_rows = []
with io.open(r"D:\Desktop\ExAstris\work\ghidra_map.tsv", encoding="utf-8") as f:
    for line in f:
        p = line.rstrip("\n").split("\t")
        if len(p) >= 3:
            map_rows.append(int(p[0], 16))
idx_of = {r: i for i, r in enumerate(map_rows)}
shards = 8
size = -(-len(map_rows) // shards)
res = {}
for k in range(shards):
    p = r"D:\Desktop\ExAstris\work\pseudoA\shard%d.c" % k
    last = k * size - 1
    try:
        with io.open(p, "r", encoding="utf-8", errors="replace") as f:
            for line in f:
                m = re.match(r"^/\* .*RVA 0x([0-9a-f]+)", line)
                if m:
                    i = idx_of.get(int(m.group(1), 16))
                    if i is not None and i > last:
                        last = i
    except FileNotFoundError:
        pass
    start = k * size
    end = min(start + size, len(map_rows))
    res[k] = [last + 1, end]
print(json.dumps({"size": size, "total": len(map_rows), "remaining": res}, indent=1))
io.open(r"D:\Desktop\ExAstris\work\remaining.json", "w", encoding="utf-8").write(json.dumps(res))
