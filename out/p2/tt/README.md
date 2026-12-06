# M3 · TypeTree 合成（2026-12-02）

游戏把 Unity 的 TypeTree 剥了，MonoBehaviour 只能存成 `.raw` 字节。这个阶段做的事：
**用 IL2CPP 元数据（`work/mem_meta/global-metadata.dat`）反推每个类的字段布局，并用真实字节验证**，
最后导出 `out/p2/tt/typetree.json`，配一个解码器把 `.raw` 变成可读 JSON。

不是猜出来的：每个类的布局都要**完整消费**若干个真实对象，多一个字节少一个字节都算不通过。

---

## 1. 结果（2026-12-02）

| 指标 | 数值 |
|---|---|
| MonoBehaviour 对象 | 196,716 |
| 脚本类 | 1,059 |
| 布局拟合成功（ok） | **755 类 / 144,660 对象 = 73.5%** |
| 导出到 typetree.json | **757 类 / 144,693 对象 = 73.6%** |
| 抽样验证（150 个 bundle，4,229 个对象） | 精确解码 **72.4%**、尾部多余 0.4%、解码报错 1.5%、类未拟合 25.8% |

剩下的 26%：

| 状态 | 对象 | 类 | 说明 |
|---|---|---|---|
| no_common_layout | 34,129 (17.3%) | 261 | 各样本之间找不到共同布局；最大的是 `UnityEngine.UI.Text` 3,522、`GamePlayTool.SceneItemSpawnNode` 3,096、`DialogueTreeController` 2,198 |
| empty | 14,207 (7.2%) | 26 | 类里没有任何可序列化字段，对象就是 32 字节头 |
| empty_mismatch | 3,161 (1.6%) | 8 | 以为空但字节多出来（LipAnimCurve、FaceClip 等 timeline 片段） |
| no_sample | 505 (0.3%) | 1 | `tl_c01_rs_08_dlgmeetmaster.playable.ab` 里的脚本引用坏掉，类名都拿不到 |

---

## 2. 怎么推出来的

### 2.1 先能读脚本指针

MonoBehaviour（classID 114）载荷头是固定的 32 字节：

```
@0  m_GameObject.fileID i32 | @4 m_GameObject.pathID i64 | @12 m_Enabled u8 + 3 pad
@16 m_Script.fileID i32     | @20 m_Script.pathID i64      | @28 m_Name string
```

`m_Script` 指向 MonoScript（classID 115），而 **MonoScript 不需要 TypeTree**，实测布局是：

```
[m_Name string][m_ExecutionOrder i32][16B hash][m_ClassName string][m_Namespace string][m_AssemblyName string]
```

字符串 4 字节长度前缀、不带 null 结尾、字段按 4 字节对齐。25,797 个 MonoScript 全部解析成功
（验证标准：消费字节数 == `byte_size`）。这样每个 MonoBehaviour 就有了类名+命名空间。

跨 bundle 的脚本引用（`script_file >= 1`）通过 `externals[script_file-1]` 的 CAB 名 → `cab` 表还原，
10,622 个全部解析到（`work/tt_links.py`）。

### 2.2 元数据 → 字段列表

`work/mdata.py` 读解密后的 metadata（18,943 类 / 103,533 字段），`work/tt_tree.py` 把它变成
"这个类在磁盘上长什么样"：

- 基类字段在前，Unity 原生基类（`UnityEngine.Object/Component/Behaviour/MonoBehaviour`）的字段不序列化；
- `bool` 1 字节、枚举按底层整型、`PPtr` 12 字节 / 对齐 4、`string` = 4 + len 再对齐 4、
  数组 = 4 + count × 元素、对象整体补到 4；
- `Vector2/3/4`、`Quaternion`、`Color`、`Color32`、`Rect`、`Bounds`、`LayerMask` 用内置精确布局；
- 泛型实例（`List<T>` 等）从 `Il2CppGenericClass` 的 `context.class_inst` 取实参
  （坑：`struct.unpack_from('<IQ')` 在 `<` 模式下不按 8 字节对齐，argv 会读到 +4，必须分成 `'<I'@0`、`'<Q'@8`）；
- 静态字段：IL2CPP 元数据把字段标志剥了，唯有靠命名约定 `s_Foo` 识别（Unity 的惯例），静态字段不序列化。

### 2.3 用真实字节定布局

元数据给的是"可能序列化哪些字段"，**实际序列化了哪些、什么顺序**要拿字节验证：

