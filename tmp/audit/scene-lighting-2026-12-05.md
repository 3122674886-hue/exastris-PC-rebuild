# 原版场景级环境光 / 雾 / 天空：数据源调研（只读）

日期：2026-12-05　范围：`c01_railwaystation` 为主，横向抽查 c02/c03
结论一句话：**三样都在包里，而且大部分在资产里可直接读**——雾在 URP `VolumeProfile`（`HeightFog`），天空在材质（`Skybox_C02` + `Sky/Cloud_Mid` + 4K 全景贴图），环境光在 `level0` 场景的 `RenderSettings`（Trilight 三色 + intensity）与 Bakery 光照探针；代码不写这些全局量。

---

## 0. 结论速览（①–⑧）

| # | 问题 | 答案 |
|---|---|---|
| ① | Volume / VolumeProfile 资产 | **有**。`VolumeProfile` 对象 **141 个**（资产路径 33 条，`VolumeProfiles`/`PostProcess` 命名）；站体 chunk 内 6 个 `PP_C01_POI_RailwayStation_*`；组件类型含 `HeightFog`(77)、`Bloom`(77)、`ColorLookup`(76)、`GRNAutoExposure`(53)、`VolumetricCloud`(49)、`Tonemapping`(31)、`ColorAdjustments`(15)、`SkyAtmosphere`(1) 等；**参数值可读**（见 §1.3） |
| ① | TypeTree 里有没有这几个类 | `UnityEngine.Rendering.Volume`、`VolumeProfile` **有但不可信**（size 28 / 4，字段名与实际序列化布局不符，属"错误但干净"）；`HeightFog`/`Bloom`/`ColorLookup`/`GrassInstData`/各 `VolumeParameter` **完全没有**。→ 全部改用**手工按 dump.cs 字段顺序建布局**，已验证 141/141 可解（§1.2） |
| ② | chunk 428 B 组件字段 | 它不是独立类型，就是 **`POIChunkRoot`**：`428 = 132 + 2×148`（hall，2 个 env）、`1316 = 132 + 8×148`（town）、c01 是 `132 + 0`（**没有 env 清单**，已 flatten）。字段只有：自身 prefab 路径、加载包围盒、hlodDistance=100、subEnvCachedTime=10、hlod 卸载盒列表、`n × {env prefab 路径, 加载盒 28B, hlod 路径, isUnloadBoundsValid, 卸载盒 28B}`。**没有任何环境光/雾/天空/天气/时间字段** |
| ② | env prefab 里的环境参数 | **有**，但不在 `POIChunkRoot` 里：每个 env prefab 另挂 `Volume`（c02_environment 是 **isGlobal=1, prio 1, blend 40** → `PP_C02_Environment_02.asset`）、`BakerySkyLight`（天空烘焙色）、`BakeryDirectLight`、`LightPOIChunkSetting`（太阳方向/颜色/强度） |
| ③ | `SetGlobal*` / `RenderSettings` 调用点 | **游戏代码里 0 处**：`Assembly-CSharp` 伪代码中 `SetGlobal*` 仅 `SetGlobalCharModelQuality`，`RenderSettings` 0 次；全部 `RenderSettings.*` 伪代码都在 `UnityEngine.CoreModule`（引擎 API 定义，无调用者）。真正推全局量的是 URP/GRN 渲染 pass：`GRNRenderOpaqueForwardRGPass.UpdateHeightFogPrameters(cmd, context)`（`out/il2cpp/dump.cs:276643`，字段 `m_heightFogComponent` @276631），**函数体不在已反编译的 45.6% 里**，所以看不到具体常量——但值来自资产（§1.3） |
| ④ | APK 内置场景数据 | **有，且我们 19,500 bundle 没覆盖**（`out/assets` 无 `level0`/`globalgamemanagers`）。APK `assets/bin/Data/` 173 项，含 `globalgamemanagers`(350,716 B)、`level0`(5,232 B)、`sharedassets0.assets`(4,157 B)、`globalgamemanagers.assets.split0..5`(≈7.2 MB)、`unity default resources`、`unity_builtin_extra`、`Managed/Metadata/global-metadata.dat`。`BuildSettings.scenes = ['Assets/Scenes/S_Scene_Elrond.unity']` → **全游戏只有一个场景**，就是 level0 |
| ④ | RenderSettings / LightmapSettings 能否读出数值 | **能**。level0 `RenderSettings` 349 B 已解出：fog=**0（关）**、fogMode=3(Exp2)、density=0.01、linear 0–300、**ambientMode=1 (Trilight)**、sky=(0.6863,0.7843,0.8863)、equator=(0.6078,0.6941,0.7843)、ground=(0.147,0.1946,0.3515)、intensity=**1.26**、subtractive=(0.42,0.478,0.627)、**skybox material = null**、reflectionIntensity=1.0。`LightmapSettings` 72 B：`m_Lightmaps=[]`、`m_LightmapsMode=1`、`m_BakeOnSceneLoad`、`GISettings(albedoBoost=1, bounce=1, baked=on, realtime=off, envLightingMode=0, indirect=1)`——**Unity 侧没有 lightmap，光照全是 Bakery 每 prefab 自带** |
| ⑤ | 原版 shader 读不读场景雾/环境光 | **雾：不读内置**（6 个 shader 的编译 blob 里 **没有** `unity_FogParams`/`unity_FogColor`/`multi_compile_fog`，改用自定义全局 `_FogParams1..3`、`_FogColorAndOpacity1..3`、`_FogDirAndPow`、`_FogClearPar`）。**环境光：读 SH**（`Object`/`Object_HLOD`/`MultiLayer` 有 `unity_SHAr/SHAg/SHAb/SHBb`、`unity_ProbesOcclusion`、`unity_SpecCube0*`、`unity_Lightmap/LightmapInd/LightmapST`、`LIGHTMAP_ON`）；**没有** `unity_AmbientSky/Equator/Ground`、`unity_LightProbe*`、`unity_FogParams`。`Skybox_C02`/`Cloud_Mid`/`VolumetricFogRayMarching` 只读矩阵 + 自定义雾全局 |
| ⑥ | 定性 | **"资产可读"为主**：雾=`HeightFog` VolumeComponent 数值，天空=`M_C01_POI_RailwayStation_1_Sky_001`（Skybox_C02）材质 + 4096×2304 全景贴图 + 云材质 HDR 颜色，环境光=`RenderSettings` 三色 + 1.26 + Bakery 光照探针。**只有"Volume→全局 uniform 的换算公式"落在代码里**（GRN pass，未反编译）——那是公式，不是数据 |
| ⑦ | 还缺什么 | ①`GRNRenderOpaqueForwardRGPass.UpdateHeightFogPrameters` 的函数体（决定 HeightFog 的 7 个 float 如何打包成 `_FogParams1..3`/`_FogColorAndOpacity1..3`，以及是否与 `_FogClearPar` 相乘）；②`VolumetricCloud`(1200 B)/`GRNAutoExposure`(452 B)/`SkyAtmosphere` 的布局；③`RenderSettings` 尾部（halo/flare/skybox/probe 段偏 16 B 未对齐）；④`LightProbes` 二进制手解（261,856 B） |
| ⑧ | 没验到 | `VolumetricCloud` 参数、`SkyAtmosphere` 唯一实例的宿主 profile、`_HEIGHT_FOG`/`_SPHEREFFOG` 关键字实际变体分布、`M_C01_POI_RailwayStation_1_Sky_001` 的 UV/映射方式（4096×2304 非 2:1，不是普通 equirect）、`globalgamemanagers` 的 `GraphicsSettings`（UnityPy 读失败，752→751 B）、`QualitySettings`（读失败）、APK `assets/bin/Data/<hash>` 那 150 个 4–8 KB 文件是什么 |

