import struct, re
P = r"D:\Desktop\ExAstris\work\meta_dec\global-metadata.dat"
d = open(P, "rb").read()
H = struct.unpack_from("<62i", d, 8)
soff, ssz = H[4], H[5]
strings = bytes(d[soff:soff+ssz])
print("string table head:", strings[:24])
def s(v):
    if not (0 <= v < len(strings)): return "<bad>"
    e = strings.find(b"\x00", v)
    return strings[v:e].decode("utf-8", "replace") if 0 <= e - v <= 200 else "<bad>"
td_off, td_sz = H[38], H[39]
N = td_sz // 88
ID = re.compile(rb"^[A-Za-z_<>.$`0-9/\[\],]{1,80}$")
ok = 0; tot = 0
for i in range(0, N, 5):
    nm = struct.unpack_from("<i", d, td_off + i*88)[0]
    ns = struct.unpack_from("<i", d, td_off + i*88 + 4)[0]
    tot += 1
    if s(nm) != "<bad>" and ID.match(s(nm).encode("utf-8", "replace")): ok += 1
print("name plausibility:", ok, "/", tot)
for i in (0, 1, 2, 3, 10, 100, 5000, 12000, 18942):
    ints = struct.unpack_from("<16i", d, td_off + i*88)
    u16 = struct.unpack_from("<8H", d, td_off + i*88 + 64)
    print(i, repr(s(ints[0])), "| ns:", repr(s(ints[1])), "| ints2-8:", ints[2:9], "counts:", u16[:4])
