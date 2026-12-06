## 2026-12-05 22:45 IL2CPP 自定义属性表能读出来了：字段标志（含 static/const/NonSerialized）本来就藏在 `Il2CppType.attrs` 里；「哪些字段被序列化」可以从猜变成读 —— 但 261 个 `no_common_layout` 的主因不是属性缺失，是泛型实参、类元素数组和类型名注册表

**做了什么**（只读调研，未改动任何既有文件、未开 Unity、未 commit）

- 新建只读脚本 `D:\Desktop\ExAstris\tmp\audit\tt_attr\`：`attrlib.py`（`AttrMeta` 继承 `work/mdata.py` 的 `Meta`，补上 images / attributeData / attributeDataRange / 字段 flags / 按 image+token 查属性）、`p01`–`p25` 探针与统计脚本（清单见文末）。
- 数据源固定为 **`work/mem_meta/global-metadata.dat`（16,095,028 B，运行中进程内存 dump）**；`work/meta_dec/` 那份没再用。
- 真值：`out/p2/tt/typetree.json`（757 类 / 178,579 对象，`status=ok` 734 类 / 147,753 对象）、`out/p2/tt/fit_report_nosem.json`（Dec 2，755 ok / 261 `no_common_layout`）、`out/p2/exastris.sqlite` 表 `mb`（196,716 行，`cls/ns/bundle/path_id/size`）。
- 运行注意：UnityPy 直接开本作 bundle 会抛 `ValueError: Unknown compression! flag: 5`，必须先 `import exa_ab; exa_ab.install()`（`work/exa_ab.py` 的 token-nibble 交换 LZ4 补丁），之后正常。

**证据**

### 1. metadata header（version 24 / 24.1，`<62i` @ offset 8）

`sanity` 读出是 0（不是 `0xFAB11BAF`），`version=24`；其余表偏移/字节数/条目数实测：

| 表 | offset | size (B) | 条目数 = size/stride |
|---|---|---|---|
| stringLiteral | 0x000921bc | 3,585,796 | — |
| methods | 0x004655f8 | 4,031,360 | 125,980 × 32 |
| fields | 0x00a9732c | 1,242,396 | 103,533 × 12 |
| typeDefinitions | 0x00d01b38 | 1,666,984 | 18,943 × 88 |
| **images** | **0x00e98ae0** | **4,160** | **104 × 40** |
| fieldRefs | 0x00e9b520 | — | — |
| referencedAssemblies | 0x00e9bfd8 | — | — |
| **attributeData** | **0x00e9c968** | **485,196** | **40,433 × 12** |
| **attributeDataRange** | **0x00f130b4** | **206,780** | **51,695 × int32** |
| exportedTypeDefinitions | 0x00f584d8 | 4,700 | — |
| windowsRuntime* | — | 0 | 0（本作没有） |

这两张表**存在且完整**，`Il2CppCustomAttributeTypeRange { uint32 token; int32 start; int32 count; }` = 12 B。
（第一次读错是把 `H[44]` 当 images 偏移，`H[40]/H[41]` 才是；`H[44]` 是 fieldRefs。）

复现：

```bash
"C:/Users/ASUS/.dsh/dsh-runtimes/dsh-primary-runtime/dependencies/python/python.exe" \
  D:/Desktop/ExAstris/tmp/audit/tt_attr/p01_header.py
