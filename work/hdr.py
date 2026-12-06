import os, struct, sys
root = r"D:\Desktop\ExAstris\raw\files\Download\ab\assets\res\maps\c02\hlod\c02_undergroundmarket\hlod0"
p = os.path.join(root, "p_undergroundmarket_rock_hlod_32_rock.prefab.ab")
data = open(p, "rb").read()
print("size", len(data))
print("data[30:70]:", data[30:70])
i = 30
size = struct.unpack(">q", data[i:i+8])[0]; i += 8
cbis = struct.unpack(">I", data[i:i+4])[0]; i += 4
ubis = struct.unpack(">I", data[i:i+4])[0]; i += 4
flags = struct.unpack(">I", data[i:i+4])[0]; i += 4
print(f"size={size} cbis={cbis} ubis={ubis} flags=0x{flags:x} next_off={i}")
print("bytes after flags:", data[i:i+24])
print("tail:", data[-40:])
