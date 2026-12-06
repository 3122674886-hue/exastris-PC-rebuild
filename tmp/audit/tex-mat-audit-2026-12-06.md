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

| # | 路径（Assets/Textures/…） | 尺寸 | 当前包内字节 | 期望 | 目标字节 | 可省 | 到达批次 |
|---|---|---|---|---|---|---|---|
| 1 | `T_Rock_HLOD_01_Rock_HLOD_FullFac_D.png` | 512×512 | 1,048,575 | BC7 | 349,552 | 699,023 | 14:13 |
| 2 | `T_Rock_HLOD_02_Rock_HLOD_FullFac_D_T2.png` | 512×512 | 1,048,575 | BC7 | 349,552 | 699,023 | 14:13 |
| 3 | `T_Rock_HLOD_04_Rock_HLOD_FullFac_D_T2.png` | 512×512 | 1,048,575 | BC7 | 349,552 | 699,023 | 14:13 |
| 4 | `T_Rock_HLOD_07_Rock_HLOD_FullFac_D_T2.png` | 512×512 | 1,048,575 | BC7 | 349,552 | 699,023 | 14:13 |
| 5 | `T_Rock_HLOD_08_Rock_HLOD_FullFac_D_T2.png` | 512×512 | 1,048,575 | BC7 | 349,552 | 699,023 | 14:13 |
| 6 | `T_Rock_HLOD_09_Rock_HLOD_FullFac_D.png` | 512×512 | 1,048,575 | BC7 | 349,552 | 699,023 | 14:13 |
| 7 | `T_Rock_HLOD_09_Rock_HLOD_FullFac_D_T2.png` | 512×512 | 1,048,575 | BC7 | 349,552 | 699,023 | 14:13 |
| 8 | `T_Rock_HLOD_10_Rock_HLOD_FullFac_D.png` | 512×512 | 1,048,575 | BC7 | 349,552 | 699,023 | 14:13 |
| 9 | `T_Rock_HLOD_10_Rock_HLOD_FullFac_D_T2.png` | 512×512 | 1,048,575 | BC7 | 349,552 | 699,023 | 14:13 |
| 10 | `T_Rock_HLOD_11_Rock_HLOD_FullFac_D.png` | 512×512 | 1,048,575 | BC7 | 349,552 | 699,023 | 14:13 |
| 11 | `T_Rock_HLOD_12_Rock_HLOD_FullFac_D.png` | 512×512 | 1,048,575 | BC7 | 349,552 | 699,023 | 14:13 |
| 12 | `T_Rock_HLOD_12_Rock_HLOD_FullFac_D_T2.png` | 512×512 | 1,048,575 | BC7 | 349,552 | 699,023 | 14:13 |
| 13 | `T_Rock_HLOD_13_Rock_HLOD_FullFac_D.png` | 512×512 | 1,048,575 | BC7 | 349,552 | 699,023 | 14:13 |
| 14 | `T_Rock_HLOD_13_Rock_HLOD_FullFac_D_T2.png` | 512×512 | 1,048,575 | BC7 | 349,552 | 699,023 | 14:13 |
| 15 | `T_Rock_HLOD_14_Rock_HLOD_FullFac_D.png` | 512×512 | 1,048,575 | BC7 | 349,552 | 699,023 | 14:13 |
| 16 | `T_Rock_HLOD_15_Rock_HLOD_FullFac_D.png` | 512×512 | 1,048,575 | BC7 | 349,552 | 699,023 | 14:13 |
| 17 | `T_Rock_HLOD_16_Rock_HLOD_FullFac_D.png` | 512×512 | 1,048,575 | BC7 | 349,552 | 699,023 | 14:13 |
| 18 | `T_Rock_HLOD_17_Rock_HLOD_FullFac_D.png` | 512×512 | 1,048,575 | BC7 | 349,552 | 699,023 | 14:13 |
| 19 | `T_Rock_HLOD_18_Area_Rock_HLOD_FullFac_D.png` | 512×512 | 1,048,575 | BC7 | 349,552 | 699,023 | 14:13 |
| 20 | `T_Rock_HLOD_19_Rock_HLOD_FullFac_D.png` | 512×512 | 1,048,575 | BC7 | 349,552 | 699,023 | 14:13 |
| 21 | `T_Rock_HLOD_20_Area_Rock_HLOD_FullFac_D.png` | 512×512 | 1,048,575 | BC7 | 349,552 | 699,023 | 14:13 |
| 22 | `T_Rock_HLOD_20_Rock_HLOD_FullFac_D_T2.png` | 512×512 | 1,048,575 | BC7 | 349,552 | 699,023 | 14:13 |
| 23 | `T_Rock_HLOD_21_Area_Rock_HLOD_FullFac_D.png` | 512×512 | 1,048,575 | BC7 | 349,552 | 699,023 | 14:13 |
| 24 | `T_Rock_HLOD_21_Rock_HLOD_FullFac_D_T2.png` | 512×512 | 1,048,575 | BC7 | 349,552 | 699,023 | 14:13 |
| 25 | `T_Rock_HLOD_22_Rock_HLOD_FullFac_D.png` | 512×512 | 1,048,575 | BC7 | 349,552 | 699,023 | 14:13 |
| 26 | `T_Rock_HLOD_22_Rock_HLOD_FullFac_D_T2.png` | 512×512 | 1,048,575 | BC7 | 349,552 | 699,023 | 14:13 |
| 27 | `T_Rock_HLOD_25_Rock_HLOD_FullFac_D.png` | 512×512 | 1,048,575 | BC7 | 349,552 | 699,023 | 14:13 |
| 28 | `T_Rock_HLOD_26_Rock_HLOD_FullFac_D.png` | 512×512 | 1,048,575 | BC7 | 349,552 | 699,023 | 14:13 |
| 29 | `T_Rock_HLOD_27_Rock_HLOD_FullFac_D.png` | 512×512 | 1,048,575 | BC7 | 349,552 | 699,023 | 14:13 |
| 30 | `T_Rock_HLOD_28_Rock_HLOD_FullFac_D.png` | 512×512 | 1,048,575 | BC7 | 349,552 | 699,023 | 14:13 |
| 31 | `T_Rock_HLOD_29_Rock_HLOD_FullFac_D.png` | 512×512 | 1,048,575 | BC7 | 349,552 | 699,023 | 14:13 |
| 32 | `T_Rock_HLOD_30_Rock_HLOD_FullFac_D.png` | 512×512 | 1,048,575 | BC7 | 349,552 | 699,023 | 14:13 |
| 33 | `T_Rock_HLOD_31_Rock_HLOD_FullFac_D.png` | 512×512 | 1,048,575 | BC7 | 349,552 | 699,023 | 14:13 |
| 34 | `T_Rock_HLOD_32_Rock_HLOD_FullFac_D.png` | 512×512 | 1,048,575 | BC7 | 349,552 | 699,023 | 14:13 |
| 35 | `T_Rock_HLOD_33_Rock_HLOD_FullFac_D.png` | 512×512 | 1,048,575 | BC7 | 349,552 | 699,023 | 14:13 |
| 36 | `T_Rock_HLOD_34_Rock_HLOD_FullFac_D.png` | 512×512 | 1,048,575 | BC7 | 349,552 | 699,023 | 14:13 |
| 37 | `T_Rock_HLOD_35_Rock_HLOD_FullFac_D.png` | 512×512 | 1,048,575 | BC7 | 349,552 | 699,023 | 14:13 |
| 38 | `T_Rock_HLOD_36_Rock_HLOD_FullFac_D.png` | 512×512 | 1,048,575 | BC7 | 349,552 | 699,023 | 14:13 |
| 39 | `T_Rock_HLOD_37_Rock_HLOD_FullFac_D.png` | 512×512 | 1,048,575 | BC7 | 349,552 | 699,023 | 14:13 |
| 40 | `T_Rock_HLOD_38_Rock_HLOD_FullFac_D.png` | 512×512 | 1,048,575 | BC7 | 349,552 | 699,023 | 14:13 |
| 41 | `T_Rock_HLOD_39_Rock_HLOD_FullFac_D.png` | 512×512 | 1,048,575 | BC7 | 349,552 | 699,023 | 14:13 |
| 42 | `T_Rock_HLOD_41_Rock_HLOD_FullFac_D.png` | 512×512 | 1,048,575 | BC7 | 349,552 | 699,023 | 14:13 |
| 43 | `T_Rock_HLOD_42_Rock_HLOD_FullFac_D.png` | 512×512 | 1,048,575 | BC7 | 349,552 | 699,023 | 14:13 |
| 44 | `T_Rock_HLOD_43_Rock_HLOD_FullFac_D.png` | 512×512 | 1,048,575 | BC7 | 349,552 | 699,023 | 14:13 |
| 45 | `T_Rock_HLOD_44_Rock_HLOD_FullFac_D.png` | 512×512 | 1,048,575 | BC7 | 349,552 | 699,023 | 14:13 |
| 46 | `T_Rock_HLOD_45_Rock_HLOD_FullFac_D.png` | 512×512 | 1,048,575 | BC7 | 349,552 | 699,023 | 14:13 |
| 47 | `T_Rock_HLOD_46_Rock_HLOD_FullFac_D.png` | 512×512 | 1,048,575 | BC7 | 349,552 | 699,023 | 14:13 |
| 48 | `T_Rock_HLOD_48_Rock_HLOD_FullFac_D.png` | 512×512 | 1,048,575 | BC7 | 349,552 | 699,023 | 14:13 |
| 49 | `T_Rock_HLOD_49_Rock_HLOD_FullFac_D.png` | 512×512 | 1,048,575 | BC7 | 349,552 | 699,023 | 14:13 |
| 50 | `T_C00_Train_Inside_Floor_001_01_DO.png` | 1024×1024 | 4,194,303 | BC7 | 1,398,128 | 2,796,175 | 14:17-18 |
| 51 | `T_C00_Train_Inside_Floor_001_01_Decal_DO.png` | 1024×1024 | 5,592,404 | BC7 | 1,398,128 | 4,194,276 | 14:17-18 |
| 52 | `T_C00_Train_Inside_Window_002_01_DO.png` | 1024×1024 | 5,592,404 | BC7 | 1,398,128 | 4,194,276 | 14:17-18 |
| 53 | `T_C00_Train_Outside_001_01_DO.png` | 1024×1024 | 5,592,404 | BC7 | 1,398,128 | 4,194,276 | 14:17-18 |
| 54 | `T_C01_DecorativeDecal_001_01_Mask.png` | 1024×1024 | 4,194,303 | BC4 | 699,064 | 3,495,239 | 17:27 |
| 55 | `T_C01_Station_Door_lines_Mask.png` | 1024×1024 | 4,194,303 | BC4 | 699,064 | 3,495,239 | 17:27 |
| 56 | `T_C02_Leaking_Decal_001_Mask.png` | 1024×1024 | 4,194,303 | BC4 | 699,064 | 3,495,239 | 17:27 |
| 57 | `T_C02_TriangleWall_Decal_001_Mask.png` | 1024×1024 | 4,194,303 | BC4 | 699,064 | 3,495,239 | 17:27 |
| 58 | `T_C02_UniversalPattern_Decal_001_Mask.png` | 1024×1024 | 4,194,303 | BC4 | 699,064 | 3,495,239 | 17:27 |
| 59 | `T_C01_ExternalWallMixedBrushing_002_13_T4M_NRM.png` | 1024×1024 | 5,592,404 | BC5 | 1,398,128 | 4,194,276 | 17:46 |
| 60 | `T_C01_MixedBrushing_001_02_D.png` | 256×256 | 349,524 | BC7 | 87,408 | 262,116 | 17:27 |
| 61 | `T_brush_02_D.png` | 128×128 | 65,535 | BC7 | 21,872 | 43,663 | 17:27 |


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

