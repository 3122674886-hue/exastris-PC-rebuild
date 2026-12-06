// FancyScrollView.dll (10 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace FancyScrollView
{
  // token 0x02000002
  public sealed enum MovementDirection
  {
    // 0x04000001
    int value__;
    // 0x04000002
    FancyScrollView.MovementDirection Left;
    // 0x04000003
    FancyScrollView.MovementDirection Right;
    // 0x04000004
    FancyScrollView.MovementDirection Up;
    // 0x04000005
    FancyScrollView.MovementDirection Down;
  }
}

namespace FancyScrollView
{
  // token 0x02000003
  public sealed enum MovementType
  {
    // 0x04000006
    int value__;
    // 0x04000007
    FancyScrollView.MovementType Unrestricted;
    // 0x04000008
    FancyScrollView.MovementType Elastic;
    // 0x04000009
    FancyScrollView.MovementType Clamped;
  }
}

namespace FancyScrollView
{
  // token 0x02000004
  public sealed enum ScrollDirection
  {
    // 0x0400000A
    int value__;
    // 0x0400000B
    FancyScrollView.ScrollDirection Vertical;
    // 0x0400000C
    FancyScrollView.ScrollDirection Horizontal;
  }
}

  // token 0x02000006
  private class Snap
  {
    // 0x04000024
    bool Enable;
    // 0x04000025
    float VelocityThreshold;
    // 0x04000026
    float Duration;
    // 0x04000027
    EasingCore.Ease Easing;
    // 0x0600002D  slot 65535  RVA 0x04F23740
    public void .ctor();
  }

  // token 0x02000007
  private class AutoScrollState
  {
    // 0x04000028
    bool Enable;
    // 0x04000029
    bool Elastic;
    // 0x0400002A
    float Duration;
    // 0x0400002B
    EasingCore.EasingFunction EasingFunction;
    // 0x0400002C
    float StartTime;
    // 0x0400002D
    float EndPosition;
    // 0x0400002E
    System.Action OnComplete;
    // 0x0600002E  slot 65535  RVA 0x04F2250C
    public void Reset();
    // 0x0600002F  slot 65535  RVA 0x04F23630
    public void Complete();
    // 0x06000030  slot 65535  RVA 0x04F23748
    public void .ctor();
  }

