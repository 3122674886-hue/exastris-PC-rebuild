// DOTween.dll (200 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace DG.Tweening
{
  // token 0x02000002
  public sealed enum AutoPlay
  {
    // 0x04000001
    int value__;
    // 0x04000002
    DG.Tweening.AutoPlay None;
    // 0x04000003
    DG.Tweening.AutoPlay AutoPlaySequences;
    // 0x04000004
    DG.Tweening.AutoPlay AutoPlayTweeners;
    // 0x04000005
    DG.Tweening.AutoPlay All;
  }
}

namespace DG.Tweening
{
  // token 0x02000003
  public sealed enum AxisConstraint
  {
    // 0x04000006
    int value__;
    // 0x04000007
    DG.Tweening.AxisConstraint None;
    // 0x04000008
    DG.Tweening.AxisConstraint X;
    // 0x04000009
    DG.Tweening.AxisConstraint Y;
    // 0x0400000A
    DG.Tweening.AxisConstraint Z;
    // 0x0400000B
    DG.Tweening.AxisConstraint W;
  }
}

namespace DG.Tweening
{
  // token 0x02000004
  public sealed struct Color2
  {
    // 0x0400000C
    UnityEngine.Color ca;
    // 0x0400000D
    UnityEngine.Color cb;
    // 0x06000001  slot 65535  RVA 0x040A383C
    public void .ctor(UnityEngine.Color ca, UnityEngine.Color cb);
    // 0x06000002  slot 65535  RVA 0x040A3850
    public static DG.Tweening.Color2 op_Addition(DG.Tweening.Color2 c1, DG.Tweening.Color2 c2);
    // 0x06000003  slot 65535  RVA 0x040A38E0
    public static DG.Tweening.Color2 op_Subtraction(DG.Tweening.Color2 c1, DG.Tweening.Color2 c2);
    // 0x06000004  slot 65535  RVA 0x040A3970
    public static DG.Tweening.Color2 op_Multiply(DG.Tweening.Color2 c1, float f);
  }
}

namespace DG.Tweening
{
  // token 0x02000005
  public sealed class TweenCallback : System.MulticastDelegate
  {
    // 0x06000005  slot 65535  RVA 0x03DE7764
    public void .ctor(object object, System.IntPtr method);
    // 0x06000006  slot 13  RVA 0x03DEC754
    public virtual void Invoke();
    // 0x06000007  slot 14  RVA 0x03DEC960
    public virtual System.IAsyncResult BeginInvoke(System.AsyncCallback callback, object object);
    // 0x06000008  slot 15  RVA 0x03DEC98C
    public virtual void EndInvoke(System.IAsyncResult result);
  }
}

