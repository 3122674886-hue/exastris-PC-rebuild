# 车站外地板 / 台阶 材质诊断（2026-12-06）

只读诊断。未改任何既有文件、未开 Unity、未 commit。所有新文件都在
`D:\Desktop\ExAstris\tmp\audit\floor_diag\`。机位 = `start`
(`EXA_PLAYERCAM=-1089.189,-63.980,111.890,173.3,0`，fov 55，2560×1566)。

## TL;DR

1. **站外地板不是 MultiLayer、也不是 T4M。** 它是两张普通 `Elrond/Object` 材质：
   `M_C01_ExteriorWall_002_06`（节点 `MS_C01_RS_Station_Ground_001_02`，四个框里占 58–96%）
   和 `M_C01_GeneralBluekFloor_001_01`（节点 `MS_C01_RS_Station_Ground_002`，占 21–40%）。
   → **原假设（地板 = T4M/MultiLayer）不成立**，splat/control 不生效与地板无关。
2. **台阶** = `P_C01_RS_Station_Stairs_002 (1)` → `M_C01_GeneralMetal_001_01`（画面里那道大楼梯，
   占该框 89.3%）；平台边缘的小台阶 = `P_C01_RS_Station_Stairs_001` → `M_C01_Station_Stairs_001`。
3. **真正让这两个面"不像原版"的是 triage 出来的三件事**（按影响排序）：
   (a) 表里 67/176 个材质的 `_Color` 是硬编码遗留默认值 **0.72/0.71/0.69**，而原版 `_BaseColor0`
   是白色 (1,1,1,1) —— 地板、两种台阶全中，等于整片地砖被乘了 0.72 的米灰；
   (b) 台阶 `M_C01_Station_Stairs_001/002` 的原版关键字 `_TERRAINFUSION` 与
   `_brushscale=4.0` 我们完全没实现；`M_C01_GeneralMetal_001_01` 的 `_BRUSH` /
   `_toonmetalbrush` 同样没实现（`_BrushStrength=0`）；
   (c) `_Glossiness` 是 `1 - _Roughness*Bmean` 的猜值（地板 0.589/0.62），原版 `_Roughness=1`。
4. **10 个 MultiLayer + 2 个 T4M 的实际路由**：全部指向 `ExAstris/BakeryLit.shader`
   (guid `eae02861…`)。10 个 MultiLayer 的 `m_ShaderKeywords` **为空**（连 `EXA_T4M` 都没有）
   → 走的是单张 `_MainTex` + `_BumpMap` 的普通路径，`_Control`/`_Splat0..3` 在 .mat 里是
   `fileID: 0`（根本没绑）。2 个 T4M 带 `EXA_T4M`，四层混合是活的。
   另有 `ExAstris/Terrain4Splat.shader` 存在且**没有任何 .mat 使用它**（死代码）。
5. **`_ControlScale 0.0016` 是死参数**：BakeryLit 没有这个 property（只有那个没人用的
   Terrain4Splat 有），原版属性表里也没有 `_ControlScale` 这个名字。`EXA_TERRAINRECT`
   被读错方向了 —— 它写的是**光照图页 rect `_LMRect=(1,1,0,0)`**，与 splat/control 平铺无关。
6. 原版真值：MultiLayer 的 control 应该按 **TEXCOORD1（uv1）1:1** 采样（实测每张 MultiLayer 网格的
   uv1 都恰好铺满 1/256..255/256），不是 0.0016。上一轮"`_Control` 用 TEXCOORD0.zw"的说法
   **与网格数据矛盾**：uv0 是 2 分量，zw 不存在。

## 命令

```bash
PY=C:/Users/ASUS/.dsh/dsh-runtimes/dsh-primary-runtime/dependencies/python/python.exe
cd D:/Desktop/ExAstris/tmp/audit/floor_diag

# 1) 按名筛节点/材质（只读 rail_nodes2.json）
$PY s1_names.py                    # 名字含 floor/ground/terrain/platform/apron/deck/stair/step/T4M
$PY s2_mats.py                     # 10 MultiLayer + 2 TerrainT4M 的原版槽/floats/colors/keywords 全 dump

# 2) 像素归属（暴力射线，无 AABB 剔除；见"坑"）
EXA_STEP=18 $PY s3b_batch.py deck_near deck_far    # 1340 / 180 样本
EXA_STEP=18 $PY s3b_batch.py apron deck_mid        # 333 / 351 样本
EXA_STEP=26 $PY s3b_batch.py cliff                 # 312 样本
EXA_STEP=10 EXA_BOX=560,400,760,600 $PY s3b_batch.py custom   # 误框（打到站房墙）
EXA_STEP=11 EXA_BOX=450,640,860,860 $PY s3b_batch.py custom   # 大楼梯本体 760 样本
$PY s8_overlay.py                  # 归属点画到 matv4_start.png 上 -> floor_overlay_start.png

# 3) 材质对照（.mat ↔ mats_full.json，guid→路径）
$PY s4_matcmp.py                   # -> s4_out.txt / matcmp.json

