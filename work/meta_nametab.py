P = r"D:\Desktop\ExAstris\raw\files\il2cpp\Metadata\global-metadata.dat"
d = open(P, "rb").read()
off = 598460
for i in range(0, 256, 16):
    chunk = d[off+i:off+i+16]
    asc = "".join(chr(b) if 32 <= b < 127 else "." for b in chunk)
    print(f"+{i:04x}  " + " ".join(f"{b:02x}" for b in chunk) + "  " + asc)
# byte histogram of the section
seg = d[off:off+200000]
import collections
c = collections.Counter(seg)
print("distinct bytes:", len(c))
print("top:", c.most_common(12))
print("zeros:", c[0]/len(seg), "0x66:", c[0x66]/len(seg))
