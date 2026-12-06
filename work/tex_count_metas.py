"""Count every imported .meta by Standalone textureFormat (full-corpus check).

Not a sample: walks all eight shard projects and tallies
role -> format, so the four expected buckets can be compared with the
pre-run estimate (BC5 1270 / BC4 866 / RGBAHalf 13 / BC7 11047).
"""
import collections
import json
import os
import re
import sys

ROOT = r"D:\Desktop\ExAstris"
WORKROOT = r"D:\tools\test"
FMT = {25: "BC7", 26: "BC4", 27: "BC5", 17: "RGBAHalf", 24: "BC6H", -1: "Auto"}
EXPECT = {"Normal": 27, "Mask": 26, "Vat": 17, "Lightmap": 25, "Color": 25, "UI": 25, "Vfx": 25}


def role_of():
    m = {}
    for i in range(64):
        p = os.path.join(ROOT, "tmp", "cmp", "texshard%d.json" % i)
        if not os.path.exists(p):
            continue
        d = json.load(open(p, encoding="utf-8"))
        for r in d["rows"]:
            m[(i, r["name"])] = r["role"]
    return m


def meta_fmt(path):
    """textureFormat of the Standalone entry + root sRGB/mip."""
    fmt = None
    srgb = mip = None
    cur = None
    inside = False
    for line in open(path, encoding="utf-8", errors="replace"):
        s = line.rstrip("\n")
        if s.startswith("  - "):
            cur = {}
            inside = True
            continue
        if inside and s.startswith("    "):
            k, _, v = s.strip().partition(": ")
            if k == "buildTarget":
                cur["target"] = v.strip()
            elif k == "textureFormat":
                cur["fmt"] = v.strip()
            continue
        if s.startswith("  "):
            inside = False
            k, _, v = s.strip().partition(": ")
            if k == "sRGBTexture":
                srgb = v.strip()
            elif k == "enableMipMap":
                mip = v.strip()
            continue
        inside = False
    # second pass: buildTarget comes before textureFormat inside the same entry
    entries = []
    cur = None
    for line in open(path, encoding="utf-8", errors="replace"):
        s = line.rstrip("\n")
        if s.startswith("  - "):
            cur = {}
            entries.append(cur)
            continue
        if cur is not None and s.startswith("    "):
            k, _, v = s.strip().partition(": ")
            cur[k] = v.strip()
        elif not s.startswith("  "):
            cur = None
    for e in entries:
        if e.get("buildTarget") == "Standalone":
            fmt = e.get("textureFormat")
    return fmt, srgb, mip


def main():
    roles = role_of()
    per_role = collections.Counter()
    per_fmt = collections.Counter()
    cross = collections.Counter()
    bad = []
    n = 0
    srgb_bad = []
    mip_bad = []
    for i in range(8):
        d = os.path.join(WORKROOT, "texpipe_shard%d" % i, "Assets", "TexpipeRun")
        if not os.path.isdir(d):
            print("missing shard dir", d)
            continue
        for f in os.listdir(d):
            if not f.endswith(".png.meta"):
                continue
            name = f[:-5]
            role = roles.get((i, name))
            if role is None:
                bad.append((i, name, "no report row"))
                continue
            raw, srgb, mip = meta_fmt(os.path.join(d, f))
            n += 1
            per_role[role] += 1
            try:
                code = int(raw)
            except (TypeError, ValueError):
                code = None
            per_fmt[FMT.get(code, str(raw))] += 1
            cross[(role, FMT.get(code, str(raw)))] += 1
            if code != EXPECT[role]:
                bad.append((i, name, "%s got %s" % (role, FMT.get(code, raw))))
            exp_srgb = "0" if role in ("Normal", "Mask", "Vat", "Lightmap") else "1"
            exp_mip = "0" if role in ("Vat", "Lightmap") else "1"
            if srgb != exp_srgb:
                srgb_bad.append((name, role, srgb))
            if mip != exp_mip:
                mip_bad.append((name, role, mip))

    print("metas scanned:", n)
    print("per role:", dict(sorted(per_role.items())))
    print("per format:", dict(sorted(per_fmt.items())))
    print("role x format:", {("%s/%s" % k): v for k, v in sorted(cross.items())})
    print("format mismatches:", len(bad), bad[:10])
    print("sRGB mismatches:", len(srgb_bad), srgb_bad[:5])
    print("mip  mismatches:", len(mip_bad), mip_bad[:5])
    out = os.path.join(ROOT, "out", "p5", "tex", "meta_format_census.json")
    json.dump({"scanned": n, "perRole": dict(per_role), "perFormat": dict(per_fmt),
               "roleFormat": {"%s/%s" % k: v for k, v in cross.items()},
               "formatMismatch": bad, "srgbMismatch": srgb_bad, "mipMismatch": mip_bad},
              open(out, "w", encoding="utf-8"), ensure_ascii=False, indent=1)
    print("->", out)
    ok = n == 13196 and not bad and not srgb_bad and not mip_bad
    return 0 if ok else 1


if __name__ == "__main__":
    sys.exit(main())
