import struct
p = r"D:\Desktop\ExAstris\raw\files\il2cpp\Metadata\global-metadata.dat"
d = open(p, "rb").read(64)
print("size:", len(open(p, "rb").read()))
print("head:", d[:32].hex(" "))
magic, ver = struct.unpack("<II", d[:8])
print(f"magic=0x{magic:08X} version={ver}")
if magic != 0xFAB11BAF:
    print("  -> NOT standard metadata magic (encrypted or packed)")
