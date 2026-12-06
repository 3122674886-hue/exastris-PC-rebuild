
**补丁**

| # | 文件 : 行 | 改什么 | 影响面 | 验证 |
|---|---|---|---|---|
| B-3a（治本） | `work/mat_export.py:190-191` | 在 floats 循环里加 `_Roughness`，但**必须取补**（smoothness 与 roughness 反义），例如：先单独 `if '_Roughness' in floats: rec['smoothness'] = round(1.0 - float(floats['_Roughness']), 4)`，再跑现有的 `_Glossiness/_Smoothness` 覆盖（有 gloss 时以 gloss 为准）。 | 下次重导全部材质。 | 重导后 `materials.json` 里 `smoothness == 0.35` 的条数应等于"真的没有粗糙度数据"的条数（当前 88 个有 `_Roughness` 的全是兜底）。 |
| B-3b（本次落地） | `D:\tools\test\materials_array.json`（74 行 `smooth`） | 按上表改。同 B-2b，写成一次性 patch（读 `mats_full.json`、只改 `smooth_fix=1` 的行、写前备份）。 | **74/176 材质**（42%），其中 62 条落到 0.0（`_Roughness=1.0`）。 | `s3_fixes.py` 的 `smooth_fix` 列应全 0；出图看金属/地面高光应显著变哑。 |
| B-3c（同批修） | 同上，**两套兜底归一** | 改完 74 条后，剩余仍为 0.35 的只有"真没 `_Roughness` 也没 `_Glossiness`"的材质（102 条），0.22 应只剩 49 条 HLOD（它们没有 `_Roughness`，0.22 是 `cliff_tune.py` 的调参值，**保留**）。 | 0 个额外材质。 | `smooth` 分布应变成：0.0×…、0.22×49（全 HLOD）、0.35×（其余无数据）、少量调参值；**不允许再出现"两套兜底混用"**。 |

**风险（推断，必须实测）**：本表 `smooth` 最终会被 `BuildMapScene2.cs` 写进 `_Glossiness`，而我们的 BakeryLit **不读 `_NormalTex` 的 B 通道（粗糙）**（见 `mat-slots-2026-12-05.md` §2.1/§7-C）。原版是"材质 `_Roughness` × 贴图 B 通道"，我们只有前者 ⇒ 62 个材质设成 0.0 会**比原版更哑**。正确做法是 B-3b 与"C 项：解包 `_NormalTex` 的 B/A 通道"同批上线；只做 B-3b 会把基线改哑一档。

### 2.3b 顺带查出的第 5 个覆盖源：`TINTS` 家族硬编码（会让 B-2a/B-3a 白干）

**事实**：`work/mats_array.py:46-50` 有一张 `TINTS` 表 —— `water (0.22,0.40,0.46, smooth 0.9, metallic 0.1)`、`cloud (1,1,1, 0.3, 0)`、`billboard (0.10,0.12,0.16, 0.15, 0)`、`light (0.85,0.90,1.00, 0.6, 0)`；`:79-81` 是
```python
if fam in TINTS:
    r, g, b, s, m = TINTS[fam]
    item.update(r=r, g=g, b=b, smooth=s, metallic=m)
```
**无条件覆盖**刚填好的原版值。

**事实**：表里 `smooth` 的非兜底值正好对上这张表 —— 0.15×5 全是 `M_*_Billboard_*`、0.3×5 是 cloud/雾盒、0.9×2 是 `ExAstris/Water`+`StreamWater`、0.6×1 是 `Object_Light`；这 13 个材质的原版 `_Roughness` 全是 **1.0**（正确 smooth = 0.0）。它们已包含在 §2.3 的 74 条里。

**结论（事实）**：只改 `mat_export.py` 不够 —— 只要 `family()` 判到 water/cloud/billboard/light，`TINTS` 就会把 `1-_Roughness` 的结果再覆盖掉一次。

**补丁**

