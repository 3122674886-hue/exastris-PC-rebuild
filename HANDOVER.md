# 来自星尘（Ex Astris）· 铁路站重建交接

> 最后更新：2026-12-04 17:25
> 工作目录：`D:\Desktop\ExAstris`
> 当前焦点：`c01_railwaystation` 画面观感对齐（基准 = MuMu 模拟器实拍 `tmp/ref/rail_0.png`）

---

## 1. 一句话状态

铁路站已在 Unity 里按原版数据重建完成：几何、材质、Bakery 光照、天空云、水、地形、色调全部接通并逐项校准过。
**天空全景已经导出并接进场景**（探针立方体 → 4096×2048 等距柱状图 → `ExAstris/SkyPano`），可用一条命令复现并留 hash。
**剩余差距集中在区块外的环境几何（站前崖壁）还没有几何体，以及子关卡合并。**

**项目的最终目标（P0–P7 路线、验收标准、里程碑、风险）在文末第 9 节，不可删。**

---

## 2. 环境与路径

| 用途 | 路径 |
|---|---|
| Unity | `D:\tools\unity_dl\Unity 2020.3.45f1c1\Editor\Unity.exe` |
| 工程 | `D:\tools\test\scene\proj\ExportedProject` |
| 场景 | `Assets/Scenes/RailwayStation.unity` |
| 渲染入口 | `Assets/Editor/ShowScene.cs` |
| 场景构建 | `Assets/Editor/BuildMapScene2.cs` |
| 网格/材质/贴图 | `D:\tools\test\{meshes, materials.json, materials_array.json, bakery.json, tex, lma_rail}` |
| 出图 | `tmp/cmp/`（`ours_*.png`、`sheet_*.png`） |
| 参考图 | `tmp/ref/rail_0.png`（广场）、用户截图 m00957/m00958/m00959 |
| 原始数据 | `raw/files/Download/ab/assets/res/maps/C01/` |
| Python | `C:\Users\ASUS\.dsh\dsh-runtimes\dsh-primary-runtime\dependencies\python\python.exe` |
| 渲染脚本 | `tmp/ref/render.sh <tag> <cam> <look\|-> [fov] [NAME=value ...]` |

---

## 3. 已完成的（全部实测验证过）

### 几何
- 节点 1143 / 网格 1133 / 渲染器 1121，243 个网格文件，92 个材质。
- 导出器修掉两个致命 bug（见第 5 节），带 `--keep-assets` 复验：网格种类 243 个与过滤后完全一致，**没有丢失几何**。
- 玩家六个存档位置全部验证有正确地面（二维覆盖测试，脚底比地板面高 2–4cm 属正常）。

### 材质
- 92 个材质全部接贴图；`metallic` 材质加金属反射项。
- 地形四层混合（`EXA_T4M` 关键字，在烘焙着色器内部实现，不丢光贴图）。
- 岛屿地形遮罩实测 **99.7% 像素为 R 通道**（层 0 = 草地 `T_C01_GeneralGround_001_02_D`），"一片绿"是数据本身如此，不是接错。

### 光照
- 原版 Bakery 图集：`lmLooked=1121 lmApplied=1056`（65 个节点的 GameObject 名解析成了 pathID，查不到映射）。
- 页图 49 对 `final` + `dirmask`，按 `bakery.json` 的 rect 采样。

### 天空 / 云 / 水
- 删除 `SkySphere` 与 `SkyCube_Fog`（12 个无着色器的白色巨物）。
- 云：`ExAstrisCloud.shader`（无光照 + alpha 混合，`_Opacity` 1.5）。
- 水：`ExAstrisWater`，`_Alpha` 0.74。
- **天空全景（已完成）**：`t_c01_skyfin_inv_d_uc_max.tga` 不是颜色图（ASTC 4×4 4096×2304 单张 2D，B 通道恒 255，是流场/法线 + alpha 云量），
  真正的天空颜色在 11 个烘焙反射探针里。`work/sky_pano.py` 取 4 张户外探针（01/04/05/06）拼成 4096×2048 等距柱状图，
  天空盒换 `ExAstris/SkyPano`（`Assets/Sky/sky_pano.png` 是默认，`EXA_SKYGRADIENT=1` 退回旧的渐变天空）。
- **可复现**：`python work/sky_export.py` 用固定参数重建并写 `tmp/sky/manifest.json`（每张输入图与输出的 sha256、耗时）；
  `--check` 只校验哈希。之前手跑的参数没记录，默认参数重跑会比装机贴图亮 30 级，现在锁成 `--gain 0.83,0.85,0.82`。

### 色调
- 参考图实测：mean 0.431 / p25 0.30 / p50 0.43 / p75 0.54 / p95 0.74。
- 当前参数（`ExAstrisPost`）：曝光 **0.62**、黑位 **0.10**、高光压缩 **0.86**。
- 结果：mean 0.461 / p25 0.33 / p50 0.43 / p75 0.59 / p95 0.77，中调重合。
- 可用 `EXA_EXPOSURE` / `EXA_LIFT` / `EXA_HIGAIN` 覆盖。

### P1–P5 阶段收尾（2026-12-04）

- **P1/P2 复核**：APK 1.34 GB、`catalog.json` 5.66 MB、`exastris.sqlite` 1.43 GB、`out/assets` 138.6 万文件、`gamedata` 2.72 万、`il2cpp` 10 项 —— 与文档一致，无缺口。
- **P3 关键方法**：30 个方法手翻落盘 `recovered/`（high 22 / medium 5 / low 3），索引 `recovered/INDEX.md`。三条硬结论：① 存档是 **Odin 序列化** + 每模块独立 zstd 帧（写回档工具直接接 Odin，不用逆格式）；② 存档坐标是**场景相对坐标**（`set_pos` 存 `world − s_worldOffset`，读时加回）；③ **伤害公式不在代码里**，参数化全在 `SundryTable` 配置表，逆代码找不到公式。
  伤害/战斗类 0 个可恢复（入口全是 `halt_baddata()` 桩或纯 thunk）。仍是哑巴类的 127 个见 `out/p3/dummy_classes.md`。
- **P4 TypeTree 真导入**：AssetRipper 2.0 没有外部 TypeTree 输入 API，走「注入 bundle 元数据 → headless AR → 按层级路径配对、逐字段比对」：
  166 对象 / 1217 字段 / **1199 条逐值一致**。
  TypeTree 覆盖率同时从 75.3% 提到 **89.9%**（`gap` 类导出成「已知字段 + 不透明尾巴」，尾巴靠实测决定固定长度还是吃到末尾；仍有 10.1% 未拟合，见 ⑥ 尾注）。顺带按 Unity 2020.3 亲生 TypeTree 修正了 `tt_to_unity.py` 的 MetaFlag 与 `m_ByteSize`/`m_TypeFlags`（重跑自检与 AR 重导结果完全一致）。报告 `out/p3/tt_import/README.md`。
- **P5 纹理**（用户已授权跑全量，2026-12-04）：120 张样例实测 0.59 s/张 → 全量 10,585 张约 **104 分钟**、
  显存 3.11 GB(ASTC) → 6.27 GB(BC7/BC5/BC4)；`out/assets` 11,370 张 PNG / 3.74 GB，ASTC 6×6 占 98.8%；20 张实测真 BC7 转码，显存 3.11 GB(ASTC) → 6.27 GB(BC7/BC5/BC4)，全量单进程约 18 min；
  505 行导入脚本 `D:\tools\test\texpipe\Assets\Editor\TextureImportSettings.cs`（csc 编译 0 error，**未在真实 Unity 实跑**）。缺 1,047 张贴图，其中 1,045 张可从 `.resS` 恢复。报告 `out/p5/tex/README.md`。
- **P5 音频**：`work/bnk_parse.py` 解析 APK 里 209 个 SoundBank（零失败）→ 1,637 个事件 / 4,029 条媒体引用 / **99.95% 落到可播放 ogg**（含从 bank 内嵌导出转码的 2,671 个）。
  运行时替换件 `Assets/Scripts/PC/AudioBridge.cs`。**缺口**：10,345 条中文/日文配音是 Wwise External Source（文件名是对白行 ID），bank 里不含映射。
- **P5 输入 / UI / Shader**：`Assets/Scripts/PC/FreeFlyController.cs`（键鼠自由镜头）、`SafeAreaFitter.cs`（`Screen.safeArea` 跟随）、`out/p5/shader_plan.md`（原版着色器无源码可重编，只能走替换着色器，列出 4 个功能缺口）。场景工程编译 0 error。
  **（目标轮 6 补充）** `out/p5/shader_map.json` 显示 6 个材质带 `_ALPHA_ON`（贴花/漏墙/门线），我们现在一律不透明，
  贴花会把底下的地砖盖成纯色——很可能就是「脚下白色大理石」的直接来源。试过用材质属性驱动 `Blend [_SrcBlend]`/`ZWrite [_ZWrite]`，
  **结果整片站体消失**（已回退；教训写进 `out/p5/alpha_note.md`）。已按正确做法落地：`Assets/Shaders/ExAstrisBakeryDecal.shader`（固定 SrcAlpha + ZWrite Off + Transparent），6 个材质切过去（直方图 `BakeryLit=74 BakeryDecal=6`）。顺带发现 `BuildMaterials()` 末尾有一行 `m.shader = tex != null || tri == null ? shader : tri;` **无条件覆盖所有 shader 选择**，已加守卫。实测贴花只占画面 0.48%，所以它**不是**白色地面的成因。
  **白色地面已定位（目标轮 8）**：新增 `EXA_HIDEMAT` 按材质过滤，藏掉 `M_C01_ExteriorWall_002_06` 后白色大板消失
  → 白色来自 `MS_C01_RS_Station_Ground_001_01/_001_02`（4 实例，槽 `[墙体, 蓝地砖]`）的 **sub0 箱体顶面**拿到墙体材质；
  原版靠上层地砖薄板 `Ground_002` 盖住，而薄板只有 2 个实例。修法见 `out/p5/alpha_note.md` 第 11 节。

