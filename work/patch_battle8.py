import io

m = r"D:\Desktop\ExAstris\demo\main.js"
t = io.open(m, encoding="utf-8").read()
old = '        const info = await win.webContents.executeJavaScript("(() => { const d = document.querySelectorAll(\'.dmg\'); return document.querySelector(\'#hpe\').style.width + \'|\' + d.length + \'|\' + (d[0] ? d[0].textContent : \'-\'); })()");'
new = ('        const info = await win.webContents.executeJavaScript("(() => {'
       ' const d = document.querySelectorAll(\'.dmg\');'
       ' if (!d[0]) return \'none\';'
       ' const cs = getComputedStyle(d[0]); const r = d[0].getBoundingClientRect();'
       ' return [d[0].textContent, cs.left, cs.top, cs.opacity, cs.color, cs.zIndex, Math.round(r.x), Math.round(r.y), Math.round(r.width), Math.round(r.height), d[0].parentElement.id].join(\' | \');'
       ' })()");')
assert old in t, "anchor missing"
t = t.replace(old, new, 1)
io.open(m, "w", encoding="utf-8").write(t)
print("diag patched")
