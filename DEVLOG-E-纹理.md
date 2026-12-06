# DEVLOG-E-纹理

> 本域范围：P5 纹理管线（texpipe、ASTC→BC7 全量）
> 规则见 `WORKPLAN.md`：只改自己域内文件；不要动 BuildMapScene2.cs / ShowScene.cs（提补丁说明）；每次收工追加一节。

## 已有基础（接手时的状态）

- 见 `HANDOVER.md` 对应章节与 `out/` 下的报告；本文件从下一节开始只记**本域**后续的新工作。

## 记录

## 2026-12-04 20:02  场景 362 张贴图 ASTC→BC 全绿（362/0，3.7 min）；同时确认工作区被迁移、全量口径是 11,370 不是 10,585

**做了什么**：
- 先按批次 1 的命令重跑 `D:\tools\test\tex`（场景实际引用的 362 张干净命名 PNG），报告写 `out/p5/tex/run_scene362.json`。
- 新增 `out/p5/tex/scripts/stage_full.py`：把 `out/assets/{hot,apk}` 下所有 PNG 扁平化到 `tmp/texfull_src`，剥掉 `_<PathID>`，重名冲突加 `dNNNN__` 前缀（保留 `_Mask/_NRM` 结尾，分类规则不受影响），并写 `out/p5/tex/data/stage_full.json` 清单。
- 命令（环境变量是关键，`EXA_TEX_LIMIT` 必须不设）：
  ```
  export EXA_TEX_SRC="D:/tools/test/tex"
  export EXA_TEX_OUT="D:/Desktop/ExAstris/out/p5/tex/run_scene362.json"
  Unity.exe -batchmode -quit -projectPath D:/tools/test/texpipe_run \
    -executeMethod ExAstris.TexPipe.Batch.Run \
    -logFile "D:/Desktop/ExAstris/tmp/cmp/texscene362b.log"
  ```

**证据**：
- `run_scene362.json`：`ok=362, failed=0, totalMs=222810`（3.7 min，**0.615 s/张**），`buildTarget=StandaloneWindows64`。
- 格式分布：**BC7 282 / BC5 59 / BC4 15 / RGBAHalf 6**；角色：Color 279 / Normal 59 / Mask 15 / Vat 6 / UI 3，角色↔格式一一对应，0 行 detail 异常。
- 日志尾：`[TEXPIPE] done ok=362 failed=0 in 222.8s`。
- 磁盘：`Assets/TexpipeRun` 59 MB（362 张 PNG + .meta），`Library` 884 MB（含前次 120 张残留）。

**结论**：成。362 张场景贴图全部按规则落到 Standalone 覆盖块，0 失败，平均 0.615 s/张。

**给别人留的坑**：
1. **工作区在 19:53 被从 `D:\Desktop\ExAstris` 整体迁到 `D:\Desktop\ExAstris`**（out/work/pylibs/tmp 都在，旧路径只剩空 `tmp`）。当时正在跑的 362 批 Unity 进程被中断（`tmp/cmp/texscene362.log` 停在 `T_C01_Blocking_008_01_DO`），本结果是用新路径重跑的（`texscene362b.log`）。
2. **所有脚本都硬编码 `ROOT = D:\Desktop\ExAstris`**（`out/p5/tex/scripts/texsrc.py`、`work/*.py` 等）。旧路径已无数据，不建 junction 或全局改 ROOT，这些脚本会全部报"找不到"。`stage_full.py` 已改成自动探测 `EXA_ROOT` → `D:\Desktop\ExAstris` → 旧路径。
3. **全量口径纠正**：`find -name "*.png"` 数出 12,630，是因为其中 **1,260 个是同名目录**（导出失败后留下的 `<name>.png/` 资产目录，里面只有 `.raw` 存根 + json）。真实 PNG 文件是 **11,370 张**（与 `data/scan.json` 的 11,370 一致）。10,585 是 sqlite 里 Texture2D **资产数**，其中只有 7,268 个有 PNG，其余是 Sprite/立方体面/子资源或只有 `.raw`。
4. `tmp/texfull_src` 占 3.8 GB，是扁平副本；全量跑完可删。

**下一步**：全量 11,370 张（`tmp/texfull_src`）已起跑，报告 `out/p5/tex/run_full.json`。

## 2026-12-04 20:14  全量 11,370 进行中（进度采样，收工后本节补最终统计）

**做了什么**：20:02:11 起跑全量，源 `D:/Desktop/ExAstris/tmp/texfull_src`，报告 `out/p5/tex/run_full.json`，日志 `tmp/cmp/texfull.log`，不设 `EXA_TEX_LIMIT`。

**证据（进度采样，口径：日志 `Start importing` 行数 ÷ 2）**：

| 时刻 | 已处理 | 速率 | 说明 |
|---|---|---|---|
| 20:03:38 | 573 | ≈6.6 张/s | 启动后 87 s |
| 20:14:13 | 3,738 | ≈5.2 张/s（均 0.19 s/张） | Library 4.7 GB |

**结论（暂）**：日志 0 条 error/exception；按当前速率 ETA ≈ 20:40。失败数只能等 `run_full.json` 落盘后统计（Batch 把异常记进 rows，不打印到日志）。

**给别人留的坑**：无新增；ROOT 硬编码问题父代理已全局改写（commit `688baa95`）。

## 2026-12-04 21:08  全量 11,370 张完成：11,370/11,370 成功、0 失败、66.2 分钟；落地显存 19.17 GB，其中 15.48 GB 是 1,471 张光照图的 RGBAHalf

**做了什么**：
- 用 `out/p5/tex/scripts/stage_full.py` 把 `out/assets/{hot,apk}` 下 11,370 个 PNG 扁平化到 `tmp/texfull_src`（剥 `_<PathID>`、重名加 `dNNNN__` 前缀 2,377 个，`_Mask/_LMA` 等后缀保留），清单 `out/p5/tex/data/stage_full.json`。
- 全量导入（Batch 逐张走 `TextureImportSettings`，Standalone 覆盖块）：
  ```
  export EXA_TEX_SRC="D:/Desktop/ExAstris/tmp/texfull_src"
  export EXA_TEX_OUT="D:/Desktop/ExAstris/out/p5/tex/run_full.json"
  Unity.exe -batchmode -quit -projectPath D:/tools/test/texpipe_run \
    -executeMethod ExAstris.TexPipe.Batch.Run \
    -logFile "D:/Desktop/ExAstris/tmp/cmp/texfull.log"
  ```