---

## 4. 关键数值

**玩家位置（本次会话六个自动存档，y 为脚底高度）**

| 存档 | 位置 | 朝向 |
|---|---|---|
| AutoSaveFile5 | (-1089.189, -65.425, 111.890) | (0.117, 0, -0.993) ← `rail_0.png` |
| AutoSaveFile4 | (-1084.679, -65.272, 96.670) | (0.707, 0, -0.707) |
| AutoSaveFile3 | (-1073.685, -62.679, 84.040) | (0.707, 0, -0.707) |
| AutoSaveFile2 | (-1069.323, -60.473, 73.252) | (-0.067, 0, -0.998) |
| AutoSaveFile1 | (-1090.296, -62.287, 55.204) | (-0.406, 0, -0.914) |
| AutoSaveFile0 | (-1097.407, -62.365, 50.711) | (-0.707, 0, -0.707) |

**存档格式**：`.save` 是多帧 zstd（magic `28 b5 2f fd`），每帧独立压缩；浮点值是 `0x20` 标签字节 + float32（Vector3 共 15 字节）；存档目录 `/sdcard/Android/data/com.hypergryph.exastris/files/515952290/Save/`。

**区块根**：`C01_RailwayStation` 世界坐标 (-1134, 14, 82)，旋转绕 Y 135°。

**渲染相机**（第三人称近似）：玩家 + 后 4.2m + 上 1.8m，看向玩家前方，FOV 55–60。

---

## 5. 必须知道的坑

1. **顶点流按 16 字节对齐**，不是首尾相接。台阶网格流 1 从 2208 开始，不是 2196。
2. **通道 1 是法线（w=0），通道 2 是切线（w=±1）**。把切线当法线会让全场景光照方向错误。
3. `scene_dump2.py` 的父链缓存曾用 `None` 当键（所有祖先命中同一个根），已修为按 pathID 缓存。
4. bundle 里同时含关卡与它的**源预制体副本**（1389 个），已用 `--keep-assets` 开关分离，默认丢弃副本。
5. `ShowScene` 的 batchmode **不能加 `-nographics`**。
6. `render.sh` 的额外变量必须走 `env`；`NAME=value` 直接塞 `"$@"` 会被当成命令名，Unity 不启动而日志是旧的。
7. bash 里 glob 用 `/d/tools/test`，`D:\tools\test` 不展开；Windows 版 Python 路径写 `D:/...`。
8. adb 需要 `MSYS_NO_PATHCONV=1` 才能传 `/sdcard/...`。
9. Unity 崩溃会残留 `Temp/UnityLockfile`，下次启动卡在 `AS: AutoStreaming module initializing.` 后 rc=1。
10. Unity 许可证 `C:\ProgramData\Unity\Unity_lic.ulf`：StopDate 2026-12-07、`AlwaysOnline=true`，正常会自动续（看 UpdateDate 是否前进）。
11. `work/sky_pano.py` 以前结尾是裸 `main()`，**一 import 就重跑并覆盖 `tmp/sky/sky_pano.png`**（已改成 `__main__` 保护）。
    凡是要被别人 import 的构建脚本都别这么写，天空图被静默改亮过 30 级就是这个原因。
12. `Assets/Editor/ShowScene.cs` 曾被半截 patch 弄成编译不过（`cams` 未定义、`Bounds b` 重名），
    表现是 Unity 只打印 `error CS0103` 然后 rc=1、不出图。改这个文件后先看日志里有没有 `error CS`。
13. 渲染 Unity 必须能在工程目录（`D:\tools\test`）里写 `Library/Temp`；工作区沙箱默认只写 `D:\harnessworking`，
    批处理渲染要单独放行，否则命令会静默卡住、日志都不生成。

14. **光贴图 rect 的字段顺序没有定论**：`bakery.json` 里存的是 `(x, y, w, h)` 量纲，
    着色器按 `(sx, sy, ox, oy)` 用。`EXA_LMSWAP=1` 可切到 `(w, h, x, y)` 对比，
    实测四段分区误差 130.7 → 126.8（天空/远景变好、中景略差），**未定论**，默认仍关。

---

## 6. 待办（按优先级）

### ① 天空全景（✅ 已完成，2026-12-04）
- 数据判定：`t_c01_skyfin_inv_d_uc_max.tga.ab` 是 **2D 流场/法线 + alpha 云量**，不是颜色图，也不是六面立方体；
  天空颜色只存在于烘焙反射探针（`Cubemap`，6 面 × 8 级 mip，128px）。
- 链路：`work/cubemap_export.py` 解探针立方体 → `work/sky_pano.py` 拼等距柱状图 → `ExAstris/SkyPano` 采样。
- 复现：`python work/sky_export.py`（写 manifest），校验：`python work/sky_export.py --check`。
- 验证：`[SHOW] skybox=pano yaw=0.0 exp=1.00`，出图 `tmp/cmp/ours_final_1.png`、对比 `tmp/cmp/sheet_sky_final.png`。
- **没解决的部分**：全景只能给天空（云、环状行星弧、霾）。参考图里那座**崖壁是几何体**，不是天空贴图；
  拿探针 06 的地平线带硬拼成"崖壁"（`work/sky_hybrid.py`）能骗过截图，但会把站房塔楼一起带进来、
  128px 放大后发糊。试过的三种拼法（整条带 / 只抠剪影 / 中位数合成）都不够干净，
  结论是**要么接受一块背景板，要么真的把崖壁几何并进来**——见 ②。

### ② 广场碗与背后崖壁（天空已排除，场景里根本没有这块几何）
天空全景已经证明崖壁不在天空数据里：把 4 张户外探针的整条地平线带摊平后，能看到的就是真实的崖壁和云，
但那是 128px 的烘焙、而且带进了站房。**原版那面崖壁是场景几何**，只是不在本区块。

2026-12-04 目标轮 1 的实测结论（全部可复现）：
- `ShowScene` 现在会打印 `[SHOW] huge-culled=N :: 名字`：本场景 `huge-culled=1`，唯一被"超大网格"规则剔除的是
  `P_C01_POI_RailwayStation_1_Sky_001`（ext=346410）——**没有任何岩石/山体被误杀**。
- `EXA_HIDE=Terrain` 渲染（`tmp/cmp/ours_noterrain.png`）：把地形藏掉之后，站房后面**只剩天空**，没有一点崖壁轮廓
  → 崖壁根本不在场景里，不是材质问题。
- 唯一的高地形是区块自带的 `MS_POI_RailwayStation_1_Terrain_001_01`（1964 顶点，x −1555..−831、y −76..54、z −290..364）
  和 `_001_02`（150 顶点，x −2003..−1257、y −77..85），就是渲染里那座**光秃的绿山**，形状是缓坡，不是参考图里的垂直岩壁。
- 已排除的来源：`map_c01_terrain_1_hlod`（230 顶点的平地 x −834..−320 / z −1121..−715 + 公路 + 水面）、
  `map_c01_terrain_2_hlod`（两条 `MS_C01_Terrain_canyon_001_01/02`，落位 (−873,−518,508)/(−691,−442,−515)，
  世界 y −802..−373，在广场下方 300m 以上，是脚下的峡谷不是背景）、`c01_railwaystation_hlod`（只有 5 个 HLOD 建筑）、
  `*_props` 子关卡（0～1 个网格）。
- 大量 `p_rock_hlod_*`（`assets/res/maps/c01/hlod/map_c01_terrain_01|02/hlod0|1/`）：每个 prefab 只有 1 个
  `MS_Rock_HLOD_0x_Rock`，自身变换是单位阵，**世界坐标由上层 HLOD 组决定**，我们手上没有那份父场景数据。
- 下一步（按代价排序）：① 找带落位的 HLOD 组 prefab（`HLODPrefab_*.json`/`HGLodGroup_*.json` 里有 LOD 列表，
  看能否反推每个 rock 的摆放）；② 退而求其次，用 C01 岩石族 `ms_c01_rock_*` / `ms_c01_blocking_*` 手动在站后摆一圈崖壁，
  先对上参考图的轮廓与色块；③ 若都拿不到，就把崖壁当"手工美术补齐"单独列进待办，别再用天空贴图凑。

**已按 ② 落地（2026-12-04 目标轮 2）**：`work/cliff_splice.py --apply` 把 7 块 `MS_C01_Rock_003_01_LOD1`
（156×86×74m，958 顶点，`M_C01_Rock_003_01`/`T_C01_Rock_003_01_DO`）摆到站后，重建后 `placed=1128 missing=10`
（+7 就是这批岩石），站房后面第一次有了崖壁。渲染要加雾才有原版那种空气透视：
`EXA_FOG=0.0011 EXA_FOGC=0.60,0.68,0.78`。`--revert` 可恢复没有岩石的节点表（`rail_nodes2.base.json` 是基线）。
还差的：参考图崖壁更"竖"、带绿色植被带，我们现在是圆润的灰色巨石群。

### ③ 子关卡合并
`sublevels/env/*.prefab.ab` 自带局部空间（如 `stationrailroad_1` 坐标在原点附近），摆放偏移来源未知，尚未合并。

### ④ 小项
- 5 个网格没有 UV1（`SkyCube_Fog`、`SkySphere`×2、`BillPlane100`、`Crane_Water_001`），渲染时取不到光贴图。
- 65 个渲染器因 GameObject 名解析失败（是 pathID）没接上烘焙映射。
- 脚下深蓝"路面"（`M_C01_Station_Road_005_01`）在原版是地砖广场。

### ⑤ 接手轮（2026-12-04 18:00）
- 重建带崖壁的节点表（17:48 那批 7 块 `MS_C01_Rock_003_01_LOD1` 已进场景，`placed=1128`）。
- 渲染核对：天空盒走 `ExAstris/SkyPano`、云正常；崖壁出现但偏圆润、没有参考图的植被带。
- 分区亮度对比（参考 vs 我们，8 位 RGB 均值，自天空到地面四段）：调 `_Exposure` 0.55 / `_Lift` 0 / `_Saturation` 1.2
  后分区误差 130.7 → 111.7，天空最接近参考（差值 10.4）。
