# P4 / TypeTree 导入闭环：AssetRipper 实测报告

日期：2026-12-04　执行环境：Windows，AssetRipper 2.0.0 (GUI.Free，headless)，Unity 2020.3.45f1c1

## 1. 结论

**通过（范围有限、有明确边界）。**

把 `out/p2/tt/typetree_unity.json` 注入 bundle 元数据后，AssetRipper 2.0.0 能按我们的树解析 MonoBehaviour，
导出的字段值与我们 `work/tt_decode.py` 用同一棵树解出的值**逐字段一致**：

| bundle | 类 | 对象数 | 字段数 | 不一致 | 说明 |
|---|---|---:|---:|---:|---|
| `assets/artres/env/c00/c00_poi_train/prefab/p_c00_pillar_001.prefab.ab` | HGLodGroup | 3 | 134 | **0** | 3 个 prefab 的 LOD 全部覆盖 |
| `assets/res/ui/panels/charactermainpanel.prefab.ab` | Localization.ILocalizeAndMono.LocalizedText | 45 | 135 | **0** | 只比该类 |
| 同上 | 全部已拟合类 | 157 | 952 | 18 | 18 条全部来自 2 个**树本身写错**的对象（见 §5.6），AssetRipper 也拒绝这两棵树 |
| `assets/res/prefabs/characters/bighan/p_ms_tpose_hero_05.prefab.ab` | 全部已拟合类 | 6 | 131 | **0** | 24 条因目标对象不在导出范围而跳过 |

合计 **166 个对象 / 1217 个字段**，其中 **1199 个字段逐值一致**，18 条不一致全部可归因于 P2 拟合错误
（AssetRipper 与自家解码器同时拒绝），不是导入器兼容性问题。

**关键结论：AssetRipper 2.0 没有“外部 TypeTree 输入”这一入口（`/openapi.json` 中无相关端点），
唯一可行的接法是像 `work/tt_inject2.py` 那样把节点流写回 bundle 元数据再交给它加载。这条链路已跑通，
说明我们的节点流在“真实导入器”眼里是合法且可消费的。**

## 2. 复现步骤（确切命令）

```bash
# 1) 起 headless AssetRipper（GUI 版没有别的 CLI）
"D:\tools\AssetRipper\AssetRipper.GUI.Free.exe" --headless --port 61785 --log-path D:\tools\test\p4inj\ar.log

# 2) 把我们的 TypeTree 注入 bundle（文件级 _enable_type_tree=True）
python work/tt_inject2.py <bundle 相对路径> D:/tools/test/p4inj/<name>.ab

# 3) 单文件 reset → load → export（AssetRipper 一次只保留最后一个 LoadFile）
python work/ttimp_ar.py run D:/tools/test/p4inj/<name>.ab D:/tools/test/p4proj/<proj>

# 4) 字段级比对（我方解码 vs 导出 YAML），出表 + JSON
python work/ttimp_compare.py \
  --bundle <bundle 相对路径> \
  --bundle-file D:/tools/test/p4inj/<name>.ab \
  --export D:/tools/test/p4proj/<proj> \
  [--class LocalizedText] \
  --table D:/tools/test/p4proj/<proj>.md --json D:/tools/test/p4proj/<proj>.json

# 5) 自检（节点流 vs 自家布局树，552 个样本对象）
python work/tt_verify_unity.py 12
```

AssetRipper 的 HTTP 接口（GUI 用的同一套）：`POST /Reset`、`POST /LoadFile`（form `Path`）、
`POST /Export/UnityProject`（form `Path`）；导出是异步的，`work/ttimp_ar.py` 靠 tail 日志里的
`Finished processing assets` / `Finished post-export` 判定完成。`GET /Collections/Count` 必须带 `?Path=`，否则 404。

产物：`<export>/ExportedProject/Assets/**/*.prefab`（Unity YAML）、`Assets/Scripts/Assembly-CSharp/<Class>.cs`
（空壳类，仅用于给 MonoBehaviour 一个 `m_Script` 目标）、`AuxiliaryFiles/path_id_map.json`。

