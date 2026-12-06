# `Elrond/Object_HLOD` 变体关键字 → program 索引定案（只读）— 2026-12-06

范围：Unity 2020.3.45f1c1 / IL2CPP / arm64，《来自星尘》原版着色器 blob（SMOL-V 压缩 SPIR-V，638/638 已解码）。
本次**没有**改 `shader_decode/`、`shader_tex/`、`hlod_light/`、`fog_sem/` 下任何脚本或产物，没开 Unity，没 commit。
新增文件只有 `tmp/audit/variant_key/` 与本报告。

---

## TL;DR（六个直答）

1. **keyword → program 索引：读出来了，是事实级。** 变体表就在 shader 资产里：每个 subprogram 有 `m_GlobalKeywordIndices` + `m_BlobIndex`，`m_BlobIndex` 就是 blob 里的 program 序号。`p0..p7` 对应的关键字组合见 §1 表；决定性旁证是**岩石材质的 Shader PPtr 直接写着 `MQ_TAAU_True_shaders`**（§2）。
2. **69 个 `M_Rock_HLOD*` 落在 `p1`**（`_HLOD_FULLFACTORBAKE` 单开、无 crossfade、无实例化）。LOD 淡入淡出期间引擎会多加 `_LOD_FADE_CROSSFADE` → `p3`；只有 `SRP_INSTANCING_ON` 才会去 `p5/p7`，而 69 份材质的 keyword 里没有它。旧推断“奇数组”结论对，但**旧理由（3-bit 掩码）是错的**：这张表里根本没有掩码，是显式有序数组，`_HLOD_FULLFACTORBAKE` 是 **slot 1**，不是 bit1。
3. 8 个 p 的 opcode 数、采样集、差异摘要见 §3。
4. `p1` 那个“自指累加”`%114` **不是循环内累加**：循环体（`%599`，L1210-1358）里**没有任何** `OpStore %114`，`%114.x` 是循环前算好的 alpha，循环外读一次就改写。等价表达式、初值、上界、`%435`/`%595` 来源见 §4。
5. `p2/p3/p6/p7` 的 UBO 与 `p0/p1` **完全同一套**：25 成员 PGlobals 在 8 个 p 里逐字节同布局，**雾槽就是 0x110..0x180，偏移一致**。但**旧文档的雾槽“名字配对”整体错一条**（`17` 不是 `_FogParams2` 而是 `_FogParams1`），详见 §5 的三条证明。
6. 仍读不出的部分见 §6（主要是 b1 那个 31 成员块的成员名、每个块最后一个成员的偏移、HQ/LQ 的 24 份 blob 未反汇编）。

---

## 0. 方法与可复现命令

```bat
set PY=C:/Users/ASUS/.dsh/dsh-runtimes/dsh-primary-runtime/dependencies/python/python.exe
cd /d D:\Desktop\ExAstris\tmp\audit\variant_key
%PY% vk1_variants.py      :: 7 份 shader 资产的关键字表/全局位掩码/subprogram 行 -> hlod_variants.json
%PY% vk2_pmap.py          :: 每份资产的 blob 逐 program 解码 + sha256 对 out/*.spv      -> pmap.json
%PY% vk3_ops.py           :: 8 个 p 的 opcode 普查、采样普查、尾部公共后缀           -> ops.json
%PY% vk4_loop.py          :: p1 逐灯循环的块结构/边界/初值/ExtInst 语义
%PY% vk5_ubo.py           :: 8 个 p 的 UBO 清单（复用 s3_refl 扫描）                  -> ubo_members.json
%PY% vk6_cmp.py           :: 8 个 p 的逐灯循环对照（灯缓冲绑定/步长/衰减签名）
%PY% vk7_rocks.py         :: 176 材质里 69 个 FFB 材质的 keyword / Shader PPtr / 槽位
%PY% vk8_refl_offby1.py   :: 反射表成员偏移“错一条”的三条证明
```

全部只读；`vk*` 不 import 任何会落盘的旧脚本，`vk5` 只 `import` 了 `spirv_mod`/`s3_refl` 的读函数。

---

## 1. ① keyword → program 索引（读出，事实级）

**做了什么**：把 `unnamed_-7953139951501615686.json` 的 `m_ParsedForm>m_SubShaders[0]>m_Passes[0]` 全量读出。
这个 shader 在包里共 **7 份**：