- **仍未解决**：玩家脚边那片地面渲染成白色大理石，参考里是深蓝地砖。已排除四项：
  材质贴图缺失（`M_C01_GeneralBluekFloor_001_01` 的 `_MainTex` 正常）、贴花遮挡（`EXA_HIDE=Decal` 无变化）、
  子网格丢失（运行时 `[SUB] sub=2 mats=2`，mat1 就是蓝地砖）、近裁剪面精度（0.05→0.3 无变化）。
  下一步：用 `EXA_SUB` 配合逐片面隐藏确认白色面属于哪个 renderer，再判断是材质还是相机位置。
- 新增开关：`EXA_NEAR`/`EXA_FAR`（相机裁剪面）、`EXA_LMSWAP`（见坑 14）、`EXA_SUB=<网格名片段>`（运行时子网格与材质数量）。

### ⑥ 场景工程从哑巴类换成 M2 真壳（2026-12-04 18:15）
- 问题：`Assets/Scripts/` 218 个类全是 AssetRipper 的 "Dummy class"，靠组件才拿得到的数据（`BakeryPointLight.samples`、`HGPoiLoad`、`PVSManager`…）全都读不到。
- 做法：**保留 dummy 文件与其 .meta（GUID 是场景绑定的关键），只把类体换成 M2 真字段壳**。
  `tmp/ref/merge_stubs.py`（切分 M2 命名空间文件 → 按 (ns, 类型名) 匹配 → 换体）、
  `tmp/ref/merge_closure.py`（把壳里引用、但工程里没有的类型按程序集补进 `_M2Closure.cs`）、
  `tmp/ref/fix_compile.py`（编译 → 回滚报错的文件 → 再编译，直到 0 error CS）。
- 覆盖率：`Stubs/`（6945 类型）只够 44 个；改用 `python work/cs_gen2.py --all --out tmp/cs_all`（源自 `out/il2cpp/dump.cs`，18943 类型→7511 个非接口游戏类型）后能对上 188 个。
- **最终结果：218 个里 91 个是真壳、127 个仍是 dummy，工程编译 0 error，渲染正常**。
  真壳包括 `BakeryPointLight`（`samples`/`shadowSpread`/`cutoff`/`realisticFalloff`/`projMode`）、`BakeryLightMesh`、`HGPoiLoad`、`PVSManager`、`HLODPrefab`、`AkStateEx`。
- **补齐尝试与上限**：把闭包改成递归 BFS（`merge_closure.py`，同命名空间精确匹配才收，写成单个 `Assets/Scripts/_M2Closure.cs`）、
  并**移除了 `Assets/Scripts/` 下 11 个 `.asmdef`**（备份在 `tmp/asmdef_bak/`，Unity 仍能正常编译），让所有脚本进同一个程序集互相可见。
  即便这样，merge→closure→compile 循环仍在 91 处震荡（合并 96 → 回滚回 91）。
- **嵌套命名空间解析已修**（`merge_stubs.parse_m2` 改成用命名空间栈 + 花括号深度，支持
  `namespace A { namespace B {` 与 `namespace A.B {` 两种写法），但**它不是主因**。
- 真正卡住的是 `dump.cs` 里**整块缺失的依赖子树**：`DG`（DOTween）、`GameBase`、`NodeCanvas.BehaviourTrees`、
  `EntityUtils.EntityComponent`、`GamePlayTool.GamePlaySaveData`。闭包补不出来，凡引用它们的类必然编译失败。
- `plan_merge.py` 做了静态可达性规划（把依赖缺失的类先标 blocked，再反向传染），算出 127 个里 63 个「理论上可合」，
  实跑后仍被上面这批类型拖回去 —— **91 是目前稳定上限**。
- 这 127 个集中在玩法/AI/谜题（`Klotski*`、`Tritris*`、`PathMove*`、`NodeCanvas*`），本区块渲染用不到。
- 若要继续提高覆盖率，需要更大的 `dump.cs`（补 DOTween / NodeCanvas 全量）或改成分片闭包：
  `merge_closure.py` 已改成「每个类型一个文件」写入 `Assets/Scripts/_M2Closure/`，但收敛逻辑还没跑通。
- 工具坑：`merge_stubs.py` 曾把 `merge_closure.py` 里 `import merge_stubs` 时的裸 `main()` 一起执行、清空状态文件（已加 `__main__` 保护）；它还会把自己的产物 `_M2Types.cs` 当成 dummy 再套壳（已改为跳过 `_M2*`）。
- 复现：`python tmp/ref/merge_stubs.py --src tmp/cs_all --apply && python tmp/ref/fix_compile.py`；
  全部还原：`cp -r tmp/scripts_bak/. D:/tools/test/scene/proj/ExportedProject/Assets/Scripts/`。

### ⑦ P1–P5 收尾后剩下的（2026-12-04）

- **P4 原生导入路径（2026-12-04 实测）**：把 TypeTree 注进区块 bundle 后 AssetRipper 导出了完整层级
  （1,920 GameObject / 1,143 MeshFilter / 1,116 MeshRenderer / 439 MonoBehaviour），
  修掉 `mb` 表 bundle 键大小写问题后 **439/439 个 MonoBehaviour 都有字段**（回退 TPK 从 39 降到 20），
  值可信度审计 15/439（3.4%）可疑（denormal 6、异常大 9）；**网格仍只有 1 个 Mesh 资源**：
  网格在独立 bundle 里；**多 bundle 补依赖已实测不可行**（AR 每次 LoadFile 全量重扫，且网格 bundle
  被判"没有有效资源"，导出 Assets 为空）。结论：原生路径只能到"层级+组件"，网格与材质必须混合走自家流水线。

  **混合方案已实测（目标轮 6）**：AR 导出把每个 `m_Mesh` 换成同一个占位 guid，唯一可靠的连接键是**变换**；
  `work/native_posmap.py` 导出「世界坐标|网格名」→ Unity 侧 `out/p4/NativeProbe.cs` 按 `transform.position` 绑，
  **1,017 / 1,143 = 89%** 绑定成功，出图 `out/p4/native_air.png`，与 JSON 建场同机位对比
  `out/p4/native_vs_json.png` **几何完全对齐**（平台/天桥/连廊/格栅/站房/弯曲引道位置一致）。
  未命中 114 个（同位置重复节点、坐标差>0.005）；材质与光照仍走自家流水线。详见 `out/p4/native_spike.md` 第 7 节。
- **P4 字段级验证（2026-12-04，`work/tt_field_audit.py`）**：字节消耗对 ≠ 语义对。
  全量 889 类 / 2,459 样本审计：**15.3% 的样本有类型错配、18.4% 的类不干净**（干净 81.6%），
  典型是浮点位型被当 int 读（`BakeryPointLight.UID=1065353216` = float 1.0）。
  **修法落地了**：`work/tt_refit_plaus.py` 在所有"能精确吃样本"的子集里挑"不可能值最少"的，
  修好 82 个类、去掉 22,199 个不可能值 → 样本级 15.3%→**10.4%**、干净类 81.6%→**87.6%**（两遍后饱和）。
  注意 `tt_export.py` 会冲掉再拟合结果，顺序必须是 export → refit → audit。详见 `out/p4/field_audit.md`。
- **P4 未拟合 10.1%**（原 26%）：`poor` 8,178 对象（字节对、字段值不可信）、`no_solution` 6,578（搜索无解）、`empty_mismatch` 1,786、13 个尾部变体不一致的类约 2,300。
  要再往下走必须做**按尺寸变体分别拟合**（一类多树、按载荷长度挑），放宽接受条件不行。
- **P4 旧的 26% 说明**：`no_common_layout` 261 类，最大的是 `UnityEngine.UI.Text`(3,522 对象)、`GamePlayTool.SceneItemSpawnNode`(3,096)、`DialogueTreeController`(2,198)。
  `HGCharLODGroup` 已实测出真实布局 `{bool; string; string}`（无内层数组），但 ≥700 字节的变体仍未解。要降到 10% 得给拟合器加「变长尾部 + 字段格式多候选」。
- **P5 配音**：10,345 条 External Source 语音需要另找「对白行 → 语音文件」表。
- **P5 UI**：逐控件锚点未做（入口 `ArtRes/UI`、`ArtRes/Env/S_UI`）。
- **P5 原生插件**：没有 x64 版的 `.so` 清单未盘。

---

### ⑦ P5 纹理全量（2026-12-04 晚，已收工）
- **11,370 张，0 失败**。最终格式 **BC7 10,955 / BC4 386 / RGBAHalf 25（VAT）/ BC5 4**，逐个 `.meta` 核对，不是抽样。
- 1,471 张 `_LMA` 光照图实测是 1024² **8-bit**（不是 HDR），原方案按 RGBAHalf 走 → 显存 19.17 GB；改 BC7（sRGB 关、mip 关）后 **5.26 GB**（同批 ASTC 2.94 GB 的 1.79×）。
- 串行全量 66.2 min；8 分片并行 41.5 min（只快 37%，因为 8 个全新工程各建一次 Library，**小样本外推会偏乐观**）。
- 报告 `out/p5/tex/run_full_bc7.json`；细节见 `DEVLOG-E-纹理.md`。
- **未做**：法线仍空（`_nrm` 0 张，等回填那 1,045 张 `.raw`）；`.meta` 只落在临时工程，PC 包要生效得把 importer 设置应用进场景工程。

### ⑧ 构建/出图提速（2026-12-04 晚，已落地）
- `BuildMapScene2` 加分段计时：98 张光贴图页逐张 `SaveAndReimport` 占 156 s 里的 **129 s**；改成"已配置就跳过 + 批量包 `StartAssetEditing`" → **lm 0.58 s，构建自身 19.5 s**。
- `ShowScene` 新增 `EXA_JOBFILE`（`from|look|fov|out`，一行一张）：一次加载场景渲多张，实测 3 张 47 s（含 40 s 启动）。
- **真正的瓶颈是 Unity 启动**：`InitialScriptRefresh` 38.6 s + `Compiling Scripts` 26.8 s + 许可证 11.7 s + 加载工程 8.5 s，每次 batchmode 都要重付，与脚本无关。要彻底解决只能上常驻进程。

