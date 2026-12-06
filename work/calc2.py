import io, re, json
map_rows = []
with io.open(r"D:\Desktop\ExAstris\work\ghidra_map.tsv", encoding="utf-8") as f:
    for line in f:
        p = line.rstrip("\n").split("\t")
        if len(p) >= 3:
            map_rows.append(int(p[0], 16))
idx_of = {r: i for i, r in enumerate(map_rows)}
done = set()
import glob
for pat in (r"D:\Desktop\ExAstris\work\pseudoA\shard*.c", r"D:\Desktop\ExAstris\work\pseudoB\shard*.c"):
    for p in glob.glob(pat):
        with io.open(p, "r", encoding="utf-8", errors="replace") as f:
            for line in f:
                m = re.match(r"^/\* .*RVA 0x([0-9a-f]+)", line)
                if m:
                    i = idx_of.get(int(m.group(1), 16))
                    if i is not None:
                        done.add(i)
rem = [i for i in range(len(map_rows)) if i not in done]
print("total", len(map_rows), "done", len(done), "remaining", len(rem))
# split into 7 contiguous blocks
k = 7
blocks = []
n = len(rem)
per = -(-n // k)
for j in range(k):
    part = rem[j * per:(j + 1) * per]
    if part:
        blocks.append([part[0], part[-1] + 1])
io.open(r"D:\Desktop\ExAstris\work\remaining2.json", "w", encoding="utf-8").write(json.dumps(blocks))
print("blocks", blocks)
