// Unity.Timeline.dll (91 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace UnityEngine.Timeline
{
  // token 0x02000002
  internal class ActivationMixerPlayable : UnityEngine.Playables.PlayableBehaviour
  {
    // 0x04000001
    PostPlaybackState m_PostPlaybackState;
    // 0x04000002
    bool m_BoundGameObjectInitialStateIsActive;
    // 0x04000003
    UnityEngine.GameObject m_BoundGameObject;
    // 0x06000001  slot 65535  RVA 0x034D23DC
    public static UnityEngine.Playables.ScriptPlayable<UnityEngine.Timeline.ActivationMixerPlayable> Create(UnityEngine.Playables.PlayableGraph graph, int inputCount);
    // 0x06000002  slot 65535  RVA 0x034D246C
    public void set_postPlaybackState(PostPlaybackState value);
    // 0x06000003  slot 16  RVA 0x034D2474
    public virtual void OnPlayableDestroy(UnityEngine.Playables.Playable playable);
    // 0x06000004  slot 20  RVA 0x034D2540
    public virtual void ProcessFrame(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info, object playerData);
    // 0x06000005  slot 65535  RVA 0x034D2718
    public void .ctor();
    // 0x17000001
    public void postPlaybackState { get; set; }
  }
}

namespace UnityEngine.Timeline
{
  // token 0x02000003
  internal class ActivationPlayableAsset : UnityEngine.Playables.PlayableAsset
  {
    // 0x06000006  slot 9  RVA 0x034D2720
    public virtual sealed UnityEngine.Timeline.ClipCaps get_clipCaps();
    // 0x06000007  slot 6  RVA 0x034D2728
    public virtual UnityEngine.Playables.Playable CreatePlayable(UnityEngine.Playables.PlayableGraph graph, UnityEngine.GameObject go);
    // 0x06000008  slot 65535  RVA 0x034D27A0
    public void .ctor();
    // 0x17000002
    public T clipCaps { get; set; }
  }
}

  // token 0x02000005
  public sealed enum PostPlaybackState
  {
    // 0x04000006
    int value__;
    // 0x04000007
    PostPlaybackState Active;
    // 0x04000008
    PostPlaybackState Inactive;
    // 0x04000009
    PostPlaybackState Revert;
    // 0x0400000A
    PostPlaybackState LeaveAsIs;
  }

namespace UnityEngine.Timeline
{
  // token 0x02000004
  public class ActivationTrack : UnityEngine.Timeline.TrackAsset
  {
    // 0x04000004
    PostPlaybackState m_PostPlaybackState;
    // 0x04000005
    UnityEngine.Timeline.ActivationMixerPlayable m_ActivationMixer;
    // 0x06000009  slot 32  RVA 0x034D27A8
    internal abstract bool CanCompileClips();
    // 0x0600000A  slot 65535  RVA 0x034D28C0
    public PostPlaybackState get_postPlaybackState();
    // 0x0600000B  slot 65535  RVA 0x034D28C8
    public void set_postPlaybackState(PostPlaybackState value);
    // 0x0600000C  slot 23  RVA 0x034D28F0
    public virtual UnityEngine.Playables.Playable CreateTrackMixer(UnityEngine.Playables.PlayableGraph graph, UnityEngine.GameObject go, int inputCount);
    // 0x0600000D  slot 65535  RVA 0x034D28DC
    internal void UpdateTrackMode();
    // 0x0600000E  slot 28  RVA 0x034D29E0
    public virtual void GatherProperties(UnityEngine.Playables.PlayableDirector director, UnityEngine.Timeline.IPropertyCollector driver);
    // 0x0600000F  slot 29  RVA 0x034D2CB4
    protected virtual void OnCreateClip(UnityEngine.Timeline.TimelineClip clip);
    // 0x06000010  slot 65535  RVA 0x034D2D0C
    public void .ctor();
    // 0x17000003
    public T postPlaybackState { get; set; }
  }
}

  // token 0x02000007
  private sealed struct WeightInfo
  {
    // 0x0400000D
    UnityEngine.Playables.Playable mixer;
    // 0x0400000E
    UnityEngine.Playables.Playable parentMixer;
    // 0x0400000F
    int port;
  }