namespace DG.Tweening
{
  // token 0x02000006
  public sealed class TweenCallback`1 : System.MulticastDelegate
  {
    // 0x06000009  slot 65535  no body
    public void .ctor(object object, System.IntPtr method);
    // 0x0600000A  slot 13  no body
    public virtual void Invoke(T value);
    // 0x0600000B  slot 14  no body
    public virtual System.IAsyncResult BeginInvoke(T value, System.AsyncCallback callback, object object);
    // 0x0600000C  slot 15  no body
    public virtual void EndInvoke(System.IAsyncResult result);
  }
}

namespace DG.Tweening
{
  // token 0x02000007
  public sealed class EaseFunction : System.MulticastDelegate
  {
    // 0x0600000D  slot 65535  RVA 0x040AD33C
    public void .ctor(object object, System.IntPtr method);
    // 0x0600000E  slot 13  RVA 0x040AF840
    public virtual float Invoke(float time, float duration, float overshootOrAmplitude, float period);
    // 0x0600000F  slot 14  RVA 0x040AFAB4
    public virtual System.IAsyncResult BeginInvoke(float time, float duration, float overshootOrAmplitude, float period, System.AsyncCallback callback, object object);
    // 0x06000010  slot 15  RVA 0x040AFB80
    public virtual float EndInvoke(System.IAsyncResult result);
  }
}

  // token 0x02000009
  public sealed interface CubicBezier
  {
    // 0x06000011  slot 65535  RVA 0x04E9D338
    public static UnityEngine.Vector3 GetPointOnSegment(UnityEngine.Vector3 startPoint, UnityEngine.Vector3 startControlPoint, UnityEngine.Vector3 endPoint, UnityEngine.Vector3 endControlPoint, float factor);
    // 0x06000012  slot 65535  RVA 0x04E9D3D0
    public static UnityEngine.Vector3[] GetSegmentPointCloud(UnityEngine.Vector3 startPoint, UnityEngine.Vector3 startControlPoint, UnityEngine.Vector3 endPoint, UnityEngine.Vector3 endControlPoint, int resolution);
    // 0x06000013  slot 65535  RVA 0x04E9D510
    public static void GetSegmentPointCloud(System.Collections.Generic.List<UnityEngine.Vector3> addToList, UnityEngine.Vector3 startPoint, UnityEngine.Vector3 startControlPoint, UnityEngine.Vector3 endPoint, UnityEngine.Vector3 endControlPoint, int resolution);
  }

namespace DG.Tweening
{
  // token 0x02000008
  public sealed interface DOCurve
  {
  }
}

  // token 0x0200000B
  private sealed class <>c__DisplayClass66_0
  {
    // 0x0400002D
    float v;
    // 0x0400002E
    DG.Tweening.Core.DOSetter<float> setter;
    // 0x0600006A  slot 65535  RVA 0x04E9D680
    public void .ctor();
    // 0x0600006B  slot 65535  RVA 0x04E9D688
    internal float <To>b__0();
    // 0x0600006C  slot 65535  RVA 0x04E9D690
    internal void <To>b__1(float x);
  }

namespace DG.Tweening
{
  // token 0x0200000A
  public class DOTween
  {
    // 0x0400000E
    string Version;
    // 0x0400000F
    bool useSafeMode;
    // 0x04000010
    DG.Tweening.Core.Enums.SafeModeLogBehaviour safeModeLogBehaviour;
    // 0x04000011
    DG.Tweening.Core.Enums.NestedTweenFailureBehaviour nestedTweenFailureBehaviour;
    // 0x04000012
    bool showUnityEditorReport;
    // 0x04000013
    float timeScale;
    // 0x04000014
    bool useSmoothDeltaTime;
    // 0x04000015
    float maxSmoothUnscaledTime;
    // 0x04000016
    DG.Tweening.Core.Enums.RewindCallbackMode rewindCallbackMode;
    // 0x04000017
    DG.Tweening.LogBehaviour _logBehaviour;
    // 0x04000018
    System.Func<UnityEngine.LogType, object, bool> onWillLog;
    // 0x04000019
    bool drawGizmos;
    // 0x0400001A
    bool debugMode;
    // 0x0400001B
    bool _fooDebugStoreTargetId;
    // 0x0400001C
    DG.Tweening.UpdateType defaultUpdateType;
    // 0x0400001D
    bool defaultTimeScaleIndependent;
    // 0x0400001E
    DG.Tweening.AutoPlay defaultAutoPlay;
    // 0x0400001F
    bool defaultAutoKill;
    // 0x04000020
    DG.Tweening.LoopType defaultLoopType;
    // 0x04000021
    bool defaultRecyclable;
    // 0x04000022
    DG.Tweening.Ease defaultEaseType;
    // 0x04000023
    float defaultEaseOvershootOrAmplitude;
    // 0x04000024
    float defaultEasePeriod;
    // 0x04000025
    DG.Tweening.Core.DOTweenComponent instance;
    // 0x04000026
    bool _foo_isQuitting;
    // 0x04000027
    int maxActiveTweenersReached;
    // 0x04000028
    int maxActiveSequencesReached;
    // 0x04000029
    DG.Tweening.Core.SafeModeReport safeModeReport;
    // 0x0400002A
    System.Collections.Generic.List<DG.Tweening.TweenCallback> GizmosDelegates;
    // 0x0400002B
    bool initialized;
    // 0x0400002C
    int _isQuittingFrame;
    // 0x06000014  slot 65535  RVA 0x040A573C
    public static DG.Tweening.LogBehaviour get_logBehaviour();
    // 0x06000015  slot 65535  RVA 0x040A57A0
    public static void set_logBehaviour(DG.Tweening.LogBehaviour value);
    // 0x06000016  slot 65535  RVA 0x040A5888
    public static bool get_debugStoreTargetId();
    // 0x06000017  slot 65535  RVA 0x040A5944
    public static void set_debugStoreTargetId(bool value);
    // 0x06000018  slot 65535  RVA 0x040A59B0
    internal static bool get_isQuitting();
    // 0x06000019  slot 65535  RVA 0x040A5A8C
    internal static void set_isQuitting(bool value);
    // 0x0600001A  slot 65535  RVA 0x040A5B30
    public static DG.Tweening.IDOTweenInit Init(System.Nullable<bool> recycleAllByDefault, System.Nullable<bool> useSafeMode, System.Nullable<DG.Tweening.LogBehaviour> logBehaviour);
    // 0x0600001B  slot 65535  RVA 0x040A6424
    private static void AutoInit();
    // 0x0600001C  slot 65535  RVA 0x040A5CB0
    private static DG.Tweening.IDOTweenInit Init(DG.Tweening.Core.DOTweenSettings settings, System.Nullable<bool> recycleAllByDefault, System.Nullable<bool> useSafeMode, System.Nullable<DG.Tweening.LogBehaviour> logBehaviour);
    // 0x0600001D  slot 65535  RVA 0x040A67EC
    public static void SetTweensCapacity(int tweenersCapacity, int sequencesCapacity);
    // 0x0600001E  slot 65535  RVA 0x040A6860
    public static void Clear(bool destroy);
    // 0x0600001F  slot 65535  RVA 0x040A68C4
    internal static void Clear(bool destroy, bool isApplicationQuitting);
    // 0x06000020  slot 65535  RVA 0x040A6CB0
    public static void ClearCachedTweens();
    // 0x06000021  slot 65535  RVA 0x040A6D0C
    public static int Validate();
    // 0x06000022  slot 65535  RVA 0x040A6D68
    public static void ManualUpdate(float deltaTime, float unscaledDeltaTime);
    // 0x06000023  slot 65535  RVA 0x040A6F34
    public static DG.Tweening.Core.TweenerCore<float, float, DG.Tweening.Plugins.Options.FloatOptions> To(DG.Tweening.Core.DOGetter<float> getter, DG.Tweening.Core.DOSetter<float> setter, float endValue, float duration);
    // 0x06000024  slot 65535  RVA 0x040A6FD8
    public static DG.Tweening.Core.TweenerCore<double, double, DG.Tweening.Plugins.Options.NoOptions> To(DG.Tweening.Core.DOGetter<double> getter, DG.Tweening.Core.DOSetter<double> setter, double endValue, float duration);
    // 0x06000025  slot 65535  RVA 0x040A707C
    public static DG.Tweening.Core.TweenerCore<int, int, DG.Tweening.Plugins.Options.NoOptions> To(DG.Tweening.Core.DOGetter<int> getter, DG.Tweening.Core.DOSetter<int> setter, int endValue, float duration);
    // 0x06000026  slot 65535  RVA 0x040A7120
    public static DG.Tweening.Core.TweenerCore<uint, uint, DG.Tweening.Plugins.Options.UintOptions> To(DG.Tweening.Core.DOGetter<uint> getter, DG.Tweening.Core.DOSetter<uint> setter, uint endValue, float duration);
    // 0x06000027  slot 65535  RVA 0x040A71C4
    public static DG.Tweening.Core.TweenerCore<long, long, DG.Tweening.Plugins.Options.NoOptions> To(DG.Tweening.Core.DOGetter<long> getter, DG.Tweening.Core.DOSetter<long> setter, long endValue, float duration);
    // 0x06000028  slot 65535  RVA 0x040A7268
    public static DG.Tweening.Core.TweenerCore<ulong, ulong, DG.Tweening.Plugins.Options.NoOptions> To(DG.Tweening.Core.DOGetter<ulong> getter, DG.Tweening.Core.DOSetter<ulong> setter, ulong endValue, float duration);
    // 0x06000029  slot 65535  RVA 0x040A730C
    public static DG.Tweening.Core.TweenerCore<string, string, DG.Tweening.Plugins.Options.StringOptions> To(DG.Tweening.Core.DOGetter<string> getter, DG.Tweening.Core.DOSetter<string> setter, string endValue, float duration);
    // 0x0600002A  slot 65535  RVA 0x040A73B0
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Vector2, UnityEngine.Vector2, DG.Tweening.Plugins.Options.VectorOptions> To(DG.Tweening.Core.DOGetter<UnityEngine.Vector2> getter, DG.Tweening.Core.DOSetter<UnityEngine.Vector2> setter, UnityEngine.Vector2 endValue, float duration);
    // 0x0600002B  slot 65535  RVA 0x040A7464
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3, DG.Tweening.Plugins.Options.VectorOptions> To(DG.Tweening.Core.DOGetter<UnityEngine.Vector3> getter, DG.Tweening.Core.DOSetter<UnityEngine.Vector3> setter, UnityEngine.Vector3 endValue, float duration);
    // 0x0600002C  slot 65535  RVA 0x040A7520
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Vector4, UnityEngine.Vector4, DG.Tweening.Plugins.Options.VectorOptions> To(DG.Tweening.Core.DOGetter<UnityEngine.Vector4> getter, DG.Tweening.Core.DOSetter<UnityEngine.Vector4> setter, UnityEngine.Vector4 endValue, float duration);
    // 0x0600002D  slot 65535  RVA 0x040A75EC
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Quaternion, UnityEngine.Vector3, DG.Tweening.Plugins.Options.QuaternionOptions> To(DG.Tweening.Core.DOGetter<UnityEngine.Quaternion> getter, DG.Tweening.Core.DOSetter<UnityEngine.Quaternion> setter, UnityEngine.Vector3 endValue, float duration);
    // 0x0600002E  slot 65535  RVA 0x040A76A8
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Color, UnityEngine.Color, DG.Tweening.Plugins.Options.ColorOptions> To(DG.Tweening.Core.DOGetter<UnityEngine.Color> getter, DG.Tweening.Core.DOSetter<UnityEngine.Color> setter, UnityEngine.Color endValue, float duration);
    // 0x0600002F  slot 65535  RVA 0x040A7774
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Rect, UnityEngine.Rect, DG.Tweening.Plugins.Options.RectOptions> To(DG.Tweening.Core.DOGetter<UnityEngine.Rect> getter, DG.Tweening.Core.DOSetter<UnityEngine.Rect> setter, UnityEngine.Rect endValue, float duration);
    // 0x06000030  slot 65535  RVA 0x040A7840
    public static DG.Tweening.Tweener To(DG.Tweening.Core.DOGetter<UnityEngine.RectOffset> getter, DG.Tweening.Core.DOSetter<UnityEngine.RectOffset> setter, UnityEngine.RectOffset endValue, float duration);
    // 0x06000031  slot 65535  no body
    public static DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> To(DG.Tweening.Plugins.Core.ABSTweenPlugin<T1, T2, TPlugOptions> plugin, DG.Tweening.Core.DOGetter<T1> getter, DG.Tweening.Core.DOSetter<T1> setter, T2 endValue, float duration);
    // 0x06000032  slot 65535  RVA 0x040A78E4
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3, DG.Tweening.Plugins.Options.VectorOptions> ToAxis(DG.Tweening.Core.DOGetter<UnityEngine.Vector3> getter, DG.Tweening.Core.DOSetter<UnityEngine.Vector3> setter, float endValue, float duration, DG.Tweening.AxisConstraint axisConstraint);
    // 0x06000033  slot 65535  RVA 0x040A79A4
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Color, UnityEngine.Color, DG.Tweening.Plugins.Options.ColorOptions> ToAlpha(DG.Tweening.Core.DOGetter<UnityEngine.Color> getter, DG.Tweening.Core.DOSetter<UnityEngine.Color> setter, float endValue, float duration);
    // 0x06000034  slot 65535  RVA 0x040A7A8C
    public static DG.Tweening.Tweener To(DG.Tweening.Core.DOSetter<float> setter, float startValue, float endValue, float duration);
    // 0x06000035  slot 65535  RVA 0x040A7C20
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3[], DG.Tweening.Plugins.Options.Vector3ArrayOptions> Punch(DG.Tweening.Core.DOGetter<UnityEngine.Vector3> getter, DG.Tweening.Core.DOSetter<UnityEngine.Vector3> setter, UnityEngine.Vector3 direction, float duration, int vibrato, float elasticity);
    // 0x06000036  slot 65535  RVA 0x040A8174
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3[], DG.Tweening.Plugins.Options.Vector3ArrayOptions> Shake(DG.Tweening.Core.DOGetter<UnityEngine.Vector3> getter, DG.Tweening.Core.DOSetter<UnityEngine.Vector3> setter, float duration, float strength, int vibrato, float randomness, bool ignoreZAxis, bool fadeOut);
    // 0x06000037  slot 65535  RVA 0x040A87DC
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3[], DG.Tweening.Plugins.Options.Vector3ArrayOptions> Shake(DG.Tweening.Core.DOGetter<UnityEngine.Vector3> getter, DG.Tweening.Core.DOSetter<UnityEngine.Vector3> setter, float duration, UnityEngine.Vector3 strength, int vibrato, float randomness, bool fadeOut);
    // 0x06000038  slot 65535  RVA 0x040A8238
    private static DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3[], DG.Tweening.Plugins.Options.Vector3ArrayOptions> Shake(DG.Tweening.Core.DOGetter<UnityEngine.Vector3> getter, DG.Tweening.Core.DOSetter<UnityEngine.Vector3> setter, float duration, UnityEngine.Vector3 strength, int vibrato, float randomness, bool ignoreZAxis, bool vectorBased, bool fadeOut);
    // 0x06000039  slot 65535  RVA 0x040A7F40
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3[], DG.Tweening.Plugins.Options.Vector3ArrayOptions> ToArray(DG.Tweening.Core.DOGetter<UnityEngine.Vector3> getter, DG.Tweening.Core.DOSetter<UnityEngine.Vector3> setter, UnityEngine.Vector3[] endValues, float[] durations);
    // 0x0600003A  slot 65535  RVA 0x040A8ACC
    internal static DG.Tweening.Core.TweenerCore<DG.Tweening.Color2, DG.Tweening.Color2, DG.Tweening.Plugins.Options.ColorOptions> To(DG.Tweening.Core.DOGetter<DG.Tweening.Color2> getter, DG.Tweening.Core.DOSetter<DG.Tweening.Color2> setter, DG.Tweening.Color2 endValue, float duration);
    // 0x0600003B  slot 65535  RVA 0x040A8B8C
    public static DG.Tweening.Sequence Sequence();
    // 0x0600003C  slot 65535  RVA 0x040A8C2C
    public static DG.Tweening.Sequence Sequence(object target);
    // 0x0600003D  slot 65535  RVA 0x040A8CA8
    public static int CompleteAll(bool withCallbacks);
    // 0x0600003E  slot 65535  RVA 0x040A8D3C
    public static int Complete(object targetOrId, bool withCallbacks);
    // 0x0600003F  slot 65535  RVA 0x040A8DF8
    internal static int CompleteAndReturnKilledTot();
    // 0x06000040  slot 65535  RVA 0x040A8E70
    internal static int CompleteAndReturnKilledTot(object targetOrId);
    // 0x06000041  slot 65535  RVA 0x040A8F00
    internal static int CompleteAndReturnKilledTot(object target, object id);
    // 0x06000042  slot 65535  RVA 0x040A8FA4
    internal static int CompleteAndReturnKilledTotExceptFor(object[] excludeTargetsOrIds);
    // 0x06000043  slot 65535  RVA 0x040A9020
    public static int FlipAll();
    // 0x06000044  slot 65535  RVA 0x040A9098
    public static int Flip(object targetOrId);
    // 0x06000045  slot 65535  RVA 0x040A9128
    public static int GotoAll(float to, bool andPlay);
    // 0x06000046  slot 65535  RVA 0x040A91B0
    public static int Goto(object targetOrId, float to, bool andPlay);
    // 0x06000047  slot 65535  RVA 0x040A9260
    public static int KillAll(bool complete);
    // 0x06000048  slot 65535  RVA 0x040A9308
    public static int KillAll(bool complete, object[] idsOrTargetsToExclude);
    // 0x06000049  slot 65535  RVA 0x040A9444
    public static int Kill(object targetOrId, bool complete);
    // 0x0600004A  slot 65535  RVA 0x040A9524
    public static int Kill(object target, object id, bool complete);
    // 0x0600004B  slot 65535  RVA 0x040A960C
    public static int PauseAll();
    // 0x0600004C  slot 65535  RVA 0x040A9684
    public static int Pause(object targetOrId);
    // 0x0600004D  slot 65535  RVA 0x040A9714
    public static int PlayAll();
    // 0x0600004E  slot 65535  RVA 0x040A978C
    public static int Play(object targetOrId);
    // 0x0600004F  slot 65535  RVA 0x040A981C
    public static int Play(object target, object id);
    // 0x06000050  slot 65535  RVA 0x040A98C0
    public static int PlayBackwardsAll();
    // 0x06000051  slot 65535  RVA 0x040A9938
    public static int PlayBackwards(object targetOrId);
    // 0x06000052  slot 65535  RVA 0x040A99C8
    public static int PlayBackwards(object target, object id);
    // 0x06000053  slot 65535  RVA 0x040A9A6C
    public static int PlayForwardAll();
    // 0x06000054  slot 65535  RVA 0x040A9AE4
    public static int PlayForward(object targetOrId);
    // 0x06000055  slot 65535  RVA 0x040A9B74
    public static int PlayForward(object target, object id);
    // 0x06000056  slot 65535  RVA 0x040A9C18
    public static int RestartAll(bool includeDelay);
    // 0x06000057  slot 65535  RVA 0x040A9C94
    public static int Restart(object targetOrId, bool includeDelay, float changeDelayTo);
    // 0x06000058  slot 65535  RVA 0x040A9D44
    public static int Restart(object target, object id, bool includeDelay, float changeDelayTo);
    // 0x06000059  slot 65535  RVA 0x040A9DFC
    public static int RewindAll(bool includeDelay);
    // 0x0600005A  slot 65535  RVA 0x040A9E78
    public static int Rewind(object targetOrId, bool includeDelay);
    // 0x0600005B  slot 65535  RVA 0x040A9F18
    public static int SmoothRewindAll();
    // 0x0600005C  slot 65535  RVA 0x040A9F90
    public static int SmoothRewind(object targetOrId);
    // 0x0600005D  slot 65535  RVA 0x040AA020
    public static int TogglePauseAll();
    // 0x0600005E  slot 65535  RVA 0x040AA098
    public static int TogglePause(object targetOrId);
    // 0x0600005F  slot 65535  RVA 0x040AA128
    public static bool IsTweening(object targetOrId, bool alsoCheckIfIsPlaying);
    // 0x06000060  slot 65535  RVA 0x040AA1BC
    public static int TotalActiveTweens();
    // 0x06000061  slot 65535  RVA 0x040AA220
    public static int TotalPlayingTweens();
    // 0x06000062  slot 65535  RVA 0x040AA27C
    public static System.Collections.Generic.List<DG.Tweening.Tween> PlayingTweens(System.Collections.Generic.List<DG.Tweening.Tween> fillableList);
    // 0x06000063  slot 65535  RVA 0x040AA308
    public static System.Collections.Generic.List<DG.Tweening.Tween> PausedTweens(System.Collections.Generic.List<DG.Tweening.Tween> fillableList);
    // 0x06000064  slot 65535  RVA 0x040AA394
    public static System.Collections.Generic.List<DG.Tweening.Tween> TweensById(object id, bool playingOnly, System.Collections.Generic.List<DG.Tweening.Tween> fillableList);
    // 0x06000065  slot 65535  RVA 0x040AA44C
    public static System.Collections.Generic.List<DG.Tweening.Tween> TweensByTarget(object target, bool playingOnly, System.Collections.Generic.List<DG.Tweening.Tween> fillableList);
    // 0x06000066  slot 65535  RVA 0x040A6E7C
    private static void InitCheck();
    // 0x06000067  slot 65535  no body
    private static DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> ApplyTo(DG.Tweening.Core.DOGetter<T1> getter, DG.Tweening.Core.DOSetter<T1> setter, T2 endValue, float duration, DG.Tweening.Plugins.Core.ABSTweenPlugin<T1, T2, TPlugOptions> plugin);
    // 0x06000068  slot 65535  RVA 0x040AA4EC
    public void .ctor();
    // 0x06000069  slot 65535  RVA 0x040AA4F4
    private static void .cctor();
    // 0x17000001
    public T logBehaviour { get; set; }
    // 0x17000002
    public T debugStoreTargetId { get; set; }
    // 0x17000003
    public T isQuitting { get; set; }
  }
}

  // token 0x0200000D
  private sealed class <>c__DisplayClass0_0
  {
    // 0x0400002F
    float val;
    // 0x04000030
    DG.Tweening.TweenCallback<float> onVirtualUpdate;
    // 0x06000076  slot 65535  RVA 0x04E9DC4C
    public void .ctor();
    // 0x06000077  slot 65535  RVA 0x04E9DC54
    internal float <Float>b__0();
    // 0x06000078  slot 65535  RVA 0x04E9DC5C
    internal void <Float>b__1(float x);
    // 0x06000079  slot 65535  RVA 0x04E9DC64
    internal void <Float>b__2();
  }

  // token 0x0200000E
  private sealed class <>c__DisplayClass1_0
  {
    // 0x04000031
    int val;
    // 0x04000032
    DG.Tweening.TweenCallback<int> onVirtualUpdate;
    // 0x0600007A  slot 65535  RVA 0x04E9DCBC
    public void .ctor();
    // 0x0600007B  slot 65535  RVA 0x04E9DCC4
    internal int <Int>b__0();
    // 0x0600007C  slot 65535  RVA 0x04E9DCCC
    internal void <Int>b__1(int x);
    // 0x0600007D  slot 65535  RVA 0x04E9DCD4
    internal void <Int>b__2();
  }

  // token 0x0200000F
  private sealed class <>c__DisplayClass2_0
  {
    // 0x04000033
    UnityEngine.Vector3 val;
    // 0x04000034
    DG.Tweening.TweenCallback<UnityEngine.Vector3> onVirtualUpdate;
    // 0x0600007E  slot 65535  RVA 0x04E9DD2C
    public void .ctor();
    // 0x0600007F  slot 65535  RVA 0x04E9DD34
    internal UnityEngine.Vector3 <Vector3>b__0();
    // 0x06000080  slot 65535  RVA 0x04E9DD40
    internal void <Vector3>b__1(UnityEngine.Vector3 x);
    // 0x06000081  slot 65535  RVA 0x04E9DD4C
    internal void <Vector3>b__2();
  }

  // token 0x02000010
  private sealed class <>c__DisplayClass3_0
  {
    // 0x04000035
    UnityEngine.Color val;
    // 0x04000036
    DG.Tweening.TweenCallback<UnityEngine.Color> onVirtualUpdate;
    // 0x06000082  slot 65535  RVA 0x04E9DDA8
    public void .ctor();
    // 0x06000083  slot 65535  RVA 0x04E9DDB0
    internal UnityEngine.Color <Color>b__0();
    // 0x06000084  slot 65535  RVA 0x04E9DDBC
    internal void <Color>b__1(UnityEngine.Color x);
    // 0x06000085  slot 65535  RVA 0x04E9DDC8
    internal void <Color>b__2();
  }

namespace DG.Tweening
{
  // token 0x0200000C
  public sealed interface DOVirtual
  {
    // 0x0600006D  slot 65535  RVA 0x040AC870
    public static DG.Tweening.Tweener Float(float from, float to, float duration, DG.Tweening.TweenCallback<float> onVirtualUpdate);
    // 0x0600006E  slot 65535  RVA 0x040ACA58
    public static DG.Tweening.Tweener Int(int from, int to, float duration, DG.Tweening.TweenCallback<int> onVirtualUpdate);
    // 0x0600006F  slot 65535  RVA 0x040ACC38
    public static DG.Tweening.Tweener Vector3(UnityEngine.Vector3 from, UnityEngine.Vector3 to, float duration, DG.Tweening.TweenCallback<UnityEngine.Vector3> onVirtualUpdate);
    // 0x06000070  slot 65535  RVA 0x040ACE4C
    public static DG.Tweening.Tweener Color(UnityEngine.Color from, UnityEngine.Color to, float duration, DG.Tweening.TweenCallback<UnityEngine.Color> onVirtualUpdate);
    // 0x06000071  slot 65535  RVA 0x040AD06C
    public static float EasedValue(float from, float to, float lifetimePercentage, DG.Tweening.Ease easeType);
    // 0x06000072  slot 65535  RVA 0x040AD110
    public static float EasedValue(float from, float to, float lifetimePercentage, DG.Tweening.Ease easeType, float overshoot);
    // 0x06000073  slot 65535  RVA 0x040AD1BC
    public static float EasedValue(float from, float to, float lifetimePercentage, DG.Tweening.Ease easeType, float amplitude, float period);
    // 0x06000074  slot 65535  RVA 0x040AD200
    public static float EasedValue(float from, float to, float lifetimePercentage, UnityEngine.AnimationCurve easeCurve);
    // 0x06000075  slot 65535  RVA 0x040AD39C
    public static DG.Tweening.Tween DelayedCall(float delay, DG.Tweening.TweenCallback callback, bool ignoreTimeScale);
  }
}

namespace DG.Tweening
{
  // token 0x02000011
  public sealed enum Ease
  {
    // 0x04000037
    int value__;
    // 0x04000038
    DG.Tweening.Ease Unset;
    // 0x04000039
    DG.Tweening.Ease Linear;
    // 0x0400003A
    DG.Tweening.Ease InSine;
    // 0x0400003B
    DG.Tweening.Ease OutSine;
    // 0x0400003C
    DG.Tweening.Ease InOutSine;
    // 0x0400003D
    DG.Tweening.Ease InQuad;
    // 0x0400003E
    DG.Tweening.Ease OutQuad;
    // 0x0400003F
    DG.Tweening.Ease InOutQuad;
    // 0x04000040
    DG.Tweening.Ease InCubic;
    // 0x04000041
    DG.Tweening.Ease OutCubic;
    // 0x04000042
    DG.Tweening.Ease InOutCubic;
    // 0x04000043
    DG.Tweening.Ease InQuart;
    // 0x04000044
    DG.Tweening.Ease OutQuart;
    // 0x04000045
    DG.Tweening.Ease InOutQuart;
    // 0x04000046
    DG.Tweening.Ease InQuint;
    // 0x04000047
    DG.Tweening.Ease OutQuint;
    // 0x04000048
    DG.Tweening.Ease InOutQuint;
    // 0x04000049
    DG.Tweening.Ease InExpo;
    // 0x0400004A
    DG.Tweening.Ease OutExpo;
    // 0x0400004B
    DG.Tweening.Ease InOutExpo;
    // 0x0400004C
    DG.Tweening.Ease InCirc;
    // 0x0400004D
    DG.Tweening.Ease OutCirc;
    // 0x0400004E
    DG.Tweening.Ease InOutCirc;
    // 0x0400004F
    DG.Tweening.Ease InElastic;
    // 0x04000050
    DG.Tweening.Ease OutElastic;
    // 0x04000051
    DG.Tweening.Ease InOutElastic;
    // 0x04000052
    DG.Tweening.Ease InBack;
    // 0x04000053
    DG.Tweening.Ease OutBack;
    // 0x04000054
    DG.Tweening.Ease InOutBack;
    // 0x04000055
    DG.Tweening.Ease InBounce;
    // 0x04000056
    DG.Tweening.Ease OutBounce;
    // 0x04000057
    DG.Tweening.Ease InOutBounce;
    // 0x04000058
    DG.Tweening.Ease Flash;
    // 0x04000059
    DG.Tweening.Ease InFlash;
    // 0x0400005A
    DG.Tweening.Ease OutFlash;
    // 0x0400005B
    DG.Tweening.Ease InOutFlash;
    // 0x0400005C
    DG.Tweening.Ease INTERNAL_Zero;
    // 0x0400005D
    DG.Tweening.Ease INTERNAL_Custom;
  }
}

  // token 0x02000013
  private sealed class <>c__DisplayClass2_0
  {
    // 0x0400005E
    float motionDelay;
    // 0x0400005F
    DG.Tweening.EaseFunction customEase;
    // 0x0600008A  slot 65535  RVA 0x04E9DFF4
    public void .ctor();
    // 0x0600008B  slot 65535  RVA 0x04E9DFFC
    internal float <StopMotion>b__0(float time, float duration, float overshootOrAmplitude, float period);
  }

namespace DG.Tweening
{
  // token 0x02000012
  public class EaseFactory
  {
    // 0x06000086  slot 65535  RVA 0x040AE0C4
    public static DG.Tweening.EaseFunction StopMotion(int motionFps, System.Nullable<DG.Tweening.Ease> ease);
    // 0x06000087  slot 65535  RVA 0x040AF788
    public static DG.Tweening.EaseFunction StopMotion(int motionFps, UnityEngine.AnimationCurve animCurve);
    // 0x06000088  slot 65535  RVA 0x040AF6C4
    public static DG.Tweening.EaseFunction StopMotion(int motionFps, DG.Tweening.EaseFunction customEase);
    // 0x06000089  slot 65535  RVA 0x040AF838
    public void .ctor();
  }
}

namespace DG.Tweening
{
  // token 0x02000014
  public interface IDOTweenInit
  {
    // 0x0600008C  slot 0  no body
    public virtual DG.Tweening.IDOTweenInit SetCapacity(int tweenersCapacity, int sequencesCapacity);
  }
}

namespace DG.Tweening
{
  // token 0x02000015
  public sealed enum LinkBehaviour
  {
    // 0x04000060
    int value__;
    // 0x04000061
    DG.Tweening.LinkBehaviour PauseOnDisable;
    // 0x04000062
    DG.Tweening.LinkBehaviour PauseOnDisablePlayOnEnable;
    // 0x04000063
    DG.Tweening.LinkBehaviour PauseOnDisableRestartOnEnable;
    // 0x04000064
    DG.Tweening.LinkBehaviour PlayOnEnable;
    // 0x04000065
    DG.Tweening.LinkBehaviour RestartOnEnable;
    // 0x04000066
    DG.Tweening.LinkBehaviour KillOnDisable;
    // 0x04000067
    DG.Tweening.LinkBehaviour KillOnDestroy;
    // 0x04000068
    DG.Tweening.LinkBehaviour CompleteOnDisable;
    // 0x04000069
    DG.Tweening.LinkBehaviour CompleteAndKillOnDisable;
    // 0x0400006A
    DG.Tweening.LinkBehaviour RewindOnDisable;
    // 0x0400006B
    DG.Tweening.LinkBehaviour RewindAndKillOnDisable;
  }
}

namespace DG.Tweening
{
  // token 0x02000016
  public sealed enum PathMode
  {
    // 0x0400006C
    int value__;
    // 0x0400006D
    DG.Tweening.PathMode Ignore;
    // 0x0400006E
    DG.Tweening.PathMode Full3D;
    // 0x0400006F
    DG.Tweening.PathMode TopDown2D;
    // 0x04000070
    DG.Tweening.PathMode Sidescroller2D;
  }
}

namespace DG.Tweening
{
  // token 0x02000017
  public sealed enum PathType
  {
    // 0x04000071
    int value__;
    // 0x04000072
    DG.Tweening.PathType Linear;
    // 0x04000073
    DG.Tweening.PathType CatmullRom;
    // 0x04000074
    DG.Tweening.PathType CubicBezier;
  }
}

namespace DG.Tweening
{
  // token 0x02000018
  public sealed enum RotateMode
  {
    // 0x04000075
    int value__;
    // 0x04000076
    DG.Tweening.RotateMode Fast;
    // 0x04000077
    DG.Tweening.RotateMode FastBeyond360;
    // 0x04000078
    DG.Tweening.RotateMode WorldAxisAdd;
    // 0x04000079
    DG.Tweening.RotateMode LocalAxisAdd;
  }
}

namespace DG.Tweening
{
  // token 0x02000019
  public sealed enum ScrambleMode
  {
    // 0x0400007A
    int value__;
    // 0x0400007B
    DG.Tweening.ScrambleMode None;
    // 0x0400007C
    DG.Tweening.ScrambleMode All;
    // 0x0400007D
    DG.Tweening.ScrambleMode Uppercase;
    // 0x0400007E
    DG.Tweening.ScrambleMode Lowercase;
    // 0x0400007F
    DG.Tweening.ScrambleMode Numerals;
    // 0x04000080
    DG.Tweening.ScrambleMode Custom;
  }
}

namespace DG.Tweening
{
  // token 0x0200001A
  public sealed interface TweenExtensions
  {
    // 0x0600008D  slot 65535  RVA 0x03DEC998
    public static void Complete(DG.Tweening.Tween t);
    // 0x0600008E  slot 65535  RVA 0x03DEC9A0
    public static void Complete(DG.Tweening.Tween t, bool withCallbacks);
    // 0x0600008F  slot 65535  RVA 0x03DECC24
    public static void Flip(DG.Tweening.Tween t);
    // 0x06000090  slot 65535  RVA 0x03DECDB8
    public static void ForceInit(DG.Tweening.Tween t);
    // 0x06000091  slot 65535  RVA 0x03DEC3AC
    public static void Goto(DG.Tweening.Tween t, float to, bool andPlay);
    // 0x06000092  slot 65535  RVA 0x03DED128
    public static void GotoWithCallbacks(DG.Tweening.Tween t, float to, bool andPlay);
    // 0x06000093  slot 65535  RVA 0x03DECF2C
    private static void DoGoto(DG.Tweening.Tween t, float to, bool andPlay, bool withCallbacks);
    // 0x06000094  slot 65535  RVA 0x03DED134
    public static void Kill(DG.Tweening.Tween t, bool complete);
    // 0x06000095  slot 65535  RVA 0x03DED36C
    public static void ManualUpdate(DG.Tweening.Tween t, float deltaTime, float unscaledDeltaTime);
    // 0x06000096  slot 65535  no body
    public static T Pause(T t);
    // 0x06000097  slot 65535  no body
    public static T Play(T t);
    // 0x06000098  slot 65535  RVA 0x03DED78C
    public static void PlayBackwards(DG.Tweening.Tween t);
    // 0x06000099  slot 65535  RVA 0x03DEDA00
    public static void PlayForward(DG.Tweening.Tween t);
    // 0x0600009A  slot 65535  RVA 0x03DEDC34
    public static void Restart(DG.Tweening.Tween t, bool includeDelay, float changeDelayTo);
    // 0x0600009B  slot 65535  RVA 0x03DEDEBC
    public static void Rewind(DG.Tweening.Tween t, bool includeDelay);
    // 0x0600009C  slot 65535  RVA 0x03DEE170
    public static void SmoothRewind(DG.Tweening.Tween t);
    // 0x0600009D  slot 65535  RVA 0x03DEE3E0
    public static void TogglePause(DG.Tweening.Tween t);
    // 0x0600009E  slot 65535  RVA 0x03DEE5E0
    public static void GotoWaypoint(DG.Tweening.Tween t, int waypointIndex, bool andPlay);
    // 0x0600009F  slot 65535  RVA 0x03DEE964
    public static UnityEngine.YieldInstruction WaitForCompletion(DG.Tweening.Tween t);
    // 0x060000A0  slot 65535  RVA 0x03DEEA50
    public static UnityEngine.YieldInstruction WaitForRewind(DG.Tweening.Tween t);
    // 0x060000A1  slot 65535  RVA 0x03DEEB3C
    public static UnityEngine.YieldInstruction WaitForKill(DG.Tweening.Tween t);
    // 0x060000A2  slot 65535  RVA 0x03DEEC28
    public static UnityEngine.YieldInstruction WaitForElapsedLoops(DG.Tweening.Tween t, int elapsedLoops);
    // 0x060000A3  slot 65535  RVA 0x03DEED24
    public static UnityEngine.YieldInstruction WaitForPosition(DG.Tweening.Tween t, float position);
    // 0x060000A4  slot 65535  RVA 0x03DEEE20
    public static UnityEngine.Coroutine WaitForStart(DG.Tweening.Tween t);
    // 0x060000A5  slot 65535  RVA 0x03DEEF10
    public static int CompletedLoops(DG.Tweening.Tween t);
    // 0x060000A6  slot 65535  RVA 0x03DEEF90
    public static float Delay(DG.Tweening.Tween t);
    // 0x060000A7  slot 65535  RVA 0x03DEF01C
    public static float ElapsedDelay(DG.Tweening.Tween t);
    // 0x060000A8  slot 65535  RVA 0x03DEF0A8
    public static float Duration(DG.Tweening.Tween t, bool includeLoops);
    // 0x060000A9  slot 65535  RVA 0x03DEC2F0
    public static float Elapsed(DG.Tweening.Tween t, bool includeLoops);
    // 0x060000AA  slot 65535  RVA 0x03DEF160
    public static float ElapsedPercentage(DG.Tweening.Tween t, bool includeLoops);
    // 0x060000AB  slot 65535  RVA 0x03DEF234
    public static float ElapsedDirectionalPercentage(DG.Tweening.Tween t);
    // 0x060000AC  slot 65535  RVA 0x03DEF310
    public static bool IsActive(DG.Tweening.Tween t);
    // 0x060000AD  slot 65535  RVA 0x03DEF324
    public static bool IsBackwards(DG.Tweening.Tween t);
    // 0x060000AE  slot 65535  RVA 0x03DEF3AC
    public static bool IsComplete(DG.Tweening.Tween t);
    // 0x060000AF  slot 65535  RVA 0x03DEF434
    public static bool IsInitialized(DG.Tweening.Tween t);
    // 0x060000B0  slot 65535  RVA 0x03DEF4BC
    public static bool IsPlaying(DG.Tweening.Tween t);
    // 0x060000B1  slot 65535  RVA 0x03DEF544
    public static int Loops(DG.Tweening.Tween t);
    // 0x060000B2  slot 65535  RVA 0x03DEF5C4
    public static UnityEngine.Vector3 PathGetPoint(DG.Tweening.Tween t, float pathPercentage);
    // 0x060000B3  slot 65535  RVA 0x03DEF830
    public static UnityEngine.Vector3[] PathGetDrawPoints(DG.Tweening.Tween t, int subdivisionsXSegment);
    // 0x060000B4  slot 65535  RVA 0x03DEFA80
    public static float PathLength(DG.Tweening.Tween t);
  }
}

namespace DG.Tweening
{
  // token 0x0200001B
  public sealed enum LoopType
  {
    // 0x04000081
    int value__;
    // 0x04000082
    DG.Tweening.LoopType Restart;
    // 0x04000083
    DG.Tweening.LoopType Yoyo;
    // 0x04000084
    DG.Tweening.LoopType Incremental;
  }
}

namespace DG.Tweening
{
  // token 0x0200001C
  public sealed class Sequence : DG.Tweening.Tween
  {
    // 0x04000085
    System.Collections.Generic.List<DG.Tweening.Tween> sequencedTweens;
    // 0x04000086
    System.Collections.Generic.List<DG.Tweening.Core.ABSSequentiable> _sequencedObjs;
    // 0x04000087
    float lastTweenInsertTime;
    // 0x060000B5  slot 65535  RVA 0x03DDDCF4
    internal void .ctor();
    // 0x060000B6  slot 65535  RVA 0x03DDDE00
    internal static DG.Tweening.Sequence DoPrepend(DG.Tweening.Sequence inSequence, DG.Tweening.Tween t);
    // 0x060000B7  slot 65535  RVA 0x03DDDF10
    internal static DG.Tweening.Sequence DoInsert(DG.Tweening.Sequence inSequence, DG.Tweening.Tween t, float atPosition);
    // 0x060000B8  slot 65535  RVA 0x03DDE0B0
    internal static DG.Tweening.Sequence DoAppendInterval(DG.Tweening.Sequence inSequence, float interval);
    // 0x060000B9  slot 65535  RVA 0x03DDE0D4
    internal static DG.Tweening.Sequence DoPrependInterval(DG.Tweening.Sequence inSequence, float interval);
    // 0x060000BA  slot 65535  RVA 0x03DDE1B8
    internal static DG.Tweening.Sequence DoInsertCallback(DG.Tweening.Sequence inSequence, DG.Tweening.TweenCallback callback, float atPosition);
    // 0x060000BB  slot 6  RVA 0x03DDE2CC
    internal abstract float UpdateDelay(float elapsed);
    // 0x060000BC  slot 4  RVA 0x03DDE2F8
    internal abstract void Reset();
    // 0x060000BD  slot 5  RVA 0x03DDE40C
    internal abstract bool Validate();
    // 0x060000BE  slot 7  RVA 0x03DDE4CC
    internal abstract bool Startup();
    // 0x060000BF  slot 8  RVA 0x03DDE740
    internal abstract bool ApplyTween(float prevPosition, int prevCompletedLoops, int newCompletedSteps, bool useInversePosition, DG.Tweening.Core.Enums.UpdateMode updateMode, DG.Tweening.Core.Enums.UpdateNotice updateNotice);
    // 0x060000C0  slot 65535  RVA 0x03DDEA9C
    internal static void Setup(DG.Tweening.Sequence s);
    // 0x060000C1  slot 65535  RVA 0x03DDE4D0
    internal static bool DoStartup(DG.Tweening.Sequence s);
    // 0x060000C2  slot 65535  RVA 0x03DDE748
    internal static bool DoApplyTween(DG.Tweening.Sequence s, float prevPosition, int prevCompletedLoops, int newCompletedSteps, bool useInversePosition, DG.Tweening.Core.Enums.UpdateMode updateMode);
    // 0x060000C3  slot 65535  RVA 0x03DDEE8C
    private static bool ApplyInternalCycle(DG.Tweening.Sequence s, float fromPos, float toPos, DG.Tweening.Core.Enums.UpdateMode updateMode, bool useInverse, bool prevPosIsInverse, bool multiCycleStep);
    // 0x060000C4  slot 65535  RVA 0x03DDEC04
    private static void StableSortSequencedObjs(System.Collections.Generic.List<DG.Tweening.Core.ABSSequentiable> list);
    // 0x060000C5  slot 65535  RVA 0x03DDEBA4
    private static bool IsAnyCallbackSet(DG.Tweening.Sequence s);
  }
}

  // token 0x0200001E
  private sealed class <>c__DisplayClass0_0
  {
    // 0x04000088
    UnityEngine.Camera target;
    // 0x0600012C  slot 65535  RVA 0x04E9EEB4
    public void .ctor();
    // 0x0600012D  slot 65535  RVA 0x04E9EEBC
    internal float <DOAspect>b__0();
    // 0x0600012E  slot 65535  RVA 0x04E9EED8
    internal void <DOAspect>b__1(float x);
  }

  // token 0x0200001F
  private sealed class <>c__DisplayClass1_0
  {
    // 0x04000089
    UnityEngine.Camera target;
    // 0x0600012F  slot 65535  RVA 0x04E9F254
    public void .ctor();
    // 0x06000130  slot 65535  RVA 0x04E9F25C
    internal UnityEngine.Color <DOColor>b__0();
    // 0x06000131  slot 65535  RVA 0x04E9F278
    internal void <DOColor>b__1(UnityEngine.Color x);
  }

  // token 0x02000020
  private sealed class <>c__DisplayClass2_0
  {
    // 0x0400008A
    UnityEngine.Camera target;
    // 0x06000132  slot 65535  RVA 0x04E9F594
    public void .ctor();
    // 0x06000133  slot 65535  RVA 0x04E9F59C
    internal float <DOFarClipPlane>b__0();
    // 0x06000134  slot 65535  RVA 0x04E9F5B8
    internal void <DOFarClipPlane>b__1(float x);
  }

  // token 0x02000021
  private sealed class <>c__DisplayClass3_0
  {
    // 0x0400008B
    UnityEngine.Camera target;
    // 0x06000135  slot 65535  RVA 0x04E9F8BC
    public void .ctor();
    // 0x06000136  slot 65535  RVA 0x04E9F8C4
    internal float <DOFieldOfView>b__0();
    // 0x06000137  slot 65535  RVA 0x04E9F8E0
    internal void <DOFieldOfView>b__1(float x);
  }

  // token 0x02000022
  private sealed class <>c__DisplayClass4_0
  {
    // 0x0400008C
    UnityEngine.Camera target;
    // 0x06000138  slot 65535  RVA 0x04E9FB3C
    public void .ctor();
    // 0x06000139  slot 65535  RVA 0x04E9FB44
    internal float <DONearClipPlane>b__0();
    // 0x0600013A  slot 65535  RVA 0x04E9FB60
    internal void <DONearClipPlane>b__1(float x);
  }

  // token 0x02000023
  private sealed class <>c__DisplayClass5_0
  {
    // 0x0400008D
    UnityEngine.Camera target;
    // 0x0600013B  slot 65535  RVA 0x04E9FE04
    public void .ctor();
    // 0x0600013C  slot 65535  RVA 0x04E9FE0C
    internal float <DOOrthoSize>b__0();
    // 0x0600013D  slot 65535  RVA 0x04E9FE28
    internal void <DOOrthoSize>b__1(float x);
  }

  // token 0x02000024
  private sealed class <>c__DisplayClass6_0
  {
    // 0x0400008E
    UnityEngine.Camera target;
    // 0x0600013E  slot 65535  RVA 0x04EA048C
    public void .ctor();
    // 0x0600013F  slot 65535  RVA 0x04EA0494
    internal UnityEngine.Rect <DOPixelRect>b__0();
    // 0x06000140  slot 65535  RVA 0x04EA04B0
    internal void <DOPixelRect>b__1(UnityEngine.Rect x);
  }

  // token 0x02000025
  private sealed class <>c__DisplayClass7_0
  {
    // 0x0400008F
    UnityEngine.Camera target;
    // 0x06000141  slot 65535  RVA 0x04EA0C30
    public void .ctor();
    // 0x06000142  slot 65535  RVA 0x04EA0C38
    internal UnityEngine.Rect <DORect>b__0();
    // 0x06000143  slot 65535  RVA 0x04EA0C54
    internal void <DORect>b__1(UnityEngine.Rect x);
  }

  // token 0x02000026
  private sealed class <>c__DisplayClass8_0
  {
    // 0x04000090
    UnityEngine.Camera target;
    // 0x06000144  slot 65535  RVA 0x04EA0C70
    public void .ctor();
    // 0x06000145  slot 65535  RVA 0x04EA0C78
    internal UnityEngine.Vector3 <DOShakePosition>b__0();
    // 0x06000146  slot 65535  RVA 0x04EA0CA4
    internal void <DOShakePosition>b__1(UnityEngine.Vector3 x);
  }

  // token 0x02000027
  private sealed class <>c__DisplayClass9_0
  {
    // 0x04000091
    UnityEngine.Camera target;
    // 0x06000147  slot 65535  RVA 0x04EA0CF8
    public void .ctor();
    // 0x06000148  slot 65535  RVA 0x04EA0D00
    internal UnityEngine.Vector3 <DOShakePosition>b__0();
    // 0x06000149  slot 65535  RVA 0x04EA0D2C
    internal void <DOShakePosition>b__1(UnityEngine.Vector3 x);
  }

  // token 0x02000028
  private sealed class <>c__DisplayClass10_0
  {
    // 0x04000092
    UnityEngine.Camera target;
    // 0x0600014A  slot 65535  RVA 0x04E9EEF4
    public void .ctor();
    // 0x0600014B  slot 65535  RVA 0x04E9EEFC
    internal UnityEngine.Vector3 <DOShakeRotation>b__0();
    // 0x0600014C  slot 65535  RVA 0x04E9EF28
    internal void <DOShakeRotation>b__1(UnityEngine.Vector3 x);
  }

  // token 0x02000029
  private sealed class <>c__DisplayClass11_0
  {
    // 0x04000093
    UnityEngine.Camera target;
    // 0x0600014D  slot 65535  RVA 0x04E9EF94
    public void .ctor();
    // 0x0600014E  slot 65535  RVA 0x04E9EF9C
    internal UnityEngine.Vector3 <DOShakeRotation>b__0();
    // 0x0600014F  slot 65535  RVA 0x04E9EFC8
    internal void <DOShakeRotation>b__1(UnityEngine.Vector3 x);
  }

  // token 0x0200002A
  private sealed class <>c__DisplayClass12_0
  {
    // 0x04000094
    UnityEngine.Light target;
    // 0x06000150  slot 65535  RVA 0x04E9F034
    public void .ctor();
    // 0x06000151  slot 65535  RVA 0x04E9F03C
    internal UnityEngine.Color <DOColor>b__0();
    // 0x06000152  slot 65535  RVA 0x04E9F058
    internal void <DOColor>b__1(UnityEngine.Color x);
  }

  // token 0x0200002B
  private sealed class <>c__DisplayClass13_0
  {
    // 0x04000095
    UnityEngine.Light target;
    // 0x06000153  slot 65535  RVA 0x04E9F074
    public void .ctor();
    // 0x06000154  slot 65535  RVA 0x04E9F07C
    internal float <DOIntensity>b__0();
    // 0x06000155  slot 65535  RVA 0x04E9F098
    internal void <DOIntensity>b__1(float x);
  }

  // token 0x0200002C
  private sealed class <>c__DisplayClass14_0
  {
    // 0x04000096
    UnityEngine.Light target;
    // 0x06000156  slot 65535  RVA 0x04E9F0B4
    public void .ctor();
    // 0x06000157  slot 65535  RVA 0x04E9F0BC
    internal float <DOShadowStrength>b__0();
    // 0x06000158  slot 65535  RVA 0x04E9F0D8
    internal void <DOShadowStrength>b__1(float x);
  }

  // token 0x0200002D
  private sealed class <>c__DisplayClass15_0
  {
    // 0x04000097
    DG.Tweening.Color2 startValue;
    // 0x04000098
    UnityEngine.LineRenderer target;
    // 0x06000159  slot 65535  RVA 0x04E9F0F4
    public void .ctor();
    // 0x0600015A  slot 65535  RVA 0x04E9F0FC
    internal DG.Tweening.Color2 <DOColor>b__0();
    // 0x0600015B  slot 65535  RVA 0x04E9F108
    internal void <DOColor>b__1(DG.Tweening.Color2 x);
  }

  // token 0x0200002E
  private sealed class <>c__DisplayClass16_0
  {
    // 0x04000099
    UnityEngine.Material target;
    // 0x0600015C  slot 65535  RVA 0x04E9F134
    public void .ctor();
    // 0x0600015D  slot 65535  RVA 0x04E9F13C
    internal UnityEngine.Color <DOColor>b__0();
    // 0x0600015E  slot 65535  RVA 0x04E9F158
    internal void <DOColor>b__1(UnityEngine.Color x);
  }

  // token 0x0200002F
  private sealed class <>c__DisplayClass17_0
  {
    // 0x0400009A
    UnityEngine.Material target;
    // 0x0400009B
    string property;
    // 0x0600015F  slot 65535  RVA 0x04E9F174
    public void .ctor();
    // 0x06000160  slot 65535  RVA 0x04E9F17C
    internal UnityEngine.Color <DOColor>b__0();
    // 0x06000161  slot 65535  RVA 0x04E9F1A0
    internal void <DOColor>b__1(UnityEngine.Color x);
  }

  // token 0x02000030
  private sealed class <>c__DisplayClass18_0
  {
    // 0x0400009C
    UnityEngine.Material target;
    // 0x0400009D
    int propertyID;
    // 0x06000162  slot 65535  RVA 0x04E9F1C4
    public void .ctor();
    // 0x06000163  slot 65535  RVA 0x04E9F1CC
    internal UnityEngine.Color <DOColor>b__0();
    // 0x06000164  slot 65535  RVA 0x04E9F1F0
    internal void <DOColor>b__1(UnityEngine.Color x);
  }

  // token 0x02000031
  private sealed class <>c__DisplayClass19_0
  {
    // 0x0400009E
    UnityEngine.Material target;
    // 0x06000165  slot 65535  RVA 0x04E9F214
    public void .ctor();
    // 0x06000166  slot 65535  RVA 0x04E9F21C
    internal UnityEngine.Color <DOFade>b__0();
    // 0x06000167  slot 65535  RVA 0x04E9F238
    internal void <DOFade>b__1(UnityEngine.Color x);
  }

  // token 0x02000032
  private sealed class <>c__DisplayClass20_0
  {
    // 0x0400009F
    UnityEngine.Material target;
    // 0x040000A0
    string property;
    // 0x06000168  slot 65535  RVA 0x04E9F294
    public void .ctor();
    // 0x06000169  slot 65535  RVA 0x04E9F29C
    internal UnityEngine.Color <DOFade>b__0();
    // 0x0600016A  slot 65535  RVA 0x04E9F2C0
    internal void <DOFade>b__1(UnityEngine.Color x);
  }

  // token 0x02000033
  private sealed class <>c__DisplayClass21_0
  {
    // 0x040000A1
    UnityEngine.Material target;
    // 0x040000A2
    int propertyID;
    // 0x0600016B  slot 65535  RVA 0x04E9F2E4
    public void .ctor();
    // 0x0600016C  slot 65535  RVA 0x04E9F2EC
    internal UnityEngine.Color <DOFade>b__0();
    // 0x0600016D  slot 65535  RVA 0x04E9F310
    internal void <DOFade>b__1(UnityEngine.Color x);
  }

  // token 0x02000034
  private sealed class <>c__DisplayClass22_0
  {
    // 0x040000A3
    UnityEngine.Material target;
    // 0x040000A4
    string property;
    // 0x0600016E  slot 65535  RVA 0x04E9F334
    public void .ctor();
    // 0x0600016F  slot 65535  RVA 0x04E9F33C
    internal float <DOFloat>b__0();
    // 0x06000170  slot 65535  RVA 0x04E9F360
    internal void <DOFloat>b__1(float x);
  }

  // token 0x02000035
  private sealed class <>c__DisplayClass23_0
  {
    // 0x040000A5
    UnityEngine.Material target;
    // 0x040000A6
    int propertyID;
    // 0x06000171  slot 65535  RVA 0x04E9F384
    public void .ctor();
    // 0x06000172  slot 65535  RVA 0x04E9F38C
    internal float <DOFloat>b__0();
    // 0x06000173  slot 65535  RVA 0x04E9F3B0
    internal void <DOFloat>b__1(float x);
  }

  // token 0x02000036
  private sealed class <>c__DisplayClass24_0
  {
    // 0x040000A7
    UnityEngine.Material target;
    // 0x06000174  slot 65535  RVA 0x04E9F3D4
    public void .ctor();
    // 0x06000175  slot 65535  RVA 0x04E9F3DC
    internal UnityEngine.Vector2 <DOOffset>b__0();
    // 0x06000176  slot 65535  RVA 0x04E9F3F8
    internal void <DOOffset>b__1(UnityEngine.Vector2 x);
  }

  // token 0x02000037
  private sealed class <>c__DisplayClass25_0
  {
    // 0x040000A8
    UnityEngine.Material target;
    // 0x040000A9
    string property;
    // 0x06000177  slot 65535  RVA 0x04E9F414
    public void .ctor();
    // 0x06000178  slot 65535  RVA 0x04E9F41C
    internal UnityEngine.Vector2 <DOOffset>b__0();
    // 0x06000179  slot 65535  RVA 0x04E9F440
    internal void <DOOffset>b__1(UnityEngine.Vector2 x);
  }

  // token 0x02000038
  private sealed class <>c__DisplayClass26_0
  {
    // 0x040000AA
    UnityEngine.Material target;
    // 0x0600017A  slot 65535  RVA 0x04E9F464
    public void .ctor();
    // 0x0600017B  slot 65535  RVA 0x04E9F46C
    internal UnityEngine.Vector2 <DOTiling>b__0();
    // 0x0600017C  slot 65535  RVA 0x04E9F488
    internal void <DOTiling>b__1(UnityEngine.Vector2 x);
  }

  // token 0x02000039
  private sealed class <>c__DisplayClass27_0
  {
    // 0x040000AB
    UnityEngine.Material target;
    // 0x040000AC
    string property;
    // 0x0600017D  slot 65535  RVA 0x04E9F4A4
    public void .ctor();
    // 0x0600017E  slot 65535  RVA 0x04E9F4AC
    internal UnityEngine.Vector2 <DOTiling>b__0();
    // 0x0600017F  slot 65535  RVA 0x04E9F4D0
    internal void <DOTiling>b__1(UnityEngine.Vector2 x);
  }

  // token 0x0200003A
  private sealed class <>c__DisplayClass28_0
  {
    // 0x040000AD
    UnityEngine.Material target;
    // 0x040000AE
    string property;
    // 0x06000180  slot 65535  RVA 0x04E9F4F4
    public void .ctor();
    // 0x06000181  slot 65535  RVA 0x04E9F4FC
    internal UnityEngine.Vector4 <DOVector>b__0();
    // 0x06000182  slot 65535  RVA 0x04E9F520
    internal void <DOVector>b__1(UnityEngine.Vector4 x);
  }

  // token 0x0200003B
  private sealed class <>c__DisplayClass29_0
  {
    // 0x040000AF
    UnityEngine.Material target;
    // 0x040000B0
    int propertyID;
    // 0x06000183  slot 65535  RVA 0x04E9F544
    public void .ctor();
    // 0x06000184  slot 65535  RVA 0x04E9F54C
    internal UnityEngine.Vector4 <DOVector>b__0();
    // 0x06000185  slot 65535  RVA 0x04E9F570
    internal void <DOVector>b__1(UnityEngine.Vector4 x);
  }

  // token 0x0200003C
  private sealed class <>c__DisplayClass30_0
  {
    // 0x040000B1
    UnityEngine.TrailRenderer target;
    // 0x06000186  slot 65535  RVA 0x04E9F5D4
    public void .ctor();
    // 0x06000187  slot 65535  RVA 0x04E9F5DC
    internal UnityEngine.Vector2 <DOResize>b__0();
    // 0x06000188  slot 65535  RVA 0x04E9F630
    internal void <DOResize>b__1(UnityEngine.Vector2 x);
  }

  // token 0x0200003D
  private sealed class <>c__DisplayClass31_0
  {
    // 0x040000B2
    UnityEngine.TrailRenderer target;
    // 0x06000189  slot 65535  RVA 0x04E9F67C
    public void .ctor();
    // 0x0600018A  slot 65535  RVA 0x04E9F684
    internal float <DOTime>b__0();
    // 0x0600018B  slot 65535  RVA 0x04E9F6A0
    internal void <DOTime>b__1(float x);
  }

  // token 0x0200003E
  private sealed class <>c__DisplayClass32_0
  {
    // 0x040000B3
    UnityEngine.Transform target;
    // 0x0600018C  slot 65535  RVA 0x04E9F6BC
    public void .ctor();
    // 0x0600018D  slot 65535  RVA 0x04E9F6C4
    internal UnityEngine.Vector3 <DOMove>b__0();
    // 0x0600018E  slot 65535  RVA 0x04E9F6E0
    internal void <DOMove>b__1(UnityEngine.Vector3 x);
  }

  // token 0x0200003F
  private sealed class <>c__DisplayClass33_0
  {
    // 0x040000B4
    UnityEngine.Transform target;
    // 0x0600018F  slot 65535  RVA 0x04E9F6FC
    public void .ctor();
    // 0x06000190  slot 65535  RVA 0x04E9F704
    internal UnityEngine.Vector3 <DOMoveX>b__0();
    // 0x06000191  slot 65535  RVA 0x04E9F720
    internal void <DOMoveX>b__1(UnityEngine.Vector3 x);
  }

  // token 0x02000040
  private sealed class <>c__DisplayClass34_0
  {
    // 0x040000B5
    UnityEngine.Transform target;
    // 0x06000192  slot 65535  RVA 0x04E9F73C
    public void .ctor();
    // 0x06000193  slot 65535  RVA 0x04E9F744
    internal UnityEngine.Vector3 <DOMoveY>b__0();
    // 0x06000194  slot 65535  RVA 0x04E9F760
    internal void <DOMoveY>b__1(UnityEngine.Vector3 x);
  }

  // token 0x02000041
  private sealed class <>c__DisplayClass35_0
  {
    // 0x040000B6
    UnityEngine.Transform target;
    // 0x06000195  slot 65535  RVA 0x04E9F77C
    public void .ctor();
    // 0x06000196  slot 65535  RVA 0x04E9F784
    internal UnityEngine.Vector3 <DOMoveZ>b__0();
    // 0x06000197  slot 65535  RVA 0x04E9F7A0
    internal void <DOMoveZ>b__1(UnityEngine.Vector3 x);
  }

  // token 0x02000042
  private sealed class <>c__DisplayClass36_0
  {
    // 0x040000B7
    UnityEngine.Transform target;
    // 0x06000198  slot 65535  RVA 0x04E9F7BC
    public void .ctor();
    // 0x06000199  slot 65535  RVA 0x04E9F7C4
    internal UnityEngine.Vector3 <DOLocalMove>b__0();
    // 0x0600019A  slot 65535  RVA 0x04E9F7E0
    internal void <DOLocalMove>b__1(UnityEngine.Vector3 x);
  }

  // token 0x02000043
  private sealed class <>c__DisplayClass37_0
  {
    // 0x040000B8
    UnityEngine.Transform target;
    // 0x0600019B  slot 65535  RVA 0x04E9F7FC
    public void .ctor();
    // 0x0600019C  slot 65535  RVA 0x04E9F804
    internal UnityEngine.Vector3 <DOLocalMoveX>b__0();
    // 0x0600019D  slot 65535  RVA 0x04E9F820
    internal void <DOLocalMoveX>b__1(UnityEngine.Vector3 x);
  }

  // token 0x02000044
  private sealed class <>c__DisplayClass38_0
  {
    // 0x040000B9
    UnityEngine.Transform target;
    // 0x0600019E  slot 65535  RVA 0x04E9F83C
    public void .ctor();
    // 0x0600019F  slot 65535  RVA 0x04E9F844
    internal UnityEngine.Vector3 <DOLocalMoveY>b__0();
    // 0x060001A0  slot 65535  RVA 0x04E9F860
    internal void <DOLocalMoveY>b__1(UnityEngine.Vector3 x);
  }

  // token 0x02000045
  private sealed class <>c__DisplayClass39_0
  {
    // 0x040000BA
    UnityEngine.Transform target;
    // 0x060001A1  slot 65535  RVA 0x04E9F87C
    public void .ctor();
    // 0x060001A2  slot 65535  RVA 0x04E9F884
    internal UnityEngine.Vector3 <DOLocalMoveZ>b__0();
    // 0x060001A3  slot 65535  RVA 0x04E9F8A0
    internal void <DOLocalMoveZ>b__1(UnityEngine.Vector3 x);
  }

  // token 0x02000046
  private sealed class <>c__DisplayClass40_0
  {
    // 0x040000BB
    UnityEngine.Transform target;
    // 0x060001A4  slot 65535  RVA 0x04E9F8FC
    public void .ctor();
    // 0x060001A5  slot 65535  RVA 0x04E9F904
    internal UnityEngine.Quaternion <DORotate>b__0();
    // 0x060001A6  slot 65535  RVA 0x04E9F920
    internal void <DORotate>b__1(UnityEngine.Quaternion x);
  }

  // token 0x02000047
  private sealed class <>c__DisplayClass41_0
  {
    // 0x040000BC
    UnityEngine.Transform target;
    // 0x060001A7  slot 65535  RVA 0x04E9F93C
    public void .ctor();
    // 0x060001A8  slot 65535  RVA 0x04E9F944
    internal UnityEngine.Quaternion <DORotateQuaternion>b__0();
    // 0x060001A9  slot 65535  RVA 0x04E9F960
    internal void <DORotateQuaternion>b__1(UnityEngine.Quaternion x);
  }

  // token 0x02000048
  private sealed class <>c__DisplayClass42_0
  {
    // 0x040000BD
    UnityEngine.Transform target;
    // 0x060001AA  slot 65535  RVA 0x04E9F97C
    public void .ctor();
    // 0x060001AB  slot 65535  RVA 0x04E9F984
    internal UnityEngine.Quaternion <DOLocalRotate>b__0();
    // 0x060001AC  slot 65535  RVA 0x04E9F9A0
    internal void <DOLocalRotate>b__1(UnityEngine.Quaternion x);
  }

  // token 0x02000049
  private sealed class <>c__DisplayClass43_0
  {
    // 0x040000BE
    UnityEngine.Transform target;
    // 0x060001AD  slot 65535  RVA 0x04E9F9BC
    public void .ctor();
    // 0x060001AE  slot 65535  RVA 0x04E9F9C4
    internal UnityEngine.Quaternion <DOLocalRotateQuaternion>b__0();
    // 0x060001AF  slot 65535  RVA 0x04E9F9E0
    internal void <DOLocalRotateQuaternion>b__1(UnityEngine.Quaternion x);
  }

  // token 0x0200004A
  private sealed class <>c__DisplayClass44_0
  {
    // 0x040000BF
    UnityEngine.Transform target;
    // 0x060001B0  slot 65535  RVA 0x04E9F9FC
    public void .ctor();
    // 0x060001B1  slot 65535  RVA 0x04E9FA04
    internal UnityEngine.Vector3 <DOScale>b__0();
    // 0x060001B2  slot 65535  RVA 0x04E9FA20
    internal void <DOScale>b__1(UnityEngine.Vector3 x);
  }

  // token 0x0200004B
  private sealed class <>c__DisplayClass45_0
  {
    // 0x040000C0
    UnityEngine.Transform target;
    // 0x060001B3  slot 65535  RVA 0x04E9FA3C
    public void .ctor();
    // 0x060001B4  slot 65535  RVA 0x04E9FA44
    internal UnityEngine.Vector3 <DOScale>b__0();
    // 0x060001B5  slot 65535  RVA 0x04E9FA60
    internal void <DOScale>b__1(UnityEngine.Vector3 x);
  }

  // token 0x0200004C
  private sealed class <>c__DisplayClass46_0
  {
    // 0x040000C1
    UnityEngine.Transform target;
    // 0x060001B6  slot 65535  RVA 0x04E9FA7C
    public void .ctor();
    // 0x060001B7  slot 65535  RVA 0x04E9FA84
    internal UnityEngine.Vector3 <DOScaleX>b__0();
    // 0x060001B8  slot 65535  RVA 0x04E9FAA0
    internal void <DOScaleX>b__1(UnityEngine.Vector3 x);
  }

  // token 0x0200004D
  private sealed class <>c__DisplayClass47_0
  {
    // 0x040000C2
    UnityEngine.Transform target;
    // 0x060001B9  slot 65535  RVA 0x04E9FABC
    public void .ctor();
    // 0x060001BA  slot 65535  RVA 0x04E9FAC4
    internal UnityEngine.Vector3 <DOScaleY>b__0();
    // 0x060001BB  slot 65535  RVA 0x04E9FAE0
    internal void <DOScaleY>b__1(UnityEngine.Vector3 x);
  }

  // token 0x0200004E
  private sealed class <>c__DisplayClass48_0
  {
    // 0x040000C3
    UnityEngine.Transform target;
    // 0x060001BC  slot 65535  RVA 0x04E9FAFC
    public void .ctor();
    // 0x060001BD  slot 65535  RVA 0x04E9FB04
    internal UnityEngine.Vector3 <DOScaleZ>b__0();
    // 0x060001BE  slot 65535  RVA 0x04E9FB20
    internal void <DOScaleZ>b__1(UnityEngine.Vector3 x);
  }

  // token 0x0200004F
  private sealed class <>c__DisplayClass51_0
  {
    // 0x040000C4
    UnityEngine.Transform target;
    // 0x060001BF  slot 65535  RVA 0x04E9FB7C
    public void .ctor();
    // 0x060001C0  slot 65535  RVA 0x04E9FB84
    internal UnityEngine.Quaternion <LookAt>b__0();
    // 0x060001C1  slot 65535  RVA 0x04E9FBA0
    internal void <LookAt>b__1(UnityEngine.Quaternion x);
  }

  // token 0x02000050
  private sealed class <>c__DisplayClass52_0
  {
    // 0x040000C5
    UnityEngine.Transform target;
    // 0x060001C2  slot 65535  RVA 0x04E9FBBC
    public void .ctor();
    // 0x060001C3  slot 65535  RVA 0x04E9FBC4
    internal UnityEngine.Vector3 <DOPunchPosition>b__0();
    // 0x060001C4  slot 65535  RVA 0x04E9FBE0
    internal void <DOPunchPosition>b__1(UnityEngine.Vector3 x);
  }

  // token 0x02000051
  private sealed class <>c__DisplayClass53_0
  {
    // 0x040000C6
    UnityEngine.Transform target;
    // 0x060001C5  slot 65535  RVA 0x04E9FBFC
    public void .ctor();
    // 0x060001C6  slot 65535  RVA 0x04E9FC04
    internal UnityEngine.Vector3 <DOPunchScale>b__0();
    // 0x060001C7  slot 65535  RVA 0x04E9FC20
    internal void <DOPunchScale>b__1(UnityEngine.Vector3 x);
  }

  // token 0x02000052
  private sealed class <>c__DisplayClass54_0
  {
    // 0x040000C7
    UnityEngine.Transform target;
    // 0x060001C8  slot 65535  RVA 0x04E9FC3C
    public void .ctor();
    // 0x060001C9  slot 65535  RVA 0x04E9FC44
    internal UnityEngine.Vector3 <DOPunchRotation>b__0();
    // 0x060001CA  slot 65535  RVA 0x04E9FC60
    internal void <DOPunchRotation>b__1(UnityEngine.Vector3 x);
  }

  // token 0x02000053
  private sealed class <>c__DisplayClass55_0
  {
    // 0x040000C8
    UnityEngine.Transform target;
    // 0x060001CB  slot 65535  RVA 0x04E9FC94
    public void .ctor();
    // 0x060001CC  slot 65535  RVA 0x04E9FC9C
    internal UnityEngine.Vector3 <DOShakePosition>b__0();
    // 0x060001CD  slot 65535  RVA 0x04E9FCB8
    internal void <DOShakePosition>b__1(UnityEngine.Vector3 x);
  }

  // token 0x02000054
  private sealed class <>c__DisplayClass56_0
  {
    // 0x040000C9
    UnityEngine.Transform target;
    // 0x060001CE  slot 65535  RVA 0x04E9FCD4
    public void .ctor();
    // 0x060001CF  slot 65535  RVA 0x04E9FCDC
    internal UnityEngine.Vector3 <DOShakePosition>b__0();
    // 0x060001D0  slot 65535  RVA 0x04E9FCF8
    internal void <DOShakePosition>b__1(UnityEngine.Vector3 x);
  }

  // token 0x02000055
  private sealed class <>c__DisplayClass57_0
  {
    // 0x040000CA
    UnityEngine.Transform target;
    // 0x060001D1  slot 65535  RVA 0x04E9FD14
    public void .ctor();
    // 0x060001D2  slot 65535  RVA 0x04E9FD1C
    internal UnityEngine.Vector3 <DOShakeRotation>b__0();
    // 0x060001D3  slot 65535  RVA 0x04E9FD38
    internal void <DOShakeRotation>b__1(UnityEngine.Vector3 x);
  }

  // token 0x02000056
  private sealed class <>c__DisplayClass58_0
  {
    // 0x040000CB
    UnityEngine.Transform target;
    // 0x060001D4  slot 65535  RVA 0x04E9FD6C
    public void .ctor();
    // 0x060001D5  slot 65535  RVA 0x04E9FD74
    internal UnityEngine.Vector3 <DOShakeRotation>b__0();
    // 0x060001D6  slot 65535  RVA 0x04E9FD90
    internal void <DOShakeRotation>b__1(UnityEngine.Vector3 x);
  }

  // token 0x02000057
  private sealed class <>c__DisplayClass59_0
  {
    // 0x040000CC
    UnityEngine.Transform target;
    // 0x060001D7  slot 65535  RVA 0x04E9FDC4
    public void .ctor();
    // 0x060001D8  slot 65535  RVA 0x04E9FDCC
    internal UnityEngine.Vector3 <DOShakeScale>b__0();
    // 0x060001D9  slot 65535  RVA 0x04E9FDE8
    internal void <DOShakeScale>b__1(UnityEngine.Vector3 x);
  }

  // token 0x02000058
  private sealed class <>c__DisplayClass60_0
  {
    // 0x040000CD
    UnityEngine.Transform target;
    // 0x060001DA  slot 65535  RVA 0x04E9FE44
    public void .ctor();
    // 0x060001DB  slot 65535  RVA 0x04E9FE4C
    internal UnityEngine.Vector3 <DOShakeScale>b__0();
    // 0x060001DC  slot 65535  RVA 0x04E9FE68
    internal void <DOShakeScale>b__1(UnityEngine.Vector3 x);
  }

  // token 0x02000059
  private sealed class <>c__DisplayClass61_0
  {
    // 0x040000CE
    UnityEngine.Transform target;
    // 0x040000CF
    float startPosY;
    // 0x040000D0
    bool offsetYSet;
    // 0x040000D1
    float offsetY;
    // 0x040000D2
    DG.Tweening.Sequence s;
    // 0x040000D3
    UnityEngine.Vector3 endValue;
    // 0x040000D4
    DG.Tweening.Tween yTween;
    // 0x060001DD  slot 65535  RVA 0x04E9FE84
    public void .ctor();
    // 0x060001DE  slot 65535  RVA 0x04E9FE8C
    internal UnityEngine.Vector3 <DOJump>b__0();
    // 0x060001DF  slot 65535  RVA 0x04E9FEA8
    internal void <DOJump>b__1(UnityEngine.Vector3 x);
    // 0x060001E0  slot 65535  RVA 0x04E9FEC4
    internal void <DOJump>b__2();
    // 0x060001E1  slot 65535  RVA 0x04E9FEF8
    internal UnityEngine.Vector3 <DOJump>b__3();
    // 0x060001E2  slot 65535  RVA 0x04E9FF14
    internal void <DOJump>b__4(UnityEngine.Vector3 x);
    // 0x060001E3  slot 65535  RVA 0x04E9FF30
    internal UnityEngine.Vector3 <DOJump>b__5();
    // 0x060001E4  slot 65535  RVA 0x04E9FF4C
    internal void <DOJump>b__6(UnityEngine.Vector3 x);
    // 0x060001E5  slot 65535  RVA 0x04E9FF68
    internal void <DOJump>b__7();
  }

  // token 0x0200005A
  private sealed class <>c__DisplayClass62_0
  {
    // 0x040000D5
    UnityEngine.Transform target;
    // 0x040000D6
    float startPosY;
    // 0x040000D7
    bool offsetYSet;
    // 0x040000D8
    float offsetY;
    // 0x040000D9
    DG.Tweening.Sequence s;
    // 0x040000DA
    UnityEngine.Vector3 endValue;
    // 0x040000DB
    DG.Tweening.Tween yTween;
    // 0x060001E6  slot 65535  RVA 0x04EA0028
    public void .ctor();
    // 0x060001E7  slot 65535  RVA 0x04EA0030
    internal UnityEngine.Vector3 <DOLocalJump>b__0();
    // 0x060001E8  slot 65535  RVA 0x04EA004C
    internal void <DOLocalJump>b__1(UnityEngine.Vector3 x);
    // 0x060001E9  slot 65535  RVA 0x04EA0068
    internal void <DOLocalJump>b__2();
    // 0x060001EA  slot 65535  RVA 0x04EA009C
    internal UnityEngine.Vector3 <DOLocalJump>b__3();
    // 0x060001EB  slot 65535  RVA 0x04EA00B8
    internal void <DOLocalJump>b__4(UnityEngine.Vector3 x);
    // 0x060001EC  slot 65535  RVA 0x04EA00D4
    internal UnityEngine.Vector3 <DOLocalJump>b__5();
    // 0x060001ED  slot 65535  RVA 0x04EA00F0
    internal void <DOLocalJump>b__6(UnityEngine.Vector3 x);
    // 0x060001EE  slot 65535  RVA 0x04EA010C
    internal void <DOLocalJump>b__7();
  }

  // token 0x0200005B
  private sealed class <>c__DisplayClass63_0
  {
    // 0x040000DC
    UnityEngine.Transform target;
    // 0x060001EF  slot 65535  RVA 0x04EA01CC
    public void .ctor();
    // 0x060001F0  slot 65535  RVA 0x04EA01D4
    internal UnityEngine.Vector3 <DOPath>b__0();
    // 0x060001F1  slot 65535  RVA 0x04EA01F0
    internal void <DOPath>b__1(UnityEngine.Vector3 x);
  }

  // token 0x0200005C
  private sealed class <>c__DisplayClass64_0
  {
    // 0x040000DD
    UnityEngine.Transform target;
    // 0x060001F2  slot 65535  RVA 0x04EA020C
    public void .ctor();
    // 0x060001F3  slot 65535  RVA 0x04EA0214
    internal UnityEngine.Vector3 <DOLocalPath>b__0();
    // 0x060001F4  slot 65535  RVA 0x04EA0230
    internal void <DOLocalPath>b__1(UnityEngine.Vector3 x);
  }

  // token 0x0200005D
  private sealed class <>c__DisplayClass65_0
  {
    // 0x040000DE
    UnityEngine.Transform target;
    // 0x060001F5  slot 65535  RVA 0x04EA024C
    public void .ctor();
    // 0x060001F6  slot 65535  RVA 0x04EA0254
    internal UnityEngine.Vector3 <DOPath>b__0();
    // 0x060001F7  slot 65535  RVA 0x04EA0270
    internal void <DOPath>b__1(UnityEngine.Vector3 x);
  }

  // token 0x0200005E
  private sealed class <>c__DisplayClass66_0
  {
    // 0x040000DF
    UnityEngine.Transform target;
    // 0x060001F8  slot 65535  RVA 0x04EA028C
    public void .ctor();
    // 0x060001F9  slot 65535  RVA 0x04EA0294
    internal UnityEngine.Vector3 <DOLocalPath>b__0();
    // 0x060001FA  slot 65535  RVA 0x04EA02B0
    internal void <DOLocalPath>b__1(UnityEngine.Vector3 x);
  }

  // token 0x0200005F
  private sealed class <>c__DisplayClass67_0
  {
    // 0x040000E0
    DG.Tweening.Tween target;
    // 0x060001FB  slot 65535  RVA 0x04EA02CC
    public void .ctor();
    // 0x060001FC  slot 65535  RVA 0x04EA02D4
    internal float <DOTimeScale>b__0();
    // 0x060001FD  slot 65535  RVA 0x04EA02F0
    internal void <DOTimeScale>b__1(float x);
  }

  // token 0x02000060
  private sealed class <>c__DisplayClass68_0
  {
    // 0x040000E1
    UnityEngine.Color to;
    // 0x040000E2
    UnityEngine.Light target;
    // 0x060001FE  slot 65535  RVA 0x04EA030C
    public void .ctor();
    // 0x060001FF  slot 65535  RVA 0x04EA0314
    internal UnityEngine.Color <DOBlendableColor>b__0();
    // 0x06000200  slot 65535  RVA 0x04EA0320
    internal void <DOBlendableColor>b__1(UnityEngine.Color x);
  }

  // token 0x02000061
  private sealed class <>c__DisplayClass69_0
  {
    // 0x040000E3
    UnityEngine.Color to;
    // 0x040000E4
    UnityEngine.Material target;
    // 0x06000201  slot 65535  RVA 0x04EA03CC
    public void .ctor();
    // 0x06000202  slot 65535  RVA 0x04EA03D4
    internal UnityEngine.Color <DOBlendableColor>b__0();
    // 0x06000203  slot 65535  RVA 0x04EA03E0
    internal void <DOBlendableColor>b__1(UnityEngine.Color x);
  }

  // token 0x02000062
  private sealed class <>c__DisplayClass70_0
  {
    // 0x040000E5
    UnityEngine.Color to;
    // 0x040000E6
    UnityEngine.Material target;
    // 0x040000E7
    string property;
    // 0x06000204  slot 65535  RVA 0x04EA04CC
    public void .ctor();
    // 0x06000205  slot 65535  RVA 0x04EA04D4
    internal UnityEngine.Color <DOBlendableColor>b__0();
    // 0x06000206  slot 65535  RVA 0x04EA04E0
    internal void <DOBlendableColor>b__1(UnityEngine.Color x);
  }

  // token 0x02000063
  private sealed class <>c__DisplayClass71_0
  {
    // 0x040000E8
    UnityEngine.Color to;
    // 0x040000E9
    UnityEngine.Material target;
    // 0x040000EA
    int propertyID;
    // 0x06000207  slot 65535  RVA 0x04EA0598
    public void .ctor();
    // 0x06000208  slot 65535  RVA 0x04EA05A0
    internal UnityEngine.Color <DOBlendableColor>b__0();
    // 0x06000209  slot 65535  RVA 0x04EA05AC
    internal void <DOBlendableColor>b__1(UnityEngine.Color x);
  }

  // token 0x02000064
  private sealed class <>c__DisplayClass72_0
  {
    // 0x040000EB
    UnityEngine.Vector3 to;
    // 0x040000EC
    UnityEngine.Transform target;
    // 0x0600020A  slot 65535  RVA 0x04EA0664
    public void .ctor();
    // 0x0600020B  slot 65535  RVA 0x04EA066C
    internal UnityEngine.Vector3 <DOBlendableMoveBy>b__0();
    // 0x0600020C  slot 65535  RVA 0x04EA0678
    internal void <DOBlendableMoveBy>b__1(UnityEngine.Vector3 x);
  }

  // token 0x02000065
  private sealed class <>c__DisplayClass73_0
  {
    // 0x040000ED
    UnityEngine.Vector3 to;
    // 0x040000EE
    UnityEngine.Transform target;
    // 0x0600020D  slot 65535  RVA 0x04EA06E8
    public void .ctor();
    // 0x0600020E  slot 65535  RVA 0x04EA06F0
    internal UnityEngine.Vector3 <DOBlendableLocalMoveBy>b__0();
    // 0x0600020F  slot 65535  RVA 0x04EA06FC
    internal void <DOBlendableLocalMoveBy>b__1(UnityEngine.Vector3 x);
  }

  // token 0x02000066
  private sealed class <>c__DisplayClass74_0
  {
    // 0x040000EF
    UnityEngine.Quaternion to;
    // 0x040000F0
    UnityEngine.Transform target;
    // 0x06000210  slot 65535  RVA 0x04EA076C
    public void .ctor();
    // 0x06000211  slot 65535  RVA 0x04EA0774
    internal UnityEngine.Quaternion <DOBlendableRotateBy>b__0();
    // 0x06000212  slot 65535  RVA 0x04EA0780
    internal void <DOBlendableRotateBy>b__1(UnityEngine.Quaternion x);
  }

  // token 0x02000067
  private sealed class <>c__DisplayClass75_0
  {
    // 0x040000F1
    UnityEngine.Quaternion to;
    // 0x040000F2
    UnityEngine.Transform target;
    // 0x06000213  slot 65535  RVA 0x04EA08B4
    public void .ctor();
    // 0x06000214  slot 65535  RVA 0x04EA08BC
    internal UnityEngine.Quaternion <DOBlendableLocalRotateBy>b__0();
    // 0x06000215  slot 65535  RVA 0x04EA08C8
    internal void <DOBlendableLocalRotateBy>b__1(UnityEngine.Quaternion x);
  }

  // token 0x02000068
  private sealed class <>c__DisplayClass76_0
  {
    // 0x040000F3
    UnityEngine.Vector3 to;
    // 0x040000F4
    UnityEngine.Transform target;
    // 0x06000216  slot 65535  RVA 0x04EA09FC
    public void .ctor();
    // 0x06000217  slot 65535  RVA 0x04EA0A04
    internal UnityEngine.Vector3 <DOBlendablePunchRotation>b__0();
    // 0x06000218  slot 65535  RVA 0x04EA0A10
    internal void <DOBlendablePunchRotation>b__1(UnityEngine.Vector3 v);
  }

  // token 0x02000069
  private sealed class <>c__DisplayClass77_0
  {
    // 0x040000F5
    UnityEngine.Vector3 to;
    // 0x040000F6
    UnityEngine.Transform target;
    // 0x06000219  slot 65535  RVA 0x04EA0BAC
    public void .ctor();
    // 0x0600021A  slot 65535  RVA 0x04EA0BB4
    internal UnityEngine.Vector3 <DOBlendableScaleBy>b__0();
    // 0x0600021B  slot 65535  RVA 0x04EA0BC0
    internal void <DOBlendableScaleBy>b__1(UnityEngine.Vector3 x);
  }

namespace DG.Tweening
{
  // token 0x0200001D
  public sealed interface ShortcutExtensions
  {
    // 0x060000C6  slot 65535  RVA 0x03DDFE24
    public static DG.Tweening.Core.TweenerCore<float, float, DG.Tweening.Plugins.Options.FloatOptions> DOAspect(UnityEngine.Camera target, float endValue, float duration);
    // 0x060000C7  slot 65535  RVA 0x03DDFFBC
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Color, UnityEngine.Color, DG.Tweening.Plugins.Options.ColorOptions> DOColor(UnityEngine.Camera target, UnityEngine.Color endValue, float duration);
    // 0x060000C8  slot 65535  RVA 0x03DE017C
    public static DG.Tweening.Core.TweenerCore<float, float, DG.Tweening.Plugins.Options.FloatOptions> DOFarClipPlane(UnityEngine.Camera target, float endValue, float duration);
    // 0x060000C9  slot 65535  RVA 0x03DE0314
    public static DG.Tweening.Core.TweenerCore<float, float, DG.Tweening.Plugins.Options.FloatOptions> DOFieldOfView(UnityEngine.Camera target, float endValue, float duration);
    // 0x060000CA  slot 65535  RVA 0x03DE04AC
    public static DG.Tweening.Core.TweenerCore<float, float, DG.Tweening.Plugins.Options.FloatOptions> DONearClipPlane(UnityEngine.Camera target, float endValue, float duration);
    // 0x060000CB  slot 65535  RVA 0x03DE0644
    public static DG.Tweening.Core.TweenerCore<float, float, DG.Tweening.Plugins.Options.FloatOptions> DOOrthoSize(UnityEngine.Camera target, float endValue, float duration);
    // 0x060000CC  slot 65535  RVA 0x03DE07DC
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Rect, UnityEngine.Rect, DG.Tweening.Plugins.Options.RectOptions> DOPixelRect(UnityEngine.Camera target, UnityEngine.Rect endValue, float duration);
    // 0x060000CD  slot 65535  RVA 0x03DE099C
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Rect, UnityEngine.Rect, DG.Tweening.Plugins.Options.RectOptions> DORect(UnityEngine.Camera target, UnityEngine.Rect endValue, float duration);
    // 0x060000CE  slot 65535  RVA 0x03DE0B5C
    public static DG.Tweening.Tweener DOShakePosition(UnityEngine.Camera target, float duration, float strength, int vibrato, float randomness, bool fadeOut);
    // 0x060000CF  slot 65535  RVA 0x03DE0DD0
    public static DG.Tweening.Tweener DOShakePosition(UnityEngine.Camera target, float duration, UnityEngine.Vector3 strength, int vibrato, float randomness, bool fadeOut);
    // 0x060000D0  slot 65535  RVA 0x03DE1058
    public static DG.Tweening.Tweener DOShakeRotation(UnityEngine.Camera target, float duration, float strength, int vibrato, float randomness, bool fadeOut);
    // 0x060000D1  slot 65535  RVA 0x03DE12CC
    public static DG.Tweening.Tweener DOShakeRotation(UnityEngine.Camera target, float duration, UnityEngine.Vector3 strength, int vibrato, float randomness, bool fadeOut);
    // 0x060000D2  slot 65535  RVA 0x03DE1554
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Color, UnityEngine.Color, DG.Tweening.Plugins.Options.ColorOptions> DOColor(UnityEngine.Light target, UnityEngine.Color endValue, float duration);
    // 0x060000D3  slot 65535  RVA 0x03DE1714
    public static DG.Tweening.Core.TweenerCore<float, float, DG.Tweening.Plugins.Options.FloatOptions> DOIntensity(UnityEngine.Light target, float endValue, float duration);
    // 0x060000D4  slot 65535  RVA 0x03DE18AC
    public static DG.Tweening.Core.TweenerCore<float, float, DG.Tweening.Plugins.Options.FloatOptions> DOShadowStrength(UnityEngine.Light target, float endValue, float duration);
    // 0x060000D5  slot 65535  RVA 0x03DE1A44
    public static DG.Tweening.Tweener DOColor(UnityEngine.LineRenderer target, DG.Tweening.Color2 startValue, DG.Tweening.Color2 endValue, float duration);
    // 0x060000D6  slot 65535  RVA 0x03DE1C00
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Color, UnityEngine.Color, DG.Tweening.Plugins.Options.ColorOptions> DOColor(UnityEngine.Material target, UnityEngine.Color endValue, float duration);
    // 0x060000D7  slot 65535  RVA 0x03DE1DC0
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Color, UnityEngine.Color, DG.Tweening.Plugins.Options.ColorOptions> DOColor(UnityEngine.Material target, UnityEngine.Color endValue, string property, float duration);
    // 0x060000D8  slot 65535  RVA 0x03DE1FEC
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Color, UnityEngine.Color, DG.Tweening.Plugins.Options.ColorOptions> DOColor(UnityEngine.Material target, UnityEngine.Color endValue, int propertyID, float duration);
    // 0x060000D9  slot 65535  RVA 0x03DE221C
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Color, UnityEngine.Color, DG.Tweening.Plugins.Options.ColorOptions> DOFade(UnityEngine.Material target, float endValue, float duration);
    // 0x060000DA  slot 65535  RVA 0x03DE23B4
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Color, UnityEngine.Color, DG.Tweening.Plugins.Options.ColorOptions> DOFade(UnityEngine.Material target, float endValue, string property, float duration);
    // 0x060000DB  slot 65535  RVA 0x03DE25B8
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Color, UnityEngine.Color, DG.Tweening.Plugins.Options.ColorOptions> DOFade(UnityEngine.Material target, float endValue, int propertyID, float duration);
    // 0x060000DC  slot 65535  RVA 0x03DE27C0
    public static DG.Tweening.Core.TweenerCore<float, float, DG.Tweening.Plugins.Options.FloatOptions> DOFloat(UnityEngine.Material target, float endValue, string property, float duration);
    // 0x060000DD  slot 65535  RVA 0x03DE29C4
    public static DG.Tweening.Core.TweenerCore<float, float, DG.Tweening.Plugins.Options.FloatOptions> DOFloat(UnityEngine.Material target, float endValue, int propertyID, float duration);
    // 0x060000DE  slot 65535  RVA 0x03DE2BCC
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Vector2, UnityEngine.Vector2, DG.Tweening.Plugins.Options.VectorOptions> DOOffset(UnityEngine.Material target, UnityEngine.Vector2 endValue, float duration);
    // 0x060000DF  slot 65535  RVA 0x03DE2D74
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Vector2, UnityEngine.Vector2, DG.Tweening.Plugins.Options.VectorOptions> DOOffset(UnityEngine.Material target, UnityEngine.Vector2 endValue, string property, float duration);
    // 0x060000E0  slot 65535  RVA 0x03DE2F88
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Vector2, UnityEngine.Vector2, DG.Tweening.Plugins.Options.VectorOptions> DOTiling(UnityEngine.Material target, UnityEngine.Vector2 endValue, float duration);
    // 0x060000E1  slot 65535  RVA 0x03DE3130
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Vector2, UnityEngine.Vector2, DG.Tweening.Plugins.Options.VectorOptions> DOTiling(UnityEngine.Material target, UnityEngine.Vector2 endValue, string property, float duration);
    // 0x060000E2  slot 65535  RVA 0x03DE3344
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Vector4, UnityEngine.Vector4, DG.Tweening.Plugins.Options.VectorOptions> DOVector(UnityEngine.Material target, UnityEngine.Vector4 endValue, string property, float duration);
    // 0x060000E3  slot 65535  RVA 0x03DE3570
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Vector4, UnityEngine.Vector4, DG.Tweening.Plugins.Options.VectorOptions> DOVector(UnityEngine.Material target, UnityEngine.Vector4 endValue, int propertyID, float duration);
    // 0x060000E4  slot 65535  RVA 0x03DE37A0
    public static DG.Tweening.Tweener DOResize(UnityEngine.TrailRenderer target, float toStartWidth, float toEndWidth, float duration);
    // 0x060000E5  slot 65535  RVA 0x03DE393C
    public static DG.Tweening.Core.TweenerCore<float, float, DG.Tweening.Plugins.Options.FloatOptions> DOTime(UnityEngine.TrailRenderer target, float endValue, float duration);
    // 0x060000E6  slot 65535  RVA 0x03DE3AD4
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3, DG.Tweening.Plugins.Options.VectorOptions> DOMove(UnityEngine.Transform target, UnityEngine.Vector3 endValue, float duration, bool snapping);
    // 0x060000E7  slot 65535  RVA 0x03DE3CB8
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3, DG.Tweening.Plugins.Options.VectorOptions> DOMoveX(UnityEngine.Transform target, float endValue, float duration, bool snapping);
    // 0x060000E8  slot 65535  RVA 0x03DE3E98
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3, DG.Tweening.Plugins.Options.VectorOptions> DOMoveY(UnityEngine.Transform target, float endValue, float duration, bool snapping);
    // 0x060000E9  slot 65535  RVA 0x03DE405C
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3, DG.Tweening.Plugins.Options.VectorOptions> DOMoveZ(UnityEngine.Transform target, float endValue, float duration, bool snapping);
    // 0x060000EA  slot 65535  RVA 0x03DE4220
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3, DG.Tweening.Plugins.Options.VectorOptions> DOLocalMove(UnityEngine.Transform target, UnityEngine.Vector3 endValue, float duration, bool snapping);
    // 0x060000EB  slot 65535  RVA 0x03DE43EC
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3, DG.Tweening.Plugins.Options.VectorOptions> DOLocalMoveX(UnityEngine.Transform target, float endValue, float duration, bool snapping);
    // 0x060000EC  slot 65535  RVA 0x03DE45B0
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3, DG.Tweening.Plugins.Options.VectorOptions> DOLocalMoveY(UnityEngine.Transform target, float endValue, float duration, bool snapping);
    // 0x060000ED  slot 65535  RVA 0x03DE4774
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3, DG.Tweening.Plugins.Options.VectorOptions> DOLocalMoveZ(UnityEngine.Transform target, float endValue, float duration, bool snapping);
    // 0x060000EE  slot 65535  RVA 0x03DE4938
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Quaternion, UnityEngine.Vector3, DG.Tweening.Plugins.Options.QuaternionOptions> DORotate(UnityEngine.Transform target, UnityEngine.Vector3 endValue, float duration, DG.Tweening.RotateMode mode);
    // 0x060000EF  slot 65535  RVA 0x03DE4AF4
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Quaternion, UnityEngine.Quaternion, DG.Tweening.Plugins.Options.NoOptions> DORotateQuaternion(UnityEngine.Transform target, UnityEngine.Quaternion endValue, float duration);
    // 0x060000F0  slot 65535  RVA 0x03DE4CDC
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Quaternion, UnityEngine.Vector3, DG.Tweening.Plugins.Options.QuaternionOptions> DOLocalRotate(UnityEngine.Transform target, UnityEngine.Vector3 endValue, float duration, DG.Tweening.RotateMode mode);
    // 0x060000F1  slot 65535  RVA 0x03DE4E98
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Quaternion, UnityEngine.Quaternion, DG.Tweening.Plugins.Options.NoOptions> DOLocalRotateQuaternion(UnityEngine.Transform target, UnityEngine.Quaternion endValue, float duration);
    // 0x060000F2  slot 65535  RVA 0x03DE5080
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3, DG.Tweening.Plugins.Options.VectorOptions> DOScale(UnityEngine.Transform target, UnityEngine.Vector3 endValue, float duration);
    // 0x060000F3  slot 65535  RVA 0x03DE5230
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3, DG.Tweening.Plugins.Options.VectorOptions> DOScale(UnityEngine.Transform target, float endValue, float duration);
    // 0x060000F4  slot 65535  RVA 0x03DE53D0
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3, DG.Tweening.Plugins.Options.VectorOptions> DOScaleX(UnityEngine.Transform target, float endValue, float duration);
    // 0x060000F5  slot 65535  RVA 0x03DE558C
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3, DG.Tweening.Plugins.Options.VectorOptions> DOScaleY(UnityEngine.Transform target, float endValue, float duration);
    // 0x060000F6  slot 65535  RVA 0x03DE5748
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3, DG.Tweening.Plugins.Options.VectorOptions> DOScaleZ(UnityEngine.Transform target, float endValue, float duration);
    // 0x060000F7  slot 65535  RVA 0x03DE5904
    public static DG.Tweening.Tweener DOLookAt(UnityEngine.Transform target, UnityEngine.Vector3 towards, float duration, DG.Tweening.AxisConstraint axisConstraint, System.Nullable<UnityEngine.Vector3> up);
    // 0x060000F8  slot 65535  RVA 0x03DE5B70
    public static DG.Tweening.Tweener DODynamicLookAt(UnityEngine.Transform target, UnityEngine.Vector3 towards, float duration, DG.Tweening.AxisConstraint axisConstraint, System.Nullable<UnityEngine.Vector3> up);
    // 0x060000F9  slot 65535  RVA 0x03DE590C
    private static DG.Tweening.Tweener LookAt(UnityEngine.Transform target, UnityEngine.Vector3 towards, float duration, DG.Tweening.AxisConstraint axisConstraint, System.Nullable<UnityEngine.Vector3> up, bool dynamic);
    // 0x060000FA  slot 65535  RVA 0x03DE5B78
    public static DG.Tweening.Tweener DOPunchPosition(UnityEngine.Transform target, UnityEngine.Vector3 punch, float duration, int vibrato, float elasticity, bool snapping);
    // 0x060000FB  slot 65535  RVA 0x03DE5E08
    public static DG.Tweening.Tweener DOPunchScale(UnityEngine.Transform target, UnityEngine.Vector3 punch, float duration, int vibrato, float elasticity);
    // 0x060000FC  slot 65535  RVA 0x03DE6060
    public static DG.Tweening.Tweener DOPunchRotation(UnityEngine.Transform target, UnityEngine.Vector3 punch, float duration, int vibrato, float elasticity);
    // 0x060000FD  slot 65535  RVA 0x03DE62B8
    public static DG.Tweening.Tweener DOShakePosition(UnityEngine.Transform target, float duration, float strength, int vibrato, float randomness, bool snapping, bool fadeOut);
    // 0x060000FE  slot 65535  RVA 0x03DE6544
    public static DG.Tweening.Tweener DOShakePosition(UnityEngine.Transform target, float duration, UnityEngine.Vector3 strength, int vibrato, float randomness, bool snapping, bool fadeOut);
    // 0x060000FF  slot 65535  RVA 0x03DE67E4
    public static DG.Tweening.Tweener DOShakeRotation(UnityEngine.Transform target, float duration, float strength, int vibrato, float randomness, bool fadeOut);
    // 0x06000100  slot 65535  RVA 0x03DE6A58
    public static DG.Tweening.Tweener DOShakeRotation(UnityEngine.Transform target, float duration, UnityEngine.Vector3 strength, int vibrato, float randomness, bool fadeOut);
    // 0x06000101  slot 65535  RVA 0x03DE6CE0
    public static DG.Tweening.Tweener DOShakeScale(UnityEngine.Transform target, float duration, float strength, int vibrato, float randomness, bool fadeOut);
    // 0x06000102  slot 65535  RVA 0x03DE6FD4
    public static DG.Tweening.Tweener DOShakeScale(UnityEngine.Transform target, float duration, UnityEngine.Vector3 strength, int vibrato, float randomness, bool fadeOut);
    // 0x06000103  slot 65535  RVA 0x03DE725C
    public static DG.Tweening.Sequence DOJump(UnityEngine.Transform target, UnityEngine.Vector3 endValue, float jumpPower, int numJumps, float duration, bool snapping);
    // 0x06000104  slot 65535  RVA 0x03DE7854
    public static DG.Tweening.Sequence DOLocalJump(UnityEngine.Transform target, UnityEngine.Vector3 endValue, float jumpPower, int numJumps, float duration, bool snapping);
    // 0x06000105  slot 65535  RVA 0x03DE7D5C
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions> DOPath(UnityEngine.Transform target, UnityEngine.Vector3[] path, float duration, DG.Tweening.PathType pathType, DG.Tweening.PathMode pathMode, int resolution, System.Nullable<UnityEngine.Color> gizmoColor);
    // 0x06000106  slot 65535  RVA 0x03DE7F9C
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions> DOLocalPath(UnityEngine.Transform target, UnityEngine.Vector3[] path, float duration, DG.Tweening.PathType pathType, DG.Tweening.PathMode pathMode, int resolution, System.Nullable<UnityEngine.Color> gizmoColor);
    // 0x06000107  slot 65535  RVA 0x03DE81E4
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions> DOPath(UnityEngine.Transform target, DG.Tweening.Plugins.Core.PathCore.Path path, float duration, DG.Tweening.PathMode pathMode);
    // 0x06000108  slot 65535  RVA 0x03DE83B0
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions> DOLocalPath(UnityEngine.Transform target, DG.Tweening.Plugins.Core.PathCore.Path path, float duration, DG.Tweening.PathMode pathMode);
    // 0x06000109  slot 65535  RVA 0x03DE8584
    public static DG.Tweening.Core.TweenerCore<float, float, DG.Tweening.Plugins.Options.FloatOptions> DOTimeScale(DG.Tweening.Tween target, float endValue, float duration);
    // 0x0600010A  slot 65535  RVA 0x03DE871C
    public static DG.Tweening.Tweener DOBlendableColor(UnityEngine.Light target, UnityEngine.Color endValue, float duration);
    // 0x0600010B  slot 65535  RVA 0x03DE8968
    public static DG.Tweening.Tweener DOBlendableColor(UnityEngine.Material target, UnityEngine.Color endValue, float duration);
    // 0x0600010C  slot 65535  RVA 0x03DE8BB4
    public static DG.Tweening.Tweener DOBlendableColor(UnityEngine.Material target, UnityEngine.Color endValue, string property, float duration);
    // 0x0600010D  slot 65535  RVA 0x03DE8E70
    public static DG.Tweening.Tweener DOBlendableColor(UnityEngine.Material target, UnityEngine.Color endValue, int propertyID, float duration);
    // 0x0600010E  slot 65535  RVA 0x03DE9130
    public static DG.Tweening.Tweener DOBlendableMoveBy(UnityEngine.Transform target, UnityEngine.Vector3 byValue, float duration, bool snapping);
    // 0x0600010F  slot 65535  RVA 0x03DE9318
    public static DG.Tweening.Tweener DOBlendableLocalMoveBy(UnityEngine.Transform target, UnityEngine.Vector3 byValue, float duration, bool snapping);
    // 0x06000110  slot 65535  RVA 0x03DE9500
    public static DG.Tweening.Tweener DOBlendableRotateBy(UnityEngine.Transform target, UnityEngine.Vector3 byValue, float duration, DG.Tweening.RotateMode mode);
    // 0x06000111  slot 65535  RVA 0x03DE96E0
    public static DG.Tweening.Tweener DOBlendableLocalRotateBy(UnityEngine.Transform target, UnityEngine.Vector3 byValue, float duration, DG.Tweening.RotateMode mode);
    // 0x06000112  slot 65535  RVA 0x03DE98C0
    public static DG.Tweening.Tweener DOBlendablePunchRotation(UnityEngine.Transform target, UnityEngine.Vector3 punch, float duration, int vibrato, float elasticity);
    // 0x06000113  slot 65535  RVA 0x03DE9B44
    public static DG.Tweening.Tweener DOBlendableScaleBy(UnityEngine.Transform target, UnityEngine.Vector3 byValue, float duration);
    // 0x06000114  slot 65535  RVA 0x03DE9D14
    public static int DOComplete(UnityEngine.Component target, bool withCallbacks);
    // 0x06000115  slot 65535  RVA 0x03DE9D88
    public static int DOComplete(UnityEngine.Material target, bool withCallbacks);
    // 0x06000116  slot 65535  RVA 0x03DE9DFC
    public static int DOKill(UnityEngine.Component target, bool complete);
    // 0x06000117  slot 65535  RVA 0x03DE9E70
    public static int DOKill(UnityEngine.Material target, bool complete);
    // 0x06000118  slot 65535  RVA 0x03DE9EE4
    public static int DOFlip(UnityEngine.Component target);
    // 0x06000119  slot 65535  RVA 0x03DE9F48
    public static int DOFlip(UnityEngine.Material target);
    // 0x0600011A  slot 65535  RVA 0x03DE9FAC
    public static int DOGoto(UnityEngine.Component target, float to, bool andPlay);
    // 0x0600011B  slot 65535  RVA 0x03DEA030
    public static int DOGoto(UnityEngine.Material target, float to, bool andPlay);
    // 0x0600011C  slot 65535  RVA 0x03DEA0B4
    public static int DOPause(UnityEngine.Component target);
    // 0x0600011D  slot 65535  RVA 0x03DEA118
    public static int DOPause(UnityEngine.Material target);
    // 0x0600011E  slot 65535  RVA 0x03DEA17C
    public static int DOPlay(UnityEngine.Component target);
    // 0x0600011F  slot 65535  RVA 0x03DEA1E0
    public static int DOPlay(UnityEngine.Material target);
    // 0x06000120  slot 65535  RVA 0x03DEA244
    public static int DOPlayBackwards(UnityEngine.Component target);
    // 0x06000121  slot 65535  RVA 0x03DEA2A8
    public static int DOPlayBackwards(UnityEngine.Material target);
    // 0x06000122  slot 65535  RVA 0x03DEA30C
    public static int DOPlayForward(UnityEngine.Component target);
    // 0x06000123  slot 65535  RVA 0x03DEA370
    public static int DOPlayForward(UnityEngine.Material target);
    // 0x06000124  slot 65535  RVA 0x03DEA3D4
    public static int DORestart(UnityEngine.Component target, bool includeDelay);
    // 0x06000125  slot 65535  RVA 0x03DEA44C
    public static int DORestart(UnityEngine.Material target, bool includeDelay);
    // 0x06000126  slot 65535  RVA 0x03DEA4C4
    public static int DORewind(UnityEngine.Component target, bool includeDelay);
    // 0x06000127  slot 65535  RVA 0x03DEA538
    public static int DORewind(UnityEngine.Material target, bool includeDelay);
    // 0x06000128  slot 65535  RVA 0x03DEA5AC
    public static int DOSmoothRewind(UnityEngine.Component target);
    // 0x06000129  slot 65535  RVA 0x03DEA610
    public static int DOSmoothRewind(UnityEngine.Material target);
    // 0x0600012A  slot 65535  RVA 0x03DEA674
    public static int DOTogglePause(UnityEngine.Component target);
    // 0x0600012B  slot 65535  RVA 0x03DEA6D8
    public static int DOTogglePause(UnityEngine.Material target);
  }
}

namespace DG.Tweening
{
  // token 0x0200006A
  public class TweenParams
  {
    // 0x040000F7
    DG.Tweening.TweenParams Params;
    // 0x040000F8
    object id;
    // 0x040000F9
    object target;
    // 0x040000FA
    DG.Tweening.UpdateType updateType;
    // 0x040000FB
    bool isIndependentUpdate;
    // 0x040000FC
    DG.Tweening.TweenCallback onStart;
    // 0x040000FD
    DG.Tweening.TweenCallback onPlay;
    // 0x040000FE
    DG.Tweening.TweenCallback onRewind;
    // 0x040000FF
    DG.Tweening.TweenCallback onUpdate;
    // 0x04000100
    DG.Tweening.TweenCallback onStepComplete;
    // 0x04000101
    DG.Tweening.TweenCallback onComplete;
    // 0x04000102
    DG.Tweening.TweenCallback onKill;
    // 0x04000103
    DG.Tweening.TweenCallback<int> onWaypointChange;
    // 0x04000104
    bool isRecyclable;
    // 0x04000105
    bool isSpeedBased;
    // 0x04000106
    bool autoKill;
    // 0x04000107
    int loops;
    // 0x04000108
    DG.Tweening.LoopType loopType;
    // 0x04000109
    float delay;
    // 0x0400010A
    bool isRelative;
    // 0x0400010B
    DG.Tweening.Ease easeType;
    // 0x0400010C
    DG.Tweening.EaseFunction customEase;
    // 0x0400010D
    float easeOvershootOrAmplitude;
    // 0x0400010E
    float easePeriod;
    // 0x0600021C  slot 65535  RVA 0x03DF38FC
    public void .ctor();
    // 0x0600021D  slot 65535  RVA 0x03DF3924
    public DG.Tweening.TweenParams Clear();
    // 0x0600021E  slot 65535  RVA 0x03DF3A08
    public DG.Tweening.TweenParams SetAutoKill(bool autoKillOnCompletion);
    // 0x0600021F  slot 65535  RVA 0x03DF3A14
    public DG.Tweening.TweenParams SetId(object id);
    // 0x06000220  slot 65535  RVA 0x03DF3A1C
    public DG.Tweening.TweenParams SetTarget(object target);
    // 0x06000221  slot 65535  RVA 0x03DF3A24
    public DG.Tweening.TweenParams SetLoops(int loops, System.Nullable<DG.Tweening.LoopType> loopType);
    // 0x06000222  slot 65535  RVA 0x03DF3AC0
    public DG.Tweening.TweenParams SetEase(DG.Tweening.Ease ease, System.Nullable<float> overshootOrAmplitude, System.Nullable<float> period);
    // 0x06000223  slot 65535  RVA 0x03DF3BDC
    public DG.Tweening.TweenParams SetEase(UnityEngine.AnimationCurve animCurve);
    // 0x06000224  slot 65535  RVA 0x03DF3C98
    public DG.Tweening.TweenParams SetEase(DG.Tweening.EaseFunction customEase);
    // 0x06000225  slot 65535  RVA 0x03DF3CA8
    public DG.Tweening.TweenParams SetRecyclable(bool recyclable);
    // 0x06000226  slot 65535  RVA 0x03DF3CB4
    public DG.Tweening.TweenParams SetUpdate(bool isIndependentUpdate);
    // 0x06000227  slot 65535  RVA 0x03DF3D38
    public DG.Tweening.TweenParams SetUpdate(DG.Tweening.UpdateType updateType, bool isIndependentUpdate);
    // 0x06000228  slot 65535  RVA 0x03DF3D48
    public DG.Tweening.TweenParams OnStart(DG.Tweening.TweenCallback action);
    // 0x06000229  slot 65535  RVA 0x03DF3D50
    public DG.Tweening.TweenParams OnPlay(DG.Tweening.TweenCallback action);
    // 0x0600022A  slot 65535  RVA 0x03DF3D58
    public DG.Tweening.TweenParams OnRewind(DG.Tweening.TweenCallback action);
    // 0x0600022B  slot 65535  RVA 0x03DF3D60
    public DG.Tweening.TweenParams OnUpdate(DG.Tweening.TweenCallback action);
    // 0x0600022C  slot 65535  RVA 0x03DF3D68
    public DG.Tweening.TweenParams OnStepComplete(DG.Tweening.TweenCallback action);
    // 0x0600022D  slot 65535  RVA 0x03DF3D70
    public DG.Tweening.TweenParams OnComplete(DG.Tweening.TweenCallback action);
    // 0x0600022E  slot 65535  RVA 0x03DF3D78
    public DG.Tweening.TweenParams OnKill(DG.Tweening.TweenCallback action);
    // 0x0600022F  slot 65535  RVA 0x03DF3D80
    public DG.Tweening.TweenParams OnWaypointChange(DG.Tweening.TweenCallback<int> action);
    // 0x06000230  slot 65535  RVA 0x03DF3D88
    public DG.Tweening.TweenParams SetDelay(float delay);
    // 0x06000231  slot 65535  RVA 0x03DF3D90
    public DG.Tweening.TweenParams SetRelative(bool isRelative);
    // 0x06000232  slot 65535  RVA 0x03DF3D9C
    public DG.Tweening.TweenParams SetSpeedBased(bool isSpeedBased);
    // 0x06000233  slot 65535  RVA 0x03DF3DA8
    private static void .cctor();
  }
}

namespace DG.Tweening
{
  // token 0x0200006B
  public sealed interface TweenSettingsExtensions
  {
    // 0x06000234  slot 65535  no body
    public static T SetAutoKill(T t);
    // 0x06000235  slot 65535  no body
    public static T SetAutoKill(T t, bool autoKillOnCompletion);
    // 0x06000236  slot 65535  no body
    public static T SetId(T t, object objectId);
    // 0x06000237  slot 65535  no body
    public static T SetId(T t, string stringId);
    // 0x06000238  slot 65535  no body
    public static T SetId(T t, int intId);
    // 0x06000239  slot 65535  no body
    public static T SetLink(T t, UnityEngine.GameObject gameObject);
    // 0x0600023A  slot 65535  no body
    public static T SetLink(T t, UnityEngine.GameObject gameObject, DG.Tweening.LinkBehaviour behaviour);
    // 0x0600023B  slot 65535  no body
    public static T SetTarget(T t, object target);
    // 0x0600023C  slot 65535  no body
    public static T SetLoops(T t, int loops);
    // 0x0600023D  slot 65535  no body
    public static T SetLoops(T t, int loops, DG.Tweening.LoopType loopType);
    // 0x0600023E  slot 65535  no body
    public static T SetEase(T t, DG.Tweening.Ease ease);
    // 0x0600023F  slot 65535  no body
    public static T SetEase(T t, DG.Tweening.Ease ease, float overshoot);
    // 0x06000240  slot 65535  no body
    public static T SetEase(T t, DG.Tweening.Ease ease, float amplitude, float period);
    // 0x06000241  slot 65535  no body
    public static T SetEase(T t, UnityEngine.AnimationCurve animCurve);
    // 0x06000242  slot 65535  no body
    public static T SetEase(T t, DG.Tweening.EaseFunction customEase);
    // 0x06000243  slot 65535  no body
    public static T SetRecyclable(T t);
    // 0x06000244  slot 65535  no body
    public static T SetRecyclable(T t, bool recyclable);
    // 0x06000245  slot 65535  no body
    public static T SetUpdate(T t, bool isIndependentUpdate);
    // 0x06000246  slot 65535  no body
    public static T SetUpdate(T t, DG.Tweening.UpdateType updateType);
    // 0x06000247  slot 65535  no body
    public static T SetUpdate(T t, DG.Tweening.UpdateType updateType, bool isIndependentUpdate);
    // 0x06000248  slot 65535  no body
    public static T SetInverted(T t);
    // 0x06000249  slot 65535  no body
    public static T SetInverted(T t, bool inverted);
    // 0x0600024A  slot 65535  no body
    public static T OnStart(T t, DG.Tweening.TweenCallback action);
    // 0x0600024B  slot 65535  no body
    public static T OnPlay(T t, DG.Tweening.TweenCallback action);
    // 0x0600024C  slot 65535  no body
    public static T OnPause(T t, DG.Tweening.TweenCallback action);
    // 0x0600024D  slot 65535  no body
    public static T OnRewind(T t, DG.Tweening.TweenCallback action);
    // 0x0600024E  slot 65535  no body
    public static T OnUpdate(T t, DG.Tweening.TweenCallback action);
    // 0x0600024F  slot 65535  no body
    public static T OnStepComplete(T t, DG.Tweening.TweenCallback action);
    // 0x06000250  slot 65535  no body
    public static T OnComplete(T t, DG.Tweening.TweenCallback action);
    // 0x06000251  slot 65535  no body
    public static T OnKill(T t, DG.Tweening.TweenCallback action);
    // 0x06000252  slot 65535  no body
    public static T OnWaypointChange(T t, DG.Tweening.TweenCallback<int> action);
    // 0x06000253  slot 65535  no body
    public static T SetAs(T t, DG.Tweening.Tween asTween);
    // 0x06000254  slot 65535  no body
    public static T SetAs(T t, DG.Tweening.TweenParams tweenParams);
    // 0x06000255  slot 65535  RVA 0x03DE77C4
    public static DG.Tweening.Sequence Append(DG.Tweening.Sequence s, DG.Tweening.Tween t);
    // 0x06000256  slot 65535  RVA 0x03DF3EA0
    public static DG.Tweening.Sequence Prepend(DG.Tweening.Sequence s, DG.Tweening.Tween t);
    // 0x06000257  slot 65535  RVA 0x03DE780C
    public static DG.Tweening.Sequence Join(DG.Tweening.Sequence s, DG.Tweening.Tween t);
    // 0x06000258  slot 65535  RVA 0x03DF3EDC
    public static DG.Tweening.Sequence Insert(DG.Tweening.Sequence s, float atPosition, DG.Tweening.Tween t);
    // 0x06000259  slot 65535  RVA 0x03DF3F28
    public static DG.Tweening.Sequence AppendInterval(DG.Tweening.Sequence s, float interval);
    // 0x0600025A  slot 65535  RVA 0x03DF3F7C
    public static DG.Tweening.Sequence PrependInterval(DG.Tweening.Sequence s, float interval);
    // 0x0600025B  slot 65535  RVA 0x03DF3FC4
    public static DG.Tweening.Sequence AppendCallback(DG.Tweening.Sequence s, DG.Tweening.TweenCallback callback);
    // 0x0600025C  slot 65535  RVA 0x03DF4014
    public static DG.Tweening.Sequence PrependCallback(DG.Tweening.Sequence s, DG.Tweening.TweenCallback callback);
    // 0x0600025D  slot 65535  RVA 0x03DF405C
    public static DG.Tweening.Sequence InsertCallback(DG.Tweening.Sequence s, float atPosition, DG.Tweening.TweenCallback callback);
    // 0x0600025E  slot 65535  RVA 0x03DF3E10
    private static bool ValidateAddToSequence(DG.Tweening.Sequence s, DG.Tweening.Tween t, bool ignoreTween);
    // 0x0600025F  slot 65535  no body
    public static T From(T t);
    // 0x06000260  slot 65535  no body
    public static T From(T t, bool isRelative);
    // 0x06000261  slot 65535  no body
    public static T From(T t, bool setImmediately, bool isRelative);
    // 0x06000262  slot 65535  no body
    public static DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> From(DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> t, T2 fromValue, bool setImmediately, bool isRelative);
    // 0x06000263  slot 65535  RVA 0x03DF40B0
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Color, UnityEngine.Color, DG.Tweening.Plugins.Options.ColorOptions> From(DG.Tweening.Core.TweenerCore<UnityEngine.Color, UnityEngine.Color, DG.Tweening.Plugins.Options.ColorOptions> t, float fromAlphaValue, bool setImmediately, bool isRelative);
    // 0x06000264  slot 65535  RVA 0x03DF417C
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3, DG.Tweening.Plugins.Options.VectorOptions> From(DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3, DG.Tweening.Plugins.Options.VectorOptions> t, float fromValue, bool setImmediately, bool isRelative);
    // 0x06000265  slot 65535  RVA 0x03DF4224
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Vector2, UnityEngine.Vector2, DG.Tweening.Plugins.CircleOptions> From(DG.Tweening.Core.TweenerCore<UnityEngine.Vector2, UnityEngine.Vector2, DG.Tweening.Plugins.CircleOptions> t, float fromValueDegrees, bool setImmediately, bool isRelative);
    // 0x06000266  slot 65535  no body
    public static T SetDelay(T t, float delay);
    // 0x06000267  slot 65535  no body
    public static T SetDelay(T t, float delay, bool asPrependedIntervalIfSequence);
    // 0x06000268  slot 65535  no body
    public static T SetRelative(T t);
    // 0x06000269  slot 65535  no body
    public static T SetRelative(T t, bool isRelative);
    // 0x0600026A  slot 65535  no body
    public static T SetSpeedBased(T t);
    // 0x0600026B  slot 65535  no body
    public static T SetSpeedBased(T t, bool isSpeedBased);
    // 0x0600026C  slot 65535  RVA 0x03DF42C8
    public static DG.Tweening.Tweener SetOptions(DG.Tweening.Core.TweenerCore<float, float, DG.Tweening.Plugins.Options.FloatOptions> t, bool snapping);
    // 0x0600026D  slot 65535  RVA 0x03DF42E0
    public static DG.Tweening.Tweener SetOptions(DG.Tweening.Core.TweenerCore<UnityEngine.Vector2, UnityEngine.Vector2, DG.Tweening.Plugins.Options.VectorOptions> t, bool snapping);
    // 0x0600026E  slot 65535  RVA 0x03DF42F8
    public static DG.Tweening.Tweener SetOptions(DG.Tweening.Core.TweenerCore<UnityEngine.Vector2, UnityEngine.Vector2, DG.Tweening.Plugins.Options.VectorOptions> t, DG.Tweening.AxisConstraint axisConstraint, bool snapping);
    // 0x0600026F  slot 65535  RVA 0x03DE3CA0
    public static DG.Tweening.Tweener SetOptions(DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3, DG.Tweening.Plugins.Options.VectorOptions> t, bool snapping);
    // 0x06000270  slot 65535  RVA 0x03DE3E7C
    public static DG.Tweening.Tweener SetOptions(DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3, DG.Tweening.Plugins.Options.VectorOptions> t, DG.Tweening.AxisConstraint axisConstraint, bool snapping);
    // 0x06000271  slot 65535  RVA 0x03DF4314
    public static DG.Tweening.Tweener SetOptions(DG.Tweening.Core.TweenerCore<UnityEngine.Vector4, UnityEngine.Vector4, DG.Tweening.Plugins.Options.VectorOptions> t, bool snapping);
    // 0x06000272  slot 65535  RVA 0x03DF432C
    public static DG.Tweening.Tweener SetOptions(DG.Tweening.Core.TweenerCore<UnityEngine.Vector4, UnityEngine.Vector4, DG.Tweening.Plugins.Options.VectorOptions> t, DG.Tweening.AxisConstraint axisConstraint, bool snapping);
    // 0x06000273  slot 65535  RVA 0x03DF4348
    public static DG.Tweening.Tweener SetOptions(DG.Tweening.Core.TweenerCore<UnityEngine.Quaternion, UnityEngine.Vector3, DG.Tweening.Plugins.Options.QuaternionOptions> t, bool useShortest360Route);
    // 0x06000274  slot 65535  RVA 0x03DF4364
    public static DG.Tweening.Tweener SetOptions(DG.Tweening.Core.TweenerCore<UnityEngine.Color, UnityEngine.Color, DG.Tweening.Plugins.Options.ColorOptions> t, bool alphaOnly);
    // 0x06000275  slot 65535  RVA 0x03DF437C
    public static DG.Tweening.Tweener SetOptions(DG.Tweening.Core.TweenerCore<UnityEngine.Rect, UnityEngine.Rect, DG.Tweening.Plugins.Options.RectOptions> t, bool snapping);
    // 0x06000276  slot 65535  RVA 0x03DF4394
    public static DG.Tweening.Tweener SetOptions(DG.Tweening.Core.TweenerCore<string, string, DG.Tweening.Plugins.Options.StringOptions> t, bool richTextEnabled, DG.Tweening.ScrambleMode scrambleMode, string scrambleChars);
    // 0x06000277  slot 65535  RVA 0x03DE5DF0
    public static DG.Tweening.Tweener SetOptions(DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3[], DG.Tweening.Plugins.Options.Vector3ArrayOptions> t, bool snapping);
    // 0x06000278  slot 65535  RVA 0x03DF4480
    public static DG.Tweening.Tweener SetOptions(DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3[], DG.Tweening.Plugins.Options.Vector3ArrayOptions> t, DG.Tweening.AxisConstraint axisConstraint, bool snapping);
    // 0x06000279  slot 65535  RVA 0x03DF449C
    public static DG.Tweening.Tweener SetOptions(DG.Tweening.Core.TweenerCore<UnityEngine.Vector2, UnityEngine.Vector2, DG.Tweening.Plugins.CircleOptions> t, float endValueDegrees, bool relativeCenter, bool snapping);
    // 0x0600027A  slot 65535  RVA 0x03DF44C0
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions> SetOptions(DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions> t, DG.Tweening.AxisConstraint lockPosition, DG.Tweening.AxisConstraint lockRotation);
    // 0x0600027B  slot 65535  RVA 0x03DF44DC
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions> SetOptions(DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions> t, bool closePath, DG.Tweening.AxisConstraint lockPosition, DG.Tweening.AxisConstraint lockRotation);
    // 0x0600027C  slot 65535  RVA 0x03DF44FC
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions> SetLookAt(DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions> t, UnityEngine.Vector3 lookAtPosition, System.Nullable<UnityEngine.Vector3> forwardDirection, System.Nullable<UnityEngine.Vector3> up);
    // 0x0600027D  slot 65535  RVA 0x03DF45D4
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions> SetLookAt(DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions> t, UnityEngine.Vector3 lookAtPosition, bool stableZRotation);
    // 0x0600027E  slot 65535  RVA 0x03DF4610
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions> SetLookAt(DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions> t, UnityEngine.Transform lookAtTransform, System.Nullable<UnityEngine.Vector3> forwardDirection, System.Nullable<UnityEngine.Vector3> up);
    // 0x0600027F  slot 65535  RVA 0x03DF469C
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions> SetLookAt(DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions> t, UnityEngine.Transform lookAtTransform, bool stableZRotation);
    // 0x06000280  slot 65535  RVA 0x03DF4700
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions> SetLookAt(DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions> t, float lookAhead, System.Nullable<UnityEngine.Vector3> forwardDirection, System.Nullable<UnityEngine.Vector3> up);
    // 0x06000281  slot 65535  RVA 0x03DF4780
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions> SetLookAt(DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions> t, float lookAhead, bool stableZRotation);
    // 0x06000282  slot 65535  RVA 0x03DF4538
    private static DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions> SetLookAt(DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions> t, DG.Tweening.Plugins.Options.OrientType orientType, UnityEngine.Vector3 lookAtPosition, UnityEngine.Transform lookAtTransform, float lookAhead, System.Nullable<UnityEngine.Vector3> forwardDirection, System.Nullable<UnityEngine.Vector3> up, bool stableZRotation);
    // 0x06000283  slot 65535  RVA 0x03DF47E4
    private static void SetPathForwardDirection(DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions> t, System.Nullable<UnityEngine.Vector3> forwardDirection, System.Nullable<UnityEngine.Vector3> up);
  }
}

namespace DG.Tweening
{
  // token 0x0200006C
  public sealed enum LogBehaviour
  {
    // 0x0400010F
    int value__;
    // 0x04000110
    DG.Tweening.LogBehaviour Default;
    // 0x04000111
    DG.Tweening.LogBehaviour Verbose;
    // 0x04000112
    DG.Tweening.LogBehaviour ErrorsOnly;
  }
}

namespace DG.Tweening
{
  // token 0x0200006D
  public interface Tween : DG.Tweening.Core.ABSSequentiable
  {
    // 0x04000113
    float timeScale;
    // 0x04000114
    bool isBackwards;
    // 0x04000115
    bool isInverted;
    // 0x04000116
    object id;
    // 0x04000117
    string stringId;
    // 0x04000118
    int intId;
    // 0x04000119
    object target;
    // 0x0400011A
    DG.Tweening.UpdateType updateType;
    // 0x0400011B
    bool isIndependentUpdate;
    // 0x0400011C
    DG.Tweening.TweenCallback onPlay;
    // 0x0400011D
    DG.Tweening.TweenCallback onPause;
    // 0x0400011E
    DG.Tweening.TweenCallback onRewind;
    // 0x0400011F
    DG.Tweening.TweenCallback onUpdate;
    // 0x04000120
    DG.Tweening.TweenCallback onStepComplete;
    // 0x04000121
    DG.Tweening.TweenCallback onComplete;
    // 0x04000122
    DG.Tweening.TweenCallback onKill;
    // 0x04000123
    DG.Tweening.TweenCallback<int> onWaypointChange;
    // 0x04000124
    bool isFrom;
    // 0x04000125
    bool isBlendable;
    // 0x04000126
    bool isRecyclable;
    // 0x04000127
    bool isSpeedBased;
    // 0x04000128
    bool autoKill;
    // 0x04000129
    float duration;
    // 0x0400012A
    int loops;
    // 0x0400012B
    DG.Tweening.LoopType loopType;
    // 0x0400012C
    float delay;
    // 0x0400012D
    bool <isRelative>k__BackingField;
    // 0x0400012E
    DG.Tweening.Ease easeType;
    // 0x0400012F
    DG.Tweening.EaseFunction customEase;
    // 0x04000130
    float easeOvershootOrAmplitude;
    // 0x04000131
    float easePeriod;
    // 0x04000132
    string debugTargetId;
    // 0x04000133
    System.Type typeofT1;
    // 0x04000134
    System.Type typeofT2;
    // 0x04000135
    System.Type typeofTPlugOptions;
    // 0x04000136
    bool <active>k__BackingField;
    // 0x04000137
    bool isSequenced;
    // 0x04000138
    DG.Tweening.Sequence sequenceParent;
    // 0x04000139
    int activeId;
    // 0x0400013A
    DG.Tweening.Core.Enums.SpecialStartupMode specialStartupMode;
    // 0x0400013B
    bool creationLocked;
    // 0x0400013C
    bool startupDone;
    // 0x0400013D
    bool <playedOnce>k__BackingField;
    // 0x0400013E
    float <position>k__BackingField;
    // 0x0400013F
    float fullDuration;
    // 0x04000140
    int completedLoops;
    // 0x04000141
    bool isPlaying;
    // 0x04000142
    bool isComplete;
    // 0x04000143
    float elapsedDelay;
    // 0x04000144
    bool delayComplete;
    // 0x04000145
    int miscInt;
    // 0x06000284  slot 65535  RVA 0x03DEC2C0
    public bool get_isRelative();
    // 0x06000285  slot 65535  RVA 0x03DEC2C8
    internal void set_isRelative(bool value);
    // 0x06000286  slot 65535  RVA 0x03DEC2D4
    public bool get_active();
    // 0x06000287  slot 65535  RVA 0x03DEC2DC
    internal void set_active(bool value);
    // 0x06000288  slot 65535  RVA 0x03DEC2E8
    public float get_fullPosition();
    // 0x06000289  slot 65535  RVA 0x03DEC3A0
    public void set_fullPosition(float value);
    // 0x0600028A  slot 65535  RVA 0x03DDF5A8
    public bool get_hasLoops();
    // 0x0600028B  slot 65535  RVA 0x03DEC3B8
    public bool get_playedOnce();
    // 0x0600028C  slot 65535  RVA 0x03DEC3C0
    private void set_playedOnce(bool value);
    // 0x0600028D  slot 65535  RVA 0x03DEC3CC
    public float get_position();
    // 0x0600028E  slot 65535  RVA 0x03DEC3D4
    internal void set_position(float value);
    // 0x0600028F  slot 4  RVA 0x03DDE380
    internal abstract void Reset();
    // 0x06000290  slot 5  no body
    internal abstract bool Validate();
    // 0x06000291  slot 6  RVA 0x03DEC3DC
    internal abstract float UpdateDelay(float elapsed);
    // 0x06000292  slot 7  no body
    internal abstract bool Startup();
    // 0x06000293  slot 8  no body
    internal abstract bool ApplyTween(float prevPosition, int prevCompletedLoops, int newCompletedSteps, bool useInversePosition, DG.Tweening.Core.Enums.UpdateMode updateMode, DG.Tweening.Core.Enums.UpdateNotice updateNotice);
    // 0x06000294  slot 65535  RVA 0x03DEC3E4
    internal static bool DoGoto(DG.Tweening.Tween t, float toPosition, int toCompletedLoops, DG.Tweening.Core.Enums.UpdateMode updateMode);
    // 0x06000295  slot 65535  RVA 0x03DDF5C4
    internal static bool OnTweenCallback(DG.Tweening.TweenCallback callback, DG.Tweening.Tween t);
    // 0x06000296  slot 65535  no body
    internal static bool OnTweenCallback(DG.Tweening.TweenCallback<T> callback, DG.Tweening.Tween t, T param);
    // 0x06000297  slot 65535  RVA 0x03DDDDDC
    protected void .ctor();
    // 0x17000004
    public T isRelative { get; set; }
    // 0x17000005
    public T active { get; set; }
    // 0x17000006
    public T fullPosition { get; set; }
    // 0x17000007
    public T hasLoops { get; set; }
    // 0x17000008
    public T playedOnce { get; set; }
    // 0x17000009
    public T position { get; set; }
  }
}

namespace DG.Tweening
{
  // token 0x0200006E
  public interface Tweener : DG.Tweening.Tween
  {
    // 0x04000146
    bool hasManuallySetStartValue;
    // 0x04000147
    bool isFromAllowed;
    // 0x06000298  slot 65535  RVA 0x04E995F8
    internal void .ctor();
    // 0x06000299  slot 9  no body
    public virtual DG.Tweening.Tweener ChangeStartValue(object newStartValue, float newDuration);
    // 0x0600029A  slot 10  no body
    public virtual DG.Tweening.Tweener ChangeEndValue(object newEndValue, float newDuration, bool snapStartValue);
    // 0x0600029B  slot 11  no body
    public virtual DG.Tweening.Tweener ChangeEndValue(object newEndValue, bool snapStartValue);
    // 0x0600029C  slot 12  no body
    public virtual DG.Tweening.Tweener ChangeValues(object newStartValue, object newEndValue, float newDuration);
    // 0x0600029D  slot 13  no body
    internal abstract DG.Tweening.Tweener SetFrom(bool relative);
    // 0x0600029E  slot 65535  no body
    internal static bool Setup(DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> t, DG.Tweening.Core.DOGetter<T1> getter, DG.Tweening.Core.DOSetter<T1> setter, T2 endValue, float duration, DG.Tweening.Plugins.Core.ABSTweenPlugin<T1, T2, TPlugOptions> plugin);
    // 0x0600029F  slot 65535  no body
    internal static float DoUpdateDelay(DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> t, float elapsed);
    // 0x060002A0  slot 65535  no body
    internal static bool DoStartup(DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> t);
    // 0x060002A1  slot 65535  no body
    internal static DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> DoChangeStartValue(DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> t, T2 newStartValue, float newDuration);
    // 0x060002A2  slot 65535  no body
    internal static DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> DoChangeEndValue(DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> t, T2 newEndValue, float newDuration, bool snapStartValue);
    // 0x060002A3  slot 65535  no body
    internal static DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> DoChangeValues(DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> t, T2 newStartValue, T2 newEndValue, float newDuration);
    // 0x060002A4  slot 65535  no body
    private static bool DOStartupSpecials(DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> t);
    // 0x060002A5  slot 65535  no body
    private static void DOStartupDurationBased(DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> t);
  }
}

namespace DG.Tweening
{
  // token 0x0200006F
  public sealed enum TweenType
  {
    // 0x04000148
    int value__;
    // 0x04000149
    DG.Tweening.TweenType Tweener;
    // 0x0400014A
    DG.Tweening.TweenType Sequence;
    // 0x0400014B
    DG.Tweening.TweenType Callback;
  }
}

namespace DG.Tweening
{
  // token 0x02000070
  public sealed enum UpdateType
  {
    // 0x0400014C
    int value__;
    // 0x0400014D
    DG.Tweening.UpdateType Normal;
    // 0x0400014E
    DG.Tweening.UpdateType Late;
    // 0x0400014F
    DG.Tweening.UpdateType Fixed;
    // 0x04000150
    DG.Tweening.UpdateType Manual;
  }
}

namespace DG.Tweening.Plugins
{
  // token 0x02000071
  public sealed struct CircleOptions
  {
    // 0x04000151
    float endValueDegrees;
    // 0x04000152
    bool relativeCenter;
    // 0x04000153
    bool snapping;
    // 0x04000154
    UnityEngine.Vector2 center;
    // 0x04000155
    float radius;
    // 0x04000156
    float startValueDegrees;
    // 0x04000157
    bool initialized;
    // 0x060002A6  slot 4  RVA 0x040A25A4
    public virtual sealed void Reset();
    // 0x060002A7  slot 65535  RVA 0x040A25B8
    public void Initialize(UnityEngine.Vector2 startValue, UnityEngine.Vector2 endValue);
  }
}

namespace DG.Tweening.Plugins
{
  // token 0x02000072
  public class CirclePlugin : DG.Tweening.Plugins.Core.ABSTweenPlugin<UnityEngine.Vector2, UnityEngine.Vector2, DG.Tweening.Plugins.CircleOptions>
  {
    // 0x060002A8  slot 4  RVA 0x040A2640
    public virtual void Reset(DG.Tweening.Core.TweenerCore<UnityEngine.Vector2, UnityEngine.Vector2, DG.Tweening.Plugins.CircleOptions> t);
    // 0x060002A9  slot 5  RVA 0x040A2644
    public virtual void SetFrom(DG.Tweening.Core.TweenerCore<UnityEngine.Vector2, UnityEngine.Vector2, DG.Tweening.Plugins.CircleOptions> t, bool isRelative);
    // 0x060002AA  slot 6  RVA 0x040A28E8
    public virtual void SetFrom(DG.Tweening.Core.TweenerCore<UnityEngine.Vector2, UnityEngine.Vector2, DG.Tweening.Plugins.CircleOptions> t, UnityEngine.Vector2 fromValue, bool setImmediately, bool isRelative);
    // 0x060002AB  slot 65535  RVA 0x040A2A10
    public static DG.Tweening.Plugins.Core.ABSTweenPlugin<UnityEngine.Vector2, UnityEngine.Vector2, DG.Tweening.Plugins.CircleOptions> Get();
    // 0x060002AC  slot 7  RVA 0x040A2A54
    public virtual UnityEngine.Vector2 ConvertToStartValue(DG.Tweening.Core.TweenerCore<UnityEngine.Vector2, UnityEngine.Vector2, DG.Tweening.Plugins.CircleOptions> t, UnityEngine.Vector2 value);
    // 0x060002AD  slot 8  RVA 0x040A2A58
    public virtual void SetRelativeEndValue(DG.Tweening.Core.TweenerCore<UnityEngine.Vector2, UnityEngine.Vector2, DG.Tweening.Plugins.CircleOptions> t);
    // 0x060002AE  slot 9  RVA 0x040A2AAC
    public virtual void SetChangeValue(DG.Tweening.Core.TweenerCore<UnityEngine.Vector2, UnityEngine.Vector2, DG.Tweening.Plugins.CircleOptions> t);
    // 0x060002AF  slot 10  RVA 0x040A2B04
    public virtual float GetSpeedBasedDuration(DG.Tweening.Plugins.CircleOptions options, float unitsXSecond, UnityEngine.Vector2 changeValue);
    // 0x060002B0  slot 11  RVA 0x040A2B0C
    public virtual void EvaluateAndApply(DG.Tweening.Plugins.CircleOptions options, DG.Tweening.Tween t, bool isRelative, DG.Tweening.Core.DOGetter<UnityEngine.Vector2> getter, DG.Tweening.Core.DOSetter<UnityEngine.Vector2> setter, float elapsed, UnityEngine.Vector2 startValue, UnityEngine.Vector2 changeValue, float duration, bool usingInversePosition, DG.Tweening.Core.Enums.UpdateNotice updateNotice);
    // 0x060002B1  slot 65535  RVA 0x040A2734
    public UnityEngine.Vector2 GetPositionOnCircle(DG.Tweening.Plugins.CircleOptions options, float degrees);
    // 0x060002B2  slot 65535  RVA 0x040A37F0
    public void .ctor();
  }
}

namespace DG.Tweening.Plugins
{
  // token 0x02000073
  internal class Color2Plugin : DG.Tweening.Plugins.Core.ABSTweenPlugin<DG.Tweening.Color2, DG.Tweening.Color2, DG.Tweening.Plugins.Options.ColorOptions>
  {
    // 0x060002B3  slot 4  RVA 0x040A39F8
    public virtual void Reset(DG.Tweening.Core.TweenerCore<DG.Tweening.Color2, DG.Tweening.Color2, DG.Tweening.Plugins.Options.ColorOptions> t);
    // 0x060002B4  slot 5  RVA 0x040A39FC
    public virtual void SetFrom(DG.Tweening.Core.TweenerCore<DG.Tweening.Color2, DG.Tweening.Color2, DG.Tweening.Plugins.Options.ColorOptions> t, bool isRelative);
    // 0x060002B5  slot 6  RVA 0x040A3C34
    public virtual void SetFrom(DG.Tweening.Core.TweenerCore<DG.Tweening.Color2, DG.Tweening.Color2, DG.Tweening.Plugins.Options.ColorOptions> t, DG.Tweening.Color2 fromValue, bool setImmediately, bool isRelative);
    // 0x060002B6  slot 7  RVA 0x040A3E50
    public virtual DG.Tweening.Color2 ConvertToStartValue(DG.Tweening.Core.TweenerCore<DG.Tweening.Color2, DG.Tweening.Color2, DG.Tweening.Plugins.Options.ColorOptions> t, DG.Tweening.Color2 value);
    // 0x060002B7  slot 8  RVA 0x040A3E5C
    public virtual void SetRelativeEndValue(DG.Tweening.Core.TweenerCore<DG.Tweening.Color2, DG.Tweening.Color2, DG.Tweening.Plugins.Options.ColorOptions> t);
    // 0x060002B8  slot 9  RVA 0x040A3EC8
    public virtual void SetChangeValue(DG.Tweening.Core.TweenerCore<DG.Tweening.Color2, DG.Tweening.Color2, DG.Tweening.Plugins.Options.ColorOptions> t);
    // 0x060002B9  slot 10  RVA 0x040A3F40
    public virtual float GetSpeedBasedDuration(DG.Tweening.Plugins.Options.ColorOptions options, float unitsXSecond, DG.Tweening.Color2 changeValue);
    // 0x060002BA  slot 11  RVA 0x040A3F4C
    public virtual void EvaluateAndApply(DG.Tweening.Plugins.Options.ColorOptions options, DG.Tweening.Tween t, bool isRelative, DG.Tweening.Core.DOGetter<DG.Tweening.Color2> getter, DG.Tweening.Core.DOSetter<DG.Tweening.Color2> setter, float elapsed, DG.Tweening.Color2 startValue, DG.Tweening.Color2 changeValue, float duration, bool usingInversePosition, DG.Tweening.Core.Enums.UpdateNotice updateNotice);
    // 0x060002BB  slot 65535  RVA 0x040A43B0
    public void .ctor();
  }
}

namespace DG.Tweening.Plugins
{
  // token 0x02000074
  public class DoublePlugin : DG.Tweening.Plugins.Core.ABSTweenPlugin<double, double, DG.Tweening.Plugins.Options.NoOptions>
  {
    // 0x060002BC  slot 4  RVA 0x040ADCD8
    public virtual void Reset(DG.Tweening.Core.TweenerCore<double, double, DG.Tweening.Plugins.Options.NoOptions> t);
    // 0x060002BD  slot 5  RVA 0x040ADCDC
    public virtual void SetFrom(DG.Tweening.Core.TweenerCore<double, double, DG.Tweening.Plugins.Options.NoOptions> t, bool isRelative);
    // 0x060002BE  slot 6  RVA 0x040ADD84
    public virtual void SetFrom(DG.Tweening.Core.TweenerCore<double, double, DG.Tweening.Plugins.Options.NoOptions> t, double fromValue, bool setImmediately, bool isRelative);
    // 0x060002BF  slot 7  RVA 0x040ADE58
    public virtual double ConvertToStartValue(DG.Tweening.Core.TweenerCore<double, double, DG.Tweening.Plugins.Options.NoOptions> t, double value);
    // 0x060002C0  slot 8  RVA 0x040ADE5C
    public virtual void SetRelativeEndValue(DG.Tweening.Core.TweenerCore<double, double, DG.Tweening.Plugins.Options.NoOptions> t);
    // 0x060002C1  slot 9  RVA 0x040ADE7C
    public virtual void SetChangeValue(DG.Tweening.Core.TweenerCore<double, double, DG.Tweening.Plugins.Options.NoOptions> t);
    // 0x060002C2  slot 10  RVA 0x040ADE9C
    public virtual float GetSpeedBasedDuration(DG.Tweening.Plugins.Options.NoOptions options, float unitsXSecond, double changeValue);
    // 0x060002C3  slot 11  RVA 0x040ADEB4
    public virtual void EvaluateAndApply(DG.Tweening.Plugins.Options.NoOptions options, DG.Tweening.Tween t, bool isRelative, DG.Tweening.Core.DOGetter<double> getter, DG.Tweening.Core.DOSetter<double> setter, float elapsed, double startValue, double changeValue, float duration, bool usingInversePosition, DG.Tweening.Core.Enums.UpdateNotice updateNotice);
    // 0x060002C4  slot 65535  RVA 0x040ADFD8
    public void .ctor();
  }
}

namespace DG.Tweening.Plugins
{
  // token 0x02000075
  public class LongPlugin : DG.Tweening.Plugins.Core.ABSTweenPlugin<long, long, DG.Tweening.Plugins.Options.NoOptions>
  {
    // 0x060002C5  slot 4  RVA 0x040B0C18
    public virtual void Reset(DG.Tweening.Core.TweenerCore<long, long, DG.Tweening.Plugins.Options.NoOptions> t);
    // 0x060002C6  slot 5  RVA 0x040B0C1C
    public virtual void SetFrom(DG.Tweening.Core.TweenerCore<long, long, DG.Tweening.Plugins.Options.NoOptions> t, bool isRelative);
    // 0x060002C7  slot 6  RVA 0x040B0CBC
    public virtual void SetFrom(DG.Tweening.Core.TweenerCore<long, long, DG.Tweening.Plugins.Options.NoOptions> t, long fromValue, bool setImmediately, bool isRelative);
    // 0x060002C8  slot 7  RVA 0x040B0D90
    public virtual long ConvertToStartValue(DG.Tweening.Core.TweenerCore<long, long, DG.Tweening.Plugins.Options.NoOptions> t, long value);
    // 0x060002C9  slot 8  RVA 0x040B0D98
    public virtual void SetRelativeEndValue(DG.Tweening.Core.TweenerCore<long, long, DG.Tweening.Plugins.Options.NoOptions> t);
    // 0x060002CA  slot 9  RVA 0x040B0DB8
    public virtual void SetChangeValue(DG.Tweening.Core.TweenerCore<long, long, DG.Tweening.Plugins.Options.NoOptions> t);
    // 0x060002CB  slot 10  RVA 0x040B0DD8
    public virtual float GetSpeedBasedDuration(DG.Tweening.Plugins.Options.NoOptions options, float unitsXSecond, long changeValue);
    // 0x060002CC  slot 11  RVA 0x040B0DF0
    public virtual void EvaluateAndApply(DG.Tweening.Plugins.Options.NoOptions options, DG.Tweening.Tween t, bool isRelative, DG.Tweening.Core.DOGetter<long> getter, DG.Tweening.Core.DOSetter<long> setter, float elapsed, long startValue, long changeValue, float duration, bool usingInversePosition, DG.Tweening.Core.Enums.UpdateNotice updateNotice);
    // 0x060002CD  slot 65535  RVA 0x040B0FC4
    public void .ctor();
  }
}

namespace DG.Tweening.Plugins
{
  // token 0x02000076
  public class UlongPlugin : DG.Tweening.Plugins.Core.ABSTweenPlugin<ulong, ulong, DG.Tweening.Plugins.Options.NoOptions>
  {
    // 0x060002CE  slot 4  RVA 0x04E99A60
    public virtual void Reset(DG.Tweening.Core.TweenerCore<ulong, ulong, DG.Tweening.Plugins.Options.NoOptions> t);
    // 0x060002CF  slot 5  RVA 0x04E99A64
    public virtual void SetFrom(DG.Tweening.Core.TweenerCore<ulong, ulong, DG.Tweening.Plugins.Options.NoOptions> t, bool isRelative);
    // 0x060002D0  slot 6  RVA 0x04E99B04
    public virtual void SetFrom(DG.Tweening.Core.TweenerCore<ulong, ulong, DG.Tweening.Plugins.Options.NoOptions> t, ulong fromValue, bool setImmediately, bool isRelative);
    // 0x060002D1  slot 7  RVA 0x04E99BD8
    public virtual ulong ConvertToStartValue(DG.Tweening.Core.TweenerCore<ulong, ulong, DG.Tweening.Plugins.Options.NoOptions> t, ulong value);
    // 0x060002D2  slot 8  RVA 0x04E99BE0
    public virtual void SetRelativeEndValue(DG.Tweening.Core.TweenerCore<ulong, ulong, DG.Tweening.Plugins.Options.NoOptions> t);
    // 0x060002D3  slot 9  RVA 0x04E99C00
    public virtual void SetChangeValue(DG.Tweening.Core.TweenerCore<ulong, ulong, DG.Tweening.Plugins.Options.NoOptions> t);
    // 0x060002D4  slot 10  RVA 0x04E99C20
    public virtual float GetSpeedBasedDuration(DG.Tweening.Plugins.Options.NoOptions options, float unitsXSecond, ulong changeValue);
    // 0x060002D5  slot 11  RVA 0x04E99C3C
    public virtual void EvaluateAndApply(DG.Tweening.Plugins.Options.NoOptions options, DG.Tweening.Tween t, bool isRelative, DG.Tweening.Core.DOGetter<ulong> getter, DG.Tweening.Core.DOSetter<ulong> setter, float elapsed, ulong startValue, ulong changeValue, float duration, bool usingInversePosition, DG.Tweening.Core.Enums.UpdateNotice updateNotice);
    // 0x060002D6  slot 65535  RVA 0x04E99DE0
    public void .ctor();
  }
}

namespace DG.Tweening.Plugins
{
  // token 0x02000077
  public class Vector3ArrayPlugin : DG.Tweening.Plugins.Core.ABSTweenPlugin<UnityEngine.Vector3, UnityEngine.Vector3[], DG.Tweening.Plugins.Options.Vector3ArrayOptions>
  {
    // 0x060002D7  slot 4  RVA 0x04E9A7DC
    public virtual void Reset(DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3[], DG.Tweening.Plugins.Options.Vector3ArrayOptions> t);
    // 0x060002D8  slot 5  RVA 0x04E9A7F8
    public virtual void SetFrom(DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3[], DG.Tweening.Plugins.Options.Vector3ArrayOptions> t, bool isRelative);
    // 0x060002D9  slot 6  RVA 0x04E9A7FC
    public virtual void SetFrom(DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3[], DG.Tweening.Plugins.Options.Vector3ArrayOptions> t, UnityEngine.Vector3[] fromValue, bool setImmediately, bool isRelative);
    // 0x060002DA  slot 7  RVA 0x04E9A800
    public virtual UnityEngine.Vector3[] ConvertToStartValue(DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3[], DG.Tweening.Plugins.Options.Vector3ArrayOptions> t, UnityEngine.Vector3 value);
    // 0x060002DB  slot 8  RVA 0x04E9A90C
    public virtual void SetRelativeEndValue(DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3[], DG.Tweening.Plugins.Options.Vector3ArrayOptions> t);
    // 0x060002DC  slot 9  RVA 0x04E9A9FC
    public virtual void SetChangeValue(DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3[], DG.Tweening.Plugins.Options.Vector3ArrayOptions> t);
    // 0x060002DD  slot 10  RVA 0x04E9AB00
    public virtual float GetSpeedBasedDuration(DG.Tweening.Plugins.Options.Vector3ArrayOptions options, float unitsXSecond, UnityEngine.Vector3[] changeValue);
    // 0x060002DE  slot 11  RVA 0x04E9ABC4
    public virtual void EvaluateAndApply(DG.Tweening.Plugins.Options.Vector3ArrayOptions options, DG.Tweening.Tween t, bool isRelative, DG.Tweening.Core.DOGetter<UnityEngine.Vector3> getter, DG.Tweening.Core.DOSetter<UnityEngine.Vector3> setter, float elapsed, UnityEngine.Vector3[] startValue, UnityEngine.Vector3[] changeValue, float duration, bool usingInversePosition, DG.Tweening.Core.Enums.UpdateNotice updateNotice);
    // 0x060002DF  slot 65535  RVA 0x04E9B3FC
    public void .ctor();
  }
}

namespace DG.Tweening.Plugins
{
  // token 0x02000078
  public class PathPlugin : DG.Tweening.Plugins.Core.ABSTweenPlugin<UnityEngine.Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions>
  {
    // 0x04000158
    float MinLookAhead;
    // 0x060002E0  slot 4  RVA 0x040B24C4
    public virtual void Reset(DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions> t);
    // 0x060002E1  slot 5  RVA 0x040B24FC
    public virtual void SetFrom(DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions> t, bool isRelative);
    // 0x060002E2  slot 6  RVA 0x040B2500
    public virtual void SetFrom(DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions> t, DG.Tweening.Plugins.Core.PathCore.Path fromValue, bool setImmediately, bool isRelative);
    // 0x060002E3  slot 65535  RVA 0x040B2504
    public static DG.Tweening.Plugins.Core.ABSTweenPlugin<UnityEngine.Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions> Get();
    // 0x060002E4  slot 7  RVA 0x040B2548
    public virtual DG.Tweening.Plugins.Core.PathCore.Path ConvertToStartValue(DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions> t, UnityEngine.Vector3 value);
    // 0x060002E5  slot 8  RVA 0x040B2560
    public virtual void SetRelativeEndValue(DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions> t);
    // 0x060002E6  slot 9  RVA 0x040B264C
    public virtual void SetChangeValue(DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, DG.Tweening.Plugins.Core.PathCore.Path, DG.Tweening.Plugins.Options.PathOptions> t);
    // 0x060002E7  slot 10  RVA 0x040B2A70
    public virtual float GetSpeedBasedDuration(DG.Tweening.Plugins.Options.PathOptions options, float unitsXSecond, DG.Tweening.Plugins.Core.PathCore.Path changeValue);
    // 0x060002E8  slot 11  RVA 0x040B2A8C
    public virtual void EvaluateAndApply(DG.Tweening.Plugins.Options.PathOptions options, DG.Tweening.Tween t, bool isRelative, DG.Tweening.Core.DOGetter<UnityEngine.Vector3> getter, DG.Tweening.Core.DOSetter<UnityEngine.Vector3> setter, float elapsed, DG.Tweening.Plugins.Core.PathCore.Path startValue, DG.Tweening.Plugins.Core.PathCore.Path changeValue, float duration, bool usingInversePosition, DG.Tweening.Core.Enums.UpdateNotice updateNotice);
    // 0x060002E9  slot 65535  RVA 0x040B2D18
    public void SetOrientation(DG.Tweening.Plugins.Options.PathOptions options, DG.Tweening.Tween t, DG.Tweening.Plugins.Core.PathCore.Path path, float pathPerc, UnityEngine.Vector3 tPos, DG.Tweening.Core.Enums.UpdateNotice updateNotice);
    // 0x060002EA  slot 65535  RVA 0x040B34E0
    private UnityEngine.Vector3 DivideVectorByVector(UnityEngine.Vector3 vector, UnityEngine.Vector3 byVector);
    // 0x060002EB  slot 65535  RVA 0x040B34F0
    private UnityEngine.Vector3 MultiplyVectorByVector(UnityEngine.Vector3 vector, UnityEngine.Vector3 byVector);
    // 0x060002EC  slot 65535  RVA 0x040B3500
    public void .ctor();
  }
}

namespace DG.Tweening.Plugins
{
  // token 0x02000079
  public class ColorPlugin : DG.Tweening.Plugins.Core.ABSTweenPlugin<UnityEngine.Color, UnityEngine.Color, DG.Tweening.Plugins.Options.ColorOptions>
  {
    // 0x060002ED  slot 4  RVA 0x040A4404
    public virtual void Reset(DG.Tweening.Core.TweenerCore<UnityEngine.Color, UnityEngine.Color, DG.Tweening.Plugins.Options.ColorOptions> t);
    // 0x060002EE  slot 5  RVA 0x040A4408
    public virtual void SetFrom(DG.Tweening.Core.TweenerCore<UnityEngine.Color, UnityEngine.Color, DG.Tweening.Plugins.Options.ColorOptions> t, bool isRelative);
    // 0x060002EF  slot 6  RVA 0x040A4538
    public virtual void SetFrom(DG.Tweening.Core.TweenerCore<UnityEngine.Color, UnityEngine.Color, DG.Tweening.Plugins.Options.ColorOptions> t, UnityEngine.Color fromValue, bool setImmediately, bool isRelative);
    // 0x060002F0  slot 7  RVA 0x040A46F4
    public virtual UnityEngine.Color ConvertToStartValue(DG.Tweening.Core.TweenerCore<UnityEngine.Color, UnityEngine.Color, DG.Tweening.Plugins.Options.ColorOptions> t, UnityEngine.Color value);
    // 0x060002F1  slot 8  RVA 0x040A46F8
    public virtual void SetRelativeEndValue(DG.Tweening.Core.TweenerCore<UnityEngine.Color, UnityEngine.Color, DG.Tweening.Plugins.Options.ColorOptions> t);
    // 0x060002F2  slot 9  RVA 0x040A4754
    public virtual void SetChangeValue(DG.Tweening.Core.TweenerCore<UnityEngine.Color, UnityEngine.Color, DG.Tweening.Plugins.Options.ColorOptions> t);
    // 0x060002F3  slot 10  RVA 0x040A47B0
    public virtual float GetSpeedBasedDuration(DG.Tweening.Plugins.Options.ColorOptions options, float unitsXSecond, UnityEngine.Color changeValue);
    // 0x060002F4  slot 11  RVA 0x040A47BC
    public virtual void EvaluateAndApply(DG.Tweening.Plugins.Options.ColorOptions options, DG.Tweening.Tween t, bool isRelative, DG.Tweening.Core.DOGetter<UnityEngine.Color> getter, DG.Tweening.Core.DOSetter<UnityEngine.Color> setter, float elapsed, UnityEngine.Color startValue, UnityEngine.Color changeValue, float duration, bool usingInversePosition, DG.Tweening.Core.Enums.UpdateNotice updateNotice);
    // 0x060002F5  slot 65535  RVA 0x040A4A18
    public void .ctor();
  }
}

namespace DG.Tweening.Plugins
{
  // token 0x0200007A
  public class IntPlugin : DG.Tweening.Plugins.Core.ABSTweenPlugin<int, int, DG.Tweening.Plugins.Options.NoOptions>
  {
    // 0x060002F6  slot 4  RVA 0x040B04EC
    public virtual void Reset(DG.Tweening.Core.TweenerCore<int, int, DG.Tweening.Plugins.Options.NoOptions> t);
    // 0x060002F7  slot 5  RVA 0x040B04F0
    public virtual void SetFrom(DG.Tweening.Core.TweenerCore<int, int, DG.Tweening.Plugins.Options.NoOptions> t, bool isRelative);
    // 0x060002F8  slot 6  RVA 0x040B0594
    public virtual void SetFrom(DG.Tweening.Core.TweenerCore<int, int, DG.Tweening.Plugins.Options.NoOptions> t, int fromValue, bool setImmediately, bool isRelative);
    // 0x060002F9  slot 7  RVA 0x040B0668
    public virtual int ConvertToStartValue(DG.Tweening.Core.TweenerCore<int, int, DG.Tweening.Plugins.Options.NoOptions> t, int value);
    // 0x060002FA  slot 8  RVA 0x040B0670
    public virtual void SetRelativeEndValue(DG.Tweening.Core.TweenerCore<int, int, DG.Tweening.Plugins.Options.NoOptions> t);
    // 0x060002FB  slot 9  RVA 0x040B0694
    public virtual void SetChangeValue(DG.Tweening.Core.TweenerCore<int, int, DG.Tweening.Plugins.Options.NoOptions> t);
    // 0x060002FC  slot 10  RVA 0x040B06B8
    public virtual float GetSpeedBasedDuration(DG.Tweening.Plugins.Options.NoOptions options, float unitsXSecond, int changeValue);
    // 0x060002FD  slot 11  RVA 0x040B06D0
    public virtual void EvaluateAndApply(DG.Tweening.Plugins.Options.NoOptions options, DG.Tweening.Tween t, bool isRelative, DG.Tweening.Core.DOGetter<int> getter, DG.Tweening.Core.DOSetter<int> setter, float elapsed, int startValue, int changeValue, float duration, bool usingInversePosition, DG.Tweening.Core.Enums.UpdateNotice updateNotice);
    // 0x060002FE  slot 65535  RVA 0x040B089C
    public void .ctor();
  }
}

namespace DG.Tweening.Plugins
{
  // token 0x0200007B
  public class QuaternionPlugin : DG.Tweening.Plugins.Core.ABSTweenPlugin<UnityEngine.Quaternion, UnityEngine.Vector3, DG.Tweening.Plugins.Options.QuaternionOptions>
  {
    // 0x060002FF  slot 4  RVA 0x040B3A94
    public virtual void Reset(DG.Tweening.Core.TweenerCore<UnityEngine.Quaternion, UnityEngine.Vector3, DG.Tweening.Plugins.Options.QuaternionOptions> t);
    // 0x06000300  slot 5  RVA 0x040B3A98
    public virtual void SetFrom(DG.Tweening.Core.TweenerCore<UnityEngine.Quaternion, UnityEngine.Vector3, DG.Tweening.Plugins.Options.QuaternionOptions> t, bool isRelative);
    // 0x06000301  slot 6  RVA 0x040B3D24
    public virtual void SetFrom(DG.Tweening.Core.TweenerCore<UnityEngine.Quaternion, UnityEngine.Vector3, DG.Tweening.Plugins.Options.QuaternionOptions> t, UnityEngine.Vector3 fromValue, bool setImmediately, bool isRelative);
    // 0x06000302  slot 7  RVA 0x040B3E4C
    public virtual UnityEngine.Vector3 ConvertToStartValue(DG.Tweening.Core.TweenerCore<UnityEngine.Quaternion, UnityEngine.Vector3, DG.Tweening.Plugins.Options.QuaternionOptions> t, UnityEngine.Quaternion value);
    // 0x06000303  slot 8  RVA 0x040B3E78
    public virtual void SetRelativeEndValue(DG.Tweening.Core.TweenerCore<UnityEngine.Quaternion, UnityEngine.Vector3, DG.Tweening.Plugins.Options.QuaternionOptions> t);
    // 0x06000304  slot 9  RVA 0x040B3EB0
    public virtual void SetChangeValue(DG.Tweening.Core.TweenerCore<UnityEngine.Quaternion, UnityEngine.Vector3, DG.Tweening.Plugins.Options.QuaternionOptions> t);
    // 0x06000305  slot 10  RVA 0x040B403C
    public virtual float GetSpeedBasedDuration(DG.Tweening.Plugins.Options.QuaternionOptions options, float unitsXSecond, UnityEngine.Vector3 changeValue);
    // 0x06000306  slot 11  RVA 0x040B4078
    public virtual void EvaluateAndApply(DG.Tweening.Plugins.Options.QuaternionOptions options, DG.Tweening.Tween t, bool isRelative, DG.Tweening.Core.DOGetter<UnityEngine.Quaternion> getter, DG.Tweening.Core.DOSetter<UnityEngine.Quaternion> setter, float elapsed, UnityEngine.Vector3 startValue, UnityEngine.Vector3 changeValue, float duration, bool usingInversePosition, DG.Tweening.Core.Enums.UpdateNotice updateNotice);
    // 0x06000307  slot 65535  RVA 0x040B43E4
    public void .ctor();
  }
}

namespace DG.Tweening.Plugins
{
  // token 0x0200007C
  public class RectOffsetPlugin : DG.Tweening.Plugins.Core.ABSTweenPlugin<UnityEngine.RectOffset, UnityEngine.RectOffset, DG.Tweening.Plugins.Options.NoOptions>
  {
    // 0x04000159
    UnityEngine.RectOffset _r;
    // 0x06000308  slot 4  RVA 0x040B4430
    public virtual void Reset(DG.Tweening.Core.TweenerCore<UnityEngine.RectOffset, UnityEngine.RectOffset, DG.Tweening.Plugins.Options.NoOptions> t);
    // 0x06000309  slot 5  RVA 0x040B444C
    public virtual void SetFrom(DG.Tweening.Core.TweenerCore<UnityEngine.RectOffset, UnityEngine.RectOffset, DG.Tweening.Plugins.Options.NoOptions> t, bool isRelative);
    // 0x0600030A  slot 6  RVA 0x040B45D0
    public virtual void SetFrom(DG.Tweening.Core.TweenerCore<UnityEngine.RectOffset, UnityEngine.RectOffset, DG.Tweening.Plugins.Options.NoOptions> t, UnityEngine.RectOffset fromValue, bool setImmediately, bool isRelative);
    // 0x0600030B  slot 7  RVA 0x040B4820
    public virtual UnityEngine.RectOffset ConvertToStartValue(DG.Tweening.Core.TweenerCore<UnityEngine.RectOffset, UnityEngine.RectOffset, DG.Tweening.Plugins.Options.NoOptions> t, UnityEngine.RectOffset value);
    // 0x0600030C  slot 8  RVA 0x040B48E8
    public virtual void SetRelativeEndValue(DG.Tweening.Core.TweenerCore<UnityEngine.RectOffset, UnityEngine.RectOffset, DG.Tweening.Plugins.Options.NoOptions> t);
    // 0x0600030D  slot 9  RVA 0x040B4A00
    public virtual void SetChangeValue(DG.Tweening.Core.TweenerCore<UnityEngine.RectOffset, UnityEngine.RectOffset, DG.Tweening.Plugins.Options.NoOptions> t);
    // 0x0600030E  slot 10  RVA 0x040B4B54
    public virtual float GetSpeedBasedDuration(DG.Tweening.Plugins.Options.NoOptions options, float unitsXSecond, UnityEngine.RectOffset changeValue);
    // 0x0600030F  slot 11  RVA 0x040B4C2C
    public virtual void EvaluateAndApply(DG.Tweening.Plugins.Options.NoOptions options, DG.Tweening.Tween t, bool isRelative, DG.Tweening.Core.DOGetter<UnityEngine.RectOffset> getter, DG.Tweening.Core.DOSetter<UnityEngine.RectOffset> setter, float elapsed, UnityEngine.RectOffset startValue, UnityEngine.RectOffset changeValue, float duration, bool usingInversePosition, DG.Tweening.Core.Enums.UpdateNotice updateNotice);
    // 0x06000310  slot 65535  RVA 0x040B53A4
    public void .ctor();
    // 0x06000311  slot 65535  RVA 0x040B53F0
    private static void .cctor();
  }
}

namespace DG.Tweening.Plugins
{
  // token 0x0200007D
  public class RectPlugin : DG.Tweening.Plugins.Core.ABSTweenPlugin<UnityEngine.Rect, UnityEngine.Rect, DG.Tweening.Plugins.Options.RectOptions>
  {
    // 0x06000312  slot 4  RVA 0x040B546C
    public virtual void Reset(DG.Tweening.Core.TweenerCore<UnityEngine.Rect, UnityEngine.Rect, DG.Tweening.Plugins.Options.RectOptions> t);
    // 0x06000313  slot 5  RVA 0x040B5470
    public virtual void SetFrom(DG.Tweening.Core.TweenerCore<UnityEngine.Rect, UnityEngine.Rect, DG.Tweening.Plugins.Options.RectOptions> t, bool isRelative);
    // 0x06000314  slot 6  RVA 0x040B5888
    public virtual void SetFrom(DG.Tweening.Core.TweenerCore<UnityEngine.Rect, UnityEngine.Rect, DG.Tweening.Plugins.Options.RectOptions> t, UnityEngine.Rect fromValue, bool setImmediately, bool isRelative);
    // 0x06000315  slot 7  RVA 0x040B5D34
    public virtual UnityEngine.Rect ConvertToStartValue(DG.Tweening.Core.TweenerCore<UnityEngine.Rect, UnityEngine.Rect, DG.Tweening.Plugins.Options.RectOptions> t, UnityEngine.Rect value);
    // 0x06000316  slot 8  RVA 0x040B5D38
    public virtual void SetRelativeEndValue(DG.Tweening.Core.TweenerCore<UnityEngine.Rect, UnityEngine.Rect, DG.Tweening.Plugins.Options.RectOptions> t);
    // 0x06000317  slot 9  RVA 0x040B5E18
    public virtual void SetChangeValue(DG.Tweening.Core.TweenerCore<UnityEngine.Rect, UnityEngine.Rect, DG.Tweening.Plugins.Options.RectOptions> t);
    // 0x06000318  slot 10  RVA 0x040B5F20
    public virtual float GetSpeedBasedDuration(DG.Tweening.Plugins.Options.RectOptions options, float unitsXSecond, UnityEngine.Rect changeValue);
    // 0x06000319  slot 11  RVA 0x040B5FE0
    public virtual void EvaluateAndApply(DG.Tweening.Plugins.Options.RectOptions options, DG.Tweening.Tween t, bool isRelative, DG.Tweening.Core.DOGetter<UnityEngine.Rect> getter, DG.Tweening.Core.DOSetter<UnityEngine.Rect> setter, float elapsed, UnityEngine.Rect startValue, UnityEngine.Rect changeValue, float duration, bool usingInversePosition, DG.Tweening.Core.Enums.UpdateNotice updateNotice);
    // 0x0600031A  slot 65535  RVA 0x040B65AC
    public void .ctor();
  }
}

namespace DG.Tweening.Plugins
{
  // token 0x0200007E
  public class UintPlugin : DG.Tweening.Plugins.Core.ABSTweenPlugin<uint, uint, DG.Tweening.Plugins.Options.UintOptions>
  {
    // 0x0600031B  slot 4  RVA 0x04E99610
    public virtual void Reset(DG.Tweening.Core.TweenerCore<uint, uint, DG.Tweening.Plugins.Options.UintOptions> t);
    // 0x0600031C  slot 5  RVA 0x04E99614
    public virtual void SetFrom(DG.Tweening.Core.TweenerCore<uint, uint, DG.Tweening.Plugins.Options.UintOptions> t, bool isRelative);
    // 0x0600031D  slot 6  RVA 0x04E996B8
    public virtual void SetFrom(DG.Tweening.Core.TweenerCore<uint, uint, DG.Tweening.Plugins.Options.UintOptions> t, uint fromValue, bool setImmediately, bool isRelative);
    // 0x0600031E  slot 7  RVA 0x04E9978C
    public virtual uint ConvertToStartValue(DG.Tweening.Core.TweenerCore<uint, uint, DG.Tweening.Plugins.Options.UintOptions> t, uint value);
    // 0x0600031F  slot 8  RVA 0x04E99794
    public virtual void SetRelativeEndValue(DG.Tweening.Core.TweenerCore<uint, uint, DG.Tweening.Plugins.Options.UintOptions> t);
    // 0x06000320  slot 9  RVA 0x04E997B8
    public virtual void SetChangeValue(DG.Tweening.Core.TweenerCore<uint, uint, DG.Tweening.Plugins.Options.UintOptions> t);
    // 0x06000321  slot 10  RVA 0x04E997EC
    public virtual float GetSpeedBasedDuration(DG.Tweening.Plugins.Options.UintOptions options, float unitsXSecond, uint changeValue);
    // 0x06000322  slot 11  RVA 0x04E99808
    public virtual void EvaluateAndApply(DG.Tweening.Plugins.Options.UintOptions options, DG.Tweening.Tween t, bool isRelative, DG.Tweening.Core.DOGetter<uint> getter, DG.Tweening.Core.DOSetter<uint> setter, float elapsed, uint startValue, uint changeValue, float duration, bool usingInversePosition, DG.Tweening.Core.Enums.UpdateNotice updateNotice);
    // 0x06000323  slot 65535  RVA 0x04E99A14
    public void .ctor();
  }
}

namespace DG.Tweening.Plugins
{
  // token 0x0200007F
  public class Vector2Plugin : DG.Tweening.Plugins.Core.ABSTweenPlugin<UnityEngine.Vector2, UnityEngine.Vector2, DG.Tweening.Plugins.Options.VectorOptions>
  {
    // 0x06000324  slot 4  RVA 0x04E99E2C
    public virtual void Reset(DG.Tweening.Core.TweenerCore<UnityEngine.Vector2, UnityEngine.Vector2, DG.Tweening.Plugins.Options.VectorOptions> t);
    // 0x06000325  slot 5  RVA 0x04E99E30
    public virtual void SetFrom(DG.Tweening.Core.TweenerCore<UnityEngine.Vector2, UnityEngine.Vector2, DG.Tweening.Plugins.Options.VectorOptions> t, bool isRelative);
    // 0x06000326  slot 6  RVA 0x04E9A038
    public virtual void SetFrom(DG.Tweening.Core.TweenerCore<UnityEngine.Vector2, UnityEngine.Vector2, DG.Tweening.Plugins.Options.VectorOptions> t, UnityEngine.Vector2 fromValue, bool setImmediately, bool isRelative);
    // 0x06000327  slot 7  RVA 0x04E9A294
    public virtual UnityEngine.Vector2 ConvertToStartValue(DG.Tweening.Core.TweenerCore<UnityEngine.Vector2, UnityEngine.Vector2, DG.Tweening.Plugins.Options.VectorOptions> t, UnityEngine.Vector2 value);
    // 0x06000328  slot 8  RVA 0x04E9A298
    public virtual void SetRelativeEndValue(DG.Tweening.Core.TweenerCore<UnityEngine.Vector2, UnityEngine.Vector2, DG.Tweening.Plugins.Options.VectorOptions> t);
    // 0x06000329  slot 9  RVA 0x04E9A2C4
    public virtual void SetChangeValue(DG.Tweening.Core.TweenerCore<UnityEngine.Vector2, UnityEngine.Vector2, DG.Tweening.Plugins.Options.VectorOptions> t);
    // 0x0600032A  slot 10  RVA 0x04E9A334
    public virtual float GetSpeedBasedDuration(DG.Tweening.Plugins.Options.VectorOptions options, float unitsXSecond, UnityEngine.Vector2 changeValue);
    // 0x0600032B  slot 11  RVA 0x04E9A364
    public virtual void EvaluateAndApply(DG.Tweening.Plugins.Options.VectorOptions options, DG.Tweening.Tween t, bool isRelative, DG.Tweening.Core.DOGetter<UnityEngine.Vector2> getter, DG.Tweening.Core.DOSetter<UnityEngine.Vector2> setter, float elapsed, UnityEngine.Vector2 startValue, UnityEngine.Vector2 changeValue, float duration, bool usingInversePosition, DG.Tweening.Core.Enums.UpdateNotice updateNotice);
    // 0x0600032C  slot 65535  RVA 0x04E9A780
    public void .ctor();
  }
}

namespace DG.Tweening.Plugins
{
  // token 0x02000080
  public class Vector4Plugin : DG.Tweening.Plugins.Core.ABSTweenPlugin<UnityEngine.Vector4, UnityEngine.Vector4, DG.Tweening.Plugins.Options.VectorOptions>
  {
    // 0x0600032D  slot 4  RVA 0x04E9C140
    public virtual void Reset(DG.Tweening.Core.TweenerCore<UnityEngine.Vector4, UnityEngine.Vector4, DG.Tweening.Plugins.Options.VectorOptions> t);
    // 0x0600032E  slot 5  RVA 0x04E9C144
    public virtual void SetFrom(DG.Tweening.Core.TweenerCore<UnityEngine.Vector4, UnityEngine.Vector4, DG.Tweening.Plugins.Options.VectorOptions> t, bool isRelative);
    // 0x0600032F  slot 6  RVA 0x04E9C4C4
    public virtual void SetFrom(DG.Tweening.Core.TweenerCore<UnityEngine.Vector4, UnityEngine.Vector4, DG.Tweening.Plugins.Options.VectorOptions> t, UnityEngine.Vector4 fromValue, bool setImmediately, bool isRelative);
    // 0x06000330  slot 7  RVA 0x04E9C8E0
    public virtual UnityEngine.Vector4 ConvertToStartValue(DG.Tweening.Core.TweenerCore<UnityEngine.Vector4, UnityEngine.Vector4, DG.Tweening.Plugins.Options.VectorOptions> t, UnityEngine.Vector4 value);
    // 0x06000331  slot 8  RVA 0x04E9C8E4
    public virtual void SetRelativeEndValue(DG.Tweening.Core.TweenerCore<UnityEngine.Vector4, UnityEngine.Vector4, DG.Tweening.Plugins.Options.VectorOptions> t);
    // 0x06000332  slot 9  RVA 0x04E9C958
    public virtual void SetChangeValue(DG.Tweening.Core.TweenerCore<UnityEngine.Vector4, UnityEngine.Vector4, DG.Tweening.Plugins.Options.VectorOptions> t);
    // 0x06000333  slot 10  RVA 0x04E9CA80
    public virtual float GetSpeedBasedDuration(DG.Tweening.Plugins.Options.VectorOptions options, float unitsXSecond, UnityEngine.Vector4 changeValue);
    // 0x06000334  slot 11  RVA 0x04E9CABC
    public virtual void EvaluateAndApply(DG.Tweening.Plugins.Options.VectorOptions options, DG.Tweening.Tween t, bool isRelative, DG.Tweening.Core.DOGetter<UnityEngine.Vector4> getter, DG.Tweening.Core.DOSetter<UnityEngine.Vector4> setter, float elapsed, UnityEngine.Vector4 startValue, UnityEngine.Vector4 changeValue, float duration, bool usingInversePosition, DG.Tweening.Core.Enums.UpdateNotice updateNotice);
    // 0x06000335  slot 65535  RVA 0x04E9D2E0
    public void .ctor();
  }
}

namespace DG.Tweening.Plugins
{
  // token 0x02000081
  public class StringPlugin : DG.Tweening.Plugins.Core.ABSTweenPlugin<string, string, DG.Tweening.Plugins.Options.StringOptions>
  {
    // 0x0400015A
    System.Text.StringBuilder _Buffer;
    // 0x0400015B
    System.Collections.Generic.List<char> _OpenedTags;
    // 0x06000336  slot 5  RVA 0x03DEABF0
    public virtual void SetFrom(DG.Tweening.Core.TweenerCore<string, string, DG.Tweening.Plugins.Options.StringOptions> t, bool isRelative);
    // 0x06000337  slot 6  RVA 0x03DEAC7C
    public virtual void SetFrom(DG.Tweening.Core.TweenerCore<string, string, DG.Tweening.Plugins.Options.StringOptions> t, string fromValue, bool setImmediately, bool isRelative);
    // 0x06000338  slot 4  RVA 0x03DEAD74
    public virtual void Reset(DG.Tweening.Core.TweenerCore<string, string, DG.Tweening.Plugins.Options.StringOptions> t);
    // 0x06000339  slot 7  RVA 0x03DEADCC
    public virtual string ConvertToStartValue(DG.Tweening.Core.TweenerCore<string, string, DG.Tweening.Plugins.Options.StringOptions> t, string value);
    // 0x0600033A  slot 8  RVA 0x03DEADD4
    public virtual void SetRelativeEndValue(DG.Tweening.Core.TweenerCore<string, string, DG.Tweening.Plugins.Options.StringOptions> t);
    // 0x0600033B  slot 9  RVA 0x03DEADD8
    public virtual void SetChangeValue(DG.Tweening.Core.TweenerCore<string, string, DG.Tweening.Plugins.Options.StringOptions> t);
    // 0x0600033C  slot 10  RVA 0x03DEB05C
    public virtual float GetSpeedBasedDuration(DG.Tweening.Plugins.Options.StringOptions options, float unitsXSecond, string changeValue);
    // 0x0600033D  slot 11  RVA 0x03DEB09C
    public virtual void EvaluateAndApply(DG.Tweening.Plugins.Options.StringOptions options, DG.Tweening.Tween t, bool isRelative, DG.Tweening.Core.DOGetter<string> getter, DG.Tweening.Core.DOSetter<string> setter, float elapsed, string startValue, string changeValue, float duration, bool usingInversePosition, DG.Tweening.Core.Enums.UpdateNotice updateNotice);
    // 0x0600033E  slot 65535  RVA 0x03DEB5C0
    private System.Text.StringBuilder Append(string value, int startIndex, int length, bool richTextEnabled);
    // 0x0600033F  slot 65535  RVA 0x03DEBD00
    private char[] ScrambledCharsToUse(DG.Tweening.Plugins.Options.StringOptions options);
    // 0x06000340  slot 65535  RVA 0x03DEBF80
    public void .ctor();
    // 0x06000341  slot 65535  RVA 0x03DEBFCC
    private static void .cctor();
  }
}

namespace DG.Tweening.Plugins
{
  // token 0x02000082
  internal sealed interface StringPluginExtensions
  {
    // 0x0400015C
    char[] ScrambledCharsAll;
    // 0x0400015D
    char[] ScrambledCharsUppercase;
    // 0x0400015E
    char[] ScrambledCharsLowercase;
    // 0x0400015F
    char[] ScrambledCharsNumerals;
    // 0x04000160
    int _lastRndSeed;
    // 0x06000342  slot 65535  RVA 0x03DEC088
    private static void .cctor();
    // 0x06000343  slot 65535  RVA 0x03DEC20C
    internal static void ScrambleChars(char[] chars);
    // 0x06000344  slot 65535  RVA 0x03DEBE24
    internal static System.Text.StringBuilder AppendScrambledChars(System.Text.StringBuilder buffer, int length, char[] chars);
  }
}

namespace DG.Tweening.Plugins
{
  // token 0x02000083
  public class FloatPlugin : DG.Tweening.Plugins.Core.ABSTweenPlugin<float, float, DG.Tweening.Plugins.Options.FloatOptions>
  {
    // 0x06000345  slot 4  RVA 0x040AFF7C
    public virtual void Reset(DG.Tweening.Core.TweenerCore<float, float, DG.Tweening.Plugins.Options.FloatOptions> t);
    // 0x06000346  slot 5  RVA 0x040AFF80
    public virtual void SetFrom(DG.Tweening.Core.TweenerCore<float, float, DG.Tweening.Plugins.Options.FloatOptions> t, bool isRelative);
    // 0x06000347  slot 6  RVA 0x040B00D4
    public virtual void SetFrom(DG.Tweening.Core.TweenerCore<float, float, DG.Tweening.Plugins.Options.FloatOptions> t, float fromValue, bool setImmediately, bool isRelative);
    // 0x06000348  slot 7  RVA 0x040B025C
    public virtual float ConvertToStartValue(DG.Tweening.Core.TweenerCore<float, float, DG.Tweening.Plugins.Options.FloatOptions> t, float value);
    // 0x06000349  slot 8  RVA 0x040B0260
    public virtual void SetRelativeEndValue(DG.Tweening.Core.TweenerCore<float, float, DG.Tweening.Plugins.Options.FloatOptions> t);
    // 0x0600034A  slot 9  RVA 0x040B0284
    public virtual void SetChangeValue(DG.Tweening.Core.TweenerCore<float, float, DG.Tweening.Plugins.Options.FloatOptions> t);
    // 0x0600034B  slot 10  RVA 0x040B02A8
    public virtual float GetSpeedBasedDuration(DG.Tweening.Plugins.Options.FloatOptions options, float unitsXSecond, float changeValue);
    // 0x0600034C  slot 11  RVA 0x040B02BC
    public virtual void EvaluateAndApply(DG.Tweening.Plugins.Options.FloatOptions options, DG.Tweening.Tween t, bool isRelative, DG.Tweening.Core.DOGetter<float> getter, DG.Tweening.Core.DOSetter<float> setter, float elapsed, float startValue, float changeValue, float duration, bool usingInversePosition, DG.Tweening.Core.Enums.UpdateNotice updateNotice);
    // 0x0600034D  slot 65535  RVA 0x040B04A0
    public void .ctor();
  }
}

namespace DG.Tweening.Plugins
{
  // token 0x02000084
  public class Vector3Plugin : DG.Tweening.Plugins.Core.ABSTweenPlugin<UnityEngine.Vector3, UnityEngine.Vector3, DG.Tweening.Plugins.Options.VectorOptions>
  {
    // 0x0600034E  slot 4  RVA 0x04E9B448
    public virtual void Reset(DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3, DG.Tweening.Plugins.Options.VectorOptions> t);
    // 0x0600034F  slot 5  RVA 0x04E9B44C
    public virtual void SetFrom(DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3, DG.Tweening.Plugins.Options.VectorOptions> t, bool isRelative);
    // 0x06000350  slot 6  RVA 0x04E9B6F0
    public virtual void SetFrom(DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3, DG.Tweening.Plugins.Options.VectorOptions> t, UnityEngine.Vector3 fromValue, bool setImmediately, bool isRelative);
    // 0x06000351  slot 7  RVA 0x04E9BA10
    public virtual UnityEngine.Vector3 ConvertToStartValue(DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3, DG.Tweening.Plugins.Options.VectorOptions> t, UnityEngine.Vector3 value);
    // 0x06000352  slot 8  RVA 0x04E9BA14
    public virtual void SetRelativeEndValue(DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3, DG.Tweening.Plugins.Options.VectorOptions> t);
    // 0x06000353  slot 9  RVA 0x04E9BA4C
    public virtual void SetChangeValue(DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3, DG.Tweening.Plugins.Options.VectorOptions> t);
    // 0x06000354  slot 10  RVA 0x04E9BAF0
    public virtual float GetSpeedBasedDuration(DG.Tweening.Plugins.Options.VectorOptions options, float unitsXSecond, UnityEngine.Vector3 changeValue);
    // 0x06000355  slot 11  RVA 0x04E9BB2C
    public virtual void EvaluateAndApply(DG.Tweening.Plugins.Options.VectorOptions options, DG.Tweening.Tween t, bool isRelative, DG.Tweening.Core.DOGetter<UnityEngine.Vector3> getter, DG.Tweening.Core.DOSetter<UnityEngine.Vector3> setter, float elapsed, UnityEngine.Vector3 startValue, UnityEngine.Vector3 changeValue, float duration, bool usingInversePosition, DG.Tweening.Core.Enums.UpdateNotice updateNotice);
    // 0x06000356  slot 65535  RVA 0x04E9C0F4
    public void .ctor();
  }
}

namespace DG.Tweening.Plugins.Options
{
  // token 0x02000085
  public interface IPlugOptions
  {
    // 0x06000357  slot 0  no body
    public virtual void Reset();
  }
}

namespace DG.Tweening.Plugins.Options
{
  // token 0x02000086
  public sealed enum OrientType
  {
    // 0x04000161
    int value__;
    // 0x04000162
    DG.Tweening.Plugins.Options.OrientType None;
    // 0x04000163
    DG.Tweening.Plugins.Options.OrientType ToPath;
    // 0x04000164
    DG.Tweening.Plugins.Options.OrientType LookAtTransform;
    // 0x04000165
    DG.Tweening.Plugins.Options.OrientType LookAtPosition;
  }
}

namespace DG.Tweening.Plugins.Options
{
  // token 0x02000087
  public sealed struct PathOptions
  {
    // 0x04000166
    DG.Tweening.PathMode mode;
    // 0x04000167
    DG.Tweening.Plugins.Options.OrientType orientType;
    // 0x04000168
    DG.Tweening.AxisConstraint lockPositionAxis;
    // 0x04000169
    DG.Tweening.AxisConstraint lockRotationAxis;
    // 0x0400016A
    bool isClosedPath;
    // 0x0400016B
    UnityEngine.Vector3 lookAtPosition;
    // 0x0400016C
    UnityEngine.Transform lookAtTransform;
    // 0x0400016D
    float lookAhead;
    // 0x0400016E
    bool hasCustomForwardDirection;
    // 0x0400016F
    UnityEngine.Quaternion forward;
    // 0x04000170
    bool useLocalPosition;
    // 0x04000171
    UnityEngine.Transform parent;
    // 0x04000172
    bool isRigidbody;
    // 0x04000173
    bool isRigidbody2D;
    // 0x04000174
    bool stableZRotation;
    // 0x04000175
    UnityEngine.Quaternion startupRot;
    // 0x04000176
    float startupZRot;
    // 0x04000177
    bool addedExtraStartWp;
    // 0x04000178
    bool addedExtraEndWp;
    // 0x06000358  slot 4  RVA 0x040B244C
    public virtual sealed void Reset();
  }
}

namespace DG.Tweening.Plugins.Options
{
  // token 0x02000088
  public sealed struct QuaternionOptions
  {
    // 0x04000179
    DG.Tweening.RotateMode rotateMode;
    // 0x0400017A
    DG.Tweening.AxisConstraint axisConstraint;
    // 0x0400017B
    UnityEngine.Vector3 up;
    // 0x0400017C
    bool dynamicLookAt;
    // 0x0400017D
    UnityEngine.Vector3 dynamicLookAtWorldPosition;
    // 0x06000359  slot 4  RVA 0x040B3A50
    public virtual sealed void Reset();
  }
}

namespace DG.Tweening.Plugins.Options
{
  // token 0x02000089
  public sealed struct UintOptions
  {
    // 0x0400017E
    bool isNegativeChangeValue;
    // 0x0600035A  slot 4  RVA 0x04E99608
    public virtual sealed void Reset();
  }
}

namespace DG.Tweening.Plugins.Options
{
  // token 0x0200008A
  public sealed struct Vector3ArrayOptions
  {
    // 0x0400017F
    DG.Tweening.AxisConstraint axisConstraint;
    // 0x04000180
    bool snapping;
    // 0x04000181
    float[] durations;
    // 0x0600035B  slot 4  RVA 0x04E9A7CC
    public virtual sealed void Reset();
  }
}

namespace DG.Tweening.Plugins.Options
{
  // token 0x0200008B
  public sealed struct NoOptions
  {
    // 0x0600035C  slot 4  RVA 0x040B1010
    public virtual sealed void Reset();
  }
}

namespace DG.Tweening.Plugins.Options
{
  // token 0x0200008C
  public sealed struct ColorOptions
  {
    // 0x04000182
    bool alphaOnly;
    // 0x0600035D  slot 4  RVA 0x040A43FC
    public virtual sealed void Reset();
  }
}

namespace DG.Tweening.Plugins.Options
{
  // token 0x0200008D
  public sealed struct FloatOptions
  {
    // 0x04000183
    bool snapping;
    // 0x0600035E  slot 4  RVA 0x040AFF74
    public virtual sealed void Reset();
  }
}

namespace DG.Tweening.Plugins.Options
{
  // token 0x0200008E
  public sealed struct RectOptions
  {
    // 0x04000184
    bool snapping;
    // 0x0600035F  slot 4  RVA 0x040B5464
    public virtual sealed void Reset();
  }
}

namespace DG.Tweening.Plugins.Options
{
  // token 0x0200008F
  public sealed struct StringOptions
  {
    // 0x04000185
    bool richTextEnabled;
    // 0x04000186
    DG.Tweening.ScrambleMode scrambleMode;
    // 0x04000187
    char[] scrambledChars;
    // 0x04000188
    int startValueStrippedLength;
    // 0x04000189
    int changeValueStrippedLength;
    // 0x06000360  slot 4  RVA 0x03DEABDC
    public virtual sealed void Reset();
  }
}

namespace DG.Tweening.Plugins.Options
{
  // token 0x02000090
  public sealed struct VectorOptions
  {
    // 0x0400018A
    DG.Tweening.AxisConstraint axisConstraint;
    // 0x0400018B
    bool snapping;
    // 0x06000361  slot 4  RVA 0x04E9D32C
    public virtual sealed void Reset();
  }
}

namespace DG.Tweening.Plugins.Core
{
  // token 0x02000091
  public interface ITPlugin`4
  {
  }
}