| # | 文件 : 行 | 改什么 | 影响面 | 验证 |
|---|---|---|---|---|
| B-2d | `work/mats_array.py:79-81` | `if fam in TINTS:` → `if fam in TINTS and not v.get('has_orig_color'):`（`mat_export.py` 取到真值时置 `has_orig_color=True`）；或者更简单：把 `item.update(...)` 里的 `r,g,b,smooth` 只在该材质"原版确实没有对应属性"时才写。 | 13 个材质（water 2 / cloud 4 / billboard 5 / light 1 / plain 1）；改完这些材质的 tint 与 smooth 才会真正跟随原版。 | `s3_fixes.py` 重跑后，`smooth` 分布里不应再有 0.15/0.3/0.9/0.6 这 4 个"TINTS 指纹值"。 |

### 2.4 bug 4：`out/p5/shader_map.json` 只有 91 条，漏 `M_C02_TriangleWall_Decal_001`

**事实（逐条核实，不是转抄）**：
- `out/p5/shader_map.json` **91 条**；键里带 `Triangle` 的只有 `M_C01_Station_TriangleWall_Decal_001`，**没有 `M_C02_TriangleWall_Decal_001`**。
- `materials_array.json` 里 `M_C02_TriangleWall_Decal_001` 存在（`albedo=T_C02_TriangleWall_Decal_001_DO.png`、`r/g/b=1.0/1.0/1.0`、`smooth=0.0`、`metallic=1.0`），**没有 `alpha` 字段**。
- 原始材质（`mats_full.json`）：`keywords = "_ALPHA_ON"`、`shader.parsed.name = "Elrond/Decal"`、`floats` 里 `_ALPHA=1.0`、`BAKERY_META_ALPHA_ENABLE=1.0`、`_SrcBlend=5`/`_DstBlend=10`、`_ZWriteMode=0`、`_MaskTex` 有绑定。
- `materials_array.json` 的 `alpha` 集合来自 `work/mats_array.py:61-67`：读 `out/p5/shader_map.json` 里含 `_ALPHA_ON` 的键。表里只有 **6 条** alpha，而原版有 **7 条** `_ALPHA_ON`，缺的正是它。
- 路由后果：`Assets/Editor/BuildMapScene2.cs:1116 if (UseBakery && it.alpha)` 为 false → 落到 `ExAstris/BakeryLit`，`_MaskTex`（R:半透 G:自发光）没有任何 shader 属性承接 → **Unity 打包时把这张贴图整张丢掉**。

**根因**：`work/mats_shader.py` 的输入是 `--mats D:\tools\test\materials.json`（**只有 92 键**，且不含 `M_C02_TriangleWall_Decal_001`），不是 176 键的全集。所以"重跑一次"也补不出来。

**补丁**

| # | 文件 : 行 | 改什么 | 影响面 | 验证 |
|---|---|---|---|---|
| B-4a（最小） | `out/p5/shader_map.json` | 追加一条（字面值已核实）：`"M_C02_TriangleWall_Decal_001": {"shader": "Elrond/Decal", "keywords": "_ALPHA_ON"}` → 91→92 条。 | 1 个材质（`M_C02_TriangleWall_Decal_001`，renderer 数 < 6），但会把 `alpha:true` + `mask` 带进表。 | `len(json.load(...))==92`；`mats_array.py` 重出后该材质有 `alpha:true`。 |
| B-4b（治本） | `work/mats_shader.py:60`（`--mats` 默认值） | 让它接受**176 键**的输入（`materials.json` 需先补齐 176 条，或直接给 `mats_full.json` 的键集）。 | 以后所有材质都有 shader 记录。 | 重跑后 `shader_map.json` 应 **176 条**、`_ALPHA_ON` 7 条。 |
| B-4c（治本，主线程） | `Assets/Editor/BuildMapScene2.cs:1116` | decal 判据从"`it.alpha`"改成"`it.alpha || it.shader == "Elrond/Decal"`"（表里已有 `shader` 字段？当前**没有**——需先在表里加 `shader`，见 B-4b）。 | 所有 Decal 材质，不依赖人工维护的关键字表。 | 出图：TriangleWall 贴花应出现镂空/半透，不再是实心板。 |

### 2.5 bug 5：10 条 brush 里 4 条 `_BRUSH=0`

**事实**：表里 `brush` 10 条；`mats_full.json` 的 `_BRUSH` 实测 ——

