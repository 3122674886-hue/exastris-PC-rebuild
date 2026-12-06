import struct
p = r"D:\Desktop\ExAstris\raw\files\il2cpp\Metadata\global-metadata.dat"
d = bytearray(open(p, "rb").read())
N = 4096
enc_pages = []
for off in range(0, len(d), N):
    blk = d[off:off + N]
    if blk.count(0x66) / len(blk) > 0.25:
        enc_pages.append(off)
print("encrypted pages:", len(enc_pages), "of", (len(d) + N - 1) // N)
print("first 40:", [p // N for p in enc_pages[:40]])

# decrypt detected pages
for off in enc_pages:
    for i in range(off, min(off + N, len(d))):
        d[i] ^= 0x66

d[0:4] = struct.pack("<I", 0xFAB11BAF)
d[4:8] = struct.pack("<I", 24)
out = r"D:\Desktop\ExAstris\work\native\gm_pages.dat"
open(out, "wb").write(d)
print("wrote", out, len(d))
words = struct.unpack_from("<16I", d, 0)
print("header:", [hex(w) for w in words])