| 副本 | 路径 | subprogram 数 |
|---|---|---|
| 主表（48 变体） | `out/assets/apk/assets/shaders/unnamed_-7953139951501615686.json` | 48 |
| HQ_TAAU_False / True | `out/assets/apk/assets/shaders/{HQ}_TAAU_{False,True}_shaders/unnamed_….json` | 各 8 |
| MQ_TAAU_False / True | 同上 | 各 8 |
| LQ_TAAU_False / True | 同上 | 各 8 |

`progFragment.m_SubPrograms = 0`（这个资产只有 VS 的 subprogram 表；fragment 的变体表在**同一个 pass 的同一份 JSON**里，靠 `progVertex` 那份行表 + `m_BlobIndex` 共享 blob）。字段：
`m_BlobIndex`、`m_Channels`、`m_GlobalKeywordIndices`、`m_LocalKeywordIndices`、`m_ShaderHardwareTier=3`、`m_GpuProgramType=25`、`m_Parameters`、`m_ShaderRequirements`。

**证据（MQ_TAAU_True，也就是 `p0..p7` 的来源）**——`m_NameIndices`：
`SRP_INSTANCING_ON=2, _DEBUG_VIEW=3, _HLOD_FULLFACTORBAKE=0, _LOD_FADE_CROSSFADE=1`；`m_GlobalKeywordMask=[2,3,0,1]`（4 个关键字全是 global），`m_LocalKeywordMask=[]`，`m_ProgramMask=6`。

| 槽 | `m_BlobIndex` | `m_GlobalKeywordIndices` | 关键字组合 | = 本次的 p |
|---|---|---|---|---|
| 0 | 0 | `[]` | （无） | **p0** |
| 1 | 1 | `[0]` | `_HLOD_FULLFACTORBAKE` | **p1** |
| 2 | 2 | `[1]` | `_LOD_FADE_CROSSFADE` | **p2** |
| 3 | 3 | `[0,1]` | `_HLOD_FULLFACTORBAKE` + `_LOD_FADE_CROSSFADE` | **p3** |
| 4 | 4 | `[2]` | `SRP_INSTANCING_ON` | **p4** |
| 5 | 5 | `[2,0]` | `SRP_INSTANCING_ON` + `_HLOD_FULLFACTORBAKE` | **p5** |
| 6 | 6 | `[2,1]` | `SRP_INSTANCING_ON` + `_LOD_FADE_CROSSFADE` | **p6** |
| 7 | 7 | `[2,0,1]` | 三个全开 | **p7** |

`m_BlobIndex` → blob program 序号 → `vk2_pmap.py` 用 `lz4.block` + `smolv_dec.decode` 解出每个 program 的 SMOL 流，sha256 与 `shader_decode/out/*.spv` 对比：**program 0..7 与 p0..p7 一一对应、逐字节相同**（stream #0 = Fragment = 2489/2431 词级别的那份，stream #1 = Vertex）。主表 48 行里 MQ 段是 order 16..23，`m_BlobIndex` 也是 16..23，其中 18/19/22/23 的 sha256 与 p0/p1/p2/p3 相同（因为主表把 `_ENABLE_UPSAMPLE` 当成一个维度、把质量档当另一个维度，矩阵是同一批字节码）。

主表 48 行的 MQ 段原文：

```
order 16 blob 16 gk [5]           ['_MQ']
order 17 blob 17 gk [1,5]         ['_HLOD_FULLFACTORBAKE', '_MQ']
order 18 blob 18 gk [2,5]         ['_ENABLE_UPSAMPLE', '_MQ']
order 19 blob 19 gk [2,1,5]       ['_ENABLE_UPSAMPLE', '_HLOD_FULLFACTORBAKE', '_MQ']
order 20 blob 20 gk [3,5]         ['_LOD_FADE_CROSSFADE', '_MQ']
order 21 blob 21 gk [1,3,5]       ['_HLOD_FULLFACTORBAKE', '_LOD_FADE_CROSSFADE', '_MQ']
order 22 blob 22 gk [2,3,5]       ['_ENABLE_UPSAMPLE', '_LOD_FADE_CROSSFADE', '_MQ']
order 23 blob 23 gk [2,1,3,5]     ['_ENABLE_UPSAMPLE', '_HLOD_FULLFACTORBAKE', '_LOD_FADE_CROSSFADE', '_MQ']
```

（主表 `m_NameIndices`：`_HQ=0,_HLOD_FULLFACTORBAKE=1,_ENABLE_UPSAMPLE=2,_LOD_FADE_CROSSFADE=3,SRP_INSTANCING_ON=4,_MQ=5,_LQ=6,_DEBUG_VIEW=7`；`m_GlobalKeywordMask=[4,7,2,1,0,3,6,5]`。48 = 3 质量档 × 16，每档 8 个 {FFB,CF,UPSAMPLE} 组合 + 8 个带实例化。质量档资产则把 UPSAMPLE 拆成独立文件，所以每份 8 个。）

