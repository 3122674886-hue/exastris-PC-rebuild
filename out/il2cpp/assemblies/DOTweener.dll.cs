// DOTweener.dll (39 types)


  // token 0x02000001
  internal class <Module>
  {
  }

  // token 0x02000003
  public class TweenBaseInfo
  {
    // 0x04000002
    Everlasting.DOTweenEx.DOTweenBase tweenBase;
    // 0x04000003
    float position;
    // 0x0600000E  slot 65535  RVA 0x04EEE0A0
    public void .ctor();
  }

namespace Everlasting.DOTweenEx
{
  // token 0x02000002
  public sealed class DOSequence : Everlasting.DOTweenEx.DOTweenBase
  {
    // 0x04000001
    System.Collections.Generic.List<TweenBaseInfo> tweenBases;
    // 0x06000001  slot 4  RVA 0x04EEB484
    protected virtual DG.Tweening.Tween CreateTween();
    // 0x06000002  slot 5  RVA 0x04EEB64C
    protected virtual void SetupTween(DG.Tweening.Tween tween);
    // 0x06000003  slot 65535  RVA 0x04EEB650
    public float get_duration();
    // 0x06000004  slot 65535  RVA 0x04EEB67C
    public void Append(Everlasting.DOTweenEx.DOTweenBase tweenBase);
    // 0x06000005  slot 65535  RVA 0x04EEB7B8
    public void AppendCallback(DG.Tweening.TweenCallback callback);
    // 0x06000006  slot 65535  RVA 0x04EEB834
    public void AppendInterval(float interval);
    // 0x06000007  slot 65535  RVA 0x04EEB8B0
    public void Insert(float atPosition, Everlasting.DOTweenEx.DOTweenBase tweenBase);
    // 0x06000008  slot 65535  RVA 0x04EEBA00
    public void InsertCallback(float atPosition, DG.Tweening.TweenCallback callback);
    // 0x06000009  slot 65535  RVA 0x04EEBA8C
    public void Join(Everlasting.DOTweenEx.DOTweenBase tweenBase);
    // 0x0600000A  slot 65535  RVA 0x04EEBBC8
    public void Prepend(Everlasting.DOTweenEx.DOTweenBase tweenBase);
    // 0x0600000B  slot 65535  RVA 0x04EEBD04
    public void PrependCallback(DG.Tweening.TweenCallback callback);
    // 0x0600000C  slot 65535  RVA 0x04EEBD80
    public void PrependInterval(float interval);
    // 0x0600000D  slot 65535  RVA 0x04EEBDFC
    public void .ctor();
    // 0x17000001
    public T duration { get; set; }
  }
}

namespace Everlasting.DOTweenEx
{
  // token 0x02000004
  public interface DOTweenBase : UnityEngine.MonoBehaviour
  {
    // 0x04000004
    bool autoPlay;
    // 0x04000005
    bool alsoAutoPlayOnEnable;
    // 0x04000006
    DG.Tweening.LoopType loopType;
    // 0x04000007
    int loops;
    // 0x04000008
    string id;
    // 0x04000009
    bool isIndependentUpdate;
    // 0x0400000A
    bool m_hasStart;
    // 0x0400000B
    DG.Tweening.Tween _tween;
    // 0x0400000C
    Everlasting.DOTweenEx.DOSequence parent;
    // 0x0600000F  slot 65535  RVA 0x04EEB628
    public DG.Tweening.Tween get_tween();
    // 0x06000010  slot 4  no body
    protected virtual DG.Tweening.Tween CreateTween();
    // 0x06000011  slot 5  no body
    protected virtual void SetupTween(DG.Tweening.Tween tween);
    // 0x06000012  slot 65535  RVA 0x04EECA40
    private void Initialize();
    // 0x06000013  slot 65535  RVA 0x04EECBE4
    private void OnKill();
    // 0x06000014  slot 6  RVA 0x04EECBEC
    protected virtual void Start();
    // 0x06000015  slot 65535  RVA 0x04EECCA0
    private void OnEnable();
    // 0x06000016  slot 65535  RVA 0x04EECD54
    private void OnDisable();
    // 0x06000017  slot 7  RVA 0x04EECDE8
    protected virtual void OnDestroy();
    // 0x06000018  slot 65535  RVA 0x04EECE7C
    public void Play();
    // 0x06000019  slot 65535  RVA 0x04EECF6C
    public void Play(bool forward);
    // 0x0600001A  slot 65535  RVA 0x04EED06C
    public void PlayBackwards();
    // 0x0600001B  slot 65535  RVA 0x04EED148
    public void PlayForward();
    // 0x0600001C  slot 65535  RVA 0x04EED224
    public void Pause();
    // 0x0600001D  slot 65535  RVA 0x04EED31C
    public void TogglePause();
    // 0x0600001E  slot 65535  RVA 0x04EED400
    public void Rewind();
    // 0x0600001F  slot 65535  RVA 0x04EED4E8
    public void Goto(float to, bool andPlay);
    // 0x06000020  slot 65535  RVA 0x04EED65C
    public void Restart();
    // 0x06000021  slot 65535  RVA 0x04EED750
    public void Complete(bool withCallbacks);
    // 0x06000022  slot 65535  RVA 0x04EED84C
    public void Kill();
    // 0x06000023  slot 65535  RVA 0x04EEBE70
    protected void .ctor();
    // 0x17000002
    public T tween { get; set; }
  }
}

