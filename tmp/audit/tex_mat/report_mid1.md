
### 1.4 分类汇总（按"为什么成了 Auto"）+ 节省估算

【事实】按到达批次分 4 组、按期望格式分 3 类，两组口径如下（逐张见 §1.3）：

| 组 | 张数 | 贴图 | 当前字节 | 期望格式 | 目标字节 | 可省 | 占当前 |
|---|---|---|---|---|---|---|---|
| A `T_Rock_HLOD_*_FullFac_D(_T2)` 512²，14:13 到 | 49 | 崖壁 HLOD 反照率/radiance | 51,380,175 | BC7 | 17,128,048 | **34,252,127** | 66.7% |
| B `T_C00_Train_*` 1024²，14:17–18 到 | 4 | 车厢地板/窗/外壳 | 20,971,515 | BC7 | 5,592,512 | **15,379,003** | 73.3% |
| C `*_Mask` 1024²，17:27 到 | 5 | 贴花/渗漏/吊车遮罩 | 20,971,515 | BC4 | 3,495,320 | **17,476,195** | 83.3% |
| D `T_C01_ExternalWallMixedBrushing_002_13_T4M_NRM` 1024²，17:46 到 | 1 | T4M 法线 | 5,592,404 | BC5 | 1,398,128 | **4,194,276** | 75.0% |
| E `T_C01_MixedBrushing_001_02_D`(256²)、`T_brush_02_D`(128²)，17:27 到 | 2 | 笔刷图 | 415,059 | BC7 | 218,560 | **196,499** | 47.3% |
| **合计** | **61** | — | **99,330,668（99.33 MB / 94.7 MiB）** | — | **27,832,568（27.83 MB）** | **71,498,100（71.5 MB / 68.2 MiB）** | **72.0%** |

**结论（事实）**：这 61 张压掉后包体从 **464,667,222 B → 约 393.17 MB**（-15.4%）。贴图目录 `Assets/Textures` 从 265.4 MB 降到约 193.9 MB，该目录"Auto 占 37.43%"归零。

【推断·口径说明】① 目标字节按"带完整 mip 链"估；但 C 组 5 张实测包内只有 base 层（4,194,303 B，`.meta` 却是 `mip=1`），若真实是不带 mip，则 BC4 目标应为 524,288 B/张，总节省会再多约 **0.87 MB**。② A 组 512² 的包内字节是 1,048,575（=1 MiB −1），tsv 口径统一比整数少 1 B，不影响结论。③ 不含 `Assets/LMA`（133 张 lightmap 已 BC7）与 `Assets/Sky`（sky_pano 等）。

### 1.5 任务①的补丁清单

> 只写清单，不执行。规矩：`Assets/Editor/BuildMapScene2.cs`、`ShowScene.cs` 由主线程独占（WORKPLAN §1），本清单里涉及它们的条目**由主线程应用**。

| # | 文件 : 行 | 改什么 | 影响面 | 怎么验证 |
|---|---|---|---|---|
| **A-1** | 运行入口：`Assets/Editor/ApplyTexRoles.cs:62 Run()`（batchmode `-executeMethod ApplyTexRoles.Run`，日志 `tmp/cmp/texroles.log` 同款） | **重跑一次**。它已经与 `EXPECT` 逐条一致（`Configure()`：lightmap→BC7/1024/无mip/Clamp、normal→`NormalMap`+BC5、mask→BC4、vat→RGBAHalf+Point、color/ui/vfx→BC7+sRGB；全部 `SetPlatformTextureSettings(overridden=true)`），不需要改代码。 | 磁盘 **209 张**全部 Auto → 显式 override；其中 **61 张入包**，字节 99.33 MB → 27.83 MB。 | 重跑后 `python tmp/audit/tex_mat/s1_auto.py`，`a1_auto.tsv` 里 `fmt == -1` 的行数必须 **0**；再 build 后重出 `packed_h7_1.tsv` 与新包逐条比字节。 |
| **A-2** | `Assets/Editor/TextureImportSettings.cs:473` | `if (!p.Contains("/artres/") && !p.Contains("/res/")) return;` → 增加 `&& !p.Contains("/textures/")`（即 `Assets/Textures/` 也走 `TextureImportSettings.Apply`）。这是**防复发**的唯一一处：以后任何脚本往 `Assets/Textures` 拷 PNG，Unity 建 `.meta` 时就会自动套计划。 | 未来所有新增贴图；对现有 651 张无副作用（已 override 的 `Apply` 幂等）。 | 拷一张新 PNG 进 `Assets/Textures`，等导入完查 `.meta` 的 `platformSettings` 是否 `overridden: 1`。 |
| **A-3** | `Assets/Editor/BuildPlayer.cs:20 public static void Run()`（构建前） | 加一段守卫：遍历 `Assets/Textures` 所有 `TextureImporter`，若有 `!GetPlatformTextureSettings("Standalone").overridden` 且该贴图确实被场景/材质引用，就 `Debug.LogError` + `EditorApplication.Exit(1)`，**不许静默出包**。可复用 `BuildMapScene2.cs:477-481 LmPageImported()` 的判据写法（那一段已经在给 LMA 页做同样的事）。 | 把"漏压"从"靠人记得"变成"构建失败"。 | 故意把一张 `.meta` 的 `overridden` 改回 0，构建应报错退出；恢复后构建通过。 |
| **A-4**（可选，治本） | `work/cliff_import.py`（导出后拷贝）、`work/tex_recover.py`（恢复后 stage） | 这两个脚本把 PNG 拷/写到工程时**只拷 PNG、不带 `.meta`**，是 14:13 与 17:27 两批 Auto 的直接来源。改成"拷完立刻调用 A-1 的 apply"，或在 stage 时把 `out/p5/tex` 的 `.meta` 一并复制。 | 消除"新增批次"这一来源。 | 跑一次 stage 后立即 `s1_auto.py`，不应新增 `fmt=-1`。 |

