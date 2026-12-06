P = r"D:\Desktop\ExAstris\raw\files\il2cpp\Metadata\global-metadata.dat"
d = open(P, "rb").read()
def dump(off, n=96):
    for i in range(0, n, 16):
        chunk = d[off+i:off+i+16]
        asc = "".join(chr(b) if 32 <= b < 127 else "." for b in chunk)
        print(f"{off+i:9d}  " + " ".join(f"{b:02x}" for b in chunk) + "  " + asc)
print("== around 258481 (MonoBehaviour)")
dump(258400, 192)
print("== around 2226957 (Assembly-CSharp)")
dump(2226900, 96)
print("== page 63 head (258048)")
dump(258048, 64)
print("== page 63 mid (259072)")
dump(259072, 64)