| 材质 | `_BRUSH` | 处理 |
|---|---|---|
| `M_C00_Golden_01` | **0.0** | 应**不绑** |
| `M_C01_GeneralBlackFloor_001_01` | **0.0** | 应**不绑** |
| `M_C01_GeneralBluekFloor_001_01` | **0.0** | 应**不绑** |
| `M_C01_Station_Internal_Mural_001` | **0.0** | 应**不绑** |
| `M_C01_GeneraMetalSkirtingLine_001_01`、`M_C01_GeneralMetal_001_01/02/03/06/07` | 1.0 | 保留 |

（来源：`tmp/audit/tex_mat/s2_mats.py:70-75` 打印每个表内 brush 材质的 `_BRUSH`；上表 10 行的 `_BRUSH` 全部逐条核过：`Golden_01=0.0`、`GeneralBlackFloor=0.0`、`GeneralBluekFloor=0.0`、`Internal_Mural=0.0`，其余 6 个（`GeneraMetalSkirtingLine_001_01` + `GeneralMetal_001_01/02/03/06/07`）=1.0。）

**补丁**

| # | 文件 : 行 | 改什么 | 影响面 | 验证 |
|---|---|---|---|---|
| B-5a | `work/mat_export.py:190`（floats 段，与 B-3a 同一处） | 把 `_BRUSH` 也读进 `rec['brushOn'] = float(floats.get('_BRUSH', 0))`。 | 10 条 brush。 | 重导后 `materials.json` 有 `brushOn`。 |
| B-5b | `tmp/cmp/patch_mats.py:50-56`（**全链里唯一写 `brush` 的地方**：`grep -n brush work/mats_array.py work/mat_export.py` 只命中 `mat_export.py:26` 的 ALBEDO 元组，`mats_array.py` 根本不碰 brush；而 `materials.json` 里也没有 `_BRUSH` 字段，所以要先做 B-5a） | 绑定条件加 `and o.get('brushOn', 1) > 0`。 | 4 个材质少采一层笔刷（更接近原版）。 | 表里 `brush` 应从 10 条降到 6 条；`M_C00_Golden_01` 观感应回到"纯金"而不是带笔刷斑。 |

> 注：`patch_mats.py` 是"绑了就用"的实现，`_BRUSH` 从没被读进 `materials.json`，所以这里必须先在 `mat_export.py` 补字段，再改绑定条件，顺序不能反。

### 2.6 bug 6：12 种有贴图的槽在表里没有字段

**事实**：原版 176 材质共 44 种槽名、31 种真有贴图（445 个非空 PPtr）；我们表里只有 `albedo/nrm/mask/control/splat/brush` 六个字段，**12 种有贴图的槽无字段**，合计 **97/176 材质、186/3257 renderer（5.7%）**（renderer 口径 = `tmp/rail_nodes2.json`，2532 节点/92 材质/3257 refs；69 个 HLOD 不在该表内，用全 dump 最大值补）。

