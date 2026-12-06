# 贴图 Auto 格式 + 材质表取值 只读审计 — 2026-12-06

**范围**：① `D:\tools\test\Build\ExAstrisStation.exe` 当前包（`pack_h7_1`，141 文件 464,667,222 B）里 61 张 Auto 格式贴图的成因与修法；② `D:\tools\test\materials_array.json`（39,104 B / 176 材质）已知 7 类取值 bug 的补丁清单。
**只读承诺**：没改任何已有文件、没开 Unity、两个仓库都没 commit、没跑 `work/` 下落盘脚本。新增文件只有 `D:\Desktop\ExAstris\tmp\audit\tex_mat\`（脚本 + 中间表）和本报告。
**口径提醒**：本文所有"MB"是十进制（1e6），只有明确写 MiB 的才是 2^20；与包体 464.67 MB 同口径。

---

## TL;DR（六个问题的直答）

| # | 问题 | 结论 |
|---|---|---|
| ① | 61 张 Auto 按"为什么成了 Auto"分组 | **只有 1 个根因、4 个到达批次**：13:35 的一次性 `ApplyTexRoles.Run` 只覆盖当时存在的 442 张 `Assets/Textures` 贴图；此后新增的 **209 张**（=磁盘全部 Auto 数）由 Unity 生成**全新默认 `.meta`**（Standalone `format=-1`/`overridden=0`、Default 块未压缩），再没被扫到。**不是** EXPECT 缺项、不是命名不匹配、不是运行时生成、不是 cubemap/反射探针、不是 lightmap 页、不是 `.meta` 被覆盖、也不是"没有 `.meta`"。分组见 §1.4。 |
| ② | 转成目标格式能省多少 | **约 71.5 MB（68.2 MiB），占这 61 张当前字节的 72.0%**；包体 464.67 MB → 约 393.17 MB。逐组见 §1.4。 |
| ③ | 9 个没被重写雾值的材质确切名字 | `M_RailwayStation_1_001_T4M`、`M_RailwayStation_1_002_T4M`（真 bug，走 T4M 分支 `continue` 跳过 `ApplyEnvDefaults`）+ `DefaultMaterial`、`M_C01_POI_RailwayStation_1_BoxFog_01`、`M_C01_POI_RailwayStation_1_BoxFog_02`、`M_C01_POI_RailwayStation_1_Object_Light_01`、`M_C01_POI_RailwayStation_1_Sky_001`、`M_C01_SkyCube_Fog_002_01`、`M_C01_Station_Billboard_002`（7 个 Triplanar 上的**孤儿残留**，shader 没有该属性，惰性）。见 §2.1。 |
| ④ | `r/g/b` 76 条 / `smooth` 的受影响清单与正确值 | 76 条灰全部可修：69 条取 `_BaseColor0`（其中 67 条应为纯白 1,1,1）、4 条取 `_BaseCol`、1 条取 `_baseCol`、2 条取 `_Albedo0`。`smooth`：88 个材质有 `_Roughness`，**74 条与正确值 `1-_Roughness` 不符**（14 条已对）。全表见 §2.2 / §2.3。 |
| ⑤ | 每条 bug 的补丁清单 | §1.5（Auto 三条）+ §2.1–§2.6（材质六条），每条都给了文件、行号、改什么、影响面、验证命令。 |
| ⑥ | 没验证到的 | 见 §3。主要是：5 张 Mask 的包内字节只有 base 层、`.meta` 却是 `mip=1`（差 0.87 MB 估算）；构建守卫未实测（没开 Unity）；`_Roughness=1.0` 占 71/88 是否真是"材质级乘数"而非 shader 默认值，属推断。 |

---

## 1. 任务①：61 张 Auto 贴图

### 1.1 做了什么 + 可复现口径

**做了什么**：把 `tmp\cmp\packed_h7_1.tsv`（包内 141 条路径）与磁盘 `Assets\Textures` 的 651 个 `.meta` 做逐条对账，读 `platformSettings[Standalone]` 的 `format/overridden/maxTextureSize/textureCompression/sRGB/mipmap`，并把 `Assets/Editor/TextureImportSettings.cs` 的 `Classify()` 移植成 Python 作期望格式，输出逐张明细。

**证据**：
```bat
set PY=C:/Users/ASUS/.dsh/dsh-runtimes/dsh-primary-runtime/dependencies/python/python.exe
cd /d D:\Desktop\ExAstris
%PY% tmp/audit/tex_mat/s1_auto.py     :: -> tmp/audit/tex_mat/a1_auto.tsv
%PY% tmp/audit/tex_mat/s4_frag.py     :: -> frag_auto.md（§1.3 表）
```
- `a1_auto.tsv`：209 行（包内全部 `Assets/Textures` 贴图），列含 `path/bytes/w/h/png/meta/fmt/over/stMax/sRGB/mip/texType/textureShape/role/expFmt/metaAge/pngAge`。
- 磁盘 651 张 `.meta` 普查：`format=25`(BC7) 362、`26`(BC4) 21、`27`(BC5) 59、**`-1`(Auto) 209**。

**结论（事实）**：
- 包内 `Assets/Textures` = **209 条 / 265.4 MB**；其中 **148 条显式 override**（BC7 91 / BC5 54 / BC4 3，158.4 MB）、**61 条 Auto / 99.3 MB（94.7 MiB）= 该目录贴图字节的 37.43%**。
- 61 张全部：**有 `.meta`**、**有 PNG**、`textureShape=1`（非 cubemap）、`textureType=0`、不在 `/lightmaps/`、名字不含 `_LMA`、按 EXPECT 都能归到 Color/Mask/Normal 三类之一。
- 61 张的 `.meta` mtime 全是 **14:14 / 14:18 / 17:50**，PNG mtime 是 **14:13 / 14:17 / 14:18 / 17:27 / 17:46**；148 张显式 override 的 `.meta` mtime **全部 13:35**。

### 1.2 为什么成了 Auto —— 根因链（每环都有文件）

【事实】1）**13:35 的一次性 apply 只覆盖当时磁盘上存在的 442 张**。
`D:\Desktop\ExAstris\tmp\cmp\texroles.log:759`：`[TEXROLE] applied=540 failed=0 color=359 mask=21 normal=59 ui=3`，入口 `ApplyTexRoles.Run`（`Assets/Editor/ApplyTexRoles.cs:62 Run()`，13:35–13:37 跑完）。`counts` 只统计 `Assets/Textures`：442 = 359+21+59+3。总 `applied=540` 比 442 多 98，【推断】是同一轮顺手处理的 `Assets/LMA` 等目录（98 的逐条构成没核，但 540−442=98 与"LMA 一起 apply"吻合）。

【事实】2）**13:35 之后 `Assets/Textures` 又新增了 209 张，正好等于磁盘全部 Auto 数**。
651 − 442 = 209；新增文件的 PNG mtime 分布：14:13 ×196、14:17 ×2、14:18 ×2、17:27 ×8、17:46 ×1 = 209。

【事实】3）**新增的 209 张由 Unity 生成全新默认 `.meta`**，默认值就是包装后的 RGBA32：
- `format=-1`、`overridden=0` → 走 Default 块；
- Default 块 `textureCompression=0`（Uncompressed）→ 4 B/px；
- 实测包内字节 = `w*h*4`（1024² = 4,194,303 B、512² = 1,048,575 B、256² = 349,524 B、128² = 65,535 B，差 1 B 是 tsv 口径），与"未压缩 RGBA32"完全吻合。

【事实】4）**自动导入后处理器不会兜底 `Assets/Textures`**。
`D:\tools\test\scene\proj\ExportedProject\Assets\Editor\TextureImportSettings.cs:473`：
```csharp
string p = assetPath.Replace('\\', '/').ToLowerInvariant();
if (!p.Contains("/artres/") && !p.Contains("/res/")) return;   // <== 473
TextureImportSettings.Apply(imp, 0, 0);
```
`Assets/Textures/...` 两个都不含 → 新贴图永远拿默认导入设置。

【推断，按证据强度排序】到达批次对应的产出脚本：
- **14:13 ×196**：崖壁 HLOD 批次（`work/cliff_import.py` 导出到 `D:\tools\test\tex` 后再拷进工程；`tmp\cmp\train_apply*.log` 同日在改 train，196 ≈ 69 组岩体贴图的多套变体）。证据是 mtime 与 DEVLOG-A `2026-12-05 12:30 崖壁` 一节。
- **14:17–14:18 ×4**：`T_C00_Train_*` 四张，与 `tmp\cmp\train_apply3/4/5.log`（14:16–14:18）同期。
- **17:27 ×8 / 17:46 ×1**：`work/tex_recover.py` 的恢复产物（`DEVLOG-E-纹理.md` 11:05 一节记录了 1,826 张恢复；`out/assets` → 工程拷入）。7 张进了包（5 Mask + 2 小图），1 张（T4M 法线）17:46。
- 这一条不影响修法：**不管谁拷的，只要拷完没跑 apply 就是 Auto。**

【已排除的假设，逐条有证据】
| 假设 | 排除依据 |
|---|---|
| EXPECT 表缺项 | 61 张按 `Classify()` 全部落进 Color/Normal/Mask，无 `unknown`；`work/tex_meta_check.py::EXPECT` 七类齐全。 |
| 命名不匹配 | 同上；`Classify` 只看文件名后缀（`_NRM/_N`、`_Mask`、`_Vat`、`_LMA`、`T_UI`、`t_normal\d`），61 张里 5 张 `_Mask`、1 张 `_T4M_NRM` 都命中。 |
| 运行时生成 | 61 张都有磁盘 PNG + `.meta` + packed 条目；运行时生成的贴图不会进 `Assets/Textures` 也不会进包。 |
| lightmap 页 | `Assets/LMA` 由 `BuildMapScene2.LmBC7` 独立处理，`build_h7_1.log:246 [LMABC7] bc7=1 copied=0 changed=0 already=133 failed=0`，61 张里 0 张在 `/LMA/`。 |
| cubemap / 反射探针 | 61 张 `textureShape=1`（Texture2D），无 oneD/quad/cube 标记。 |
| `.meta` 被覆盖 | 覆盖只会改内容不改 mtime 到"新导入时刻"；61 张 meta mtime 与 PNG 到达时刻同批，且 148 张 13:35 的 meta 没被碰。 |
| 根本没有 `.meta` | 61 张全部有 `.meta`，`AssetImporter.GetAtPath` 都能取到 importer。 |
| T4M / Triplanar 材质路由问题 | 那是**材质表**问题（§2），与贴图导入无关。 |

### 1.3 61 张逐张明细

> 列说明："当前包内字节"取 `packed_h7_1.tsv`；"目标字节"按标准 BC 块大小 + 完整 mip 链估算（Color→BC7 16 B/16px、Normal→BC5 16 B/16px、Mask→BC4 8 B/16px）。