namespace Everlasting.DOTweenEx
{
  // token 0x02000005
  public interface DOTweener : Everlasting.DOTweenEx.DOTweenBase
  {
    // 0x0400000D
    float delay;
    // 0x0400000E
    float duration;
    // 0x0400000F
    DG.Tweening.Ease easeType;
    // 0x04000010
    UnityEngine.AnimationCurve easeCurve;
    // 0x04000011
    bool isRelative;
    // 0x04000012
    bool isFrom;
    // 0x04000013
    bool isSpeedBased;
    // 0x06000024  slot 5  RVA 0x04EED934
    protected virtual sealed void SetupTween(DG.Tweening.Tween tween);
    // 0x06000025  slot 65535  RVA 0x04EE9EEC
    protected void .ctor();
  }
}

  // token 0x02000007
  private sealed class <>c__DisplayClass0_0
  {
    // 0x04000014
    UnityEngine.Transform target;
    // 0x06000029  slot 65535  RVA 0x04EEDD20
    public void .ctor();
    // 0x0600002A  slot 65535  RVA 0x04EEE0A8
    internal UnityEngine.Quaternion <DOLocalRotateX>b__0();
    // 0x0600002B  slot 65535  RVA 0x04EEE0C4
    internal void <DOLocalRotateX>b__1(UnityEngine.Quaternion x);
  }

  // token 0x02000008
  private sealed class <>c__DisplayClass1_0
  {
    // 0x04000015
    UnityEngine.Transform target;
    // 0x0600002C  slot 65535  RVA 0x04EEDEDC
    public void .ctor();
    // 0x0600002D  slot 65535  RVA 0x04EEE0E0
    internal UnityEngine.Quaternion <DOLocalRotateY>b__0();
    // 0x0600002E  slot 65535  RVA 0x04EEE0FC
    internal void <DOLocalRotateY>b__1(UnityEngine.Quaternion x);
  }

  // token 0x02000009
  private sealed class <>c__DisplayClass2_0
  {
    // 0x04000016
    UnityEngine.Transform target;
    // 0x0600002F  slot 65535  RVA 0x04EEE098
    public void .ctor();
    // 0x06000030  slot 65535  RVA 0x04EEE118
    internal UnityEngine.Quaternion <DOLocalRotateZ>b__0();
    // 0x06000031  slot 65535  RVA 0x04EEE134
    internal void <DOLocalRotateZ>b__1(UnityEngine.Quaternion x);
  }

namespace Everlasting.DOTweenEx
{
  // token 0x02000006
  public sealed interface Extensions
  {
    // 0x06000026  slot 65535  RVA 0x04EEDB6C
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Quaternion, UnityEngine.Vector3, DG.Tweening.Plugins.Options.QuaternionOptions> DOLocalRotateX(UnityEngine.Transform target, float endValue, float duration, DG.Tweening.RotateMode mode);
    // 0x06000027  slot 65535  RVA 0x04EEDD28
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Quaternion, UnityEngine.Vector3, DG.Tweening.Plugins.Options.QuaternionOptions> DOLocalRotateY(UnityEngine.Transform target, float endValue, float duration, DG.Tweening.RotateMode mode);
    // 0x06000028  slot 65535  RVA 0x04EEDEE4
    public static DG.Tweening.Core.TweenerCore<UnityEngine.Quaternion, UnityEngine.Vector3, DG.Tweening.Plugins.Options.QuaternionOptions> DOLocalRotateZ(UnityEngine.Transform target, float endValue, float duration, DG.Tweening.RotateMode mode);
  }
}

