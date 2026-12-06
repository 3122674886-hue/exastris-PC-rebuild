# P4 原生导入路径：c01_railwaystation 区块实测（2026-12-04）

目标：不再用我们的 JSON 流水线（`rail_nodes2.json` + `.bin` 网格 + `materials_array.json`），
而是让 AssetRipper 直接吃区块 bundle，产出可实例化的原生 prefab。

## 步骤与结果

```
# 1. 把拟合出的 TypeTree 注进 bundle 元数据
python work/tt_inject2.py assets/res/maps/C01/chunks/c01_railwaystation.prefab.ab \
    D:/tools/test/p4native/c01_railwaystation.ab
#   -> metadata rewritten: 84 types, 39 fell back to TPK, 76,693,537 bytes

# 2. AssetRipper 2.0 无头导出
python work/ttimp_ar.py run D:/tools/test/p4native/c01_railwaystation.ab \
    D:/tools/test/p4native/export
#   -> export (True, 200)
```

导出的工程里拿到了关卡 prefab：`ExportedProject/Assets/Res/Maps/C01/Chunks/C01_RailwayStation.prefab`（3.87 MB）

| 对象 | 数量 | 对比我们的 JSON 流水线 |
|---|---|---|
| GameObject | **1,920** | 1,150 节点（只收有网格的） |
| Transform | 1,920 | — |
| MeshFilter | **1,143** | 1,133 |
| MeshRenderer | **1,116** | 1,121 |
| MeshCollider | 107 | 未导出 |
| MonoBehaviour | **439** | 0（JSON 里不带组件） |
| Mesh 资源文件 | **2** | 243 |

**结论：层级和组件槽位是完整的**（1,920 个 GameObject、1,143 个 MeshFilter 与我们解析的 1,133 个对得上，
多出的 10 个是没网格的空节点），**但拿不到可用的内容**：

1. **MonoBehaviour 全是空块**：439 个块的 `m_Script` 解析出来了，字段一个都没有
   （`m_Name`、`m_EditorClassIdentifier` 之后直接结束）。说明 AR 这一次没有消费我们注入的 TypeTree。
   注入日志里 `39 fell back to TPK` —— 类 114 的脚本类型没被映射到我们的树，走了 UABE 的通用兜底。
   这不是"树不对"，是"树没被用上"，需要查 `tt_inject2.py` 的 `by_pid` 映射在这个 bundle 上为什么漏。
2. **网格资源没导出**：prefab 引用了 28 个不同 guid，工程里只有 2 个 Mesh 资源文件。
   网格在 `artres/.../meshes/*.fbx.ab` 这些**别的 bundle** 里，AR 只吃了一个 bundle，
   没有做跨 bundle 依赖补全。

## 与旧结论的关系

子代理那轮"166 对象 / 1,217 字段 / 1,199 条一致"验证的是**单 bundle 小样本**（pillar、charactermain、hero），
证明"注了 TypeTree 之后 AR 能解字段"。这次在同一套脚本上跑整个区块，字段没出来 —— 说明映射不是全局稳定的，
样本验证不能外推到全量。要过"原生导入重建区块"这道门，先得把 ② 的跨 bundle 依赖和 ① 的类型映射补上。

## 复现

`work/tt_inject2.py`、`work/ttimp_ar.py`（`AR_EXE`、`AR_PORT`、`AR_LOG` 环境变量）。
产物：`D:/tools/test/p4native/`（注入后的 .ab 76.7 MB、导出工程）。


---

## 第二轮实测：找到了第一个卡点的真正原因（2026-12-04，目标轮 3）

### 卡点 1 是大小写：`mb` 表里的 bundle 键是全小写

`tt_inject2.py` 用 `where bundle=?` 去 `out/p2/exastris.sqlite` 查每个 MonoBehaviour 对应的类，
但表里的键是 **`assets/res/maps/c01/chunks/c01_railwaystation.prefab.ab`（全小写、正斜杠）**，
我传的是 `assets/res/maps/C01/...`（`C01` 大写）。查不到 → `by_pid` 为空 → 类 114 全部没有类名
→ 全部回退到 TPK 兜底树 → **439 个 MonoBehaviour 全是空块**。

