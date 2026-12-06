# DEVLOG-B-材质光照

> 本域范围：材质 / 光照 / 天空（mats_array、bakery、sky_*、cubemap）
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

## 2026-12-05 19:00  反光贴图 / 室内色温 / 室内地面退化 rect 三件收口

**做了什么**：
- 反光：`materials_array.json` 回填实验版缺失的 9 个 `nrm` + 10 个 `brush`（63→72 / 0→10）。着色器加 `_Mirror`（默认 0，掠射角、**不乘 albedo** 的反射项），因为原 metal 项是 `albedo*env`，深蓝地砖把天空反射乘死了。`BuildMapScene2.cs` 给 BluekFloor 的 `_Glossiness/_EnvMip/_Spec` 覆盖移到 `ApplyEnvDefaults` **之后**（原来被 1166/1229 行覆盖，镜面从未生效），`_Mirror=0.5`；金属/柱头/柱础/扶手/踢脚/Pillar 材质 `_SpecIntensity=0.42`、`_SpecPower=56`、`_BrushProc=1`、`_Mirror=0.30`。
- 色温：`IndoorMarkers` 从 `"RS_Station_Room_"` 宽集收窄为地面/道具/柱头柱础类（`Station_Internal`、`Station_ColumnHead/Base`、`Room_Handrail/Table`、`Room_*_Floor`）。新增排查开关 `EXA_INDOORMK`（临时替换标记集）、`EXA_EXTWARM`（放开 ExteriorWall 限制，默认 0）、`EXA_LMDBG`（打印 Floor 的 rect）、`EXA_NEARDBG`（打印相机 25 m 内 renderer 名/材质）、`EXA_TINT="substr;r,g,b"`（按名字染色定位物体）。
- 退化 rect：`MS_C01_RS_Station_Room_E_Floor_001_02_02` 在 `bakery.json` 里的原始 rect 是 `(0.00293, 0.49414, 0.49414, 0.00293)`，h 只有 3 px（`bakery.json` 共 333 条 `min(w,h)<0.008`），**数据侧没有可修的正确 rect**。改为让这类室内地面走 `_Indoor` 的室内解析光分支。

**证据**（打包 player 实拍，`tmp/cmp/`）：
- 反光 A/B `ab01_mirror.png`：地面 region(1150,900,1650,1030) `(77.8,91.7,114.1) lum 90.4` → `(111.6,128.0,151.2) lum 126.2`（原版地板参考 126/138/146）；墙面 `(88.2,94.3,94.9)` 不动；全帧 3.0% 像素变化且集中在 y>880。
- 色温 A/B `ab02_indoor.png`：室内机位 `-1100,-58.5,52,165,30`，地面 `(110.3,119.9,127.2) R-B -16.9` → `(119.4,105.8,89.8) R-B +29.6`。
- 宽集会伤外立面：用老标记集时广场起始机位 17.1% 像素变化、墙面 `R-B -6.7 → +10.0`（`plaza_indoor_ab.png` 可见整圈墙面变棕）；收窄后广场只有 2.52% 像素变化，墙面/地面完全不变，仅广场左柱 `R-B -18.2 → -5.9`。
- 地面单独 A/B `ab03_floor.png`（同一帧只切地面标记）：`(110.9,120.2,127.2) lum 118.7` → `(119.4,105.8,89.8) lum 107.5`，43.6% 像素变化，冷暖差异一眼可见。

**结论**：
- 三件都生效，默认开启：`EXA_NRM=1`、地面 `_Mirror=0.5`、`EXA_INDOOR=1`（窄标记集）、`EXA_EXTWARM=0`。
- 回退变量：`EXA_NRM=0` / `EXA_FLOORMIRROR=0` / `EXA_METALMIRROR=0` / `EXA_FLOORGLOSS=0.35` / `EXA_FLOORMIP=3.5` / `EXA_INDOOR=0` / `EXA_EXTWARM=1`。

**给别人留的坑**：
- **已知数据限制，不再尝试绕过**：室内大面墙与大白柱（`Room_*_Wall_005_02/07`、`P_C01_RS_Station_Pillar_001`）和广场外立面共用 `M_C01_ExteriorWall_002_02`，同节点双面可见，按节点名分不开。暖色一开，立面就从 `R-B -6.7` 翻到 `+10.0`（棕）。故室内墙/柱仍是天空色反射。
- 大白柱套金属规则后只是**变暗变暖**（`(96.4,84.5,69.7) lum 86`），离参考的亮米色金属柱更远，故未启用。
- `EXA_TINT`/`EXA_NEARDBG`/`EXA_LMDBG`/`EXA_INDOORMK` 是调试钩子，走环境变量、默认不触发，发布前可留可删。
- 退化 rect 只能近似，想要真烤出来的室内地面光必须重做该网格的 UV2 / 重烘，不是改参数能解决的。

**下一步**：若要把室内墙也改暖，需要先把墙板拆成内外两套网格（几何域），否则一定连带立面。

## 2026-12-05 20:10  方案调研（未实施）：地面真镜面走「平面反射」，SSR 否决

> 本节只写方案，**没有改任何文件**（唯一写入就是本节）。对应 `HANDOVER-2026-12-05.md` 8.1 第 1 条 / 8.3 第一优先项。
> 结论一句话：**给地面挂镜像相机 + RenderTexture 的平面反射**（2 个新文件 + 主 PS 里 6 行改动，共享文件一行不用碰）；SSR 必须替掉整条帧路径，代价和风险都不成比例，不做。

**做了什么**：
- 只读核实渲染管线、着色器挂点、后处理/天空接线、两个共享文件的写入点。
- 对比两条路线（平面反射 / SSR）在 Unity 2020.3.45f1 + **内置前向**下的改动面、开销、冲突、显存、可验证性。
- 顺手核实了原版反光的真实实现，以及"白色反光条"到底是什么（见第三节，影响验收口径）。
- 按新硬规矩（不许自创素材）审计：本方案是否需要新素材、现有天空/探针/崖壁的素材来源。

### 一、现状（全部只读核实）

| 项 | 实测 | 位置 |
|---|---|---|
| 渲染管线 | **内置 Forward**，不是 Deferred、不是 URP | `GraphicsSettings.asset:42 m_CustomRenderPipeline: {fileID: 0}`、同文件 `m_DefaultRenderingPath: 1`、`ProjectSettings.asset:561 m_RenderingPath: 1` |
| URP 包 | 没有。`Packages/manifest.json` 只有内置模块 | `Assets/Scripts/Unity.RenderPipelines.Universal.Runtime/` 是 AssetRipper 从原包 dump 的存根，未接线 |
| 着色器结构 | 单主 Pass（**无 LightMode tag → 隐式 ForwardBase**，CGPROGRAM）+ 一个 `LightMode=ForwardAdd` Pass，**没有 Deferred pass** | `Assets/Shaders/ExAstrisBakeryLit.shader:119-463`、`:467+` |
| v2f / vert | `v2f` 在 `:202-211`（pos/uv/uvLM/nWS/tWS/bWS/posWS，**没有 screenPos**）；vert `:213-225` | 同上 |
| 环境采样 | `:361-396`：`V=normalize(_WorldSpaceCameraPos-i.posWS)`、`R=reflect(-V,nWS)`、`envMip=max(0,_EnvMip*(1.35-0.95*gloss))`、室内走 `_Indoor`、室外 equirect 采样 `_EnvPano` | 同上 |
| 金属项 | `:415-419`：`metal = albedo*env*(0.95+1.00*fres)*_MetalBoost*brush`，`metalShare=saturate(_Metallic)*(1-_MetalDiffuse)` | 同上 |
| `_Mirror`（现在的假镜面） | `:442-450`：`col += env*fres*_Mirror*(0.35+0.65*lmLumM)`，`fres=pow(1-dot(nWS,V),5)`（`:397`）。**只吃 `env`（全景），所以只能反射天空** | 同上；强度由 BuildMapScene2 写入（地板 0.5 / 金属 0.30） |
| 雾/色调 | `:451` Reinhard、`:453-459` 手写指数平方雾 | 同上 |
| 打包 player 的后处理 | **没有**。`Assets/Scenes/RailwayStation.unity` 里唯一 MonoBehaviour 是 `Assets/Scripts/PC/FreeFlyController.cs`；`DemoRuntime.cs:20-24` 只设 4 个全局（`_LMGlobal/_SkyTint/_MetalBoost/_LMSwap`） | `Assets/Scripts/PC/DemoRuntime.cs` |
| editor 的后处理+天空 | `ShowScene.Shot()` 自建 `ShowCam` 并渲 `ExAstrisPost`（bloom+ACES），**只在 editor 截图路径** | `ShowScene.cs:209-219`、`:1259-1310`、`:399-421` |
| 地面材质写入点（共享文件，只读） | `BluekFloor` 第一段 `:1056-1075`；`_Metallic=0.62`+`_Color` `:1298-1311`；`ApplyEnvDefaults(m)` `:1320`；**必须在其后**的第二段 `:1328-1344`（`_Glossiness 0.62/_EnvMip 1.8/_Spec 0.45/_SpecPower 64/_Mirror 0.5`）；金属分支 `:1254-1269`（`_Mirror 0.30`）；`ApplyEnvDefaults` 本体 `:1513-1548` | `Assets/Editor/BuildMapScene2.cs` |
| 地面几何 | 34 个 `MS_C01_RS_Station_Ground*` 节点，mesh 是 2.4×23 m 窄条拼接、**一个 mesh 多材质子网格**（如 Ground_004 = BluekFloor+Metal），楼层高度有 -69.1/-67.3/-65.4/-65.3/-62.5/-60.5 六档 | `tmp/rail_nodes2.json` + `/d/tools/test/objs` |

两个共享文件**本方案不需要改**（设计目标就是零共享文件改动），补丁说明见第六节，建议不实施。

### 二、关键证据：原版是 URP 里的 compute 屏幕空间平面反射

- 原包资产里有 `Assets/Data/URPData/UniversalRenderPipelineClusterAsset.asset`（+ `_Renderer`）——原版确实跑 URP。
- dump 出的 `ScreenSpacePlanarReflection : MonoBehaviour`（`UnityEngine.Rendering.Universal` 命名空间）只是个空壳（AssetRipper 无字段）。
- `out/assets/apk/assets/data/urpdata/ReflectionShader_-3171903654210952708.json` 是 **compute shader**，kernel 只有 `CSClear` + `CSMain`。
- 同目录还有 `ForwardPipelineAsset` / `ForwardPlusPipelineAsset` / `GRNClusterForwardRendererData` / `CharacterOutlineRenderFeature` 等自研 feature 资产。

→ 原版反光属**平面反射家族**（屏幕空间重建的平面反射），不是"任意法线 ray march SSR"。所以几何上该学的是平面反射；我们没法搬 URP feature（工程是内置前向 + 手写 CG），只能手写等价物。

### 三、关键证据：「白色反光条」其实是浅色铺装材质，不是倒影（会改验收口径）

对 `tmp/ref_emu/emu_ref.png`（1920×1080）做区域量测：

| 区域 | 框 (x0,y0,x1,y1) | 实测 RGB | lum | std |
|---|---|---|---|---|
| 站前浅色铺装 | 1300,620,1800,820 | (189.0,190.7,192.1) | 190.5 | **8.1** |
| 蓝砖近处 | 1300,880,1800,1040 | (47.6,73.8,108.4) | 70.7 | 16.9 |
| 蓝砖靠站房（有结构） | 900,560,1750,600 | (89.9,113.4,138.8) | 110.2 | **42.7** |
| 参考整幅地板区（canon 框） | 1150,900,1650,1030 | (45.8,72.6,109.2) | 69.5 | 11.9 |

- 那条宽白带 **std 只有 8.1、RGB 完全中性**，边线是硬的（与蓝砖是材质分界），地上的鸟**没有镜像**，站房的窗带/立柱在里面**没有任何结构**。→ 它是**近白色铺装材质**，不是镜面反射。
- 真正的镜面证据在**蓝砖靠站房的那一条**（`900,560,1750,600` 和 `1150,560,1650,660`）：std 42-51，放大 crop（`tmp/cmp/ref_floor_zoom.png`）能看到**反向的白色标识/字样、檐口白线、纵向亮条**——这才是"反射不到车站结构"要补的东西。
- 所以：平面反射做完，**A/B 均值不会大动**（结构只占地板带宽的一小条），要看 **std / 低频结构能量**；而那条白带属于材质/铺装问题（我们现在的同位置是浅蓝，`ab_final_1.png` 的浅色带量到 (163.9,164.6,160.4) 中性但偏暗），**要单独立项**，不能记在反射头上。

### 四、两条路线对比

| | ① 平面反射（镜像相机 + RT） | ② SSR（自写 legacy image effect） |
|---|---|---|
| 改动面 | 新增 `Assets/Scripts/PC/PlanarReflectionFloor.cs`、`Assets/Shaders/ExAstrisPlanarRefl.cginc`；改 `ExAstrisBakeryLit.shader` 的 `v2f`(:202-211)、`vert`(:213-225)、`_Mirror` 行(:442-450) | 新增 `Assets/Scripts/PC/ScreenSpaceReflection.cs`、`Assets/Shaders/ExAstrisSSR.shader`；同样改 shader 挂点；**还要把相机改成渲进 RT**（现在直出 backbuffer） |
| 动共享文件 | **不用**（见第六节） | 不用，但要动帧路径 |
| 运行时开销 | 场景多渲一遍到 RT：1440×607（16:9、1024 宽）时约 +40~60% GPU 帧时间（1528 节点全量提交，需实测）。CPU 侧只有一次 `Render()` 提交 | 全屏一次 pass，1080p×~32 步 ≈ 66M 次采样；中低端卡 5-10 ms。**不增加几何提交** |
| 与现有后处理冲突 | 无。player 本来没后处理，mirror camera 自渲自清，主相机出帧路径不变 | **最大风险**：现在 player 直出 backbuffer，没有 post 链；上 image effect 等于新建 color/depth RT + Blit，整帧 sRGB/曝光口径会变，直接破坏 `0.195→0.070` 那条整帧验收 |
| 与打包流程冲突 | 无（脚本落在 `Assets/Scripts/PC`（Assembly-CSharp），无新资源、无 keyword，不会多出 shader variant） | 中等：`OnRenderImage` 只在 Built-in 有效，且 `Graphics.Blit` 会吃 UI/裁剪语义，得重测 UI 与截图流程 |
| 显存 / 内存 | RT 1440×607 RGBA32 ≈ 3.5 MB + 深度 16-bit ≈ 1.7 MB；无额外托管内存 | color 1920×1080 RGBA32 8.3 MB + depth 8.3 MB + 若加 normal 再 8.3 MB，且要 `_CameraDepthTexture` 常开 |
| 反射完整性 | **完整**：画外/背后结构都有（镜像相机自己渲） | 只有屏幕内像素；地平线附近、画面外结构直接漏（原版用 color pyramid 补，我们照搬不了） |
| 可验证性 | 同一个 exe 用 `EXA_PLANAR=0/1` 跑两次即可 A/B（同机位、同机时、同光照），无需重打包 | 同左，但两次运行的整帧亮度基线可能已经不同，A/B 不干净 |
| 自创素材 | **无**（RT 是运行时临时目标，不落盘、不进包） | 无（同样只用运行时缓冲） |

### 五、推荐路线：平面反射，分 5 步

设计要点（三条，决定实现形状）：
1. `_ReflTex/_PlanarY/_PlanarGain` **声明成裸 uniform，不写进 `Properties`**。写进 Properties 会让每份 `.mat` 存一份默认值（黑/0）并盖掉全局，等于要重跑 `build_a` 重建 583 个材质；裸 uniform 则 `Shader.SetGlobal*` 直接生效，`build_a` 完全不用动。
2. 强度复用现成的 `_Mirror`：着色器里只把 `:442-450` 的 `env` 换成 `lerp(env, reflTex, planarW)`，其余不变。好处是 `EXA_FLOORMIRROR=0` 仍然一键回到现状，参数标定沿用已有的 0.5/0.30 经验值。
3. 反射**只加到水平面**：`planarW = saturate(2*nWS.y-1) * saturate(1-abs(posWS.y-_PlanarY)*6) * _PlanarGain`。地面 mesh 是多材质子网格、还有六档高度，必须按**像素**筛，不能按物体挂。平面高度取"相机脚下最近的 Ground renderer 的 `transform.position.y`"（节点原点贴走面；用 `bounds.max.y` 会被 Ground_004 那种含 1 m 立面的 mesh 抬高一米）。

**Step 0（0.5 d）冻结基线口径**
- 扩 `tmp/cmp/region_stats.py`：新增 `farfloor(900,560,1750,600)`、`farfloor_canon(1150,560,1650,660)`、`apron(1300,620,1800,820)` 三框，输出加 `std` / `p95` / 4×64 粗网格 std（低频结构能量，排除地砖缝这种高频噪声）。
- 先拍一张**起始机位 player 截图**与 `emu_ref.png` 对齐，冻结框；把 5 个框的参考数字写进下一节日志。
- 验收：脚本在 `ab_final_1.png` 上可复算（两次跑差 <0.1）；参考数字与上表一致。
- 画面：无变化（纯口径）。

**Step 1（1 d）着色器挂点，默认关闭**
- `v2f` 加 `float4 screenPos : TEXCOORD6`，vert 里 `ComputeScreenPos(UnityObjectToClipPos(...))`；新增裸 uniform + `refl = tex2Dlod(_ReflTex, float4(ruv,0,mip))`；`:442-450` 改 `col += lerp(env, refl, planarW)*fres*_Mirror*(0.35+0.65*lmLumM)`；`planarW=0` 时逐像素等于现在。
- 验收：`EXA_PLANAR` 未设（组件不启用）时，`build_a`+`pack_a` 出图与现有 `ab_final_1.png` 五框差 <0.5/255；shader 无编译警告；`EXA_FLOORMIRROR=0` 仍能全关。
- 画面：**应该和现在一模一样**。不一样就是挂点写错了。

**Step 2（1 d）运行时组件 + 镜像相机**
- `PlanarReflectionFloor.cs`：`[RuntimeInitializeOnLoadMethod(AfterSceneLoad)]` 找 `Camera.main`（null 要 Log，不要静默）→ 挂组件；`OnPreRender` 里：按相机脚下最近的 Ground renderer 定平面 → 反射相机 `transform = 主相机镜像`、`projectionMatrix = 主相机`（+ 斜裁剪近平面，把平面以下裁掉）→ `reflCam.targetTexture = RT`（默认 1024 宽，`EXA_PLANARRT` 可覆盖）→ `Shader.SetGlobalTexture("_ReflTex", rt)` + `_PlanarY` + `_PlanarGain=1` → 渲完把 `_PlanarGain` 设回 0（防递归）。`EXA_PLANAR=0` 直接不挂组件。
- 验收：同机位 A/B 可见结构倒影；`EXA_PLANARRT=512/2048` 可切；组件日志打印选中的平面 y 与 RT 尺寸；帧时间（脚本自记 ms）增幅 <60%。
- 画面：站前蓝砖上出现**站房白立面/蓝色窗带/顶棚立柱的竖向倒影**，在 y≈560-700 那条地板带里能数出 ≥3 条竖直亮带；近处地砖（y>880）几乎不变（掠射 Fresnel 本来就弱）；角色/鸟脚下没有倒影（第一人称下角色不可见）。

**Step 3（0.5 d）标定**
- 调 `_PlanarGain`、Fresnel 偏置、`mip`（≡地面粗糙度）、以及"平面反射开启时是否压掉原 `_Mirror` 的天空项"（现在是 lerp，重叠不会双计，但要确认掠射角不偏亮）。
- 验收：`farfloor`/`farfloor_canon` 两框 `std` 相对现状 **+8 以上**，`lum` 不超过参考 +10%；`ground`（canon 框）`lum` 不超过参考 +10%；`apron` 框只记录不设门槛（材质问题）。
- 画面：白带**不该**被反射"造"出来；蓝砖靠站房的暗部里出现原版那种淡淡的反向字样/白线。

**Step 4（0.5 d）多层与室内回归**
- 室内机位（地面 -60.5/-62.5）、桥面、楼梯各拍一张；确认平面自动选取不串层、倒影不错位、斜裁剪没把地板下方渲成黑洞。
- 验收：室内四角/桥面不出现"上层地板的倒影贴到下层"；`EXA_PLANEY` 覆盖可用。
- 画面：室内地面只反射室内结构，不出穿模条纹。

### 六、共享文件补丁说明（**建议不实施**，仅供主线程裁决）

- `Assets/Editor/BuildMapScene2.cs`：**不需要改**。`_ReflTex/_PlanarY/_PlanarGain` 是裸 uniform，不进材质；`_Mirror` 现有覆盖（`:1328-1344`、`:1254-1269`）继续当强度旋钮。若哪天要在 editor 截图里也看到反射，最小补丁是在 `ApplyEnvDefaults` 末尾（`:1547` 之后）加 1 行 `Shader.SetGlobalTexture("_ReflTex", null);` 并把 `_PlanarGain` 置 0 —— 但这会让 editor 与 player 两条路径再次分叉（HANDOVER 5.1 的坑），**不建议**。
- `Assets/Editor/ShowScene.cs`：**不需要改**。若强求 editor 验证，需在 `:219` 相机创建后挂 `PlanarReflectionFloor`，并在 `Shot()` 的 `cam.Render()` 前手动调一次 `RenderFor(cam)`（6-8 行）。风险同上：editor 出图带反射、player 不带（或反之），历史上前两次踩的就是这类分叉。**建议：验证只在打包 player 做**，和 HANDOVER §9 一致。

### 七、素材来源审计（按新硬规矩「不许自创素材」）

| 现有东西 | 来源 | 脚本 |
|---|---|---|
| `Assets/Sky/sky_pano.png`（4096×2048 天空盒） | **原包数据派生**：取 4 张原版烘焙户外反射探针（01/04/05/06）的立方体，拼等距柱状图，`gain 0.83/0.85/0.82` | `work/cubemap_export.py` → `work/sky_pano.py` |
| 场景里 28 个 ReflectionProbe | **运行时 Realtime**（`mode=Realtime`、`NoTimeSlicing`），不是烘焙资产 | `Assets/Editor/BuildMapScene2.cs:883-892` |
| 崖壁 `MS_Rock_HLOD_*` | **原包资产**：原 `p_rock_hlod_*.prefab.ab` 里已合并的岩体（顶点即世界坐标）+ 原 `_BaseColorTex/_RMGITexture` | `work/cliff_import.py`；调色 `work/cliff_tune.py`、`work/cliff_recolor.py`（后者把 `T_Rock_HLOD_*_D.png` 的绿色岛屿往自身亮度混 35%，属**派生编辑**，按新规矩是否算"改原素材"请主线程裁定） |
| 本方案的平面反射 | **不需要任何新素材**：RT 是每帧临时 `RenderTexture`（不落盘、不进包、不建 `.asset`），内容就是原场景自己渲出来的 | — |

红线（写进日志，防后来人踩）：**禁止把 mirror RT 的内容烘成 cubemap/贴图/天空**，那就是新素材；也禁止拿 RT 当反射探针源`bake`。

### 八、风险（含自创素材）

1. **自创素材红线**：路线①②本身都不造素材；唯一的口子是"事后把反射烘成贴图省性能"，明确禁止。
2. **GPU 翻倍**：场景 1528 节点全量渲两遍，且现有 28 个 Realtime 探针已经占着 GPU（`BuildMapScene2.cs:883-892`，`NoTimeSlicing` 意味着每帧真渲）。两者叠加可能掉一半帧率 → RT 默认 1024 宽，`EXA_PLANARRT=512` 兜底，先量 ms 再谈观感。
3. **平面高度选错**（六档地面 + mesh 带 1 m 立面）：倒影整块错位/穿模。用"最近 Ground renderer 的 `transform.position.y`"+ `EXA_PLANEY` 覆盖，别用 `bounds`。
4. **斜裁剪写错**：近平面投影矩阵搞错会把地板下方几何渲进 RT（画面出现黑色/闪烁块），或把地板自己也渲进去（自反射）。
5. **shader 是手写单文件 553 行**：新增采样不引入 keyword / `multi_compile`，避免 variant 爆炸和打包剥离问题（现有 9 个 pin 材质在 `Assets/Resources/Shaders/`）。
6. **player 无 `Camera.main`**（相机没打 MainCamera tag）→ 组件必须 Log 而不是静默失效，否则会像 `_LMGlobal=0` 那样"只在打包后黑掉"。
7. **`farfloor` 框跨了材质边界**（蓝砖/浅色铺装/金属压条），量测要按框内 `std` 看趋势，不能拿均值当唯一判据。

### 九、我没能确认的

- 原版 SSPR 的参数（分辨率、模糊级数、是否叠 SSR 补洞）：`ReflectionShader` 只有 `CSClear/CSMain` 两个 kernel，settings 资产没 dump 出可读字段，只能定性。
- 参考图里那条近白铺装的**归属材质**：地面节点表里没有近白色地面材质（只有 `BluekFloor/BlackFloor/Metal/ExteriorWall_002_0x/Road/T4M`），它可能是 `M_C01_ExteriorWall_002_06`（31 处用在 Ground 网格上），**未确认**；本条只报告不猜。
- 帧率/显存实测数字：本机一次只允许一个 Unity 进程，本次只做只读调研，没跑 player，所有开销都是量级估计。

**给别人留的坑**：
- 别把参考图那条白带当反射目标：它是铺装材质（std 8.1、RGB 中性、硬边界），反射补的是蓝砖上那条淡淡的结构倒影。混在一起做验收会得出"反射没用"的错结论。
- 别把 `_ReflTex` 写进 shader `Properties`：会让 1122 个 `.mat` 全部带上黑色默认值，必须重跑 `build_a`，还会盖掉 `Shader.SetGlobal*`。
- 别用 `bounds.max.y` 定平面（Ground_004 那种 mesh 含 1 m 立面，会把平面抬高一米）。
- editor 截图路径**不会**自动带平面反射（`ShowScene` 自建 ShowCam），任何"editor 里看不到/看得到"的结论都不作数，只认打包 player。

**下一步**：主线程裁决 Route ① 后，按 Step 0 → Step 4 派单；Step 0/1 可以先做（都不出图、不改共享文件），Step 2 需要一次 `build_a`+`pack_a` 拿基线帧时间。

## 2026-12-05 20:05  player 接上 ExAstrisPost 同源后处理链，exe 自带 bloom+ACES；验收口径改为只认 exe 实拍

**要解决的问题**：打包 exe 里没有后处理链，而 editor 的 `ShowScene.Shot()` 会渲 `ExAstrisPost`（bloom + ACES），`work/post_grade.py` 又把同一条链套在离线图上——三条链的图不能互比，所以"整帧 0.195→0.070""地面亮度 126.2"这些旧数字全部作废。本轮把 exe 接上同一条链，并把口径钉成"只认 exe 实拍"。

### 一、接法（选了候选 (a) OnRenderImage，没碰任何共享文件）

新增 `Assets/Scripts/PC/ExAstrisPostEffect.cs`（**这是代码，不是素材**；不新增任何贴图/材质资产）：

- `ExAstrisPostEffect : MonoBehaviour`，`OnRenderImage` 里按 `ShowScene.Shot()` 的 blit 顺序原样复刻：临时 RT `src.width/4 x src.height/4, 0, DefaultHDR, Linear` 两张 → `Blit(src, bright, mat, 0)` → `Blit(bright, blur, mat, 1)` → `Blit(blur, bright, mat, 2)` → `SetTexture("_BloomTex", bright)` + 7 个 float → `Blit(src, dst, mat, 3)`。ACES 拟合、五点模糊核（0.227/0.316/0.070 打在 ±1.4/±3.3 texel）、`pow2.2 → exposure → ACES → pow(1/2.2) → saturation → lift/higain → shadows → topcomp` 全在 shader 里，运行时只是**调参**，没有重写数学。
- 材质来源：`Resources.Load<Material>("Shaders/pin_ExAstris_Post")`，拿不到才回落 `Shader.Find("ExAstris/Post")`。`Assets/Resources/Shaders/pin_ExAstris_*.mat` 是 `PinShaders.cs` 早就做好、`BuildPlayer` 里 `Assets/Resources` 分组（4.0KB n=9）确认进包的，所以**不踩 `Shader.Find` 被剥离的坑**，也没有为后处理新做材质（pin Post 材质就是原包 shader 的容器）。
- 挂载：`[RuntimeInitializeOnLoadMethod(AfterSceneLoad)]` → `Camera.main`，兜底 `FindObjectOfType<Camera>()`；取不到就 `Debug.LogError("[POST] no camera found; post chain NOT attached")`（不静默，防 `_LMGlobal=0` 那种"只在打包后坏、没有任何日志"的复现）。
- 参数**全部可环境变量覆盖、默认值 = `Shot()` 里的 EnvFloat 默认值**：`EXA_BLOOM=0.55`、`EXA_BLOOMTHR=0.85`、`EXA_EXPOSURE=0.55`、`EXA_LIFT=0.0`、`EXA_HIGAIN=0.86`、`EXA_SAT=1.2`、`EXA_SHADOWS=0`、`EXA_TOPCOMP=0`。
- 回退开关 `EXA_POST=0`：**不挂组件**，回到接前出帧（实测逐像素差 ≤10、meandiff 0.013、>2 的像素 0.001%，见下）。这是唯一能拿到 pre-post 帧的口子，别拿来做别的。
- 另加 `EXA_PLAYERCAM="x,y,z,yaw,pitch"`（运行时，**诊断用**，与 `BuildMapScene2.cs:391-407` 的 build 期同名同约定、同 yaw/pitch 语义）：打包起始机位在广场，室内地板只能靠它拍；不设时一行都不执行。刻意**没有**去跑 `build_a` 改共享场景文件。
- 首帧还会打一行 `[POST] cam pos=.. rot=.. fov=.. near=.. far=.. aspect=.. pixelRect=.. screen=.. dpi=.. parent=..`，用来以后查"同机位"到底同不同（本轮就是靠它拿到硬数据的）。

`Assets/Editor/BuildMapScene2.cs`、`Assets/Editor/ShowScene.cs` **一行都没改**（补丁建议见第五节）。

### 二、命令（照抄可用）

```powershell
# 打包（会自动 taskkill ExAstrisStation / Unity）。post3 = 只加后处理链；post4 = 再多一行
# [POST] cam 诊断，出图与 post3 逐像素相同（maxdiff 0），引用基线请用 post4
powershell -NoProfile -ExecutionPolicy Bypass -File D:\Desktop\ExAstris\tmp\cmp\pack_a.ps1 -Tag post4
# exe 实拍（薄包装 b_play_env.ps1：设 env 后转调 play_w2.ps1；-File 调用，不塞 -Command）
powershell -NoProfile -ExecutionPolicy Bypass -File D:\Desktop\ExAstris\tmp\cmp\b_play_env.ps1 -Tag p3on  -EnvSpec "EXA_POST=1"
powershell -NoProfile -ExecutionPolicy Bypass -File D:\Desktop\ExAstris\tmp\cmp\b_play_env.ps1 -Tag p3off -EnvSpec "EXA_POST=0"
powershell -NoProfile -ExecutionPolicy Bypass -File D:\Desktop\ExAstris\tmp\cmp\b_play_env.ps1 -Tag ind_on  -EnvSpec "EXA_POST=1;EXA_PLAYERCAM=-1100,-58.5,52,165,30"
powershell -NoProfile -ExecutionPolicy Bypass -File D:\Desktop\ExAstris\tmp\cmp\b_play_env.ps1 -Tag ind_off -EnvSpec "EXA_POST=0;EXA_PLAYERCAM=-1100,-58.5,52,165,30"
# 统计（只认 player_*；editor 图默认告警）
python tmp\cmp\region_stats.py tmp\cmp\player_p3on.png
python tmp\cmp\region_stats.py tmp\cmp\player_p3off.png tmp\cmp\player_p3on.png --diff
# 离线核账（把 shader 数学在 numpy 里重算一遍，验证运行时链条没走样）
python tmp\cmp\b_post_sim.py tmp\cmp\player_post0.png tmp\cmp\sim_default.png 0.55 0.55 0.0 0.86 1.2 0.0 0.0
```

### 三、数字（同一个 exe 进程机位 `-1138.6,-55,143,180,30`，1706x1044 PrintWindow 截图，含 ~45px 标题栏；全部 `norm_shot.py` 去过 gAMA/sRGB）

**表 1 接前 / 接后（同一构建 `post3`，只切 `EXA_POST`）**

| | 整帧 mean | std | p25 | p50 | p95 | grid4x64_std |
|---|---|---|---|---|---|---|
| 接前 `player_p3off.png` | 125.7 | 68.9 | 75.7 | 126.8 | 243.0 | 48.2 |
| 接后 `player_p3on.png`（默认参） | 94.1 | 61.6 | 43.8 | 94.8 | 189.6 | 39.8 |
| 接后 `player_post2.png`（调参组） | 98.4 | 46.7 | 63.3 | 90.7 | 182.0 | 26.3 |
| 原版参照（×255，HANDOVER） | 110 | — | 76 | 110 | 189 | — |

| 区域 | 接前 lum / std / R−B | 接后 lum / std / R−B | 调参组 |
|---|---|---|---|
| ground `(1000,900,1600,1000)` | 142.9 / 7.2 / −81.0 | 109.5 / 6.4 / −88.7 | 100.9 / 4.5 / −104.1 |
| wall `(700,500,860,620)` | 178.1 / 55.4 / −32.7 | 136.7 / 42.3 / −23.9 | 124.6 / 27.8 / −41.0 |
| pillar `(880,780,950,980)` | 161.5 / 5.7 / −89.8 | 125.4 / 4.6 / −88.1 | 112.7 / 3.6 / −117.6 |

- 后处理把整帧压掉 31.5 个亮度级（−25%），p95 从 243（过曝）落到 189.6，跟原版参照的 p95 **189** 完全对上；p75 141.2 vs 参照 138 也对上。**p25 43.8 vs 参照 76 偏暗**，这是默认 `_Lift=0/_HighScale=0.86` 的直出结果，调参组（`EXA_LIFT=0.11 EXA_SHADOWS=0.10 EXA_EXPOSURE=0.27`）能抬到 63.3 但仍然不到 76，且 p95 掉到 182。
- 出图：`tmp/cmp/player_p3off.png`（接前，青绿色过曝）/ `player_p3on.png`（接后）/ `player_post2.png`（调参组）/ `player_ind_off.png` / `player_ind_on.png`（室内）。

