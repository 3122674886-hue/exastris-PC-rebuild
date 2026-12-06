import struct, os
raw = open(r"D:\Desktop\ExAstris\raw\files\il2cpp\Metadata\global-metadata.dat","rb").read()
buf = bytearray(raw)
def printable_ratio(seg):
    n = sum(1 for c in seg if c == 0 or 32 <= c < 127)
    return n/len(seg)
# first 0x1000: assume encrypted (magic replaced)
for i in range(0x1000):
    buf[i] ^= 0x66
BLK = 0x10000
decided = 0
for b in range(len(buf)//BLK):
    s, e = b*BLK+0x1000, b*BLK+0x5000
    if e > len(buf): break
    before = printable_ratio(raw[s:e])
    after = printable_ratio(bytes(c ^ 0x66 for c in raw[s:e]))
    if after > before:
        for i in range(s, e): buf[i] ^= 0x66
        decided += 1
print("windows decrypted:", decided)
out = r"D:\Desktop\ExAstris\work\meta_dec3\global-metadata.dat"
os.makedirs(os.path.dirname(out), exist_ok=True)
open(out, "wb").write(bytes(buf))
H = struct.unpack_from("<62i", buf, 8)
to, n = H[38], H[39]//88
so, sl = H[4], H[5]
strs = bytes(buf)[so:so+sl]
ok = 0; tot = 0
for i in range(n):
    nm, ns = struct.unpack_from("<2i", buf, to + i*88)
    for idx in (nm, ns):
        tot += 1
        if 0 <= idx < len(strs):
            e2 = strs.find(b"\x00", idx)
            s2 = strs[idx:e2 if e2 > 0 else idx+40]
            if s2 and all(32 <= c < 127 for c in s2): ok += 1
print("names printable %d/%d" % (ok, tot))
sl_off, sl_sz, sld_off, sld_sz = H[0], H[1], H[2], H[3]
bad = 0; good = 0
for i in range(sl_sz//8):
    length, idx = struct.unpack_from("<Ii", buf, sl_off + i*8)
    if 0 <= idx <= sld_sz and 0 <= length <= 4096 and idx + length <= sld_sz and length > 0: good += 1
    else: bad += 1
print("literals good/bad: %d/%d" % (good, bad))