namespace DG.Tweening.Plugins.Core
{
  // token 0x02000092
  internal sealed interface SpecialPluginsUtils
  {
    // 0x06000362  slot 65535  RVA 0x03DEA73C
    internal static bool SetLookAt(DG.Tweening.Core.TweenerCore<UnityEngine.Quaternion, UnityEngine.Vector3, DG.Tweening.Plugins.Options.QuaternionOptions> t);
    // 0x06000363  slot 65535  RVA 0x03DEA860
    internal static bool SetPunch(DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3[], DG.Tweening.Plugins.Options.Vector3ArrayOptions> t);
    // 0x06000364  slot 65535  RVA 0x03DEA9C8
    internal static bool SetShake(DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3[], DG.Tweening.Plugins.Options.Vector3ArrayOptions> t);
    // 0x06000365  slot 65535  RVA 0x03DEAA04
    internal static bool SetCameraShakePosition(DG.Tweening.Core.TweenerCore<UnityEngine.Vector3, UnityEngine.Vector3[], DG.Tweening.Plugins.Options.Vector3ArrayOptions> t);
  }
}

namespace DG.Tweening.Plugins.Core
{
  // token 0x02000093
  public interface IPlugSetter`4
  {
    // 0x06000366  slot 0  no body
    public virtual DG.Tweening.Core.DOGetter<T1> Getter();
    // 0x06000367  slot 1  no body
    public virtual DG.Tweening.Core.DOSetter<T1> Setter();
    // 0x06000368  slot 2  no body
    public virtual T2 EndValue();
    // 0x06000369  slot 3  no body
    public virtual TPlugOptions GetOptions();
  }
}

namespace DG.Tweening.Plugins.Core
{
  // token 0x02000094
  public interface ITweenPlugin
  {
  }
}

namespace DG.Tweening.Plugins.Core
{
  // token 0x02000095
  public interface ABSTweenPlugin`3
  {
    // 0x0600036A  slot 4  no body
    public virtual void Reset(DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> t);
    // 0x0600036B  slot 5  no body
    public virtual void SetFrom(DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> t, bool isRelative);
    // 0x0600036C  slot 6  no body
    public virtual void SetFrom(DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> t, T2 fromValue, bool setImmediately, bool isRelative);
    // 0x0600036D  slot 7  no body
    public virtual T2 ConvertToStartValue(DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> t, T1 value);
    // 0x0600036E  slot 8  no body
    public virtual void SetRelativeEndValue(DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> t);
    // 0x0600036F  slot 9  no body
    public virtual void SetChangeValue(DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> t);
    // 0x06000370  slot 10  no body
    public virtual float GetSpeedBasedDuration(TPlugOptions options, float unitsXSecond, T2 changeValue);
    // 0x06000371  slot 11  no body
    public virtual void EvaluateAndApply(TPlugOptions options, DG.Tweening.Tween t, bool isRelative, DG.Tweening.Core.DOGetter<T1> getter, DG.Tweening.Core.DOSetter<T1> setter, float elapsed, T2 startValue, T2 changeValue, float duration, bool usingInversePosition, DG.Tweening.Core.Enums.UpdateNotice updateNotice);
    // 0x06000372  slot 65535  no body
    protected void .ctor();
  }
}

