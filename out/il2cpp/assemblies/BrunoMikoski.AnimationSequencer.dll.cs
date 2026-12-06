// BrunoMikoski.AnimationSequencer.dll (48 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace DG.Tweening
{
  // token 0x02000002
  public sealed interface CustomEaseExtensions
  {
    // 0x06000001  slot 65535  RVA 0x04C83DE0
    public static DG.Tweening.TweenParams SetEase(DG.Tweening.TweenParams tweenParams, BrunoMikoski.AnimationSequencer.CustomEase customEase);
    // 0x06000002  slot 65535  no body
    public static T SetEase(T t, BrunoMikoski.AnimationSequencer.CustomEase customEase);
  }
}

  // token 0x02000004
  public sealed enum PlayType
  {
    // 0x04000011
    int value__;
    // 0x04000012
    PlayType Forward;
    // 0x04000013
    PlayType Backward;
  }

  // token 0x02000005
  public sealed enum AutoplayType
  {
    // 0x04000014
    int value__;
    // 0x04000015
    AutoplayType Awake;
    // 0x04000016
    AutoplayType OnEnable;
  }

  // token 0x02000006
  private sealed class <PlayEnumerator>d__56
  {
    // 0x04000017
    int <>1__state;
    // 0x04000018
    object <>2__current;
    // 0x04000019
    BrunoMikoski.AnimationSequencer.AnimationSequencerController <>4__this;
    // 0x06000031  slot 65535  RVA 0x04C821FC
    public void .ctor(int <>1__state);
    // 0x06000032  slot 5  RVA 0x04C88898
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000033  slot 6  RVA 0x04C8889C
    private virtual sealed bool MoveNext();
    // 0x06000034  slot 4  RVA 0x04C88914
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x06000035  slot 8  RVA 0x04C8891C
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000036  slot 7  RVA 0x04C8895C
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x1700000A
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x1700000B
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace BrunoMikoski.AnimationSequencer
{
  // token 0x02000003
  public class AnimationSequencerController : UnityEngine.MonoBehaviour
  {
    // 0x04000001
    BrunoMikoski.AnimationSequencer.AnimationStepBase[] animationSteps;
    // 0x04000002
    DG.Tweening.UpdateType updateType;
    // 0x04000003
    bool timeScaleIndependent;
    // 0x04000004
    AutoplayType autoplayMode;
    // 0x04000005
    bool playOnAwake;
    // 0x04000006
    bool pauseOnAwake;
    // 0x04000007
    float playbackSpeed;
    // 0x04000008
    PlayType playType;
    // 0x04000009
    int loops;
    // 0x0400000A
    DG.Tweening.LoopType loopType;
    // 0x0400000B
    bool autoKill;
    // 0x0400000C
    UnityEngine.Events.UnityEvent onStartEvent;
    // 0x0400000D
    UnityEngine.Events.UnityEvent onFinishedEvent;
    // 0x0400000E
    UnityEngine.Events.UnityEvent onProgressEvent;
    // 0x0400000F
    DG.Tweening.Sequence playingSequence;
    // 0x04000010
    PlayType playTypeInternal;
    // 0x06000003  slot 65535  RVA 0x04C81974
    public BrunoMikoski.AnimationSequencer.AnimationStepBase[] get_AnimationSteps();
    // 0x06000004  slot 65535  RVA 0x04C8197C
    public float get_PlaybackSpeed();
    // 0x06000005  slot 65535  RVA 0x04C81984
    public int get_Loops();
    // 0x06000006  slot 65535  RVA 0x04C8198C
    public UnityEngine.Events.UnityEvent get_OnStartEvent();
    // 0x06000007  slot 65535  RVA 0x04C81994
    protected void set_OnStartEvent(UnityEngine.Events.UnityEvent value);
    // 0x06000008  slot 65535  RVA 0x04C8199C
    public UnityEngine.Events.UnityEvent get_OnFinishedEvent();
    // 0x06000009  slot 65535  RVA 0x04C819A4
    protected void set_OnFinishedEvent(UnityEngine.Events.UnityEvent value);
    // 0x0600000A  slot 65535  RVA 0x04C819AC
    public UnityEngine.Events.UnityEvent get_OnProgressEvent();
    // 0x0600000B  slot 65535  RVA 0x04C819B4
    public DG.Tweening.Sequence get_PlayingSequence();
    // 0x0600000C  slot 65535  RVA 0x04C819BC
    public bool get_IsPlaying();
    // 0x0600000D  slot 65535  RVA 0x04C81A04
    public bool get_IsPaused();
    // 0x0600000E  slot 4  RVA 0x04C81A50
    protected virtual void Awake();
    // 0x0600000F  slot 5  RVA 0x04C81AD8
    protected virtual void OnEnable();
    // 0x06000010  slot 65535  RVA 0x04C81A60
    private void Autoplay();
    // 0x06000011  slot 6  RVA 0x04C81AEC
    protected virtual void OnDisable();
    // 0x06000012  slot 7  RVA 0x04C81BC0
    protected virtual void OnDestroy();
    // 0x06000013  slot 8  RVA 0x04C81C24
    public virtual void Play();
    // 0x06000014  slot 65535  RVA 0x04C81BE4
    private void TryCallOnFinishIfPlaying();
    // 0x06000015  slot 9  RVA 0x04C81C34
    public virtual void Play(System.Action onCompleteCallback);
    // 0x06000016  slot 10  RVA 0x04C81D64
    public virtual void PlayForward(bool resetFirst, System.Action onCompleteCallback);
    // 0x06000017  slot 11  RVA 0x04C81E6C
    public virtual void PlayBackwards(bool completeFirst, System.Action onCompleteCallback);
    // 0x06000018  slot 12  RVA 0x04C81F78
    public virtual void SetTime(float seconds, bool andPlay);
    // 0x06000019  slot 13  RVA 0x04C81FCC
    public virtual void SetProgress(float progress, bool andPlay);
    // 0x0600001A  slot 14  RVA 0x04C82044
    public virtual void TogglePause();
    // 0x0600001B  slot 15  RVA 0x04C82058
    public virtual void Pause();
    // 0x0600001C  slot 16  RVA 0x04C820BC
    public virtual void Resume();
    // 0x0600001D  slot 17  RVA 0x04C82118
    public virtual void Complete(bool withCallbacks);
    // 0x0600001E  slot 18  RVA 0x04C82130
    public virtual void Rewind(bool includeDelay);
    // 0x0600001F  slot 19  RVA 0x04C82148
    public virtual void Kill(bool complete);
    // 0x06000020  slot 20  RVA 0x04C82190
    public virtual System.Collections.IEnumerator PlayEnumerator();
    // 0x06000021  slot 21  RVA 0x04C82228
    public virtual DG.Tweening.Sequence GenerateSequence();
    // 0x06000022  slot 22  RVA 0x04C824F0
    public virtual void ResetToInitialState();
    // 0x06000023  slot 65535  RVA 0x04C81B40
    public void ClearPlayingSequence();
    // 0x06000024  slot 65535  RVA 0x04C82574
    public void SetAutoplayMode(AutoplayType autoplayType);
    // 0x06000025  slot 65535  RVA 0x04C8257C
    public void SetPlayOnAwake(bool targetPlayOnAwake);
    // 0x06000026  slot 65535  RVA 0x04C82588
    public void SetPauseOnAwake(bool targetPauseOnAwake);
    // 0x06000027  slot 65535  RVA 0x04C82594
    public void SetTimeScaleIndependent(bool targetTimeScaleIndependent);
    // 0x06000028  slot 65535  RVA 0x04C825A0
    public void SetPlayType(PlayType targetPlayType);
    // 0x06000029  slot 65535  RVA 0x04C825A8
    public void SetUpdateType(DG.Tweening.UpdateType targetUpdateType);
    // 0x0600002A  slot 65535  RVA 0x04C825B0
    public void SetAutoKill(bool targetAutoKill);
    // 0x0600002B  slot 65535  RVA 0x04C825BC
    public void SetLoops(int targetLoops);
    // 0x0600002C  slot 65535  no body
    public bool TryGetStepAtIndex(int index, T result);
    // 0x0600002D  slot 65535  RVA 0x04C825C4
    public void .ctor();
    // 0x0600002E  slot 65535  RVA 0x04C8270C
    private void <GenerateSequence>b__57_0();
    // 0x0600002F  slot 65535  RVA 0x04C8273C
    private void <GenerateSequence>b__57_1();
    // 0x06000030  slot 65535  RVA 0x04C82758
    private void <GenerateSequence>b__57_2();
    // 0x17000001
    public T AnimationSteps { get; set; }
    // 0x17000002
    public T PlaybackSpeed { get; set; }
    // 0x17000003
    public T Loops { get; set; }
    // 0x17000004
    public T OnStartEvent { get; set; }
    // 0x17000005
    public T OnFinishedEvent { get; set; }
    // 0x17000006
    public T OnProgressEvent { get; set; }
    // 0x17000007
    public T PlayingSequence { get; set; }
    // 0x17000008
    public T IsPlaying { get; set; }
    // 0x17000009
    public T IsPaused { get; set; }
  }
}

namespace BrunoMikoski.AnimationSequencer
{
  // token 0x02000007
  public class CustomEase
  {
    // 0x0400001A
    DG.Tweening.Ease ease;
    // 0x0400001B
    UnityEngine.AnimationCurve curve;
    // 0x0400001C
    DG.Tweening.EaseFunction easeFunction;
    // 0x06000037  slot 65535  RVA 0x04C82B80
    public DG.Tweening.Ease get_Ease();
    // 0x06000038  slot 65535  RVA 0x04C82B88
    public bool get_UseCustomCurve();
    // 0x06000039  slot 65535  RVA 0x04C82B98
    public void .ctor(UnityEngine.AnimationCurve curve);
    // 0x0600003A  slot 65535  RVA 0x04C82C60
    public void .ctor(DG.Tweening.Ease ease);
    // 0x0600003B  slot 65535  RVA 0x04C82C90
    public void .ctor();
    // 0x0600003C  slot 65535  RVA 0x04C82CBC
    public float Lerp(float from, float to, float fraction);
    // 0x0600003D  slot 65535  RVA 0x04C82E68
    public float LerpUnclamped(float from, float to, float fraction);
    // 0x0600003E  slot 65535  RVA 0x04C82D04
    public float Evaluate(float time, float duration, float overshootOrAmplitude);
    // 0x0600003F  slot 65535  RVA 0x04C82EB0
    public void ApplyTo(DG.Tweening.TweenParams tweenParams);
    // 0x06000040  slot 65535  no body
    public void ApplyTo(T tween);
    // 0x06000041  slot 4  RVA 0x04C82F00
    public virtual sealed bool Equals(BrunoMikoski.AnimationSequencer.CustomEase other);
    // 0x06000042  slot 0  RVA 0x04C82F48
    public virtual bool Equals(object obj);
    // 0x06000043  slot 2  RVA 0x04C82FE4
    public virtual int GetHashCode();
    // 0x06000044  slot 65535  RVA 0x04C83034
    public static BrunoMikoski.AnimationSequencer.CustomEase get_Linear();
    // 0x06000045  slot 65535  RVA 0x04C83098
    public static BrunoMikoski.AnimationSequencer.CustomEase get_InSine();
    // 0x06000046  slot 65535  RVA 0x04C830FC
    public static BrunoMikoski.AnimationSequencer.CustomEase get_OutSine();
    // 0x06000047  slot 65535  RVA 0x04C83160
    public static BrunoMikoski.AnimationSequencer.CustomEase get_InOutSine();
    // 0x06000048  slot 65535  RVA 0x04C831C4
    public static BrunoMikoski.AnimationSequencer.CustomEase get_InQuad();
    // 0x06000049  slot 65535  RVA 0x04C83228
    public static BrunoMikoski.AnimationSequencer.CustomEase get_OutQuad();
    // 0x0600004A  slot 65535  RVA 0x04C8328C
    public static BrunoMikoski.AnimationSequencer.CustomEase get_InOutQuad();
    // 0x0600004B  slot 65535  RVA 0x04C832F0
    public static BrunoMikoski.AnimationSequencer.CustomEase get_InCubic();
    // 0x0600004C  slot 65535  RVA 0x04C83354
    public static BrunoMikoski.AnimationSequencer.CustomEase get_OutCubic();
    // 0x0600004D  slot 65535  RVA 0x04C833B8
    public static BrunoMikoski.AnimationSequencer.CustomEase get_InOutCubic();
    // 0x0600004E  slot 65535  RVA 0x04C8341C
    public static BrunoMikoski.AnimationSequencer.CustomEase get_InQuart();
    // 0x0600004F  slot 65535  RVA 0x04C83480
    public static BrunoMikoski.AnimationSequencer.CustomEase get_OutQuart();
    // 0x06000050  slot 65535  RVA 0x04C834E4
    public static BrunoMikoski.AnimationSequencer.CustomEase get_InOutQuart();
    // 0x06000051  slot 65535  RVA 0x04C83548
    public static BrunoMikoski.AnimationSequencer.CustomEase get_InQuint();
    // 0x06000052  slot 65535  RVA 0x04C835AC
    public static BrunoMikoski.AnimationSequencer.CustomEase get_OutQuint();
    // 0x06000053  slot 65535  RVA 0x04C83610
    public static BrunoMikoski.AnimationSequencer.CustomEase get_InOutQuint();
    // 0x06000054  slot 65535  RVA 0x04C83674
    public static BrunoMikoski.AnimationSequencer.CustomEase get_InExpo();
    // 0x06000055  slot 65535  RVA 0x04C836D8
    public static BrunoMikoski.AnimationSequencer.CustomEase get_OutExpo();
    // 0x06000056  slot 65535  RVA 0x04C8373C
    public static BrunoMikoski.AnimationSequencer.CustomEase get_InOutExpo();
    // 0x06000057  slot 65535  RVA 0x04C837A0
    public static BrunoMikoski.AnimationSequencer.CustomEase get_InCirc();
    // 0x06000058  slot 65535  RVA 0x04C83804
    public static BrunoMikoski.AnimationSequencer.CustomEase get_OutCirc();
    // 0x06000059  slot 65535  RVA 0x04C83868
    public static BrunoMikoski.AnimationSequencer.CustomEase get_InOutCirc();
    // 0x0600005A  slot 65535  RVA 0x04C838CC
    public static BrunoMikoski.AnimationSequencer.CustomEase get_InElastic();
    // 0x0600005B  slot 65535  RVA 0x04C83930
    public static BrunoMikoski.AnimationSequencer.CustomEase get_OutElastic();
    // 0x0600005C  slot 65535  RVA 0x04C83994
    public static BrunoMikoski.AnimationSequencer.CustomEase get_InOutElastic();
    // 0x0600005D  slot 65535  RVA 0x04C839F8
    public static BrunoMikoski.AnimationSequencer.CustomEase get_InBack();
    // 0x0600005E  slot 65535  RVA 0x04C83A5C
    public static BrunoMikoski.AnimationSequencer.CustomEase get_OutBack();
    // 0x0600005F  slot 65535  RVA 0x04C83AC0
    public static BrunoMikoski.AnimationSequencer.CustomEase get_InOutBack();
    // 0x06000060  slot 65535  RVA 0x04C83B24
    public static BrunoMikoski.AnimationSequencer.CustomEase get_InBounce();
    // 0x06000061  slot 65535  RVA 0x04C83B88
    public static BrunoMikoski.AnimationSequencer.CustomEase get_OutBounce();
    // 0x06000062  slot 65535  RVA 0x04C83BEC
    public static BrunoMikoski.AnimationSequencer.CustomEase get_InOutBounce();
    // 0x06000063  slot 65535  RVA 0x04C83C50
    public static BrunoMikoski.AnimationSequencer.CustomEase get_Flash();
    // 0x06000064  slot 65535  RVA 0x04C83CB4
    public static BrunoMikoski.AnimationSequencer.CustomEase get_InFlash();
    // 0x06000065  slot 65535  RVA 0x04C83D18
    public static BrunoMikoski.AnimationSequencer.CustomEase get_OutFlash();
    // 0x06000066  slot 65535  RVA 0x04C83D7C
    public static BrunoMikoski.AnimationSequencer.CustomEase get_InOutFlash();
    // 0x1700000C
    public T Ease { get; set; }
    // 0x1700000D
    public T UseCustomCurve { get; set; }
    // 0x1700000E
    public ArrayType Linear { get; set; }
    // 0x1700000F
    public FieldType InSine { get; set; }
    // 0x17000010
    public ReturnType OutSine { get; set; }
    // 0x17000011
    public ReturnType InOutSine { get; set; }
    // 0x17000012
    public FieldType InQuad { get; set; }
    // 0x17000013
    public FieldType OutQuad { get; set; }
    // 0x17000014
    public FieldType InOutQuad { get; set; }
    // 0x17000015
    public FieldType InCubic { get; set; }
    // 0x17000016
    public ReturnType OutCubic { get; set; }
    // 0x17000017
    public ReturnType InOutCubic { get; set; }
    // 0x17000018
    public ReturnType InQuart { get; set; }
    // 0x17000019
    public ReturnType OutQuart { get; set; }
    // 0x1700001A
    public ReturnType InOutQuart { get; set; }
    // 0x1700001B
    public T InQuint { get; set; }
    // 0x1700001C
    public T OutQuint { get; set; }
    // 0x1700001D
    public FieldType InOutQuint { get; set; }
    // 0x1700001E
    public FieldType InExpo { get; set; }
    // 0x1700001F
    public FieldType OutExpo { get; set; }
    // 0x17000020
    public FieldType InOutExpo { get; set; }
    // 0x17000021
    public T InCirc { get; set; }
    // 0x17000022
    public U OutCirc { get; set; }
    // 0x17000023
    public T InOutCirc { get; set; }
    // 0x17000024
    public T InElastic { get; set; }
    // 0x17000025
    public T OutElastic { get; set; }
    // 0x17000026
    public T InOutElastic { get; set; }
    // 0x17000027
    public T InBack { get; set; }
    // 0x17000028
    public T OutBack { get; set; }
    // 0x17000029
    public T InOutBack { get; set; }
    // 0x1700002A
    public T InBounce { get; set; }
    // 0x1700002B
    public T OutBounce { get; set; }
    // 0x1700002C
    public T InOutBounce { get; set; }
    // 0x1700002D
    public T Flash { get; set; }
    // 0x1700002E
    public T InFlash { get; set; }
    // 0x1700002F
    public T OutFlash { get; set; }
    // 0x17000030
    public T InOutFlash { get; set; }
  }
}

namespace BrunoMikoski.AnimationSequencer
{
  // token 0x02000008
  public interface AnchoredPositionMoveDOTweenActionBase : BrunoMikoski.AnimationSequencer.DOTweenActionBase
  {
    // 0x0400001D
    DG.Tweening.AxisConstraint axisConstraint;
    // 0x0400001E
    UnityEngine.RectTransform rectTransform;
    // 0x0400001F
    UnityEngine.Vector2 previousAnchorPosition;
    // 0x06000067  slot 4  RVA 0x04C81504
    public virtual System.Type get_TargetComponentType();
    // 0x06000068  slot 65535  RVA 0x04C8157C
    public DG.Tweening.AxisConstraint get_AxisConstraint();
    // 0x06000069  slot 65535  RVA 0x04C81584
    public void set_AxisConstraint(DG.Tweening.AxisConstraint value);
    // 0x0600006A  slot 6  RVA 0x04C8158C
    protected virtual DG.Tweening.Tweener GenerateTween_Internal(UnityEngine.GameObject target, float duration);
    // 0x0600006B  slot 8  no body
    protected virtual UnityEngine.Vector2 GetPosition();
    // 0x0600006C  slot 7  RVA 0x04C81764
    public virtual void ResetToInitialState();
    // 0x0600006D  slot 65535  RVA 0x04C817F8
    protected void .ctor();
    // 0x17000031
    public T TargetComponentType { get; set; }
    // 0x17000032
    public T AxisConstraint { get; set; }
  }
}

namespace BrunoMikoski.AnimationSequencer
{
  // token 0x02000009
  public sealed class AnchoredPositionMoveToPositionDOTweenActionBase : BrunoMikoski.AnimationSequencer.AnchoredPositionMoveDOTweenActionBase
  {
    // 0x04000020
    UnityEngine.Vector2 position;
    // 0x0600006E  slot 65535  RVA 0x04C81850
    public UnityEngine.Vector2 get_Position();
    // 0x0600006F  slot 65535  RVA 0x04C81858
    public void set_Position(UnityEngine.Vector2 value);
    // 0x06000070  slot 5  RVA 0x04C81860
    public virtual string get_DisplayName();
    // 0x06000071  slot 8  RVA 0x04C818A4
    protected virtual UnityEngine.Vector2 GetPosition();
    // 0x06000072  slot 65535  RVA 0x04C818AC
    public void .ctor();
    // 0x17000033
    public T Position { get; set; }
    // 0x17000034
    public T DisplayName { get; set; }
  }
}

namespace BrunoMikoski.AnimationSequencer
{
  // token 0x0200000A
  public sealed class AnchoredPositionMoveToRectTransformPositionDOTweenActionBase : BrunoMikoski.AnimationSequencer.AnchoredPositionMoveDOTweenActionBase
  {
    // 0x04000021
    UnityEngine.RectTransform rectTransform;
    // 0x06000073  slot 65535  RVA 0x04C818D8
    public UnityEngine.RectTransform get_RectTransform();
    // 0x06000074  slot 65535  RVA 0x04C818E0
    public void set_RectTransform(UnityEngine.RectTransform value);
    // 0x06000075  slot 5  RVA 0x04C818E8
    public virtual string get_DisplayName();
    // 0x06000076  slot 8  RVA 0x04C8192C
    protected virtual UnityEngine.Vector2 GetPosition();
    // 0x06000077  slot 65535  RVA 0x04C81948
    public void .ctor();
    // 0x17000035
    public T RectTransform { get; set; }
    // 0x17000036
    public T DisplayName { get; set; }
  }
}

namespace BrunoMikoski.AnimationSequencer
{
  // token 0x0200000B
  public sealed class ColorGraphicDOTWeen : BrunoMikoski.AnimationSequencer.DOTweenActionBase
  {
    // 0x04000022
    UnityEngine.Color color;
    // 0x04000023
    UnityEngine.UI.Graphic targetGraphic;
    // 0x04000024
    UnityEngine.Color previousColor;
    // 0x06000078  slot 4  RVA 0x04C8282C
    public virtual System.Type get_TargetComponentType();
    // 0x06000079  slot 5  RVA 0x04C828A4
    public virtual string get_DisplayName();
    // 0x0600007A  slot 65535  RVA 0x04C828E8
    public UnityEngine.Color get_Color();
    // 0x0600007B  slot 65535  RVA 0x04C828F4
    public void set_Color(UnityEngine.Color value);
    // 0x0600007C  slot 6  RVA 0x04C82900
    protected virtual DG.Tweening.Tweener GenerateTween_Internal(UnityEngine.GameObject target, float duration);
    // 0x0600007D  slot 7  RVA 0x04C82AB4
    public virtual void ResetToInitialState();
    // 0x0600007E  slot 65535  RVA 0x04C82B54
    public void .ctor();
    // 0x17000037
    public T TargetComponentType { get; set; }
    // 0x17000038
    public T DisplayName { get; set; }
    // 0x17000039
    public T Color { get; set; }
  }
}

  // token 0x0200000D
  public sealed enum AnimationDirection
  {
    // 0x04000029
    int value__;
    // 0x0400002A
    AnimationDirection To;
    // 0x0400002B
    AnimationDirection From;
  }

namespace BrunoMikoski.AnimationSequencer
{
  // token 0x0200000C
  public interface DOTweenActionBase
  {
    // 0x04000025
    AnimationDirection direction;
    // 0x04000026
    BrunoMikoski.AnimationSequencer.CustomEase ease;
    // 0x04000027
    bool isRelative;
    // 0x04000028
    System.Type <TargetComponentType>k__BackingField;
    // 0x0600007F  slot 65535  RVA 0x04C83E14
    public AnimationDirection get_Direction();
    // 0x06000080  slot 65535  RVA 0x04C83E1C
    public void set_Direction(AnimationDirection value);
    // 0x06000081  slot 65535  RVA 0x04C83E24
    public BrunoMikoski.AnimationSequencer.CustomEase get_Ease();
    // 0x06000082  slot 65535  RVA 0x04C83E2C
    public void set_Ease(BrunoMikoski.AnimationSequencer.CustomEase value);
    // 0x06000083  slot 65535  RVA 0x04C83E34
    public bool get_IsRelative();
    // 0x06000084  slot 65535  RVA 0x04C83E3C
    public void set_IsRelative(bool value);
    // 0x06000085  slot 4  RVA 0x04C83E48
    public virtual System.Type get_TargetComponentType();
    // 0x06000086  slot 5  no body
    public virtual string get_DisplayName();
    // 0x06000087  slot 6  no body
    protected virtual DG.Tweening.Tweener GenerateTween_Internal(UnityEngine.GameObject target, float duration);
    // 0x06000088  slot 65535  RVA 0x04C83E50
    public DG.Tweening.Tween GenerateTween(UnityEngine.GameObject target, float duration);
    // 0x06000089  slot 7  no body
    public virtual void ResetToInitialState();
    // 0x0600008A  slot 65535  RVA 0x04C81824
    protected void .ctor();
    // 0x1700003A
    public T Direction { get; set; }
    // 0x1700003B
    public T Ease { get; set; }
    // 0x1700003C
    public T IsRelative { get; set; }
    // 0x1700003D
    public T TargetComponentType { get; set; }
    // 0x1700003E
    public T DisplayName { get; set; }
  }
}

namespace BrunoMikoski.AnimationSequencer
{
  // token 0x0200000E
  public sealed class FadeCanvasGroupDOTweenAction : BrunoMikoski.AnimationSequencer.DOTweenActionBase
  {
    // 0x0400002C
    float alpha;
    // 0x0400002D
    bool autoSetActivity;
    // 0x0400002E
    UnityEngine.CanvasGroup canvasGroup;
    // 0x0400002F
    float previousFade;
    // 0x0600008B  slot 4  RVA 0x04C846C8
    public virtual System.Type get_TargetComponentType();
    // 0x0600008C  slot 5  RVA 0x04C84740
    public virtual string get_DisplayName();
    // 0x0600008D  slot 65535  RVA 0x04C84784
    public float get_Alpha();
    // 0x0600008E  slot 65535  RVA 0x04C8478C
    public void set_Alpha(float value);
    // 0x0600008F  slot 6  RVA 0x04C84794
    protected virtual DG.Tweening.Tweener GenerateTween_Internal(UnityEngine.GameObject target, float duration);
    // 0x06000090  slot 7  RVA 0x04C84A60
    public virtual void ResetToInitialState();
    // 0x06000091  slot 65535  RVA 0x04C84AF4
    private void CheckActiveState();
    // 0x06000092  slot 65535  RVA 0x04C84B5C
    private void OnTweenPlay();
    // 0x06000093  slot 65535  RVA 0x04C84B8C
    public void .ctor();
    // 0x1700003F
    public T TargetComponentType { get; set; }
    // 0x17000040
    public T DisplayName { get; set; }
    // 0x17000041
    public T Alpha { get; set; }
  }
}

namespace BrunoMikoski.AnimationSequencer
{
  // token 0x0200000F
  public sealed class FadeGraphicDOTweenAction : BrunoMikoski.AnimationSequencer.DOTweenActionBase
  {
    // 0x04000030
    float alpha;
    // 0x04000031
    UnityEngine.UI.Graphic targetGraphic;
    // 0x04000032
    float previousAlpha;
    // 0x06000094  slot 4  RVA 0x04C84BB8
    public virtual System.Type get_TargetComponentType();
    // 0x06000095  slot 5  RVA 0x04C84C30
    public virtual string get_DisplayName();
    // 0x06000096  slot 65535  RVA 0x04C84C74
    public float get_Alpha();
    // 0x06000097  slot 65535  RVA 0x04C84C7C
    public void set_Alpha(float value);
    // 0x06000098  slot 6  RVA 0x04C84C84
    protected virtual DG.Tweening.Tweener GenerateTween_Internal(UnityEngine.GameObject target, float duration);
    // 0x06000099  slot 7  RVA 0x04C84E20
    public virtual void ResetToInitialState();
    // 0x0600009A  slot 65535  RVA 0x04C84ED4
    public void .ctor();
    // 0x17000042
    public T TargetComponentType { get; set; }
    // 0x17000043
    public T DisplayName { get; set; }
    // 0x17000044
    public T Alpha { get; set; }
  }
}

namespace BrunoMikoski.AnimationSequencer
{
  // token 0x02000010
  public sealed class FillImageDOTweenAction : BrunoMikoski.AnimationSequencer.DOTweenActionBase
  {
    // 0x04000033
    float fillAmount;
    // 0x04000034
    UnityEngine.UI.Image image;
    // 0x04000035
    float previousFillAmount;
    // 0x0600009B  slot 4  RVA 0x04C84F00
    public virtual System.Type get_TargetComponentType();
    // 0x0600009C  slot 5  RVA 0x04C84F78
    public virtual string get_DisplayName();
    // 0x0600009D  slot 65535  RVA 0x04C84FBC
    public float get_FillAmount();
    // 0x0600009E  slot 65535  RVA 0x04C84FC4
    public void set_FillAmount(float value);
    // 0x0600009F  slot 6  RVA 0x04C84FEC
    protected virtual DG.Tweening.Tweener GenerateTween_Internal(UnityEngine.GameObject target, float duration);
    // 0x060000A0  slot 7  RVA 0x04C85178
    public virtual void ResetToInitialState();
    // 0x060000A1  slot 65535  RVA 0x04C8520C
    public void .ctor();
    // 0x17000045
    public T TargetComponentType { get; set; }
    // 0x17000046
    public T DisplayName { get; set; }
    // 0x17000047
    public T FillAmount { get; set; }
  }
}

namespace BrunoMikoski.AnimationSequencer
{
  // token 0x02000011
  public interface MoveDOTweenActionBase : BrunoMikoski.AnimationSequencer.DOTweenActionBase
  {
    // 0x04000036
    bool localMove;
    // 0x04000037
    DG.Tweening.AxisConstraint axisConstraint;
    // 0x04000038
    UnityEngine.Vector3 previousPosition;
    // 0x04000039
    UnityEngine.GameObject previousTarget;
    // 0x060000A2  slot 4  RVA 0x04C85720
    public virtual System.Type get_TargetComponentType();
    // 0x060000A3  slot 65535  RVA 0x04C85798
    public bool get_LocalMove();
    // 0x060000A4  slot 65535  RVA 0x04C857A0
    public void set_LocalMove(bool value);
    // 0x060000A5  slot 65535  RVA 0x04C857AC
    public DG.Tweening.AxisConstraint get_AxisConstraint();
    // 0x060000A6  slot 65535  RVA 0x04C857B4
    public void set_AxisConstraint(DG.Tweening.AxisConstraint value);
    // 0x060000A7  slot 5  RVA 0x04C857BC
    public virtual string get_DisplayName();
    // 0x060000A8  slot 6  RVA 0x04C85800
    protected virtual DG.Tweening.Tweener GenerateTween_Internal(UnityEngine.GameObject target, float duration);
    // 0x060000A9  slot 8  no body
    protected virtual UnityEngine.Vector3 GetPosition();
    // 0x060000AA  slot 7  RVA 0x04C858F8
    public virtual void ResetToInitialState();
    // 0x060000AB  slot 65535  RVA 0x04C859B0
    protected void .ctor();
    // 0x17000048
    public T TargetComponentType { get; set; }
    // 0x17000049
    public T LocalMove { get; set; }
    // 0x1700004A
    public T AxisConstraint { get; set; }
    // 0x1700004B
    public T DisplayName { get; set; }
  }
}

namespace BrunoMikoski.AnimationSequencer
{
  // token 0x02000012
  public sealed class MoveToPositionDOTweenActionBase : BrunoMikoski.AnimationSequencer.MoveDOTweenActionBase
  {
    // 0x0400003A
    UnityEngine.Vector3 position;
    // 0x060000AC  slot 4  RVA 0x04C859DC
    public virtual System.Type get_TargetComponentType();
    // 0x060000AD  slot 65535  RVA 0x04C85A54
    public UnityEngine.Vector3 get_Position();
    // 0x060000AE  slot 65535  RVA 0x04C85A60
    public void set_Position(UnityEngine.Vector3 value);
    // 0x060000AF  slot 5  RVA 0x04C85A6C
    public virtual string get_DisplayName();
    // 0x060000B0  slot 8  RVA 0x04C85AB0
    protected virtual UnityEngine.Vector3 GetPosition();
    // 0x060000B1  slot 65535  RVA 0x04C85ABC
    public void .ctor();
    // 0x1700004C
    public T TargetComponentType { get; set; }
    // 0x1700004D
    public T Position { get; set; }
    // 0x1700004E
    public T DisplayName { get; set; }
  }
}

namespace BrunoMikoski.AnimationSequencer
{
  // token 0x02000013
  public sealed class MoveToTargetDOTweenActionBase : BrunoMikoski.AnimationSequencer.MoveDOTweenActionBase
  {
    // 0x0400003B
    UnityEngine.Transform target;
    // 0x0400003C
    bool useLocalPosition;
    // 0x060000B2  slot 4  RVA 0x04C85AE8
    public virtual System.Type get_TargetComponentType();
    // 0x060000B3  slot 65535  RVA 0x04C85B60
    public UnityEngine.Transform get_Target();
    // 0x060000B4  slot 65535  RVA 0x04C85B68
    public void set_Target(UnityEngine.Transform value);
    // 0x060000B5  slot 65535  RVA 0x04C85B70
    public bool get_UseLocalPosition();
    // 0x060000B6  slot 65535  RVA 0x04C85B78
    public void set_UseLocalPosition(bool value);
    // 0x060000B7  slot 5  RVA 0x04C85B84
    public virtual string get_DisplayName();
    // 0x060000B8  slot 8  RVA 0x04C85BC8
    protected virtual UnityEngine.Vector3 GetPosition();
    // 0x060000B9  slot 65535  RVA 0x04C85BF8
    public void .ctor();
    // 0x1700004F
    public T TargetComponentType { get; set; }
    // 0x17000050
    public T Target { get; set; }
    // 0x17000051
    public T UseLocalPosition { get; set; }
    // 0x17000052
    public T DisplayName { get; set; }
  }
}

namespace BrunoMikoski.AnimationSequencer
{
  // token 0x02000014
  public interface PathDOTweenActionBase : BrunoMikoski.AnimationSequencer.DOTweenActionBase
  {
    // 0x0400003D
    bool isLocal;
    // 0x0400003E
    UnityEngine.Color gizmoColor;
    // 0x0400003F
    int resolution;
    // 0x04000040
    DG.Tweening.PathMode pathMode;
    // 0x04000041
    DG.Tweening.PathType pathType;
    // 0x04000042
    UnityEngine.Transform previousTarget;
    // 0x04000043
    UnityEngine.Vector3 previousPosition;
    // 0x060000BA  slot 4  RVA 0x04C85C24
    public virtual System.Type get_TargetComponentType();
    // 0x060000BB  slot 65535  RVA 0x04C85C9C
    public bool get_IsLocal();
    // 0x060000BC  slot 65535  RVA 0x04C85CA4
    public void set_IsLocal(bool value);
    // 0x060000BD  slot 65535  RVA 0x04C85CB0
    public UnityEngine.Color get_GizmoColor();
    // 0x060000BE  slot 65535  RVA 0x04C85CBC
    public void set_GizmoColor(UnityEngine.Color value);
    // 0x060000BF  slot 65535  RVA 0x04C85CC8
    public int get_Resolution();
    // 0x060000C0  slot 65535  RVA 0x04C85CD0
    public void set_Resolution(int value);
    // 0x060000C1  slot 65535  RVA 0x04C85CD8
    public DG.Tweening.PathMode get_PathMode();
    // 0x060000C2  slot 65535  RVA 0x04C85CE0
    public void set_PathMode(DG.Tweening.PathMode value);
    // 0x060000C3  slot 65535  RVA 0x04C85CE8
    public DG.Tweening.PathType get_PathType();
    // 0x060000C4  slot 65535  RVA 0x04C85CF0
    public void set_PathType(DG.Tweening.PathType value);
    // 0x060000C5  slot 6  RVA 0x04C85CF8
    protected virtual DG.Tweening.Tweener GenerateTween_Internal(UnityEngine.GameObject target, float duration);
    // 0x060000C6  slot 8  no body
    protected virtual UnityEngine.Vector3[] GetPathPositions();
    // 0x060000C7  slot 7  RVA 0x04C85E98
    public virtual void ResetToInitialState();
    // 0x060000C8  slot 65535  RVA 0x04C85F50
    protected void .ctor();
    // 0x17000053
    public T TargetComponentType { get; set; }
    // 0x17000054
    public T IsLocal { get; set; }
    // 0x17000055
    public T GizmoColor { get; set; }
    // 0x17000056
    public T Resolution { get; set; }
    // 0x17000057
    public T PathMode { get; set; }
    // 0x17000058
    public T PathType { get; set; }
  }
}

namespace BrunoMikoski.AnimationSequencer
{
  // token 0x02000015
  public sealed class PathPositionDOTweenActionBase : BrunoMikoski.AnimationSequencer.PathDOTweenActionBase
  {
    // 0x04000044
    UnityEngine.Vector3[] positions;
    // 0x060000C9  slot 65535  RVA 0x04C85F90
    public UnityEngine.Vector3[] get_Positions();
    // 0x060000CA  slot 5  RVA 0x04C85F98
    public virtual string get_DisplayName();
    // 0x060000CB  slot 8  RVA 0x04C85FDC
    protected virtual UnityEngine.Vector3[] GetPathPositions();
    // 0x060000CC  slot 65535  RVA 0x04C85FE4
    public void .ctor();
    // 0x17000059
    public T Positions { get; set; }
    // 0x1700005A
    public T DisplayName { get; set; }
  }
}

namespace BrunoMikoski.AnimationSequencer
{
  // token 0x02000016
  public sealed class PathTransformPositionsDOTweenActionBase : BrunoMikoski.AnimationSequencer.PathDOTweenActionBase
  {
    // 0x04000045
    UnityEngine.Transform[] pointPositions;
    // 0x060000CD  slot 65535  RVA 0x04C86024
    public UnityEngine.Transform[] get_PointPositions();
    // 0x060000CE  slot 65535  RVA 0x04C8602C
    public void set_PointPositions(UnityEngine.Transform[] value);
    // 0x060000CF  slot 5  RVA 0x04C86034
    public virtual string get_DisplayName();
    // 0x060000D0  slot 8  RVA 0x04C86078
    protected virtual UnityEngine.Vector3[] GetPathPositions();
    // 0x060000D1  slot 65535  RVA 0x04C86164
    public void .ctor();
    // 0x1700005B
    public T PointPositions { get; set; }
    // 0x1700005C
    public T DisplayName { get; set; }
  }
}

namespace BrunoMikoski.AnimationSequencer
{
  // token 0x02000017
  public sealed class PunchPositionDOTweenAction : BrunoMikoski.AnimationSequencer.DOTweenActionBase
  {
    // 0x04000046
    UnityEngine.Vector3 punch;
    // 0x04000047
    int vibrato;
    // 0x04000048
    float elasticity;
    // 0x04000049
    bool snapping;
    // 0x0400004A
    UnityEngine.Transform previousTarget;
    // 0x0400004B
    UnityEngine.Vector3 previousPosition;
    // 0x060000D2  slot 4  RVA 0x04C866BC
    public virtual System.Type get_TargetComponentType();
    // 0x060000D3  slot 5  RVA 0x04C86734
    public virtual string get_DisplayName();
    // 0x060000D4  slot 65535  RVA 0x04C86778
    public UnityEngine.Vector3 get_Punch();
    // 0x060000D5  slot 65535  RVA 0x04C86784
    public void set_Punch(UnityEngine.Vector3 value);
    // 0x060000D6  slot 65535  RVA 0x04C86790
    public int get_Vibrato();
    // 0x060000D7  slot 65535  RVA 0x04C86798
    public void set_Vibrato(int value);
    // 0x060000D8  slot 65535  RVA 0x04C867A0
    public float get_Elasticity();
    // 0x060000D9  slot 65535  RVA 0x04C867A8
    public void set_Elasticity(float value);
    // 0x060000DA  slot 65535  RVA 0x04C867B0
    public bool get_Snapping();
    // 0x060000DB  slot 65535  RVA 0x04C867B8
    public void set_Snapping(bool value);
    // 0x060000DC  slot 6  RVA 0x04C867C4
    protected virtual DG.Tweening.Tweener GenerateTween_Internal(UnityEngine.GameObject target, float duration);
    // 0x060000DD  slot 7  RVA 0x04C86850
    public virtual void ResetToInitialState();
    // 0x060000DE  slot 65535  RVA 0x04C868E8
    public void .ctor();
    // 0x1700005D
    public T TargetComponentType { get; set; }
    // 0x1700005E
    public T DisplayName { get; set; }
    // 0x1700005F
    public T Punch { get; set; }
    // 0x17000060
    public T Vibrato { get; set; }
    // 0x17000061
    public T Elasticity { get; set; }
    // 0x17000062
    public T Snapping { get; set; }
  }
}

namespace BrunoMikoski.AnimationSequencer
{
  // token 0x02000018
  public sealed class PunchRotationDOTweenAction : BrunoMikoski.AnimationSequencer.DOTweenActionBase
  {
    // 0x0400004C
    UnityEngine.Vector3 punch;
    // 0x0400004D
    int vibrato;
    // 0x0400004E
    float elasticity;
    // 0x0400004F
    UnityEngine.Transform previousTarget;
    // 0x04000050
    UnityEngine.Quaternion previousRotation;
    // 0x060000DF  slot 4  RVA 0x04C86920
    public virtual System.Type get_TargetComponentType();
    // 0x060000E0  slot 5  RVA 0x04C86998
    public virtual string get_DisplayName();
    // 0x060000E1  slot 65535  RVA 0x04C869DC
    public UnityEngine.Vector3 get_Punch();
    // 0x060000E2  slot 65535  RVA 0x04C869E8
    public void set_Punch(UnityEngine.Vector3 value);
    // 0x060000E3  slot 65535  RVA 0x04C869F4
    public int get_Vibrato();
    // 0x060000E4  slot 65535  RVA 0x04C869FC
    public void set_Vibrato(int value);
    // 0x060000E5  slot 65535  RVA 0x04C86A04
    public float get_Elasticity();
    // 0x060000E6  slot 65535  RVA 0x04C86A0C
    public void set_Elasticity(float value);
    // 0x060000E7  slot 6  RVA 0x04C86A14
    protected virtual DG.Tweening.Tweener GenerateTween_Internal(UnityEngine.GameObject target, float duration);
    // 0x060000E8  slot 7  RVA 0x04C86A9C
    public virtual void ResetToInitialState();
    // 0x060000E9  slot 65535  RVA 0x04C86B34
    public void .ctor();
    // 0x17000063
    public T TargetComponentType { get; set; }
    // 0x17000064
    public T DisplayName { get; set; }
    // 0x17000065
    public T Punch { get; set; }
    // 0x17000066
    public T Vibrato { get; set; }
    // 0x17000067
    public T Elasticity { get; set; }
  }
}

namespace BrunoMikoski.AnimationSequencer
{
  // token 0x02000019
  public sealed class PunchScaleDOTweenAction : BrunoMikoski.AnimationSequencer.DOTweenActionBase
  {
    // 0x04000051
    UnityEngine.Vector3 punch;
    // 0x04000052
    int vibrato;
    // 0x04000053
    float elasticity;
    // 0x04000054
    UnityEngine.Transform previousTarget;
    // 0x04000055
    UnityEngine.Vector3 previousScale;
    // 0x060000EA  slot 5  RVA 0x04C86B6C
    public virtual string get_DisplayName();
    // 0x060000EB  slot 4  RVA 0x04C86BB0
    public virtual System.Type get_TargetComponentType();
    // 0x060000EC  slot 65535  RVA 0x04C86C28
    public UnityEngine.Vector3 get_Punch();
    // 0x060000ED  slot 65535  RVA 0x04C86C34
    public void set_Punch(UnityEngine.Vector3 value);
    // 0x060000EE  slot 65535  RVA 0x04C86C40
    public int get_Vibrato();
    // 0x060000EF  slot 65535  RVA 0x04C86C48
    public void set_Vibrato(int value);
    // 0x060000F0  slot 65535  RVA 0x04C86C50
    public float get_Elasticity();
    // 0x060000F1  slot 65535  RVA 0x04C86C58
    public void set_Elasticity(float value);
    // 0x060000F2  slot 6  RVA 0x04C86C60
    protected virtual DG.Tweening.Tweener GenerateTween_Internal(UnityEngine.GameObject target, float duration);
    // 0x060000F3  slot 7  RVA 0x04C86CDC
    public virtual void ResetToInitialState();
    // 0x060000F4  slot 65535  RVA 0x04C86D74
    public void .ctor();
    // 0x17000068
    public T DisplayName { get; set; }
    // 0x17000069
    public T TargetComponentType { get; set; }
    // 0x1700006A
    public T Punch { get; set; }
    // 0x1700006B
    public T Vibrato { get; set; }
    // 0x1700006C
    public T Elasticity { get; set; }
  }
}

namespace BrunoMikoski.AnimationSequencer
{
  // token 0x0200001A
  public class RectTransformSizeDOTweenAction : BrunoMikoski.AnimationSequencer.DOTweenActionBase
  {
    // 0x04000056
    UnityEngine.Vector2 sizeDelta;
    // 0x04000057
    DG.Tweening.AxisConstraint axisConstraint;
    // 0x04000058
    UnityEngine.RectTransform previousTarget;
    // 0x04000059
    UnityEngine.Vector2 previousSize;
    // 0x060000F5  slot 4  RVA 0x04C86DAC
    public virtual System.Type get_TargetComponentType();
    // 0x060000F6  slot 5  RVA 0x04C86E24
    public virtual string get_DisplayName();
    // 0x060000F7  slot 65535  RVA 0x04C86E68
    public UnityEngine.Vector2 get_SizeDelta();
    // 0x060000F8  slot 65535  RVA 0x04C86E70
    public void set_SizeDelta(UnityEngine.Vector2 value);
    // 0x060000F9  slot 65535  RVA 0x04C86E78
    public DG.Tweening.AxisConstraint get_AxisConstraint();
    // 0x060000FA  slot 65535  RVA 0x04C86E80
    public void set_AxisConstraint(DG.Tweening.AxisConstraint value);
    // 0x060000FB  slot 6  RVA 0x04C86E88
    protected virtual DG.Tweening.Tweener GenerateTween_Internal(UnityEngine.GameObject target, float duration);
    // 0x060000FC  slot 7  RVA 0x04C86F5C
    public virtual void ResetToInitialState();
    // 0x060000FD  slot 65535  RVA 0x04C86FF0
    public void .ctor();
    // 0x1700006D
    public T TargetComponentType { get; set; }
    // 0x1700006E
    public T DisplayName { get; set; }
    // 0x1700006F
    public T SizeDelta { get; set; }
    // 0x17000070
    public T AxisConstraint { get; set; }
  }
}

  // token 0x0200001C
  public sealed enum RotationDirect
  {
    // 0x0400005F
    int value__;
    // 0x04000060
    RotationDirect Default;
    // 0x04000061
    RotationDirect OnlyAdd;
    // 0x04000062
    RotationDirect OnlySub;
  }

namespace BrunoMikoski.AnimationSequencer
{
  // token 0x0200001B
  public interface RotateDOTweenActionBase : BrunoMikoski.AnimationSequencer.DOTweenActionBase
  {
    // 0x0400005A
    bool local;
    // 0x0400005B
    DG.Tweening.RotateMode rotationMode;
    // 0x0400005C
    UnityEngine.Transform previousTarget;
    // 0x0400005D
    UnityEngine.Quaternion previousRotation;
    // 0x0400005E
    RotationDirect rotationDirect;
    // 0x060000FE  slot 4  RVA 0x04C8701C
    public virtual System.Type get_TargetComponentType();
    // 0x060000FF  slot 5  RVA 0x04C87094
    public virtual string get_DisplayName();
    // 0x06000100  slot 65535  RVA 0x04C870D8
    public bool get_Local();
    // 0x06000101  slot 65535  RVA 0x04C870E0
    public void set_Local(bool value);
    // 0x06000102  slot 65535  RVA 0x04C870EC
    public DG.Tweening.RotateMode get_RotationMode();
    // 0x06000103  slot 65535  RVA 0x04C870F4
    public void set_RotationMode(DG.Tweening.RotateMode value);
    // 0x06000104  slot 6  RVA 0x04C870FC
    protected virtual DG.Tweening.Tweener GenerateTween_Internal(UnityEngine.GameObject target, float duration);
    // 0x06000105  slot 65535  RVA 0x04C8727C
    public UnityEngine.Vector3 DealRotationDirection(UnityEngine.Vector3 targetEulerAngle, UnityEngine.Vector3 previousRotation);
    // 0x06000106  slot 8  no body
    protected virtual UnityEngine.Vector3 GetRotation();
    // 0x06000107  slot 7  RVA 0x04C87380
    public virtual void ResetToInitialState();
    // 0x06000108  slot 65535  RVA 0x04C8742C
    protected void .ctor();
    // 0x06000109  slot 65535  RVA 0x04C87340
    internal static float <DealRotationDirection>g__GetAngleBeyond360|15_0(float target, float previous, bool needAdd);
    // 0x17000071
    public T TargetComponentType { get; set; }
    // 0x17000072
    public T DisplayName { get; set; }
    // 0x17000073
    public T Local { get; set; }
    // 0x17000074
    public T RotationMode { get; set; }
  }
}

namespace BrunoMikoski.AnimationSequencer
{
  // token 0x0200001D
  public sealed class RotateToEulerAnglesFromTransformRotateDOTweenAction : BrunoMikoski.AnimationSequencer.RotateDOTweenActionBase
  {
    // 0x04000063
    UnityEngine.Transform target;
    // 0x04000064
    bool useLocalEulerAngles;
    // 0x0600010A  slot 5  RVA 0x04C87458
    public virtual string get_DisplayName();
    // 0x0600010B  slot 65535  RVA 0x04C8749C
    public UnityEngine.Transform get_Target();
    // 0x0600010C  slot 65535  RVA 0x04C874A4
    public void set_Target(UnityEngine.Transform value);
    // 0x0600010D  slot 65535  RVA 0x04C874AC
    public bool get_UseLocalEulerAngles();
    // 0x0600010E  slot 65535  RVA 0x04C874B4
    public void set_UseLocalEulerAngles(bool value);
    // 0x0600010F  slot 8  RVA 0x04C874C0
    protected virtual UnityEngine.Vector3 GetRotation();
    // 0x06000110  slot 65535  RVA 0x04C874F0
    public void .ctor();
    // 0x17000075
    public T DisplayName { get; set; }
    // 0x17000076
    public T Target { get; set; }
    // 0x17000077
    public T UseLocalEulerAngles { get; set; }
  }
}

namespace BrunoMikoski.AnimationSequencer
{
  // token 0x0200001E
  public sealed class RotateToEulerAnglesRotateDOTweenAction : BrunoMikoski.AnimationSequencer.RotateDOTweenActionBase
  {
    // 0x04000065
    UnityEngine.Vector3 eulerAngles;
    // 0x06000111  slot 4  RVA 0x04C8751C
    public virtual System.Type get_TargetComponentType();
    // 0x06000112  slot 5  RVA 0x04C87594
    public virtual string get_DisplayName();
    // 0x06000113  slot 65535  RVA 0x04C875D8
    public UnityEngine.Vector3 get_EulerAngles();
    // 0x06000114  slot 65535  RVA 0x04C875E4
    public void set_EulerAngles(UnityEngine.Vector3 value);
    // 0x06000115  slot 8  RVA 0x04C875F0
    protected virtual UnityEngine.Vector3 GetRotation();
    // 0x06000116  slot 65535  RVA 0x04C875FC
    public void .ctor();
    // 0x17000078
    public T TargetComponentType { get; set; }
    // 0x17000079
    public T DisplayName { get; set; }
    // 0x1700007A
    public T EulerAngles { get; set; }
  }
}

namespace BrunoMikoski.AnimationSequencer
{
  // token 0x0200001F
  public sealed class ScaleDOTweenAction : BrunoMikoski.AnimationSequencer.DOTweenActionBase
  {
    // 0x04000066
    UnityEngine.Vector3 scale;
    // 0x04000067
    DG.Tweening.AxisConstraint axisConstraint;
    // 0x04000068
    System.Nullable<UnityEngine.Vector3> previousState;
    // 0x04000069
    UnityEngine.GameObject previousTarget;
    // 0x06000117  slot 4  RVA 0x04C87628
    public virtual System.Type get_TargetComponentType();
    // 0x06000118  slot 5  RVA 0x04C876A0
    public virtual string get_DisplayName();
    // 0x06000119  slot 65535  RVA 0x04C876E4
    public UnityEngine.Vector3 get_Scale();
    // 0x0600011A  slot 65535  RVA 0x04C876F0
    public void set_Scale(UnityEngine.Vector3 value);
    // 0x0600011B  slot 65535  RVA 0x04C876FC
    public DG.Tweening.AxisConstraint get_AxisConstraint();
    // 0x0600011C  slot 65535  RVA 0x04C87704
    public void set_AxisConstraint(DG.Tweening.AxisConstraint value);
    // 0x0600011D  slot 6  RVA 0x04C8770C
    protected virtual DG.Tweening.Tweener GenerateTween_Internal(UnityEngine.GameObject target, float duration);
    // 0x0600011E  slot 7  RVA 0x04C87804
    public virtual void ResetToInitialState();
    // 0x0600011F  slot 65535  RVA 0x04C8789C
    public void .ctor();
    // 0x1700007B
    public T TargetComponentType { get; set; }
    // 0x1700007C
    public T DisplayName { get; set; }
    // 0x1700007D
    public T Scale { get; set; }
    // 0x1700007E
    public T AxisConstraint { get; set; }
  }
}

namespace BrunoMikoski.AnimationSequencer
{
  // token 0x02000020
  public sealed class ShakePositionDOTweenAction : BrunoMikoski.AnimationSequencer.DOTweenActionBase
  {
    // 0x0400006A
    UnityEngine.Vector3 strength;
    // 0x0400006B
    int vibrato;
    // 0x0400006C
    float randomness;
    // 0x0400006D
    bool snapping;
    // 0x0400006E
    bool fadeout;
    // 0x0400006F
    UnityEngine.Transform previousTarget;
    // 0x04000070
    UnityEngine.Vector3 previousPosition;
    // 0x06000120  slot 4  RVA 0x04C87C0C
    public virtual System.Type get_TargetComponentType();
    // 0x06000121  slot 5  RVA 0x04C87C84
    public virtual string get_DisplayName();
    // 0x06000122  slot 65535  RVA 0x04C87CC8
    public UnityEngine.Vector3 get_Strength();
    // 0x06000123  slot 65535  RVA 0x04C87CD4
    public void set_Strength(UnityEngine.Vector3 value);
    // 0x06000124  slot 65535  RVA 0x04C87CE0
    public int get_Vibrato();
    // 0x06000125  slot 65535  RVA 0x04C87CE8
    public void set_Vibrato(int value);
    // 0x06000126  slot 65535  RVA 0x04C87CF0
    public float get_Randomness();
    // 0x06000127  slot 65535  RVA 0x04C87CF8
    public void set_Randomness(float value);
    // 0x06000128  slot 65535  RVA 0x04C87D00
    public bool get_Snapping();
    // 0x06000129  slot 65535  RVA 0x04C87D08
    public void set_Snapping(bool value);
    // 0x0600012A  slot 65535  RVA 0x04C87D14
    public bool get_Fadeout();
    // 0x0600012B  slot 65535  RVA 0x04C87D1C
    public void set_Fadeout(bool value);
    // 0x0600012C  slot 6  RVA 0x04C87D28
    protected virtual DG.Tweening.Tweener GenerateTween_Internal(UnityEngine.GameObject target, float duration);
    // 0x0600012D  slot 7  RVA 0x04C87DAC
    public virtual void ResetToInitialState();
    // 0x0600012E  slot 65535  RVA 0x04C87E44
    public void .ctor();
    // 0x1700007F
    public T TargetComponentType { get; set; }
    // 0x17000080
    public T DisplayName { get; set; }
    // 0x17000081
    public T Strength { get; set; }
    // 0x17000082
    public T Vibrato { get; set; }
    // 0x17000083
    public T Randomness { get; set; }
    // 0x17000084
    public T Snapping { get; set; }
    // 0x17000085
    public T Fadeout { get; set; }
  }
}

namespace BrunoMikoski.AnimationSequencer
{
  // token 0x02000021
  public sealed class ShakeRotationDOTweenAction : BrunoMikoski.AnimationSequencer.DOTweenActionBase
  {
    // 0x04000071
    UnityEngine.Vector3 strength;
    // 0x04000072
    int vibrato;
    // 0x04000073
    float randomness;
    // 0x04000074
    bool fadeout;
    // 0x04000075
    UnityEngine.Transform previousTarget;
    // 0x04000076
    UnityEngine.Quaternion previousRotation;
    // 0x0600012F  slot 4  RVA 0x04C87E84
    public virtual System.Type get_TargetComponentType();
    // 0x06000130  slot 5  RVA 0x04C87EFC
    public virtual string get_DisplayName();
    // 0x06000131  slot 65535  RVA 0x04C87F40
    public UnityEngine.Vector3 get_Strength();
    // 0x06000132  slot 65535  RVA 0x04C87F4C
    public void set_Strength(UnityEngine.Vector3 value);
    // 0x06000133  slot 65535  RVA 0x04C87F58
    public int get_Vibrato();
    // 0x06000134  slot 65535  RVA 0x04C87F60
    public void set_Vibrato(int value);
    // 0x06000135  slot 65535  RVA 0x04C87F68
    public float get_Randomness();
    // 0x06000136  slot 65535  RVA 0x04C87F70
    public void set_Randomness(float value);
    // 0x06000137  slot 65535  RVA 0x04C87F78
    public bool get_Fadeout();
    // 0x06000138  slot 65535  RVA 0x04C87F80
    public void set_Fadeout(bool value);
    // 0x06000139  slot 6  RVA 0x04C87F8C
    protected virtual DG.Tweening.Tweener GenerateTween_Internal(UnityEngine.GameObject target, float duration);
    // 0x0600013A  slot 7  RVA 0x04C8800C
    public virtual void ResetToInitialState();
    // 0x0600013B  slot 65535  RVA 0x04C880A4
    public void .ctor();
    // 0x17000086
    public T TargetComponentType { get; set; }
    // 0x17000087
    public T DisplayName { get; set; }
    // 0x17000088
    public T Strength { get; set; }
    // 0x17000089
    public T Vibrato { get; set; }
    // 0x1700008A
    public T Randomness { get; set; }
    // 0x1700008B
    public T Fadeout { get; set; }
  }
}

namespace BrunoMikoski.AnimationSequencer
{
  // token 0x02000022
  public sealed class ShakeScaleDOTweenAction : BrunoMikoski.AnimationSequencer.DOTweenActionBase
  {
    // 0x04000077
    UnityEngine.Vector3 strength;
    // 0x04000078
    int vibrato;
    // 0x04000079
    float randomness;
    // 0x0400007A
    bool fadeout;
    // 0x0400007B
    UnityEngine.Transform previousTarget;
    // 0x0400007C
    UnityEngine.Vector3 previousScale;
    // 0x0600013C  slot 4  RVA 0x04C880E4
    public virtual System.Type get_TargetComponentType();
    // 0x0600013D  slot 5  RVA 0x04C8815C
    public virtual string get_DisplayName();
    // 0x0600013E  slot 65535  RVA 0x04C881A0
    public UnityEngine.Vector3 get_Strength();
    // 0x0600013F  slot 65535  RVA 0x04C881AC
    public void set_Strength(UnityEngine.Vector3 value);
    // 0x06000140  slot 65535  RVA 0x04C881B8
    public int get_Vibrato();
    // 0x06000141  slot 65535  RVA 0x04C881C0
    public void set_Vibrato(int value);
    // 0x06000142  slot 65535  RVA 0x04C881C8
    public float get_Randomness();
    // 0x06000143  slot 65535  RVA 0x04C881D0
    public void set_Randomness(float value);
    // 0x06000144  slot 65535  RVA 0x04C881D8
    public bool get_Fadeout();
    // 0x06000145  slot 65535  RVA 0x04C881E0
    public void set_Fadeout(bool value);
    // 0x06000146  slot 6  RVA 0x04C881EC
    protected virtual DG.Tweening.Tweener GenerateTween_Internal(UnityEngine.GameObject target, float duration);
    // 0x06000147  slot 7  RVA 0x04C88268
    public virtual void ResetToInitialState();
    // 0x06000148  slot 65535  RVA 0x04C88300
    public void .ctor();
    // 0x1700008C
    public T TargetComponentType { get; set; }
    // 0x1700008D
    public T DisplayName { get; set; }
    // 0x1700008E
    public T Strength { get; set; }
    // 0x1700008F
    public T Vibrato { get; set; }
    // 0x17000090
    public T Randomness { get; set; }
    // 0x17000091
    public T Fadeout { get; set; }
  }
}

namespace BrunoMikoski.AnimationSequencer
{
  // token 0x02000023
  public sealed class TMP_TextDOTweenAction : BrunoMikoski.AnimationSequencer.DOTweenActionBase
  {
    // 0x0400007D
    string text;
    // 0x0400007E
    bool richText;
    // 0x0400007F
    DG.Tweening.ScrambleMode scrambleMode;
    // 0x04000080
    TMPro.TMP_Text tmpTextComponent;
    // 0x04000081
    string previousText;
    // 0x04000082
    TMPro.TMP_Text previousTarget;
    // 0x06000149  slot 4  RVA 0x04C88340
    public virtual System.Type get_TargetComponentType();
    // 0x0600014A  slot 5  RVA 0x04C883B8
    public virtual string get_DisplayName();
    // 0x0600014B  slot 65535  RVA 0x04C883FC
    public string get_Text();
    // 0x0600014C  slot 65535  RVA 0x04C88404
    public void set_Text(string value);
    // 0x0600014D  slot 65535  RVA 0x04C8840C
    public bool get_RichText();
    // 0x0600014E  slot 65535  RVA 0x04C88414
    public void set_RichText(bool value);
    // 0x0600014F  slot 65535  RVA 0x04C88420
    public DG.Tweening.ScrambleMode get_ScrambleMode();
    // 0x06000150  slot 65535  RVA 0x04C88428
    public void set_ScrambleMode(DG.Tweening.ScrambleMode value);
    // 0x06000151  slot 6  RVA 0x04C88430
    protected virtual DG.Tweening.Tweener GenerateTween_Internal(UnityEngine.GameObject target, float duration);
    // 0x06000152  slot 7  RVA 0x04C885D8
    public virtual void ResetToInitialState();
    // 0x06000153  slot 65535  RVA 0x04C88684
    public void .ctor();
    // 0x17000092
    public T TargetComponentType { get; set; }
    // 0x17000093
    public T DisplayName { get; set; }
    // 0x17000094
    public T Text { get; set; }
    // 0x17000095
    public T RichText { get; set; }
    // 0x17000096
    public T ScrambleMode { get; set; }
  }
}

namespace BrunoMikoski.AnimationSequencer
{
  // token 0x02000024
  public sealed enum FlowType
  {
    // 0x04000083
    int value__;
    // 0x04000084
    BrunoMikoski.AnimationSequencer.FlowType Append;
    // 0x04000085
    BrunoMikoski.AnimationSequencer.FlowType Join;
  }
}

namespace BrunoMikoski.AnimationSequencer
{
  // token 0x02000025
  public interface AnimationStepBase
  {
    // 0x04000086
    float delay;
    // 0x04000087
    BrunoMikoski.AnimationSequencer.FlowType flowType;
    // 0x06000154  slot 65535  RVA 0x04C82788
    public float get_Delay();
    // 0x06000155  slot 65535  RVA 0x04C82790
    public BrunoMikoski.AnimationSequencer.FlowType get_FlowType();
    // 0x06000156  slot 4  no body
    public virtual string get_DisplayName();
    // 0x06000157  slot 5  no body
    public virtual void AddTweenToSequence(DG.Tweening.Sequence animationSequence);
    // 0x06000158  slot 6  no body
    public virtual void ResetToInitialState();
    // 0x06000159  slot 7  RVA 0x04C82798
    public virtual string GetDisplayNameForEditor(int index);
    // 0x0600015A  slot 65535  RVA 0x04C82824
    protected void .ctor();
    // 0x17000097
    public T Delay { get; set; }
    // 0x17000098
    public T FlowType { get; set; }
    // 0x17000099
    public T DisplayName { get; set; }
  }
}

  // token 0x02000027
  private sealed class <>c
  {
    // 0x0400008B
    <>c <>9;
    // 0x0400008C
    System.Func<BrunoMikoski.AnimationSequencer.DOTweenActionBase, string> <>9__16_0;
    // 0x06000167  slot 65535  RVA 0x04C88964
    private static void .cctor();
    // 0x06000168  slot 65535  RVA 0x04C889C4
    public void .ctor();
    // 0x06000169  slot 65535  RVA 0x04C889CC
    internal string <GetDisplayNameForEditor>b__16_0(BrunoMikoski.AnimationSequencer.DOTweenActionBase action);
  }

namespace BrunoMikoski.AnimationSequencer
{
  // token 0x02000026
  public sealed class DOTweenAnimationStep : BrunoMikoski.AnimationSequencer.GameObjectAnimationStep
  {
    // 0x04000088
    int loopCount;
    // 0x04000089
    DG.Tweening.LoopType loopType;
    // 0x0400008A
    BrunoMikoski.AnimationSequencer.DOTweenActionBase[] actions;
    // 0x0600015B  slot 4  RVA 0x04C83F30
    public virtual string get_DisplayName();
    // 0x0600015C  slot 65535  RVA 0x04C83F74
    public int get_LoopCount();
    // 0x0600015D  slot 65535  RVA 0x04C83F7C
    public void set_LoopCount(int value);
    // 0x0600015E  slot 65535  RVA 0x04C83F84
    public DG.Tweening.LoopType get_LoopType();
    // 0x0600015F  slot 65535  RVA 0x04C83F8C
    public void set_LoopType(DG.Tweening.LoopType value);
    // 0x06000160  slot 65535  RVA 0x04C83F94
    public BrunoMikoski.AnimationSequencer.DOTweenActionBase[] get_Actions();
    // 0x06000161  slot 65535  RVA 0x04C83F9C
    public void set_Actions(BrunoMikoski.AnimationSequencer.DOTweenActionBase[] value);
    // 0x06000162  slot 5  RVA 0x04C83FA4
    public virtual void AddTweenToSequence(DG.Tweening.Sequence animationSequence);
    // 0x06000163  slot 6  RVA 0x04C84104
    public virtual void ResetToInitialState();
    // 0x06000164  slot 7  RVA 0x04C84188
    public virtual string GetDisplayNameForEditor(int index);
    // 0x06000165  slot 65535  no body
    public bool TryGetActionAtIndex(int index, T result);
    // 0x06000166  slot 65535  RVA 0x04C8445C
    public void .ctor();
    // 0x1700009A
    public T DisplayName { get; set; }
    // 0x1700009B
    public T LoopCount { get; set; }
    // 0x1700009C
    public T LoopType { get; set; }
    // 0x1700009D
    public T Actions { get; set; }
  }
}

namespace BrunoMikoski.AnimationSequencer
{
  // token 0x02000028
  public interface GameObjectAnimationStep : BrunoMikoski.AnimationSequencer.AnimationStepBase
  {
    // 0x0400008D
    UnityEngine.GameObject target;
    // 0x0400008E
    float duration;
    // 0x0600016A  slot 65535  RVA 0x04C85238
    public UnityEngine.GameObject get_Target();
    // 0x0600016B  slot 65535  RVA 0x04C85240
    public void set_Target(UnityEngine.GameObject value);
    // 0x0600016C  slot 65535  RVA 0x04C85248
    public float get_Duration();
    // 0x0600016D  slot 65535  RVA 0x04C85250
    public void set_Duration(float value);
    // 0x0600016E  slot 65535  RVA 0x04C85258
    public void SetTarget(UnityEngine.GameObject newTarget);
    // 0x0600016F  slot 65535  RVA 0x04C8446C
    protected void .ctor();
    // 0x1700009E
    public T Target { get; set; }
    // 0x1700009F
    public T Duration { get; set; }
  }
}

namespace BrunoMikoski.AnimationSequencer
{
  // token 0x02000029
  public sealed class InvokeCallbackAnimationStep : BrunoMikoski.AnimationSequencer.AnimationStepBase
  {
    // 0x0400008F
    UnityEngine.Events.UnityEvent callback;
    // 0x06000170  slot 65535  RVA 0x04C85260
    public UnityEngine.Events.UnityEvent get_Callback();
    // 0x06000171  slot 65535  RVA 0x04C85268
    public void set_Callback(UnityEngine.Events.UnityEvent value);
    // 0x06000172  slot 4  RVA 0x04C85270
    public virtual string get_DisplayName();
    // 0x06000173  slot 5  RVA 0x04C852B4
    public virtual void AddTweenToSequence(DG.Tweening.Sequence animationSequence);
    // 0x06000174  slot 6  RVA 0x04C853CC
    public virtual void ResetToInitialState();
    // 0x06000175  slot 7  RVA 0x04C853D0
    public virtual string GetDisplayNameForEditor(int index);
    // 0x06000176  slot 65535  RVA 0x04C856A0
    public void .ctor();
    // 0x06000177  slot 65535  RVA 0x04C85704
    private void <AddTweenToSequence>b__6_0();
    // 0x170000A0
    public T Callback { get; set; }
    // 0x170000A1
    public T DisplayName { get; set; }
  }
}

namespace BrunoMikoski.AnimationSequencer
{
  // token 0x0200002A
  public sealed class PlayParticleSystemAnimationStep : BrunoMikoski.AnimationSequencer.AnimationStepBase
  {
    // 0x04000090
    UnityEngine.ParticleSystem particleSystem;
    // 0x04000091
    float duration;
    // 0x04000092
    bool stopEmittingWhenOver;
    // 0x06000178  slot 65535  RVA 0x04C861A4
    public UnityEngine.ParticleSystem get_ParticleSystem();
    // 0x06000179  slot 65535  RVA 0x04C861AC
    public void set_ParticleSystem(UnityEngine.ParticleSystem value);
    // 0x0600017A  slot 65535  RVA 0x04C861B4
    public float get_Duration();
    // 0x0600017B  slot 65535  RVA 0x04C861BC
    public void set_Duration(float value);
    // 0x0600017C  slot 65535  RVA 0x04C861C4
    public bool get_StopEmittingWhenOver();
    // 0x0600017D  slot 65535  RVA 0x04C861CC
    public void set_StopEmittingWhenOver(bool value);
    // 0x0600017E  slot 4  RVA 0x04C861D8
    public virtual string get_DisplayName();
    // 0x0600017F  slot 5  RVA 0x04C8621C
    public virtual void AddTweenToSequence(DG.Tweening.Sequence animationSequence);
    // 0x06000180  slot 6  RVA 0x04C8631C
    public virtual void ResetToInitialState();
    // 0x06000181  slot 65535  RVA 0x04C86320
    private void FinishParticles();
    // 0x06000182  slot 65535  RVA 0x04C86348
    public void SetTarget(UnityEngine.ParticleSystem newTarget);
    // 0x06000183  slot 7  RVA 0x04C86350
    public virtual string GetDisplayNameForEditor(int index);
    // 0x06000184  slot 65535  RVA 0x04C86458
    public void .ctor();
    // 0x06000185  slot 65535  RVA 0x04C86468
    private void <AddTweenToSequence>b__14_0();
    // 0x170000A2
    public T ParticleSystem { get; set; }
    // 0x170000A3
    public T Duration { get; set; }
    // 0x170000A4
    public T StopEmittingWhenOver { get; set; }
    // 0x170000A5
    public T DisplayName { get; set; }
  }
}

namespace BrunoMikoski.AnimationSequencer
{
  // token 0x0200002B
  public sealed class PlaySequenceAnimationStep : BrunoMikoski.AnimationSequencer.AnimationStepBase
  {
    // 0x04000093
    BrunoMikoski.AnimationSequencer.AnimationSequencerController sequencer;
    // 0x06000186  slot 4  RVA 0x04C86484
    public virtual string get_DisplayName();
    // 0x06000187  slot 65535  RVA 0x04C864C8
    public BrunoMikoski.AnimationSequencer.AnimationSequencerController get_Sequencer();
    // 0x06000188  slot 65535  RVA 0x04C864D0
    public void set_Sequencer(BrunoMikoski.AnimationSequencer.AnimationSequencerController value);
    // 0x06000189  slot 5  RVA 0x04C864D8
    public virtual void AddTweenToSequence(DG.Tweening.Sequence animationSequence);
    // 0x0600018A  slot 6  RVA 0x04C86580
    public virtual void ResetToInitialState();
    // 0x0600018B  slot 7  RVA 0x04C865A4
    public virtual string GetDisplayNameForEditor(int index);
    // 0x0600018C  slot 65535  RVA 0x04C866AC
    public void SetTarget(BrunoMikoski.AnimationSequencer.AnimationSequencerController newTarget);
    // 0x0600018D  slot 65535  RVA 0x04C866B4
    public void .ctor();
    // 0x170000A6
    public T DisplayName { get; set; }
    // 0x170000A7
    public T Sequencer { get; set; }
  }
}

namespace BrunoMikoski.AnimationSequencer
{
  // token 0x0200002C
  public sealed class SetGameObjectActiveStep : BrunoMikoski.AnimationSequencer.AnimationStepBase
  {
    // 0x04000094
    UnityEngine.GameObject targetGameObject;
    // 0x04000095
    bool active;
    // 0x04000096
    bool wasActive;
    // 0x0600018E  slot 4  RVA 0x04C878C8
    public virtual string get_DisplayName();
    // 0x0600018F  slot 65535  RVA 0x04C8790C
    public UnityEngine.GameObject get_TargetGameObject();
    // 0x06000190  slot 65535  RVA 0x04C87914
    public void set_TargetGameObject(UnityEngine.GameObject value);
    // 0x06000191  slot 65535  RVA 0x04C8791C
    public bool get_Active();
    // 0x06000192  slot 65535  RVA 0x04C87924
    public void set_Active(bool value);
    // 0x06000193  slot 5  RVA 0x04C87930
    public virtual void AddTweenToSequence(DG.Tweening.Sequence animationSequence);
    // 0x06000194  slot 6  RVA 0x04C87A84
    public virtual void ResetToInitialState();
    // 0x06000195  slot 7  RVA 0x04C87AA8
    public virtual string GetDisplayNameForEditor(int index);
    // 0x06000196  slot 65535  RVA 0x04C87BE0
    public void .ctor();
    // 0x06000197  slot 65535  RVA 0x04C87BE8
    private void <AddTweenToSequence>b__11_0();
    // 0x170000A8
    public T DisplayName { get; set; }
    // 0x170000A9
    public T TargetGameObject { get; set; }
    // 0x170000AA
    public T Active { get; set; }
  }
}

namespace BrunoMikoski.AnimationSequencer
{
  // token 0x0200002D
  public sealed class WaitForIntervalStep : BrunoMikoski.AnimationSequencer.AnimationStepBase
  {
    // 0x04000097
    float interval;
    // 0x06000198  slot 4  RVA 0x04C886B0
    public virtual string get_DisplayName();
    // 0x06000199  slot 65535  RVA 0x04C886F4
    public float get_Interval();
    // 0x0600019A  slot 65535  RVA 0x04C886FC
    public void set_Interval(float value);
    // 0x0600019B  slot 5  RVA 0x04C88704
    public virtual void AddTweenToSequence(DG.Tweening.Sequence animationSequence);
    // 0x0600019C  slot 6  RVA 0x04C887D4
    public virtual void ResetToInitialState();
    // 0x0600019D  slot 7  RVA 0x04C887D8
    public virtual string GetDisplayNameForEditor(int index);
    // 0x0600019E  slot 65535  RVA 0x04C88890
    public void .ctor();
    // 0x170000AB
    public T DisplayName { get; set; }
    // 0x170000AC
    public T Interval { get; set; }
  }
}

  // token 0x0200002F
  private sealed class <>c__DisplayClass0_0
  {
    // 0x04000098
    TMPro.TMP_Text target;
    // 0x060001A0  slot 65535  RVA 0x04C846C0
    public void .ctor();
    // 0x060001A1  slot 65535  RVA 0x04C889EC
    internal string <DOText>b__0();
    // 0x060001A2  slot 65535  RVA 0x04C88A10
    internal void <DOText>b__1(string x);
  }

namespace BrunoMikoski.AnimationSequencer
{
  // token 0x0200002E
  public sealed interface DOTweenExtensions
  {
    // 0x0600019F  slot 65535  RVA 0x04C8447C
    public static DG.Tweening.Core.TweenerCore<string, string, DG.Tweening.Plugins.Options.StringOptions> DOText(TMPro.TMP_Text target, string endValue, float duration, bool richTextEnabled, DG.Tweening.ScrambleMode scrambleMode, string scrambleChars);
  }
}

namespace BrunoMikoski.AnimationSequencer
{
  // token 0x02000030
  public sealed interface StringExtensions
  {
    // 0x060001A3  slot 65535  RVA 0x04C843E0
    public static string Truncate(string value, int maxLength, string truncateString);
  }
}