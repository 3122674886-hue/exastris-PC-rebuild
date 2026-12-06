"""Bulk AssetBundle exporter for Ex Astris (Unity 2020.3.45f1, IL2CPP, no typetrees)."""
import sys, os, json, re, traceback, time, hashlib, io

PYPATH = r"D:\Desktop\ExAstris\pylibs"
WORK = r"D:\Desktop\ExAstris\work"
for p in (PYPATH, WORK):
    if p not in sys.path:
        sys.path.insert(0, p)

import exa_ab  # noqa: E402

exa_ab.install()

import UnityPy  # noqa: E402
from UnityPy.export.MeshExporter import export_mesh  # noqa: E402

BAD = re.compile(r'[<>:"/\\|?*\x00-\x1f]')


def safe(name, limit=90):
    n = BAD.sub("_", str(name)).strip(" .")
    if not n:
        n = "unnamed"
    return n[:limit]


def jsonable(v, depth=0):
    if depth > 12:
        return None
    if isinstance(v, (str, int, float, bool)) or v is None:
        return v
    if isinstance(v, dict):
        return {str(k): jsonable(x, depth + 1) for k, x in v.items()}
    if isinstance(v, (list, tuple)):
        return [jsonable(x, depth + 1) for x in v]
    if isinstance(v, bytes):
        return v.hex()[:128]
    return str(v)


def dump_raw(obj, bdir, name, tname, pid, stats):
    """Keep the serialized bytes of objects we cannot decode without type trees."""
    try:
        raw = obj.get_raw_data()
        if not raw:
            return False
        os.makedirs(bdir, exist_ok=True)
        fp = os.path.join(bdir, f"{safe(name or tname)}_{pid}.raw")
        with open(fp, "wb") as f:
            f.write(raw)
        stats["files"] += 1
        stats["raw"] = stats.get("raw", 0) + 1
        return True
    except Exception:
        return False


RAW_ONLY = {
    # no TypeTree in this IL2CPP build -> read() explodes on garbage field values
    "MonoBehaviour", "ParticleSystem", "ParticleSystemRenderer", "CanvasRenderer",
    "AnimationClip", "AnimatorController", "AnimatorOverrideController", "RuntimeAnimatorController",
}


def export_object(obj, outdir):
    """Return (ext, payload) or ('', None) when nothing was written."""
    t = obj.type.name
    if t in RAW_ONLY:
        return None
    d = obj.read()

    if t == "Texture2D":
        img = d.image
        if img is None:
            return None
        return "png", ("img", img)
    if t == "Sprite":
        img = d.image
        if img is None:
            return None
        return "png", ("img", img)
    if t == "Cubemap":
        img = d.image
        if img is None:
            return None
        return "png", ("img", img)
    if t == "Mesh":
        return "obj", ("text", export_mesh(d, "obj"))
    if t == "TextAsset":
        raw = d.m_Script
        if isinstance(raw, str):
            raw = raw.encode("utf-8", "surrogateescape")
        return "txt", ("bytes", raw)
    if t == "Font":
        fd = d.m_FontData
        if not fd:
            return None
        return "ttf", ("bytes", bytes(fd))
    if t == "AudioClip":
        samples = d.samples
        if samples:
            k, v = next(iter(samples.items()))
            return "wav", ("bytes", v)
        return None
    # generic fallback: typed dict -> json
    tree = obj.read_typetree()
    return "json", ("text", json.dumps(jsonable(tree), ensure_ascii=False))


def bundle_dir(rel):
    outroot = os.path.join(os.path.dirname(WORK), "out", "assets")
    base = os.path.join(outroot, os.path.dirname(rel))
    stem = os.path.splitext(os.path.basename(rel))[0]
    return os.path.join(base, safe(stem))


