import re, collections, math
P = r"D:\Desktop\ExAstris\work\native\libil2cpp.so"
d = open(P,"rb").read()
def hexdump(off, n=128):
    for i in range(0, n, 16):
        chunk = d[off+i:off+i+16]
        print(f"{off+i:08x}  " + " ".join(f"{b:02x}" for b in chunk))
def ent(b):
    c = collections.Counter(b); n=len(b)
    return -sum(v/n*math.log2(v/n) for v in c.values())
print("== around 0x1560fc0")
hexdump(0x1560fb0, 0x80)
print("== 0x1561000")
hexdump(0x1561000, 0x80)
pat = bytes.fromhex("d3556f87")
idx = [m.start() for m in re.finditer(re.escape(pat), d)]
print("occurrences of d3 55 6f 87:", len(idx), [hex(x) for x in idx[:10]])
pat2 = bytes.fromhex("da61ec86")
print("occurrences of da 61 ec 86:", len([m.start() for m in re.finditer(re.escape(pat2), d)]))
print("entropy 0x1561000..0x1562000:", round(ent(d[0x1561000:0x1562000]),3))
print("entropy 0x1560d00..0x1560e00:", round(ent(d[0x1560d00:0x1560e00]),3))
print("entropy 0x1000..0x2000:", round(ent(d[0x1000:0x2000]),3))
# scan whole file for 64-byte blocks with entropy>7.7 and count
hi=[]
for off in range(0, len(d)-64, 64):
    if ent(d[off:off+64]) > 7.75:
        hi.append(off)
print("high-entropy 64B blocks:", len(hi), "of", len(d)//64)
if hi:
    runs=[]; s=hi[0]; p=hi[0]
    for x in hi[1:]:
        if x==p+64: p=x
        else: runs.append((s,p)); s=x; p=x
    runs.append((s,p))
    runs.sort(key=lambda r: r[1]-r[0], reverse=True)
    print("largest runs:", [(hex(a), hex(b), b-a+64) for a,b in runs[:12]])
