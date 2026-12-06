import io
p = r"D:\Desktop\ExAstris\work\build_demo.py"
s = io.open(p, encoding="utf-8").read()
s = s.replace('        meshes = sorted(by_obj[c], key=lambda p: -os.path.getsize(p))[:3]',
              '        meshes = [p for p in sorted(by_obj[c], key=lambda p: -os.path.getsize(p))\n                  if os.path.getsize(p) > 4096][:24]')
io.open(p, "w", encoding="utf-8").write(s)
print("ok")
