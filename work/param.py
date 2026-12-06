import io
p = r"D:\Desktop\ExAstris\work\run_pseudo.ps1"
s = io.open(p, encoding="utf-8").read()
s = s.replace('$so = "$root\\native\\libil2cpp_patched.so"', '$so = $env:PSEUDO_SO')
s = s.replace('$outdir = "$root\\pseudo"', '$outdir = $env:PSEUDO_OUT')
io.open(p, "w", encoding="utf-8").write(s)
print("parameterized")
