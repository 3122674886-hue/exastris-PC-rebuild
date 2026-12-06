import struct
raw = open(r"D:\Desktop\ExAstris\raw\files\il2cpp\Metadata\global-metadata.dat","rb").read()
def score(buf, tag):
    H = struct.unpack_from("<62i", buf, 8)
    to, n = H[38], H[39]//88
    so, sl = H[4], H[5]
    strs = buf[so:so+sl]
    ok = 0; tot = 0
    for i in range(n):
        nm, ns = struct.unpack_from("<2i", buf, to + i*88)
        for idx in (nm, ns):
            tot += 1
            if 0 <= idx < len(strs):
                e = strs.find(b"\x00", idx)
                s = strs[idx:e if e > 0 else idx+40]
                if s and all(32 <= c < 127 for c in s): ok += 1
    # literals
    sl_off, sl_sz, sld_off, sld_sz = H[0], H[1], H[2], H[3]
    good = 0
    for i in range(sl_sz//8):
        length, idx = struct.unpack_from("<Ii", buf, sl_off + i*8)
        if 0 <= idx and 0 <= length <= 4096 and idx + length <= sld_sz and length > 0:
            good += 1
    print(f"{tag:12s} names {ok}/{tot}  literals_plausible {good}/{sl_sz//8}")
a = bytearray(raw)
for i in range(8, len(a)): a[i] ^= 0x66
score(bytes(a), "xor-all")
score(raw, "raw")
old = open(r"D:\Desktop\ExAstris\work\meta_dec\global-metadata.dat","rb").read()
score(old, "windows-all")
new = open(r"D:\Desktop\ExAstris\work\meta_dec2\global-metadata.dat","rb").read()
score(new, "windows-det")
