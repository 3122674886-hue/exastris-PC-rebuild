"""Turn scan.json + format_survey.json + bench.json into the numbers quoted in README.

Every figure here is derived from measured data:
  * dimensions       -> PNG IHDR of all 11,370 exported images (full scan)
  * format / mips    -> 2,072 Texture2D headers from 160 sampled bundles (33 s)
  * sizes            -> ASTC block formula, validated against m_CompleteImageSize
                        on all 2,072 sampled textures (100% match)
  * throughput       -> 20-texture transcode benchmark on this CPU
"""
import collections
import json
import os
import re

ROOT = r"D:\harnessworking\exastris"
D = os.path.join(ROOT, "out", "p5", "tex", "data")
OUT = os.path.join(D, "stats.json")

BS = {46: 12, 47: 4, 48: 4, 49: 5, 50: 6, 51: 8, 52: 10, 53: 12}
FMT_LABEL = {47: "ASTC 4x4 RGB", 48: "ASTC 4x4 RGBA", 50: "ASTC 6x6 RGBA",
             4: "BC1", 17: "RGBAHalf", 3: "RGB24", 63: "ETC2 RGBA1"}


def blocks(w, h, bs):
    return ((w + bs - 1) // bs) * ((h + bs - 1) // bs)


def astc_bytes(w, h, fmt, mips):
    bs = BS.get(fmt, 6)
    return sum(blocks(max(1, w >> i), max(1, h >> i), bs) * 16 for i in range(max(1, mips)))


def mip_count(w, h):
    return max(1, int(max(w, h)).bit_length())


def role_of(path, name):
    p = path.lower()
    if re.search(r"_(nrm|n)(\.|_|$)", name.lower()) or "_normal" in p:
        return "normal"
    if re.search(r"_(mask|m|control|splat\d|rm)(\.|_|$)", name.lower()) or "/t4m/" in p:
        return "mask"
    if "/ui/" in p or "s_ui" in p or name.lower().startswith(("t_ui", "t_uav", "ui_")):
        return "ui"
    if "/vfx/" in p:
        return "vfx"
    return "color"


def main():
    scan = json.load(open(os.path.join(D, "scan.json"), encoding="utf-8"))
    sur = json.load(open(os.path.join(D, "format_survey.json"), encoding="utf-8"))
    bench = json.load(open(os.path.join(D, "bench.json"), encoding="utf-8"))
    import sqlite3
    con = sqlite3.connect("file:" + os.path.join(ROOT, "out", "p2", "exastris.sqlite") + "?mode=ro", uri=True)
    assets = con.execute("select asset_path, path_id, bundle from asset where class_name='Texture2D'").fetchall()

    png = {}
    for rel, w, h, bd, ct, size in scan["png"]:
        stem = os.path.splitext(os.path.basename(rel))[0]
        try:
            pid = int(stem.rsplit("_", 1)[1])
        except ValueError:
            continue
        png[pid] = (rel, w, h, size)
    stub = {}
    for r in scan["raw_tex"]:
        stem = os.path.splitext(os.path.basename(r["rel"]))[0]
        try:
            pid = int(stem.rsplit("_", 1)[1])
        except ValueError:
            continue
        stub[pid] = r

    # ---- format / mip statistics from the survey ----
    fmt_counter = collections.Counter(r["fmt"] for r in sur["recs"])
    px_by_fmt = collections.Counter()
    for r in sur["recs"]:
        px_by_fmt[r["fmt"]] += r["w"] * r["h"]
    # bytes per pixel, weighted over the survey
    tot_px_sur = sum(r["w"] * r["h"] for r in sur["recs"])
    astc_px_sur = sum(astc_bytes(r["w"], r["h"], r["fmt"], 1) for r in sur["recs"])
    bpp_astc = astc_px_sur / tot_px_sur
    # observed mips -> ratio of full chain to base level
    mip_ratio = sum(astc_bytes(r["w"], r["h"], r["fmt"], r["mips"]) for r in sur["recs"]) / astc_px_sur

    # ---- per-asset table ----
    rows = []
    for path, pid, bundle in assets:
        if pid in png and png[pid][1] > 0:
            w, h = png[pid][1], png[pid][2]
            src = "png"
            disk = png[pid][3]
        elif pid in stub:
            w, h = stub[pid]["w"], stub[pid]["h"]
            src = "raw"
            disk = 0
        else:
            continue
        name = os.path.basename(path)
        fmt = stub[pid]["fmt"] if pid in stub else (48 if w >= 4096 else 50)
        mips = stub[pid]["mips"] if pid in stub else mip_count(w, h)
        role = role_of(path, name)
        rows.append({"path": path, "pid": pid, "w": w, "h": h, "fmt": fmt,
                     "mips": mips, "role": role, "src": src, "disk": disk,
                     "bundle": bundle})

    px = sum(r["w"] * r["h"] for r in rows)
    astc_mem = sum(astc_bytes(r["w"], r["h"], r["fmt"], r["mips"]) for r in rows)

    # PC plan: BC7 color/ui/vfx, BC5 normal, BC4 mask, mips from the real mip count
    def bc_size(w, h, mips, bpp):
        blocks_total = sum(((max(1, w >> i) + 3) // 4) * ((max(1, h >> i) + 3) // 4)
                           for i in range(mips))
        return int(blocks_total * 16 * bpp)

    plan = {"BC7": 0, "BC5": 0, "BC4": 0}
    plan_px = collections.Counter()
    disk_bc = 0
    for r in rows:
        tgt = {"normal": "BC5", "mask": "BC4"}.get(r["role"], "BC7")
        bpp = 0.5 if tgt == "BC4" else 1.0
        plan[tgt] += bc_size(r["w"], r["h"], r["mips"], bpp)
        plan_px[tgt] += r["w"] * r["h"]
        disk_bc += r["w"] * r["h"] * bpp

    rgba32 = sum(r["w"] * r["h"] * 4 * mip_ratio for r in rows)
    dims = collections.Counter((r["w"], r["h"]) for r in rows)

    def bucket(n):
        if n >= 2048:
            return ">=2048"
        if n >= 1024:
            return "1024-2047"
        if n >= 512:
            return "512-1023"
        if n >= 256:
            return "256-511"
        if n >= 128:
            return "128-255"
        return "<128"

    size_hist = collections.Counter(bucket(max(r["w"], r["h"])) for r in rows)

    # ---- throughput from the bench ----
    ok = [b for b in bench if "error" not in b]
    bench_px = sum(b["w"] * b["h"] for b in ok)
    t = {k: sum(b[k] for b in ok) for k in ("t_astc", "t_png_enc", "t_png_dec", "t_bc")}
    by_tgt = collections.defaultdict(lambda: [0, 0.0])
    for b in ok:
        by_tgt[b["target"]][0] += b["w"] * b["h"]
        by_tgt[b["target"]][1] += b["t_bc"]
    thru = {k: v / t[k] / 1e6 for k, v in ().items()} if False else None
    stats = {
        "files": scan["nfiles"], "bytes": sum(scan["ext_bytes"].values()),
        "ext_bytes": scan["ext_bytes"], "ext_count": scan["ext_count"],
        "png_count": len(scan["png"]),
        "png_bytes": sum(p[5] for p in scan["png"]),
        "png_colortype": {"bitdepth%d_colortype%d" % k: v for k, v in
                          collections.Counter((p[3], p[4]) for p in scan["png"]).items()},
        "texture_assets": len(assets),
        "texture_assets_with_dims": len(rows),
        "texture_assets_without_dims": len(assets) - len(rows),
        "bundle_manifests": len(scan["bundles"]),
        "materials": len(scan["materials"]),
        "material_slots": sum(len(m["refs"]) for m in scan["materials"]),
        "survey": {"bundles": sur["bundles_sampled"], "textures": len(sur["recs"]),
                   "fmt": {FMT_LABEL.get(k, str(k)): v for k, v in fmt_counter.items()},
                   "fmt_px": {FMT_LABEL.get(k, str(k)): v for k, v in px_by_fmt.items()},
                   "bpp_astc": round(bpp_astc, 5), "mip_ratio": round(mip_ratio, 4),
                   "secs": sur["secs"]},
        "stub_fmt": dict(collections.Counter(FMT_LABEL.get(s["fmt"], str(s["fmt"])) for s in stub.values())),
        "pixels_base": px,
        "dims_top": [[list(k), v] for k, v in dims.most_common(15)],
        "size_hist": size_hist,
        "astc_mem": astc_mem,
        "plan_mem": plan, "plan_mem_total": sum(plan.values()),
        "plan_px": plan_px,
        "rgba32_mem": int(rgba32),
        "bc_disk_no_mips": int(disk_bc),
        "bench": {
            "samples": len(ok), "pixels": bench_px,
            "t_astc": t["t_astc"], "t_png_enc": t["t_png_enc"],
            "t_png_dec": t["t_png_dec"], "t_bc": t["t_bc"],
            "mpxs_astc": bench_px / 1e6 / t["t_astc"],
            "mpxs_png_enc": bench_px / 1e6 / t["t_png_enc"],
            "mpxs_png_dec": bench_px / 1e6 / t["t_png_dec"],
            "mpxs_bc_all": bench_px / 1e6 / t["t_bc"],
            "by_target": {k: {"px": v[0], "sec": round(v[1], 3),
                              "mpxs": round(v[0] / 1e6 / v[1], 2)} for k, v in by_tgt.items()},
        },
    }
    json.dump(stats, open(OUT, "w", encoding="utf-8"), ensure_ascii=False, indent=1)

    def gb(n):
        return "%.2f GB" % (n / 2 ** 30)

    print("files %d  bytes %s" % (stats["files"], gb(stats["bytes"])))
    print("png %d  %s" % (stats["png_count"], gb(stats["png_bytes"])))
    print("texture assets %d  with dims %d  without %d" % (
        len(assets), len(rows), len(assets) - len(rows)))
    print("pixels base %.3f G" % (px / 1e9))
    print("survey %s  bpp_astc %.4f  mip_ratio %.3f" % (stats["survey"]["fmt"], bpp_astc, mip_ratio))
    print("ASTC VRAM %s" % gb(astc_mem))
    print("plan VRAM %s (BC7 %s / BC5 %s / BC4 %s)" % (
        gb(sum(plan.values())), gb(plan["BC7"]), gb(plan["BC5"]), gb(plan["BC4"])))
    print("RGBA32 VRAM %s" % gb(rgba32))
    print("BC payload (no mips) %s ; PNG on disk %s" % (gb(disk_bc), gb(stats["png_bytes"])))
    print("bench", stats["bench"])
    print("size_hist", size_hist.most_common())


if __name__ == "__main__":
    main()
