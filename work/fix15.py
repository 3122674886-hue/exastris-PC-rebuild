import io
p = r"D:\Desktop\ExAstris\work\sodecode.py"
s = io.open(p, encoding="utf-8").read()
old = '''        if sw in (0x11, 0x12):
            if 0 <= d < self.m.n_types and self.is_delegate(d):
                return False'''
new = '''        if sw in (0x11, 0x12):
            if 0 <= d < self.m.n_types:
                tn = self.m.name(d)
                if self.is_delegate(d):
                    return False
                if tn in ("System.Type", "System.Reflection.MemberInfo", "System.Reflection.MethodInfo",
                          "System.Reflection.FieldInfo", "System.Reflection.PropertyInfo"):
                    return False'''
assert old in s
s = s.replace(old, new)
io.open(p, "w", encoding="utf-8").write(s)
print("ok")