**验证用的派生检查（三条命令）**
```bat
%PY% tmp/audit/tex_mat/s1_auto.py        :: 期望 "fmt=-1 rows: 0"
:: build 后
%PY% -c "import csv;r=[x for x in csv.DictReader(open(r'tmp/cmp/packed_h7_1.tsv',encoding='utf-8'),delimiter='\t') if x['bucket']=='Assets/Textures'];print(len(r),sum(int(x['bytes']) for x in r))"
:: 期望 209 条、总字节 ~193.9e6（不再是 265.4e6）
```

---

## 2. 任务②：材质表取值 bug 的补丁清单

### 2.0 口径与事实基线

**做了什么**：以 `D:\tools\test\materials_array.json`（`{"items":[176]}`，39,104 B，字段只有 `name/albedo/r/g/b/metallic/smooth/scale/kind/nrm(72)/brush(10)/alpha(6)/splat(2)/control(2)`，**`mask` 0 条**）为对象，逐条与 `tmp/audit/mat_attr/mats_full.json`（176 材质原始 `m_Colors`/`m_Floats`/`m_TexEnvs`，`problems` 空）对账。

**证据**：`tmp/audit/tex_mat/s2_mats.py`、`s3_fixes.py` → `mat_findings.tsv`、`t_fixes.tsv`（176 行，列含 `tbl_rgb/is_gray/color_src/correct_rgb/color_fix/tbl_smooth/rough_src/rough_val/correct_smooth/smooth_fix`）。

**生成链（事实，决定"改哪个文件"）**：这张表**不是一次生成**，是 5 个写手增量拼的 ——
`work/mats_array.py`（基线，输入 `materials.json`，现只有 92 键）→ `work/cliff_import.py:44 MATS`（追加 20 个 `M_Rock_HLOD_*`）→ train 批次追加 → `work/cliff_tune.py:15`（调 HLOD 的 tint/smooth）→ `tmp/cmp/patch_mats.py`（补 `nrm/brush/mask`）→ `work/native_matmap.py:25` / `work/native_lmfb.py:28`。
⇒ 想"重新生成一张干净表"必须按这个顺序重跑，风险高；**本次建议按清单直接 patch 176 行**，同时在源头 `work/mat_export.py` 打补丁，防止下次重导再犯。

### 2.1 bug 1：9 个材质没被重写 `_ExaFogDensity`

**事实**：`Assets/GenMats/*.mat` 176 个文件里，`_ExaFogDensity` 分布 = **161×0.0028 + 9×0.00028**（`grep -h _ExaFogDensity Assets/GenMats/*.mat | sort | uniq -c`）。9 个确切名字：

