import io

p = r"D:\Desktop\ExAstris\work\sodecode.py"
s = io.open(p, encoding="utf-8").read()

old = '''    def decode_value(self, r: Reader, fti, depth, fname=""):
        data, attrs, sw = self.type_of_field(fti)'''
new = '''    SKIP_TYPES = {"NodePort"}

    def decode_value(self, r: Reader, fti, depth, fname=""):
        data, attrs, sw = self.type_of_field(fti)
        if sw in (0x11, 0x12) and 0 <= data < self.m.n_types:
            if self.m.name(data).split(".")[-1] in self.SKIP_TYPES:
                return None'''
assert old in s
s = s.replace(old, new, 1)
io.open(p, "w", encoding="utf-8").write(s)
print("patched skip NodePort")
