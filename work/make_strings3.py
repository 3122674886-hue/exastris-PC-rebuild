import struct, os
buf = open(r"D:\Desktop\ExAstris\work\mem_meta\global-metadata.dat","rb").read()
H = struct.unpack_from("<62i", buf, 8)
sl_off, sl_sz, sld_off, sld_sz = H[0], H[1], H[2], H[3]
def clean(t): return all((c.isprintable() or c in "\n\t") for c in t)
rows = []; ok = bin_ = cjk = 0; longest = (0, "")
for i in range(sl_sz//8):
    length, idx = struct.unpack_from("<Ii", buf, sl_off + i*8)
    raw = buf[sld_off+idx: sld_off+idx+length]
    try:
        text = raw.decode("utf-8")
    except Exception:
        rows.append(f"{i}\t{length}\t<binary> {raw[:32].hex()}"); bin_ += 1; continue
    if length == 0:
        rows.append(f"{i}\t0\t"); ok += 1
    elif clean(text):
        flat = text.replace("\t", "\\t").replace("\n", "\\n").replace("\r", "\\r")
        rows.append(f"{i}\t{length}\t{flat}"); ok += 1
        if any("\u4e00" <= c <= "\u9fff" for c in text): cjk += 1
        if len(text) > longest[0]: longest = (len(text), text[:60])
    else:
        rows.append(f"{i}\t{length}\t<binary> {raw[:32].hex()}"); bin_ += 1
out = r"D:\Desktop\ExAstris\out\il2cpp\strings.txt"
with open(out, "w", encoding="utf-8") as f:
    f.write("# index\tlength\ttext\n")
    f.write("\n".join(rows))
print("wrote", out, os.path.getsize(out), "bytes; good", ok, "cjk", cjk, "binary", bin_)
print("longest:", longest[0], repr(longest[1]))
import random
random.seed(9)
vals = [r for r in rows if not r.endswith(">") and "\t" in r]
for s in random.sample(vals, 8): print("  ", s[:120])