- 统计脚本：`out/p5/tex/scripts/analyze_full.py`（报告汇总）、`tmp/vram_breakdown.py`（按格式拆显存）、`tmp/verify_meta.py`（逐 `.meta` 核对格式枚举）。

**证据**：
- `run_full.json`（1.9 MB）：`ok=11370 failed=0 totalMs=3972512`（**66.2 min**），单张 mean **0.349 s**、p50 0.267 s、p95 1.002 s、max 4.03 s（2048² `T_VIL_Box_003_DO`）。
- 日志尾：`[TEXPIPE] done ok=11370 failed=0 in 3972.6s`；日志 15 MB，0 条 error/exception。
- 格式分布（报告与 11,370 个 `.meta` 的 Standalone 块**逐张核对一致**）：**BC7 9,484 / BC4 386 / RGBAHalf 1,496 / BC5 4**；`.meta` 枚举值 25=BC7、26=BC4、17=RGBAHalf、27=BC5，0 个未识别，11,370/11,370 `overridden:1`。
- 角色：Color 9,396 / Mask 386 / Lightmap 1,471 / UI 88 / Vat 25 / Normal 4。
- 显存模型（按 mip 逐级，BC 16 B/4×4、BC4 8 B、RGBAHalf 8 B/px；ASTC 4×4/6×6 规则）：

| 格式 | 张数 | 像素 | 落地显存 | 同批 ASTC |
|---|---|---|---|---|
| RGBAHalf | 1,496 | 1.563 Gpx | **15.48 GB** | 0.88 GB |
| BC7 | 9,484 | 2.797 Gpx | 3.47 GB | 1.83 GB |
| BC4 | 386 | 0.351 Gpx | 0.22 GB | 0.23 GB |
| BC5 | 4 | ~0 | 0.00 GB | 0.00 GB |
| **合计** | 11,370 | 4.71 Gpx | **19.17 GB** | **2.94 GB（6.5×）** |

- 磁盘：`Assets/TexpipeRun` **3.9 GB**（PNG 副本+meta）、`Library` **27 GB**（导入产物/缩略图，可删）、`tmp/texfull_src` 3.8 GB；D 盘可用 813→**775 GB**。
- 失败抽样：**没有失败**（0），所以没有 5 个样本可抽样；额外检查了 0 尺寸行、0 条 `?` 详情、0 条非 override 行。

**结论**：
- 全量跑通、零失败，66.2 分钟；比 README 的 104 分钟估计快，因为均值 0.349 s/张（全量里小尺寸 UI/贴图占多数，p95 才 1.0 s）。
- **落地显存不是 README §4.1 的 6.27 GB，而是 19.17 GB**。差额全在 1,471 张光照图按规则走 RGBAHalf：单张 1024² 含 mip 10.5 MB，合计 15.48 GB。实测这些 PNG 是 1024² **8-bit RGBA**（IHDR：bitdepth=8/colortype=6），不是 HDR——RGBAHalf 对 8-bit 源没有精度收益，只有 8× 体积。
- 若光照图改 BC7（或 BC6H，同为 1 B/px），总显存 **19.17 → 5.74 GB**，正好落回 README §4.1 的 6.27 GB 量级；说明 §4.1 的 6.27 GB 估算**没有把光照图算进去**，两处口径需要统一。
- 法线只有 4 张（`_nrm` 0 张、`_n` 0 张、`_normal` 3 张），README 模型里的 BC5 1.22 Gpx 在本批 PNG 里不存在——正是 §2 说的 1,045 张待恢复缺失贴图（`_NormalTex` 1,193 等占大头）。所以本轮 BC5 基本没用上。

**给别人留的坑**：
1. **光照图格式要 B 域拍板**：RGBAHalf 15.48 GB vs BC7 2.05 GB（总 19.17→5.74 GB）。源是 8-bit LDR，建议 BC7 sRGB（要 HDR 语义就 BC6H）；改 `TextureImportSettings` 后重跑约 66 分钟。
2. **法线仍缺**：先做下一轮 1,045 张 `.raw` 回填再跑，否则法线会以 BC7 颜色格式落地（质量与体积都不对）。本轮按要求没碰恢复。
3. **口径链**：文件系统 `*.png` 12,630 = 11,370 个真 PNG + **1,260 个同名目录**（导出失败留下的 `<name>.png/`，内含 `.raw` 存根）；11,370 = 7,268 个 Texture2D + 2,747 个 Sprite + 1,341 个子资源/立方体面；10,585 = sqlite `asset` 表的 Texture2D 资产数；1,045 = 可恢复的缺失贴图（2,433 槽位 / 1,047 张去重 / 2 张真缺）。
4. **27 GB 的 `Library` 是缓存**，删了不影响 `out/` 里的报告；但 `Assets/TexpipeRun` 里的 `.meta` 是本轮唯一实物证据，核对完再删。场景工程 `D:/tools/test/scene/proj/ExportedProject/` 全程没动。
5. 本批 `.meta` 只存在于临时工程 `texpipe_run`；要让 PC 包真正生效，需要把这套 importer 设置应用到场景工程（别的域在做），不是复制这些 meta。
6. 质量验证：本轮只证明了导入成功与格式正确，**没有渲染对比**；画质依据仍是 README §3 的 PSNR 样本（BC7 41–46 dB）。要"眼见为实"得在场景里出图，属 A/B 域。

**下一步**：
- B 域定光照图格式；若改，我重跑（~66 min）。
- 下一轮恢复 1,045 张缺失贴图后补跑（新增约 1.2 Gpx 法线/地形混合）。
- 可选：把 `run_full.json` 的 rows 按资产路径反查（`stage_full.json` 里有 src→staging 映射），生成"哪些资产的贴图已就绪"清单给场景域。

## 2026-12-04 22:03  光照图改 BC7 后 8 分片重跑：11,370/0、墙钟 41.5 min、显存 19.17 → 5.26 GB；1,471 张 `_LMA` 全部 BC7（抽样 20/20 中）

