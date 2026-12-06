import io, re

p = r"D:\Desktop\ExAstris\demo\main.js"
s = io.open(p, encoding="utf-8").read()

anchor = '      const res = await win.webContents.executeJavaScript('
assert anchor in s

inject = '''      if (process.argv.includes("--dlg")) {
        await win.webContents.executeJavaScript("document.querySelector('#tab-dlg').click();");
        await new Promise((r) => setTimeout(r, 1200));
        const dlg = await win.webContents.executeJavaScript("(() => { const r = document.querySelectorAll('.srow'); if (r[0]) r[0].click(); return r.length; })()");
        log("dlg rows:", dlg);
        await new Promise((r) => setTimeout(r, 2500));
        const st = await win.webContents.executeJavaScript("document.querySelector('#dlgname').textContent + '|' + document.querySelectorAll('.dline').length");
        log("dlg state:", st);
        win.webContents.invalidate();
        capture(win, "dialogue");
        return;
      }
'''

s = s.replace(anchor, inject + anchor, 1)
io.open(p, "w", encoding="utf-8").write(s)
print("patched main.js")
