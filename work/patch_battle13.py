import io

m = r"D:\Desktop\ExAstris\demo\main.js"
t = io.open(m, encoding="utf-8").read()

old = '''        await win.webContents.executeJavaScript("document.querySelectorAll('.dmg').forEach((e) => { e.style.opacity = '1'; e.style.transform = 'none'; });");
        log("battle info:", info);
        win.webContents.invalidate();
        capture(win, "battle");
        return;'''
new = '''        await win.webContents.executeJavaScript("document.querySelectorAll('.dmg').forEach((e) => { e.style.opacity = '1'; e.style.transform = 'none'; });");
        log("battle info:", info);
        if (process.argv.includes("--keep")) {
          log("staying open for external screenshot");
          return;
        }
        win.webContents.invalidate();
        capture(win, "battle");
        return;'''
assert old in t
t = t.replace(old, new, 1)
io.open(m, "w", encoding="utf-8").write(t)
print("keep mode added")
