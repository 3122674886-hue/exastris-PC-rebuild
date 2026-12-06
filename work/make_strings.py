import struct, os
path = r"D:\Desktop\ExAstris\work\meta_dec\global-metadata.dat"
buf = open(path,"rb").read()
H = struct.unpack_from("<62i", buf, 8)
sl_off, sl_sz, sld_off, sld_sz = H[0], H[1], H[2], H[3]
out = r"D:\Desktop\ExAstris\out\il2cpp\strings.txt"
rows = []
okc = badc = 0
for i in range(sl_sz//8):
    length, idx = struct.unpack_from("<Ii", buf, sl_off + i*8)
    if 0 <= idx <= sld_sz and 0 <= length <= 4096 and idx + length <= sld_sz:
        raw = buf[sld_off+idx: sld_off+idx+length]
        try:
            text = raw.decode("utf-8")
            printable = all(32 <= ord(c) < 127 or c in "\n\t" for c in text)
        except Exception:
            text = raw.decode("utf-8", "replace"); printable = False
        if length == 0:
            rows.append(f"{i}\t0\t(empty)"); okc += 1
        elif printable:
            rows.append(f"{i}\t{length}\t{text.replace(chr(9), '\\t').replace(chr(10), '\\n')}"); okc += 1
        else:
            rows.append(f"{i}\t{length}\t<binary> {raw[:40].hex()}"); okc += 1
    else:
        rows.append(f"{i}\t-\t<ENCRYPTED WINDOW>")
        badc += 1
with open(out, "w", encoding="utf-8") as f:
    f.write("# index\tlength\ttext\n")
    f.write("\n".join(rows))
print("wrote", out, os.path.getsize(out), "bytes; ok", okc, "encrypted", badc)
# show some samples
import random
random.seed(3)
sample = [r for r in rows if "\t" in r and not r.endswith("WINDOW>")]
for s in random.sample(sample, 8):
    print("  ", s[:100])