### ⑨ 真正的慢根因：场景工程里拖着一棵 3.5 GB 的无用资产树（2026-12-04 晚）
- 现象：每次 batchmode 启动 90–230 s，`Application.InitialScriptRefresh` 38.6 s、`Compiling Scripts` 26.8 s，构建墙钟 254 s。
- 根因：`D:/tools/test/scene/proj/ExportedProject/Assets/ArtRes`（**3.5 GB**，AssetRipper 导出的原始资产树）**从未被我们的构建引用**（`GenMats`/`Scenes`/`Textures` 里 grep 不到任何 `ArtRes` 引用），但 Unity 每次启动都要校验/导入它，Library 因此涨到 9–27 GB。
- 处理：`mv Assets/ArtRes D:/tools/test/_unused/ArtRes`（保留在盘上，随时可挪回），删掉孤儿 `Assets/ArtRes.meta`。
- 结果（实测同一命令）：
  | | 改前 | 改后 |
  |---|---|---|
  | 构建墙钟 | 254 s | **11 s** |
  | 脚本内部 | 19.5 s | 1.1 s |
  | 出图（4 机位） | 90 s/张 | **11 s 一批** |
  | 一次"改参数→看到新图" | 约 300 s | **约 22 s** |
- 注意：挪走后第一次启动会重建 Library（那一次 506 s 是正常的），之后稳定在 10 s 级。

### ⑩ 白色地面修好了（2026-12-04 晚）
- 根因确认：`MS_C01_RS_Station_Ground_001_01/_001_02/_003_01` 是 **[墙体材质, 蓝地砖] 两个子网格**，而墙体子网格的顶点**包住了整个方块（含顶面）**，一个子网格一个材质 → 走上去的地面拿到的是近白墙材质。
- 修法：构建时按**面法线**把墙体子网格里朝上的三角形（n.y > 0.7）拆成独立子网格，指向第 2 个槽（蓝地砖）。开关 `EXA_SPLITTOP=0` 可关掉。
  - 日志：`splitTop Ground_001_02 topTris=24 restTris=32`、`Ground_003_01 topTris=6`、`Ground_001_01 topTris=24`
- 效果：广场从白色大理石变成蓝色地砖。地面区与参考的 RGB 距离 **35.7 → 27.9**。
- **亮度（已收口）**：广场是烘焙阴影区，页本身就比参考暗。`EXA_METAL`/`EXA_METALDIFF` 都动不了（材质自带同名属性盖住全局），真正有效的是**按材质给的 `_LMIntensity`**：`BluekFloor` 系列设 `EXA_FLOORLM`（默认 **2.2**），其余材质不受影响。
  | | 地面 RGB | 与参考距离 |
  |---|---|---|
  | 参考 | (106,117,133) | — |
  | 白大理石（原状） | (147,155,162) | 35.7 |
  | 地砖、无提亮 | (70,89,113) | 27.9 |
  | 地砖 + `_LMIntensity` 1.6 | (80,102,126) | 16.0 |
  | 地砖 + `_LMIntensity` 2.2 | (90,113,138) | **8.4** |
  | 地砖 + `_LMIntensity` 3.0 | (103,127,151) | 10.0（过蓝） |
  三段合计距离 48.6 → **29.1**。默认取 2.2。

### ⑪ 场景工程吃上 BC7 + 法线贴图接线（2026-12-04 晚）
- `Assets/Editor/ApplyTexCompression.cs`（`ExAstris.Scene.ApplyTexCompression.Run`）把 E 域验证过的分类规则应用到**场景工程自己的** `Assets/Textures`（**不能复制 .meta**，GUID 是每工程独立的）：
  **362 张 → BC7 282 / BC5 59 / BC4 15 / RGBAHalf 6**，`changed=362 already=0 failed=0`，181 s。
- 观感影响：与未压缩版平均差 **0.777/255**，差异像素(>8) 2.47% —— 可接受。
- **法线一直没接**：76 个材质有 `_NormalTex` 槽，但 `materials_array.json` 从来没输出 `nrm` 字段（builder 里 `_BumpMap` 的赋值代码一直在，只是没数据）。已在 `work/mats_array.py` 补上（只在该 PNG 真实存在时才写），重生成后 **63 个材质带法线**。
  法与化开着关掉对比：平均差 0.193/255、差异像素 0.45% —— 这批表面本来就平滑，法线细节体现在近景。
- 注意：`mats_array.py` 里的 `TEXDIR` 必须是正斜杠，heredoc 写反斜杠会被吞成制表符。

### ⑫ P4 两项收口（2026-12-04 23:15，B 域交付 + 主线程复核）
**① 未拟合率 10.1% → 9.0%（过线，≤10%）** —— 复核命令 `python work/tt_field_audit.py`：
`objects covered by typetree.json: 178579 / 196211 = 91.0% (unfitted 9.0%)`、`classes audited: 812, samples: 2364, implausible: 260 (11.0%)`。
- 新增 6 类：`ActivationTrack`(1091)、`Entity_AISpawner_Member`(811)、`TransformTrack`(103)、`GRNAutoExposure`(53)、`DORectTransformMove`(27)、`NpcGroupSpawnNode`(13)；拒收 13→7 类。
- 做法：`tt_decode.py` 补 typeref/opaque 两种 kind；`tt_export.py` 对 `tail_of` 拒收的类给 `gap_prefix` 出路（只导出"字节可解 **且** audit 不报警"的最长前缀 + `raw_rest`）；`tt_refit_plaus.py` 加 audit 守卫。
- **关键纪律**：值可信度是持平不是提升（可疑样本 260 个没变，比例 11.2%→11.0%，只是分母 +41）。第一版只按"字节可解"取前缀时 audit 立刻变差（`ActivationTrack` 11/11 样本被标红），于是加了值可信门槛——`ActivationTrack` 从 10 字段退到 7。这正是 §6 拒绝的那类糊法，被 audit 拦住了。

**② 原生导入路径材质接线：绑定 89.0% → 99.1%**
- `1017/1143`（上轮按位置）→ **`1120/1130 = 99.1%`**（13 个天空外壳剔除；含天空 1120/1143 = 98.0%）。策略：GO 名精确匹配（同名按整变换消歧）→ 位置+旋转+缩放(F3) → 位置(F3) → 最近邻 5cm，每节点只消费一次。未绑定 10 个是 `P_VolumetricFogBoxArea`（我们 dump 里没网格），已禁用。
- 材质：93 个自家材质（BakeryLit 1339 槽 + BakeryDecal 47 槽，84 albedo / 63 normal 加载成功）；1056/1140 节点按 `bakery.json` 的 atlas+rect 走 MPB（46 页，取自 `D:/tools/test/lma_rail/`）。
- 对比图 `out/p4/native_before_after.png`（三联）；同帧开关光贴图平均亮度 107.4→69.5、mean|Δ|=14.9%，证明光贴图通路是活的。
- **遗留**：`kind=terrain/water/cloud` 仍走 BakeryLit 通用分支（水面无透明、云是实心片）；66 个已绑定 renderer 在 `bakery.json` 里没有条目，平光；绑定几乎全靠 GO 名（1140 节点只有 966 个唯一变换，86 组碰撞，名字被规范化后变换键最多覆盖 85%）。

### ⑬ P5 水面着色器终于接上（2026-12-04 23:20）
- 现象：`M_C01_Station_Water_001/002` 明明 `kind=water`，构建后却绑在 `ExAstris/Triplanar` 上，水面是不透明青绿板。
- 根因：材质循环**末尾**那行 `m.shader = tex != null || tri == null ? shader : tri;` 对"没有 albedo"的水材质判成 `tri != null` → 覆盖掉前面 water 分支的选择（和贴花那次是同一行、同一种病）。
- 修法：把 `keepPick` 扩成 `it.alpha || kind∈{water,cloud,terrain}`，不让末尾覆盖动这些分支。
- 结果：直方图 `Triplanar=9→7`，**`ExAstris/Water=2` 首次出现**；出图 `tmp/cmp/ours_water_3.png` 里水面有菲涅尔过渡、能透出池底，不再是实心板。

### ⑭ P5 收口：原生路径水/云/地形着色器 + 无光贴图兜底（2026-12-05 10:25）
- **三个 kind 全部接上**（AR 工程 `NativeProbe.cs`）：`water 2 材质/15 renderer → ExAstris/Water`、`cloud 4/10 → ExAstris/Cloud`、`terrain 2/2 → BakeryLit + EXA_T4M`（`_Splat0..3` + `_Control` 全绑，`splatTex=8 splatMissing=0`）。
- **自检开关**：`EXA_KINDS=0` 回到 `BakeryLit=1339 BakeryDecal=47`（与上一轮逐字相同）——主线程已复跑确认，两个版本只差这一个变量。
- 效果：同机位整帧 `mean|Δ|=28.65/255 (11.2%)`；地形区亮度标准差 14.3→20.9（+46%）；水面 23.4→36.2（+55%，可看穿）；云单独对照 17.5%（硬边矩形片→软边云团）。
- **无光贴图 66→62**：4 个用同材质实测均值当 `_LMColor`（3 billboard + 1 plain）；62 个写明放弃原因（water 15 不吃 LM、light 17 自发光、cloud 10 unlit、terrain 2、plain 18 烘焙实例为 0）。"同 prefab 兄弟节点"走不通——dump 里没有层级信息。
- **遗留**：terrain 光贴图仍关（两座岛的 bakery rect 四种轴序都解成 1% 宽条，套上整岛变黑），需先解 terrain uv2↔LMA0/LMA19 映射；云不在主场景机位视锥内，只能单独对照。
- 坑：空 splat 被拼成 `".png"`、JsonUtility 读不了 ragged 数组（splat 必须正好 4 项）、相对 `EXA_OUT` 落到 Unity 工程目录、`_Control` 缺失时 shader 回退只画 Splat0（看起来"有草"易误判）。