**做了什么**：
- 改 `TextureImportSettings.PlanFor(Lightmap)`：`RGBAHalf` → `BC7`，`sRGB=false`、**`mipmaps=false`**、`streaming=false`，label `"BC7 lightmap"`（`out/p5/tex/scripts/TextureImportSettings.cs`，同时同步到模板工程 `D:/tools/test/texpipe_run/Assets/Editor/`，md5 `0414896f…` 两边一致）。
- 按父代理指定改用并行工具（不再用串行 Batch）：
  ```
  python work/texpipe_parallel.py --src tmp/texfull_src --jobs 8 \
         --out out/p5/tex/run_full_bc7.json
  ```
  工具从模板工程复制 8 个干净工程 `D:/tools/test/texpipe_shard0..7`，输入硬链接分片，跑 `BatchShard.Run`，最后合并。

**证据**：
- `out/p5/tex/run_full_bc7.json`：`ok=11370 failed=0`，`wallSeconds=2488.4`（**41.5 min**），`perTexture(cpu)=1.685s`，`wallPerTexture=0.219s`；8 个分片各 1,421–1,422 张、失败全 0。
- 单张日志：`[par] shard 0 exit=0 … ok=1422`。
- 逐 `.meta` 核对 11,370 个 Standalone 块：**BC7 10,955 / BC4 386 / RGBAHalf 25 / BC5 4**（BC7 = 原 9,484 + 1,471 光照图；RGBAHalf 只剩 25 张 VAT）。
- `_LMA` 专项：**1,471 张全部 `textureFormat: 25`、`sRGBTexture: 0`、`enableMipMap: 0`**，0 张漏改；随机抽 20 张 **20/20 BC7 命中**（清单见 `tmp/verify_bc7.py` 输出）。
- 显存（按 mip 逐级，光照图 BC7 无 mip）：

| 格式 | 张数 | 显存 |
|---|---|---|
| BC7 | 10,955 | 4.91 GB |
| BC4 | 386 | 0.22 GB |
| RGBAHalf（VAT） | 25 | 0.13 GB |
| BC5 | 4 | 0.00 GB |
| **合计** | 11,370 | **5.26 GB**（原 19.17，−72.6%；同批 ASTC 2.94，1.79×） |

- 磁盘：8 个分片工程约 +9 GB（D 盘可用 775→**766 GB**）；分片输入是硬链接，`tmp/texshards` 不额外占空间。

**结论**：
- 光照图改 BC7 生效且全量落地：显存 **19.17 → 5.26 GB**，与 README §4.1 的 6.27 GB 量级一致（差额来自本批法线缺失 + 光照图 mip 关闭）。
- 比预期 5.74 GB 低 0.48 GB：因为按指令把光照图 `mipmaps` 也关了（原设置其实是**开**的，`PlanFor` 默认 true、Lightmap 分支没显式关）。5.74 是我按"mip 开"算的数；要回到 5.74 就把 `plan.mipmaps` 改回 true（多花 0.48 GB，画质收益很小，建议维持关闭）。
- 并行墙钟 **41.5 min**，不是外推的 18 min：CPU 累计 `work=19,152 s`，折合 **1.685 s/张**，是串行（0.349 s/张）的 4.8 倍——8 个全新工程首建 Library、`Refresh` 一次性导入 1,422 张、8 实例争 CPU/磁盘都摊到每张上；但墙钟仍比串行 66.2 min 快 37%。

**给别人留的坑**：
1. **并行提速别按线性外推**：小样本（800 张）里每分片只有 100 张，启动成本占比不同；全量 1,422 张/分片实测 41.5 min。若要再快，得让 `BatchShard` 在 `StopAssetEditing` 前先写完设置（现在仍有一次全量 Refresh 再重导入），或减分片数到 4–6（CPU 已 20 核但 IO 是瓶颈）。
2. **光照图 mip 现在是关的**：与旧行为不同。如果场景里光照图会被缩略采样（远距离），需要重新评估；若发现接缝/闪烁，把 `plan.mipmaps` 打开重跑（41.5 min）。
3. 8 个分片工程 + 旧 `texpipe_run`（27 GB Library + 3.9 GB PNG）都在 `D:/tools/test/`，共约 40 GB 缓存，核对完可整体删；`tmp/texshards` 是硬链接目录，删了不影响源。
4. 法线仍是 4 张（1,045 张 `.raw` 未恢复），本轮按指令不做。
5. `.meta` 仍只在分片临时工程里；应用到场景工程由父代理协调 A 域，不在本域。

**下一步**：
- 若父代理接受"光照图 BC7 + 无 mip"，本轮即收工；否则改 `plan.mipmaps=true` 重跑。
- 下一轮：回填 1,045 张 `.raw` → 法线/地形混合补跑（新增约 1.2 Gpx，预计 5–8 min 全量增量）。
- 可选：用 `stage_full.json` 把 11,370 张的 `.meta` 按资产路径映射回 `out/assets`，给场景域一份"贴图已就绪"清单。

## 2026-12-05 11:05  缺失贴图其实是 1,831 个存根不是 1,045：两轮共恢复 1,826 张、法线 1,258 张落地（BC5 覆盖 4 → 1,262），4 张 PNG 无法表示

**做了什么**

- 第一轮（口径 = `out/p5/tex/data/missing.json`，1,045 个可恢复 pid）：新脚本 `work/tex_recover.py`。
  1. 在 `out/assets` 下按 `<TextureName>_<pid>.raw` 建存根索引（这批 **每个 pid 恰好 1 个存根**，全命中）；
  2. 每个 bundle 只 `UnityPy.load` 一次，自己取 `.resS` 的 bytes，按存根头里 `m_StreamData.offset/size` 切片 —— 不整包读内存、不复制 4 GB 副本，纯流式；
  3. `header_from_stub()` 手解析头（i32 nameLen + name、pad4、+8，再 `w/h/completeSize/stripped/fmt/mips`；`raw.find(b"archive:/")` 前 16 字节是 i64 offset、前 8 字节是 u32 size）—— 本作名字未对齐，typetree 会漂移；
  4. `decode_texture()`：ASTC 48–53 / BC1/3/4/5/7 / RGBA32 / RGB24 / **R8(63)** / RGBAHalf，先补齐到块整数倍 → 解码 → 裁切 → **垂直翻转**（`texture2ddecoder.decode_astc` 返回 BGRA）；
  5. 输出到**存根同目录** `out/assets/<hot|apk>/<资产目录>/<TextureName>_<pid>.png` —— 与导出器布局一致，`stage_full.py` 直接 glob 得到；
  6. 8 进程池按 bundle 分片，每张写 ok/失败原因/尺寸/格式/alpha/rgb 统计进 `out/p5/tex/run_recover.json`，**无静默跳过**。
