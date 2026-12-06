import io

m = r"D:\Desktop\ExAstris\demo\main.js"
t = io.open(m, encoding="utf-8").read()

old = '''async function capture(win, tag) {
  try {
    const img = await win.webContents.capturePage();
    fs.writeFileSync(path.join(ROOT, "shot.png"), img.toPNG());
    log("shot written", tag);
  } catch (e) {
    log("shot failed", tag, e && e.message);
  }
  app.quit();
}'''

new = '''async function capture(win, tag) {
  try {
    win.webContents.invalidate();
    await new Promise((r) => setTimeout(r, 700));
    await win.webContents.capturePage();
    await new Promise((r) => setTimeout(r, 350));
    const img = await win.webContents.capturePage();
    fs.writeFileSync(path.join(ROOT, "shot.png"), img.toPNG());
    log("shot written", tag);
  } catch (e) {
    log("shot failed", tag, e && e.message);
  }
  app.quit();
}'''
assert old in t
t = t.replace(old, new, 1)
io.open(m, "w", encoding="utf-8").write(t)
print("capture warms up")
