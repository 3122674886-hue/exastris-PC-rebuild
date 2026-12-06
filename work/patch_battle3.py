import io

p = r"D:\Desktop\ExAstris\demo\app.js"
s = io.open(p, encoding="utf-8").read()

s = s.replace("  BATTLE.p.rotation.y = 0.5;", "  BATTLE.p.rotation.y = -1.15;")
s = s.replace("  BATTLE.e.rotation.y = -0.5;", "  BATTLE.e.rotation.y = 1.15;")

# tighter prop filter inside buildCharGroup
s = s.replace("    const lim = med(dists) * 2.4 + 0.15;", "    const lim = med(dists) * 1.9 + 0.12;")
io.open(p, "w", encoding="utf-8").write(s)

c = r"D:\Desktop\ExAstris\demo\style.css"
t = io.open(c, encoding="utf-8").read()
t = t.replace(".dmg { position: absolute;", ".dmg { position: absolute; z-index: 6;")
io.open(c, "w", encoding="utf-8").write(t)

m = r"D:\Desktop\ExAstris\demo\main.js"
u = io.open(m, encoding="utf-8").read()
u = u.replace('await new Promise((r) => setTimeout(r, 500));\n        const st = await win.webContents.executeJavaScript("document.querySelector(\'#hpe\').style.width");',
              'await new Promise((r) => setTimeout(r, 300));\n        const st = await win.webContents.executeJavaScript("document.querySelector(\'#hpe\').style.width");')
io.open(m, "w", encoding="utf-8").write(u)
print("tuned")
