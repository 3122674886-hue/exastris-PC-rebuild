import struct
mem = open(r"D:\Desktop\ExAstris\work\mem_meta\global-metadata.dat","rb").read()
dec = open(r"D:\Desktop\ExAstris\work\meta_dec\global-metadata.dat","rb").read()
ranges = []
i = 0
n = len(mem)
while i < n:
    if mem[i] != dec[i]:
        j = i
        while j < n and mem[j] != dec[j]: j += 1
        ranges.append((i, j))
        i = j
    else:
        i += 1
print("diff ranges:", len(ranges), "total bytes", sum(b-a for a, b in ranges))
for a, b in ranges[:10]:
    print("  %#x-%#x (%d)" % (a, b, b-a))
H = struct.unpack_from("<62i", mem, 8)
sl_off, sl_sz, sld_off, sld_sz = H[0], H[1], H[2], H[3]
good = bad = 0
for k in range(sl_sz//8):
    length, idx = struct.unpack_from("<Ii", mem, sl_off + k*8)
    if 0 <= idx <= sld_sz and 0 <= length <= 8192 and idx + length <= sld_sz: good += 1
    else: bad += 1
print("literals good/bad:", good, bad)
