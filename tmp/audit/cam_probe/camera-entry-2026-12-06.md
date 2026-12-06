# 相机驱动 / 自由视角入口 只读调研（2026-12-06）

> 范围：只读 `out/il2cpp/dump.cs`、`out/il2cpp/disasm/*.asm`、`out/il2cpp/pseudo/*.c`、`out/il2cpp/strings.txt`、`out/il2cpp/methods.tsv`。
> 没有改任何已有文件、没开 Unity、没 commit。新脚本只两个，都在 `tmp/audit/cam_probe/`。
> 记号：**【事实】**= 直接从 dump.cs / 反汇编读出；**【推断】**= 由名字、字段、调用关系推的，需运行时验证。

---

## 0. 一句话结论

**没有拍照模式，也没有给玩家用的自由视角开关。** 相机是 **Cinemachine**：主相机上挂 `CinemachineBrain`，场景跟随用虚拟相机 `VC_Scene_Follow`（自研组件 `CM_Elrond3rdPersonFollow`），**相机 transform 每帧被 `CinemachineBrain.PushStateToUnityCamera` 重写**——所以"外部写一次 transform"一定被覆盖，方案 2 必须挂到这条链上（唯一收发点已定位，RVA `0x418DFF0`）。
**方案 3（传送玩家）有现成 API**：`Entity_PlayerController.TeleportToStreaming` / `Entity_Character.TeleportTo_Reset`。
**另外挖到两个可能被忽略的入口**：① 游戏内自带 **HTTP 远程调用服务**（`ServerRemoteInspector` + `ServerHttpJsonPost`，能按方法名反射调用任意 C# 方法）；② 反射式 **GM 调试面板** `GameDebugPanel`（可把任意 static 方法绑成按钮 + 热键）。两者是否在 **release 包**里真的被实例化，本报告给不出定论，但给了 30 秒可验证的办法（见 §7）。
**反调试/完整性校验：C# 层完全没找到**（frida/xposed/magisk/rootbeer/safetynet/isEmulator/GameGuardian/AntiCheat 全 0 命中）。
**光照会跟着相机走**：太阳的 rotation/color/intensity 每帧按 `cameraPos` 落在哪个 `LightLocalSetting` OBB 里切换；非全局 `Volume` 也按相机位置混合。⇒ **移动相机会改变光照，参考帧必须锁死机位后再对光照做一次核对**。

---

## 1. 命令（全部可复现）

### 1.1 环境

```bash
PY="C:/Users/ASUS/.dsh/dsh-runtimes/dsh-primary-runtime/dependencies/python/python.exe"
cd /d/Desktop/ExAstris/out/il2cpp
wc -l dump.cs                      # 630464
cat stats.json                     # types 18943 / methods 125980 / fields 103533 / methods_with_rva 112502
grep -n "====================" dump.cs   # 取程序集分段行号
```

程序集分段（dump.cs 行号，**【事实】**）：

| 程序集 | dump.cs 起始行 |
|---|---|
| UnityEngine.CoreModule.dll | 123848 |
| Unity.RenderPipelines.Core.Runtime.dll | 180678 |
| GameBase.dll | 248657 |
| Cinemachine.dll | 293424 |
| RemoteInspectorRuntime.dll | 372098 |
| Assembly-CSharp-firstpass.dll | 383394 |
| **Assembly-CSharp.dll（游戏主逻辑）** | **386180（到 630464）** |

> 换算：**dump.cs 绝对行 = 386179 + 段内序号**。后面所有 Assembly-CSharp 行号都是绝对行。

### 1.2 新增的两个只读脚本（`tmp/audit/cam_probe/`）

**`callers.py`** —— 在 `.asm` 里找「谁 `bl` 到了某个 RVA」。asm 指令行格式是 `    024B66DC  bl         0x15c8520`，**地址在前、mnemonic 在 `tokens[1]`**（第一版按行首 `bl ` 判断，命中 0，已修）。

```bash
cd /d/Desktop/ExAstris/tmp/audit/cam_probe
$PY callers.py ../../../out/il2cpp/disasm/Assembly-CSharp.dll.asm 2DC05A4
# TARGET 0x2DC05A4  callers=1
#    Entity_PlayerController::Update_Input   (at RVA 0x2DC0414)     ← 自检通过
```

**`rva_index.py`** —— 扫全部 98 个 `.asm` 的头部，建 `RVA → 程序集 | 类::方法` 索引（112,501 条，落盘 `rva_index.tsv`，约 4 MB）。

```bash
$PY rva_index.py build ../../../out/il2cpp/disasm rva_index.tsv   # indexed 112501 methods
$PY rva_index.py resolve rva_index.tsv 324C088 3634D68 2AA033C
# 0x324C088  UnityEngine.CoreModule.dll | UnityEngine.Component::get_transform
# 0x3634D68  UnityEngine.CoreModule.dll | UnityEngine.Transform::get_position
# 0x2AA033C  UnityEngine.CoreModule.dll | UnityEngine.Object::op_Equality
$PY rva_index.py scan rva_index.tsv ../../../out/il2cpp/disasm/Assembly-CSharp.dll.asm 2EEBB5C
# 列出 HGPoiManager::OnUpdate 里每个 bl 目标解析后的名字
```

### 1.3 关键检索

```bash
# 类名扫描（Assembly-CSharp 段内）
awk 'NR>=386180' dump.cs | grep -nE "^\s+(public|internal|private)?\s*(sealed\s+)?(abstract\s+)?(class|struct|interface|enum)\s+\w*(Camera|Cam[A-Z_]|Photo|Screenshot|Capture|Cinemachine|Spectator|FreeFly|FreeCam|DebugCam|GMCam|Viewer)\w*"

# 反调试 / 完整性（全部 0 命中）
grep -niE "xposed|frida|magisk|rootbeer|safetynet|gameguardian|anti-?cheat" dump.cs
grep -nE "isEmulator|IsEmulator" dump.cs
grep -nE "isDebuggerConnected|genuine|Tamper|tamper" dump.cs

# 输入系统
grep -cE "EnhancedTouch|UnityEngine\.InputSystem|Touchscreen" dump.cs      # 0

# 字符串（prefab 路径 / VC 名字面量）
grep -inE "Camera/|VC_|CM_|Brain" strings.txt
grep -inE "Photo|拍照|Screenshot|RemoteInspector" strings.txt
```

---

## 2. 证据：类清单（含签名摘录与 RVA）

### 2.1 相机主控：`CameraCtrl`（**核心**）

**【事实】** `dump.cs:389598-390004`，`public class CameraCtrl : GameBase.GameBaseObject`。

字段（只列有用的，偏移注释原样）：

```
ICameraCtrl Instance;                                    // 0x040001EF
Dictionary<string, CinemachineVirtualCameraBase> m_vcDict;      // 0x040001F0
Dictionary<string, ICinemachineImpulseSource>    m_impulseDict;
Dictionary<string, CinemachineSmoothPath>        m_dollyDict;
Dictionary<string, CinemachineTargetGroup>       m_targetGroupDict;
Dictionary<string, Animator>                     m_cameraFollowerAnimator;
Dictionary<string, AnimationCurve>               m_cameraFOVCurves;
GameObject m_cameraRootObj / m_vcRootObj / m_impulseRootObj
         / m_charCameraTargetProxyRootObj / m_dollyRootObj / m_cameraFollowerRootObj;
CinemachineBrain m_cmBrain;          // 0x040001FF
Camera m_mainCamera;                 // 0x04000200
Camera m_livingCamera;               // 0x04000201
Camera m_uiCamera;                   // 0x04000227
TickerGroup m_battleTickerGroup / m_sceneTickerGroup / m_uiTickerGroup;
bool m_isSwitchingVC / m_isCameraRunning / m_preIsBlending;
CinemachineBlenderSettings m_originBlenderSettings;
```

公开方法（**这些就是「摆机位」的现成原语**，全部带 RVA）：

| 方法 | RVA | 作用（名字即语义） |
|---|---|---|
| `ForceSetVCPosRot(string, Vector3, Quaternion)` | `0x02BA9DE0` | 直接把某个 VC 摆到指定位姿 |
| `ForceSetVCPos(string, Vector3)` | `0x02BA9EDC` | 同上，只位置 |
| `ForceSetVCRot(string, Vector3 euler)` | `0x02BAA0B0` | 同上，只欧拉角 |
| `ForceGetVCPos / ForceGetVCRot` | `0x02BA9FE0` / `0x02BAA1E4` | 读回 |
| `SetVCFov(string, float)` / `GetVCFov` | `0x02BAA2B4` / `0x02BAA3A8` | 改 FOV |
| `SetTransposerOffset(string, Vector3)` | `0x02BAA4AC` | 第三人称臂偏移 |
| `Set3rdPersonFollowOffset(string, Vector3)` | `0x02BAB04C` | 同上（自研组件用） |
| `Set3rdPersonCinemaDistance(string, float)` | `0x02BAB3AC` | **改跟随距离 = 拉远/推近** |
| `SetTrackedObjectOffset` / `SetScreen` | `0x02BAB8C8` / `0x02BABC28` | 构图偏移 |
| `SetVCFollowTarget(string, GameObject)` | `0x02BABF60` | 换跟随目标 |
| `SetVCLookAtTarget(string, GameObject, string bone)` | `0x02BAC12C` | 换注视目标 |
| `SetVCPriority(string, int)` | `0x02BAC390` | 抢优先级 |
| `ActiveVC(string)` / `DeactiveVC(string)` | `0x02BA6118` / `0x02BA6328` | 开关单个 VC |
| `DeactiveAllVCInGroup(string)` | `0x02BA8AC0` | 按组关 |
| `DeactiveVCHierarchy(string, bool)` | `0x02BA9784` | 连子节点关 |
| **`UseGameplayFocusCamera(Vector3 pos, Quaternion rot)` → VC** | **`0x02BA658C`** | **「在任意位姿起一个相机」的现成入口** |
| `GetGameplayFocusCamera` / `ResetGameplayFocusCamera` / `DisuseGameplayFocusCamera` | `0x02BA63C0` / `0x02BA645C` / `0x02BA6714` | 取/复位/收 |
| `ForceUpdateCamBrain()` | `0x02BACE7C` | 强制刷一次 brain（**内部会写 camera transform**，见 §2.4） |
| `UseSingleCamera(uint, string, string, string, GameObject, string)` | `0x02BA58D8` | 单人特写机位 |
| `Update(float)`（private，ticker 驱动） | `0x02BA1AA8` | 见 §2.4 |
| `get_MainCamera` / `get_CmBrain` / `get_LiveCamera` | `0x02BA07D0` / `0x02BA0880` / `0x02BA0828` | slot 7/8/9 |

