import io

p = r"D:\Desktop\ExAstris\demo\app.js"
s = io.open(p, encoding="utf-8").read()

s = s.replace('}, 420);', '}, 2200);')
s = s.replace('setTimeout(() => el.remove(), 1400);', 'setTimeout(() => el.remove(), 2900);')
if 'el.style.opacity = "1";' not in s:
    s = s.replace('  el.style.top = ((-v.y * 0.5 + 0.5) * rect.height) + "px";',
                  '  el.style.top = ((-v.y * 0.5 + 0.5) * rect.height) + "px";\n  el.style.opacity = "1";')
io.open(p, "w", encoding="utf-8").write(s)
print("popup lifetime 2.2s")
