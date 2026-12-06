# 子关卡合并 / 原包 bake 页接入 — 只读调研（2026-12-05）

范围：`c03_transition`(对照) / `c03_maincity_hall` / `c03_maincity_town` / `c03_ruin` / `map_carve_standardscene`。
只读调研，未启动 Unity、未构建、未改任何工程文件。所有数字均可用本文「复核方式」一节的命令重跑。

---

## 0. 五问速答

| # | 问题 | 结论 |
|---|---|---|
| 1 | 数据在哪 | env prefab 在 `raw/files/Download/ab/assets/res/maps/c03/sublevels/env/*.prefab.ab`（22 个 / 127.3 MB）与 `carve/sublevels/`（3 个 / 10.1 MB）；building LOD 在 `c03/hlod/*/hlod0/*_building.prefab.ab`（hall 62 / town 96 / ruin 136 个）。rect 组件是 Bakery 的 `BakeryPrefabLightmapData`，**图集数组 + renderer 数组 + index 数组 + uvRect(Vector4) 数组**的平面布局，renderer 用**同 bundle 内的 PPtr** 直接引用。页在 `out/assets/**/<bundle>.prefab/` 或 `.../lightmaps/<sublevel>_env/<page>_{final.hdr,dirmask.tga}/` 下，落成 `<Page>_final_<pid>.png` + `<Page>_dirmask_<pid>.raw`(244 B 只有头)。 |
| 2 | 偏移怎么来 | **不存在"未知偏移"**。chunk 根节点上有一个 428 B 的组件，里面明文列着该 chunk 要加载的 env 路径清单（hall 2 条 / town 8 条 / carve 0 条），**位置/旋转/缩放字段全 0**；FlowCanvas 里 `Scene_SetDynamicEnvActiveAndLoad` 的 cfg 也只有 `pathLink`。→ env prefab 按资产自带坐标（identity 根）实例化。要丢的是**chunk 自己的根变换**（关卡摆放），不是 env 的。carve 81/81 世界坐标完全重合、hall 丢根后 torch→env 距离中位数从 1454.6 m 降到 17.9 m。**不需要跑模拟器。** |
| 3 | join 怎么做 | rect→renderer 是**同 bundle PPtr**，本来就不用 join（前提是场景由该 prefab 生成）。真正的 join 是"env prefab 的 renderer ↔ 场景节点"：现有代码用 `n.go`(=GameObject pathID) 做键，只要节点表里的 `go` 直接取 env prefab 的 GO pathID 就**零改 C#**。最小区块 carve 实测：几何键 `(mesh 名, 世界坐标)` **81/81 = 100%**，rect 覆盖 63/81 个 renderer，**63/63 = 100% 可 join**。 |
| 4 | dirmask | ASTC 6×6 1024²，RGB=`dir*0.5+0.5`（解码后方向模长 mean 0.919），A=稀疏遮挡掩码（91.1% 为 0）。已实际解码一张（`..._hall_1_env_lma14_dirmask.tga`）。**项目 shader 早就会用**（`ExAstrisBakeryLit.shader` 行 379-388），c01 的 49 张已经在跑。→ 不需要写解码器，只要把 238 张导成 PNG。 |
| 5 | 风险/代价 | 可做成**纯增量**：新增 `work/merge_sublevels.py` + `work/lma_export_all.py` + 泛化 `bakery_dump.py`，C# 侧只需给 `<chunk>` 自己的页目录留一个口子（`LmDirSrc` 是全局常量）；46 个已跑通区块零影响。**carve 2 天内可出样板**；town 3 天；ruin 2.5 天；**hall 卡在 rect 组件结构未解（4-6 天）**。 |

---

## 1. 数据在哪（Q1）

### 1.1 文件清单

页数按 `out/p2/pidname.json` 里的 bundle 路径 + `_lma(\d+)_(final|dirmask)` 精确统计。

