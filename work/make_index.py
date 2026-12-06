"""Build the viewer index (sharded, gzip) from out/assets + out/media."""
import os, json, time, gzip

ROOT = r"D:\Desktop\ExAstris"
OUTROOT = os.path.join(ROOT, "out")
DEST = os.path.join(OUTROOT, "viewer", "data")

KINDS = ["png", "obj", "json", "txt", "ttf", "wav", "ogg", "mp4", "shader", "raw", "bin", "other"]
KIDX = {k: i for i, k in enumerate(KINDS)}
CHUNK = 120000


def kind_of(ext):
    ext = ext.lower().lstrip(".")
    if ext in ("png", "jpg", "jpeg", "webp", "bmp", "tga"):
        return "png"
    if ext == "obj":
        return "obj"
    if ext == "json":
        return "json"
    if ext in ("txt", "bytes", "csv", "xml", "asset", "yaml", "yml"):
        return "txt"
    if ext in ("ttf", "otf"):
        return "ttf"
    if ext in ("wav", "mp3", "flac", "m4a"):
        return "wav"
    if ext in ("ogg", "oga"):
        return "ogg"
    if ext in ("mp4", "webm"):
        return "mp4"
    if ext in ("shader", "cg", "hlsl", "glsl", "compute"):
        return "shader"
    if ext == "raw":
        return "raw"
    if ext in ("bin", "dat", "ab"):
        return "bin"
    return "other"


def scan(sub):
    items = []
    base = os.path.join(OUTROOT, sub)
    if not os.path.isdir(base):
        return items
    for root, dirs, files in os.walk(base):
        dirs[:] = [d for d in dirs if not d.startswith(".")]
        for f in files:
            if f.startswith("."):
                continue
            fp = os.path.join(root, f)
            try:
                size = os.path.getsize(fp)
            except OSError:
                continue
            rel = os.path.relpath(fp, OUTROOT).replace("\\", "/")
            items.append([rel, KIDX[kind_of(os.path.splitext(f)[1])], size])
    return items


def main():
    t0 = time.time()
    items = scan("assets")
    items += scan("media")
    items.sort(key=lambda x: x[0])
    counts = {}
    total = 0
    for _, k, s in items:
        counts[KINDS[k]] = counts.get(KINDS[k], 0) + 1
        total += s

    os.makedirs(DEST, exist_ok=True)
    for old in os.listdir(DEST):
        if old.startswith("s") and old.endswith(".json.gz"):
            os.remove(os.path.join(DEST, old))

    shards = []
    for i in range(0, len(items), CHUNK):
        chunk = items[i:i + CHUNK]
        name = f"s{i // CHUNK}.json.gz"
        blob = json.dumps(chunk, ensure_ascii=False, separators=(",", ":")).encode("utf-8")
        with gzip.open(os.path.join(DEST, name), "wb", compresslevel=6) as f:
            f.write(blob)
        shards.append({"file": name, "from": i, "count": len(chunk)})

    manifest = {
        "generated": time.strftime("%Y-%m-%dT%H:%M:%S"),
        "kinds": KINDS,
        "counts": counts,
        "totalBytes": total,
        "totalItems": len(items),
        "shards": shards,
    }
    with open(os.path.join(DEST, "index.json"), "w", encoding="utf-8") as f:
        json.dump(manifest, f, ensure_ascii=False, separators=(",", ":"))

    gz_total = sum(os.path.getsize(os.path.join(DEST, s["file"])) for s in shards)
    print(f"{len(items):,} items, {total/1e9:.2f} GB, {len(shards)} shards, {gz_total/1e6:.1f} MB gz, "
          f"{time.time()-t0:.0f}s")
    print("counts:", json.dumps(counts, sort_keys=True))


if __name__ == "__main__":
    main()
