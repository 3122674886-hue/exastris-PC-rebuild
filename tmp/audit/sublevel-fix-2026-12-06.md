# 2026-12-06 子关卡数据审计：`c03_transition` 覆盖率冲突 + ruin 三组 env 偏移

只读审计。没有改任何已有文件、没有开 Unity、两个仓库都没有 commit。
新建的文件只有 `tmp/audit/sublevel_fix/`（脚本与中间数据）和本报告。

一句话结果：**transition 旧结论对（30/60，1 页 final + 1 页 dirmask，rect 内联在 chunk bundle，可以直接换原版 bake），v2 的 0/60 是解析器 bug；ruin 三组 env 不需要"各自"的偏移，三组共用 chunk 根变换 T，env 内容本身是 chunk-local 帧，把它放进世界需要 T = 平移 (-2923, -1265, 2092) / yaw +120.949° / scale 1。**

---

## 1. 做了什么

新脚本（都在 `tmp/audit/sublevel_fix/`，只读输入）：

| 脚本 | 作用 |
|---|---|
| `geomlib.py` | 缓存 `out/p2/pidname.json`（152 MB / 1,366,824 条）与 `mesh_export4.cab_map()`；`scan(bundle)` 返回 renderer 的 world 位置/旋转/缩放（沿 `m_Father` 递归，depth<64）；MeshRenderer 按原始字节读 `152 + 12*nmat`，`m_GameObject` 在 +4 |
| `probe_chunkroot.py` / `frame_decision.py` | 解 `POIChunkRoot`（528 B）与其 `m_poiSubEnvironments[]` |
| `dump_mb.py` / `decode_ft_storage.py` / `probe_mb_header.py` | 逐字段 dump `ftLightmapsStorage`（2328 B）到 `ft_storage_dump.txt` |
| `resolve_transition_rects.py` | transition 的 rect → MeshRenderer → GameObject join，产出 `transition_rects.json`（30 条） |
| `probe_transition_textures.py` | 手写 Texture2D 头解析（UnityPy 的 typetree 在这批 Texture2D 上 `EOFError: read_str out of bounds`），解出两张 1024² ASTC 6×6 并落 PNG |
| `offset_test.py` | chunk renderer（world 与 pre-root 两种帧）× env 内容的最近邻/精确重合 |
| `ruin_vs_hlod0.py` | env × building hlod0，四种变换假设 |
| `frame_vs_nodes.py` | env × **生产 node 表**（`D:\tools\test\<chunk>\nodes.json` 的 `w` 与 `pos`） |
| `anchor_match.py` | 名字锚点匹配（结论：ruin 无可用同名锚点，别再试） |

复现命令（Python 3.12：`C:/Users/ASUS/.dsh/dsh-runtimes/dsh-primary-runtime/dependencies/python/python.exe`）：

```
cd /d/Desktop/ExAstris
$PY work/scene_dump.py raw/files/Download/ab/assets/res/maps/c03/chunks/c03_transition.prefab.ab \
    --out tmp/audit/sublevel_fix/nodes_transition.json     # -> nodes=60 withMesh=60
$PY tmp/audit/sublevel_fix/frame_decision.py               # POIChunkRoot + load bounds
$PY tmp/audit/sublevel_fix/offset_test.py                  # carve/hall/ruin 对照
$PY tmp/audit/sublevel_fix/ruin_vs_hlod0.py                # ruin env × hlod0 四假设
$PY tmp/audit/sublevel_fix/frame_vs_nodes.py               # env × 生产 node 表
```

---

## 2. 证据

### 2.1 `c03_transition` 的 rect 组件原始字节

bundle：`assets/res/maps/c03/chunks/c03_transition.prefab.ab`，1,111,397 B，1051 个对象。
类直方图：GameObject 298、Transform 298、**MeshRenderer 60**、MeshFilter 60、ParticleSystemRenderer 116、ParticleSystem 116、MonoBehaviour 86、MonoScript 12、**Texture2D 2**、BoxCollider 2。

MonoBehaviour 头（这版 build 的布局，先按 +12 读会全错）：

```
+0  PPtr m_GameObject (12)
+12 uint8 m_Enabled + 3 pad
+16 PPtr m_Script (12)
+28 string m_Name (int32 len, bytes, align4)
```

