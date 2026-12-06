// Cinemachine.dll (186 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace Microsoft.CodeAnalysis
{
  // token 0x02000002
  internal sealed class EmbeddedAttribute : System.Attribute
  {
    // 0x06000001  slot 65535  RVA 0x03B99A6C
    public void .ctor();
  }
}

namespace System.Runtime.CompilerServices
{
  // token 0x02000003
  internal sealed class IsReadOnlyAttribute : System.Attribute
  {
    // 0x06000002  slot 65535  RVA 0x03B9A2BC
    public void .ctor();
  }
}

  // token 0x02000004
  public class CinemachineCameraOffset : Cinemachine.CinemachineExtension
  {
    // 0x04000001
    UnityEngine.Vector3 m_Offset;
    // 0x04000002
    Stage m_ApplyAfter;
    // 0x04000003
    bool m_PreserveComposition;
    // 0x06000003  slot 9  RVA 0x0418E8F0
    protected virtual void PostPipelineStageCallback(Cinemachine.CinemachineVirtualCameraBase vcam, Stage stage, Cinemachine.CameraState state, float deltaTime);
    // 0x06000004  slot 65535  RVA 0x0418EA9C
    public void .ctor();
  }

  // token 0x02000005
  public class CinemachineRecomposer : Cinemachine.CinemachineExtension
  {
    // 0x04000004
    Stage m_ApplyAfter;
    // 0x04000005
    float m_Tilt;
    // 0x04000006
    float m_Pan;
    // 0x04000007
    float m_Dutch;
    // 0x04000008
    float m_ZoomScale;
    // 0x04000009
    float m_FollowAttachment;
    // 0x0400000A
    float m_LookAtAttachment;
    // 0x06000005  slot 65535  RVA 0x041FF0E0
    private void Reset();
    // 0x06000006  slot 65535  RVA 0x041FF100
    private void OnValidate();
    // 0x06000007  slot 8  RVA 0x041FF15C
    public virtual void PrePipelineMutateCameraStateCallback(Cinemachine.CinemachineVirtualCameraBase vcam, Cinemachine.CameraState curState, float deltaTime);
    // 0x06000008  slot 9  RVA 0x041FF180
    protected virtual void PostPipelineStageCallback(Cinemachine.CinemachineVirtualCameraBase vcam, Stage stage, Cinemachine.CameraState state, float deltaTime);
    // 0x06000009  slot 65535  RVA 0x041FF31C
    public void .ctor();
  }

  // token 0x02000006
  public class CinemachineTouchInputMapper : UnityEngine.MonoBehaviour
  {
    // 0x0400000B
    float TouchSensitivityX;
    // 0x0400000C
    float TouchSensitivityY;
    // 0x0400000D
    string TouchXInputMapTo;
    // 0x0400000E
    string TouchYInputMapTo;
    // 0x0600000A  slot 65535  RVA 0x03B91D3C
    private void Start();
    // 0x0600000B  slot 65535  RVA 0x03B91E44
    private float GetInputAxis(string axisName);
    // 0x0600000C  slot 65535  RVA 0x03B91F14
    public void .ctor();
  }

  // token 0x02000007
  internal sealed class CinemachineMixer : UnityEngine.Playables.PlayableBehaviour
  {
    // 0x0400000F
    Cinemachine.CinemachineBrain mBrain;
    // 0x04000010
    int mBrainOverrideId;
    // 0x04000011
    bool mPreviewPlay;
    // 0x0600000D  slot 16  RVA 0x041FA74C
    public virtual void OnPlayableDestroy(UnityEngine.Playables.Playable playable);
    // 0x0600000E  slot 19  RVA 0x041FA7E8
    public virtual void PrepareFrame(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info);
    // 0x0600000F  slot 20  RVA 0x041FA7F0
    public virtual void ProcessFrame(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info, object playerData);
    // 0x06000010  slot 65535  RVA 0x041FAEC8
    private float GetDeltaTime(float deltaTime);
    // 0x06000011  slot 65535  RVA 0x041FAF54
    public void .ctor();
  }

  // token 0x02000008
  public sealed class CinemachineShot : UnityEngine.Playables.PlayableAsset
  {
    // 0x04000012
    string DisplayName;
    // 0x04000013
    UnityEngine.ExposedReference<Cinemachine.CinemachineVirtualCameraBase> VirtualCamera;
    // 0x06000012  slot 6  RVA 0x041FF530
    public virtual UnityEngine.Playables.Playable CreatePlayable(UnityEngine.Playables.PlayableGraph graph, UnityEngine.GameObject owner);
    // 0x06000013  slot 9  RVA 0x041FF660
    public virtual sealed void GatherProperties(UnityEngine.Playables.PlayableDirector director, UnityEngine.Timeline.IPropertyCollector driver);
    // 0x06000014  slot 65535  RVA 0x041FFBF8
    public void .ctor();
  }

  // token 0x02000009
  internal sealed class CinemachineShotPlayable : UnityEngine.Playables.PlayableBehaviour
  {
    // 0x04000014
    Cinemachine.CinemachineVirtualCameraBase VirtualCamera;
    // 0x06000015  slot 65535  RVA 0x041FAE5C
    public bool get_IsValid();
    // 0x06000016  slot 65535  RVA 0x041FFC00
    public void .ctor();
    // 0x17000001
    public T IsValid { get; set; }
  }

  // token 0x0200000A
  public class CinemachineTrack : UnityEngine.Timeline.TrackAsset
  {
    // 0x06000017  slot 23  RVA 0x03B91F8C
    public virtual UnityEngine.Playables.Playable CreateTrackMixer(UnityEngine.Playables.PlayableGraph graph, UnityEngine.GameObject go, int inputCount);
    // 0x06000018  slot 65535  RVA 0x03B92068
    public void .ctor();
  }

namespace Cinemachine
{
  // token 0x0200000B
  public class Cinemachine3rdPersonAim : Cinemachine.CinemachineExtension
  {
    // 0x04000015
    UnityEngine.LayerMask AimCollisionFilter;
    // 0x04000016
    string IgnoreTag;
    // 0x04000017
    float AimDistance;
    // 0x04000018
    UnityEngine.RectTransform AimTargetReticle;
    // 0x06000019  slot 65535  RVA 0x04186C4C
    private void OnValidate();
    // 0x0600001A  slot 65535  RVA 0x04186C7C
    private void Reset();
    // 0x0600001B  slot 12  RVA 0x04186CEC
    public virtual bool OnTransitionFromCamera(Cinemachine.ICinemachineCamera fromCam, UnityEngine.Vector3 worldUp, float deltaTime);
    // 0x0600001C  slot 65535  RVA 0x04186E44
    private void DrawReticle(Cinemachine.CinemachineBrain brain);
    // 0x0600001D  slot 65535  RVA 0x0418753C
    private UnityEngine.Vector3 GetLookAtPoint(Cinemachine.CameraState state);
    // 0x0600001E  slot 9  RVA 0x041877F4
    protected virtual void PostPipelineStageCallback(Cinemachine.CinemachineVirtualCameraBase vcam, Stage stage, Cinemachine.CameraState state, float deltaTime);
    // 0x0600001F  slot 65535  RVA 0x041878BC
    public void .ctor();
  }
}

  // token 0x0200000D
  public sealed struct Instruction
  {
    // 0x04000025
    Cinemachine.CinemachineVirtualCameraBase m_VirtualCamera;
    // 0x04000026
    float m_Hold;
    // 0x04000027
    Cinemachine.CinemachineBlendDefinition m_Blend;
  }

namespace Cinemachine
{
  // token 0x0200000C
  public class CinemachineBlendListCamera : Cinemachine.CinemachineVirtualCameraBase
  {
    // 0x04000019
    UnityEngine.Transform m_LookAt;
    // 0x0400001A
    UnityEngine.Transform m_Follow;
    // 0x0400001B
    bool m_ShowDebugText;
    // 0x0400001C
    bool m_Loop;
    // 0x0400001D
    Cinemachine.CinemachineVirtualCameraBase[] m_ChildCameras;
    // 0x0400001E
    Instruction[] m_Instructions;
    // 0x0400001F
    Cinemachine.ICinemachineCamera <LiveChild>k__BackingField;
    // 0x04000020
    Cinemachine.ICinemachineCamera <TransitioningFrom>k__BackingField;
    // 0x04000021
    Cinemachine.CameraState m_State;
    // 0x04000022
    float mActivationTime;
    // 0x04000023
    int mCurrentInstruction;
    // 0x04000024
    Cinemachine.CinemachineBlend mActiveBlend;
    // 0x06000020  slot 18  RVA 0x04189B3C
    public virtual string get_Description();
    // 0x06000021  slot 65535  RVA 0x04189CA4
    public void set_LiveChild(Cinemachine.ICinemachineCamera value);
    // 0x06000022  slot 65535  RVA 0x04189CAC
    public Cinemachine.ICinemachineCamera get_LiveChild();
    // 0x06000023  slot 21  RVA 0x04189CB4
    public virtual bool IsLiveChild(Cinemachine.ICinemachineCamera vcam, bool dominantChildOnly);
    // 0x06000024  slot 20  RVA 0x04189CD8
    public virtual Cinemachine.CameraState get_State();
    // 0x06000025  slot 22  RVA 0x04189CE8
    public virtual UnityEngine.Transform get_LookAt();
    // 0x06000026  slot 23  RVA 0x04189CF4
    public virtual void set_LookAt(UnityEngine.Transform value);
    // 0x06000027  slot 24  RVA 0x04189CFC
    public virtual UnityEngine.Transform get_Follow();
    // 0x06000028  slot 25  RVA 0x04189D08
    public virtual void set_Follow(UnityEngine.Transform value);
    // 0x06000029  slot 37  RVA 0x04189D10
    public virtual void OnTargetObjectWarped(UnityEngine.Transform target, UnityEngine.Vector3 positionDelta);
    // 0x0600002A  slot 38  RVA 0x04189FC0
    public virtual void ForceCameraPosition(UnityEngine.Vector3 pos, UnityEngine.Quaternion rot);
    // 0x0600002B  slot 29  RVA 0x0418A0C0
    public virtual void OnTransitionFromCamera(Cinemachine.ICinemachineCamera fromCam, UnityEngine.Vector3 worldUp, float deltaTime);
    // 0x0600002C  slot 65535  RVA 0x0418A1BC
    private Cinemachine.ICinemachineCamera get_TransitioningFrom();
    // 0x0600002D  slot 65535  RVA 0x0418A1C4
    private void set_TransitioningFrom(Cinemachine.ICinemachineCamera value);
    // 0x0600002E  slot 28  RVA 0x0418A1CC
    public virtual void InternalUpdateCameraState(UnityEngine.Vector3 worldUp, float deltaTime);
    // 0x0600002F  slot 34  RVA 0x0418AB6C
    protected virtual void OnEnable();
    // 0x06000030  slot 35  RVA 0x0418ACBC
    protected virtual void OnDisable();
    // 0x06000031  slot 65535  RVA 0x0418ADA0
    private void OnTransformChildrenChanged();
    // 0x06000032  slot 65535  RVA 0x0418ADAC
    private void OnGuiHandler();
    // 0x06000033  slot 65535  RVA 0x0418AF4C
    public Cinemachine.CinemachineVirtualCameraBase[] get_ChildCameras();
    // 0x06000034  slot 65535  RVA 0x0418AF70
    public bool get_IsBlending();
    // 0x06000035  slot 65535  RVA 0x0418ACB0
    private void InvalidateListOfChildren();
    // 0x06000036  slot 65535  RVA 0x04189DDC
    private void UpdateListOfChildren();
    // 0x06000037  slot 65535  RVA 0x0418AF80
    internal void ValidateInstructions();
    // 0x06000038  slot 65535  RVA 0x0418A680
    private void AdvanceCurrentInstruction(float deltaTime);
    // 0x06000039  slot 65535  RVA 0x0418B104
    public void .ctor();
    // 0x17000002
    public T Description { get; set; }
    // 0x17000003
    public T LiveChild { get; set; }
    // 0x17000004
    public T State { get; set; }
    // 0x17000005
    public T LookAt { get; set; }
    // 0x17000006
    public T Follow { get; set; }
    // 0x17000007
    public TProcessor TransitioningFrom { get; set; }
    // 0x17000008
    public FieldType ChildCameras { get; set; }
    // 0x17000009
    public FieldType IsBlending { get; set; }
  }
}

  // token 0x0200000F
  public sealed enum UpdateMethod
  {
    // 0x0400003C
    int value__;
    // 0x0400003D
    UpdateMethod FixedUpdate;
    // 0x0400003E
    UpdateMethod LateUpdate;
    // 0x0400003F
    UpdateMethod SmartUpdate;
    // 0x04000040
    UpdateMethod ManualUpdate;
  }

  // token 0x02000010
  public sealed enum BrainUpdateMethod
  {
    // 0x04000041
    int value__;
    // 0x04000042
    BrainUpdateMethod FixedUpdate;
    // 0x04000043
    BrainUpdateMethod LateUpdate;
  }

  // token 0x02000011
  public class BrainEvent : UnityEngine.Events.UnityEvent<Cinemachine.CinemachineBrain>
  {
    // 0x0600005C  slot 65535  RVA 0x03B9EA14
    public void .ctor();
  }

  // token 0x02000012
  public class VcamActivatedEvent : UnityEngine.Events.UnityEvent<Cinemachine.ICinemachineCamera, Cinemachine.ICinemachineCamera>
  {
    // 0x0600005D  slot 65535  RVA 0x03B9EB58
    public void .ctor();
  }

  // token 0x02000013
  private class BrainFrame
  {
    // 0x04000044
    int id;
    // 0x04000045
    Cinemachine.CinemachineBlend blend;
    // 0x04000046
    Cinemachine.CinemachineBlend workingBlend;
    // 0x04000047
    Cinemachine.BlendSourceVirtualCamera workingBlendSource;
    // 0x04000048
    float deltaTimeOverride;
    // 0x0600005E  slot 65535  RVA 0x03B9EA60
    public bool get_Active();
    // 0x0600005F  slot 65535  RVA 0x03B9EA7C
    public void .ctor();
    // 0x17000011
    public T Active { get; set; }
  }

  // token 0x02000014
  private sealed class <AfterPhysics>d__32
  {
    // 0x04000049
    int <>1__state;
    // 0x0400004A
    object <>2__current;
    // 0x0400004B
    Cinemachine.CinemachineBrain <>4__this;
    // 0x06000060  slot 65535  RVA 0x03B9E878
    public void .ctor(int <>1__state);
    // 0x06000061  slot 5  RVA 0x03B9E8A4
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000062  slot 6  RVA 0x03B9E8A8
    private virtual sealed bool MoveNext();
    // 0x06000063  slot 4  RVA 0x03B9E9C4
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x06000064  slot 8  RVA 0x03B9E9CC
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000065  slot 7  RVA 0x03B9EA0C
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x17000012
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x17000013
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace Cinemachine
{
  // token 0x0200000E
  public class CinemachineBrain : UnityEngine.MonoBehaviour
  {
    // 0x04000028
    bool m_ShowDebugText;
    // 0x04000029
    bool m_ShowCameraFrustum;
    // 0x0400002A
    bool m_IgnoreTimeScale;
    // 0x0400002B
    UnityEngine.Transform m_WorldUpOverride;
    // 0x0400002C
    UpdateMethod m_UpdateMethod;
    // 0x0400002D
    BrainUpdateMethod m_BlendUpdateMethod;
    // 0x0400002E
    Cinemachine.CinemachineBlendDefinition m_DefaultBlend;
    // 0x0400002F
    Cinemachine.CinemachineBlenderSettings m_CustomBlends;
    // 0x04000030
    UnityEngine.Camera m_OutputCamera;
    // 0x04000031
    BrainEvent m_CameraCutEvent;
    // 0x04000032
    VcamActivatedEvent m_CameraActivatedEvent;
    // 0x04000033
    Cinemachine.ICinemachineCamera mSoloCamera;
    // 0x04000034
    UnityEngine.Coroutine mPhysicsCoroutine;
    // 0x04000035
    UnityEngine.WaitForFixedUpdate mWaitForFixedUpdate;
    // 0x04000036
    System.Collections.Generic.List<BrainFrame> mFrameStack;
    // 0x04000037
    int mNextFrameId;
    // 0x04000038
    Cinemachine.CinemachineBlend mCurrentLiveCameras;
    // 0x04000039
    UnityEngine.AnimationCurve mDefaultLinearAnimationCurve;
    // 0x0400003A
    Cinemachine.ICinemachineCamera mActiveCameraPreviousFrame;
    // 0x0400003B
    Cinemachine.CameraState <CurrentCameraState>k__BackingField;
    // 0x0600003A  slot 65535  RVA 0x04187488
    public UnityEngine.Camera get_OutputCamera();
    // 0x0600003B  slot 65535  RVA 0x0418B3D0
    public static Cinemachine.ICinemachineCamera get_SoloCamera();
    // 0x0600003C  slot 65535  RVA 0x0418B434
    public static void set_SoloCamera(Cinemachine.ICinemachineCamera value);
    // 0x0600003D  slot 65535  RVA 0x0418B73C
    public static UnityEngine.Color GetSoloGUIColor();
    // 0x0600003E  slot 65535  RVA 0x0418B7B8
    public UnityEngine.Vector3 get_DefaultWorldUp();
    // 0x0600003F  slot 65535  RVA 0x0418B858
    private void OnEnable();
    // 0x06000040  slot 65535  RVA 0x0418BB4C
    private void OnDisable();
    // 0x06000041  slot 65535  RVA 0x0418BCF8
    private void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode);
    // 0x06000042  slot 65535  RVA 0x0418BEFC
    private void OnSceneUnloaded(UnityEngine.SceneManagement.Scene scene);
    // 0x06000043  slot 65535  RVA 0x0418BF00
    private void Start();
    // 0x06000044  slot 65535  RVA 0x0418C200
    private void OnGuiHandler();
    // 0x06000045  slot 65535  RVA 0x0418BAE0
    private System.Collections.IEnumerator AfterPhysics();
    // 0x06000046  slot 65535  RVA 0x0418C860
    private void LateUpdate();
    // 0x06000047  slot 65535  RVA 0x0418BCFC
    public void ManualUpdate();
    // 0x06000048  slot 65535  RVA 0x0418C874
    private float GetEffectiveDeltaTime(bool fixedDelta);
    // 0x06000049  slot 65535  RVA 0x0418BF0C
    private void UpdateVirtualCameras(UpdateFilter updateFilter, float deltaTime);
    // 0x0600004A  slot 65535  RVA 0x0418C734
    public Cinemachine.ICinemachineCamera get_ActiveVirtualCamera();
    // 0x0600004B  slot 65535  RVA 0x0418DA90
    private static Cinemachine.ICinemachineCamera DeepCamBFromBlend(Cinemachine.CinemachineBlend blend);
    // 0x0600004C  slot 65535  RVA 0x0418C638
    public bool get_IsBlending();
    // 0x0600004D  slot 65535  RVA 0x0418C654
    public Cinemachine.CinemachineBlend get_ActiveBlend();
    // 0x0600004E  slot 65535  RVA 0x0418DBAC
    private int GetBrainFrame(int withId);
    // 0x0600004F  slot 65535  RVA 0x0418DCCC
    public int SetCameraOverride(int overrideId, Cinemachine.ICinemachineCamera camA, Cinemachine.ICinemachineCamera camB, float weightB, float deltaTime);
    // 0x06000050  slot 65535  RVA 0x0418DF14
    public void ReleaseCameraOverride(int overrideId);
    // 0x06000051  slot 65535  RVA 0x0418D1E0
    private void ProcessActiveCamera(float deltaTime);
    // 0x06000052  slot 65535  RVA 0x0418CA78
    private void UpdateFrame0(float deltaTime);
    // 0x06000053  slot 65535  RVA 0x0418CDEC
    public void ComputeCurrentBlend(Cinemachine.CinemachineBlend outputBlend, int numTopLayersToExclude);
    // 0x06000054  slot 65535  RVA 0x041871C0
    public bool IsLive(Cinemachine.ICinemachineCamera vcam, bool dominantChildOnly);
    // 0x06000055  slot 65535  RVA 0x0418E644
    public Cinemachine.CameraState get_CurrentCameraState();
    // 0x06000056  slot 65535  RVA 0x0418E654
    private void set_CurrentCameraState(Cinemachine.CameraState value);
    // 0x06000057  slot 65535  RVA 0x0418E214
    private Cinemachine.ICinemachineCamera TopCameraFromPriorityQueue();
    // 0x06000058  slot 65535  RVA 0x0418E3D8
    private Cinemachine.CinemachineBlendDefinition LookupBlend(Cinemachine.ICinemachineCamera fromKey, Cinemachine.ICinemachineCamera toKey);
    // 0x06000059  slot 65535  RVA 0x0418DFF0
    private void PushStateToUnityCamera(Cinemachine.CameraState state);
    // 0x0600005A  slot 65535  RVA 0x0418E730
    public void .ctor();
    // 0x0600005B  slot 65535  RVA 0x0418E88C
    private static void .cctor();
    // 0x1700000A
    public T OutputCamera { get; set; }
    // 0x1700000B
    public T SoloCamera { get; set; }
    // 0x1700000C
    public T DefaultWorldUp { get; set; }
    // 0x1700000D
    public ReturnType ActiveVirtualCamera { get; set; }
    // 0x1700000E
    public FieldType IsBlending { get; set; }
    // 0x1700000F
    public FieldType ActiveBlend { get; set; }
    // 0x17000010
    public T CurrentCameraState { get; set; }
  }
}

  // token 0x02000016
  private sealed struct Pair
  {
    // 0x0400005E
    int a;
    // 0x0400005F
    float b;
  }

  // token 0x02000017
  private sealed class <>c
  {
    // 0x04000060
    <>c <>9;
    // 0x04000061
    System.Comparison<Pair> <>9__47_0;
    // 0x06000082  slot 65535  RVA 0x03B9EBA4
    private static void .cctor();
    // 0x06000083  slot 65535  RVA 0x03B9EC04
    public void .ctor();
    // 0x06000084  slot 65535  RVA 0x03B9EC0C
    internal int <Randomize>b__47_0(Pair p1, Pair p2);
  }

namespace Cinemachine
{
  // token 0x02000015
  public class CinemachineClearShot : Cinemachine.CinemachineVirtualCameraBase
  {
    // 0x0400004C
    UnityEngine.Transform m_LookAt;
    // 0x0400004D
    UnityEngine.Transform m_Follow;
    // 0x0400004E
    bool m_ShowDebugText;
    // 0x0400004F
    Cinemachine.CinemachineVirtualCameraBase[] m_ChildCameras;
    // 0x04000050
    float m_ActivateAfter;
    // 0x04000051
    float m_MinDuration;
    // 0x04000052
    bool m_RandomizeChoice;
    // 0x04000053
    Cinemachine.CinemachineBlendDefinition m_DefaultBlend;
    // 0x04000054
    Cinemachine.CinemachineBlenderSettings m_CustomBlends;
    // 0x04000055
    Cinemachine.ICinemachineCamera <LiveChild>k__BackingField;
    // 0x04000056
    Cinemachine.CameraState m_State;
    // 0x04000057
    float mActivationTime;
    // 0x04000058
    float mPendingActivationTime;
    // 0x04000059
    Cinemachine.ICinemachineCamera mPendingCamera;
    // 0x0400005A
    Cinemachine.CinemachineBlend mActiveBlend;
    // 0x0400005B
    bool mRandomizeNow;
    // 0x0400005C
    Cinemachine.CinemachineVirtualCameraBase[] m_RandomizedChilden;
    // 0x0400005D
    Cinemachine.ICinemachineCamera <TransitioningFrom>k__BackingField;
    // 0x06000066  slot 18  RVA 0x0418EAD8
    public virtual string get_Description();
    // 0x06000067  slot 65535  RVA 0x0418EC40
    public void set_LiveChild(Cinemachine.ICinemachineCamera value);
    // 0x06000068  slot 65535  RVA 0x0418EC48
    public Cinemachine.ICinemachineCamera get_LiveChild();
    // 0x06000069  slot 20  RVA 0x0418EC50
    public virtual Cinemachine.CameraState get_State();
    // 0x0600006A  slot 21  RVA 0x0418EC60
    public virtual bool IsLiveChild(Cinemachine.ICinemachineCamera vcam, bool dominantChildOnly);
    // 0x0600006B  slot 22  RVA 0x0418EC84
    public virtual UnityEngine.Transform get_LookAt();
    // 0x0600006C  slot 23  RVA 0x0418EC90
    public virtual void set_LookAt(UnityEngine.Transform value);
    // 0x0600006D  slot 24  RVA 0x0418EC98
    public virtual UnityEngine.Transform get_Follow();
    // 0x0600006E  slot 25  RVA 0x0418ECA4
    public virtual void set_Follow(UnityEngine.Transform value);
    // 0x0600006F  slot 37  RVA 0x0418ECAC
    public virtual void OnTargetObjectWarped(UnityEngine.Transform target, UnityEngine.Vector3 positionDelta);
    // 0x06000070  slot 38  RVA 0x0418EF48
    public virtual void ForceCameraPosition(UnityEngine.Vector3 pos, UnityEngine.Quaternion rot);
    // 0x06000071  slot 28  RVA 0x0418F048
    public virtual void InternalUpdateCameraState(UnityEngine.Vector3 worldUp, float deltaTime);
    // 0x06000072  slot 34  RVA 0x0418FC44
    protected virtual void OnEnable();
    // 0x06000073  slot 35  RVA 0x0418FD9C
    protected virtual void OnDisable();
    // 0x06000074  slot 65535  RVA 0x0418FE80
    public void OnTransformChildrenChanged();
    // 0x06000075  slot 65535  RVA 0x0418FE90
    private void OnGuiHandler();
    // 0x06000076  slot 65535  RVA 0x04190030
    public bool get_IsBlending();
    // 0x06000077  slot 65535  RVA 0x04190040
    public Cinemachine.CinemachineVirtualCameraBase[] get_ChildCameras();
    // 0x06000078  slot 65535  RVA 0x0418FD8C
    private void InvalidateListOfChildren();
    // 0x06000079  slot 65535  RVA 0x04190064
    public void ResetRandomization();
    // 0x0600007A  slot 65535  RVA 0x0418ED78
    private void UpdateListOfChildren();
    // 0x0600007B  slot 65535  RVA 0x0418F404
    private Cinemachine.ICinemachineCamera ChooseCurrentCamera(UnityEngine.Vector3 worldUp);
    // 0x0600007C  slot 65535  RVA 0x04190074
    private Cinemachine.CinemachineVirtualCameraBase[] Randomize(Cinemachine.CinemachineVirtualCameraBase[] src);
    // 0x0600007D  slot 65535  RVA 0x0418F9D8
    private Cinemachine.CinemachineBlendDefinition LookupBlend(Cinemachine.ICinemachineCamera fromKey, Cinemachine.ICinemachineCamera toKey);
    // 0x0600007E  slot 29  RVA 0x04190334
    public virtual void OnTransitionFromCamera(Cinemachine.ICinemachineCamera fromCam, UnityEngine.Vector3 worldUp, float deltaTime);
    // 0x0600007F  slot 65535  RVA 0x041903D8
    private Cinemachine.ICinemachineCamera get_TransitioningFrom();
    // 0x06000080  slot 65535  RVA 0x041903E0
    private void set_TransitioningFrom(Cinemachine.ICinemachineCamera value);
    // 0x06000081  slot 65535  RVA 0x041903E8
    public void .ctor();
    // 0x17000014
    public T Description { get; set; }
    // 0x17000015
    public T LiveChild { get; set; }
    // 0x17000016
    public T State { get; set; }
    // 0x17000017
    public T LookAt { get; set; }
    // 0x17000018
    public T Follow { get; set; }
    // 0x17000019
    public ReturnType IsBlending { get; set; }
    // 0x1700001A
    public FieldType ChildCameras { get; set; }
    // 0x1700001B
    public ReturnType TransitioningFrom { get; set; }
  }
}

  // token 0x02000019
  public sealed enum ResolutionStrategy
  {
    // 0x04000076
    int value__;
    // 0x04000077
    ResolutionStrategy PullCameraForward;
    // 0x04000078
    ResolutionStrategy PreserveCameraHeight;
    // 0x04000079
    ResolutionStrategy PreserveCameraDistance;
  }

  // token 0x0200001A
  private class VcamExtraState
  {
    // 0x0400007A
    UnityEngine.Vector3 m_previousDisplacement;
    // 0x0400007B
    UnityEngine.Vector3 m_previousDisplacementCorrection;
    // 0x0400007C
    float colliderDisplacement;
    // 0x0400007D
    bool targetObscured;
    // 0x0400007E
    float occlusionStartTime;
    // 0x0400007F
    System.Collections.Generic.List<UnityEngine.Vector3> debugResolutionPath;
    // 0x04000080
    float m_SmoothedDistance;
    // 0x04000081
    float m_SmoothedTime;
    // 0x06000098  slot 65535  RVA 0x03B9EC54
    public void AddPointToDebugPath(UnityEngine.Vector3 p);
    // 0x06000099  slot 65535  RVA 0x03B9EC58
    public float ApplyDistanceSmoothing(float distance, float smoothingTime);
    // 0x0600009A  slot 65535  RVA 0x03B9ED18
    public void UpdateDistanceSmoothing(float distance, float smoothingTime);
    // 0x0600009B  slot 65535  RVA 0x03B9EDA0
    public void ResetDistanceSmoothing(float smoothingTime);
    // 0x0600009C  slot 65535  RVA 0x03B9EE24
    public void .ctor();
  }

