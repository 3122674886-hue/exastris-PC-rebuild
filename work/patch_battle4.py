import io

p = r"D:\Desktop\ExAstris\demo\app.js"
s = io.open(p, encoding="utf-8").read()

s = s.replace(
    "function playerAttack(skill) {\n  if (BATTLE.over || BATTLE.anim) return;",
    "function playerAttack(skill) {\n  if (BATTLE.over) return;\n  if (BATTLE.anim) { BATTLE.queue = skill; return; }",
)

s = s.replace(
    "    BATTLE.anim = null;\n    BATTLE.enemyAt = now + 2600 + Math.random() * 1400;",
    "    BATTLE.anim = null;\n    BATTLE.enemyAt = now + 2600 + Math.random() * 1400;\n"
    "    if (BATTLE.queue && !BATTLE.over) { const q = BATTLE.queue; BATTLE.queue = null; playerAttack(q); }",
)
s = s.replace("  php: 100, ehp: 100, over: false, anim: null, enemyAt: 0,",
              "  php: 100, ehp: 100, over: false, anim: null, enemyAt: 0, queue: null,")
io.open(p, "w", encoding="utf-8").write(s)

m = r"D:\Desktop\ExAstris\demo\main.js"
t = io.open(m, encoding="utf-8").read()
old = '''        await win.webContents.executeJavaScript("(() => { const b = document.querySelectorAll('.bskill'); if (b[0]) b[0].click(); })()");
        await new Promise((r) => setTimeout(r, 300));
        const st = await win.webContents.executeJavaScript("document.querySelector('#hpe').style.width");
        log("enemy hp after hit:", st);'''
new = '''        let st = "100%";
        for (let i = 0; i < 4 && st === "100%"; i++) {
          await win.webContents.executeJavaScript("(() => { const b = document.querySelectorAll('.bskill'); if (b[0]) b[0].click(); })()");
          await new Promise((r) => setTimeout(r, 900));
          st = await win.webContents.executeJavaScript("document.querySelector('#hpe').style.width");
        }
        await win.webContents.executeJavaScript("(() => { const b = document.querySelectorAll('.bskill'); if (b[1]) b[1].click(); })()");
        await new Promise((r) => setTimeout(r, 320));
        log("enemy hp after hit:", st);'''
assert old in t
t = t.replace(old, new, 1)
io.open(m, "w", encoding="utf-8").write(t)
print("queued attacks")
