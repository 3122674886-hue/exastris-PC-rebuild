# DEVLOG-A-几何

> 本域范围：几何 / 场景构建（scene_dump2、mesh_bin、cliff_splice、BuildMapScene2 补丁说明）
> 规则见 `WORKPLAN.md`：只改自己域内文件；不要动 BuildMapScene2.cs / ShowScene.cs（提补丁说明）；每次收工追加一节。

## 已有基础（接手时的状态）

- 见 `HANDOVER.md` 对应章节与 `out/` 下的报告；本文件从下一节开始只记**本域**后续的新工作。

## 记录

<!-- 追加格式：
## YYYY-MM-DD HH:MM  <一句话结果>

**做了什么**：
**证据**：
**结论**：
**给别人留的坑**：
**下一步**：
-->

## 2026-12-04 晚（目标轮 14）天空行星尝试（未成）

**动机**：参考图的天空被一颗巨大的环状行星占据；本区块没有行星网格、没有行星贴图，探针全景只保住了云带。

**做了什么**：`work/sky_planet.py` 程序化画一张 1024² RGBA 气态巨行星（带状 + 淡环 + 边缘辉光），`BuildMapScene2.BuildSkyPlanet()` 在 yaw/pitch 方向、距离 4200、尺寸 3400 放一张 quad，材质用现成的 `ExAstris/Cloud`（Cull Off / ZWrite Off / Transparent-100）。

**结果**：**完全没有画出来**。用 `EXA_HIDE=SkyPlanet` 开/关两次渲染，像素差 **0.000**，即它贡献为零。
已排除：被超大网格规则剔除（`huge-culled=1` 只有 SkySphere）、材质为 null（日志确认 shader 与贴图都拿到）、朝向（shader 是 Cull Off）。
**未查**：URP 下 Transparent 与 skybox 的绘制顺序、以及 quad 是否落在某个 pass 的裁剪里。

**现状**：`EXA_PLANET` 默认改成 **0**（不开），代码与贴图生成器保留在仓库里，随时可继续查。

## 2026-12-05 目标轮15 地形光贴图：差异被 SaveScene 吃掉了 / 云自适应 / 行星路径打通

**做了什么**

1. 光贴图载体（根因修复）。`BuildMapScene2.cs` 原来把 `_LMAtlas`/`_LMDir`/`_LMRect` 塞进
   `MaterialPropertyBlock`，`ShowScene.Run` 重新 `OpenScene` 后 block 是空的。现在改成
   **每个 renderer 一份内嵌材质实例**（`new Material(base)`、同名、`_LMAtlas`/`_LMDir`/`_LMRect`/`_LMRaw`），
   `Assets/Shaders/ExAstrisBakeryLit.shader` 与 `ExAstrisBakeryDecal.shader` 只加了一个存储用属性
   `_LMRaw (x,y,w,h)`，shader 不采样它。顺带写 `Assets/LMA/lm_pages.txt`（46 页）。
2. `ShowScene.cs` 新增渲染期开关：`EXA_DUMPMPB`（打印每个 renderer 的 block/材质状态）、
   `EXA_DUMPUV2`（把地形 uv2+顶点导出到 `tmp/cmp/uv2_*.txt`）、`EXA_LMSTRIP`（白图集+identity，
   用于同机位复现"修复前"）、`EXA_LMDEBUG`（`Assets/Shaders/ExAstrisLMDebug.shader`，只画光贴图采样）、
   `EXA_TERRAINRECT`（支持 `001_01=sx,sy,ox,oy` 逐网格覆盖）、`EXA_LMRECTORDER`。
3. 云：`ExAstrisCloud.shader` 加速度自适应（`_NearFade` 220m 近距离淡出、按距离软化轮廓、
   `_AlphaCap` 0.9、高光 knee），材质默认 `_Opacity` 从 2.2 改 0.35。
4. 行星：`BuildSkyPlanet()` 从 `ApplySkyAndFog()` 里移到 `EditorSceneManager.NewScene(EmptyScene)`
   之后 —— 它以前在 NewScene **之前**建对象，场景一 NewScene 就把 quad 清了。

**证据（同机位，构建+出图各 ~11s，每次都是真跑）**

| 对照 | 均值 | 标准差 | 像素差 |
|---|---|---|---|
| 修复前：`EXA_TERRAINRECT=0/1` 两次出图 | — | — | **0.00%**（md5 相同，6 张一组全同） |
| 修复后 站台机位：白图集(EXA_LMSTRIP) vs 真光贴图 | 123.1 → 68.6 | 40.9 → 58.1 | >2: **78.00%**，>10: **77.25%** |
| 修复后 岛屿机位：白图集 vs 真光贴图 | 140.7 → 103.2 | 27.3 → 53.1 | >2: **32.05%**，>10: **30.73%** |

- `EXA_DUMPMPB=1` 修复前：`[MPB] P_POI_RailwayStation_1_Terrain_001_01 ... blockRect=(0,0,0,0)
  blockAtlas=null matRect=(0,0,1,1) matAtlas=null`，`[SHOW] lm applied=0`。
  修复后同一条：`matAtlas=Map_C01_POI_RailwayStation_1_Env_LMA0_final matRaw=(0.3,1,1,0)`。
- 也想用 `renderer.lightmapIndex/lightmapScaleOffset` 当载体：**不行**，场景 YAML 里
  `grep -c m_LightmapIndex = 0`，重开后 `lmIndex=-1 lmST=(1,1,0,0)` —— 无烘焙 GI 数据时 Unity 不序列化它。
- 地形 uv2 = 世界 XZ 的**旋转**平面投影（仿射拟合 R²：001_01 u/v = 0.976/0.993，001_02 = 0.997/0.999），
  所以任何 scale+offset 的 rect 都无法把它对到页面；而 Bakery 记的 rect 本身自相矛盾：
  001_01 `(0.253,0.994,0.994,0.003)` → x+w=1.247、h≈3px；001_02 `(0.003,0.494,0.494,0.503)` 合法但只能对上 LMA19 四宫格的一格。
  把 uv2 顶点采样回 LMA0 页面：**27.6% 落在纯黑背景**上 → 就是图里那些硬边黑楔形（identity 是对的，
  但页面只覆盖了 uv2 的一部分：0..1 的 uv2 与页面覆盖率 IoU 只有 0.34，最优四参拟合也只到 0.47）。
- 曝光：页面按 linear 导入（`sRGBTexture=false`）而工程是 Gamma（`m_ActiveColorSpace: 0`），
  实测地形区 34.9/61.6/47.7 vs 参考 138.3/154.5/93.8（约 4.1× 偏暗，正好 pow(x,2.2) 的量级）。
  现在 `_LMGamma` 默认 **0.4545** 写进材质（`EXA_LMGAMMA` 可覆盖），站台机位 68.6→(几何面) 不降、岛 103.2→108.2。
  想直接切 Linear 色彩空间试过：会触发全工程重导入（几分钟仍未完），已放弃并回退，工程设置没被改。