```

### 2. 属性范围怎么映射到具体字段（机制 + 证据，不是猜）

`Il2CppImageDefinition` 的实际 stride 是 **40 B**（不是 32），字段序：
`nameIndex, assemblyIndex, typeStart, typeCount, exportedTypeStart, exportedTypeCount, entryPointIndex, token, customAttributeStart, customAttributeCount`。

映射机制 = **先按 image 定位自定义属性块（`customAttributeStart`/`customAttributeCount`），再在块内按 token 二分查找**：

1. 104 个 image 的 `[customAttributeStart, +customAttributeCount)` 首尾相接、**0 处断裂**，末端正好 40,433（= attributeData 条目数）；
2. 每个 image 块内 token **严格递增，0 处非递增**（二分合法）；
3. 记录的 token 高字节分布：TypeDef 7,672 / **Field 9,423** / Method 19,174 / Param 3,115 / Event 4 / Property 941 / Assembly 104 —— 字段的 token 是 `0x04xxxxxx`；
4. `attributeDataRange` 的值不是句柄而是 **`Il2CppMetadataRegistration.types` 的索引**（57,101 项数组，实测取值 29,037–54,891，全部落在区间内），经 `Il2CppType` 解出 typedef 名 = 属性类名（357 个不同类型索引 / 315 个不同属性名，**0 个 `?` 未解析**）。

**token 是 per-assembly 的 Mono RID，跨程序集会重复**：40,433 条记录只有 25,769 个唯一 token，6,466 个 field token 有多于一个 owner。同一 token `0x0400002c` 在不同 image 分别是 `FixedBuffer` / `DebuggerBrowsable+CompilerGenerated` / `NativeName` / `SerializeField+NativeName` …。
→ **不带 image 直接 dict(token)→attrs 100% 错**；必须 `(image, token)`。

复现：`p07_blocks.py`（旧版按 `H[44]` 读 images，结论已由 `p10_img_stride.py` 用 `H[40]` 复核）、`p05_token_mech.py`、`p06_dups.py`、`p03_attr_interpret.py`。

### 3. 字段标志没丢：`Il2CppType.attrs` 就是 `FieldAttributes`

`Il2CppType { void* data; unsigned int attrs:16; type:8; num_mods:5; byref:1; pinned:1; }`，`work/mdata.py` 早就解出来了但一直丢着。103,533 个字段的实测：

| 标志 | 数量 |
|---|---|
| Public (0x6) | 66,585 |
| Private (0x1) | 32,278 |
| 其它可访问性 (0x2/0x3/0x4/0x5) | 4,670 |
| **Static (0x10)** | **48,252** |
| **Literal/const (0x40)** | **41,109** |
| **NotSerialized (0x80)** | **547** |
| 名字符合 `^s_[A-Z]` | **641**（其中 639 是 static） |

→ 旧 `work/tt_tree.py` 的 `STATIC_RE` 只认出 641 / 48,252 个静态字段，**约 4.76 万个静态字段一直被当成「可序列化实例字段」参与拟合候选**。

自定义属性实测（按记录数 / 唯一字段 token 数）：`UnityEngine.SerializeField` **3,082 / 1,739**、`CompilerGeneratedAttribute` 11,158、`TooltipAttribute` 927、`HideInInspector` 144、`FormerlySerializedAs` 39、`SerializeReference` 20、`NonSerialized` **0**（不序列化只写 flag，不写属性，符合 Unity 行为）。

属性不是被剥掉的：104 个 image 全部有属性记录。按 image 统计「非 public 且非 static/const 字段中有 `[SerializeField]` 的比例」：

| image | fields | 私有字段 | field 属性记录 | SER | SER/私有 |
|---|---|---|---|---|---|
| Assembly-CSharp.dll | 51,270 | 13,123 | 3,684 | 1,191 | 9.1% |
| mscorlib.dll | 6,466 | 2,872 | 139 | 0 | 0% |
| Unity.RenderPipelines.Universal.Runtime | 5,643 | 1,299 | 617 | 160 | 12.3% |
| ParadoxNotion.dll | 3,320 | 1,189 | 823 | 276 | 23.2% |
| UnityEngine.CoreModule | 2,613 | 507 | 250 | 45 | 8.9% |
| MagicaCloth.dll | 2,207 | 540 | 748 | 236 | 43.7% |
| Unity.TextMeshPro | 1,569 | 594 | 248 | 240 | 40.4% |
| UnityEngine.UI.dll | 803 | 447 | 224 | 195 | 43.6% |
| Unity.Timeline.dll | 312 | 149 | 102 | 82 | 55.0% |
| BrunoMikoski.AnimationSequencer | 152 | 131 | 91 | 87 | 66.4% |

游戏侧比例低是真实的（大量运行时私有字段本来就不序列化），不是抽取失败。

复现：`p11_flags.py`、`p24_attr_coverage.py`。

### 4. 硬验证：属性推出来的字段集 vs 755 类真值

规则（确定性，无搜索）：从 `typetree.json` 的类树取根类字段集合，规则 = 跳过 static / literal / `NotSerialized` / 类型不可序列化，保留 `(flags & 7) == 0x6`（public）**或** 属性含 `UnityEngine.SerializeField`。

| 指标 | 数值 |
|---|---|
| 可解析的 ok 类 | 733（`UnityEngine.Timeline.AudioTrack` 解析不到） |
| 拟合树字段总数 / 属性期望总数 / 交集 | 3,235 / 3,091 / 2,436 |
| **precision（拟合树里被属性认可的）** | **75.30%** |
| **recall（属性认为该有的被拟合树收进去的）** | **78.81%** |
| 字段表整类完全一致 | 414 / 733 ok（全库 457 / 894 = 51.1%） |

不一致的 1,454 条按「所有权 × 可见性 × 有无 SER」分类（ok 类）：

| 方向 | 可见性 | 有 SER | 条数 |
|---|---|---|---|
| 拟合有、属性没有 | private | 否 | **701** |
| 属性有、拟合没有 | public | 否 | 383 |
| 属性有、拟合没有 | private | 是 | 229 |
| 拟合有、属性没有 | other | 否 | 58 |
| 属性有、拟合没有 | other | 是 | 40 |
| 拟合有、属性没有 | public | 否 | 39 |
| 属性有、拟合没有 | public | 是 | 3 |

典型：`AkGameObj.rotationLimit`（private float 无属性）、`AK_NUM_LISTENERS`（flags `0x8051` = private+static+const）被拟合器当序列化字段。**这不是属性表错，是拟合器在字节层面「等价替换」**：插一个 8 B 的私有幻影字段、少一个有属性字段，总字节仍能对齐，所以 40,160 个对象照样能 byte-exact 拟合（HGLodGroup 就这么带上了 private 无属性的 `m_lightmapData`）。字段名会错位，Node 尺寸不变，对导出 TypeTree 无害，但**不能再用拟合出的字段集当真值**。

**字节充分性（最强独立证据）**：把属性推导出的**有序**字段列表直接顺序 consume（`work/tt_stream.py` 的 `consume` + `decode_header` 定起点），不搜索：

| 模式 | 样本精确吃完 | 整类全样本精确 |
|---|---|---|
| strict（public 或 SER，去 static/const/NS） | 2,625 样本 **65.7%** | **616 / 733 ok 类（84.0%）**，1,645 / 2,101 样本（78%） |
| flagsonly（只去 static/const/NS，不筛可见性） | 17.8% | 157 类 |

→ 「public 或 `[SerializeField]`」这条规则是对的：多留的私有字段会直接把字节吃过界。ok 类里还剩 117 个 strict 失败，见 §5 的三类根因（泛型/类数组/注册表），不是属性问题。

复现：`p12_validate.py`（输出 `validate_detail.json`）、`p13_mismatch.py`、`p14_sufficiency.py`。

### 5. 261 个 `no_common_layout`：采样问题只占少数

清单 = `out/p2/tt/fit_report_nosem.json` 里 `status == "no_common_layout"`。对象数/真实尺寸种类来自 sqlite `mb`（`count(*), count(distinct size)`）。

| 维度 | 类数 | 对象数 |
|---|---|---|
| 合计 | **261** | **34,129** |
| 引擎类 `UnityEngine.*` | 26 | 8,774 |
| 游戏自有类 | 235 | 25,355 |
| **全库只有一种 size（无从知道字段集，属采样/信息不足）** | **92** | **1,777** |
| 多种 size，采样已覆盖全部尺寸（**已证明与采样无关**） | 74 | 683 |
| 多种 size，采样少于实际尺寸种类（可扩样） | 95 | 31,669 |

- **采样不是主因**：population 级只读实验（`p19`，top-12 类、293 个 bundle、1,073 个真实对象）用属性定序表直接吃，结果 **exact 3 / 1,073 = 0.3%，short 1,070，long 0** —— 失败方向单一，全是「吃不够」。若只是采样尺寸少，应该出现「小样本能对上、大样本对不上」，实际是**每个尺寸都对不上**。只有 92 类（1,777 对象 = 5.2%）属「单一尺寸、无从知道字段集」的采样问题；更硬的是 **74 类（683 对象）采样已覆盖全部尺寸却仍然失败**，这 74 类可以完全排除采样因素。
- 尺寸分布极分散也与采样无关：`UnityEngine.UI.Text` 143 种 size、`AnimationTrack` 381 种、`ChatterDialogueTree` 536 种、`StrongDialogueTree` 453 种；这些 size 差异主要来自字符串长度，不是布局变体。

**按「一次也不搜索、用属性定序表直接吃」的失败原因分类**（`p25_blockers.py`，对象加权）：

| 阻塞因子 | 类数 | 对象数 |
|---|---|---|
| 无任何可检测阻塞（仍需逐类看） | 133 | 19,691 |
| 数组元素是 [Serializable] 类（polyarray 类型名串） | 53 | 9,614 |
| 泛型实参未替换（`T` / 开放泛型 / 泛型基类） | 36+28+31（重叠） | ~5,600 |
| 字段类型解析不出（`node=None`，`?<T>`、typeref） | 47 | 1,952 |
| `SerializeReference` | 0 | 0 |
| `struct` 泛型占位 | 0 | 0 |

四个 trace（`p23_trace.py`）把根因钉死：

1. **`UnityEngine.UI.Text`**（3,522 对象，143 尺寸）：strict 9 字段走到 152 / 156，delta=4，尾部 4 字节 `7ab5b4fa`；跨 40 个尺寸尾部只有 4 种取值（`7ab5b4fa`×20、`ffffffff`×9、`5a840190`×9、`84cd4d07`×2），不是逐对象数据 → 疑似打包/热更管线加的 4 字节 trailer（`crc32("UnityEngine.UI.Text")=0xc3c89190` 不匹配，未定性）。字段全表：`m_Material`(0x4)、`m_Color`/`m_RaycastTarget`/`m_RaycastPadding`/`m_Maskable`/`m_OnCullStateChanged`(SER)、`m_FontData`(SER struct 52，含游戏自加的 `m_CustomBestFit`)、`m_Text`(0x4 string)、`sourceChFontId`(0x6 public int)；正确丢弃 `m_textForGenerator`(0x4 protected string，无 SER)、`m_TempVerts`(0x21 private readonly)、`m_TextCache`/`m_TextCacheForLayout`（private TextGenerator，无属性）、`m_IsMaskingGraphic`(0x1)。
2. **`HGLodGroup`**（40,160）：10 字段在 `m_lods`（`List<HGLod>`，元素是类）直接 FAIL 12/12 —— Unity 对类元素数组会写类型名串，`tt_tree` 给的是普通 array。
3. **`Localization.ILocalizeAndMono.LocalizedText`**（1,568）：基类 `LocalizedTextComponent\`1`，字段 `text` 的类型是 `T`（node None）→ 泛型实参未替换。
4. **`Script.TimselinePlayable.BodyClip`**（639）：唯一字段 `behaviour` struct 40 B，19/19 对象 delta=4 恒定 → 内联 struct 少 4 字节（struct 内 private 无属性字段或版本差异）。
5. **`GamePlayTool.SceneItemSpawnNode`**（3,096）：22/22 字段全留，走到 135 / 200，delta=65，尾部 ASCII `_ASM` → SerializeReference / 类型名注册表尾巴。

