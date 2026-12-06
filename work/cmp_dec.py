import struct, math, os
old = open(r"D:\Desktop\ExAstris\work\meta_dec\global-metadata.dat","rb").read()
new = open(r"D:\Desktop\ExAstris\work\meta_dec2\global-metadata.dat","rb").read()
raw = open(r"D:\Desktop\ExAstris\raw\files\il2cpp\Metadata\global-metadata.dat","rb").read()
H = struct.unpack_from("<62i", new, 8)
secs = {"stringLiteral": (H[0],H[1]), "stringLiteralData": (H[2],H[3]), "string": (H[4],H[5]),
        "methods": (H[10],H[11]), "parameters": (H[20],H[21]), "fields": (H[22],H[23]),
        "typeDefinitions": (H[38],H[39]), "images": (H[40],H[41])}
for k,(o,s) in secs.items():
    same = old[o:o+s] == new[o:o+s]
    print(f"{k:18s} {'SAME' if same else 'DIFF'}")
# cipher windows
BLK = 0x10000
cip = 0; xored = 0; plain = 0
for b in range(len(raw)//BLK):
    base = b*BLK
    seg = raw[base+0x1000: base+0x5000]
    if not seg: break
    q = sum(1 for x in seg if x == 0x66)/len(seg)
    ent = 0.0
    for c in range(256):
        p = seg.count(c)/len(seg)
        if p: ent -= p*math.log2(p)
    if q > 0.15: xored += 1
    elif ent > 7.9: cip += 1
    else: plain += 1
print("windows: xor0x66=%d cipher=%d plain=%d" % (xored, cip, plain))