12 个 MonoScript 是：CinemachineSmoothPath、LightPOIChunkSetting、**ftLightmapsStorage**、Bloom、GRNAutoExposure、Tonemapping、Volume、VolumeProfile、HeightFog、BakeryLightmappedPrefab、POITransition、HGLodGroup。
**没有 `BakeryPrefabLightmapData` 这个类**——承载 rect 的是 **两个 `ftLightmapsStorage`，各 2328 B**，它们所在 GameObject 的*名字*叫 `BakeryPrefabLightmapData`：

- 组件 pid `-7781118055336267683`，GO `-7236730867512434266`
- 组件 pid `-3415514980831165665`，GO `6215492404753826459`

字段顺序来自 `out/il2cpp/assemblies/BakeryRuntimeAssembly.dll.cs:693`（`class ftLightmapsStorage`）：maps、masks、dirMaps、rnmMaps0/1/2、mapsMode、bakedRenderers、bakedIDs、bakedScaleOffset、bakedVertexColorMesh、nonBakedRenderers、bakedLights、bakedLightChannels、…、compressedVolumes。

逐字节 layout（两个组件完全一致，走到 +2328 正好收尾）：

```
+32   maps.count=1        PPtr(fid 0) Map_C03_CG_Transition_Env_LMA0_final    pid -2866977063618835929
+48   masks.count=0
+52   dirMaps.count=1     PPtr(fid 0) Map_C03_CG_Transition_Env_LMA0_dirmask  pid -4544723471848277891
+68.. +80  rnmMaps0/1/2、mapsMode 全 0
+84   bakedRenderers.count=49  @+88   前 34 个是 PPtr(0,0) 空项，有效 MeshRenderer 15 个落在 +496..+676
+676  bakedIDs.count=49        @+680  49 个值全是 0
+876  bakedScaleOffset.count=49 @+880 49 个 Vector4 rect，有效的是 index 34..48
+1664 bakedVertexColorMesh.count=49 @+1668 全 null
+2256 之后所有 list count=0
```

rect 是 `(x, y, w, h)`，例如 index 34 = `(0.119141, 0.119141, 0.00293, 0.50293)`；49 个 rect 在 x,y ∈ [0.119141, 1.0] 内按 14 列铺开、间隙 0.00293 ⇒ 1024² 单页，0.125 ≈ 128 px。

### 2.2 60 个节点里到底多少个能 join —— **30**

- `bakedRenderers` 的 15 个有效 MeshRenderer 逐个解析出 GameObject pid，**每个都命中 chunk 里的 60 个 MeshRenderer 之一**；两个组件各覆盖 15 个*不同*的 GO，合计 **30 个 GO**。
- 与重新导出的 node 表（`nodes_transition.json`，60 条，`w == pos`，即 transition chunk 根是 identity）求交：**30/60 命中，30 条无 rect**。
- 命中/未命中的构成（按名字去后缀）：

| 状态 | 名字 | 个数 |
|---|---|---|
| 有 rect | `P_C03_FarRock_001_09` | 14 |
| 有 rect | `P_C03_FarRock_001_11` | 8 |
| 有 rect | `P_C03_FarRock_001_08` / `_10` | 4 / 4 |
| 无 rect | `Plane` | 24 |
| 无 rect | `P_C03_Boss_Sky_01` | 2 |
| 无 rect | `P_C03_FarRock_001_08/_09/_10/_11`（无后缀那一份） | 各 1 |

⇒ **30/60 = 50%，和旧结论的数字一致**。所有被 bake 的都是远山岩块，Plane / 天空 / 岩块的基础副本没被 bake。

两张页是真的能解：

- 都是 1024×1024、`m_TextureFormat=50`（ASTC 6×6）、mip 11、`CompleteImageSize=626,288`；
- 同一份 `.resS`：`archive:/CAB-46ef0120b084aeffb2a91698dfd0d967/…resS`，dirmask offset 0、final offset 626,288（同一文件两段）；
- 已落 PNG：`tmp/audit/sublevel_fix/Map_C03_CG_Transition_Env_LMA0_final.png`、`…_dirmask.png`。