---

## 1. ① URP Volume / VolumeProfile

### 1.1 清单与数量

来源：`out/p2/exastris.sqlite`，表 `mb(bundle,path_id,size,cls)` / `asset(asset_path,guid,bundle,path_id,class_name)`。

```sql
select cls,count(*) from mb where cls like '%Volume%' group by 1;   -- Volume 767 / VolumeProfile 141 / VolumeComponent 若干
select count(*) from asset where asset_path like '%VolumeProfile%'; -- 33
select asset_path,path_id,bundle from mb join asset using(bundle,path_id) where cls='VolumeProfile' and bundle like '%c01%';
```

- `VolumeProfile` 类对象 **141**，分布在 33 条资产路径（`Assets/ArtRes/Env/<map>/<poi>/Maps/PostProcess/PP_*.asset` 与 `Assets/Data/URPData/VolumeProfiles/*`）。
- c01 站体 chunk 内 **6** 个：`PP_C01_POI_RailwayStation_1_01`(164 B)、`_1_02/_1_03/_1_04`(各 80 B)、`_1_05`(152 B)、`PP_C01_POI_RailwayStation_2_01`(80 B)。
- `UniversalRenderPipelineClusterAsset.asset` / `..._Renderer.asset` 在 `assets/data/urpdata.ab`（`raw/apk_ab/assets/data/urpdata.ab`，2,197,318 B），都是 MonoBehaviour（URP 的 RendererData / PipelineAsset）。
- 另有 `VolumetricCloud` 49 个、`Volume`(MonoBehaviour) 767 个。

### 1.2 TypeTree 现状（可不可信）

`out/p2/tt/typetree.json`（895 键）：