namespace Everlasting.DOTweenEx
{
  // token 0x0200000A
  public class DOCanvasGroupFade : Everlasting.DOTweenEx.DOTweener
  {
    // 0x04000017
    UnityEngine.CanvasGroup target;
    // 0x04000018
    DG.Tweening.TweenCallback m_onTweenPlay;
    // 0x04000019
    DG.Tweening.TweenCallback m_checkActiveState;
    // 0x0400001A
    bool _setStartValue;
    // 0x0400001B
    float _startValue;
    // 0x0400001C
    float endValue;
    // 0x0400001D
    bool isSetInActiveWhenFadeOut;
    // 0x06000032  slot 4  RVA 0x04EE9CA8
    protected virtual DG.Tweening.Tween CreateTween();
    // 0x06000033  slot 65535  RVA 0x04EE9E6C
    private void CheckActiveState();
    // 0x06000034  slot 65535  RVA 0x04EE9EC0
    private void OnTweenPlay();
    // 0x06000035  slot 65535  RVA 0x04EE9EE8
    public void .ctor();
  }
}

namespace Everlasting.DOTweenEx
{
  // token 0x0200000B
  public class DOGraphicColor : Everlasting.DOTweenEx.DOTweener
  {
    // 0x0400001E
    UnityEngine.UI.Graphic target;
    // 0x0400001F
    UnityEngine.Color endValue;
    // 0x06000036  slot 4  RVA 0x04EEA03C
    protected virtual DG.Tweening.Tween CreateTween();
    // 0x06000037  slot 65535  RVA 0x04EEA0EC
    public void .ctor();
  }
}

namespace Everlasting.DOTweenEx
{
  // token 0x0200000C
  public class DOGraphicFade : Everlasting.DOTweenEx.DOTweener
  {
    // 0x04000020
    UnityEngine.UI.Graphic target;
    // 0x04000021
    float endValue;
    // 0x04000022
    bool isSetInActiveWhenFadeOut;
    // 0x04000023
    DG.Tweening.TweenCallback m_onTweenPlay;
    // 0x04000024
    DG.Tweening.TweenCallback m_checkActiveState;
    // 0x06000038  slot 4  RVA 0x04EEA0F0
    protected virtual DG.Tweening.Tween CreateTween();
    // 0x06000039  slot 65535  RVA 0x04EEA294
    private void CheckActiveState();
    // 0x0600003A  slot 65535  RVA 0x04EEA2F8
    private void OnTweenPlay();
    // 0x0600003B  slot 65535  RVA 0x04EEA320
    public void .ctor();
  }
}

  // token 0x0200000E
  public sealed enum LayoutElementWidthType
  {
    // 0x0400002B
    int value__;
    // 0x0400002C
    LayoutElementWidthType MinWidth;
    // 0x0400002D
    LayoutElementWidthType PreferredWidth;
    // 0x0400002E
    LayoutElementWidthType FlexibleWidth;
  }

