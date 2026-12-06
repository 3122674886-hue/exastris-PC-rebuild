import statistics
P = r"D:\Desktop\ExAstris\raw\files\il2cpp\Metadata\global-metadata.dat"
d = open(P, "rb").read()
B = 65536
inside = []; outside = []
for base in range(0, len(d), B):
    blk = d[base:base+B]
    if len(blk) < B: break
    a = blk[0x1000:0x5000]; b = blk[:0x1000] + blk[0x5000:]
    inside.append(a.count(0x66)/len(a))
    outside.append(b.count(0x66)/len(b))
def summ(xs, nm):
    print(nm, "mean=%.3f min=%.3f max=%.3f median=%.3f" % (statistics.mean(xs), min(xs), max(xs), statistics.median(xs)))
summ(inside, "inside [0x1000,0x5000)")
summ(outside, "outside")
print("regular blocks:", len(inside))