**不是"1 页 + rect 内联"那么笼统：是 1 页 final + 1 页 dirmask，两份 `ftLightmapsStorage`，各自 49 槽 / 15 有效，rect 全部内联在 chunk bundle 里，atlas PPtr 的 `fileID == 0`（同 bundle）。** 组件 2328 B。

### 2.3 v1 / v2 各自漏在哪（用偏移说话）

**v1（`work/bakery_dump.py`）** 三道门，第一道就死：

1. `work/bakery_dump.py:118` `if len(raw) < 4096: continue` —— 组件 2328 B < 4096，**整条跳过**。这是 0 的直接原因。
2. 就算去掉这道门：`find_renderer_array`（`:64-79`）要求 `50 <= c <= 8000`，真实 count 是 **15**，永远找不到。
3. 就算放宽到 15：`idx_off = r_off + 4 + r_count*12` = 496+4+180 = **+680**，而 +676 才是 `bakedIDs.count`；它读 +680 拿到的是 bakedIDs 的第 0 个*元素*（0），`0 != 15` → `index count 0 != 15, skipped`。

**v2（`work/bakery_dump_v2.py`）**：

1. `pptr_runs(raw, is_mr, 2)` 能识别出 `(offset=496, count=15)`（`is_mr` 只要 `fid==0 && pid in mrs`）。
2. `:191` `if r_off < 4 or struct.unpack_from('<i', raw, r_off - 4)[0] != c: continue` —— 它去 **+492** 找 count，+492 是第 34 个空 PPtr 的 pathID 高 32 位 = **0**，而 c=15 ⇒ `0 != 15`，直接 `continue`。这是 0 的直接原因。
3. 就算去掉这道门，元素布局也不对：v2 假设 `count + renderers + idxCount + idx[c] + rect[c]`，真实布局是 `count(49) + renderers(49)`、`count(49) + bakedIDs(49)`、`count(49) + rects(49)`。v2 的 `post = 496+180 = +676` 会把 **+676 的 count=49 当 idxCount、+680 的 bakedIDs 当 idx**，`rect` 起点算到 **+740**（真实 +880）——那里还是 bakedIDs，`floats_ok` 也会挂。

⇒ 两者都不是"没找到 bundle"或"没找到页"的问题，是**数组前置空项**（34 个 `PPtr(0,0)`）把 count 推到了 +84、把有效段推到了 +496，而两个脚本都在 `r_off - 4` 找 count。

### 2.4 ruin 三组 env 的坐标系与偏移

**① `POIChunkRoot` 根本没有变换字段。** `out/il2cpp/assemblies/Assembly-CSharp.dll.cs:175009` `class POIChunkRoot` 字段：`string m_streamingPath; OrientedBounds m_streamingOrientedBounds; float m_hlodDistance; float m_subEnvironmentCachedTime; List<OrientedBounds> m_hlodUnloadOrientedBoundsList; List<POISubEnvironment> m_poiSubEnvironments;`；`POISubEnvironment`（`:174834`）= `GameObject m_subEnvGameObject; HLODVolumeManager m_hlodVolumeManager; PrefabPathSoftLink subEnvPrefab; OrientedBounds subEnvLoadOrientBounds; GameObject m_subEnvHLODGameObject; PrefabPathSoftLink subEnvHLODPrefab; bool isUnloadBoundsValid; OrientedBounds subEnvUnloadOrientBounds; bool isActiveDefault/isVisible/isHLODVisible; ftLightmapsStorage lightmapsStorage; bool m_initLightmapsStorage/m_lightProbesAdded;`
`OrientedBounds`（`UnityEngine.CoreModule.dll.cs:3553`）= `Bounds m_AABB`（center 12 + extents 12）+ `float m_EulerY` = 28 B。
**只有路径、AABB 载入体积、距离、缓存状态，没有 position/rotation/scale。** 所以"按某个偏移实例化 env"这件事在数据里不存在——env 只有"父节点是谁"这一种放置方式。

`c03_ruin` 的 POIChunkRoot（528 B）解出来：