namespace Everlasting.DOTweenEx
{
  // token 0x0200000D
  public class DOLayoutElementWidth : Everlasting.DOTweenEx.DOTweener
  {
    // 0x04000025
    UnityEngine.UI.LayoutElement target;
    // 0x04000026
    DG.Tweening.TweenCallback m_onTweenPlay;
    // 0x04000027
    DG.Tweening.TweenCallback m_checkActiveState;
    // 0x04000028
    float endValue;
    // 0x04000029
    bool isSetInActiveWhenWidthZero;
    // 0x0400002A
    LayoutElementWidthType widthType;
    // 0x0600003C  slot 65535  RVA 0x04EEA324
    private DG.Tweening.Core.TweenerCore<float, float, DG.Tweening.Plugins.Options.FloatOptions> GetSpecifiedTween(LayoutElementWidthType layoutElementWidthType);
    // 0x0600003D  slot 4  RVA 0x04EEA55C
    protected virtual DG.Tweening.Tween CreateTween();
    // 0x0600003E  slot 65535  RVA 0x04EEA6F8
    private void CheckActiveState();
    // 0x0600003F  slot 65535  RVA 0x04EEA75C
    private void OnTweenPlay();
    // 0x06000040  slot 65535  RVA 0x04EEA784
    public void .ctor();
    // 0x06000041  slot 65535  RVA 0x04EEA788
    private float <GetSpecifiedTween>b__7_0();
    // 0x06000042  slot 65535  RVA 0x04EEA7AC
    private void <GetSpecifiedTween>b__7_1(float x);
    // 0x06000043  slot 65535  RVA 0x04EEA7D0
    private float <GetSpecifiedTween>b__7_2();
    // 0x06000044  slot 65535  RVA 0x04EEA7F4
    private void <GetSpecifiedTween>b__7_3(float x);
    // 0x06000045  slot 65535  RVA 0x04EEA818
    private float <GetSpecifiedTween>b__7_4();
    // 0x06000046  slot 65535  RVA 0x04EEA83C
    private void <GetSpecifiedTween>b__7_5(float x);
  }
}

namespace Everlasting.DOTweenEx
{
  // token 0x0200000F
  public class DORectTransformMove : Everlasting.DOTweenEx.DOTweener
  {
    // 0x0400002F
    UnityEngine.RectTransform target;
    // 0x04000030
    UnityEngine.Vector2 endValue;
    // 0x04000031
    bool snapping;
    // 0x04000032
    DG.Tweening.AxisConstraint axisConstraint;
    // 0x06000047  slot 65535  RVA 0x04EEA860
    public UnityEngine.RectTransform get_Target();
    // 0x06000048  slot 4  RVA 0x04EEA868
    protected virtual DG.Tweening.Tween CreateTween();
    // 0x06000049  slot 65535  RVA 0x04EEA92C
    public void .ctor();
    // 0x17000003
    public T Target { get; set; }
  }
}

namespace Everlasting.DOTweenEx
{
  // token 0x02000010
  public class DORectTransformMove3D : Everlasting.DOTweenEx.DOTweener
  {
    // 0x04000033
    UnityEngine.RectTransform target;
    // 0x04000034
    UnityEngine.Vector3 endValue;
    // 0x04000035
    bool snapping;
    // 0x04000036
    DG.Tweening.AxisConstraint axisConstraint;
    // 0x0600004A  slot 4  RVA 0x04EEA938
    protected virtual DG.Tweening.Tween CreateTween();
    // 0x0600004B  slot 65535  RVA 0x04EEAA00
    public void .ctor();
  }
}

namespace Everlasting.DOTweenEx
{
  // token 0x02000011
  public class DORectTransformPunchPosition : Everlasting.DOTweenEx.DOTweener
  {
    // 0x04000037
    UnityEngine.RectTransform target;
    // 0x04000038
    UnityEngine.Vector2 endValue;
    // 0x04000039
    int vibrato;
    // 0x0400003A
    float elasticity;
    // 0x0400003B
    bool snapping;
    // 0x0600004C  slot 4  RVA 0x04EEAA0C
    protected virtual DG.Tweening.Tween CreateTween();
    // 0x0600004D  slot 65535  RVA 0x04EEAAC4
    public void .ctor();
  }
}

namespace Everlasting.DOTweenEx
{
  // token 0x02000012
  public class DORectTransformShakePosition : Everlasting.DOTweenEx.DOTweener
  {
    // 0x0400003C
    UnityEngine.RectTransform target;
    // 0x0400003D
    UnityEngine.Vector2 strength;
    // 0x0400003E
    int vibrato;
    // 0x0400003F
    float randomness;
    // 0x04000040
    bool snapping;
    // 0x0600004E  slot 4  RVA 0x04EEAAD4
    protected virtual DG.Tweening.Tween CreateTween();
    // 0x0600004F  slot 65535  RVA 0x04EEAB90
    public void .ctor();
  }
}

namespace Everlasting.DOTweenEx
{
  // token 0x02000013
  public class DORectTransformSizeDelta : Everlasting.DOTweenEx.DOTweener
  {
    // 0x04000041
    UnityEngine.RectTransform target;
    // 0x04000042
    UnityEngine.Vector2 endValue;
    // 0x04000043
    DG.Tweening.AxisConstraint axisConstraint;
    // 0x06000050  slot 4  RVA 0x04EEABC8
    protected virtual DG.Tweening.Tween CreateTween();
    // 0x06000051  slot 65535  RVA 0x04EEAC8C
    public void .ctor();
  }
}