**【事实】** `ICameraCtrl`（`dump.cs:389259`）只有三个属性：`MainCamera` / `CmBrain` / `LiveCamera`。

**【事实】** VC 是**运行时按名字加载 prefab**：`CameraData`（`dump.cs:389018-389400`）里全是常量名字段，例如 `CAMERA_ROOT_NAME`、`CM_BRAIN_PREFAB_NAME`、`VC_FOLDER_NAME`、`VC_SCENE_FOLLOW_NAME`、`VC_SCENE_FOLLOW_CLIMB_NAME`、`VC_SCENE_FOLLOW_ZIPLINE_NAME`、`VC_SCENE_CG_TRANSITION_NAME`、`VC_SCENE_GAMEPLAY_FOCUS`、`VC_SCENE_GAMEPLAY_FOCUS_PARENT_POS`、`VC_MAP_*`、`VC_BATTLE_*`、`CAMERA_GROUP_SCENE_FOLLOW_NAME`、`TARGET_GROUP_FOLLOW_PLAYER_ONE..THREE`、`CAMERA_FOLLOWER`、`float VC_FAR_CLIP_PLANE`、`int VC_STANDBY_PRIORITY / VC_DEFAULT_PRIORITY / VC_MAX_PRIORITY`、`char VC_NAME_SUFFIX_SPLIT`。
加载走 `LoadCameraObjCommand`（私有接口）+ 5 个实现 `LoadCameraObjCommond_Brain`（`0x0265B908`）、`_VirtualCamera`（`0x0265BF00`）、`_Dolly`、`_Impulse`、`_TargetGroup`，队列由 `UpdateCommandQueue`（`0x02BA6A84`）驱动，`CreateCameraRoot()`（`0x02BA162C`）。

**【事实】** 名字面量（`strings.txt`）证实资源布局：

```
Res/Prefabs/Camera/            (strings.txt:8175)
  CM_Brain                     (2763)
  VirtualCamera/               (10983)
  CameraFollower/              (2857)
  Cinemachine/CM_FOVCurve/     (3353)
VC_Root, VC_Scene_Follow, VC_Scene_Follow_Climb, VC_Scene_Follow_Zipline,
VC_Scene_GamePlay_Focus, VC_Scene_GamePlay_Focus_Parent_Pos, VC_Scene_KlotskiMap,
VC_Single_Follow_Camera, VC_Map_*, VC_Battle_*, VC_UI_*
CameraRoot / CameraFollowerRoot / CameraGroup_Scene_Follow / CameraLookAtObj
CharCameraTargetProxy_{0} / MainCamera
```

### 2.2 自研 Cinemachine 组件（第三人称跟随不是标准组件）

**【事实】** `CM_Elrond3rdPersonFollow : Cinemachine.CinemachineComponentBase`（`dump.cs:396442`）

```
Transform FollowTargetRotationTransform;
Vector3 targetOffset;  Vector3 armOffset;  AnimationCurve armOffsetPitchCurve;
Vector3 offsetDamping; Vector2 pitchRange; Vector3 rotationDamping;
Vector3 m_lastTargetPos / m_offsetDampingCorrection / m_lastTargetRot / m_rotDampingCorrection;

virtual bool  get_IsValid()                                   slot 4  0x034B9D9C
virtual Stage get_Stage()                                     slot 6  0x034B9EB0
virtual float GetMaxDampTime()                                slot 12 0x034B9F08
virtual void  PrePipelineMutateCameraState(CameraState, float) slot 5  0x034BA03C
virtual void  MutateCameraState(CameraState, float)            slot 8  0x034BA114   ← 真正算位姿
```

**【事实】** 配套 `CM_ElrondCollisionSpring : CinemachineExtension`（`dump.cs:396489`）：`targetOffset / innerRadius / outerRadius / LayerMask layerMask / outerSpringInDamping / outerSpringOutDamping / innerSpringInDamping / innerSpringOutDamping / noHitDamping / noHitDampingSpeedCurve / noHitDampingRotationSpeedCurve`，`GetMaxDampTime` RVA `0x034BA5A8`。另有很多 `CM_*` 消息与 `CinemachineGroupCamera : CinemachineVirtualCameraBase`（`dump.cs:392811`）。

**【推断，高置信】** 场景（探索）相机 = `VC_Scene_Follow` + `CM_Elrond3rdPersonFollow`（+ `CM_ElrondCollisionSpring`）：跟随点由玩家控制器的 `m_controlRotationObj` 提供，臂长/臂偏移/俯仰曲线决定相机相对位置。依据：`CameraData.VC_SCENE_FOLLOW_*` 命名、`CM_Elrond3rdPersonFollow` 的字段形状与 `Entity_PlayerController._cameraDragPitchSensitivity` 一一对应、`CameraTargetProxy` 的存在。

### 2.3 旧版相机 rig（**疑似死代码**，但值得知道）

**【事实】** `CameraConfig : ScriptableObject`（`dump.cs:409101`）：`FocusArmData focusArmData`、`LayerMask focusCollisionLayerMask`、`float dragPitchSensitivity / dragYawSensitivity`、`AnimationCurve dragPitchSensitivitySpeedCurve / dragYawSensitivitySpeedCurve`、`focusTargetSmoothTime`、`dragRotSmoothTimeOnAcc / OnDec / OnBrake`、`autoResetDelayTime / autoResetSmoothTime / autoResetSmoothTimeOnStop`、`autoResetPitchCurve / autoResetYawCurve`、**`keyboardRotateSpeed`**。

配套 `CameraProxy` 接口（`CameraTransform m_cameraTransform; void Update(float)`）+ `CameraProxy_Root`（`Update` `0x02DA46E8`）/ `_Blender`（`0x02BB0A78`）/ `_CollisionSpring`（`0x02BB0B70`）/ `_FocusArm`（`Update` `0x02BB165C`、`ControlRotationSpring` `0x02BB1318`、`ControlRotationSpring_AddDelta` `0x02BB1450`、`ControlRotationOverride` `0x02BB1588`、`ControlSpeedSpring` `0x02BB1234`、`SetControlRotationSpring` `0x02BB11AC`）+ `DampedSpring_Float/Vector3/Rotator` + `struct CameraTransform{position, rotation, fov}` + `struct FocusArmData` + `enum EFocusControlType{OVERRIDE_ROTATION, SPRING_SPEED, SPRING_ROTATION}`。

**【事实】** 全 dump.cs 里除定义与 IFix 代理外，**没有任何类持有 `CameraProxy*` 类型的字段**（`grep CameraProxy` 只命中定义行 + `IFix.IDMAP0`）。

**【推断，中高】** 这套 rig 是早期版本，正式版没接；现役是 `Entity_PlayerController` + `CM_Elrond3rdPersonFollow`。**但它是个好参照**：`OVERRIDE_ROTATION` 说明作者当年留过"直接给定朝向"的通道。

### 2.4 每帧重写相机 transform 的那一行（**决定方案 2 的关键**）

**【事实】** 用 `callers.py` 查 `UnityEngine.Transform::set_position`（`0x3634E18`）/ `set_rotation`（`0x36352FC`）在 `Cinemachine.dll.asm` 里的调用者：

```
TARGET 0x3634E18 (Transform.set_position)  callers=18
   Cinemachine.CinemachineBrain::PushStateToUnityCamera   (RVA 0x418DFF0)   ← 输出相机唯一写入点
   Cinemachine.CinemachineVirtualCamera::InternalUpdateCameraState ...
   Cinemachine.CinemachineFreeLook::InternalUpdateCameraState ...
   ...
TARGET 0x418DFF0 (PushStateToUnityCamera) callers=1
   Cinemachine.CinemachineBrain::ProcessActiveCamera      (RVA 0x418D1E0)
```

**【事实】** `private void PushStateToUnityCamera(Cinemachine.CameraState state);` 在 `dump.cs:293909`。`CinemachineBrain::LateUpdate` 在 `0x418C860`、`ManualUpdate` 在 `0x418BCFC`、`UpdateVirtualCameras` 在 `0x418BF0C`、`ProcessActiveCamera` 在 `0x418D1E0`（**注意 `ProcessActiveCamera` 在 asm 头里标了 `[mem]`，方法体不全，要用 `libil2cpp.so` 重打**）。

