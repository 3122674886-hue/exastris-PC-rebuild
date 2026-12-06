import os
raw = bytearray(open(r"D:\Desktop\ExAstris\raw\files\il2cpp\Metadata\global-metadata.dat","rb").read())
cur = open(r"D:\Desktop\ExAstris\work\meta_dec\global-metadata.dat","rb").read()
# first 0x1000: always encrypted per earlier analysis (page0 q66=0.613)
enc = bytearray(raw)
for i in range(0x1000):
    enc[i] ^= 0x66
BLK = 0x10000
n_blocks = len(enc)//BLK
hit = 0
for b in range(n_blocks):
    base = b*BLK
    s, e = base+0x1000, base+0x5000
    if e > len(enc): break
    seg = enc[s:e]
    r = sum(1 for x in seg if x == 0x66)/len(seg)
    if r > 0.15:
        for i in range(s, e):
            enc[i] ^= 0x66
        hit += 1
print("blocks decrypted:", hit, "of", n_blocks)
os.makedirs(r"D:\Desktop\ExAstris\work\meta_dec2", exist_ok=True)
out = r"D:\Desktop\ExAstris\work\meta_dec2\global-metadata.dat"
open(out, "wb").write(enc)
print("wrote", out)
# compare with previous
diff = sum(1 for a, b in zip(enc, cur) if a != b)
print("bytes differing from old decrypt:", diff)
# validate string literal table
import struct
sl_off, sl_sz = struct.unpack_from("<62i", enc, 8)[0:2]
bad = 0
prev_idx = -1
for i in range(sl_sz//8):
    length, idx = struct.unpack_from("<Ii", enc, sl_off + i*8)
    if idx < 0 or idx + length > 464052:
        bad += 1
print("literal entries invalid:", bad, "of", sl_sz//8)
print("first pairs:", [struct.unpack_from("<II", enc, sl_off+i*8) for i in range(5)])
