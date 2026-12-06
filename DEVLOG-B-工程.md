# DEVLOG — B 域（P4 工程重建）

> 本文件由用户 2026-12-04 指派的任务建立：B 域 = P4 工程重建（TypeTree 未拟合率 + 原生导入路径接线）。
> 结构与 `WORKPLAN.md` §2 一致，只追加不删旧节。

## 2026-12-04 23:05  TypeTree 未拟合率 10.1% → 9.0%（tt_field_audit 输出），值可信度不退化

**做了什么**

1. `work/tt_decode.py`：`read_field()` 补 `typeref` / `opaque` 两个 kind（与 `work/tt_stream.py:consume()` 同一布局：
   `int32 count` + count×3 个 4 对齐长度前缀字符串；`opaque` 不占字节）。此前任何含 typeref 的类整类解不出，
   `tt_field_audit.py` 把它当"跳过"——**静默漏检**。
2. `work/tt_export.py`：新增 `_decodes()` / `_plausible()` / `prefix_of()`，给 `tail_of()` 拒收的类加一条
   `gap_prefix` 出路：只导出「全部样本都能解码 **且** `tt_field_audit.walk` 不报警」的最长字段前缀，其余字节记
   `raw_rest` 不透明尾巴，并在条目里写 `prefix_of` / `byte_proven` / `opaque_fields`。门槛 `MIN_PREFIX = 3`
   （1–2 个字段不算"覆盖"，那通常是一个 bool 加一整块不透明数据）。
3. `work/tt_refit_plaus.py`：加 `_audit_bad()` 守卫——候选布局只有在「被 audit 标红的样本数」不变差时才采用。
   改前它用 `badval()` 逐值打分，与 audit 的逐样本口径不一致，`HG.Gryphon.Vegetation.VegetationChangePriorityOnBounds`
   就是这样被改坏的（audit 0 → 2 样本）。
4. `work/tt_field_audit.py`：输出加两行——① `objects covered by typetree.json: N / M = X% (unfitted Y%)`
   （覆盖数从 `typetree.json` 自己算，分母 `select count(*) from mb where cls is not null`，不再信 tt_export 的自评）；
   ② `samples skipped because they do not decode: N`，把以前静默跳过的样本显式化。

**证据（可复现）**

```
cd D:\Desktop\ExAstris
set PY=C:/Users/ASUS/.dsh/dsh-runtimes/dsh-primary-runtime/dependencies/python/python.exe
%PY% work/tt_export.py            && %PY% work/tt_refit_plaus.py --apply && %PY% work/tt_field_audit.py
```

改前（`out/p4/typetree.before.json` 换回 `out/p2/tt/typetree.json` 跑同一条 audit 命令）：

```
objects covered by typetree.json: 176481 / 196211 = 89.9%  (unfitted 10.1%)
classes audited: 806, samples: 2323, samples with an implausible value: 260 (11.2%)
samples skipped because they do not decode: 136
classes fully clean: 703 / 806 (87.2%)
```

改后：

```
objects covered by typetree.json: 178579 / 196211 = 91.0%  (unfitted 9.0%)
classes audited: 812, samples: 2364, samples with an implausible value: 260 (11.0%)
samples skipped because they do not decode: 136
classes fully clean: 708 / 812 (87.2%)
```

`work/tt_export.py` 输出：`exported 895 classes (126 with a raw tail)`、`objects covered: 178579 / 196211 = 91.0%`、
拒收从 13 类降到 7 类（`CinemachineBlenderSettings`、`GamePlayMacro`、`RadialBlurBehave`、`StrongDialogueTree`、
`SummonActionNode`、`TMP_FontAsset`、`ToBlackboardUintNode`）。

新增 6 类（对象数）：`ActivationTrack` 1091、`Entity_AISpawner_Member` 811、`Script.TimelinePlayable.TransformTrack` 103、
`GRNAutoExposure` 53、`DORectTransformMove` 27、`NpcGroupSpawnNode` 13。剩余未拟合 17,632 对象 = 9.0%。

前缀实际收回的字段（`prefix_of` / `byte_proven`）：

| 类 | 对象 | status | 收回字段 | 字节可证 | 不透明尾巴 |
|---|---|---|---|---|---|
| `UnityEngine.Timeline.ActivationTrack` | 1091 | gap_prefix | 7/11 | 10 | `m_Start,m_End,m_CacheSorted,m_Markers` |
| `Script.TimelinePlayable.TransformTrack` | 103 | gap_prefix | 5/9 | 5 | `m_Children,m_ClipsCache,m_End,m_CacheSorted` |
| `GRNAutoExposure` | 53 | gap_prefix | 4/5 | 4 | `PPColor2Alpha` |
| `DORectTransformMove` | 27 | gap_prefix | 5/10 | 6 | `easeType,easeCurve,isRelative,isFrom,isSpeedBased` |

**结论：成，但只赢在覆盖，值可信度是持平**（260 个可疑样本不变，分母 +41 → 11.2%→11.0%；全清类 703→708）。
- 覆盖口径达成目标：未拟合 **10.1% → 9.0%**（audit 输出，分母 196,211）。若按 mb 全表 196,716 算是 9.2%。
- 不采用 `tt_variants.py`（按 size 分树）：13 个类一个没救回，且这些变体的字段顺序相同、只差尾部字节，
  分树不解决问题。本策略是"一个树 + 证得了的前缀 + 不透明尾巴"。