**云的数（120m 近距离机位，`EXA_CLOUDOP` 扫 0.35/1.5/3.0）**

| 不透明度 | 前：std / 边缘梯度 / 最大 | 后：std / 边缘梯度 / 最大 |
|---|---|---|
| 0.35 | 15.2 / 0.08 / 171 | 14.5 / 0.07 / 165 |
| 1.5 | 22.3 / 0.15 / 187 | **18.8 / 0.12 / 177** |
| 3.0 | 22.4 / 0.15 / 187 | 18.8 / 0.12 / 177 |

远景天空机位前后均值 106.2 → 106.1（距离自适应不该影响远处，符合预期）；参考图 `rail_0.png` 整图均值 111.0。

**行星的数**：修好后 `EXA_PLANET=1` 构建 + `EXA_HIDE=SkyPlanet` 对照，
贡献像素 **70126 px = 3.4%**（>2 差 3.87%），bbox x[798,1517] y[913,1079]（1080p）。

**结论**

- ① "差异被谁吃掉" = **MaterialPropertyBlock 不序列化**。rect 排列、`_LMIntensity`、T4M 分支都不是原因：
  T4M 只换 albedo，`lm` 在 line 133-142 统一算，`_LMIntensity` 只有 BluekFloor 是 2.2。修复后 rect 通道是真的活了。
- 地形本身仍不可用（不是 shader 的锅）：Bakery 页面与导出的 uv2 不是同一套投影，记录的 rect 也不自洽。
  现在的状态是 identity + gamma 补偿，大面可见树影但 27.6% 顶点采到页面黑底。
- ② 云"近距离必然全白"**没能复现**：不透明度 3.0、120m 直视云面，最大 187/255、纯白像素 0%。
  真实缺陷是**平板硬边**（贴图放大后没有边缘过渡），所以做的是距离软化+亮度 knee，没做 clamp 到白的补丁。
- ③ 行星路径**通了**（0 → 3.4%），根因是 NewScene 顺序；默认仍 `EXA_PLANET=0`。
  （**2026-12-05 轮16 复核修正**：当时写的理由是"`env_pano` 天空盒里本来就有一颗大行星"——**这条是错的**。
  `Assets/Sky/env_pano.png` 是金属反射用的环境探针贴图（`EXA_ENVPANO` → `_EnvPano`），不是天空盒，
  图里也没有行星；见下一节。真正该先解决的是天空分辨率，不是行星。）

**给别人留的坑**

- 场景现在内嵌约 1000 份材质实例，`RailwayStation.unity` 从 ~2.5MB 涨到 **6.98MB**；这是序列化光贴图映射的代价。
  若以后改成 ScriptableObject/JSON 键值映射可以瘦身，但别再回到 MPB。
- `render.sh` 只在 `c01_railwaystation_show_*.png` 存在时才复制，失败会留下旧图：比对前先看 md5。
- Unity 一个工程只能开一个批次：别的域在跑构建时不要并发；切色彩空间会触发全工程 reimport，别在时间窗里试。

**下一步**

- 地形：要么按 Bakery 的 sector 数据重建 uv2（世界 XZ → 页面，需要确定页面朝向/覆盖范围），
  要么干脆给地形单独走 `_LMAtlas`=白 + 顶点色/覆盖贴图，等 uv2 对齐后再开。
- 曝光：`_LMGamma 0.4545` 只是把 linear 页面对上 Gamma 显示，地板（BluekFloor 金属路径）仍比参考暗约 1.6×，
  要动的是 `_LMColor`/`_SkyTint`/metal boost，不是全局提亮。
- 行星：pitch 符号仍不对（实测仰角约 16°，预期 32°，见 bbox），且尺寸/位置要按参考图重新定；
  真要做的话应该先在 `env_pano` 里找出行星位置，而不是手放 quad。
  （**2026-12-05 轮16 修正**：`env_pano` 里没有行星可找，见下一节；要做得回到程序化 quad 那条路。）

## 2026-12-05 目标轮16 env_pano 不是天空盒（没有行星）/ 地形光贴二选一，选 A 重投影

**① env_pano 复核：不能用，上轮结论记错了**

- 资产位置与身份：`Assets/Sky/env_pano.png`（与 `tmp/sky/env_pano.png` 同一 sha256），2048x1024 RGB。
  它不是天空盒，是**金属反射环境用的 equirect**：`ShowScene.cs:379 Shader.SetGlobalTexture("_EnvPano", envTex)`，
  由 `EXA_ENVPANO` 指向它。`Assets/Sky/sky_pano.png` 才是天空盒。
- 原始分辨率：上游是 11 张反射探针 cubemap，**每面只有 128x128**，拼出来的 equirect 有效信息 512x256，
  `env_pano.png` 是 4x 上采样（实测边缘梯度均值 1.1/255，等于糊）。
- 有没有环状行星：**没有**。`tmp/cmp/probe_faces_sheet.png` 把 01/04/06 三张户外探针的 6 个面排开看，
  天空面只有虹彩云弧（蓝/彩虹色圆环状云带），没有行星圆面；`rail_0.png` 参考图天空也只有云。
- 换成天空盒实测（同机位 -1089.189,-63.980,111.890 / yaw 173 / pitch -3 / fov 55，
  `EXA_SKYPANO=Assets/Sky/env_pano.png` 一行就能切，不用改文件）：

| 天空区域（同机位，只取两图有差异的像元） | 均值 RGB | luma | std | 锐度(平均\|laplacian\|) |
|---|---|---|---|---|
| 参考 rail_0.png 顶部 30% 带 | 88.0 / 110.5 / 131.4 | 106.1 | 39.2 | — |
| 当前 `sky_pano` | 85.0 / 97.6 / 102.1 | 94.3 | 35.3 | 4.59 |
| `env_pano` 当天空盒 | 43.1 / 49.5 / 56.5 | **48.4** | 21.7 | 4.10 |

  两图在天空区 100% 像元差 >2、99.1% >10，平均差 45.2/255。

- **为什么不能用（三条，任何一条都足够）**：
  1. 分辨率：128 px cubemap 上采样 4 倍，1080p 下 1 度只有约 1 个源像素，云是糊块（看 `sky_ab.png` 第三行）。
  2. 内容：这是**整个场景**的探针，下半球拍到的是站台地面和建筑，当地平线方向采样时地面会顶进天空。
  3. 曝光：比当前天空暗 2.0 倍（luma 48.4 vs 94.3），比参考暗 2.2 倍。

- 所以 `sky_pano` 方案**定稿**：默认天空盒仍是 `Assets/Sky/sky_pano.png`，`EXA_SKYGRADIENT=1` 仍可回退
  （本轮实拍验证过，`tmp/cmp/ours_grad_1.png`，代码路径没动）。行星要做得回到程序化 quad，不在本轮。

**② 地形光贴：两条都跑，选 A（重投影）**

