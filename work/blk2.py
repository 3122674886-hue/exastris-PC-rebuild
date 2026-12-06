import struct, sys
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs")
import lz4.block
from UnityPy.streams import EndianBinaryReader

p = r"D:\Desktop\ExAstris\raw\files\Download\ab\assets\res\maps\c02\hlod\c02_undergroundmarket\hlod0\p_undergroundmarket_rock_hlod_32_rock.prefab.ab"
data = open(p, "rb").read()
start = 129
blob = data[start:start + 1857]
print("blob head:", blob[:16].hex())
for label, kw in [("sized", dict(uncompressed_size=8752)), ("auto", {})]:
    try:
        r = lz4.block.decompress(blob, **kw)
        print(label, "ok", len(r), r[:32].hex())
    except Exception as e:
        print(label, "ERR", e)

# SerializedFile header probe
r = lz4.block.decompress(blob, uncompressed_size=8752)
meta_size, file_size, ver, data_off = struct.unpack(">IIII", r[0:16])
print(f"\nSF: metadata_size={meta_size} file_size={file_size} version={ver} data_offset={data_off}")
endian = r[16]
print("endian byte:", endian)
# version 22+: read m_EnableTypeTree at 20 if version>=22 ...
off = 20
if ver >= 22:
    print("reserved:", r[16:20].hex())
print("bytes 20..40:", r[20:40].hex())