1. `work/tt_samples.py` 每类收集最多 14 个真实对象（按 size 去重，最多保留 8 种尺寸）。
   **尺寸多样性是关键**：HGLodGroup 40,102 个对象，早期只采到 332–724 字节的小变体，拟合出一个
   少 4 字节的错误布局，导出时 2,770/2,779 个对象报 `array length -2047278318 at 48`。
2. `work/tt_fit3.py` 用 `work/tt_stream.py` 的流式 DP：按样本实际字节消费字段（字符串/数组按读到
   的长度走），枚举"包含/跳过"组合；对同一类的多个样本取**交集**（真布局必须对所有实例成立）。
   打分 `(违规数, -精确消费的样本数, -保留字段数)` —— 最后一项目的是防止"把所有字段都丢掉"这种
   永远能通过的退化解。
3. 对仍无解的类，`work/tt_fit5.py` + `work/tt_drop.py::search_perm` 允许字段**迟到**几个位置
   （空列表会让两个 List 字段的顺序不可观测），补了 30 多个类。
4. 个别类用 `work/tt_overrides.json` 手工钉死字段顺序（`TreeBuilder.with_overrides`）。

### 2.4 导出与解码

```
work/tt_fit3.py   -> out/p2/tt/fit_report.json   （每类：状态 + 布局树）
work/tt_export.py -> out/p2/tt/typetree.json     （每类：size + 递归字段树 + 对象数）
work/tt_decode.py <bundle> [--class Name] [--out f.json]
work/tt_decode_all.py 150                        （抽样验证，给的是真实解码成功率）
work/tt_cover.py                                 （按对象数统计覆盖率）
```

`typetree.json` 的节点形如：

```json
{"name": "m_lods", "kind": "array", "size": 4, "align": 4,
 "elem": {"name": "HGLod", "kind": "struct", "size": 20, "align": 4,
          "fields": [{"name": "distance", "kind": "prim", "type": "float", ...},
                     {"name": "path", "kind": "string", ...}]}}
```

解码示例（`assets/res/maps/c00/chunks/c00_poi_accidentpoint.prefab.ab`，2,779 个 HGLodGroup 全部精确解码）：

```json
{"priority": 1, "storage": {"file": 0, "path": 0},
 "m_lods": [{"distance": 10.0,
             "path": "Assets/ArtRes/Env/C00/C00_CommonObject/SpeedTree/Grass/Prefab/LOD/P_C00_Grass_001_03_LOD0.prefab",
             "rendererMappingList": [0]}, ...],
 "bounds": {...}, "rendererProperties": [...]}
```

---

## 3. 转成 Unity TypeTree 节点列表（2026-12-02 下午）

`work/tt_to_unity.py` 把上面的字段树翻译成 Unity 自己的 TypeTree 节点流：

```
out/p2/tt/typetree_unity.json
{"Assembly-CSharp": {"GamePlayTool.WayPoint": [
  {"m_Type": "MonoBehaviour", "m_Name": "Base", "m_Level": 0, "m_MetaFlag": 16384},
  {"m_Type": "PPtr<GameObject>", "m_Name": "m_GameObject", "m_Level": 1, "m_MetaFlag": 0},
  ...
]}}
```

757 个类 / 21,415 个节点。节点结构（`m_Type` / `m_Name` / `m_Level` / `m_MetaFlag`）与
`pylibs/TypeTreeGeneratorAPI` 给出的原生结构一致，也就是 AssetStudio / AssetsTools /
AssetRipper 交换 TypeTree 用的那个形状。

转换规则：

| 自己的树 | Unity 节点 |
| --- | --- |
| `prim` | `int` / `unsigned int` / `SInt64` / `UInt64` / `SInt16` / `UInt16` / `UInt8` / `SInt8` / `char` / `float` / `double` |
| `pptr` | `PPtr<Object>` + `int m_FileID` + `SInt64 m_PathID` |
| `string` | `string` + `Array` + `int size` + `char data` |
| `array` | `vector` + `Array` + `int size` + 元素（名 `data`） |
| `struct` | 以类名为 `m_Type`，字段做子节点 |
| 需要补位 | 前一个节点置 `0x4000`（kAlignBytes），struct 尾部补到 4 也置 `0x4000` |

