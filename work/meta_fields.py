import struct
P = r"D:\Desktop\ExAstris\work\meta_dec\global-metadata.dat"
d = open(P, "rb").read()
H = struct.unpack_from("<62i", d, 8)
S = {i: H[i] for i in range(62)}
soff, ssz = S[8], S[9]
strings = bytes(d[soff:soff+ssz])
def s(i):
    if not (0 <= i < len(strings)): return "<bad>"
    e = strings.find(b"\x00", i)
    return strings[i:e].decode("utf-8", "replace")
td_off, td_sz = S[38], S[39]
N = td_sz // 88
for i in list(range(6)) + [100, 5000, 12000]:
    ints = struct.unpack_from("<16i", d, td_off + i*88)
    u16 = struct.unpack_from("<8H", d, td_off + i*88 + 64)
    print(i, s(ints[0])[:40], "| ns:", s(ints[1])[:20], "| ints:", ints[2:9], "u16:", u16[:4])
