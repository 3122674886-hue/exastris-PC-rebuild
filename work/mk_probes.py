d = open(r"D:\Desktop\ExAstris\work\meta_dec\global-metadata.dat","rb").read()
raw = open(r"D:\Desktop\ExAstris\raw\files\il2cpp\Metadata\global-metadata.dat","rb").read()
for off in (0x100000, 0x200000, 0x800000, 0xC00000, 0xE00000):
    probe = d[off:off+16]
    print(hex(off), probe.hex(), "in dec:", d.count(probe), "in raw:", raw.count(probe))
print("enc magic raw:", raw[:8].hex(), "count", raw.count(raw[:8]))
