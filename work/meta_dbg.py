import struct
P = r"D:\Desktop\ExAstris\work\meta_dec\global-metadata.dat"
d = open(P, "rb").read()
H = struct.unpack_from("<62i", d, 8)
S = {i: H[i] for i in range(62)}
strings = bytes(d[S[8]:S[8]+S[9]])
def at(v, n=48):
    if not (0 <= v < len(strings)): return None
    return strings[v:v+n]
print("strings[28854:]:", at(28854))
for i in range(16):
    v = struct.unpack_from("<i", d, 13638456 + i*4)[0]
    print(i, v, at(v, 32))
print("--- raw bytes of first type def")
base = 13638456
print(d[base:base+88].hex())