修法（`work/tt_inject2.py`）：查表前 `bundle_key = args.bundle.replace(chr(92), '/').lower()`。

| | 修前 | 修后 |
|---|---|---|
| 注入的类 | 84 | 84 |
| 回退 TPK | **39** | **20** |
| 有字段的 MonoBehaviour | 0 / 439 | **439 / 439** |

剩下 20 个回退的是我们树里本来就没有的脚本类型（`UnityEngine.Rendering.Universal.SstManager`、
`ftLightmapsStorage`、`FlockingSystem.FlockingSystemInstance`、`GRNLensFlare` 等）。

### 字段值可信度审计

`ttimp_compare.py` 在这条链上返回 `objects compared: 0`（它按"资源文件 + GameObject 名"配对，
大 prefab 上配对失败），所以另写了 `tmp/ref/mb_audit.py` 直接看值：

| 检查项 | 命中块数 |
|---|---|
| denormal float（`\|v\|<1e-30`，典型的 int 被当 float 读） | 6 |
| 异常大数值（`\|v\|>1e7`） | 9 |
| 合计可疑 | **15 / 439 = 3.4%** |

例：`NavMeshModifier` 的 `m_Size: y: 3E-45`、`m_DefaultArea: 1073741824` —— 说明这个类的树字段类型/顺序
和真实布局不完全一致（字节消耗对，语义不对）。3.4% 的比例意味着**大部分类的字段是可用的**，
但"字段级验证通过"这句话现在只能说到这个程度。

### 卡点 2 确认：网格确实没被导出

- 整个导出工程里只有 **1** 个带 `Mesh:` 头的资源文件，`Mesh` 资源共 2 个。
- 关卡 prefab 引用了 28 个不同的网格 guid。
- 网格在 `assets/artres/env/c01/.../meshes/*.fbx.ab` 这些**独立 bundle** 里，AR 只吃了一个 bundle。

下一步（轮 4）：AssetRipper 一次会话能不能连续 `LoadFile` 多个 bundle 把依赖补齐 ——
能的话，把区块 bundle + 它引用的网格 bundle 一起喂进去；不能的话，原生路径就只能到"层级 + 组件"这一层，
网格仍得走我们自己的 `.bin` 流水线（混合方案）。


---

## 多 bundle 补依赖：不可行（2026-12-04，同一轮实测）

思路：AssetRipper 的 `/LoadFile` 可以连续调用，那先加载区块 bundle、再加载它引用的网格 bundle，
导出时依赖不就齐了吗。实测否掉了这条路。

| 观察 | 结果 |
|---|---|
| 连续 `LoadFile` 是否被接受 | 接受，但**每次 load 都会把整个集合重新处理一遍**（含那个 76 MB 区块），一次 3–5 分钟 |
| 网格 bundle 单独喂进去 | AR 日志：`Mixed game structure found` → `Files use the 'Unknown' scripting backend` → **`The game structure processor could not find any valid assets`** |
| 导出的工程 | `ExportedProject` 下只有 `Packages`、`ProjectSettings`，**`Assets` 是空的** |

也就是：网格 bundle 里没有 GameObject/MonoBehaviour，AR 的 game structure processor 直接判定"没有有效资源"，
连 Mesh 都不认。加上每次 load 全量重扫，243 个网格 bundle 要跑几个小时且大概率仍然拿不到网格。

顺带记一个工具坑：`ttimp_ar.py` 的 `load()` 等的是日志里的 `Finished processing assets`，
但后续 load 只打印 `Finished reading files`，所以循环会**卡在那儿等一个永不到来的标记**（第一次 load 没问题）。

## 结论：P4 原生路径的现实边界

- **能拿到的**：完整层级（1,920 GameObject / 1,143 MeshFilter / 1,116 MeshRenderer）、
  组件槽位、以及 439 个 MonoBehaviour 的字段（3.4% 可疑）。
- **拿不到的**：网格资源本身、材质（材质在别的 bundle）、以及 20 个不在我们树里的脚本类型。
- 所以"用原生导入路径重建场景区块"这句话，在这套数据上只能是**混合方案**：
  原生导出负责层级与组件，网格与材质仍走我们自己的 `.bin` / `materials_array.json` 流水线。
  要变成纯原生，必须先让 AR 认网格 bundle，或者把网格数据也注进区块 bundle。