## 3. 对照表

完整表见 `out/p3/tt_import/tables/`：

- `hglodgroup_pillar.md`：HGLodGroup 3 对象 / 134 字段（136 行）
- `localizedtext_charactermain.md`：LocalizedText 45 对象 / 135 字段（137 行）
- `charactermain_all.md`：charactermain 全类 157 对象 / 952 字段
- `hero_all.md`：hero 全类 6 对象 / 131 字段

### 3.1 HGLodGroup（`P_C00_Pillar_001`，26 字段，全部一致）

| 字段 | 我们解出的值 | AssetRipper 导出的值 | 一致 |
|---|---|---|---|
| `priority` | 1 | 1 | ✓ |
| `m_lods[0].distance` / `[1]` / `[2]` | 10 / 20 / 50 | 10 / 20 / 50 | ✓ |
| `m_lods[0].prefab`（PPtr 路径） | `assets/artres/.../p_c00_pillar_001_lod0.prefab` | 同一路径（解析为导出内的 prefab 对象） | ✓ |
| `m_lods[*].rendererMappingList` | `[0]`,`[0]`,`[0]` | `00000000`（十六进制） | ✓（编码差异，见 §4.1） |
| `bounds.m_Center` | `(-5.96e-08, 1.1348801, 3.28e-07)` | 同值 | ✓ |
| `bounds.m_Extent` | `(0.28403896, 1.1433527, 0.28403917)` | 同值 | ✓ |
| `useMinLodLevel` | True | 1 | ✓ |
| `rendererProperties[0].reflectionProbeUsage` / `shadowCastingMode` / `receiveShadows` | 3 / 1 / ... | 3 / 1 / ... | ✓ |
| `useCrossLink` | 1 | 1 | ✓ |
| `storageIdList` / `m_lightmapData.idList` / `scaleOffset` | 空 | 空 / `null` / `[]` | ✓ |

### 3.2 LocalizedText（45 个，字段仅 3 个）

| 字段 | 我们 | AssetRipper | 一致 |
|---|---|---|---|
| `text` | `#114`（PPtr→Text 组件） | `{fileID: …}`，同对象 | ✓ |
| `key` | `CharacterMainPanel_LabelNormal` | 同 | ✓ |
| `maintainTextAlignment` | True | 1/true | ✓ |

45 个对象的 `key` 全部逐字一致（`CharacterMainPanel_LabelNormal_2`、`CharacterMainPanel_LabelLight` 等），
说明 `string` 节点的长度前缀与对齐在真实导入器里读得对。

## 4. 导入器侧行为（不是缺陷，但影响判读）

1. **primitive 数组被渲染成十六进制字节串**：`List<int>` → `00000000`、`int[]` → `05000000f9ffffff...`、
   `List<byte>` → `010203`。用 Unity 原生 bundle（`D:/tools/test/p4ttyp/out/probe`）验证过，AssetRipper 对
   **自己生成**的 TypeTree 也这样渲染，所以这是它的 YAML 编码选择，值与我们的解码一致即可。
2. **path_id 全部重编号**：原始对象 id 是负数（如 `-6085496979155786480`），导出 YAML 的 anchor 变成
   `114724804207875695`；`AuxiliaryFiles/path_id_map.json` 只记 MonoScript，不解决对象映射。
   因此比对必须按 **GameObject 层级路径** 配对（`Root/Child[1]/Leaf[0]`）。
3. **外部引用**写成 `{fileID: 0, guid: 0000000deadbeef15deadf00d0000000, type: 2}`；
   这类引用（目标没被导出）在比对里标记为 skipped，不算不一致（hero 的 24 条即此）。
4. 一次 `/LoadFile` 只保留最后一个文件：连续加载多个 bundle 时只有最后一个生效（曾导致 charactermain/hero
   被 train chunk 顶掉），必须 `Reset → LoadFile → Export` 单文件循环。
