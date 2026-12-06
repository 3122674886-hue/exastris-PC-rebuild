import re, math, collections
p = r"D:\Desktop\ExAstris\raw\files\il2cpp\Metadata\global-metadata.dat"
d = open(p, "rb").read()
print("size", len(d))

# readable ASCII runs
runs = re.findall(rb"[\x20-\x7e]{8,}", d)
print("ascii runs >=8:", len(runs))
for r in runs[:15]:
    print("  ", r[:70])

# entropy per 64KB
print("\nentropy per 64KB:")
for i in range(0, min(len(d), 64 * 20), 64 * 1024):
    blk = d[i:i + 64 * 1024]
    c = collections.Counter(blk)
    H = -sum((v / len(blk)) * math.log2(v / len(blk)) for v in c.values())
    top = c.most_common(3)
    print(f"  {i//1024:6d}K H={H:.2f} top={[(hex(k), v) for k, v in top]}")

# byte histogram overall
c = collections.Counter(d)
print("\ntop 10 bytes:", [(hex(k), v) for k, v in c.most_common(10)])
print("zero count:", c[0], "0x66 count:", c[0x66])