| 区块 | sublevel env prefab（路径 · 字节） | renderer | rect 组件解析出的 rect 数 |
|---|---|---|---|
| hall | `c03/sublevels/env/map_c03_maincity_hall_1_hlod_env.prefab.ab` · 9,552,480<br>`c03/sublevels/env/map_c03_maincity_hall_2_hlod_env.prefab.ab` · 20,360,582 | 122 / 350 | **0（结构未解，见 §3.4）** |
| town | `map_c03_maincity_town_1_1_hlod_env` · 1,074,541<br>`..._1_2_hlod_env` · 3,385,741<br>`..._1_3_hlod_env` · 2,372,470<br>`..._1_global_env` · 66,891<br>`..._2_1_hlod_env` · 1,052,742<br>`..._2_2_hlod_env` · 2,188,205<br>`..._2_3_hlod_env` · 2,269,857<br>`..._2_global_env` · 174,544 | 26 / 44 / 185 / 108 / 16 / 45 / 16 / 113 = 553 | 1 / 33 / 0 / 0 / 0 / 30 / 0 / 0 = **64** |
| ruin | `map_c03_ruin_hlod_env.prefab.ab` · 12,804,952<br>`map_c03_ruin_1_hlod_env.prefab.ab` · 645,706<br>`map_c03_ruin_2_env.prefab.ab` · 2,568,479 | 137 / 37 / 269 = 443 | 0 / 0 / **108** |
| carve | `map_carve_standardscene_env.prefab.ab` · 5,185,142<br>`map_carve_standardscene_cg_env.prefab.ab` · 5,303,809<br>`map_carve_standardscene_gameplay.prefab.ab`（无 rect） | 81 / 81 / 4 | **63 / 63** / 0 |
| transition | 无 env prefab（页内联在 `c03/chunks/c03_transition.prefab.ab` 里） | — | 30（内联） |

> 原文档 `audit2` §1 的覆盖率（501/513、1,979/1,985、245/406、126/162、30/60）**无法用仓库内任何脚本复现**：`work/bakery_dump.py` 在 hall_1 上 `mapped=1`、hall_2 上 `index count 0 != 79, skipped`、carve env 上 **mapped 0**（组件只有 3,084 B，被脚本 `if len(raw) < 4096: continue` 整条跳过）、transition chunk 上 mapped 0。上表是我自己按字节布局重解的结果，**建议以本表为准，`audit2` 那组数字标注为"来源不明"**。

building LOD（`c03/hlod/<区域>/hlod0/*_building.prefab.ab`，合并过的建筑，用于远/中景）：

| 区域 | 文件数 | 总大小 | renderer | 有 rect 的文件 | rect 总数 |
|---|---|---|---|---|---|
| `hlod/maincity_hall_1` | 30 | 5.2 MB | — | 0 | 0 |
| `hlod/maincity_hall_2` | 94 | 21.8 MB | 661(全 hall hlod0) | 5 | 0 |
| `hlod/*town*` | 96 | ~40 MB | 3,679 | 7 | **427** |
| `hlod/*ruin*` | 136 | — | 470 | 0 | 0 |
| 对应 `hlod1/prefab`（每文件 1 个合并 renderer） | hall 62 / town 96 / ruin 136 | — | 各自 +1 | 0 | 0 |

**结构判断**：town 的美术主体在 **building hlod0 prefab**（3,679 renderer、427 rect），env prefab 只是远景/天空/地面（`*_global_hlod_env` 108/113 个 renderer）。hall/ruin 的 hlod0 **一个 rect 都没有**，页全在 env 里。所以三个区块的"场景源"根本不是同一个东西：carve/town → building+env；hall → env（2 个巨大的）；ruin → env（`ruin_2_env` 带 108 rect）。

原包光贴页（每区块 final + dirmask 各半）：

| 区块 | bundle 数 | final | dirmask | 分布 |
|---|---|---|---|---|
| hall | 32 | 57 | 57 | env 7+16、5 个 hlod0 building 各 1-2、`lightmaps/map_c03_maincity_hall_{1,2}_env/` 9+17 个单页 bundle |
| town | 94 | 132 | 132 | 10 个 hlod0 building + `lightmaps/map_c03_maincity_town_*_env/` |
| ruin | 34 | 36 | 36 | env 内联 + `lightmaps/` 单页 |
| carve | 2 | 12 | 0（名字用 `_dir`） | **全部内联在 env prefab bundle 里，`lightmaps/` 下 carve 是 0 文件** |
| transition | 1 | 1 | 1 | 内联在 chunk prefab bundle |

合计 238 final / 238 dirmask，与 `audit2` 的 238 张 dirmask 对得上（但 carve 的 12 张叫 `_dir`，`dirmask_export.py` 的 `_dirmask` 后缀匹配会漏）。

### 1.2 rect 组件长什么样（字节级，carve env 实测）

`map_carve_standardscene_env.prefab.ab` 里 `MonoBehaviour` pid `-6873494555455082125`，3,084 B：