namespace Everlasting.DOTweenEx
{
  // token 0x02000014
  public class DORendererColor : Everlasting.DOTweenEx.DOTweener
  {
    // 0x04000044
    UnityEngine.Renderer target;
    // 0x04000045
    UnityEngine.Color endValue;
    // 0x06000052  slot 4  RVA 0x04EEAC98
    protected virtual DG.Tweening.Tween CreateTween();
    // 0x06000053  slot 65535  RVA 0x04EEAD5C
    public void .ctor();
  }
}

namespace Everlasting.DOTweenEx
{
  // token 0x02000015
  public class DORendererFade : Everlasting.DOTweenEx.DOTweener
  {
    // 0x04000046
    UnityEngine.Renderer target;
    // 0x04000047
    float endValue;
    // 0x04000048
    string colorPropertyName;
    // 0x04000049
    int m_colorPropertyId;
    // 0x06000054  slot 4  RVA 0x04EEAD60
    protected virtual DG.Tweening.Tween CreateTween();
    // 0x06000055  slot 65535  RVA 0x04EEAF20
    public void .ctor();
    // 0x06000056  slot 65535  RVA 0x04EEAF78
    private UnityEngine.Color <CreateTween>b__4_0();
    // 0x06000057  slot 65535  RVA 0x04EEAFB4
    private void <CreateTween>b__4_1(UnityEngine.Color value);
  }
}

namespace Everlasting.DOTweenEx
{
  // token 0x02000016
  public class DORenderersFade : Everlasting.DOTweenEx.DOTweener
  {
    // 0x0400004A
    UnityEngine.Renderer[] renderers;
    // 0x0400004B
    float endValue;
    // 0x0400004C
    string colorPropertyName;
    // 0x0400004D
    int m_colorPropertyId;
    // 0x06000058  slot 4  RVA 0x04EEB020
    protected virtual DG.Tweening.Tween CreateTween();
    // 0x06000059  slot 65535  RVA 0x04EEB178
    public void .ctor();
    // 0x0600005A  slot 65535  RVA 0x04EEB1D0
    private UnityEngine.Color <CreateTween>b__4_0();
    // 0x0600005B  slot 65535  RVA 0x04EEB228
    private void <CreateTween>b__4_1(UnityEngine.Color value);
  }
}

namespace Everlasting.DOTweenEx
{
  // token 0x02000017
  public class DORigidbody2DMove : Everlasting.DOTweenEx.DOTweener
  {
    // 0x0400004E
    UnityEngine.Rigidbody2D target;
    // 0x0400004F
    UnityEngine.Vector2 endValue;
    // 0x04000050
    bool snapping;
    // 0x04000051
    DG.Tweening.AxisConstraint axisConstraint;
    // 0x0600005C  slot 4  RVA 0x04EEB2E0
    protected virtual DG.Tweening.Tween CreateTween();
    // 0x0600005D  slot 65535  RVA 0x04EEB3A4
    public void .ctor();
  }
}

namespace Everlasting.DOTweenEx
{
  // token 0x02000018
  public class DORigidbodyMove : Everlasting.DOTweenEx.DOTweener
  {
    // 0x04000052
    UnityEngine.Rigidbody target;
    // 0x04000053
    UnityEngine.Vector3 endValue;
    // 0x04000054
    bool snapping;
    // 0x04000055
    DG.Tweening.AxisConstraint axisConstraint;
    // 0x0600005E  slot 4  RVA 0x04EEB3B0
    protected virtual DG.Tweening.Tween CreateTween();
    // 0x0600005F  slot 65535  RVA 0x04EEB478
    public void .ctor();
  }
}

namespace Everlasting.DOTweenEx
{
  // token 0x02000019
  public class DOSpriteRendererColor : Everlasting.DOTweenEx.DOTweener
  {
    // 0x04000056
    UnityEngine.SpriteRenderer target;
    // 0x04000057
    UnityEngine.Color endValue;
    // 0x06000060  slot 4  RVA 0x04EEBECC
    protected virtual DG.Tweening.Tween CreateTween();
    // 0x06000061  slot 65535  RVA 0x04EEBF7C
    public void .ctor();
  }
}