namespace DG.Tweening.Plugins.Core
{
  // token 0x02000096
  internal sealed interface PluginsManager
  {
    // 0x0400018C
    DG.Tweening.Plugins.Core.ITweenPlugin _floatPlugin;
    // 0x0400018D
    DG.Tweening.Plugins.Core.ITweenPlugin _doublePlugin;
    // 0x0400018E
    DG.Tweening.Plugins.Core.ITweenPlugin _intPlugin;
    // 0x0400018F
    DG.Tweening.Plugins.Core.ITweenPlugin _uintPlugin;
    // 0x04000190
    DG.Tweening.Plugins.Core.ITweenPlugin _longPlugin;
    // 0x04000191
    DG.Tweening.Plugins.Core.ITweenPlugin _ulongPlugin;
    // 0x04000192
    DG.Tweening.Plugins.Core.ITweenPlugin _vector2Plugin;
    // 0x04000193
    DG.Tweening.Plugins.Core.ITweenPlugin _vector3Plugin;
    // 0x04000194
    DG.Tweening.Plugins.Core.ITweenPlugin _vector4Plugin;
    // 0x04000195
    DG.Tweening.Plugins.Core.ITweenPlugin _quaternionPlugin;
    // 0x04000196
    DG.Tweening.Plugins.Core.ITweenPlugin _colorPlugin;
    // 0x04000197
    DG.Tweening.Plugins.Core.ITweenPlugin _rectPlugin;
    // 0x04000198
    DG.Tweening.Plugins.Core.ITweenPlugin _rectOffsetPlugin;
    // 0x04000199
    DG.Tweening.Plugins.Core.ITweenPlugin _stringPlugin;
    // 0x0400019A
    DG.Tweening.Plugins.Core.ITweenPlugin _vector3ArrayPlugin;
    // 0x0400019B
    DG.Tweening.Plugins.Core.ITweenPlugin _color2Plugin;
    // 0x0400019C
    int _MaxCustomPlugins;
    // 0x0400019D
    System.Collections.Generic.Dictionary<System.Type, DG.Tweening.Plugins.Core.ITweenPlugin> _customPlugins;
    // 0x06000373  slot 65535  no body
    internal static DG.Tweening.Plugins.Core.ABSTweenPlugin<T1, T2, TPlugOptions> GetDefaultPlugin();
    // 0x06000374  slot 65535  no body
    public static DG.Tweening.Plugins.Core.ABSTweenPlugin<T1, T2, TPlugOptions> GetCustomPlugin();
    // 0x06000375  slot 65535  RVA 0x040A6A8C
    internal static void PurgeAll();
  }
}

