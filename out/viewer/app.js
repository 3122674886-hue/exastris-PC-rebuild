import * as THREE from "three";
import { OrbitControls } from "three/addons/controls/OrbitControls.js";

const $ = (s) => document.querySelector(s);
const ROW_H = 24;
const KIND_COLORS = {};

const state = {
  kinds: [],
  items: [],
  counts: {},
  filtered: [],
  sel: -1,
  query: "",
  kind: -1,
  folder: "",
  viewer: null,
};

const listEl = $("#list");
const spacerEl = $("#spacer");
const treeEl = $("#tree");

/* ---------------------------------------------------------------- index */

async function gunzipJSON(url) {
  let lastErr;
  for (let attempt = 0; attempt < 3; attempt++) {
    try {
      const res = await fetch(url, { cache: "no-cache" });
      if (!res.ok) throw new Error(`HTTP ${res.status} ${url}`);
      if (!("DecompressionStream" in window)) return await res.json();
      const stream = res.body.pipeThrough(new DecompressionStream("gzip"));
      return await new Response(stream).json();
    } catch (e) {
      lastErr = e;
      await new Promise((r) => setTimeout(r, 400 * (attempt + 1)));
    }
  }
  throw lastErr;
}

async function boot() {
  const hint = $("#hint");
  try {
    const man = await (await fetch("./data/index.json", { cache: "no-cache" })).json();
    state.kinds = man.kinds;
    state.counts = man.counts;
    $("#stats").innerHTML = `${man.totalItems.toLocaleString()} 项<br>${(man.totalBytes / 1073741824).toFixed(2)} GB`;

    const total = man.totalItems;
    let loaded = 0;
    let failed = 0;
    const queue = man.shards.slice();
    hint.classList.remove("hide");
    hint.textContent = `正在载入索引 0 / ${total.toLocaleString()}`;

    await Promise.all(Array.from({ length: 4 }, async () => {
      for (;;) {
        const s = queue.shift();
        if (!s) return;
        try {
          const arr = await gunzipJSON(`./data/${s.file}`);
          state.items = state.items.concat(arr);
          loaded += arr.length;
        } catch (e) {
          failed += 1;
          console.error(`分片 ${s.file} 载入失败`, e);
        }
        hint.textContent = `正在载入索引 ${loaded.toLocaleString()} / ${total.toLocaleString()}`;
      }
    }));

    state.items.sort((a, b) => (a[0] < b[0] ? -1 : a[0] > b[0] ? 1 : 0));
    hint.textContent = failed
      ? `索引部分载入：${state.items.length.toLocaleString()} 项（${failed} 个分片失败，可刷新重试）`
      : `索引就绪：${state.items.length.toLocaleString()} 个资源 · ${fmtBytes(man.totalBytes)}`;
    setTimeout(() => hint.classList.add("hide"), failed ? 8000 : 2600);
    buildChips();
    buildTree();
    applyFilter();
  } catch (e) {
    hint.classList.remove("hide");
    hint.textContent = `索引加载失败：${e.message}（先运行 work/make_index.py）`;
    hint.classList.add("err");
    console.error(e);
  }
}

function fmtBytes(n) {
  if (n < 1024) return `${n} B`;
  if (n < 1048576) return `${(n / 1024).toFixed(1)} KB`;
  if (n < 1073741824) return `${(n / 1048576).toFixed(1)} MB`;
  return `${(n / 1073741824).toFixed(2)} GB`;
}

function baseName(p) {
  const i = p.lastIndexOf("/");
  return i < 0 ? p : p.slice(i + 1);
}

function dirName(p) {
  const i = p.lastIndexOf("/");
  return i < 0 ? "" : p.slice(0, i);
}

/* ---------------------------------------------------------------- chips */

function buildChips() {
  const box = $("#chips");
  box.innerHTML = "";
  const all = document.createElement("div");
  all.className = "chip on";
  all.textContent = `全部 ${state.items.length.toLocaleString()}`;
  all.onclick = () => setKind(-1);
  box.appendChild(all);

  state.kinds.forEach((k, i) => {
    const n = state.counts[k] || 0;
    if (!n) return;
    const c = document.createElement("div");
    c.className = "chip";
    c.dataset.kind = String(i);
    c.textContent = `${k} ${n.toLocaleString()}`;
    c.onclick = () => setKind(i);
    box.appendChild(c);
  });
}