```
+32 m_streamingPath "Assets/Res/Maps/C03/Chunks/C03_Ruin.prefab"
+80 streaming  AABB center (-2873.238, -1214.13, 1951.821) extents (260.437, 100.87, 286.652) eulerY 0
+108 m_hlodDistance 100.0    +112 m_subEnvironmentCachedTime 10.0
+116 m_hlodUnloadOrientedBoundsList.count = 0
+120 m_poiSubEnvironments.count = 3
  [0] Map_C03_Ruin_2_Env.prefab        center (-2875.640, -1214.13, 1719.000) extents (260.437, 100.87, 286.652) eulerY 71.0
  [1] Map_C03_Ruin_1_HLOD_Env.prefab   center (-2312.419, -1409.76, 1893.150) extents (924.149, 623.003, 778.976) eulerY 0
  [2] Map_C03_Ruin_HLOD_Env.prefab     center (-2312.419, -1409.76, 1893.150) extents (924.149, 623.003, 778.976) eulerY 0
```

**② 三个 env prefab 的根全是 identity**（pos (0,0,0)、rot (0,0,0,1)、scale 1），所以 prefab 里的坐标就是"作者写的那一帧"，没有自带偏移。

**②' chunk 的根变换（`m_Father == 0` 的 Transform 全列，yaw 由 `2·atan2(q.y, q.w)` 算）**：

| chunk | 根数 | 非 identity 的根 |
|---|---|---|
| `carve/map_carve_standardscene` | 1 | 无（`Map_Carve_StandardScene` 全 0 / scale 1） |
| `c03_ruin` | 8 | `C03_Ruin` (-2923, -1265, 2092) yaw **120.949**；`Map_C03_Ruin_Narrative` (-940.244, 1266.954, -719.064)；`P_C03_Ruin_AudioEM` (-4.845, 6.597, -85.386) |
| `c03_maincity_hall` | 7 | `C03_MainCity_Hall` (-530, 1618, 506) yaw **−56.0**；`P_C03_Hall_Audio_Room` 同值；`Map_C03_Hall_Narrative` (-940.244, 1266.954, -719.064) |
| `c03_transition` | 9 | **无**（`C03_Transition`、`Map_C03_CG_Transition_Env`、`P_C03_FarRock_001_05..11` 全 identity） |

注意 `Map_C03_*_Narrative` 在 ruin 和 hall 里是同一组数字，说明这些是"叙事相机/路径"的固定摆位，跟美术内容无关。

**③ env 内容所在的那一帧是 chunk-local，不是世界。** 决定性证据是 15 个"垃圾对象"：

- `map_c03_ruin_hlod_env.prefab.ab` 里有 29 个 renderer 的 yaw 恰好是 **−120.9°**（= −chunkYaw），其中 15 个位置完全一样：**(290.928, 1265.000, 3582.702)**，四元数 `(0, −0.8701, 0, 0.4928)`。
- 这正好等于 **T⁻¹·(0,0,0)**：`T = 平移(-2923,−1265,2092) + yaw 120.949°`，`R⁻¹·(-t) ≈ (290.3, 1265.0, 3583.9)`，旋转恰为 `R⁻¹`。
- 含义：这些对象在世界原点上，它们存下来的 local 坐标 = `T⁻¹·0` ⇒ **env prefab 的内容是以 chunk 根（T）为父节点烘出来的**，也就是 chunk-local 帧。它们本身是废弃/未参与烘焙的物体，跟可见场景无关。

**④ 几何重合度（不是最近邻单一判据，四个假设一起比）。**
`offset_test.py`：chunk 的 170 个 renderer（85 个在 `C03_Ruin` 下 = local、85 个在 `Map_C03_Ruin_Gameplay` 下 = 坐标与 local 相同），最近邻 p25/50/90（m）：

| 区域 | env | env 相对 chunk **pre-root** | env 相对 chunk **world** |
|---|---|---|---|
| carve（对照） | standardscene_env / cg_env | **精确 81/81，0.0/0.0/0.0** | 81/81，0.0/0.0/0.0（该 chunk 根是 identity） |
| hall（对照） | hall_1_hlod_env | 370.0 / 375.3 / 384.4 | 375.5 / 1063.5 / 2064.5 |
| hall（对照） | hall_2_hlod_env | 299.2 / 300.4 / 306.8 | 300.8 / 893.0 / 1877.6 |
| ruin | ruin_1_hlod_env | 153.6 / 169.8 / 196.2 | 169.8 / 1406.1 / 2639.2 |
| ruin | ruin_2_env | 114.8 / 131.8 / 236.9 | 131.9 / 1219.3 / 2250.4 |
| ruin | ruin_hlod_env | **7.5 / 8.7 / 14.5** | 8.7 / **1907.5** / 3842.0 |