### ⑮ P3 收尾：剩余 127 个哑巴类给出处置结论（2026-12-05 10:30）
不再当悬空 TODO。逐条对回 `tmp/cs_all`（7,322 类型）后的结论（`out/p3/dummy_disposition_final.md`）：
- **31 个：类型在 dump.cs 里查无** —— dump.cs 只含游戏类型的过滤产物，这 31 个根本不在里面。
- **39 个：基类是 `MonoBehaviour`（正常），但字段类型引用了 dump 里不存在的类型** —— 壳必须能编译，字段缺类型就编译不过。
- **29 个：dump 体里没有可解析的基类**（多半枚举/结构体或被裁剪）；**12 个：基类在 dump 里但基类自己也是 dummy**（链式阻塞）。
- 缺少的东西是整块命名空间：`DG`(DOTween)、`NodeCanvas.BehaviourTrees`、`GameBase`/`EntityBase` 家族的部分、`GamePlayTool.GamePlaySaveData` 等。
- **处置**：不再尝试补这 127 个，登记为"已知不可恢复"；要恢复需一份含上述程序集的完整 dump，届时 `merge_stubs.py --src <新目录> --apply` + `fix_compile.py` 可直接复用。还原现状 `cp -r tmp/scripts_bak/. <工程>/Assets/Scripts/`。
- **影响面**：127 个基本都是玩法/AI/谜题类，本区块的构建脚本只用几何/材质/光贴图 JSON，不挂这些组件；渲染相关的 `BakeryPointLight`/`BakeryLightMesh`/`HGPoiLoad`/`PVSManager`/`HLODPrefab` 都已在 91 个真壳里。

### ⑯ P5 平台构建首次成功（2026-12-05 10:35）
- 新增 `Assets/Editor/BuildPlayer.cs`（`ExAstris.BuildPlayer.Run`，`EXA_BUILD_DIR` 可改输出目录），打包 `Assets/Scenes/RailwayStation.unity`。
- 实测：`BuildPipeline.BuildPlayer` → **result=Succeeded, bytes=209,982,920（210 MB）, errors=0, warnings=0, time=17.0 s**；产物 `D:/tools/test/Build/ExAstrisStation.exe` + `ExAstrisStation_Data/`。
- 冒烟运行：进程启动、`<RI> Input initialized`、`UnloadTime 1.05 ms` 正常退出，**日志 0 个 Exception / 0 个 "shader not supported"**。
- 意义：P5 的"平台适配"第一次有**能跑的 Windows 包**，不再只是编辑器里出图。
- 注意：命令行里 `CreateDirectory '' failed` 是当前 shell 没有 cwd 的 Unity 老毛病，与包本身无关。

### ⑰ P5 运行期自检：抓到并修掉"包里丢着色器"（2026-12-05 10:45）
- 新增 `Assets/Scripts/PC/P5SelfTest.cs`（`[RuntimeInitializeOnLoadMethod]` 自举，无需改场景），在**打包后的 player** 里把实测值写进 `player.log`。
- 首次运行就抓到一个真问题：**`ExAstris/SkyPano found=False`** —— 只靠 `Shader.Find` 在运行时取的着色器没有资产引用它，**打包时被剥离**。也就是说上一版 210 MB 的包里天空盒是坏的，编辑器里看不出来。
- 修法：`Assets/Editor/PinShaders.cs` 给 9 个自定义着色器各建一个材质放 `Assets/Resources/Shaders/`（`LightmapScale` 未找到，缺 1）。重建后 `found=True supported=True` 全部通过。
- **安全区实测**（`SafeAreaFitter` 第一次被真正验证）：`safeArea=(0,0,1280,720)`、`panelRect=(-640,-360,1280,720)`、`anchorMin=(0,0) anchorMax=(1,1)`、`expectW/H=1` —— 与期望一致。
- 其它实测：`screen=1280x720 fullscreen=False dpi=144 mouse=True`、`camera=Main Camera fov=60`、`freefly=True`、30 帧内 0 Exception。
- 复现：`BuildPlayer.Run` → 跑 `D:/tools/test/Build/ExAstrisStation.exe -logFile player.log` → `grep "\[P5\]" player.log`。

### ⑱ 地形光贴图：查到"根本没被应用"，不是"解错"（2026-12-05 10:55）
- 数据事实（`D:/tools/test/bakery.json` + `rail_nodes2.json`）：
  - `MS_POI_RailwayStation_1_Terrain_001_01` → `Map_C01_POI_RailwayStation_1_Env_LMA0_final`，rect `[0.25293, 0.994141, 0.994141, 0.00293]`
  - `MS_POI_RailwayStation_1_Terrain_001_02` → `LMA19_final`，rect `[0.00293, 0.494141, 0.494141, 0.50293]`
  - 两个网格自身 uv2 都正常铺满 0..1（`u[0.014,0.986] v[0.017,0.980]` / `u[0.019,0.991] v[0.011,0.988]`）
- **rect 本身自相矛盾**：按 `(x,y,w,h)` 读，_01 的 `x+w=1.247>1`；按 `(sx,sy,ox,oy)` 读，`ox+sx=1.247>1`。四种排列没有一种能得到 0..1 内的合法矩形。
- **实测 A/B**：加 `EXA_TERRAINRECT`（1=强制 identity `(1,1,0,0)`，0=用 bakery 的 rect），同机位两版**逐像素差 0.00%**，地形山丘均值都是 `(138.3,154.5,93.8)`。
- **结论修正**：地形不是"光贴图解歪了"，而是**这两个节点根本没拿到 LM 映射**（`lmApplied` 里不含它们），所以 rect 怎么改都没反应。之前"整岛变黑"是原生路径（B 域）那边把 terrain 强行走 `_LMRect` 的结果，与主场景不是同一件事。
- **教训**：`render.sh` 在渲染失败时会把**上一次的 PNG** 复制成新名字，看起来像"四种排列完全一样"（md5 都相同）。批量 A/B 必须先确认时间戳或先 `rm` 输出。

### ⑲ 地形光贴图补充诊断（2026-12-05 11:00）——仍未闭环，但把范围收窄了
新增 `[RT2] terrainLM` 诊断行，实测：
```
terrainLM go=670340163654746057  hasEntry=True atlas=...LMA0_final  texLoaded=True
terrainLM go=-8357793068140847231 hasEntry=True atlas=...LMA19_final texLoaded=True
```
即**入口存在、图集能加载、MPB 也照常设置**，但 `EXA_TERRAINRECT=0/1` 两种 rect 渲出来逐像素相同（0.00%）。
说明差异在更下游被吃掉，候选：① `EXA_T4M` 分支把 albedo 换成 splat 混合后 LM 乘的位置；② 后续某个 pass（如 LMScale/后处理）覆盖了 MPB；③ 该网格实际渲染用的不是这两个材质。
**结论**：不是数据缺失、不是 rect 轴序，需要单独立项查 `ExAstrisBakeryLit.shader` 的 T4M × LM 组合，不阻塞 P1–P5 验收。

## 7. 复现命令

```bash
# 重导网格（改过 mesh_bin.py 后）
python work/mesh_bin_scene.py --nodes D:/tools/test/rail_nodes2.json --out D:/tools/test/meshes --textures D:/tools/test/tex

# 重建场景
EXA_BAKERY=1 "D:/tools/unity_dl/Unity 2020.3.45f1c1/Editor/Unity.exe" -batchmode -quit \
  -projectPath "D:/tools/test/scene/proj/ExportedProject" \
  -executeMethod BuildMapScene2.Run -logFile tmp/cmp/build.log

# 出 8 方向对比图
cd tmp/ref && ./render.sh sweep "-1089.189,-63.980,111.890" - 55 \
  EXA_YAWS=173,218,263,308,353,38,83,128 EXA_PITCH=-3

# 拼版
python tmp/ref/sheet.py tmp/cmp/sheet.png "yaw173=tmp/cmp/ours_sweep_1.png" ...
```

## 8. 关键脚本

| 脚本 | 用途 |
|---|---|
| `work/scene_dump2.py` | 解 prefab 层级 → `{w, wrot, wscale, mesh, mats, go}`，可 `--keep-assets` |
| `work/cubemap_export.py` | 解反射探针 Cubemap（6 面 ASTC + mip 链）→ 六面 PNG + equirect |
| `work/sky_pano.py` | 4 张户外探针 → 4096×2048 天空全景（`--gain 0.83,0.85,0.82` 才是装机参数） |
| `work/sky_export.py` | 一条命令重建全景并写 `tmp/sky/manifest.json`；`--check` 校验哈希 |
| `work/sky_hybrid.py` / `sky_hybrid2.py` / `sky_cliff.py` | 把探针地平线带拼成"崖壁背景板"的三次尝试（都不够干净，默认不启用） |
| `work/mesh_probe.py` / `mesh_export4.py` | TypeTree 驱动读 mesh 头与顶点流 |
| `work/mesh_bin.py` | 顶点流 → `EXMS` 格式（16 字节对齐、通道 0/1/4/5） |
| `work/mats_array.py` | 材质汇总，含 terrain splat/control 与 kind 透传 |
| `work/tex_export2.py` | ASTC 6×6 解码（**待加 4×4**） |
| `tmp/ref/verify_meshes.py` | 244 网格完整性校验 |
| `tmp/ref/floor_under.py` | 某点下方地板（二维覆盖 + y 区间） |
| `work/bnk_parse.py` | Wwise SoundBank → 事件名到媒体 ID（`out/p5/audio/event_map.json`） |
| `work/mats_shader.py` | 材质 → 原版着色器与关键字（`out/p5/shader_map.json`） |
| `work/recover_index.py` / `recover_show.py` / `recover_triage.py` | 按 RVA 取伪代码与反汇编、判 `halt_baddata` 桩 |
| `work/ttimp_ar.py` / `ttimp_compare.py` | 驱动 headless AssetRipper 并逐字段比对 TypeTree |
| `tmp/ref/dummy_report.py` | 列出仍为哑巴类的清单（`out/p3/dummy_classes.md`） |
| `tmp/ref/probe_mesh.py` / `chain2.py` | 单网格边界 / 真实层级链调试 |

