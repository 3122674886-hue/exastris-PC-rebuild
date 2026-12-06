P = r"D:\Desktop\ExAstris\raw\files\il2cpp\Metadata\global-metadata.dat"
d = open(P, "rb").read()
def dump(off, n=64):
    for i in range(0, n, 16):
        chunk = d[off+i:off+i+16]
        asc = "".join(chr(b) if 32 <= b < 127 else "." for b in chunk)
        print(f"{off:9d} 0x{off:07x}  " + " ".join(f"{b:02x}" for b in chunk) + "  " + asc)
for off in (0x3FF000, 0x400000, 0x401000, 0x404000, 0x405000, 0x408000, 0x40C000, 0x410000):
    print("----", hex(off)); dump(off, 48)
# zero-fraction and 0x66 fraction per 4KB page for a 64KB window
for base in (0x400000, 0x500000):
    print("== window", hex(base))
    for k in range(16):
        seg = d[base+k*4096: base+(k+1)*4096]
        z = seg.count(0)/4096; f = seg.count(0x66)/4096
        print(f"  page {k:2d} zero={z:.2f} 66={f:.2f}")