**表 2 链条自证：把 shader 数学离线重算一遍，再去比实拍**

| | 三框 dlum | 三框 dstd | 整帧 p50 | 整帧 p95 |
|---|---|---|---|---|
| `sim_default` vs `player_post1` | ≤ 0.1 | 0.0 | +0.1 | +10.6 |
| `sim_tuned` vs `player_post2` | ≤ 0.1 | ≤ 0.1 | 0.0 | +18.0 |

→ **运行时链条与 shader 数学逐框一致到 0.1/255**，剩下的差全在 bloom 那一项（我这边 1/4 降采样用 PIL bilinear 近似 GPU 双线性，亮部 glow 偏弱，所以 p95 偏低 10~18）。这条表的作用是证明"exe 里跑的确实是 `ExAstris/Post` 的 4 个 pass，而不是像原来那样什么都没跑"。

**表 3 editor 同机位（`ShowScene` + `EXA_CAMS="-1138.6,-55,143,180,30"`，1920x1080）**

| | mean | p25 | p50 | p95 |
|---|---|---|---|---|
| `ab_ed_def_1.png`（正常模式：132 盏灯 + pano 天空 + 雾 + 后处理） | 106.7 | 69.7 | 102.2 | 208.7 |
| `it_ed_pl_1.png`（`EXA_PLAYERLIKE=1`：无编辑期灯光/天空/后处理） | 95.7 | 71.0 | 88.9 | 191.9 |
| exe 接后 | 94.1 | 43.8 | 94.8 | 189.6 |

两次 editor 出图的相机四元数都是 `(0.000000, 0.965926, -0.258819, 0.000000)`，fov 55，与 player 的 yaw180/pitch30 同一个朝向。**"同机位"这一条现在有硬数据可查了**（`pack post4` 起 `[POST]` 会打一行相机取定）：

```
[POST] cam pos=(-1138.600, -55.000, 143.000) rot=(30.0, 180.0, 0.0) fov=55.000 near=0.300
       far=5000.0 aspect=1.7778 pixelRect=1920x1080@0,0 screen=1920x1080 dpi=144.0 parent=none
```

即 player 的 position / rotation / fov / near / far / aspect **逐项等于** editor 那边打印的同一 pose 与 fov=55。**但两张图叠不上**：

| 配对（高通滤过后做相关，滤掉色调/曝光的影响，只比结构） | 高通 NCC |
|---|---|
| editor 内部两张（`ab_ed_def_1` vs `it_ed_pl_1`，同 pose 两种模式） | 0.88 |
| player 内部两张（`ab` 无后处理 vs 有后处理） | 0.99 |
| editor vs player（同 pose，中心裁切 / 整体缩放两种模型都试了） | **≈ 0.00** |

→ 取景确实不同（目视 player 里列车明显更大，约 1.4~1.5×），但**"1.47×"这个数字本轮没能证实**：`b_scale.py` 的最佳缩放在 0.93；`b_xcorr.py` 的峰值位置跳到图像外（`shift` 超过图像尺寸，属于循环相关的折返假峰），**两个脚本都不可信，别引用它们的数字**。结论只能保守写成：**同 pose 同 fov 下两条渲染路径的几何对不上，成因未定位**（候选：`cam.targetTexture` 绑 RT 与渲到屏幕的投影差异；editor 的 sky-dome/灯图覆盖步骤动了某个 transform；PrintWindow 抓到的是 1706x1044 客户区、而 exe 实际渲 1920x1080）。**在定位之前，连"同一区域框覆盖同一块表面"都保证不了**，所以本轮只做"整帧分布 + 各框自身 trend"，不做跨路径的同框对比。

**室内色温回归**（机位 `-1100,-58.5,52,165,30`，地面框 `(1050,250,1600,700)`）：

| | RGB | lum | R−B | p95 |
|---|---|---|---|---|
| exe 接前 | (111.3, 120.8, 128.0) | 119.3 | **−16.7** | 147.2 |
| exe 接后 | ( 80.2,  91.1,  98.9) |  89.3 | **−18.8** | 115.0 |
| DEVLOG 19:00 记的编辑域"接前" | (110.3, 119.9, 127.2) | — | **−16.9** | — |
| DEVLOG 19:00 记的窄标记集"接后" | (119.4, 105.8,  89.8) | — | **+29.6** | — |

→ 两点：(1) exe 接前与编辑域记录的接前值**三个通道差 ≤1.0**，说明该室内机位两条路径的材质/光照本来就对得上，历史数字可复现；(2) 当前出货构建里室内是**冷色**（−16.7，不是窄标记集那版的 +29.6），也就是 19:00 那个暖色改动没有成为默认（或只走了 `EXA_INDOORMK` 临时覆盖）。后处理不改色相方向：只有饱和 1.2 把色度放大了（−16.7 → −18.8），中性区仍中性（`inddark` R−B +0.5 → −0.5）。**室内色温的"暖不暖"是材质域的事，本轮只证明后处理没破坏它。**

### 四、结论

1. **exe 现在有后处理链了，且与 `ShowScene.Shot()` 同源同参**：同一个 shader 资产（`Assets/Shaders/ExAstrisPost.shader` → `Assembly-CSharp` 里的 `ExAstris/Post`）、同一 blit 顺序/RT 格式/参数名/参数默认值。唯一"不同源"的部分是 bloom 的 1/4 降采样由 GPU 双线性承担（本来就是同一条链，只是我在 numpy 里近似过）。
2. **接前/接后可比**：同一构建只切 `EXA_POST`，`EXA_POST=0` 与 `EXA_POST=1` 分别复现 `player_post0.png` / `player_post1.png` 到 maxdiff≤11、meandiff≤0.015（两次独立启动），说明开关和链条都是确定的，A/B 有效。
3. **editor 与 player 现在"同链"，但仍不能逐像素比**：残余差 −12.6 mean / −7.4 p50（editor 更亮）来自编辑域独有的 132 盏渲染期灯 + pano 天空 + 指数平方雾 + 灯图 rect 覆盖；**另外两条路径在同一 pose/fov 下几何就对不上（高通 NCC ≈ 0）**，这条是本轮新发现、尚未定位。**区域均值可比、逐像素不可比**这条口径没变，而且现在连"同一框覆盖同一表面"都存疑（见第三节）。
4. **口径已改成只认 exe 实拍**：`region_stats.py` 对非 `player_*` 文件默认打印 `WARNING ... editor frames are diagnostic only`；框级和整帧都加了 std / p05-p95 / 4×64 粗网格 std + span（平面反射验收要看的 std 口径齐了）。
5. **没验证到的**：①"exe 里没有 pano 天空/雾/环境色"只有静态证据（见第五节），没有视觉确认，本轮机位也看不到天空；②同 pose 同 fov 下 editor/player 几何对不上的成因没定位（HANDOVER 里"1.47×"这个数本轮既没证实也没否证）；③MSAA：`allowMSAA` 在、质量档 `antiAliasing=2`，但 HDR RT + 图像后处理这条路上 MSAA 大概率没生效（**未做像素级验证**，锯齿差异没量化）；④帧率：没测（本轮禁止并行跑两个 Unity，也没开 profiler）。

### 五、共享文件补丁说明（**我没动，交主线程**）

`Assets/Editor/BuildMapScene2.cs`（唯一的真问题：player 里没有天空/雾/环境色）：

- 现状：`:89 ApplySkyAndFog()` 在 `:108 EditorSceneManager.NewScene(...)` **之前**跑，`NewScene` 会把 RenderSettings 冲掉；`:424 RenderSettings.ambientLight=...` 在 `AmbientMode.Skybox` 下不生效；`:427 SaveScene` 落盘的 `RailwayStation.unity` 里就是 `m_Fog: 0` + 内置 Default-Skybox（`guid 0000...f000...`）。所以打包版没有 pano 天空、没有雾、环境色走内置天空盒的 SH。
- 补丁：把 `:89` 的 `ApplySkyAndFog();` **整体移到 `:424` 之后、`:427 EditorSceneManager.SaveScene(...)` 之前**（一行位置变更，方法体不动）。`:803 RenderSettings.skybox = m` 里的 `new Material` 会被场景序列化（场景里已有 1305 个内嵌 `Material:` 块就是证据），所以不需要额外做成 `.asset`。
- 预期效果：player 拥有与 editor 渲染期一致的 pano 天空 + `ExponentialSquared 0.0009` 雾 + Trilight 环境色，户外帧整体变亮/变灰蓝，与 editor 的残余差从 −12.6 收窄；顺带让"天空 pano 回归"在 player 里真正可测。
- 风险：**会改所有户外画面**（含已经冻结过的观感），必须单独做一次 A/B，并给 `EXA_SKYOFF=1` 之类的开关兜底；改了之后本轮的表 1 基线全部要重拍。
- `Assets/Editor/ShowScene.cs`：**不需要改**（它已经在渲染期自己调 `ApplySkyAndFog()` 那一套）。

### 六、给别人留的坑

- **`Shader.Find` 会剥离**：链条靠 `Assets/Resources/Shaders/pin_ExAstris_Post.mat` 活着。谁把 `Assets/Resources` 分组删了/改了 pin 列表，exe 就会静默回到接前观感——`[POST] chain active` 那行日志是唯一判据。
- **别用 `MaterialPropertyBlock` 或运行期 `SetFloat` 存默认值**：不进包。我的默认值写在 C# 常量里，env 只做覆盖。
- **`OnRenderImage` 是内置管线的东西**；哪天切 URP/SRP 这条链整个失效（不会报错，就是不跑）。
- **MSAA**：`allowMSAA` 在，但 OnRenderImage 的 HDR blit 大概率把 MSAA 解掉了（未做像素级验证）。要保画质得自己 `RenderTexture.antiAliasing`，本轮没做。
- **`farfloor` / `farfloor_canon` / `apron` / `farwall` 这四个框是按 `emu_ref.png`（editor 取景）对齐的**，直接套到 1706 宽玩家截图上是错位的：实测 `farwall` 落在近乎全黑的暗部（lum 15.2），`farfloor` p50 只有 10.1。**平面反射 Step 0 的"冻结框"必须等两条渲染路径的几何对齐问题定位完再做**，现在冻了就是冻错。
- **`EXA_POST=0` 是稀缺资源**：它是唯一能拿 pre-post 帧的口子（对比 bloom/ACES 前后的差别、验证离线 `post_grade.py` 是否等于运行时链条都靠它）。别把它改成"部分关闭"。
- **截图含 ~45px 白色标题栏**（PrintWindow 含非客户区），整帧统计会被抬高约 4%：`region_stats.py --crop-top 45` 可以去掉，但**用它之前和后都别再混用**同一批数字；接前/接后的对比只要两边一致就仍然有效。
- **`norm_shot.py` 要两个参数**（`norm_shot.py <in.png> <out.png>`，不是就地改写），且 `play_w2.ps1` **不会**自动调它——本轮忘了跑，补跑后逐像素 maxdiff 0（PIL 读 PNG 本来就不吃 gAMA/sRGB chunk），所以数字没变；但按硬规矩还是留了 `tmp/cmp/n_player_*.png` 这批去 chunk 的副本，后续引用请指向 `n_` 版本。
- **对齐脚本别乱信**：`b_align.py`（归一化写错，NCC 可 >1）、`b_scale.py`（最佳缩放 0.93 与目视矛盾）、`b_xcorr.py`（FFT 峰值落在图像外，循环相关折返假峰）**三个都不可信**，留在 `tmp/cmp/` 只是为了让下一个人知道这条路走过、是怎么错的。可靠的是"两张 editor 图互比 0.88 / 两张 player 图互比 0.99 / editor vs player ≈ 0.00"这组高通 NCC 对照。

### 七、下一步（建议顺序）

1. 主线程裁决天空/雾/环境补丁（第五节），它是"editor 与 player 可比"的最后一块，也是平面反射验收的前提。
2. **定位两条渲染路径的几何对齐问题**（比 1.47× 更准确的说法）：最小实验是写个一次性 editor 脚本，在已知世界坐标放一个纯色方块/十字，`shot_a`/`shot_b` 与 exe 各拍一张，看它在图里的像素位置差——比继续拿整帧做图像配准可靠得多。别再靠目视比大小。
3. 后处理参数定档：默认组 p95/p75 与参照吻合但 p25 偏暗，调参组相反。**建议出货用默认组**（同源同参原则，且 ACES 直出更接近原版高光），调参组只作为 `EXA_*` 诊断档留着。
4. 平面反射 Step 0 在我这份 `region_stats.py` 上重冻结框（等第 2 项），**并且所有 std 门槛（Step 3 的"std +8 以上"）必须在"接后帧"上重标**——后处理本身就会压 std（本例 ground 7.2→6.4、整帧 68.9→61.6），拿接前帧标出来的 +8 阈值，接后永远达不到。
5. **本轮出货构建 = `post4`**（含 `[POST] cam ...` 诊断行）；`player_post4.png` 与 `n_player_p3on.png` 逐像素 maxdiff 0，说明那行日志不影响出图。引用基线请用 `post4`。


---

## 2026-12-05 20:45  天空/雾/探针在 player 里落地（部分）+ 三方 A/B + editor↔player 几何对位已定位并定量

**做了什么**

1. 两个实验构建（都带 `EXA_DEBUGCUBE=1`，供阶段 2 用；主线程的三处 `BuildMapScene2.cs` 改动我只读没动）：
   - `build A` = `EXA_SKYFOG=1 EXA_PROBES=1 EXA_DEBUGCUBE=1` → `pack A`（28 探针）
   - `build B` = `EXA_SKYFOG=1 EXA_PROBES=0 EXA_DEBUGCUBE=1` → `pack B`（无探针）
   - 收尾 `build A2` = `SKYFOG=1 PROBES=1 DEBUGCUBE=0` → `pack A2`（**不带洋红块，留在 `Build/ExAstrisStation.exe` 的是这一版**）
   - 命令：`powershell -NoProfile -ExecutionPolicy Bypass -File tmp\cmp\build_a.ps1 -Tag A` / `pack_a.ps1 -Tag A`（环境变量在调用 shell 里 `$env:EXA_*=...`，脚本会继承）。三次 build 全部 `build_exit=0`（11~19 s，`[BUILD] result=Succeeded errors=0 warnings=0`），pack `bytes` = 465244020 / 465233428 / 465239364。
2. 给自己文件 `Assets/Scripts/PC/ExAstrisPostEffect.cs` 加了三样**只读诊断**（不改画面）：
   - `EXA_FTLOG=1`：每 60 帧打 `[POST] ft frames=60 avg=..ms fps=.. screen=WxH src=WxH vsync=N`；`EXA_VSYNC=0` 解 vsync。
   - `EXA_SHOT=<绝对路径>` + `EXA_SHOTAT=<秒>`（默认 16）：**按时间**抓帧（`Time.unscaledTime >= next`，首次之后每 2 s 一张），走 `RenderTexture.GetTemporary(src.w, src.h, 0, ARGB32, Linear)` → `SavePng`。这是本轮唯一能拿到**渲染原始分辨率**的口子（PrintWindow 拿不到，见下）。
   - `LogFrame("early")`：第 1~3 帧打 screen/aspect/pixelRect/currentResolution。
3. 新增工具（全部在我域 `tmp/cmp/`）：`b_play_env.ps1`（设 env 后转调 `play_w2.ps1`）、`b_shot_ed.ps1`（editor 取图，`-Chunk/-PlayerLike/-W/-H` 可控，后处理默认值 = 上一轮 `ab_ed_def_1.png` 那套）、`b_cube_bbox.py`（洋红块像素包围盒）、`b_capture_map.py`（抓图 vs 原生帧的位移/缩放实测）、`b_ed_pl_align.py`（editor↔player 按 fov 归一化后比对）。`region_stats.py` 增 `--set sky/ind`（`SET_SKY` 5 框、`SET_IND` 2 框），旧 `base/refl` 未动。
4. 新机位 `P_sky = "-1138.6,-55,143,180,-3"`（广场原位回头看天，**终于能看到天空**）、`P_orig = "-1138.6,-55,143,180,30"`（历史机位，接上整数）、`P_ind = "-1100,-58.5,52,165,30"`（室内色温）。

**证据**

（a）落盘场景静态核对（`Assets/Scenes/RailwayStation.unity`）：

| 项 | 接前（post4 场景） | A | B |
|---|---|---|---|
| `m_Fog` / `m_FogMode` / `m_FogDensity` | `0` / 3 / 0.01 | **`1`** / 3 / **0.0009** | 1 / 3 / 0.0009 |
| `m_FogColor` | (0.5,0.5,0.5) | (0.66,0.71,0.76) | 同 A |
| `m_AmbientMode` | 0（Skybox） | **1（Trilight）** sky(0.42,0.47,0.55)/equator(0.30,0.32,0.34)/ground(0.16,0.16,0.15) | 同 A |
| `m_SkyboxMaterial` | `10304`（内置 Default） | **`1679775110`（内嵌 pano）** | 同 A |
| `Light:` 块 | 0 | **133（4 盏 directional + 129 盏 point）** | 同 A |
| `ReflectionProbe:` 块 | 0 | **28** | **0** |
| `DebugCube` | — | 1 @ (-1088.019,-63.980,101.959) | 同 A |

构建日志：`[RT2] skybox=pano Assets/Sky/sky_pano.png` / `[RT2] lights=132` / `[RT2] probes=28`（B 无此行）/ `[RT2] debug cube at (-1088.019, -63.980, 101.959)`。

（b）**player 里到底有哪几样（关键，别照抄"三样都有了"）**：天空 = **真的有了**，图和数都对得上（下面 `sky` 框 R−B 从 −75.7 抬到 −2.6、云可见）。但雾和环境色**没有真正作用到站体几何上**：
- `ExAstrisBakeryLit.shader:61-62` 把 `_ExaFogDensity=0.00028` / `_ExaFogColor=(0.72,0.79,0.88)` 声明成**材质属性**，雾在 `:455-459` 手算（`f = 1-exp(-(d*density)^2)`，指数平方形状），**没有 `multi_compile_fog`**；`grep multi_compile_fog|unity_FogColor|ShadeSH9|UNITY_LIGHTMODEL|unity_AmbientSky` 在 `ExAstrisBakeryLit.shader` 里只命中 `_ExaFog*` 自己。→ **`RenderSettings.fog`（ExpSquared 0.0009）对站体是空转的**，且 Trilight 环境色也不进这些材质（`env` 走 `_EnvPano`/`_SkyTint`，不是 SH）。
- 玩家侧 `Assets/Scripts/PC/DemoRuntime.cs` 只设 `_LMGlobal/_SkyTint/_MetalBoost/_LMSwap`，`_ExaFog*` 靠材质自带的 0.00028（`Assets/GenMats/*.mat` 共 170 个都有），也就是**看得见的那层远景雾在接前就存在**，这轮没变。
- 所以本轮"player 变了"的实际来源 = **pano 天空盒 + 133 盏被落盘的灯**（不是 RenderSettings.fog/ambient）。要让 `RenderSettings.fog` 真生效，只能给 shader 加 `multi_compile_fog` 或把 0.0009 灌进 `_ExaFogDensity` 全局——两条都属材质域下一步，本轮没做（不擅自改 shader 语义）。

（c）三方数字（全部 `norm_shot.py` 去过 chunk 的 `n_player_*.png`，post on 默认组）。**注意：这批量到的都是 PrintWindow 抓图，是"2560x1566 渲染的左上角 1:1 裁切"，不是整帧**（见第四节），三方之间同裁切、可比，但不能拿去和 editor 框对框：

`P_sky`（整帧 + 5 框；base / A / B）

| 量 | base | A | B |
|---|---|---|---|
| FRAME mean / std | 85.3 / 47.8 | 91.8 / 53.9 | 91.8 / 54.0 |
| FRAME p25 / p50 / p95 | 51.3 / 71.1 / 149.0 | 51.3 / 71.1 / 167.1 | 51.3 / 71.1 / 168.1 |
| FRAME grid4x64_std | 33.2 | 42.6 | 42.5 |
| `sky` lum / R−B / std | 124.7 / −75.7 / 7.0 | **152.5 / −2.6 / 5.7** | 152.5 / −2.6 / 5.7 |
| `cliff_far` lum / R−B | 135.9 / −55.4 | 142.5 / −13.3 | 142.5 / −13.3 |
| `cliff_near` lum | 59.5 | 60.3 | 60.3 |
| `station` lum | 72.6 | 72.6 | 72.6 |
| `deck` lum | 49.0 | 48.9 | 49.2 |

`P_orig`（同历史机位，post on）

| 量 | base(`p3on`) | A | B |
|---|---|---|---|
| FRAME mean / std | 94.1 / 61.6 | 91.6 / 61.1 | 96.0 / 62.6 |
| FRAME p25 / p50 / p95 | 43.8 / 94.8 / 189.6 | 43.8 / 86.1 / 180.7 | 43.8 / 99.8 / 189.8 |
| `ground` lum / R−B | 109.5 / −88.7 | 103.7 / −73.7 | **115.7 / −64.0** |
| `pillar` lum / R−B | 125.4 / −88.1 | 122.8 / −70.7 | **130.7 / −61.7** |
| `wall` lum / R−B / std | 136.7 / −23.9 / 42.3 | 136.7 / −23.9 / 42.3 | 136.7 / −23.9 / 42.3 |

`P_ind`（室内，post on）

| 量 | base(`ind_on`) | A | B |
|---|---|---|---|
| FRAME mean / std / p95 | 75.5 / 50.7 / 123.0 | 75.4 / 50.6 / 120.7 | 75.5 / 50.7 / 123.1 |
| `ifloor` RGB / lum / R−B | (80.2,91.1,98.9) / 89.3 / −18.8 | (80.0,90.9,98.7) / 89.1 / −18.7 | (80.2,91.1,98.9) / 89.3 / −18.7 |

`EXA_POST=0`（`P_orig`，验证开关与"接前"参考）：base 125.7 → A2 123.0；`ground` −6.4 lum / +16.9 R−B、`pillar` −3.6 / +21.6、`wall` 0.0。与 post on 的同框差（−5.8/+15.0、−2.6/+17.4）一致 → **后处理链和 `EXA_POST` 开关没坏**。

出图：`tmp/cmp/n_player_base_sky1.png`（接前天空：内置蓝色渐变）/ `n_player_A_sky.png`（pano 云）/ `n_player_B_cube.png`（默认机位，洋红块 + 天空）/ `n_player_A_orig.png` / `n_player_A_ind.png` / `n_player_B_*.png` / `native_A_sky.png`(2560x1566) / `native_B_cube.png`(2560x1566)。

（d）**探针代价（28 个 Realtime / `NoTimeSlicing`）**：`EXA_FTLOG=1 EXA_VSYNC=0`，2560x1566，各 3 组 60 帧块：
- A：median **2.185 ms**（458 fps），mean 2.378；B：median **1.750 ms**（571 fps），mean 1.923 → 探针 **+0.44 ms/帧（+25% 帧时间，−113 fps）**；首块（着色器预热）46.28 vs 45.09 ms，即**启动一次性代价≈0**。60 fps 预算下占 2.6%，可以接受。
- 观感：`P_orig` 地面 lum +12.0 / R−B +9.7、柱 +7.9 / +9.0（**有探针更暗更蓝**）；`P_sky` 与室内逐框 0.0（无差）。机制没查到根上（BakeryLit 不采 `unity_SpecCube0`），只按"单变量构建"归因到 28 个探针。

（e）**editor 参考帧确实被这次改动改了**（同一 `EXA_CAMS`、1920x1080、`shot_a` 那套调参后处理）：

| | FRAME mean / std / p95 | ground R−B | wall R−B | pillar R−B |
|---|---|---|---|---|
| 上一轮 `ab_ed_def_1.png` | 106.7 / 57.6 / 208.7 | −70.9 | −67.7 | −68.4 |
| 本轮 `ed_e1_1.png`（同参同机位） | **113.4 / 47.3 / 197.2** | **−92.2** | **−94.9** | **−103.8** |
| Δ | +6.7 / −10.3 / −11.5 | **−21.3** | **−27.2** | **−35.4** |
| `EXA_PLAYERLIKE=1` 对照 `it_ed_pl_1` → `ed_e2pl_1` | 95.7 → **112.0**（+16.3 lum、p95 +16.3） | −18.5 | −19.6 | −20.1 |

归因（未逐项拆开，只列机制）：①**133 盏灯现在在场景里**，editor 无论哪种模式都吃到了（PlayerLike 以前是"零灯"，所以 +16.3 最大）；②normal 模式 = 场景灯 + `BuildLights` 的 Fill/Sun → **两个太阳**（场景有 4 盏 directional）；③`BuildLights` 写的 `RenderSettings.ambientLight` 在 ambientMode=Trilight 下**失效**，环境色换成 Trilight 的 (0.42,0.47,0.55)（偏蓝，与三个框 R−B 齐降 20~35 同向）；④`ApplySkyPano()` 现在把 `RenderSettings.fogColor=(0.66,0.71,0.76)` 灌进 `_ExaFogColor`（以前是中性 0.5 灰）。→ **"editor 是基准"这条要重新钉**：editor 帧已整体偏亮偏蓝，且 normal 模式双太阳。

（f）**几何对位（阶段 2 实测，单位：像素）**

| 量 | player 原生 2560x1566 | editor 1920x1080 | 预测（fov 55 推导） |
|---|---|---|---|
| 洋红块 bbox | (1097,614)-(1433,951) 337x338 | (833,423)-(1065,656) 233x234 | 337×(1037.3/1504.4)=**232.4** |
| 块中心 | (1265.0, 782.5) | (949.0, 539.5) | **(949.66, 539.65)** |

→ 尺寸差 **0.25%**、中心差 **0.7 px**（两个相机 f 分别 = H/(2tan27.5°)，1037.3 / 1504.4）。**两条路径的投影是同一个**，`ShowScene` 打出的四元数 `(0,0.998291,0,0.058437)` = yaw 173.3 与 player 的 `rot=(0,173.3,0)` 逐项一致。整帧交叉验证：把 player 原生帧按 1080/1566 重采样、居中贴进 1920 画布（水平左右各留 77 px，因为 editor 水平 fov 85.6° > player 80.8°），**不做任何拟合**：raw NCC **0.7214**、高通 NCC **0.7650**（上一轮同 pose 的 0.00 见第五节）。剩下 0.23 全是色调差（editor 双太阳 + 调参组后处理 + 1920 vs 2560 的降采样 AA）。

**结论**

1. **天空：成。** 图 + 数 + YAML 三重确认（`sky` 框 R−B −75.7 → −2.6，云可见，`m_SkyboxMaterial` 指向内嵌 pano）。
2. **雾/环境色：只落了配置，没落到几何上（部分）。** `m_Fog:1`/Trilight 已写进场景，但 `BakeryLit` 不吃 Unity 的 fog multi_compile、也不吃 ambient SH；真正起作用的距离雾是每材质 `_ExaFogDensity=0.00028`（接前就有）。这条是**给主线程的裁决点**，不是我能自行改 shader 解决的。
3. **探针：代价可接受**（+0.44 ms/帧、+25%、60 fps 下 2.6%），但**有可见影响**（室外反射面 +12 lum），且是"变暗变蓝"方向；`P_sky`/室内无感。
4. **回归**：`_Mirror` 机制没坏，但它的输出变了（地面 −5.8~−6.4 lum、R−B +15~+17），**平面反射的所有门槛数字必须在这版上重标**；室内色温 −18.7（与接前 −18.8 差 0.1，没被暖化也没被破坏）；后处理链与 `EXA_POST/EXA_PLAYERCAM/EXA_SKYFOG/EXA_PROBES/EXA_DEBUGCUBE/EXA_FTLOG/EXA_SHOT/EXA_VSYNC` 全部按预期生效。
5. **"player 大 1.47×"已定位且证伪（是抓图 bug，不是投影 bug）**：见下节，"1.47×" 的实测值是 **2560/1706 = 1.5004**（渲染宽 / 抓图宽）。
6. **"区域均值可比"这条口径：原来不成立，现在成立但必须换口径。** 不成立的原因是抓图裁切（editor 与 player 的同一矩形框覆盖的是不同表面）；换成"**只用 `native_*.png`（`EXA_SHOT`）+ 按 `f = H/(2tan(fov/2))` 归一化**"之后，两条路径几何逐像素对得上。旧 DEVLOG 表 3 那种"editor 1920x1080 框 vs player 1706x1044 框"的对比**全部作废**（包括"残余差 −12.6 mean / −7.4 p50 来自编辑域独有灯光"这句——那个差里混了裁切）。

**采集链结论（本轮最值钱的一条）**

- player 在 `-screen-width 1920 -screen-height 1080` 下起窗，但 `play_w2.ps1` 会 `SW_MAXIMIZE` → 客户区变成**工作区物理尺寸 2560x1566**（显示器 2560x1600、150% DPI、任务栏 34 px）。日志铁证：`[POST] frame=1 screen=1920x1080 aspect=1.7778` → maximize 后 `ft ... screen=2560x1566 src=2560x1566`。**aspect 也随之从 1.7778 变成 1.6345**（这一点以前没人记）。
- `play_w2.ps1` 的 `PrintWindow(hwnd, dc, 2)` 把位图按 `GetClientRect`（DPI 虚拟化后 1706x1044）分配，但 GDI **不缩放**地按窗口左上角 1:1 画进来。实测：`b_capture_map.py` 在 `capture(x,y) = native(x−11, y−45)` 处 **NCC = 1.000000**，`meandiff = 0.055`、`p99 = 0.00`。即抓图 = **11 px 左边框 + 45 px 标题栏 + 2560x1566 客户区的左上角 1695x999**，右/下各裁掉 ~34%，**完全没有缩放**。
- 所以"player 里列车大 1.4~1.5×"是真的，但原因是**抓图只看到 1/1.5 的一块**（2560/1706=1.5004，1566/1044=1.5000），不是投影不同。上一轮 `region_stats.py --crop-top 45` 只是去掉标题栏，**裁切本身还在**，不能拿来当"整帧"。

**给别人留的坑**

- **别再用 `player_*.png`（PrintWindow）做跨路径对比**。要么用 `EXA_SHOT` 原生帧（`native_*.png`，2560x1566，无边框无裁切），要么把它们当"同一裁切下的相对比较"用（A/B、接前/接后都还行）。
- `play_w2.ps1 -Wait` 的语义是"从启动算起"，Unity 加载要 ~5 s：`-Wait 16` 实际只有 ~15 s 游戏时间，`EXA_SHOTAT=16` 永远抓不到。用 `-Wait 22 -EnvSpec "...;EXA_SHOTAT=14"`。
- maximize 让 **player 的宽高比变成 1.6345**。任何"同 aspect"的 editor 出图要么 `EXA_W=1920 EXA_H=1175`，要么按 `f` 归一化（`b_ed_pl_align.py` 的做法）。
- **editor normal 模式现在双太阳**（场景 4 盏 directional + `BuildLights` 的 Sun/Fill）；要比 player 就用 `EXA_PLAYERLIKE=1`，但 PlayerLike 连 pano 天空/雾全局/后处理一起关掉，本轮实测它比 player 更亮 20 级——它**不是**"player 条件"。
- `RenderSettings.fog` 在本工程对站体几何**无效**（shader 没有 fog multi_compile）。谁想调远景雾，调 `_ExaFogDensity`（材质属性/全局）而不是 `RenderSettings.fogDensity`。
- `b_scale.py`/`b_xcorr.py`/`b_align.py` 的失败原因现在也解释通了：真实变换是"1:1 裁切 + (11,45) 偏移"，任何"整体缩放"模型都拟合不到，而循环相关会去凑一个假峰。
- 我留下的 exe 是 `pack A2`（SKYFOG=1 PROBES=1 无洋红块）。要复现洋红块实验得自己 `$env:EXA_DEBUGCUBE='1'` 重 build+pack（~26 s）。

**下一步**

1. 主线程裁决"RenderSettings.fog / Trilight 环境色要不要真接进 BakeryLit"（改 shader 或把 0.9e-3 灌进 `_ExaFogDensity` 全局，二者取其一，属材质域）。
2. 我把 `EXA_SHOT` 原生帧路径固化成 `b_play_env.ps1 -Native`，后续所有验收数字改用原生帧 + `f` 归一化口径重算，平面反射 Step 0 的冻结框在这套口径下重新定（旧框是按 editor 取景画的，套 player 必错）。
3. 探针是否出货：`+0.44 ms` 可以留，但它让室外反射面暗 12 级——建议主线程先定"要不要探针"，再冻结反射门槛。


## 2026-12-05 21:05  editor↔player 收敛到「只差一只未声明的 _SkySat」；探针实测无收益 → 关；新口径基线 + 反射框重冻结

**做了什么**

1. 只动 B 域自己的文件（共享文件一个字符没改，补丁见文末）：
   - `Assets/Shaders/ExAstrisSkyPano.shader`：Properties 里新增 `_SkySat ("Sky saturation", Float) = 1`。
     原来是**裸 uniform**（`float _SkySat;` 但没有 Property）。后果：`ShowScene.ApplySkyPano()`
     每帧 `new Material` 之后 `SetFloat("_SkySat",1)` 在 editor 里生效，但**这个值存不进 .mat**，
     所以包里永远是 0 —— 包内天空被 `col = lerp(grey, col, _SkySat*_GradeSat)` 完全去色。
     这是本轮唯一的"实质 parity 差异"，也是包内天空一直发灰的根因。
   - 新增 `Assets/Scripts/PC/ExaSceneRuntime.cs`（player 侧 parity shim，纯代码无素材）：
     把 ApplySkyPano 对天空 material 的三只旋钮搬到 player（`_HorizonFog`/`_Exposure`/`_Yaw`，
     默认 0.25/1/0，`EXA_SKYHORIZON=-1` 可关掉这条覆盖）；并把 BakeryLit 的 env 块以
     **shader global** 形式补一遍（`_ExaFogDensity/_ExaFogColor/_EnvMix/_EnvMip/_MetalDiffuse/_Fill/
     _MetalAdd/_EnvDesat/_LMGain/_LMTint`）。材料自带同名属性时属性优先，所以这一半实测 **0 改动**，
     目的只是让"player 也有这些 global"成立，给没跑过 ApplyEnvDefaults 的材质兜底。
     日志前缀 `[SKYRUN]`，会打印 `skybox=<name> shader=<name> horizonKnob=True` 和改前/改后值。
   - 新工具（都在 tmp/cmp/）：`b_matinv.py`（解析场景 YAML，盘 shader/材质覆盖）、
     `b_parity.py`（同 pose 高通 NCC + 对齐残差）、`b_regions.py`（新口径测量框，导出 `b_boxes.json`）、
     `b_table.py`（三方+editor 的整表 → `b_baseline.txt`）。
