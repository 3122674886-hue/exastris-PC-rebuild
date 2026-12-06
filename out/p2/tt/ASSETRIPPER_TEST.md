# AssetRipper 真实导入测试（2026-12-02）

目的：验证 `out/p2/tt/typetree_unity.json` 能不能被真实导入器（AssetRipper）吃下，
也就是 M3 的"最后一公里"到底通不通。

## 环境

- AssetRipper **2.0.0**（`AssetRipper_win_x64.zip`，44,439,367 B），装在
  **`D:\tools\AssetRipper\`** —— 按要求不在工作区、不在 C 盘。
- 只有 GUI 可执行文件 `AssetRipper.GUI.Free.exe`，无独立 CLI；用
  `--headless --port 61785` 起本地 Web API，接口清单见 `GET /openapi.json`
  （`/LoadFile` `/LoadFolder` `/Export/UnityProject` `/Settings/Edit` `/Commands` …）。
- 测试用两个 bundle：
  - `assets/artres/env/c00/c00_poi_train/prefab/p_c00_pillar_001.prefab.ab`（含 HGLodGroup）
  - `assets/res/maps/c00/chunks/c00_poi_accidentpoint.prefab.ab`（含 WayPoint）

## 结果 A：原始 bundle —— 读不了

`POST /LoadFolder`（25 个 `.ab`）日志：

```
Import : Asset bundle 'p_c00_train_inside_002_01_lod2.prefab' has been found
...
Import : Files use the 'Unknown' scripting backend.
Import [Warning] : The game structure processor could not find any valid assets.
```

**原因**：本作 bundle 的数据块用非标准 LZ4 变体（block-info flag **5**，`lz4_swap`；
UnityPy 要 `exa_ab.install()` 打补丁才能解）。AssetRipper / AssetStudio / UABEA 都不认这个
变体，于是"找一个有效资产都没有"。

## 结果 B：重打包成标准压缩 —— 能读

`work/ar_repack.py`（UnityPy `bf.save(packer='none')`，即不压缩）重写同一个 bundle：

```
p_c00_pillar_001.prefab.ab:      2,064 -> 5,739 bytes (none)
c00_poi_accidentpoint.prefab.ab: 65,230,645 -> 97,365,625 bytes (none)
```

`POST /LoadFile` 后日志从 `Import` 一路走到 `Processing : Finished processing assets`，
`POST /Export/UnityProject` 产出了完整工程：

```
D:\tools\test\project2\ExportedProject\
  Assets\ArtRes\Env\C00\C00_POI_Train\Prefab\P_C00_Pillar_001.prefab   <- YAML
  Assets\Scripts\Assembly-CSharp\HGLodGroup.cs                          <- 占位类
  AuxiliaryFiles\path_id_map.json
  ProjectSettings\ProjectVersion.txt
```

说明：**对象图（GameObject / Transform / 组件挂接）是能完整还原的**，脚本关联也在
（`m_Script: {fileID: 11500000, guid: 37672cb9…}`）。

## 结果 C：MonoBehaviour 字段是空的 —— 正是 typetree 要补的洞

导出 YAML 里的 MonoBehaviour 只有头部，没有业务字段：

```yaml
--- !u!114 &114724804207875695
MonoBehaviour:
  m_GameObject: {fileID: 1709254077376921}
  m_Enabled: 1
  m_Script: {fileID: 11500000, guid: 37672cb906802f7d641ceffcaf6982a0, type: 3}
  m_Name:
  m_EditorClassIdentifier:
```

`HGLodGroup.cs` 是 AssetRipper 生成的占位类，注释里写明 "No dll files were provided to AssetRipper"。

## 为什么这一轮还没能喂进我们的 typetree

1. **AssetRipper 2.0 没有 typetree 输入口**：`/Settings/Edit` 字段只有
   `ScriptContentLevel / ScriptExportMode / ImageExportFormat …`，`/openapi.json` 里也没有
   "load typetree" / "type tree file" 之类端点。它的设计是"从游戏目录里自己找 dll 或 Cpp2IL 产物"。
2. **typetree 只能嵌在文件里**：SerializedFile 的"启用 typetree"是**文件级开关**，一旦打开，
   该文件里**每一种类型**都必须带 typetree —— 包括 Transform / GameObject / MeshRenderer 这些
   引擎类。我们目前只合成了 MonoBehaviour（classID 114）的树，
   `work/tt_inject.py` 试图只给 114 注入并保存，UnityPy 直接在 `SerializedType.write`
   （`pylibs/UnityPy/files/SerializedFile.py:189` `assert self.node is not None`）上崩掉。
3. 本机没有 Unity，拿不到引擎类的官方 typetree 当模板。

## 下一步（按可行性）

1. **把引擎类也合成出来**：`work/mem_meta/global-metadata.dat` 里有 18,943 个类型（含
   `UnityEngine.Transform` 等），我们的拟合器对它们同样适用；补齐后 `tt_inject.py` 才可能过
   `assert`，AssetRipper 才可能写出带字段的 YAML。
2. **或者走"文件级注入"**：自己写 SerializedFile 元数据段（类型表 + typetree blob + 对象偏移），
   不依赖 UnityPy 的保存路径。工作量大但可控，且不要求引擎类先补齐（只要 AssetRipper 容忍
   部分类型无树——需要实测）。
3. 无论哪条，**先重打包再测**：`work/ar_repack.py` 已是固定前置步骤（本作 bundle 的非标准压缩
   是硬门槛，不只是 typetree 的问题）。

## 复现步骤

```powershell
# 1. 起 AssetRipper（D 盘，headless，本地 Web API）
D:\tools\AssetRipper\AssetRipper.GUI.Free.exe --headless --port 61785 --log-path D:\tools\ar.log