5. 日志里的 `Unable to read MonoBehaviour Structure ... layout mismatched binary content` 是树与 payload
   长度/形状不符的证据；`read 32 bytes` 的是**未拟合类**的预期回退（32 字节头），其余都是可定位的树错误。

## 5. 发现的问题清单

### 5.1 `tt_to_unity.py` 节点标志与 Unity 不符（已修）

用 Unity 2020.3.45 现场构建探针工程 `D:\tools\test\p4ttyp`，导出它**亲生**的 TypeTree 作规范：

- `vector` 节点：Unity 用 `0x8000`（anyChildUsesAlignBytes），旧实现用 `0x4000`（alignBytes）。
- `Array` 子节点：prim 元素 `0x4000`，struct 元素 `0x8000`，string 元素 `0x8000|0x4000`；
  旧实现一律 `0x4000`。
- `size` / `data`：Unity 都写 `0x0`（prim），旧实现给 `0x41`。
- 结构体元素数组：`Array` 用 `0x8000`、`data` 用 `0x8000`，旧实现都把元素当 prim 处理。
- 缺少 `m_ByteSize`（prim 为真实字节数、PPtr 12、string/vector/struct 为 -1）与 `m_TypeFlags`（Array=1）。

修复：`work/tt_to_unity.py` 按上述规则重写 vector/array 分支并补 `m_ByteSize`/`m_TypeFlags`；
字符串仍保留原来能跑通的 `0x4000` 家族（Unity 探针里顶层 string 是 `0x88001/0x84001/0x80001`、
结构体内 string 是 `0x8000/0x4001/0x1`，两种编码 AssetRipper 都能读，改动收益不明、风险不小，故不动）。
旧产物备份为 `out/p2/tt/typetree_unity_prev.json`。

> 规模提醒：`typetree_unity.json` 实际是 **735 类 / 19,913 节点**；P2 README 里“757 类 / 21,415 节点”
> 指的是覆盖率优先版 `typetree_unity_nosem.json`（757/21,415），两处数字不是同一份文件，引用时别混用。

**验证（改前/改后等价，说明修复安全）**：
- 自检 `work/tt_verify_unity.py 12`：两版都是 `objects 552 / same 459 / diff 10 / tree_fail 83`；
- 重新注入 + AssetRipper 重导：charactermain `157/952/18`、pillar `3/134/0`，与改前完全一致。

### 5.2 `tt_verify_unity.py` 被新增的 `_enabled` 键打成全量 diff（已修）

`work/tt_decode.py` 的 `decode_object` 现在会输出 `_enabled`，而自检只把 `m_Enabled` 从节点侧剔除，
导致 552 个对象全部 `diff`（`._enabled: only in tree`）。已在 `work/tt_verify_unity.py` 里同步剔除，
自检恢复为 `same 459 / diff 10`。

### 5.3 `ttimp_yaml.py` 把十六进制串当整数（已修）

AssetRipper 的 `0000000001000000…` 以 `0` 开头、长度≥8，先被 `int()` 解析成 `0` 再丢前导零。
`ttimp_yaml` 中 hex 判定已提到 int 之前。

### 5.4 一个 SerializedFile 里可以有多个 asset / RectTransform 是 224（比对器适配）

- pillar bundle 里 5 个 prefab 共用一个 CAB：asset 必须按“根 GameObject”识别，不能按 SerializedFile。
- RectTransform 的 class_id 是 **224**（不是 4），且 TPK 的 Transform 树与该游戏 payload 对不上；
  `ttimp_compare.py` 里改用直接解析（`m_GameObject` 12 + quat 16 + pos 12 + scale 12 → 子节点数在 offset 52，
  children 每项 12 字节，`m_Father` 在 `56+12n+4`）。

### 5.5 `HGLodGroup` 等已验证类：无缺陷

3 个 prefab / 134 字段全对，含嵌套 `m_lods` 结构体数组、`bounds`、PPtr 路径、`rendererProperties`。