| 类 | size | objs | status | 判读 |
|---|---|---|---|---|
| `UnityEngine.Rendering.Volume` | 28 | 767 | ok | **不可信**。真布局 60 B（头 32 + isGlobal/priority/blendDistance/weight/sharedProfile = 28）；字段名也不对（dump.cs 是 isGlobal, priority, blendDistance, weight, sharedProfile…，typetree 给的是 m_PreviousLayer/m_PreviousPriority/m_InternalProfile）→ 典型"干净但错"的小类拟合 |
| `UnityEngine.Rendering.VolumeProfile` | 4 | 141 | ok | **不可信**。真布局 = name 后 `int32 count + count×PPtr(12)`（60–184 B）；size 4 是错误拟合 |
| `HeightFog` / `Bloom` / `ColorLookup` / `ColorAdjustments` / `VolumetricCloud` / `Tonemapping` / `GRNAutoExposure` / `VolumeComponent` / 各 `VolumeParameter` | — | — | 无条目 | **没有** |
| `UnityEngine.Rendering.Universal.SkyAtmosphere` | 244 | 1 | gap | 单样本，不可信 |
| `TimelineExpansion.AnimatableHeightFog` | 160 | 1 | weak | 单样本 |

→ **结论：TypeTree 这条路对 Volume 系没用**。改用 `dump.cs` 字段顺序 + 4 字节对齐手工建布局（脚本 `tmp/audit/scene_light/vol_parse.py`），141/141 全部解出且字节闭合（HeightFog 8+352=396、ColorAdjustments 160、GRNLensFlare 76、ColorLookup 112 四例交叉验证）。

### 1.3 站体 6 个 profile 的实际数值（全部实测）

`tmp/audit/scene_light/profiles_values.json`。**这是本轮最可直接用的数据**。

`PP_C01_POI_RailwayStation_1_01`（164 B，2 个 Volume 引用、prio 5）：

| 组件 | 关键值 |
|---|---|
| `Bloom` 256 B | threshold **1.2**、intensity **1.0**、scatter 0.5、particleThreshold 1.8、particleIntensity 2.7 |
| `HeightFog` 396 B | FogEnabled **true**；DepthFogOpacity **0.3**；DepthFogStart 0；DepthFogEnd **6000**；DepthFogPow **10**；DepthFogHeight **10000**；DepthFogColor **(0.11414, 0.22651, 0.89623)**；HeightFogOpacity **0.887**；HeightFogStart 0；HeightFogEnd **−643.5**；HeightFogPow 4；HeightFogDepth 1000；HeightFogDepthFar / HeightFogColor 未 override；HeightFog01* 全关；FogClearParam 未 override |
| `ScreenSpacePlanarReflection` 108 B | enable true、DepthClipValue 1e−05、ApplyBlur true |
| `ScreenSpaceGodRay` 180 B | intensity 0.3、strength 8、blurDist 1.5、centerColor (1.05927,1.05927,1.05927)、scatterColor (0.16827,0.27468,0.45079) |
| `ColorLookup` 112 B | LUT PPtr pathID **7726750468451397713**（fileID 139）、contribution **0.454** |
| `GRNLensFlare` 76 B | Enabled true、flareAssets PPtr pathID 6069965099243958232 |
| `ColorAdjustments` 160 B | postExposure 0、contrast **10**、hueShift 0、saturation **−5**、colorFilter 白 |
| `VolumetricCloud` 1200 B | 未解（布局缺） |

`PP_C01_POI_RailwayStation_1_05`（152 B，prio 10，夜间/室内变体）：Bloom threshold 1.0；**HeightFog：DepthFogEnd 1168、DepthFogColor (0.04151,0.07201,1)、HeightFogOpacity 0.695、HeightFogEnd −244.4、HeightFogDepth 20、HeightFogDepthFar 40 (override=1)、HeightFogColor (0.16078,0.17647,0.47059)**；ColorLookup 同 LUT contribution 1；GodRay/LensFlare 同上。

`_1_02` / `_1_03` / `_1_04`：**只有 ColorLookup**（LUT 分别 pathID −6585002129597532861 / 7726750468451397713 / 4608456129759333290，contribution 1）。
`_2_01`：**只有 GRNAutoExposure**（452 B，曲线参数未解）。

### 1.4 Volume（局部体积）与 profile 的绑定

`tmp/audit/scene_light/volumes_c01.json`（从 AB 直接取 raw，导出目录缺 Volume 的 `.raw`）。Volume 60 B 布局：`m_GameObject(12) + m_Enabled(4) + m_Script(12) + m_Name(4,空) + isGlobal bool(4) + priority float + blendDistance float + weight float + sharedProfile PPtr(12)`。

