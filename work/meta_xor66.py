import struct
p = r"D:\Desktop\ExAstris\raw\files\il2cpp\Metadata\global-metadata.dat"
d = open(p, "rb").read()
flat = bytes(b ^ 0x66 for b in d[:0x200])
print("after XOR 0x66:")
words = struct.unpack_from("<32I", flat, 0)
for i, w in enumerate(words):
    print(f"  [{i*4:3d}] {w:#010x} {w}")
print("\nmagic-ish first 8 bytes:", flat[:8].hex(" "))
print("last offset+size check vs file size", len(d))
