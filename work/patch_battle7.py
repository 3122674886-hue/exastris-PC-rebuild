import io

# 1) HTML: battle log strip
h = r"D:\Desktop\ExAstris\demo\index.html"
t = io.open(h, encoding="utf-8").read()
old = '        <div id="bresult" class="hidden"></div>'
new = '        <div id="blog"></div>\n        <div id="bresult" class="hidden"></div>'
assert old in t
t = t.replace(old, new, 1)
io.open(h, "w", encoding="utf-8").write(t)

# 2) CSS
c = r"D:\Desktop\ExAstris\demo\style.css"
s = io.open(c, encoding="utf-8").read()
s += """
#blog { position: absolute; left: 50%; top: 62px; transform: translateX(-50%); text-align: center;
  font-size: 12px; color: #93a0b1; line-height: 1.7; pointer-events: none; }
#blog b { color: #ffd479; font-weight: 600; }
#blog i { color: #ff9a8a; font-style: normal; }
"""
io.open(c, "w", encoding="utf-8").write(s)

# 3) app.js: write log lines + longer popup life
p = r"D:\Desktop\ExAstris\demo\app.js"
a = io.open(p, encoding="utf-8").read()
a = a.replace(
    "function bReset() {",
    """function blogAdd(html) {
  const box = $("#blog");
  if (!box) return;
  const row = document.createElement("div");
  row.innerHTML = html;
  box.appendChild(row);
  while (box.children.length > 3) box.removeChild(box.firstChild);
}

function bReset() {""",
)
a = a.replace(
    '  $("#bresult").classList.add("hidden");\n  dirty = true;',
    '  $("#bresult").classList.add("hidden");\n  const bl = $("#blog");\n  if (bl) bl.innerHTML = "";\n  dirty = true;',
)
a = a.replace(
    '    if (isP) BATTLE.ehp = Math.max(0, BATTLE.ehp - a.dmg);\n    else BATTLE.php = Math.max(0, BATTLE.php - a.dmg);',
    '    if (isP) BATTLE.ehp = Math.max(0, BATTLE.ehp - a.dmg);\n'
    '    else BATTLE.php = Math.max(0, BATTLE.php - a.dmg);\n'
    '    blogAdd(isP ? `薇 命中 BOSS　<b>-${a.dmg}</b>` : `BOSS 命中 薇　<i>-${a.dmg}</i>`);',
)
a = a.replace('setTimeout(() => { el.style.transform = "translateY(-46px)"; el.style.opacity = "0"; }, 30);',
              'setTimeout(() => { el.style.transform = "translateY(-46px)"; el.style.opacity = "0"; }, 420);')
a = a.replace('setTimeout(() => el.remove(), 900);', 'setTimeout(() => el.remove(), 1400);')
io.open(p, "w", encoding="utf-8").write(a)
print("battle log added")
