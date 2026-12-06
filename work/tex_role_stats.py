r"""Per-role pixel/VRAM accounting for the staged texture set.

Mirrors `out/p5/tex/scripts/stage_full.py` exactly (same clean names, same
`dNNNN__` duplicate prefixes) so the numbers here are the numbers the importer
will see, then prices every role with `TextureImportSettings.PlanFor`:

    Normal   -> BC5      1.00 B/px, mips on   (x 4/3)
    Mask     -> BC4      0.50 B/px, mips on   (x 4/3)
    UI/Vfx   -> BC7      1.00 B/px, mips on   (x 4/3)
    Color    -> BC7      1.00 B/px, mips on   (x 4/3)
    Vat      -> RGBAHalf 8.00 B/px, no mips
    Lightmap -> BC7      1.00 B/px, no mips

Runs the classifier twice -- the current rules and the pre-2026-12-05 rules --
so the effect of the fix is a table, not a claim.  Writes
`out/p5/tex/data/role_stats.json`.
"""
import json
import os
import re
import struct
import sys
import collections

ROOT = os.environ.get("EXA_ROOT") or r"D:\Desktop\ExAstris"
ASSETS = os.path.join(ROOT, "out", "assets")
DATA = os.path.join(ROOT, "out", "p5", "tex", "data")
sys.path[:0] = [os.path.join(ROOT, "out", "p5", "tex", "scripts")]
import stage_full as SF  # noqa: E402  (current rules)

PID_RE = re.compile(r"_-?\d+(?=\.png$)", re.I)
BYTES_PER_PX = {"Normal": 1.0, "Mask": 0.5, "UI": 1.0, "Vfx": 1.0, "Color": 1.0,
                "Vat": 8.0, "Lightmap": 1.0}
MIP_FACTOR = {"Normal": 4 / 3, "Mask": 4 / 3, "UI": 4 / 3, "Vfx": 4 / 3, "Color": 4 / 3,
              "Vat": 1.0, "Lightmap": 1.0}


def classify_old(name):
    """TextureImportSettings.Classify as it was before 2026-12-05."""
    p = ("assets/texpipelinerun/" + name).lower()
    f = os.path.splitext(name)[0].lower()
    if "/lightmaps/" in p or "_lma" in f:
        return "Lightmap"
    if "vat" in f:
        return "Vat"
    if f.endswith(("_nrm", "_n")) or "/normal" in p or "_normal" in f:
        return "Normal"
    if f.endswith(("_mask", "_m", "_control", "_splat0", "_splat1", "_splat2", "_splat3",
                   "_rm", "_metallic")) and "_uc" not in f and "_alpha" not in f:
        return "Mask"
    if "/t4m/" in p and "_uc" not in f and "_alpha" not in f:
        return "Mask"
    if "/ui/" in p or "/s_ui/" in p or f.startswith("t_ui") or f.startswith("ui_"):
        return "UI"
    if "/vfx/" in p:
        return "Vfx"
    return "Color"


def png_size(path):
    with open(path, "rb") as fh:
        head = fh.read(33)
    if head[:8] != b"\x89PNG\r\n\x1a\n" or head[12:16] != b"IHDR":
        raise ValueError("not a png: " + path)
    w, h = struct.unpack(">II", head[16:24])
    return w, h


def staged_plan():
    """(src, staged) for every png under out/assets, dedupe prefixes included."""
    files = SF.collect()
    per_clean = collections.defaultdict(list)
    for src in files:
        b = os.path.basename(src)
        clean = PID_RE.sub("", b)
        if not clean.lower().endswith(".png"):
            clean = os.path.splitext(b)[0] + ".png"
        per_clean[clean.lower()].append(src)
    plan = []
    for _clean_lc, srcs in sorted(per_clean.items()):
        for i, src in enumerate(srcs):
            clean = PID_RE.sub("", os.path.basename(src))
            plan.append((src, clean if i == 0 else "d%04d__%s" % (i + 1, clean)))
    return plan


def tally(plan, classify):
    stat = collections.defaultdict(lambda: {"files": 0, "px": 0, "vram": 0.0})
    px_of = {}
    for src, staged in plan:
        w, h = px_of.setdefault(src, png_size(src))
        role = classify(staged)
        px = w * h
        stat[role]["files"] += 1
        stat[role]["px"] += px
        stat[role]["vram"] += px * BYTES_PER_PX[role] * MIP_FACTOR[role]
    for v in stat.values():
        v["mpx"] = round(v["px"] / 1e6, 1)
        v["vramMB"] = round(v["vram"] / 1e6, 1)
    return dict(stat)


def main():
    plan = staged_plan()
    print("staged files:", len(plan))
    old = tally(plan, classify_old)
    new = tally(plan, SF.classify)

    # every file that changed role, so the delta is explainable
    moves = collections.Counter()
    for _src, staged in plan:
        a, b = classify_old(staged), SF.classify(staged)
        if a != b:
            moves[(a, b)] += 1

    roles = ["Normal", "Mask", "Vat", "Vfx", "Color", "Lightmap", "UI"]
    print("\n%-9s %8s %8s %10s %10s %10s %10s" %
          ("role", "old#", "new#", "oldMpx", "newMpx", "oldMB", "newMB"))
    for r in roles:
        o, n = old.get(r, {}), new.get(r, {})
        print("%-9s %8d %8d %10.1f %10.1f %10.1f %10.1f" %
              (r, o.get("files", 0), n.get("files", 0), o.get("mpx", 0), n.get("mpx", 0),
               o.get("vramMB", 0), n.get("vramMB", 0)))
    tot_old = sum(v["vramMB"] for v in old.values())
    tot_new = sum(v["vramMB"] for v in new.values())
    print("%-9s %8d %8d %10.1f %10.1f %10.1f %10.1f" %
          ("TOTAL", sum(v["files"] for v in old.values()), sum(v["files"] for v in new.values()),
           sum(v["mpx"] for v in old.values()), sum(v["mpx"] for v in new.values()), tot_old, tot_new))
    print("\nVRAM delta %+.1f MB (%.2f -> %.2f GB)" % (tot_new - tot_old, tot_old / 1024, tot_new / 1024))
    print("role moves:", {"%s->%s" % k: v for k, v in sorted(moves.items())})

    json.dump({"staged": len(plan), "old": old, "new": new,
               "totalOldMB": round(tot_old, 1), "totalNewMB": round(tot_new, 1),
               "moves": {"%s->%s" % k: v for k, v in sorted(moves.items())}},
              open(os.path.join(DATA, "role_stats.json"), "w", encoding="utf-8"),
              ensure_ascii=False, indent=1)
    print("-> out/p5/tex/data/role_stats.json")


if __name__ == "__main__":
    main()
