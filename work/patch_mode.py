import io

p = r"D:\Desktop\ExAstris\demo\app.js"
s = io.open(p, encoding="utf-8").read()

if "mode: \"char\"" not in s:
    s = s.replace("const state = {", "const state = {\n  mode: \"char\",", 1)

s = s.replace('  $("#left").style.display = m === "dlg" ? "none" : "";\n', "")
s = s.replace('  $(".sec").textContent = m === "dlg" ? "剧情" : "技能";',
              '  const lbl = $("#rightlabel");\n  if (lbl) lbl.textContent = m === "dlg" ? "剧情" : "技能";')
io.open(p, "w", encoding="utf-8").write(s)

h = r"D:\Desktop\ExAstris\demo\index.html"
t = io.open(h, encoding="utf-8").read()
t = t.replace('<div class="sec">技能 <span id="skillcount" class="dim"></span></div>',
              '<div class="sec"><span id="rightlabel">技能</span> <span id="skillcount" class="dim"></span></div>')
io.open(h, "w", encoding="utf-8").write(t)
print("patched")
