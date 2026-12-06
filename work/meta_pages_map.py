import re
P = r"D:\Desktop\ExAstris\raw\files\il2cpp\Metadata\global-metadata.dat"
d = open(P, "rb").read()
PS = 4096
def stats(b):
    n = len(b) or 1
    q00 = b.count(0)/n
    q66 = b.count(0x66)/n
    alpha = sum(1 for x in b if 65 <= x <= 90 or 97 <= x <= 122)/n
    return q00, q66, alpha
npages = (len(d)+PS-1)//PS
cls = []
for i in range(npages):
    b = d[i*PS:(i+1)*PS]
    q00, q66, alpha = stats(b)
    if alpha > 0.35:
        c = "T"      # text, likely plaintext
    elif q66 > 0.12 and q00 < 0.06:
        c = "C"      # encrypted
    elif q00 > 0.12 and q66 < 0.06:
        c = "P"      # plaintext numeric
    else:
        c = "?"
    cls.append(c)
from collections import Counter
print("pages", npages, Counter(cls))
# compact map, 64 pages per line
line = []
for i, c in enumerate(cls):
    line.append(c)
    if (i+1) % 64 == 0:
        print(f"{i-63:5d} " + "".join(line)); line = []
if line: print(" " * 6 + "".join(line))
