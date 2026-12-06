import collections
p = r"D:\Desktop\ExAstris\raw\files\il2cpp\Metadata\global-metadata.dat"
d = open(p, "rb").read()
n = len(d)
print("size", n)
BLK = 256 * 1024
print(f"{'off':>10} {'res3==00':>9} {'res3==66':>9} {'zero%':>7}  top3")
for off in range(0, n, BLK):
    blk = d[off:off + BLK]
    r3 = blk[3::4]
    c = collections.Counter(r3)
    z = blk.count(0) / len(blk)
    top = [(hex(k), v) for k, v in c.most_common(3)]
    print(f"{off:10d} {c[0]/len(r3):9.1%} {c[0x66]/len(r3):9.1%} {z:7.2%}  {top}")