namespace Cinemachine
{
  // token 0x02000018
  public class CinemachineCollider : Cinemachine.CinemachineExtension
  {
    // 0x04000062
    UnityEngine.LayerMask m_CollideAgainst;
    // 0x04000063
    string m_IgnoreTag;
    // 0x04000064
    UnityEngine.LayerMask m_TransparentLayers;
    // 0x04000065
    float m_MinimumDistanceFromTarget;
    // 0x04000066
    bool m_AvoidObstacles;
    // 0x04000067
    float m_DistanceLimit;
    // 0x04000068
    float m_MinimumOcclusionTime;
    // 0x04000069
    float m_CameraRadius;
    // 0x0400006A
    ResolutionStrategy m_Strategy;
    // 0x0400006B
    int m_MaximumEffort;
    // 0x0400006C
    float m_SmoothingTime;
    // 0x0400006D
    float m_Damping;
    // 0x0400006E
    float m_DampingWhenOccluded;
    // 0x0400006F
    float m_OptimalTargetDistance;
    // 0x04000070
    float PrecisionSlush;
    // 0x04000071
    UnityEngine.RaycastHit[] m_CornerBuffer;
    // 0x04000072
    float AngleThreshold;
    // 0x04000073
    UnityEngine.Collider[] mColliderBuffer;
    // 0x04000074
    UnityEngine.SphereCollider mCameraCollider;
    // 0x04000075
    UnityEngine.GameObject mCameraColliderGameObject;
    // 0x06000085  slot 65535  RVA 0x04190478
    public bool IsTargetObscured(Cinemachine.ICinemachineCamera vcam);
    // 0x06000086  slot 65535  RVA 0x041904E4
    public bool CameraWasDisplaced(Cinemachine.ICinemachineCamera vcam);
    // 0x06000087  slot 65535  RVA 0x04190500
    public float GetCameraDisplacementDistance(Cinemachine.ICinemachineCamera vcam);
    // 0x06000088  slot 65535  RVA 0x0419056C
    private void OnValidate();
    // 0x06000089  slot 6  RVA 0x041905F0
    protected virtual void OnDestroy();
    // 0x0600008A  slot 65535  RVA 0x04190790
    public System.Collections.Generic.List<System.Collections.Generic.List<UnityEngine.Vector3>> get_DebugPaths();
    // 0x0600008B  slot 13  RVA 0x04190950
    public virtual float GetMaxDampTime();
    // 0x0600008C  slot 9  RVA 0x04190984
    protected virtual void PostPipelineStageCallback(Cinemachine.CinemachineVirtualCameraBase vcam, Stage stage, Cinemachine.CameraState state, float deltaTime);
    // 0x0600008D  slot 65535  RVA 0x04191040
    private UnityEngine.Vector3 PreserveLignOfSight(Cinemachine.CameraState state, VcamExtraState extra);
    // 0x0600008E  slot 65535  RVA 0x0419200C
    private UnityEngine.Vector3 PullCameraInFrontOfNearestObstacle(UnityEngine.Vector3 cameraPos, UnityEngine.Vector3 lookAtPos, int layerMask, UnityEngine.RaycastHit hitInfo);
    // 0x0600008F  slot 65535  RVA 0x0419225C
    private UnityEngine.Vector3 PushCameraBack(UnityEngine.Vector3 currentPos, UnityEngine.Vector3 pushDir, UnityEngine.RaycastHit obstacle, UnityEngine.Vector3 lookAtPos, UnityEngine.Plane startPlane, float targetDistance, int iterations, VcamExtraState extra);
    // 0x06000090  slot 65535  RVA 0x041928B8
    private bool GetWalkingDirection(UnityEngine.Vector3 pos, UnityEngine.Vector3 pushDir, UnityEngine.RaycastHit obstacle, UnityEngine.Vector3 outDir);
    // 0x06000091  slot 65535  RVA 0x04192E90
    private float GetPushBackDistance(UnityEngine.Ray ray, UnityEngine.Plane startPlane, float targetDistance, UnityEngine.Vector3 lookAtPos);
    // 0x06000092  slot 65535  RVA 0x04193014
    private float ClampRayToBounds(UnityEngine.Ray ray, float distance, UnityEngine.Bounds bounds);
    // 0x06000093  slot 65535  RVA 0x04190618
    private static void DestroyCollider();
    // 0x06000094  slot 65535  RVA 0x0419133C
    private UnityEngine.Vector3 RespectCameraRadius(UnityEngine.Vector3 cameraPos, Cinemachine.CameraState state);
    // 0x06000095  slot 65535  RVA 0x04191E44
    private bool CheckForTargetObstructions(Cinemachine.CameraState state);
    // 0x06000096  slot 65535  RVA 0x04191BF8
    private bool IsTargetOffscreen(Cinemachine.CameraState state);
    // 0x06000097  slot 65535  RVA 0x041934E4
    public void .ctor();
    // 0x1700001C
    public T DebugPaths { get; set; }
  }
}

  // token 0x0200001C
  public sealed enum Mode
  {
    // 0x0400008A
    int value__;
    // 0x0400008B
    Mode Confine2D;
    // 0x0400008C
    Mode Confine3D;
  }

  // token 0x0200001D
  private class VcamExtraState
  {
    // 0x0400008D
    UnityEngine.Vector3 m_previousDisplacement;
    // 0x0400008E
    float confinerDisplacement;
    // 0x060000A9  slot 65535  RVA 0x03B9F414
    public void .ctor();
  }

namespace Cinemachine
{
  // token 0x0200001B
  public class CinemachineConfiner : Cinemachine.CinemachineExtension
  {
    // 0x04000082
    Mode m_ConfineMode;
    // 0x04000083
    UnityEngine.Collider m_BoundingVolume;
    // 0x04000084
    UnityEngine.Collider2D m_BoundingShape2D;
    // 0x04000085
    UnityEngine.Collider2D m_BoundingShape2DCache;
    // 0x04000086
    bool m_ConfineScreenEdges;
    // 0x04000087
    float m_Damping;
    // 0x04000088
    System.Collections.Generic.List<System.Collections.Generic.List<UnityEngine.Vector2>> m_pathCache;
    // 0x04000089
    int m_pathTotalPointCount;
    // 0x0600009D  slot 65535  RVA 0x04195938
    public bool CameraWasDisplaced(Cinemachine.CinemachineVirtualCameraBase vcam);
    // 0x0600009E  slot 65535  RVA 0x04195954
    public float GetCameraDisplacementDistance(Cinemachine.CinemachineVirtualCameraBase vcam);
    // 0x0600009F  slot 65535  RVA 0x041959C0
    private void OnValidate();
    // 0x060000A0  slot 7  RVA 0x041959F0
    protected virtual void ConnectToVcam(bool connect);
    // 0x060000A1  slot 65535  RVA 0x041959FC
    public bool get_IsValid();
    // 0x060000A2  slot 13  RVA 0x04195ACC
    public virtual float GetMaxDampTime();
    // 0x060000A3  slot 9  RVA 0x04195AD4
    protected virtual void PostPipelineStageCallback(Cinemachine.CinemachineVirtualCameraBase vcam, Stage stage, Cinemachine.CameraState state, float deltaTime);
    // 0x060000A4  slot 65535  RVA 0x0419630C
    public void InvalidatePathCache();
    // 0x060000A5  slot 65535  RVA 0x04196318
    private bool ValidatePathCache();
    // 0x060000A6  slot 65535  RVA 0x04195FF4
    private UnityEngine.Vector3 ConfinePoint(UnityEngine.Vector3 camPos);
    // 0x060000A7  slot 65535  RVA 0x04195C90
    private UnityEngine.Vector3 ConfineScreenEdges(Cinemachine.CinemachineVirtualCameraBase vcam, Cinemachine.CameraState state);
    // 0x060000A8  slot 65535  RVA 0x041968C4
    public void .ctor();
    // 0x1700001D
    public T IsValid { get; set; }
  }
}

  // token 0x0200001F
  public sealed enum UpdateMethod
  {
    // 0x04000094
    int value__;
    // 0x04000095
    UpdateMethod Update;
    // 0x04000096
    UpdateMethod FixedUpdate;
    // 0x04000097
    UpdateMethod LateUpdate;
  }

namespace Cinemachine
{
  // token 0x0200001E
  public class CinemachineDollyCart : UnityEngine.MonoBehaviour
  {
    // 0x0400008F
    Cinemachine.CinemachinePathBase m_Path;
    // 0x04000090
    UpdateMethod m_UpdateMethod;
    // 0x04000091
    PositionUnits m_PositionUnits;
    // 0x04000092
    float m_Speed;
    // 0x04000093
    float m_Position;
    // 0x060000AA  slot 65535  RVA 0x041F1504
    private void FixedUpdate();
    // 0x060000AB  slot 65535  RVA 0x041F169C
    private void Update();
    // 0x060000AC  slot 65535  RVA 0x041F1704
    private void LateUpdate();
    // 0x060000AD  slot 65535  RVA 0x041F1550
    private void SetCartPosition(float distanceAlongPath);
    // 0x060000AE  slot 65535  RVA 0x041F17C8
    public void .ctor();
  }
}

namespace Cinemachine
{
  // token 0x02000020
  public class CinemachineExternalCamera : Cinemachine.CinemachineVirtualCameraBase
  {
    // 0x04000098
    UnityEngine.Transform m_LookAt;
    // 0x04000099
    UnityEngine.Camera m_Camera;
    // 0x0400009A
    Cinemachine.CameraState m_State;
    // 0x0400009B
    UnityEngine.Transform <Follow>k__BackingField;
    // 0x0400009C
    BlendHint m_BlendHint;
    // 0x060000AF  slot 20  RVA 0x041F1A64
    public virtual Cinemachine.CameraState get_State();
    // 0x060000B0  slot 22  RVA 0x041F1A74
    public virtual UnityEngine.Transform get_LookAt();
    // 0x060000B1  slot 23  RVA 0x041F1A7C
    public virtual void set_LookAt(UnityEngine.Transform value);
    // 0x060000B2  slot 24  RVA 0x041F1A84
    public virtual UnityEngine.Transform get_Follow();
    // 0x060000B3  slot 25  RVA 0x041F1A8C
    public virtual void set_Follow(UnityEngine.Transform value);
    // 0x060000B4  slot 28  RVA 0x041F1A94
    public virtual void InternalUpdateCameraState(UnityEngine.Vector3 worldUp, float deltaTime);
    // 0x060000B5  slot 65535  RVA 0x041F1E5C
    public void .ctor();
    // 0x1700001E
    public T State { get; set; }
    // 0x1700001F
    public T LookAt { get; set; }
    // 0x17000020
    public T Follow { get; set; }
  }
}

  // token 0x02000022
  private class VcamExtraState
  {
    // 0x040000A1
    float m_previousFrameZoom;
    // 0x060000BA  slot 65535  RVA 0x03B9FFD0
    public void .ctor();
  }

namespace Cinemachine
{
  // token 0x02000021
  public class CinemachineFollowZoom : Cinemachine.CinemachineExtension
  {
    // 0x0400009D
    float m_Width;
    // 0x0400009E
    float m_Damping;
    // 0x0400009F
    float m_MinFOV;
    // 0x040000A0
    float m_MaxFOV;
    // 0x060000B6  slot 65535  RVA 0x041F2144
    private void OnValidate();
    // 0x060000B7  slot 13  RVA 0x041F21BC
    public virtual float GetMaxDampTime();
    // 0x060000B8  slot 9  RVA 0x041F21C4
    protected virtual void PostPipelineStageCallback(Cinemachine.CinemachineVirtualCameraBase vcam, Stage stage, Cinemachine.CameraState state, float deltaTime);
    // 0x060000B9  slot 65535  RVA 0x041F240C
    public void .ctor();
  }
}

  // token 0x02000024
  public sealed struct Orbit
  {
    // 0x040000C0
    float m_Height;
    // 0x040000C1
    float m_Radius;
    // 0x060000DE  slot 65535  RVA 0x03BA083C
    public void .ctor(float h, float r);
  }

  // token 0x02000025
  public sealed class CreateRigDelegate : System.MulticastDelegate
  {
    // 0x060000DF  slot 65535  RVA 0x03B9FFD8
    public void .ctor(object object, System.IntPtr method);
    // 0x060000E0  slot 13  RVA 0x03BA0038
    public virtual Cinemachine.CinemachineVirtualCamera Invoke(Cinemachine.CinemachineFreeLook vcam, string name, Cinemachine.CinemachineVirtualCamera copyFrom);
    // 0x060000E1  slot 14  RVA 0x03BA03F8
    public virtual System.IAsyncResult BeginInvoke(Cinemachine.CinemachineFreeLook vcam, string name, Cinemachine.CinemachineVirtualCamera copyFrom, System.AsyncCallback callback, object object);
    // 0x060000E2  slot 15  RVA 0x03BA0428
    public virtual Cinemachine.CinemachineVirtualCamera EndInvoke(System.IAsyncResult result);
  }

  // token 0x02000026
  public sealed class DestroyRigDelegate : System.MulticastDelegate
  {
    // 0x060000E3  slot 65535  RVA 0x03BA0434
    public void .ctor(object object, System.IntPtr method);
    // 0x060000E4  slot 13  RVA 0x03BA0494
    public virtual void Invoke(UnityEngine.GameObject rig);
    // 0x060000E5  slot 14  RVA 0x03BA080C
    public virtual System.IAsyncResult BeginInvoke(UnityEngine.GameObject rig, System.AsyncCallback callback, object object);
    // 0x060000E6  slot 15  RVA 0x03BA0830
    public virtual void EndInvoke(System.IAsyncResult result);
  }

namespace Cinemachine
{
  // token 0x02000023
  public class CinemachineFreeLook : Cinemachine.CinemachineVirtualCameraBase
  {
    // 0x040000A2
    UnityEngine.Transform m_LookAt;
    // 0x040000A3
    UnityEngine.Transform m_Follow;
    // 0x040000A4
    bool m_CommonLens;
    // 0x040000A5
    Cinemachine.LensSettings m_Lens;
    // 0x040000A6
    TransitionParams m_Transitions;
    // 0x040000A7
    BlendHint m_LegacyBlendHint;
    // 0x040000A8
    Cinemachine.AxisState m_YAxis;
    // 0x040000A9
    Recentering m_YAxisRecentering;
    // 0x040000AA
    Cinemachine.AxisState m_XAxis;
    // 0x040000AB
    Heading m_Heading;
    // 0x040000AC
    Recentering m_RecenterToTargetHeading;
    // 0x040000AD
    BindingMode m_BindingMode;
    // 0x040000AE
    float m_SplineCurvature;
    // 0x040000AF
    Orbit[] m_Orbits;
    // 0x040000B0
    float m_LegacyHeadingBias;
    // 0x040000B1
    bool mUseLegacyRigDefinitions;
    // 0x040000B2
    bool mIsDestroyed;
    // 0x040000B3
    Cinemachine.CameraState m_State;
    // 0x040000B4
    Cinemachine.CinemachineVirtualCamera[] m_Rigs;
    // 0x040000B5
    Cinemachine.CinemachineOrbitalTransposer[] mOrbitals;
    // 0x040000B6
    Cinemachine.CinemachineBlend mBlendA;
    // 0x040000B7
    Cinemachine.CinemachineBlend mBlendB;
    // 0x040000B8
    CreateRigDelegate CreateRigOverride;
    // 0x040000B9
    DestroyRigDelegate DestroyRigOverride;
    // 0x040000BA
    float <CachedXAxisHeading>k__BackingField;
    // 0x040000BB
    Orbit[] m_CachedOrbits;
    // 0x040000BC
    float m_CachedTension;
    // 0x040000BD
    UnityEngine.Vector4[] m_CachedKnots;
    // 0x040000BE
    UnityEngine.Vector4[] m_CachedCtrl1;
    // 0x040000BF
    UnityEngine.Vector4[] m_CachedCtrl2;
    // 0x060000BB  slot 33  RVA 0x041F4314
    protected virtual void OnValidate();
    // 0x060000BC  slot 65535  RVA 0x041F43E4
    public Cinemachine.CinemachineVirtualCamera GetRig(int i);
    // 0x060000BD  slot 65535  RVA 0x041F4648
    public static string[] get_RigNames();
    // 0x060000BE  slot 34  RVA 0x041F4778
    protected virtual void OnEnable();
    // 0x060000BF  slot 65535  RVA 0x041F47A8
    public void UpdateInputAxisProvider();
    // 0x060000C0  slot 30  RVA 0x041F4844
    protected virtual void OnDestroy();
    // 0x060000C1  slot 65535  RVA 0x041F4998
    private void OnTransformChildrenChanged();
    // 0x060000C2  slot 65535  RVA 0x041F49A0
    private void Reset();
    // 0x060000C3  slot 26  RVA 0x041F4EFC
    public virtual bool get_PreviousStateIsValid();
    // 0x060000C4  slot 27  RVA 0x041F4F04
    public virtual void set_PreviousStateIsValid(bool value);
    // 0x060000C5  slot 20  RVA 0x041F5008
    public virtual Cinemachine.CameraState get_State();
    // 0x060000C6  slot 22  RVA 0x041F5018
    public virtual UnityEngine.Transform get_LookAt();
    // 0x060000C7  slot 23  RVA 0x041F5024
    public virtual void set_LookAt(UnityEngine.Transform value);
    // 0x060000C8  slot 24  RVA 0x041F502C
    public virtual UnityEngine.Transform get_Follow();
    // 0x060000C9  slot 25  RVA 0x041F5038
    public virtual void set_Follow(UnityEngine.Transform value);
    // 0x060000CA  slot 21  RVA 0x041F5040
    public virtual bool IsLiveChild(Cinemachine.ICinemachineCamera vcam, bool dominantChildOnly);
    // 0x060000CB  slot 37  RVA 0x041F5164
    public virtual void OnTargetObjectWarped(UnityEngine.Transform target, UnityEngine.Vector3 positionDelta);
    // 0x060000CC  slot 38  RVA 0x041F5238
    public virtual void ForceCameraPosition(UnityEngine.Vector3 pos, UnityEngine.Quaternion rot);
    // 0x060000CD  slot 28  RVA 0x041F5F14
    public virtual void InternalUpdateCameraState(UnityEngine.Vector3 worldUp, float deltaTime);
    // 0x060000CE  slot 29  RVA 0x041F640C
    public virtual void OnTransitionFromCamera(Cinemachine.ICinemachineCamera fromCam, UnityEngine.Vector3 worldUp, float deltaTime);
    // 0x060000CF  slot 65535  RVA 0x041F5468
    private float GetYAxisClosestValue(UnityEngine.Vector3 cameraPos, UnityEngine.Vector3 up);
    // 0x060000D0  slot 65535  RVA 0x041F43DC
    private void InvalidateRigCache();
    // 0x060000D1  slot 65535  RVA 0x041F49A4
    private void DestroyRigs();
    // 0x060000D2  slot 65535  RVA 0x041F6A2C
    private Cinemachine.CinemachineVirtualCamera[] CreateRigs(Cinemachine.CinemachineVirtualCamera[] copyFrom);
    // 0x060000D3  slot 65535  RVA 0x041F4444
    private void UpdateRigCache();
    // 0x060000D4  slot 65535  RVA 0x041F6ED4
    private int LocateExistingRigs(string[] rigNames, bool forceOrbital);
    // 0x060000D5  slot 65535  RVA 0x041F7778
    private float get_CachedXAxisHeading();
    // 0x060000D6  slot 65535  RVA 0x041F7780
    private void set_CachedXAxisHeading(float value);
    // 0x060000D7  slot 65535  RVA 0x041F7788
    private float UpdateXAxisHeading(Cinemachine.CinemachineOrbitalTransposer orbital, float deltaTime, UnityEngine.Vector3 up);
    // 0x060000D8  slot 65535  RVA 0x041F5A18
    private void PushSettingsToRigs();
    // 0x060000D9  slot 65535  RVA 0x041F5138
    private float GetYAxisValue();
    // 0x060000DA  slot 65535  RVA 0x041F6280
    private Cinemachine.CameraState CalculateNewState(UnityEngine.Vector3 worldUp, float deltaTime);
    // 0x060000DB  slot 65535  RVA 0x041F6890
    public UnityEngine.Vector3 GetLocalPositionForCameraFromInput(float t);
    // 0x060000DC  slot 65535  RVA 0x041F7A7C
    private void UpdateCachedSpline();
    // 0x060000DD  slot 65535  RVA 0x041F7DFC
    public void .ctor();
    // 0x17000021
    public T RigNames { get; set; }
    // 0x17000022
    public T PreviousStateIsValid { get; set; }
    // 0x17000023
    public T State { get; set; }
    // 0x17000024
    public T LookAt { get; set; }
    // 0x17000025
    public ArrayType Follow { get; set; }
    // 0x17000026
    public T CachedXAxisHeading { get; set; }
  }
}

namespace Cinemachine
{
  // token 0x02000027
  public class CinemachineMixingCamera : Cinemachine.CinemachineVirtualCameraBase
  {
    // 0x040000C2
    int MaxCameras;
    // 0x040000C3
    float m_Weight0;
    // 0x040000C4
    float m_Weight1;
    // 0x040000C5
    float m_Weight2;
    // 0x040000C6
    float m_Weight3;
    // 0x040000C7
    float m_Weight4;
    // 0x040000C8
    float m_Weight5;
    // 0x040000C9
    float m_Weight6;
    // 0x040000CA
    float m_Weight7;
    // 0x040000CB
    Cinemachine.CameraState m_State;
    // 0x040000CC
    Cinemachine.ICinemachineCamera <LiveChild>k__BackingField;
    // 0x040000CD
    UnityEngine.Transform <LookAt>k__BackingField;
    // 0x040000CE
    UnityEngine.Transform <Follow>k__BackingField;
    // 0x040000CF
    Cinemachine.CinemachineVirtualCameraBase[] m_ChildCameras;
    // 0x040000D0
    System.Collections.Generic.Dictionary<Cinemachine.CinemachineVirtualCameraBase, int> m_indexMap;
    // 0x060000E7  slot 65535  RVA 0x041FAF64
    public float GetWeight(int index);
    // 0x060000E8  slot 65535  RVA 0x041FB07C
    public void SetWeight(int index, float w);
    // 0x060000E9  slot 65535  RVA 0x041FB1A4
    public float GetWeight(Cinemachine.CinemachineVirtualCameraBase vcam);
    // 0x060000EA  slot 65535  RVA 0x041FB550
    public void SetWeight(Cinemachine.CinemachineVirtualCameraBase vcam, float w);
    // 0x060000EB  slot 65535  RVA 0x041FB6C8
    private void set_LiveChild(Cinemachine.ICinemachineCamera value);
    // 0x060000EC  slot 65535  RVA 0x041FB6D0
    private Cinemachine.ICinemachineCamera get_LiveChild();
    // 0x060000ED  slot 20  RVA 0x041FB6D8
    public virtual Cinemachine.CameraState get_State();
    // 0x060000EE  slot 22  RVA 0x041FB6E8
    public virtual UnityEngine.Transform get_LookAt();
    // 0x060000EF  slot 23  RVA 0x041FB6F0
    public virtual void set_LookAt(UnityEngine.Transform value);
    // 0x060000F0  slot 24  RVA 0x041FB6F8
    public virtual UnityEngine.Transform get_Follow();
    // 0x060000F1  slot 25  RVA 0x041FB700
    public virtual void set_Follow(UnityEngine.Transform value);
    // 0x060000F2  slot 37  RVA 0x041FB708
    public virtual void OnTargetObjectWarped(UnityEngine.Transform target, UnityEngine.Vector3 positionDelta);
    // 0x060000F3  slot 38  RVA 0x041FB7D4
    public virtual void ForceCameraPosition(UnityEngine.Vector3 pos, UnityEngine.Quaternion rot);
    // 0x060000F4  slot 34  RVA 0x041FB8D4
    protected virtual void OnEnable();
    // 0x060000F5  slot 65535  RVA 0x041FB90C
    public void OnTransformChildrenChanged();
    // 0x060000F6  slot 33  RVA 0x041FB918
    protected virtual void OnValidate();
    // 0x060000F7  slot 21  RVA 0x041FB974
    public virtual bool IsLiveChild(Cinemachine.ICinemachineCamera vcam, bool dominantChildOnly);
    // 0x060000F8  slot 65535  RVA 0x041FBA3C
    public Cinemachine.CinemachineVirtualCameraBase[] get_ChildCameras();
    // 0x060000F9  slot 65535  RVA 0x041FB900
    protected void InvalidateListOfChildren();
    // 0x060000FA  slot 65535  RVA 0x041FB308
    protected void ValidateListOfChildren();
    // 0x060000FB  slot 29  RVA 0x041FBA60
    public virtual void OnTransitionFromCamera(Cinemachine.ICinemachineCamera fromCam, UnityEngine.Vector3 worldUp, float deltaTime);
    // 0x060000FC  slot 28  RVA 0x041FBBB0
    public virtual void InternalUpdateCameraState(UnityEngine.Vector3 worldUp, float deltaTime);
    // 0x060000FD  slot 65535  RVA 0x041FBDEC
    public void .ctor();
    // 0x17000027
    public T LiveChild { get; set; }
    // 0x17000028
    public T State { get; set; }
    // 0x17000029
    public T LookAt { get; set; }
    // 0x1700002A
    public T Follow { get; set; }
    // 0x1700002B
    public FieldType ChildCameras { get; set; }
  }
}

  // token 0x02000029
  public sealed struct Waypoint
  {
    // 0x040000D3
    UnityEngine.Vector3 position;
    // 0x040000D4
    UnityEngine.Vector3 tangent;
    // 0x040000D5
    float roll;
  }

namespace Cinemachine
{
  // token 0x02000028
  public class CinemachinePath : Cinemachine.CinemachinePathBase
  {
    // 0x040000D1
    bool m_Looped;
    // 0x040000D2
    Waypoint[] m_Waypoints;
    // 0x060000FE  slot 4  RVA 0x041FDD28
    public virtual float get_MinPos();
    // 0x060000FF  slot 5  RVA 0x041FDD30
    public virtual float get_MaxPos();
    // 0x06000100  slot 6  RVA 0x041FDD70
    public virtual bool get_Looped();
    // 0x06000101  slot 65535  RVA 0x041FDD78
    private void Reset();
    // 0x06000102  slot 13  RVA 0x041FDE58
    public virtual int get_DistanceCacheSampleStepsPerSegment();
    // 0x06000103  slot 65535  RVA 0x041FDE60
    private float GetBoundingIndices(float pos, int indexA, int indexB);
    // 0x06000104  slot 8  RVA 0x041FDF50
    public virtual UnityEngine.Vector3 EvaluatePosition(float pos);
    // 0x06000105  slot 9  RVA 0x041FE0BC
    public virtual UnityEngine.Vector3 EvaluateTangent(float pos);
    // 0x06000106  slot 10  RVA 0x041FE25C
    public virtual UnityEngine.Quaternion EvaluateOrientation(float pos);
    // 0x06000107  slot 65535  RVA 0x041FE4B8
    private void OnValidate();
    // 0x06000108  slot 65535  RVA 0x041FE4C8
    public void .ctor();
    // 0x1700002C
    public T MinPos { get; set; }
    // 0x1700002D
    public T MaxPos { get; set; }
    // 0x1700002E
    public T Looped { get; set; }
    // 0x1700002F
    public T DistanceCacheSampleStepsPerSegment { get; set; }
  }
}

namespace Cinemachine
{
  // token 0x0200002A
  public sealed class CinemachinePipeline : UnityEngine.MonoBehaviour
  {
    // 0x06000109  slot 65535  RVA 0x041FF0C4
    public void .ctor();
  }
}

namespace Cinemachine
{
  // token 0x0200002B
  public class CinemachinePixelPerfect : UnityEngine.MonoBehaviour
  {
    // 0x0600010A  slot 65535  RVA 0x041FF0CC
    public void .ctor();
  }
}

  // token 0x0200002D
  public sealed struct Waypoint
  {
    // 0x040000DB
    UnityEngine.Vector3 position;
    // 0x040000DC
    float roll;
    // 0x06000119  slot 65535  RVA 0x03BA1C14
    internal UnityEngine.Vector4 get_AsVector4();
    // 0x0600011A  slot 65535  RVA 0x03BA1C4C
    internal static Waypoint FromVector4(UnityEngine.Vector4 v);
    // 0x17000034
    public T AsVector4 { get; set; }
  }