# 4) 网格 UV 通道（判断 control 该用哪套 UV、有没有 zw）
$PY s6_uv.py                       # 默认扫 12 张 MultiLayer/地板/台阶网格
$PY s6_uv.py MS_POI_RailwayStation_1_Terrain_001_01 MS_POI_RailwayStation_1_Terrain_001_02

# 5) 场景里这 12 个材质的直接引用数
$PY s5_scenerefs.py                # RailwayStation.unity 16.4 MB

# 6) MultiLayer/T4M renderer 在当前机位是否可见（每个节点 bbox 中心+角点投影后打射线）
$PY s9_visible.py                  # -> ml_visible.json

# 7) 别的只读核对
grep -h "m_Shader:" Assets/GenMats/*.mat | grep -o "guid: [0-9a-f]\{32\}" | sort | uniq -c
grep -rn "_ControlScale" Assets/Shaders Assets/Editor
grep -rn "EXA_TERRAINRECT" Assets/Editor
sed -n '1190,1235p' Assets/Editor/BuildMapScene2.cs
grep -n "is_multi\|is_terrain" D:/Desktop/ExAstris/work/mats_array.py
sed -n '160,180p;235,262p' D:/Desktop/ExAstris/work/mat_export.py
```

## 证据

### E1 我们构建里的 shader 分布 = 5 种（与 `build_matv4final.log:519` 完全一致）
`Assets/GenMats/*.mat` 共 176 个，`m_Shader` guid 直方图：

```
156  eae02861f7ff61f46b42b5e763ff206e   ExAstrisBakeryLit.shader
  7  f88ce2bd8872d7444af8a16ed3dc9bc7   (Triplanar)
  7  66cf31b5d5ded6f49a8c5f92f83cec09   (BakeryDecal)
  4  6b10dcc960f8b6540952e7c8496588e9   (Cloud)
  2  c18ce3e071c85cd44aa9d0962568caa3   (Water)
```
日志原文 `[RT2] shaders: ExAstris/Triplanar=7 ExAstris/BakeryLit=156 ExAstris/Cloud=4
ExAstris/BakeryDecal=7 ExAstris/Water=2` —— 5 个 shader、176 个材质，一一对上。
**没有 MultiLayer，也没有 TerrainT4M / Terrain4Splat。**

### E2 12 个"高配"材质的真实路由
| 材质 | shader guid | shader | m_ShaderKeywords |
|---|---|---|---|
| 10 个 `*_T4M`（MultiLayer） | eae02861… | BakeryLit | **空** |
| `M_RailwayStation_1_001_T4M` | eae02861… | BakeryLit | `EXA_T4M` |
| `M_RailwayStation_1_002_T4M` | eae02861… | BakeryLit | `EXA_T4M` |

`ExAstrisTerrain4Splat.shader`（guid `ac35a424ccc3d96458f0221f33cf55fe`）在 `GenMats` 里
**0 个** .mat 引用 → 该文件是死代码（它是整个工程里唯一声明 `_ControlScale` 的 shader：
`Assets/Shaders/ExAstrisTerrain4Splat.shader:16,31`）。

`M_C01_RS_Station_Ground_007_T4M.mat` 实测：`_Control`、`_Splat0..3` 全是
`m_Texture: {fileID: 0}`（未绑），`_MainTex` 绑 albedo、`_BumpMap` 绑 NRM、
`_Glossiness 0.271`、`_Metallic 1`、`_SplatScale 200`、`_Color (0.72,0.71,0.69)`。

### E3 BakeryLit 的 T4M 分支只对 2 个地形材质生效
`Assets/Shaders/ExAstrisBakeryLit.shader:47-52` 声明 `_Splat0..3/_Control/_SplatScale`；
`:135` `#pragma multi_compile __ EXA_T4M`；`:546-557`

```hlsl
float2 tuv = i.uv * _SplatScale;
float4 ctl = tex2D(_Control, i.uv);
w = ctl.rgba 归一化; albedo = (四层加权) * _Color.rgb;
```
即：地形走 `uv*200` 采四张 splat、`uv` 1:1 采 control。**多层的 control 是完全另一套约定**
（见 E6）。

### E4 `_ControlScale` 是死参数；`EXA_TERRAINRECT` 被读错了
- `Assets/Editor/BuildMapScene2.cs:1212`：`m.SetFloat("_ControlScale", 0.0016f);   // ~one control tile per 600 m`
  —— 这一步作用的材质是 BakeryLit，而 BakeryLit **没有** `_ControlScale`（`grep -n _ControlScale
  Assets/Shaders/ExAstrisBakeryLit.shader` 无命中）；`grep -rn _ControlScale Assets/Shaders Assets/Editor`
  只命中 Terrain4Splat 的声明 + 这一行 setter。原版属性表 `shader_props.txt`
  （176 材质的 m_SavedProperties + 着色器属性名）里也没有 `_ControlScale`。
  → **0.0016 是纯手写猜值，且不产生任何像素影响**（1/0.0016 = 625，注释说的"600 m"就是它的来源）。
- `Assets/Editor/BuildMapScene2.cs:286-291`：
  ```csharp
  bool isTerrain = n.mesh != null && n.mesh.IndexOf("Terrain", ...) >= 0;
  if (EnvInt("EXA_TERRAINRECT", 1) == 1 && isTerrain) rv = new Vector4(1f, 1f, 0f, 0f);
  mpb.SetVector("_LMRect", rv);
  ```
  `rv` 是 **Bakery 光照图页 rect**，`EXA_TERRAINRECT=1` 就是"地形页 rect 用恒等"。`ShowScene.cs:723-728`
  读同名环境变量，也是按"每张网格一个 vec4 页 rect"解析（`"001_01=1,0.83,0.17,0.24;…"`）。
  → 与 splat/control 平铺**没有任何关系**；任务书里"强制 rect=(1,1,0,0)"的说法是误读。

### E5 原版真值（`mats_full.json`）
- 10 个 MultiLayer：8 槽 `_BaseColorTex / _BaseNormalTex / _Control / _Splat1(NRM) /
  _Splat1Color(DO) / _Splat2(NRM) / _Splat2Color / _Splat3(NRM)`，`keywords=''`（**一个关键字都没有**），
  `render_queue=-1`；floats 有 `_SplatRange(0.5~0.91)`、`_Splat1Roughness`、`_Splat1Metallic`、
  `_UVMODE`、`_UV01`、`_Metallic=1`、`_Roughness`。
- 2 个 TerrainT4M：槽 `_AlbedoTex(EMPTY) / _Control / _NormalTex0..3 / _Splat0..3`；
  **texenv scale：`_Splat0=[1,1]`、`_Splat1=[0.08,0.08]`、`_Splat2=[0.2,0.2]`、`_Splat3=[0.1,0.1]`、
  `_Control=[1,1]`**；floats `_FusionOn=1`、`_NormalScale0..3=1`、`_CullMode=2`、`_Metallic=0`；
  colors `_Albedo0..3` 全白、`_Roughtness=(1,1,1,1)`。
  → 四层 splat 在**原版里就是各自不同比例**（1 / 0.08 / 0.2 / 0.1），我们是**统一 200**，
  这是一个可证的偏差（但对当前画面无影响，见 E9）。
- `shader_props.txt` 中文注释：`_UVMODE desc=UV模式(墙(2u)或物件(1u))`、`_Control desc=Control (RGBA)`、
  `_SplatRange desc=纹理融合度`、`_Splat1Color desc=纹理1 RGB颜色 A高度`、
  `_Splat1 desc=纹理1或藤蔓法线`、`_TERRAINFUSION type=3 desc=地形融合`。
- **`_Control` 的 UV 通道**：网格数据（E6）证明 uv0 只有 2 分量、uv1 是真实的第二套 0..1 UV。
  上一轮"颜色/splat 用 TEXCOORD0.xy、`_Control` 用 TEXCOORD0.zw"的结论**不成立**
  （`_Control` 只可能在 TEXCOORD1；`ExAstrisTerrain4Splat.shader:12-13` 的注释也是"有 uv1 就用 uv1"）。

### E6 MultiLayer 网格的 UV 通道（`s6_uv.py`）
序列化通道顺序 `[pos, normal, tangent, color, uv0, uv1, ...]`（`MS_C01_RS_Station_Ground_007_01.asset`：
ch4 `dimension: 2`、ch5 `dimension: 2`，ch2/ch3/ch6 全 0）。

| 网格 | 顶点 | TEXCOORD0 | TEXCOORD1 |
|---|---|---|---|
| MS_C01_RS_Station_Ground_007_01 | 42 | [-1.0000..1.0000]×[-0.6855..1.0000] | **[0.0039..0.9762]×[0.0039..0.9928]** |
| MS_C01_RS_Station_Bridge_Floor_001_01 | 154 | [-1.0000..1.0000]×[-0.9893..0.9893] | [0.0039..0.9959]×[0.0039..0.7045] |
| MS_C01_RS_Station_Room_A_Wall_001_01 | 347 | [-1.0000..1.0000]×[-1.0000..1.0000] | [0.0039..0.9920]×[0.0039..0.9980] |
| MS_C01_RS_Station_Room_A_Floor_001_01 | 100 | [-2.0039..3.1797]×[-6.4414..1.2412] | [0.0039..0.9962]×[0.0039..0.8081] |
| MS_C01_RS_Station_Stairs_002 | 728 | [-5.9141..16.4531]×[-0.5259..5.2070] | [0.0000..0.9978]×[0.0000..0.9972] |
| MS_POI_RailwayStation_1_Terrain_001_01 | 2437 | [0.0131..0.9868]×[0.0167..0.9800] | [0.0039..0.9969]×[0.0039..0.7558] |

**每张 MultiLayer 网格的 uv1 都恰好铺满 1/256..255/256**（即 1:1 覆盖整张 control 图），
uv0 则是镜像/重复（-1..1、-2..3 等）。所以 control 必须 `tex2D(_Control, uv1)`，缩放 = 1。

### E7 原版材质 vs 我们（三个关键材质，全部逐字段核对过）
原版列来自 `mats_full.json`，我方列来自 `Assets/GenMats/<name>.mat`。

**① `M_C01_ExteriorWall_002_06`（地板主体，四框占 58–96%）**

| 项 | 原版 | 我们 | 判定 |
|---|---|---|---|
| shader | `Elrond/Object` | ExAstris/BakeryLit | 替换实现，可接受 |
| keywords | `''` | `''` | 一致 |
| renderQueue | 2000 | -1 | 无实际影响（不透明） |
| 槽 | `_BaseColorTex`=…_DO、`_NormalTex`=…_NRM、`_MaskTex` 空、`_toonmetalbrush` 空 | `_MainTex`=DO、`_BumpMap`=NRM、`_BrushTex` 空 | 覆盖到位 |
| **`_Color`** | `_BaseColor0=(1,1,1,1)` | **`(0.72,0.71,0.69)`** | **❌ 差值 -28%，表里的 0.72 是遗留默认（见 E8）** |
| `_Metallic` | 1.0 | 1.0 | 数值一致，但语义不同（我们是 `_MetalDiffuse=0.55` 的部分金属） |
| 平滑度 | `_Roughness=1`（无 `_Glossiness`） | `_Glossiness=0.589` | **推断**：偏亮，见"结论" |
| texenv scale/offset | 1,1 / 0,0 | mainTextureScale 1,1 / 0,0 | 一致 |
| 其它 | `_brushscale=1.86`、`_brushIntensity=1`（无 brush 图，等于无效） | `_BrushStrength=0` | 一致地"无效" |

**② `M_C01_GeneralBluekFloor_001_01`（深蓝地砖带，占 21–40%）**

| 项 | 原版 | 我们 | 判定 |
|---|---|---|---|
| shader/keywords | `Elrond/Object` / `''` | BakeryLit / `''` | 同上 |
| 槽 | `_toonmetalbrush=T_C01_MixedBrushing_001_02_D` | `_BrushTex` 已绑，但 `_BrushStrength=0` | **❌ 有图不生效** |
| **`_Color`** | `(1,1,1,1)` | **`(1.18,1.08,0.98)`**（`BuildMapScene2.cs:1366` 的 `EXA_FLOORTINT` 覆盖） | **❌ 人为提亮 +18%** |
| `_Metallic` | 1 | 0.62（`EXA_FLOORMETAL`） | ❌ 人为改 |
| 平滑度 | `_Roughness=1` | 0.62 | ❌ 偏亮 |
| `_SpecIntensity` | —（无此属性） | 0.45 | 我们自加 |

**③ `M_C01_Station_Stairs_001` / `_002`（平台边缘台阶）**

| 项 | 原版 | 我们 | 判定 |
|---|---|---|---|
| **keywords** | **`_TERRAINFUSION`** | `''` | **❌ 整条特性没实现** |
| floats | `_TERRAINFUSION=1.0`、`_brushscale=4.0`、`_Roughness=1`、`_CullMode=2`、`_EmissionStrength=1` | 无 `_TERRAINFUSION`、`_BrushScale=1`、`_Glossiness=0.315/0.16` | ❌ |
| **`_Color`** | `(1,1,1,1)` | **`(0.72,0.71,0.69)`** | ❌ 同 ① |
| 槽 | `_BaseColorTex/_NormalTex`（`_MaskTex`、`_toonmetalbrush` 空） | `_MainTex/_BumpMap` | 一致 |

**④ `M_C01_GeneralMetal_001_01`（画面里那道大楼梯的本体）**

| 项 | 原版 | 我们 | 判定 |
|---|---|---|---|
| **keywords** | **`_BRUSH`** | `''` | **❌** |
| 槽 | `_toonmetalbrush=T_C01_MixedBrushing_001_02_D` | `_BrushTex` 已绑但 `_BrushStrength=0`（`ExAstrisBakeryLit.shader:568` `if (_BrushStrength > 0.0)` 直接跳过） | ❌ 有图不生效 |
| floats | `_brushIntensity=0.25`、`_brushscale=1.0`、`_Metallic=1`、`_Roughness=1` | `_Glossiness=0.62`、`_Metallic=1`、`_SpecIntensity=0.42` | ❌ 平滑度/高光自加 |
| **`_Color`** | `(1,1,1,1)` | **`(0.72,0.71,0.69)`** | ❌ |

### E8 0.72 的位置
- `materials_array.json` 里 **67/176** 个材质的 `(r,g,b)` 精确等于 `(0.72,0.71,0.69)`；
  另有 68 个是 `(1,1,1)`、20 个 `(0.98,1.06,1.26)`、2 个 `(0.22,0.4,0.46)`。
- 同一个常量出现在 `D:\Desktop\ExAstris\work\mat_export.py:172`：
  `rec = {'albedo': None, 'color': [0.72, 0.71, 0.69], 'metallic': 0.0, …'has_orig_color': False…}`
  是**遗留默认值**；真正的颜色在 `:239-248` 才从 `_BaseColor0/_BaseColor/_Color/...` 覆盖，
  并置 `has_orig_color=True`。
- 而这 13 个材质（含本例 3 个）的原版 `_BaseColor0` 实测都是 `(1,1,1,1)`。
  → **推断（高置信）**：这一批材质在上游抽取时没走进 `:239` 的颜色分支，`has_orig_color`
  仍为 True/或 TINTS 判定没拦住，导致遗留默认值 0.72 一路漏到 `.mat` 的 `_Color`。
  判据：数值完全相同（三通道逐一相等）+ 该常量在仓库里只此一处 + 原版字段是纯白。
- 我方 shader 把它当 albedo 乘数：`Assets/Shaders/ExAstrisBakeryLit.shader:493 / :521`
  `albedo = b4.rgb * _Color.rgb`。

### E9 T4M 地形：即使接了也几乎看不出
`T_POI_RailwayStation_1_Terrain_001_01_Mask.png` 1024×1024：R 通道 mean **253.3/255**（几乎全层 0）、
G mean 1.5、B 0.2、A 0；`_002` mask R mean 249.9、G 1.1、B 4.0、A 全 0。
→ 控制图基本是"全给第 0 层"，四层混合在画面上约等于单层。
且 `s9_visible.py` 证明**当前机位根本看不到地形网格**（见 E11）。

## 数字

### N1 像素归属（start 机位，暴力射线；每格 = 一个采样像素的最近命中面）
| 框 | 坐标 | 样本 | `M_C01_ExteriorWall_002_06` | `M_C01_GeneralBluekFloor_001_01` | `M_C01_Station_Stairs_001` | `M_C01_GeneralMetal_001_01` | 其它 |
|---|---|---|---|---|---|---|---|
| deck_near | (300,1150,1500,1500) | 1340 | **95.8%** (1284) | — | 4.2% (56) | — | — |
| deck_mid | (600,900,1300,1060) | 351 | **66.1%** (232) | **33.6%** (118) | — | — | 0.3% decal |
| apron | (1800,1150,2450,1300) | 333 | **78.7%** (262) | **21.3%** (71) | — | — | — |
| deck_far | (150,800,420,1000) | 180 | **70.0%** (126) | — | 5.6% (10) | 11.1% (20) | MetalStoneBox 6.7%、ExteriorWall_002_02 6.1% |
| 大楼梯 | (450,640,860,860) | 760 | — | — | — | **89.3%** (679) | 墙/裙线/雾 10.7% |
| cliff | (1300,60,1900,380) | 312 | — | — | — | — | Rock_HLOD_05 64.4%、Roof/ExteriorWall_002_02 15.7% |

节点对应：`ExteriorWall_002_06` → `MS_C01_RS_Station_Ground_001_02` slot0；
`GeneralBluekFloor` → `MS_C01_RS_Station_Ground_002` slot0；
`Station_Stairs_001` → `P_C01_RS_Station_Stairs_001`（含 `(1)` 实例）；
`GeneralMetal_001_01`（大楼梯）→ `P_C01_RS_Station_Stairs_002 (1)` slot0。

命中点高度：地板全部 y=-65.33±0.03（广场标高），大楼梯 y=-65.28..-52.35（往上爬）。
面法线朝上比例：地板框 91.8%/97.4%/96.4%/71.7%；大楼梯只有 1.4% 朝上、97% 侧面
（相机在楼梯底部往上看，看到的主要是踢面，正常）。

### N2 亮度实测（同一张 2560×1566 原生帧，取框内中位数）
| 来源 | 中位 RGB |
|---|---|
| 我方 deck_near | (43, 61, 91) |
| 我方 deck_mid | (67, 88, 118) |
| 我方 apron | (48, 66, 97) |
| 原版 emu_ref 蓝砖框（机位不同） | (63, 83, 113) |

我方地板比参考暗约 20–25%（R 通道差得最多），B 通道接近。**机位/光照不同，只能当线索**。

### N3 MultiLayer 覆盖
- `rail_nodes2.json` 里 10 个 MultiLayer 材质共 **21 个 renderer**（任务书说的 52 未能复现；
  `RailwayStation.unity` 里只有 `M_C00_WhiteWall_001_01_T4M` 有 4 处直接引用，其余 11 个材质 0 处
  —— 它们挂在 prefab 实例上，场景文件的直接引用计数不能用来复核 52）。
- 当前机位**实际可见的 MultiLayer renderer 只有 4 个**，且都是墙面/远景细条：
  `MS_C01_RS_Station_Room_A_Wall_001_01` (302,469)、`MS_C01_RS_Station_Room_A_Wall_001_02` (827,527)、
  `MS_C01_RS_Station_Room_E_Wall_004_05` (1571,592)、`MS_C01_RS_Station_Ground_007_01` (2536,827)。
  2 个 TerrainT4M renderer（`P_POI_RailwayStation_1_Terrain_001_01/02`，y=0.0）**完全不可见**。

## 结论

### C1 原假设裁决：**不成立（针对站外地板）**
地板四框 100% 落在两张普通 `Elrond/Object` 材质上，splat/control 与它们无关。
MultiLayer/T4M 只在站房内墙、桥面、下层地面 007、车厢内壁出现，且当前机位只有 4 条细缝可见。
把 MultiLayer 的 splat/control 补上，**不会改善玩家看到的那片地板**。

### C2 台阶
- 画面里那道大楼梯 = `P_C01_RS_Station_Stairs_002 (1)` → `M_C01_GeneralMetal_001_01`
  （金属梯身，占 89.3%）。原版带 `_BRUSH` + `_toonmetalbrush` 划痕图，我们两样都没生效。
- 广场边缘的小台阶 = `P_C01_RS_Station_Stairs_001` → `M_C01_Station_Stairs_001`（原版 `_TERRAINFUSION`）。
- 另有 `Stairs_003`（`M_C01_CrabLair_Stairs_001_01` + `M_C01_ExteriorWall_002_06`）、
  `Stairs_004`（`M_C01_Station_Stairs_002`）散布在广场四周，当前四个框里没命中。

### C3 "和原版不一样"的三个可证原因（按影响）
1. **`_Color` = 0.72 米灰（67 个材质）**，原版纯白 → 地板整体 -28% 亮度且偏暖；
   而 BluekFloor 又被 `BuildMapScene2.cs:1356-1370` 人为拉到 1.18/1.08/0.98，同一片地上两种
   互相矛盾的手调，接缝两侧亮度关系与原版不同。
2. **`_TERRAINFUSION` / `_BRUSH` 两条特性缺失** → 台阶没有"地形融合"（原版台阶底部会被地形色
   吃进去）也没有金属划痕高光；`_MaskTex` 6/40 的漏读也在这条线上。
3. **`_Glossiness` 是 `1 - _Roughness*Bmean` 猜值**（地板 0.589、BluekFloor 0.62、金属梯 0.62），
   原版 `_Roughness=1`；再叠加我们自加的 `_SpecIntensity 0.42/0.45` 和 `_EnvPano` 反射，
   地板/台阶会比原版更"亮面"。（推断，判据：原版 float 里根本没有 `_SpecIntensity` 这个名字，
   `_Roughness=1` 且无 `_GlossMap`。）

### C4 `_ControlScale 0.0016` 与 `EXA_TERRAINRECT`
- `_ControlScale`：**标定猜值 + 死参数**。BakeryLit 无此 property，原版无此属性名，
  唯一声明它的 Terrain4Splat 无人使用 → 写了等于没写，注释里的 "600 m" 就是 1/0.0016 反推出来的。
- 原版真值：MultiLayer 的 control 用 **TEXCOORD1、缩放 1.0**（E6）；T4M 地形的 control 用
  `uv`（uv0）1:1、四层 splat 各自的 texenv scale 是 1 / 0.08 / 0.2 / 0.1（不是统一 200）。
- `EXA_TERRAINRECT`：管的是**光照图页 rect `_LMRect`**（`BuildMapScene2.cs:289`），与地形平铺无关。

## 坑

1. **`.asset` 的 `localAABB` 与真实顶点 bbox 不符**（上一轮已记）：本轮所有射线一律暴力遍历
   938,660 个三角形、不用 AABB 剔除，四个框 miss=0，不会静默漏命中。
2. **单射线 numpy 太慢**：`s3_rays.py` 一次一射线约 0.45 s，deck_near 3488 射线 ≈ 50 min，
   被 kill。改成 `s3b_batch.py`（K=6 批量、float32）后约 0.15–0.3 s/样本。
   但整帧扫描（3572 样本）在这个速率下仍要 20+ min，本轮改为"每节点 bbox 中心+角点投影"
   （`s9_visible.py`，63 条射线）来判断可见性 —— 这条路径只在**采样点**上证明可见/不可见，
   细长网格可能整条可见但角点全被遮挡，结论要按"至少一处可见"来读。
3. **面法线不能用网格里的 normal**：`diag4/ident_lib.py` 那套重建出来的 `n.y` 在地板上
   给出 95.5% "非朝上"，与几何矛盾；改用三角形绕序算的几何法线 `cross(E1,E2)` 后地板
   91.8–97.4% 朝上，合理。本轮全部用几何法线。
4. **`SubMesh` 槽位顺序**靠 `.asset` 的 `firstByte/indexCount` 累加推断（`firstByte//6`），
   不是显式声明；对多材质节点（如 `Ground_001_02` 两槽）语义正确性依赖"子网格顺序 = m_Materials 顺序"
   这一前提（原始资源惯例，未逐一验证）。
5. **`mats_full.json` 与 `mat_export.py` 是两条链**：前者是审计抽取、后者才是生成
   `materials_array.json` 的脚本。0.72 的归属只能靠"常量唯一 + 数值完全相同"推断，
   要 100% 定论得重跑 `work/mat_export.py`（会写文件，本轮禁止）。
6. `s5_scenerefs.py` 的 0 引用**不代表材质没用**：这些材质挂在 prefab 实例上，
   `.unity` 里只有 `M_C00_WhiteWall_001_01_T4M` 4 处直接引用。
7. 控制图 PNG **不存在**：10 个 MultiLayer 的 `_Control` 在 `slotsRaw` 里 `exported=False`，
   dump 里只有 ~232–248 B 的 `.raw`（例 `hot/assets/res/maps/c01/chunks/c01_railwaystation.prefab/
   T_C01_RS_Station_Ground_007_Mask_-1799101499048679538.raw`，size=232）。想接多层，
   第一步不是写 shader 而是**先把这 10 张图导出来**。

## 下一步 / 修复方案排序

> 全部未执行。共享文件（`BuildMapScene2.cs`、`ExAstrisBakeryLit.shader`）只给补丁说明。

### P0（半天内可验证，收益最大）：把 `_Color` 恢复成原版白
- 改什么：`materials_array.json` 里那 67 条 `(0.72,0.71,0.69)` → 从 `mats_full.json` 的
  `colors._BaseColor0` 回填（本例 3 个都是 `(1,1,1,1)`）。根因在
  `work/mat_export.py:239-248` 的颜色分支没命中，修脚本后再重生成。
  同时把 `BuildMapScene2.cs:1356-1370` 的 `EXA_FLOORTINT/EXA_FLOORMETAL` 默认改成 1/1/1 与
  原版 metallic，别再用默认值硬贴。
- 风险：整场亮 28%，可能立刻暴露"太亮/过曝"。必须用 deck_near/apron 框做 A/B（本轮已有基线
  中位数 (43,61,91)/(48,66,97)）。
- 收益：地板 + 两种台阶 + 另外 ~60 个材质一次性回到原版色调。

### P1（一天，明确可证）：补 `_BRUSH`（金属梯）与 `_MaskTex`
- `M_C01_GeneralMetal_001_01`、`M_C01_GeneralBluekFloor_001_01` 的 `_BrushTex` 已经绑了
  **`T_C01_MixedBrushing_001_02_D.png`（guid `2f6157dfd8a56e64495820fe929079bf`，已用 .meta 反查确认）**
  —— 正是原版 `_toonmetalbrush` 指向的那张图，只是 `_BrushStrength=0`。原版 `_brushIntensity=0.25`、
  `_brushscale=1.0` → 只要把这两个值写进 .mat（`_BrushStrength=0.25`、`_BrushScale=1.0`），
  走 `ExAstrisBakeryLit.shader:565-571` 现成的扰动分支，**不用改 shader、不用改 BuildMapScene2.cs**。
- 判据：原版 `_BRUSH` 关键字只在这类材质上出现，`_toonmetalbrush` 图已在工程里。

### P2（2–3 天，需改 shader，收益中等）：`_TERRAINFUSION`（台阶）
- 最小可行：在 BakeryLit 里加 `#pragma multi_compile __ _TERRAINFUSION` + 一个世界高度渐变，
  把台阶基色向 `M_RailwayStation_1_001_T4M` 的 splat0（`T_C01_GeneralGround_001_02_D`）均值色靠拢，
  强度由 `_brushscale` 前 4 m 生效。原版具体公式未知 → **属于复刻推测**，要 A/B。
- 只改 `Assets/Shaders/ExAstrisBakeryLit.shader`，`BuildMapScene2.cs` 只要在写
  `m_ShaderKeywords` 时保留 `_TERRAINFUSION`（现在整条被丢了：.mat 里 keywords 为空）。

### P3（1 周+，收益低，当前画面几乎看不见）：MultiLayer 四层混合
**先做数据，再做 shader**：
1. 导出 10 张 `_Control`（以及 `exported=False` 的 `_Splat1Color/_Splat2/_Splat3`）——
   现在只有 `.raw` 232–248 B，`Assets/Textures` 里 56 张 mask 一张都不是它们。
2. `work/mats_array.py`：`is_terrain`（`:151`）已经把 `*_T4M` 的 MultiLayer 挡在 terrain 之外，
   `:172-175` 的 `is_multi` 分支只写了 `splatNrm`/`control`，**没写 `splat1Color/splat2Color`**，
   也没给 `kind`。建议加 `item['kind']='multilayer'` + 补齐这两族字段（`slotsRaw` 里已有原始值）。
3. `BuildMapScene2.cs`：`is_terrain`（`:1081` 附近的 `wantsT4M`）之后需要一个
   `is_multi = 原版 shader 名 == "Elrond/MultiLayer"` 的分支，绑
   `_BaseColorTex/_BaseNormalTex/_Splat1Color/_Splat2Color/_Control` 并 `EnableKeyword("EXA_MULTILAYER")`；
   不能再落进 `keepPick`/BakeryLit 的普通路径（现在 10 个材质就是这么静默降级的）。
4. shader 最小可行版：`#ifdef EXA_MULTILAYER` 里
   `float4 ctl = tex2D(_Control, i.uv1); albedo = lerp(baseColor, splat1, ctl.r) …`
   —— **用 uv1、缩放 1.0**（E6），`_ControlScale` 直接删掉。
5. 收益判断：当前机位只有 4 条细缝可见，**优先级应当排在 P0/P1/P2 之后**。

### P4（可选）：T4M
- 现状是"能跑但参数不对"：`_SplatScale=200` 统一铺四层，原版是 1/0.08/0.2/0.1 各自不同；
  且控制图 99% 是第 0 层、当前机位看不到地形网格 → **不建议动**。
- 若以后要动：给四个 `_SplatNScale` 或直接在 `BuildMapScene2.cs` 里按原版 texenv scale 逐槽
  `m.SetTextureScale("_Splat"+s, …)`。

### 需要改的文件清单
| 文件 | 共享？ | 动作 |
|---|---|---|
| `D:\tools\test\materials_array.json` | 数据表 | P0：67 条颜色回填（需先修抽取脚本） |
| `D:\Desktop\ExAstris\work\mat_export.py:239-248` | 生成脚本 | P0 根因；`work/` 会写文件，本轮未跑 |
| `D:\Desktop\ExAstris\work\mats_array.py:151,172-175` | 生成脚本 | P3 加 `kind='multilayer'` + 补 splat 颜色字段 |
| `Assets/Editor/BuildMapScene2.cs`（1190-1233 T4M 分支、1356-1370 地板覆盖、1081 `wantsT4M`） | **共享，只给补丁说明** | P0 改默认值；P3 加 `is_multi` 分支；删 `_ControlScale` 那行 |
| `Assets/Shaders/ExAstrisBakeryLit.shader:546-557` | **共享，只给补丁说明** | P2 加 `_TERRAINFUSION`；P3 加 `EXA_MULTILAYER` 分支 |
| `Assets/Shaders/ExAstrisTerrain4Splat.shader` | 共享 | 死代码，建议标注或删除（唯一 `_ControlScale` 声明处） |

## 没验证到的部分
1. **52 这个数没复现**：`rail_nodes2.json` 里 10 个 MultiLayer 只对应 21 个 renderer。
   差的 31 个如果在 prefab 实例里，需要另做一次全 prefab 引用统计（本轮只统计了 `.unity`）。
2. **没有"同机位原版截图"**：`emu_ref*.png` 是崖壁瀑布机位，`floor_ref_bluetile_emu.png`
   只能定性（同款蓝砖、砖更大、缝更暗）。所以"我们地板比原版暗 20–25%"只是线索，不是定论。
3. **原版着色器的实现代码拿不到**（只有属性表 + 中文注释）：`_TERRAINFUSION`、`_toonmetalbrush`
   的**具体公式**全是复刻推测；P2 的"向地形色靠拢"是按属性名和值推断的做法。
4. **`_Glossiness` 猜值是否就是"看着不一样"的主因**：没有原版同机位帧做 A/B，无法定论；
   但原版 `_Roughness=1` 与我们 0.589 的差距是确定的。
5. **MultiLayer 的 8 槽里 `_Splat3` 是否有独立颜色图**没查（`slotsRaw` 里 `_Splat3` 是 NRM，
   颜色图只到 `_Splat2Color`）——接多层时以 `slotsRaw` 为准。
6. 只跑了 start 机位。`orig/sky/ind` 三个机位没做像素归属（sky 机位俯角 -3°，
   `b_boxes.json` 里有 `plaza_deck`/`dark_ground` 框，可作为下一步）。

## 本轮产物（都在 `D:\Desktop\ExAstris\tmp\audit\floor_diag\`）
- `floor_overlay_start.png` —— 四框 + 大楼梯的采样点按材质着色叠在原生帧上（红=`ExteriorWall_002_06`、
  蓝=`GeneralBluekFloor`、黄=`Station_Stairs_001`、绿=`GeneralMetal_001_01`、青=`ExteriorWall_002_02`、白=其它）
- `floor_overlay_stairs_crop.png` —— 上面那张在楼梯处的裁切（绿点铺满整道楼梯 = 89.3% 金属梯）
- `floor_deck_near_start.png` / `floor_deck_mid_start.png` / `floor_apron_start.png` /
  `floor_deck_far_start.png` / `floor_stairs_start.png`（大楼梯）
- `floor_ref_bluetile_emu.png` / `floor_ref_apron_emu.png` / `floor_ref_wall_emu.png` / `ref_emu_small.png`
- `floor_attr_{deck_near,deck_mid,apron,deck_far,cliff,custom}.json`（逐样本命中记录）
- `matcmp.json` / `s4_out.txt`（12 个 MultiLayer/T4M 材质的我方 vs 原版对照）
- `ml_visible.json`（23 个 MultiLayer/T4M renderer 的可见性）
- 脚本：`s1_names.py` `s2_mats.py` `s3_rays.py`（慢，留档）`s3b_batch.py`（在用）
  `s4_matcmp.py` `s5_scenerefs.py` `s6_uv.py` `s8_overlay.py` `s9_visible.py`
- `tex_T_C01_*.png`（albedo 缩略图）
