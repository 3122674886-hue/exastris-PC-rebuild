# 原版后处理：参数全量 + 体积混合（c01_railwaystation）

## 2026-12-06 11:10  6 个 c01 profile 的组件/字段全解、Tonemapping=ACES、两个机位的 Volume 混合结果、LUT 解码、曝光曲线读数都出来了；只读，没改任何已有文件

**做了什么**

只在 `D:\Desktop\ExAstris\tmp\audit\post_params\` 下新建了 8 个只读脚本和 6 个中间数据文件，没动任何已有文件、没开 Unity、没 commit：

| 文件 | 作用 |
| --- | --- |
| `layouts.py` | Unity 序列化尺寸表（每种 `VolumeParameter` 的字节数）+ 按 `dump.cs` 手工布局的 `parse_component()`；被下面所有脚本复用 |
| `extract_all.py` | 解全部 141 个 `VolumeProfile` → `parsed_profiles.json`（141/141，字节闭合 0 失配） |
| `show_c01.py` | 打印 c01 六个 profile 的组件与字段 |
| `vols_c01.py` | 手工解析原生类（GameObject/Transform/BoxCollider，包内无 TypeTree）× 矩阵合成 → 18 个 `Volume` 的世界 OBB、优先级、两个机位的 weight → `volumes_c01_blend.json` |
| `vols_bundle.py` | 同上的通用版：给一个 bundle 名就列出它的全部 `Volume` 与权重（用于找全局 Volume） |
| `census.py` | 141 个 profile 的组件类型直方图 |
| `lut_probe2.py` / `lut_export.py` | 两张 LUT 的头部与像素解码 → `lut_info.json`、`lut_002_01.npy`、`lut_002_02.npy` |
| `dump_md.py` | 把六个 profile 的字段导出成 markdown 表 → `c01_params.md`（本报告第 3.1 节的来源） |

**证据**

全部命令用 `C:/Users/ASUS/.dsh/dsh-runtimes/dsh-primary-runtime/dependencies/python/python.exe`，在 `D:\Desktop\ExAstris\tmp\audit\post_params\` 下跑：

```
python extract_all.py     # 141 profiles, total_mismatch=0 → parsed_profiles.json
python census.py          # 组件类型直方图（见 3.3）
python show_c01.py        # c01 六个 profile 全字段
python dump_md.py         # → c01_params.md (15322 B)
python vols_c01.py        # 18 volumes, 世界 OBB + 两机位 weight → volumes_c01_blend.json
python lut_probe2.py      # 两张 LUT: 33x33x33 RGBAHalf, data offset 136, 中性轴 33 点 → lut_info.json
python lut_export.py      # → lut_002_01.npy / lut_002_02.npy (shape (33,33,33,4), 索引 [b,g,r])
```

关键来源逐条：

- 组件布局：`out/il2cpp/dump.cs` 里每个类的字段声明（`Bloom` 263300、`GRNAutoExposure` 263672、`ScreenSpaceGodRay` 264054、`SkyAtmosphere` 264138、`Tonemapping` 264492、`Vignette` 264590、`VolumetricCloud` 264686、`ColorLookup` 各自一块）；枚举 `TonemappingMode` `dump.cs:264476`（None=0, CUSTOM_ACES=1, ACES=2）、`CloudQuality` 264640、`LightingQuality` 264656。
- `Volume` 字段顺序：`dump.cs:186556-186600` —— `bool isGlobal; float priority; float blendDistance; float weight; VolumeProfile sharedProfile;`，与原始字节完全对上（isGlobal 在 `(32+nameLen+3)&~3`，priority +4，blendDistance +8，weight +12，profile PPtr +16）。
- `VolumeManager`：`dump.cs:186733`，含 `Dictionary<int,List<WeightedVolume>> preAllVolumes`、`m_SortedVolumes`、`m_TempColliders`，以及 GRN 自己加的 `EffectMergeLut`/`UpdateMergeLut`；`WeightedVolume`（`dump.cs:186703`）= `{ Volume volume; float weight; }`。
- 组件「启用/停用」字节：`VolumeComponent` 的第一个序列化字段 `bool active`（`dump.cs:186790` 附近），实测 `PP_C01_POI_RailwayStation_1_01` 的 `ColorAdjustments` 原始头 48 字节处是 `(0, 0)`，hexdump 为 `...195efa79d3617c0810000000436f6c6f7241646a7573746d656e7473`（name 在 32，长度 16，字段体在 48）。
- LUT：`asset` 表按 pathID 查得三条（`7726750468451397713` / `4608456129759333290` / `-6585002129597532861` / `-8585010040406315138`），raw blob 在 `out/assets/hot/...`；两张 c01 LUT 的原始 sha256 见 `lut_npy_info.json`。
- 场景全局 Volume：`assets/res/maps/c01/sublevels/env/map_c01_poi_environment_env.prefab.ab`，用 `vols_bundle.py` 列表得到 `isGlobal=true, priority=0, blendDistance=40, weight=1 → PP_C01_Environment_01.asset`。

**结论**

### 3.1 六个 c01 profile 的后处理组件与全部字段

完整展开在 `c01_params.md`（15 KB，逐字段）。要点表：

| profile | 组件（active） | 关键字段值 |
| --- | --- | --- |
| `_1_01`（164 B，8 组件） | **Bloom**(1) / ScreenSpacePlanarReflection(1) / HeightFog(1) / **ColorLookup**(1) / **ScreenSpaceGodRay**(1) / **GRNLensFlare**(1) / VolumetricCloud(**0**) / ColorAdjustments(**0**) | Bloom: thr **1.2**, intensity **1.0**, scatter **0.5**, clamp 65472(未覆盖), particleThreshold 1.8 / particleIntensity 2.7 / particleScatter 0, characterThreshold 0.9 / characterIntensity 0, tint (1,1,1,1), highQualityFiltering **false**, skipIterations **2**, dirtTexture None / dirtIntensity 0, AfterLUT **false**；ColorLookup: tex=**002_01**, contribution **0.454**, interpFactorHighestPrio 1.0；GodRay: enable, intensity **0.3**, strength **8.0**, blurDist **1.5**, centerColor **(1.059274,1.059274,1.059274,1)**, scatterColor **(0.168269,0.274677,0.450786,1)**；SSPR: enable, DepthClipValue 1e-05, ApplyBlur true, HDPattem false, DebugPattern false；LensFlare: Enabled(未覆盖 true), flareAssets pathID 6069965099243958232 |
| `_1_02`（80 B，1 组件） | ColorLookup(1) | tex = `C02_Post_Process_Generalindoor_LUT_1`（pathID −6585002129597532861）, contribution **1.0** |
| `_1_03`（80 B，1 组件） | ColorLookup(1) | tex = **002_01**, contribution **1.0** |
| `_1_04`（80 B，1 组件） | ColorLookup(1) | tex = **002_02**, contribution **1.0** |
| `_1_05`（152 B，7 组件） | Bloom(1) / SSPR(1) / HeightFog(1) / ColorLookup(1) / GodRay(1) / GRNLensFlare(1) / VolumetricCloud(**1**) | Bloom thr **1.0**（其余同 `_1_01`）；ColorLookup contribution **1.0**；GodRay 同 `_1_01`；HeightFog 更浓：DepthFogEnd 1168、HeightFogOpacity **0.695**、HeightFogEnd **−244.4**、HeightFogDepth **20**、HeightFogDepthFar **40**、HeightFogColor (0.160784,0.176471,0.470588,1)；VolumetricCloud: maxDistance **20000**, heightLower **−100**, heightUpper **78**, cloudBaseScale **1**, cloudShapeBottomWeight **2.75**, cloudDetailScale **22**, detailNoiseWeight **0.825**, detailReductionDistance **1500**, nearDensityScale 0.25, farDensityScale −0.5, scatterFactor **0.275**, fogEffect **0.33**, numSteps 64, taa true |
| `_2_01`（80 B，1 组件） | GRNAutoExposure(1) | 见 3.6 |
| `_2_02` / `_2_03` | 不是独立 profile：这两个 Volume 引用的都是 `_2_01` | — |

`_1_01` 的 HeightFog（fog 已另行交付，这里只留档）：FogEnabled true, DepthFogOpacity 0.3, DepthFogStart 0, DepthFogEnd 6000, DepthFogPow 10, DepthFogHeight 10000, DepthFogColor (0.114142,0.226511,0.896226,1), HeightFogOpacity 0.887, HeightFogStart 0, HeightFogEnd −643.5, HeightFogPow 4, HeightFogDepth 1000, HeightFogDepthFar 1e7(未覆盖), HeightFogColor (0.231132,0.363948,1,1)(未覆盖), HeightFog01* 全部未覆盖, FogClearParam (0,0,0,0)。

**两个「已知值」其实是废值**：`ColorAdjustments`（contrast **10** / saturation **−5** / postExposure 0 / hueShift 0 / colorFilter 白）在 `_1_01` 里 **active=0**，`VolumetricCloud` 在 `_1_01` 里也 **active=0**。Unity 的 Volume 组件停用即不参与 override，所以这两个组件在我们两个机位**不产生任何效果**。之前把它当"原版对比度 10 / 饱和 −5"是误读。

### 3.2 Tonemapping：ACES（Unity 定义的 ACES，不是 Neutral）

- c01 的六个 POI profile **一个都没有 Tonemapping 组件**；它来自场景全局 Volume：`PP_C01_Environment_01.asset` 的 `Tonemapping.mode = 2`。
- `TonemappingMode`（`dump.cs:264476`）= `None=0, CUSTOM_ACES=1, ACES=2`，**枚举里没有 Neutral**（这是 GRN 改过的枚举）。所以 mode 2 = **ACES**；`CUSTOM_ACES` 是另一条自定义曲线，用它的只有战斗 profile `Battle_CustomACES.asset`。
- 全库 31 个 Tonemapping 组件逐个数过，`mode` 全部 = 2（PP_C01_Environment_01、PP_C02_Environment_02、C00_Global、PP_RV、Battle_CustomACES、PP_C03_*、PP_UI_*、Carved_Post、PP_Credits）。

### 3.3 141 个 profile 的组件类型全集（除 HeightFog 外没有遗漏）

HeightFog 77、Bloom 77、ColorLookup 76、GRNAutoExposure 53、VolumetricCloud 49、GRNLensFlare 43、Tonemapping 31、Vignette 30、GRNDepthOfField 27、ScreenSpacePlanarReflection 17、ScreenSpaceGodRay 16、ColorAdjustments 15、GIBright 13、TemporalAntiAliasingUpsampling 9、SceneProxyShadow 8、TemporalAA 6、RadialBlur 3、GRNMotionBlur 2、SkyAtmosphere 1、WhiteBalance 1、UVDistortion 1、PlanarReflection 1。

c01 六 profile 只用到其中 8 种；**没有** DepthOfField / MotionBlur / RadialBlur / WhiteBalance / SkyAtmosphere / GIBright / UVDistortion。

### 3.4 体积混合：18 个 Volume 与两个机位的最终值

规则（`VolumeManager`/`Volume` 签名 + core RP 10 语义，GRN 只加了 `WeightedVolume` 缓存）：按 `priority` **升序**依次叠加，每个 Volume 的权重 = `weight × (isGlobal ? 1 : clamp01(1 − 距离/blendDistance))`，距离是机位到碰撞体包围盒的距离（**在盒内 = 0**，即 blend 只向盒外衰减）；同一参数被多次覆盖时按权重 lerp，后叠加者权重为 0 时等同跳过。**同 priority 的先后顺序无法从 IL2CPP 确定**（见第 4 节），但下面两个机位的结论对所有顺序都成立。

18 个 Volume 的世界 OBB（中心 / 全尺寸）与权重：

| # | Volume GameObject | priority | blendDistance | profile | 盒中心(world) | 盒尺寸 | start 权重 | ind 权重 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | `_1_03` | 4 | 6 | `_1_03` | (−1097.94, −55.58, 41.46) | (80.3, 8.9, 80.4) | 0 | **0.8828** |
| 2 | `_1_03` | 4 | 6 | `_1_03` | (3.17, −69.58, 54.17) | (58.8, 8.9, 55.5) | 0 | 0 |
| 3 | `_1_01` | 5 | 2 | `_1_01` | (−1114.91, −55.42, 108.63) | (689.3, 72.8, 687.9) | **1.0** | **1.0** |
| 4 | `_1_01` | 5 | 2 | `_1_01` | (−32.32, −69.42, −5.33) | (411.9, 72.8, 567.8) | 0 | 0 |
| 5 | `_1_02` | 5 | 3 | `_1_02` | (−1096.48, −60.38, 42.94) | (86.2, 10.9, 86.3) | 0 | **1.0** |
| 6 | `_1_02` | 5 | 3 | `_1_02` | (1.09, −74.38, 54.15) | (67.1, 10.9, 55.5) | 0 | 0 |
| 7 | `_1_02_1` | 10 | 2 | `_1_02` | (−1115.93, −58.22, 43.50) | (17.4, 10.9, 17.4) | 0 | 0 |
| 8 | `_1_02_1` | 10 | 2 | `_1_02` | (14.44, −72.22, 40.00) | (13.8, 10.9, 11.0) | 0 | 0 |
| 9 | `_1_04` | 10 | 10 | `_1_04` | (−1072.80, −56.91, 67.53) | (78.6, 13.9, 79.1) | 0 | **0.2454** |
| 10 | `_1_04` | 10 | 10 | `_1_04` | (−33.05, −70.91, 53.51) | (82.7, 13.9, 29.5) | 0 | 0 |
| 11 | `_1_05` | 10 | 1 | `_1_05` | (−949.94, −57.78, −154.84) | (228.5, 69.9, 272.1) | 0 | 0 |
| 12 | `_1_05` | 10 | 1 | `_1_05` | (37.32, −71.78, 297.62) | (348.4, 69.9, 347.3) | 0 | 0 |
| 13 | `_2_01` | 20 | 1 | `_2_01` | (−1096.72, −61.23, 109.53) | (143.0, 30.2, 142.2) | 0 | 0 |
| 14 | `_2_01` | 20 | 1 | `_2_01` | (−45.83, −75.23, 6.89) | (53.5, 30.2, 149.3) | 0 | 0 |
| 15 | `_2_02` | 20 | 1 | `_2_01` | (−1130.43, −61.23, 67.45) | (128.0, 30.2, 127.8) | 0 | **1.0** |
| 16 | `_2_02` | 20 | 1 | `_2_01` | (7.77, −75.23, 12.81) | (82.7, 30.2, 99.2) | 0 | 0 |
| 17 | `_2_03` | 20 | 1 | `_2_01` | (−1076.94, −61.23, 16.72) | (101.7, 30.2, 101.8) | 0 | 0 |
| 18 | `_2_03` | 20 | 1 | `_2_01` | (5.82, −75.23, 86.51) | (76.5, 30.2, 68.3) | 0 | 0 |

外加全局 Volume：`isGlobal=true, priority=0, blendDistance=40, weight=1 → PP_C01_Environment_01`（`map_c01_poi_environment_env.prefab`，两个机位都恒 weight 1）。

**机位 A `start/orig/sky` = (−1138.6, −55, 143)**：只有 #3 `_1_01`（prio 5）权重 1.0；prio 20 的自动曝光盒（#13）盒边离机位 6.2 m > blend 1 → 权重 0。最终参数：

| 参数 | 最终值 | 来源 |
| --- | --- | --- |
| Tonemapping.mode | **ACES (2)** | 全局 |
| 曝光 | `autoExposureEnabled=true`，曲线 + `exposureClampRange (1.0, 6.0)`，`exposureModification 0` | 全局 |
| Vignette | intensity **0.285**, smoothness **0.35**, mode 0, areaMode 0, color 黑, center (0.5,0.5) | 全局 |
| Bloom | threshold **1.2**, intensity **1.0**, scatter 0.5, clamp 65472, particle(1.8/2.7), character(0.9/0), highQualityFiltering false, skipIterations 2, tint 白, dirt 无, AfterLUT false | `_1_01` |
| ColorLookup | tex **002_01**, contribution **0.454** | `_1_01` |
| GodRay | enable, intensity **0.3**, strength **8.0**, blurDist **1.5**, centerColor 1.059274, scatterColor (0.168,0.275,0.451) | `_1_01` |
| SSPR | enable, DepthClipValue 1e-05, ApplyBlur true | `_1_01` |
| LensFlare | Enabled, flareAssets 6069965099243958232 | `_1_01` |
| VolumetricCloud / ColorAdjustments / HeightFog01 | 全部 **不生效**（active=0 或未覆盖） | `_1_01` |

**机位 B `ind` = (−1100, −58.5, 52)**：生效 `_1_01`(1.0)、`_1_02`(1.0)、`_2_02`(1.0)、`_1_03`(0.8828)、`_1_04`(0.2454)。逐参数叠加：

| 参数 | 最终值 | 推导 |
| --- | --- | --- |
| Tonemapping.mode | **ACES (2)** | 全局 |
| 曝光 | 与 A 同曲线，但 `exposureClampRange (1.0, **1.1**)`（`_2_02` prio20 权重 1 覆盖） | 全局 → `_2_01` |
| Vignette | 0.285 / 0.35（无人覆盖） | 全局 |
| Bloom | 只有 `_1_01` 提供 → 与机位 A 完全相同（thr 1.2 / int 1.0 / scatter 0.5） | `_1_01` |
| ColorLookup | 三个候选：`_1_01` 002_01@0.454、`_1_02` C02-indoor@1.0、`_1_03` 002_01@1.0、`_1_04` **002_02@1.0**（prio 最高 10）。取 **tex=002_02, contribution=1.0** | 见下 |
| GodRay | 同机位 A | `_1_01` |
| SSPR / LensFlare | 同机位 A | `_1_01` |
| HeightFog | 同机位 A（`_1_05` 的浓雾在 700 m 外，权重 0） | `_1_01` |

ColorLookup 的取法是这里唯一的推断点：GRN 给 `ColorLookup` 加了 `highestPrioTex` / `secondHighestPrioTex` / `interpFactorHighestPrio` 三个字段，语义显然是"最高优先级的 LUT 胜出，`interpFactorHighestPrio` 控制在它和第二高之间插值"。`interpFactorHighestPrio = 1.0` ⇒ 完全用最高优先级那张 = `_1_04` 的 **002_02**，contribution 也取它的 **1.0**。（若 GRN 实际按权重加权平均，contribution ≈ 0.826、纹理仍是最高优先级那张；两种取法下"机位 B 的 LUT 与我们此前假设的 002_01@0.454 不同"这一点都成立。）

**这就是"我们压坏暗部"的直接对账**：原版这两个机位的曝光倍数下限就是 **1.0**（`exposureClampRange` 下界；`ind` 处上界 1.1），而我们 `EXA_EXPOSURE=0.55` + `EXA_HIGAIN=0.86` 相当于把线性亮度再乘 **0.473**。按我们的 shader（`ExAstrisPost.shader:110-122`：`pow 2.2 → ×_Exposure → aces → pow 1/2.2 → ×_HighScale(+_Lift)`）反推：p25 灰阶 75.7 → 线性 0.0682 → ×0.473 = 0.0323 → ACES(0.0323) = **0.0222** → 灰阶 45.5 → ×0.86 = **39.2**（实测 43.8，差额来自 bloom 与整帧分布）。**要让 p25 保持在 76，曝光必须 ≈0.97–1.0（且 `_HighScale`=1）**，这正好等于原版自动曝光的 clamp 下界。

### 3.5 LUT 资产

| 项 | 结论 |
| --- | --- |
| pathID 7726750468451397713 | `Assets/ArtRes/Env/C01/C01_POI_RailwayStation_1/Maps/LUT/C01_Post_Process_RailwayStation_1_002_01.cube`，bundle `.../lut/c01_post_process_railwaystation_1_002_01.cube.ab`，类 `Texture3D` |
| 第二张（机位 B 最高优先级） | pathID 4608456129759333290 = `.../LUT/C01_Post_Process_RailwayStation_1_002_02.cube`，**内嵌在 chunk bundle** `assets/res/maps/c01/chunks/c01_railwaystation.prefab.ab` 里 |
| 第三张（`_1_02`） | pathID −6585002129597532861 = `Assets/ArtRes/Env/C02/C02_Global/LUT/C02_Post_Process_Generalindoor_LUT_1.cube` |
| CG 专用（不进站体） | −8585010040406315138 = `..._001_01_CG.cube` |
| 尺寸/格式 | **33×33×33，RGBAHalf**，单 mip；raw 287632 B，像素块从 **offset 136** 起，287496 B = 33³×8 精确闭合 |
| 2D strip 还是 3D | **3D 纹理**（`Texture3D`，class 117），不是 2D strip |
| 能否解出像素 | 能，已解：rgb ∈ [0,1]，alpha ∈ [0,1]；35935/35937 个 texel 的 alpha=1（只有 17 个 texel 三通道全 0） |
| 内存顺序 | **r 最快、b 最外**（flat = r + 33·(g + 33·b)）；numpy `(33,33,33,4)` 因此按 `[b,g,r]` 索引 |
| 是否 sRGB | 纹理的 sRGB 标志未直接断言；像素本身在 0..1 且曲线形状是"显影后"的样子，倾向 **sRGB/显示域**（推断） |
| 曲线内容（中性轴，Rec709 亮度） | i=0→0.0000，2→0.0015，4→0.0089，6→0.0210，8→0.0422，10→0.0696，12→0.1490，14→0.2716，16→0.4944，18→0.7763，**i≥20→1.0000**；即强 S 曲线：低端压黑、中段偏暖（R 抬得比 G/B 高，i=10 时 (0.123,0.056,0.049)）、**输入轴 20/32 以上直接切白** |
| 尾部异常 | i=31 → (0,1,1)、i=32 → (0,0,0)，最后两个 texel 是未初始化/填充值，采样时应避开（用 0..30 或按 32 采样点重排） |

两张 c01 LUT 的中性轴几乎同形（002_02 略更亮：i=12 时 0.2103 vs 0.1490），导出成 `lut_002_01.npy` / `lut_002_02.npy` 供离线复刻直接 `np.load`。

**没定下来的一点**：LUT 的**输入域**是 log2（URP `ColorLookup` 风格）还是线性/伽马，需要 `ColorLookup` 那个 shader 的 `_Lut_Params` 常量才能定；反编译集 `tmp/audit/shader_decode/out` 里只有 14 个 station 材质 shader（Elrond/Billboard、Elrond/Decal…），**没有后处理 shader**，所以这一步没做。中性轴表已给出，两种假设离线各跑一遍即可判定（见第 5 节）。

### 3.6 GRNAutoExposure：452 B 曲线的读法与数值

结构（`dump.cs:263672`）：`autoExposureEnabled`(bool) / `autoModeEnabled`(bool) / `envExposureCompensationCurve`(**AnimationCurveParameter**) / `exposureModification`(ClampedFloatParameter，16 B = override 4 + value 4 + min 4 + max 4) / `exposureLerpUpSpeed` / `exposureLerpDownSpeed` / `exposureEV100Range`(Vector2) / `manualExposure` / `exposureClampRange`(Vector2) / `PPColor1`(Color) / `PPColor1Alpha` / `PPColor2` / `PPColor2Alpha`。

**曲线怎么读**：`AnimationCurveParameter` = 4 B override + 4 B 关键点数 + n×28 B Keyframe + 12 B（pre/post/rot 各一个 int）。28 B 的 Keyframe = `time(f32), value(f32), inSlope(f32), outSlope(f32), weightedMode(i32), inWeight(f32), outWeight(f32)`。本曲线 `n=6, pre=2, post=2, rot=4`，所以 4+4+6×28+12 = 188 B，与 452 B 的总量闭合。**不是直方图，是 6 个关键点的分段曲线**：横轴是 **EV100**（范围 `exposureEV100Range = (−8, 4)`），纵轴是**曝光补偿**。

| # | EV100 | 补偿 | inSlope | outSlope | outWeight |
| --- | --- | --- | --- | --- | --- |
| 1 | −8.0 | **−2.979541** | 0.04616 | 0.04616 | 0.09178 |
| 2 | −5.16306 | **−2.222978** | 0.95381 | 0.95381 | 0.33333 |
| 3 | −4.26465 | **−0.748742** | 1.284 | 1.284 | 0.33333 |
| 4 | −3.36595 | **0.084403** | 0.57978 | 0.57978 | 0.33333 |
| 5 | −0.16234 | **0.829242** | 0.06964 | 0.06964 | 0.13815 |
| 6 | 4.0 | **1.000000** | 0.04102 | 0.04102 | 0.33333 |

其它字段：`exposureModification 0`、`exposureLerpUpSpeed 2.0`、`exposureLerpDownSpeed 2.0`、`exposureEV100Range (−8,4)`（min −16 / max 8）、`manualExposure 1.0`（未覆盖）、`exposureClampRange` **`start` 用全局的 (1.0, 6.0)，`ind` 被 `_2_01` 覆盖成 (1.0, 1.1)**、`PPColor1/2` 全关。

运行时换算在 `ColorUtils`（`dump.cs:185947` `ConvertEV100ToExposure`、`185945` `ComputeEV100`、`185951` `ComputeEV100FromAvgLuminance`），`GRNAutoExposureRGPass.GetEV100AtSlot`（`dump.cs:279387`）按槽位取 EV100 —— 即标准流程：直方图 → 平均亮度 → EV100 → 查曲线得补偿 → 乘/加 `exposureModification` → 按 `exposureClampRange` 截断。

**能确定的**：两个机位的曝光倍数被 clamp 在 **[1.0, 1.1]**（`ind`）和 **[1.0, 6.0]**（`start`），下界 1.0 ⇒ **这一场景的曝光倍数 ≈ 1.0**，绝不小于 1.0。**不能确定的**：曲线纵轴到底是"倍数"还是"stops"（若为 stops，`2^0.829 ≈ 1.78`，被 clamp 到 6 以内仍然可行），需要 body 才能定；两种解释下"≥1.0"这个结论不变。

### 3.7 我方 knob 映射表

我方链路（`ExAstrisPostEffect.cs:44-51`、`ExAstrisPost.shader:104-129`）：bright→H blur→V blur→composite（`pow2.2 → ×_Exposure → aces → ×_Saturation → _Lift/_HighScale → _Shadows → _TopComp → saturate`）。

| 原版 | 值 | 我方 knob | 处理建议 |
| --- | --- | --- | --- |
| `Bloom.threshold` | **1.2**（`_1_05` 1.0） | `EXA_BLOOMTHR`（现 0.85） | 设 1.2；注意原版阈值作用在**线性 HDR 亮度**，我方 bright pass 作用在**伽马域**（`ExAstrisPost.shader:32-34` 直接取 `tex2D` 后算亮度），等价阈值应换算 ≈ 1.2 的伽马表示或改成线性取样 |
| `Bloom.intensity` | **1.0** | `EXA_BLOOM`（现 0.55） | 设 1.0（配合 scatter，别只调强度） |
| `Bloom.scatter` | **0.5** | 无 | **新增** `EXA_BLOOMSCATTER`：我方只有一级 1/4 分辨率模糊，原版是 5 级 mip 金字塔按 scatter 混合 |
| `Bloom.clamp` | 65472（未覆盖，等于不钳） | 无 | 不用 |
| `Bloom.particleThreshold/Intensity/Scatter`、`character*` | 1.8/2.7/0、0.9/0 | 无 | **新增**（可选，按渲染层拆分 bright pass；我们没有粒子/角色分层，可先忽略） |
| `Bloom.highQualityFiltering` / `skipIterations` | false / **2** | 隐含 | `skipIterations=2` 对应"从第 2 级 mip 开始上采样"，我方 1/4 分辨率 ≈ 第 2 级，方向一致 |
| `Bloom.AfterLUT` | false | 无 | 顺序要求：**bloom 在 LUT 之前** |
| `Tonemapping.mode` | **ACES** | 已有 `aces()` | 建议换成 Unity 的 ACES（Stephen Hill fit），Narkowicz 近似在暗部偏高 |
| `GRNAutoExposure` | 曝光 ≈ **1.0**（clamp 下界） | `EXA_EXPOSURE`（现 0.55） | 设 **1.0**；要更"原版"就实现直方图自动曝光，但静态 1.0 已经能修掉暗部压坏 |
| `ColorLookup.texture/contribution` | 002_01@**0.454**（机位 A）/ 002_02@1.0（机位 B） | 无 | **新增** `EXA_LUT`（Texture3D）+ `EXA_LUTCONTRIB`；pass 里做 `lerp(c, lut(c), contrib)`，位置在 tonemap **之后** |
| `Vignette.intensity/smoothness` | **0.285 / 0.35** | 无 | **新增** `EXA_VIGNETTE`（+smoothness），一个很简单的新 pass |
| `ColorAdjustments.*` | 组件 **active=0** ⇒ 无效 | `EXA_SAT`（现 1.2） | 原版此处不做去饱和/加饱和；`EXA_SAT` 应回 **1.0**（1.2 是为补偿 ACES 去饱和而加的假值） |
| `ScreenSpaceGodRay` | intensity 0.3 / strength 8 / blurDist 1.5 | 无 | 新增则需深度/遮挡；先不做（见 3.8） |
| `HeightFog` | 见 3.1 | 已有雾系统（scene-lighting 域） | 不属后处理链 |

**我方有、原版根本没有对应物的 knob**（都在压暗部）：`EXA_LIFT`（黑位抬升）、`EXA_HIGAIN`（现 **0.86**，全线乘 0.86 —— 与曝光 0.55 一起把线性亮度乘到 0.473）、`EXA_SHADOWS`（空气感抬暗）、`EXA_TOPCOMP`（高光下压）。**这四个都是为了模仿一张参照图调出来的补丁，原版链路里没有任何一项**——原版对应位置上是 ACES + LUT + 自动曝光。建议：`EXA_HIGAIN→1.0`、`EXA_LIFT→0`、`EXA_SHADOWS→0`、`EXA_TOPCOMP→0`，然后用新增的 LUT + Vignette 换回原版的"味道"。

### 3.8 不可复现清单

| 组件 | 为什么在 `OnRenderImage` 里做不了 | 替代方案 |
| --- | --- | --- |
| `VolumetricCloud`（49 个 profile） | 需要逐像素光线步进 + 阴影级联 + 深度；URP render pass 里才拿得到相机体积纹理和 shadow 矩阵 | 天空盒/远景面板烘焙（现在就是这么做的）。c01 站体里该组件 active=0，**这一块不用管** |
| `ScreenSpacePlanarReflection`（`_1_01`/`_1_05` 都开） | 需要深度 + 法线 + 反射 RT，按像素反射方向重投影；内置管线 `OnRenderImage` 拿不到 GBuffer 法线 | 用 `Mirror`/平面反射相机或直接关掉；站体材质里若有金属地面会明显不同 |
| `ScreenSpaceGodRay`（intensity 0.3 / strength 8 / blurDist 1.5） | 标准实现要深度做遮挡的径向模糊；纯屏幕空间径向模糊可以做，但会漏光 | 先做无遮挡版（`_MainTex` 亮部 → 径向模糊 → 加回），强度按 0.3×8 的语义压到 0.1 以内试 |
| `TemporalAA` / `TemporalAntiAliasingUpsampling` | 需要 jitter + 运动矢量 + 历史帧，必须改渲染循环 | 用后处理 FXAA/SMAA，或提高分辨率 |
| `GRNLensFlare`（flareAssets 6069965099243958232） | 资产驱动的多元素版式光晕，需要屏幕空间遮挡查询 | 用简单的 ghost/halo 近似，或不做 |
| `GRNDepthOfField` / `GRNMotionBlur` / `RadialBlur` | 需要深度/运动矢量；c01 六 profile 里都没用到 | 不需要 |
| `SSPR`+`GodRay` 的组合光照感 | 二者都依赖 URP 的 camera color/depth 时序 | 只能在 URP 里 1:1 复现；内置管线下只能近似 |

**能 1:1 复现的**：ACES tonemap、Bloom（含 scatter 需加 mip 链）、ColorLookup（Texture3D 在 built-in 里同样可用）、Vignette、ColorAdjustments（虽然原版停用）、GRNAutoExposure（可以退化成静态 1.0，或做直方图版）。

**给别人留的坑**

1. **`ColorAdjustments` 与 `VolumetricCloud` 在 `_1_01` 里 active=0**：之前记的"contrast 10 / sat −5"是废值，别拿它当原版对比度。判断组件是否生效必须看脚本头 48 字节处的第一个 i32（`active`），不是看字段值。
2. 包里**没有 TypeTree**，原生类（GameObject/Transform/BoxCollider）必须手工解；`BoxCollider` 的 size 在 **32**、center 在 **44**（28/40 会读出 1.4e-45 级的 denormal 垃圾，得到荒唐 AABB）。`Volume` 的 `m_Name` 多半是空串，筛 Volume 要用 `mb.cls`，不要用名字。
3. **c01 chunk 的父节点 `C01_RailwayStation` 自带 135° 的 Y 旋转**（四元数 `(0, 0.924, 0, 0.383)`，位于 (−1134, 14, 82)），任何"按分量乘缩放"的 AABB 近似都会错；必须走矩阵合成。chunk 里还有**两套同名重复层级**（一套在原点），要用 `m_Father` 链上的 `m_IsActive` 挑活的那套。
4. **LUT 的输入域（log vs 线性）没定**，直接影响合成后的亮度；中性轴表和 `.npy` 都备好了，谁去验谁就能一步定案。别直接按"线性 + contribution 0.454"硬套——那样 p25 会被压到 57 左右，比现在还黑。
5. 同 priority 的叠加顺序由 IL2CPP 内部决定（`m_SortedVolumes` 的 sort 稳定性未知），`_1_02` 与 `_1_01` 都是 prio 5 且都能覆盖 ColorLookup。机位 B 的 LUT 结果有 0.454 / 0.826 / 1.0 三种可能，报告里取了"最高优先级胜出"（1.0）。
6. `TonemappingMode` 枚举被 GRN 改过：**没有 Neutral**，`CUSTOM_ACES=1` 是另一条曲线（战斗用）。照抄 Unity URP 的枚举会对错号。
7. `lut_002_01.raw` 的最后两个 texel（i=31 (0,1,1)、i=32 (0,0,0)）是垃圾位，采样时不要当成真正的白色角。

**下一步**

把 `_HighScale`/`_Lift`/`_Shadows`/`_TopComp` 归零、`EXA_EXPOSURE` 改 1.0 先出一版 A/B（预期 p25 ≈76、mean ≈110），再决定是否按 3.7 加 LUT + Vignette 两个新 pass。