| 偏移 | 内容 |
|---|---|
| +0 | `m_GameObject` PPtr（fileID=0, pathID=-6019874733153276322） |
| +12 | `m_Script` PPtr（fileID=1, pathID=-8299656259477438464） |
| +24 | 不是 m_Name 长度（值 -1563990079）→ **这个 build 的 MB 头不是 Unity 默认的 24+string，不能用固定偏移** |
| +32 | `int32 atlasCount1 = 6` |
| +36 | `PPtr atlases[6]`（fileID=0 + int64 pathID = 12 B/项，指向同 bundle 内的 LMA `Texture2D`） |
| +108 | `int32 atlasCount2 = 0`（第二组：dirmask/shadowmask 页；非 0 时同格式） |
| +108~+204 | **96 B 的其它字段**（含 `0, 6, 0, ...`），死偏移解不出来 |
| +204 | `PPtr renderers[63]`（指向同 bundle 的 MeshRenderer） |
| +964 | `int32 indexCount = 63` |
| +968 | `int32 lightmapIndex[63]`（指向 atlases 下标） |
| +1220 | `Vector4 uvRect[63]`（首条 `(0.0, 0.24414, 0.24414, 0.50293)`） |
| +2228 | 之后 856 B 的 baked-uv / material 数组（`1010827264, 63, 0, ...`） |

- **rect 语义**：`(x, y, w, h)`，图集内归一化 UV 矩形，原点左下。`0.244141 × 1024 ≈ 250 px` ⇒ 页尺寸 1024²。
- **renderer 引用方式**：同 bundle 内 PPtr（fileID 恒 0，pathID = MeshRenderer 的 pathID）。**这就是为什么"场景必须由该 prefab 生成"**：跨 bundle 的 pathID 不能直接互指。
- 死偏移不可靠，`work/bakery_dump.py` 用两个启发式扫描（`find_atlas_arrays` 扫全局 LMA pid 集合、`find_renderer_array` 扫本文件 MeshRenderer pid 集合）是正确方向，但要换成**全局 LMA 集合**（原脚本只看本文件内名字带 `_LMA` 的纹理，漏得多）。

### 1.3 页在 `out/assets/**` 的落地规律

| 来源 | 落地路径 | 内容 |
|---|---|---|
| 独立页 bundle | `out/assets/hot/assets/res/maps/<map>/lightmaps/<sublevel>_env/<sublevel>_env_lmaN_final.hdr/` | `<Page>_final_<pid>.png`（已解码彩页，如 898,878 B）+ `<Page>_dirmask_<pid>.raw`（**244 B，只有 96 B 头 + stream 信息，像素在 `.resS`**）+ `.done` |
| 同上 | `.../lmaN_dirmask.tga/` | 同上（一个 bundle 里同时含彩页+dirmask，目录名不可当"只有一页"） |
| 内联页 | `out/assets/hot/assets/res/maps/<map>/sublevels/<prefab>.prefab/<Page>_LMA0_dir_<pid>.raw` | 只有 raw 头，需回 `.resS` 取像素 |

**结论**：238 张页里只有一部分在 `out/assets` 里已经是 PNG；dirmask 全是 244 B 头。**不能只靠 `out/assets`，必须回 bundle 取 `.resS`**（`work/tex_export2.py` 的 `decode()` 已经实现了这条路径，c01 的 49 张就是这么来的）。

---

## 2. 偏移怎么来（Q2）

### 2.1 决定性证据 1：chunk 根节点自带 env 清单（且不含变换）

chunk prefab 的根 GameObject 上挂一个 MonoBehaviour，长度 428 B（hall）/ 1316 B（town）/ 140 B（carve），布局：

```
+32  string chunkAssetPath     "Assets/Res/Maps/C03/Chunks/C03_MainCity_Hall.prefab"
     Vector3 a                 hall (-418.520, 2037.000, 667.960)   carve (0,0,0)
     Vector3 b                 hall (1000, 1000, 1000)              carve (0,0,0)   ← ElrStreamingSettings.loadSize
     float c=0, d=100, e=10, f=0                                   ← 100/10 对应 unloadThreshold/proxyMeshUnloadDistance（按字段形状对应，未在运行时验证）
     int32 n                   hall 2 / town 8 / carve 0
     n × { string envPrefabPath; 17 floats }
```

hall 的两条记录：

```
Assets/Res/Maps/C03/SubLevels/Env/Map_C03_MainCity_Hall_1_HLOD_Env.prefab
  pos(-123.734, -1861.000, -889.033)  size(20658.506, 15000.000, 20658.506)  + 11 个 0
Assets/Res/Maps/C03/SubLevels/Env/Map_C03_MainCity_Hall_2_HLOD_Env.prefab
  pos(-123.734, -1861.000, -889.033)  size(20658.506, 15000.000, 20658.506)  + 11 个 0
```

