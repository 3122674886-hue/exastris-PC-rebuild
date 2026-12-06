// UnityEngine.IMGUIModule.dll (36 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace UnityEngine
{
  // token 0x02000002
  public sealed class Event
  {
    // 0x04000001
    System.IntPtr m_Ptr;
    // 0x04000002
    UnityEngine.Event s_Current;
    // 0x04000003
    UnityEngine.Event s_MasterEvent;
    // 0x06000001  slot 65535  RVA 0x04947E0C
    public UnityEngine.EventType get_rawType();
    // 0x06000002  slot 65535  RVA 0x04947E4C
    public UnityEngine.Vector2 get_mousePosition();
    // 0x06000003  slot 65535  RVA 0x04947EF4
    public UnityEngine.Vector2 get_delta();
    // 0x06000004  slot 65535  RVA 0x04947F9C
    public UnityEngine.PointerType get_pointerType();
    // 0x06000005  slot 65535  RVA 0x04947FDC
    public int get_button();
    // 0x06000006  slot 65535  RVA 0x0494801C
    public UnityEngine.EventModifiers get_modifiers();
    // 0x06000007  slot 65535  RVA 0x0494805C
    public int get_clickCount();
    // 0x06000008  slot 65535  RVA 0x0494809C
    public char get_character();
    // 0x06000009  slot 65535  RVA 0x049480DC
    public UnityEngine.KeyCode get_keyCode();
    // 0x0600000A  slot 65535  RVA 0x0494811C
    public void set_displayIndex(int value);
    // 0x0600000B  slot 65535  RVA 0x0494816C
    public UnityEngine.EventType get_type();
    // 0x0600000C  slot 65535  RVA 0x049481AC
    public string get_commandName();
    // 0x0600000D  slot 65535  RVA 0x049481EC
    private void Internal_Use();
    // 0x0600000E  slot 65535  RVA 0x0494822C
    private static System.IntPtr Internal_Create(int displayIndex);
    // 0x0600000F  slot 65535  RVA 0x0494826C
    private static void Internal_Destroy(System.IntPtr ptr);
    // 0x06000010  slot 65535  RVA 0x049482AC
    public UnityEngine.EventType GetTypeForControl(int controlID);
    // 0x06000011  slot 65535  RVA 0x049482FC
    public static bool PopEvent(UnityEngine.Event outEvent);
    // 0x06000012  slot 65535  RVA 0x0494833C
    private static void Internal_SetNativeEvent(System.IntPtr ptr);
    // 0x06000013  slot 65535  RVA 0x0494837C
    internal static void Internal_MakeMasterEventCurrent(int displayIndex);
    // 0x06000014  slot 65535  RVA 0x049484D4
    public void .ctor();
    // 0x06000015  slot 65535  RVA 0x04948478
    public void .ctor(int displayIndex);
    // 0x06000016  slot 1  RVA 0x04948524
    protected virtual void Finalize();
    // 0x06000017  slot 65535  RVA 0x049485FC
    public bool get_shift();
    // 0x06000018  slot 65535  RVA 0x04948644
    public bool get_control();
    // 0x06000019  slot 65535  RVA 0x0494868C
    public bool get_alt();
    // 0x0600001A  slot 65535  RVA 0x049486D4
    public bool get_command();
    // 0x0600001B  slot 65535  RVA 0x0494871C
    public static UnityEngine.Event get_current();
    // 0x0600001C  slot 65535  RVA 0x04948768
    public bool get_isKey();
    // 0x0600001D  slot 65535  RVA 0x049487B8
    public bool get_isMouse();
    // 0x0600001E  slot 65535  RVA 0x04948820
    internal bool get_isDirectManipulationDevice();
    // 0x0600001F  slot 2  RVA 0x049488A0
    public virtual int GetHashCode();
    // 0x06000020  slot 0  RVA 0x0494898C
    public virtual bool Equals(object obj);
    // 0x06000021  slot 3  RVA 0x04948BCC
    public virtual string ToString();
    // 0x06000022  slot 65535  RVA 0x049494EC
    public void Use();
    // 0x06000023  slot 65535  RVA 0x04947EA4
    private void get_mousePosition_Injected(UnityEngine.Vector2 ret);
    // 0x06000024  slot 65535  RVA 0x04947F4C
    private void get_delta_Injected(UnityEngine.Vector2 ret);
    // 0x17000001
    public T rawType { get; set; }
    // 0x17000002
    public T mousePosition { get; set; }
    // 0x17000003
    public T delta { get; set; }
    // 0x17000004
    public T pointerType { get; set; }
    // 0x17000005
    public T button { get; set; }
    // 0x17000006
    public T modifiers { get; set; }
    // 0x17000007
    public T clickCount { get; set; }
    // 0x17000008
    public T character { get; set; }
    // 0x17000009
    public T keyCode { get; set; }
    // 0x1700000A
    public void displayIndex { get; set; }
    // 0x1700000B
    public T type { get; set; }
    // 0x1700000C
    public T commandName { get; set; }
    // 0x1700000D
    public ReturnType shift { get; set; }
    // 0x1700000E
    public ReturnType control { get; set; }
    // 0x1700000F
    public ReturnType alt { get; set; }
    // 0x17000010
    public ReturnType command { get; set; }
    // 0x17000011
    public T current { get; set; }
    // 0x17000012
    public T isKey { get; set; }
    // 0x17000013
    public FieldType isMouse { get; set; }
    // 0x17000014
    public FieldType isDirectManipulationDevice { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000003
  public sealed enum EventType
  {
    // 0x04000004
    int value__;
    // 0x04000005
    UnityEngine.EventType MouseDown;
    // 0x04000006
    UnityEngine.EventType MouseUp;
    // 0x04000007
    UnityEngine.EventType MouseMove;
    // 0x04000008
    UnityEngine.EventType MouseDrag;
    // 0x04000009
    UnityEngine.EventType KeyDown;
    // 0x0400000A
    UnityEngine.EventType KeyUp;
    // 0x0400000B
    UnityEngine.EventType ScrollWheel;
    // 0x0400000C
    UnityEngine.EventType Repaint;
    // 0x0400000D
    UnityEngine.EventType Layout;
    // 0x0400000E
    UnityEngine.EventType DragUpdated;
    // 0x0400000F
    UnityEngine.EventType DragPerform;
    // 0x04000010
    UnityEngine.EventType DragExited;
    // 0x04000011
    UnityEngine.EventType Ignore;
    // 0x04000012
    UnityEngine.EventType Used;
    // 0x04000013
    UnityEngine.EventType ValidateCommand;
    // 0x04000014
    UnityEngine.EventType ExecuteCommand;
    // 0x04000015
    UnityEngine.EventType ContextClick;
    // 0x04000016
    UnityEngine.EventType MouseEnterWindow;
    // 0x04000017
    UnityEngine.EventType MouseLeaveWindow;
    // 0x04000018
    UnityEngine.EventType TouchDown;
    // 0x04000019
    UnityEngine.EventType TouchUp;
    // 0x0400001A
    UnityEngine.EventType TouchMove;
    // 0x0400001B
    UnityEngine.EventType TouchEnter;
    // 0x0400001C
    UnityEngine.EventType TouchLeave;
    // 0x0400001D
    UnityEngine.EventType TouchStationary;
    // 0x0400001E
    UnityEngine.EventType mouseDown;
    // 0x0400001F
    UnityEngine.EventType mouseUp;
    // 0x04000020
    UnityEngine.EventType mouseMove;
    // 0x04000021
    UnityEngine.EventType mouseDrag;
    // 0x04000022
    UnityEngine.EventType keyDown;
    // 0x04000023
    UnityEngine.EventType keyUp;
    // 0x04000024
    UnityEngine.EventType scrollWheel;
    // 0x04000025
    UnityEngine.EventType repaint;
    // 0x04000026
    UnityEngine.EventType layout;
    // 0x04000027
    UnityEngine.EventType dragUpdated;
    // 0x04000028
    UnityEngine.EventType dragPerform;
    // 0x04000029
    UnityEngine.EventType ignore;
    // 0x0400002A
    UnityEngine.EventType used;
  }
}

namespace UnityEngine
{
  // token 0x02000004
  public sealed enum EventModifiers
  {
    // 0x0400002B
    int value__;
    // 0x0400002C
    UnityEngine.EventModifiers None;
    // 0x0400002D
    UnityEngine.EventModifiers Shift;
    // 0x0400002E
    UnityEngine.EventModifiers Control;
    // 0x0400002F
    UnityEngine.EventModifiers Alt;
    // 0x04000030
    UnityEngine.EventModifiers Command;
    // 0x04000031
    UnityEngine.EventModifiers Numeric;
    // 0x04000032
    UnityEngine.EventModifiers CapsLock;
    // 0x04000033
    UnityEngine.EventModifiers FunctionKey;
  }
}

namespace UnityEngine
{
  // token 0x02000005
  public sealed enum PointerType
  {
    // 0x04000034
    int value__;
    // 0x04000035
    UnityEngine.PointerType Mouse;
    // 0x04000036
    UnityEngine.PointerType Touch;
    // 0x04000037
    UnityEngine.PointerType Pen;
  }
}

  // token 0x02000007
  public sealed class WindowFunction : System.MulticastDelegate
  {
    // 0x06000065  slot 65535  RVA 0x04F45E00
    public void .ctor(object object, System.IntPtr method);
    // 0x06000066  slot 13  RVA 0x04F45E60
    public virtual void Invoke(int id);
    // 0x06000067  slot 14  RVA 0x04F4608C
    public virtual System.IAsyncResult BeginInvoke(int id, System.AsyncCallback callback, object object);
    // 0x06000068  slot 15  RVA 0x04F46114
    public virtual void EndInvoke(System.IAsyncResult result);
  }

namespace UnityEngine
{
  // token 0x02000006
  public class GUI
  {
    // 0x04000038
    int s_ScrollControlId;
    // 0x04000039
    int s_HotTextField;
    // 0x0400003A
    int s_BoxHash;
    // 0x0400003B
    int s_ButonHash;
    // 0x0400003C
    int s_RepeatButtonHash;
    // 0x0400003D
    int s_ToggleHash;
    // 0x0400003E
    int s_ButtonGridHash;
    // 0x0400003F
    int s_SliderHash;
    // 0x04000040
    int s_BeginGroupHash;
    // 0x04000041
    int s_ScrollviewHash;
    // 0x04000042
    int <scrollTroughSide>k__BackingField;
    // 0x04000043
    System.DateTime <nextScrollStepTime>k__BackingField;
    // 0x04000044
    UnityEngine.GUISkin s_Skin;
    // 0x04000045
    UnityEngine.Rect s_ToolTipRect;
    // 0x04000046
    UnityEngineInternal.GenericStack <scrollViewStates>k__BackingField;
    // 0x06000025  slot 65535  RVA 0x049497B0
    public static UnityEngine.Color get_color();
    // 0x06000026  slot 65535  RVA 0x04949884
    public static void set_color(UnityEngine.Color value);
    // 0x06000027  slot 65535  RVA 0x04949954
    public static bool get_changed();
    // 0x06000028  slot 65535  RVA 0x04949988
    public static void set_changed(bool value);
    // 0x06000029  slot 65535  RVA 0x049499C8
    public static void set_enabled(bool value);
    // 0x0600002A  slot 65535  RVA 0x04949A08
    internal static bool get_usePageScrollbars();
    // 0x0600002B  slot 65535  RVA 0x04949A3C
    internal static UnityEngine.Material get_blendMaterial();
    // 0x0600002C  slot 65535  RVA 0x04949A70
    internal static UnityEngine.Material get_blitMaterial();
    // 0x0600002D  slot 65535  RVA 0x04949AA4
    internal static UnityEngine.Material get_roundedRectMaterial();
    // 0x0600002E  slot 65535  RVA 0x04949AD8
    internal static UnityEngine.Material get_roundedRectWithColorPerBorderMaterial();
    // 0x0600002F  slot 65535  RVA 0x04949B0C
    internal static void GrabMouseControl(int id);
    // 0x06000030  slot 65535  RVA 0x04949B4C
    internal static bool HasMouseControl(int id);
    // 0x06000031  slot 65535  RVA 0x04949B8C
    internal static void ReleaseMouseControl();
    // 0x06000032  slot 65535  RVA 0x04949BC0
    public static void SetNextControlName(string name);
    // 0x06000033  slot 65535  RVA 0x04949C00
    public static string GetNameOfFocusedControl();
    // 0x06000034  slot 65535  RVA 0x04949C34
    public static void FocusControl(string name);
    // 0x06000035  slot 65535  RVA 0x04949C74
    internal static void InternalRepaintEditorWindow();
    // 0x06000036  slot 65535  RVA 0x04949CA8
    private static void .cctor();
    // 0x06000037  slot 65535  RVA 0x04949F54
    internal static int get_scrollTroughSide();
    // 0x06000038  slot 65535  RVA 0x04949FB8
    internal static void set_scrollTroughSide(int value);
    // 0x06000039  slot 65535  RVA 0x0494A020
    internal static System.DateTime get_nextScrollStepTime();
    // 0x0600003A  slot 65535  RVA 0x0494A084
    internal static void set_nextScrollStepTime(System.DateTime value);
    // 0x0600003B  slot 65535  RVA 0x0494A0EC
    public static void set_skin(UnityEngine.GUISkin value);
    // 0x0600003C  slot 65535  RVA 0x0494A32C
    public static UnityEngine.GUISkin get_skin();
    // 0x0600003D  slot 65535  RVA 0x0494A248
    internal static void DoSetSkin(UnityEngine.GUISkin newSkin);
    // 0x0600003E  slot 65535  RVA 0x0494A548
    public static UnityEngine.Matrix4x4 get_matrix();
    // 0x0600003F  slot 65535  RVA 0x0494A630
    public static void set_matrix(UnityEngine.Matrix4x4 value);
    // 0x06000040  slot 65535  RVA 0x0494A6C8
    public static void Label(UnityEngine.Rect position, string text);
    // 0x06000041  slot 65535  RVA 0x0494A930
    public static void Label(UnityEngine.Rect position, UnityEngine.GUIContent content);
    // 0x06000042  slot 65535  RVA 0x0494A9D8
    public static void Label(UnityEngine.Rect position, string text, UnityEngine.GUIStyle style);
    // 0x06000043  slot 65535  RVA 0x0494A860
    public static void Label(UnityEngine.Rect position, UnityEngine.GUIContent content, UnityEngine.GUIStyle style);
    // 0x06000044  slot 65535  RVA 0x0494AD58
    public static void DrawTexture(UnityEngine.Rect position, UnityEngine.Texture image);
    // 0x06000045  slot 65535  RVA 0x0494ADEC
    public static void DrawTexture(UnityEngine.Rect position, UnityEngine.Texture image, UnityEngine.ScaleMode scaleMode);
    // 0x06000046  slot 65535  RVA 0x0494AE90
    public static void DrawTexture(UnityEngine.Rect position, UnityEngine.Texture image, UnityEngine.ScaleMode scaleMode, bool alphaBlend);
    // 0x06000047  slot 65535  RVA 0x0494AF3C
    public static void DrawTexture(UnityEngine.Rect position, UnityEngine.Texture image, UnityEngine.ScaleMode scaleMode, bool alphaBlend, float imageAspect);
    // 0x06000048  slot 65535  RVA 0x0494B014
    public static void DrawTexture(UnityEngine.Rect position, UnityEngine.Texture image, UnityEngine.ScaleMode scaleMode, bool alphaBlend, float imageAspect, UnityEngine.Color color, float borderWidth, float borderRadius);
    // 0x06000049  slot 65535  RVA 0x0494B130
    public static void DrawTexture(UnityEngine.Rect position, UnityEngine.Texture image, UnityEngine.ScaleMode scaleMode, bool alphaBlend, float imageAspect, UnityEngine.Color color, UnityEngine.Vector4 borderWidths, float borderRadius);
    // 0x0600004A  slot 65535  RVA 0x0494B278
    public static void DrawTexture(UnityEngine.Rect position, UnityEngine.Texture image, UnityEngine.ScaleMode scaleMode, bool alphaBlend, float imageAspect, UnityEngine.Color color, UnityEngine.Vector4 borderWidths, UnityEngine.Vector4 borderRadiuses);
    // 0x0600004B  slot 65535  RVA 0x0494B3DC
    internal static void DrawTexture(UnityEngine.Rect position, UnityEngine.Texture image, UnityEngine.ScaleMode scaleMode, bool alphaBlend, float imageAspect, UnityEngine.Color color, UnityEngine.Vector4 borderWidths, UnityEngine.Vector4 borderRadiuses, bool drawSmoothCorners);
    // 0x0600004C  slot 65535  RVA 0x0494B528
    internal static void DrawTexture(UnityEngine.Rect position, UnityEngine.Texture image, UnityEngine.ScaleMode scaleMode, bool alphaBlend, float imageAspect, UnityEngine.Color leftColor, UnityEngine.Color topColor, UnityEngine.Color rightColor, UnityEngine.Color bottomColor, UnityEngine.Vector4 borderWidths, UnityEngine.Vector4 borderRadiuses, bool drawSmoothCorners);
    // 0x0600004D  slot 65535  RVA 0x0494BBF0
    internal static bool CalculateScaledTextureRects(UnityEngine.Rect position, UnityEngine.ScaleMode scaleMode, float imageAspect, UnityEngine.Rect outScreenRect, UnityEngine.Rect outSourceRect);
    // 0x0600004E  slot 65535  RVA 0x0494BE54
    public static void Box(UnityEngine.Rect position, UnityEngine.GUIContent content);
    // 0x0600004F  slot 65535  RVA 0x0494BF04
    public static void Box(UnityEngine.Rect position, UnityEngine.GUIContent content, UnityEngine.GUIStyle style);
    // 0x06000050  slot 65535  RVA 0x0494C24C
    public static bool Button(UnityEngine.Rect position, UnityEngine.GUIContent content);
    // 0x06000051  slot 65535  RVA 0x0494C3F4
    public static bool Button(UnityEngine.Rect position, string text, UnityEngine.GUIStyle style);
    // 0x06000052  slot 65535  RVA 0x0494C2FC
    public static bool Button(UnityEngine.Rect position, UnityEngine.GUIContent content, UnityEngine.GUIStyle style);
    // 0x06000053  slot 65535  RVA 0x0494C584
    internal static bool Button(UnityEngine.Rect position, int id, UnityEngine.GUIContent content, UnityEngine.GUIStyle style);
    // 0x06000054  slot 65535  RVA 0x0494C778
    private static bool DoRepeatButton(UnityEngine.Rect position, UnityEngine.GUIContent content, UnityEngine.GUIStyle style, UnityEngine.FocusType focusType);
    // 0x06000055  slot 65535  RVA 0x0494CBCC
    internal static bool DoControl(UnityEngine.Rect position, int id, bool on, bool hover, UnityEngine.GUIContent content, UnityEngine.GUIStyle style);
    // 0x06000056  slot 65535  RVA 0x0494AAB4
    private static void DoLabel(UnityEngine.Rect position, UnityEngine.GUIContent content, UnityEngine.GUIStyle style);
    // 0x06000057  slot 65535  RVA 0x0494C65C
    internal static bool DoButton(UnityEngine.Rect position, int id, UnityEngine.GUIContent content, UnityEngine.GUIStyle style);
    // 0x06000058  slot 65535  RVA 0x0494D308
    public static float Slider(UnityEngine.Rect position, float value, float size, float start, float end, UnityEngine.GUIStyle slider, UnityEngine.GUIStyle thumb, bool horiz, int id, UnityEngine.GUIStyle thumbExtent);
    // 0x06000059  slot 65535  RVA 0x0494D548
    public static float HorizontalScrollbar(UnityEngine.Rect position, float value, float size, float leftValue, float rightValue, UnityEngine.GUIStyle style);
    // 0x0600005A  slot 65535  RVA 0x0494E1C4
    internal static bool ScrollerRepeatButton(int scrollerID, UnityEngine.Rect rect, UnityEngine.GUIStyle style);
    // 0x0600005B  slot 65535  RVA 0x0494E510
    public static float VerticalScrollbar(UnityEngine.Rect position, float value, float size, float topValue, float bottomValue, UnityEngine.GUIStyle style);
    // 0x0600005C  slot 65535  RVA 0x0494DADC
    internal static float Scroller(UnityEngine.Rect position, float value, float size, float leftValue, float rightValue, UnityEngine.GUIStyle slider, UnityEngine.GUIStyle thumb, UnityEngine.GUIStyle leftButton, UnityEngine.GUIStyle rightButton, bool horiz);
    // 0x0600005D  slot 65535  RVA 0x0494E7D4
    internal static UnityEngineInternal.GenericStack get_scrollViewStates();
    // 0x0600005E  slot 65535  RVA 0x0494E838
    public static UnityEngine.Vector2 BeginScrollView(UnityEngine.Rect position, UnityEngine.Vector2 scrollPosition, UnityEngine.Rect viewRect, bool alwaysShowHorizontal, bool alwaysShowVertical);
    // 0x0600005F  slot 65535  RVA 0x0494F748
    public static UnityEngine.Vector2 BeginScrollView(UnityEngine.Rect position, UnityEngine.Vector2 scrollPosition, UnityEngine.Rect viewRect, bool alwaysShowHorizontal, bool alwaysShowVertical, UnityEngine.GUIStyle horizontalScrollbar, UnityEngine.GUIStyle verticalScrollbar);
    // 0x06000060  slot 65535  RVA 0x0494E950
    internal static UnityEngine.Vector2 BeginScrollView(UnityEngine.Rect position, UnityEngine.Vector2 scrollPosition, UnityEngine.Rect viewRect, bool alwaysShowHorizontal, bool alwaysShowVertical, UnityEngine.GUIStyle horizontalScrollbar, UnityEngine.GUIStyle verticalScrollbar, UnityEngine.GUIStyle background);
    // 0x06000061  slot 65535  RVA 0x0494FAC4
    public static void EndScrollView(bool handleScrollWheel);
    // 0x06000062  slot 65535  RVA 0x04950748
    internal static void CallWindowDelegate(WindowFunction func, int id, int instanceID, UnityEngine.GUISkin _skin, int forceRect, float width, float height, UnityEngine.GUIStyle style);
    // 0x06000063  slot 65535  RVA 0x04949844
    private static void get_color_Injected(UnityEngine.Color ret);
    // 0x06000064  slot 65535  RVA 0x04949914
    private static void set_color_Injected(UnityEngine.Color value);
    // 0x17000015
    public T color { get; set; }
    // 0x17000016
    public T changed { get; set; }
    // 0x17000017
    public void enabled { get; set; }
    // 0x17000018
    public T usePageScrollbars { get; set; }
    // 0x17000019
    public T blendMaterial { get; set; }
    // 0x1700001A
    public T blitMaterial { get; set; }
    // 0x1700001B
    public T roundedRectMaterial { get; set; }
    // 0x1700001C
    public T roundedRectWithColorPerBorderMaterial { get; set; }
    // 0x1700001D
    public FieldType scrollTroughSide { get; set; }
    // 0x1700001E
    public FieldType nextScrollStepTime { get; set; }
    // 0x1700001F
    public ReturnType skin { get; set; }
    // 0x17000020
    public ReturnType matrix { get; set; }
    // 0x17000021
    public T scrollViewStates { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000008
  internal sealed class GUIClip
  {
    // 0x06000069  slot 65535  RVA 0x0494D1DC
    internal static UnityEngine.Rect get_visibleRect();
    // 0x0600006A  slot 65535  RVA 0x04951320
    internal static void Internal_Push(UnityEngine.Rect screenRect, UnityEngine.Vector2 scrollOffset, UnityEngine.Vector2 renderOffset, bool resetOffset);
    // 0x0600006B  slot 65535  RVA 0x049513F0
    internal static void Internal_Pop();
    // 0x0600006C  slot 65535  RVA 0x04951424
    private static UnityEngine.Vector2 Unclip_Vector2(UnityEngine.Vector2 pos);
    // 0x0600006D  slot 65535  RVA 0x0494A5C8
    internal static UnityEngine.Matrix4x4 GetMatrix();
    // 0x0600006E  slot 65535  RVA 0x0494A688
    internal static void SetMatrix(UnityEngine.Matrix4x4 m);
    // 0x0600006F  slot 65535  RVA 0x0494FABC
    internal static void Push(UnityEngine.Rect screenRect, UnityEngine.Vector2 scrollOffset, UnityEngine.Vector2 renderOffset, bool resetOffset);
    // 0x06000070  slot 65535  RVA 0x04950714
    internal static void Pop();
    // 0x06000071  slot 65535  RVA 0x04951548
    public static UnityEngine.Vector2 Unclip(UnityEngine.Vector2 pos);
    // 0x06000072  slot 65535  RVA 0x049512E0
    private static void get_visibleRect_Injected(UnityEngine.Rect ret);
    // 0x06000073  slot 65535  RVA 0x04951388
    private static void Internal_Push_Injected(UnityEngine.Rect screenRect, UnityEngine.Vector2 scrollOffset, UnityEngine.Vector2 renderOffset, bool resetOffset);
    // 0x06000074  slot 65535  RVA 0x04951478
    private static void Unclip_Vector2_Injected(UnityEngine.Vector2 pos, UnityEngine.Vector2 ret);
    // 0x06000075  slot 65535  RVA 0x049514C8
    private static void GetMatrix_Injected(UnityEngine.Matrix4x4 ret);
    // 0x06000076  slot 65535  RVA 0x04951508
    private static void SetMatrix_Injected(UnityEngine.Matrix4x4 m);
    // 0x17000022
    public T visibleRect { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000009
  public class GUIContent
  {
    // 0x04000047
    string m_Text;
    // 0x04000048
    UnityEngine.Texture m_Image;
    // 0x04000049
    string m_Tooltip;
    // 0x0400004A
    UnityEngine.GUIContent s_Text;
    // 0x0400004B
    UnityEngine.GUIContent s_Image;
    // 0x0400004C
    UnityEngine.GUIContent s_TextImage;
    // 0x0400004D
    UnityEngine.GUIContent none;
    // 0x06000077  slot 65535  RVA 0x0495154C
    public string get_text();
    // 0x06000078  slot 65535  RVA 0x04951554
    public void set_text(string value);
    // 0x06000079  slot 65535  RVA 0x0495155C
    public void set_image(UnityEngine.Texture value);
    // 0x0600007A  slot 65535  RVA 0x0494D1D4
    public string get_tooltip();
    // 0x0600007B  slot 65535  RVA 0x04951564
    public void set_tooltip(string value);
    // 0x0600007C  slot 65535  RVA 0x0495156C
    public void .ctor();
    // 0x0600007D  slot 65535  RVA 0x049515D4
    public void .ctor(string text);
    // 0x0600007E  slot 65535  RVA 0x0495163C
    public void .ctor(string text, UnityEngine.Texture image, string tooltip);
    // 0x0600007F  slot 65535  RVA 0x049516CC
    public void .ctor(UnityEngine.GUIContent src);
    // 0x06000080  slot 65535  RVA 0x0494A7AC
    internal static UnityEngine.GUIContent Temp(string t);
    // 0x06000081  slot 65535  RVA 0x04951764
    internal static void ClearStaticCache();
    // 0x06000082  slot 65535  RVA 0x0495184C
    private static void .cctor();
    // 0x17000023
    public T text { get; set; }
    // 0x17000024
    public void image { get; set; }
    // 0x17000025
    public T tooltip { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x0200000A
  public sealed enum ScaleMode
  {
    // 0x0400004E
    int value__;
    // 0x0400004F
    UnityEngine.ScaleMode StretchToFill;
    // 0x04000050
    UnityEngine.ScaleMode ScaleAndCrop;
    // 0x04000051
    UnityEngine.ScaleMode ScaleToFit;
  }
}

namespace UnityEngine
{
  // token 0x0200000B
  public sealed enum FocusType
  {
    // 0x04000052
    int value__;
    // 0x04000053
    UnityEngine.FocusType Native;
    // 0x04000054
    UnityEngine.FocusType Keyboard;
    // 0x04000055
    UnityEngine.FocusType Passive;
  }
}

namespace UnityEngine
{
  // token 0x0200000C
  public class GUILayout
  {
    // 0x06000083  slot 65535  RVA 0x0495190C
    public static void Label(string text, UnityEngine.GUIStyle style, UnityEngine.GUILayoutOption[] options);
    // 0x06000084  slot 65535  RVA 0x04951988
    private static void DoLabel(UnityEngine.GUIContent content, UnityEngine.GUIStyle style, UnityEngine.GUILayoutOption[] options);
    // 0x06000085  slot 65535  RVA 0x04951AE0
    public static void Space(float pixels);
    // 0x06000086  slot 65535  RVA 0x04951F40
    public static void BeginVertical(UnityEngine.GUILayoutOption[] options);
    // 0x06000087  slot 65535  RVA 0x049521BC
    public static void BeginVertical(UnityEngine.GUIStyle style, UnityEngine.GUILayoutOption[] options);
    // 0x06000088  slot 65535  RVA 0x04951FE8
    public static void BeginVertical(UnityEngine.GUIContent content, UnityEngine.GUIStyle style, UnityEngine.GUILayoutOption[] options);
    // 0x06000089  slot 65535  RVA 0x04952530
    public static void EndVertical();
    // 0x0600008A  slot 65535  RVA 0x04950C70
    public static UnityEngine.GUILayoutOption Width(float width);
    // 0x0600008B  slot 65535  RVA 0x049527DC
    public static UnityEngine.GUILayoutOption MinWidth(float minWidth);
    // 0x0600008C  slot 65535  RVA 0x04952878
    public static UnityEngine.GUILayoutOption MaxWidth(float maxWidth);
    // 0x0600008D  slot 65535  RVA 0x04950D08
    public static UnityEngine.GUILayoutOption Height(float height);
    // 0x0600008E  slot 65535  RVA 0x04952914
    public static UnityEngine.GUILayoutOption MinHeight(float minHeight);
    // 0x0600008F  slot 65535  RVA 0x049529B0
    public static UnityEngine.GUILayoutOption MaxHeight(float maxHeight);
    // 0x06000090  slot 65535  RVA 0x04952A4C
    public static UnityEngine.GUILayoutOption ExpandWidth(bool expand);
    // 0x06000091  slot 65535  RVA 0x04952AEC
    public static UnityEngine.GUILayoutOption ExpandHeight(bool expand);
  }
}

  // token 0x0200000E
  internal sealed enum Type
  {
    // 0x04000058
    int value__;
    // 0x04000059
    Type fixedWidth;
    // 0x0400005A
    Type fixedHeight;
    // 0x0400005B
    Type minWidth;
    // 0x0400005C
    Type maxWidth;
    // 0x0400005D
    Type minHeight;
    // 0x0400005E
    Type maxHeight;
    // 0x0400005F
    Type stretchWidth;
    // 0x04000060
    Type stretchHeight;
    // 0x04000061
    Type alignStart;
    // 0x04000062
    Type alignMiddle;
    // 0x04000063
    Type alignEnd;
    // 0x04000064
    Type alignJustify;
    // 0x04000065
    Type equalSize;
    // 0x04000066
    Type spacing;
  }

namespace UnityEngine
{
  // token 0x0200000D
  public sealed class GUILayoutOption
  {
    // 0x04000056
    Type type;
    // 0x04000057
    object value;
    // 0x06000092  slot 65535  RVA 0x049527A0
    internal void .ctor(Type type, object value);
  }
}

  // token 0x02000010
  internal sealed class LayoutCache
  {
    // 0x0400006C
    int <id>k__BackingField;
    // 0x0400006D
    UnityEngine.GUILayoutGroup topLevel;
    // 0x0400006E
    UnityEngineInternal.GenericStack layoutGroups;
    // 0x0400006F
    UnityEngine.GUILayoutGroup windows;
    // 0x060000A7  slot 65535  RVA 0x04F46120
    private void set_id(int value);
    // 0x060000A8  slot 65535  RVA 0x04F46128
    internal void .ctor(int instanceID);
    // 0x17000027
    public void id { get; set; }
  }

namespace UnityEngine
{
  // token 0x0200000F
  public class GUILayoutUtility
  {
    // 0x04000067
    System.Collections.Generic.Dictionary<int, LayoutCache> s_StoredLayouts;
    // 0x04000068
    System.Collections.Generic.Dictionary<int, LayoutCache> s_StoredWindows;
    // 0x04000069
    LayoutCache current;
    // 0x0400006A
    UnityEngine.Rect kDummyRect;
    // 0x0400006B
    UnityEngine.GUIStyle s_SpaceStyle;
    // 0x06000093  slot 65535  RVA 0x049563E4
    private static UnityEngine.Rect Internal_GetWindowRect(int windowID);
    // 0x06000094  slot 65535  RVA 0x049564D0
    private static void Internal_MoveWindow(int windowID, UnityEngine.Rect r);
    // 0x06000095  slot 65535  RVA 0x04950ADC
    internal static LayoutCache SelectIDList(int instanceID, bool isWindow);
    // 0x06000096  slot 65535  RVA 0x049565B8
    internal static void Begin(int instanceID);
    // 0x06000097  slot 65535  RVA 0x04950DA4
    internal static void BeginWindow(int windowID, UnityEngine.GUIStyle style, UnityEngine.GUILayoutOption[] options);
    // 0x06000098  slot 65535  RVA 0x0495107C
    internal static void Layout();
    // 0x06000099  slot 65535  RVA 0x04956BA4
    internal static void LayoutFromEditorWindow();
    // 0x0600009A  slot 65535  RVA 0x04956808
    internal static void LayoutFreeGroup(UnityEngine.GUILayoutGroup toplevel);
    // 0x0600009B  slot 65535  RVA 0x049569A8
    private static void LayoutSingleGroup(UnityEngine.GUILayoutGroup i);
    // 0x0600009C  slot 65535  RVA 0x04956DD8
    private static UnityEngine.GUILayoutGroup CreateGUILayoutGroupInstanceOfType(System.Type LayoutType);
    // 0x0600009D  slot 65535  RVA 0x04952238
    internal static UnityEngine.GUILayoutGroup BeginLayoutGroup(UnityEngine.GUIStyle style, UnityEngine.GUILayoutOption[] options, System.Type layoutType);
    // 0x0600009E  slot 65535  RVA 0x04952588
    internal static void EndLayoutGroup();
    // 0x0600009F  slot 65535  RVA 0x04951A68
    public static UnityEngine.Rect GetRect(UnityEngine.GUIContent content, UnityEngine.GUIStyle style, UnityEngine.GUILayoutOption[] options);
    // 0x060000A0  slot 65535  RVA 0x04956F28
    private static UnityEngine.Rect DoGetRect(UnityEngine.GUIContent content, UnityEngine.GUIStyle style, UnityEngine.GUILayoutOption[] options);
    // 0x060000A1  slot 65535  RVA 0x04951EB0
    public static UnityEngine.Rect GetRect(float width, float height, UnityEngine.GUIStyle style, UnityEngine.GUILayoutOption[] options);
    // 0x060000A2  slot 65535  RVA 0x0495745C
    private static UnityEngine.Rect DoGetRect(float minWidth, float maxWidth, float minHeight, float maxHeight, UnityEngine.GUIStyle style, UnityEngine.GUILayoutOption[] options);
    // 0x060000A3  slot 65535  RVA 0x04951D98
    internal static UnityEngine.GUIStyle get_spaceStyle();
    // 0x060000A4  slot 65535  RVA 0x0495774C
    private static void .cctor();
    // 0x060000A5  slot 65535  RVA 0x04956480
    private static void Internal_GetWindowRect_Injected(int windowID, UnityEngine.Rect ret);
    // 0x060000A6  slot 65535  RVA 0x04956568
    private static void Internal_MoveWindow_Injected(int windowID, UnityEngine.Rect r);
    // 0x17000026
    public ReturnType spaceStyle { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000011
  public sealed class GUISettings
  {
    // 0x04000070
    bool m_DoubleClickSelectsWord;
    // 0x04000071
    bool m_TripleClickSelectsLine;
    // 0x04000072
    UnityEngine.Color m_CursorColor;
    // 0x04000073
    float m_CursorFlashSpeed;
    // 0x04000074
    UnityEngine.Color m_SelectionColor;
    // 0x060000A9  slot 65535  RVA 0x04957DA4
    public void .ctor();
  }
}

  // token 0x02000013
  internal sealed class SkinChangedDelegate : System.MulticastDelegate
  {
    // 0x060000E7  slot 65535  RVA 0x04F46200
    public void .ctor(object object, System.IntPtr method);
    // 0x060000E8  slot 13  RVA 0x04F46260
    public virtual void Invoke();
    // 0x060000E9  slot 14  RVA 0x04F4646C
    public virtual System.IAsyncResult BeginInvoke(System.AsyncCallback callback, object object);
    // 0x060000EA  slot 15  RVA 0x04F46498
    public virtual void EndInvoke(System.IAsyncResult result);
  }

namespace UnityEngine
{
  // token 0x02000012
  public sealed class GUISkin : UnityEngine.ScriptableObject
  {
    // 0x04000075
    UnityEngine.Font m_Font;
    // 0x04000076
    UnityEngine.GUIStyle m_box;
    // 0x04000077
    UnityEngine.GUIStyle m_button;
    // 0x04000078
    UnityEngine.GUIStyle m_toggle;
    // 0x04000079
    UnityEngine.GUIStyle m_label;
    // 0x0400007A
    UnityEngine.GUIStyle m_textField;
    // 0x0400007B
    UnityEngine.GUIStyle m_textArea;
    // 0x0400007C
    UnityEngine.GUIStyle m_window;
    // 0x0400007D
    UnityEngine.GUIStyle m_horizontalSlider;
    // 0x0400007E
    UnityEngine.GUIStyle m_horizontalSliderThumb;
    // 0x0400007F
    UnityEngine.GUIStyle m_horizontalSliderThumbExtent;
    // 0x04000080
    UnityEngine.GUIStyle m_verticalSlider;
    // 0x04000081
    UnityEngine.GUIStyle m_verticalSliderThumb;
    // 0x04000082
    UnityEngine.GUIStyle m_verticalSliderThumbExtent;
    // 0x04000083
    UnityEngine.GUIStyle m_SliderMixed;
    // 0x04000084
    UnityEngine.GUIStyle m_horizontalScrollbar;
    // 0x04000085
    UnityEngine.GUIStyle m_horizontalScrollbarThumb;
    // 0x04000086
    UnityEngine.GUIStyle m_horizontalScrollbarLeftButton;
    // 0x04000087
    UnityEngine.GUIStyle m_horizontalScrollbarRightButton;
    // 0x04000088
    UnityEngine.GUIStyle m_verticalScrollbar;
    // 0x04000089
    UnityEngine.GUIStyle m_verticalScrollbarThumb;
    // 0x0400008A
    UnityEngine.GUIStyle m_verticalScrollbarUpButton;
    // 0x0400008B
    UnityEngine.GUIStyle m_verticalScrollbarDownButton;
    // 0x0400008C
    UnityEngine.GUIStyle m_ScrollView;
    // 0x0400008D
    UnityEngine.GUIStyle[] m_CustomStyles;
    // 0x0400008E
    UnityEngine.GUISettings m_Settings;
    // 0x0400008F
    UnityEngine.GUIStyle ms_Error;
    // 0x04000090
    System.Collections.Generic.Dictionary<string, UnityEngine.GUIStyle> m_Styles;
    // 0x04000091
    SkinChangedDelegate m_SkinChanged;
    // 0x04000092
    UnityEngine.GUISkin current;
    // 0x060000AA  slot 65535  RVA 0x04957E18
    public void .ctor();
    // 0x060000AB  slot 65535  RVA 0x04957EA0
    internal void OnEnable();
    // 0x060000AC  slot 65535  RVA 0x04957F2C
    internal static void CleanupRoots();
    // 0x060000AD  slot 65535  RVA 0x04957F80
    public UnityEngine.Font get_font();
    // 0x060000AE  slot 65535  RVA 0x04957F88
    public void set_font(UnityEngine.Font value);
    // 0x060000AF  slot 65535  RVA 0x0494BEFC
    public UnityEngine.GUIStyle get_box();
    // 0x060000B0  slot 65535  RVA 0x049580C4
    public void set_box(UnityEngine.GUIStyle value);
    // 0x060000B1  slot 65535  RVA 0x0494A858
    public UnityEngine.GUIStyle get_label();
    // 0x060000B2  slot 65535  RVA 0x049580CC
    public void set_label(UnityEngine.GUIStyle value);
    // 0x060000B3  slot 65535  RVA 0x049580D4
    public UnityEngine.GUIStyle get_textField();
    // 0x060000B4  slot 65535  RVA 0x049580DC
    public void set_textField(UnityEngine.GUIStyle value);
    // 0x060000B5  slot 65535  RVA 0x049580E4
    public UnityEngine.GUIStyle get_textArea();
    // 0x060000B6  slot 65535  RVA 0x049580EC
    public void set_textArea(UnityEngine.GUIStyle value);
    // 0x060000B7  slot 65535  RVA 0x0494C2F4
    public UnityEngine.GUIStyle get_button();
    // 0x060000B8  slot 65535  RVA 0x049580F4
    public void set_button(UnityEngine.GUIStyle value);
    // 0x060000B9  slot 65535  RVA 0x049580FC
    public UnityEngine.GUIStyle get_toggle();
    // 0x060000BA  slot 65535  RVA 0x04958104
    public void set_toggle(UnityEngine.GUIStyle value);
    // 0x060000BB  slot 65535  RVA 0x0495810C
    public UnityEngine.GUIStyle get_window();
    // 0x060000BC  slot 65535  RVA 0x04958114
    public void set_window(UnityEngine.GUIStyle value);
    // 0x060000BD  slot 65535  RVA 0x0495811C
    public UnityEngine.GUIStyle get_horizontalSlider();
    // 0x060000BE  slot 65535  RVA 0x04958124
    public void set_horizontalSlider(UnityEngine.GUIStyle value);
    // 0x060000BF  slot 65535  RVA 0x0495812C
    public UnityEngine.GUIStyle get_horizontalSliderThumb();
    // 0x060000C0  slot 65535  RVA 0x04958134
    public void set_horizontalSliderThumb(UnityEngine.GUIStyle value);
    // 0x060000C1  slot 65535  RVA 0x0495813C
    internal UnityEngine.GUIStyle get_horizontalSliderThumbExtent();
    // 0x060000C2  slot 65535  RVA 0x04958144
    internal void set_horizontalSliderThumbExtent(UnityEngine.GUIStyle value);
    // 0x060000C3  slot 65535  RVA 0x0495814C
    internal UnityEngine.GUIStyle get_sliderMixed();
    // 0x060000C4  slot 65535  RVA 0x04958154
    internal void set_sliderMixed(UnityEngine.GUIStyle value);
    // 0x060000C5  slot 65535  RVA 0x0495815C
    public UnityEngine.GUIStyle get_verticalSlider();
    // 0x060000C6  slot 65535  RVA 0x04958164
    public void set_verticalSlider(UnityEngine.GUIStyle value);
    // 0x060000C7  slot 65535  RVA 0x0495816C
    public UnityEngine.GUIStyle get_verticalSliderThumb();
    // 0x060000C8  slot 65535  RVA 0x04958174
    public void set_verticalSliderThumb(UnityEngine.GUIStyle value);
    // 0x060000C9  slot 65535  RVA 0x0495817C
    internal UnityEngine.GUIStyle get_verticalSliderThumbExtent();
    // 0x060000CA  slot 65535  RVA 0x04958184
    internal void set_verticalSliderThumbExtent(UnityEngine.GUIStyle value);
    // 0x060000CB  slot 65535  RVA 0x0494E938
    public UnityEngine.GUIStyle get_horizontalScrollbar();
    // 0x060000CC  slot 65535  RVA 0x0495818C
    public void set_horizontalScrollbar(UnityEngine.GUIStyle value);
    // 0x060000CD  slot 65535  RVA 0x04958194
    public UnityEngine.GUIStyle get_horizontalScrollbarThumb();
    // 0x060000CE  slot 65535  RVA 0x0495819C
    public void set_horizontalScrollbarThumb(UnityEngine.GUIStyle value);
    // 0x060000CF  slot 65535  RVA 0x049581A4
    public UnityEngine.GUIStyle get_horizontalScrollbarLeftButton();
    // 0x060000D0  slot 65535  RVA 0x049581AC
    public void set_horizontalScrollbarLeftButton(UnityEngine.GUIStyle value);
    // 0x060000D1  slot 65535  RVA 0x049581B4
    public UnityEngine.GUIStyle get_horizontalScrollbarRightButton();
    // 0x060000D2  slot 65535  RVA 0x049581BC
    public void set_horizontalScrollbarRightButton(UnityEngine.GUIStyle value);
    // 0x060000D3  slot 65535  RVA 0x0494E940
    public UnityEngine.GUIStyle get_verticalScrollbar();
    // 0x060000D4  slot 65535  RVA 0x049581C4
    public void set_verticalScrollbar(UnityEngine.GUIStyle value);
    // 0x060000D5  slot 65535  RVA 0x049581CC
    public UnityEngine.GUIStyle get_verticalScrollbarThumb();
    // 0x060000D6  slot 65535  RVA 0x049581D4
    public void set_verticalScrollbarThumb(UnityEngine.GUIStyle value);
    // 0x060000D7  slot 65535  RVA 0x049581DC
    public UnityEngine.GUIStyle get_verticalScrollbarUpButton();
    // 0x060000D8  slot 65535  RVA 0x049581E4
    public void set_verticalScrollbarUpButton(UnityEngine.GUIStyle value);
    // 0x060000D9  slot 65535  RVA 0x049581EC
    public UnityEngine.GUIStyle get_verticalScrollbarDownButton();
    // 0x060000DA  slot 65535  RVA 0x049581F4
    public void set_verticalScrollbarDownButton(UnityEngine.GUIStyle value);
    // 0x060000DB  slot 65535  RVA 0x0494E948
    public UnityEngine.GUIStyle get_scrollView();
    // 0x060000DC  slot 65535  RVA 0x049581FC
    public void set_scrollView(UnityEngine.GUIStyle value);
    // 0x060000DD  slot 65535  RVA 0x04958204
    public UnityEngine.GUIStyle[] get_customStyles();
    // 0x060000DE  slot 65535  RVA 0x0495820C
    public void set_customStyles(UnityEngine.GUIStyle[] value);
    // 0x060000DF  slot 65535  RVA 0x04958214
    public UnityEngine.GUISettings get_settings();
    // 0x060000E0  slot 65535  RVA 0x0495821C
    internal static UnityEngine.GUIStyle get_error();
    // 0x060000E1  slot 65535  RVA 0x04957EA4
    internal void Apply();
    // 0x060000E2  slot 65535  RVA 0x04958360
    private void BuildStyleCache();
    // 0x060000E3  slot 65535  RVA 0x0494D7DC
    public UnityEngine.GUIStyle GetStyle(string styleName);
    // 0x060000E4  slot 65535  RVA 0x04959354
    public UnityEngine.GUIStyle FindStyle(string styleName);
    // 0x060000E5  slot 65535  RVA 0x0494A474
    internal void MakeCurrent();
    // 0x060000E6  slot 65535  RVA 0x049593E0
    public System.Collections.IEnumerator GetEnumerator();
    // 0x17000028
    public T font { get; set; }
    // 0x17000029
    public T box { get; set; }
    // 0x1700002A
    public T label { get; set; }
    // 0x1700002B
    public T textField { get; set; }
    // 0x1700002C
    public T textArea { get; set; }
    // 0x1700002D
    public ArrayType button { get; set; }
    // 0x1700002E
    public ReturnType toggle { get; set; }
    // 0x1700002F
    public FieldType window { get; set; }
    // 0x17000030
    public FieldType horizontalSlider { get; set; }
    // 0x17000031
    public ReturnType horizontalSliderThumb { get; set; }
    // 0x17000032
    public ReturnType horizontalSliderThumbExtent { get; set; }
    // 0x17000033
    public ReturnType sliderMixed { get; set; }
    // 0x17000034
    public T verticalSlider { get; set; }
    // 0x17000035
    public FieldType verticalSliderThumb { get; set; }
    // 0x17000036
    public FieldType verticalSliderThumbExtent { get; set; }
    // 0x17000037
    public U horizontalScrollbar { get; set; }
    // 0x17000038
    public T horizontalScrollbarThumb { get; set; }
    // 0x17000039
    public T horizontalScrollbarLeftButton { get; set; }
    // 0x1700003A
    public T horizontalScrollbarRightButton { get; set; }
    // 0x1700003B
    public T verticalScrollbar { get; set; }
    // 0x1700003C
    public T verticalScrollbarThumb { get; set; }
    // 0x1700003D
    public T verticalScrollbarUpButton { get; set; }
    // 0x1700003E
    public T verticalScrollbarDownButton { get; set; }
    // 0x1700003F
    public T scrollView { get; set; }
    // 0x17000040
    public T customStyles { get; set; }
    // 0x17000041
    public T settings { get; set; }
    // 0x17000042
    public T error { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000014
  internal class GUIStateObjects
  {
    // 0x04000093
    System.Collections.Generic.Dictionary<int, object> s_StateCache;
    // 0x060000EB  slot 65535  RVA 0x049594A4
    internal static object GetStateObject(System.Type t, int controlID);
    // 0x060000EC  slot 65535  RVA 0x049595C8
    private static void .cctor();
  }
}

namespace UnityEngine
{
  // token 0x02000015
  public sealed class GUIStyleState
  {
    // 0x04000094
    System.IntPtr m_Ptr;
    // 0x04000095
    UnityEngine.GUIStyle m_SourceStyle;
    // 0x060000ED  slot 65535  RVA 0x0495B20C
    public UnityEngine.Texture2D get_background();
    // 0x060000EE  slot 65535  RVA 0x0495B24C
    public void set_background(UnityEngine.Texture2D value);
    // 0x060000EF  slot 65535  RVA 0x0495B29C
    public UnityEngine.Color get_textColor();
    // 0x060000F0  slot 65535  RVA 0x049592FC
    public void set_textColor(UnityEngine.Color value);
    // 0x060000F1  slot 65535  RVA 0x0495B398
    private static System.IntPtr Init();
    // 0x060000F2  slot 65535  RVA 0x0495B3CC
    private void Cleanup();
    // 0x060000F3  slot 65535  RVA 0x0495B40C
    public void .ctor();
    // 0x060000F4  slot 65535  RVA 0x0495B458
    private void .ctor(UnityEngine.GUIStyle sourceStyle, System.IntPtr source);
    // 0x060000F5  slot 65535  RVA 0x0495A670
    internal static UnityEngine.GUIStyleState GetGUIStyleState(UnityEngine.GUIStyle sourceStyle, System.IntPtr source);
    // 0x060000F6  slot 1  RVA 0x0495B490
    protected virtual void Finalize();
    // 0x060000F7  slot 65535  RVA 0x0495B2F8
    private void get_textColor_Injected(UnityEngine.Color ret);
    // 0x060000F8  slot 65535  RVA 0x0495B348
    private void set_textColor_Injected(UnityEngine.Color value);
    // 0x17000043
    public T background { get; set; }
    // 0x17000044
    public T textColor { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000016
  public sealed class GUIStyle
  {
    // 0x04000096
    System.IntPtr m_Ptr;
    // 0x04000097
    UnityEngine.GUIStyleState m_Normal;
    // 0x04000098
    UnityEngine.GUIStyleState m_Hover;
    // 0x04000099
    UnityEngine.GUIStyleState m_Active;
    // 0x0400009A
    UnityEngine.GUIStyleState m_Focused;
    // 0x0400009B
    UnityEngine.GUIStyleState m_OnNormal;
    // 0x0400009C
    UnityEngine.GUIStyleState m_OnHover;
    // 0x0400009D
    UnityEngine.GUIStyleState m_OnActive;
    // 0x0400009E
    UnityEngine.GUIStyleState m_OnFocused;
    // 0x0400009F
    UnityEngine.RectOffset m_Border;
    // 0x040000A0
    UnityEngine.RectOffset m_Padding;
    // 0x040000A1
    UnityEngine.RectOffset m_Margin;
    // 0x040000A2
    UnityEngine.RectOffset m_Overflow;
    // 0x040000A3
    string m_Name;
    // 0x040000A4
    bool showKeyboardFocus;
    // 0x040000A5
    UnityEngine.GUIStyle s_None;
    // 0x060000F9  slot 65535  RVA 0x04959650
    internal string get_rawName();
    // 0x060000FA  slot 65535  RVA 0x04959690
    internal void set_rawName(string value);
    // 0x060000FB  slot 65535  RVA 0x049596E0
    public UnityEngine.Font get_font();
    // 0x060000FC  slot 65535  RVA 0x04959720
    public void set_font(UnityEngine.Font value);
    // 0x060000FD  slot 65535  RVA 0x04959770
    public UnityEngine.ImagePosition get_imagePosition();
    // 0x060000FE  slot 65535  RVA 0x049597B0
    public void set_imagePosition(UnityEngine.ImagePosition value);
    // 0x060000FF  slot 65535  RVA 0x04959800
    public UnityEngine.TextAnchor get_alignment();
    // 0x06000100  slot 65535  RVA 0x04959840
    public void set_alignment(UnityEngine.TextAnchor value);
    // 0x06000101  slot 65535  RVA 0x04959890
    public bool get_wordWrap();
    // 0x06000102  slot 65535  RVA 0x049598D0
    public void set_wordWrap(bool value);
    // 0x06000103  slot 65535  RVA 0x04959920
    public UnityEngine.TextClipping get_clipping();
    // 0x06000104  slot 65535  RVA 0x04959960
    public void set_clipping(UnityEngine.TextClipping value);
    // 0x06000105  slot 65535  RVA 0x049599B0
    public UnityEngine.Vector2 get_contentOffset();
    // 0x06000106  slot 65535  RVA 0x04959A58
    public void set_contentOffset(UnityEngine.Vector2 value);
    // 0x06000107  slot 65535  RVA 0x0494E754
    public float get_fixedWidth();
    // 0x06000108  slot 65535  RVA 0x04959AFC
    public void set_fixedWidth(float value);
    // 0x06000109  slot 65535  RVA 0x0494E794
    public float get_fixedHeight();
    // 0x0600010A  slot 65535  RVA 0x04959B4C
    public void set_fixedHeight(float value);
    // 0x0600010B  slot 65535  RVA 0x0495307C
    public bool get_stretchWidth();
    // 0x0600010C  slot 65535  RVA 0x049576FC
    public void set_stretchWidth(bool value);
    // 0x0600010D  slot 65535  RVA 0x049530BC
    public bool get_stretchHeight();
    // 0x0600010E  slot 65535  RVA 0x0495924C
    public void set_stretchHeight(bool value);
    // 0x0600010F  slot 65535  RVA 0x04959B9C
    public int get_fontSize();
    // 0x06000110  slot 65535  RVA 0x04959BDC
    public void set_fontSize(int value);
    // 0x06000111  slot 65535  RVA 0x04959C2C
    public UnityEngine.FontStyle get_fontStyle();
    // 0x06000112  slot 65535  RVA 0x04959C6C
    public void set_fontStyle(UnityEngine.FontStyle value);
    // 0x06000113  slot 65535  RVA 0x04959CBC
    public bool get_richText();
    // 0x06000114  slot 65535  RVA 0x04959CFC
    public void set_richText(bool value);
    // 0x06000115  slot 65535  RVA 0x04959D4C
    private static System.IntPtr Internal_Create(UnityEngine.GUIStyle self);
    // 0x06000116  slot 65535  RVA 0x04959D8C
    private static System.IntPtr Internal_Copy(UnityEngine.GUIStyle self, UnityEngine.GUIStyle other);
    // 0x06000117  slot 65535  RVA 0x04959DDC
    private static void Internal_Destroy(System.IntPtr self);
    // 0x06000118  slot 65535  RVA 0x04959E1C
    private System.IntPtr GetStyleStatePtr(int idx);
    // 0x06000119  slot 65535  RVA 0x04959E6C
    private void AssignStyleState(int idx, System.IntPtr srcStyleState);
    // 0x0600011A  slot 65535  RVA 0x04959EC4
    private System.IntPtr GetRectOffsetPtr(int idx);
    // 0x0600011B  slot 65535  RVA 0x04959F14
    private void AssignRectOffset(int idx, System.IntPtr srcRectOffset);
    // 0x0600011C  slot 65535  RVA 0x04959F6C
    private void Internal_Draw(UnityEngine.Rect screenRect, UnityEngine.GUIContent content, bool isHover, bool isActive, bool on, bool hasKeyboardFocus);
    // 0x0600011D  slot 65535  RVA 0x0495A08C
    private void Internal_Draw2(UnityEngine.Rect position, UnityEngine.GUIContent content, int controlID, bool on);
    // 0x0600011E  slot 65535  RVA 0x0495A17C
    internal UnityEngine.Vector2 Internal_CalcSize(UnityEngine.GUIContent content);
    // 0x0600011F  slot 65535  RVA 0x0495A234
    internal UnityEngine.Vector2 Internal_CalcSizeWithConstraints(UnityEngine.GUIContent content, UnityEngine.Vector2 maxSize);
    // 0x06000120  slot 65535  RVA 0x0495A308
    private float Internal_CalcHeight(UnityEngine.GUIContent content, float width);
    // 0x06000121  slot 65535  RVA 0x0495A368
    private UnityEngine.Vector2 Internal_CalcMinMaxWidth(UnityEngine.GUIContent content);
    // 0x06000122  slot 65535  RVA 0x0494D270
    internal static void SetMouseTooltip(string tooltip, UnityEngine.Rect screenRect);
    // 0x06000123  slot 65535  RVA 0x0494D230
    internal static bool IsTooltipActive(string tooltip);
    // 0x06000124  slot 65535  RVA 0x04958084
    internal static void SetDefaultFont(UnityEngine.Font font);
    // 0x06000125  slot 65535  RVA 0x04957668
    public void .ctor();
    // 0x06000126  slot 65535  RVA 0x0495A470
    public void .ctor(UnityEngine.GUIStyle other);
    // 0x06000127  slot 1  RVA 0x0495A56C
    protected virtual void Finalize();
    // 0x06000128  slot 65535  RVA 0x0494D78C
    public string get_name();
    // 0x06000129  slot 65535  RVA 0x0495830C
    public void set_name(string value);
    // 0x0600012A  slot 65535  RVA 0x0495929C
    public UnityEngine.GUIStyleState get_normal();
    // 0x0600012B  slot 65535  RVA 0x0495A6DC
    public void set_normal(UnityEngine.GUIStyleState value);
    // 0x0600012C  slot 65535  RVA 0x0495A738
    public UnityEngine.GUIStyleState get_hover();
    // 0x0600012D  slot 65535  RVA 0x0495A798
    public void set_hover(UnityEngine.GUIStyleState value);
    // 0x0600012E  slot 65535  RVA 0x0495A7F4
    public UnityEngine.GUIStyleState get_active();
    // 0x0600012F  slot 65535  RVA 0x0495A854
    public void set_active(UnityEngine.GUIStyleState value);
    // 0x06000130  slot 65535  RVA 0x0495A8B0
    public UnityEngine.GUIStyleState get_onNormal();
    // 0x06000131  slot 65535  RVA 0x0495A910
    public void set_onNormal(UnityEngine.GUIStyleState value);
    // 0x06000132  slot 65535  RVA 0x0495A96C
    public UnityEngine.GUIStyleState get_onHover();
    // 0x06000133  slot 65535  RVA 0x0495A9CC
    public void set_onHover(UnityEngine.GUIStyleState value);
    // 0x06000134  slot 65535  RVA 0x0495AA28
    public UnityEngine.GUIStyleState get_onActive();
    // 0x06000135  slot 65535  RVA 0x0495AA88
    public void set_onActive(UnityEngine.GUIStyleState value);
    // 0x06000136  slot 65535  RVA 0x0495AAE4
    public UnityEngine.GUIStyleState get_focused();
    // 0x06000137  slot 65535  RVA 0x0495AB44
    public void set_focused(UnityEngine.GUIStyleState value);
    // 0x06000138  slot 65535  RVA 0x0495ABA0
    public UnityEngine.GUIStyleState get_onFocused();
    // 0x06000139  slot 65535  RVA 0x0495AC00
    public void set_onFocused(UnityEngine.GUIStyleState value);
    // 0x0600013A  slot 65535  RVA 0x0495AC5C
    public UnityEngine.RectOffset get_border();
    // 0x0600013B  slot 65535  RVA 0x0495AD08
    public void set_border(UnityEngine.RectOffset value);
    // 0x0600013C  slot 65535  RVA 0x0494F8A8
    public UnityEngine.RectOffset get_margin();
    // 0x0600013D  slot 65535  RVA 0x0495AD64
    public void set_margin(UnityEngine.RectOffset value);
    // 0x0600013E  slot 65535  RVA 0x049547F0
    public UnityEngine.RectOffset get_padding();
    // 0x0600013F  slot 65535  RVA 0x0495ADC0
    public void set_padding(UnityEngine.RectOffset value);
    // 0x06000140  slot 65535  RVA 0x0495AE1C
    public UnityEngine.RectOffset get_overflow();
    // 0x06000141  slot 65535  RVA 0x0495AEC8
    public void set_overflow(UnityEngine.RectOffset value);
    // 0x06000142  slot 65535  RVA 0x0494F9F0
    public void Draw(UnityEngine.Rect position, bool isHover, bool isActive, bool on, bool hasKeyboardFocus);
    // 0x06000143  slot 65535  RVA 0x0494D1C0
    public void Draw(UnityEngine.Rect position, UnityEngine.GUIContent content, bool isHover, bool isActive, bool on, bool hasKeyboardFocus);
    // 0x06000144  slot 65535  RVA 0x0494C170
    public void Draw(UnityEngine.Rect position, UnityEngine.GUIContent content, int controlID, bool on, bool hover);
    // 0x06000145  slot 65535  RVA 0x0495AF24
    private void Draw(UnityEngine.Rect position, UnityEngine.GUIContent content, int controlId, bool isHover, bool isActive, bool on, bool hasKeyboardFocus);
    // 0x06000146  slot 65535  RVA 0x0494F954
    public static UnityEngine.GUIStyle get_none();
    // 0x06000147  slot 65535  RVA 0x0495B034
    public UnityEngine.Vector2 CalcSize(UnityEngine.GUIContent content);
    // 0x06000148  slot 65535  RVA 0x04957458
    internal UnityEngine.Vector2 CalcSizeWithConstraints(UnityEngine.GUIContent content, UnityEngine.Vector2 constraints);
    // 0x06000149  slot 65535  RVA 0x0495B038
    public float CalcHeight(UnityEngine.GUIContent content, float width);
    // 0x0600014A  slot 65535  RVA 0x049572C8
    public bool get_isHeightDependantOnWidth();
    // 0x0600014B  slot 65535  RVA 0x0495B098
    public void CalcMinMaxWidth(UnityEngine.GUIContent content, float minWidth, float maxWidth);
    // 0x0600014C  slot 3  RVA 0x0495B0C4
    public virtual string ToString();
    // 0x0600014D  slot 65535  RVA 0x0495B1BC
    private static void .cctor();
    // 0x0600014E  slot 65535  RVA 0x04959A08
    private void get_contentOffset_Injected(UnityEngine.Vector2 ret);
    // 0x0600014F  slot 65535  RVA 0x04959AAC
    private void set_contentOffset_Injected(UnityEngine.Vector2 value);
    // 0x06000150  slot 65535  RVA 0x0495A004
    private void Internal_Draw_Injected(UnityEngine.Rect screenRect, UnityEngine.GUIContent content, bool isHover, bool isActive, bool on, bool hasKeyboardFocus);
    // 0x06000151  slot 65535  RVA 0x0495A10C
    private void Internal_Draw2_Injected(UnityEngine.Rect position, UnityEngine.GUIContent content, int controlID, bool on);
    // 0x06000152  slot 65535  RVA 0x0495A1DC
    private void Internal_CalcSize_Injected(UnityEngine.GUIContent content, UnityEngine.Vector2 ret);
    // 0x06000153  slot 65535  RVA 0x0495A2A0
    private void Internal_CalcSizeWithConstraints_Injected(UnityEngine.GUIContent content, UnityEngine.Vector2 maxSize, UnityEngine.Vector2 ret);
    // 0x06000154  slot 65535  RVA 0x0495A3C8
    private void Internal_CalcMinMaxWidth_Injected(UnityEngine.GUIContent content, UnityEngine.Vector2 ret);
    // 0x06000155  slot 65535  RVA 0x0495A420
    private static void SetMouseTooltip_Injected(string tooltip, UnityEngine.Rect screenRect);
    // 0x17000045
    public T rawName { get; set; }
    // 0x17000046
    public T font { get; set; }
    // 0x17000047
    public T imagePosition { get; set; }
    // 0x17000048
    public T alignment { get; set; }
    // 0x17000049
    public T wordWrap { get; set; }
    // 0x1700004A
    public T clipping { get; set; }
    // 0x1700004B
    public TProcessor contentOffset { get; set; }
    // 0x1700004C
    public FieldType fixedWidth { get; set; }
    // 0x1700004D
    public ReturnType fixedHeight { get; set; }
    // 0x1700004E
    public FieldType stretchWidth { get; set; }
    // 0x1700004F
    public FieldType stretchHeight { get; set; }
    // 0x17000050
    public ReturnType fontSize { get; set; }
    // 0x17000051
    public ReturnType fontStyle { get; set; }
    // 0x17000052
    public T richText { get; set; }
    // 0x17000053
    public T name { get; set; }
    // 0x17000054
    public T normal { get; set; }
    // 0x17000055
    public T hover { get; set; }
    // 0x17000056
    public T active { get; set; }
    // 0x17000057
    public T onNormal { get; set; }
    // 0x17000058
    public T onHover { get; set; }
    // 0x17000059
    public T onActive { get; set; }
    // 0x1700005A
    public T focused { get; set; }
    // 0x1700005B
    public T onFocused { get; set; }
    // 0x1700005C
    public T border { get; set; }
    // 0x1700005D
    public T margin { get; set; }
    // 0x1700005E
    public T padding { get; set; }
    // 0x1700005F
    public T overflow { get; set; }
    // 0x17000060
    public T none { get; set; }
    // 0x17000061
    public T isHeightDependantOnWidth { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000017
  public sealed enum ImagePosition
  {
    // 0x040000A6
    int value__;
    // 0x040000A7
    UnityEngine.ImagePosition ImageLeft;
    // 0x040000A8
    UnityEngine.ImagePosition ImageAbove;
    // 0x040000A9
    UnityEngine.ImagePosition ImageOnly;
    // 0x040000AA
    UnityEngine.ImagePosition TextOnly;
  }
}

namespace UnityEngine
{
  // token 0x02000018
  public sealed enum TextClipping
  {
    // 0x040000AB
    int value__;
    // 0x040000AC
    UnityEngine.TextClipping Overflow;
    // 0x040000AD
    UnityEngine.TextClipping Clip;
  }
}

namespace UnityEngine
{
  // token 0x02000019
  public class GUITargetAttribute : System.Attribute
  {
    // 0x040000AE
    int displayMask;
    // 0x06000156  slot 65535  RVA 0x0495B548
    private static int GetGUITargetAttrValue(System.Type klass, string methodName);
  }
}

namespace UnityEngine
{
  // token 0x0200001A
  public class GUIUtility
  {
    // 0x040000AF
    int s_ControlCount;
    // 0x040000B0
    int s_SkinMode;
    // 0x040000B1
    int s_OriginalID;
    // 0x040000B2
    System.Action takeCapture;
    // 0x040000B3
    System.Action releaseCapture;
    // 0x040000B4
    System.Func<int, System.IntPtr, bool> processEvent;
    // 0x040000B5
    System.Func<System.Exception, bool> endContainerGUIFromException;
    // 0x040000B6
    System.Action guiChanged;
    // 0x040000B7
    bool <guiIsExiting>k__BackingField;
    // 0x040000B8
    System.Func<bool> s_HasCurrentWindowKeyFocusFunc;
    // 0x06000157  slot 65535  RVA 0x049567D4
    internal static float get_pixelsPerPoint();
    // 0x06000158  slot 65535  RVA 0x0495B6D8
    internal static int get_guiDepth();
    // 0x06000159  slot 65535  RVA 0x0495B70C
    public static string get_systemCopyBuffer();
    // 0x0600015A  slot 65535  RVA 0x0495B740
    public static void set_systemCopyBuffer(string value);
    // 0x0600015B  slot 65535  RVA 0x0495B780
    private static int Internal_GetControlID(int hint, UnityEngine.FocusType focusType, UnityEngine.Rect rect);
    // 0x0600015C  slot 65535  RVA 0x0494C4D0
    public static int GetControlID(int hint, UnityEngine.FocusType focusType, UnityEngine.Rect rect);
    // 0x0600015D  slot 65535  RVA 0x0495B880
    private static int Internal_GetHotControl();
    // 0x0600015E  slot 65535  RVA 0x0495B8B4
    private static int Internal_GetKeyboardControl();
    // 0x0600015F  slot 65535  RVA 0x0495B8E8
    private static void Internal_SetHotControl(int value);
    // 0x06000160  slot 65535  RVA 0x0495B928
    private static object Internal_GetDefaultSkin(int skinMode);
    // 0x06000161  slot 65535  RVA 0x0495B968
    private static void Internal_ExitGUI();
    // 0x06000162  slot 65535  RVA 0x0495B99C
    private static void MarkGUIChanged();
    // 0x06000163  slot 65535  RVA 0x0494C0C8
    public static int GetControlID(int hint, UnityEngine.FocusType focus);
    // 0x06000164  slot 65535  RVA 0x0494F838
    public static object GetStateObject(System.Type t, int controlID);
    // 0x06000165  slot 65535  RVA 0x0495BA14
    internal static void set_guiIsExiting(bool value);
    // 0x06000166  slot 65535  RVA 0x0494CB58
    public static int get_hotControl();
    // 0x06000167  slot 65535  RVA 0x0494CAD8
    public static void set_hotControl(int value);
    // 0x06000168  slot 65535  RVA 0x0495BA80
    internal static void TakeCapture();
    // 0x06000169  slot 65535  RVA 0x0495BAF8
    internal static void RemoveCapture();
    // 0x0600016A  slot 65535  RVA 0x0494D14C
    public static int get_keyboardControl();
    // 0x0600016B  slot 65535  RVA 0x0495AF48
    internal static bool HasKeyFocus(int controlID);
    // 0x0600016C  slot 65535  RVA 0x0494A3C0
    internal static UnityEngine.GUISkin GetDefaultSkin();
    // 0x0600016D  slot 65535  RVA 0x0495BB70
    internal static void ProcessEvent(int instanceID, System.IntPtr nativeEventPtr, bool result);
    // 0x0600016E  slot 65535  RVA 0x0495BC48
    internal static void BeginGUI(int skinMode, int instanceID, int useGUILayout);
    // 0x0600016F  slot 65535  RVA 0x0495BE6C
    internal static void EndGUI(int layoutType);
    // 0x06000170  slot 65535  RVA 0x0495C0C4
    internal static bool EndGUIFromException(System.Exception exception);
    // 0x06000171  slot 65535  RVA 0x0495C1A4
    internal static bool EndContainerGUIFromException(System.Exception exception);
    // 0x06000172  slot 65535  RVA 0x0495BD14
    internal static void ResetGlobalState();
    // 0x06000173  slot 65535  RVA 0x0495C268
    internal static bool IsExitGUIException(System.Exception exception);
    // 0x06000174  slot 65535  RVA 0x0495C144
    internal static bool ShouldRethrowException(System.Exception exception);
    // 0x06000175  slot 65535  RVA 0x0494A17C
    internal static void CheckOnGUI();
    // 0x06000176  slot 65535  RVA 0x0495C2F0
    public static void RotateAroundPivot(float angle, UnityEngine.Vector2 pivotPoint);
    // 0x06000177  slot 65535  RVA 0x0495C580
    internal static bool HitTest(UnityEngine.Rect rect, UnityEngine.Vector2 point, int offset);
    // 0x06000178  slot 65535  RVA 0x0495C630
    internal static bool HitTest(UnityEngine.Rect rect, UnityEngine.Vector2 point, bool isDirectManipulationDevice);
    // 0x06000179  slot 65535  RVA 0x0494D08C
    internal static bool HitTest(UnityEngine.Rect rect, UnityEngine.Event evt);
    // 0x0600017A  slot 65535  RVA 0x0495C6D4
    private static void .cctor();
    // 0x0600017B  slot 65535  RVA 0x0495B828
    private static int Internal_GetControlID_Injected(int hint, UnityEngine.FocusType focusType, UnityEngine.Rect rect);
    // 0x17000062
    public T pixelsPerPoint { get; set; }
    // 0x17000063
    public T guiDepth { get; set; }
    // 0x17000064
    public T systemCopyBuffer { get; set; }
    // 0x17000065
    public void guiIsExiting { get; set; }
    // 0x17000066
    public ReturnType hotControl { get; set; }
    // 0x17000067
    public FieldType keyboardControl { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x0200001B
  public sealed class ExitGUIException : System.Exception
  {
    // 0x0600017C  slot 65535  RVA 0x049496C4
    internal void .ctor(string message);
  }
}

namespace UnityEngine
{
  // token 0x0200001C
  internal class GUILayoutEntry
  {
    // 0x040000B9
    float minWidth;
    // 0x040000BA
    float maxWidth;
    // 0x040000BB
    float minHeight;
    // 0x040000BC
    float maxHeight;
    // 0x040000BD
    UnityEngine.Rect rect;
    // 0x040000BE
    int stretchWidth;
    // 0x040000BF
    int stretchHeight;
    // 0x040000C0
    bool consideredForMargin;
    // 0x040000C1
    UnityEngine.GUIStyle m_Style;
    // 0x040000C2
    UnityEngine.Rect kDummyRect;
    // 0x040000C3
    int indent;
    // 0x0600017D  slot 65535  RVA 0x04952B8C
    public UnityEngine.GUIStyle get_style();
    // 0x0600017E  slot 65535  RVA 0x04952B94
    public void set_style(UnityEngine.GUIStyle value);
    // 0x0600017F  slot 4  RVA 0x04952BA4
    public virtual int get_marginLeft();
    // 0x06000180  slot 5  RVA 0x04952BCC
    public virtual int get_marginRight();
    // 0x06000181  slot 6  RVA 0x04952BF4
    public virtual int get_marginTop();
    // 0x06000182  slot 7  RVA 0x04952C1C
    public virtual int get_marginBottom();
    // 0x06000183  slot 65535  RVA 0x04952C44
    public int get_marginHorizontal();
    // 0x06000184  slot 65535  RVA 0x04952C84
    public int get_marginVertical();
    // 0x06000185  slot 65535  RVA 0x04952CC4
    public void .ctor(float _minWidth, float _maxWidth, float _minHeight, float _maxHeight, UnityEngine.GUIStyle _style);
    // 0x06000186  slot 65535  RVA 0x04952DDC
    public void .ctor(float _minWidth, float _maxWidth, float _minHeight, float _maxHeight, UnityEngine.GUIStyle _style, UnityEngine.GUILayoutOption[] options);
    // 0x06000187  slot 8  RVA 0x04952EEC
    public virtual void CalcWidth();
    // 0x06000188  slot 9  RVA 0x04952EF0
    public virtual void CalcHeight();
    // 0x06000189  slot 10  RVA 0x04952EF4
    public virtual void SetHorizontal(float x, float width);
    // 0x0600018A  slot 11  RVA 0x04952F34
    public virtual void SetVertical(float y, float height);
    // 0x0600018B  slot 12  RVA 0x04952F74
    protected virtual void ApplyStyleSettings(UnityEngine.GUIStyle style);
    // 0x0600018C  slot 13  RVA 0x049530FC
    public virtual void ApplyOptions(UnityEngine.GUILayoutOption[] options);
    // 0x0600018D  slot 3  RVA 0x049533E0
    public virtual string ToString();
    // 0x0600018E  slot 65535  RVA 0x049539F0
    private static void .cctor();
    // 0x17000068
    public T style { get; set; }
    // 0x17000069
    public T marginLeft { get; set; }
    // 0x1700006A
    public T marginRight { get; set; }
    // 0x1700006B
    public T marginTop { get; set; }
    // 0x1700006C
    public T marginBottom { get; set; }
    // 0x1700006D
    public T marginHorizontal { get; set; }
    // 0x1700006E
    public T marginVertical { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x0200001D
  internal sealed class GUIWordWrapSizer : UnityEngine.GUILayoutEntry
  {
    // 0x040000C4
    UnityEngine.GUIContent m_Content;
    // 0x040000C5
    float m_ForcedMinHeight;
    // 0x040000C6
    float m_ForcedMaxHeight;
    // 0x0600018F  slot 65535  RVA 0x04957378
    public void .ctor(UnityEngine.GUIStyle style, UnityEngine.GUIContent content, UnityEngine.GUILayoutOption[] options);
    // 0x06000190  slot 8  RVA 0x0495C720
    public virtual void CalcWidth();
    // 0x06000191  slot 9  RVA 0x0495C790
    public virtual void CalcHeight();
  }
}

namespace UnityEngine
{
  // token 0x0200001E
  internal class GUILayoutGroup : UnityEngine.GUILayoutEntry
  {
    // 0x040000C7
    System.Collections.Generic.List<UnityEngine.GUILayoutEntry> entries;
    // 0x040000C8
    bool isVertical;
    // 0x040000C9
    bool resetCoords;
    // 0x040000CA
    float spacing;
    // 0x040000CB
    bool sameSize;
    // 0x040000CC
    bool isWindow;
    // 0x040000CD
    int windowID;
    // 0x040000CE
    int m_Cursor;
    // 0x040000CF
    int m_StretchableCountX;
    // 0x040000D0
    int m_StretchableCountY;
    // 0x040000D1
    bool m_UserSpecifiedWidth;
    // 0x040000D2
    bool m_UserSpecifiedHeight;
    // 0x040000D3
    float m_ChildMinWidth;
    // 0x040000D4
    float m_ChildMaxWidth;
    // 0x040000D5
    float m_ChildMinHeight;
    // 0x040000D6
    float m_ChildMaxHeight;
    // 0x040000D7
    int m_MarginLeft;
    // 0x040000D8
    int m_MarginRight;
    // 0x040000D9
    int m_MarginTop;
    // 0x040000DA
    int m_MarginBottom;
    // 0x040000DB
    UnityEngine.GUILayoutEntry none;
    // 0x06000192  slot 4  RVA 0x04953A74
    public virtual int get_marginLeft();
    // 0x06000193  slot 5  RVA 0x04953A7C
    public virtual int get_marginRight();
    // 0x06000194  slot 6  RVA 0x04953A84
    public virtual int get_marginTop();
    // 0x06000195  slot 7  RVA 0x04953A8C
    public virtual int get_marginBottom();
    // 0x06000196  slot 65535  RVA 0x04953A94
    public void .ctor();
    // 0x06000197  slot 13  RVA 0x04953BAC
    public virtual void ApplyOptions(UnityEngine.GUILayoutOption[] options);
    // 0x06000198  slot 12  RVA 0x04953CD8
    protected virtual void ApplyStyleSettings(UnityEngine.GUIStyle style);
    // 0x06000199  slot 65535  RVA 0x04953D50
    public void ResetCursor();
    // 0x0600019A  slot 65535  RVA 0x04953D58
    public UnityEngine.GUILayoutEntry GetNext();
    // 0x0600019B  slot 65535  RVA 0x049540FC
    public void Add(UnityEngine.GUILayoutEntry e);
    // 0x0600019C  slot 8  RVA 0x04954160
    public virtual void CalcWidth();
    // 0x0600019D  slot 10  RVA 0x0495489C
    public virtual void SetHorizontal(float x, float width);
    // 0x0600019E  slot 9  RVA 0x049550E0
    public virtual void CalcHeight();
    // 0x0600019F  slot 11  RVA 0x049556E0
    public virtual void SetVertical(float y, float height);
    // 0x060001A0  slot 3  RVA 0x04955F20
    public virtual string ToString();
    // 0x060001A1  slot 65535  RVA 0x04956328
    private static void .cctor();
    // 0x1700006F
    public T marginLeft { get; set; }
    // 0x17000070
    public T marginRight { get; set; }
    // 0x17000071
    public T marginTop { get; set; }
    // 0x17000072
    public T marginBottom { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x0200001F
  internal sealed class GUIScrollGroup : UnityEngine.GUILayoutGroup
  {
    // 0x040000DC
    float calcMinWidth;
    // 0x040000DD
    float calcMaxWidth;
    // 0x040000DE
    float calcMinHeight;
    // 0x040000DF
    float calcMaxHeight;
    // 0x040000E0
    float clientWidth;
    // 0x040000E1
    float clientHeight;
    // 0x040000E2
    bool allowHorizontalScroll;
    // 0x040000E3
    bool allowVerticalScroll;
    // 0x040000E4
    bool needsHorizontalScrollbar;
    // 0x040000E5
    bool needsVerticalScrollbar;
    // 0x040000E6
    UnityEngine.GUIStyle horizontalScrollbar;
    // 0x040000E7
    UnityEngine.GUIStyle verticalScrollbar;
    // 0x060001A2  slot 65535  RVA 0x0495786C
    public void .ctor();
    // 0x060001A3  slot 8  RVA 0x049578D4
    public virtual void CalcWidth();
    // 0x060001A4  slot 10  RVA 0x04957964
    public virtual void SetHorizontal(float x, float width);
    // 0x060001A5  slot 9  RVA 0x04957A94
    public virtual void CalcHeight();
    // 0x060001A6  slot 11  RVA 0x04957B9C
    public virtual void SetVertical(float y, float height);
  }
}

namespace UnityEngine
{
  // token 0x02000020
  internal class ScrollViewState
  {
    // 0x040000E8
    UnityEngine.Rect position;
    // 0x040000E9
    UnityEngine.Rect visibleRect;
    // 0x040000EA
    UnityEngine.Rect viewRect;
    // 0x040000EB
    UnityEngine.Vector2 scrollPosition;
    // 0x040000EC
    bool apply;
    // 0x040000ED
    bool isDuringTouchScroll;
    // 0x040000EE
    UnityEngine.Vector2 touchScrollStartMousePosition;
    // 0x040000EF
    UnityEngine.Vector2 touchScrollStartPosition;
    // 0x040000F0
    UnityEngine.Vector2 velocity;
    // 0x040000F1
    float previousTimeSinceStartup;
    // 0x060001A7  slot 65535  RVA 0x0495C838
    public void .ctor();
  }
}

namespace UnityEngine
{
  // token 0x02000021
  internal class SliderState
  {
    // 0x040000F2
    float dragStartPos;
    // 0x040000F3
    float dragStartValue;
    // 0x040000F4
    bool isDragging;
    // 0x060001A8  slot 65535  RVA 0x04F45D2C
    public void .ctor();
  }
}

namespace UnityEngine
{
  // token 0x02000022
  internal sealed struct SliderHandler
  {
    // 0x040000F5
    UnityEngine.Rect position;
    // 0x040000F6
    float currentValue;
    // 0x040000F7
    float size;
    // 0x040000F8
    float start;
    // 0x040000F9
    float end;
    // 0x040000FA
    UnityEngine.GUIStyle slider;
    // 0x040000FB
    UnityEngine.GUIStyle thumb;
    // 0x040000FC
    UnityEngine.GUIStyle thumbExtent;
    // 0x040000FD
    bool horiz;
    // 0x040000FE
    int id;
    // 0x060001A9  slot 65535  RVA 0x0494D488
    public void .ctor(UnityEngine.Rect position, float currentValue, float size, float start, float end, UnityEngine.GUIStyle slider, UnityEngine.GUIStyle thumb, bool horiz, int id, UnityEngine.GUIStyle thumbExtent);
    // 0x060001AA  slot 65535  RVA 0x0494D4B0
    public float Handle();
    // 0x060001AB  slot 65535  RVA 0x0495C8CC
    private float OnMouseDown();
    // 0x060001AC  slot 65535  RVA 0x0495CDF4
    private float OnMouseDrag();
    // 0x060001AD  slot 65535  RVA 0x0495CF58
    private float OnMouseUp();
    // 0x060001AE  slot 65535  RVA 0x0495D030
    private float OnRepaint();
    // 0x060001AF  slot 65535  RVA 0x0495C840
    private UnityEngine.EventType CurrentEventType();
    // 0x060001B0  slot 65535  RVA 0x0495D8A8
    private int CurrentScrollTroughSide();
    // 0x060001B1  slot 65535  RVA 0x0495D6A4
    private bool IsEmptySlider();
    // 0x060001B2  slot 65535  RVA 0x0495D708
    private bool SupportsPageMovements();
    // 0x060001B3  slot 65535  RVA 0x0495D964
    private float PageMovementValue();
    // 0x060001B4  slot 65535  RVA 0x0495DD38
    private float PageUpMovementBound();
    // 0x060001B5  slot 65535  RVA 0x0495D658
    private UnityEngine.Event CurrentEvent();
    // 0x060001B6  slot 65535  RVA 0x0495D9E0
    private float ValueForCurrentMousePosition();
    // 0x060001B7  slot 65535  RVA 0x0495DA6C
    private float Clamp(float value);
    // 0x060001B8  slot 65535  RVA 0x0495D654
    private UnityEngine.Rect ThumbSelectionRect();
    // 0x060001B9  slot 65535  RVA 0x0495D6BC
    private void StartDraggingWithValue(float dragStartValue);
    // 0x060001BA  slot 65535  RVA 0x0495D79C
    private UnityEngine.SliderState SliderState();
    // 0x060001BB  slot 65535  RVA 0x0495DC38
    private UnityEngine.Rect ThumbExtRect();
    // 0x060001BC  slot 65535  RVA 0x0495DD28
    private UnityEngine.Rect ThumbRect();
    // 0x060001BD  slot 65535  RVA 0x0495DDFC
    private UnityEngine.Rect VerticalThumbRect();
    // 0x060001BE  slot 65535  RVA 0x0495DFD8
    private UnityEngine.Rect HorizontalThumbRect();
    // 0x060001BF  slot 65535  RVA 0x0495D6B4
    private float ClampedCurrentValue();
    // 0x060001C0  slot 65535  RVA 0x0495DACC
    private float MousePosition();
    // 0x060001C1  slot 65535  RVA 0x0495DB88
    private float ValuesPerPixel();
    // 0x060001C2  slot 65535  RVA 0x0495E1C8
    private float ThumbSize();
    // 0x060001C3  slot 65535  RVA 0x0495DDCC
    private float MaxValue();
    // 0x060001C4  slot 65535  RVA 0x0495DDC0
    private float MinValue();
  }
}

  // token 0x02000024
  public sealed enum DblClickSnapping
  {
    // 0x0400010F
    byte value__;
    // 0x04000110
    DblClickSnapping WORDS;
    // 0x04000111
    DblClickSnapping PARAGRAPHS;
  }

namespace UnityEngine
{
  // token 0x02000023
  public class TextEditor
  {
    // 0x040000FF
    UnityEngine.TouchScreenKeyboard keyboardOnScreen;
    // 0x04000100
    int controlID;
    // 0x04000101
    UnityEngine.GUIStyle style;
    // 0x04000102
    bool multiline;
    // 0x04000103
    bool hasHorizontalCursorPos;
    // 0x04000104
    bool isPasswordField;
    // 0x04000105
    UnityEngine.Vector2 scrollOffset;
    // 0x04000106
    UnityEngine.GUIContent m_Content;
    // 0x04000107
    int m_CursorIndex;
    // 0x04000108
    int m_SelectIndex;
    // 0x04000109
    bool m_RevealCursor;
    // 0x0400010A
    bool m_MouseDragSelectsWholeWords;
    // 0x0400010B
    int m_DblClickInitPos;
    // 0x0400010C
    DblClickSnapping m_DblClickSnap;
    // 0x0400010D
    bool m_bJustSelected;
    // 0x0400010E
    int m_iAltCursorPos;
    // 0x060001C5  slot 65535  RVA 0x04F45D34
    public void .ctor();
  }
}