**六个质量档副本的槽位顺序完全一致**（`vk1` 已核 6/6）：

```
HQ/MQ 资产 m_NameIndices: SRP_INSTANCING_ON=2, _DEBUG_VIEW=3, _HLOD_FULLFACTORBAKE=0, _LOD_FADE_CROSSFADE=1
LQ   资产 m_NameIndices: SRP_INSTANCING_ON=3, _BaseColorTex=0, _DEBUG_VIEW=4, _HLOD_FULLFACTORBAKE=1, _LOD_FADE_CROSSFADE=2
```

即：**槽位语义处处相同（0 无 / 1 FFB / 2 CF / 3 FFB+CF / 4 INST / 5 INST+FFB / 6 INST+CF / 7 全开）**，只是关键字编号因 LQ 多声明了一个 `_BaseColorTex` 而整体 +1。LQ 的 `_BaseColorTex` 被声明成变体关键字但**没有任何 subprogram 用它**（8 行 gk 里从不出现 0），所以它不影响选择。

**结论**：`m_BlobIndex` 就是答案，不需要猜掩码。**旧推断“按 3-bit 掩码 `_HLOD_FULLFACTORBAKE`=bit1 → index 2 = p2”是把这个有序表误当成了位掩码**——`_HLOD_FULLFACTORBAKE` 在 8 槽表里是**关键字编号 0、槽位 1**。

---

## 2. ② 69 个岩石材质定案：**p1**（事实级）

**做了什么**：`vk7_rocks.py` 读 176 份材质全量（既有产物 `tmp/audit/mat_attr/mats_full.json`），筛 `m_ShaderKeywords` 含 `FULLFACTORBAKE` 的，输出 keyword / Shader PPtr / 贴图槽。

**证据（4 条，逐条可复现）**：

1. **69/69 的 keyword 字符串完全相同且只有这一个**：`distinct keyword strings: ['_HLOD_FULLFACTORBAKE']`；`l Keywords` 里没有 `SRP_INSTANCING_ON`、没有 `_LOD_FADE_CROSSFADE`，也没有 `_HQ/_MQ/_LQ`（质量档是管线注入的全局量，不写在材质上）。
2. **它们的 Shader PPtr 直接指向 `MQ_TAAU_True` 那份资产**：
   `distinct shader PPtr path: ['apk/assets/shaders/MQ_TAAU_True_shaders/unnamed_-7953139951501615686.json']`（69/69 同一个），`parsed.name = Elrond/Object_HLOD`。
   ⇒ 质量档/TAAU 不用猜：引擎加载的正是 §1 那张表所在的文件，`m_BlobIndex=1` 就是 `p1`。
3. **贴图槽只有 3 个，和奇数组的采样集一一对应**：`_BaseColorTex` 69/69 有图、`_RMGITexture` 69/69 有图、`_NormalTex` 0/69（空槽）。**176 份材质里根本不存在任何 lightmap 槽**（`lightmap-ish slots in all 176: []`）——没有 `_LightMap`/`_LightmapTex`/`_LMRect`。而偶数组（`p0/p2/p4/p6`）必须采 `unity_Lightmap` + `unity_LightmapInd`（`vs_TEXCOORD2`）+ `unity_SpecCube0` + `_NormalTex`；`_NormalTex` 空、无 lightmap、无 cubemap 反射 ⇒ 数据上凑不出偶数组的输入。
4. **外部旁证（主线程给的，我复核过数量）**：`D:\tools\test\bakery.json`（385061 B）里 `Rock_HLOD` / `M_Rock` / `HLOD` 出现 **0 次**；c01 岩石 uv1 是 uv0 的 f32 拷贝（`cliff-uv-2026-12-05.md` §崖壁 UV 诊断）。⇒ 原包**没有**给岩石烘 lightmap 页，偶数组的 `unity_Lightmap` 会是空纹理。

