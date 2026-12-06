import io
p = r"D:\Desktop\ExAstris\work\mdata.py"
s = io.open(p, encoding="utf-8").read()
old = '''        data, _a, sw = t
        if sw in (0x11, 0x12) and 0 <= data < self.n_types:
            return data
        return -1'''
new = '''        data, _a, sw = t
        if sw in (0x11, 0x12) and 0 <= data < self.n_types:
            return data
        if sw == 0x15:
            # generic instance: -> Il2CppGenericClass -> Il2CppType* -> typedef index
            o = self.v2o(data)
            if o is not None:
                tp, = struct.unpack_from("<Q", self.so, o)
                to = self.v2o(tp)
                if to is not None:
                    d2, _a2, sw2 = self.type_at(to)
                    if sw2 in (0x11, 0x12) and 0 <= d2 < self.n_types:
                        return d2
        return -1'''
assert old in s
s = s.replace(old, new)
io.open(p, "w", encoding="utf-8").write(s)
print("parent patched")