**【事实】** `CinemachineBrain` 字段（`dump.cs:293804`）：`UpdateMethod m_UpdateMethod`（引擎枚举：FixedUpdate / LateUpdate / SmartUpdate）、`BrainUpdateMethod m_BlendUpdateMethod`、`Camera m_OutputCamera`、`mCurrentLiveCameras`、`<CurrentCameraState>k__BackingField` 等。

**【推断，高】** 默认 `SmartUpdate` ⇒ 每帧 LateUpdate 里 `ProcessActiveCamera` → `PushStateToUnityCamera(state)` → 写 `m_OutputCamera.transform.position/rotation` 和 FOV。所以：

> **结论：相机 transform 是每帧被 follow 链重写的。外部只写一次 transform 会在下一帧被覆盖。**

**【事实】** `CameraCtrl.Update`（`0x02BA1AA8`）本身**不写相机位姿**：asm 里它先看 `[this+0xC9]`（推断是 `m_isCameraRunning`）是否为 0，再取 `[this+0x98]` 调 `Cinemachine.CinemachineBrain::get_IsBlending`（`0x418C638`）与 `get_ActiveVirtualCamera`（`0x418C734`），做的是"混合状态变化 → 发消息"的簿记。
**【坑】** `dump.cs` 的字段偏移注释在这里**偏了 8 字节**：dump 说 `m_cmBrain` 在 `0x040001FF`（第 17 个字段 ⇒ 0x90），但 asm 实测 brain 读的是 `[this+0x98]`。**不要直接拿 dump 的 0x04000xxx 当运行偏移用。**

**【事实】** 另外两个会写相机 transform 的游戏侧函数（`callers.py` 在 Assembly-CSharp 上查 `0x3634E18`/`0x36352FC`，95/11 个调用者里的相关项）：

- `CameraCtrl::ForceUpdateCamBrain`（`0x02BACE7C`）：asm 实读 `get_CmBrain()` → `get_ActiveVirtualCamera` → `TryGetVC(...)`（`0x02B9FA00`）→ 虚调用，并且**自己 `bl` 了 `Transform.set_position`**。
- `CameraCtrl::TransitionShowMain`（`0x02BA8C2C`）：同样会写。
- `CScene::SetPos`（`0x02B9FAAC`）、`CM_DollyBehaviour::UseDolly/Update`（`0x34B9330`/`0x34B90E8`）。

⇒ 即使关掉 brain，**这两处（`ForceUpdateCamBrain` / `TransitionShowMain`）也会在切 VC / 过场时把相机拽走**，方案 2 要把它们一起盯住。

### 2.5 玩家控制器（方案 3 + 输入层）

**【事实】** `Entity_PlayerController : Entity_CharacterController`（`dump.cs:394647-394863`）。

相机相关字段：

```
float _cameraDragPitchSensitivity / _cameraDragYawSensitivity;
AnimationCurve _cameraDragPitchSpeedCurve / _cameraDragYawSpeedCurve;
GameObject m_controlRotationObj;          // 相机朝向的锚（yaw/pitch）
bool m_hasLocalClampRange;
Vector2 m_yawLocalClampRange / m_pitchLocalClampRange;
Vector2 m_joyStickInput;  Vector2 m_cameraDragInput;
bool m_isCameraDraging;
float m_controlRotationPitchInput / m_controlRotationYawInput;
bool m_isInputEnabled / m_isCamInputEnabled / m_isCharInputEnabled;
bool m_isCamYawInvert / m_isCamePitchInvert;
int  m_sceneCamSensitive / m_rvCamSensitive;
```

方法（相机/传送相关）：

| 方法 | RVA | 备注 |
|---|---|---|
| **`TeleportToStreaming(Vector3 position, Vector3 dir)`** | **`0x02DBFA3C`** | 返回 `UniTask`；名字说明会联动流式加载 |
| `BackToSafeZone()` | `0x02DBF8A4` | 内部调 `TeleportToStreaming`（callers 已证） |
| `SetSafePoint(Vector3, Vector3)` / `ForceCheckSafePoint()` | `0x02DBEB04` / `0x02DBEC94` | 改复活点，**副作用最小的传送** |
| **`SetCameraDragInput(Vector2)`** | **`0x02DC1390`** | 直接注入拖拽轴值 |
| `get_CameraDragInput` | `0x02DBE370` | |
| `SetCameraIsDraging(bool)` | `0x02DC1408` | |
| **`AddControlRotationInput(float pitch, float yaw)`** | **`0x02DC0EF8`** | 增量转视角（走内部会被 clamp） |
| **`ForceSetControlRotation(Quaternion)`** | **`0x02DC1688`** | 绝对朝向 |
| **`ForceSetControlRotation(float pitch, float yaw)`** | **`0x02DC173C`** | 绝对朝向（欧拉） |
| `SetClampLocalControlRotation(bool, Vector2 pitchRange, Vector2 yawRange)` | `0x02DC1814` | **解除俯仰限制用这个** |
| `ClampControlRotationPitch` / `ClampLocalControlRotation` | `0x02DC0F7C` / `0x02DC1004` | |
| **`SetCamInputEnable(bool)`** | **`0x02DC1610`** | 关掉玩家对相机的输入 |
| `SetInputEnable(bool)` / `SetCharInputEnable(bool)` | `0x02DC146C` / `0x02DC14F8` | |
| `Update_Input(float)` | `0x02DC0414` | 唯一调 `UpdateCameraInput(float, Quaternion)`（`0x02DC05A4`，callers 已证） |
| `UpdateCameraInput(float, Quaternion)` | `0x02DC05A4` | 每帧把 `m_cameraDragInput` 积成朝向 |
| `CalculateCameraMoveSpeedFactor()` | `0x02DC0E44` | 灵敏度曲线 |
| `set_sceneCameraSensitive(int)` / `set_isCameraYawInvert` / `set_isCameraPitchInvert` | `0x02DC1A70` / `0x02DC19A8` / `0x02DC1A0C` | 设置项 |

**【事实】** `Entity_Character`（`dump.cs:393925-393945`）的传送族（比 player 级更底层）：

| 方法 | RVA |
|---|---|
| `TeleportTo_Reset(Vector3, Vector3)` | `0x01D39348` |
| `TeleportTo_Seamless(Vector3, Vector3)` | `0x01D31CCC` |
| `TeleportTo_SeamlessLocal(Vector3, Vector3)` | `0x01D44354` |
| `TeleportTo_IdlePose(Vector3, Vector3)` | `0x01D45D24` |
| `TeleportTo_Internal(Vector3, Vector3)`（private） | `0x01D4576C` |
| `OnTeleported(from,to,fromDir,toDir,ECharacterTeleportType)` slot 61 | `0x01D46024` |
| `SetMoveWorldTarget(Vector3)` / `(Vector3, float)` | `0x01D45238` / `0x01D452D4` |

### 2.6 输入层：**legacy Input + UGUI 拖拽消息**，不是触摸直读

**【事实】** `grep -cE "EnhancedTouch|UnityEngine\.InputSystem|Touchscreen" dump.cs` = **0** ⇒ 没装新 Input System；`UnityEngine.InputLegacyModule.dll` 在 `dump.cs:145552`。

**【事实】** `callers.py` 结果：

```
0x2DC1390 (SetCameraDragInput)   callers=1 → GameLogic.SceneLogicCtrl::OnUIScreenSlide (RVA 0x1DA2964)
0x2DC1408 (SetCameraIsDraging)   callers=2 → GameLogic.SceneLogicCtrl::OnUIScreenSlide
0x2DC1610 (SetCamInputEnable)    callers=1 → LevelScript.LevelManager::SetPlayerCamInputEnable (RVA 0x1FEC830)
```

**【事实】** `GameLogic.SceneLogicCtrl : GameBase.GameBaseObject`（`dump.cs:561684`）只有一个字段 `Vector2 referenceResolution`，方法里只有 `private void OnUIScreenSlide(UI_DragScreen msg)`（`0x01DA2964`）跟相机有关。

**【事实】** 消息体（`dump.cs:407177`）：

```csharp
public sealed struct UI_DragScreen { Type type; UnityEngine.Vector2 delta; }
public sealed enum   Type { DragBegin, Drag; DragEnd }      // Type 在 UI 命名空间
public sealed struct UI_DragScreenEnableChange { bool isEnable; }
public sealed struct UI_DragScreenFullScreenNeed { bool isNeed; }
```

**【推断，高】** 相机旋转链路 = UGUI 拖拽区（EventSystem）→ 发 `UI_DragScreen` 消息 → `SceneLogicCtrl.OnUIScreenSlide` → `Entity_PlayerController.SetCameraDragInput(delta)` → `UpdateCameraInput` 积分成 `m_controlRotation*` → 写 `m_controlRotationObj` → `CM_Elrond3rdPersonFollow` 用它算相机朝向。

⇒ **注入轴值不需要模拟触摸**：直接发 `UI_DragScreen` 消息，或直接调 `Entity_PlayerController.SetCameraDragInput` / `AddControlRotationInput`。这是本报告给出的一条**推荐路线**。

### 2.7 隐藏 UI（Q5）——**有现成的、带优先级的开关栈**

**【事实】** `UI.UIRootVisibleControl`（`dump.cs:416129`）：

```csharp
int m_currentVisiable;
List<(UIRootVisibleSource, UIRootVisibleType)> scourceChangeVisiable;
Everlasting.UI.Base.UIRoot get_UIRoot();                      0x01D51D34
void Clear(bool exceptLoading);                               0x01D51FC4
void ChangeUIRootVisible(UIRootVisibleSource source, UIRootVisibleType type);  0x01D5244C
void RefreshUIRootVisible();                                  0x01D52168
```

