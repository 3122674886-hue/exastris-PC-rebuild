# P5 音频：Wwise 事件 → 媒体 ID → ogg 映射

一句话结论：**从 APK 里的 209 个 SoundBank 直接解析出 2,521 个事件，其中 1,637 个事件带有固定音频，落到 3,392 个媒体 ID 上；这 3,392 个媒体里有 3,390 个能对上可播放的 ogg（99.94%），只有 2 个文件在 APK 里根本不存在。** 事件级覆盖率 100%（每个“有固定音频”的事件都至少有一张 ogg）。

游戏代码里 `AkSoundEngine.PostEvent("Play_XXX", go)` 的事件名，现在可以直接查 [`event_map.json`](event_map.json) 拿到媒体 ID，再用 [`media_index.json`](media_index.json) 找到 ogg 路径。PC 版不需要 Wwise 运行时。

---

## 1. 数字总表

| 项目 | 数量 | 说明 |
| --- | --- | --- |
| SoundBank 文件 | **209** | 113 个 SFX + 48 Chinese + 48 Japanese，全部 BKHD version 140 |
| 解析失败的 bank | **0** | 209/209 成功 |
| HIRC 对象总数 | **14,151** | 含语言包重复（同一对象在 CN/JP 各一份） |
| Event 对象 | **2,521** | 与 `SoundbanksInfo.json` 的 2,521 完全一致 |
| Play Action(0x0403) | **2,032** | 另有 741 个 Stop(0x0102/0x0103) |
| 有固定音频的事件 | **1,637** | 事件名去重后写进 `event_map.json` |
| 事件→媒体 关系边 | **4,029** | 一个事件可以有多个候选（随机容器/分层） |
| 去重媒体 ID | **3,392** | 事件可达的全部媒体 |
| 其中能对上 ogg | **3,390** | 99.94%，见 §4 |
| 其中内嵌在 bank 里 | **2,883** | 2,670 个已导出并转码；213 个是 streaming 的 prefetch 头部副本 |
| 无固定音频的事件 | **884** | 741 个纯 Stop/State/Switch，其余是纯外部音源（对白） |
| 用到 External Source 的事件 | **38** | 播什么由代码传文件名，见 §4.2 |

HIRC 对象明细（`parse_report.json` 的 `objects` 字段）：

| 类型 | 名称 | 数量 | | 类型 | 名称 | 数量 |
| --- | --- | --- | --- | --- | --- | --- |
| 0x01 | Settings | 50 | | 0x0A | Music Segment | 208 |
| 0x02 | Sound | 4,089 | | 0x0B | Music Track | 331 |
| 0x03 | Action | 3,106 | | 0x0C | Music Switch | 8 |
| 0x04 | Event | 2,521 | | 0x0D | Music Playlist | 143 |
| 0x05 | Random/Sequence | 2,066 | | 0x0E | Attenuation | 143 |
| 0x06 | Switch Container | 118 | | 0x10 | Motion Bus | 14 |
| 0x07 | Actor-Mixer | 860 | | 0x11 | Motion FX | 183 |
| 0x08 | Audio Bus | 55 | | 0x12 | Effect | 21 |
| 0x09 | Blend Container | 233 | | 0x15 | Envelope | 2 |

Sound 对象的音源类型（`sound_plugin_census`）：PCM/Vorbis 3,884 个、Silence 40 个、External Source 165 个。

---

## 2. 产出文件

```
out/p5/audio/
├── event_map.json             # {事件名: [媒体ID, ...]}  —— 主产物，1,637 条
├── media_index.json           # 媒体ID → {是否内嵌, 所属bank, ogg 路径}  3,392 条
├── external_source_events.json# 38 个用到 External Source 的事件名
├── parse_report.json          # 全部统计 + 自检 + 失败项
├── ogg_embedded/              # 2,670 个从 bank DATA 里导出并转码的 ogg（144 MB）
│   └── _convert_failures.txt  # 转码失败清单（本次为空）
└── tools/bnk_conv.mjs         # 内嵌 wem → ogg 的转码脚本（ww2ogg-ts）
```

`event_map.json` 片段：

