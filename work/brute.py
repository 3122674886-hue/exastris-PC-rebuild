import sys, zlib, bz2, lzma, struct
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs")
import lz4.block
try:
    import brotli
except ImportError:
    brotli = None

p = r"D:\Desktop\ExAstris\raw\files\Download\ab\assets\res\maps\c02\hlod\c02_undergroundmarket\hlod0\p_undergroundmarket_rock_hlod_32_rock.prefab.ab"
data = open(p, "rb").read()
U = 8752
found = []
for off in range(120, 260):
    blob = data[off:]
    for name, fn in [
        ("lz4", lambda b: lz4.block.decompress(b, uncompressed_size=U)),
        ("zlib", lambda b: zlib.decompress(b)),
        ("raw-deflate", lambda b: zlib.decompress(b, -15)),
        ("bz2", lambda b: bz2.decompress(b)),
        ("lzma", lambda b: lzma.decompress(b)),
        ("brotli", (lambda b: brotli.decompress(b)) if brotli else (lambda b: (_ for _ in ()).throw(ImportError()))),
    ]:
        try:
            r = fn(blob)
            if len(r) >= 100:
                found.append((off, name, len(r), r[:24].hex()))
                print(off, name, len(r), r[:24].hex())
                break
        except Exception:
            pass
print("found:", len(found))
