p = r"D:\Desktop\ExAstris\raw\files\il2cpp\Metadata\global-metadata.dat"
d = open(p, "rb").read(1 << 20)
N = 4096
rows = []
for off in range(0, len(d), N):
    blk = d[off:off + N]
    if not blk:
        break
    r66 = blk.count(0x66) / len(blk)
    r00 = blk.count(0) / len(blk)
    prin = sum(1 for b in blk if 32 <= b < 127) / len(blk)
    rows.append((off, r66, r00, prin))

# print compact map
print("page  %66   %00   %printable")
for off, r66, r00, prin in rows[:64]:
    bar = "#" * int(prin * 40)
    print(f"{off//N:5d} {r66:5.1%} {r00:5.1%} {prin:5.1%} {bar}")
print("...")
enc = [r for r in rows if r[1] > 0.25]
print(f"pages with >25% 0x66: {len(enc)} of {len(rows)}")
if enc:
    print("first:", enc[0][0], "last:", enc[-1][0])