- 第二轮（关键发现）：全树重扫 `T_*_<pid>.raw` 发现 **1,831 个纹理存根**，而 `missing.json` 只覆盖 1,045 —— 原因是它只走 `<material>.mat/` 目录建的，**另外 785 个存根藏在 `.prefab/`、`.anim/`、`.fbx/`、`.tga/` 等目录里**，里面大量是角色/怪物法线（`T_npc_*_NRM`、`T_boss_*_NRM`、`T_hero_*_N`）。为此给同一脚本加 `--stubs` 模式：`inventory_stubs()` 全树建索引，判据「pid 无 PNG **且** 同名 PNG 在别的 pid 下也不存在」（即按内容判缺，避开 hot/apk 重复），bundle 从 `out/p2/exastris.sqlite` 取。产物 `out/p5/tex/run_recover_extra.json`。
- 失败件定性：对 `header unparsed` 的记录用 UnityPy 查序列化对象类，写 `objectClass` / `outOfPngScope`，并把原因改写成 `... (PNG cannot represent a Texture3D)` 这种人能看懂的话。
- 抽样与证据：`work/tex_sample_normals.py`（固定种子 20261205）从**两轮合并的 1,258 张法线**里抽 20 张写 `out/p5/tex/data/normal_sample20.json`，并出 6 图拼版 `out/p5/tex/recover_normal_sample.png`（alpha 强制 255，否则全透明法线看图是白板）。
- 另有 `out/p5/tex/data/recover_totals.json`（两轮合并汇总）、`out/p5/tex/data/recovered_slots.json`（每张恢复贴图 → 材质/槽位反查，仅第一轮口径）。
- 纪律：本轮只写 `work/tex_recover.py`、`work/tex_sample_normals.py`、`out/assets/**`、`out/p5/tex/**`、本 DEVLOG；场景工程、`p4native`、`tt_*`、`mats_array.py`、`BuildScene2.cs` 都没碰。

**证据**

- 第一轮：**recovered 1,045 / 1,045，failed 0**，`wallSeconds=44.4`（8 workers，0.262 s/张）；格式 ASTC 6×6 1,006、ASTC 4×4 34、RGBA32 4、RGB24 1；角色 Normal 834 / Mask 167 / Color 27 / Vat 15 / UI 2；落盘 1,045 个唯一路径、尺寸与头 100% 一致、**1.08 GB**。
- 第二轮：**781 / 785 成功、4 张不可表示**，79.2 s；格式 ASTC 6×6 750、ASTC 4×4 23、RGBA32 3、RGBAHalf 3、RGB24 1、R8 1；角色 Normal 424 / Mask 305 / Color 34 / Vat 10 / UI 12。
- 两轮合并：**1,826 张成功 / 4 张不可表示 / 0 张"未知原因失败"**，PNG 共 **1.74 GB**；角色 Normal **1,258** / Mask 471 / Color 58 / Vat 25 / UI 14；像素 Normal 1,209.3 Mpx、Mask 276.1、Color 27.5、Vat 15.8、UI 13.1；alpha 全 0 共 524 张（BC5 不读 A，属正常数据）。
- 存根总账（全树精算）：**1,831 个纹理存根 → 1,826 个有 PNG、1 个内容已在别的 pid 下（`T_C00_Train_Inside_Floor_002_01_Mask`）、4 个不可能出 PNG**；另有 1 个材质引用（`PathID_7120165424293534332`，`M_UI_Core` 的 `_Mask`）**连存根、bundle、sqlite 记录都没有**，属素材本身不存在于已解包数据里。总账明细见下方"结论"。
- 解码正确性：`--selftest 13` 用同一套解码路径去解**本来导出成功**的 13 张，与现成 PNG 逐像素比，**maxDiff ≤ 1、meanDiff 0.111**（差异只来自 PNG 量化）；另 7 个样本按 skipped 记（对象不在 sqlite 记录的 bundle 里，属共享 bundle，不是解码失败）。
- 权威分类（`python out/p5/tex/scripts/stage_full.py --dry-run`，口径 = `TextureImportSettings.Classify`）：

| 角色 | 恢复前 | 第一轮后 | **两轮后** | 两轮增量 |
|---|---|---|---|---|
| Color | 9,396 | 9,423 | **9,454** | +58 |
| Normal | **4** | 838 | **1,262** | **+1,258** |
| Mask | 386 | 553 | **857** | +471 |
| Vat | 25 | 40 | **50** | +25 |
| Lightmap | 1,471 | 1,471 | **1,471** | 0 |
| UI | 88 | 90 | **102** | +14 |
| **合计** | **11,370** | 12,415 | **13,196** | **+1,826** |

  staged 13,196（唯一 clean 名 10,817，重名加 `dNNNN__` 前缀 2,379）。
- **BC5 应覆盖 1,262 张**（staging 口径；脚本按名字自算 1,258，差的 4 张是原本就有的旧法线），法线像素 1,209.3 Mpx → **BC5 约 1.21 GB 显存**。恢复件总显存约 1.65 GB（Normal 1,209 + Mask 276 + Color 27 + Vat 126 + UI 13 MB），全站估算 **5.26 → 约 6.9 GB**（Vat 若修掉下面第 5 条的子串 bug，可再省约 80 MB）。
- 抽样 20 张法线（跨两轮、按面积降序）：