| 应填 r/g/b | 来源属性 | 条数 | 受影响材质 |
|---|---|---|---|
| 1.0000/1.0000/1.0000 | `_BaseColor0` | 64 | `M_C01_Chair_001`、`M_C01_Chair_002`、`M_C01_Chair_003`、`M_C01_CrabLair_Stairs_001_01`、`M_C01_CrabLair_Tunnel_Road_002`、`M_C01_DecorativeDecal_001_01`、`M_C01_Desk_001`、`M_C01_Desk_002`、`M_C01_ExteriorWall_002_01`、`M_C01_ExteriorWall_002_02`、`M_C01_ExteriorWall_002_05`、`M_C01_ExteriorWall_002_06`、`M_C01_GeneraMetalSkirtingLine_001_01`、`M_C01_GeneralBlackFloor_001_01`、`M_C01_GeneralBlack_001_01`、`M_C01_GeneralBlack_001_02`、`M_C01_GeneralBlue_001_02`、`M_C01_GeneralBluekFloor_001_01`、`M_C01_GeneralMetal_001_01`、`M_C01_GeneralMetal_001_02`、`M_C01_GeneralMetal_001_03`、`M_C01_GeneralMetal_001_06`、`M_C01_GeneralMetal_001_07`、`M_C01_Jar_001_01`、`M_C01_Pillar_001`、`M_C01_Plaza_Ornaments_001`、`M_C01_RS_Station_Bridge_Floor_T4M`、`M_C01_RS_Station_Ground_007_T4M`、`M_C01_RS_Station_Mural_001_02`、`M_C01_RS_Station_Room_A_Floor_001_T4M`、`M_C01_RS_Station_Room_A_Wall_001_T4M`、`M_C01_RS_Station_Room_A_Wall_004_01_T4M`、`M_C01_RS_Station_Room_E_Floor_001_02_T4M`、`M_C01_RS_Station_Room_E_Wall_004_T4M`、`M_C01_RS_Station_Room_E_Wall_005_T4M`、`M_C01_RS_Station_Room_F_Wall_005_08_T4M`、`M_C01_Rock_003_01`、`M_C01_Sculpture_001`、`M_C01_Sculpture_004`、`M_C01_Station_ColumnHead_001`、`M_C01_Station_Columnbase_001`、`M_C01_Station_Crane_001`、`M_C01_Station_Door_001_01`、`M_C01_Station_Door_001_02_01`、`M_C01_Station_Door_001_02_02`、`M_C01_Station_Door_lines`、`M_C01_Station_Handrail_001_01`、`M_C01_Station_Handrail_001_02`、`M_C01_Station_InternalGuard_001`、`M_C01_Station_Internal_Mural_001`、`M_C01_Station_Internal_Stairs_001`、`M_C01_Station_Pool_001`、`M_C01_Station_Road_001_01`、`M_C01_Station_Road_003_01`、`M_C01_Station_Road_005_01`、`M_C01_Station_Shed_001_01`、`M_C01_Station_Stairs_001`、`M_C01_Station_Stairs_002`、`M_C01_Station_UniversalPattern_Decal_002`、`M_C01_Stele_001`、`M_C01_Turnstile_001`、`M_C02_MetalBox_001_01`、`M_C02_MetalStoneBox_001_01`、`M_C02_MetalStoneBox_002_01` |
| 1.0000/1.0000/1.0000 | `_Albedo0` | 2 | `M_RailwayStation_1_001_T4M`、`M_RailwayStation_1_002_T4M` |
| 1.4980/1.4980/1.4980 | `_BaseCol` | 2 | `M_Smoke102_00_03`、`M_Smoke350_00_50` |
| 0.6887/0.6887/0.6887 | `_BaseColor0` | 1 | `M_C00_Train_Inside_Wall_003_01` |
| 0.8962/0.8438/0.7652 | `_BaseColor0` | 1 | `M_C01_ExteriorWalLeaking_001_01` |
| 0.5301/0.5895/0.7453 | `_BaseColor0` | 1 | `M_C01_GeneralBlue_001_01` |
| 1.0000/1.0000/1.0000 | `_baseCol` | 1 | `M_C01_POI_RailwayStation_1_Sky_001` |
| 0.3020/0.4510/0.8314 | `_BaseCol` | 1 | `M_C01_SkyCube_Fog_001_01` |
| 0.2691/0.4169/0.5660 | `_BaseCol` | 1 | `M_C01_SkyCube_Fog_001_02` |
| 1.0000/0.9513/0.8726 | `_BaseColor0` | 1 | `M_C01_Station_TriangleWall_Decal_001` |
| 0.2941/0.4087/0.7725 | `_BaseColor0` | 1 | `M_C01_Station_UniversalPattern_Decal_001` |


