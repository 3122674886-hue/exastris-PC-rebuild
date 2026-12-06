# 材质 `smooth` / `_Roughness` / `_NormalTex.B` 语义判定

日期：2026-12-06  
范围：`D:\tools\test\materials_array.json` v1、`D:\Desktop\ExAstris\tmp\matfix\materials_array_v2.json`、88 个带 `_Roughness` 的材质。  
性质：**只读判定**。未开 Unity、未改任何已有文件、未 commit。新文件只在 `D:\Desktop\ExAstris\tmp\audit\rough_sem\`。

**一句话结论**：`_NormalTex.B` 是粗糙度贴图，`_Roughness` 是乘在 B 上的材质标量；真公式是 `roughness = _Roughness × B`。62 条 `_Roughness=1` 的材质里没有一条 B≈1（B mean 0.165–0.885），所以 v2 把它们设成 `smooth=0` 是错的，会把 46 条可见材质的粗糙度从 0.115–0.835 硬拉到 1.0。只有 2 条没有 normal 的可以保持 0。我方 `*_nrm` 进包是 BC5（59/62 条），B/A 在导入时就丢了，所以“运行时采样 B”这条路当前不走通；正确做法是把 `1−B` 烘进材质表（或重导入 BC7 后改 shader）。

## 1. 命令

全部在 `D:\Desktop\ExAstris\tmp\audit\rough_sem\` 下执行，Python 为 `C:/Users/ASUS/.dsh/dsh-runtimes/dsh-primary-runtime/dependencies/python/python.exe`。

```bat
python probe_b.py        :: 读 mats_full.json / v1 / v2 / diff_rows.json，解 _NormalTex PNG，算 B/A 统计
python analyze.py        :: 分组统计、相关性、推荐值 -> b_stats_rec.json / recommended_smooth.csv
python make_report.py    :: 生成本报告
python s6_sym.py Elrond/Object 0 0 --out obj_p0_frag.txt
python s6_sym.py Elrond/Object 25 0 --out obj_p25_frag.txt
python s6_sym.py Elrond/MultiLayer 0 0 --out ml_p0_frag.txt
python s6_sym.py Elrond/Decal 0 0 --out dec_p0_frag.txt
python s6_sym.py Elrond/Billboard 0 0 --out bb_p0_frag.txt
python s6_sym.py Elrond/Scene/Rock 0 0 --out rock_p0_frag.txt
:: s6_sym.py 在 D:\Desktop\ExAstris\tmp\audit\shader_decode\，输出写到 rough_sem\
```

没有修改任何已有文件；`s6_sym.py` 是只读反编译器，`--out` 只写 `rough_sem\`；`probe_b.py`/`analyze.py` 只读输入，只写 `rough_sem\`。

## 2. 证据

### 2.1 着色器：B 是粗糙度输入，A 是金属度，`_Roughness` 是乘数

原始资产的中文美术注释（`D:\Desktop\ExAstris\tmp\audit\mat_attr\shader_props.txt`）：

- `:4` `_NormalTex type=4 flags=4 deftex=bump desc=RG:法线|B:粗糙|A:金属`
- `:5` `_Metallic 金属度`；`:6` `_Roughness 粗糙度`
- `:27` `Elrond/Object_HLOD` 的 `_NormalTex` 是 `RGB:世界空间法线 A:粗糙`（另一套语义，本文的 88 条不含 HLOD）

`Elrond/Object` 片元 SPIR-V 的反编译（`obj_p0_frag.txt`，由 `s6_sym.py` 从 `mats_full.json` 的 `compressedBlob` 解出）：

```text
  3: v53 = sample(v51, v55);                 ; _BaseColorTex（反射名 _BaseColorTex offset 16）
  4: v71 = sample(v69, v55);                 ; _NormalTex（反射名 _NormalTex offset 4）
  5: v72 = ((v71[0], v71[1]) * ?) * ?;       ; 只用 RG 重建 XY
  9: v81[2] = sqrt(v84);                     ; Z = sqrt(1-x^2-y^2)
 25: v125 = ((v71[2], v71[3]) * (v34[2], v34[3]));  ; (B,A) * (roughScalar, metalScalar)
 26: v186 = baseColor.rgb * v34[5].rgb;      ; 材质 base color