- 两条 env 的 pos/size **完全相同**，且都等于"整个 chunk 的加载包围盒"（两个 env 自己的 bbox 中心都是 `(-119.3, -2005.3, z)`，与之相差约 150 m）→ 这是**加载区包围盒**，不是每个 env 的摆放变换。
- 11 个尾随 float 全 0：位置 (0,0,0)、四元数 (0,0,0,0)、缩放 (0,0,0) —— 退化值，说明这些字段**没有使用**。
- carve 的 n = **0**：carve chunk 一个 env 链接都没有（因为 env 已被 flatten 进 chunk，见 §2.2）。

旁证（更强）：`GameplayRoot` 上的 FlowCanvas 流程 JSON 是**明文**（hall 160,104 B / town 108,784 B），其中动作节点 `Scene_SetDynamicEnvActiveAndLoad` 的 cfg 为

```json
{"envLink":{"pathLink":"Assets/Res/Maps/C03/SubLevels/Env/Map_C03_MainCity_Hall_1_HLOD_Env.prefab"}}
{"envLink":{"pathLink":"Assets/Res/Maps/C03/SubLevels/Env/Map_C03_MainCity_Hall_2_HLOD_Env.prefab"},"isShow":true}
```

**只有路径，没有 transform。** town 的同一节点列了 7 条（town_1_1/1_2/1_3/1_Global + town_2_1/2_2/2_3，后三条 `isShow:true`）。

### 2.2 决定性证据 2：carve 的 100% 重合

`map_carve_standardscene.prefab.ab`（chunk，21,184 B）里**内联了一个根节点，名字就叫 `Map_Carve_StandardScene_Env`**，即 env 实例被 flatten 进了 chunk。于是：

- 两边各 81 个 MeshFilter / 75 个不同世界位置；键 `(mesh 名, 世界坐标)` → **81/81 = 100%** 命中；
- env 的 rect 组件覆盖 63/81 个 renderer，**63/63 = 100% join 成功**（另 18 个本来没有 rect）；
- `map_carve_standardscene_cg_env` 同样 81/63，且 **rect 数值与普通版完全相同**（cg 变体只是页名带 `_CG_`）。

⇒ **同一坐标系、偏移 = 0**。这是因为 carve 的 chunk 根是 identity。

### 2.3 决定性证据 3：hall 只有丢根变换才对齐

用 159 个 `C03_Torch_SoundEm_*` 到 hall_1+hall_2 env 最近 renderer 原点的距离：

| 坐标系 | min | p10 | **p50** | p90 | max |
|---|---|---|---|---|---|
| 世界（chunk 根已应用） | 5.22 | 9.19 | **1454.60** | 1471.53 | 1482 |
| **pre-root 局部**（乘根矩阵逆） | 5.22 | 7.94 | **17.91** | 332.64 | 441 |

位置分布也吻合：env 的 y = p10 -1841.2 / p90 +32.41；torch 的 pre-root y = -1589.4 / +36.58。hall chunk 根 `C03_MainCity_Hall` 的 TRS = 位置 `(-530.00, 1618.00, 506.00)` + 四元数 `(0, -0.4694715, 0, 0.8829476)`（yaw ≈ -56.19°），det = 1.000。

⇒ **env prefab 与 chunk 的 pre-root（作者空间）同系；chunk 根节点携带的是"关卡摆放变换"，重建时应当丢掉。** 该变换在 prefab 里就能读到，**不需要跑模拟器抓运行时 transform**。

### 2.4 各 env prefab 之间也已经同系

同一区块内的 env 两两最近邻（p50 / p10，单位 m）：

| 配对 | p50 | p10 |
|---|---|---|
| hall_1_hlod ↔ hall_2_hlod | **0.0** | 0.0 |
| town_1_1 ↔ town_2_1 | **0.0** | 0.0 |
| carve_env ↔ carve_cg_env | **0.0** | 0.0 |
| ruin_1_hlod ↔ ruin_2_env | 151.7 | 2.9 |
| ruin_2_env ↔ ruin_hlod | **1458.1** | 0.0 |

⇒ hall / town / carve 的所有 env **直接按 identity 摆**即可；ruin 需要按 `ruin_1_hlod` 与 `ruin_2_env`/`ruin_hlod` 两组之间再定一次相对关系（先各按 identity 摆，再用最近邻核对）。