2. 三轮 build+pack，每轮都是 **build → pack → 立刻抓帧**（pack 会覆盖 exe）：
   - `p4x` = `EXA_SKYFOG=0 EXA_PROBES=0`（post4：无天空、无探针）
   - `Ax2` = `EXA_SKYFOG=1 EXA_PROBES=1`（A：天空+探针）
   - `Bx4` = `EXA_SKYFOG=1 EXA_PROBES=0`（B：天空无探针）
   抓帧命令（原生帧，不走 PrintWindow 位图）：
   `powershell -NoProfile -ExecutionPolicy Bypass -File tmp\cmp\b_play_env.ps1 -Tag <t> -Wait 22 -EnvSpec "EXA_SHOT=D:\Desktop\ExAstris\tmp\cmp\nat_<t>.png;EXA_SHOTAT=14"`
   机位：start = 场景默认（-1089.189,-63.980,111.890 yaw 173.3 pitch 0）；
   orig = `EXA_PLAYERCAM=-1138.6,-55,143,180,30`；sky = `...180,-3`；ind = `-1100,-58.5,52,165,30`。
   editor 同 pose（2560x1566）：
   `b_shot_ed.ps1 -Tag px -Cams "<三个机位>" -W 2560 -H 1566 -Exposure 0.55 -Lift 0 -High 0.86 -Sat 1.2 -Shadows 0 -TopComp 0 -SkyFog 0.25`
   ——**必须显式传 player 默认组**，b_shot_ed 的默认值是 tuned 组（Exposure 0.27 / Sat 2.1 …），
   不传就不是同一条后处理链。

**证据（原生 2560x1566，f=H/(2tan(fov/2))=1502.9；全是 post 默认组）**

整帧（lum / R−B / std）：

| 版本 | start | orig | sky |
|---|---|---|---|
| post4（无天空无探针） | 76.18 / −38.41 / 31.01 | 95.26 / −45.80 / 55.68 | 69.15 / −35.38 / 44.41 |
| B（天空无探针） | 78.08 / −35.36 / 34.42 | 98.88 / −38.08 / 57.04 | 72.07 / −29.97 / 48.45 |
| A（天空+探针） | 77.88 / −35.54 / 33.82 | 96.25 / −36.15 / 56.53 | 71.11 / −30.28 / 47.33 |
| editor 同 pose | 77.41 / −35.80 / 32.96 | 80.07 / −36.82 / 48.58 | 69.08 / −30.78 / 44.69 |

关键框（B / A / post4 / editor）：
- `sky_up`（sky 机位）：B 147.44 / −32.39；A 147.44 / −32.39；post4 120.83 / −72.19（=清屏色）；editor 146.03 / −34.24。
- `sky`（start 机位）：B 145.63（旧包修 _SkySat 前）/ 145.29（修后）；editor 144.97 / −36.08；post4 115.45 / −78.07。
- `deck_near`（start）：B/A/post4/editor 全部 61.50~61.51、R−B −45.37 → **探针在这一框上 0.00 差异**。
- `plaza_top`（orig，俯视铺装）：post4 77.57 / −11.91；B 77.55 / −11.92 → 有无天空**逐像素同值**。
- `cliff_big`（sky）：post4 55.07；B/A 55.08 → 同上。
- `water_near`（orig，见"未决项"）：post4 169.03；B 173.48 / −44.81；A 172.58；editor 143.67 / −59.75。
- `ifloor` / `iwall`（ind，只有 B）：46.70 / −7.52；90.49 / −20.81（整帧 58.12 / −11.64）。

editor↔player 对齐残差（`b_parity.py`，高通 NCC + 位移搜索）：
- start：Δlum −0.64，|Δ| 1.70，p95 5.1，ΔR−B −0.43，最佳位移 dx=−1 → **收敛**。
- sky：Δlum −2.99，ΔR−B −0.81（差异集中在暗地/天空边缘）。
- orig：Δlum −18.82，ΔR−B +1.25 —— 差异 **全部** 来自 `water_near/water_far` 那一片（见未决项）。

**parity 清单（editor 拍图时做、player 没做 → 决定）**

| # | editor 在 Shot 前做的事 | player | 决定 | 证据 |
|---|---|---|---|---|
| 1 | `ApplySkyPano()` 重建 skybox material（新 Material + `_SkySat/_Exposure/_HorizonFog/_SunDisc/_SunDir`） | 用场景里序列化的 `exastris_sky_pano` | **已搬到 player**：`_SkySat` 改成 Property（构建即序列化）+ `ExaSceneRuntime` 补 horizon/exposure/yaw | 修前 player 天空 (144.5,145.6,149.5) R−B −5.04，editor (126.8,148.6,162.8) −36.08；加 Property 后 player (127.3,148.9,163.0) −35.67，差 0.4 |
| 2 | `ApplySkyPano()` 推 11 个 BakeryLit env **global** | 只有 `DemoRuntime` 的 4 个 global | 已搬到 player（`ExaSceneRuntime` 第二段），但**材料属性优先 → 实测 0 改动** | `PushEnvToMaterials … writes=0`；改前后逐框同值 |
| 3 | `PushEnvToMaterials()`（EXA_ENV*/EXA_FOG* 才写） | 无 | 保持现状：纯诊断旋钮，默认全 0 写入 | `[SHOW] env overrides pushed to materials=1405 writes=0` |
| 4 | `TuneClouds()` 改 `ExAstris/Cloud` 材质 `_Opacity` | 无 | 保持现状：场景里 **0 个** Cloud 材质 | `b_matinv.py`：1306 材质里只有 BakeryLit/Decal/SkyPano |
| 5 | `ApplySerializedLightmaps()` / `LightmapScale` / `EXA_LMSTRIP` | 无 | 保持现状：场景无 `m_Lightmaps`（baked=false），整条路径空转 | 场景 YAML 无 `m_Lightmaps`；日志无 LMStrip 行 |
| 6 | `BuildLights()`（Sun 0.85 + Fill 0.35） | 无 | **无需再搬**：主线程的 `SceneHasOwnLights()` 已挡住（场景自带 133 盏灯） | 本轮 editor 的 deck/apron/train/cliff 与 player 差 ≤0.1 lum → 没有第二颗太阳 |
| 7 | 隐藏 `SkyCube/SkySphere` 渲染体（除非 showSky） | 无 | 保持现状：场景里 0 个这种渲染体 | `grep -c "SkyCube\|SkySphere" = 0` |
| 8 | `PlayerLike`（EXA_PLAYERLIKE=1）关天空+关灯光+**关后处理** | player 永远带后处理 | 保持现状，但**不要再当"player 条件"用**：它现在既不是 editor 也不是 player | 旧 +16.3 lum 的实测就是"少了一条 post" |
| 9 | `Shot()` 自己搭 4 pass 后处理（默认组） | `ExAstrisPostEffect` 同参 | 保持现状（已同源同参） | start 机位 Δlum −0.64 |
| 10 | 自建 ShowCam：ARGB32 Linear、无 MSAA、fov 55 | 场景相机：HDR、QualitySettings 5 档 MSAA=2 | 保持现状（几何投影逐像素重合） | NCC 0.63/0.75；整帧 |Δ| 1.7，p95 5.1（只剩边缘 AA 差） |
| 11 | 28 个 Realtime 探针只在**构建**时加（editor 不创建） | 包里才有 | 见下"探针裁决" | A vs B 逐框 |
| 12 | `EXA_SKYFOG` 一名两用（构建=天空开关，ApplySkyPano=地平雾量） | — | **补丁**（见文末）：拆成两个 env；player 侧已用 `_HorizonFog=0.25` 运行时兜底 | 构建里 `_HorizonFog` 曾被写成 1.0 |

**探针裁决：关（EXA_PROBES=0）**

A（天空+28 探针）vs B（天空无探针），同场景、同 pack、连拍，逐框：
- start：8 个框全部 **0.00**（deck_near 61.51 vs 61.51，apron/train/cliff 同样逐位相同），整帧 77.88 vs 78.08。
- sky：`sky_up` 完全相同；`plaza_deck` −0.78、`dark_ground` −1.77，整帧 −0.96。
- orig：`water_near` −0.90、`water_far` −1.39、`cliff_dark` −0.60，整帧 −2.63。

即探针 = **略微变暗 0.2~2.6 lum，没有任何一处变亮或结构变化**，代价是上轮实测 +0.44 ms/帧（+25%）。
参考帧方向也不支持：原版蓝砖地面 lum 95.0 / R−B −42.4，我们 deck_near 61.5 / −45.4 —— 本来就偏暗，
探针只会更暗。**结论：出货关探针**，省 0.44 ms。上轮"探针让室外反射面 +12 lum / +9.7 R−B"是**误判**
（那两版 A/B 不是同一环境产出的；本轮同环境连拍是 0~2.6，且方向相反）。谁要再开，请先拿"同环境连拍"复现。

**新口径反射框（Step 0 重冻结）**

定义写在 `tmp/cmp/b_boxes.json`（`b_regions.py --json b_boxes.json` 可重生成），每个框同时存
`px`（2560x1566 规范帧）和 `uv`（`u=(x-W/2)/f`、`v=(y-H/2)/f`，f=1502.9），换分辨率用
`x'=W'/2+u*f'`、`y'=H'/2+v*f'`。start 机位（Step 0 用这一组）：
- `deck_near` (300,1150,1500,1500) —— 前景蓝砖大平面，反射主判据
- `deck_mid` (600,900,1300,1060) —— 中景铺装（列车倒影落点）
- `apron` (1800,1150,2450,1300) —— 右侧浅色铺装带
- `deck_far` (150,800,420,1000) —— 左端浅色台沿
- `stationwall` (60,180,700,430)、`train` (1400,590,2200,700)、`cliff` (1300,60,1900,380)、`sky` (620,30,1150,170)
另有 orig（`water_near/water_far/plaza_top/cliff_dark/train_side`）、sky（`sky_up/cliff_big/plaza_deck/dark_ground/pillar`）、
ind（`ifloor/iwall`）三组。叠框图：`tmp/cmp/dbg_boxes_start.png`、`dbg_boxes_sky.png`。
旧框全部作废：它们是按 1706 宽 PrintWindow 位图/emu_ref 画的，落到原生帧上覆盖的是别的表面。

**给主线程的补丁说明（共享文件，我不改）**

1. `Assets/Editor/ShowScene.cs` 第 182 行：
   ```csharp
   if (!PlayerLike && !SceneHasOwnLights()) BuildLights(baked);
   if (!PlayerLike && !SceneHasOwnSkybox()) ApplySkyPano();   // 新增守卫
   else if (!PlayerLike) ApplySkyPanoKnobsToExisting();        // 只推 knobs，不 new Material
   ```
   `SceneHasOwnSkybox()` = `RenderSettings.skybox != null && RenderSettings.skybox.HasProperty("_HorizonFog")`。
   理由：场景里已有 `exastris_sky_pano`，重建一份 material 等于把"配置从场景搬到代码"，
   任何没被 ApplySkyPano 显式赋值的属性都会退回 shader 默认（本轮就是 `_SkySat` 存不进包的那个坑）。
   守卫加上后 editor 与包用同一个 material 实例来源，`EXA_SKYGRADIENT=1` 那条路就可以退休。
2. `BuildMapScene2.MakeSkybox()`：`_HorizonFog` 现在读 `EXA_SKYFOG`，和 `ApplySkyAndFog()` 的**开关**同名。
   建议拆成 `EXA_SKYENABLE`（默认 1，开关）和 `EXA_SKYHORIZON`（默认 0.25，地平雾量）。
   否则 `EXA_SKYFOG=1` 这类"打开天空"的命令会顺手把地平雾拉满（本轮 p4x/Ax2/Bx4 都中招）。

**结论**

1. **收敛**：修完 `_SkySat` 后，editor 与 player 在 start 机位整帧 Δlum −0.64、ΔR−B −0.43，
   12 个测量框里有 10 个差 ≤0.1，剩下 `stationwall` −0.8、`sky` −0.3。除 `water_near/far` 那一片外，
   两条路径现在是同一张图。
2. **天空修好了**：包内天空从灰 (R−B −5) 变成蓝 (R−B −35.7)，与 editor 一致，
   方向也与参考帧（emu_ref2 天空 R−B −39.8）一致；亮度 145 vs 参考 165，仍偏暗（post/曝光层面，另立项）。
3. **探针关**（理由同上），省 0.44 ms/帧。
4. **主线程裁决的三条全部证实**（见下"空转证明"）。

**空转证明（主线程要求的三条）**

① `ExAstrisBakeryLit.shader` 不读 `RenderSettings.fog`、也不读环境 SH：全仓 grep
   BakeryLit/BakeryDecal/SkyPano/Cloud/Water/Triplanar 均无 `multi_compile_fog` / `unity_FogColor` /
   `UNITY_APPLY_FOG` / `ShadeSH9` / `UNITY_LIGHTMODEL_AMBIENT` / `unity_AmbientSky` / `unity_SpecCube`；
   雾是每材质手算：`float f = 1.0 - exp(-(d * _ExaFogDensity) * (d * _ExaFogDensity));`。
   实测对照：post4（无天空 ⇒ 场景雾关、ambientMode≠Trilight）与 B（有天空 ⇒ 雾开、Trilight 开）
   在 `plaza_top` 上 77.57 vs 77.55、`cliff_big` 55.07 vs 55.08、`deck_near` 61.51 vs 61.51 —— **逐像素同值**。
② 场景里**没有**用别的 shader 的材质，所以"接场景雾/环境色会让别的材质吃到、产生非预期变化"的风险**不存在**：
   1306 个材质 = BakeryLit 1258 + BakeryDecal 47 + SkyPano 1；1506 个 MeshRenderer；
   58 个 ParticleSystemRenderer 的 `m_Materials` 全是 `{fileID: 0}`（且 emission disabled）；
   0 个 Sprite/Line/Skinned；Water/Triplanar/Cloud 材质只存在于 GenMats 库，没被场景引用
   （`[RT2] shaders:` 里那几行是构建期统计，不是场景内容）。
③ 落盘场景里的 `m_Fog`（ExpSquared 0.0009）与 `m_AmbientSky/Equator/Ground`（Trilight .42/.47/.55 …）
   对 BakeryLit **是空转**，谁能看见它们的只有 Unity 内建光照路径；本工程内建路径唯一的材质是
   `ExAstris/Water`（surface shader），而 Water 材质没进场景。以后不要因为"场景里雾是开的"就认为雾已生效。

**未决项（本轮没查清，别当结论用）**

- `water_near/water_far` 那一片大面积青蓝表面：identity 未坐实。已知事实：lightmap 走 BakeryLit 的
  网格（`MS_C01_RS_Station_Waterspace_*`，材质 `M_C01_ExteriorWall_002_06` / `M_C01_GeneralBlackFloor_001_01`，
  `_Mirror: 0`），但它在 editor 里比 player 暗 18.8 lum（143.67 vs 173.48），而所有其它 BakeryLit 表面
  逐像素相同。排除过的：天空盒（post4 把它换成清屏色，这片只变 −4.5 lum）、探针（±1 lum）、雾/环境色
  （同材质别的表面为 0）、post 链（整帧其它部分一致）。下一步用"按材质名 dump 一次该像素"定位。

**给别人留的坑**

1. `b_shot_ed.ps1` 的**默认后处理参数是 tuned 组**（Exposure 0.27 / Lift 0.11 / High 0.92 / Sat 2.1 /
   Shadows 0.10 / TopComp 0.55），和 player 默认组（0.55/0/0.86/1.2/0/0）不是一回事；做 parity 必须显式传全。
2. `b_shot_ed.ps1` 的拷贝循环会捞 `D:\tools\test\c01_railwaystation_show_*.png` 里 **5 分钟内**的所有文件，
   包括上一轮的。跑之前先 `rm -f` 那三个文件，否则会拿到旧图（我踩过一次）。
3. **pack 会覆盖 exe**：抓帧顺序必须是 build→pack→抓帧（同一 Tag 链），否则会抓到上一版（我踩过一次，
   B 的 orig/sky 抓成了 A，已用 Bx4 重抓）。
4. `EXA_SKYFOG` 一名两用（见补丁 2）；player 侧已用 `EXA_SKYHORIZON` 默认 0.25 兜底，
   所以现在的包在天空可见处不会再现"地平雾拉满"的灰天。
5. 原生帧与 PrintWindow 位图的关系仍是 `位图 = 全画布 × 0.6657`（1706/2560）。所有跨路径比较只用原生帧；
   `player_*.png` 只用于"窗口有没有起来"的粗检。
6. 构建脚本会先 `Stop-Process Unity*`，抓帧脚本会杀 exe；同一时间只能有一个 Unity —— 本轮全部串行。

**下一步**

1. 主线程应用补丁 1/2；应用后我可以把 `ExaSceneRuntime` 的 `_HorizonFog` 覆盖降级为"仅在 env 指定时生效"。
2. 定位 `water_near` 那片表面的材质（按材质名 dump），补上最后 18.8 lum 的差。
3. 天空亮度：包内 145 vs 参考 165（R−B 已对齐），下一步动 `_GradeGain`/post 曝光，不碰 `_SkySat`。
4. 平面反射 Step 3 的 std 门槛用新框在新基线上重标（旧 +8 阈值是在接后帧上标的，方向已不对）。

**附：editor 偏差（旧 106.7/57.6/208.7 → 113.4/47.3/197.2）逐项拆分**

旧数字已经无法原样复测（场景与 exe 都换过），但每一项的机制和量级现在都能定性定量：

| 项 | 旧值里可能的份额 | 依据（本轮实测） |
|---|---|---|
| 双太阳（editor 自建 Sun 0.85 + Fill 0.35） | 旧的 **+6.7 lum 主项** | 主线程加 `SceneHasOwnLights()` 后，editor 与 player 在所有 BakeryLit 面上差 ≤0.1 lum（deck_near 61.50 vs 61.51、apron 66.68 vs 66.69、train 64.78 vs 64.87、cliff 63.39 vs 63.42） |
| 天空盒 `_SkySat`（editor 1 / 包 0） | 旧的 **R−B −21~−35 主项** | 包内天空修前 R−B −5.04，修后 −35.67，editor −36.08；天空占屏越大整帧 R−B 偏得越多（start 机位天空占 5%，sky 机位占 25%） |
| 133 盏灯 | **0** | `AddLights()` 里 `intensity = l.intensity * EXA_LIGHTSCALE`，EXA_LIGHTSCALE 默认 0，落盘 133 盏 `m_Intensity: 0`；点/聚光灯 range 再大也没能量 |
| Trilight 环境色 | **0** | post4（关天空 ⇒ ambientMode 不是 Trilight）与 B 在 plaza_top 上 77.57 vs 77.55、cliff_big 55.07 vs 55.08 —— 逐像素同值 |
| `_ExaFogColor` 被 RenderSettings.fogColor 灌入 | **0** | `PushEnvToMaterials … writes=0`（无 EXA_FOG/EXA_FOGC 时不写）；材料自身序列化了 `_ExaFogColor` (.72,.79,.88) |
| 28 个 Realtime 探针 | **−0.2~−2.6 lum（变暗）** | 同环境 A vs B：start 全框 0.00、sky −0.96、orig −2.63 |
| 28 个探针的 CPU/GPU 成本 | +0.44 ms/帧 | 上轮实测，本轮未复测（但决定关，已无意义） |
| 后处理链 | **0**（editor 拍图也做了同一条链） | start 机位 Δlum −0.64、ΔR−B −0.43 |
| MSAA（editor RT 无 AA / player 2×） | 只体现在边缘 | 整帧 |Δ| 1.70、p95 5.1，全部集中在几何边缘（高通 NCC 0.63 就是这些边缘对不齐拉低的） |

一句话：旧偏差 = 双太阳（已修）+ 天空盒 `_SkySat`（本轮修），其余项贡献 0；剩下唯一未归因的是 `water_near/far`
那片表面（editor 比 player 暗 18.8 lum），它不是 parity 清单里的任何一项。

## 2026-12-05 21:30  崖壁荧光绿改到着色器侧 + 138 张原版贴图回退（lime 0.00%），顺带查清 water 那片 30 lum 残差

**做了什么**（全部只改 shader 代码 + 已有 .mat 参数，没有新建任何贴图/材质）

1. `D:\tools\test\scene\proj\ExportedProject\Assets\Shaders\ExAstrisBakeryLit.shader`：
   新增两个属性 `_FFBGreenDesat`（默认 0.7）、`_FFBGreenKnee`（默认 0.03），只在
   `_TriScale > 0` 的材质上生效（场景里正好 69 个，全部 `M_Rock_HLOD*`，即 albedo 是
   `*_FullFac_D` 全烘焙贴图的那批）。四处改动：
   - `float ffb = _TriScale > 0.0 ? 1.0 : 0.0;`（判断"albedo 是 radiance、不是 reflectance"）
   - `lmTint` 在 ffb 路径上取自身亮度 `dot(_LMColor, 0.299/0.587/0.114)`，去掉 `(0.676,0.762,0.686)`
     那个绿偏（G/R=1.127；代码注释写明它本是为调色版贴图校准的补偿，贴图回退后只剩放大草绿的作用）
   - albedo 侧：绿主导的纹素按 `_FFBGreenDesat` 拉向自身亮度（和 `work/cliff_recolor.py --desat`
     同一个机械派生，只是搬到渲染时做）
   - `_Fill` 之后：`col.g` 的"绿超出量"过软膝 `col.g = m + e/(1 + e/(knee*max(m,1e-3)))`，`m=max(col.r,col.b)`，
     数学上保证输出 `G < (1+knee)*max(R,B)`，即使被 post 的 sat 1.2 再放大也进不了 lime 阈值
2. `Assets/GenMats/M_Rock_HLOD_*.mat` 69 个文件写入 `_FFBGreenDesat: 0.7` / `_FFBGreenKnee: 0.03`
   （shader 默认值也是这两个值，防止 .mat 被重建时行为漂移）
3. 138 张 `Assets/Textures/T_Rock_HLOD_*_D*.png` 从调色版回退到旁边 `.orig.png`；
   调色版先备份到 `D:\Desktop\ExAstris\tmp\cliff_recolor_backup_20261205\`（138 个，24 MB）
4. 串行 build → pack → 抓帧：`build_a.ps1 -Tag final2`、`pack_a.ps1 -Tag final2`、
   `b_play_env.ps1 -Tag b1shot -Wait 22 -EnvSpec "EXA_SHOT=...;EXA_SHOTAT=14"`

**证据**

贴图侧（138 张 512x512 全量统计）：

| 贴图集 | meanRGB | lime% | green% |
|---|---|---|---|
| `.orig.png`（原版） | (105.0, 113.9, 107.8) | **8.16** | 16.88 |
| `cliff_recolor.py --desat 0.35`（上一版打进包的） | (92.3, 100.8, 120.0) | 0.00 | 0.00 |

渲染侧（cliff 框 `(1300,60,1900,380)`，start 机位，原生 2560x1566，post 默认组；
lime = `G>1.15R & G>1.45B & G>0.255`，脚本 `tmp/cmp/b_lime.py`）：

| # | 状态 | meanRGB | lum | std | R−B | lime% | green% | 图 |
|---|---|---|---|---|---|---|---|---|
| A | 调色版贴图 + 旧 shader（上一版基线） | (46.3,66.2,85.3) | 62.46 | 16.18 | −39.13 | 0.00 | 3.01 | `tmp/cmp/nat_lime_base.png` |
| B | **原版贴图 + 旧 shader**（直接回退会变成这样） | (53.2,76.5,75.5) | 69.49 | 16.90 | −22.42 | **6.49** | 19.53 | `tmp/cmp/ed_limeOrig1_1.png` |
| C | 原版 + 中性 tint + knee 0.06 | (58.3,71.6,80.9) | 68.74 | 16.47 | −22.71 | 0.00 | 6.30 | `tmp/cmp/ed_limeFix1_1.png` |
| D | 原版 + 中性 tint + desat 0.35 + knee 0.06 | (58.5,71.8,81.9) | 69.07 | 16.62 | −23.53 | 0.00 | 4.11 | `tmp/cmp/ed_limeFix3_1.png` |
| E | 原版 + 中性 tint + desat 0.70 + knee 0.03（**出货**） | (58.7,72.0,83.0) | 69.38 | 16.81 | −24.34 | **0.00** | **3.15** | `tmp/cmp/ed_limeFix5_1.png` |
| F | E 的 exe 实拍（`nat_b1_shot.png`，final2 包） | (58.7,72.0,82.9) | 69.36 | 16.60 | −24.33 | **0.00** | 3.03 | `tmp/cmp/nat_b1_shot.png` |

- **editor ↔ player 在 E/F 上 Δlum 0.02、ΔR−B 0.01**（start 机位，cliff 框），parity 没被这次改动破坏。
- 全帧：lime 0.000%，整帧 lum 77.49 → 79.15；全帧 mean 从 (64.2,81.2,100.4) → (67.2,82.6,99.9)。
- **只动了石头**：同一 build 里把 `ffb` 强制 0 再拍一张（`tmp/cmp/ed_ffbOff_1.png`），与出货帧 diff：
  变了的像素 18.19%，其轮廓**正好是崖壁剪影**（`tmp/cmp/dbg_ffb_changedmask.png`）；
  `deck_near/deck_mid/apron/deck_far/stationwall` 变 0.00%，`y>=1000` 变 0 个像素。
- 视觉：`tmp/cmp/crop_cliff_player_b1.png`（出货）/ `crop_cliff_player_base.png`（基线）/
  `crop_cliff_orig.png`（未修，满屏荧光黄绿）/ `tmp/cmp/crop_cliff_ref.png`（原版参考）。

**发绿机制（证据链，不是猜）**

1. `EXA_PIXPROBE` 三点 `(1400,150) (1550,200) (1700,120)` 全打在
   `hit=MS_Rock_HLOD_05_Rock / mat=M_Rock_HLOD_05_Rock / shader=ExAstris/BakeryLit /
   albedo=T_Rock_HLOD_05_Rock_HLOD_FullFac_D / lmAtlas=NULL / rect=(1,1,0,0) / tri=8.00 /
   lmCol=(0.676,0.762,0.686) / col=(1.220,1.238,1.269) / fill=0.35 / metal=0.00 / n=2959 t=0`。
2. 这批材质没有 Bakery 页（`lmAtlas=NULL`, `_LMConst=1`, `rect=(1,1,0,0)` 退化），走的是
   `ExAstrisBakeryLit.shader` 的**解析光照分支**：
   `lm = (_ExaSunCol*(0.15+0.85*ndl) + lerp(_ExaGroundCol,_ExaSkyCol,hemi)) * _LMColor * _LMGlobal`，
   再 `diffuse = albedo * lm`，再 `_Fill=0.35` 的 Reinhard 提亮，最后 post（exposure .55 / ACES / sat 1.2）。
3. albedo 是 `*_FullFac_D`：原版远 LOD 流给的就是**已经把太阳、天空、GI 烘进去的 radiance 图**
   （138 张全量统计里 lime 纹素占 8.16%，均值 (158,187,90)，是"被日照过的草"）。
   拿 radiance 当 albedo 再乘一次太阳 = 二次打光；而 `_LMColor` 的 G 比 R 高 12.7%，正好在草绿上再加一把火，
   最后 post 的 sat 1.2 把色度放大 → 这些纹素越过 `G>1.15R & G>1.45B`，就是"荧光绿"。
   同一条链在调色版贴图上不越界，是因为绿在贴图里已经被压掉了（lime 8.16% → 0.00%）。
4. 反证：把 `_TriScale` 置 0（关 triplanar、用网格自带 uv）→ 绿不是变少而是变成**大片绿色斑块**
   （`tmp/cmp/crop_cliff_tri0.png`，lime 13.69%，lum 66.60 / std 21.14），说明网格 uv 是坏的、
   triplanar 是必须的；绿是"可平铺贴图被铺满每一面"的结果，不是 uv 投影错位。
5. 原版参考 `tmp/ref_emu/emu_ref2.png` 的 cliff 框：lime 0.00%、green 1.46%、mean (85,107,131)、
   lum 103.5、std 35.6 —— 参考里绿只出现在**岩层横向棱线上的细亮条**（黄绿），岩面本身是蓝灰。
   我们的 triplanar 把草缝铺到了竖直面上，所以同一张贴图看起来"满屏绿"。这是重建的已知限制。

**结论**：成。着色器侧压住了（lime 0.00%，green 3.03 vs 基线 3.01），lime 与 green 都和调色版基线对齐；
亮度 +6.9 lum、std +0.42（没变暗、没变平）；**R−B 从 −39.13 变成 −24.33**，这一项是贴图回退的必然结果
（原版贴图本身 mean R−B ≈ −2.8，调色版 ≈ −27.7；shader 侧两个变体的 R−B 都是 −22.4~−23.5，说明差全在贴图），
要恢复那个蓝只能再造一次蓝移（红线不允许），所以保留并记录。138 张已回退，验证与 `.orig.png` 逐字节相同。

**任务 2：那片青蓝大面积表面 = 站前水池水面，不是墙/黑地板**

- identity（`EXA_PIXPROBE`，orig 机位，四点 (500,1050)(1100,1200)(350,980)(1250,1250) 全部命中）：
  `hit=P_C01_RS_Station_Pool_Water_001 (7)`、`mesh=MS_C01_RS_Station_Pool_Water_001`（17 verts / 6 tris，一整块水面）、
  `mat=M_C01_Station_Water_001`、`shader=ExAstris/Water`、`col=(0.22,0.40,0.46)`、`metal=0.10`、无 albedo/无 bump/无 lmAtlas、
  `dist=17~23 m`。材质 `Assets/GenMats/M_C01_Station_Water_001.mat`：
  `_Glossiness 0.9 / _Metallic 0.1 / _Alpha 0.74 / _Fresnel 1.4 / _Color (0.22,0.40,0.46) / _Shallow (0.474,0.76,0.79)`。
- 为什么 editor ≠ player：`ExAstris/Water` 是本工程**唯一**用 Unity 内建光照模型的材质
  （`#pragma surface surf Standard`），也是唯一会读 `unity_SpecCube0`（默认反射 cubemap）的材质；
  其它 1300 多个材质全是 BakeryLit/BakeryDecal，压根不碰 Unity 环境。
  场景 `m_DefaultReflectionMode: 0`（Skybox）⇒ 这个 cubemap 是**运行时生成**的：player 启动时 Unity 生成，
  而 `-batchmode -executeMethod` 的 editor 拍图路径从不生成它 ⇒ editor 里 `unity_SpecCube0` 是**黑的**。
- 直接证据（同机位、只改 water 材质参数、build→pack→实拍）：

  | 测试 | editor water_near | player water_near | Δ |
  |---|---|---|---|
  | 正常材质（gloss .9 / metal .1） | 140.50 | 170.99 | **30.5** |
  | gloss 0 / metal 0（只剩粗糙级 cubemap） | 151.08 | 169.60 | 18.5 |
  | **纯镜面**（metal 1 / gloss 1 / 白 _Color） | **31.05** | **145.39** | **114.3** |

  纯镜面那行是关键：player 照出天空（含 pano 里的暖色太阳眩光，所以 player−editor 的差值是暖色 +38/+28/+23），
  editor 照出接近纯黑 —— cubemap 是黑的。正常材质的 30.5 ≈ 锐利反射 11.5 + 粗糙反射 19，数值闭合。
- 修法（二选一，推荐 A）：
  **A. 主线程，1 行补丁（见文末"补丁说明"）**：ShowScene 在天空盒就位后调一次 `DynamicGI.UpdateEnvironment()`，
  让 batchmode 也把默认反射 cubemap 生成出来。改完 editor 的 water_near 应回到 ≈171、water_far ≈128.6。
  **B. 我域内（较重）**：让 `ExAstris/Water` 彻底不读 `unity_SpecCube0`，改成像 BakeryLit 那样自己采
  `_EnvPano` 做反射 + 显式 ambient。两路径天然一致，但会改掉出货观感，需要重新校准。
- 更正上一节（20:45/21:05）的一条结论：那时把这片归因给 `M_C01_ExteriorWall_002_06` /
  `M_C01_GeneralBlackFloor_001_01`（`_Mirror: 0`）。水面是**半透明**（alpha 0.74）盖在那层 waterspace 上，
  射线先打到水面，所以 dump 到的是 `ExAstris/Water`；下面那层 BakeryLit 表面确实逐像素相同
  （`plaza_top` Δ0.07 lum、`train_side` Δ3.2 lum），残差全部来自水面。

**给别人留的坑**

1. **shader 属性的默认值对已存在的 .mat 无效**。第一次 build 时 `_FFBGreenDesat/_FFBGreenKnee` 以当时的 shader 默认
   （0.35/0.06）被 Unity 序列化进 164 个 .mat；之后只改 shader 默认值实测**毫无变化**（Fix3 与 Fix4 数字逐位相同），
   必须改 .mat。现在两处已对齐（0.7/0.03），但以后调参要记得改 .mat。
2. `_TriScale > 0` 是本路径的**唯一标记**。如果谁把 `EXA_ROCKTRI` 设成 0（或 BuildMapScene2 改了），
   ffb 路径会静默失效，而且网格 uv 会给出 13.69% lime 的大绿斑（见反证），别以为关 triplanar 是"修正"。
3. editor 的默认反射 cubemap 是黑的（本轮结论）。以后凡是有人加内建 Standard/Unlit 光照的材质，都会出现
   假的 editor↔player 差；parity 只能信 exe 实拍，或者先应用补丁 A。
4. 老坑复述：`b_shot_ed.ps1` 默认后处理参数是 tuned 组，parity 必须显式传全；它会捞 5 分钟内所有
   `D:\tools\test\c01_railwaystation_show_*.png`，跑前先 `rm -f`；pack 会覆盖 exe，抓帧顺序必须 build→pack→抓帧。
5. 回退的 138 张调色版在 `tmp/cliff_recolor_backup_20261205/`（24 MB），要回滚直接覆盖回去即可
   （文件名与原文件同名；只备份了 .png，meta 没动过）。

**补丁说明（请主线程应用，我没动共享文件）**

