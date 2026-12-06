import struct, os, re
SRC = r"D:\Desktop\ExAstris\raw\files\il2cpp\Metadata\global-metadata.dat"
OUT = r"D:\Desktop\ExAstris\work\meta_dec"
os.makedirs(OUT, exist_ok=True)
d = bytearray(open(SRC, "rb").read())
PS = 4096
fixed = 0; amb = 0
for i in range(0, len(d), PS):
    seg = d[i:i+PS]
    n = len(seg) or 1
    q66 = seg.count(0x66)/n
    q00 = seg.count(0x00)/n
    if q66 > 0.15:
        for j in range(i, min(i+PS, len(d))):
            d[j] ^= 0x66
        fixed += 1
    elif q66 > 0.04 and q00 < 0.10:
        amb += 1
print("pages xored:", fixed, "ambiguous:", amb)
# restore standard header magic/version
struct.pack_into("<II", d, 0, 0xFAB11BAF, 24)
p = os.path.join(OUT, "global-metadata.dat")
open(p, "wb").write(d)
print("wrote", p, len(d))
# validate header
off_cnt = struct.unpack_from("<62i", d, 8)
print("first fields:", off_cnt[:8])
# check string section text quality
strings_off, strings_cnt = off_cnt[4], off_cnt[5]
seg = bytes(d[strings_off: strings_off+strings_cnt])
ss = re.findall(rb"[\x20-\x7e]{8,50}", seg)
print("string section sample:", [s.decode('latin1') for s in ss[:8]])
print("count strings:", len(ss))
# type definitions
td_off, td_cnt = off_cnt[38], off_cnt[39]
print("typeDefs off/cnt:", td_off, td_cnt, "=> entries", td_cnt//88)
