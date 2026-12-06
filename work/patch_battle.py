import io

p = r"D:\Desktop\ExAstris\demo\app.js"
s = io.open(p, encoding="utf-8").read()

battle_js = r'''
/* ------------------------------------------------------------------ battle */
const BATTLE = {
  group: null, p: null, e: null, ring: null, ringT: 0,
  php: 100, ehp: 100, over: false, anim: null, enemyAt: 0,
};

function bReset() {
  BATTLE.php = 100;
  BATTLE.ehp = 100;
  BATTLE.over = false;
  BATTLE.anim = null;
  BATTLE.ringT = 0;
  BATTLE.enemyAt = performance.now() + 3200;
  if (BATTLE.ring) BATTLE.ring.material.opacity = 0;
  barSet("#hpp", 100);
  barSet("#hpe", 100);
  $("#bresult").classList.add("hidden");
  dirty = true;
}

function barSet(sel, pct) {
  const el = $(sel);
  if (!el) return;
  el.style.width = Math.max(0, Math.min(100, pct)) + "%";
  el.classList.toggle("low", pct <= 25);
}

async function enterBattle() {
  state.model.visible = false;
  spin = false;
  $("#timeline").style.display = "none";
  $("#hud").style.display = "none";
  $("#battle").classList.remove("hidden");
  if (!BATTLE.group) {
    BATTLE.group = new THREE.Group();
    scene.add(BATTLE.group);
  }
  while (BATTLE.group.children.length) {
    BATTLE.group.remove(BATTLE.group.children[0]);
  }
  const pc = state.data.characters.find((c) => c.id === "hero_01") || state.data.characters[0];
  const ec = state.data.characters.find((c) => c.id === "boss_1004")
    || state.data.characters.find((c) => c.id.startsWith("boss"))
    || state.data.characters[1];
  BATTLE.p = await buildCharGroup(pc);
  BATTLE.p.position.set(-1.35, 0, 0);
  BATTLE.p.rotation.y = 0.5;
  BATTLE.p.scale.multiplyScalar(0.92);
  BATTLE.e = await buildCharGroup(ec);
  BATTLE.e.position.set(1.42, 0, -0.08);
  BATTLE.e.rotation.y = -0.5;
  BATTLE.e.scale.multiplyScalar(1.14);
  BATTLE.group.add(BATTLE.p, BATTLE.e);

  if (!BATTLE.ring) {
    const geo = new THREE.RingGeometry(0.45, 0.66, 48);
    const mat = new THREE.MeshBasicMaterial({
      color: 0xffb443, transparent: true, opacity: 0, side: THREE.DoubleSide,
    });
    BATTLE.ring = new THREE.Mesh(geo, mat);
    BATTLE.ring.rotation.x = -Math.PI / 2;
    BATTLE.ring.position.y = 0.05;
    scene.add(BATTLE.ring);
  }
  camera.position.set(0, 1.55, 5.0);
  controls.target.set(0, 0.95, 0);
  controls.update();
  renderBattleSkills();
  bReset();
}

function renderBattleSkills() {
  const box = $("#bskills");
  box.innerHTML = "";
  const picks = state.data.skills.filter((x) => x.frames > 120).slice(0, 4);
  picks.forEach((x) => {
    const b = document.createElement("button");
    b.className = "bskill";
    b.innerHTML = `<b>${escapeHtml(x.id)}</b><span>${x.frames}F</span>`;
    b.onclick = () => playerAttack(x);
    box.appendChild(b);
  });
}

function playerAttack(skill) {
  if (BATTLE.over || BATTLE.anim) return;
  const dmg = Math.round(7 + (skill.frames % 131) / 5);
  BATTLE.anim = { who: "p", t0: performance.now(), dur: 640, dmg, hit: false };
  dirty = true;
}

function enemyAttack() {
  if (BATTLE.over || BATTLE.anim) return;
  BATTLE.anim = { who: "e", t0: performance.now(), dur: 580, dmg: Math.round(4 + Math.random() * 5), hit: false };
  dirty = true;
}

function fxRing(pos) {
  if (!BATTLE.ring) return;
  BATTLE.ring.position.set(pos.x, 0.05, pos.z);
  BATTLE.ringT = performance.now();
  BATTLE.ring.material.opacity = 0.85;
  BATTLE.ring.scale.setScalar(0.9);
}

function popBattleText(worldPos, text, color) {
  const v = worldPos.clone();
  v.y += 1.5;
  v.project(camera);
  const rect = canvas.getBoundingClientRect();
  const el = document.createElement("div");
  el.className = "dmg";
  el.style.color = color;
  el.textContent = text;
  el.style.left = ((v.x * 0.5 + 0.5) * rect.width) + "px";
  el.style.top = ((-v.y * 0.5 + 0.5) * rect.height) + "px";
  canvas.parentElement.appendChild(el);
  setTimeout(() => { el.style.transform = "translateY(-46px)"; el.style.opacity = "0"; }, 30);
  setTimeout(() => el.remove(), 900);
}

function battleTick(now) {
  if (BATTLE.ring && BATTLE.ringT) {
    const k = Math.min(1, (now - BATTLE.ringT) / 520);
    BATTLE.ring.scale.setScalar(0.9 + k * 1.9);
    BATTLE.ring.material.opacity = 0.85 * (1 - k);
    if (k >= 1) BATTLE.ringT = 0;
    dirty = true;
  }
  if (!BATTLE.anim) {
    if (!BATTLE.over && now > BATTLE.enemyAt) enemyAttack();
    return;
  }
  const a = BATTLE.anim;
  const k = Math.min(1, (now - a.t0) / a.dur);
  const lunge = Math.sin(Math.PI * Math.min(1, k * 1.15));
  const isP = a.who === "p";
  const att = isP ? BATTLE.p : BATTLE.e;
  const def = isP ? BATTLE.e : BATTLE.p;
  if (!att || !def) { BATTLE.anim = null; return; }
  const dir = isP ? 1 : -1;
  att.position.x = (isP ? -1.35 : 1.42) + dir * 0.55 * lunge;
  att.rotation.z = -dir * 0.12 * lunge;

  if (!a.hit && k >= 0.42) {
    a.hit = true;
    fxRing(def.position);
    popBattleText(def.position, "-" + a.dmg, isP ? "#ffd479" : "#ff7a7a");
    if (isP) BATTLE.ehp = Math.max(0, BATTLE.ehp - a.dmg);
    else BATTLE.php = Math.max(0, BATTLE.php - a.dmg);
    barSet("#hpp", BATTLE.php);
    barSet("#hpe", BATTLE.ehp);
    def.rotation.z = dir * 0.16;
    if (BATTLE.ehp <= 0 || BATTLE.php <= 0) {
      BATTLE.over = true;
      const win = BATTLE.ehp <= 0;
      const box = $("#bresult");
      box.textContent = win ? "战斗胜利" : "战斗失败";
      box.className = win ? "win" : "lose";
      box.classList.remove("hidden");
    }
  }
  if (k >= 1) {
    att.position.x = isP ? -1.35 : 1.42;
    att.rotation.z = 0;
    def.rotation.z = 0;
    BATTLE.anim = null;
    BATTLE.enemyAt = now + 2600 + Math.random() * 1400;
  }
  dirty = true;
}
'''

