p = r"D:\Desktop\ExAstris\raw\files\il2cpp\Metadata\global-metadata.dat"
d = open(p, "rb").read()
for off in (0, 4096 * 5, 4096 * 17, 4096 * 21, 4096 * 38):
    print(f"\n=== page {off//4096} (offset {off}) ===")
    for i in range(0, 96, 32):
        print("  raw   ", d[off + i:off + i + 32].hex(" "))
        print("  asc   ", "".join(chr(b) if 32 <= b < 127 else "." for b in d[off + i:off + i + 32]))