namespace DG.Tweening.Plugins.Core.PathCore
{
  // token 0x02000097
  internal class CubicBezierDecoder : DG.Tweening.Plugins.Core.PathCore.ABSPathDecoder
  {
    // 0x0400019E
    DG.Tweening.Plugins.Core.PathCore.ControlPoint[] _PartialControlPs;
    // 0x0400019F
    UnityEngine.Vector3[] _PartialWps;
    // 0x06000376  slot 6  RVA 0x040A4C44
    internal abstract int get_minInputWaypoints();
    // 0x06000377  slot 4  RVA 0x040A4C4C
    internal abstract void FinalizePath(DG.Tweening.Plugins.Core.PathCore.Path p, UnityEngine.Vector3[] wps, bool isClosedPath);
    // 0x06000378  slot 5  RVA 0x040A54F4
    internal abstract UnityEngine.Vector3 GetPoint(float perc, UnityEngine.Vector3[] wps, DG.Tweening.Plugins.Core.PathCore.Path p, DG.Tweening.Plugins.Core.PathCore.ControlPoint[] controlPoints);
    // 0x06000379  slot 65535  RVA 0x040A5044
    internal void SetTimeToLengthTables(DG.Tweening.Plugins.Core.PathCore.Path p, int subdivisions);
    // 0x0600037A  slot 65535  RVA 0x040A51FC
    internal void SetWaypointsLengths(DG.Tweening.Plugins.Core.PathCore.Path p, int subdivisions);
    // 0x0600037B  slot 65535  RVA 0x040A569C
    public void .ctor();
    // 0x0600037C  slot 65535  RVA 0x040A56A4
    private static void .cctor();
    // 0x1700000A
    public T minInputWaypoints { get; set; }
  }
}