namespace Cinemachine
{
  // token 0x0200002C
  public class CinemachineSmoothPath : Cinemachine.CinemachinePathBase
  {
    // 0x040000D6
    bool m_Looped;
    // 0x040000D7
    Waypoint[] m_Waypoints;
    // 0x040000D8
    Waypoint[] m_ControlPoints1;
    // 0x040000D9
    Waypoint[] m_ControlPoints2;
    // 0x040000DA
    bool m_IsLoopedCache;
    // 0x0600010B  slot 4  RVA 0x041FFC08
    public virtual float get_MinPos();
    // 0x0600010C  slot 5  RVA 0x041FFC10
    public virtual float get_MaxPos();
    // 0x0600010D  slot 6  RVA 0x041FFC50
    public virtual bool get_Looped();
    // 0x0600010E  slot 13  RVA 0x041FFC58
    public virtual int get_DistanceCacheSampleStepsPerSegment();
    // 0x0600010F  slot 65535  RVA 0x041FFC60
    private void OnValidate();
    // 0x06000110  slot 65535  RVA 0x041FFC70
    private void Reset();
    // 0x06000111  slot 14  RVA 0x041FFD40
    public virtual void InvalidateDistanceCache();
    // 0x06000112  slot 65535  RVA 0x041FFD50
    private void UpdateControlPoints();
    // 0x06000113  slot 65535  RVA 0x04200000
    private float GetBoundingIndices(float pos, int indexA, int indexB);
    // 0x06000114  slot 8  RVA 0x042000E4
    public virtual UnityEngine.Vector3 EvaluatePosition(float pos);
    // 0x06000115  slot 9  RVA 0x04200254
    public virtual UnityEngine.Vector3 EvaluateTangent(float pos);
    // 0x06000116  slot 10  RVA 0x04200430
    public virtual UnityEngine.Quaternion EvaluateOrientation(float pos);
    // 0x06000117  slot 65535  RVA 0x04200674
    private UnityEngine.Quaternion RollAroundForward(float angle);
    // 0x06000118  slot 65535  RVA 0x042006E4
    public void .ctor();
    // 0x17000030
    public T MinPos { get; set; }
    // 0x17000031
    public T MaxPos { get; set; }
    // 0x17000032
    public T Looped { get; set; }
    // 0x17000033
    public T DistanceCacheSampleStepsPerSegment { get; set; }
  }
}

  // token 0x0200002F
  public sealed struct Instruction
  {
    // 0x040000F3
    int m_FullHash;
    // 0x040000F4
    Cinemachine.CinemachineVirtualCameraBase m_VirtualCamera;
    // 0x040000F5
    float m_ActivateAfter;
    // 0x040000F6
    float m_MinDuration;
  }

  // token 0x02000030
  internal sealed struct ParentHash
  {
    // 0x040000F7
    int m_Hash;
    // 0x040000F8
    int m_ParentHash;
  }

  // token 0x02000031
  private sealed struct HashPair
  {
    // 0x040000F9
    int parentHash;
    // 0x040000FA
    int hash;
  }

namespace Cinemachine
{
  // token 0x0200002E
  public class CinemachineStateDrivenCamera : Cinemachine.CinemachineVirtualCameraBase
  {
    // 0x040000DD
    UnityEngine.Transform m_LookAt;
    // 0x040000DE
    UnityEngine.Transform m_Follow;
    // 0x040000DF
    UnityEngine.Animator m_AnimatedTarget;
    // 0x040000E0
    int m_LayerIndex;
    // 0x040000E1
    bool m_ShowDebugText;
    // 0x040000E2
    Cinemachine.CinemachineVirtualCameraBase[] m_ChildCameras;
    // 0x040000E3
    Instruction[] m_Instructions;
    // 0x040000E4
    Cinemachine.CinemachineBlendDefinition m_DefaultBlend;
    // 0x040000E5
    Cinemachine.CinemachineBlenderSettings m_CustomBlends;
    // 0x040000E6
    ParentHash[] m_ParentHash;
    // 0x040000E7
    Cinemachine.ICinemachineCamera <LiveChild>k__BackingField;
    // 0x040000E8
    Cinemachine.ICinemachineCamera <TransitioningFrom>k__BackingField;
    // 0x040000E9
    Cinemachine.CameraState m_State;
    // 0x040000EA
    System.Collections.Generic.Dictionary<UnityEngine.AnimationClip, System.Collections.Generic.List<HashPair>> mHashCache;
    // 0x040000EB
    float mActivationTime;
    // 0x040000EC
    Instruction mActiveInstruction;
    // 0x040000ED
    float mPendingActivationTime;
    // 0x040000EE
    Instruction mPendingInstruction;
    // 0x040000EF
    Cinemachine.CinemachineBlend mActiveBlend;
    // 0x040000F0
    System.Collections.Generic.Dictionary<int, int> mInstructionDictionary;
    // 0x040000F1
    System.Collections.Generic.Dictionary<int, int> mStateParentLookup;
    // 0x040000F2
    System.Collections.Generic.List<UnityEngine.AnimatorClipInfo> m_clipInfoList;
    // 0x0600011B  slot 18  RVA 0x0420073C
    public virtual string get_Description();
    // 0x0600011C  slot 65535  RVA 0x042008A0
    public void set_LiveChild(Cinemachine.ICinemachineCamera value);
    // 0x0600011D  slot 65535  RVA 0x042008A8
    public Cinemachine.ICinemachineCamera get_LiveChild();
    // 0x0600011E  slot 21  RVA 0x042008B0
    public virtual bool IsLiveChild(Cinemachine.ICinemachineCamera vcam, bool dominantChildOnly);
    // 0x0600011F  slot 20  RVA 0x042008D8
    public virtual Cinemachine.CameraState get_State();
    // 0x06000120  slot 22  RVA 0x042008E8
    public virtual UnityEngine.Transform get_LookAt();
    // 0x06000121  slot 23  RVA 0x042008F4
    public virtual void set_LookAt(UnityEngine.Transform value);
    // 0x06000122  slot 24  RVA 0x042008FC
    public virtual UnityEngine.Transform get_Follow();
    // 0x06000123  slot 25  RVA 0x04200908
    public virtual void set_Follow(UnityEngine.Transform value);
    // 0x06000124  slot 37  RVA 0x04200910
    public virtual void OnTargetObjectWarped(UnityEngine.Transform target, UnityEngine.Vector3 positionDelta);
    // 0x06000125  slot 38  RVA 0x04200BD0
    public virtual void ForceCameraPosition(UnityEngine.Vector3 pos, UnityEngine.Quaternion rot);
    // 0x06000126  slot 29  RVA 0x04200CD0
    public virtual void OnTransitionFromCamera(Cinemachine.ICinemachineCamera fromCam, UnityEngine.Vector3 worldUp, float deltaTime);
    // 0x06000127  slot 65535  RVA 0x04200D5C
    private Cinemachine.ICinemachineCamera get_TransitioningFrom();
    // 0x06000128  slot 65535  RVA 0x04200D64
    private void set_TransitioningFrom(Cinemachine.ICinemachineCamera value);
    // 0x06000129  slot 28  RVA 0x04200D6C
    public virtual void InternalUpdateCameraState(UnityEngine.Vector3 worldUp, float deltaTime);
    // 0x0600012A  slot 34  RVA 0x04201944
    protected virtual void OnEnable();
    // 0x0600012B  slot 35  RVA 0x04201A94
    protected virtual void OnDisable();
    // 0x0600012C  slot 65535  RVA 0x04201B78
    public void OnTransformChildrenChanged();
    // 0x0600012D  slot 65535  RVA 0x04201B84
    private void OnGuiHandler();
    // 0x0600012E  slot 65535  RVA 0x04201D14
    public Cinemachine.CinemachineVirtualCameraBase[] get_ChildCameras();
    // 0x0600012F  slot 65535  RVA 0x04201D38
    public bool get_IsBlending();
    // 0x06000130  slot 65535  RVA 0x04201D48
    public static int CreateFakeHash(int parentHash, UnityEngine.AnimationClip clip);
    // 0x06000131  slot 65535  RVA 0x04201DD8
    private int LookupFakeHash(int parentHash, UnityEngine.AnimationClip clip);
    // 0x06000132  slot 65535  RVA 0x04201A88
    private void InvalidateListOfChildren();
    // 0x06000133  slot 65535  RVA 0x042009DC
    private void UpdateListOfChildren();
    // 0x06000134  slot 65535  RVA 0x0420201C
    internal void ValidateInstructions();
    // 0x06000135  slot 65535  RVA 0x042011EC
    private Cinemachine.CinemachineVirtualCameraBase ChooseCurrentCamera();
    // 0x06000136  slot 65535  RVA 0x042022AC
    private int GetClipHash(int hash, System.Collections.Generic.List<UnityEngine.AnimatorClipInfo> clips);
    // 0x06000137  slot 65535  RVA 0x042016D4
    private Cinemachine.CinemachineBlendDefinition LookupBlend(Cinemachine.ICinemachineCamera fromKey, Cinemachine.ICinemachineCamera toKey);
    // 0x06000138  slot 65535  RVA 0x04202458
    public void .ctor();
    // 0x17000035
    public T Description { get; set; }
    // 0x17000036
    public T LiveChild { get; set; }
    // 0x17000037
    public T State { get; set; }
    // 0x17000038
    public T LookAt { get; set; }
    // 0x17000039
    public T Follow { get; set; }
    // 0x1700003A
    public TProcessor TransitioningFrom { get; set; }
    // 0x1700003B
    public FieldType ChildCameras { get; set; }
    // 0x1700003C
    public FieldType IsBlending { get; set; }
  }
}

  // token 0x02000033
  public sealed enum FillStrategy
  {
    // 0x04000107
    int value__;
    // 0x04000108
    FillStrategy BestFit;
    // 0x04000109
    FillStrategy CropImageToFit;
    // 0x0400010A
    FillStrategy StretchToFit;
  }

  // token 0x02000034
  private class CanvasInfo
  {
    // 0x0400010B
    UnityEngine.GameObject mCanvas;
    // 0x0400010C
    Cinemachine.CinemachineBrain mCanvasParent;
    // 0x0400010D
    UnityEngine.RectTransform mViewport;
    // 0x0400010E
    UnityEngine.UI.RawImage mRawImage;
    // 0x06000144  slot 65535  RVA 0x03B8F544
    public void .ctor();
  }

namespace Cinemachine
{
  // token 0x02000032
  public class CinemachineStoryboard : Cinemachine.CinemachineExtension
  {
    // 0x040000FB
    bool s_StoryboardGlobalMute;
    // 0x040000FC
    bool m_ShowImage;
    // 0x040000FD
    UnityEngine.Texture m_Image;
    // 0x040000FE
    FillStrategy m_Aspect;
    // 0x040000FF
    float m_Alpha;
    // 0x04000100
    UnityEngine.Vector2 m_Center;
    // 0x04000101
    UnityEngine.Vector3 m_Rotation;
    // 0x04000102
    UnityEngine.Vector2 m_Scale;
    // 0x04000103
    bool m_SyncScale;
    // 0x04000104
    bool m_MuteCamera;
    // 0x04000105
    float m_SplitView;
    // 0x04000106
    System.Collections.Generic.List<CanvasInfo> mCanvasInfo;
    // 0x06000139  slot 9  RVA 0x03B8EA38
    protected virtual void PostPipelineStageCallback(Cinemachine.CinemachineVirtualCameraBase vcam, Stage stage, Cinemachine.CameraState state, float deltaTime);
    // 0x0600013A  slot 7  RVA 0x03B8EB20
    protected virtual void ConnectToVcam(bool connect);
    // 0x0600013B  slot 65535  RVA 0x03B8EEF4
    private string get_CanvasName();
    // 0x0600013C  slot 65535  RVA 0x03B8EF84
    private void CameraUpdatedCallback(Cinemachine.CinemachineBrain brain);
    // 0x0600013D  slot 65535  RVA 0x03B8F180
    private CanvasInfo LocateMyCanvas(Cinemachine.CinemachineBrain parent, bool createIfNotFound);
    // 0x0600013E  slot 65535  RVA 0x03B8F54C
    private void CreateCanvas(CanvasInfo ci);
    // 0x0600013F  slot 65535  RVA 0x03B8ECBC
    private void DestroyCanvas();
    // 0x06000140  slot 65535  RVA 0x03B8F9DC
    private void PlaceImage(CanvasInfo ci, float alpha);
    // 0x06000141  slot 65535  RVA 0x03B8FF2C
    private static void StaticBlendingHandler(Cinemachine.CinemachineBrain brain);
    // 0x06000142  slot 65535  RVA 0x03B90134
    private static void InitializeModule();
    // 0x06000143  slot 65535  RVA 0x03B90278
    public void .ctor();
    // 0x1700003D
    public T CanvasName { get; set; }
  }
}

namespace Cinemachine
{
  // token 0x02000035
  public interface ICinemachineTargetGroup
  {
    // 0x06000145  slot 0  no body
    public virtual UnityEngine.BoundingSphere get_Sphere();
    // 0x06000146  slot 1  no body
    public virtual UnityEngine.Bounds GetViewSpaceBoundingBox(UnityEngine.Matrix4x4 observer);
    // 0x06000147  slot 2  no body
    public virtual void GetViewSpaceAngularBounds(UnityEngine.Matrix4x4 observer, UnityEngine.Vector2 minAngles, UnityEngine.Vector2 maxAngles, UnityEngine.Vector2 zRange);
    // 0x1700003E
    public T Sphere { get; set; }
  }
}

  // token 0x02000037
  public sealed struct Target
  {
    // 0x04000116
    UnityEngine.Transform target;
    // 0x04000117
    float weight;
    // 0x04000118
    float radius;
  }

  // token 0x02000038
  public sealed enum PositionMode
  {
    // 0x04000119
    int value__;
    // 0x0400011A
    PositionMode GroupCenter;
    // 0x0400011B
    PositionMode GroupAverage;
  }

  // token 0x02000039
  public sealed enum RotationMode
  {
    // 0x0400011C
    int value__;
    // 0x0400011D
    RotationMode Manual;
    // 0x0400011E
    RotationMode GroupAverage;
  }

  // token 0x0200003A
  public sealed enum UpdateMethod
  {
    // 0x0400011F
    int value__;
    // 0x04000120
    UpdateMethod Update;
    // 0x04000121
    UpdateMethod FixedUpdate;
    // 0x04000122
    UpdateMethod LateUpdate;
  }

namespace Cinemachine
{
  // token 0x02000036
  public class CinemachineTargetGroup : UnityEngine.MonoBehaviour
  {
    // 0x0400010F
    PositionMode m_PositionMode;
    // 0x04000110
    RotationMode m_RotationMode;
    // 0x04000111
    UpdateMethod m_UpdateMethod;
    // 0x04000112
    Target[] m_Targets;
    // 0x04000113
    UnityEngine.Bounds <BoundingBox>k__BackingField;
    // 0x04000114
    float mMaxWeight;
    // 0x04000115
    UnityEngine.Vector3 mAveragePos;
    // 0x06000148  slot 7  RVA 0x03B9032C
    public virtual sealed UnityEngine.Transform get_Transform();
    // 0x06000149  slot 8  RVA 0x03B90334
    public virtual sealed UnityEngine.Bounds get_BoundingBox();
    // 0x0600014A  slot 65535  RVA 0x03B90348
    private void set_BoundingBox(UnityEngine.Bounds value);
    // 0x0600014B  slot 4  RVA 0x03B9035C
    public virtual sealed UnityEngine.BoundingSphere get_Sphere();
    // 0x0600014C  slot 9  RVA 0x03B90430
    public virtual sealed bool get_IsEmpty();
    // 0x0600014D  slot 65535  RVA 0x03B90538
    public void AddMember(UnityEngine.Transform t, float weight, float radius);
    // 0x0600014E  slot 65535  RVA 0x03B90654
    public void RemoveMember(UnityEngine.Transform t);
    // 0x0600014F  slot 65535  RVA 0x03B90730
    public int FindMember(UnityEngine.Transform t);
    // 0x06000150  slot 65535  RVA 0x03B9080C
    public UnityEngine.BoundingSphere GetWeightedBoundsForMember(int index);
    // 0x06000151  slot 5  RVA 0x03B909D0
    public virtual sealed UnityEngine.Bounds GetViewSpaceBoundingBox(UnityEngine.Matrix4x4 observer);
    // 0x06000152  slot 65535  RVA 0x03B90870
    private static UnityEngine.BoundingSphere WeightedMemberBounds(Target t, UnityEngine.Vector3 avgPos, float maxWeight);
    // 0x06000153  slot 65535  RVA 0x03B90EC0
    public void DoUpdate();
    // 0x06000154  slot 65535  RVA 0x03B90FC8
    private UnityEngine.Vector3 CalculateAveragePosition(float maxWeight);
    // 0x06000155  slot 65535  RVA 0x03B91364
    private UnityEngine.Quaternion CalculateAverageOrientation();
    // 0x06000156  slot 65535  RVA 0x03B9117C
    private UnityEngine.Bounds CalculateBoundingBox(UnityEngine.Vector3 avgPos, float maxWeight);
    // 0x06000157  slot 65535  RVA 0x03B9187C
    private void OnValidate();
    // 0x06000158  slot 65535  RVA 0x03B91948
    private void FixedUpdate();
    // 0x06000159  slot 65535  RVA 0x03B9195C
    private void Update();
    // 0x0600015A  slot 65535  RVA 0x03B9199C
    private void LateUpdate();
    // 0x0600015B  slot 6  RVA 0x03B919B0
    public virtual sealed void GetViewSpaceAngularBounds(UnityEngine.Matrix4x4 observer, UnityEngine.Vector2 minAngles, UnityEngine.Vector2 maxAngles, UnityEngine.Vector2 zRange);
    // 0x0600015C  slot 65535  RVA 0x03B91CD8
    public void .ctor();
    // 0x1700003F
    public T Transform { get; set; }
    // 0x17000040
    public T BoundingBox { get; set; }
    // 0x17000041
    public T Sphere { get; set; }
    // 0x17000042
    public T IsEmpty { get; set; }
  }
}

  // token 0x0200003C
  public sealed class CreatePipelineDelegate : System.MulticastDelegate
  {
    // 0x0600017C  slot 65535  RVA 0x03BA1D98
    public void .ctor(object object, System.IntPtr method);
    // 0x0600017D  slot 13  RVA 0x03B9782C
    public virtual UnityEngine.Transform Invoke(Cinemachine.CinemachineVirtualCamera vcam, string name, Cinemachine.CinemachineComponentBase[] copyFrom);
    // 0x0600017E  slot 14  RVA 0x03BA1DF8
    public virtual System.IAsyncResult BeginInvoke(Cinemachine.CinemachineVirtualCamera vcam, string name, Cinemachine.CinemachineComponentBase[] copyFrom, System.AsyncCallback callback, object object);
    // 0x0600017F  slot 15  RVA 0x03BA1E28
    public virtual UnityEngine.Transform EndInvoke(System.IAsyncResult result);
  }

  // token 0x0200003D
  public sealed class DestroyPipelineDelegate : System.MulticastDelegate
  {
    // 0x06000180  slot 65535  RVA 0x03BA1E34
    public void .ctor(object object, System.IntPtr method);
    // 0x06000181  slot 13  RVA 0x03B972FC
    public virtual void Invoke(UnityEngine.GameObject pipeline);
    // 0x06000182  slot 14  RVA 0x03BA1E94
    public virtual System.IAsyncResult BeginInvoke(UnityEngine.GameObject pipeline, System.AsyncCallback callback, object object);
    // 0x06000183  slot 15  RVA 0x03BA1EB8
    public virtual void EndInvoke(System.IAsyncResult result);
  }

  // token 0x0200003E
  private sealed class <>c
  {
    // 0x04000131
    <>c <>9;
    // 0x04000132
    System.Comparison<Cinemachine.CinemachineComponentBase> <>9__41_0;
    // 0x06000184  slot 65535  RVA 0x03BA1CE0
    private static void .cctor();
    // 0x06000185  slot 65535  RVA 0x03BA1D40
    public void .ctor();
    // 0x06000186  slot 65535  RVA 0x03BA1D48
    internal int <UpdateComponentPipeline>b__41_0(Cinemachine.CinemachineComponentBase c1, Cinemachine.CinemachineComponentBase c2);
  }

namespace Cinemachine
{
  // token 0x0200003B
  public class CinemachineVirtualCamera : Cinemachine.CinemachineVirtualCameraBase
  {
    // 0x04000123
    UnityEngine.Transform m_LookAt;
    // 0x04000124
    UnityEngine.Transform m_Follow;
    // 0x04000125
    Cinemachine.LensSettings m_Lens;
    // 0x04000126
    TransitionParams m_Transitions;
    // 0x04000127
    BlendHint m_LegacyBlendHint;
    // 0x04000128
    string PipelineName;
    // 0x04000129
    CreatePipelineDelegate CreatePipelineOverride;
    // 0x0400012A
    DestroyPipelineDelegate DestroyPipelineOverride;
    // 0x0400012B
    bool <UserIsDragging>k__BackingField;
    // 0x0400012C
    Cinemachine.CameraState m_State;
    // 0x0400012D
    Cinemachine.CinemachineComponentBase[] m_ComponentPipeline;
    // 0x0400012E
    UnityEngine.Transform m_ComponentOwner;
    // 0x0400012F
    UnityEngine.Transform mCachedLookAtTarget;
    // 0x04000130
    Cinemachine.CinemachineVirtualCameraBase mCachedLookAtTargetVcam;
    // 0x0600015D  slot 20  RVA 0x03B94F28
    public virtual Cinemachine.CameraState get_State();
    // 0x0600015E  slot 22  RVA 0x03B94F38
    public virtual UnityEngine.Transform get_LookAt();
    // 0x0600015F  slot 23  RVA 0x03B95064
    public virtual void set_LookAt(UnityEngine.Transform value);
    // 0x06000160  slot 24  RVA 0x03B9506C
    public virtual UnityEngine.Transform get_Follow();
    // 0x06000161  slot 25  RVA 0x03B95198
    public virtual void set_Follow(UnityEngine.Transform value);
    // 0x06000162  slot 15  RVA 0x03B951A0
    public virtual float GetMaxDampTime();
    // 0x06000163  slot 28  RVA 0x03B95A08
    public virtual void InternalUpdateCameraState(UnityEngine.Vector3 worldUp, float deltaTime);
    // 0x06000164  slot 34  RVA 0x03B960AC
    protected virtual void OnEnable();
    // 0x06000165  slot 30  RVA 0x03B9685C
    protected virtual void OnDestroy();
    // 0x06000166  slot 33  RVA 0x03B96C2C
    protected virtual void OnValidate();
    // 0x06000167  slot 65535  RVA 0x03B96D68
    private void OnTransformChildrenChanged();
    // 0x06000168  slot 65535  RVA 0x03B96D70
    private void Reset();
    // 0x06000169  slot 65535  RVA 0x03B96D74
    private void DestroyPipeline();
    // 0x0600016A  slot 65535  RVA 0x03B97674
    private UnityEngine.Transform CreatePipeline(Cinemachine.CinemachineVirtualCamera copyFrom);
    // 0x0600016B  slot 65535  RVA 0x03B9673C
    public void InvalidateComponentPipeline();
    // 0x0600016C  slot 65535  RVA 0x03B97BEC
    public UnityEngine.Transform GetComponentOwner();
    // 0x0600016D  slot 65535  RVA 0x03B97808
    public Cinemachine.CinemachineComponentBase[] GetComponentPipeline();
    // 0x0600016E  slot 65535  RVA 0x03B967BC
    public Cinemachine.CinemachineComponentBase GetCinemachineComponent(Stage stage);
    // 0x0600016F  slot 65535  no body
    public T GetCinemachineComponent();
    // 0x06000170  slot 65535  no body
    public T AddCinemachineComponent();
    // 0x06000171  slot 65535  no body
    public void DestroyCinemachineComponent();
    // 0x06000172  slot 65535  RVA 0x03B97C10
    public bool get_UserIsDragging();
    // 0x06000173  slot 65535  RVA 0x03B97C18
    public void set_UserIsDragging(bool value);
    // 0x06000174  slot 65535  RVA 0x03B95310
    private void UpdateComponentPipeline();
    // 0x06000175  slot 65535  RVA 0x03B97C24
    internal static void SetFlagsForHiddenChild(UnityEngine.GameObject child);
    // 0x06000176  slot 65535  RVA 0x03B95C04
    private Cinemachine.CameraState CalculateNewState(UnityEngine.Vector3 worldUp, float deltaTime);
    // 0x06000177  slot 37  RVA 0x03B980C4
    public virtual void OnTargetObjectWarped(UnityEngine.Transform target, UnityEngine.Vector3 positionDelta);
    // 0x06000178  slot 38  RVA 0x03B98324
    public virtual void ForceCameraPosition(UnityEngine.Vector3 pos, UnityEngine.Quaternion rot);
    // 0x06000179  slot 65535  RVA 0x03B9858C
    internal void SetStateRawPosition(UnityEngine.Vector3 pos);
    // 0x0600017A  slot 29  RVA 0x03B9859C
    public virtual void OnTransitionFromCamera(Cinemachine.ICinemachineCamera fromCam, UnityEngine.Vector3 worldUp, float deltaTime);
    // 0x0600017B  slot 65535  RVA 0x03B98AB4
    public void .ctor();
    // 0x17000043
    public T State { get; set; }
    // 0x17000044
    public T LookAt { get; set; }
    // 0x17000045
    public T Follow { get; set; }
    // 0x17000046
    public ReturnType UserIsDragging { get; set; }
  }
}

namespace Cinemachine
{
  // token 0x0200003F
  public class Cinemachine3rdPersonFollow : Cinemachine.CinemachineComponentBase
  {
    // 0x04000133
    UnityEngine.Vector3 Damping;
    // 0x04000134
    UnityEngine.Vector3 ShoulderOffset;
    // 0x04000135
    float VerticalArmLength;
    // 0x04000136
    float CameraSide;
    // 0x04000137
    float CameraDistance;
    // 0x04000138
    UnityEngine.LayerMask CameraCollisionFilter;
    // 0x04000139
    string IgnoreTag;
    // 0x0400013A
    float CameraRadius;
    // 0x0400013B
    UnityEngine.Vector3 m_PreviousFollowTargetPosition;
    // 0x0400013C
    UnityEngine.Vector3 m_DampingCorrection;
    // 0x06000187  slot 65535  RVA 0x04187918
    private void OnValidate();
    // 0x06000188  slot 65535  RVA 0x041879A0
    private void Reset();
    // 0x06000189  slot 65535  RVA 0x041879F4
    private void OnDestroy();
    // 0x0600018A  slot 4  RVA 0x04187A50
    public virtual bool get_IsValid();
    // 0x0600018B  slot 6  RVA 0x04187B90
    public virtual Stage get_Stage();
    // 0x0600018C  slot 12  RVA 0x04187B98
    public virtual float GetMaxDampTime();
    // 0x0600018D  slot 8  RVA 0x04187BCC
    public virtual void MutateCameraState(Cinemachine.CameraState curState, float deltaTime);
    // 0x0600018E  slot 65535  RVA 0x04187DAC
    private void PositionCamera(Cinemachine.CameraState curState, float deltaTime);
    // 0x0600018F  slot 65535  RVA 0x04188728
    public void GetRigPositions(UnityEngine.Vector3 root, UnityEngine.Vector3 shoulder, UnityEngine.Vector3 hand);
    // 0x06000190  slot 65535  RVA 0x04188354
    private UnityEngine.Quaternion GetHeading(UnityEngine.Vector3 targetForward, UnityEngine.Vector3 up);
    // 0x06000191  slot 65535  RVA 0x041883D8
    private void GetRawRigPositions(UnityEngine.Vector3 root, UnityEngine.Quaternion targetRot, UnityEngine.Quaternion heading, UnityEngine.Vector3 shoulder, UnityEngine.Vector3 hand);
    // 0x06000192  slot 65535  RVA 0x0418852C
    private UnityEngine.Vector3 ResolveCollisions(UnityEngine.Vector3 root, UnityEngine.Vector3 tip, float cameraRadius);
    // 0x06000193  slot 65535  RVA 0x04188878
    public void .ctor();
    // 0x17000047
    public T IsValid { get; set; }
    // 0x17000048
    public T Stage { get; set; }
  }
}

namespace Cinemachine
{
  // token 0x02000040
  public class CinemachineBasicMultiChannelPerlin : Cinemachine.CinemachineComponentBase
  {
    // 0x0400013D
    Cinemachine.NoiseSettings m_NoiseProfile;
    // 0x0400013E
    UnityEngine.Vector3 m_PivotOffset;
    // 0x0400013F
    float m_AmplitudeGain;
    // 0x04000140
    float m_FrequencyGain;
    // 0x04000141
    bool mInitialized;
    // 0x04000142
    float mNoiseTime;
    // 0x04000143
    UnityEngine.Vector3 mNoiseOffsets;
    // 0x06000194  slot 4  RVA 0x041888DC
    public virtual bool get_IsValid();
    // 0x06000195  slot 6  RVA 0x04188968
    public virtual Stage get_Stage();
    // 0x06000196  slot 8  RVA 0x04188970
    public virtual void MutateCameraState(Cinemachine.CameraState curState, float deltaTime);
    // 0x06000197  slot 65535  RVA 0x04188DF8
    public void ReSeed();
    // 0x06000198  slot 65535  RVA 0x04188D28
    private void Initialize();
    // 0x06000199  slot 65535  RVA 0x04188F10
    public void .ctor();
    // 0x17000049
    public T IsValid { get; set; }
    // 0x1700004A
    public T Stage { get; set; }
  }
}

  // token 0x02000042
  private sealed struct FovCache
  {
    // 0x0400015A
    UnityEngine.Rect mFovSoftGuideRect;
    // 0x0400015B
    UnityEngine.Rect mFovHardGuideRect;
    // 0x0400015C
    float mFovH;
    // 0x0400015D
    float mFov;
    // 0x0400015E
    float mOrthoSizeOverDistance;
    // 0x0400015F
    float mAspect;
    // 0x04000160
    UnityEngine.Rect mSoftGuideRect;
    // 0x04000161
    UnityEngine.Rect mHardGuideRect;
    // 0x060001AB  slot 65535  RVA 0x03B9EE2C
    public void UpdateCache(Cinemachine.LensSettings lens, UnityEngine.Rect softGuide, UnityEngine.Rect hardGuide, float targetDistance);
    // 0x060001AC  slot 65535  RVA 0x03B9F100
    private UnityEngine.Rect ScreenToFOV(UnityEngine.Rect rScreen, float fov, float fovH, float aspect);
  }

