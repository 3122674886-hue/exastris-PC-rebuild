// UnityEngine.AnimationModule.dll (55 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace UnityEngine
{
  // token 0x02000002
  public sealed class SharedBetweenAnimatorsAttribute : System.Attribute
  {
    // 0x06000001  slot 65535  RVA 0x04E99448
    public void .ctor();
  }
}

namespace UnityEngine
{
  // token 0x02000003
  public interface StateMachineBehaviour : UnityEngine.ScriptableObject
  {
    // 0x06000002  slot 4  RVA 0x04E99450
    public virtual void OnStateEnter(UnityEngine.Animator animator, UnityEngine.AnimatorStateInfo stateInfo, int layerIndex);
    // 0x06000003  slot 5  RVA 0x04E99454
    public virtual void OnStateUpdate(UnityEngine.Animator animator, UnityEngine.AnimatorStateInfo stateInfo, int layerIndex);
    // 0x06000004  slot 6  RVA 0x04E99458
    public virtual void OnStateExit(UnityEngine.Animator animator, UnityEngine.AnimatorStateInfo stateInfo, int layerIndex);
    // 0x06000005  slot 7  RVA 0x04E9945C
    public virtual void OnStateMove(UnityEngine.Animator animator, UnityEngine.AnimatorStateInfo stateInfo, int layerIndex);
    // 0x06000006  slot 8  RVA 0x04E99460
    public virtual void OnStateIK(UnityEngine.Animator animator, UnityEngine.AnimatorStateInfo stateInfo, int layerIndex);
    // 0x06000007  slot 9  RVA 0x04E99464
    public virtual void OnStateMachineEnter(UnityEngine.Animator animator, int stateMachinePathHash);
    // 0x06000008  slot 10  RVA 0x04E99468
    public virtual void OnStateMachineExit(UnityEngine.Animator animator, int stateMachinePathHash);
    // 0x06000009  slot 11  RVA 0x04E9946C
    public virtual void OnStateEnter(UnityEngine.Animator animator, UnityEngine.AnimatorStateInfo stateInfo, int layerIndex, UnityEngine.Animations.AnimatorControllerPlayable controller);
    // 0x0600000A  slot 12  RVA 0x04E99470
    public virtual void OnStateUpdate(UnityEngine.Animator animator, UnityEngine.AnimatorStateInfo stateInfo, int layerIndex, UnityEngine.Animations.AnimatorControllerPlayable controller);
    // 0x0600000B  slot 13  RVA 0x04E99474
    public virtual void OnStateExit(UnityEngine.Animator animator, UnityEngine.AnimatorStateInfo stateInfo, int layerIndex, UnityEngine.Animations.AnimatorControllerPlayable controller);
    // 0x0600000C  slot 14  RVA 0x04E99478
    public virtual void OnStateMove(UnityEngine.Animator animator, UnityEngine.AnimatorStateInfo stateInfo, int layerIndex, UnityEngine.Animations.AnimatorControllerPlayable controller);
    // 0x0600000D  slot 15  RVA 0x04E9947C
    public virtual void OnStateIK(UnityEngine.Animator animator, UnityEngine.AnimatorStateInfo stateInfo, int layerIndex, UnityEngine.Animations.AnimatorControllerPlayable controller);
    // 0x0600000E  slot 16  RVA 0x04E99480
    public virtual void OnStateMachineEnter(UnityEngine.Animator animator, int stateMachinePathHash, UnityEngine.Animations.AnimatorControllerPlayable controller);
    // 0x0600000F  slot 17  RVA 0x04E99484
    public virtual void OnStateMachineExit(UnityEngine.Animator animator, int stateMachinePathHash, UnityEngine.Animations.AnimatorControllerPlayable controller);
    // 0x06000010  slot 65535  RVA 0x04E99488
    protected void .ctor();
  }
}

namespace UnityEngine
{
  // token 0x02000004
  public sealed enum PlayMode
  {
    // 0x04000001
    int value__;
    // 0x04000002
    UnityEngine.PlayMode StopSameLayer;
    // 0x04000003
    UnityEngine.PlayMode StopAll;
  }
}

namespace UnityEngine
{
  // token 0x02000005
  public sealed enum QueueMode
  {
    // 0x04000004
    int value__;
    // 0x04000005
    UnityEngine.QueueMode CompleteOthers;
    // 0x04000006
    UnityEngine.QueueMode PlayNow;
  }
}

namespace UnityEngine
{
  // token 0x02000006
  public sealed enum AnimationBlendMode
  {
    // 0x04000007
    int value__;
    // 0x04000008
    UnityEngine.AnimationBlendMode Blend;
    // 0x04000009
    UnityEngine.AnimationBlendMode Additive;
  }
}

namespace UnityEngine
{
  // token 0x02000007
  internal sealed enum AnimationEventSource
  {
    // 0x0400000A
    int value__;
    // 0x0400000B
    UnityEngine.AnimationEventSource NoSource;
    // 0x0400000C
    UnityEngine.AnimationEventSource Legacy;
    // 0x0400000D
    UnityEngine.AnimationEventSource Animator;
  }
}

  // token 0x02000009
  private sealed class Enumerator
  {
    // 0x0400000E
    UnityEngine.Animation m_Outer;
    // 0x0400000F
    int m_CurrentIndex;
    // 0x06000029  slot 65535  RVA 0x04E8D8E8
    internal void .ctor(UnityEngine.Animation outer);
    // 0x0600002A  slot 5  RVA 0x04E99490
    public virtual sealed object get_Current();
    // 0x0600002B  slot 4  RVA 0x04E994E8
    public virtual sealed bool MoveNext();
    // 0x0600002C  slot 6  RVA 0x04E99554
    public virtual sealed void Reset();
    // 0x17000004
    public T Current { get; set; }
  }

