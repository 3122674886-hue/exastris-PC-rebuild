"""Sample 30 imported .meta files and verify the Standalone platform block.

Reads the shard reports (tmp/cmp/texshard*.json) for name -> role, draws a
seeded per-role sample (>=3 per class), then parses each
Assets/TexpipeRun/<name>.png.meta for:
  * platformSettings[buildTarget=Standalone].textureFormat / maxTextureSize / overridden
  * sRGBTexture, enableMipMap, filterMode, textureType

Unity 2020.3 meta layout (serializedVersion 12):
  TextureImporter:
    mipmaps:
      enableMipMap: 1
      sRGBTexture: 0
    textureType: 1
    textureSettings:
      filterMode: 1
    platformSettings:
    - serializedVersion: 3
      buildTarget: Standalone
      textureFormat: 27
      ...
Expectations from TextureImportSettings.PlanFor (TextureImporterFormat enum):
  Normal    -> BC5 (27),      sRGB 0, mips 1
  Mask      -> BC4 (26),      sRGB 0, mips 1
  Vat       -> RGBAHalf (17), sRGB 0, mips 0, point filter
  Lightmap  -> BC7 (25),      sRGB 0, mips 0
  Color/UI/Vfx -> BC7 (25),   sRGB 1, mips 1
"""
import json
import os
import random
import re
import sys

ROOT = r"D:\Desktop\ExAstris"
WORKROOT = r"D:\tools\test"
FMT = {25: "BC7", 26: "BC4", 27: "BC5", 17: "RGBAHalf", 24: "BC6H", -1: "Auto"}
EXPECT = {
    "Normal":   {"fmt": 27, "srgb": 0, "mips": 1},
    "Mask":     {"fmt": 26, "srgb": 0, "mips": 1},
    "Vat":      {"fmt": 17, "srgb": 0, "mips": 0},
    "Lightmap": {"fmt": 25, "srgb": 0, "mips": 0},
    "Color":    {"fmt": 25, "srgb": 1, "mips": 1},
    "UI":       {"fmt": 25, "srgb": 1, "mips": 1},
    "Vfx":      {"fmt": 25, "srgb": 1, "mips": 1},
}
QUOTA = {"Normal": 5, "Mask": 4, "Lightmap": 5, "Vat": 3, "Color": 5, "UI": 4, "Vfx": 4}
ENTRY = re.compile(r"^  - ")
FIELD = re.compile(r"^    ([A-Za-z_0-9]+): (.*)$")
ROOTF = re.compile(r"^  ([A-Za-z_0-9]+): (.*)$")
NESTED = re.compile(r"^    (enableMipMap|sRGBTexture|filterMode): (\S+)")


def load_rows():
    rows = []
    for i in range(64):
        p = os.path.join(ROOT, "tmp", "cmp", "texshard%d.json" % i)
        if not os.path.exists(p):
            continue
        d = json.load(open(p, encoding="utf-8"))
        for r in d.get("rows", []):
            r["shard"] = i
            rows.append(r)
    return rows


def parse_meta(path):
    out = {"platform": {}}
    cur = None
    for line in open(path, encoding="utf-8", errors="replace"):
        line = line.rstrip("\n")
        m = NESTED.match(line)
        if m:
            out[m.group(1)] = m.group(2).strip()
            continue
        if ENTRY.match(line):
            cur = {}
            out.setdefault("entries", []).append(cur)
            continue
        m = FIELD.match(line)
        if m and cur is not None:
            cur[m.group(1)] = m.group(2).strip()
            continue
        m = ROOTF.match(line)
        if m:
            k, v = m.group(1), m.group(2).strip()
            if k in ("textureType", "maxTextureSize"):
                out[k] = v
            if k == "platformSettings":
                cur = None
            continue
        if line.startswith("  "):
            continue
        cur = None
    for e in out.get("entries", []):
        if e.get("buildTarget") == "Standalone":
            out["platform"] = e
    return out


def main():
    rows = load_rows()
    if not rows:
        print("no shard reports yet")
        return 2
    by_role = {}
    for r in rows:
        by_role.setdefault(r["role"], []).append(r)
    print("roles in reports:", {k: len(v) for k, v in sorted(by_role.items())})

    rng = random.Random(20261205)
    picks = []
    for role, n in QUOTA.items():
        pool = by_role.get(role, [])
        if not pool:
            print("MISSING ROLE", role)
            continue
        picks.extend(rng.sample(pool, min(n, len(pool))))

    print("%-3s %-50s %-9s %-9s %-5s %-4s %-5s %-6s %-6s %s" %
          ("#", "name", "role", "format", "code", "sRGB", "mips", "type", "filter", "verdict"))
    bad = 0
    result = []
    for i, r in enumerate(picks, 1):
        name = r["name"]
        meta = os.path.join(WORKROOT, "texpipe_shard%d" % r["shard"],
                            "Assets", "TexpipeRun", name + ".meta")
        if not os.path.exists(meta):
            print("%-3d %-50s MISSING META %s" % (i, name, meta))
            bad += 1
            continue
        m = parse_meta(meta)
        ps = m["platform"]
        role = r["role"]
        exp = EXPECT.get(role)
        raw = ps.get("textureFormat", "?")
        try:
            code = int(raw)
        except ValueError:
            code = None
        fmt = FMT.get(code, str(raw))
        srgb = m.get("sRGBTexture", "?")
        mip = m.get("enableMipMap", "?")
        typ = m.get("textureType", "?")
        filt = m.get("filterMode", "?")
        ok = (bool(exp) and code == exp["fmt"] and srgb == str(exp["srgb"])
              and mip == str(exp["mips"]))
        if filt == "0" and role == "Vat":
            ok = ok
        elif filt == "0" and role != "Vat":
            ok = False  # point filter outside VAT is a bug
        if not ok:
            bad += 1
        print("%-3d %-50s %-9s %-9s %-5s %-4s %-5s %-6s %-6s %s" %
              (i, name[:50], role, fmt, raw, srgb, mip, typ, filt,
               "OK" if ok else "MISMATCH expected %s" % exp))
        result.append({"name": name, "role": role, "shard": r["shard"], "metric": r["detail"],
                       "meta": meta, "format": fmt, "formatCode": raw, "sRGBTexture": srgb,
                       "enableMipMap": mip, "textureType": typ, "filterMode": filt,
                       "maxTextureSize": ps.get("maxTextureSize"),
                       "overridden": ps.get("overridden"), "ok": ok})

    out = os.path.join(ROOT, "out", "p5", "tex", "sample_meta_30.json")
    json.dump({"sample": result, "bad": bad}, open(out, "w", encoding="utf-8"),
              ensure_ascii=False, indent=1)
    print("\nsampled=%d mismatches=%d -> %s" % (len(result), bad, out))
    return 0 if bad == 0 and len(result) == 30 else 1


if __name__ == "__main__":
    sys.exit(main())