anchor = '$("#q").addEventListener("input"'
assert anchor in s
s = s.replace(anchor, battle_js + "\n" + anchor, 1)

# setMode: handle battle entry/exit
old_mode = '''function setMode(m) {
  state.mode = m;'''
new_mode = '''function setMode(m) {
  const prev = state.mode;
  state.mode = m;
  const bt = $("#battle");
  if (m === "battle") {
    $("#tab-battle").classList.add("on");
    enterBattle();
    return;
  }
  $("#tab-battle").classList.remove("on");
  if (bt) bt.classList.add("hidden");
  if (prev === "battle") {
    if (BATTLE.group) BATTLE.group.visible = false;
    if (BATTLE.ring) BATTLE.ring.material.opacity = 0;
    state.model.visible = true;
  }'''
assert old_mode in s
s = s.replace(old_mode, new_mode, 1)

# ensure ring/group visible when entering again
s = s.replace('  if (!BATTLE.group) {\n    BATTLE.group = new THREE.Group();\n    scene.add(BATTLE.group);\n  }',
              '  if (!BATTLE.group) {\n    BATTLE.group = new THREE.Group();\n    scene.add(BATTLE.group);\n  }\n  BATTLE.group.visible = true;')

io.open(p, "w", encoding="utf-8").write(s)
print("battle module added")
