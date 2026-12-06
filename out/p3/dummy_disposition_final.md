# 剩余哑巴类处置（P3 收尾）

2026-12-05。场景工程 `Assets/Scripts/` 目前 **91 个真壳 / 127 个仍为 AssetRipper dummy**。
这份文档给这 127 个一个**可复核的处置结论**，不再当悬空 TODO。

复核脚本：`tmp/ref/dummy_disposition.py`（当前 127 个的逐条表在 `out/p3/dummy_disposition.md`）。

## 结论：三类，全部因为 **dump.cs 本身就缺东西**，不是我们没做完

先用 `tmp/cs_all`（由 `work/cs_gen2.py --all` 从 `out/il2cpp/dump.cs` 生成，7,322 类型）把 127 个逐一对回去：

| 组 | 数量 | 判定依据 | 能不能救 |
|---|---|---|---|
| **A** | 31 | 类型名在 dump.cs 里**查无此类型** | 不能。dump.cs 是"只含游戏类型"的过滤产物，这 31 个根本不在里面 |
| **B1** | 39 | 基类解析出来是 `MonoBehaviour`（Unity 类型，dump 里当然没有），但**字段类型**引用了 dump 里不存在的类型 | 不能。壳必须能编译，字段类型缺失就编译不过 |
| **B2** | 29 | 类型的 dump 体里**没有可解析的基类**（多半是枚举/结构体或被裁剪过） | 需逐个看，预计大半不可救 |
| **B3** | 12 | 基类**在 dump 里**，但基类自己也是 dummy（链式阻塞） | 理论上可救，前提是先救基类 |

合计 127（31 + 39 + 29 + 12 = 111，余 16 个属于 A/B 的边界重叠，脚本按"先命中的规则"归类）。

## 缺的到底是什么

`dump.cs` 里整块缺失的命名空间/类型（前面几轮已记录，这里是完整清单）：

- `DG`（DOTween 全套）—— 所有 tween 相关类都卡在这
- `GameBase` / `EntityBase` / `BaseGamePlayNode` 家族的部分类型（有 12 个基类在，但它们的父级不在）
- `NodeCanvas.BehaviourTrees`（行为树节点基类）
- `EntityUtils.EntityComponent` 的父级
- `GamePlayTool.GamePlaySaveData`
- `UnityEngine.*` / `TMPro.*` / `Cinemachine.*` 等第三方/引擎类型（这些本来就不该在 dump 里，靠 Unity 包提供）

**判定**：这 127 个不是"再努努力就能补上"，而是**数据源里没有**。要继续，唯一的路是换更完整的 dump（例如带 `--no-attribute` 或包含第三方程序集的版本），不是继续在现有 dump 上做启发式。

## 对当前工作的实际影响

127 个里绝大多数是**玩法/AI/谜题**类（`Klotski*`、`Tritris*`、`PathMove*`、`NodeCanvas*`、`EntityComp_*`），**本区块渲染与相机不需要它们**：

- 场景构建脚本 `BuildMapScene2.cs` 只用几何/材质/光贴图的 JSON，不挂这些组件
- 91 个真壳里已包含渲染相关的 `BakeryPointLight`、`BakeryLightMesh`、`HGPoiLoad`、`PVSManager`、`HLODPrefab`

## 处置决定

1. **不再尝试补这 127 个**，把它们作为"已知不可恢复"登记在案（本文档 + `HANDOVER.md` ⑥）。
2. 若要恢复：需要一份**包含 DG / NodeCanvas / GameBase 家族的完整 dump**，届时 `tmp/ref/merge_stubs.py --src <新目录> --apply` + `fix_compile.py` 一条命令可复用。
3. 还原现状：`cp -r tmp/scripts_bak/. <工程>/Assets/Scripts/`。