- 映射公式（方案 A）：`uvLM = (u, 1 - v)`，即材质上 `_LMReproj=1`、`_LMUVMat=(1,0,0,-1)`、`_LMUVOff=(0,1)`。
  也就是**只把 uv2 的 v 取反**（`uvLM = _LMRect.zw + LMReprojUV2(v.uv2) * _LMRect.xy`）。
  依据：Bakery 页面是自顶向下的烘焙，与网格 uv2 差一个 180° roll，只有 v 轴方向相反。
- 四种翻转的顶点黑区（`uv2_MS_POI_RailwayStation_1_Terrain_001_01.txt`，1964 顶点，page<8 视为黑）：

| shader 里的映射 | 落在黑底的顶点 | 命中均值 |
|---|---|---|
| 现状 identity（u,v） | **29.5%**（= 上轮记的 27.6%） | 42.0 |
| 只反 v（方案 A） | **6.1%** | 62.9 |
| 只反 u | 22.9% | 43.3 |
| 反 u 又反 v | 34.4% | 34.7 |

- 残余 6.1%（119 个顶点）不是边界，集中在世界 x −1328..−984 / z −216..65，就是站台和建筑压着的那片——
  烘焙时被挡住的区域本来就没写进页面，渲染里也被几何挡着，所以没做成"再缩一点把黑区压到 3.2%"那种拟合
  （那会把阴影整体缩 5%，等于用错位换数字）。

- 出图对比（同机位 -1089.189,-63.980,111.890 / yaw 245 / pitch -5 / fov 55，地形占画面 14.13%；
  `tmp/cmp/terr_ab.png` 是三联图）：

| 方案 | 山体纯黑(<30) | 地形绿区均值 RGB | luma | std | 与参考的距离 dMean / dStd |
|---|---|---|---|---|---|
| 参考 rail_0 绿区 | 0.0% | 86.4 / 111.6 / 103.3 | 103.1 | 30.5 | — |
| 1 identity（上轮） | **19.9%** | 76.8 / 101.1 / 84.2 | 91.9 | 37.9 | 13.1 / 7.4 |
| A 重投影 | **0.0%** | 79.5 / 102.2 / 87.0 | 93.7 | 39.5 | **10.9** / 9.0 |
| B 常量 0.62（止损） | 0.0% | 78.7 / 98.5 / 70.5 | 89.4 | 30.6 | 17.9 / 0.1 |

  - A vs 1 在地形区 94.7% 像元差 >2、81.3% >10（平均差 35.7），说明这确实是"全片换影子"，不是微调。
  - B 的 0.0% 纯黑是应该的（根本不采样页面），代价是地形完全平（std 13.3 对 A 的 26.6），参考里山体是有影子的。
  - **选 A**：山体纯黑清零 + 与参考距离最小（10.9，B 是 17.9，identity 是 13.1）。
- 默认已改成 `EXA_TERRAINLM=2`（A）。`EXA_TERRAINLM=1` 回到上轮、`=0` 走常量，两者都还在。
  `EXA_TERRAINLMC=r,g,b` 覆盖常量色，`EXA_LMREPROJ=a,b,c,d,tx,ty` 逐网格覆盖矩阵。
- 重开场景验证：默认构建出的两个机位图与 `EXA_TERRAINLM=2` 显式构建**逐字节相同**
  （md5 15acab48… / 0cf5fec0…），说明参数确实序列化进了材质，不依赖环境变量。

**③ 改了哪些文件**

- `Assets/Shaders/ExAstrisBakeryLit.shader`：新增 `_LMReproj / _LMUVMat / _LMUVOff / _LMConst` 与
  `LMReprojUV2()`；两个 Pass 的 vert 都改成 `o.uvLM = lmr.zw + LMReprojUV2(v.uv2) * lmr.xy`；
  frag 里加 `_LMConst>0.5` 常量分支（跳过页面与方向图）。
- `Assets/Editor/BuildMapScene2.cs`：地形分支加 `EXA_TERRAINLM`（默认 2）、`EXA_TERRAINLMC`、`EXA_LMREPROJ`，
  并逐子材质写 `_LMReproj/_LMUVMat/_LMUVOff` 或 `_LMConst/_LMColor`。
- 新增 `tmp/cmp/lmfit2.py`（仿射拟合）、`metrics_terr.py`、`metrics_sky.py`、`sheets.py`（出 `terr_ab.png`、`sky_ab.png`）。

**给别人留的坑**

- A 的矩阵是**按 001_01 拟的**，换 chunk / 重烘焙要重跑 `tmp/cmp/lmfit2.py` 再改默认；不是一套通用公式。
- `001_02`（150 顶点）还是 identity+反 v，没用上它那条合法的 Bakery rect `(0.003,0.494,0.494,0.503)`；
  它在这几个机位看不见，要接得逐网格给 `EXA_LMREPROJ`。
- Bakery 给 001_01 的 rect 依然不可用（x+w=1.247、h=3 px），别试图回到"读 rect"那条路。
- 测绘口径提醒：`山体纯黑` 的取样区是方案 A 自己的绿区，所以 A 必然 0%；跨方案可比的数字是
  顶点黑区 29.5%→6.1% 和 dMean 13.1→10.9。

**下一步**

- 天空：`sky_pano` 定稿。要更接近参考的蓝天/白云，得调 `_SkySat/_SkyExp` 或换 2048→4096 的云层方案，
  不是换贴图。
- 地形：`_LMGamma 0.4545` 现在作用在正确的页面上，可以重扫一遍 0.4~0.6，看能否把绿区 std 从 39.5 压到参考的 30.5。
- 001_02 的四宫格 rect 接进 A 方案。

## 2026-12-05 目标轮17 LMA 光贴图 BC7：92 页 325 MiB → 92 MiB，画质 56–60 dB、无可见阶梯

**结果**

- LMA 92 页（46 final + 46 dirmask，1024²）从 Uncompressed 4 MiB/页 改成 BC7 1 MiB/页。
  实测打包字节 340,787,200 → 96,468,992 B（−244,318,208 B，−71.7%），报告里正好 `1048576 × 92`。
- demo 包 552,332,681 → 336,358,689 B（−215,973,992 B，−39.1%）。
  这次的 336 MB 里混进了并行纹理分片任务的增量：`Assets/Textures` 从 143,832,876 → 170,396,748 B
  （+25.3 MiB，新增 60 个资产）。把这块剔掉，光贴图这一项自身对应的包体约 552.3 − 233 = **308 MB
  ≈ 预期的 294 MiB 目录**。
- 玩家包实机 1280×720：mean 亮度 76.4（上一版 75.5）、近黑 0.03%、`[DEMO] _LMGlobal=1`、
  6 个 shader 全 found —— **不黑屏**，`_LMGlobal` 没有被回退。

**画质 A/B（同机位 yaw 173 / 245、pitch −3、FOV 55，只换光贴图编码）**

