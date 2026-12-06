import io
p = r"D:\Desktop\ExAstris\work\mdata.py"
s = io.open(p, encoding="utf-8").read()
s = s.replace('''    def parent(self, i):
        v = struct.unpack_from("<i", self.d, self.tdef(i) + 20)[0]
        return v if 0 <= v < self.n_types else -1''',
'''    def parent(self, i):
        """parentIndex is an Il2CppType index; resolve it to a typedef index."""
        v = struct.unpack_from("<i", self.d, self.tdef(i) + 16)[0]
        if v < 0 or v >= TYPES_COUNT:
            return -1
        t = self.type_of_index(v)
        if not t:
            return -1
        data, _a, sw = t
        if sw in (0x11, 0x12) and 0 <= data < self.n_types:
            return data
        return -1''')
io.open(p, "w", encoding="utf-8").write(s)
print("ok")
