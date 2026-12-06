import io
p = r"D:\Desktop\ExAstris\work\sodecode.py"
s = io.open(p, encoding="utf-8").read()
s = s.replace('"short": ("i16", 2),', '"short": ("i16", 2),\n    "char": ("u16", 2),')
s = s.replace('''        if sw == 0x0F:  # PTR''', '''        if sw in (0x18, 0x19):  # IntPtr / UIntPtr
            return r.i64()
        if sw == 0x0F:  # PTR''')
s = s.replace('''        if sw == 0x15:
            return self.decode_generic(r, data, depth)''', '''        if sw in (0x18, 0x19):
            return r.i64()
        if sw == 0x15:
            return self.decode_generic(r, data, depth)''')
io.open(p, "w", encoding="utf-8").write(s)
print("ok")
