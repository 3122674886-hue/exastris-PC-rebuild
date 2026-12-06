import io

p = r"D:\Desktop\ExAstris\demo\app.js"
s = io.open(p, encoding="utf-8").read()

old = '$("#tab-char").onclick = () => setMode("char");\n$("#tab-dlg").onclick = () => setMode("dlg");'
new = ('$("#tab-char").onclick = () => setMode("char");\n'
       '$("#tab-dlg").onclick = () => setMode("dlg");\n'
       '$("#tab-battle").onclick = () => setMode("battle");\n'
       '$("#brestart").onclick = () => bReset();')
assert old in s, "tab handlers not found"
s = s.replace(old, new, 1)
io.open(p, "w", encoding="utf-8").write(s)

m = r"D:\Desktop\ExAstris\demo\main.js"
t = io.open(m, encoding="utf-8").read()
anchor = '      if (process.argv.includes("--dlg")) {'
inject = '''      if (process.argv.includes("--battle")) {
        await win.webContents.executeJavaScript("document.querySelector('#tab-battle').click();");
        await new Promise((r) => setTimeout(r, 7000));
        const n = await win.webContents.executeJavaScript("document.querySelectorAll('.bskill').length");
        log("battle skills:", n);
        await win.webContents.executeJavaScript("(() => { const b = document.querySelectorAll('.bskill'); if (b[0]) b[0].click(); })()");
        await new Promise((r) => setTimeout(r, 500));
        const st = await win.webContents.executeJavaScript("document.querySelector('#hpe').style.width");
        log("enemy hp after hit:", st);
        win.webContents.invalidate();
        capture(win, "battle");
        return;
      }
'''
assert anchor in t
t = t.replace(anchor, inject + anchor, 1)
io.open(m, "w", encoding="utf-8").write(t)
print("wired")