| 贴图 | 尺寸 | 源格式 | alpha | rgb均值 | rgb标准差 | 判定 |
|---|---|---|---|---|---|---|
| T_C01_Blocking_001_06_NRM | 1024² | ASTC 6×6 | 全 0 | 157.8 | 52.0 | OK |
| T_C01_Lichtblick_001_02_NRM | 1024² | ASTC 6×6 | 全 0 | 122.4 | 13.6 | OK |
| T_C02_FarRock_002_01_NRM | 1024² | ASTC 6×6 | 全 0 | 150.3 | 42.0 | OK |
| T_C02_SunwindHarbor_Wings_end_NRM | 1024² | ASTC 6×6 | 0..255 | 115.3 | 38.0 | OK |
| T_C02_Tree_002_01_NRM | 1024² | ASTC 6×6 | 全 0 | 142.7 | 40.4 | OK |
| T_C02_WhiteWallDamaged_001_09_NRM | 1024² | ASTC 6×6 | 全 0 | 162.5 | 49.3 | OK |
| T_C03_Boss_Vine_001_02_NRM | 1024² | ASTC 6×6 | 全 0 | 145.3 | 30.7 | OK |
| T_C03_Grass_03_NRM | 1024² | ASTC 6×6 | 全 0 | 157.0 | 54.0 | OK |
| T_C03_MainCityTown_Road_001_01_NRM | 1024² | ASTC 6×6 | 0..70 | 153.8 | 41.3 | OK |
| T_C03_MainCityTown_Wall_02_NRM | 1024² | ASTC 6×6 | 0..90 | 157.5 | 52.1 | OK |
| T_npc_f_1001_hair_N | 1024² | ASTC 6×6 | 全 255 | 168.5 | 61.1 | OK |
| T_npc_m_1003_2_body_NRM | 1024² | ASTC 6×6 | 0..255 | 143.5 | 43.5 | OK |
| T_npc_m_1004_face_N | 1024² | ASTC 6×6 | 全 255 | 168.8 | 60.9 | OK |
| T_npc_m_1009_5_wp_NRM | 1024² | ASTC 6×6 | 0..204 | 147.9 | 40.8 | OK |
| T_C02_SandRock_054_01_NRM | 512² | ASTC 6×6 | 全 0 | 141.3 | 27.0 | OK |
| T_Vehicle_Prop_02_NRM | 512² | ASTC 6×6 | 0..255 | 144.0 | 28.9 | OK |
| T_C01_DecorativeDecal_008_01_NRM | 512×256 | ASTC 6×6 | 全 0 | 138.0 | 35.6 | OK |
| T_Fluorite_N | 256² | ASTC 6×6 | 全 255 | 156.4 | 50.6 | OK |
| T_MagnetGold_N | 256² | ASTC 6×6 | 全 255 | 169.3 | 75.5 | OK |
| T_Star_Blue_002_NRM | 256² | ASTC 6×6 | 全 0 | 115.5 | 47.0 | OK |

  **20/20 判定 OK**：rgb 标准差 13.6–75.5（无全平图），黑像素占比 < 1e-3、白像素占比 < 1e-3（黑/白比按 `max(rgb)<8` 与 `min(rgb)>247` 计）；拼版目视全是标准淡紫/青色法线 —— 岩壁裂纹、布纹褶皱、城墙砌块、机械圆盘、树皮、开裂白墙都清清楚楚。
- 法线几何：817 张按名字 `_nrm` 的法线里 `normalLenMean` p50=0.565、p95=0.931 —— B 通道**不是**单位化 z（移动端常见的「RG 存 x,y、shader 重建 z」），**BC5 只取 R,G 正好兼容**，不必换格式。

**结论**

- 恢复结果：**1,826 / 1,831 个存根出 PNG，0 个原因不明的失败**。4 张不可表示 + 1 张内容已在别处 + 1 个空引用，逐条列明：

| 未恢复项 | 类型 | 原因 |
|---|---|---|
| T_Lut | Texture3D | `.cube` 体积 LUT，单张 PNG 表示不了 |
| T_railwaystation_LUT_D_2.Frame | Texture3D | 同上 |
| T_NexusCentralJadePillar_001_Noise | Texture3D | 体积噪声，同上 |
| T_Footprint_Characters_Mask | Texture2DArray | 纹理数组，PNG 一张只能存一层 |
| T_C00_Train_Inside_Floor_002_01_Mask | Texture2D | **不缺**：同名内容已由另一个 pid 导出（`--stubs` 判据按内容判缺，主动跳过） |
| PathID_7120165424293534332 | ? | `M_UI_Core._Mask` 引用的资产**无存根、无 bundle、sqlite 无记录**，已解包数据里根本没有 |

- 任务描述与实际布局的差异（原样记录）：`out/assets` 下 1,260 个 `*.png` 目录里**只有 16 个**含 `.raw` 存根，其余 1,244 个是导出成功的源路径目录；1,045 个目标 pid **本来就不存在同名 `<texture>_<pid>.png` 目录、也没有任何已导出 PNG**（冲突 0），所以"覆盖同名目录"实际是纯新增，没有覆盖动作、也就没有丢数据风险。只有 10 个存根位于形如 `t_normal002_00.png/` 的 apk vfx 源路径目录里（写入后就落在那些目录里，目录也因此从"空壳"变成"有 PNG"）。
- 口径校准：真正的缺口是 **1,831 个存根**而不是 1,045 —— `missing.json` 漏掉了 785 个不在 `.mat` 目录下的存根，其中 424 张是法线。这两轮的合计才把法线从 4 张补到 1,262 张。
- 恢复口径已被证明不是"看起来像"：13 张已导出贴图逐像素复现（maxDiff 1），说明恢复件与原 11,370 张是同一套像素约定（含垂直翻转）。

**给别人留的坑**