namespace Cinemachine
{
  // token 0x02000041
  public class CinemachineComposer : Cinemachine.CinemachineComponentBase
  {
    // 0x04000144
    UnityEngine.Vector3 m_TrackedObjectOffset;
    // 0x04000145
    float m_LookaheadTime;
    // 0x04000146
    float m_LookaheadSmoothing;
    // 0x04000147
    bool m_LookaheadIgnoreY;
    // 0x04000148
    float m_HorizontalDamping;
    // 0x04000149
    float m_VerticalDamping;
    // 0x0400014A
    float m_ScreenX;
    // 0x0400014B
    float m_ScreenY;
    // 0x0400014C
    float m_DeadZoneWidth;
    // 0x0400014D
    float m_DeadZoneHeight;
    // 0x0400014E
    float m_SoftZoneWidth;
    // 0x0400014F
    float m_SoftZoneHeight;
    // 0x04000150
    float m_BiasX;
    // 0x04000151
    float m_BiasY;
    // 0x04000152
    bool m_CenterOnActivate;
    // 0x04000153
    UnityEngine.Vector3 <TrackedPoint>k__BackingField;
    // 0x04000154
    UnityEngine.Vector3 m_CameraPosPrevFrame;
    // 0x04000155
    UnityEngine.Vector3 m_LookAtPrevFrame;
    // 0x04000156
    UnityEngine.Vector2 m_ScreenOffsetPrevFrame;
    // 0x04000157
    UnityEngine.Quaternion m_CameraOrientationPrevFrame;
    // 0x04000158
    Cinemachine.Utility.PositionPredictor m_Predictor;
    // 0x04000159
    FovCache mCache;
    // 0x0600019A  slot 4  RVA 0x04194780
    public virtual bool get_IsValid();
    // 0x0600019B  slot 6  RVA 0x04194818
    public virtual Stage get_Stage();
    // 0x0600019C  slot 65535  RVA 0x04194820
    public UnityEngine.Vector3 get_TrackedPoint();
    // 0x0600019D  slot 65535  RVA 0x0419482C
    private void set_TrackedPoint(UnityEngine.Vector3 value);
    // 0x0600019E  slot 13  RVA 0x04194838
    protected virtual UnityEngine.Vector3 GetLookAtPointAndSetTrackedPoint(UnityEngine.Vector3 lookAt, UnityEngine.Vector3 up, float deltaTime);
    // 0x0600019F  slot 10  RVA 0x041949E8
    public virtual void OnTargetObjectWarped(UnityEngine.Transform target, UnityEngine.Vector3 positionDelta);
    // 0x060001A0  slot 11  RVA 0x04194AE8
    public virtual void ForceCameraPosition(UnityEngine.Vector3 pos, UnityEngine.Quaternion rot);
    // 0x060001A1  slot 12  RVA 0x04194AFC
    public virtual float GetMaxDampTime();
    // 0x060001A2  slot 5  RVA 0x04194B08
    public virtual void PrePipelineMutateCameraState(Cinemachine.CameraState curState, float deltaTime);
    // 0x060001A3  slot 8  RVA 0x04194B94
    public virtual void MutateCameraState(Cinemachine.CameraState curState, float deltaTime);
    // 0x060001A4  slot 65535  RVA 0x041951BC
    internal UnityEngine.Rect get_SoftGuideRect();
    // 0x060001A5  slot 65535  RVA 0x041954B0
    internal void set_SoftGuideRect(UnityEngine.Rect value);
    // 0x060001A6  slot 65535  RVA 0x04195208
    internal UnityEngine.Rect get_HardGuideRect();
    // 0x060001A7  slot 65535  RVA 0x041955C4
    internal void set_HardGuideRect(UnityEngine.Rect value);
    // 0x060001A8  slot 65535  RVA 0x04195294
    private void RotateToScreenBounds(Cinemachine.CameraState state, UnityEngine.Rect screenRect, UnityEngine.Vector3 trackedPoint, UnityEngine.Quaternion rigOrientation, float fov, float fovH, float deltaTime);
    // 0x060001A9  slot 65535  RVA 0x04195730
    private bool ClampVerticalBounds(UnityEngine.Rect r, UnityEngine.Vector3 dir, UnityEngine.Vector3 up, float fov);
    // 0x060001AA  slot 65535  RVA 0x04195868
    public void .ctor();
    // 0x1700004B
    public T IsValid { get; set; }
    // 0x1700004C
    public T Stage { get; set; }
    // 0x1700004D
    public T TrackedPoint { get; set; }
    // 0x1700004E
    public T SoftGuideRect { get; set; }
    // 0x1700004F
    public TProcessor HardGuideRect { get; set; }
  }
}

  // token 0x02000044
  public sealed enum FramingMode
  {
    // 0x0400018B
    int value__;
    // 0x0400018C
    FramingMode Horizontal;
    // 0x0400018D
    FramingMode Vertical;
    // 0x0400018E
    FramingMode HorizontalAndVertical;
    // 0x0400018F
    FramingMode None;
  }

  // token 0x02000045
  public sealed enum AdjustmentMode
  {
    // 0x04000190
    int value__;
    // 0x04000191
    AdjustmentMode ZoomOnly;
    // 0x04000192
    AdjustmentMode DollyOnly;
    // 0x04000193
    AdjustmentMode DollyThenZoom;
  }

namespace Cinemachine
{
  // token 0x02000043
  public class CinemachineFramingTransposer : Cinemachine.CinemachineComponentBase
  {
    // 0x04000162
    UnityEngine.Vector3 m_TrackedObjectOffset;
    // 0x04000163
    float m_LookaheadTime;
    // 0x04000164
    float m_LookaheadSmoothing;
    // 0x04000165
    bool m_LookaheadIgnoreY;
    // 0x04000166
    float m_XDamping;
    // 0x04000167
    float m_YDamping;
    // 0x04000168
    float m_ZDamping;
    // 0x04000169
    bool m_TargetMovementOnly;
    // 0x0400016A
    float m_ScreenX;
    // 0x0400016B
    float m_ScreenY;
    // 0x0400016C
    float m_CameraDistance;
    // 0x0400016D
    float m_DeadZoneWidth;
    // 0x0400016E
    float m_DeadZoneHeight;
    // 0x0400016F
    float m_DeadZoneDepth;
    // 0x04000170
    bool m_UnlimitedSoftZone;
    // 0x04000171
    float m_SoftZoneWidth;
    // 0x04000172
    float m_SoftZoneHeight;
    // 0x04000173
    float m_BiasX;
    // 0x04000174
    float m_BiasY;
    // 0x04000175
    bool m_CenterOnActivate;
    // 0x04000176
    FramingMode m_GroupFramingMode;
    // 0x04000177
    AdjustmentMode m_AdjustmentMode;
    // 0x04000178
    float m_GroupFramingSize;
    // 0x04000179
    float m_MaxDollyIn;
    // 0x0400017A
    float m_MaxDollyOut;
    // 0x0400017B
    float m_MinimumDistance;
    // 0x0400017C
    float m_MaximumDistance;
    // 0x0400017D
    float m_MinimumFOV;
    // 0x0400017E
    float m_MaximumFOV;
    // 0x0400017F
    float m_MinimumOrthoSize;
    // 0x04000180
    float m_MaximumOrthoSize;
    // 0x04000181
    float kMinimumCameraDistance;
    // 0x04000182
    float kMinimumGroupSize;
    // 0x04000183
    UnityEngine.Vector3 m_PreviousCameraPosition;
    // 0x04000184
    Cinemachine.Utility.PositionPredictor m_Predictor;
    // 0x04000185
    UnityEngine.Vector3 <TrackedPoint>k__BackingField;
    // 0x04000186
    bool <InheritingPosition>k__BackingField;
    // 0x04000187
    float m_prevFOV;
    // 0x04000188
    UnityEngine.Quaternion m_prevRotation;
    // 0x04000189
    UnityEngine.Bounds <LastBounds>k__BackingField;
    // 0x0400018A
    UnityEngine.Matrix4x4 <LastBoundsMatrix>k__BackingField;
    // 0x060001AD  slot 65535  RVA 0x041F2420
    internal UnityEngine.Rect get_SoftGuideRect();
    // 0x060001AE  slot 65535  RVA 0x041F246C
    internal void set_SoftGuideRect(UnityEngine.Rect value);
    // 0x060001AF  slot 65535  RVA 0x041F2580
    internal UnityEngine.Rect get_HardGuideRect();
    // 0x060001B0  slot 65535  RVA 0x041F2610
    internal void set_HardGuideRect(UnityEngine.Rect value);
    // 0x060001B1  slot 65535  RVA 0x041F277C
    private void OnValidate();
    // 0x060001B2  slot 4  RVA 0x041F2894
    public virtual bool get_IsValid();
    // 0x060001B3  slot 6  RVA 0x041F2930
    public virtual Stage get_Stage();
    // 0x060001B4  slot 7  RVA 0x041F2938
    public virtual bool get_BodyAppliesAfterAim();
    // 0x060001B5  slot 65535  RVA 0x041F2940
    public UnityEngine.Vector3 get_TrackedPoint();
    // 0x060001B6  slot 65535  RVA 0x041F294C
    private void set_TrackedPoint(UnityEngine.Vector3 value);
    // 0x060001B7  slot 10  RVA 0x041F2958
    public virtual void OnTargetObjectWarped(UnityEngine.Transform target, UnityEngine.Vector3 positionDelta);
    // 0x060001B8  slot 11  RVA 0x041F2A68
    public virtual void ForceCameraPosition(UnityEngine.Vector3 pos, UnityEngine.Quaternion rot);
    // 0x060001B9  slot 12  RVA 0x041F2AB0
    public virtual float GetMaxDampTime();
    // 0x060001BA  slot 9  RVA 0x041F2AE4
    public virtual bool OnTransitionFromCamera(Cinemachine.ICinemachineCamera fromCam, UnityEngine.Vector3 worldUp, float deltaTime, TransitionParams transitionParams);
    // 0x060001BB  slot 65535  RVA 0x041F2BF8
    private bool get_InheritingPosition();
    // 0x060001BC  slot 65535  RVA 0x041F2C00
    private void set_InheritingPosition(bool value);
    // 0x060001BD  slot 65535  RVA 0x041F2C0C
    private UnityEngine.Rect ScreenToOrtho(UnityEngine.Rect rScreen, float orthoSize, float aspect);
    // 0x060001BE  slot 65535  RVA 0x041F2CE8
    private UnityEngine.Vector3 OrthoOffsetToScreenBounds(UnityEngine.Vector3 targetPos2D, UnityEngine.Rect screenRect);
    // 0x060001BF  slot 65535  RVA 0x041F2DE8
    public UnityEngine.Bounds get_LastBounds();
    // 0x060001C0  slot 65535  RVA 0x041F2E04
    private void set_LastBounds(UnityEngine.Bounds value);
    // 0x060001C1  slot 65535  RVA 0x041F2E20
    public UnityEngine.Matrix4x4 get_LastBoundsMatrix();
    // 0x060001C2  slot 65535  RVA 0x041F2E4C
    private void set_LastBoundsMatrix(UnityEngine.Matrix4x4 value);
    // 0x060001C3  slot 8  RVA 0x041F2E78
    public virtual void MutateCameraState(Cinemachine.CameraState curState, float deltaTime);
    // 0x060001C4  slot 65535  RVA 0x041F3D48
    private float GetTargetHeight(UnityEngine.Vector2 boundsSize);
    // 0x060001C5  slot 65535  RVA 0x041F397C
    private UnityEngine.Vector3 ComputeGroupBounds(Cinemachine.ICinemachineTargetGroup group, Cinemachine.CameraState curState);
    // 0x060001C6  slot 65535  RVA 0x041F3E50
    private static UnityEngine.Bounds GetScreenSpaceGroupBoundingBox(Cinemachine.ICinemachineTargetGroup group, UnityEngine.Vector3 pos, UnityEngine.Quaternion orientation);
    // 0x060001C7  slot 65535  RVA 0x041F4238
    public void .ctor();
    // 0x17000050
    public T SoftGuideRect { get; set; }
    // 0x17000051
    public T HardGuideRect { get; set; }
    // 0x17000052
    public T IsValid { get; set; }
    // 0x17000053
    public T Stage { get; set; }
    // 0x17000054
    public T BodyAppliesAfterAim { get; set; }
    // 0x17000055
    public T TrackedPoint { get; set; }
    // 0x17000056
    public FieldType InheritingPosition { get; set; }
    // 0x17000057
    public FieldType LastBounds { get; set; }
    // 0x17000058
    public FieldType LastBoundsMatrix { get; set; }
  }
}

  // token 0x02000047
  public sealed enum FramingMode
  {
    // 0x040001A4
    int value__;
    // 0x040001A5
    FramingMode Horizontal;
    // 0x040001A6
    FramingMode Vertical;
    // 0x040001A7
    FramingMode HorizontalAndVertical;
  }

  // token 0x02000048
  public sealed enum AdjustmentMode
  {
    // 0x040001A8
    int value__;
    // 0x040001A9
    AdjustmentMode ZoomOnly;
    // 0x040001AA
    AdjustmentMode DollyOnly;
    // 0x040001AB
    AdjustmentMode DollyThenZoom;
  }

namespace Cinemachine
{
  // token 0x02000046
  public class CinemachineGroupComposer : Cinemachine.CinemachineComposer
  {
    // 0x04000194
    float m_GroupFramingSize;
    // 0x04000195
    FramingMode m_FramingMode;
    // 0x04000196
    float m_FrameDamping;
    // 0x04000197
    AdjustmentMode m_AdjustmentMode;
    // 0x04000198
    float m_MaxDollyIn;
    // 0x04000199
    float m_MaxDollyOut;
    // 0x0400019A
    float m_MinimumDistance;
    // 0x0400019B
    float m_MaximumDistance;
    // 0x0400019C
    float m_MinimumFOV;
    // 0x0400019D
    float m_MaximumFOV;
    // 0x0400019E
    float m_MinimumOrthoSize;
    // 0x0400019F
    float m_MaximumOrthoSize;
    // 0x040001A0
    float m_prevFramingDistance;
    // 0x040001A1
    float m_prevFOV;
    // 0x040001A2
    UnityEngine.Bounds <LastBounds>k__BackingField;
    // 0x040001A3
    UnityEngine.Matrix4x4 <LastBoundsMatrix>k__BackingField;
    // 0x060001C8  slot 65535  RVA 0x041F819C
    private void OnValidate();
    // 0x060001C9  slot 65535  RVA 0x041F827C
    public UnityEngine.Bounds get_LastBounds();
    // 0x060001CA  slot 65535  RVA 0x041F8290
    private void set_LastBounds(UnityEngine.Bounds value);
    // 0x060001CB  slot 65535  RVA 0x041F82A4
    public UnityEngine.Matrix4x4 get_LastBoundsMatrix();
    // 0x060001CC  slot 65535  RVA 0x041F82D0
    private void set_LastBoundsMatrix(UnityEngine.Matrix4x4 value);
    // 0x060001CD  slot 12  RVA 0x041F82FC
    public virtual float GetMaxDampTime();
    // 0x060001CE  slot 8  RVA 0x041F8328
    public virtual void MutateCameraState(Cinemachine.CameraState curState, float deltaTime);
    // 0x060001CF  slot 65535  RVA 0x041F8F40
    private float GetTargetHeight(UnityEngine.Vector2 boundsSize);
    // 0x060001D0  slot 65535  RVA 0x041F8CD8
    private static UnityEngine.Bounds GetScreenSpaceGroupBoundingBox(Cinemachine.ICinemachineTargetGroup group, UnityEngine.Matrix4x4 observer, UnityEngine.Vector3 newFwd);
    // 0x060001D1  slot 65535  RVA 0x041F90A0
    public void .ctor();
    // 0x17000059
    public T LastBounds { get; set; }
    // 0x1700005A
    public T LastBoundsMatrix { get; set; }
  }
}

namespace Cinemachine
{
  // token 0x02000049
  public class CinemachineHardLockToTarget : Cinemachine.CinemachineComponentBase
  {
    // 0x040001AC
    float m_Damping;
    // 0x040001AD
    UnityEngine.Vector3 m_PreviousTargetPosition;
    // 0x060001D2  slot 4  RVA 0x041F90E0
    public virtual bool get_IsValid();
    // 0x060001D3  slot 6  RVA 0x041F917C
    public virtual Stage get_Stage();
    // 0x060001D4  slot 12  RVA 0x041F9184
    public virtual float GetMaxDampTime();
    // 0x060001D5  slot 8  RVA 0x041F918C
    public virtual void MutateCameraState(Cinemachine.CameraState curState, float deltaTime);
    // 0x060001D6  slot 65535  RVA 0x041F9260
    public void .ctor();
    // 0x1700005B
    public T IsValid { get; set; }
    // 0x1700005C
    public T Stage { get; set; }
  }
}

namespace Cinemachine
{
  // token 0x0200004A
  public class CinemachineHardLookAt : Cinemachine.CinemachineComponentBase
  {
    // 0x060001D7  slot 4  RVA 0x041F9268
    public virtual bool get_IsValid();
    // 0x060001D8  slot 6  RVA 0x041F9304
    public virtual Stage get_Stage();
    // 0x060001D9  slot 8  RVA 0x041F930C
    public virtual void MutateCameraState(Cinemachine.CameraState curState, float deltaTime);
    // 0x060001DA  slot 65535  RVA 0x041F9424
    public void .ctor();
    // 0x1700005D
    public T IsValid { get; set; }
    // 0x1700005E
    public T Stage { get; set; }
  }
}

  // token 0x0200004D
  public sealed enum HeadingDefinition
  {
    // 0x040001BF
    int value__;
    // 0x040001C0
    HeadingDefinition PositionDelta;
    // 0x040001C1
    HeadingDefinition Velocity;
    // 0x040001C2
    HeadingDefinition TargetForward;
    // 0x040001C3
    HeadingDefinition WorldForward;
  }

  // token 0x0200004C
  public sealed struct Heading
  {
    // 0x040001BC
    HeadingDefinition m_Definition;
    // 0x040001BD
    int m_VelocityFilterStrength;
    // 0x040001BE
    float m_Bias;
    // 0x060001ED  slot 65535  RVA 0x03BA1664
    public void .ctor(HeadingDefinition def, int filterStrength, float bias);
  }

  // token 0x0200004E
  internal sealed class UpdateHeadingDelegate : System.MulticastDelegate
  {
    // 0x060001EE  slot 65535  RVA 0x03BA1670
    public void .ctor(object object, System.IntPtr method);
    // 0x060001EF  slot 13  RVA 0x03BA16D0
    public virtual float Invoke(Cinemachine.CinemachineOrbitalTransposer orbital, float deltaTime, UnityEngine.Vector3 up);
    // 0x060001F0  slot 14  RVA 0x03BA1AD0
    public virtual System.IAsyncResult BeginInvoke(Cinemachine.CinemachineOrbitalTransposer orbital, float deltaTime, UnityEngine.Vector3 up, System.AsyncCallback callback, object object);
    // 0x060001F1  slot 15  RVA 0x03BA1B98
    public virtual float EndInvoke(System.IAsyncResult result);
  }

  // token 0x0200004F
  private sealed class <>c
  {
    // 0x040001C4
    <>c <>9;
    // 0x040001C5
    UpdateHeadingDelegate <>9__35_0;
    // 0x060001F2  slot 65535  RVA 0x03BA1518
    private static void .cctor();
    // 0x060001F3  slot 65535  RVA 0x03BA1578
    public void .ctor();
    // 0x060001F4  slot 65535  RVA 0x03BA1580
    internal float <.ctor>b__35_0(Cinemachine.CinemachineOrbitalTransposer orbital, float deltaTime, UnityEngine.Vector3 up);
  }

namespace Cinemachine
{
  // token 0x0200004B
  public class CinemachineOrbitalTransposer : Cinemachine.CinemachineTransposer
  {
    // 0x040001AE
    Heading m_Heading;
    // 0x040001AF
    Recentering m_RecenterToTargetHeading;
    // 0x040001B0
    Cinemachine.AxisState m_XAxis;
    // 0x040001B1
    float m_LegacyRadius;
    // 0x040001B2
    float m_LegacyHeightOffset;
    // 0x040001B3
    float m_LegacyHeadingBias;
    // 0x040001B4
    bool m_HeadingIsSlave;
    // 0x040001B5
    UpdateHeadingDelegate HeadingUpdater;
    // 0x040001B6
    UnityEngine.Vector3 mLastTargetPosition;
    // 0x040001B7
    Cinemachine.Utility.HeadingTracker mHeadingTracker;
    // 0x040001B8
    UnityEngine.Rigidbody mTargetRigidBody;
    // 0x040001B9
    UnityEngine.Transform <PreviousTarget>k__BackingField;
    // 0x040001BA
    UnityEngine.Vector3 mLastCameraPosition;
    // 0x040001BB
    float <LastHeading>k__BackingField;
    // 0x060001DB  slot 13  RVA 0x041FBE9C
    protected virtual void OnValidate();
    // 0x060001DC  slot 65535  RVA 0x041FBF74
    public float UpdateHeading(float deltaTime, UnityEngine.Vector3 up, Cinemachine.AxisState axis);
    // 0x060001DD  slot 65535  RVA 0x041F792C
    public float UpdateHeading(float deltaTime, UnityEngine.Vector3 up, Cinemachine.AxisState axis, Recentering recentering, bool isLive);
    // 0x060001DE  slot 65535  RVA 0x041FC30C
    private void OnEnable();
    // 0x060001DF  slot 65535  RVA 0x041FC344
    public void UpdateInputAxisProvider();
    // 0x060001E0  slot 65535  RVA 0x041FC430
    private UnityEngine.Transform get_PreviousTarget();
    // 0x060001E1  slot 65535  RVA 0x041FC438
    private void set_PreviousTarget(UnityEngine.Transform value);
    // 0x060001E2  slot 10  RVA 0x041FC440
    public virtual void OnTargetObjectWarped(UnityEngine.Transform target, UnityEngine.Vector3 positionDelta);
    // 0x060001E3  slot 11  RVA 0x041FC53C
    public virtual void ForceCameraPosition(UnityEngine.Vector3 pos, UnityEngine.Quaternion rot);
    // 0x060001E4  slot 9  RVA 0x041FC5D8
    public virtual bool OnTransitionFromCamera(Cinemachine.ICinemachineCamera fromCam, UnityEngine.Vector3 worldUp, float deltaTime, TransitionParams transitionParams);
    // 0x060001E5  slot 65535  RVA 0x041F57A8
    public float GetAxisClosestValue(UnityEngine.Vector3 cameraPos, UnityEngine.Vector3 up);
    // 0x060001E6  slot 65535  RVA 0x041FC72C
    private float get_LastHeading();
    // 0x060001E7  slot 65535  RVA 0x041FC734
    private void set_LastHeading(float value);
    // 0x060001E8  slot 8  RVA 0x041FC73C
    public virtual void MutateCameraState(Cinemachine.CameraState curState, float deltaTime);
    // 0x060001E9  slot 14  RVA 0x041FCC90
    public virtual UnityEngine.Vector3 GetTargetCameraPosition(UnityEngine.Vector3 worldUp);
    // 0x060001EA  slot 65535  RVA 0x041FCDD0
    private static string GetFullName(UnityEngine.GameObject current);
    // 0x060001EB  slot 65535  RVA 0x041FBF80
    private float GetTargetHeading(float currentHeading, UnityEngine.Quaternion targetOrientation);
    // 0x060001EC  slot 65535  RVA 0x041FCF44
    public void .ctor();
    // 0x1700005F
    public T PreviousTarget { get; set; }
    // 0x17000060
    public T LastHeading { get; set; }
  }
}

  // token 0x02000051
  public sealed enum RecenterTargetMode
  {
    // 0x040001CC
    int value__;
    // 0x040001CD
    RecenterTargetMode None;
    // 0x040001CE
    RecenterTargetMode FollowTargetForward;
    // 0x040001CF
    RecenterTargetMode LookAtTargetForward;
  }

namespace Cinemachine
{
  // token 0x02000050
  public class CinemachinePOV : Cinemachine.CinemachineComponentBase
  {
    // 0x040001C6
    RecenterTargetMode m_RecenterTarget;
    // 0x040001C7
    Cinemachine.AxisState m_VerticalAxis;
    // 0x040001C8
    Recentering m_VerticalRecentering;
    // 0x040001C9
    Cinemachine.AxisState m_HorizontalAxis;
    // 0x040001CA
    Recentering m_HorizontalRecentering;
    // 0x040001CB
    bool m_ApplyBeforeBody;
    // 0x060001F5  slot 4  RVA 0x041FD13C
    public virtual bool get_IsValid();
    // 0x060001F6  slot 6  RVA 0x041FD144
    public virtual Stage get_Stage();
    // 0x060001F7  slot 65535  RVA 0x041FD14C
    private void OnValidate();
    // 0x060001F8  slot 65535  RVA 0x041FD194
    private void OnEnable();
    // 0x060001F9  slot 65535  RVA 0x041FD198
    public void UpdateInputAxisProvider();
    // 0x060001FA  slot 5  RVA 0x041FD2AC
    public virtual void PrePipelineMutateCameraState(Cinemachine.CameraState state, float deltaTime);
    // 0x060001FB  slot 8  RVA 0x041FD2B0
    public virtual void MutateCameraState(Cinemachine.CameraState curState, float deltaTime);
    // 0x060001FC  slot 65535  RVA 0x041FD51C
    public UnityEngine.Vector2 GetRecenterTarget();
    // 0x060001FD  slot 11  RVA 0x041FD700
    public virtual void ForceCameraPosition(UnityEngine.Vector3 pos, UnityEngine.Quaternion rot);
    // 0x060001FE  slot 9  RVA 0x041FDA18
    public virtual bool OnTransitionFromCamera(Cinemachine.ICinemachineCamera fromCam, UnityEngine.Vector3 worldUp, float deltaTime, TransitionParams transitionParams);
    // 0x060001FF  slot 65535  RVA 0x041FD714
    private void SetAxesForRotation(UnityEngine.Quaternion targetRot);
    // 0x06000200  slot 65535  RVA 0x041FDB68
    public void .ctor();
    // 0x17000061
    public T IsValid { get; set; }
    // 0x17000062
    public T Stage { get; set; }
  }
}

namespace Cinemachine
{
  // token 0x02000052
  public class CinemachineSameAsFollowTarget : Cinemachine.CinemachineComponentBase
  {
    // 0x040001D0
    float m_Damping;
    // 0x040001D1
    UnityEngine.Quaternion m_PreviousReferenceOrientation;
    // 0x06000201  slot 4  RVA 0x041FF324
    public virtual bool get_IsValid();
    // 0x06000202  slot 6  RVA 0x041FF3C0
    public virtual Stage get_Stage();
    // 0x06000203  slot 12  RVA 0x041FF3C8
    public virtual float GetMaxDampTime();
    // 0x06000204  slot 8  RVA 0x041FF3D0
    public virtual void MutateCameraState(Cinemachine.CameraState curState, float deltaTime);
    // 0x06000205  slot 65535  RVA 0x041FF4FC
    public void .ctor();
    // 0x17000063
    public T IsValid { get; set; }
    // 0x17000064
    public T Stage { get; set; }
  }
}

  // token 0x02000054
  public sealed enum CameraUpMode
  {
    // 0x040001E1
    int value__;
    // 0x040001E2
    CameraUpMode Default;
    // 0x040001E3
    CameraUpMode Path;
    // 0x040001E4
    CameraUpMode PathNoRoll;
    // 0x040001E5
    CameraUpMode FollowTarget;
    // 0x040001E6
    CameraUpMode FollowTargetNoRoll;
  }

  // token 0x02000055
  public sealed struct AutoDolly
  {
    // 0x040001E7
    bool m_Enabled;
    // 0x040001E8
    float m_PositionOffset;
    // 0x040001E9
    int m_SearchRadius;
    // 0x040001EA
    int m_SearchResolution;
    // 0x0600020D  slot 65535  RVA 0x03B92DEC
    public void .ctor(bool enabled, float positionOffset, int searchRadius, int stepsPerSegment);
  }