（上表按"应填值"分组，每组的名字即受影响材质全集；`来源属性` 是 `mats_full.json` 里该值的出处。）

**结论（事实）**：76 条灰里 **67 条应该是纯白**——即现在的 0.72/0.71/0.69 让这些材质的反照率被整体压暗约 28%，这不是"某几个材质错"，而是**全场景共用的默认色**泄漏。其余 9 条是带色 tint（烟 1.498 HDR、雾盒蓝 0.302/0.451/0.831 等）。

**补丁**

| # | 文件 : 行 | 改什么 | 影响面 | 验证 |
|---|---|---|---|---|
| B-2a（治本） | `work/mat_export.py:182` | 循环改为 `('_BaseColor0', '_BaseColor', '_Color', '_MainColor', '_TintColor', '_BaseCol', '_baseCol', '_Albedo0')`（顺序即优先级：`_BaseColor0` 是 MultiLayer/T4M 的层 0 染色，最具体）。 | 下次重导 176/全部材质时生效。 | 重导后 `materials.json` 里 `color == [0.72,0.71,0.69]` 的条数应为 0（除非原版真是灰）。 |
| B-2b（本次落地） | `D:\tools\test\materials_array.json`（76 行的 `r/g/b`） | 按上表逐组改值。建议写成一次性 patch 脚本（照 `tmp/cmp/patch_mats.py` 的形状，从 `mats_full.json` 读值、只改 `'0.72/0.71/0.69'` 命中项、写前备份 `materials_array.before_color.json`），不要手改。 | **76/176 材质**（43%），全部有真值来源（`DefaultMaterial` 不在其中）。 | 改后 `python tmp/audit/tex_mat/s3_fixes.py`，`color_fix` 列应全 0；出图对比：站房墙面/地面应整体提亮约 1/0.72。 |
| B-2c（提醒） | 同上 | `DefaultMaterial` 是唯一"真没有颜色来源"的（`m_SavedProperties` 全空），它的灰可以保留；本清单里它**不在** 76 条内（76 条全部有真值）。 | 1 个材质。 | — |