199: v200 = ... v34[2] ...;                   ; roughScalar 进入粗糙度链
207: ... v125[0] ...;                         ; B*roughScalar 进入高光/环境反射
212: ... v125[0] ...;                         ; 同上
```

同一模式在 `obj_p25_frag.txt:25`、`ml_p0_frag.txt:22-23`（`Elrond/MultiLayer`）、`dec_p0_frag.txt:25`（`Elrond/Decal`）、`bb_p0_frag.txt:25`（`Elrond/Billboard`）都出现：**采样 normal 的第 2/3 分量，分别乘两个 per-material 标量，再进入粗糙度/金属度链**。

因此：

- **实测**：B 与 A 被当作两个独立通道读取，且各乘一个材质标量；B 的去向是粗糙度/高光链，A 的去向是金属度链。
- **实测**：normal 的 RG 只用于重建法线 XY，Z 由 `sqrt` 重建；B/A 不参与 `UnpackNormal`。
- **推断（高置信）**：两个标量就是 `_Roughness` 和 `_Metallic`。依据是属性注释、`_Metallic` 与 A=金属度的对应、以及 R=1 时 B 原样通过；反射表里这两个 float 名字被 Unity 剥掉了（`_Roughness`/`_Metallic` 在 97 个 Object 程序里都搜不到，只有 `_NormalTex`/`_SPEFF` 还在）。名字顺序不影响 R=1 的 62 条：`B*1=B`。

我方 shader `D:\tools\test\scene\proj\ExportedProject\Assets\Shaders\ExAstrisBakeryLit.shader`：

- `:45` `_Glossiness ("Smoothness", Range(0,1)) = 0.35`
- `:561` `float3 nTS = UnpackNormal(tex2D(_BumpMap, i.uv));` —— 只解 RG，B/A 完全没用
- `:716` `float gloss = saturate(_Glossiness);`
- `:717` `envMip = max(0, _EnvMip * (1.35 - 0.95*gloss));` —— gloss=0 时环境 mip 最大，反射最糊
- `:783` `specPow = max(2, _SpecPower * exp2(6*(gloss-0.35)));` —— gloss=0 时高光指数约为 0.35 时的 1/4.3

所以材质表里的 `smooth` 就是 `_Glossiness` 的直接来源；把它设 0 不只是“稍微哑”，而是把环境反射拉到最糊、高光瓣拉到最宽。

### 2.2 B 通道统计：不是常数 1，也不是 `1−_Roughness` 的副本

数据来自 `probe_b.py`：88 个材质，86 个能解到 `_NormalTex` PNG（2 个空槽）。PNG 从 `mats_full.json` 的 texenv `path` 把 `.raw` 换成 `.png` 得到；与项目 `Assets/Textures` 的同名 PNG 逐像素一致（抽了 `T_C02_MetalStoneBox_001_01_NRM`、`T_C01_Chair_001_NRM`、`T_C02_Gold_001_NRM` 三条，B/A 均值完全相同）。

**跨材质相关性**（`1−R` vs B mean）：

- 全部 88 条：Pearson **0.0481**，Spearman **0.1488**
- 按唯一贴图去重 64 条：Pearson **0.0000263**，Spearman **0.1117**
- 62 条 to0：Pearson 不适用（`1−R` 恒 0）；12 条 nonzero：Pearson **0.1435**，Spearman **0.0847**；14 条 already：Pearson **−0.0090**，Spearman **0.2292**

结论：**B 与 `1−R` 不相关**。如果 B 只是 `1−R` 的重复，应该看到强相关；实际是 0.05 量级。

**62 条那批的 B 分布**（60 条有 PNG）：

- B mean：平均 **0.6053**，中位 **0.6665**，范围 **0.165–0.885**
- B std：平均 **0.1237**，中位 **0.1190**，最大 **0.3212**
- B 的 p90−p10 中位 **0.292**；只有 **4/60** 的像素有 ≥90% 落在中位 ±0.02 内（即 56/60 是明显有纹理变化的图）
- **0/60** 的 B mean ≥ 0.95；**0/60** ≥ 0.90；**0/60** ≤ 0.05；B 的 frac≥0.98 中位仅 0.002

所以 62 条里**没有任何一条**是“B 恒定≈1.0、粗糙度没写进 B”的。它们的 B 是 0.165–0.885 的真实粗糙度纹理；把 `smooth` 设 0 等于在这张纹理的粗糙度上再乘 1.0 的材质粗糙度，结果就是全 1.0。

**同贴图不同 R 的对照**：`T_C02_Gold_001_NRM`（B 0.084 / A 0.918）同时被 `M_C00_Golden_01`（R=1，v1 smooth 0）和 `M_C01_GeneralMetal_001_02/03`（R=0.779，v2 0.221）使用。按 `1−R*B`：前者应为 **0.916**，后者应为 **0.934**；v1/v2 给的是 0 和 0.221。同一张 B 不可能同时对应“全哑金”和“近镜面金”，说明错的是材质表，不是 B。

### 2.3 我方工程的进包格式：62 条里 59 条 BC5，1 条 normal 缺失，2 条无 normal

`Assets/Textures/T_C02_MetalStoneBox_001_01_NRM.png.meta`：

- `:55 textureType: 1`（Normal map）
- `:10 sRGBTexture: 0`；`:32 maxTextureSize: 2048`
- `:81-83` Standalone 覆盖：`maxTextureSize: 2048`，`textureFormat: 27`

651 个 meta 的 platformSettings 条目分布：format **25 ×362**、**27 ×59**、**26 ×21**、**-1 ×860**；`textureType: 1` 恰好 59 个，且全部是 format 27。结合导入代码（`ApplyTexRoles.cs:39-42` normal→`TextureImporterType.NormalMap`+`TextureImporterFormat.BC5`；`TextureImportSettings.cs:126` `plan.format = TextureImporterFormat.BC5`），**27 = BC5**、25 = BC7、26 = BC4。

包内字节数（`D:\Desktop\ExAstris\tmp\cmp\packed_h7_1.tsv`）：

- `:3` `5592432 ... T_C02_MetalStoneBox_001_01_NRM.png`，2048²：5,592,432 / 2048² = **1.333 B/px**
- `:17` `1398128 ... T_C01_Station_Door_001_02_01_NRM.png`，1024²：1,398,128 / 1024² = **1.333 B/px**

1.333 B/px 含完整 mip 链（4/3 系数）正好是 **8 bpp 基图 = BC5**；BC7 也是 8 bpp，但 BC7 不会配 `textureType:1`/format 27，且 BC7 用于颜色贴图（25）。BC5 只有 RG 两个通道，**B/A 在导入时就被丢弃**，运行时 `UnpackNormal` 拿到的也只有 RG。

逐条对 62 条：

- **59 条**的 `_NormalTex` 在 `Assets/Textures` 里是 `(textureType=1, format=27)` BC5
- **1 条** `M_C01_Rock_003_01` 的 `T_C01_Rock_003_01_NRM` 在 `Assets/Textures` 里**没有 PNG 也没有 meta**（只有 `_DO` 反照率）；原始 PNG 在 `out/assets` 里，B=0.836，但项目运行时没有这张 normal
- **2 条**没有 normal：`M_C01_ExteriorWalLeaking_001_01`、`M_C01_Station_Billboard_002`

因此对 62 条来说，**B/A 在运行时全部不可用**（59 条 BC5 丢通道 + 1 条贴图缺失 + 2 条无贴图）。这不是“也许丢了”，是 `.meta` 字段 + 包内 1.333 B/px 的实测。

例外：12 条 nonzero 里的 `M_C01_RS_Station_Room_F_Wall_005_08_T4M` 用的 `T_C01_ExternalWallMixedBrushing_002_13_T4M_NRM` 是 `(textureType=0, format=-1)` Auto，可能保留 B/A；但我方 shader 仍然只 `UnpackNormal`，所以即使有也读不到。

### 2.4 构建器的 `metalTrim` 覆盖：13/62 条最终不是 0

`Assets/Editor/BuildMapScene2.cs`：

- `:1294-1295` `m.SetFloat("_Metallic", it.metallic); m.SetFloat("_Glossiness", it.smooth);`
- `:1303-1327` `metalTrim = it.metallic>=0.9 && name 含 Metal|ColumnHead|Columnbase|Handrail|Pillar|Skirting`，命中后 `:1313` `m.SetFloat("_Glossiness", EnvFloat("EXA_METALGLOSS", 0.62f));`
- `:1386-1389` BluekFloor 再强制 `_Glossiness=0.62`

v2 的 `metallic` 与 v1 完全相同（73 条 1.0、13 条 0.0、2 条 0.99；`diff_rows.json` 里 metallic diff = 0），所以这个门槛仍然生效。**13 条** 62 条材质被覆盖到 0.62，v2 给 0 对它们没有可见影响：

`GeneraMetalSkirtingLine_001_01`、`GeneralBluekFloor_001_01`、`GeneralMetal_001_01/06/07`、`Pillar_001`、`Station_ColumnHead_001`、`Station_Columnbase_001`、`Station_Handrail_001_01/02`、`MetalBox_001_01`、`MetalStoneBox_001/002`。

剩下的 **49 条** 才是 v2 真正会改到的：**46 条**有 B 且 shader 已证 B 参与（37 Object + 3 Decal + 4 MultiLayer + 2 Billboard），1 条 Rock（B 用法未证），2 条无 normal。

## 3. 数字

### 3.1 62 条：13 条被 builder 覆盖，46 条有 B 且可直接改，1 条 Rock 特殊，2 条无 normal

**A. 13 条最终被 BuildMapScene2 强制 0.62（v2=0 不生效，但数据仍应填对）**

| 材质 | shader | B mean | v1 | v2 | 建议 | 说明 |
|---|---|---|---|---|---|---|
| M_C01_GeneraMetalSkirtingLine_001_01 | Object | 0.412 | 0.35 | 0.000 | 0.588 | BuildMapScene2 强制 .62 |
| M_C01_GeneralBluekFloor_001_01 | Object | 0.668 | 0.35 | 0.000 | 0.332 | BuildMapScene2 强制 .62 |
| M_C01_GeneralMetal_001_01 | Object | 0.304 | 0.35 | 0.000 | 0.696 | BuildMapScene2 强制 .62 |
| M_C01_GeneralMetal_001_06 | Object | 0.304 | 0.35 | 0.000 | 0.696 | BuildMapScene2 强制 .62 |
| M_C01_GeneralMetal_001_07 | Object | 0.304 | 0.35 | 0.000 | 0.696 | BuildMapScene2 强制 .62 |
| M_C01_Pillar_001 | Object | 0.688 | 0.35 | 0.000 | 0.312 | BuildMapScene2 强制 .62 |
| M_C01_Station_ColumnHead_001 | Object | 0.474 | 0.35 | 0.000 | 0.526 | BuildMapScene2 强制 .62 |
| M_C01_Station_Columnbase_001 | Object | 0.612 | 0.35 | 0.000 | 0.388 | BuildMapScene2 强制 .62 |
| M_C01_Station_Handrail_001_01 | Object | 0.698 | 0.35 | 0.000 | 0.302 | BuildMapScene2 强制 .62 |
| M_C01_Station_Handrail_001_02 | Object | 0.775 | 0.35 | 0.000 | 0.225 | BuildMapScene2 强制 .62 |
| M_C02_MetalBox_001_01 | Object | 0.289 | 0.35 | 0.000 | 0.711 | BuildMapScene2 强制 .62 |
| M_C02_MetalStoneBox_001_01 | Object | 0.718 | 0.35 | 0.000 | 0.282 | BuildMapScene2 强制 .62 |
| M_C02_MetalStoneBox_002_01 | Object | 0.718 | 0.35 | 0.000 | 0.282 | BuildMapScene2 强制 .62 |

**B. 46 条有 B、shader 已证 B 参与、且不被 builder 覆盖（真正会变哑的）**

| 材质 | shader | B mean | B std | v1 | v2 | 建议 |
|---|---|---|---|---|---|---|
| M_C01_GeneralBlackFloor_001_01 | Object | 0.165 | 0.048 | 0.35 | 0.000 | 0.835 |
| M_C01_Desk_001 | Object | 0.186 | 0.125 | 0.35 | 0.000 | 0.814 |
| M_C01_Jar_001_01 | Object | 0.280 | 0.086 | 0.35 | 0.000 | 0.720 |
| M_C01_Station_Door_lines | Decal | 0.316 | 0.033 | 0.35 | 0.000 | 0.684 |
| M_C01_Desk_002 | Object | 0.341 | 0.071 | 0.35 | 0.000 | 0.659 |
| M_C01_Turnstile_001 | Object | 0.373 | 0.116 | 0.35 | 0.000 | 0.627 |
| M_C01_ExteriorWall_002_06 | Object | 0.411 | 0.056 | 0.35 | 0.000 | 0.589 |
| M_C01_Station_Billboard_003 | Object | 0.461 | 0.197 | 0.15 | 0.000 | 0.539 |
| M_RS_Billboard_X | Billboard | 0.461 | 0.197 | 0.15 | 0.000 | 0.539 |
| M_RS_Billboard_Y | Billboard | 0.461 | 0.197 | 0.15 | 0.000 | 0.539 |
| M_C01_Station_Door_001_02_02 | Object | 0.461 | 0.208 | 0.35 | 0.000 | 0.539 |
| M_C01_GeneralBlack_001_01 | Object | 0.462 | 0.021 | 0.35 | 0.000 | 0.538 |
| M_C01_Chair_001 | Object | 0.486 | 0.321 | 0.35 | 0.000 | 0.514 |
| M_C01_Stele_001 | Object | 0.503 | 0.204 | 0.35 | 0.000 | 0.497 |
| M_C01_Plaza_Ornaments_001 | Object | 0.549 | 0.141 | 0.35 | 0.000 | 0.451 |
| M_C01_RS_Station_Mural_001_02 | Object | 0.554 | 0.172 | 0.35 | 0.000 | 0.446 |
| M_C01_Station_TriangleWall_Decal_001 | Decal | 0.562 | 0.069 | 0.35 | 0.000 | 0.438 |
| M_C01_ExteriorWall_002_01 | Object | 0.596 | 0.086 | 0.35 | 0.000 | 0.404 |
| M_C01_Station_Door_001_02_01 | Object | 0.609 | 0.199 | 0.35 | 0.000 | 0.391 |
| M_C01_Station_Door_001_01 | Object | 0.626 | 0.239 | 0.35 | 0.000 | 0.374 |
| M_C01_DecorativeDecal_001_01 | Decal | 0.629 | 0.112 | 0.35 | 0.000 | 0.371 |
| M_C01_Sculpture_001 | Object | 0.645 | 0.148 | 0.35 | 0.000 | 0.355 |
| M_C01_GeneralBlack_001_02 | Object | 0.666 | 0.088 | 0.35 | 0.000 | 0.334 |
| M_C01_Station_Road_005_01 | Object | 0.667 | 0.143 | 0.35 | 0.000 | 0.333 |
| M_C01_Station_Billboard_001 | Object | 0.684 | 0.252 | 0.15 | 0.000 | 0.316 |
| M_C01_Station_Stairs_001 | Object | 0.685 | 0.135 | 0.35 | 0.000 | 0.315 |
| M_C01_Chair_002 | Object | 0.694 | 0.087 | 0.35 | 0.000 | 0.306 |
| M_C00_Train_Inside_Wall_003_01 | Object | 0.697 | 0.021 | 0.35 | 0.000 | 0.303 |
| M_C01_Chair_003 | Object | 0.703 | 0.132 | 0.35 | 0.000 | 0.297 |
| M_C01_ExteriorWall_002_05 | Object | 0.729 | 0.056 | 0.35 | 0.000 | 0.271 |
| M_C01_RS_Station_Ground_007_T4M | MultiLayer | 0.729 | 0.056 | 0.35 | 0.000 | 0.271 |
| M_C01_Station_Shed_001_01 | Object | 0.754 | 0.080 | 0.35 | 0.000 | 0.246 |
| M_C01_CrabLair_Tunnel_Road_002 | Object | 0.754 | 0.162 | 0.35 | 0.000 | 0.246 |
| M_C01_CrabLair_Stairs_001_01 | Object | 0.757 | 0.109 | 0.35 | 0.000 | 0.243 |
| M_C01_Station_Road_003_01 | Object | 0.765 | 0.163 | 0.35 | 0.000 | 0.235 |
| M_C01_Station_Road_001_01 | Object | 0.774 | 0.138 | 0.35 | 0.000 | 0.226 |
| M_C01_Station_Internal_Mural_001 | Object | 0.774 | 0.238 | 0.35 | 0.000 | 0.226 |
| M_C01_Station_InternalGuard_001 | Object | 0.820 | 0.163 | 0.35 | 0.000 | 0.180 |
| M_C01_Station_Internal_Stairs_001 | Object | 0.824 | 0.101 | 0.35 | 0.000 | 0.176 |
| M_C01_ExteriorWall_002_02 | Object | 0.835 | 0.043 | 0.35 | 0.000 | 0.165 |
| M_C01_RS_Station_Room_A_Wall_001_T4M | MultiLayer | 0.835 | 0.043 | 0.35 | 0.000 | 0.165 |
| M_C01_RS_Station_Room_A_Wall_004_01_T4M | MultiLayer | 0.835 | 0.043 | 0.35 | 0.000 | 0.165 |
| M_C01_RS_Station_Room_E_Wall_004_T4M | MultiLayer | 0.835 | 0.043 | 0.35 | 0.000 | 0.165 |
| M_C01_Station_Crane_001 | Object | 0.837 | 0.129 | 0.35 | 0.000 | 0.163 |
| M_C01_Station_Stairs_002 | Object | 0.840 | 0.088 | 0.35 | 0.000 | 0.160 |
| M_C01_Station_Pool_001 | Object | 0.885 | 0.167 | 0.35 | 0.000 | 0.115 |

**C. 1 条 Rock：B=0.836，但 `Elrond/Scene/Rock` 的 B 用法没有在本轮证明**

| 材质 | shader | B mean | v1 | v2 | 建议 | 说明 |
|---|---|---|---|---|---|---|
| M_C01_Rock_003_01 | Scene/Rock | 0.836 | 0.35 | 0.000 | 0.164 | Rock 着色器 B 用法未证实 |

**D. 2 条无 normal，保持 0 可以接受**

| 材质 | shader | v1 | v2 | 建议 | 说明 |
|---|---|---|---|---|---|
| M_C01_ExteriorWalLeaking_001_01 | Decal | 0.35 | 0.000 | 0.000 | 无 normal，默认 bump B=1 |
| M_C01_Station_Billboard_002 | Object | 0.15 | 0.000 | 0.000 | 无 normal，默认 bump B=1 |

### 3.2 12 条 nonzero：v2 的 `1−R` 也系统偏哑

| 材质 | shader | R | B mean | v2 | 建议 | Δ(v2-建议) |
|---|---|---|---|---|---|---|
| M_C01_GeneralBlue_001_01 | Object | 0.777 | 0.624 | 0.223 | 0.515 | -0.292 |
| M_C01_GeneralBlue_001_02 | Object | 0.990 | 0.624 | 0.010 | 0.382 | -0.372 |
| M_C01_GeneralMetal_001_02 | Object | 0.779 | 0.084 | 0.221 | 0.934 | -0.713 |
| M_C01_GeneralMetal_001_03 | Object | 0.779 | 0.084 | 0.221 | 0.934 | -0.713 |
| M_C01_RS_Station_Bridge_Floor_T4M | MultiLayer | 0.734 | 0.835 | 0.266 | 0.387 | -0.121 |
| M_C01_RS_Station_Room_A_Floor_001_T4M | MultiLayer | 0.612 | 0.835 | 0.388 | 0.489 | -0.101 |
| M_C01_RS_Station_Room_E_Floor_001_02_T4M | MultiLayer | 0.845 | 0.835 | 0.155 | 0.294 | -0.139 |
| M_C01_RS_Station_Room_E_Wall_005_T4M | MultiLayer | 0.612 | 0.835 | 0.388 | 0.489 | -0.101 |
| M_C01_RS_Station_Room_F_Wall_005_08_T4M | MultiLayer | 0.576 | 0.797 | 0.424 | 0.541 | -0.117 |
| M_C01_Sculpture_004 | Object | 0.990 | 0.840 | 0.010 | 0.168 | -0.158 |
| M_C01_Station_UniversalPattern_Decal_001 | Decal | 0.800 | 0.565 | 0.200 | 0.548 | -0.348 |
| M_C01_Station_UniversalPattern_Decal_002 | Decal | 0.800 | 0.565 | 0.200 | 0.548 | -0.348 |

最刺眼的是 `GeneralMetal_001_02/03`（共用 Gold 的 B=0.084，v2 给 0.221，建议 0.934）和 `GeneralBlue_001_02`（B=0.990，v2 给 0.010，建议 0.382）。如果只改 62 条而不动这 12 条，金件仍然会明显偏哑。

### 3.3 14 条“本来就对”：只是在旧公式下对，B 模型下 9 条是 0 的错

| 材质 | R | B mean | v1 | 建议 1-R*B |
|---|---|---|---|---|
| M_C00_BlackWall_001_01 | 0.758 | 0.793 | 0.242 | 0.399 |
| M_C00_Black_01 | 1.000 | 0.759 | 0.000 | 0.241 |
| M_C00_Golden_01 | 1.000 | 0.084 | 0.000 | 0.916 |
| M_C00_Train_Bed_001_01 | 1.000 | 0.428 | 0.000 | 0.572 |
| M_C00_Train_Inside_Floor_001_01 | 0.630 | 0.904 | 0.370 | 0.431 |
| M_C00_Train_Inside_Floor_001_01_Decal | 0.441 | 0.304 | 0.559 | 0.866 |
| M_C00_Train_Inside_Wall_001_01 | 1.000 | 0.697 | 0.000 | 0.303 |
| M_C00_Train_Inside_Wall_002_01 | 1.000 | 0.697 | 0.000 | 0.303 |
| M_C00_Train_Inside_Window_002_01 | 1.000 | 0.219 | 0.000 | 0.781 |
| M_C00_Train_Outside_001_01 | 0.864 | 0.603 | 0.136 | 0.479 |
| M_C00_WhiteWall_001_01 | 0.950 | 0.793 | 0.050 | 0.247 |
| M_C00_WhiteWall_001_01_T4M | 1.000 | 0.793 | 0.000 | 0.207 |
| M_C00_WhiteWall_001_02 | 1.000 | 0.858 | 0.000 | 0.142 |
| M_C02_TriangleWall_Decal_001 | 1.000 | 0.562 | 0.000 | 0.438 |

这 14 条 v1 恰好等于 `1−R`，所以旧表“对”；但 B 模型下 9 条 v1=0 的 B 在 0.084–0.858，建议 0.142–0.916。v2 不会碰它们（diff 里没有），所以 v2 的 71 条 rough 0 里包含这 9 条旧错。

### 3.4 误差量级

- 62 条对 B 目标：v1（0.35/0.15）MAE **0.168**，中位 0.156，最大 0.485，16/60 误差 >0.2
- 62 条对 B 目标：v2=0 MAE **0.395**，中位 0.334，最大 0.835，50/60 误差 >0.2
- v2 会让 88 条 rough 里的 **71 条** smooth=0（62 新 + 9 旧），v1 只有 9 条 0

## 4. 结论

### 4.1 (A) 还是 (B)：都不是，正确的是 `roughness = _Roughness × B`

这道题的二选一把语义切错了：

- B 通道**是**真粗糙度（(A) 的一半），所以不能把 B 当无意义。
- `_Roughness` **不是**“真粗糙度的唯一来源”（(B) 的一半），它是乘在 B 上的材质标量；`_Roughness=1` 只表示“不额外调”，不表示“粗糙度=1”。

**判据**：

1. SPIR-V 实测：B/A 被采样后分别乘两个 per-material 标量，B 进入粗糙度/高光链，A 进入金属度链（2.1）。
2. 62 条的 B 没有一条恒定≈1：mean 0.165–0.885，std 平均 0.124，56/60 是明显有纹理的图；B 与 `1−R` 相关性 ≈0.05（2.2）。
3. 同贴图 Gold 在 R=1 与 R=0.779 两个材质上，B 相同但 v1/v2 给 0 与 0.221；按 B 模型应为 0.916 与 0.934（2.2）。
4. 62 条的 B/A 在进包时已被 BC5 丢掉（59 条），所以“运行时再采样 B”不可行；这反而说明材质表必须自己把 B 的效应烘进去（2.3）。

所以对 62 条：**不是“该不该切 0”的二选一，而是“0 是错的，应该填 `1−B`”**。

### 4.2 62 条该切 / 不该切 / 只切一部分

- **按 v2 的 0 切：一条都不该切**（除了 2 条无 normal）。
- **只切一部分**：只有 **2 条** 可以保持 0：`M_C01_ExteriorWalLeaking_001_01`、`M_C01_Station_Billboard_002`（`_NormalTex` 空，默认 bump B=1，R=1 ⇒ rough=1 ⇒ smooth=0）。
- **Rock 单独**：`M_C01_Rock_003_01` 的 B=0.836 ⇒ 建议 0.164；但 `Elrond/Scene/Rock` 是否读 B 本轮没证死。如果确认它只读 `_Roughness`，这条可以留 0；否则填 0.164。**不要把它算进“B 恒定≈1”的那类**，它不是。
- **其余 59 条**：填 `1−Bmean`（R=1），见 3.1 表；其中 13 条会被 builder 覆盖 0.62，但表里仍应写对，避免 builder 改动后暴露。

判据一句话：**Bmean ≥ 0.95 或没有 normal ⇒ 可以 0；否则 `1−Bmean`**。60 条有 B 的里 0 条满足 Bmean≥0.95；所以只有 2 条无 normal 走 0。

### 4.3 若不该切，v2 这 62 条填什么

首选（本轮可落地，不需改 shader/重导入）：

```text
smooth = clamp(1 - _Roughness * Bmean, 0, 1)
# 62 条 _Roughness=1 => smooth = 1 - Bmean
```

- 62 条的建议值在 `recommended_smooth.csv` / `smooth_v3_62.json`，范围 **0.115–0.835**，中位 0.334。
- 12 条 nonzero 同样用 `1−R*Bmean`，见 3.2；不要用 v2 的 `1−R`。
- 9 条旧 0（Gold、Train 墙、WhiteWall 等）也应一并改成 `1−Bmean`，否则金件仍是全哑。

退而求其次（如果不想逐材质给值）：**保留 v1 的 0.35/0.15**，不要用 0。v1 对 B 目标的 MAE 0.168，v2=0 是 0.395；0.35 恰好接近 62 条的中位目标 0.334，作为常数比 0 好得多。但它会系统性高估墙/岩石（目标 0.16 左右）并低估黑地板/桌子（目标 0.8 左右）。

理想（要改 shader + 重导入，超出本轮只读范围）：把 `*_nrm` 重导入为 BC7/BC3 保留 B/A，shader 里 `smooth = 1 - _Roughness * _NormalTex.B`，材质表只填 `_Roughness`。这样 62 条 R=1 的材质可以原样保留 B 的空间变化；但当前 59 条是 BC5，B 已经没了，不能直接这么做。

### 4.4 画面后果

**如果按 v2 切 62 条到 0（且 (A) 成立）：**

- 13 条金属装饰被 builder 强制 0.62，基本看不出变化（GeneralMetal、MetalBox、MetalStoneBox、ColumnHead、Columnbase、Handrail、Pillar、Skirting、BluekFloor）。
- 2 条无 normal 的 0 是对的，无明显问题。
- 46 条有 B 的会变哑，其中 **13 条目标 >0.5** 最明显：`GeneralBlackFloor`（0.835→0，高光指数 ×32.2）、`Desk_001`（0.814→0，×29.5）、`Jar`（0.720→0，×20.0）、`Station_Door_lines`（0.684→0，×17.2）、`Desk_002`（0.659→0，×15.5）、`Turnstile`（0.627→0，×13.6）、`ExteriorWall_002_06`（0.589→0，×11.6）、`Billboard_003/RS_X/RS_Y`（0.539→0，×9.4）、`Door_001_02_02`（0.539→0）、`GeneralBlack_001_01`（0.538→0）、`Chair_001`（0.514→0，×8.5）。
- 典型画面：车站黑色抛光地面失去长条窗影/顶棚反射，变成均匀灰黑；桌子、罐子、转门、门框、椅子失去边缘高光；广告牌/标牌失去面光；`ExteriorWall_002_06` 这类墙的湿反光变平。
- 18 条目标 0.115–0.297 的墙/路/岩石/楼梯变化较小（0 vs 0.16，高光指数约差 1.9×），但仍会比原版略哑；`Station_Pool` 目标 0.115 最接近 0，几乎看不出。
- Rock 若实际上只读 `_Roughness`，0 可能对；若读 B，0 会让岩石从 0.164 变全哑，属于中等偏差。

**如果 (B) 成立而我们没切（保留 v1）：**

- 57 条 0.35 对目标 0.115–0.835：墙/路/岩石会偏高光（0.35 vs 0.16），黑地板/桌子会偏低光（0.35 vs 0.8），但 MAE 0.168，属于“整体偏一点”，不会出现 0 那种整片死哑。
- 4 条 0.15 的 billboard 目标 0.316–0.539 会明显偏哑；另 1 条 0.15（Billboard_002）无 normal，目标 0，保持 0 即可。
- 9 条旧 0（Gold、Train 墙、WhiteWall 等）仍然全哑；这是 v1 就存在的问题，v2 不修。

结论：**切 0 的损失远大于不切**；v2 的 62 条 0 是本轮最该拦下的改动。

## 5. 坑 / 未验证

1. **`_Roughness`/`_Metallic` 的变量名是推断**：SPIR-V 反射表里这两个 float 名字被剥了（97 个 Object 程序里 `_Roughness`/`_Metallic` 字符串都不存在），只剩 `_NormalTex`/`_SPEFF`。B*scalar、A*scalar 的结构是实测；scalar 的具体名字由注释/语义/默认值推断。对 62 条 R=1 无影响（B 原样通过）。
2. **1.333 B/px 是“包内字节数 / 像素数”推算，不是直接解析 Texture2D 头**：UnityPy 未安装，未从 `resources.assets` 读 `m_Format`。但 `.meta` 的 `textureType:1` + Standalone `textureFormat:27` + 59 个 textureType:1 全部 format 27 + 导入代码显式 BC5，三者一致；BC5 是 8 bpp，与 1.333 含 mip 完全吻合。
3. **B mean 是整图算术平均，不是按 UV/顶点/ splat 权重加权**：对 MultiLayer 4 条，`_BaseNormalTex` 只是基础层，实际混合权重会改变有效粗糙度；这 4 条的建议值精度低于 Object/Decal。
4. **Rock 是唯一没证死 B 用法的**：`Elrond/Scene/Rock` 的 SPIR-V 里连 `_NormalTex` 名字都没有，代码结构也和 Object 不同；0.164 是按 B 模型给的，若它只读 `_Roughness` 则应 0。
5. **1 条 normal 在项目里缺失**：`M_C01_Rock_003_01` 的 `T_C01_Rock_003_01_NRM` 只有 `out/assets` 原图，`Assets/Textures` 没有；运行时可能根本没有 normal，B 更不可用。
6. **1 条 Auto 例外**：`T_C01_ExternalWallMixedBrushing_002_13_T4M_NRM` 是 `(0,-1)`，可能保留 B/A；但不在 62 条，且在 12 条里，shader 也没读。
7. **`diff_report.md` 的 14 条“已对”是循环证据**：它们只是“v1 已等于 `1−R`”，不是独立验证；B 模型下 9 条是 0 的错。不要把“14/14 满足 `1−R`”当成 `1−R` 语义正确的证据。
8. **没做 Unity 内视觉 A/B**：本轮只读，未开 Unity、未 build、未截图。画面后果是按 `_EnvMip`/`_SpecPower` 公式和材质列表推的，不是渲染实测。
9. **49 个重名材质 occurrence**：v2 以审计的 albedo 最优为准；本轮直接沿用 v2 的 name→材质映射，没有重新选 occurrence。

## 6. 下一步

1. **生成 v3 材质表**：对 88 条 rough 全部用 `smooth = clamp(1 - _Roughness*Bmean, 0, 1)`；62 条用 `smooth_v3_62.json`，12 条和 9 条旧 0 一并改。
2. **62 条里只保留 2 条无 normal 为 0**；Rock 先按 0.164 填，等 Rock shader 确认后再定。
3. **在 Unity 里做 3 组 A/B**（需另开授权，本轮不做）：黑地板/桌子/罐子（高光损失最明显）、墙面/岩石（0 vs 0.16 的轻微差别）、金件（`GeneralMetal_001_02/03` 的 0.934 vs 0.221）。
4. **如果决定走 B 采样**：先把 59 条 `_NRM` 重导入为 BC7/BC3，再改 `ExAstrisBakeryLit.shader` 读 `_NormalTex.B`；否则不要承诺“运行时采样 B”。
5. **修 `M_C01_Rock_003_01` 的 normal 缺失**：确认 `T_C01_Rock_003_01_NRM` 是否应导入 `Assets/Textures`；当前它不在项目里。

---

附：逐条数据 `b_stats_rec.json`、`recommended_smooth.csv`、`smooth_v3_62.json`；探针 `probe_b.py`；SPIR-V 反编译 `obj_p0_frag.txt`、`obj_p25_frag.txt`、`ml_p0_frag.txt`、`dec_p0_frag.txt`、`bb_p0_frag.txt`、`rock_p0_frag.txt`。