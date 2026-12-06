"""Single-pass inventory of out/assets for the P5 texture pipeline.

Collects, in ONE os.walk (1.4M entries, so we never read the 6 GB payload twice):
  * per-extension file counts and byte totals
  * PNG IHDR dimensions (24 bytes per file, not the whole image)
  * Texture2D header stubs (T_*.raw) -> w/h/format/mips/completeSize
  * material .mat/*.json texture references (property -> PathID)
  * bundle manifests (assets_*.ab_1.json) -> bundle asset path + container map
Writes out/p5/tex/data/scan.json
"""
import json
import os
import re
import struct
import sys
import time

ROOT = r"D:\harnessworking\exastris\out\assets"
OUT = r"D:\harnessworking\exastris\out\p5\tex\data\scan.json"

# Unity TextureFormat enum (subset that matters for mobile/desktop art)
FMT = {
    1: "Alpha8", 2: "ARGB4444", 3: "RGB24", 4: "RGBA32", 5: "ARGB32",
    7: "RGB565", 9: "R16", 10: "DXT1", 12: "DXT5", 13: "RGBA4444",
    14: "BGRA32", 15: "RHalf", 16: "RGHalf", 17: "RGBAHalf", 18: "RFloat",
    19: "RGFloat", 20: "RGBAFloat", 21: "YUY2", 22: "RGB9e5Float",
    24: "BC6H", 25: "BC7", 26: "BC4", 27: "BC5", 28: "BC6H", 29: "BC7",
    41: "ASTC_RGB_4x4", 42: "ASTC_RGB_5x5", 43: "ASTC_RGB_6x6",
    44: "ASTC_RGB_8x8", 45: "ASTC_RGB_10x10", 46: "ASTC_RGB_12x12",
    47: "ASTC_RGBA_4x4", 48: "ASTC_RGBA_5x5", 49: "ASTC_RGBA_6x6",
    50: "ASTC_RGBA_8x8", 51: "ASTC_RGBA_10x10", 52: "ASTC_RGBA_12x12",
    53: "ETC_RGB4", 54: "ETC_RGBA8", 62: "ETC2_RGB", 63: "ETC2_RGBA1",
    64: "ETC2_RGBA8", 65: "EAC_R", 66: "EAC_R_SIGNED", 67: "EAC_RG",
    68: "EAC_RG_SIGNED", 69: "ETC2_ALPHA", 70: "ETC2_ALPHA8",
}
# verify against tex_export2.py ASTC map (48..53 differ: 48=4x4 there)
ASTC_ALT = {48: "ASTC_RGBA_4x4", 49: "ASTC_RGBA_5x5", 50: "ASTC_RGBA_6x6",
            51: "ASTC_RGBA_8x8", 52: "ASTC_RGBA_10x10", 53: "ASTC_RGBA_12x12"}


def fmt_name(f):
    if f in ASTC_ALT:
        return ASTC_ALT[f]
    return FMT.get(f, "fmt%d" % f)


def png_ihdr(path):
    try:
        with open(path, "rb") as f:
            head = f.read(33)
        if head[:8] != b"\x89PNG\r\n\x1a\n" or head[12:16] != b"IHDR":
            return None
        w, h = struct.unpack(">II", head[16:24])
        return w, h, head[24], head[25]  # bitdepth, colortype
    except OSError:
        return None


