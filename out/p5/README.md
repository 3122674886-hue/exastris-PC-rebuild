# P5 · 平台适配进度（2026-12-04 更新）

目标：把 Android（arm64 + ASTC + 触屏 + Wwise）的《来自星尘》搬到 PC（Windows x64 + DX11 + 键鼠）。

| 项 | 状态 | 证据 / 产物 |
|---|---|---|
| 纹理 ASTC/ETC2 → BC7/DXT | 见 `tex/README.md` | `out/p5/tex/` |
| Shader 变体 | 🟡 替换着色器路线，9 个已就位，4 个功能缺口 | `shader_plan.md`、`shader_map.json` |
| 输入映射 | 🟡 键鼠自由镜头已可用 | `Assets/Scripts/PC/FreeFlyController.cs` |
| 分辨率 / UI 安全区 | 🟡 安全区已实现，逐控件锚点未做 | `Assets/Scripts/PC/SafeAreaFitter.cs` |
| 音频（Wwise → AudioSource） | 🟢 事件表已解出（1,637 事件 / 媒体可播 99.95%），运行时替换件已编译 | `Assets/Scripts/PC/AudioBridge.cs`、`audio/` |
| 插件/AOT 缺口 | ⬜ 未开始 | IL2CPP 侧无 x64 的 `.so`（AkSoundEngine 等） |

## 已落地的东西

### 输入（`Assets/Scripts/PC/FreeFlyController.cs`）
原版是触屏，重工程里没有任何 PC 移动路径。这个自由镜头（WASD + QE + 右键视角 + Shift 冲刺）是检查重建场景用的最小可用件，
场景工程编译 0 error（`tmp/cmp/p5_input.log`）。

### UI 安全区（`Assets/Scripts/PC/SafeAreaFitter.cs`）
Android 版是一块固定长宽比 + 全屏出血的布局，桌面窗口的宽高比可以从 4:3 到 32:9。这个组件让根 RectTransform 跟随
`Screen.safeArea`，窗口尺寸或安全区变化时自动重设锚点。参考分辨率那半是 uGUI 的 CanvasScaler 设置，按项目配置。
逐控件锚点仍需按原 prefab 的 RectTransform 值来，那是这一项剩下的工作。

### 音频（`Assets/Scripts/PC/AudioBridge.cs`）
Android 只带 arm64 的 `libAkSoundEngine.so`，PC 上根本没有 Wwise 运行库，只能换 Unity AudioSource。
素材已备：11,068 个 `.wem` 转成 ogg，文件名就是 Wwise 媒体 ID（`out/media/ogg/Android/<id>.ogg`）。
运行时按事件名查 `event_map` → 媒体 ID → `Resources/audio/<id>` → 对象池里的 AudioSource，
对外仍是 `PostEvent(eventName, position)` 这个签名，调用点可以机械替换。
**前提**：事件名到媒体 ID 的映射表要由 `work/bnk_parse.py` 从 APK 里的 209 个 `.bnk` 解出来，见 `audio/README.md`。

**已实测（2026-12-04）**：209 个 bank 全部解析成功 → 2,521 个 Event、14,151 个 HIRC 对象；1,637 个事件带固定音频，
指向 4,029 条媒体引用、3,392 个去重媒体；把 bank 内嵌的 2,671 个媒体导出转码后，**4,027/4,029 = 99.95% 的引用能落到可播放的 ogg**
（媒体分布在 `out/media/ogg/Android/` 与 `out/p5/audio/ogg_embedded/` 两处，装资源时合并即可）。缺的 2 个是 CG 的 PV 语音，APK 里本来就没有。

**已知缺口**：中文/日文配音 10,345 个 ogg 是 Wwise 的 *External Source*，文件名是对白行 ID（`DLG_…`），
bank 里只有 165 个外部音源对象、不含映射；播哪句由代码运行时传文件名决定。要接配音还得另找「对白行 → 语音文件」表。

### Shader（`shader_plan.md`）
原版着色器没有源码：`out/assets` 里只有 7 个 `.shader` 文本，游戏自己的美术着色器全是 bundle 里的编译产物（GLES/Vulkan 变体），
所以「重编 URP 变体」这条路不成立，只能继续用我们的替换着色器。`work/mats_shader.py` 从材质对象里导出了
`m_Shader` 与 `m_ShaderKeywords`（91/92 成功），关键字分布给出了真正的缺口清单：

| 关键字 | 材质数 | 覆盖情况 |
|---|---|---|
| （空） | 65 | ✅ `ExAstrisBakeryLit` |
| `_ALPHA_ON` | 6 | 🟡 只有云有 alpha 变体 |
| `_BRUSH` | 6 | 🟡 金属反射项近似 |
| `_TERRAINFUSION` | 3 | ✅ `EXA_T4M` |
| `_NOISEON` / `_SOFT` / 两者组合 | 6 | ❌ 未实现 |
| `_INVERSEACES` | 1 | ❌ 未实现 |

## 剩下的工作（按优先级）

1. **音频事件表**：解析 209 个 bank，拿到事件名 → 媒体 ID；拿不到就只能按媒体 ID 直接播。
2. **`_ALPHA_ON` 材质**：给 `ExAstrisBakeryLit` 加 `EXA_ALPHA` 变体（`Blend SrcAlpha OneMinusSrcAlpha`、`ZWrite Off`、透明队列）。
3. **软边/噪声贴花**：写 `ExAstrisSoftDecal.shader`（顶点色 alpha × 噪声遮罩 × 软边深度淡出），覆盖 `_NOISEON`/`_SOFT` 那 6 个材质。
4. **UI 逐控件锚点**：按原 prefab 的 RectTransform 重排；`ArtRes/UI`、`ArtRes/Env/S_UI` 是入口。
5. **原生插件**：确认没有 x64 版的 `.so`（AkSoundEngine 等），列出必须替换的插件清单。
