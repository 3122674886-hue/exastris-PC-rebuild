import sys, struct, zipfile
sys.path.insert(0, r"D:\Desktop\ExAstris\work")
from mybundle import Bundle

def dec(buf, usize):
    out = bytearray(); i = 0; n = len(buf)
    while i < n and len(out) < usize:
        tok = buf[i]; i += 1
        ll = tok & 0xF
        if ll == 15:
            while True:
                x = buf[i]; i += 1; ll += x
                if x != 255: break
        out += buf[i:i+ll]; i += ll
        if i + 2 > n: break
        off = buf[i] | (buf[i+1] << 8); i += 2
        ml = (tok >> 4) & 0xF
        if ml == 15:
            while True:
                x = buf[i]; i += 1; ml += x
                if x != 255: break
        ml += 4
        if off == 0 or off > len(out):
            return None
        s = len(out) - off
        for k in range(ml):
            out.append(out[s+k])
    return bytes(out)

def show(label, blob, b):
    print(f"\n### {label}  nodes={[(n[1], n[3][-24:]) for n in b.nodes]} blocks={b.blocks[:2]}")
    off = b.data_start
    for idx, (u, c, f) in enumerate(b.blocks[:1]):
        r = dec(blob[off:off+c], u)
        off += c
        if r is None:
            print("  decode FAIL"); return
        print(f"  block{idx} decoded {len(r)}")
        for row in range(0, 64, 16):
            print("   ", r[row:row+16].hex(" "))

apk = zipfile.ZipFile(r"D:\Desktop\ExAstris\raw\base.apk")
for n in ["assets/ab/assets/artres/vfx/fx_materials/m_scene001_00_50_scene.mat.ab",
          "assets/ab/assets/ab/assets/artres/ui/fonts/koreanhseb.ttf.ab"]:
    try:
        d = apk.read(n)
    except KeyError:
        continue
    b = Bundle(d)
    show(n[-40:], d, b)

p = r"D:\Desktop\ExAstris\raw\files\Download\ab\assets\res\maps\c02\hlod\c02_undergroundmarket\hlod0\p_undergroundmarket_rock_hlod_32_rock.prefab.ab"
d = open(p, "rb").read()
b = Bundle(d)
show("hot undergroundmarket", d, b)