**【事实】** 枚举（`dump.cs:416047` / `416073`）：

```csharp
enum UIRootVisibleSource { Default, Ultimate, SceneAction, SceneCG, FullWindow, InRV, GamePlayTritris, Loading }
enum UIRootVisibleType   { ShowAll, HideHud, HideMain, HideWindows, HidePopups, HideMessages,
                           HideSystems, EnableHideJoystick, HideHudAndMain, HideMainAndEnableHideJoystick }
```

⇒ **`ChangeUIRootVisible(UIRootVisibleSource.SceneAction, UIRootVisibleType.HideHudAndMain)` 就是"干净画面"**；还有 `Clear(true)` 复位。另外有静态入口 `ChangeRootVisible(UIRootVisibleSource, UIRootVisibleType)`（`dump.cs:490954`）、消息 `UI_ChangeRootVisible{source,type}`（`dump.cs:406865`）、`UI_HUD_HideHud{uint charId; bool isHide;}`（`dump.cs:407148`）、流节点 `GameScene.FlowNode.Action.SetUIActive`（`dump.cs:531543`）、`DestroyAllHideUI()`（`dump.cs:304256`）。

### 2.8 截图（Q5）——**有原生"只截场景不截 UI"的通道**

**【事实】** `UI.Components.ScreenCaptureBehaviour : HG.Utility.HGComponentSingleton<...>`（`dump.cs:483804`）：

```csharp
void CreateCaptureRequest(int delay, CancellationToken token, OnCaptureFinished finishedAction,
                          CaptureRequestType type, Texture2D texture2D);     0x02880F08
void CreateCaptureRequest(CaptureRequest request);                           0x02880FD4
void CaptureFinished();                                                      0x02881930
void CancelAllRequest();                                                     0x02880DE8
void Release();                                                             0x02881BA4
private void LateUpdate();                                                   0x02881E38
RenderTexture m_captureTexture / m_captureBackBuff;  RTHandle ...
float _scaleFactor / _blurStrenght;   float MAX_TIME_COUNT;
```

**【事实】** `enum CaptureRequestType { NONE, UI, SCENE }`（`dump.cs:483707`）、`enum CaptureState { Pending, Executing, Done }`、`struct CaptureRequest { int delayFrame; CaptureState state; CancellationToken token; OnCaptureFinished onCaptureFinished; CaptureRequestType requestType; CaptureMatParam param; float scaleFactor; float blurStrength; Texture2D targetTexture; RenderTexture targetRT; RTHandle targetRTHandle; }`。

⇒ **`CaptureRequestType.SCENE` 就是不含 UI 的场景截图**，结果落 `Texture2D`（自己给）。这比外部 `adb screencap` 好：不受 HUD 干扰、可控分辨率（`scaleFactor`）。字符串 `_ScreenCaptureBackBuff / _ScreenCaptureBackBuffer / _ScreenCaptureRT`（`strings.txt:12257-12259`）佐证。

**【事实】** 没有 `Photo` / `拍照` / `PhotoMode` 字符串（`grep -inE "Photo|拍照" strings.txt` 0 命中）⇒ **游戏没有拍照模式**。

### 2.9 光照 / Volume（Q6）——**由相机位置驱动**

**【事实】** `LightManager : Managers.ManagerBase`（`dump.cs:404394`）：

```
GameObject m_lightRoot;  UnityEngine.Light m_directionalLight;
int m_preUsedPoiLightSettingIndex / m_preUsedLightLocalSettingIndex;
bool m_useOverrideSetting / m_useCustomMainLightColor;
LightSetting m_overrideLightSetting;
List<LightPOIChunkSetting> m_usedLightPoiChunkSettings;
LightPOIChunkSetting m_globalLightSetting;

private void OnUpdate(float)                                0x03307950
private void UpdateLight(bool changeColor)                   0x033079E0
private bool CheckSpecialArea(Vector3 cameraPos, bool)       0x03307C6C
private void UpdateLightByPosition(Vector3 cameraPos, bool)  0x03307BB0
private void SetLightColorAndPreUsedIndex(Color,int,int,bool) 0x03307F44
private void SetLightPropertiesAndPreUsedIndex(LightSetting,int,int,bool) 0x03307E18
void LoadPoiChunkSetting(LightPOIChunkSetting)               0x03307FF0
void UnloadPoiChunkSetting(LightPOIChunkSetting)             0x033080B0
void EnableOverrideSetting(LightSetting)                     0x033081E8
void SetMainLightColor(Color)                                0x03308380
void DisableOverrideSetting()                                0x033083F8
```

**【事实】** `struct LightSetting { Vector3 rotation; Color color; float intensity; float shadowStrength; }`；`LightLocalSetting { LightSetting lightSetting; OrientedBounds Bounds; center/size/yRot }`；`LightPOIChunkSetting : MonoBehaviour { bool isGlobalSetting; LightSetting defaultLightSetting; List<LightLocalSetting> lightLocalSettings; OnEnable 0x03308960 / OnDisable 0x03308A14 }`。

**【事实 + asm 实读】** `LightManager.UpdateLight` 的 asm（RVA `0x033079E0`）关键片段：

```
03307A34  ...                     ; if (IFix 补丁) → 走 patch
03307AB8-0x3307AD4               ; 接口派发拿到一个对象（接口类型 token 0x6943000+0x520）
03307B24  bl 0x2AA033C            ; Object::op_Equality  ← 判空
03307B54  bl 0x2AA033C            ; 再判一次 [this+0x60]（m_directionalLight）
03307B68  bl 0x324C088            ; Component::get_transform
03307B74  bl 0x3634D68            ; Transform::get_position
03307B7C  bl 0x1DD1984            ; GameLogic.SceneCoordinate::GetWorldPos(Vector3)
03307B94  bl 0x3307BB0            ; UpdateLightByPosition(pos, changeColor)
```

（`rva_index.py resolve` 逐个确认了 `0x324C088=Component.get_transform`、`0x3634D68=Transform.get_position`、`0x2AA033C=Object.op_Equality`；`0x1DD1984` 对应 `dump.cs` 里 `SceneCoordinate.GetWorldPos`，`GetScenePos` 是 `0x01DD18D0`。）

**【推断，高】** 那个"对象"是主相机（`ICameraCtrl.MainCamera`）：参数名就叫 `cameraPos`，且同一个接口 token 也出现在 `HGPoiManager.OnUpdate`（§2.10）。

⇒ **太阳的 rotation / color / intensity / shadowStrength 每帧按"相机落在哪个 `LightLocalSetting.Bounds` OBB 内"切换**；`LightPOIChunkSetting.OnEnable` 把 chunk 的配置塞进 `m_usedLightPoiChunkSettings`，按加载/卸载动态进出。

**【事实】** Volume 侧：

- `SetVolumeWeightAnimated : MonoBehaviour`（`dump.cs:399801`）：`Volume _volume`、`AnimationCurve weightCurve`、`float duration`、`_accumulatedDuration`；`Awake 0x0288BF44 / Start 0x0288BFD4 / OnEnable 0x0288C0E8 / Update 0x0288C140 / EvaluateWeight 0x0288C044` ⇒ 有关键帧式的 Volume 权重动画（进出某个区域时淡入淡出）。
- `UnityEngine.Rendering.VolumeManager.Update(VolumeStack stack, Transform trigger, LayerMask layerMask)`（`dump.cs:186804`）⇒ **URP 的 Volume 混合本来就是按 `trigger`（= 相机 transform）位置混合非全局 Volume 的**。
- 其它：`VolumetricBoxFogManager / VolumetricBoxFogInstance / VolumetricBoxFogUtils`、`HLODVolumeManager`、`AnimatableVolumeHelper / AnimatableVolumeComponentBase / AnimatableVolumeComponentMapping`、`OccluderVolumeManager`、`SetMainLightColor : MonoBehaviour`、`LightTagSwitch`、`FaceLightAdjustData`、`LookDevData : ScriptableObject{SphericalHarmonicsL2 probeL2; Texture reflectTex}`。

⇒ **相机移动会改变 Volume 混合，也会改变太阳。** 拍参考帧必须：先固定机位 → 等 `LightPOIChunkSetting` 稳定（`subEnvCachedTime`）→ 再拍；不同机位之间的光照**不可假定一致**。

### 2.10 子关卡 / POI 加载（Q7）——**按 view/camera 位置，初次加载按 player**

**【事实】** `HGLod.HGPoiManager : Managers.ManagerBase`（`dump.cs:503966`）：

```csharp
List<HGPoi> m_poiData;
Dictionary<string, GameObject> m_loadedPoiDict;
Dictionary<string, GameLogic.POIChunkRoot> m_loadedPoiChunkRoot;

private void OnUpdate(float deltaTime);                                        0x02EEBB5C
private void UpdatePoiNoTask(UnityEngine.Vector3 viewPos);                     0x02EEC17C
Cysharp...UniTask UpdatePoi(Vector3 viewPos, bool isTeleport, bool updateLOD);  0x02EEC86C
void GetLoadPoi(List<Vector3> viewPosList, List<string> loadPoiList, List<string> unloadHlodList); 0x02EECA5C
Cysharp...UniTask UpdateSubEnvironmentOnce(Vector3 viewPos);                    0x02EECE4C
void GetLoadUnloadPoi(Vector3 viewPos, List<string>, List<string>, bool, bool); 0x02EEC258
```

**【事实】** `HGPoiManager.OnUpdate` 的 asm 调用序列（`rva_index.py scan ... 2EEBB5C`）：

