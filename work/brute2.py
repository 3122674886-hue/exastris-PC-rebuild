import sys
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs")
import lz4.block

files = [
    (r"D:\Desktop\ExAstris\raw\files\Download\ab\assets\res\prefabs\npcs\npc_f_1001\p_ms_tpose_npc_f_1001_1.prefab.ab", 131072),
    (r"D:\Desktop\ExAstris\raw\files\Download\ab\assets\res\maps\c02\hlod\c02_undergroundmarket\hlod0\p_undergroundmarket_rock_hlod_32_rock.prefab.ab", 8752),
]
for p, u in files:
    data = open(p, "rb").read()
    hits = []
    for off in range(0, len(data) - 64):
        try:
            r = lz4.block.decompress(data[off:], uncompressed_size=u)
        except Exception:
            continue
        hits.append((off, len(r), r[:16].hex()))
        if len(hits) > 3:
            break
    print(p.split("\\")[-1], "payload", len(data), "-> hits:", hits)