namespace FancyScrollView
{
  // token 0x02000005
  public class Scroller : UnityEngine.EventSystems.UIBehaviour
  {
    // 0x0400000D
    UnityEngine.RectTransform viewport;
    // 0x0400000E
    FancyScrollView.ScrollDirection scrollDirection;
    // 0x0400000F
    FancyScrollView.MovementType movementType;
    // 0x04000010
    float elasticity;
    // 0x04000011
    float scrollSensitivity;
    // 0x04000012
    bool inertia;
    // 0x04000013
    float decelerationRate;
    // 0x04000014
    Snap snap;
    // 0x04000015
    bool draggable;
    // 0x04000016
    UnityEngine.UI.Scrollbar scrollbar;
    // 0x04000017
    AutoScrollState autoScrollState;
    // 0x04000018
    System.Action<float> onValueChanged;
    // 0x04000019
    System.Action<int> onSelectionChanged;
    // 0x0400001A
    UnityEngine.Vector2 beginDragPointerPosition;
    // 0x0400001B
    float scrollStartPosition;
    // 0x0400001C
    float prevPosition;
    // 0x0400001D
    float currentPosition;
    // 0x0400001E
    int totalCount;
    // 0x0400001F
    bool hold;
    // 0x04000020
    bool scrolling;
    // 0x04000021
    bool dragging;
    // 0x04000022
    float velocity;
    // 0x04000023
    EasingCore.EasingFunction DefaultEasingFunction;
    // 0x06000001  slot 65535  RVA 0x04F22390
    public float get_ViewportSize();
    // 0x06000002  slot 65535  RVA 0x04F223EC
    public FancyScrollView.ScrollDirection get_ScrollDirection();
    // 0x06000003  slot 65535  RVA 0x04F223F4
    public FancyScrollView.MovementType get_MovementType();
    // 0x06000004  slot 65535  RVA 0x04F223FC
    public void set_MovementType(FancyScrollView.MovementType value);
    // 0x06000005  slot 65535  RVA 0x04F22404
    public float get_Elasticity();
    // 0x06000006  slot 65535  RVA 0x04F2240C
    public void set_Elasticity(float value);
    // 0x06000007  slot 65535  RVA 0x04F22414
    public float get_ScrollSensitivity();
    // 0x06000008  slot 65535  RVA 0x04F2241C
    public void set_ScrollSensitivity(float value);
    // 0x06000009  slot 65535  RVA 0x04F22424
    public bool get_Inertia();
    // 0x0600000A  slot 65535  RVA 0x04F2242C
    public void set_Inertia(bool value);
    // 0x0600000B  slot 65535  RVA 0x04F22438
    public float get_DecelerationRate();
    // 0x0600000C  slot 65535  RVA 0x04F22440
    public void set_DecelerationRate(float value);
    // 0x0600000D  slot 65535  RVA 0x04F22448
    public bool get_SnapEnabled();
    // 0x0600000E  slot 65535  RVA 0x04F22464
    public void set_SnapEnabled(bool value);
    // 0x0600000F  slot 65535  RVA 0x04F22484
    public bool get_Draggable();
    // 0x06000010  slot 65535  RVA 0x04F224A4
    public void set_Draggable(bool value);
    // 0x06000011  slot 65535  RVA 0x04F224B0
    public UnityEngine.UI.Scrollbar get_Scrollbar();
    // 0x06000012  slot 65535  RVA 0x04F224B8
    public float get_Position();
    // 0x06000013  slot 65535  RVA 0x04F224C0
    public void set_Position(float value);
    // 0x06000014  slot 6  RVA 0x04F22698
    protected virtual void Start();
    // 0x06000015  slot 65535  RVA 0x04F227B8
    public void OnValueChanged(System.Action<float> callback);
    // 0x06000016  slot 65535  RVA 0x04F227C0
    public void OnSelectionChanged(System.Action<int> callback);
    // 0x06000017  slot 65535  RVA 0x04F227C8
    public void SetTotalCount(int totalCount);
    // 0x06000018  slot 65535  RVA 0x04F227D0
    public void ScrollTo(float position, float duration, System.Action onComplete);
    // 0x06000019  slot 65535  RVA 0x04F2281C
    public void ScrollTo(float position, float duration, EasingCore.Ease easing, System.Action onComplete);
    // 0x0600001A  slot 65535  RVA 0x04F22868
    public void ScrollTo(float position, float duration, EasingCore.EasingFunction easingFunction, System.Action onComplete);
    // 0x0600001B  slot 65535  RVA 0x04F22B5C
    public void JumpTo(int index);
    // 0x0600001C  slot 65535  RVA 0x04F22BEC
    public FancyScrollView.MovementDirection GetMovementDirection(int sourceIndex, int destIndex);
    // 0x0600001D  slot 18  RVA 0x04F22C3C
    private virtual sealed void UnityEngine.EventSystems.IPointerDownHandler.OnPointerDown(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x0600001E  slot 17  RVA 0x04F22C90
    private virtual sealed void UnityEngine.EventSystems.IPointerUpHandler.OnPointerUp(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x0600001F  slot 22  RVA 0x04F22D60
    private virtual sealed void UnityEngine.EventSystems.IScrollHandler.OnScroll(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x06000020  slot 19  RVA 0x04F22ECC
    private virtual sealed void UnityEngine.EventSystems.IBeginDragHandler.OnBeginDrag(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x06000021  slot 21  RVA 0x04F22FC8
    private virtual sealed void UnityEngine.EventSystems.IDragHandler.OnDrag(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x06000022  slot 20  RVA 0x04F231E0
    private virtual sealed void UnityEngine.EventSystems.IEndDragHandler.OnEndDrag(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x06000023  slot 65535  RVA 0x04F22E8C
    private float CalculateOffset(float position);
    // 0x06000024  slot 65535  RVA 0x04F2258C
    private void UpdatePosition(float position, bool updateScrollbar);
    // 0x06000025  slot 65535  RVA 0x04F22AEC
    private void UpdateSelection(int index);
    // 0x06000026  slot 65535  RVA 0x04F23190
    private float RubberDelta(float overStretching, float viewSize);
    // 0x06000027  slot 65535  RVA 0x04F23218
    private void Update();
    // 0x06000028  slot 65535  RVA 0x04F22A40
    private float CalculateMovementAmount(float sourcePosition, float destPosition);
    // 0x06000029  slot 65535  RVA 0x04F229F0
    private float CircularPosition(float p, int size);
    // 0x0600002A  slot 65535  RVA 0x04F23660
    public void .ctor();
    // 0x0600002B  slot 65535  RVA 0x04F23750
    private static void .cctor();
    // 0x0600002C  slot 65535  RVA 0x04F237A4
    private void <Start>b__55_0(float x);
    // 0x17000001
    public T ViewportSize { get; set; }
    // 0x17000002
    public T ScrollDirection { get; set; }
    // 0x17000003
    public T MovementType { get; set; }
    // 0x17000004
    public T Elasticity { get; set; }
    // 0x17000005
    public T ScrollSensitivity { get; set; }
    // 0x17000006
    public T Inertia { get; set; }
    // 0x17000007
    public T DecelerationRate { get; set; }
    // 0x17000008
    public TProcessor SnapEnabled { get; set; }
    // 0x17000009
    public FieldType Draggable { get; set; }
    // 0x1700000A
    public ReturnType Scrollbar { get; set; }
    // 0x1700000B
    public FieldType Position { get; set; }
  }
}

namespace EasingCore
{
  // token 0x02000008
  public sealed enum Ease
  {
    // 0x0400002F
    int value__;
    // 0x04000030
    EasingCore.Ease Linear;
    // 0x04000031
    EasingCore.Ease InBack;
    // 0x04000032
    EasingCore.Ease InBounce;
    // 0x04000033
    EasingCore.Ease InCirc;
    // 0x04000034
    EasingCore.Ease InCubic;
    // 0x04000035
    EasingCore.Ease InElastic;
    // 0x04000036
    EasingCore.Ease InExpo;
    // 0x04000037
    EasingCore.Ease InQuad;
    // 0x04000038
    EasingCore.Ease InQuart;
    // 0x04000039
    EasingCore.Ease InQuint;
    // 0x0400003A
    EasingCore.Ease InSine;
    // 0x0400003B
    EasingCore.Ease OutBack;
    // 0x0400003C
    EasingCore.Ease OutBounce;
    // 0x0400003D
    EasingCore.Ease OutCirc;
    // 0x0400003E
    EasingCore.Ease OutCubic;
    // 0x0400003F
    EasingCore.Ease OutElastic;
    // 0x04000040
    EasingCore.Ease OutExpo;
    // 0x04000041
    EasingCore.Ease OutQuad;
    // 0x04000042
    EasingCore.Ease OutQuart;
    // 0x04000043
    EasingCore.Ease OutQuint;
    // 0x04000044
    EasingCore.Ease OutSine;
    // 0x04000045
    EasingCore.Ease InOutBack;
    // 0x04000046
    EasingCore.Ease InOutBounce;
    // 0x04000047
    EasingCore.Ease InOutCirc;
    // 0x04000048
    EasingCore.Ease InOutCubic;
    // 0x04000049
    EasingCore.Ease InOutElastic;
    // 0x0400004A
    EasingCore.Ease InOutExpo;
    // 0x0400004B
    EasingCore.Ease InOutQuad;
    // 0x0400004C
    EasingCore.Ease InOutQuart;
    // 0x0400004D
    EasingCore.Ease InOutQuint;
    // 0x0400004E
    EasingCore.Ease InOutSine;
  }
}

namespace EasingCore
{
  // token 0x02000009
  public sealed class EasingFunction : System.MulticastDelegate
  {
    // 0x06000031  slot 65535  RVA 0x04F21860
    public void .ctor(object object, System.IntPtr method);
    // 0x06000032  slot 13  RVA 0x04F220A0
    public virtual float Invoke(float t);
    // 0x06000033  slot 14  RVA 0x04F222DC
    public virtual System.IAsyncResult BeginInvoke(float t, System.AsyncCallback callback, object object);
    // 0x06000034  slot 15  RVA 0x04F22364
    public virtual float EndInvoke(System.IAsyncResult result);
  }
}

namespace EasingCore
{
  // token 0x0200000A
  public sealed interface Easing
  {
    // 0x06000035  slot 65535  RVA 0x04F2131C
    public static EasingCore.EasingFunction Get(EasingCore.Ease type);
    // 0x06000036  slot 65535  RVA 0x04F218C0
    internal static float <Get>g__linear|0_0(float t);
    // 0x06000037  slot 65535  RVA 0x04F218C4
    internal static float <Get>g__inBack|0_1(float t);
    // 0x06000038  slot 65535  RVA 0x04F21900
    internal static float <Get>g__outBack|0_2(float t);
    // 0x06000039  slot 65535  RVA 0x04F21944
    internal static float <Get>g__inOutBack|0_3(float t);
    // 0x0600003A  slot 65535  RVA 0x04F219D8
    internal static float <Get>g__inBounce|0_4(float t);
    // 0x0600003B  slot 65535  RVA 0x04F21A00
    internal static float <Get>g__outBounce|0_5(float t);
    // 0x0600003C  slot 65535  RVA 0x04F21AB8
    internal static float <Get>g__inOutBounce|0_6(float t);
    // 0x0600003D  slot 65535  RVA 0x04F21B0C
    internal static float <Get>g__inCirc|0_7(float t);
    // 0x0600003E  slot 65535  RVA 0x04F21B48
    internal static float <Get>g__outCirc|0_8(float t);
    // 0x0600003F  slot 65535  RVA 0x04F21B6C
    internal static float <Get>g__inOutCirc|0_9(float t);
    // 0x06000040  slot 65535  RVA 0x04F21BF8
    internal static float <Get>g__inCubic|0_10(float t);
    // 0x06000041  slot 65535  RVA 0x04F21C04
    internal static float <Get>g__outCubic|0_11(float t);
    // 0x06000042  slot 65535  RVA 0x04F21C20
    internal static float <Get>g__inOutCubic|0_12(float t);
    // 0x06000043  slot 65535  RVA 0x04F21C64
    internal static float <Get>g__inElastic|0_13(float t);
    // 0x06000044  slot 65535  RVA 0x04F21CAC
    internal static float <Get>g__outElastic|0_14(float t);
    // 0x06000045  slot 65535  RVA 0x04F21D00
    internal static float <Get>g__inOutElastic|0_15(float t);
    // 0x06000046  slot 65535  RVA 0x04F21DA4
    internal static float <Get>g__inExpo|0_16(float t);
    // 0x06000047  slot 65535  RVA 0x04F21DF4
    internal static float <Get>g__outExpo|0_17(float t);
    // 0x06000048  slot 65535  RVA 0x04F21E3C
    internal static float <Get>g__inOutExpo|0_18(float v);
    // 0x06000049  slot 65535  RVA 0x04F21ED0
    internal static float <Get>g__inQuad|0_19(float t);
    // 0x0600004A  slot 65535  RVA 0x04F21ED8
    internal static float <Get>g__outQuad|0_20(float t);
    // 0x0600004B  slot 65535  RVA 0x04F21EE8
    internal static float <Get>g__inOutQuad|0_21(float t);
    // 0x0600004C  slot 65535  RVA 0x04F21F24
    internal static float <Get>g__inQuart|0_22(float t);
    // 0x0600004D  slot 65535  RVA 0x04F21F34
    internal static float <Get>g__outQuart|0_23(float t);
    // 0x0600004E  slot 65535  RVA 0x04F21F58
    internal static float <Get>g__inOutQuart|0_24(float t);
    // 0x0600004F  slot 65535  RVA 0x04F21FA4
    internal static float <Get>g__inQuint|0_25(float t);
    // 0x06000050  slot 65535  RVA 0x04F21FB8
    internal static float <Get>g__outQuint|0_26(float t);
    // 0x06000051  slot 65535  RVA 0x04F21FDC
    internal static float <Get>g__inOutQuint|0_27(float t);
    // 0x06000052  slot 65535  RVA 0x04F22030
    internal static float <Get>g__inSine|0_28(float t);
    // 0x06000053  slot 65535  RVA 0x04F22060
    internal static float <Get>g__outSine|0_29(float t);
    // 0x06000054  slot 65535  RVA 0x04F22070
    internal static float <Get>g__inOutSine|0_30(float t);
  }
}