```
0x2AA0470  UnityEngine.Object::op_Implicit
0x324C088  UnityEngine.Component::get_transform
0x3634D68  UnityEngine.Transform::get_position
0x363CCBC  UnityEngine.Vector3::get_zero
0x363D84C  UnityEngine.Vector3::op_Inequality      ← 位置 != zero 才继续
...        → UpdatePoiNoTask(viewPos) / UpdateSubEnvironmentVisibility(viewPos)
```

**【推断，中高】** 这里取的是**主相机**位置（与 `LightManager.UpdateLight` 同一接口 token `0x6943000+0x520`，参数名 `viewPos`）。⇒ **自由相机飞到远处会照常触发远处 chunk / HLOD 的加载与卸载**——这对我们是好事。

**【事实】** `StreamingLoadProcessor`（`dump.cs:562197`）的私有方法签名是硬证据：

```csharp
private UniTask _LoadScenePoi(UnityEngine.Vector3 playerPos, List<string> needLoad);   0x021B7C18
private void    _UnloadScenePoi(List<string> needUnload);                              0x021B7754
```

⇒ **首帧/传送时的场景 POI 装载按玩家位置**（`playerPos`），此后的可见性/HLOD/DynamicEnv 按 `viewPos`。

**【事实】** `POIChunkRoot : MonoBehaviour`（`dump.cs:561187`）：

```csharp
string m_streamingPath;
OrientedBounds m_streamingOrientedBounds;
float m_hlodDistance;                    // 已知 ≈100
float m_subEnvironmentCachedTime;        // 已知 ≈10
List<OrientedBounds> m_hlodUnloadOrientedBoundsList;
List<POISubEnvironment> m_poiSubEnvironments;

bool CheckNeedUpdateSubEnvironmentVisibility(Vector3 scenePos);                 0x0241AA3C
UniTask UpdateSubEnvironmentVisibility(Vector3 scenePos, bool isFirstTime);     0x0241B00C
UniTask UpdateSubEnvironmentVisibility(List<Vector3>, bool);                    0x0241B1F0
UniTask UpdateHLODVolumeOnce(Vector3 scenePos);                                 0x0241B3AC
bool _IsPosNeedsLoadEnvironmentPrefab(Vector3 worldPos, int subEnvIndex);       0x0241ABD4
bool _IsPosNeedsLoadEnvironmentHLOD(Vector3 worldPos, int subEnvIndex);         0x0241AEA0
```

**【事实】** `callers.py` 实测：

```
0x241B00C callers=2:
   HGLod.HGPoiManager::<UpdatePoiNoTask>g__UpdateSubEnvironmentVisibility|7_1  (RVA 0x2EEC6C8)
   <<UpdateSubEnvironmentOnce>g__UpdateSubEnvironment|0>d::MoveNext             (RVA 0x34D03E0)
0x241B1F0 / 0x241B3AC callers=1: 同上 MoveNext
```

其它相关：`ElrStreamingChunk`（`dump.cs:115513`）、`StreamingChunkData`（115625）、`ElrStreamingSettings : ScriptableObject`（115669）、`ElrSceneChunk`（116560）+ `ElrSceneChunkNear / Middle / Far / MainPath` + `ElrSceneChunkPool`、`StreamingSceneLoader : GameLogic.Loader.BaseLoader<Stage,Param>`（562727）、`Scene_SetDynamicEnvActiveAndLoad : GameScene.FlowNode.Base.BaseFlowActionAsync`（530990）。

### 2.11 GM / 调试入口（Q1）

#### (a) `GameDebugPanel`（反射式 GM 面板，**带 GM 按钮生成器**）

**【事实】** `UI.Panels.GameDebugPanel : Everlasting.UI.Base.Panel<UI.Panels.GameDebugDataSet, UI.Panels.GameDebugView>`（`dump.cs:432745-432880`）：

```csharp
RawImage OCPreviewDepthTexture;
int maxCustomDebugBtnNormalHotKeyLen;      // ctor 里写死 2
string m_oldNormalHotKey;  string SETTING_PATH;
CustomDebugBind m_CustomDebugBind;
Type[] renderFeatureTypes;
List<uint> m_battleCharacterIds;
uint LOCK_HP_BUFF_ID;  string LOCK_HP_KEY;
BattleTimeScaleData m_battleTimeScaleData;
uint m_currentCharId;
Dictionary<Type, List<KeyValuePair<MethodInfo, string>>> m_customDebugDict;   ← 反射方法表
CustomDebugBtnListArrayElement m_nowBindCustomDebugBtn;
string REMOTE_INSPECTOR_NAME;                  ← 指向远程 inspector
string _versionInfo;
GameTimeScaleHandle s_debugTimeScaleHandle;
int saveIndex;  bool isAutoSave;

protected virtual void OnShow(object param);                  slot 26  0x024B20C4
private void ButtonHandle(Everlasting.UI.Base.PanelEvent);             0x024B5588
private void SetHotKeyCode();                                          0x024B66B4
private void SaveCustomDebugBtn();                                     0x024B6660
private void LoadCustomDebugBtn();                                     0x024B45D0
private void Update();                                                 0x024B6A90
private void OnClose();                                                slot 27  0x024B6BF4
private void InitPerformanceSetting();                                 0x024B6E78
internal static IEnumerable<(string, Action)> <OnShow>g__GMBtns|20_2(); 0x024B3FB8   ← 名字就叫 GMBtns
private static UniTask<UniTask> ShowEndingInteract();                  0x024B69A8
```

**【事实】** `CustomDebugBind : Sirenix.OdinInspector.SerializedScriptableObject`（`dump.cs:410088，字段 List<CustomDebugBindData> list`）+ `CustomDebugBindData`（410067）⇒ 可以把**任意 static 方法**绑成按钮。配套 `CustomDebugBtnListArrayElement`（431180）、`CustomDebugMethodBtnListArrayElement`（431331）、`GameDebugDataSet`（432054，字段含 `_IsShowCustomDebugWindow`、`_IsShowCustomDebugMethodBindWindow`、`CustomBtnArrayLisGm`、`BattleTimeScale`、`CullingDistanceNum`、`BuffId`、`GraphicsLog`）。

**【事实】** `Update` 的 asm（asm 行 532837 起，RVA `0x024B6A90`）实读：拿 `[this+0x88]`（=2，`maxCustomDebugBtnNormalHotKeyLen`）与某 int 比，调 `0x470e7f8(x0, 0, len)`（像 `String.Substring`）、`0x24ab1a0` 写回、`0x470d66c`（像按键判定）成立后调 `SetHotKeyCode`。
**【推断，中】** 有热键机制；Android 上没有物理键盘，但 MuMu 可用 `adb shell input keyevent` 送按键。

**【事实】** 全 dump.cs 里除自身与 IFix 代理外**没有别处引用 `GameDebugPanel`**（`grep -n GameDebugPanel` 只有 `dump.cs:432745` 与 602949-603045 的 IFix 行）⇒ **不是 C# 里 `Open(id)` 打开的**，是 Everlasting UIBind 框架按 prefab / 面板名绑定（`strings.txt:7559` 有 `Panels/{0}`）。**⇒ 它到底会不会在 release 出现，dump.cs 判不了，要看包内 UI prefab 清单或运行时。**

#### (b) `RemoteInspector`（**游戏内 HTTP JSON 服务，可反射调用任意方法**）

**【事实】** `RemoteInspectorRuntime.dll`（`dump.cs:372098-383372`，450 类型）里有：

```csharp
// dump.cs:379109
public class ServerHttpJsonPost : UnityEngine.MonoBehaviour {
    short listenPort;                                   // 序列化字段 → 端口写在 prefab 上
    Dictionary<string, Handler> handlers;
    System.Net.HttpListener httpListener;
    Queue<System.Action> mainThreadJobs;
    void AddHandler(string urlPath, Handler handler);  0x02A277B0
    void RemoveHandler(string urlPath);                0x02A23618
    private void Start();                              0x02A2781C   ← HttpListener.Start
    private void Update();                             0x02A27994
    private void TryRunAMainThreadJob();               0x02A27998
    private void ListenerCallback(IAsyncResult);       0x02A27B58
    private void HandleRequest(HttpListenerRequest, HttpListenerResponse, Handler); 0x02A27D30
}

// dump.cs:379153
public class ServerRemoteInspector : UnityEngine.MonoBehaviour {
    ServerHttpJsonPost _httpServer;
    HttpNetworkServer   _httpServerAdapter;
    ServerRemoteInspector _instance;
    private void Awake();  0x02A28144
    private void Start();  0x02A2822C
    private int HandlerConnectionTest(byte[] reqBuf, byte[] outBuf);  0x02A284A4
}
```

**【事实】** 请求/响应模型齐全，全是可远程调用的：`RemoteMethodCall` / `RemoteMethodCallResult` / `RemoteMethodArgument` / `RemoteMemberOptions` / `ChangeGameObjectReq|Res` / `RemoteType` / `RITypeCache.FromAqn(string aqn, bool throwException)`（`0x02A1B3C4`，**按程序集限定名解析 `System.Type`**）、`HandlerManager / HandlerApplyGameObject / HandlerApplyStaticObject / HandlerContextMenuGameObject / HandlerRefreshHierarchy / HandlerRefreshGameObject / HandlerRefreshStaticObjects`、`HelperRemoteGameObjectCreator`、`HelperSceneList`，序列化用 ZeroFormatter。
**字符串证据**：`RemoteInspectorServer`、`RemoteInspectorTemp`（`strings.txt:8097-8098`）、`[RemoteInspector-`（11270）。

