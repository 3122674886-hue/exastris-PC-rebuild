"""Seed .done markers from previously written shard logs so export resumes cheaply."""
import json, glob, os, re, sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from export import safe  # noqa: E402

ROOT = r"D:\Desktop\ExAstris"
OUT = os.path.join(ROOT, "out", "assets")

n = 0
for lp in glob.glob(os.path.join(ROOT, "out", "logs", "shard_full_*.jsonl")):
    for line in open(lp, encoding="utf-8"):
        st = json.loads(line)
        rel = st["bundle"]
        bdir = os.path.join(OUT, os.path.dirname(rel), safe(os.path.splitext(os.path.basename(rel))[0]))
        if not os.path.isdir(bdir):
            continue
        m = os.path.join(bdir, ".done")
        if os.path.exists(m):
            continue
        with open(m, "w", encoding="utf-8") as f:
            json.dump({k: v for k, v in st.items() if k != "errors"}, f)
        n += 1
print("markers written:", n)