**结论**：`_HLOD_FULLFACTORBAKE` 单开 → 槽 1 → `m_BlobIndex = 1` → 与 `p1` 逐字节相同。**69 个岩石 = p1**。
**残余不确定（说清楚，不当事实）**：
- 若 HLOD 组在这帧处于 LOD 淡入淡出，引擎会额外打开 `_LOD_FADE_CROSSFADE`（global keyword）→ 选中 `p3`。`p3` 的采样集与 `p1` 同为奇数组（3 采样），只是多一个 `OpKill` + 阈值 clip（§3），所以**“奇/偶”这个判决不受影响**，只有“淡出那一帧用 p1 还是 p3”需要现场确认。
- 若渲染器开了 GPU 实例化（`SRP_INSTANCING_ON`）→ `p5`。材质 keyword 里没有它；但 `SRP_INSTANCING_ON` 是 `Shader.DrawMeshInstanced`/`enableInstancing` 侧注入的，材质表看不到。查法：prefab 里该 renderer 的 `m_EnableInstancingVariants`（未查，列入 §6）。
- **置信度：槽位映射 = 事实级（字节级哈希）；“岩石这场渲染确实选这一槽” = 高（资产路径 + keyword 双证），只差引擎侧一次现场确认。**

**为什么主线程那条“3-bit 掩码反证”被推翻而不是被解释掉**：反证的前提（存在 3-bit 掩码、`_HLOD_FULLFACTORBAKE` 是 bit1、bit 组合映射到 program 下标）在资产里**不存在**。这个 shader 是 `m_ProgramMask=6` + 显式 subprogram 数组，选择规则是“**keyword 集合完全匹配且最特化**”，槽位顺序是硬编码的枚举（0/1/2/3/4/5/6/7 = {FFB}×{CF}×{INST} 的字典序），不是位号。所以“bit1 单独在 → index 2”这条推演从第一步就不成立；它和“lightmap 数据缺失”之间不再有矛盾。

**探针设计（只有在需要现场确认“引擎选了哪个 p”时才用；结论已由资产定死，探针只做验证）**：

| 假设 | 操作 | 预期 |
|---|---|---|
| A：走奇数组（p1/p3/p5/p7） | 把 `_RMGITexture` 换成纯黑（或纯白） | 崖壁整体亮度**明显变化**（该贴图直接进 `albedo·4·RMGI` 项，§4 的 `%442*%62`）；换 `_NormalTex` 无效（奇数组不声明） |
| B：走偶数组（p0/p2/p4/p6） | 同上 | `_RMGITexture` **零影响**（该 program 的采样表里只有 binding 3/4/5/6/7，没有 8；`_RMGITexture` 连 decor 都不存在）；反过来把 `unity_Lightmap` 置空 → 画面**塌成环境色**（偶数组对空 lightmap 的反应） |

一次判定：**只改 `_RMGITexture` 一张图，看画面变不变**。变 = 奇数组，不变 = 偶数组。若还要抓 program 序号，用帧调试（RenderDoc / Snapdragon Profiler）看该 draw call 的 shader hash，与 `pmap.json` 里 8 个 SMOL 流的 sha256 对；`ShaderUtil` 路线在 IL2CPP + 无 Editor 的原版里不可用。

---

## 3. ③ 8 个 p 的 opcode 数、采样、差异

**证据**：`vk3_ops.py` → `ops.json`。opcode 计数口径：`body` = `OpFunction`..`OpFunctionEnd` 之间；`module` = 全模块。

| p | module | body | 采样数 | 采样（binding） | 关键字组合 |
|---|---|---|---|---|---|
| p0 | 2489 | 1552 | 6 | 3/4/5/6/7 + Gather 8 | — |
| p1 | 2272 | 1455 | 3 | 2, 8, Gather 3 | `_HLOD_FULLFACTORBAKE` |
| p2 | 2593 | 1644 | 6 | 同 p0 | `_LOD_FADE_CROSSFADE` |
| p3 | 2439 | 1579 | 3 | 同 p1 | FFB + CF |
| p4 | 2501 | 1556 | 6 | 同 p0 | `SRP_INSTANCING_ON` |
| p5 | 2278 | 1448 | 3 | 同 p1 | INST + FFB |
| p6 | 2656 | 1703 | 6 | 同 p0 | INST + CF |
| p7 | 2513 | 1643 | 3 | 同 p1 | INST + FFB + CF |

（binding 名：2/3=`_BaseColorTex` 视奇偶、4=`_NormalTex`、5=`unity_SpecCube0`、6=`unity_Lightmap`、7=`unity_LightmapInd`、8=偶=`_PrevDepthTexture` / 奇=`_RMGITexture`、奇 3=`_PrevDepthTexture`。见 `shader-tex-2026-12-06.md:69-71`。）

**与 p0 的 opcode 增量**（body，正=多）：