namespace DG.Tweening.Plugins.Core.PathCore
{
  // token 0x02000098
  public sealed struct ControlPoint
  {
    // 0x040001A0
    UnityEngine.Vector3 a;
    // 0x040001A1
    UnityEngine.Vector3 b;
    // 0x0600037D  slot 65535  RVA 0x040A1CF0
    public void .ctor(UnityEngine.Vector3 a, UnityEngine.Vector3 b);
    // 0x0600037E  slot 65535  RVA 0x040A4A64
    public static DG.Tweening.Plugins.Core.PathCore.ControlPoint op_Addition(DG.Tweening.Plugins.Core.PathCore.ControlPoint cp, UnityEngine.Vector3 v);
    // 0x0600037F  slot 3  RVA 0x040A4A94
    public virtual string ToString();
  }
}

namespace DG.Tweening.Plugins.Core.PathCore
{
  // token 0x02000099
  internal interface ABSPathDecoder
  {
    // 0x06000380  slot 4  no body
    internal abstract void FinalizePath(DG.Tweening.Plugins.Core.PathCore.Path p, UnityEngine.Vector3[] wps, bool isClosedPath);
    // 0x06000381  slot 5  no body
    internal abstract UnityEngine.Vector3 GetPoint(float perc, UnityEngine.Vector3[] wps, DG.Tweening.Plugins.Core.PathCore.Path p, DG.Tweening.Plugins.Core.PathCore.ControlPoint[] controlPoints);
    // 0x06000382  slot 6  no body
    internal abstract int get_minInputWaypoints();
    // 0x06000383  slot 65535  RVA 0x040A1980
    protected void .ctor();
    // 0x1700000B
    public T minInputWaypoints { get; set; }
  }
}