1. **多进程里必须 `import exa_ab; exa_ab.install()`**：否则每个 worker 报 `Unknown compression! flag: 5, compression flag: 5`（本作 `.ab` 是改版 LZ4），第一次全量因此 0/1045 全失败。`work/tex_recover.py` 已在模块级装好。
2. **别用系统 python**：默认 3.14，`pylibs/texture2ddecoder.cp312-win_amd64.pyd` 导不进来。要用 `C:/Users/ASUS/.dsh/dsh-runtimes/dsh-primary-runtime/dependencies/python/python.exe`（3.12 + numpy + Pillow 12.3）。
3. **导出 PNG 是上下翻转的**：UnityPy 导出走 `parse_image_data(..., flip=True)`；同一张不翻与现成 PNG 最大差 109、翻完最大差 1。恢复必须 `FLIP_TOP_BOTTOM`，否则法线 V 方向整体反、光照全错。
4. **alpha=0 是正常数据，别"修"成 255**：524 张恢复件 alpha 全 0，既有 PNG 里也有 4% 是全 0；BC5 根本不读 A，硬填会偏离导出器。
5. **分类器有两个历史 bug，恢复后被放大，建议父代理定夺**（改 `TextureImportSettings.Classify` 会动整个 13,196 张的导入计划，本轮按纪律没动）：
   - `if "vat" in f` 用**子串**：`Elevator` / `Cultivating` 都含 "vat"，把一批法线和遮罩塞进 Vat → RGBAHalf（约 126 MB 而不是 25 MB）。真正的 VAT 贴图叫 `T_AnimTexture*`（10 张，喂 `_VATTexture` 槽位，76 个槽），名字里没有 "vat"，反而落进 Color → BC7 **有损**，顶点动画被量化，风险比多花显存大。
   - 该判断还排在 Normal 之前：`T_Normal001_00`/`T_Normal002_00` 等 9 张 VFX 贴图名字以 `T_Normal` 开头被判定 Normal → BC5，但槽位是 `_BaseMap`（假光照/扭曲用），BC5 会丢 B 通道。
   - 若同意，最小修法：Normal 判定提到 Vat 之前 + Vat 改 `f.endswith(("_vat", "_vattexture"))` 或按槽位 `_VATTexture` 判。
6. **Texture3D / Texture2DArray 这类东西不要硬塞 PNG 管线**：它们的存根头布局和 Texture2D 不一样（`header unparsed` 就是这么来的），要先看 UnityPy 类型再决定用 EXR 体积 / 扁平切片，别当普通贴图重试。
7. `out/p5/tex/scripts/texsrc.py`、`recover_check.py` 里的 `ROOT` 还指着已废弃的 `D:\harnessworking\exastris`（旧目录只剩空 tmp），下次谁用谁改。

**下一步**

- 重新 `stage_full.py`（不加 `--dry-run`）把 13,196 张拷进 `tmp/texfull_src`，再跑 `work/texpipe_parallel.py --jobs 8`。按上轮 0.219 s/张外推约 **48 min**（+1,826 张），显存 5.26 → 约 6.9 GB，磁盘 +1.74 GB 输入。
- 落地后按 `.meta` 抽查：**Normal 应为 1,262 张 BC5**（修掉 Vat 规则会变），Mask 857 张 BC4，Vat 50 张 RGBAHalf，其余 BC7。
- 建议先让父代理拍板坑 5 的 Vat 规则再开跑，否则又是一轮 48 min 重导。VAT（`T_AnimTexture*`）是否必须 RGBAHalf，要看 A 域角色/特效材质是否真按顶点动画采样 —— 需要那边确认。
- 3 张 Texture3D（两张 LUT、一张翡翠柱噪声）如果场景里确实在用，需要单独的体积贴图导出路径（EXR 序列 + Unity Texture3D 导入），不在本 PNG 管线能力内。

> 口径提示：本节所有角色/显存数字是**分类器修复之前**的口径（Normal 1,262 / Vat 50 / 无 Vfx）。2026-12-05 11:20 修完分类器后为 **Normal 1,270 / Mask 866 / Vat 13 / Vfx 11 / Color 9,463**，以 11:20 那节为准；恢复出的 PNG 文件本身没有变。

## 2026-12-05 11:20  分类器修复：Vat 不再按子串、Normal 提前、T_NormalNNN 归 VFX；13,196 张 Normal 1,262→1,270、Vat 50→13、显存 −226 MB；全量导入按父代理要求暂缓

**做了什么**

- 改 `Classify`（三份必须一致，md5 `2255c23e8920284037f6deb41248bc3d`）：
  - `out/p5/editor/TextureImportSettings.cs`
  - `out/p5/tex/scripts/TextureImportSettings.cs`（同内容副本）
  - `D:/tools/test/texpipe_run/Assets/Editor/TextureImportSettings.cs`（并行工具的分片模板，必须同步，否则延迟跑的分片还是老规则）
- 新判定顺序：`Lightmap → VFX(T_NormalNNN) → Normal → Vat → Mask(/T4M) → UI → VFX(path) → Color`
  1. **Normal 提到 Vat 之前**：`_NRM` 名字不再被 `"vat"` 子串先截走；
  2. **Vat 不再用子串**：改成 `endswith("_vat")` / `endswith("_vattexture")` / `startswith("t_animtexture")`（用 `StringComparison.Ordinal`）；真正的 VAT 是 `_VATTexture` 槽位那 13 张 `T_AnimTexture*`，名字里根本没有 "vat"；
  3. 新增 `IsVfxNormalDistortion()`：`t_normal` + 数字开头 → `Vfx`（BC7）。这批真名 `T_Normal001_00`/`T_Normal002_00`/… 共 11 张，源目录在 `artres/vfx/fx_textures/`，却被 `file.Contains("_normal")` 判成法线塞进 BC5，B 通道直接丢；
  4. 顺带修了 `T_AnimTexture_UI_1`（以前落 Color→BC7）。
- 同步改 Python 镜像（两边必须逐字同规则，否则统计和导入会打架）：`out/p5/tex/scripts/stage_full.py:classify()`、`work/tex_recover.py`、`work/tex_sample_normals.py`。
- 同步更新 `out/p5/tex/README.md` §1.4 规则表（旧表还写着「VAT = 名字含 vat」「光照图 RGBAHalf」）。
- 新脚本 `work/tex_role_stats.py`：镜像 `stage_full.py` 的 clean-name / `dNNNN__` 重名前缀逻辑，读 PNG 头拿尺寸，按 `PlanFor` 的格式给每个角色算像素和显存，**同时跑旧规则和新规则**，输出 `out/p5/tex/data/role_stats.json`；迁移明细 `data/role_moves.json`；显存三方对比 `data/vram_compare.json`；尺寸缓存 `data/png_sizes.json`。
- **没有重解码任何图**：PNG 一张没动，变的只是"每张按什么格式导"。

**证据**

- 张数改前/改后（`stage_full.py --dry-run` + `tex_role_stats.py` 两路一致）：