function setKind(i) {
  state.kind = i;
  document.querySelectorAll("#chips .chip").forEach((el) => {
    const on = i < 0 ? !el.dataset.kind : Number(el.dataset.kind) === i;
    el.classList.toggle("on", on);
  });
  applyFilter();
}

/* ----------------------------------------------------------------- tree */

function buildTree() {
  const root = { name: "", path: "", children: new Map(), count: 0 };
  // 1.1M files but only ~20k unique dirs: count per dir first, then propagate upward.
  const dirCount = new Map();
  for (const it of state.items) {
    const d = dirName(it[0]);
    dirCount.set(d, (dirCount.get(d) || 0) + 1);
  }
  for (const [d, n] of dirCount) {
    const parts = d.split("/").filter(Boolean);
    let node = root;
    node.count += n;
    for (const part of parts) {
      let child = node.children.get(part);
      if (!child) {
        child = { name: part, path: node.path ? `${node.path}/${part}` : part, children: new Map(), count: 0 };
        node.children.set(part, child);
      }
      child.count += n;
      node = child;
    }
  }
  state.tree = root;
  treeEl.innerHTML = "";
  const all = document.createElement("div");
  all.className = "tnode";
  all.innerHTML = `<span class="tw">▾</span>全部资源<span class="cnt">${state.items.length.toLocaleString()}</span>`;
  all.onclick = () => setFolder("");
  treeEl.appendChild(all);
  for (const child of root.children.values()) addNode(child, 1);
}

function addNode(node, depth) {
  const row = document.createElement("div");
  row.className = "tnode";
  row.style.paddingLeft = `${depth * 11}px`;
  const hasKids = node.children.size > 0;
  row.innerHTML = `<span class="tw">${hasKids ? "▸" : "·"}</span>${escapeHtml(node.name)}` +
    `<span class="cnt">${node.count.toLocaleString()}</span>`;
  row.title = node.path;
  treeEl.appendChild(row);
  let open = false;
  let holder = null;
  row.onclick = (ev) => {
    ev.stopPropagation();
    if (hasKids) {
      open = !open;
      row.querySelector(".tw").textContent = open ? "▾" : "▸";
      if (open && !holder) {
        holder = document.createElement("div");
        for (const c of node.children.values()) addNode(c, depth + 1, holder);
        row.after(holder);
      } else if (holder) {
        holder.style.display = open ? "" : "none";
      }
    }
    setFolder(node.path);
  };
}

function setFolder(p) {
  state.folder = p;
  document.querySelectorAll(".tnode").forEach((el) => el.classList.remove("sel"));
  applyFilter();
}

function escapeHtml(s) {
  return s.replace(/[&<>"']/g, (c) => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" }[c]));
}

/* --------------------------------------------------------------- filter */

function applyFilter() {
  const q = state.query.trim().toLowerCase();
  const k = state.kind;
  const f = state.folder ? `${state.folder}/` : "";
  const out = [];
  for (let i = 0; i < state.items.length; i++) {
    const it = state.items[i];
    if (k >= 0 && it[1] !== k) continue;
    if (f && !it[0].startsWith(f)) continue;
    if (q && !it[0].toLowerCase().includes(q)) continue;
    out.push(it);
  }
  state.filtered = out;
  $("#qcount").textContent = `${out.length.toLocaleString()} 项`;
  $("#crumb").textContent = state.folder || "全部资源";
  $("#listinfo").textContent = `${out.length.toLocaleString()} 项 · ${fmtBytes(out.reduce((a, b) => a + b[2], 0))}`;
  spacerEl.style.height = `${out.length * ROW_H}px`;
  listEl.scrollTop = 0;
  renderWindow();
  ensureHeight();
}

// 兜底：万一 flex 高度塌成 0（不同浏览器/嵌入环境），给列表一个显式高度。
function ensureHeight() {
  if (listEl.clientHeight >= 60) return;
  const h = Math.max(240, window.innerHeight - 130);
  listEl.style.height = `${h}px`;
  renderWindow();
}

/* ----------------------------------------------------------- virtual list */

let rafPending = false;

listEl.addEventListener("scroll", () => {
  if (!rafPending) {
    rafPending = true;
    requestAnimationFrame(() => {
      rafPending = false;
      renderWindow();
    });
  }
});

