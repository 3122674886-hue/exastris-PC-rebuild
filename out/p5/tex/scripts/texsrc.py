"""Locate + decode a Texture2D straight from the original AssetBundle.

Needed because the bulk exporter called `Texture2D.image`, which silently fails for
the streamed / non-4-aligned-name textures (normals, splat control maps, terrain
masks).  The .raw stubs left behind by work/export.py still carry the full header
(width/height/format/mip count) and the m_StreamData pointer, so the payload can be
pulled from the .resS and decoded by hand, exactly like work/tex_export2.py.
"""
import os
import sqlite3
import struct
import sys

ROOT = r"D:\harnessworking\exastris"
for p in (os.path.join(ROOT, "pylibs"), os.path.join(ROOT, "work")):
    if p not in sys.path:
        sys.path.insert(0, p)

DB = "file:" + os.path.join(ROOT, "out", "p2", "exastris.sqlite") + "?mode=ro"

ASTC = {48: (4, 4), 49: (5, 5), 50: (6, 6), 51: (8, 8), 52: (10, 10), 53: (12, 12)}
SIMPLE = {10: "bc1", 12: "bc3", 4: "bc1", 5: "bc2", 45: "bc7", 63: "etc2a8"}


def db():
    return sqlite3.connect(DB, uri=True)


def bundle_of(pid):
    con = db()
    r = con.execute("select asset_path, bundle from asset where path_id=?", (pid,)).fetchone()
    con.close()
    return r


def name_of(pid):
    r = bundle_of(pid)
    return r[0] if r else None


def header_from_stub(raw):
    """Same layout as work/tex_export2.py manual_texture(), but tolerant."""
    if len(raw) < 44:
        return None
    namelen = struct.unpack_from("<i", raw, 0)[0]
    if not (0 < namelen < 300) or 4 + namelen > len(raw):
        return None
    base = ((4 + namelen + 3) // 4) * 4 + 8
    if base + 24 > len(raw):
        return None
    w, h, complete, stripped, fmt, mips = struct.unpack_from("<iiiiii", raw, base)
    if not (0 < w <= 16384 and 0 < h <= 16384):
        return None
    out = {"name": raw[4:4 + namelen].decode("utf-8", "replace"),
           "w": w, "h": h, "fmt": fmt, "mips": mips, "complete": complete}
    # stream pointer: i64 offset, u32 size, i32 len, then the path string
    i = raw.find(b"archive:/")
    if i > 24:
        out["stream"] = {"offset": struct.unpack_from("<Q", raw, i - 16)[0],
                         "size": struct.unpack_from("<I", raw, i - 8)[0],
                         "path": raw[i:raw.find(b"\x00", i)].decode("utf-8", "replace")}
    return out


_RES = {}


def res_bytes(bundle):
    """Whole .resS blob that belongs to `bundle` (cached, max 6 entries)."""
    import UnityPy
    import mesh_export4 as E
    if bundle in _RES:
        return _RES[bundle]
    path = E.M.bundle_path(bundle)
    data = None
    if path:
        try:
            data = E.res_bytes(UnityPy.load(path))
        except Exception:
            data = None
    _RES[bundle] = data
    if len(_RES) > 6:
        _RES.pop(next(iter(_RES)))
    return data


def payload(bundle, hdr):
    sd = hdr.get("stream")
    if not sd or not sd.get("size", 0):
        return None
    res = res_bytes(bundle)
    if not res:
        return None
    off, size = int(sd["offset"]), int(sd["size"])
    return res[off:off + size]


def load(pid, bundle=None):
    """-> (PIL.Image, header dict) or (None, header)"""
    import texture2ddecoder
    from PIL import Image
    if bundle is None:
        r = bundle_of(pid)
        if not r:
            return None, None
        _, bundle = r
    # prefer the exported .raw stub (has the stream pointer even when decoding failed)
    stub = stub_path(pid)
    hdr = header_from_stub(open(stub, "rb").read()) if stub else None
    if hdr is None:
        import UnityPy
        import mesh_export4 as E
        env = UnityPy.load(E.M.bundle_path(bundle))
        for o in env.objects:
            if o.class_id == 28 and str(o.path_id) == str(pid):
                hdr = header_from_stub(o.get_raw_data())
                break
    if hdr is None:
        return None, None
    data = payload(bundle, hdr)
    if not data:
        return None, hdr
    w, h, fmt = hdr["w"], hdr["h"], hdr["fmt"]
    if fmt in ASTC:
        bw, bh = ASTC[fmt]
        raw = texture2ddecoder.decode_astc(data, w, h, bw, bh)
        return Image.frombytes("RGBA", (w, h), raw, "raw", "BGRA"), hdr
    if fmt in SIMPLE:
        call = getattr(texture2ddecoder, "decode_" + SIMPLE[fmt])
        raw = call(data, w, h)
        return Image.frombytes("RGBA", (w, h), raw, "raw", "BGRA"), hdr
    return None, hdr


def stub_path(pid):
    """Find T_*_<pid>.raw anywhere under out/assets (index built lazily)."""
    global _STUB
    try:
        _STUB
    except NameError:
        _STUB = None
    if _STUB is None:
        _STUB = {}
        base = os.path.join(ROOT, "out", "assets")
        for dp, dn, fn in os.walk(base):
            for f in fn:
                if f.startswith("T_") and f.endswith(".raw"):
                    try:
                        _STUB[int(os.path.splitext(f)[0].rsplit("_", 1)[1])] = os.path.join(dp, f)
                    except ValueError:
                        pass
    return _STUB.get(pid)


if __name__ == "__main__":
    for pid in (5515600248590270816, 193261465206702060):
        img, hdr = load(pid)
        print(pid, name_of(pid), hdr and (hdr["w"], hdr["h"], hdr["fmt"]),
              img and img.size, img and img.getpixel((0, 0)))
