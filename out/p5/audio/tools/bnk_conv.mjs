// 把 bank 内嵌媒体（.wem）转成 ogg：ww2ogg-ts，纯 JS，无需 vgmstream/ffmpeg。
// 用法（在仓库根目录）：node out/p5/audio/tools/bnk_conv.mjs tmp/bnk_media out/p5/audio/ogg_embedded
import fs from "node:fs";
import path from "node:path";
import { pathToFileURL } from "node:url";

const repoRoot = process.cwd();
const mod = await import(pathToFileURL(
  path.join(repoRoot, "work/tools/ww2ogg-ts/package/dist/index.js")).href);
const { convertWwiseRiffToOgg, getPackedCodebooks } = mod;

const [srcDir, dstDir] = process.argv.slice(2);
if (!srcDir || !dstDir) { console.error("usage: bnk_conv.mjs <wemDir> <oggDir>"); process.exit(2); }
fs.mkdirSync(dstDir, { recursive: true });
const codebooks = getPackedCodebooks();
let ok = 0, skip = 0;
const fails = [];
for (const f of fs.readdirSync(srcDir)) {
  if (!f.endsWith(".wem")) continue;
  const out = path.join(dstDir, f.replace(/\.wem$/, ".ogg"));
  if (fs.existsSync(out)) { skip++; continue; }
  try {
    const res = convertWwiseRiffToOgg(new Uint8Array(fs.readFileSync(path.join(srcDir, f))), { codebooks });
    fs.writeFileSync(out, res.ogg);
    ok++;
  } catch (e) { fails.push(`${f}\t${e.message}`); }
}
fs.writeFileSync(path.join(dstDir, "_convert_failures.txt"), fails.join("\n"));
console.log(JSON.stringify({ ok, skip, fail: fails.length, sample: fails.slice(0, 4) }, null, 1));