**属性表单独能救多少**（`p16_rescue.py`，用旧样本 + 属性过滤候选跑既有 solver，只读）：NCL 只救回 **6 类 / 275 对象**（`Entity_Animal` 222、`HLODVolumeManager` 42、`NumberInput` 8、`BlackTailTimer` 1、`NexusCentralPillarManager` 1、`SkillWindForGrass` 1）。另有 251 类 / 33,838 对象 `no_solution`、4 类 / 16 `no_fields`。
注意：`p16` 用的候选表来自 Dec 2 的 `fit_report_nosem.json`，顺序不是声明顺序且含幻影字段（HGLodGroup 少 4 字节那个已修的先例），所以它对 ok 类的「回归」结果（579 救回 / 80 退步）**不能当成属性表有害的证据**，只能当成「旧候选表过期」的证据。

**结论**

- **成（问题 ①）**：attributeData / attributeDataRange 都在，偏移 `0x00e9c968`（485,196 B = 40,433 条）与 `0x00f130b4`（206,780 B = 51,695 项）；映射机制 = image 的 `customAttributeStart/Count` 定位块 + 块内 token 二分，链路 0 断裂、token 严格递增、末端精确对齐，机制已用证据钉死。加上 `Il2CppType.attrs` 里的 FieldAttributes（static 48,252 / const 41,109 / NotSerialized 547 / public 66,585），**「哪些字段可能被序列化」这件事已经从「猜」变成「读」**：候选从 12,339 降到 6,309（-48.9%），且不再依赖 `s_` 命名约定（旧约定漏了 47,611 个静态字段）。
- **一致率**：与 733 个 ok 类真值比，字段集 precision 75.30% / recall 78.81%；但「只读、不搜索、按属性顺序吃字节」能整类全样本精确复现 **616 / 733 = 84.0%** 的 ok 类，说明属性集在字节层面是充分且必要的。不一致主要来自拟合器为了 byte-exact 做的等价替换（701 个 private 无属性幻影字段），不是属性表缺失。
- **部分（问题 ②）**：261 类里只有 92 类 / 1,777 对象（5.2%）可以归到「采样尺寸单一」；169 类 / 32,352 对象是多尺寸，其中 74 类已采全所有尺寸仍失败，population 复测 0.3% 精确、100% 吃不够 → **采样扩展能救的是少数，且必须配合新机制**。主力阻塞是：类元素数组（53 类 / 9,614 对象）、泛型实参替换（~5,600 对象，含最大单类 LocalizedText 1,568）、类型名注册表尾巴（SceneItemSpawnNode 3,096）、Text 的 4 字节 trailer（3,522）。
- **这条路值不值得做**：**值得，但定位要改**——属性表的价值不是「直接救 261 类」（单独只救 275 对象 = 0.8%），而是①给 solver 一个**确定性候选集**（去掉 49% 噪声、去掉 47,611 个静态字段污染），让 755 类的回归稳定、让新类不必再靠 14 个样本碰运气；②作为**验证器**（属性列表吃不满 = 一定有未解析结构，可自动定位）。真正的救援要靠三个新机制 + 重采样。
- **能救回多少（估算，非实测）**：属性表接入 ≈ 275 对象（0.8%）；接入泛型实参替换再 +~5,000（总计 ~16%）；再解决类元素数组 polyarray + 类型名注册表 + Text trailer，乐观覆盖 60–70% = **20,000–24,000 对象**（其中 Text 3,522 + SceneItemSpawnNode 3,096 + DialogueTreeController 2,198 就占 8,816）。剩余 ~30% 是逐类长尾（单类 <400 对象）。
- **工作量**：属性/flags 接入 `tt_tree`（替换 `STATIC_RE`、用 attrs 判可见性、用 attributeData 判 SER）**1 天**；泛型实参替换（需要把 `Il2CppGenericInst` 的实参塞进 `T`）**3–4 天**；类元素数组编码 + 注册表（`_ASM` 尾巴）**3–5 天**（未知数最大）；按 size 重采样 + 重跑拟合 **1 天**；Text trailer 定性 **0.5 天**。合计约 **2 周**（单线程）。