`ruin_vs_hlod0.py`：ruin 的 136 个 building hlod0（470 个 renderer，bbox x[-9.9,279.1] y[-24.2,53.2] z[-88.7,310.6]），四种变换假设，最近邻 p10/50/90 + 20 m 内占比：

| env | identity（不动） | 加 chunk 根 T | T⁻¹ | 只 yaw |
|---|---|---|---|---|
| ruin_1_hlod_env | **5.64 / 8.55** / 470.8，62.2% < 20 m | 3283.6 / 3397.7 / 3514.5，2.7% | 3329 / 3392 / 3559，0% | 126.1 / 135.8，0% |
| ruin_hlod_env | **4.00 / 8.36** / 3530.1，73.7% < 20 m | 37.5 / 3649.9 / 3720.6，10.2% | 3599 / 3676 / 4269，0% | 56.9 / 121.0，0% |
| ruin_2_env | 332.7 / 3385.6 / 5010.8，0% | 863.5 / 2031.3 / 3267.2，0% | 3358 / 4064 / 6036，0% | 422.1 / 3487.2 / 5085，0% |

`frame_vs_nodes.py`（env × **生产 node 表**，`D:\tools\test\c03_ruin\nodes.json` 85 条，`w` 与 `pos` 不同）：

| env | identity vs `w` | **env·T vs `w`** | identity vs `pos` | env·T vs `pos` |
|---|---|---|---|---|
| ruin_hlod_env | 3844.9 / 3923.3 / 4414.0，0% < 20 m | **8.63 / 21.53**，**46.7% < 20 m** | 75.1 / 103.3，0% | 0.16 / 3770.9，10.9% |
| ruin_1_hlod_env | 3579.8 / 3638.9 / 3806.5，0% | 134.0 / 280.3 / 599.9，0% | 72.0 / 250.0 / 561.0，0% | 3429.8 / 3529.0，0% |

**⑤ 结论是一条规则，不是三组数字。** 三个 env prefab 的根都是 identity，内容都在 chunk-local 帧，所以**三组用的是同一个变换**：

```
T = 平移 (-2923.0, -1265.0, 2092.0)
    旋转 quaternion (0, 0.8701, 0, 0.4928) = 绕 Y 轴 +120.949°
    缩放 1
```
（T 就是 `C03_Ruin` 这个根 Transform 的 `m_LocalPosition` / `m_LocalRotation` / `m_LocalScale`，原样读出来的。）

- `map_c03_ruin_1_hlod_env`：同 T
- `map_c03_ruin_2_env`：同 T
- `map_c03_ruin_hlod_env`：同 T

世界位置 = `T ∘ (prefab 内的 local 链)`。env 之间**没有任何额外相对偏移**（三组一起烘在同一帧，根都是 identity）。

**⑥ 关于"到底该 env 加 T 还是 node 表去 T"——这是这条链上唯一的真坑，见 §4。**

---

## 3. 结论

| 问题 | 判定 | 证据强度 |
|---|---|---|
| transition 是 0/60 还是 30/60 | **30/60（50%）**，旧结论对，v2 的 0/60 是解析器 bug | 直接字节 + 与重导出的 60 条 node 表求交 |
| transition 结构 | 1 页 final + 1 页 dirmask，两份 `ftLightmapsStorage`（2328 B，各 49 槽 / 15 有效），atlas `fileID==0` 同 bundle | 解出两张 1024² ASTC 6×6，同 `.resS` 两段 |
| 能否换原版 bake | **能，覆盖 30/60**；未覆盖的是 24 个 Plane、2 个 Boss_Sky、4 个无后缀岩石 | 与 node 表逐条求交 |
| v1 漏在哪 | `:118` 2328 < 4096 直接跳过；其次 count 下限 50；再其次 idx count 读 +680 | 三条都能复现 |
| v2 漏在哪 | `:191` 在 +492 找 count（空 PPtr 高 32 位 = 0 ≠ 15）；布局假设也错（rect 起点 +740 vs 真 +880） | 同上 |
| ruin env 偏移 | **三组共用 chunk 根 T**，无各自偏移；env 内容是 chunk-local 帧 | 15 个垃圾对象 = `T⁻¹·0` + `R⁻¹`；几何 8.4–8.7 m p50 / 62–74% < 20 m；对照 carve 81/81、hall 300–375 |