- `p1`：`AccessChain +37`、`Load -43`、`VectorShuffle -56`、`Store -10`，`SampledImage -3`、`ImageSampleImplicitLod -2`、`ImageSampleExplicitLod -1`，`FAdd -6`、`FMul -5`、`FNegate -4`、`Dot -1`。⇒ 少 3 张采样、少一堆 PBR/法线/环境光分支。
- `p2`（在 p0 上）：`Kill +1`、`BranchConditional +1`、`Label +2`、`SelectionMerge +1`、`FOrdGreaterThan +1`、`FOrdGreaterThanEqual +1`、`BitFieldUExtract +6`、`Select +3`。⇒ crossfade 的 dither/clip。
- `p4`（在 p0 上）：`IMul +1`、`Bitcast +5`、`ConvertFToU +1`。⇒ 实例 id → `UnityPerDrawArray` 取矩阵。

**尾部公共后缀**（与 p0 逐条 opcode 名从尾部对齐）：`p1/p3/p4/p5/p7 = 25 条`，`p2/p6 = 16 条`——与既有结论一致（crossfade 版尾多插了一段 clip）。这个数字的含义是“尾部 25/16 条指令完全同名同序”，可作为“变体只在头部/中段分叉”的量化依据。

---

## 4. ④ p1 的“自指累加” `%114`：等价表达式

**结论先说**：`%114` **不是循环内累加**。`vk4_loop.py` 的强制检查：`%114` 全部 17 个 `OpStore` 的行号是 `[1372, 1397, 1427, 1447, 1467, 1477, …]`，**全部在 L1365（循环出口块 `%600`）之后**；循环体 `%599`（L1210-1358）里一个都没有。所以 L1367 那次读到的 `%114.x` 是**循环前**用 `OpAccessChain %114[0]`（L712-716）写进去的 alpha 值，读一次就被 L1372 覆盖。看起来像不动点纯属 SSA 只做到块级 phi。

### 4.1 循环几何

| 项 | 值 | 证据 |
|---|---|---|
| 头/条件/体/继续/出口 | `%598` L1199 / `%602` L1203 / `%599` L1210-1358 / `%601` L1359-1364 / `%600` L1365 | `OpLoopMerge 601 0`；条件 `ULessThan(%597, %487[0])` |
| 计数器初值 | `%597 = 0`（L1196 `OpStore %597 <- %86`，`%86 = 0`） | L1196 |
| 上界 | `%487[0]` = **灯光桶计数** `bucket[2*tile]`（`%573`=binding 4，u32 数组），L1172-1180 写入 | L1172-1180 |
| 列表基址 | `%558` = `bucket[2*tile + 1]`（L1183-1186，`BitFieldInsert(1, …, 1, 31)` 取奇数下标） | L1183-1186 |
| 累加器初值 | `%595 = %373`（L1195）；`%373` = `base.rgb × _MainLightColor.rgb × (1/_Exposure 之前的标量) × alpha` 的合成项 | L1025-1032, L1195 |

### 4.2 每轮迭代（L1210-1358）

```glsl
// idx = %558 + i            (L1215, 再经 b5 间接寻址)
uint  li = idxBuf[base + i];                       // b5 (%616)   L1217-1220
vec4  Lp = posBuf[li];      // xyz=位置, w=半径      // b7 (%626)   L1222-1240
vec3  Lc = colBuf[li].xyz;                          // b6 (%655)   L1246-1256
vec3  d   = Lp.xyz - P;                             // %502        L1244   (P = vs_TEXCOORD3)
float d2  = dot(d, d);                              //             L1252-1256
float inv_r = 1.0 / Lp.w;                           // %671        L1266-1270
float t   = max(1.0 - d2 * inv_r * inv_r, 0.0);     // %697 → %701 L1286-1296
float att = (t * t) / max(d2, 0.001);               // %707 → %710 L1304-1310
vec3  L   = inversesqrt(d2) * d;                    // %713 → %719 L1311-1318   （归一化）
float nl  = clamp(dot(N, L), 0.0, 1.0);             // %732 → %736 L1331-1338   (N = vs_TEXCOORD4)
sum += vec3(kExposure) * (base.rgb * nl) * (att * Lc);
//      %746 = %744(kExposure)·%745,  %749 = %747·%748,  %751 = %749 + %595  (L1345-1356)
```

