# 剩余哑巴类处置

共 127 个。A=dump.cs 里没有该类型；B=dump.cs 有类型但基类/字段类型缺失；C=基类在但编译仍失败。

| 组 | 数量 | 含义 |
|---|---|---|
| A | 31 | dump.cs 里查无此类型，无法还原 |
| B | 96 | 类型在但依赖缺失，补不出可编译的壳 |
| C | 0 | 依赖齐全但编译仍失败，待单独查 |

| 文件 | 类型 | 组 | 原因 |
|---|---|---|---|
| `AK.Wwise.Unity.MonoBehaviour/AkGameObj.cs` | AkGameObj | B | base global missing from dump |
| `AK.Wwise.Unity.MonoBehaviour/AkRoomAwareObject.cs` | AkRoomAwareObject | B | base global missing from dump |
| `Assembly-CSharp/AI/DialogueTrees/DialogueInterrupt.cs` | DialogueInterrupt | B | base global missing from dump |
| `Assembly-CSharp/AkAmbientEx.cs` | AkAmbientEx | B | no base class in dump |
| `Assembly-CSharp/AkRoomAwareObjectEx.cs` | AkRoomAwareObjectEx | B | base global missing from dump |
| `Assembly-CSharp/AkRoomEx.cs` | AkRoomEx | B | no base class in dump |
| `Assembly-CSharp/AkRoomPortalEx.cs` | AkRoomPortalEx | B | no base class in dump |
| `Assembly-CSharp/BakeRampTex.cs` | BakeRampTex | A | not in dump.cs |
| `Assembly-CSharp/BattleFieldGroundScanIgnore.cs` | BattleFieldGroundScanIgnore | B | base global missing from dump |
| `Assembly-CSharp/BillboardController.cs` | BillboardController | B | base global missing from dump |
| `Assembly-CSharp/CScene.cs` | CScene | B | base global missing from dump |
| `Assembly-CSharp/CycleTerrainController.cs` | CycleTerrainController | B | base global missing from dump |
| `Assembly-CSharp/EffectLevelController.cs` | EffectLevelController | B | base global missing from dump |
| `Assembly-CSharp/Effects/ParticleEffect/TripleVFXController.cs` | TripleVFXController | B | base global missing from dump |
| `Assembly-CSharp/EntityComp_GameplayVolume_Box.cs` | EntityComp_GameplayVolume_Box | B | base global missing from dump |
| `Assembly-CSharp/EntityComp_GameplayVolume_Cylinder.cs` | EntityComp_GameplayVolume_Cylinder | B | base global missing from dump |
| `Assembly-CSharp/EntityComp_MovementCollider_BattleFieldWall.cs` | EntityComp_MovementCollider_BattleFieldWall | B | base global missing from dump |
| `Assembly-CSharp/EntityComp_PatrolBehaviour_TurnAndWait.cs` | EntityComp_PatrolBehaviour_TurnAndWait | B | base global missing from dump |
| `Assembly-CSharp/EntityUtils/Entity.cs` | Entity | B | base global missing from dump |
| `Assembly-CSharp/Entity_AIActivityVolumes.cs` | Entity_AIActivityVolumes | B | base global missing from dump |
| `Assembly-CSharp/Entity_AIGroupActivityContext.cs` | Entity_AIGroupActivityContext | B | base global missing from dump |
| `Assembly-CSharp/Entity_AIMemberActivityContext.cs` | Entity_AIMemberActivityContext | B | base global missing from dump |
| `Assembly-CSharp/Entity_AISpawner_Group.cs` | Entity_AISpawner_Group | B | no base class in dump |
| `Assembly-CSharp/Entity_AISpawner_Member.cs` | Entity_AISpawner_Member | B | no base class in dump |
| `Assembly-CSharp/Entity_Animal.cs` | Entity_Animal | B | base global missing from dump |
| `Assembly-CSharp/Entity_LocomotionMark_ClimbingArea.cs` | Entity_LocomotionMark_ClimbingArea | B | base global missing from dump |
| `Assembly-CSharp/Entity_LocomotionTrigger_Climb.cs` | Entity_LocomotionTrigger_Climb | B | base global missing from dump |
| `Assembly-CSharp/Entity_LocomotionTrigger_Ledge.cs` | Entity_LocomotionTrigger_Ledge | B | base global missing from dump |
| `Assembly-CSharp/Entity_PatrolPathNode.cs` | Entity_PatrolPathNode | B | base global missing from dump |
| `Assembly-CSharp/Entity_SingleGameplayVolume.cs` | Entity_SingleGameplayVolume | B | base global missing from dump |
| `Assembly-CSharp/FlockingSystem/FlockingSystemInstance.cs` | FlockingSystemInstance | B | base global missing from dump |
| `Assembly-CSharp/GameLogic/HookUnit.cs` | HookUnit | B | base global missing from dump |
| `Assembly-CSharp/GameLogic/POIChunkRoot.cs` | POIChunkRoot | B | base global missing from dump |
| `Assembly-CSharp/GamePlayTool/Base/JumpPadColliderTrigger.cs` | JumpPadColliderTrigger | B | base global missing from dump |
| `Assembly-CSharp/GamePlayTool/Base/JumpPadSafeColliderTrigger.cs` | JumpPadSafeColliderTrigger | B | base global missing from dump |
| `Assembly-CSharp/GamePlayTool/Base/KillZoneColliderTrigger.cs` | KillZoneColliderTrigger | B | base global missing from dump |
| `Assembly-CSharp/GamePlayTool/CodeTrigger.cs` | CodeTrigger | B | base global missing from dump |
| `Assembly-CSharp/GamePlayTool/ColliderTrigger.cs` | ColliderTrigger | B | base global missing from dump |
| `Assembly-CSharp/GamePlayTool/Handler/AddItemHandler.cs` | AddItemHandler | B | no base class in dump |
| `Assembly-CSharp/GamePlayTool/Handler/DesignSetSaveDataHandler.cs` | DesignSetSaveDataHandler | B | no base class in dump |
| `Assembly-CSharp/GamePlayTool/Handler/EventInjectHandler.cs` | EventInjectHandler | B | no base class in dump |
| `Assembly-CSharp/GamePlayTool/Handler/LookAtHandler.cs` | LookAtHandler | B | no base class in dump |
| `Assembly-CSharp/GamePlayTool/Handler/PlayWwiseHandler.cs` | PlayWwiseHandler | B | no base class in dump |
| `Assembly-CSharp/GamePlayTool/Handler/UIActiveHandler.cs` | UIActiveHandler | B | no base class in dump |
| `Assembly-CSharp/GamePlayTool/Handler/UpdateQuestIndicatorHandler.cs` | UpdateQuestIndicatorHandler | B | no base class in dump |
| `Assembly-CSharp/GamePlayTool/Handler/UpdateQuestProcessHandler.cs` | UpdateQuestProcessHandler | B | no base class in dump |
| `Assembly-CSharp/GamePlayTool/Misc/GamePlayConditionSelectPrefabLink.cs` | GamePlayConditionSelectPrefabLink | B | base global missing from dump |
| `Assembly-CSharp/GamePlayTool/NpcGroupSpawnNode.cs` | NpcGroupSpawnNode | B | no base class in dump |
| `Assembly-CSharp/GamePlayTool/NpcSpawnNode.cs` | NpcSpawnNode | B | no base class in dump |
| `Assembly-CSharp/GameScene/FlowNode/GamePlayFlowController.cs` | GamePlayFlowController | B | no base class in dump |
| `Assembly-CSharp/GameScene/GamePlay/Trigger/NonPhysicalTrigger.cs` | NonPhysicalTrigger | B | base global missing from dump |
| `Assembly-CSharp/GameScene/GamePlay/UnityNode/PathMove/PathMoveController.cs` | PathMoveController | B | base global missing from dump |
| `Assembly-CSharp/GameScene/GamePlay/UnityNode/PathMove/PathStairsAutoGenerator.cs` | PathStairsAutoGenerator | B | no base class in dump |
| `Assembly-CSharp/GameScene/GamePlay/UnityNode/PathMove/PathStairsAutoGeneratorSimple.cs` | PathStairsAutoGeneratorSimple | B | no base class in dump |
| `Assembly-CSharp/GameScene/GamePlay/UnityNode/PathMove/SceneTransportLineMoveAni.cs` | SceneTransportLineMoveAni | B | base global missing from dump |
| `Assembly-CSharp/HG/Elrond/LevelStreaming/PVSManager.cs` | PVSManager | B | base global missing from dump |
| `Assembly-CSharp/HGLodGroup.cs` | HGLodGroup | B | no base class in dump |
| `Assembly-CSharp/InteractionAimBaseInformation.cs` | InteractionAimBaseInformation | B | base global missing from dump |
| `Assembly-CSharp/KlotskiLazorSwitch.cs` | KlotskiLazorSwitch | B | base global missing from dump |
| `Assembly-CSharp/LedgeCreator.cs` | LedgeCreator | A | not in dump.cs |
| `Assembly-CSharp/LevelAndBattleActions/SceneTransitionReactorObjectActive.cs` | SceneTransitionReactorObjectActive | B | base global missing from dump |
| `Assembly-CSharp/LightOverrideSetting.cs` | LightOverrideSetting | B | base global missing from dump |
| `Assembly-CSharp/LightPOIChunkSetting.cs` | LightPOIChunkSetting | B | base global missing from dump |
| `Assembly-CSharp/MatParChangeInstance.cs` | MatParChangeInstance | B | base global missing from dump |
| `Assembly-CSharp/MaterialCollection.cs` | MaterialCollection | B | base global missing from dump |
| `Assembly-CSharp/NexusCentralPillarManager.cs` | NexusCentralPillarManager | B | base global missing from dump |
| `Assembly-CSharp/OccluderVolume.cs` | OccluderVolume | B | base global missing from dump |
| `Assembly-CSharp/Puzzle/Klotski/KlotskiBox.cs` | KlotskiBox | B | base global missing from dump |
| `Assembly-CSharp/Puzzle/Klotski/KlotskiBoxSpawnNode.cs` | KlotskiBoxSpawnNode | B | base global missing from dump |
| `Assembly-CSharp/Puzzle/Klotski/KlotskiLink.cs` | KlotskiLink | B | base global missing from dump |
| `Assembly-CSharp/Puzzle/Klotski/KlotskiMap.cs` | KlotskiMap | B | base global missing from dump |
| `Assembly-CSharp/Puzzle/Klotski/KlotskiSocket.cs` | KlotskiSocket | B | base global missing from dump |
| `Assembly-CSharp/Puzzle/Tritris/Common/TritrisContainer.cs` | TritrisContainer | B | base global missing from dump |
| `Assembly-CSharp/Puzzle/Tritris/Common/TritrisPiece.cs` | TritrisPiece | B | base global missing from dump |
| `Assembly-CSharp/Puzzle/Tritris/GameplayTritrisTerminal/TritrisTerminal.cs` | TritrisTerminal | B | base global missing from dump |
| `Assembly-CSharp/Puzzle/Tritris/GameplayTritrisTerminal/TritrisTerminalSpawnNode.cs` | TritrisTerminalSpawnNode | B | base global missing from dump |
| `Assembly-CSharp/Puzzle/Tritris/TritrisReversi/TritrisReversiContainer.cs` | TritrisReversiContainer | B | base global missing from dump |
| `Assembly-CSharp/Puzzle/Tritris/TritrisReversi/TritrisReversiTerminalSpawnNode.cs` | TritrisReversiTerminalSpawnNode | B | base global missing from dump |
| `Assembly-CSharp/ScreenEffectTrigger.cs` | ScreenEffectTrigger | B | base global missing from dump |
| `Assembly-CSharp/TreeWaveManager.cs` | TreeWaveManager | B | base global missing from dump |
| `Assembly-CSharp/UI/Components/CameraFovFit.cs` | CameraFovFit | B | base global missing from dump |
| `Assembly-CSharp/WwisePositionConfiner.cs` | WwisePositionConfiner | B | no base class in dump |
| `BezierSolution.Runtime/BezierSolution/BezierPoint.cs` | BezierPoint | B | base global missing from dump |
| `BezierSolution.Runtime/BezierSolution/BezierSpline.cs` | BezierSpline | B | base global missing from dump |
| `BezierSolution.Runtime/BezierSolution/BezierWalkerWithSpeed.cs` | BezierWalkerWithSpeed | B | no base class in dump |
| `BrunoMikoski.AnimationSequencer/BrunoMikoski/AnimationSequencer/AnimationSequencerController.cs` | AnimationSequencerController | B | base global missing from dump |
| `Cinemachine/Cinemachine/CinemachineBasicMultiChannelPerlin.cs` | CinemachineBasicMultiChannelPerlin | B | no base class in dump |
| `Cinemachine/Cinemachine/CinemachineComposer.cs` | CinemachineComposer | B | no base class in dump |
| `Cinemachine/Cinemachine/CinemachineConfiner.cs` | CinemachineConfiner | B | no base class in dump |
| `Cinemachine/Cinemachine/CinemachineGroupComposer.cs` | CinemachineGroupComposer | B | base global missing from dump |
| `Cinemachine/Cinemachine/CinemachineSmoothPath.cs` | CinemachineSmoothPath | B | no base class in dump |
| `Cinemachine/Cinemachine/CinemachineTargetGroup.cs` | CinemachineTargetGroup | B | base global missing from dump |
| `Cinemachine/Cinemachine/CinemachineTrackedDolly.cs` | CinemachineTrackedDolly | B | no base class in dump |
| `Cinemachine/Cinemachine/CinemachineTransposer.cs` | CinemachineTransposer | B | no base class in dump |
| `Cinemachine/Cinemachine/CinemachineVirtualCamera.cs` | CinemachineVirtualCamera | B | no base class in dump |
| `MagicaCloth/MagicaCloth/MagicaAreaWind.cs` | MagicaAreaWind | B | no base class in dump |
| `NavMeshComponents/UnityEngine/AI/NavMeshSurface.cs` | NavMeshSurface | B | base global missing from dump |
| `ParadoxNotion/NodeCanvas/Framework/Blackboard.cs` | Blackboard | B | base global missing from dump |
| `Unity.RenderPipelines.Core.Runtime/UnityEngine/Rendering/Volume.cs` | Volume | A | not in dump.cs |
| `Unity.RenderPipelines.Core.Runtime/UnityEngine/Rendering/VolumeProfile.cs` | VolumeProfile | A | not in dump.cs |
| `Unity.RenderPipelines.Universal.Runtime/HG/Gryphon/RenderGraph/GRNPlaneBoxesAsset.cs` | GRNPlaneBoxesAsset | A | not in dump.cs |
| `Unity.RenderPipelines.Universal.Runtime/HG/Gryphon/Vegetation/Grass/GrassInstData.cs` | GrassInstData | A | not in dump.cs |
| `Unity.RenderPipelines.Universal.Runtime/HG/Gryphon/Vegetation/VegetationChangePriorityOnBounds.cs` | VegetationChangePriorityOnBounds | A | not in dump.cs |
| `Unity.RenderPipelines.Universal.Runtime/HG/Gryphon/Vegetation/VegetationChangePriorityOnTrigger.cs` | VegetationChangePriorityOnTrigger | A | not in dump.cs |
| `Unity.RenderPipelines.Universal.Runtime/HG/Gryphon/Vegetation/VegetationMgr.cs` | VegetationMgr | A | not in dump.cs |
| `Unity.RenderPipelines.Universal.Runtime/UnityEngine/Rendering/Universal/Bloom.cs` | Bloom | A | not in dump.cs |
| `Unity.RenderPipelines.Universal.Runtime/UnityEngine/Rendering/Universal/ColorAdjustments.cs` | ColorAdjustments | A | not in dump.cs |
| `Unity.RenderPipelines.Universal.Runtime/UnityEngine/Rendering/Universal/ColorLookup.cs` | ColorLookup | A | not in dump.cs |
| `Unity.RenderPipelines.Universal.Runtime/UnityEngine/Rendering/Universal/GIBright.cs` | GIBright | A | not in dump.cs |
| `Unity.RenderPipelines.Universal.Runtime/UnityEngine/Rendering/Universal/GRNAutoExposure.cs` | GRNAutoExposure | A | not in dump.cs |
| `Unity.RenderPipelines.Universal.Runtime/UnityEngine/Rendering/Universal/GRNDepthOfField.cs` | GRNDepthOfField | A | not in dump.cs |
| `Unity.RenderPipelines.Universal.Runtime/UnityEngine/Rendering/Universal/GRNLensFlare.cs` | GRNLensFlare | A | not in dump.cs |
| `Unity.RenderPipelines.Universal.Runtime/UnityEngine/Rendering/Universal/GRNMotionBlur.cs` | GRNMotionBlur | A | not in dump.cs |
| `Unity.RenderPipelines.Universal.Runtime/UnityEngine/Rendering/Universal/HeightFog.cs` | HeightFog | A | not in dump.cs |
| `Unity.RenderPipelines.Universal.Runtime/UnityEngine/Rendering/Universal/SceneProxyShadow.cs` | SceneProxyShadow | A | not in dump.cs |
| `Unity.RenderPipelines.Universal.Runtime/UnityEngine/Rendering/Universal/ScreenSpaceGodRay.cs` | ScreenSpaceGodRay | A | not in dump.cs |
| `Unity.RenderPipelines.Universal.Runtime/UnityEngine/Rendering/Universal/ScreenSpacePlanarReflection.cs` | ScreenSpacePlanarReflection | A | not in dump.cs |
| `Unity.RenderPipelines.Universal.Runtime/UnityEngine/Rendering/Universal/SplineGpuInstancing.cs` | SplineGpuInstancing | A | not in dump.cs |
| `Unity.RenderPipelines.Universal.Runtime/UnityEngine/Rendering/Universal/SstManager.cs` | SstManager | A | not in dump.cs |
| `Unity.RenderPipelines.Universal.Runtime/UnityEngine/Rendering/Universal/TemporalAA.cs` | TemporalAA | A | not in dump.cs |
| `Unity.RenderPipelines.Universal.Runtime/UnityEngine/Rendering/Universal/TemporalAntiAliasingUpsampling.cs` | TemporalAntiAliasingUpsampling | A | not in dump.cs |
| `Unity.RenderPipelines.Universal.Runtime/UnityEngine/Rendering/Universal/Tonemapping.cs` | Tonemapping | A | not in dump.cs |
| `Unity.RenderPipelines.Universal.Runtime/UnityEngine/Rendering/Universal/UniversalAdditionalCameraData.cs` | UniversalAdditionalCameraData | A | not in dump.cs |
| `Unity.RenderPipelines.Universal.Runtime/UnityEngine/Rendering/Universal/UniversalAdditionalLightData.cs` | UniversalAdditionalLightData | A | not in dump.cs |
| `Unity.RenderPipelines.Universal.Runtime/UnityEngine/Rendering/Universal/Vignette.cs` | Vignette | A | not in dump.cs |
| `Unity.RenderPipelines.Universal.Runtime/UnityEngine/Rendering/Universal/VolumetricCloud.cs` | VolumetricCloud | A | not in dump.cs |
| `Unity.TextMeshPro/TMPro/TextMeshPro.cs` | TextMeshPro | A | not in dump.cs |