def tex_header(path):
    """Texture2D serialized header stub written by work/export.py dump_raw()."""
    try:
        with open(path, "rb") as f:
            raw = f.read(512)
    except OSError:
        return None
    if len(raw) < 44:
        return None
    namelen = struct.unpack_from("<i", raw, 0)[0]
    if not (0 < namelen < 200) or 4 + namelen > len(raw):
        return None
    base = ((4 + namelen + 3) // 4) * 4 + 8
    if base + 24 > len(raw):
        return None
    w, h, complete, stripped, fmt, mips = struct.unpack_from("<iiiiii", raw, base)
    if not (0 < w <= 16384 and 0 < h <= 16384):
        return None
    return {"w": w, "h": h, "fmt": fmt, "mips": mips, "complete": complete,
            "stripped": stripped, "name": raw[4:4 + namelen].decode("utf-8", "replace")}


def main():
    t0 = time.time()
    ext_count, ext_bytes = {}, {}
    png = []          # (rel, w, h, bitdepth, colortype, size)
    raws = []         # texture header stubs
    mats = []         # (dir, mat_name, [{prop, pathid, fileid}])
    bundles = []      # (dir, bundle_asset_path)
    noext = 0
    nfiles = 0

    for dirpath, dirnames, filenames in os.walk(ROOT):
        for fn in filenames:
            nfiles += 1
            fp = os.path.join(dirpath, fn)
            try:
                size = os.stat(fp).st_size
            except OSError:
                continue
            ext = os.path.splitext(fn)[1].lower() or "(none)"
            ext_count[ext] = ext_count.get(ext, 0) + 1
            ext_bytes[ext] = ext_bytes.get(ext, 0) + size
            if ext == ".png":
                d = png_ihdr(fp)
                if d:
                    png.append([os.path.relpath(fp, ROOT).replace("\\", "/"),
                                d[0], d[1], d[2], d[3], size])
                else:
                    noext += 1
                    png.append([os.path.relpath(fp, ROOT).replace("\\", "/"),
                                -1, -1, 0, 0, size])
            elif ext == ".raw" and fn.startswith("T_"):
                d = tex_header(fp)
                if d:
                    d["rel"] = os.path.relpath(fp, ROOT).replace("\\", "/")
                    raws.append(d)
            elif ext == ".json" and fn.startswith("M_"):
                # material asset json (inside *.mat dir)
                if ".mat" not in dirpath:
                    continue
                try:
                    with open(fp, "r", encoding="utf-8") as f:
                        j = json.load(f)
                except Exception:
                    continue
                refs = []
                for item in (j.get("m_SavedProperties", {}) or {}).get("m_TexEnvs", []) or []:
                    if not isinstance(item, list) or len(item) < 2:
                        continue
                    prop = item[0]
                    v = item[1] or {}
                    t = (v.get("m_Texture") or {})
                    pid = t.get("m_PathID", 0)
                    fid = t.get("m_FileID", 0)
                    refs.append([prop, pid, fid])
                mats.append({"dir": os.path.relpath(dirpath, ROOT).replace("\\", "/"),
                             "name": j.get("m_Name", ""), "shader": (j.get("m_Shader") or {}).get("m_PathID", 0),
                             "refs": refs, "file": fn})
            elif ext == ".json" and fn.startswith("assets_") and fn.endswith(".ab_1.json"):
                try:
                    with open(fp, "r", encoding="utf-8") as f:
                        j = json.load(f)
                except Exception:
                    continue
                cont = {}
                for c in j.get("m_Container", []) or []:
                    try:
                        cont[str(c[1]["asset"]["m_PathID"])] = c[0]
                    except Exception:
                        pass
                bundles.append({"dir": os.path.relpath(dirpath, ROOT).replace("\\", "/"),
                                "asset": j.get("m_Name", ""), "container": cont})

    out = {
        "root": ROOT,
        "nfiles": nfiles,
        "ext_count": dict(sorted(ext_count.items(), key=lambda kv: -kv[1])),
        "ext_bytes": dict(sorted(ext_bytes.items(), key=lambda kv: -kv[1])),
        "png": png,
        "raw_tex": raws,
        "materials": mats,
        "bundles": bundles,
        "secs": round(time.time() - t0, 1),
    }
    with open(OUT, "w", encoding="utf-8") as f:
        json.dump(out, f)
    print("files", nfiles, "png", len(png), "rawT", len(raws), "mats", len(mats),
          "bundles", len(bundles), "secs", out["secs"])


if __name__ == "__main__":
    main()