def process(job):
    src, rel = job
    bdir = bundle_dir(rel)
    marker = os.path.join(bdir, ".done")
    poison = os.path.join(bdir, ".skip")
    if os.path.exists(marker):
        try:
            prev = json.load(open(marker, encoding="utf-8"))
            prev["skipped"] = True
            return prev
        except Exception:
            pass
    if os.path.exists(poison):
        return {"bundle": rel, "skipped": True, "poisoned": True, "files": 0, "types": {}, "errors": []}
    stats = {"bundle": rel, "size": os.path.getsize(src), "objects": 0, "files": 0,
             "types": {}, "errors": []}
    try:
        env = UnityPy.load(src)
    except Exception as e:
        stats["errors"].append(f"load: {type(e).__name__}: {e}")
        return stats
    try:
        objs = list(env.objects)
    except Exception as e:
        stats["errors"].append(f"objects: {type(e).__name__}: {e}")
        return stats
    for obj in objs:
        pid = obj.path_id
        tname = "?"
        try:
            tname = obj.type.name
        except Exception:
            pass
        stats["objects"] += 1
        stats["types"][tname] = stats["types"].get(tname, 0) + 1
        name = ""
        try:
            if hasattr(obj, "peek_name"):
                name = obj.peek_name()
        except Exception:
            name = ""
        if tname in RAW_ONLY:
            dump_raw(obj, bdir, name, tname, pid, stats)
            continue
        try:
            res = export_object(obj, bdir)
        except Exception as e:
            stats["errors"].append(f"{tname}#{pid}: {type(e).__name__}: {str(e)[:80]}")
            # never lose payload: keep the raw serialized bytes for objects that
            # cannot be decoded without IL2CPP type trees
            dump_raw(obj, bdir, name, tname, pid, stats)
            continue
        if not res:
            continue
        ext, (kind, payload) = res
        if not name:
            try:
                name = getattr(obj.read(), "m_Name", "") or ""
            except Exception:
                name = ""
        fname = f"{safe(name)}_{pid}.{ext}"
        os.makedirs(bdir, exist_ok=True)
        fp = os.path.join(bdir, fname)
        try:
            if kind == "img":
                payload.save(fp, "PNG")
            elif kind == "bytes":
                with open(fp, "wb") as f:
                    f.write(payload)
            else:
                with open(fp, "w", encoding="utf-8", errors="surrogateescape") as f:
                    f.write(payload)
            stats["files"] += 1
        except Exception as e:
            stats["errors"].append(f"write {fname}: {type(e).__name__}: {str(e)[:60]}")
    try:
        os.makedirs(bdir, exist_ok=True)
        with open(marker, "w", encoding="utf-8") as f:
            json.dump({k: v for k, v in stats.items() if k != "errors"}, f)
    except Exception:
        pass
    return stats


def collect():
    """Enumerate bundles from hot-update dir and APK."""
    import zipfile
    jobs = []
    hot = r"D:\Desktop\ExAstris\raw\files\Download\ab"
    for root, _, files in os.walk(hot):
        for f in files:
            fp = os.path.join(root, f)
            rel = os.path.relpath(fp, hot)
            jobs.append((fp, os.path.join("hot", rel)))
    apk = r"D:\Desktop\ExAstris\raw\base.apk"
    zf = zipfile.ZipFile(apk)
    extract_dir = r"D:\Desktop\ExAstris\raw\apk_ab"
    for n in zf.namelist():
        if n.startswith("assets/ab/") and n.endswith(".ab"):
            dst = os.path.join(extract_dir, n[len("assets/ab/"):])
            if not (os.path.exists(dst) and os.path.getsize(dst) == zf.getinfo(n).file_size):
                os.makedirs(os.path.dirname(dst), exist_ok=True)
                with zf.open(n) as s, open(dst, "wb") as f:
                    while True:
                        c = s.read(1 << 20)
                        if not c:
                            break
                        f.write(c)
            jobs.append((dst, os.path.join("apk", n[len("assets/ab/"):])))
    return jobs


_PMC = None


def mem_commit_mb():
    """Working set / commit for this process, in MB."""
    global _PMC
    try:
        import ctypes, ctypes.wintypes as wt

        if _PMC is None:
            class PMC(ctypes.Structure):
                _fields_ = [("cb", wt.DWORD), ("PageFaultCount", wt.DWORD),
                            ("PeakWorkingSetSize", ctypes.c_size_t), ("WorkingSetSize", ctypes.c_size_t),
                            ("QuotaPeakPagedPoolUsage", ctypes.c_size_t), ("QuotaPagedPoolUsage", ctypes.c_size_t),
                            ("QuotaPeakNonPagedPoolUsage", ctypes.c_size_t), ("QuotaNonPagedPoolUsage", ctypes.c_size_t),
                            ("PagefileUsage", ctypes.c_size_t), ("PeakPagefileUsage", ctypes.c_size_t)]
            lib = ctypes.WinDLL("psapi.dll")
            fn = lib.GetProcessMemoryInfo
            fn.argtypes = [wt.HANDLE, ctypes.POINTER(PMC), wt.DWORD]
            fn.restype = wt.BOOL
            _PMC = (PMC, fn, ctypes.windll.kernel32.GetCurrentProcess())
        PMC, fn, h = _PMC
        c = PMC()
        c.cb = ctypes.sizeof(c)
        if not fn(h, ctypes.byref(c), c.cb):
            return -1, -1
        return round(c.WorkingSetSize / 1048576, 1), round(c.PagefileUsage / 1048576, 1)
    except Exception:
        return -1, -1


def _arm_watchdog(job, logdir, tag, shard, secs):
    """Kill this process if a single bundle takes longer than `secs`; mark it poisoned."""
    import threading

    src, rel = job
    bdir = bundle_dir(rel)

    def fire():
        try:
            os.makedirs(bdir, exist_ok=True)
            with open(os.path.join(bdir, ".skip"), "w") as f:
                f.write(f"timeout>{secs}s")
            with open(os.path.join(logdir, f"poison_{tag}_{shard}.log"), "a", encoding="utf-8") as f:
                f.write(f"{rel}\ttimeout>{secs}s\n")
        except Exception:
            pass
        finally:
            os._exit(7)

    t = threading.Timer(secs, fire)
    t.daemon = True
    t.start()
    return t


