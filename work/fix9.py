import io
p = r"D:\Desktop\ExAstris\work\sodecode.py"
s = io.open(p, encoding="utf-8").read()
old = s[s.index('        if short == "AnimationCurve":'):s.index('        if short in ("Vector2Int", "Vector3Int"):')]
new = '''        if short == "AnimationCurve":
            n = r.i32()
            keys = []
            for _ in range(max(0, min(n, 10000))):
                t, v, i1, o1 = r.f32(), r.f32(), r.f32(), r.f32()
                a, b, c = r.i32(), r.i32(), r.i32()
                keys.append({"t": t, "v": v, "in": i1, "out": o1, "a": a, "b": b, "c": c})
            return {"keys": keys, "pre": r.i32(), "post": r.i32(), "rot": r.i32()}
'''
s = s.replace(old, new)
io.open(p, "w", encoding="utf-8").write(s)
print("curve patched")
