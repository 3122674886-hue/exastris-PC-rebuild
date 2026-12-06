import sys, struct, os
src = r"D:\Desktop\ExAstris\raw\files\il2cpp\Metadata\global-metadata.dat"
d = bytearray(open(src, "rb").read())
ver = int(sys.argv[1]) if len(sys.argv) > 1 else 24
skip = int(sys.argv[2]) if len(sys.argv) > 2 else 8
for i in range(skip, len(d)):
    d[i] ^= 0x66
d[8:] = d[8:]
# the first 8 bytes were replaced by a marker; restore magic + version
d[0:4] = struct.pack("<I", 0xFAB11BAF)
d[4:8] = struct.pack("<I", ver)
out = rf"D:\Desktop\ExAstris\work\native\gm_v{ver}.dat"
open(out, "wb").write(d)
print("wrote", out, len(d), "ver", ver, d[:16].hex(" "))