if __name__ == "__main__":
    import argparse, gc

    ap = argparse.ArgumentParser()
    ap.add_argument("--shard", type=int, default=0)
    ap.add_argument("--shards", type=int, default=1)
    ap.add_argument("--budget", type=int, default=0, help="stop after N bundles this run (0 = unlimited)")
    ap.add_argument("--bundle-timeout", type=int, default=120, help="watchdog seconds per bundle (0 = off)")
    ap.add_argument("--tag", default="main")
    ap.add_argument("--todo-only", action="store_true",
                    help="process every bundle that has neither .done nor .skip, ignoring cursors")
    ap.add_argument("--todo-file", default="", help="frozen JSON list of [src,rel] jobs to shard")
    args = ap.parse_args()

    t0 = time.time()
    jobs = sorted(collect())
    print(f"bundles: {len(jobs)} in {time.time()-t0:.1f}s", flush=True)

    logdir = os.path.join(os.path.dirname(WORK), "out", "logs")
    os.makedirs(logdir, exist_ok=True)
    cursor_file = os.path.join(logdir, f"cursor_{args.tag}_{args.shard}.txt")
    flag_file = os.path.join(logdir, f"done_{args.tag}_{args.shard}.flag")

    if args.todo_file:
        # frozen work list -> every worker shards the SAME ordering (no gaps)
        with open(args.todo_file, encoding="utf-8") as f:
            jobs = [tuple(x) for x in json.load(f)]
        print(f"todo file: {len(jobs)} bundles", flush=True)
        mine = jobs[args.shard::args.shards]
        if args.budget:
            mine = mine[:args.budget]
    elif args.todo_only:
        jobs = [j for j in jobs
                if not os.path.exists(os.path.join(bundle_dir(j[1]), ".done"))
                and not os.path.exists(os.path.join(bundle_dir(j[1]), ".skip"))]
        print(f"todo: {len(jobs)} bundles", flush=True)
        mine = jobs[args.shard::args.shards]
        if args.budget:
            mine = mine[:args.budget]
    else:
        start = 0
        if os.path.exists(cursor_file):
            try:
                start = int(open(cursor_file).read().strip() or 0)
            except Exception:
                start = 0
        if start >= len(jobs):
            open(flag_file, "w").close()
            print(f"DONE shard {args.shard}: all {len(jobs)} walked (cursor {start})")
            sys.exit(0)

        mine = jobs[start::args.shards]
        if args.budget:
            mine = mine[:args.budget]

    log = open(os.path.join(logdir, f"shard_{args.tag}_{args.shard}.jsonl"), "a", encoding="utf-8")

    t0 = time.time()
    agg, errors, files, skipped = {}, 0, 0, 0
    for i, job in enumerate(mine, 1):
        cur_file = os.path.join(logdir, f"current_{args.tag}_{args.shard}.txt")
        with open(cur_file, "w", encoding="utf-8") as f:
            f.write(job[1])
        stop = []
        if args.bundle_timeout:
            stop.append(_arm_watchdog(job, logdir, args.tag, args.shard, args.bundle_timeout))
        try:
            st = process(job)
        except Exception:
            st = {"bundle": job[1], "files": 0, "types": {}, "errors": [traceback.format_exc()[-300:]]}
        finally:
            for t in stop:
                t.cancel()
        log.write(json.dumps(st, ensure_ascii=False) + "\n")
        if st.get("skipped"):
            skipped += 1
        else:
            files += st["files"]
            errors += len(st["errors"])
        for k, v in st["types"].items():
            agg[k] = agg.get(k, 0) + v
        del st
        if i % 20 == 0:
            gc.collect()
        if i % 50 == 0:
            el = time.time() - t0
            cur, peak = mem_commit_mb()
            log.flush()
            print(f"  [{args.shard}] {i}/{len(mine)} {i/el:.1f} b/s files={files} skip={skipped} err={errors} "
                  f"mem={cur}MB peak={peak}MB", flush=True)
            if not args.todo_only and not args.todo_file:
                with open(cursor_file, "w") as f:
                    f.write(str(start + i * args.shards))
    log.close()
    cur, peak = mem_commit_mb()
    if args.todo_only or args.todo_file:
        print(f"DONE shard {args.shard}: {len(mine)} bundles in {time.time()-t0:.0f}s files={files} "
              f"skipped={skipped} errors={errors} mem={cur}MB peak={peak}MB")
        open(flag_file, "w").close()
    else:
        start += len(mine) * args.shards
        with open(cursor_file, "w") as f:
            f.write(str(start))
        print(f"DONE shard {args.shard}: {len(mine)} bundles in {time.time()-t0:.0f}s files={files} "
              f"skipped={skipped} errors={errors} mem={cur}MB peak={peak}MB cursor={start}/{len(jobs)}")
        if start >= len(jobs):
            open(flag_file, "w").close()
            print("NO_MORE")
    print("types:", json.dumps(dict(sorted(agg.items(), key=lambda kv: -kv[1])))[:800])
