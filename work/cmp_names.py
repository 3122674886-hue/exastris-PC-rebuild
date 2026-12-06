import struct, random
def names(path):
    d = open(path,"rb").read()
    H = struct.unpack_from("<62i", d, 8)
    to, n = H[38], H[39]//88
    so, sl = H[4], H[5]
    strs = d[so:so+sl]
    out = []
    for i in range(n):
        nm, ns = struct.unpack_from("<2i", d, to + i*88)
        for idx in (nm, ns):
            if 0 <= idx < len(strs):
                e = strs.find(b"\x00", idx)
                out.append(strs[idx:e if e>0 else idx+40])
    return out
for path in (r"D:\Desktop\ExAstris\work\meta_dec\global-metadata.dat",
             r"D:\Desktop\ExAstris\work\meta_dec2\global-metadata.dat"):
    lst = names(path)
    ok = sum(1 for s in lst if s and all(32 <= c < 127 for c in s))
    print(path.split("\\")[-2], "printable %d / %d" % (ok, len(lst)))