---

## 9. 最终目标：P0–P7 计划（核心，不可删）

> 这是整个项目的最终目标定义与验收标准。上面第 1–8 节是铁路站区块的当前进度，属于 P4 的一部分；本节描述全局路线。
> 内容来自 2026-12-01 版本，状态标记可能已滞后，以第 1 节的实际进度为准。

### 0. 一页速览

| 阶段 | 状态 | 完成度 | 一句话 |
|---|---|---|---|
| **P0 定义** | ⚠️ 待补 | 0% | "1:1"到底指什么，还没落纸（本文第 1 节已起草，需你签字） |
| **P1 指纹侦察** | ✅ 完成 | 100% | Unity 2020.3.45f1 + IL2CPP + arm64，有 TPRT 加固 |
| **P2 资源解包** | ✅ 完成（M1 已做） | 95% | 19,500 个 bundle 全解，136.7 万文件 / 6.23 GB；身份/去重/来源/LFS 已补齐，见 `out/p2/` |
| **P3 代码还原** | 🟡 部分 | 50% | 签名 100%（dump.cs）、汇编 ~100%、伪代码 46%；无可编译空壳 |
| **P4 工程重建** | 🟡 起步（M3 已做） | 40% | TypeTree 覆盖 73.2% 的 MonoBehaviour 并已在 AssetRipper 里验证；仍缺空壳 C# 与批量导入 |
| **P5 平台适配** | ❌ 未开始 | 0% | .so→.dll 无法直接替换，见 6.2 |
| **P6 对齐验证** | 🟡 部分 | 20% | 有文件级 md5 校验，无场景截图 diff |
| **P7 打包** | ❌ 未开始 | 0% | 自用、脚本化 |

**总判断**：P1/P2 已经拿到别人做这个活儿最难拿的部分；P3 到了 IL2CPP 的上限；**P4 是分水岭**，成不成取决于 TypeTree 和 GUID 这两条链能否补上。

---

### 1. P0 定义（半天，必须先做）

这一步不做，后面每个阶段都会为"算不算完成"吵架。

### 1.1 "1:1"验收哪些内容

建议按这个粒度签字（打勾即生效）：

| 维度 | 1:1 的要求 | 允许的差异 | 现在的可行性 |
|---|---|---|---|
| 场景结构 | 墙、门、箱子、道路的**位置和尺寸**一致 | 网格精度、LOD 差异 | 高（有 Transform + 网格） |
| 美术观感 | 颜色、材质分区一致 | 光照/后处理/边缘光**允许不同** | 中（缺烘焙光照） |
| UI 布局 | 按钮、血条、字幕的**像素位置**一致 | 字体、动效曲线 | 高（有 RectTransform） |
| 动画 | 动作序列、帧时长一致 | 插值精度 | 低（曲线未解出） |
| 数值 | 攻击/防御/技能倍率**完全一致** | 随机数种子 | 高（数据表已解） |
| 存档 | 能读写原版存档格式 | — | 未知（未研究） |
| 逻辑 | 主流程能走通（进场景→对话→战斗） | 非核心玩法可以空 | 低（逻辑在机器码里） |

**建议的签字版本**（保守但可交付）：

> 1:1 = 场景结构、UI 布局、数值表三项一致；美术观感"同风格"；动画与逻辑允许简化；不要求存档互通。

### 1.2 目标平台

- [x] Windows x64 桌面
- [ ] 其它（Mac/Linux/移动端）——**不建议**，成本翻倍且无收益

### 1.3 要不要联机

- [x] **不联机**。原版有联网校验、账号、公告、热更新；复刻版一律砍掉。
- 影响：启动流程要改（跳过登录/热更），存档改本地。

### 1.4 使用范围

- [x] **仅自用**，不分发、不商用、不上架。
- 素材版权属鹰角网络，这条写进验收：**任何产出物不得公开发布**。

### 1.5 明确不做（写下来防止范围蔓延）

- 不做反作弊/风控绕过
- 不做服务端协议复刻
- 不做付费内容解锁
- 不做移动端
- 不做"像素级完全一致"

---

### 2. P1 指纹侦察（✅ 已完成，1 天）

### 2.1 结论

| 项 | 结论 |
|---|---|
| 包名 / 版本 | `com.hypergryph.exastris`，1.3.0 (versionCode 4) |
| 引擎 | **Unity 2020.3.45f1** |
| 脚本后端 | **IL2CPP**（无 Managed DLL，`libil2cpp.so` 113.9 MB） |
| CPU 架构 | **只有 arm64-v8a**（无 armeabi/x86_64） |
| 渲染管线 | **URP**（Universal RP 程序集齐全） |
| 音频 | **Wwise**（`libAkSoundEngine.so` + 11,068 个 .wem） |
| 加固 | 腾讯 **TPRT**（`libtprt.so`，约 24% 方法体运行时解密） |
| 风控/统计 | CrashSight、MSA OAID、Hypergryph 自有 SDK |
| Java 层 | 仅壳（2,362 个类），无游戏逻辑 |
| AssetBundle | `UnityFS` v8，未加密容器，但压缩是 **LZ4 变体** |
| 元数据 | `global-metadata.dat` **加密**（magic 替换 + 分块 XOR） |
| 热更新 | 自研下载器，`files_list.json` 驱动（31,289 条） |

### 2.2 风险评级

| 风险 | 等级 | 说明 |
|---|---|---|
| 无 x86_64 库 | 🔴 高 | 决定了"不能直接移植"，见 1.2 |
| TPRT 加固 | 🟠 中 | 已用内存 dump 绕过，但伪代码质量受损 |
| TypeTree 剥离 | 🔴 高 | P4 的头号障碍（MonoBehaviour 字段无法自动映射） |
| 烘焙光照 | 🟠 中 | 观感上限，无法恢复 |

### 2.3 产出

`out/il2cpp/stats.json`、`TECHNICAL.md` 第 1–8 节、`work/elf_dyn.py`（ELF 结构）、`work/arms64_xref.py`。

---

### 3. P2 资源解包（✅ 完成，M1 补课已做 2026-12-01）

### 3.1 已完成

| 项 | 数量 | 位置 |
|---|---|---|
| APK 原始包 | 1.34 GB | `raw/base.apk` |
| 热更新全量 | 4.9 GB / 12,335 文件 | `raw/files/` |
| AssetBundle | 19,500 个 | 热 12,274 + APK 7,226 |
| 解包产物 | **1,367,118 文件 / 6.23 GB**（+19,502 个 `.done/.skip` 标记 = 旧口径 1,386,620） | `out/assets/` |
| 音频 | 11,068 ogg / 864 MB | `out/media/ogg/` |
| 视频 | 29 个 / 455 MB | `out/media/video/` |
| 依赖图 | 19,493 bundle / 28,369 资产 / 14,414 依赖 | `out/catalog.json` |
| **对象级索引** | **19,500 bundle / 1,366,822 对象 / 61,180 container 资产 / 1,367,118 文件** | **`out/p2/exastris.sqlite`** |
| **对象级依赖** | 14,581 个 bundle 有外部引用，**134,148 条**已解析到具体 bundle | 同上 `dep` 表 |
| **去重** | 3,322 组 / 35,358 个重复文件 / **215.7 MB** 可回收 | `out/p2/dups.json` |
| **来源清单** | 19,500 个 bundle 全部对上 md5/size，**0 不符**；每文件一行 | `out/p2/files.tsv.gz`、`sources.json` |

完整性：`files_list.json` 31,289 条，下载态 12,303 条 md5 全对；"缺失"的 18,986 条全部命中 APK 内同名文件，**零缺失**。

### 3.2 M1 补课：四个缺口的处置（2026-12-01）

详见 `out/p2/README.md`。一句话版：

| 计划要求 | 现状 | 结论 |
|---|---|---|
| GUID 资产库 | `out/p2/exastris.sqlite` 的 `asset` 表给每个资产一个确定性 GUID（`md5("exastris:asset:"+路径小写)`） | ✅ 可查可用；**但不是原版 GUID**——包里 `FileIdentifier.guid` 实测 19,500 个 bundle 全是 16 个 0 字节，物理上不存在，见 README 4.1 |
| 去重 | 3,322 组 / 35,358 个文件 / 215.7 MB（json 95.6 MB + png 117.6 MB + raw 1.9 MB） | ✅ 已量化，`work/p2_dedup_apply.py --apply` 可硬链接回收 |
| 来源清单 | `files.tsv.gz` 一行一文件：路径 / bundle / 来源(hot\|apk) / pathID / 大小 / md5 / 重复指向；bundle 级 md5 对上 `files_list.json` | ✅ 完成，含热更新版本号与 APK sha256 |
| Git LFS | 已 `git init`，`.gitattributes` 覆盖全部二进制扩展名，`.gitignore` 默认排除 `raw/` 与 `out/assets/` | ✅ 规则与仓已建，见 `out/p2/GIT_LFS.md` |

另有一项新发现：**905 个资产路径出现在多个 bundle**（458 个内容不同），主要是 shader 按 LQ/MQ/HQ × TAAU 编译的 6 个画质档。裁决规则（热更新覆盖 APK）写在 `out/p2/conflicts.json`。

### 3.3 已知技术债

