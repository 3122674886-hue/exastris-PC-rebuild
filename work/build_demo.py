"""Assemble the standalone demo dataset (characters, skills, three.js)."""
import os, glob, json, shutil, collections

ROOT = r"D:\Desktop\ExAstris"
ASSETS = os.path.join(ROOT, r"out\assets")
DEMO = os.path.join(ROOT, r"demo")
DATA = os.path.join(DEMO, r"data")
CHARS = ["hero_01", "hero_02", "hero_04", "hero_05", "hime", "boss_1004", "boss_1008"]


def main():
    os.makedirs(os.path.join(DATA, "chars"), exist_ok=True)
    objs = glob.glob(ASSETS + r"\**\*.obj", recursive=True)
    pngs = glob.glob(ASSETS + r"\**\*.png", recursive=True)

    def char_of(p):
        parts = p.split(os.sep)
        if "characters" in parts:
            return parts[parts.index("characters") + 1]
        return None

    by_obj = collections.defaultdict(list)
    by_png = collections.defaultdict(list)
    for p in objs:
        c = char_of(p)
        if c:
            by_obj[c].append(p)
    for p in pngs:
        c = char_of(p)
        if c:
            by_png[c].append(p)

    chars = []
    for c in CHARS:
        if c not in by_obj:
            continue
        out = os.path.join(DATA, "chars", c)
        os.makedirs(out, exist_ok=True)
        meshes = [p for p in sorted(by_obj[c], key=lambda p: -os.path.getsize(p))
                  if os.path.getsize(p) > 4096][:24]
        diff = [p for p in by_png[c]
                if ("_DO_" in os.path.basename(p) or "_DO" in os.path.basename(p)
                    or "_D_" in os.path.basename(p) or "Albedo" in p)
                and "Mask" not in os.path.basename(p) and os.path.getsize(p) > 2048]
        if not diff:
            diff = sorted([p for p in by_png[c] if os.path.getsize(p) > 2048],
                          key=lambda p: -os.path.getsize(p))[:4]
        diff = sorted(diff, key=lambda p: -os.path.getsize(p))

        def toks(s):
            s = os.path.basename(s).lower().replace(".png", "").replace(".obj", "")
            return set(t for t in s.replace("-", "_").split("_") if t)

        mlist = []
        for i, p in enumerate(meshes):
            mt = toks(p) - {"t", "mod", "ms", "p", "prefab", "mesh", "fbx"}
            best, score = None, -1
            for t in diff:
                sc = len(mt & toks(t))
                if sc > score:
                    best, score = t, sc
            dst = os.path.join(out, "mesh%d.obj" % i)
            shutil.copyfile(p, dst)
            texrel = None
            if best:
                texrel = "chars/%s/tex%d.png" % (c, i)
                shutil.copyfile(best, os.path.join(out, "tex%d.png" % i))
            mlist.append({"obj": "chars/%s/mesh%d.obj" % (c, i), "tex": texrel})
        tlist = [m["tex"] for m in mlist if m["tex"]]
        chars.append({"id": c, "meshes": mlist, "textures": tlist,
                      "objBytes": sum(os.path.getsize(p) for p in meshes)})

    # skills
    skills = []
    for p in sorted(glob.glob(os.path.join(ROOT, r"out\gamedata\skill\*.json"))):
        try:
            d = json.load(open(p, encoding="utf-8"))
        except Exception:
            continue
        groups = []
        for g in (d.get("trackGroupList") or [])[:12]:
            groups.append({"name": g.get("name", ""), "frames": g.get("totalFrame", 0),
                           "tracks": len(g.get("trackDataList") or [])})
        refs = d.get("references") or {}
        skills.append({"id": str(d.get("id", "")), "groups": groups,
                       "refs": max(0, len(refs) - 1),
                       "frames": max([g["frames"] for g in groups] or [0])})
    skills.sort(key=lambda s: -s["frames"])

    json.dump({"characters": chars, "skills": skills[:300]},
              open(os.path.join(DATA, "index.json"), "w", encoding="utf-8"), ensure_ascii=False)
    vend = os.path.join(DEMO, r"vendor")
    os.makedirs(vend, exist_ok=True)
    for src, dst in [(r"out\viewer\vendor\three.module.js", "three.module.js"),
                     (r"out\viewer\vendor\three.core.js", "three.core.js"),
                     (r"out\viewer\vendor\addons\controls\OrbitControls.js", "OrbitControls.js")]:
        s = os.path.join(ROOT, src)
        if os.path.exists(s):
            shutil.copyfile(s, os.path.join(vend, dst))
    print("chars", len(chars), "skills", len(skills))
    for c in chars:
        print("  ", c["id"], len(c["meshes"]), "meshes", len(c["textures"]), "tex", c["objBytes"] // 1024, "KB")


if __name__ == "__main__":
    main()