| 角色 | 改前 | 改后 | Δ | 改前显存 | 改后显存 |
|---|---|---|---|---|---|
| Normal（BC5） | 1,262 | **1,270** | +8 | 1,612.5 MB | 1,630.0 MB |
| Mask（BC4） | 857 | **866** | +9 | 417.9 MB | 420.4 MB |
| Vat（RGBAHalf） | 50 | **13** | −37 | 270.5 MB | **2.2 MB** |
| Vfx（BC7） | 0 | **11** | +11 | 0 | 2.0 MB |
| Color（BC7） | 9,454 | **9,463** | +9 | 3,935.6 MB | 3,955.7 MB |
| Lightmap（BC7 无 mip） | 1,471 | 1,471 | 0 | 1,544.8 MB | 1,544.8 MB |
| UI（BC7） | 102 | 102 | 0 | 68.5 MB | 68.5 MB |
| **合计** | **13,196** | **13,196** | 0 | **7,849.8 MB** | **7,623.7 MB** |

  **净显存 −226.1 MB（−2.9%）**，主要是 Vat 从 50 张 271 MB 掉到 13 张 2.2 MB。
- 谁动了（`data/role_moves.json`，共 74 张，逐条可查）：

| 迁移 | 张数 | 典型 |
|---|---|---|
| Vat → Normal | 19 | `T_Elevator_002_NRM`、`T_C02_Lighthouse_Elevator_002_NRM`、`T_Cultivating_002_NRM`、`T_C02_Vat_001_01_NRM` |
| Vat → Mask | 9 | `T_C01_B2_Elevator_001_02_Mask`、`T_C02_SH_Warehouse_Elevator_001_01_01_Mask` |
| Vat → Color | 22 | `T_Elevator_003_DO`、`T_C01_Cultivating_001_DO`、`diary_C01_Activator_image_1`、`Reflection Prebe_MainCity_Hall_Elevator_Ref` |
| Normal → Vfx | 11 | `T_Normal001_00`、`T_Normal109_00_UC`、`T_Normal105_00` … |
| Color → Vat | 13 | `T_AnimTexture`、`T_AnimTexture_2`、`T_AnimTexture_Circle_1`、`T_AnimTexture_HitLine_3`、`T_AnimTexture_UI_1` |

  即"`Elevator` / `Cultivating` / `Activator` / `Vat` 道具被当成顶点动画"这一类误判全部清掉，19 张法线回到 BC5、9 张遮罩回到 BC4、22 张颜色回到 BC7。
- 显存模型校准：同一套公式算**改前 11,370 张**（`data/vram_compare.json` 的 `baselineMB`）得 **5,872.6 MB**，与上一轮实测 **5.26 GB** 差 9%（我没算 Unity 的 streaming/小块对齐）。所以公式数要 ×0.918 才接近实测：**13,196 张新规则 ≈ 6,998 MB ≈ 6.83 GiB**（公式值 7,623.7 MB）。下表统一用"公式值"对比，和实测换算请乘 0.918。
- C# 侧没法在本机编译验证（Unity 在 A/B 手上），已做的是：三份文件 md5 全等、`StringComparison.Ordinal` 统一、`file.Length` 越界保护；Python 镜像的输出与 `--dry-run` 的分类计数逐角色完全一致（`Color 9,463 / Mask 866 / Normal 1,270 / Lightmap 1,471 / Vat 13 / Vfx 11 / UI 102`）。**C# 真正生效要等延迟跑那一刻**，届时以 `.meta` 计数为准。

**结论**

- 父代理要的三条都落了：Normal 提前 ✅、Vat 不用子串 ✅、真 VAT（`T_AnimTexture*`）留 RGBAHalf ✅；额外把 `T_NormalNNN` 这批 VFX 从 BC5 里救出来。
- 代价是 Normal +8、Mask +9、Color +9、Vfx +11，Vat −37，整体显存反而 **−226 MB**。数字变了，但变成对的了。
- 全量导入**没有跑**（按父代理要求，A/B 两域正在同盘跑 Unity 出图）。下面命令备好，等叫。

**给别人留的坑**

1. **`--reuse` 千万不要用**：`work/texpipe_parallel.py` 只有在**不传** `--reuse` 时才会 `rmtree` 旧分片工程、从模板 `D:/tools/test/texpipe_run` 重新拷。用了 `--reuse`，8 个分片还是上次的老 `TextureImportSettings.cs`，分类修复**静默失效**（跑完看起来一切正常，Normal 还是 1,262）。模板工程这次已同步到 md5 `2255c23e…`。
2. 三份 `TextureImportSettings.cs` 必须同时改：`out/p5/editor/` 是母本、`out/p5/tex/scripts/` 是随管线走的分发副本、`texpipe_run/Assets/Editor/` 是分片模板。漏一份就出现"统计一套、导入另一套"。
3. Python 镜像（`stage_full.py:classify`）和 C# 必须逐字同规则。这次加了两处特判（`t_normal`+数字、`t_animtexture` 前缀），以后改规则记得两边一起改，`work/tex_role_stats.py` 的对比表就是用来抓这种漂移的。
4. 显存公式比实测高约 9%（mip/对齐），别拿公式数直接对账；要对账用 `.meta` 逐张统计。
5. `T_AnimTexture*` 一共 13 张（其中 10 张确实在 `_VATTexture` 槽，另 3 张是 VFX 翻页图 `HitLine_3/4`、`UI_1`），按父代理口径全给 RGBAHalf，代价只有 2.2 MB，不用纠结。

**下一步（等父代理叫，别自己开跑）**

一键复现命令（工作区根目录 `D:/Desktop/ExAstris`）：

```bash
# 0) 分类器已改好；这一步只是把 13,196 张 PNG 拷成扁平名（约 27 s，+5.8 GB 磁盘）
"C:/Users/ASUS/.dsh/dsh-runtimes/dsh-primary-runtime/dependencies/python/python.exe" \
    out/p5/tex/scripts/stage_full.py --out tmp/texfull_src

# 1) 全量导入（8 分片并行，不要加 --reuse！）
"C:/Users/ASUS/.dsh/dsh-runtimes/dsh-primary-runtime/dependencies/python/python.exe" \
    work/texpipe_parallel.py --src tmp/texfull_src --jobs 8 \
    --out out/p5/tex/run_full_v2.json
```

预估（按上轮实测 0.219 s/张外推）：

