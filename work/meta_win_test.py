import re
P = r"D:\Desktop\ExAstris\raw\files\il2cpp\Metadata\global-metadata.dat"
d = open(P, "rb").read()
def sample(seg, tag):
    ss = re.findall(rb"[\x20-\x7e]{5,40}", seg)
    print(f"  {tag}: {len(ss)} runs", [s.decode('latin1') for s in ss[:6]])
for base in (9*65536, 20*65536, 100*65536):
    blk = d[base:base+65536]
    w = blk[0x1000:0x5000]
    print("block", base, "0x%x" % base)
    sample(w, "raw ")
    sample(bytes(x ^ 0x66 for x in w), "xor ")
print("== name table after xor of its window")
seg = d[593920:606208]
dec = bytes(x ^ 0x66 for x in seg)
ss = re.findall(rb"[\x20-\x7e]{4,30}", dec)
print([s.decode('latin1') for s in ss[:20]])