### 5.6 `HGCharLODGroup` 的拟合树是错的（未修，记录证据，交回 P2）

任务背景说它“已被 `tt_decode.py` 解出过字段值”，实测只对**空 lods** 的对象成立：

- 44 个实例中 **11 个（size ≤ 312 B，`lods` 为空）解码成功，33 个（size ≥ 392 B）全部失败**，
  首个错误都是 `string length 1702064961 at 56`（即把字符串内容当成了长度）。
- 手工按字节对 392 B 的对象（`.../hero_05_hq` 之外的 2-LOD 实例）得出真实布局：
  `lods[]` 元素是 `{bool isLODRendererValid; string _lodMeshPath; string _lodRendererName}`，
  即**没有内层 `lodMeshInfos` 数组**，且 `<lodRendererCache>k__BackingField`（PPtr）**没有序列化**。
  按此改正后 392 B 对象解码 **完全精确**（`_trailing=None`）。
- 但 ≥700 B 的对象仍失败（元素里似乎还有变体：某实例第 2 个元素前少了那个 4 字节前导），
  需要按真实 IL2CPP 字段表核对，不能靠试。

这三条差异（多一层数组 = 多 4 字节 count；多一个 PPtr = 多 12 字节；bool 前导是否存在）正是
“树与 payload 差 4 字节”的典型来源，也是 AssetRipper 报 `layout mismatched` 的同一原因。

### 5.7 其它已被导入器拒绝的树（P2 拟合问题，未修）

- `UI.Components.UIBind.UIBindBoolPlayUIAnimation`：2 个对象，18 个字段全部对不上。
  我方解码报 `string length 1600484449 at 68`，AssetRipper 也只导出头部 —— 两侧一致说明树错。
- `UnityEngine.UI.Image`：`Image` 的树整体多读 4 字节（`unpack_from requires 140 bytes ... buffer 136`），
  在 AssetRipper 侧同样回退成 32 字节头树。charactermain 里有几十个实例受影响。

这些不影响“导入器能消费我们的树”的结论，但直接影响 P4 的可用覆盖率，建议 P2 按
“解析失败即重拟合”的清单回炉。

## 6. 遗留问题

1. **AssetRipper 2.0 没有 TypeTree 输入 API**，只能走注入。若以后要“直接喂树”，得等它的新版本或改用
   AssetsTools.NET（本机未装）。本次没有换工具的原因：注入链路已能完成同样的验证，换工具不增加信息量。
2. **train chunk 的 HGLodGroup 在导出里整体缺失**（15 个 prefab / 358 个 MB，无 `m_lods`、无类桩），
   原因未查明；疑似对象来自 prefab instance、AssetRipper 没把它们当作 asset 导出。pillar 三个 prefab
   已验证，暂不影响结论。
3. **HGCharLODGroup 的深层布局**（§5.6）与 `Image`/`UIBindBoolPlayUIAnimation` 的树错误留给 P2。
4. 自检 `tree_fail 83/552`（15%）说明现有树里仍有一批类在自家解码器下就解不通；本报告的 18 条不一致
   只是其中在 charactermain 里恰好被比对到的部分。

## 7. 复现产物位置

- 注入后的 bundle：`D:/tools/test/p4inj/{pillar_v2,ui_charactermain_v2,hero_inj}.ab`
- AssetRipper 导出：`D:/tools/test/p4proj/{pillar2,cm2,hero}`
- 比对表：本目录 `tables/`；原始 JSON：`D:/tools/test/p4proj/{pillar_v2,cm_v2,hero_v2,cm2_loc}.json`
- 新脚本：`work/ttimp_ar.py`、`work/ttimp_compare.py`、`work/ttimp_yaml.py`、`work/ttimp_variant.py`
- 修改脚本：`work/tt_to_unity.py`（标志/ByteSize/TypeFlags）、`work/tt_verify_unity.py`（`_enabled` 剔除）、
  `work/tt_decode.py`（新增 `_enabled`）
