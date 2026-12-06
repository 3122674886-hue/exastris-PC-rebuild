// UnityEngine.UI.dll (196 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace UnityEngine.UI
{
  // token 0x02000002
  public class AnimationTriggers
  {
    // 0x04000001
    string kDefaultNormalAnimName;
    // 0x04000002
    string kDefaultHighlightedAnimName;
    // 0x04000003
    string kDefaultPressedAnimName;
    // 0x04000004
    string kDefaultSelectedAnimName;
    // 0x04000005
    string kDefaultDisabledAnimName;
    // 0x04000006
    string m_NormalTrigger;
    // 0x04000007
    string m_HighlightedTrigger;
    // 0x04000008
    string m_PressedTrigger;
    // 0x04000009
    string m_SelectedTrigger;
    // 0x0400000A
    string m_DisabledTrigger;
    // 0x06000001  slot 65535  RVA 0x0328D3D0
    public string get_normalTrigger();
    // 0x06000002  slot 65535  RVA 0x0328D3D8
    public void set_normalTrigger(string value);
    // 0x06000003  slot 65535  RVA 0x0328D3E0
    public string get_highlightedTrigger();
    // 0x06000004  slot 65535  RVA 0x0328D3E8
    public void set_highlightedTrigger(string value);
    // 0x06000005  slot 65535  RVA 0x0328D3F0
    public string get_pressedTrigger();
    // 0x06000006  slot 65535  RVA 0x0328D3F8
    public void set_pressedTrigger(string value);
    // 0x06000007  slot 65535  RVA 0x0328D400
    public string get_selectedTrigger();
    // 0x06000008  slot 65535  RVA 0x0328D408
    public void set_selectedTrigger(string value);
    // 0x06000009  slot 65535  RVA 0x0328D410
    public string get_disabledTrigger();
    // 0x0600000A  slot 65535  RVA 0x0328D418
    public void set_disabledTrigger(string value);
    // 0x0600000B  slot 65535  RVA 0x0328D420
    public void .ctor();
    // 0x17000001
    public T normalTrigger { get; set; }
    // 0x17000002
    public T highlightedTrigger { get; set; }
    // 0x17000003
    public T pressedTrigger { get; set; }
    // 0x17000004
    public T selectedTrigger { get; set; }
    // 0x17000005
    public T disabledTrigger { get; set; }
  }
}

  // token 0x02000004
  public class ButtonClickedEvent : UnityEngine.Events.UnityEvent
  {
    // 0x06000013  slot 65535  RVA 0x04814C00
    public void .ctor();
  }

  // token 0x02000005
  private sealed class <OnFinishSubmit>d__9
  {
    // 0x0400000C
    int <>1__state;
    // 0x0400000D
    object <>2__current;
    // 0x0400000E
    UnityEngine.UI.Button <>4__this;
    // 0x0400000F
    float <fadeTime>5__2;
    // 0x04000010
    float <elapsedTime>5__3;
    // 0x06000014  slot 65535  RVA 0x04814AC0
    public void .ctor(int <>1__state);
    // 0x06000015  slot 5  RVA 0x04814AEC
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000016  slot 6  RVA 0x04814AF0
    private virtual sealed bool MoveNext();
    // 0x06000017  slot 4  RVA 0x04814BB0
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x06000018  slot 8  RVA 0x04814BB8
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000019  slot 7  RVA 0x04814BF8
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x17000007
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x17000008
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace UnityEngine.UI
{
  // token 0x02000003
  public class Button : UnityEngine.UI.Selectable
  {
    // 0x0400000B
    ButtonClickedEvent m_OnClick;
    // 0x0600000C  slot 65535  RVA 0x0328FB48
    protected void .ctor();
    // 0x0600000D  slot 65535  RVA 0x0328FBD8
    public ButtonClickedEvent get_onClick();
    // 0x0600000E  slot 65535  RVA 0x0328FBE0
    public void set_onClick(ButtonClickedEvent value);
    // 0x0600000F  slot 65535  RVA 0x0328FBE8
    private void Press();
    // 0x06000010  slot 41  RVA 0x0328FC84
    public virtual void OnPointerClick(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x06000011  slot 42  RVA 0x0328FCA4
    public virtual void OnSubmit(UnityEngine.EventSystems.BaseEventData eventData);
    // 0x06000012  slot 65535  RVA 0x0328FD2C
    private System.Collections.IEnumerator OnFinishSubmit();
    // 0x17000006
    public T onClick { get; set; }
  }
}

namespace UnityEngine.UI
{
  // token 0x02000006
  public sealed enum CanvasUpdate
  {
    // 0x04000011
    int value__;
    // 0x04000012
    UnityEngine.UI.CanvasUpdate Prelayout;
    // 0x04000013
    UnityEngine.UI.CanvasUpdate Layout;
    // 0x04000014
    UnityEngine.UI.CanvasUpdate PostLayout;
    // 0x04000015
    UnityEngine.UI.CanvasUpdate PreRender;
    // 0x04000016
    UnityEngine.UI.CanvasUpdate LatePreRender;
    // 0x04000017
    UnityEngine.UI.CanvasUpdate MaxUpdateValue;
  }
}

namespace UnityEngine.UI
{
  // token 0x02000007
  public interface ICanvasElement
  {
    // 0x0600001A  slot 0  no body
    public virtual void Rebuild(UnityEngine.UI.CanvasUpdate executing);
    // 0x0600001B  slot 1  no body
    public virtual UnityEngine.Transform get_transform();
    // 0x0600001C  slot 2  no body
    public virtual void LayoutComplete();
    // 0x0600001D  slot 3  no body
    public virtual void GraphicUpdateComplete();
    // 0x0600001E  slot 4  no body
    public virtual bool IsDestroyed();
    // 0x17000009
    public T transform { get; set; }
  }
}

namespace UnityEngine.UI
{
  // token 0x02000008
  public class CanvasUpdateRegistry
  {
    // 0x04000018
    UnityEngine.UI.CanvasUpdateRegistry s_Instance;
    // 0x04000019
    bool m_PerformingLayoutUpdate;
    // 0x0400001A
    bool m_PerformingGraphicUpdate;
    // 0x0400001B
    string[] m_CanvasUpdateProfilerStrings;
    // 0x0400001C
    string m_CullingUpdateProfilerString;
    // 0x0400001D
    UnityEngine.UI.Collections.IndexedSet<UnityEngine.UI.ICanvasElement> m_LayoutRebuildQueue;
    // 0x0400001E
    UnityEngine.UI.Collections.IndexedSet<UnityEngine.UI.ICanvasElement> m_GraphicRebuildQueue;
    // 0x0400001F
    System.Comparison<UnityEngine.UI.ICanvasElement> s_SortLayoutFunction;
    // 0x0600001F  slot 65535  RVA 0x03290504
    protected void .ctor();
    // 0x06000020  slot 65535  RVA 0x03290770
    public static UnityEngine.UI.CanvasUpdateRegistry get_instance();
    // 0x06000021  slot 65535  RVA 0x0329082C
    private bool ObjectValidForUpdate(UnityEngine.UI.ICanvasElement element);
    // 0x06000022  slot 65535  RVA 0x03290908
    private void CleanInvalidItems();
    // 0x06000023  slot 65535  RVA 0x03290C24
    private void PerformUpdate();
    // 0x06000024  slot 65535  RVA 0x03291530
    private static int ParentCount(UnityEngine.Transform child);
    // 0x06000025  slot 65535  RVA 0x0329160C
    private static int SortLayoutList(UnityEngine.UI.ICanvasElement x, UnityEngine.UI.ICanvasElement y);
    // 0x06000026  slot 65535  RVA 0x03291780
    public static void RegisterCanvasElementForLayoutRebuild(UnityEngine.UI.ICanvasElement element);
    // 0x06000027  slot 65535  RVA 0x03291890
    public static bool TryRegisterCanvasElementForLayoutRebuild(UnityEngine.UI.ICanvasElement element);
    // 0x06000028  slot 65535  RVA 0x032917EC
    private bool InternalRegisterCanvasElementForLayoutRebuild(UnityEngine.UI.ICanvasElement element);
    // 0x06000029  slot 65535  RVA 0x032918FC
    public static void RegisterCanvasElementForGraphicRebuild(UnityEngine.UI.ICanvasElement element);
    // 0x0600002A  slot 65535  RVA 0x03291A4C
    public static bool TryRegisterCanvasElementForGraphicRebuild(UnityEngine.UI.ICanvasElement element);
    // 0x0600002B  slot 65535  RVA 0x03291968
    private bool InternalRegisterCanvasElementForGraphicRebuild(UnityEngine.UI.ICanvasElement element);
    // 0x0600002C  slot 65535  RVA 0x03291AB8
    public static void UnRegisterCanvasElementForRebuild(UnityEngine.UI.ICanvasElement element);
    // 0x0600002D  slot 65535  RVA 0x03291B34
    private void InternalUnRegisterCanvasElementForLayoutRebuild(UnityEngine.UI.ICanvasElement element);
    // 0x0600002E  slot 65535  RVA 0x03291CC0
    private void InternalUnRegisterCanvasElementForGraphicRebuild(UnityEngine.UI.ICanvasElement element);
    // 0x0600002F  slot 65535  RVA 0x03291E4C
    public static bool IsRebuildingLayout();
    // 0x06000030  slot 65535  RVA 0x03291EB4
    public static bool IsRebuildingGraphics();
    // 0x06000031  slot 65535  RVA 0x03291F1C
    private static void .cctor();
    // 0x1700000A
    public T instance { get; set; }
  }
}

namespace UnityEngine.UI
{
  // token 0x02000009
  public sealed struct ColorBlock
  {
    // 0x04000020
    UnityEngine.Color m_NormalColor;
    // 0x04000021
    UnityEngine.Color m_HighlightedColor;
    // 0x04000022
    UnityEngine.Color m_PressedColor;
    // 0x04000023
    UnityEngine.Color m_SelectedColor;
    // 0x04000024
    UnityEngine.Color m_DisabledColor;
    // 0x04000025
    float m_ColorMultiplier;
    // 0x04000026
    float m_FadeDuration;
    // 0x04000027
    UnityEngine.UI.ColorBlock defaultColorBlock;
    // 0x06000032  slot 65535  RVA 0x03292398
    public UnityEngine.Color get_normalColor();
    // 0x06000033  slot 65535  RVA 0x032923A4
    public void set_normalColor(UnityEngine.Color value);
    // 0x06000034  slot 65535  RVA 0x032923B0
    public UnityEngine.Color get_highlightedColor();
    // 0x06000035  slot 65535  RVA 0x032923BC
    public void set_highlightedColor(UnityEngine.Color value);
    // 0x06000036  slot 65535  RVA 0x032923C8
    public UnityEngine.Color get_pressedColor();
    // 0x06000037  slot 65535  RVA 0x032923D4
    public void set_pressedColor(UnityEngine.Color value);
    // 0x06000038  slot 65535  RVA 0x032923E0
    public UnityEngine.Color get_selectedColor();
    // 0x06000039  slot 65535  RVA 0x032923EC
    public void set_selectedColor(UnityEngine.Color value);
    // 0x0600003A  slot 65535  RVA 0x032923F8
    public UnityEngine.Color get_disabledColor();
    // 0x0600003B  slot 65535  RVA 0x03292404
    public void set_disabledColor(UnityEngine.Color value);
    // 0x0600003C  slot 65535  RVA 0x03292410
    public float get_colorMultiplier();
    // 0x0600003D  slot 65535  RVA 0x03292418
    public void set_colorMultiplier(float value);
    // 0x0600003E  slot 65535  RVA 0x03292420
    public float get_fadeDuration();
    // 0x0600003F  slot 65535  RVA 0x03292428
    public void set_fadeDuration(float value);
    // 0x06000040  slot 65535  RVA 0x03292430
    private static void .cctor();
    // 0x06000041  slot 0  RVA 0x03292614
    public virtual bool Equals(object obj);
    // 0x06000042  slot 4  RVA 0x032926B0
    public virtual sealed bool Equals(UnityEngine.UI.ColorBlock other);
    // 0x06000043  slot 65535  RVA 0x03292784
    public static bool op_Equality(UnityEngine.UI.ColorBlock point1, UnityEngine.UI.ColorBlock point2);
    // 0x06000044  slot 65535  RVA 0x032927C4
    public static bool op_Inequality(UnityEngine.UI.ColorBlock point1, UnityEngine.UI.ColorBlock point2);
    // 0x06000045  slot 2  RVA 0x03292808
    public virtual int GetHashCode();
    // 0x1700000B
    public T normalColor { get; set; }
    // 0x1700000C
    public T highlightedColor { get; set; }
    // 0x1700000D
    public T pressedColor { get; set; }
    // 0x1700000E
    public T selectedColor { get; set; }
    // 0x1700000F
    public T disabledColor { get; set; }
    // 0x17000010
    public T colorMultiplier { get; set; }
    // 0x17000011
    public TProcessor fadeDuration { get; set; }
  }
}

namespace UnityEngine.UI
{
  // token 0x0200000A
  public class ClipperRegistry
  {
    // 0x04000028
    UnityEngine.UI.ClipperRegistry s_Instance;
    // 0x04000029
    UnityEngine.UI.Collections.IndexedSet<UnityEngine.UI.IClipper> m_Clippers;
    // 0x06000046  slot 65535  RVA 0x03291FC0
    protected void .ctor();
    // 0x06000047  slot 65535  RVA 0x03291390
    public static UnityEngine.UI.ClipperRegistry get_instance();
    // 0x06000048  slot 65535  RVA 0x03291408
    public void Cull();
    // 0x06000049  slot 65535  RVA 0x03292038
    public static void Register(UnityEngine.UI.IClipper c);
    // 0x0600004A  slot 65535  RVA 0x032920A8
    public static void Unregister(UnityEngine.UI.IClipper c);
    // 0x17000012
    public T instance { get; set; }
  }
}

namespace UnityEngine.UI
{
  // token 0x0200000B
  public sealed interface Clipping
  {
    // 0x0600004B  slot 65535  RVA 0x03292108
    public static UnityEngine.Rect FindCullAndClipWorldRect(System.Collections.Generic.List<UnityEngine.UI.RectMask2D> rectMaskParents, bool validRect);
  }
}

namespace UnityEngine.UI
{
  // token 0x0200000C
  public interface IClipper
  {
    // 0x0600004C  slot 0  no body
    public virtual void PerformClipping();
  }
}

namespace UnityEngine.UI
{
  // token 0x0200000D
  public interface IClippable
  {
    // 0x0600004D  slot 0  no body
    public virtual UnityEngine.GameObject get_gameObject();
    // 0x0600004E  slot 1  no body
    public virtual void RecalculateClipping();
    // 0x0600004F  slot 2  no body
    public virtual UnityEngine.RectTransform get_rectTransform();
    // 0x06000050  slot 3  no body
    public virtual void Cull(UnityEngine.Rect clipRect, bool validRect);
    // 0x06000051  slot 4  no body
    public virtual void SetClipRect(UnityEngine.Rect value, bool validRect);
    // 0x06000052  slot 5  no body
    public virtual void SetClipSoftness(UnityEngine.Vector2 clipSoftness);
    // 0x17000013
    public T gameObject { get; set; }
    // 0x17000014
    public T rectTransform { get; set; }
  }
}

namespace UnityEngine.UI
{
  // token 0x0200000E
  internal class RectangularVertexClipper
  {
    // 0x0400002A
    UnityEngine.Vector3[] m_WorldCorners;
    // 0x0400002B
    UnityEngine.Vector3[] m_CanvasCorners;
    // 0x06000053  slot 65535  RVA 0x03F2116C
    public UnityEngine.Rect GetCanvasRect(UnityEngine.RectTransform t, UnityEngine.Canvas c);
    // 0x06000054  slot 65535  RVA 0x03F21440
    public void .ctor();
  }
}

  // token 0x02000010
  public interface IFactoryControls
  {
    // 0x06000068  slot 0  no body
    public virtual UnityEngine.GameObject CreateGameObject(string name, System.Type[] components);
  }

  // token 0x02000011
  private class DefaultRuntimeFactory
  {
    // 0x04000036
    IFactoryControls Default;
    // 0x06000069  slot 4  RVA 0x04814C54
    public virtual sealed UnityEngine.GameObject CreateGameObject(string name, System.Type[] components);
    // 0x0600006A  slot 65535  RVA 0x04814CC4
    public void .ctor();
    // 0x0600006B  slot 65535  RVA 0x04814CCC
    private static void .cctor();
  }

  // token 0x02000012
  public sealed struct Resources
  {
    // 0x04000037
    UnityEngine.Sprite standard;
    // 0x04000038
    UnityEngine.Sprite background;
    // 0x04000039
    UnityEngine.Sprite inputField;
    // 0x0400003A
    UnityEngine.Sprite knob;
    // 0x0400003B
    UnityEngine.Sprite checkmark;
    // 0x0400003C
    UnityEngine.Sprite dropdown;
    // 0x0400003D
    UnityEngine.Sprite mask;
  }

namespace UnityEngine.UI
{
  // token 0x0200000F
  public sealed interface DefaultControls
  {
    // 0x0400002C
    IFactoryControls m_CurrentFactory;
    // 0x0400002D
    float kWidth;
    // 0x0400002E
    float kThickHeight;
    // 0x0400002F
    float kThinHeight;
    // 0x04000030
    UnityEngine.Vector2 s_ThickElementSize;
    // 0x04000031
    UnityEngine.Vector2 s_ThinElementSize;
    // 0x04000032
    UnityEngine.Vector2 s_ImageElementSize;
    // 0x04000033
    UnityEngine.Color s_DefaultSelectableColor;
    // 0x04000034
    UnityEngine.Color s_PanelColor;
    // 0x04000035
    UnityEngine.Color s_TextColor;
    // 0x06000055  slot 65535  RVA 0x03292E5C
    public static IFactoryControls get_factory();
    // 0x06000056  slot 65535  RVA 0x03292EC0
    private static UnityEngine.GameObject CreateUIElementRoot(string name, UnityEngine.Vector2 size, System.Type[] components);
    // 0x06000057  slot 65535  RVA 0x0329303C
    private static UnityEngine.GameObject CreateUIObject(string name, UnityEngine.GameObject parent, System.Type[] components);
    // 0x06000058  slot 65535  RVA 0x0329329C
    private static void SetDefaultTextValues(UnityEngine.UI.Text lbl);
    // 0x06000059  slot 65535  RVA 0x0329332C
    private static void SetDefaultColorTransitionValues(UnityEngine.UI.Selectable slider);
    // 0x0600005A  slot 65535  RVA 0x03293188
    private static void SetParentAndAlign(UnityEngine.GameObject child, UnityEngine.GameObject parent);
    // 0x0600005B  slot 65535  RVA 0x032933AC
    private static void SetLayerRecursively(UnityEngine.GameObject go, int layer);
    // 0x0600005C  slot 65535  RVA 0x032934A4
    public static UnityEngine.GameObject CreatePanel(Resources resources);
    // 0x0600005D  slot 65535  RVA 0x032936EC
    public static UnityEngine.GameObject CreateButton(Resources resources);
    // 0x0600005E  slot 65535  RVA 0x03293A80
    public static UnityEngine.GameObject CreateText(Resources resources);
    // 0x0600005F  slot 65535  RVA 0x03293C34
    public static UnityEngine.GameObject CreateImage(Resources resources);
    // 0x06000060  slot 65535  RVA 0x03293D84
    public static UnityEngine.GameObject CreateRawImage(Resources resources);
    // 0x06000061  slot 65535  RVA 0x03293ED4
    public static UnityEngine.GameObject CreateSlider(Resources resources);
    // 0x06000062  slot 65535  RVA 0x032945C0
    public static UnityEngine.GameObject CreateScrollbar(Resources resources);
    // 0x06000063  slot 65535  RVA 0x03294A20
    public static UnityEngine.GameObject CreateToggle(Resources resources);
    // 0x06000064  slot 65535  RVA 0x03294F9C
    public static UnityEngine.GameObject CreateInputField(Resources resources);
    // 0x06000065  slot 65535  RVA 0x0329550C
    public static UnityEngine.GameObject CreateDropdown(Resources resources);
    // 0x06000066  slot 65535  RVA 0x032967AC
    public static UnityEngine.GameObject CreateScrollView(Resources resources);
    // 0x06000067  slot 65535  RVA 0x03296EE4
    private static void .cctor();
    // 0x17000015
    public T factory { get; set; }
  }
}

  // token 0x02000014
  protected class DropdownItem : UnityEngine.MonoBehaviour
  {
    // 0x0400004D
    UnityEngine.UI.Text m_Text;
    // 0x0400004E
    UnityEngine.UI.Image m_Image;
    // 0x0400004F
    UnityEngine.RectTransform m_RectTransform;
    // 0x04000050
    UnityEngine.UI.Toggle m_Toggle;
    // 0x0600009E  slot 65535  RVA 0x04814EDC
    public UnityEngine.UI.Text get_text();
    // 0x0600009F  slot 65535  RVA 0x04814EE4
    public void set_text(UnityEngine.UI.Text value);
    // 0x060000A0  slot 65535  RVA 0x04814EEC
    public UnityEngine.UI.Image get_image();
    // 0x060000A1  slot 65535  RVA 0x04814EF4
    public void set_image(UnityEngine.UI.Image value);
    // 0x060000A2  slot 65535  RVA 0x04814EFC
    public UnityEngine.RectTransform get_rectTransform();
    // 0x060000A3  slot 65535  RVA 0x04814F04
    public void set_rectTransform(UnityEngine.RectTransform value);
    // 0x060000A4  slot 65535  RVA 0x04814F0C
    public UnityEngine.UI.Toggle get_toggle();
    // 0x060000A5  slot 65535  RVA 0x04814F14
    public void set_toggle(UnityEngine.UI.Toggle value);
    // 0x060000A6  slot 6  RVA 0x04814F1C
    public virtual void OnPointerEnter(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060000A7  slot 7  RVA 0x04814FA4
    public virtual void OnCancel(UnityEngine.EventSystems.BaseEventData eventData);
    // 0x060000A8  slot 65535  RVA 0x04815054
    public void .ctor();
    // 0x1700001F
    public T text { get; set; }
    // 0x17000020
    public T image { get; set; }
    // 0x17000021
    public T rectTransform { get; set; }
    // 0x17000022
    public T toggle { get; set; }
  }

  // token 0x02000015
  public class OptionData
  {
    // 0x04000051
    string m_Text;
    // 0x04000052
    UnityEngine.Sprite m_Image;
    // 0x060000A9  slot 65535  RVA 0x0481505C
    public string get_text();
    // 0x060000AA  slot 65535  RVA 0x04815064
    public void set_text(string value);
    // 0x060000AB  slot 65535  RVA 0x0481506C
    public UnityEngine.Sprite get_image();
    // 0x060000AC  slot 65535  RVA 0x04815074
    public void set_image(UnityEngine.Sprite value);
    // 0x060000AD  slot 65535  RVA 0x0481507C
    public void .ctor();
    // 0x060000AE  slot 65535  RVA 0x04815084
    public void .ctor(string text);
    // 0x060000AF  slot 65535  RVA 0x048150B0
    public void .ctor(UnityEngine.Sprite image);
    // 0x060000B0  slot 65535  RVA 0x048150DC
    public void .ctor(string text, UnityEngine.Sprite image);
    // 0x17000023
    public T text { get; set; }
    // 0x17000024
    public T image { get; set; }
  }

  // token 0x02000016
  public class OptionDataList
  {
    // 0x04000053
    System.Collections.Generic.List<OptionData> m_Options;
    // 0x060000B1  slot 65535  RVA 0x04815114
    public System.Collections.Generic.List<OptionData> get_options();
    // 0x060000B2  slot 65535  RVA 0x0481511C
    public void set_options(System.Collections.Generic.List<OptionData> value);
    // 0x060000B3  slot 65535  RVA 0x04815124
    public void .ctor();
    // 0x17000025
    public T options { get; set; }
  }

  // token 0x02000017
  public class DropdownEvent : UnityEngine.Events.UnityEvent<int>
  {
    // 0x060000B4  slot 65535  RVA 0x04814E90
    public void .ctor();
  }

  // token 0x02000018
  private sealed class <>c__DisplayClass62_0
  {
    // 0x04000054
    DropdownItem item;
    // 0x04000055
    UnityEngine.UI.Dropdown <>4__this;
    // 0x060000B5  slot 65535  RVA 0x04814D2C
    public void .ctor();
    // 0x060000B6  slot 65535  RVA 0x04814D34
    internal void <Show>b__0(bool x);
  }

  // token 0x02000019
  private sealed class <DelayedDestroyDropdownList>d__74
  {
    // 0x04000056
    int <>1__state;
    // 0x04000057
    object <>2__current;
    // 0x04000058
    float delay;
    // 0x04000059
    UnityEngine.UI.Dropdown <>4__this;
    // 0x060000B7  slot 65535  RVA 0x04814D60
    public void .ctor(int <>1__state);
    // 0x060000B8  slot 5  RVA 0x04814D8C
    private virtual sealed void System.IDisposable.Dispose();
    // 0x060000B9  slot 6  RVA 0x04814D90
    private virtual sealed bool MoveNext();
    // 0x060000BA  slot 4  RVA 0x04814E40
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x060000BB  slot 8  RVA 0x04814E48
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060000BC  slot 7  RVA 0x04814E88
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x17000026
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x17000027
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace UnityEngine.UI
{
  // token 0x02000013
  public class Dropdown : UnityEngine.UI.Selectable
  {
    // 0x0400003E
    UnityEngine.RectTransform m_Template;
    // 0x0400003F
    UnityEngine.UI.Text m_CaptionText;
    // 0x04000040
    UnityEngine.UI.Image m_CaptionImage;
    // 0x04000041
    UnityEngine.UI.Text m_ItemText;
    // 0x04000042
    UnityEngine.UI.Image m_ItemImage;
    // 0x04000043
    int m_Value;
    // 0x04000044
    OptionDataList m_Options;
    // 0x04000045
    DropdownEvent m_OnValueChanged;
    // 0x04000046
    float m_AlphaFadeSpeed;
    // 0x04000047
    UnityEngine.GameObject m_Dropdown;
    // 0x04000048
    UnityEngine.GameObject m_Blocker;
    // 0x04000049
    System.Collections.Generic.List<DropdownItem> m_Items;
    // 0x0400004A
    UnityEngine.UI.CoroutineTween.TweenRunner<UnityEngine.UI.CoroutineTween.FloatTween> m_AlphaTweenRunner;
    // 0x0400004B
    bool validTemplate;
    // 0x0400004C
    OptionData s_NoOptionData;
    // 0x0600006C  slot 65535  RVA 0x03297048
    public UnityEngine.RectTransform get_template();
    // 0x0600006D  slot 65535  RVA 0x0329656C
    public void set_template(UnityEngine.RectTransform value);
    // 0x0600006E  slot 65535  RVA 0x03297050
    public UnityEngine.UI.Text get_captionText();
    // 0x0600006F  slot 65535  RVA 0x03296574
    public void set_captionText(UnityEngine.UI.Text value);
    // 0x06000070  slot 65535  RVA 0x03297058
    public UnityEngine.UI.Image get_captionImage();
    // 0x06000071  slot 65535  RVA 0x03297060
    public void set_captionImage(UnityEngine.UI.Image value);
    // 0x06000072  slot 65535  RVA 0x03297068
    public UnityEngine.UI.Text get_itemText();
    // 0x06000073  slot 65535  RVA 0x0329657C
    public void set_itemText(UnityEngine.UI.Text value);
    // 0x06000074  slot 65535  RVA 0x03297070
    public UnityEngine.UI.Image get_itemImage();
    // 0x06000075  slot 65535  RVA 0x03297078
    public void set_itemImage(UnityEngine.UI.Image value);
    // 0x06000076  slot 65535  RVA 0x03296584
    public System.Collections.Generic.List<OptionData> get_options();
    // 0x06000077  slot 65535  RVA 0x03297080
    public void set_options(System.Collections.Generic.List<OptionData> value);
    // 0x06000078  slot 65535  RVA 0x0329709C
    public DropdownEvent get_onValueChanged();
    // 0x06000079  slot 65535  RVA 0x032970A4
    public void set_onValueChanged(DropdownEvent value);
    // 0x0600007A  slot 65535  RVA 0x032970AC
    public float get_alphaFadeSpeed();
    // 0x0600007B  slot 65535  RVA 0x032970B4
    public void set_alphaFadeSpeed(float value);
    // 0x0600007C  slot 65535  RVA 0x032970BC
    public int get_value();
    // 0x0600007D  slot 65535  RVA 0x032970C4
    public void set_value(int value);
    // 0x0600007E  slot 65535  RVA 0x032971E0
    public void SetValueWithoutNotify(int input);
    // 0x0600007F  slot 65535  RVA 0x032970CC
    private void Set(int value, bool sendCallback);
    // 0x06000080  slot 65535  RVA 0x032971E8
    protected void .ctor();
    // 0x06000081  slot 4  RVA 0x032972F0
    protected virtual void Awake();
    // 0x06000082  slot 6  RVA 0x03297408
    protected virtual void Start();
    // 0x06000083  slot 7  RVA 0x032974A0
    protected virtual void OnDisable();
    // 0x06000084  slot 65535  RVA 0x032965A0
    public void RefreshShownValue();
    // 0x06000085  slot 65535  RVA 0x032976C4
    public void AddOptions(System.Collections.Generic.List<OptionData> options);
    // 0x06000086  slot 65535  RVA 0x03297738
    public void AddOptions(System.Collections.Generic.List<string> options);
    // 0x06000087  slot 65535  RVA 0x0329784C
    public void AddOptions(System.Collections.Generic.List<UnityEngine.Sprite> options);
    // 0x06000088  slot 65535  RVA 0x03297960
    public void ClearOptions();
    // 0x06000089  slot 65535  RVA 0x032979C8
    private void SetupTemplate();
    // 0x0600008A  slot 65535  no body
    private static T GetOrAddComponent(UnityEngine.GameObject go);
    // 0x0600008B  slot 42  RVA 0x032980E0
    public virtual void OnPointerClick(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x0600008C  slot 43  RVA 0x03298D7C
    public virtual void OnSubmit(UnityEngine.EventSystems.BaseEventData eventData);
    // 0x0600008D  slot 44  RVA 0x03298D80
    public virtual void OnCancel(UnityEngine.EventSystems.BaseEventData eventData);
    // 0x0600008E  slot 65535  RVA 0x032980E4
    public void Show();
    // 0x0600008F  slot 45  RVA 0x032992A8
    protected virtual UnityEngine.GameObject CreateBlocker(UnityEngine.Canvas rootCanvas);
    // 0x06000090  slot 46  RVA 0x03299720
    protected virtual void DestroyBlocker(UnityEngine.GameObject blocker);
    // 0x06000091  slot 47  RVA 0x03299784
    protected virtual UnityEngine.GameObject CreateDropdownList(UnityEngine.GameObject template);
    // 0x06000092  slot 48  RVA 0x032997FC
    protected virtual void DestroyDropdownList(UnityEngine.GameObject dropdownList);
    // 0x06000093  slot 49  RVA 0x03299860
    protected virtual DropdownItem CreateItem(DropdownItem itemTemplate);
    // 0x06000094  slot 50  RVA 0x032998D8
    protected virtual void DestroyItem(DropdownItem item);
    // 0x06000095  slot 65535  RVA 0x03298E9C
    private DropdownItem AddItem(OptionData data, bool selected, DropdownItem itemTemplate, System.Collections.Generic.List<DropdownItem> items);
    // 0x06000096  slot 65535  RVA 0x032998DC
    private void AlphaFadeList(float duration, float alpha);
    // 0x06000097  slot 65535  RVA 0x03299170
    private void AlphaFadeList(float duration, float start, float end);
    // 0x06000098  slot 65535  RVA 0x032999F8
    private void SetAlpha(float alpha);
    // 0x06000099  slot 65535  RVA 0x03298D84
    public void Hide();
    // 0x0600009A  slot 65535  RVA 0x03299AB8
    private System.Collections.IEnumerator DelayedDestroyDropdownList(float delay);
    // 0x0600009B  slot 65535  RVA 0x03297540
    private void ImmediateDestroyDropdownList();
    // 0x0600009C  slot 65535  RVA 0x03299B34
    private void OnSelectItem(UnityEngine.UI.Toggle toggle);
    // 0x0600009D  slot 65535  RVA 0x03299C74
    private static void .cctor();
    // 0x17000016
    public T template { get; set; }
    // 0x17000017
    public T captionText { get; set; }
    // 0x17000018
    public T captionImage { get; set; }
    // 0x17000019
    public T itemText { get; set; }
    // 0x1700001A
    public T itemImage { get; set; }
    // 0x1700001B
    public T options { get; set; }
    // 0x1700001C
    public TProcessor onValueChanged { get; set; }
    // 0x1700001D
    public FieldType alphaFadeSpeed { get; set; }
    // 0x1700001E
    public ReturnType value { get; set; }
  }
}

namespace UnityEngine.UI
{
  // token 0x0200001A
  public class FontData
  {
    // 0x0400005A
    UnityEngine.Font m_Font;
    // 0x0400005B
    int m_FontSize;
    // 0x0400005C
    UnityEngine.FontStyle m_FontStyle;
    // 0x0400005D
    bool m_BestFit;
    // 0x0400005E
    bool m_CustomBestFit;
    // 0x0400005F
    int m_MinSize;
    // 0x04000060
    int m_MaxSize;
    // 0x04000061
    UnityEngine.TextAnchor m_Alignment;
    // 0x04000062
    bool m_AlignByGeometry;
    // 0x04000063
    bool m_RichText;
    // 0x04000064
    UnityEngine.HorizontalWrapMode m_HorizontalOverflow;
    // 0x04000065
    UnityEngine.VerticalWrapMode m_VerticalOverflow;
    // 0x04000066
    float m_LineSpacing;
    // 0x060000BD  slot 65535  RVA 0x0329D540
    public static UnityEngine.UI.FontData get_defaultFontData();
    // 0x060000BE  slot 65535  RVA 0x0329D5DC
    public UnityEngine.Font get_font();
    // 0x060000BF  slot 65535  RVA 0x0329D5E4
    public void set_font(UnityEngine.Font value);
    // 0x060000C0  slot 65535  RVA 0x0329D5EC
    public int get_fontSize();
    // 0x060000C1  slot 65535  RVA 0x0329D5F4
    public void set_fontSize(int value);
    // 0x060000C2  slot 65535  RVA 0x0329D5FC
    public UnityEngine.FontStyle get_fontStyle();
    // 0x060000C3  slot 65535  RVA 0x0329D604
    public void set_fontStyle(UnityEngine.FontStyle value);
    // 0x060000C4  slot 65535  RVA 0x0329D60C
    public bool get_bestFit();
    // 0x060000C5  slot 65535  RVA 0x0329D614
    public void set_bestFit(bool value);
    // 0x060000C6  slot 65535  RVA 0x0329D620
    public bool get_customBestFit();
    // 0x060000C7  slot 65535  RVA 0x0329D628
    public void set_customBestFit(bool value);
    // 0x060000C8  slot 65535  RVA 0x0329D634
    public int get_minSize();
    // 0x060000C9  slot 65535  RVA 0x0329D63C
    public void set_minSize(int value);
    // 0x060000CA  slot 65535  RVA 0x0329D644
    public int get_maxSize();
    // 0x060000CB  slot 65535  RVA 0x0329D64C
    public void set_maxSize(int value);
    // 0x060000CC  slot 65535  RVA 0x0329D654
    public UnityEngine.TextAnchor get_alignment();
    // 0x060000CD  slot 65535  RVA 0x0329D65C
    public void set_alignment(UnityEngine.TextAnchor value);
    // 0x060000CE  slot 65535  RVA 0x0329D664
    public bool get_alignByGeometry();
    // 0x060000CF  slot 65535  RVA 0x0329D66C
    public void set_alignByGeometry(bool value);
    // 0x060000D0  slot 65535  RVA 0x0329D678
    public bool get_richText();
    // 0x060000D1  slot 65535  RVA 0x0329D680
    public void set_richText(bool value);
    // 0x060000D2  slot 65535  RVA 0x0329D68C
    public UnityEngine.HorizontalWrapMode get_horizontalOverflow();
    // 0x060000D3  slot 65535  RVA 0x0329D694
    public void set_horizontalOverflow(UnityEngine.HorizontalWrapMode value);
    // 0x060000D4  slot 65535  RVA 0x0329D69C
    public UnityEngine.VerticalWrapMode get_verticalOverflow();
    // 0x060000D5  slot 65535  RVA 0x0329D6A4
    public void set_verticalOverflow(UnityEngine.VerticalWrapMode value);
    // 0x060000D6  slot 65535  RVA 0x0329D6AC
    public float get_lineSpacing();
    // 0x060000D7  slot 65535  RVA 0x0329D6B4
    public void set_lineSpacing(float value);
    // 0x060000D8  slot 4  RVA 0x0329D6BC
    private virtual sealed void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize();
    // 0x060000D9  slot 5  RVA 0x0329D6C0
    private virtual sealed void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize();
    // 0x060000DA  slot 65535  RVA 0x0329D5D4
    public void .ctor();
    // 0x17000028
    public T defaultFontData { get; set; }
    // 0x17000029
    public T font { get; set; }
    // 0x1700002A
    public T fontSize { get; set; }
    // 0x1700002B
    public T fontStyle { get; set; }
    // 0x1700002C
    public T bestFit { get; set; }
    // 0x1700002D
    public T customBestFit { get; set; }
    // 0x1700002E
    public T minSize { get; set; }
    // 0x1700002F
    public ArrayType maxSize { get; set; }
    // 0x17000030
    public ReturnType alignment { get; set; }
    // 0x17000031
    public FieldType alignByGeometry { get; set; }
    // 0x17000032
    public FieldType richText { get; set; }
    // 0x17000033
    public ReturnType horizontalOverflow { get; set; }
    // 0x17000034
    public ReturnType verticalOverflow { get; set; }
    // 0x17000035
    public ReturnType lineSpacing { get; set; }
  }
}

namespace UnityEngine.UI
{
  // token 0x0200001B
  public sealed interface FontUpdateTracker
  {
    // 0x04000067
    System.Collections.Generic.Dictionary<UnityEngine.Font, System.Collections.Generic.HashSet<UnityEngine.UI.Text>> m_Tracked;
    // 0x060000DB  slot 65535  RVA 0x0329D72C
    public static void TrackText(UnityEngine.UI.Text t);
    // 0x060000DC  slot 65535  RVA 0x0329D9AC
    private static void RebuildForFont(UnityEngine.Font f);
    // 0x060000DD  slot 65535  RVA 0x0329DB28
    public static void UntrackText(UnityEngine.UI.Text t);
    // 0x060000DE  slot 65535  RVA 0x0329DD60
    private static void .cctor();
  }
}

namespace UnityEngine.UI
{
  // token 0x0200001C
  public interface Graphic : UnityEngine.EventSystems.UIBehaviour
  {
    // 0x04000068
    UnityEngine.Material s_DefaultUI;
    // 0x04000069
    UnityEngine.Texture2D s_WhiteTexture;
    // 0x0400006A
    UnityEngine.Material m_Material;
    // 0x0400006B
    UnityEngine.Color m_Color;
    // 0x0400006C
    bool m_SkipLayoutUpdate;
    // 0x0400006D
    bool m_SkipMaterialUpdate;
    // 0x0400006E
    bool m_RaycastTarget;
    // 0x0400006F
    UnityEngine.Vector4 m_RaycastPadding;
    // 0x04000070
    UnityEngine.RectTransform m_RectTransform;
    // 0x04000071
    UnityEngine.CanvasRenderer m_CanvasRenderer;
    // 0x04000072
    UnityEngine.Canvas m_Canvas;
    // 0x04000073
    bool m_VertsDirty;
    // 0x04000074
    bool m_MaterialDirty;
    // 0x04000075
    UnityEngine.Events.UnityAction m_OnDirtyLayoutCallback;
    // 0x04000076
    UnityEngine.Events.UnityAction m_OnDirtyVertsCallback;
    // 0x04000077
    UnityEngine.Events.UnityAction m_OnDirtyMaterialCallback;
    // 0x04000078
    UnityEngine.Mesh s_Mesh;
    // 0x04000079
    UnityEngine.UI.VertexHelper s_VertexHelper;
    // 0x0400007A
    UnityEngine.Mesh m_CachedMesh;
    // 0x0400007B
    UnityEngine.Vector2[] m_CachedUvs;
    // 0x0400007C
    UnityEngine.UI.CoroutineTween.TweenRunner<UnityEngine.UI.CoroutineTween.ColorTween> m_ColorTweenRunner;
    // 0x0400007D
    bool <useLegacyMeshGeneration>k__BackingField;
    // 0x060000DF  slot 65535  RVA 0x0329DDE8
    public static UnityEngine.Material get_defaultGraphicMaterial();
    // 0x060000E0  slot 22  RVA 0x0329DEE8
    public virtual UnityEngine.Color get_color();
    // 0x060000E1  slot 23  RVA 0x0329DEF4
    public virtual void set_color(UnityEngine.Color value);
    // 0x060000E2  slot 24  RVA 0x0329DF3C
    public virtual bool get_raycastTarget();
    // 0x060000E3  slot 25  RVA 0x0329DF44
    public virtual void set_raycastTarget(bool value);
    // 0x060000E4  slot 65535  RVA 0x0329E474
    public UnityEngine.Vector4 get_raycastPadding();
    // 0x060000E5  slot 65535  RVA 0x0329E480
    public void set_raycastPadding(UnityEngine.Vector4 value);
    // 0x060000E6  slot 65535  RVA 0x0329E48C
    protected bool get_useLegacyMeshGeneration();
    // 0x060000E7  slot 65535  RVA 0x0329E494
    protected void set_useLegacyMeshGeneration(bool value);
    // 0x060000E8  slot 65535  RVA 0x0329E4A0
    protected void .ctor();
    // 0x060000E9  slot 26  RVA 0x0329E554
    public virtual void SetAllDirty();
    // 0x060000EA  slot 27  RVA 0x0329E5C8
    public virtual void SetLayoutDirty();
    // 0x060000EB  slot 28  RVA 0x0329E6C8
    public virtual void SetVerticesDirty();
    // 0x060000EC  slot 29  RVA 0x0329E760
    public virtual void SetMaterialDirty();
    // 0x060000ED  slot 10  RVA 0x0329E7F8
    protected virtual void OnRectTransformDimensionsChange();
    // 0x060000EE  slot 11  RVA 0x0329E8B0
    protected virtual void OnBeforeTransformParentChanged();
    // 0x060000EF  slot 12  RVA 0x0329EB10
    protected virtual void OnTransformParentChanged();
    // 0x060000F0  slot 65535  RVA 0x0329EF90
    public int get_depth();
    // 0x060000F1  slot 30  RVA 0x0329E66C
    public virtual sealed UnityEngine.RectTransform get_rectTransform();
    // 0x060000F2  slot 65535  RVA 0x0329E044
    public UnityEngine.Canvas get_canvas();
    // 0x060000F3  slot 65535  RVA 0x0329EBD0
    private void CacheCanvas();
    // 0x060000F4  slot 65535  RVA 0x0329EFB0
    public UnityEngine.CanvasRenderer get_canvasRenderer();
    // 0x060000F5  slot 31  RVA 0x0329F044
    public virtual UnityEngine.Material get_defaultMaterial();
    // 0x060000F6  slot 32  RVA 0x0329F09C
    public virtual UnityEngine.Material get_material();
    // 0x060000F7  slot 33  RVA 0x0329F130
    public virtual void set_material(UnityEngine.Material value);
    // 0x060000F8  slot 34  RVA 0x0329F1D4
    public virtual UnityEngine.Material get_materialForRendering();
    // 0x060000F9  slot 35  RVA 0x0329F420
    public virtual UnityEngine.Texture get_mainTexture();
    // 0x060000FA  slot 5  RVA 0x0329F484
    protected virtual void OnEnable();
    // 0x060000FB  slot 7  RVA 0x0329F5D8
    protected virtual void OnDisable();
    // 0x060000FC  slot 8  RVA 0x0329F73C
    protected virtual void OnDestroy();
    // 0x060000FD  slot 15  RVA 0x0329F7E8
    protected virtual void OnCanvasHierarchyChanged();
    // 0x060000FE  slot 36  RVA 0x0329F914
    public virtual void OnCullingChanged();
    // 0x060000FF  slot 37  RVA 0x0329F9AC
    public virtual void Rebuild(UnityEngine.UI.CanvasUpdate update);
    // 0x06000100  slot 38  RVA 0x0329FA9C
    public virtual void LayoutComplete();
    // 0x06000101  slot 39  RVA 0x0329FAA0
    public virtual void GraphicUpdateComplete();
    // 0x06000102  slot 40  RVA 0x0329FAA4
    protected virtual void UpdateMaterial();
    // 0x06000103  slot 41  RVA 0x0329FB60
    protected virtual void UpdateGeometry();
    // 0x06000104  slot 65535  RVA 0x0329FF70
    private void DoMeshGeneration();
    // 0x06000105  slot 65535  RVA 0x0329FB70
    private void DoLegacyMeshGeneration();
    // 0x06000106  slot 65535  RVA 0x032A03A4
    protected static UnityEngine.Mesh get_workerMesh();
    // 0x06000107  slot 42  RVA 0x032A0508
    protected virtual void OnFillVBO(System.Collections.Generic.List<UnityEngine.UIVertex> vbo);
    // 0x06000108  slot 43  RVA 0x032A050C
    protected virtual void OnPopulateMesh(UnityEngine.Mesh m);
    // 0x06000109  slot 44  RVA 0x032A05B0
    protected virtual void OnPopulateMesh(UnityEngine.UI.VertexHelper vh);
    // 0x0600010A  slot 13  RVA 0x032A0968
    protected virtual void OnDidApplyAnimationProperties();
    // 0x0600010B  slot 45  RVA 0x032A0978
    public virtual void SetNativeSize();
    // 0x0600010C  slot 46  RVA 0x032A097C
    public virtual bool Raycast(UnityEngine.Vector2 sp, UnityEngine.Camera eventCamera);
    // 0x0600010D  slot 65535  RVA 0x032A0E5C
    public UnityEngine.Vector2 PixelAdjustPoint(UnityEngine.Vector2 point);
    // 0x0600010E  slot 65535  RVA 0x032A0828
    public UnityEngine.Rect GetPixelAdjustedRect();
    // 0x0600010F  slot 47  RVA 0x032A0FB0
    public virtual void CrossFadeColor(UnityEngine.Color targetColor, float duration, bool ignoreTimeScale, bool useAlpha);
    // 0x06000110  slot 48  RVA 0x032A0FCC
    public virtual void CrossFadeColor(UnityEngine.Color targetColor, float duration, bool ignoreTimeScale, bool useAlpha, bool useRGB);
    // 0x06000111  slot 65535  RVA 0x032A124C
    private static UnityEngine.Color CreateColorFromAlpha(float alpha);
    // 0x06000112  slot 49  RVA 0x032A1274
    public virtual void CrossFadeAlpha(float alpha, float duration, bool ignoreTimeScale);
    // 0x06000113  slot 65535  RVA 0x032A1318
    public void RegisterDirtyLayoutCallback(UnityEngine.Events.UnityAction action);
    // 0x06000114  slot 65535  RVA 0x032A1394
    public void UnregisterDirtyLayoutCallback(UnityEngine.Events.UnityAction action);
    // 0x06000115  slot 65535  RVA 0x032A1410
    public void RegisterDirtyVerticesCallback(UnityEngine.Events.UnityAction action);
    // 0x06000116  slot 65535  RVA 0x032A148C
    public void UnregisterDirtyVerticesCallback(UnityEngine.Events.UnityAction action);
    // 0x06000117  slot 65535  RVA 0x032A1508
    public void RegisterDirtyMaterialCallback(UnityEngine.Events.UnityAction action);
    // 0x06000118  slot 65535  RVA 0x032A1584
    public void UnregisterDirtyMaterialCallback(UnityEngine.Events.UnityAction action);
    // 0x06000119  slot 65535  RVA 0x032A1600
    private static void .cctor();
    // 0x0600011A  slot 18  RVA 0x032A168C
    private virtual sealed UnityEngine.Transform UnityEngine.UI.ICanvasElement.get_transform();
    // 0x17000036
    public T defaultGraphicMaterial { get; set; }
    // 0x17000037
    public T color { get; set; }
    // 0x17000038
    public T raycastTarget { get; set; }
    // 0x17000039
    public T raycastPadding { get; set; }
    // 0x1700003A
    public T useLegacyMeshGeneration { get; set; }
    // 0x1700003B
    public FieldType depth { get; set; }
    // 0x1700003C
    public FieldType rectTransform { get; set; }
    // 0x1700003D
    public FieldType canvas { get; set; }
    // 0x1700003E
    public ReturnType canvasRenderer { get; set; }
    // 0x1700003F
    public ReturnType defaultMaterial { get; set; }
    // 0x17000040
    public ReturnType material { get; set; }
    // 0x17000041
    public ReturnType materialForRendering { get; set; }
    // 0x17000042
    public T mainTexture { get; set; }
    // 0x17000043
    public T workerMesh { get; set; }
  }
}

  // token 0x0200001E
  public sealed enum BlockingObjects
  {
    // 0x04000085
    int value__;
    // 0x04000086
    BlockingObjects None;
    // 0x04000087
    BlockingObjects TwoD;
    // 0x04000088
    BlockingObjects ThreeD;
    // 0x04000089
    BlockingObjects All;
  }

  // token 0x0200001F
  private sealed class <>c
  {
    // 0x0400008A
    <>c <>9;
    // 0x0400008B
    System.Comparison<UnityEngine.UI.Graphic> <>9__27_0;
    // 0x06000129  slot 65535  RVA 0x0481535C
    private static void .cctor();
    // 0x0600012A  slot 65535  RVA 0x048153BC
    public void .ctor();
    // 0x0600012B  slot 65535  RVA 0x048153C4
    internal int <Raycast>b__27_0(UnityEngine.UI.Graphic g1, UnityEngine.UI.Graphic g2);
  }

namespace UnityEngine.UI
{
  // token 0x0200001D
  public class GraphicRaycaster : UnityEngine.EventSystems.BaseRaycaster
  {
    // 0x0400007E
    int kNoEventMaskSet;
    // 0x0400007F
    bool m_IgnoreReversedGraphics;
    // 0x04000080
    BlockingObjects m_BlockingObjects;
    // 0x04000081
    UnityEngine.LayerMask m_BlockingMask;
    // 0x04000082
    UnityEngine.Canvas m_Canvas;
    // 0x04000083
    System.Collections.Generic.List<UnityEngine.UI.Graphic> m_RaycastResults;
    // 0x04000084
    System.Collections.Generic.List<UnityEngine.UI.Graphic> s_SortedGraphics;
    // 0x0600011B  slot 20  RVA 0x032A1694
    public virtual int get_sortOrderPriority();
    // 0x0600011C  slot 21  RVA 0x032A1788
    public virtual int get_renderOrderPriority();
    // 0x0600011D  slot 65535  RVA 0x032A17E8
    public bool get_ignoreReversedGraphics();
    // 0x0600011E  slot 65535  RVA 0x032A17F0
    public void set_ignoreReversedGraphics(bool value);
    // 0x0600011F  slot 65535  RVA 0x032A17FC
    public BlockingObjects get_blockingObjects();
    // 0x06000120  slot 65535  RVA 0x032A1804
    public void set_blockingObjects(BlockingObjects value);
    // 0x06000121  slot 65535  RVA 0x032A180C
    public UnityEngine.LayerMask get_blockingMask();
    // 0x06000122  slot 65535  RVA 0x032A1814
    public void set_blockingMask(UnityEngine.LayerMask value);
    // 0x06000123  slot 65535  RVA 0x032A181C
    protected void .ctor();
    // 0x06000124  slot 65535  RVA 0x032A16E8
    private UnityEngine.Canvas get_canvas();
    // 0x06000125  slot 17  RVA 0x032A18AC
    public virtual void Raycast(UnityEngine.EventSystems.PointerEventData eventData, System.Collections.Generic.List<UnityEngine.EventSystems.RaycastResult> resultAppendList);
    // 0x06000126  slot 18  RVA 0x032A2AE8
    public virtual UnityEngine.Camera get_eventCamera();
    // 0x06000127  slot 65535  RVA 0x032A2588
    private static void Raycast(UnityEngine.Canvas canvas, UnityEngine.Camera eventCamera, UnityEngine.Vector2 pointerPosition, System.Collections.Generic.IList<UnityEngine.UI.Graphic> foundGraphics, System.Collections.Generic.List<UnityEngine.UI.Graphic> results);
    // 0x06000128  slot 65535  RVA 0x032A2BBC
    private static void .cctor();
    // 0x17000044
    public T sortOrderPriority { get; set; }
    // 0x17000045
    public T renderOrderPriority { get; set; }
    // 0x17000046
    public T ignoreReversedGraphics { get; set; }
    // 0x17000047
    public T blockingObjects { get; set; }
    // 0x17000048
    public T blockingMask { get; set; }
    // 0x17000049
    public T canvas { get; set; }
    // 0x1700004A
    public T eventCamera { get; set; }
  }
}

namespace UnityEngine.UI
{
  // token 0x02000020
  public class GraphicRegistry
  {
    // 0x0400008C
    UnityEngine.UI.GraphicRegistry s_Instance;
    // 0x0400008D
    System.Collections.Generic.Dictionary<UnityEngine.Canvas, UnityEngine.UI.Collections.IndexedSet<UnityEngine.UI.Graphic>> m_Graphics;
    // 0x0400008E
    System.Collections.Generic.Dictionary<UnityEngine.Canvas, UnityEngine.UI.Collections.IndexedSet<UnityEngine.UI.Graphic>> m_RaycastableGraphics;
    // 0x0400008F
    System.Collections.Generic.List<UnityEngine.UI.Graphic> s_EmptyList;
    // 0x0600012C  slot 65535  RVA 0x032A2C44
    protected void .ctor();
    // 0x0600012D  slot 65535  RVA 0x032A2DE0
    public static UnityEngine.UI.GraphicRegistry get_instance();
    // 0x0600012E  slot 65535  RVA 0x0329ED74
    public static void RegisterGraphicForCanvas(UnityEngine.Canvas c, UnityEngine.UI.Graphic graphic);
    // 0x0600012F  slot 65535  RVA 0x0329E260
    public static void RegisterRaycastGraphicForCanvas(UnityEngine.Canvas c, UnityEngine.UI.Graphic graphic);
    // 0x06000130  slot 65535  RVA 0x0329E96C
    public static void UnregisterGraphicForCanvas(UnityEngine.Canvas c, UnityEngine.UI.Graphic graphic);
    // 0x06000131  slot 65535  RVA 0x0329E0C4
    public static void UnregisterRaycastGraphicForCanvas(UnityEngine.Canvas c, UnityEngine.UI.Graphic graphic);
    // 0x06000132  slot 65535  RVA 0x032A2E9C
    public static System.Collections.Generic.IList<UnityEngine.UI.Graphic> GetGraphicsForCanvas(UnityEngine.Canvas canvas);
    // 0x06000133  slot 65535  RVA 0x032A24B8
    public static System.Collections.Generic.IList<UnityEngine.UI.Graphic> GetRaycastableGraphicsForCanvas(UnityEngine.Canvas canvas);
    // 0x06000134  slot 65535  RVA 0x032A2F6C
    private static void .cctor();
    // 0x1700004B
    public T instance { get; set; }
  }
}

namespace UnityEngine.UI
{
  // token 0x02000021
  internal interface IGraphicEnabledDisabled
  {
    // 0x06000135  slot 0  no body
    public virtual void OnSiblingGraphicEnabledDisabled();
  }
}

namespace UnityEngine.UI
{
  // token 0x02000022
  public interface IMask
  {
    // 0x06000136  slot 0  no body
    public virtual bool Enabled();
    // 0x06000137  slot 1  no body
    public virtual UnityEngine.RectTransform get_rectTransform();
    // 0x1700004C
    public T rectTransform { get; set; }
  }
}

namespace UnityEngine.UI
{
  // token 0x02000023
  public interface IMaskable
  {
    // 0x06000138  slot 0  no body
    public virtual void RecalculateMasking();
  }
}

  // token 0x02000025
  public sealed enum Type
  {
    // 0x040000A5
    int value__;
    // 0x040000A6
    Type Simple;
    // 0x040000A7
    Type Sliced;
    // 0x040000A8
    Type Tiled;
    // 0x040000A9
    Type Filled;
  }

  // token 0x02000026
  public sealed enum FillMethod
  {
    // 0x040000AA
    int value__;
    // 0x040000AB
    FillMethod Horizontal;
    // 0x040000AC
    FillMethod Vertical;
    // 0x040000AD
    FillMethod Radial90;
    // 0x040000AE
    FillMethod Radial180;
    // 0x040000AF
    FillMethod Radial360;
  }

  // token 0x02000027
  public sealed enum OriginHorizontal
  {
    // 0x040000B0
    int value__;
    // 0x040000B1
    OriginHorizontal Left;
    // 0x040000B2
    OriginHorizontal Right;
  }

  // token 0x02000028
  public sealed enum OriginVertical
  {
    // 0x040000B3
    int value__;
    // 0x040000B4
    OriginVertical Bottom;
    // 0x040000B5
    OriginVertical Top;
  }

  // token 0x02000029
  public sealed enum Origin90
  {
    // 0x040000B6
    int value__;
    // 0x040000B7
    Origin90 BottomLeft;
    // 0x040000B8
    Origin90 TopLeft;
    // 0x040000B9
    Origin90 TopRight;
    // 0x040000BA
    Origin90 BottomRight;
  }

  // token 0x0200002A
  public sealed enum Origin180
  {
    // 0x040000BB
    int value__;
    // 0x040000BC
    Origin180 Bottom;
    // 0x040000BD
    Origin180 Left;
    // 0x040000BE
    Origin180 Top;
    // 0x040000BF
    Origin180 Right;
  }

  // token 0x0200002B
  public sealed enum Origin360
  {
    // 0x040000C0
    int value__;
    // 0x040000C1
    Origin360 Bottom;
    // 0x040000C2
    Origin360 Right;
    // 0x040000C3
    Origin360 Top;
    // 0x040000C4
    Origin360 Left;
  }

namespace UnityEngine.UI
{
  // token 0x02000024
  public class Image : UnityEngine.UI.MaskableGraphic
  {
    // 0x04000090
    UnityEngine.Material s_ETC1DefaultUI;
    // 0x04000091
    UnityEngine.Sprite m_Sprite;
    // 0x04000092
    UnityEngine.Sprite m_OverrideSprite;
    // 0x04000093
    Type m_Type;
    // 0x04000094
    bool m_PreserveAspect;
    // 0x04000095
    bool m_FillCenter;
    // 0x04000096
    FillMethod m_FillMethod;
    // 0x04000097
    float m_FillAmount;
    // 0x04000098
    bool m_FillClockwise;
    // 0x04000099
    int m_FillOrigin;
    // 0x0400009A
    float m_AlphaHitTestMinimumThreshold;
    // 0x0400009B
    bool m_Tracked;
    // 0x0400009C
    bool m_UseSpriteMesh;
    // 0x0400009D
    float m_PixelsPerUnitMultiplier;
    // 0x0400009E
    float m_CachedReferencePixelsPerUnit;
    // 0x0400009F
    UnityEngine.Vector2[] s_VertScratch;
    // 0x040000A0
    UnityEngine.Vector2[] s_UVScratch;
    // 0x040000A1
    UnityEngine.Vector3[] s_Xy;
    // 0x040000A2
    UnityEngine.Vector3[] s_Uv;
    // 0x040000A3
    System.Collections.Generic.List<UnityEngine.UI.Image> m_TrackedTexturelessImages;
    // 0x040000A4
    bool s_Initialized;
    // 0x06000139  slot 65535  RVA 0x047D6014
    public UnityEngine.Sprite get_sprite();
    // 0x0600013A  slot 65535  RVA 0x047D601C
    public void set_sprite(UnityEngine.Sprite value);
    // 0x0600013B  slot 65535  RVA 0x047D6400
    public void DisableSpriteOptimizations();
    // 0x0600013C  slot 65535  RVA 0x047D6408
    public UnityEngine.Sprite get_overrideSprite();
    // 0x0600013D  slot 65535  RVA 0x047D6490
    public void set_overrideSprite(UnityEngine.Sprite value);
    // 0x0600013E  slot 65535  RVA 0x047D640C
    private UnityEngine.Sprite get_activeSprite();
    // 0x0600013F  slot 65535  RVA 0x047D651C
    public Type get_type();
    // 0x06000140  slot 65535  RVA 0x047D6524
    public void set_type(Type value);
    // 0x06000141  slot 65535  RVA 0x047D65A8
    public bool get_preserveAspect();
    // 0x06000142  slot 65535  RVA 0x047D65B0
    public void set_preserveAspect(bool value);
    // 0x06000143  slot 65535  RVA 0x047D6634
    public bool get_fillCenter();
    // 0x06000144  slot 65535  RVA 0x047D663C
    public void set_fillCenter(bool value);
    // 0x06000145  slot 65535  RVA 0x047D66C0
    public FillMethod get_fillMethod();
    // 0x06000146  slot 65535  RVA 0x047D66C8
    public void set_fillMethod(FillMethod value);
    // 0x06000147  slot 65535  RVA 0x047D6744
    public float get_fillAmount();
    // 0x06000148  slot 65535  RVA 0x047D674C
    public void set_fillAmount(float value);
    // 0x06000149  slot 65535  RVA 0x047D67DC
    public bool get_fillClockwise();
    // 0x0600014A  slot 65535  RVA 0x047D67E4
    public void set_fillClockwise(bool value);
    // 0x0600014B  slot 65535  RVA 0x047D6868
    public int get_fillOrigin();
    // 0x0600014C  slot 65535  RVA 0x047D6870
    public void set_fillOrigin(int value);
    // 0x0600014D  slot 65535  RVA 0x047D68F4
    public float get_eventAlphaThreshold();
    // 0x0600014E  slot 65535  RVA 0x047D6904
    public void set_eventAlphaThreshold(float value);
    // 0x0600014F  slot 65535  RVA 0x047D6914
    public float get_alphaHitTestMinimumThreshold();
    // 0x06000150  slot 65535  RVA 0x047D691C
    public void set_alphaHitTestMinimumThreshold(float value);
    // 0x06000151  slot 65535  RVA 0x047D6924
    public bool get_useSpriteMesh();
    // 0x06000152  slot 65535  RVA 0x047D692C
    public void set_useSpriteMesh(bool value);
    // 0x06000153  slot 65535  RVA 0x047D69B0
    protected void .ctor();
    // 0x06000154  slot 65535  RVA 0x047D69FC
    public static UnityEngine.Material get_defaultETC1GraphicMaterial();
    // 0x06000155  slot 35  RVA 0x047D6AFC
    public virtual UnityEngine.Texture get_mainTexture();
    // 0x06000156  slot 65535  RVA 0x047D6CA0
    public bool get_hasBorder();
    // 0x06000157  slot 65535  RVA 0x047D6D68
    public float get_pixelsPerUnitMultiplier();
    // 0x06000158  slot 65535  RVA 0x047D6D70
    public void set_pixelsPerUnitMultiplier(float value);
    // 0x06000159  slot 65535  RVA 0x047D6DB4
    public float get_pixelsPerUnit();
    // 0x0600015A  slot 65535  RVA 0x047D6ECC
    protected float get_multipliedPixelsPerUnit();
    // 0x0600015B  slot 32  RVA 0x047D6EF4
    public virtual UnityEngine.Material get_material();
    // 0x0600015C  slot 33  RVA 0x047D7054
    public virtual void set_material(UnityEngine.Material value);
    // 0x0600015D  slot 77  RVA 0x047D705C
    public virtual void OnBeforeSerialize();
    // 0x0600015E  slot 78  RVA 0x047D7060
    public virtual void OnAfterDeserialize();
    // 0x0600015F  slot 65535  RVA 0x047D70C4
    private void PreserveSpriteAspectRatio(UnityEngine.Rect rect, UnityEngine.Vector2 spriteSize);
    // 0x06000160  slot 65535  RVA 0x047D7228
    private UnityEngine.Vector4 GetDrawingDimensions(bool shouldPreserveAspect);
    // 0x06000161  slot 45  RVA 0x047D7518
    public virtual void SetNativeSize();
    // 0x06000162  slot 44  RVA 0x047D7694
    protected virtual void OnPopulateMesh(UnityEngine.UI.VertexHelper toFill);
    // 0x06000163  slot 65535  RVA 0x047D62F0
    private void TrackSprite();
    // 0x06000164  slot 5  RVA 0x047DA490
    protected virtual void OnEnable();
    // 0x06000165  slot 7  RVA 0x047DA4B8
    protected virtual void OnDisable();
    // 0x06000166  slot 40  RVA 0x047DA5C4
    protected virtual void UpdateMaterial();
    // 0x06000167  slot 15  RVA 0x047DA6E4
    protected virtual void OnCanvasHierarchyChanged();
    // 0x06000168  slot 65535  RVA 0x047D77E4
    private void GenerateSimpleSprite(UnityEngine.UI.VertexHelper vh, bool lPreserveAspect);
    // 0x06000169  slot 65535  RVA 0x047D7AF8
    private void GenerateSprite(UnityEngine.UI.VertexHelper vh, bool lPreserveAspect);
    // 0x0600016A  slot 65535  RVA 0x047D7EA0
    private void GenerateSlicedSprite(UnityEngine.UI.VertexHelper toFill);
    // 0x0600016B  slot 65535  RVA 0x047D875C
    private void GenerateTiledSprite(UnityEngine.UI.VertexHelper toFill);
    // 0x0600016C  slot 65535  RVA 0x047DABE4
    private static void AddQuad(UnityEngine.UI.VertexHelper vertexHelper, UnityEngine.Vector3[] quadPositions, UnityEngine.Color32 color, UnityEngine.Vector3[] quadUVs);
    // 0x0600016D  slot 65535  RVA 0x047DAA04
    private static void AddQuad(UnityEngine.UI.VertexHelper vertexHelper, UnityEngine.Vector2 posMin, UnityEngine.Vector2 posMax, UnityEngine.Color32 color, UnityEngine.Vector2 uvMin, UnityEngine.Vector2 uvMax);
    // 0x0600016E  slot 65535  RVA 0x047DA804
    private UnityEngine.Vector4 GetAdjustedBorders(UnityEngine.Vector4 border, UnityEngine.Rect adjustedRect);
    // 0x0600016F  slot 65535  RVA 0x047D966C
    private void GenerateFilledSprite(UnityEngine.UI.VertexHelper toFill, bool preserveAspect);
    // 0x06000170  slot 65535  RVA 0x047DAD18
    private static bool RadialCut(UnityEngine.Vector3[] xy, UnityEngine.Vector3[] uv, float fill, bool invert, int corner);
    // 0x06000171  slot 65535  RVA 0x047DAE50
    private static void RadialCut(UnityEngine.Vector3[] xy, float cos, float sin, bool invert, int corner);
    // 0x06000172  slot 79  RVA 0x047DB24C
    public virtual void CalculateLayoutInputHorizontal();
    // 0x06000173  slot 80  RVA 0x047DB250
    public virtual void CalculateLayoutInputVertical();
    // 0x06000174  slot 81  RVA 0x047DB254
    public virtual float get_minWidth();
    // 0x06000175  slot 82  RVA 0x047DB25C
    public virtual float get_preferredWidth();
    // 0x06000176  slot 83  RVA 0x047DB34C
    public virtual float get_flexibleWidth();
    // 0x06000177  slot 84  RVA 0x047DB354
    public virtual float get_minHeight();
    // 0x06000178  slot 85  RVA 0x047DB35C
    public virtual float get_preferredHeight();
    // 0x06000179  slot 86  RVA 0x047DB44C
    public virtual float get_flexibleHeight();
    // 0x0600017A  slot 87  RVA 0x047DB454
    public virtual int get_layoutPriority();
    // 0x0600017B  slot 88  RVA 0x047DB45C
    public virtual bool IsRaycastLocationValid(UnityEngine.Vector2 screenPoint, UnityEngine.Camera eventCamera);
    // 0x0600017C  slot 65535  RVA 0x047DB830
    private UnityEngine.Vector2 MapCoordinate(UnityEngine.Vector2 local, UnityEngine.Rect rect);
    // 0x0600017D  slot 65535  RVA 0x047DBC5C
    private static void RebuildImage(UnityEngine.U2D.SpriteAtlas spriteAtlas);
    // 0x0600017E  slot 65535  RVA 0x047DA320
    private static void TrackImage(UnityEngine.UI.Image g);
    // 0x0600017F  slot 65535  RVA 0x047DA538
    private static void UnTrackImage(UnityEngine.UI.Image g);
    // 0x06000180  slot 13  RVA 0x047DBE34
    protected virtual void OnDidApplyAnimationProperties();
    // 0x06000181  slot 65535  RVA 0x047DBE70
    private static void .cctor();
    // 0x1700004D
    public T sprite { get; set; }
    // 0x1700004E
    public T overrideSprite { get; set; }
    // 0x1700004F
    public T activeSprite { get; set; }
    // 0x17000050
    public T type { get; set; }
    // 0x17000051
    public T preserveAspect { get; set; }
    // 0x17000052
    public T fillCenter { get; set; }
    // 0x17000053
    public TProcessor fillMethod { get; set; }
    // 0x17000054
    public FieldType fillAmount { get; set; }
    // 0x17000055
    public ReturnType fillClockwise { get; set; }
    // 0x17000056
    public FieldType fillOrigin { get; set; }
    // 0x17000057
    public FieldType eventAlphaThreshold { get; set; }
    // 0x17000058
    public ReturnType alphaHitTestMinimumThreshold { get; set; }
    // 0x17000059
    public ReturnType useSpriteMesh { get; set; }
    // 0x1700005A
    public T defaultETC1GraphicMaterial { get; set; }
    // 0x1700005B
    public FieldType mainTexture { get; set; }
    // 0x1700005C
    public FieldType hasBorder { get; set; }
    // 0x1700005D
    public FieldType pixelsPerUnitMultiplier { get; set; }
    // 0x1700005E
    public T pixelsPerUnit { get; set; }
    // 0x1700005F
    public U multipliedPixelsPerUnit { get; set; }
    // 0x17000060
    public T material { get; set; }
    // 0x17000061
    public T minWidth { get; set; }
    // 0x17000062
    public T preferredWidth { get; set; }
    // 0x17000063
    public T flexibleWidth { get; set; }
    // 0x17000064
    public T minHeight { get; set; }
    // 0x17000065
    public T preferredHeight { get; set; }
    // 0x17000066
    public T flexibleHeight { get; set; }
    // 0x17000067
    public T layoutPriority { get; set; }
  }
}

  // token 0x0200002D
  public sealed enum ContentType
  {
    // 0x040000F8
    int value__;
    // 0x040000F9
    ContentType Standard;
    // 0x040000FA
    ContentType Autocorrected;
    // 0x040000FB
    ContentType IntegerNumber;
    // 0x040000FC
    ContentType DecimalNumber;
    // 0x040000FD
    ContentType Alphanumeric;
    // 0x040000FE
    ContentType Name;
    // 0x040000FF
    ContentType EmailAddress;
    // 0x04000100
    ContentType Password;
    // 0x04000101
    ContentType Pin;
    // 0x04000102
    ContentType Custom;
  }

  // token 0x0200002E
  public sealed enum InputType
  {
    // 0x04000103
    int value__;
    // 0x04000104
    InputType Standard;
    // 0x04000105
    InputType AutoCorrect;
    // 0x04000106
    InputType Password;
  }

  // token 0x0200002F
  public sealed enum CharacterValidation
  {
    // 0x04000107
    int value__;
    // 0x04000108
    CharacterValidation None;
    // 0x04000109
    CharacterValidation Integer;
    // 0x0400010A
    CharacterValidation Decimal;
    // 0x0400010B
    CharacterValidation Alphanumeric;
    // 0x0400010C
    CharacterValidation Name;
    // 0x0400010D
    CharacterValidation EmailAddress;
  }

  // token 0x02000030
  public sealed enum LineType
  {
    // 0x0400010E
    int value__;
    // 0x0400010F
    LineType SingleLine;
    // 0x04000110
    LineType MultiLineSubmit;
    // 0x04000111
    LineType MultiLineNewline;
  }

  // token 0x02000031
  public sealed class OnValidateInput : System.MulticastDelegate
  {
    // 0x0600021F  slot 65535  RVA 0x04815918
    public void .ctor(object object, System.IntPtr method);
    // 0x06000220  slot 13  RVA 0x04815978
    public virtual char Invoke(string text, int charIndex, char addedChar);
    // 0x06000221  slot 14  RVA 0x04815D38
    public virtual System.IAsyncResult BeginInvoke(string text, int charIndex, char addedChar, System.AsyncCallback callback, object object);
    // 0x06000222  slot 15  RVA 0x04815DFC
    public virtual char EndInvoke(System.IAsyncResult result);
  }

  // token 0x02000032
  public class SubmitEvent : UnityEngine.Events.UnityEvent<string>
  {
    // 0x06000223  slot 65535  RVA 0x04815E28
    public void .ctor();
  }

  // token 0x02000033
  public class OnChangeEvent : UnityEngine.Events.UnityEvent<string>
  {
    // 0x06000224  slot 65535  RVA 0x048158CC
    public void .ctor();
  }

  // token 0x02000034
  protected sealed enum EditState
  {
    // 0x04000112
    int value__;
    // 0x04000113
    EditState Continue;
    // 0x04000114
    EditState Finish;
  }

  // token 0x02000035
  private sealed class <CaretBlink>d__161
  {
    // 0x04000115
    int <>1__state;
    // 0x04000116
    object <>2__current;
    // 0x04000117
    UnityEngine.UI.InputField <>4__this;
    // 0x06000225  slot 65535  RVA 0x0481541C
    public void .ctor(int <>1__state);
    // 0x06000226  slot 5  RVA 0x04815448
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000227  slot 6  RVA 0x0481544C
    private virtual sealed bool MoveNext();
    // 0x06000228  slot 4  RVA 0x0481555C
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x06000229  slot 8  RVA 0x04815564
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x0600022A  slot 7  RVA 0x048155A4
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x17000094
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x17000095
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x02000036
  private sealed class <MouseDragOutsideRect>d__181
  {
    // 0x04000118
    int <>1__state;
    // 0x04000119
    object <>2__current;
    // 0x0400011A
    UnityEngine.EventSystems.PointerEventData eventData;
    // 0x0400011B
    UnityEngine.UI.InputField <>4__this;
    // 0x0600022B  slot 65535  RVA 0x048155AC
    public void .ctor(int <>1__state);
    // 0x0600022C  slot 5  RVA 0x048155D8
    private virtual sealed void System.IDisposable.Dispose();
    // 0x0600022D  slot 6  RVA 0x048155DC
    private virtual sealed bool MoveNext();
    // 0x0600022E  slot 4  RVA 0x0481587C
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x0600022F  slot 8  RVA 0x04815884
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000230  slot 7  RVA 0x048158C4
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x17000096
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x17000097
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace UnityEngine.UI
{
  // token 0x0200002C
  public class InputField : UnityEngine.UI.Selectable
  {
    // 0x040000C5
    UnityEngine.TouchScreenKeyboard m_Keyboard;
    // 0x040000C6
    char[] kSeparators;
    // 0x040000C7
    UnityEngine.UI.Text m_TextComponent;
    // 0x040000C8
    UnityEngine.UI.Graphic m_Placeholder;
    // 0x040000C9
    ContentType m_ContentType;
    // 0x040000CA
    InputType m_InputType;
    // 0x040000CB
    char m_AsteriskChar;
    // 0x040000CC
    UnityEngine.TouchScreenKeyboardType m_KeyboardType;
    // 0x040000CD
    LineType m_LineType;
    // 0x040000CE
    bool m_HideMobileInput;
    // 0x040000CF
    CharacterValidation m_CharacterValidation;
    // 0x040000D0
    int m_CharacterLimit;
    // 0x040000D1
    SubmitEvent m_OnEndEdit;
    // 0x040000D2
    OnChangeEvent m_OnValueChanged;
    // 0x040000D3
    OnValidateInput m_OnValidateInput;
    // 0x040000D4
    UnityEngine.Color m_CaretColor;
    // 0x040000D5
    bool m_CustomCaretColor;
    // 0x040000D6
    UnityEngine.Color m_SelectionColor;
    // 0x040000D7
    string m_Text;
    // 0x040000D8
    float m_CaretBlinkRate;
    // 0x040000D9
    int m_CaretWidth;
    // 0x040000DA
    bool m_ReadOnly;
    // 0x040000DB
    bool m_ShouldActivateOnSelect;
    // 0x040000DC
    int m_CaretPosition;
    // 0x040000DD
    int m_CaretSelectPosition;
    // 0x040000DE
    UnityEngine.RectTransform caretRectTrans;
    // 0x040000DF
    UnityEngine.UIVertex[] m_CursorVerts;
    // 0x040000E0
    UnityEngine.TextGenerator m_InputTextCache;
    // 0x040000E1
    UnityEngine.CanvasRenderer m_CachedInputRenderer;
    // 0x040000E2
    bool m_PreventFontCallback;
    // 0x040000E3
    UnityEngine.Mesh m_Mesh;
    // 0x040000E4
    bool m_AllowInput;
    // 0x040000E5
    bool m_ShouldActivateNextUpdate;
    // 0x040000E6
    bool m_UpdateDrag;
    // 0x040000E7
    bool m_DragPositionOutOfBounds;
    // 0x040000E8
    float kHScrollSpeed;
    // 0x040000E9
    float kVScrollSpeed;
    // 0x040000EA
    bool m_CaretVisible;
    // 0x040000EB
    UnityEngine.Coroutine m_BlinkCoroutine;
    // 0x040000EC
    float m_BlinkStartTime;
    // 0x040000ED
    int m_DrawStart;
    // 0x040000EE
    int m_DrawEnd;
    // 0x040000EF
    UnityEngine.Coroutine m_DragCoroutine;
    // 0x040000F0
    string m_OriginalText;
    // 0x040000F1
    bool m_WasCanceled;
    // 0x040000F2
    bool m_HasDoneFocusTransition;
    // 0x040000F3
    UnityEngine.WaitForSecondsRealtime m_WaitForSecondsRealtime;
    // 0x040000F4
    bool m_TouchKeyboardAllowsInPlaceEditing;
    // 0x040000F5
    string kEmailSpecialCharacters;
    // 0x040000F6
    UnityEngine.Event m_ProcessingEvent;
    // 0x040000F7
    int k_MaxTextLength;
    // 0x06000182  slot 65535  RVA 0x047DBF8C
    private UnityEngine.EventSystems.BaseInput get_input();
    // 0x06000183  slot 65535  RVA 0x047DC0D4
    private string get_compositionString();
    // 0x06000184  slot 65535  RVA 0x047DC174
    protected void .ctor();
    // 0x06000185  slot 65535  RVA 0x047DC3EC
    protected UnityEngine.Mesh get_mesh();
    // 0x06000186  slot 65535  RVA 0x047DC498
    protected UnityEngine.TextGenerator get_cachedInputTextGenerator();
    // 0x06000187  slot 65535  RVA 0x047DC500
    public void set_shouldHideMobileInput(bool value);
    // 0x06000188  slot 65535  RVA 0x047DC55C
    public bool get_shouldHideMobileInput();
    // 0x06000189  slot 59  RVA 0x047DC5B0
    public virtual void set_shouldActivateOnSelect(bool value);
    // 0x0600018A  slot 60  RVA 0x047DC5BC
    public virtual bool get_shouldActivateOnSelect();
    // 0x0600018B  slot 65535  RVA 0x047DC5EC
    public string get_text();
    // 0x0600018C  slot 65535  RVA 0x047DC5F4
    public void set_text(string value);
    // 0x0600018D  slot 65535  RVA 0x047DC91C
    public void SetTextWithoutNotify(string input);
    // 0x0600018E  slot 65535  RVA 0x047DC5FC
    private void SetText(string value, bool sendCallback);
    // 0x0600018F  slot 65535  RVA 0x047DCE14
    public bool get_isFocused();
    // 0x06000190  slot 65535  RVA 0x047DCE1C
    public float get_caretBlinkRate();
    // 0x06000191  slot 65535  RVA 0x047DCE24
    public void set_caretBlinkRate(float value);
    // 0x06000192  slot 65535  RVA 0x047DCF04
    public int get_caretWidth();
    // 0x06000193  slot 65535  RVA 0x047DCF0C
    public void set_caretWidth(int value);
    // 0x06000194  slot 65535  RVA 0x047DCFE8
    public UnityEngine.UI.Text get_textComponent();
    // 0x06000195  slot 65535  RVA 0x047DCFF0
    public void set_textComponent(UnityEngine.UI.Text value);
    // 0x06000196  slot 65535  RVA 0x047DD294
    public UnityEngine.UI.Graphic get_placeholder();
    // 0x06000197  slot 65535  RVA 0x047DD29C
    public void set_placeholder(UnityEngine.UI.Graphic value);
    // 0x06000198  slot 65535  RVA 0x047DD2F8
    public UnityEngine.Color get_caretColor();
    // 0x06000199  slot 65535  RVA 0x047DD340
    public void set_caretColor(UnityEngine.Color value);
    // 0x0600019A  slot 65535  RVA 0x047DD37C
    public bool get_customCaretColor();
    // 0x0600019B  slot 65535  RVA 0x047DD384
    public void set_customCaretColor(bool value);
    // 0x0600019C  slot 65535  RVA 0x047DD3A8
    public UnityEngine.Color get_selectionColor();
    // 0x0600019D  slot 65535  RVA 0x047DD3BC
    public void set_selectionColor(UnityEngine.Color value);
    // 0x0600019E  slot 65535  RVA 0x047DD3F8
    public SubmitEvent get_onEndEdit();
    // 0x0600019F  slot 65535  RVA 0x047DD400
    public void set_onEndEdit(SubmitEvent value);
    // 0x060001A0  slot 65535  RVA 0x047DD45C
    public OnChangeEvent get_onValueChange();
    // 0x060001A1  slot 65535  RVA 0x047DD464
    public void set_onValueChange(OnChangeEvent value);
    // 0x060001A2  slot 65535  RVA 0x047DD4C4
    public OnChangeEvent get_onValueChanged();
    // 0x060001A3  slot 65535  RVA 0x047DD468
    public void set_onValueChanged(OnChangeEvent value);
    // 0x060001A4  slot 65535  RVA 0x047DD4CC
    public OnValidateInput get_onValidateInput();
    // 0x060001A5  slot 65535  RVA 0x047DD4D4
    public void set_onValidateInput(OnValidateInput value);
    // 0x060001A6  slot 65535  RVA 0x047DD530
    public int get_characterLimit();
    // 0x060001A7  slot 65535  RVA 0x047DD538
    public void set_characterLimit(int value);
    // 0x060001A8  slot 65535  RVA 0x047DD604
    public ContentType get_contentType();
    // 0x060001A9  slot 65535  RVA 0x047DD60C
    public void set_contentType(ContentType value);
    // 0x060001AA  slot 65535  RVA 0x047DD73C
    public LineType get_lineType();
    // 0x060001AB  slot 65535  RVA 0x047DD744
    public void set_lineType(LineType value);
    // 0x060001AC  slot 65535  RVA 0x047DD880
    public InputType get_inputType();
    // 0x060001AD  slot 65535  RVA 0x047DD888
    public void set_inputType(InputType value);
    // 0x060001AE  slot 65535  RVA 0x047DD928
    public UnityEngine.TouchScreenKeyboard get_touchScreenKeyboard();
    // 0x060001AF  slot 65535  RVA 0x047DD930
    public UnityEngine.TouchScreenKeyboardType get_keyboardType();
    // 0x060001B0  slot 65535  RVA 0x047DD938
    public void set_keyboardType(UnityEngine.TouchScreenKeyboardType value);
    // 0x060001B1  slot 65535  RVA 0x047DD9C0
    public CharacterValidation get_characterValidation();
    // 0x060001B2  slot 65535  RVA 0x047DD9C8
    public void set_characterValidation(CharacterValidation value);
    // 0x060001B3  slot 65535  RVA 0x047DDA50
    public bool get_readOnly();
    // 0x060001B4  slot 65535  RVA 0x047DDA58
    public void set_readOnly(bool value);
    // 0x060001B5  slot 65535  RVA 0x047DDA64
    public bool get_multiLine();
    // 0x060001B6  slot 65535  RVA 0x047DDA78
    public char get_asteriskChar();
    // 0x060001B7  slot 65535  RVA 0x047DDA80
    public void set_asteriskChar(char value);
    // 0x060001B8  slot 65535  RVA 0x047DDAF8
    public bool get_wasCanceled();
    // 0x060001B9  slot 65535  RVA 0x047DDB00
    protected void ClampPos(int pos);
    // 0x060001BA  slot 65535  RVA 0x047DDB38
    protected int get_caretPositionInternal();
    // 0x060001BB  slot 65535  RVA 0x047DDB68
    protected void set_caretPositionInternal(int value);
    // 0x060001BC  slot 65535  RVA 0x047DDBA0
    protected int get_caretSelectPositionInternal();
    // 0x060001BD  slot 65535  RVA 0x047DDBD0
    protected void set_caretSelectPositionInternal(int value);
    // 0x060001BE  slot 65535  RVA 0x047DDC08
    private bool get_hasSelection();
    // 0x060001BF  slot 65535  RVA 0x047DDC3C
    public int get_caretPosition();
    // 0x060001C0  slot 65535  RVA 0x047DDC6C
    public void set_caretPosition(int value);
    // 0x060001C1  slot 65535  RVA 0x047DDD58
    public int get_selectionAnchorPosition();
    // 0x060001C2  slot 65535  RVA 0x047DDC98
    public void set_selectionAnchorPosition(int value);
    // 0x060001C3  slot 65535  RVA 0x047DDD88
    public int get_selectionFocusPosition();
    // 0x060001C4  slot 65535  RVA 0x047DDCF8
    public void set_selectionFocusPosition(int value);
    // 0x060001C5  slot 5  RVA 0x047DDDB8
    protected virtual void OnEnable();
    // 0x060001C6  slot 7  RVA 0x047DE04C
    protected virtual void OnDisable();
    // 0x060001C7  slot 65535  RVA 0x047DE44C
    private System.Collections.IEnumerator CaretBlink();
    // 0x060001C8  slot 65535  RVA 0x047DE4B8
    private void SetCaretVisible();
    // 0x060001C9  slot 65535  RVA 0x047DCEA4
    private void SetCaretActive();
    // 0x060001CA  slot 65535  RVA 0x047DE4F8
    private void UpdateCaretMaterial();
    // 0x060001CB  slot 65535  RVA 0x047DE630
    protected void OnFocus();
    // 0x060001CC  slot 65535  RVA 0x047DE634
    protected void SelectAll();
    // 0x060001CD  slot 65535  RVA 0x047DE680
    public void MoveTextEnd(bool shift);
    // 0x060001CE  slot 65535  RVA 0x047DE71C
    public void MoveTextStart(bool shift);
    // 0x060001CF  slot 65535  RVA 0x047DE7A4
    private static string get_clipboard();
    // 0x060001D0  slot 65535  RVA 0x047DE800
    private static void set_clipboard(string value);
    // 0x060001D1  slot 65535  RVA 0x047DE864
    private bool InPlaceEditing();
    // 0x060001D2  slot 65535  RVA 0x047DE8A0
    private void UpdateCaretFromKeyboard();
    // 0x060001D3  slot 61  RVA 0x047DE98C
    protected virtual void LateUpdate();
    // 0x060001D4  slot 65535  RVA 0x047DFC84
    public UnityEngine.Vector2 ScreenToLocal(UnityEngine.Vector2 screen);
    // 0x060001D5  slot 65535  RVA 0x047DFEE4
    private int GetUnclampedCharacterLineFromPosition(UnityEngine.Vector2 pos, UnityEngine.TextGenerator generator);
    // 0x060001D6  slot 65535  RVA 0x047E0114
    protected int GetCharacterIndexFromPosition(UnityEngine.Vector2 pos);
    // 0x060001D7  slot 65535  RVA 0x047E0558
    private bool MayDrag(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060001D8  slot 62  RVA 0x047E0644
    public virtual void OnBeginDrag(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060001D9  slot 63  RVA 0x047E0670
    public virtual void OnDrag(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060001DA  slot 65535  RVA 0x047E0834
    private System.Collections.IEnumerator MouseDragOutsideRect(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060001DB  slot 64  RVA 0x047E08AC
    public virtual void OnEndDrag(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060001DC  slot 32  RVA 0x047E08D4
    public virtual void OnPointerDown(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060001DD  slot 65535  RVA 0x047E0AE0
    protected EditState KeyPressed(UnityEngine.Event evt);
    // 0x060001DE  slot 65535  RVA 0x047E15E0
    private bool IsValidChar(char c);
    // 0x060001DF  slot 65535  RVA 0x047E1650
    public void ProcessEvent(UnityEngine.Event e);
    // 0x060001E0  slot 65  RVA 0x047E1654
    public virtual void OnUpdateSelected(UnityEngine.EventSystems.BaseEventData eventData);
    // 0x060001E1  slot 65535  RVA 0x047E1094
    private string GetSelectedString();
    // 0x060001E2  slot 65535  RVA 0x047E1788
    private int FindtNextWordBegin();
    // 0x060001E3  slot 65535  RVA 0x047E1490
    private void MoveRight(bool shift, bool ctrl);
    // 0x060001E4  slot 65535  RVA 0x047E1858
    private int FindtPrevWordBegin();
    // 0x060001E5  slot 65535  RVA 0x047E1358
    private void MoveLeft(bool shift, bool ctrl);
    // 0x060001E6  slot 65535  RVA 0x047E190C
    private int DetermineCharacterLine(int charPos, UnityEngine.TextGenerator generator);
    // 0x060001E7  slot 65535  RVA 0x047E1A28
    private int LineUpCharacterPosition(int originalPos, bool goToFirstChar);
    // 0x060001E8  slot 65535  RVA 0x047E1DAC
    private int LineDownCharacterPosition(int originalPos, bool goToLastChar);
    // 0x060001E9  slot 65535  RVA 0x047E15D4
    private void MoveDown(bool shift);
    // 0x060001EA  slot 65535  RVA 0x047E208C
    private void MoveDown(bool shift, bool goToLastChar);
    // 0x060001EB  slot 65535  RVA 0x047E15C8
    private void MoveUp(bool shift);
    // 0x060001EC  slot 65535  RVA 0x047E21CC
    private void MoveUp(bool shift, bool goToFirstChar);
    // 0x060001ED  slot 65535  RVA 0x047E1140
    private void Delete();
    // 0x060001EE  slot 65535  RVA 0x047E0FEC
    private void ForwardSpace();
    // 0x060001EF  slot 65535  RVA 0x047E0EFC
    private void Backspace();
    // 0x060001F0  slot 65535  RVA 0x047E2318
    private void Insert(char c);
    // 0x060001F1  slot 65535  RVA 0x047E1300
    private void UpdateTouchKeyboardFromEditChanges();
    // 0x060001F2  slot 65535  RVA 0x047DFC60
    private void SendOnValueChangedAndUpdateLabel();
    // 0x060001F3  slot 65535  RVA 0x047DC924
    private void SendOnValueChanged();
    // 0x060001F4  slot 65535  RVA 0x047E2404
    protected void SendOnSubmit();
    // 0x060001F5  slot 66  RVA 0x047E2488
    protected virtual void Append(string input);
    // 0x060001F6  slot 67  RVA 0x047E2548
    protected virtual void Append(char input);
    // 0x060001F7  slot 65535  RVA 0x047DC9A8
    protected void UpdateLabel();
    // 0x060001F8  slot 65535  RVA 0x047E33F4
    private bool IsSelectionVisible();
    // 0x060001F9  slot 65535  RVA 0x047E3464
    private static int GetLineStartPosition(UnityEngine.TextGenerator gen, int line);
    // 0x060001FA  slot 65535  RVA 0x047E03C4
    private static int GetLineEndPosition(UnityEngine.TextGenerator gen, int line);
    // 0x060001FB  slot 65535  RVA 0x047E27D0
    private void SetDrawRangeToContainCaretPosition(int caretPos);
    // 0x060001FC  slot 65535  RVA 0x047E35D4
    public void ForceLabelUpdate();
    // 0x060001FD  slot 65535  RVA 0x047DCF84
    private void MarkGeometryAsDirty();
    // 0x060001FE  slot 68  RVA 0x047E35D8
    public virtual void Rebuild(UnityEngine.UI.CanvasUpdate update);
    // 0x060001FF  slot 69  RVA 0x047E3A58
    public virtual void LayoutComplete();
    // 0x06000200  slot 70  RVA 0x047E3A5C
    public virtual void GraphicUpdateComplete();
    // 0x06000201  slot 65535  RVA 0x047E35E8
    private void UpdateGeometry();
    // 0x06000202  slot 65535  RVA 0x047DF0FC
    private void AssignPositioningIfNeeded();
    // 0x06000203  slot 65535  RVA 0x047E3A60
    private void OnFillVBO(UnityEngine.Mesh vbo);
    // 0x06000204  slot 65535  RVA 0x047E3C78
    private void GenerateCaret(UnityEngine.UI.VertexHelper vbo, UnityEngine.Vector2 roundingOffset);
    // 0x06000205  slot 65535  RVA 0x047E4B70
    private void CreateCursorVerts();
    // 0x06000206  slot 65535  RVA 0x047E43A4
    private void GenerateHighlight(UnityEngine.UI.VertexHelper vbo, UnityEngine.Vector2 roundingOffset);
    // 0x06000207  slot 65535  RVA 0x047DF608
    protected char Validate(string text, int pos, char ch);
    // 0x06000208  slot 65535  RVA 0x047E4CAC
    public void ActivateInputField();
    // 0x06000209  slot 65535  RVA 0x047DEDA0
    private void ActivateInputFieldInternal();
    // 0x0600020A  slot 36  RVA 0x047E4DE8
    public virtual void OnSelect(UnityEngine.EventSystems.BaseEventData eventData);
    // 0x0600020B  slot 71  RVA 0x047E4E34
    public virtual void OnPointerClick(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x0600020C  slot 65535  RVA 0x047DE2A8
    public void DeactivateInputField();
    // 0x0600020D  slot 37  RVA 0x047E4E54
    public virtual void OnDeselect(UnityEngine.EventSystems.BaseEventData eventData);
    // 0x0600020E  slot 72  RVA 0x047E4E84
    public virtual void OnSubmit(UnityEngine.EventSystems.BaseEventData eventData);
    // 0x0600020F  slot 65535  RVA 0x047DD684
    private void EnforceContentType();
    // 0x06000210  slot 65535  RVA 0x047DC340
    private void EnforceTextHOverflow();
    // 0x06000211  slot 65535  RVA 0x047DD810
    private void SetToCustomIfContentTypeIsNot(ContentType[] allowedContentTypes);
    // 0x06000212  slot 65535  RVA 0x047DD910
    private void SetToCustom();
    // 0x06000213  slot 26  RVA 0x047E4ED8
    protected virtual void DoStateTransition(SelectionState state, bool instant);
    // 0x06000214  slot 73  RVA 0x047E4F04
    public virtual void CalculateLayoutInputHorizontal();
    // 0x06000215  slot 74  RVA 0x047E4F08
    public virtual void CalculateLayoutInputVertical();
    // 0x06000216  slot 75  RVA 0x047E4F0C
    public virtual float get_minWidth();
    // 0x06000217  slot 76  RVA 0x047E4F14
    public virtual float get_preferredWidth();
    // 0x06000218  slot 77  RVA 0x047E5050
    public virtual float get_flexibleWidth();
    // 0x06000219  slot 78  RVA 0x047E5058
    public virtual float get_minHeight();
    // 0x0600021A  slot 79  RVA 0x047E5060
    public virtual float get_preferredHeight();
    // 0x0600021B  slot 80  RVA 0x047E51C8
    public virtual float get_flexibleHeight();
    // 0x0600021C  slot 81  RVA 0x047E51D0
    public virtual int get_layoutPriority();
    // 0x0600021D  slot 65535  RVA 0x047E51D8
    private static void .cctor();
    // 0x0600021E  slot 46  RVA 0x047E5268
    private virtual sealed UnityEngine.Transform UnityEngine.UI.ICanvasElement.get_transform();
    // 0x17000068
    public T input { get; set; }
    // 0x17000069
    public T compositionString { get; set; }
    // 0x1700006A
    public T mesh { get; set; }
    // 0x1700006B
    public T cachedInputTextGenerator { get; set; }
    // 0x1700006C
    public T shouldHideMobileInput { get; set; }
    // 0x1700006D
    public T shouldActivateOnSelect { get; set; }
    // 0x1700006E
    public T text { get; set; }
    // 0x1700006F
    public ArrayType isFocused { get; set; }
    // 0x17000070
    public FieldType caretBlinkRate { get; set; }
    // 0x17000071
    public ReturnType caretWidth { get; set; }
    // 0x17000072
    public FieldType textComponent { get; set; }
    // 0x17000073
    public FieldType placeholder { get; set; }
    // 0x17000074
    public ReturnType caretColor { get; set; }
    // 0x17000075
    public ReturnType customCaretColor { get; set; }
    // 0x17000076
    public T selectionColor { get; set; }
    // 0x17000077
    public FieldType onEndEdit { get; set; }
    // 0x17000078
    public FieldType onValueChange { get; set; }
    // 0x17000079
    public T onValueChanged { get; set; }
    // 0x1700007A
    public T onValidateInput { get; set; }
    // 0x1700007B
    public T characterLimit { get; set; }
    // 0x1700007C
    public T contentType { get; set; }
    // 0x1700007D
    public T lineType { get; set; }
    // 0x1700007E
    public T inputType { get; set; }
    // 0x1700007F
    public T touchScreenKeyboard { get; set; }
    // 0x17000080
    public T keyboardType { get; set; }
    // 0x17000081
    public T characterValidation { get; set; }
    // 0x17000082
    public T readOnly { get; set; }
    // 0x17000083
    public T multiLine { get; set; }
    // 0x17000084
    public T asteriskChar { get; set; }
    // 0x17000085
    public T wasCanceled { get; set; }
    // 0x17000086
    public T caretPositionInternal { get; set; }
    // 0x17000087
    public T caretSelectPositionInternal { get; set; }
    // 0x17000088
    public T hasSelection { get; set; }
    // 0x17000089
    public T caretPosition { get; set; }
    // 0x1700008A
    public T selectionAnchorPosition { get; set; }
    // 0x1700008B
    public T selectionFocusPosition { get; set; }
    // 0x1700008C
    public T clipboard { get; set; }
    // 0x1700008D
    public T minWidth { get; set; }
    // 0x1700008E
    public ObjectT preferredWidth { get; set; }
    // 0x1700008F
    public ObjectT flexibleWidth { get; set; }
    // 0x17000090
    public TEnum minHeight { get; set; }
    // 0x17000091
    public TEnum preferredHeight { get; set; }
    // 0x17000092
    public T1 flexibleHeight { get; set; }
    // 0x17000093
    public TParam layoutPriority { get; set; }
  }
}

  // token 0x02000038
  public sealed enum AspectMode
  {
    // 0x04000122
    int value__;
    // 0x04000123
    AspectMode None;
    // 0x04000124
    AspectMode WidthControlsHeight;
    // 0x04000125
    AspectMode HeightControlsWidth;
    // 0x04000126
    AspectMode FitInParent;
    // 0x04000127
    AspectMode EnvelopeParent;
  }

namespace UnityEngine.UI
{
  // token 0x02000037
  public class AspectRatioFitter : UnityEngine.EventSystems.UIBehaviour
  {
    // 0x0400011C
    AspectMode m_AspectMode;
    // 0x0400011D
    float m_AspectRatio;
    // 0x0400011E
    UnityEngine.RectTransform m_Rect;
    // 0x0400011F
    bool m_DelayedSetDirty;
    // 0x04000120
    bool m_DoesParentExist;
    // 0x04000121
    UnityEngine.DrivenRectTransformTracker m_Tracker;
    // 0x06000231  slot 65535  RVA 0x0328D4E4
    public AspectMode get_aspectMode();
    // 0x06000232  slot 65535  RVA 0x0328D4EC
    public void set_aspectMode(AspectMode value);
    // 0x06000233  slot 65535  RVA 0x0328D568
    public float get_aspectRatio();
    // 0x06000234  slot 65535  RVA 0x0328D570
    public void set_aspectRatio(float value);
    // 0x06000235  slot 65535  RVA 0x0328D5E8
    private UnityEngine.RectTransform get_rectTransform();
    // 0x06000236  slot 65535  RVA 0x0328D688
    protected void .ctor();
    // 0x06000237  slot 5  RVA 0x0328D698
    protected virtual void OnEnable();
    // 0x06000238  slot 6  RVA 0x0328D73C
    protected virtual void Start();
    // 0x06000239  slot 7  RVA 0x0328D89C
    protected virtual void OnDisable();
    // 0x0600023A  slot 12  RVA 0x0328D928
    protected virtual void OnTransformParentChanged();
    // 0x0600023B  slot 19  RVA 0x0328D9CC
    protected virtual void Update();
    // 0x0600023C  slot 10  RVA 0x0328D9E0
    protected virtual void OnRectTransformDimensionsChange();
    // 0x0600023D  slot 65535  RVA 0x0328D9E4
    private void UpdateRect();
    // 0x0600023E  slot 65535  RVA 0x0328DD4C
    private float GetSizeDeltaToProduceSize(float size, int axis);
    // 0x0600023F  slot 65535  RVA 0x0328DC5C
    private UnityEngine.Vector2 GetParentSize();
    // 0x06000240  slot 20  RVA 0x0328DE00
    public virtual void SetLayoutHorizontal();
    // 0x06000241  slot 21  RVA 0x0328DE04
    public virtual void SetLayoutVertical();
    // 0x06000242  slot 65535  RVA 0x0328D564
    protected void SetDirty();
    // 0x06000243  slot 65535  RVA 0x0328D79C
    public bool IsComponentValidOnObject();
    // 0x06000244  slot 65535  RVA 0x0328D874
    public bool IsAspectModeValid();
    // 0x06000245  slot 65535  RVA 0x0328DE08
    private bool DoesParentExists();
    // 0x17000098
    public T aspectMode { get; set; }
    // 0x17000099
    public T aspectRatio { get; set; }
    // 0x1700009A
    public T rectTransform { get; set; }
  }
}

  // token 0x0200003A
  public sealed enum ScaleMode
  {
    // 0x04000137
    int value__;
    // 0x04000138
    ScaleMode ConstantPixelSize;
    // 0x04000139
    ScaleMode ScaleWithScreenSize;
    // 0x0400013A
    ScaleMode ConstantPhysicalSize;
  }

  // token 0x0200003B
  public sealed enum ScreenMatchMode
  {
    // 0x0400013B
    int value__;
    // 0x0400013C
    ScreenMatchMode MatchWidthOrHeight;
    // 0x0400013D
    ScreenMatchMode Expand;
    // 0x0400013E
    ScreenMatchMode Shrink;
  }

  // token 0x0200003C
  public sealed enum Unit
  {
    // 0x0400013F
    int value__;
    // 0x04000140
    Unit Centimeters;
    // 0x04000141
    Unit Millimeters;
    // 0x04000142
    Unit Inches;
    // 0x04000143
    Unit Points;
    // 0x04000144
    Unit Picas;
  }

namespace UnityEngine.UI
{
  // token 0x02000039
  public class CanvasScaler : UnityEngine.EventSystems.UIBehaviour
  {
    // 0x04000128
    ScaleMode m_UiScaleMode;
    // 0x04000129
    float m_ReferencePixelsPerUnit;
    // 0x0400012A
    float m_ScaleFactor;
    // 0x0400012B
    UnityEngine.Vector2 m_ReferenceResolution;
    // 0x0400012C
    ScreenMatchMode m_ScreenMatchMode;
    // 0x0400012D
    float m_MatchWidthOrHeight;
    // 0x0400012E
    float kLogBase;
    // 0x0400012F
    Unit m_PhysicalUnit;
    // 0x04000130
    float m_FallbackScreenDPI;
    // 0x04000131
    float m_DefaultSpriteDPI;
    // 0x04000132
    float m_DynamicPixelsPerUnit;
    // 0x04000133
    UnityEngine.Canvas m_Canvas;
    // 0x04000134
    float m_PrevScaleFactor;
    // 0x04000135
    float m_PrevReferencePixelsPerUnit;
    // 0x04000136
    bool m_PresetInfoIsWorld;
    // 0x06000246  slot 65535  RVA 0x0328FD98
    public ScaleMode get_uiScaleMode();
    // 0x06000247  slot 65535  RVA 0x0328FDA0
    public void set_uiScaleMode(ScaleMode value);
    // 0x06000248  slot 65535  RVA 0x0328FDA8
    public float get_referencePixelsPerUnit();
    // 0x06000249  slot 65535  RVA 0x0328FDB0
    public void set_referencePixelsPerUnit(float value);
    // 0x0600024A  slot 65535  RVA 0x0328FDB8
    public float get_scaleFactor();
    // 0x0600024B  slot 65535  RVA 0x0328FDC0
    public void set_scaleFactor(float value);
    // 0x0600024C  slot 65535  RVA 0x0328FDF4
    public UnityEngine.Vector2 get_referenceResolution();
    // 0x0600024D  slot 65535  RVA 0x0328FDFC
    public void set_referenceResolution(UnityEngine.Vector2 value);
    // 0x0600024E  slot 65535  RVA 0x0328FE84
    public ScreenMatchMode get_screenMatchMode();
    // 0x0600024F  slot 65535  RVA 0x0328FE8C
    public void set_screenMatchMode(ScreenMatchMode value);
    // 0x06000250  slot 65535  RVA 0x0328FE94
    public float get_matchWidthOrHeight();
    // 0x06000251  slot 65535  RVA 0x0328FE9C
    public void set_matchWidthOrHeight(float value);
    // 0x06000252  slot 65535  RVA 0x0328FEA4
    public Unit get_physicalUnit();
    // 0x06000253  slot 65535  RVA 0x0328FEAC
    public void set_physicalUnit(Unit value);
    // 0x06000254  slot 65535  RVA 0x0328FEB4
    public float get_fallbackScreenDPI();
    // 0x06000255  slot 65535  RVA 0x0328FEBC
    public void set_fallbackScreenDPI(float value);
    // 0x06000256  slot 65535  RVA 0x0328FEC4
    public float get_defaultSpriteDPI();
    // 0x06000257  slot 65535  RVA 0x0328FECC
    public void set_defaultSpriteDPI(float value);
    // 0x06000258  slot 65535  RVA 0x0328FEFC
    public float get_dynamicPixelsPerUnit();
    // 0x06000259  slot 65535  RVA 0x0328FF04
    public void set_dynamicPixelsPerUnit(float value);
    // 0x0600025A  slot 65535  RVA 0x0328FF0C
    protected void .ctor();
    // 0x0600025B  slot 5  RVA 0x0328FF48
    protected virtual void OnEnable();
    // 0x0600025C  slot 65535  RVA 0x03290008
    private void Canvas_preWillRenderCanvases();
    // 0x0600025D  slot 7  RVA 0x03290018
    protected virtual void OnDisable();
    // 0x0600025E  slot 17  RVA 0x03290154
    protected virtual void Handle();
    // 0x0600025F  slot 18  RVA 0x0329025C
    protected virtual void HandleWorldCanvas();
    // 0x06000260  slot 19  RVA 0x03290288
    protected virtual void HandleConstantPixelSize();
    // 0x06000261  slot 20  RVA 0x032902B4
    protected virtual void HandleScaleWithScreenSize();
    // 0x06000262  slot 21  RVA 0x0329048C
    protected virtual void HandleConstantPhysicalSize();
    // 0x06000263  slot 65535  RVA 0x032900BC
    protected void SetScaleFactor(float scaleFactor);
    // 0x06000264  slot 65535  RVA 0x03290108
    protected void SetReferencePixelsPerUnit(float referencePixelsPerUnit);
    // 0x1700009B
    public T uiScaleMode { get; set; }
    // 0x1700009C
    public T referencePixelsPerUnit { get; set; }
    // 0x1700009D
    public T scaleFactor { get; set; }
    // 0x1700009E
    public T referenceResolution { get; set; }
    // 0x1700009F
    public T screenMatchMode { get; set; }
    // 0x170000A0
    public T matchWidthOrHeight { get; set; }
    // 0x170000A1
    public TProcessor physicalUnit { get; set; }
    // 0x170000A2
    public FieldType fallbackScreenDPI { get; set; }
    // 0x170000A3
    public ReturnType defaultSpriteDPI { get; set; }
    // 0x170000A4
    public FieldType dynamicPixelsPerUnit { get; set; }
  }
}

  // token 0x0200003E
  public sealed enum FitMode
  {
    // 0x04000149
    int value__;
    // 0x0400014A
    FitMode Unconstrained;
    // 0x0400014B
    FitMode MinSize;
    // 0x0400014C
    FitMode PreferredSize;
  }

namespace UnityEngine.UI
{
  // token 0x0200003D
  public class ContentSizeFitter : UnityEngine.EventSystems.UIBehaviour
  {
    // 0x04000145
    FitMode m_HorizontalFit;
    // 0x04000146
    FitMode m_VerticalFit;
    // 0x04000147
    UnityEngine.RectTransform m_Rect;
    // 0x04000148
    UnityEngine.DrivenRectTransformTracker m_Tracker;
    // 0x06000265  slot 65535  RVA 0x03292A60
    public FitMode get_horizontalFit();
    // 0x06000266  slot 65535  RVA 0x03292A68
    public void set_horizontalFit(FitMode value);
    // 0x06000267  slot 65535  RVA 0x03292B74
    public FitMode get_verticalFit();
    // 0x06000268  slot 65535  RVA 0x03292B7C
    public void set_verticalFit(FitMode value);
    // 0x06000269  slot 65535  RVA 0x03292BF4
    private UnityEngine.RectTransform get_rectTransform();
    // 0x0600026A  slot 65535  RVA 0x03292C94
    protected void .ctor();
    // 0x0600026B  slot 5  RVA 0x03292C9C
    protected virtual void OnEnable();
    // 0x0600026C  slot 7  RVA 0x03292CC4
    protected virtual void OnDisable();
    // 0x0600026D  slot 10  RVA 0x03292D50
    protected virtual void OnRectTransformDimensionsChange();
    // 0x0600026E  slot 65535  RVA 0x03292D54
    private void HandleSelfFittingAlongAxis(int axis);
    // 0x0600026F  slot 19  RVA 0x03292E24
    public virtual void SetLayoutHorizontal();
    // 0x06000270  slot 20  RVA 0x03292E54
    public virtual void SetLayoutVertical();
    // 0x06000271  slot 65535  RVA 0x03292AE0
    protected void SetDirty();
    // 0x170000A5
    public T horizontalFit { get; set; }
    // 0x170000A6
    public T verticalFit { get; set; }
    // 0x170000A7
    public T rectTransform { get; set; }
  }
}

  // token 0x02000040
  public sealed enum Corner
  {
    // 0x04000153
    int value__;
    // 0x04000154
    Corner UpperLeft;
    // 0x04000155
    Corner UpperRight;
    // 0x04000156
    Corner LowerLeft;
    // 0x04000157
    Corner LowerRight;
  }

  // token 0x02000041
  public sealed enum Axis
  {
    // 0x04000158
    int value__;
    // 0x04000159
    Axis Horizontal;
    // 0x0400015A
    Axis Vertical;
  }

  // token 0x02000042
  public sealed enum Constraint
  {
    // 0x0400015B
    int value__;
    // 0x0400015C
    Constraint Flexible;
    // 0x0400015D
    Constraint FixedColumnCount;
    // 0x0400015E
    Constraint FixedRowCount;
  }

namespace UnityEngine.UI
{
  // token 0x0200003F
  public class GridLayoutGroup : UnityEngine.UI.LayoutGroup
  {
    // 0x0400014D
    Corner m_StartCorner;
    // 0x0400014E
    Axis m_StartAxis;
    // 0x0400014F
    UnityEngine.Vector2 m_CellSize;
    // 0x04000150
    UnityEngine.Vector2 m_Spacing;
    // 0x04000151
    Constraint m_Constraint;
    // 0x04000152
    int m_ConstraintCount;
    // 0x06000272  slot 65535  RVA 0x032A2FF4
    public Corner get_startCorner();
    // 0x06000273  slot 65535  RVA 0x032A2FFC
    public void set_startCorner(Corner value);
    // 0x06000274  slot 65535  RVA 0x032A305C
    public Axis get_startAxis();
    // 0x06000275  slot 65535  RVA 0x032A3064
    public void set_startAxis(Axis value);
    // 0x06000276  slot 65535  RVA 0x032A30C4
    public UnityEngine.Vector2 get_cellSize();
    // 0x06000277  slot 65535  RVA 0x032A30CC
    public void set_cellSize(UnityEngine.Vector2 value);
    // 0x06000278  slot 65535  RVA 0x032A3134
    public UnityEngine.Vector2 get_spacing();
    // 0x06000279  slot 65535  RVA 0x032A313C
    public void set_spacing(UnityEngine.Vector2 value);
    // 0x0600027A  slot 65535  RVA 0x032A31A4
    public Constraint get_constraint();
    // 0x0600027B  slot 65535  RVA 0x032A31AC
    public void set_constraint(Constraint value);
    // 0x0600027C  slot 65535  RVA 0x032A320C
    public int get_constraintCount();
    // 0x0600027D  slot 65535  RVA 0x032A3214
    public void set_constraintCount(int value);
    // 0x0600027E  slot 65535  RVA 0x032A3288
    protected void .ctor();
    // 0x0600027F  slot 28  RVA 0x032A32CC
    public virtual void CalculateLayoutInputHorizontal();
    // 0x06000280  slot 29  RVA 0x032A3424
    public virtual void CalculateLayoutInputVertical();
    // 0x06000281  slot 37  RVA 0x032A35AC
    public virtual void SetLayoutHorizontal();
    // 0x06000282  slot 38  RVA 0x032A3B50
    public virtual void SetLayoutVertical();
    // 0x06000283  slot 65535  RVA 0x032A35B4
    private void SetCellsAlongAxis(int axis);
    // 0x170000A8
    public T startCorner { get; set; }
    // 0x170000A9
    public T startAxis { get; set; }
    // 0x170000AA
    public T cellSize { get; set; }
    // 0x170000AB
    public T spacing { get; set; }
    // 0x170000AC
    public T constraint { get; set; }
    // 0x170000AD
    public T constraintCount { get; set; }
  }
}

namespace UnityEngine.UI
{
  // token 0x02000043
  public class HorizontalLayoutGroup : UnityEngine.UI.HorizontalOrVerticalLayoutGroup
  {
    // 0x06000284  slot 65535  RVA 0x032A3B58
    protected void .ctor();
    // 0x06000285  slot 28  RVA 0x032A3B78
    public virtual void CalculateLayoutInputHorizontal();
    // 0x06000286  slot 29  RVA 0x032A3E2C
    public virtual void CalculateLayoutInputVertical();
    // 0x06000287  slot 37  RVA 0x032A3E38
    public virtual void SetLayoutHorizontal();
    // 0x06000288  slot 38  RVA 0x032A4404
    public virtual void SetLayoutVertical();
  }
}

namespace UnityEngine.UI
{
  // token 0x02000044
  public interface HorizontalOrVerticalLayoutGroup : UnityEngine.UI.LayoutGroup
  {
    // 0x0400015F
    float m_Spacing;
    // 0x04000160
    bool m_ChildForceExpandWidth;
    // 0x04000161
    bool m_ChildForceExpandHeight;
    // 0x04000162
    bool m_ChildControlWidth;
    // 0x04000163
    bool m_ChildControlHeight;
    // 0x04000164
    bool m_ChildScaleWidth;
    // 0x04000165
    bool m_ChildScaleHeight;
    // 0x04000166
    bool m_ReverseArrangement;
    // 0x06000289  slot 65535  RVA 0x032A4410
    public float get_spacing();
    // 0x0600028A  slot 65535  RVA 0x032A4418
    public void set_spacing(float value);
    // 0x0600028B  slot 65535  RVA 0x032A4478
    public bool get_childForceExpandWidth();
    // 0x0600028C  slot 65535  RVA 0x032A4480
    public void set_childForceExpandWidth(bool value);
    // 0x0600028D  slot 65535  RVA 0x032A44E0
    public bool get_childForceExpandHeight();
    // 0x0600028E  slot 65535  RVA 0x032A44E8
    public void set_childForceExpandHeight(bool value);
    // 0x0600028F  slot 65535  RVA 0x032A4548
    public bool get_childControlWidth();
    // 0x06000290  slot 65535  RVA 0x032A4550
    public void set_childControlWidth(bool value);
    // 0x06000291  slot 65535  RVA 0x032A45B0
    public bool get_childControlHeight();
    // 0x06000292  slot 65535  RVA 0x032A45B8
    public void set_childControlHeight(bool value);
    // 0x06000293  slot 65535  RVA 0x032A4618
    public bool get_childScaleWidth();
    // 0x06000294  slot 65535  RVA 0x032A4620
    public void set_childScaleWidth(bool value);
    // 0x06000295  slot 65535  RVA 0x032A4680
    public bool get_childScaleHeight();
    // 0x06000296  slot 65535  RVA 0x032A4688
    public void set_childScaleHeight(bool value);
    // 0x06000297  slot 65535  RVA 0x032A46E8
    public bool get_reverseArrangement();
    // 0x06000298  slot 65535  RVA 0x032A46F0
    public void set_reverseArrangement(bool value);
    // 0x06000299  slot 65535  RVA 0x032A3BA8
    protected void CalcAlongAxis(int axis, bool isVertical);
    // 0x0600029A  slot 65535  RVA 0x032A3E44
    protected void SetChildrenAlongAxis(int axis, bool isVertical);
    // 0x0600029B  slot 65535  RVA 0x032A4750
    private void GetChildSizes(UnityEngine.RectTransform child, int axis, bool controlSize, bool childForceExpand, float min, float preferred, float flexible);
    // 0x0600029C  slot 65535  RVA 0x032A3B68
    protected void .ctor();
    // 0x170000AE
    public T spacing { get; set; }
    // 0x170000AF
    public T childForceExpandWidth { get; set; }
    // 0x170000B0
    public T childForceExpandHeight { get; set; }
    // 0x170000B1
    public T childControlWidth { get; set; }
    // 0x170000B2
    public T childControlHeight { get; set; }
    // 0x170000B3
    public T childScaleWidth { get; set; }
    // 0x170000B4
    public TProcessor childScaleHeight { get; set; }
    // 0x170000B5
    public FieldType reverseArrangement { get; set; }
  }
}

namespace UnityEngine.UI
{
  // token 0x02000045
  public interface ILayoutElement
  {
    // 0x0600029D  slot 0  no body
    public virtual void CalculateLayoutInputHorizontal();
    // 0x0600029E  slot 1  no body
    public virtual void CalculateLayoutInputVertical();
    // 0x0600029F  slot 2  no body
    public virtual float get_minWidth();
    // 0x060002A0  slot 3  no body
    public virtual float get_preferredWidth();
    // 0x060002A1  slot 4  no body
    public virtual float get_flexibleWidth();
    // 0x060002A2  slot 5  no body
    public virtual float get_minHeight();
    // 0x060002A3  slot 6  no body
    public virtual float get_preferredHeight();
    // 0x060002A4  slot 7  no body
    public virtual float get_flexibleHeight();
    // 0x060002A5  slot 8  no body
    public virtual int get_layoutPriority();
    // 0x170000B6
    public T minWidth { get; set; }
    // 0x170000B7
    public T preferredWidth { get; set; }
    // 0x170000B8
    public T flexibleWidth { get; set; }
    // 0x170000B9
    public T minHeight { get; set; }
    // 0x170000BA
    public T preferredHeight { get; set; }
    // 0x170000BB
    public T flexibleHeight { get; set; }
    // 0x170000BC
    public T layoutPriority { get; set; }
  }
}

namespace UnityEngine.UI
{
  // token 0x02000046
  public interface ILayoutController
  {
    // 0x060002A6  slot 0  no body
    public virtual void SetLayoutHorizontal();
    // 0x060002A7  slot 1  no body
    public virtual void SetLayoutVertical();
  }
}

namespace UnityEngine.UI
{
  // token 0x02000047
  public interface ILayoutGroup
  {
  }
}

namespace UnityEngine.UI
{
  // token 0x02000048
  public interface ILayoutSelfController
  {
  }
}

namespace UnityEngine.UI
{
  // token 0x02000049
  public interface ILayoutIgnorer
  {
    // 0x060002A8  slot 0  no body
    public virtual bool get_ignoreLayout();
    // 0x170000BD
    public T ignoreLayout { get; set; }
  }
}

namespace UnityEngine.UI
{
  // token 0x0200004A
  public class LayoutElement : UnityEngine.EventSystems.UIBehaviour
  {
    // 0x04000167
    bool m_IgnoreLayout;
    // 0x04000168
    float m_MinWidth;
    // 0x04000169
    float m_MinHeight;
    // 0x0400016A
    float m_PreferredWidth;
    // 0x0400016B
    float m_PreferredHeight;
    // 0x0400016C
    float m_FlexibleWidth;
    // 0x0400016D
    float m_FlexibleHeight;
    // 0x0400016E
    int m_LayoutPriority;
    // 0x060002A9  slot 27  RVA 0x047E5270
    public virtual bool get_ignoreLayout();
    // 0x060002AA  slot 28  RVA 0x047E5278
    public virtual void set_ignoreLayout(bool value);
    // 0x060002AB  slot 29  RVA 0x047E53B4
    public virtual void CalculateLayoutInputHorizontal();
    // 0x060002AC  slot 30  RVA 0x047E53B8
    public virtual void CalculateLayoutInputVertical();
    // 0x060002AD  slot 31  RVA 0x047E53BC
    public virtual float get_minWidth();
    // 0x060002AE  slot 32  RVA 0x047E53C4
    public virtual void set_minWidth(float value);
    // 0x060002AF  slot 33  RVA 0x047E543C
    public virtual float get_minHeight();
    // 0x060002B0  slot 34  RVA 0x047E5444
    public virtual void set_minHeight(float value);
    // 0x060002B1  slot 35  RVA 0x047E54BC
    public virtual float get_preferredWidth();
    // 0x060002B2  slot 36  RVA 0x047E54C4
    public virtual void set_preferredWidth(float value);
    // 0x060002B3  slot 37  RVA 0x047E553C
    public virtual float get_preferredHeight();
    // 0x060002B4  slot 38  RVA 0x047E5544
    public virtual void set_preferredHeight(float value);
    // 0x060002B5  slot 39  RVA 0x047E55BC
    public virtual float get_flexibleWidth();
    // 0x060002B6  slot 40  RVA 0x047E55C4
    public virtual void set_flexibleWidth(float value);
    // 0x060002B7  slot 41  RVA 0x047E563C
    public virtual float get_flexibleHeight();
    // 0x060002B8  slot 42  RVA 0x047E5644
    public virtual void set_flexibleHeight(float value);
    // 0x060002B9  slot 43  RVA 0x047E56BC
    public virtual int get_layoutPriority();
    // 0x060002BA  slot 44  RVA 0x047E56C4
    public virtual void set_layoutPriority(int value);
    // 0x060002BB  slot 65535  RVA 0x047E573C
    protected void .ctor();
    // 0x060002BC  slot 5  RVA 0x047E5760
    protected virtual void OnEnable();
    // 0x060002BD  slot 12  RVA 0x047E5788
    protected virtual void OnTransformParentChanged();
    // 0x060002BE  slot 7  RVA 0x047E578C
    protected virtual void OnDisable();
    // 0x060002BF  slot 13  RVA 0x047E57B4
    protected virtual void OnDidApplyAnimationProperties();
    // 0x060002C0  slot 11  RVA 0x047E57B8
    protected virtual void OnBeforeTransformParentChanged();
    // 0x060002C1  slot 65535  RVA 0x047E52F0
    protected void SetDirty();
    // 0x170000BE
    public T ignoreLayout { get; set; }
    // 0x170000BF
    public T minWidth { get; set; }
    // 0x170000C0
    public T minHeight { get; set; }
    // 0x170000C1
    public T preferredWidth { get; set; }
    // 0x170000C2
    public T preferredHeight { get; set; }
    // 0x170000C3
    public TProcessor flexibleWidth { get; set; }
    // 0x170000C4
    public FieldType flexibleHeight { get; set; }
    // 0x170000C5
    public ReturnType layoutPriority { get; set; }
  }
}

  // token 0x0200004C
  private sealed class <DelayedSetDirty>d__56
  {
    // 0x04000177
    int <>1__state;
    // 0x04000178
    object <>2__current;
    // 0x04000179
    UnityEngine.RectTransform rectTransform;
    // 0x060002E7  slot 65535  RVA 0x04815E74
    public void .ctor(int <>1__state);
    // 0x060002E8  slot 5  RVA 0x04815EA0
    private virtual sealed void System.IDisposable.Dispose();
    // 0x060002E9  slot 6  RVA 0x04815EA4
    private virtual sealed bool MoveNext();
    // 0x060002EA  slot 4  RVA 0x04815F3C
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x060002EB  slot 8  RVA 0x04815F44
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060002EC  slot 7  RVA 0x04815F84
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x170000D2
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x170000D3
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace UnityEngine.UI
{
  // token 0x0200004B
  public interface LayoutGroup : UnityEngine.EventSystems.UIBehaviour
  {
    // 0x0400016F
    UnityEngine.RectOffset m_Padding;
    // 0x04000170
    UnityEngine.TextAnchor m_ChildAlignment;
    // 0x04000171
    UnityEngine.RectTransform m_Rect;
    // 0x04000172
    UnityEngine.DrivenRectTransformTracker m_Tracker;
    // 0x04000173
    UnityEngine.Vector2 m_TotalMinSize;
    // 0x04000174
    UnityEngine.Vector2 m_TotalPreferredSize;
    // 0x04000175
    UnityEngine.Vector2 m_TotalFlexibleSize;
    // 0x04000176
    System.Collections.Generic.List<UnityEngine.RectTransform> m_RectChildren;
    // 0x060002C2  slot 65535  RVA 0x047E5C10
    public UnityEngine.RectOffset get_padding();
    // 0x060002C3  slot 65535  RVA 0x047E5C18
    public void set_padding(UnityEngine.RectOffset value);
    // 0x060002C4  slot 65535  RVA 0x047E5C78
    public UnityEngine.TextAnchor get_childAlignment();
    // 0x060002C5  slot 65535  RVA 0x047E5C80
    public void set_childAlignment(UnityEngine.TextAnchor value);
    // 0x060002C6  slot 65535  RVA 0x047E5CE0
    protected UnityEngine.RectTransform get_rectTransform();
    // 0x060002C7  slot 65535  RVA 0x047E5D80
    protected System.Collections.Generic.List<UnityEngine.RectTransform> get_rectChildren();
    // 0x060002C8  slot 28  RVA 0x047E5D88
    public virtual void CalculateLayoutInputHorizontal();
    // 0x060002C9  slot 29  no body
    public virtual void CalculateLayoutInputVertical();
    // 0x060002CA  slot 30  RVA 0x047E6118
    public virtual float get_minWidth();
    // 0x060002CB  slot 31  RVA 0x047E6134
    public virtual float get_preferredWidth();
    // 0x060002CC  slot 32  RVA 0x047E6150
    public virtual float get_flexibleWidth();
    // 0x060002CD  slot 33  RVA 0x047E616C
    public virtual float get_minHeight();
    // 0x060002CE  slot 34  RVA 0x047E617C
    public virtual float get_preferredHeight();
    // 0x060002CF  slot 35  RVA 0x047E618C
    public virtual float get_flexibleHeight();
    // 0x060002D0  slot 36  RVA 0x047E619C
    public virtual int get_layoutPriority();
    // 0x060002D1  slot 37  no body
    public virtual void SetLayoutHorizontal();
    // 0x060002D2  slot 38  no body
    public virtual void SetLayoutVertical();
    // 0x060002D3  slot 65535  RVA 0x047E61A4
    protected void .ctor();
    // 0x060002D4  slot 5  RVA 0x047E6298
    protected virtual void OnEnable();
    // 0x060002D5  slot 7  RVA 0x047E63B8
    protected virtual void OnDisable();
    // 0x060002D6  slot 13  RVA 0x047E6440
    protected virtual void OnDidApplyAnimationProperties();
    // 0x060002D7  slot 65535  RVA 0x047E6128
    protected float GetTotalMinSize(int axis);
    // 0x060002D8  slot 65535  RVA 0x047E6144
    protected float GetTotalPreferredSize(int axis);
    // 0x060002D9  slot 65535  RVA 0x047E6160
    protected float GetTotalFlexibleSize(int axis);
    // 0x060002DA  slot 65535  RVA 0x047E6444
    protected float GetStartOffset(int axis, float requiredSpaceWithoutPadding);
    // 0x060002DB  slot 65535  RVA 0x047E6568
    protected float GetAlignmentOnAxis(int axis);
    // 0x060002DC  slot 65535  RVA 0x047E65B4
    protected void SetLayoutInputForAxis(float totalMin, float totalPreferred, float totalFlexible, int axis);
    // 0x060002DD  slot 65535  RVA 0x047E6614
    protected void SetChildAlongAxis(UnityEngine.RectTransform rect, int axis, float pos);
    // 0x060002DE  slot 65535  RVA 0x047E66C8
    protected void SetChildAlongAxisWithScale(UnityEngine.RectTransform rect, int axis, float pos, float scaleFactor);
    // 0x060002DF  slot 65535  RVA 0x047E6864
    protected void SetChildAlongAxis(UnityEngine.RectTransform rect, int axis, float pos, float size);
    // 0x060002E0  slot 65535  RVA 0x047E6920
    protected void SetChildAlongAxisWithScale(UnityEngine.RectTransform rect, int axis, float pos, float size, float scaleFactor);
    // 0x060002E1  slot 65535  RVA 0x047E6AD0
    private bool get_isRootLayoutGroup();
    // 0x060002E2  slot 10  RVA 0x047E6C30
    protected virtual void OnRectTransformDimensionsChange();
    // 0x060002E3  slot 39  RVA 0x047E6C70
    protected virtual void OnTransformChildrenChanged();
    // 0x060002E4  slot 65535  no body
    protected void SetProperty(T currentValue, T newValue);
    // 0x060002E5  slot 65535  RVA 0x047E62C0
    protected void SetDirty();
    // 0x060002E6  slot 65535  RVA 0x047E6C74
    private System.Collections.IEnumerator DelayedSetDirty(UnityEngine.RectTransform rectTransform);
    // 0x170000C6
    public T padding { get; set; }
    // 0x170000C7
    public T childAlignment { get; set; }
    // 0x170000C8
    public T rectTransform { get; set; }
    // 0x170000C9
    public T rectChildren { get; set; }
    // 0x170000CA
    public T minWidth { get; set; }
    // 0x170000CB
    public T preferredWidth { get; set; }
    // 0x170000CC
    public T flexibleWidth { get; set; }
    // 0x170000CD
    public T minHeight { get; set; }
    // 0x170000CE
    public TProcessor preferredHeight { get; set; }
    // 0x170000CF
    public ArrayType flexibleHeight { get; set; }
    // 0x170000D0
    public FieldType layoutPriority { get; set; }
    // 0x170000D1
    public FieldType isRootLayoutGroup { get; set; }
  }
}

  // token 0x0200004E
  private sealed class <>c
  {
    // 0x0400017D
    <>c <>9;
    // 0x0400017E
    System.Predicate<UnityEngine.Component> <>9__10_0;
    // 0x0400017F
    UnityEngine.Events.UnityAction<UnityEngine.Component> <>9__12_0;
    // 0x04000180
    UnityEngine.Events.UnityAction<UnityEngine.Component> <>9__12_1;
    // 0x04000181
    UnityEngine.Events.UnityAction<UnityEngine.Component> <>9__12_2;
    // 0x04000182
    UnityEngine.Events.UnityAction<UnityEngine.Component> <>9__12_3;
    // 0x06000301  slot 65535  RVA 0x04815F8C
    private static void .cctor();
    // 0x06000302  slot 65535  RVA 0x04815FEC
    public void .ctor();
    // 0x06000303  slot 65535  RVA 0x04815FF4
    internal void <.cctor>b__5_0(UnityEngine.UI.LayoutRebuilder x);
    // 0x06000304  slot 65535  RVA 0x04816010
    internal bool <StripDisabledBehavioursFromList>b__10_0(UnityEngine.Component e);
    // 0x06000305  slot 65535  RVA 0x048160A0
    internal void <Rebuild>b__12_0(UnityEngine.Component e);
    // 0x06000306  slot 65535  RVA 0x04816168
    internal void <Rebuild>b__12_1(UnityEngine.Component e);
    // 0x06000307  slot 65535  RVA 0x04816230
    internal void <Rebuild>b__12_2(UnityEngine.Component e);
    // 0x06000308  slot 65535  RVA 0x048162FC
    internal void <Rebuild>b__12_3(UnityEngine.Component e);
  }

namespace UnityEngine.UI
{
  // token 0x0200004D
  public class LayoutRebuilder
  {
    // 0x0400017A
    UnityEngine.RectTransform m_ToRebuild;
    // 0x0400017B
    int m_CachedHashFromTransform;
    // 0x0400017C
    UnityEngine.UI.ObjectPool<UnityEngine.UI.LayoutRebuilder> s_Rebuilders;
    // 0x060002ED  slot 65535  RVA 0x047E6CE0
    private void Initialize(UnityEngine.RectTransform controller);
    // 0x060002EE  slot 65535  RVA 0x047E6D20
    private void Clear();
    // 0x060002EF  slot 65535  RVA 0x047E6D2C
    private static void .cctor();
    // 0x060002F0  slot 65535  RVA 0x047E6E4C
    private static void ReapplyDrivenProperties(UnityEngine.RectTransform driven);
    // 0x060002F1  slot 5  RVA 0x047E6EAC
    public virtual sealed UnityEngine.Transform get_transform();
    // 0x060002F2  slot 8  RVA 0x047E6EB4
    public virtual sealed bool IsDestroyed();
    // 0x060002F3  slot 65535  RVA 0x047E6F20
    private static void StripDisabledBehavioursFromList(System.Collections.Generic.List<UnityEngine.Component> components);
    // 0x060002F4  slot 65535  RVA 0x047E7040
    public static void ForceRebuildLayoutImmediate(UnityEngine.RectTransform layoutRoot);
    // 0x060002F5  slot 4  RVA 0x047E7130
    public virtual sealed void Rebuild(UnityEngine.UI.CanvasUpdate executing);
    // 0x060002F6  slot 65535  RVA 0x047E77A4
    private void PerformLayoutControl(UnityEngine.RectTransform rect, UnityEngine.Events.UnityAction<UnityEngine.Component> action);
    // 0x060002F7  slot 65535  RVA 0x047E7458
    private void PerformLayoutCalculation(UnityEngine.RectTransform rect, UnityEngine.Events.UnityAction<UnityEngine.Component> action);
    // 0x060002F8  slot 65535  RVA 0x047E57BC
    public static void MarkLayoutForRebuild(UnityEngine.RectTransform rect);
    // 0x060002F9  slot 65535  RVA 0x047E7C04
    private static bool ValidController(UnityEngine.RectTransform layoutRoot, System.Collections.Generic.List<UnityEngine.Component> comps);
    // 0x060002FA  slot 65535  RVA 0x047E7E18
    private static void MarkLayoutRootForRebuild(UnityEngine.RectTransform controller);
    // 0x060002FB  slot 6  RVA 0x047E7FA0
    public virtual sealed void LayoutComplete();
    // 0x060002FC  slot 7  RVA 0x047E802C
    public virtual sealed void GraphicUpdateComplete();
    // 0x060002FD  slot 2  RVA 0x047E8030
    public virtual int GetHashCode();
    // 0x060002FE  slot 0  RVA 0x047E8038
    public virtual bool Equals(object obj);
    // 0x060002FF  slot 3  RVA 0x047E808C
    public virtual string ToString();
    // 0x06000300  slot 65535  RVA 0x047E80FC
    public void .ctor();
    // 0x170000D4
    public T transform { get; set; }
  }
}

  // token 0x02000050
  private sealed class <>c
  {
    // 0x04000183
    <>c <>9;
    // 0x04000184
    System.Func<UnityEngine.UI.ILayoutElement, float> <>9__3_0;
    // 0x04000185
    System.Func<UnityEngine.UI.ILayoutElement, float> <>9__4_0;
    // 0x04000186
    System.Func<UnityEngine.UI.ILayoutElement, float> <>9__4_1;
    // 0x04000187
    System.Func<UnityEngine.UI.ILayoutElement, float> <>9__5_0;
    // 0x04000188
    System.Func<UnityEngine.UI.ILayoutElement, float> <>9__6_0;
    // 0x04000189
    System.Func<UnityEngine.UI.ILayoutElement, float> <>9__7_0;
    // 0x0400018A
    System.Func<UnityEngine.UI.ILayoutElement, float> <>9__7_1;
    // 0x0400018B
    System.Func<UnityEngine.UI.ILayoutElement, float> <>9__8_0;
    // 0x06000314  slot 65535  RVA 0x048163C8
    private static void .cctor();
    // 0x06000315  slot 65535  RVA 0x04816428
    public void .ctor();
    // 0x06000316  slot 65535  RVA 0x04816430
    internal float <GetMinWidth>b__3_0(UnityEngine.UI.ILayoutElement e);
    // 0x06000317  slot 65535  RVA 0x048164DC
    internal float <GetPreferredWidth>b__4_0(UnityEngine.UI.ILayoutElement e);
    // 0x06000318  slot 65535  RVA 0x04816588
    internal float <GetPreferredWidth>b__4_1(UnityEngine.UI.ILayoutElement e);
    // 0x06000319  slot 65535  RVA 0x04816634
    internal float <GetFlexibleWidth>b__5_0(UnityEngine.UI.ILayoutElement e);
    // 0x0600031A  slot 65535  RVA 0x048166E0
    internal float <GetMinHeight>b__6_0(UnityEngine.UI.ILayoutElement e);
    // 0x0600031B  slot 65535  RVA 0x0481678C
    internal float <GetPreferredHeight>b__7_0(UnityEngine.UI.ILayoutElement e);
    // 0x0600031C  slot 65535  RVA 0x04816838
    internal float <GetPreferredHeight>b__7_1(UnityEngine.UI.ILayoutElement e);
    // 0x0600031D  slot 65535  RVA 0x048168E4
    internal float <GetFlexibleHeight>b__8_0(UnityEngine.UI.ILayoutElement e);
  }

namespace UnityEngine.UI
{
  // token 0x0200004F
  public sealed interface LayoutUtility
  {
    // 0x06000309  slot 65535  RVA 0x03F18E84
    public static float GetMinSize(UnityEngine.RectTransform rect, int axis);
    // 0x0600030A  slot 65535  RVA 0x03F190C0
    public static float GetPreferredSize(UnityEngine.RectTransform rect, int axis);
    // 0x0600030B  slot 65535  RVA 0x03F19474
    public static float GetFlexibleSize(UnityEngine.RectTransform rect, int axis);
    // 0x0600030C  slot 65535  RVA 0x03F18FA8
    public static float GetMinWidth(UnityEngine.RectTransform rect);
    // 0x0600030D  slot 65535  RVA 0x03F192A0
    public static float GetPreferredWidth(UnityEngine.RectTransform rect);
    // 0x0600030E  slot 65535  RVA 0x03F19598
    public static float GetFlexibleWidth(UnityEngine.RectTransform rect);
    // 0x0600030F  slot 65535  RVA 0x03F18E90
    public static float GetMinHeight(UnityEngine.RectTransform rect);
    // 0x06000310  slot 65535  RVA 0x03F190CC
    public static float GetPreferredHeight(UnityEngine.RectTransform rect);
    // 0x06000311  slot 65535  RVA 0x03F19480
    public static float GetFlexibleHeight(UnityEngine.RectTransform rect);
    // 0x06000312  slot 65535  RVA 0x03F196B0
    public static float GetLayoutProperty(UnityEngine.RectTransform rect, System.Func<UnityEngine.UI.ILayoutElement, float> property, float defaultValue);
    // 0x06000313  slot 65535  RVA 0x03F196D4
    public static float GetLayoutProperty(UnityEngine.RectTransform rect, System.Func<UnityEngine.UI.ILayoutElement, float> property, float defaultValue, UnityEngine.UI.ILayoutElement source);
  }
}

namespace UnityEngine.UI
{
  // token 0x02000051
  public class VerticalLayoutGroup : UnityEngine.UI.HorizontalOrVerticalLayoutGroup
  {
    // 0x0600031E  slot 65535  RVA 0x04814A54
    protected void .ctor();
    // 0x0600031F  slot 28  RVA 0x04814A5C
    public virtual void CalculateLayoutInputHorizontal();
    // 0x06000320  slot 29  RVA 0x04814A90
    public virtual void CalculateLayoutInputVertical();
    // 0x06000321  slot 37  RVA 0x04814AA0
    public virtual void SetLayoutHorizontal();
    // 0x06000322  slot 38  RVA 0x04814AB0
    public virtual void SetLayoutVertical();
  }
}

namespace UnityEngine.UI
{
  // token 0x02000052
  public class Mask : UnityEngine.EventSystems.UIBehaviour
  {
    // 0x0400018C
    UnityEngine.RectTransform m_RectTransform;
    // 0x0400018D
    bool m_ShowMaskGraphic;
    // 0x0400018E
    UnityEngine.UI.Graphic m_Graphic;
    // 0x0400018F
    UnityEngine.Material m_MaskMaterial;
    // 0x04000190
    UnityEngine.Material m_UnmaskMaterial;
    // 0x06000323  slot 65535  RVA 0x03F19A40
    public UnityEngine.RectTransform get_rectTransform();
    // 0x06000324  slot 65535  RVA 0x03F19A9C
    public bool get_showMaskGraphic();
    // 0x06000325  slot 65535  RVA 0x03F19AA4
    public void set_showMaskGraphic(bool value);
    // 0x06000326  slot 65535  RVA 0x03F19B78
    public UnityEngine.UI.Graphic get_graphic();
    // 0x06000327  slot 65535  RVA 0x03F19BD4
    protected void .ctor();
    // 0x06000328  slot 19  RVA 0x03F19BE4
    public virtual bool MaskEnabled();
    // 0x06000329  slot 20  RVA 0x03F19C80
    public virtual void OnSiblingGraphicEnabledDisabled();
    // 0x0600032A  slot 5  RVA 0x03F19C84
    protected virtual void OnEnable();
    // 0x0600032B  slot 7  RVA 0x03F1A0AC
    protected virtual void OnDisable();
    // 0x0600032C  slot 21  RVA 0x03F1A284
    public virtual bool IsRaycastLocationValid(UnityEngine.Vector2 sp, UnityEngine.Camera eventCamera);
    // 0x0600032D  slot 22  RVA 0x03F1A348
    public virtual UnityEngine.Material GetModifiedMaterial(UnityEngine.Material baseMaterial);
    // 0x170000D5
    public T rectTransform { get; set; }
    // 0x170000D6
    public T showMaskGraphic { get; set; }
    // 0x170000D7
    public T graphic { get; set; }
  }
}

namespace UnityEngine.UI
{
  // token 0x02000053
  public class MaskUtilities
  {
    // 0x0600032E  slot 65535  RVA 0x03F1AA98
    public static void Notify2DMaskStateChanged(UnityEngine.Component mask);
    // 0x0600032F  slot 65535  RVA 0x03F19E0C
    public static void NotifyStencilStateChanged(UnityEngine.Component mask);
    // 0x06000330  slot 65535  RVA 0x03F1A604
    public static UnityEngine.Transform FindRootSortOverrideCanvas(UnityEngine.Transform start);
    // 0x06000331  slot 65535  RVA 0x03F1A7C4
    public static int GetStencilDepth(UnityEngine.Transform transform, UnityEngine.Transform stopAfter);
    // 0x06000332  slot 65535  RVA 0x03F1AD3C
    public static bool IsDescendantOrSelf(UnityEngine.Transform father, UnityEngine.Transform child);
    // 0x06000333  slot 65535  RVA 0x03F1AEB8
    public static UnityEngine.UI.RectMask2D GetRectMaskForClippable(UnityEngine.UI.IClippable clippable);
    // 0x06000334  slot 65535  RVA 0x03F1B334
    public static void GetRectMasksForClip(UnityEngine.UI.RectMask2D clipper, System.Collections.Generic.List<UnityEngine.UI.RectMask2D> masks);
    // 0x06000335  slot 65535  RVA 0x03F1B6C0
    public void .ctor();
  }
}

  // token 0x02000055
  public class CullStateChangedEvent : UnityEngine.Events.UnityEvent<bool>
  {
    // 0x0600034C  slot 65535  RVA 0x04816990
    public void .ctor();
  }

namespace UnityEngine.UI
{
  // token 0x02000054
  public interface MaskableGraphic : UnityEngine.UI.Graphic
  {
    // 0x04000191
    bool m_ShouldRecalculateStencil;
    // 0x04000192
    UnityEngine.Material m_MaskMaterial;
    // 0x04000193
    UnityEngine.UI.RectMask2D m_ParentMask;
    // 0x04000194
    bool m_Maskable;
    // 0x04000195
    bool m_IsMaskingGraphic;
    // 0x04000196
    bool m_IncludeForMasking;
    // 0x04000197
    CullStateChangedEvent m_OnCullStateChanged;
    // 0x04000198
    bool m_ShouldRecalculate;
    // 0x04000199
    int m_StencilValue;
    // 0x0400019A
    UnityEngine.Vector3[] m_Corners;
    // 0x06000336  slot 65535  RVA 0x03F1B6C8
    public CullStateChangedEvent get_onCullStateChanged();
    // 0x06000337  slot 65535  RVA 0x03F1B6D0
    public void set_onCullStateChanged(CullStateChangedEvent value);
    // 0x06000338  slot 65535  RVA 0x03F1B6D8
    public bool get_maskable();
    // 0x06000339  slot 65535  RVA 0x03F1B6E0
    public void set_maskable(bool value);
    // 0x0600033A  slot 65535  RVA 0x03F1B718
    public bool get_isMaskingGraphic();
    // 0x0600033B  slot 65535  RVA 0x03F19DEC
    public void set_isMaskingGraphic(bool value);
    // 0x0600033C  slot 58  RVA 0x03F1B720
    public virtual UnityEngine.Material GetModifiedMaterial(UnityEngine.Material baseMaterial);
    // 0x0600033D  slot 59  RVA 0x03F1B834
    public virtual void Cull(UnityEngine.Rect clipRect, bool validRect);
    // 0x0600033E  slot 65535  RVA 0x03F1BB2C
    private void UpdateCull(bool cull);
    // 0x0600033F  slot 60  RVA 0x03F1BC18
    public virtual void SetClipRect(UnityEngine.Rect clipRect, bool validRect);
    // 0x06000340  slot 61  RVA 0x03F1BC94
    public virtual void SetClipSoftness(UnityEngine.Vector2 clipSoftness);
    // 0x06000341  slot 5  RVA 0x03F1BCD0
    protected virtual void OnEnable();
    // 0x06000342  slot 7  RVA 0x03F1BE98
    protected virtual void OnDisable();
    // 0x06000343  slot 12  RVA 0x03F1BF50
    protected virtual void OnTransformParentChanged();
    // 0x06000344  slot 62  RVA 0x03F1BFB0
    public virtual void ParentMaskStateChanged();
    // 0x06000345  slot 15  RVA 0x03F1BFB4
    protected virtual void OnCanvasHierarchyChanged();
    // 0x06000346  slot 65535  RVA 0x03F1B894
    private UnityEngine.Rect get_rootCanvasRect();
    // 0x06000347  slot 65535  RVA 0x03F1BD30
    private void UpdateClipParent();
    // 0x06000348  slot 63  RVA 0x03F1C2F0
    public virtual void RecalculateClipping();
    // 0x06000349  slot 64  RVA 0x03F1C2F4
    public virtual void RecalculateMasking();
    // 0x0600034A  slot 65535  RVA 0x03F1C37C
    protected void .ctor();
    // 0x0600034B  slot 50  RVA 0x03F1C448
    private virtual sealed UnityEngine.GameObject UnityEngine.UI.IClippable.get_gameObject();
    // 0x170000D8
    public T onCullStateChanged { get; set; }
    // 0x170000D9
    public T maskable { get; set; }
    // 0x170000DA
    public T isMaskingGraphic { get; set; }
    // 0x170000DB
    public ReturnType rootCanvasRect { get; set; }
  }
}

namespace UnityEngine.UI
{
  // token 0x02000056
  public interface IMaterialModifier
  {
    // 0x0600034D  slot 0  no body
    public virtual UnityEngine.Material GetModifiedMaterial(UnityEngine.Material baseMaterial);
  }
}

namespace UnityEngine.UI
{
  // token 0x02000057
  internal sealed interface Misc
  {
    // 0x0600034E  slot 65535  RVA 0x03F1C450
    public static void Destroy(UnityEngine.Object obj);
    // 0x0600034F  slot 65535  RVA 0x03F1C56C
    public static void DestroyImmediate(UnityEngine.Object obj);
  }
}

namespace UnityEngine.UI
{
  // token 0x02000058
  internal sealed interface MultipleDisplayUtilities
  {
    // 0x06000350  slot 65535  RVA 0x03F1C640
    public static bool GetRelativeMousePositionForDrag(UnityEngine.EventSystems.PointerEventData eventData, UnityEngine.Vector2 position);
    // 0x06000351  slot 65535  RVA 0x03F1C710
    public static UnityEngine.Vector2 GetMousePositionRelativeToMainDisplayResolution();
  }
}

  // token 0x0200005A
  public sealed enum Mode
  {
    // 0x040001A1
    int value__;
    // 0x040001A2
    Mode None;
    // 0x040001A3
    Mode Horizontal;
    // 0x040001A4
    Mode Vertical;
    // 0x040001A5
    Mode Automatic;
    // 0x040001A6
    Mode Explicit;
  }

namespace UnityEngine.UI
{
  // token 0x02000059
  public sealed struct Navigation
  {
    // 0x0400019B
    Mode m_Mode;
    // 0x0400019C
    bool m_WrapAround;
    // 0x0400019D
    UnityEngine.UI.Selectable m_SelectOnUp;
    // 0x0400019E
    UnityEngine.UI.Selectable m_SelectOnDown;
    // 0x0400019F
    UnityEngine.UI.Selectable m_SelectOnLeft;
    // 0x040001A0
    UnityEngine.UI.Selectable m_SelectOnRight;
    // 0x06000352  slot 65535  RVA 0x03F1C8A4
    public Mode get_mode();
    // 0x06000353  slot 65535  RVA 0x03F1C8AC
    public void set_mode(Mode value);
    // 0x06000354  slot 65535  RVA 0x03F1C8B4
    public bool get_wrapAround();
    // 0x06000355  slot 65535  RVA 0x03F1C8BC
    public void set_wrapAround(bool value);
    // 0x06000356  slot 65535  RVA 0x03F1C8C8
    public UnityEngine.UI.Selectable get_selectOnUp();
    // 0x06000357  slot 65535  RVA 0x03F1C8D0
    public void set_selectOnUp(UnityEngine.UI.Selectable value);
    // 0x06000358  slot 65535  RVA 0x03F1C8D8
    public UnityEngine.UI.Selectable get_selectOnDown();
    // 0x06000359  slot 65535  RVA 0x03F1C8E0
    public void set_selectOnDown(UnityEngine.UI.Selectable value);
    // 0x0600035A  slot 65535  RVA 0x03F1C8E8
    public UnityEngine.UI.Selectable get_selectOnLeft();
    // 0x0600035B  slot 65535  RVA 0x03F1C8F0
    public void set_selectOnLeft(UnityEngine.UI.Selectable value);
    // 0x0600035C  slot 65535  RVA 0x03F1C8F8
    public UnityEngine.UI.Selectable get_selectOnRight();
    // 0x0600035D  slot 65535  RVA 0x03F1C900
    public void set_selectOnRight(UnityEngine.UI.Selectable value);
    // 0x0600035E  slot 65535  RVA 0x03F1C908
    public static UnityEngine.UI.Navigation get_defaultNavigation();
    // 0x0600035F  slot 4  RVA 0x03F1C930
    public virtual sealed bool Equals(UnityEngine.UI.Navigation other);
    // 0x170000DC
    public T mode { get; set; }
    // 0x170000DD
    public T wrapAround { get; set; }
    // 0x170000DE
    public T selectOnUp { get; set; }
    // 0x170000DF
    public T selectOnDown { get; set; }
    // 0x170000E0
    public T selectOnLeft { get; set; }
    // 0x170000E1
    public T selectOnRight { get; set; }
    // 0x170000E2
    public TProcessor defaultNavigation { get; set; }
  }
}

namespace UnityEngine.UI
{
  // token 0x0200005B
  public class RawImage : UnityEngine.UI.MaskableGraphic
  {
    // 0x040001A7
    UnityEngine.Texture m_Texture;
    // 0x040001A8
    UnityEngine.Rect m_UVRect;
    // 0x06000360  slot 65535  RVA 0x03F201D8
    protected void .ctor();
    // 0x06000361  slot 35  RVA 0x03F20230
    public virtual UnityEngine.Texture get_mainTexture();
    // 0x06000362  slot 65535  RVA 0x03F203B8
    public UnityEngine.Texture get_texture();
    // 0x06000363  slot 65535  RVA 0x03F203C0
    public void set_texture(UnityEngine.Texture value);
    // 0x06000364  slot 65535  RVA 0x03F20478
    public UnityEngine.Rect get_uvRect();
    // 0x06000365  slot 65535  RVA 0x03F20484
    public void set_uvRect(UnityEngine.Rect value);
    // 0x06000366  slot 45  RVA 0x03F20514
    public virtual void SetNativeSize();
    // 0x06000367  slot 44  RVA 0x03F2068C
    protected virtual void OnPopulateMesh(UnityEngine.UI.VertexHelper vh);
    // 0x06000368  slot 13  RVA 0x03F20AD4
    protected virtual void OnDidApplyAnimationProperties();
    // 0x170000E3
    public T mainTexture { get; set; }
    // 0x170000E4
    public T texture { get; set; }
    // 0x170000E5
    public T uvRect { get; set; }
  }
}

namespace UnityEngine.UI
{
  // token 0x0200005C
  public class RectMask2D : UnityEngine.EventSystems.UIBehaviour
  {
    // 0x040001A9
    UnityEngine.UI.RectangularVertexClipper m_VertexClipper;
    // 0x040001AA
    UnityEngine.RectTransform m_RectTransform;
    // 0x040001AB
    System.Collections.Generic.HashSet<UnityEngine.UI.MaskableGraphic> m_MaskableTargets;
    // 0x040001AC
    System.Collections.Generic.HashSet<UnityEngine.UI.IClippable> m_ClipTargets;
    // 0x040001AD
    bool m_ShouldRecalculateClipRects;
    // 0x040001AE
    System.Collections.Generic.List<UnityEngine.UI.RectMask2D> m_Clippers;
    // 0x040001AF
    UnityEngine.Rect m_LastClipRectCanvasSpace;
    // 0x040001B0
    bool m_ForceClip;
    // 0x040001B1
    UnityEngine.Vector4 m_Padding;
    // 0x040001B2
    UnityEngine.Vector2Int m_Softness;
    // 0x040001B3
    UnityEngine.Canvas m_Canvas;
    // 0x040001B4
    UnityEngine.Vector3[] m_Corners;
    // 0x06000369  slot 65535  RVA 0x03F20EE0
    public UnityEngine.Vector4 get_padding();
    // 0x0600036A  slot 65535  RVA 0x03F20EEC
    public void set_padding(UnityEngine.Vector4 value);
    // 0x0600036B  slot 65535  RVA 0x03F20EF8
    public UnityEngine.Vector2Int get_softness();
    // 0x0600036C  slot 65535  RVA 0x03F20F00
    public void set_softness(UnityEngine.Vector2Int value);
    // 0x0600036D  slot 65535  RVA 0x03F20F48
    private UnityEngine.Canvas get_Canvas();
    // 0x0600036E  slot 65535  RVA 0x03F210C4
    public UnityEngine.Rect get_canvasRect();
    // 0x0600036F  slot 65535  RVA 0x03F21110
    public UnityEngine.RectTransform get_rectTransform();
    // 0x06000370  slot 65535  RVA 0x03F212FC
    protected void .ctor();
    // 0x06000371  slot 5  RVA 0x03F214AC
    protected virtual void OnEnable();
    // 0x06000372  slot 7  RVA 0x03F214E8
    protected virtual void OnDisable();
    // 0x06000373  slot 19  RVA 0x03F215A4
    public virtual bool IsRaycastLocationValid(UnityEngine.Vector2 sp, UnityEngine.Camera eventCamera);
    // 0x06000374  slot 65535  RVA 0x03F21698
    private UnityEngine.Rect get_rootCanvasRect();
    // 0x06000375  slot 20  RVA 0x03F217CC
    public virtual void PerformClipping();
    // 0x06000376  slot 21  RVA 0x03F21FDC
    public virtual void UpdateClipSoftness();
    // 0x06000377  slot 65535  RVA 0x03F1C1C8
    public void AddClippable(UnityEngine.UI.IClippable clippable);
    // 0x06000378  slot 65535  RVA 0x03F1C014
    public void RemoveClippable(UnityEngine.UI.IClippable clippable);
    // 0x06000379  slot 12  RVA 0x03F222EC
    protected virtual void OnTransformParentChanged();
    // 0x0600037A  slot 15  RVA 0x03F22318
    protected virtual void OnCanvasHierarchyChanged();
    // 0x170000E6
    public T padding { get; set; }
    // 0x170000E7
    public T softness { get; set; }
    // 0x170000E8
    public T Canvas { get; set; }
    // 0x170000E9
    public T canvasRect { get; set; }
    // 0x170000EA
    public T rectTransform { get; set; }
    // 0x170000EB
    public T rootCanvasRect { get; set; }
  }
}

  // token 0x0200005E
  public sealed enum MovementType
  {
    // 0x040001DA
    int value__;
    // 0x040001DB
    MovementType Unrestricted;
    // 0x040001DC
    MovementType Elastic;
    // 0x040001DD
    MovementType Clamped;
  }

  // token 0x0200005F
  public sealed enum ScrollbarVisibility
  {
    // 0x040001DE
    int value__;
    // 0x040001DF
    ScrollbarVisibility Permanent;
    // 0x040001E0
    ScrollbarVisibility AutoHide;
    // 0x040001E1
    ScrollbarVisibility AutoHideAndExpandViewport;
  }

  // token 0x02000060
  public class ScrollRectEvent : UnityEngine.Events.UnityEvent<UnityEngine.Vector2>
  {
    // 0x060003D6  slot 65535  RVA 0x04818990
    public void .ctor();
  }

namespace UnityEngine.UI
{
  // token 0x0200005D
  public class ScrollRect : UnityEngine.EventSystems.UIBehaviour
  {
    // 0x040001B5
    UnityEngine.RectTransform m_Content;
    // 0x040001B6
    bool m_Horizontal;
    // 0x040001B7
    bool m_Vertical;
    // 0x040001B8
    MovementType m_MovementType;
    // 0x040001B9
    float m_Elasticity;
    // 0x040001BA
    bool m_Inertia;
    // 0x040001BB
    float m_DecelerationRate;
    // 0x040001BC
    float m_ScrollSensitivity;
    // 0x040001BD
    UnityEngine.RectTransform m_Viewport;
    // 0x040001BE
    UnityEngine.UI.Scrollbar m_HorizontalScrollbar;
    // 0x040001BF
    UnityEngine.UI.Scrollbar m_VerticalScrollbar;
    // 0x040001C0
    ScrollbarVisibility m_HorizontalScrollbarVisibility;
    // 0x040001C1
    ScrollbarVisibility m_VerticalScrollbarVisibility;
    // 0x040001C2
    float m_HorizontalScrollbarSpacing;
    // 0x040001C3
    float m_VerticalScrollbarSpacing;
    // 0x040001C4
    ScrollRectEvent m_OnValueChanged;
    // 0x040001C5
    UnityEngine.Vector2 m_PointerStartLocalCursor;
    // 0x040001C6
    UnityEngine.Vector2 m_ContentStartPosition;
    // 0x040001C7
    UnityEngine.RectTransform m_ViewRect;
    // 0x040001C8
    UnityEngine.Bounds m_ContentBounds;
    // 0x040001C9
    UnityEngine.Bounds m_ViewBounds;
    // 0x040001CA
    UnityEngine.Vector2 m_Velocity;
    // 0x040001CB
    bool m_Dragging;
    // 0x040001CC
    bool m_Scrolling;
    // 0x040001CD
    UnityEngine.Vector2 m_PrevPosition;
    // 0x040001CE
    UnityEngine.Bounds m_PrevContentBounds;
    // 0x040001CF
    UnityEngine.Bounds m_PrevViewBounds;
    // 0x040001D0
    bool m_HasRebuiltLayout;
    // 0x040001D1
    bool m_HSliderExpand;
    // 0x040001D2
    bool m_VSliderExpand;
    // 0x040001D3
    float m_HSliderHeight;
    // 0x040001D4
    float m_VSliderWidth;
    // 0x040001D5
    UnityEngine.RectTransform m_Rect;
    // 0x040001D6
    UnityEngine.RectTransform m_HorizontalScrollbarRect;
    // 0x040001D7
    UnityEngine.RectTransform m_VerticalScrollbarRect;
    // 0x040001D8
    UnityEngine.DrivenRectTransformTracker m_Tracker;
    // 0x040001D9
    UnityEngine.Vector3[] m_Corners;
    // 0x0600037B  slot 65535  RVA 0x03F22F78
    public UnityEngine.RectTransform get_content();
    // 0x0600037C  slot 65535  RVA 0x03F22F80
    public void set_content(UnityEngine.RectTransform value);
    // 0x0600037D  slot 65535  RVA 0x03F22F88
    public bool get_horizontal();
    // 0x0600037E  slot 65535  RVA 0x03F22F90
    public void set_horizontal(bool value);
    // 0x0600037F  slot 65535  RVA 0x03F22F9C
    public bool get_vertical();
    // 0x06000380  slot 65535  RVA 0x03F22FA4
    public void set_vertical(bool value);
    // 0x06000381  slot 65535  RVA 0x03F22FB0
    public MovementType get_movementType();
    // 0x06000382  slot 65535  RVA 0x03F22FB8
    public void set_movementType(MovementType value);
    // 0x06000383  slot 65535  RVA 0x03F22FC0
    public float get_elasticity();
    // 0x06000384  slot 65535  RVA 0x03F22FC8
    public void set_elasticity(float value);
    // 0x06000385  slot 65535  RVA 0x03F22FD0
    public bool get_inertia();
    // 0x06000386  slot 65535  RVA 0x03F22FD8
    public void set_inertia(bool value);
    // 0x06000387  slot 65535  RVA 0x03F22FE4
    public float get_decelerationRate();
    // 0x06000388  slot 65535  RVA 0x03F22FEC
    public void set_decelerationRate(float value);
    // 0x06000389  slot 65535  RVA 0x03F22FF4
    public float get_scrollSensitivity();
    // 0x0600038A  slot 65535  RVA 0x03F22FFC
    public void set_scrollSensitivity(float value);
    // 0x0600038B  slot 65535  RVA 0x03F23004
    public UnityEngine.RectTransform get_viewport();
    // 0x0600038C  slot 65535  RVA 0x03F2300C
    public void set_viewport(UnityEngine.RectTransform value);
    // 0x0600038D  slot 65535  RVA 0x03F230DC
    public UnityEngine.UI.Scrollbar get_horizontalScrollbar();
    // 0x0600038E  slot 65535  RVA 0x03F230E4
    public void set_horizontalScrollbar(UnityEngine.UI.Scrollbar value);
    // 0x0600038F  slot 65535  RVA 0x03F23290
    public UnityEngine.UI.Scrollbar get_verticalScrollbar();
    // 0x06000390  slot 65535  RVA 0x03F23298
    public void set_verticalScrollbar(UnityEngine.UI.Scrollbar value);
    // 0x06000391  slot 65535  RVA 0x03F23444
    public ScrollbarVisibility get_horizontalScrollbarVisibility();
    // 0x06000392  slot 65535  RVA 0x03F2344C
    public void set_horizontalScrollbarVisibility(ScrollbarVisibility value);
    // 0x06000393  slot 65535  RVA 0x03F23454
    public ScrollbarVisibility get_verticalScrollbarVisibility();
    // 0x06000394  slot 65535  RVA 0x03F2345C
    public void set_verticalScrollbarVisibility(ScrollbarVisibility value);
    // 0x06000395  slot 65535  RVA 0x03F23464
    public float get_horizontalScrollbarSpacing();
    // 0x06000396  slot 65535  RVA 0x03F2346C
    public void set_horizontalScrollbarSpacing(float value);
    // 0x06000397  slot 65535  RVA 0x03F23508
    public float get_verticalScrollbarSpacing();
    // 0x06000398  slot 65535  RVA 0x03F23510
    public void set_verticalScrollbarSpacing(float value);
    // 0x06000399  slot 65535  RVA 0x03F23518
    public ScrollRectEvent get_onValueChanged();
    // 0x0600039A  slot 65535  RVA 0x03F23520
    public void set_onValueChanged(ScrollRectEvent value);
    // 0x0600039B  slot 65535  RVA 0x03F23528
    protected UnityEngine.RectTransform get_viewRect();
    // 0x0600039C  slot 65535  RVA 0x03F23624
    public UnityEngine.Vector2 get_velocity();
    // 0x0600039D  slot 65535  RVA 0x03F2362C
    public void set_velocity(UnityEngine.Vector2 value);
    // 0x0600039E  slot 65535  RVA 0x03F23634
    private UnityEngine.RectTransform get_rectTransform();
    // 0x0600039F  slot 65535  RVA 0x03F236D4
    protected void .ctor();
    // 0x060003A0  slot 38  RVA 0x03F237AC
    public virtual void Rebuild(UnityEngine.UI.CanvasUpdate executing);
    // 0x060003A1  slot 39  RVA 0x03F2433C
    public virtual void LayoutComplete();
    // 0x060003A2  slot 40  RVA 0x03F24340
    public virtual void GraphicUpdateComplete();
    // 0x060003A3  slot 65535  RVA 0x03F2380C
    private void UpdateCachedData();
    // 0x060003A4  slot 5  RVA 0x03F24344
    protected virtual void OnEnable();
    // 0x060003A5  slot 7  RVA 0x03F24528
    protected virtual void OnDisable();
    // 0x060003A6  slot 9  RVA 0x03F2476C
    public virtual bool IsActive();
    // 0x060003A7  slot 65535  RVA 0x03F247F8
    private void EnsureLayoutHasRebuilt();
    // 0x060003A8  slot 41  RVA 0x03F24878
    public virtual void StopMovement();
    // 0x060003A9  slot 42  RVA 0x03F248A0
    public virtual void OnScroll(UnityEngine.EventSystems.PointerEventData data);
    // 0x060003AA  slot 43  RVA 0x03F24A58
    public virtual void OnInitializePotentialDrag(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060003AB  slot 44  RVA 0x03F24A90
    public virtual void OnBeginDrag(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060003AC  slot 45  RVA 0x03F24B94
    public virtual void OnEndDrag(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060003AD  slot 46  RVA 0x03F24BB8
    public virtual void OnDrag(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060003AE  slot 47  RVA 0x03F24E44
    protected virtual void SetContentAnchoredPosition(UnityEngine.Vector2 position);
    // 0x060003AF  slot 48  RVA 0x03F24F08
    protected virtual void LateUpdate();
    // 0x060003B0  slot 65535  RVA 0x03F24284
    protected void UpdatePrevData();
    // 0x060003B1  slot 65535  RVA 0x03F240B0
    private void UpdateScrollbars(UnityEngine.Vector2 offset);
    // 0x060003B2  slot 65535  RVA 0x03F25450
    public UnityEngine.Vector2 get_normalizedPosition();
    // 0x060003B3  slot 65535  RVA 0x03F25768
    public void set_normalizedPosition(UnityEngine.Vector2 value);
    // 0x060003B4  slot 65535  RVA 0x03F2555C
    public float get_horizontalNormalizedPosition();
    // 0x060003B5  slot 65535  RVA 0x03F257BC
    public void set_horizontalNormalizedPosition(float value);
    // 0x060003B6  slot 65535  RVA 0x03F25668
    public float get_verticalNormalizedPosition();
    // 0x060003B7  slot 65535  RVA 0x03F257D0
    public void set_verticalNormalizedPosition(float value);
    // 0x060003B8  slot 65535  RVA 0x03F257E4
    private void SetHorizontalNormalizedPosition(float value);
    // 0x060003B9  slot 65535  RVA 0x03F257F8
    private void SetVerticalNormalizedPosition(float value);
    // 0x060003BA  slot 49  RVA 0x03F2580C
    protected virtual void SetNormalizedPosition(float value, int axis);
    // 0x060003BB  slot 65535  RVA 0x03F24DF4
    private static float RubberDelta(float overStretching, float viewSize);
    // 0x060003BC  slot 10  RVA 0x03F259D4
    protected virtual void OnRectTransformDimensionsChange();
    // 0x060003BD  slot 65535  RVA 0x03F259D8
    private bool get_hScrollingNeeded();
    // 0x060003BE  slot 65535  RVA 0x03F25A40
    private bool get_vScrollingNeeded();
    // 0x060003BF  slot 50  RVA 0x03F25AA8
    public virtual void CalculateLayoutInputHorizontal();
    // 0x060003C0  slot 51  RVA 0x03F25AAC
    public virtual void CalculateLayoutInputVertical();
    // 0x060003C1  slot 52  RVA 0x03F25AB0
    public virtual float get_minWidth();
    // 0x060003C2  slot 53  RVA 0x03F25AB8
    public virtual float get_preferredWidth();
    // 0x060003C3  slot 54  RVA 0x03F25AC0
    public virtual float get_flexibleWidth();
    // 0x060003C4  slot 55  RVA 0x03F25AC8
    public virtual float get_minHeight();
    // 0x060003C5  slot 56  RVA 0x03F25AD0
    public virtual float get_preferredHeight();
    // 0x060003C6  slot 57  RVA 0x03F25AD8
    public virtual float get_flexibleHeight();
    // 0x060003C7  slot 58  RVA 0x03F25AE0
    public virtual int get_layoutPriority();
    // 0x060003C8  slot 59  RVA 0x03F25AE8
    public virtual void SetLayoutHorizontal();
    // 0x060003C9  slot 60  RVA 0x03F260C0
    public virtual void SetLayoutVertical();
    // 0x060003CA  slot 65535  RVA 0x03F2548C
    private void UpdateScrollbarVisibility();
    // 0x060003CB  slot 65535  RVA 0x03F26424
    private static void UpdateOneScrollbarVisibility(bool xScrollingNeeded, bool xAxisEnabled, ScrollbarVisibility scrollbarVisibility, UnityEngine.UI.Scrollbar scrollbar);
    // 0x060003CC  slot 65535  RVA 0x03F261A8
    private void UpdateScrollbarLayout();
    // 0x060003CD  slot 65535  RVA 0x03F23BE0
    protected void UpdateBounds();
    // 0x060003CE  slot 65535  RVA 0x03F26524
    internal static void AdjustBounds(UnityEngine.Bounds viewBounds, UnityEngine.Vector2 contentPivot, UnityEngine.Vector3 contentSize, UnityEngine.Vector3 contentPos);
    // 0x060003CF  slot 65535  RVA 0x03F25FC0
    private UnityEngine.Bounds GetBounds();
    // 0x060003D0  slot 65535  RVA 0x03F265D8
    internal static UnityEngine.Bounds InternalGetBounds(UnityEngine.Vector3[] corners, UnityEngine.Matrix4x4 viewWorldToLocalMatrix);
    // 0x060003D1  slot 65535  RVA 0x03F24A1C
    private UnityEngine.Vector2 CalculateOffset(UnityEngine.Vector2 delta);
    // 0x060003D2  slot 65535  RVA 0x03F26778
    internal static UnityEngine.Vector2 InternalCalculateOffset(UnityEngine.Bounds viewBounds, UnityEngine.Bounds contentBounds, bool horizontal, bool vertical, MovementType movementType, UnityEngine.Vector2 delta);
    // 0x060003D3  slot 65535  RVA 0x03F23474
    protected void SetDirty();
    // 0x060003D4  slot 65535  RVA 0x03F23014
    protected void SetDirtyCaching();
    // 0x060003D5  slot 23  RVA 0x03F268E0
    private virtual sealed UnityEngine.Transform UnityEngine.UI.ICanvasElement.get_transform();
    // 0x170000EC
    public T content { get; set; }
    // 0x170000ED
    public T horizontal { get; set; }
    // 0x170000EE
    public T vertical { get; set; }
    // 0x170000EF
    public T movementType { get; set; }
    // 0x170000F0
    public T elasticity { get; set; }
    // 0x170000F1
    public T inertia { get; set; }
    // 0x170000F2
    public TProcessor decelerationRate { get; set; }
    // 0x170000F3
    public FieldType scrollSensitivity { get; set; }
    // 0x170000F4
    public ReturnType viewport { get; set; }
    // 0x170000F5
    public FieldType horizontalScrollbar { get; set; }
    // 0x170000F6
    public FieldType verticalScrollbar { get; set; }
    // 0x170000F7
    public ReturnType horizontalScrollbarVisibility { get; set; }
    // 0x170000F8
    public ReturnType verticalScrollbarVisibility { get; set; }
    // 0x170000F9
    public T horizontalScrollbarSpacing { get; set; }
    // 0x170000FA
    public FieldType verticalScrollbarSpacing { get; set; }
    // 0x170000FB
    public FieldType onValueChanged { get; set; }
    // 0x170000FC
    public T viewRect { get; set; }
    // 0x170000FD
    public U velocity { get; set; }
    // 0x170000FE
    public T rectTransform { get; set; }
    // 0x170000FF
    public T normalizedPosition { get; set; }
    // 0x17000100
    public T horizontalNormalizedPosition { get; set; }
    // 0x17000101
    public T verticalNormalizedPosition { get; set; }
    // 0x17000102
    public T hScrollingNeeded { get; set; }
    // 0x17000103
    public T vScrollingNeeded { get; set; }
    // 0x17000104
    public T minWidth { get; set; }
    // 0x17000105
    public T preferredWidth { get; set; }
    // 0x17000106
    public T flexibleWidth { get; set; }
    // 0x17000107
    public T minHeight { get; set; }
    // 0x17000108
    public T preferredHeight { get; set; }
    // 0x17000109
    public T flexibleHeight { get; set; }
    // 0x1700010A
    public T layoutPriority { get; set; }
  }
}

  // token 0x02000062
  public sealed enum Direction
  {
    // 0x040001EE
    int value__;
    // 0x040001EF
    Direction LeftToRight;
    // 0x040001F0
    Direction RightToLeft;
    // 0x040001F1
    Direction BottomToTop;
    // 0x040001F2
    Direction TopToBottom;
  }

  // token 0x02000063
  public class ScrollEvent : UnityEngine.Events.UnityEvent<float>
  {
    // 0x06000403  slot 65535  RVA 0x04818C1C
    public void .ctor();
  }

  // token 0x02000064
  private sealed enum Axis
  {
    // 0x040001F3
    int value__;
    // 0x040001F4
    Axis Horizontal;
    // 0x040001F5
    Axis Vertical;
  }

  // token 0x02000065
  private sealed class <ClickRepeat>d__58
  {
    // 0x040001F6
    int <>1__state;
    // 0x040001F7
    object <>2__current;
    // 0x040001F8
    UnityEngine.UI.Scrollbar <>4__this;
    // 0x040001F9
    UnityEngine.Vector2 screenPosition;
    // 0x040001FA
    UnityEngine.Camera camera;
    // 0x06000404  slot 65535  RVA 0x048189DC
    public void .ctor(int <>1__state);
    // 0x06000405  slot 5  RVA 0x04818A08
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000406  slot 6  RVA 0x04818A0C
    private virtual sealed bool MoveNext();
    // 0x06000407  slot 4  RVA 0x04818BCC
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x06000408  slot 8  RVA 0x04818BD4
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000409  slot 7  RVA 0x04818C14
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x17000114
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x17000115
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace UnityEngine.UI
{
  // token 0x02000061
  public class Scrollbar : UnityEngine.UI.Selectable
  {
    // 0x040001E2
    UnityEngine.RectTransform m_HandleRect;
    // 0x040001E3
    Direction m_Direction;
    // 0x040001E4
    float m_Value;
    // 0x040001E5
    float m_Size;
    // 0x040001E6
    int m_NumberOfSteps;
    // 0x040001E7
    ScrollEvent m_OnValueChanged;
    // 0x040001E8
    UnityEngine.RectTransform m_ContainerRect;
    // 0x040001E9
    UnityEngine.Vector2 m_Offset;
    // 0x040001EA
    UnityEngine.DrivenRectTransformTracker m_Tracker;
    // 0x040001EB
    UnityEngine.Coroutine m_PointerDownRepeat;
    // 0x040001EC
    bool isPointerDownAndNotDragging;
    // 0x040001ED
    bool m_DelayedUpdateVisuals;
    // 0x060003D7  slot 65535  RVA 0x03F268E8
    public UnityEngine.RectTransform get_handleRect();
    // 0x060003D8  slot 65535  RVA 0x03F268F0
    public void set_handleRect(UnityEngine.RectTransform value);
    // 0x060003D9  slot 65535  RVA 0x03F26BFC
    public Direction get_direction();
    // 0x060003DA  slot 65535  RVA 0x03F26C04
    public void set_direction(Direction value);
    // 0x060003DB  slot 65535  RVA 0x03F26C7C
    protected void .ctor();
    // 0x060003DC  slot 65535  RVA 0x03F26E4C
    public float get_value();
    // 0x060003DD  slot 65535  RVA 0x03F25660
    public void set_value(float value);
    // 0x060003DE  slot 47  RVA 0x03F26FEC
    public virtual void SetValueWithoutNotify(float input);
    // 0x060003DF  slot 65535  RVA 0x03F26FF4
    public float get_size();
    // 0x060003E0  slot 65535  RVA 0x03F254D8
    public void set_size(float value);
    // 0x060003E1  slot 65535  RVA 0x03F26FFC
    public int get_numberOfSteps();
    // 0x060003E2  slot 65535  RVA 0x03F27004
    public void set_numberOfSteps(int value);
    // 0x060003E3  slot 65535  RVA 0x03F2708C
    public ScrollEvent get_onValueChanged();
    // 0x060003E4  slot 65535  RVA 0x03F27094
    public void set_onValueChanged(ScrollEvent value);
    // 0x060003E5  slot 65535  RVA 0x03F2709C
    private float get_stepSize();
    // 0x060003E6  slot 48  RVA 0x03F270C8
    public virtual void Rebuild(UnityEngine.UI.CanvasUpdate executing);
    // 0x060003E7  slot 49  RVA 0x03F270CC
    public virtual void LayoutComplete();
    // 0x060003E8  slot 50  RVA 0x03F270D0
    public virtual void GraphicUpdateComplete();
    // 0x060003E9  slot 5  RVA 0x03F270D4
    protected virtual void OnEnable();
    // 0x060003EA  slot 7  RVA 0x03F27318
    protected virtual void OnDisable();
    // 0x060003EB  slot 51  RVA 0x03F274B8
    protected virtual void Update();
    // 0x060003EC  slot 65535  RVA 0x03F26970
    private void UpdateCachedReferences();
    // 0x060003ED  slot 65535  RVA 0x03F26F18
    private void Set(float input, bool sendCallback);
    // 0x060003EE  slot 10  RVA 0x03F274CC
    protected virtual void OnRectTransformDimensionsChange();
    // 0x060003EF  slot 65535  RVA 0x03F27514
    private Axis get_axis();
    // 0x060003F0  slot 65535  RVA 0x03F27524
    private bool get_reverseValue();
    // 0x060003F1  slot 65535  RVA 0x03F26A6C
    private void UpdateVisuals();
    // 0x060003F2  slot 65535  RVA 0x03F27538
    private void UpdateDrag(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060003F3  slot 65535  RVA 0x03F27780
    private void DoUpdateDrag(UnityEngine.Vector2 handleCorner, float remainingSize);
    // 0x060003F4  slot 65535  RVA 0x03F277FC
    private bool MayDrag(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060003F5  slot 52  RVA 0x03F27864
    public virtual void OnBeginDrag(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060003F6  slot 53  RVA 0x03F27A14
    public virtual void OnDrag(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060003F7  slot 32  RVA 0x03F27ABC
    public virtual void OnPointerDown(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060003F8  slot 65535  RVA 0x03F27D18
    protected System.Collections.IEnumerator ClickRepeat(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060003F9  slot 65535  RVA 0x03F27C88
    protected System.Collections.IEnumerator ClickRepeat(UnityEngine.Vector2 screenPosition, UnityEngine.Camera camera);
    // 0x060003FA  slot 33  RVA 0x03F27D60
    public virtual void OnPointerUp(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060003FB  slot 31  RVA 0x03F27DA8
    public virtual void OnMove(UnityEngine.EventSystems.AxisEventData eventData);
    // 0x060003FC  slot 27  RVA 0x03F28094
    public virtual UnityEngine.UI.Selectable FindSelectableOnLeft();
    // 0x060003FD  slot 28  RVA 0x03F28170
    public virtual UnityEngine.UI.Selectable FindSelectableOnRight();
    // 0x060003FE  slot 29  RVA 0x03F2824C
    public virtual UnityEngine.UI.Selectable FindSelectableOnUp();
    // 0x060003FF  slot 30  RVA 0x03F28328
    public virtual UnityEngine.UI.Selectable FindSelectableOnDown();
    // 0x06000400  slot 54  RVA 0x03F28404
    public virtual void OnInitializePotentialDrag(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x06000401  slot 65535  RVA 0x03F2841C
    public void SetDirection(Direction direction, bool includeRectLayouts);
    // 0x06000402  slot 43  RVA 0x03F285B8
    private virtual sealed UnityEngine.Transform UnityEngine.UI.ICanvasElement.get_transform();
    // 0x1700010B
    public T handleRect { get; set; }
    // 0x1700010C
    public T direction { get; set; }
    // 0x1700010D
    public T value { get; set; }
    // 0x1700010E
    public T size { get; set; }
    // 0x1700010F
    public T numberOfSteps { get; set; }
    // 0x17000110
    public TProcessor onValueChanged { get; set; }
    // 0x17000111
    public FieldType stepSize { get; set; }
    // 0x17000112
    public ReturnType axis { get; set; }
    // 0x17000113
    public ReturnType reverseValue { get; set; }
  }
}

  // token 0x02000067
  public sealed enum Transition
  {
    // 0x0400020B
    int value__;
    // 0x0400020C
    Transition None;
    // 0x0400020D
    Transition ColorTint;
    // 0x0400020E
    Transition SpriteSwap;
    // 0x0400020F
    Transition Animation;
  }

  // token 0x02000068
  protected sealed enum SelectionState
  {
    // 0x04000210
    int value__;
    // 0x04000211
    SelectionState Normal;
    // 0x04000212
    SelectionState Highlighted;
    // 0x04000213
    SelectionState Pressed;
    // 0x04000214
    SelectionState Selected;
    // 0x04000215
    SelectionState Disabled;
  }

namespace UnityEngine.UI
{
  // token 0x02000066
  public class Selectable : UnityEngine.EventSystems.UIBehaviour
  {
    // 0x040001FB
    UnityEngine.UI.Selectable[] s_Selectables;
    // 0x040001FC
    int s_SelectableCount;
    // 0x040001FD
    bool m_EnableCalled;
    // 0x040001FE
    UnityEngine.UI.Navigation m_Navigation;
    // 0x040001FF
    Transition m_Transition;
    // 0x04000200
    UnityEngine.UI.ColorBlock m_Colors;
    // 0x04000201
    UnityEngine.UI.SpriteState m_SpriteState;
    // 0x04000202
    UnityEngine.UI.AnimationTriggers m_AnimationTriggers;
    // 0x04000203
    bool m_Interactable;
    // 0x04000204
    UnityEngine.UI.Graphic m_TargetGraphic;
    // 0x04000205
    bool m_GroupsAllowInteraction;
    // 0x04000206
    int m_CurrentIndex;
    // 0x04000207
    bool <isPointerInside>k__BackingField;
    // 0x04000208
    bool <isPointerDown>k__BackingField;
    // 0x04000209
    bool <hasSelection>k__BackingField;
    // 0x0400020A
    System.Collections.Generic.List<UnityEngine.CanvasGroup> m_CanvasGroupCache;
    // 0x0600040A  slot 65535  RVA 0x03F285C0
    public static UnityEngine.UI.Selectable[] get_allSelectablesArray();
    // 0x0600040B  slot 65535  RVA 0x03F28668
    public static int get_allSelectableCount();
    // 0x0600040C  slot 65535  RVA 0x03F286CC
    public static System.Collections.Generic.List<UnityEngine.UI.Selectable> get_allSelectables();
    // 0x0600040D  slot 65535  RVA 0x03F28774
    public static int AllSelectablesNoAlloc(UnityEngine.UI.Selectable[] selectables);
    // 0x0600040E  slot 65535  RVA 0x03F28854
    public UnityEngine.UI.Navigation get_navigation();
    // 0x0600040F  slot 65535  RVA 0x03F28868
    public void set_navigation(UnityEngine.UI.Navigation value);
    // 0x06000410  slot 65535  RVA 0x03F28968
    public Transition get_transition();
    // 0x06000411  slot 65535  RVA 0x03F28970
    public void set_transition(Transition value);
    // 0x06000412  slot 65535  RVA 0x03F289E8
    public UnityEngine.UI.ColorBlock get_colors();
    // 0x06000413  slot 65535  RVA 0x03F289F8
    public void set_colors(UnityEngine.UI.ColorBlock value);
    // 0x06000414  slot 65535  RVA 0x03F28A94
    public UnityEngine.UI.SpriteState get_spriteState();
    // 0x06000415  slot 65535  RVA 0x03F28AA4
    public void set_spriteState(UnityEngine.UI.SpriteState value);
    // 0x06000416  slot 65535  RVA 0x03F28B28
    public UnityEngine.UI.AnimationTriggers get_animationTriggers();
    // 0x06000417  slot 65535  RVA 0x03F28B30
    public void set_animationTriggers(UnityEngine.UI.AnimationTriggers value);
    // 0x06000418  slot 65535  RVA 0x03F28BA8
    public UnityEngine.UI.Graphic get_targetGraphic();
    // 0x06000419  slot 65535  RVA 0x03F28BB0
    public void set_targetGraphic(UnityEngine.UI.Graphic value);
    // 0x0600041A  slot 65535  RVA 0x03F28C28
    public bool get_interactable();
    // 0x0600041B  slot 65535  RVA 0x03F28C30
    public void set_interactable(bool value);
    // 0x0600041C  slot 65535  RVA 0x03F28DCC
    private bool get_isPointerInside();
    // 0x0600041D  slot 65535  RVA 0x03F28DD4
    private void set_isPointerInside(bool value);
    // 0x0600041E  slot 65535  RVA 0x03F28DE0
    private bool get_isPointerDown();
    // 0x0600041F  slot 65535  RVA 0x03F28DE8
    private void set_isPointerDown(bool value);
    // 0x06000420  slot 65535  RVA 0x03F28DF4
    private bool get_hasSelection();
    // 0x06000421  slot 65535  RVA 0x03F28DFC
    private void set_hasSelection(bool value);
    // 0x06000422  slot 65535  RVA 0x03F26D24
    protected void .ctor();
    // 0x06000423  slot 65535  RVA 0x03F28E08
    public UnityEngine.UI.Image get_image();
    // 0x06000424  slot 65535  RVA 0x03F28E88
    public void set_image(UnityEngine.UI.Image value);
    // 0x06000425  slot 65535  RVA 0x03F28E90
    public UnityEngine.Animator get_animator();
    // 0x06000426  slot 4  RVA 0x03F28EDC
    protected virtual void Awake();
    // 0x06000427  slot 14  RVA 0x03F28F74
    protected virtual void OnCanvasGroupChanged();
    // 0x06000428  slot 24  RVA 0x03F29148
    public virtual bool IsInteractable();
    // 0x06000429  slot 13  RVA 0x03F29168
    protected virtual void OnDidApplyAnimationProperties();
    // 0x0600042A  slot 5  RVA 0x03F27110
    protected virtual void OnEnable();
    // 0x0600042B  slot 12  RVA 0x03F291C8
    protected virtual void OnTransformParentChanged();
    // 0x0600042C  slot 65535  RVA 0x03F288F8
    private void OnSetProperty();
    // 0x0600042D  slot 7  RVA 0x03F27344
    protected virtual void OnDisable();
    // 0x0600042E  slot 65535  RVA 0x03F2916C
    protected SelectionState get_currentSelectionState();
    // 0x0600042F  slot 25  RVA 0x03F291FC
    protected virtual void InstantClearState();
    // 0x06000430  slot 26  RVA 0x03F295D4
    protected virtual void DoStateTransition(SelectionState state, bool instant);
    // 0x06000431  slot 65535  RVA 0x03F29774
    public UnityEngine.UI.Selectable FindSelectable(UnityEngine.Vector3 dir);
    // 0x06000432  slot 65535  RVA 0x03F29BAC
    private static UnityEngine.Vector3 GetPointOnRectEdge(UnityEngine.RectTransform rect, UnityEngine.Vector2 dir);
    // 0x06000433  slot 65535  RVA 0x03F29D00
    private void Navigate(UnityEngine.EventSystems.AxisEventData eventData, UnityEngine.UI.Selectable sel);
    // 0x06000434  slot 27  RVA 0x03F280B8
    public virtual UnityEngine.UI.Selectable FindSelectableOnLeft();
    // 0x06000435  slot 28  RVA 0x03F28194
    public virtual UnityEngine.UI.Selectable FindSelectableOnRight();
    // 0x06000436  slot 29  RVA 0x03F28270
    public virtual UnityEngine.UI.Selectable FindSelectableOnUp();
    // 0x06000437  slot 30  RVA 0x03F2834C
    public virtual UnityEngine.UI.Selectable FindSelectableOnDown();
    // 0x06000438  slot 31  RVA 0x03F27FFC
    public virtual void OnMove(UnityEngine.EventSystems.AxisEventData eventData);
    // 0x06000439  slot 65535  RVA 0x03F2928C
    private void StartColorTween(UnityEngine.Color targetColor, bool instant);
    // 0x0600043A  slot 65535  RVA 0x03F29380
    private void DoSpriteSwap(UnityEngine.Sprite newSprite);
    // 0x0600043B  slot 65535  RVA 0x03F29434
    private void TriggerAnimation(string triggername);
    // 0x0600043C  slot 65535  RVA 0x03F29DC4
    protected bool IsHighlighted();
    // 0x0600043D  slot 65535  RVA 0x03F29E2C
    protected bool IsPressed();
    // 0x0600043E  slot 65535  RVA 0x03F29E84
    private void EvaluateAndTransitionToSelectionState();
    // 0x0600043F  slot 32  RVA 0x03F27B3C
    public virtual void OnPointerDown(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x06000440  slot 33  RVA 0x03F27D84
    public virtual void OnPointerUp(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x06000441  slot 34  RVA 0x03F29F2C
    public virtual void OnPointerEnter(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x06000442  slot 35  RVA 0x03F29F38
    public virtual void OnPointerExit(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x06000443  slot 36  RVA 0x03F29F40
    public virtual void OnSelect(UnityEngine.EventSystems.BaseEventData eventData);
    // 0x06000444  slot 37  RVA 0x03F29F4C
    public virtual void OnDeselect(UnityEngine.EventSystems.BaseEventData eventData);
    // 0x06000445  slot 38  RVA 0x03F29F54
    public virtual void Select();
    // 0x06000446  slot 65535  RVA 0x03F2A088
    private static void .cctor();
    // 0x17000116
    public T allSelectablesArray { get; set; }
    // 0x17000117
    public T allSelectableCount { get; set; }
    // 0x17000118
    public T allSelectables { get; set; }
    // 0x17000119
    public T navigation { get; set; }
    // 0x1700011A
    public T transition { get; set; }
    // 0x1700011B
    public T colors { get; set; }
    // 0x1700011C
    public T spriteState { get; set; }
    // 0x1700011D
    public TProcessor animationTriggers { get; set; }
    // 0x1700011E
    public FieldType targetGraphic { get; set; }
    // 0x1700011F
    public ReturnType interactable { get; set; }
    // 0x17000120
    public FieldType isPointerInside { get; set; }
    // 0x17000121
    public FieldType isPointerDown { get; set; }
    // 0x17000122
    public ReturnType hasSelection { get; set; }
    // 0x17000123
    public ReturnType image { get; set; }
    // 0x17000124
    public T animator { get; set; }
    // 0x17000125
    public T currentSelectionState { get; set; }
  }
}

namespace UnityEngine.UI
{
  // token 0x02000069
  internal sealed interface SetPropertyUtility
  {
    // 0x06000447  slot 65535  RVA 0x03F2A100
    public static bool SetColor(UnityEngine.Color currentValue, UnityEngine.Color newValue);
    // 0x06000448  slot 65535  no body
    public static bool SetStruct(T currentValue, T newValue);
    // 0x06000449  slot 65535  no body
    public static bool SetClass(T currentValue, T newValue);
  }
}

  // token 0x0200006B
  public sealed enum Direction
  {
    // 0x04000226
    int value__;
    // 0x04000227
    Direction LeftToRight;
    // 0x04000228
    Direction RightToLeft;
    // 0x04000229
    Direction BottomToTop;
    // 0x0400022A
    Direction TopToBottom;
  }

  // token 0x0200006C
  public class SliderEvent : UnityEngine.Events.UnityEvent<float>
  {
    // 0x06000479  slot 65535  RVA 0x04818C68
    public void .ctor();
  }

  // token 0x0200006D
  private sealed enum Axis
  {
    // 0x0400022B
    int value__;
    // 0x0400022C
    Axis Horizontal;
    // 0x0400022D
    Axis Vertical;
  }

namespace UnityEngine.UI
{
  // token 0x0200006A
  public class Slider : UnityEngine.UI.Selectable
  {
    // 0x04000216
    UnityEngine.RectTransform m_FillRect;
    // 0x04000217
    UnityEngine.RectTransform m_HandleRect;
    // 0x04000218
    Direction m_Direction;
    // 0x04000219
    float m_MinValue;
    // 0x0400021A
    float m_MaxValue;
    // 0x0400021B
    bool m_WholeNumbers;
    // 0x0400021C
    float m_Value;
    // 0x0400021D
    SliderEvent m_OnValueChanged;
    // 0x0400021E
    UnityEngine.UI.Image m_FillImage;
    // 0x0400021F
    UnityEngine.Transform m_FillTransform;
    // 0x04000220
    UnityEngine.RectTransform m_FillContainerRect;
    // 0x04000221
    UnityEngine.Transform m_HandleTransform;
    // 0x04000222
    UnityEngine.RectTransform m_HandleContainerRect;
    // 0x04000223
    UnityEngine.Vector2 m_Offset;
    // 0x04000224
    UnityEngine.DrivenRectTransformTracker m_Tracker;
    // 0x04000225
    bool m_DelayedUpdateVisuals;
    // 0x0600044A  slot 65535  RVA 0x03F2A564
    public UnityEngine.RectTransform get_fillRect();
    // 0x0600044B  slot 65535  RVA 0x03F2A56C
    public void set_fillRect(UnityEngine.RectTransform value);
    // 0x0600044C  slot 65535  RVA 0x03F2AB48
    public UnityEngine.RectTransform get_handleRect();
    // 0x0600044D  slot 65535  RVA 0x03F2AB50
    public void set_handleRect(UnityEngine.RectTransform value);
    // 0x0600044E  slot 65535  RVA 0x03F2ABD0
    public Direction get_direction();
    // 0x0600044F  slot 65535  RVA 0x03F2ABD8
    public void set_direction(Direction value);
    // 0x06000450  slot 65535  RVA 0x03F2AC50
    public float get_minValue();
    // 0x06000451  slot 65535  RVA 0x03F2AC58
    public void set_minValue(float value);
    // 0x06000452  slot 65535  RVA 0x03F2ACEC
    public float get_maxValue();
    // 0x06000453  slot 65535  RVA 0x03F2ACF4
    public void set_maxValue(float value);
    // 0x06000454  slot 65535  RVA 0x03F2AD88
    public bool get_wholeNumbers();
    // 0x06000455  slot 65535  RVA 0x03F2AD90
    public void set_wholeNumbers(bool value);
    // 0x06000456  slot 46  RVA 0x03F2AE24
    public virtual float get_value();
    // 0x06000457  slot 47  RVA 0x03F2AEC0
    public virtual void set_value(float value);
    // 0x06000458  slot 48  RVA 0x03F2AED4
    public virtual void SetValueWithoutNotify(float input);
    // 0x06000459  slot 65535  RVA 0x03F2AEE8
    public float get_normalizedValue();
    // 0x0600045A  slot 65535  RVA 0x03F2AF60
    public void set_normalizedValue(float value);
    // 0x0600045B  slot 65535  RVA 0x03F2AFA8
    public SliderEvent get_onValueChanged();
    // 0x0600045C  slot 65535  RVA 0x03F2AFB0
    public void set_onValueChanged(SliderEvent value);
    // 0x0600045D  slot 65535  RVA 0x03F2AFB8
    private float get_stepSize();
    // 0x0600045E  slot 65535  RVA 0x03F2AFE4
    protected void .ctor();
    // 0x0600045F  slot 49  RVA 0x03F2B088
    public virtual void Rebuild(UnityEngine.UI.CanvasUpdate executing);
    // 0x06000460  slot 50  RVA 0x03F2B08C
    public virtual void LayoutComplete();
    // 0x06000461  slot 51  RVA 0x03F2B090
    public virtual void GraphicUpdateComplete();
    // 0x06000462  slot 5  RVA 0x03F2B094
    protected virtual void OnEnable();
    // 0x06000463  slot 7  RVA 0x03F2B0DC
    protected virtual void OnDisable();
    // 0x06000464  slot 52  RVA 0x03F2B108
    protected virtual void Update();
    // 0x06000465  slot 13  RVA 0x03F2B150
    protected virtual void OnDidApplyAnimationProperties();
    // 0x06000466  slot 65535  RVA 0x03F2A5EC
    private void UpdateCachedReferences();
    // 0x06000467  slot 65535  RVA 0x03F2B398
    private float ClampValue(float input);
    // 0x06000468  slot 53  RVA 0x03F2B47C
    protected virtual void Set(float input, bool sendCallback);
    // 0x06000469  slot 10  RVA 0x03F2B550
    protected virtual void OnRectTransformDimensionsChange();
    // 0x0600046A  slot 65535  RVA 0x03F2B46C
    private Axis get_axis();
    // 0x0600046B  slot 65535  RVA 0x03F2B458
    private bool get_reverseValue();
    // 0x0600046C  slot 65535  RVA 0x03F2A8CC
    private void UpdateVisuals();
    // 0x0600046D  slot 65535  RVA 0x03F2B598
    private void UpdateDrag(UnityEngine.EventSystems.PointerEventData eventData, UnityEngine.Camera cam);
    // 0x0600046E  slot 65535  RVA 0x03F2B7D8
    private bool MayDrag(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x0600046F  slot 32  RVA 0x03F2B840
    public virtual void OnPointerDown(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x06000470  slot 54  RVA 0x03F2B9E0
    public virtual void OnDrag(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x06000471  slot 31  RVA 0x03F2BA30
    public virtual void OnMove(UnityEngine.EventSystems.AxisEventData eventData);
    // 0x06000472  slot 27  RVA 0x03F2BCA4
    public virtual UnityEngine.UI.Selectable FindSelectableOnLeft();
    // 0x06000473  slot 28  RVA 0x03F2BCC8
    public virtual UnityEngine.UI.Selectable FindSelectableOnRight();
    // 0x06000474  slot 29  RVA 0x03F2BCEC
    public virtual UnityEngine.UI.Selectable FindSelectableOnUp();
    // 0x06000475  slot 30  RVA 0x03F2BD10
    public virtual UnityEngine.UI.Selectable FindSelectableOnDown();
    // 0x06000476  slot 55  RVA 0x03F2BD34
    public virtual void OnInitializePotentialDrag(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x06000477  slot 65535  RVA 0x03F2BD4C
    public void SetDirection(Direction direction, bool includeRectLayouts);
    // 0x06000478  slot 42  RVA 0x03F2BEE8
    private virtual sealed UnityEngine.Transform UnityEngine.UI.ICanvasElement.get_transform();
    // 0x17000126
    public T fillRect { get; set; }
    // 0x17000127
    public T handleRect { get; set; }
    // 0x17000128
    public T direction { get; set; }
    // 0x17000129
    public T minValue { get; set; }
    // 0x1700012A
    public T maxValue { get; set; }
    // 0x1700012B
    public T wholeNumbers { get; set; }
    // 0x1700012C
    public TProcessor value { get; set; }
    // 0x1700012D
    public ReturnType normalizedValue { get; set; }
    // 0x1700012E
    public FieldType onValueChanged { get; set; }
    // 0x1700012F
    public FieldType stepSize { get; set; }
    // 0x17000130
    public T axis { get; set; }
    // 0x17000131
    public U reverseValue { get; set; }
  }
}

namespace UnityEngine.UI
{
  // token 0x0200006E
  public sealed struct SpriteState
  {
    // 0x0400022E
    UnityEngine.Sprite m_HighlightedSprite;
    // 0x0400022F
    UnityEngine.Sprite m_PressedSprite;
    // 0x04000230
    UnityEngine.Sprite m_SelectedSprite;
    // 0x04000231
    UnityEngine.Sprite m_DisabledSprite;
    // 0x0600047A  slot 65535  RVA 0x0480BF10
    public UnityEngine.Sprite get_highlightedSprite();
    // 0x0600047B  slot 65535  RVA 0x0480BF18
    public void set_highlightedSprite(UnityEngine.Sprite value);
    // 0x0600047C  slot 65535  RVA 0x0480BF20
    public UnityEngine.Sprite get_pressedSprite();
    // 0x0600047D  slot 65535  RVA 0x0480BF28
    public void set_pressedSprite(UnityEngine.Sprite value);
    // 0x0600047E  slot 65535  RVA 0x0480BF30
    public UnityEngine.Sprite get_selectedSprite();
    // 0x0600047F  slot 65535  RVA 0x0480BF38
    public void set_selectedSprite(UnityEngine.Sprite value);
    // 0x06000480  slot 65535  RVA 0x0480BF40
    public UnityEngine.Sprite get_disabledSprite();
    // 0x06000481  slot 65535  RVA 0x0480BF48
    public void set_disabledSprite(UnityEngine.Sprite value);
    // 0x06000482  slot 4  RVA 0x0480BF50
    public virtual sealed bool Equals(UnityEngine.UI.SpriteState other);
    // 0x17000132
    public T highlightedSprite { get; set; }
    // 0x17000133
    public T pressedSprite { get; set; }
    // 0x17000134
    public T selectedSprite { get; set; }
    // 0x17000135
    public T disabledSprite { get; set; }
  }
}

  // token 0x02000070
  private class MatEntry
  {
    // 0x04000233
    UnityEngine.Material baseMat;
    // 0x04000234
    UnityEngine.Material customMat;
    // 0x04000235
    int count;
    // 0x04000236
    int stencilId;
    // 0x04000237
    UnityEngine.Rendering.StencilOp operation;
    // 0x04000238
    UnityEngine.Rendering.CompareFunction compareFunction;
    // 0x04000239
    int readMask;
    // 0x0400023A
    int writeMask;
    // 0x0400023B
    bool useAlphaClip;
    // 0x0400023C
    UnityEngine.Rendering.ColorWriteMask colorMask;
    // 0x06000489  slot 65535  RVA 0x0480EC6C
    public void .ctor();
  }

namespace UnityEngine.UI
{
  // token 0x0200006F
  public sealed interface StencilMaterial
  {
    // 0x04000232
    System.Collections.Generic.List<MatEntry> m_List;
    // 0x06000483  slot 65535  RVA 0x0480E224
    public static UnityEngine.Material Add(UnityEngine.Material baseMat, int stencilID);
    // 0x06000484  slot 65535  RVA 0x0480E22C
    public static UnityEngine.Material Add(UnityEngine.Material baseMat, int stencilID, UnityEngine.Rendering.StencilOp operation, UnityEngine.Rendering.CompareFunction compareFunction, UnityEngine.Rendering.ColorWriteMask colorWriteMask);
    // 0x06000485  slot 65535  RVA 0x0480E2C4
    public static UnityEngine.Material Add(UnityEngine.Material baseMat, int stencilID, UnityEngine.Rendering.StencilOp operation, UnityEngine.Rendering.CompareFunction compareFunction, UnityEngine.Rendering.ColorWriteMask colorWriteMask, int readMask, int writeMask);
    // 0x06000486  slot 65535  RVA 0x0480EC7C
    public static void Remove(UnityEngine.Material customMat);
    // 0x06000487  slot 65535  RVA 0x0480EE78
    public static void ClearAll();
    // 0x06000488  slot 65535  RVA 0x0480EFC0
    private static void .cctor();
  }
}

namespace UnityEngine.UI
{
  // token 0x02000071
  public class Text : UnityEngine.UI.MaskableGraphic
  {
    // 0x0400023D
    UnityEngine.UI.FontData m_FontData;
    // 0x0400023E
    string m_Text;
    // 0x0400023F
    UnityEngine.TextGenerator m_TextCache;
    // 0x04000240
    UnityEngine.TextGenerator m_TextCacheForLayout;
    // 0x04000241
    UnityEngine.Material s_DefaultText;
    // 0x04000242
    bool m_DisableFontTextureRebuiltCallback;
    // 0x04000243
    System.Func<string, string> extendRichTextHandler;
    // 0x04000244
    int sourceChFontId;
    // 0x04000245
    string m_textForGenerator;
    // 0x04000246
    UnityEngine.UIVertex[] m_TempVerts;
    // 0x0600048A  slot 65535  RVA 0x0480F048
    protected void .ctor();
    // 0x0600048B  slot 65535  RVA 0x0480F0E4
    public UnityEngine.TextGenerator get_cachedTextGenerator();
    // 0x0600048C  slot 65535  RVA 0x0480F27C
    public UnityEngine.TextGenerator get_cachedTextGeneratorForLayout();
    // 0x0600048D  slot 35  RVA 0x0480F2E4
    public virtual UnityEngine.Texture get_mainTexture();
    // 0x0600048E  slot 65535  RVA 0x0480F4E0
    public void FontTextureChanged();
    // 0x0600048F  slot 65535  RVA 0x0480F4C4
    public UnityEngine.Font get_font();
    // 0x06000490  slot 65535  RVA 0x0480F608
    public void set_font(UnityEngine.Font value);
    // 0x06000491  slot 65535  RVA 0x0480F1A0
    protected string get_TextForGenerator();
    // 0x06000492  slot 65535  RVA 0x0480F760
    public void ForceRefreshTextForGenerator();
    // 0x06000493  slot 74  RVA 0x0480FBD8
    public virtual string get_text();
    // 0x06000494  slot 75  RVA 0x0480FBE0
    public virtual void set_text(string value);
    // 0x06000495  slot 65535  RVA 0x0480F744
    public bool get_supportRichText();
    // 0x06000496  slot 65535  RVA 0x0480FD60
    public void set_supportRichText(bool value);
    // 0x06000497  slot 65535  RVA 0x0480FDD0
    public bool get_resizeTextForBestFit();
    // 0x06000498  slot 65535  RVA 0x0480FDEC
    public void set_resizeTextForBestFit(bool value);
    // 0x06000499  slot 65535  RVA 0x0480F874
    public bool get_useCustomBestFit();
    // 0x0600049A  slot 65535  RVA 0x0480FE5C
    public void set_useCustomBestFit(bool value);
    // 0x0600049B  slot 65535  RVA 0x0480FEDC
    public static string CutUGUIRichText(string text);
    // 0x0600049C  slot 65535  RVA 0x0480F890
    protected void _CalculateFontSize();
    // 0x0600049D  slot 65535  RVA 0x0480FFF8
    public int get_resizeTextMinSize();
    // 0x0600049E  slot 65535  RVA 0x04810094
    public void set_resizeTextMinSize(int value);
    // 0x0600049F  slot 65535  RVA 0x04810014
    public int get_resizeTextMaxSize();
    // 0x060004A0  slot 65535  RVA 0x048100F8
    public void set_resizeTextMaxSize(int value);
    // 0x060004A1  slot 65535  RVA 0x0481015C
    public UnityEngine.TextAnchor get_alignment();
    // 0x060004A2  slot 65535  RVA 0x04810178
    public void set_alignment(UnityEngine.TextAnchor value);
    // 0x060004A3  slot 65535  RVA 0x048101DC
    public bool get_alignByGeometry();
    // 0x060004A4  slot 65535  RVA 0x048101F8
    public void set_alignByGeometry(bool value);
    // 0x060004A5  slot 65535  RVA 0x0481023C
    public int get_fontSize();
    // 0x060004A6  slot 65535  RVA 0x04810030
    public void set_fontSize(int value);
    // 0x060004A7  slot 65535  RVA 0x04810258
    public UnityEngine.HorizontalWrapMode get_horizontalOverflow();
    // 0x060004A8  slot 65535  RVA 0x04810274
    public void set_horizontalOverflow(UnityEngine.HorizontalWrapMode value);
    // 0x060004A9  slot 65535  RVA 0x048102D8
    public UnityEngine.VerticalWrapMode get_verticalOverflow();
    // 0x060004AA  slot 65535  RVA 0x048102F4
    public void set_verticalOverflow(UnityEngine.VerticalWrapMode value);
    // 0x060004AB  slot 65535  RVA 0x0480FFDC
    public float get_lineSpacing();
    // 0x060004AC  slot 65535  RVA 0x04810358
    public void set_lineSpacing(float value);
    // 0x060004AD  slot 65535  RVA 0x048103BC
    public UnityEngine.FontStyle get_fontStyle();
    // 0x060004AE  slot 65535  RVA 0x048103D8
    public void set_fontStyle(UnityEngine.FontStyle value);
    // 0x060004AF  slot 65535  RVA 0x0481043C
    public float get_pixelsPerUnit();
    // 0x060004B0  slot 5  RVA 0x048105A4
    protected virtual void OnEnable();
    // 0x060004B1  slot 7  RVA 0x0481062C
    protected virtual void OnDisable();
    // 0x060004B2  slot 10  RVA 0x048106A0
    protected virtual void OnRectTransformDimensionsChange();
    // 0x060004B3  slot 41  RVA 0x048106C4
    protected virtual void UpdateGeometry();
    // 0x060004B4  slot 65535  RVA 0x04810758
    internal void AssignDefaultFont();
    // 0x060004B5  slot 65535  RVA 0x048107C4
    public UnityEngine.TextGenerationSettings GetGenerationSettings(UnityEngine.Vector2 extents);
    // 0x060004B6  slot 65535  RVA 0x048109B4
    public static UnityEngine.Vector2 GetTextAnchorPivot(UnityEngine.TextAnchor anchor);
    // 0x060004B7  slot 44  RVA 0x048109F0
    protected virtual void OnPopulateMesh(UnityEngine.UI.VertexHelper toFill);
    // 0x060004B8  slot 76  RVA 0x048112BC
    public virtual void CalculateLayoutInputHorizontal();
    // 0x060004B9  slot 77  RVA 0x048112C0
    public virtual void CalculateLayoutInputVertical();
    // 0x060004BA  slot 78  RVA 0x048112C4
    public virtual float get_minWidth();
    // 0x060004BB  slot 79  RVA 0x048112CC
    public virtual float get_preferredWidth();
    // 0x060004BC  slot 80  RVA 0x04811388
    public virtual float get_flexibleWidth();
    // 0x060004BD  slot 81  RVA 0x04811390
    public virtual float get_minHeight();
    // 0x060004BE  slot 82  RVA 0x04811398
    public virtual float get_preferredHeight();
    // 0x060004BF  slot 83  RVA 0x04811470
    public virtual float get_flexibleHeight();
    // 0x060004C0  slot 84  RVA 0x04811478
    public virtual int get_layoutPriority();
    // 0x060004C1  slot 65535  RVA 0x04811480
    private static void .cctor();
    // 0x17000136
    public T cachedTextGenerator { get; set; }
    // 0x17000137
    public T cachedTextGeneratorForLayout { get; set; }
    // 0x17000138
    public T mainTexture { get; set; }
    // 0x17000139
    public T font { get; set; }
    // 0x1700013A
    public T TextForGenerator { get; set; }
    // 0x1700013B
    public T text { get; set; }
    // 0x1700013C
    public T supportRichText { get; set; }
    // 0x1700013D
    public ArrayType resizeTextForBestFit { get; set; }
    // 0x1700013E
    public ReturnType useCustomBestFit { get; set; }
    // 0x1700013F
    public FieldType resizeTextMinSize { get; set; }
    // 0x17000140
    public ReturnType resizeTextMaxSize { get; set; }
    // 0x17000141
    public ReturnType alignment { get; set; }
    // 0x17000142
    public ReturnType alignByGeometry { get; set; }
    // 0x17000143
    public T fontSize { get; set; }
    // 0x17000144
    public FieldType horizontalOverflow { get; set; }
    // 0x17000145
    public FieldType verticalOverflow { get; set; }
    // 0x17000146
    public U lineSpacing { get; set; }
    // 0x17000147
    public T fontStyle { get; set; }
    // 0x17000148
    public T pixelsPerUnit { get; set; }
    // 0x17000149
    public T minWidth { get; set; }
    // 0x1700014A
    public T preferredWidth { get; set; }
    // 0x1700014B
    public T flexibleWidth { get; set; }
    // 0x1700014C
    public T minHeight { get; set; }
    // 0x1700014D
    public T preferredHeight { get; set; }
    // 0x1700014E
    public T flexibleHeight { get; set; }
    // 0x1700014F
    public T layoutPriority { get; set; }
  }
}

  // token 0x02000073
  public sealed enum ToggleTransition
  {
    // 0x0400024C
    int value__;
    // 0x0400024D
    ToggleTransition None;
    // 0x0400024E
    ToggleTransition Fade;
  }

  // token 0x02000074
  public class ToggleEvent : UnityEngine.Events.UnityEvent<bool>
  {
    // 0x060004D7  slot 65535  RVA 0x04811780
    public void .ctor();
  }

namespace UnityEngine.UI
{
  // token 0x02000072
  public class Toggle : UnityEngine.UI.Selectable
  {
    // 0x04000247
    ToggleTransition toggleTransition;
    // 0x04000248
    UnityEngine.UI.Graphic graphic;
    // 0x04000249
    UnityEngine.UI.ToggleGroup m_Group;
    // 0x0400024A
    ToggleEvent onValueChanged;
    // 0x0400024B
    bool m_IsOn;
    // 0x060004C2  slot 65535  RVA 0x04811484
    public UnityEngine.UI.ToggleGroup get_group();
    // 0x060004C3  slot 65535  RVA 0x0481148C
    public void set_group(UnityEngine.UI.ToggleGroup value);
    // 0x060004C4  slot 65535  RVA 0x048116EC
    protected void .ctor();
    // 0x060004C5  slot 46  RVA 0x048117CC
    public virtual void Rebuild(UnityEngine.UI.CanvasUpdate executing);
    // 0x060004C6  slot 47  RVA 0x048117D0
    public virtual void LayoutComplete();
    // 0x060004C7  slot 48  RVA 0x048117D4
    public virtual void GraphicUpdateComplete();
    // 0x060004C8  slot 8  RVA 0x048117D8
    protected virtual void OnDestroy();
    // 0x060004C9  slot 5  RVA 0x04811C38
    protected virtual void OnEnable();
    // 0x060004CA  slot 7  RVA 0x04811C74
    protected virtual void OnDisable();
    // 0x060004CB  slot 13  RVA 0x04811CA4
    protected virtual void OnDidApplyAnimationProperties();
    // 0x060004CC  slot 65535  RVA 0x048114B8
    private void SetToggleGroup(UnityEngine.UI.ToggleGroup newGroup, bool setMemberValue);
    // 0x060004CD  slot 65535  RVA 0x0481218C
    public bool get_isOn();
    // 0x060004CE  slot 65535  RVA 0x04812194
    public void set_isOn(bool value);
    // 0x060004CF  slot 65535  RVA 0x048121A0
    public void SetIsOnWithoutNotify(bool value);
    // 0x060004D0  slot 65535  RVA 0x04811D80
    private void Set(bool value, bool sendCallback);
    // 0x060004D1  slot 65535  RVA 0x0481161C
    private void PlayEffect(bool instant);
    // 0x060004D2  slot 6  RVA 0x04812314
    protected virtual void Start();
    // 0x060004D3  slot 65535  RVA 0x0481231C
    private void InternalToggle();
    // 0x060004D4  slot 49  RVA 0x04812380
    public virtual void OnPointerClick(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060004D5  slot 50  RVA 0x048123A0
    public virtual void OnSubmit(UnityEngine.EventSystems.BaseEventData eventData);
    // 0x060004D6  slot 42  RVA 0x048123A4
    private virtual sealed UnityEngine.Transform UnityEngine.UI.ICanvasElement.get_transform();
    // 0x17000150
    public T group { get; set; }
    // 0x17000151
    public T isOn { get; set; }
  }
}

  // token 0x02000076
  private sealed class <>c
  {
    // 0x04000251
    <>c <>9;
    // 0x04000252
    System.Predicate<UnityEngine.UI.Toggle> <>9__13_0;
    // 0x04000253
    System.Func<UnityEngine.UI.Toggle, bool> <>9__14_0;
    // 0x060004E6  slot 65535  RVA 0x04818CB4
    private static void .cctor();
    // 0x060004E7  slot 65535  RVA 0x04818D14
    public void .ctor();
    // 0x060004E8  slot 65535  RVA 0x04818D1C
    internal bool <AnyTogglesOn>b__13_0(UnityEngine.UI.Toggle x);
    // 0x060004E9  slot 65535  RVA 0x04818D34
    internal bool <ActiveToggles>b__14_0(UnityEngine.UI.Toggle x);
  }

namespace UnityEngine.UI
{
  // token 0x02000075
  public class ToggleGroup : UnityEngine.EventSystems.UIBehaviour
  {
    // 0x0400024F
    bool m_AllowSwitchOff;
    // 0x04000250
    System.Collections.Generic.List<UnityEngine.UI.Toggle> m_Toggles;
    // 0x060004D8  slot 65535  RVA 0x048123AC
    public bool get_allowSwitchOff();
    // 0x060004D9  slot 65535  RVA 0x048123B4
    public void set_allowSwitchOff(bool value);
    // 0x060004DA  slot 65535  RVA 0x048123C0
    protected void .ctor();
    // 0x060004DB  slot 6  RVA 0x04812440
    protected virtual void Start();
    // 0x060004DC  slot 5  RVA 0x04812448
    protected virtual void OnEnable();
    // 0x060004DD  slot 65535  RVA 0x04812450
    private void ValidateToggleIsInGroup(UnityEngine.UI.Toggle toggle);
    // 0x060004DE  slot 65535  RVA 0x0481204C
    public void NotifyToggleOn(UnityEngine.UI.Toggle toggle, bool sendCallback);
    // 0x060004DF  slot 65535  RVA 0x04811F0C
    public void UnregisterToggle(UnityEngine.UI.Toggle toggle);
    // 0x060004E0  slot 65535  RVA 0x04811FAC
    public void RegisterToggle(UnityEngine.UI.Toggle toggle);
    // 0x060004E1  slot 65535  RVA 0x04811864
    public void EnsureValidState();
    // 0x060004E2  slot 65535  RVA 0x048121AC
    public bool AnyTogglesOn();
    // 0x060004E3  slot 65535  RVA 0x048125AC
    public System.Collections.Generic.IEnumerable<UnityEngine.UI.Toggle> ActiveToggles();
    // 0x060004E4  slot 65535  RVA 0x048126C8
    public UnityEngine.UI.Toggle GetFirstActiveToggle();
    // 0x060004E5  slot 65535  RVA 0x04812750
    public void SetAllTogglesOff(bool sendCallback);
    // 0x17000152
    public T allowSwitchOff { get; set; }
  }
}

namespace UnityEngine.UI
{
  // token 0x02000077
  internal sealed interface ListPool`1
  {
    // 0x04000254
    UnityEngine.UI.ObjectPool<System.Collections.Generic.List<T>> s_ListPool;
    // 0x060004EA  slot 65535  no body
    private static void Clear(System.Collections.Generic.List<T> l);
    // 0x060004EB  slot 65535  no body
    public static System.Collections.Generic.List<T> Get();
    // 0x060004EC  slot 65535  no body
    public static void Release(System.Collections.Generic.List<T> toRelease);
    // 0x060004ED  slot 65535  no body
    private static void .cctor();
  }
}

namespace UnityEngine.UI
{
  // token 0x02000078
  internal class ObjectPool`1
  {
    // 0x04000255
    System.Collections.Generic.Stack<T> m_Stack;
    // 0x04000256
    UnityEngine.Events.UnityAction<T> m_ActionOnGet;
    // 0x04000257
    UnityEngine.Events.UnityAction<T> m_ActionOnRelease;
    // 0x04000258
    int <countAll>k__BackingField;
    // 0x060004EE  slot 65535  no body
    public int get_countAll();
    // 0x060004EF  slot 65535  no body
    private void set_countAll(int value);
    // 0x060004F0  slot 65535  no body
    public int get_countActive();
    // 0x060004F1  slot 65535  no body
    public int get_countInactive();
    // 0x060004F2  slot 65535  no body
    public void .ctor(UnityEngine.Events.UnityAction<T> actionOnGet, UnityEngine.Events.UnityAction<T> actionOnRelease);
    // 0x060004F3  slot 65535  no body
    public T Get();
    // 0x060004F4  slot 65535  no body
    public void Release(T element);
    // 0x17000153
    public T countAll { get; set; }
    // 0x17000154
    public T countActive { get; set; }
    // 0x17000155
    public T countInactive { get; set; }
  }
}

  // token 0x0200007A
  public sealed class Raycast3DCallback : System.MulticastDelegate
  {
    // 0x060004F8  slot 65535  RVA 0x04817FF4
    public void .ctor(object object, System.IntPtr method);
    // 0x060004F9  slot 13  RVA 0x04818054
    public virtual bool Invoke(UnityEngine.Ray r, UnityEngine.RaycastHit hit, float f, int i);
    // 0x060004FA  slot 14  RVA 0x048183B0
    public virtual System.IAsyncResult BeginInvoke(UnityEngine.Ray r, UnityEngine.RaycastHit hit, float f, int i, System.AsyncCallback callback, object object);
    // 0x060004FB  slot 15  RVA 0x048184C4
    public virtual bool EndInvoke(UnityEngine.RaycastHit hit, System.IAsyncResult result);
  }

  // token 0x0200007B
  public sealed class RaycastAllCallback : System.MulticastDelegate
  {
    // 0x060004FC  slot 65535  RVA 0x048184FC
    public void .ctor(object object, System.IntPtr method);
    // 0x060004FD  slot 13  RVA 0x0481855C
    public virtual UnityEngine.RaycastHit[] Invoke(UnityEngine.Ray r, float f, int i);
    // 0x060004FE  slot 14  RVA 0x0481889C
    public virtual System.IAsyncResult BeginInvoke(UnityEngine.Ray r, float f, int i, System.AsyncCallback callback, object object);
    // 0x060004FF  slot 15  RVA 0x04818984
    public virtual UnityEngine.RaycastHit[] EndInvoke(System.IAsyncResult result);
  }

  // token 0x0200007C
  public sealed class GetRaycastNonAllocCallback : System.MulticastDelegate
  {
    // 0x06000500  slot 65535  RVA 0x04817668
    public void .ctor(object object, System.IntPtr method);
    // 0x06000501  slot 13  RVA 0x048176C8
    public virtual int Invoke(UnityEngine.Ray r, UnityEngine.RaycastHit[] results, float f, int i);
    // 0x06000502  slot 14  RVA 0x04817A20
    public virtual System.IAsyncResult BeginInvoke(UnityEngine.Ray r, UnityEngine.RaycastHit[] results, float f, int i, System.AsyncCallback callback, object object);
    // 0x06000503  slot 15  RVA 0x04817B0C
    public virtual int EndInvoke(System.IAsyncResult result);
  }

  // token 0x0200007D
  public sealed class Raycast2DCallback : System.MulticastDelegate
  {
    // 0x06000504  slot 65535  RVA 0x04817B38
    public void .ctor(object object, System.IntPtr method);
    // 0x06000505  slot 13  RVA 0x04817B98
    public virtual UnityEngine.RaycastHit2D Invoke(UnityEngine.Vector2 p1, UnityEngine.Vector2 p2, float f, int i);
    // 0x06000506  slot 14  RVA 0x04817EB8
    public virtual System.IAsyncResult BeginInvoke(UnityEngine.Vector2 p1, UnityEngine.Vector2 p2, float f, int i, System.AsyncCallback callback, object object);
    // 0x06000507  slot 15  RVA 0x04817FB0
    public virtual UnityEngine.RaycastHit2D EndInvoke(System.IAsyncResult result);
  }

  // token 0x0200007E
  public sealed class GetRayIntersectionAllCallback : System.MulticastDelegate
  {
    // 0x06000508  slot 65535  RVA 0x04816D04
    public void .ctor(object object, System.IntPtr method);
    // 0x06000509  slot 13  RVA 0x04816D64
    public virtual UnityEngine.RaycastHit2D[] Invoke(UnityEngine.Ray r, float f, int i);
    // 0x0600050A  slot 14  RVA 0x048170A4
    public virtual System.IAsyncResult BeginInvoke(UnityEngine.Ray r, float f, int i, System.AsyncCallback callback, object object);
    // 0x0600050B  slot 15  RVA 0x0481718C
    public virtual UnityEngine.RaycastHit2D[] EndInvoke(System.IAsyncResult result);
  }

  // token 0x0200007F
  public sealed class GetRayIntersectionAllNonAllocCallback : System.MulticastDelegate
  {
    // 0x0600050C  slot 65535  RVA 0x04817198
    public void .ctor(object object, System.IntPtr method);
    // 0x0600050D  slot 13  RVA 0x048171F8
    public virtual int Invoke(UnityEngine.Ray r, UnityEngine.RaycastHit2D[] results, float f, int i);
    // 0x0600050E  slot 14  RVA 0x04817550
    public virtual System.IAsyncResult BeginInvoke(UnityEngine.Ray r, UnityEngine.RaycastHit2D[] results, float f, int i, System.AsyncCallback callback, object object);
    // 0x0600050F  slot 15  RVA 0x0481763C
    public virtual int EndInvoke(System.IAsyncResult result);
  }

namespace UnityEngine.UI
{
  // token 0x02000079
  internal class ReflectionMethodsCache
  {
    // 0x04000259
    Raycast3DCallback raycast3D;
    // 0x0400025A
    RaycastAllCallback raycast3DAll;
    // 0x0400025B
    GetRaycastNonAllocCallback getRaycastNonAlloc;
    // 0x0400025C
    Raycast2DCallback raycast2D;
    // 0x0400025D
    GetRayIntersectionAllCallback getRayIntersectionAll;
    // 0x0400025E
    GetRayIntersectionAllNonAllocCallback getRayIntersectionAllNonAlloc;
    // 0x0400025F
    UnityEngine.UI.ReflectionMethodsCache s_ReflectionMethodsCache;
    // 0x060004F5  slot 65535  RVA 0x03F22348
    public void .ctor();
    // 0x060004F6  slot 65535  RVA 0x03F1D8CC
    public static UnityEngine.UI.ReflectionMethodsCache get_Singleton();
    // 0x060004F7  slot 65535  RVA 0x03F22F74
    private static void .cctor();
    // 0x17000156
    public T Singleton { get; set; }
  }
}

namespace UnityEngine.UI
{
  // token 0x02000080
  public class VertexHelper
  {
    // 0x04000260
    System.Collections.Generic.List<UnityEngine.Vector3> m_Positions;
    // 0x04000261
    System.Collections.Generic.List<UnityEngine.Color32> m_Colors;
    // 0x04000262
    System.Collections.Generic.List<UnityEngine.Vector4> m_Uv0S;
    // 0x04000263
    System.Collections.Generic.List<UnityEngine.Vector4> m_Uv1S;
    // 0x04000264
    System.Collections.Generic.List<UnityEngine.Vector4> m_Uv2S;
    // 0x04000265
    System.Collections.Generic.List<UnityEngine.Vector4> m_Uv3S;
    // 0x04000266
    System.Collections.Generic.List<UnityEngine.Vector3> m_Normals;
    // 0x04000267
    System.Collections.Generic.List<UnityEngine.Vector4> m_Tangents;
    // 0x04000268
    System.Collections.Generic.List<int> m_Indices;
    // 0x04000269
    UnityEngine.Vector4 s_DefaultTangent;
    // 0x0400026A
    UnityEngine.Vector3 s_DefaultNormal;
    // 0x0400026B
    bool m_ListsInitalized;
    // 0x06000510  slot 65535  RVA 0x048137E8
    public void .ctor();
    // 0x06000511  slot 65535  RVA 0x048137F0
    public void .ctor(UnityEngine.Mesh m);
    // 0x06000512  slot 65535  RVA 0x04813A30
    private void InitializeListIfRequired();
    // 0x06000513  slot 4  RVA 0x04813BE4
    public virtual sealed void Dispose();
    // 0x06000514  slot 65535  RVA 0x04811068
    public void Clear();
    // 0x06000515  slot 65535  RVA 0x04813DBC
    public int get_currentVertCount();
    // 0x06000516  slot 65535  RVA 0x04813E0C
    public int get_currentIndexCount();
    // 0x06000517  slot 65535  RVA 0x04813E5C
    public void PopulateUIVertex(UnityEngine.UIVertex vertex, int i);
    // 0x06000518  slot 65535  RVA 0x04814050
    public void SetUIVertex(UnityEngine.UIVertex vertex, int i);
    // 0x06000519  slot 65535  RVA 0x048141B8
    public void FillMesh(UnityEngine.Mesh mesh);
    // 0x0600051A  slot 65535  RVA 0x04814324
    public void AddVert(UnityEngine.Vector3 position, UnityEngine.Color32 color, UnityEngine.Vector4 uv0, UnityEngine.Vector4 uv1, UnityEngine.Vector4 uv2, UnityEngine.Vector4 uv3, UnityEngine.Vector3 normal, UnityEngine.Vector4 tangent);
    // 0x0600051B  slot 65535  RVA 0x04814530
    public void AddVert(UnityEngine.Vector3 position, UnityEngine.Color32 color, UnityEngine.Vector4 uv0, UnityEngine.Vector4 uv1, UnityEngine.Vector3 normal, UnityEngine.Vector4 tangent);
    // 0x0600051C  slot 65535  RVA 0x04814614
    public void AddVert(UnityEngine.Vector3 position, UnityEngine.Color32 color, UnityEngine.Vector4 uv0);
    // 0x0600051D  slot 65535  RVA 0x04814730
    public void AddVert(UnityEngine.UIVertex v);
    // 0x0600051E  slot 65535  RVA 0x048147C8
    public void AddTriangle(int idx0, int idx1, int idx2);
    // 0x0600051F  slot 65535  RVA 0x04811198
    public void AddUIVertexQuad(UnityEngine.UIVertex[] verts);
    // 0x06000520  slot 65535  RVA 0x0481486C
    public void AddUIVertexStream(System.Collections.Generic.List<UnityEngine.UIVertex> verts, System.Collections.Generic.List<int> indices);
    // 0x06000521  slot 65535  RVA 0x0481491C
    public void AddUIVertexTriangleStream(System.Collections.Generic.List<UnityEngine.UIVertex> verts);
    // 0x06000522  slot 65535  RVA 0x04814970
    public void GetUIVertexStream(System.Collections.Generic.List<UnityEngine.UIVertex> stream);
    // 0x06000523  slot 65535  RVA 0x048149C4
    private static void .cctor();
    // 0x17000157
    public T currentVertCount { get; set; }
    // 0x17000158
    public T currentIndexCount { get; set; }
  }
}

namespace UnityEngine.UI
{
  // token 0x02000081
  public interface BaseVertexEffect
  {
    // 0x06000524  slot 4  no body
    public virtual void ModifyVertices(System.Collections.Generic.List<UnityEngine.UIVertex> vertices);
    // 0x06000525  slot 65535  RVA 0x0328FB40
    protected void .ctor();
  }
}

namespace UnityEngine.UI
{
  // token 0x02000082
  public interface BaseMeshEffect : UnityEngine.EventSystems.UIBehaviour
  {
    // 0x0400026C
    UnityEngine.UI.Graphic m_Graphic;
    // 0x06000526  slot 65535  RVA 0x0328F230
    protected UnityEngine.UI.Graphic get_graphic();
    // 0x06000527  slot 5  RVA 0x0328F2D0
    protected virtual void OnEnable();
    // 0x06000528  slot 7  RVA 0x0328F384
    protected virtual void OnDisable();
    // 0x06000529  slot 13  RVA 0x0328F42C
    protected virtual void OnDidApplyAnimationProperties();
    // 0x0600052A  slot 19  RVA 0x0328F4D4
    public virtual void ModifyMesh(UnityEngine.Mesh mesh);
    // 0x0600052B  slot 20  no body
    public virtual void ModifyMesh(UnityEngine.UI.VertexHelper vh);
    // 0x0600052C  slot 65535  RVA 0x0328F64C
    protected void .ctor();
    // 0x17000159
    public T graphic { get; set; }
  }
}

namespace UnityEngine.UI
{
  // token 0x02000083
  public interface IVertexModifier
  {
    // 0x0600052D  slot 0  no body
    public virtual void ModifyVertices(System.Collections.Generic.List<UnityEngine.UIVertex> verts);
  }
}

namespace UnityEngine.UI
{
  // token 0x02000084
  public interface IMeshModifier
  {
    // 0x0600052E  slot 0  no body
    public virtual void ModifyMesh(UnityEngine.Mesh mesh);
    // 0x0600052F  slot 1  no body
    public virtual void ModifyMesh(UnityEngine.UI.VertexHelper verts);
  }
}

namespace UnityEngine.UI
{
  // token 0x02000085
  public class Outline : UnityEngine.UI.Shadow
  {
    // 0x06000530  slot 65535  RVA 0x03F1CA78
    protected void .ctor();
    // 0x06000531  slot 20  RVA 0x03F1CAE8
    public virtual void ModifyMesh(UnityEngine.UI.VertexHelper vh);
  }
}

namespace UnityEngine.UI
{
  // token 0x02000086
  public class PositionAsUV1 : UnityEngine.UI.BaseMeshEffect
  {
    // 0x06000532  slot 65535  RVA 0x03F20110
    protected void .ctor();
    // 0x06000533  slot 20  RVA 0x03F20118
    public virtual void ModifyMesh(UnityEngine.UI.VertexHelper vh);
  }
}

namespace UnityEngine.UI
{
  // token 0x02000087
  public class Shadow : UnityEngine.UI.BaseMeshEffect
  {
    // 0x0400026D
    UnityEngine.Color m_EffectColor;
    // 0x0400026E
    UnityEngine.Vector2 m_EffectDistance;
    // 0x0400026F
    bool m_UseGraphicAlpha;
    // 0x04000270
    float kMaxEffectDistance;
    // 0x06000534  slot 65535  RVA 0x03F1CA7C
    protected void .ctor();
    // 0x06000535  slot 65535  RVA 0x03F2A148
    public UnityEngine.Color get_effectColor();
    // 0x06000536  slot 65535  RVA 0x03F2A154
    public void set_effectColor(UnityEngine.Color value);
    // 0x06000537  slot 65535  RVA 0x03F2A234
    public UnityEngine.Vector2 get_effectDistance();
    // 0x06000538  slot 65535  RVA 0x03F2A23C
    public void set_effectDistance(UnityEngine.Vector2 value);
    // 0x06000539  slot 65535  RVA 0x03F2A354
    public bool get_useGraphicAlpha();
    // 0x0600053A  slot 65535  RVA 0x03F2A35C
    public void set_useGraphicAlpha(bool value);
    // 0x0600053B  slot 65535  RVA 0x03F1CD38
    protected void ApplyShadowZeroAlloc(System.Collections.Generic.List<UnityEngine.UIVertex> verts, UnityEngine.Color32 color, int start, int end, float x, float y);
    // 0x0600053C  slot 65535  RVA 0x03F2A424
    protected void ApplyShadow(System.Collections.Generic.List<UnityEngine.UIVertex> verts, UnityEngine.Color32 color, int start, int end, float x, float y);
    // 0x0600053D  slot 20  RVA 0x03F2A42C
    public virtual void ModifyMesh(UnityEngine.UI.VertexHelper vh);
    // 0x1700015A
    public T effectColor { get; set; }
    // 0x1700015B
    public T effectDistance { get; set; }
    // 0x1700015C
    public T useGraphicAlpha { get; set; }
  }
}

namespace UnityEngine.UI.Collections
{
  // token 0x02000088
  internal class IndexedSet`1
  {
    // 0x04000271
    System.Collections.Generic.List<T> m_List;
    // 0x04000272
    System.Collections.Generic.Dictionary<T, int> m_Dictionary;
    // 0x0600053E  slot 11  no body
    public virtual sealed void Add(T item);
    // 0x0600053F  slot 65535  no body
    public bool AddUnique(T item);
    // 0x06000540  slot 15  no body
    public virtual sealed bool Remove(T item);
    // 0x06000541  slot 16  no body
    public virtual sealed System.Collections.Generic.IEnumerator<T> GetEnumerator();
    // 0x06000542  slot 17  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x06000543  slot 12  no body
    public virtual sealed void Clear();
    // 0x06000544  slot 13  no body
    public virtual sealed bool Contains(T item);
    // 0x06000545  slot 14  no body
    public virtual sealed void CopyTo(T[] array, int arrayIndex);
    // 0x06000546  slot 9  no body
    public virtual sealed int get_Count();
    // 0x06000547  slot 10  no body
    public virtual sealed bool get_IsReadOnly();
    // 0x06000548  slot 6  no body
    public virtual sealed int IndexOf(T item);
    // 0x06000549  slot 7  no body
    public virtual sealed void Insert(int index, T item);
    // 0x0600054A  slot 8  no body
    public virtual sealed void RemoveAt(int index);
    // 0x0600054B  slot 4  no body
    public virtual sealed T get_Item(int index);
    // 0x0600054C  slot 5  no body
    public virtual sealed void set_Item(int index, T value);
    // 0x0600054D  slot 65535  no body
    public void RemoveAll(System.Predicate<T> match);
    // 0x0600054E  slot 65535  no body
    public void Sort(System.Comparison<T> sortLayoutFunction);
    // 0x0600054F  slot 65535  no body
    public void .ctor();
    // 0x1700015D
    public T Count { get; set; }
    // 0x1700015E
    public T IsReadOnly { get; set; }
    // 0x1700015F
    public ArrayType Item { get; set; }
  }
}

namespace UnityEngine.UI.CoroutineTween
{
  // token 0x02000089
  internal interface ITweenValue
  {
    // 0x06000550  slot 0  no body
    public virtual void TweenValue(float floatPercentage);
    // 0x06000551  slot 1  no body
    public virtual bool get_ignoreTimeScale();
    // 0x06000552  slot 2  no body
    public virtual float get_duration();
    // 0x06000553  slot 3  no body
    public virtual bool ValidTarget();
    // 0x17000160
    public T ignoreTimeScale { get; set; }
    // 0x17000161
    public T duration { get; set; }
  }
}

  // token 0x0200008B
  public sealed enum ColorTweenMode
  {
    // 0x04000279
    int value__;
    // 0x0400027A
    ColorTweenMode All;
    // 0x0400027B
    ColorTweenMode RGB;
    // 0x0400027C
    ColorTweenMode Alpha;
  }

  // token 0x0200008C
  public class ColorTweenCallback : UnityEngine.Events.UnityEvent<UnityEngine.Color>
  {
    // 0x06000563  slot 65535  RVA 0x04814C08
    public void .ctor();
  }

namespace UnityEngine.UI.CoroutineTween
{
  // token 0x0200008A
  internal sealed struct ColorTween
  {
    // 0x04000273
    ColorTweenCallback m_Target;
    // 0x04000274
    UnityEngine.Color m_StartColor;
    // 0x04000275
    UnityEngine.Color m_TargetColor;
    // 0x04000276
    ColorTweenMode m_TweenMode;
    // 0x04000277
    float m_Duration;
    // 0x04000278
    bool m_IgnoreTimeScale;
    // 0x06000554  slot 65535  RVA 0x03292880
    public UnityEngine.Color get_startColor();
    // 0x06000555  slot 65535  RVA 0x0329288C
    public void set_startColor(UnityEngine.Color value);
    // 0x06000556  slot 65535  RVA 0x03292898
    public UnityEngine.Color get_targetColor();
    // 0x06000557  slot 65535  RVA 0x032928A4
    public void set_targetColor(UnityEngine.Color value);
    // 0x06000558  slot 65535  RVA 0x032928B0
    public ColorTweenMode get_tweenMode();
    // 0x06000559  slot 65535  RVA 0x032928B8
    public void set_tweenMode(ColorTweenMode value);
    // 0x0600055A  slot 6  RVA 0x032928C0
    public virtual sealed float get_duration();
    // 0x0600055B  slot 65535  RVA 0x032928C8
    public void set_duration(float value);
    // 0x0600055C  slot 5  RVA 0x032928D0
    public virtual sealed bool get_ignoreTimeScale();
    // 0x0600055D  slot 65535  RVA 0x032928D8
    public void set_ignoreTimeScale(bool value);
    // 0x0600055E  slot 4  RVA 0x032928E4
    public virtual sealed void TweenValue(float floatPercentage);
    // 0x0600055F  slot 65535  RVA 0x032929B8
    public void AddOnChangedCallback(UnityEngine.Events.UnityAction<UnityEngine.Color> callback);
    // 0x06000560  slot 65535  RVA 0x03292A50
    public bool GetIgnoreTimescale();
    // 0x06000561  slot 65535  RVA 0x03292A58
    public float GetDuration();
    // 0x06000562  slot 7  RVA 0x032929A8
    public virtual sealed bool ValidTarget();
    // 0x17000162
    public T startColor { get; set; }
    // 0x17000163
    public T targetColor { get; set; }
    // 0x17000164
    public T tweenMode { get; set; }
    // 0x17000165
    public T duration { get; set; }
    // 0x17000166
    public T ignoreTimeScale { get; set; }
  }
}

  // token 0x0200008E
  public class FloatTweenCallback : UnityEngine.Events.UnityEvent<float>
  {
    // 0x06000571  slot 65535  RVA 0x04815310
    public void .ctor();
  }

namespace UnityEngine.UI.CoroutineTween
{
  // token 0x0200008D
  internal sealed struct FloatTween
  {
    // 0x0400027D
    FloatTweenCallback m_Target;
    // 0x0400027E
    float m_StartValue;
    // 0x0400027F
    float m_TargetValue;
    // 0x04000280
    float m_Duration;
    // 0x04000281
    bool m_IgnoreTimeScale;
    // 0x06000564  slot 65535  RVA 0x0329D454
    public float get_startValue();
    // 0x06000565  slot 65535  RVA 0x0329D45C
    public void set_startValue(float value);
    // 0x06000566  slot 65535  RVA 0x0329D464
    public float get_targetValue();
    // 0x06000567  slot 65535  RVA 0x0329D46C
    public void set_targetValue(float value);
    // 0x06000568  slot 6  RVA 0x0329D474
    public virtual sealed float get_duration();
    // 0x06000569  slot 65535  RVA 0x0329D47C
    public void set_duration(float value);
    // 0x0600056A  slot 5  RVA 0x0329D484
    public virtual sealed bool get_ignoreTimeScale();
    // 0x0600056B  slot 65535  RVA 0x0329D48C
    public void set_ignoreTimeScale(bool value);
    // 0x0600056C  slot 4  RVA 0x0329D498
    public virtual sealed void TweenValue(float floatPercentage);
    // 0x0600056D  slot 65535  RVA 0x03299960
    public void AddOnChangedCallback(UnityEngine.Events.UnityAction<float> callback);
    // 0x0600056E  slot 65535  RVA 0x0329D530
    public bool GetIgnoreTimescale();
    // 0x0600056F  slot 65535  RVA 0x0329D538
    public float GetDuration();
    // 0x06000570  slot 7  RVA 0x0329D520
    public virtual sealed bool ValidTarget();
    // 0x17000167
    public T startValue { get; set; }
    // 0x17000168
    public T targetValue { get; set; }
    // 0x17000169
    public T duration { get; set; }
    // 0x1700016A
    public T ignoreTimeScale { get; set; }
  }
}

  // token 0x02000090
  private sealed class <Start>d__2
  {
    // 0x04000284
    int <>1__state;
    // 0x04000285
    object <>2__current;
    // 0x04000286
    T tweenInfo;
    // 0x04000287
    float <elapsedTime>5__2;
    // 0x06000577  slot 65535  no body
    public void .ctor(int <>1__state);
    // 0x06000578  slot 5  no body
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000579  slot 6  no body
    private virtual sealed bool MoveNext();
    // 0x0600057A  slot 4  no body
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x0600057B  slot 8  no body
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x0600057C  slot 7  no body
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x1700016B
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x1700016C
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace UnityEngine.UI.CoroutineTween
{
  // token 0x0200008F
  internal class TweenRunner`1
  {
    // 0x04000282
    UnityEngine.MonoBehaviour m_CoroutineContainer;
    // 0x04000283
    System.Collections.IEnumerator m_Tween;
    // 0x06000572  slot 65535  no body
    private static System.Collections.IEnumerator Start(T tweenInfo);
    // 0x06000573  slot 65535  no body
    public void Init(UnityEngine.MonoBehaviour coroutineContainer);
    // 0x06000574  slot 65535  no body
    public void StartTween(T info);
    // 0x06000575  slot 65535  no body
    public void StopTween();
    // 0x06000576  slot 65535  no body
    public void .ctor();
  }
}

namespace UnityEngine.EventSystems
{
  // token 0x02000091
  public class AxisEventData : UnityEngine.EventSystems.BaseEventData
  {
    // 0x04000288
    UnityEngine.Vector2 <moveVector>k__BackingField;
    // 0x04000289
    UnityEngine.EventSystems.MoveDirection <moveDir>k__BackingField;
    // 0x0600057D  slot 65535  RVA 0x0328DE10
    public UnityEngine.Vector2 get_moveVector();
    // 0x0600057E  slot 65535  RVA 0x0328DE18
    public void set_moveVector(UnityEngine.Vector2 value);
    // 0x0600057F  slot 65535  RVA 0x0328DE20
    public UnityEngine.EventSystems.MoveDirection get_moveDir();
    // 0x06000580  slot 65535  RVA 0x0328DE28
    public void set_moveDir(UnityEngine.EventSystems.MoveDirection value);
    // 0x06000581  slot 65535  RVA 0x0328DE30
    public void .ctor(UnityEngine.EventSystems.EventSystem eventSystem);
    // 0x1700016D
    public T moveVector { get; set; }
    // 0x1700016E
    public T moveDir { get; set; }
  }
}

namespace UnityEngine.EventSystems
{
  // token 0x02000092
  public interface AbstractEventData
  {
    // 0x0400028A
    bool m_Used;
    // 0x06000582  slot 4  RVA 0x0328D3AC
    public virtual void Reset();
    // 0x06000583  slot 5  RVA 0x0328D3B4
    public virtual void Use();
    // 0x06000584  slot 6  RVA 0x0328D3C0
    public virtual bool get_used();
    // 0x06000585  slot 65535  RVA 0x0328D3C8
    protected void .ctor();
    // 0x1700016F
    public T used { get; set; }
  }
}

namespace UnityEngine.EventSystems
{
  // token 0x02000093
  public class BaseEventData : UnityEngine.EventSystems.AbstractEventData
  {
    // 0x0400028B
    UnityEngine.EventSystems.EventSystem m_EventSystem;
    // 0x06000586  slot 65535  RVA 0x0328DE70
    public void .ctor(UnityEngine.EventSystems.EventSystem eventSystem);
    // 0x06000587  slot 65535  RVA 0x0328DE9C
    public UnityEngine.EventSystems.BaseInputModule get_currentInputModule();
    // 0x06000588  slot 65535  RVA 0x0328DEB8
    public UnityEngine.GameObject get_selectedObject();
    // 0x06000589  slot 65535  RVA 0x0328DED4
    public void set_selectedObject(UnityEngine.GameObject value);
    // 0x17000170
    public T currentInputModule { get; set; }
    // 0x17000171
    public T selectedObject { get; set; }
  }
}

  // token 0x02000095
  public sealed enum InputButton
  {
    // 0x040002A2
    int value__;
    // 0x040002A3
    InputButton Left;
    // 0x040002A4
    InputButton Right;
    // 0x040002A5
    InputButton Middle;
  }

  // token 0x02000096
  public sealed enum FramePressState
  {
    // 0x040002A6
    int value__;
    // 0x040002A7
    FramePressState Pressed;
    // 0x040002A8
    FramePressState Released;
    // 0x040002A9
    FramePressState PressedAndReleased;
    // 0x040002AA
    FramePressState NotChanged;
  }

namespace UnityEngine.EventSystems
{
  // token 0x02000094
  public class PointerEventData : UnityEngine.EventSystems.BaseEventData
  {
    // 0x0400028C
    UnityEngine.GameObject <pointerEnter>k__BackingField;
    // 0x0400028D
    UnityEngine.GameObject m_PointerPress;
    // 0x0400028E
    UnityEngine.GameObject <lastPress>k__BackingField;
    // 0x0400028F
    UnityEngine.GameObject <rawPointerPress>k__BackingField;
    // 0x04000290
    UnityEngine.GameObject <pointerDrag>k__BackingField;
    // 0x04000291
    UnityEngine.GameObject <pointerClick>k__BackingField;
    // 0x04000292
    UnityEngine.EventSystems.RaycastResult <pointerCurrentRaycast>k__BackingField;
    // 0x04000293
    UnityEngine.EventSystems.RaycastResult <pointerPressRaycast>k__BackingField;
    // 0x04000294
    System.Collections.Generic.List<UnityEngine.GameObject> hovered;
    // 0x04000295
    bool <eligibleForClick>k__BackingField;
    // 0x04000296
    int <pointerId>k__BackingField;
    // 0x04000297
    UnityEngine.Vector2 <position>k__BackingField;
    // 0x04000298
    UnityEngine.Vector2 <delta>k__BackingField;
    // 0x04000299
    UnityEngine.Vector2 <pressPosition>k__BackingField;
    // 0x0400029A
    UnityEngine.Vector3 <worldPosition>k__BackingField;
    // 0x0400029B
    UnityEngine.Vector3 <worldNormal>k__BackingField;
    // 0x0400029C
    float <clickTime>k__BackingField;
    // 0x0400029D
    int <clickCount>k__BackingField;
    // 0x0400029E
    UnityEngine.Vector2 <scrollDelta>k__BackingField;
    // 0x0400029F
    bool <useDragThreshold>k__BackingField;
    // 0x040002A0
    bool <dragging>k__BackingField;
    // 0x040002A1
    InputButton <button>k__BackingField;
    // 0x0600058A  slot 65535  RVA 0x03F1DFD8
    public UnityEngine.GameObject get_pointerEnter();
    // 0x0600058B  slot 65535  RVA 0x03F1DFE0
    public void set_pointerEnter(UnityEngine.GameObject value);
    // 0x0600058C  slot 65535  RVA 0x03F1DFE8
    public UnityEngine.GameObject get_lastPress();
    // 0x0600058D  slot 65535  RVA 0x03F1DFF0
    private void set_lastPress(UnityEngine.GameObject value);
    // 0x0600058E  slot 65535  RVA 0x03F1DFF8
    public UnityEngine.GameObject get_rawPointerPress();
    // 0x0600058F  slot 65535  RVA 0x03F1E000
    public void set_rawPointerPress(UnityEngine.GameObject value);
    // 0x06000590  slot 65535  RVA 0x03F1E008
    public UnityEngine.GameObject get_pointerDrag();
    // 0x06000591  slot 65535  RVA 0x03F1E010
    public void set_pointerDrag(UnityEngine.GameObject value);
    // 0x06000592  slot 65535  RVA 0x03F1E018
    public UnityEngine.GameObject get_pointerClick();
    // 0x06000593  slot 65535  RVA 0x03F1E020
    public void set_pointerClick(UnityEngine.GameObject value);
    // 0x06000594  slot 65535  RVA 0x03F1E028
    public UnityEngine.EventSystems.RaycastResult get_pointerCurrentRaycast();
    // 0x06000595  slot 65535  RVA 0x03F1E038
    public void set_pointerCurrentRaycast(UnityEngine.EventSystems.RaycastResult value);
    // 0x06000596  slot 65535  RVA 0x03F1E054
    public UnityEngine.EventSystems.RaycastResult get_pointerPressRaycast();
    // 0x06000597  slot 65535  RVA 0x03F1E064
    public void set_pointerPressRaycast(UnityEngine.EventSystems.RaycastResult value);
    // 0x06000598  slot 65535  RVA 0x03F1E080
    public bool get_eligibleForClick();
    // 0x06000599  slot 65535  RVA 0x03F1E088
    public void set_eligibleForClick(bool value);
    // 0x0600059A  slot 65535  RVA 0x03F1E094
    public int get_pointerId();
    // 0x0600059B  slot 65535  RVA 0x03F1E09C
    public void set_pointerId(int value);
    // 0x0600059C  slot 65535  RVA 0x03F1E0A4
    public UnityEngine.Vector2 get_position();
    // 0x0600059D  slot 65535  RVA 0x03F1E0AC
    public void set_position(UnityEngine.Vector2 value);
    // 0x0600059E  slot 65535  RVA 0x03F1E0B4
    public UnityEngine.Vector2 get_delta();
    // 0x0600059F  slot 65535  RVA 0x03F1E0BC
    public void set_delta(UnityEngine.Vector2 value);
    // 0x060005A0  slot 65535  RVA 0x03F1E0C4
    public UnityEngine.Vector2 get_pressPosition();
    // 0x060005A1  slot 65535  RVA 0x03F1E0D0
    public void set_pressPosition(UnityEngine.Vector2 value);
    // 0x060005A2  slot 65535  RVA 0x03F1E0DC
    public UnityEngine.Vector3 get_worldPosition();
    // 0x060005A3  slot 65535  RVA 0x03F1E0EC
    public void set_worldPosition(UnityEngine.Vector3 value);
    // 0x060005A4  slot 65535  RVA 0x03F1E0FC
    public UnityEngine.Vector3 get_worldNormal();
    // 0x060005A5  slot 65535  RVA 0x03F1E10C
    public void set_worldNormal(UnityEngine.Vector3 value);
    // 0x060005A6  slot 65535  RVA 0x03F1E11C
    public float get_clickTime();
    // 0x060005A7  slot 65535  RVA 0x03F1E124
    public void set_clickTime(float value);
    // 0x060005A8  slot 65535  RVA 0x03F1E12C
    public int get_clickCount();
    // 0x060005A9  slot 65535  RVA 0x03F1E134
    public void set_clickCount(int value);
    // 0x060005AA  slot 65535  RVA 0x03F1E13C
    public UnityEngine.Vector2 get_scrollDelta();
    // 0x060005AB  slot 65535  RVA 0x03F1E148
    public void set_scrollDelta(UnityEngine.Vector2 value);
    // 0x060005AC  slot 65535  RVA 0x03F1E154
    public bool get_useDragThreshold();
    // 0x060005AD  slot 65535  RVA 0x03F1E15C
    public void set_useDragThreshold(bool value);
    // 0x060005AE  slot 65535  RVA 0x03F1E168
    public bool get_dragging();
    // 0x060005AF  slot 65535  RVA 0x03F1E170
    public void set_dragging(bool value);
    // 0x060005B0  slot 65535  RVA 0x03F1E17C
    public InputButton get_button();
    // 0x060005B1  slot 65535  RVA 0x03F1E184
    public void set_button(InputButton value);
    // 0x060005B2  slot 65535  RVA 0x03F1E18C
    public void .ctor(UnityEngine.EventSystems.EventSystem eventSystem);
    // 0x060005B3  slot 65535  RVA 0x03F1E26C
    public bool IsPointerMoving();
    // 0x060005B4  slot 65535  RVA 0x03F1E2A0
    public bool IsScrolling();
    // 0x060005B5  slot 65535  RVA 0x03F1E2D4
    public UnityEngine.Camera get_enterEventCamera();
    // 0x060005B6  slot 65535  RVA 0x03F1E370
    public UnityEngine.Camera get_pressEventCamera();
    // 0x060005B7  slot 65535  RVA 0x03F1E40C
    public UnityEngine.GameObject get_pointerPress();
    // 0x060005B8  slot 65535  RVA 0x03F1E414
    public void set_pointerPress(UnityEngine.GameObject value);
    // 0x060005B9  slot 3  RVA 0x03F1E49C
    public virtual string ToString();
    // 0x17000172
    public T pointerEnter { get; set; }
    // 0x17000173
    public T lastPress { get; set; }
    // 0x17000174
    public T rawPointerPress { get; set; }
    // 0x17000175
    public T pointerDrag { get; set; }
    // 0x17000176
    public T pointerClick { get; set; }
    // 0x17000177
    public T pointerCurrentRaycast { get; set; }
    // 0x17000178
    public TProcessor pointerPressRaycast { get; set; }
    // 0x17000179
    public FieldType eligibleForClick { get; set; }
    // 0x1700017A
    public ReturnType pointerId { get; set; }
    // 0x1700017B
    public FieldType position { get; set; }
    // 0x1700017C
    public FieldType delta { get; set; }
    // 0x1700017D
    public ReturnType pressPosition { get; set; }
    // 0x1700017E
    public ReturnType worldPosition { get; set; }
    // 0x1700017F
    public T worldNormal { get; set; }
    // 0x17000180
    public FieldType clickTime { get; set; }
    // 0x17000181
    public FieldType clickCount { get; set; }
    // 0x17000182
    public T scrollDelta { get; set; }
    // 0x17000183
    public T useDragThreshold { get; set; }
    // 0x17000184
    public T dragging { get; set; }
    // 0x17000185
    public T button { get; set; }
    // 0x17000186
    public T enterEventCamera { get; set; }
    // 0x17000187
    public T pressEventCamera { get; set; }
    // 0x17000188
    public T pointerPress { get; set; }
  }
}

namespace UnityEngine.EventSystems
{
  // token 0x02000097
  public sealed enum EventHandle
  {
    // 0x040002AB
    int value__;
    // 0x040002AC
    UnityEngine.EventSystems.EventHandle Unused;
    // 0x040002AD
    UnityEngine.EventSystems.EventHandle Used;
  }
}

namespace UnityEngine.EventSystems
{
  // token 0x02000098
  public interface IEventSystemHandler
  {
  }
}

namespace UnityEngine.EventSystems
{
  // token 0x02000099
  public interface IPointerEnterHandler
  {
    // 0x060005BA  slot 0  no body
    public virtual void OnPointerEnter(UnityEngine.EventSystems.PointerEventData eventData);
  }
}

namespace UnityEngine.EventSystems
{
  // token 0x0200009A
  public interface IPointerExitHandler
  {
    // 0x060005BB  slot 0  no body
    public virtual void OnPointerExit(UnityEngine.EventSystems.PointerEventData eventData);
  }
}

namespace UnityEngine.EventSystems
{
  // token 0x0200009B
  public interface IPointerDownHandler
  {
    // 0x060005BC  slot 0  no body
    public virtual void OnPointerDown(UnityEngine.EventSystems.PointerEventData eventData);
  }
}

namespace UnityEngine.EventSystems
{
  // token 0x0200009C
  public interface IPointerUpHandler
  {
    // 0x060005BD  slot 0  no body
    public virtual void OnPointerUp(UnityEngine.EventSystems.PointerEventData eventData);
  }
}

namespace UnityEngine.EventSystems
{
  // token 0x0200009D
  public interface IPointerClickHandler
  {
    // 0x060005BE  slot 0  no body
    public virtual void OnPointerClick(UnityEngine.EventSystems.PointerEventData eventData);
  }
}

namespace UnityEngine.EventSystems
{
  // token 0x0200009E
  public interface IBeginDragHandler
  {
    // 0x060005BF  slot 0  no body
    public virtual void OnBeginDrag(UnityEngine.EventSystems.PointerEventData eventData);
  }
}

namespace UnityEngine.EventSystems
{
  // token 0x0200009F
  public interface IInitializePotentialDragHandler
  {
    // 0x060005C0  slot 0  no body
    public virtual void OnInitializePotentialDrag(UnityEngine.EventSystems.PointerEventData eventData);
  }
}

namespace UnityEngine.EventSystems
{
  // token 0x020000A0
  public interface IDragHandler
  {
    // 0x060005C1  slot 0  no body
    public virtual void OnDrag(UnityEngine.EventSystems.PointerEventData eventData);
  }
}

namespace UnityEngine.EventSystems
{
  // token 0x020000A1
  public interface IEndDragHandler
  {
    // 0x060005C2  slot 0  no body
    public virtual void OnEndDrag(UnityEngine.EventSystems.PointerEventData eventData);
  }
}

namespace UnityEngine.EventSystems
{
  // token 0x020000A2
  public interface IDropHandler
  {
    // 0x060005C3  slot 0  no body
    public virtual void OnDrop(UnityEngine.EventSystems.PointerEventData eventData);
  }
}

namespace UnityEngine.EventSystems
{
  // token 0x020000A3
  public interface IScrollHandler
  {
    // 0x060005C4  slot 0  no body
    public virtual void OnScroll(UnityEngine.EventSystems.PointerEventData eventData);
  }
}

namespace UnityEngine.EventSystems
{
  // token 0x020000A4
  public interface IUpdateSelectedHandler
  {
    // 0x060005C5  slot 0  no body
    public virtual void OnUpdateSelected(UnityEngine.EventSystems.BaseEventData eventData);
  }
}

namespace UnityEngine.EventSystems
{
  // token 0x020000A5
  public interface ISelectHandler
  {
    // 0x060005C6  slot 0  no body
    public virtual void OnSelect(UnityEngine.EventSystems.BaseEventData eventData);
  }
}

namespace UnityEngine.EventSystems
{
  // token 0x020000A6
  public interface IDeselectHandler
  {
    // 0x060005C7  slot 0  no body
    public virtual void OnDeselect(UnityEngine.EventSystems.BaseEventData eventData);
  }
}

namespace UnityEngine.EventSystems
{
  // token 0x020000A7
  public interface IMoveHandler
  {
    // 0x060005C8  slot 0  no body
    public virtual void OnMove(UnityEngine.EventSystems.AxisEventData eventData);
  }
}

namespace UnityEngine.EventSystems
{
  // token 0x020000A8
  public interface ISubmitHandler
  {
    // 0x060005C9  slot 0  no body
    public virtual void OnSubmit(UnityEngine.EventSystems.BaseEventData eventData);
  }
}

namespace UnityEngine.EventSystems
{
  // token 0x020000A9
  public interface ICancelHandler
  {
    // 0x060005CA  slot 0  no body
    public virtual void OnCancel(UnityEngine.EventSystems.BaseEventData eventData);
  }
}

namespace UnityEngine.EventSystems
{
  // token 0x020000AA
  public class EventSystem : UnityEngine.EventSystems.UIBehaviour
  {
    // 0x040002AE
    System.Collections.Generic.List<UnityEngine.EventSystems.BaseInputModule> m_SystemInputModules;
    // 0x040002AF
    UnityEngine.EventSystems.BaseInputModule m_CurrentInputModule;
    // 0x040002B0
    System.Collections.Generic.List<UnityEngine.EventSystems.EventSystem> m_EventSystems;
    // 0x040002B1
    UnityEngine.GameObject m_FirstSelected;
    // 0x040002B2
    bool m_sendNavigationEvents;
    // 0x040002B3
    int m_DragThreshold;
    // 0x040002B4
    UnityEngine.GameObject m_CurrentSelected;
    // 0x040002B5
    bool m_HasFocus;
    // 0x040002B6
    bool m_SelectionGuard;
    // 0x040002B7
    UnityEngine.EventSystems.BaseEventData m_DummyData;
    // 0x040002B8
    System.Comparison<UnityEngine.EventSystems.RaycastResult> s_RaycastComparer;
    // 0x060005CB  slot 65535  RVA 0x03299CE8
    public static UnityEngine.EventSystems.EventSystem get_current();
    // 0x060005CC  slot 65535  RVA 0x03299DBC
    public static void set_current(UnityEngine.EventSystems.EventSystem value);
    // 0x060005CD  slot 65535  RVA 0x03299F7C
    public bool get_sendNavigationEvents();
    // 0x060005CE  slot 65535  RVA 0x03299F84
    public void set_sendNavigationEvents(bool value);
    // 0x060005CF  slot 65535  RVA 0x03299F90
    public int get_pixelDragThreshold();
    // 0x060005D0  slot 65535  RVA 0x03299F98
    public void set_pixelDragThreshold(int value);
    // 0x060005D1  slot 65535  RVA 0x03299FA0
    public UnityEngine.EventSystems.BaseInputModule get_currentInputModule();
    // 0x060005D2  slot 65535  RVA 0x03299FA8
    public UnityEngine.GameObject get_firstSelectedGameObject();
    // 0x060005D3  slot 65535  RVA 0x03299FB0
    public void set_firstSelectedGameObject(UnityEngine.GameObject value);
    // 0x060005D4  slot 65535  RVA 0x03299FB8
    public UnityEngine.GameObject get_currentSelectedGameObject();
    // 0x060005D5  slot 65535  RVA 0x03299FC0
    public UnityEngine.GameObject get_lastSelectedGameObject();
    // 0x060005D6  slot 65535  RVA 0x03299FC8
    public bool get_isFocused();
    // 0x060005D7  slot 65535  RVA 0x03299FD0
    protected void .ctor();
    // 0x060005D8  slot 65535  RVA 0x0328E4E8
    public void UpdateModules();
    // 0x060005D9  slot 65535  RVA 0x0329A05C
    public bool get_alreadySelecting();
    // 0x060005DA  slot 65535  RVA 0x0328DEF0
    public void SetSelectedGameObject(UnityEngine.GameObject selected, UnityEngine.EventSystems.BaseEventData pointer);
    // 0x060005DB  slot 65535  RVA 0x0329A064
    private UnityEngine.EventSystems.BaseEventData get_baseEventDataCache();
    // 0x060005DC  slot 65535  RVA 0x0329A0D0
    public void SetSelectedGameObject(UnityEngine.GameObject selected);
    // 0x060005DD  slot 65535  RVA 0x0329A100
    private static int RaycastComparer(UnityEngine.EventSystems.RaycastResult lhs, UnityEngine.EventSystems.RaycastResult rhs);
    // 0x060005DE  slot 65535  RVA 0x0329A498
    public void RaycastAll(UnityEngine.EventSystems.PointerEventData eventData, System.Collections.Generic.List<UnityEngine.EventSystems.RaycastResult> raycastResults);
    // 0x060005DF  slot 65535  RVA 0x0329A6A4
    public bool IsPointerOverGameObject();
    // 0x060005E0  slot 65535  RVA 0x0329A6AC
    public bool IsPointerOverGameObject(int pointerId);
    // 0x060005E1  slot 65535  RVA 0x0329A75C
    public UnityEngine.GameObject GetPointerOverGameObject(int pointerId);
    // 0x060005E2  slot 65535  RVA 0x0329A80C
    public void ClearSelection();
    // 0x060005E3  slot 5  RVA 0x0329A8A4
    protected virtual void OnEnable();
    // 0x060005E4  slot 7  RVA 0x0329A93C
    protected virtual void OnDisable();
    // 0x060005E5  slot 65535  RVA 0x0329AA34
    private void TickModules();
    // 0x060005E6  slot 17  RVA 0x0329AB58
    protected virtual void OnApplicationFocus(bool hasFocus);
    // 0x060005E7  slot 18  RVA 0x0329AB6C
    protected virtual void Update();
    // 0x060005E8  slot 65535  RVA 0x0329AE18
    private void ChangeEventModule(UnityEngine.EventSystems.BaseInputModule module);
    // 0x060005E9  slot 3  RVA 0x0329AF2C
    public virtual string ToString();
    // 0x060005EA  slot 65535  RVA 0x0329B090
    private static void .cctor();
    // 0x17000189
    public T current { get; set; }
    // 0x1700018A
    public T sendNavigationEvents { get; set; }
    // 0x1700018B
    public T pixelDragThreshold { get; set; }
    // 0x1700018C
    public T currentInputModule { get; set; }
    // 0x1700018D
    public T firstSelectedGameObject { get; set; }
    // 0x1700018E
    public T currentSelectedGameObject { get; set; }
    // 0x1700018F
    public T lastSelectedGameObject { get; set; }
    // 0x17000190
    public T isFocused { get; set; }
    // 0x17000191
    public FieldType alreadySelecting { get; set; }
    // 0x17000192
    public ReturnType baseEventDataCache { get; set; }
  }
}

  // token 0x020000AC
  public class TriggerEvent : UnityEngine.Events.UnityEvent<UnityEngine.EventSystems.BaseEventData>
  {
    // 0x06000602  slot 65535  RVA 0x04815208
    public void .ctor();
  }

  // token 0x020000AD
  public class Entry
  {
    // 0x040002BA
    UnityEngine.EventSystems.EventTriggerType eventID;
    // 0x040002BB
    TriggerEvent callback;
    // 0x06000603  slot 65535  RVA 0x048151A0
    public void .ctor();
  }

namespace UnityEngine.EventSystems
{
  // token 0x020000AB
  public class EventTrigger : UnityEngine.MonoBehaviour
  {
    // 0x040002B9
    System.Collections.Generic.List<Entry> m_Delegates;
    // 0x060005EB  slot 65535  RVA 0x0329B17C
    public System.Collections.Generic.List<Entry> get_delegates();
    // 0x060005EC  slot 65535  RVA 0x0329B1FC
    public void set_delegates(System.Collections.Generic.List<Entry> value);
    // 0x060005ED  slot 65535  RVA 0x0329B204
    protected void .ctor();
    // 0x060005EE  slot 65535  RVA 0x0329B180
    public System.Collections.Generic.List<Entry> get_triggers();
    // 0x060005EF  slot 65535  RVA 0x0329B20C
    public void set_triggers(System.Collections.Generic.List<Entry> value);
    // 0x060005F0  slot 65535  RVA 0x0329B214
    private void Execute(UnityEngine.EventSystems.EventTriggerType id, UnityEngine.EventSystems.BaseEventData eventData);
    // 0x060005F1  slot 21  RVA 0x0329B31C
    public virtual void OnPointerEnter(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060005F2  slot 22  RVA 0x0329B328
    public virtual void OnPointerExit(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060005F3  slot 23  RVA 0x0329B334
    public virtual void OnDrag(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060005F4  slot 24  RVA 0x0329B340
    public virtual void OnDrop(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060005F5  slot 25  RVA 0x0329B34C
    public virtual void OnPointerDown(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060005F6  slot 26  RVA 0x0329B358
    public virtual void OnPointerUp(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060005F7  slot 27  RVA 0x0329B364
    public virtual void OnPointerClick(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060005F8  slot 28  RVA 0x0329B370
    public virtual void OnSelect(UnityEngine.EventSystems.BaseEventData eventData);
    // 0x060005F9  slot 29  RVA 0x0329B37C
    public virtual void OnDeselect(UnityEngine.EventSystems.BaseEventData eventData);
    // 0x060005FA  slot 30  RVA 0x0329B388
    public virtual void OnScroll(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060005FB  slot 31  RVA 0x0329B394
    public virtual void OnMove(UnityEngine.EventSystems.AxisEventData eventData);
    // 0x060005FC  slot 32  RVA 0x0329B3A0
    public virtual void OnUpdateSelected(UnityEngine.EventSystems.BaseEventData eventData);
    // 0x060005FD  slot 33  RVA 0x0329B3AC
    public virtual void OnInitializePotentialDrag(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060005FE  slot 34  RVA 0x0329B3B8
    public virtual void OnBeginDrag(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060005FF  slot 35  RVA 0x0329B3C4
    public virtual void OnEndDrag(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x06000600  slot 36  RVA 0x0329B3D0
    public virtual void OnSubmit(UnityEngine.EventSystems.BaseEventData eventData);
    // 0x06000601  slot 37  RVA 0x0329B3DC
    public virtual void OnCancel(UnityEngine.EventSystems.BaseEventData eventData);
    // 0x17000193
    public T delegates { get; set; }
    // 0x17000194
    public T triggers { get; set; }
  }
}

namespace UnityEngine.EventSystems
{
  // token 0x020000AE
  public sealed enum EventTriggerType
  {
    // 0x040002BC
    int value__;
    // 0x040002BD
    UnityEngine.EventSystems.EventTriggerType PointerEnter;
    // 0x040002BE
    UnityEngine.EventSystems.EventTriggerType PointerExit;
    // 0x040002BF
    UnityEngine.EventSystems.EventTriggerType PointerDown;
    // 0x040002C0
    UnityEngine.EventSystems.EventTriggerType PointerUp;
    // 0x040002C1
    UnityEngine.EventSystems.EventTriggerType PointerClick;
    // 0x040002C2
    UnityEngine.EventSystems.EventTriggerType Drag;
    // 0x040002C3
    UnityEngine.EventSystems.EventTriggerType Drop;
    // 0x040002C4
    UnityEngine.EventSystems.EventTriggerType Scroll;
    // 0x040002C5
    UnityEngine.EventSystems.EventTriggerType UpdateSelected;
    // 0x040002C6
    UnityEngine.EventSystems.EventTriggerType Select;
    // 0x040002C7
    UnityEngine.EventSystems.EventTriggerType Deselect;
    // 0x040002C8
    UnityEngine.EventSystems.EventTriggerType Move;
    // 0x040002C9
    UnityEngine.EventSystems.EventTriggerType InitializePotentialDrag;
    // 0x040002CA
    UnityEngine.EventSystems.EventTriggerType BeginDrag;
    // 0x040002CB
    UnityEngine.EventSystems.EventTriggerType EndDrag;
    // 0x040002CC
    UnityEngine.EventSystems.EventTriggerType Submit;
    // 0x040002CD
    UnityEngine.EventSystems.EventTriggerType Cancel;
  }
}

  // token 0x020000B0
  public sealed class EventFunction`1 : System.MulticastDelegate
  {
    // 0x0600062F  slot 65535  no body
    public void .ctor(object object, System.IntPtr method);
    // 0x06000630  slot 13  no body
    public virtual void Invoke(T1 handler, UnityEngine.EventSystems.BaseEventData eventData);
    // 0x06000631  slot 14  no body
    public virtual System.IAsyncResult BeginInvoke(T1 handler, UnityEngine.EventSystems.BaseEventData eventData, System.AsyncCallback callback, object object);
    // 0x06000632  slot 15  no body
    public virtual void EndInvoke(System.IAsyncResult result);
  }

  // token 0x020000B1
  private sealed class <>c
  {
    // 0x040002E1
    <>c <>9;
    // 0x06000633  slot 65535  RVA 0x04815254
    private static void .cctor();
    // 0x06000634  slot 65535  RVA 0x048152B4
    public void .ctor();
    // 0x06000635  slot 65535  RVA 0x048152BC
    internal void <.cctor>b__79_0(System.Collections.Generic.List<UnityEngine.EventSystems.IEventSystemHandler> l);
  }

namespace UnityEngine.EventSystems
{
  // token 0x020000AF
  public sealed interface ExecuteEvents
  {
    // 0x040002CE
    EventFunction<UnityEngine.EventSystems.IPointerEnterHandler> s_PointerEnterHandler;
    // 0x040002CF
    EventFunction<UnityEngine.EventSystems.IPointerExitHandler> s_PointerExitHandler;
    // 0x040002D0
    EventFunction<UnityEngine.EventSystems.IPointerDownHandler> s_PointerDownHandler;
    // 0x040002D1
    EventFunction<UnityEngine.EventSystems.IPointerUpHandler> s_PointerUpHandler;
    // 0x040002D2
    EventFunction<UnityEngine.EventSystems.IPointerClickHandler> s_PointerClickHandler;
    // 0x040002D3
    EventFunction<UnityEngine.EventSystems.IInitializePotentialDragHandler> s_InitializePotentialDragHandler;
    // 0x040002D4
    EventFunction<UnityEngine.EventSystems.IBeginDragHandler> s_BeginDragHandler;
    // 0x040002D5
    EventFunction<UnityEngine.EventSystems.IDragHandler> s_DragHandler;
    // 0x040002D6
    EventFunction<UnityEngine.EventSystems.IEndDragHandler> s_EndDragHandler;
    // 0x040002D7
    EventFunction<UnityEngine.EventSystems.IDropHandler> s_DropHandler;
    // 0x040002D8
    EventFunction<UnityEngine.EventSystems.IScrollHandler> s_ScrollHandler;
    // 0x040002D9
    EventFunction<UnityEngine.EventSystems.IUpdateSelectedHandler> s_UpdateSelectedHandler;
    // 0x040002DA
    EventFunction<UnityEngine.EventSystems.ISelectHandler> s_SelectHandler;
    // 0x040002DB
    EventFunction<UnityEngine.EventSystems.IDeselectHandler> s_DeselectHandler;
    // 0x040002DC
    EventFunction<UnityEngine.EventSystems.IMoveHandler> s_MoveHandler;
    // 0x040002DD
    EventFunction<UnityEngine.EventSystems.ISubmitHandler> s_SubmitHandler;
    // 0x040002DE
    EventFunction<UnityEngine.EventSystems.ICancelHandler> s_CancelHandler;
    // 0x040002DF
    UnityEngine.UI.ObjectPool<System.Collections.Generic.List<UnityEngine.EventSystems.IEventSystemHandler>> s_HandlerListPool;
    // 0x040002E0
    System.Collections.Generic.List<UnityEngine.Transform> s_InternalTransformList;
    // 0x06000604  slot 65535  no body
    public static T ValidateEventData(UnityEngine.EventSystems.BaseEventData data);
    // 0x06000605  slot 65535  RVA 0x0329B3E8
    private static void Execute(UnityEngine.EventSystems.IPointerEnterHandler handler, UnityEngine.EventSystems.BaseEventData eventData);
    // 0x06000606  slot 65535  RVA 0x0329B4F0
    private static void Execute(UnityEngine.EventSystems.IPointerExitHandler handler, UnityEngine.EventSystems.BaseEventData eventData);
    // 0x06000607  slot 65535  RVA 0x0329B5F8
    private static void Execute(UnityEngine.EventSystems.IPointerDownHandler handler, UnityEngine.EventSystems.BaseEventData eventData);
    // 0x06000608  slot 65535  RVA 0x0329B700
    private static void Execute(UnityEngine.EventSystems.IPointerUpHandler handler, UnityEngine.EventSystems.BaseEventData eventData);
    // 0x06000609  slot 65535  RVA 0x0329B808
    private static void Execute(UnityEngine.EventSystems.IPointerClickHandler handler, UnityEngine.EventSystems.BaseEventData eventData);
    // 0x0600060A  slot 65535  RVA 0x0329B910
    private static void Execute(UnityEngine.EventSystems.IInitializePotentialDragHandler handler, UnityEngine.EventSystems.BaseEventData eventData);
    // 0x0600060B  slot 65535  RVA 0x0329BA18
    private static void Execute(UnityEngine.EventSystems.IBeginDragHandler handler, UnityEngine.EventSystems.BaseEventData eventData);
    // 0x0600060C  slot 65535  RVA 0x0329BB20
    private static void Execute(UnityEngine.EventSystems.IDragHandler handler, UnityEngine.EventSystems.BaseEventData eventData);
    // 0x0600060D  slot 65535  RVA 0x0329BC28
    private static void Execute(UnityEngine.EventSystems.IEndDragHandler handler, UnityEngine.EventSystems.BaseEventData eventData);
    // 0x0600060E  slot 65535  RVA 0x0329BD30
    private static void Execute(UnityEngine.EventSystems.IDropHandler handler, UnityEngine.EventSystems.BaseEventData eventData);
    // 0x0600060F  slot 65535  RVA 0x0329BE38
    private static void Execute(UnityEngine.EventSystems.IScrollHandler handler, UnityEngine.EventSystems.BaseEventData eventData);
    // 0x06000610  slot 65535  RVA 0x0329BF40
    private static void Execute(UnityEngine.EventSystems.IUpdateSelectedHandler handler, UnityEngine.EventSystems.BaseEventData eventData);
    // 0x06000611  slot 65535  RVA 0x0329BFF8
    private static void Execute(UnityEngine.EventSystems.ISelectHandler handler, UnityEngine.EventSystems.BaseEventData eventData);
    // 0x06000612  slot 65535  RVA 0x0329C0B0
    private static void Execute(UnityEngine.EventSystems.IDeselectHandler handler, UnityEngine.EventSystems.BaseEventData eventData);
    // 0x06000613  slot 65535  RVA 0x0329C168
    private static void Execute(UnityEngine.EventSystems.IMoveHandler handler, UnityEngine.EventSystems.BaseEventData eventData);
    // 0x06000614  slot 65535  RVA 0x0329C270
    private static void Execute(UnityEngine.EventSystems.ISubmitHandler handler, UnityEngine.EventSystems.BaseEventData eventData);
    // 0x06000615  slot 65535  RVA 0x0329C328
    private static void Execute(UnityEngine.EventSystems.ICancelHandler handler, UnityEngine.EventSystems.BaseEventData eventData);
    // 0x06000616  slot 65535  RVA 0x0329C3E0
    public static EventFunction<UnityEngine.EventSystems.IPointerEnterHandler> get_pointerEnterHandler();
    // 0x06000617  slot 65535  RVA 0x0329C444
    public static EventFunction<UnityEngine.EventSystems.IPointerExitHandler> get_pointerExitHandler();
    // 0x06000618  slot 65535  RVA 0x0329C4A8
    public static EventFunction<UnityEngine.EventSystems.IPointerDownHandler> get_pointerDownHandler();
    // 0x06000619  slot 65535  RVA 0x0329C50C
    public static EventFunction<UnityEngine.EventSystems.IPointerUpHandler> get_pointerUpHandler();
    // 0x0600061A  slot 65535  RVA 0x0329C570
    public static EventFunction<UnityEngine.EventSystems.IPointerClickHandler> get_pointerClickHandler();
    // 0x0600061B  slot 65535  RVA 0x0329C5D4
    public static EventFunction<UnityEngine.EventSystems.IInitializePotentialDragHandler> get_initializePotentialDrag();
    // 0x0600061C  slot 65535  RVA 0x0329C638
    public static EventFunction<UnityEngine.EventSystems.IBeginDragHandler> get_beginDragHandler();
    // 0x0600061D  slot 65535  RVA 0x0329C69C
    public static EventFunction<UnityEngine.EventSystems.IDragHandler> get_dragHandler();
    // 0x0600061E  slot 65535  RVA 0x0329C700
    public static EventFunction<UnityEngine.EventSystems.IEndDragHandler> get_endDragHandler();
    // 0x0600061F  slot 65535  RVA 0x0329C764
    public static EventFunction<UnityEngine.EventSystems.IDropHandler> get_dropHandler();
    // 0x06000620  slot 65535  RVA 0x0329C7C8
    public static EventFunction<UnityEngine.EventSystems.IScrollHandler> get_scrollHandler();
    // 0x06000621  slot 65535  RVA 0x0329C82C
    public static EventFunction<UnityEngine.EventSystems.IUpdateSelectedHandler> get_updateSelectedHandler();
    // 0x06000622  slot 65535  RVA 0x0329C890
    public static EventFunction<UnityEngine.EventSystems.ISelectHandler> get_selectHandler();
    // 0x06000623  slot 65535  RVA 0x0329C8F4
    public static EventFunction<UnityEngine.EventSystems.IDeselectHandler> get_deselectHandler();
    // 0x06000624  slot 65535  RVA 0x0329C958
    public static EventFunction<UnityEngine.EventSystems.IMoveHandler> get_moveHandler();
    // 0x06000625  slot 65535  RVA 0x0329C9BC
    public static EventFunction<UnityEngine.EventSystems.ISubmitHandler> get_submitHandler();
    // 0x06000626  slot 65535  RVA 0x0329CA20
    public static EventFunction<UnityEngine.EventSystems.ICancelHandler> get_cancelHandler();
    // 0x06000627  slot 65535  RVA 0x0329CA84
    private static void GetEventChain(UnityEngine.GameObject root, System.Collections.Generic.IList<UnityEngine.Transform> eventChain);
    // 0x06000628  slot 65535  no body
    public static bool Execute(UnityEngine.GameObject target, UnityEngine.EventSystems.BaseEventData eventData, EventFunction<T> functor);
    // 0x06000629  slot 65535  no body
    public static UnityEngine.GameObject ExecuteHierarchy(UnityEngine.GameObject root, UnityEngine.EventSystems.BaseEventData eventData, EventFunction<T> callbackFunction);
    // 0x0600062A  slot 65535  no body
    private static bool ShouldSendToComponent(UnityEngine.Component component);
    // 0x0600062B  slot 65535  no body
    private static void GetEventList(UnityEngine.GameObject go, System.Collections.Generic.IList<UnityEngine.EventSystems.IEventSystemHandler> results);
    // 0x0600062C  slot 65535  no body
    public static bool CanHandleEvent(UnityEngine.GameObject go);
    // 0x0600062D  slot 65535  no body
    public static UnityEngine.GameObject GetEventHandler(UnityEngine.GameObject root);
    // 0x0600062E  slot 65535  RVA 0x0329CC3C
    private static void .cctor();
    // 0x17000195
    public FieldType pointerEnterHandler { get; set; }
    // 0x17000196
    public FieldType pointerExitHandler { get; set; }
    // 0x17000197
    public FieldType pointerDownHandler { get; set; }
    // 0x17000198
    public ReturnType pointerUpHandler { get; set; }
    // 0x17000199
    public ReturnType pointerClickHandler { get; set; }
    // 0x1700019A
    public ReturnType initializePotentialDrag { get; set; }
    // 0x1700019B
    public ReturnType beginDragHandler { get; set; }
    // 0x1700019C
    public ReturnType dragHandler { get; set; }
    // 0x1700019D
    public T endDragHandler { get; set; }
    // 0x1700019E
    public T dropHandler { get; set; }
    // 0x1700019F
    public FieldType scrollHandler { get; set; }
    // 0x170001A0
    public FieldType updateSelectedHandler { get; set; }
    // 0x170001A1
    public FieldType selectHandler { get; set; }
    // 0x170001A2
    public FieldType deselectHandler { get; set; }
    // 0x170001A3
    public T moveHandler { get; set; }
    // 0x170001A4
    public U submitHandler { get; set; }
    // 0x170001A5
    public T cancelHandler { get; set; }
  }
}

namespace UnityEngine.EventSystems
{
  // token 0x020000B2
  public class BaseInput : UnityEngine.EventSystems.UIBehaviour
  {
    // 0x06000636  slot 17  RVA 0x0328E140
    public virtual string get_compositionString();
    // 0x06000637  slot 18  RVA 0x0328E148
    public virtual UnityEngine.IMECompositionMode get_imeCompositionMode();
    // 0x06000638  slot 19  RVA 0x0328E150
    public virtual void set_imeCompositionMode(UnityEngine.IMECompositionMode value);
    // 0x06000639  slot 20  RVA 0x0328E15C
    public virtual UnityEngine.Vector2 get_compositionCursorPos();
    // 0x0600063A  slot 21  RVA 0x0328E164
    public virtual void set_compositionCursorPos(UnityEngine.Vector2 value);
    // 0x0600063B  slot 22  RVA 0x0328E16C
    public virtual bool get_mousePresent();
    // 0x0600063C  slot 23  RVA 0x0328E174
    public virtual bool GetMouseButtonDown(int button);
    // 0x0600063D  slot 24  RVA 0x0328E180
    public virtual bool GetMouseButtonUp(int button);
    // 0x0600063E  slot 25  RVA 0x0328E18C
    public virtual bool GetMouseButton(int button);
    // 0x0600063F  slot 26  RVA 0x0328E198
    public virtual UnityEngine.Vector2 get_mousePosition();
    // 0x06000640  slot 27  RVA 0x0328E1A0
    public virtual UnityEngine.Vector2 get_mouseScrollDelta();
    // 0x06000641  slot 28  RVA 0x0328E1A8
    public virtual bool get_touchSupported();
    // 0x06000642  slot 29  RVA 0x0328E1B0
    public virtual int get_touchCount();
    // 0x06000643  slot 30  RVA 0x0328E1B8
    public virtual UnityEngine.Touch GetTouch(int index);
    // 0x06000644  slot 31  RVA 0x0328E1FC
    public virtual float GetAxisRaw(string axisName);
    // 0x06000645  slot 32  RVA 0x0328E208
    public virtual bool GetButtonDown(string buttonName);
    // 0x06000646  slot 65535  RVA 0x0328E214
    public void .ctor();
    // 0x170001A6
    public T compositionString { get; set; }
    // 0x170001A7
    public T imeCompositionMode { get; set; }
    // 0x170001A8
    public T compositionCursorPos { get; set; }
    // 0x170001A9
    public T mousePresent { get; set; }
    // 0x170001AA
    public T mousePosition { get; set; }
    // 0x170001AB
    public T mouseScrollDelta { get; set; }
    // 0x170001AC
    public T touchSupported { get; set; }
    // 0x170001AD
    public TProcessor touchCount { get; set; }
  }
}

namespace UnityEngine.EventSystems
{
  // token 0x020000B3
  public interface BaseInputModule : UnityEngine.EventSystems.UIBehaviour
  {
    // 0x040002E2
    System.Collections.Generic.List<UnityEngine.EventSystems.RaycastResult> m_RaycastResultCache;
    // 0x040002E3
    UnityEngine.EventSystems.AxisEventData m_AxisEventData;
    // 0x040002E4
    UnityEngine.EventSystems.EventSystem m_EventSystem;
    // 0x040002E5
    UnityEngine.EventSystems.BaseEventData m_BaseEventData;
    // 0x040002E6
    UnityEngine.EventSystems.BaseInput m_InputOverride;
    // 0x040002E7
    UnityEngine.EventSystems.BaseInput m_DefaultInput;
    // 0x06000647  slot 65535  RVA 0x0328E21C
    public UnityEngine.EventSystems.BaseInput get_input();
    // 0x06000648  slot 65535  RVA 0x0328E468
    public UnityEngine.EventSystems.BaseInput get_inputOverride();
    // 0x06000649  slot 65535  RVA 0x0328E470
    public void set_inputOverride(UnityEngine.EventSystems.BaseInput value);
    // 0x0600064A  slot 65535  RVA 0x0328E478
    protected UnityEngine.EventSystems.EventSystem get_eventSystem();
    // 0x0600064B  slot 5  RVA 0x0328E480
    protected virtual void OnEnable();
    // 0x0600064C  slot 7  RVA 0x0328E660
    protected virtual void OnDisable();
    // 0x0600064D  slot 17  no body
    public virtual void Process();
    // 0x0600064E  slot 65535  RVA 0x0328E694
    protected static UnityEngine.EventSystems.RaycastResult FindFirstRaycast(System.Collections.Generic.List<UnityEngine.EventSystems.RaycastResult> candidates);
    // 0x0600064F  slot 65535  RVA 0x0328E7C4
    protected static UnityEngine.EventSystems.MoveDirection DetermineMoveDirection(float x, float y);
    // 0x06000650  slot 65535  RVA 0x0328E7D0
    protected static UnityEngine.EventSystems.MoveDirection DetermineMoveDirection(float x, float y, float deadZone);
    // 0x06000651  slot 65535  RVA 0x0328E84C
    protected static UnityEngine.GameObject FindCommonRoot(UnityEngine.GameObject g1, UnityEngine.GameObject g2);
    // 0x06000652  slot 65535  RVA 0x0328E9F0
    protected void HandlePointerExitAndEnter(UnityEngine.EventSystems.PointerEventData currentPointerData, UnityEngine.GameObject newEnterTarget);
    // 0x06000653  slot 18  RVA 0x0328EFC8
    protected virtual UnityEngine.EventSystems.AxisEventData GetAxisEventData(float x, float y, float moveDeadZone);
    // 0x06000654  slot 19  RVA 0x0328F0B0
    protected virtual UnityEngine.EventSystems.BaseEventData GetBaseEventData();
    // 0x06000655  slot 20  RVA 0x0328F140
    public virtual bool IsPointerOverGameObject(int pointerId);
    // 0x06000656  slot 21  RVA 0x0328F148
    public virtual UnityEngine.GameObject GetPointerOverGameObject(int pointerId);
    // 0x06000657  slot 22  RVA 0x0328F150
    public virtual bool ShouldActivateModule();
    // 0x06000658  slot 23  RVA 0x0328F1A0
    public virtual void DeactivateModule();
    // 0x06000659  slot 24  RVA 0x0328F1A4
    public virtual void ActivateModule();
    // 0x0600065A  slot 25  RVA 0x0328F1A8
    public virtual void UpdateModule();
    // 0x0600065B  slot 26  RVA 0x0328F1AC
    public virtual bool IsModuleSupported();
    // 0x0600065C  slot 27  RVA 0x0328F1B4
    public virtual void ClearSelection();
    // 0x0600065D  slot 65535  RVA 0x0328F1B8
    protected void .ctor();
    // 0x170001AE
    public T input { get; set; }
    // 0x170001AF
    public T inputOverride { get; set; }
    // 0x170001B0
    public T eventSystem { get; set; }
  }
}

  // token 0x020000B5
  protected class ButtonState
  {
    // 0x040002EE
    InputButton m_Button;
    // 0x040002EF
    MouseButtonEventData m_EventData;
    // 0x0600066F  slot 65535  RVA 0x04816A88
    public MouseButtonEventData get_eventData();
    // 0x06000670  slot 65535  RVA 0x04816A90
    public void set_eventData(MouseButtonEventData value);
    // 0x06000671  slot 65535  RVA 0x04816A98
    public InputButton get_button();
    // 0x06000672  slot 65535  RVA 0x04816AA0
    public void set_button(InputButton value);
    // 0x06000673  slot 65535  RVA 0x04816AA8
    public void .ctor();
    // 0x170001B1
    public T eventData { get; set; }
    // 0x170001B2
    public T button { get; set; }
  }

  // token 0x020000B6
  protected class MouseState
  {
    // 0x040002F0
    System.Collections.Generic.List<ButtonState> m_TrackedButtons;
    // 0x06000674  slot 65535  RVA 0x04816AB8
    public bool AnyPressesThisFrame();
    // 0x06000675  slot 65535  RVA 0x04816B80
    public bool AnyReleasesThisFrame();
    // 0x06000676  slot 65535  RVA 0x0480DCF0
    public ButtonState GetButtonState(InputButton button);
    // 0x06000677  slot 65535  RVA 0x04816C48
    public void SetButtonState(InputButton button, FramePressState stateForMouseButton, UnityEngine.EventSystems.PointerEventData data);
    // 0x06000678  slot 65535  RVA 0x04816C8C
    public void .ctor();
  }

  // token 0x020000B7
  public class MouseButtonEventData
  {
    // 0x040002F1
    FramePressState buttonState;
    // 0x040002F2
    UnityEngine.EventSystems.PointerEventData buttonData;
    // 0x06000679  slot 65535  RVA 0x0480E1F4
    public bool PressedThisFrame();
    // 0x0600067A  slot 65535  RVA 0x0480E208
    public bool ReleasedThisFrame();
    // 0x0600067B  slot 65535  RVA 0x04816AB0
    public void .ctor();
  }

namespace UnityEngine.EventSystems
{
  // token 0x020000B4
  public interface PointerInputModule : UnityEngine.EventSystems.BaseInputModule
  {
    // 0x040002E8
    int kMouseLeftId;
    // 0x040002E9
    int kMouseRightId;
    // 0x040002EA
    int kMouseMiddleId;
    // 0x040002EB
    int kFakeTouchesId;
    // 0x040002EC
    System.Collections.Generic.Dictionary<int, UnityEngine.EventSystems.PointerEventData> m_PointerData;
    // 0x040002ED
    MouseState m_MouseState;
    // 0x0600065E  slot 65535  RVA 0x03F1EF2C
    protected bool GetPointerData(int id, UnityEngine.EventSystems.PointerEventData data, bool create);
    // 0x0600065F  slot 65535  RVA 0x03F1F020
    protected void RemovePointerData(UnityEngine.EventSystems.PointerEventData data);
    // 0x06000660  slot 65535  RVA 0x03F1F088
    protected UnityEngine.EventSystems.PointerEventData GetTouchPointerEventData(UnityEngine.Touch input, bool pressed, bool released);
    // 0x06000661  slot 65535  RVA 0x03F1F2E8
    protected void CopyFromTo(UnityEngine.EventSystems.PointerEventData from, UnityEngine.EventSystems.PointerEventData to);
    // 0x06000662  slot 65535  RVA 0x03F1F344
    protected FramePressState StateForMouseButton(int buttonId);
    // 0x06000663  slot 28  RVA 0x03F1F3D4
    protected virtual MouseState GetMousePointerEventData();
    // 0x06000664  slot 29  RVA 0x03F1F3E8
    protected virtual MouseState GetMousePointerEventData(int id);
    // 0x06000665  slot 65535  RVA 0x03F1F6E4
    protected UnityEngine.EventSystems.PointerEventData GetLastPointerEventData(int id);
    // 0x06000666  slot 65535  RVA 0x03F1F710
    private static bool ShouldStartDrag(UnityEngine.Vector2 pressPos, UnityEngine.Vector2 currentPos, float threshold, bool useDragThreshold);
    // 0x06000667  slot 30  RVA 0x03F1F760
    protected virtual void ProcessMove(UnityEngine.EventSystems.PointerEventData pointerEvent);
    // 0x06000668  slot 31  RVA 0x03F1F7AC
    protected virtual void ProcessDrag(UnityEngine.EventSystems.PointerEventData pointerEvent);
    // 0x06000669  slot 20  RVA 0x03F1FAA4
    public virtual bool IsPointerOverGameObject(int pointerId);
    // 0x0600066A  slot 21  RVA 0x03F1FB4C
    public virtual UnityEngine.GameObject GetPointerOverGameObject(int pointerId);
    // 0x0600066B  slot 27  RVA 0x03F1FB88
    public virtual void ClearSelection();
    // 0x0600066C  slot 3  RVA 0x03F1FD1C
    public virtual string ToString();
    // 0x0600066D  slot 65535  RVA 0x03F1FF68
    protected void DeselectIfSelectionChanged(UnityEngine.GameObject currentOverGo, UnityEngine.EventSystems.BaseEventData pointerEvent);
    // 0x0600066E  slot 65535  RVA 0x03F2006C
    protected void .ctor();
  }
}

  // token 0x020000B9
  public sealed enum InputMode
  {
    // 0x04000301
    int value__;
    // 0x04000302
    InputMode Mouse;
    // 0x04000303
    InputMode Buttons;
  }

namespace UnityEngine.EventSystems
{
  // token 0x020000B8
  public class StandaloneInputModule : UnityEngine.EventSystems.PointerInputModule
  {
    // 0x040002F3
    float m_PrevActionTime;
    // 0x040002F4
    UnityEngine.Vector2 m_LastMoveVector;
    // 0x040002F5
    int m_ConsecutiveMoveCount;
    // 0x040002F6
    UnityEngine.Vector2 m_LastMousePosition;
    // 0x040002F7
    UnityEngine.Vector2 m_MousePosition;
    // 0x040002F8
    UnityEngine.GameObject m_CurrentFocusedGameObject;
    // 0x040002F9
    UnityEngine.EventSystems.PointerEventData m_InputPointerEvent;
    // 0x040002FA
    string m_HorizontalAxis;
    // 0x040002FB
    string m_VerticalAxis;
    // 0x040002FC
    string m_SubmitButton;
    // 0x040002FD
    string m_CancelButton;
    // 0x040002FE
    float m_InputActionsPerSecond;
    // 0x040002FF
    float m_RepeatDelay;
    // 0x04000300
    bool m_ForceModuleActive;
    // 0x0600067C  slot 65535  RVA 0x0480C088
    protected void .ctor();
    // 0x0600067D  slot 65535  RVA 0x0480C13C
    public InputMode get_inputMode();
    // 0x0600067E  slot 65535  RVA 0x0480C144
    public bool get_allowActivationOnMobileDevice();
    // 0x0600067F  slot 65535  RVA 0x0480C14C
    public void set_allowActivationOnMobileDevice(bool value);
    // 0x06000680  slot 65535  RVA 0x0480C158
    public bool get_forceModuleActive();
    // 0x06000681  slot 65535  RVA 0x0480C160
    public void set_forceModuleActive(bool value);
    // 0x06000682  slot 65535  RVA 0x0480C16C
    public float get_inputActionsPerSecond();
    // 0x06000683  slot 65535  RVA 0x0480C174
    public void set_inputActionsPerSecond(float value);
    // 0x06000684  slot 65535  RVA 0x0480C17C
    public float get_repeatDelay();
    // 0x06000685  slot 65535  RVA 0x0480C184
    public void set_repeatDelay(float value);
    // 0x06000686  slot 65535  RVA 0x0480C18C
    public string get_horizontalAxis();
    // 0x06000687  slot 65535  RVA 0x0480C194
    public void set_horizontalAxis(string value);
    // 0x06000688  slot 65535  RVA 0x0480C19C
    public string get_verticalAxis();
    // 0x06000689  slot 65535  RVA 0x0480C1A4
    public void set_verticalAxis(string value);
    // 0x0600068A  slot 65535  RVA 0x0480C1AC
    public string get_submitButton();
    // 0x0600068B  slot 65535  RVA 0x0480C1B4
    public void set_submitButton(string value);
    // 0x0600068C  slot 65535  RVA 0x0480C1BC
    public string get_cancelButton();
    // 0x0600068D  slot 65535  RVA 0x0480C1C4
    public void set_cancelButton(string value);
    // 0x0600068E  slot 65535  RVA 0x0480C1CC
    private bool ShouldIgnoreEventsOnNoFocus();
    // 0x0600068F  slot 25  RVA 0x0480C1D4
    public virtual void UpdateModule();
    // 0x06000690  slot 65535  RVA 0x0480C2B4
    private void ReleaseMouse(UnityEngine.EventSystems.PointerEventData pointerEvent, UnityEngine.GameObject currentOverGo);
    // 0x06000691  slot 26  RVA 0x0480C6A4
    public virtual bool IsModuleSupported();
    // 0x06000692  slot 22  RVA 0x0480C718
    public virtual bool ShouldActivateModule();
    // 0x06000693  slot 24  RVA 0x0480C8D8
    public virtual void ActivateModule();
    // 0x06000694  slot 23  RVA 0x0480CA08
    public virtual void DeactivateModule();
    // 0x06000695  slot 17  RVA 0x0480CA3C
    public virtual void Process();
    // 0x06000696  slot 65535  RVA 0x0480CC4C
    private bool ProcessTouchEvents();
    // 0x06000697  slot 65535  RVA 0x0480D244
    protected void ProcessTouchPress(UnityEngine.EventSystems.PointerEventData pointerEvent, bool pressed, bool released);
    // 0x06000698  slot 65535  RVA 0x0480CFF0
    protected bool SendSubmitEventToSelectedObject();
    // 0x06000699  slot 65535  RVA 0x0480D988
    private UnityEngine.Vector2 GetRawMoveVector();
    // 0x0600069A  slot 65535  RVA 0x0480CDD0
    protected bool SendMoveEventToSelectedObject();
    // 0x0600069B  slot 65535  RVA 0x0480CDC8
    protected void ProcessMouseEvent();
    // 0x0600069C  slot 32  RVA 0x0480DCE8
    protected virtual bool ForceAutoSelect();
    // 0x0600069D  slot 65535  RVA 0x0480DA90
    protected void ProcessMouseEvent(int id);
    // 0x0600069E  slot 65535  RVA 0x0480CAE8
    protected bool SendUpdateEventToSelectedObject();
    // 0x0600069F  slot 65535  RVA 0x0480DE68
    protected void ProcessMousePress(MouseButtonEventData data);
    // 0x060006A0  slot 65535  RVA 0x0480E21C
    protected UnityEngine.GameObject GetCurrentFocusedGameObject();
    // 0x170001B3
    public T inputMode { get; set; }
    // 0x170001B4
    public T allowActivationOnMobileDevice { get; set; }
    // 0x170001B5
    public T forceModuleActive { get; set; }
    // 0x170001B6
    public T inputActionsPerSecond { get; set; }
    // 0x170001B7
    public T repeatDelay { get; set; }
    // 0x170001B8
    public T horizontalAxis { get; set; }
    // 0x170001B9
    public TProcessor verticalAxis { get; set; }
    // 0x170001BA
    public FieldType submitButton { get; set; }
    // 0x170001BB
    public ReturnType cancelButton { get; set; }
  }
}

namespace UnityEngine.EventSystems
{
  // token 0x020000BA
  public class TouchInputModule : UnityEngine.EventSystems.PointerInputModule
  {
    // 0x04000304
    UnityEngine.Vector2 m_LastMousePosition;
    // 0x04000305
    UnityEngine.Vector2 m_MousePosition;
    // 0x04000306
    UnityEngine.EventSystems.PointerEventData m_InputPointerEvent;
    // 0x04000307
    bool m_ForceModuleActive;
    // 0x060006A1  slot 65535  RVA 0x0481285C
    protected void .ctor();
    // 0x060006A2  slot 65535  RVA 0x04812864
    public bool get_allowActivationOnStandalone();
    // 0x060006A3  slot 65535  RVA 0x0481286C
    public void set_allowActivationOnStandalone(bool value);
    // 0x060006A4  slot 65535  RVA 0x04812878
    public bool get_forceModuleActive();
    // 0x060006A5  slot 65535  RVA 0x04812880
    public void set_forceModuleActive(bool value);
    // 0x060006A6  slot 25  RVA 0x0481288C
    public virtual void UpdateModule();
    // 0x060006A7  slot 26  RVA 0x04812A04
    public virtual bool IsModuleSupported();
    // 0x060006A8  slot 22  RVA 0x04812A44
    public virtual bool ShouldActivateModule();
    // 0x060006A9  slot 65535  RVA 0x04812B0C
    private bool UseFakeInput();
    // 0x060006AA  slot 17  RVA 0x04812B44
    public virtual void Process();
    // 0x060006AB  slot 65535  RVA 0x04812B7C
    private void FakeTouches();
    // 0x060006AC  slot 65535  RVA 0x04812C80
    private void ProcessTouchEvents();
    // 0x060006AD  slot 65535  RVA 0x04812DE0
    protected void ProcessTouchPress(UnityEngine.EventSystems.PointerEventData pointerEvent, bool pressed, bool released);
    // 0x060006AE  slot 23  RVA 0x04813510
    public virtual void DeactivateModule();
    // 0x060006AF  slot 3  RVA 0x04813544
    public virtual string ToString();
    // 0x170001BC
    public T allowActivationOnStandalone { get; set; }
    // 0x170001BD
    public T forceModuleActive { get; set; }
  }
}

namespace UnityEngine.EventSystems
{
  // token 0x020000BB
  public sealed enum MoveDirection
  {
    // 0x04000308
    int value__;
    // 0x04000309
    UnityEngine.EventSystems.MoveDirection Left;
    // 0x0400030A
    UnityEngine.EventSystems.MoveDirection Up;
    // 0x0400030B
    UnityEngine.EventSystems.MoveDirection Right;
    // 0x0400030C
    UnityEngine.EventSystems.MoveDirection Down;
    // 0x0400030D
    UnityEngine.EventSystems.MoveDirection None;
  }
}

namespace UnityEngine.EventSystems
{
  // token 0x020000BC
  public sealed struct RaycastResult
  {
    // 0x0400030E
    UnityEngine.GameObject m_GameObject;
    // 0x0400030F
    UnityEngine.EventSystems.BaseRaycaster module;
    // 0x04000310
    float distance;
    // 0x04000311
    float index;
    // 0x04000312
    int depth;
    // 0x04000313
    int sortingLayer;
    // 0x04000314
    int sortingOrder;
    // 0x04000315
    UnityEngine.Vector3 worldPosition;
    // 0x04000316
    UnityEngine.Vector3 worldNormal;
    // 0x04000317
    UnityEngine.Vector2 screenPosition;
    // 0x04000318
    int displayIndex;
    // 0x060006B0  slot 65535  RVA 0x03F20B10
    public UnityEngine.GameObject get_gameObject();
    // 0x060006B1  slot 65535  RVA 0x03F20B18
    public void set_gameObject(UnityEngine.GameObject value);
    // 0x060006B2  slot 65535  RVA 0x03F20B20
    public bool get_isValid();
    // 0x060006B3  slot 65535  RVA 0x03F20BD8
    public void Clear();
    // 0x060006B4  slot 3  RVA 0x03F1E848
    public virtual string ToString();
    // 0x170001BE
    public T gameObject { get; set; }
    // 0x170001BF
    public T isValid { get; set; }
  }
}

namespace UnityEngine.EventSystems
{
  // token 0x020000BD
  internal sealed interface RaycasterManager
  {
    // 0x04000319
    System.Collections.Generic.List<UnityEngine.EventSystems.BaseRaycaster> s_Raycasters;
    // 0x060006B5  slot 65535  RVA 0x03F20C2C
    public static void AddRaycaster(UnityEngine.EventSystems.BaseRaycaster baseRaycaster);
    // 0x060006B6  slot 65535  RVA 0x03F20D10
    public static System.Collections.Generic.List<UnityEngine.EventSystems.BaseRaycaster> GetRaycasters();
    // 0x060006B7  slot 65535  RVA 0x03F20D74
    public static void RemoveRaycasters(UnityEngine.EventSystems.BaseRaycaster baseRaycaster);
    // 0x060006B8  slot 65535  RVA 0x03F20E58
    private static void .cctor();
  }
}

namespace UnityEngine.EventSystems
{
  // token 0x020000BE
  public interface BaseRaycaster : UnityEngine.EventSystems.UIBehaviour
  {
    // 0x0400031A
    UnityEngine.EventSystems.BaseRaycaster m_RootRaycaster;
    // 0x060006B9  slot 17  no body
    public virtual void Raycast(UnityEngine.EventSystems.PointerEventData eventData, System.Collections.Generic.List<UnityEngine.EventSystems.RaycastResult> resultAppendList);
    // 0x060006BA  slot 18  no body
    public virtual UnityEngine.Camera get_eventCamera();
    // 0x060006BB  slot 19  RVA 0x0328F654
    public virtual int get_priority();
    // 0x060006BC  slot 20  RVA 0x0328F65C
    public virtual int get_sortOrderPriority();
    // 0x060006BD  slot 21  RVA 0x0328F664
    public virtual int get_renderOrderPriority();
    // 0x060006BE  slot 65535  RVA 0x0328F66C
    public UnityEngine.EventSystems.BaseRaycaster get_rootRaycaster();
    // 0x060006BF  slot 3  RVA 0x0328F738
    public virtual string ToString();
    // 0x060006C0  slot 5  RVA 0x0328FA08
    protected virtual void OnEnable();
    // 0x060006C1  slot 7  RVA 0x0328FA78
    protected virtual void OnDisable();
    // 0x060006C2  slot 15  RVA 0x0328FAE8
    protected virtual void OnCanvasHierarchyChanged();
    // 0x060006C3  slot 12  RVA 0x0328FB10
    protected virtual void OnTransformParentChanged();
    // 0x060006C4  slot 65535  RVA 0x0328FB38
    protected void .ctor();
    // 0x170001C0
    public T eventCamera { get; set; }
    // 0x170001C1
    public T priority { get; set; }
    // 0x170001C2
    public T sortOrderPriority { get; set; }
    // 0x170001C3
    public T renderOrderPriority { get; set; }
    // 0x170001C4
    public T rootRaycaster { get; set; }
  }
}

namespace UnityEngine.EventSystems
{
  // token 0x020000BF
  public class Physics2DRaycaster : UnityEngine.EventSystems.PhysicsRaycaster
  {
    // 0x0400031B
    UnityEngine.RaycastHit2D[] m_Hits;
    // 0x060006C5  slot 65535  RVA 0x03F1D008
    protected void .ctor();
    // 0x060006C6  slot 17  RVA 0x03F1D070
    public virtual void Raycast(UnityEngine.EventSystems.PointerEventData eventData, System.Collections.Generic.List<UnityEngine.EventSystems.RaycastResult> resultAppendList);
  }
}

  // token 0x020000C1
  private class RaycastHitComparer
  {
    // 0x04000322
    RaycastHitComparer instance;
    // 0x060006D1  slot 4  RVA 0x048169DC
    public virtual sealed int Compare(UnityEngine.RaycastHit x, UnityEngine.RaycastHit y);
    // 0x060006D2  slot 65535  RVA 0x04816A20
    public void .ctor();
    // 0x060006D3  slot 65535  RVA 0x04816A28
    private static void .cctor();
  }

namespace UnityEngine.EventSystems
{
  // token 0x020000C0
  public class PhysicsRaycaster : UnityEngine.EventSystems.BaseRaycaster
  {
    // 0x0400031C
    int kNoEventMaskSet;
    // 0x0400031D
    UnityEngine.Camera m_EventCamera;
    // 0x0400031E
    UnityEngine.LayerMask m_EventMask;
    // 0x0400031F
    int m_MaxRayIntersections;
    // 0x04000320
    int m_LastMaxRayIntersections;
    // 0x04000321
    UnityEngine.RaycastHit[] m_Hits;
    // 0x060006C7  slot 65535  RVA 0x03F1D03C
    protected void .ctor();
    // 0x060006C8  slot 18  RVA 0x03F1DA58
    public virtual UnityEngine.Camera get_eventCamera();
    // 0x060006C9  slot 22  RVA 0x03F1DB08
    public virtual int get_depth();
    // 0x060006CA  slot 65535  RVA 0x03F1D988
    public int get_finalEventMask();
    // 0x060006CB  slot 65535  RVA 0x03F1DBDC
    public UnityEngine.LayerMask get_eventMask();
    // 0x060006CC  slot 65535  RVA 0x03F1DBE4
    public void set_eventMask(UnityEngine.LayerMask value);
    // 0x060006CD  slot 65535  RVA 0x03F1DBEC
    public int get_maxRayIntersections();
    // 0x060006CE  slot 65535  RVA 0x03F1DBF4
    public void set_maxRayIntersections(int value);
    // 0x060006CF  slot 65535  RVA 0x03F1D608
    protected bool ComputeRayAndDistance(UnityEngine.EventSystems.PointerEventData eventData, UnityEngine.Ray ray, int eventDisplayIndex, float distanceToClipPlane);
    // 0x060006D0  slot 17  RVA 0x03F1DBFC
    public virtual void Raycast(UnityEngine.EventSystems.PointerEventData eventData, System.Collections.Generic.List<UnityEngine.EventSystems.RaycastResult> resultAppendList);
    // 0x170001C5
    public T eventCamera { get; set; }
    // 0x170001C6
    public T depth { get; set; }
    // 0x170001C7
    public T finalEventMask { get; set; }
    // 0x170001C8
    public T eventMask { get; set; }
    // 0x170001C9
    public T maxRayIntersections { get; set; }
  }
}

namespace UnityEngine.EventSystems
{
  // token 0x020000C2
  public interface UIBehaviour : UnityEngine.MonoBehaviour
  {
    // 0x060006D4  slot 4  RVA 0x04813758
    protected virtual void Awake();
    // 0x060006D5  slot 5  RVA 0x0481244C
    protected virtual void OnEnable();
    // 0x060006D6  slot 6  RVA 0x04812444
    protected virtual void Start();
    // 0x060006D7  slot 7  RVA 0x0481375C
    protected virtual void OnDisable();
    // 0x060006D8  slot 8  RVA 0x04811C34
    protected virtual void OnDestroy();
    // 0x060006D9  slot 9  RVA 0x04813760
    public virtual bool IsActive();
    // 0x060006DA  slot 10  RVA 0x04813768
    protected virtual void OnRectTransformDimensionsChange();
    // 0x060006DB  slot 11  RVA 0x0481376C
    protected virtual void OnBeforeTransformParentChanged();
    // 0x060006DC  slot 12  RVA 0x04813770
    protected virtual void OnTransformParentChanged();
    // 0x060006DD  slot 13  RVA 0x04813774
    protected virtual void OnDidApplyAnimationProperties();
    // 0x060006DE  slot 14  RVA 0x04813778
    protected virtual void OnCanvasGroupChanged();
    // 0x060006DF  slot 15  RVA 0x0481377C
    protected virtual void OnCanvasHierarchyChanged();
    // 0x060006E0  slot 16  RVA 0x04813780
    public virtual sealed bool IsDestroyed();
    // 0x060006E1  slot 65535  RVA 0x04812438
    protected void .ctor();
  }
}

  // token 0x020000C4
  private sealed struct __StaticArrayInitTypeSize=12
  {
  }

  // token 0x020000C3
  internal sealed class <PrivateImplementationDetails>
  {
    // 0x04000323
    __StaticArrayInitTypeSize=12 1C3635C112D556F4C11A4FE6BDE6ED3F126C4B2B546811BDB64DE7BDED3A05CB;
  }