import struct, os, re
SRC = r"D:\Desktop\ExAstris\raw\files\il2cpp\Metadata\global-metadata.dat"
OUT = r"D:\Desktop\ExAstris\work\meta_dec"
os.makedirs(OUT, exist_ok=True)
d = bytearray(open(SRC, "rb").read())
print("head [0,0x1000) q66=%.3f" % (d[:0x1000].count(0x66)/0x1000))
B = 65536
n = 0
for base in range(0, len(d), B):
    for j in range(0x1000, min(0x5000, len(d)-base)):
        d[base+j] ^= 0x66
        n += 1
for j in range(0, min(0x1000, len(d))):
    d[j] ^= 0x66
print("bytes xored:", n + 0x1000)
struct.pack_into("<II", d, 0, 0xFAB11BAF, 24)
p = os.path.join(OUT, "global-metadata.dat")
open(p, "wb").write(bytes(d))
print("wrote", p, len(d))
hdr = struct.unpack_from("<62i", d, 8)
soff, scnt = hdr[4], hdr[5]
seg = bytes(d[soff:soff+scnt])
names = seg.split(b"\x00")
print("name entries:", len(names), "first 12:", [x.decode('latin1', 'replace') for x in names[:12]])
for kw in (b"PlayerController", b"BattleManager", b"ExAstris", b"GameMain", b"Damage"):
    print(kw.decode(), "->", seg.find(kw))
