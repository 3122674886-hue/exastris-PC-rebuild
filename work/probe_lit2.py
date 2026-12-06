import struct
P = r"D:\Desktop\ExAstris\work\meta_dec\global-metadata.dat"
d = open(P, "rb").read()
print("first 64 bytes of stringLiteral table:", d[256:256+64].hex())
print("first 96 bytes of literal data:", d[134408:134408+96])
for i in range(6):
    length, idx = struct.unpack_from("<Ii", d, 256 + i*8)
    print(i, "len", length, "idx", idx)