1. **AB 压缩是 LZ4 变体**：token 高低半字节互换（见 `work/exa_ab.py`）。标准 UnityPy 读不了，必须打补丁。
2. **447,800 个 `.raw` 转储**（占 1.39M 文件的三分之一）：说明大量对象因缺 TypeTree 解码失败，只留了原始字节。这批是 P4 的原料，不是垃圾。
3. **MonoBehaviour 头布局靠反推**：`m_Script` 的 pathID 在 offset 20（不是常见偏移），见 `work/sodecode.py`。
4. **GUID 是派生的**：与官方工程对不上（本来也对不上）。若将来跑 AssetRipper，它会自己生成一套，两边按 `asset_path` 对齐即可。
5. **导出用过的两个 `.skip` 是残留**：`ani_hero_04_scene_assisteyes.fbx.ab`、`p_itemmesh_um_prince.prefab.ab` 曾触发超时看门狗，后来都导出成功（10 / 812 文件），标记可删。
6. **`out/media/`（2.1 GB 音视频）未进本次索引**：结构与 AB 不同，需要时按同样方式补一份。

---

### 4. P3 代码还原（🟡 60%，M2 空壳 C# 已完成 2026-12-03）

### 4.1 已完成

| 项 | 数量 | 位置 |
|---|---|---|
| 类型签名 | 18,943 类 / 125,980 方法 / 103,533 字段 | `out/il2cpp/dump.cs`（25 MB / 63 万行） |
| 按程序集拆分 | 104 个 .cs | `out/il2cpp/assemblies/` |
| 方法地址 | 112,502 条 RVA | `out/il2cpp/methods.tsv` |
| 字符串常量 | 16,769 条（含中文） | `out/il2cpp/strings.txt` |
| 反汇编 | 112,501 个方法 / 215.9 MB | `out/il2cpp/disasm/` |
| 伪代码 | 83,271 函数，**干净 51,290（45.6%）** | `out/il2cpp/pseudo/` |

突破口（都已验证）：
- 元数据分块 XOR（`work/meta_decrypt.py`）
- TPRT 段从进程内存 dump（`work/dump_code.py`，需模拟器 root）
- Ghidra imageBase=0x100000 修正

### 4.2 与计划的差距

| 计划要求 | 现状 |
|---|---|
| Mono 反编译出接近源码 | N/A（本作是 IL2CPP） |
| dump.cs | ✅ 完成 |
| Cpp2IL | ❌ **不适用**：包内没有生成的 C++ 与 TypeTree |
| 可编译的空壳 C# | ✅ **已完成（M2，2026-12-03）**：7,734 类 / 0 编译错，实测 5,015 个 prefab 里 18,634 个组件 **只剩 61 个 MissingScript（0.3%）**，见 4.4 |
| 优先还原：启动/场景/UI/数值/存档/网络 | 🟡 只做了数值（数据对象 7,022 个全解） |

### 4.3 剩下能做的

1. **重点函数手翻**：从 `dump.cs` 挑 30–50 个关键方法（启动、伤害、存档），对着伪代码手写可读 C#。**这是唯一靠谱的"还原源码"方式**。
2. **伪代码 46%→65%（可选）**：换反编译器或调整 Ghidra 参数，投入产出比低。
3. **补 61 个剩余 MissingScript**（见 4.4）：多数是 AssetRipper 自己也认不出的类（占位 GUID `0000000deadbeef15deadf00d0000000`）。

### 4.4 M2 做了什么（2026-12-03，空壳 C#）

| 指标 | 结果 |
|---|---|
| 生成的类 | 7,734 个（`Assets/Stubs` 7,115 个辅助类型 + `Assets/Scripts` 376 个绑定类 + 243 个 AssetRipper 占位） |
| 编译 | Unity 2020.3.45f1c1 批处理 **0 error** |
| 组件绑定 | 5,015 个 prefab / 18,695 个 MonoBehaviour → **missing=61（0.3%）**，其余 18,634 个全部存活 |
| 字段值 | `HGCharLODGroup` 14 字段读到 12 个（`lodStatus=Valid` / `currentLodSwitchRuleType=InScene`）；`HGLodGroup` 读到 `priority=1`、`bounds=Center(0,3.8,1.4) Extents(3.8,1.9,16.6)` |

做法（脚本都在 `work/`，可复现）：

1. `work/cs_dump.py` 解析 `out/il2cpp/dump.cs` → `out/p2/cs/model.jsonl`（18,943 类型 / 104 程序集）。
2. `work/cs_gen2.py --all --exclude stems.txt --out <proj>/Assets/Stubs` 生成辅助类型（只发字段和基类，不发方法）。
3. `work/cs_gen2.py --placeholders <proj>/Assets/Scripts` 按 AssetRipper 占位文件**逐个原地改写 .cs、保留 .meta 的 GUID**——Unity 靠文件级 GUID 绑定 MonoScript，换掉 .meta 会让组件全变 Missing。
4. 编译 → `work/cs_prune.py <unity.log> <proj>/Assets` 删掉编译报错的字段行 → 重编译，循环到 0 错。
5. `Assets/Editor/CheckAllPrefabs.cs`（`-executeMethod CheckAllPrefabs.Run`）统计缺失组件。

踩过的坑：Unity 自带 Roslyn 可编译（`dotnet exec --roll-forward Major <Unity>/Data/Tools/Roslyn/csc.dll @rsp`，rsp 路径必须正斜杠），不需要 .NET SDK；`--placeholders` 模式必须给没有基类的类补 `: global::UnityEngine.MonoBehaviour`，否则组件仍判 Missing。

---

### 5. P4 工程重建（🟡 M3 73% + M2 组件绑定已完成，40%）

### 5.1 前提条件（缺一不可）

