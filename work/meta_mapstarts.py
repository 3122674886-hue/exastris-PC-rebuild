import struct
P = r"D:\Desktop\ExAstris\work\meta_dec\global-metadata.dat"
d = open(P, "rb").read()
H = struct.unpack_from("<62i", d, 8)
td_off, td_sz = H[38], H[39]
N = td_sz // 88
rows = []
for i in range(N):
    base = td_off + i*88
    ints = struct.unpack_from("<16i", d, base)
    u16 = struct.unpack_from("<8H", d, base+64)
    rows.append((ints, u16))
# u16 order guess: method, property, field, event, nested, vtable, interfaces, ifaceoff
for k in range(8, 16):
    for ci, cname in ((0,"method"),(1,"property"),(2,"field"),(3,"event"),(4,"nested"),(5,"vtable"),(6,"iface"),(7,"ifaceoff")):
        hits = 0; tot = 0
        for i in range(N-1):
            a = rows[i][0][k]; n = rows[i][1][ci]
            b = rows[i+1][0][k]
            if n > 0 or True:
                tot += 1
                if b == a + n: hits += 1
        if hits/tot > 0.98:
            print(f"ints[{k}] looks like START for u16[{ci}]={cname}: {hits}/{tot}")
print("type0 ints:", rows[0][0])
print("type1 ints:", rows[1][0])
print("type1 u16:", rows[1][1])