这个结论要写进目标完成标准里，否则下一轮又会去试同一条死路。

---

## 7. 混合路径实测：原生层级 + 自家网格，能出图（2026-12-04 目标轮 6）

上一节说的「网格必须走自家流水线」，这一轮把两半接起来验证了。

**做法**（`out/p4/NativeProbe.cs`，跑在 AssetRipper 导出的工程里）
1. 实例化 `Assets/Res/Maps/C01/Chunks/C01_RailwayStation.prefab`（1143 个 MeshFilter / 1143 个 MeshRenderer / 439 个带字段的 MonoBehaviour / 6720 个 GameObject）。
2. 网格**按世界坐标**绑：AR 把每个 `m_Mesh` 换成了同一个占位 guid（`0000000deadbeef15deadf00d0000000`），名字也被加了 `_LOD0` 之类后缀，真正还能用的连接键是**变换**。`work/native_posmap.py` 从我们自己的 chunk dump 导出 `世界坐标(2 位小数)|网格名`，Unity 侧按 `transform.position` 查表。
3. 跳过 `SkySphere` / `SkyCube_Fog`（和主场景一样，这两个是天空代理）。
4. 相机手动给位姿，`cam.Render()` 到 RenderTexture 存 PNG。

**结果**
- 绑定 **1,017 / 1,143 = 89%**，未命中 114（同位置重复节点、或坐标差超过 0.005）。
- 出图 `out/p4/native_air.png`；与自家 JSON 建场同机位对比 `out/p4/native_vs_json.png`：
  **平台、天桥、连廊、格栅广告牌、站房体量、那条弯曲的引道，位置与形状完全对得上**。
- 差异只在材质：原生这版全给了一个灰白 Standard 材质，所以看起来像"白模"；这正是预期（材质仍由自家 92 个材质接）。

**结论**：P4 的「原生导入路径重建场景区块」在**几何/层级层面成立**——原版层级可渲染、组件字段可用、网格可绑。
剩下的 11% 未绑定和材质/光照接线，是工程量而不是可行性问题。

**复现**
```
python work/native_posmap.py                       # 生成绑定表
# 把 out/p4/NativeProbe.cs 放进 AR 工程 Assets/Editor/
Unity.exe -batchmode -quit -projectPath <AR工程> -executeMethod NativeProbe.Run
```

---

## 8. 材质 / 光贴图接线（2026-12-04，本轮）

第 7 节留下的"材质仍由自家 92 个材质接"已经做完，细节与踩坑全部写在
`DEVLOG-B-工程.md` 的「2026-12-04 23:15」一节，这里只放结论：

| 项 | 第 7 轮 | 本轮 |
|---|---|---|
| 绑定方式 | 世界坐标（F2）单键 | GO 名 → 整变换(F3) → 位置(F3) → 最近邻 5cm |
| 绑定率 | 1017/1143 = 89.0% | **1120/1130 = 99.1%**（除 13 个天空外壳；含天空是 1120/1143 = 98.0%） |
| 绑定正确性 | 未知 | `name==goName` 1120/1120 = 100%（逐条写进 `native_bind.csv`） |
| 材质 | 1 个灰白 Standard | 93 个自家材质（`ExAstris/BakeryLit` 1339 槽 + `ExAstris/BakeryDecal` 47 槽） |
| 光贴图 | 无 | 1056/1140 节点按 `bakery.json` 的 atlas+rect 走 MPB；46 个 atlas 页 |
| 出图 | `native_air.png`（白模） | `native_mats.png`；对照 `native_grey.png`、`native_nolm.png`（关光贴图） |

对比图：`out/p4/native_before_after.png`（三联：旧白模 / 同绑定无材质 / 材质+光贴图）。
关闭光贴图（`EXA_LMINT=0`）后同帧平均亮度 107.4 → 69.5、mean|Δ|=14.9%，说明光贴图通路是活的。

复现：`python work/native_matmap.py` → 拷 `NativeProbe.cs` 与两个 shader 进 AR 工程 → Unity batchmode
`-executeMethod NativeProbe.Run`（完整命令行见 DEVLOG 同节）。
