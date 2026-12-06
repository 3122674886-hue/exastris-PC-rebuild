# Demo 玩家相机与启动验收（F 域）

## 目标
打开 `ExAstrisStation.exe` 就能 WASD/QE/右键自由看场景，而不是固定机位；相机必须在**场景**里，不能靠 `P5SelfTest` 运行期挂。

## 场景改动
文件：`Assets/Editor/BuildMapScene2.cs`（重建 `Assets/Scenes/RailwayStation.unity` 时执行）

- 旧：固定机位 `(-900, 120, -180)`。
- 新：
  - `playerPos = (-1089.189, -63.980, 111.890)`（AutoSaveFile5 广场玩家点，脚底 `-65.425` + 眼高 `1.445`）
  - `playerDir = (0.117, 0, -0.993)`（yaw 173.3°，fov 55，farClip 5000）
  - `tag = "MainCamera"`
  - `camGo.AddComponent<FreeFlyController>()`，`showHelp` 默认 `true`，直接序列化进场景。
  - 构建日志：`[RT2] player camera pos=... dir=... freeflySerialized=True`。

场景 YAML 证据（`Assets/Scenes/RailwayStation.unity`）：
- `m_Script: {fileID: 11500000, guid: ba6efb851ad2fc54889f61e72eade51d, type: 3}`
- `m_LocalPosition: {x: -1089.189, y: -63.98, z: 111.89}`
- `showHelp: 1`

`P5SelfTest` 只在 `-exaselftest` 时运行并 `Attach`，所以普通启动日志里的
`[DEMO] freefly attached ... camera=True` 只能来自场景序列化的组件。

## 启动日志
普通启动（无 `-exaselftest`），`tmp/cmp/demo_move2.log`：

```
[DEMO] shader globals _LMGlobal=1 _MetalBoost=1 _SkyTint=0.66,0.73,0.84
[DEMO] freefly attached pos=(-1089.189, -63.980, 111.890) yaw=173.3 pitch=0.0 camera=True
[DEMO] first move input pos=(-1089.186, -63.980, 111.865)
```

同一次运行里按住 W 2 秒，`out/p5/move_before.png` → `out/p5/move_after.png` 机位明显前移，
证明输入链路在 player 里真实生效。

## HUD
`FreeFlyController.OnGUI()`，不依赖 `UnityEngine.UI`：

```
WASD move  |  Q/E down-up  |  hold RMB to look  |  Shift sprint
```

截图：`out/p5/demo_framebuffer2.png`（修复后）、`out/p5/demo_framebuffer.png`（修复前黑屏对照）。

## 黑屏修复（顺带发现）
打出来的包一开始整屏几何是黑剪影。原因不是相机，而是
`Assets/Shaders/ExAstrisBakeryLit.shader` 把 `_LMGlobal`、`_SkyTint` 声明为全局 uniform
（不是 material Properties，默认 0）；编辑器里只有 `Assets/Editor/ShowScene.cs` 设过，
player 没人设，所有光贴图表面乘 0。

新增 `Assets/Scripts/PC/DemoRuntime.cs`，`AfterSceneLoad` 设：
`_LMGlobal=1`、`_SkyTint=(0.66,0.73,0.84)`、`_MetalBoost=1`、`_LMSwap=0`，并打
`[DEMO] shader globals ...`。这是 F 域 `Assets/Scripts/PC/*` 内的改动，没有动 shader。

## 构建 / 运行

```bat
"D:\tools\unity_dl\Unity 2020.3.45f1c1\Editor\Unity.exe" -batchmode -quit ^
  -projectPath "D:\tools\test\scene\proj\ExportedProject" -executeMethod BuildPlayer.Run ^
  -logFile "D:\Desktop\ExAstris\tmp\cmp\build_report_final5.log"

"D:\tools\test\Build\ExAstrisStation.exe" -screen-fullscreen 0 -screen-width 1280 -screen-height 720
```

最终构建：552,353,908 B，`errors=0 warnings=0`，约 4–5 秒。