c01 chunk **18 个 Volume，全部 isGlobal=false**（区域混合，不是全局值）：

| priority | profile | 数量 | blendDistance |
|---|---|---|---|
| 20 | `_2_01` | 6 | 1 |
| 10 | `_1_05` | 2 | 1 |
| 10 | `_1_04` | 2 | 10 |
| 10 | `_1_02` | 2 | 2 |
| 5 | `_1_01` | 2 | 2 |
| 5 | `_1_02` | 2 | 3 |
| 4 | `_1_03` | 2 | 6 |

对照：`c02_environment.prefab` 的 Volume 是 **isGlobal=1、prio=1、blend=40** → `PP_C02_Environment_02.asset`。即"户外大环境"用 global volume，站体这种多区域场景用局部 volume 堆叠。

### 1.5 雾/天空相关组件全量分布（141 个 profile）

`HeightFog` 77、`Bloom` 77、`ColorLookup` 76、`GRNAutoExposure` 53、`VolumetricCloud` 49、`GRNLensFlare` 43、`Tonemapping` 31、`Vignette` 30、`GRNDepthOfField` 27、`ScreenSpacePlanarReflection` 17、`ScreenSpaceGodRay` 16、`ColorAdjustments` 15、`GIBright` 13、`TemporalAntiAliasingUpsampling` 9、`SceneProxyShadow` 8、`TemporalAA` 6、`RadialBlur` 3、`GRNMotionBlur` 2、`SkyAtmosphere` **1**、`WhiteBalance` 1、`UVDistortion` 1、`PlanarReflection` 1。

→ **"体积雾"有两层**：①屏幕空间 `HeightFog`（77 个 profile，含 DepthFog/HeightFog/HeightFog01 三套）；②`VolumetricFogRayMarching` 网格雾（chunk 里 20 个 `VolumetricBoxFogInstance`，36 B 全零 → 参数在材质上，位置在 Transform）。`SkyAtmosphere` 只有 1 个实例（具体宿主 profile 未定位）。

---

## 2. ② chunk / env prefab 的配置组件

### 2.1 `POIChunkRoot` 完整字段（字节级实测）

脚本 `tmp/audit/scene_light/poi_root.py`，样本：`c03_maincity_town.prefab.ab` 的 1316 B 实例。

```
+0   m_GameObject PPtr(12) / m_Enabled u8+pad / m_Script PPtr(12) / m_Name int32+bytes+pad
+32  string  m_streamingPath      ("Assets/Res/Maps/C03/Chunks/C03_MainCity_Town.prefab")
     OrientedBounds m_streamingOrientedBounds   28 B = Bounds(center3, extents3) + float eulerY
     float  m_hlodDistance = 100.0
     float  m_subEnvironmentCachedTime = 10.0
     int32  m_hlodUnloadOrientedBoundsList.count ; then count × 28 B
     int32  m_poiSubEnvironments.count ; then count × 148 B(此样本)
```

`POISubEnvironment` 序列化部分（148 B，c03 town 的路径 79 字符 → 4+79+1 pad = 84）：

```
string  subEnvPrefab.pathLink            84 B
OrientedBounds subEnvLoadOrientBounds    28 B   ← 加载包围盒（不是摆放变换）
string  subEnvHLodPrefab.pathLink         4 B   (空)
int32   isUnloadBoundsValid               4 B
OrientedBounds subEnvUnloadOrientBounds  28 B
```

**尺寸自洽**：c01 `132 = 32 + 56(52字符) + 28 + 4 + 4 + 4 + 4`（0 个 env、0 个 hlod 卸载盒）；hall `428 = 132 + 2×148`；town `1316 = 132 + 8×148`。**上一轮报告的"428 B 组件"就是它**，不是独立类型。

**没有任何环境光/雾/天空/天气/时间字段**。`isActiveDefault`/`isVisible`/`isHLODVisible`/`lightmapsStorage`/`switchTime` 等在 dump.cs 里有字段但**未序列化**（无 `[SerializeField]`），运行时才赋值。

### 2.2 chunk 里还有哪些"像光照配置"的组件（c01_railwaystation.prefab.ab）

