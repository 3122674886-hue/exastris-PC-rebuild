"""Stratified survey of Texture2D serialized headers (format / mips / size).

out/assets is 6 GB, so we do not walk every bundle: we pick ~160 bundles that are
known to carry textures (sqlite `asset` table), load each once with UnityPy and read
only the Texture2D header bytes (no pixel decode).  The result is the format mix and
the mip-count distribution that the memory model needs.
"""
import json
import os
import random
import sqlite3
import sys
import time
import collections

ROOT = r"D:\harnessworking\exastris"
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import texsrc  # noqa: E402

OUT = os.path.join(ROOT, "out", "p5", "tex", "data", "format_survey.json")


def main():
    con = sqlite3.connect(texsrc.DB, uri=True)
    rows = con.execute("select bundle, path_id, asset_path from asset where class_name='Texture2D'").fetchall()
    by_bundle = collections.defaultdict(list)
    for b, pid, p in rows:
        by_bundle[b].append((pid, p))
    print("texture bundles", len(by_bundle), "textures", len(rows))

    order = sorted(by_bundle.items(), key=lambda kv: -len(kv[1]))
    fixed = [b for b, _ in order[:40]]          # heaviest bundles, always included
    rest = [b for b, _ in order[40:]]
    rng = random.Random(20261204)
    sample = fixed + rng.sample(rest, min(120, len(rest)))
    print("sampling bundles", len(sample))

    import UnityPy
    import mesh_export4 as E

    recs = []
    t0 = time.time()
    for i, b in enumerate(sample):
        p = E.M.bundle_path(b)
        if not p:
            continue
        try:
            env = UnityPy.load(p)
        except Exception as e:
            print("  load fail", b, e)
            continue
        want = {str(pid): name for pid, name in by_bundle[b]}
        for o in env.objects:
            if o.class_id != 28:
                continue
            h = texsrc.header_from_stub(o.get_raw_data())
            if h is None:
                continue
            name = want.get(str(o.path_id))
            recs.append({"bundle": b, "pid": o.path_id, "asset": name,
                         "w": h["w"], "h": h["h"], "fmt": h["fmt"],
                         "mips": h["mips"], "complete": h.get("complete"),
                         "streamed": bool(h.get("stream"))})
        if (i + 1) % 20 == 0:
            print("  %d/%d bundles, %d textures, %.0fs" % (i + 1, len(sample), len(recs), time.time() - t0))
    out = {"bundles_sampled": len(sample), "bundles_total": len(by_bundle),
           "textures_total": len(rows), "textures_sampled": len(recs),
           "secs": round(time.time() - t0, 1), "recs": recs}
    with open(OUT, "w", encoding="utf-8") as f:
        json.dump(out, f)
    print("textures sampled", len(recs), "secs", out["secs"])
    print(collections.Counter(r["fmt"] for r in recs).most_common())
    print(collections.Counter(r["mips"] for r in recs).most_common())


if __name__ == "__main__":
    main()
