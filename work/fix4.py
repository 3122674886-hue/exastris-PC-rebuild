import io
p = r"D:\Desktop\ExAstris\work\sodecode.py"
s = io.open(p, encoding="utf-8").read()
s = s.replace('''    def decode_value(self, r: Reader, fti, depth, fname=""):
        data, attrs, sw = self.type_of_field(fti)
        if sw == 0x0E:  # string''',
'''    PRIM_SW = {
        0x02: "bool", 0x03: "char", 0x04: "sbyte", 0x05: "byte", 0x06: "short",
        0x07: "ushort", 0x08: "int", 0x09: "uint", 0x0A: "long", 0x0B: "ulong",
        0x0C: "float", 0x0D: "double", 0x16: "IntPtr", 0x17: "UIntPtr",
    }

    def decode_value(self, r: Reader, fti, depth, fname=""):
        data, attrs, sw = self.type_of_field(fti)
        prim = self.PRIM_SW.get(sw)
        if prim:
            return getattr(r, PRIMS[prim][0])()
        if sw == 0x0E:  # string''')
io.open(p, "w", encoding="utf-8").write(s)
print("ok")
