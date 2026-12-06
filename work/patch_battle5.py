import io

m = r"D:\Desktop\ExAstris\demo\main.js"
t = io.open(m, encoding="utf-8").read()
start = t.index('      if (process.argv.includes("--battle")) {')
end = t.index('      if (process.argv.includes("--dlg")) {')
block = '''      if (process.argv.includes("--battle")) {
        await win.webContents.executeJavaScript("document.querySelector('#tab-battle').click();");
        await new Promise((r) => setTimeout(r, 7000));
        let tries = 0;
        let st = "100%";
        while (tries < 5 && st === "100%") {
          await win.webContents.executeJavaScript("(() => { const b = document.querySelectorAll('.bskill'); if (b[0]) b[0].click(); })()");
          await new Promise((r) => setTimeout(r, 1100));
          st = await win.webContents.executeJavaScript("document.querySelector('#hpe').style.width");
          tries += 1;
        }
        await win.webContents.executeJavaScript("(() => { const b = document.querySelectorAll('.bskill'); if (b[1]) b[1].click(); })()");
        await new Promise((r) => setTimeout(r, 620));
        const info = await win.webContents.executeJavaScript("(() => { const d = document.querySelectorAll('.dmg'); return document.querySelector('#hpe').style.width + '|' + d.length + '|' + (d[0] ? d[0].textContent + '@' + d[0].style.left + ',' + d[0].style.top : '-'); })()");
        log("battle info:", info, "tries", tries);
        win.webContents.invalidate();
        capture(win, "battle");
        return;
      }
'''
t = t[:start] + block + t[end:]
io.open(m, "w", encoding="utf-8").write(t)
print("patched capture")