namespace Everlasting.DOTweenEx
{
  // token 0x0200001A
  public class DOSpriteRendererFade : Everlasting.DOTweenEx.DOTweener
  {
    // 0x04000058
    UnityEngine.SpriteRenderer target;
    // 0x04000059
    float endValue;
    // 0x06000062  slot 4  RVA 0x04EEBF80
    protected virtual DG.Tweening.Tween CreateTween();
    // 0x06000063  slot 65535  RVA 0x04EEC02C
    public void .ctor();
  }
}

namespace Everlasting.DOTweenEx
{
  // token 0x0200001B
  public class DOText : Everlasting.DOTweenEx.DOTweener
  {
    // 0x0400005A
    UnityEngine.UI.Text target;
    // 0x0400005B
    string endValue;
    // 0x0400005C
    bool richTextEnabled;
    // 0x0400005D
    DG.Tweening.ScrambleMode scrambleMode;
    // 0x0400005E
    string scrambleString;
    // 0x06000064  slot 4  RVA 0x04EEC030
    protected virtual DG.Tweening.Tween CreateTween();
    // 0x06000065  slot 65535  RVA 0x04EEC0E8
    public void .ctor();
  }
}

namespace Everlasting.DOTweenEx
{
  // token 0x0200001C
  public class DOTextFade : Everlasting.DOTweenEx.DOTweener
  {
    // 0x0400005F
    UnityEngine.UI.Text target;
    // 0x04000060
    float endValue;
    // 0x06000066  slot 4  RVA 0x04EEC0F4
    protected virtual DG.Tweening.Tween CreateTween();
    // 0x06000067  slot 65535  RVA 0x04EEC1A0
    public void .ctor();
  }
}

namespace Everlasting.DOTweenEx
{
  // token 0x0200001D
  public class DOTransformLocalMove : Everlasting.DOTweenEx.DOTweener
  {
    // 0x04000061
    UnityEngine.Transform target;
    // 0x04000062
    UnityEngine.Vector3 endValue;
    // 0x04000063
    bool snapping;
    // 0x04000064
    DG.Tweening.AxisConstraint axisConstraint;
    // 0x06000068  slot 4  RVA 0x04EEC1A4
    protected virtual DG.Tweening.Tween CreateTween();
    // 0x06000069  slot 65535  RVA 0x04EEC26C
    public void .ctor();
  }
}

namespace Everlasting.DOTweenEx
{
  // token 0x0200001E
  public class DOTransformLocalRotate : Everlasting.DOTweenEx.DOTweener
  {
    // 0x04000065
    UnityEngine.Transform target;
    // 0x04000066
    UnityEngine.Vector3 endValue;
    // 0x04000067
    DG.Tweening.RotateMode rotateMode;
    // 0x04000068
    DG.Tweening.AxisConstraint axisConstraint;
    // 0x0600006A  slot 4  RVA 0x04EEC278
    protected virtual DG.Tweening.Tween CreateTween();
    // 0x0600006B  slot 65535  RVA 0x04EEC348
    public void .ctor();
  }
}

namespace Everlasting.DOTweenEx
{
  // token 0x0200001F
  public class DOTransformMove : Everlasting.DOTweenEx.DOTweener
  {
    // 0x04000069
    UnityEngine.Transform target;
    // 0x0400006A
    UnityEngine.Vector3 endValue;
    // 0x0400006B
    bool snapping;
    // 0x0400006C
    DG.Tweening.AxisConstraint axisConstraint;
    // 0x0600006C  slot 4  RVA 0x04EEC354
    protected virtual DG.Tweening.Tween CreateTween();
    // 0x0600006D  slot 65535  RVA 0x04EEC41C
    public void .ctor();
  }
}

namespace Everlasting.DOTweenEx
{
  // token 0x02000020
  public class DOTransformPunchPosition : Everlasting.DOTweenEx.DOTweener
  {
    // 0x0400006D
    UnityEngine.Transform target;
    // 0x0400006E
    UnityEngine.Vector3 endValue;
    // 0x0400006F
    int vibrato;
    // 0x04000070
    float elasticity;
    // 0x04000071
    bool snapping;
    // 0x0600006E  slot 4  RVA 0x04EEC428
    protected virtual DG.Tweening.Tween CreateTween();
    // 0x0600006F  slot 65535  RVA 0x04EEC4E4
    public void .ctor();
  }
}