---

## 4. 给别人留的坑（重要）

**(a) "env 按 identity 实例化、丢 chunk 根" 与当前管线不一致。**
`work/scene_dump.py` 写的是 **`w` = 累加世界矩阵**（`_world()` 从 MeshFilter 的 Transform 沿 `m_Father` 递归），`BuildMapScene2.cs:137` 用的是 `n.w` / `n.wrot` / `n.wscale`。也就是说**生产 node 表是世界坐标（已含 T）**。
而 env prefab 的内容是 chunk-local。两者要一致只有两条路：

- **A（推荐，零改 C#）**：把 env（以及未来的 building hlod0）渲染器也写成 node，坐标给 `w = T · local`、`wrot = q_root ⊗ q_local`、`wscale = local 缩放`；rect 键仍然是 env prefab 的 GO pathID。
- **B**：让 node 表回到 local（scene_dump 不乘根 T，或把根 T 从每个 chunk 的 dump 里剔掉），env 才保持 identity。parent 说的"丢 chunk 自己的根变换"就是 B。

**两条都对，但必须全场景统一**；现在管线是 A。carve 之所以"identity 就对了"是因为 **carve 的 chunk 只有 1 个根、就是 identity**（`Map_Carve_StandardScene` 全 0，见 §2.4②'），它不能当作"env 一律 identity"的证据。hall 的根是 `(-530, 1618, 506) yaw −56.0°`（parent 记的 −56.19 是同一件事的另一个读数），ruin 的根是 `(−2923,−1265,2092) yaw 120.949°`——这两个区一旦混帧就是 1000–3800 m 的错位，正好是旧结论里那个 p50 ≈ 1458 m 的量级。

**(b) 旧的 "p50 1458 m" 可以解释了**：把 env 内容（local）拿去和**加了根 T 的 chunk 世界坐标**比，就是 1406 / 1219 / 1907 m（上表 ruin 一列），和 1458 同量级。它不是"偏移错了"，是**比了两帧**。

**(c) transition 的 `D:\tools\test\c03_transition\nodes.json` 是旧的（28 条）**，而现在 `work/scene_dump.py` 重导出是 **60 条**。拿旧的 28 条去对 30 条 rect 只会命中 15 条；重新 stage 之后才是 30/60。

**(d) 这版 `work/scene_dump.py` 不写 `wrot` / `wscale`**（只有 `w`），而 `D:\tools\test\c03_maincity_hall\nodes.json` 里有 `wrot`/`wscale`——说明 stage 用的是另一个版本的脚本。C# 里 `wrot == null` 时回退到 `rot`（local）；对有旋转父节点的 chunk 这会错。transition 恰好 `w == pos`（链是平的）所以没事，但别的 chunk 不一定。

**(e) `POIChunkRoot` 里的 AABB 是"载入触发体积"，不是内容包围盒**，别拿它反推内容位置（我试过，hall 的 y=2037 vs env 内容 y≈−964，对不上）。

**(f) ruin 的 chunk 里道具是双份**（85 个在 `C03_Ruin` 下 = local，85 个在 `Map_C03_Ruin_Gameplay` 下 = 与 local 同坐标），所以"把 170 个道具混在一起算最近邻"这类测试对 T 是对称的，不能判帧。必须像 `offset_test.py` 那样分 `world` / `pre` 两列。

**(g) transition 的 chunk 根是 identity**（`w == pos`，max diff 0.0005），所以 transition 完全没有帧的问题，rect 键直接用 GO pathID。

---

## 5. 下一步（Unity 侧要做什么）

### transition（现在就具备落地条件）