自检：`work/tt_verify_unity.py <bundle 数>` 用**节点流**解码真实字节，再和 `work/tt_decode.py`
（自己的树）逐字段对比。抽样 10 个 bundle / 48 个对象：**47 个完全一致，0 个不一致，1 个越界 1 字节**
（`EffectLevelController`，收尾少了 1 字节的补位）。这是目前能拿到的最强证据 —— 本机没有
Unity、没有 AssetRipper，无法做真实导入测试。

踩过的坑（都在脚本注释里）：

- 节点是**扁平列表**，父子关系只靠 `m_Level`；读的时候必须只收 `level+1` 的直接子节点，否则会把
  孙子节点当成子节点（第一版 531 个对象解错 530 个）。
- `0x4000`（kAlignBytes）的语义是「**读完这个节点**之后补到 4 字节」，不是「读之前对齐」。
- `string` / `vector` 自己也要带 `0x4000`：字符串和数组数据后面都要补到 4 字节，否则一个元素少 2 字节，
  整条流从那里开始错位（`footForward.y` 读出 0.0 而不是 -1.0 就是这个原因）。
- `bool` 在 TypeTree 里就是 `UInt8`，对比时要按真假比，不能按数值比。

尝试过但走不通的路：`TypeTreeGeneratorAPI.load_il2cpp(libil2cpp.so, global-metadata.dat)` —— 本作
`.so` 被 TPRT 加固，LibCpp2IL 直接报 `Fatal Exception initializing LibCpp2IL!`。另外本作 bundle
里连内置类（Transform/GameObject）的 TypeTree 都被剥掉了，拿不到参考样本。

---

## 4. 已知局限

1. **26% 的类没拟合上**，且集中在少数大类（UI.Text、SceneItemSpawnNode、DialogueTreeController、
   Timeline 的 AnimationTrack/GroupTrack/ActivationTrack）。这些类里普遍有「[Serializable] 类内联」
   和「UnityEvent」这种元数据里看不出序列化形态的东西，需要针对 Unity 的序列化规则补特例。
2. **单样本类**：只有一种尺寸的类，"能消费完"不代表布局正确（可能只是碰巧）。报告里有 `instances`
   字段可以筛。
3. `typetree.json` 是**我们自己的 schema**，不是 AssetRipper 认的格式；要喂给 AssetRipper/Unity
   还得再写一个转换层（下一步）。
4. 静态字段靠 `s_` 命名约定识别，违反约定的类会漏（目前未发现反例，但没有穷举验证）。
5. `tl_c01_rs_08_dlgmeetmaster.playable.ab` 的 505 个对象脚本引用本身坏了，拿不到类名。

---

## 4. 下一步（按性价比排序）

1. **装 AssetRipper 做真实导入验证**：`typetree_unity.json` 已经产出，但只在自家解码器里对过账；
   装好 AssetRipper 后拿一个已知类（比如 WayPoint / HGLodGroup）导一次，才算真验证。
2. **补 UI.Text 这类标准 Unity 类**：它们是公开源码的可查布局，手工钉 10–20 个就能拿回 ~8,000 个对象。
3. **UnityEvent / [Serializable] 内联规则**：一次性补规则，能覆盖 Timeline 那一批。
4. 覆盖率到 85% 左右再回头看 M2（空壳 C#）：两个产物要能对上同一个类名集合。

## 4. 语义校验（2026-12-02 下午）

字节精确消费只能证明"长度对上了"，不能证明"字段放对了"。典型反例：
`UnityEngine.Rendering.Volume` 的 60 字节对象，同时存在多个 5 字段布局都能精确消费，
其中一个把 `sharedProfile` 的 PPtr 位置读成 int、把尾部 12 字节读成 `m_InternalProfile`，
导出后出现 `m_PreviousPriority: -1491291.8` 这种垃圾浮点。

`work/tt_sem.py` 按字段类型解码并打分：

| 级别 | 判据 |
|---|---|
| hard | 浮点非有限；PPtr 的 pid 在目标文件里不存在（fileID=0 查本文件，>0 经 dep 表查被引用 bundle）；字符串不是合法 UTF-8 |
| soft | bool 不是 0/1；无符号整型为负；浮点 \|v\|>1e6 或 1e-30<\|v\|<1e-6；字符串含控制字符；PPtr 目标类与声明类型不符 |

`work/tt_fit6.py` = 流式求解 + 语义排序 `(hard, soft, 首个字段是否被跳过, -exact, -字段数)`。
"首个字段被跳过"作为第三关键字：Unity 的序列化字段是声明顺序的连续段，
丢掉开头字段比丢掉尾部运行时字段可疑得多。

