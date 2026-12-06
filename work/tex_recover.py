r"""Recover the textures that the bulk exporter left behind as `.raw` stubs.

Why
---
The 2026-11 bulk export called `Texture2D.image`.  For ~1,045 textures whose name is
not 4-byte aligned (or whose pixels are streamed into the `.resS`) UnityPy returns
None, and the exporter wrote `get_raw_data()` to `<Name>_<PathID>.raw` instead.  The
stub still carries the full header (w/h/format/mipCount) and the `m_StreamData`
pointer, so the payload can be sliced out of the original bundle's `.resS` and
decoded by hand - the same thing `out/p5/tex/scripts/recover_check.py` proved on 25
samples (25/25).

This script does it for the whole missing set, in parallel, and writes a per-texture
report (ok / fail + reason, size, format, alpha stats) so nothing is skipped
silently.

Output layout (same convention as the successful exports):
    out/assets/<hot|apk>/<asset dir>/<TextureName>_<PathID>.png
i.e. right next to the `.raw` stub, which is also what `stage_full.py` globs.

Usage
-----
    python work/tex_recover.py --limit 24 --workers 1     # pilot
    python work/tex_recover.py --workers 8                # full 1,045
    python work/tex_recover.py --workers 8 --out out/p5/tex/run_recover.json
"""
import argparse
import collections
import json
import os
import sqlite3
import struct
import sys
import time
import traceback
from concurrent.futures import ProcessPoolExecutor

ROOT = r"D:\Desktop\ExAstris"
ASSETS = os.path.join(ROOT, "out", "assets")
for _p in (os.path.join(ROOT, "pylibs"), os.path.join(ROOT, "work")):
    if _p not in sys.path:
        sys.path.insert(0, _p)
import exa_ab  # noqa: E402
exa_ab.install()  # AssetBundle block flag 5 (custom LZ4) - needed in every worker
DATA = os.path.join(ROOT, "out", "p5", "tex", "data")
DEFAULT_REPORT = os.path.join(ROOT, "out", "p5", "tex", "run_recover.json")

# Unity TextureFormat (scripting enum) -> decoder
ASTC = {48: (4, 4), 49: (5, 5), 50: (6, 6), 51: (8, 8), 52: (10, 10), 53: (12, 12)}
BC = {10: ("bc1", 8), 12: ("bc3", 16), 25: ("bc7", 16), 26: ("bc4", 8), 27: ("bc5", 16)}
RAW_PX = {3: ("RGB", 3), 4: ("RGBA", 4)}  # RGB24 / RGBA32, uncompressed


