import io

m = r"D:\Desktop\ExAstris\demo\main.js"
t = io.open(m, encoding="utf-8").read()
old = '        log("battle info:", info);'
new = ('        log("battle info:", info);\n'
       '        await win.webContents.executeJavaScript("document.querySelectorAll(\'.dmg\').forEach((e) => { e.style.opacity = \'1\'; e.style.transform = \'none\'; });");')
assert old in t
t = t.replace(old, new, 1)
io.open(m, "w", encoding="utf-8").write(t)
print("force visible before capture")