**【推断，中】** 这是一个**开发期用的"远程 Unity Inspector"**：PC 端连设备上的 HTTP 端口，能看层级、改字段、**调用方法**。如果它在 release 里被实例化，那就是**方案 1 的最优解**（不需要 frida、不需要改包）。
**【未验证】** 是否 release 可达、端口号、是否有鉴权、是否只在 `DEVELOPMENT_BUILD` 下 `AddComponent`。见 §7 的 30 秒验证法。

#### (c) 其它 GM/调试物

**【事实】**

- `Tools.GmKeySimulation`（`dump.cs:489385`，只有一个 `.ctor` `0x03287700`，无字段）+ `GmKeySimulationSetting : ScriptableObject`。
- `enum GmKeySimulationOperation_Map { GM_KEY_SIM_MAP_ATTACK, GM_KEY_SIM_MAP_INTO, GM_KEY_SIM_GO_UPWARD, GM_KEY_SIM_GO_DOWNWARD, GM_KEY_SIM_GOD_MOD }`
- `enum GmKeySimulationOperation_Battle { GM_KEY_SIM_DEFENSIVE_COUNTERATTACK, GM_KEY_SIM_SPEED_UP, GM_KEY_SIM_SPEED_DOWN, GM_KEY_SIM_R1, GM_KEY_SIM_R2, GM_KEY_SIM_R3, GM_KEY_SIM_SKIP, GM_KEY_SIM_SWITCH, GM_KEY_SIM_BG }`
  ⇒ **QA 用的按键模拟**（含 `GOD_MOD`），不直接移动相机。
- `AchievementDebugPanel`（430650）、`SaveCloudDebugPanel`（451805）、`SDKDebugButtonGroup : MonoBehaviour`。
- `EnvironmentDetectDebug : HG.Utility.HGComponentSingleton<EnvironmentDetectDebug>`（`dump.cs:401247`）——**类体只有 `.ctor`（`0x02DC4250`），零字段、零方法** ⇒ 名字唬人，实际是空壳。
- 设置面板里真有相机选项：`UI.Panels.CameraYawInvertSettingEntryValueHandler : BasicGameplaySettingEntryValueHandler<bool>`（`dump.cs:459869`）、`CameraPitchInvertSettingEntryValueHandler`（459889）、`SceneCameraSensitiveSettingEntryValueHandler : BasicGameplaySettingEntryValueHandler<int>`（459909）、`RVCameraSensitiveSettingEntryValueHandler`（459929）；字符串 `ui_system_settings_gameplay_CameraSensitivityInScene` / `...InRV`（`strings.txt:756-757`）。
- `UnityEngine.Rendering.FreeCamera`（`dump.cs:182346`，**在 Unity.RenderPipelines.Core.Runtime.dll，不是游戏代码**）：`m_LookSpeedController / m_LookSpeedMouse / m_MoveSpeed / m_MoveSpeedIncrement / m_Turbo` + `kMouseX/kMouseY/kRightStickX/kRightStickY/kVertical/kHorizontal/kYAxis/kSpeedAxis`，`OnEnable 0x04750A74 / RegisterInputs 0x04750ACC / UpdateInputs 0x04750B20 / Update 0x04750D60`。**它是 SRP 的调试自由相机**（`[推断]` 游戏从未实例化它）；但因为类被编进包里，**运行时可 `AddComponent` 出来**——是一个"白送的自由飞行相机"，只是它读 legacy Input 轴（Android 无鼠标，需要另行喂轴或改字段）。

### 2.12 反调试 / 完整性校验（Q8）——**C# 层没有**

**【事实】** 以下检索**全部 0 命中**：

| 关键词 | 结果 |
|---|---|
| `xposed` / `frida` / `magisk` / `rootbeer` / `safetynet` / `gameguardian` / `anti-cheat`/`anticheat` | 0 |
| `isEmulator` / `IsEmulator` | 0（只有 `Managers.CoroutineMgr._DelayFuncEmulator` 这种同名巧合） |
| `isDebuggerConnected` | 0 |
| `getPackageInfo` / `PackageInfo` / `get_Signatures` / `CheckSignature` / `VerifySignature` | 0（`SignaturesAreEqual` 是 System.Reflection 的内部工具） |
| `Tamper` / `tamper` | 0 |
| `Application.genuine` / `genuineCheckAvailable` | 只有引擎 API 定义（`dump.cs:125769/125771`），**没有任何游戏类包一层去调** |
| `Cheat` / `Hack` / `SpeedHack` / `GMCommand` / `DeveloperConsole` | 0（只有引擎 `Debug.ClearDeveloperConsole`） |

**【事实】** `EnvironmentDetect`（`dump.cs:401223`）是 `Sirenix.OdinInspector.SerializedScriptableObject`，同族的是 `CliffDetective`、`JumpableGapDetective`、`EnvironmentBaseDetective` —— 这是**场景地形探测（找可跳跃的缺口、崖壁）**，跟设备环境检测无关。

**【推断，中】** 保护主要不在 C# 层：`.so` 的方法体 TPRT 加密（你们已知）是**静态**保护；`IFix` 的 `WrappersManagerImpl.IsPatched/GetPatch` 在每个方法头都在跑（asm 里到处是 `mov w0,#0xNNNN; bl 0x1AD65FC` → `IsPatched`），但那是**热更新基础设施**，不是反调试。
**【未验证】** native 侧（`libil2cpp.so` 的 `JNI_OnLoad` / `ptrace` 自检 / `/proc/self/maps` 扫描）本报告没查——那需要另开 native 审计。

---

## 3. 数字

| 项 | 值 | 来源 |
|---|---|---|
| dump.cs 规模 | 630,464 行 / 25,426,761 B | `wc -l` / `ls -l` |
| 类型 / 方法 / 字段 | 18,943 / 125,980 / 103,533 | `stats.json` |
| 有 RVA 的方法 | 112,502 | `stats.json` |
| asm 里 `bl` 条数（Assembly-CSharp） | 269,023 | `grep -c "bl "` |
| `rva_index.tsv` 条目 | 112,501 | `rva_index.py build` |
| `Transform.set_position` 在 Cinemachine 的调用者 | 18（其中 `PushStateToUnityCamera` 是 brain 的**输出相机写入点**；其余写的是 VC 自身/target group/dolly 的 transform） | `callers.py` |
| `PushStateToUnityCamera` 调用者 | 1（`ProcessActiveCamera`） | `callers.py` |
| `Transform.set_position` 在 Assembly-CSharp 的调用者 | 95（相机相关 2：`ForceUpdateCamBrain`、`TransitionShowMain`） | `callers.py` |
| 新 Input System 命中 | **0** | `grep -c` |
| 反调试/完整性关键词命中 | **0**（7 组关键词） | 见 §2.12 |
| `Photo`/`拍照` 命中 | **0** | `grep -inE` |
| `CameraProxy*` 字段引用 | **0**（除定义/IFix） | `grep -n CameraProxy` |

---

## 4. 结论：逐条回答

### ① 有没有现成的自由视角 / 拍照 / GM 入口？

**没有"自由视角"开关，没有"拍照模式"。** 但有 **3 个"半成品入口"**，按可用性排序：

1. **`CameraCtrl.UseGameplayFocusCamera(Vector3 pos, Quaternion rot)`（`0x02BA658C`）** —— 游戏自己就有一个"在指定位置和朝向起一个相机"的函数（配套 `VC_Scene_GamePlay_Focus` / `VC_Scene_GamePlay_Focus_Parent_Pos`），**这是最像"自由相机"的现成原语**。能否用它"定住"取决于它是否会跟 `VC_Scene_Follow` 抢优先级（`SetVCPriority` 可调）。
2. **`RemoteInspector` HTTP 服务** —— 如果 release 里实例化了，可以直接 HTTP 调上面这个方法，**零 frida 成本**。未验证。
3. **`GameDebugPanel`** —— 反射式 GM 面板（可绑任意 static 方法 + 热键），但**打开路径不在 C# 里**（没有 C# 引用），且可能只在内部包存在。未验证。

### ② 主相机控制器 + 驱动方法 + RVA；transform 是否每帧被 follow 重写？

- **控制器**：`CameraCtrl`（不是 MonoBehaviour，是 `GameBaseObject`，由 `TickerGroup` 驱动），持有 `CinemachineBrain m_cmBrain` 与 `m_mainCamera`。
- **每帧驱动链**：
  `CinemachineBrain.LateUpdate`（`0x418C860`）/`ManualUpdate`（`0x418BCFC`）→ `UpdateVirtualCameras`（`0x418BF0C`）→ `ProcessActiveCamera`（`0x418D1E0`）→ **`PushStateToUnityCamera(CameraState)`（`0x418DFF0`）→ `Transform.set_position` + `set_rotation`**。
  姿态由 `CM_Elrond3rdPersonFollow.MutateCameraState`（`0x034BA114`）算，碰撞由 `CM_ElrondCollisionSpring` 修。
- **`CameraCtrl.Update`（`0x02BA1AA8`）本身不写位姿**（只做混合状态簿记 + 发消息）。
- **⇒ 是的，相机 transform 每帧被 follow 逻辑重写。** 这一条对方案 2 是决定性的：**必须 hook 到这条链，或者关掉 brain 并保证没有别人再写。**

### ③ 是否用 Cinemachine？