namespace Cinemachine
{
  // token 0x02000053
  public class CinemachineTrackedDolly : Cinemachine.CinemachineComponentBase
  {
    // 0x040001D2
    Cinemachine.CinemachinePathBase m_Path;
    // 0x040001D3
    float m_PathPosition;
    // 0x040001D4
    PositionUnits m_PositionUnits;
    // 0x040001D5
    UnityEngine.Vector3 m_PathOffset;
    // 0x040001D6
    float m_XDamping;
    // 0x040001D7
    float m_YDamping;
    // 0x040001D8
    float m_ZDamping;
    // 0x040001D9
    CameraUpMode m_CameraUp;
    // 0x040001DA
    float m_PitchDamping;
    // 0x040001DB
    float m_YawDamping;
    // 0x040001DC
    float m_RollDamping;
    // 0x040001DD
    AutoDolly m_AutoDolly;
    // 0x040001DE
    float m_PreviousPathPosition;
    // 0x040001DF
    UnityEngine.Quaternion m_PreviousOrientation;
    // 0x040001E0
    UnityEngine.Vector3 m_PreviousCameraPosition;
    // 0x06000206  slot 4  RVA 0x03B920CC
    public virtual bool get_IsValid();
    // 0x06000207  slot 6  RVA 0x03B92158
    public virtual Stage get_Stage();
    // 0x06000208  slot 12  RVA 0x03B92160
    public virtual float GetMaxDampTime();
    // 0x06000209  slot 8  RVA 0x03B92234
    public virtual void MutateCameraState(Cinemachine.CameraState curState, float deltaTime);
    // 0x0600020A  slot 65535  RVA 0x03B92AB8
    private UnityEngine.Quaternion GetCameraOrientationAtPathPoint(UnityEngine.Quaternion pathOrientation, UnityEngine.Vector3 up);
    // 0x0600020B  slot 65535  RVA 0x03B921EC
    private UnityEngine.Vector3 get_AngularDamping();
    // 0x0600020C  slot 65535  RVA 0x03B92D84
    public void .ctor();
    // 0x17000065
    public T IsValid { get; set; }
    // 0x17000066
    public T Stage { get; set; }
    // 0x17000067
    public T AngularDamping { get; set; }
  }
}

  // token 0x02000057
  public sealed enum BindingMode
  {
    // 0x040001FC
    int value__;
    // 0x040001FD
    BindingMode LockToTargetOnAssign;
    // 0x040001FE
    BindingMode LockToTargetWithWorldUp;
    // 0x040001FF
    BindingMode LockToTargetNoRoll;
    // 0x04000200
    BindingMode LockToTarget;
    // 0x04000201
    BindingMode WorldSpace;
    // 0x04000202
    BindingMode SimpleFollowWithWorldUp;
    // 0x04000203
    BindingMode RestrictedFollowWithBattleFieldUp;
  }

  // token 0x02000058
  public sealed enum AngularDampingMode
  {
    // 0x04000204
    int value__;
    // 0x04000205
    AngularDampingMode Euler;
    // 0x04000206
    AngularDampingMode Quaternion;
  }

namespace Cinemachine
{
  // token 0x02000056
  public class CinemachineTransposer : Cinemachine.CinemachineComponentBase
  {
    // 0x040001EB
    BindingMode m_BindingMode;
    // 0x040001EC
    UnityEngine.Vector3 m_FollowOffset;
    // 0x040001ED
    UnityEngine.Vector3 m_BattleFieldOffset;
    // 0x040001EE
    float m_XDamping;
    // 0x040001EF
    float m_YDamping;
    // 0x040001F0
    float m_ZDamping;
    // 0x040001F1
    AngularDampingMode m_AngularDampingMode;
    // 0x040001F2
    float m_PitchDamping;
    // 0x040001F3
    float m_YawDamping;
    // 0x040001F4
    float m_RollDamping;
    // 0x040001F5
    float m_AngularDamping;
    // 0x040001F6
    bool <HideOffsetInInspector>k__BackingField;
    // 0x040001F7
    UnityEngine.Vector3 m_PreviousTargetPosition;
    // 0x040001F8
    UnityEngine.Quaternion m_PreviousReferenceOrientation;
    // 0x040001F9
    UnityEngine.Quaternion m_targetOrientationOnAssign;
    // 0x040001FA
    UnityEngine.Vector3 m_PreviousOffset;
    // 0x040001FB
    UnityEngine.Transform m_previousTarget;
    // 0x0600020E  slot 13  RVA 0x03B92E00
    protected virtual void OnValidate();
    // 0x0600020F  slot 65535  RVA 0x03B92E58
    public bool get_HideOffsetInInspector();
    // 0x06000210  slot 65535  RVA 0x03B92E60
    public void set_HideOffsetInInspector(bool value);
    // 0x06000211  slot 65535  RVA 0x03B92E30
    public UnityEngine.Vector3 get_EffectiveOffset();
    // 0x06000212  slot 4  RVA 0x03B92E6C
    public virtual bool get_IsValid();
    // 0x06000213  slot 6  RVA 0x03B92F08
    public virtual Stage get_Stage();
    // 0x06000214  slot 12  RVA 0x03B92F10
    public virtual float GetMaxDampTime();
    // 0x06000215  slot 8  RVA 0x03B93040
    public virtual void MutateCameraState(Cinemachine.CameraState curState, float deltaTime);
    // 0x06000216  slot 10  RVA 0x03B93B7C
    public virtual void OnTargetObjectWarped(UnityEngine.Transform target, UnityEngine.Vector3 positionDelta);
    // 0x06000217  slot 11  RVA 0x03B93C60
    public virtual void ForceCameraPosition(UnityEngine.Vector3 pos, UnityEngine.Quaternion rot);
    // 0x06000218  slot 65535  RVA 0x03B93218
    protected void InitPrevFrameStateInfo(Cinemachine.CameraState curState, float deltaTime);
    // 0x06000219  slot 65535  RVA 0x03B9338C
    protected void TrackTarget(float deltaTime, UnityEngine.Vector3 up, UnityEngine.Vector3 desiredCameraOffset, UnityEngine.Vector3 outTargetPosition, UnityEngine.Quaternion outTargetOrient);
    // 0x0600021A  slot 65535  RVA 0x03B93890
    protected UnityEngine.Vector3 GetOffsetForMinimumTargetDistance(UnityEngine.Vector3 dampedTargetPos, UnityEngine.Vector3 cameraOffset, UnityEngine.Vector3 cameraFwd, UnityEngine.Vector3 up, UnityEngine.Vector3 actualTargetPos);
    // 0x0600021B  slot 65535  RVA 0x03B92FB0
    protected UnityEngine.Vector3 get_Damping();
    // 0x0600021C  slot 65535  RVA 0x03B92FCC
    protected UnityEngine.Vector3 get_AngularDamping();
    // 0x0600021D  slot 14  RVA 0x03B942F8
    public virtual UnityEngine.Vector3 GetTargetCameraPosition(UnityEngine.Vector3 worldUp);
    // 0x0600021E  slot 65535  RVA 0x03B93D7C
    public UnityEngine.Quaternion GetReferenceOrientation(UnityEngine.Vector3 worldUp);
    // 0x0600021F  slot 65535  RVA 0x03B943B8
    public void .ctor();
    // 0x17000068
    public T HideOffsetInInspector { get; set; }
    // 0x17000069
    public T EffectiveOffset { get; set; }
    // 0x1700006A
    public T IsValid { get; set; }
    // 0x1700006B
    public T Stage { get; set; }
    // 0x1700006C
    public ArrayType Damping { get; set; }
    // 0x1700006D
    public FieldType AngularDamping { get; set; }
  }
}

  // token 0x0200005A
  public sealed enum SpeedMode
  {
    // 0x04000219
    int value__;
    // 0x0400021A
    SpeedMode MaxSpeed;
    // 0x0400021B
    SpeedMode InputValueGain;
  }

  // token 0x0200005B
  public interface IInputAxisProvider
  {
    // 0x0600022A  slot 0  no body
    public virtual float GetAxisValue(int axis);
  }

  // token 0x0200005C
  public sealed struct Recentering
  {
    // 0x0400021C
    bool m_enabled;
    // 0x0400021D
    float m_WaitTime;
    // 0x0400021E
    float m_RecenteringTime;
    // 0x0400021F
    float mLastAxisInputTime;
    // 0x04000220
    float mRecenteringVelocity;
    // 0x04000221
    int m_LegacyHeadingDefinition;
    // 0x04000222
    int m_LegacyVelocityFilterStrength;
    // 0x0600022B  slot 65535  RVA 0x03B9E5E4
    public void .ctor(bool enabled, float waitTime, float recenteringTime);
    // 0x0600022C  slot 65535  RVA 0x03B9E600
    public void Validate();
    // 0x0600022D  slot 65535  RVA 0x03B9E644
    public void CancelRecentering();
    // 0x0600022E  slot 65535  RVA 0x03B9E6B0
    public void DoRecentering(Cinemachine.AxisState axis, float deltaTime, float recenterTarget);
    // 0x0600022F  slot 65535  RVA 0x03B9E83C
    internal bool LegacyUpgrade(int heading, int velocityFilter);
  }

namespace Cinemachine
{
  // token 0x02000059
  public sealed struct AxisState
  {
    // 0x04000207
    float Value;
    // 0x04000208
    SpeedMode m_SpeedMode;
    // 0x04000209
    float m_MaxSpeed;
    // 0x0400020A
    float m_AccelTime;
    // 0x0400020B
    float m_DecelTime;
    // 0x0400020C
    string m_InputAxisName;
    // 0x0400020D
    float m_InputAxisValue;
    // 0x0400020E
    bool m_InvertInput;
    // 0x0400020F
    float m_MinValue;
    // 0x04000210
    float m_MaxValue;
    // 0x04000211
    bool m_Wrap;
    // 0x04000212
    Recentering m_Recentering;
    // 0x04000213
    float mCurrentSpeed;
    // 0x04000214
    float Epsilon;
    // 0x04000215
    IInputAxisProvider m_InputAxisProvider;
    // 0x04000216
    int m_InputAxisIndex;
    // 0x04000217
    bool <ValueRangeLocked>k__BackingField;
    // 0x04000218
    bool <HasRecentering>k__BackingField;
    // 0x06000220  slot 65535  RVA 0x04184324
    public void .ctor(float minValue, float maxValue, bool wrap, bool rangeLocked, float maxSpeed, float accelTime, float decelTime, string name, bool invert);
    // 0x06000221  slot 65535  RVA 0x04184408
    public void Validate();
    // 0x06000222  slot 65535  RVA 0x0418447C
    public void Reset();
    // 0x06000223  slot 65535  RVA 0x04184488
    public void SetInputAxisProvider(int axis, IInputAxisProvider provider);
    // 0x06000224  slot 65535  RVA 0x04184494
    public bool Update(float deltaTime);
    // 0x06000225  slot 65535  RVA 0x041849F4
    private float ClampValue(float v);
    // 0x06000226  slot 65535  RVA 0x04184808
    private bool MaxSpeedUpdate(float input, float deltaTime);
    // 0x06000227  slot 65535  RVA 0x04184A60
    private float GetMaxSpeed();
    // 0x06000228  slot 65535  RVA 0x04184ADC
    public void set_ValueRangeLocked(bool value);
    // 0x06000229  slot 65535  RVA 0x04184AE8
    public void set_HasRecentering(bool value);
    // 0x1700006E
    public void ValueRangeLocked { get; set; }
    // 0x1700006F
    public void HasRecentering { get; set; }
  }
}

  // token 0x0200005E
  public sealed enum BlendHintValue
  {
    // 0x04000234
    int value__;
    // 0x04000235
    BlendHintValue Nothing;
    // 0x04000236
    BlendHintValue NoPosition;
    // 0x04000237
    BlendHintValue NoOrientation;
    // 0x04000238
    BlendHintValue NoTransform;
    // 0x04000239
    BlendHintValue SphericalPositionBlend;
    // 0x0400023A
    BlendHintValue CylindricalPositionBlend;
    // 0x0400023B
    BlendHintValue RadialAimBlend;
    // 0x0400023C
    BlendHintValue IgnoreLookAtTarget;
    // 0x0400023D
    BlendHintValue NoLens;
  }

  // token 0x0200005F
  public sealed struct CustomBlendable
  {
    // 0x0400023E
    UnityEngine.Object m_Custom;
    // 0x0400023F
    float m_Weight;
    // 0x06000255  slot 65535  RVA 0x03B8EB14
    public void .ctor(UnityEngine.Object custom, float weight);
  }

namespace Cinemachine
{
  // token 0x0200005D
  public sealed struct CameraState
  {
    // 0x04000223
    Cinemachine.LensSettings <Lens>k__BackingField;
    // 0x04000224
    UnityEngine.Vector3 <ReferenceUp>k__BackingField;
    // 0x04000225
    UnityEngine.Vector3 <ReferenceLookAt>k__BackingField;
    // 0x04000226
    UnityEngine.Vector3 kNoPoint;
    // 0x04000227
    UnityEngine.Vector3 <RawPosition>k__BackingField;
    // 0x04000228
    UnityEngine.Quaternion <RawOrientation>k__BackingField;
    // 0x04000229
    UnityEngine.Vector3 <PositionDampingBypass>k__BackingField;
    // 0x0400022A
    float <ShotQuality>k__BackingField;
    // 0x0400022B
    UnityEngine.Vector3 <PositionCorrection>k__BackingField;
    // 0x0400022C
    UnityEngine.Quaternion <OrientationCorrection>k__BackingField;
    // 0x0400022D
    BlendHintValue <BlendHint>k__BackingField;
    // 0x0400022E
    CustomBlendable mCustom0;
    // 0x0400022F
    CustomBlendable mCustom1;
    // 0x04000230
    CustomBlendable mCustom2;
    // 0x04000231
    CustomBlendable mCustom3;
    // 0x04000232
    System.Collections.Generic.List<CustomBlendable> m_CustomOverflow;
    // 0x04000233
    int <NumCustomBlendables>k__BackingField;
    // 0x06000230  slot 65535  RVA 0x04185434
    public Cinemachine.LensSettings get_Lens();
    // 0x06000231  slot 65535  RVA 0x04185448
    public void set_Lens(Cinemachine.LensSettings value);
    // 0x06000232  slot 65535  RVA 0x04185464
    public UnityEngine.Vector3 get_ReferenceUp();
    // 0x06000233  slot 65535  RVA 0x04185470
    public void set_ReferenceUp(UnityEngine.Vector3 value);
    // 0x06000234  slot 65535  RVA 0x0418547C
    public UnityEngine.Vector3 get_ReferenceLookAt();
    // 0x06000235  slot 65535  RVA 0x04185488
    public void set_ReferenceLookAt(UnityEngine.Vector3 value);
    // 0x06000236  slot 65535  RVA 0x04185494
    public bool get_HasLookAt();
    // 0x06000237  slot 65535  RVA 0x041854B0
    public UnityEngine.Vector3 get_RawPosition();
    // 0x06000238  slot 65535  RVA 0x041854BC
    public void set_RawPosition(UnityEngine.Vector3 value);
    // 0x06000239  slot 65535  RVA 0x041854C8
    public UnityEngine.Quaternion get_RawOrientation();
    // 0x0600023A  slot 65535  RVA 0x041854D4
    public void set_RawOrientation(UnityEngine.Quaternion value);
    // 0x0600023B  slot 65535  RVA 0x041854E0
    public UnityEngine.Vector3 get_PositionDampingBypass();
    // 0x0600023C  slot 65535  RVA 0x041854EC
    public void set_PositionDampingBypass(UnityEngine.Vector3 value);
    // 0x0600023D  slot 65535  RVA 0x041854F8
    public float get_ShotQuality();
    // 0x0600023E  slot 65535  RVA 0x04185500
    public void set_ShotQuality(float value);
    // 0x0600023F  slot 65535  RVA 0x04185508
    public UnityEngine.Vector3 get_PositionCorrection();
    // 0x06000240  slot 65535  RVA 0x04185514
    public void set_PositionCorrection(UnityEngine.Vector3 value);
    // 0x06000241  slot 65535  RVA 0x04185520
    public UnityEngine.Quaternion get_OrientationCorrection();
    // 0x06000242  slot 65535  RVA 0x0418552C
    public void set_OrientationCorrection(UnityEngine.Quaternion value);
    // 0x06000243  slot 65535  RVA 0x04185538
    public UnityEngine.Vector3 get_CorrectedPosition();
    // 0x06000244  slot 65535  RVA 0x04185558
    public UnityEngine.Quaternion get_CorrectedOrientation();
    // 0x06000245  slot 65535  RVA 0x04185570
    public UnityEngine.Vector3 get_FinalPosition();
    // 0x06000246  slot 65535  RVA 0x04185590
    public UnityEngine.Quaternion get_FinalOrientation();
    // 0x06000247  slot 65535  RVA 0x04185668
    public BlendHintValue get_BlendHint();
    // 0x06000248  slot 65535  RVA 0x04185670
    public void set_BlendHint(BlendHintValue value);
    // 0x06000249  slot 65535  RVA 0x04185678
    public static Cinemachine.CameraState get_Default();
    // 0x0600024A  slot 65535  RVA 0x04185870
    public int get_NumCustomBlendables();
    // 0x0600024B  slot 65535  RVA 0x04185878
    private void set_NumCustomBlendables(int value);
    // 0x0600024C  slot 65535  RVA 0x04185880
    public CustomBlendable GetCustomBlendable(int index);
    // 0x0600024D  slot 65535  RVA 0x04185974
    private int FindCustomBlendable(UnityEngine.Object custom);
    // 0x0600024E  slot 65535  RVA 0x04185B48
    public void AddCustomBlendable(CustomBlendable b);
    // 0x0600024F  slot 65535  RVA 0x04185CCC
    public static Cinemachine.CameraState Lerp(Cinemachine.CameraState stateA, Cinemachine.CameraState stateB, float t);
    // 0x06000250  slot 65535  RVA 0x041868C8
    private static float InterpolateFOV(float fovA, float fovB, float dA, float dB, float t);
    // 0x06000251  slot 65535  RVA 0x04186844
    private static UnityEngine.Vector3 ApplyPosBlendHint(UnityEngine.Vector3 posA, BlendHintValue hintA, UnityEngine.Vector3 posB, BlendHintValue hintB, UnityEngine.Vector3 original, UnityEngine.Vector3 blended);
    // 0x06000252  slot 65535  RVA 0x04186884
    private static UnityEngine.Quaternion ApplyRotBlendHint(UnityEngine.Quaternion rotA, BlendHintValue hintA, UnityEngine.Quaternion rotB, BlendHintValue hintB, UnityEngine.Quaternion original, UnityEngine.Quaternion blended);
    // 0x06000253  slot 65535  RVA 0x041869D4
    private UnityEngine.Vector3 InterpolatePosition(UnityEngine.Vector3 posA, UnityEngine.Vector3 pivotA, UnityEngine.Vector3 posB, UnityEngine.Vector3 pivotB, float t);
    // 0x06000254  slot 65535  RVA 0x04186BF4
    private static void .cctor();
    // 0x17000070
    public T Lens { get; set; }
    // 0x17000071
    public T ReferenceUp { get; set; }
    // 0x17000072
    public T ReferenceLookAt { get; set; }
    // 0x17000073
    public T HasLookAt { get; set; }
    // 0x17000074
    public T RawPosition { get; set; }
    // 0x17000075
    public T RawOrientation { get; set; }
    // 0x17000076
    public T PositionDampingBypass { get; set; }
    // 0x17000077
    public ArrayType ShotQuality { get; set; }
    // 0x17000078
    public ReturnType PositionCorrection { get; set; }
    // 0x17000079
    public FieldType OrientationCorrection { get; set; }
    // 0x1700007A
    public FieldType CorrectedPosition { get; set; }
    // 0x1700007B
    public FieldType CorrectedOrientation { get; set; }
    // 0x1700007C
    public ReturnType FinalPosition { get; set; }
    // 0x1700007D
    public ReturnType FinalOrientation { get; set; }
    // 0x1700007E
    public ReturnType BlendHint { get; set; }
    // 0x1700007F
    public ReturnType Default { get; set; }
    // 0x17000080
    public T NumCustomBlendables { get; set; }
  }
}

namespace Cinemachine
{
  // token 0x02000060
  public class CinemachineBlend
  {
    // 0x04000240
    Cinemachine.ICinemachineCamera <CamA>k__BackingField;
    // 0x04000241
    Cinemachine.ICinemachineCamera <CamB>k__BackingField;
    // 0x04000242
    UnityEngine.AnimationCurve <BlendCurve>k__BackingField;
    // 0x04000243
    float <TimeInBlend>k__BackingField;
    // 0x04000244
    float <Duration>k__BackingField;
    // 0x06000256  slot 65535  RVA 0x04188F5C
    public Cinemachine.ICinemachineCamera get_CamA();
    // 0x06000257  slot 65535  RVA 0x04188F64
    public void set_CamA(Cinemachine.ICinemachineCamera value);
    // 0x06000258  slot 65535  RVA 0x04188F6C
    public Cinemachine.ICinemachineCamera get_CamB();
    // 0x06000259  slot 65535  RVA 0x04188F74
    public void set_CamB(Cinemachine.ICinemachineCamera value);
    // 0x0600025A  slot 65535  RVA 0x04188F7C
    public UnityEngine.AnimationCurve get_BlendCurve();
    // 0x0600025B  slot 65535  RVA 0x04188F84
    public void set_BlendCurve(UnityEngine.AnimationCurve value);
    // 0x0600025C  slot 65535  RVA 0x04188F8C
    public float get_TimeInBlend();
    // 0x0600025D  slot 65535  RVA 0x04188F94
    public void set_TimeInBlend(float value);
    // 0x0600025E  slot 65535  RVA 0x04188F9C
    public float get_BlendWeight();
    // 0x0600025F  slot 65535  RVA 0x04184BD8
    public bool get_IsValid();
    // 0x06000260  slot 65535  RVA 0x04189048
    public float get_Duration();
    // 0x06000261  slot 65535  RVA 0x04189050
    public void set_Duration(float value);
    // 0x06000262  slot 65535  RVA 0x04189018
    public bool get_IsComplete();
    // 0x06000263  slot 65535  RVA 0x04189058
    public string get_Description();
    // 0x06000264  slot 65535  RVA 0x041893D8
    public bool Uses(Cinemachine.ICinemachineCamera cam);
    // 0x06000265  slot 65535  RVA 0x041894E4
    public void .ctor(Cinemachine.ICinemachineCamera a, Cinemachine.ICinemachineCamera b, UnityEngine.AnimationCurve curve, float duration, float t);
    // 0x06000266  slot 65535  RVA 0x04184DA4
    public void UpdateCameraState(UnityEngine.Vector3 worldUp, float deltaTime);
    // 0x06000267  slot 65535  RVA 0x04185008
    public Cinemachine.CameraState get_State();
    // 0x17000081
    public T CamA { get; set; }
    // 0x17000082
    public T CamB { get; set; }
    // 0x17000083
    public T BlendCurve { get; set; }
    // 0x17000084
    public T TimeInBlend { get; set; }
    // 0x17000085
    public T BlendWeight { get; set; }
    // 0x17000086
    public T IsValid { get; set; }
    // 0x17000087
    public T Duration { get; set; }
    // 0x17000088
    public TProcessor IsComplete { get; set; }
    // 0x17000089
    public ArrayType Description { get; set; }
    // 0x1700008A
    public FieldType State { get; set; }
  }
}

  // token 0x02000062
  public sealed enum Style
  {
    // 0x04000249
    int value__;
    // 0x0400024A
    Style Cut;
    // 0x0400024B
    Style EaseInOut;
    // 0x0400024C
    Style EaseIn;
    // 0x0400024D
    Style EaseOut;
    // 0x0400024E
    Style HardIn;
    // 0x0400024F
    Style HardOut;
    // 0x04000250
    Style Linear;
    // 0x04000251
    Style Custom;
  }

namespace Cinemachine
{
  // token 0x02000061
  public sealed struct CinemachineBlendDefinition
  {
    // 0x04000245
    Style m_Style;
    // 0x04000246
    float m_Time;
    // 0x04000247
    UnityEngine.AnimationCurve m_CustomCurve;
    // 0x04000248
    UnityEngine.AnimationCurve[] sStandardCurves;
    // 0x06000268  slot 65535  RVA 0x04189538
    public float get_BlendTime();
    // 0x06000269  slot 65535  RVA 0x04189550
    public void .ctor(Style style, float time);
    // 0x0600026A  slot 65535  RVA 0x04189560
    private void CreateStandardCurves();
    // 0x0600026B  slot 65535  RVA 0x04189A74
    public UnityEngine.AnimationCurve get_BlendCurve();
    // 0x1700008B
    public T BlendTime { get; set; }
    // 0x1700008C
    public T BlendCurve { get; set; }
  }
}

namespace Cinemachine
{
  // token 0x02000063
  internal class StaticPointVirtualCamera
  {
    // 0x04000252
    string <Name>k__BackingField;
    // 0x04000253
    int <Priority>k__BackingField;
    // 0x04000254
    UnityEngine.Transform <LookAt>k__BackingField;
    // 0x04000255
    UnityEngine.Transform <Follow>k__BackingField;
    // 0x04000256
    Cinemachine.CameraState <State>k__BackingField;
    // 0x0600026C  slot 65535  RVA 0x03B99900
    public void .ctor(Cinemachine.CameraState state, string name);
    // 0x0600026D  slot 4  RVA 0x03B9C988
    public virtual sealed string get_Name();
    // 0x0600026E  slot 65535  RVA 0x03B9C990
    private void set_Name(string value);
    // 0x0600026F  slot 5  RVA 0x03B9C998
    public virtual sealed int get_Priority();
    // 0x06000270  slot 6  RVA 0x03B9C9A0
    public virtual sealed UnityEngine.Transform get_LookAt();
    // 0x06000271  slot 7  RVA 0x03B9C9A8
    public virtual sealed UnityEngine.Transform get_Follow();
    // 0x06000272  slot 8  RVA 0x03B9C9B0
    public virtual sealed Cinemachine.CameraState get_State();
    // 0x06000273  slot 65535  RVA 0x03B9C9C0
    private void set_State(Cinemachine.CameraState value);
    // 0x06000274  slot 9  RVA 0x03B9C9DC
    public virtual sealed UnityEngine.GameObject get_VirtualCameraGameObject();
    // 0x06000275  slot 10  RVA 0x03B9C9E4
    public virtual sealed bool get_IsValid();
    // 0x06000276  slot 11  RVA 0x03B9C9EC
    public virtual sealed Cinemachine.ICinemachineCamera get_ParentCamera();
    // 0x06000277  slot 12  RVA 0x03B9C9F4
    public virtual sealed bool IsLiveChild(Cinemachine.ICinemachineCamera vcam, bool dominantChildOnly);
    // 0x06000278  slot 13  RVA 0x03B9C9FC
    public virtual sealed void UpdateCameraState(UnityEngine.Vector3 worldUp, float deltaTime);
    // 0x06000279  slot 14  RVA 0x03B9CA00
    public virtual sealed void OnTransitionFromCamera(Cinemachine.ICinemachineCamera fromCam, UnityEngine.Vector3 worldUp, float deltaTime);
    // 0x1700008D
    public T Name { get; set; }
    // 0x1700008E
    public T Priority { get; set; }
    // 0x1700008F
    public T LookAt { get; set; }
    // 0x17000090
    public T Follow { get; set; }
    // 0x17000091
    public T State { get; set; }
    // 0x17000092
    public T VirtualCameraGameObject { get; set; }
    // 0x17000093
    public T IsValid { get; set; }
    // 0x17000094
    public T ParentCamera { get; set; }
  }
}

namespace Cinemachine
{
  // token 0x02000064
  internal class BlendSourceVirtualCamera
  {
    // 0x04000257
    Cinemachine.CinemachineBlend <Blend>k__BackingField;
    // 0x04000258
    int <Priority>k__BackingField;
    // 0x04000259
    UnityEngine.Transform <LookAt>k__BackingField;
    // 0x0400025A
    UnityEngine.Transform <Follow>k__BackingField;
    // 0x0400025B
    Cinemachine.CameraState <State>k__BackingField;
    // 0x0600027A  slot 65535  RVA 0x04184AFC
    public void .ctor(Cinemachine.CinemachineBlend blend);
    // 0x0600027B  slot 65535  RVA 0x04184B28
    public Cinemachine.CinemachineBlend get_Blend();
    // 0x0600027C  slot 65535  RVA 0x04184B30
    public void set_Blend(Cinemachine.CinemachineBlend value);
    // 0x0600027D  slot 4  RVA 0x04184B38
    public virtual sealed string get_Name();
    // 0x0600027E  slot 5  RVA 0x04184B7C
    public virtual sealed int get_Priority();
    // 0x0600027F  slot 6  RVA 0x04184B84
    public virtual sealed UnityEngine.Transform get_LookAt();
    // 0x06000280  slot 7  RVA 0x04184B8C
    public virtual sealed UnityEngine.Transform get_Follow();
    // 0x06000281  slot 8  RVA 0x04184B94
    public virtual sealed Cinemachine.CameraState get_State();
    // 0x06000282  slot 65535  RVA 0x04184BA4
    private void set_State(Cinemachine.CameraState value);
    // 0x06000283  slot 9  RVA 0x04184BC0
    public virtual sealed UnityEngine.GameObject get_VirtualCameraGameObject();
    // 0x06000284  slot 10  RVA 0x04184BC8
    public virtual sealed bool get_IsValid();
    // 0x06000285  slot 11  RVA 0x04184D14
    public virtual sealed Cinemachine.ICinemachineCamera get_ParentCamera();
    // 0x06000286  slot 12  RVA 0x04184D1C
    public virtual sealed bool IsLiveChild(Cinemachine.ICinemachineCamera vcam, bool dominantChildOnly);
    // 0x06000287  slot 13  RVA 0x04184D50
    public virtual sealed void UpdateCameraState(UnityEngine.Vector3 worldUp, float deltaTime);
    // 0x06000288  slot 14  RVA 0x04185430
    public virtual sealed void OnTransitionFromCamera(Cinemachine.ICinemachineCamera fromCam, UnityEngine.Vector3 worldUp, float deltaTime);
    // 0x17000095
    public T Blend { get; set; }
    // 0x17000096
    public T Name { get; set; }
    // 0x17000097
    public T Priority { get; set; }
    // 0x17000098
    public T LookAt { get; set; }
    // 0x17000099
    public T Follow { get; set; }
    // 0x1700009A
    public T State { get; set; }
    // 0x1700009B
    public T VirtualCameraGameObject { get; set; }
    // 0x1700009C
    public T IsValid { get; set; }
    // 0x1700009D
    public T ParentCamera { get; set; }
  }
}

  // token 0x02000066
  public sealed struct CustomBlend
  {
    // 0x0400025E
    string m_From;
    // 0x0400025F
    string m_To;
    // 0x04000260
    Cinemachine.CinemachineBlendDefinition m_Blend;
  }

