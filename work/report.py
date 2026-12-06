"""Final delivery report: bundle coverage + output inventory."""
import os, json, collections, time

ROOT = r"D:\Desktop\ExAstris"
OUT = os.path.join(ROOT, "out")
ASSETS = os.path.join(OUT, "assets")

ext_count = collections.Counter()
ext_bytes = collections.Counter()
done = skip = 0
for root, dirs, files in os.walk(ASSETS):
    if ".done" in files:
        done += 1
    if ".skip" in files:
        skip += 1
    for f in files:
        p = os.path.join(root, f)
        try:
            size = os.path.getsize(p)
        except OSError:
            continue
        ext = os.path.splitext(f)[1].lower() or "(none)"
        if ext == ".done":
            continue
        ext_count[ext] += 1
        ext_bytes[ext] += size

media = {}
for sub in ("ogg", "video", "audio"):
    base = os.path.join(OUT, "media", sub)
    if not os.path.isdir(base):
        continue
    n = b = 0
    for root, dirs, files in os.walk(base):
        for f in files:
            n += 1
            try:
                b += os.path.getsize(os.path.join(root, f))
            except OSError:
                pass
    media[sub] = {"files": n, "bytes": b}

report = {
    "generated": time.strftime("%Y-%m-%dT%H:%M:%S"),
    "bundles": {"done": done, "skip": skip, "total": 19500},
    "files": dict(sorted(ext_count.items(), key=lambda kv: -kv[1])),
    "bytes": dict(sorted(ext_bytes.items(), key=lambda kv: -kv[1])),
    "total_files": sum(ext_count.values()),
    "total_bytes": sum(ext_bytes.values()),
    "media": media,
}
dest = os.path.join(OUT, "report.json")
with open(dest, "w", encoding="utf-8") as f:
    json.dump(report, f, ensure_ascii=False, indent=2)

print(f"bundles done={done} skip={skip} / 19500 ({done/19500*100:.1f}%)")
print(f"files={report['total_files']:,} bytes={report['total_bytes']/1e9:.2f}GB")
for k, v in report["files"].items():
    print(f"  {k:8s} {v:8,d}  {report['bytes'][k]/1e6:10.1f} MB")
for k, v in media.items():
    print(f"media/{k}: {v['files']:,} files {v['bytes']/1e6:.0f} MB")
print("->", dest)
