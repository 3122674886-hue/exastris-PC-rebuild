import io
p = r"D:\Desktop\ExAstris\work\build_demo.py"
s = io.open(p, encoding="utf-8").read()
old = '''        meshes = sorted(by_obj[c], key=lambda p: -os.path.getsize(p))[:3]
        texs = sorted(by_png[c], key=lambda p: -os.path.getsize(p))[:4]
        mlist = []
        for i, p in enumerate(meshes):
            dst = os.path.join(out, "mesh%d.obj" % i)
            shutil.copyfile(p, dst)
            mlist.append("chars/%s/mesh%d.obj" % (c, i))
        tlist = []
        for i, p in enumerate(texs):
            dst = os.path.join(out, "tex%d.png" % i)
            shutil.copyfile(p, dst)
            tlist.append("chars/%s/tex%d.png" % (c, i))
        chars.append({"id": c, "meshes": mlist, "textures": tlist,
                      "objBytes": sum(os.path.getsize(p) for p in meshes)})'''
new = '''        meshes = sorted(by_obj[c], key=lambda p: -os.path.getsize(p))[:3]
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
                      "objBytes": sum(os.path.getsize(p) for p in meshes)})'''
assert old in s
s = s.replace(old, new)
s = s.replace('''    print("chars", len(chars), "skills", len(skills))
    for c in chars:
        print("  ", c["id"], len(c["meshes"]), "meshes", len(c["textures"]), "tex", c["objBytes"] // 1024, "KB")''',
'''    print("chars", len(chars), "skills", len(skills))
    for c in chars:
        print("  ", c["id"], len(c["meshes"]), "meshes", len(c["textures"]), "tex", c["objBytes"] // 1024, "KB")''')
io.open(p, "w", encoding="utf-8").write(s)
print("builder patched")
