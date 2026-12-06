# ExAstrisStation 包体报告：210 MB → 552 MB

- 构建：2026-12-05，`BuildPipeline.BuildPlayer` + `BuildOptions.DetailedBuildReport`
- 产物：`D:\tools\test\Build\ExAstrisStation.exe`
- **包体 552,353,908 B = 552.35 MB（十进制）= 526.75 MiB**
- 历史基线（HANDOVER ⑯）：209,982,920 B = 209.98 MB
- 增量：**342,370,988 B = +342.37 MB**
- 构建耗时 4–5 秒，0 error / 0 warning

> 单位说明：Unity 报告里的 “MB” 实际是 MiB（除以 1024²）。本文表格用 MiB，括号里给十进制 MB；两者不要混着加。
> 原始数据：`out/p5/build_size_report.tsv`（716 个去重源资产）、`out/p5/build_size_top20.tsv`、`tmp/cmp/build_report_final5.log`。

## 1. 输出文件（`report.files`，共 130 个）

| 文件 | 大小 (MiB) | 占包体 | 说明 |
|---|---:|---:|---|
| `ExAstrisStation_Data/sharedassets0.assets.resS` | **462.25** | **87.8%** | 所有纹理/网格的像素与顶点流；唯一大头 |
| `UnityPlayer.dll` | 27.3 | 5.2% | 引擎 |
| `MonoBleedingEdge/.../mono-2.0-bdwgc.dll` | 4.8 | 0.9% | 运行时 |
| `Resources/unity default resources` | 4.6 | 0.9% | 内置资源 |
| `sharedassets0.assets` | 3.8 | 0.7% | 对象头/材质/贴图元数据 |
| `level0` | 2.0 | 0.4% | 场景序列化数据（含 1128 个 MeshRenderer、1305 个内嵌 Material） |
| 其余 124 个（Managed/Managed 库/Mono 配置等） | 21.9 | 4.1% | — |

**结论：包体问题不是“文件很多”，而是 resS 里 462 MiB 的纹理流。**

## 2. 按来源分组（`report.packedAssets` 去重后，共 466.13 MiB / 488.77 MB）

| 来源 | 文件数 | MiB | MB（十进制） | 占 packed |
|---|---:|---:|---:|---:|
| **`Assets/LMA`（Bakery 光贴图页）** | **92** | **325.00** | **340.79** | **69.7%** |
| └ `_dirmask`（方向+阴影，RGBA32） | 46 | 184.00 | 192.94 | 39.5% |
| └ `_final`（颜色，43 张 RGB24 + 3 张 RGBA32） | 46 | 141.00 | 147.85 | 30.3% |
| `Assets/Textures`（albedo/normal/mask） | 122 | 137.17 | 143.83 | 29.4% |
| └ BC7 | 69 | 75.15 | 78.8 | 16.1% |
| └ BC5（法线） | 50 | 57.70 | 60.5 | 12.4% |
| └ BC4 | 2 | 1.33 | 1.4 | 0.3% |
| └ RGBA32 | 1 | 2.96 | 3.1 | 0.6% |
| `Assets/GenMeshes*`（几何） | 240 | 3.70 | 3.9 | 0.8% |
| `Assets/Shaders`（shader 源） | 9 | 0.12 | 0.12 | 0.03% |
| `Assets/GenMats*`（材质） | 17 | 0.014 | 0.014 | 0.003% |
| `Assets/Resources`（钉住的 shader 材质） | 9 | 0.003 | 0.003 | ~0 |
| 其他（场景/地形等） | 2 | 0.14 | 0.14 | 0.03% |
| **合计** | **716** | **466.13** | **488.77** | 100% |

注意：packed 合计 466.13 MiB 比包体 526.75 MiB 少约 60.6 MiB，差值是引擎 DLL、Mono、`level0`、`unity default resources` 等非 packed 产物，不是漏算的纹理。

### 前 20 项（`build_size_top20.tsv` 逐行）

**第 1–20 名全部是 `Assets/LMA/..._LMA<n>_dirmask.png`，每张 4,194,304 B（4.00 MiB）**，20 页合计 80.0 MiB；同尺寸的 dirmask 一共 46 张（184 MiB）。
第 21–66 名是 `_final` 页：43 张 3,145,728 B（3.00 MiB）+ 3 张 4,194,304 B（4.00 MiB），合计 141 MiB。
再往下最大的普通纹理只有 1.33 MiB（1024² BC7），240 个网格合计 3.7 MiB。