function renderWindow() {
  const items = state.filtered;
  const h = listEl.clientHeight || 600;
  const top = listEl.scrollTop;
  const first = Math.max(0, Math.floor(top / ROW_H) - 6);
  const last = Math.min(items.length, Math.ceil((top + h) / ROW_H) + 6);
  const frag = document.createDocumentFragment();
  for (let i = first; i < last; i++) {
    const it = items[i];
    const row = document.createElement("div");
    row.className = "row" + (i === state.sel ? " sel" : "");
    row.style.position = "absolute";
    row.style.top = `${i * ROW_H}px`;
    row.style.left = "0";
    row.style.right = "0";
    const kind = state.kinds[it[1]];
    row.innerHTML =
      `<span class="badge b-${kind}">${kind}</span>` +
      `<span class="rname">${escapeHtml(baseName(it[0]))}</span>` +
      `<span class="rdir">${escapeHtml(dirName(it[0]))}</span>` +
      `<span class="rsize">${fmtBytes(it[2])}</span>`;
    row.onclick = () => select(i);
    frag.appendChild(row);
  }
  listEl.innerHTML = "";
  listEl.appendChild(spacerEl);
  listEl.appendChild(frag);
}

function select(i) {
  state.sel = i;
  renderWindow();
  const it = state.filtered[i];
  if (!it) return;
  showPreview(it);
}

/* -------------------------------------------------------------- preview */

function assetURL(rel) {
  return `../${rel.split("/").map(encodeURIComponent).join("/")}`;
}

async function showPreview(it) {
  const [rel, ki, size] = it;
  const kind = state.kinds[ki];
  const name = baseName(rel);
  $("#pv-name").textContent = name;
  $("#pv-meta").textContent = `${kind.toUpperCase()} · ${fmtBytes(size)} · ${dirName(rel)}`;
  const body = $("#pv-body");
  body.innerHTML = "";
  disposeViewer();

  const foot = $("#pv-foot");
  foot.innerHTML = "";
  const open = document.createElement("a");
  open.href = assetURL(rel);
  open.target = "_blank";
  open.textContent = "在新窗口打开";
  foot.appendChild(open);
  const copy = document.createElement("button");
  copy.textContent = "复制路径";
  copy.onclick = () => navigator.clipboard?.writeText(rel);
  foot.appendChild(copy);

  const url = assetURL(rel);
  if (kind === "png") {
    const img = new Image();
    img.src = url;
    img.alt = name;
    body.appendChild(img);
    if (!size) foot.appendChild(span(`大小未知`));
    return;
  }
  if (kind === "obj") {
    await mountModel(url, body, foot);
    return;
  }
  if (kind === "ogg" || kind === "wav" || (kind === "other" && /\.(mp3|flac|m4a)$/i.test(rel))) {
    const box = document.createElement("div");
    box.className = "audio-box";
    const au = document.createElement("audio");
    au.controls = true;
    au.autoplay = true;
    au.src = url;
    box.appendChild(au);
    body.appendChild(box);
    return;
  }
  if (kind === "mp4") {
    const v = document.createElement("video");
    v.controls = true;
    v.autoplay = true;
    v.src = url;
    body.appendChild(v);
    return;
  }
  if (kind === "json" || kind === "txt" || kind === "shader") {
    const pre = document.createElement("pre");
    pre.textContent = "读取中…";
    body.appendChild(pre);
    try {
      const r = await fetch(url);
      const text = await r.text();
      const cut = 400000;
      pre.textContent = text.length > cut
        ? `${text.slice(0, cut)}\n\n…（已截断，共 ${(text.length / 1024).toFixed(0)} KB）`
        : text;
      if (kind === "json") {
        try {
          pre.textContent = JSON.stringify(JSON.parse(pre.textContent), null, 2).slice(0, cut);
        } catch { /* keep raw */ }
      }
    } catch (e) {
      pre.textContent = `读取失败：${e.message}`;
    }
    return;
  }
  // raw / bin / other -> hex
  const pre = document.createElement("pre");
  pre.className = "hex";
  pre.textContent = "读取中…";
  body.appendChild(pre);
  try {
    const r = await fetch(url);
    const buf = await r.arrayBuffer();
    pre.textContent = hexDump(buf, 4096);
    foot.appendChild(span(`前 ${Math.min(buf.byteLength, 4096)} / ${buf.byteLength} 字节`));
  } catch (e) {
    pre.textContent = `读取失败：${e.message}`;
  }
}

function span(text) {
  const s = document.createElement("span");
  s.textContent = text;
  return s;
}