namespace Cinemachine
{
  // token 0x02000065
  public sealed class CinemachineBlenderSettings : UnityEngine.ScriptableObject
  {
    // 0x0400025C
    CustomBlend[] m_CustomBlends;
    // 0x0400025D
    string kBlendFromAnyCameraLabel;
    // 0x06000289  slot 65535  RVA 0x0418B198
    public Cinemachine.CinemachineBlendDefinition GetBlendForVirtualCameras(string fromCameraName, string toCameraName, Cinemachine.CinemachineBlendDefinition defaultBlend);
    // 0x0600028A  slot 65535  RVA 0x0418B3C8
    public void .ctor();
  }
}

namespace Cinemachine
{
  // token 0x02000067
  public interface CinemachineComponentBase : UnityEngine.MonoBehaviour
  {
    // 0x04000261
    float Epsilon;
    // 0x04000262
    Cinemachine.CinemachineVirtualCameraBase m_vcamOwner;
    // 0x04000263
    UnityEngine.Transform mCachedFollowTarget;
    // 0x04000264
    Cinemachine.CinemachineVirtualCameraBase mCachedFollowTargetVcam;
    // 0x04000265
    Cinemachine.ICinemachineTargetGroup mCachedFollowTargetGroup;
    // 0x04000266
    UnityEngine.Transform mCachedLookAtTarget;
    // 0x04000267
    Cinemachine.CinemachineVirtualCameraBase mCachedLookAtTargetVcam;
    // 0x04000268
    Cinemachine.ICinemachineTargetGroup mCachedLookAtTargetGroup;
    // 0x0600028B  slot 65535  RVA 0x04187C50
    public Cinemachine.CinemachineVirtualCameraBase get_VirtualCamera();
    // 0x0600028C  slot 65535  RVA 0x04187AE8
    public UnityEngine.Transform get_FollowTarget();
    // 0x0600028D  slot 65535  RVA 0x04193F0C
    public UnityEngine.Transform get_LookAtTarget();
    // 0x0600028E  slot 65535  RVA 0x04193FB4
    private void UpdateFollowTargetCache();
    // 0x0600028F  slot 65535  RVA 0x04194090
    public Cinemachine.ICinemachineTargetGroup get_AbstractFollowTargetGroup();
    // 0x06000290  slot 65535  RVA 0x04194128
    public Cinemachine.CinemachineTargetGroup get_FollowTargetGroup();
    // 0x06000291  slot 65535  RVA 0x04188048
    public UnityEngine.Vector3 get_FollowTargetPosition();
    // 0x06000292  slot 65535  RVA 0x041881A0
    public UnityEngine.Quaternion get_FollowTargetRotation();
    // 0x06000293  slot 65535  RVA 0x041941AC
    private void UpdateLookAtTargetCache();
    // 0x06000294  slot 65535  RVA 0x04194288
    public Cinemachine.ICinemachineTargetGroup get_AbstractLookAtTargetGroup();
    // 0x06000295  slot 65535  RVA 0x04194320
    public Cinemachine.CinemachineTargetGroup get_LookAtTargetGroup();
    // 0x06000296  slot 65535  RVA 0x041943A4
    public UnityEngine.Vector3 get_LookAtTargetPosition();
    // 0x06000297  slot 65535  RVA 0x041944FC
    public UnityEngine.Quaternion get_LookAtTargetRotation();
    // 0x06000298  slot 65535  RVA 0x04194660
    public Cinemachine.CameraState get_VcamState();
    // 0x06000299  slot 4  no body
    public virtual bool get_IsValid();
    // 0x0600029A  slot 5  RVA 0x0419475C
    public virtual void PrePipelineMutateCameraState(Cinemachine.CameraState curState, float deltaTime);
    // 0x0600029B  slot 6  no body
    public virtual Stage get_Stage();
    // 0x0600029C  slot 7  RVA 0x04194760
    public virtual bool get_BodyAppliesAfterAim();
    // 0x0600029D  slot 8  no body
    public virtual void MutateCameraState(Cinemachine.CameraState curState, float deltaTime);
    // 0x0600029E  slot 9  RVA 0x04194768
    public virtual bool OnTransitionFromCamera(Cinemachine.ICinemachineCamera fromCam, UnityEngine.Vector3 worldUp, float deltaTime, TransitionParams transitionParams);
    // 0x0600029F  slot 10  RVA 0x04194770
    public virtual void OnTargetObjectWarped(UnityEngine.Transform target, UnityEngine.Vector3 positionDelta);
    // 0x060002A0  slot 11  RVA 0x04194774
    public virtual void ForceCameraPosition(UnityEngine.Vector3 pos, UnityEngine.Quaternion rot);
    // 0x060002A1  slot 12  RVA 0x04194778
    public virtual float GetMaxDampTime();
    // 0x060002A2  slot 65535  RVA 0x041888D4
    protected void .ctor();
    // 0x1700009E
    public T VirtualCamera { get; set; }
    // 0x1700009F
    public T FollowTarget { get; set; }
    // 0x170000A0
    public T LookAtTarget { get; set; }
    // 0x170000A1
    public T AbstractFollowTargetGroup { get; set; }
    // 0x170000A2
    public T FollowTargetGroup { get; set; }
    // 0x170000A3
    public T FollowTargetPosition { get; set; }
    // 0x170000A4
    public T FollowTargetRotation { get; set; }
    // 0x170000A5
    public T AbstractLookAtTargetGroup { get; set; }
    // 0x170000A6
    public T LookAtTargetGroup { get; set; }
    // 0x170000A7
    public T LookAtTargetPosition { get; set; }
    // 0x170000A8
    public TProcessor LookAtTargetRotation { get; set; }
    // 0x170000A9
    public ArrayType VcamState { get; set; }
    // 0x170000AA
    public FieldType IsValid { get; set; }
    // 0x170000AB
    public ReturnType Stage { get; set; }
    // 0x170000AC
    public FieldType BodyAppliesAfterAim { get; set; }
  }
}

  // token 0x02000069
  public sealed enum Stage
  {
    // 0x0400027B
    int value__;
    // 0x0400027C
    Stage Body;
    // 0x0400027D
    Stage Aim;
    // 0x0400027E
    Stage Noise;
    // 0x0400027F
    Stage Finalize;
  }

  // token 0x0200006A
  public sealed class AxisInputDelegate : System.MulticastDelegate
  {
    // 0x060002C0  slot 65535  RVA 0x03B91DE4
    public void .ctor(object object, System.IntPtr method);
    // 0x060002C1  slot 13  RVA 0x03B9F41C
    public virtual float Invoke(string axisName);
    // 0x060002C2  slot 14  RVA 0x03B9F79C
    public virtual System.IAsyncResult BeginInvoke(string axisName, System.AsyncCallback callback, object object);
    // 0x060002C3  slot 15  RVA 0x03B9F7C0
    public virtual float EndInvoke(System.IAsyncResult result);
  }

  // token 0x0200006B
  public sealed class GetBlendOverrideDelegate : System.MulticastDelegate
  {
    // 0x060002C4  slot 65535  RVA 0x03B9F7EC
    public void .ctor(object object, System.IntPtr method);
    // 0x060002C5  slot 13  RVA 0x03B9F84C
    public virtual Cinemachine.CinemachineBlendDefinition Invoke(Cinemachine.ICinemachineCamera fromVcam, Cinemachine.ICinemachineCamera toVcam, Cinemachine.CinemachineBlendDefinition defaultBlend, UnityEngine.MonoBehaviour owner);
    // 0x060002C6  slot 14  RVA 0x03B9FC4C
    public virtual System.IAsyncResult BeginInvoke(Cinemachine.ICinemachineCamera fromVcam, Cinemachine.ICinemachineCamera toVcam, Cinemachine.CinemachineBlendDefinition defaultBlend, UnityEngine.MonoBehaviour owner, System.AsyncCallback callback, object object);
    // 0x060002C7  slot 15  RVA 0x03B9FCF4
    public virtual Cinemachine.CinemachineBlendDefinition EndInvoke(System.IAsyncResult result);
  }

  // token 0x0200006C
  private class UpdateStatus
  {
    // 0x04000280
    int lastUpdateFrame;
    // 0x04000281
    int lastUpdateFixedFrame;
    // 0x04000282
    UpdateClock lastUpdateMode;
    // 0x04000283
    float lastUpdateDeltaTime;
    // 0x060002C8  slot 65535  RVA 0x03B9FD24
    public void .ctor();
  }

  // token 0x0200006D
  internal sealed enum UpdateFilter
  {
    // 0x04000284
    int value__;
    // 0x04000285
    UpdateFilter Fixed;
    // 0x04000286
    UpdateFilter Late;
    // 0x04000287
    UpdateFilter Smart;
    // 0x04000288
    UpdateFilter SmartFixed;
    // 0x04000289
    UpdateFilter SmartLate;
  }

namespace Cinemachine
{
  // token 0x02000068
  public sealed class CinemachineCore
  {
    // 0x04000269
    int kStreamingVersion;
    // 0x0400026A
    string kVersionString;
    // 0x0400026B
    Cinemachine.CinemachineCore sInstance;
    // 0x0400026C
    bool sShowHiddenObjects;
    // 0x0400026D
    AxisInputDelegate GetInputAxis;
    // 0x0400026E
    float UniformDeltaTimeOverride;
    // 0x0400026F
    float CurrentTimeOverride;
    // 0x04000270
    GetBlendOverrideDelegate GetBlendOverride;
    // 0x04000271
    BrainEvent CameraUpdatedEvent;
    // 0x04000272
    BrainEvent CameraCutEvent;
    // 0x04000273
    System.Collections.Generic.List<Cinemachine.CinemachineBrain> mActiveBrains;
    // 0x04000274
    System.Collections.Generic.List<Cinemachine.CinemachineVirtualCameraBase> mActiveCameras;
    // 0x04000275
    System.Collections.Generic.List<System.Collections.Generic.List<Cinemachine.CinemachineVirtualCameraBase>> mAllCameras;
    // 0x04000276
    Cinemachine.CinemachineVirtualCameraBase mRoundRobinVcamLastFrame;
    // 0x04000277
    float mLastUpdateTime;
    // 0x04000278
    int <FixedFrameCount>k__BackingField;
    // 0x04000279
    System.Collections.Generic.Dictionary<Cinemachine.CinemachineVirtualCameraBase, UpdateStatus> mUpdateStatus;
    // 0x0400027A
    UpdateFilter <CurrentUpdateFilter>k__BackingField;
    // 0x060002A3  slot 65535  RVA 0x0418A81C
    public static Cinemachine.CinemachineCore get_Instance();
    // 0x060002A4  slot 65535  RVA 0x0418B6A0
    public static float get_DeltaTime();
    // 0x060002A5  slot 65535  RVA 0x04188E74
    public static float get_CurrentTime();
    // 0x060002A6  slot 65535  RVA 0x041969CC
    public int get_BrainCount();
    // 0x060002A7  slot 65535  RVA 0x04196A18
    public Cinemachine.CinemachineBrain GetActiveBrain(int index);
    // 0x060002A8  slot 65535  RVA 0x0418BA6C
    internal void AddActiveBrain(Cinemachine.CinemachineBrain brain);
    // 0x060002A9  slot 65535  RVA 0x0418BC94
    internal void RemoveActiveBrain(Cinemachine.CinemachineBrain brain);
    // 0x060002AA  slot 65535  RVA 0x0418E670
    public int get_VirtualCameraCount();
    // 0x060002AB  slot 65535  RVA 0x0418E6BC
    public Cinemachine.CinemachineVirtualCameraBase GetVirtualCamera(int index);
    // 0x060002AC  slot 65535  RVA 0x04196A8C
    internal void AddActiveCamera(Cinemachine.CinemachineVirtualCameraBase vcam);
    // 0x060002AD  slot 65535  RVA 0x04196B80
    internal void RemoveActiveCamera(Cinemachine.CinemachineVirtualCameraBase vcam);
    // 0x060002AE  slot 65535  RVA 0x04196BE4
    internal void CameraDestroyed(Cinemachine.CinemachineVirtualCameraBase vcam);
    // 0x060002AF  slot 65535  RVA 0x04196CD8
    internal void CameraEnabled(Cinemachine.CinemachineVirtualCameraBase vcam);
    // 0x060002B0  slot 65535  RVA 0x04196E9C
    internal void CameraDisabled(Cinemachine.CinemachineVirtualCameraBase vcam);
    // 0x060002B1  slot 65535  RVA 0x04196FA8
    private static int get_FixedFrameCount();
    // 0x060002B2  slot 65535  RVA 0x0419700C
    private static void set_FixedFrameCount(int value);
    // 0x060002B3  slot 65535  RVA 0x0418D61C
    internal void UpdateAllActiveVirtualCameras(int layerMask, UnityEngine.Vector3 worldUp, float deltaTime);
    // 0x060002B4  slot 65535  RVA 0x04197074
    internal void UpdateVirtualCamera(Cinemachine.CinemachineVirtualCameraBase vcam, UnityEngine.Vector3 worldUp, float deltaTime);
    // 0x060002B5  slot 65535  RVA 0x0419763C
    private static void InitializeModule();
    // 0x060002B6  slot 65535  RVA 0x041976E8
    internal UpdateFilter get_CurrentUpdateFilter();
    // 0x060002B7  slot 65535  RVA 0x041976F0
    internal void set_CurrentUpdateFilter(UpdateFilter value);
    // 0x060002B8  slot 65535  RVA 0x041974C8
    private static UnityEngine.Transform GetUpdateTarget(Cinemachine.CinemachineVirtualCameraBase vcam);
    // 0x060002B9  slot 65535  RVA 0x041976F8
    internal UpdateClock GetVcamUpdateStatus(Cinemachine.CinemachineVirtualCameraBase vcam);
    // 0x060002BA  slot 65535  RVA 0x0418B5B4
    public bool IsLive(Cinemachine.ICinemachineCamera vcam);
    // 0x060002BB  slot 65535  RVA 0x0418A8D4
    public void GenerateCameraActivationEvent(Cinemachine.ICinemachineCamera vcam, Cinemachine.ICinemachineCamera vcamFrom);
    // 0x060002BC  slot 65535  RVA 0x0418A9EC
    public void GenerateCameraCutEvent(Cinemachine.ICinemachineCamera vcam);
    // 0x060002BD  slot 65535  RVA 0x04197780
    public Cinemachine.CinemachineBrain FindPotentialTargetBrain(Cinemachine.CinemachineVirtualCameraBase vcam);
    // 0x060002BE  slot 65535  RVA 0x041968D4
    public void .ctor();
    // 0x060002BF  slot 65535  RVA 0x041979AC
    private static void .cctor();
    // 0x170000AD
    public T Instance { get; set; }
    // 0x170000AE
    public T DeltaTime { get; set; }
    // 0x170000AF
    public T CurrentTime { get; set; }
    // 0x170000B0
    public T BrainCount { get; set; }
    // 0x170000B1
    public T VirtualCameraCount { get; set; }
    // 0x170000B2
    public FieldType FixedFrameCount { get; set; }
    // 0x170000B3
    public FieldType CurrentUpdateFilter { get; set; }
  }
}

namespace Cinemachine
{
  // token 0x0200006E
  public interface CinemachineExtension : UnityEngine.MonoBehaviour
  {
    // 0x0400028A
    float Epsilon;
    // 0x0400028B
    Cinemachine.CinemachineVirtualCameraBase m_vcamOwner;
    // 0x0400028C
    System.Collections.Generic.Dictionary<Cinemachine.ICinemachineCamera, object> mExtraState;
    // 0x060002C9  slot 65535  RVA 0x041F1808
    public Cinemachine.CinemachineVirtualCameraBase get_VirtualCamera();
    // 0x060002CA  slot 4  RVA 0x041F18A8
    protected virtual void Awake();
    // 0x060002CB  slot 5  RVA 0x041F18B8
    protected virtual void OnEnable();
    // 0x060002CC  slot 6  RVA 0x041F18BC
    protected virtual void OnDestroy();
    // 0x060002CD  slot 65535  RVA 0x041F18CC
    internal void EnsureStarted();
    // 0x060002CE  slot 7  RVA 0x041F18DC
    protected virtual void ConnectToVcam(bool connect);
    // 0x060002CF  slot 8  RVA 0x041F1A34
    public virtual void PrePipelineMutateCameraStateCallback(Cinemachine.CinemachineVirtualCameraBase vcam, Cinemachine.CameraState curState, float deltaTime);
    // 0x060002D0  slot 65535  RVA 0x041F1A38
    public void InvokePostPipelineStageCallback(Cinemachine.CinemachineVirtualCameraBase vcam, Stage stage, Cinemachine.CameraState state, float deltaTime);
    // 0x060002D1  slot 9  no body
    protected virtual void PostPipelineStageCallback(Cinemachine.CinemachineVirtualCameraBase vcam, Stage stage, Cinemachine.CameraState state, float deltaTime);
    // 0x060002D2  slot 10  RVA 0x041F1A44
    public virtual void OnTargetObjectWarped(UnityEngine.Transform target, UnityEngine.Vector3 positionDelta);
    // 0x060002D3  slot 11  RVA 0x041F1A48
    public virtual void ForceCameraPosition(UnityEngine.Vector3 pos, UnityEngine.Quaternion rot);
    // 0x060002D4  slot 12  RVA 0x041F1A4C
    public virtual bool OnTransitionFromCamera(Cinemachine.ICinemachineCamera fromCam, UnityEngine.Vector3 worldUp, float deltaTime);
    // 0x060002D5  slot 13  RVA 0x041F1A54
    public virtual float GetMaxDampTime();
    // 0x060002D6  slot 65535  no body
    protected T GetExtraState(Cinemachine.ICinemachineCamera vcam);
    // 0x060002D7  slot 65535  no body
    protected System.Collections.Generic.List<T> GetAllExtraStates();
    // 0x060002D8  slot 65535  RVA 0x041F1A5C
    protected void .ctor();
    // 0x170000B4
    public T VirtualCamera { get; set; }
  }
}

  // token 0x02000070
  public class Appearance
  {
    // 0x04000295
    UnityEngine.Color pathColor;
    // 0x04000296
    UnityEngine.Color inactivePathColor;
    // 0x04000297
    float width;
    // 0x060002F0  slot 65535  RVA 0x03BA1BC4
    public void .ctor();
  }

  // token 0x02000071
  public sealed enum PositionUnits
  {
    // 0x04000298
    int value__;
    // 0x04000299
    PositionUnits PathUnits;
    // 0x0400029A
    PositionUnits Distance;
    // 0x0400029B
    PositionUnits Normalized;
  }

namespace Cinemachine
{
  // token 0x0200006F
  public interface CinemachinePathBase : UnityEngine.MonoBehaviour
  {
    // 0x0400028D
    int m_Resolution;
    // 0x0400028E
    Appearance m_Appearance;
    // 0x0400028F
    float[] m_DistanceToPos;
    // 0x04000290
    float[] m_PosToDistance;
    // 0x04000291
    int m_CachedSampleSteps;
    // 0x04000292
    float m_PathLength;
    // 0x04000293
    float m_cachedPosStepSize;
    // 0x04000294
    float m_cachedDistanceStepSize;
    // 0x060002D9  slot 4  no body
    public virtual float get_MinPos();
    // 0x060002DA  slot 5  no body
    public virtual float get_MaxPos();
    // 0x060002DB  slot 6  no body
    public virtual bool get_Looped();
    // 0x060002DC  slot 7  RVA 0x041FE58C
    public virtual float StandardizePos(float pos);
    // 0x060002DD  slot 8  no body
    public virtual UnityEngine.Vector3 EvaluatePosition(float pos);
    // 0x060002DE  slot 9  no body
    public virtual UnityEngine.Vector3 EvaluateTangent(float pos);
    // 0x060002DF  slot 10  no body
    public virtual UnityEngine.Quaternion EvaluateOrientation(float pos);
    // 0x060002E0  slot 11  RVA 0x041FE64C
    public virtual float FindClosestPoint(UnityEngine.Vector3 p, int startSegment, int searchRadius, int stepsPerSegment);
    // 0x060002E1  slot 65535  RVA 0x041FE8F8
    public float MinUnit(PositionUnits units);
    // 0x060002E2  slot 65535  RVA 0x041FE918
    public float MaxUnit(PositionUnits units);
    // 0x060002E3  slot 12  RVA 0x041FE9AC
    public virtual float StandardizeUnit(float pos, PositionUnits units);
    // 0x060002E4  slot 65535  RVA 0x041F1770
    public UnityEngine.Vector3 EvaluatePositionAtUnit(float pos, PositionUnits units);
    // 0x060002E5  slot 65535  RVA 0x041FEC1C
    public UnityEngine.Vector3 EvaluateTangentAtUnit(float pos, PositionUnits units);
    // 0x060002E6  slot 65535  RVA 0x041F179C
    public UnityEngine.Quaternion EvaluateOrientationAtUnit(float pos, PositionUnits units);
    // 0x060002E7  slot 13  no body
    public virtual int get_DistanceCacheSampleStepsPerSegment();
    // 0x060002E8  slot 14  RVA 0x041FEC48
    public virtual void InvalidateDistanceCache();
    // 0x060002E9  slot 65535  RVA 0x041FEC54
    public bool DistanceCacheIsValid();
    // 0x060002EA  slot 65535  RVA 0x041FE940
    public float get_PathLength();
    // 0x060002EB  slot 65535  RVA 0x041FEA48
    public float StandardizePathDistance(float distance);
    // 0x060002EC  slot 65535  RVA 0x041FEADC
    public float ToNativePathUnits(float pos, PositionUnits units);
    // 0x060002ED  slot 65535  RVA 0x041FEFC0
    public float FromPathNativeUnits(float pos, PositionUnits units);
    // 0x060002EE  slot 65535  RVA 0x041FECEC
    private void ResamplePath(int stepsPerSegment);
    // 0x060002EF  slot 65535  RVA 0x041FE520
    protected void .ctor();
    // 0x170000B5
    public T MinPos { get; set; }
    // 0x170000B6
    public T MaxPos { get; set; }
    // 0x170000B7
    public T Looped { get; set; }
    // 0x170000B8
    public FieldType DistanceCacheSampleStepsPerSegment { get; set; }
    // 0x170000B9
    public FieldType PathLength { get; set; }
  }
}

namespace Cinemachine
{
  // token 0x02000072
  public sealed class AxisStatePropertyAttribute : UnityEngine.PropertyAttribute
  {
    // 0x060002F1  slot 65535  RVA 0x04184AF4
    public void .ctor();
  }
}

namespace Cinemachine
{
  // token 0x02000073
  public sealed class OrbitalTransposerHeadingPropertyAttribute : UnityEngine.PropertyAttribute
  {
    // 0x060002F2  slot 65535  RVA 0x03B9AB5C
    public void .ctor();
  }
}

namespace Cinemachine
{
  // token 0x02000074
  public sealed class LensSettingsPropertyAttribute : UnityEngine.PropertyAttribute
  {
    // 0x060002F3  slot 65535  RVA 0x03B9A634
    public void .ctor();
  }
}

namespace Cinemachine
{
  // token 0x02000075
  public sealed class VcamTargetPropertyAttribute : UnityEngine.PropertyAttribute
  {
    // 0x060002F4  slot 65535  RVA 0x03B9E5DC
    public void .ctor();
  }
}

namespace Cinemachine
{
  // token 0x02000076
  public sealed class CinemachineBlendDefinitionPropertyAttribute : UnityEngine.PropertyAttribute
  {
    // 0x060002F5  slot 65535  RVA 0x04189B34
    public void .ctor();
  }
}

namespace Cinemachine
{
  // token 0x02000077
  public sealed class SaveDuringPlayAttribute : System.Attribute
  {
    // 0x060002F6  slot 65535  RVA 0x03B9BC04
    public void .ctor();
  }
}

namespace Cinemachine
{
  // token 0x02000078
  public sealed class NoSaveDuringPlayAttribute : UnityEngine.PropertyAttribute
  {
    // 0x060002F7  slot 65535  RVA 0x03B9A63C
    public void .ctor();
  }
}

namespace Cinemachine
{
  // token 0x02000079
  public sealed class TagFieldAttribute : UnityEngine.PropertyAttribute
  {
    // 0x060002F8  slot 65535  RVA 0x03B9CA04
    public void .ctor();
  }
}

namespace Cinemachine
{
  // token 0x0200007A
  public sealed class NoiseSettingsPropertyAttribute : UnityEngine.PropertyAttribute
  {
    // 0x060002F9  slot 65535  RVA 0x03B9AB54
    public void .ctor();
  }
}

namespace Cinemachine
{
  // token 0x0200007B
  public sealed class CinemachineEmbeddedAssetPropertyAttribute : UnityEngine.PropertyAttribute
  {
    // 0x0400029C
    bool WarnIfNull;
    // 0x060002FA  slot 65535  RVA 0x041F17D8
    public void .ctor(bool warnIfNull);
  }
}

  // token 0x0200007D
  public sealed enum Level
  {
    // 0x0400029E
    int value__;
    // 0x0400029F
    Level Undoc;
    // 0x040002A0
    Level API;
    // 0x040002A1
    Level UserRef;
  }

namespace Cinemachine
{
  // token 0x0200007C
  public sealed class DocumentationSortingAttribute : System.Attribute
  {
    // 0x0400029D
    Level <Category>k__BackingField;
    // 0x060002FB  slot 65535  RVA 0x03B99A38
    private void set_Category(Level value);
    // 0x060002FC  slot 65535  RVA 0x03B99A40
    public void .ctor(Level category);
    // 0x170000BA
    public void Category { get; set; }
  }
}

  // token 0x0200007F
  public sealed enum StandbyUpdateMode
  {
    // 0x040002B1
    int value__;
    // 0x040002B2
    StandbyUpdateMode Never;
    // 0x040002B3
    StandbyUpdateMode Always;
    // 0x040002B4
    StandbyUpdateMode RoundRobin;
  }

  // token 0x02000080
  public sealed enum BlendHint
  {
    // 0x040002B5
    int value__;
    // 0x040002B6
    BlendHint None;
    // 0x040002B7
    BlendHint SphericalPosition;
    // 0x040002B8
    BlendHint CylindricalPosition;
    // 0x040002B9
    BlendHint ScreenSpaceAimWhenTargetsDiffer;
  }

  // token 0x02000081
  public sealed struct TransitionParams
  {
    // 0x040002BA
    BlendHint m_BlendHint;
    // 0x040002BB
    bool m_InheritPosition;
    // 0x040002BC
    VcamActivatedEvent m_OnCameraLive;
  }

