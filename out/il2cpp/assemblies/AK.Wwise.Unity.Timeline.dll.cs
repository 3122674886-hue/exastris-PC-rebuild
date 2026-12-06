// AK.Wwise.Unity.Timeline.dll (15 types)


  // token 0x02000001
  internal class <Module>
  {
  }

  // token 0x02000002
  public class AkEventPlayable : UnityEngine.Playables.PlayableAsset
  {
    // 0x04000001
    AK.Wwise.Event akEvent;
    // 0x04000002
    AkCurveInterpolation blendInCurve;
    // 0x04000003
    AkCurveInterpolation blendOutCurve;
    // 0x04000004
    UnityEngine.ExposedReference<UnityEngine.GameObject> emitterObjectRef;
    // 0x04000005
    float eventDurationMax;
    // 0x04000006
    float eventDurationMin;
    // 0x04000007
    UnityEngine.Timeline.TimelineClip owningClip;
    // 0x04000008
    bool retriggerEvent;
    // 0x04000009
    bool UseWwiseEventDuration;
    // 0x0400000A
    bool StopEventAtClipEnd;
    // 0x06000001  slot 9  RVA 0x04F0B0F0
    private virtual sealed UnityEngine.Timeline.ClipCaps UnityEngine.Timeline.ITimelineClipAsset.get_clipCaps();
    // 0x06000002  slot 6  RVA 0x04F0B0F8
    public virtual UnityEngine.Playables.Playable CreatePlayable(UnityEngine.Playables.PlayableGraph graph, UnityEngine.GameObject owner);
    // 0x06000003  slot 65535  RVA 0x04F0B3A4
    public void .ctor();
    // 0x17000001
    public T UnityEngine.Timeline.ITimelineClipAsset.clipCaps { get; set; }
  }

  // token 0x02000004
  private sealed enum Actions
  {
    // 0x04000023
    int value__;
    // 0x04000024
    Actions None;
    // 0x04000025
    Actions Playback;
    // 0x04000026
    Actions Retrigger;
    // 0x04000027
    Actions DelayedStop;
    // 0x04000028
    Actions Seek;
    // 0x04000029
    Actions FadeIn;
    // 0x0400002A
    Actions FadeOut;
  }

  // token 0x02000003
  public class AkEventPlayableBehavior : UnityEngine.Playables.PlayableBehaviour
  {
    // 0x0400000B
    float currentDuration;
    // 0x0400000C
    float currentDurationProportion;
    // 0x0400000D
    bool eventIsPlaying;
    // 0x0400000E
    bool fadeinTriggered;
    // 0x0400000F
    bool fadeoutTriggered;
    // 0x04000010
    float previousEventStartTime;
    // 0x04000011
    uint CallbackFlags;
    // 0x04000012
    Actions requiredActions;
    // 0x04000013
    int scrubPlaybackLengthMs;
    // 0x04000014
    AK.Wwise.Event akEvent;
    // 0x04000015
    float eventDurationMax;
    // 0x04000016
    float eventDurationMin;
    // 0x04000017
    float blendInDuration;
    // 0x04000018
    float blendOutDuration;
    // 0x04000019
    float easeInDuration;
    // 0x0400001A
    float easeOutDuration;
    // 0x0400001B
    AkCurveInterpolation blendInCurve;
    // 0x0400001C
    AkCurveInterpolation blendOutCurve;
    // 0x0400001D
    UnityEngine.GameObject eventObject;
    // 0x0400001E
    bool retriggerEvent;
    // 0x0400001F
    bool wasScrubbingAndRequiresRetrigger;
    // 0x04000020
    bool StopEventAtClipEnd;
    // 0x04000021
    bool overrideTrackEmitterObject;
    // 0x04000022
    float alph;
    // 0x06000004  slot 65535  RVA 0x04F0B420
    private void CallbackHandler(object in_cookie, AkCallbackType in_type, AkCallbackInfo in_info);
    // 0x06000005  slot 65535  RVA 0x04F0B4E8
    private bool IsScrubbing(UnityEngine.Playables.FrameData info);
    // 0x06000006  slot 19  RVA 0x04F0B50C
    public virtual void PrepareFrame(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info);
    // 0x06000007  slot 17  RVA 0x04F0B8E0
    public virtual void OnBehaviourPlay(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info);
    // 0x06000008  slot 18  RVA 0x04F0BAB0
    public virtual void OnBehaviourPause(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info);
    // 0x06000009  slot 20  RVA 0x04F0BBC8
    public virtual void ProcessFrame(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info, object playerData);
    // 0x0600000A  slot 65535  RVA 0x04F0B648
    private bool ShouldPlay(UnityEngine.Playables.Playable playable);
    // 0x0600000B  slot 65535  RVA 0x04F0B7A4
    private void CheckForFadeInFadeOut(UnityEngine.Playables.Playable playable);
    // 0x0600000C  slot 65535  RVA 0x04F0B840
    private void CheckForFadeOut(UnityEngine.Playables.Playable playable, double currentClipTime);
    // 0x0600000D  slot 65535  RVA 0x04F0BF54
    private void TriggerFadeIn(UnityEngine.Playables.Playable playable);
    // 0x0600000E  slot 65535  RVA 0x04F0C064
    private void TriggerFadeOut(UnityEngine.Playables.Playable playable);
    // 0x0600000F  slot 65535  RVA 0x04F0BB90
    private void StopEvent(int transition);
    // 0x06000010  slot 65535  RVA 0x04F0C144
    private bool PostEvent();
    // 0x06000011  slot 65535  RVA 0x04F0BDB8
    private void PlayEvent();
    // 0x06000012  slot 65535  RVA 0x04F0BEBC
    private void RetriggerEvent(UnityEngine.Playables.Playable playable);
    // 0x06000013  slot 65535  RVA 0x04F0B9CC
    private float GetProportionalTime(UnityEngine.Playables.Playable playable);
    // 0x06000014  slot 65535  RVA 0x04F0BDE8
    private float SeekToTime(UnityEngine.Playables.Playable playable);
    // 0x06000015  slot 65535  RVA 0x04F0C1FC
    public void .ctor();
  }

  // token 0x02000005
  public class AkEventTrack : UnityEngine.Timeline.TrackAsset
  {
    // 0x06000016  slot 23  RVA 0x04F0C210
    public virtual UnityEngine.Playables.Playable CreateTrackMixer(UnityEngine.Playables.PlayableGraph graph, UnityEngine.GameObject go, int inputCount);
    // 0x06000017  slot 65535  RVA 0x04F0C608
    public void .ctor();
  }

  // token 0x02000006
  public class AkRTPCPlayable : UnityEngine.Playables.PlayableAsset
  {
    // 0x0400002B
    bool overrideTrackObject;
    // 0x0400002C
    UnityEngine.ExposedReference<UnityEngine.GameObject> RTPCObject;
    // 0x0400002D
    bool setRTPCGlobally;
    // 0x0400002E
    AkRTPCPlayableBehaviour template;
    // 0x0400002F
    AK.Wwise.RTPC <Parameter>k__BackingField;
    // 0x04000030
    UnityEngine.Timeline.TimelineClip <OwningClip>k__BackingField;
    // 0x06000018  slot 65535  RVA 0x04F0C66C
    public AK.Wwise.RTPC get_Parameter();
    // 0x06000019  slot 65535  RVA 0x04F0C674
    public void set_Parameter(AK.Wwise.RTPC value);
    // 0x0600001A  slot 65535  RVA 0x04F0C67C
    public UnityEngine.Timeline.TimelineClip get_OwningClip();
    // 0x0600001B  slot 65535  RVA 0x04F0C684
    public void set_OwningClip(UnityEngine.Timeline.TimelineClip value);
    // 0x0600001C  slot 9  RVA 0x04F0C68C
    private virtual sealed UnityEngine.Timeline.ClipCaps UnityEngine.Timeline.ITimelineClipAsset.get_clipCaps();
    // 0x0600001D  slot 6  RVA 0x04F0C694
    public virtual UnityEngine.Playables.Playable CreatePlayable(UnityEngine.Playables.PlayableGraph graph, UnityEngine.GameObject go);
    // 0x0600001E  slot 65535  RVA 0x04F0C81C
    public void .ctor();
    // 0x17000002
    public T Parameter { get; set; }
    // 0x17000003
    public T OwningClip { get; set; }
    // 0x17000004
    public T UnityEngine.Timeline.ITimelineClipAsset.clipCaps { get; set; }
  }

  // token 0x02000007
  public class AkRTPCPlayableBehaviour : UnityEngine.Playables.PlayableBehaviour
  {
    // 0x04000031
    float RTPCValue;
    // 0x04000032
    bool <setRTPCGlobally>k__BackingField;
    // 0x04000033
    bool <overrideTrackObject>k__BackingField;
    // 0x04000034
    UnityEngine.GameObject <rtpcObject>k__BackingField;
    // 0x04000035
    AK.Wwise.RTPC <parameter>k__BackingField;
    // 0x0600001F  slot 65535  RVA 0x04F0C888
    public void set_setRTPCGlobally(bool value);
    // 0x06000020  slot 65535  RVA 0x04F0C894
    private bool get_setRTPCGlobally();
    // 0x06000021  slot 65535  RVA 0x04F0C89C
    public void set_overrideTrackObject(bool value);
    // 0x06000022  slot 65535  RVA 0x04F0C8A8
    private bool get_overrideTrackObject();
    // 0x06000023  slot 65535  RVA 0x04F0C8B0
    public void set_rtpcObject(UnityEngine.GameObject value);
    // 0x06000024  slot 65535  RVA 0x04F0C8B8
    private UnityEngine.GameObject get_rtpcObject();
    // 0x06000025  slot 65535  RVA 0x04F0C8C0
    public void set_parameter(AK.Wwise.RTPC value);
    // 0x06000026  slot 65535  RVA 0x04F0C8C8
    private AK.Wwise.RTPC get_parameter();
    // 0x06000027  slot 20  RVA 0x04F0C8D0
    public virtual void ProcessFrame(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info, object playerData);
    // 0x06000028  slot 65535  RVA 0x04F0C880
    public void .ctor();
    // 0x17000005
    public T setRTPCGlobally { get; set; }
    // 0x17000006
    public T overrideTrackObject { get; set; }
    // 0x17000007
    public T rtpcObject { get; set; }
    // 0x17000008
    public T parameter { get; set; }
  }

  // token 0x02000008
  public class AkRTPCTrack : UnityEngine.Timeline.TrackAsset
  {
    // 0x04000036
    AK.Wwise.RTPC Parameter;
    // 0x06000029  slot 23  RVA 0x04F0CA4C
    public virtual UnityEngine.Playables.Playable CreateTrackMixer(UnityEngine.Playables.PlayableGraph graph, UnityEngine.GameObject go, int inputCount);
    // 0x0600002A  slot 65535  RVA 0x04F0CB1C
    public void setPlayableProperties();
    // 0x0600002B  slot 65535  RVA 0x04F0CE3C
    public void OnValidate();
    // 0x0600002C  slot 65535  RVA 0x04F0D154
    public void .ctor();
  }

  // token 0x0200000A
  private sealed enum Actions
  {
    // 0x0400004F
    int value__;
    // 0x04000050
    Actions None;
    // 0x04000051
    Actions Playback;
    // 0x04000052
    Actions Retrigger;
    // 0x04000053
    Actions DelayedStop;
    // 0x04000054
    Actions Seek;
    // 0x04000055
    Actions FadeIn;
    // 0x04000056
    Actions FadeOut;
  }

  // token 0x02000009
  public class AkTimelineEventPlayableBehavior : UnityEngine.Playables.PlayableBehaviour
  {
    // 0x04000037
    float currentDuration;
    // 0x04000038
    float currentDurationProportion;
    // 0x04000039
    bool eventIsPlaying;
    // 0x0400003A
    bool fadeinTriggered;
    // 0x0400003B
    bool fadeoutTriggered;
    // 0x0400003C
    float previousEventStartTime;
    // 0x0400003D
    uint CallbackFlags;
    // 0x0400003E
    Actions requiredActions;
    // 0x0400003F
    int scrubPlaybackLengthMs;
    // 0x04000040
    AK.Wwise.Event akEvent;
    // 0x04000041
    float eventDurationMax;
    // 0x04000042
    float eventDurationMin;
    // 0x04000043
    float blendInDuration;
    // 0x04000044
    float blendOutDuration;
    // 0x04000045
    float easeInDuration;
    // 0x04000046
    float easeOutDuration;
    // 0x04000047
    AkCurveInterpolation blendInCurve;
    // 0x04000048
    AkCurveInterpolation blendOutCurve;
    // 0x04000049
    UnityEngine.GameObject eventObject;
    // 0x0400004A
    bool retriggerEvent;
    // 0x0400004B
    bool wasScrubbingAndRequiresRetrigger;
    // 0x0400004C
    bool StopEventAtClipEnd;
    // 0x0400004D
    bool PrintDebugInformation;
    // 0x0400004E
    float alph;
    // 0x0600002D  slot 65535  RVA 0x04F0D440
    private void CallbackHandler(object in_cookie, AkCallbackType in_type, AkCallbackInfo in_info);
    // 0x0600002E  slot 65535  RVA 0x04F0D508
    private bool IsScrubbing(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info);
    // 0x0600002F  slot 65535  RVA 0x04F0D610
    private void PrintInfo(string FunctionName, UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info);
    // 0x06000030  slot 19  RVA 0x04F0DA9C
    public virtual void PrepareFrame(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info);
    // 0x06000031  slot 17  RVA 0x04F0DE68
    public virtual void OnBehaviourPlay(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info);
    // 0x06000032  slot 18  RVA 0x04F0E098
    public virtual void OnBehaviourPause(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info);
    // 0x06000033  slot 20  RVA 0x04F0E1EC
    public virtual void ProcessFrame(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData info, object playerData);
    // 0x06000034  slot 65535  RVA 0x04F0DC18
    private bool ShouldPlay(UnityEngine.Playables.Playable playable);
    // 0x06000035  slot 65535  RVA 0x04F0DD2C
    private void CheckForFadeInFadeOut(UnityEngine.Playables.Playable playable);
    // 0x06000036  slot 65535  RVA 0x04F0DDC8
    private void CheckForFadeOut(UnityEngine.Playables.Playable playable, double currentClipTime);
    // 0x06000037  slot 65535  RVA 0x04F0E5A8
    private void TriggerFadeIn(UnityEngine.Playables.Playable playable);
    // 0x06000038  slot 65535  RVA 0x04F0E6B8
    private void TriggerFadeOut(UnityEngine.Playables.Playable playable);
    // 0x06000039  slot 65535  RVA 0x04F0E1B4
    private void StopEvent(int transition);
    // 0x0600003A  slot 65535  RVA 0x04F0E798
    private bool PostEvent();
    // 0x0600003B  slot 65535  RVA 0x04F0E40C
    private void PlayEvent();
    // 0x0600003C  slot 65535  RVA 0x04F0E510
    private void RetriggerEvent(UnityEngine.Playables.Playable playable);
    // 0x0600003D  slot 65535  RVA 0x04F0DFB4
    private float GetProportionalTime(UnityEngine.Playables.Playable playable);
    // 0x0600003E  slot 65535  RVA 0x04F0E43C
    private float SeekToTime(UnityEngine.Playables.Playable playable);
    // 0x0600003F  slot 65535  RVA 0x04F0E850
    public void .ctor();
  }

  // token 0x0200000B
  public class AkTimelineEventPlayable : UnityEngine.Playables.PlayableAsset
  {
    // 0x04000057
    AK.Wwise.Event akEvent;
    // 0x04000058
    AkCurveInterpolation blendInCurve;
    // 0x04000059
    AkCurveInterpolation blendOutCurve;
    // 0x0400005A
    float eventDurationMax;
    // 0x0400005B
    float eventDurationMin;
    // 0x0400005C
    UnityEngine.Timeline.TimelineClip owningClip;
    // 0x0400005D
    bool retriggerEvent;
    // 0x0400005E
    bool UseWwiseEventDuration;
    // 0x0400005F
    bool PrintDebugInformation;
    // 0x04000060
    bool StopEventAtClipEnd;
    // 0x06000040  slot 9  RVA 0x04F0D1B8
    private virtual sealed UnityEngine.Timeline.ClipCaps UnityEngine.Timeline.ITimelineClipAsset.get_clipCaps();
    // 0x06000041  slot 6  RVA 0x04F0D1C0
    public virtual UnityEngine.Playables.Playable CreatePlayable(UnityEngine.Playables.PlayableGraph graph, UnityEngine.GameObject owner);
    // 0x06000042  slot 65535  RVA 0x04F0D3C4
    public void .ctor();
    // 0x17000009
    public T UnityEngine.Timeline.ITimelineClipAsset.clipCaps { get; set; }
  }

  // token 0x0200000C
  public class AkTimelineEventTrack : UnityEngine.Timeline.TrackAsset
  {
    // 0x06000043  slot 23  RVA 0x04F0E864
    public virtual UnityEngine.Playables.Playable CreateTrackMixer(UnityEngine.Playables.PlayableGraph graph, UnityEngine.GameObject go, int inputCount);
    // 0x06000044  slot 65535  RVA 0x04F0EC5C
    public void .ctor();
  }

  // token 0x0200000D
  public class AkTimelineRtpcPlayableBehaviour : UnityEngine.Playables.PlayableBehaviour
  {
    // 0x04000061
    float value;
    // 0x04000062
    AK.Wwise.RTPC <RTPC>k__BackingField;
    // 0x04000063
    bool <setGlobally>k__BackingField;
    // 0x04000064
    UnityEngine.GameObject <gameObject>k__BackingField;
    // 0x06000045  slot 65535  RVA 0x04F0EE8C
    public void set_RTPC(AK.Wwise.RTPC value);
    // 0x06000046  slot 65535  RVA 0x04F0EE94
    public AK.Wwise.RTPC get_RTPC();
    // 0x06000047  slot 65535  RVA 0x04F0EE9C
    public void set_setGlobally(bool value);
    // 0x06000048  slot 65535  RVA 0x04F0EEA8
    public bool get_setGlobally();
    // 0x06000049  slot 65535  RVA 0x04F0EEB0
    public void set_gameObject(UnityEngine.GameObject value);
    // 0x0600004A  slot 65535  RVA 0x04F0EEB8
    public UnityEngine.GameObject get_gameObject();
    // 0x0600004B  slot 20  RVA 0x04F0EEC0
    public virtual void ProcessFrame(UnityEngine.Playables.Playable playable, UnityEngine.Playables.FrameData frameData, object playerData);
    // 0x0600004C  slot 65535  RVA 0x04F0EE84
    public void .ctor();
    // 0x1700000A
    public T RTPC { get; set; }
    // 0x1700000B
    public T setGlobally { get; set; }
    // 0x1700000C
    public T gameObject { get; set; }
  }

  // token 0x0200000E
  public class AkTimelineRtpcPlayable : UnityEngine.Playables.PlayableAsset
  {
    // 0x04000065
    AK.Wwise.RTPC RTPC;
    // 0x04000066
    bool setGlobally;
    // 0x04000067
    AkTimelineRtpcPlayableBehaviour template;
    // 0x04000068
    UnityEngine.Timeline.TimelineClip <owningClip>k__BackingField;
    // 0x0600004D  slot 65535  RVA 0x04F0ECC0
    public void SetupClipDisplay();
    // 0x0600004E  slot 65535  RVA 0x04F0ECC4
    public UnityEngine.Timeline.TimelineClip get_owningClip();
    // 0x0600004F  slot 65535  RVA 0x04F0ECCC
    public void set_owningClip(UnityEngine.Timeline.TimelineClip value);
    // 0x06000050  slot 9  RVA 0x04F0ECD4
    private virtual sealed UnityEngine.Timeline.ClipCaps UnityEngine.Timeline.ITimelineClipAsset.get_clipCaps();
    // 0x06000051  slot 6  RVA 0x04F0ECDC
    public virtual UnityEngine.Playables.Playable CreatePlayable(UnityEngine.Playables.PlayableGraph graph, UnityEngine.GameObject gameObject);
    // 0x06000052  slot 65535  RVA 0x04F0EDF4
    public void .ctor();
    // 0x1700000D
    public T owningClip { get; set; }
    // 0x1700000E
    public T UnityEngine.Timeline.ITimelineClipAsset.clipCaps { get; set; }
  }

  // token 0x0200000F
  public class AkTimelineRtpcTrack : UnityEngine.Timeline.TrackAsset
  {
    // 0x06000053  slot 23  RVA 0x04F0F020
    public virtual UnityEngine.Playables.Playable CreateTrackMixer(UnityEngine.Playables.PlayableGraph graph, UnityEngine.GameObject gameObject, int inputCount);
    // 0x06000054  slot 65535  RVA 0x04F0F3DC
    public void OnValidate();
    // 0x06000055  slot 65535  RVA 0x04F0F6E4
    public void .ctor();
  }