**给别人留的坑**

- `Il2CppImageDefinition` 是 **40 B**，不是 32；旧探针按 `H[44]` 读 images 会得到 68 条垃圾（已修，`p10` 用 `H[40]` 复核）。
- 属性 token 是 **per-assembly** 的，跨 image 重复（6,466 个 field token 有多个 owner），查属性必须 `(image, token)`。
- 自定属性表里 **没有** `NonSerialized`（547 个字段只靠 `Il2CppType.attrs` 的 0x80 位识别）；只读属性表会漏。
- `fit_report_nosem.json`（Dec 2）的 `fields` 不是声明顺序，还含 static/const/NonSerialized 幻影（12,339 个候选里 164 const、302 NS、180 非 `s_` 静态），**不要再拿它当候选源**；要用就从 metadata 现算。
- 拟合成功的树里有 701 个字段是 private 无属性的「字节等价替换」（如 `AkGameObj.rotationLimit`、`AK_NUM_LISTENERS`、`HGLodGroup.m_lightmapData`），**不能当字段名真值**，只能当尺寸真值。
- `UnityEngine.UI.Text` 的 4 字节尾部仍未定性（4 种取值、非 crc32）；`SceneItemSpawnNode` 尾部是 `_ASM` 字符串；这两条没查完。
- population 复测脚本（`p19`）依赖 `exa_ab.install()`；不装补丁时 UnityPy 报 `Unknown compression! flag: 5`（不是文件坏）。