**是，而且是重度使用**：`Cinemachine.dll` 186 类型全在包里；场景跟随 / 战斗 / 对话 / 技能树 / 过场全走 VC；另自研了 `CM_Elrond3rdPersonFollow`（`CinemachineComponentBase`）、`CM_ElrondCollisionSpring`（`CinemachineExtension`）、`CinemachineGroupCamera`、`CM_DollyBehaviour`，以及 blend 规则 `CameraBlendAdditionalRule` + `CameraBlendTable`（表在 `Excel/camerablendTable.bytes`）、对话 VC 表 `Excel/conversationvirtualcameraTable.bytes`。

### ④ 玩家角色控制器（方案 3）

**`Entity_PlayerController : Entity_CharacterController`**（`dump.cs:394647`），底层角色是 `Entity_Character`。

- 首选：`Entity_PlayerController.TeleportToStreaming(Vector3 position, Vector3 dir)` **`0x02DBFA3C`**（会联动流式加载）。
- 备用：`Entity_Character.TeleportTo_Reset(Vector3, Vector3)` **`0x01D39348`**；`TeleportTo_Seamless` `0x01D31CCC`；`TeleportTo_IdlePose` `0x01D45D24`。
- 「改复活点」路线（副作用最小）：`SetSafePoint(pos, dir)` `0x02DBEB04` + `BackToSafeZone()` `0x02DBF8A4`。
- 转向：`ForceSetControlRotation(pitch, yaw)` `0x02DC173C` 或 `AddControlRotationInput(pitch, yaw)` `0x02DC0EF8`；**别忘了先 `SetClampLocalControlRotation(false, ...)` 解除俯仰范围**。

### ⑤ 有没有隐藏 UI 的开关？

**有，而且是一套带优先级来源的栈**：`UI.UIRootVisibleControl.ChangeUIRootVisible(source, type)`（`0x01D5244C`），`type` 取 `HideHud` / `HideMain` / **`HideHudAndMain`** / `HideWindows` / …；复位用 `Clear(true)`（`0x01D51FC4`）。
另有消息 `UI_ChangeRootVisible{source,type}`、`UI_HUD_HideHud{charId,isHide}`、流节点 `SetUIActive`。
**截图本身还有更省事的**：`ScreenCaptureBehaviour.CreateCaptureRequest(..., CaptureRequestType.SCENE, texture)`（`0x02880F08`）—— **`SCENE` 类型就是不含 UI 的场景图**。

### ⑥ 天气/时间/Volume 谁控制？相机移动会不会改变 Volume 混合？

- **太阳**：`LightManager.UpdateLight`（`0x033079E0`）每帧 → `UpdateLightByPosition(cameraPos, changeColor)`（`0x03307BB0`）→ 按 `LightLocalSetting.Bounds`（OBB）/`LightPOIChunkSetting` 切 `LightSetting{rotation,color,intensity,shadowStrength}`。asm 实读确认它取 `transform.position` → `SceneCoordinate.GetWorldPos`。
- **Volume**：`SetVolumeWeightAnimated`（关键帧权重动画）+ URP `VolumeManager.Update(stack, trigger, layerMask)`（`trigger` = 相机 transform）。**非全局 Volume 按相机位置混合是引擎行为**。
- **没有独立的"时间系统/天气系统"类**（类名扫描里没有 `TimeOfDay` / `Weather` / `DayNight`）；时间感来自**分区 OBB + Volume 权重**。
- **⇒ 会变。** 相机移动 → 换 `LightLocalSetting` → 太阳变 → 同时换 Volume 混合。**参考帧的"同一套光照"不能被假定，必须每张图记录当时的 sun/volume 状态**（可以读 `m_directionalLight` 的 rotation/color/intensity 落盘）。

### ⑦ 子关卡加载是按相机还是按玩家位置？

**两者都有，分工不同：**

- **初次/传送装载**：`StreamingLoadProcessor._LoadScenePoi(Vector3 playerPos, List<string>)`（`0x021B7C18`）—— **按玩家**。
- **运行时可见性 / 子环境 / HLOD**：`HGPoiManager.OnUpdate` → `UpdatePoiNoTask(viewPos)` / `UpdateSubEnvironmentOnce(viewPos)` / `POIChunkRoot.UpdateSubEnvironmentVisibility(scenePos)`（`0x0241B00C`）—— **按 view（推断=主相机）**。asm 里是 `transform.position` + `Vector3.zero` 判空。
- 参数：`POIChunkRoot.m_hlodDistance`（已知 100）、`m_subEnvironmentCachedTime`（已知 10）、`m_hlodUnloadOrientedBoundsList`；`POIChunkRoot.CheckNeedUpdateSubEnvironmentVisibility` 做脏检查。

**⇒ 自由相机飞到远处，能带出远处的子环境/HLOD（好事）；但如果只加载"玩家附近"的 chunk（`playerPos`），远处可能只有 HLOD 没有精细子环境。** 想拍远处精细内容，得**同时**传送玩家过去（或调 `UpdatePoi`/`UpdateSubEnvironmentOnce` 手动喂 viewPos）。

### ⑧ 有没有反调试 / 完整性校验？（列类名）

**C# 层：没有。** 见 §2.12 的 7 组关键词 0 命中；唯一像的两个都是假的：`EnvironmentDetectDebug`（空壳，只有 ctor）、`EnvironmentDetect`（地形探测 ScriptableObject）。
`IFix.WrappersManagerImpl.IsPatched/GetPatch` 在每个方法头都跑，但那是热更新，不是检测。
**⚠ native 侧未查**（`libil2cpp.so` 的 ptrace 自检 / maps 扫描 / JNI_OnLoad）——这是本报告的最大盲区，方案 2/3 前建议单独审一遍。

### ⑨ 四方案可行性

| 方案 | 可行性 | 卡点 |
|---|---|---|
| **(1) 用原版自带入口** | **部分可行，且可能是最优** | 没有自由视角/拍照模式；但 `UseGameplayFocusCamera(pos,rot)`（`0x02BA658C`）就是"起一个指定机位的相机"。两条免 hook 的启用通道待验证：`RemoteInspector` HTTP 服务 / `GameDebugPanel`。**卡点**：只对已加载的区块有效；相机离开玩家后 `VC_Scene_Follow` 可能抢回优先级（`SetVCPriority` 要一起调）；光照会随相机位置变 |
| **(2) 运行时挂钩覆盖相机 transform** | **可行，推荐；但落点不是 `Camera.transform`** | 唯一输出点是 `CinemachineBrain.PushStateToUnityCamera`（`0x418DFF0`，private，参数 `CameraState`）。三种打法：①**hook 它，改 `state`（RawPosition/RawOrientation/Lens）**——最干净，一帧一次，不影响别的系统；②`brain.enabled=false` + 自己在 `LateUpdate` 之后写 transform——简单但**必须同时压住 `CameraCtrl.ForceUpdateCamBrain`(`0x02BACE7C`) 与 `TransitionShowMain`(`0x02BA8C2C`)**，否则切 VC/过场会拽走；③hook `CM_Elrond3rdPersonFollow.MutateCameraState`(`0x034BA114`)——最贴合 follow 语义但要在结构体上算。**卡点**：`ProcessActiveCamera` 在 asm 里标 `[mem]`（方法体不全），要 hook 那个得从 `libil2cpp.so` 按 RVA 重打；Cinemachine 的 `CameraState` 是 struct（传参按值/指针要现场确认）；ARM64 + IL2CPP 下 hook 私有方法要处理 `IFix` 包装（`<>iFixBaseProxy_*`） |
| **(3) 传送玩家让相机跟着走** | **最省事、当天可出图；但自由度低** | 有现成 API（`TeleportToStreaming` / `TeleportTo_Reset`）。**卡点**：①相机仍受 `armOffset`/`pitchRange`/碰撞弹簧约束，**拍不到贴墙、仰角极端、离角色 >臂长 的机位**；②`TeleportToStreaming` 是 `UniTask` 且会触发加载，**要等 `POIChunkRoot` 稳定**（`subEnvCachedTime`）；③传送后 `LightLocalSetting` / Volume 会变，光照要重新对齐；④角色会掉进"不安全区域"被 `CheckSafePoint` 拉回（`m_safePointChechTickId`），要盯 `m_movementLimit`/`SetSafePoint` |
| **(4) 重打包 APK** | **不推荐** | 磁盘 `.so` 方法体 TPRT 加密（只有内存 dump 是明文）+ 需重签名 + 1.34 GB 包体 + 每次迭代都要重装。**投入产出比最差**；除非 (1)(2) 全堵死 |

**推荐次序：先花 30 分钟验证 (1) 的两条免 hook 通道（§7.1/7.2）；不通就上 (2) 的 ①（hook `PushStateToUnityCamera`）；(3) 作为"当天要图"的兜底。**

### ⑩ 没查到的部分

