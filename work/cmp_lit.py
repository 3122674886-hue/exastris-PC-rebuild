import struct
def score(path):
    buf = open(path,"rb").read()
    H = struct.unpack_from("<62i", buf, 8)
    sl_off, sl_sz, sld_off, sld_sz = H[0], H[1], H[2], H[3]
    good = bad = 0
    for i in range(sl_sz//8):
        length, idx = struct.unpack_from("<Ii", buf, sl_off + i*8)
        if 0 <= idx <= sld_sz and 0 <= length <= 4096 and idx + length <= sld_sz and length > 0: good += 1
        else: bad += 1
    return good, bad
for p in (r"D:\Desktop\ExAstris\work\meta_dec\global-metadata.dat",
          r"D:\Desktop\ExAstris\work\meta_dec2\global-metadata.dat",
          r"D:\Desktop\ExAstris\work\meta_dec3\global-metadata.dat"):
    g, b = score(p)
    print(p.split("\\")[-2], "literals good/bad", g, b)
