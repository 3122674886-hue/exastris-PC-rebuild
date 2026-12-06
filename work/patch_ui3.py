import io

p = r"D:\Desktop\ExAstris\demo\app.js"
s = io.open(p, encoding="utf-8").read()

start = s.index("/* ------------------------------------------------------------------ battle */")
end = s.index('$("#q").addEventListener("input"')

battle = r'''/* ------------------------------------------------------------------ battle */
const PARTY = [
  { img: "data/ui/heads/01.png", tag: "薇" },
  { img: "data/ui/heads/02.png", tag: "雁" },
  { img: "data/ui/heads/04.png", tag: "罗意" },
  { img: "data/ui/heads/05.png", tag: "客" },
];

const BATTLE = {
  group: null, p: null, e: null, ring: null, ringT: 0,
  php: 100, pmax: 100, ehp: 640, emax: 640,
  over: false, anim: null, turn: "p", ap: 3, maxap: 3,
  queue: null, subs: [], subIdx: 0, enemyAt: 0,
};

window.BATTLE = BATTLE;

function blogAdd(html) {
  const box = $("#blog");
  if (!box) return;
  const row = document.createElement("div");
  row.innerHTML = html;
  box.appendChild(row);
  while (box.children.length > 3) box.removeChild(box.firstChild);
}

function bReset() {
  BATTLE.php = 100; BATTLE.pmax = 100;
  BATTLE.ehp = 640; BATTLE.emax = 640;
  BATTLE.over = false; BATTLE.anim = null; BATTLE.ringT = 0;
  BATTLE.turn = "p"; BATTLE.ap = 3; BATTLE.queue = null;
  BATTLE.enemyAt = performance.now() + 3200;
  if (BATTLE.ring) BATTLE.ring.material.opacity = 0;
  if (BATTLE.ringT) BATTLE.ringT = 0;
  const bl = $("#blog"); if (bl) bl.innerHTML = "";
  $("#bresult").classList.add("hidden");
  $("#bhbar") ;
  updateHpUi();
  setTurn("p");
  nextSub();
  dirty = true;
}

function updateHpUi() {
  const fill = $("#bhfill"), txt = $("#bhtext");
  if (fill) fill.style.width = Math.max(0, (BATTLE.ehp / BATTLE.emax) * 100) + "%";
  if (txt) txt.textContent = `${Math.round(BATTLE.ehp)}/${BATTLE.emax}`;
  const ap = $("#bapnum");
  if (ap) ap.textContent = String(BATTLE.ap);
}

function setTurn(t) {
  BATTLE.turn = t;
  const pill = $("#turnpill");
  if (!pill) return;
  pill.textContent = t === "p" ? "我方回合" : "敌方回合";
  pill.classList.toggle("enemy", t === "e");
  if (t === "e") {
    BATTLE.enemyAt = performance.now() + 900;
  } else {
    BATTLE.ap = 3;
    updateHpUi();
  }
}

function nextSub() {
  if (!BATTLE.subs.length) return;
  const line = BATTLE.subs[BATTLE.subIdx % BATTLE.subs.length];
  BATTLE.subIdx += 1;
  const w = $("#bsubwho"), t = $("#bsubtext");
  if (w) w.textContent = line.who + "：";
  if (t) t.textContent = line.text;
}

async function enterBattle() {
  state.model.visible = false;
  spin = false;
  $("#timeline").style.display = "none";
  $("#hud").style.display = "none";
  $("#battle").classList.remove("hidden");
  $("#bhpbar").classList.remove("hidden");

  if (!BATTLE.group) {
    BATTLE.group = new THREE.Group();
    scene.add(BATTLE.group);
  }
  BATTLE.group.visible = true;
  while (BATTLE.group.children.length) BATTLE.group.remove(BATTLE.group.children[0]);

  const pc = state.data.characters.find((c) => c.id === "hero_01") || state.data.characters[0];
  const ec = state.data.characters.find((c) => c.id === "boss_1004")
    || state.data.characters.find((c) => c.id.startsWith("boss")) || state.data.characters[1];

  BATTLE.p = await buildCharGroup(pc);
  BATTLE.p.position.set(-0.55, 0, 1.15);
  BATTLE.p.rotation.y = -2.55;
  BATTLE.p.scale.multiplyScalar(0.9);

  BATTLE.e = await buildCharGroup(ec);
  BATTLE.e.position.set(1.05, 0, -1.35);
  BATTLE.e.rotation.y = 0.55;
  BATTLE.e.scale.multiplyScalar(1.2);

  BATTLE.group.add(BATTLE.p, BATTLE.e);

  if (!BATTLE.ring) {
    const geo = new THREE.RingGeometry(0.45, 0.66, 48);
    const mat = new THREE.MeshBasicMaterial({ color: 0xffb443, transparent: true, opacity: 0, side: THREE.DoubleSide });
    BATTLE.ring = new THREE.Mesh(geo, mat);
    BATTLE.ring.rotation.x = -Math.PI / 2;
    BATTLE.ring.position.y = 0.05;
    scene.add(BATTLE.ring);
  }

  camera.position.set(-1.45, 1.75, 4.35);
  controls.target.set(0.55, 0.95, -0.55);
  controls.update();

  renderParty();
  renderSkillList();
  if (!BATTLE.subs.length) {
    try {
      BATTLE.subs = await (await fetch("./data/battle_lines.json")).json();
    } catch (e) { BATTLE.subs = []; }
  }
  $("#bhname").textContent = "特赫莱特 · 红";
  bReset();
}

function renderParty() {
  const box = $("#bparty");
  if (!box) return;
  box.innerHTML = "";
  PARTY.forEach((m, i) => {
    const el = document.createElement("div");
    el.className = "bp" + (i === 0 ? " on" : "");
    el.innerHTML = `<img src="./${m.img}" alt=""><div class="btag">${escapeHtml(m.tag)}</div>`;
    el.onclick = () => {
      document.querySelectorAll(".bp").forEach((n) => n.classList.remove("on"));
      el.classList.add("on");
      if (BATTLE.subs.length) {
        const line = BATTLE.subs[(BATTLE.subIdx + 3) % BATTLE.subs.length];
        $("#bsubwho").textContent = line.who + "：";
        $("#bsubtext").textContent = line.text;
      }
    };
    box.appendChild(el);
  });
}

function renderSkillList() {
  const box = $("#bskilllist");
  if (!box) return;
  box.innerHTML = "";
  const picks = state.data.skills.filter((x) => x.frames > 120).slice(0, 5);
  picks.forEach((x) => {
    const row = document.createElement("div");
    row.className = "bsrow";
    row.innerHTML = `<b>${escapeHtml(x.id)}</b><span>${x.frames}F</span>`;
    row.onclick = () => { $("#bskilllist").classList.add("hidden"); playerAttack(x); };
    box.appendChild(row);
  });
}

function canAct() {
  return !BATTLE.over && !BATTLE.anim && BATTLE.turn === "p";
}

function playerAttack(skill) {
  if (!canAct()) return;
  if (BATTLE.ap <= 0) return;
  BATTLE.ap -= 1;
  updateHpUi();
  const dmg = Math.round(28 + (skill.frames % 131) * 1.6);
  BATTLE.anim = { who: "p", t0: performance.now(), dur: 620, dmg, hit: false };
  nextSub();
  dirty = true;
}

function enemyAttack() {
  if (BATTLE.over || BATTLE.anim) return;
  const dmg = Math.round(6 + Math.random() * 6);
  BATTLE.anim = { who: "e", t0: performance.now(), dur: 600, dmg, hit: false };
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
  v.y += 1.6;
  v.project(camera);
  const rect = canvas.getBoundingClientRect();
  const el = document.createElement("div");
  el.className = "dmg";
  el.style.color = color;
  el.textContent = text;
  el.style.left = ((v.x * 0.5 + 0.5) * rect.width) + "px";
  el.style.top = ((-v.y * 0.5 + 0.5) * rect.height) + "px";
  if (!window.__pops) window.__pops = [];
  window.__pops.forEach((n) => n.remove());
  window.__pops = [el];
  canvas.parentElement.appendChild(el);
  requestAnimationFrame(() => { el.style.transform = "translateY(-42px)"; });
}

function projectHpBar() {
  const bar = $("#bhpbar");
  if (!bar || !BATTLE.e) return;
  const v = new THREE.Vector3();
  BATTLE.e.getWorldPosition(v);
  v.y += 1.95;
  v.project(camera);
  const rect = canvas.getBoundingClientRect();
  bar.style.left = ((v.x * 0.5 + 0.5) * rect.width + canvas.offsetLeft) + "px";
  bar.style.top = ((-v.y * 0.5 + 0.5) * rect.height) + "px";
  bar.style.display = v.z > 1 ? "none" : "";
}

function battleTick(now) {
  projectHpBar();
  if (BATTLE.ring && BATTLE.ringT) {
    const k = Math.min(1, (now - BATTLE.ringT) / 520);
    BATTLE.ring.scale.setScalar(0.9 + k * 1.9);
    BATTLE.ring.material.opacity = 0.85 * (1 - k);
    if (k >= 1) BATTLE.ringT = 0;
    dirty = true;
  }
  if (!BATTLE.anim) {
    if (!BATTLE.over && BATTLE.turn === "e" && now > BATTLE.enemyAt) enemyAttack();
    return;
  }
  const a = BATTLE.anim;
  const k = Math.min(1, (now - a.t0) / a.dur);
  const lunge = Math.sin(Math.PI * Math.min(1, k * 1.15));
  const isP = a.who === "p";
  const att = isP ? BATTLE.p : BATTLE.e;
  const def = isP ? BATTLE.e : BATTLE.p;
  if (!att || !def) { BATTLE.anim = null; return; }
  const ax = isP ? -0.55 : 1.05;
  const az = isP ? 1.15 : -1.35;
  const dx = (isP ? 1.05 : -0.55) - ax;
  const dz = (isP ? -1.35 : 1.15) - az;
  att.position.x = ax + dx * 0.42 * lunge;
  att.position.z = az + dz * 0.42 * lunge;
  att.rotation.z = -Math.sign(dx) * 0.12 * lunge;

  if (!a.hit && k >= 0.42) {
    a.hit = true;
    fxRing(def.position);
    popBattleText(def.position, "-" + a.dmg, isP ? "#ffd479" : "#ff7a7a");
    if (isP) {
      BATTLE.ehp = Math.max(0, BATTLE.ehp - a.dmg);
      blogAdd(`薇 命中 <b>-${a.dmg}</b>`);
    } else {
      BATTLE.php = Math.max(0, BATTLE.php - a.dmg);
      blogAdd(`特赫莱特 命中 薇 <b>-${a.dmg}</b>`);
    }
    updateHpUi();
    def.rotation.z = Math.sign(dx) * 0.16;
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
    att.position.x = ax;
    att.position.z = az;
    att.rotation.z = 0;
    def.rotation.z = 0;
    BATTLE.anim = null;
    if (BATTLE.over) return;
    if (BATTLE.turn === "p") {
      if (BATTLE.ap <= 0) setTurn("e");
      else if (BATTLE.queue) { const q = BATTLE.queue; BATTLE.queue = null; playerAttack(q); }
    } else {
      setTurn("p");
      nextSub();
    }
  }
  dirty = true;
}

'''

s = s[:start] + battle + s[end:]

# hooks: buttons
old_handlers = '$("#tab-char").onclick = () => setMode("char");'
new_handlers = '''$("#tab-char").onclick = () => setMode("char");
$("#battack").onclick = () => playerAttack(state.data.skills.find((x) => x.frames > 120) || { frames: 200 });
$("#bskill").onclick = () => $("#bskilllist").classList.toggle("hidden");
$("#endturn").onclick = () => { if (BATTLE.turn === "p" && !BATTLE.over) setTurn("e"); };
$("#brestart").onclick = () => bReset();'''
assert old_handlers in s
s = s.replace(old_handlers, new_handlers, 1)

# remove old duplicate handler line
s = s.replace('$("#brestart").onclick = () => bReset();\n$("#brestart").onclick = () => bReset();', '$("#brestart").onclick = () => bReset();')

io.open(p, "w", encoding="utf-8").write(s)
print("battle module rewritten")
