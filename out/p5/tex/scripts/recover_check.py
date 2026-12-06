"""Prove that the 1,045 'missing' textures are a decode gap, not lost data.

Picks 25 PathIDs from missing.json at random, pulls each one out of its original
bundle by hand (header + .resS slice), decodes the ASTC blocks and writes a PNG.
"""
import json
import os
import random
import sys
import time

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = r"D:\harnessworking\exastris"
sys.path.insert(0, HERE)
import texsrc  # noqa: E402

OUTDIR = os.path.join(ROOT, "out", "p5", "tex", "recovered_sample")
RES = os.path.join(ROOT, "out", "p5", "tex", "data", "recover_check.json")


def main():
    miss = json.load(open(os.path.join(ROOT, "out", "p5", "tex", "data", "missing.json"),
                          encoding="utf-8"))
    uniq = {}
    for m in miss:
        if m["recoverable"]:
            uniq[m["pid"]] = m
    rng = random.Random(7)
    picks = rng.sample(sorted(uniq), 25)
    os.makedirs(OUTDIR, exist_ok=True)
    ok = []
    t0 = time.time()
    for pid in picks:
        m = uniq[pid]
        t = time.time()
        img, hdr = texsrc.load(pid)
        dt = time.time() - t
        if img is None:
            ok.append({"pid": pid, "name": m["texture"], "ok": False})
            print("FAIL", m["texture"])
            continue
        fn = "%s_%d.png" % (m["texture"], pid)
        fn = "".join(c if c.isalnum() or c in "._-" else "_" for c in fn)
        img.save(os.path.join(OUTDIR, fn))
        ok.append({"pid": pid, "name": m["texture"], "ok": True, "w": img.width,
                   "h": img.height, "fmt": hdr["fmt"], "mips": hdr["mips"],
                   "sec": round(dt, 3)})
        print("ok  %-46s %dx%d fmt=%s %.2fs" % (m["texture"], img.width, img.height, hdr["fmt"], dt))
    good = [x for x in ok if x["ok"]]
    print("\nrecovered %d/%d in %.1fs, mean %.2fs/texture" % (
        len(good), len(picks), time.time() - t0,
        sum(x["sec"] for x in good) / max(1, len(good))))
    json.dump({"picks": len(picks), "ok": len(good), "secs": round(time.time() - t0, 1),
               "items": ok}, open(RES, "w", encoding="utf-8"), ensure_ascii=False, indent=1)


if __name__ == "__main__":
    main()