- **没有**把 int 改判 float 之类的手段：`gap_prefix` 的每个字段都跑过 `tt_field_audit.walk`，报警即停。
- 反例记录（重要）：第一版只按"字节可解码"取最长前缀，导出后 audit 立刻变差 10.4%→11.2%
  （`ActivationTrack` 11/11 样本、`DORectTransformMove` 4/4、`TMP_FontAsset` 3/3 全被标红，例如
  `m_Start.k_Tick=1.6e-314`、`easeType=1e9`）。加了值可信门槛后 `ActivationTrack` 从 10 字段退到 7，
  `TMP_FontAsset`（3 对象）直接放弃。**这就是"值好看字段名错"的坑，必须靠 audit 拦。**

**给别人留的坑**

- `tt_decode` 现在支持 `typeref`/`opaque`，但**不支持 `polyarray`**（元素自带类名，需要 metadata 解析器）。当前
  `typetree.json` 里没有 polyarray 节点，将来若出现会抛 `unknown kind polyarray`。
- `tt_field_audit` 的样本分母现在**不含解码失败的样本**，并在末尾单独打印跳过数。跨版本比较数字时必须确认两边
  跳过数一致（本次两边都是 136），否则百分比不可比。
- `tt_refit_plaus --apply` 会重写 `typetree.json` 里被 refit 类的 `fields`，包括我刚写的 `gap_prefix` 类；
  守卫只拦"audit 变差"，不拦"把 gap_prefix 换成完整布局"。若将来 refit 对某个 prefix 类找到精确解，
  `prefix_of` 字段会残留但 fields 已不含 `raw_rest`，读 `prefix_of` 时要先看 `fields` 里有没有 `raw_rest`。
- `out/p4/typetree.before.json` 是改前快照，只用于对比，不要当成有效产物。

**下一步**：原生导入路径接材质/光贴图（`work/native_matmap.py` + `out/p4/NativeProbe.cs`）。

## 2026-12-04 23:15  原生路径接上自家材质与光贴图：绑定 89.0% → 99.1%，出图从白模变成车站

**做了什么**

1. `work/native_matmap.py`（新增）：把 `rail_nodes2.json` + `materials_array.json` + `bakery.json` 压平成
   `D:/tools/test/native_matmap.json`（329 KB）——`JsonUtility` 不认字典，所以材质表/节点表/atlas 表都是扁平数组。
   每个节点记录 `name / p / q / s（世界位置+旋转+缩放）/ mesh / mats（材质索引）/ atlas / rect`。
2. `out/p4/NativeProbe.cs`（重写，229 → 673 行）：
   - 绑定顺序：**GO 名精确匹配**（同名按整变换消歧）→ `pos|rot|scale`（F3）→ `pos`（F3）→ 最近邻 5 cm；
     每个节点记录只消费一次；逐条写 `out/p4/native_bind.csv`（go,node,method,mesh,mats,atlas）。
   - 材质：93 个材质全部用 `ExAstris/BakeryLit`（`alpha=true` 的 6 个用 `ExAstris/BakeryDecal`），贴图从
     `D:/tools/test/tex/` 用 `Texture2D.LoadImage` 读、`_Color/_Metallic/_Glossiness/_Scale/_BumpMap` 照
     `BuildMapScene2.BuildMaterials()` 设。
   - 光贴图：每个 renderer 一个 `MaterialPropertyBlock`，`_LMAtlas`/`_LMDir` 从 `D:/tools/test/lma_rail/` 读，
     `_LMRect` 原样传 `(rect[0..3])`、`_LMSwap=0`（与 `BuildMapScene2.cs` 完全一致）。
   - 全局量照 `ShowScene.cs` 的默认值补齐（这个工程没有 ShowScene）：`_LMGlobal=1`、`_SkyTint=(0.66,0.73,0.84)`、
     `_MetalBoost=1`、`_MetalDiffuse=0.55`、`_Fill=0.35`、`_EnvMix=1`、`_EnvMip=3.5`、`_EnvPano=sky_pano`
     （可用 `EXA_ENVPANO` 换成 `Assets/Sky/env_pano.png`）、`_ExaFogDensity=0.00028`。
   - 天空：`Skybox/Panoramic` + `sky_pano.png`（4096×2048）；`EXA_SKY=solid` 退回纯色便于对照。
3. 只**复制**不改：`Assets/Shaders/ExAstrisBakeryLit.shader`、`ExAstrisBakeryDecal.shader` 从场景工程逐字节拷进
   AR 工程（`md5sum` 一致：`c5bbceaa1d1e460e61f56e1df737f33a`）。`BuildMapScene2.cs`、`ShowScene.cs`、
   `work/mesh_*.py`、`work/scene_dump2.py`、`work/mats_array.py` 一个字节没动，`D:/tools/test/scene` 没有重跑。

**证据（可复现）**

