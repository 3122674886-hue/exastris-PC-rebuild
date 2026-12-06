import sys
sys.path.insert(0, r"D:\Desktop\ExAstris\work")
from mybundle import Bundle

p = r"D:\Desktop\ExAstris\raw\files\Download\ab\assets\res\prefabs\npcs\npc_f_1001\p_ms_tpose_npc_f_1001_1.prefab.ab"
data = open(p, "rb").read()
b = Bundle(data)
off = b.data_start
print("data_start", off)
print("first 64 bytes of block0:", data[off:off+64].hex(" "))

def walk(buf, limit=12):
    out = bytearray()
    i = 0
    for step in range(limit):
        if i >= len(buf): break
        tok = buf[i]; i += 1
        ll = tok >> 4
        if ll == 15:
            while True:
                x = buf[i]; i += 1; ll += x
                if x != 255: break
        lits = buf[i:i+ll]; i += ll
        out += lits
        if i + 2 > len(buf): break
        moff = buf[i] | (buf[i+1] << 8); i += 2
        ml = tok & 0xF
        if ml == 15:
            while True:
                x = buf[i]; i += 1; ml += x
                if x != 255: break
        ml += 4
        print(f"  step{step}: ll={ll} lit={lits[:24]!r} off={moff} ml={ml} outlen={len(out)} i={i}")

walk(data[off:off+200])