namespace Everlasting.DOTweenEx
{
  // token 0x02000021
  public class DOTransformPunchRotation : Everlasting.DOTweenEx.DOTweener
  {
    // 0x04000072
    UnityEngine.Transform target;
    // 0x04000073
    UnityEngine.Vector3 endValue;
    // 0x04000074
    int vibrato;
    // 0x04000075
    float elasticity;
    // 0x06000070  slot 4  RVA 0x04EEC4F4
    protected virtual DG.Tweening.Tween CreateTween();
    // 0x06000071  slot 65535  RVA 0x04EEC5AC
    public void .ctor();
  }
}

namespace Everlasting.DOTweenEx
{
  // token 0x02000022
  public class DOTransformPunchScale : Everlasting.DOTweenEx.DOTweener
  {
    // 0x04000076
    UnityEngine.Transform target;
    // 0x04000077
    UnityEngine.Vector3 endValue;
    // 0x04000078
    int vibrato;
    // 0x04000079
    float elasticity;
    // 0x06000072  slot 4  RVA 0x04EEC5BC
    protected virtual DG.Tweening.Tween CreateTween();
    // 0x06000073  slot 65535  RVA 0x04EEC674
    public void .ctor();
  }
}

namespace Everlasting.DOTweenEx
{
  // token 0x02000023
  public class DOTransformScale : Everlasting.DOTweenEx.DOTweener
  {
    // 0x0400007A
    UnityEngine.Transform target;
    // 0x0400007B
    UnityEngine.Vector3 endValue;
    // 0x0400007C
    DG.Tweening.AxisConstraint axisConstraint;
    // 0x06000074  slot 4  RVA 0x04EEC684
    protected virtual DG.Tweening.Tween CreateTween();
    // 0x06000075  slot 65535  RVA 0x04EEC748
    public void .ctor();
  }
}

namespace Everlasting.DOTweenEx
{
  // token 0x02000024
  public class DOTransformShakePosition : Everlasting.DOTweenEx.DOTweener
  {
    // 0x0400007D
    UnityEngine.Transform target;
    // 0x0400007E
    UnityEngine.Vector3 strength;
    // 0x0400007F
    int vibrato;
    // 0x04000080
    float randomness;
    // 0x04000081
    bool snapping;
    // 0x06000076  slot 4  RVA 0x04EEC754
    protected virtual DG.Tweening.Tween CreateTween();
    // 0x06000077  slot 65535  RVA 0x04EEC814
    public void .ctor();
  }
}

namespace Everlasting.DOTweenEx
{
  // token 0x02000025
  public class DOTransformShakeRotation : Everlasting.DOTweenEx.DOTweener
  {
    // 0x04000082
    UnityEngine.Transform target;
    // 0x04000083
    UnityEngine.Vector3 strength;
    // 0x04000084
    int vibrato;
    // 0x04000085
    float randomness;
    // 0x06000078  slot 4  RVA 0x04EEC850
    protected virtual DG.Tweening.Tween CreateTween();
    // 0x06000079  slot 65535  RVA 0x04EEC90C
    public void .ctor();
  }
}

namespace Everlasting.DOTweenEx
{
  // token 0x02000026
  public class DOTransformShakeScale : Everlasting.DOTweenEx.DOTweener
  {
    // 0x04000086
    UnityEngine.Transform target;
    // 0x04000087
    UnityEngine.Vector3 strength;
    // 0x04000088
    int vibrato;
    // 0x04000089
    float randomness;
    // 0x0600007A  slot 4  RVA 0x04EEC948
    protected virtual DG.Tweening.Tween CreateTween();
    // 0x0600007B  slot 65535  RVA 0x04EECA04
    public void .ctor();
  }
}

namespace Everlasting.DOTweenEx
{
  // token 0x02000027
  public class DoImageFillAmount : Everlasting.DOTweenEx.DOTweener
  {
    // 0x0400008A
    UnityEngine.UI.Image target;
    // 0x0400008B
    float endValue;
    // 0x0600007C  slot 4  RVA 0x04EEDABC
    protected virtual DG.Tweening.Tween CreateTween();
    // 0x0600007D  slot 65535  RVA 0x04EEDB68
    public void .ctor();
  }
}