namespace UnityEngine.Timeline
{
  // token 0x02000006
  internal class AnimationOutputWeightProcessor
  {
    // 0x0400000B
    UnityEngine.Animations.AnimationPlayableOutput m_Output;
    // 0x0400000C
    System.Collections.Generic.List<WeightInfo> m_Mixers;
    // 0x06000011  slot 65535  RVA 0x034D2E40
    public void .ctor(UnityEngine.Animations.AnimationPlayableOutput output);
    // 0x06000012  slot 65535  RVA 0x034D2EFC
    private void FindMixers();
    // 0x06000013  slot 65535  RVA 0x034D2FF0
    private void FindMixers(UnityEngine.Playables.Playable parent, int port, UnityEngine.Playables.Playable node);
    // 0x06000014  slot 4  RVA 0x034D3278
    public virtual sealed void Evaluate();
  }
}

  // token 0x02000009
  public sealed enum LoopMode
  {
    // 0x0400001C
    int value__;
    // 0x0400001D
    LoopMode UseSourceAsset;
    // 0x0400001E
    LoopMode On;
    // 0x0400001F
    LoopMode Off;
  }

  // token 0x0200000A
  private sealed interface AnimationPlayableAssetUpgrade
  {
    // 0x06000039  slot 65535  RVA 0x034D4414
    public static void ConvertRotationToEuler(UnityEngine.Timeline.AnimationPlayableAsset asset);
  }

  // token 0x0200000B
  private sealed class <get_outputs>d__45
  {
    // 0x04000020
    int <>1__state;
    // 0x04000021
    UnityEngine.Playables.PlayableBinding <>2__current;
    // 0x04000022
    int <>l__initialThreadId;
    // 0x04000023
    UnityEngine.Timeline.AnimationPlayableAsset <>4__this;
    // 0x0600003A  slot 65535  RVA 0x034D3B38
    public void .ctor(int <>1__state);
    // 0x0600003B  slot 7  RVA 0x034EF94C
    private virtual sealed void System.IDisposable.Dispose();
    // 0x0600003C  slot 8  RVA 0x034EF950
    private virtual sealed bool MoveNext();
    // 0x0600003D  slot 6  RVA 0x034EF9E0
    private virtual sealed UnityEngine.Playables.PlayableBinding System.Collections.Generic.IEnumerator<UnityEngine.Playables.PlayableBinding>.get_Current();
    // 0x0600003E  slot 10  RVA 0x034EF9F0
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x0600003F  slot 9  RVA 0x034EFA30
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x06000040  slot 4  RVA 0x034EFA94
    private virtual sealed System.Collections.Generic.IEnumerator<UnityEngine.Playables.PlayableBinding> System.Collections.Generic.IEnumerable<UnityEngine.Playables.PlayableBinding>.GetEnumerator();
    // 0x06000041  slot 5  RVA 0x034EFB3C
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x17000012
    public T System.Collections.Generic.IEnumerator<UnityEngine.Playables.PlayableBinding>.Current { get; set; }
    // 0x17000013
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace UnityEngine.Timeline
{
  // token 0x02000008
  public class AnimationPlayableAsset : UnityEngine.Playables.PlayableAsset
  {
    // 0x04000010
    UnityEngine.AnimationClip m_Clip;
    // 0x04000011
    UnityEngine.Vector3 m_Position;
    // 0x04000012
    UnityEngine.Vector3 m_EulerAngles;
    // 0x04000013
    bool m_UseTrackMatchFields;
    // 0x04000014
    UnityEngine.Timeline.MatchTargetFields m_MatchTargetFields;
    // 0x04000015
    bool m_RemoveStartOffset;
    // 0x04000016
    bool m_ApplyFootIK;
    // 0x04000017
    LoopMode m_Loop;
    // 0x04000018
    UnityEngine.Timeline.AppliedOffsetMode <appliedOffsetMode>k__BackingField;
    // 0x04000019
    int k_LatestVersion;
    // 0x0400001A
    int m_Version;
    // 0x0400001B
    UnityEngine.Quaternion m_Rotation;
    // 0x06000015  slot 65535  RVA 0x034D3570
    public UnityEngine.Vector3 get_position();
    // 0x06000016  slot 65535  RVA 0x034D357C
    public void set_position(UnityEngine.Vector3 value);
    // 0x06000017  slot 65535  RVA 0x034D3588
    public UnityEngine.Quaternion get_rotation();
    // 0x06000018  slot 65535  RVA 0x034D3598
    public void set_rotation(UnityEngine.Quaternion value);
    // 0x06000019  slot 65535  RVA 0x034D35D8
    public UnityEngine.Vector3 get_eulerAngles();
    // 0x0600001A  slot 65535  RVA 0x034D35E4
    public void set_eulerAngles(UnityEngine.Vector3 value);
    // 0x0600001B  slot 65535  RVA 0x034D35F0
    public bool get_useTrackMatchFields();
    // 0x0600001C  slot 65535  RVA 0x034D35F8
    public void set_useTrackMatchFields(bool value);
    // 0x0600001D  slot 65535  RVA 0x034D3604
    public UnityEngine.Timeline.MatchTargetFields get_matchTargetFields();
    // 0x0600001E  slot 65535  RVA 0x034D360C
    public void set_matchTargetFields(UnityEngine.Timeline.MatchTargetFields value);
    // 0x0600001F  slot 65535  RVA 0x034D3614
    public bool get_removeStartOffset();
    // 0x06000020  slot 65535  RVA 0x034D361C
    public void set_removeStartOffset(bool value);
    // 0x06000021  slot 65535  RVA 0x034D3628
    public bool get_applyFootIK();
    // 0x06000022  slot 65535  RVA 0x034D3630
    public void set_applyFootIK(bool value);
    // 0x06000023  slot 65535  RVA 0x034D363C
    public LoopMode get_loop();
    // 0x06000024  slot 65535  RVA 0x034D3644
    public void set_loop(LoopMode value);
    // 0x06000025  slot 65535  RVA 0x034D364C
    internal bool get_hasRootTransforms();
    // 0x06000026  slot 65535  RVA 0x034D37DC
    internal UnityEngine.Timeline.AppliedOffsetMode get_appliedOffsetMode();
    // 0x06000027  slot 65535  RVA 0x034D37E4
    internal void set_appliedOffsetMode(UnityEngine.Timeline.AppliedOffsetMode value);
    // 0x06000028  slot 65535  RVA 0x034D37EC
    public UnityEngine.AnimationClip get_clip();
    // 0x06000029  slot 65535  RVA 0x034D37F4
    public void set_clip(UnityEngine.AnimationClip value);
    // 0x0600002A  slot 7  RVA 0x034D38C0
    public virtual double get_duration();
    // 0x0600002B  slot 8  RVA 0x034D3ABC
    public virtual System.Collections.Generic.IEnumerable<UnityEngine.Playables.PlayableBinding> get_outputs();
    // 0x0600002C  slot 6  RVA 0x034D3B70
    public virtual UnityEngine.Playables.Playable CreatePlayable(UnityEngine.Playables.PlayableGraph graph, UnityEngine.GameObject go);
    // 0x0600002D  slot 65535  RVA 0x034D3C5C
    internal static UnityEngine.Playables.Playable CreatePlayable(UnityEngine.Playables.PlayableGraph graph, UnityEngine.AnimationClip clip, UnityEngine.Vector3 positionOffset, UnityEngine.Vector3 eulerOffset, bool removeStartOffset, UnityEngine.Timeline.AppliedOffsetMode mode, bool applyFootIK, LoopMode loop);
    // 0x0600002E  slot 65535  RVA 0x034D4070
    private static bool ShouldApplyOffset(UnityEngine.Timeline.AppliedOffsetMode mode, UnityEngine.AnimationClip clip);
    // 0x0600002F  slot 65535  RVA 0x034D4050
    private static bool ShouldApplyScaleRemove(UnityEngine.Timeline.AppliedOffsetMode mode);
    // 0x06000030  slot 9  RVA 0x034D40FC
    public virtual sealed UnityEngine.Timeline.ClipCaps get_clipCaps();
    // 0x06000031  slot 65535  RVA 0x034D4200
    public void ResetOffsets();
    // 0x06000032  slot 10  RVA 0x034D423C
    public virtual sealed void GatherProperties(UnityEngine.Playables.PlayableDirector director, UnityEngine.Timeline.IPropertyCollector driver);
    // 0x06000033  slot 65535  RVA 0x034D3704
    internal static bool HasRootTransforms(UnityEngine.AnimationClip clip);
    // 0x06000034  slot 11  RVA 0x034D42FC
    private virtual sealed void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize();
    // 0x06000035  slot 12  RVA 0x034D4368
    private virtual sealed void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize();
    // 0x06000036  slot 65535  RVA 0x034D4404
    private void OnUpgradeFromVersion(int oldVersion);
    // 0x06000037  slot 65535  RVA 0x034D444C
    public void .ctor();
    // 0x06000038  slot 65535  RVA 0x034D4500
    private static void .cctor();
    // 0x17000004
    public T position { get; set; }
    // 0x17000005
    public T rotation { get; set; }
    // 0x17000006
    public T eulerAngles { get; set; }
    // 0x17000007
    public T useTrackMatchFields { get; set; }
    // 0x17000008
    public T matchTargetFields { get; set; }
    // 0x17000009
    public T removeStartOffset { get; set; }
    // 0x1700000A
    public TProcessor applyFootIK { get; set; }
    // 0x1700000B
    public FieldType loop { get; set; }
    // 0x1700000C
    public ReturnType hasRootTransforms { get; set; }
    // 0x1700000D
    public FieldType appliedOffsetMode { get; set; }
    // 0x1700000E
    public FieldType clip { get; set; }
    // 0x1700000F
    public ReturnType duration { get; set; }
    // 0x17000010
    public ReturnType outputs { get; set; }
    // 0x17000011
    public T clipCaps { get; set; }
  }
}

namespace UnityEngine.Timeline
{
  // token 0x0200000C
  public sealed enum MatchTargetFields
  {
    // 0x04000024
    int value__;
    // 0x04000025
    UnityEngine.Timeline.MatchTargetFields PositionX;
    // 0x04000026
    UnityEngine.Timeline.MatchTargetFields PositionY;
    // 0x04000027
    UnityEngine.Timeline.MatchTargetFields PositionZ;
    // 0x04000028
    UnityEngine.Timeline.MatchTargetFields RotationX;
    // 0x04000029
    UnityEngine.Timeline.MatchTargetFields RotationY;
    // 0x0400002A
    UnityEngine.Timeline.MatchTargetFields RotationZ;
  }
}

namespace UnityEngine.Timeline
{
  // token 0x0200000D
  public sealed enum TrackOffset
  {
    // 0x0400002B
    int value__;
    // 0x0400002C
    UnityEngine.Timeline.TrackOffset ApplyTransformOffsets;
    // 0x0400002D
    UnityEngine.Timeline.TrackOffset ApplySceneOffsets;
    // 0x0400002E
    UnityEngine.Timeline.TrackOffset Auto;
  }
}

namespace UnityEngine.Timeline
{
  // token 0x0200000E
  internal sealed enum AppliedOffsetMode
  {
    // 0x0400002F
    int value__;
    // 0x04000030
    UnityEngine.Timeline.AppliedOffsetMode NoRootTransform;
    // 0x04000031
    UnityEngine.Timeline.AppliedOffsetMode TransformOffset;
    // 0x04000032
    UnityEngine.Timeline.AppliedOffsetMode SceneOffset;
    // 0x04000033
    UnityEngine.Timeline.AppliedOffsetMode TransformOffsetLegacy;
    // 0x04000034
    UnityEngine.Timeline.AppliedOffsetMode SceneOffsetLegacy;
    // 0x04000035
    UnityEngine.Timeline.AppliedOffsetMode SceneOffsetEditor;
    // 0x04000036
    UnityEngine.Timeline.AppliedOffsetMode SceneOffsetLegacyEditor;
  }
}

namespace UnityEngine.Timeline
{
  // token 0x0200000F
  internal sealed interface MatchTargetFieldConstants
  {
    // 0x04000037
    UnityEngine.Timeline.MatchTargetFields All;
    // 0x04000038
    UnityEngine.Timeline.MatchTargetFields None;
    // 0x04000039
    UnityEngine.Timeline.MatchTargetFields Position;
    // 0x0400003A
    UnityEngine.Timeline.MatchTargetFields Rotation;
    // 0x06000042  slot 65535  RVA 0x034E0254
    private static void .cctor();
  }
}

  // token 0x02000011
  private sealed interface AnimationTrackUpgrade
  {
    // 0x06000095  slot 65535  RVA 0x034D8B24
    public static void ConvertRotationsToEuler(UnityEngine.Timeline.AnimationTrack track);
    // 0x06000096  slot 65535  RVA 0x034D8B70
    public static void ConvertRootMotion(UnityEngine.Timeline.AnimationTrack track);
    // 0x06000097  slot 65535  RVA 0x034D8BC4
    public static void ConvertInfiniteTrack(UnityEngine.Timeline.AnimationTrack track);
  }

  // token 0x02000012
  private sealed class <get_outputs>d__49
  {
    // 0x04000050
    int <>1__state;
    // 0x04000051
    UnityEngine.Playables.PlayableBinding <>2__current;
    // 0x04000052
    int <>l__initialThreadId;
    // 0x04000053
    UnityEngine.Timeline.AnimationTrack <>4__this;
    // 0x06000098  slot 65535  RVA 0x034D47FC
    public void .ctor(int <>1__state);
    // 0x06000099  slot 7  RVA 0x034EFB40
    private virtual sealed void System.IDisposable.Dispose();
    // 0x0600009A  slot 8  RVA 0x034EFB44
    private virtual sealed bool MoveNext();
    // 0x0600009B  slot 6  RVA 0x034EFBD4
    private virtual sealed UnityEngine.Playables.PlayableBinding System.Collections.Generic.IEnumerator<UnityEngine.Playables.PlayableBinding>.get_Current();
    // 0x0600009C  slot 10  RVA 0x034EFBE4
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x0600009D  slot 9  RVA 0x034EFC24
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x0600009E  slot 4  RVA 0x034EFC88
    private virtual sealed System.Collections.Generic.IEnumerator<UnityEngine.Playables.PlayableBinding> System.Collections.Generic.IEnumerable<UnityEngine.Playables.PlayableBinding>.GetEnumerator();
    // 0x0600009F  slot 5  RVA 0x034EFD30
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x1700002D
    public T System.Collections.Generic.IEnumerator<UnityEngine.Playables.PlayableBinding>.Current { get; set; }
    // 0x1700002E
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace UnityEngine.Timeline
{
  // token 0x02000010
  public class AnimationTrack : UnityEngine.Timeline.TrackAsset
  {
    // 0x0400003B
    string k_DefaultInfiniteClipName;
    // 0x0400003C
    string k_DefaultRecordableClipName;
    // 0x0400003D
    ClipExtrapolation m_InfiniteClipPreExtrapolation;
    // 0x0400003E
    ClipExtrapolation m_InfiniteClipPostExtrapolation;
    // 0x0400003F
    UnityEngine.Vector3 m_InfiniteClipOffsetPosition;
    // 0x04000040
    UnityEngine.Vector3 m_InfiniteClipOffsetEulerAngles;
    // 0x04000041
    double m_InfiniteClipTimeOffset;
    // 0x04000042
    bool m_InfiniteClipRemoveOffset;
    // 0x04000043
    bool m_InfiniteClipApplyFootIK;
    // 0x04000044
    LoopMode mInfiniteClipLoop;
    // 0x04000045
    UnityEngine.Timeline.MatchTargetFields m_MatchTargetFields;
    // 0x04000046
    UnityEngine.Vector3 m_Position;
    // 0x04000047
    UnityEngine.Vector3 m_EulerAngles;
    // 0x04000048
    UnityEngine.AvatarMask m_AvatarMask;
    // 0x04000049
    bool m_ApplyAvatarMask;
    // 0x0400004A
    UnityEngine.Timeline.TrackOffset m_TrackOffset;
    // 0x0400004B
    UnityEngine.AnimationClip m_InfiniteClip;
    // 0x0400004C
    System.Collections.Generic.Queue<UnityEngine.Transform> s_CachedQueue;
    // 0x0400004D
    UnityEngine.Quaternion m_OpenClipOffsetRotation;
    // 0x0400004E
    UnityEngine.Quaternion m_Rotation;
    // 0x0400004F
    bool m_ApplyOffsets;
    // 0x06000043  slot 65535  RVA 0x034D4550
    public UnityEngine.Vector3 get_position();
    // 0x06000044  slot 65535  RVA 0x034D455C
    public void set_position(UnityEngine.Vector3 value);
    // 0x06000045  slot 65535  RVA 0x034D4568
    public UnityEngine.Quaternion get_rotation();
    // 0x06000046  slot 65535  RVA 0x034D4578
    public void set_rotation(UnityEngine.Quaternion value);
    // 0x06000047  slot 65535  RVA 0x034D45B8
    public UnityEngine.Vector3 get_eulerAngles();
    // 0x06000048  slot 65535  RVA 0x034D45C4
    public void set_eulerAngles(UnityEngine.Vector3 value);
    // 0x06000049  slot 65535  RVA 0x034D45D0
    public bool get_applyOffsets();
    // 0x0600004A  slot 65535  RVA 0x034D45D8
    public void set_applyOffsets(bool value);
    // 0x0600004B  slot 65535  RVA 0x034D45DC
    public UnityEngine.Timeline.TrackOffset get_trackOffset();
    // 0x0600004C  slot 65535  RVA 0x034D45E4
    public void set_trackOffset(UnityEngine.Timeline.TrackOffset value);
    // 0x0600004D  slot 65535  RVA 0x034D45EC
    public UnityEngine.Timeline.MatchTargetFields get_matchTargetFields();
    // 0x0600004E  slot 65535  RVA 0x034D45F4
    public void set_matchTargetFields(UnityEngine.Timeline.MatchTargetFields value);
    // 0x0600004F  slot 65535  RVA 0x034D4670
    public UnityEngine.AnimationClip get_infiniteClip();
    // 0x06000050  slot 65535  RVA 0x034D4678
    internal void set_infiniteClip(UnityEngine.AnimationClip value);
    // 0x06000051  slot 65535  RVA 0x034D4680
    internal bool get_infiniteClipRemoveOffset();
    // 0x06000052  slot 65535  RVA 0x034D4688
    internal void set_infiniteClipRemoveOffset(bool value);
    // 0x06000053  slot 65535  RVA 0x034D4694
    public UnityEngine.AvatarMask get_avatarMask();
    // 0x06000054  slot 65535  RVA 0x034D469C
    public void set_avatarMask(UnityEngine.AvatarMask value);
    // 0x06000055  slot 65535  RVA 0x034D46A4
    public bool get_applyAvatarMask();
    // 0x06000056  slot 65535  RVA 0x034D46AC
    public void set_applyAvatarMask(bool value);
    // 0x06000057  slot 32  RVA 0x034D46B8
    internal abstract bool CanCompileClips();
    // 0x06000058  slot 8  RVA 0x034D4780
    public virtual System.Collections.Generic.IEnumerable<UnityEngine.Playables.PlayableBinding> get_outputs();
    // 0x06000059  slot 65535  RVA 0x034D4834
    public bool get_inClipMode();
    // 0x0600005A  slot 65535  RVA 0x034D4924
    public UnityEngine.Vector3 get_infiniteClipOffsetPosition();
    // 0x0600005B  slot 65535  RVA 0x034D4930
    public void set_infiniteClipOffsetPosition(UnityEngine.Vector3 value);
    // 0x0600005C  slot 65535  RVA 0x034D493C
    public UnityEngine.Quaternion get_infiniteClipOffsetRotation();
    // 0x0600005D  slot 65535  RVA 0x034D494C
    public void set_infiniteClipOffsetRotation(UnityEngine.Quaternion value);
    // 0x0600005E  slot 65535  RVA 0x034D498C
    public UnityEngine.Vector3 get_infiniteClipOffsetEulerAngles();
    // 0x0600005F  slot 65535  RVA 0x034D4998
    public void set_infiniteClipOffsetEulerAngles(UnityEngine.Vector3 value);
    // 0x06000060  slot 65535  RVA 0x034D49A4
    internal bool get_infiniteClipApplyFootIK();
    // 0x06000061  slot 65535  RVA 0x034D49AC
    internal void set_infiniteClipApplyFootIK(bool value);
    // 0x06000062  slot 65535  RVA 0x034D49B8
    internal double get_infiniteClipTimeOffset();
    // 0x06000063  slot 65535  RVA 0x034D49C0
    internal void set_infiniteClipTimeOffset(double value);
    // 0x06000064  slot 65535  RVA 0x034D49C8
    public ClipExtrapolation get_infiniteClipPreExtrapolation();
    // 0x06000065  slot 65535  RVA 0x034D49D0
    public void set_infiniteClipPreExtrapolation(ClipExtrapolation value);
    // 0x06000066  slot 65535  RVA 0x034D49D8
    public ClipExtrapolation get_infiniteClipPostExtrapolation();
    // 0x06000067  slot 65535  RVA 0x034D49E0
    public void set_infiniteClipPostExtrapolation(ClipExtrapolation value);
    // 0x06000068  slot 65535  RVA 0x034D49E8
    internal LoopMode get_infiniteClipLoop();
    // 0x06000069  slot 65535  RVA 0x034D49F0
    internal void set_infiniteClipLoop(LoopMode value);
    // 0x0600006A  slot 65535  RVA 0x034D49F8
    private void ResetOffsets();
    // 0x0600006B  slot 65535  RVA 0x034D4A38
    public UnityEngine.Timeline.TimelineClip CreateClip(UnityEngine.AnimationClip clip);
    // 0x0600006C  slot 65535  RVA 0x034D4D50
    public void CreateInfiniteClip(string infiniteClipName);
    // 0x0600006D  slot 65535  RVA 0x034D504C
    public UnityEngine.Timeline.TimelineClip CreateRecordableClip(string animClipName);
    // 0x0600006E  slot 29  RVA 0x034D5374
    protected virtual void OnCreateClip(UnityEngine.Timeline.TimelineClip clip);
    // 0x0600006F  slot 30  RVA 0x034D555C
    protected internal virtual int CalculateItemsHash();
    // 0x06000070  slot 65535  RVA 0x034D4A34
    internal void UpdateClipOffsets();
    // 0x06000071  slot 65535  RVA 0x034D57B0
    private UnityEngine.Playables.Playable CompileTrackPlayable(UnityEngine.Playables.PlayableGraph graph, UnityEngine.Timeline.AnimationTrack track, UnityEngine.GameObject go, UnityEngine.Timeline.IntervalTree<UnityEngine.Timeline.RuntimeElement> tree, UnityEngine.Timeline.AppliedOffsetMode mode);
    // 0x06000072  slot 35  RVA 0x034D61E8
    private virtual sealed UnityEngine.Playables.Playable UnityEngine.Timeline.ILayerable.CreateLayerMixer(UnityEngine.Playables.PlayableGraph graph, UnityEngine.GameObject go, int inputCount);
    // 0x06000073  slot 25  RVA 0x034D6244
    internal abstract UnityEngine.Playables.Playable CreateMixerPlayableGraph(UnityEngine.Playables.PlayableGraph graph, UnityEngine.GameObject go, UnityEngine.Timeline.IntervalTree<UnityEngine.Timeline.RuntimeElement> tree);
    // 0x06000074  slot 65535  RVA 0x034D70EC
    private int GetDefaultBlendCount();
    // 0x06000075  slot 65535  RVA 0x034D7644
    private void AttachDefaultBlend(UnityEngine.Playables.PlayableGraph graph, UnityEngine.Animations.AnimationLayerMixerPlayable mixer, bool requireOffset);
    // 0x06000076  slot 65535  RVA 0x034D7660
    private UnityEngine.Playables.Playable AttachOffsetPlayable(UnityEngine.Playables.PlayableGraph graph, UnityEngine.Playables.Playable playable, UnityEngine.Vector3 pos, UnityEngine.Quaternion rot);
    // 0x06000077  slot 65535  RVA 0x034D7520
    private bool RequiresMotionXPlayable(UnityEngine.Timeline.AppliedOffsetMode mode, UnityEngine.GameObject gameObject);
    // 0x06000078  slot 65535  RVA 0x034D7648
    private static bool UsesAbsoluteMotion(UnityEngine.Timeline.AppliedOffsetMode mode);
    // 0x06000079  slot 65535  RVA 0x034D79D4
    private bool HasController(UnityEngine.GameObject gameObject);
    // 0x0600007A  slot 65535  RVA 0x034D77C4
    internal UnityEngine.Animator GetBinding(UnityEngine.Playables.PlayableDirector director);
    // 0x0600007B  slot 65535  RVA 0x034D70F4
    private static UnityEngine.Animations.AnimationLayerMixerPlayable CreateGroupMixer(UnityEngine.Playables.PlayableGraph graph, UnityEngine.GameObject go, int inputCount);
    // 0x0600007C  slot 65535  RVA 0x034D7170
    private UnityEngine.Playables.Playable CreateInfiniteTrackPlayable(UnityEngine.Playables.PlayableGraph graph, UnityEngine.GameObject go, UnityEngine.Timeline.IntervalTree<UnityEngine.Timeline.RuntimeElement> tree, UnityEngine.Timeline.AppliedOffsetMode mode);
    // 0x0600007D  slot 65535  RVA 0x034D6038
    private UnityEngine.Playables.Playable ApplyTrackOffset(UnityEngine.Playables.PlayableGraph graph, UnityEngine.Playables.Playable root, UnityEngine.GameObject go, UnityEngine.Timeline.AppliedOffsetMode mode);
    // 0x0600007E  slot 26  RVA 0x034D7B48
    internal abstract void GetEvaluationTime(double outStart, double outDuration);
    // 0x0600007F  slot 27  RVA 0x034D7E50
    internal abstract void GetSequenceTime(double outStart, double outDuration);
    // 0x06000080  slot 65535  RVA 0x034D4AEC
    private void AssignAnimationClip(UnityEngine.Timeline.TimelineClip clip, UnityEngine.AnimationClip animClip);
    // 0x06000081  slot 28  RVA 0x034D8334
    public virtual void GatherProperties(UnityEngine.Playables.PlayableDirector director, UnityEngine.Timeline.IPropertyCollector driver);
    // 0x06000082  slot 65535  RVA 0x034D8338
    private void GetAnimationClips(System.Collections.Generic.List<UnityEngine.AnimationClip> animClips);
    // 0x06000083  slot 65535  RVA 0x034D7078
    private UnityEngine.Timeline.AppliedOffsetMode GetOffsetMode(UnityEngine.GameObject go, bool animatesRootTransform);
    // 0x06000084  slot 65535  RVA 0x034D6DC4
    private bool IsRootTransformDisabledByMask(UnityEngine.GameObject gameObject, UnityEngine.Transform genericRootNode);
    // 0x06000085  slot 65535  RVA 0x034D6BB8
    private UnityEngine.Transform GetGenericRootNode(UnityEngine.GameObject gameObject);
    // 0x06000086  slot 65535  RVA 0x034D5C58
    internal bool AnimatesRootTransform();
    // 0x06000087  slot 65535  RVA 0x034D8824
    private static UnityEngine.Transform FindInHierarchyBreadthFirst(UnityEngine.Transform t, string name);
    // 0x06000088  slot 65535  RVA 0x034D8A28
    public UnityEngine.Vector3 get_openClipOffsetPosition();
    // 0x06000089  slot 65535  RVA 0x034D8A34
    public void set_openClipOffsetPosition(UnityEngine.Vector3 value);
    // 0x0600008A  slot 65535  RVA 0x034D8A40
    public UnityEngine.Quaternion get_openClipOffsetRotation();
    // 0x0600008B  slot 65535  RVA 0x034D8A50
    public void set_openClipOffsetRotation(UnityEngine.Quaternion value);
    // 0x0600008C  slot 65535  RVA 0x034D8A90
    public UnityEngine.Vector3 get_openClipOffsetEulerAngles();
    // 0x0600008D  slot 65535  RVA 0x034D8A9C
    public void set_openClipOffsetEulerAngles(UnityEngine.Vector3 value);
    // 0x0600008E  slot 65535  RVA 0x034D8AA8
    public ClipExtrapolation get_openClipPreExtrapolation();
    // 0x0600008F  slot 65535  RVA 0x034D8AB0
    public void set_openClipPreExtrapolation(ClipExtrapolation value);
    // 0x06000090  slot 65535  RVA 0x034D8AB8
    public ClipExtrapolation get_openClipPostExtrapolation();
    // 0x06000091  slot 65535  RVA 0x034D8AC0
    public void set_openClipPostExtrapolation(ClipExtrapolation value);
    // 0x06000092  slot 18  RVA 0x034D8AC8
    internal abstract void OnUpgradeFromVersion(int oldVersion);
    // 0x06000093  slot 65535  RVA 0x034D8BE4
    public void .ctor();
    // 0x06000094  slot 65535  RVA 0x034D8D04
    private static void .cctor();
    // 0x17000014
    public T position { get; set; }
    // 0x17000015
    public T rotation { get; set; }
    // 0x17000016
    public T eulerAngles { get; set; }
    // 0x17000017
    public T applyOffsets { get; set; }
    // 0x17000018
    public T trackOffset { get; set; }
    // 0x17000019
    public T matchTargetFields { get; set; }
    // 0x1700001A
    public TProcessor infiniteClip { get; set; }
    // 0x1700001B
    public FieldType infiniteClipRemoveOffset { get; set; }
    // 0x1700001C
    public ReturnType avatarMask { get; set; }
    // 0x1700001D
    public FieldType applyAvatarMask { get; set; }
    // 0x1700001E
    public ReturnType outputs { get; set; }
    // 0x1700001F
    public ReturnType inClipMode { get; set; }
    // 0x17000020
    public ReturnType infiniteClipOffsetPosition { get; set; }
    // 0x17000021
    public ReturnType infiniteClipOffsetRotation { get; set; }
    // 0x17000022
    public T infiniteClipOffsetEulerAngles { get; set; }
    // 0x17000023
    public FieldType infiniteClipApplyFootIK { get; set; }
    // 0x17000024
    public FieldType infiniteClipTimeOffset { get; set; }
    // 0x17000025
    public U infiniteClipPreExtrapolation { get; set; }
    // 0x17000026
    public T infiniteClipPostExtrapolation { get; set; }
    // 0x17000027
    public T infiniteClipLoop { get; set; }
    // 0x17000028
    public T openClipOffsetPosition { get; set; }
    // 0x17000029
    public T openClipOffsetRotation { get; set; }
    // 0x1700002A
    public T openClipOffsetEulerAngles { get; set; }
    // 0x1700002B
    public T openClipPreExtrapolation { get; set; }
    // 0x1700002C
    public T openClipPostExtrapolation { get; set; }
  }
}

namespace UnityEngine.Timeline
{
  // token 0x02000013
  internal interface ICurvesOwner
  {
    // 0x060000A0  slot 0  no body
    public virtual string get_defaultCurvesName();
    // 0x060000A1  slot 1  no body
    public virtual UnityEngine.Object get_asset();
    // 0x060000A2  slot 2  no body
    public virtual UnityEngine.Object get_assetOwner();
    // 0x060000A3  slot 3  no body
    public virtual UnityEngine.Timeline.TrackAsset get_targetTrack();
    // 0x1700002F
    public T defaultCurvesName { get; set; }
    // 0x17000030
    public T asset { get; set; }
    // 0x17000031
    public T assetOwner { get; set; }
    // 0x17000032
    public T targetTrack { get; set; }
  }
}

  // token 0x02000015
  private sealed interface TimelineClipUpgrade
  {
    // 0x060000DE  slot 65535  RVA 0x04F39410
    public static void UpgradeClipInFromGlobalToLocal(UnityEngine.Timeline.TimelineClip clip);
  }

  // token 0x02000016
  public sealed enum ClipExtrapolation
  {
    // 0x04000073
    int value__;
    // 0x04000074
    ClipExtrapolation None;
    // 0x04000075
    ClipExtrapolation Hold;
    // 0x04000076
    ClipExtrapolation Loop;
    // 0x04000077
    ClipExtrapolation PingPong;
    // 0x04000078
    ClipExtrapolation Continue;
  }

  // token 0x02000017
  public sealed enum BlendCurveMode
  {
    // 0x04000079
    int value__;
    // 0x0400007A
    BlendCurveMode Auto;
    // 0x0400007B
    BlendCurveMode Manual;
  }

namespace UnityEngine.Timeline
{
  // token 0x02000014
  public class TimelineClip
  {
    // 0x04000054
    int k_LatestVersion;
    // 0x04000055
    int m_Version;
    // 0x04000056
    UnityEngine.Timeline.ClipCaps kDefaultClipCaps;
    // 0x04000057
    float kDefaultClipDurationInSeconds;
    // 0x04000058
    double kTimeScaleMin;
    // 0x04000059
    double kTimeScaleMax;
    // 0x0400005A
    string kDefaultCurvesName;
    // 0x0400005B
    double kMinDuration;
    // 0x0400005C
    double kMaxTimeValue;
    // 0x0400005D
    double m_Start;
    // 0x0400005E
    double m_ClipIn;
    // 0x0400005F
    UnityEngine.Object m_Asset;
    // 0x04000060
    double m_Duration;
    // 0x04000061
    double m_TimeScale;
    // 0x04000062
    UnityEngine.Timeline.TrackAsset m_ParentTrack;
    // 0x04000063
    double m_EaseInDuration;
    // 0x04000064
    double m_EaseOutDuration;
    // 0x04000065
    double m_BlendInDuration;
    // 0x04000066
    double m_BlendOutDuration;
    // 0x04000067
    UnityEngine.AnimationCurve m_MixInCurve;
    // 0x04000068
    UnityEngine.AnimationCurve m_MixOutCurve;
    // 0x04000069
    BlendCurveMode m_BlendInCurveMode;
    // 0x0400006A
    BlendCurveMode m_BlendOutCurveMode;
    // 0x0400006B
    System.Collections.Generic.List<string> m_ExposedParameterNames;
    // 0x0400006C
    UnityEngine.AnimationClip m_AnimationCurves;
    // 0x0400006D
    bool m_Recordable;
    // 0x0400006E
    ClipExtrapolation m_PostExtrapolationMode;
    // 0x0400006F
    ClipExtrapolation m_PreExtrapolationMode;
    // 0x04000070
    double m_PostExtrapolationTime;
    // 0x04000071
    double m_PreExtrapolationTime;
    // 0x04000072
    string m_DisplayName;
    // 0x060000A4  slot 65535  RVA 0x034E755C
    private void UpgradeToLatestVersion();
    // 0x060000A5  slot 65535  RVA 0x034E7574
    internal void .ctor(UnityEngine.Timeline.TrackAsset parent);
    // 0x060000A6  slot 65535  RVA 0x034E76C4
    public double get_timeScale();
    // 0x060000A7  slot 65535  RVA 0x034E77BC
    public double get_start();
    // 0x060000A8  slot 65535  RVA 0x034D5194
    public void set_start(double value);
    // 0x060000A9  slot 10  RVA 0x034E795C
    public virtual sealed double get_duration();
    // 0x060000AA  slot 65535  RVA 0x034D52B4
    public void set_duration(double value);
    // 0x060000AB  slot 65535  RVA 0x034DE954
    public double get_end();
    // 0x060000AC  slot 65535  RVA 0x034E1DF4
    public double get_clipIn();
    // 0x060000AD  slot 65535  RVA 0x034E7964
    public string get_displayName();
    // 0x060000AE  slot 65535  RVA 0x034E796C
    public void set_displayName(string value);
    // 0x060000AF  slot 11  RVA 0x034E7974
    public virtual sealed UnityEngine.AnimationClip get_curves();
    // 0x060000B0  slot 4  RVA 0x034E797C
    private virtual sealed string UnityEngine.Timeline.ICurvesOwner.get_defaultCurvesName();
    // 0x060000B1  slot 5  RVA 0x034E79E0
    public virtual sealed UnityEngine.Object get_asset();
    // 0x060000B2  slot 65535  RVA 0x034E79E8
    public void set_asset(UnityEngine.Object value);
    // 0x060000B3  slot 6  RVA 0x034E79F0
    private virtual sealed UnityEngine.Object UnityEngine.Timeline.ICurvesOwner.get_assetOwner();
    // 0x060000B4  slot 7  RVA 0x034E79F8
    private virtual sealed UnityEngine.Timeline.TrackAsset UnityEngine.Timeline.ICurvesOwner.get_targetTrack();
    // 0x060000B5  slot 65535  RVA 0x034E7A00
    public UnityEngine.Timeline.TrackAsset GetParentTrack();
    // 0x060000B6  slot 65535  RVA 0x034E75B4
    internal void SetParentTrack_Internal(UnityEngine.Timeline.TrackAsset newParentTrack);
    // 0x060000B7  slot 65535  RVA 0x034E7AA0
    public double get_easeInDuration();
    // 0x060000B8  slot 65535  RVA 0x034E7BA0
    public double get_easeOutDuration();
    // 0x060000B9  slot 65535  RVA 0x034E7CA0
    public double get_blendInDuration();
    // 0x060000BA  slot 65535  RVA 0x034E7CCC
    public double get_blendOutDuration();
    // 0x060000BB  slot 65535  RVA 0x034E7C68
    public bool get_hasBlendIn();
    // 0x060000BC  slot 65535  RVA 0x034E7B68
    public bool get_hasBlendOut();
    // 0x060000BD  slot 65535  RVA 0x034E7CF8
    public UnityEngine.AnimationCurve get_mixInCurve();
    // 0x060000BE  slot 65535  RVA 0x034E7DA8
    public void set_mixInCurve(UnityEngine.AnimationCurve value);
    // 0x060000BF  slot 65535  RVA 0x034E7DB0
    public double get_mixInDuration();
    // 0x060000C0  slot 65535  RVA 0x034E7E04
    public UnityEngine.AnimationCurve get_mixOutCurve();
    // 0x060000C1  slot 65535  RVA 0x034E7EB4
    public void set_mixOutCurve(UnityEngine.AnimationCurve value);
    // 0x060000C2  slot 65535  RVA 0x034E7EBC
    public double get_mixOutTime();
    // 0x060000C3  slot 65535  RVA 0x034E7EF4
    public double get_mixOutDuration();
    // 0x060000C4  slot 65535  RVA 0x034E7F48
    public bool get_recordable();
    // 0x060000C5  slot 65535  RVA 0x034E7F50
    internal void set_recordable(bool value);
    // 0x060000C6  slot 65535  RVA 0x034E4150
    public UnityEngine.Timeline.ClipCaps get_clipCaps();
    // 0x060000C7  slot 65535  RVA 0x034E7F5C
    internal int Hash();
    // 0x060000C8  slot 65535  RVA 0x034E227C
    public float EvaluateMixOut(double time);
    // 0x060000C9  slot 65535  RVA 0x034E2140
    public float EvaluateMixIn(double time);
    // 0x060000CA  slot 65535  RVA 0x034E7D90
    private static UnityEngine.AnimationCurve GetDefaultMixInCurve();
    // 0x060000CB  slot 65535  RVA 0x034E7E9C
    private static UnityEngine.AnimationCurve GetDefaultMixOutCurve();
    // 0x060000CC  slot 65535  RVA 0x034E2378
    public double ToLocalTime(double time);
    // 0x060000CD  slot 65535  RVA 0x034E77C8
    private static double SanitizeTimeValue(double value, double defaultValue);
    // 0x060000CE  slot 65535  RVA 0x034DE964
    public ClipExtrapolation get_postExtrapolationMode();
    // 0x060000CF  slot 65535  RVA 0x034D5524
    internal void set_postExtrapolationMode(ClipExtrapolation value);
    // 0x060000D0  slot 65535  RVA 0x034E8140
    public ClipExtrapolation get_preExtrapolationMode();
    // 0x060000D1  slot 65535  RVA 0x034D54EC
    internal void set_preExtrapolationMode(ClipExtrapolation value);
    // 0x060000D2  slot 65535  RVA 0x034E8170
    internal void SetPostExtrapolationTime(double time);
    // 0x060000D3  slot 65535  RVA 0x034E8178
    internal void SetPreExtrapolationTime(double time);
    // 0x060000D4  slot 65535  RVA 0x034E20E4
    public bool IsPreExtrapolatedTime(double sequenceTime);
    // 0x060000D5  slot 65535  RVA 0x034E2218
    public bool IsPostExtrapolatedTime(double sequenceTime);
    // 0x060000D6  slot 65535  RVA 0x034E1AE8
    public double get_extrapolatedStart();
    // 0x060000D7  slot 65535  RVA 0x034E1B18
    public double get_extrapolatedDuration();
    // 0x060000D8  slot 65535  RVA 0x034E8018
    private static double GetExtrapolatedTime(double time, ClipExtrapolation mode, double duration);
    // 0x060000D9  slot 8  RVA 0x034E8180
    private virtual sealed void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize();
    // 0x060000DA  slot 9  RVA 0x034E818C
    private virtual sealed void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize();
    // 0x060000DB  slot 3  RVA 0x034E81A4
    public virtual string ToString();
    // 0x060000DC  slot 65535  RVA 0x034E77C4
    private void UpdateDirty(double oldValue, double newValue);
    // 0x060000DD  slot 65535  RVA 0x034E838C
    private static void .cctor();
    // 0x17000033
    public T timeScale { get; set; }
    // 0x17000034
    public T start { get; set; }
    // 0x17000035
    public T duration { get; set; }
    // 0x17000036
    public T end { get; set; }
    // 0x17000037
    public T clipIn { get; set; }
    // 0x17000038
    public T displayName { get; set; }
    // 0x17000039
    public T curves { get; set; }
    // 0x1700003A
    public TProcessor UnityEngine.Timeline.ICurvesOwner.defaultCurvesName { get; set; }
    // 0x1700003B
    public ArrayType asset { get; set; }
    // 0x1700003C
    public ReturnType UnityEngine.Timeline.ICurvesOwner.assetOwner { get; set; }
    // 0x1700003D
    public ReturnType UnityEngine.Timeline.ICurvesOwner.targetTrack { get; set; }
    // 0x1700003E
    public FieldType easeInDuration { get; set; }
    // 0x1700003F
    public FieldType easeOutDuration { get; set; }
    // 0x17000040
    public ReturnType blendInDuration { get; set; }
    // 0x17000041
    public ReturnType blendOutDuration { get; set; }
    // 0x17000042
    public ReturnType hasBlendIn { get; set; }
    // 0x17000043
    public ReturnType hasBlendOut { get; set; }
    // 0x17000044
    public ReturnType mixInCurve { get; set; }
    // 0x17000045
    public T mixInDuration { get; set; }
    // 0x17000046
    public FieldType mixOutCurve { get; set; }
    // 0x17000047
    public FieldType mixOutTime { get; set; }
    // 0x17000048
    public FieldType mixOutDuration { get; set; }
    // 0x17000049
    public T recordable { get; set; }
    // 0x1700004A
    public T clipCaps { get; set; }
    // 0x1700004B
    public T postExtrapolationMode { get; set; }
    // 0x1700004C
    public T preExtrapolationMode { get; set; }
    // 0x1700004D
    public T extrapolatedStart { get; set; }
    // 0x1700004E
    public T extrapolatedDuration { get; set; }
  }
}

  // token 0x02000019
  public sealed enum DurationMode
  {
    // 0x04000086
    int value__;
    // 0x04000087
    DurationMode BasedOnClips;
    // 0x04000088
    DurationMode FixedLength;
  }

  // token 0x0200001A
  public class EditorSettings
  {
    // 0x04000089
    float kMinFps;
    // 0x0400008A
    float kMaxFps;
    // 0x0400008B
    float kDefaultFps;
    // 0x0400008C
    float m_Framerate;
    // 0x0400008D
    bool m_ScenePreview;
    // 0x0600010C  slot 65535  RVA 0x04F392BC
    public float get_fps();
    // 0x0600010D  slot 65535  RVA 0x04F392C4
    public void set_fps(float value);
    // 0x0600010E  slot 65535  RVA 0x04F392EC
    public void .ctor();
    // 0x0600010F  slot 65535  RVA 0x04F39368
    private static void .cctor();
    // 0x1700005A
    public T fps { get; set; }
  }

  // token 0x0200001B
  private sealed class <get_outputs>d__27
  {
    // 0x0400008E
    int <>1__state;
    // 0x0400008F
    UnityEngine.Playables.PlayableBinding <>2__current;
    // 0x04000090
    int <>l__initialThreadId;
    // 0x04000091
    UnityEngine.Timeline.TimelineAsset <>4__this;
    // 0x04000092
    System.Collections.Generic.IEnumerator<UnityEngine.Timeline.TrackAsset> <>7__wrap1;
    // 0x04000093
    System.Collections.Generic.IEnumerator<UnityEngine.Playables.PlayableBinding> <>7__wrap2;
    // 0x06000110  slot 65535  RVA 0x034E3DB8
    public void .ctor(int <>1__state);
    // 0x06000111  slot 7  RVA 0x034F00BC
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000112  slot 8  RVA 0x034F02C4
    private virtual sealed bool MoveNext();
    // 0x06000113  slot 65535  RVA 0x034F0208
    private void <>m__Finally1();
    // 0x06000114  slot 65535  RVA 0x034F014C
    private void <>m__Finally2();
    // 0x06000115  slot 6  RVA 0x034F0734
    private virtual sealed UnityEngine.Playables.PlayableBinding System.Collections.Generic.IEnumerator<UnityEngine.Playables.PlayableBinding>.get_Current();
    // 0x06000116  slot 10  RVA 0x034F0744
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000117  slot 9  RVA 0x034F0784
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x06000118  slot 4  RVA 0x034F07E8
    private virtual sealed System.Collections.Generic.IEnumerator<UnityEngine.Playables.PlayableBinding> System.Collections.Generic.IEnumerable<UnityEngine.Playables.PlayableBinding>.GetEnumerator();
    // 0x06000119  slot 5  RVA 0x034F0890
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x1700005B
    public T System.Collections.Generic.IEnumerator<UnityEngine.Playables.PlayableBinding>.Current { get; set; }
    // 0x1700005C
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace UnityEngine.Timeline
{
  // token 0x02000018
  public class TimelineAsset : UnityEngine.Playables.PlayableAsset
  {
    // 0x0400007C
    int k_LatestVersion;
    // 0x0400007D
    int m_Version;
    // 0x0400007E
    System.Collections.Generic.List<UnityEngine.ScriptableObject> m_Tracks;
    // 0x0400007F
    double m_FixedDuration;
    // 0x04000080
    UnityEngine.Timeline.TrackAsset[] m_CacheOutputTracks;
    // 0x04000081
    System.Collections.Generic.List<UnityEngine.Timeline.TrackAsset> m_CacheRootTracks;
    // 0x04000082
    System.Collections.Generic.List<UnityEngine.Timeline.TrackAsset> m_CacheFlattenedTracks;
    // 0x04000083
    EditorSettings m_EditorSettings;
    // 0x04000084
    DurationMode m_DurationMode;
    // 0x04000085
    UnityEngine.Timeline.MarkerTrack m_MarkerTrack;
    // 0x060000DF  slot 65535  RVA 0x034E374C
    private void UpgradeToLatestVersion();
    // 0x060000E0  slot 65535  RVA 0x034E3750
    public EditorSettings get_editorSettings();
    // 0x060000E1  slot 7  RVA 0x034E3758
    public virtual double get_duration();
    // 0x060000E2  slot 65535  RVA 0x034E3BE4
    public double get_fixedDuration();
    // 0x060000E3  slot 65535  RVA 0x034E3CB0
    public void set_fixedDuration(double value);
    // 0x060000E4  slot 65535  RVA 0x034E3D2C
    public DurationMode get_durationMode();
    // 0x060000E5  slot 65535  RVA 0x034E3D34
    public void set_durationMode(DurationMode value);
    // 0x060000E6  slot 8  RVA 0x034E3D3C
    public virtual System.Collections.Generic.IEnumerable<UnityEngine.Playables.PlayableBinding> get_outputs();
    // 0x060000E7  slot 11  RVA 0x034E3DF0
    public virtual sealed UnityEngine.Timeline.ClipCaps get_clipCaps();
    // 0x060000E8  slot 65535  RVA 0x034E4248
    public int get_outputTrackCount();
    // 0x060000E9  slot 65535  RVA 0x034E46D0
    public int get_rootTrackCount();
    // 0x060000EA  slot 65535  RVA 0x034E49E4
    private void OnValidate();
    // 0x060000EB  slot 65535  RVA 0x034E4A18
    internal static float GetValidFramerate(float framerate);
    // 0x060000EC  slot 65535  RVA 0x034E4A90
    public UnityEngine.Timeline.TrackAsset GetRootTrack(int index);
    // 0x060000ED  slot 65535  RVA 0x034E412C
    public System.Collections.Generic.IEnumerable<UnityEngine.Timeline.TrackAsset> GetRootTracks();
    // 0x060000EE  slot 65535  RVA 0x034E4B0C
    public UnityEngine.Timeline.TrackAsset GetOutputTrack(int index);
    // 0x060000EF  slot 65535  RVA 0x034E4B5C
    public System.Collections.Generic.IEnumerable<UnityEngine.Timeline.TrackAsset> GetOutputTracks();
    // 0x060000F0  slot 65535  RVA 0x034E4724
    private void UpdateRootTrackCache();
    // 0x060000F1  slot 65535  RVA 0x034E4278
    private void UpdateOutputTrackCache();
    // 0x060000F2  slot 65535  RVA 0x034E4B80
    internal System.Collections.Generic.IEnumerable<UnityEngine.Timeline.TrackAsset> get_flattenedTracks();
    // 0x060000F3  slot 65535  RVA 0x034E4FF0
    public UnityEngine.Timeline.MarkerTrack get_markerTrack();
    // 0x060000F4  slot 65535  RVA 0x034E4FF8
    internal System.Collections.Generic.List<UnityEngine.ScriptableObject> get_trackObjects();
    // 0x060000F5  slot 65535  RVA 0x034E5000
    internal void AddTrackInternal(UnityEngine.Timeline.TrackAsset track);
    // 0x060000F6  slot 65535  RVA 0x034E5084
    internal void RemoveTrack(UnityEngine.Timeline.TrackAsset track);
    // 0x060000F7  slot 6  RVA 0x034E522C
    public virtual UnityEngine.Playables.Playable CreatePlayable(UnityEngine.Playables.PlayableGraph graph, UnityEngine.GameObject go);
    // 0x060000F8  slot 9  RVA 0x034E55E4
    private virtual sealed void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize();
    // 0x060000F9  slot 10  RVA 0x034E55EC
    private virtual sealed void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize();
    // 0x060000FA  slot 65535  RVA 0x034E55F8
    private void __internalAwake();
    // 0x060000FB  slot 12  RVA 0x034DCCDC
    public virtual sealed void GatherProperties(UnityEngine.Playables.PlayableDirector director, UnityEngine.Timeline.IPropertyCollector driver);
    // 0x060000FC  slot 65535  RVA 0x034E5924
    public void CreateMarkerTrack();
    // 0x060000FD  slot 65535  RVA 0x034E5078
    internal void Invalidate();
    // 0x060000FE  slot 65535  RVA 0x034E5A00
    internal void UpdateFixedDurationWithItemsDuration();
    // 0x060000FF  slot 65535  RVA 0x034E382C
    private UnityEngine.Timeline.DiscreteTime CalculateItemsDuration();
    // 0x06000100  slot 65535  RVA 0x034E4CBC
    private static void AddSubTracksRecursive(UnityEngine.Timeline.TrackAsset track, System.Collections.Generic.List<UnityEngine.Timeline.TrackAsset> allTracks);
    // 0x06000101  slot 65535  RVA 0x034E5AE4
    public UnityEngine.Timeline.TrackAsset CreateTrack(System.Type type, UnityEngine.Timeline.TrackAsset parent, string name);
    // 0x06000102  slot 65535  no body
    public T CreateTrack(UnityEngine.Timeline.TrackAsset parent, string trackName);
    // 0x06000103  slot 65535  no body
    public T CreateTrack(string trackName);
    // 0x06000104  slot 65535  no body
    public T CreateTrack();
    // 0x06000105  slot 65535  RVA 0x034E67F8
    public bool DeleteClip(UnityEngine.Timeline.TimelineClip clip);
    // 0x06000106  slot 65535  RVA 0x034E6B9C
    public bool DeleteTrack(UnityEngine.Timeline.TrackAsset track);
    // 0x06000107  slot 65535  RVA 0x034E71FC
    internal void MoveLastTrackBefore(UnityEngine.Timeline.TrackAsset asset);
    // 0x06000108  slot 65535  RVA 0x034E6598
    internal UnityEngine.Timeline.TrackAsset AllocateTrack(UnityEngine.Timeline.TrackAsset trackAssetParent, string trackName, System.Type trackType);
    // 0x06000109  slot 65535  RVA 0x034E70B0
    private void DeleteRecordedAnimation(UnityEngine.Timeline.TrackAsset track);
    // 0x0600010A  slot 65535  RVA 0x034E69D8
    private void DeleteRecordedAnimation(UnityEngine.Timeline.TimelineClip clip);
    // 0x0600010B  slot 65535  RVA 0x034E74F8
    public void .ctor();
    // 0x1700004F
    public T editorSettings { get; set; }
    // 0x17000050
    public T duration { get; set; }
    // 0x17000051
    public T fixedDuration { get; set; }
    // 0x17000052
    public T durationMode { get; set; }
    // 0x17000053
    public T outputs { get; set; }
    // 0x17000054
    public T clipCaps { get; set; }
    // 0x17000055
    public T outputTrackCount { get; set; }
    // 0x17000056
    public T rootTrackCount { get; set; }
    // 0x17000057
    public FieldType flattenedTracks { get; set; }
    // 0x17000058
    public FieldType markerTrack { get; set; }
    // 0x17000059
    public ReturnType trackObjects { get; set; }
  }
}

  // token 0x0200001D
  private sealed struct TransientBuildData
  {
    // 0x040000AC
    System.Collections.Generic.List<UnityEngine.Timeline.TrackAsset> trackList;
    // 0x040000AD
    System.Collections.Generic.List<UnityEngine.Timeline.TimelineClip> clipList;
    // 0x040000AE
    System.Collections.Generic.List<UnityEngine.Timeline.IMarker> markerList;
    // 0x06000181  slot 65535  RVA 0x04F3997C
    public static TransientBuildData Create();
    // 0x06000182  slot 65535  RVA 0x04F39A7C
    public void Clear();
  }

  // token 0x0200001E
  private sealed class <get_outputs>d__65
  {
    // 0x040000AF
    int <>1__state;
    // 0x040000B0
    UnityEngine.Playables.PlayableBinding <>2__current;
    // 0x040000B1
    int <>l__initialThreadId;
    // 0x040000B2
    UnityEngine.Timeline.TrackAsset <>4__this;
    // 0x06000183  slot 65535  RVA 0x04F3957C
    public void .ctor(int <>1__state);
    // 0x06000184  slot 7  RVA 0x04F395B4
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000185  slot 8  RVA 0x04F395B8
    private virtual sealed bool MoveNext();
    // 0x06000186  slot 6  RVA 0x04F3981C
    private virtual sealed UnityEngine.Playables.PlayableBinding System.Collections.Generic.IEnumerator<UnityEngine.Playables.PlayableBinding>.get_Current();
    // 0x06000187  slot 10  RVA 0x04F3982C
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000188  slot 9  RVA 0x04F3986C
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x06000189  slot 4  RVA 0x04F398D0
    private virtual sealed System.Collections.Generic.IEnumerator<UnityEngine.Playables.PlayableBinding> System.Collections.Generic.IEnumerable<UnityEngine.Playables.PlayableBinding>.GetEnumerator();
    // 0x0600018A  slot 5  RVA 0x04F39978
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x17000074
    public T System.Collections.Generic.IEnumerator<UnityEngine.Playables.PlayableBinding>.Current { get; set; }
    // 0x17000075
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x0200001F
  private sealed class <>c
  {
    // 0x040000B3
    <>c <>9;
    // 0x040000B4
    System.Comparison<UnityEngine.Timeline.TimelineClip> <>9__121_0;
    // 0x0600018B  slot 65535  RVA 0x04F394D4
    private static void .cctor();
    // 0x0600018C  slot 65535  RVA 0x04F39534
    public void .ctor();
    // 0x0600018D  slot 65535  RVA 0x04F3953C
    internal int <SortClips>b__121_0(UnityEngine.Timeline.TimelineClip clip1, UnityEngine.Timeline.TimelineClip clip2);
  }

namespace UnityEngine.Timeline
{
  // token 0x0200001C
  public interface TrackAsset : UnityEngine.Playables.PlayableAsset
  {
    // 0x04000094
    int k_LatestVersion;
    // 0x04000095
    int m_Version;
    // 0x04000096
    UnityEngine.AnimationClip m_AnimClip;
    // 0x04000097
    TransientBuildData s_BuildData;
    // 0x04000098
    string kDefaultCurvesName;
    // 0x04000099
    System.Action<UnityEngine.Timeline.TimelineClip, UnityEngine.GameObject, UnityEngine.Playables.Playable> OnClipPlayableCreate;
    // 0x0400009A
    System.Action<UnityEngine.Timeline.TrackAsset, UnityEngine.GameObject, UnityEngine.Playables.Playable> OnTrackAnimationPlayableCreate;
    // 0x0400009B
    bool m_Locked;
    // 0x0400009C
    bool m_Muted;
    // 0x0400009D
    string m_CustomPlayableFullTypename;
    // 0x0400009E
    UnityEngine.AnimationClip m_Curves;
    // 0x0400009F
    UnityEngine.Playables.PlayableAsset m_Parent;
    // 0x040000A0
    System.Collections.Generic.List<UnityEngine.ScriptableObject> m_Children;
    // 0x040000A1
    int m_ItemsHash;
    // 0x040000A2
    UnityEngine.Timeline.TimelineClip[] m_ClipsCache;
    // 0x040000A3
    UnityEngine.Timeline.DiscreteTime m_Start;
    // 0x040000A4
    UnityEngine.Timeline.DiscreteTime m_End;
    // 0x040000A5
    bool m_CacheSorted;
    // 0x040000A6
    System.Nullable<bool> m_SupportsNotifications;
    // 0x040000A7
    UnityEngine.Timeline.TrackAsset[] s_EmptyCache;
    // 0x040000A8
    System.Collections.Generic.IEnumerable<UnityEngine.Timeline.TrackAsset> m_ChildTrackCache;
    // 0x040000A9
    System.Collections.Generic.Dictionary<System.Type, UnityEngine.Timeline.TrackBindingTypeAttribute> s_TrackBindingTypeAttributeCache;
    // 0x040000AA
    System.Collections.Generic.List<UnityEngine.Timeline.TimelineClip> m_Clips;
    // 0x040000AB
    UnityEngine.Timeline.MarkerList m_Markers;
    // 0x0600011A  slot 16  RVA 0x034EA4F0
    protected virtual void OnBeforeTrackSerialize();
    // 0x0600011B  slot 17  RVA 0x034EA4F4
    protected virtual void OnAfterTrackDeserialize();
    // 0x0600011C  slot 18  RVA 0x034EA4F8
    internal abstract void OnUpgradeFromVersion(int oldVersion);
    // 0x0600011D  slot 9  RVA 0x034EA4FC
    private virtual sealed void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize();
    // 0x0600011E  slot 10  RVA 0x034EA67C
    private virtual sealed void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize();
    // 0x0600011F  slot 65535  RVA 0x034EAA90
    private void UpgradeToLatestVersion();
    // 0x06000120  slot 65535  RVA 0x034EAABC
    internal static void add_OnClipPlayableCreate(System.Action<UnityEngine.Timeline.TimelineClip, UnityEngine.GameObject, UnityEngine.Playables.Playable> value);
    // 0x06000121  slot 65535  RVA 0x034EABB4
    internal static void remove_OnClipPlayableCreate(System.Action<UnityEngine.Timeline.TimelineClip, UnityEngine.GameObject, UnityEngine.Playables.Playable> value);
    // 0x06000122  slot 65535  RVA 0x034EACAC
    internal static void add_OnTrackAnimationPlayableCreate(System.Action<UnityEngine.Timeline.TrackAsset, UnityEngine.GameObject, UnityEngine.Playables.Playable> value);
    // 0x06000123  slot 65535  RVA 0x034EADA4
    internal static void remove_OnTrackAnimationPlayableCreate(System.Action<UnityEngine.Timeline.TrackAsset, UnityEngine.GameObject, UnityEngine.Playables.Playable> value);
    // 0x06000124  slot 65535  RVA 0x034EAE9C
    public double get_start();
    // 0x06000125  slot 65535  RVA 0x034E5A78
    public double get_end();
    // 0x06000126  slot 7  RVA 0x034EB024
    public virtual sealed double get_duration();
    // 0x06000127  slot 65535  RVA 0x034EB090
    public bool get_muted();
    // 0x06000128  slot 65535  RVA 0x034EB098
    public void set_muted(bool value);
    // 0x06000129  slot 65535  RVA 0x034E5778
    public bool get_mutedInHierarchy();
    // 0x0600012A  slot 65535  RVA 0x034DF6B0
    public UnityEngine.Timeline.TimelineAsset get_timelineAsset();
    // 0x0600012B  slot 65535  RVA 0x034EB0A4
    public UnityEngine.Playables.PlayableAsset get_parent();
    // 0x0600012C  slot 65535  RVA 0x034EB0AC
    internal void set_parent(UnityEngine.Playables.PlayableAsset value);
    // 0x0600012D  slot 65535  RVA 0x034D8A24
    public System.Collections.Generic.IEnumerable<UnityEngine.Timeline.TimelineClip> GetClips();
    // 0x0600012E  slot 65535  RVA 0x034D4874
    internal UnityEngine.Timeline.TimelineClip[] get_clips();
    // 0x0600012F  slot 19  RVA 0x034EB0B4
    public virtual bool get_isEmpty();
    // 0x06000130  slot 65535  RVA 0x034D2808
    public bool get_hasClips();
    // 0x06000131  slot 20  RVA 0x034EB124
    public virtual sealed bool get_hasCurves();
    // 0x06000132  slot 65535  RVA 0x034D53B8
    public bool get_isSubTrack();
    // 0x06000133  slot 8  RVA 0x034E0188
    public virtual System.Collections.Generic.IEnumerable<UnityEngine.Playables.PlayableBinding> get_outputs();
    // 0x06000134  slot 65535  RVA 0x034D7054
    public System.Collections.Generic.IEnumerable<UnityEngine.Timeline.TrackAsset> GetChildTracks();
    // 0x06000135  slot 65535  RVA 0x034EB3A8
    internal string get_customPlayableTypename();
    // 0x06000136  slot 65535  RVA 0x034EB3B0
    internal void set_customPlayableTypename(string value);
    // 0x06000137  slot 21  RVA 0x034EB3B8
    public virtual sealed UnityEngine.AnimationClip get_curves();
    // 0x06000138  slot 65535  RVA 0x034EB3C0
    internal void set_curves(UnityEngine.AnimationClip value);
    // 0x06000139  slot 12  RVA 0x034EB3C8
    private virtual sealed string UnityEngine.Timeline.ICurvesOwner.get_defaultCurvesName();
    // 0x0600013A  slot 13  RVA 0x034EB40C
    private virtual sealed UnityEngine.Object UnityEngine.Timeline.ICurvesOwner.get_asset();
    // 0x0600013B  slot 14  RVA 0x034EB410
    private virtual sealed UnityEngine.Object UnityEngine.Timeline.ICurvesOwner.get_assetOwner();
    // 0x0600013C  slot 15  RVA 0x034EB414
    private virtual sealed UnityEngine.Timeline.TrackAsset UnityEngine.Timeline.ICurvesOwner.get_targetTrack();
    // 0x0600013D  slot 65535  RVA 0x034EB418
    internal System.Collections.Generic.List<UnityEngine.ScriptableObject> get_subTracksObjects();
    // 0x0600013E  slot 65535  RVA 0x034EB420
    public bool get_locked();
    // 0x0600013F  slot 65535  RVA 0x034EB428
    public void set_locked(bool value);
    // 0x06000140  slot 65535  RVA 0x034EB434
    public bool get_lockedInHierarchy();
    // 0x06000141  slot 65535  RVA 0x034DFE00
    public bool get_supportsNotifications();
    // 0x06000142  slot 65535  RVA 0x034EB5E0
    private void __internalAwake();
    // 0x06000143  slot 22  RVA 0x034EB6A4
    public virtual sealed void CreateCurves(string curvesClipName);
    // 0x06000144  slot 23  RVA 0x034EB760
    public virtual UnityEngine.Playables.Playable CreateTrackMixer(UnityEngine.Playables.PlayableGraph graph, UnityEngine.GameObject go, int inputCount);
    // 0x06000145  slot 6  RVA 0x034EB7DC
    public virtual sealed UnityEngine.Playables.Playable CreatePlayable(UnityEngine.Playables.PlayableGraph graph, UnityEngine.GameObject go);
    // 0x06000146  slot 65535  RVA 0x034EB838
    public UnityEngine.Timeline.TimelineClip CreateDefaultClip();
    // 0x06000147  slot 65535  no body
    public UnityEngine.Timeline.TimelineClip CreateClip();
    // 0x06000148  slot 65535  RVA 0x034EBB68
    public bool DeleteClip(UnityEngine.Timeline.TimelineClip clip);
    // 0x06000149  slot 65535  RVA 0x034EBC90
    public UnityEngine.Timeline.IMarker CreateMarker(System.Type type, double time);
    // 0x0600014A  slot 65535  no body
    public T CreateMarker(double time);
    // 0x0600014B  slot 65535  RVA 0x034EBC9C
    public bool DeleteMarker(UnityEngine.Timeline.IMarker marker);
    // 0x0600014C  slot 65535  RVA 0x034EAA94
    public System.Collections.Generic.IEnumerable<UnityEngine.Timeline.IMarker> GetMarkers();
    // 0x0600014D  slot 65535  RVA 0x034EB1BC
    public int GetMarkerCount();
    // 0x0600014E  slot 65535  RVA 0x034EBCA4
    public UnityEngine.Timeline.IMarker GetMarker(int idx);
    // 0x0600014F  slot 65535  RVA 0x034EBCAC
    internal UnityEngine.Timeline.TimelineClip CreateClip(System.Type requestedType);
    // 0x06000150  slot 65535  RVA 0x034EBB34
    internal UnityEngine.Timeline.TimelineClip CreateAndAddNewClipOfType(System.Type requestedType);
    // 0x06000151  slot 65535  RVA 0x034EC080
    internal UnityEngine.Timeline.TimelineClip CreateClipOfType(System.Type requestedType);
    // 0x06000152  slot 65535  RVA 0x034EC534
    internal UnityEngine.Timeline.TimelineClip CreateClipFromPlayableAsset(UnityEngine.Playables.IPlayableAsset asset);
    // 0x06000153  slot 65535  RVA 0x034EC260
    private UnityEngine.Timeline.TimelineClip CreateClipFromAsset(UnityEngine.ScriptableObject playableAsset);
    // 0x06000154  slot 65535  RVA 0x034ECA2C
    internal System.Collections.Generic.IEnumerable<UnityEngine.ScriptableObject> GetMarkersRaw();
    // 0x06000155  slot 65535  RVA 0x034ECA34
    internal void ClearMarkers();
    // 0x06000156  slot 65535  RVA 0x034ECA3C
    internal void AddMarker(UnityEngine.ScriptableObject e);
    // 0x06000157  slot 65535  RVA 0x034ECA44
    internal bool DeleteMarkerRaw(UnityEngine.ScriptableObject marker);
    // 0x06000158  slot 65535  RVA 0x034ECA84
    private int GetTimeRangeHash();
    // 0x06000159  slot 65535  RVA 0x034E7A08
    internal void AddClip(UnityEngine.Timeline.TimelineClip newClip);
    // 0x0600015A  slot 65535  RVA 0x034ECF70
    private UnityEngine.Playables.Playable CreateNotificationsPlayable(UnityEngine.Playables.PlayableGraph graph, UnityEngine.Playables.Playable mixerPlayable, UnityEngine.GameObject go, UnityEngine.Playables.Playable timelinePlayable);
    // 0x0600015B  slot 65535  RVA 0x034E9A58
    internal UnityEngine.Playables.Playable CreatePlayableGraph(UnityEngine.Playables.PlayableGraph graph, UnityEngine.GameObject go, UnityEngine.Timeline.IntervalTree<UnityEngine.Timeline.RuntimeElement> tree, UnityEngine.Playables.Playable timelinePlayable);
    // 0x0600015C  slot 24  RVA 0x034ED848
    internal abstract UnityEngine.Playables.Playable CompileClips(UnityEngine.Playables.PlayableGraph graph, UnityEngine.GameObject go, System.Collections.Generic.IList<UnityEngine.Timeline.TimelineClip> timelineClips, UnityEngine.Timeline.IntervalTree<UnityEngine.Timeline.RuntimeElement> tree);
    // 0x0600015D  slot 65535  RVA 0x034EDE14
    private void GatherCompilableTracks(System.Collections.Generic.IList<UnityEngine.Timeline.TrackAsset> tracks);
    // 0x0600015E  slot 65535  RVA 0x034ED1C4
    private void GatherNotifications(System.Collections.Generic.List<UnityEngine.Timeline.IMarker> markers);
    // 0x0600015F  slot 25  RVA 0x034EE214
    internal abstract UnityEngine.Playables.Playable CreateMixerPlayableGraph(UnityEngine.Playables.PlayableGraph graph, UnityEngine.GameObject go, UnityEngine.Timeline.IntervalTree<UnityEngine.Timeline.RuntimeElement> tree);
    // 0x06000160  slot 65535  RVA 0x034EDC98
    internal void ConfigureTrackAnimation(UnityEngine.Timeline.IntervalTree<UnityEngine.Timeline.RuntimeElement> tree, UnityEngine.GameObject go, UnityEngine.Playables.Playable blend);
    // 0x06000161  slot 65535  RVA 0x034E8DEC
    internal void SortClips();
    // 0x06000162  slot 65535  RVA 0x034EE880
    internal void ClearClipsInternal();
    // 0x06000163  slot 65535  RVA 0x034EE8F4
    internal void ClearSubTracksInternal();
    // 0x06000164  slot 65535  RVA 0x034E7954
    internal void OnClipMove();
    // 0x06000165  slot 65535  RVA 0x034EC7B4
    internal UnityEngine.Timeline.TimelineClip CreateNewClipContainerInternal();
    // 0x06000166  slot 65535  RVA 0x034E7434
    internal void AddChild(UnityEngine.Timeline.TrackAsset child);
    // 0x06000167  slot 65535  RVA 0x034EE968
    internal void MoveLastTrackBefore(UnityEngine.Timeline.TrackAsset asset);
    // 0x06000168  slot 65535  RVA 0x034E51A4
    internal bool RemoveSubTrack(UnityEngine.Timeline.TrackAsset child);
    // 0x06000169  slot 65535  RVA 0x034E6B30
    internal void RemoveClip(UnityEngine.Timeline.TimelineClip clip);
    // 0x0600016A  slot 26  RVA 0x034D7BF0
    internal abstract void GetEvaluationTime(double outStart, double outDuration);
    // 0x0600016B  slot 27  RVA 0x034D7F5C
    internal abstract void GetSequenceTime(double outStart, double outDuration);
    // 0x0600016C  slot 28  RVA 0x034EEBDC
    public virtual void GatherProperties(UnityEngine.Playables.PlayableDirector director, UnityEngine.Timeline.IPropertyCollector driver);
    // 0x0600016D  slot 65535  RVA 0x034D2B20
    internal UnityEngine.GameObject GetGameObjectBinding(UnityEngine.Playables.PlayableDirector director);
    // 0x0600016E  slot 65535  RVA 0x034EBDD8
    internal bool ValidateClipType(System.Type clipType);
    // 0x0600016F  slot 29  RVA 0x034D2D08
    protected virtual void OnCreateClip(UnityEngine.Timeline.TimelineClip clip);
    // 0x06000170  slot 65535  RVA 0x034EAF08
    private void UpdateDuration();
    // 0x06000171  slot 30  RVA 0x034D56DC
    protected internal virtual int CalculateItemsHash();
    // 0x06000172  slot 31  RVA 0x034EF404
    protected virtual UnityEngine.Playables.Playable CreatePlayable(UnityEngine.Playables.PlayableGraph graph, UnityEngine.GameObject gameObject, UnityEngine.Timeline.TimelineClip clip);
    // 0x06000173  slot 65535  RVA 0x034EA9FC
    internal void Invalidate();
    // 0x06000174  slot 65535  RVA 0x034D7F6C
    internal double GetNotificationDuration();
    // 0x06000175  slot 32  RVA 0x034D2860
    internal abstract bool CanCompileClips();
    // 0x06000176  slot 33  RVA 0x034EF6D4
    public virtual bool CanCreateTrackMixer();
    // 0x06000177  slot 65535  RVA 0x034E8A30
    internal bool IsCompilable();
    // 0x06000178  slot 65535  RVA 0x034EB1C4
    private void UpdateChildTrackCache();
    // 0x06000179  slot 34  RVA 0x034EF6E4
    internal abstract int Hash();
    // 0x0600017A  slot 65535  RVA 0x034EF2C4
    private int GetClipsHash();
    // 0x0600017B  slot 65535  RVA 0x034D55E8
    protected static int GetAnimationClipHash(UnityEngine.AnimationClip clip);
    // 0x0600017C  slot 65535  RVA 0x034EEBB4
    private bool HasNotifications();
    // 0x0600017D  slot 65535  RVA 0x034EE1D4
    private bool CanCompileNotifications();
    // 0x0600017E  slot 65535  RVA 0x034ED528
    private bool CanCreateMixerRecursive();
    // 0x0600017F  slot 65535  RVA 0x034D2D74
    protected void .ctor();
    // 0x06000180  slot 65535  RVA 0x034EF720
    private static void .cctor();
    // 0x1700005D
    public T start { get; set; }
    // 0x1700005E
    public T end { get; set; }
    // 0x1700005F
    public TProcessor duration { get; set; }
    // 0x17000060
    public ArrayType muted { get; set; }
    // 0x17000061
    public ReturnType mutedInHierarchy { get; set; }
    // 0x17000062
    public ReturnType timelineAsset { get; set; }
    // 0x17000063
    public FieldType parent { get; set; }
    // 0x17000064
    public FieldType clips { get; set; }
    // 0x17000065
    public ReturnType isEmpty { get; set; }
    // 0x17000066
    public ReturnType hasClips { get; set; }
    // 0x17000067
    public ReturnType hasCurves { get; set; }
    // 0x17000068
    public ReturnType isSubTrack { get; set; }
    // 0x17000069
    public ReturnType outputs { get; set; }
    // 0x1700006A
    public T customPlayableTypename { get; set; }
    // 0x1700006B
    public FieldType curves { get; set; }
    // 0x1700006C
    public FieldType UnityEngine.Timeline.ICurvesOwner.defaultCurvesName { get; set; }
    // 0x1700006D
    public T UnityEngine.Timeline.ICurvesOwner.asset { get; set; }
    // 0x1700006E
    public U UnityEngine.Timeline.ICurvesOwner.assetOwner { get; set; }
    // 0x1700006F
    public T UnityEngine.Timeline.ICurvesOwner.targetTrack { get; set; }
    // 0x17000070
    public T subTracksObjects { get; set; }
    // 0x17000071
    public T locked { get; set; }
    // 0x17000072
    public T lockedInHierarchy { get; set; }
    // 0x17000073
    public T supportsNotifications { get; set; }
    // 0x14000001
    public event System.Action<UnityEngine.Timeline.TimelineClip, UnityEngine.GameObject, UnityEngine.Playables.Playable> OnClipPlayableCreate;
    // 0x14000002
    public event System.Action<UnityEngine.Timeline.TrackAsset, UnityEngine.GameObject, UnityEngine.Playables.Playable> OnTrackAnimationPlayableCreate;
  }
}

namespace UnityEngine.Timeline
{
  // token 0x02000020
  public class TrackColorAttribute : System.Attribute
  {
    // 0x040000B5
    UnityEngine.Color m_Color;
    // 0x0600018E  slot 65535  RVA 0x034EF8E0
    public void .ctor(float r, float g, float b);
  }
}

namespace UnityEngine.Timeline
{
  // token 0x02000021
  public sealed enum ClipCaps
  {
    // 0x040000B6
    int value__;
    // 0x040000B7
    UnityEngine.Timeline.ClipCaps None;
    // 0x040000B8
    UnityEngine.Timeline.ClipCaps Looping;
    // 0x040000B9
    UnityEngine.Timeline.ClipCaps Extrapolation;
    // 0x040000BA
    UnityEngine.Timeline.ClipCaps ClipIn;
    // 0x040000BB
    UnityEngine.Timeline.ClipCaps SpeedMultiplier;
    // 0x040000BC
    UnityEngine.Timeline.ClipCaps Blending;
    // 0x040000BD
    UnityEngine.Timeline.ClipCaps AutoScale;
    // 0x040000BE
    UnityEngine.Timeline.ClipCaps All;
  }
}

namespace UnityEngine.Timeline
{
  // token 0x02000022
  internal sealed interface TimelineClipCapsExtensions
  {
    // 0x0600018F  slot 65535  RVA 0x034DE7D8
    public static bool SupportsExtrapolation(UnityEngine.Timeline.TimelineClip clip);
    // 0x06000190  slot 65535  RVA 0x034E77B0
    public static bool HasAny(UnityEngine.Timeline.ClipCaps caps, UnityEngine.Timeline.ClipCaps flags);
  }
}

  // token 0x02000024
  public sealed enum CrossLinkAge
  {
    // 0x040000D4
    int value__;
    // 0x040000D5
    CrossLinkAge NormalPlay;
    // 0x040000D6
    CrossLinkAge Hero01;
    // 0x040000D7
    CrossLinkAge Hero02;
  }

  // token 0x02000025
  private sealed class <GetControlableScripts>d__41
  {
    // 0x040000D8
    int <>1__state;
    // 0x040000D9
    UnityEngine.MonoBehaviour <>2__current;
    // 0x040000DA
    int <>l__initialThreadId;
    // 0x040000DB
    UnityEngine.GameObject root;
    // 0x040000DC
    UnityEngine.GameObject <>3__root;
    // 0x040000DD
    UnityEngine.MonoBehaviour[] <>7__wrap1;
    // 0x040000DE
    int <>7__wrap2;
    // 0x060001AC  slot 65535  RVA 0x034DB604
    public void .ctor(int <>1__state);
    // 0x060001AD  slot 7  RVA 0x034EFD34
    private virtual sealed void System.IDisposable.Dispose();
    // 0x060001AE  slot 8  RVA 0x034EFD38
    private virtual sealed bool MoveNext();
    // 0x060001AF  slot 6  RVA 0x034EFEA0
    private virtual sealed UnityEngine.MonoBehaviour System.Collections.Generic.IEnumerator<UnityEngine.MonoBehaviour>.get_Current();
    // 0x060001B0  slot 10  RVA 0x034EFEA8
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060001B1  slot 9  RVA 0x034EFEE8
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x060001B2  slot 4  RVA 0x034EFEF0
    private virtual sealed System.Collections.Generic.IEnumerator<UnityEngine.MonoBehaviour> System.Collections.Generic.IEnumerable<UnityEngine.MonoBehaviour>.GetEnumerator();
    // 0x060001B3  slot 5  RVA 0x034EFF98
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x1700007A
    public T System.Collections.Generic.IEnumerator<UnityEngine.MonoBehaviour>.Current { get; set; }
    // 0x1700007B
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace UnityEngine.Timeline
{
  // token 0x02000023
  public class ControlPlayableAsset : UnityEngine.Playables.PlayableAsset
  {
    // 0x040000BF
    int k_MaxRandInt;
    // 0x040000C0
    System.Collections.Generic.List<UnityEngine.Playables.PlayableDirector> k_EmptyDirectorsList;
    // 0x040000C1
    System.Collections.Generic.List<UnityEngine.ParticleSystem> k_EmptyParticlesList;
    // 0x040000C2
    System.Collections.Generic.HashSet<UnityEngine.ParticleSystem> s_SubEmitterCollector;
    // 0x040000C3
    UnityEngine.ExposedReference<UnityEngine.GameObject> sourceGameObject;
    // 0x040000C4
    UnityEngine.GameObject prefabGameObject;
    // 0x040000C5
    bool updateParticle;
    // 0x040000C6
    uint particleRandomSeed;
    // 0x040000C7
    bool updateDirector;
    // 0x040000C8
    bool updateITimeControl;
    // 0x040000C9
    bool searchHierarchy;
    // 0x040000CA
    bool active;
    // 0x040000CB
    CrossLinkAge crossLinkAge;
    // 0x040000CC
    PostPlaybackState postPlayback;
    // 0x040000CD
    UnityEngine.Playables.PlayableAsset m_ControlDirectorAsset;
    // 0x040000CE
    double m_Duration;
    // 0x040000CF
    bool m_SupportLoop;
    // 0x040000D0
    System.Collections.Generic.HashSet<UnityEngine.Playables.PlayableDirector> s_ProcessedDirectors;
    // 0x040000D1
    System.Collections.Generic.HashSet<UnityEngine.GameObject> s_CreatedPrefabs;
    // 0x040000D2
    bool <controllingDirectors>k__BackingField;
    // 0x040000D3
    bool <controllingParticles>k__BackingField;
    // 0x06000191  slot 65535  RVA 0x034D8D90
    internal bool get_controllingDirectors();
    // 0x06000192  slot 65535  RVA 0x034D8D98
    private void set_controllingDirectors(bool value);
    // 0x06000193  slot 65535  RVA 0x034D8DA4
    internal bool get_controllingParticles();
    // 0x06000194  slot 65535  RVA 0x034D8DAC
    private void set_controllingParticles(bool value);
    // 0x06000195  slot 65535  RVA 0x034D8DB8
    public void OnEnable();
    // 0x06000196  slot 7  RVA 0x034D8DF4
    public virtual double get_duration();
    // 0x06000197  slot 10  RVA 0x034D8DFC
    public virtual sealed UnityEngine.Timeline.ClipCaps get_clipCaps();
    // 0x06000198  slot 6  RVA 0x034D8E08
    public virtual UnityEngine.Playables.Playable CreatePlayable(UnityEngine.Playables.PlayableGraph graph, UnityEngine.GameObject go);
    // 0x06000199  slot 65535  RVA 0x034DB008
    private static UnityEngine.Playables.Playable ConnectPlayablesToMixer(UnityEngine.Playables.PlayableGraph graph, System.Collections.Generic.List<UnityEngine.Playables.Playable> playables);
    // 0x0600019A  slot 65535  RVA 0x034DA288
    private void CreateActivationPlayable(UnityEngine.GameObject root, UnityEngine.Playables.PlayableGraph graph, System.Collections.Generic.List<UnityEngine.Playables.Playable> outplayables);
    // 0x0600019B  slot 65535  RVA 0x034DA7F8
    private void SearchHierarchyAndConnectParticleSystem(System.Collections.Generic.IEnumerable<UnityEngine.ParticleSystem> particleSystems, UnityEngine.Playables.PlayableGraph graph, System.Collections.Generic.List<UnityEngine.Playables.Playable> outplayables);
    // 0x0600019C  slot 65535  RVA 0x034DA3AC
    private void SearchHierarchyAndConnectDirector(System.Collections.Generic.IEnumerable<UnityEngine.Playables.PlayableDirector> directors, UnityEngine.Playables.PlayableGraph graph, System.Collections.Generic.List<UnityEngine.Playables.Playable> outplayables, bool disableSelfReferences);
    // 0x0600019D  slot 65535  RVA 0x034DAC48
    private static void SearchHierarchyAndConnectControlableScripts(System.Collections.Generic.IEnumerable<UnityEngine.MonoBehaviour> controlableScripts, UnityEngine.Playables.PlayableGraph graph, System.Collections.Generic.List<UnityEngine.Playables.Playable> outplayables);
    // 0x0600019E  slot 65535  RVA 0x034DB180
    private static void ConnectMixerAndPlayable(UnityEngine.Playables.PlayableGraph graph, UnityEngine.Playables.Playable mixer, UnityEngine.Playables.Playable playable, int portIndex);
    // 0x0600019F  slot 65535  no body
    internal System.Collections.Generic.IList<T> GetComponent(UnityEngine.GameObject gameObject);
    // 0x060001A0  slot 65535  RVA 0x034DABCC
    internal static System.Collections.Generic.IEnumerable<UnityEngine.MonoBehaviour> GetControlableScripts(UnityEngine.GameObject root);
    // 0x060001A1  slot 65535  RVA 0x034D9984
    internal void UpdateDurationAndLoopFlag(System.Collections.Generic.IList<UnityEngine.Playables.PlayableDirector> directors, System.Collections.Generic.IList<UnityEngine.ParticleSystem> particleSystems);
    // 0x060001A2  slot 65535  RVA 0x034D9804
    private System.Collections.Generic.IList<UnityEngine.ParticleSystem> GetControllableParticleSystems(UnityEngine.GameObject go);
    // 0x060001A3  slot 65535  RVA 0x034DB6DC
    private static void GetControllableParticleSystems(UnityEngine.Transform t, System.Collections.Generic.ICollection<UnityEngine.ParticleSystem> roots, System.Collections.Generic.HashSet<UnityEngine.ParticleSystem> subEmitters);
    // 0x060001A4  slot 65535  RVA 0x034DB8F0
    private static void CacheSubEmitters(UnityEngine.ParticleSystem ps, System.Collections.Generic.HashSet<UnityEngine.ParticleSystem> subEmitters);
    // 0x060001A5  slot 9  RVA 0x034DBA18
    public virtual sealed void GatherProperties(UnityEngine.Playables.PlayableDirector director, UnityEngine.Timeline.IPropertyCollector driver);
    // 0x060001A6  slot 65535  RVA 0x034DBD78
    internal static void PreviewParticles(UnityEngine.Timeline.IPropertyCollector driver, System.Collections.Generic.IEnumerable<UnityEngine.ParticleSystem> particles);
    // 0x060001A7  slot 65535  RVA 0x034DC1BC
    internal static void PreviewActivation(UnityEngine.Timeline.IPropertyCollector driver, System.Collections.Generic.IEnumerable<UnityEngine.GameObject> objects);
    // 0x060001A8  slot 65535  RVA 0x034DC51C
    internal static void PreviewTimeControl(UnityEngine.Timeline.IPropertyCollector driver, UnityEngine.Playables.PlayableDirector director, System.Collections.Generic.IEnumerable<UnityEngine.MonoBehaviour> scripts);
    // 0x060001A9  slot 65535  RVA 0x034DC920
    internal static void PreviewDirectors(UnityEngine.Timeline.IPropertyCollector driver, System.Collections.Generic.IEnumerable<UnityEngine.Playables.PlayableDirector> directors);
    // 0x060001AA  slot 65535  RVA 0x034DCFD8
    public void .ctor();
    // 0x060001AB  slot 65535  RVA 0x034DD068
    private static void .cctor();
    // 0x17000076
    public T controllingDirectors { get; set; }
    // 0x17000077
    public T controllingParticles { get; set; }
    // 0x17000078
    public T duration { get; set; }
    // 0x17000079
    public T clipCaps { get; set; }
  }
}

namespace UnityEngine.Timeline
{
  // token 0x02000026
  public class ControlTrack : UnityEngine.Timeline.TrackAsset
  {
    // 0x060001B4  slot 65535  RVA 0x034DD218
    public void .ctor();
  }
}

namespace UnityEngine.Timeline
{
  // token 0x02000027
  internal sealed struct DiscreteTime
  {
    // 0x040000DF
    double k_Tick;
    // 0x040000E0
    UnityEngine.Timeline.DiscreteTime kMaxTime;
    // 0x040000E1
    long m_DiscreteTime;
    // 0x060001B5  slot 65535  RVA 0x034DDE28
    public static double get_tickValue();
    // 0x060001B6  slot 65535  RVA 0x034DDE44
    private void .ctor(long time);
    // 0x060001B7  slot 65535  RVA 0x034DDE4C
    public void .ctor(double time);
    // 0x060001B8  slot 65535  RVA 0x034DDF64
    public void .ctor(int time);
    // 0x060001B9  slot 65535  RVA 0x034DE038
    public UnityEngine.Timeline.DiscreteTime OneTickBefore();
    // 0x060001BA  slot 65535  RVA 0x034DB664
    public UnityEngine.Timeline.DiscreteTime OneTickAfter();
    // 0x060001BB  slot 65535  RVA 0x034DE044
    public static UnityEngine.Timeline.DiscreteTime FromTicks(long ticks);
    // 0x060001BC  slot 4  RVA 0x034DE048
    public virtual sealed int CompareTo(object obj);
    // 0x060001BD  slot 65535  RVA 0x034DE0D8
    public bool Equals(UnityEngine.Timeline.DiscreteTime other);
    // 0x060001BE  slot 0  RVA 0x034DE0E8
    public virtual bool Equals(object obj);
    // 0x060001BF  slot 65535  RVA 0x034DDEC0
    private static long DoubleToDiscreteTime(double time);
    // 0x060001C0  slot 65535  RVA 0x034DDFD8
    private static long IntToDiscreteTime(int time);
    // 0x060001C1  slot 65535  RVA 0x034DE16C
    private static double ToDouble(long time);
    // 0x060001C2  slot 65535  RVA 0x034DB670
    public static double op_Explicit(UnityEngine.Timeline.DiscreteTime b);
    // 0x060001C3  slot 65535  RVA 0x034DB63C
    public static UnityEngine.Timeline.DiscreteTime op_Explicit(double time);
    // 0x060001C4  slot 65535  RVA 0x034DE180
    public static UnityEngine.Timeline.DiscreteTime op_Implicit(int time);
    // 0x060001C5  slot 65535  RVA 0x034DE1AC
    public static bool op_Equality(UnityEngine.Timeline.DiscreteTime lhs, UnityEngine.Timeline.DiscreteTime rhs);
    // 0x060001C6  slot 65535  RVA 0x034DE1B8
    public static bool op_Inequality(UnityEngine.Timeline.DiscreteTime lhs, UnityEngine.Timeline.DiscreteTime rhs);
    // 0x060001C7  slot 65535  RVA 0x034DE228
    public static bool op_LessThanOrEqual(UnityEngine.Timeline.DiscreteTime lhs, UnityEngine.Timeline.DiscreteTime rhs);
    // 0x060001C8  slot 65535  RVA 0x034DE234
    public static bool op_GreaterThanOrEqual(UnityEngine.Timeline.DiscreteTime lhs, UnityEngine.Timeline.DiscreteTime rhs);
    // 0x060001C9  slot 65535  RVA 0x034DE240
    public static UnityEngine.Timeline.DiscreteTime op_Subtraction(UnityEngine.Timeline.DiscreteTime lhs, UnityEngine.Timeline.DiscreteTime rhs);
    // 0x060001CA  slot 3  RVA 0x034DE248
    public virtual string ToString();
    // 0x060001CB  slot 2  RVA 0x034DE274
    public virtual int GetHashCode();
    // 0x060001CC  slot 65535  RVA 0x034DE2A0
    public static UnityEngine.Timeline.DiscreteTime Max(UnityEngine.Timeline.DiscreteTime lhs, UnityEngine.Timeline.DiscreteTime rhs);
    // 0x060001CD  slot 65535  RVA 0x034DE314
    public static long GetNearestTick(double time);
    // 0x060001CE  slot 65535  RVA 0x034DE37C
    private static void .cctor();
    // 0x1700007C
    public T tickValue { get; set; }
  }
}

namespace UnityEngine.Timeline
{
  // token 0x02000028
  internal class InfiniteRuntimeClip : UnityEngine.Timeline.RuntimeElement
  {
    // 0x040000E2
    UnityEngine.Playables.Playable m_Playable;
    // 0x040000E3
    long kIntervalEnd;
    // 0x060001CF  slot 65535  RVA 0x034D7B10
    public void .ctor(UnityEngine.Playables.Playable playable);
    // 0x060001D0  slot 6  RVA 0x034DEC18
    public virtual long get_intervalStart();
    // 0x060001D1  slot 7  RVA 0x034DEC20
    public virtual long get_intervalEnd();
    // 0x060001D2  slot 8  RVA 0x034DEC84
    public virtual void set_enable(bool value);
    // 0x060001D3  slot 9  RVA 0x034DED08
    public virtual void EvaluateAt(double localTime, UnityEngine.Playables.FrameData frameData);
    // 0x060001D4  slot 10  RVA 0x034DED64
    public virtual void DisableAt(double localTime, double rootDuration, UnityEngine.Playables.FrameData frameData);
    // 0x060001D5  slot 65535  RVA 0x034DEDD4
    private static void .cctor();
    // 0x1700007D
    public T intervalStart { get; set; }
    // 0x1700007E
    public T intervalEnd { get; set; }
    // 0x1700007F
    public void enable { get; set; }
  }
}

namespace UnityEngine.Timeline
{
  // token 0x02000029
  internal interface IInterval
  {
    // 0x060001D6  slot 0  no body
    public virtual long get_intervalStart();
    // 0x060001D7  slot 1  no body
    public virtual long get_intervalEnd();
    // 0x17000080
    public T intervalStart { get; set; }
    // 0x17000081
    public T intervalEnd { get; set; }
  }
}

namespace UnityEngine.Timeline
{
  // token 0x0200002A
  internal sealed struct IntervalTreeNode
  {
    // 0x040000E4
    long center;
    // 0x040000E5
    int first;
    // 0x040000E6
    int last;
    // 0x040000E7
    int left;
    // 0x040000E8
    int right;
  }
}

  // token 0x0200002C
  internal sealed struct Entry
  {
    // 0x040000EC
    long intervalStart;
    // 0x040000ED
    long intervalEnd;
    // 0x040000EE
    T item;
  }

namespace UnityEngine.Timeline
{
  // token 0x0200002B
  internal class IntervalTree`1
  {
    // 0x040000E9
    System.Collections.Generic.List<Entry<T>> m_Entries;
    // 0x040000EA
    System.Collections.Generic.List<UnityEngine.Timeline.IntervalTreeNode> m_Nodes;
    // 0x040000EB
    bool <dirty>k__BackingField;
    // 0x060001D8  slot 65535  no body
    public bool get_dirty();
    // 0x060001D9  slot 65535  no body
    internal void set_dirty(bool value);
    // 0x060001DA  slot 65535  no body
    public void Add(T item);
    // 0x060001DB  slot 65535  no body
    public void IntersectsWith(long value, System.Collections.Generic.List<T> results);
    // 0x060001DC  slot 65535  no body
    private void Query(UnityEngine.Timeline.IntervalTreeNode intervalTreeNode, long value, System.Collections.Generic.List<T> results);
    // 0x060001DD  slot 65535  no body
    private void Rebuild();
    // 0x060001DE  slot 65535  no body
    private int Rebuild(int start, int end);
    // 0x060001DF  slot 65535  no body
    public void .ctor();
    // 0x17000082
    public T dirty { get; set; }
  }
}

namespace UnityEngine.Timeline
{
  // token 0x0200002D
  internal class RuntimeClip : UnityEngine.Timeline.RuntimeClipBase
  {
    // 0x040000EF
    UnityEngine.Timeline.TimelineClip m_Clip;
    // 0x040000F0
    UnityEngine.Playables.Playable m_Playable;
    // 0x040000F1
    UnityEngine.Playables.Playable m_ParentMixer;
    // 0x060001E0  slot 11  RVA 0x034E1ABC
    public virtual double get_start();
    // 0x060001E1  slot 12  RVA 0x034E1B00
    public virtual double get_duration();
    // 0x060001E2  slot 65535  RVA 0x034D5BF8
    public void .ctor(UnityEngine.Timeline.TimelineClip clip, UnityEngine.Playables.Playable clipPlayable, UnityEngine.Playables.Playable parentMixer);
    // 0x060001E3  slot 65535  RVA 0x034E1C00
    private void Create(UnityEngine.Timeline.TimelineClip clip, UnityEngine.Playables.Playable clipPlayable, UnityEngine.Playables.Playable parentMixer);
    // 0x060001E4  slot 65535  RVA 0x034E1C88
    public UnityEngine.Timeline.TimelineClip get_clip();
    // 0x060001E5  slot 65535  RVA 0x034E1C90
    public UnityEngine.Playables.Playable get_mixer();
    // 0x060001E6  slot 65535  RVA 0x034E1C9C
    public UnityEngine.Playables.Playable get_playable();
    // 0x060001E7  slot 8  RVA 0x034E1CA8
    public virtual void set_enable(bool value);
    // 0x060001E8  slot 65535  RVA 0x034E1E20
    public void SetTime(double time);
    // 0x060001E9  slot 65535  RVA 0x034E1E7C
    public void SetDuration(double duration);
    // 0x060001EA  slot 9  RVA 0x034E1ED8
    public virtual void EvaluateAt(double localTime, UnityEngine.Playables.FrameData frameData);
    // 0x060001EB  slot 10  RVA 0x034E2474
    public virtual void DisableAt(double localTime, double rootDuration, UnityEngine.Playables.FrameData frameData);
    // 0x17000083
    public T start { get; set; }
    // 0x17000084
    public T duration { get; set; }
    // 0x17000085
    public T clip { get; set; }
    // 0x17000086
    public T mixer { get; set; }
    // 0x17000087
    public T playable { get; set; }
    // 0x17000088
    public void enable { get; set; }
  }
}

namespace UnityEngine.Timeline
{
  // token 0x0200002E
  internal interface RuntimeClipBase : UnityEngine.Timeline.RuntimeElement
  {
    // 0x060001EC  slot 11  no body
    public virtual double get_start();
    // 0x060001ED  slot 12  no body
    public virtual double get_duration();
    // 0x060001EE  slot 6  RVA 0x034E25F0
    public virtual long get_intervalStart();
    // 0x060001EF  slot 7  RVA 0x034E266C
    public virtual long get_intervalEnd();
    // 0x060001F0  slot 65535  RVA 0x034E1BF8
    protected void .ctor();
    // 0x17000089
    public T start { get; set; }
    // 0x1700008A
    public T duration { get; set; }
    // 0x1700008B
    public T intervalStart { get; set; }
    // 0x1700008C
    public T intervalEnd { get; set; }
  }
}

namespace UnityEngine.Timeline
{
  // token 0x0200002F
  internal interface RuntimeElement
  {
    // 0x040000F2
    int <intervalBit>k__BackingField;
    // 0x060001F1  slot 6  no body
    public virtual long get_intervalStart();
    // 0x060001F2  slot 7  no body
    public virtual long get_intervalEnd();
    // 0x060001F3  slot 65535  RVA 0x034E26FC
    public int get_intervalBit();
    // 0x060001F4  slot 65535  RVA 0x034E2704
    public void set_intervalBit(int value);
    // 0x060001F5  slot 8  no body
    public virtual void set_enable(bool value);
    // 0x060001F6  slot 9  no body
    public virtual void EvaluateAt(double localTime, UnityEngine.Playables.FrameData frameData);
    // 0x060001F7  slot 10  no body
    public virtual void DisableAt(double localTime, double rootDuration, UnityEngine.Playables.FrameData frameData);
    // 0x060001F8  slot 65535  RVA 0x034DEC10
    protected void .ctor();
    // 0x1700008D
    public T intervalStart { get; set; }
    // 0x1700008E
    public T intervalEnd { get; set; }
    // 0x1700008F
    public T intervalBit { get; set; }
    // 0x17000090
    public void enable { get; set; }
  }
}

namespace UnityEngine.Timeline
{
  // token 0x02000030
  public interface IMarker
  {
    // 0x060001F9  slot 0  no body
    public virtual double get_time();
    // 0x060001FA  slot 1  no body
    public virtual void set_time(double value);
    // 0x060001FB  slot 2  no body
    public virtual UnityEngine.Timeline.TrackAsset get_parent();
    // 0x060001FC  slot 3  no body
    public virtual void Initialize(UnityEngine.Timeline.TrackAsset parent);
    // 0x17000091
    public T time { get; set; }
    // 0x17000092
    public T parent { get; set; }
  }
}

namespace UnityEngine.Timeline
{
  // token 0x02000031
  public interface INotificationOptionProvider
  {
    // 0x060001FD  slot 0  no body
    public virtual UnityEngine.Timeline.NotificationFlags get_flags();
    // 0x17000093
    public T flags { get; set; }
  }
}

namespace UnityEngine.Timeline
{
  // token 0x02000032
  public interface Marker : UnityEngine.ScriptableObject
  {
    // 0x040000F3
    double m_Time;
    // 0x040000F4
    UnityEngine.Timeline.TrackAsset <parent>k__BackingField;
    // 0x060001FE  slot 6  RVA 0x034DEE98
    public virtual sealed UnityEngine.Timeline.TrackAsset get_parent();
    // 0x060001FF  slot 65535  RVA 0x034DEEA0
    private void set_parent(UnityEngine.Timeline.TrackAsset value);
    // 0x06000200  slot 4  RVA 0x034DEEA8
    public virtual sealed double get_time();
    // 0x06000201  slot 5  RVA 0x034DEEB0
    public virtual sealed void set_time(double value);
    // 0x06000202  slot 7  RVA 0x034DEF2C
    private virtual sealed void UnityEngine.Timeline.IMarker.Initialize(UnityEngine.Timeline.TrackAsset parentTrack);
    // 0x06000203  slot 8  RVA 0x034DF0A4
    public virtual void OnInitialize(UnityEngine.Timeline.TrackAsset aPent);
    // 0x06000204  slot 65535  RVA 0x034DF0A8
    protected void .ctor();
    // 0x17000094
    public T parent { get; set; }
    // 0x17000095
    public T time { get; set; }
  }
}

namespace UnityEngine.Timeline
{
  // token 0x02000033
  internal sealed struct MarkerList
  {
    // 0x040000F5
    System.Collections.Generic.List<UnityEngine.ScriptableObject> m_Objects;
    // 0x040000F6
    System.Collections.Generic.List<UnityEngine.Timeline.IMarker> m_Cache;
    // 0x040000F7
    bool m_CacheDirty;
    // 0x040000F8
    bool m_HasNotifications;
    // 0x06000205  slot 65535  RVA 0x034DF0B0
    public System.Collections.Generic.List<UnityEngine.Timeline.IMarker> get_markers();
    // 0x06000206  slot 65535  RVA 0x034DF340
    public void .ctor(int capacity);
    // 0x06000207  slot 65535  RVA 0x034DF40C
    public void Add(UnityEngine.ScriptableObject item);
    // 0x06000208  slot 65535  RVA 0x034DF4BC
    public bool Remove(UnityEngine.Timeline.IMarker item);
    // 0x06000209  slot 65535  RVA 0x034DF838
    public bool Remove(UnityEngine.ScriptableObject item, UnityEngine.Timeline.TimelineAsset timelineAsset, UnityEngine.Playables.PlayableAsset thingToDirty);
    // 0x0600020A  slot 65535  RVA 0x034DF984
    public void Clear();
    // 0x0600020B  slot 65535  RVA 0x034DF9E4
    public System.Collections.Generic.IEnumerable<UnityEngine.Timeline.IMarker> GetMarkers();
    // 0x0600020C  slot 65535  RVA 0x034DFA08
    public int get_Count();
    // 0x0600020D  slot 65535  RVA 0x034DFA5C
    public UnityEngine.Timeline.IMarker get_Item(int idx);
    // 0x0600020E  slot 65535  RVA 0x034DFAD8
    public System.Collections.Generic.List<UnityEngine.ScriptableObject> GetRawMarkerList();
    // 0x0600020F  slot 65535  RVA 0x034DFAE0
    public UnityEngine.Timeline.IMarker CreateMarker(System.Type type, double time, UnityEngine.Timeline.TrackAsset owner);
    // 0x06000210  slot 65535  RVA 0x034DFFB0
    public bool HasNotifications();
    // 0x06000211  slot 4  RVA 0x034DFFD4
    private virtual sealed void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize();
    // 0x06000212  slot 5  RVA 0x034DFFD8
    private virtual sealed void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize();
    // 0x06000213  slot 65535  RVA 0x034DF0D4
    private void BuildCache();
    // 0x17000096
    public T markers { get; set; }
    // 0x17000097
    public T Count { get; set; }
    // 0x17000098
    public T Item { get; set; }
  }
}

namespace UnityEngine.Timeline
{
  // token 0x02000034
  public class MarkerTrack : UnityEngine.Timeline.TrackAsset
  {
    // 0x06000214  slot 8  RVA 0x034DFFE4
    public virtual System.Collections.Generic.IEnumerable<UnityEngine.Playables.PlayableBinding> get_outputs();
    // 0x06000215  slot 65535  RVA 0x034E01F4
    public void .ctor();
    // 0x17000099
    public T outputs { get; set; }
  }
}

namespace UnityEngine.Timeline
{
  // token 0x02000035
  public class GroupTrack : UnityEngine.Timeline.TrackAsset
  {
    // 0x06000216  slot 32  RVA 0x034DEA24
    internal abstract bool CanCompileClips();
    // 0x06000217  slot 8  RVA 0x034DEA2C
    public virtual System.Collections.Generic.IEnumerable<UnityEngine.Playables.PlayableBinding> get_outputs();
    // 0x06000218  slot 65535  RVA 0x034DEA90
    public void .ctor();
    // 0x1700009A
    public T outputs { get; set; }
  }
}

namespace UnityEngine.Timeline
{
  // token 0x02000036
  public interface ILayerable
  {
    // 0x06000219  slot 0  no body
    public virtual UnityEngine.Playables.Playable CreateLayerMixer(UnityEngine.Playables.PlayableGraph graph, UnityEngine.GameObject go, int inputCount);
  }
}

  // token 0x02000038
  public sealed enum PostPlaybackState
  {
    // 0x040000FC
    int value__;
    // 0x040000FD
    PostPlaybackState Active;
    // 0x040000FE
    PostPlaybackState Inactive;
    // 0x040000FF
    PostPlaybackState Revert;
  }

  // token 0x02000039
  private sealed enum InitialState
  {
    // 0x04000100
    int value__;
    // 0x04000101
    InitialState Unset;
    // 0x04000102
    InitialState Active;
    // 0x04000103
    InitialState Inactive;
  }

namespace UnityEngine.Timeline
{
  // token 0x02000037
  public class ActivationControlPlayable : UnityEngine.Playables.PlayableBehaviour
  {
    // 0x040000F9
    UnityEngine.GameObject gameObject;
    // 0x040000FA
    PostPlaybackState postPlayback;
    // 0x040000FB
    InitialState m_InitialState;
    // 0x0600021A  slot 65535  RVA 0x034D1F18
    public static UnityEngine.Playables.ScriptPlayable<UnityEngine.Timeline.ActivationControlPlayable> Create(UnityEngine.Playables.PlayableGraph graph, UnityEngine.GameObject gameObject, PostPlaybackState postPlaybackState);
    // 0x0600021B  slot 17  RVA 0x034D2078
    public virtual void OnBehaviourPlay(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info);
    // 0x0600021C  slot 18  RVA 0x034D210C
    public virtual void OnBehaviourPause(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info);
    // 0x0600021D  slot 20  RVA 0x034D21C0
    public virtual void ProcessFrame(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info, object userData);
    // 0x0600021E  slot 13  RVA 0x034D2254
    public virtual void OnGraphStart(UnityEngine.Playables.Playable playable);
    // 0x0600021F  slot 16  RVA 0x034D22F4
    public virtual void OnPlayableDestroy(UnityEngine.Playables.Playable playable);
    // 0x06000220  slot 65535  RVA 0x034D23CC
    public void .ctor();
  }
}

namespace UnityEngine.Timeline
{
  // token 0x0200003A
  public class DirectorControlPlayable : UnityEngine.Playables.PlayableBehaviour
  {
    // 0x04000104
    UnityEngine.Playables.PlayableDirector director;
    // 0x04000105
    bool m_SyncTime;
    // 0x04000106
    double m_AssetDuration;
    // 0x06000221  slot 65535  RVA 0x034DB3A8
    public static UnityEngine.Playables.ScriptPlayable<UnityEngine.Timeline.DirectorControlPlayable> Create(UnityEngine.Playables.PlayableGraph graph, UnityEngine.Playables.PlayableDirector director);
    // 0x06000222  slot 16  RVA 0x034DD278
    public virtual void OnPlayableDestroy(UnityEngine.Playables.Playable playable);
    // 0x06000223  slot 19  RVA 0x034DD358
    public virtual void PrepareFrame(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info);
    // 0x06000224  slot 17  RVA 0x034DD808
    public virtual void OnBehaviourPlay(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info);
    // 0x06000225  slot 18  RVA 0x034DD8F8
    public virtual void OnBehaviourPause(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info);
    // 0x06000226  slot 20  RVA 0x034DDA0C
    public virtual void ProcessFrame(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info, object playerData);
    // 0x06000227  slot 65535  RVA 0x034DD640
    private void SyncSpeed(double speed);
    // 0x06000228  slot 65535  RVA 0x034DD778
    private void SyncPlayState(UnityEngine.Playables.PlayableGraph graph, double playableTime);
    // 0x06000229  slot 65535  RVA 0x034DD520
    private bool DetectDiscontinuity(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info);
    // 0x0600022A  slot 65535  RVA 0x034DDB34
    private bool DetectOutOfSync(UnityEngine.Playables.Playable playable);
    // 0x0600022B  slot 65535  RVA 0x034DDC50
    private void UpdateTime(UnityEngine.Playables.Playable playable);
    // 0x0600022C  slot 65535  RVA 0x034DDE34
    public void .ctor();
  }
}

namespace UnityEngine.Timeline
{
  // token 0x0200003B
  public interface ITimeControl
  {
    // 0x0600022D  slot 0  no body
    public virtual void SetTime(double time);
    // 0x0600022E  slot 1  no body
    public virtual void OnControlTimeStart();
    // 0x0600022F  slot 2  no body
    public virtual void OnControlTimeStop();
  }
}

namespace UnityEngine.Timeline
{
  // token 0x0200003C
  public sealed enum NotificationFlags
  {
    // 0x04000107
    short value__;
    // 0x04000108
    UnityEngine.Timeline.NotificationFlags TriggerInEditMode;
    // 0x04000109
    UnityEngine.Timeline.NotificationFlags Retroactive;
    // 0x0400010A
    UnityEngine.Timeline.NotificationFlags TriggerOnce;
  }
}

namespace UnityEngine.Timeline
{
  // token 0x0200003D
  public class ParticleControlPlayable : UnityEngine.Playables.PlayableBehaviour
  {
    // 0x0400010B
    float m_LastPlayableTime;
    // 0x0400010C
    float m_LastParticleTime;
    // 0x0400010D
    uint m_RandomSeed;
    // 0x0400010E
    UnityEngine.ParticleSystem <particleSystem>k__BackingField;
    // 0x06000230  slot 65535  RVA 0x034DB244
    public static UnityEngine.Playables.ScriptPlayable<UnityEngine.Timeline.ParticleControlPlayable> Create(UnityEngine.Playables.PlayableGraph graph, UnityEngine.ParticleSystem component, uint randomSeed);
    // 0x06000231  slot 65535  RVA 0x034E0E04
    public UnityEngine.ParticleSystem get_particleSystem();
    // 0x06000232  slot 65535  RVA 0x034E0E0C
    private void set_particleSystem(UnityEngine.ParticleSystem value);
    // 0x06000233  slot 65535  RVA 0x034E0D78
    public void Initialize(UnityEngine.ParticleSystem ps, uint randomSeed);
    // 0x06000234  slot 65535  RVA 0x034E0E14
    private static void SetRandomSeed(UnityEngine.ParticleSystem particleSystem, uint randomSeed);
    // 0x06000235  slot 19  RVA 0x034E0F5C
    public virtual void PrepareFrame(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData data);
    // 0x06000236  slot 17  RVA 0x034E1178
    public virtual void OnBehaviourPlay(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info);
    // 0x06000237  slot 18  RVA 0x034E1184
    public virtual void OnBehaviourPause(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info);
    // 0x06000238  slot 65535  RVA 0x034E10B0
    private void Simulate(float time, bool restart);
    // 0x06000239  slot 65535  RVA 0x034E1190
    public void .ctor();
    // 0x1700009B
    public T particleSystem { get; set; }
  }
}

namespace UnityEngine.Timeline
{
  // token 0x0200003E
  public class PrefabControlPlayable : UnityEngine.Playables.PlayableBehaviour
  {
    // 0x0400010F
    UnityEngine.GameObject m_Instance;
    // 0x0600023A  slot 65535  RVA 0x034D96A0
    public static UnityEngine.Playables.ScriptPlayable<UnityEngine.Timeline.PrefabControlPlayable> Create(UnityEngine.Playables.PlayableGraph graph, UnityEngine.GameObject prefabGameObject, UnityEngine.Transform parentTransform);
    // 0x0600023B  slot 65535  RVA 0x034E1564
    public UnityEngine.GameObject get_prefabInstance();
    // 0x0600023C  slot 65535  RVA 0x034E12AC
    public UnityEngine.GameObject Initialize(UnityEngine.GameObject prefabGameObject, UnityEngine.Transform parentTransform);
    // 0x0600023D  slot 16  RVA 0x034E1884
    public virtual void OnPlayableDestroy(UnityEngine.Playables.Playable playable);
    // 0x0600023E  slot 17  RVA 0x034E196C
    public virtual void OnBehaviourPlay(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info);
    // 0x0600023F  slot 18  RVA 0x034E1A00
    public virtual void OnBehaviourPause(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info);
    // 0x06000240  slot 65535  RVA 0x034E156C
    private static void SetHideFlagsRecursive(UnityEngine.GameObject gameObject);
    // 0x06000241  slot 65535  RVA 0x034E1AB4
    public void .ctor();
    // 0x1700009C
    public T prefabInstance { get; set; }
  }
}

namespace UnityEngine.Timeline
{
  // token 0x0200003F
  public class TimeControlPlayable : UnityEngine.Playables.PlayableBehaviour
  {
    // 0x04000110
    UnityEngine.Timeline.ITimeControl m_timeControl;
    // 0x04000111
    bool m_started;
    // 0x06000242  slot 65535  RVA 0x034DB4F8
    public static UnityEngine.Playables.ScriptPlayable<UnityEngine.Timeline.TimeControlPlayable> Create(UnityEngine.Playables.PlayableGraph graph, UnityEngine.Timeline.ITimeControl timeControl);
    // 0x06000243  slot 65535  RVA 0x034E2748
    public void Initialize(UnityEngine.Timeline.ITimeControl timeControl);
    // 0x06000244  slot 19  RVA 0x034E2750
    public virtual void PrepareFrame(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info);
    // 0x06000245  slot 17  RVA 0x034E2850
    public virtual void OnBehaviourPlay(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info);
    // 0x06000246  slot 18  RVA 0x034E2910
    public virtual void OnBehaviourPause(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info);
    // 0x06000247  slot 65535  RVA 0x034E29CC
    public void .ctor();
  }
}

  // token 0x02000041
  private sealed struct NotificationEntry
  {
    // 0x04000116
    double time;
    // 0x04000117
    UnityEngine.Playables.INotification payload;
    // 0x04000118
    bool notificationFired;
    // 0x04000119
    UnityEngine.Timeline.NotificationFlags flags;
    // 0x06000255  slot 65535  RVA 0x034E3640
    public bool get_triggerInEditor();
    // 0x06000256  slot 65535  RVA 0x034E3634
    public bool get_prewarm();
    // 0x06000257  slot 65535  RVA 0x034E2D2C
    public bool get_triggerOnce();
    // 0x1700009E
    public T triggerInEditor { get; set; }
    // 0x1700009F
    public T prewarm { get; set; }
    // 0x170000A0
    public T triggerOnce { get; set; }
  }

  // token 0x02000042
  private sealed class <>c
  {
    // 0x0400011A
    <>c <>9;
    // 0x0400011B
    System.Comparison<NotificationEntry> <>9__12_0;
    // 0x06000258  slot 65535  RVA 0x034F0044
    private static void .cctor();
    // 0x06000259  slot 65535  RVA 0x034F00A4
    public void .ctor();
    // 0x0600025A  slot 65535  RVA 0x034F00AC
    internal int <SortNotifications>b__12_0(NotificationEntry x, NotificationEntry y);
  }

namespace UnityEngine.Timeline
{
  // token 0x02000040
  public class TimeNotificationBehaviour : UnityEngine.Playables.PlayableBehaviour
  {
    // 0x04000112
    System.Collections.Generic.List<NotificationEntry> m_Notifications;
    // 0x04000113
    double m_PreviousTime;
    // 0x04000114
    bool m_NeedSortNotifications;
    // 0x04000115
    UnityEngine.Playables.Playable m_TimeSource;
    // 0x06000248  slot 65535  RVA 0x034E2A00
    public void set_timeSource(UnityEngine.Playables.Playable value);
    // 0x06000249  slot 65535  RVA 0x034E0A14
    public static UnityEngine.Playables.ScriptPlayable<UnityEngine.Timeline.TimeNotificationBehaviour> Create(UnityEngine.Playables.PlayableGraph graph, double duration, UnityEngine.Playables.DirectorWrapMode loopMode);
    // 0x0600024A  slot 65535  RVA 0x034E0B34
    public void AddNotification(double time, UnityEngine.Playables.INotification payload, UnityEngine.Timeline.NotificationFlags flags);
    // 0x0600024B  slot 13  RVA 0x034E2A08
    public virtual void OnGraphStart(UnityEngine.Playables.Playable playable);
    // 0x0600024C  slot 18  RVA 0x034E2D38
    public virtual void OnBehaviourPause(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info);
    // 0x0600024D  slot 19  RVA 0x034E2F88
    public virtual void PrepareFrame(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info);
    // 0x0600024E  slot 65535  RVA 0x034E2BF0
    private void SortNotifications();
    // 0x0600024F  slot 65535  RVA 0x034E35C4
    private static bool CanRestoreNotification(NotificationEntry e, UnityEngine.Playables.FrameData info, double currentTime, double previousTime);
    // 0x06000250  slot 65535  RVA 0x034E33F0
    private void TriggerNotificationsInRange(double start, double end, UnityEngine.Playables.FrameData info, UnityEngine.Playables.Playable playable, bool checkState);
    // 0x06000251  slot 65535  RVA 0x034E32F4
    private void SyncDurationWithExternalSource(UnityEngine.Playables.Playable playable);
    // 0x06000252  slot 65535  RVA 0x034E2EFC
    private static void Trigger_internal(UnityEngine.Playables.Playable playable, UnityEngine.Playables.PlayableOutput output, NotificationEntry e);
    // 0x06000253  slot 65535  RVA 0x034E362C
    private static void Restore_internal(NotificationEntry e);
    // 0x06000254  slot 65535  RVA 0x034E364C
    public void .ctor();
    // 0x1700009D
    public void timeSource { get; set; }
  }
}

namespace UnityEngine.Timeline
{
  // token 0x02000043
  public class PlayableTrack : UnityEngine.Timeline.TrackAsset
  {
    // 0x0600025B  slot 29  RVA 0x034E11AC
    protected virtual void OnCreateClip(UnityEngine.Timeline.TimelineClip clip);
    // 0x0600025C  slot 65535  RVA 0x034E124C
    public void .ctor();
  }
}

namespace UnityEngine.Timeline
{
  // token 0x02000044
  public class TrackClipTypeAttribute : System.Attribute
  {
    // 0x0400011C
    System.Type inspectedType;
    // 0x0400011D
    bool allowAutoCreate;
    // 0x0600025D  slot 65535  RVA 0x034EF880
    public void .ctor(System.Type clipClass);
    // 0x0600025E  slot 65535  RVA 0x034EF8B4
    public void .ctor(System.Type clipClass, bool allowAutoCreate);
  }
}

namespace UnityEngine.Timeline
{
  // token 0x02000045
  public class NotKeyableAttribute : System.Attribute
  {
    // 0x0600025F  slot 65535  RVA 0x034E02CC
    public void .ctor();
  }
}

namespace UnityEngine.Timeline
{
  // token 0x02000046
  public sealed enum TrackBindingFlags
  {
    // 0x0400011E
    int value__;
    // 0x0400011F
    UnityEngine.Timeline.TrackBindingFlags None;
    // 0x04000120
    UnityEngine.Timeline.TrackBindingFlags AllowCreateComponent;
    // 0x04000121
    UnityEngine.Timeline.TrackBindingFlags All;
  }
}

namespace UnityEngine.Timeline
{
  // token 0x02000047
  public class TrackBindingTypeAttribute : System.Attribute
  {
    // 0x04000122
    System.Type type;
    // 0x04000123
    UnityEngine.Timeline.TrackBindingFlags flags;
    // 0x06000260  slot 65535  RVA 0x034EF810
    public void .ctor(System.Type type);
    // 0x06000261  slot 65535  RVA 0x034EF844
    public void .ctor(System.Type type, UnityEngine.Timeline.TrackBindingFlags flags);
  }
}

namespace UnityEngine.Timeline
{
  // token 0x02000048
  internal class SupportsChildTracksAttribute : System.Attribute
  {
    // 0x04000124
    System.Type childType;
    // 0x04000125
    int levels;
    // 0x06000262  slot 65535  RVA 0x034E270C
    public void .ctor(System.Type childType, int levels);
  }
}

namespace UnityEngine.Timeline
{
  // token 0x02000049
  internal class IgnoreOnPlayableTrackAttribute : System.Attribute
  {
    // 0x06000263  slot 65535  RVA 0x034DEC08
    public void .ctor();
  }
}

  // token 0x0200004B
  public sealed enum UseEditMode
  {
    // 0x04000127
    int value__;
    // 0x04000128
    UseEditMode None;
    // 0x04000129
    UseEditMode ApplyEditMode;
  }

namespace UnityEngine.Timeline
{
  // token 0x0200004A
  internal class TimeFieldAttribute : UnityEngine.PropertyAttribute
  {
    // 0x04000126
    UseEditMode <useEditMode>k__BackingField;
    // 0x06000264  slot 65535  RVA 0x034E29D4
    public void .ctor(UseEditMode useEditMode);
  }
}

namespace UnityEngine.Timeline
{
  // token 0x0200004C
  public class HideInMenuAttribute : System.Attribute
  {
    // 0x06000265  slot 65535  RVA 0x034DEC00
    public void .ctor();
  }
}

namespace UnityEngine.Timeline
{
  // token 0x0200004D
  public interface ITimelineClipAsset
  {
    // 0x06000266  slot 0  no body
    public virtual UnityEngine.Timeline.ClipCaps get_clipCaps();
    // 0x170000A1
    public T clipCaps { get; set; }
  }
}

namespace UnityEngine.Timeline
{
  // token 0x0200004E
  internal interface ITimelineEvaluateCallback
  {
    // 0x06000267  slot 0  no body
    public virtual void Evaluate();
  }
}

namespace UnityEngine.Timeline
{
  // token 0x0200004F
  public class TimelinePlayable : UnityEngine.Playables.PlayableBehaviour
  {
    // 0x0400012A
    UnityEngine.Timeline.IntervalTree<UnityEngine.Timeline.RuntimeElement> m_IntervalTree;
    // 0x0400012B
    System.Collections.Generic.List<UnityEngine.Timeline.RuntimeElement> m_ActiveClips;
    // 0x0400012C
    System.Collections.Generic.List<UnityEngine.Timeline.RuntimeElement> m_CurrentListOfActiveClips;
    // 0x0400012D
    int m_ActiveBit;
    // 0x0400012E
    System.Collections.Generic.List<UnityEngine.Timeline.ITimelineEvaluateCallback> m_EvaluateCallbacks;
    // 0x0400012F
    System.Collections.Generic.Dictionary<UnityEngine.Timeline.TrackAsset, UnityEngine.Playables.Playable> m_PlayableCache;
    // 0x04000130
    bool muteAudioScrubbing;
    // 0x06000268  slot 65535  RVA 0x034E53C0
    public static UnityEngine.Playables.ScriptPlayable<UnityEngine.Timeline.TimelinePlayable> Create(UnityEngine.Playables.PlayableGraph graph, System.Collections.Generic.IEnumerable<UnityEngine.Timeline.TrackAsset> tracks, UnityEngine.GameObject go, bool autoRebalance, bool createOutputs);
    // 0x06000269  slot 65535  RVA 0x034E8458
    public void Compile(UnityEngine.Playables.PlayableGraph graph, UnityEngine.Playables.Playable timelinePlayable, System.Collections.Generic.IEnumerable<UnityEngine.Timeline.TrackAsset> tracks, UnityEngine.GameObject go, bool autoRebalance, bool createOutputs);
    // 0x0600026A  slot 65535  RVA 0x034E86D4
    private void CompileTrackList(UnityEngine.Playables.PlayableGraph graph, UnityEngine.Playables.Playable timelinePlayable, System.Collections.Generic.IEnumerable<UnityEngine.Timeline.TrackAsset> tracks, UnityEngine.GameObject go, bool createOutputs);
    // 0x0600026B  slot 65535  RVA 0x034E9358
    private void CreateTrackOutput(UnityEngine.Playables.PlayableGraph graph, UnityEngine.Timeline.TrackAsset track, UnityEngine.GameObject go, UnityEngine.Playables.Playable playable, int port);
    // 0x0600026C  slot 65535  RVA 0x034E99C0
    private void EvaluateWeightsForAnimationPlayableOutput(UnityEngine.Timeline.TrackAsset track, UnityEngine.Animations.AnimationPlayableOutput animOutput);
    // 0x0600026D  slot 65535  RVA 0x034E8F3C
    private UnityEngine.Playables.Playable CreateTrackPlayable(UnityEngine.Playables.PlayableGraph graph, UnityEngine.Playables.Playable timelinePlayable, UnityEngine.Timeline.TrackAsset track, UnityEngine.GameObject go, bool createOutputs);
    // 0x0600026E  slot 19  RVA 0x034E9DC4
    public virtual void PrepareFrame(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info);
    // 0x0600026F  slot 65535  RVA 0x034E9DF4
    private void Evaluate(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData frameData);
    // 0x06000270  slot 65535  RVA 0x034E9D48
    private void CacheTrack(UnityEngine.Timeline.TrackAsset track, UnityEngine.Playables.Playable playable, int port, UnityEngine.Playables.Playable parent);
    // 0x06000271  slot 65535  RVA 0x034EA368
    public void .ctor();
    // 0x06000272  slot 65535  RVA 0x034EA4A0
    private static void .cctor();
  }
}

  // token 0x02000051
  private sealed class <>c
  {
    // 0x04000132
    <>c <>9;
    // 0x04000133
    System.Comparison<UnityEngine.Timeline.TimelineClip> <>9__2_0;
    // 0x06000276  slot 65535  RVA 0x034EFF9C
    private static void .cctor();
    // 0x06000277  slot 65535  RVA 0x034EFFFC
    public void .ctor();
    // 0x06000278  slot 65535  RVA 0x034F0004
    internal int <SortClipsByStartTime>b__2_0(UnityEngine.Timeline.TimelineClip clip1, UnityEngine.Timeline.TimelineClip clip2);
  }

namespace UnityEngine.Timeline
{
  // token 0x02000050
  internal sealed interface Extrapolation
  {
    // 0x04000131
    double kMinExtrapolationTime;
    // 0x06000273  slot 65535  RVA 0x034DE3CC
    internal static void CalculateExtrapolationTimes(UnityEngine.Timeline.TrackAsset asset);
    // 0x06000274  slot 65535  RVA 0x034DE7F4
    private static UnityEngine.Timeline.TimelineClip[] SortClipsByStartTime(UnityEngine.Timeline.TimelineClip[] clips);
    // 0x06000275  slot 65535  RVA 0x034DE994
    private static void .cctor();
  }
}

namespace UnityEngine.Timeline
{
  // token 0x02000052
  internal sealed interface HashUtility
  {
    // 0x06000279  slot 65535  RVA 0x034D5794
    public static int CombineHash(int h1, int h2);
    // 0x0600027A  slot 65535  RVA 0x034DEAF0
    public static int CombineHash(int h1, int h2, int h3);
    // 0x0600027B  slot 65535  RVA 0x034DEB1C
    public static int CombineHash(int h1, int h2, int h3, int h4);
    // 0x0600027C  slot 65535  RVA 0x034DEB58
    public static int CombineHash(int h1, int h2, int h3, int h4, int h5);
    // 0x0600027D  slot 65535  RVA 0x034DEBA4
    public static int CombineHash(int h1, int h2, int h3, int h4, int h5, int h6);
  }
}

namespace UnityEngine.Timeline
{
  // token 0x02000053
  public interface IPropertyCollector
  {
    // 0x0600027E  slot 0  no body
    public virtual void PushActiveGameObject(UnityEngine.GameObject gameObject);
    // 0x0600027F  slot 1  no body
    public virtual void PopActiveGameObject();
    // 0x06000280  slot 2  no body
    public virtual void AddFromClip(UnityEngine.AnimationClip clip);
    // 0x06000281  slot 3  no body
    public virtual void AddFromName(string name);
    // 0x06000282  slot 4  no body
    public virtual void AddFromName(UnityEngine.GameObject obj, string name);
    // 0x06000283  slot 5  no body
    public virtual void AddFromName(UnityEngine.GameObject obj, string name);
    // 0x06000284  slot 6  no body
    public virtual void AddFromComponent(UnityEngine.GameObject obj, UnityEngine.Component component);
    // 0x06000285  slot 7  no body
    public virtual void AddObjectProperties(UnityEngine.Object obj, UnityEngine.AnimationClip clip);
  }
}

namespace UnityEngine.Timeline
{
  // token 0x02000054
  public interface IPropertyPreview
  {
    // 0x06000286  slot 0  no body
    public virtual void GatherProperties(UnityEngine.Playables.PlayableDirector director, UnityEngine.Timeline.IPropertyCollector driver);
  }
}

namespace UnityEngine.Timeline
{
  // token 0x02000055
  internal sealed interface NotificationUtilities
  {
    // 0x06000287  slot 65535  RVA 0x034E02D4
    public static UnityEngine.Playables.ScriptPlayable<UnityEngine.Timeline.TimeNotificationBehaviour> CreateNotificationsPlayable(UnityEngine.Playables.PlayableGraph graph, System.Collections.Generic.IEnumerable<UnityEngine.Timeline.IMarker> markers, UnityEngine.GameObject go);
    // 0x06000288  slot 65535  RVA 0x034E0BD0
    public static bool TrackTypeSupportsNotifications(System.Type type);
  }
}

namespace UnityEngine.Timeline
{
  // token 0x02000056
  internal sealed interface TimeUtility
  {
    // 0x04000134
    double kTimeEpsilon;
    // 0x04000135
    double kFrameRateEpsilon;
    // 0x04000136
    double k_MaxTimelineDurationInSeconds;
    // 0x06000289  slot 65535  RVA 0x034D394C
    public static double GetAnimationClipLength(UnityEngine.AnimationClip clip);
    // 0x0600028A  slot 65535  RVA 0x034E36C4
    private static void .cctor();
  }
}

  // token 0x02000058
  private sealed class <>c__DisplayClass0_0
  {
    // 0x04000137
    string name;
    // 0x0600028F  slot 65535  RVA 0x04F3944C
    public void .ctor();
    // 0x06000290  slot 65535  RVA 0x04F39454
    internal bool <GenerateUniqueActorName>b__0(UnityEngine.ScriptableObject x);
  }

  // token 0x02000059
  private sealed class <>c__DisplayClass0_1
  {
    // 0x04000138
    string result;
    // 0x06000291  slot 65535  RVA 0x04F39490
    public void .ctor();
    // 0x06000292  slot 65535  RVA 0x04F39498
    internal bool <GenerateUniqueActorName>b__1(UnityEngine.ScriptableObject x);
  }

namespace UnityEngine.Timeline
{
  // token 0x02000057
  internal sealed interface TimelineCreateUtilities
  {
    // 0x0600028B  slot 65535  RVA 0x034E61EC
    public static string GenerateUniqueActorName(System.Collections.Generic.List<UnityEngine.ScriptableObject> tracks, string name);
    // 0x0600028C  slot 65535  RVA 0x034DFEB4
    public static void SaveAssetIntoObject(UnityEngine.Object childAsset, UnityEngine.Object masterAsset);
    // 0x0600028D  slot 65535  RVA 0x034D4E70
    public static UnityEngine.AnimationClip CreateAnimationClipForTrack(string name, UnityEngine.Timeline.TrackAsset track, bool isLegacy);
    // 0x0600028E  slot 65535  RVA 0x034E5E90
    public static bool ValidateParentTrack(UnityEngine.Timeline.TrackAsset parent, System.Type childType);
  }
}

namespace UnityEngine.Timeline
{
  // token 0x0200005A
  internal sealed interface TimelineUndo
  {
    // 0x06000293  slot 65535  RVA 0x034DF8E8
    public static void PushDestroyUndo(UnityEngine.Timeline.TimelineAsset timeline, UnityEngine.Object thingToDirty, UnityEngine.Object objectToDestroy);
  }
}

namespace UnityEngine.Timeline
{
  // token 0x0200005B
  internal sealed interface WeightUtility
  {
    // 0x06000294  slot 65535  RVA 0x034D33CC
    public static float NormalizeMixer(UnityEngine.Playables.Playable mixer);
  }
}