- 文件：`D:\tools\test\scene\proj\ExportedProject\Assets\Editor\ShowScene.cs`
- 位置：`Run(...)` 里天空盒就位之后，即第 184 行
  `if (!PlayerLike && !SceneHasOwnSkybox()) ApplySkyPano();` 与紧接着的 `ApplySkyPanoKnobsToExisting()` 之后、
  第一次渲染之前，加一行：
  ```csharp
  // 场景 m_DefaultReflectionMode = Skybox，默认反射 cubemap 是运行时生成的。player 启动会生成，
  // -batchmode -executeMethod 的 editor 拍图不会 —— unity_SpecCube0 是黑的，于是场景里唯一用内建
  // Standard 光照的 ExAstris/Water（站前水池水面）在 editor 里比 player 暗 30 lum。显式生成一次。
  DynamicGI.UpdateEnvironment();
  ```
- 预期：`water_near` 140.50 → ≈171、`water_far` 98.54 → ≈128.6（player 值），其它面不变
  （BakeryLit 不读 Unity 环境，实测 0.00% 像素变化）。
- 如果 batchmode 下这一行仍不生成（Unity 2020.3 的边界情况），退路是
  `RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom` + 手工烘一次 cubemap，
  或走修法 B（改 Water shader 不读环境）。

**下一步**

1. 主线程应用补丁 A 后，我复测 water_near/far 的 editor↔player 是否收敛（这是 parity 最后一个残差）。
2. 若采用修法 B，需要重标 water 的观感基线（water_near 146/180/191、water_far 90/142/161 是当前 player 值）。
3. 崖壁 R−B 的 −24.33 vs 基线 −39.13 需要主线程定调：接受"原版贴图本身的暖色"，还是允许一次性蓝移（红线目前禁止）。


## 2026-12-05 21:45  补丁A对 editor 水面反射无效（batchmode 不绑 unity_SpecCube0）；雾旋钮能把 cliff R−B 从 −24.3 拉到 −40.9 且不动近景；网格 uv 是归一化 unwrap，救不回来

**做了什么**

- 复测主线程补丁 A（`ShowScene.cs:190` 的 `DynamicGI.UpdateEnvironment();`）：不改任何文件，只跑 editor 两机位 + player 原生实拍。
- 建临时诊断脚本 `Assets/Editor/BReflProbe.cs`（空场景 + pano 天空盒 + 3 球 + 手动 `Camera.Render()` 到 320x200 RT 读回），跑完已删除。
- 任务 2：只用现有雾旋钮（`EXA_FOG` / `EXA_FOGC`）做 6 点扫描（f0–f5），并量参考帧崖壁目标值。
- 任务 3：只读解析 `D:/tools/test/meshes/MS_Rock_HLOD_*.bin` 的 uv0/uv1，做“uv 三角形 vs 贴图 alpha 实心区”栅格化匹配、均匀缩放扫描、网格×贴图配对矩阵；另做一次**完整可回退**的 `_TriScale=0` 反证实验。
- 新增只读脚本：`tmp/cmp/b_ref_cliff.py`、`b_group.py`、`b_fogtab.py`、`b_uvdiag.py`、`b_uvcover.py`、`b_uvsweep.py`、`b_uvpair.py`、`devlog_b_2145.py`。
- 事故与善后：`ShowScene.PushEnvToMaterials()` 会**把 env 旋钮落盘**到 `sharedMaterial`，f 系列跑完污染了 90 个 .mat（`_ExaFogDensity 0.0028` + `_ExaFogColor (0.55,0.73,0.85)`）。已 sed 回 0.00028 / (0.72,0.79,0.88)（现 170 个 .mat 全部统一），`ed_clean_1.png` 与 `ed_pA_1.png` **逐像素 0.000% 变化、maxdiff=0**，确认工程回到实验前状态。

**证据**

命令（bash 里 `-File` 必须用正斜杠，反斜杠会被吞）：
```
powershell -NoProfile -ExecutionPolicy Bypass -File "D:/Desktop/ExAstris/tmp/cmp/b_shot_ed.ps1" -Tag <tag> \
  -Cams "-1089.189,-63.98,111.89,173.3,0;-1138.6,-55,143,180,30" -Fov 55 -W 2560 -H 1566 -PlayerLike 0 \
  -Exposure 0.55 -Lift 0 -High 0.86 -Sat 1.2 -Shadows 0 -TopComp 0 [-Extra '$env:EXA_FOG="0.0028";$env:EXA_FOGC="0.55,0.73,0.85"']
powershell -NoProfile -ExecutionPolicy Bypass -File "D:/Desktop/ExAstris/tmp/cmp/b_play_env.ps1" -Tag pAorig -Wait 22 \
  -EnvSpec "EXA_SHOT=D:/Desktop/ExAstris/tmp/cmp/nat_pA_orig.png;EXA_SHOTAT=14;EXA_PLAYERCAM=-1138.6,-55,143,180,30"
python tmp/cmp/b_ref_cliff.py ; python tmp/cmp/b_group.py start <img> ; python tmp/cmp/b_uvdiag.py MS_Rock_HLOD_05_Rock
python tmp/cmp/b_uvcover.py MS_Rock_HLOD_05_Rock ; python tmp/cmp/b_uvsweep.py MS_Rock_HLOD_05_Rock ; python tmp/cmp/b_uvpair.py MS_Rock_HLOD_05_Rock
```
出图：`tmp/cmp/ed_pA_1.png`(start) / `ed_pA_2.png`(orig) / `nat_pA_orig.png`(player 同机位) / `ed_f1..f5_1.png` / `ed_uv0_1.png` / `ed_clean_1.png` / 裁图 `crop_ref_cliff.png`、`crop_ours_cliff_now.png`、`crop_cliff_tri_vs_uv0.png`、`crop_atlas_D_vs_ExtraD.png`。日志 `tmp/cmp/shot_*.log`、`tmp/cmp/refl_probe.log`。

**1) 补丁 A 无效（结论：不生效，退路见下）**

| 量 | editor（补丁 A 后） | editor（补丁 A 前） | player（当前 exe） |
|---|---|---|---|
| water_near (orig 机位) | **143.67** / 9.28 / R−B −59.75 | 143.67 | **173.46** / 9.49 / −44.82 |
| water_far  (orig 机位) | **102.02** / 9.97 / −69.61 | 102.02 | **132.28** / 9.05 / −71.51 |

- editor 与补丁前**逐位相同**，player 与旧 `nat_Bx4_orig` 一致（173.48/132.29）⇒ 差值仍是 −29.8 / −30.3 lum，**一个像素都没动**。BakeryLit 面同样 0.000% 变化（`ed_clean_1` vs `ed_pA_1` maxdiff=0）。
- `BReflProbe` 三次运行一致：diffuse 白球 (45.1,58.4,85.0) ⇒ ambient SH 工作；两个金属球恒 (4.0,4.0,4.0)、全帧 maxpx=5.0 ⇒ **反射恒黑**；`DynamicGI.UpdateEnvironment()` 前后、`QueuePlayerLoopUpdate()`+Sleep 泵 40 帧后数字**完全不变**；`ReflectionProbe.RenderProbe()` 返回 **id=-1 且 texture=null**；`Camera.RenderToCubemap` 能渲（baked +Y (140.5,186.5,217.0)），但设 `defaultReflectionMode=Custom` + `customReflection` 后金属球**仍然全黑**。
- 判因：2020.3 batchmode 的 `Camera.Render()` **根本不绑 `unity_SpecCube0`**，所以 DynamicGI / RenderProbe / Custom cube 三条 editor 路都堵死。退路只剩：① 接受 editor water 只作诊断、parity 只认 exe；② 修法 B（`ExAstris/Water` 不读 `unity_SpecCube0`，改采 `_EnvPano` + 显式 ambient）——在我域内但会改观感，需重标 water 基线（player 现值 water_near 146/180/191、water_far 90/142/161），**没做**。

**2) 崖壁 R−B 缺口：先判因，再看雾能拉多少**

参考目标（`tmp/ref_emu/emu_ref2.png` 1920x1080，同一归一化框）：`ref2_cliff_frozen` (900,200,1300,500) = rgb (85.0,107.4,131.6)、**lum 103.47 / std 35.60 / R−B −46.52**；`ref2_cliff_wide` (820,240,1400,560) = 99.00 / 37.88 / −46.02；子块 hi/mid/lo = 102.94/28.98/−48.06、98.96/37.15/−48.98、107.80/43.31/−43.59。参考图目视：蓝灰岩体 + 只在水平棱线上有细亮黄绿条 + 左侧白色瀑布（所以 std 高、p95 179，不可直接比）。

我方 cliff 框像素分解（`nat_b1_shot.png`，整体 69.36 / −24.33）：`rb<=-20` 冷像素占 **70.5%**（R−B −34.0）、`rb<=-40` 占 21.5%（−44.2，已接近参考）、`rb>0` 暖/khaki 像素占 **13.4%**（R−B +14.9）、khaki 定义 (R>B+10 & G>B+10) 占 10.9%。

贴图实测 `T_Rock_HLOD_05_Rock_HLOD_FullFac_D.orig.png`：lime 占 **17.7%**、rgb (162,187,91)、R−B **+71**；非 lime 岩石像素 (108.7,114.1,122.7)、R−B **仅 −14.0**。⇒ **贴图岩石本身并不蓝**，渲染里的 −34 全部来自蓝色光照；参考的 −46 靠“把贴图改蓝”是达不到的（也违反红线）。

雾扫（editor，start 机位，post 默认组）：

| 案例 | 参数 | cliff lum | std | R−B | mean rgb |
|---|---|---|---|---|---|
| f0 基线 | 0.00028 | 70.08 | 17.06 | −24.34 | 58.8/72.1/83.1 |
| f1 | FOG 0.0012 | 76.66 | 16.22 | −25.71 | 64.8/78.8/90.5 |
| f2 | FOG 0.002 | 87.31 | 17.12 | −27.02 | 74.9/89.5/102.0 |
| f3 | FOG 0.003 | 102.41 | 21.00 | −27.29 | 89.9/104.6/117.2 |
| f4 | FOG 0.002 + FOGC 0.55,0.73,0.85 | 83.63 | 15.98 | −34.85 | 66.3/87.0/101.2 |
| **f5** | **FOG 0.0028 + FOGC 0.55,0.73,0.85** | **93.41** | 17.48 | **−40.93** | 72.3/97.7/113.2 |

- **f5 ≈ 参考的 90%（R−B −40.9 vs −46.5、lum 93.4 vs 103.5）**，且近景没被破坏：deck_near 61.50→61.51、deck_mid 85.10→85.16、apron 66.69→66.71、deck_far 92.63→93.02、stationwall 92.55→93.15、train 64.91→66.26（cliff 在 267–307 m，`EXA_PIXPROBE` 三点实测）。
- 物理校核（指数平方 `f=1-exp(-(d·ρ)^2)`，d≈280 m）：ρ=0.0022 → 280 m 处 28%、60 m 处 1.4%、20 m 处 0.2% ⇒ 这个量级的雾天然只动远景，近景天然不动。
- `sky` 框 std 15.21→4.78 是框右下角那块崖壁被雾化（天空本体没变，`crop_sky_f0_vs_f5.png` 已确认），雾只作用于几何、skybox 不吃场景雾。
- **但雾不解决根因**：缺口的主要来源是 13.4% 的 khaki 像素被 `_FFBGreenDesat` 拉到中性（R−B≈0）。雾是把整个画面推向大气色，属于“绕过去”，不是“修好”。

**3) 崖壁 uv 能不能救（诊断结论：救不回来，triplanar 必须留）**

- 导出 bin（EXMS）真实布局：16B 头 + pos f32x3 + norm f32x3 + **uv0 f32x2 + uv1 f32x2**（每顶点 16B）+ idx u4（末尾 16B 对齐 + padding）。`MS_Rock_HLOD_05_Rock.bin` 140564 B / vc 2959 / tri 1848。
- **uv1 与 uv0 数值完全相同**（tri area 0.000392 完全一致）⇒ 网格只有**一个** uv 通道，PixelProbe 报的 `uv2=2959` 是复制品，**没有独立的 Bakery page UV**。
- uv0 性质：范围恰好 [0,1]×[0,0.9956]、73–78% 顶点唯一、**没有零面积 uv 三角形**；对位置平面拟合 **R² 仅 0.005–0.06** ⇒ 不是平面投影/包围盒归一化，是一张**真展开（unwrap）**被整体压进 0..1。cluster 包围盒 435.5×516.4×448.9 m（HLOD_05）/1268×1332×1437 m（HLOD_01）/390×797×647 m（HLOD_07）⇒ **一张 tile 覆盖整个 cluster**（≈0.5–1.4 px/m）。
- uv0 与贴图**不是“缩放错”，是整体不匹配**：uv 三角形栅格化后只有 **11.3%** 落在贴图 alpha>128 的实心区（贴图实心占 10.2%，而三角形覆盖了 0..1 方块的 72.2%）；均匀缩放扫描（s=0.10–1.10，pivot 0 与 0.5）最好只到 **42.4%（s=0.18）** ⇒ **没有任何常数缩放能救回正确映射**。通道换也没得换（uv1==uv0）。
- 贴图本身是**可平铺材质图**，不是 atlas：`…_FullFac_D` 512² 实心 10.2%（alpha 是掩码，“islands on white” 是 alpha 造成的误读）、lime 17.7%；`…_FullFac_Extra_D` 256² **100% 不透明**（全覆盖 bake，rgb mean 49/58/66 偏暗）。
- 反证实验（已完整回退）：69 个 `M_Rock_HLOD*.mat` 备份到 `tmp/cmp/tri_backup/` 后把 `_TriScale` 改 0，出图 `ed_uv0_1.png`：cliff **91.57 / 19.94 / −38.91**，目视是 **20–40 m 的大片绿斑 + 发白**（与旧记录的 lime 13.69% 一致）⇒ DEVLOG 早先“网格 uv 是坏的、triplanar 必须留着”的结论**成立**。
- 原包没有 HLOD 的未合并源网格：69 个 `MS_Rock_HLOD_*` bin 与 69 个 `_TriScale: 8` 材质一一对应（另有 `_T2` 变体）。

**结论**

1. **补丁 A 不生效**，且原因比“没调用”更深：batchmode 的 `Camera.Render()` 不绑 `unity_SpecCube0`，所以 DynamicGI / RenderProbe / Custom cubemap 三条 editor 路全部无效。editor↔player 水面差（−29.8/−30.3 lum）**在 editor 侧无解**；要闭环只能走修法 B（Water 不读环境探针），那是观感改动、需主线程点头 + 重标。
2. **雾能拉回大部分蓝灰**：f5（`EXA_FOG=0.0028` + `EXA_FOGC=0.55,0.73,0.85`）让 cliff 从 −24.34 → **−40.93**、lum 70.08 → **93.41**（参考目标 −46.52 / 103.47），近景 4 个框变化 ≤0.05 lum、train +1.35。这是一条**有物理依据**（280 m 处 40% 大气透视）、**不动近景**的路，但它是“绕过去”不是“修好”，且出货要写进 .mat 或改共享文件（见补丁说明）。
3. **uv 救不回来**：uv0 是一张被归一化的 unwrap（0..1 覆盖 400–1400 m），与可平铺材质图不匹配（只有 11% 落在实心区、常数缩放最好 42%），没有第二个通道可换，原包也没有未合并源网格。triplanar 必须留着。
4. khaki 斑块的**真正根因**是：可平铺贴图里 17.7% 的 lime 像素被 triplanar 撒到朝向不朝上的面片，再被 `_FFBGreenDesat` 拉到中性。参考里绿色只出现在朝上的棱线上 ⇒ 运行期着色器层面有据可查的修法是“**只让 y 朝上的投影保留绿**”（`_TriScale` 路径里按 `wn.y` 或 `saturate(n.y)` 给 green 做 mask），不需要改任何贴图。**这是提案，没实施。**

**给别人留的坑**

1. **ENV 旋钮会落盘**：`ShowScene.PushEnvToMaterials()` 写的是 `sharedMaterial`，跑完 editor 会把值**持久化进 `Assets/GenMats/*.mat`**（本轮 f 系列污染了 90 个 .mat 的 `_ExaFogDensity/_ExaFogColor`）。任何带 `-Extra` 的 editor A/B 之后，**必须**核对 `grep -h "_ExaFogDensity: " Assets/GenMats/*.mat | sort | uniq -c`；标准值 = 0.00028 + (0.72,0.79,0.88)，现已全部还原并用 `ed_clean_1.png` 逐位对比（maxdiff=0）验证。
2. **player 不吃 `EXA_FOG`/`EXA_FOGC`**：`ExaSceneRuntime` 的 `Shader.SetGlobalFloat` 被 170 个 .mat 的序列化值遮住。要出货必须 build 时给 `EXA_FOG`（`BuildMapScene2.ApplyEnvDefaults()` 会写进 .mat），或逐 .mat 改。
3. **`_ExaFogColor` 在共享文件里写死**（`BuildMapScene2.cs` 约 1578 行 `new Color(0.72f,0.79f,0.88f,1f)`），不吃 `EXA_FOGC` ⇒ 蓝雾色只能改共享文件或改 .mat。
4. 网格 uv 的“坏”不是零值/缩放/通道错位，而是**归一化 unwrap 配可平铺贴图**；谁再提“用网格 uv 就好了”，先看 `ed_uv0_1.png` 和 11.3% 这个数。
5. 文件格式坑：导出 bin 里**有两套 uv**（uv0/uv1 各 f32x2），只按一套解析会把 uv1 当成索引 → 索引变成天文数字（我踩过）。
6. `b_shot_ed.ps1` / `b_play_env.ps1` 的 `-File` 在 bash 里必须用**正斜杠**；`b_shot_ed.ps1` 默认后处理是 tuned 组（0.27/0.11/0.92/2.1/0.10/0.55），parity 必须显式传默认组（0.55/0/0.86/1.2/0/0）。
7. `tmp/cmp/tri_backup/`（69 个 .mat）和 `tmp/cliff_recolor_backup_20261205/`（138 张调色贴图）都还在，别当垃圾删。

**补丁说明（请主线程应用，我没动共享文件）**

- 文件：`D:\tools\test\scene\proj\ExportedProject\Assets\Editor\BuildMapScene2.cs`，`ApplyEnvDefaults()` 里约 1578 行
  `if (m.HasProperty("_ExaFogColor")) m.SetColor("_ExaFogColor", new Color(0.72f, 0.79f, 0.88f, 1f));`
  改成吃 env 旋钮：
  ```csharp
  if (m.HasProperty("_ExaFogColor"))
      m.SetColor("_ExaFogColor", HasEnv("EXA_FOGC")
          ? ParseColor(EnvStr("EXA_FOGC"), new Color(0.72f, 0.79f, 0.88f, 1f))
          : new Color(0.72f, 0.79f, 0.88f, 1f));
  ```
  （`ParseColor` 若不存在，按 `ShowScene.ParseVec` 同风格加一个 "r,g,b" 解析；`EnvFloat` 的等价物已有。）
- 预期：`EXA_FOG=0.0028 EXA_FOGC="0.55,0.73,0.85"` 打包后，exe 的 cliff 框 R−B 从 −24.3 落到 ≈−41、lum ≈93（editor 已实测 f5），近景 4 框 Δ≤0.05 lum。
- 若采纳：`_ExaFogDensity` 的默认值也要从 0.00028 提到 0.0028 才能“默认生效”（那是观感决策，等你定）；只改颜色常量不吃 env 的话 fog 密度仍是 0.00028，等于没改。

**下一步**

1. 主线程定调：cliff 的蓝灰是接受 f5 这种“大气透视”（需要上面那条补丁 + 改 `_ExaFogDensity` 默认值），还是接受现状（−24.3，贴图岩石本身 −14 的暖色）。
2. 若要做 khaki 的根治：在 `ExAstrisBakeryLit.shader` 的 triplanar 路径里给 green 加“仅 y 朝上”的 mask（不动贴图、不动网格），我先出 editor A/B 数字再报。
3. editor↔player 的水面 parity 只能走修法 B（Water 改采 `_EnvPano`），需要重标基线，等排期。

## 2026-12-05 22:25  雾出货在 exe 里生效：cliff lum 70.06→93.40、R−B −24.34→−40.94（editor f5 复现到 0.01）

**做了什么**：

- 未改任何共享文件、未改贴图。`BuildMapScene2.ApplyEnvDefaults()` 的改动（主线程已落盘）实测生效：默认 `_ExaFogDensity=0.0028`、默认 `_ExaFogColor=(0.55,0.73,0.85)`，两者都吃 env。
- `build_a.ps1 -Tag fog01`（92 s，`materials=176`，`placed=1506 missing=10`）→ `pack_a.ps1 -Tag fog01`（32 s，`result=Succeeded bytes=482424318 errors=0 warnings=0`）→ exe 原生实拍 4 机位，**不设** `EXA_FOG/EXA_FOGC`，走新默认。
- 出图先 `norm_shot.py <src> <dst>`；新增统计脚本 `tmp/cmp/fog01_report.py`（打印下表、写 `fog01_stats.json`、切 crop）。

**证据**：

命令（逐机位）：

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File D:\Desktop\ExAstris\tmp\cmp\build_a.ps1 -Tag fog01
powershell -NoProfile -ExecutionPolicy Bypass -File D:\Desktop\ExAstris\tmp\cmp\pack_a.ps1  -Tag fog01
powershell -NoProfile -ExecutionPolicy Bypass -File D:\Desktop\ExAstris\tmp\cmp\b_play_env.ps1 -Tag fog01_start -Wait 22 -EnvSpec "EXA_SHOT=D:/Desktop/ExAstris/tmp/cmp/nat_fog01_start.png;EXA_SHOTAT=14"
# orig / sky / ind 另加 EXA_PLAYERCAM=-1138.6,-55,143,180,30 / ...180,-3 / -1100,-58.5,52,165,30
```

构建日志：`[RT2] textures=651 materials=176 meshes=350 placed=1506 missing=10 noMat=0`；`[RT2] lightmaps entries=2112`；`[RT2] lm pages=48`；`[RT2] lightmap pages reimported=24`。

原生 2560×1566（f=1504.13）before → after：

| 框 | before lum/std/R−B | after | Δlum |
| --- | --- | --- | --- |
| cliff | 70.06 / 16.85 / −24.34 | **93.40 / 17.32 / −40.94** | +23.34 |
| deck_near | 61.52 / 13.87 / −45.37 | 61.53 / 13.87 / −45.38 | +0.01 |
| deck_mid | 85.11 / 9.35 / −48.53 | 85.17 / 9.35 / −48.57 | +0.06 |
| apron | 66.68 / 12.63 / −45.33 | 66.70 / 12.63 / −45.34 | +0.02 |
| deck_far | 92.73 / 19.71 / −38.05 | 93.12 / 19.25 / −38.43 | +0.40 |
| stationwall | 93.36 / 38.93 / −21.33 | 93.97 / 38.55 / −21.91 | +0.60 |
| train | 64.83 / 40.44 / −9.99 | 66.17 / 40.45 / −11.44 | +1.34 |
| sky | 145.73 / 15.27 / −34.73 | 147.87 / 5.16 / −36.08 | +2.14 |

- start 整帧：79.67 / 33.83 / p95 151.61 / R−B −31.79 → 85.09 / 33.72 / **p95 151.61** / −35.54。
- orig 机位：`water_near` 173.46 / 9.49 / −44.82 → **逐位相同**；`water_far` 132.28 → 132.31；`plaza_top` 77.55 → 79.13；`cliff_dark` 16.18 不变；整帧 98.93 / 56.99 / p95 188.26 → 99.42 / 56.68 / 188.26。
- sky 机位：`sky_up` 147.44 → 150.04（std 18.42→7.41，框含远山）、`cliff_big` 55.08 → 86.80、`plaza_deck` 53.43 → 54.30、`dark_ground` 20.49 → 20.60、`pillar` 69.97 → 77.41；整帧 72.07 → 89.76。
- ind 机位：`ifloor` 46.70 → 46.74、`iwall` 90.49 → 90.52；整帧 58.12 → 58.18。
- 参考 `emu_ref2.png`：cliff 框 103.47 / 35.60 / −46.52，wide 框 99.00 / 37.88 / −46.02（std 含白色瀑布，不可直接对标）。当前到参考 lum/R−B 的 ~90%。
- 图：`tmp/cmp/nat_fog01_{start,orig,sky,ind}.png`；`tmp/cmp/crop_fog01_{cliff,water_near,cliff_big,ifloor}_ab.png`；数字 `tmp/cmp/fog01_stats.json`。

`.mat` 分布（`Assets/GenMats`，构建后统计）：

- `_ExaFogDensity=0.0028` **161** 个；`=0.00028` **9** 个；`=0` **0** 个；无该属性 6 个。新雾色 (0.55,0.73,0.85) 161 个，旧色 9 个（同一批）。
- 9 个没被重写的：`M_RailwayStation_1_001_T4M`、`M_RailwayStation_1_002_T4M`（T4M splat 分支在 `BuildMapScene2.cs:1198` 直接 `continue`，走不到 `ApplyEnvDefaults()`）；`DefaultMaterial`、`M_C01_POI_RailwayStation_1_BoxFog_01/02`、`..._Object_Light_01`、`..._Sky_001`、`M_C01_SkyCube_Fog_002_01`、`M_C01_Station_Billboard_002`（Triplanar，shader 无 `_ExaFog*` 属性，序列化里的 0.00028 是孤儿数据；这些材质本来就不吃大气雾）。
- 另有 4 个 Cloud 材质（`M_C01_Clouds_001_01` 等）在 `BuildMapScene2.cs:1141` 提前 return，无雾属性；场景引用为 Object_Light 17 节点 / Billboard 21 / Sky_001 1 / DefaultMaterial 1，近距或自发光，实拍未见差异。
- `_TriScale` 复核：69 个 `8`、95 个 `0`，与构建前一致；138 张崖壁贴图 md5 **138/138** 与 `.orig.png` 相同（mismatch=0）。

**结论**：成。exe 的 cliff 框数字与 editor f5（93.41 / 17.48 / −40.93）对到 ±0.01/0.03，证明"把默认值写进 .mat"这条出货路径成立；近景 4 框 Δ≤0.06、deck_far +0.40、stationwall +0.60、train +1.34，与 editor 预测逐项一致；水面逐位相同、室内 +0.06，没有把别的东西弄坏。相对参考还差一档：lum 93.4 vs 103.5、R−B −40.9 vs −46.5，std 17.3 vs 35.6 —— 参考的高 std 主要来自瀑布高频，**雾只能补色调、补不了局部反差**，khaki 的根治仍在 shader（triplanar 的 y-up mask）。

**给别人留的坑**：

- `norm_shot.py` 是 `src dst` 两参数；批量时别只传 2 个文件，否则第二张会被第一张覆盖（本轮踩过一次，已重拍）。
- start 机位的 cliff 框右下角含天空/远山，雾一开 std 从 15.3 掉到 5.2，不要拿这个框的 std 当"雾变差"的证据。
- 0.0028 在 >1 km 的远景上接近全雾（shader 是 `1-exp(-(d*k)^2)`，1463 m 时 f≈1.0）：任何从 1 km 外看整图的 editor 预览都会被糊平，调 carve/全景时记得显式 `EXA_FOG=0.00028` 或拉近相机。
- 2 个 T4M 地形材质是 BakeryLit（真会雾）却因 `continue` 没被写；若以后要它们也吃雾，得把 `ApplyEnvDefaults(m)` 挪到 T4M 分支之前（共享文件，未改）。

**下一步**：若要缓和"远景偏奶蓝"，建议折中 `_ExaFogDensity=0.0022`（editor 测得 0.0020 是 83.63 / −34.85、0.0028 是 93.41 / −40.93，cliff 会落 ~89 / −38，仍远好于现状 −24.3）；未改默认，等定调。

## 2026-12-06 09:55  原版 HeightFog 三层 + Trilight 环境光：按 SMOL-V 解码结果实现，实拍判定"原版参数在 c01 场景里更远"

目标：把手标的单指数雾 + per-material 半球环境光换成原版 8 个 fog 全局量（三层）与 level0 Trilight，并**用 exe 实拍判定是否更接近参考**。实现走 player 侧（不改 `.mat`），因为 8 个量本来就是全局量。

**命令**（改 `Assets/Shaders/ExAstrisBakeryLit.shader` + 新增 `Assets/Scripts/PC/ExaFogRuntime.cs` 后）：

```
powershell -NoProfile -ExecutionPolicy Bypass -File D:/Desktop/ExAstris/tmp/cmp/pack_a.ps1 -Tag fog5
powershell -NoProfile -ExecutionPolicy Bypass -File D:/Desktop/ExAstris/tmp/cmp/b_play_env.ps1 -Tag <t> -Wait 22 -EnvSpec "EXA_FOGMODE=1;EXA_AMB=1;EXA_AMBSCOPE=1;EXA_SHOT=D:/Desktop/ExAstris/tmp/cmp/nat_<t>.png;EXA_SHOTAT=14"
python tmp/cmp/norm_shot.py nat_<t>.png n_<t>.png ; python tmp/cmp/b_regions.py start n_<t>.png
```

只跑 `pack_a.ps1` 就够（约 25 s，`result=Succeeded errors=0`）；**不要跑 `build_a.ps1`**，否则 `Assets/GenMats/**.mat`、`Assets/LMA`、场景会被重写 60 万行，而本轮不需要。

**实现**（`ExAstrisBakeryLit.shader` 内 `ExaFogApply()`，第 282 行起；旧单指数路径保留在 `_ExaFogMode<=0.5`）：

- 8 个裸 uniform（不进 `Properties`）：`_FogParams1/2/3`、`_FogColorAndOpacity1/2/3`、`_FogDirAndPow`、`_FogClearPar`；另加 `_MainLightColor`。
- 开关：`_ExaFogMode`(0 旧单指数 / 1 解码三层 / **2 消光读法=出货默认**)、`_ExaFogComp`(0 加法 / 1 lerp)、`_ExaFogWOff`、`_ExaFogL1`(smoothstep/pow)、`_ExaFogK`、`_ExaFogDirOn`、`_ExaMainLight`、`_ExaFogScale`、`_ExaFogSrgb`、`_ExaAmbMode`、`_ExaAmbScope`、`_ExaTri*`。
- env 旋钮：`EXA_FOGMODE / EXA_FOGCOMP / EXA_FOGWOFF / EXA_FOGL1 / EXA_FOGK / EXA_FOGDIRON / EXA_MAINLIGHT / EXA_MLCOL / EXA_FOGSCALE / EXA_FOGSRGB / EXA_FOGPROFILE=day|night / EXA_FOGP1..3 / EXA_FOGC1..3 / EXA_FOGO1..3 / EXA_FOGFAR / EXA_AMB / EXA_AMBSCOPE / EXA_AMBI / EXA_TRISKY|TRIEQ|TRIGR`。
- 环境光：解析分支 `(_LMConst>0.5 || rectDegenerate>0.5)` 且非 `_Indoor` 时走 Trilight 三段插值；**烘焙页分支不动**（Bakery 页已含天空/间接光，再加会双计）。
- 三层按解码结构写：层 2/3 `c=clamp((h-F.y)/(F.x-F.y))`、`p=exp2(log2(c)*F.z)`；层 1 `clamp(1-h/F1.x)*clamp(1-h/F1.y)` → `1+C1.z*(smoothstep01(c)-1)` 作乘子；`h=posWS.y+WorldOffset.y`；`F1.w/F2.w/F3.w/C1.w` 是死参数不实现；方向雾 `0<D.w` 才生效（c01 日间 `.w=0`，整段跳过）。
- `_MainLightColor` 由 C# 推**非零**太阳色 `(0.55,0.52,0.48)`（ML.x≠ML.y），避免除零。

**实拍数字（start 机位，2560×1566，f=1504.13，lum/std/R−B）**

| 框 | 现状基线 mode0 | 原版解码 mode1（加法） | 本方案 mode2（出货默认） | 参考 |
| --- | --- | --- | --- | --- |
| cliff | 93.40/17.32/−40.94 | **137.56**/20.64/**−58.65** | 100.48/22.58/−48.02 | 103.47/35.60/−46.52 |
| deck_near | 61.53/13.87/−45.38 | 119.13/10.69/−122.05 | 61.52/13.83/−45.85 | — |
| deck_mid | 85.17/9.35/−48.57 | 137.67/8.07/−102.09 | 84.96/9.26/−49.68 | — |
| apron | 66.70/12.63/−45.35 | 123.59/10.00/−116.78 | 66.68/12.59/−45.93 | — |
| deck_far | 93.12/19.25/−38.43 | 142.87/14.88/−91.76 | 92.38/19.37/−40.79 | — |
| stationwall | 93.97/38.55/−21.91 | 137.01/14.99/−81.24 | 93.27/38.93/−24.94 | — |
| train | 66.17/40.45/−11.44 | 118.05/42.15/−101.28 | 64.86/39.97/−15.75 | — |
| sky | 147.87/5.16/−36.08 | 148.43/3.47/−35.11 | 147.25/8.12/−36.58 | — |
| 整帧 | 85.09/33.72/p95 151.61/−35.54 | 136.24/24.51/**p95 185.41**/−89.16 | 87.55/34.79/**p95 151.61**/−38.53 | — |

| 其它机位 | 现状 | mode1 | mode2 |
| --- | --- | --- | --- |
| sky 机位 sky_up | 150.04 | 150.38 | 149.24 |
| sky 机位 cliff_big | 86.80/−47.13 | 150.60/−62.76 | 105.04/−53.18 |
| ind ifloor | 46.74/−7.57 | 97.98/−116.30 | 46.74/−8.43 |
| ind iwall | 90.52/−20.85 | 139.94/−87.53 | 90.36/−21.84 |
| orig water_near | 173.46/−44.82 | 175.91/−45.88 | 173.50/−44.86 |

**结论：换成"原版 8 个量 + 解码结构"后画面更远，不是更近。**

