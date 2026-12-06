# 批量注入 + 真实导出（收口报告）

> 2026-12-02 · 目的：把「单包验证」推成「成批验证」，回答"73.2% 的树在 Unity 里到底能读出多少"

## 结论先说

| 指标 | 数字 |
|---|---|
| 注入的 bundle | **496 / 496**（`assets/res/ui/` 全部，11.2 MB） |
| 注入耗时 | 554 s（约 1.1 s/包，每包独立子进程） |
| 导出 prefab | **505** 个（524 个 YAML 文件） |
| MonoBehaviour 块 | 34,982 个 |
| **有真实字段的块** | **26,708（76.3%）** |
| 解出的字段总数 | **383,285** |
| 垃圾浮点（\|v\|>1e6 或 0<\|v\|<1e-6） | 22（占比 0.006%） |

也就是说：**四分之三的对象不再是从前那种"只有 m_Script 的空壳"，而是带真实数值的组件。**

样例（`Assets/ArtRes/UI/VX/CharacterPanel/vx_perk_icon.prefab`）：

```yaml
m_PreferredWidth: 46          # LayoutElement，真实布局数值
bindDataName: CharacterSystemTabIndex
_tabIndex: 2
_tabSelectedClipName: perk_in
_tabDeselectedClipName: perk_out
```

## 怎么跑的

```bash
# 1. 批量注入（每包一个子进程，避免内存膨胀）
python work/tt_batch.py --like "assets/res/ui/%" --out D:\tools\test\ui_ab

# 2. 真实导出（AssetRipper headless）
python work/ar_export.py D:\tools\test\ui_ab D:\tools\test\proj_ui --folder

# 3. 打分
python work/ar_score.py D:\tools\test\proj_ui\ExportedProject
```

## 这一轮修掉的三个真 bug（都卡在"批量"上）

1. **`ref_types` 没树**：`SerializedFile.save()` 在 version ≥ 20 时写的是 `self.ref_types`（class_id = -1 的占位条目），不是 `self.types`。只给 types 赋树 → `assert self.node is not None` 崩。修法：types + ref_types 都赋，占位条目复用同文件第一个 114 的树。
2. **占位条目缺类名**：`SerializedType.write()` 对 ref type 还要求 `m_ClassName / m_NameSpace / m_AssemblyName`。用 `mb` 表里的类名拆成命名空间 + 短名，程序集填 `Assembly-CSharp.dll`。
3. **未拟合类不该套 TPK 的 114 树**：TPK 的 MonoBehaviour 树期望 240–344 字节，而这类对象只有 32 字节头 → 导出报 `read 32 bytes, expected 280 bytes`。改成只解头部（GameObject/Enabled/Script/Name 四段，12 个节点）。

## 质量分层（必须知道）

- **726 个 ok 类里，有 204 个带 soft 违规**（bool 不是 0/1、浮点像垃圾、字符串异样）——字节刚好用完，但字段类型猜错了位。导出里能看到证据：某动画组件块出现 `m_hasStarted: 140`、`m_playStartTime: 2.1945856E-10`。
- 522 个类是"干净候选"（hard 0 / soft 0），76.3% 的字段基本来自这里。
- 22 个垃圾浮点是"数值检测"能抓到的；bool/枚举错位不会让它报警，所以真实可用比例**低于 76.3%，高于 50%**。

## 全量规模预估

- 注入后体积放大约 4.5 倍（11.2 MB → 50 MB）：19,500 包 / 5.12 GB → **约 23 GB**（D 盘剩余 877 GB，够）。
- 注入 1.1 s/包 → 全量约 **6 小时**；导出按这批比例约 1–2 小时。
- 建议按目录分批（`assets/res/ui` 已跑通；下一步 `assets/res/prefabs` 4,595 包，或 `assets/res/maps/c01` 762 包），每批导出后跑 `ar_score.py` 记一条基线。

## 已知限制

- 本批只验证了 UI 目录（类型偏 UI/布局），不代表地图/角色/特效。
- `ar_export.py` 用日志里的 `Finished processing assets` 判断完成，但 AssetRipper 之后还会写文件；真实完成标志是 `Finished post-export`（本批最后一次等待靠人工确认，下一步应改）。
- 导出的 `.cs` 还是空壳（`No dll files were provided`）；要能编译还得做 C# 骨架（M2）。

---

# 第二轮：角色与场景道具（`assets/res/prefabs/`）

| 指标 | UI 目录 | **prefabs 目录** |
|---|---|---|
| bundle | 496（11.2 MB） | **4,595（675 MB）** |
| 注入成功 | 496 / 496 | **4,595 / 4,595**（首轮 4,589 + 重试 6） |
| 注入耗时 | 554 s | **4,965 s（83 分钟）** |
| 注入后体积 | 50 MB | **1.4 GB** |
| 导出资产 | 851 | **23,582** |
| 导出 prefab | 505 | **5,016** |
| 导出体积 | 62 MB | **1.3 GB** |
| MonoBehaviour 块 | 34,982 | **33,785** |
| 带真实字段 | 26,708（76.3%） | **20,887（61.8%）** |
| 字段总数 | 383,285 | **1,601,975** |
| 垃圾浮点 | 22 | **4** |

预测 63.5%、实测 61.8%，误差来自 6 个需要重试的包和少量类名映射错位。

## 样例（都是真值，不是占位）

LOD 组件：

```yaml
m_lods:
- distance: 10
  path: Assets/ArtRes/Env/C00/C00_POI_AccidentPoint/Prefab/LOD/P_C00_Train_Inside_Damaged_002_01_LOD0.prefab
  rendererMappingList: 0000000001000000...   # 见下方说明
- distance: 20
- distance: 50
```

`rendererMappingList` 是 `List<int>`，AssetRipper 把它写成十六进制串（首轮已记录的渲染风格问题），UnityPy 读同一棵树得到 `[0,1,2,...]`，内容是对的。

## 为什么这一批比 UI 低 14 个点

`prefabs` 目录里 MonoBehaviour 最多的类：HGLodGroup 5,750（ok）、AnimationPlayableAsset 3,293（ok）、
CutSceneMsgMarker 1,573（poor）、AnimationTrack 1,359（ok）、GroupTrack 1,105（no_solution）、
ActivationPlayableAsset 1,060（empty）、ActivationTrack 950（no_solution）。Timeline 家族（GroupTrack /
ActivationTrack / BodyClip）合计两千多个无解，是主要拖累。

## 新增脚本行为（这一轮改的）

- `work/tt_inject2.py`：TPK 里查不到的 class_id（本轮出现过 `770532088` 这种非法值）不再让整包失败，退回
  12 节点的头部树，只解 `m_GameObject/m_Enabled/m_Script/m_Name`。
- `work/ar_export.py`：重写。①`POST` 的读超时视为「已发送」而不是失败（大包导出时服务端会 120 s 不回话）；
  ②导出请求没有产生日志活动就重试最多 3 次；③完成判定改成 `Finished post-export`。