1. **`RemoteInspector` 是否在 release 实例化 / 端口 / 鉴权** —— 只能运行时验（§7.1）。
2. **`GameDebugPanel` 的打开路径** —— 不在 C#，在 prefab/面板绑定里；`strings.txt:7559` 只有 `Panels/{0}` 模板。
3. **`0x6943000+0x520` 那个接口类型的真名** —— asm 里只有类型 token 地址，没解析到具体 `Il2CppClass`；所以"LightManager / HGPoiManager 取的是不是主相机"是**中高置信推断**，不是事实。
4. **native 侧反调试**（ptrace / maps / JNI_OnLoad）—— 未查。
5. **`CinemachineBrain.m_UpdateMethod` 在 prefab 里的实际值**（SmartUpdate / LateUpdate / FixedUpdate）—— 在 `CM_Brain` prefab 里，未读。
6. **`VC_Scene_Follow` 的 `pitchRange` / `armOffset` / `m_Follow` / `m_LookAt` 实际数值** —— 在 prefab 里，未读。
7. **`ProcessActiveCamera` 的完整方法体** —— asm 标 `[mem]` 被截，要重打。
8. **`UI_DragScreen` 的上游发送者**（哪个 UGUI 拖拽区、有没有灵敏度曲线在 UI 侧）—— 未查。
9. **`CameraFovFit`（`dump.cs:481828`）与 `CameraOcclusionAlpha`（`dump.cs:390714`）会不会在相机移动后改画面** —— 未读实现（`CameraOcclusionAlpha` 有 `Update` `0x02BAF098`，看起来是战斗内的遮挡透明化，场景下可能不生效）。
10. **`SceneCoordinate` 的 `IS_ENABLE` / `s_worldOffset` 在 c01 是否非零** —— 若非零，`GetWorldPos` 会平移，影响喂给 `UpdateLightByPosition` / `UpdateSubEnvironmentVisibility` 的坐标语义。

---

## 5. 坑

1. **`dump.cs` 只有签名，没有方法体。** 本报告凡是"这个方法做了什么"，除标了 asm 实读的以外都是**推断**。
2. **`dump.cs` 的字段偏移注释不可直接当运行偏移**：`CameraCtrl.Update` asm 实测 brain 在 `[this+0x98]`，而 dump 注释把 `m_cmBrain` 写成 `0x040001FF`（按顺序算是 0x90）。**差 8 字节**。要偏移请从 asm 反推。
3. **`work/disasm.py` 的 `limit_insn=400` 截断**：`CinemachineBrain::ProcessActiveCamera`、`MemCopy` 类长函数在 asm 里被标 `[mem]` 且体不全。
4. **`pseudo/` 缺方法**：`GameDebugPanel.Update / OnShow / SetHotKeyCode` 都不在 pseudo（140 MB 的文件里只有一部分），只能读 asm。
5. **asm 的指令行格式是 `<地址>  <mnemonic>  <operands>`**，不是 `<mnemonic> ...`。按行首 `bl ` 找调用会 0 命中。
6. **`UnityEngine.Rendering.FreeCamera` 不是游戏的拍照模式**，是 SRP 的调试相机（`namespace UnityEngine.Rendering`，属于 `Unity.RenderPipelines.Core.Runtime.dll`）。它读 legacy Input 轴，Android 上拿不到鼠标。
7. **`EnvironmentDetectDebug` 是空壳**，别被名字骗去当反调试证据；`EnvironmentDetect` 是地形探测。
8. **`Elrond/` 前缀的坑依旧**：`CM_Elrond3rdPersonFollow` / `CM_ElrondCollisionSpring` 是**游戏自己的类**（`dump.cs` 在 Assembly-CSharp 段内），不是 Unity 包里的；但 `Elrond/Object_HLOD` 之类是**着色器名**，两回事。
9. **`CameraProxy_*` 是疑似死代码**：全 dump.cs 无字段引用。**不要**按它去找"现役相机 rig"，会走错路。
10. **别用 `Camera.main.transform` 的写入去判断"相机在动"**：`Camera.main` 每帧被 Cinemachine 覆盖，看上去永远"在动"。
11. **`POIChunkRoot.m_hlodDistance=100` 与 `m_subEnvironmentCachedTime=10` 是两个不同尺度的东西**（米 / 秒），别混。
12. **`UI_HUD_HideHud` 有 `uint charId`**：它是"按角色隐藏 HUD"，不是全局隐藏；全局隐藏要用 `UIRootVisibleControl.ChangeUIRootVisible`。

---

## 6. 下一步（按性价比排）

### 6.1 先验 `RemoteInspector` 是否活着（**30 分钟，零风险**）

```bash
# 1) 看设备上有没有进程在 listen（MuMu 里 adb）
adb -s 127.0.0.1:16384 shell "cat /proc/net/tcp /proc/net/tcp6" | head -40
#    TCP LISTEN 的 state 是 0A；把 local port 从 16 进制转十进制
# 2) 若发现可疑端口，逐个 forward + 探活
adb -s 127.0.0.1:16384 forward tcp:18080 tcp:<PORT>
curl -s -X POST http://127.0.0.1:18080/ -d '{}' -m 3
# 3) 命中特征：RemoteInspector 的 HandlerConnectionTest 走同一个 http 口
```

若命中：直接读 `strings.txt` 里的 url path 面量（`grep -inE "remote/|methodCall|hierarchy" strings.txt`）找 endpoint，然后用 `RITypeCache.FromAqn` 的规则拼 `CameraCtrl` 的 AQN 去调 `ForceSetVCPosRot` / `UseGameplayFocusCamera`。

### 6.2 验 `GameDebugPanel` 是否可达（**15 分钟**）

- 在 MuMu 里连按常见调试键（`~`、`F1`、`F12`、`Ctrl+Shift+D`）——`SetHotKeyCode`（`0x024B66B4`）在用 `Input` 判键。
- 或从包里翻 UI prefab 清单确认 `GameDebugPanel` 是否被 strip（`grep -a "GameDebugPanel" raw/files.tar` 之类）。
- 若可达：`CustomDebugBind` 可以把任意 static 方法绑到按钮上 ⇒ **等于免费 GM 控制台**。

### 6.3 方案 2 的推荐实现（frida，**约半天**）

**目标落点（按优先级）**：

1. **`CinemachineBrain.PushStateToUnityCamera`（RVA `0x418DFF0`，`libil2cpp.so` 文件偏移==RVA）**
   —— 参数是 `CameraState`（struct，按值传递；ARM64 上大概率是指针或 x1 指向栈上临时量，**要现场用 `Memory.readPointer` 探**）。
   在 `onEnter` 里把 `state.RawPosition` / `state.RawOrientation` / `state.Lens.FieldOfView` 改成目标值，`onLeave` 前不做任何事 ⇒ brain 自己会把目标位姿写进 `Camera.transform`，**与 Cinemachine 完全兼容**。
2. 兜底：`brain.enabled = false`，然后在 `CameraCtrl.ForceUpdateCamBrain`（`0x02BACE7C`）+ `TransitionShowMain`（`0x02BA8C2C`）上挂 `onEnter` 直接 `return`（`ret` 立即返回），再自己 `LateUpdate` 后写 transform。
3. 找 VC：`CameraCtrl.GetGameplayFocusCamera()`（`0x02BA63C0`）/`TryGetVC("VC_Scene_GamePlay_Focus", out vc)`（`0x02B9FA00`），配合 `SetVCPriority`（`0x02BAC390`）把跟随 VC 压下去 + `SetCamInputEnable(false)`（`0x02DC1610`）。

**相机自由度要注意的"手铐"**：`CM_Elrond3rdPersonFollow.pitchRange` / `armOffsetPitchCurve` / `offsetDamping` / `rotationDamping`、`CM_ElrondCollisionSpring`（撞墙会缩臂）、`Entity_PlayerController.SetClampLocalControlRotation`。**方案 2 的 ①（改 CameraState）天然绕过全部这些**——这是它比"改玩家朝向"更值得做的原因。

### 6.4 参考帧拍摄的固化清单（写进流程）

1. 固定机位（`ForceSetVCPosRot` 或直接覆写 `CameraState`）。
2. `SetCamInputEnable(false)` + `SetCharInputEnable(false)`（防止玩家/输入干扰）。
3. `ChangeUIRootVisible(SceneAction, HideHudAndMain)`（`0x01D5244C`）。
4. **等 `POIChunkRoot.m_subEnvironmentCachedTime`（10 s）稳定**，或手动 `UpdateSubEnvironmentOnce(viewPos)` / `UpdatePoi(viewPos, false, true)` 强制一次。
5. 记录当时的太阳状态（`LightManager.m_directionalLight.rotation/color/intensity`）+ 当前 `LightLocalSetting` 索引（`m_preUsedLightLocalSettingIndex`）+ 当前生效的 Volume 列表 ⇒ **落盘成 sidecar JSON**，否则两张图的差异分不清是几何还是光照。
6. 用 `ScreenCaptureBehaviour.CreateCaptureRequest(delay, token, onFinished, CaptureRequestType.SCENE, tex)`（`0x02880F08`）出**无 UI** 图；`scaleFactor` 控分辨率。

### 6.5 建议补的 native 审计（**方案 2 的前置**）

- `libil2cpp.so` 里搜 `ptrace`、`/proc/self/maps`、`/proc/self/status`、`TracerPid`、`frida`、`gum`、`magisk` 字符串与 `JNI_OnLoad` 的导入表。
- 检查 `IL2CPP` 的 `il2cpp_init` 之后有没有自建线程做周期性自检。
- 目的只有一个：确认**挂钩不会被主动反制**（C# 层已确认无）。

---

## 7. 附：本次新增文件

| 文件 | 说明 |
|---|---|
| `tmp/audit/cam_probe/callers.py` | 在 `.asm` 里找某 RVA 的调用者（含调用点所在方法的 RVA） |
| `tmp/audit/cam_probe/rva_index.py` | 建 / 查 `RVA → 程序集 \| 类::方法` 索引；`scan` 可直接列出某函数所有 `bl` 目标并解析 |
| `tmp/audit/cam_probe/rva_index.tsv` | 索引本体（112,501 行，`build` 生成，可删可重建） |
| `tmp/audit/cam_probe/camera-entry-2026-12-06.md` | 本报告 |

（全部只读输入，未改任何既有文件，未 commit。）
