# 关键函数手翻索引（P3）

30 个方法，全部落在 `recovered/` 下，每个文件头含 `assembly / RVA / signature / source / confidence`。

**置信度分布：high 22 / medium 5 / low 3。**
**类别分布：存档读档 17 / 场景加载与 POI 5 / 数值 4 / 渲染与 LOD 4 / 伤害战斗 0（不可恢复，见文末）。**

源码只读自 `out/il2cpp/pseudo/*.c`（Ghidra）与 `out/il2cpp/disasm/*.asm`（arm64），按 RVA 定点抽取，没有整文件加载。
工具：`work/recover_index.py`（建索引）、`work/recover_scan.py`（按类/正则筛）、`work/recover_q.py`（批量查质量）、`work/recover_show.py`（按 RVA 打印伪代码+反汇编+callee 图例）、`work/recover_triage.py`（批量判 HALT-STUB）。

| 类别 | 类名.方法名 | RVA | 置信度 | 一句话作用 | 文件 |
|---|---|---|---|---|---|
| 存档/读档 | SaveDataCollection.ReadSave | 0x0287690C | high | 读档入口；失败后回退到临时存档并把它提升为正式档 | [save/SaveDataCollection.ReadSave.cs](save/SaveDataCollection.ReadSave.cs) |
| 存档/读档 | SaveDataCollection.InitReadStream | 0x02877370 | high | 整个 .save 一次性读进 MemoryStream，后续按模块切片 | [save/SaveDataCollection.InitReadStream.cs](save/SaveDataCollection.InitReadStream.cs) |
| 存档/读档 | SaveDataCollection.ReadObjFromStream | 0x02876F64 | high | 按 offset/length 切出子流 → zstd 解压 → Odin 反序列化 | [save/SaveDataCollection.ReadObjFromStream.cs](save/SaveDataCollection.ReadObjFromStream.cs) |
| 存档/读档 | SaveDataCollection.WriteObjToStream | 0x02877938 | low | 写模块的入口（含 ZstandardStream 包装），首个参数判别异常未解 | [save/SaveDataCollection.WriteObjToStream.cs](save/SaveDataCollection.WriteObjToStream.cs) |
| 存档/读档 | SaveDataCollection.Dispose | 0x02877318 | high | 直接转调 Reset | [save/SaveDataCollection.Dispose.cs](save/SaveDataCollection.Dispose.cs) |
| 存档/读档 | SaveDataCollection.Reset | 0x028763E4 | high | 清空模块字典、置空路径、关闭读流 | [save/SaveDataCollection.Reset.cs](save/SaveDataCollection.Reset.cs) |
| 存档/读档 | SaveDataCollection..ctor | 0x02877CB0 | medium | 构造两个 footer 对象 | [save/SaveDataCollection.ctor.cs](save/SaveDataCollection.ctor.cs) |
| 存档/读档 | SaveFileTail.Parse | 0x02876838 | high | 从文件尾反向读 30 字节 footer，再反序列化模块表 | [save/SaveFileTail.Parse.cs](save/SaveFileTail.Parse.cs) |
| 存档/读档 | SaveFileTail.Write | 0x0287A734 | high | 写模块表到文件尾并回填 headerLength | [save/SaveFileTail.Write.cs](save/SaveFileTail.Write.cs) |
| 存档/读档 | SaveFileTailLast.Parse | 0x0287648C | medium | 解析 30 字节尾部（version/useBinary/useCompression/fileSize/unixTime） | [save/SaveFileTailLast.Parse.cs](save/SaveFileTailLast.Parse.cs) |
| 存档/读档 | SaveFileTailLast.Write | 0x0287A864 | high | 按固定 30 字节顺序写出尾部，实测 34 个存档全匹配 | [save/SaveFileTailLast.Write.cs](save/SaveFileTailLast.Write.cs) |
| 存档/读档 | SaveFileTailLast..ctor | 0x02876004 | high | 新存档版本号 = SaveConfig.NewstSaveVersion(4)，默认 useBinary=true | [save/SaveFileTailLast.ctor.cs](save/SaveFileTailLast.ctor.cs) |
| 存档/读档 | ScenePlayerSaveData.set_pos | 0x01DA5E60 | high | 存档坐标 = SceneCoordinate.GetWorldPos(世界坐标) | [save/ScenePlayerSaveData.set_pos.cs](save/ScenePlayerSaveData.set_pos.cs) |
| 存档/读档 | ScenePlayerSaveData.get_pos | 0x01DA5F00 | high | 读出坐标 = GetScenePos(存档坐标) | [save/ScenePlayerSaveData.get_pos.cs](save/ScenePlayerSaveData.get_pos.cs) |
| 存档/读档 | SceneCoordinate.GetScenePos | 0x1DD18D0 | high | world = scene + s_worldOffset | [save/SceneCoordinate.GetScenePos.cs](save/SceneCoordinate.GetScenePos.cs) |
| 存档/读档 | SceneCoordinate.GetWorldPos | 0x1DD1984 | high | scene = world − s_worldOffset | [save/SceneCoordinate.GetWorldPos.cs](save/SceneCoordinate.GetWorldPos.cs) |
| 存档/读档 | SceneCoordinate.get_Offset | 0x1DD175C | high | 返回静态场景偏移 s_worldOffset | [save/SceneCoordinate.get_Offset.cs](save/SceneCoordinate.get_Offset.cs) |
| 场景加载/POI | HGPoi.UpdatePoi | 0x02EEB6F4 | high | 单 POI 判定：内含=Poi(1)、超距=None(0)、否则 Hlod(3) | [scene/HGPoi.UpdatePoi.cs](scene/HGPoi.UpdatePoi.cs) |
| 场景加载/POI | HGPoi.CalculateAllDistance | 0x02EEB924 | high | 加载期算 hlodDistance = |center| + chunkHlodDistance | [scene/HGPoi.CalculateAllDistance.cs](scene/HGPoi.CalculateAllDistance.cs) |
| 场景加载/POI | HGPoiManager.GetLoadUnloadPoi | 0x02EEC258 | high | 逐 POI 分派：Poi→载低模、Hlod→载 HLOD、None→全卸 | [scene/HGPoiManager.GetLoadUnloadPoi.cs](scene/HGPoiManager.GetLoadUnloadPoi.cs) |
| 场景加载/POI | SceneChangeParamManager.GetCurrentLodLevel | 0x01DCEEA4 | high | 返回 !IsInHQLODCases(this)（极性反的，易错） | [scene/SceneChangeParamManager.GetCurrentLodLevel.cs](scene/SceneChangeParamManager.GetCurrentLodLevel.cs) |
| 场景加载/POI | POISubEnvironment.SetEnvHLODShow | 0x01EB9518 | low | 负结果：UniTask 状态机，只有 prologue 可读 | [scene/POISubEnvironment.SetEnvHLODShow.cs](scene/POISubEnvironment.SetEnvHLODShow.cs) |
| 数值 | SundryTable.GetTableData | 0x02302FDC | high | 静态 Dictionary<uint,SundryTable> 查行，miss 返回 null | [numeric/SundryTable.GetTableData.cs](numeric/SundryTable.GetTableData.cs) |
| 数值 | SundryTable.get_defencePercentage | 0x02303258 | high | 纯静态 float 读取（static+0x20），无公式 | [numeric/SundryTable.get_defencePercentage.cs](numeric/SundryTable.get_defencePercentage.cs) |
| 数值 | SundryTable.get_Damage_Random | 0x02303CE8 | high | 纯静态 int 读取（static+0x54），无公式 | [numeric/SundryTable.get_Damage_Random.cs](numeric/SundryTable.get_Damage_Random.cs) |
| 数值 | SundryTableLoader.get_defenceLevelConstant | 0x01A621F8 | high | 纯静态 int 读取（Loader 自身 static+0x118） | [numeric/SundryTableLoader.get_defenceLevelConstant.cs](numeric/SundryTableLoader.get_defenceLevelConstant.cs) |
| 渲染/LOD | HGCharLODManager..cctor | 0x02EE2EB0 | medium | 静态常量：3.0f 距离预算、1、false | [render/HGCharLODManager.cctor.cs](render/HGCharLODManager.cctor.cs) |
| 渲染/LOD | HGCharLODManager._RecycleResource | 0x02EE25F4 | medium | 倒序遍历，累积距离 > 3.0 的角色 LOD 组被回收 | [render/HGCharLODManager._RecycleResource.cs](render/HGCharLODManager._RecycleResource.cs) |
| 渲染/LOD | HGLodGroupBase.LoadFromPath | 0x02EEAB5C | low | async 状态机；仅取到静态默认 0.5f / 0 | [render/HGLodGroupBase.LoadFromPath.cs](render/HGLodGroupBase.LoadFromPath.cs) |
| 渲染/LOD | BakeryLightProbeGroupData..ctor | 0x02A89C50 | medium | 光照探针体积 = 授权 OrientedBounds 按 padding 外扩后生成 | [render/BakeryLightProbeGroupData.ctor.cs](render/BakeryLightProbeGroupData.ctor.cs) |