**风险（推断）**：67 个材质从 0.72 灰变成 1.0 白会**整体提亮**，可能打破现有 `tmp/cmp` 的亮度基线（`HANDOVER.md` §11.7 那套数字）。建议先在一张表上试、出对比图，再全量。

### 2.3 bug 3：`smooth` 找 `_Glossiness`，但原版只给 `_Roughness`

**事实（根因）**：`work/mat_export.py:190-191`
```python
for fname, field in (('_Metallic', 'metallic'), ('_Glossiness', 'smoothness'),
                     ('_Smoothness', 'smoothness')):
```
**没有 `_Roughness`**。而 176 个材质里 **`_Glossiness` 出现 0 次、`_Roughness` 出现 88 次**（`mats_full.json` 实测）→ 88 个全部落到 `mats_array.py:76` 的 `float(v.get('smoothness') or 0.35)`。
**事实（两套兜底）**：表里 `smooth` 分布 = 0.35×79、0.22×49（**49 条全是 `M_Rock_HLOD_*`**）、0.0×29、其它。0.22 是上一版 `mats_array.py` 的兜底（后被 `cliff_tune.py` 保留），0.35 是当前版兜底 ⇒ 印证"这张表是两次运行合并的产物"。
**事实（正确值）**：`1 - _Roughness`。反证：表里 5 条非 1.0 的已经对上了，正是按这个式子算的 —— `M_C00_BlackWall_001_01` `0.758`→表 0.242、`M_C00_Train_Inside_Floor_001_01` `0.630`→0.370、`M_C00_Train_Inside_Floor_001_01_Decal` `0.441`→0.559、`M_C00_Train_Outside_001_01` `0.864`→0.136、`M_C00_WhiteWall_001_01` `0.950`→0.050。`_Roughness=1.0` 占 71/88（Unity 里 1.0 = 全粗糙 = smooth 0），另有 9 条 `1.0` 在表里已经是 0.0（也对）。