```json
{
 "Play_Music": [45, 71, 89, "...共 284 个候选"],
 "Play_FS_Walk_Run": ["...共 282 个候选"],
 "Play_2D_RS_Odr": [221042575, 230558850, 527395799, 984727522, 1068201527],
 "FMst_FMst_G_FoundPlayer": [852647271]
}
```

数量最大的几个事件都是“随机给一个”的容器：`Play_Music` 284 个、`Play_FS_Stairs` 282、`Play_FS_Walk_Run` 282、`Play_FS_Climb` 42、`Play_FS_Land` 36。播放时从列表里随机取（或按 Wwise 里的权重/switch 取，容器权重没有导出）。

---

## 3. 方法：bank 是怎么解出来的

解析器：[`work/bnk_parse.py`](../../../work/bnk_parse.py)（可复现，见 §5）。

### 3.1 容器结构

文件是一串 chunk：`[4字节tag][u32长度][payload]`。本游戏的 bank 只有 4 种 chunk：

| chunk | 内容 |
| --- | --- |
| `BKHD` | `u32 version(=140)` / `u32 bankID` / `u32 languageID` / … |
| `DIDX` | N × 12 字节：`u32 媒体ID / u32 偏移 / u32 长度`（偏移相对 `DATA`） |
| `DATA` | 媒体字节（内嵌 wem） |
| `HIRC` | `u32 对象数`，然后逐个 `[u8 类型][u32 body长度][body]` |

### 3.2 三种关键对象的字段偏移（body 起始为 0）

| 对象 | 布局 | 备注 |
| --- | --- | --- |
| Sound `0x02` | `id@0, pluginID@4, streamType@8, sourceID@9` | `sourceID` 就是 `.wem` 的 short ID |
| Action `0x03` | `id@0, actionType@4(u16), targetID@6` | `0x0403`=Play，`0x0102/0x0103`=Stop |
| Event `0x04` | `id@0, actionCount@4(u8), actionIDs@5…` | 逐条对得上 Action 的 id |
| Music Track `0x0B` | 没有子对象 ID，body 内嵌 `pluginID(0x0004xxxx)+streamType+sourceID` | 331/331 条轨道都能定位 |

`streamType`：0=内嵌、1=Prefetch（头部副本）、2=Streaming。

### 3.3 最难的一段：容器的子对象列表

Sound 和 Event 好办，**容器的子对象列表没有固定偏移**。原因很实在：`NodeBaseParams`（父对象、总线、FX、衰减、定位、状态参数）长度随对象配置变化，子列表前面还夹着变长的 playlist、switch 映射段。实测同一个 `Random/Sequence` 容器，count 字段出现在 body 偏移 **65**；`Switch` 容器出现在 **46**；`Blend` 在 **13**（父 ID）+ 后面；根本没法定一张表。

试过的、失败的路：按类型写死偏移 → 一半容器读错（把父 ID 或 playlist 当子对象列表）；只按 `DirectParentID` 反查父子 → 只能覆盖容器型子对象，Sound 的 parent 偏移还随 streamType 在 25/26 之间抖。

最后用的方案是**结构性扫描**：从 body 里逐字节找 `u32 v`，若 `1 ≤ v ≤ 300`、`q+4+4v` 不越界、且紧跟其后的 v 个 u32 **全部是本 bank 已解析出的对象 ID**、类型可做子对象、且不等于自己，就认定命中；多个候选取“子对象最多、列表结束最靠后”的那个（真正的子列表一定在各段参数之后）。这个判定与版本布局无关，靠两道外部证据校验：

1. **父 ID 一致性**：容器型对象自己的 `DirectParentID` 在固定偏移（`0x05/06/07/09`@13，`0x0A/0C/0D`@14），拿它跟“子对象自称的父”对账，本次 **3,333/3,334 = 99.97%** 一致（`parse_report.json` → `parent_consistency`）。
2. **SoundbanksInfo.json 对拍**：该文件里 183 个事件登记了 `ReferencedStreamedFiles`（streaming 媒体集合）。我们解析出的事件→媒体集合把这 183 个**全部**覆盖（183/183，多出来的是 JSON 没列的 bank 内嵌媒体）。这是最硬的一条：相当于用 Audiokinetic 自己的导出数据验证了整条 Event→Action→容器→Sound 链路。