| 项 | 数值 |
|---|---|
| 耗时 | **约 48 min**（13,196 × 0.219 s = 2,890 s；上轮 11,370 张 41.5 min） |
| 显存 | 公式 7,623.7 MB，换算实测口径 **约 6.83 GiB**（上轮 5.26 GB） |
| 磁盘 | 输入 5.76 GB（其中新增 1.74 GB）+ 8 个分片工程约 9 GB（跑完可删）；分片输入是硬链接不额外占 |
| 期望 `.meta` 计数 | **BC5 1,270 / BC4 866 / RGBAHalf 13 / BC7 11,047**（Color 9,463 + Lightmap 1,471 + Vfx 11 + UI 102） |
| 文件数 | 13,196（唯一 clean 名 10,817，重名前缀 2,379） |

- 跑完先核 `.meta` 四类计数对不对，再看 A 域场景里 `Elevator`/`Cultivating` 那批法线是不是真的出细节了（这是本次修复最直接的肉眼验收点）。
- 3 张 Texture3D（两张 LUT、一张翡翠柱噪声）+ 1 张 `Texture2DArray`（脚步贴花）仍无 PNG，需要独立体积/数组导入路径，不在这轮范围。
- 等导入窗口：A/B 域 Unity 跑完后知会，再开 48 min。

<!-- 追加格式：
## YYYY-MM-DD HH:MM  <一句话结果>

**做了什么**：
**证据**：
**结论**：
**给别人留的坑**：
**下一步**：
-->

## 2026-12-05 13:12  全量 13,196 张导入完成：0 失败、四类格式与预估完全一致

**做了什么**：
1. `stage_full.py --out tmp/texfull_src`：13,196 张真 PNG 全部落到平铺目录（唯一 clean 名 10,817，重名前缀 2,379），0 错误。
2. 第一次按 `texpipe_parallel.py --jobs 8` 跑：8 个 Unity 同时启动，**全部 exit=-1 崩溃**（Windows 事件日志 0x40000015 STATUS_FATAL_APP_EXIT，KERNELBASE）。原因是本机只有 15.6 GB 内存，单分片实测峰值 **1.66–1.76 GB RSS**，8 个并发 ≈14 GB，直接 OOM。
3. 改写 `work/tex_wave.py`（同样的分片/报告格式，加了波浪并发 + 每分片峰值 RSS 遥测 + 按可用内存自动收缩并发数），分 4 波（2/2/2/1）跑完，**0 失败**。

**证据**：

| 项 | 数值 |
|---|---|
| ok / failed | **13,196 / 0** |
| 实际耗时 | wall **2,342.6 s = 39.0 min**；CPU 累计 4,567.2 s = 76.1 min |
| 单张 | CPU 0.346 s/张，wall 0.178 s/张 |
| 分片峰值 RSS | 1.66–1.76 GB/分片 |
| 各分片 ok | 1650×4 + 1649×4 = 13,196（0 失败，无跳过） |

四类 `.meta`（**全量普查**，不是抽样，`work/tex_count_metas.py`）：

| 格式 | 实测 | 预估 | 偏差 |
|---|---|---|---|
| BC5 (Normal) | **1,270** | 1,270 | 0 |
| BC4 (Mask) | **866** | 866 | 0 |
| RGBAHalf (Vat) | **13** | 13 | 0 |
| BC7 (Color+Lightmap+UI+Vfx) | **11,047** | 11,047 | 0 |

BC7 拆分：Color 9,463 + Lightmap 1,471 + UI 102 + Vfx 11 = 11,047。
全量 13,196 张里 **textureFormat 不一致 0 张、sRGB 不一致 0 张、enableMipMap 不一致 0 张**。

抽样 30 张（每类 ≥3：Normal 5 / Mask 4 / Lightmap 5 / Vat 3 / Color 5 / UI 4 / Vfx 4），
逐张核对 Standalone 的 `platformSettings[buildTarget=Standalone].textureFormat`：
Normal→BC5(27)、Mask→BC4(26)、Vat→RGBAHalf(17) 且 point filter(0)、Lightmap→BC7(25)+sRGB 0+mips 0、
Color/UI/Vfx→BC7(25)+sRGB 1+mips 1 —— **30/30 全对**。
证据：`out/p5/tex/sample_meta_30.json`、`out/p5/tex/meta_format_census.json`、`out/p5/tex/meta_samples/`（30 份 .meta 原件）。

报告里每行的 detail 也是自证据，例如：
`Map_C00_POI_AccidentPoint_Env_LMA15_final.png | BC7|srgb=False|mips=False|stream=False|max=1024|override=True`
`T_AnimTexture_4.png | RGBAHalf|srgb=False|mips=False|stream=False|max=256|override=True`（128×256）

**磁盘**：
- 输入 `tmp/texfull_src` = **5,488.7 MiB（5.76 GB 十进制）**，13,196 文件；与预估 5.76 GB 一致。
- `out/p5/tex`（报告+证据）= 55.8 MiB。
- 8 个分片工程 `D:\tools\test\texpipe_shard*` 实测合计 **22,946 MiB ≈ 22.4 GiB**（比预估 9 GB 大，BC7 压缩后的 Library 每片约 2.9 GB）。跑完已删；`tmp/texshards` 同时删除。删前 D: 用 191 G，删后 169 G（本轮净增约 **-3 G**，因为回收的老分片/临时物比新增还多）。

**结论**：13,196 张全部按计划导入，四类计数与预估零偏差，失败 0；上一轮的 `vat`/`Normal` 分类修复在全量上成立（`T_NormalNNN_*` 归 VFX→BC7，`Elevator`/`Cultivating` 不再被吞成 Vat）。
**给别人留的坑**：
- **别再用 `--jobs 8` 裸跑**，本机内存撑不住；用 `work/tex_wave.py --wave 3`（脚本会按可用内存自动降到 2）。
- `texpipe_parallel.py` 里 0.219 s/张 的期望值偏乐观：全量实测 CPU 0.346 s/张。
- 分片工程必须整目录重建，`--reuse` 会静默沿用旧 `.cs`/旧 Library。
**下一步**：A 域场景工程里挂同一份 `TextureImportSettings.cs` 做真实导入，然后肉眼验 `Elevator`/`Cultivating` 法线细节。
