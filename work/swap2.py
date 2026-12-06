import sys, re
sys.path.insert(0, r"D:\Desktop\ExAstris\work")
from mybundle import Bundle

def lz4_swapped(buf, usize):
    out = bytearray(); i = 0; n = len(buf)
    while i < n and len(out) < usize:
        tok = buf[i]; i += 1
        ll = tok & 0xF
        if ll == 15:
            while True:
                x = buf[i]; i += 1; ll += x
                if x != 255: break
        out += buf[i:i+ll]; i += ll
        if i + 2 > n: break
        off = buf[i] | (buf[i+1] << 8); i += 2
        ml = (tok >> 4) & 0xF
        if ml == 15:
            while True:
                x = buf[i]; i += 1; ml += x
                if x != 255: break
        ml += 4
        if off == 0 or off > len(out):
            return None
        s = len(out) - off
        for k in range(ml):
            out.append(out[s+k])
    return bytes(out)

p = r"D:\Desktop\ExAstris\raw\files\Download\ab\assets\res\maps\c02\hlod\c02_undergroundmarket\hlod0\p_undergroundmarket_rock_hlod_32_rock.prefab.ab"
data = open(p, "rb").read()
b = Bundle(data)
u, c, f = b.blocks[0]
res = lz4_swapped(data[b.data_start:b.data_start+c], u)
print("len", len(res))
print("head 96:", res[:96].hex(" "))
print("nonzero first 200:", [i for i, x in enumerate(res[:400]) if x][:20])
strs = re.findall(rb"[ -~]{6,}", res)
print("readable runs:", len(strs))
for s in strs[:15]:
    print("  ", s[:80])