期间修掉的三个真 bug（都写进注释了）：

- `CHILD_TYPES` 漏了 `0x0C Music Switch`，导致所有音乐事件解析出 0 个媒体；
- 把 209 个 bank 的对象 ID 拍平到一张全局表，**对象 ID 是 bank 局部的**，跨 bank 撞号后 `Play_CG_C00_TR_08_PV` 的 Sound 被别的 bank 的同号对象顶掉，媒体丢失；改成“先在所属 bank 内解析，找不到再查全局兜底”；
- `Sound.sourceID` 对所有 Sound 都当媒体 ID，其实 `pluginID=0x00650002` 是 External Source（运行时传文件名），`0x00080001` 是 Silence，这两个的 sourceID 是垃圾值。不分类的话事件表里会混进 148 个假媒体 ID。

### 3.4 名字从哪来

事件名不在 bank 的二进制里，在 APK 里同名的 `.txt`（Wwise 官方文本导出）：

```
Event	ID	Name			Wwise Object Path	Notes
	16572076	Play_XXX	...
In Memory Audio	ID	Name	Audio source file		Wwise Object Path
	381489234	BK_Global_Modal_Mn_Die_a	...
```

`Event` 段 → 事件 ID 对名字；`In Memory Audio` 段 → 内嵌媒体 ID 对名字（中文/日文 bank 里就是配音源文件名）。

---

## 4. 覆盖率与缺口（重要，别当成 100%）

### 4.1 媒体文件的三个来源

| 来源 | 数量 | 状态 |
| --- | --- | --- |
| `out/media/ogg/Android/<id>.ogg`（streaming，原本就有） | 720 | ✅ 直接命中 |
| `out/p5/audio/ogg_embedded/<id>.ogg`（本次从 bank DATA 导出 + ww2ogg-ts 转码） | 2,670 | ✅ 新增 |
| 语言包的 5,168(中) / 5,177(日) 个 `<对白行ID>.ogg` | 10,345 | ⚠️ **不属于 bank 媒体**，见 §4.2 |

### 4.2 两个必须知道的缺口

**(a) 中文/日文配音是 External Source，bank 里没有媒体 ID。**
这 10,345 个文件的名字是对白行 ID（如 `DLG_C02_UM_Main2007009_AskRedhood_007.ogg`），既不在任何 bank 的 `DIDX` 里，也不在 `SoundbanksInfo.json` 的 `StreamedFiles` 里（后者只有 720 SFX + 2 个语言 PV）。bank 里对应的是 165 个 `pluginID=0x00650002` 的 External Source 音源对象，`sourceID` 只是插件实例号。**哪个事件播哪句对白，是游戏代码在运行时把文件名传给 Wwise 的，光靠 bank 解不出来。** 本次把这类事件单独列在 `external_source_events.json`（38 个），PC 版要接配音必须再找一张“对白行 ID → 语音文件”的表（在剧情/对话数据里，不在音频包里）。

**(b) 2 个媒体在 APK 里根本不存在。**
`442999393`（Chinese）和 `728790965`（Japanese），来自 `S_CG_Train_01_GameOpenerCG.bnk`，`SoundbanksInfo.json` 里登记的路径是 `Voices/Chinese/CG/C00/DM02PV_CN_2CE66A1E.wem`，但 APK 的 11,068 个 `.wem` 里没有这两个文件（应该是没打进包）。事件 `Play_CG_C00_TR_08_PV` 会缺这一段。

### 4.3 884 个没有固定音频的事件

- 741 个是 Stop/StopAll 之类（Action 类型 `0x0102/0x0103`，本来就不发声）；
- 其余是 State/Switch 设置类，以及只走 External Source 的纯对白事件。

这些事件在 PC 版里对应的动作是“停止播放”或“设置状态”，不是播音频，所以没有媒体是正常的。

### 4.4 其它已知不确定点