| 组件 | 数量×尺寸 | 作用 |
|---|---|---|
| `LightPOIChunkSetting` | 2 × 140 B | **平行光（太阳）设置**，见下 |
| `BakerySkyLight` | 3 × 108 B | Bakery 烘焙用天空光，见下 |
| `BakeryDirectLight` | 3 × 112 B | 烘焙用主光（shadowSpread/samples/cloudShadow…） |
| `Volume` / `VolumeProfile` / `HeightFog` / `Bloom` / `ColorLookup` / `ColorAdjustments` / `GodRay` / `SSPR` / `LensFlare` / `VolumetricCloud` / `GRNAutoExposure` | 见 §1.4 | 雾 / 后处理 |
| `UniversalAdditionalLightData` | 132 × 84 B | URP 灯数据（阴影分辨率等），**透露出全场景 132 盏灯** |
| `VolumetricBoxFogInstance` | 20 × 36 B | 体积雾盒（材质 + MeshRenderer + SDF 参数全在运行时/材质） |
| `ftLightmapsStorage` | 2 × 68,128 B | **Bakery 光照图仓库**：`maps/masks/dirMaps/rnmMaps0-2`、`bakedRenderers/bakedIDs/bakedScaleOffset`、`bakedLightProbesPaths`（→ 光照探针资产路径）、`bakedLights/bakedLightChannels` |
| `SstManager` | 2 × 212 B | 屏幕空间阴影（SST）资源 |
| `HGLodGroup` | 508 个（428/452/440/480…） | HLOD，无关光照 |

`LightPOIChunkSetting`（两份内容完全相同）实测：

```
isGlobalSetting = false
defaultLightSetting = rotation(0,0,0) color(0,0,0,0) intensity 0 shadowStrength 0   (未使用)
lightLocalSettings.count = 1
  LightSetting: rotation = (31.93, 344.66, 0.032)   ← 太阳欧拉角
                color    = (1,1,1,1)
                intensity = 1.0
                shadowStrength = 1.0
  OrientedBounds: center (-1074.0, -63.4, 73.4) size (76.4, 27.2, 64.2) eulerY 45.0
```

即**每一个 POI 区块自带一块区域性的太阳方向/颜色/强度/阴影强度**，区域盒 76×27×64 m。

`BakerySkyLight`（3 份）：

```
color = (0.697255, 0.806581, 0.996078, 1)   intensity = 1.0   indirectIntensity = 1.0
texName = "sky.dds"   samples = 32   hemispherical=false   bitmask=1
bakeToIndirect=true   tangentSH=false   correctRotation=false   cubemap=null   UID=0x350cdee6
```

### 2.3 env prefab

`c02_environment.prefab.ab`（6 个对象）：`BakeryDirectLight` ×1、`BakerySkyLight` ×1、`BakeryLightmappedPrefab` ×1、`HGLodPrefabBuilder` ×1、`UniversalAdditionalLightData` ×1、**`Volume` ×1（isGlobal=1, prio=1, blend=40 → `PP_C02_Environment_02.asset`）**。
它的依赖里还有 `ms_sky.fbx`（天空网格）和 `AC_C02_Environment_Sky_01.controller`（天空动画）→ **天空是"网格 + 材质 + 动画"，不是 RenderSettings.skybox**。

c01 侧对应物：`Assets/ArtRes/Env/C01/C01_POI_RailwayStation_1/Prefab/P_C01_SkyCube_Fog_001_01.prefab` + `Meshes/MS_C01_SkyCube_Fog_001_01.fbx` + `Materials/M_C01_SkyCube_Fog_*`（SkyCube = 天空穹顶网格）。

---

## 3. ③ 运行时 `Shader.SetGlobal*` / `RenderSettings`

搜索范围：`out/il2cpp/dump.cs`（18,943 类签名）、`out/il2cpp/pseudo/*.c`（83,271 函数）、`out/il2cpp/strings.txt`（16,769 条）。

- `dump.cs` 里 `SetGlobal` 60 处**全是引擎 API 定义**（`Shader.SetGlobalFloat/Vector/Texture...`、`CommandBuffer.SetGlobal*`、Bakery `BakeryVolume.SetGlobalParams`）。
- `pseudo/Assembly-CSharp.dll.c` 只有 `CharacterModelQualityDataStorage::SetGlobalCharModelQuality`；`grep -c RenderSettings` = **0**。
- 所有 `RenderSettings.*` 伪代码都在 `pseudo/UnityEngine.CoreModule.dll.c`（`get_ambientMode`、`get_skybox`、`set_skybox`、`get_ambientProbe`…），**没有任何游戏侧调用者**。
- 真正的推送点在 URP/GRN：`HG.Gryphon.RenderGraph.GRNRenderOpaqueForwardRGPass`：字段 `m_heightFogComponent`（dump.cs:276631）、方法 `UpdateHeightFogPrameters(CommandBuffer, ScriptableRenderContext)`（dump.cs:276643，RVA 0x02B52510）。**该函数体不在 pseudo 里**（覆盖率 45.6%），所以"7 个 HeightFog float 怎么打包"看不到。
- `strings.txt` 里同时存在 `_FogParams1..3`、`_FogColorAndOpacity1..3`、`_FogDirAndPow`、`_FogClearPar`、`_AmbientColor`、`_AmbientFactor`、`_Atmosphere*`、`TimeOfDay`、`SkyAtmosphereLut/Render`、`_HEIGHT_FOG`、`_SPHEREFFOG` → 与 §5 的 blob 字符串一致。

