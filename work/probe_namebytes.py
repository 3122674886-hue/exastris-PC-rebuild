P = r"D:\Desktop\ExAstris\work\native\libil2cpp.so"
d = open(P, "rb").read()
for va in (0x55bfd20, 0x55ae3fa, 0x4f719e0, 0x559ed98):
    print(hex(va), d[va:va+48])
