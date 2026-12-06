import io
p = r"D:\Desktop\ExAstris\work\mdata.py"
s = io.open(p, encoding="utf-8").read()
old_prim = s[s.index("PRIM = {"):s.index("}", s.index("PRIM = {"))+1]
new_prim = '''PRIM = {
    0x02: "bool", 0x03: "char", 0x04: "sbyte", 0x05: "byte", 0x06: "short",
    0x07: "ushort", 0x08: "int", 0x09: "uint", 0x0A: "long", 0x0B: "ulong",
    0x0C: "float", 0x0D: "double", 0x0E: "string", 0x18: "IntPtr", 0x19: "UIntPtr",
    0x1C: "object",
}'''
s = s.replace(old_prim, new_prim)
s = s.replace('''        ff, fc = struct.unpack_from("<ii", self.d, b + 32)
        return ff, fc''',
'''        ff, = struct.unpack_from("<i", self.d, b + 32)
        fc, = struct.unpack_from("<H", self.d, b + 68)
        return ff, fc''')
io.open(p, "w", encoding="utf-8").write(s)
print("ok")