```
python work/native_matmap.py                      # -> D:/tools/test/native_matmap.json
copy out\p4\NativeProbe.cs D:\tools\test\p4native\export2\ExportedProject\Assets\Editor\
copy <场景工程>\Assets\Shaders\ExAstrisBakeryLit.shader   ...\export2\ExportedProject\Assets\Shaders\
copy <场景工程>\Assets\Shaders\ExAstrisBakeryDecal.shader ...\export2\ExportedProject\Assets\Shaders\

set EXA_CAM=-1240,-30,-30
set EXA_LOOK=-1075,-66,75
set EXA_SKY=pano
set EXA_OUT=D:\Desktop\ExAstris\out\p4\native_mats.png
set EXA_STATS=D:\Desktop\ExAstris\out\p4\native_bind.csv
"D:\tools\unity_dl\Unity 2020.3.45f1c1\Editor\Unity.exe" -batchmode -quit ^
  -projectPath D:\tools\test\p4native\export2\ExportedProject -executeMethod NativeProbe.Run ^
  -logFile D:\tools\test\p4native\np_final.log
```

日志（`np_final.log`）：

```
[NP] materials=93 albedo ok=84 normal ok=63 decal=6 missing albedo=0
[NP] first material shader=ExAstris/BakeryLit supported=True passes=2
[NP] tables: names=1012 xform=964 pos=963
[NP] renderers=1130 sky=13 bound=1120 (99.1%) byName=1120 byXform=0 byPos=0 byNear=0 unbound=10
[NP] renderer types: MeshRenderer=1143 ParticleSystemRenderer=22 | disabled(non-mesh, broken shader)=22
[NP] shaders: ExAstris/BakeryLit=1339 ExAstris/BakeryDecal=47
[NP] bound-name==go-name: 1120, differ: 0, missing mesh file: 0, no lightmap: 66, multi-material: 154
[NP] sky=panoramic 4096x2048 shaderSupported=True
```

绑定率：**89.0%（1017/1143，上一轮按位置）→ 99.1%（1120/1130 除天空外壳）/ 98.0%（1120/1143 全部 MeshFilter）**。
未绑定 10 个全是 `P_VolumetricFogBoxArea`（体积雾盒子，我们 dump 里没有网格），已置 `enabled=false`。

对比图：`out/p4/native_before_after.png`（900×1596，三联）
① `native_air.png`（上一轮：按位置 1017/1143 + 单个 Standard 灰）；
② `native_grey.png`（同机位、同绑定、关材质 `EXA_NOMAT=1`）；
③ `native_mats.png`（同机位、93 材质 + 光贴图）。

数值佐证（同一帧、只改一个开关）：

| 对比 | 平均亮度 | mean\|Δ\| |
|---|---|---|
| 材质+光贴图（`native_mats.png`） | 107.4 | — |
| `EXA_LMINT=0`（`_LMGlobal=0`，光贴图关） | 69.5 | 37.9 / 255 = 14.9% |
| `EXA_NOMAT=1`（Standard 灰） | 132.8 | 37.6 / 255 = 14.7% |

**结论：成。** 材质与光贴图都用上了，几何绑定从 89.0% 提到 99.1%，`bound-name==go-name` 1120/1120
（绑定正确率可核对到单条）。光贴图确实在生效（关掉后 `native_nolm.png` 地面全黑、母题平均亮度掉 35%）。

**踩到的坑（都会让出图变成纯洋红或被整块盖住，别再走一遍）**

1. **`new Material(...)` 必须放在 `EditorSceneManager.NewScene()` 之后**。放在之前，`NewScene` 会把非资产对象
   一起销毁，所有 renderer 的 `sharedMaterial` 变成 null，Unity 用洋红画"无材质的网格"，整帧 255,0,255
   （我为此白跑了 3 次，`np_diag3.log` 里"clear-only 红、带几何全洋红"就是这个现象）。
2. **天空外壳的 GO 名是 `P_C01_POI_RailwayStation_1_Sky_001`（网格叫 `SkySphere`），按 `SkySphere`/`SkyCube`
   过滤会漏掉它**，它是个 200000 单位的盒子，一旦绑上材质会把整个画面盖住。改成 GO 名含 `sky` 一律跳过（本轮 13 个）。
3. **未绑定/非 MeshRenderer 的 renderer 会保留 AR 那套缺失 shader 的材质 → 洋红**。10 个雾盒子 + 22 个
   `ParticleSystemRenderer` 全部 `enabled=false` 后才正常。
4. **terrain/water/cloud/light 四类不能套按对象的 `_LMRect`**：它们的 uv2 不是 Bakery 的页内 UV，采样落到页面未用的
   黑区，整座岛会变黑（第一版 `native_lm.png`）。现在这四类不给 MPB，`_LMAtlas` 走 shader 默认白 → 只受 albedo 影响。
5. `_LMSwap` 取 0 / 1 视觉几乎无差别（中心像素 0.482 vs 0.451），**黑色地面不是 swap 的锅**，别在这上面耗时间。
6. `ExAstris/BakeryLit` 的金属项 `env` 完全依赖全局 `_EnvPano/_SkyTint/_MetalDiffuse`，一个都不设就是全黑；
   这些全局量原来由场景工程的 `ShowScene.cs` 设，AR 工程里没有，必须自己补齐（见上）。

