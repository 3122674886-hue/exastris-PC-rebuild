# carve 63 条 Bakery lightmap rect 冲突裁决（只读）

## 2026-12-06 10:35  carve 的 63 条 rect：v3 正确、已部署那份整体错位 4 字节，须替换

**做了什么**

- 全程只读。没有改 `D:\tools\test\` 下任何文件（含已部署 `bakery.json` 与 `lma_dir` 页）、没开 Unity、没 commit。
- 新建文件只在 `D:\Desktop\ExAstris\tmp\audit\carve_rect\`：
  `probe_ftls.py`（逐字段探测）、`dump_ftls.py`（全量导出 + 字节闭合校验）、`analyze_rects.py`（两套 rect 的内容统计）、`page_map.py`（页占用 ASCII 图）、`list_meshes.py` / `read_mesh_uv1.py`（mesh uv1 读取）、`mesh_iou.py` / `iou_diag.py`（UV2 交叉验证）、`gen_fix.py`（C# 约定反推 + 修正 JSON + 叠图）。
  数据产物：`rect_fill_stats.json`、`uv2_iou.json`、`mesh_uv1.json`、`rect_crops.png`、`overlay_LMA1.png`、`overlay_LMA2.png`、`bakery_carve_corrected_xywh.json`、`bakery_carve_corrected_whxy.json`。
- 关键参数：组件 `ftLightmapsStorage` pathID `-6873494555455082125`，size 3084；页 1024²，非零阈值 4/255；rect 像素 = `v*1024`。

**证据**

### 1. 已部署 rect 用的图集家族 = env（不是 cg_env）【实测】

- 63 条 `atlas` 全是 `Map_Carve_StandardScene_Env_LMA0..5_final`，63/63 命中 `D:\tools\test\lma_dir\` 里同名 PNG（`Env_LMA*_final.png`；另有 `_dir` 与 `CgEnv_*` 共 24 张，未被引用）。
- 每页条数：LMA0=1、LMA1=13、LMA2=16、LMA3=16、LMA4=16、LMA5=1（63）。
- 组件 `maps`（@32，6 个 PPtr）指向的就是这 6 张 final；`dirMaps`（@112，6 个）指向 6 张 dir。两者与 `atlasSets` 元数据里的 final offset 36 / dir offset 116 一致。

### 2. 决定性证据：组件字节布局，两套实现差一个 count 整数【实测 + 可复算】

`assets/res/maps/carve/sublevels/map_carve_standardscene_env.prefab.ab` → class 114 `ftLightmapsStorage`，3084 B。原样字节（`raw[...]`）：

| off | 字节/长度 | 内容 | 实读值 |
|---|---|---|---|
| 0 | 12 | PPtr\<GameObject\> | — |
| 12 | 4 | `m_Enabled` | 1 |
| 16 | 12 | PPtr\<MonoScript\> | — |
| 28 | 4 | `m_Name` 长度 | 0（后面无字节） |
| 32 | 4 | `maps` count | **6** |
| 36 | 96 | `maps` 6×PPtr | final 页 |
| 108 | 4 | `masks` count | 0 |
| 112 | 4 | `dirMaps` count | **6** |
| 116 | 96 | `dirMaps` 6×PPtr | dir 页 |
| 188/192/196 | 4×3 | `rnmMaps0/1/2` count | 0 |
| 200 | 4 | `mapsMode` count | 0 |
| 204 | 4 | `bakedRenderers` count | **63** |
| 208 | 756 | `bakedRenderers` 63×PPtr | — |
| 964 | 4 | `bakedIDs` count | **63** |
| 968 | 252 | `bakedIDs` 63×i32 | — |
| **1220** | **4** | **`bakedScaleOffset` count** | **63** |
| **1224** | **1008** | **`bakedScaleOffset` 63×(Vector4=w,h,x,y)，步长 16** | rect 数组 |
| 2232 | 4 | `bakedVertexColorMesh` count | 63 |
| 2236 | 756 | 63×PPtr（全 null） | — |
| 2992 | 4 | `nonBakedRenderers` count | 0 |
| 2996 | 4 | `bakedLights` count | 0 |
| 3000 | 4 | `bakedLightChannels` count | 0 |
| 3004 | 4 | `bakedRenderersTerrain` count | 0 |
| 3008 | 4 | `bakedIDsTerrain` count | 0 |
| 3012 | 4 | `bakedScaleOffsetTerrain` count | 0 |
| 3016 | 4 | `bakedLightProbesPaths` count | 0 |
| 3020 | 4 | `bakedObbs` count | 0 |
| 3024 | 4 | `assetList` count | 0 |
| 3028 | 4 | `uvOverlapAssetList` count | 0 |
| 3032 | 4 | `idremap` count | **6** |
| 3036 | 24 | `idremap` int[6] | **[0,12,13,14,15,16]** |
| 3060 | 1(+3) | `usesRealtimeGI` bool | 0 |
| 3064 | 12 | `emptyDirectionTex` PPtr | fileID 6 |
| 3076 | 4 | `anyVolumes` bool | 0 |
| 3080 | 4 | `compressedVolumes` bool | 0 |
| 3084 | | **块尾，恰好闭合** | |

字段顺序来自 IL2CPP 类定义 `out/il2cpp/assemblies/BakeryRuntimeAssembly.dll.cs:693-747`（`List<Texture2D> maps … masks … dirMaps … rnmMaps0/1/2 … List<int> mapsMode … List<Renderer> bakedRenderers … List<int> bakedIDs … List<Vector4> bakedScaleOffset …`），且逐字节闭合到 3084，两条独立路径互相印证。

**错位链条（实读）**：`raw[1216:1240] = 05 00 00 00 | 3f 00 00 00 | 00 00 7a 3e | 00 00 7a 3e | 00 c0 00 3f | 00 00 40 3b`。`@1220` 的 `3f 00 00 00` = 63（count）。`work/bakery_dump_v2.py:196-197`：

```
idx   = ... post + 4 + 4*k ...
rects = [struct.unpack_from('<4f', raw, post + 4 + c*4 + 16*k) ...]
```

**少读了 `@1220` 这个 4 字节 count**，rect 从 1220 而不是 1224 开始 → `rect[0]` 读到 `3f 00 00 00`，按 float 解释 = 8.8e-44 ≈ 0.0，正是已部署 `item[0].rect = [0.0, 0.244141, 0.244141, 0.50293]`。新实现（`tmp/audit/cov3/cov3_lib.py:132-158` `_valid_rect_triple`）要求 `rect_count == c` 且 rect 在 `p+4+4c` 之后，起点正确。

**逐条关系（63/63 实测）**：`old[i] = [new[i-1][3], new[i][0], new[i][1], new[i][2]]`，且 `old[0][0] = 63-as-float`。样例：
- item0：old `[0.0, 0.244141, 0.244141, 0.50293]` → new `[0.244141, 0.244141, 0.50293, 0.00293]`
- item1：old `[0.00293, 0.244141, 0.244141, 0.75293]` ← old[0]=new[0][3]
- 上一轮 cov3 说的“旧 rect 全 = `[0.0]+新 rect[:3]`”只在 i=0 成立；一般式是“旧[0]=**上一条**的 y”。用户实测的 `新[3]−0.25` 也是同一现象（上一条 y 恰好比本条 y 小 250px）。

**为什么 v2 的校验没拦住**：v2 的合法性检查是“4 个 float 都在 [-0.001,1.001] 且 w>0,h>0”（`work/bakery_dump_v2.py:18-19`）。错位后每个分量仍是同一个 float 数组里的真实值，数值域天然合法，只是含义整体平移 —— 校验必过。

**rect 语义（实测）**：组件里就是 **`(w,h,x,y)` = `(scaleX, scaleY, offsetX, offsetY)`**，因为 63 条恰好拼成 4×4 atlas 网格：小岛 `w=h=250/1024`，偏移 `x,y ∈ {3,259,515,771}/1024`（步长 256，缝 6px）；LMA0 单条 1018×1018@(3,3)，LMA5 1000×1000@(12,12)，LMA1 一条 506×506@(3,3) 占 2×2 格 + 12 个小岛。所有值都是 k/1024。按旧值读成 `(x,y,w,h)` 会出现 1018×3 的“3 像素高整页条”这类不可能矩形。

### 3. 图集内容裁决【实测】

页 1024²，PNG 行 0 = v=0（由 LMA1 的 506×506@(3,3) 精确对上左上那个大圆岛证明，已实测）。对每条 rect 取矩形，统计：fill=非零占比；ring=矩形外 4px 环带非零占比；purity=矩形内落在“其他条目真实 rect”里的比例。

| 指标 | 旧值解释 | 新值解释 |
|---|---|---|
| fill 均值 (min / p50) | 0.9055（0.441 / 0.958） | 0.8721（0.4595 / 0.9577） |
| fill<0.50 条数 | 2 | 9 |
| ring 均值 (p50 / p90 / max) | **0.2091**（0.0455 / 0.7341 / 0.7357） | **0.0508**（0.0541 / 0.0606 / 0.0611） |
| 自身/他人/边界 纯度 | 0.0464 / 0.9530 / 0.0006 | 1.0000 / 0 / 0 |
| mean 灰度（采样区） | 114.43 | 111.29 |

- **fill 不能单独判定**：两套都落在有内容的区域（旧值那条“竖带”仍然在页内），而新值岛内本来就有真实的 uv 空隙（黑），所以新值 fill 反而略低。这条要明说，不能拿 fill 当主证据。
- **真正分开的是几何**：旧矩形的 4px 外圈 20.9% 有内容（p90 0.73，说明它是横穿内容块），新矩形外圈只有 5.1%（=6px 缝被 ASTC 6×6 块轻微渗色的正常值）；纯度上旧矩形 95.3% 的时间落在**别人**的岛上。
- 逐页 fill（新）：LMA0 1.000（1 条）、LMA1 0.775（0.476..0.965）、LMA2 0.813、LMA3 0.933、LMA4 0.933、LMA5 1.000。
- 叠图肉眼可判：`overlay_LMA1.png` / `overlay_LMA2.png` 里红框（新）正好框住岛，绿框（旧）整体错开一格、横穿两个岛的内容。`rect_crops.png` 是 3 条样例的旧/新切片对照。

### 4. 网格 UV2 交叉验证【实测，部分条目无法验证】

- mesh 二进制 `D:\tools\test\map_carve_standardscene\meshes\*.bin` 是 `EXMS` 格式（magic 0x45584D53，文件里字节写作 `53 4d 58 45`）：`<IIIi magic, vcount, icount, flags>` + pos f32x3 + norm f32x3 + uv0 f32x2 + **uv1 f32x2（Unity channel 5 = shader 的 uv2 / Bakery lightmap UV）** + index u32。63 个 renderer 只用到 **12 个 mesh**（`nodes.json` 能 63/63 join 上）：Mountain_10×23、PT_Rock_01×20、PT_Rock_02×11，其余 8 个各 1。
- 直接法（rect 与“某 island 的 uv2 bbox 吻合”）**不成立**：uv1 是 mesh 自己的规范展开，多数 bbox ≈ [0,1]（Terrain 1.000、PT_001 0.996、PT_002 0.996、PT_007 0.995、PT_02 0.989、PT_Rock_01 0.994、Carved_Land_01 0.997、Carved_Land_02 0.994），与 rect 的 250px 尺寸没有一一对应；且 63 个 renderer 共用 12 份 uv2，uv2 本身无法区分同 mesh 的不同实例。所以改用**形状匹配**：把 uv1 三角形栅格化进 rect 选中的像素框，与页非黑 mask 求 IoU。
- 结果（`uv2_iou.json`）：
  - uv1 可信子集 8 mesh / **27 条**：**旧 0.7623（min 0.281，仅 12/27 ≥0.80）；新 0.8591（min 0.8235，27/27 ≥0.80）**。
  - 全 63：旧 0.5501（≥0.80 有 17 条），新 0.5719（≥0.80 有 27 条）。
  - **36 条无法用 UV2 判**：Mountain_10（23 条，两套都 ≈0.32；其 uv1 bbox 到 [-0.55,1.40]，超出 [0,1]）、PT_Rock_02（11 条，≈0.40；uv1 只占 v∈[0,0.68]）、Land_01（1 条，0.35；uv1 是 [0.24,0.75] 的子框）、Land_03（1 条，0.71）。这 4 个 mesh 的**出货网格 uv1 与烘焙时的 UV 不是一套**（u/v 翻转测试也不能改善，`iou_diag.py`）。这是“读不出/对不上”，不是新值的反证。

### 5. C# 约定反推【实测 + 计算】

`BuildMapScene2.cs:250-279`：`rv=(r0,r1,r2,r3)`，`EXA_LMRECTORDER=1`（默认）→ `rv=(r2,r3,r0,r1)`；shader `_LMRect=(sx,sy,ox,oy)`，`ExAstrisBakeryLit.shader:441 uvLM = lmr.zw + uv2*lmr.xy`，退化判据 `min(_LMRect.x,_LMRect.y)<0.008`（:580 和 :908）。

| 输入 | ord | 退化(min(scale)<0.008) | scale≤0 | offset/offset+scale 越界 |
|---|---|---|---|---|
| 已部署 rect（错位值） | 1（当前默认） | **16** | 0 | **2** |
| 已部署 rect | 0 | 17 | 1 | 2 |
| v3 原始 `(w,h,x,y)` | 1 | **27** | 0 | 0 |
| v3 原始 `(w,h,x,y)` | **0** | **0** | 0 | 0 |
| 修正 `(x,y,w,h)` | **1** | **0** | 0 | 0 |

- 正确的两种等价写法：**JSON 存 `(w,h,x,y)` + `EXA_LMRECTORDER=0`**，或 **JSON 存 `(x,y,w,h)` + 默认 `=1`**（脚本验证两者逐位相同）。
- 已部署那份在 ord=1 下：scale=(hₜᵣᵤₑ, xₜᵣᵤₑ)，offset=(y_prev, wₜᵣᵤₑ)。也就是把“列号”当成了 scale.y、把“上一条的 y”当成了 offset.x —— 实际采样区是一条 **250px 宽 × (x 像素) 高、从 v=0.244 开始的竖带**，即整张页转置着取。它能通过 A/B 是因为：① 16 条退化项走 shader:594 的半球光分支（`rectDegenerate` 直接不用 lightmap），看起来“正常”；② 剩下 47 条采到的仍是同一张页里的灰色烘焙数据，整体亮度统计接近（采样区均值 114.43 vs 111.29），肉眼低频差异被当成色调差。
- 但逐条亮度差并不小（`rect_fill_stats.json`）：|旧均值−新均值| 中位 **12.7** 灰度级、p90 **59.4**、max 116.8；相对差 >10% 有 35 条、>25% 有 16 条、>50% 有 11 条。所以“实拍看着对”只能说明没有灾难性错误，不能证明 rect 对。
- “carve 旧版 27 条退化”没有复现：已部署 `rect[3]<0.008` 是 **16** 条，`min(rect[2],rect[3])<0.008` 也是 16；27 恰好是 **v3 原始值 + ord=1** 的退化数（scale=(x,y)，x 或 y=3/1024）。
- **terrain 那条不走 rect**：`BuildMapScene2.cs:265-278` 默认 `EXA_TERRAINRECT=1` → 名字含 `Terrain` 的 renderer 直接 `rv=(1,1,0,0)`；且默认 `EXA_TERRAINLM=2` 用拟合仿射重投影。carve 只有 1 条是 terrain（LMA0，`MS_CarveStela_Terrain`）——所以 63 条里实际读 JSON rect 的是 62 条。那段注释说“terrain rect 内部不一致（h~0.003）”本身就是 4 字节错位的症状（部署值 `[0.00293,0.994141,0.994141,0.00293]` 按 (x,y,w,h) 读就是 1018×3 的细条）；正确值 `(w,h,x,y)=(0.994141,0.994141,0.00293,0.00293)` 即 1018×1018@(3,3)，x+w=0.997≤1。
- 旧值 ord=1 越界的 2 条：item#59（LMA1，`MS_PT_02`，真正的 506×506@(3,3) 灯罩岛）和 item#62（LMA5，`MS_Carved_Land_001_02`，真正的 1000×1000@(12,12) 大陆地块）——两条都是“大岛被读成了细长条”，`offset+scale` 直接冲出页面。

### 6. 修正产物【实测】

`D:\Desktop\ExAstris\tmp\audit\carve_rect\`：

- `bakery_carve_corrected_xywh.json` —— **推荐**。63 条，字段结构与已部署一致（`generatedBy/block/bundle/mrTotal/rected/atlasSets/items`），`rect=(x,y,w,h)`，默认 `EXA_LMRECTORDER=1` 直接就是正确 `_LMRect`，不用改 C#。GO 顺序与已部署逐条一致（已实测 same order）。0 条越界、0 条退化。
- `bakery_carve_corrected_whxy.json` —— `rect=(w,h,x,y)` 原始组件序（= v3 值），只能配 `EXA_LMRECTORDER=0`。
- 两份都只是把 v3 的 4 个分量换序，没有自创数值；值保留 6 位小数（1e-6×1024 = 0.001 px）。

**结论**

1. **v3（`tmp/audit/cov3/bakery_carve.json`）是对的**，已部署 `D:\tools\test\map_carve_standardscene\bakery.json` 的 rect 是错的（整体早读 4 字节）。判定依据按强度排序：① 组件字节闭合 + `@1220` count 被跳过，错位链条能逐位复算（决定性）；② 63 条恰好拼成 4×4 atlas 网格、k/1024，旧值读法给出 3px 高的“整页条”这种不可能矩形；③ 矩形外圈内容 20.9% vs 5.1%、纯度 4.6% vs 100%；④ uv1 可信的 27 条 UV2 形状匹配 27/27 vs 12/27。
2. **要替换**。已部署那份不是“另一种合法解释”，是同一个数组平移 4 字节，不能保留。
3. **替换后必须重新验证**：
   - `EXA_BAKERY=1` 重跑，确认日志 `[RT2] lightmaps entries=63`，且重导出的 `bakery.json` 与修正文件逐条一致（用修好的 v2 解析器或直接比 rect）。
   - 实拍 A/B（同机位同曝光）：这次重点不是整体亮度，而是**岛边界**——看有没有跨 rect 的接缝/斑块、物体与邻接面的亮度是否连续；`EXA_LMRECTORDER=3` 的对照图 `tmp/sublevel/crop_order1_vs_3.png` 可以留着说明“order 错会怎样”，但正确配置下 order 1 不应再出现那种斑块。
   - 16 条原先在 ord=1 下退化的条目（14 条 250×250、1 条 506×506、1 条 1018×1018）亮度会明显变化，重点看这 16 条是不是从“半球光兜底”变回“真实烘焙”。
   - 因为 `EXA_LMRECTORDER` 的语义被证实和注释相反，建议同时把 `BuildMapScene2.cs` 的注释改掉（本轮不动代码），否则下一个人还会踩。

**给别人留的坑**

- **`EXA_LMRECTORDER` 的方向是反的**：JSON 里如果是组件原始 `(w,h,x,y)`，要用 **0**；注释里写的“rect 是 (x,y,w,h)”是错的。谁改 C# 前先看第 5 节表。
- 那 16 条退化项的“正常外观”是 shader 的半球光兜底，不是 rect 对；A/B 时不要拿它们当“没问题”的证据。
- 图集家族必须 env（`Env_LMA*_final`）；`cg_env` 是另一套（共同 GO=0），别混。
- 12 个 mesh 里 Mountain_10 / PT_Rock_02 / Land_01 / Land_03 的**出货 uv1 和烘焙 UV 对不上**，以后想用 uv2 验证 rect 只能信另外 8 个。
- `ftLightmapsStorage` 与 hall/town/ruin 的 `HLODVolumeManager` 是两套布局；但本例的 4 字节错位与“两套布局”无关，纯粹是 v2 解析器少读一个 count。
- v2 的合法性检查（float∈[-0.001,1.001]、w,h>0）对“整段平移”完全无效，以后加校验必须校验 `count` 和 `x+w<=1.001`。

**下一步**

把 `bakery_carve_corrected_xywh.json` 拷成构建输入（或让上传管线用修好的解析器重导），重跑 `EXA_BAKERY=1` + 实拍 A/B，重点盯 16 条原退化项与岛边界接缝。
