import struct, sys
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs")
import lz4.block

p = r"D:\Desktop\ExAstris\raw\files\Download\ab\assets\res\maps\c02\hlod\c02_undergroundmarket\hlod0\p_undergroundmarket_rock_hlod_32_rock.prefab.ab"
data = open(p, "rb").read()
print("len", len(data))
for off in (129, 144, 128, 130, 140, 148):
    blob = data[off:off + 1857]
    for kw in (dict(uncompressed_size=8752), {}):
        try:
            r = lz4.block.decompress(blob, **kw)
            meta_size, file_size, ver, data_off = struct.unpack(">IIII", r[0:16])
            print(f"off={off} {'sized' if kw else 'auto'}: OK {len(r)} SFver={ver} meta={meta_size} file={file_size} dataoff={data_off}")
            break
        except Exception as e:
            print(f"off={off} {'sized' if kw else 'auto'}: ERR {str(e)[:40]}")