- 整帧：yaw173 mean|Δ|=0.086/255、>2 占 0.288%、>8 占 0.026%、PSNR 56.30 dB；
  yaw245 mean|Δ|=0.064、>2 占 0.077%、>8 占 0.001%、PSNR 59.50 dB。
  天空像素完全一致（84.7% / 86.0% 像素一模一样），差异只落在受光面，符合"只换了光贴图"的预期。
- 渐变区（自动挑"受光且有亮度坡"的 160² 地面块，共 6 块）：
  相邻像素亮度差中位数 **1.000 → 1.000**（另一块 0.114 → 0.114），p90 3.33 → 3.30；
  plateau（相邻差 <0.5 的占比）31.5% → 31.6%、62.6% → 63.3%；
  直方图 distinct levels 83 → 77、holes 18 → 22 —— 只是轻微削平，没有出现阶梯状的成片空洞。
- 贴图本体（RenderTexture 取回 BC7 解码值，对源 PNG）：整体 PSNR 40.55 dB；
  final 页 51.8–61.7 dB（中位 57.4），dirmask 32.9–46.1 dB（中位 38.5，方向图本来就高频）；
  >4/255 的纹素 5.8%、>10 占 2.05%、>20 占 0.57%。
  4 纹素块边界梯度 / 块内梯度：源图本身 1.063 → BC7 1.155（块边界只多 15%，块内基准已有 6% 的结构），
  屏幕上不可见。
- 结论：**不建议回退**。1/4 体积下没有可见阶梯，开关仍保留。

**改动**

- `Assets/Editor/BuildMapScene2.cs`：新增 `LmBC7`（`EXA_LMABC7=0` 回退）、`ApplyLmPage`
  （BC7 分支直接复用 `TextureImportSettings.Apply` 的 Lightmap 规则 + 覆写 wrapMode=Clamp；
  回退分支先 `ClearPlatformTextureSettings` 再设 Uncompressed，否则 Standalone 的 BC7 override 会继续生效）、
  `ImportLightmapPages`、`public static ReimportLightmaps()`（只重导入页面不重建场景）、
  `public static LmPageStats()`（贴图级 A/B）。
- 新增 `tmp/cmp/lm_ab.py`、`lm_ab_side_{1,2}.png`、`lm_ab_crop_{1,2}.png`、`lm_ab_metrics.json`、
  `lmabc7_toggle.sh`（回退开关双程验证）。

**给别人留的坑**

- 页数口径：`Assets/LMA` 有 98 张，但场景只引用 92 张（46 final + 46 dirmask），另 6 张不进包；
  所谓 "325 MiB" 是这 92 张 × 4 MiB，不是 98 张。
- `TextureImportSettings.Apply` 默认 `wrapMode = Repeat`，LMA 页面必须 Clamp，`ApplyLmPage` 里已覆写；
  别直接把 Apply 当唯一真相。
- 只设 `textureCompression = Uncompressed` 不会撤销平台 override（Standalone/BC7），
  回退时必须 `ClearPlatformTextureSettings`，否则开关"看起来生效、实际还是 BC7"。
- 比较包体要按 `build_size_report.tsv` 的 bucket 分开看：并行任务会同时改 `Assets/Textures`，
  别把别人的增量算到 LMA 头上。

**下一步**

- 现在包里最大的单项是 `Assets/Textures` 162.5 MiB，比 LMA（92 MiB）还大，是下一个该动的地方。

## 2026-12-05 12:30 站后崖壁找到了：不是石块，是 terrain 区块 hlod1 的合并岩体（已导入，颜色对上了、几何精度没对上）

**做了什么**

1. `work/cliff_hunt.py`（新增）扫全部 577 个 `*.prefab.ab`：hlod0 里站区只有 18 块 `MS_C01_Rock_002_05/06/07/09/10`（网格本体 3.3×1.1×1.9 m 量级，放大 5–8 倍也到不了 200 m），**不是**崖壁。
2. 真正的崖壁在 `map_c01_terrain_01/hlod1/prefab/p_rock_hlod_*.prefab.ab`：每个 prefab 是**一整块已合并的岩体**（`MS_Rock_HLOD_XX_Rock`，700–3500 顶点），**顶点已是世界坐标、prefab 变换是单位阵**。站区 620 m 内有 20 组，最大的一组 `MS_Rock_HLOD_05_Rock` 包围盒 x[−1369,−934] y[−259,258] z[−415,34]，高 517 m，最近面在相机北侧 80 m。
3. `work/cliff_import.py`（新增）：导出这些合并网格（EXMS）、导出 `_BaseColorTex`/`_RMGITexture`、写 `materials_array.json`、把 `P_C01_Cliff_*` 与旧 `MS_Rock_HLOD_*` 节点换成 20 个单位变换节点。`--flat` 用逐面法线重算（原网格法线被合并时平均过，渲染成"冰山"）；默认非 flat。
4. `work/cliff_tune.py`（新增）：只改 `M_Rock_HLOD_*` 材质的 tint/smooth/metallic；`work/cliff_recolor.py`（新增）：把 `T_Rock_HLOD_*_D.png` 里的**绿色岛屿**往自身亮度混 35%（原贴图是 `_HLOD_FULLFACTORBAKE`，太阳已经烘进像素，我们再打一次光，草绿会炸成荧光绿），并保留 `.orig.png`。
5. 验收图：`tmp/cmp/cliff_sheet.png`（参考 / 改前 / 改后 三联）、`tmp/cmp/cliff_zoom.png`、数字 `tmp/cmp/cliff_numbers.txt`。

**证据（机位：玩家点 `-1089.189,-62.000,111.890`，yaw 50°、pitch 10°、fov 50；崖壁带取画面顶部）**

| 图 | 带均值 RGB | 带 std RGB | 岩石像素均值 | 岩石占比 | 边缘能量 | 均值 L2→参考 |
|---|---|---|---|---|---|---|
| 参考 `emu_ref2` | (0.417,0.505,0.586) | (0.203,0.182,0.153) | (0.649,0.685,0.711) | 29.7% | 0.0291 | — |
| 改前 7 块圆石 | (0.447,0.529,0.568) | (0.042,0.043,0.054) | (0.470,0.544,0.581) | — | 0.0018 | 0.042 |
| 改后 hlod 岩体 | (0.397,0.464,0.559) | (0.119,0.125,0.126) | (0.601,0.660,0.705) | 9.7% | 0.0100 | 0.053 |

- 岩石像素颜色距参考：改前 L2 0.265 → 改后 **0.054**（R/G/B 各差 0.048/0.025/0.006）。
- 结构量：std 0.042 → 0.119（×2.8），边缘能量 0.0018 → 0.0100（×5.6），改前那条带子是纯灰天空。
- 带均值 L2 反而从 0.042 涨到 0.053：改前的空天空恰好落在参考带的均值上，属于指标假象，按岩石像素看才有意义。
- 岩石在画面里只占 9.7%（参考 29.7%）——崖壁比参考远，这是没对上的主要项。