function hexDump(buf, limit) {
  const bytes = new Uint8Array(buf, 0, Math.min(buf.byteLength, limit));
  const lines = [];
  for (let i = 0; i < bytes.length; i += 16) {
    const chunk = bytes.subarray(i, i + 16);
    const hex = Array.from(chunk, (b) => b.toString(16).padStart(2, "0")).join(" ");
    const ascii = Array.from(chunk, (b) => (b >= 32 && b < 127 ? String.fromCharCode(b) : ".")).join("");
    lines.push(`${i.toString(16).padStart(8, "0")}  ${hex.padEnd(47)}  ${ascii}`);
  }
  return lines.join("\n");
}

/* ---------------------------------------------------------------- model */

function disposeViewer() {
  if (!state.viewer) return;
  state.viewer.dispose();
  state.viewer = null;
}

async function mountModel(url, body, foot) {
  const pre = document.createElement("pre");
  pre.textContent = "加载模型…";
  body.appendChild(pre);
  let text;
  try {
    text = await (await fetch(url)).text();
  } catch (e) {
    pre.textContent = `模型读取失败：${e.message}`;
    return;
  }
  body.innerHTML = "";
  let mesh;
  try {
    mesh = parseOBJ(text);
  } catch (e) {
    const p = document.createElement("pre");
    p.textContent = `OBJ 解析失败：${e.message}\n\n${text.slice(0, 2000)}`;
    body.appendChild(p);
    return;
  }

  const canvasBox = document.createElement("div");
  canvasBox.style.cssText = "width:100%;height:100%;position:relative";
  body.appendChild(canvasBox);

  const renderer = new THREE.WebGLRenderer({ antialias: true, alpha: false });
  renderer.setPixelRatio(Math.min(devicePixelRatio, 2));
  renderer.setSize(canvasBox.clientWidth || 640, canvasBox.clientHeight || 480);
  renderer.setClearColor(0x0a0c10, 1);
  canvasBox.appendChild(renderer.domElement);

  const scene = new THREE.Scene();
  scene.background = new THREE.Color(0x0a0c10);
  const camera = new THREE.PerspectiveCamera(45, 1, 0.01, 100000);

  const geo = new THREE.BufferGeometry();
  geo.setAttribute("position", new THREE.Float32BufferAttribute(mesh.positions, 3));
  if (mesh.normals.length === mesh.positions.length) {
    geo.setAttribute("normal", new THREE.Float32BufferAttribute(mesh.normals, 3));
  } else {
    geo.computeVertexNormals();
  }
  if (mesh.uvs.length / 2 === mesh.positions.length / 3) {
    geo.setAttribute("uv", new THREE.Float32BufferAttribute(mesh.uvs, 2));
  }
  geo.computeBoundingSphere();
  const bs = geo.boundingSphere;

  const mat = new THREE.MeshStandardMaterial({
    color: 0xb8c2ce, metalness: 0.12, roughness: 0.72, side: THREE.DoubleSide, flatShading: false,
  });
  const obj = new THREE.Mesh(geo, mat);
  scene.add(obj);

  const wire = new THREE.LineSegments(new THREE.WireframeGeometry(geo), new THREE.LineBasicMaterial({ color: 0x2c3644 }));
  wire.visible = false;
  scene.add(wire);

  const gridSize = Math.max(bs.radius * 2.2, 1);
  const grid = new THREE.GridHelper(gridSize, 20, 0x1e2632, 0x161c26);
  grid.position.y = bs.center.y - bs.radius;
  scene.add(grid);

  const hemi = new THREE.HemisphereLight(0xdfe9ff, 0x1a1f28, 1.15);
  scene.add(hemi);
  const key = new THREE.DirectionalLight(0xffffff, 1.9);
  key.position.set(1, 2, 1.4);
  scene.add(key);
  const rim = new THREE.DirectionalLight(0x8fb6ff, 0.85);
  rim.position.set(-1.4, 0.6, -1.2);
  scene.add(rim);

  const controls = new OrbitControls(camera, renderer.domElement);
  controls.enableDamping = true;
  controls.dampingFactor = 0.08;
  controls.target.copy(bs.center);
  const dist = (bs.radius || 1) / Math.sin((camera.fov * Math.PI) / 360) * 1.15;
  camera.position.copy(bs.center).add(new THREE.Vector3(dist * 0.72, dist * 0.5, dist * 0.72));
  camera.near = Math.max(dist / 2000, 0.001);
  camera.far = dist * 50;
  camera.updateProjectionMatrix();
  controls.update();

  const resize = () => {
    const w = canvasBox.clientWidth || 1;
    const h = canvasBox.clientHeight || 1;
    renderer.setSize(w, h, false);
    camera.aspect = w / h;
    camera.updateProjectionMatrix();
  };
  const ro = new ResizeObserver(resize);
  ro.observe(canvasBox);

  let raf = 0;
  const tick = () => {
    raf = requestAnimationFrame(tick);
    controls.update();
    renderer.render(scene, camera);
  };
  tick();

  const tris = mesh.positions.length / 9;
  foot.appendChild(span(`${tris.toLocaleString()} 三角面 · ${(mesh.positions.length / 3).toLocaleString()} 顶点`));
  const wbtn = document.createElement("button");
  wbtn.textContent = "线框";
  wbtn.onclick = () => {
    wire.visible = !wire.visible;
    obj.visible = !wire.visible ? true : obj.visible;
    mat.wireframe = !mat.wireframe;
    wbtn.classList.toggle("on");
  };
  foot.appendChild(wbtn);

  state.viewer = {
    dispose() {
      cancelAnimationFrame(raf);
      ro.disconnect();
      controls.dispose();
      geo.dispose();
      mat.dispose();
      wire.geometry.dispose();
      wire.material.dispose();
      renderer.dispose();
      renderer.forceContextLoss?.();
      canvasBox.remove();
    },
  };
}