# 2. 重打包
python work\ar_repack.py <bundle 相对路径> --out D:\tools\test\repacked

# 3. 载入 + 导出
curl -X POST --data-urlencode "Path=D:\tools\test\repacked\xxx.ab" http://127.0.0.1:61785/LoadFile
curl -X POST --data-urlencode "Path=D:\tools\test\project" http://127.0.0.1:61785/Export/UnityProject
```

---

# 结果 D（同日补）：注入 typetree 后，AssetRipper 真的写出了字段

关键发现：**UnityPy 自带 AssetRipper 的 TPK 类型树库**
（`pylibs/UnityPy/resources/lzma.tpk` + `UnityPy/helpers/Tpk.py::get_typetree_node(class_id, version)`），
能直接生成引擎类（GameObject / Transform / BoxCollider / …）的官方 TypeTree。
于是"文件级开关要求所有类型都有树"这个死结解开了：

- classID 114（MonoBehaviour）→ 用我们拟合的 `out/p2/tt/typetree_unity.json`
- 其它类型 → TPK 官方树

`work/tt_inject2.py` 实现注入，`ObjectReader.write` 对未解析对象原样拷回字节，
所以**只改元数据段，载荷不动**。

```
metadata rewritten: 8 types, 0 fell back to TPK, 16,523 bytes -> D:\tools\test\pillar_inj.ab
```

喂给 AssetRipper 后导出的 `P_C00_Pillar_001.prefab` 里，MonoBehaviour 不再是空壳：

```yaml
--- !u!114 &114724804207875695
MonoBehaviour:
  m_GameObject: {fileID: 1709254077376921}
  m_Enabled: 1
  m_Script: {fileID: 11500000, guid: 37672cb906802f7d641ceffcaf6982a0, type: 3}
  priority: 1
  m_overrideCastShadows: 0
  m_lods:
  - distance: 10
    path: Assets/ArtRes/Env/C00/C00_POI_Train/Prefab/LOD/P_C00_Pillar_001_LOD0.prefab
  - distance: 20
    path: .../P_C00_Pillar_001_LOD1.prefab
  - distance: 50
    path: .../P_C00_Pillar_001_LOD2.prefab
  bounds:
    m_Center: {x: -5.9604645E-08, y: 1.1348801, z: 3.2782555E-07}
    m_Extent: {x: 0.28403896, y: 1.1433527, z: 0.28403917}
  useMinLodLevel: 1
```

三点数字（LOD 距离 10/20/50、prefab 路径、包围盒）都对得上，说明拟合出的树是真实的序列化布局。

## 已知瑕疵

1. `rendererMappingList: 00000000` —— `List<int>` 被 AssetRipper 当十六进制字节串写出（UnityPy 自己读是 `[0,1,2,…]`）。数组元素节点的 `m_ByteSize`/对齐标记还要再看。
2. `Import [Error] : Read 52 but expected 56 for asset type BoxCollider. V: 2020.3.45f1` —— TPK 里 BoxCollider 的树与该版本有 4 字节偏差，引擎类树需要按本作实际尺寸校正（可用同样的"字节精确消费"方法验证）。
3. 只测了 1 个 bundle；地图 chunk（`c00_poi_accidentpoint` 解压后 97 MB）还没注入，内存要控制。

## 复现

```powershell
python work\ar_repack.py  <bundle> --out D:\tools\test\repacked       # 或
python work\tt_inject2.py <bundle> D:\tools\test\xxx.ab               # 注入 + 标准压缩一步到位
curl -X POST --data-urlencode "Path=D:\tools\test\xxx.ab" http://127.0.0.1:61785/LoadFile
curl -X POST --data-urlencode "Path=D:\tools\test\project" http://127.0.0.1:61785/Export/UnityProject
```

---

# 结果 E：整块地图（2,467 对象）注入并导出

bundle：`assets/res/maps/c00/chunks/c00_poi_train.prefab.ab`（4.8 MB，2,467 个对象）
注入结果：`metadata rewritten: 43 types, 34 fell back to TPK`

- 43 个 SerializedType 里有 34 个是**我们没拟合出布局**的 MonoBehaviour（`DialogueTreeController`、
  `SceneItemSpawnNode`、`NpcSpawnNode`、`SnapDownTool`、`CinemachinePipeline` …），只能退回 TPK 的
  MonoBehaviour 头部树（32 字节），这些对象在导出后没有业务字段。
- AssetRipper 导入时只报 **22 条解码错误**：`MeshCollider` 18、`BoxCollider` 4（"Read N but expected M"），
  其余对象全部走完 `Finished processing assets`。
- 导出（`D:\tools\test\proj_train\ExportedProject`）：218 个文件 / 15 个 prefab / 37 个脚本占位类；
  主 prefab `Assets/Res/Maps/C00/Chunks/C00_POI_Train.prefab`（525 KB）里有
  **269 GameObject + 269 Transform + 358 MonoBehaviour + 20 MeshRenderer**，其中 8 个 HGLodGroup 带真实字段。
- 同时也暴露出**拟合质量问题**：部分 HGLodGroup 变体解出 `m_PreviousPriority: -1491291.8` 这种垃圾浮点，
  说明"字节精确消费"能通过但字段语义错位；需要加数值合理性校验（PPtr 指向必须存在、浮点不能是垃圾值）。

## 结论

通道完全打通：**bundle → 注入 typetree → AssetRipper → 有数据的 Unity 工程**。
剩下的不是"能不能"，而是"质量与覆盖"：引擎类树的版本偏差（Collider 系）、未拟合类的回退、
以及个别类的字段错位。