| # | 材质 | 当前 shader | 为什么是 0.00028 | 性质 |
|---|---|---|---|---|
| 1 | `M_RailwayStation_1_001_T4M` | `ExAstris/BakeryLit`（guid `eae02861…`）+ `EXA_T4M` | T4M 分支在 `BuildMapScene2.cs:1197-1198` 写 `map[it.name]=m; continue;`，**跳过了 1357 行的 `ApplyEnvDefaults(m)`**，`.mat` 里留着 shader 默认值 | **真 bug** |
| 2 | `M_RailwayStation_1_002_T4M` | 同上 | 同上 | **真 bug** |
| 3 | `DefaultMaterial` | `ExAstris/Triplanar`（guid `f88ce2bd…`） | 走通用路径，`ApplyEnvDefaults` 里 `m.HasProperty("_ExaFogDensity")` 为 false，写不进去；YAML 里的 0.00028 是它**曾经**在 BakeryLit 上时留下的 | 孤儿（惰性） |
| 4 | `M_C01_POI_RailwayStation_1_BoxFog_01` | Triplanar | 同上 | 孤儿 |
| 5 | `M_C01_POI_RailwayStation_1_BoxFog_02` | Triplanar | 同上 | 孤儿 |
| 6 | `M_C01_POI_RailwayStation_1_Object_Light_01` | Triplanar | 同上 | 孤儿 |
| 7 | `M_C01_POI_RailwayStation_1_Sky_001` | Triplanar | 同上 | 孤儿 |
| 8 | `M_C01_SkyCube_Fog_002_01` | Triplanar | 同上 | 孤儿 |
| 9 | `M_C01_Station_Billboard_002` | Triplanar | 同上 | 孤儿 |

【事实】`Assets/Shaders/ExAstrisBakeryLit.shader:72` 的 Property 默认值就是 **0.00028**（`_ExaFogDensity ("Aerial Fog Density", Float) = 0.00028`），而标定值是 0.0028（`BuildMapScene2.cs:1582` `EnvFloat("EXA_FOG", 0.0028f)`）。⇒ 任何"新建但没跑 ApplyEnvDefaults"的 BakeryLit 材质都会落在 0.00028。
【事实】`ExAstrisTriplanar.shader` 里**没有** `_ExaFogDensity`（`grep -l _ExaFogDensity Assets/Shaders/*.shader` 只命中 BakeryLit 与 BakeryDecal）。
【推断】7 个孤儿**当前对画面没有影响**（shader 不读），但它们让"分布统计"看起来像 9 个 bug；2 个 T4M 是**真影响**：地形岛的远景大气透视只有标定值的 1/10（`_ExaFogDensity` 是乘在距离平方上，0.00028 vs 0.0028 = 10 倍）。

**补丁**

| # | 文件 : 行 | 改什么 | 影响面 | 验证 |
|---|---|---|---|---|
| B-1a | `Assets/Editor/BuildMapScene2.cs:1197-1198`（T4M 分支尾部，**主线程独占文件，只提补丁**） | 在 `map[it.name] = m;` 之前插一行 `ApplyEnvDefaults(m);`（与 1357 行通用路径一致）。顺序无副作用：`ApplyEnvDefaults` 只写 `_EnvMix/_EnvMip/_MetalDiffuse/_Fill/_EnvDesat/_LMGain/_LMTint/_ExaFogDensity/_ExaFogColor/_EnvPano/_ExaSunDir`，都是 T4M 分支没碰过的量。 | 2 个 T4M 材质（地形岛 2 个 renderer 批次）；雾从 0.00028→0.0028。 | 重跑 `BuildMaterials` 后 `grep _ExaFogDensity Assets/GenMats/M_RailwayStation_1_00*_T4M.mat` 应为 0.0028。 |
| B-1b | `Assets/Shaders/ExAstrisBakeryLit.shader:72` | 默认值 `0.00028` → `0.0028`，与标定值对齐（防"新建材质漏写"）。 | 所有未来的 BakeryLit 材质；现有 161 张已写死 0.0028，不受影响。 | 新建一个空材质挂 BakeryLit，查 `_ExaFogDensity` 应为 0.0028。 |
| B-1c | `Assets/GenMats/*.mat`（7 个孤儿） | 二选一：**(a) 无视**（惰性，推荐先记档）；**(b)** 文本删掉那 7 个 `.mat` 里的 `- _ExaFogDensity: 0.00028` / `- _ExaFogColor: {...}` 两行（Unity 无 `RemoveProperty` API，只能删 YAML 或删材质重建）。 | 0 个 renderer 受影响（Triplanar 不读）。 | 删后 `grep` 计数应为 169 条（161+2 T4M 修好后）。 |

### 2.2 bug 2：`r/g/b` 有 76 条是常量灰 (0.72, 0.71, 0.69)

**事实（根因）**：`work/mat_export.py:182` 的取色循环是
```python
for cname in ('_BaseColor', '_Color', '_MainColor', '_TintColor'):   # 182
```
**没有 `_BaseColor0`**（也没有 `_BaseCol`/`_baseCol`/`_Albedo0`）；取不到就保留 `mat_export.py:130` 的默认 `[0.72, 0.71, 0.69]`。`mats_array.py:74-76` 只是把 `v['color']` 原样搬进表。

**事实（数据）**：`mats_full.json` 里 **88 个材质有 `_BaseColor0`**（11 种不同颜色，其中 **78 个是纯白 (1,1,1)**）；表里 76 条灰**全部**能从原始材质里找到真值（没有一个真的"本来就灰"）：