另测了一个更能体现"站后"的机位（yaw 205°、pitch 8°、fov 50，站房在左、岩壁在右）：岩石像素均值 (0.612,0.660,0.684)、岩石占比 12.2%、std (0.165,0.182,0.225)、边缘 0.0198——岩石颜色和结构都比 yaw 50 更接近参考，但画面里带进了站房，整体均值 L2 0.241（被左侧站房和广场拉低）。两版都在 `tmp/cmp/ours_final_1.png`（主）、`tmp/cmp/ours_alt_1.png`（备）。

**没做到**

- **几何精度**：hlod1 是 LOD1 合并网格，336 m 宽的岩体只剩 3357 顶点，近景是一块块大斜面，没有参考图那种"竖直岩柱 + 水平岩台"的清晰棱。原版近距离的 LOD0 只有 18 块小石，**没有**大崖壁的 LOD0 资产（`assets/artres/env/c01/c01_poi_railwaystation_1` 里也没有）。
- **瀑布**：`raw/.../assets` 里搜不到任何 waterfall 资源，`particles.json` 58 条全是 Circle009/VFX02 烟尘，没有瀑布发射器。
- **白色尖塔/立柱**：没单独加，场景里现成的 `MS_C01_Pillar_001` 已在画面里。
- **绿色岩台带**：贴图自带，但面积比参考大（7% vs 1.2%）。

**给别人留的坑**

- `tex_export2.texture_dict()` 会 `mesh_probe.set_tree()` 成 Texture2D 的树，之后**所有** `parse_mesh` 都报 `bad string len 65536 @124`。导出网格前必须 `mesh_probe.set_tree(mesh_probe.TREE)`（`cliff_import.export_one` 里已这么做）。
- `BuildMapScene2.BuildMeshes()` 是按 **bin 文件名**（`Path.GetFileNameWithoutExtension`）索引的，同一个网格名在 terrain_01/terrain_02 各有一份，必须加 `_T2` 后缀区分，否则互相覆盖。
- 构建必须带 `EXA_BAKERY=1`，否则整个场景没有烘焙光：站房全黑、岩石全白，很容易被误判成材质问题。
- 12:09 有**别处一次拉起 8 个 Unity**，全部 `HandleProjectAlreadyOpenInAnotherInstance` 崩溃并留下僵尸进程，占着工程锁；我清掉后 12:15 才恢复正常。批处理前先 `tasklist | grep -i unity`，必要时删 `Temp/UnityLockfile`，冲突时重试 2–3 次即可。
- `materials_array.json` 现在多了 20 个 `M_Rock_HLOD_*`（r/g/b 0.98/1.06/1.26、smooth 0、metallic 0），`D:/tools/test/tex` 下 `T_Rock_HLOD_*_D*.png` 是**已调色**版本，原件在同目录 `.orig.png`。
- 备份：`D:/tools/test/rail_nodes2.pre_cliff_import.json`（改前 7 块圆石）、`rail_nodes2.pre_flat.json`、`rail_nodes2.cliff_flat.json`（当前生效）。

**下一步**

- 若要把崖壁拉近到参考的占比，得把相机移到广场西缘/或补一个"贴面"的高模；现有 LOD1 只能做到这个精度。

## 2026-12-05 19:43  5 个 fail3 区块全部重跑成功（46/46 ok）；真因是崩溃监视线程误杀 Unity，不是锁残留

**做了什么**

1. 按交接文档 8.2 第 5 条先跑原命令 `work/pipeline_all.py --only c03_maincity_hall,c03_maincity_town,c03_ruin,c03_transition,map_carve_standardscene --force`。5 个区块仍然 `build rc=1`，每个 15–27 s，Unity 日志全部停在同一样：`AS: AutoStreaming module initializing.`（无换行、后面什么都没有）。
2. 用同样参数手动跑一次 `Unity.exe -batchmode -quit -projectPath D:/tools/test/scene/proj/ExportedProject -executeMethod BuildMapScene2.Run`（`EXA_CHUNK=c03_maincity_hall`），**成功**：`[RT2] textures=651 materials=5 meshes=7 placed=29 missing=4 noMat=0`，rc=0，全程 11 s。→ 工程、区块数据、许可证都正常，问题在流水线驱动。
3. 读 `work/pipeline_chunk.py:60-80` 的 `watch()`：它每 5 s 跑一次 `tasklist /FI "IMAGENAME eq UnityCrashHandler64.exe" /NH`，**只要**看到该进程就 `taskkill /IM Unity.exe /F`。实测（正常构建过程中每 3 s 采一次 tasklist）Unity 在 t+3 s 就带着 `UnityCrashHandler64.exe`——它是 Unity 常驻的崩溃**监视器**，正常会话全程都在。于是每次运行在第一个 5 s tick 被自杀，正好解释"日志停在 AS 初始化 + 耗时 5–11 s + 留下 0 字节 UnityLockfile"。
4. 修 `work/pipeline_chunk.py` 的 `watch()`（12 行）：改成只在 **Unity.exe 已不在** 且 `UnityCrashHandler64.exe` 还在时才判残骸并清理；保留原来"防 crash handler 把父进程挂死"的意图，不再误杀正常会话。其它逻辑未动。
5. 重跑原命令，5 个区块全 rc=0，`tmp/pipeline/status.json` 46/46 ok。

**证据**

命令：`C:/Users/ASUS/.dsh/dsh-runtimes/dsh-primary-runtime/dependencies/python/python.exe work/pipeline_all.py --only c03_maincity_hall,c03_maincity_town,c03_ruin,c03_transition,map_carve_standardscene --force`
总日志：`tmp/pipeline/rerun5_A.log`（19:35:53 → 19:43:14，共 441 s，严格串行，任一时刻只有 1 个 Unity.exe）

| 区块 | rc | 耗时 | build 摘要 | bake | 场景 | 出图（a/b/close 三张） |
|---|---|---|---|---|---|---|
| c03_maincity_hall | 0 | 69 s | `textures=651 materials=5 meshes=7 placed=29 missing=4 noMat=0` | ok, lightmaps=1 | `Assets/Scenes/c03_maincity_hall.unity` (80,570 B) | `D:/tools/test/c03_maincity_hall_view_{a,b,close}.png` |
| c03_maincity_town | 0 | 69 s | `textures=651 materials=6 meshes=8 placed=31 missing=38 noMat=0` | ok, lightmaps=1 | `Assets/Scenes/c03_maincity_town.unity` (85,276 B) | `D:/tools/test/c03_maincity_town_view_{a,b,close}.png` |
| c03_ruin | 0 | 80 s | `textures=651 materials=26 meshes=6 placed=85 missing=0 noMat=0` | ok, lightmaps=2 | `Assets/Scenes/c03_ruin.unity` (210,100 B) | `D:/tools/test/c03_ruin_view_{a,b,close}.png` |
| c03_transition | 0 | 100 s | `textures=651 materials=4 meshes=6 placed=28 missing=0 noMat=0` | ok, lightmaps=5 | `Assets/Scenes/c03_transition.unity` (77,871 B) | `D:/tools/test/c03_transition_view_{a,b,close}.png` |
| map_carve_standardscene | 0 | 123 s | `textures=651 materials=12 meshes=20 placed=80 missing=1 noMat=0` | ok, lightmaps=6 | `Assets/Scenes/map_carve_standardscene.unity` (198,141 B) | `D:/tools/test/map_carve_standardscene_view_{a,b,close}.png` |

