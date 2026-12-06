# P5 · Shader 变体盘点（2026-12-04）

## 结论先说

原版着色器**没有源码**可重编：`out/assets` 里只有 7 个 `.shader` 文本（Bakery 的 `ftlight`、TMP 的 3 个、`legorulershader`、`gpuparticleps` 等），
游戏自己的美术着色器全部是 bundle 里的**编译产物**（GLES/Vulkan 变体）。所以 P5 的「重编 URP 变体」不成立，
可行路线只有一条：**用我们自己的替换着色器覆盖每种材质功能**。

## 现有替换着色器（`D:\tools\test\scene\proj\ExportedProject\Assets\Shaders\`）

| 着色器 | 负责 |
|---|---|
| `ExAstrisBakeryLit.shader` | 主走量：albedo × 烘焙光贴图 + dirmask，含 `EXA_T4M` 地形四层与金属反射项 |
| `ExAstrisCloud.shader` | 云：无光照 + alpha 混合 |
| `ExAstrisSkyPano.shader` | 天空：烘焙探针拼的等距柱状图 |
| `ExAstrisSky.shader` | 天空：渐变回退 |
| `ExAstrisTerrain4Splat.shader` | 地形四层（标准表面着色器版，会丢烘焙光贴图，实际没用） |
| `ExAstrisTriplanar.shader` | 三平面映射（岩石等无 UV 物体） |
| `ExAstrisWater.shader` | 水面 |
| `ExAstrisPost.shader` | 后处理：bloom + ACES + 曝光/黑位/饱和 |
| `LightmapScale.shader` | 光贴图缩放工具 |

## 材质到原版着色器的映射（`out/p5/shader_map.json`）

`work/mats_shader.py` 从 92 个材质的对象 JSON 里取 `m_Shader` PPtr 与 `m_ShaderKeywords`：

- **91/92 解析成功**，但着色器对象在 bundle 里的 `m_Name` 是 `unnamed` —— **原版着色器名字拿不到**。
- **`m_ShaderKeywords` 拿到了**，这是真正有用的信息（12 种组合）：

| 关键字 | 材质数 | 含义（推断） | 我们覆盖了吗 |
|---|---|---|---|
| （空） | 65 | 普通不透明 | ✅ BakeryLit |
| `_ALPHA_ON` | 6 | alpha 混合 | 🟡 只有云有专用；其余需透传 |
| `_BRUSH` | 6 | 金属刷痕（`M_C01_GeneralMetal*`） | 🟡 BakeryLit 的 `_MetalBoost` 近似 |
| `_TERRAINFUSION` | 3 | 地形融合 | ✅ `EXA_T4M` |
| `_NOISEON` | 2 | 噪声扰动 | ❌ 未实现 |
| `_SOFT` | 2 | 软边（粒子/贴花） | ❌ 未实现 |
| `_MASK _NOISE _SOFT` | 2 | 上两者组合 | ❌ 未实现 |
| `_INVERSEACES` | 1 | 反向 ACES（发光体） | ❌ 未实现 |

## 缺口与建议

1. **`_ALPHA_ON`（6 个材质）**：把 `ExAstrisBakeryLit` 加一个 `EXA_ALPHA` 变体（`Blend SrcAlpha OneMinusSrcAlpha`、`ZWrite Off`、透明队列），比单独写一个着色器省事。
2. **`_NOISEON` / `_SOFT` / `_MASK _NOISE _SOFT`（6 个材质）**：都是贴花/软边类，写一个 `ExAstrisSoftDecal.shader`（顶点色 alpha × 噪声遮罩 × 软边深度淡出）。
3. **`_INVERSEACES`（1 个）**：多半是自发光屏/灯带，后处理里已有 ACES，这里需要"反向"曲线——实际做法是在该材质上关掉后处理的 ACES 并做反向伽马。
4. **贴花（Decal）系列**：`M_C01_Station_UniversalPattern_Decal`、`M_C01_DecorativeDecal_001_01`、`M_C01_Station_TriangleWall*` 目前都走 `BakeryLit` 不透明渲染，会遮住下层地面——这是广场地面颜色不对的嫌疑之一（见 HANDOVER 待办 ⑤）。

## 复现

```bash
python work/mats_shader.py            # -> out/p5/shader_map.json
```

（注：`shader` 字段全是 `unnamed`，说明 bundle 里着色器对象没存名字；要拿真正的着色器名得从 `m_Shader` 的 pathID 回到 shader 对象里读 `m_ParsedForm.m_Name`，目前未做。）