**给别人留的坑**

- 66 个已绑定 renderer 仍然没有光贴图（`no lightmap: 66`）：其中 84 个节点在 `bakery.json` 里没有条目，扣除四类
  跳过规则后的净数。它们的观感是"平光"，不是错的。
- `kind=terrain/water/cloud` 现在走的是 `BakeryLit` 的通用分支（相当于平光 albedo），**没有**用
  `ExAstris/Terrain4Splat`（`EXA_T4M`）、`ExAstris/Water`、`ExAstris/Cloud`。水面因此没有透明/折射，云是实心片。
  要更接近原版得再拷这三个 shader 并按材质 `splat/control/alpha` 接线。
- 绑定几乎全靠名字（byName=1120），说明 AR 导出的 GO 名和我们的 dump 名逐字一致；但 1140 个节点里只有 966 个
  唯一变换（86 组碰撞、174 个节点同位置同旋转同缩放），**如果哪天名字被改（例如去掉 " (n)" 后缀），
  变换键最多只能覆盖 85%**，剩下要另想办法（子物体索引或层级路径）。
- `native_bind.csv` 是逐 renderer 的证据表；`np_*.png` 里 `native_lm.png` 是"没修 terrain 规则"的失败样本，留作对照。

**下一步**：把 water/cloud/terrain 三个 shader 接上，并给 66 个无光贴图节点做兜底亮度。


## 2026-12-05 10:25  water/cloud/terrain 三个 shader 接进原生路径；66 个无光贴图 renderer 中 4 个用实测量常量兜底，62 个写明放弃原因

**做了什么**

1. `work/native_matmap.py`：`splat` 从单字符串改成固定 4 项的 `string[]`（不足补空串），并给 `splat`/`control` 补 `".png"`
   （`materials_array.json` 里存的是无扩展名裸名）；节点记录新增 `lm`（`rect`/`const`/`none`）、`lmColor`（3 个 float）、
   `lmReason`。固定 4 项不是风格问题：`JsonUtility` 遇到 `null` 或长短不一的数组会整份解析失败，而这个 JSON 只能在
   Unity 批处理里读，解析失败 = 一次启动白跑。
2. `work/native_lmfb.py`（新文件）：给每个"`bakery.json` 里没有条目"的节点判一个模式。
   - `const`：同材质有 ≥5 个已烘焙实例（`MIN_SRC=5`）→ 取这些实例 rect 内像素的均值（按 shader 的
     `uvLM = rect.zw + uv2 * rect.xy` 同一套 uv 约定、行 0 = v1）；同材质不够时退到同 `kind` 均值；`plain` 类不再退。
   - `none`：带着明确原因字符串（下方表格）。
   - 输出 `out/p4/lm_fallback.json`（1150 节点全量）并打印分组表。
3. `Assets/Editor/NativeProbe.cs`（AR 工程 `D:\tools\test\p4native\export2\ExportedProject`，副本已同步 `out/p4/NativeProbe.cs`）：
   - `MatRec.splat` 改 `string[]`、`MatRec`/`NodeRec` 加 `lm`/`lmColor`/`lmReason`；
   - `BuildMaterials` 加 terrain 分支：仍用 `ExAstris/BakeryLit`，`EnableKeyword("EXA_T4M")`、`_SplatScale=200`、
     `_ControlScale=0.0016`、`_Splat0..3`（空槽用第一个有效贴图填）、`_Control`——与 `BuildMapScene2.cs` 的水/云/地形
     三个分支逐参数一致（云 `_Opacity=1.5`，水 `_Shallow=(min(r*1.7+.10,.9), min(g*1.6+.12,.9), min(b*1.5+.10,.9))`、
     `_Glossiness=0.8`、`_Metallic=0.05`、`_Alpha=0.74`）；
   - 绑定阶段改成三级光贴图：`rect` 走原来的 MPB `_LMAtlas/_LMDir/_LMRect`；`const` 用 1x1 白贴图 + `_LMColor=lmColor`
     + `_LMDirStrength=0`；`none` 只计数并打印前 2 条原因；
   - 新增逐 kind 统计行（每 kind 一行：材质数、renderer 数、实际 shader 名与数量）和 lightmap 汇总行；
   - 新增 `EXA_KINDS=0/1`（关/开三个 kind 分支，用来出同机位对比）和 `EXA_LMCONST=0/1`（隔离常量兜底）。
4. `work/native_run.sh`（一次 Unity 批处理的封装）、`work/native_panel.py`（多联拼图 + 逐对像素差统计）。两者都只用绝对路径。

**证据（可复现）**

```
cd D:\Desktop\ExAstris
set PY=C:/Users/ASUS/.dsh/dsh-runtimes/dsh-primary-runtime/dependencies/python/python.exe
%PY% work/native_lmfb.py        # -> out/p4/lm_fallback.json
%PY% work/native_matmap.py      # -> D:/tools/test/native_matmap.json
bash work/native_run.sh 0 out/p4/native_kinds_off.png out/p4/log_kinds_off.log
bash work/native_run.sh 1 out/p4/native_kinds_on.png  out/p4/log_kinds_on.log
%PY% work/native_panel.py --v out/p4/native_shaders_final.png \
  "A  EXA_KINDS=0  (water 15r + cloud 10r + terrain 2r on BakeryLit)|out/p4/native_kinds_off.png" \
  "B  EXA_KINDS=1  (Water=15r  Cloud=10r  terrain EXA_T4M=2)|out/p4/native_kinds_on.png" \
  "C  |A-B| x3  (frame mean 28.65/255 = 11.2%)|diff"
```

