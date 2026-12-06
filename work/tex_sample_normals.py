r"""Sample 20 recovered normal maps and prove they are real images.

Produces
    out/p5/tex/data/normal_sample20.json   per-sample numbers (size, source format,
                                           alpha presence, mean/std, black/white ratio)
    out/p5/tex/recover_normal_sample.png   6-up visual contact sheet (alpha forced to
                                           255 so transparent-alpha maps are visible)

Selection is a fixed-seed random draw over the 834 Normal-role recoveries, then
sorted by size so the table spreads over resolutions.
"""
import json
import os
import random
import sys

import numpy as np
from PIL import Image, ImageDraw

ROOT = r"D:\Desktop\ExAstris"
DATA = os.path.join(ROOT, "out", "p5", "tex", "data")
REPORT = os.path.join(ROOT, "out", "p5", "tex", "run_recover.json")
MONTAGE = os.path.join(ROOT, "out", "p5", "tex", "recover_normal_sample.png")


def classify(name):
    p = ("assets/texpipelinerun/" + name).lower()
    f = os.path.splitext(name)[0].lower()
    if "/lightmaps/" in p or "_lma" in f:
        return "Lightmap"
    if f.startswith("t_normal") and len(f) > 8 and f[8].isdigit():
        return "Vfx"
    # Normal before Vat: the old "vat" substring test swallowed Elevator / Cultivating.
    if f.endswith(("_nrm", "_n")) or "/normal" in p or "_normal" in f:
        return "Normal"
    # VAT by name, not substring: real ones are the _VATTexture bitmaps T_AnimTexture*.
    if f.endswith(("_vat", "_vattexture")) or f.startswith("t_animtexture"):
        return "Vat"
    if f.endswith(("_mask", "_m", "_control", "_splat0", "_splat1", "_splat2",
                   "_splat3", "_rm", "_metallic")) and "_uc" not in f and "_alpha" not in f:
        return "Mask"
    if "/ui/" in p or "/s_ui/" in p or f.startswith("t_ui") or f.startswith("ui_"):
        return "UI"
    if "/vfx/" in p:
        return "Vfx"
    return "Color"


def main():
    items = []
    for rep_path in (REPORT, os.path.join(ROOT, "out", "p5", "tex",
                                          "run_recover_extra.json")):
        rep = json.load(open(rep_path, encoding="utf-8"))
        items += [i for i in rep["items"] if i["ok"] and classify(i["texture"]) == "Normal"]
    items.sort(key=lambda i: (i["w"] * i["h"], i["texture"].lower()))
    rng = random.Random(20261205)
    picks = rng.sample(items, min(20, len(items)))
    picks.sort(key=lambda i: (-i["w"] * i["h"], i["texture"].lower()))

    rows = []
    for i in picks:
        im = Image.open(os.path.join(ROOT, i["png"])).convert("RGBA")
        a = np.asarray(im).astype(np.float32)
        rgb = a[:, :, :3]
        dark = float((rgb.max(2) < 8).mean())
        bright = float((rgb.min(2) > 247).mean())
        rows.append({
            "texture": i["texture"], "pid": i["pid"], "size": "%dx%d" % (i["w"], i["h"]),
            "sourceFormat": {50: "ASTC 6x6 RGBA", 48: "ASTC 4x4 RGBA", 4: "RGBA32",
                             3: "RGB24"}.get(i["fmt"], str(i["fmt"])),
            "rgbMean": i["rgbMean"], "rgbStd": i["rgbStd"],
            "alpha": ("全 0（源数据本身透明，BC5 不读 alpha）" if i["alphaMax"] == 0
                      else ("全 255" if i["alphaMin"] == 255 else "有变化 %d..%d"
                            % (i["alphaMin"], i["alphaMax"]))),
            "normalLenMean": i["normalLenMean"],
            "blackRatio": round(dark, 4), "whiteRatio": round(bright, 4),
            "pngBytes": i["pngBytes"],
            "verdict": ("OK" if i["rgbStd"] > 2 and dark < 0.95 and bright < 0.95 else "SUSPECT"),
            "path": i["png"],
        })
    json.dump({"count": len(items), "sample": rows},
              open(os.path.join(DATA, "normal_sample20.json"), "w", encoding="utf-8"),
              ensure_ascii=False, indent=1)

    print("%-34s %-10s %-14s %7s %7s %-22s %-6s" %
          ("texture", "size", "format", "mean", "std", "alpha", "verdict"))
    for r in rows:
        print("%-34s %-10s %-14s %7.1f %7.1f %-22s %-6s"
              % (r["texture"][:34], r["size"], r["sourceFormat"], r["rgbMean"], r["rgbStd"],
                 r["alpha"], r["verdict"]))
    bad = [r for r in rows if r["verdict"] != "OK"]
    print("\nverdict OK %d/%d, suspect %d" % (len(rows) - len(bad), len(rows), len(bad)))

    # 6-up contact sheet, tile 512, alpha forced opaque so real pixels show
    tiles = picks[:6]
    tile = 512
    sheet = Image.new("RGB", (tile * 3, tile * 2 + 44 * 2), (24, 24, 28))
    d = ImageDraw.Draw(sheet)
    for n, i in enumerate(tiles):
        im = Image.open(os.path.join(ROOT, i["png"])).convert("RGBA")
        arr = np.asarray(im).copy()
        arr[:, :, 3] = 255
        im = Image.fromarray(arr, "RGBA").convert("RGB").resize((tile, tile), Image.LANCZOS)
        x, y = (n % 3) * tile, (n // 3) * (tile + 44) + 44
        sheet.paste(im, (x, y))
        d.text((x + 8, y - 34), "%s" % i["texture"][:40], fill=(235, 235, 235))
        d.text((x + 8, y - 20), "%dx%d  %s  alphaMax=%d" %
               (i["w"], i["h"], {50: "ASTC6x6", 48: "ASTC4x4"}.get(i["fmt"], "RGBA32"),
                i["alphaMax"]), fill=(170, 170, 180))
    sheet.save(MONTAGE)
    print("montage ->", MONTAGE)
    return 0


if __name__ == "__main__":
    sys.exit(main())
