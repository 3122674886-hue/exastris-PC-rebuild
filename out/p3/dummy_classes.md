# P3 · 仍是哑巴类（AssetRipper Dummy class）的清单

共 **127** 个类，分布在 11 个程序集。这些类只保留了类名与 GUID（场景绑定靠 GUID），字段和逻辑都是空的。

## 按程序集

| 程序集 | 数量 |
|---|---|
| `Assembly-CSharp` | 80 |
| `Unity.RenderPipelines.Universal.Runtime` | 26 |
| `Cinemachine` | 9 |
| `BezierSolution.Runtime` | 3 |
| `AK.Wwise.Unity.MonoBehaviour` | 2 |
| `Unity.RenderPipelines.Core.Runtime` | 2 |
| `BrunoMikoski.AnimationSequencer` | 1 |
| `MagicaCloth` | 1 |
| `NavMeshComponents` | 1 |
| `ParadoxNotion` | 1 |
| `Unity.TextMeshPro` | 1 |

## 按功能域（按名字粗分）

| 功能域 | 数量 |
|---|---|
| 其它 | 101 |
| 滑块/谜题 | 6 |
| 三消/谜题 | 6 |
| 相机 | 3 |
| 战斗 | 2 |
| 音频 | 2 |
| 界面 | 2 |
| 道具 | 1 |
| 存档 | 1 |
| 对话 | 1 |
| 交互 | 1 |
| 路径移动 | 1 |

## 全部类名

