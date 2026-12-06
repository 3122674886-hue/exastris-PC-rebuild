import io
p = r"D:\Desktop\ExAstris\work\sodecode.py"
s = io.open(p, encoding="utf-8").read()
s = s.replace('''        if sw in (0x11, 0x12):
            tname = self.m.name(data) if 0 <= data < self.m.n_types else "?"
            if tname in ("UnityEngine.Object",) or self.is_unity_object(data):
                return r.pptr()''','''        if sw in (0x11, 0x12):
            tname = self.m.name(data) if 0 <= data < self.m.n_types else "?"
            short = tname.split(".")[-1]
            if short in BUILTIN_STRUCTS:
                return self.decode_special(r, tname, tidx=data, depth=depth)
            if self.is_unity_object(data):
                return r.pptr()''')
s = s.replace('''class Decoder:''', '''BUILTIN_STRUCTS = {"Vector2", "Vector3", "Vector4", "Quaternion", "Color", "Rect", "Bounds",
                   "LayerMask", "AnimationCurve", "Vector2Int", "Vector3Int"}


class Decoder:''')
io.open(p, "w", encoding="utf-8").write(s)
print("ok")
