import io

m = r"D:\Desktop\ExAstris\demo\main.js"
t = io.open(m, encoding="utf-8").read()
start = t.index('      if (process.argv.includes("--battle")) {')
end = t.index('      if (process.argv.includes("--dlg")) {')
block = '''      if (process.argv.includes("--battle")) {
        await win.webContents.executeJavaScript("document.querySelector('#tab-battle').click();");
        await new Promise((r) => setTimeout(r, 7000));
        await win.webContents.executeJavaScript("(() => { const b = document.querySelectorAll('.bskill'); if (b[0]) b[0].click(); })()");
        let found = 0;
        for (let i = 0; i < 30 && !found; i++) {
          await new Promise((r) => setTimeout(r, 90));
          found = await win.webContents.executeJavaScript("document.querySelectorAll('.dmg').length");
        }
        const info = await win.webContents.executeJavaScript("(() => { const d = document.querySelectorAll('.dmg'); return document.querySelector('#hpe').style.width + '|' + d.length + '|' + (d[0] ? d[0].textContent : '-'); })()");
        log("battle info:", info);
        win.webContents.invalidate();
        capture(win, "battle");
        return;
      }
'''
t = t[:start] + block + t[end:]
io.open(m, "w", encoding="utf-8").write(t)
print("patched poll capture")
