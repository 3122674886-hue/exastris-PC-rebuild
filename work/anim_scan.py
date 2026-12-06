import sys, struct, glob, json, os, collections
sys.path.insert(0, r"D:\Desktop\ExAstris\pylibs"); sys.path.insert(0, r"D:\Desktop\ExAstris\work")
import exa_ab; exa_ab.install(); import UnityPy

ROOT = r"D:\Desktop\ExAstris"
out = []
files = glob.glob(ROOT + r"\raw\apk_ab\assets\**\*.ab", recursive=True)[:4000]
for p in files:
    try:
        env = UnityPy.load(p)
    except Exception:
        continue
    for o in env.objects:
        if o.type.name != "AnimationClip":
            continue
        raw = o.get_raw_data()
        try:
            L = struct.unpack_from("<i", raw, 0)[0]
            if not (0 < L < 300):
                continue
            name = raw[4:4+L].decode("utf-8", "replace")
            off = (4 + L + 3) & ~3
            flags = struct.unpack_from("<I", raw, off)[0]
            counts = struct.unpack_from("<8i", raw, off + 4)
            sample = struct.unpack_from("<f", raw, off + 36)[0]
            wrap = struct.unpack_from("<i", raw, off + 40)[0]
            bounds = struct.unpack_from("<6f", raw, off + 44)
            msize = struct.unpack_from("<i", raw, off + 68)[0]
            out.append({"n": name, "size": len(raw), "legacy": flags & 0xFF, "compressed": (flags >> 8) & 0xFF,
                        "hq": (flags >> 16) & 0xFF, "counts": list(counts), "sample": round(sample, 2),
                        "wrap": wrap, "msize": msize, "bounds": [round(x, 2) for x in bounds]})
        except Exception:
            continue

print("clips", len(out))
print("sample rates", collections.Counter(c["sample"] for c in out).most_common(6))
print("wrap modes", collections.Counter(c["wrap"] for c in out).most_common(6))
print("nonzero curve counts", collections.Counter(sum(1 for x in c["counts"] if x) for c in out).most_common(5))
print("hq flags", collections.Counter(c["hq"] for c in out).most_common(3))
tot = sum(1 for c in out if c["msize"] > 0)
print("with muscle clip", tot)
for c in out[:5]:
    print("  ", c["n"], c["size"], "sample", c["sample"], "counts", c["counts"][:4], "msize", c["msize"])
json.dump(out, open(ROOT + r"\out\gamedata\anim_clips.json", "w", encoding="utf-8"), ensure_ascii=False)
print("saved", len(out))
