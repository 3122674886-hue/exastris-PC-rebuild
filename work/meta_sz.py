import struct
P = r"D:\Desktop\ExAstris\work\meta_dec\global-metadata.dat"
d = open(P, "rb").read()
H = struct.unpack_from("<62i", d, 8)
S = {i: H[i] for i in range(62)}
img_off, img_sz = S[2*20], S[2*20+1]
td_off, td_sz = S[2*19], S[2*19+1]
print("images off/size", img_off, img_sz, "typedeffs", td_off, td_sz)
IMG_SZ = 40
nimg = img_sz // IMG_SZ
print("images:", nimg)
tot = 0
starts = []
for i in range(nimg):
    nameIndex, asmIndex, typeStart, typeCount, expStart, expCount, entryPoint, token, caStart, caCount = struct.unpack_from("<10i", d, img_off + i*IMG_SZ)
    tot += typeCount
    starts.append(typeStart)
print("sum typeCount:", tot, "max typeStart:", max(starts))
for sz in (88, 92, 96, 104):
    if td_sz % sz == 0:
        print("size", sz, "entries", td_sz // sz, "match sum:", td_sz//sz == tot)
# name sanity for size 92 and 88
soff, ssz = S[8], S[9]
for sz in (88, 92, 96, 104):
    n = td_sz // sz
    ok = 0
    for i in range(0, min(n, 3000)):
        nm = struct.unpack_from("<I", d, td_off + i*sz)[0]
        if 0 <= nm < ssz: ok += 1
    print("size", sz, "name-in-range(first 3000):", ok)