**结果对比**（`work/tt_quality.py` 用两份报告各自的树解码同一批样本）：

| 指标 | 无语义（旧） | 有语义（新） |
|---|---|---|
| ok 类数 | 755 | 721 |
| 对象覆盖率 | 73.6% | 72.2% |
| 坏 PPtr 数 | 581 | 406 |
| 坏结尾数 | 978 | 1072 |

未解决的已知问题：
- `Volume` 只有 2 个 60 字节样本，语义分相同（PPtr 目标解析噪声），仍选到丢 `isGlobal/priority` 的布局；
  小类需要靠"字段必须是声明顺序前缀"这类更强先验，或人工 override。
- 35 个 'poor' 类（`AkRoomPortalEx` 1735 个对象等）hard>0 集中在 PPtr：这些 PPtr 的 pid
  在目标 bundle 里查不到，可能是死引用，也可能是布局仍错——需要逐类核对。

两份产物都保留：`typetree_unity.json`（语义版，默认）与 `typetree_unity_nosem.json`（覆盖率优先）。

## 5. 序列化模型的三个缺陷（2026-12-02 傍晚）

1. **委托字段不序列化**：`UnityAction` 之类的委托在 Unity 里从不写进文件，之前被当成 48 字节的内联
   struct，凡是带监听器的类都解不对。`tt_tree.py` 现在把 `System.Delegate/MulticastDelegate` 的派生类和
   `System.Object` 字段一律丢弃（`is_delegate()` / `DELEGATES`）。
2. **UnityEvent 是变长结构**：它的真实序列化形态是 `PersistentCallGroup.m_Calls`（int 数量 + 若干
   PersistentCall）。`UnityEventBase` 同时声明 `m_Calls`（运行时 InvokableCallList，不落盘）和
   `m_PersistentCalls`（落盘的那一个），取错字段会让每个带按钮事件的类全错。
3. **`UnityEngine.UI.Text` 这类仍然无解**：11 种尺寸（160–204）、每个样本各自有上千种合法布局，
   交集为空。逐个样本单独求解时解集能到 6 万条，说明"按字节定字段"在这个类上信息不足——
   它的父类链长（Graphic/MaskableGraphic/UIBehaviour）、且带大量运行时 PPtr（m_RectTransform、
   m_CanvasRenderer、m_Canvas、m_CachedMesh…）。`work/tt_prune.py` 试过在搜索阶段就按值合理性剪枝
   （bool 只能 0/1、字符串无控制字符、PPtr 的 fileID 越界即拒），解集能压到 400 条上限，
   但 Text 的 184 字节样本会被剪成 0 解，说明剪枝规则和真实数据有冲突，暂未接入拟合器。

最终数据（2026-12-02 收工）：

| 指标 | 无语义 | 语义（初版） | 语义 + 序列化模型修正 |
|---|---|---|---|
| ok 类 | 755 | 721 | **724** |
| 对象覆盖 | 73.6% | 72.2% | 71.7% |
| 坏 PPtr | 581 | 406 | **387** |
| 整块地图：有字段的 MB | 264 | 260 | 260 |
| 整块地图：字段总数 | 4,394 | 3,795 | 3,795 |
| 整块地图：垃圾浮点 | 1 | 0 | 0 |

## 6. 人工 override：字节说什么就是什么

拟合器在"字段类型标错"或"泛型参数丢失"的类上必然失败，因为搜索空间里没有正确答案。`work/tt_overrides.json`
允许直接写死某类的序列化字段顺序；条目可以是字段名（类型仍从元数据取），也可以是显式说明：

```json
"Localization.ILocalizeAndMono.LocalizedText": [
  {"name": "text", "type": "pptr", "cls": "UnityEngine.UI.Text"},
  "key",
  "maintainTextAlignment"
]
```

支持 `pptr` / `string` / `prim`(需 `cls`) / `array`(需 `elem`) / `struct`(需 `children`)。`work/tt_ov.py <Class> --hex`
用来先看字段表和载荷。

已攻克的大类：

| 类 | 对象数 | 关键发现 |
|---|---|---|
| `Localization.ILocalizeAndMono.LocalizedText` | 1,568 | 元数据里 `text` 是泛型 `T`，导出器拿不到类型；实际是 12 字节 PPtr，后续 `key` 字符串 + `maintainTextAlignment` |
| `HGDynamicLodGroup` | 1,448 | 元素类 `HGDynamicLod` 只序列化 `distance`/`path`/`skRenderers` 三个字段；外层顺序 currentLodIndex → m_lods → animator → bounds → useMinLodLevel → skRendererProperties → useCrossLink |