| 条件 | 现状 |
|---|---|
| Unity **2020.3.45f1**（版本必须精确一致） | ✅ 已装 `D:\tools\unity_dl\Unity 2020.3.45f1c1\Editor`（中国版 f1c1，能开 AssetRipper 工程） |
| AssetRipper（或 UABEA） | ✅ 2.0.0 → `D:\tools\AssetRipper\`（headless API 已跑通，见 `out/p2/tt/ASSETRIPPER_TEST.md`） |
| MonoBehaviour 的 TypeTree | 🟡 **已合成 734 类 / 144,004 个对象 = 73.2%（语义+模型修正+人工 override 版）**；覆盖率优先版 755 类 / 73.6%（`out/p2/tt/typetree.json` / `typetree_nosem.json`），见 5.4 |
| 空壳 C#（P3 产出） | ✅ **M2 已完成**：7,734 类编译 0 错，18,695 个组件只剩 61 个缺失（§4.4） |

### 5.2 步骤与卡点

1. 用 AssetRipper 导入 `out/assets` 与 `raw/files/Download/ab`；
   - **卡点**：没有 TypeTree，AssetRipper 读 MonoBehaviour 会失败 → 预制体上的脚本引用全丢。这是 P4 最致命的一环。
2. 用 `dump.cs` 生成同名同命名空间的空壳类，字段名逐字对齐；
3. 让 AssetRipper 用我们的 TypeTree 重读（需要把 `typetree.json` 转成 AssetRipper 认的格式）；
4. 目标状态：**能进场景、动画正常、逻辑为空**。

### 5.3 我们已有的桥接件（这是别人没有的优势）

- `work/mdata.py`：元数据模型（类型、字段、偏移全解）
- `work/tt_tree.py`：元数据 → 磁盘序列化布局（字段顺序、大小、对齐、泛型、枚举、静态过滤）
- `work/tt_fit3.py` / `tt_fit5.py` / `tt_samples.py`：用真实字节反推"到底序列化了哪些字段"
- `work/tt_decode.py`：按 typetree 把 `.raw` 解成 JSON（已能解出 HGLodGroup 的 LOD 距离与 prefab 路径）
- `out/il2cpp/dump.cs`：字段名/类型/顺序的唯一真相源

### 5.4 M3 做了什么（2026-12-02，详见 `out/p2/tt/README.md`）

1. **MonoScript 不需要 TypeTree 也能读**——实测布局 `[m_Name][m_ExecutionOrder][16B hash][m_ClassName][m_Namespace][m_AssemblyName]`，
   25,797 个全部解析，于是每个 MonoBehaviour 都能拿到类名+命名空间。
2. **元数据 → 字段布局**：基类在前、Unity 原生基类字段不序列化、`s_Foo` 视为静态、泛型实参从
   `Il2CppGenericClass.context.class_inst` 取、内置 Vector/Color/Bounds 等精确布局。
3. **用字节定"实际序列化了哪些"**：每类采样最多 8 种不同尺寸的真实对象，流式 DP 枚举"包含/跳过"，
   对全部样本取交集，打分优先"违规少、精确消费多、丢字段少"。
4. 抽样 150 个 bundle 的 4,229 个对象验证：**精确解码 72.4%**、尾部多余 0.4%、报错 1.5%、类未拟合 25.8%。
5. **语义校验（2026-12-02 下午）**：`work/tt_sem.py` 按字段类型打分（hard：非有限浮点 / 悬空 PPtr /
   非 UTF-8；soft：bool 越界、无符号为负、垃圾浮点、PPtr 目标类不符），`work/tt_fit6.py` 用它排序。
   结果：ok 类 755→**724**、对象覆盖 73.6%→**71.7%**、坏 PPtr 581→**387**。整块地图导出对照（358 个 MonoBehaviour）：
   有字段的 264→260、字段数 4,394→3,795、垃圾浮点 1→0。
   人工 override（`work/tt_overrides.json`，支持显式类型说明）攻下 `LocalizedText`(1,568) 与
   `HGDynamicLodGroup`(1,448)：元数据把泛型 `T text` 推导不出类型、`HGDynamicLod` 只落盘三个字段，
   这两处靠字节反推写死后全部样本字节精确，覆盖 71.7%→73.2%。
   同轮修掉两个序列化模型缺陷：委托字段（UnityAction 等）不序列化、UnityEvent 实为
   `PersistentCallGroup.m_Calls` 变长结构（`UnityEventBase` 里还有不落盘的 `m_Calls`，取错就全错）。
   两份产物并存：`typetree_unity.json`（语义版）/ `typetree_unity_nosem.json`（覆盖率优先）。
   已知未决：`Volume` 这类只有 1–2 个样本的小类仍会选中错误但"干净"的布局。
5. **翻译成 Unity 原生 TypeTree 节点流**（2026-12-02 下午）：`work/tt_to_unity.py` 产出
   `out/p2/tt/typetree_unity.json`，757 个类 / 21,415 个节点，形状是 AssetStudio/AssetsTools/AssetRipper
   交换的那种（`m_Type`/`m_Name`/`m_Level`/`m_MetaFlag`）。自检 `work/tt_verify_unity.py` 用节点流解码真实
   字节、与自家解码器逐字段对比：抽样 10 bundle / 48 对象 **47 个完全一致、0 个不一致、1 个越界 1 字节**。

**结论**：P4 的胜负手"能不能把 metadata 转成 AssetRipper 认的 TypeTree"**已经走通**——布局能算、
能用真实字节验证、能解码、能输出 Unity 节点流。**剩下的是真实导入验证**：本机没装 Unity 也没装
AssetRipper，`typetree_unity.json` 还没被任何导入器实际吃过；装上 AssetRipper 拿一个已知类导一次，
才算闭环。另有 26% 的类（UI.Text、SceneItemSpawnNode、DialogueTreeController、Timeline 那一批）还没拟合上。

### 5.5 M4 预览：角色工程（2026-12-03，能看见模型了）

- 注入：`assets/artres/characters` 1,337 个 bundle + `assets/res/prefabs/characters` 61 个 bundle（硬链接合并），AssetRipper 导出 **94 prefab / 274 Mesh / 253 Material / 220 贴图**。
- 工程：`D:\tools\test\chars\proj2\ExportedProject`，场景 `Assets/Scenes/Chars.unity`（脚本 `Assets/Editor/BuildCharScene.cs` 生成）。
- 结果：**209 个角色网格**平铺在场景里、可放大看细节；268 个材质改用内置 Standard shader（`Assets/Editor/FixMaterials.cs`），221 个接上原贴图 → 角色不再是品红，能看出配色与花纹。
- 已知问题：①导出 prefab 的 `m_Mesh` 全是 deadbeef 占位（跨 bundle 引用没被 AssetRipper 解析），所以**没用 prefab，而是直接从 Mesh 资产摆场景**；②仍有少量网格品红（材质名匹配不到）；③自定义卡通 shader 缺失，光照偏平，但这不影响几何与贴图。

---

### 6. P5 平台适配（❌ 未开始）

### 6.1 五项工作

| 项 | 内容 | 难度 |
|---|---|---|
| 输入映射 | 触屏 → 键鼠 | 低 |
| 分辨率/安全区 | UI 锚点适配 16:9 / 21:9 | 低 |
| Shader 变体 | 只有 GLES/Vulkan 变体，要重编 URP | 中 |
| 纹理压缩 | ASTC/ETC2 → BC7/DXT | 低（批量转） |
| 音频 | Wwise Android 库无 x64 版 | **高** |

### 6.2 硬约束（写在前面，别到 P5 才发现）

- `.so → .dll` **不能直接替换**：arm64 AOT 机器码没有对应 x64 版本，`libil2cpp.so` 不可能变成 `GameAssembly.dll`。P5 的"换 .dll"只有在"用 Unity 重新编译"的前提下才成立——也就是 P4 必须成功。
- Wwise：要么用 Wwise 重新生成 SoundBank，要么把 .wem 全转 ogg 换成 FMOD/内置 AudioSource（我们已经转了 11,068 个）。

---

### 7. P6 对齐验证（🟡 20%）

### 7.1 已有

- 文件级：31,289 条 md5 校验，零缺失
- 数据级：7,022 个数据对象解码 0 错误；台词 5,110 句命中（80%）
- 结构级：104 个程序集方法数多重集合完全一致

### 7.2 待建

| 项 | 做法 |
|---|---|
| 场景截图 diff | 模拟器截图 vs 重建版截图，逐场景做直方图/SSIM |
| 动画帧时长 | 从 AnimationClip 头信息抽，逐条对比 |
| UI 像素位置 | 从 RectTransform 导锚点，逐控件对比 |
| 存档互转 | 先逆向存档格式（未研究） |

---

### 8. P7 打包（❌ 未开始）

- 自用，不外发
- 全流程脚本化：`01_dump → 02_decrypt → 03_decompile → 04_data → 05_unity_build → 06_package`
- 每步留 hash 与耗时，保证可复现

---

### 9. 里程碑与工时

| 里程碑 | 内容 | 工期 | 依赖 |
|---|---|---|---|
| M0 | P0 定义签字 | 0.5 天 | 你 |
| M1 | P2 补 GUID 库 + 去重 + LFS | 3 天 | ✅ 已完成（2026-12-01，约 1 小时机时） |
| M2 | P3 生成空壳 C# 104 个程序集 | 2 天 | ✅ 2026-12-03 |
| M3 | **TypeTree 转换器**（P4 钥匙） | 3–5 天 | 🟡 2026-12-02 起 75.2% 可解码（147,787/196,716），导出 Unity 节点列表 735 类，实测导入通过 |
| M4 | Unity 工程导入 + 进场景 | 1–2 周 | 🟡 2026-12-03 约 60%：导入 ✅ / 组件 ✅ / 字段 ✅ / 角色 ✅ / 场景几何 67% / 贴图光照 ❌ |
| M5 | 核心数值接回 + 战斗可跑 | 2 周 | M4 |
| M6 | P5 适配 + P6 验证 | 2–4 周 | M5 |

**关键路径**：M3 → M4。M3 做不出来，P4 之后全部不成立。

---

### 10. 风险登记册（Top 5）

| # | 风险 | 影响 | 缓解 |
|---|---|---|---|
| 1 | TypeTree 转不出来 | P4 失败，只能停在"资产库+文档" | 先做 3–5 天的转换器原型，验证再投入 |
| 2 | Unity 版本不匹配 | 场景/预制体打不开 | 严格用 2020.3.45f1 |
| 3 | 伪代码质量不足 | 逻辑还原靠猜 | 只还原关键函数，其余用数据驱动 |
| 4 | 美术观感差距大 | 验收不过 | P0 里明确"观感同风格即可" |
| 5 | 工时超支 | 项目烂尾 | 按里程碑卡点，M3 不通过就止损 |

---

### 11. 现状资产索引

```
D:\Desktop\ExAstris\
├── raw\            base.apk(1.34G) / files\(4.9G 热更新) / apk_ab\(APK 内 AB)
├── out\            合计约 10.4 GB
│   ├── assets\     1,367,118 文件 / 6.23 GB（json 906,057 / raw 447,800 / png 11,370 / obj 1,267）
│   ├── media\      22,589 文件 / 2.10 GB（ogg 864MB / video 455MB / audio 876MB）
│   ├── il2cpp\     307 文件 / 0.61 GB（dump.cs / assemblies\ / disasm\ / pseudo\ / methods.tsv / strings.txt）
│   ├── gamedata\   27,218 文件 / 0.14 GB（so\ 7,022 / graphs\ 2,014 / dialogue\ / l10n\ 62 / skill\ 544）
│   ├── p2\         1.4 GB（exastris.sqlite 1.31G / files.tsv.gz 59M / assets.jsonl / dups / conflicts / README）
│   └── catalog.json
├── work\           全部脚本（见下）
├── HANDOVER.md     本文
└── TECHNICAL.md    18 节技术细节（更细）
```

关键脚本：

| 脚本 | 作用 |
|---|---|
| `work/exa_ab.py` | AB 解码（LZ4 半字节互换） |
| `work/meta_decrypt.py` | 元数据解密 |
| `work/mdata.py` | 元数据模型（类型/字段/偏移） |
| `work/sodecode.py` | MonoBehaviour 序列化解码 |
| `work/export.py` / `export_so.py` | 资产导出 / 数据对象导出 |
| `work/dump_graphs.py` / `build_dialogue2.py` | 图提取 / 台词排序 |
| `work/il2cpp_dump2.py` / `rva.py` / `disasm.py` | dump.cs / 地址表 / 反汇编 |
| `work/p2_scan.py` / `p2_build.py` | 全 bundle 身份扫描 / 汇总成 sqlite 索引 |
| `work/p2_query.py` / `p2_dups.py` / `p2_conflicts.py` / `p2_sources.py` | 查库 / 重复组 / 同名资产裁决 / 版本指纹 |
| `work/mdata.py` | IL2CPP 元数据读取（类型 / 字段 / 泛型 / 偏移） |
| `work/tt_tree.py` | 元数据 → 磁盘序列化布局（大小 / 对齐 / 静态过滤 / 内置 Unity 结构） |
| `work/tt_samples.py` / `tt_fit3.py` / `tt_fit5.py` / `tt_drop.py` / `tt_stream.py` | 采样 / 字节精确布局拟合 / 排列容忍 |
| `work/tt_links.py` | 跨 bundle 脚本引用（externals CAB → bundle）解析 |
| `work/tt_export.py` / `tt_decode.py` / `tt_decode_all.py` / `tt_cover.py` | 导出 typetree / 解码 .raw / 抽样验证 / 覆盖率 |
| `work/ghidra\*.java` | Ghidra 伪代码导出 |

---

### 12. 接下来 7 天做什么

| 天 | 任务 | 产出 |
|---|---|---|
| D1 | P0 定稿（你签字） | 验收清单 |
| D2 | 生成空壳 C#（104 程序集） | `out/shell/*.cs` |
| D3 | metadata → TypeTree JSON 转换器原型 | 🟡 已做：`out/p2/tt/typetree.json`（755 类 / 73.6%）＋ 解码器 |
| D4 | AssetRipper 试用 + 单场景导入 | 一个能打开的场景（还差 typetree 格式适配） |
| D5 | 失败分析 / 换方案 | 可行性结论 |
| D6 | P2 补 GUID 与去重 | ✅ 已提前完成：`out/p2/`（sqlite 索引 + 去重 + 来源清单 + LFS） |
| D7 | 写 M3 的验收报告 | ✅ 已写 `out/p2/tt/README.md`；继续或止损待定 |

---

### 13. 一句话

**P1、P2 已经赢了；P3 到顶了；P4 的钥匙是 TypeTree，没钥匙就只能停在"资产库 + 完整逆向文档"。**

---