- `kExposure` = `%101`，循环前最后一次赋值是 **`1.0 / _Exposure`**（L1188-1190，`%587 = 13 → 0x0e4 _Exposure`）。
- `max(d2, 0.001)` 的 0.001 = `f32(0.00100000005)`；`ExtInst 40` = `FMax`，`ExtInst 43` = `FClamp`，`ExtInst 32` = `InverseSqrt`（GLSL.std.450 标准号，L1271/1296/1311/1337）。
- 光缓冲：`b4` 桶（u32×1，`[count][start]` 成对）、`b5` 索引（u32×1）、`b6` 颜色（u32×4 步长 = vec3+pad）、`b7` 位置+半径（u32×4 步长 = vec4）。

### 4.3 `%435` 与 `%595` 的来源

```glsl
float alpha = min(baseColor.a, clamp(dot(N, _MainLightPosition.xyz), 0.0, 1.0));  // %114.x  L706-717
vec3  mainTint = _MainLightColor.rgb;                                            // %133     L700-704 (%105=4→0x070, %130=5→0x080)
float l127  = dot(alpha * mainTint, vec3(0.298999995, 0.587000012, 0.114));      // %136.x   L725-730
%435 = vec3(l127 * alpha) * mainTint;   // = alpha²·luma(mainTint)·mainTint     //          L1029-1049
%442 = baseColor.rgb * luma(4·RMGI);    // %120 = luma(4·RMGI.rgb)              //          L718-721, L1050-1055
%595 初值 = %373;                        // = base.rgb × mainTint × 1009 段标量 × alpha
```

`%62` 在 L669 被写成 **`4.0 × _RMGITexture.rgb`**（`%54` 的 `Binding 8`，L659-672；`%27` 是 `Binding 2 = _BaseColorTex`，L652-656）——这解释了主线程看到的 `4·RMGI`。

### 4.4 循环后的等价表达式（可照抄）

```glsl
vec3 c114 = %435 * alpha + sum;                                        // %114  L1367-1372
vec3 color = %442 * (4.0 * RMGI.rgb) + c114 + vec3(alpha) * bounce;    // %62   L1374-1385
//  其中 %257 = (max(%373,0.01) / luma(max(%373,0.01))) * (luma(%127) + luma(4·RMGI))
//       %127 = alpha·_MainLightColor.rgb ；L1002-1015
//      §末尾再 += splat(%127.x)·%257，%127.x = alpha（L1380-1385）
```

展开成一行：

```
scene = base.rgb·luma(4·RMGI)·(4·RMGI)
      + alpha²·luma(LC)·LC
      + Σ_{i<n} [ (1/_Exposure) · base.rgb · clamp(dot(N, normalize(Lᵢ−P)),0,1) · attᵢ · LCᵢ ]
      + alpha·(max(G,0.01)/luma(max(G,0.01)))·(luma(alpha·LC) + luma(4·RMGI))
   attᵢ = max(1 − dᵢ²/rᵢ², 0)² / max(dᵢ², 0.001)，  dᵢ = ‖Lᵢ−P‖，  LC = _MainLightColor.rgb，  G = %373
```

**p0 对照**（主线程要求）：结构逐条同构，只是编号/缓冲绑定不同——p0 的循环尾 L1470-1519 与 p1 的 L1300-1356 一一对应（`InverseSqrt`→归一化→`att` 乘灯色→`clamp(dot(N,L))`→乘 `base.rgb`→乘标量→加到累加器 `%678`）；p0 用 `b9/b10/b11/b12` 分别做桶/索引/颜色/位置（`vk6_cmp.py`），`kExposure` 是 `%75`，乘数是 `%123`。两版**同一条公式**，`p0` 额外多 6 采样与 PBR 分支，`p1` 换成 `4·RMGI` 直乘。

---

## 5. ⑤ p2/p3/p6/p7 的 UBO 成员表（并更正一处旧错位）

### 5.1 清单（`vk5_ubo.py` + `vk6_cmp.py`）

| p | 主 UBO（25 成员） | 第二 UBO | 灯缓冲 | 备注 |
|---|---|---|---|---|
| p0 | `%47` b0 | `%467` b1（31 成员） | b9/b10/b11/b12 | |
| p1 | `%47` b0 | `%383` b1（31） | b4/b5/b6/b7 | |
| p2 | `%214` b0 | `%48` b1（31） | b9..b12 | 多 `unity_LODFade` |
| p3 | `%210` b0 | `%48` b1（31） | b4..b7 | |
| p4 | `%47` b0 | `%476` b1（1） | b9..b12 | `UnityPerDrawArray` |
| p5 | `%47` b0 | `%394` b1（1） | b4..b7 | |
| p6 | `%227` b0 | `%59` b1（1） | b9..b12 | |
| p7 | `%223` b0 | `%59` b1（1） | b4..b7 | |

