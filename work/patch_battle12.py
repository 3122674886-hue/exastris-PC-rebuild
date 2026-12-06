import io
m = r"D:\Desktop\ExAstris\demo\main.js"
t = io.open(m, encoding="utf-8").read()
t = t.replace('await win.webContents.executeJavaScript("window.BATTLE.enemyAt = 1e12;");',
              'await win.webContents.executeJavaScript("window.BATTLE.enemyAt = 1e12; window.BATTLE.anim = null; window.BATTLE.queue = null;");')
old = 'if (info !== "none") break;'
new = 'if (info !== "none" && !info.endsWith("|100%")) break;'
assert old in t
t = t.replace(old, new, 1)
io.open(m, "w", encoding="utf-8").write(t)
print("poll on hp change")