# --------------------------------------------------------------------------- header
def header_from_stub(raw):
    """Parse the serialized Texture2D header the stub still holds.

    Same layout as work/tex_export2.py man-made parser (this build writes an
    unaligned name and pads to 4 bytes, so the typetree walk drifts):
        i32 nameLen + name, pad4, 8 bytes, w, h, completeSize, pad, format, mips,
        ..., then the stream block: i64 offset, u32 size, i32 pathLen, "archive:/..."
    """
    if len(raw) < 44:
        return None
    namelen = struct.unpack_from("<i", raw, 0)[0]
    if not (0 < namelen < 300) or 4 + namelen > len(raw):
        return None
    base = ((4 + namelen + 3) // 4) * 4 + 8
    if base + 24 > len(raw):
        return None
    w, h, complete, _stripped, fmt, mips = struct.unpack_from("<iiiiii", raw, base)
    if not (0 < w <= 16384 and 0 < h <= 16384):
        return None
    out = {
        "name": raw[4:4 + namelen].decode("utf-8", "replace"),
        "w": w, "h": h, "complete": complete, "fmt": fmt, "mips": mips,
    }
    i = raw.find(b"archive:/")
    if i > 24:
        try:
            off = struct.unpack_from("<Q", raw, i - 16)[0]
            size = struct.unpack_from("<I", raw, i - 8)[0]
            plen = struct.unpack_from("<i", raw, i - 4)[0]
            path = raw[i:i + max(0, plen)].decode("utf-8", "replace").split("\x00")[0]
            out["stream"] = {"offset": off, "size": size, "path": path}
        except Exception:
            pass
    return out


def expected_base_bytes(fmt, w, h):
    """Bytes needed for mip 0 only (the `.resS` slice also holds the mip chain)."""
    if fmt in ASTC:
        bw, bh = ASTC[fmt]
        return ((w + bw - 1) // bw) * ((h + bh - 1) // bh) * 16
    if fmt in BC:
        _name, bpb = BC[fmt]
        return ((w + 3) // 4) * ((h + 3) // 4) * bpb
    if fmt in RAW_PX:
        _mode, bpp = RAW_PX[fmt]
        return w * h * bpp
    if fmt == 63:  # R8
        return w * h
    if fmt == 17:  # RGBAHalf
        return w * h * 8
    return None


# --------------------------------------------------------------------------- decode
def decode_texture(fmt, data, w, h):
    """Decode mip 0 -> PIL.Image, oriented exactly like the 11,370 exported PNGs.

    Two details were measured against an existing exported PNG (2026-12-05):
      * UnityPy's exporter (which produced the 11,370 working PNGs) calls
        `parse_image_data(..., flip=True)`, so the PNG is vertically flipped
        relative to the raw block order.  Reproducing the flip makes the recovered
        pixels match the exporter to <=1 LSB (verified: maxdiff 1, mean 0.167).
      * compressed formats pad w/h up to a block multiple before decoding and crop
        afterwards.  All 1,045 textures here are power-of-two, but keep the path.
    """
    import texture2ddecoder
    from PIL import Image

    if fmt in ASTC:
        bw, bh = ASTC[fmt]
        pw = (w + bw - 1) // bw * bw
        ph = (h + bh - 1) // bh * bh
        raw = texture2ddecoder.decode_astc(data, pw, ph, bw, bh)
        img = Image.frombytes("RGBA", (pw, ph), raw, "raw", "BGRA")
    elif fmt in BC:
        fn, _ = BC[fmt]
        pw = (w + 3) // 4 * 4
        ph = (h + 3) // 4 * 4
        raw = getattr(texture2ddecoder, "decode_" + fn)(data, pw, ph)
        if fmt == 26:  # BC4 -> one channel, replicate
            img = Image.frombytes("L", (pw, ph), raw).convert("RGBA")
        else:  # BC1/BC3/BC5/BC7 -> decoder returns BGRA bytes
            img = Image.frombytes("RGBA", (pw, ph), raw, "raw", "BGRA")
    elif fmt in RAW_PX:
        mode, bpp = RAW_PX[fmt]
        need = w * h * bpp
        if len(data) < need:
            raise ValueError("payload short: got %d need %d" % (len(data), need))
        img = Image.frombytes(mode, (w, h), data[:need]).convert("RGBA")
    elif fmt == 63:  # R8 -> grey, opaque
        need = w * h
        if len(data) < need:
            raise ValueError("payload short: got %d need %d" % (len(data), need))
        img = Image.frombytes("L", (w, h), data[:need]).convert("RGBA")
    elif fmt == 17:  # RGBAHalf
        import numpy as np
        need = w * h * 8
        if len(data) < need:
            raise ValueError("payload short: got %d need %d" % (len(data), need))
        a = np.frombuffer(data[:need], dtype="<f2").astype(np.float32).reshape(h, w, 4)
        a = np.clip(a, 0.0, 1.0) * 255.0
        img = Image.fromarray(a.round().astype(np.uint8), "RGBA")
    else:
        raise ValueError("unsupported format %d" % fmt)

    if img.size != (w, h):
        img = img.crop((0, 0, w, h))
    if img.size != (w, h):
        raise ValueError("decoded size %s != header %dx%d" % (img.size, w, h))
    return img.transpose(Image.Transpose.FLIP_TOP_BOTTOM)


def stats_of(img):
    import numpy as np
    a = np.asarray(img).astype(np.int16)
    rgb = a[:, :, :3]
    out = {
        "rgbMin": [int(x) for x in rgb.reshape(-1, 3).min(0)],
        "rgbMax": [int(x) for x in rgb.reshape(-1, 3).max(0)],
        "rgbMean": round(float(rgb.mean()), 2),
        "rgbStd": round(float(rgb.std()), 2),
        "alphaMin": int(a[:, :, 3].min()),
        "alphaMax": int(a[:, :, 3].max()),
        "constant": bool(rgb.std() < 0.5),
    }
    # normal-map sanity: reconstruct unit vectors from RGB
    n = rgb.astype(np.float32) / 127.5 - 1.0
    ln = np.sqrt((n * n).sum(2))
    out["normalLenMean"] = round(float(ln.mean()), 3)
    out["normalLenStd"] = round(float(ln.std()), 3)
    return out


# --------------------------------------------------------------------------- worker
def run_chunk(task):
    """task = {"items": [(pid, texture, stub, w, h, fmt)], "bundle": <path>}"""
    pid_list = []
    res = []
    bundle = task["bundle"]
    try:
        import UnityPy
        env = UnityPy.load(bundle)

        def res_bytes(env):
            for bf in env.files.values():
                for k, v in getattr(bf, "files", {}).items():
                    if k.endswith(".resS"):
                        try:
                            return bytes(v)
                        except Exception:
                            return v.read()
            return None

        res = res_bytes(env)
        load_err = None
    except Exception as e:
        env = None
        res = None
        load_err = "%s: %s" % (type(e).__name__, e)

    items = task["items"]
    for it in items:
        pid, texture, stub, w, h, fmt = it
        t0 = time.time()
        rec = {"pid": pid, "texture": texture, "w": w, "h": h, "fmt": fmt,
               "stub": os.path.relpath(stub, ROOT).replace(os.sep, "/")}
        try:
            if load_err:
                raise ValueError("bundle load failed: " + load_err)
            raw = open(stub, "rb").read()
            hdr = header_from_stub(raw)
            if hdr is None:
                raise ValueError("header unparsed (%d bytes)" % len(raw))
            sd = hdr.get("stream") or {}
            data = None
            if res is not None and sd.get("size"):
                off, size = int(sd["offset"]), int(sd["size"])
                data = res[off:off + size]
                if len(data) != size:
                    raise ValueError("resS slice short: got %d need %d at %d"
                                     % (len(data), size, off))
            need = expected_base_bytes(fmt, w, h)
            if need is None:
                raise ValueError("unsupported format %d" % fmt)
            if data is None:
                raise ValueError("no stream pointer and no inline payload")
            if len(data) < need:
                raise ValueError("payload short: got %d need %d" % (len(data), need))
            img = decode_texture(fmt, data, w, h)
            dst = os.path.join(os.path.dirname(stub), "%s_%d.png" % (texture, pid))
            os.makedirs(os.path.dirname(dst), exist_ok=True)
            img.save(dst)
            s = stats_of(img)
            rec.update(s)
            rec.update({"ok": True, "png": os.path.relpath(dst, ROOT).replace(os.sep, "/"),
                        "pngBytes": os.path.getsize(dst),
                        "sec": round(time.time() - t0, 3)})
        except Exception as e:
            rec.update({"ok": False, "error": "%s: %s" % (type(e).__name__, e),
                        "sec": round(time.time() - t0, 3)})
            txt = traceback.format_exc(limit=2)
            rec["trace"] = txt.strip().splitlines()[-3:]
        pid_list.append(rec)
    return pid_list


def run_group(p):
    """One ProcessPool task: a list of {bundle, items} blocks handed to run_chunk."""
    out = []
    for t in p["bundles"]:
        out.extend(run_chunk({"bundle": t["bundle"], "items": t["items"]}))
    return out


# --------------------------------------------------------------------------- index
def build_stub_index(pids):
    """pid -> stub path.  Exactly one stub exists per missing pid (verified)."""
    want = set(pids)
    idx = {}
    for dp, _dn, fn in os.walk(ASSETS):
        for f in fn:
            if not f.lower().endswith(".raw"):
                continue
            try:
                pid = int(f[:-4].rsplit("_", 1)[1])
            except (ValueError, IndexError):
                continue
            if pid in want and pid not in idx:
                idx[pid] = os.path.join(dp, f)
    return idx


def classify(name):
    """Mirror of TextureImportSettings.Classify for a flat staged name."""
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


# --------------------------------------------------------------------------- selftest
def selftest(n=20, seed=11):
    """Decode N textures that DID export a PNG and diff against that PNG.

    This is the correctness proof for the recovery decoder: same header parse, same
    `.resS` slice, same orientation.  A max diff of <=1 means we reproduce the
    exporter's output (only PNG rounding differs).
    """
    import random

    import numpy as np
    import UnityPy
    from PIL import Image

    sys.path[:0] = [os.path.join(ROOT, "pylibs"), os.path.join(ROOT, "work")]
    import mesh_export4 as E
    import mesh_probe as M

    con = sqlite3.connect("file:" + os.path.join(ROOT, "out", "p2", "exastris.sqlite")
                          + "?mode=ro", uri=True)
    # candidates: PNGs whose pid is a Texture2D row in sqlite (Sprite/subresource
    # PNGs have no object to parse and are out of scope for this check)
    have = []
    for dp, _dn, fn in os.walk(ASSETS):
        for f in fn:
            if not f.lower().endswith(".png"):
                continue
            try:
                pid = int(f[:-4].rsplit("_", 1)[1])
            except (ValueError, IndexError):
                continue
            r = con.execute("select asset_path, bundle from asset where path_id=?",
                            (pid,)).fetchone()
            if r and str(r[0]).lower().rsplit(".", 1)[-1] not in ("png", "tga", "jpg"):
                continue  # not a Texture2D asset path
            if not r:
                continue
            have.append((pid, os.path.join(dp, f), r))
    have.sort()
    rng = random.Random(seed)
    picks = rng.sample(have, min(n, len(have)))
    out = []
    for pid, png, r in picks:
        rec = {"pid": pid, "png": os.path.relpath(png, ROOT).replace(os.sep, "/"),
               "asset": r[0], "bundle": r[1]}
        try:
            env = UnityPy.load(M.bundle_path(r[1]))
            res = E.res_bytes(env)
            o = next(x for x in env.objects
                     if x.class_id == 28 and str(x.path_id) == str(pid))
            hdr = header_from_stub(o.get_raw_data())
            sd = hdr.get("stream") or {}
            data = res[int(sd["offset"]):int(sd["offset"]) + int(sd["size"])]
            img = decode_texture(hdr["fmt"], data, hdr["w"], hdr["h"])
            ref = Image.open(png).convert("RGBA")
            if ref.size != img.size:
                rec.update({"ok": False, "error": "size %s vs png %s" % (img.size, ref.size)})
            else:
                a = np.asarray(img).astype(np.int16)
                b = np.asarray(ref).astype(np.int16)
                d = np.abs(a - b)
                rec.update({"ok": True, "w": img.width, "h": img.height, "fmt": hdr["fmt"],
                            "maxDiff": int(d.max()), "meanDiff": round(float(d.mean()), 3),
                            "exact": bool(d.max() == 0)})
        except StopIteration:
            rec.update({"ok": False, "skipped": True,
                        "error": "object not in mapped bundle (dup/shared bundle)"})
        except Exception as exc:  # noqa: BLE001
            rec.update({"ok": False, "error": "%s: %s" % (type(exc).__name__, exc)})
        out.append(rec)
    good = [x for x in out if x.get("ok")]
    skipped = [x for x in out if x.get("skipped")]
    out_all = [x for x in out if not x.get("skipped")]
    summary = {"picks": len(out), "ok": len(good), "skipped": len(skipped),
               "compared": len(out_all),
               "maxDiffMax": max([x["maxDiff"] for x in good], default=None),
               "meanDiffAvg": round(sum(x["meanDiff"] for x in good) / max(1, len(good)), 3),
               "items": out}
    json.dump(summary, open(os.path.join(DATA, "recover_selftest.json"), "w",
                            encoding="utf-8"), ensure_ascii=False, indent=1)
    print("selftest %d/%d ok (%d skipped), maxDiff<=%s meanDiff=%.3f -> %s"
          % (len(good), len(out_all), len(skipped), summary["maxDiffMax"], summary["meanDiffAvg"],
             os.path.join(DATA, "recover_selftest.json")))
    for x in out:
        print("  ", "ok " if x.get("ok") else "FAIL", x.get("w"), x.get("h"),
              "fmt", x.get("fmt"), "maxDiff", x.get("maxDiff"), x.get("error", ""))
    return 0 if len(good) == len(out_all) else 1


# --------------------------------------------------------------------------- inventory
def inventory_stubs():
    """Every `.raw` texture stub under out/assets that has no PNG content yet.

    `missing.json` was built by walking `<material>.mat/` dirs only, so it missed the
    stubs that sit next to prefabs / anim clips / fbx / source textures (785 of them,
    2026-12-05).  This walks the whole asset tree and decides "missing" by content:
    a stub is only missing if no PNG exists for its pid AND no PNG with the same
    texture name exists under any pid (hot/apk duplicates).
    """
    stubs = {}
    for dp, _dn, fn in os.walk(ASSETS):
        for f in fn:
            if not (f.startswith("T_") and f.lower().endswith(".raw")):
                continue
            b = f[:-4]
            if "_" not in b:
                continue
            try:
                pid = int(b.rsplit("_", 1)[1])
            except ValueError:
                continue
            stubs.setdefault(pid, (os.path.join(dp, f), b.rsplit("_", 1)[0]))

    pids_with_png, names_with_png = set(), set()
    for dp, _dn, fn in os.walk(ASSETS):
        for f in fn:
            if not f.lower().endswith(".png"):
                continue
            b = f[:-4]
            try:
                pid = int(b.rsplit("_", 1)[1])
            except ValueError:
                continue
            pids_with_png.add(pid)
            names_with_png.add(b.rsplit("_", 1)[0].lower())

    todo = [p for p in stubs
            if p not in pids_with_png and stubs[p][1].lower() not in names_with_png]
    con = sqlite3.connect("file:" + os.path.join(ROOT, "out", "p2", "exastris.sqlite")
                          + "?mode=ro", uri=True)
    out = []
    for pid in sorted(todo):
        stub, texture = stubs[pid]
        row = con.execute("select bundle from asset where path_id=?", (pid,)).fetchone()
        hdr = header_from_stub(open(stub, "rb").read())
        rec = {"pid": pid, "texture": texture, "stub": stub,
               "w": hdr["w"] if hdr else 0, "h": hdr["h"] if hdr else 0,
               "fmt": hdr["fmt"] if hdr else -1,
               "bundle": row[0] if row else None}
        out.append(rec)
    return out


# --------------------------------------------------------------------------- main
def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--missing", default=os.path.join(DATA, "missing.json"))
    ap.add_argument("--out", default=DEFAULT_REPORT)
    ap.add_argument("--workers", type=int, default=8)
    ap.add_argument("--limit", type=int, default=0)
    ap.add_argument("--no-save", action="store_true")
    ap.add_argument("--stubs", action="store_true",
                    help="ignore missing.json and recover every stub lacking a PNG")
    ap.add_argument("--selftest", type=int, default=0,
                    help="decode N already-exported PNGs and diff (correctness proof)")
    a = ap.parse_args()
    if a.selftest:
        return selftest(a.selftest)

    miss = []
    uniq = collections.OrderedDict()
    slots = collections.defaultdict(list)
    if a.stubs:
        inv = inventory_stubs()
        for m in inv:
            uniq[m["pid"]] = m
        print("stub inventory: %d stubs without PNG content" % len(inv), flush=True)
    else:
        miss = json.load(open(a.missing, encoding="utf-8"))
        for m in miss:
            if not m.get("recoverable"):
                continue
            slots[m["pid"]].append("%s.%s" % (m["material"], m["slot"]))
            if m["pid"] not in uniq:
                uniq[m["pid"]] = m
    pids = list(uniq)
    if a.limit:
        pids = pids[:a.limit]
    print("missing pids:", len(uniq), "-> this run:", len(pids), flush=True)

    t0 = time.time()
    idx = build_stub_index(pids)
    print("stub index: %d/%d (%.1fs)" % (len(idx), len(pids), time.time() - t0), flush=True)
    no_stub = [p for p in pids if p not in idx]

    by_bundle = collections.defaultdict(list)
    for pid in pids:
        if pid not in idx:
            continue
        m = uniq[pid]
        by_bundle[m.get("bundle") or ""].append((pid, m["texture"], idx[pid],
                                       int(m["w"]), int(m["h"]), int(m["fmt"])))

    # resolve bundle paths now (fail fast instead of inside workers)
    sys.path[:0] = [os.path.join(ROOT, "pylibs"), os.path.join(ROOT, "work")]
    import mesh_probe as M
    tasks, unresolved = [], []
    for b, items in by_bundle.items():
        p = M.bundle_path(b)
        if not p or not os.path.exists(p):
            unresolved.append(b)
            continue
        tasks.append({"bundle": p, "items": items})
    tasks.sort(key=lambda t: t["bundle"])
    print("bundles: %d resolved, %d unresolved; textures in tasks: %d"
          % (len(tasks), len(unresolved), sum(len(t["items"]) for t in tasks)), flush=True)

    # interleave so workers get similar amounts of work
    k = max(1, a.workers * 3)
    chunks = [{"bundle": None, "items": []} for _ in range(min(k, len(tasks)))]
    for i, t in enumerate(tasks):
        chunks[i % len(chunks)]["items"].append(t)
    payload = []
    for c in chunks:
        items = []
        for t in c["items"]:
            items.extend(t["items"])
        payload.append({"bundle": None, "items": items, "bundles": c["items"]})

    results = []
    done = 0
    t1 = time.time()
    if a.workers <= 1:
        for p in payload:
            results.extend(run_group(p))
            done += sum(len(t["items"]) for t in p["bundles"])
            print("  %d/%d (%.1fs)" % (done, len(pids), time.time() - t1), flush=True)
    else:
        with ProcessPoolExecutor(max_workers=a.workers) as ex:
            for r in ex.map(run_group, payload):
                results.extend(r)
                done += len(r)
                print("  chunk done -> %d/%d (%.1fs)" % (done, len(pids), time.time() - t1),
                      flush=True)

    # texts with no stub / unresolved bundle are failures too, never skipped
    bypid = {r["pid"]: r for r in results}
    for pid in pids:
        if pid in bypid:
            continue
        m = uniq[pid]
        if pid in no_stub:
            reason = "no .raw stub found under out/assets"
        elif m["bundle"] in unresolved:
            reason = "bundle not found: " + m["bundle"]
        else:
            reason = "not attempted (internal scheduling gap)"
        bypid[pid] = {"pid": pid, "texture": m["texture"], "w": m["w"], "h": m["h"],
                      "fmt": m["fmt"], "ok": False, "error": reason}

    # Name why a failure is unfixable: Texture3D (.cube / volume noise) and
    # Texture2DArray cannot be represented as a single PNG at all.
    if len(results) < len(pids):
        pass
    for r in bypid.values():
        if r.get("ok") or "header unparsed" not in (r.get("error") or ""):
            continue
        try:
            import UnityPy
            sys.path[:0] = [os.path.join(ROOT, "pylibs"), os.path.join(ROOT, "work")]
            import mesh_probe as M2
            b = (uniq[r["pid"]].get("bundle") if r["pid"] in uniq else None)
            env = UnityPy.load(M2.bundle_path(b))
            o = next(o for o in env.objects if str(o.path_id) == str(r["pid"]))
            r["objectClass"] = o.type.name
            if o.type.name != "Texture2D":
                r["outOfPngScope"] = True
                r["error"] = ("%s (PNG cannot represent a %s)"
                              % (r["error"], o.type.name))
        except Exception:
            r["objectClass"] = "unknown"

    items = sorted(bypid.values(), key=lambda r: (not r["ok"], r["texture"].lower()))
    ok = [r for r in items if r.get("ok")]
    bad = [r for r in items if not r.get("ok")]
    reasons = collections.Counter(r["error"].split(":")[0] for r in bad)
    fmts = collections.Counter(r["fmt"] for r in items)
    roles = collections.Counter(classify(r["texture"]) for r in items)
    roles_ok = collections.Counter(classify(r["texture"]) for r in ok)
    transparent = [r for r in ok if r.get("alphaMax") == 0]
    constant = [r for r in ok if r.get("constant")]

    wall = time.time() - t0
    report = {
        "generated": time.strftime("%Y-%m-%d %H:%M:%S"),
        "missingPids": len(uniq),
        "attempted": len(items),
        "ok": len(ok),
        "failed": len(bad),
        "wallSeconds": round(wall, 1),
        "meanSecPerTexture": round(sum(r.get("sec", 0) for r in items) / max(1, len(items)), 3),
        "formats": {str(k): v for k, v in sorted(fmts.items())},
        "roles": dict(roles),
        "rolesOk": dict(roles_ok),
        "fullyTransparentAlpha": len(transparent),
        "constantTextures": len(constant),
        "failReasons": dict(reasons),
        "noStub": len(no_stub),
        "unresolvedBundles": len(unresolved),
        "items": items,
    }
    print("\nrecovered %d/%d failed %d in %.1fs (%.3fs/texture)"
          % (len(ok), len(items), len(bad), wall, report["meanSecPerTexture"]), flush=True)
    print("formats:", dict(fmts))
    print("roles:", dict(roles))
    print("alpha==0:", len(transparent), "constant rgb:", len(constant))
    for r in bad[:10]:
        print("  FAIL", r["texture"], r["pid"], "->", r["error"])
    os.makedirs(os.path.dirname(a.out), exist_ok=True)
    if not a.no_save:
        json.dump(report, open(a.out, "w", encoding="utf-8"), ensure_ascii=False)
        print("report ->", a.out)

    # slot attribution for the parent (which material slot each texture feeds)
    if not miss:
        return 0 if not bad else 1
    slot_map = collections.defaultdict(list)
    for m in miss:
        if m.get("recoverable"):
            slot_map[m["texture"]].append({"material": m["material"], "slot": m["slot"],
                                           "pid": m["pid"]})
    if not a.no_save:
        json.dump(slot_map, open(os.path.join(DATA, "recovered_slots.json"), "w",
                                 encoding="utf-8"), ensure_ascii=False, indent=1)
    return 0 if not bad else 1


if __name__ == "__main__":
    sys.exit(main())
