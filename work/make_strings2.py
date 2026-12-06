import struct, os, unicodedata
buf = open(r"D:\Desktop\ExAstris\work\meta_dec\global-metadata.dat","rb").read()
H = struct.unpack_from("<62i", buf, 8)
sl_off, sl_sz, sld_off, sld_sz = H[0], H[1], H[2], H[3]
def clean(t):
    return all((c.isprintable() or c in "\n\t") for c in t)
rows = []; okc = enc = bin_ = cjk = 0
for i in range(sl_sz//8):
    length, idx = struct.unpack_from("<Ii", buf, sl_off + i*8)
    if not (0 <= idx <= sld_sz and 0 <= length <= 8192 and idx + length <= sld_sz):
        rows.append(f"{i}\t-\t<ENCRYPTED>"); enc += 1; continue
    raw = buf[sld_off+idx: sld_off+idx+length]
    try:
        text = raw.decode("utf-8")
    except Exception:
        rows.append(f"{i}\t{length}\t<binary> {raw[:32].hex()}"); bin_ += 1; continue
    if length == 0:
        rows.append(f"{i}\t0\t"); okc += 1
    elif clean(text):
        flat = text.replace("\t", "\\t").replace("\n", "\\n").replace("\r", "\\r")
        rows.append(f"{i}\t{length}\t{flat}"); okc += 1
        if any("\u4e00" <= c <= "\u9fff" for c in text): cjk += 1
    else:
        rows.append(f"{i}\t{length}\t<binary> {raw[:32].hex()}"); bin_ += 1
out = r"D:\Desktop\ExAstris\out\il2cpp\strings.txt"
with open(out, "w", encoding="utf-8") as f:
    f.write("# index\tlength\ttext\n")
    f.write("\n".join(rows))
print("wrote", out, os.path.getsize(out), "bytes")
print("ok", okc, "cjk", cjk, "binary", bin_, "encrypted", enc)
import random
random.seed(5)
print("samples:")
for s in random.sample([r for r in rows if "\t" in r and not r.startswith("#")], 10):
    print("  ", s[:110])
