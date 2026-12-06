import re
P = r"D:\Desktop\ExAstris\raw\files\il2cpp\Metadata\global-metadata.dat"
d = open(P, "rb").read()
PS = 4096
def show(page, dec=True, n=10):
    seg = d[page*PS:(page+1)*PS]
    tag = "raw"
    if dec:
        seg = bytes(b ^ 0x66 for b in seg); tag = "xor66"
    strs = re.findall(rb"[\x20-\x7e]{8,40}", seg)
    print(f"-- page {page} {tag}: alpha={sum(1 for b in seg if 65<=b<=90 or 97<=b<=122)/len(seg):.2f} strings={len(strs)}")
    for s in strs[:n]:
        print("     ", s.decode("latin1"))
for p in (1025, 1026, 1029, 1030, 5, 6):
    show(p, True)
print("=== raw text of page 1025 (first 200 printable runs)")
show(1025, False, 8)