function parseOBJ(text) {
  const positions = [];
  const normals = [];
  const uvs = [];
  const map = new Map();
  const v = [];
  const vn = [];
  const vt = [];
  const lines = text.split("\n");
  const pushVertex = (pi, ti, ni) => {
    const key = `${pi}/${ti}/${ni}`;
    let idx = map.get(key);
    if (idx !== undefined) return idx;
    idx = positions.length / 3;
    const p = v[pi - 1] || [0, 0, 0];
    positions.push(p[0], p[1], p[2]);
    if (ni > 0 && vn[ni - 1]) {
      const n = vn[ni - 1];
      normals.push(n[0], n[1], n[2]);
    }
    if (ti > 0 && vt[ti - 1]) {
      const t = vt[ti - 1];
      uvs.push(t[0], t[1]);
    }
    map.set(key, idx);
    return idx;
  };
  for (const raw of lines) {
    const line = raw.trim();
    if (!line || line[0] === "#") continue;
    const parts = line.split(/\s+/);
    const tag = parts[0];
    if (tag === "v") {
      v.push([+parts[1], +parts[2], +parts[3]]);
    } else if (tag === "vn") {
      vn.push([+parts[1], +parts[2], +parts[3]]);
    } else if (tag === "vt") {
      vt.push([+parts[1], +parts[2]]);
    } else if (tag === "f") {
      const face = parts.slice(1).map((tok) => {
        const [a, b, c] = tok.split("/");
        return [+a || 0, +b || 0, +c || 0];
      });
      for (let i = 1; i + 1 < face.length; i++) {
        pushVertex(...face[0]);
        pushVertex(...face[i]);
        pushVertex(...face[i + 1]);
      }
    }
  }
  return { positions, normals, uvs };
}

/* --------------------------------------------------------------- inputs */

$("#q").addEventListener("input", (e) => {
  const v = e.target.value;
  clearTimeout(state.qTimer);
  state.qTimer = setTimeout(() => {
    state.query = v;
    applyFilter();
  }, 140);
});

document.addEventListener("keydown", (e) => {
  if (e.target.tagName === "INPUT") {
    if (e.key === "Escape") e.target.blur();
    return;
  }
  if (e.key !== "ArrowDown" && e.key !== "ArrowUp") return;
  e.preventDefault();
  if (!state.filtered.length) return;
  let next = state.sel < 0 ? 0 : state.sel + (e.key === "ArrowDown" ? 1 : -1);
  next = Math.max(0, Math.min(state.filtered.length - 1, next));
  select(next);
  const top = next * ROW_H;
  if (top < listEl.scrollTop) listEl.scrollTop = top;
  else if (top + ROW_H > listEl.scrollTop + listEl.clientHeight) {
    listEl.scrollTop = top + ROW_H - listEl.clientHeight;
  }
});

window.addEventListener("resize", () => {
  listEl.style.height = "";
  ensureHeight();
  renderWindow();
});

// 把脚本异常直接显示在页面上，避免"白屏无提示"。
window.addEventListener("error", (e) => {
  const h = $("#hint");
  if (!h) return;
  h.classList.remove("hide");
  h.classList.add("err");
  h.textContent = `脚本错误：${e.message}（${e.filename || ""}:${e.lineno || 0}）`;
});

boot();