**bbox 不能作判据**：远建筑把 hall_1 的 y 拉到 `-4232..+222`、ruin_2_env 拉到 10,430，bbox 中心严重偏移。

### 2.5 c01 是例外（要写进"缺什么数据"）

`c01_railwaystation.prefab.ab`（2,532 renderer）与 `map_c01_poi_stationrailroad_1_env.prefab.ab`（13,375,170 B / 196 renderer）**0/196 命中**；共享 mesh 名只有 5 个且实例数严重不等（如 `MS_C02_MetalStoneBox_002_01` 16 vs 244），**等数配对 0 组 → Umeyama 拟合无解**。c01 的 chunk 是**已 flatten 且美术根全在 identity** 的形态（~130 个美术根 det=1.000，仅 `C01_RailwayStation` 根在 `(-1134.00, 14.00, 82.00)`）。c01 的 env prefab 是**被丢弃的源资产副本**（flatten 前的原件），页面靠的是 chunk 内联的 rect —— 这正好说明为什么 c01 能跑通而 4 个新区块不能：**c01 的 rect 在 chunk 里，4 个区块的 rect 在 env 里，而 4 个区块的场景又没有 env 的几何**。

---

## 3. join 怎么做（Q3）

### 3.1 现状：现有代码的键

`Assets/Editor/BuildMapScene2.cs`：

- 行 674 `ImportLightmaps()`：`JsonUtility.FromJson<LmDoc>(File.ReadAllText(Path.Combine(DataDir,"bakery.json")))` → `map[e.go] = e`；**键是 `e.go`**。
- 行 232：`if (UseBakery && lightmaps.TryGetValue(n.go.ToString(), out var lm) && lm.rect != null && lm.rect.Length == 4)` → `mpb.SetTexture("_LMAtlas", atlas)`；行 240 `var dirName = lm.atlas.Replace("_final","_dirmask")` → `mpb.SetTexture("_LMDir", dirTex)`。

即：**join 键 = 场景节点的 GameObject pathID**，`n.go` 来自节点表（`nodes.json` / `rail_nodes2.json`，由 `work/scene_dump2.py` 生成）。

### 3.2 可复核的匹配键（三级）

| 级别 | 键 | 适用 | 实测 |
|---|---|---|---|
| A（零成本） | **env prefab 内的 GO pathID**（rect 组件里本来就是 PPtr） | 场景**由 env prefab 生成**时 | carve env 63/63、town_1_2 env 33/33、ruin_2 env 108/108 —— 全部 100%，因为键就是 PPtr 本身 |
| B（推荐跨源） | `(mesh 资源名, 世界坐标四舍五入到 1e-3)` | 场景由 chunk 生成、rect 在 env 里 | carve chunk↔env **81/81 = 100%**，63/63 rect join |
| C（兜底） | GO 名 | 同名可用时 | carve 内联节点名 `Map_Carve_StandardScene_Env` 与 env 根同名；hall/town 的 env 里 GO 名有重名风险（多 building 合并） |

A 级最强：只要**场景源 = env prefab**，rect 完全不需要 join。这也是我建议的路线（§5.2）。

### 3.3 最小区块算一遍：`map_carve_standardscene`

| 指标 | 值 |
|---|---|
| chunk renderer / 世界位置 | 81 / 75 |
| env renderer / 世界位置 | 81 / 75 |
| 键 B 命中 | **81 / 81 = 100.0%** |
| env 侧带 rect 的 renderer | 63 |
| rect 成功 join 到 chunk 节点 | **63 / 63 = 100.0%** |
| 相对 chunk 全部 renderer 的覆盖率 | **63 / 81 = 77.8%**（另 18 个原包就没 bake rect） |
| 图集数 | atlasCount1 = 6，6 张 final（`LMA0..5`）+ 6 张 `_dir` |
| 页大小 | 1024²，rect 最小 0.00293×0.50293（≈3×515 px），最大 0.244141×0.75293 |
| 无 rect 的 18 个 | 集中在 gameplay 变体与 sky/far 层 |

⇒ **carve 可以作为样板区块直接开做**：把所有 rect 用 A 级键（原 PPtr）绑定，覆盖率 77.8%，零猜测。

### 3.4 hall 的 rect 组件结构未解（唯一硬骨头）

hall_2 env 里：

- `pid 8265340113245665208`，38,760 B，挂在 GO `Map_C03_MainCity_Hall_2_HLOD_Env`（与 GO 同名）；
- `pid 2843165234804274205`，11,180 B，`m_GameObject = (0,0)`（asset 型，ScriptableObject 形态）；
- hall_1 env 里有 11,076 B 的同类（pid -718765175891343580，`bakery_dump.py` 报 `renderers=130 mapped=1`）。