1. 从 `tmp/audit/sublevel_fix/transition_rects.json` 生成 `D:\tools\test\c03_transition\bakery.json`：
   `{"items":[{"go":"<GO pathID 字符串>","atlas":"Map_C03_CG_Transition_Env_LMA0_final","rect":[x,y,w,h]}, ...×30]}`
   ——`go` 必须是与 **新导出的 60 条 node 表**同一个 GameObject pathID（`scene_dump` 的 `go` 字段），否则 C# 的 `lightmaps[go]` 查不到。
   该 json 没存 atlas 名（30 条全是同一页、`idx` 全 0；两个组件各 15 条：`-7781118055336267683` / `-3415514980831165665`）。`rect` 已核过没有全 0 项，w/h 落在 0.503–0.878。
2. copy 两张页（两者放哪个目录都行，`ImportLightmapPages()` 会同时扫 `LmSrc` 和 `LmDirSrc`）：
   - `Map_C03_CG_Transition_Env_LMA0_final.png` → `D:\tools\test\lma_rail\`
   - `Map_C03_CG_Transition_Env_LMA0_dirmask.png` → `D:\tools\test\lma_dir\`
   （源文件已在 `tmp/audit/sublevel_fix/`）
3. 重新 stage node 表（旧的 28 条要换掉），然后 `EXA_CHUNK=c03_transition` + `EXA_BAKERY=1` 重跑。
4. 期望日志：`[RT2] lightmaps entries=30`、`[LMABC7] … copied=2`；场景里 30 个远山岩块有原版间接光，24 个 Plane / 2 个天空球 / 4 个岩石走 Unity 自烘（它们本来就没被 bake）。

### ruin（先定帧，再谈 copy）

1. 先按 §4(a) 决定 A 还是 B。选 A 的话，env 渲染器入 node 表时原点给 `w = T·local`（T 见 §2.4⑤），rect 键 = env prefab 的 GO pathID。**不需要给 env 三组各写一个偏移**。
2. ruin 的 rect 覆盖率还是 24.6%（v2 的解析同款 bug），page 列表得等 `bakery_dump_v2.py` 按 §2.3 修好（去掉 `r_off-4` 找 count、改成"count 在 `bakedRenderers` 段前 4 字节、idx/rect 各自带自己的 count"）之后才准。
3. 期望日志（修好之后）：`[RT2] lightmaps entries=<n>`，`[LMABC7] copied=<页数>`。

---

## 6. 没验证到的部分

1. **hall 的 17.9 m 没能复现**。我用 hall 的 58 个 chunk renderer 对 hall env 得到 local 300–375 m、world 893–1063 m；`frame_vs_nodes.py` 用生产 node 表得到 `env·T vs w` 59–776 m、`env identity vs pos` 85–773 m。数量级一致（local/T 一侧明显更好），但具体 17.9 的口径（那 159 个 torch 是从哪张表取的）我没找到。
2. **`map_c03_ruin_2_env`（269 个 renderer，位于 local z≈3000 的远端区）没有独立几何证据**。它那片区域 building hlod0 一个 renderer 都没有（hlod0 bbox z ≤ 310.6，`z>1000` 的有 0 个），chunk 里也只有 4 个 `cm`（Cinemachine）落在 z 2500–3500。所以它的"无偏移"是靠：根是 identity + 与 ruin_1/ruin_hlod 同一帧同一烘培 + `POIChunkRoot` 无变换字段 + 世界帧假设下反而更差（2031 vs 3385）。
3. **没验证 town 的 building hlod0 是怎么进 node 表的**（`work/pipeline_all.py` 只遍历 `chunks/*.prefab.ab`，hlod0 现在根本不在任何已建场景里；`D:\tools\test\c03_maincity_town\nodes.json` 只有 69 条）。若 town 将来按 local 入表而 chunk 是 world，会出现同款错帧。
4. **transition 的 rect 朝向没做视觉验证**，只按 carve 的既有结论默认 `EXA_LMRECTORDER=1`（rect 正）。30 条 rect 的 x/y 都从 0.119141 起、14 列铺开，和"1 页 1024²、13×13 格"自洽，但没出图对比。
5. **v2 里 ruin 的 109/443 没重算**，只引用了 `tmp/sublevel/coverage5_v2.json`。
6. **没查那 4 个"无后缀岩石"为什么没被 bake**（可能只是烘焙时被排除，也可能在另一个 storage 里没被读到）。
7. `bakedIDs` 全 0 的语义我只在 transition 上验证过（0 = 有效），别的 chunk 是否也这样没抽样。