## 3. 增量归因

- 增量 342.37 MB，其中 **LMA 光贴图 340.79 MB = 99.5%**。
- 旧 210 MB 那次构建的报告没有保留，无法严格区分“当时没有 LMA 页”还是“当时有但更小”；但当前 552 MB 的构成是确定的：LMA 340.79 MB，其余所有部分的增减合计只有约 1.6 MB。
- 内嵌材质不是原因：`level0` 里确实有 **1305 个 Material 对象**（早先怀疑的“约 1000 份内嵌材质实例”数量对得上），但它们序列化后合计 **1.354 MiB，仅占包体 0.26%**。
- Resources 钉住的 shader 材质也不是原因：`resources.assets` 只有 57 KB / 13 个对象。
- 根因是 **LMA 的导入设置被强制成未压缩**：
  - `Assets/Editor/BuildMapScene2.cs:306-307`：
    ```csharp
    ti.maxTextureSize = 1024;
    ti.textureCompression = TextureImporterCompression.Uncompressed;
    ```
    且 `:300` 的“已处理”判断要求 `textureCompression == Uncompressed`，所以每次重建都会把它设回去。
  - `Assets/LMA/*.meta` 实测：`textureCompression: 0`、`maxTextureSize: 1024`、`enableMipMap: 0`、`sRGBTexture: 0`。
  - 源图是 1024×1024 的 8-bit RGBA PNG；未压缩后每页 4 MiB（带 alpha 的 dirmask）或 3 MiB（不透明 final）。
  - 工程里本来已有正确方案：`Assets/Editor/TextureImportSettings.cs:153-160` 的 Lightmap 计划是 **BC7 / sRGB off / mips off**，只是 `BuildMapScene2.ImportLightmaps` 没用它。

## 4. 可执行的减肥建议（未执行，需评审）

| 方案 | 做法 | 预计包体 | 省 | 风险 |
|---|---|---:|---:|---|
| **A. LMA 改 BC7（首选）** | 把 `ImportLightmaps` 的 `Uncompressed` 改为 `BC7`（或复用 `TextureImportSettings` 的 Lightmap 计划），1024² 每页 1 MiB，92 页 → 92 MiB | **≈ 294 MiB** | **≈ 233 MiB（-44%）** | BC7 有损，需 A/B 看光贴图是否 banding、方向光是否可接受；构建时间会增加几秒 |
| B. dirmask 不参与打包 | 若最终 `_LMDirStrength=0`（纯颜色光贴图），46 张 dirmask 可完全不进包 | ≈ 342 MiB | ≈ 184 MiB | 会变成无方向光，画面扁平；不是单纯压缩，需要美术确认 |
| C. LMA 降到 512² | 1024→512，页面面积 1/4 | ≈ 294 MiB | ≈ 233 MiB | 光贴图变糊，车站大面积墙面最容易看出来；不推荐 |
| D. 普通纹理再压 | 122 张里 69 张 BC7 + 50 张 BC5 已经是合理格式，只剩 mip/分辨率微调 | 几个 MiB | 很小 | 收益低，不建议先动 |

建议顺序：先做 A 的 A/B（保留原图，只改导入设置，`git`/备份可回滚），量三张对比图（站台、大厅、夜间）确认没有明显 banding；确认后再决定是否清理 B。**不要直接删 Assets/LMA 下的源图或 .meta。**

## 5. 复现

```bat
"D:\tools\unity_dl\Unity 2020.3.45f1c1\Editor\Unity.exe" ^
  -batchmode -quit -projectPath "D:\tools\test\scene\proj\ExportedProject" ^
  -executeMethod BuildPlayer.Run ^
  -logFile "D:\Desktop\ExAstris\tmp\cmp\build_report_final5.log"
```

日志关键字：`[BUILD] result=`、`[BUILD] files=`、`[BUILD] top`、`[BUILD] group`、`[BUILD] role`、`[BUILD] asset `、`[BUILD] assetGroup`、`[BUILD] packedAssets`。
