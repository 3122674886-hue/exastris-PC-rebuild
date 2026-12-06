import struct, os, json
ROOT = r"D:\Desktop\ExAstris"
META = os.path.join(ROOT, "work", "meta_dec", "global-metadata.dat")
OUT = os.path.join(ROOT, "out", "il2cpp")
d = open(META, "rb").read()
H = struct.unpack_from("<62i", d, 8)
strings = bytes(d[H[4]:H[4]+H[5]])
def s(i):
    if i < 0 or i >= len(strings): return ""
    e = strings.find(b"\x00", i)
    return strings[i:e].decode("utf-8", "replace") if 0 <= e-i <= 512 else ""
td, tdsz = H[38], H[39]
io, iosz = H[40], H[41]
types = [(s(struct.unpack_from("<i", d, td+i*88)[0]), s(struct.unpack_from("<i", d, td+i*88+4)[0])) for i in range(tdsz//88)]
full = [f"{ns}.{nm}" if ns else nm for nm, ns in types]
open(os.path.join(OUT, "classes.txt"), "w", encoding="utf-8").write("\n".join(sorted(full)))
rows = ["dll\tdll_type_count\tglobal_type_start\tglobal_type_end"]
tot = 0
for i in range(iosz//40):
    v = struct.unpack_from("<10i", d, io+i*40)
    rows.append(f"{s(v[0])}\t{v[3]}\t{v[2]}\t{v[2]+v[3]}")
    tot += v[3]
open(os.path.join(OUT, "assemblies.tsv"), "w", encoding="utf-8").write("\n".join(rows))
print("types:", len(full), "sum by image:", tot, "images:", iosz//40)
game = [x for x in full if x.startswith(("GameBase", "Everlasting", "ExAstris", "HG."))]
print("sample game types:", game[:10], "count:", len(game))
