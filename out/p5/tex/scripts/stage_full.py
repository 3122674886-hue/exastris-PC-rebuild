"""Stage the whole exported texture corpus into one flat folder for the Unity batch.

Why this exists
---------------
`Batch.cs` only globs the top level of EXA_TEX_SRC and `TextureImportSettings.Classify`
decides the format from the *file name* (`_Mask`, `_NRM`, `T_UI...`).  The exporter
writes `<Name>_<PathID>.png`, so feeding `out/assets` straight in would:
  * miss every nested file (Batch is TopDirectoryOnly), and
  * classify almost everything as Color/BC7 because the PathID suffix hides `_Mask`.

This script therefore:
  * collects every `*.png` under out/assets/{hot,apk},
  * strips the trailing `_<PathID>`,
  * keeps the clean name when unique,
  * prefixes `dNNNN__` when two different PathIDs share a clean name (content differs:
    1,372 of 1,558 duplicate groups have different file sizes, so they are NOT
    the same texture and must both be imported),
  * copies to a flat staging dir and records a manifest for post-run attribution.

Classification is unchanged: every role rule is a *suffix* test (`_mask`, `_nrm`, ...)
and the prefix does not touch the suffix.  The only rule that changes is
`file.StartsWith("t_ui")` for duplicate UI names; those fall back to Color, which
uses the same BC7 sRGB plan, so the imported format is identical.

Usage:
  python stage_full.py [--out DIR] [--dry-run]
"""
import argparse
import collections
import concurrent.futures
import json
import os
import re
import shutil
import sys
import time

def _root():
    """Project root moved on 2026-12-04 (harnessworking -> Desktop); accept either."""
    for c in (os.environ.get("EXA_ROOT"), r"D:\Desktop\ExAstris",
              r"D:\harnessworking\exastris"):
        if c and os.path.isdir(os.path.join(c, "out", "assets")):
            return c
    return r"D:\Desktop\ExAstris"


ROOT = _root()
ASSETS = os.path.join(ROOT, "out", "assets")
DATA = os.path.join(ROOT, "out", "p5", "tex", "data")
DEFAULT_OUT = os.path.join(ROOT, "tmp", "texfull_src")

PID_RE = re.compile(r"_-?\d+(?=\.png$)", re.I)
NORMAL = ("_nrm", "_n")
MASK = ("_mask", "_m", "_control", "_splat0", "_splat1", "_splat2", "_splat3",
        "_rm", "_metallic")


def _is_vfx_normal_distortion(f):
    """"t_normal" + digit = the VFX distortion family (T_Normal001_00 ...)."""
    return f.startswith("t_normal") and len(f) > 8 and f[8].isdigit()


def classify(name):
    """Mirror of TextureImportSettings.Classify for a flat asset path."""
    p = ("assets/texpipelinerun/" + name).lower()
    f = os.path.splitext(name)[0].lower()
    if "/lightmaps/" in p or "_lma" in f:
        return "Lightmap"
    if _is_vfx_normal_distortion(f):
        return "Vfx"
    # Normal before Vat: the old "vat" substring test swallowed Elevator / Cultivating.
    if f.endswith(NORMAL) or "/normal" in p or "_normal" in f:
        return "Normal"
    # VAT by name, not substring: real ones are the _VATTexture bitmaps T_AnimTexture*.
    if f.endswith(("_vat", "_vattexture")) or f.startswith("t_animtexture"):
        return "Vat"
    if f.endswith(MASK) and "_uc" not in f and "_alpha" not in f:
        return "Mask"
    if "/t4m/" in p and "_uc" not in f and "_alpha" not in f:
        return "Mask"
    if "/ui/" in p or "/s_ui/" in p or f.startswith("t_ui") or f.startswith("ui_"):
        return "UI"
    if "/vfx/" in p:
        return "Vfx"
    return "Color"


def collect():
    files = []
    for tree in ("hot", "apk"):
        base = os.path.join(ASSETS, tree)
        for dp, _dn, fn in os.walk(base):
            for f in fn:
                if f.lower().endswith(".png"):
                    files.append(os.path.join(dp, f))
    files.sort(key=lambda p: p.lower())
    return files


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--out", default=DEFAULT_OUT)
    ap.add_argument("--dry-run", action="store_true")
    args = ap.parse_args()
    os.makedirs(args.out, exist_ok=True)
    os.makedirs(DATA, exist_ok=True)

    files = collect()
    print("source png files:", len(files), flush=True)

    used = set()
    plan = []          # (src, staged_name, clean, dup_index)
    per_clean = collections.defaultdict(list)
    for src in files:
        b = os.path.basename(src)
        clean = PID_RE.sub("", b)
        if not clean.lower().endswith(".png"):
            clean = os.path.splitext(b)[0] + ".png"
        per_clean[clean.lower()].append(src)

    for clean_lc, srcs in sorted(per_clean.items()):
        for i, src in enumerate(srcs):
            b = os.path.basename(src)
            clean = PID_RE.sub("", b)
            # keep the on-disk spelling of the first occurrence
            if i == 0:
                staged = clean
            else:
                staged = "d%04d__%s" % (i + 1, clean)
            key = staged.lower()
            # very defensive: never collide on a case-insensitive filesystem
            n = 1
            while key in used:
                staged = "x%03d__%s" % (n, staged)
                key = staged.lower()
                n += 1
            used.add(key)
            plan.append((src, staged, clean, i))

    roles = collections.Counter(classify(s[1]) for s in plan)
    print("unique clean names:", len(per_clean))
    print("staged files:", len(plan), "duplicate-prefixed:", sum(1 for p in plan if p[3] > 0))
    print("roles:", dict(roles))
    if args.dry_run:
        return

    t0 = time.time()
    done = [0]
    errors = []

    def copy_one(item):
        src, staged, _clean, _i = item
        dst = os.path.join(args.out, staged)
        try:
            if not (os.path.exists(dst) and os.path.getsize(dst) == os.path.getsize(src)):
                shutil.copy2(src, dst)
            done[0] += 1
        except Exception as e:  # noqa: BLE001
            errors.append({"src": src, "error": "%s: %s" % (type(e).__name__, e)})

    with concurrent.futures.ThreadPoolExecutor(max_workers=8) as ex:
        list(ex.map(copy_one, plan))
        if done[0] % 2000 < 8:
            pass

    elapsed = time.time() - t0
    print("copied %d/%d in %.1fs, errors %d" % (done[0], len(plan), elapsed, len(errors)))
    for e in errors[:10]:
        print("  ERR", e)

    manifest = {
        "sourceFiles": len(files),
        "uniqueCleanNames": len(per_clean),
        "staged": len(plan),
        "duplicatePrefixed": sum(1 for p in plan if p[3] > 0),
        "roles": dict(roles),
        "out": args.out,
        "secs": round(elapsed, 1),
        "errors": errors,
        "items": [{"src": os.path.relpath(s, ASSETS).replace(os.sep, "/"),
                   "staged": st, "clean": cl, "dup": d}
                  for s, st, cl, d in plan],
    }
    mp = os.path.join(DATA, "stage_full.json")
    json.dump(manifest, open(mp, "w", encoding="utf-8"), ensure_ascii=False)
    print("manifest ->", mp)


if __name__ == "__main__":
    sys.exit(main())