**判定：原版环境光/雾是"资产"，不是代码写死。** 代码只负责把 VolumeComponent 的数值翻译成 shader 全局量（公式层），数值本身全部来自 `.asset`。

> 口径说明：pseudo 只覆盖 83,271/182,000 函数（干净 45.6%），"0 处"的严格表述是**已反编译部分 0 处**；`Assembly-CSharp` 有 0 次 `RenderSettings` 字样这一点很硬（全文件 grep），但若调用方落在未反编译的 54.4% 里则查不到。三条独立证据（dump.cs 无游戏侧 SetGlobal 调用者、strings.txt 无 `RenderSettings` 相关属性名、RenderSettings 结构里数值是美术整数值）都指向"美术在场景里填的、运行时不改"。

---

## 4. ④ APK 内置场景数据

`raw/base.apk` zip 清单 19,433 项，其中 `assets/bin/` **173** 项：

| 文件 | 大小 | 说明 |
|---|---|---|
| `assets/bin/Data/globalgamemanagers` | 350,716 | PlayerSettings/QualitySettings/GraphicsSettings/BuildSettings… 18 个 manager |
| `assets/bin/Data/level0` | 5,232 | **唯一场景**（`BuildSettings.scenes = ['Assets/Scenes/S_Scene_Elrond.unity']`） |
| `assets/bin/Data/sharedassets0.assets` | 4,157 | 只有 1 个 `PreloadData` |
| `assets/bin/Data/globalgamemanagers.assets.split0..5` | 1,048,576 ×5 + 962,464 | 全局共享资产分片 |
| `assets/bin/Data/unity default resources` / `Resources/unity_builtin_extra` | 4,236,988 / 1,411,380 | 引擎内置 |
| `assets/bin/Data/Managed/Metadata/global-metadata.dat` | 16,095,028 | IL2CPP 元数据 |
| `assets/bin/Data/RuntimeInitializeOnLoads.json`、`ScriptingAssemblies.json`、`boot.config` | 4,155 / 5,123 / 156 | — |
| `assets/bin/Data/<hash>`（150 个 4–8 KB 小文件，个别 35 KB–528 KB） | — | **未定性**（疑似旧的 AB 索引/清单） |

**覆盖情况**：`out/assets`（19,500 bundle 解包）**不含** `level0`、`globalgamemanagers`、`sharedassets0`——它们在 APK 里、且不是 bundle。要读只能从 APK 取（本轮已提取到 `tmp/audit/scene_light/apk/`）。

### 4.1 `level0` 的 `RenderSettings`（349 B，手工解）

脚本 `tmp/audit/scene_light/rs_parse.py`：

| 字段 | 值 |
|---|---|
| m_Fog | **0（关）** |
| m_FogColor | (0.5, 0.5, 0.5, 1) |
| m_FogMode | 3（ExponentialSquared） |
| m_FogDensity | 0.01 |
| m_LinearFogStart / End | 0 / 300 |
| **m_AmbientMode** | **1（Trilight）** |
| **m_AmbientSkyColor** | **(0.6863, 0.7843, 0.8863, 1)** |
| **m_AmbientEquatorColor** | **(0.6078, 0.6941, 0.7843, 1)** |
| **m_AmbientGroundColor** | **(0.1470, 0.1946, 0.3515, 1)** |
| **m_AmbientIntensity** | **1.26** |
| m_SubtractiveShadowColor | (0.42, 0.478, 0.627, 1) |
| **m_SkyboxMaterial** | **null (fileID 0, pathID 0)** |
| m_ReflectionIntensity | 1.0 |

> 0.6863 = 175/255，0.7843 = 200/255，0.8863 = 226/255，0.147 = 37.5/255 → 明显是美术在 Inspector 里填的整数值（175/200/226、37/50/90），**不是 Unity 默认值**（Unity 默认 Trilight 是 0.212/0.227/0.259 一类）。→ 这就是原版的**全局三色环境光**。
> 尾部（halo/flare/skybox 之后的 probe 段）我的偏移有 16 B 未对齐，`m_HaloStrength` 起的数据标"部分解"，但 ambient 段（+36…+107）是连续自洽的，可信。

### 4.2 `LightmapSettings`（72 B，UnityPy 直读）

`m_Lightmaps=[]`、`m_LightmapsMode=1`、`m_BakeOnSceneLoad`、`GISettings(m_AlbedoBoost=1.0, m_BounceScale=1.0, m_EnableBakedLightmaps=True, m_EnableRealtimeLightmaps=False, m_EnvironmentLightingMode=0, m_IndirectOutputScale=1.0)`、`m_LightProbes=null`、`m_LightingSettings=null`。