（`%48` 被 p2 与 p3 共用；`%59` 被 p6 与 p7 共用。实例化版把 31 成员的 `UnityPerDraw` 换成 1 成员的数组块 `UnityPerDrawArray` + `UNITY_RUNTIME_INSTANCING_ARRAY_SIZE`。）

### 5.2 25 成员 PGlobals：**8 个 p 完全一致**，雾槽就是 0x110..0x180（同偏移、同名字）

`vk8_refl_offby1.py` 输出（p0，其余 7 个逐字节相同）：

| # | offset | 类型 | 名字 | | # | offset | 类型 | 名字 |
|---|---|---|---|---|---|---|---|---|
| 0 | 0x000 | mat4 | unity_MatrixV | | 13 | 0x0e4 | f32 | _Exposure |
| 1 | 0x040 | vec3 | _WorldSpaceCameraPos | | 14 | 0x0f0 | vec4 | _DarkenColor |
| 2 | 0x050 | vec4 | _ProjectionParams | | 15 | 0x100 | f32 | _NEGATIVEFLIM |
| 3 | 0x060 | vec4 | _ZBufferParams | | 16 | 0x104 | f32 | _Ash |
| 4 | 0x070 | vec4 | _MainLightPosition | | **17** | **0x110** | vec4 | **_FogParams1** |
| 5 | 0x080 | vec4 | _MainLightColor | | **18** | **0x120** | vec4 | **_FogColorAndOpacity1** |
| 6 | 0x090 | f32 | _ScalePercentageBias | | **19** | **0x130** | vec4 | **_FogParams2** |
| 7 | 0x0a0 | vec4 | _SceneScreenParams | | **20** | **0x140** | vec4 | **_FogColorAndOpacity2** |
| 8 | 0x0b0 | i32 | _tempDimX | | **21** | **0x150** | vec4 | **_FogParams3** |
| 9 | 0x0b4 | i32 | _tempDimY | | **22** | **0x160** | vec4 | **_FogColorAndOpacity3** |
| 10 | 0x0c0 | vec4 | _CurveKeyPars0 | | **23** | **0x170** | vec4 | **_FogDirAndPow** |
| 11 | 0x0d0 | vec4 | _CurveKeyPars1 | | **24** | **0x180** | vec4 | **_FogClearPar** |
| 12 | 0x0e0 | f32 | _CurveKeyMid | | | | | |

**答主线程的问题：是，四个 UBO 的雾槽与 p0/p1 同偏移 0x110..0x180，成员数、类型、名字逐个相同。**

### 5.3 但旧文档的“名字配对”整体错一条（必须更正）

`s3_refl.scan_records` 返回的 `off` 是**上一条记录尾部那个 dword**，不是本条成员的 `byteOffset`。三条独立证明（`vk8_refl_offby1.py`）：

1. **与 SPIR-V 真值对不上**：s3 报 `[25, 64, 80, 96, …, 368]`，而 `%45` 的 `OpMemberDecorate Offset` 是 `[0, 64, 80, …, 384]`——开头那个 25 正是**块的 memberCount**，整列往后错一位。
2. **错位后的类型自洽**：`0x040` 的成员在 SPIR-V 里是 `vec3`（反射 shape=3）→ 只能是 `_WorldSpaceCameraPos`；`0x000` 是 `arr<vec4> ×4`（mat4，64 B 正好跨到 `0x040`）→ `unity_MatrixV`；8 个雾槽全是 vec4（shape=4）；`_Ash/_NEGATIVEFLIM/_CurveKeyMid/_Exposure` 是 f32（shape=1）；`_tempDimX/Y` 是 i32。
3. **算术闭合**：块 `byteSize = 0x190`，最后一个成员 `0x180 + 16 = 0x190` ✔。

原始字节（`_Ash` 那条）：`[prev=25][len=4]["_Ash"][00 00 00 00][01][shape=1][00][00]` 之后紧跟的下一个 dword `0x104` 才是 `_Ash` 的偏移；这条记录正好 32 B。

**影响**：凡是用 s3_refl 名字表写的雾槽描述都错一条。旧表（`17=_FogParams2 / 18=_FogColorAndOpacity2 / 19=_FogParams3 / 20=_FogColorAndOpacity3 / 21=_MainLightColor / 22=_FogDirAndPow / 23=_FogParams1 / 24=_FogColorAndOpacity1`）应更正为 §5.2 的配对；**雾的总数（8 个槽）与偏移区间（0x110..0x180）没错**，错的是“第几层雾/哪一个颜色”。语义旁证：p0 里 `%47[0x170]` 被取 `.xy` 再取负（L1683-1690，方向量）→ `_FogDirAndPow` 在 0x170 而不是 0x160；`%47[0x100]` 被当 **f32** 取出再 `vec3(x)` 展平（L2039-2042）→ `_NEGATIVEFLIM` 必须是标量，若按旧表它是 `_ProjectionParams`（vec4）就自相矛盾。

