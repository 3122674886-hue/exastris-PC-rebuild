import struct
P = r"D:\Desktop\ExAstris\work\meta_dec\global-metadata.dat"
d = open(P, "rb").read()
sl_off, sl_sz, sld_off, sld_sz = 256, 134152, 134408, 464052
lits = []
for i in range(sl_sz//8):
    length, idx = struct.unpack_from("<Ii", d, sl_off + i*8)
    raw = d[sld_off+idx: sld_off+idx+length]
    lits.append(raw)
print("count", len(lits), "max len", max(len(x) for x in lits))
for i in (0,1,2,10,100,500,2000,5000,10000,16000):
    print(i, len(lits[i]), lits[i][:60])
printable = sum(1 for x in lits if x and all(32 <= c < 127 for c in x))
print("printable:", printable)