**受影响清单（74 条，14 条已对）**：

| 应填 smooth | 表里现值 | `_Roughness` | 条数 | 受影响材质 |
|---|---|---|---|---|
| 0.0000 | 0.35 | 1.0000 | 57 | `M_C00_Train_Inside_Wall_003_01`、`M_C01_Chair_001`、`M_C01_Chair_002`、`M_C01_Chair_003`、`M_C01_CrabLair_Stairs_001_01`、`M_C01_CrabLair_Tunnel_Road_002`、`M_C01_DecorativeDecal_001_01`、`M_C01_Desk_001`、`M_C01_Desk_002`、`M_C01_ExteriorWalLeaking_001_01`、`M_C01_ExteriorWall_002_01`、`M_C01_ExteriorWall_002_02`、`M_C01_ExteriorWall_002_05`、`M_C01_ExteriorWall_002_06`、`M_C01_GeneraMetalSkirtingLine_001_01`、`M_C01_GeneralBlackFloor_001_01`、`M_C01_GeneralBlack_001_01`、`M_C01_GeneralBlack_001_02`、`M_C01_GeneralBluekFloor_001_01`、`M_C01_GeneralMetal_001_01`、`M_C01_GeneralMetal_001_06`、`M_C01_GeneralMetal_001_07`、`M_C01_Jar_001_01`、`M_C01_Pillar_001`、`M_C01_Plaza_Ornaments_001`、`M_C01_RS_Station_Ground_007_T4M`、`M_C01_RS_Station_Mural_001_02`、`M_C01_RS_Station_Room_A_Wall_001_T4M`、`M_C01_RS_Station_Room_A_Wall_004_01_T4M`、`M_C01_RS_Station_Room_E_Wall_004_T4M`、`M_C01_Rock_003_01`、`M_C01_Sculpture_001`、`M_C01_Station_ColumnHead_001`、`M_C01_Station_Columnbase_001`、`M_C01_Station_Crane_001`、`M_C01_Station_Door_001_01`、`M_C01_Station_Door_001_02_01`、`M_C01_Station_Door_001_02_02`、`M_C01_Station_Door_lines`、`M_C01_Station_Handrail_001_01`、`M_C01_Station_Handrail_001_02`、`M_C01_Station_InternalGuard_001`、`M_C01_Station_Internal_Mural_001`、`M_C01_Station_Internal_Stairs_001`、`M_C01_Station_Pool_001`、`M_C01_Station_Road_001_01`、`M_C01_Station_Road_003_01`、`M_C01_Station_Road_005_01`、`M_C01_Station_Shed_001_01`、`M_C01_Station_Stairs_001`、`M_C01_Station_Stairs_002`、`M_C01_Station_TriangleWall_Decal_001`、`M_C01_Stele_001`、`M_C01_Turnstile_001`、`M_C02_MetalBox_001_01`、`M_C02_MetalStoneBox_001_01`、`M_C02_MetalStoneBox_002_01` |
| 0.0000 | 0.15 | 1.0000 | 5 | `M_C01_Station_Billboard_001`、`M_C01_Station_Billboard_002`、`M_C01_Station_Billboard_003`、`M_RS_Billboard_X`、`M_RS_Billboard_Y` |
| 0.0100 | 0.35 | 0.9900 | 2 | `M_C01_GeneralBlue_001_02`、`M_C01_Sculpture_004` |
| 0.2000 | 0.35 | 0.8000 | 2 | `M_C01_Station_UniversalPattern_Decal_001`、`M_C01_Station_UniversalPattern_Decal_002` |
| 0.2210 | 0.35 | 0.7790 | 2 | `M_C01_GeneralMetal_001_02`、`M_C01_GeneralMetal_001_03` |
| 0.3880 | 0.35 | 0.6120 | 2 | `M_C01_RS_Station_Room_A_Floor_001_T4M`、`M_C01_RS_Station_Room_E_Wall_005_T4M` |
| 0.1550 | 0.35 | 0.8450 | 1 | `M_C01_RS_Station_Room_E_Floor_001_02_T4M` |
| 0.2230 | 0.35 | 0.7770 | 1 | `M_C01_GeneralBlue_001_01` |
| 0.2660 | 0.35 | 0.7340 | 1 | `M_C01_RS_Station_Bridge_Floor_T4M` |
| 0.4240 | 0.35 | 0.5760 | 1 | `M_C01_RS_Station_Room_F_Wall_005_08_T4M` |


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