`work/bakery_dump.py` 在 hall_2 上的原始输出：`atlas textures=32  meshrenderers=350` → `! 8265340113245665208: index count 0 != 79, skipped` → `mapped renderers=0`。

我的扫描结果：32 个 LMA 图集 PPtr 在 raw 里**分散**出现（偏移 48,60,72,84,96,108,120 / 168,180 / 240,252,264,276,288,300,312 / 328,340,352,364），最长连续 run 只有 **7**，其后 int32 = 79；`fid==0 && pid∈MeshRenderer` 的最长连续 run 是 **185**（偏移 +3212），其后 int32 = **402**，再后是 `-1,-1,-1`。

⇒ hall 用的是**分组/嵌套布局**（疑似按图集分块存 renderer 索引），与 carve/town/ruin_2 的平面布局不同。**需要 2-4 小时专门逆一次**；不做也能先用别的手段（例如按 GO 名+mesh 从 32 张页里手工对照），但那是猜，违反"可复核"要求。

---

## 4. dirmask（Q4）

### 4.1 实际解码结果

样本：`raw/files/Download/ab/assets/res/maps/c03/lightmaps/map_c03_maincity_hall_1_env/map_c03_maincity_hall_1_env_lma14_dirmask.tga.ab`（1,216,803 B）

- bundle 内两个 `Texture2D`：`_LMA14_dirmask`（pid -4017497410221850777，1024×1024、**TextureFormat=50 = ASTC 6×6**、stream offset 0 / size 626,288）与 `_LMA14_final`（pid -2193052372660873291，1024×1024、fmt 50、stream offset 626,288 / size 626,288）。
- **两张页共用同一份 `.resS`**（`archive:/CAB-602b13f1647526d822387e092a0d7b8c/....resS`）→ 导出时按 offset/size 切，不能整块读。
- 解码（`work/tex_export2.manual_texture` + `decode`，后者内部用 `mesh_export4.bundle_res` 取 `.resS`）：

| 指标 | dirmask | final（对照） |
|---|---|---|
| `mean(abs(rgb*2-1))` | **0.919** | 1.402 |
| p50 / p90 模长 | 0.985 / 1.026 | — |
| 方向均值 | (0.007, 0.246, -0.028) | — |
| A 通道 == 0 | **91.1%** | 0% |
| A 通道 == 255 | 1.9% | 100% |
| A 通道中间值 | 7.0%（抗锯齿边） | 0% |

⇒ **RGB = 单位方向向量，按 `dir*0.5+0.5` 编码；A = 稀疏遮挡/阴影掩码。** 预览已存 `C:\Users\ASUS\AppData\Local\Temp\sl\dirmask_hall_lma14.png`（1024²，可直接看）。

### 4.2 Unity 2020.3 能不能直接用

**能，而且已经在用。** `Assets/Shaders/ExAstrisBakeryLit.shader`：

```
27:  _LMDir ("Lightmap Direction", 2D) = "grey" {}
43:  _LMDirStrength ("Directional Strength", Range(0,1)) = 0.35
379: float4 dm = tex2D(_LMDir, i.uvLM);
380: float3 dirWS = normalize(dm.rgb * 2.0 - 1.0);
381: lightDirWS = dirWS;
382: float ndl = saturate(dot(nWS, dirWS));
383: float shadow = lerp(1.0, dm.a, 0.15);
386: lm *= lerp(lerp(0.55, 1.0, ndl), 1.0, 1.0 - _LMDirStrength) * shadow;
```

`D:\tools\test\lma_dir` 里 49 张 c01 的 `*_dirmask.png` 就是这条通路的生产证据。⇒ **dirmask 不是"没实现"，而是 4 个区块的页没导进来。** 工作量从"写解码器"降级为"批量导出 + 放进 `Assets/LMA/`"。

⚠ 两个坑：① carve 的页后缀是 `_dir` 不是 `_dirmask`，`BuildMapScene2.cs:240` 的 `Replace("_final","_dirmask")` 对 carve 会找不到图 → 需要按区块配置后缀；② 一个页 bundle 里彩页+dirmask 共用一个 `.resS`，导出必须按 `stream.offset/size` 切，不能整块当一张。

---

## 5. 风险与代价（Q5）

### 5.1 要碰的文件