---

## 6. 仍读不出 / 卡在哪

1. **b1 那个 31 成员块的成员名**：反射里只有 `UnityPerDraw` 的 9-10 个名字（`unity_ObjectToWorld`/`unity_WorldToObject`/`unity_LODFade`/`unity_LightmapST`/`unity_SpecCube0_*`/`unity_SHAr/Ag/Ab`）和 `unity_MatrixPreviousM` 之类，**跟 31 个成员对不上号**（31 = UnityPerDraw 的 24-25 个 + VGlobals 的几个，但 SPIR-V 里那块是平铺的 31 个成员，名字表只覆盖其中一部分）。卡在**反射表没有给出这块的成员名序列**，只能靠 offset 猜，已停手不猜。若必须要，得去 IL2CPP 侧找 `UnityPerDraw` 的 C# 结构布局。
2. **每个块最后一个成员的偏移**：用“下一条记录的头部 dword”这一规律时，块尾成员的偏移会落到下一个块的头部（例如 `unity_WorldToObject` 在 p0 被算成 0x000、在 p6/p7 被算成 0x040）。**块内成员（含 8 个雾槽）可信，块尾那一个不可信。**
3. **HQ/LQ 的 24 份 blob 没有反汇编**：`shader_decode/out/txt/` 只有 MQ 的 8 份。48 行共用同一个 blob，随时可用 `vk2_pmap.py` 的解码路径扩出来（改动落在 `variant_key/`，不碰旧产物）。本次没必要，因为槽位顺序 6 份资产一致、且岩石材质指向 MQ。
4. **`SRP_INSTANCING_ON` 是否真的不开**：材质 keyword 里没有，但那是渲染器/批处理侧注入的。未查 prefab 的 `m_EnableInstancingVariants`（属 A 域几何/prefab，不在本次只读范围）。若开了则是 `p5`，但**采样集仍是奇数组**，§2 的判决不变。
5. **HLOD 是否在跑 crossfade**：`_LOD_FADE_CROSSFADE` 是 global keyword，由 LODGroup 的 fade 状态注入，资产侧看不到。若跑，淡出帧用 `p3`。同样不影响奇/偶判决。

---

## 7. 给别人留的坑

- `p0..p7` 是 **MQ + TAAU on** 这 8 个槽的名字，不是“全宇宙的 p0”。HQ 是 16..23、LQ 是 32..39（主表 `m_BlobIndex` 绝对值），别把 `p0` 当成“HQ 无关键字”。
- `compressedBlob` 是**扁平 int 列表**，必须 `bytes(d["compressedBlob"])`；写成 `bytes(x[0])` 会得到 N 个 0 而 `lz4` 报 "corrupt input"。
- `OpImageSample*` 的 sampled-image 操作数在 **`w[3]`**（`w[0]=wc<<16|op, w[1]=result type, w[2]=result id`）；顺着 `OpSampledImage(86).w[3] → OpLoad(61).w[3] → 变量 → Decor 33` 才能拿到 binding。用 `w[4]` 会得到 sampler 而不是纹理。
- LQ 资产的 `m_NameIndices` 多了 `_BaseColorTex=0`，**关键字编号整体 +1**；任何拿“数字 0 就是 FFB”的硬编码在 LQ 上会错。
- 反射表解出来的 PGlobals 名字如果没做 §5.3 的位移，雾层号会错一条——`fog_sem/`、`hlod-light-2026-12-06.md` 里凡是按“第 17 号 = _FogParams2”写的结论都要重核。
- `s3_refl.load()` 只吃**资源名**（内部查 `rep[name]`），传绝对路径会 `KeyError`；要单独扫某个 spv 就直接 `spirv_mod.Module(open(...).read())`。

---

## 8. 下一步（一句话）

把这套槽位表当成唯一真源：材质 keyword → 槽号 → `m_BlobIndex` → sha256 → `out/txt` 文件，写成一个 10 行的 `resolve_variant.py`；再决定是否要把 HQ/LQ 的 24 份 blob 也反汇编（只在需要对照画质档差异时才做）。
