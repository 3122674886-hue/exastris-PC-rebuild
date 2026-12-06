import io

p = r"D:\Desktop\ExAstris\demo\app.js"
s = io.open(p, encoding="utf-8").read()
if "window.BATTLE = BATTLE;" not in s:
    s = s.replace("function blogAdd(html) {", "window.BATTLE = BATTLE;\n\nfunction blogAdd(html) {", 1)
io.open(p, "w", encoding="utf-8").write(s)

m = r"D:\Desktop\ExAstris\demo\main.js"
t = io.open(m, encoding="utf-8").read()
start = t.index('      if (process.argv.includes("--battle")) {')
end = t.index('      if (process.argv.includes("--dlg")) {')
block = '''      if (process.argv.includes("--battle")) {
        await win.webContents.executeJavaScript("document.querySelector('#tab-battle').click();");
        await new Promise((r) => setTimeout(r, 7000));
        await win.webContents.executeJavaScript("window.BATTLE.enemyAt = 1e12;");
        await win.webContents.executeJavaScript("(() => { const b = document.querySelectorAll('.bskill'); if (b[0]) b[0].click(); })()");
        let info = "none";
        for (let i = 0; i < 25; i++) {
          await new Promise((r) => setTimeout(r, 100));
          info = await win.webContents.executeJavaScript("(() => { const d = [...document.querySelectorAll('.dmg')].filter((e) => e.textContent.startsWith('-')); const e = d[d.length - 1]; return e ? e.textContent + '|' + Math.round(e.getBoundingClientRect().x) + ',' + Math.round(e.getBoundingClientRect().y) + '|' + document.querySelector('#hpe').style.width : 'none'; })()");
          if (info !== "none") break;
        }
        await win.webContents.executeJavaScript("document.querySelectorAll('.dmg').forEach((e) => { e.style.opacity = '1'; e.style.transform = 'none'; });");
        log("battle info:", info);
        win.webContents.invalidate();
        capture(win, "battle");
        return;
      }
'''
t = t[:start] + block + t[end:]
io.open(m, "w", encoding="utf-8").write(t)
print("capture refined")