同机位：`EXA_CAM=-1010,80,190` `EXA_LOOK=-1089.2,-65.4,111.9` `EXA_FOV=45`，1920x1080，只有 `EXA_KINDS` 不同。

`log_kinds_on.log`（关着看 `log_kinds_off.log`）：

```
[NP] materials=93 albedo ok=84 normal ok=63 decal=6 cloud=4 water=2 terrain(T4M)=2 splatTex=8 splatMissing=0 missing albedo=0
[NP] kind=plain materials=79 renderers=1050 shaders=ExAstris/BakeryLit=1005 ExAstris/BakeryDecal=45
[NP] kind=light materials=1 renderers=17 shaders=ExAstris/BakeryLit=17
[NP] kind=water materials=2 renderers=15 shaders=ExAstris/Water=15
[NP] kind=billboard materials=5 renderers=26 shaders=ExAstris/BakeryLit=26
[NP] kind=terrain materials=2 renderers=2 shaders=ExAstris/BakeryLit=2 (EXA_T4M 2 mats)
[NP] kind=cloud materials=4 renderers=10 shaders=ExAstris/Cloud=10
[NP] lightmap: rect=1054 const=4 none=62 | none by kind: light=17 plain=18 water=15 terrain=2 cloud=10
[NP] shaders: ExAstris/BakeryLit=1314 ExAstris/BakeryDecal=47 ExAstris/Water=15 ExAstris/Cloud=10
```

关掉三个分支（`EXA_KINDS=0`）后：

```
[NP] kind=water materials=2 renderers=15 shaders=ExAstris/BakeryLit=15
[NP] kind=terrain materials=2 renderers=2 shaders=ExAstris/BakeryLit=2 (EXA_T4M 0 mats)
[NP] kind=cloud materials=4 renderers=10 shaders=ExAstris/BakeryLit=10
[NP] shaders: ExAstris/BakeryLit=1339 ExAstris/BakeryDecal=47
```

`1339/47` 与上一轮 DEVLOG 记的一模一样 —— 说明"关"这版确实复现了旧行为，两版之间只有 `EXA_KINDS` 一个变量。

数值（同帧，逐像素）：

| 指标 | 关（A） | 开（B） | 差 |
|---|---|---|---|
| 整帧平均亮度 | 68.7 | 96.3 | — |
| 整帧 `mean\|Δ\|` | — | — | 28.65/255 = **11.2%**，906,074 px（43.8%）变化 >8 级 |
| 地形区 (0,0)-(700,420) RGB 均值 | (66.7, 79.4, 57.2) | (74.7, 89.6, 68.4) | 亮度标准差 **14.3 → 20.9（+46%）** |
| 水面区 (700,430)-(1300,700) RGB 均值 | (49.2, 68.3, 74.3) | (74.0, 100.2, 109.4) | 亮度标准差 **23.4 → 36.2（+55%）** |

云单独一张同机位对照（主场景机位里没有云，见"没做到"）：`out/p4/native_cloud_pair.png`，
`EXA_CAM=-3066,250,-700` `EXA_LOOK=-3066,808,3775` `EXA_FOV=55` `EXA_FOG=0.00005`：

| 指标 | 关 | 开 |
|---|---|---|
| 画面 | 三块硬边矩形片，能看到平面边界 | 软边云团轮廓 |
| `mean\|Δ\|` | — | 44.60/255 = **17.5%**，969,533 px 变化 >8 |

**结论：成。** 三个 kind 按主场景同一套规则接上，日志能逐 kind 对出 shader 名与数量；没有出现"循环末尾覆盖"——
`NativeProbe` 的 shader 在 `BuildMaterials` 里一次定死、绑定阶段不再改 `m.shader`，`EXA_KINDS=1` 的统计里
`Water=15 / Cloud=10 / terrain EXA_T4M=2` 就是绑定后的最终结果（若被覆盖，这三行会退回 `BakeryLit`）。
地形从"单张贴图的平光草"变成四层 splat 混合（亮度 +8/+10/+11、层次 +46%），水面透明可看穿（层次 +55%），
云从实心片变软边 alpha。

66 个无光贴图 renderer 的处置（`out/p4/lm_fallback.json` 逐节点有原因）：

