import io

p = r"D:\Desktop\ExAstris\demo\app.js"
s = io.open(p, encoding="utf-8").read()

old = '''  canvas.parentElement.appendChild(el);
  setTimeout(() => { el.style.transform = "translateY(-46px)"; el.style.opacity = "0"; }, 2200);
  setTimeout(() => el.remove(), 2900);
}'''
new = '''  if (!window.__pops) window.__pops = [];
  window.__pops.forEach((n) => n.remove());
  window.__pops = [el];
  canvas.parentElement.appendChild(el);
  requestAnimationFrame(() => {
    el.style.transform = "translateY(-40px)";
  });
}'''
assert old in s
s = s.replace(old, new, 1)
io.open(p, "w", encoding="utf-8").write(s)
print("persistent popup")
