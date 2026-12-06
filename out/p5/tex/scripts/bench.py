"""20-texture transcode benchmark: ASTC decode -> PNG -> BC7/BC5/BC4 encode.

Times are wall clock on this machine, single process.  Sizes are the real block
payloads (no mips for the per-image numbers; the report scales by the mip factor).
Also reports PSNR of the BC round-trip so the "BC7 replaces ASTC" claim is not blind.
"""
import io
import json
import math
import os
import struct
import sys
import time

ROOT = r"D:\harnessworking\exastris"
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
import texsrc  # noqa: E402
import texture2ddecoder  # noqa: E402
import etcpak  # noqa: E402
from PIL import Image  # noqa: E402

OUT = os.path.join(ROOT, "out", "p5", "tex", "data", "bench.json")

# (label, pid, expected role, target PC format)
SAMPLES = [
    ("T_Vehicle_001_NRM", 443284783943327088, "normal", "BC5"),
    ("T_C03_IceLand_001_01_NRM", 881367591737804930, "normal", "BC5"),
    ("T_AL_1001_NRM", -885844377897974891, "normal", "BC5"),
    ("T_C01_Gem_001_NRM", -2045029437908595867, "normal", "BC5"),
    ("T_Vehicle_001_DO", 6285407337908819338, "color", "BC7"),
    ("T_VIL_Box_003_DO", 1496783972804242866, "color", "BC7"),
    ("T_AL_1001_DO", -62922433771615813, "color", "BC7"),
    ("T_AL_1001_1_DO", 3321272937339218221, "color", "BC7"),
    ("T_C01_Gem_001_DO", -1444657402495031483, "color", "BC7"),
    ("T_C02_Grass_002_DO", 5138133574672372270, "color", "BC7"),
    ("T_C01_skyFin_Inv_D_UC_MAX", -5670657745703704792, "color", "BC7"),
    ("T_UI_Ipad_BG_001_NOMIP_DO", -5950088421579949858, "ui", "BC7"),
    ("T_UI_01_floor_D_UC", -4569210471494608089, "ui", "BC7"),
    ("T_C00_Sky_Mask", 2903024653431513895, "mask", "BC4"),
    ("T_AL_1001_Mask", -7139938843873896643, "mask", "BC4"),
    ("T_eye_Mask", 47829447386743561, "mask", "BC4"),
    ("T_fur_D", -4266313656073821774, "color", "BC7"),
    ("T_C02_Cloud_all_02_Mask_UC", -6699484596256704756, "vfx", "BC7"),
    ("T_C02_Cloud_all_01_Mask_UC", 5826201416344176494, "vfx", "BC7"),
    ("T_C01_B2_DecorativeWall_002_01_01_Mask", -3464419258889692276, "mask", "BC4"),
]

BCPP = {"BC7": 1.0, "BC5": 1.0, "BC4": 0.5, "BC3": 1.0, "BC1": 0.5}