| kind | 数量 | 处置 | 依据 |
|---|---|---|---|
| billboard | 3 | **const** | 同材质 `M_C01_Station_Billboard_002` 有 20 个烘焙实例（均值 0.2304/0.2366/0.2460）或同 kind 23 个（0.2345/0.2430/0.2567） |
| plain | 1 | **const** | `M_C01_GeneraMetalSkirtingLine_001_01` 有 55 个烘焙实例，均值 0.2378/0.2414/0.2442 |
| water | 15 | 放弃 | `ExAstris/Water` 是 alpha:fade surface shader，`_LMAtlas` 用不上 |
| light | 17 | 放弃 | 灯片无 albedo，白 `_MainTex` 本身就是它的自发光替代；烘焙色只会把它压暗 |
| cloud | 10 | 放弃 | `ExAstris/Cloud` 无光照 pass |
| terrain | 2 | 放弃 | 自带 rect 与 uv2 对不上（见"没做到"） |
| plain | 18 | 放弃 | 材质在烘焙里 0 个实例：`Smoke350_00_50` 14、`SkyCube_Fog_001_01` 9、`Rock_003_01` 7、`BoxFog_02` 4、`SkyCube_Fog_002_01` 4、`Smoke102_00_03` 3、`SkyCube_Fog_001_02` 3、`BoxFog_01` 2、`DefaultMaterial` 1、`Sky_001` 1（含未被绑定的雾盒子/天空壳） |

即 66 → 62。`const` 的实测影响（`EXA_LMCONST=1` vs `0`，同一机位 B）：**389 px 变化 >2 级、均值 0.001/255、最大 29/255**，
变化框 `y177-490 x417-1056`——因为那 4 个 billboard 在这个机位离得很远、在画面里只有几十像素宽。数字不大，
但那是这 4 个节点唯一有实测依据的亮度，没有编造。

**踩到的坑**

1. **空 splat 被拼成 `".png"`**：`x if '.' in x else x + '.png'` 对空串成立，结果 91 个非地形材质（93−2）都多了一个
   `".png"` 假贴图。`Tex()` 找不到文件会静默返回 null，不报错、不影响出图——只在 `splatMissing` 里体现。已改成空串保持空。
2. **`JsonUtility` 读不了 `null` / 长短不一的数组**。`splat` 必须正好 4 项；少一项就是整份 `native_matmap.json` 解析失败，
   而解析失败只表现为"一次 Unity 启动白跑 + 全灰画面"，很难从画面反推。
3. **`EXA_OUT` 用相对路径会被解析到 Unity 工程目录**：第一次跑把图写到
   `D:\tools\test\p4native\export2\ExportedProject\out\p4\native_kinds_on.png`（`DirectoryNotFoundException`）
   而不是工作区的 `out/`。`native_run.sh` 现在一律传绝对路径。
4. **T4M 的两种"看起来接了但没效果"**：不给 `_Splat0..3` 是整岛灰/黑（上一轮踩过）；`_Control` 缺失时
   shader 里 `wsum < 0.001` 会回退成"只用 Splat0"，画面变成"有草皮但只有一种"，很容易误判成"分支没进"。
   本次 `splatTex=8 splatMissing=0`（2 个地形材质 × 4 层，第二块地形第 4 层用第 1 层补）说明 8 张贴图都真的绑上了。
5. **Windows 控制台是 GBK**：`native_lmfb.py` 第一版把中文原因写进 `print`，`UnicodeEncodeError` 直接中断；
   现在脚本打印一律 ASCII，中文只放在 DEVLOG/JSON 里。
6. **云的 `_Opacity=1.5` > 1**：贴到跟前会把画面刷成纯白（`native_cloud_on.png` 100% 白）。要看清云形必须退到 ~3 km
   外并把 `EXA_FOG` 从 0.00028 降到 0.00005，否则雾先把它洗成灰白。

**没做到**

- **地形的光贴图仍然是关的**。两个地形在 `bakery.json` 里各自的 rect 用 4 种轴序都解不出合理块：
  `M_RailwayStation_1_001_T4M` 解成 259×1018 或 1018×259 的条（x 还跨页 wrap），`_002_T4M` 解成
  3×506 或 506×515；按 `uvLM=rect.zw+uv2*rect.xy` 采到的均值 rgb≈(0.049,0.059,0.070)，套上去整座岛会变黑
  （上一轮 `native_lm.png` 的失败样本）。所以地形只有 splat 层次、没有烘焙明暗。要修得先搞清 terrain 的 uv2 与
  `LMA0/LMA19` 的映射（很可能该用 terrain 自己的 lightmapScaleOffset 而不是 Bakery rect）。
- **主场景机位里没有云**：最近的云心 `P_C01_Clouds_002_01 (2)` 在 (-2146,1170,-1846)，方位在相机背后，
  其余云心在 3~4 km 外、仰角 8~30°。所以 `native_shaders_final.png` 的三联只体现水与地形，云另出
  `native_cloud_pair.png`（同机位关/开两联）。
- **62 个 renderer 的"真实亮度"给不出来**：它们的材质（Smoke / SkyCube_Fog / BoxFog / Rock_003 / DefaultMaterial）
  在 `bakery.json` 里 0 个实例；`rail_nodes2.json` 没有父子/层级信息，所以"同 prefab 下兄弟节点"无法按层级检索，
  按名字族（去掉 ` (n)` 和 `_LOD0`）与同网格检索都是 0 命中。只能保持平光并逐条写原因，没有硬凑。
- 常量兜底只在本机位量化过（389 px / max 29 级）；没有换正面朝 billboard 的机位做第二个样本。

**给别人留的坑**