namespace Cinemachine
{
  // token 0x0200007E
  public interface CinemachineVirtualCameraBase : UnityEngine.MonoBehaviour
  {
    // 0x040002A2
    string[] m_ExcludedPropertiesInInspector;
    // 0x040002A3
    Stage[] m_LockStageInInspector;
    // 0x040002A4
    int m_ValidatingStreamVersion;
    // 0x040002A5
    bool m_OnValidateCalled;
    // 0x040002A6
    int m_StreamingVersion;
    // 0x040002A7
    int m_Priority;
    // 0x040002A8
    float <FollowTargetAttachment>k__BackingField;
    // 0x040002A9
    float <LookAtTargetAttachment>k__BackingField;
    // 0x040002AA
    StandbyUpdateMode m_StandbyUpdate;
    // 0x040002AB
    System.Collections.Generic.List<Cinemachine.CinemachineExtension> mExtensions;
    // 0x040002AC
    bool <PreviousStateIsValid>k__BackingField;
    // 0x040002AD
    bool m_WasStarted;
    // 0x040002AE
    bool mSlaveStatusUpdated;
    // 0x040002AF
    Cinemachine.CinemachineVirtualCameraBase m_parentVcam;
    // 0x040002B0
    int m_QueuePriority;
    // 0x060002FD  slot 65535  RVA 0x03B96744
    public int get_ValidatingStreamVersion();
    // 0x060002FE  slot 65535  RVA 0x03B98C80
    private void set_ValidatingStreamVersion(int value);
    // 0x060002FF  slot 65535  RVA 0x03B98C88
    public float get_FollowTargetAttachment();
    // 0x06000300  slot 65535  RVA 0x03B98C90
    public void set_FollowTargetAttachment(float value);
    // 0x06000301  slot 65535  RVA 0x03B98C98
    public float get_LookAtTargetAttachment();
    // 0x06000302  slot 65535  RVA 0x03B98CA0
    public void set_LookAtTargetAttachment(float value);
    // 0x06000303  slot 15  RVA 0x03B95240
    public virtual float GetMaxDampTime();
    // 0x06000304  slot 65535  RVA 0x03B93FEC
    public float DetachedFollowTargetDamp(float initial, float dampTime, float deltaTime);
    // 0x06000305  slot 65535  RVA 0x03B940AC
    public UnityEngine.Vector3 DetachedFollowTargetDamp(UnityEngine.Vector3 initial, UnityEngine.Vector3 dampTime, float deltaTime);
    // 0x06000306  slot 65535  RVA 0x03B98CA8
    public UnityEngine.Vector3 DetachedFollowTargetDamp(UnityEngine.Vector3 initial, float dampTime, float deltaTime);
    // 0x06000307  slot 65535  RVA 0x03B98D3C
    public float DetachedLookAtTargetDamp(float initial, float dampTime, float deltaTime);
    // 0x06000308  slot 65535  RVA 0x03B98DFC
    public UnityEngine.Vector3 DetachedLookAtTargetDamp(UnityEngine.Vector3 initial, UnityEngine.Vector3 dampTime, float deltaTime);
    // 0x06000309  slot 65535  RVA 0x03B98EF8
    public UnityEngine.Vector3 DetachedLookAtTargetDamp(UnityEngine.Vector3 initial, float dampTime, float deltaTime);
    // 0x0600030A  slot 16  RVA 0x03B98F8C
    public virtual void AddExtension(Cinemachine.CinemachineExtension extension);
    // 0x0600030B  slot 17  RVA 0x03B99060
    public virtual void RemoveExtension(Cinemachine.CinemachineExtension extension);
    // 0x0600030C  slot 65535  RVA 0x03B97EE4
    protected void InvokePostPipelineStageCallback(Cinemachine.CinemachineVirtualCameraBase vcam, Stage stage, Cinemachine.CameraState newState, float deltaTime);
    // 0x0600030D  slot 65535  RVA 0x03B97D04
    protected void InvokePrePipelineMutateCameraStateCallback(Cinemachine.CinemachineVirtualCameraBase vcam, Cinemachine.CameraState newState, float deltaTime);
    // 0x0600030E  slot 65535  RVA 0x03B98888
    protected bool InvokeOnTransitionInExtensions(Cinemachine.ICinemachineCamera fromCam, UnityEngine.Vector3 worldUp, float deltaTime);
    // 0x0600030F  slot 4  RVA 0x03B9910C
    public virtual sealed string get_Name();
    // 0x06000310  slot 18  RVA 0x03B99114
    public virtual string get_Description();
    // 0x06000311  slot 5  RVA 0x03B99158
    public virtual sealed int get_Priority();
    // 0x06000312  slot 19  RVA 0x03B99160
    public virtual sealed void set_Priority(int value);
    // 0x06000313  slot 65535  RVA 0x03B96084
    protected void ApplyPositionBlendMethod(Cinemachine.CameraState state, BlendHint hint);
    // 0x06000314  slot 9  RVA 0x03B99168
    public virtual sealed UnityEngine.GameObject get_VirtualCameraGameObject();
    // 0x06000315  slot 10  RVA 0x03B991F0
    public virtual sealed bool get_IsValid();
    // 0x06000316  slot 20  no body
    public virtual Cinemachine.CameraState get_State();
    // 0x06000317  slot 11  RVA 0x03B990D0
    public virtual sealed Cinemachine.ICinemachineCamera get_ParentCamera();
    // 0x06000318  slot 21  RVA 0x03B99338
    public virtual bool IsLiveChild(Cinemachine.ICinemachineCamera vcam, bool dominantChildOnly);
    // 0x06000319  slot 22  no body
    public virtual UnityEngine.Transform get_LookAt();
    // 0x0600031A  slot 23  no body
    public virtual void set_LookAt(UnityEngine.Transform value);
    // 0x0600031B  slot 24  no body
    public virtual UnityEngine.Transform get_Follow();
    // 0x0600031C  slot 25  no body
    public virtual void set_Follow(UnityEngine.Transform value);
    // 0x0600031D  slot 26  RVA 0x03B99340
    public virtual bool get_PreviousStateIsValid();
    // 0x0600031E  slot 27  RVA 0x03B99348
    public virtual void set_PreviousStateIsValid(bool value);
    // 0x0600031F  slot 13  RVA 0x03B98A10
    public virtual sealed void UpdateCameraState(UnityEngine.Vector3 worldUp, float deltaTime);
    // 0x06000320  slot 28  no body
    public virtual void InternalUpdateCameraState(UnityEngine.Vector3 worldUp, float deltaTime);
    // 0x06000321  slot 29  RVA 0x03B98830
    public virtual void OnTransitionFromCamera(Cinemachine.ICinemachineCamera fromCam, UnityEngine.Vector3 worldUp, float deltaTime);
    // 0x06000322  slot 30  RVA 0x03B96BB8
    protected virtual void OnDestroy();
    // 0x06000323  slot 31  RVA 0x03B99354
    protected virtual void OnTransformParentChanged();
    // 0x06000324  slot 32  RVA 0x03B994FC
    protected virtual void Start();
    // 0x06000325  slot 65535  RVA 0x03B99508
    internal void EnsureStarted();
    // 0x06000326  slot 65535  RVA 0x03B995BC
    public IInputAxisProvider GetInputAxisProvider();
    // 0x06000327  slot 33  RVA 0x03B96C64
    protected virtual void OnValidate();
    // 0x06000328  slot 34  RVA 0x03B962AC
    protected virtual void OnEnable();
    // 0x06000329  slot 35  RVA 0x03B99684
    protected virtual void OnDisable();
    // 0x0600032A  slot 36  RVA 0x03B99700
    protected virtual void Update();
    // 0x0600032B  slot 65535  RVA 0x03B99264
    private void UpdateSlaveStatus();
    // 0x0600032C  slot 65535  RVA 0x03B94F40
    protected UnityEngine.Transform ResolveLookAt(UnityEngine.Transform localLookAt);
    // 0x0600032D  slot 65535  RVA 0x03B95074
    protected UnityEngine.Transform ResolveFollow(UnityEngine.Transform localFollow);
    // 0x0600032E  slot 65535  RVA 0x03B993F0
    private void UpdateVcamPoolStatus();
    // 0x0600032F  slot 65535  RVA 0x03B99718
    public void MoveToTopOfPrioritySubqueue();
    // 0x06000330  slot 37  RVA 0x03B98250
    public virtual void OnTargetObjectWarped(UnityEngine.Transform target, UnityEngine.Vector3 positionDelta);
    // 0x06000331  slot 38  RVA 0x03B98490
    public virtual void ForceCameraPosition(UnityEngine.Vector3 pos, UnityEngine.Quaternion rot);
    // 0x06000332  slot 65535  RVA 0x03B9971C
    protected Cinemachine.CinemachineBlend CreateBlend(Cinemachine.ICinemachineCamera camA, Cinemachine.ICinemachineCamera camB, Cinemachine.CinemachineBlendDefinition blendDef, Cinemachine.CinemachineBlend activeBlend);
    // 0x06000333  slot 65535  RVA 0x03B96518
    protected Cinemachine.CameraState PullStateFromVirtualCamera(UnityEngine.Vector3 worldUp, Cinemachine.LensSettings lens);
    // 0x06000334  slot 65535  RVA 0x03B98BA4
    protected void .ctor();
    // 0x170000BB
    public T ValidatingStreamVersion { get; set; }
    // 0x170000BC
    public T FollowTargetAttachment { get; set; }
    // 0x170000BD
    public T LookAtTargetAttachment { get; set; }
    // 0x170000BE
    public FieldType Name { get; set; }
    // 0x170000BF
    public FieldType Description { get; set; }
    // 0x170000C0
    public FieldType Priority { get; set; }
    // 0x170000C1
    public ReturnType VirtualCameraGameObject { get; set; }
    // 0x170000C2
    public ReturnType IsValid { get; set; }
    // 0x170000C3
    public ReturnType State { get; set; }
    // 0x170000C4
    public T ParentCamera { get; set; }
    // 0x170000C5
    public FieldType LookAt { get; set; }
    // 0x170000C6
    public FieldType Follow { get; set; }
    // 0x170000C7
    public T PreviousStateIsValid { get; set; }
  }
}

namespace Cinemachine
{
  // token 0x02000082
  public interface ICinemachineCamera
  {
    // 0x06000335  slot 0  no body
    public virtual string get_Name();
    // 0x06000336  slot 1  no body
    public virtual int get_Priority();
    // 0x06000337  slot 2  no body
    public virtual UnityEngine.Transform get_LookAt();
    // 0x06000338  slot 3  no body
    public virtual UnityEngine.Transform get_Follow();
    // 0x06000339  slot 4  no body
    public virtual Cinemachine.CameraState get_State();
    // 0x0600033A  slot 5  no body
    public virtual UnityEngine.GameObject get_VirtualCameraGameObject();
    // 0x0600033B  slot 6  no body
    public virtual bool get_IsValid();
    // 0x0600033C  slot 7  no body
    public virtual Cinemachine.ICinemachineCamera get_ParentCamera();
    // 0x0600033D  slot 8  no body
    public virtual bool IsLiveChild(Cinemachine.ICinemachineCamera vcam, bool dominantChildOnly);
    // 0x0600033E  slot 9  no body
    public virtual void UpdateCameraState(UnityEngine.Vector3 worldUp, float deltaTime);
    // 0x0600033F  slot 10  no body
    public virtual void OnTransitionFromCamera(Cinemachine.ICinemachineCamera fromCam, UnityEngine.Vector3 worldUp, float deltaTime);
    // 0x170000C8
    public T Name { get; set; }
    // 0x170000C9
    public T Priority { get; set; }
    // 0x170000CA
    public T LookAt { get; set; }
    // 0x170000CB
    public T Follow { get; set; }
    // 0x170000CC
    public T State { get; set; }
    // 0x170000CD
    public T VirtualCameraGameObject { get; set; }
    // 0x170000CE
    public T IsValid { get; set; }
    // 0x170000CF
    public T ParentCamera { get; set; }
  }
}

namespace Cinemachine
{
  // token 0x02000083
  public sealed struct LensSettings
  {
    // 0x040002BD
    Cinemachine.LensSettings Default;
    // 0x040002BE
    float FieldOfView;
    // 0x040002BF
    float OrthographicSize;
    // 0x040002C0
    float NearClipPlane;
    // 0x040002C1
    float FarClipPlane;
    // 0x040002C2
    float Dutch;
    // 0x040002C3
    bool <Orthographic>k__BackingField;
    // 0x040002C4
    UnityEngine.Vector2 <SensorSize>k__BackingField;
    // 0x040002C5
    bool <IsPhysicalCamera>k__BackingField;
    // 0x040002C6
    UnityEngine.Vector2 LensShift;
    // 0x06000340  slot 65535  RVA 0x03B9A2C4
    public bool get_Orthographic();
    // 0x06000341  slot 65535  RVA 0x03B9A2CC
    public void set_Orthographic(bool value);
    // 0x06000342  slot 65535  RVA 0x03B9A2D8
    public UnityEngine.Vector2 get_SensorSize();
    // 0x06000343  slot 65535  RVA 0x03B9A2E0
    public void set_SensorSize(UnityEngine.Vector2 value);
    // 0x06000344  slot 65535  RVA 0x03B9A2E8
    public float get_Aspect();
    // 0x06000345  slot 65535  RVA 0x03B9A300
    public bool get_IsPhysicalCamera();
    // 0x06000346  slot 65535  RVA 0x03B9A308
    public void set_IsPhysicalCamera(bool value);
    // 0x06000347  slot 65535  RVA 0x03B9A314
    public static Cinemachine.LensSettings FromCamera(UnityEngine.Camera fromCamera);
    // 0x06000348  slot 65535  RVA 0x03B99948
    public void SnapshotCameraReadOnlyProperties(UnityEngine.Camera camera);
    // 0x06000349  slot 65535  RVA 0x03B9A460
    public void .ctor(float fov, float orthographicSize, float nearClip, float farClip, float dutch);
    // 0x0600034A  slot 65535  RVA 0x03B9A47C
    public static Cinemachine.LensSettings Lerp(Cinemachine.LensSettings lensA, Cinemachine.LensSettings lensB, float t);
    // 0x0600034B  slot 65535  RVA 0x03B96CE0
    public void Validate();
    // 0x0600034C  slot 65535  RVA 0x03B9A5D4
    private static void .cctor();
    // 0x170000D0
    public T Orthographic { get; set; }
    // 0x170000D1
    public T SensorSize { get; set; }
    // 0x170000D2
    public T Aspect { get; set; }
    // 0x170000D3
    public T IsPhysicalCamera { get; set; }
  }
}

  // token 0x02000085
  public sealed struct NoiseParams
  {
    // 0x040002C9
    float Frequency;
    // 0x040002CA
    float Amplitude;
    // 0x040002CB
    bool Constant;
    // 0x0600035A  slot 65535  RVA 0x03B9A8E8
    public float GetValueAt(float time, float timeOffset);
  }

  // token 0x02000086
  public sealed struct TransformNoiseParams
  {
    // 0x040002CC
    NoiseParams X;
    // 0x040002CD
    NoiseParams Y;
    // 0x040002CE
    NoiseParams Z;
    // 0x0600035B  slot 65535  RVA 0x03B9A720
    public UnityEngine.Vector3 GetValueAt(float time, UnityEngine.Vector3 timeOffsets);
  }

namespace Cinemachine
{
  // token 0x02000084
  public sealed class NoiseSettings : Cinemachine.SignalSourceAsset
  {
    // 0x040002C7
    TransformNoiseParams[] PositionNoise;
    // 0x040002C8
    TransformNoiseParams[] OrientationNoise;
    // 0x0600034D  slot 65535  RVA 0x03B9A644
    public static UnityEngine.Vector3 GetCombinedFilterResults(TransformNoiseParams[] noiseParams, float time, UnityEngine.Vector3 timeOffsets);
    // 0x0600034E  slot 5  RVA 0x03B9A790
    public virtual float get_SignalDuration();
    // 0x0600034F  slot 6  RVA 0x03B9A798
    public virtual void GetSignal(float timeSinceSignalStart, UnityEngine.Vector3 pos, UnityEngine.Quaternion rot);
    // 0x06000350  slot 65535  RVA 0x03B9A848
    public static float GetFilterResultX(TransformNoiseParams[] noiseParams, float time, float timeOffset);
    // 0x06000351  slot 65535  RVA 0x03B9A958
    public static float GetFilterResultY(TransformNoiseParams[] noiseParams, float time, float timeOffset);
    // 0x06000352  slot 65535  RVA 0x03B9A9F8
    public static float GetFilterResultZ(TransformNoiseParams[] noiseParams, float time, float timeOffset);
    // 0x06000353  slot 7  RVA 0x03B9AA98
    public virtual float GetSignalX(float timeSinceSignalStart);
    // 0x06000354  slot 8  RVA 0x03B9AAA4
    public virtual float GetSignalY(float timeSinceSignalStart);
    // 0x06000355  slot 9  RVA 0x03B9AAB0
    public virtual float GetSignalZ(float timeSinceSignalStart);
    // 0x06000356  slot 10  RVA 0x03B9AABC
    public virtual float GetSignalPitch(float timeSinceSignalStart);
    // 0x06000357  slot 11  RVA 0x03B9AAC8
    public virtual float GetSignalYaw(float timeSinceSignalStart);
    // 0x06000358  slot 12  RVA 0x03B9AAD4
    public virtual float GetSignalRoll(float timeSinceSignalStart);
    // 0x06000359  slot 65535  RVA 0x03B9AAE0
    public void .ctor();
    // 0x170000D4
    public T SignalDuration { get; set; }
  }
}

namespace Cinemachine
{
  // token 0x02000087
  public sealed interface RuntimeUtility
  {
    // 0x040002CF
    UnityEngine.RaycastHit[] s_HitBuffer;
    // 0x040002D0
    int[] s_PenetrationIndexBuffer;
    // 0x040002D1
    UnityEngine.SphereCollider s_ScratchCollider;
    // 0x040002D2
    UnityEngine.GameObject s_ScratchColliderGameObject;
    // 0x0600035C  slot 65535  RVA 0x03B8F940
    public static void DestroyObject(UnityEngine.Object obj);
    // 0x0600035D  slot 65535  RVA 0x03B972F4
    public static bool IsPrefab(UnityEngine.GameObject gameObject);
    // 0x0600035E  slot 65535  RVA 0x03B9AD20
    public static bool RaycastIgnoreTag(UnityEngine.Ray ray, UnityEngine.RaycastHit hitInfo, float rayLength, int layerMask, string ignoreTag);
    // 0x0600035F  slot 65535  RVA 0x03B9B040
    public static bool SphereCastIgnoreTag(UnityEngine.Vector3 rayStart, float radius, UnityEngine.Vector3 dir, UnityEngine.RaycastHit hitInfo, float rayLength, int layerMask, string ignoreTag);
    // 0x06000360  slot 65535  RVA 0x03B9B7D4
    internal static UnityEngine.SphereCollider GetScratchCollider();
    // 0x06000361  slot 65535  RVA 0x03B9BA10
    internal static void DestroyScratchCollider();
    // 0x06000362  slot 65535  RVA 0x03B9BB6C
    private static void .cctor();
  }
}

namespace Cinemachine
{
  // token 0x02000088
  public interface ISignalSource6D
  {
    // 0x06000363  slot 0  no body
    public virtual void GetSignal(float timeSinceSignalStart, UnityEngine.Vector3 pos, UnityEngine.Quaternion rot);
  }
}

namespace Cinemachine
{
  // token 0x02000089
  public interface SignalSourceAsset : UnityEngine.ScriptableObject
  {
    // 0x06000364  slot 5  no body
    public virtual float get_SignalDuration();
    // 0x06000365  slot 6  no body
    public virtual void GetSignal(float timeSinceSignalStart, UnityEngine.Vector3 pos, UnityEngine.Quaternion rot);
    // 0x06000366  slot 7  no body
    public virtual float GetSignalX(float timeSinceSignalStart);
    // 0x06000367  slot 8  no body
    public virtual float GetSignalY(float timeSinceSignalStart);
    // 0x06000368  slot 9  no body
    public virtual float GetSignalZ(float timeSinceSignalStart);
    // 0x06000369  slot 10  no body
    public virtual float GetSignalPitch(float timeSinceSignalStart);
    // 0x0600036A  slot 11  no body
    public virtual float GetSignalYaw(float timeSinceSignalStart);
    // 0x0600036B  slot 12  no body
    public virtual float GetSignalRoll(float timeSinceSignalStart);
    // 0x0600036C  slot 65535  RVA 0x03B9AB4C
    protected void .ctor();
    // 0x170000D5
    public T SignalDuration { get; set; }
  }
}

  // token 0x0200008B
  public sealed enum Mode
  {
    // 0x040002DA
    int value__;
    // 0x040002DB
    Mode Disabled;
    // 0x040002DC
    Mode Record;
    // 0x040002DD
    Mode Playback;
  }

  // token 0x0200008D
  public sealed struct Item
  {
    // 0x040002E1
    UnityEngine.Vector3 Pos;
    // 0x040002E2
    UnityEngine.Quaternion Rot;
    // 0x06000379  slot 65535  RVA 0x03BA1EF8
    public static Item Lerp(Item a, Item b, float t);
    // 0x0600037A  slot 65535  RVA 0x03BA1EC4
    public static Item get_Empty();
    // 0x170000DC
    public T Empty { get; set; }
  }

  // token 0x0200008C
  private class CacheCurve
  {
    // 0x040002DE
    float StartTime;
    // 0x040002DF
    float StepSize;
    // 0x040002E0
    System.Collections.Generic.List<Item> m_Cache;
    // 0x06000378  slot 65535  RVA 0x03B9D1AC
    public Item Evaluate(float time);
  }

  // token 0x0200008F
  private sealed struct RecordingItem
  {
    // 0x040002E5
    float Time;
    // 0x040002E6
    bool IsCut;
    // 0x040002E7
    Item Item;
  }

  // token 0x0200008E
  private class CacheEntry
  {
    // 0x040002E3
    CacheCurve Curve;
    // 0x040002E4
    System.Collections.Generic.List<RecordingItem> RawItems;
    // 0x0600037B  slot 65535  RVA 0x03B9CED8
    public void AddRawItem(float time, bool isCut, UnityEngine.Transform target);
    // 0x0600037C  slot 65535  RVA 0x03B9CE60
    public void .ctor();
  }

  // token 0x02000090
  public sealed struct TimeRange
  {
    // 0x040002E8
    float Start;
    // 0x040002E9
    float End;
    // 0x0600037D  slot 65535  RVA 0x03B9CE50
    public bool get_IsEmpty();
    // 0x0600037E  slot 65535  RVA 0x03B9CCC4
    public bool Contains(float time);
    // 0x0600037F  slot 65535  RVA 0x03B9CE3C
    public static TimeRange get_Empty();
    // 0x06000380  slot 65535  RVA 0x03B9D154
    public void Include(float time);
    // 0x170000DD
    public T IsEmpty { get; set; }
    // 0x170000DE
    public T Empty { get; set; }
  }

namespace Cinemachine
{
  // token 0x0200008A
  internal class TargetPositionCache
  {
    // 0x040002D3
    bool <UseCache>k__BackingField;
    // 0x040002D4
    Mode m_CacheMode;
    // 0x040002D5
    float <CurrentTime>k__BackingField;
    // 0x040002D6
    int <CurrentFrame>k__BackingField;
    // 0x040002D7
    bool <IsCameraCut>k__BackingField;
    // 0x040002D8
    System.Collections.Generic.Dictionary<UnityEngine.Transform, CacheEntry> m_Cache;
    // 0x040002D9
    TimeRange m_CacheTimeRange;
    // 0x0600036D  slot 65535  RVA 0x03B9CA0C
    public static bool get_UseCache();
    // 0x0600036E  slot 65535  RVA 0x03B9CA58
    public static Mode get_CacheMode();
    // 0x0600036F  slot 65535  RVA 0x03B9CAA4
    public static float get_CurrentTime();
    // 0x06000370  slot 65535  RVA 0x03B9CAF0
    public static void set_CurrentTime(float value);
    // 0x06000371  slot 65535  RVA 0x03B9CB48
    public static void set_CurrentFrame(int value);
    // 0x06000372  slot 65535  RVA 0x03B9CB98
    public static bool get_IsCameraCut();
    // 0x06000373  slot 65535  RVA 0x03B9CBE4
    public static void set_IsCameraCut(bool value);
    // 0x06000374  slot 65535  RVA 0x03B9CC38
    public static bool get_HasHurrentTime();
    // 0x06000375  slot 65535  RVA 0x03B9CCE8
    public static void ClearCache();
    // 0x06000376  slot 65535  RVA 0x03B90B50
    public static UnityEngine.Vector3 GetTargetPosition(UnityEngine.Transform target);
    // 0x06000377  slot 65535  RVA 0x03B91528
    public static UnityEngine.Quaternion GetTargetRotation(UnityEngine.Transform target);
    // 0x170000D6
    public T UseCache { get; set; }
    // 0x170000D7
    public T CacheMode { get; set; }
    // 0x170000D8
    public T CurrentTime { get; set; }
    // 0x170000D9
    public void CurrentFrame { get; set; }
    // 0x170000DA
    public T IsCameraCut { get; set; }
    // 0x170000DB
    public T HasHurrentTime { get; set; }
  }
}

  // token 0x02000092
  public sealed enum UpdateClock
  {
    // 0x040002ED
    int value__;
    // 0x040002EE
    UpdateClock Fixed;
    // 0x040002EF
    UpdateClock Late;
  }

  // token 0x02000093
  private class UpdateStatus
  {
    // 0x040002F0
    int windowStart;
    // 0x040002F1
    int numWindowLateUpdateMoves;
    // 0x040002F2
    int numWindowFixedUpdateMoves;
    // 0x040002F3
    int numWindows;
    // 0x040002F4
    int lastFrameUpdated;
    // 0x040002F5
    UnityEngine.Matrix4x4 lastPos;
    // 0x040002F6
    UpdateClock <PreferredUpdate>k__BackingField;
    // 0x06000387  slot 65535  RVA 0x03BA1F7C
    public UpdateClock get_PreferredUpdate();
    // 0x06000388  slot 65535  RVA 0x03BA1F84
    private void set_PreferredUpdate(UpdateClock value);
    // 0x06000389  slot 65535  RVA 0x03B9E3B8
    public void .ctor(int currentFrame, UnityEngine.Matrix4x4 pos);
    // 0x0600038A  slot 65535  RVA 0x03B9E0B0
    public void OnUpdate(int currentFrame, UpdateClock currentClock, UnityEngine.Matrix4x4 pos);
    // 0x170000DF
    public T PreferredUpdate { get; set; }
  }

namespace Cinemachine
{
  // token 0x02000091
  internal class UpdateTracker
  {
    // 0x040002EA
    System.Collections.Generic.Dictionary<UnityEngine.Transform, UpdateStatus> mUpdateStatus;
    // 0x040002EB
    System.Collections.Generic.List<UnityEngine.Transform> sToDelete;
    // 0x040002EC
    float mLastUpdateTime;
    // 0x06000381  slot 65535  RVA 0x03B9DD04
    private static void InitializeModule();
    // 0x06000382  slot 65535  RVA 0x03B9DD88
    private static void UpdateTargets(UpdateClock currentClock);
    // 0x06000383  slot 65535  RVA 0x03B9E1CC
    public static UpdateClock GetPreferredUpdate(UnityEngine.Transform target);
    // 0x06000384  slot 65535  RVA 0x03B9E41C
    public static void OnUpdate(UpdateClock currentClock);
    // 0x06000385  slot 65535  RVA 0x03B9E504
    public void .ctor();
    // 0x06000386  slot 65535  RVA 0x03B9E50C
    private static void .cctor();
  }
}

namespace Cinemachine
{
  // token 0x02000094
  public class CinemachineInputProvider : UnityEngine.MonoBehaviour
  {
    // 0x0600038B  slot 65535  RVA 0x041FA744
    public void .ctor();
  }
}

  // token 0x02000097
  public sealed enum Mode
  {
    // 0x04000305
    int value__;
    // 0x04000306
    Mode Custom;
    // 0x04000307
    Mode PriorityBoost;
    // 0x04000308
    Mode Activate;
    // 0x04000309
    Mode Deactivate;
    // 0x0400030A
    Mode Enable;
    // 0x0400030B
    Mode Disable;
    // 0x0400030C
    Mode Play;
    // 0x0400030D
    Mode Stop;
  }

  // token 0x02000098
  public class TriggerEvent : UnityEngine.Events.UnityEvent
  {
    // 0x0600039B  slot 65535  RVA 0x03BA1CD8
    public void .ctor();
  }

  // token 0x02000099
  public sealed enum TimeMode
  {
    // 0x0400030E
    int value__;
    // 0x0400030F
    TimeMode FromStart;
    // 0x04000310
    TimeMode FromEnd;
    // 0x04000311
    TimeMode BeforeNow;
    // 0x04000312
    TimeMode AfterNow;
  }

  // token 0x02000096
  public sealed struct ActionSettings
  {
    // 0x040002FF
    Mode m_Action;
    // 0x04000300
    UnityEngine.Object m_Target;
    // 0x04000301
    int m_BoostAmount;
    // 0x04000302
    float m_StartTime;
    // 0x04000303
    TimeMode m_Mode;
    // 0x04000304
    TriggerEvent m_Event;
    // 0x06000399  slot 65535  RVA 0x03B94EB4
    public void .ctor(Mode action);
    // 0x0600039A  slot 65535  RVA 0x03B945C8
    public void Invoke();
  }

namespace Cinemachine
{
  // token 0x02000095
  public class CinemachineTriggerAction : UnityEngine.MonoBehaviour
  {
    // 0x040002F7
    UnityEngine.LayerMask m_LayerMask;
    // 0x040002F8
    string m_WithTag;
    // 0x040002F9
    string m_WithoutTag;
    // 0x040002FA
    int m_SkipFirst;
    // 0x040002FB
    bool m_Repeating;
    // 0x040002FC
    ActionSettings m_OnObjectEnter;
    // 0x040002FD
    ActionSettings m_OnObjectExit;
    // 0x040002FE
    System.Collections.Generic.HashSet<UnityEngine.GameObject> m_ActiveTriggerObjects;
    // 0x0600038C  slot 65535  RVA 0x03B94468
    private bool Filter(UnityEngine.GameObject other);
    // 0x0600038D  slot 65535  RVA 0x03B94520
    private void InternalDoTriggerEnter(UnityEngine.GameObject other);
    // 0x0600038E  slot 65535  RVA 0x03B94B10
    private void InternalDoTriggerExit(UnityEngine.GameObject other);
    // 0x0600038F  slot 65535  RVA 0x03B94BC8
    private void OnTriggerEnter(UnityEngine.Collider other);
    // 0x06000390  slot 65535  RVA 0x03B94C00
    private void OnTriggerExit(UnityEngine.Collider other);
    // 0x06000391  slot 65535  RVA 0x03B94C38
    private void OnCollisionEnter(UnityEngine.Collision other);
    // 0x06000392  slot 65535  RVA 0x03B94C70
    private void OnCollisionExit(UnityEngine.Collision other);
    // 0x06000393  slot 65535  RVA 0x03B94CA8
    private void OnTriggerEnter2D(UnityEngine.Collider2D other);
    // 0x06000394  slot 65535  RVA 0x03B94CE0
    private void OnTriggerExit2D(UnityEngine.Collider2D other);
    // 0x06000395  slot 65535  RVA 0x03B94D18
    private void OnCollisionEnter2D(UnityEngine.Collision2D other);
    // 0x06000396  slot 65535  RVA 0x03B94D50
    private void OnCollisionExit2D(UnityEngine.Collision2D other);
    // 0x06000397  slot 65535  RVA 0x03B94D88
    private void OnEnable();
    // 0x06000398  slot 65535  RVA 0x03B94D8C
    public void .ctor();
  }
}

