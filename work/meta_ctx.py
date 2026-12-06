p = r"D:\Desktop\ExAstris\raw\files\il2cpp\Metadata\global-metadata.dat"
d = open(p, "rb").read()
for off in (162462, 565225, 2013866, 2226957, 598460):
    print(f"\noffset {off}:")
    print("  raw:", d[off:off + 48])
    print("  xor66:", bytes(b ^ 0x66 for b in d[off:off + 48]))