两个类的所有样本都做到字节精确（12/12、8/8），对象覆盖 71.7% → **73.2%**。

仍无解的两个大类（`SceneItemSpawnNode` 3,096、`DialogueTreeController` 2,198）问题相同：载荷里的字符串
落在元数据声明顺序之外的尾部，说明这些类的真实序列化顺序与 IL2CPP 元数据的声明顺序不一致（或中间夹了
我们没有元数据的字段），需要另找证据（例如对比官方 PC 版或从 UI 反推），不是改类型能解决的。

## 7. 三个仍未攻下的类（2026-12-02 深夜，证据留档）

**`UnityEngine.UI.Text`（3,522）**：11 个样本、8 种尺寸。三条样本的可见字符串都从 `@152` 开始、长度前缀在
`@148`（"Option A" 8 字符、"Sound DepartmentZ" 17 字符、"asdfknvjwdnfaaaaklajkNFV…" 47 字符）。
按 Unity UI 官方字段序（`m_Material`/`m_Color`/`m_RaycastTarget`/`m_RaycastPadding`/`m_Maskable`/
`m_OnCullStateChanged`/`m_MaskMaterial`/`m_ParentMask`/`m_FontData`/`m_Text`）推，`m_FontData` 应落在
`@96`（52 字节），但该处读出的 `m_FontSize` 为 0、`m_BestFit` 读到 2（bool 域），即前缀长度对不上：
全部候选字段加起来是 74 字节，实际前缀只有 64 字节——说明还有我们不知道的字段，或有字段其实不落盘。
`work/tt_text_scan.py` 在 64–130 之间扫过 FontData 的所有起点，没有任何一个起点能让 11 个样本同时合理。

**`SceneItemSpawnNode`（3,096）**：全部 200 字节。尾部三个字符串在 `@156/@168/@188`（长度 8/16/8，内容
"Terminus"、"UnityEngine.DMAT"、"FAKE_ASM"），而按元数据声明顺序这三个字符串应该在中间。按声明顺序
逐字段消费到 `@131` 就结束，还剩 69 字节无法解释；把字符串挪到尾部试过，也在 `replaceModelAfterInteract`
处崩（读到 8.8 亿的长度）。

**`NodeCanvas.DialogueTrees.DialogueTreeController`（2,198）**：全部 116 字节（84 字节载荷），
`_boundGraphSource` 按元数据是 76 字节结构体，12 + 76 = 88 > 84，光这一条就矛盾。

共同结论：这三类的字节与 IL2CPP 元数据的声明顺序**不一致**，靠改类型/调顺序救不回来。
下一步需要外部证据（官方 PC 版导出的 YAML、UI 结构反推、或游戏内存档格式），不是纯静态分析能解决的。

## Mesh（43）逐字节走位结果（2026-12-03 A1 第一步）

样本：`assets/artres/env/c01/c01_commonobject/object/meshes/ms_c01_pillar_001_lod0.fbx.ab`
里 `MS_C01_Pillar_001_LOD0`（3,476 字节、475 顶点、1,482 索引）。

| 偏移 | 字段 | 值 |
|---|---|---|
| 0 | m_Name | "MS_C01_Pillar_001_LOD0"（22 字符）→ 28 |
| 28 | m_SubMeshes.size | 1 |
| 32 | sub[0] | firstByte=0 indexCount=1482 vertexCount=475 |
| 56/68 | localAABB min/max | (0,1.14,0)/(0.28,1.14,0.28) → 80 |
| 80 | m_Shapes.m_VertexCount | 0 |
| 84 | m_Shapes.m_Channels.size | 0 |
| 88–120 | m_BindPose / m_BoneNameHashes / m_RootBoneNameHash / m_MeshCompression / m_IsReadable / m_KeepVertices / m_KeepIndices / m_IndexFormat | 全 0 |
| 124 | m_IndexBuffer.size | 2964 (=1482×2) |
| 128–3092 | 索引数据 | (0,1,2)(0,3,1)(0,4,1)… |
| 3092 | m_VertexData.m_VertexCount | 475 |
| 3096 | m_VertexData.m_Channels.size | 14 |
| 3100+ | 14×4 字节通道表 | (stream, offset, format, dim)，如 ch2=(1,8,1,4) 切线、ch4=(1,16,1,2) UV0 |

