import re
P = r"D:\Desktop\ExAstris\raw\files\il2cpp\Metadata\global-metadata.dat"
d = open(P, "rb").read()
off, cnt = 598460, 3_585_796
seg = d[off:off+min(cnt, 400000)]
IDCHARS = set(b"abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789_.<>`/+,-[]")
def score(b):
    good = sum(1 for x in b if x in IDCHARS)
    return good/len(b)
best = []
for k in range(256):
    dec = bytes(x ^ k for x in seg)
    s = score(dec)
    best.append((s, k, dec))
best.sort(reverse=True, key=lambda t: t[0])
for s, k, dec in best[:5]:
    sample = re.findall(rb"[\x20-\x7e]{6,40}", dec)[:6]
    print(f"key=0x{k:02x} score={s:.3f}", [x.decode('latin1') for x in sample])
