"""Material -> texture reference audit: which referenced textures have no exported PNG.

A texture counts as exported when a PNG whose filename ends in `_<PathID>.png` exists
anywhere under out/assets (the exporter names files `<ObjectName>_<PathID>.png`).
For every miss we also record whether a `T_*_<PathID>.raw` header stub survived
(=> the payload is still reachable from the .resS and the texture is recoverable).
"""
import collections
import json
import os
import sqlite3
import sys

ROOT = r"D:\harnessworking\exastris"
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
import texsrc  # noqa: E402

SCAN = os.path.join(ROOT, "out", "p5", "tex", "data", "scan.json")
OUT_MD = os.path.join(ROOT, "out", "p5", "tex", "missing_textures.md")
OUT_JSON = os.path.join(ROOT, "out", "p5", "tex", "data", "missing.json")


def main():
    d = json.load(open(SCAN, encoding="utf-8"))
    png_pid = {}
    for rel, w, h, bd, ct, size in d["png"]:
        stem = os.path.splitext(os.path.basename(rel))[0]
        try:
            pid = int(stem.rsplit("_", 1)[1])
        except ValueError:
            continue
        png_pid[pid] = (rel, w, h, size)
    stub = {}
    for r in d["raw_tex"]:
        stem = os.path.splitext(os.path.basename(r["rel"]))[0]
        try:
            pid = int(stem.rsplit("_", 1)[1])
        except ValueError:
            continue
        stub[pid] = r

    con = sqlite3.connect(texsrc.DB, uri=True)
    names = {pid: p for pid, p in con.execute(
        "select path_id, asset_path from asset where class_name='Texture2D'")}
    bundles = {pid: b for pid, b in con.execute(
        "select path_id, bundle from asset where class_name='Texture2D'")}

    miss = []
    per_mat = collections.Counter()
    for m in d["materials"]:
        for prop, pid, fid in m["refs"]:
            if not pid or pid in png_pid:
                continue
            nm = names.get(pid)
            if nm:
                nm = os.path.splitext(os.path.basename(nm))[0]
            elif pid in stub:
                nm = stub[pid]["name"]
            else:
                nm = "PathID_%d" % pid
            s = stub.get(pid) or {}
            miss.append({"material": m["name"], "material_json": m["file"],
                         "dir": m["dir"], "slot": prop, "pid": pid,
                         "texture": nm, "fileid": fid,
                         "w": s.get("w"), "h": s.get("h"), "fmt": s.get("fmt"),
                         "mips": s.get("mips"),
                         "recoverable": pid in stub,
                         "bundle": bundles.get(pid)})
            per_mat[m["name"]] += 1

    # uniqueness is by (material asset, pid)
    uniq = {}
    for x in miss:
        uniq[(x["material"], x["pid"])] = x
    miss = sorted(uniq.values(), key=lambda x: (x["material"], x["slot"]))
    json.dump(miss, open(OUT_JSON, "w", encoding="utf-8"), ensure_ascii=False, indent=0)

    def fmt_name(f):
        return {48: "ASTC 4x4", 49: "ASTC 5x5", 50: "ASTC 6x6", 51: "ASTC 8x8",
                63: "ETC2 RGBA1", 17: "RGBAHalf", 3: "RGB24", 4: "RGBA32"}.get(f, "fmt%s" % f)

    tex_uniq = {x["pid"]: x for x in miss}
    rec = sum(1 for x in tex_uniq.values() if x["recoverable"])
    lines = []
    lines.append("# 材质引用但未导出 PNG 的贴图清单\n")
    lines.append("> 由 `out/p5/tex/scripts/make_missing.py` 生成，数据源：`out/assets/**/*.mat/*.json` 的 "
                 "`m_TexEnvs` + `out/p5/tex/data/scan.json`（11,370 张 PNG 的 PathID 索引）。\n")
    lines.append("## 结论\n")
    lines.append("| 指标 | 数值 |")
    lines.append("| --- | --- |")
    lines.append("| 材质 JSON 总数 | %d |" % len(d["materials"]))
    lines.append("| 贴图槽引用总数（PathID≠0） | %d |" % sum(len(m["refs"]) for m in d["materials"]))
    lines.append("| 缺 PNG 的引用（材质×槽位） | %d |" % len(miss))
    lines.append("| 涉及的材质数 | %d |" % len({x["material"] for x in miss}))
    lines.append("| 涉及的去重贴图数（PathID） | %d |" % len(tex_uniq))
    lines.append("| 其中留有 `.raw` 头、可从 `.resS` 恢复 | %d |" % rec)
    lines.append("| 真正无任何导出物的 | %d |" % (len(tex_uniq) - rec))
    lines.append("")
    by_slot = collections.Counter(x["slot"] for x in miss)
    lines.append("## 按贴图槽位\n")
    lines.append("| 槽位 | 缺失引用数 | 说明 |")
    lines.append("| --- | --- | --- |")
    slot_note = {"_NormalTex": "法线", "_DT_Normal": "法线", "_Layer_Normal": "法线",
                 "_BaseNormalTex": "法线", "_Control": "地形混合控制图", "_Splat1": "地形层",
                 "_Splat2": "地形层", "_Splat3": "地形层", "_MaskTex": "遮罩"}
    for s, n in by_slot.most_common(12):
        lines.append("| `%s` | %d | %s |" % (s, n, slot_note.get(s, "")))
    lines.append("")
    lines.append("## 按格式（有 `.raw` 头的 %d 张）\n" % rec)
    lines.append("| 原格式 | 张数 |")
    lines.append("| --- | --- |")
    for f, n in collections.Counter(x["fmt"] for x in tex_uniq.values() if x["recoverable"]).most_common():
        lines.append("| %s | %d |" % (fmt_name(f), n))
    lines.append("")
    lines.append("## 材质 → 缺失贴图\n")
    lines.append("`可恢复` = 同一 PathID 的 `.raw` 头还在（宽高/格式/mip 已知，像素在 `.resS` 里），"
                 "只是批量导出时 `Texture2D.image` 没解出来。\n")
    lines.append("| 材质 | 槽位 | 缺失贴图 | 尺寸 | 原格式 | 可恢复 |")
    lines.append("| --- | --- | --- | --- | --- | --- |")
    for x in miss:
        size = "%dx%d" % (x["w"], x["h"]) if x["w"] else "—"
        fmt = fmt_name(x["fmt"]) if x["fmt"] else "—"
        lines.append("| %s | `%s` | %s | %s | %s | %s |" % (
            x["material"], x["slot"], x["texture"], size, fmt,
            "是" if x["recoverable"] else "**否**"))
    open(OUT_MD, "w", encoding="utf-8").write("\n".join(lines) + "\n")
    print("rows", len(miss), "materials", len({x['material'] for x in miss}),
          "unique tex", len(tex_uniq), "recoverable", rec)


if __name__ == "__main__":
    main()
