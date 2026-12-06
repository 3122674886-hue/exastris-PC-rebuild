import sys
sys.path.insert(0, r"D:\Desktop\ExAstris\work")
from mybundle import Bundle

def lz4_swapped(buf, usize):
    out = bytearray()
    i = 0
    n = len(buf)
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
            return None, f"bad offset {off} at outlen {len(out)} i={i}"
        start = len(out) - off
        for k in range(ml):
            out.append(out[start + k])
    return bytes(out), "ok"

p = r"D:\Desktop\ExAstris\raw\files\Download\ab\assets\res\maps\c02\hlod\c02_undergroundmarket\hlod0\p_undergroundmarket_rock_hlod_32_rock.prefab.ab"
data = open(p, "rb").read()
b = Bundle(data)
off = b.data_start
u, c, f = b.blocks[0]
res, msg = lz4_swapped(data[off:off+c], u)
print("result:", msg, "len", len(res) if res else 0)
if res:
    print("head:", res[:48].hex(" "))
