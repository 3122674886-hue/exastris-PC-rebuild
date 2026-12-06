import io
p = r"D:\Desktop\ExAstris\work\scan_scripts.py"
s = io.open(p, encoding="utf-8").read()
s = s.replace('''def read_str(b, o):
    n, = struct.unpack_from("<i", b, o)''', '''def read_str(b, o):
    if o + 4 > len(b):
        return None, o
    n, = struct.unpack_from("<i", b, o)''')
io.open(p, "w", encoding="utf-8").write(s)
print("ok")
