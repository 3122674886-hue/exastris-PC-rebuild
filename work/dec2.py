import sys
sys.path.insert(0, r"D:\Desktop\ExAstris\work")
from mybundle import Bundle

PREFIX = b"\x00" * 65536

def dec(buf, usize, swap=True, dict_prefix=b"", pad=b""):
    """pad: bytes conceptually preceding output (dict)."""
    out = bytearray(dict_prefix)
    base = len(dict_prefix)
    i = 0; n = len(buf)
    while i < n and (len(out) - base) < usize:
        tok = buf[i]; i += 1
        if swap:
            ll = tok & 0xF
        else:
            ll = tok >> 4
        if ll == 15:
            while True:
                x = buf[i]; i += 1; ll += x
                if x != 255: break
        out += buf[i:i+ll]; i += ll
        if i + 2 > n: break
        off = buf[i] | (buf[i+1] << 8); i += 2
        if swap:
            ml = (tok >> 4) & 0xF
        else:
            ml = tok & 0xF
        if ml == 15:
            while True:
                x = buf[i]; i += 1; ml += x
                if x != 255: break
        ml += 4
        if off == 0 or off > len(out):
            return None, f"bad off {off} outlen {len(out)}"
        s = len(out) - off
        for k in range(ml):
            out.append(out[s+k])
    return bytes(out[base:]), "ok"

p = r"D:\Desktop\ExAstris\raw\files\Download\ab\assets\res\maps\c02\hlod\c02_undergroundmarket\hlod0\p_undergroundmarket_rock_hlod_32_rock.prefab.ab"
data = open(p, "rb").read()
b = Bundle(data)
u, c, f = b.blocks[0]
pay = data[b.data_start:b.data_start+c]
print("node size", b.nodes[0][1], "block uncomp", u)

for name, kw in [
    ("swap_nodict", dict(swap=True)),
    ("swap_dict64k", dict(swap=True, dict_prefix=PREFIX)),
    ("std_dict64k", dict(swap=False, dict_prefix=PREFIX)),
]:
    r, msg = dec(pay, u, **kw)
    if r is None:
        print(f"{name}: FAIL {msg}")
        continue
    import struct
    ms, fs, ver, do = struct.unpack(">IIII", r[0:16])
    print(f"{name}: len={len(r)} metaSize={ms} fileSize={fs} version={ver} dataOffset={do} head={r[:16].hex(' ')}")
