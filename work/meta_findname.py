import struct, re
P = r"D:\Desktop\ExAstris\work\meta_dec\global-metadata.dat"
d = open(P, "rb").read()
H = struct.unpack_from("<62i", d, 8)
S = {i: H[i] for i in range(62)}
print("sections:", [(i//2, S[i], S[i+1]) for i in range(0, 62, 2)])
soff, ssz = S[8], S[9]
strings = bytes(d[soff:soff+ssz])
ID = re.compile(rb"^[A-Za-z_<>.$`0-9/\[\]]{1,80}$")
td_off, td_sz = S[38], S[39]
N = td_sz // 88
scores = [0]*16
for i in range(0, N, 7):
    ints = struct.unpack_from("<16i", d, td_off + i*88)
    for k in range(16):
        v = ints[k]
        if 0 <= v < len(strings)-1:
            e = strings.find(b"\x00", v)
            if 0 < e - v <= 80 and ID.match(strings[v:e]):
                scores[k] += 1
print("plausible-name hits per int index:", scores, "of", len(range(0, N, 7)))