**结论**：与 Unity 2020.3.45 标准布局**逐字段吻合**，共用同一套结构；之前 `read_str out of bounds`
是读树实现的问题，不是格式被改。下一步用这些偏移写自己的 Mesh 解析器（不依赖 TypeTree），
直接产出顶点/三角形，再喂给 Unity。


---

## 5. 尾巴补齐（2026-12-04）

旧的 `tt_export.py` 只接受 `ok`/`weak`，把 `gap`（字段都对、只是对象尾部还有几个字节没拟合）整类丢掉。
现在把这类按「已知字段 + 不透明尾巴」导出，并且**尾巴靠实测决定**，不靠 fit_report 里那一个样本的 gap：

| 情况 | 处理 |
|---|---|
| 每个样本剩下的字节数都一样 | 固定长度尾巴 `raw` |
| 每个样本都能解，但剩余字节数不同（有多个尺寸变体） | 变量尾巴 `raw_rest`（吃到对象末尾） |
| 有样本连字段都解不出来 | 拒绝导出（布局属于别的变体，导出会解错） |
| 样本失败率 ≤20% | 导出并标 `gap_variant`，剩余的变体仍会解错 |
| `empty`（没有可序列化字段，载荷就是 32 字节头） | 导出为空字段树，本来就完全可解 |

`tt_decode.py` 增加了 `raw` / `raw_rest` 两种字段类型，`tt_export.py` 增加了尾巴一致性校验。

**结果（对象加权，196,211 个有类的 MonoBehaviour）**

| | 改前 | 改后 |
|---|---|---|
| 导出的类 | 757 | 889 |
| 覆盖对象 | 147,7xx（75.3%） | **176,481（89.9%）** |
| 仍未拟合 | 17.4% | **10.1%** |

剩余 10.1% 的构成：`poor` 8,178（字节消耗对但字段值不可信）、`no_solution` 6,578（搜索无解）、
`empty_mismatch` 1,786、以及 13 个尾部变体不一致的类（`UnityEngine.Timeline.ActivationTrack` 1,091、
`Entity_AISpawner_Member` 811 等，占比约 1.1%）。

下一步要进 10% 以内，得做**按尺寸变体分别拟合**（一个类导出多棵树，解码时按载荷长度挑），
而不是继续放宽接受条件——那 13 个类正是这个形状。


---

## 6. 语义再拟合：`tt_refit_plaus.py`（2026-12-04）

`tt_field_audit.py` 发现 15.3% 的样本里字段值不可能（float 位型被当 int 读等）。原因是拟合器只按
"字节数对得上"挑字段子集——`int UID` 和 `float samples` 都是 4 字节，它分不出来。

`work/tt_refit_plaus.py` 不改字节布局，只换一个提问方式：**在所有能精确吃掉样本的字段子集里，
挑"不可能的值最少"的那个**。只处理审计标红的类，并且只有严格更优时才替换（替换前仍要求
`hard==0 且 exact`，即字节消耗不变）。

| 指标 | 再拟合前 | 再拟合后 |
|---|---|---|
| 有问题的样本 | 15.3% | **10.4%** |
| 不干净的类 | 18.4% | **12.4%** |
| 完全干净的类 | 81.6% | **87.6%** |

第一遍修好 82 个类、去掉 22,199 个不可能值；把候选上限从 600 提到 3,000 再跑一遍只多修好 1 个类（10.5%→10.4%），说明**这条路已经饱和**。

**一个必须记住的教训**：脚本内部用 `tt_decode.decode_object`（对 dict 树）估当前分数，而候选打分用 `tt_sem.decode`（对 TypeNode 树）——两套解码器在嵌套 struct 上会分歧，所以第二遍内部报"改进 35 个类"，审计里只兑现了 1 个。**验收只认 `tt_field_audit.py` 的数字**，内部评分只能当筛选器。

**注意执行顺序**：`tt_export.py` 会从 `fit_report.json` 重建 `typetree.json`，**会把再拟合的结果冲掉**。
所以正确顺序是

```
python work/tt_export.py
python work/tt_refit_plaus.py --apply     # 必须在这之后
python work/tt_field_audit.py             # 验收
```

再拟合前的版本备份在 `tmp/typetree.preplaus.json`。