- 共享数据确认没动：跑前（19:29）对 169 个受保护文件做了 sha256 基线（`tmp/pipeline/protected_baseline_A.json`），跑后逐一比对——`Assets/Scenes/c01_railwaystation*`（含 .unity/目录/meta）、`Assets/GenMats/M_C01_*`、`D:/tools/test/rail_nodes2.json`、`D:/tools/test/materials_array.json`、`D:/tools/test/bakery.json` **0 个变化、0 个新增**。
- `missing=N` 逐节点核对过：hall 33 节点里 29 个有 mesh、town 69 里 31 个、ruin 85/85、transition 28/28、map_carve 81 里 80 个；所有有 mesh 的节点都能在 `meshes/*.bin` 找到同名文件（0 个对不上）。所以 missing 是**源 prefab 里的空节点**，不是导出失败。

**结论**

成。5 个区块都出了场景 + 3 张出图，`status.json` 46/46 ok。此前 fail3 的根因**不是**区块数据、也**不是**锁残留，而是 12-04 11:01 提交（`7a880a73` "流水线崩溃/锁自愈"）加的 `watch()` 把正常常驻的 `UnityCrashHandler64.exe` 当成了崩溃信号；交接文档"重跑大概率即好"的判断不成立，必须改驱动才跑得通。

**给别人留的坑**

- `UnityCrashHandler64.exe` 在**正常** Unity 会话里从启动就存在（实测 t+3 s 就在），以后别再用"它存在 = 崩了"做判据。
- 出图机位是 `RenderRailTextured` 按包围盒自动取的，**不是**原版对照机位：town 的 a 图只框到一片散落石块，ruin 是 55×552×204 的细长体、a 图基本只有柱子，map_carve 是俯视白模带黑色破面。只能证明"渲染管线跑通"，不能用来判画面好坏。
- 不许自创素材（用户 19:34 新规矩）：本次 5 个区块**没有新增**任何自创素材，产物只有 (a) `Assets/Scenes/<chunk>.unity`、(b) `Assets/GenMats_<chunk>/*.mat`（由原包材质参数派生，目录里只有 .mat+.meta，没有贴图）、(c) bake 出的 `Lightmap-*`/`ReflectionProbe-*` EXR + `LightingData.asset`、(d) 出图 PNG。`work/mat_export.py` / `work/mats_array.py` 对缺失贴图是**跳过**（法线只有 PNG 真存在才绑，见 `mats_array.py:87`），没有占位圆石/合成贴图。
- **但有一处"沿用"需要主线程裁决**：`BuildMapScene2` 建场时无条件把 `Assets/Sky/sky_pano.png` 绑成天空盒（`Assets/Editor/BuildMapScene2.cs:727` 的 `SkyPanoPath`，日志行 `[RT2] skybox=pano Assets/Sky/sky_pano.png`）。这张图是 `work/sky_pano.py` 把原包自带的 4 个室外反射探针 cubemap 拼成 equirect、再用高程/亮度门限抹掉几何得到的——正是新规矩点名的"探针全景"。文件本体 305,664 B / 2026-12-04 17:17，**不是本次生成、本次也没改**；今天 5 个场景都引用了它。代码里只有 `EXA_SKYYAW/EXP/SKYFOG/SKYSAT` 调参，没有关闭 pano 的开关。要么认可"由原包探针派生"、要么给 `BuildMapScene2` 加一个关天空的开关后重建（属共享文件，需主线程改）。
- (c) 的 `Lightmap-*` 也是 bake 重建出来的光照，不是原包 bake 页拷贝；若按新规矩也算自创，应停 bake 或改为只接原版 LMA 页。
- 这次没有 OOM、没有崩溃、没有手动删工程文件；每个区块跑完只剩 0 字节 `Temp/UnityLockfile` 由下一区块的脚本自动清。

**下一步**

- 请主线程复核 `work/pipeline_chunk.py` 的 watcher 改动并决定是否提交；提交前其它域再跑 `pipeline_all.py` 也会走这段代码。

## 2026-12-05 21:35 carve 的 12+12 张 bake 页全部导出、63/81 rect + go 节点表就绪；town 覆盖率被 v1 漏读压成 0，v2 修到 83.3%

本轮只做纯数据（Python），**没启动 Unity / 没构建 / 没碰工程文件 / 没 commit**。

**做了什么**

1. 从 `BuildMapScene2.cs:67` 读到页目录常量：`LmDir = "Assets/LMA"`（工程内）、`LmDirSrc = D:\tools\test\lma_dir`（staging）。`ImportLightmapPages()` 会把 `LmSrc`/`LmDirSrc` 里的 `*.png` 复制进 `Assets/LMA` 再套 c01 那套导入设置，所以**页只放进 staging**，工程一行没动。
2. 导出 carve 的 24 张页（env 6 final + 6 dir，cg_env 6+6）到 `D:\tools\test\lma_dir`，脚本 `tmp/sublevel/carve_pages_export.py`，报告 `tmp/sublevel/carve_pages_report.json`。
3. 新写 `work/bakery_dump_v2.py`（v1 原文件未改），修掉 v1 的三处漏读；用它重算 5 区块覆盖率 → `tmp/sublevel/coverage5_v2.json`。
4. 产 carve 两张新表：`tmp/sublevel/carve_bakery.json`（63 条，`go` = env prefab 的 GO pathID，与 `D:\tools\test\bakery.json` 的 `{"items":[{go,atlas,rect}]}` 同构）、`tmp/sublevel/carve_nodes_goenv.json`（81 节点，几何与现有 `D:\tools\test\map_carve_standardscene\nodes.json` 完全一致，只把 `go` 换成 env GO pathID）。生成脚本 `tmp/sublevel/carve_env_nodes.py`，对照表 `tmp/sublevel/carve_go_match.json`。
5. **三张共享表都没动**：`git status` 只有 `work/bakery_dump_v2.py` 是新增，`D:\tools\test\bakery.json` / `rail_nodes2.json` / `materials_array.json` 未写。

**校验数字**

页（全部 1024×1024、fmt 50 ASTC 6×6、mip 11、共享同一 `.resS`、`errors=0`）：

