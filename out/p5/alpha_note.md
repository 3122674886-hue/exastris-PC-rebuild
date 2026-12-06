
---

## 8. `_ALPHA_ON` 的尝试与回退（2026-12-04 目标轮 6）

`out/p5/shader_map.json` 里有 6 个材质带 `_ALPHA_ON`：
`M_C01_DecorativeDecal_001_01`、`M_C01_ExteriorWalLeaking_001_01`、`M_C01_Station_Door_lines`、
`M_C01_Station_TriangleWall_Decal_001`、`M_C01_Station_UniversalPattern_Decal_001/_002`。

原版它们走自己的 alpha 混合变体；我们现在一律不透明，所以这些贴花会把底下的地砖盖成纯色
（很可能就是「脚下白色大理石」的直接来源）。

**做法（已回退）**
1. `mats_array.py` 从 `shader_map.json` 读 `_ALPHA_ON`，给材质打 `alpha: true`（**这部分保留**，数据是对的）。
2. `ExAstrisBakeryLit.shader` 基础 Pass 改成 `Blend [_SrcBlend] [_DstBlend]` + `ZWrite [_ZWrite]`，
   builder 对每个材质显式写这三个属性。

**结果：整片站体消失**。场景只剩地面和水面，站房/天桥/台阶全没了；`noMat` 从 0 变成 7。
把 shader 改回固定的 `ZWrite On` + 默认不透明混合后，站体立刻回来（`tmp/cmp/ours_rev_1.png`）——
所以问题在**状态命令**这一层（材质属性驱动的 `Blend`/`ZWrite` 在这套 URP + 内置管线的混合工程里没能生效，
疑似 URP 的 pass 状态覆盖），不是 alpha 数据。

**下次再做时的正确方向**：不要用材质属性驱动状态，而是
- 单独做一个 `ExAstrisBakeryDecal.shader`（固定 `Blend SrcAlpha OneMinusSrcAlpha` + `ZWrite Off` + `Queue Transparent`），
  只给这 6 个材质用；或者
- 在渲染时把这 6 个材质替换成一个明确的透明 shader。

**教训**：改了 shader 的 pass 状态之后，第一件事是重新出图确认站体还在，不要接着往下调颜色。

---

## 9. 连带事故：重生成 materials_array 时把岩石材质弄丢了

同轮里我重跑了一次 `work/mats_array.py`（为了加 alpha 标记），它从 **12-03 的 materials.json** 重新生成 92 条，
把崖壁那 7 块岩石用的 `M_C01_Rock_003_01`（只在 `tmp/cliff_array.json` 里）挤掉了 →
重建后 `materials=93→92`、`noMat=0→7`，岩石变成没有材质的灰块（这也是为什么那一版渲染里崖壁全是白大理石）。

**已修**：`mats_array.py` 现在会把 `tmp/cliff_array.json` 的条目并回去（缺的才加），重跑得到 `items=93 withAlbedo=84`，
重建 `materials=93 noMat=0`，渲染恢复（`out/p5/after_fix.png`）。

**教训**：任何"从源重新生成"的脚本，都要先问一句"这个产物里有没有人工加进去的东西"。这个项目里
`materials_array.json` 就同时承载"自动导出"和"手工补的岩石材质"两种来源。

---

## 10. 落地：`ExAstris/BakeryDecal`（2026-12-04 目标轮 7）

按上一节的"正确方向"做了固定混合的独立 shader：`Assets/Shaders/ExAstrisBakeryDecal.shader`
（`Blend SrcAlpha OneMinusSrcAlpha` + `ZWrite Off` + `Queue Transparent` + `Cull Off`，
保留 `_LMAtlas`/`_LMRect`/`_LMColor` 采样与雾，失去的是金属反射项——贴花不需要）。

**又挖出一个真 bug**：`BuildMapScene2.BuildMaterials()` 末尾有一行无条件覆盖
`m.shader = tex != null || tri == null ? shader : tri;`，把前面所有分支（贴花、云、水、三点投影）的选择全冲掉。
加守卫 `if (!(UseBakery && it.alpha))` 之后，着色器直方图从
`Triplanar=9 BakeryLit=80 Cloud=4` 变成 `Triplanar=9 BakeryLit=74 Cloud=4 BakeryDecal=6` ——
说明这行之前**一直在覆盖每一个材质的 shader 选择**，只是大部分分支的选择恰好等于默认值才没暴露。

**效果**：`tmp/cmp/ours_decal2_1.png` 与改造前 `ours_fix_1.png` 的平均绝对差 **0.17/255**，
差异像素（>8）只占 **0.48%**。

**结论**：贴花确实在盖地砖，但它**不是**"脚下白色大理石"的成因——贴花在画面里占的面积太小了。
白色地面另找（已排除：材质贴图缺失、贴花遮挡、子网格丢失、近裁剪精度、光照 rect 顺序）。

---

## 11. 白色地面定位（2026-12-04 目标轮 8）：是 `M_C01_ExteriorWall_002_06`

给 `ShowScene` 加了 `EXA_HIDEMAT=<材质名片段,...>`（按 `MeshRenderer.sharedMaterial.name` 过滤），
然后把候选材质逐个藏掉再出图：

| 藏掉的材质 | 结果 |
|---|---|
| `M_C01_ExteriorWall_002_06` | **白色大板消失**，露出下面的水面与蓝色地砖 |

所以白色地面 = 用**墙体材质**画的一块水平面。

几何上它来自 `MS_C01_RS_Station_Ground_001_01` / `_001_02`（4 个实例，材质槽 `[M_C01_ExteriorWall_002_06, M_C01_GeneralBluekFloor_001_01]`）：
- 该网格 2 个子网格，sub0 顶点 y ∈ [-1.47, 1.94]（**整个箱体，含顶面**），sub1 y ∈ [1.88, 1.96]（一片薄板）。
- builder 是「槽 i → 子网格 i」，所以顶面落在 sub0 → 拿到墙体材质（近白 albedo 0.944,0.944,0.884）。
- 原版里这块顶面被上层的地砖薄板（`Ground_002`，材质 `M_C01_GeneralBluekFloor_001_01`）盖住；我们的薄板只有 2 个实例，
  没盖满这 4 个箱体，于是露出箱体自己的白色顶面。

**下一步（明确）**：不要改材质顺序（那会把侧面也变成地砖），而是
① 确认 `Ground_002` 薄板应有的实例数（对照原版 prefab 的 transform），补齐缺的；或
② 给这类"箱体顶面"单独输出一个子网格材质映射（导出时把 sub0 再拆成顶面/侧面两层）。

复现：`./render.sh noWall "<cam>" - 55 EXA_YAWS=173 EXA_PITCH=-3 EXA_HIDEMAT=ExteriorWall_002_06`