def astc_blocks(w, h, bs):
    return ((w + bs - 1) // bs) * ((h + bs - 1) // bs)


def astc_size(w, h, fmt, mips=1):
    bs = {48: 4, 49: 5, 50: 6, 51: 8, 52: 10, 53: 12}[fmt]
    return sum(astc_blocks(max(1, w >> i), max(1, h >> i), bs) * 16 for i in range(max(1, mips)))


def psnr(a, b, channels=(0, 1, 2, 3)):
    """Per-channel PSNR over the channels the block format actually stores."""
    px = len(a) // 4
    step_px = max(1, px // 200000)
    se = n = 0
    for p in range(0, px, step_px):
        for c in channels:
            i = p * 4 + c
            d = a[i] - b[i]
            se += d * d
            n += 1
    mse = se / max(1, n)
    return 99.0 if mse <= 1e-9 else 10 * math.log10(255.0 * 255.0 / mse)


BC7Params = etcpak.BC7CompressBlockParams()
BC7Params.init_linear_weights()


def main():
    recs = []
    for label, pid, role, target in SAMPLES:
        t0 = time.perf_counter()
        img, hdr = texsrc.load(pid)
        t_load = time.perf_counter() - t0
        if img is None:
            recs.append({"label": label, "pid": pid, "error": "decode failed"})
            print("FAIL", label)
            continue
        w, h = img.size
        fmt, mips = hdr["fmt"], hdr["mips"]
        rgba = img.tobytes()
        # re-decode from the raw ASTC payload to time the decoder alone
        payload = texsrc.payload(texsrc.bundle_of(pid)[1], hdr)
        t0 = time.perf_counter()
        if fmt in texsrc.ASTC:
            bw, bh = texsrc.ASTC[fmt]
            dec = texture2ddecoder.decode_astc(payload, w, h, bw, bh)
            dec_img = Image.frombytes("RGBA", (w, h), dec, "raw", "BGRA")
        else:
            dec_img = img
        t_astc = time.perf_counter() - t0

        t0 = time.perf_counter()
        buf = io.BytesIO()
        img.save(buf, "PNG", compress_level=6)
        png_bytes = buf.getvalue()
        t_png_enc = time.perf_counter() - t0

        t0 = time.perf_counter()
        png_img = Image.open(io.BytesIO(png_bytes)).convert("RGBA")
        png_img.load()
        t_png_dec = time.perf_counter() - t0

        src = png_img.tobytes()
        t0 = time.perf_counter()
        if target == "BC7":
            enc = etcpak.compress_bc7(src, w, h, BC7Params)
            decb = etcpak.decompress_bc7(enc, w, h)
            chans = (0, 1, 2, 3)
        elif target == "BC5":
            enc = etcpak.compress_bc5(src, w, h)
            decb = etcpak.decompress_bc5(enc, w, h)
            chans = (0, 1)
        else:
            enc = etcpak.compress_bc4(src, w, h)
            decb = etcpak.decompress_bc4(enc, w, h)
            chans = (0,)
        t_bc = time.perf_counter() - t0
        q = psnr(src, decb, chans)
        assert len(enc) == int(w * h * (1 if target != "BC4" else 0.5)), (label, len(enc), w * h)

        rec = {
            "label": label, "pid": pid, "role": role, "target": target,
            "w": w, "h": h, "astc_fmt": fmt, "mips": mips,
            "astc_base": astc_size(w, h, fmt, 1), "astc_full": astc_size(w, h, fmt, mips),
            "rgba": w * h * 4,
            "bc_base": int(w * h * BCPP[target]),
            "bc_full": int(w * h * BCPP[target] * (4 / 3)),
            "t_load": t_load, "t_astc": t_astc,
            "t_png_enc": t_png_enc, "t_png_dec": t_png_dec, "t_bc": t_bc,
            "png_bytes": len(png_bytes), "bc_bytes": len(enc), "psnr": q,
        }
        recs.append(rec)
        print("%-42s %4dx%-4d ASTC%d %-3s astc=%6.1fKB bc=%7.1fKB  astc%.3fs png%.3fs bc%.3fs psnr%.1f"
              % (label, w, h, fmt, target, rec["astc_base"] / 1024, len(enc) / 1024,
                 t_astc, t_png_enc, t_bc, q))
    json.dump(recs, open(OUT, "w", encoding="utf-8"), ensure_ascii=False, indent=1)
    ok = [r for r in recs if "error" not in r]
    print("\n--- totals over %d ok samples ---" % len(ok))
    px = sum(r["w"] * r["h"] for r in ok)
    print("pixels %.2f M" % (px / 1e6))
    print("ASTC decode %.3fs -> %.1f Mpx/s" % (sum(r["t_astc"] for r in ok), px / 1e6 / sum(r["t_astc"] for r in ok)))
    print("BC encode    %.3fs -> %.1f Mpx/s" % (sum(r["t_bc"] for r in ok), px / 1e6 / sum(r["t_bc"] for r in ok)))


if __name__ == "__main__":
    main()