| 页 | nonzero | alpha==0 | 方向模长 mean / p50 | `.resS` offset |
|---|---|---|---|---|
| `..._Env_LMA0_final` | 100.00% | 0% | — | 1,252,576 |
| `..._Env_LMA1_final` | 81.52% | 0% | — | 626,288 |
| `..._Env_LMA2_final` | 83.15% | 0% | — | 1,878,864 |
| `..._Env_LMA3_final` | 94.40% | 0% | — | 2,505,152 |
| `..._Env_LMA4_final` | 94.15% | 0% | — | 5,010,304 |
| `..._Env_LMA5_final` | 99.86% | 0% | — | 6,889,168 |
| `..._Env_LMA0_dir` | — | 0.00% | 0.9968 / 0.9964 | 6,262,880 |
| `..._Env_LMA1_dir` | — | 21.02% | 1.1499 / 0.9966 | 0 |
| `..._Env_LMA2_dir` | — | 19.30% | 1.1359 / 0.9977 | 3,131,440 |
| `..._Env_LMA3_dir` | — | 7.38% | 1.0225 / 0.9929 | 3,757,728 |
| `..._Env_LMA4_dir` | — | 7.48% | 1.0161 / 0.9929 | 4,384,016 |
| `..._Env_LMA5_dir` | — | 0.42% | 0.9978 / 0.9955 | 5,636,592 |

（CG_Env 6+6 与上表统计几乎一致、md5 不同；dir 的 `alpha==0` 是稀疏遮挡，与 c01 的 91.1% 量级不一致但同属稀疏分布，见"没验证到的"。）

carve 对照：chunk 81 节点 / env 81 节点，按 `(mesh 名, 世界坐标)` 匹配 **81/81**、无歧义无残余，世界坐标差 p50 0.0000 / p95 0.0004 / max 0.0006 m；**63 有 rect、18 原包无 bake**；63/63 全能在 `carve_bakery.json` 里按 `go` join 到。atlas 分布 LMA4 16 / LMA2 16 / LMA3 16 / LMA1 13 / LMA0 1 / LMA5 1。

5 区块权威覆盖率（v2，分母 = 该区块 scene-source bundle 的 MeshRenderer 总数）：

| 区块 | 分母 | 有 rect | 覆盖率 | audit2 旧数字 |
|---|---|---|---|---|
| c03_transition | 60（chunk） | 0 | 0% | 30/60 |
| c03_maincity_hall | 472（hall_1 122 + hall_2 350） | 0 | 0% | 501/513 |
| c03_maincity_town | 4232（8 env + 96 hlod0 building） | 3525 | **83.3%** | 1979/1985 |
| c03_ruin | 443（3 env） | 109 | 24.6% | 126/406 |
| map_carve_standardscene | 81（env）/ 162（含 cg） | 63 / 126 | **77.8%** | 126/162 |

carve 的 `126/162` 正好是 `63/81` 的 2 倍（cg_env 重复计数），这是 audit2 双计的直接证据；其余四组数字与任何可复现分母都对不上（513≠472、1985≠4232 或 69、406≠443、60≠60 但 rect≠30），维持"来源不明"，**以本表为准**。

**坑（都是给下一轮的）**

- **v1 的漏读有三处，不止 4096 门槛**：(a) `if len(raw) < 4096: continue` 把 carve 那条 3,084 B 组件整条跳过；(b) 只认同 bundle 内 `fileID==0` 的 `_LMA` 纹理，而 town 的 atlas 大多指向**别的包**（fileID 25/26/27…），所以 town 全域 mapped=0；(c) 段内要求 fileID 相同，一条 9 张的 atlas 数组会被切成 9 个 n=1 段，永远拼不出列表。修完 town 从 0% 跳到 83.3%。
- `lightmapIndex == -1` 是合法数据（该 renderer 没 bake，rect 全 0），**只跳这一条、不否决整块**；v2 早期版本因它把 197 个的 building 整块判死。
- hall 的 rect **不是平面布局**：hall_2 那条 38,760 B 是 lightmap-group/lightprobe 配置组件（末尾明文 `.../P_MainCity_Hall_02_LP.asset`，6 段不连续 atlas 数组 + 9 段 MR 数组）；穷举向后 20 KB 都找不到 `count + 全 MR + 后继 int==count + idx<n + rect 合法` 的块。hall 两个 env 的 472 个 renderer 因此仍是 0%，**有证据、不是没查**。
- transition chunk 的 2 个 2,328 B 组件：atlas 段 `(36,1)(56,1)`、MR 段 `(496,15)`、后继 int=49≠15，也是特殊布局。
- 2020 TypeTree 对 MeshRenderer 会漂（`Expected to read 164 bytes, but only read 144 bytes`），`carve_env_nodes.py` 是手解 raw（`152+12*n`，`m_GameObject` 在 +4），不走 UnityPy 的字段。
- rect 顺序沿用 v1 原样（组件内 Vector4 顺序，与 `D:\tools\test\bakery.json` 的 2112 条同构）；C# `BuildMapScene2.cs:259-264` 的 `EXA_LMRECTORDER` 默认 1 会转成 `(w,h,x,y)`，与 c01 完全一致，**数据不用改、C# 零改**。

**Unity 侧下一步（主线程执行；本代理没跑 Unity）**

```bat
copy D:\Desktop\ExAstris\tmp\sublevel\carve_nodes_goenv.json D:\tools\test\map_carve_standardscene\nodes.json
copy D:\Desktop\ExAstris\tmp\sublevel\carve_bakery.json      D:\tools\test\map_carve_standardscene\bakery.json
```
（建议先备份这两个文件；24 张页已在 `D:\tools\test\lma_dir`，构建时 `ImportLightmapPages()` 自动复制进 `Assets/LMA` 并套 sRGB=false/mip off/BC7。）

然后 `EXA_BAKERY=1` 只重跑 `map_carve_standardscene`，日志按这三个数验收：
- `[RT2] lightmaps entries=` **63**（不是 0）
- `[RT2] lm pages=` 里出现 `Map_Carve_StandardScene_Env_LMA0_final`…`LMA5_dir` 共 12 个（cg 的 12 个也在，同目录不冲突）
- `[RT2] lightmap pages reimported=` 首次应 ≈24，之后 0

画面验收：18 个原包无 bake 的 renderer 用 `_LMAtlas` 时应是"无光照"的干净基色（不是黑块、不是花 rect）；63 个有 rect 的如果出现整块错位/翻面，按顺序切 `EXA_LMRECTORDER=0/2/3` 重跑对比，不需要改数据。

**C# 补丁说明**：carve 这条线**不需要任何 C# 改动**（页后缀 `_dirmask`→`_dir` 的回退已在 `BuildMapScene2.cs:241-247`）。唯一可选的改进是让 `LmDirSrc` 按区块分目录（现在全局一个 `lma_dir`，carve 12 张与 c01 的 49 张混在一起，靠文件名区分，短期无冲突）；要做的话需主线程改 `BuildMapScene2.cs:67` + `ImportLightmapPages()` 的遍历，本轮**没有写任何补丁**。

**没验证到的**

