import struct
d = open(r"D:\Desktop\ExAstris\work\meta_dec2\global-metadata.dat","rb").read()
H = struct.unpack_from("<62i", d, 8)
sl_off, sl_sz, sld_off, sld_sz = H[0], H[1], H[2], H[3]
bad = []
for i in range(sl_sz//8):
    length, idx = struct.unpack_from("<Ii", d, sl_off + i*8)
    if idx < 0 or idx + length > sld_sz:
        bad.append((i, length, idx))
print("invalid:", len(bad), "first:", bad[:6], "last:", bad[-3:])
lits = []
for i in range(sl_sz//8):
    length, idx = struct.unpack_from("<Ii", d, sl_off + i*8)
    lits.append(d[sld_off+idx: sld_off+idx+length] if 0 <= idx <= sld_sz else b"")
for i in (1, 10, 100, 496, 1000, 2000, 5000, 10000, 16760):
    print(i, len(lits[i]), lits[i][:50])
print("printable:", sum(1 for x in lits if x and all(32 <= c < 127 for c in x)))