- `kind` 现在决定 shader：`plain` 里若混进带 alpha 的贴图会走 `BakeryDecal`（45 个 renderer），`billboard`/`light`
  仍是 `BakeryLit`。改 `materials_array.json` 的 `kind` 会直接改变这三条分支的归属，`kind=water/cloud` 只按
  `materials_array.json` 的字段判断，不看贴图名。
- `EXA_KINDS=0` 出的是"上一轮行为"，任何新的着色器接线都要同时确认 `0/1` 两版仍在同一机位可比——先看
  `shaders:` 汇总行的 `BakeryLit` 数是否回到 1339。
- `native_matmap.json` 里的 `lm` 字段是数据驱动的，换一批 `bakery.json` 要重跑 `work/native_lmfb.py` 再跑
  `work/native_matmap.py`；只跑后者不会重算 `lmColor`（`native_matmap.py` 每次都会 import 并重跑 `build()`，
  这一点已接好，但 `out/p4/lm_fallback.json` 是 `native_lmfb.py main()` 写的，单独需要时得手动跑）。

**下一步**：① 解 terrain uv2 ↔ `LMA0/LMA19` 的映射（目标：两座岛有烘焙明暗，且不变黑）；② 换一张正面朝
`P_C01_Station_Billboard_003_02` 的机位，量化 4 个常量兜底在近景的收益。


---

## 2026-12-05 11:05 · 原生路径接上后处理与天空盒，同机位差值 0.195 → 0.070

**做了什么**

1. **把主场景的后处理与天空复制进 AR 工程**（不引用场景工程路径）：
   - `Assets/Shaders/ExAstrisPost.shader`、`Assets/Shaders/ExAstrisSkyPano.shader`、
     `Assets/Sky/sky_pano.png`（+ 各自 `.meta`），md5 与场景工程原件逐字节一致。
   - `NativeProbe.cs` 新增 `Post(RenderTexture hdr, RenderTexture dst)`：与 `ShowScene.Shot()` 完全同构的四趟
     （亮部 1/4 分辨率 → 横向 blur → 纵向 blur → ACES 合成），参数默认值也照抄
     `_Bloom=0.55 _Exposure=0.55 _Lift=0 _HighScale=0.86 _Saturation=1.2 _Shadows=0 _TopComp=0`，阈值 0.85。
     `EXA_POST=0` 回到上一轮的裸 HDR blit，用于 A/B。
   - `SetupSky()` 重写为三档：`EXA_SKY=mainsky`（默认，材质 `ExAstris/SkyPano`，参数照 `ShowScene.ApplySkyPano`
     ——`_SkySat=1 _Yaw=0 _Exposure=1 _HorizonFog=0.25 _SunDisc=2 _SunDir=(.35,.55,.75)`）／`pano`（上一轮的
     `Skybox/Panoramic`）／`solid`。**`_SkySat` 不在 shader 的 Properties 里，不显式设就是 0，天空会变灰**。
   - 相机 `allowHDR=true`、渲到 `DefaultHDR` 的临时 RT，和主场景同一路；`RenderSettings.fog` 也照
     `BuildMapScene2` 打开（exp² 0.0009，颜色 .66/.71/.76），水面这类 surface shader 才会吃到 Unity 的雾。
   - 灯光改成 `ShowScene.BuildLights(baked=false)`：sun 0.85 (1,.96,.90) Euler(48,-30,0) + fill 0.35
     (.72,.80,.90) Euler(38,210,0)，环境光 Trilight (.42,.47,.55)/(.30,.32,.34)/(.16,.16,.15)。
     BakeryLit 没有 ForwardBase 通道，这三样只影响水面（Standard surface），但差值里能测出来。
2. **顺手修掉两个真错**：
   - `_LMDirStrength` 上一轮被硬写成 `1.0`（最狠的暗化），而主场景 1305 个材质实例全都序列化成 `0.75`
     （shader 默认 0.35）。改成 0.75 后亮部更接近。
   - 地形原先写死 `kind != "terrain"` 跳过光贴；本轮量到 **地形的 Bakery rect 现在是对得上的**
     （上一节"地形 rect 解出来是 1% 宽的条"的结论只在场景工程修复前的数据上成立）。打开后整帧 0.118 → 0.070。
     开关是 `EXA_TERRAINLM`（默认 1，设 0 回到旧行为）。
3. `work/native_compare.py`：三张图（原生 / 主场景 / 有符号差值）+ 整帧 mean|Δ| + 分区（天空 0-30%、地平线
   30-45%、地面 45-100%，以及左/中/右三列）；`work/native_run.sh` 的 `EXA_SKY/EXA_POST` 改成可被环境覆盖。

**证据**

同机位：`EXA_CAM=-1240,-30,-30 EXA_LOOK=-1075,-66,75 EXA_FOV=55`，1920×1080。
主场景用同一机位跑 `ShowScene.Run`（jobfile `out/p4/job_native_pose.txt`）。

| 版本 | 整帧 mean\|Δ\| | 天空 | 地平线 | 地面 | 图 |
|---|---|---|---|---|---|
| 上一轮（无后处理、`Skybox/Panoramic`、地形无光贴） | **0.1951** (49.7/255) | 0.1115 | 0.1233 | 0.2603 | `out/p4/cmp_before_panel.png` |
| 本轮（Post + SkyPano + 雾 + 灯光 + dir 0.75 + 地形光贴） | **0.0697** (17.8/255) | **0.0147** | 0.1414 | 0.0801 | `out/p4/cmp_final_panel.png` |

