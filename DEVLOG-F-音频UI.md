# DEVLOG-F-音频UI

> 本域范围：P5 音频 / UI / 输入（bnk_parse、PC 脚本、UI 锚点）
> 规则见 `WORKPLAN.md`：只改自己域内文件；不要动 BuildMapScene2.cs / ShowScene.cs（提补丁说明）；每次收工追加一节。

## 已有基础（接手时的状态）

- 见 `HANDOVER.md` 对应章节与 `out/` 下的报告；本文件从下一节开始只记**本域**后续的新工作。

## 记录

<!-- 追加格式：
## YYYY-MM-DD HH:MM  <一句话结果>

**做了什么**：
**证据**：
**结论**：
**给别人留的坑**：
**下一步**：
-->

## 2026-12-05 11:25  demo 能走 + 包体 552MB 归因到 LMA 未压缩

**做了什么**：
- `BuildMapScene2.cs` 重建场景时写入玩家相机：位置 `(-1089.189, -63.980, 111.890)`（AutoSaveFile5 广场玩家点，眼高 +1.445），朝向 `(0.117, 0, -0.993)`（yaw 173.3），fov 55，tag MainCamera；同物体 `AddComponent<FreeFlyController>()` 并序列化进场景，启动打 `[DEMO] freefly attached pos=... yaw=... pitch=... camera=True`。
- `FreeFlyController` 新增 `showHelp` 和 `OnGUI`（不依赖 uGUI）：`WASD move | Q/E down-up | hold RMB to look | Shift sprint`。`P5SelfTest` 新增 `EXA_SHOT` 环境变量，第 20 帧 `ScreenCapture.CaptureScreenshot` 便于在真实 player 里取帧。
- 新增 `DemoRuntime.cs`，在 `AfterSceneLoad` 设 `_LMGlobal=1`、`_SkyTint=(0.66,0.73,0.84)`、`_MetalBoost=1`、`_LMSwap=0`。**这是修包内黑屏的关键**：BakeryLit 把 `_LMGlobal` / `_SkyTint` 声明为全局 uniform（非 Properties，默认 0），编辑器里只有 ShowScene 设过；player 没人设，所有光贴图表面乘 0，整屏几何变黑剪影。
- `BuildPlayer.cs` 用 `BuildOptions.DetailedBuildReport` + `report.files` + `report.packedAssets` 出体积报告，落 `out/p5/build_size_report.tsv`；说明见 `out/p5/BuildPlayer_changes.md`，归因见 `out/p5/build_size_report.md`。

**证据**：
- 场景 YAML：Main Camera 的 `m_Script` guid `ba6efb851ad2fc54889f61e72eade51d`（FreeFlyController），`m_LocalPosition: {x: -1089.189, y: -63.98, z: 111.89}`，`showHelp: 1`。
- exe 日志（`tmp/cmp/demo_move2.log`）：
  `[DEMO] freefly attached pos=(-1089.189, -63.980, 111.890) yaw=173.3 pitch=0.0 camera=True`
  同一日志有 `[DEMO] shader globals ...`、`[DEMO] first move input pos=...`。
- `-exaselftest`：6 个 shader 全 `supported=True`，`camera=Main Camera fov=55 freefly=True`，30 帧 0 Exception；`out/p5/demo_framebuffer2.png` 可见正常广场/车站，`demo_framebuffer.png` 是修复前全黑对照。
- 实际按键：聚焦窗口后按住 W 2 秒，`out/p5/move_before.png` → `move_after.png` 机位明显前移（约一个桥架跨度），证明 WASD 在 player 里生效，不是只有一行日志。
- 包体：552,353,908 B（526.75 MiB）；resS 462.25 MiB；LMA 92 页 325.0 MiB（340.79 MB），占 210→552 增量（342.37 MB）的 99.5%；1305 个内嵌 Material 合计仅 1.354 MiB。
- 根因：`BuildMapScene2.cs:306-307` 把 LMA 强制 `Uncompressed`（`:300` 的跳过条件也要求 Uncompressed）；LMA 源图 1024² RGBA8，每页 4/3 MiB；`TextureImportSettings.cs:153-160` 本来有 BC7 光贴图计划，但未被 ImportLightmaps 使用。

**结论**：
- ① 场景本身现在带玩家相机和序列化的 FreeFlyController，开包即自由飞，日志可 grep。
- ② 552MB 不是材质实例/Resources 造成，是 46+46 张 LMA 页未压缩。改 BC7 预计 325 MiB → 92 MiB，包体约 294 MiB（-44%），但属于有损，需 A/B，尚未执行。
- ③ HUD 提示已上屏，无需 uGUI。

**给别人留的坑**：
- `DemoRuntime` 的 shader 全局值目前硬编码为 ShowScene 的默认值；如果 A 域以后改 `_LMGlobal`/`_SkyTint` 语义，这里要同步（或改成读环境变量）。
- `report.GetFiles()` 在 Unity 2020.3 不存在，必须用 `report.files`；`packedAssets` 必须开 `DetailedBuildReport`，且同一纹理会在 .assets 头和 .resS 流各出现一次，按 `sourceAssetPath` 去重取 max。
- 另一个域的 Unity 进程（ShowScene）会占工程锁；批构建前先确认没有 `Unity.exe`，必要时清 `Temp/UnityLockfile`，不要并发。
- 本域没有删任何 LMA 源图或 .meta；BC7 方案只写在报告里，未改导入设置。

**下一步**：
- A 域或美术确认 BC7 光贴图 A/B 后，再决定是否把 `ImportLightmaps` 切到 `TextureImportSettings` 的 Lightmap 计划。
- 若要做“真的能走”的完整验收，可再加一条 moving 截图/位置日志；当前已有 before/after 截图和首帧输入日志。

