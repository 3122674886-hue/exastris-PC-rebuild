raw = open(r"D:\Desktop\ExAstris\raw\files\il2cpp\Metadata\global-metadata.dat","rb").read()
dec = open(r"D:\Desktop\ExAstris\work\meta_dec\global-metadata.dat","rb").read()
print("sizes", len(raw), len(dec))
def ratio(buf, off, n=4096):
    seg = buf[off:off+n]
    return sum(1 for b in seg if b == 0x66)/len(seg)
print("page  raw_q66  dec_q66")
for p in list(range(0, 12)) + [16, 20, 24, 32, 40, 60, 100]:
    off = p*4096
    if off+4096 > len(raw): break
    print("%5d  %.3f    %.3f" % (p, ratio(raw, off), ratio(dec, off)))