namespace UnityEngine
{
  // token 0x02000008
  public sealed class Animation : UnityEngine.Behaviour
  {
    // 0x06000011  slot 65535  RVA 0x04E8D180
    public UnityEngine.AnimationClip get_clip();
    // 0x06000012  slot 65535  RVA 0x04E8D1C0
    public void Stop();
    // 0x06000013  slot 65535  RVA 0x04E8D200
    public bool get_isPlaying();
    // 0x06000014  slot 65535  RVA 0x04E8D240
    public UnityEngine.AnimationState get_Item(string name);
    // 0x06000015  slot 65535  RVA 0x04E8D2E0
    public bool Play();
    // 0x06000016  slot 65535  RVA 0x04E8D324
    public bool Play(UnityEngine.PlayMode mode);
    // 0x06000017  slot 65535  RVA 0x04E8D374
    private bool PlayDefaultAnimation(UnityEngine.PlayMode mode);
    // 0x06000018  slot 65535  RVA 0x04E8D3C4
    public bool Play(string animation);
    // 0x06000019  slot 65535  RVA 0x04E8D418
    public bool Play(string animation, UnityEngine.PlayMode mode);
    // 0x0600001A  slot 65535  RVA 0x04E8D470
    public void CrossFade(string animation, float fadeLength);
    // 0x0600001B  slot 65535  RVA 0x04E8D4D4
    public void CrossFade(string animation, float fadeLength, UnityEngine.PlayMode mode);
    // 0x0600001C  slot 65535  RVA 0x04E8D53C
    public UnityEngine.AnimationState CrossFadeQueued(string animation, float fadeLength);
    // 0x0600001D  slot 65535  RVA 0x04E8D5A4
    public UnityEngine.AnimationState CrossFadeQueued(string animation, float fadeLength, UnityEngine.QueueMode queue);
    // 0x0600001E  slot 65535  RVA 0x04E8D610
    public UnityEngine.AnimationState CrossFadeQueued(string animation, float fadeLength, UnityEngine.QueueMode queue, UnityEngine.PlayMode mode);
    // 0x0600001F  slot 65535  RVA 0x04E8D688
    public void AddClip(UnityEngine.AnimationClip clip, string newName);
    // 0x06000020  slot 65535  RVA 0x04E8D6EC
    public void AddClip(UnityEngine.AnimationClip clip, string newName, int firstFrame, int lastFrame);
    // 0x06000021  slot 65535  RVA 0x04E8D760
    public void AddClip(UnityEngine.AnimationClip clip, string newName, int firstFrame, int lastFrame, bool addLoopFrame);
    // 0x06000022  slot 65535  RVA 0x04E8D7E0
    public void RemoveClip(string clipName);
    // 0x06000023  slot 65535  RVA 0x04E8D830
    private void RemoveClipNamed(string clipName);
    // 0x06000024  slot 4  RVA 0x04E8D880
    public virtual sealed System.Collections.IEnumerator GetEnumerator();
    // 0x06000025  slot 65535  RVA 0x04E8D290
    internal UnityEngine.AnimationState GetState(string name);
    // 0x06000026  slot 65535  RVA 0x04E8D91C
    internal UnityEngine.AnimationState GetStateAtIndex(int index);
    // 0x06000027  slot 65535  RVA 0x04E8D96C
    internal int GetStateCount();
    // 0x06000028  slot 65535  RVA 0x04E8D9AC
    public UnityEngine.AnimationClip GetClip(string name);
    // 0x17000001
    public T clip { get; set; }
    // 0x17000002
    public T isPlaying { get; set; }
    // 0x17000003
    public T Item { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x0200000A
  public sealed class AnimationState : UnityEngine.TrackedReference
  {
    // 0x0600002D  slot 65535  RVA 0x04E914A8
    public UnityEngine.WrapMode get_wrapMode();
    // 0x0600002E  slot 65535  RVA 0x04E914E8
    public void set_wrapMode(UnityEngine.WrapMode value);
    // 0x0600002F  slot 65535  RVA 0x04E91538
    public void set_time(float value);
    // 0x06000030  slot 65535  RVA 0x04E91588
    public void set_normalizedTime(float value);
    // 0x06000031  slot 65535  RVA 0x04E915D8
    public float get_speed();
    // 0x06000032  slot 65535  RVA 0x04E91618
    public void set_speed(float value);
    // 0x06000033  slot 65535  RVA 0x04E91668
    public float get_length();
    // 0x06000034  slot 65535  RVA 0x04E916A8
    public void set_layer(int value);
    // 0x06000035  slot 65535  RVA 0x04E8DA50
    public UnityEngine.AnimationClip get_clip();
    // 0x06000036  slot 65535  RVA 0x04E916F8
    public string get_name();
    // 0x06000037  slot 65535  RVA 0x04E91738
    public void set_blendMode(UnityEngine.AnimationBlendMode value);
    // 0x06000038  slot 65535  RVA 0x04E91788
    public void AddMixingTransform(UnityEngine.Transform mix, bool recursive);
    // 0x06000039  slot 65535  RVA 0x04E917E0
    public void .ctor();
    // 0x17000005
    public T wrapMode { get; set; }
    // 0x17000006
    public void time { get; set; }
    // 0x17000007
    public void normalizedTime { get; set; }
    // 0x17000008
    public T speed { get; set; }
    // 0x17000009
    public T length { get; set; }
    // 0x1700000A
    public void layer { get; set; }
    // 0x1700000B
    public T clip { get; set; }
    // 0x1700000C
    public T name { get; set; }
    // 0x1700000D
    public void blendMode { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x0200000B
  public sealed class AnimationEvent
  {
    // 0x04000010
    float m_Time;
    // 0x04000011
    string m_FunctionName;
    // 0x04000012
    string m_StringParameter;
    // 0x04000013
    UnityEngine.Object m_ObjectReferenceParameter;
    // 0x04000014
    float m_FloatParameter;
    // 0x04000015
    int m_IntParameter;
    // 0x04000016
    int m_MessageOptions;
    // 0x04000017
    UnityEngine.AnimationEventSource m_Source;
    // 0x04000018
    UnityEngine.AnimationState m_StateSender;
    // 0x04000019
    UnityEngine.AnimatorStateInfo m_AnimatorStateInfo;
    // 0x0400001A
    UnityEngine.AnimatorClipInfo m_AnimatorClipInfo;
    // 0x0600003A  slot 65535  RVA 0x04E8EBD4
    public void .ctor();
    // 0x0600003B  slot 65535  RVA 0x04E8EC38
    public string get_stringParameter();
    // 0x0600003C  slot 65535  RVA 0x04E8EC40
    public float get_floatParameter();
    // 0x0600003D  slot 65535  RVA 0x04E8EC48
    public int get_intParameter();
    // 0x1700000E
    public T stringParameter { get; set; }
    // 0x1700000F
    public T floatParameter { get; set; }
    // 0x17000010
    public T intParameter { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x0200000C
  public sealed class AnimationClip : UnityEngine.Motion
  {
    // 0x0600003E  slot 65535  RVA 0x04E8DA90
    public void .ctor();
    // 0x0600003F  slot 65535  RVA 0x04E8DB38
    private static void Internal_CreateAnimationClip(UnityEngine.AnimationClip self);
    // 0x06000040  slot 65535  RVA 0x04E8DB78
    public void SampleAnimation(UnityEngine.GameObject go, float time);
    // 0x06000041  slot 65535  RVA 0x04E8DC48
    internal static void SampleAnimation(UnityEngine.GameObject go, UnityEngine.AnimationClip clip, float inTime, UnityEngine.WrapMode wrapMode);
    // 0x06000042  slot 65535  RVA 0x04E8DCB0
    public float get_length();
    // 0x06000043  slot 65535  RVA 0x04E8DCF0
    internal float get_startTime();
    // 0x06000044  slot 65535  RVA 0x04E8DD30
    internal float get_stopTime();
    // 0x06000045  slot 65535  RVA 0x04E8DD70
    public float get_frameRate();
    // 0x06000046  slot 65535  RVA 0x04E8DDB0
    public void set_frameRate(float value);
    // 0x06000047  slot 65535  RVA 0x04E8DE00
    public void SetCurve(string relativePath, System.Type type, string propertyName, UnityEngine.AnimationCurve curve);
    // 0x06000048  slot 65535  RVA 0x04E8DE70
    public void EnsureQuaternionContinuity();
    // 0x06000049  slot 65535  RVA 0x04E8DEB0
    public void ClearCurves();
    // 0x0600004A  slot 65535  RVA 0x04E8DC08
    public UnityEngine.WrapMode get_wrapMode();
    // 0x0600004B  slot 65535  RVA 0x04E8DEF0
    public void set_wrapMode(UnityEngine.WrapMode value);
    // 0x0600004C  slot 65535  RVA 0x04E8DF40
    public UnityEngine.Bounds get_localBounds();
    // 0x0600004D  slot 65535  RVA 0x04E8DFFC
    public void set_localBounds(UnityEngine.Bounds value);
    // 0x0600004E  slot 65535  RVA 0x04E8E09C
    public bool get_legacy();
    // 0x0600004F  slot 65535  RVA 0x04E8E0DC
    public void set_legacy(bool value);
    // 0x06000050  slot 65535  RVA 0x04E8E12C
    public bool get_humanMotion();
    // 0x06000051  slot 65535  RVA 0x04E8E16C
    public bool get_empty();
    // 0x06000052  slot 65535  RVA 0x04E8E1AC
    public bool get_hasGenericRootTransform();
    // 0x06000053  slot 65535  RVA 0x04E8E1EC
    public bool get_hasMotionFloatCurves();
    // 0x06000054  slot 65535  RVA 0x04E8E22C
    public bool get_hasMotionCurves();
    // 0x06000055  slot 65535  RVA 0x04E8E26C
    public bool get_hasRootCurves();
    // 0x06000056  slot 65535  RVA 0x04E8E2AC
    internal bool get_hasRootMotion();
    // 0x06000057  slot 65535  RVA 0x04E8E2EC
    public void AddEvent(UnityEngine.AnimationEvent evt);
    // 0x06000058  slot 65535  RVA 0x04E8E388
    private void AddEventInternal(object evt);
    // 0x06000059  slot 65535  RVA 0x04E8E3D8
    public UnityEngine.AnimationEvent[] get_events();
    // 0x0600005A  slot 65535  RVA 0x04E8E4A8
    public void set_events(UnityEngine.AnimationEvent[] value);
    // 0x0600005B  slot 65535  RVA 0x04E8E4F8
    private void SetEventsInternal(System.Array value);
    // 0x0600005C  slot 65535  RVA 0x04E8E468
    private System.Array GetEventsInternal();
    // 0x0600005D  slot 65535  RVA 0x04E8DFAC
    private void get_localBounds_Injected(UnityEngine.Bounds ret);
    // 0x0600005E  slot 65535  RVA 0x04E8E04C
    private void set_localBounds_Injected(UnityEngine.Bounds value);
    // 0x17000011
    public T length { get; set; }
    // 0x17000012
    public T startTime { get; set; }
    // 0x17000013
    public T stopTime { get; set; }
    // 0x17000014
    public T frameRate { get; set; }
    // 0x17000015
    public TProcessor wrapMode { get; set; }
    // 0x17000016
    public FieldType localBounds { get; set; }
    // 0x17000017
    public ReturnType legacy { get; set; }
    // 0x17000018
    public FieldType humanMotion { get; set; }
    // 0x17000019
    public FieldType empty { get; set; }
    // 0x1700001A
    public FieldType hasGenericRootTransform { get; set; }
    // 0x1700001B
    public ReturnType hasMotionFloatCurves { get; set; }
    // 0x1700001C
    public ReturnType hasMotionCurves { get; set; }
    // 0x1700001D
    public ReturnType hasRootCurves { get; set; }
    // 0x1700001E
    public ReturnType hasRootMotion { get; set; }
    // 0x1700001F
    public T events { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x0200000D
  public sealed enum AvatarTarget
  {
    // 0x0400001B
    int value__;
    // 0x0400001C
    UnityEngine.AvatarTarget Root;
    // 0x0400001D
    UnityEngine.AvatarTarget Body;
    // 0x0400001E
    UnityEngine.AvatarTarget LeftFoot;
    // 0x0400001F
    UnityEngine.AvatarTarget RightFoot;
    // 0x04000020
    UnityEngine.AvatarTarget LeftHand;
    // 0x04000021
    UnityEngine.AvatarTarget RightHand;
  }
}

namespace UnityEngine
{
  // token 0x0200000E
  public sealed enum AvatarIKGoal
  {
    // 0x04000022
    int value__;
    // 0x04000023
    UnityEngine.AvatarIKGoal LeftFoot;
    // 0x04000024
    UnityEngine.AvatarIKGoal RightFoot;
    // 0x04000025
    UnityEngine.AvatarIKGoal LeftHand;
    // 0x04000026
    UnityEngine.AvatarIKGoal RightHand;
  }
}

namespace UnityEngine
{
  // token 0x0200000F
  public sealed enum AvatarIKHint
  {
    // 0x04000027
    int value__;
    // 0x04000028
    UnityEngine.AvatarIKHint LeftKnee;
    // 0x04000029
    UnityEngine.AvatarIKHint RightKnee;
    // 0x0400002A
    UnityEngine.AvatarIKHint LeftElbow;
    // 0x0400002B
    UnityEngine.AvatarIKHint RightElbow;
  }
}

namespace UnityEngine
{
  // token 0x02000010
  public sealed enum AnimatorControllerParameterType
  {
    // 0x0400002C
    int value__;
    // 0x0400002D
    UnityEngine.AnimatorControllerParameterType Float;
    // 0x0400002E
    UnityEngine.AnimatorControllerParameterType Int;
    // 0x0400002F
    UnityEngine.AnimatorControllerParameterType Bool;
    // 0x04000030
    UnityEngine.AnimatorControllerParameterType Trigger;
  }
}

namespace UnityEngine
{
  // token 0x02000011
  internal sealed enum StateInfoIndex
  {
    // 0x04000031
    int value__;
    // 0x04000032
    UnityEngine.StateInfoIndex CurrentState;
    // 0x04000033
    UnityEngine.StateInfoIndex NextState;
    // 0x04000034
    UnityEngine.StateInfoIndex ExitState;
    // 0x04000035
    UnityEngine.StateInfoIndex InterruptedState;
  }
}

namespace UnityEngine
{
  // token 0x02000012
  public sealed enum AnimatorRecorderMode
  {
    // 0x04000036
    int value__;
    // 0x04000037
    UnityEngine.AnimatorRecorderMode Offline;
    // 0x04000038
    UnityEngine.AnimatorRecorderMode Playback;
    // 0x04000039
    UnityEngine.AnimatorRecorderMode Record;
  }
}

namespace UnityEngine
{
  // token 0x02000013
  public sealed enum AnimatorCullingMode
  {
    // 0x0400003A
    int value__;
    // 0x0400003B
    UnityEngine.AnimatorCullingMode AlwaysAnimate;
    // 0x0400003C
    UnityEngine.AnimatorCullingMode CullUpdateTransforms;
    // 0x0400003D
    UnityEngine.AnimatorCullingMode CullCompletely;
  }
}

namespace UnityEngine
{
  // token 0x02000014
  public sealed enum AnimatorUpdateMode
  {
    // 0x0400003E
    int value__;
    // 0x0400003F
    UnityEngine.AnimatorUpdateMode Normal;
    // 0x04000040
    UnityEngine.AnimatorUpdateMode AnimatePhysics;
    // 0x04000041
    UnityEngine.AnimatorUpdateMode UnscaledTime;
  }
}

namespace UnityEngine
{
  // token 0x02000015
  public sealed struct AnimatorClipInfo
  {
    // 0x04000042
    int m_ClipInstanceID;
    // 0x04000043
    float m_Weight;
    // 0x0600005F  slot 65535  RVA 0x04E9722C
    public UnityEngine.AnimationClip get_clip();
    // 0x06000060  slot 65535  RVA 0x04E972C0
    public float get_weight();
    // 0x06000061  slot 65535  RVA 0x04E97280
    private static UnityEngine.AnimationClip InstanceIDToAnimationClipPPtr(int instanceID);
    // 0x17000020
    public T clip { get; set; }
    // 0x17000021
    public T weight { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000016
  public sealed struct AnimatorStateInfo
  {
    // 0x04000044
    int m_Name;
    // 0x04000045
    int m_Path;
    // 0x04000046
    int m_FullPath;
    // 0x04000047
    float m_NormalizedTime;
    // 0x04000048
    float m_Length;
    // 0x04000049
    float m_Speed;
    // 0x0400004A
    float m_SpeedMultiplier;
    // 0x0400004B
    int m_Tag;
    // 0x0400004C
    int m_Loop;
    // 0x06000062  slot 65535  RVA 0x04E98F78
    public bool IsName(string name);
    // 0x06000063  slot 65535  RVA 0x04E98FF4
    public int get_fullPathHash();
    // 0x06000064  slot 65535  RVA 0x04E98FFC
    public int get_nameHash();
    // 0x06000065  slot 65535  RVA 0x04E99004
    public int get_shortNameHash();
    // 0x06000066  slot 65535  RVA 0x04E9900C
    public float get_normalizedTime();
    // 0x06000067  slot 65535  RVA 0x04E99014
    public float get_length();
    // 0x06000068  slot 65535  RVA 0x04E9901C
    public float get_speed();
    // 0x06000069  slot 65535  RVA 0x04E99024
    public float get_speedMultiplier();
    // 0x0600006A  slot 65535  RVA 0x04E9902C
    public int get_tagHash();
    // 0x0600006B  slot 65535  RVA 0x04E99034
    public bool IsTag(string tag);
    // 0x0600006C  slot 65535  RVA 0x04E99090
    public bool get_loop();
    // 0x17000022
    public T fullPathHash { get; set; }
    // 0x17000023
    public T nameHash { get; set; }
    // 0x17000024
    public T shortNameHash { get; set; }
    // 0x17000025
    public T normalizedTime { get; set; }
    // 0x17000026
    public T length { get; set; }
    // 0x17000027
    public T speed { get; set; }
    // 0x17000028
    public T speedMultiplier { get; set; }
    // 0x17000029
    public T tagHash { get; set; }
    // 0x1700002A
    public T loop { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000017
  public sealed struct AnimatorTransitionInfo
  {
    // 0x0400004D
    int m_FullPath;
    // 0x0400004E
    int m_UserName;
    // 0x0400004F
    int m_Name;
    // 0x04000050
    bool m_HasFixedDuration;
    // 0x04000051
    float m_Duration;
    // 0x04000052
    float m_NormalizedTime;
    // 0x04000053
    bool m_AnyState;
    // 0x04000054
    int m_TransitionType;
    // 0x0600006D  slot 65535  RVA 0x04E990A0
    public float get_normalizedTime();
    // 0x1700002B
    public T normalizedTime { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000018
  public sealed struct MatchTargetWeightMask
  {
    // 0x04000055
    UnityEngine.Vector3 m_PositionXYZWeight;
    // 0x04000056
    float m_RotationWeight;
  }
}

namespace UnityEngine
{
  // token 0x02000019
  public class Animator : UnityEngine.Behaviour
  {
    // 0x0600006E  slot 65535  RVA 0x04E917E8
    public bool get_isOptimizable();
    // 0x0600006F  slot 65535  RVA 0x04E91828
    public bool get_isHuman();
    // 0x06000070  slot 65535  RVA 0x04E91868
    public bool get_hasRootMotion();
    // 0x06000071  slot 65535  RVA 0x04E918A8
    internal bool get_isRootPositionOrRotationControlledByCurves();
    // 0x06000072  slot 65535  RVA 0x04E918E8
    public float get_humanScale();
    // 0x06000073  slot 65535  RVA 0x04E91928
    public bool get_isInitialized();
    // 0x06000074  slot 65535  RVA 0x04E91968
    public float GetFloat(string name);
    // 0x06000075  slot 65535  RVA 0x04E91A08
    public float GetFloat(int id);
    // 0x06000076  slot 65535  RVA 0x04E91AA8
    public void SetFloat(string name, float value);
    // 0x06000077  slot 65535  RVA 0x04E91B68
    public void SetFloat(string name, float value, float dampTime, float deltaTime);
    // 0x06000078  slot 65535  RVA 0x04E91C58
    public void SetFloat(int id, float value);
    // 0x06000079  slot 65535  RVA 0x04E91D18
    public void SetFloat(int id, float value, float dampTime, float deltaTime);
    // 0x0600007A  slot 65535  RVA 0x04E91E08
    public bool GetBool(string name);
    // 0x0600007B  slot 65535  RVA 0x04E91EA8
    public bool GetBool(int id);
    // 0x0600007C  slot 65535  RVA 0x04E91F48
    public void SetBool(string name, bool value);
    // 0x0600007D  slot 65535  RVA 0x04E91FF8
    public void SetBool(int id, bool value);
    // 0x0600007E  slot 65535  RVA 0x04E920A8
    public int GetInteger(string name);
    // 0x0600007F  slot 65535  RVA 0x04E92148
    public int GetInteger(int id);
    // 0x06000080  slot 65535  RVA 0x04E921E8
    public void SetInteger(string name, int value);
    // 0x06000081  slot 65535  RVA 0x04E92298
    public void SetInteger(int id, int value);
    // 0x06000082  slot 65535  RVA 0x04E92348
    public void SetTrigger(string name);
    // 0x06000083  slot 65535  RVA 0x04E923E8
    public void SetTrigger(int id);
    // 0x06000084  slot 65535  RVA 0x04E92488
    public void ResetTrigger(string name);
    // 0x06000085  slot 65535  RVA 0x04E92528
    public void ResetTrigger(int id);
    // 0x06000086  slot 65535  RVA 0x04E925C8
    public bool IsParameterControlledByCurve(string name);
    // 0x06000087  slot 65535  RVA 0x04E92668
    public bool IsParameterControlledByCurve(int id);
    // 0x06000088  slot 65535  RVA 0x04E92708
    public UnityEngine.Vector3 get_deltaPosition();
    // 0x06000089  slot 65535  RVA 0x04E927B8
    public UnityEngine.Quaternion get_deltaRotation();
    // 0x0600008A  slot 65535  RVA 0x04E92864
    public UnityEngine.Vector3 get_velocity();
    // 0x0600008B  slot 65535  RVA 0x04E92914
    public UnityEngine.Vector3 get_angularVelocity();
    // 0x0600008C  slot 65535  RVA 0x04E929C4
    public UnityEngine.Vector3 get_rootPosition();
    // 0x0600008D  slot 65535  RVA 0x04E92A74
    public void set_rootPosition(UnityEngine.Vector3 value);
    // 0x0600008E  slot 65535  RVA 0x04E92B1C
    public UnityEngine.Quaternion get_rootRotation();
    // 0x0600008F  slot 65535  RVA 0x04E92BC8
    public void set_rootRotation(UnityEngine.Quaternion value);
    // 0x06000090  slot 65535  RVA 0x04E92C70
    public bool get_applyRootMotion();
    // 0x06000091  slot 65535  RVA 0x04E92CB0
    public void set_applyRootMotion(bool value);
    // 0x06000092  slot 65535  RVA 0x04E92D00
    public bool get_linearVelocityBlending();
    // 0x06000093  slot 65535  RVA 0x04E92D40
    public void set_linearVelocityBlending(bool value);
    // 0x06000094  slot 65535  RVA 0x04E92D90
    public bool get_animatePhysics();
    // 0x06000095  slot 65535  RVA 0x04E92E1C
    public void set_animatePhysics(bool value);
    // 0x06000096  slot 65535  RVA 0x04E92DDC
    public UnityEngine.AnimatorUpdateMode get_updateMode();
    // 0x06000097  slot 65535  RVA 0x04E92E74
    public void set_updateMode(UnityEngine.AnimatorUpdateMode value);
    // 0x06000098  slot 65535  RVA 0x04E92EC4
    public bool get_hasTransformHierarchy();
    // 0x06000099  slot 65535  RVA 0x04E92F04
    internal bool get_allowConstantClipSamplingOptimization();
    // 0x0600009A  slot 65535  RVA 0x04E92F44
    internal void set_allowConstantClipSamplingOptimization(bool value);
    // 0x0600009B  slot 65535  RVA 0x04E92F94
    public float get_gravityWeight();
    // 0x0600009C  slot 65535  RVA 0x04E92FD4
    public UnityEngine.Vector3 get_bodyPosition();
    // 0x0600009D  slot 65535  RVA 0x04E93134
    public void set_bodyPosition(UnityEngine.Vector3 value);
    // 0x0600009E  slot 65535  RVA 0x04E930D4
    internal UnityEngine.Vector3 get_bodyPositionInternal();
    // 0x0600009F  slot 65535  RVA 0x04E93180
    internal void set_bodyPositionInternal(UnityEngine.Vector3 value);
    // 0x060000A0  slot 65535  RVA 0x04E93278
    public UnityEngine.Quaternion get_bodyRotation();
    // 0x060000A1  slot 65535  RVA 0x04E932F8
    public void set_bodyRotation(UnityEngine.Quaternion value);
    // 0x060000A2  slot 65535  RVA 0x04E9329C
    internal UnityEngine.Quaternion get_bodyRotationInternal();
    // 0x060000A3  slot 65535  RVA 0x04E9334C
    internal void set_bodyRotationInternal(UnityEngine.Quaternion value);
    // 0x060000A4  slot 65535  RVA 0x04E93444
    public UnityEngine.Vector3 GetIKPosition(UnityEngine.AvatarIKGoal goal);
    // 0x060000A5  slot 65535  RVA 0x04E93470
    private UnityEngine.Vector3 GetGoalPosition(UnityEngine.AvatarIKGoal goal);
    // 0x060000A6  slot 65535  RVA 0x04E93538
    public void SetIKPosition(UnityEngine.AvatarIKGoal goal, UnityEngine.Vector3 goalPosition);
    // 0x060000A7  slot 65535  RVA 0x04E9358C
    private void SetGoalPosition(UnityEngine.AvatarIKGoal goal, UnityEngine.Vector3 goalPosition);
    // 0x060000A8  slot 65535  RVA 0x04E9364C
    public UnityEngine.Quaternion GetIKRotation(UnityEngine.AvatarIKGoal goal);
    // 0x060000A9  slot 65535  RVA 0x04E93678
    private UnityEngine.Quaternion GetGoalRotation(UnityEngine.AvatarIKGoal goal);
    // 0x060000AA  slot 65535  RVA 0x04E9373C
    public void SetIKRotation(UnityEngine.AvatarIKGoal goal, UnityEngine.Quaternion goalRotation);
    // 0x060000AB  slot 65535  RVA 0x04E93798
    private void SetGoalRotation(UnityEngine.AvatarIKGoal goal, UnityEngine.Quaternion goalRotation);
    // 0x060000AC  slot 65535  RVA 0x04E93858
    public float GetIKPositionWeight(UnityEngine.AvatarIKGoal goal);
    // 0x060000AD  slot 65535  RVA 0x04E938AC
    private float GetGoalWeightPosition(UnityEngine.AvatarIKGoal goal);
    // 0x060000AE  slot 65535  RVA 0x04E938FC
    public void SetIKPositionWeight(UnityEngine.AvatarIKGoal goal, float value);
    // 0x060000AF  slot 65535  RVA 0x04E93960
    private void SetGoalWeightPosition(UnityEngine.AvatarIKGoal goal, float value);
    // 0x060000B0  slot 65535  RVA 0x04E939C0
    public float GetIKRotationWeight(UnityEngine.AvatarIKGoal goal);
    // 0x060000B1  slot 65535  RVA 0x04E93A14
    private float GetGoalWeightRotation(UnityEngine.AvatarIKGoal goal);
    // 0x060000B2  slot 65535  RVA 0x04E93A64
    public void SetIKRotationWeight(UnityEngine.AvatarIKGoal goal, float value);
    // 0x060000B3  slot 65535  RVA 0x04E93AC8
    private void SetGoalWeightRotation(UnityEngine.AvatarIKGoal goal, float value);
    // 0x060000B4  slot 65535  RVA 0x04E93B28
    public UnityEngine.Vector3 GetIKHintPosition(UnityEngine.AvatarIKHint hint);
    // 0x060000B5  slot 65535  RVA 0x04E93B54
    private UnityEngine.Vector3 GetHintPosition(UnityEngine.AvatarIKHint hint);
    // 0x060000B6  slot 65535  RVA 0x04E93C1C
    public void SetIKHintPosition(UnityEngine.AvatarIKHint hint, UnityEngine.Vector3 hintPosition);
    // 0x060000B7  slot 65535  RVA 0x04E93C70
    private void SetHintPosition(UnityEngine.AvatarIKHint hint, UnityEngine.Vector3 hintPosition);
    // 0x060000B8  slot 65535  RVA 0x04E93D30
    public float GetIKHintPositionWeight(UnityEngine.AvatarIKHint hint);
    // 0x060000B9  slot 65535  RVA 0x04E93D84
    private float GetHintWeightPosition(UnityEngine.AvatarIKHint hint);
    // 0x060000BA  slot 65535  RVA 0x04E93DD4
    public void SetIKHintPositionWeight(UnityEngine.AvatarIKHint hint, float value);
    // 0x060000BB  slot 65535  RVA 0x04E93E38
    private void SetHintWeightPosition(UnityEngine.AvatarIKHint hint, float value);
    // 0x060000BC  slot 65535  RVA 0x04E93E98
    public void SetLookAtPosition(UnityEngine.Vector3 lookAtPosition);
    // 0x060000BD  slot 65535  RVA 0x04E93EE4
    private void SetLookAtPositionInternal(UnityEngine.Vector3 lookAtPosition);
    // 0x060000BE  slot 65535  RVA 0x04E93F8C
    public void SetLookAtWeight(float weight);
    // 0x060000BF  slot 65535  RVA 0x04E94070
    public void SetLookAtWeight(float weight, float bodyWeight);
    // 0x060000C0  slot 65535  RVA 0x04E940D8
    public void SetLookAtWeight(float weight, float bodyWeight, float headWeight);
    // 0x060000C1  slot 65535  RVA 0x04E9414C
    public void SetLookAtWeight(float weight, float bodyWeight, float headWeight, float eyesWeight);
    // 0x060000C2  slot 65535  RVA 0x04E941C4
    public void SetLookAtWeight(float weight, float bodyWeight, float headWeight, float eyesWeight, float clampWeight);
    // 0x060000C3  slot 65535  RVA 0x04E93FF0
    private void SetLookAtWeightInternal(float weight, float bodyWeight, float headWeight, float eyesWeight, float clampWeight);
    // 0x060000C4  slot 65535  RVA 0x04E94248
    public void SetBoneLocalRotation(UnityEngine.HumanBodyBones humanBoneId, UnityEngine.Quaternion rotation);
    // 0x060000C5  slot 65535  RVA 0x04E94314
    private void SetBoneLocalRotationInternal(int humanBoneId, UnityEngine.Quaternion rotation);
    // 0x060000C6  slot 65535  RVA 0x04E943D4
    private UnityEngine.ScriptableObject GetBehaviour(System.Type type);
    // 0x060000C7  slot 65535  no body
    public T GetBehaviour();
    // 0x060000C8  slot 65535  no body
    private static T[] ConvertStateMachineBehaviour(UnityEngine.ScriptableObject[] rawObjects);
    // 0x060000C9  slot 65535  no body
    public T[] GetBehaviours();
    // 0x060000CA  slot 65535  RVA 0x04E94424
    internal UnityEngine.ScriptableObject[] InternalGetBehaviours(System.Type type);
    // 0x060000CB  slot 65535  RVA 0x04E94474
    public UnityEngine.StateMachineBehaviour[] GetBehaviours(int fullPathHash, int layerIndex);
    // 0x060000CC  slot 65535  RVA 0x04E9455C
    internal UnityEngine.ScriptableObject[] InternalGetBehavioursByKey(int fullPathHash, int layerIndex, System.Type type);
    // 0x060000CD  slot 65535  RVA 0x04E945C4
    public bool get_stabilizeFeet();
    // 0x060000CE  slot 65535  RVA 0x04E94604
    public void set_stabilizeFeet(bool value);
    // 0x060000CF  slot 65535  RVA 0x04E94654
    public int get_layerCount();
    // 0x060000D0  slot 65535  RVA 0x04E94694
    public string GetLayerName(int layerIndex);
    // 0x060000D1  slot 65535  RVA 0x04E946E4
    public int GetLayerIndex(string layerName);
    // 0x060000D2  slot 65535  RVA 0x04E94734
    public float GetLayerWeight(int layerIndex);
    // 0x060000D3  slot 65535  RVA 0x04E94784
    public void SetLayerWeight(int layerIndex, float weight);
    // 0x060000D4  slot 65535  RVA 0x04E947E4
    private void GetAnimatorStateInfo(int layerIndex, UnityEngine.StateInfoIndex stateInfoIndex, UnityEngine.AnimatorStateInfo info);
    // 0x060000D5  slot 65535  RVA 0x04E9484C
    public UnityEngine.AnimatorStateInfo GetCurrentAnimatorStateInfo(int layerIndex);
    // 0x060000D6  slot 65535  RVA 0x04E948D8
    public UnityEngine.AnimatorStateInfo GetNextAnimatorStateInfo(int layerIndex);
    // 0x060000D7  slot 65535  RVA 0x04E94964
    private void GetAnimatorTransitionInfo(int layerIndex, UnityEngine.AnimatorTransitionInfo info);
    // 0x060000D8  slot 65535  RVA 0x04E949BC
    public UnityEngine.AnimatorTransitionInfo GetAnimatorTransitionInfo(int layerIndex);
    // 0x060000D9  slot 65535  RVA 0x04E94A30
    internal int GetAnimatorClipInfoCount(int layerIndex, bool current);
    // 0x060000DA  slot 65535  RVA 0x04E94A88
    public int GetCurrentAnimatorClipInfoCount(int layerIndex);
    // 0x060000DB  slot 65535  RVA 0x04E94ADC
    public int GetNextAnimatorClipInfoCount(int layerIndex);
    // 0x060000DC  slot 65535  RVA 0x04E94B30
    public UnityEngine.AnimatorClipInfo[] GetCurrentAnimatorClipInfo(int layerIndex);
    // 0x060000DD  slot 65535  RVA 0x04E94B80
    public UnityEngine.AnimatorClipInfo[] GetNextAnimatorClipInfo(int layerIndex);
    // 0x060000DE  slot 65535  RVA 0x04E94BD0
    public void GetCurrentAnimatorClipInfo(int layerIndex, System.Collections.Generic.List<UnityEngine.AnimatorClipInfo> clips);
    // 0x060000DF  slot 65535  RVA 0x04E94C78
    private void GetAnimatorClipInfoInternal(int layerIndex, bool isCurrent, object clips);
    // 0x060000E0  slot 65535  RVA 0x04E94CE0
    public void GetNextAnimatorClipInfo(int layerIndex, System.Collections.Generic.List<UnityEngine.AnimatorClipInfo> clips);
    // 0x060000E1  slot 65535  RVA 0x04E94D88
    public bool IsInTransition(int layerIndex);
    // 0x060000E2  slot 65535  RVA 0x04E94DD8
    public UnityEngine.AnimatorControllerParameter[] get_parameters();
    // 0x060000E3  slot 65535  RVA 0x04E94E18
    public int get_parameterCount();
    // 0x060000E4  slot 65535  RVA 0x04E94E58
    public UnityEngine.AnimatorControllerParameter GetParameter(int index);
    // 0x060000E5  slot 65535  RVA 0x04E94F94
    public float get_feetPivotActive();
    // 0x060000E6  slot 65535  RVA 0x04E94FD4
    public void set_feetPivotActive(float value);
    // 0x060000E7  slot 65535  RVA 0x04E95024
    public float get_pivotWeight();
    // 0x060000E8  slot 65535  RVA 0x04E95064
    public UnityEngine.Vector3 get_pivotPosition();
    // 0x060000E9  slot 65535  RVA 0x04E95114
    private void MatchTarget(UnityEngine.Vector3 matchPosition, UnityEngine.Quaternion matchRotation, int targetBodyPart, UnityEngine.MatchTargetWeightMask weightMask, float startNormalizedTime, float targetNormalizedTime, bool completeMatch);
    // 0x060000EA  slot 65535  RVA 0x04E9524C
    public void MatchTarget(UnityEngine.Vector3 matchPosition, UnityEngine.Quaternion matchRotation, UnityEngine.AvatarTarget targetBodyPart, UnityEngine.MatchTargetWeightMask weightMask, float startNormalizedTime);
    // 0x060000EB  slot 65535  RVA 0x04E95284
    public void MatchTarget(UnityEngine.Vector3 matchPosition, UnityEngine.Quaternion matchRotation, UnityEngine.AvatarTarget targetBodyPart, UnityEngine.MatchTargetWeightMask weightMask, float startNormalizedTime, float targetNormalizedTime);
    // 0x060000EC  slot 65535  RVA 0x04E952A4
    public void MatchTarget(UnityEngine.Vector3 matchPosition, UnityEngine.Quaternion matchRotation, UnityEngine.AvatarTarget targetBodyPart, UnityEngine.MatchTargetWeightMask weightMask, float startNormalizedTime, float targetNormalizedTime, bool completeMatch);
    // 0x060000ED  slot 65535  RVA 0x04E952C4
    public void InterruptMatchTarget();
    // 0x060000EE  slot 65535  RVA 0x04E95308
    public void InterruptMatchTarget(bool completeMatch);
    // 0x060000EF  slot 65535  RVA 0x04E95358
    public bool get_isMatchingTarget();
    // 0x060000F0  slot 65535  RVA 0x04E95398
    public float get_speed();
    // 0x060000F1  slot 65535  RVA 0x04E953D8
    public void set_speed(float value);
    // 0x060000F2  slot 65535  RVA 0x04E95428
    public void ForceStateNormalizedTime(float normalizedTime);
    // 0x060000F3  slot 65535  RVA 0x04E954E8
    public void CrossFadeInFixedTime(string stateName, float fixedTransitionDuration);
    // 0x060000F4  slot 65535  RVA 0x04E95640
    public void CrossFadeInFixedTime(string stateName, float fixedTransitionDuration, int layer);
    // 0x060000F5  slot 65535  RVA 0x04E956DC
    public void CrossFadeInFixedTime(string stateName, float fixedTransitionDuration, int layer, float fixedTimeOffset);
    // 0x060000F6  slot 65535  RVA 0x04E9577C
    public void CrossFadeInFixedTime(string stateName, float fixedTransitionDuration, int layer, float fixedTimeOffset, float normalizedTransitionTime);
    // 0x060000F7  slot 65535  RVA 0x04E95828
    public void CrossFadeInFixedTime(int stateHashName, float fixedTransitionDuration, int layer, float fixedTimeOffset);
    // 0x060000F8  slot 65535  RVA 0x04E9589C
    public void CrossFadeInFixedTime(int stateHashName, float fixedTransitionDuration, int layer);
    // 0x060000F9  slot 65535  RVA 0x04E9590C
    public void CrossFadeInFixedTime(int stateHashName, float fixedTransitionDuration);
    // 0x060000FA  slot 65535  RVA 0x04E955C0
    public void CrossFadeInFixedTime(int stateHashName, float fixedTransitionDuration, int layer, float fixedTimeOffset, float normalizedTransitionTime);
    // 0x060000FB  slot 65535  RVA 0x04E95978
    public void WriteDefaultValues();
    // 0x060000FC  slot 65535  RVA 0x04E959B8
    public void CrossFade(string stateName, float normalizedTransitionDuration, int layer, float normalizedTimeOffset);
    // 0x060000FD  slot 65535  RVA 0x04E95A6C
    public void CrossFade(string stateName, float normalizedTransitionDuration, int layer);
    // 0x060000FE  slot 65535  RVA 0x04E95A7C
    public void CrossFade(string stateName, float normalizedTransitionDuration);
    // 0x060000FF  slot 65535  RVA 0x04E959C0
    public void CrossFade(string stateName, float normalizedTransitionDuration, int layer, float normalizedTimeOffset, float normalizedTransitionTime);
    // 0x06000100  slot 65535  RVA 0x04E95A90
    public void CrossFade(int stateHashName, float normalizedTransitionDuration, int layer, float normalizedTimeOffset, float normalizedTransitionTime);
    // 0x06000101  slot 65535  RVA 0x04E95B10
    public void CrossFade(int stateHashName, float normalizedTransitionDuration, int layer, float normalizedTimeOffset);
    // 0x06000102  slot 65535  RVA 0x04E95B84
    public void CrossFade(int stateHashName, float normalizedTransitionDuration, int layer);
    // 0x06000103  slot 65535  RVA 0x04E95BF8
    public void CrossFade(int stateHashName, float normalizedTransitionDuration);
    // 0x06000104  slot 65535  RVA 0x04E95C68
    public void PlayInFixedTime(string stateName, int layer);
    // 0x06000105  slot 65535  RVA 0x04E95D08
    public void PlayInFixedTime(string stateName);
    // 0x06000106  slot 65535  RVA 0x04E95C74
    public void PlayInFixedTime(string stateName, int layer, float fixedTime);
    // 0x06000107  slot 65535  RVA 0x04E95D18
    public void PlayInFixedTime(int stateNameHash, int layer, float fixedTime);
    // 0x06000108  slot 65535  RVA 0x04E95D80
    public void PlayInFixedTime(int stateNameHash, int layer);
    // 0x06000109  slot 65535  RVA 0x04E95DE0
    public void PlayInFixedTime(int stateNameHash);
    // 0x0600010A  slot 65535  RVA 0x04E95E3C
    public void Play(string stateName, int layer);
    // 0x0600010B  slot 65535  RVA 0x04E95EDC
    public void Play(string stateName);
    // 0x0600010C  slot 65535  RVA 0x04E95E48
    public void Play(string stateName, int layer, float normalizedTime);
    // 0x0600010D  slot 65535  RVA 0x04E95480
    public void Play(int stateNameHash, int layer, float normalizedTime);
    // 0x0600010E  slot 65535  RVA 0x04E95EEC
    public void Play(int stateNameHash, int layer);
    // 0x0600010F  slot 65535  RVA 0x04E95F4C
    public void Play(int stateNameHash);
    // 0x06000110  slot 65535  RVA 0x04E95FA8
    public void SetTarget(UnityEngine.AvatarTarget targetIndex, float targetNormalizedTime);
    // 0x06000111  slot 65535  RVA 0x04E96008
    public UnityEngine.Vector3 get_targetPosition();
    // 0x06000112  slot 65535  RVA 0x04E960B8
    public UnityEngine.Quaternion get_targetRotation();
    // 0x06000113  slot 65535  RVA 0x04E96164
    public bool IsControlled(UnityEngine.Transform transform);
    // 0x06000114  slot 65535  RVA 0x04E9616C
    internal bool IsBoneTransform(UnityEngine.Transform transform);
    // 0x06000115  slot 65535  RVA 0x04E961BC
    internal UnityEngine.Transform get_avatarRoot();
    // 0x06000116  slot 65535  RVA 0x04E961FC
    public UnityEngine.Transform GetBoneTransform(UnityEngine.HumanBodyBones humanBoneId);
    // 0x06000117  slot 65535  RVA 0x04E96324
    internal UnityEngine.Transform GetBoneTransformInternal(int humanBoneId);
    // 0x06000118  slot 65535  RVA 0x04E96374
    public UnityEngine.AnimatorCullingMode get_cullingMode();
    // 0x06000119  slot 65535  RVA 0x04E963B4
    public void set_cullingMode(UnityEngine.AnimatorCullingMode value);
    // 0x0600011A  slot 65535  RVA 0x04E96404
    public bool get_isCulling();
    // 0x0600011B  slot 65535  RVA 0x04E96444
    public void set_isCulling(bool value);
    // 0x0600011C  slot 65535  RVA 0x04E96494
    public void StartPlayback();
    // 0x0600011D  slot 65535  RVA 0x04E964D4
    public void StopPlayback();
    // 0x0600011E  slot 65535  RVA 0x04E96514
    public float get_playbackTime();
    // 0x0600011F  slot 65535  RVA 0x04E96554
    public void set_playbackTime(float value);
    // 0x06000120  slot 65535  RVA 0x04E965A4
    public void StartRecording(int frameCount);
    // 0x06000121  slot 65535  RVA 0x04E965F4
    public void StopRecording();
    // 0x06000122  slot 65535  RVA 0x04E96634
    public float get_recorderStartTime();
    // 0x06000123  slot 65535  RVA 0x04E966B4
    public void set_recorderStartTime(float value);
    // 0x06000124  slot 65535  RVA 0x04E96674
    private float GetRecorderStartTime();
    // 0x06000125  slot 65535  RVA 0x04E966B8
    public float get_recorderStopTime();
    // 0x06000126  slot 65535  RVA 0x04E96738
    public void set_recorderStopTime(float value);
    // 0x06000127  slot 65535  RVA 0x04E966F8
    private float GetRecorderStopTime();
    // 0x06000128  slot 65535  RVA 0x04E9673C
    public UnityEngine.AnimatorRecorderMode get_recorderMode();
    // 0x06000129  slot 65535  RVA 0x04E9677C
    public UnityEngine.RuntimeAnimatorController get_runtimeAnimatorController();
    // 0x0600012A  slot 65535  RVA 0x04E967BC
    public void set_runtimeAnimatorController(UnityEngine.RuntimeAnimatorController value);
    // 0x0600012B  slot 65535  RVA 0x04E9680C
    public bool get_hasBoundPlayables();
    // 0x0600012C  slot 65535  RVA 0x04E9684C
    internal void ClearInternalControllerPlayable();
    // 0x0600012D  slot 65535  RVA 0x04E9688C
    public bool HasState(int layerIndex, int stateID);
    // 0x0600012E  slot 65535  RVA 0x04E95580
    public static int StringToHash(string name);
    // 0x0600012F  slot 65535  RVA 0x04E968E4
    public UnityEngine.Avatar get_avatar();
    // 0x06000130  slot 65535  RVA 0x04E96924
    public void set_avatar(UnityEngine.Avatar value);
    // 0x06000131  slot 65535  RVA 0x04E96974
    internal string GetStats();
    // 0x06000132  slot 65535  RVA 0x04E969B4
    public UnityEngine.Playables.PlayableGraph get_playableGraph();
    // 0x06000133  slot 65535  RVA 0x04E96A0C
    private void GetCurrentGraph(UnityEngine.Playables.PlayableGraph graph);
    // 0x06000134  slot 65535  RVA 0x04E92FF8
    private void CheckIfInIKPass();
    // 0x06000135  slot 65535  RVA 0x04E96A9C
    private bool IsInIKPass();
    // 0x06000136  slot 65535  RVA 0x04E91B08
    private void SetFloatString(string name, float value);
    // 0x06000137  slot 65535  RVA 0x04E91CB8
    private void SetFloatID(int id, float value);
    // 0x06000138  slot 65535  RVA 0x04E919B8
    private float GetFloatString(string name);
    // 0x06000139  slot 65535  RVA 0x04E91A58
    private float GetFloatID(int id);
    // 0x0600013A  slot 65535  RVA 0x04E91FA0
    private void SetBoolString(string name, bool value);
    // 0x0600013B  slot 65535  RVA 0x04E92050
    private void SetBoolID(int id, bool value);
    // 0x0600013C  slot 65535  RVA 0x04E91E58
    private bool GetBoolString(string name);
    // 0x0600013D  slot 65535  RVA 0x04E91EF8
    private bool GetBoolID(int id);
    // 0x0600013E  slot 65535  RVA 0x04E92240
    private void SetIntegerString(string name, int value);
    // 0x0600013F  slot 65535  RVA 0x04E922F0
    private void SetIntegerID(int id, int value);
    // 0x06000140  slot 65535  RVA 0x04E920F8
    private int GetIntegerString(string name);
    // 0x06000141  slot 65535  RVA 0x04E92198
    private int GetIntegerID(int id);
    // 0x06000142  slot 65535  RVA 0x04E92398
    private void SetTriggerString(string name);
    // 0x06000143  slot 65535  RVA 0x04E92438
    private void SetTriggerID(int id);
    // 0x06000144  slot 65535  RVA 0x04E924D8
    private void ResetTriggerString(string name);
    // 0x06000145  slot 65535  RVA 0x04E92578
    private void ResetTriggerID(int id);
    // 0x06000146  slot 65535  RVA 0x04E92618
    private bool IsParameterControlledByCurveString(string name);
    // 0x06000147  slot 65535  RVA 0x04E926B8
    private bool IsParameterControlledByCurveID(int id);
    // 0x06000148  slot 65535  RVA 0x04E91BE0
    private void SetFloatStringDamp(string name, float value, float dampTime, float deltaTime);
    // 0x06000149  slot 65535  RVA 0x04E91D90
    private void SetFloatIDDamp(int id, float value, float dampTime, float deltaTime);
    // 0x0600014A  slot 65535  RVA 0x04E96ADC
    public bool get_layersAffectMassCenter();
    // 0x0600014B  slot 65535  RVA 0x04E96B1C
    public void set_layersAffectMassCenter(bool value);
    // 0x0600014C  slot 65535  RVA 0x04E96B6C
    public float get_leftFeetBottomHeight();
    // 0x0600014D  slot 65535  RVA 0x04E96BAC
    public float get_rightFeetBottomHeight();
    // 0x0600014E  slot 65535  RVA 0x04E96BEC
    internal bool get_supportsOnAnimatorMove();
    // 0x0600014F  slot 65535  RVA 0x04E96C2C
    internal void OnUpdateModeChanged();
    // 0x06000150  slot 65535  RVA 0x04E96C6C
    internal void OnCullingModeChanged();
    // 0x06000151  slot 65535  RVA 0x04E96CAC
    internal void WriteDefaultPose();
    // 0x06000152  slot 65535  RVA 0x04E96CEC
    public void Update(float deltaTime);
    // 0x06000153  slot 65535  RVA 0x04E96D3C
    public void Rebind();
    // 0x06000154  slot 65535  RVA 0x04E96D80
    private void Rebind(bool writeDefaultValues);
    // 0x06000155  slot 65535  RVA 0x04E96DD0
    public void ApplyBuiltinRootMotion();
    // 0x06000156  slot 65535  RVA 0x04E96E10
    internal void EvaluateController();
    // 0x06000157  slot 65535  RVA 0x04E96E54
    private void EvaluateController(float deltaTime);
    // 0x06000158  slot 65535  RVA 0x04E96EA4
    internal string GetCurrentStateName(int layerIndex);
    // 0x06000159  slot 65535  RVA 0x04E96F50
    internal string GetNextStateName(int layerIndex);
    // 0x0600015A  slot 65535  RVA 0x04E96EF8
    private string GetAnimatorStateName(int layerIndex, bool current);
    // 0x0600015B  slot 65535  RVA 0x04E96FA4
    internal string ResolveHash(int hash);
    // 0x0600015C  slot 65535  RVA 0x04E96A5C
    public bool get_logWarnings();
    // 0x0600015D  slot 65535  RVA 0x04E96FF4
    public void set_logWarnings(bool value);
    // 0x0600015E  slot 65535  RVA 0x04E97044
    public bool get_fireEvents();
    // 0x0600015F  slot 65535  RVA 0x04E97084
    public void set_fireEvents(bool value);
    // 0x06000160  slot 65535  RVA 0x04E970D4
    public bool get_keepAnimatorControllerStateOnDisable();
    // 0x06000161  slot 65535  RVA 0x04E97154
    public void set_keepAnimatorControllerStateOnDisable(bool value);
    // 0x06000162  slot 65535  RVA 0x04E97114
    public bool get_keepAnimatorStateOnDisable();
    // 0x06000163  slot 65535  RVA 0x04E971A4
    public void set_keepAnimatorStateOnDisable(bool value);
    // 0x06000164  slot 65535  RVA 0x04E971F4
    public UnityEngine.Vector3 GetVector(string name);
    // 0x06000165  slot 65535  RVA 0x04E971FC
    public UnityEngine.Vector3 GetVector(int id);
    // 0x06000166  slot 65535  RVA 0x04E97204
    public void SetVector(string name, UnityEngine.Vector3 value);
    // 0x06000167  slot 65535  RVA 0x04E97208
    public void SetVector(int id, UnityEngine.Vector3 value);
    // 0x06000168  slot 65535  RVA 0x04E9720C
    public UnityEngine.Quaternion GetQuaternion(string name);
    // 0x06000169  slot 65535  RVA 0x04E97214
    public UnityEngine.Quaternion GetQuaternion(int id);
    // 0x0600016A  slot 65535  RVA 0x04E9721C
    public void SetQuaternion(string name, UnityEngine.Quaternion value);
    // 0x0600016B  slot 65535  RVA 0x04E97220
    public void SetQuaternion(int id, UnityEngine.Quaternion value);
    // 0x0600016C  slot 65535  RVA 0x04E97224
    public void .ctor();
    // 0x0600016D  slot 65535  RVA 0x04E92768
    private void get_deltaPosition_Injected(UnityEngine.Vector3 ret);
    // 0x0600016E  slot 65535  RVA 0x04E92814
    private void get_deltaRotation_Injected(UnityEngine.Quaternion ret);
    // 0x0600016F  slot 65535  RVA 0x04E928C4
    private void get_velocity_Injected(UnityEngine.Vector3 ret);
    // 0x06000170  slot 65535  RVA 0x04E92974
    private void get_angularVelocity_Injected(UnityEngine.Vector3 ret);
    // 0x06000171  slot 65535  RVA 0x04E92A24
    private void get_rootPosition_Injected(UnityEngine.Vector3 ret);
    // 0x06000172  slot 65535  RVA 0x04E92ACC
    private void set_rootPosition_Injected(UnityEngine.Vector3 value);
    // 0x06000173  slot 65535  RVA 0x04E92B78
    private void get_rootRotation_Injected(UnityEngine.Quaternion ret);
    // 0x06000174  slot 65535  RVA 0x04E92C20
    private void set_rootRotation_Injected(UnityEngine.Quaternion value);
    // 0x06000175  slot 65535  RVA 0x04E931D8
    private void get_bodyPositionInternal_Injected(UnityEngine.Vector3 ret);
    // 0x06000176  slot 65535  RVA 0x04E93228
    private void set_bodyPositionInternal_Injected(UnityEngine.Vector3 value);
    // 0x06000177  slot 65535  RVA 0x04E933A4
    private void get_bodyRotationInternal_Injected(UnityEngine.Quaternion ret);
    // 0x06000178  slot 65535  RVA 0x04E933F4
    private void set_bodyRotationInternal_Injected(UnityEngine.Quaternion value);
    // 0x06000179  slot 65535  RVA 0x04E934E0
    private void GetGoalPosition_Injected(UnityEngine.AvatarIKGoal goal, UnityEngine.Vector3 ret);
    // 0x0600017A  slot 65535  RVA 0x04E935F4
    private void SetGoalPosition_Injected(UnityEngine.AvatarIKGoal goal, UnityEngine.Vector3 goalPosition);
    // 0x0600017B  slot 65535  RVA 0x04E936E4
    private void GetGoalRotation_Injected(UnityEngine.AvatarIKGoal goal, UnityEngine.Quaternion ret);
    // 0x0600017C  slot 65535  RVA 0x04E93800
    private void SetGoalRotation_Injected(UnityEngine.AvatarIKGoal goal, UnityEngine.Quaternion goalRotation);
    // 0x0600017D  slot 65535  RVA 0x04E93BC4
    private void GetHintPosition_Injected(UnityEngine.AvatarIKHint hint, UnityEngine.Vector3 ret);
    // 0x0600017E  slot 65535  RVA 0x04E93CD8
    private void SetHintPosition_Injected(UnityEngine.AvatarIKHint hint, UnityEngine.Vector3 hintPosition);
    // 0x0600017F  slot 65535  RVA 0x04E93F3C
    private void SetLookAtPositionInternal_Injected(UnityEngine.Vector3 lookAtPosition);
    // 0x06000180  slot 65535  RVA 0x04E9437C
    private void SetBoneLocalRotationInternal_Injected(int humanBoneId, UnityEngine.Quaternion rotation);
    // 0x06000181  slot 65535  RVA 0x04E950C4
    private void get_pivotPosition_Injected(UnityEngine.Vector3 ret);
    // 0x06000182  slot 65535  RVA 0x04E951B4
    private void MatchTarget_Injected(UnityEngine.Vector3 matchPosition, UnityEngine.Quaternion matchRotation, int targetBodyPart, UnityEngine.MatchTargetWeightMask weightMask, float startNormalizedTime, float targetNormalizedTime, bool completeMatch);
    // 0x06000183  slot 65535  RVA 0x04E96068
    private void get_targetPosition_Injected(UnityEngine.Vector3 ret);
    // 0x06000184  slot 65535  RVA 0x04E96114
    private void get_targetRotation_Injected(UnityEngine.Quaternion ret);
    // 0x1700002C
    public T isOptimizable { get; set; }
    // 0x1700002D
    public T isHuman { get; set; }
    // 0x1700002E
    public T hasRootMotion { get; set; }
    // 0x1700002F
    public T isRootPositionOrRotationControlledByCurves { get; set; }
    // 0x17000030
    public T humanScale { get; set; }
    // 0x17000031
    public T isInitialized { get; set; }
    // 0x17000032
    public T deltaPosition { get; set; }
    // 0x17000033
    public T deltaRotation { get; set; }
    // 0x17000034
    public FieldType velocity { get; set; }
    // 0x17000035
    public FieldType angularVelocity { get; set; }
    // 0x17000036
    public FieldType rootPosition { get; set; }
    // 0x17000037
    public T rootRotation { get; set; }
    // 0x17000038
    public T applyRootMotion { get; set; }
    // 0x17000039
    public T linearVelocityBlending { get; set; }
    // 0x1700003A
    public T animatePhysics { get; set; }
    // 0x1700003B
    public T updateMode { get; set; }
    // 0x1700003C
    public T hasTransformHierarchy { get; set; }
    // 0x1700003D
    public T allowConstantClipSamplingOptimization { get; set; }
    // 0x1700003E
    public T gravityWeight { get; set; }
    // 0x1700003F
    public T bodyPosition { get; set; }
    // 0x17000040
    public T bodyPositionInternal { get; set; }
    // 0x17000041
    public T bodyRotation { get; set; }
    // 0x17000042
    public T bodyRotationInternal { get; set; }
    // 0x17000043
    public T stabilizeFeet { get; set; }
    // 0x17000044
    public T layerCount { get; set; }
    // 0x17000045
    public T parameters { get; set; }
    // 0x17000046
    public TStateMachine parameterCount { get; set; }
    // 0x17000047
    public T feetPivotActive { get; set; }
    // 0x17000048
    public T pivotWeight { get; set; }
    // 0x17000049
    public T pivotPosition { get; set; }
    // 0x1700004A
    public K isMatchingTarget { get; set; }
    // 0x1700004B
    public T speed { get; set; }
    // 0x1700004C
    public T targetPosition { get; set; }
    // 0x1700004D
    public T targetRotation { get; set; }
    // 0x1700004E
    public T avatarRoot { get; set; }
    // 0x1700004F
    public T cullingMode { get; set; }
    // 0x17000050
    public T isCulling { get; set; }
    // 0x17000051
    public T playbackTime { get; set; }
    // 0x17000052
    public T recorderStartTime { get; set; }
    // 0x17000053
    public T recorderStopTime { get; set; }
    // 0x17000054
    public T recorderMode { get; set; }
    // 0x17000055
    public T runtimeAnimatorController { get; set; }
    // 0x17000056
    public T hasBoundPlayables { get; set; }
    // 0x17000057
    public T avatar { get; set; }
    // 0x17000058
    public T playableGraph { get; set; }
    // 0x17000059
    public T layersAffectMassCenter { get; set; }
    // 0x1700005A
    public T leftFeetBottomHeight { get; set; }
    // 0x1700005B
    public T rightFeetBottomHeight { get; set; }
    // 0x1700005C
    public T supportsOnAnimatorMove { get; set; }
    // 0x1700005D
    public T logWarnings { get; set; }
    // 0x1700005E
    public T fireEvents { get; set; }
    // 0x1700005F
    public T keepAnimatorControllerStateOnDisable { get; set; }
    // 0x17000060
    public CBType keepAnimatorStateOnDisable { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x0200001A
  public class AnimatorControllerParameter
  {
    // 0x04000057
    string m_Name;
    // 0x04000058
    UnityEngine.AnimatorControllerParameterType m_Type;
    // 0x04000059
    float m_DefaultFloat;
    // 0x0400005A
    int m_DefaultInt;
    // 0x0400005B
    bool m_DefaultBool;
    // 0x06000185  slot 65535  RVA 0x04E972C8
    public string get_name();
    // 0x06000186  slot 0  RVA 0x04E972D0
    public virtual bool Equals(object o);
    // 0x06000187  slot 2  RVA 0x04E973C4
    public virtual int GetHashCode();
    // 0x06000188  slot 65535  RVA 0x04E973E4
    public void .ctor();
    // 0x17000061
    public T name { get; set; }
  }
}

  // token 0x0200001C
  internal sealed class OnOverrideControllerDirtyCallback : System.MulticastDelegate
  {
    // 0x0600018A  slot 65535  RVA 0x04E99560
    public void .ctor(object object, System.IntPtr method);
    // 0x0600018B  slot 13  RVA 0x04E98D6C
    public virtual void Invoke();
    // 0x0600018C  slot 14  RVA 0x04E995C0
    public virtual System.IAsyncResult BeginInvoke(System.AsyncCallback callback, object object);
    // 0x0600018D  slot 15  RVA 0x04E995EC
    public virtual void EndInvoke(System.IAsyncResult result);
  }

namespace UnityEngine
{
  // token 0x0200001B
  public class AnimatorOverrideController : UnityEngine.RuntimeAnimatorController
  {
    // 0x0400005C
    OnOverrideControllerDirtyCallback OnOverrideControllerDirty;
    // 0x06000189  slot 65535  RVA 0x04E98D4C
    internal static void OnInvalidateOverrideController(UnityEngine.AnimatorOverrideController controller);
  }
}

namespace UnityEngine
{
  // token 0x0200001D
  public sealed enum HumanBodyBones
  {
    // 0x0400005D
    int value__;
    // 0x0400005E
    UnityEngine.HumanBodyBones Hips;
    // 0x0400005F
    UnityEngine.HumanBodyBones LeftUpperLeg;
    // 0x04000060
    UnityEngine.HumanBodyBones RightUpperLeg;
    // 0x04000061
    UnityEngine.HumanBodyBones LeftLowerLeg;
    // 0x04000062
    UnityEngine.HumanBodyBones RightLowerLeg;
    // 0x04000063
    UnityEngine.HumanBodyBones LeftFoot;
    // 0x04000064
    UnityEngine.HumanBodyBones RightFoot;
    // 0x04000065
    UnityEngine.HumanBodyBones Spine;
    // 0x04000066
    UnityEngine.HumanBodyBones Chest;
    // 0x04000067
    UnityEngine.HumanBodyBones UpperChest;
    // 0x04000068
    UnityEngine.HumanBodyBones Neck;
    // 0x04000069
    UnityEngine.HumanBodyBones Head;
    // 0x0400006A
    UnityEngine.HumanBodyBones LeftShoulder;
    // 0x0400006B
    UnityEngine.HumanBodyBones RightShoulder;
    // 0x0400006C
    UnityEngine.HumanBodyBones LeftUpperArm;
    // 0x0400006D
    UnityEngine.HumanBodyBones RightUpperArm;
    // 0x0400006E
    UnityEngine.HumanBodyBones LeftLowerArm;
    // 0x0400006F
    UnityEngine.HumanBodyBones RightLowerArm;
    // 0x04000070
    UnityEngine.HumanBodyBones LeftHand;
    // 0x04000071
    UnityEngine.HumanBodyBones RightHand;
    // 0x04000072
    UnityEngine.HumanBodyBones LeftToes;
    // 0x04000073
    UnityEngine.HumanBodyBones RightToes;
    // 0x04000074
    UnityEngine.HumanBodyBones LeftEye;
    // 0x04000075
    UnityEngine.HumanBodyBones RightEye;
    // 0x04000076
    UnityEngine.HumanBodyBones Jaw;
    // 0x04000077
    UnityEngine.HumanBodyBones LeftThumbProximal;
    // 0x04000078
    UnityEngine.HumanBodyBones LeftThumbIntermediate;
    // 0x04000079
    UnityEngine.HumanBodyBones LeftThumbDistal;
    // 0x0400007A
    UnityEngine.HumanBodyBones LeftIndexProximal;
    // 0x0400007B
    UnityEngine.HumanBodyBones LeftIndexIntermediate;
    // 0x0400007C
    UnityEngine.HumanBodyBones LeftIndexDistal;
    // 0x0400007D
    UnityEngine.HumanBodyBones LeftMiddleProximal;
    // 0x0400007E
    UnityEngine.HumanBodyBones LeftMiddleIntermediate;
    // 0x0400007F
    UnityEngine.HumanBodyBones LeftMiddleDistal;
    // 0x04000080
    UnityEngine.HumanBodyBones LeftRingProximal;
    // 0x04000081
    UnityEngine.HumanBodyBones LeftRingIntermediate;
    // 0x04000082
    UnityEngine.HumanBodyBones LeftRingDistal;
    // 0x04000083
    UnityEngine.HumanBodyBones LeftLittleProximal;
    // 0x04000084
    UnityEngine.HumanBodyBones LeftLittleIntermediate;
    // 0x04000085
    UnityEngine.HumanBodyBones LeftLittleDistal;
    // 0x04000086
    UnityEngine.HumanBodyBones RightThumbProximal;
    // 0x04000087
    UnityEngine.HumanBodyBones RightThumbIntermediate;
    // 0x04000088
    UnityEngine.HumanBodyBones RightThumbDistal;
    // 0x04000089
    UnityEngine.HumanBodyBones RightIndexProximal;
    // 0x0400008A
    UnityEngine.HumanBodyBones RightIndexIntermediate;
    // 0x0400008B
    UnityEngine.HumanBodyBones RightIndexDistal;
    // 0x0400008C
    UnityEngine.HumanBodyBones RightMiddleProximal;
    // 0x0400008D
    UnityEngine.HumanBodyBones RightMiddleIntermediate;
    // 0x0400008E
    UnityEngine.HumanBodyBones RightMiddleDistal;
    // 0x0400008F
    UnityEngine.HumanBodyBones RightRingProximal;
    // 0x04000090
    UnityEngine.HumanBodyBones RightRingIntermediate;
    // 0x04000091
    UnityEngine.HumanBodyBones RightRingDistal;
    // 0x04000092
    UnityEngine.HumanBodyBones RightLittleProximal;
    // 0x04000093
    UnityEngine.HumanBodyBones RightLittleIntermediate;
    // 0x04000094
    UnityEngine.HumanBodyBones RightLittleDistal;
    // 0x04000095
    UnityEngine.HumanBodyBones LastBone;
  }
}

namespace UnityEngine
{
  // token 0x0200001E
  public class Avatar
  {
    // 0x0600018E  slot 65535  RVA 0x04E990A8
    private void .ctor();
    // 0x0600018F  slot 65535  RVA 0x04E9910C
    public UnityEngine.HumanDescription get_humanDescription();
    // 0x06000190  slot 65535  RVA 0x04E99184
    private void get_humanDescription_Injected(UnityEngine.HumanDescription ret);
    // 0x17000062
    public T humanDescription { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x0200001F
  public sealed struct SkeletonBone
  {
    // 0x04000096
    string name;
    // 0x04000097
    string parentName;
    // 0x04000098
    UnityEngine.Vector3 position;
    // 0x04000099
    UnityEngine.Quaternion rotation;
    // 0x0400009A
    UnityEngine.Vector3 scale;
  }
}

namespace UnityEngine
{
  // token 0x02000020
  public sealed struct HumanLimit
  {
    // 0x0400009B
    UnityEngine.Vector3 m_Min;
    // 0x0400009C
    UnityEngine.Vector3 m_Max;
    // 0x0400009D
    UnityEngine.Vector3 m_Center;
    // 0x0400009E
    float m_AxisLength;
    // 0x0400009F
    int m_UseDefaultValues;
  }
}

namespace UnityEngine
{
  // token 0x02000021
  public sealed struct HumanBone
  {
    // 0x040000A0
    string m_BoneName;
    // 0x040000A1
    string m_HumanName;
    // 0x040000A2
    UnityEngine.HumanLimit limit;
  }
}

namespace UnityEngine
{
  // token 0x02000022
  public sealed struct HumanDescription
  {
    // 0x040000A3
    UnityEngine.HumanBone[] human;
    // 0x040000A4
    UnityEngine.SkeletonBone[] skeleton;
    // 0x040000A5
    float m_ArmTwist;
    // 0x040000A6
    float m_ForeArmTwist;
    // 0x040000A7
    float m_UpperLegTwist;
    // 0x040000A8
    float m_LegTwist;
    // 0x040000A9
    float m_ArmStretch;
    // 0x040000AA
    float m_LegStretch;
    // 0x040000AB
    float m_FeetSpacing;
    // 0x040000AC
    float m_GlobalScale;
    // 0x040000AD
    string m_RootMotionBoneName;
    // 0x040000AE
    bool m_HasTranslationDoF;
    // 0x040000AF
    bool m_HasExtraRoot;
    // 0x040000B0
    bool m_SkeletonHasParents;
  }
}

namespace UnityEngine
{
  // token 0x02000023
  public sealed enum AvatarMaskBodyPart
  {
    // 0x040000B1
    int value__;
    // 0x040000B2
    UnityEngine.AvatarMaskBodyPart Root;
    // 0x040000B3
    UnityEngine.AvatarMaskBodyPart Body;
    // 0x040000B4
    UnityEngine.AvatarMaskBodyPart Head;
    // 0x040000B5
    UnityEngine.AvatarMaskBodyPart LeftLeg;
    // 0x040000B6
    UnityEngine.AvatarMaskBodyPart RightLeg;
    // 0x040000B7
    UnityEngine.AvatarMaskBodyPart LeftArm;
    // 0x040000B8
    UnityEngine.AvatarMaskBodyPart RightArm;
    // 0x040000B9
    UnityEngine.AvatarMaskBodyPart LeftFingers;
    // 0x040000BA
    UnityEngine.AvatarMaskBodyPart RightFingers;
    // 0x040000BB
    UnityEngine.AvatarMaskBodyPart LeftFootIK;
    // 0x040000BC
    UnityEngine.AvatarMaskBodyPart RightFootIK;
    // 0x040000BD
    UnityEngine.AvatarMaskBodyPart LeftHandIK;
    // 0x040000BE
    UnityEngine.AvatarMaskBodyPart RightHandIK;
    // 0x040000BF
    UnityEngine.AvatarMaskBodyPart LastBodyPart;
  }
}

namespace UnityEngine
{
  // token 0x02000024
  public sealed class AvatarMask
  {
    // 0x06000191  slot 65535  RVA 0x04E991D4
    public bool GetHumanoidBodyPartActive(UnityEngine.AvatarMaskBodyPart index);
    // 0x06000192  slot 65535  RVA 0x04E99224
    public int get_transformCount();
    // 0x06000193  slot 65535  RVA 0x04E99264
    public string GetTransformPath(int index);
    // 0x06000194  slot 65535  RVA 0x04E992B4
    private float GetTransformWeight(int index);
    // 0x06000195  slot 65535  RVA 0x04E99304
    public bool GetTransformActive(int index);
    // 0x17000063
    public T transformCount { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000025
  public class HumanTrait
  {
    // 0x06000196  slot 65535  RVA 0x04E942D4
    internal static int GetBoneIndexFromMono(int humanId);
  }
}

namespace UnityEngine
{
  // token 0x02000026
  public class Motion
  {
    // 0x040000C0
    bool <isAnimatorMotion>k__BackingField;
    // 0x06000197  slot 65535  RVA 0x04E8DAD4
    protected void .ctor();
    // 0x06000198  slot 65535  RVA 0x04E99364
    public bool get_isLooping();
    // 0x17000064
    public T isLooping { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000027
  public class RuntimeAnimatorController
  {
    // 0x06000199  slot 65535  RVA 0x04E993A4
    protected void .ctor();
    // 0x0600019A  slot 65535  RVA 0x04E99408
    public UnityEngine.AnimationClip[] get_animationClips();
    // 0x17000065
    public T animationClips { get; set; }
  }
}

namespace UnityEngine.Animations
{
  // token 0x02000028
  public sealed interface AnimationPlayableBinding
  {
    // 0x0600019B  slot 65535  RVA 0x04E9061C
    public static UnityEngine.Playables.PlayableBinding Create(string name, UnityEngine.Object key);
    // 0x0600019C  slot 65535  RVA 0x04E90768
    private static UnityEngine.Playables.PlayableOutput CreateAnimationOutput(UnityEngine.Playables.PlayableGraph graph, string name);
  }
}

namespace UnityEngine.Animations
{
  // token 0x02000029
  public class NotKeyableAttribute : System.Attribute
  {
  }
}

namespace UnityEngine.Animations
{
  // token 0x0200002A
  public sealed struct AnimationClipPlayable
  {
    // 0x040000C1
    UnityEngine.Playables.PlayableHandle m_Handle;
    // 0x0600019D  slot 65535  RVA 0x04E8E548
    public static UnityEngine.Animations.AnimationClipPlayable Create(UnityEngine.Playables.PlayableGraph graph, UnityEngine.AnimationClip clip);
    // 0x0600019E  slot 65535  RVA 0x04E8E584
    private static UnityEngine.Playables.PlayableHandle CreateHandle(UnityEngine.Playables.PlayableGraph graph, UnityEngine.AnimationClip clip);
    // 0x0600019F  slot 65535  RVA 0x04E8E648
    internal void .ctor(UnityEngine.Playables.PlayableHandle handle);
    // 0x060001A0  slot 4  RVA 0x04E8E770
    public virtual sealed UnityEngine.Playables.PlayableHandle GetHandle();
    // 0x060001A1  slot 65535  RVA 0x04E8E77C
    public static UnityEngine.Playables.Playable op_Implicit(UnityEngine.Animations.AnimationClipPlayable playable);
    // 0x060001A2  slot 65535  RVA 0x04E8E7B0
    public static UnityEngine.Animations.AnimationClipPlayable op_Explicit(UnityEngine.Playables.Playable playable);
    // 0x060001A3  slot 5  RVA 0x04E8E7F8
    public virtual sealed bool Equals(UnityEngine.Animations.AnimationClipPlayable other);
    // 0x060001A4  slot 65535  RVA 0x04E8E87C
    public UnityEngine.AnimationClip GetAnimationClip();
    // 0x060001A5  slot 65535  RVA 0x04E8E8FC
    public void SetApplyFootIK(bool value);
    // 0x060001A6  slot 65535  RVA 0x04E8E99C
    internal void SetRemoveStartOffset(bool value);
    // 0x060001A7  slot 65535  RVA 0x04E8EA3C
    internal void SetOverrideLoopTime(bool value);
    // 0x060001A8  slot 65535  RVA 0x04E8EADC
    internal void SetLoopTime(bool value);
    // 0x060001A9  slot 65535  RVA 0x04E8E708
    private static bool CreateHandleInternal(UnityEngine.Playables.PlayableGraph graph, UnityEngine.AnimationClip clip, UnityEngine.Playables.PlayableHandle handle);
    // 0x060001AA  slot 65535  RVA 0x04E8E8BC
    private static UnityEngine.AnimationClip GetAnimationClipInternal(UnityEngine.Playables.PlayableHandle handle);
    // 0x060001AB  slot 65535  RVA 0x04E8E94C
    private static void SetApplyFootIKInternal(UnityEngine.Playables.PlayableHandle handle, bool value);
    // 0x060001AC  slot 65535  RVA 0x04E8E9EC
    private static void SetRemoveStartOffsetInternal(UnityEngine.Playables.PlayableHandle handle, bool value);
    // 0x060001AD  slot 65535  RVA 0x04E8EA8C
    private static void SetOverrideLoopTimeInternal(UnityEngine.Playables.PlayableHandle handle, bool value);
    // 0x060001AE  slot 65535  RVA 0x04E8EB2C
    private static void SetLoopTimeInternal(UnityEngine.Playables.PlayableHandle handle, bool value);
    // 0x060001AF  slot 65535  RVA 0x04E8EB7C
    private static bool CreateHandleInternal_Injected(UnityEngine.Playables.PlayableGraph graph, UnityEngine.AnimationClip clip, UnityEngine.Playables.PlayableHandle handle);
  }
}

namespace UnityEngine.Animations
{
  // token 0x0200002B
  public sealed struct AnimationHumanStream
  {
    // 0x040000C2
    System.IntPtr stream;
  }
}

namespace UnityEngine.Animations
{
  // token 0x0200002C
  public sealed struct AnimationLayerMixerPlayable
  {
    // 0x040000C3
    UnityEngine.Playables.PlayableHandle m_Handle;
    // 0x040000C4
    UnityEngine.Animations.AnimationLayerMixerPlayable m_NullPlayable;
    // 0x060001B0  slot 65535  RVA 0x04E8EC50
    public static UnityEngine.Animations.AnimationLayerMixerPlayable Create(UnityEngine.Playables.PlayableGraph graph, int inputCount);
    // 0x060001B1  slot 65535  RVA 0x04E8ECF4
    private static UnityEngine.Playables.PlayableHandle CreateHandle(UnityEngine.Playables.PlayableGraph graph, int inputCount);
    // 0x060001B2  slot 65535  RVA 0x04E8EDF4
    internal void .ctor(UnityEngine.Playables.PlayableHandle handle);
    // 0x060001B3  slot 4  RVA 0x04E8EF4C
    public virtual sealed UnityEngine.Playables.PlayableHandle GetHandle();
    // 0x060001B4  slot 65535  RVA 0x04E8EF58
    public static UnityEngine.Playables.Playable op_Implicit(UnityEngine.Animations.AnimationLayerMixerPlayable playable);
    // 0x060001B5  slot 5  RVA 0x04E8EF8C
    public virtual sealed bool Equals(UnityEngine.Animations.AnimationLayerMixerPlayable other);
    // 0x060001B6  slot 65535  RVA 0x04E8F010
    public void SetLayerAdditive(uint layerIndex, bool value);
    // 0x060001B7  slot 65535  RVA 0x04E8F1D4
    public void SetLayerMaskFromAvatarMask(uint layerIndex, UnityEngine.AvatarMask mask);
    // 0x060001B8  slot 65535  RVA 0x04E8EEB4
    private static bool CreateHandleInternal(UnityEngine.Playables.PlayableGraph graph, UnityEngine.Playables.PlayableHandle handle);
    // 0x060001B9  slot 65535  RVA 0x04E8F17C
    private static void SetLayerAdditiveInternal(UnityEngine.Playables.PlayableHandle handle, uint layerIndex, bool value);
    // 0x060001BA  slot 65535  RVA 0x04E8F3C8
    private static void SetLayerMaskFromAvatarMaskInternal(UnityEngine.Playables.PlayableHandle handle, uint layerIndex, UnityEngine.AvatarMask mask);
    // 0x060001BB  slot 65535  RVA 0x04E8F470
    private static void .cctor();
    // 0x060001BC  slot 65535  RVA 0x04E8F420
    private static bool CreateHandleInternal_Injected(UnityEngine.Playables.PlayableGraph graph, UnityEngine.Playables.PlayableHandle handle);
  }
}

namespace UnityEngine.Animations
{
  // token 0x0200002D
  public sealed struct AnimationMixerPlayable
  {
    // 0x040000C5
    UnityEngine.Playables.PlayableHandle m_Handle;
    // 0x040000C6
    UnityEngine.Animations.AnimationMixerPlayable m_NullPlayable;
    // 0x060001BD  slot 65535  RVA 0x04E8F518
    public static UnityEngine.Animations.AnimationMixerPlayable get_Null();
    // 0x060001BE  slot 65535  RVA 0x04E8F57C
    public static UnityEngine.Animations.AnimationMixerPlayable Create(UnityEngine.Playables.PlayableGraph graph, int inputCount, bool normalizeWeights);
    // 0x060001BF  slot 65535  RVA 0x04E8F630
    private static UnityEngine.Playables.PlayableHandle CreateHandle(UnityEngine.Playables.PlayableGraph graph, int inputCount, bool normalizeWeights);
    // 0x060001C0  slot 65535  RVA 0x04E8F740
    internal void .ctor(UnityEngine.Playables.PlayableHandle handle);
    // 0x060001C1  slot 4  RVA 0x04E8F8A8
    public virtual sealed UnityEngine.Playables.PlayableHandle GetHandle();
    // 0x060001C2  slot 65535  RVA 0x04E8F8B4
    public static UnityEngine.Playables.Playable op_Implicit(UnityEngine.Animations.AnimationMixerPlayable playable);
    // 0x060001C3  slot 65535  RVA 0x04E8F8E8
    public static UnityEngine.Animations.AnimationMixerPlayable op_Explicit(UnityEngine.Playables.Playable playable);
    // 0x060001C4  slot 5  RVA 0x04E8F930
    public virtual sealed bool Equals(UnityEngine.Animations.AnimationMixerPlayable other);
    // 0x060001C5  slot 65535  RVA 0x04E8F800
    private static bool CreateHandleInternal(UnityEngine.Playables.PlayableGraph graph, bool normalizeWeights, UnityEngine.Playables.PlayableHandle handle);
    // 0x060001C6  slot 65535  RVA 0x04E8FA0C
    private static void .cctor();
    // 0x060001C7  slot 65535  RVA 0x04E8F9B4
    private static bool CreateHandleInternal_Injected(UnityEngine.Playables.PlayableGraph graph, bool normalizeWeights, UnityEngine.Playables.PlayableHandle handle);
    // 0x17000066
    public T Null { get; set; }
  }
}

namespace UnityEngine.Animations
{
  // token 0x0200002E
  internal sealed struct AnimationMotionXToDeltaPlayable
  {
    // 0x040000C7
    UnityEngine.Playables.PlayableHandle m_Handle;
    // 0x040000C8
    UnityEngine.Animations.AnimationMotionXToDeltaPlayable m_NullPlayable;
    // 0x060001C8  slot 65535  RVA 0x04E8FAB4
    public static UnityEngine.Animations.AnimationMotionXToDeltaPlayable Create(UnityEngine.Playables.PlayableGraph graph);
    // 0x060001C9  slot 65535  RVA 0x04E8FB50
    private static UnityEngine.Playables.PlayableHandle CreateHandle(UnityEngine.Playables.PlayableGraph graph);
    // 0x060001CA  slot 65535  RVA 0x04E8FC4C
    private void .ctor(UnityEngine.Playables.PlayableHandle handle);
    // 0x060001CB  slot 4  RVA 0x04E8FDA4
    public virtual sealed UnityEngine.Playables.PlayableHandle GetHandle();
    // 0x060001CC  slot 65535  RVA 0x04E8FDB0
    public static UnityEngine.Playables.Playable op_Implicit(UnityEngine.Animations.AnimationMotionXToDeltaPlayable playable);
    // 0x060001CD  slot 5  RVA 0x04E8FDE4
    public virtual sealed bool Equals(UnityEngine.Animations.AnimationMotionXToDeltaPlayable other);
    // 0x060001CE  slot 65535  RVA 0x04E8FE68
    public void SetAbsoluteMotion(bool value);
    // 0x060001CF  slot 65535  RVA 0x04E8FD0C
    private static bool CreateHandleInternal(UnityEngine.Playables.PlayableGraph graph, UnityEngine.Playables.PlayableHandle handle);
    // 0x060001D0  slot 65535  RVA 0x04E8FEF8
    private static void SetAbsoluteMotionInternal(UnityEngine.Playables.PlayableHandle handle, bool value);
    // 0x060001D1  slot 65535  RVA 0x04E8FF98
    private static void .cctor();
    // 0x060001D2  slot 65535  RVA 0x04E8FF48
    private static bool CreateHandleInternal_Injected(UnityEngine.Playables.PlayableGraph graph, UnityEngine.Playables.PlayableHandle handle);
  }
}

namespace UnityEngine.Animations
{
  // token 0x0200002F
  internal sealed struct AnimationOffsetPlayable
  {
    // 0x040000C9
    UnityEngine.Playables.PlayableHandle m_Handle;
    // 0x040000CA
    UnityEngine.Animations.AnimationOffsetPlayable m_NullPlayable;
    // 0x060001D3  slot 65535  RVA 0x04E90040
    public static UnityEngine.Animations.AnimationOffsetPlayable Create(UnityEngine.Playables.PlayableGraph graph, UnityEngine.Vector3 position, UnityEngine.Quaternion rotation, int inputCount);
    // 0x060001D4  slot 65535  RVA 0x04E9013C
    private static UnityEngine.Playables.PlayableHandle CreateHandle(UnityEngine.Playables.PlayableGraph graph, UnityEngine.Vector3 position, UnityEngine.Quaternion rotation, int inputCount);
    // 0x060001D5  slot 65535  RVA 0x04E90294
    internal void .ctor(UnityEngine.Playables.PlayableHandle handle);
    // 0x060001D6  slot 4  RVA 0x04E90404
    public virtual sealed UnityEngine.Playables.PlayableHandle GetHandle();
    // 0x060001D7  slot 65535  RVA 0x04E90410
    public static UnityEngine.Playables.Playable op_Implicit(UnityEngine.Animations.AnimationOffsetPlayable playable);
    // 0x060001D8  slot 5  RVA 0x04E90444
    public virtual sealed bool Equals(UnityEngine.Animations.AnimationOffsetPlayable other);
    // 0x060001D9  slot 65535  RVA 0x04E90354
    private static bool CreateHandleInternal(UnityEngine.Playables.PlayableGraph graph, UnityEngine.Vector3 position, UnityEngine.Quaternion rotation, UnityEngine.Playables.PlayableHandle handle);
    // 0x060001DA  slot 65535  RVA 0x04E90574
    private static void .cctor();
    // 0x060001DB  slot 65535  RVA 0x04E9050C
    private static bool CreateHandleInternal_Injected(UnityEngine.Playables.PlayableGraph graph, UnityEngine.Vector3 position, UnityEngine.Quaternion rotation, UnityEngine.Playables.PlayableHandle handle);
  }
}

namespace UnityEngine.Animations
{
  // token 0x02000030
  public sealed interface AnimationPlayableExtensions
  {
    // 0x060001DC  slot 65535  no body
    public static void SetAnimatedProperties(U playable, UnityEngine.AnimationClip clip);
    // 0x060001DD  slot 65535  RVA 0x04E90894
    internal static void SetAnimatedPropertiesInternal(UnityEngine.Playables.PlayableHandle playable, UnityEngine.AnimationClip animatedProperties);
  }
}

namespace UnityEngine.Animations
{
  // token 0x02000031
  internal sealed interface AnimationPlayableGraphExtensions
  {
    // 0x060001DE  slot 65535  RVA 0x04E908E4
    internal static bool InternalCreateAnimationOutput(UnityEngine.Playables.PlayableGraph graph, string name, UnityEngine.Playables.PlayableOutputHandle handle);
  }
}

namespace UnityEngine.Animations
{
  // token 0x02000032
  public sealed struct AnimationPlayableOutput
  {
    // 0x040000CB
    UnityEngine.Playables.PlayableOutputHandle m_Handle;
    // 0x060001DF  slot 65535  RVA 0x04E907AC
    public static UnityEngine.Animations.AnimationPlayableOutput Create(UnityEngine.Playables.PlayableGraph graph, string name, UnityEngine.Animator target);
    // 0x060001E0  slot 65535  RVA 0x04E909C4
    internal void .ctor(UnityEngine.Playables.PlayableOutputHandle handle);
    // 0x060001E1  slot 65535  RVA 0x04E9093C
    public static UnityEngine.Animations.AnimationPlayableOutput get_Null();
    // 0x060001E2  slot 4  RVA 0x04E90AD4
    public virtual sealed UnityEngine.Playables.PlayableOutputHandle GetHandle();
    // 0x060001E3  slot 65535  RVA 0x04E90860
    public static UnityEngine.Playables.PlayableOutput op_Implicit(UnityEngine.Animations.AnimationPlayableOutput output);
    // 0x060001E4  slot 65535  RVA 0x04E90AE0
    public static UnityEngine.Animations.AnimationPlayableOutput op_Explicit(UnityEngine.Playables.PlayableOutput output);
    // 0x060001E5  slot 65535  RVA 0x04E90A84
    public void SetTarget(UnityEngine.Animator value);
    // 0x060001E6  slot 65535  RVA 0x04E90B28
    private static void InternalSetTarget(UnityEngine.Playables.PlayableOutputHandle handle, UnityEngine.Animator target);
    // 0x17000067
    public T Null { get; set; }
  }
}

namespace UnityEngine.Animations
{
  // token 0x02000033
  internal sealed struct AnimationPosePlayable
  {
    // 0x040000CC
    UnityEngine.Playables.PlayableHandle m_Handle;
    // 0x040000CD
    UnityEngine.Animations.AnimationPosePlayable m_NullPlayable;
    // 0x060001E7  slot 65535  RVA 0x04E90B78
    internal void .ctor(UnityEngine.Playables.PlayableHandle handle);
    // 0x060001E8  slot 4  RVA 0x04E90C38
    public virtual sealed UnityEngine.Playables.PlayableHandle GetHandle();
    // 0x060001E9  slot 5  RVA 0x04E90C44
    public virtual sealed bool Equals(UnityEngine.Animations.AnimationPosePlayable other);
    // 0x060001EA  slot 65535  RVA 0x04E90D0C
    private static void .cctor();
  }
}

namespace UnityEngine.Animations
{
  // token 0x02000034
  internal sealed struct AnimationRemoveScalePlayable
  {
    // 0x040000CE
    UnityEngine.Playables.PlayableHandle m_Handle;
    // 0x040000CF
    UnityEngine.Animations.AnimationRemoveScalePlayable m_NullPlayable;
    // 0x060001EB  slot 65535  RVA 0x04E90DB4
    public static UnityEngine.Animations.AnimationRemoveScalePlayable Create(UnityEngine.Playables.PlayableGraph graph, int inputCount);
    // 0x060001EC  slot 65535  RVA 0x04E90E58
    private static UnityEngine.Playables.PlayableHandle CreateHandle(UnityEngine.Playables.PlayableGraph graph, int inputCount);
    // 0x060001ED  slot 65535  RVA 0x04E90F58
    internal void .ctor(UnityEngine.Playables.PlayableHandle handle);
    // 0x060001EE  slot 4  RVA 0x04E910B0
    public virtual sealed UnityEngine.Playables.PlayableHandle GetHandle();
    // 0x060001EF  slot 65535  RVA 0x04E910BC
    public static UnityEngine.Playables.Playable op_Implicit(UnityEngine.Animations.AnimationRemoveScalePlayable playable);
    // 0x060001F0  slot 5  RVA 0x04E910F0
    public virtual sealed bool Equals(UnityEngine.Animations.AnimationRemoveScalePlayable other);
    // 0x060001F1  slot 65535  RVA 0x04E91018
    private static bool CreateHandleInternal(UnityEngine.Playables.PlayableGraph graph, UnityEngine.Playables.PlayableHandle handle);
    // 0x060001F2  slot 65535  RVA 0x04E91208
    private static void .cctor();
    // 0x060001F3  slot 65535  RVA 0x04E911B8
    private static bool CreateHandleInternal_Injected(UnityEngine.Playables.PlayableGraph graph, UnityEngine.Playables.PlayableHandle handle);
  }
}

namespace UnityEngine.Animations
{
  // token 0x02000035
  public sealed struct AnimationScriptPlayable
  {
    // 0x040000D0
    UnityEngine.Playables.PlayableHandle m_Handle;
    // 0x040000D1
    UnityEngine.Animations.AnimationScriptPlayable m_NullPlayable;
    // 0x060001F4  slot 65535  RVA 0x04E912B0
    internal void .ctor(UnityEngine.Playables.PlayableHandle handle);
    // 0x060001F5  slot 4  RVA 0x04E91370
    public virtual sealed UnityEngine.Playables.PlayableHandle GetHandle();
    // 0x060001F6  slot 5  RVA 0x04E9137C
    public virtual sealed bool Equals(UnityEngine.Animations.AnimationScriptPlayable other);
    // 0x060001F7  slot 65535  RVA 0x04E91400
    private static void .cctor();
  }
}

namespace UnityEngine.Animations
{
  // token 0x02000036
  public sealed struct AnimationStream
  {
    // 0x040000D2
    uint m_AnimatorBindingsVersion;
    // 0x040000D3
    System.IntPtr constant;
    // 0x040000D4
    System.IntPtr input;
    // 0x040000D5
    System.IntPtr output;
    // 0x040000D6
    System.IntPtr workspace;
    // 0x040000D7
    System.IntPtr inputStreamAccessor;
    // 0x040000D8
    System.IntPtr animationHandleBinder;
  }
}

namespace UnityEngine.Animations
{
  // token 0x02000037
  public sealed struct AnimatorControllerPlayable
  {
    // 0x040000D9
    UnityEngine.Playables.PlayableHandle m_Handle;
    // 0x040000DA
    UnityEngine.Animations.AnimatorControllerPlayable m_NullPlayable;
    // 0x060001F8  slot 65535  RVA 0x04E97438
    public static UnityEngine.Animations.AnimatorControllerPlayable get_Null();
    // 0x060001F9  slot 65535  RVA 0x04E9749C
    public static UnityEngine.Animations.AnimatorControllerPlayable Create(UnityEngine.Playables.PlayableGraph graph, UnityEngine.RuntimeAnimatorController controller);
    // 0x060001FA  slot 65535  RVA 0x04E97540
    private static UnityEngine.Playables.PlayableHandle CreateHandle(UnityEngine.Playables.PlayableGraph graph, UnityEngine.RuntimeAnimatorController controller);
    // 0x060001FB  slot 65535  RVA 0x04E97634
    internal void .ctor(UnityEngine.Playables.PlayableHandle handle);
    // 0x060001FC  slot 4  RVA 0x04E97864
    public virtual sealed UnityEngine.Playables.PlayableHandle GetHandle();
    // 0x060001FD  slot 65535  RVA 0x04E97760
    public void SetHandle(UnityEngine.Playables.PlayableHandle handle);
    // 0x060001FE  slot 5  RVA 0x04E97870
    public virtual sealed bool Equals(UnityEngine.Animations.AnimatorControllerPlayable other);
    // 0x060001FF  slot 65535  RVA 0x04E978F4
    public float GetFloat(string name);
    // 0x06000200  slot 65535  RVA 0x04E979D4
    public void SetFloat(string name, float value);
    // 0x06000201  slot 65535  RVA 0x04E97AD4
    public bool GetBool(string name);
    // 0x06000202  slot 65535  RVA 0x04E97BB4
    public void SetBool(string name, bool value);
    // 0x06000203  slot 65535  RVA 0x04E97CA4
    public void SetBool(int id, bool value);
    // 0x06000204  slot 65535  RVA 0x04E97D94
    public int GetInteger(string name);
    // 0x06000205  slot 65535  RVA 0x04E97E74
    public void SetInteger(string name, int value);
    // 0x06000206  slot 65535  RVA 0x04E97F64
    public UnityEngine.AnimatorStateInfo GetCurrentAnimatorStateInfo(int layerIndex);
    // 0x06000207  slot 65535  RVA 0x04E980D4
    public UnityEngine.AnimatorStateInfo GetNextAnimatorStateInfo(int layerIndex);
    // 0x06000208  slot 65535  RVA 0x04E98244
    public UnityEngine.AnimatorTransitionInfo GetAnimatorTransitionInfo(int layerIndex);
    // 0x06000209  slot 65535  RVA 0x04E9838C
    public UnityEngine.AnimatorClipInfo[] GetCurrentAnimatorClipInfo(int layerIndex);
    // 0x0600020A  slot 65535  RVA 0x04E9846C
    public bool IsInTransition(int layerIndex);
    // 0x0600020B  slot 65535  RVA 0x04E9854C
    public void CrossFadeInFixedTime(string stateName, float transitionDuration, int layer, float fixedTime);
    // 0x0600020C  slot 65535  RVA 0x04E986D8
    public void CrossFade(string stateName, float transitionDuration, int layer, float normalizedTime);
    // 0x0600020D  slot 65535  RVA 0x04E98824
    public void PlayInFixedTime(string stateName, int layer, float fixedTime);
    // 0x0600020E  slot 65535  RVA 0x04E98960
    public void Play(string stateName, int layer, float normalizedTime);
    // 0x0600020F  slot 65535  RVA 0x04E98A9C
    public void Play(int stateNameHash, int layer, float normalizedTime);
    // 0x06000210  slot 65535  RVA 0x04E976B8
    private static bool CreateHandleInternal(UnityEngine.Playables.PlayableGraph graph, UnityEngine.RuntimeAnimatorController controller, UnityEngine.Playables.PlayableHandle handle);
    // 0x06000211  slot 65535  RVA 0x04E9800C
    private static UnityEngine.AnimatorStateInfo GetCurrentAnimatorStateInfoInternal(UnityEngine.Playables.PlayableHandle handle, int layerIndex);
    // 0x06000212  slot 65535  RVA 0x04E9817C
    private static UnityEngine.AnimatorStateInfo GetNextAnimatorStateInfoInternal(UnityEngine.Playables.PlayableHandle handle, int layerIndex);
    // 0x06000213  slot 65535  RVA 0x04E982D8
    private static UnityEngine.AnimatorTransitionInfo GetAnimatorTransitionInfoInternal(UnityEngine.Playables.PlayableHandle handle, int layerIndex);
    // 0x06000214  slot 65535  RVA 0x04E9841C
    private static UnityEngine.AnimatorClipInfo[] GetCurrentAnimatorClipInfoInternal(UnityEngine.Playables.PlayableHandle handle, int layerIndex);
    // 0x06000215  slot 65535  RVA 0x04E984FC
    private static bool IsInTransitionInternal(UnityEngine.Playables.PlayableHandle handle, int layerIndex);
    // 0x06000216  slot 65535  RVA 0x04E98628
    private static int StringToHash(string name);
    // 0x06000217  slot 65535  RVA 0x04E98668
    private static void CrossFadeInFixedTimeInternal(UnityEngine.Playables.PlayableHandle handle, int stateNameHash, float transitionDuration, int layer, float fixedTime);
    // 0x06000218  slot 65535  RVA 0x04E987B4
    private static void CrossFadeInternal(UnityEngine.Playables.PlayableHandle handle, int stateNameHash, float transitionDuration, int layer, float normalizedTime);
    // 0x06000219  slot 65535  RVA 0x04E988F8
    private static void PlayInFixedTimeInternal(UnityEngine.Playables.PlayableHandle handle, int stateNameHash, int layer, float fixedTime);
    // 0x0600021A  slot 65535  RVA 0x04E98A34
    private static void PlayInternal(UnityEngine.Playables.PlayableHandle handle, int stateNameHash, int layer, float normalizedTime);
    // 0x0600021B  slot 65535  RVA 0x04E97A74
    private static void SetFloatString(UnityEngine.Playables.PlayableHandle handle, string name, float value);
    // 0x0600021C  slot 65535  RVA 0x04E97984
    private static float GetFloatString(UnityEngine.Playables.PlayableHandle handle, string name);
    // 0x0600021D  slot 65535  RVA 0x04E97C4C
    private static void SetBoolString(UnityEngine.Playables.PlayableHandle handle, string name, bool value);
    // 0x0600021E  slot 65535  RVA 0x04E97D3C
    private static void SetBoolID(UnityEngine.Playables.PlayableHandle handle, int id, bool value);
    // 0x0600021F  slot 65535  RVA 0x04E97B64
    private static bool GetBoolString(UnityEngine.Playables.PlayableHandle handle, string name);
    // 0x06000220  slot 65535  RVA 0x04E97F0C
    private static void SetIntegerString(UnityEngine.Playables.PlayableHandle handle, string name, int value);
    // 0x06000221  slot 65535  RVA 0x04E97E24
    private static int GetIntegerString(UnityEngine.Playables.PlayableHandle handle, string name);
    // 0x06000222  slot 65535  RVA 0x04E98CA4
    private static void .cctor();
    // 0x06000223  slot 65535  RVA 0x04E98B44
    private static bool CreateHandleInternal_Injected(UnityEngine.Playables.PlayableGraph graph, UnityEngine.RuntimeAnimatorController controller, UnityEngine.Playables.PlayableHandle handle);
    // 0x06000224  slot 65535  RVA 0x04E98B9C
    private static void GetCurrentAnimatorStateInfoInternal_Injected(UnityEngine.Playables.PlayableHandle handle, int layerIndex, UnityEngine.AnimatorStateInfo ret);
    // 0x06000225  slot 65535  RVA 0x04E98BF4
    private static void GetNextAnimatorStateInfoInternal_Injected(UnityEngine.Playables.PlayableHandle handle, int layerIndex, UnityEngine.AnimatorStateInfo ret);
    // 0x06000226  slot 65535  RVA 0x04E98C4C
    private static void GetAnimatorTransitionInfoInternal_Injected(UnityEngine.Playables.PlayableHandle handle, int layerIndex, UnityEngine.AnimatorTransitionInfo ret);
    // 0x17000068
    public T Null { get; set; }
  }
}