- `parse_report.json` 里 `unresolved_targets = 7`：7 个 Action 引用的目标 ID 在 209 个 bank 里都不存在（悬空引用，示例 `0x0fd42ea2`、`0x24d0807d`）。不影响事件映射，只说明 bank 有残链。
- 容器权重/随机概率、Switch 映射、State 分组**没有导出**：`event_map.json` 只给“可能播的全部媒体”，运行时挑哪一个需要 PC 版自己定策略（随机是合理默认）。
- `213` 个内嵌条目其实是 streaming 媒体的头部副本（Prefetch），已按 `SoundbanksInfo.json` 的 `StreamedFiles` 识别并跳过，不重复转码。
- 事件名大小写、重名：`event_map.json` 的 key 是 bank 里的原始拼写，去重后 1,637 条；若两个 bank 有同名事件，媒体列表已合并。

---

## 5. 复现命令

都在仓库根目录 `D:\harnessworking\exastris` 执行，Python 用项目自带解释器：

```bash
PY="C:/Users/ASUS/.dsh/dsh-runtimes/dsh-primary-runtime/dependencies/python/python.exe"

# 1) 解析（直接从 APK 按名读，不解包整包；约 2 秒）
"$PY" work/bnk_parse.py --apk raw/base.apk --out out/p5/audio --check

# 2) （可选）把 bank 内嵌媒体导出成 .wem
"$PY" work/bnk_parse.py --apk raw/base.apk --out out/p5/audio --dump-media tmp/bnk_media

# 3) （可选）内嵌 wem → ogg，纯 JS，不需要 vgmstream/ffmpeg
node out/p5/audio/tools/bnk_conv.mjs tmp/bnk_media out/p5/audio/ogg_embedded

# 4) 带内嵌 ogg 再跑一次，得到 3,390/3,392 的命中率
"$PY" work/bnk_parse.py --apk raw/base.apk --out out/p5/audio --check
```

参数：`--apk`（默认 `raw/base.apk`）、`--out`（默认 `out/p5/audio`）、`--ogg-root`（可重复，默认 `out/media/ogg/Android` 与 `<out>/ogg_embedded`）、`--dump-media`、`--check`。只依赖 Python 标准库。

---

## 6. PC 版怎么用

```csharp
// 伪代码：事件名 → 媒体 ID → AudioClip
var map   = JsonUtility.FromJson<Dictionary<string, long[]>>(eventMapJson); // 需换支持 long 的解析器
var index = ...; // media_index.json: "1002686488" -> { "file": "out/p5/audio/ogg_embedded/1002686488.ogg" }

void PostEvent(string eventName, GameObject go) {
    if (!map.TryGetValue(eventName, out var ids) || ids.Length == 0) {
        // Stop 事件或纯外部音源事件：前者停播，后者走对白系统
        return;
    }
    var id = ids[Random.Range(0, ids.Length)];      // 容器权重未导出，随机是最接近的默认
    var src = go.GetComponent<AudioSource>() ?? go.AddComponent<AudioSource>();
    src.PlayOneShot(LoadClip(index[id.ToString()].file));
}
```

注意：

1. ogg 文件要放进 Unity 工程（`Assets/` 下）才会被导入成 `AudioClip`；运行时从磁盘读需要额外的 ogg 解码器。
2. `Play_Music` 这类事件有 284 个候选，真实 Wwise 里是 Playlist/Switch 决定的，PC 版要么随机、要么按场景手写覆盖表。
3. Stop 类事件在 `event_map.json` 里查不到，属于正常；需要停播时按 `go` 上的 AudioSource 直接 Stop。
4. 中文/日文配音走 §4.2 的外部音源，需要额外的对白表，不在这份映射里。

---

## 7. 自检结果（可直接核对）

| 检查 | 结果 |
| --- | --- |
| 209 个 bank 全部解析 | ✅ 0 失败 |
| Event 数与 Audiokinetic 导出对拍 | ✅ 2,521 = 2,521 |
| 183 个事件的 streaming 媒体集合对拍 | ✅ 183/183 全覆盖 |
| 容器父 ID 一致性 | ✅ 3,333/3,334（99.97%） |
| 每个“有固定音频”的事件至少有 1 张 ogg | ✅ 1,637/1,637 |
| 转码失败 | 0（`ogg_embedded/_convert_failures.txt` 为空） |
