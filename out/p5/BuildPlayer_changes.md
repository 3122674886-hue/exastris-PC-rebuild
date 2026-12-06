# BuildPlayer.cs 改动说明（F 域）

文件：`D:\tools\test\scene\proj\ExportedProject\Assets\Editor\BuildPlayer.cs`

## 改了什么

1. **打开详细构建报告**
   `BuildPlayerOptions.options = BuildOptions.DetailedBuildReport`。
   没有这个标志时 `report.packedAssets` 是空的，只能看到 `sharedassets0.assets.resS` 这个
   462 MB 的黑盒，无法把体积归因到具体源资产。

2. **输出文件清单（`report.files`）**
   - 打印 `files=N sum=...`；
   - 按 `size` 降序打 top 20：`[BUILD] top <size> role=<role> <path>`；
   - 按路径桶、按 `role` 各打一张汇总表。

   注意：Unity 2020.3 的属性名是 **`report.files`**，不是 `report.GetFiles()`；
   后者在这个版本编译会报 `CS1061`。如果以后升级 Unity 再改。

3. **源资产清单（`report.packedAssets`）**
   - 遍历所有 `PackedAssets.contents`，按 `sourceAssetPath` 去重，取同一资产的
     `max(packedSize)`。原因：一张纹理会在 `sharedassets0.assets` 里出现一次（头/元数据），
     又在 `.assets.resS` 里出现一次（像素流），不去重会把体积算两遍，而且总和对不上 resS。
   - 打印 `packedAssets raw=... unique=... total=...`；
   - 按大小打 top 25：`[BUILD] asset <size> n=<entries> <source path>`；
   - 按 `Assets/LMA`、`Assets/Textures`、`Assets/GenMeshes*` 等目录桶打 `assetGroup` 汇总。

4. **落盘 TSV**
   默认写 `D:\Desktop\ExAstris\out\p5\build_size_report.tsv`，可用环境变量
   `EXA_SIZE_TSV` 覆盖。列为：
   `bytes  mb  entries  bucket  path`，按 bytes 降序，全部 unique 资产（本次 716 行）。
   另外构建日志在 `D:\Desktop\ExAstris\tmp\cmp\build_report_final5.log`。

## 怎么跑

```bat
"D:\tools\unity_dl\Unity 2020.3.45f1c1\Editor\Unity.exe" ^
  -batchmode -quit -projectPath "D:\tools\test\scene\proj\ExportedProject" ^
  -executeMethod BuildPlayer.Run ^
  -logFile "D:\Desktop\ExAstris\tmp\cmp\build_report_final5.log"
```

产物：`D:\tools\test\Build\ExAstrisStation.exe`（本次 552,353,908 B，约 4-5 秒）。
只做报告，不删任何资产；减肥动作需要单独评审后执行（见 `build_size_report.md`）。
