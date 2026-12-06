
（上表按"应填值"分组，每组的名字即受影响材质全集；`来源属性` 是 `mats_full.json` 里该值的出处。）

**结论（事实）**：76 条灰里 **67 条应该是纯白**——即现在的 0.72/0.71/0.69 让这些材质的反照率被整体压暗约 28%，这不是"某几个材质错"，而是**全场景共用的默认色**泄漏。其余 9 条是带色 tint（烟 1.498 HDR、雾盒蓝 0.302/0.451/0.831 等）。

**补丁**

| # | 文件 : 行 | 改什么 | 影响面 | 验证 |
|---|---|---|---|---|
| B-2a（治本） | `work/mat_export.py:182` | 循环改为 `('_BaseColor0', '_BaseColor', '_Color', '_MainColor', '_TintColor', '_BaseCol', '_baseCol', '_Albedo0')`（顺序即优先级：`_BaseColor0` 是 MultiLayer/T4M 的层 0 染色，最具体）。 | 下次重导 176/全部材质时生效。 | 重导后 `materials.json` 里 `color == [0.72,0.71,0.69]` 的条数应为 0（除非原版真是灰）。 |
| B-2b（本次落地） | `D:\tools\test\materials_array.json`（76 行的 `r/g/b`） | 按上表逐组改值。建议写成一次性 patch 脚本（照 `tmp/cmp/patch_mats.py` 的形状，从 `mats_full.json` 读值、只改 `'0.72/0.71/0.69'` 命中项、写前备份 `materials_array.before_color.json`），不要手改。 | **76/176 材质**（43%），全部有真值来源（`DefaultMaterial` 不在其中）。 | 改后 `python tmp/audit/tex_mat/s3_fixes.py`，`color_fix` 列应全 0；出图对比：站房墙面/地面应整体提亮约 1/0.72。 |
| B-2c（提醒） | 同上 | `DefaultMaterial` 是唯一"真没有颜色来源"的（`m_SavedProperties` 全空），它的灰可以保留；本清单里它**不在** 76 条内（76 条全部有真值）。 | 1 个材质。 | — |

**风险（推断）**：67 个材质从 0.72 灰变成 1.0 白会**整体提亮**，可能打破现有 `tmp/cmp` 的亮度基线（`HANDOVER.md` §11.7 那套数字）。建议先在一张表上试、出对比图，再全量。

### 2.3 bug 3：`smooth` 找 `_Glossiness`，但原版只给 `_Roughness`

**事实（根因）**：`work/mat_export.py:190-191`
```python
for fname, field in (('_Metallic', 'metallic'), ('_Glossiness', 'smoothness'),
                     ('_Smoothness', 'smoothness')):
```
**没有 `_Roughness`**。而 176 个材质里 **`_Glossiness` 出现 0 次、`_Roughness` 出现 88 次**（`mats_full.json` 实测）→ 88 个全部落到 `mats_array.py:76` 的 `float(v.get('smoothness') or 0.35)`。
**事实（两套兜底）**：表里 `smooth` 分布 = 0.35×79、0.22×49（**49 条全是 `M_Rock_HLOD_*`**）、0.0×29、其它。0.22 是上一版 `mats_array.py` 的兜底（后被 `cliff_tune.py` 保留），0.35 是当前版兜底 ⇒ 印证"这张表是两次运行合并的产物"。
**事实（正确值）**：`1 - _Roughness`。反证：表里 5 条非 1.0 的已经对上了，正是按这个式子算的 —— `M_C00_BlackWall_001_01` `0.758`→表 0.242、`M_C00_Train_Inside_Floor_001_01` `0.630`→0.370、`M_C00_Train_Inside_Floor_001_01_Decal` `0.441`→0.559、`M_C00_Train_Outside_001_01` `0.864`→0.136、`M_C00_WhiteWall_001_01` `0.950`→0.050。`_Roughness=1.0` 占 71/88（Unity 里 1.0 = 全粗糙 = smooth 0），另有 9 条 `1.0` 在表里已经是 0.0（也对）。

**受影响清单（74 条，14 条已对）**：