| 优先级 | 槽 | 材质数 | renderer | 现有数据在 `materials.json.slots`？ | 补丁要点 |
|---|---|---|---|---|---|
| 1 | MultiLayer `_Splat1/_Splat2/_Splat3`（法线）+ `_Splat1Color/_Splat2Color`（颜色）+ `_Control` | 10 | 52 | **在**（已核实 9 个 `*_T4M` 全有 8 槽，`_BaseColorTex/_BaseNormalTex/_Control/_Splat1/_Splat1Color/_Splat2/_Splat2Color/_Splat3`） | **只需改 `work/mats_array.py:110`**：现在 `is_terrain = 'terrain' in n_low or n_low.startswith('m_railwaystation')` 把站房 `*_T4M` 全挡掉了，注释还写着"single base colour already looks right"。改成：站房 T4M 也进 `kind='multilayer'`，`splat` 取 `_Splat%dColor`（颜色）、另加 `splatN` 取 `_Splat%d`（法线）、`control` 取 `_Control`。shader/builder 要加 MultiLayer 分支（B 域，~1.5 人天）。 |
| 2 | `_RMGITexture`（R_M_GI 烘焙 radiance） | 69 | 0(rail)/97(全 dump) | **在** | `mat_export.py` 读 `slots['_RMGITexture']` → 表加 `rmgi`；BakeryLit 加 `EXA_RMGI` 分支（乘 albedo 环境项），可替代/减弱 `_FFBGreenKnee/_FFBGreenDesat` 绿补丁。 |
| 3 | `_BaseNormalTex` | 10 | 49 | **在** | 表加 `nrm2`（或让 `nrm` 取 base、`splat` 里存层法线）；`patch_mats.py:42` 已经会填 `nrm`，但只在"表里没有 nrm"时填，10 个 MultiLayer 里有的已有 `_NormalTex` → 被跳过。 |
| 4 | `_MaskTex`（R:半透 G:自发光） | 12 | 169（其中 Decal 6/40 最疼） | **在** | `patch_mats.py:58-62` 已实现，但**跑的时候 `materials.json` 只有 92 键**（缺 2 个 C02 贴花）→ 表里 `mask` **0 条**。修：把 `patch_mats.py` 的输入换成 176 键源，或在 `mats_array.py` 里直接转发 `slots['_MaskTex']`；shader 侧 Decal 已读、BakeryLit 需加。 |
| 5 | 水 5 槽 `_RZTex/_causticsTex/_damaskTex/_foamTex/_underColorTex` | 2 | 32 | **在** | `ExAstrisWater.shader` 扩 4–5 个 sampler（工作量最大，~2 人天）。 |
| 6 | `_NoiseTex` | 2 | 34 | **在** | 表加 `noise`；Triplanar/BakeryLit 加噪声扰动。 |
| 7 | `_Noise3DTex` | 2 | 12 | **在** | 低优先（体积雾盒）。 |
| 8 | T4M `_NormalTex0..3` | 2 | 6 | **在**（2 个 `M_RailwayStation_1_00x_T4M` 各 4 张） | `mats_array.py` 现在只写 `nrm`（= `_NormalTex`），这两个材质没有 `_NormalTex` → `nrm` 全丢。加 `nrm0..3` 字段 + T4M 分支 4 个 sampler。 |
| 9 | `_ControlTex` | 2 | 10 | **在** | 低优先（公告板）。 |
| 10 | 云 `_CloudWarpTex` + `_MaskTex`（4 个 `M_C01_Clouds_*`：albedo 已是 `_BaseColorTex`，这两个槽仍丢） | 4 | 31 | **在**（已核 4 个云材质 slots = `_BaseColorTex/_CloudWarpTex/_MaskTex`） | 低优先（云混 skybox，改动观感大）。 |
| 11 | 天空 `_SkyFlowmap`/`_Tex2` | 1 | 3 | **在** | 已另案（SkyPano 自绘）。 |
| 12 | `_DT_Normal`/`_FGTU_Tex` | 1/1 | 0 | **在** | 不用管。 |

**通用落地方式（推荐顺序）**：① 先让 `mats_array.py` 把 `slots` 里**所有**原版槽原样写进表（新增 `slots_raw` 字典，零信息损失，不改 shader 也不改观感）——这一步是纯数据、可自测、不依赖主线程；② 再按优先级逐个让 shader/builder 消费。这样"表里没字段"这一类 bug 一次性清零，剩下的只是"读了没用"。

---

## 3. 没验证到的部分（明确边界）

