import io
p = r"D:\Desktop\ExAstris\demo\app.js"
s = io.open(p, encoding="utf-8").read()
old = '      const who = node.sp ? `#${node.sp}` : (node.type || "").replace(/Node$/, "");'
new = '''      let who = node.sp ? `#${node.sp}` : "";
      if (!who) {
        const t = node.type || "";
        who = t.startsWith("Localization") ? "旁白" : t.replace(/Node$/, "");
      }'''
assert old in s
s = s.replace(old, new)
io.open(p, "w", encoding="utf-8").write(s)
print("ok")
