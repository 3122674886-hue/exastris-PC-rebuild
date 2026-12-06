import struct
P = r"D:\Desktop\ExAstris\work\meta_dec\global-metadata.dat"
d = open(P, "rb").read()
sl_off, sl_sz = 256, 134152
def pair(i):
    a, b = struct.unpack_from("<II", d, sl_off + i*8)
    return a, b
for i in list(range(0,6)) + list(range(496,506)) + list(range(1996,2006)) + list(range(16760,16769)):
    print(i, pair(i))