→ **Unity 内置 lightmap 完全是空的**：原版光照图全部是 Bakery 的（每 prefab 一个 `ftLightmapsStorage`，68 KB ×2 在 c01 chunk 内，`bakedLightProbesPaths` 指向 `assets/res/maps/c01/lightprobes/...`）。

### 4.3 光照探针（环境光的"真身"之一）

`assets/res/maps/c01/lightprobes/map_c01_poi_railwaystation_1_env/p_c01_poi_railwaystation_1_lightprobe_01.asset.ab`：`LightProbes` 对象 **261,856 B**（按 12 B 位置 + 108 B SH = 120 B/probe 估 ≈ 2,182 个探针）。UnityPy 读失败（`Negative length read from TypeTree`，无 TypeTree），需手解。另 `_02` 一份。

---

## 5. ⑤ 原版 shader 的内置 uniform 字符串（只做存在性判断）

方法：取 `tmp/audit/mat_attr/mats_full.json` 里每个 shader 的 `compressedBlob`，`lz4.block.decompress(blob, uncompressed_size=decompressedLengths[0])`，再抽 ASCII 串（脚本 `tmp/audit/scene_light/blob_unity.py`，只读）。

| shader | `unity_Fog*` | `unity_Ambient*` | `unity_SH*` | `unity_Lightmap*` | 自定义雾全局 |
|---|---|---|---|---|---|
| `Elrond/Object` | **无** | **无** | SHAr/SHAg/SHAb/SHBb | Lightmap/LightmapInd/LightmapST + `LIGHTMAP_ON` | `_FogParams1..3`, `_FogColorAndOpacity1..3`, `_FogDirAndPow`, `_FogClearPar` |
| `Elrond/Object_HLOD` | **无** | **无** | SpecCube0_SH* | Lightmap/LightmapInd/LightmapST | 同上 |
| `Elrond/MultiLayer` | **无** | **无** | SHAr/SHAg/SHAb/SHBb | 同上 + `LIGHTMAP_ON` | 同上 |
| `Elrond/Elrond_VolumetricFogRayMarching` | **无** | **无** | 无 | 无 | 同上 + `_SPHEREFOG`、`_JitterUV`、`_NOISEON` |
| `Elrond/Sky/Cloud_Mid` | **无** | **无** | 无 | 无 | 同上 |
| `Elrond/Skybox_C02` | **无** | **无** | 无 | 无 | 同上 |

补充：`Object`/`Object_HLOD`/`MultiLayer` 还带 `unity_ProbesOcclusion`、`unity_SpecCube0(_BoxMax/BoxMin/ProbePosition/_SH*)`、`unity_MatrixPreviousM`、`unity_MotionVectorsParams`。

→ **原版雾不走 Unity 内置雾**（没有 `multi_compile_fog`），走的是自定义的 7 组全局参数（由 HeightFog 推来）。**环境光走 SH 探测**（`unity_SHAr…`）+ 烘焙 lightmap；`unity_AmbientSky/Equator/Ground` 是"编辑器/内置管线"的名字，URP 下由 SH 承载，所以看不到——这解释了"为什么 shader 里没有 ambient 名字但环境光仍然生效"。

---

## 6. 天空到底是什么（顺带查清）

站体天空材质：`M_C01_POI_RailwayStation_1_Sky_001`，shader **`Elrond/Skybox_C02`**，`render_queue 5000`：

```
keywords  _INVERSEACES
floats    _FOG=1  _EXP=1  _LIGHTING=0  _FlowSpeed=-0.1  _TimeSpeed=0.05  _alphaV=1  _Speed=0
          _SrcBlend=1  _DstBlend=0  _ZWrite=1  _INVERSEACES=1
colors    _SunColor=(1,1,1,1)  _baseCol=(1,1,1,1)
          _lightingRCol=(13.766,0,0,0)  _lightingGCol=(0,9.3266,9.7343,0)  _lightingBCol=(0,0,0,0)
tex       _Tex2      = T_C01_skyFin_Inv_D_UC_MAX.tga   (Texture2D 4096×2304 RGBA)
          _SkyFlowmap = T_C01_skyFin_Mask_UC.tga      (原始导出 220 B .raw，像素在 .resS)
```

**`_LIGHTING=0`** → 天空不受场景光影响，是"贴图自发光"。**`_FOG=1`** → 天空自身吃雾。
云：4 个 `M_C01_Clouds_*`（`Elrond/Sky/Cloud_Mid`），HDR 颜色 `_HighlightsColor` 2.30 / 2.30 / 3.07、`_MidtonesColor`≈(0.141,0.235,0.439)、`_ShadowsColor`≈(0.141,0.235,0.439)，`_AllOpacity=1`，`_BaseColorTex=T_Clouds_00X_XX_D`、`_CloudWarpTex=T_CloudNoise_D`、`_MaskTex`。