- `AkGameObj` — `AK.Wwise.Unity.MonoBehaviour/AkGameObj.cs`
- `AkRoomAwareObject` — `AK.Wwise.Unity.MonoBehaviour/AkRoomAwareObject.cs`
- `AddItemHandler` — `Assembly-CSharp/GamePlayTool/Handler/AddItemHandler.cs`
- `AkAmbientEx` — `Assembly-CSharp/AkAmbientEx.cs`
- `AkRoomAwareObjectEx` — `Assembly-CSharp/AkRoomAwareObjectEx.cs`
- `AkRoomEx` — `Assembly-CSharp/AkRoomEx.cs`
- `AkRoomPortalEx` — `Assembly-CSharp/AkRoomPortalEx.cs`
- `BakeRampTex` — `Assembly-CSharp/BakeRampTex.cs`
- `BattleFieldGroundScanIgnore` — `Assembly-CSharp/BattleFieldGroundScanIgnore.cs`
- `BillboardController` — `Assembly-CSharp/BillboardController.cs`
- `CScene` — `Assembly-CSharp/CScene.cs`
- `CameraFovFit` — `Assembly-CSharp/UI/Components/CameraFovFit.cs`
- `CodeTrigger` — `Assembly-CSharp/GamePlayTool/CodeTrigger.cs`
- `ColliderTrigger` — `Assembly-CSharp/GamePlayTool/ColliderTrigger.cs`
- `CycleTerrainController` — `Assembly-CSharp/CycleTerrainController.cs`
- `DesignSetSaveDataHandler` — `Assembly-CSharp/GamePlayTool/Handler/DesignSetSaveDataHandler.cs`
- `DialogueInterrupt` — `Assembly-CSharp/AI/DialogueTrees/DialogueInterrupt.cs`
- `EffectLevelController` — `Assembly-CSharp/EffectLevelController.cs`
- `Entity` — `Assembly-CSharp/EntityUtils/Entity.cs`
- `EntityComp_GameplayVolume_Box` — `Assembly-CSharp/EntityComp_GameplayVolume_Box.cs`
- `EntityComp_GameplayVolume_Cylinder` — `Assembly-CSharp/EntityComp_GameplayVolume_Cylinder.cs`
- `EntityComp_MovementCollider_BattleFieldWall` — `Assembly-CSharp/EntityComp_MovementCollider_BattleFieldWall.cs`
- `EntityComp_PatrolBehaviour_TurnAndWait` — `Assembly-CSharp/EntityComp_PatrolBehaviour_TurnAndWait.cs`
- `Entity_AIActivityVolumes` — `Assembly-CSharp/Entity_AIActivityVolumes.cs`
- `Entity_AIGroupActivityContext` — `Assembly-CSharp/Entity_AIGroupActivityContext.cs`
- `Entity_AIMemberActivityContext` — `Assembly-CSharp/Entity_AIMemberActivityContext.cs`
- `Entity_AISpawner_Group` — `Assembly-CSharp/Entity_AISpawner_Group.cs`
- `Entity_AISpawner_Member` — `Assembly-CSharp/Entity_AISpawner_Member.cs`
- `Entity_Animal` — `Assembly-CSharp/Entity_Animal.cs`
- `Entity_LocomotionMark_ClimbingArea` — `Assembly-CSharp/Entity_LocomotionMark_ClimbingArea.cs`
- `Entity_LocomotionTrigger_Climb` — `Assembly-CSharp/Entity_LocomotionTrigger_Climb.cs`
- `Entity_LocomotionTrigger_Ledge` — `Assembly-CSharp/Entity_LocomotionTrigger_Ledge.cs`
- `Entity_PatrolPathNode` — `Assembly-CSharp/Entity_PatrolPathNode.cs`
- `Entity_SingleGameplayVolume` — `Assembly-CSharp/Entity_SingleGameplayVolume.cs`
- `EventInjectHandler` — `Assembly-CSharp/GamePlayTool/Handler/EventInjectHandler.cs`
- `FlockingSystemInstance` — `Assembly-CSharp/FlockingSystem/FlockingSystemInstance.cs`
- `GamePlayConditionSelectPrefabLink` — `Assembly-CSharp/GamePlayTool/Misc/GamePlayConditionSelectPrefabLink.cs`
- `GamePlayFlowController` — `Assembly-CSharp/GameScene/FlowNode/GamePlayFlowController.cs`
- `HGLodGroup` — `Assembly-CSharp/HGLodGroup.cs`
- `HookUnit` — `Assembly-CSharp/GameLogic/HookUnit.cs`
- `InteractionAimBaseInformation` — `Assembly-CSharp/InteractionAimBaseInformation.cs`
- `JumpPadColliderTrigger` — `Assembly-CSharp/GamePlayTool/Base/JumpPadColliderTrigger.cs`
- `JumpPadSafeColliderTrigger` — `Assembly-CSharp/GamePlayTool/Base/JumpPadSafeColliderTrigger.cs`
- `KillZoneColliderTrigger` — `Assembly-CSharp/GamePlayTool/Base/KillZoneColliderTrigger.cs`
- `KlotskiBox` — `Assembly-CSharp/Puzzle/Klotski/KlotskiBox.cs`
- `KlotskiBoxSpawnNode` — `Assembly-CSharp/Puzzle/Klotski/KlotskiBoxSpawnNode.cs`
- `KlotskiLazorSwitch` — `Assembly-CSharp/KlotskiLazorSwitch.cs`
- `KlotskiLink` — `Assembly-CSharp/Puzzle/Klotski/KlotskiLink.cs`
- `KlotskiMap` — `Assembly-CSharp/Puzzle/Klotski/KlotskiMap.cs`
- `KlotskiSocket` — `Assembly-CSharp/Puzzle/Klotski/KlotskiSocket.cs`
- `LedgeCreator` — `Assembly-CSharp/LedgeCreator.cs`
- `LightOverrideSetting` — `Assembly-CSharp/LightOverrideSetting.cs`
- `LightPOIChunkSetting` — `Assembly-CSharp/LightPOIChunkSetting.cs`
- `LookAtHandler` — `Assembly-CSharp/GamePlayTool/Handler/LookAtHandler.cs`
- `MatParChangeInstance` — `Assembly-CSharp/MatParChangeInstance.cs`
- `MaterialCollection` — `Assembly-CSharp/MaterialCollection.cs`
- `NexusCentralPillarManager` — `Assembly-CSharp/NexusCentralPillarManager.cs`
- `NonPhysicalTrigger` — `Assembly-CSharp/GameScene/GamePlay/Trigger/NonPhysicalTrigger.cs`
- `NpcGroupSpawnNode` — `Assembly-CSharp/GamePlayTool/NpcGroupSpawnNode.cs`
- `NpcSpawnNode` — `Assembly-CSharp/GamePlayTool/NpcSpawnNode.cs`
- `OccluderVolume` — `Assembly-CSharp/OccluderVolume.cs`
- `POIChunkRoot` — `Assembly-CSharp/GameLogic/POIChunkRoot.cs`
- `PVSManager` — `Assembly-CSharp/HG/Elrond/LevelStreaming/PVSManager.cs`
- `PathMoveController` — `Assembly-CSharp/GameScene/GamePlay/UnityNode/PathMove/PathMoveController.cs`
- `PathStairsAutoGenerator` — `Assembly-CSharp/GameScene/GamePlay/UnityNode/PathMove/PathStairsAutoGenerator.cs`
- `PathStairsAutoGeneratorSimple` — `Assembly-CSharp/GameScene/GamePlay/UnityNode/PathMove/PathStairsAutoGeneratorSimple.cs`
- `PlayWwiseHandler` — `Assembly-CSharp/GamePlayTool/Handler/PlayWwiseHandler.cs`
- `SceneTransitionReactorObjectActive` — `Assembly-CSharp/LevelAndBattleActions/SceneTransitionReactorObjectActive.cs`
- `SceneTransportLineMoveAni` — `Assembly-CSharp/GameScene/GamePlay/UnityNode/PathMove/SceneTransportLineMoveAni.cs`
- `ScreenEffectTrigger` — `Assembly-CSharp/ScreenEffectTrigger.cs`
- `TreeWaveManager` — `Assembly-CSharp/TreeWaveManager.cs`
- `TripleVFXController` — `Assembly-CSharp/Effects/ParticleEffect/TripleVFXController.cs`
- `TritrisContainer` — `Assembly-CSharp/Puzzle/Tritris/Common/TritrisContainer.cs`
- `TritrisPiece` — `Assembly-CSharp/Puzzle/Tritris/Common/TritrisPiece.cs`
- `TritrisReversiContainer` — `Assembly-CSharp/Puzzle/Tritris/TritrisReversi/TritrisReversiContainer.cs`
- `TritrisReversiTerminalSpawnNode` — `Assembly-CSharp/Puzzle/Tritris/TritrisReversi/TritrisReversiTerminalSpawnNode.cs`
- `TritrisTerminal` — `Assembly-CSharp/Puzzle/Tritris/GameplayTritrisTerminal/TritrisTerminal.cs`
- `TritrisTerminalSpawnNode` — `Assembly-CSharp/Puzzle/Tritris/GameplayTritrisTerminal/TritrisTerminalSpawnNode.cs`
- `UIActiveHandler` — `Assembly-CSharp/GamePlayTool/Handler/UIActiveHandler.cs`
- `UpdateQuestIndicatorHandler` — `Assembly-CSharp/GamePlayTool/Handler/UpdateQuestIndicatorHandler.cs`
- `UpdateQuestProcessHandler` — `Assembly-CSharp/GamePlayTool/Handler/UpdateQuestProcessHandler.cs`
- `WwisePositionConfiner` — `Assembly-CSharp/WwisePositionConfiner.cs`
- `BezierPoint` — `BezierSolution.Runtime/BezierSolution/BezierPoint.cs`
- `BezierSpline` — `BezierSolution.Runtime/BezierSolution/BezierSpline.cs`
- `BezierWalkerWithSpeed` — `BezierSolution.Runtime/BezierSolution/BezierWalkerWithSpeed.cs`
- `AnimationSequencerController` — `BrunoMikoski.AnimationSequencer/BrunoMikoski/AnimationSequencer/AnimationSequencerController.cs`
- `CinemachineBasicMultiChannelPerlin` — `Cinemachine/Cinemachine/CinemachineBasicMultiChannelPerlin.cs`
- `CinemachineComposer` — `Cinemachine/Cinemachine/CinemachineComposer.cs`
- `CinemachineConfiner` — `Cinemachine/Cinemachine/CinemachineConfiner.cs`
- `CinemachineGroupComposer` — `Cinemachine/Cinemachine/CinemachineGroupComposer.cs`
- `CinemachineSmoothPath` — `Cinemachine/Cinemachine/CinemachineSmoothPath.cs`
- `CinemachineTargetGroup` — `Cinemachine/Cinemachine/CinemachineTargetGroup.cs`
- `CinemachineTrackedDolly` — `Cinemachine/Cinemachine/CinemachineTrackedDolly.cs`
- `CinemachineTransposer` — `Cinemachine/Cinemachine/CinemachineTransposer.cs`
- `CinemachineVirtualCamera` — `Cinemachine/Cinemachine/CinemachineVirtualCamera.cs`
- `MagicaAreaWind` — `MagicaCloth/MagicaCloth/MagicaAreaWind.cs`
- `NavMeshSurface` — `NavMeshComponents/UnityEngine/AI/NavMeshSurface.cs`
- `Blackboard` — `ParadoxNotion/NodeCanvas/Framework/Blackboard.cs`
- `Volume` — `Unity.RenderPipelines.Core.Runtime/UnityEngine/Rendering/Volume.cs`
- `VolumeProfile` — `Unity.RenderPipelines.Core.Runtime/UnityEngine/Rendering/VolumeProfile.cs`
- `Bloom` — `Unity.RenderPipelines.Universal.Runtime/UnityEngine/Rendering/Universal/Bloom.cs`
- `ColorAdjustments` — `Unity.RenderPipelines.Universal.Runtime/UnityEngine/Rendering/Universal/ColorAdjustments.cs`
- `ColorLookup` — `Unity.RenderPipelines.Universal.Runtime/UnityEngine/Rendering/Universal/ColorLookup.cs`
- `GIBright` — `Unity.RenderPipelines.Universal.Runtime/UnityEngine/Rendering/Universal/GIBright.cs`
- `GRNAutoExposure` — `Unity.RenderPipelines.Universal.Runtime/UnityEngine/Rendering/Universal/GRNAutoExposure.cs`
- `GRNDepthOfField` — `Unity.RenderPipelines.Universal.Runtime/UnityEngine/Rendering/Universal/GRNDepthOfField.cs`
- `GRNLensFlare` — `Unity.RenderPipelines.Universal.Runtime/UnityEngine/Rendering/Universal/GRNLensFlare.cs`
- `GRNMotionBlur` — `Unity.RenderPipelines.Universal.Runtime/UnityEngine/Rendering/Universal/GRNMotionBlur.cs`
- `GRNPlaneBoxesAsset` — `Unity.RenderPipelines.Universal.Runtime/HG/Gryphon/RenderGraph/GRNPlaneBoxesAsset.cs`
- `GrassInstData` — `Unity.RenderPipelines.Universal.Runtime/HG/Gryphon/Vegetation/Grass/GrassInstData.cs`
- `HeightFog` — `Unity.RenderPipelines.Universal.Runtime/UnityEngine/Rendering/Universal/HeightFog.cs`
- `SceneProxyShadow` — `Unity.RenderPipelines.Universal.Runtime/UnityEngine/Rendering/Universal/SceneProxyShadow.cs`
- `ScreenSpaceGodRay` — `Unity.RenderPipelines.Universal.Runtime/UnityEngine/Rendering/Universal/ScreenSpaceGodRay.cs`
- `ScreenSpacePlanarReflection` — `Unity.RenderPipelines.Universal.Runtime/UnityEngine/Rendering/Universal/ScreenSpacePlanarReflection.cs`
- `SplineGpuInstancing` — `Unity.RenderPipelines.Universal.Runtime/UnityEngine/Rendering/Universal/SplineGpuInstancing.cs`
- `SstManager` — `Unity.RenderPipelines.Universal.Runtime/UnityEngine/Rendering/Universal/SstManager.cs`
- `TemporalAA` — `Unity.RenderPipelines.Universal.Runtime/UnityEngine/Rendering/Universal/TemporalAA.cs`
- `TemporalAntiAliasingUpsampling` — `Unity.RenderPipelines.Universal.Runtime/UnityEngine/Rendering/Universal/TemporalAntiAliasingUpsampling.cs`
- `Tonemapping` — `Unity.RenderPipelines.Universal.Runtime/UnityEngine/Rendering/Universal/Tonemapping.cs`
- `UniversalAdditionalCameraData` — `Unity.RenderPipelines.Universal.Runtime/UnityEngine/Rendering/Universal/UniversalAdditionalCameraData.cs`
- `UniversalAdditionalLightData` — `Unity.RenderPipelines.Universal.Runtime/UnityEngine/Rendering/Universal/UniversalAdditionalLightData.cs`
- `VegetationChangePriorityOnBounds` — `Unity.RenderPipelines.Universal.Runtime/HG/Gryphon/Vegetation/VegetationChangePriorityOnBounds.cs`
- `VegetationChangePriorityOnTrigger` — `Unity.RenderPipelines.Universal.Runtime/HG/Gryphon/Vegetation/VegetationChangePriorityOnTrigger.cs`
- `VegetationMgr` — `Unity.RenderPipelines.Universal.Runtime/HG/Gryphon/Vegetation/VegetationMgr.cs`
- `Vignette` — `Unity.RenderPipelines.Universal.Runtime/UnityEngine/Rendering/Universal/Vignette.cs`
- `VolumetricCloud` — `Unity.RenderPipelines.Universal.Runtime/UnityEngine/Rendering/Universal/VolumetricCloud.cs`
- `TextMeshPro` — `Unity.TextMeshPro/TMPro/TextMeshPro.cs`