- 原版解码（mode1）把整帧推到 136.24、p95 185.41（天空整片削顶），近景 5 m 的 deck 从 61.5 变 119.1、R−B 从 −45 变 −122；室内 ifloor 97.98。**任何一框都比现状离参考更远**（参考 cliff 103.47/−46.52，mode1 是 137.56/−58.65）。
- 原因（按证据排序）：① 解码出的层 2/3 **没有距离项**，只有高度项；c01 日间 `F2=(0,−643.5,4)` 把站体放在 `c=0.91`、`p=0.69`，即**全场景（含 5 m 近景与室内）统一 69% 雾**；② 合成是**加法** `out=lit+fog*%552`，`%552` 还没追到，纯加法直接过曝；③ 原版雾色是线性值 `(0.231,0.364,1.0)`，加法叠上去 R−B 立刻 −122；④ 层 1 在 c01 日间是**恒等乘子**（`c=1 → smoothstep=1 → factor=1`），一点也救不回来；⑤ 原版 chunk 的世界 Y 基准（`WorldOffset.y`）我们不知道——把 `EXA_FOGWOFF=-600` 一拉，雾直接归零（cliff 108.31/−19.72），说明这套式子在我们坐标系里是**开关式**而非渐变式。
- 因此**没有"用原版值硬上"**：出货默认取 `EXA_FOGMODE=2`（同一批原版数值，但把 `C2.w/depth` 读成消光系数、加上距离项），cliff 100.48/−48.02（对参考差 3.0 lum / 1.5 R−B，对基线改善 7.1 lum / 7.1 R−B），近景 Δlum ≤0.01、室内 Δ0.00、整帧 p95 151.61 不变（不过曝）。

**A/B（4 个开关）**

- 层 1 曲线 smoothstep vs 纯 pow：**完全同像素**（c01 日间 l1=1，三条实拍逐位同值 119.13/137.56）。这两个旋钮在 c01 日间无意义。
- K=C1.z vs C1.w：**只有 C1.z 能被读**（解码证实 C1.w 在 program 里从不 load），不存在 A/B，直接用 0.896。
- 方向雾开/关：c01 `_FogDirAndPow=(1e7,1e7,0,0)`，`.w=0` → 解码分支整段跳过；`EXA_FOGDIRON=1` 也无像素差。**默认关，与原版一致**。
- `_MainLightColor` 推/不推：唯一消费者在方向雾分支内，同样无像素差（实拍同值）。但**必须推非零**，否则 `1/(ML.x-ML.y)` 除零。

**height 方向 / depth-far 读法**

- 高度方向：解码式 `(h-F.y)/(F.x-F.y)` 在 c01 日间是"**越高越浓**"（F.x=0 是满值端、F.y=−643.5 是零端）。站体高度已饱和（c=0.91），方向差异被 `p^4` 压得很小；真正的问题是没有距离项，方向不是主因。
- depth/far 读法：夜间合成测过（`EXA_FOGPROFILE=night`，日间机位）：`att=(far−d)/(far−depth)` → 近处（<40 m）全雾、远处清晰（deck 52.90、cliff 108.29）；`att=(d−depth)/(far−depth)` → 远处全雾、近处清晰（cliff 52.69/−61.97）。**前者明显违背物理（前景糊、远山清楚），后者才像夜雾**；而 `depth/far` 在解码结构里其实是**死参数**（F2.w/F3.w 从不 load），这个 A/B 只对"我方读法"有意义。

**回归**

- 崖壁荧光绿：`lime 0.00%`；`green 2.04%`（基线同框 6.58%，本方案把黄绿压成蓝灰，不是绿回潮）。
- `.mat`：`_ExaFogDensity` 0.0028×161、0.00028×9（未变）；`_TriScale` 8×69、0×95（未变）；本轮只跑 pack，没跑 build。
- 贴图：`checked=138 mismatches=0`。
- 水面 `water_near`：173.46→173.50（+0.04；水面走 Standard，反射了变亮的崖壁，不是雾）。mode1 下 +2.45，同样是反射。
- 室内：ifloor Δ0.00、iwall Δ−0.16。

**坑**

- **每个新包的第一帧不可信**：pack 后第一次实拍给 121.81/−119.91，之后稳定在 119.13（shader 变体/贴图流送未热）。数字取第二次以后。
- `import b_table` 会在导入时跑它自己的旧帧表，刷一屏噪音；只用 `b_table.frame()` 时忽略即可。
- Trilight 全量（`EXA_AMBSCOPE=0`）会把近景从 61.5 打到 102.6：原版 ×1.26 比我方半球亮 2.7 倍，**必须限定到 HLOD 岩石路径**（`ffb>0.5`）才不破坏已验收的近景。
- `EXA_AMBI=1.40` 可把 cliff 再抬到 105.38/−47.36（更贴参考 lum），但那是拟合另一台相机，默认仍用原版 1.26。

**下一步**

- 要真正复刻原版，缺三样：`%552`（加法合成里的乘子）、`WorldOffset.y`（chunk 世界 Y 基准）、原版 chunk 的高度换算——任一未知，这套式子在站体上要么全雾要么零雾。
- 夜景 `_1_05` 只验证了趋势，没跟原版夜拍对齐（`tmp/ref_emu` 无夜间同机位帧）。

图：`tmp/cmp/nat_dd_start.png`（mode1）、`tmp/cmp/nat_ship_start.png`（mode2 出货）、`tmp/cmp/nat_ship_ind.png`。


## 2026-12-06 10:35  崖壁采样 A/B：uv0 实测更远（整墙放大糊成条纹），默认保留 triplanar，新增 `EXA_ROCKTRI` 开关

**做了什么**

- `Assets/Shaders/ExAstrisBakeryLit.shader`：新增**裸 uniform** `float _ExaRockTri;`（第 140 行区，**没进 Properties**，所以全工程 2561 个 `.mat`（含 `Assets/GenMats` 176 个）里 `_ExaRockTri` 出现 0 次，不会盖掉 `SetGlobal`）。triplanar 分支改为：
  - `float triScale = _ExaRockTri >= 0.0 ? _ExaRockTri : _TriScale;`
  - `float ffb = _TriScale > 0.0 ? 1.0 : 0.0;` ← **压绿门控从“当前采样路径”解耦，改成“这块材质本来是岩石 FullFac”**（按作者写死的 `_TriScale`）；`triplanar` 的 `if` 与 `posWS/_TriScale` 全部换成 `triScale`。
  - 因此 `EXA_ROCKTRI=0` 时：采样走网格 uv0，但 `_FFBGreenDesat`/`_FFBGreenKnee`/`lmTint` 去色/Trilight scope 仍然生效（参数一个没改）。默认 `-1` 时 `triScale==_TriScale`、`ffb` 表达式等价 → 与改前逐像素一致。
- 新增 `Assets/Scripts/PC/ExaRockTriRuntime.cs`（`[RuntimeInitializeOnLoadMethod(AfterSceneLoad)]` + 每帧 `Shader.SetGlobalFloat("_ExaRockTri", v)`），env `EXA_ROCKTRI`：不设/负 = −1（沿用材质），`0` = 强制 uv0，`>0` = 强制该平铺米数。附带 `#if UNITY_EDITOR [InitializeOnLoad]` 兜底推 −1，避免裸 uniform 在 editor 里默认读 0 把预览静默切成 uv0。
- **没跑 `build_a.ps1`**：本轮只改 shader + 新增 C#，场景/材质/数据表都不需要重生成；`pack_a.ps1` 会重新编译脚本并打进 shader。实测 `pack_exit=0`、`result=Succeeded errors=0 warnings=0`（62 s）。这样也避开了“一次 build 重写 62 万行”。两臂共用**同一个 exe**，只换 env —— 排除了构建方差。

**证据**

```
powershell -NoProfile -ExecutionPolicy Bypass -File D:/Desktop/ExAstris/tmp/cmp/pack_a.ps1 -Tag rt1
# 基线臂（不设 EXA_ROCKTRI）
... b_play_env.ps1 -Tag rt1b_<pose> -Wait 22 -EnvSpec "EXA_PLAYERCAM=<...>;EXA_SHOT=.../nat_rt1b_<pose>.png;EXA_SHOTAT=14"
# uv0 臂
... -EnvSpec "EXA_PLAYERCAM=<...>;EXA_ROCKTRI=0;EXA_SHOT=.../nat_rt1u_<pose>.png;EXA_SHOTAT=14"
python tmp/cmp/norm_shot.py nat_rt1u_<pose>.png n_rt1u_<pose>.png
python tmp/cmp/b_regions.py <pose> n_rt1u_<pose>.png
python tmp/cmp/b_rocktri.py n_rt1b_start.png n_rt1u_start.png      # 新脚本：lime/green/khaki + 整帧
```

player 日志证据：`[ROCKTRI] _ExaRockTri=-1 (material _TriScale, shipped default)` / `=0 (FORCE mesh uv0)` / `=8 (FORCE triplanar tile metres)`。

start 机位（2560×1566，f=1504.13，lum/std/R−B，权重 0.2126/0.7152/0.0722）：

| 框 | 基线（triplanar） | uv0 | Δ | 参考 |
| --- | --- | --- | --- | --- |
| cliff | **100.48 / 22.58 / −48.02** | 96.16 / 24.52 / −50.76 | −4.32 / +1.94 / −2.74 | 104.40 / 35.42 / −46.52（旧表 103.47 是 0.299 权重） |
| 整帧 | 87.55 / 34.79 / p95 151.6 | 86.21 / 34.43 / p95 152.7 | −1.34 / −0.36 / +1.1 | — |
| deck_near | 61.52 / 13.83 / −45.85 | 逐位相同 | 0 | — |
| deck_mid | 84.96 / 9.26 / −49.68 | 逐位相同 | 0 | — |
| apron | 66.68 / 12.59 / −45.93 | 逐位相同 | 0 | — |
| deck_far | 92.38 / 19.37 / −40.79 | 逐位相同 | 0 | — |
| stationwall | 93.27 / 38.93 / −24.94 | 逐位相同 | 0 | — |
| train | 64.86 / 39.97 / −15.75 | 64.98 / 40.06 / −15.60 | +0.12（反射到崖壁） | — |
| sky | 147.25 / 8.12 / −36.58 | 146.93 / 9.72 / −36.88 | −0.32 | — |

占比（cliff 框）：基线 lime **0.00%** / green **2.04%** / khaki 0.00%；uv0 lime **0.00%** / green **2.04%** / khaki 0.00%（**一模一样**：压绿补丁在 uv0 下确实还在生效，没有把荧光绿放回来）。

sky 机位：`cliff_big` 105.04/22.97/−53.18 → **98.92/24.43/−59.76**；`sky_up` 149.24→149.04；`pillar` 91.58→90.01；`plaza_deck` 53.90→54.08；`dark_ground` 21.78→21.83。
orig 机位：`water_near` 173.50、`water_far` 132.29、`plaza_top` 77.04、`cliff_dark` 16.71、`train_side` 130.18 —— **五个框全部逐位相同**（这机位崖壁不在框里）。
ind 机位：`ifloor` 46.74、`iwall` 90.36 —— 逐位相同。

“std 涨了但更糊”的定量证据（cliff 框）：1.5 px 高斯高通残差 std **6.06 → 4.66（−23%）**；4×64 低频格均值 std 17.16 → 17.70（+3%）。即 uv0 的高 std 来自**大尺度涂抹**，不是岩石细节。

图：`tmp/cmp/rocktri0_rt1u_{start,orig,sky,ind}.png`（uv0 臂去 chunk）、`tmp/cmp/crop_rocktri0_start_ab.png`、`crop_rocktri0_cliffbig_ab.png`（左基线/右 uv0）。

**结论：uv0 更远，不是更近。**

- 参考方向：cliff 要更亮（103.47）、更红（−46.52）、更糙（35.6）。uv0 把 lum 从 100.48 拉到 96.16（离参考从 −2.99 变 −7.31）、R−B 从 −48.02 拉到 −50.76（离参考从 −1.50 变 −4.24）；std 从 22.58 到 24.52（离参考 −13.02 → −10.90）**是唯一变好的轴，但那是涂抹出来的低频反差**，高通细节反而掉 23%。
- 肉眼：uv0 整面崖壁变成大块模糊斜纹/云状色斑（`crop_rocktri0_start_ab.png` 右半），triplanar 才有岩石颗粒。机制：uv0 是**远景 LOD 的 unwrap**，整个千米级簇塞进 512²（HLOD_01 世界包围盒实测 1269×1333×1437，≈0.4 px/m）+ 310 个 chart；相机把崖壁解析到几 px/m，1:1 采样等于把图集放大数倍，且双线性会跨 chart 岛混色 → 条纹。**“贴图是用 uv0 烘的”与“uv0 在 1:1 下是对的”是两件事**，前者成立、后者被这轮实拍否掉。
- 默认行为不变已证：新 exe 不设 env 时 8 个框与上一轮出货基线**逐位相同**（cliff 100.48/22.58/−48.02）。
- `>0` 分支也验了：`EXA_ROCKTRI=8` 得 100.49/22.57/−48.03（Δ≤0.02，帧间采样噪声），等于现状。
- uv0 重复跑一次：96.16/24.52/−50.76 逐位相同 → 不是“新包首帧”造成的假象。

**给别人留的坑**

- **裸 uniform 不设就是 0**：谁在 editor 里用这个 shader 又没跑 runtime，会看到 uv0 而不是默认。本轮已在 `ExaRockTriRuntime.cs` 里加 `[InitializeOnLoad]` 推 −1 兜底（新文件，没碰共享 editor 脚本）；以后再加裸开关请照抄这个兜底。
- **`.mat` 污染检查要连 `_ExaRockTri` 一起 grep**：本轮 `grep -rl _ExaRockTri Assets/GenMats/*.mat` = 0，说明“不进 Properties”这条守住了；如果哪天它出现在 `.mat` 里，说明有人把它加进了 Properties，A/B 会静默失效。
- 只跑 pack 对 shader/C# A/B 足够（62 s），**别顺手跑 build**：本轮 `git status` 里 `Assets/GenMats`、`Assets/LMA`、场景都是 0 改动，就是没跑 build 的结果。
- `b_lime.py` 用 0.299 权重、`b_regions.py`/`b_rocktri.py` 用 0.2126，同一个参考框会得到 103.47 vs 104.40；跨脚本比数前先统一权重。
- uv0 的模糊是“图集本就 0.54 px/m、被放大 10 倍 + 跨 chart 双线性”，换 mip 偏置只会在“更糊”和“更脏”之间移动，救不回来；要真用 uv0 得有 per-chart rect / 更高分辨率图集，不在本轮范围。

**下一步**

- 默认保持 triplanar，`EXA_ROCKTRI` 只作为回滚/取数开关留着。
- 崖壁还差参考的那 13 点 std 和 1.5 点 R−B，按上一轮提案走“triplanar 路径里只让 y 朝上的投影保留绿”的 mask（仍未实施），不要再改贴图。

## 2026-12-06 10:58  按原版 p1 预烘公式实现崖壁光照：实拍全部更差，默认不切（L1 18.26 -> 32.44）

**做了什么**

- 新增原版 HLOD 预烘分支（只对 `_TriScale > 0` 的 69 个 `M_Rock_HLOD*` 生效，门控 `ffb = _TriScale > 0`，与采样路径解耦）：`color = base.rgb * luma(4*RMGI) * (4*RMGI)`，即 `tmp/audit/hlod-light-2026-12-06.md` / `variant-key-2026-12-06.md` 里 p1（`_HLOD_FULLFACTORBAKE` 槽 0）雾前的第一项。该分支里**没有** hemiAmb / `_LMColor` / `_LMGlobal` / `_Fill` / `_SpecIntensity` / `_Mirror`（原版链里都没有）。
- `Assets/Shaders/ExAstrisBakeryLit.shader`：全部新开关都是**裸 uniform（不进 Properties）**，默认 0 = 现状：`_ExaRockOrig`、`_ExaRockAlphaK`（p1 无 0.04 收缩，留作探针）、`_ExaRockAlphaLit` + `_ExaRockSunDir`/`_ExaRockSunCol`（p1 的 `M435*alpha`，可选）、`_ExaRockDesat`（压绿补丁开/关）、`_ExaRockSpecK`/`_ExaRockLampK`（原版还有、我们没实现的两项，保留 0）、`_ExaRockRMGI`（sampler）、`_ExaRockRMGIUV0`、`_ExaRockRMGIScale`。裸 sampler `_ExaRockRMGI` 由 MaterialPropertyBlock 逐 renderer 绑。
- `Assets/Scripts/PC/ExaRockOrigRuntime.cs`（新）：`[RuntimeInitializeOnLoadMethod]` 每帧从 env 推全局量（`EXA_ROCKORIG`/`EXA_ROCKALPHAK`/`EXA_ROCKALPHALIT`/`EXA_ROCKDESAT`/`EXA_ROCKSPEC`/`EXA_ROCKLAMP`/`EXA_ROCKRMGIUV0`/`EXA_ROCKRMGISCL`），`Resources.Load<ExaRockOrigTable>` 建 name→Extra_D 表，`FindObjectsOfType<Renderer>()` 里 `_TriScale > 0.5` 的 69 个 renderer 用 MPB 绑 `_ExaRockRMGI`；日志 `[ROCKORIG] bound=69 missing=0 tableNames=69`。editor 另有 `[InitializeOnLoad]` 推同一批默认值。
- `Assets/Resources/ExaRockOrigTable.asset`（新，手写 YAML）+ `Assets/Scripts/PC/ExaRockOrigTable.cs`（新）：69 个 `M_Rock_HLOD*` → `T_Rock_HLOD_*_Rock_HLOD_FullFac_Extra_D{,_T2}.png`。原因：这些 Extra_D 贴图没有任何场景/材质引用，只有 Resources 资产能把它们**打进包**（`packed_*.tsv` 已核 69 张全在）。
- 只跑 `pack_a.ps1`（4 次：`pack_rockorig_impl` / `pack_rockorig2` / `pack_rockorig3` / `pack_rockorig4`，全 `Succeeded errors=0 warnings=0`），**没跑 build**，`Assets/GenMats`、场景、LMA 零改动。

**证据**（全部 `EXA_SHOT` 原生 2560x1566、`EXA_SHOTAT=14`、start 机位 f=1504.13、权重 0.2126、雾 `_ExaFogMode=2`；图 `tmp/cmp/rockorig_<arm>_{start,orig,sky,ind}.png`、`tmp/cmp/crop_rockorig_*_ab*.png`，脚本 `tmp/cmp/b_rockorig.py`、`tmp/cmp/b_rockorig_shots{,2,3}.sh`）

cliff 框（start），参考 = 104.40 / 35.42 / -46.52：

| 臂 | 设置 | lum | std | R-B | p95 | lime/green/khaki % | 高通1.5px | 低4x64 | L1 |
|---|---|---|---|---|---|---|---|---|---|
| A0 | 现状（`_ExaRockOrig=0`） | **100.48** | 22.58 | -48.02 | 131.5 | 0.00/2.04/0.00 | 6.06 | 17.16 | **18.26** |
| A1 | Orig=1，RMGI 走 triplanar 8m | 77.99 | 36.75 | -51.22 | 151.9 | 0.04/3.13/0.02 | 26.46 | 6.05 | 32.44 |
| A2 | A1 + AlphaLit=1 | 77.99 | 36.76 | -51.21 | 151.9 | 0.04/3.12/0.02 | 26.46 | 6.05 | 32.44 |
| A3 | A1 + Desat=1（压绿开） | 76.63 | 35.88 | -52.33 | 148.1 | 0.00/2.10/0.00 | 25.72 | 6.02 | 34.04 |
| A4 | Orig=1，RMGI 走 uv0（原版采样方式） | 97.66 | 66.19 | -35.96 | 197.0 | 0.47/4.17/0.11 | 7.74 | 54.60 | 48.07 |
| A5 | A4 + Desat=1 | 96.48 | 65.81 | -36.68 | 196.3 | 0.00/2.47/0.05 | 7.47 | 54.12 | 48.15 |
| A6 | Orig=1，RMGI triplanar 64m | 76.88 | 46.41 | -45.68 | 168.2 | 0.15/3.19/0.09 | 16.84 | 17.62 | 39.35 |
| A7 | Orig=1，RMGI triplanar 256m | 79.54 | 48.34 | -44.42 | 172.2 | 0.30/3.63/0.14 | 9.91 | 29.79 | 39.88 |

sky 机位 `cliff_big`：A0 105.04/22.97/-53.18（hp 5.99 lf 14.44）→ A1 87.04/45.70/-57.23（hp 30.37）→ A4 99.49/61.25/-49.02（hp 8.81 lf 38.04）→ A6 84.59/55.52/-50.65（hp 17.30 lf 15.59）。A0/A1 的 `sky_up` 149.24→147.74（hp 1.35→5.87）是同一时刻曝光/抖动差异，非岩石。
`orig`/`ind` 两机位四臂**逐位相同**（cliff_dark 16.71 / train_side 130.18 / water_near 173.50 / ifloor 46.74 / iwall 90.36），框里没有岩石，天然对照组。
A0 重拍与旧基线 `nat_A0_start.png` **maxdiff=0**（新 shader/C# 默认路径零回归）。

**结论：败（不切默认）。** 最好的一条是 A1 = 32.44，比现状 18.26 差 +78%。两个原因都是硬伤，不是调参能救的：

1. **亮度差 22-28 lum 来自我们没实现的两项，不是系数错。** 实测 `4*RMGI`（全部 69 对）均值 = (0.905,1.057,1.209)（T2 (0.791,0.925,1.054)），`luma(4*RMGI) ≈ 1.0`，所以本项 ≈ `base.rgb * 1.03`。现状是 `base * lm`，`lm ≈ 1.29`（100.48/77.99 = 1.288），差的正是原版里 `sum`（逐灯循环 `(1/_Exposure)*base*nl*att*col`）与 `alpha*%257` 高光——而这两项在 alpha=0 的 79% 崖壁像素上**乘 alpha 后归零**，所以「只实现第一项」在物理上就注定少一块能量。缺的还有 `mainTint/scalar`（UnityPerMaterial 里没导出的两个量）。
2. **`4*RMGI` 不是近常数图，而是高频树叶状 GI 图**（256²，逐像素 std 0.10-0.14，blob 约 10 texel），原任务假设的「采样方式影响很小」被实测否掉：triplanar 8m 在一公里崖壁上重复约 125 次 → 摩尔纹（高通 6.06→**26.46**、低频 17.16→**6.05**，结构能量从大尺度搬到像素尺度）；换成原版自己的 uv0 → 每网格 unwrap 让 blob 变成几十米大斑（std **66.19**、低频 **54.60**）。64m 折中能把低频拉回 17.62，但 std 仍 46.41。参考 std 35.42 在两者之间，而我们没有能产生这个尺度的资产/映射。

**给别人留的坑**

- `_ExaRockRMGI` 是**裸 sampler**，只能由 MPB 逐 renderer 绑；若哪天有人把它写成 Properties，1122 个 `.mat` 会存黑默认值、`SetGlobal` 被材质值盖掉，A/B 静默失效（本轮 grep 0）。
- `EXA_ROCKRMGIUV0=1` 与 `EXA_ROCKRMGISCL>0` 互斥（前者优先），两者都在 triplanar 分支里；`EXA_ROCKTRI=0`（uv0）时 RMGI 也走 uv0，无法再切 triplanar。
- **Extra_D 的 `4*` 不是简单的「×4 提亮」**：均值上它把 0.25 还原成 1.0；如果谁把它当 gain 直接乘 4，崖壁会亮 4 倍。
- 判「原版公式对不对」别只看均值：A1 的 std 36.75 几乎正好等于参考 35.42，但图是摩尔纹（高通 26.46）。**高低通双指标必须一起看**，这是上一轮 uv0 的同一个教训。
- 曝光/抖动会串台：A4/A5 的 `plaza_deck` 也从 53.90 漂到 54.50（框里不含岩石），跨臂比近景框时要留意。
- 只跑 pack 的 A/B 对新裸 uniform 足够（65 s），**但绝不能跑 build**：build 会重写 `Assets/GenMats/*.mat`，把 69 个 `_TriScale` 洗掉。

**回归（本轮，跑完 4 次 pack 与全部实拍后复核）**

- 138 张 `T_Rock_HLOD_*_D*.png`（69 张 `_FullFac_D` + 69 张 `_FullFac_Extra_D`）vs 各自 `.orig.png`：**md5 mismatch = 0 / 138**（`no orig: 0`）。贴图未动。
- `.mat` 分布未变（2561 个）：`_ExaFogDensity` 161x0.0028 + 21x0.00028；`_TriScale` 69x8 + 197x0。
- 12 个新裸 uniform（`_ExaRockOrig`/`AlphaK`/`AlphaLit`/`SunDir`/`SunCol`/`Desat`/`SpecK`/`LampK`/`RMGI`/`RMGIUV0`/`RMGIScale`/`_ExaRockTri`）在全部 `.mat` 里出现次数 **全 0**（没进 Properties，也没被 `PushEnvToMaterials()` 落盘）。
- 未 commit。`ExportedProject` git：` M Assets/Shaders/ExAstrisBakeryLit.shader` + 4 个新 `.cs`/`.asset`（+meta）为 `??`；`ExAstris` git 只有本 DEVLOG 一节。
- 共享文件零改动（`BuildMapScene2.cs`/`ShowScene.cs`/`BuildPlayer.cs`、三张数据表都没碰）⇒ 无补丁需要主线程应用。

**下一步**

- 默认保持 `_ExaRockOrig=0`（现状）。开关全部保留（`EXA_ROCKORIG`/`EXA_ROCKRMGIUV0`/`EXA_ROCKRMGISCL`/`EXA_ROCKDESAT`）。
- 真要走这条路，前置条件是：① 把 p1 的逐灯循环与 `%257` 高光解出来（需要原版 b4/b5/b6/b7 lamp buffer，我们没有）；② 拿到 `mainTint/scalar`；③ 搞清楚 `_RMGITexture` 在 HLOD 网格上的正确 UV/尺度（现在的 256² 图在多远距离、多大 tiling 下才是原作那层低频斑驳）。
- 另一条低成本线索：A6（64m）的 R-B 是 -45.68，离参考 -46.52 只差 0.84（现状 -48.02 差 1.50），说明**能量图的低频部分确实在往参考方向拉色**，只是对比度过强；若将来有正确尺度的 GI 图，这条链可能是对的。

## 2026-12-06 11:45  天空换成原版条带贴图（公式采样 + `EXA_SKYMODE`）：天空以外逐位不变，默认切 1

**做了什么**

- **贴图（红线内，纯机械派生）**：原件 = `tmp/texfull_src/T_C01_skyFin_Inv_D_UC_MAX.png`（md5 `79be4cacd117848b77837159969493b1`，4096×2304 RGBA），与 AB 里 TGA 的抽取解码（`out/assets/hot/.../t_c01_skyfin_inv_d_uc_max.tga/T_C01_skyFin_Inv_D_UC_MAX_-5670657745703704792.png`）**逐像素相同**；`tmp/sky/` 那份同名 png 是它的 **flipud 转储**（as-is corr 0.3221 / flipud 后 1.0000）——这就是旧 `sky_cloudmask.png` 上下颠倒的根因（bug ②）。掩码 = `out/.../t_c01_skyfin_mask_uc.tga/T_C01_skyFin_Mask_UC_-1590387132797021911.png`（md5 `ea0016bd0dfd42cbe8e31812199a2b9d`，1024×576）。
- **POT 陷阱（本轮最大的坑）**：本 Unity 2020.3.45f1c1 对 **NPOT 静默拒绝块压缩**，meta 里写着 BC7 也照样退回 RGBA32（探针实测：4096×2304→RGBA32、4096×2048→BC7、2048×1152→RGBA32、2048×2048→BC7、1024×576→RGBA32；而 `Texture2D.format` 才露馅，`GetPlatformTextureSettings("Standalone").format` 照样回读 BC7）。首包因此塞进一张 48MB 未压缩贴图。改为**纯行裁剪**两块 POT：`Assets/Sky/T_C01_skyFin_Inv_D_UC_MAX_hi.png`（rows 0..2047，4096×2048，BC7+mips 13+aniso 8+Clamp）、`…_lo.png`（rows 2048..2303，4096×256，同设置），回拼 max abs diff = **0**（`tmp/cmp/split_strip.py`，无重采样）。
- 第二个坑：`maxTextureSize` 限的是**最长边** —— 给 hi 设 2048 会得到 2048×1024、给 lo 设 256 会得到 256×16（横纵一起掉）。两块都设 4096。
- **采样走公式，没走网格 UV**：工程里 `Assets/GenMeshes*/SkySphere.asset` 的 uv0 是**废数据**（u∈[−1,1]、v∈[−0.0246,0.0246]），uv1 也不是天空映射 → 不能当原版 UV 用（这是与调研报告"最佳落地=用原网格 UV"的偏差，原因是当年转换脚本写错了 UV 通道）。新 shader `Assets/Shaders/ExAstrisSkyC02.shader` 用 `u=frac((atan2(d.z,d.x)−45°)/360°)`、`v=saturate((asin(d.y)+11.25°)/101.25°)`，用**原始**网格 `tmp/audit/sky_uv/skysphere.npz`（1300 顶点）复核：u mean 2.2e-6 / max 9.8e-4（一个接缝顶点），v mean 1.3e-4 / max 2.3e-4（≈0.5 纹素，18 条纬线逐环），去底裙后 1040 顶点 → 与"用原 UV"等价，零新增误差。
- **两处 bug**：①旧路径 `atan2(r.x, r.z)` 水平镜像 → 新 shader 用 `atan2(d.z, d.x)`；②`sky_cloudmask.png` 颠倒 → 新 arm **不用**它（贴图自带云），旧 arm 与旧资产**一字节没动**（`sky_cloudmask.png` 未重新生成，所以"是否 flipud/缩放倍数"这一项本轮没有发生，如实记）。`_INVERSEACES` 未抵消（原值直出，只过后处理那一次 ACES）。
- **新材质** `Assets/Sky/Resources/SkyC02/M_SkyC02.mat`（放 Resources，运行时 `Resources.Load`，不碰场景）：旋钮名与旧材质**逐个同值**（`_Exposure 1`、`_HorizonFog 0.25`、`_Tint/_FogColor/_GradeTint/_SunDir/_SunColor/_SunDisc 2/_SunGlow 0.1` 都抄自场景里那个 `exastris_sky_pano`），唯一差异是 `_GradeGain 1.22→1`、`_GradeSat 1.08→1`。
- **runtime 开关**：`Assets/Scripts/PC/ExaSceneRuntime.cs` 加 `EXA_SKYMODE`（0=旧 pano=回滚臂，1=新原版条带，**默认 1**）、`EXA_SKYGAIN`/`EXA_SKYSAT`（只 SetFloat `_GradeGain`/`_GradeSat`，不写盘）。mode 0 时**完全不碰材质**（不 Load、不 SetFloat）⇒ 回滚逐位一致。
- **为什么默认切 1、且把 grade 归 1**：`_GradeGain/_GradeSat` 是 pano 时代为更暗的拼接图加的，原版 `Skybox_C02` 没有这两个量；实拍三组数字（云的白色落点、框均值、结构 std）同向支持切，详见"结论"。
- **云片**：场景里**已有** 10 个 `P_C01_Clouds_*`（`001_01`×2、`002_01`×4、`002_03`×2、`002_05`×2），局部变换来自 prefab（例 `P_C01_Clouds_001_01`：local pos `(-1206, 729, -355)`、quat `(y=-0.7218, w=0.6921)` ≈ rotY **−92.4°**、scale `2.0699`），**父链 = 场景根 `RailwayStation`**（不是 prefab 原点那条 identity 副本链）→ 摆位正确，本轮没动。材质是上一轮的转换版 `Assets/GenMats/M_C01_Clouds_*.mat` → `Assets/Shaders/ExAstrisCloud.shader`（`_MainTex = T_Clouds_001_01_D.png`，`_Opacity 1.5`、`_AlphaCap 0.9`、`_NearFade 220`/`_FarFade 1200`），**不是**原版 `Elrond/Sky/Cloud_Mid`；**流动相位没接**（该 shader 里没有 `_Time`/`_Flow`/`_CloudWarpTex`，是本轮之前就有的状态）。

**证据（命令照抄）**

```
powershell -NoProfile -ExecutionPolicy Bypass -File D:\Desktop\ExAstris\tmp\cmp\pack_a.ps1 -Tag skym3
# 每臂每机位：
powershell -NoProfile -ExecutionPolicy Bypass -File D:\Desktop\ExAstris\tmp\cmp\sky_shot.ps1 -Tag skym3_a1_sky ^
  -EnvSpec "EXA_SKYMODE=1;EXA_SHOT=D:\...\raw_skym3_a1_sky.png;EXA_SHOTAT=14;EXA_PLAYERCAM=-1138.6,-55,143,180,-3"
python tmp/cmp/norm_shot.py raw_skym3_a1_sky.png skym3_a1_sky.png
python tmp/cmp/b_regions.py sky skym3_a0_sky.png skym3_a1_sky.png
python tmp/cmp/sky_frame.py skym3_a*.png          # 整帧 lum/std/p05/p50/p95/R-B/4x64
python tmp/cmp/sky_diff.py                        # 逐像素 maxdiff / 变化行
python tmp/cmp/sky_class.py                       # 按像元分类：蓝天 / 云
python tmp/cmp/sky_regress.py                     # .mat 分布 + 138 张 md5
```

`sky_shot.ps1` 与 `b_play_env.ps1` 的唯一区别：`-Args2 "-screen-fullscreen 0 -screen-width 2560 -screen-height 1566 -window-x 0 -window-y 0"`。桌面只有 1707×1067，不把 backbuffer 钉到 2560×1566 就拿不到原生帧（日志 `[POST] shot 2560x1566` 已确认）。

**数字（两臂同一个 exe，2560×1566，f=1504.13，全部原生 `EXA_SHOT`）**

逐像素（`sky_diff.py`，a1 对 a0）：

| 机位 | maxdiff | 变化像素 | 变化行 | 说明 |
|---|---|---|---|---|
| start | 113 | 327,838 | 0..874 | 只在天空区域 |
| sky | 115 | 506,821 | 0..605 | 只在天空区域 |
| orig | 0 | 0 | — | 天空被地形遮住 |
| ind | 1 | 3 | 357..556 | 1 LSB 抖动，非天空 |

框数字（旧 a0 → 新 a1，lum / std / R−B，权重 0.2126/0.7152/0.0722）：

| 框 | 旧（a0） | 新（a1） | Δ |
|---|---|---|---|
| start `sky` (620,30,1150,170) | 147.23 / 8.18 / −36.61 | **180.18 / 17.94 / −12.51** | +32.95 / +9.76 / +24.10 |
| start `stationwall`（框跨到天空） | 93.20 / 38.88 / −24.94 | 101.99 / 52.24 / −18.11 | +8.79 / +13.36 / +6.83 |
| start deck_near/mid/apron/deck_far/train/cliff | — | **逐位相同** | 0 |
| sky `sky_up` | 149.24 / 10.64 / −33.45 | **175.77 / 25.27 / −22.26** | +26.53 / +14.63 / +11.19 |
| sky `cliff_big` | 105.04 / 22.97 / −53.18 | 105.04 / 22.97 / −53.19 | 0 |
| sky plaza_deck/dark_ground/pillar | — | **逐位相同** | 0 |
| orig 五框（water_near 173.50 / water_far 132.29 / plaza_top 77.04 / cliff_dark 16.71 / train_side 130.18） | — | **逐位相同** | 0 |
| ind 两框（ifloor 46.74 / iwall 90.36） | — | **逐位相同** | 0 |