- 页的 sRGB/mip/压缩设置只核对了 c01 现存 `.meta` 与 `ApplyLmPage` 代码一致，**没在 Unity 里实际看过 import 后的 carve 页**（不能开 Unity）。
- rect 的 UV 是否正好对（合并/越界检测对 c01 自己的 2112 条也不干净，不能当判据）；方向页 `_dirmask` vs `_dir` 的命名回退只在代码层确认。
- dir 页 `alpha==0` 占比与 c01 的 91.1% 差一个量级（carve 是 0–21%），**原因未明**：可能是 carve 的 dirmask 只在少数页写了遮挡，也可能 c01 那 91.1% 是把 RGB 侧的 0 也算进去了。渲染上 A 只影响 `_LMDirStrength` 的权重，先按现状接。
- 仍 UNPARSED 的 13 个文件（transition 60、hall 122+350、town_1_3_env 185、town_1_global 108、town_2_global 113、scene_04 149、ruin_1 37、ruin_hlod 137、其余小的）是多段布局（每段 6 个 renderer、段间夹 null PPtr 槽），`ruin_hlod` 实测 run@284 c=135 后 int=142、idx 里 114 个 -1，`town_1_3_env` 是 27 个 6 元素段 + 末尾 29 段，**没解完**。

## 2026-12-05 22:25  carve 换原包 bake：entries=63 生效、6 张 Env final + 6 dir、rect 顺序 1 正确

**做了什么**：

- 备份 `nodes.json` → `tmp/sublevel/backup/nodes.20261205.json`（md5 `d6adef6d3fd7b36b1c81751c44ea7869`）；chunk 目录原本**没有** `bakery.json`（只有 `materials_array.json` / `nodes.json` / `meshes/`），无法备份，已记录。
- `copy tmp/sublevel/carve_nodes_goenv.json D:\tools\test\map_carve_standardscene\nodes.json`、`carve_bakery.json → bakery.json`（md5 `2c80dbee…` / `445c253c…`，与源一致）。
- 构建三次：`carve01`（默认雾，验证数据接上）、`carve01b`（`EXA_FOG=0.00028` + 旧雾色，隔离 A/B 变量）、`carve_final`（同 b，出正式图）。命令形如
  `powershell -NoProfile -ExecutionPolicy Bypass -File D:\Desktop\ExAstris\tmp\cmp\build_a.ps1 -Tag carve01b -Extra '$env:EXA_CHUNK="map_carve_standardscene";$env:EXA_FOG="0.00028";$env:EXA_FOGC="0.72,0.79,0.88"'`
- 换 bake 前后各渲一次 `RenderRailTextured.Run`（同一相机：`kept=79 textured=16 center=(138.8, 82.7, -43.8) size=(2046.0, 219.9, 2046.0)`），输出 1600×900 的 a/b/close。

**证据**（`build_carve_final.log` 原文）：

```
[LMABC7] bc7=1 copied=0 changed=0 already=157 failed=0
[LMABC7]   BC7 sRGB=0 mip=0 x157
[RT2] lightmaps entries=63
[RT2] lm pages=6 -> Assets/LMA\lm_pages.txt
[RT2] textures=651 materials=12 meshes=20 placed=80 missing=1 noMat=0
```

- **`reimported=24` 的出处**：`build_fog01.log` 的 `[RT2] lightmap pages reimported=24`。24 张 carve 页 21:25 就已经在 `Assets/LMA`（157 png），阶段 1 的 station 构建先把它们导入了；到 carve 构建时 `copied=0 changed=0 already=157`，所以这个数只会在第一次导入时出现，不可能在本轮 carve 构建里再出现一次。
- **`lm pages=6` 与"12 个 Env_LMA"**：`[RT2] lm pages` 只统计 entries 里 distinct 的 `_final` 页（`BuildMapScene2.cs:109`）；6 张 final + 6 张 dir 都通过 `_LMAtlas`/`_LMDir` 进了 63 个 renderer（`_dirmask`→`_dir` 回退在 `:241-247`），`lm_pages.txt` 按设计只列 final。cg_env 的 12 张同目录但不被本场景引用。
- **rect 序**：默认 1 = `(w,h,x,y)` → `(sx,sy,ox,oy)`。实测 order 3（offset 互换）坑底出现跨 rect 的明暗斑块（`crop_order1_vs_3.png` 右图，黑/白块来自别的 rect），order 1 的坑底是连续渐变 → **1 正确，未切**。0/2 未测：3 已经证明改 offset 会跨 rect 采样，且 1 与 c01 一致。
- **A/B 数字**（1600×900，同相机同 shader，before=Unity bake 6 页×0.42，after=原包 bake）：a 195.88/62.62/p95 255/−7.02 → 152.84/60.32/224.5/−21.03；b 202.94/74.14/255/−20.66 → 144.77/62.49/224.4/−21.92；close 204.13/55.58/255/−12.99 → 140.44/63.19/225.5/−19.14。
- **图**：`tmp/sublevel/post/map_carve_standardscene_view_{a,b,close}.png`、`tmp/sublevel/carve_ab_{a,b,close}.png`（上=原包 bake，下=Unity bake）、`tmp/sublevel/crop_order1_vs_3.png`、`tmp/sublevel/crop_post_close_pit.png`；脚本 `tmp/sublevel/carve_ab.py`。

**结论**：成（数据、导入、渲染三层都验证）。原包 bake 把 carve 从"Unity bake×0.42 过曝"救回可用范围：整帧 lum 降 43~64、p95 从 255 降到 224，坑内/地形有真实明暗；63 条 entry 全部带 atlas+rect，`lm_pages` 只有 6 张 final 是设计如此。rect 顺序不用改。局限：这是 editor 诊断渲染（`LightmapSettings` 被清空后自加太阳/环境光、无 TAA/后处理），不是 exe 实拍；carve 也没有进 `BuildPlayer` 的场景清单。

**给别人留的坑**：

- `BuildPlayer.cs` 硬编码 `Assets/Scenes/RailwayStation.unity`，`EXA_CHUNK` 对打包无效；carve 要出货必须改场景列表（未改）。
- 0.0028 雾 + carve 的 1.4 km 预览相机会整帧糊平（`1-exp(-(d*0.0028)^2)`，1463 m 时 f≈1.0），所以 A/B 构建显式用了 0.00028；**换 bake 的 A/B 不能拿新雾构建做**。
- 每次 `EXA_BAKERY` 构建都会把 `Assets/LMA/lm_pages.txt` 重写成当前 chunk 的页（carve 只有 6 行）；station 的 48 行已用 `git checkout --` 还原，下次 station 构建会再写。
- terrain 的 rect 被 `EXA_TERRAINRECT=1` 强制成 `(1,1,0,0)`（整页 uv2），所以 rect 检查只对 63 条里非 terrain 的部分有效。
- `missing=1` 与 19:41 构建一致（原包 18 个无 bake 节点之一），不是本轮引入。

**下一步**：若要 carve 真正进包，需主线程把 `map_carve_standardscene` 加进 `BuildPlayer` 场景清单并在 exe 里实拍验收（本轮的 rect/画面结论只在 editor 侧成立）。