**重要**：我们现在的 `Assets/Sky/sky_pano.png` 是 4 张反射探针 cubemap 拼的；**原版天空其实就是 `T_C01_skyFin_Inv_D_UC_MAX.tga` 这张 4096×2304 贴图**（我们此前只把它当云遮罩 alpha 用）。这张图的 UV 映射由 `Skybox_C02` shader 决定（非标准 equirect，4096/2304 = 16:9），需要看 shader 的 UV 逻辑才能正确贴到我们的天空球上。

---

## 7. 给别人留的坑

1. **不要再用 TypeTree 读 Volume 系**：`Volume`/`VolumeProfile` 在 typetree 里是"错误但干净"的布局，读出来会像真的（28 B / 4 B）。用 §1.2 的手工布局。
2. **c01 没有 env 清单**：`POIChunkRoot.m_poiSubEnvironments = 0`。上一轮"428 B 组件"的结论只适用于 hall/town/carve 那种未 flatten 的 chunk，**不能套到 c01**。c01 的 env prefab 是废弃副本（rect 已内联进 chunk）。
3. **`RenderSettings` 只在 level0**，游戏代码从不改它；`GraphicsSettings`/`QualitySettings` UnityPy 读失败（752→751 B、`read_str` 越界），要读得手解或换 UnityPy 版本。
4. **`m_SkyboxMaterial = null` ≠ 没有天空**：天空是 `MS_C01_SkyCube_Fog_*` / `ms_sky.fbx` 网格 + `Skybox_C02` 材质，别去 `RenderSettings.skybox` 找。
5. **`LightPOIChunkSetting` 的 140 B 里有 4 B 的 bool 填充**（`isGlobalSetting` 占 4 B），按 1 B 解会整体错位。
6. 雾的 7 个全局量**必须由 HeightFog 的 22 个参数算出来**，公式在 GRN pass 里（未反编译）；直接用 HeightFog 原值代入自己的雾模型，只能保证"观感接近"，不能保证逐位一致。
7. `T_C01_skyFin_Mask_UC.tga` 导出成 220 B 的 `.raw`（只有头，像素在 `.resS`），别当成坏文件。

---

## 8. 下一步（给 B 域的建议）

1. **环境光**：把 `RenderSettings` 的 Trilight 三色 + intensity 1.26 直接接进我们自己的 shader（现在是自己标的半球光）；顺带确认我们的 `_LMGlobal` 是否应改为 SH 直方图。
2. **雾**：用 `_1_01`（日间）与 `_1_05`（夜间/室内）两套 HeightFog 原值替换手标的 `_ExaFogDensity 0.0028 / _ExaFogColor (0.55,0.73,0.85)`；`HeightFogEnd −643.5` 与 `DepthFogHeight 10000` 说明原版雾是**高度雾 + 深度雾叠加**，不是单一指数雾。
3. **天空**：直接用 `T_C01_skyFin_Inv_D_UC_MAX.tga`（4096×2304）+ `M_C01_POI_RailwayStation_1_Sky_001` 的参数，替换 `sky_pano.png`；先解 `Skybox_C02` 的 UV 映射（blob 里只有矩阵，UV 在 shader 常量里，需要 6 个 shader 变体的常量表或直接目测对齐）。
4. **要补的伪代码**：`GRNRenderOpaqueForwardRGPass.UpdateHeightFogPrameters`（唯一缺的公式）；`VolumetricCloud` 1200 B 布局；`LightProbes` 261,856 B 手解。

---

## 附：本轮新建文件（全部在 `tmp/audit/scene_light/`）

| 文件 | 用途 |
|---|---|
| `dump_env.py` | 从 c01 chunk bundle 导出 POIChunkRoot/LightPOIChunkSetting/Bakery*/SstManager/ftLightmapsStorage 等 raw |
| `raws/` | 上述 raw（580 个文件） |
| `vol_parse.py` / `profiles_values.json` | 141 个 VolumeProfile 全量解析 |
| `volume_map.py` / `volumes_c01.json` | 18 个 Volume→profile→priority/blend |
| `rs_parse.py` | level0 RenderSettings 手工解析 |
| `poi_root.py` | POIChunkRoot 1316 B 完整解析 |
| `env_probe.py` / `probe2.py` / `sky_mat.py` | c02 env Volume、c01_global、天空/云材质参数 |
| `blob_unity.py` | 6 个 shader 的 blob 解压 + `unity_*` 字符串扫描 |
| `apk/` | 从 `raw/base.apk` 提取的 level0 / sharedassets0 / globalgamemanagers*（只读副本） |
