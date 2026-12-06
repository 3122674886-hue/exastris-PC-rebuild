import struct
mem = open(r"D:\Desktop\ExAstris\work\mem_meta\global-metadata.dat","rb").read()
dec = open(r"D:\Desktop\ExAstris\work\meta_dec\global-metadata.dat","rb").read()
print("sizes", len(mem), len(dec))
for off in (0, 0x100000, 0x200000, 0x800000, 0xC00000):
    print(hex(off), "same" if mem[off:off+16] == dec[off:off+16] else "diff", mem[off:off+8].hex(), dec[off:off+8].hex())
w0 = mem[0x1000:0x5000]; d0 = dec[0x1000:0x5000]
diff = sum(1 for a, b in zip(w0, d0) if a != b)
print("cipher window diff bytes:", diff, "/", len(w0))
print("mem window head:", w0[:32].hex())
# literal table entries 480..2527 live at 256 + 480*8 .. 256 + 2527*8
a, b = 256 + 480*8, 256 + 2528*8
print("literal table bytes 480..2527 diff:", sum(1 for x, y in zip(mem[a:b], dec[a:b]) if x != y), "/", b-a)
# try decode literals from memory
H = struct.unpack_from("<62i", mem, 8)
sl_off, sl_sz, sld_off, sld_sz = H[0], H[1], H[2], H[3]
print("sections", sl_off, sl_sz, sld_off, sld_sz)
for i in (0, 1, 480, 481, 942, 2527, 2528, 16000):
    length, idx = struct.unpack_from("<Ii", mem, sl_off + i*8)
    ok = 0 <= idx <= sld_sz and 0 <= length <= 8192 and idx + length <= sld_sz
    s = ""
    if ok:
        s = mem[sld_off+idx: sld_off+idx+length].decode("utf-8", "replace")
    print(i, "len", length, "idx", idx, "ok" if ok else "BAD", repr(s[:60]))
