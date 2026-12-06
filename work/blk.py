import os, struct, sys
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs")
import lz4.block

p = r"D:\Desktop\ExAstris\raw\files\Download\ab\assets\res\maps\c02\hlod\c02_undergroundmarket\hlod0\p_undergroundmarket_rock_hlod_32_rock.prefab.ab"
data = open(p, "rb").read()
cbis, ubis = 65, 91

def try_at(off, label):
    blob = data[off:off + cbis]
    print(f"\n[{label}] off={off} blob[:16]={blob[:16].hex()}")
    for name, fn in [
        ("lz4", lambda: lz4.block.decompress(blob, uncompressed_size=ubis)),
        ("lz4_nosize", lambda: lz4.block.decompress(blob)),
    ]:
        try:
            r = fn()
            print(f"  {name}: ok {len(r)} bytes: {r.hex()}")
            # parse
            cnt = struct.unpack(">i", r[16:20])[0]
            print(f"  blockcount={cnt}")
            o = 20
            for i in range(min(cnt, 5)):
                u, c, f = struct.unpack(">IIH", r[o:o+10]); o += 10
                print(f"    block {i}: uncomp={u} comp={c} flags={f}")
            nc = struct.unpack(">i", r[o:o+4])[0]; o += 4
            print(f"  nodes={nc}")
            for i in range(min(nc, 3)):
                off2, sz, fl = struct.unpack(">qqI", r[o:o+20]); o += 20
                e = r.index(b"\x00", o)
                print(f"    node {i}: {off2} {sz} {fl} {r[o:e]!r}")
                o = e + 1
            return
        except Exception as e:
            print(f"  {name}: ERR {e}")

try_at(64, "after-align-16")
try_at(50, "right-after-flags")
try_at(len(data) - cbis, "at-end")
