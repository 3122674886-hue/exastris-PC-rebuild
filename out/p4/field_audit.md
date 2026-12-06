# P4 字段级验证：发现了「字节对、语义错」的规模有多大（2026-12-04）

## 为什么要做这件事

`tt_fit6` 证明的是「某个字段子集能恰好吃掉这段字节」，`ttimp_compare` 证明的是
「我们的解码器和 AssetRipper 用同一棵树解出同样的值」。这两件事都**不证明**字段被赋给了正确的类型 ——
两边的解码器读同一棵错树，结果当然一致。

AssetRipper 导出的 prefab 上肉眼可见的例子：

```
NavMeshModifier 的 m_Size: {x: 0, y: 3E-45, z: 10}      # 3E-45 是 int 1 的浮点解读
Volume 的 m_PreviousLayer: 1073741824                    # 2^30，其实是合法 layer mask
BezierSpline 的 gizmoColor.r: 1E-45
```

## 新工具：`work/tt_field_audit.py`

对每个已导出的类，用真实样本解码，按**声明类型**做值域检查（不需要 AssetRipper）：

- `float` 字段出现反常数（`0 < |v| < 1e-30`）或 inf/nan
- `int` 字段出现 `|v| > 1e7` 且名字不像 mask/layer（浮点位型被当 int 读时就是这个形状）
- `Vector3`/`Color` 的分量出现反常数

## 全量结果（889 类 / 2,459 个样本）

| 指标 | 数值 |
|---|---|
| 有样本不合理的类 | **148 / 806 = 18.4%** |
| 不合理的样本 | **375 / 2,459 = 15.3%** |
| 完全干净的类 | 658 / 806 = 81.6% |

最严重的几个（都是 100% 样本命中）：`AkRoomEx.MAX_NB_TRIGGERS=1281810935`、
`BakeryPointLight.UID=1065353216`（= float 1.0 的位型）、`BakeryDirectLight.samples=1063379426`、
`UI.Panels.Battle.BattleDetailSlateTween.m_oriTopPadding=1050924810`。

## 这些「大整数」里有多少是浮点位型

334 个 `huge-int` 报警中，落在浮点位型区间（0x3A83126F–0x461C4000，即 float 0.001–1e4）的有
**158 个（47.3%）**，其余 176 个是别的大整数（真实 ID / 哈希 / 真读错的 int）。

## 结论（写进目标账上）

「TypeTree 真正被 AssetRipper 消费并通过字段级验证」这条，现在的准确说法是：

- **消费**：✅ 439/439 个 MonoBehaviour 都有字段（修掉 bundle 键大小写之后）
- **字节消耗**：✅ 见 `out/p2/tt/README.md` 的 89.9% 覆盖
- **语义正确**：❌ **只有 81.6% 的类字段值全部合理**，15.3% 的样本存在类型/字段错配

剩下的 18.4% 不能靠"把 int 改判成 float"来凑 —— 那样值会好看，但字段名依旧是错的（我们挑错了字段，
不是挑错了类型）。真正的修法是在拟合时加入**声明顺序约束**（Unity 按字段声明顺序序列化，
`dump.cs` 里有这个顺序），让子集选择不再只按"字节数对得上"来挑。

## 复现

```
python work/tt_field_audit.py                 # 总览
python work/tt_field_audit.py --classes 20    # 最差的 20 个类
python work/tt_field_audit.py --class BezierSolution.BezierSpline
```