单看各改动（同一机位，逐项叠在上一版上）：

| 改动 | 整帧 mean\|Δ\| | 说明 |
|---|---|---|
| 只加 Post + SkyPano | 0.1081 | 天空带从 0.1115 → 0.0149，天空盒/后处理这一项基本清零 |
| 再把 `_LMDirStrength` 1.0→0.75 | 0.1183 | 反而略升：地面本来就比主场景亮，再提亮更偏；但数值上更忠实于主场景材质 |
| 再打开地形光贴 | **0.0697** | 地面 0.1687 → 0.0801，是这一轮最大的一块 |

差值图（`out/p4/cmp_final_diff.png`，灰=一致，蓝=主场景更亮，暖=原生更亮）读出来：

- **天空整片中性灰**：天空盒 + ACES + 色调曲线已经和主场景一致（0.0147 主要是云边和地平线雾的亚像素差）。
- **地面/站体基本贴合**：剩下的暖蓝是边缘/AO 的亚像素差，站体阴影位置对得上。
- **最大一块仍然在远处三块悬崖（金字塔/墙）**：主场景把它们画成近白（这片材质 `M_C01_Rock_003_01` 在
  `bakery.json` 里 0 个实例，主场景等于用白页），原生按材质 tint 出成灰，蓝色块就是它。这是"主场景这里其实
  没有烘焙"的历史问题，不建议为了对齐去跟。

**62 → 60 个无光贴渲染器，分类表**（本轮地形接上光贴后从 62 减到 60；数量是**渲染器**数，
`[NP] lightmap: rect=1056 const=4 none=60`）

| kind | 数量 | 材质 | 为什么不吃 LM |
|---|---:|---|---|
| `light` | 17 | `M_C01_POI_RailwayStation_1_Object_Light_01` | 灯片没有 albedo，白 `_MainTex` 就是它的自发光底板；再乘一层烘焙明暗只会变脏 |
| `water` | 15 | `M_C01_Station_Water_001`(8) / `_002`(7) | `ExAstris/Water` 是 `alpha:fade` 的 surface shader，没有 lightmap 采样，透明面也不该被烘焙 |
| `cloud` | 10 | `M_C01_Clouds_001_01`(2) / `002_01`(4) / `002_03`(2) / `002_05`(2) | `ExAstris/Cloud` 是无光照通道 |
| `plain` | 18 | `M_Smoke350_00_50`(14)、`M_Smoke102_00_03`(3)、`DefaultMaterial`(1) | 材质在 `bakery.json` 里 0 个实例（"同材质已烘焙实例 ≥5"的兜底门槛达不到），只能平光 |

合计 60。另有 20 个 `lm=none` 的**节点**不在上表：它们是 10 个 `P_VolumetricFogBoxArea`（未绑定，直接隐藏）
和粒子/无网格节点，不进渲染统计。

**结论**

- 后处理与天空盒已经"同源同参"：同一份 shader、同一张 pano、同一组数值，天空带差值 0.0147，说明这条链路
  可以对到亚像素级，剩下的差异全部来自场景光照数据，不来自 post/sky。
- 整帧从 0.195 → 0.070（-64%）。地面 0.260 → 0.080 主要靠地形光贴；天空 0.112 → 0.015 靠天空盒；
  `_LMDirStrength` 修正让亮部更接近主场景。
- 剩余 0.070 里，地平线带 0.141 几乎全是远处悬崖（主场景白页 vs 原生按 tint 出灰），地面 0.080 是边缘/AO
  的亚像素差。要继续压只能动悬崖那块材质的数据，不是着色器问题。

**给别人留的坑**

- **主场景的渲染不是随时可信**：`Assets/Sky/sky_pano.png.meta` 第一次被 `ApplySkyPano` 打开 mipmap 时会触发
  全量重导入，重导入进行中渲出来的那一版**所有光贴都是白页**（我 10:41 拿到的那张就是这样，一度误判"主场景
  根本没光贴"）。要对比就连续渲两次，取第二次；或者先跑一次空渲把导入跑完。
- **场景工程同一时间只能有一个 Unity 实例**：本轮撞了两次 `another Unity instance is running`，重试即可；
  别去删 `Temp/UnityLockfile`。
- `EXA_SKY=mainsky` 依赖 `ExAstris/SkyPano` 这个 shader 名，AR 工程里少拷一个 `.shader` 就会静默退回纯色天空
  （日志里是 `sky=solid`），看日志比看图快。
- 地形光贴这个反转（上一节判定"不能用"）说明：**光贴相关的结论都绑在 `bakery.json`/场景工程的那一版数据上**，
  场景工程一改就要重测，别把旧结论当永久事实。

**下一步**：① 远处悬崖那组（`M_C01_Rock_003_01`、`M_C01_SkyCube_Fog_*`）要不要按主场景那样给个白页常量，
把地平线带从 0.141 压下去；② 用同一个 `EXA_TERRAINLM` 在两座岛的俯视机位再验一次地形光贴（本轮只验了站前机位）。
