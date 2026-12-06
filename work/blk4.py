p = r"D:\Desktop\ExAstris\raw\files\Download\ab\assets\res\maps\c02\hlod\c02_undergroundmarket\hlod0\p_undergroundmarket_rock_hlod_32_rock.prefab.ab"
data = open(p, "rb").read()
pay = data[144:]
print("payload len", len(pay))
print("head 128:", pay[:128].hex())
print("tail 32:", pay[-32:].hex())
# xor adjacent 16-byte blocks to spot repeating key
for i in range(0, 64, 16):
    print(f"blk{i:02d}:", pay[i:i+16].hex())