整帧：

| 机位 | 旧（a0） | 新（a1） |
|---|---|---|
| start | 87.54 / std 34.78 / p95 151.6 / R−B −38.54 / g4x64 24.39 | 89.71 / 39.52 / 185.0 / −37.38 / 28.79 |
| sky | 92.50 / 47.86 / 156.4 / −38.90 / 37.70 | 95.12 / 51.99 / 185.7 / −38.46 / 41.68 |
| orig | 99.39 / 56.61 / 188.3 / −40.26 / 48.82 | **逐位相同** |
| ind | 58.11 / 41.80 / 108.7 / −12.69 / 28.57 | **逐位相同** |

参考帧（`tmp/ref_emu/*.png`，1920×1080，**机位未知**，只做定性）：`ref2_sky`(150,60,700,300) = 165.18 / 32.61 / −39.78 / p95 205.4；按像元分类：蓝天 61.3%（rgb 122.3/162.1/185.5，R−B −63.2）、云 30.3%（rgb 191.7/193.6/193.7，lum **193.2**）。
- **云的白色落点**：参考 193.2；新 arm（gain 1.0）**186.1（−3.7%）**；新 arm（gain 1.22）203.0（+5.1%）；旧 pano 云 172.8，且只有 3.2% 像元算云（天空几乎无云）。
- **框均值 vs ref2_sky 均值 165.18**：旧 149.24（−9.7%）、新 175.77（+6.4%）。
- **结构 std**：参考 32.6、新 25.3、旧 10.6。

**结论：切默认（1），三条独立证据同向，不是"用了原版资产"这一个理由。**

1. **天空以外零回归**：orig/ind 逐位相同；start/sky 的变化行严格止于天空区域（下方 deck/apron/train/cliff 逐位相同）⇒ 既没动环境光（场景 `m_AmbientMode: 1` Trilight、`m_AmbientIntensity: 1`），也没动默认反射（`m_DefaultReflectionMode: 0` 虽指向 Skybox，但材质走 BakeryLit 的 `Shader.SetGlobal*` 路径，实测无变化）。
2. **云的白色落点**：新 186 vs 参考 193（−3.7%），旧 pano 的天空几乎没有云、云点还偏低到 172.8；结构 std 10.6 → 25.3（参考 32.6），终于有云的形状。
3. **框均值绝对误差**：旧 9.7% → 新 6.4%。

**保留的诚实边界**：①`ref2_sky` 框里 61% 是蓝天，而我们这两个机位的框里 85–90% 是云 ⇒ **框均值不是同内容比较**，只能当粗指标；②新天空的蓝天像元比参考更饱和（R−B −121 vs −63），但两边采样的高度不同（我们在天顶侧、参考框在地平线侧），贴图本身就是从天顶深蓝到地平线淡蓝的渐变 ⇒ **这一项我不下结论**；可能机制：原版是**两张 cubemap 用 |w| 加权外插**（`%285 = A + |w|*(B−A)`，不做 clamp），我们手里只有最终的 `_Tex2`（那张已经是被顶满的合成结果），缺了那次混合 ⇒ 天顶深蓝可能比原作合成后更浓，要判只能拿到另一张 cubemap 或原版成品帧的同仰角取样。③太阳盘仍是旧 shader 的解析替身（原版太阳盘未解），本轮没动；④`GradeGain` 若想再靠近参考，1.05–1.1 大约对应云白 193，但那是拿"云点"单指标去凑，本轮没做。

**给别人留的坑**

- **BC7 只吃 POT，且 NPOT 不报错**。判据只能用 `Texture2D.format`；meta 里的 `format` 与 `GetPlatformTextureSettings().format` 都会骗人。以后加天空/远景大图先看 `tex.format`。
- `maxTextureSize` 限**最长边**：4096×2048 设 2048 会变 2048×1024（横纵一起掉）。
- 两个 meta 里还留着首轮的非 Standalone `maxTextureSize: 2048/256`（已生效的是 Standalone 覆盖 =4096，出货正确）；**要换构建目标前先把那两个默认块也改成 4096**。
- **`start` 机位不 pin 会漂**：同一条命令复拍一次，`start` 落到了完全不同的机位（`skym2_a0_start_b.png` vs run1：maxdiff 206、98% 像元不同、lum 91.43 vs 87.55，画面像贴着站台往里看），两次都是正常 5–6 张 `[POST] shot`，不是被杀早了 ⇒ 判为 FreeFly/鼠标输入漂移，不是渲染不确定。**A/B 的 start 一律带 `EXA_PLAYERCAM=-1089.189,-63.980,111.890,173.3,0`**（pin 后与旧基线 maxdiff 1 / 1 像素，说明 pin 到的就是原来的默认机位）。
- 与另一个 agent 撞了写权限：本轮 pack 时 `Assets/Scripts/PC/ExAstrisPostEffect.cs`、`Assets/Shaders/ExAstrisPost.shader` 在 11:18 被别人改（`git status` 里那两个 ` M` 不是我），出货 exe 带着他们当时未完成的后处理改动。已验证对天空臂无影响（a0 对旧基线 orig/sky/ind maxdiff ≤1），但**绝对数字与 2026-12-06 基线不是同一套后处理**，跨轮比数要留意。
- 云白落点对 `_GradeGain` 很敏感（1.0→186、1.22→203、参考 193）：要再调就用 `EXA_SKYGAIN`，别动贴图。
- **别把天空贴图照抄 `BuildMapScene2.MakeSkybox()` 对 pano 的导入策略**（那里强制 Uncompressed/无 mip）：4096×2304 无压缩就是 48MB。

**回归（本轮）**

- `.mat` 污染：1145 个 `.mat` 里 `_ExaFogDensity` = **161×0.0028 + 21×0.00028**、`_TriScale` = **69×8 + 197×0**，与验收值一致；本轮新加的 `_SkyTex/_SkyTexLo/_FlowOn/_FlowScale/_GradeGain/_GradeSat/_HorizonFog/_SkySat` 在**非天空材质里出现 0 次**（只在 `M_SkyC02.mat` 里）。
- 138 张 `T_Rock_HLOD_*_D*.png` vs `.orig.png`：**md5 mismatch = 0 / 138**（missing 0）。
- 回滚臂：`EXA_SKYMODE=0` 在新包重拍，对旧基线 `nat_A0_*` —— `orig` maxdiff **0**、`ind` **0**、`sky` **1（1 像素）**；`start` 因本轮改成 pin 机位不能逐位比，但**未 pin 的 arm0 在本轮第一版 exe 上与旧基线 `start` maxdiff 1 / 1 像素**，回滚路径已证等价。
- 包体：**477.2MB → 490.9MB（+14.4MB / +2.9%）**（`bytes 500373943 → 514746395`，`Assets/Sky` 组 24MB → 37.7MB：hi 11.2 + lo 1.4 + mask 1.8 + pano/mat）。首版（未压缩 4096×2304）是 527.5MB / +50MB，已弃。
- **出货默认已验证**：不带任何 `EXA_*` 跑 `sky` 机位，日志 `[SKYRUN] mode=1 skybox=M_SkyC02 shader=ExAstris/SkyC02 tex=4096x2048 BC7`；画面与显式 `EXA_SKYMODE=1` **maxdiff 1 / 2 像素**、与旧臂差 506,821 像素 ⇒ 默认确实是新天空，且运行时贴图确认是 **BC7 4096×2048**（不是 RGBA32）。
- 未 commit。

**共享文件补丁说明（本轮无需主线程应用，仅供参考）**

- **不需要**：天空切换发生在 `ExaSceneRuntime` 的 `[RuntimeInitializeOnLoadMethod(AfterSceneLoad)]`（换 `RenderSettings.skybox`），场景里落的 `m_SkyboxMaterial`（旧 `exastris_sky_pano`）保持不动 ⇒ `BuildMapScene2.cs::ApplySkyAndFog()`（:825）与 `const string SkyPanoPath`（:751）不用改，重跑 build 也安全。
- **若要 editor/batchmode 路径（`shot_b.ps1`）也看到新天空**，才需要主线程改 `BuildMapScene2.cs::MakeSkybox()`（:763–830）：在 `if (File.Exists(SkyPanoPath))` 分支前按 `Environment.GetEnvironmentVariable("EXA_SKYMODE")` 选材质——`1` 时 `AssetDatabase.LoadAssetAtPath<Material>("Assets/Sky/Resources/SkyC02/M_SkyC02.mat")` 直接赋给 `RenderSettings.skybox` 并跳过 pano 分支。**为什么**：editor 路径不跑 `RuntimeInitializeOnLoadMethod`，现在 editor 截图仍是旧 pano，会和 exe 不一致。
- `ShowScene.cs::ApplySkyPanoKnobsToExisting()`（:185）不用改：它只 SetFloat 旋钮，这些旋钮名在新材质里同样存在。

**下一步**

- 太阳盘：原版是 shader 现画的（b5 被采两次），仍未解；在解出来之前不要让任何人"补个太阳"。`_INVERSEACES` 已按调研结论不抵消（贴图 B 通道被 |w| 外插顶满，原值直出让后处理 ACES 当还原）。
- 天空与地平线的融合目前只有 `_HorizonFog` 一条近似（原版是 `_FOG=1` + HeightFog 三层）；雾链再改时要回头对一遍天空。
- 云片流动相位仍未接：`Assets/Shaders/ExAstrisCloud.shader` 里没有 `_Time`/`_Flow`/`_CloudWarpTex`，10 个 `P_C01_Clouds_*` 用的是转换材质。要接需要先把 `Elrond/Sky/Cloud_Mid` 的 `uv' = uv*_Flow.xy + _Flow.zw` + `(_CloudWarpTex.r−0.5)*强度` + `phase*0.01` 落成 shader，并给 10 个 renderer 绑 `_FlowSpeed/_TimeSpeed`（原材质值 `_FlowSpeed −0.1 / _TimeSpeed 0.05`），注意 `_Time` 的位置（PGlobals@0x50）与 "_Time 乘 _FlowSpeed" 仍未指令级确认。
- 想让新天空更贴参考，下一个变量不是贴图而是 `_GradeGain`（1.0→1.1 大约对应云白 186→193）＋搞清参考框的真实仰角；在没有同机位同内容的参考帧之前，不要再往"蓝天更饱和"这个方向调。


## 2026-12-06 11:26  后处理三臂（去压暗 / Hill ACES / 原版 LogC+LUT 链）：离线预测全表；Unity 被天空独占，exe 实拍未做

**命令**

```
# 离线预测（不占 Unity）
C:/Users/ASUS/.dsh/dsh-runtimes/dsh-primary-runtime/dependencies/python/python.exe tmp/audit/post_arm/predict_arms.py
C:/Users/ASUS/.dsh/dsh-runtimes/dsh-primary-runtime/dependencies/python/python.exe tmp/audit/post_arm/bake_lut.py
# 基线核对（p8）
... python.exe tmp/audit/post_math/p8_verify.py     # pre-post 125.66 / 75.68 / 243.00 逐位复现
# 轮询（Unity 被另一 agent 占着，ExAstrisStation.exe 每 2 分钟起一次）
powershell -NoProfile -Command "Get-Process | ? {$_.ProcessName -match 'Unity|ExAstrisStation'}"
```
入场时（11:11）与收尾时（11:24–11:58 每 60 s）轮询到 `ExAstrisStation.exe` 持续在跑、`Unity.exe` 未空过 3 分钟，按约定**不动别人的进程**、不抢 Unity ⇒ 本轮只交第 1 步。

**证据**

- 改动（只碰允许的文件）：
  - `Assets/Shaders/ExAstrisPost.shader`：pass 0/1/2 保留（1/2 新增 `_BlurScale`）；**pass 3 = 现状**（arm0/1，Nark ACES）；**pass 4 = arm2**（Hill ACES）；**pass 5 = arm3**（LogC→64³ LUT→look→vignette→bloom）；**pass 6 = arm3 的软膝 prefilter**。
  - `Assets/Scripts/PC/ExAstrisPostEffect.cs`：`EXA_POSTARM=0..3`（默认 0）；新增 `EXA_POSTEXPO` / `EXA_LUT` / `EXA_LUTCONTRIB` / `EXA_LUTSPACE` / `EXA_VIGNETTE` / `EXA_BLOOMSCATTER` / `EXA_SOFTKNEE`；其余 knob 名不变。
  - `Assets/Resources/Shaders/c01_postlut64.bytes`（4096×64 RGBAHalf = 64³，2,097,152 B，tonemap-only）、`c01_look33.bytes`（1089×33 = 33³，287,496 B）、`c01_postlut.json`（生成参数）。
  - `tmp/audit/post_arm/{predict_arms.py,bake_lut.py}`；`arms_stats.json` + `arm{0,1,2}.png`、`arm3_e1000.png`、`arm3_e2504.png`（1706×1044，仅作形状参考，不是实拍）。
- 原版数学核对：ACES 输入/输出矩阵、Hill 拟合、`0.7a+0.027x`、M5、LogC 常数、contrast 枢轴都是从 `mergelut__k0_m3.spv.txt` / `_tml3.txt` 逐条读的，与报告一致；**`MergeLut` 的 SPIR-V 里一个 `ImageSample` 都没有**（`_tml0`/`_tml3` 全文 0 次）⇒ 33³ 资产不是在这个 kernel 里合并的，见"坑 4"。
- 32³/64³ 资产关系（回答第 ⑥ 项）：**33³ 的轴是 LogC 码值、输出是显示值**；64³ 运行时 LUT 也是 LogC 轴、存 `sqrt(显示值)`。证据：33³ 中性轴 i=16（码 0.5）→0.494、i=18（码 0.5625）→0.776、**i≥20（码 ≥0.625 = 线性 1.7）→1.0**。若把它当显示轴，0.63 显示值就削到纯白 = 天空全爆，与参考 p95 189 不符；当 LogC 轴，0.625 码 = 线性 1.71 已经过曝，削顶完全正常。用错轴的代价可测：E=1 时按显示轴索引会把 p25 压到 **23.0**，按 LogC 轴是 **39.5**。

**数字（离线，输入 `tmp/cmp/player_p3off.png` 1706×1044，就是实测 p25 75.68 那张**）

| 臂 | mean | std | p25 | p50 | p75 | p95 | 4×64 grid | 相对参考误差 |
|---|---|---|---|---|---|---|---|---|
| 接后处理前 | 125.66 | 68.89 | **75.68** | 126.82 | 181.91 | 243.00 | 48.20 | — |
| 参考（另一机位） | 110 | — | **76** | — | 138 | 189 | — | — |
| arm0 现状 | 91.17 | 55.77 | **43.94** | 94.53 | 140.93 | 178.92 | 39.56 | 0.167 |
| arm1 去压暗 | 134.13 | 72.35 | **77.71** | 150.21 | 199.44 | 227.66 | 52.26 | 0.223 |
| arm2 Hill ACES | 88.06 | 54.92 | **41.34** | 89.80 | 138.63 | 174.30 | 39.26 | 0.184 |
| arm3 E=1.000 look@LogC | 86.14 | 53.23 | 39.48 | 89.83 | 137.71 | 163.56 | 38.54 | 0.246 |
| arm3 E=1.000 look@显示 | 87.67 | 73.91 | **24.37** | 66.06 | 170.62 | 205.90 | 54.14 | — |
| arm3 E=2.504 look@LogC | 130.26 | 71.78 | **76.84** | 144.19 | 181.64 | 241.95 | 51.37 | 0.162 |
| arm3 E=2.504 look@显示 | 145.86 | 90.42 | 51.91 | 192.43 | 219.20 | 255.00 | 65.03 | — |

灵敏度（同一帧，E=2.504）：

| 变体 | mean | p25 | p50 | p75 | p95 |
|---|---|---|---|---|---|
| 无 asset look、bloom 0 | 121.36 | 73.70 | 137.73 | 178.13 | **196.41** |
| 无 asset look、bloom 1.0 | 128.69 | 74.20 | 137.90 | 184.25 | 236.72 |
| look@LogC 0.454、bloom 1.0 | 130.26 | 76.84 | 144.19 | 181.64 | 241.95 |
| arm1 bloom 开(thr .85) | 134.80 | 77.91 | 150.66 | 199.47 | 232.28 |
| arm1 bloom 关(thr 1.084) | 134.13 | 77.71 | 150.21 | 199.44 | 227.66 |

崖壁框（start，按 2560×1566 缩放；参考 104.40/35.42/**−46.52**）：arm0 73.96/33.60/−11.89、arm1 119.51/46.78/−12.00、arm2 70.17/32.53/−8.91、arm3 E=2.504 look@LogC 113.87/42.46/**+31.51**。

**结论**

1. **臂 1 正如预料**：p25 从 75.68 → 77.71（回 76 附近），但 p50 150 / p75 199 / p95 228 全面过冲 —— 它不是"修好"，是把整条曲线整体抬高。额外发现：`thr = 1.2^(1/2.2) = 1.0838 > 1`，而 8 bit 帧最大 1.0 ⇒ `k=(lum−thr)/thr` 恒 0，**臂 1 的 bloom 完全消失**（开/关 bloom 只差 mean 0.7、p95 4.6，说明原本的 bloom 也只贡献这么点，视觉上却是"灯窗没光晕"）。
2. **臂 2 的 Hill ACES 压得住高光但代价是暗部**：p95 174.3（比 arm0 低 4.6），p25 41.3（比 arm0 低 2.6）。整体和 arm0 差 ±2 级 —— **换 ACES 对这张图几乎等于没换**（Nark 与 Hill 在 `0.7a+0.027x` 收脚后本来就只差几个码值）。
3. **臂 3 的成败全在"轴"和"bloom 加在哪"**：E=2.504 + look@LogC 的 p25 76.84 与参考 76 几乎重合、mean 130 略高，但 p95 242 是 bloom 后置 1.0 打上去的（bloom 关掉立刻回 196.4）；而 look 一旦按显示轴索引，p25 掉到 24–52，整帧塌暗 —— 这一条同时把"33³ 资产是 LogC 轴"钉死了。
4. **不建议切默认**。三条对照都指向"现状 arm0 在整帧统计上不比任何新臂差，臂 3 只在挑对轴+曝光时靠近参考、但把崖壁 R−B 从 −11.9 推到 +31.5（参考是 −46.5，等于往反方向走 43 级）"。崖壁/水面是已验收项，不能拿它换整帧 percentile。开关全部保留，默认仍 `EXA_POSTARM=0`。
5. 参考帧是**另一个机位**（崖壁瀑布），整帧 percentile 只能定性；真正可信的是"同一张 pre-post 帧被各臂映射成什么"——按这个口径，arm1 保 p25 不保高光、arm0/2 保高光不保 p25、arm3(E2.5,logC) 两头都保但改色。

**坑**

1. **阈值换算不是可选项**。原版 bloom 阈值 1.2 在**线性 HDR**，我方 bright pass 读的是**显示帧**（0..1）。`1.2^(1/2.2)=1.0838` 是"忠实"换算，但 >1 意味着 bloom 恒空。要留 bloom 只能承认它不是原版阈值（0.98–1.0 只对削顶像素起效），或者把 bright pass 挪到 tonemap 前。
2. **33³ 资产必须按 LogC 码值索引**，按显示值索引会把 p25 从 39/77 打到 24/52（E=1/E=2.5 两档都测了）。`EXA_LUTSPACE=0` 保留这个错法只为 A/B。
3. **bloom 后置 1.0 是 p95 过冲的主因**：E=2.504、无 look 时 bloom 0→1.0 让 p95 从 196 走到 237，而 mean 只 +7。`m6` 未知，先按 1.0 实现，实拍应先用 `EXA_BLOOM=0.2` 试。
4. **`MergeLut` kernel 里没有任何纹理采样**（`_tml0`/`_tml3` 全文 grep `ImageSample` = 0），所以报告里"tonemap+校色都烘在 MergeLut"只对了一半：**tonemap/对比度/白平衡在 MergeLut，33³ ColorLookup 不在**。它在哪合并仍未解（大概率是 C# 侧或另一个 compute），这也是"轴"只能靠数值反推的原因。
5. **numpy 复刻的绝对水平有限**：同一张输入，sim 跑现状得 mean 91.17，实测 94.1（p25 43.94 vs 43.8 吻合）。差在 1/4 下采样（PIL bilinear vs GPU tap），所以跨臂比较看**相对差**，别拿 sim 的 mean 当实拍数。
6. **顺手修掉一个真 bug**：原 `OnRenderImage` 里 `_Threshold` 等 uniform 是在 bloom blit **之后**才 Set 的，首帧用的是材质默认值 —— 现在全部提到 blit 之前。
7. 探针 `EXA_PLAYERCAM` 加在 `ExAstrisPostEffect.cs` 的 Boot 里（不是共享的 BuildMapScene2.cs），语法与 :398 的 `EXA_PLAYERCAM` 一致，仅 A/B 用。

**下一步**

- Unity 空出来后先做 **arm1 vs arm3(E=2.504, EXA_LUT=0, EXA_BLOOM=0.2)** 两臂实拍（start/orig/sky/ind 四机位、原生 2560×1566、`-Wait 22` + `EXA_SHOTAT=14`），回滚臂重拍验 maxdiff=0。
- 若要 arm3 进默认，先解决崖壁 R−B：那说明 LUT 的色相语义（可能 AP1/白点）没对上，不能靠 contribution 调。
- 自动曝光别再用"凑 p25=76"标定（那是拿另一个机位凑出来的）；等有同机位参考帧，或者直接用 GRN 曲线 + `ConvertEV100ToExposure` 算 EV100。

**共享文件补丁说明**：无。`BuildMapScene2.cs` / `ShowScene.cs` / `BuildPlayer.cs` 与三张数据表本轮一行未动；探针与开关全在 `ExAstrisPostEffect.cs` 内。

**回归**：本轮**没有**出新包，所以 ①回滚臂 maxdiff、②`.mat` 污染 grep、③138 张 md5、④包体 都**未验证**（需要 Unity）。交付物只有代码 + 离线预测 + LUT 资产；回滚臂在代码层是"完全不动 pass 3 的算式 + 全部默认值不变"，但**这不等于实拍 maxdiff=0**，必须等下一次打包实测。

**补记（11:26，离线自检）**：`c01_postlut64.bytes` 的 strip 布局用"按 shader 的 UV 反采样 vs 解析式烘焙三线性"对拍，三次随机取点 maxdiff **1.8e-4 / 1.7e-4 / 1.4e-4**（就是 half 量化误差），说明"行=g、列=b*64+r、tile=blue"和 `SampleLut64` 的 `(idx.z*64+idx.x+0.5)/4096` 是一套；`c01_look33.bytes` 同构（列=b*33+r）。中性码 0.5 采样回显示值 **140.8/146.4/149.8**（R<B 的冷偏是 ACES 矩阵+M5 自带，不是错位）。

shader 与旧版的逐行 diff（`git show HEAD:... | diff`）：`fragComposite`/`fragBright` 只删了注释、算式逐字未变；`fragH`/`fragV` 唯一改动是 `o *= _BlurScale`（arm0 时 C# 传 1.0）。⇒ 回滚臂在**代码层**是等价的，但"逐位一致"仍要等实拍。

**补记 2（11:28）**：ind 机位的第二张 look 也烤好了：`Assets/Resources/Shaders/c01_look33_b.bytes`（33³，来自 `lut_002_02.npy`，中性轴 i=16→**169.6**，比 002_01 的 126.1 亮一档、和 ind 的曝光 clamp 1.0–1.1 自洽）。切换用 `EXA_LUTPOS=0|1`（1 时 contribution 默认改 1.0）；**没有**做"按相机位置自动选"——两个 POI 在同一个子层里相距 88 m，自动吸附一旦选错是静默的，等 ind 真拍过再上。方案备查：`Attach()` 时读 `Camera.main.transform.position`，与 start(−1138.6,−55,143) / ind(−1100,−58.5,52) 比距离取近者。

## 2026-12-06 11:47  后处理三臂 exe 实拍 A/B + 回归四项（Unity 空出后补做）

**命令**

```
# 0) 入场确认（Unity / 游戏都没人用）
tasklist | grep -i "unity\|ExAstrisStation"          # 两个都没有
git -C /d/tools/test/scene/proj/ExportedProject rev-parse --short HEAD   # 9c87d447
git -C /d/Desktop/ExAstris status --short                                 # clean

# 1) 重打包（只 pack 不 build：场景已含新天空，本轮只改 C#/shader/新资产）
powershell -NoProfile -ExecutionPolicy Bypass -File D:/Desktop/ExAstris/tmp/cmp/pack_a.ps1 -Tag postarm1

# 2) 接前帧（EXA_POST=0 原生 2560x1566，走 P5SelfTest 的 frame-20 截图，不改 C#）
powershell -NoProfile -ExecutionPolicy Bypass -File D:/Desktop/ExAstris/tmp/cmp/preshot.ps1 -Pose start -Cam "-1089.189,-63.980,111.890,173.3,0" -Tag pre0
powershell ... -Pose orig -Cam "-1138.6,-55,143,180,30"  -Tag pre0
powershell ... -Pose sky  -Cam "-1138.6,-55,143,180,-3"  -Tag pre0
powershell ... -Pose ind  -Cam "-1100,-58.5,52,165,30"   -Tag pre0
powershell ... -Pose start -Cam "-1089.189,-63.980,111.890,173.3,0" -Tag pre1   # 复现性

# 3) 离线预测（新输入）
python.exe tmp/audit/post_arm/predict_arms.py D:/Desktop/ExAstris/tmp/cmp/pre_pre0_start.png

# 4) 实拍：臂0 / 臂1 / 臂3，各 4 机位（-Wait 26 + EXA_SHOTAT=14）
for a in 0 1 3; do for p in start orig sky ind; do
  powershell -NoProfile -ExecutionPolicy Bypass -File D:/Desktop/ExAstris/tmp/cmp/post_ab.ps1 \
     -Arm $a -Pose $p -Cam "<上面四个>" -Tag a$p
done; done
powershell ... -Arm 2 -Pose start ... ; powershell ... -Arm 2 -Pose sky ...
powershell ... -Arm 3 -Pose start -Expo 2.504 -Lut 0   -Bloom 0.2 -Tag a3nl
powershell ... -Arm 3 -Pose start -Expo 2.504 -Bloom 0.2 -Tag a3look      # look 默认 0.454
powershell ... -Arm 3 -Pose start -Expo 2.504 -Bloom 0.2 -Contrib 0 -Tag a3c0
powershell ... -Arm 3 -Pose start -Expo 2.504 -Bloom 0.2 -LutPos 1 -Tag a3lutb2
powershell ... -Arm 1 -Pose start -Bloom 0 -Tag a1b0

# 5) 第 4 步：arm0 + EXA_LIFT 扫描（只报数，不切默认）
EXA_LIFT=0.06 / 0.10 / 0.15 各拍一次 start

# 6) 统计 / 回归
python.exe tmp/cmp/post_table.py --pose start post0_start_a.png post1_start.png ...
python.exe tmp/cmp/shot_cmp.py post0_start_a.png skym3_a1_start.png "rollback"
python.exe tmp/cmp/sky_regress.py
```

**证据**

- 新脚本（都在 `tmp/cmp/`，允许目录）：`preshot.ps1`（EXA_POST=0 + `-exaselftest`，`P5SelfTest.cs:75-78` 的 frame-20 `ScreenCapture` 是唯一不改 C# 就能拍接前原生帧的路；`EXA_SHOT` 在 post 组件不挂时会退化成写路径不存在，所以必须有 P5 这条）、`post_table.py`（统一整帧分位 + 逐框 lum/std/R−B）、`shot_cmp.py`（整数 maxdiff + 8 带分布）。
- `predict_arms.py` 改成接受 argv[1] 输入帧、输出到 `tmp/audit/post_arm/new/`；默认仍指旧 `player_p3off.png`（不破坏上一轮的复现口径）。
- 重打包：`pack_exit=0 result=Succeeded bytes=517422955 files=131 sum=493.5MB`；`Assembly-CSharp.dll` 53760→56832 B，UTF-16 里能搜到 `EXA_POSTARM`/`c01_postlut64`/`EXA_LUTCONTRIB`/`c01_look33`；`resources.assets` 98 KB→2,771,016 B（LUT strip 进包）。**旧包（11:17 那版）里 `EXA_POSTARM` 命中 0 ⇒ 上一轮"代码已提交"没有进 exe，本轮实拍必须重打包**，这条要写进备忘。
- 所有帧都是原生 2560×1566（`norm_shot.py` 后无 gAMA/sRGB chunk），`start` 一律带 `EXA_PLAYERCAM=-1089.189,-63.980,111.890,173.3,0`。
- 素材：`post3_cliff_sheet.png`（cliff 框 6 臂并排）、`post1_bloom_sheet.png` / `post1_bloom_zoom.png`（bloom 开/关）。

**数字（一）旧口径作废、新接前帧**

- `player_p3off.png`（1706×1044）与新的 `pre_pre0_start.png` 缩放对齐后 **mean|d| = 74.87**（top 73.39 / mid 86.62 / bottom 67.94）⇒ 那一帧**不只是旧天空，还是另一个机位/构图**。所以上一轮离线表的绝对值（arm0 p25 43.94、cliff R−B −11.89）整张作废，只能当形状参考。
- 新接前帧（EXA_POST=0、新天空、原生 2560×1566）：start `124.87 / 46.98 / p25 92.61 / p50 110.40 / p75 141.21 / p95 249.72 / grid 34.30`；orig `134.74 / 67.11 / 85.23 / 134.80 / 175.96 / 245.64 / 57.72`；sky `130.19 / 62.98 / 93.30 / 133.12 / 157.50 / 249.86 / 50.90`；ind `85.14 / 47.18 / 34.51 / 104.53 / 129.03 / 138.24 / 32.68`。
- 复现性：start 连拍两次 `maxdiff=1、1 px`（0.0000%）⇒ 接前帧可复现，离线表与实拍可以逐位对账。

**数字（二）新天空下的离线预测表**（输入 `pre_pre0_start.png`；参考列仍是另一机位，只定性）

| 臂 | mean | std | p25 | p50 | p75 | p95 | grid |
|---|---|---|---|---|---|---|---|
| 接后处理前 | 124.87 | 46.98 | 92.62 | 110.41 | 141.21 | 249.72 | 34.30 |
| 参考（另一机位） | 110 | — | **76** | — | 138 | **189** | — |
| arm0 现状 | 89.54 | 39.06 | 60.10 | 78.23 | 108.71 | 184.42 | 28.41 |
| arm1 去压暗 | 138.97 | 44.52 | **104.06** | 130.45 | 168.02 | **229.60** | 31.51 |
| arm2 Hill ACES | 85.38 | 38.13 | 56.55 | 73.80 | 103.99 | 177.13 | 27.65 |
| arm3 E=1.000 look@LogC | 82.90 | 36.08 | 55.11 | 72.58 | 101.09 | 165.58 | 25.92 |
| arm3 E=2.504 look@LogC | 133.84 | 45.50 | **101.02** | 125.30 | 153.60 | 250.22 | 33.19 |
| arm3 E=1.000 look@显示（错轴对照） | 70.96 | 53.89 | 34.78 | 48.52 | 82.06 | 206.16 | 37.82 |
| arm3 E=2.504 look@显示（错轴对照） | 142.71 | 65.07 | 81.36 | 131.57 | 200.02 | 255.00 | 46.78 |

灵敏度（同一帧，E=2.504）：bloom 0/0.2/0.5/1.0 → p95 **204.54 / 217.02 / 236.32 / 255.00**（p25 恒 103.5）；arm1 bloom on(thr 0.85) p95 237.02 vs off(thr 1.0838) 229.60。

**回答"新天空把 p95 从 151.6 推到 185.0，臂1/3 的过冲有没有缓解"**：**没有，而且方向相反**。新天空只抬了*接前*的 p95（185 是 arm0 接后；接前 249.72），臂1/臂3 的过冲量（p95 −189 = +40.6 / +61.2）比旧表（+38.7 / +53.0）还大一档；p25 也从"臂1 刚好 77.71≈76"变成"104.06，过冲 +28"。臂1 的 p25 对得上纯粹是旧帧的巧合。

**数字（三）exe 实拍逐框**（2560×1566，每格 = lum / std / R−B）

start（cliff 参考 **104.40 / 35.42 / −46.52**；近景三框现状是已验收的基准）：

| 框 | arm0 | arm1 | arm2 | arm3(E2.504,-Lut0,-Bloom0.2) |
|---|---|---|---|---|
| 整帧 mean/std | 89.71 / 39.52 | 139.07 / 44.78 | 85.58 / 38.73 | 135.11 / 41.00 |
| p05/p25/p50/p75/p95 | 46.33/**59.98**/78.21/108.77/**185.00** | 81.72/**103.93**/130.40/168.09/**229.93** | 43.57/56.40/73.74/104.04/177.15 | 83.25/**103.45**/128.32/159.16/**219.37** |
| cliff | 100.49 / 22.59 / **−48.02** | 156.56 / 27.74 / −42.84 | 96.18 / 22.36 / −36.82 | 150.43 / 24.50 / **−30.51** |
| deck_near | 61.55 / 13.94 / −45.87 | 105.32 / 19.02 / −56.84 | 58.00 / 13.51 / −33.51 | 104.97 / 16.41 / −38.16 |
| deck_mid | 84.96 / 9.27 / −49.68 | 139.07 / 12.64 / −52.20 | 80.47 / 8.98 / −36.95 | 137.09 / 11.27 / −35.06 |
| apron | 66.68 / 12.59 / −45.93 | 113.22 / 17.85 / −54.53 | 62.88 / 12.12 / −33.66 | 111.77 / 15.76 / −36.52 |

orig（水面）：

| 框 | arm0 | arm1 | arm3 |
|---|---|---|---|
| 整帧 mean/std | 99.39 / 56.61 | 143.90 / 69.84 | 140.90 / 67.97 |
| p25/p50/p75/p95 | 52.71/102.24/137.24/188.26 | 92.59/159.76/196.01/230.75 | 91.67/155.61/189.61/229.32 |
| water_near | 173.49 / 9.47 / −44.86 | 222.96 / 5.37 / −30.42 | 220.71 / 6.56 / −29.41 |
| water_far | 132.29 / 9.06 / −71.80 | 191.03 / 8.61 / −59.11 | 185.73 / 8.36 / −31.55 |

sky：

| 框 | arm0 | arm1 | arm2 | arm3 |
|---|---|---|---|---|
| 整帧 mean/std | 95.12 / 51.98 | 140.72 / 65.65 | 91.32 / 50.50 | 136.39 / 61.78 |
| p25/p50/p75/p95 | 60.88/100.93/123.27/185.65 | 104.10/158.82/183.26/230.00 | 57.28/96.20/118.84/178.08 | 105.00/153.47/175.03/220.74 |
| sky_up | 175.77 / 25.27 / −22.26 | 221.69 / 21.31 / −19.24 | 168.79 / 23.47 / −17.31 | 214.27 / 17.34 / −21.40 |
| cliff_big | 105.04 / 22.97 / −53.19 | 161.68 / 29.52 / −48.41 | 100.67 / 22.60 / −40.68 | 155.29 / 26.20 / −33.86 |

ind（室内）：

| 框 | arm0 | arm1 | arm3 |
|---|---|---|---|
| 整帧 mean/std | 58.11 / 41.80 | 93.41 / 63.74 | 90.16 / 60.24 |
| p25/p50/p75/p95 | 13.65/72.16/97.59/108.70 | 22.86/122.03/155.52/167.74 | 23.65/118.31/147.95/159.67 |
| ifloor | 46.74 / 41.63 / −8.43 | 75.12 / 63.93 / −9.19 | 73.34 / 60.94 / −8.89 |
| iwall | 90.36 / 32.43 / −21.84 | 141.81 / 46.81 / −21.30 | 137.41 / 44.26 / −17.96 |

**谁把谁弄坏了（相对 arm0）**：臂1 把 cliff 抬 **+56.1**（参考只差 104.4）、deck_near +43.8、apron +46.5、water_near +49.5、ifloor +28.4、iwall +51.5，p95 +44.9 —— 全面过冲，不是"去压暗"是"去压暗过头"。臂3 同方向、幅度略小（cliff +49.9、p95 +34.4），且把 cliff 的蓝一路收到 −30.5。臂2 反过来：cliff −4.3、deck_near −3.6、p95 −7.9，蓝也掉了 11–12.5。

**数字（四）臂3 的崖壁 R−B 爆炸 = 真实现象，不是模拟假象**

| start 变体 | 整帧 mean/p25/p95 | cliff lum / R−B | deck_near R−B |
|---|---|---|---|
| arm0 | 89.71 / 59.98 / 185.00 | 100.49 / **−48.02** | −45.87 |
| arm3 E2.504 **-Lut 0**（= `-Contrib 0`，逐位相同 maxdiff=0） | 135.11 / 103.45 / 219.37 | 150.43 / **−30.51** | −38.16 |
| arm3 E2.504 look 002_01（contrib 0.454） | 130.83 / 100.68 / 208.02 | 145.98 / **+23.00** | +1.22 |
| arm3 E2.504 look 002_02（`EXA_LUTPOS=1`，contrib 1.0） | 169.06 / 136.49 / 245.49 | 188.19 / **+39.20** | +41.65 |

- 两次独立拍摄 002_02 的数字完全一致（169.06/42.74/…），不是随机漂移。
- **判定：真实现象。** 去掉 look 后 R−B 从 −48.0 走到 −30.5（arm3 自己的 tonemap 已经抬了 +17.5），再乘上 002_01 的暖偏色 +53.5 → **+23.0**；换 002_02 更暖 → +39.2。`cliff` 框的 rgb 从 (83.7,102.3,131.7) 变 (176.7,136.1,153.7) —— 蓝崖壁直接变品红，`post3_cliff_sheet.png` 肉眼可见。上一轮参数报告说的"低端压黑、中段偏暖、0.625 以上切白"得到实拍确认，**暖偏色就是这个 R−B 变正的原因**，"靠 contribution 调"也无效（0.454→0 是断点式回退，中间只是线性减暖）。

**数字（五）臂1 的 bloom 到底消没消失（实拍）**

- `post1_start.png` vs `post1_start_bloom0.png`：`max=70`、`ndiff=29583/4008960 = 0.7379%`、`mean|d|=0.0412`，差异集中在 rows 809–1003 / cols 0–126（左侧高光区）；样本 (833,57)：`(159,178,194)` vs `(94,108,127)`。
- 但整帧 `mean 139.07 vs 139.03`、`p50 130.40 vs 130.37`、逐框到 2 位小数完全相同。
- **结论修正**：bloom **没有**"完全消失"（HDR RT 里确实有 >1.086 的值），但它的统计贡献只有 0.04 级、只覆盖 0.7% 像素且全在高光边缘 —— 上一轮"开/关只差 0.7"的离线判断在**机制上错**（8 bit 输入到不了阈值）、在**实用结论上对**（视觉上就是灯窗没有光晕）。

**数字（六）回归四项**

1. **回滚臂逐位对账**：本包 `EXA_POSTARM=0` 实拍 vs 新天空旧包基线 `skym3_a1_<pose>.png` —— start `max=1 / 2 px`、sky `max=0 / 0`、orig `max=0 / 0`、ind `max=1 / 3 px`（差 1 级的是抗锯齿/浮点非确定像素）。⇒ 回滚臂与新基线**实质逐位一致**，代码层"只删注释、`_BlurScale=1.0`"在 exe 里成立。
2. **`.mat` 污染**（`sky_regress.py`，目标目录 1145 个 GenMats，全库 2562 个 `.mat`）：`_ExaFogDensity` = **161×0.0028 + 21×0.00028**（正是 161+21=182）；`_TriScale` = **69×8 + 197×0**；sky 裸 uniform 在非天空材质 **0 次**；新增后处理 uniform（`_LutTex/_LookTex/_LutContrib/_LutSpace/_FinalScale/_VignetteIntensity/_SoftKnee/_BlurScale`）在 2562 个 `.mat` 里**各 0 次** ⇒ 后处理参数全在 C# 侧，没有序列化进材质。
3. **138 张岩石**：`T_Rock_HLOD_*_D*.png` vs `.orig.png` → `missing 0 / md5 mismatch 0`（138 张全对）。
4. **包体**：`517,422,955 B = 493.5 MB`（files sum），比上一版 `pack_skym3` 的 **490.9 MB 增 2.6 MB** —— 正好是 `c01_postlut64.bytes`(2.00 MB) + `c01_look33.bytes`(0.28) + `c01_look33_b.bytes`(0.28)。

**数字（七）第 4 步 `EXA_LIFT` 扫描（标定旋钮，原版没有，只报数不切默认）**

| EXA_LIFT | mean | p25 | p75 | p95 | grid | cliff lum / R−B | deck_near | deck_mid | apron |
|---|---|---|---|---|---|---|---|---|---|
| 0（arm0 基线） | 89.71 | 59.98 | 108.77 | 185.00 | 28.79 | 100.49 / −48.02 | 61.55 | 84.96 | 66.68 |
| 0.06 | 99.63 | **71.67** | 117.49 | **189.15** | 27.06 | 109.77 / −45.12 | 73.15 | 95.16 | 77.97 |
| 0.10 | 106.24 | 79.48 | 123.36 | 192.07 | 25.92 | 115.94 / −43.21 | 80.89 | 101.96 | 85.50 |
| 0.15 | 114.50 | 89.19 | 130.65 | 195.29 | 24.47 | 123.66 / −40.80 | 90.56 | 110.46 | 94.93 |

- **能**：`EXA_LIFT=0.06` 同时满足 p25 71.67（参考 76）与 p95 189.15（参考 189），是这一轮唯一"两头都对上"的设置；`0.08` 内插大约 p25≈75.6 / p95≈190.7。
- **代价**：cliff +9.3（109.77 vs 参考 104.40，从 −3.9 变 +5.4）、近景三框 +11.6/+10.2/+11.3、p50 从 78.2 抬到 88.8。它是**整体提亮暗部**，不是"只抬 p25"——p95 也从 185 抬到 189，只是斜率小（p95 +4.2 / p25 +11.7 = 2.8× 选择性）。
- **它不是原版行为**，只是标定旋钮；**本轮不切默认**。

**结论**

1. 新天空把接前 p95 抬到 249.7、arm0 接后 185.0，但**臂1/臂3 的过冲没有缓解**：臂1 p25 104.06（+28）、p95 229.60（+40.6）；臂3 E=2.504 p25 103.45（+27）、p95 219.37（+30.4）。旧表里"臂1 p25 77.7≈76"是旧帧巧合，不成立。
2. **臂1 = 整体过曝**：cliff +56.1、近景 +44~47、水面 +50、室内 +28~52，p95 230 > 195。失败机制是"把压暗整段删掉"，不是"只修暗部"。
3. **臂2 ≈ 现状但不等于现状**：整帧 −4.1（p25 −3.6 / p95 −7.9），并且**去蓝 11~12.5**（cliff R−B −48.0→−36.8、cliff_big −53.2→−40.7）。它没有改善 p25（反而更暗），只是把 ACES 换成 Hill + 少了一点蓝——**换 ACES 这件事本身在这张图上就是 ±4 级的事**。
4. **臂3 的崖壁 R−B 爆炸是真实效果**（实拍 +23.0 / 002_02 +39.2），根源是 33³ look 的暖偏色，不是离线模拟的假象；`EXA_LUTCONTRIB=0` 能退回 −30.5，但那样臂3 就只剩"arm3 tonemap"，E=2.504 时 p25 103.5 仍然过冲。
5. **最终判定：默认不切换，保持 `EXA_POSTARM=0`**。三条硬条件没有一臂同时满足：臂1/臂3 过 p95 上限且把崖壁与近景推远，臂2 的 p25 反向变差并改了已验收的蓝色基调。所有开关（`EXA_POSTARM`/`EXA_POSTEXPO`/`EXA_LUT`/`EXA_LUTCONTRIB`/`EXA_LUTPOS`/`EXA_LUTSPACE`/`EXA_VIGNETTE`/`EXA_BLOOMSCATTER`/`EXA_SOFTKNEE`/`EXA_LIFT`）全部保留，默认值不变（`EXA_POSTARM=0`、其它不动）。
6. 参考帧是**另一个机位**（崖壁瀑布），整帧分位只能定性；真正可信的是"同一张接前帧被各臂映射成什么"。按这个口径，本轮结论与上一轮一致：arm0 保高光不保暗部（p25 60 vs 76），arm1/arm3 保暗部就冲高光，没有免费午餐。

**坑**

1. **旧离线输入是另一个机位**。`player_p3off.png` 与新帧 mean|d|=74.87，不只是天空换了。以后任何"离线预测 vs 实拍"对账前，先确认输入帧与机位 pin 是同一构图（本轮的判据是离线 arm0 的整帧分位与实拍差 ≤0.3 级）。
2. **`EXA_POST=0` 时 `EXA_SHOT` 不生效**（post 组件根本不挂），必须借 `-exaselftest` 的 `P5SelfTest` frame-20 截图；`EXA_PLAYERCAM` 仍有效。这是一个不改 C# 就能拿接前帧的窄门。
3. **旧 exe 里没有后处理臂代码**：`.NET` 字符串是 UTF-16，`grep -c EXA_POSTARM` 在 dll 上报 0 是假阴性，要对 `utf-16-le` 搜；重打包后 `EXA_POSTARM`/`c01_postlut64`/`EXA_LUTCONTRIB`/`c01_look33` 都能搜到，`Assembly-CSharp.dll` 53760→56832 B，`resources.assets` 98 KB→2.77 MB。
4. **臂1 的 thr 实拍是 1.0864**（不是算出来的 1.0838，`pow` 精度/参数不同），但这不重要——两者都 >1，8 bit 帧恒 k=0。真正重要的是**HDR RT 里有 >1.086 的值**，所以实拍 bloom 没全灭（0.74% 像素、max 70）。
5. **`-Contrib 0` 与 `-Lut 0` 逐位相同**（maxdiff=0），说明 look 是纯乘性混合，没有"先 tonemap 再 look"的路径差。
6. **002_02（ind 机位的 look）在 start 机位是灾难**（p25 136.5、cliff +39.2）：它是按室内 POI 烤的，不能全局用。要么按相机位置吸附，要么继续只留 002_01 且默认 contrib 0。
7. 包体只增 2.6 MB 是"三个 LUT 资产"的量级；若以后要把 64³ 换成 32³ 或压成 RGBA8，先算清 p25/p95 会不会变（本轮没测）。
8. `pack_a.ps1` / `build_a.ps1` 开头无条件下 `Stop-Process Unity*/ExAstrisStation*`——现在是独占环境才安全，多 agent 并存时**不能**直接跑这两个脚本。

**下一步**

- 若还想让 arm0 的 p25 靠近 76：唯一有效且不动 p95 的是 `EXA_LIFT`（0.06 时 p25 71.7 / p95 189.2），但它是标定旋钮，需要先决定"要不要为了对参考而改基线亮度"，并且要接受 cliff +9.3 / 近景 +11。建议先用同机位参考帧确认参考的曝光基线，再决定。
- 臂3 要进默认的前提仍是"解决 look 的色相语义"：002_01 把蓝崖壁烤成品红，说明它的白点/色空间（AP1？DCI？）与我们的 LogC 轴没对上；在搞清 `c01_look33` 的生成侧之前，`EXA_LUTCONTRIB` 只能当开关用。
- 自动曝光不要再用"凑 p25=76"标定（那是另一机位）；等同机位参考帧，或者用 `ConvertEV100ToExposure` + GRN 曲线算 EV100。
- 若要复跑本轮任一臂，脚本与参数见本节"命令"；帧都在 `tmp/cmp/`，离线表在 `tmp/audit/post_arm/new/`。

**共享文件补丁说明**：无。`BuildMapScene2.cs` / `ShowScene.cs` / `BuildPlayer.cs` 与 `rail_nodes2.json` / `materials_array.json` / `bakery.json` 本轮一行未动（`git status --short` 可证）；所有新增开关都在 `ExAstrisPostEffect.cs` + `ExAstrisPost.shader`。

**回归小结**：①回滚臂 maxdiff ≤1（2/0/0/3 px）②`.mat` 三个分布全部命中期望值、新 uniform 0 污染 ③138 张岩石 md5 mismatch 0 ④包体 493.5 MB（+2.6 MB）。

## 2026-12-06 12:45  材质表 v2-safe 的 exe 实拍 A/B + 回滚臂：把"表修正"与"C# 补丁"分开

### 一、命令

```
# 支 A：v2-safe 表 + 新 C#（表 = tmp/matfix/materials_array_v2_safe.json, 282,986 B, sha256 bb2ae7ef...）
powershell -NoProfile -ExecutionPolicy Bypass -File tmp\cmp\build_a.ps1 -Tag matv2a
powershell -NoProfile -ExecutionPolicy Bypass -File tmp\cmp\pack_a.ps1  -Tag matv2a
tmp\cmp\matv2_ab.ps1 -Prefix matv2 -Pose start -Cam "-1089.189,-63.980,111.890,173.3,0" -Wait 22
tmp\cmp\matv2_ab.ps1 -Prefix matv2 -Pose orig  -Cam "-1138.6,-55,143,180,30"   -Wait 22
tmp\cmp\matv2_ab.ps1 -Prefix matv2 -Pose sky   -Cam "-1138.6,-55,143,180,-3"    -Wait 22
tmp\cmp\matv2_ab.ps1 -Prefix matv2 -Pose ind   -Cam "-1100,-58.5,52,165,30"     -Wait 22