1. **5 张 Mask 的 mip 实况**：`.meta` 是 `mipmapEnabled=1`，但包内字节只有 `1024²×4 = 4,194,303`，没有 mip 链；同一批的 4 张 `T_C00_Train_*` 是 `5,592,404`（带 mip）。**没查到**为什么这 6 张（5 Mask + Train_Inside_Floor_001_01）不带 mip —— 可能 Build 时它们的 meta 还没落盘。影响：§1.4 的 C 组节省可能少算 0.87 MB（往多算）。
2. **A-3 构建守卫没实测**：没开 Unity，只给了判据与写法（照 `BuildMapScene2.cs:477-481`）。
3. **`_Roughness=1.0` 的语义**：71/88 是 1.0，我按"材质级乘数"取 `1-R` 得 0。若原版真正的粗糙度主要来自 `_NormalTex` 的 B 通道，则 0.0 会偏哑。这属**推断**，需出图对比。
4. **renderer 权重口径**：`97/176 材质、186/3257 renderer` 来自 `tmp/rail_nodes2.json`（只覆盖 92 个材质），69 个 HLOD 不在表里，用全 dump 最大值补。排序可能微调。
5. **49 个重名材质的 occurrence**：`mat-slots` 报告里用 albedo 名打分选的（162/176 有佐证、14 个没有）。本轮没复核这 14 个。
6. **14:13 那 196 张的具体产出脚本**：mtime 与 DEVLOG-A 崖壁一节吻合，但**没有**直接日志把"196 张"与 `cliff_import.py` 绑定，属推断。不影响修法。
7. **`tsv` 的 bytes 列比整数少 1 B**（1,048,575 vs 1,048,576）：口径细节没追到底，对结论无影响（<1 KB/张）。
8. **T4M 的 `_Metallic`/`_Roughtness` 同时出现在 `m_Colors` 与 `m_Floats`**：`mats_full.json` 里 `M_RailwayStation_1_001_T4M.colors` 含 `_Metallic|_Roughtness`（值是 Color），`floats` 里也有 `_Metallic`。怀疑是 TypeTree 解析把 float 误并进 colors，**未核实**；若真是解析问题，B-3 对这两个材质的取值要重看。
9. **没跑任何写盘脚本**：`work/` 下的 `mat_export.py`/`mats_array.py`/`mats_shader.py` 全部只读代码、未执行；B-2b/B-3b 的"改表"只是清单。

## 4. 复现命令（全部只读）

```bat
set PY=C:/Users/ASUS/.dsh/dsh-runtimes/dsh-primary-runtime/dependencies/python/python.exe
cd /d D:\Desktop\ExAstris

:: 任务①
rem --- 任务1：61 张明细 -> a1_auto.tsv
%PY% tmp/audit/tex_mat/s1_auto.py
rem --- 任务1：长表 -> frag_auto.md / frag_color.md / frag_smooth.md
%PY% tmp/audit/tex_mat/s4_frag.py

rem --- 任务2：灰/兜底/brush 普查 -> mat_findings.tsv
%PY% tmp/audit/tex_mat/s2_mats.py
rem --- 任务2：逐条正确值 -> t_fixes.tsv
%PY% tmp/audit/tex_mat/s3_fixes.py

:: 交叉核对（不经过我的脚本）
%PY% -c "import json;d=json.load(open(r'D:\tools\test\materials_array.json',encoding='utf-8'));print(len(d['items']))"
grep -h "_ExaFogDensity" "D:/tools/test/scene/proj/ExportedProject/Assets/GenMats/"*.mat | sort | uniq -c
```

## 5. 本次新建的文件（只有这些）

| 文件 | 作用 |
|---|---|
| `tmp/audit/tex_mat/s1_auto.py` | 包内贴图 × 磁盘 `.meta` 对账（含 C# `Classify()` 的 Python 移植） |
| `tmp/audit/tex_mat/a1_auto.tsv` | 209 行逐张明细（fmt/over/尺寸/字节/mtime/期望格式） |
| `tmp/audit/tex_mat/s2_mats.py` | 材质表 vs `mats_full.json` 普查 |
| `tmp/audit/tex_mat/s3_fixes.py` | 76 色 + 74 smooth 的逐条正确值 |
| `tmp/audit/tex_mat/s4_frag.py` | 生成本报告三张长表 |
| `tmp/audit/tex_mat/t_fixes.tsv` / `mat_findings.tsv` | 中间表 |
| `tmp/audit/tex_mat/frag_auto.md` / `frag_color.md` / `frag_smooth.md` | 报告片段 |
| `tmp/audit/tex_mat/report_head.md` / `report_mid1.md` / `report_mid2.md` / `report_tail.md` | 报告拼装片段 |
| `tmp/audit/tex_mat/s5_assemble.py` / `s6_fix.py` / `s7_fix.py` | 拼装报告 + 收尾修订（数字/行号核对） |
| `tmp/audit/tex-mat-audit-2026-12-06.md` | 本报告 |

> DEVLOG 一节没写：任务约束是「不改任何已有文件」，`DEVLOG-B/E` 都是已有文件，所以本轮的「做了什么/证据/结论/坑/下一步」就是本报告 §1–§3；要入 DEVLOG 时由主线程整段粘贴。