namespace Cinemachine
{
  // token 0x0200009A
  public class GroupWeightManipulator : UnityEngine.MonoBehaviour
  {
    // 0x04000313
    float m_Weight0;
    // 0x04000314
    float m_Weight1;
    // 0x04000315
    float m_Weight2;
    // 0x04000316
    float m_Weight3;
    // 0x04000317
    float m_Weight4;
    // 0x04000318
    float m_Weight5;
    // 0x04000319
    float m_Weight6;
    // 0x0400031A
    float m_Weight7;
    // 0x0400031B
    Cinemachine.CinemachineTargetGroup m_group;
    // 0x0600039C  slot 65535  RVA 0x03B99A74
    private void Start();
    // 0x0600039D  slot 65535  RVA 0x03B99AC8
    private void OnValidate();
    // 0x0600039E  slot 65535  RVA 0x03B99B84
    private void Update();
    // 0x0600039F  slot 65535  RVA 0x03B99C08
    private void UpdateWeights();
    // 0x060003A0  slot 65535  RVA 0x03B99CA0
    public void .ctor();
  }
}

namespace Cinemachine
{
  // token 0x0200009B
  public class CinemachineCollisionImpulseSource : Cinemachine.CinemachineImpulseSource
  {
    // 0x0400031C
    UnityEngine.LayerMask m_LayerMask;
    // 0x0400031D
    string m_IgnoreTag;
    // 0x0400031E
    bool m_UseImpactDirection;
    // 0x0400031F
    bool m_ScaleImpactWithMass;
    // 0x04000320
    bool m_ScaleImpactWithSpeed;
    // 0x04000321
    UnityEngine.Rigidbody mRigidBody;
    // 0x04000322
    UnityEngine.Rigidbody2D mRigidBody2D;
    // 0x060003A1  slot 65535  RVA 0x041935C8
    private void Start();
    // 0x060003A2  slot 65535  RVA 0x04193640
    private void OnEnable();
    // 0x060003A3  slot 65535  RVA 0x04193644
    private void OnCollisionEnter(UnityEngine.Collision c);
    // 0x060003A4  slot 65535  RVA 0x04193834
    private void OnTriggerEnter(UnityEngine.Collider c);
    // 0x060003A5  slot 65535  RVA 0x04193864
    private float GetMassAndVelocity(UnityEngine.Collider other, UnityEngine.Vector3 vel);
    // 0x060003A6  slot 65535  RVA 0x04193698
    private void GenerateImpactEvent(UnityEngine.Collider other, UnityEngine.Vector3 vel);
    // 0x060003A7  slot 65535  RVA 0x04193A70
    private void OnCollisionEnter2D(UnityEngine.Collision2D c);
    // 0x060003A8  slot 65535  RVA 0x04193C64
    private void OnTriggerEnter2D(UnityEngine.Collider2D c);
    // 0x060003A9  slot 65535  RVA 0x04193C94
    private float GetMassAndVelocity2D(UnityEngine.Collider2D other2d, UnityEngine.Vector3 vel);
    // 0x060003AA  slot 65535  RVA 0x04193AC8
    private void GenerateImpactEvent2D(UnityEngine.Collider2D other2d, UnityEngine.Vector3 vel);
    // 0x060003AB  slot 65535  RVA 0x04193EA0
    public void .ctor();
  }
}

namespace Cinemachine
{
  // token 0x0200009C
  public class CinemachineFixedSignal : Cinemachine.SignalSourceAsset
  {
    // 0x04000323
    UnityEngine.AnimationCurve m_XCurve;
    // 0x04000324
    UnityEngine.AnimationCurve m_YCurve;
    // 0x04000325
    UnityEngine.AnimationCurve m_ZCurve;
    // 0x060003AC  slot 5  RVA 0x041F1F00
    public virtual float get_SignalDuration();
    // 0x060003AD  slot 65535  RVA 0x041F1F60
    private float AxisDuration(UnityEngine.AnimationCurve axis);
    // 0x060003AE  slot 6  RVA 0x041F202C
    public virtual void GetSignal(float timeSinceSignalStart, UnityEngine.Vector3 pos, UnityEngine.Quaternion rot);
    // 0x060003AF  slot 65535  RVA 0x041F20B0
    private float AxisValue(UnityEngine.AnimationCurve axis, float time);
    // 0x060003B0  slot 7  RVA 0x041F210C
    public virtual float GetSignalX(float timeSinceSignalStart);
    // 0x060003B1  slot 8  RVA 0x041F2114
    public virtual float GetSignalY(float timeSinceSignalStart);
    // 0x060003B2  slot 9  RVA 0x041F211C
    public virtual float GetSignalZ(float timeSinceSignalStart);
    // 0x060003B3  slot 10  RVA 0x041F2124
    public virtual float GetSignalPitch(float timeSinceSignalStart);
    // 0x060003B4  slot 11  RVA 0x041F212C
    public virtual float GetSignalYaw(float timeSinceSignalStart);
    // 0x060003B5  slot 12  RVA 0x041F2134
    public virtual float GetSignalRoll(float timeSinceSignalStart);
    // 0x060003B6  slot 65535  RVA 0x041F213C
    public void .ctor();
    // 0x170000E0
    public T SignalDuration { get; set; }
  }
}

namespace Cinemachine
{
  // token 0x0200009D
  public sealed class CinemachineImpulseDefinitionPropertyAttribute : UnityEngine.PropertyAttribute
  {
    // 0x060003B7  slot 65535  RVA 0x041F9CB0
    public void .ctor();
  }
}

  // token 0x0200009F
  public sealed enum RepeatMode
  {
    // 0x04000332
    int value__;
    // 0x04000333
    RepeatMode Stretch;
    // 0x04000334
    RepeatMode Loop;
  }

  // token 0x020000A0
  private class SignalSource
  {
    // 0x04000335
    Cinemachine.CinemachineImpulseDefinition m_Def;
    // 0x04000336
    UnityEngine.Vector3 m_Velocity;
    // 0x04000337
    float m_StartTimeOffset;
    // 0x04000338
    Cinemachine.CinemachineImpulseInstanceData m_InstanceData;
    // 0x060003BD  slot 65535  RVA 0x03BA0844
    public void .ctor(Cinemachine.CinemachineImpulseDefinition def, UnityEngine.Vector3 velocity);
    // 0x060003BE  slot 5  RVA 0x03BA0918
    public virtual sealed float get_SignalDuration();
    // 0x060003BF  slot 4  RVA 0x03BA0944
    public virtual sealed void GetSignal(float timeSinceSignalStart, UnityEngine.Vector3 pos, UnityEngine.Quaternion rot);
    // 0x060003C0  slot 65535  RVA 0x03BA0B94
    public float CalcAxisSignal(EAxis axis, float time, float timeSinceSignalStart);
    // 0x170000E1
    public T SignalDuration { get; set; }
  }

namespace Cinemachine
{
  // token 0x0200009E
  public class CinemachineImpulseDefinition
  {
    // 0x04000326
    int m_ImpulseChannel;
    // 0x04000327
    Cinemachine.SignalSourceAsset m_RawSignal;
    // 0x04000328
    float m_AmplitudeGain;
    // 0x04000329
    float m_FrequencyGain;
    // 0x0400032A
    RepeatMode m_RepeatMode;
    // 0x0400032B
    bool m_Randomize;
    // 0x0400032C
    EnvelopeDefinition m_TimeEnvelope;
    // 0x0400032D
    float m_ImpactRadius;
    // 0x0400032E
    DirectionMode m_DirectionMode;
    // 0x0400032F
    DissipationMode m_DissipationMode;
    // 0x04000330
    float m_DissipationDistance;
    // 0x04000331
    float m_PropagationSpeed;
    // 0x060003B8  slot 65535  RVA 0x041F9434
    public void OnValidate();
    // 0x060003B9  slot 65535  RVA 0x041F9498
    public void CreateEvent(UnityEngine.Vector3 position, UnityEngine.Vector3 velocity);
    // 0x060003BA  slot 65535  RVA 0x041F986C
    public void CreateEvent(UnityEngine.Vector3 position, UnityEngine.Vector3 velocity, Cinemachine.CinemachineImpulseInstanceData instanceData, string tag);
    // 0x060003BB  slot 65535  RVA 0x041F95E0
    public ImpulseEvent CreateAndReturnEvent(UnityEngine.Vector3 position, UnityEngine.Vector3 velocity, Cinemachine.CinemachineImpulseInstanceData instanceData, string tag);
    // 0x060003BC  slot 65535  RVA 0x041F9C34
    public void .ctor();
  }
}

  // token 0x020000A2
  public sealed enum EAxis
  {
    // 0x0400033D
    int value__;
    // 0x0400033E
    EAxis POS_X;
    // 0x0400033F
    EAxis POS_Y;
    // 0x04000340
    EAxis POS_Z;
    // 0x04000341
    EAxis ROT_PITCH;
    // 0x04000342
    EAxis ROT_YAW;
    // 0x04000343
    EAxis ROT_ROLL;
  }

  // token 0x020000A3
  public sealed struct AxisData
  {
    // 0x04000344
    float amplitude;
    // 0x04000345
    float frequency;
    // 0x04000346
    float decayTime;
    // 0x060003C3  slot 65535  RVA 0x03BA0D4C
    public static AxisData get_Default();
    // 0x170000E3
    public T Default { get; set; }
  }

namespace Cinemachine
{
  // token 0x020000A1
  public sealed struct CinemachineImpulseInstanceData
  {
    // 0x04000339
    AxisData xData;
    // 0x0400033A
    AxisData yData;
    // 0x0400033B
    AxisData zData;
    // 0x0400033C
    AxisData rollData;
    // 0x060003C1  slot 65535  RVA 0x041F9A10
    public float GetMaxDecayTime();
    // 0x060003C2  slot 65535  RVA 0x041F9544
    public static Cinemachine.CinemachineImpulseInstanceData get_Default();
    // 0x170000E2
    public T Default { get; set; }
  }
}

namespace Cinemachine
{
  // token 0x020000A4
  public class CinemachineImpulseListener : Cinemachine.CinemachineExtension
  {
    // 0x04000347
    int m_ChannelMask;
    // 0x04000348
    float m_Gain;
    // 0x04000349
    bool m_Use2DDistance;
    // 0x060003C4  slot 9  RVA 0x041F9CC0
    protected virtual void PostPipelineStageCallback(Cinemachine.CinemachineVirtualCameraBase vcam, Stage stage, Cinemachine.CameraState state, float deltaTime);
    // 0x060003C5  slot 65535  RVA 0x041FA0E0
    public void .ctor();
  }
}

namespace Cinemachine
{
  // token 0x020000A5
  public sealed class CinemachineImpulseEnvelopePropertyAttribute : UnityEngine.PropertyAttribute
  {
    // 0x060003C6  slot 65535  RVA 0x041F9CB8
    public void .ctor();
  }
}

namespace Cinemachine
{
  // token 0x020000A6
  public sealed class CinemachineImpulseChannelPropertyAttribute : UnityEngine.PropertyAttribute
  {
    // 0x060003C7  slot 65535  RVA 0x041F942C
    public void .ctor();
  }
}

  // token 0x020000A8
  public sealed struct EnvelopeDefinition
  {
    // 0x0400034F
    UnityEngine.AnimationCurve m_AttackShape;
    // 0x04000350
    UnityEngine.AnimationCurve m_DecayShape;
    // 0x04000351
    float m_AttackTime;
    // 0x04000352
    float m_SustainTime;
    // 0x04000353
    float m_DecayTime;
    // 0x04000354
    bool m_ScaleWithImpact;
    // 0x04000355
    bool m_HoldForever;
    // 0x060003D3  slot 65535  RVA 0x03BA0D5C
    public static EnvelopeDefinition Default();
    // 0x060003D4  slot 65535  RVA 0x03BA0B70
    public float get_Duration();
    // 0x060003D5  slot 65535  RVA 0x03BA0D84
    public float GetValueAt(float offset);
    // 0x060003D6  slot 65535  RVA 0x03BA0F0C
    public void Clear();
    // 0x060003D7  slot 65535  RVA 0x03BA0F1C
    public void Validate();
    // 0x170000E7
    public T Duration { get; set; }
  }

  // token 0x020000AA
  public sealed enum DirectionMode
  {
    // 0x04000361
    int value__;
    // 0x04000362
    DirectionMode Fixed;
    // 0x04000363
    DirectionMode RotateTowardSource;
  }

  // token 0x020000AB
  public sealed enum DissipationMode
  {
    // 0x04000364
    int value__;
    // 0x04000365
    DissipationMode LinearDecay;
    // 0x04000366
    DissipationMode SoftDecay;
    // 0x04000367
    DissipationMode ExponentialDecay;
  }

  // token 0x020000A9
  public class ImpulseEvent
  {
    // 0x04000356
    string m_Tag;
    // 0x04000357
    float m_StartTime;
    // 0x04000358
    EnvelopeDefinition m_Envelope;
    // 0x04000359
    Cinemachine.ISignalSource6D m_SignalSource;
    // 0x0400035A
    UnityEngine.Vector3 m_Position;
    // 0x0400035B
    float m_Radius;
    // 0x0400035C
    DirectionMode m_DirectionMode;
    // 0x0400035D
    int m_Channel;
    // 0x0400035E
    DissipationMode m_DissipationMode;
    // 0x0400035F
    float m_DissipationDistance;
    // 0x04000360
    float m_PropagationSpeed;
    // 0x060003D8  slot 65535  RVA 0x03BA0F74
    public bool get_Expired();
    // 0x060003D9  slot 65535  RVA 0x03BA1060
    public float DistanceDecay(float distance);
    // 0x060003DA  slot 65535  RVA 0x03BA1164
    public bool GetDecayedSignal(UnityEngine.Vector3 listenerPosition, bool use2D, UnityEngine.Vector3 pos, UnityEngine.Quaternion rot);
    // 0x060003DB  slot 65535  RVA 0x03BA14B8
    public void Clear();
    // 0x060003DC  slot 65535  RVA 0x03BA1510
    internal void .ctor();
    // 0x170000E8
    public T Expired { get; set; }
  }

namespace Cinemachine
{
  // token 0x020000A7
  public class CinemachineImpulseManager
  {
    // 0x0400034A
    Cinemachine.CinemachineImpulseManager sInstance;
    // 0x0400034B
    float Epsilon;
    // 0x0400034C
    System.Collections.Generic.List<ImpulseEvent> m_ExpiredEvents;
    // 0x0400034D
    System.Collections.Generic.List<ImpulseEvent> m_ActiveEvents;
    // 0x0400034E
    bool <IgnoreTimeScale>k__BackingField;
    // 0x060003C8  slot 65535  RVA 0x041FA0F4
    private void .ctor();
    // 0x060003C9  slot 65535  RVA 0x041F989C
    public static Cinemachine.CinemachineImpulseManager get_Instance();
    // 0x060003CA  slot 65535  RVA 0x041FA0FC
    private static void InitializeModule();
    // 0x060003CB  slot 65535  RVA 0x041F9E28
    public bool GetImpulseAt(UnityEngine.Vector3 listenerLocation, bool distance2D, int channelMask, UnityEngine.Vector3 pos, UnityEngine.Quaternion rot);
    // 0x060003CC  slot 65535  RVA 0x041FA268
    public bool get_IgnoreTimeScale();
    // 0x060003CD  slot 65535  RVA 0x041FA270
    public void set_IgnoreTimeScale(bool value);
    // 0x060003CE  slot 65535  RVA 0x041FA27C
    public float get_CurrentTime();
    // 0x060003CF  slot 65535  RVA 0x041F995C
    public ImpulseEvent NewImpulseEvent();
    // 0x060003D0  slot 65535  RVA 0x041F9AB8
    public void AddImpulseEvent(ImpulseEvent e);
    // 0x060003D1  slot 65535  RVA 0x041FA19C
    public void Clear();
    // 0x060003D2  slot 65535  RVA 0x041FA2F4
    private static void .cctor();
    // 0x170000E4
    public T Instance { get; set; }
    // 0x170000E5
    public T IgnoreTimeScale { get; set; }
    // 0x170000E6
    public T CurrentTime { get; set; }
  }
}

namespace Cinemachine
{
  // token 0x020000AC
  public class CinemachineImpulseSource : UnityEngine.MonoBehaviour
  {
    // 0x04000368
    Cinemachine.CinemachineImpulseDefinition m_ImpulseDefinition;
    // 0x060003DD  slot 65535  RVA 0x041FA2F8
    private void OnValidate();
    // 0x060003DE  slot 65535  RVA 0x041FA310
    public void GenerateImpulseAt(UnityEngine.Vector3 position, UnityEngine.Vector3 velocity);
    // 0x060003DF  slot 65535  RVA 0x041FA320
    public void GenerateImpulse(UnityEngine.Vector3 velocity);
    // 0x060003E0  slot 65535  RVA 0x041FA398
    public void GenerateImpulse(float force);
    // 0x060003E1  slot 65535  RVA 0x041FA3FC
    public void GenerateImpulse();
    // 0x060003E2  slot 65535  RVA 0x041FA424
    public void .ctor();
  }
}

namespace Cinemachine
{
  // token 0x020000AD
  public class CinemachineIndependentImpulseListener : UnityEngine.MonoBehaviour
  {
    // 0x04000369
    UnityEngine.Vector3 impulsePosLastFrame;
    // 0x0400036A
    UnityEngine.Quaternion impulseRotLastFrame;
    // 0x0400036B
    int m_ChannelMask;
    // 0x0400036C
    float m_Gain;
    // 0x0400036D
    bool m_Use2DDistance;
    // 0x060003E3  slot 65535  RVA 0x041FA484
    private void Reset();
    // 0x060003E4  slot 65535  RVA 0x041FA498
    private void OnEnable();
    // 0x060003E5  slot 65535  RVA 0x041FA4D4
    private void Update();
    // 0x060003E6  slot 65535  RVA 0x041FA5BC
    private void LateUpdate();
    // 0x060003E7  slot 65535  RVA 0x041FA73C
    public void .ctor();
  }
}

namespace Cinemachine.PostFX
{
  // token 0x020000AE
  public class CinemachinePostProcessing : Cinemachine.CinemachineExtension
  {
    // 0x060003E8  slot 9  RVA 0x041FF0D4
    protected virtual void PostPipelineStageCallback(Cinemachine.CinemachineVirtualCameraBase vcam, Stage stage, Cinemachine.CameraState state, float deltaTime);
    // 0x060003E9  slot 65535  RVA 0x041FF0D8
    public void .ctor();
  }
}

namespace Cinemachine.PostFX
{
  // token 0x020000AF
  public class CinemachineVolumeSettings : UnityEngine.MonoBehaviour
  {
    // 0x060003EA  slot 65535  RVA 0x03B99A30
    public void .ctor();
  }
}

  // token 0x020000B1
  public sealed class OnGUIDelegate : System.MulticastDelegate
  {
    // 0x060003EF  slot 65535  RVA 0x03B9FD2C
    public void .ctor(object object, System.IntPtr method);
    // 0x060003F0  slot 13  RVA 0x03B9FD8C
    public virtual void Invoke();
    // 0x060003F1  slot 14  RVA 0x03B9FF98
    public virtual System.IAsyncResult BeginInvoke(System.AsyncCallback callback, object object);
    // 0x060003F2  slot 15  RVA 0x03B9FFC4
    public virtual void EndInvoke(System.IAsyncResult result);
  }

namespace Cinemachine.Utility
{
  // token 0x020000B0
  public class CinemachineDebug
  {
    // 0x0400036E
    System.Collections.Generic.HashSet<UnityEngine.Object> mClients;
    // 0x0400036F
    OnGUIDelegate OnGUIHandlers;
    // 0x04000370
    System.Collections.Generic.List<System.Text.StringBuilder> mAvailableStringBuilders;
    // 0x060003EB  slot 65535  RVA 0x041F0FD4
    public static void ReleaseScreenPos(UnityEngine.Object client);
    // 0x060003EC  slot 65535  RVA 0x041F1088
    public static UnityEngine.Rect GetScreenPos(UnityEngine.Object client, string text, UnityEngine.GUIStyle style);
    // 0x060003ED  slot 65535  RVA 0x041F1350
    public static System.Text.StringBuilder SBFromPool();
    // 0x060003EE  slot 65535  RVA 0x041F1434
    public static void ReturnToPool(System.Text.StringBuilder sb);
  }
}

namespace Cinemachine.Utility
{
  // token 0x020000B2
  public class PositionPredictor
  {
    // 0x04000371
    UnityEngine.Vector3 m_Velocity;
    // 0x04000372
    UnityEngine.Vector3 m_SmoothDampVelocity;
    // 0x04000373
    UnityEngine.Vector3 m_Pos;
    // 0x04000374
    bool m_HavePos;
    // 0x04000375
    float <Smoothing>k__BackingField;
    // 0x060003F3  slot 65535  RVA 0x03B9AB64
    public float get_Smoothing();
    // 0x060003F4  slot 65535  RVA 0x03B9AB6C
    public void set_Smoothing(float value);
    // 0x060003F5  slot 65535  RVA 0x03B9AB74
    public void ApplyTransformDelta(UnityEngine.Vector3 positionDelta);
    // 0x060003F6  slot 65535  RVA 0x03B9AB94
    public void Reset();
    // 0x060003F7  slot 65535  RVA 0x03B9ABD4
    public void AddPosition(UnityEngine.Vector3 pos, float deltaTime, float lookaheadTime);
    // 0x060003F8  slot 65535  RVA 0x03B9ACFC
    public UnityEngine.Vector3 PredictPositionDelta(float lookaheadTime);
    // 0x060003F9  slot 65535  RVA 0x03B9AD18
    public void .ctor();
    // 0x170000E9
    public T Smoothing { get; set; }
  }
}

namespace Cinemachine.Utility
{
  // token 0x020000B3
  public sealed interface Damper
  {
    // 0x060003FA  slot 65535  RVA 0x03B92964
    public static float Damp(float initial, float dampTime, float deltaTime);
    // 0x060003FB  slot 65535  RVA 0x03B92C90
    public static UnityEngine.Vector3 Damp(UnityEngine.Vector3 initial, UnityEngine.Vector3 dampTime, float deltaTime);
    // 0x060003FC  slot 65535  RVA 0x03B929D0
    public static UnityEngine.Vector3 Damp(UnityEngine.Vector3 initial, float dampTime, float deltaTime);
  }
}

  // token 0x020000B5
  private sealed struct Item
  {
    // 0x0400037F
    UnityEngine.Vector3 velocity;
    // 0x04000380
    float weight;
    // 0x04000381
    float time;
  }

namespace Cinemachine.Utility
{
  // token 0x020000B4
  public class HeadingTracker
  {
    // 0x04000376
    Item[] mHistory;
    // 0x04000377
    int mTop;
    // 0x04000378
    int mBottom;
    // 0x04000379
    int mCount;
    // 0x0400037A
    UnityEngine.Vector3 mHeadingSum;
    // 0x0400037B
    float mWeightSum;
    // 0x0400037C
    float mWeightTime;
    // 0x0400037D
    UnityEngine.Vector3 mLastGoodHeading;
    // 0x0400037E
    float mDecayExponent;
    // 0x060003FD  slot 65535  RVA 0x03B99CB4
    public void .ctor(int filterSize);
    // 0x060003FE  slot 65535  RVA 0x03B99DBC
    public int get_FilterSize();
    // 0x060003FF  slot 65535  RVA 0x03B99D84
    private void ClearHistory();
    // 0x06000400  slot 65535  RVA 0x03B99DD8
    private static float Decay(float time);
    // 0x06000401  slot 65535  RVA 0x03B99E34
    public void Add(UnityEngine.Vector3 velocity);
    // 0x06000402  slot 65535  RVA 0x03B99FDC
    private void PopBottom();
    // 0x06000403  slot 65535  RVA 0x03B9A104
    public void DecayHistory();
    // 0x06000404  slot 65535  RVA 0x03B9A1D4
    public UnityEngine.Vector3 GetReliableHeading();
    // 0x170000EA
    public T FilterSize { get; set; }
  }
}

namespace Cinemachine.Utility
{
  // token 0x020000B6
  public sealed interface SplineHelpers
  {
    // 0x06000405  slot 65535  RVA 0x03B9BC0C
    public static UnityEngine.Vector3 Bezier3(float t, UnityEngine.Vector3 p0, UnityEngine.Vector3 p1, UnityEngine.Vector3 p2, UnityEngine.Vector3 p3);
    // 0x06000406  slot 65535  RVA 0x03B9BCFC
    public static UnityEngine.Vector3 BezierTangent3(float t, UnityEngine.Vector3 p0, UnityEngine.Vector3 p1, UnityEngine.Vector3 p2, UnityEngine.Vector3 p3);
    // 0x06000407  slot 65535  RVA 0x03B9BE3C
    public static float Bezier1(float t, float p0, float p1, float p2, float p3);
    // 0x06000408  slot 65535  RVA 0x03B9BEC0
    public static void ComputeSmoothControlPoints(UnityEngine.Vector4[] knot, UnityEngine.Vector4[] ctrl1, UnityEngine.Vector4[] ctrl2);
    // 0x06000409  slot 65535  RVA 0x03B9C6AC
    public static void ComputeSmoothControlPointsLooped(UnityEngine.Vector4[] knot, UnityEngine.Vector4[] ctrl1, UnityEngine.Vector4[] ctrl2);
  }
}

namespace Cinemachine.Utility
{
  // token 0x020000B7
  public sealed interface UnityVectorExtensions
  {
    // 0x0600040A  slot 65535  RVA 0x03B9DB34
    public static float ClosestPointOnSegment(UnityEngine.Vector3 p, UnityEngine.Vector3 s0, UnityEngine.Vector3 s1);
    // 0x0600040B  slot 65535  RVA 0x03B9DBA0
    public static float ClosestPointOnSegment(UnityEngine.Vector2 p, UnityEngine.Vector2 s0, UnityEngine.Vector2 s1);
    // 0x0600040C  slot 65535  RVA 0x03B941A8
    public static UnityEngine.Vector3 ProjectOntoPlane(UnityEngine.Vector3 vector, UnityEngine.Vector3 planeNormal);
    // 0x0600040D  slot 65535  RVA 0x03B9DC34
    public static UnityEngine.Vector3 Abs(UnityEngine.Vector3 v);
    // 0x0600040E  slot 65535  RVA 0x03B942BC
    public static bool AlmostZero(UnityEngine.Vector3 v);
    // 0x0600040F  slot 65535  RVA 0x03B9DC44
    public static float Angle(UnityEngine.Vector3 v1, UnityEngine.Vector3 v2);
    // 0x06000410  slot 65535  RVA 0x03B9D9A8
    public static float SignedAngle(UnityEngine.Vector3 v1, UnityEngine.Vector3 v2, UnityEngine.Vector3 up);
    // 0x06000411  slot 65535  RVA 0x03B941D8
    public static UnityEngine.Quaternion SafeFromToRotation(UnityEngine.Vector3 v1, UnityEngine.Vector3 v2, UnityEngine.Vector3 up);
  }
}

namespace Cinemachine.Utility
{
  // token 0x020000B8
  public sealed interface UnityQuaternionExtensions
  {
    // 0x06000412  slot 65535  RVA 0x03B9D364
    public static UnityEngine.Quaternion SlerpWithReferenceUp(UnityEngine.Quaternion qA, UnityEngine.Quaternion qB, float t, UnityEngine.Vector3 up);
    // 0x06000413  slot 65535  RVA 0x03B9D640
    public static UnityEngine.Quaternion Normalized(UnityEngine.Quaternion q);
    // 0x06000414  slot 65535  RVA 0x03B9D698
    public static UnityEngine.Vector2 GetCameraRotationToTarget(UnityEngine.Quaternion orient, UnityEngine.Vector3 lookAtDir, UnityEngine.Vector3 worldUp);
    // 0x06000415  slot 65535  RVA 0x03B9DA68
    public static UnityEngine.Quaternion ApplyCameraRotation(UnityEngine.Quaternion orient, UnityEngine.Vector2 rot, UnityEngine.Vector3 worldUp);
  }
}

  // token 0x020000BA
  private sealed struct __StaticArrayInitTypeSize=12
  {
  }

  // token 0x020000B9
  internal sealed class <PrivateImplementationDetails>
  {
    // 0x04000382
    __StaticArrayInitTypeSize=12 AA5072B96927F710758B3E5237A84AC68E397BC4E1BF7E864A950696D743CC32;
  }