## 为什么"伤害/战斗公式"是 0 个

不是没找，是这一层系统性不可读，四个方向都试过：

1. **伤害入口全是 stub / 无索引**：`DamageData.GetHashCode` 0x2DE0FE4、`DamageData.Equals` 0x2DE0F18 无伪代码无索引；`EntityComp_SceneCharacterLogicProxy.TakeSceneDamage` 0x1D2FF94 伪代码只剩 `halt_baddata()`，`ConsumeSceneDamage` 0x1D2FFFC 是纯 thunk（`thunk_EXT_FUN_ffffffffff8e8898`）。
2. **战斗主类没有可读体**：`BattleCharacterLogic.NotifyBeHit` 0x3242CBC、`PreSaveBeHitInfo` 0x326004C、`BeHitSkill` 0x3260604 在 pseudo 与 disasm 索引里都不存在；`BattleRoundCtrl._CheckSpecRound` 0x29BF600 的伪代码实际是 `halt_baddata()`（质量索引把它标成 OK 是误报，见下）。
3. **常量侧的证据指向"公式不在代码里"**：`defencePercentage`（float, static+0x20）、`Damage_Random`（int, static+0x54）、`defenceLevelConstant`（int, Loader static+0x118）全是**纯静态字段读取**，函数体内没有一次浮点运算。战斗数值来自配置表（`SundryTable` 一行行 Id/constant/parameter），代码只做查表与套用。
4. **质量索引不可靠**：约 36k 个标 OK 的伪代码里仍混有 `halt_baddata()` 桩（`HeroState.BuildNumericalAttrValue` 0x216DBE0、`CookingModule.GetAttributeBonusValue` 0x280DB50、`BattleRoundCtrl._CheckSpecRound` 0x29BF600 都是）。任何按索引批量取函数的流程都必须再过一遍 `halt_baddata` 检查——`work/recover_triage.py` 就是干这个的。