namespace DG.Tweening.Plugins.Core.PathCore
{
  // token 0x0200009A
  internal class CatmullRomDecoder : DG.Tweening.Plugins.Core.PathCore.ABSPathDecoder
  {
    // 0x040001A2
    DG.Tweening.Plugins.Core.PathCore.ControlPoint[] _PartialControlPs;
    // 0x040001A3
    UnityEngine.Vector3[] _PartialWps;
    // 0x06000384  slot 6  RVA 0x040A1AC8
    internal abstract int get_minInputWaypoints();
    // 0x06000385  slot 4  RVA 0x040A1AD0
    internal abstract void FinalizePath(DG.Tweening.Plugins.Core.PathCore.Path p, UnityEngine.Vector3[] wps, bool isClosedPath);
    // 0x06000386  slot 5  RVA 0x040A2278
    internal abstract UnityEngine.Vector3 GetPoint(float perc, UnityEngine.Vector3[] wps, DG.Tweening.Plugins.Core.PathCore.Path p, DG.Tweening.Plugins.Core.PathCore.ControlPoint[] controlPoints);
    // 0x06000387  slot 65535  RVA 0x040A1D00
    internal void SetTimeToLengthTables(DG.Tweening.Plugins.Core.PathCore.Path p, int subdivisions);
    // 0x06000388  slot 65535  RVA 0x040A1EB8
    internal void SetWaypointsLengths(DG.Tweening.Plugins.Core.PathCore.Path p, int subdivisions);
    // 0x06000389  slot 65535  RVA 0x040A2504
    public void .ctor();
    // 0x0600038A  slot 65535  RVA 0x040A250C
    private static void .cctor();
    // 0x1700000C
    public T minInputWaypoints { get; set; }
  }
}

namespace DG.Tweening.Plugins.Core.PathCore
{
  // token 0x0200009B
  internal class LinearDecoder : DG.Tweening.Plugins.Core.PathCore.ABSPathDecoder
  {
    // 0x0600038B  slot 6  RVA 0x040B08E8
    internal abstract int get_minInputWaypoints();
    // 0x0600038C  slot 4  RVA 0x040B08F0
    internal abstract void FinalizePath(DG.Tweening.Plugins.Core.PathCore.Path p, UnityEngine.Vector3[] wps, bool isClosedPath);
    // 0x0600038D  slot 5  RVA 0x040B0ADC
    internal abstract UnityEngine.Vector3 GetPoint(float perc, UnityEngine.Vector3[] wps, DG.Tweening.Plugins.Core.PathCore.Path p, DG.Tweening.Plugins.Core.PathCore.ControlPoint[] controlPoints);
    // 0x0600038E  slot 65535  RVA 0x040B0920
    internal void SetTimeToLengthTables(DG.Tweening.Plugins.Core.PathCore.Path p, int subdivisions);
    // 0x0600038F  slot 65535  RVA 0x040B0C0C
    internal void SetWaypointsLengths(DG.Tweening.Plugins.Core.PathCore.Path p, int subdivisions);
    // 0x06000390  slot 65535  RVA 0x040B0C10
    public void .ctor();
    // 0x1700000D
    public T minInputWaypoints { get; set; }
  }
}

namespace DG.Tweening.Plugins.Core.PathCore
{
  // token 0x0200009C
  public class Path
  {
    // 0x040001A4
    DG.Tweening.Plugins.Core.PathCore.CatmullRomDecoder _catmullRomDecoder;
    // 0x040001A5
    DG.Tweening.Plugins.Core.PathCore.LinearDecoder _linearDecoder;
    // 0x040001A6
    DG.Tweening.Plugins.Core.PathCore.CubicBezierDecoder _cubicBezierDecoder;
    // 0x040001A7
    float[] wpLengths;
    // 0x040001A8
    UnityEngine.Vector3[] wps;
    // 0x040001A9
    DG.Tweening.PathType type;
    // 0x040001AA
    int subdivisionsXSegment;
    // 0x040001AB
    int subdivisions;
    // 0x040001AC
    DG.Tweening.Plugins.Core.PathCore.ControlPoint[] controlPoints;
    // 0x040001AD
    float length;
    // 0x040001AE
    bool isFinalized;
    // 0x040001AF
    float[] timesTable;
    // 0x040001B0
    float[] lengthsTable;
    // 0x040001B1
    int linearWPIndex;
    // 0x040001B2
    bool addedExtraStartWp;
    // 0x040001B3
    bool addedExtraEndWp;
    // 0x040001B4
    DG.Tweening.Plugins.Options.PathOptions plugOptions;
    // 0x040001B5
    DG.Tweening.Plugins.Core.PathCore.Path _incrementalClone;
    // 0x040001B6
    int _incrementalIndex;
    // 0x040001B7
    DG.Tweening.Plugins.Core.PathCore.ABSPathDecoder _decoder;
    // 0x040001B8
    bool _changed;
    // 0x040001B9
    UnityEngine.Vector3[] nonLinearDrawWps;
    // 0x040001BA
    UnityEngine.Vector3 targetPosition;
    // 0x040001BB
    System.Nullable<UnityEngine.Vector3> lookAtPosition;
    // 0x040001BC
    UnityEngine.Color gizmoColor;
    // 0x06000391  slot 65535  RVA 0x040B1014
    internal int get_minInputWaypoints();
    // 0x06000392  slot 65535  RVA 0x040B1034
    public void .ctor(DG.Tweening.PathType type, UnityEngine.Vector3[] waypoints, int subdivisionsXSegment, System.Nullable<UnityEngine.Color> gizmoColor);
    // 0x06000393  slot 65535  RVA 0x040B144C
    internal void .ctor();
    // 0x06000394  slot 65535  RVA 0x040B14B4
    internal void FinalizePath(bool isClosedPath, DG.Tweening.AxisConstraint lockPositionAxes, UnityEngine.Vector3 currTargetVal);
    // 0x06000395  slot 65535  RVA 0x040B156C
    internal UnityEngine.Vector3 GetPoint(float perc, bool convertToConstantPerc);
    // 0x06000396  slot 65535  RVA 0x040B15B4
    internal float ConvertToConstantPathPerc(float perc);
    // 0x06000397  slot 65535  RVA 0x040B16D8
    internal int GetWaypointIndexFromPerc(float perc, bool isMovingForward);
    // 0x06000398  slot 65535  RVA 0x040B1784
    internal static UnityEngine.Vector3[] GetDrawPoints(DG.Tweening.Plugins.Core.PathCore.Path p, int drawSubdivisionsXSegment);
    // 0x06000399  slot 65535  RVA 0x040B1874
    internal static void RefreshNonLinearDrawWps(DG.Tweening.Plugins.Core.PathCore.Path p);
    // 0x0600039A  slot 65535  RVA 0x040B1978
    internal void Destroy();
    // 0x0600039B  slot 65535  RVA 0x040B1AA4
    internal DG.Tweening.Plugins.Core.PathCore.Path CloneIncremental(int loopIncrement);
    // 0x0600039C  slot 65535  RVA 0x040B1218
    internal void AssignWaypoints(UnityEngine.Vector3[] newWps, bool cloneWps);
    // 0x0600039D  slot 65535  RVA 0x040B1300
    internal void AssignDecoder(DG.Tweening.PathType pathType);
    // 0x0600039E  slot 65535  RVA 0x040B1F44
    internal void Draw();
    // 0x0600039F  slot 65535  RVA 0x040B1F48
    private static void Draw(DG.Tweening.Plugins.Core.PathCore.Path p);
    // 0x060003A0  slot 65535  RVA 0x040B237C
    private static UnityEngine.Vector3 ConvertToDrawPoint(UnityEngine.Vector3 wp, DG.Tweening.Plugins.Options.PathOptions plugOptions);
    // 0x1700000E
    public T minInputWaypoints { get; set; }
  }
}

namespace DG.Tweening.CustomPlugins
{
  // token 0x0200009D
  public class PureQuaternionPlugin : DG.Tweening.Plugins.Core.ABSTweenPlugin<UnityEngine.Quaternion, UnityEngine.Quaternion, DG.Tweening.Plugins.Options.NoOptions>
  {
    // 0x040001BD
    DG.Tweening.CustomPlugins.PureQuaternionPlugin _plug;
    // 0x060003A1  slot 65535  RVA 0x040B354C
    public static DG.Tweening.CustomPlugins.PureQuaternionPlugin Plug();
    // 0x060003A2  slot 4  RVA 0x040B3610
    public virtual void Reset(DG.Tweening.Core.TweenerCore<UnityEngine.Quaternion, UnityEngine.Quaternion, DG.Tweening.Plugins.Options.NoOptions> t);
    // 0x060003A3  slot 5  RVA 0x040B3614
    public virtual void SetFrom(DG.Tweening.Core.TweenerCore<UnityEngine.Quaternion, UnityEngine.Quaternion, DG.Tweening.Plugins.Options.NoOptions> t, bool isRelative);
    // 0x060003A4  slot 6  RVA 0x040B3718
    public virtual void SetFrom(DG.Tweening.Core.TweenerCore<UnityEngine.Quaternion, UnityEngine.Quaternion, DG.Tweening.Plugins.Options.NoOptions> t, UnityEngine.Quaternion fromValue, bool setImmediately, bool isRelative);
    // 0x060003A5  slot 7  RVA 0x040B3894
    public virtual UnityEngine.Quaternion ConvertToStartValue(DG.Tweening.Core.TweenerCore<UnityEngine.Quaternion, UnityEngine.Quaternion, DG.Tweening.Plugins.Options.NoOptions> t, UnityEngine.Quaternion value);
    // 0x060003A6  slot 8  RVA 0x040B3898
    public virtual void SetRelativeEndValue(DG.Tweening.Core.TweenerCore<UnityEngine.Quaternion, UnityEngine.Quaternion, DG.Tweening.Plugins.Options.NoOptions> t);
    // 0x060003A7  slot 9  RVA 0x040B38F4
    public virtual void SetChangeValue(DG.Tweening.Core.TweenerCore<UnityEngine.Quaternion, UnityEngine.Quaternion, DG.Tweening.Plugins.Options.NoOptions> t);
    // 0x060003A8  slot 10  RVA 0x040B3918
    public virtual float GetSpeedBasedDuration(DG.Tweening.Plugins.Options.NoOptions options, float unitsXSecond, UnityEngine.Quaternion changeValue);
    // 0x060003A9  slot 11  RVA 0x040B3968
    public virtual void EvaluateAndApply(DG.Tweening.Plugins.Options.NoOptions options, DG.Tweening.Tween t, bool isRelative, DG.Tweening.Core.DOGetter<UnityEngine.Quaternion> getter, DG.Tweening.Core.DOSetter<UnityEngine.Quaternion> setter, float elapsed, UnityEngine.Quaternion startValue, UnityEngine.Quaternion changeValue, float duration, bool usingInversePosition, DG.Tweening.Core.Enums.UpdateNotice updateNotice);
    // 0x060003AA  slot 65535  RVA 0x040B35C4
    public void .ctor();
  }
}

namespace DG.Tweening.Core
{
  // token 0x0200009E
  public interface ABSSequentiable
  {
    // 0x040001BE
    DG.Tweening.TweenType tweenType;
    // 0x040001BF
    float sequencedPosition;
    // 0x040001C0
    float sequencedEndPosition;
    // 0x040001C1
    DG.Tweening.TweenCallback onStart;
    // 0x060003AB  slot 65535  RVA 0x040A1988
    protected void .ctor();
  }
}

namespace DG.Tweening.Core
{
  // token 0x0200009F
  public sealed class DOGetter`1 : System.MulticastDelegate
  {
    // 0x060003AC  slot 65535  no body
    public void .ctor(object object, System.IntPtr method);
    // 0x060003AD  slot 13  no body
    public virtual T Invoke();
    // 0x060003AE  slot 14  no body
    public virtual System.IAsyncResult BeginInvoke(System.AsyncCallback callback, object object);
    // 0x060003AF  slot 15  no body
    public virtual T EndInvoke(System.IAsyncResult result);
  }
}

namespace DG.Tweening.Core
{
  // token 0x020000A0
  public sealed class DOSetter`1 : System.MulticastDelegate
  {
    // 0x060003B0  slot 65535  no body
    public void .ctor(object object, System.IntPtr method);
    // 0x060003B1  slot 13  no body
    public virtual void Invoke(T pNewValue);
    // 0x060003B2  slot 14  no body
    public virtual System.IAsyncResult BeginInvoke(T pNewValue, System.AsyncCallback callback, object object);
    // 0x060003B3  slot 15  no body
    public virtual void EndInvoke(System.IAsyncResult result);
  }
}

  // token 0x020000A2
  internal sealed interface Sequence
  {
    // 0x060003C7  slot 65535  RVA 0x04E9DE24
    public static void LogAddToNullSequence();
    // 0x060003C8  slot 65535  RVA 0x04E9DE70
    public static void LogAddToInactiveSequence();
    // 0x060003C9  slot 65535  RVA 0x04E9DEBC
    public static void LogAddToLockedSequence();
    // 0x060003CA  slot 65535  RVA 0x04E9DF08
    public static void LogAddNullTween();
    // 0x060003CB  slot 65535  RVA 0x04E9DF54
    public static void LogAddInactiveTween(DG.Tweening.Tween t);
    // 0x060003CC  slot 65535  RVA 0x04E9DFA4
    public static void LogAddAlreadySequencedTween(DG.Tweening.Tween t);
  }

