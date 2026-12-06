p = r"D:\Desktop\ExAstris\work\typeres.py"
t = open(p, encoding="utf-8").read()
old = '''            return base + "<" + ", ".join(args) + ">" if args else base'''
new = '''            base = base.split("`")[0]
            return base + "<" + ", ".join(args) + ">" if args else base'''
assert old in t
open(p, "w", encoding="utf-8").write(t.replace(old, new))
print("patched arity")