## 翻译时的三条通用注意

- **每个方法都有 iFix 热更前导**：`if (WrappersManagerImpl.IsPatched(patchId)) { var d = GetPatch(patchId); if (d == null) throw; d.DynamicInvoke(...); return; }`。每个方法有一个常量 patchId（本轮见到的：ReadSave=0x3bbe、InitReadStream=0x5ea3、ReadObjFromStream=0x3bcb、WriteObjToStream=0x5e9e、Reset=0x3bc0、Dispose=0x3bcc、SaveFileTail.Parse=0x3bc4、SaveFileTail.Write=0x5ea1、SaveFileTailLast.Parse=0x3bc1、SaveFileTailLast.Write=0x5ea2、HGPoi.UpdatePoi=0x1319、HGPoi.CalculateAllDistance=0x131a、HGPoiManager.GetLoadUnloadPoi=0xcff、GetCurrentLodLevel=0x7f1、SetEnvHLODShow=0x5c15、SundryTable.GetTableData=0x6b2d）。复刻时可以不实现。
- **伪代码里的调用目标 RVA = 真实 RVA + 0x100000**（disasm 里就写作 0x1XXXXXX）。`recover_show.py` 的 CALLEES 图例已按 `raw − 0x100000` 回退，能直接给出 `Class.Method`。
- **伪代码不保留参数类型**，常把 `this`/struct 参数搞错位（例：`HGPoi.UpdatePoi` 的伪代码签名有 4 个 `undefined8`，真实是 `(this, Vector3)`）。结构体字段偏移（0x10 起按 dump.cs 声明序）是**推算**，涉及结构体内存布局的都在文件里标了 `UNVERIFIED`。
