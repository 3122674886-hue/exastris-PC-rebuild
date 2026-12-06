"""Summarise a texpipe batch report (run_full.json / run_scene*.json).

Produces: counts, per-format / per-role distribution, failure list, timing
percentiles, and the ASTC-vs-BC VRAM model (same formulas as
TextureImportSettings.Report, so the numbers are comparable to README §4).

Usage:
  python analyze_full.py <report.json> [--json out.json]
"""
import argparse
import collections
import json
import math
import os
import sys

ROOT = os.environ.get("EXA_ROOT") or r"D:\Desktop\ExAstris"
DATA = os.path.join(ROOT, "out", "p5", "tex", "data")

FMT_OF_ROLE = {"Color": "BC7", "UI": "BC7", "Vfx": "BC7",
               "Normal": "BC5", "Mask": "BC4",
               "Vat": "RGBAHalf", "Lightmap": "RGBAHalf"}


def mip_levels(w, h):
    m = max(w, h)
    n = 1
    while m > 1:
        m >>= 1
        n += 1
    return n


def blocks(w, h, bw, bh):
    return ((w + bw - 1) // bw) * ((h + bh - 1) // bh)


def astc_bytes(w, h, levels):
    total = 0
    for i in range(levels):
        ww, hh = max(1, w >> i), max(1, h >> i)
        bs = 4 if (w >= 2048 or w * h >= 4 * 1024 * 1024) else 6
        total += blocks(ww, hh, bs, bs) * 16
    return total


def bc_bytes(w, h, levels, fmt, role):
    if fmt == "RGBAHalf":
        bpp = 128  # 8 B/px * 16 px per 4x4 block
    elif fmt == "BC4":
        bpp = 8
    else:
        bpp = 16
    if role in ("Vat",):
        levels = 1  # no mips for VAT
    total = 0
    for i in range(levels):
        ww, hh = max(1, w >> i), max(1, h >> i)
        total += blocks(ww, hh, 4, 4) * bpp
    return total


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("report")
    ap.add_argument("--json", default=None)
    a = ap.parse_args()
    d = json.load(open(a.report, encoding="utf-8"))
    rows = d["rows"]
    n = len(rows)
    fmt = collections.Counter()
    role = collections.Counter()
    fail = []
    times = []
    astc = bc = 0
    px = 0
    for r in rows:
        det = r.get("detail", "")
        if "|" in det and not det.startswith("?"):
            f = det.split("|")[0]
            fmt[f] += 1
        else:
            fail.append(r)
        role[r.get("role", "?")] += 1
        times.append(r.get("ms", 0) / 1000.0)
        w, h = r.get("w", 0), r.get("h", 0)
        if w > 0 and h > 0 and "|" in det:
            lv = mip_levels(w, h)
            astc += astc_bytes(w, h, lv)
            bc += bc_bytes(w, h, lv, det.split("|")[0], r.get("role"))
            px += w * h
    times_sorted = sorted(times)

    def pct(p):
        if not times_sorted:
            return 0
        return times_sorted[min(len(times_sorted) - 1, int(len(times_sorted) * p))]

    out = {
        "report": os.path.abspath(a.report),
        "source": d.get("source"),
        "buildTarget": d.get("buildTarget"),
        "ok": d.get("ok"),
        "failed": d.get("failed"),
        "totalMs": d.get("totalMs"),
        "meanSec": round(sum(times) / n, 4) if n else 0,
        "p50Sec": round(pct(0.5), 3),
        "p95Sec": round(pct(0.95), 3),
        "maxSec": round(max(times), 2) if times else 0,
        "formats": dict(fmt),
        "roles": dict(role),
        "basePixels": px,
        "astcBytes": astc,
        "bcBytes": bc,
        "astcGB": round(astc / 1073741824, 2),
        "bcGB": round(bc / 1073741824, 2),
        "ratio": round(bc / astc, 3) if astc else None,
        "failures": fail[:50],
        "slowest": sorted(rows, key=lambda r: -r.get("ms", 0))[:10],
    }
    print("ok=%s failed=%s totalMs=%s (%.1f min)" % (
        out["ok"], out["failed"], out["totalMs"], (out["totalMs"] or 0) / 60000))
    print("rows=%d mean=%.3fs p50=%.3fs p95=%.3fs max=%.2fs" % (
        n, out["meanSec"], out["p50Sec"], out["p95Sec"], out["maxSec"]))
    print("formats:", dict(fmt))
    print("roles:", dict(role))
    print("base pixels: %.3f Gpx" % (px / 1e9))
    print("ASTC VRAM: %.2f GB ; BC plan VRAM: %.2f GB ; ratio %.2fx" % (
        out["astcGB"], out["bcGB"], out["ratio"] or 0))
    if fail:
        print("failures (first 10):")
        for r in fail[:10]:
            print("  ", r.get("name"), "->", r.get("detail"))
    print("slowest 5:")
    for r in out["slowest"][:5]:
        print("   %.2fs %s %dx%d" % (r.get("ms", 0) / 1000.0, r.get("name"), r.get("w", 0), r.get("h", 0)))
    if a.json:
        json.dump(out, open(a.json, "w", encoding="utf-8"), ensure_ascii=False, indent=1)
        print("summary ->", a.json)


if __name__ == "__main__":
    sys.exit(main())