**下一步**

1. 把 `AttrMeta` 的三样东西接进 `work/tt_tree.py`：`Il2CppType.attrs` 判 static/const/NonSerialized、`(flags&7)==0x6 || SER` 定候选、按声明顺序出字段列表（**先不搜索**，直接顺序吃），在 755 类 ok 上复跑 `tt_fit3` 验证 84% 那条线，确认回归 0 退步。
2. 用属性候选 + 顺序解码重跑 261 类，把「吃不满」的类按 §5 的四类根因打标签，输出可执行的修复清单（每类标：泛型实参 / 类元素数组 / 注册表尾 / trailer / 纯长尾）。
3. 优先攻 `LocalizedText`（1,568 对象，单机制泛型实参替换就能吃下），拿它当泛型替换的样板；再攻 `HGLodGroup` 的 `m_lods` polyarray，作为类元素数组的样板。
4. 重采样：按 `size` 去重收集每类全部对象（现在 `work/tt_samples.py` 上限 14 对象 / 8 尺寸），只读地扩样，再评估 92 个单尺寸类是否其实有更多尺寸。

---

### 复现清单（全只读，输出都在 `tmp/audit/tt_attr/`）

```bash
PY="C:/Users/ASUS/.dsh/dsh-runtimes/dsh-primary-runtime/dependencies/python/python.exe"
cd /d/Desktop/ExAstris
$PY tmp/audit/tt_attr/p01_header.py          # header 表偏移/字节数/条目数
$PY tmp/audit/tt_attr/p03_attr_interpret.py   # 40,433 条记录的 token/start/count
$PY tmp/audit/tt_attr/p05_token_mech.py       # start 链连续性
$PY tmp/audit/tt_attr/p06_dups.py             # token 跨 image 重复
$PY tmp/audit/tt_attr/p10_img_stride.py       # image stride = 40, 链首尾相接
$PY tmp/audit/tt_attr/p11_flags.py            # Il2CppType.attrs 全量 flags 统计
$PY tmp/audit/tt_attr/p12_validate.py         # 与 typetree.json 的字段集一致率
$PY tmp/audit/tt_attr/p14_sufficiency.py      # 顺序 consume 的字节充分性
$PY tmp/audit/tt_attr/p15_ncl.py              # 261 类清单 + 尺寸统计 -> ncl_table.json
$PY tmp/audit/tt_attr/p16_rescue.py           # 属性候选 + 旧样本跑 solver
$PY tmp/audit/tt_attr/p19_population.py       # population 复测（需 exa_ab.install）
$PY tmp/audit/tt_attr/p23_trace.py "Text|UnityEngine.UI" 1
$PY tmp/audit/tt_attr/p24_attr_coverage.py    # 每个 image 的属性覆盖率
$PY tmp/audit/tt_attr/p25_blockers.py         # 261 类阻塞因子 + 候选收缩
```