namespace DG.Tweening.Core
{
  // token 0x020000A1
  public sealed interface Debugger
  {
    // 0x040001C2
    int _logPriority;
    // 0x040001C3
    string _LogPrefix;
    // 0x060003B4  slot 65535  RVA 0x040AD480
    public static int get_logPriority();
    // 0x060003B5  slot 65535  RVA 0x040A66A0
    public static void Log(object message);
    // 0x060003B6  slot 65535  RVA 0x040AA8A4
    public static void LogWarning(object message, DG.Tweening.Tween t);
    // 0x060003B7  slot 65535  RVA 0x040A8900
    public static void LogError(object message, DG.Tweening.Tween t);
    // 0x060003B8  slot 65535  RVA 0x040AD530
    public static void LogSafeModeCapturedError(object message, DG.Tweening.Tween t);
    // 0x060003B9  slot 65535  RVA 0x040ABAE4
    public static void LogReport(object message);
    // 0x060003BA  slot 65535  RVA 0x040ABC28
    public static void LogSafeModeReport(object message);
    // 0x060003BB  slot 65535  RVA 0x040AD7A8
    public static void LogInvalidTween(DG.Tweening.Tween t);
    // 0x060003BC  slot 65535  RVA 0x040AD7F0
    public static void LogNestedTween(DG.Tweening.Tween t);
    // 0x060003BD  slot 65535  RVA 0x040AD83C
    public static void LogNullTween(DG.Tweening.Tween t);
    // 0x060003BE  slot 65535  RVA 0x040AD884
    public static void LogNonPathTween(DG.Tweening.Tween t);
    // 0x060003BF  slot 65535  RVA 0x040AD8D0
    public static void LogMissingMaterialProperty(string propertyName);
    // 0x060003C0  slot 65535  RVA 0x040AD928
    public static void LogMissingMaterialProperty(int propertyId);
    // 0x060003C1  slot 65535  RVA 0x040AD9B4
    public static void LogRemoveActiveTweenError(string errorInfo, DG.Tweening.Tween t);
    // 0x060003C2  slot 65535  RVA 0x040ADA18
    public static void LogAddActiveTweenError(string errorInfo, DG.Tweening.Tween t);
    // 0x060003C3  slot 65535  RVA 0x040A5810
    public static void SetLogPriority(DG.Tweening.LogBehaviour logBehaviour);
    // 0x060003C4  slot 65535  RVA 0x040ADA7C
    public static bool ShouldLogSafeModeCapturedError();
    // 0x060003C5  slot 65535  RVA 0x040AD4CC
    private static string GetDebugDataMessage(DG.Tweening.Tween t);
    // 0x060003C6  slot 65535  RVA 0x040ADB28
    private static void AddDebugDataToMessage(string message, DG.Tweening.Tween t);
    // 0x1700000F
    public T logPriority { get; set; }
  }
}

  // token 0x020000A4
  private sealed class <WaitForCompletion>d__17
  {
    // 0x040001CB
    int <>1__state;
    // 0x040001CC
    object <>2__current;
    // 0x040001CD
    DG.Tweening.Tween t;
    // 0x060003E0  slot 65535  RVA 0x04E9D6F8
    public void .ctor(int <>1__state);
    // 0x060003E1  slot 5  RVA 0x04E9D724
    private virtual sealed void System.IDisposable.Dispose();
    // 0x060003E2  slot 6  RVA 0x04E9D728
    private virtual sealed bool MoveNext();
    // 0x060003E3  slot 4  RVA 0x04E9D77C
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x060003E4  slot 8  RVA 0x04E9D784
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060003E5  slot 7  RVA 0x04E9D7C4
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x17000010
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x17000011
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x020000A5
  private sealed class <WaitForRewind>d__18
  {
    // 0x040001CE
    int <>1__state;
    // 0x040001CF
    object <>2__current;
    // 0x040001D0
    DG.Tweening.Tween t;
    // 0x060003E6  slot 65535  RVA 0x04E9DA60
    public void .ctor(int <>1__state);
    // 0x060003E7  slot 5  RVA 0x04E9DA8C
    private virtual sealed void System.IDisposable.Dispose();
    // 0x060003E8  slot 6  RVA 0x04E9DA90
    private virtual sealed bool MoveNext();
    // 0x060003E9  slot 4  RVA 0x04E9DB00
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x060003EA  slot 8  RVA 0x04E9DB08
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060003EB  slot 7  RVA 0x04E9DB48
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x17000012
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x17000013
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x020000A6
  private sealed class <WaitForKill>d__19
  {
    // 0x040001D1
    int <>1__state;
    // 0x040001D2
    object <>2__current;
    // 0x040001D3
    DG.Tweening.Tween t;
    // 0x060003EC  slot 65535  RVA 0x04E9D8A8
    public void .ctor(int <>1__state);
    // 0x060003ED  slot 5  RVA 0x04E9D8D4
    private virtual sealed void System.IDisposable.Dispose();
    // 0x060003EE  slot 6  RVA 0x04E9D8D8
    private virtual sealed bool MoveNext();
    // 0x060003EF  slot 4  RVA 0x04E9D924
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x060003F0  slot 8  RVA 0x04E9D92C
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060003F1  slot 7  RVA 0x04E9D96C
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x17000014
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x17000015
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x020000A7
  private sealed class <WaitForElapsedLoops>d__20
  {
    // 0x040001D4
    int <>1__state;
    // 0x040001D5
    object <>2__current;
    // 0x040001D6
    DG.Tweening.Tween t;
    // 0x040001D7
    int elapsedLoops;
    // 0x060003F2  slot 65535  RVA 0x04E9D7CC
    public void .ctor(int <>1__state);
    // 0x060003F3  slot 5  RVA 0x04E9D7F8
    private virtual sealed void System.IDisposable.Dispose();
    // 0x060003F4  slot 6  RVA 0x04E9D7FC
    private virtual sealed bool MoveNext();
    // 0x060003F5  slot 4  RVA 0x04E9D858
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x060003F6  slot 8  RVA 0x04E9D860
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060003F7  slot 7  RVA 0x04E9D8A0
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x17000016
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x17000017
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x020000A8
  private sealed class <WaitForPosition>d__21
  {
    // 0x040001D8
    int <>1__state;
    // 0x040001D9
    object <>2__current;
    // 0x040001DA
    DG.Tweening.Tween t;
    // 0x040001DB
    float position;
    // 0x060003F8  slot 65535  RVA 0x04E9D974
    public void .ctor(int <>1__state);
    // 0x060003F9  slot 5  RVA 0x04E9D9A0
    private virtual sealed void System.IDisposable.Dispose();
    // 0x060003FA  slot 6  RVA 0x04E9D9A4
    private virtual sealed bool MoveNext();
    // 0x060003FB  slot 4  RVA 0x04E9DA10
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x060003FC  slot 8  RVA 0x04E9DA18
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060003FD  slot 7  RVA 0x04E9DA58
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x17000018
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x17000019
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x020000A9
  private sealed class <WaitForStart>d__22
  {
    // 0x040001DC
    int <>1__state;
    // 0x040001DD
    object <>2__current;
    // 0x040001DE
    DG.Tweening.Tween t;
    // 0x060003FE  slot 65535  RVA 0x04E9DB50
    public void .ctor(int <>1__state);
    // 0x060003FF  slot 5  RVA 0x04E9DB7C
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000400  slot 6  RVA 0x04E9DB80
    private virtual sealed bool MoveNext();
    // 0x06000401  slot 4  RVA 0x04E9DBD4
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x06000402  slot 8  RVA 0x04E9DBDC
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000403  slot 7  RVA 0x04E9DC1C
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x1700001A
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x1700001B
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace DG.Tweening.Core
{
  // token 0x020000A3
  public class DOTweenComponent : UnityEngine.MonoBehaviour
  {
    // 0x040001C4
    int inspectorUpdater;
    // 0x040001C5
    float _unscaledTime;
    // 0x040001C6
    float _unscaledDeltaTime;
    // 0x040001C7
    bool _paused;
    // 0x040001C8
    float _pausedTime;
    // 0x040001C9
    bool _isQuitting;
    // 0x040001CA
    bool _duplicateToDestroy;
    // 0x060003CD  slot 65535  RVA 0x040AA66C
    private void Awake();
    // 0x060003CE  slot 65535  RVA 0x040AAD24
    private void Start();
    // 0x060003CF  slot 65535  RVA 0x040AAE24
    private void Update();
    // 0x060003D0  slot 65535  RVA 0x040AB1A8
    private void LateUpdate();
    // 0x060003D1  slot 65535  RVA 0x040AB2E8
    private void FixedUpdate();
    // 0x060003D2  slot 65535  RVA 0x040AB488
    private void OnDrawGizmos();
    // 0x060003D3  slot 65535  RVA 0x040AB5F0
    private void OnDestroy();
    // 0x060003D4  slot 65535  RVA 0x040ABD6C
    public void OnApplicationPause(bool pauseStatus);
    // 0x060003D5  slot 65535  RVA 0x040ABDD4
    private void OnApplicationQuit();
    // 0x060003D6  slot 4  RVA 0x040ABE3C
    public virtual sealed DG.Tweening.IDOTweenInit SetCapacity(int tweenersCapacity, int sequencesCapacity);
    // 0x060003D7  slot 65535  RVA 0x040ABEBC
    internal System.Collections.IEnumerator WaitForCompletion(DG.Tweening.Tween t);
    // 0x060003D8  slot 65535  RVA 0x040ABF28
    internal System.Collections.IEnumerator WaitForRewind(DG.Tweening.Tween t);
    // 0x060003D9  slot 65535  RVA 0x040ABF94
    internal System.Collections.IEnumerator WaitForKill(DG.Tweening.Tween t);
    // 0x060003DA  slot 65535  RVA 0x040AC000
    internal System.Collections.IEnumerator WaitForElapsedLoops(DG.Tweening.Tween t, int elapsedLoops);
    // 0x060003DB  slot 65535  RVA 0x040AC07C
    internal System.Collections.IEnumerator WaitForPosition(DG.Tweening.Tween t, float position);
    // 0x060003DC  slot 65535  RVA 0x040AC0F8
    internal System.Collections.IEnumerator WaitForStart(DG.Tweening.Tween t);
    // 0x060003DD  slot 65535  RVA 0x040A6538
    internal static void Create();
    // 0x060003DE  slot 65535  RVA 0x040A6B7C
    internal static void DestroyInstance();
    // 0x060003DF  slot 65535  RVA 0x040AC164
    public void .ctor();
  }
}

  // token 0x020000AB
  public sealed enum SettingsLocation
  {
    // 0x040001FB
    int value__;
    // 0x040001FC
    SettingsLocation AssetsDirectory;
    // 0x040001FD
    SettingsLocation DOTweenDirectory;
    // 0x040001FE
    SettingsLocation DemigiantDirectory;
  }

  // token 0x020000AC
  public class SafeModeOptions
  {
    // 0x040001FF
    DG.Tweening.Core.Enums.SafeModeLogBehaviour logBehaviour;
    // 0x04000200
    DG.Tweening.Core.Enums.NestedTweenFailureBehaviour nestedTweenFailureBehaviour;
    // 0x06000405  slot 65535  RVA 0x04E9DC3C
    public void .ctor();
  }

  // token 0x020000AD
  public class ModulesSetup
  {
    // 0x04000201
    bool showPanel;
    // 0x04000202
    bool audioEnabled;
    // 0x04000203
    bool physicsEnabled;
    // 0x04000204
    bool physics2DEnabled;
    // 0x04000205
    bool spriteEnabled;
    // 0x04000206
    bool uiEnabled;
    // 0x04000207
    bool textMeshProEnabled;
    // 0x04000208
    bool tk2DEnabled;
    // 0x04000209
    bool deAudioEnabled;
    // 0x0400020A
    bool deUnityExtendedEnabled;
    // 0x0400020B
    bool epoOutlineEnabled;
    // 0x06000406  slot 65535  RVA 0x04E9DC24
    public void .ctor();
  }

namespace DG.Tweening.Core
{
  // token 0x020000AA
  public class DOTweenSettings : UnityEngine.ScriptableObject
  {
    // 0x040001DF
    string AssetName;
    // 0x040001E0
    string AssetFullFilename;
    // 0x040001E1
    bool useSafeMode;
    // 0x040001E2
    SafeModeOptions safeModeOptions;
    // 0x040001E3
    float timeScale;
    // 0x040001E4
    bool useSmoothDeltaTime;
    // 0x040001E5
    float maxSmoothUnscaledTime;
    // 0x040001E6
    DG.Tweening.Core.Enums.RewindCallbackMode rewindCallbackMode;
    // 0x040001E7
    bool showUnityEditorReport;
    // 0x040001E8
    DG.Tweening.LogBehaviour logBehaviour;
    // 0x040001E9
    bool drawGizmos;
    // 0x040001EA
    bool defaultRecyclable;
    // 0x040001EB
    DG.Tweening.AutoPlay defaultAutoPlay;
    // 0x040001EC
    DG.Tweening.UpdateType defaultUpdateType;
    // 0x040001ED
    bool defaultTimeScaleIndependent;
    // 0x040001EE
    DG.Tweening.Ease defaultEaseType;
    // 0x040001EF
    float defaultEaseOvershootOrAmplitude;
    // 0x040001F0
    float defaultEasePeriod;
    // 0x040001F1
    bool defaultAutoKill;
    // 0x040001F2
    DG.Tweening.LoopType defaultLoopType;
    // 0x040001F3
    bool debugMode;
    // 0x040001F4
    bool debugStoreTargetId;
    // 0x040001F5
    bool showPreviewPanel;
    // 0x040001F6
    SettingsLocation storeSettingsLocation;
    // 0x040001F7
    ModulesSetup modules;
    // 0x040001F8
    bool createASMDEF;
    // 0x040001F9
    bool showPlayingTweens;
    // 0x040001FA
    bool showPausedTweens;
    // 0x06000404  slot 65535  RVA 0x040AC3D8
    public void .ctor();
  }
}

namespace DG.Tweening.Core
{
  // token 0x020000AE
  public sealed interface Extensions
  {
    // 0x06000407  slot 65535  no body
    public static T SetSpecialStartupMode(T t, DG.Tweening.Core.Enums.SpecialStartupMode mode);
    // 0x06000408  slot 65535  no body
    public static DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> Blendable(DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> t);
    // 0x06000409  slot 65535  no body
    public static DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> NoFrom(DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> t);
  }
}

namespace DG.Tweening.Core
{
  // token 0x020000AF
  public sealed interface DOTweenExternalCommand
  {
    // 0x0400020C
    System.Action<DG.Tweening.Plugins.Options.PathOptions, DG.Tweening.Tween, UnityEngine.Quaternion, UnityEngine.Transform> SetOrientationOnPath;
    // 0x0600040A  slot 65535  RVA 0x040AC16C
    public static void add_SetOrientationOnPath(System.Action<DG.Tweening.Plugins.Options.PathOptions, DG.Tweening.Tween, UnityEngine.Quaternion, UnityEngine.Transform> value);
    // 0x0600040B  slot 65535  RVA 0x040AC228
    public static void remove_SetOrientationOnPath(System.Action<DG.Tweening.Plugins.Options.PathOptions, DG.Tweening.Tween, UnityEngine.Quaternion, UnityEngine.Transform> value);
    // 0x0600040C  slot 65535  RVA 0x040AC2E4
    internal static void Dispatch_SetOrientationOnPath(DG.Tweening.Plugins.Options.PathOptions options, DG.Tweening.Tween t, UnityEngine.Quaternion newRot, UnityEngine.Transform trans);
    // 0x14000001
    public event System.Action<DG.Tweening.Plugins.Options.PathOptions, DG.Tweening.Tween, UnityEngine.Quaternion, UnityEngine.Transform> SetOrientationOnPath;
  }
}

  // token 0x020000B1
  internal sealed enum SafeModeReportType
  {
    // 0x04000211
    int value__;
    // 0x04000212
    SafeModeReportType Unset;
    // 0x04000213
    SafeModeReportType TargetOrFieldMissing;
    // 0x04000214
    SafeModeReportType Callback;
    // 0x04000215
    SafeModeReportType StartupFailure;
  }

namespace DG.Tweening.Core
{
  // token 0x020000B0
  internal sealed struct SafeModeReport
  {
    // 0x0400020D
    int <totMissingTargetOrFieldErrors>k__BackingField;
    // 0x0400020E
    int <totCallbackErrors>k__BackingField;
    // 0x0400020F
    int <totStartupErrors>k__BackingField;
    // 0x04000210
    int <totUnsetErrors>k__BackingField;
    // 0x0600040D  slot 65535  RVA 0x03DDDC68
    public int get_totMissingTargetOrFieldErrors();
    // 0x0600040E  slot 65535  RVA 0x03DDDC70
    private void set_totMissingTargetOrFieldErrors(int value);
    // 0x0600040F  slot 65535  RVA 0x03DDDC78
    public int get_totCallbackErrors();
    // 0x06000410  slot 65535  RVA 0x03DDDC80
    private void set_totCallbackErrors(int value);
    // 0x06000411  slot 65535  RVA 0x03DDDC88
    public int get_totStartupErrors();
    // 0x06000412  slot 65535  RVA 0x03DDDC90
    private void set_totStartupErrors(int value);
    // 0x06000413  slot 65535  RVA 0x03DDDC98
    public int get_totUnsetErrors();
    // 0x06000414  slot 65535  RVA 0x03DDDCA0
    private void set_totUnsetErrors(int value);
    // 0x06000415  slot 65535  RVA 0x03DDDCA8
    public void Add(SafeModeReportType type);
    // 0x06000416  slot 65535  RVA 0x03DDDCE4
    public int GetTotErrors();
    // 0x1700001C
    public T totMissingTargetOrFieldErrors { get; set; }
    // 0x1700001D
    public T totCallbackErrors { get; set; }
    // 0x1700001E
    public T totStartupErrors { get; set; }
    // 0x1700001F
    public T totUnsetErrors { get; set; }
  }
}

namespace DG.Tweening.Core
{
  // token 0x020000B2
  internal class SequenceCallback : DG.Tweening.Core.ABSSequentiable
  {
    // 0x06000417  slot 65535  RVA 0x03DDE288
    public void .ctor(float sequencedPosition, DG.Tweening.TweenCallback callback);
  }
}

namespace DG.Tweening.Core
{
  // token 0x020000B3
  internal class TweenLink
  {
    // 0x04000216
    UnityEngine.GameObject target;
    // 0x04000217
    DG.Tweening.LinkBehaviour behaviour;
    // 0x04000218
    bool lastSeenActive;
    // 0x06000418  slot 65535  RVA 0x03DEFCD0
    public void .ctor(UnityEngine.GameObject target, DG.Tweening.LinkBehaviour behaviour);
  }
}

  // token 0x020000B5
  internal sealed enum CapacityIncreaseMode
  {
    // 0x0400023F
    int value__;
    // 0x04000240
    CapacityIncreaseMode TweenersAndSequences;
    // 0x04000241
    CapacityIncreaseMode TweenersOnly;
    // 0x04000242
    CapacityIncreaseMode SequencesOnly;
  }

namespace DG.Tweening.Core
{
  // token 0x020000B4
  internal sealed interface TweenManager
  {
    // 0x04000219
    int _DefaultMaxTweeners;
    // 0x0400021A
    int _DefaultMaxSequences;
    // 0x0400021B
    string _MaxTweensReached;
    // 0x0400021C
    float _EpsilonVsTimeCheck;
    // 0x0400021D
    bool isUnityEditor;
    // 0x0400021E
    bool isDebugBuild;
    // 0x0400021F
    int maxActive;
    // 0x04000220
    int maxTweeners;
    // 0x04000221
    int maxSequences;
    // 0x04000222
    bool hasActiveTweens;
    // 0x04000223
    bool hasActiveDefaultTweens;
    // 0x04000224
    bool hasActiveLateTweens;
    // 0x04000225
    bool hasActiveFixedTweens;
    // 0x04000226
    bool hasActiveManualTweens;
    // 0x04000227
    int totActiveTweens;
    // 0x04000228
    int totActiveDefaultTweens;
    // 0x04000229
    int totActiveLateTweens;
    // 0x0400022A
    int totActiveFixedTweens;
    // 0x0400022B
    int totActiveManualTweens;
    // 0x0400022C
    int totActiveTweeners;
    // 0x0400022D
    int totActiveSequences;
    // 0x0400022E
    int totPooledTweeners;
    // 0x0400022F
    int totPooledSequences;
    // 0x04000230
    int totTweeners;
    // 0x04000231
    int totSequences;
    // 0x04000232
    bool isUpdateLoop;
    // 0x04000233
    DG.Tweening.Tween[] _activeTweens;
    // 0x04000234
    DG.Tweening.Tween[] _pooledTweeners;
    // 0x04000235
    System.Collections.Generic.Stack<DG.Tweening.Tween> _PooledSequences;
    // 0x04000236
    System.Collections.Generic.List<DG.Tweening.Tween> _KillList;
    // 0x04000237
    System.Collections.Generic.Dictionary<DG.Tweening.Tween, DG.Tweening.Core.TweenLink> _TweenLinks;
    // 0x04000238
    int _totTweenLinks;
    // 0x04000239
    int _maxActiveLookupId;
    // 0x0400023A
    bool _requiresActiveReorganization;
    // 0x0400023B
    int _reorganizeFromId;
    // 0x0400023C
    int _minPooledTweenerId;
    // 0x0400023D
    int _maxPooledTweenerId;
    // 0x0400023E
    bool _despawnAllCalledFromUpdateLoopCallback;
    // 0x06000419  slot 65535  RVA 0x03DEFD28
    private static void .cctor();
    // 0x0600041A  slot 65535  no body
    internal static DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> GetTweener();
    // 0x0600041B  slot 65535  RVA 0x03DEFEF4
    internal static DG.Tweening.Sequence GetSequence();
    // 0x0600041C  slot 65535  RVA 0x03DF0854
    internal static void SetUpdateType(DG.Tweening.Tween t, DG.Tweening.UpdateType updateType, bool isIndependentUpdate);
    // 0x0600041D  slot 65535  RVA 0x03DDE050
    internal static void AddActiveTweenToSequence(DG.Tweening.Tween t);
    // 0x0600041E  slot 65535  RVA 0x03DF10B4
    internal static int DespawnAll();
    // 0x0600041F  slot 65535  RVA 0x03DDF7A8
    internal static void Despawn(DG.Tweening.Tween t, bool modifyActiveLists);
    // 0x06000420  slot 65535  RVA 0x03DF1334
    internal static void PurgeAll(bool isApplicationQuitting);
    // 0x06000421  slot 65535  RVA 0x03DF14F8
    internal static void PurgePools();
    // 0x06000422  slot 65535  RVA 0x03DF1640
    internal static void AddTweenLink(DG.Tweening.Tween t, DG.Tweening.Core.TweenLink tweenLink);
    // 0x06000423  slot 65535  RVA 0x03DF18CC
    private static void RemoveTweenLink(DG.Tweening.Tween t);
    // 0x06000424  slot 65535  RVA 0x03DF15E0
    internal static void ResetCapacities();
    // 0x06000425  slot 65535  RVA 0x03DF19BC
    internal static void SetCapacities(int tweenersCapacity, int sequencesCapacity);
    // 0x06000426  slot 65535  RVA 0x03DF1AC0
    internal static int Validate();
    // 0x06000427  slot 65535  RVA 0x03DF20E8
    internal static void Update(DG.Tweening.UpdateType updateType, float deltaTime, float independentTime);
    // 0x06000428  slot 65535  RVA 0x03DED508
    internal static bool Update(DG.Tweening.Tween t, float deltaTime, float independentTime, bool isSingleTweenManualUpdate);
    // 0x06000429  slot 65535  RVA 0x03DF25BC
    internal static int FilteredOperation(DG.Tweening.Core.Enums.OperationType operationType, DG.Tweening.Core.Enums.FilterType filterType, object id, bool optionalBool, float optionalFloat, object optionalObj, object[] optionalArray);
    // 0x0600042A  slot 65535  RVA 0x03DECB3C
    internal static bool Complete(DG.Tweening.Tween t, bool modifyActiveLists, DG.Tweening.Core.Enums.UpdateMode updateMode);
    // 0x0600042B  slot 65535  RVA 0x03DECD90
    internal static bool Flip(DG.Tweening.Tween t);
    // 0x0600042C  slot 65535  RVA 0x03DDFD54
    internal static void ForceInit(DG.Tweening.Tween t, bool isSequenced);
    // 0x0600042D  slot 65535  RVA 0x03DDED94
    internal static bool Goto(DG.Tweening.Tween t, float to, bool andPlay, DG.Tweening.Core.Enums.UpdateMode updateMode);
    // 0x0600042E  slot 65535  RVA 0x03DF188C
    internal static bool Pause(DG.Tweening.Tween t);
    // 0x0600042F  slot 65535  RVA 0x03DF180C
    internal static bool Play(DG.Tweening.Tween t);
    // 0x06000430  slot 65535  RVA 0x03DED8FC
    internal static bool PlayBackwards(DG.Tweening.Tween t);
    // 0x06000431  slot 65535  RVA 0x03DEDB70
    internal static bool PlayForward(DG.Tweening.Tween t);
    // 0x06000432  slot 65535  RVA 0x03DEDDE4
    internal static bool Restart(DG.Tweening.Tween t, bool includeDelay, float changeDelayTo);
    // 0x06000433  slot 65535  RVA 0x03DEE04C
    internal static bool Rewind(DG.Tweening.Tween t, bool includeDelay);
    // 0x06000434  slot 65535  RVA 0x03DEE2E0
    internal static bool SmoothRewind(DG.Tweening.Tween t);
    // 0x06000435  slot 65535  RVA 0x03DEE550
    internal static bool TogglePause(DG.Tweening.Tween t);
    // 0x06000436  slot 65535  RVA 0x03DF305C
    internal static int TotalPooledTweens();
    // 0x06000437  slot 65535  RVA 0x03DF30C8
    internal static int TotalPlayingTweens();
    // 0x06000438  slot 65535  RVA 0x03DF3214
    internal static System.Collections.Generic.List<DG.Tweening.Tween> GetActiveTweens(bool playing, System.Collections.Generic.List<DG.Tweening.Tween> fillableList);
    // 0x06000439  slot 65535  RVA 0x03DF3408
    internal static System.Collections.Generic.List<DG.Tweening.Tween> GetTweensById(object id, bool playingOnly, System.Collections.Generic.List<DG.Tweening.Tween> fillableList);
    // 0x0600043A  slot 65535  RVA 0x03DF36F8
    internal static System.Collections.Generic.List<DG.Tweening.Tween> GetTweensByTarget(object target, bool playingOnly, System.Collections.Generic.List<DG.Tweening.Tween> fillableList);
    // 0x0600043B  slot 65535  RVA 0x03DF1F0C
    private static void MarkForKilling(DG.Tweening.Tween t, bool isSingleTweenManualUpdate);
    // 0x0600043C  slot 65535  RVA 0x03DF2358
    private static void EvaluateTweenLink(DG.Tweening.Tween t);
    // 0x0600043D  slot 65535  RVA 0x03DF0220
    private static void AddActiveTween(DG.Tweening.Tween t);
    // 0x0600043E  slot 65535  RVA 0x03DF1C6C
    private static void ReorganizeActiveTweens();
    // 0x0600043F  slot 65535  RVA 0x03DF200C
    private static void DespawnActiveTweens(System.Collections.Generic.List<DG.Tweening.Tween> tweens);
    // 0x06000440  slot 65535  RVA 0x03DF0B10
    private static void RemoveActiveTween(DG.Tweening.Tween t);
    // 0x06000441  slot 65535  RVA 0x03DF12DC
    private static void ClearTweenArray(DG.Tweening.Tween[] tweens);
    // 0x06000442  slot 65535  RVA 0x03DF059C
    private static void IncreaseCapacities(CapacityIncreaseMode increaseMode);
    // 0x06000443  slot 65535  RVA 0x03DF2F94
    private static void ManageOnRewindCallbackWhenAlreadyRewinded(DG.Tweening.Tween t, bool isPlayBackwardsOrSmoothRewind);
  }
}

namespace DG.Tweening.Core
{
  // token 0x020000B6
  public sealed interface DOTweenUtils
  {
    // 0x04000243
    System.Reflection.Assembly[] _loadedAssemblies;
    // 0x04000244
    string[] _defAssembliesToQuery;
    // 0x06000444  slot 65535  RVA 0x040A88AC
    internal static UnityEngine.Vector3 Vector3FromAngle(float degrees, float magnitude);
    // 0x06000445  slot 65535  RVA 0x040AC4B4
    internal static float Angle2D(UnityEngine.Vector3 from, UnityEngine.Vector3 to);
    // 0x06000446  slot 65535  RVA 0x040AC650
    internal static UnityEngine.Vector3 RotateAroundPivot(UnityEngine.Vector3 point, UnityEngine.Vector3 pivot, UnityEngine.Quaternion rotation);
    // 0x06000447  slot 65535  RVA 0x040A3780
    public static UnityEngine.Vector2 GetPointOnCircle(UnityEngine.Vector2 center, float radius, float degrees);
    // 0x06000448  slot 65535  RVA 0x040AC6B0
    internal static bool Vector3AreApproximatelyEqual(UnityEngine.Vector3 a, UnityEngine.Vector3 b);
    // 0x06000449  slot 65535  RVA 0x040AAA70
    internal static System.Type GetLooseScriptType(string typeName);
    // 0x0600044A  slot 65535  RVA 0x040AC724
    private static void .cctor();
  }
}

namespace DG.Tweening.Core
{
  // token 0x020000B7
  public class TweenerCore`3 : DG.Tweening.Tweener
  {
    // 0x04000245
    T2 startValue;
    // 0x04000246
    T2 endValue;
    // 0x04000247
    T2 changeValue;
    // 0x04000248
    TPlugOptions plugOptions;
    // 0x04000249
    DG.Tweening.Core.DOGetter<T1> getter;
    // 0x0400024A
    DG.Tweening.Core.DOSetter<T1> setter;
    // 0x0400024B
    DG.Tweening.Plugins.Core.ABSTweenPlugin<T1, T2, TPlugOptions> tweenPlugin;
    // 0x0400024C
    string _TxtCantChangeSequencedValues;
    // 0x0400024D
    System.Type _colorType;
    // 0x0400024E
    System.Type _color32Type;
    // 0x0600044B  slot 65535  no body
    internal void .ctor();
    // 0x0600044C  slot 9  no body
    public virtual DG.Tweening.Tweener ChangeStartValue(object newStartValue, float newDuration);
    // 0x0600044D  slot 11  no body
    public virtual DG.Tweening.Tweener ChangeEndValue(object newEndValue, bool snapStartValue);
    // 0x0600044E  slot 10  no body
    public virtual DG.Tweening.Tweener ChangeEndValue(object newEndValue, float newDuration, bool snapStartValue);
    // 0x0600044F  slot 12  no body
    public virtual DG.Tweening.Tweener ChangeValues(object newStartValue, object newEndValue, float newDuration);
    // 0x06000450  slot 65535  no body
    public DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> ChangeStartValue(T2 newStartValue, float newDuration);
    // 0x06000451  slot 65535  no body
    public DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> ChangeEndValue(T2 newEndValue, bool snapStartValue);
    // 0x06000452  slot 65535  no body
    public DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> ChangeEndValue(T2 newEndValue, float newDuration, bool snapStartValue);
    // 0x06000453  slot 65535  no body
    public DG.Tweening.Core.TweenerCore<T1, T2, TPlugOptions> ChangeValues(T2 newStartValue, T2 newEndValue, float newDuration);
    // 0x06000454  slot 13  no body
    internal abstract DG.Tweening.Tweener SetFrom(bool relative);
    // 0x06000455  slot 65535  no body
    internal DG.Tweening.Tweener SetFrom(T2 fromValue, bool setImmediately, bool relative);
    // 0x06000456  slot 4  no body
    internal virtual sealed void Reset();
    // 0x06000457  slot 5  no body
    internal abstract bool Validate();
    // 0x06000458  slot 65535  no body
    private bool ValidateChangeValueType(System.Type newType, bool isColor32ToColor);
    // 0x06000459  slot 6  no body
    internal abstract float UpdateDelay(float elapsed);
    // 0x0600045A  slot 7  no body
    internal abstract bool Startup();
    // 0x0600045B  slot 8  no body
    internal abstract bool ApplyTween(float prevPosition, int prevCompletedLoops, int newCompletedSteps, bool useInversePosition, DG.Tweening.Core.Enums.UpdateMode updateMode, DG.Tweening.Core.Enums.UpdateNotice updateNotice);
  }
}

namespace DG.Tweening.Core.Enums
{
  // token 0x020000B8
  internal sealed enum FilterType
  {
    // 0x0400024F
    int value__;
    // 0x04000250
    DG.Tweening.Core.Enums.FilterType All;
    // 0x04000251
    DG.Tweening.Core.Enums.FilterType TargetOrId;
    // 0x04000252
    DG.Tweening.Core.Enums.FilterType TargetAndId;
    // 0x04000253
    DG.Tweening.Core.Enums.FilterType AllExceptTargetsOrIds;
    // 0x04000254
    DG.Tweening.Core.Enums.FilterType DOGetter;
  }
}

namespace DG.Tweening.Core.Enums
{
  // token 0x020000B9
  public sealed enum NestedTweenFailureBehaviour
  {
    // 0x04000255
    int value__;
    // 0x04000256
    DG.Tweening.Core.Enums.NestedTweenFailureBehaviour TryToPreserveSequence;
    // 0x04000257
    DG.Tweening.Core.Enums.NestedTweenFailureBehaviour KillWholeSequence;
  }
}

namespace DG.Tweening.Core.Enums
{
  // token 0x020000BA
  internal sealed enum OperationType
  {
    // 0x04000258
    int value__;
    // 0x04000259
    DG.Tweening.Core.Enums.OperationType Complete;
    // 0x0400025A
    DG.Tweening.Core.Enums.OperationType Despawn;
    // 0x0400025B
    DG.Tweening.Core.Enums.OperationType Flip;
    // 0x0400025C
    DG.Tweening.Core.Enums.OperationType Goto;
    // 0x0400025D
    DG.Tweening.Core.Enums.OperationType Pause;
    // 0x0400025E
    DG.Tweening.Core.Enums.OperationType Play;
    // 0x0400025F
    DG.Tweening.Core.Enums.OperationType PlayForward;
    // 0x04000260
    DG.Tweening.Core.Enums.OperationType PlayBackwards;
    // 0x04000261
    DG.Tweening.Core.Enums.OperationType Rewind;
    // 0x04000262
    DG.Tweening.Core.Enums.OperationType SmoothRewind;
    // 0x04000263
    DG.Tweening.Core.Enums.OperationType Restart;
    // 0x04000264
    DG.Tweening.Core.Enums.OperationType TogglePause;
    // 0x04000265
    DG.Tweening.Core.Enums.OperationType IsTweening;
  }
}

namespace DG.Tweening.Core.Enums
{
  // token 0x020000BB
  public sealed enum SafeModeLogBehaviour
  {
    // 0x04000266
    int value__;
    // 0x04000267
    DG.Tweening.Core.Enums.SafeModeLogBehaviour None;
    // 0x04000268
    DG.Tweening.Core.Enums.SafeModeLogBehaviour Normal;
    // 0x04000269
    DG.Tweening.Core.Enums.SafeModeLogBehaviour Warning;
    // 0x0400026A
    DG.Tweening.Core.Enums.SafeModeLogBehaviour Error;
  }
}

namespace DG.Tweening.Core.Enums
{
  // token 0x020000BC
  public sealed enum SpecialStartupMode
  {
    // 0x0400026B
    int value__;
    // 0x0400026C
    DG.Tweening.Core.Enums.SpecialStartupMode None;
    // 0x0400026D
    DG.Tweening.Core.Enums.SpecialStartupMode SetLookAt;
    // 0x0400026E
    DG.Tweening.Core.Enums.SpecialStartupMode SetShake;
    // 0x0400026F
    DG.Tweening.Core.Enums.SpecialStartupMode SetPunch;
    // 0x04000270
    DG.Tweening.Core.Enums.SpecialStartupMode SetCameraShakePosition;
  }
}

namespace DG.Tweening.Core.Enums
{
  // token 0x020000BD
  public sealed enum UpdateNotice
  {
    // 0x04000271
    int value__;
    // 0x04000272
    DG.Tweening.Core.Enums.UpdateNotice None;
    // 0x04000273
    DG.Tweening.Core.Enums.UpdateNotice RewindStep;
  }
}

namespace DG.Tweening.Core.Enums
{
  // token 0x020000BE
  internal sealed enum UpdateMode
  {
    // 0x04000274
    int value__;
    // 0x04000275
    DG.Tweening.Core.Enums.UpdateMode Update;
    // 0x04000276
    DG.Tweening.Core.Enums.UpdateMode Goto;
    // 0x04000277
    DG.Tweening.Core.Enums.UpdateMode IgnoreOnUpdate;
    // 0x04000278
    DG.Tweening.Core.Enums.UpdateMode IgnoreOnComplete;
  }
}

namespace DG.Tweening.Core.Enums
{
  // token 0x020000BF
  public sealed enum RewindCallbackMode
  {
    // 0x04000279
    int value__;
    // 0x0400027A
    DG.Tweening.Core.Enums.RewindCallbackMode FireIfPositionChanged;
    // 0x0400027B
    DG.Tweening.Core.Enums.RewindCallbackMode FireAlwaysWithRewind;
    // 0x0400027C
    DG.Tweening.Core.Enums.RewindCallbackMode FireAlways;
  }
}

namespace DG.Tweening.Core.Easing
{
  // token 0x020000C0
  public sealed interface Bounce
  {
    // 0x0600045C  slot 65535  RVA 0x040A1990
    public static float EaseIn(float time, float duration, float unusedOvershootOrAmplitude, float unusedPeriod);
    // 0x0600045D  slot 65535  RVA 0x040A19B0
    public static float EaseOut(float time, float duration, float unusedOvershootOrAmplitude, float unusedPeriod);
    // 0x0600045E  slot 65535  RVA 0x040A1A74
    public static float EaseInOut(float time, float duration, float unusedOvershootOrAmplitude, float unusedPeriod);
  }
}

  // token 0x020000C2
  private sealed class <>c
  {
    // 0x0400027F
    <>c <>9;
    // 0x04000280
    DG.Tweening.EaseFunction <>9__4_0;
    // 0x04000281
    DG.Tweening.EaseFunction <>9__4_1;
    // 0x04000282
    DG.Tweening.EaseFunction <>9__4_2;
    // 0x04000283
    DG.Tweening.EaseFunction <>9__4_3;
    // 0x04000284
    DG.Tweening.EaseFunction <>9__4_4;
    // 0x04000285
    DG.Tweening.EaseFunction <>9__4_5;
    // 0x04000286
    DG.Tweening.EaseFunction <>9__4_6;
    // 0x04000287
    DG.Tweening.EaseFunction <>9__4_7;
    // 0x04000288
    DG.Tweening.EaseFunction <>9__4_8;
    // 0x04000289
    DG.Tweening.EaseFunction <>9__4_9;
    // 0x0400028A
    DG.Tweening.EaseFunction <>9__4_10;
    // 0x0400028B
    DG.Tweening.EaseFunction <>9__4_11;
    // 0x0400028C
    DG.Tweening.EaseFunction <>9__4_12;
    // 0x0400028D
    DG.Tweening.EaseFunction <>9__4_13;
    // 0x0400028E
    DG.Tweening.EaseFunction <>9__4_14;
    // 0x0400028F
    DG.Tweening.EaseFunction <>9__4_15;
    // 0x04000290
    DG.Tweening.EaseFunction <>9__4_16;
    // 0x04000291
    DG.Tweening.EaseFunction <>9__4_17;
    // 0x04000292
    DG.Tweening.EaseFunction <>9__4_18;
    // 0x04000293
    DG.Tweening.EaseFunction <>9__4_19;
    // 0x04000294
    DG.Tweening.EaseFunction <>9__4_20;
    // 0x04000295
    DG.Tweening.EaseFunction <>9__4_21;
    // 0x04000296
    DG.Tweening.EaseFunction <>9__4_22;
    // 0x04000297
    DG.Tweening.EaseFunction <>9__4_23;
    // 0x04000298
    DG.Tweening.EaseFunction <>9__4_24;
    // 0x04000299
    DG.Tweening.EaseFunction <>9__4_25;
    // 0x0400029A
    DG.Tweening.EaseFunction <>9__4_26;
    // 0x0400029B
    DG.Tweening.EaseFunction <>9__4_27;
    // 0x0400029C
    DG.Tweening.EaseFunction <>9__4_28;
    // 0x0400029D
    DG.Tweening.EaseFunction <>9__4_29;
    // 0x0400029E
    DG.Tweening.EaseFunction <>9__4_30;
    // 0x0400029F
    DG.Tweening.EaseFunction <>9__4_31;
    // 0x040002A0
    DG.Tweening.EaseFunction <>9__4_32;
    // 0x040002A1
    DG.Tweening.EaseFunction <>9__4_33;
    // 0x040002A2
    DG.Tweening.EaseFunction <>9__4_34;
    // 0x040002A3
    DG.Tweening.EaseFunction <>9__4_35;
    // 0x06000463  slot 65535  RVA 0x04E9E070
    private static void .cctor();
    // 0x06000464  slot 65535  RVA 0x04E9E0D0
    public void .ctor();
    // 0x06000465  slot 65535  RVA 0x04E9E0D8
    internal float <ToEaseFunction>b__4_0(float time, float duration, float overshootOrAmplitude, float period);
    // 0x06000466  slot 65535  RVA 0x04E9E0E0
    internal float <ToEaseFunction>b__4_1(float time, float duration, float overshootOrAmplitude, float period);
    // 0x06000467  slot 65535  RVA 0x04E9E16C
    internal float <ToEaseFunction>b__4_2(float time, float duration, float overshootOrAmplitude, float period);
    // 0x06000468  slot 65535  RVA 0x04E9E1F0
    internal float <ToEaseFunction>b__4_3(float time, float duration, float overshootOrAmplitude, float period);
    // 0x06000469  slot 65535  RVA 0x04E9E284
    internal float <ToEaseFunction>b__4_4(float time, float duration, float overshootOrAmplitude, float period);
    // 0x0600046A  slot 65535  RVA 0x04E9E290
    internal float <ToEaseFunction>b__4_5(float time, float duration, float overshootOrAmplitude, float period);
    // 0x0600046B  slot 65535  RVA 0x04E9E2A4
    internal float <ToEaseFunction>b__4_6(float time, float duration, float overshootOrAmplitude, float period);
    // 0x0600046C  slot 65535  RVA 0x04E9E2E8
    internal float <ToEaseFunction>b__4_7(float time, float duration, float overshootOrAmplitude, float period);
    // 0x0600046D  slot 65535  RVA 0x04E9E2F8
    internal float <ToEaseFunction>b__4_8(float time, float duration, float overshootOrAmplitude, float period);
    // 0x0600046E  slot 65535  RVA 0x04E9E318
    internal float <ToEaseFunction>b__4_9(float time, float duration, float overshootOrAmplitude, float period);
    // 0x0600046F  slot 65535  RVA 0x04E9E360
    internal float <ToEaseFunction>b__4_10(float time, float duration, float overshootOrAmplitude, float period);
    // 0x06000470  slot 65535  RVA 0x04E9E374
    internal float <ToEaseFunction>b__4_11(float time, float duration, float overshootOrAmplitude, float period);
    // 0x06000471  slot 65535  RVA 0x04E9E398
    internal float <ToEaseFunction>b__4_12(float time, float duration, float overshootOrAmplitude, float period);
    // 0x06000472  slot 65535  RVA 0x04E9E3E4
    internal float <ToEaseFunction>b__4_13(float time, float duration, float overshootOrAmplitude, float period);
    // 0x06000473  slot 65535  RVA 0x04E9E3FC
    internal float <ToEaseFunction>b__4_14(float time, float duration, float overshootOrAmplitude, float period);
    // 0x06000474  slot 65535  RVA 0x04E9E424
    internal float <ToEaseFunction>b__4_15(float time, float duration, float overshootOrAmplitude, float period);
    // 0x06000475  slot 65535  RVA 0x04E9E47C
    internal float <ToEaseFunction>b__4_16(float time, float duration, float overshootOrAmplitude, float period);
    // 0x06000476  slot 65535  RVA 0x04E9E51C
    internal float <ToEaseFunction>b__4_17(float time, float duration, float overshootOrAmplitude, float period);
    // 0x06000477  slot 65535  RVA 0x04E9E5BC
    internal float <ToEaseFunction>b__4_18(float time, float duration, float overshootOrAmplitude, float period);
    // 0x06000478  slot 65535  RVA 0x04E9E6D0
    internal float <ToEaseFunction>b__4_19(float time, float duration, float overshootOrAmplitude, float period);
    // 0x06000479  slot 65535  RVA 0x04E9E768
    internal float <ToEaseFunction>b__4_20(float time, float duration, float overshootOrAmplitude, float period);
    // 0x0600047A  slot 65535  RVA 0x04E9E808
    internal float <ToEaseFunction>b__4_21(float time, float duration, float overshootOrAmplitude, float period);
    // 0x0600047B  slot 65535  RVA 0x04E9E8E8
    internal float <ToEaseFunction>b__4_22(float time, float duration, float overshootOrAmplitude, float period);
    // 0x0600047C  slot 65535  RVA 0x04E9EA54
    internal float <ToEaseFunction>b__4_23(float time, float duration, float overshootOrAmplitude, float period);
    // 0x0600047D  slot 65535  RVA 0x04E9EBBC
    internal float <ToEaseFunction>b__4_24(float time, float duration, float overshootOrAmplitude, float period);
    // 0x0600047E  slot 65535  RVA 0x04E9EDB0
    internal float <ToEaseFunction>b__4_25(float time, float duration, float overshootOrAmplitude, float period);
    // 0x0600047F  slot 65535  RVA 0x04E9EDD0
    internal float <ToEaseFunction>b__4_26(float time, float duration, float overshootOrAmplitude, float period);
    // 0x06000480  slot 65535  RVA 0x04E9EDFC
    internal float <ToEaseFunction>b__4_27(float time, float duration, float overshootOrAmplitude, float period);
    // 0x06000481  slot 65535  RVA 0x04E9EE68
    internal float <ToEaseFunction>b__4_28(float time, float duration, float overshootOrAmplitude, float period);
    // 0x06000482  slot 65535  RVA 0x04E9EE70
    internal float <ToEaseFunction>b__4_29(float time, float duration, float overshootOrAmplitude, float period);
    // 0x06000483  slot 65535  RVA 0x04E9EE78
    internal float <ToEaseFunction>b__4_30(float time, float duration, float overshootOrAmplitude, float period);
    // 0x06000484  slot 65535  RVA 0x04E9EE80
    internal float <ToEaseFunction>b__4_31(float time, float duration, float overshootOrAmplitude, float period);
    // 0x06000485  slot 65535  RVA 0x04E9EE88
    internal float <ToEaseFunction>b__4_32(float time, float duration, float overshootOrAmplitude, float period);
    // 0x06000486  slot 65535  RVA 0x04E9EE90
    internal float <ToEaseFunction>b__4_33(float time, float duration, float overshootOrAmplitude, float period);
    // 0x06000487  slot 65535  RVA 0x04E9EE98
    internal float <ToEaseFunction>b__4_34(float time, float duration, float overshootOrAmplitude, float period);
    // 0x06000488  slot 65535  RVA 0x04E9EEA0
    internal float <ToEaseFunction>b__4_35(float time, float duration, float overshootOrAmplitude, float period);
  }

namespace DG.Tweening.Core.Easing
{
  // token 0x020000C1
  public sealed interface EaseManager
  {
    // 0x0400027D
    float _PiOver2;
    // 0x0400027E
    float _TwoPi;
    // 0x0600045F  slot 65535  RVA 0x040AFBAC
    public static float Evaluate(DG.Tweening.Tween t, float time, float duration, float overshootOrAmplitude, float period);
    // 0x06000460  slot 65535  RVA 0x040A2C50
    public static float Evaluate(DG.Tweening.Ease easeType, DG.Tweening.EaseFunction customEase, float time, float duration, float overshootOrAmplitude, float period);
    // 0x06000461  slot 65535  RVA 0x040AE184
    public static DG.Tweening.EaseFunction ToEaseFunction(DG.Tweening.Ease ease);
    // 0x06000462  slot 65535  RVA 0x040AFE04
    internal static bool IsFlashEase(DG.Tweening.Ease ease);
  }
}

namespace DG.Tweening.Core.Easing
{
  // token 0x020000C3
  public class EaseCurve
  {
    // 0x040002A4
    UnityEngine.AnimationCurve _animCurve;
    // 0x06000489  slot 65535  RVA 0x040AD310
    public void .ctor(UnityEngine.AnimationCurve animCurve);
    // 0x0600048A  slot 65535  RVA 0x040AE024
    public float Evaluate(float time, float duration, float unusedOvershoot, float unusedPeriod);
  }
}

namespace DG.Tweening.Core.Easing
{
  // token 0x020000C4
  public sealed interface Flash
  {
    // 0x0600048B  slot 65535  RVA 0x040AFBCC
    public static float Ease(float time, float duration, float overshootOrAmplitude, float period);
    // 0x0600048C  slot 65535  RVA 0x040AFC48
    public static float EaseIn(float time, float duration, float overshootOrAmplitude, float period);
    // 0x0600048D  slot 65535  RVA 0x040AFCC8
    public static float EaseOut(float time, float duration, float overshootOrAmplitude, float period);
    // 0x0600048E  slot 65535  RVA 0x040AFD50
    public static float EaseInOut(float time, float duration, float overshootOrAmplitude, float period);
    // 0x0600048F  slot 65535  RVA 0x040AFE14
    private static float WeightedEase(float overshootOrAmplitude, float period, int stepIndex, float stepDuration, float dir, float res);
  }
}

  // token 0x020000C6
  private sealed struct __StaticArrayInitTypeSize=20
  {
  }

  // token 0x020000C7
  private sealed struct __StaticArrayInitTypeSize=50
  {
  }

  // token 0x020000C8
  private sealed struct __StaticArrayInitTypeSize=120
  {
  }

  // token 0x020000C5
  internal sealed class <PrivateImplementationDetails>
  {
    // 0x040002A5
    __StaticArrayInitTypeSize=50 4EF0676A416B9CCF117C378BDCB6C5CA0EA9505154E3F0F7CC8570285DB79663;
    // 0x040002A6
    __StaticArrayInitTypeSize=20 921D53955C220A863C9C5D33DD45329C6F74471C522EA5D46EA838D8D4838055;
    // 0x040002A7
    __StaticArrayInitTypeSize=120 A203B1199E78DE3BB75B28FC520ED2F86ADB2749BFC52E3ACA275A3BE2587678;
    // 0x040002A8
    __StaticArrayInitTypeSize=50 C845A807AA8EC73757DC1B07EA49311061FEDECA35AFFE91C5474E0814925020;
  }