# 支 B：回滚臂 = 只把表换回 v1 备份，C# 仍是新的 7 处
Copy-Item D:\tools\test\materials_array.json.bak_20261206 D:\tools\test\materials_array.json -Force
build_a.ps1 -Tag matv2_rollback ; pack_a.ps1 -Tag matv2_rollback
matv2_ab.ps1 -Prefix matv2rollback -Pose ... (四机位同上)

# 收工恢复：v2-safe 表 + 重跑 build/pack，使磁盘 GenMats 与 exe 与表一致
Copy-Item tmp\matfix\materials_array_v2_safe.json D:\tools\test\materials_array.json -Force
build_a.ps1 -Tag matv2_restore ; pack_a.ps1 -Tag matv2_restore   # bytes 517422707，与 matv2a 同尺寸

# 测量 / 定位 / 回归
python tmp\cmp\post_table.py --pose <start|orig|sky|ind> --json stats_<arm>_<pose>.json <png>
python tmp\cmp\matv2_tools.py diff A.png B.png --heat h.png     # maxdiff / 32px 热点
python tmp\cmp\matv2_loc.py --pose <pose>                       # 材质名 -> 屏幕 px
python tmp\cmp\matv2_tools.py crop|box ...
python tmp\cmp\sky_regress.py                                   # .mat 分布 + 138 张岩石
```

实拍恒为原生 `EXA_SHOT` 帧（2560x1566），`EXA_POSTARM=0`，未用 `player_*.png`。`start` 全部带 `EXA_PLAYERCAM=-1089.189,-63.980,111.890,173.3,0`，四机位均未漂移（`[POST] cam` 日志逐位一致）。

### 二、证据

1. **编译**：`matv2a` / `matv2_rollback` / `matv2_restore` 三次 build 全部 `Exiting batchmode successfully`、无 `error CS`。placed=1506 / missing=10 / noMat=0 三支相同；shader 计数才是表的指纹：v2 `BakeryLit=156 + BakeryDecal=7`，回滚臂 `BakeryLit=157 + BakeryDecal=6`（少的那 1 个正是 `M_C02_TriangleWall_Decal_001`，证明表确实被读进 C#）。
2. **表差异实测**（176 条同名，v1 -> v2-safe）：r/g/b 各 81、metallic 5、smooth 12、brushOn 68（64 个 None->1 + 4 个 None->0）、alpha 1，以及只新增不删的 shader/mask/rmgi 等键。smooth==0 的行 v1/v2 都是 29 条 => 62 条"归零"确实已回退。`M_C02_TriangleWall_Decal_001` 的 `alpha` None->True 是唯一的 alpha 变化。
3. **回滚臂与基线逐位相同**：四个机位的整帧 mean/std/p05..p95/grid 与全部 10 个框的 lum/std/R-B **完全相同**；像素 maxdiff = start 3 / orig 2 / sky 2 / ind 21（ind 仅 3 px）。=> **C# 那 7 处在四个验收机位上的视觉贡献 ~0**（AA 级），本轮所有可见变化 100% 来自材质表。
4. **v2 的净效果 = 全局去灰**：67 条 `0.72/0.71/0.69 -> 1,1,1` 是 1.389x albedo。逐框比值可验证：ind iwall 90.36->123.98 = **1.372x**、ifloor 46.74->66.39 = **1.420x**，与 1.389 吻合；水面/天空框基本不动（water_near +0.41、sky_up 逐位不变）。像素层面几乎只朝"更亮"：signed dL 的 min 只有 -39（start，252 px）/ -20（orig，57 px）/ -16（sky，28 px）/ -20（ind，1858 px），其余全为抬升。
5. **`.mat` 回归**：`_ExaFogDensity` = 163x0.0028 + 19x0.00028（预测命中，2 个 T4M 已从 0.00028 变 0.0028）；`_TriScale` = 69x8 + 197x0；`shader`/`brushOn` 作为 .mat 属性出现 **0** 次；138 张 `T_Rock_HLOD_*_D*.png` missing 0 / md5 mismatch 0；包体 517,422,707 B（基线 517,422,955，-248 B）。

### 三、数字

整帧（0..255，post_table；Delta = v2 - 基线）：

| 机位 | v2 mean/std | p25 | p50 | p75 | p95 | grid | 基线 mean | Delta mean |
|---|---|---|---|---|---|---|---|---|
| start | 99.61 / 38.77 | 67.20 | 96.63 | 119.78 | 185.00 | 30.29 | 89.71 | **+9.90** |
| orig | 108.36 / 52.83 | 78.39 | 111.11 | 141.88 | 188.26 | 44.43 | 99.39 | **+8.97** |
| sky | 102.41 / 48.57 | 72.17 | 107.19 | 128.55 | 185.86 | 37.53 | 95.12 | **+7.29** |
| ind | 81.90 / 55.21 | 21.51 | 108.36 | 135.75 | 145.96 | 38.84 | 58.11 | **+23.79** |

逐框 lum / std / R-B（Delta 同序）：

| 框 | v2 | 基线 | Delta | 参考 |
|---|---|---|---|---|
| cliff | 110.07 / 17.18 / -48.83 | 100.49 / 22.59 / -48.02 | **+9.58 / -5.41 / -0.81** | 104.40 / 35.42 / -46.52 |
| deck_near | 63.88 / 20.60 / -46.29 | 61.55 / 13.94 / -45.87 | +2.33 / +6.66 / -0.42 | - |
| deck_mid | 85.63 / 10.96 / -49.73 | 84.96 / 9.27 / -49.68 | +0.67 / +1.69 / -0.05 | - |
| apron | 67.33 / 13.58 / -45.89 | 66.68 / 12.59 / -45.93 | +0.65 / +0.99 / +0.04 | - |
| water_near | 173.90 / 9.32 / -44.55 | 173.49 / 9.47 / -44.86 | +0.41 / -0.15 / +0.31 | - |
| water_far | 136.74 / 7.84 / -69.99 | 132.29 / 9.06 / -71.80 | +4.45 / -1.22 / +1.81 | - |
| sky_up | 175.77 / 25.27 / -22.26 | 175.77 / 25.27 / -22.26 | 0 / 0 / 0 | - |
| cliff_big | 107.97 / 21.95 / -53.37 | 105.04 / 22.97 / -53.19 | +2.93 / -1.02 / -0.18 | - |
| ifloor | 66.39 / 55.09 / -12.14 | 46.74 / 41.63 / -8.43 | +19.65 / +13.46 / -3.71 | - |
| iwall | 123.98 / 39.94 / -25.33 | 90.36 / 32.43 / -21.84 | +33.62 / +7.51 / -3.49 | - |

回滚臂（v1 表 + 新 C#）：上表每一格与基线**逐位相同**；对基线的像素 maxdiff = 3 / 2 / 2 / 21（ndiff 0.0513% / 0.0231% / 0.0224% / 0.0001%）。

重点区域：

| 区域 | 定位 | v1 -> v2 | 判读 |
|---|---|---|---|
| 5 个 billboard 材质 | orig 机位大灯箱 (1240,22)-(1280,45)；start 机位全在 y~740-763 且被列车遮挡 | lum **9.75 -> 90.14**，std 15.32->13.28，R-B -9.38->-22.84，p95 37.0->109.4 | 黑板 -> 浅灰板，**未过曝**（p95 109），纹理结构变可见；仍无发光项 |
| 7 个 Elrond/Decal | 7/7 .mat 走 `ExaAstrisBakeryDecal`（guid 66cf31b5...）+ `m_CustomRenderQueue: 3000` | 四机位 0 px 变化 | `M_C02_TriangleWall_Decal_001` 有 `_MaskTex`、`_Color` 白；只在车厢内部、被车身遮挡，未见不透明块/消失 |
| 2 个 T4M 雾值 | `M_RailwayStation_1_001_T4M` / `_002_T4M` | .mat `_ExaFogDensity: 0.0028`（两文件各 1 例） | 四机位 t4m visible=0，无法目视 |
| 4 个 `_BRUSH=0` | `M_C00_Golden_01` / `M_C01_GeneralBlackFloor_001_01` / `M_C01_GeneralBluekFloor_001_01` / `M_C01_Station_Internal_Mural_001` | .mat 只变 `_Color`；`_BrushStrength` 在 HEAD 与现在都是 0 | 笔刷层本来就没生效，补丁是防御性的，四机位无落点 |

### 四、结论

1. **C# 的 7 处补丁在本轮四个机位上不产生任何像素**（maxdiff <= 3）。这是好消息也是坏消息：好处是表 A/B 干净，坏处是 decal 路由 / T4M 雾值 / brush 这三项**无法用这四个机位验收**。
2. **v2-safe 的视觉内容 ~ 一条 1.389x 的全局提亮**（67 条去灰），不是"局部修 322 格"。整帧 mean +7.3~+23.8，p50 +6~+36，最暗的室内涨幅最大；画面整体变白、变平（cliff std -5.41、ifloor/std 同步抬高）。
3. **唯一有参考的崖壁框三项全部变差**：lum 由 -3.91（-3.7%）变 +5.67（+5.4%）、std 误差 -12.83 -> -18.24、R-B 误差 +1.50 -> -2.31。绝对值都不大，但方向一致：更亮、更平、更偏蓝。
4. **billboard 5 行：不建议单独回退**。它把原先把画面挖出一个纯黑洞（lum 9.75）的大灯箱变成 90.14 的浅灰板，没有过曝也没有高光刺眼（p95 109 vs 背景 141）。真正缺的是"发光项"（原版 Billboard 自发光），不是这 5 行的颜色——回退只能退回黑洞。
5. **判定：不整表切为默认**。理由：唯一有参考的框变差，其余机位无可比参考，而这轮的"修正项"（shader 真名 / M_C02 alpha+mask / brushOn / T4M 雾值）在四机位上本来就是 0 像素或不可见。若将来要采用 v2 的颜色，必须同时把后处理曝光降约 **0.47 EV（1/1.389）** 再重跑，否则基线亮度整体抬 7~24。
6. 回归五项全过（见二.5），包体 -248 B，无新增资产。

### 五、坑

1. `post_table.py --pose all` 会把别的机位的框套到当前图（跨机位尺寸不同），**必须一机位一次**；否则会读出"water_near 在 start 图上"这种假数。
2. v2 不是"局部补丁"，全屏 29.7%/81.5%/38.1%/99.5% 像素都在动。任何"这块没变"的判断都得先做像素 diff，不能靠肉眼。
3. GenMats 是**复用资产**（C# 里明确写了 "Reused .mat assets remember ..."）：`brushOn=0` 只是不再 `SetTexture`，上一轮写进去的 `_BrushTex` guid 仍留在文件里；本工程靠 `_BrushStrength=0` 保证不出笔刷层。要真正清掉得显式 `SetTexture(null)`（本轮未做，不在授权范围）。
4. build 增量 14 s / 首轮编译 66 s；pack ~15 s。整支 A/B 一轮（build+pack+4 实拍）约 3 分钟，别按首轮的 66 s 估。
5. 四机位的 T4M = 0、decal 被遮挡，所以"雾值生效 / decal 未变不透明"只能靠 .mat 数值 + 几何定位说话，不能靠截图。这一点必须写进报告，不能含糊成"已验证"。

### 六、下一步

- 若要认真评估 v2 的颜色：先补"崖壁同机位"的参考帧，或直接把 67 行灰->白单独做成一张表（只留 shader 真名 / M_C02 alpha / brushOn / T4M 雾值），跑一轮"去灰 = 0x"的 arm，才能把"表对不对"与"曝光标定对不对"分开。
- billboard 要像原版，需要给 BakeryLit 加 `_Emission` 或让 billboard 走一条自发光分支；颜色/金属度怎么调都只是"黑洞 vs 灰板"。
- decal / T4M 要目视验收，需要专门机位（站房内 T4M 地面、车厢内壁 decal 正对）。
- 62 条 smooth 归零仍在等 `_NormalTex` B 通道的结论，本轮未碰。

### 七、共享文件补丁说明

**本轮未修改任何共享文件**（`BuildMapScene2.cs` / `ShowScene.cs` / `BuildPlayer.cs` / `rail_nodes2.json` / `materials_array.json` / `bakery.json`）。`materials_array.json` 只在两支之间整文件替换，收工已恢复为 `tmp/matfix/materials_array_v2_safe.json`（sha256 前 16 `bb2ae7efa785f52b`），并用 `-Tag matv2_restore` 重跑 build+pack，使磁盘上的 `Assets/GenMats/*.mat` 与 `Build/ExAstrisStation.exe` 都对应 v2-safe 表（包体 517,422,707 B，与 matv2a 同尺寸）。`BuildMapScene2.cs` 的 `git diff --stat` 仍是 26 插 5 删（主线程那 7 处），本轮未增删。


## 2026-12-06 12:18  材质表 v4 的 exe 实拍 A/B + 回归：88 条 smooth 的正确值在四机位上几乎不可见，可见的只有 14 条彩色 + 5 个 billboard

**这节回答什么**：v4 把 v2 那 67 条 `0.72/0.71/0.69 -> 1,1,1` 去灰回退成 v1 的灰（去掉与曝光标定简并的 1.389x），只保留不与曝光简并的修正（88 条 `smooth = 1 - _Roughness*Bmean`、14 条真实彩色、5 个 billboard 白+metallic=1、新增键）。本轮用 exe 实拍确认：**这些修正到底在画面上值多少**、有没有过曝/反射瑕疵、`.mat` 里最终生效几条、以及整条流程可不可复现。

### 一、命令

```bat
:: 0) 起跑前 tasklist 确认没有别的 Unity；部署 v4 表（整文件替换，唯一允许的三种之一）
copy /Y D:\Desktop\ExAstris\tmp\matfix\materials_array_v4.json D:\tools\test\materials_array.json
sha256sum D:\tools\test\materials_array.json        :: c138443f055f90fe... 与文档一致

:: 1) 编译（build_a.ps1 内部 EXA_BAKERY=1 + Unity batchmode）
powershell -NoProfile -ExecutionPolicy Bypass -File D:\Desktop\ExAstris\tmp\cmp\build_a.ps1 -Tag matv4a

:: 2) 打包 + 四机位实拍（matv2_ab.ps1 内部 EXA_SHOTAT=14 / EXA_POSTARM=0 / 原生 EXA_SHOT，并调 norm_shot.py 去 gAMA/sRGB）
powershell ... pack_a.ps1 -Tag matv4a
powershell ... matv2_ab.ps1 -Prefix matv4 -Pose start -Cam "-1089.189,-63.980,111.890,173.3,0" -Wait 22
powershell ... matv2_ab.ps1 -Prefix matv4 -Pose orig  -Cam "-1138.6,-55,143,180,30"  -Wait 22
powershell ... matv2_ab.ps1 -Prefix matv4 -Pose sky   -Cam "-1138.6,-55,143,180,-3"  -Wait 22
powershell ... matv2_ab.ps1 -Prefix matv4 -Pose ind   -Cam "-1100,-58.5,52,165,30"    -Wait 22

:: 3) 测量（b_boxes.json 是冻结框；grid = 4x64 格均值再取 std）
python tmp/cmp/matv4_measure.py --pose start --json matv4_stats_start.json --base skym3_a1_start.png matv4_start.png
python tmp/cmp/matv4_diff.py   skym3_a1_start.png matv4_start.png --heat matv4diff_start.png
python tmp/cmp/matv4_classify.py skym3_a1_start.png matv4_start.png start   :: hue-shift vs lum-only + clipping
python tmp/cmp/matv4_crop_pair.py skym3_a1_start.png matv4_start.png x0,y0,x1,y1 out.png 4
python tmp/cmp/matv4_gloss.py     :: 表 diff / .mat 终值分发 / 回归 grep；必须 build 结束后跑

:: 4) 回滚臂 + 收工恢复
copy /Y ...\materials_array_v2_safe.json D:\tools\test\materials_array.json
build_a.ps1 -Tag matv4_rollback ; pack_a.ps1 -Tag matv4_rollback ; 四机位 matv4rollback_*
build_a.ps1 -Tag matv4_restore  ; pack_a.ps1 -Tag matv4_restore  ; 复拍 start -> matv4restore_start.png
```

实拍恒为原生 `EXA_SHOT` 帧（2560x1566、f=1504.13、fov 55），`start` 全程带 `EXA_PLAYERCAM=-1089.189,-63.980,111.890,173.3,0`，四次 `[POST] cam` 日志位置/旋转逐位一致，**未漂移**；未使用 PrintWindow 的 `player_*.png`。

### 二、证据

1. **编译与打包**：`matv4a` build `Exiting batchmode successfully`、`error CS` 0；`pack` `result=Succeeded bytes=517422707`。shader 指纹 `Triplanar=7 BakeryLit=156 Cloud=4 BakeryDecal=7 Water=2` 与 v2-safe 相同（v4 保留了 v2 的 shader 真名，所以 decal 计数不再变化）。`matv4_rollback` / `matv4_restore` 同样成功、同样 517,422,707 B。
2. **表确实进包**：部署后 sha256 前 16 位 `c138443f055f90fe` 与文档一致；表 diff（176 条同名，v4 vs v1）只有 r/g/b 各 14、metallic 5、smooth 88、scale 0 四类，没有别的键漂移；`.mat` 终值与表值逐条对得上（见二.5）。若表没进包，四机位不可能出现 ind 那块蓝色面板与 orig 的 billboard 变化。
3. **像素级差异极小**：v4 对基线 changed px = 0.188% / 0.268% / 0.236% / **1.495%**（ind 最大，全是那块蓝墙），maxdiff 107 / 130 / 124 / 31。分类（|ΔR-B|>12 记为色相变化）：start 14.4% 色相 + 85.6% 纯亮度；orig 42.1% / 57.9%；sky 37.1% / 62.9%；ind 92.5% / 7.5%。**所以 88 条 smooth 的作用面就是那 57~86% 的"纯亮度"像素，量级 +5~+9 灰度。**
4. **没有过曝、没有环境反射瑕疵**：两臂 `>=250` 的像素都是 **0** 个，max lum 210.9 / 219.0 / 205.2 / 215.6 逐机位不变，`newly_clipped=0`。高光 crop（`matv4_crop_start_gold.png` 金色饰件、`matv4_crop_start_deck.png`/`_deckmid.png` 广场砖、`matv4_crop_orig_trainwall.png` 列车侧墙）左右并排看：**没有噪点、没有色带、没有镜面爆点**，只有广场砖上一层很薄的 sheen（+2~+5）。
5. **`.mat` 终值**：176 个 `.mat` 全部带 `_Glossiness`，无缺失；88 条 smooth 改动里 **73 条吃到了 v4 值、15 条被强制成 0.62**（14 条 `metalTrim`：`M_C01_GeneralMetal_001_01/02/03/06/07`、`M_C02_MetalBox_001_01`、`M_C01_GeneraMetalSkirtingLine_001_01` 等 metallic>=0.9 且名字含 Metal/ColumnHead/Columnbase/Handrail/Pillar/Skirting；第 15 条是 `M_C01_GeneralBluekFloor_001_01` 走 `EXA_FLOORGLOSS` 地面规则）。**任务里预估的"13 条金属"实测是 14 条**。吃的例子：`M_C00_Golden_01` 0.916、`M_C01_GeneralBlackFloor_001_01` 0.835、`M_C01_Desk_001` 0.814、`M_C01_Chair_001` 0.514；被覆盖的例子：`M_C01_GeneralMetal_001_02/03` 表值 0.934 -> 实际 0.62。
6. **回归五项**：① 138 对 `T_Rock_HLOD_*_D*.png` vs `.orig.png` **missing 0 / md5 mismatch 0**；② `_ExaFogDensity` = **163x0.0028 + 19x0.00028**（全工程 182 个 `.mat`），`_TriScale` = **69x8 + 197x0**（266 个 `.mat`）；③ 新 uniform（`_SmoothV4`/`_V4Flag`/`slotsRaw`/`brushOn` 等）在 `.mat` 出现 **0 次**；④ 回滚臂见三.4；⑤ 包体 **517,422,707 B，与 v2-safe 基线一模一样（0 B 变化）**，三支 build 同尺寸。
7. **收工态一致**：磁盘表恢复成 v2-safe（sha `bb2ae7ef...`），`-Tag matv4_restore` build+pack 后再拍 `start`，与 `matv4rollback_start.png` 像素 `maxdiff=2 / ndiff=15 px`、整帧数字 99.61/38.77/p25 67.20/p95 185.00 逐位相同 => **磁盘上的表、`Assets/GenMats/*.mat`、exe 三者一致**。

### 三、数字

整帧（0..255；Delta = v4 − 基线；grid = 4x64 格均值 std）：

| 机位 | v4 mean/std | p05 | p25 | p50 | p75 | p95 | grid | Δmean | Δp95 | Δgrid |
|---|---|---|---|---|---|---|---|---|---|---|
| start | 89.73 / 39.52 | 46.34 | 59.99 | 78.25 | 108.79 | 185.00 | 28.78 | +0.02 | 0.00 | -0.01 |
| orig | 99.48 / 56.56 | 12.15 | 53.09 | 102.32 | 137.24 | 188.26 | 48.73 | +0.09 | 0.00 | -0.09 |
| sky | 95.20 / 51.95 | 12.01 | 61.23 | 100.97 | 123.27 | 185.65 | 41.64 | +0.08 | 0.00 | -0.04 |
| ind | 57.99 / 41.87 | 9.86 | 13.65 | 72.11 | 97.59 | 108.70 | 28.60 | **-0.12** | 0.00 | +0.03 |

逐框 lum / std / R-B（括号里是 v4 − 基线）：

| 框 | v4 | Δ | 参考（只有 cliff 有） |
|---|---|---|---|
| cliff | 100.49 / 22.59 / -48.02 | 0.00 / 0.00 / 0.00 | 104.40 / 35.42 / -46.52（误差 -3.91 / -12.83 / +1.50） |
| deck_near | 61.55 / 13.94 / -45.87 | 0 / 0 / 0 | - |
| deck_mid | 84.98 / 9.37 / -49.72 | +0.02 / +0.10 / -0.04 | - |
| apron | 66.68 / 12.59 / -45.93 | 0 / 0 / 0 | - |
| water_near | 173.50 / 9.47 / -44.86 | +0.01 / 0.00 / 0.00 | - |
| water_far | 132.29 / 9.06 / -71.80 | 0 / 0 / 0 | - |
| sky_up | 175.77 / 25.27 / -22.26 | 0 / 0 / 0 | - |
| cliff_big | 105.04 / 22.97 / -53.19 | 0 / 0 / 0 | - |
| ifloor | 46.74 / 41.63 / -8.43 | 0 / 0 / 0 | - |
| iwall | 90.36 / 32.43 / -21.84 | 0 / 0 / 0 | - |

框内 changed px（v4 vs 基线，说明"为什么框 Δ≈0"）：

| 机位.框 | changed px | 占比 | mean dL | min / max |
|---|---|---|---|---|
| start.deck_mid | 842 | 0.752% | +2.48 | -39.13 / +26.41 |
| start.deck_far | 10 | 0.019% | -13.11 | -14.47 / 0 |
| orig.plaza_top | 1753 | 3.506% | +0.46 | -26.73 / +29.27 |
| sky.plaza_deck | 2045 | 1.024% | -0.77 | -25.66 / +27.63 |
| start 其余 6 框 / orig 其余 3 框 / sky 其余 3 框 / ind 两框 | 0 | - | - | - |

重点区域：

| 区域 | 定位 | v1 -> v4 | 判读 |
|---|---|---|---|
| 5 个 billboard | orig 大灯箱 **(1240,22)-(1280,45)**（刻意用上一轮 v2 节的同一框，数字可直接接上） | lum **9.75 -> 88.64**，std 15.32->11.70，R-B -9.38->-22.73，p95 37.00->106.96（同框 v2 = 90.14 / 13.28 / -22.84 / 109.37） | 黑洞 -> 亮板，**基本逐位保持 v2 的修复效果**：只差 lum -1.50 / std -1.58 / p95 -2.41（来自 billboard 自身也吃 88 条 smooth：0.15 -> 0.316/0/0.539/0.539，环境反射更锐）。未过曝 |
| ind 蓝色墙板 | (650,290) 附近，两块 | (84,94,107) -> (53,74,121)，**dL -19.9** | v1 灰 -> v4 深蓝（`M_C01_GeneralBlue_001_01` 0.53/0.59/0.745，metallic=1）。四机位里**唯一面积较大、肉眼一眼能看出**的变化 |
| start 蓝色补丁 | (1192,704) | (16,21,27) -> (98,120,134)，**dL +96** | 同一族蓝色材质：v1 那条是暗带，v4 把连续蓝面接上了。面积小（~1k px），不是高光爆点 |
| 金色饰件 / 广场砖 / 列车侧墙 | `matv4_crop_start_gold.png` / `_deck*.png` / `_orig_trainwall.png` | 框值 ±0.1 内 | 只有薄 sheen，无瑕疵 |

回滚臂（v2-safe 表，同 flow）：

| 机位 | 实测 | 任务给定"上一轮 v2-safe" | maxdiff |
|---|---|---|---|
| start | 99.61 / 38.77 / p25 67.20 / p95 185.00 | 99.61 / 38.77 / 67.20 / 185.00 | **0.00** |
| cliff | 110.07 / 17.18 / -48.83 | 110.07 / 17.18 / -48.83 | **0.00** |
| ifloor | 66.39 / 55.09 / -12.14 | 66.39 / 55.09 / -12.14 | **0.00** |
| iwall | 123.98 / 39.94 / -25.33 | 123.98 / 39.94 / -25.33 | **0.00** |

与上一轮 `matv2_*.png` 的像素差：maxdiff 1 / 1 / 55 / 21，ndiff 4 / 8 / 13 / 4 px（全在 0.0004% 以内，AA 级）=> **流程可复现**。

### 四、结论

1. **v4 的四机位亮度与 v1 基线同级**（整帧 |Δmean| <= 0.12、|Δp95| <= 0.00、|Δgrid| <= 0.09）。v2 那条 1.389x 提亮已经彻底去掉，`EXA_EXPOSURE=0.55` 仍标定在正确的暗端上。
2. **88 条 smooth 的净效果：几乎不可见，且方向是"轻微变亮 + 高光更锐"，不是过曝。** 只有 0.19~0.27% 的像素在动（ind 除外），纯亮度类像素 mean +5~+9、单点最大 +51.7；ind 是唯一轻微变暗（-0.12 整帧、纯亮度像素 mean -4.0），因为室内分支不用 env mip，只受 `specPow` 变锐影响。**没有任何过曝高光、没有反射噪点/色带、没有镜面爆点**（0 个 >=250 像素、newly_clipped=0、四张高光 crop 并排看干净）。
   - 机制上这也解释了为什么"正确值"看不见：`ExAstrisBakeryLit.shader` 里 `_Glossiness` 只进两处——`envMip = _EnvMip * (1.35 - 0.95*gloss)`（换环境反射 mip）和 `specPow = _SpecPower * exp2(6*(gloss-0.35))`（换高光锐度）。天空 pano 是低频的，室内又走解析暖色分支，所以 smooth 从 0.35 拉到 0.9 只值几个灰度。**它是"数据正确性"修正，不是"视觉收益"修正。**
3. **14 条真实彩色 + 5 个 billboard：**
   - billboard 保持 v2 的修复（同框 9.75 -> 88.64，v2 是 90.14，只差 -1.50），**不建议回退**——退回就是退回黑洞。差值来自 billboard 自身也吃 88 条 smooth（0.15 -> 0.316/0/0.539/0.539），1.5 个灰度肉眼不可见，**不需要为此把这 5 行的 smooth 钉回 0.15**。
   - 14 条彩色里真正有画面的是 `M_C01_GeneralBlue_001_01` 一族（ind 大块灰 -> 深蓝 -19.9、start 小块 +96）。颜色本身合理（蓝灰金属面板），但它把 ind 一面大墙压暗了 ~20 灰度，**是否更接近原版无法用现有参考判定**（唯一参考帧是崖壁瀑布机位，室内无参考）。其余彩色（烟 1.498、SkyCube 两色、ExteriorWalLeaking、TriangleWall、UniversalPattern）在四机位上看不到落点或落在 0.1 灰度内。
4. **崖壁框：不需要单独回退 rock。** cliff 三项 Δ 全是 0.00。
   **但原因是坏消息**：`M_Rock_HLOD_*` 69 条的 smooth 在 v1 和 v4 里**完全一样**（49x0.22 + 20x0.0），**任务里说的 0.164 建议值根本没有进 v4 表**（全表只有无关的 `M_C01_Rock_003_01=0.164`）。所以"rock 的 smooth 建议单独回退"这句话本轮不成立——不是回退成功，是压根没切。若主线程本意是要 0.164，那需要重新生成一份表再跑；本轮按"只换给定三个文件"的规矩没有动。
5. **`.mat` 最终 `_Glossiness` 分布**：176 条里 `0.0` 22 条、`0.22` 49 条、`0.35` 10 条、`0.62` 15 条，其余 80 条散在 0.514/0.548/0.559/0.588/0.589/0.627/0.659/0.684/0.696/0.711/0.72/0.781/0.814/0.835/0.866/0.916 等 16 档。**88 条 smooth 改动中 73 条生效、15 条被覆盖**（14 条 metalTrim + 1 条地面规则）。
6. **回归五项全过**（二.6），包体 **0 B 变化**，无新增资产。
7. **判定：默认保留 v4。** 理由：与基线同级无回归、无过曝无瑕疵、billboard 黑洞仍修好、ind 蓝板是合理色、崖壁 0 变化（且 rock 0.164 没进表，无"该不该回退"的问题）、并且去掉了 v2 与曝光简并的 1.389x。**不需要给"只切一部分"的剔除名单**——88 条 smooth 里没有一条被实测证明有害（15 条被覆盖的也不是 v4 的错，是既有 metalTrim 规则）。
   - 但要说清楚：**保留 v4 的理由是"无风险 + 数据正确"，不是"画面变好"**。四机位上看不到 smooth 的收益；可见收益只有 billboard 和蓝板两处，而这两处 v2 就已经有了。如果主线程的目标是"最小改动、只要可见收益"，只保留 5 billboard + 14 彩色 + 新增键、把 88 条 smooth 暂缓，也不会损失任何已测数字（唯一副作用是 billboard 会回到 v2 的 90.14，比现在亮 1.50）。
   - 不建议整表回退到 v1：会退回黑洞 billboard、灰蓝面板、灰色调。

### 五、坑

1. **build 进行中不要读 `Assets/GenMats/*.mat`**。我在 rollback build 期间跑了一次 gloss 审计，读到 `M_C00_Golden_01.mat` 不存在、其余值也在半写状态（那次输出全部作废）。`.mat` 审计必须等 `Exiting batchmode successfully` 之后。正确的那次审计见二.5。
2. **两次同表的 pack 不是字节一致的**：`matv4_rollback` 与 `matv4_restore` 的 `_Data` 树 sha256 不同（`ba3dc2b7...` vs `f6b464a0...`），但总大小同为 517,422,707 B、复拍 maxdiff=2/15 px。**别拿 exe/树哈希当"表一致"的证据**，要用"同机位复拍 + 逐位数字"。
3. 包体大小对表不敏感：v4 表比 v2-safe 大 282 B，但 pack 后同样是 517,422,707 B。**大小相同不能证明内容相同**。
4. `build_a.ps1` 会重写 `Assets/Scenes/RailwayStation.unity`（场景内嵌 Material 块整体 re-serialize，270290 插 / 270290 删，`m_SkyboxMaterial fileID` 都变了）。这是 EXA_BAKERY 的副产物，不是我手改；但它会让 `git status` 一直有这条。
5. `matv2_ab.ps1` 必须带 `-Cam`，否则 `start` 会漂到完全不同的机位；四机位都要看 `[POST] cam` 日志确认 pin 住。
6. `_Glossiness` 在 `ExAstrisBakeryLit.shader` 里只影响 env mip 和高光指数，**不改漫反射、不改曝光**——所以"把 smooth 调到正确值"不会、也不应该让画面变亮多少；谁要是拿亮度变化来验收 smooth，会得出"没生效"的错误结论。真正的证据是 `.mat` 数值 + `specPow` 那几行代码。

### 六、下一步

- 若要验证 rock 的 0.164：需要新表（本轮不许），并在**崖壁同机位**（不是这四个验收机位）上比，才能和 104.40/35.42/-46.52 的参考谈误差。
- 若要判 ind 蓝板对不对：需要一张站内/车厢的参考帧，现在四机位里室内没有参考。
- smooth 的风险面（运动中 env 反射闪烁 / TAA 下高光 crawling）静态四帧测不到，要动图或连续帧才能验。
- 若采用"只留 billboard + 彩色"的最小方案：把 88 条 smooth 恢复成 v1 值即可，预期四机位数字与 v1 基线逐位相同（除 billboard），可复用本轮 `matv4_rollback` 的流程。

### 七、共享文件补丁说明

**本轮未修改任何共享文件**：`Assets/Editor/BuildMapScene2.cs`、`Assets/Editor/ShowScene.cs`、`Assets/Editor/BuildPlayer.cs`、`rail_nodes2.json`、`bakery.json` 全部原样。`materials_array.json` 只做整文件替换（v4 -> 回滚臂换成 v2-safe -> 收工再换回 v2-safe 并重跑），收工已恢复为 `tmp/matfix/materials_array_v2_safe.json`（sha256 前 16 `bb2ae7ef...`），并用 `-Tag matv4_restore` 重跑 build+pack，复拍确认 exe 与磁盘表一致。
新增文件只在 `tmp/cmp/`：`matv4_measure.py`、`matv4_diff.py`、`matv4_classify.py`、`matv4_gloss.py`、`matv4_crop_pair.py`，截图 `matv4_<pose>.png`、`matv4rollback_<pose>.png`、`matv4restore_start.png`、`matv4diff_<pose>.png`、`matv4_crop_*.png`、`pack_matv4*.log`、`matv4_stats_*.json`。

**两个仓库 `git status --short`（收工时）**：

```
[ExAstris]
 M "DEVLOG-B-材质光照.md"

[ExportedProject]   83 个 M，其中：
 M Assets/GenMats/*.mat                      (83 个，EXA_BAKERY 由表重写，收工对应 v2-safe)
 M Assets/Scenes/RailwayStation.unity       (build 重写场景内嵌材质，270290/270290 行，非手改)
```

未 commit。

## 2026-12-06 12:55  原版自动曝光（GRNAutoExposure）实现 + 实拍：我方 E=1.404（不是 2.5），画面整体过冲，**默认保持 `EXA_AE=0`**

> 本轮先接的是"把 p25 59.99 拉到 76"的静态旋钮目标；12:49 主线程依据 `tmp/audit/autoexp/autoexp-2026-12-06.md` 判定**该目标作废**（参考帧 76 里含 +1.3 stop 自动增曝），改为"实现原版自动曝光这一级"。前面半天的 `EXA_EXPOSURE`/`LIFT`/`HIGAIN`/`SAT` 枚举因此只作诊断保留，不再作为验收依据。

### 一、命令

```bat
set PY=C:/Users/ASUS/.dsh/dsh-runtimes/dsh-primary-runtime/dependencies/python/python.exe
cd D:\Desktop\ExAstris

:: 1) 离线：四机位 EXA_POST=0 接前帧（preshot.ps1 走 -exaselftest 的原生截图，不用 PrintWindow）
powershell -NoProfile -ExecutionPolicy Bypass -File tmp\cmp\preshot.ps1 -Pose start -Cam "-1089.189,-63.980,111.890,173.3,0" -Tag prebase
powershell -NoProfile -ExecutionPolicy Bypass -File tmp\cmp\preshot.ps1 -Pose orig  -Cam "-1138.6,-55,143,180,30"  -Tag prebase
powershell -NoProfile -ExecutionPolicy Bypass -File tmp\cmp\preshot.ps1 -Pose sky   -Cam "-1138.6,-55,143,180,-3"  -Tag prebase
powershell -NoProfile -ExecutionPolicy Bypass -File tmp\cmp\preshot.ps1 -Pose ind   -Cam "-1100,-58.5,52,165,30"   -Tag prebase

:: 2) 离线复算原版直方图（半分辨率 + 等权 (r+g+b)/3 + 15 槽 + 6 点曲线）
%PY% tmp\cmp\ae_offline.py --sweep

:: 3) Unity build + pack（单进程，build 结束才读 .mat）
powershell -NoProfile -ExecutionPolicy Bypass -File tmp\cmp\build_a.ps1 -Tag ae1
powershell -NoProfile -ExecutionPolicy Bypass -File tmp\cmp\pack_a.ps1  -Tag ae1

:: 4) 实拍：EXA_AE=0 复拍（证明默认不变）+ EXA_AE=1 四机位
powershell -NoProfile -ExecutionPolicy Bypass -File tmp\cmp\postfix_run.ps1 -Tag b0b -Arm 0 -EnvSpec "EXA_AE=0" -Wait 24
powershell -NoProfile -ExecutionPolicy Bypass -File tmp\cmp\postfix_run.ps1 -Tag ae1 -Arm 0 -EnvSpec "EXA_AE=1" -Wait 24

:: 5) 回滚验证（新包 EXA_POST=0 复拍）
powershell -NoProfile -ExecutionPolicy Bypass -File tmp\cmp\preshot.ps1 -Pose start -Cam "-1089.189,-63.980,111.890,173.3,0" -Tag postroll

:: 6) 统计 / 回归
%PY% tmp\cmp\postfix_table.py b0 ae1 --json tmp\cmp\ae1_stats.json
```

### 二、证据

**1. 域问题：选 B（源是 Gamma 空间，直方图前逐通道 `pow(c,2.2)` 逆回线性），不是 A（没开 HDR 相机、没改渲染管线）。**
- `ProjectSettings/ProjectSettings.asset:56` → `m_ActiveColorSpace: 0`（**Gamma**）；运行时日志 `[POST] chain active arm=0 src=2560x1566 fmt=ARGBHalf`。⇒ `OnRenderImage` 拿到的是 **HDR 但 Gamma 编码**的半浮点缓冲（值可 >1，不是 sRGB 8-bit）。`b_post_sim.py` 把同一张 PNG 当输入能复现实拍 ±0.1，也证明 shader 看到的数值就是 PNG 里的显示值。
- 原版直方图跑在**线性 HDR、tonemap 之前**。我们只有 Gamma 编码，所以按 shader 自己的约定用 `pow(c,2.2)` 逆。**误差来源与量级**：
  - (i) Gamma 空间里光照乘法是"乘法在编码后做"，不是线性光，逆回去只是近似；这份场景里没有强 HDR 光源，误差落在 <0.05 EV（见下表 in-engine vs offline）。
  - (ii) 离线用的 PNG 把 >1 高光夹到 1.0，会**压低** EV ⇒ 离线 E 略偏高；实拍 ReadPixels 直接读 ARGBHalf（保留 >1），所以实拍 EV 才是准的。实测两边差 0.001/0.053/0.003/0.005 EV ⇒ 这个夹断在四机位上可忽略。
- 没有选 A 的理由：相机本来就是 `hdr=True` 的 ARGBHalf，但项目是 Gamma 色彩空间，整条链（`pow 2.2`、bloom 阈值、ACES、HIGAIN）都是按显示域标定的；改成线性 HDR 会把已验收的四个机位全部推倒重来，且 `EXA_AE=0` 时连一帧都不能变。

**2. 实现（只改 `Assets/Scripts/PC/ExAstrisPostEffect.cs`，shader 零改动）**
- 新增 `EXA_AE`（默认 **未设 = 0**）。`EXA_AE=1` 且 `arm==0` 才启用；其它 arm 打 warning 忽略。
- `MeasureAE(src)`：`Graphics.Blit` 到 **1/2 分辨率 ARGBHalf**（对齐原版 `GetResolution(0.5f,false)`）→ `ReadPixels` → 逐像元 `r'=pow(r,2.2)`、`lum=(r'+g'+b')/3`（**等权**）→ `log2` → clamp[−8,4] → `bin=min(trunc(norm*15.99984)+1,15)` → 按 15 槽（bin 下边界代表 EV）加权平均 → `E=clamp(curve(EV)+0.18/min(2^EV,8),1,6)`；曲线用 c01 全局 6 点**分段线性**（Unity 是 clamped cubic Hermite，本曲线差 <0.02）。
- `UpdateAE`：每 0.5 s 重测一次；`_aeCurrent=Mathf.Lerp(_aeCurrent,_aeTarget,clamp01(2*dt))`（原版 `lerpUp/Down=2.0`、`Mathf.Lerp(current,target,speed*dt)`），初值 1.0。
- 曝光注入点 = 现有 `_Exposure`（pass3 里 `pow(c,2.2)*_Exposure`，正好是"tonemap 前的线性乘"）。`EXA_EXPOSURE` 显式给出时做手动覆盖（AE 只打日志不接管）。
- 默认路径：`_ae=false` ⇒ 不建 RT、不 ReadPixels、`_mat.SetFloat("_Exposure", _exposure)` 与改前**同一行**。`EXA_AE` 只加进日志（`ae=on/off`）。

**3. 实测 EV/E（原版公式，实拍日志逐帧稳定）**

| 机位 | 测得的 EV | E | comp | 2^EV | 与参考推断 −4.11 的差 |
|---|---|---|---|---|---|
| start | **−2.692** | **1.404** | +0.241 | 0.1548 | **+1.42 stop（我方更亮）** |
| orig | −2.840 | 1.495 | +0.207 | 0.1397 | +1.27 stop |
| sky | −2.851 | 1.503 | +0.204 | 0.1386 | +1.26 stop |
| ind | −4.482 | 2.918 | −1.106 | 0.0447 | −0.37 stop |

离线 numpy 同款直方图（`ae_offline.py`）给的是 start −2.693 / E 1.405、orig −2.893 / 1.531、sky −2.854 / 1.505、ind −4.477 / 2.912。**实拍与离线差 0.001…0.053 EV**，说明 C# 复刻是对的，差异来自 PNG 高光夹断，不是算法。

⇒ **关键结论：我方 start 机位的场景几何平均线性亮度是 0.155，比"参考 p25=76 反推的 0.0579"亮 1.42 stop。** 原版自动曝光的下限是 clamp 1.0（E 永远 ≥1），所以它**只能把我们的画面再提亮**，不可能把 p25 拉回 76。参考帧那 76 里的 +1.3 stop 增曝，在**原版场景**上成立；换到我们这套偏亮的重建场景，同样的自动曝光会过冲。

**4. 离线预测 vs 实拍（start 机位，arm0 其余旋钮不动，E 取测得值）**

| | p25 | p50 | p75 | p95 | 崖壁 lum | 崖壁 std | 崖壁 R−B |
|---|---|---|---|---|---|---|---|
| 离线预测（E=1.404） | 109.28 | 132.96 | 162.74 | 207.43 | 153.03 | 22.44 | −38.28 |
| **实拍 EXA_AE=1** | **109.15** | **132.77** | **162.70** | **207.93** | **152.97** | **22.45** | **−38.28** |

预测链（`b_post_sim.py` 的 arm0 复算）在 E 上直接乘，四机位逐个对得上，说明"AE 只是换了一个曝光常数"这件事在数值上是闭合的。

**5. 四机位实测（`tmp/cmp/ae1_table.txt`、截图 `tmp/cmp/postfix_ae1_*.png`）**

| 机位 | 组 | mean/std | p25 | p50 | p75 | p95 | clip≥250 | maxlum | newly_clipped |
|---|---|---|---|---|---|---|---|---|---|
| start | b0 | 89.73/39.52 | 59.99 | 78.25 | 108.79 | 185.00 | 0 | 210.9 | 0 |
| start | ae1 | 137.53/36.83 | **109.15** | 132.77 | 162.70 | 207.93 | 0 | 218.4 | 0 |
| orig | b0 | 99.48/56.56 | 53.09 | 102.32 | 137.24 | 188.26 | 0 | 219.0 | 0 |
| orig | ae1 | 140.02/61.62 | 102.89 | 159.11 | 185.03 | 209.88 | 0 | 219.0 | 0 |
| sky | b0 | 95.20/51.95 | 61.23 | 100.97 | 123.27 | 185.65 | 0 | 205.2 | 0 |
| sky | ae1 | 138.59/58.61 | 112.33 | 159.16 | 176.76 | 208.93 | 0 | 216.2 | 0 |
| ind | b0 | 57.99/41.87 | 13.65 | 72.11 | 97.59 | 108.70 | 0 | 215.6 | 0 |
| ind | ae1 | 120.48/69.26 | 41.80 | 166.68 | 186.17 | 191.94 | 0 | 219.0 | 0 |

逐框 Δ（ae1 − b0，lum / std / R−B）：

| 框 | Δlum | Δstd | ΔR−B |
|---|---|---|---|
| start cliff | **+52.47** | −0.14 | **+9.74**（−48.02 → −38.28，去蓝） |
| start deck_near | +48.28 | +2.56 | −16.20（更蓝） |
| start deck_mid | +54.76 | +1.75 | −1.16 |
| start apron | +50.46 | +3.20 | −11.82 |
| orig water_near | +29.93 | −5.17 | +24.51（湖面发灰白） |
| orig water_far | +49.02 | −3.26 | +23.30 |
| sky sky_up | +27.05 | −10.07 | +5.77（云层糊掉） |
| sky cliff_big | +54.99 | +2.09 | +10.72 |
| ind ifloor | +52.82 | +28.07 | −1.95 |
| ind iwall | +79.32 | +13.98 | +8.67 |

过曝三项：**四机位 `clip≥250` 全 0、`newly_clipped` 全 0、`maxlum` 205–219（<250）**。所以 AE 的坏处不是"过曝到白"，而是**整体提亮 + 低对比度化**（start std 39.52→36.83，sky_up std 25.27→15.20，水面 std 9.47→4.30）。

**6. 回归四项**
- **回滚**：新包 `EXA_POST=0` 复拍 vs 本轮接前帧 → **maxdiff 1，仅 6/4,008,960 像元**（±1，截图时序/抖动），等价逐位不变。
- **默认不变**：改前 b0 vs 新包 `EXA_AE=0` 复拍 → 7–15 像元差、start ≤1、sky/ind 局部 ≤33（天空/云随时间漂移；代码路径与改前同一行）。`EXA_AE=1` vs b0：maxdiff 60、mean|Δ| 47.21（效果确实生效）。
- **`.mat` 污染**：1145 个 `.mat` 里 `_ExaFogDensity` 163×0.0028 + 19×0.00028、`_TriScale` 69×8 + 197×0、新 AE 字符串 0 次。全部符合预期。
- **岩石贴图**：138 对 `T_Rock_HLOD_*_D*.png` vs `.orig.png`，md5 mismatch **0**。
- **包体**：`ExAstrisStation.exe` 653,824 B 不变；`_Data` 480,318,967 B（上一版 480,315,895，**+3,072 B**）；`[BUILD] result bytes=517,426,563`（上一版 517,422,707，+3,856 B）。增量来自 C# 新增代码与调试字符串，未新增资产。

### 三、数字（一句话）

在我方场景上，原版自动曝光算出的 **EV=−2.69 / E=1.40**（不是报告推断的 −4.11 / 2.50）；把它接到现有 arm0 链上，**start p25 60→109、p95 185→208、崖壁 100.5→153.0、崖壁 R−B −48.0→−38.3**，三个有参考的轴**全部更远**（p25 误差 16.0→33.2，p95 误差 4.0→18.9，崖壁 lum 误差 3.9→48.6），无参考的近景/水面/室内 Δlum +29…+79。

### 四、结论

1. **默认保持 `EXA_AE=0`（现状），不切自动曝光。** 判据是任务给的三条优先级：①三个有参考的轴总误差最小 —— 基线全胜；②无参考的框不被推到极端 —— AE 把近景/水面/室内统一 +30…+79 lum，水面 std 掉到 4–6（糊）；③崖壁 R−B 明显偏离 −46.52 —— AE 到 −38.28（去蓝 9.7），基线 −48.02（差 1.5）。
2. **不是实现错了**：实拍 EV 与离线 numpy 差 ≤0.05 EV，四机位预测/实测 p25–p95 差 ≤0.5 灰阶。问题在**输入场景**：我方 tonemap 前的几何平均线性亮度 0.155，比参考反推值 0.058 亮 **1.42 stop**。
3. **卡点（也是"为什么 AE 救不了 p25"）**：原版 AE 的 clamp 下限是 1.0，E 永远 ≥1。而我们的 arm0 链在 **E=1.0** 时 p25 已经是 89.5（实测/离线一致），**高于参考 76**。也就是说：参考的 76 在我们这套链上对应 E≈0.72，而 AE 给不了 <1 的曝光。要把 p25 拉回 76，只能动**场景亮度 / tonemap / 压暗项**，不是曝光。
4. 顺带确认两个报告没定的点：`ind` 机位 EV=−4.48、E=2.92（唯一贴近报告 2.0–2.9 区间的机位）；`exposureModification` 确未实现（无读取点）。

### 五、坑

1. **"p25=76"这个目标本身被推翻**。参考帧含自动增曝，把它当"无增曝基线"会把缺口估大一档；本轮所有静态旋钮表（`postfix_predict.json`）只能当"改变曝光会怎样"的响应曲线用，不能当验收表。
2. **`EXA_POST=0` 时 `EXA_SHOT` 是空操作**（组件根本没挂上）。要接前帧只能用 `tmp/cmp/preshot.ps1`（`-exaselftest`，P5SelfTest 在第 20 帧 ScreenCapture、30 帧退出）。
3. **`OnRenderImage` 的 src 是 ARGBHalf（HDR）但 Gamma 编码**：既不能当 8-bit 显示值直接读，也不能当线性 HDR。`fmt` 见日志；`m_ActiveColorSpace: 0` 是根因。
4. **离线 PNG 的 >1 高光被夹到 1.0**，所以离线 EV 会略偏低（E 略偏高）；实拍 ReadPixels 才准。四机位上差 ≤0.05 EV，但别在别的更亮的机位沿用这个结论。
5. **半分辨率 ReadPixels 很贵**：1280×783 `GetPixels()` 每次 ~1M Color（16 MB 分配），我按 0.5 s 一次节流；如果将来要常开，得改 ComputeShader 或降到 1/4，否则会有 GC 尖峰。
6. 曲线用**分段线性**（与 audit 的 calc.py 同口径）；Unity 实际是 clamped cubic Hermite，本曲线上 |Δcomp|<0.02。要逐位对齐原版得把曲线插值也复刻。
7. `build_a.ps1` 会整体重写 `Assets/Scenes/RailwayStation.unity`（fileID 全换，304215 插/删），这是 EXA_BAKERY 的副产物，不是手改；`git status` 会一直有这条。
8. build 没结束时读 `.mat` 会读到半写状态 —— 本轮 `.mat` 审计全部在 `Exiting batchmode successfully` 之后跑。

### 六、下一步

1. 若还想要"参考 p25=76"：先查**场景/材质整体亮度**（同曝光 E=1 下我方 p25 89.5 vs 参考 76，差 0.24 stop）与 **tonemap 差异**（Narkowicz vs Hill），而不是继续调曝光；AE 只能往上加，数学上到不了 76。
2. 若要保留 AE 作为"动态曝光"能力：先在**暗场**（ind，E=2.92）上验证它是否让室内更接近原版；室内目前没有参考帧，只能拿"是否过曝/是否糊"当弱判据。
3. 若要逐位复刻原版：需要 (a) 线性 HDR 输入（改色彩空间/管线，代价大），(b) 曲线 cubic Hermite 插值，(c) 原版 `LuminanceHistogramCS` 的 16 线程槽语义（我们目前是逐像元计数，等价于无竞争的理想情况）。
4. 未验证：原版 `ExecuteForUberPass` 末尾那段 "读回上一帧再混 20%" 的二次混合（audit 未解出 property 名）；动态场景下的收敛速度（我们只在静态四机位测）。

### 七、共享文件补丁说明

**只改了 `Assets/Scripts/PC/ExAstrisPostEffect.cs`**（新增 AE 段，默认关闭；已用"回滚 + 四机位复拍"证明默认路径不变）。**`Assets/Shaders/ExAstrisPost.shader` 零改动**（AE 只是换 `_Exposure` 的数值）。
**未改**：`Assets/Editor/BuildMapScene2.cs`、`Assets/Editor/ShowScene.cs`、`Assets/Editor/BuildPlayer.cs`、三张共享数据表、任何 `.mat`。
新增文件全部在 `tmp/cmp/`：`ae_offline.py`、`postfix_table.py`、`postfix_run.ps1`、`predict_postfix.py`、`ae_offline.json`、`ae1_stats.json`、`ae1_table.txt`、截图 `pre_prebase_*.png`、`pre_postroll_start.png`、`postfix_b0_*.png`、`postfix_b0b_*.png`、`postfix_ae1_*.png`、`play_ae1_*.log`、`pack_ae1.log`、`build_ae1.log`、`packed_ae1.tsv`。

**两个仓库 `git status --short`（收工时）**：

```
[ExAstris]
 M "DEVLOG-B-材质光照.md"

[ExportedProject]
 M Assets/Scenes/RailwayStation.unity
 M Assets/Scripts/PC/ExAstrisPostEffect.cs
```

未 commit。