| 文件 | 性质 | 说明 |
|---|---|---|
| `work/merge_sublevels.py` | **新增** | 读 chunk 根节点的 env 清单（§2.1 的布局），对每个 env 跑 `scene_dump2` 的节点导出，按 `<env 名>/` 前缀合并进该区块的 `nodes.json`；世界变换 = identity（hall/town/carve）或相对修正（ruin） |
| `work/lma_export_all.py` | **新增**（可复用 `work/dirmask_export.py` + `work/tex_export2.py`） | 5 区块 238 张 final + 238 张 dirmask → `D:\tools\test\lma_<chunk>\`（PNG） |
| `work/bakery_dump.py` | **改**（向后兼容） | ① 图集匹配改用**全局 LMA pid 集合**；② 去掉 `len(raw)<4096: continue`（carve 3,084 B 会被跳过）；③ 支持 `_dir` 后缀；④ 输出键保持 `go`（= env prefab 的 GO pathID），这样 C# 侧不用改 |
| `work/pipeline_all.py` | **加开关** | 每区块可选 `sublevels: [...]`；未配置的区块走原路径，**46 个已跑通区块零影响** |
| `Assets/Editor/BuildMapScene2.cs` | **补丁（主线程独占，我不改）** | 只改一处：`static readonly string LmDirSrc = @"D:\tools\test\lma_dir"` 是**全局常量**，新增区块的页必须落进同一目录（或按 `EXA_CHUNK` 拼目录）。其余 `_LMAtlas`/`_LMDir`/`go` 键逻辑**已经够用，不用动** |

**对 46 个已跑通区块的影响：无。** 理由：节点表是每区块一份文件（`<chunk>/nodes.json`），`bakery.json` 也是每区块一份（`DataDir`），新增的只有"多了一份节点 + 一份 rect"。rail（c01）走 `IsRail` 分支完全不动。

### 5.2 推荐路线（按区块）

1. **carve（先做，样板）**：场景源改成 **env prefab 本身**（`map_carve_standardscene_env` 81 renderer，chunk 内那份是它的 flatten 副本），rect 用 A 级键原生绑定 → 63/63 直出，**零匹配风险**。gameplay 4 个 renderer 从 `map_carve_standardscene_gameplay.prefab` 追加（无 rect）。
2. **ruin**：场景源 = `ruin_1_hlod_env`(37) + `ruin_2_env`(269，108 rect) + `ruin_hlod_env`(137)；先各按 identity，再用最近邻核对两组相对关系（`ruin_2_env ↔ ruin_hlod` p50 1458 m 说明有位移，需要试 2-3 个候选偏移）。
3. **town**：场景源 = 96 个 hlod0 building（3,679 renderer，427 rect）+ 8 个 env（553，64 rect）。rect 主要在 building 里，且**每栋楼一个 prefab、rect 原生 PPtr** → 键 A 全通；风险转为"96 个 prefab 合并进一张节点表的命名冲突"。
4. **hall**：env 2 个 / 472 renderer / 页 57 张，但 **rect 组件结构未解**（§3.4）。要么先逆结构（2-4 h），要么先只做彩页 + 均匀 `_LMGlobal`（画面会亮但无方向感），后续再补 dirmask。

### 5.3 工作量

| 项 | 估时 |
|---|---|
| 页导出 238+238 + 命名/后缀适配 | 0.5 天 |
| chunk→env 清单解析 + env 节点合并 + 命名空间前缀 | 1 天 |
| rect 导出器泛化（全局图集集合、carve 小组件、`_dir` 后缀） | 0.5 天 |
| C# 页目录补丁（他人主线程执行） | 0.2 天 |
| carve 端到端（exe 实拍对比验收） | 1 天 |
| ruin / town 各区块调偏移 + 验收 | 2.5 / 3 天 |
| **hall**（含逆 rect 结构） | 4-6 天 |
| **合计** | **约 10-14 人天**，其中 carve 2 天可独立交付 |

构建成本：`BuildMapScene2.cs` 注释写明"98 张图集页、每张约 1.3 s、占 156 s 构建里的 129 s"。238 张 → 约 +5~10 分钟构建，`Assets/LMA` 增量约 300-500 MB。

### 5.4 值不值得做

**值得，但顺序很重要。**

- 收益：这 4 个区块现在**完全没有 bake 光照**（`chunk bundle 内 0 张 LMA、0 个内联 rect`），也就是画面里没有原版的烘焙明暗和方向光。这是"对齐原版画面"这条里程碑上**最大的单项差距**；接上以后 5 个区块从"平光"变成"原版光照"。
- 成本：carve 2 天就能验证整条路（100% 匹配、零猜测）；town 虽然 renderer 多但键是原生 PPtr，风险低；**唯一真正贵的是 hall**（rect 结构要逆）。所以：**carve → ruin/town → hall**，hall 单独排期，不要堵在前面。
- 决定性利好：`BuildMapScene2.cs` 里的 `_LMAtlas`/`_LMDir` 绑定和 shader 的 dirmask 通路**已经存在且在生产用**（c01 49 张在跑）。这条路的绝大部分是"数据搬运 + 键对齐"，不是新渲染功能。

---

## 6. 没验证到的 / 缺什么

1. **hall 的 rect 组件内部结构**（§3.4）—— 38,760 B 的分组布局没解出来。缺的是 2-4 小时逆向，不是数据。
2. **c03 运行时世界空间是否真等于"env identity + chunk 根已丢弃"** —— 现有证据是三点共线（carve 81/81 精确重合；hall pre-root 距离 17.9 m；flow 节点只有 path 无 transform），但**没有运行时实拍反证**。c01 因已 flatten 无法反证。若要做终极确认：跑一次模拟器抓一条 env 实例的 worldPosition（但按现有证据我认为不必要）。
3. **ruin 三组 env 之间的相对偏移**（`ruin_2_env ↔ ruin_hlod` p50 1458 m）—— 只有最近邻判据，没有确定值；需要按区块试摆。
4. **c01 的 sublevel 偏移**（0/196、无等数配对）—— c01 已 flatten，这条路不影响它；但若将来要重做 c01 的 sublevel，需要另找键（例如按 mesh 名分组做局部拟合，或抓运行时）。
5. **`audit2` §1 的数字来源**（501/513 等）—— 仓库内脚本复现不出来，我给了实测表（§1.1）。若那组数字来自某个未提交的临时脚本，需要找回或作废。
6. **238 张页的完整解码** —— 我只解了 1 张 dirmask + 对照 1 张 final。其余 237 张的格式假设（都是 ASTC 6×6 / 1024²）**未逐张验证**；实施时应加一个"尺寸/格式断言"。
7. **页的 sRGB / Gamma 处理** —— `BuildMapScene2.cs` 已按 BC7、无 sRGB、无 mip 导入并做 `pow(x, _LMGamma)` 补偿；我**没有实机验证**新页在 Gamma 管线下是否过亮/过暗（hall 的页亮度分布与 c01 是否一致未比对）。
8. **未启动 Unity**：所有结论来自资产字节与源码静态阅读，`UseBakery` 这条分支在新区块上的实际渲染效果**未验证**。

---

## 7. 复核方式（可重跑）

临时脚本都在 `C:\Users\ASUS\AppData\Local\Temp\sl\`（**不在仓库内**，未污染工程）。Python：`C:/Users/ASUS/.dsh/dsh-runtimes/dsh-primary-runtime/dependencies/python/python.exe`（3.12 + numpy/Pillow），工作目录必须是 `D:\Desktop\ExAstris`（UnityPy 的 typetree sqlite 是相对路径）。

| 脚本 | 作用 |
|---|---|
| `lib.py` / `lib2.py` | 加载 bundle（`raw/files/Download/ab/assets/...`）、`graph()` 出 renderer 世界坐标、`bakery()/bakery2()` 解 rect 组件 |
| `place3.py` / `place4.py` | 解析 chunk 根节点的 env 清单（§2.1），打印每条 env 路径 + 17 个 float |
| `carvehdr.py` / `carvehdr2.py` | 打印 carve rect 组件的真实字节偏移（§1.2 表） |
| `agg.py` | 按区块/目录统计 env、hlod0、hlod1 的 renderer 数与 rect 数（§1.1 表） |
| `dirm.py` / `dirm2.py`（dirmask 解码） | 用 `work/tex_export2.manual_texture` + `decode` 解一张 dirmask，输出统计 + PNG |
| `scanall.py` / `pages.py` | 扫描各区块的所有 prefab / 页 bundle，统计页数与归属 |

关键数字自查命令（示例）：

```bash
cd /d/Desktop/ExAstris
PY=C:/Users/ASUS/.dsh/dsh-runtimes/dsh-primary-runtime/dependencies/python/python.exe
$PY /tmp/sl/place4.py      # chunk→env 清单 + 两个 env 的 bbox
$PY /tmp/sl/carvehdr2.py   # carve rect 组件偏移
$PY /tmp/sl/agg.py         # 各区块 renderer / rect 统计
```

---

*报告结束。全程只读；未启动 Unity、未构建、未修改任何工程文件、未 git commit。*
