// Unity.TextMeshPro.dll (173 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace TMPro
{
  // token 0x02000002
  public class FastAction
  {
    // 0x04000001
    System.Collections.Generic.LinkedList<System.Action> delegates;
    // 0x04000002
    System.Collections.Generic.Dictionary<System.Action, System.Collections.Generic.LinkedListNode<System.Action>> lookup;
    // 0x06000001  slot 65535  RVA 0x02BCB840
    public void Add(System.Action rhs);
    // 0x06000002  slot 65535  RVA 0x02BCB910
    public void Remove(System.Action rhs);
    // 0x06000003  slot 65535  RVA 0x02BCB9D4
    public void Call();
    // 0x06000004  slot 65535  RVA 0x02BCBA68
    public void .ctor();
  }
}

namespace TMPro
{
  // token 0x02000003
  public class FastAction`1
  {
    // 0x04000003
    System.Collections.Generic.LinkedList<System.Action<A>> delegates;
    // 0x04000004
    System.Collections.Generic.Dictionary<System.Action<A>, System.Collections.Generic.LinkedListNode<System.Action<A>>> lookup;
    // 0x06000005  slot 65535  no body
    public void Add(System.Action<A> rhs);
    // 0x06000006  slot 65535  no body
    public void Remove(System.Action<A> rhs);
    // 0x06000007  slot 65535  no body
    public void Call(A a);
    // 0x06000008  slot 65535  no body
    public void .ctor();
  }
}

namespace TMPro
{
  // token 0x02000004
  public class FastAction`2
  {
    // 0x04000005
    System.Collections.Generic.LinkedList<System.Action<A, B>> delegates;
    // 0x04000006
    System.Collections.Generic.Dictionary<System.Action<A, B>, System.Collections.Generic.LinkedListNode<System.Action<A, B>>> lookup;
    // 0x06000009  slot 65535  no body
    public void Add(System.Action<A, B> rhs);
    // 0x0600000A  slot 65535  no body
    public void Remove(System.Action<A, B> rhs);
    // 0x0600000B  slot 65535  no body
    public void Call(A a, B b);
    // 0x0600000C  slot 65535  no body
    public void .ctor();
  }
}

namespace TMPro
{
  // token 0x02000005
  public class FastAction`3
  {
    // 0x04000007
    System.Collections.Generic.LinkedList<System.Action<A, B, C>> delegates;
    // 0x04000008
    System.Collections.Generic.Dictionary<System.Action<A, B, C>, System.Collections.Generic.LinkedListNode<System.Action<A, B, C>>> lookup;
    // 0x0600000D  slot 65535  no body
    public void Add(System.Action<A, B, C> rhs);
    // 0x0600000E  slot 65535  no body
    public void Remove(System.Action<A, B, C> rhs);
    // 0x0600000F  slot 65535  no body
    public void Call(A a, B b, C c);
    // 0x06000010  slot 65535  no body
    public void .ctor();
  }
}

namespace TMPro
{
  // token 0x02000006
  public interface ITextPreprocessor
  {
    // 0x06000011  slot 0  no body
    public virtual string PreprocessText(string text);
  }
}

namespace TMPro
{
  // token 0x02000007
  public class MaterialReferenceManager
  {
    // 0x04000009
    TMPro.MaterialReferenceManager s_Instance;
    // 0x0400000A
    System.Collections.Generic.Dictionary<int, UnityEngine.Material> m_FontMaterialReferenceLookup;
    // 0x0400000B
    System.Collections.Generic.Dictionary<int, TMPro.TMP_FontAsset> m_FontAssetReferenceLookup;
    // 0x0400000C
    System.Collections.Generic.Dictionary<int, TMPro.TMP_SpriteAsset> m_SpriteAssetReferenceLookup;
    // 0x0400000D
    System.Collections.Generic.Dictionary<int, TMPro.TMP_ColorGradient> m_ColorGradientReferenceLookup;
    // 0x06000012  slot 65535  RVA 0x02BCD1B8
    public static TMPro.MaterialReferenceManager get_instance();
    // 0x06000013  slot 65535  RVA 0x02BCD368
    public static void AddFontAsset(TMPro.TMP_FontAsset fontAsset);
    // 0x06000014  slot 65535  RVA 0x02BCD394
    private void AddFontAssetInternal(TMPro.TMP_FontAsset fontAsset);
    // 0x06000015  slot 65535  RVA 0x02BCD468
    public static void AddSpriteAsset(TMPro.TMP_SpriteAsset spriteAsset);
    // 0x06000016  slot 65535  RVA 0x02BCD494
    private void AddSpriteAssetInternal(TMPro.TMP_SpriteAsset spriteAsset);
    // 0x06000017  slot 65535  RVA 0x02BCD568
    public static void AddSpriteAsset(int hashCode, TMPro.TMP_SpriteAsset spriteAsset);
    // 0x06000018  slot 65535  RVA 0x02BCD59C
    private void AddSpriteAssetInternal(int hashCode, TMPro.TMP_SpriteAsset spriteAsset);
    // 0x06000019  slot 65535  RVA 0x02BCD674
    public static void AddFontMaterial(int hashCode, UnityEngine.Material material);
    // 0x0600001A  slot 65535  RVA 0x02BCD6A8
    private void AddFontMaterialInternal(int hashCode, UnityEngine.Material material);
    // 0x0600001B  slot 65535  RVA 0x02BCD714
    public static void AddColorGradientPreset(int hashCode, TMPro.TMP_ColorGradient spriteAsset);
    // 0x0600001C  slot 65535  RVA 0x02BCD748
    private void AddColorGradientPreset_Internal(int hashCode, TMPro.TMP_ColorGradient spriteAsset);
    // 0x0600001D  slot 65535  RVA 0x02BCD7F0
    public bool Contains(TMPro.TMP_FontAsset font);
    // 0x0600001E  slot 65535  RVA 0x02BCD858
    public bool Contains(TMPro.TMP_SpriteAsset sprite);
    // 0x0600001F  slot 65535  RVA 0x02BCD8C0
    public static bool TryGetFontAsset(int hashCode, TMPro.TMP_FontAsset fontAsset);
    // 0x06000020  slot 65535  RVA 0x02BCD8F4
    private bool TryGetFontAssetInternal(int hashCode, TMPro.TMP_FontAsset fontAsset);
    // 0x06000021  slot 65535  RVA 0x02BCD964
    public static bool TryGetSpriteAsset(int hashCode, TMPro.TMP_SpriteAsset spriteAsset);
    // 0x06000022  slot 65535  RVA 0x02BCD998
    private bool TryGetSpriteAssetInternal(int hashCode, TMPro.TMP_SpriteAsset spriteAsset);
    // 0x06000023  slot 65535  RVA 0x02BCDA08
    public static bool TryGetColorGradientPreset(int hashCode, TMPro.TMP_ColorGradient gradientPreset);
    // 0x06000024  slot 65535  RVA 0x02BCDA3C
    private bool TryGetColorGradientPresetInternal(int hashCode, TMPro.TMP_ColorGradient gradientPreset);
    // 0x06000025  slot 65535  RVA 0x02BCDAAC
    public static bool TryGetMaterial(int hashCode, UnityEngine.Material material);
    // 0x06000026  slot 65535  RVA 0x02BCDAE0
    private bool TryGetMaterialInternal(int hashCode, UnityEngine.Material material);
    // 0x06000027  slot 65535  RVA 0x02BCD230
    public void .ctor();
    // 0x17000001
    public T instance { get; set; }
  }
}

namespace TMPro
{
  // token 0x02000008
  public sealed struct TMP_MaterialReference
  {
    // 0x0400000E
    UnityEngine.Material material;
    // 0x0400000F
    int referenceCount;
  }
}

namespace TMPro
{
  // token 0x02000009
  public sealed struct MaterialReference
  {
    // 0x04000010
    int index;
    // 0x04000011
    TMPro.TMP_FontAsset fontAsset;
    // 0x04000012
    TMPro.TMP_SpriteAsset spriteAsset;
    // 0x04000013
    UnityEngine.Material material;
    // 0x04000014
    bool isDefaultMaterial;
    // 0x04000015
    bool isFallbackMaterial;
    // 0x04000016
    UnityEngine.Material fallbackMaterial;
    // 0x04000017
    float padding;
    // 0x04000018
    int referenceCount;
    // 0x06000028  slot 65535  RVA 0x02BCCBE0
    public void .ctor(int index, TMPro.TMP_FontAsset fontAsset, TMPro.TMP_SpriteAsset spriteAsset, UnityEngine.Material material, float padding);
    // 0x06000029  slot 65535  RVA 0x02BCCC68
    public static bool Contains(TMPro.MaterialReference[] materialReferences, TMPro.TMP_FontAsset fontAsset);
    // 0x0600002A  slot 65535  RVA 0x02BCCD80
    public static int AddMaterialReference(UnityEngine.Material material, TMPro.TMP_FontAsset fontAsset, TMPro.MaterialReference[] materialReferences, System.Collections.Generic.Dictionary<int, int> materialReferenceIndexLookup);
    // 0x0600002B  slot 65535  RVA 0x02BCCFA4
    public static int AddMaterialReference(UnityEngine.Material material, TMPro.TMP_SpriteAsset spriteAsset, TMPro.MaterialReference[] materialReferences, System.Collections.Generic.Dictionary<int, int> materialReferenceIndexLookup);
  }
}

namespace TMPro
{
  // token 0x0200000A
  public interface TMP_Asset : UnityEngine.ScriptableObject
  {
    // 0x04000019
    int m_InstanceID;
    // 0x0400001A
    int hashCode;
    // 0x0400001B
    UnityEngine.Material material;
    // 0x0400001C
    int materialHashCode;
    // 0x0600002C  slot 65535  RVA 0x02BD0654
    public int get_instanceID();
    // 0x0600002D  slot 65535  RVA 0x02BD0688
    protected void .ctor();
    // 0x17000002
    public T instanceID { get; set; }
  }
}

namespace TMPro
{
  // token 0x0200000B
  public class TMP_Character : TMPro.TMP_TextElement
  {
    // 0x0600002E  slot 65535  RVA 0x02BD0690
    public void .ctor();
    // 0x0600002F  slot 65535  RVA 0x02BD06C4
    public void .ctor(uint unicode, UnityEngine.TextCore.Glyph glyph);
    // 0x06000030  slot 65535  RVA 0x02BD0724
    public void .ctor(uint unicode, TMPro.TMP_FontAsset fontAsset, UnityEngine.TextCore.Glyph glyph);
    // 0x06000031  slot 65535  RVA 0x02BD0788
    internal void .ctor(uint unicode, uint glyphIndex);
  }
}

namespace TMPro
{
  // token 0x0200000C
  public sealed struct TMP_Vertex
  {
    // 0x0400001D
    UnityEngine.Vector3 position;
    // 0x0400001E
    UnityEngine.Vector2 uv;
    // 0x0400001F
    UnityEngine.Vector2 uv2;
    // 0x04000020
    UnityEngine.Vector2 uv4;
    // 0x04000021
    UnityEngine.Color32 color;
    // 0x04000022
    TMPro.TMP_Vertex k_Zero;
    // 0x06000032  slot 65535  RVA 0x02DEEEB8
    public static TMPro.TMP_Vertex get_zero();
    // 0x06000033  slot 65535  RVA 0x02DEEF2C
    private static void .cctor();
    // 0x17000003
    public T zero { get; set; }
  }
}

namespace TMPro
{
  // token 0x0200000D
  public sealed struct TMP_Offset
  {
    // 0x04000023
    float m_Left;
    // 0x04000024
    float m_Right;
    // 0x04000025
    float m_Top;
    // 0x04000026
    float m_Bottom;
    // 0x04000027
    TMPro.TMP_Offset k_ZeroOffset;
    // 0x06000034  slot 65535  RVA 0x02039488
    public float get_left();
    // 0x06000035  slot 65535  RVA 0x02039490
    public void set_left(float value);
    // 0x06000036  slot 65535  RVA 0x02039498
    public float get_right();
    // 0x06000037  slot 65535  RVA 0x020394A0
    public void set_right(float value);
    // 0x06000038  slot 65535  RVA 0x020394A8
    public float get_top();
    // 0x06000039  slot 65535  RVA 0x020394B0
    public void set_top(float value);
    // 0x0600003A  slot 65535  RVA 0x020394B8
    public float get_bottom();
    // 0x0600003B  slot 65535  RVA 0x020394C0
    public void set_bottom(float value);
    // 0x0600003C  slot 65535  RVA 0x020394C8
    public float get_horizontal();
    // 0x0600003D  slot 65535  RVA 0x020394D0
    public void set_horizontal(float value);
    // 0x0600003E  slot 65535  RVA 0x020394D8
    public float get_vertical();
    // 0x0600003F  slot 65535  RVA 0x020394E0
    public void set_vertical(float value);
    // 0x06000040  slot 65535  RVA 0x020394E8
    public static TMPro.TMP_Offset get_zero();
    // 0x06000041  slot 65535  RVA 0x02039550
    public void .ctor(float left, float right, float top, float bottom);
    // 0x06000042  slot 65535  RVA 0x0203955C
    public void .ctor(float horizontal, float vertical);
    // 0x06000043  slot 65535  RVA 0x02039568
    public static bool op_Equality(TMPro.TMP_Offset lhs, TMPro.TMP_Offset rhs);
    // 0x06000044  slot 65535  RVA 0x02039598
    public static bool op_Inequality(TMPro.TMP_Offset lhs, TMPro.TMP_Offset rhs);
    // 0x06000045  slot 65535  RVA 0x0203965C
    public static TMPro.TMP_Offset op_Multiply(TMPro.TMP_Offset a, float b);
    // 0x06000046  slot 2  RVA 0x02039670
    public virtual int GetHashCode();
    // 0x06000047  slot 0  RVA 0x020396E0
    public virtual bool Equals(object obj);
    // 0x06000048  slot 65535  RVA 0x02039764
    public bool Equals(TMPro.TMP_Offset other);
    // 0x06000049  slot 65535  RVA 0x02039818
    private static void .cctor();
    // 0x17000004
    public T left { get; set; }
    // 0x17000005
    public T right { get; set; }
    // 0x17000006
    public T top { get; set; }
    // 0x17000007
    public T bottom { get; set; }
    // 0x17000008
    public T horizontal { get; set; }
    // 0x17000009
    public T vertical { get; set; }
    // 0x1700000A
    public TProcessor zero { get; set; }
  }
}

namespace TMPro
{
  // token 0x0200000E
  public sealed struct HighlightState
  {
    // 0x04000028
    UnityEngine.Color32 color;
    // 0x04000029
    TMPro.TMP_Offset padding;
    // 0x0600004A  slot 65535  RVA 0x02BCBE44
    public void .ctor(UnityEngine.Color32 color, TMPro.TMP_Offset padding);
    // 0x0600004B  slot 65535  RVA 0x02BCBE54
    public static bool op_Equality(TMPro.HighlightState lhs, TMPro.HighlightState rhs);
    // 0x0600004C  slot 65535  RVA 0x02BCBF48
    public static bool op_Inequality(TMPro.HighlightState lhs, TMPro.HighlightState rhs);
    // 0x0600004D  slot 2  RVA 0x02BCBF94
    public virtual int GetHashCode();
    // 0x0600004E  slot 0  RVA 0x02BCC00C
    public virtual bool Equals(object obj);
    // 0x0600004F  slot 65535  RVA 0x02BCC098
    public bool Equals(TMPro.HighlightState other);
  }
}

namespace TMPro
{
  // token 0x0200000F
  public sealed struct TMP_CharacterInfo
  {
    // 0x0400002A
    char character;
    // 0x0400002B
    int index;
    // 0x0400002C
    int stringLength;
    // 0x0400002D
    TMPro.TMP_TextElementType elementType;
    // 0x0400002E
    TMPro.TMP_TextElement textElement;
    // 0x0400002F
    TMPro.TMP_FontAsset fontAsset;
    // 0x04000030
    TMPro.TMP_SpriteAsset spriteAsset;
    // 0x04000031
    int spriteIndex;
    // 0x04000032
    UnityEngine.Material material;
    // 0x04000033
    int materialReferenceIndex;
    // 0x04000034
    bool isUsingAlternateTypeface;
    // 0x04000035
    float pointSize;
    // 0x04000036
    int lineNumber;
    // 0x04000037
    int pageNumber;
    // 0x04000038
    int vertexIndex;
    // 0x04000039
    TMPro.TMP_Vertex vertex_BL;
    // 0x0400003A
    TMPro.TMP_Vertex vertex_TL;
    // 0x0400003B
    TMPro.TMP_Vertex vertex_TR;
    // 0x0400003C
    TMPro.TMP_Vertex vertex_BR;
    // 0x0400003D
    UnityEngine.Vector3 topLeft;
    // 0x0400003E
    UnityEngine.Vector3 bottomLeft;
    // 0x0400003F
    UnityEngine.Vector3 topRight;
    // 0x04000040
    UnityEngine.Vector3 bottomRight;
    // 0x04000041
    float origin;
    // 0x04000042
    float xAdvance;
    // 0x04000043
    float ascender;
    // 0x04000044
    float baseLine;
    // 0x04000045
    float descender;
    // 0x04000046
    float adjustedAscender;
    // 0x04000047
    float adjustedDescender;
    // 0x04000048
    float aspectRatio;
    // 0x04000049
    float scale;
    // 0x0400004A
    UnityEngine.Color32 color;
    // 0x0400004B
    UnityEngine.Color32 underlineColor;
    // 0x0400004C
    int underlineVertexIndex;
    // 0x0400004D
    UnityEngine.Color32 strikethroughColor;
    // 0x0400004E
    int strikethroughVertexIndex;
    // 0x0400004F
    UnityEngine.Color32 highlightColor;
    // 0x04000050
    TMPro.HighlightState highlightState;
    // 0x04000051
    TMPro.FontStyles style;
    // 0x04000052
    bool isVisible;
  }
}

namespace TMPro
{
  // token 0x02000010
  public sealed enum ColorMode
  {
    // 0x04000053
    int value__;
    // 0x04000054
    TMPro.ColorMode Single;
    // 0x04000055
    TMPro.ColorMode HorizontalGradient;
    // 0x04000056
    TMPro.ColorMode VerticalGradient;
    // 0x04000057
    TMPro.ColorMode FourCornersGradient;
  }
}

namespace TMPro
{
  // token 0x02000011
  public class TMP_ColorGradient : UnityEngine.ScriptableObject
  {
    // 0x04000058
    TMPro.ColorMode colorMode;
    // 0x04000059
    UnityEngine.Color topLeft;
    // 0x0400005A
    UnityEngine.Color topRight;
    // 0x0400005B
    UnityEngine.Color bottomLeft;
    // 0x0400005C
    UnityEngine.Color bottomRight;
    // 0x0400005D
    TMPro.ColorMode k_DefaultColorMode;
    // 0x0400005E
    UnityEngine.Color k_DefaultColor;
    // 0x06000050  slot 65535  RVA 0x02BD07D4
    public void .ctor();
    // 0x06000051  slot 65535  RVA 0x02BD087C
    public void .ctor(UnityEngine.Color color);
    // 0x06000052  slot 65535  RVA 0x02BD08EC
    public void .ctor(UnityEngine.Color color0, UnityEngine.Color color1, UnityEngine.Color color2, UnityEngine.Color color3);
    // 0x06000053  slot 65535  RVA 0x02BD0994
    private static void .cctor();
  }
}

  // token 0x02000013
  public sealed enum AnchorPositions
  {
    // 0x0400005F
    int value__;
    // 0x04000060
    AnchorPositions TopLeft;
    // 0x04000061
    AnchorPositions Top;
    // 0x04000062
    AnchorPositions TopRight;
    // 0x04000063
    AnchorPositions Left;
    // 0x04000064
    AnchorPositions Center;
    // 0x04000065
    AnchorPositions Right;
    // 0x04000066
    AnchorPositions BottomLeft;
    // 0x04000067
    AnchorPositions Bottom;
    // 0x04000068
    AnchorPositions BottomRight;
    // 0x04000069
    AnchorPositions BaseLine;
    // 0x0400006A
    AnchorPositions None;
  }

namespace TMPro
{
  // token 0x02000012
  public sealed interface TMP_Compatibility
  {
    // 0x06000054  slot 65535  RVA 0x02BD09EC
    public static TMPro.TextAlignmentOptions ConvertTextAlignmentEnumValues(TMPro.TextAlignmentOptions oldValue);
  }
}

namespace TMPro
{
  // token 0x02000014
  internal interface ITweenValue
  {
    // 0x06000055  slot 0  no body
    public virtual void TweenValue(float floatPercentage);
    // 0x06000056  slot 1  no body
    public virtual bool get_ignoreTimeScale();
    // 0x06000057  slot 2  no body
    public virtual float get_duration();
    // 0x06000058  slot 3  no body
    public virtual bool ValidTarget();
    // 0x1700000B
    public T ignoreTimeScale { get; set; }
    // 0x1700000C
    public T duration { get; set; }
  }
}

  // token 0x02000016
  public sealed enum ColorTweenMode
  {
    // 0x04000071
    int value__;
    // 0x04000072
    ColorTweenMode All;
    // 0x04000073
    ColorTweenMode RGB;
    // 0x04000074
    ColorTweenMode Alpha;
  }

  // token 0x02000017
  public class ColorTweenCallback : UnityEngine.Events.UnityEvent<UnityEngine.Color>
  {
    // 0x06000068  slot 65535  RVA 0x04E15F98
    public void .ctor();
  }

namespace TMPro
{
  // token 0x02000015
  internal sealed struct ColorTween
  {
    // 0x0400006B
    ColorTweenCallback m_Target;
    // 0x0400006C
    UnityEngine.Color m_StartColor;
    // 0x0400006D
    UnityEngine.Color m_TargetColor;
    // 0x0400006E
    ColorTweenMode m_TweenMode;
    // 0x0400006F
    float m_Duration;
    // 0x04000070
    bool m_IgnoreTimeScale;
    // 0x06000059  slot 65535  RVA 0x02BCB298
    public UnityEngine.Color get_startColor();
    // 0x0600005A  slot 65535  RVA 0x02BCB2A4
    public void set_startColor(UnityEngine.Color value);
    // 0x0600005B  slot 65535  RVA 0x02BCB2B0
    public UnityEngine.Color get_targetColor();
    // 0x0600005C  slot 65535  RVA 0x02BCB2BC
    public void set_targetColor(UnityEngine.Color value);
    // 0x0600005D  slot 65535  RVA 0x02BCB2C8
    public ColorTweenMode get_tweenMode();
    // 0x0600005E  slot 65535  RVA 0x02BCB2D0
    public void set_tweenMode(ColorTweenMode value);
    // 0x0600005F  slot 6  RVA 0x02BCB2D8
    public virtual sealed float get_duration();
    // 0x06000060  slot 65535  RVA 0x02BCB2E0
    public void set_duration(float value);
    // 0x06000061  slot 5  RVA 0x02BCB2E8
    public virtual sealed bool get_ignoreTimeScale();
    // 0x06000062  slot 65535  RVA 0x02BCB2F0
    public void set_ignoreTimeScale(bool value);
    // 0x06000063  slot 4  RVA 0x02BCB2FC
    public virtual sealed void TweenValue(float floatPercentage);
    // 0x06000064  slot 65535  RVA 0x02BCB3D0
    public void AddOnChangedCallback(UnityEngine.Events.UnityAction<UnityEngine.Color> callback);
    // 0x06000065  slot 65535  RVA 0x02BCB468
    public bool GetIgnoreTimescale();
    // 0x06000066  slot 65535  RVA 0x02BCB470
    public float GetDuration();
    // 0x06000067  slot 7  RVA 0x02BCB3C0
    public virtual sealed bool ValidTarget();
    // 0x1700000D
    public T startColor { get; set; }
    // 0x1700000E
    public T targetColor { get; set; }
    // 0x1700000F
    public T tweenMode { get; set; }
    // 0x17000010
    public T duration { get; set; }
    // 0x17000011
    public T ignoreTimeScale { get; set; }
  }
}

  // token 0x02000019
  public class FloatTweenCallback : UnityEngine.Events.UnityEvent<float>
  {
    // 0x06000076  slot 65535  RVA 0x04E15FE4
    public void .ctor();
  }

namespace TMPro
{
  // token 0x02000018
  internal sealed struct FloatTween
  {
    // 0x04000075
    FloatTweenCallback m_Target;
    // 0x04000076
    float m_StartValue;
    // 0x04000077
    float m_TargetValue;
    // 0x04000078
    float m_Duration;
    // 0x04000079
    bool m_IgnoreTimeScale;
    // 0x06000069  slot 65535  RVA 0x02BCBB20
    public float get_startValue();
    // 0x0600006A  slot 65535  RVA 0x02BCBB28
    public void set_startValue(float value);
    // 0x0600006B  slot 65535  RVA 0x02BCBB30
    public float get_targetValue();
    // 0x0600006C  slot 65535  RVA 0x02BCBB38
    public void set_targetValue(float value);
    // 0x0600006D  slot 6  RVA 0x02BCBB40
    public virtual sealed float get_duration();
    // 0x0600006E  slot 65535  RVA 0x02BCBB48
    public void set_duration(float value);
    // 0x0600006F  slot 5  RVA 0x02BCBB50
    public virtual sealed bool get_ignoreTimeScale();
    // 0x06000070  slot 65535  RVA 0x02BCBB58
    public void set_ignoreTimeScale(bool value);
    // 0x06000071  slot 4  RVA 0x02BCBB64
    public virtual sealed void TweenValue(float floatPercentage);
    // 0x06000072  slot 65535  RVA 0x02BCBBFC
    public void AddOnChangedCallback(UnityEngine.Events.UnityAction<float> callback);
    // 0x06000073  slot 65535  RVA 0x02BCBC94
    public bool GetIgnoreTimescale();
    // 0x06000074  slot 65535  RVA 0x02BCBC9C
    public float GetDuration();
    // 0x06000075  slot 7  RVA 0x02BCBBEC
    public virtual sealed bool ValidTarget();
    // 0x17000012
    public T startValue { get; set; }
    // 0x17000013
    public T targetValue { get; set; }
    // 0x17000014
    public T duration { get; set; }
    // 0x17000015
    public T ignoreTimeScale { get; set; }
  }
}

  // token 0x0200001B
  private sealed class <Start>d__2
  {
    // 0x0400007C
    int <>1__state;
    // 0x0400007D
    object <>2__current;
    // 0x0400007E
    T tweenInfo;
    // 0x0400007F
    float <elapsedTime>5__2;
    // 0x0600007C  slot 65535  no body
    public void .ctor(int <>1__state);
    // 0x0600007D  slot 5  no body
    private virtual sealed void System.IDisposable.Dispose();
    // 0x0600007E  slot 6  no body
    private virtual sealed bool MoveNext();
    // 0x0600007F  slot 4  no body
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x06000080  slot 8  no body
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000081  slot 7  no body
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x17000016
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x17000017
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace TMPro
{
  // token 0x0200001A
  internal class TweenRunner`1
  {
    // 0x0400007A
    UnityEngine.MonoBehaviour m_CoroutineContainer;
    // 0x0400007B
    System.Collections.IEnumerator m_Tween;
    // 0x06000077  slot 65535  no body
    private static System.Collections.IEnumerator Start(T tweenInfo);
    // 0x06000078  slot 65535  no body
    public void Init(UnityEngine.MonoBehaviour coroutineContainer);
    // 0x06000079  slot 65535  no body
    public void StartTween(T info);
    // 0x0600007A  slot 65535  no body
    public void StopTween();
    // 0x0600007B  slot 65535  no body
    public void .ctor();
  }
}

  // token 0x0200001D
  public sealed struct Resources
  {
    // 0x04000088
    UnityEngine.Sprite standard;
    // 0x04000089
    UnityEngine.Sprite background;
    // 0x0400008A
    UnityEngine.Sprite inputField;
    // 0x0400008B
    UnityEngine.Sprite knob;
    // 0x0400008C
    UnityEngine.Sprite checkmark;
    // 0x0400008D
    UnityEngine.Sprite dropdown;
    // 0x0400008E
    UnityEngine.Sprite mask;
  }

namespace TMPro
{
  // token 0x0200001C
  public sealed interface TMP_DefaultControls
  {
    // 0x04000080
    float kWidth;
    // 0x04000081
    float kThickHeight;
    // 0x04000082
    float kThinHeight;
    // 0x04000083
    UnityEngine.Vector2 s_TextElementSize;
    // 0x04000084
    UnityEngine.Vector2 s_ThickElementSize;
    // 0x04000085
    UnityEngine.Vector2 s_ThinElementSize;
    // 0x04000086
    UnityEngine.Color s_DefaultSelectableColor;
    // 0x04000087
    UnityEngine.Color s_TextColor;
    // 0x06000082  slot 65535  RVA 0x02BD0A10
    private static UnityEngine.GameObject CreateUIElementRoot(string name, UnityEngine.Vector2 size);
    // 0x06000083  slot 65535  RVA 0x02BD0ABC
    private static UnityEngine.GameObject CreateUIObject(string name, UnityEngine.GameObject parent);
    // 0x06000084  slot 65535  RVA 0x02BD0C9C
    private static void SetDefaultTextValues(TMPro.TMP_Text lbl);
    // 0x06000085  slot 65535  RVA 0x02BD0D30
    private static void SetDefaultColorTransitionValues(UnityEngine.UI.Selectable slider);
    // 0x06000086  slot 65535  RVA 0x02BD0B88
    private static void SetParentAndAlign(UnityEngine.GameObject child, UnityEngine.GameObject parent);
    // 0x06000087  slot 65535  RVA 0x02BD0DB0
    private static void SetLayerRecursively(UnityEngine.GameObject go, int layer);
    // 0x06000088  slot 65535  RVA 0x02BD0EA8
    public static UnityEngine.GameObject CreateScrollbar(Resources resources);
    // 0x06000089  slot 65535  RVA 0x02BD1138
    public static UnityEngine.GameObject CreateButton(Resources resources);
    // 0x0600008A  slot 65535  RVA 0x02BD1394
    public static UnityEngine.GameObject CreateText(Resources resources);
    // 0x0600008B  slot 65535  RVA 0x02BD1440
    public static UnityEngine.GameObject CreateInputField(Resources resources);
    // 0x0600008C  slot 65535  RVA 0x02BD199C
    public static UnityEngine.GameObject CreateDropdown(Resources resources);
    // 0x0600008D  slot 65535  RVA 0x02BD2834
    private static void .cctor();
  }
}

  // token 0x0200001F
  protected class DropdownItem : UnityEngine.MonoBehaviour
  {
    // 0x040000A0
    TMPro.TMP_Text m_Text;
    // 0x040000A1
    UnityEngine.UI.Image m_Image;
    // 0x040000A2
    UnityEngine.RectTransform m_RectTransform;
    // 0x040000A3
    UnityEngine.UI.Toggle m_Toggle;
    // 0x060000C3  slot 65535  RVA 0x04E16344
    public TMPro.TMP_Text get_text();
    // 0x060000C4  slot 65535  RVA 0x04E1634C
    public void set_text(TMPro.TMP_Text value);
    // 0x060000C5  slot 65535  RVA 0x04E16354
    public UnityEngine.UI.Image get_image();
    // 0x060000C6  slot 65535  RVA 0x04E1635C
    public void set_image(UnityEngine.UI.Image value);
    // 0x060000C7  slot 65535  RVA 0x04E16364
    public UnityEngine.RectTransform get_rectTransform();
    // 0x060000C8  slot 65535  RVA 0x04E1636C
    public void set_rectTransform(UnityEngine.RectTransform value);
    // 0x060000C9  slot 65535  RVA 0x04E16374
    public UnityEngine.UI.Toggle get_toggle();
    // 0x060000CA  slot 65535  RVA 0x04E1637C
    public void set_toggle(UnityEngine.UI.Toggle value);
    // 0x060000CB  slot 6  RVA 0x04E16384
    public virtual void OnPointerEnter(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060000CC  slot 7  RVA 0x04E1640C
    public virtual void OnCancel(UnityEngine.EventSystems.BaseEventData eventData);
    // 0x060000CD  slot 65535  RVA 0x04E164BC
    public void .ctor();
    // 0x17000023
    public T text { get; set; }
    // 0x17000024
    public T image { get; set; }
    // 0x17000025
    public T rectTransform { get; set; }
    // 0x17000026
    public T toggle { get; set; }
  }

  // token 0x02000020
  public class OptionData
  {
    // 0x040000A4
    string m_Text;
    // 0x040000A5
    UnityEngine.Sprite m_Image;
    // 0x060000CE  slot 65535  RVA 0x04E164C4
    public string get_text();
    // 0x060000CF  slot 65535  RVA 0x04E164CC
    public void set_text(string value);
    // 0x060000D0  slot 65535  RVA 0x04E164D4
    public UnityEngine.Sprite get_image();
    // 0x060000D1  slot 65535  RVA 0x04E164DC
    public void set_image(UnityEngine.Sprite value);
    // 0x060000D2  slot 65535  RVA 0x04E164E4
    public void .ctor();
    // 0x060000D3  slot 65535  RVA 0x04E164EC
    public void .ctor(string text);
    // 0x060000D4  slot 65535  RVA 0x04E16518
    public void .ctor(UnityEngine.Sprite image);
    // 0x060000D5  slot 65535  RVA 0x04E16544
    public void .ctor(string text, UnityEngine.Sprite image);
    // 0x17000027
    public T text { get; set; }
    // 0x17000028
    public T image { get; set; }
  }

  // token 0x02000021
  public class OptionDataList
  {
    // 0x040000A6
    System.Collections.Generic.List<OptionData> m_Options;
    // 0x060000D6  slot 65535  RVA 0x04E1657C
    public System.Collections.Generic.List<OptionData> get_options();
    // 0x060000D7  slot 65535  RVA 0x04E16584
    public void set_options(System.Collections.Generic.List<OptionData> value);
    // 0x060000D8  slot 65535  RVA 0x04E1658C
    public void .ctor();
    // 0x17000029
    public T options { get; set; }
  }

  // token 0x02000022
  public class DropdownEvent : UnityEngine.Events.UnityEvent<int>
  {
    // 0x060000D9  slot 65535  RVA 0x04E162F8
    public void .ctor();
  }

  // token 0x02000023
  private sealed class <>c__DisplayClass69_0
  {
    // 0x040000A7
    DropdownItem item;
    // 0x040000A8
    TMPro.TMP_Dropdown <>4__this;
    // 0x060000DA  slot 65535  RVA 0x04E16194
    public void .ctor();
    // 0x060000DB  slot 65535  RVA 0x04E1619C
    internal void <Show>b__0(bool x);
  }

  // token 0x02000024
  private sealed class <DelayedDestroyDropdownList>d__81
  {
    // 0x040000A9
    int <>1__state;
    // 0x040000AA
    object <>2__current;
    // 0x040000AB
    float delay;
    // 0x040000AC
    TMPro.TMP_Dropdown <>4__this;
    // 0x060000DC  slot 65535  RVA 0x04E161C8
    public void .ctor(int <>1__state);
    // 0x060000DD  slot 5  RVA 0x04E161F4
    private virtual sealed void System.IDisposable.Dispose();
    // 0x060000DE  slot 6  RVA 0x04E161F8
    private virtual sealed bool MoveNext();
    // 0x060000DF  slot 4  RVA 0x04E162A8
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x060000E0  slot 8  RVA 0x04E162B0
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060000E1  slot 7  RVA 0x04E162F0
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x1700002A
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x1700002B
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace TMPro
{
  // token 0x0200001E
  public class TMP_Dropdown : UnityEngine.UI.Selectable
  {
    // 0x0400008F
    UnityEngine.RectTransform m_Template;
    // 0x04000090
    TMPro.TMP_Text m_CaptionText;
    // 0x04000091
    UnityEngine.UI.Image m_CaptionImage;
    // 0x04000092
    UnityEngine.UI.Graphic m_Placeholder;
    // 0x04000093
    TMPro.TMP_Text m_ItemText;
    // 0x04000094
    UnityEngine.UI.Image m_ItemImage;
    // 0x04000095
    int m_Value;
    // 0x04000096
    OptionDataList m_Options;
    // 0x04000097
    DropdownEvent m_OnValueChanged;
    // 0x04000098
    float m_AlphaFadeSpeed;
    // 0x04000099
    UnityEngine.GameObject m_Dropdown;
    // 0x0400009A
    UnityEngine.GameObject m_Blocker;
    // 0x0400009B
    System.Collections.Generic.List<DropdownItem> m_Items;
    // 0x0400009C
    TMPro.TweenRunner<TMPro.FloatTween> m_AlphaTweenRunner;
    // 0x0400009D
    bool validTemplate;
    // 0x0400009E
    UnityEngine.Coroutine m_Coroutine;
    // 0x0400009F
    OptionData s_NoOptionData;
    // 0x0600008E  slot 65535  RVA 0x02BD2924
    public UnityEngine.RectTransform get_template();
    // 0x0600008F  slot 65535  RVA 0x02BD258C
    public void set_template(UnityEngine.RectTransform value);
    // 0x06000090  slot 65535  RVA 0x02BD292C
    public TMPro.TMP_Text get_captionText();
    // 0x06000091  slot 65535  RVA 0x02BD2594
    public void set_captionText(TMPro.TMP_Text value);
    // 0x06000092  slot 65535  RVA 0x02BD2934
    public UnityEngine.UI.Image get_captionImage();
    // 0x06000093  slot 65535  RVA 0x02BD293C
    public void set_captionImage(UnityEngine.UI.Image value);
    // 0x06000094  slot 65535  RVA 0x02BD2944
    public UnityEngine.UI.Graphic get_placeholder();
    // 0x06000095  slot 65535  RVA 0x02BD294C
    public void set_placeholder(UnityEngine.UI.Graphic value);
    // 0x06000096  slot 65535  RVA 0x02BD2954
    public TMPro.TMP_Text get_itemText();
    // 0x06000097  slot 65535  RVA 0x02BD259C
    public void set_itemText(TMPro.TMP_Text value);
    // 0x06000098  slot 65535  RVA 0x02BD295C
    public UnityEngine.UI.Image get_itemImage();
    // 0x06000099  slot 65535  RVA 0x02BD2964
    public void set_itemImage(UnityEngine.UI.Image value);
    // 0x0600009A  slot 65535  RVA 0x02BD25A4
    public System.Collections.Generic.List<OptionData> get_options();
    // 0x0600009B  slot 65535  RVA 0x02BD296C
    public void set_options(System.Collections.Generic.List<OptionData> value);
    // 0x0600009C  slot 65535  RVA 0x02BD2988
    public DropdownEvent get_onValueChanged();
    // 0x0600009D  slot 65535  RVA 0x02BD2990
    public void set_onValueChanged(DropdownEvent value);
    // 0x0600009E  slot 65535  RVA 0x02BD2998
    public float get_alphaFadeSpeed();
    // 0x0600009F  slot 65535  RVA 0x02BD29A0
    public void set_alphaFadeSpeed(float value);
    // 0x060000A0  slot 65535  RVA 0x02BD29A8
    public int get_value();
    // 0x060000A1  slot 65535  RVA 0x02BD29B0
    public void set_value(int value);
    // 0x060000A2  slot 65535  RVA 0x02BD2B04
    public void SetValueWithoutNotify(int input);
    // 0x060000A3  slot 65535  RVA 0x02BD29B8
    private void SetValue(int value, bool sendCallback);
    // 0x060000A4  slot 65535  RVA 0x02BD2B0C
    public bool get_IsExpanded();
    // 0x060000A5  slot 65535  RVA 0x02BD2B78
    protected void .ctor();
    // 0x060000A6  slot 4  RVA 0x02BD2C80
    protected virtual void Awake();
    // 0x060000A7  slot 6  RVA 0x02BD2D98
    protected virtual void Start();
    // 0x060000A8  slot 7  RVA 0x02BD2E30
    protected virtual void OnDisable();
    // 0x060000A9  slot 65535  RVA 0x02BD25C0
    public void RefreshShownValue();
    // 0x060000AA  slot 65535  RVA 0x02BD307C
    public void AddOptions(System.Collections.Generic.List<OptionData> options);
    // 0x060000AB  slot 65535  RVA 0x02BD30F0
    public void AddOptions(System.Collections.Generic.List<string> options);
    // 0x060000AC  slot 65535  RVA 0x02BD31FC
    public void AddOptions(System.Collections.Generic.List<UnityEngine.Sprite> options);
    // 0x060000AD  slot 65535  RVA 0x02BD3308
    public void ClearOptions();
    // 0x060000AE  slot 65535  RVA 0x02BD33B0
    private void SetupTemplate();
    // 0x060000AF  slot 65535  no body
    private static T GetOrAddComponent(UnityEngine.GameObject go);
    // 0x060000B0  slot 42  RVA 0x02BD3AC8
    public virtual void OnPointerClick(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060000B1  slot 43  RVA 0x02BD4750
    public virtual void OnSubmit(UnityEngine.EventSystems.BaseEventData eventData);
    // 0x060000B2  slot 44  RVA 0x02BD4754
    public virtual void OnCancel(UnityEngine.EventSystems.BaseEventData eventData);
    // 0x060000B3  slot 65535  RVA 0x02BD3ACC
    public void Show();
    // 0x060000B4  slot 45  RVA 0x02BD4C98
    protected virtual UnityEngine.GameObject CreateBlocker(UnityEngine.Canvas rootCanvas);
    // 0x060000B5  slot 46  RVA 0x02BD5110
    protected virtual void DestroyBlocker(UnityEngine.GameObject blocker);
    // 0x060000B6  slot 47  RVA 0x02BD5174
    protected virtual UnityEngine.GameObject CreateDropdownList(UnityEngine.GameObject template);
    // 0x060000B7  slot 48  RVA 0x02BD51EC
    protected virtual void DestroyDropdownList(UnityEngine.GameObject dropdownList);
    // 0x060000B8  slot 49  RVA 0x02BD5250
    protected virtual DropdownItem CreateItem(DropdownItem itemTemplate);
    // 0x060000B9  slot 50  RVA 0x02BD52C8
    protected virtual void DestroyItem(DropdownItem item);
    // 0x060000BA  slot 65535  RVA 0x02BD488C
    private DropdownItem AddItem(OptionData data, bool selected, DropdownItem itemTemplate, System.Collections.Generic.List<DropdownItem> items);
    // 0x060000BB  slot 65535  RVA 0x02BD52CC
    private void AlphaFadeList(float duration, float alpha);
    // 0x060000BC  slot 65535  RVA 0x02BD4B60
    private void AlphaFadeList(float duration, float start, float end);
    // 0x060000BD  slot 65535  RVA 0x02BD5350
    private void SetAlpha(float alpha);
    // 0x060000BE  slot 65535  RVA 0x02BD4758
    public void Hide();
    // 0x060000BF  slot 65535  RVA 0x02BD5410
    private System.Collections.IEnumerator DelayedDestroyDropdownList(float delay);
    // 0x060000C0  slot 65535  RVA 0x02BD2ED0
    private void ImmediateDestroyDropdownList();
    // 0x060000C1  slot 65535  RVA 0x02BD548C
    private void OnSelectItem(UnityEngine.UI.Toggle toggle);
    // 0x060000C2  slot 65535  RVA 0x02BD55CC
    private static void .cctor();
    // 0x17000018
    public T template { get; set; }
    // 0x17000019
    public T captionText { get; set; }
    // 0x1700001A
    public T captionImage { get; set; }
    // 0x1700001B
    public T placeholder { get; set; }
    // 0x1700001C
    public T itemText { get; set; }
    // 0x1700001D
    public T itemImage { get; set; }
    // 0x1700001E
    public TProcessor options { get; set; }
    // 0x1700001F
    public FieldType onValueChanged { get; set; }
    // 0x17000020
    public ReturnType alphaFadeSpeed { get; set; }
    // 0x17000021
    public FieldType value { get; set; }
    // 0x17000022
    public ReturnType IsExpanded { get; set; }
  }
}

namespace TMPro
{
  // token 0x02000025
  public sealed enum AtlasPopulationMode
  {
    // 0x040000AD
    int value__;
    // 0x040000AE
    TMPro.AtlasPopulationMode Static;
    // 0x040000AF
    TMPro.AtlasPopulationMode Dynamic;
  }
}

  // token 0x02000027
  private sealed class <>c
  {
    // 0x040000EE
    <>c <>9;
    // 0x040000EF
    System.Func<TMPro.TMP_Character, uint> <>9__124_0;
    // 0x040000F0
    System.Func<UnityEngine.TextCore.Glyph, uint> <>9__125_0;
    // 0x06000141  slot 65535  RVA 0x04E16608
    private static void .cctor();
    // 0x06000142  slot 65535  RVA 0x04E16668
    public void .ctor();
    // 0x06000143  slot 65535  RVA 0x04E16670
    internal uint <SortCharacterTable>b__124_0(TMPro.TMP_Character c);
    // 0x06000144  slot 65535  RVA 0x04E16688
    internal uint <SortGlyphTable>b__125_0(UnityEngine.TextCore.Glyph c);
  }

namespace TMPro
{
  // token 0x02000026
  public class TMP_FontAsset : TMPro.TMP_Asset
  {
    // 0x040000B0
    string m_Version;
    // 0x040000B1
    string m_SourceFontFileGUID;
    // 0x040000B2
    UnityEngine.Font m_SourceFontFile;
    // 0x040000B3
    TMPro.AtlasPopulationMode m_AtlasPopulationMode;
    // 0x040000B4
    UnityEngine.TextCore.FaceInfo m_FaceInfo;
    // 0x040000B5
    System.Collections.Generic.List<UnityEngine.TextCore.Glyph> m_GlyphTable;
    // 0x040000B6
    System.Collections.Generic.Dictionary<uint, UnityEngine.TextCore.Glyph> m_GlyphLookupDictionary;
    // 0x040000B7
    System.Collections.Generic.List<TMPro.TMP_Character> m_CharacterTable;
    // 0x040000B8
    System.Collections.Generic.Dictionary<uint, TMPro.TMP_Character> m_CharacterLookupDictionary;
    // 0x040000B9
    UnityEngine.Texture2D m_AtlasTexture;
    // 0x040000BA
    UnityEngine.Texture2D[] m_AtlasTextures;
    // 0x040000BB
    int m_AtlasTextureIndex;
    // 0x040000BC
    bool m_IsMultiAtlasTexturesEnabled;
    // 0x040000BD
    bool m_ClearDynamicDataOnBuild;
    // 0x040000BE
    System.Collections.Generic.List<UnityEngine.TextCore.GlyphRect> m_UsedGlyphRects;
    // 0x040000BF
    System.Collections.Generic.List<UnityEngine.TextCore.GlyphRect> m_FreeGlyphRects;
    // 0x040000C0
    TMPro.FaceInfo_Legacy m_fontInfo;
    // 0x040000C1
    UnityEngine.Texture2D atlas;
    // 0x040000C2
    int m_AtlasWidth;
    // 0x040000C3
    int m_AtlasHeight;
    // 0x040000C4
    int m_AtlasPadding;
    // 0x040000C5
    UnityEngine.TextCore.LowLevel.GlyphRenderMode m_AtlasRenderMode;
    // 0x040000C6
    System.Collections.Generic.List<TMPro.TMP_Glyph> m_glyphInfoList;
    // 0x040000C7
    TMPro.KerningTable m_KerningTable;
    // 0x040000C8
    TMPro.TMP_FontFeatureTable m_FontFeatureTable;
    // 0x040000C9
    System.Collections.Generic.List<TMPro.TMP_FontAsset> fallbackFontAssets;
    // 0x040000CA
    System.Collections.Generic.List<TMPro.TMP_FontAsset> m_FallbackFontAssetTable;
    // 0x040000CB
    TMPro.FontAssetCreationSettings m_CreationSettings;
    // 0x040000CC
    TMPro.TMP_FontWeightPair[] m_FontWeightTable;
    // 0x040000CD
    TMPro.TMP_FontWeightPair[] fontWeights;
    // 0x040000CE
    float normalStyle;
    // 0x040000CF
    float normalSpacingOffset;
    // 0x040000D0
    float boldStyle;
    // 0x040000D1
    float boldSpacing;
    // 0x040000D2
    byte italicStyle;
    // 0x040000D3
    byte tabSize;
    // 0x040000D4
    bool IsFontAssetLookupTablesDirty;
    // 0x040000D5
    Unity.Profiling.ProfilerMarker k_ReadFontAssetDefinitionMarker;
    // 0x040000D6
    Unity.Profiling.ProfilerMarker k_AddSynthesizedCharactersMarker;
    // 0x040000D7
    Unity.Profiling.ProfilerMarker k_TryAddCharacterMarker;
    // 0x040000D8
    Unity.Profiling.ProfilerMarker k_TryAddCharactersMarker;
    // 0x040000D9
    Unity.Profiling.ProfilerMarker k_UpdateGlyphAdjustmentRecordsMarker;
    // 0x040000DA
    Unity.Profiling.ProfilerMarker k_ClearFontAssetDataMarker;
    // 0x040000DB
    Unity.Profiling.ProfilerMarker k_UpdateFontAssetDataMarker;
    // 0x040000DC
    string s_DefaultMaterialSuffix;
    // 0x040000DD
    System.Collections.Generic.HashSet<int> FallbackSearchQueryLookup;
    // 0x040000DE
    System.Collections.Generic.HashSet<int> k_SearchedFontAssetLookup;
    // 0x040000DF
    System.Collections.Generic.List<TMPro.TMP_FontAsset> k_FontAssets_FontFeaturesUpdateQueue;
    // 0x040000E0
    System.Collections.Generic.HashSet<int> k_FontAssets_FontFeaturesUpdateQueueLookup;
    // 0x040000E1
    System.Collections.Generic.List<TMPro.TMP_FontAsset> k_FontAssets_AtlasTexturesUpdateQueue;
    // 0x040000E2
    System.Collections.Generic.HashSet<int> k_FontAssets_AtlasTexturesUpdateQueueLookup;
    // 0x040000E3
    System.Collections.Generic.List<UnityEngine.TextCore.Glyph> m_GlyphsToRender;
    // 0x040000E4
    System.Collections.Generic.List<UnityEngine.TextCore.Glyph> m_GlyphsRendered;
    // 0x040000E5
    System.Collections.Generic.List<uint> m_GlyphIndexList;
    // 0x040000E6
    System.Collections.Generic.List<uint> m_GlyphIndexListNewlyAdded;
    // 0x040000E7
    System.Collections.Generic.List<uint> m_GlyphsToAdd;
    // 0x040000E8
    System.Collections.Generic.HashSet<uint> m_GlyphsToAddLookup;
    // 0x040000E9
    System.Collections.Generic.List<TMPro.TMP_Character> m_CharactersToAdd;
    // 0x040000EA
    System.Collections.Generic.HashSet<uint> m_CharactersToAddLookup;
    // 0x040000EB
    System.Collections.Generic.List<uint> s_MissingCharacterList;
    // 0x040000EC
    System.Collections.Generic.HashSet<uint> m_MissingUnicodesFromFontFile;
    // 0x040000ED
    uint[] k_GlyphIndexArray;
    // 0x060000E2  slot 65535  RVA 0x02BD5640
    public string get_version();
    // 0x060000E3  slot 65535  RVA 0x02BD5648
    internal void set_version(string value);
    // 0x060000E4  slot 65535  RVA 0x02BD5650
    public UnityEngine.Font get_sourceFontFile();
    // 0x060000E5  slot 65535  RVA 0x02BD5658
    internal void set_sourceFontFile(UnityEngine.Font value);
    // 0x060000E6  slot 65535  RVA 0x02BD5660
    public TMPro.AtlasPopulationMode get_atlasPopulationMode();
    // 0x060000E7  slot 65535  RVA 0x02BD5668
    public void set_atlasPopulationMode(TMPro.AtlasPopulationMode value);
    // 0x060000E8  slot 65535  RVA 0x02BD5670
    public UnityEngine.TextCore.FaceInfo get_faceInfo();
    // 0x060000E9  slot 65535  RVA 0x02BD5680
    public void set_faceInfo(UnityEngine.TextCore.FaceInfo value);
    // 0x060000EA  slot 65535  RVA 0x02BD569C
    public System.Collections.Generic.List<UnityEngine.TextCore.Glyph> get_glyphTable();
    // 0x060000EB  slot 65535  RVA 0x02BD56A4
    internal void set_glyphTable(System.Collections.Generic.List<UnityEngine.TextCore.Glyph> value);
    // 0x060000EC  slot 65535  RVA 0x02BD56AC
    public System.Collections.Generic.Dictionary<uint, UnityEngine.TextCore.Glyph> get_glyphLookupTable();
    // 0x060000ED  slot 65535  RVA 0x02BD594C
    public System.Collections.Generic.List<TMPro.TMP_Character> get_characterTable();
    // 0x060000EE  slot 65535  RVA 0x02BD5954
    internal void set_characterTable(System.Collections.Generic.List<TMPro.TMP_Character> value);
    // 0x060000EF  slot 65535  RVA 0x02BD595C
    public System.Collections.Generic.Dictionary<uint, TMPro.TMP_Character> get_characterLookupTable();
    // 0x060000F0  slot 65535  RVA 0x02BD598C
    public UnityEngine.Texture2D get_atlasTexture();
    // 0x060000F1  slot 65535  RVA 0x02BD5A30
    public UnityEngine.Texture2D[] get_atlasTextures();
    // 0x060000F2  slot 65535  RVA 0x02BD5A38
    public void set_atlasTextures(UnityEngine.Texture2D[] value);
    // 0x060000F3  slot 65535  RVA 0x02BD5A40
    public int get_atlasTextureCount();
    // 0x060000F4  slot 65535  RVA 0x02BD5A4C
    public bool get_isMultiAtlasTexturesEnabled();
    // 0x060000F5  slot 65535  RVA 0x02BD5A54
    public void set_isMultiAtlasTexturesEnabled(bool value);
    // 0x060000F6  slot 65535  RVA 0x02BD5A60
    internal bool get_clearDynamicDataOnBuild();
    // 0x060000F7  slot 65535  RVA 0x02BD5A68
    internal void set_clearDynamicDataOnBuild(bool value);
    // 0x060000F8  slot 65535  RVA 0x02BD5A74
    internal System.Collections.Generic.List<UnityEngine.TextCore.GlyphRect> get_usedGlyphRects();
    // 0x060000F9  slot 65535  RVA 0x02BD5A7C
    internal void set_usedGlyphRects(System.Collections.Generic.List<UnityEngine.TextCore.GlyphRect> value);
    // 0x060000FA  slot 65535  RVA 0x02BD5A84
    internal System.Collections.Generic.List<UnityEngine.TextCore.GlyphRect> get_freeGlyphRects();
    // 0x060000FB  slot 65535  RVA 0x02BD5A8C
    internal void set_freeGlyphRects(System.Collections.Generic.List<UnityEngine.TextCore.GlyphRect> value);
    // 0x060000FC  slot 65535  RVA 0x02BD5A94
    public TMPro.FaceInfo_Legacy get_fontInfo();
    // 0x060000FD  slot 65535  RVA 0x02BD5A9C
    public int get_atlasWidth();
    // 0x060000FE  slot 65535  RVA 0x02BD5AA4
    internal void set_atlasWidth(int value);
    // 0x060000FF  slot 65535  RVA 0x02BD5AAC
    public int get_atlasHeight();
    // 0x06000100  slot 65535  RVA 0x02BD5AB4
    internal void set_atlasHeight(int value);
    // 0x06000101  slot 65535  RVA 0x02BD5ABC
    public int get_atlasPadding();
    // 0x06000102  slot 65535  RVA 0x02BD5AC4
    internal void set_atlasPadding(int value);
    // 0x06000103  slot 65535  RVA 0x02BD5ACC
    public UnityEngine.TextCore.LowLevel.GlyphRenderMode get_atlasRenderMode();
    // 0x06000104  slot 65535  RVA 0x02BD5AD4
    internal void set_atlasRenderMode(UnityEngine.TextCore.LowLevel.GlyphRenderMode value);
    // 0x06000105  slot 65535  RVA 0x02BD5ADC
    public TMPro.TMP_FontFeatureTable get_fontFeatureTable();
    // 0x06000106  slot 65535  RVA 0x02BD5AE4
    internal void set_fontFeatureTable(TMPro.TMP_FontFeatureTable value);
    // 0x06000107  slot 65535  RVA 0x02BD5AEC
    public System.Collections.Generic.List<TMPro.TMP_FontAsset> get_fallbackFontAssetTable();
    // 0x06000108  slot 65535  RVA 0x02BD5AF4
    public void set_fallbackFontAssetTable(System.Collections.Generic.List<TMPro.TMP_FontAsset> value);
    // 0x06000109  slot 65535  RVA 0x02BD5AFC
    public TMPro.FontAssetCreationSettings get_creationSettings();
    // 0x0600010A  slot 65535  RVA 0x02BD5B0C
    public void set_creationSettings(TMPro.FontAssetCreationSettings value);
    // 0x0600010B  slot 65535  RVA 0x02BD5B28
    public TMPro.TMP_FontWeightPair[] get_fontWeightTable();
    // 0x0600010C  slot 65535  RVA 0x02BD5B30
    internal void set_fontWeightTable(TMPro.TMP_FontWeightPair[] value);
    // 0x0600010D  slot 65535  RVA 0x02BD5B38
    public static TMPro.TMP_FontAsset CreateFontAsset(UnityEngine.Font font);
    // 0x0600010E  slot 65535  RVA 0x02BD5BC0
    public static TMPro.TMP_FontAsset CreateFontAsset(UnityEngine.Font font, int samplingPointSize, int atlasPadding, UnityEngine.TextCore.LowLevel.GlyphRenderMode renderMode, int atlasWidth, int atlasHeight, TMPro.AtlasPopulationMode atlasPopulationMode, bool enableMultiAtlasSupport);
    // 0x0600010F  slot 65535  RVA 0x02BD60D8
    private void Awake();
    // 0x06000110  slot 65535  RVA 0x02BD56DC
    public void ReadFontAssetDefinition();
    // 0x06000111  slot 65535  RVA 0x02BD6C74
    internal void InitializeDictionaryLookupTables();
    // 0x06000112  slot 65535  RVA 0x02BD6FD0
    internal void InitializeGlyphLookupDictionary();
    // 0x06000113  slot 65535  RVA 0x02BD722C
    internal void InitializeCharacterLookupDictionary();
    // 0x06000114  slot 65535  RVA 0x02BD7444
    internal void InitializeGlyphPaidAdjustmentRecordsLookupDictionary();
    // 0x06000115  slot 65535  RVA 0x02BD6CA0
    internal void AddSynthesizedCharactersAndFaceMetrics();
    // 0x06000116  slot 65535  RVA 0x02BD796C
    private void AddSynthesizedCharacter(uint unicode, bool isFontFaceLoaded, bool addImmediately);
    // 0x06000117  slot 65535  RVA 0x02BD7BA8
    internal void AddCharacterToLookupCache(uint unicode, TMPro.TMP_Character character);
    // 0x06000118  slot 65535  RVA 0x02BD7C64
    internal void SortCharacterTable();
    // 0x06000119  slot 65535  RVA 0x02BD7DC8
    internal void SortGlyphTable();
    // 0x0600011A  slot 65535  RVA 0x02BD7F2C
    internal void SortFontFeatureTable();
    // 0x0600011B  slot 65535  RVA 0x02BD7F48
    internal void SortAllTables();
    // 0x0600011C  slot 65535  RVA 0x02BD7F80
    public bool HasCharacter(int character);
    // 0x0600011D  slot 65535  RVA 0x02BD7FF0
    public bool HasCharacter(char character, bool searchFallbacks, bool tryAddCharacter);
    // 0x0600011E  slot 65535  RVA 0x02BD8D48
    private bool HasCharacter_Internal(uint character, bool searchFallbacks, bool tryAddCharacter);
    // 0x0600011F  slot 65535  RVA 0x02BD8F90
    public bool HasCharacters(string text, System.Collections.Generic.List<char> missingCharacters);
    // 0x06000120  slot 65535  RVA 0x02BD90F8
    public bool HasCharacters(string text, uint[] missingCharacters, bool searchFallbacks, bool tryAddCharacter);
    // 0x06000121  slot 65535  RVA 0x02BD9738
    public bool HasCharacters(string text);
    // 0x06000122  slot 65535  RVA 0x02BD97F8
    public static string GetCharacters(TMPro.TMP_FontAsset fontAsset);
    // 0x06000123  slot 65535  RVA 0x02BD98EC
    public static int[] GetCharactersArray(TMPro.TMP_FontAsset fontAsset);
    // 0x06000124  slot 65535  RVA 0x02BD99E8
    internal uint GetGlyphIndex(uint unicode);
    // 0x06000125  slot 65535  RVA 0x02BD9B14
    internal static void RegisterFontAssetForFontFeatureUpdate(TMPro.TMP_FontAsset fontAsset);
    // 0x06000126  slot 65535  RVA 0x02BD9C24
    internal static void UpdateFontFeaturesForFontAssetsInQueue();
    // 0x06000127  slot 65535  RVA 0x02BDA094
    internal static void RegisterFontAssetForAtlasTextureUpdate(TMPro.TMP_FontAsset fontAsset);
    // 0x06000128  slot 65535  RVA 0x02BDA1A4
    internal static void UpdateAtlasTexturesForFontAssetsInQueue();
    // 0x06000129  slot 65535  RVA 0x02BDA328
    public bool TryAddCharacters(uint[] unicodes, bool includeFontFeatures);
    // 0x0600012A  slot 65535  RVA 0x02BDA354
    public bool TryAddCharacters(uint[] unicodes, uint[] missingUnicodes, bool includeFontFeatures);
    // 0x0600012B  slot 65535  RVA 0x02BDB050
    public bool TryAddCharacters(string characters, bool includeFontFeatures);
    // 0x0600012C  slot 65535  RVA 0x02BDB07C
    public bool TryAddCharacters(string characters, string missingCharacters, bool includeFontFeatures);
    // 0x0600012D  slot 65535  RVA 0x02BD854C
    internal bool TryAddCharacterInternal(uint unicode, TMPro.TMP_Character character);
    // 0x0600012E  slot 65535  RVA 0x02BDBBFC
    internal bool TryGetCharacter_and_QueueRenderToTexture(uint unicode, TMPro.TMP_Character character);
    // 0x0600012F  slot 65535  RVA 0x02BDA324
    internal void TryAddGlyphsToAtlasTextures();
    // 0x06000130  slot 65535  RVA 0x02BDAD10
    private bool TryAddGlyphsToNewAtlasTexture();
    // 0x06000131  slot 65535  RVA 0x02BDB9F0
    private void SetupNewAtlasTexture();
    // 0x06000132  slot 65535  RVA 0x02BDC04C
    internal void UpdateAtlasTexture();
    // 0x06000133  slot 65535  RVA 0x02BD9DA8
    internal void UpdateGlyphAdjustmentRecords();
    // 0x06000134  slot 65535  RVA 0x02BDC1D8
    internal void UpdateGlyphAdjustmentRecords(uint[] glyphIndexes);
    // 0x06000135  slot 65535  RVA 0x02BDC494
    internal void UpdateGlyphAdjustmentRecords(System.Collections.Generic.List<uint> glyphIndexes);
    // 0x06000136  slot 65535  RVA 0x02BDC498
    internal void UpdateGlyphAdjustmentRecords(System.Collections.Generic.List<uint> newGlyphIndexes, System.Collections.Generic.List<uint> allGlyphIndexes);
    // 0x06000137  slot 65535  no body
    private void CopyListDataToArray(System.Collections.Generic.List<T> srcList, T[] dstArray);
    // 0x06000138  slot 65535  RVA 0x02BDC49C
    public void ClearFontAssetData(bool setAtlasSizeToZero);
    // 0x06000139  slot 65535  RVA 0x02BDCA24
    internal void ClearFontAssetDataInternal();
    // 0x0600013A  slot 65535  RVA 0x02BDCA4C
    internal void UpdateFontAssetData();
    // 0x0600013B  slot 65535  RVA 0x02BDC4D0
    internal void ClearFontAssetTables();
    // 0x0600013C  slot 65535  RVA 0x02BDC654
    internal void ClearAtlasTextures(bool setAtlasSizeToZero);
    // 0x0600013D  slot 65535  RVA 0x02BD616C
    internal void UpgradeFontAsset();
    // 0x0600013E  slot 65535  RVA 0x02BD760C
    private void UpgradeGlyphAdjustmentTableToFontFeatureTable();
    // 0x0600013F  slot 65535  RVA 0x02BDCB80
    public void .ctor();
    // 0x06000140  slot 65535  RVA 0x02BDCE5C
    private static void .cctor();
    // 0x1700002C
    public T version { get; set; }
    // 0x1700002D
    public T sourceFontFile { get; set; }
    // 0x1700002E
    public T atlasPopulationMode { get; set; }
    // 0x1700002F
    public T faceInfo { get; set; }
    // 0x17000030
    public T glyphTable { get; set; }
    // 0x17000031
    public T glyphLookupTable { get; set; }
    // 0x17000032
    public T characterTable { get; set; }
    // 0x17000033
    public ArrayType characterLookupTable { get; set; }
    // 0x17000034
    public FieldType atlasTexture { get; set; }
    // 0x17000035
    public ReturnType atlasTextures { get; set; }
    // 0x17000036
    public FieldType atlasTextureCount { get; set; }
    // 0x17000037
    public FieldType isMultiAtlasTexturesEnabled { get; set; }
    // 0x17000038
    public FieldType clearDynamicDataOnBuild { get; set; }
    // 0x17000039
    public ReturnType usedGlyphRects { get; set; }
    // 0x1700003A
    public ReturnType freeGlyphRects { get; set; }
    // 0x1700003B
    public T fontInfo { get; set; }
    // 0x1700003C
    public T atlasWidth { get; set; }
    // 0x1700003D
    public FieldType atlasHeight { get; set; }
    // 0x1700003E
    public FieldType atlasPadding { get; set; }
    // 0x1700003F
    public U atlasRenderMode { get; set; }
    // 0x17000040
    public T fontFeatureTable { get; set; }
    // 0x17000041
    public T fallbackFontAssetTable { get; set; }
    // 0x17000042
    public T creationSettings { get; set; }
    // 0x17000043
    public T fontWeightTable { get; set; }
  }
}

namespace TMPro
{
  // token 0x02000028
  public class FaceInfo_Legacy
  {
    // 0x040000F1
    string Name;
    // 0x040000F2
    float PointSize;
    // 0x040000F3
    float Scale;
    // 0x040000F4
    int CharacterCount;
    // 0x040000F5
    float LineHeight;
    // 0x040000F6
    float Baseline;
    // 0x040000F7
    float Ascender;
    // 0x040000F8
    float CapHeight;
    // 0x040000F9
    float Descender;
    // 0x040000FA
    float CenterLine;
    // 0x040000FB
    float SuperscriptOffset;
    // 0x040000FC
    float SubscriptOffset;
    // 0x040000FD
    float SubSize;
    // 0x040000FE
    float Underline;
    // 0x040000FF
    float UnderlineThickness;
    // 0x04000100
    float strikethrough;
    // 0x04000101
    float strikethroughThickness;
    // 0x04000102
    float TabWidth;
    // 0x04000103
    float Padding;
    // 0x04000104
    float AtlasWidth;
    // 0x04000105
    float AtlasHeight;
    // 0x06000145  slot 65535  RVA 0x02BCB838
    public void .ctor();
  }
}

namespace TMPro
{
  // token 0x02000029
  public class TMP_Glyph : TMPro.TMP_TextElement_Legacy
  {
    // 0x06000146  slot 65535  RVA 0x03728F10
    public static TMPro.TMP_Glyph Clone(TMPro.TMP_Glyph source);
    // 0x06000147  slot 65535  RVA 0x03728FC0
    public void .ctor();
  }
}

namespace TMPro
{
  // token 0x0200002A
  public sealed struct FontAssetCreationSettings
  {
    // 0x04000106
    string sourceFontFileName;
    // 0x04000107
    string sourceFontFileGUID;
    // 0x04000108
    int pointSizeSamplingMode;
    // 0x04000109
    int pointSize;
    // 0x0400010A
    int padding;
    // 0x0400010B
    int packingMode;
    // 0x0400010C
    int atlasWidth;
    // 0x0400010D
    int atlasHeight;
    // 0x0400010E
    int characterSetSelectionMode;
    // 0x0400010F
    string characterSequence;
    // 0x04000110
    string referencedFontAssetGUID;
    // 0x04000111
    string referencedTextAssetGUID;
    // 0x04000112
    int fontStyle;
    // 0x04000113
    float fontStyleModifier;
    // 0x04000114
    int renderMode;
    // 0x04000115
    bool includeFontFeatures;
    // 0x06000148  slot 65535  RVA 0x02BCBCA4
    internal void .ctor(string sourceFontFileGUID, int pointSize, int pointSizeSamplingMode, int padding, int packingMode, int atlasWidth, int atlasHeight, int characterSelectionMode, string characterSet, int renderMode);
  }
}

namespace TMPro
{
  // token 0x0200002B
  public sealed struct TMP_FontWeightPair
  {
    // 0x04000116
    TMPro.TMP_FontAsset regularTypeface;
    // 0x04000117
    TMPro.TMP_FontAsset italicTypeface;
  }
}

namespace TMPro
{
  // token 0x0200002C
  public sealed struct KerningPairKey
  {
    // 0x04000118
    uint ascii_Left;
    // 0x04000119
    uint ascii_Right;
    // 0x0400011A
    uint key;
    // 0x06000149  slot 65535  RVA 0x02BCC310
    public void .ctor(uint ascii_left, uint ascii_right);
  }
}

namespace TMPro
{
  // token 0x0200002D
  public sealed struct GlyphValueRecord_Legacy
  {
    // 0x0400011B
    float xPlacement;
    // 0x0400011C
    float yPlacement;
    // 0x0400011D
    float xAdvance;
    // 0x0400011E
    float yAdvance;
    // 0x0600014A  slot 65535  RVA 0x02BCBDC4
    internal void .ctor(UnityEngine.TextCore.LowLevel.GlyphValueRecord valueRecord);
    // 0x0600014B  slot 65535  RVA 0x02BCBE30
    public static TMPro.GlyphValueRecord_Legacy op_Addition(TMPro.GlyphValueRecord_Legacy a, TMPro.GlyphValueRecord_Legacy b);
  }
}

namespace TMPro
{
  // token 0x0200002E
  public class KerningPair
  {
    // 0x0400011F
    uint m_FirstGlyph;
    // 0x04000120
    TMPro.GlyphValueRecord_Legacy m_FirstGlyphAdjustments;
    // 0x04000121
    uint m_SecondGlyph;
    // 0x04000122
    TMPro.GlyphValueRecord_Legacy m_SecondGlyphAdjustments;
    // 0x04000123
    float xOffset;
    // 0x04000124
    TMPro.KerningPair empty;
    // 0x04000125
    bool m_IgnoreSpacingAdjustments;
    // 0x0600014C  slot 65535  RVA 0x02BCC148
    public uint get_firstGlyph();
    // 0x0600014D  slot 65535  RVA 0x02BCC150
    public void set_firstGlyph(uint value);
    // 0x0600014E  slot 65535  RVA 0x02BCC158
    public TMPro.GlyphValueRecord_Legacy get_firstGlyphAdjustments();
    // 0x0600014F  slot 65535  RVA 0x02BCC164
    public uint get_secondGlyph();
    // 0x06000150  slot 65535  RVA 0x02BCC16C
    public void set_secondGlyph(uint value);
    // 0x06000151  slot 65535  RVA 0x02BCC174
    public TMPro.GlyphValueRecord_Legacy get_secondGlyphAdjustments();
    // 0x06000152  slot 65535  RVA 0x02BCC180
    public bool get_ignoreSpacingAdjustments();
    // 0x06000153  slot 65535  RVA 0x02BCC188
    public void .ctor();
    // 0x06000154  slot 65535  RVA 0x02BCC1B8
    public void .ctor(uint left, uint right, float offset);
    // 0x06000155  slot 65535  RVA 0x02BCC204
    public void .ctor(uint firstGlyph, TMPro.GlyphValueRecord_Legacy firstGlyphAdjustments, uint secondGlyph, TMPro.GlyphValueRecord_Legacy secondGlyphAdjustments);
    // 0x06000156  slot 65535  RVA 0x02BCC290
    internal void ConvertLegacyKerningData();
    // 0x06000157  slot 65535  RVA 0x02BCC29C
    private static void .cctor();
    // 0x17000044
    public T firstGlyph { get; set; }
    // 0x17000045
    public T firstGlyphAdjustments { get; set; }
    // 0x17000046
    public T secondGlyph { get; set; }
    // 0x17000047
    public T secondGlyphAdjustments { get; set; }
    // 0x17000048
    public T ignoreSpacingAdjustments { get; set; }
  }
}

  // token 0x02000030
  private sealed class <>c__DisplayClass3_0
  {
    // 0x04000127
    uint first;
    // 0x04000128
    uint second;
    // 0x0600015F  slot 65535  RVA 0x04E160C8
    public void .ctor();
    // 0x06000160  slot 65535  RVA 0x04E160D0
    internal bool <AddKerningPair>b__0(TMPro.KerningPair item);
  }

  // token 0x02000031
  private sealed class <>c__DisplayClass4_0
  {
    // 0x04000129
    uint first;
    // 0x0400012A
    uint second;
    // 0x06000161  slot 65535  RVA 0x04E1610C
    public void .ctor();
    // 0x06000162  slot 65535  RVA 0x04E16114
    internal bool <AddGlyphPairAdjustmentRecord>b__0(TMPro.KerningPair item);
  }

  // token 0x02000032
  private sealed class <>c__DisplayClass5_0
  {
    // 0x0400012B
    int left;
    // 0x0400012C
    int right;
    // 0x06000163  slot 65535  RVA 0x04E16150
    public void .ctor();
    // 0x06000164  slot 65535  RVA 0x04E16158
    internal bool <RemoveKerningPair>b__0(TMPro.KerningPair item);
  }

  // token 0x02000033
  private sealed class <>c
  {
    // 0x0400012D
    <>c <>9;
    // 0x0400012E
    System.Func<TMPro.KerningPair, uint> <>9__7_0;
    // 0x0400012F
    System.Func<TMPro.KerningPair, uint> <>9__7_1;
    // 0x06000165  slot 65535  RVA 0x04E16030
    private static void .cctor();
    // 0x06000166  slot 65535  RVA 0x04E16090
    public void .ctor();
    // 0x06000167  slot 65535  RVA 0x04E16098
    internal uint <SortKerningPairs>b__7_0(TMPro.KerningPair s);
    // 0x06000168  slot 65535  RVA 0x04E160B0
    internal uint <SortKerningPairs>b__7_1(TMPro.KerningPair s);
  }

namespace TMPro
{
  // token 0x0200002F
  public class KerningTable
  {
    // 0x04000126
    System.Collections.Generic.List<TMPro.KerningPair> kerningPairs;
    // 0x06000158  slot 65535  RVA 0x02BCC320
    public void .ctor();
    // 0x06000159  slot 65535  RVA 0x02BCC39C
    public void AddKerningPair();
    // 0x0600015A  slot 65535  RVA 0x02BCC4E4
    public int AddKerningPair(uint first, uint second, float offset);
    // 0x0600015B  slot 65535  RVA 0x02BCC660
    public int AddGlyphPairAdjustmentRecord(uint first, TMPro.GlyphValueRecord_Legacy firstAdjustments, uint second, TMPro.GlyphValueRecord_Legacy secondAdjustments);
    // 0x0600015C  slot 65535  RVA 0x02BCC81C
    public void RemoveKerningPair(int left, int right);
    // 0x0600015D  slot 65535  RVA 0x02BCC950
    public void RemoveKerningPair(int index);
    // 0x0600015E  slot 65535  RVA 0x02BCC9B4
    public void SortKerningPairs();
  }
}

namespace TMPro
{
  // token 0x02000034
  public sealed interface TMP_FontUtilities
  {
    // 0x04000130
    System.Collections.Generic.List<int> k_searchedFontAssets;
    // 0x06000169  slot 65535  RVA 0x03728AC0
    public static TMPro.TMP_FontAsset SearchForCharacter(TMPro.TMP_FontAsset font, uint unicode, TMPro.TMP_Character character);
    // 0x0600016A  slot 65535  RVA 0x03728E0C
    public static TMPro.TMP_FontAsset SearchForCharacter(System.Collections.Generic.List<TMPro.TMP_FontAsset> fonts, uint unicode, TMPro.TMP_Character character);
    // 0x0600016B  slot 65535  RVA 0x03728BB0
    private static TMPro.TMP_FontAsset SearchForCharacterInternal(TMPro.TMP_FontAsset font, uint unicode, TMPro.TMP_Character character);
    // 0x0600016C  slot 65535  RVA 0x03728E10
    private static TMPro.TMP_FontAsset SearchForCharacterInternal(System.Collections.Generic.List<TMPro.TMP_FontAsset> fonts, uint unicode, TMPro.TMP_Character character);
  }
}

namespace TMPro
{
  // token 0x02000035
  public class TMP_FontAssetUtilities
  {
    // 0x04000131
    TMPro.TMP_FontAssetUtilities s_Instance;
    // 0x04000132
    System.Collections.Generic.HashSet<int> k_SearchedAssets;
    // 0x04000133
    bool k_IsFontEngineInitialized;
    // 0x0600016D  slot 65535  RVA 0x02BDD124
    private static void .cctor();
    // 0x0600016E  slot 65535  RVA 0x02BDD18C
    public static TMPro.TMP_FontAssetUtilities get_instance();
    // 0x0600016F  slot 65535  RVA 0x02BDD1F0
    public static TMPro.TMP_Character GetCharacterFromFontAsset(uint unicode, TMPro.TMP_FontAsset sourceFontAsset, bool includeFallbacks, TMPro.FontStyles fontStyle, TMPro.FontWeight fontWeight, bool isAlternativeTypeface);
    // 0x06000170  slot 65535  RVA 0x02BDD370
    private static TMPro.TMP_Character GetCharacterFromFontAsset_Internal(uint unicode, TMPro.TMP_FontAsset sourceFontAsset, bool includeFallbacks, TMPro.FontStyles fontStyle, TMPro.FontWeight fontWeight, bool isAlternativeTypeface);
    // 0x06000171  slot 65535  RVA 0x02BDD780
    public static TMPro.TMP_Character GetCharacterFromFontAssets(uint unicode, TMPro.TMP_FontAsset sourceFontAsset, System.Collections.Generic.List<TMPro.TMP_FontAsset> fontAssets, bool includeFallbacks, TMPro.FontStyles fontStyle, TMPro.FontWeight fontWeight, bool isAlternativeTypeface);
    // 0x06000172  slot 65535  RVA 0x02BDDA10
    public static TMPro.TMP_SpriteCharacter GetSpriteCharacterFromSpriteAsset(uint unicode, TMPro.TMP_SpriteAsset spriteAsset, bool includeFallbacks);
    // 0x06000173  slot 65535  RVA 0x02BDDD64
    private static TMPro.TMP_SpriteCharacter GetSpriteCharacterFromSpriteAsset_Internal(uint unicode, TMPro.TMP_SpriteAsset spriteAsset, bool includeFallbacks);
    // 0x06000174  slot 65535  RVA 0x02BDD184
    public void .ctor();
    // 0x17000049
    public T instance { get; set; }
  }
}

  // token 0x02000037
  private sealed class <>c
  {
    // 0x04000136
    <>c <>9;
    // 0x04000137
    System.Func<TMPro.TMP_GlyphPairAdjustmentRecord, uint> <>9__6_0;
    // 0x04000138
    System.Func<TMPro.TMP_GlyphPairAdjustmentRecord, uint> <>9__6_1;
    // 0x06000179  slot 65535  RVA 0x04E166A4
    private static void .cctor();
    // 0x0600017A  slot 65535  RVA 0x04E16704
    public void .ctor();
    // 0x0600017B  slot 65535  RVA 0x04E1670C
    internal uint <SortGlyphPairAdjustmentRecords>b__6_0(TMPro.TMP_GlyphPairAdjustmentRecord s);
    // 0x0600017C  slot 65535  RVA 0x04E16724
    internal uint <SortGlyphPairAdjustmentRecords>b__6_1(TMPro.TMP_GlyphPairAdjustmentRecord s);
  }

namespace TMPro
{
  // token 0x02000036
  public class TMP_FontFeatureTable
  {
    // 0x04000134
    System.Collections.Generic.List<TMPro.TMP_GlyphPairAdjustmentRecord> m_GlyphPairAdjustmentRecords;
    // 0x04000135
    System.Collections.Generic.Dictionary<uint, TMPro.TMP_GlyphPairAdjustmentRecord> m_GlyphPairAdjustmentRecordLookupDictionary;
    // 0x06000175  slot 65535  RVA 0x037285A8
    public System.Collections.Generic.List<TMPro.TMP_GlyphPairAdjustmentRecord> get_glyphPairAdjustmentRecords();
    // 0x06000176  slot 65535  RVA 0x037285B0
    public void set_glyphPairAdjustmentRecords(System.Collections.Generic.List<TMPro.TMP_GlyphPairAdjustmentRecord> value);
    // 0x06000177  slot 65535  RVA 0x037285B8
    public void .ctor();
    // 0x06000178  slot 65535  RVA 0x03728674
    public void SortGlyphPairAdjustmentRecords();
    // 0x1700004A
    public T glyphPairAdjustmentRecords { get; set; }
  }
}

namespace TMPro
{
  // token 0x02000038
  public sealed enum FontFeatureLookupFlags
  {
    // 0x04000139
    int value__;
    // 0x0400013A
    TMPro.FontFeatureLookupFlags None;
    // 0x0400013B
    TMPro.FontFeatureLookupFlags IgnoreLigatures;
    // 0x0400013C
    TMPro.FontFeatureLookupFlags IgnoreSpacingAdjustments;
  }
}

namespace TMPro
{
  // token 0x02000039
  public sealed struct TMP_GlyphValueRecord
  {
    // 0x0400013D
    float m_XPlacement;
    // 0x0400013E
    float m_YPlacement;
    // 0x0400013F
    float m_XAdvance;
    // 0x04000140
    float m_YAdvance;
    // 0x0600017D  slot 65535  RVA 0x03729230
    public float get_xPlacement();
    // 0x0600017E  slot 65535  RVA 0x03729238
    public void set_xPlacement(float value);
    // 0x0600017F  slot 65535  RVA 0x03729240
    public float get_yPlacement();
    // 0x06000180  slot 65535  RVA 0x03729248
    public void set_yPlacement(float value);
    // 0x06000181  slot 65535  RVA 0x03729250
    public float get_xAdvance();
    // 0x06000182  slot 65535  RVA 0x03729258
    public void set_xAdvance(float value);
    // 0x06000183  slot 65535  RVA 0x03729260
    public float get_yAdvance();
    // 0x06000184  slot 65535  RVA 0x03729268
    public void set_yAdvance(float value);
    // 0x06000185  slot 65535  RVA 0x03729270
    public void .ctor(float xPlacement, float yPlacement, float xAdvance, float yAdvance);
    // 0x06000186  slot 65535  RVA 0x0372927C
    internal void .ctor(TMPro.GlyphValueRecord_Legacy valueRecord);
    // 0x06000187  slot 65535  RVA 0x03729058
    internal void .ctor(UnityEngine.TextCore.LowLevel.GlyphValueRecord valueRecord);
    // 0x06000188  slot 65535  RVA 0x03729288
    public static TMPro.TMP_GlyphValueRecord op_Addition(TMPro.TMP_GlyphValueRecord a, TMPro.TMP_GlyphValueRecord b);
    // 0x1700004B
    public T xPlacement { get; set; }
    // 0x1700004C
    public T yPlacement { get; set; }
    // 0x1700004D
    public T xAdvance { get; set; }
    // 0x1700004E
    public T yAdvance { get; set; }
  }
}

namespace TMPro
{
  // token 0x0200003A
  public sealed struct TMP_GlyphAdjustmentRecord
  {
    // 0x04000141
    uint m_GlyphIndex;
    // 0x04000142
    TMPro.TMP_GlyphValueRecord m_GlyphValueRecord;
    // 0x06000189  slot 65535  RVA 0x03728FC8
    public uint get_glyphIndex();
    // 0x0600018A  slot 65535  RVA 0x03728FD0
    public void set_glyphIndex(uint value);
    // 0x0600018B  slot 65535  RVA 0x03728FD8
    public TMPro.TMP_GlyphValueRecord get_glyphValueRecord();
    // 0x0600018C  slot 65535  RVA 0x03728FE4
    public void set_glyphValueRecord(TMPro.TMP_GlyphValueRecord value);
    // 0x0600018D  slot 65535  RVA 0x03728FF0
    public void .ctor(uint glyphIndex, TMPro.TMP_GlyphValueRecord glyphValueRecord);
    // 0x0600018E  slot 65535  RVA 0x03729000
    internal void .ctor(UnityEngine.TextCore.LowLevel.GlyphAdjustmentRecord adjustmentRecord);
    // 0x1700004F
    public T glyphIndex { get; set; }
    // 0x17000050
    public T glyphValueRecord { get; set; }
  }
}

namespace TMPro
{
  // token 0x0200003B
  public class TMP_GlyphPairAdjustmentRecord
  {
    // 0x04000143
    TMPro.TMP_GlyphAdjustmentRecord m_FirstAdjustmentRecord;
    // 0x04000144
    TMPro.TMP_GlyphAdjustmentRecord m_SecondAdjustmentRecord;
    // 0x04000145
    TMPro.FontFeatureLookupFlags m_FeatureLookupFlags;
    // 0x0600018F  slot 65535  RVA 0x037290C4
    public TMPro.TMP_GlyphAdjustmentRecord get_firstAdjustmentRecord();
    // 0x06000190  slot 65535  RVA 0x037290D8
    public void set_firstAdjustmentRecord(TMPro.TMP_GlyphAdjustmentRecord value);
    // 0x06000191  slot 65535  RVA 0x037290EC
    public TMPro.TMP_GlyphAdjustmentRecord get_secondAdjustmentRecord();
    // 0x06000192  slot 65535  RVA 0x03729100
    public void set_secondAdjustmentRecord(TMPro.TMP_GlyphAdjustmentRecord value);
    // 0x06000193  slot 65535  RVA 0x03729114
    public TMPro.FontFeatureLookupFlags get_featureLookupFlags();
    // 0x06000194  slot 65535  RVA 0x0372911C
    public void set_featureLookupFlags(TMPro.FontFeatureLookupFlags value);
    // 0x06000195  slot 65535  RVA 0x03729124
    public void .ctor(TMPro.TMP_GlyphAdjustmentRecord firstAdjustmentRecord, TMPro.TMP_GlyphAdjustmentRecord secondAdjustmentRecord);
    // 0x06000196  slot 65535  RVA 0x03729178
    internal void .ctor(UnityEngine.TextCore.LowLevel.GlyphPairAdjustmentRecord glyphPairAdjustmentRecord);
    // 0x17000051
    public T firstAdjustmentRecord { get; set; }
    // 0x17000052
    public T secondAdjustmentRecord { get; set; }
    // 0x17000053
    public T featureLookupFlags { get; set; }
  }
}

namespace TMPro
{
  // token 0x0200003C
  public sealed struct GlyphPairKey
  {
    // 0x04000146
    uint firstGlyphIndex;
    // 0x04000147
    uint secondGlyphIndex;
    // 0x04000148
    uint key;
    // 0x06000197  slot 65535  RVA 0x02BCBD8C
    public void .ctor(uint firstGlyphIndex, uint secondGlyphIndex);
    // 0x06000198  slot 65535  RVA 0x02BCBD9C
    internal void .ctor(TMPro.TMP_GlyphPairAdjustmentRecord record);
  }
}

  // token 0x0200003E
  public sealed enum ContentType
  {
    // 0x040001A8
    int value__;
    // 0x040001A9
    ContentType Standard;
    // 0x040001AA
    ContentType Autocorrected;
    // 0x040001AB
    ContentType IntegerNumber;
    // 0x040001AC
    ContentType DecimalNumber;
    // 0x040001AD
    ContentType Alphanumeric;
    // 0x040001AE
    ContentType Name;
    // 0x040001AF
    ContentType EmailAddress;
    // 0x040001B0
    ContentType Password;
    // 0x040001B1
    ContentType Pin;
    // 0x040001B2
    ContentType Custom;
  }

  // token 0x0200003F
  public sealed enum InputType
  {
    // 0x040001B3
    int value__;
    // 0x040001B4
    InputType Standard;
    // 0x040001B5
    InputType AutoCorrect;
    // 0x040001B6
    InputType Password;
  }

  // token 0x02000040
  public sealed enum CharacterValidation
  {
    // 0x040001B7
    int value__;
    // 0x040001B8
    CharacterValidation None;
    // 0x040001B9
    CharacterValidation Digit;
    // 0x040001BA
    CharacterValidation Integer;
    // 0x040001BB
    CharacterValidation Decimal;
    // 0x040001BC
    CharacterValidation Alphanumeric;
    // 0x040001BD
    CharacterValidation Name;
    // 0x040001BE
    CharacterValidation Regex;
    // 0x040001BF
    CharacterValidation EmailAddress;
    // 0x040001C0
    CharacterValidation CustomValidator;
  }

  // token 0x02000041
  public sealed enum LineType
  {
    // 0x040001C1
    int value__;
    // 0x040001C2
    LineType SingleLine;
    // 0x040001C3
    LineType MultiLineSubmit;
    // 0x040001C4
    LineType MultiLineNewline;
  }

  // token 0x02000042
  public sealed class OnValidateInput : System.MulticastDelegate
  {
    // 0x0600027A  slot 65535  RVA 0x04E16C00
    public void .ctor(object object, System.IntPtr method);
    // 0x0600027B  slot 13  RVA 0x04E16C60
    public virtual char Invoke(string text, int charIndex, char addedChar);
    // 0x0600027C  slot 14  RVA 0x04E17020
    public virtual System.IAsyncResult BeginInvoke(string text, int charIndex, char addedChar, System.AsyncCallback callback, object object);
    // 0x0600027D  slot 15  RVA 0x04E170E4
    public virtual char EndInvoke(System.IAsyncResult result);
  }

  // token 0x02000043
  public class SubmitEvent : UnityEngine.Events.UnityEvent<string>
  {
    // 0x0600027E  slot 65535  RVA 0x04E1715C
    public void .ctor();
  }

  // token 0x02000044
  public class OnChangeEvent : UnityEngine.Events.UnityEvent<string>
  {
    // 0x0600027F  slot 65535  RVA 0x04E16BB4
    public void .ctor();
  }

  // token 0x02000045
  public class SelectionEvent : UnityEngine.Events.UnityEvent<string>
  {
    // 0x06000280  slot 65535  RVA 0x04E17110
    public void .ctor();
  }

  // token 0x02000046
  public class TextSelectionEvent : UnityEngine.Events.UnityEvent<string, int, int>
  {
    // 0x06000281  slot 65535  RVA 0x04E171A8
    public void .ctor();
  }

  // token 0x02000047
  public class TouchScreenKeyboardEvent : UnityEngine.Events.UnityEvent<Status>
  {
    // 0x06000282  slot 65535  RVA 0x04E171F4
    public void .ctor();
  }

  // token 0x02000048
  protected sealed enum EditState
  {
    // 0x040001C5
    int value__;
    // 0x040001C6
    EditState Continue;
    // 0x040001C7
    EditState Finish;
  }

  // token 0x02000049
  private sealed class <CaretBlink>d__276
  {
    // 0x040001C8
    int <>1__state;
    // 0x040001C9
    object <>2__current;
    // 0x040001CA
    TMPro.TMP_InputField <>4__this;
    // 0x06000283  slot 65535  RVA 0x04E1673C
    public void .ctor(int <>1__state);
    // 0x06000284  slot 5  RVA 0x04E16768
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000285  slot 6  RVA 0x04E1676C
    private virtual sealed bool MoveNext();
    // 0x06000286  slot 4  RVA 0x04E16884
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x06000287  slot 8  RVA 0x04E1688C
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000288  slot 7  RVA 0x04E168CC
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x17000095
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x17000096
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x0200004A
  private sealed class <MouseDragOutsideRect>d__294
  {
    // 0x040001CB
    int <>1__state;
    // 0x040001CC
    object <>2__current;
    // 0x040001CD
    TMPro.TMP_InputField <>4__this;
    // 0x040001CE
    UnityEngine.EventSystems.PointerEventData eventData;
    // 0x06000289  slot 65535  RVA 0x04E168D4
    public void .ctor(int <>1__state);
    // 0x0600028A  slot 5  RVA 0x04E16900
    private virtual sealed void System.IDisposable.Dispose();
    // 0x0600028B  slot 6  RVA 0x04E16904
    private virtual sealed bool MoveNext();
    // 0x0600028C  slot 4  RVA 0x04E16B64
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x0600028D  slot 8  RVA 0x04E16B6C
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x0600028E  slot 7  RVA 0x04E16BAC
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x17000097
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x17000098
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace TMPro
{
  // token 0x0200003D
  public class TMP_InputField : UnityEngine.UI.Selectable
  {
    // 0x04000149
    UnityEngine.TouchScreenKeyboard m_SoftKeyboard;
    // 0x0400014A
    char[] kSeparators;
    // 0x0400014B
    UnityEngine.RectTransform m_RectTransform;
    // 0x0400014C
    UnityEngine.RectTransform m_TextViewport;
    // 0x0400014D
    UnityEngine.UI.RectMask2D m_TextComponentRectMask;
    // 0x0400014E
    UnityEngine.UI.RectMask2D m_TextViewportRectMask;
    // 0x0400014F
    UnityEngine.Rect m_CachedViewportRect;
    // 0x04000150
    TMPro.TMP_Text m_TextComponent;
    // 0x04000151
    UnityEngine.RectTransform m_TextComponentRectTransform;
    // 0x04000152
    UnityEngine.UI.Graphic m_Placeholder;
    // 0x04000153
    UnityEngine.UI.Scrollbar m_VerticalScrollbar;
    // 0x04000154
    TMPro.TMP_ScrollbarEventHandler m_VerticalScrollbarEventHandler;
    // 0x04000155
    bool m_IsDrivenByLayoutComponents;
    // 0x04000156
    UnityEngine.UI.LayoutGroup m_LayoutGroup;
    // 0x04000157
    UnityEngine.EventSystems.IScrollHandler m_IScrollHandlerParent;
    // 0x04000158
    float m_ScrollPosition;
    // 0x04000159
    float m_ScrollSensitivity;
    // 0x0400015A
    ContentType m_ContentType;
    // 0x0400015B
    InputType m_InputType;
    // 0x0400015C
    char m_AsteriskChar;
    // 0x0400015D
    UnityEngine.TouchScreenKeyboardType m_KeyboardType;
    // 0x0400015E
    LineType m_LineType;
    // 0x0400015F
    bool m_HideMobileInput;
    // 0x04000160
    bool m_HideSoftKeyboard;
    // 0x04000161
    CharacterValidation m_CharacterValidation;
    // 0x04000162
    string m_RegexValue;
    // 0x04000163
    float m_GlobalPointSize;
    // 0x04000164
    int m_CharacterLimit;
    // 0x04000165
    SubmitEvent m_OnEndEdit;
    // 0x04000166
    SubmitEvent m_OnSubmit;
    // 0x04000167
    SelectionEvent m_OnSelect;
    // 0x04000168
    SelectionEvent m_OnDeselect;
    // 0x04000169
    TextSelectionEvent m_OnTextSelection;
    // 0x0400016A
    TextSelectionEvent m_OnEndTextSelection;
    // 0x0400016B
    OnChangeEvent m_OnValueChanged;
    // 0x0400016C
    TouchScreenKeyboardEvent m_OnTouchScreenKeyboardStatusChanged;
    // 0x0400016D
    OnValidateInput m_OnValidateInput;
    // 0x0400016E
    UnityEngine.Color m_CaretColor;
    // 0x0400016F
    bool m_CustomCaretColor;
    // 0x04000170
    UnityEngine.Color m_SelectionColor;
    // 0x04000171
    string m_Text;
    // 0x04000172
    float m_CaretBlinkRate;
    // 0x04000173
    int m_CaretWidth;
    // 0x04000174
    bool m_ReadOnly;
    // 0x04000175
    bool m_RichText;
    // 0x04000176
    int m_StringPosition;
    // 0x04000177
    int m_StringSelectPosition;
    // 0x04000178
    int m_CaretPosition;
    // 0x04000179
    int m_CaretSelectPosition;
    // 0x0400017A
    UnityEngine.RectTransform caretRectTrans;
    // 0x0400017B
    UnityEngine.UIVertex[] m_CursorVerts;
    // 0x0400017C
    UnityEngine.CanvasRenderer m_CachedInputRenderer;
    // 0x0400017D
    UnityEngine.Vector2 m_LastPosition;
    // 0x0400017E
    UnityEngine.Mesh m_Mesh;
    // 0x0400017F
    bool m_AllowInput;
    // 0x04000180
    bool m_ShouldActivateNextUpdate;
    // 0x04000181
    bool m_UpdateDrag;
    // 0x04000182
    bool m_DragPositionOutOfBounds;
    // 0x04000183
    float kHScrollSpeed;
    // 0x04000184
    float kVScrollSpeed;
    // 0x04000185
    bool m_CaretVisible;
    // 0x04000186
    UnityEngine.Coroutine m_BlinkCoroutine;
    // 0x04000187
    float m_BlinkStartTime;
    // 0x04000188
    UnityEngine.Coroutine m_DragCoroutine;
    // 0x04000189
    string m_OriginalText;
    // 0x0400018A
    bool m_WasCanceled;
    // 0x0400018B
    bool m_HasDoneFocusTransition;
    // 0x0400018C
    UnityEngine.WaitForSecondsRealtime m_WaitForSecondsRealtime;
    // 0x0400018D
    bool m_PreventCallback;
    // 0x0400018E
    bool m_TouchKeyboardAllowsInPlaceEditing;
    // 0x0400018F
    bool m_IsTextComponentUpdateRequired;
    // 0x04000190
    bool m_isLastKeyBackspace;
    // 0x04000191
    float m_PointerDownClickStartTime;
    // 0x04000192
    float m_KeyDownStartTime;
    // 0x04000193
    float m_DoubleClickDelay;
    // 0x04000194
    string kEmailSpecialCharacters;
    // 0x04000195
    bool m_IsCompositionActive;
    // 0x04000196
    bool m_ShouldUpdateIMEWindowPosition;
    // 0x04000197
    int m_PreviousIMEInsertionLine;
    // 0x04000198
    TMPro.TMP_FontAsset m_GlobalFontAsset;
    // 0x04000199
    bool m_OnFocusSelectAll;
    // 0x0400019A
    bool m_isSelectAll;
    // 0x0400019B
    bool m_ResetOnDeActivation;
    // 0x0400019C
    bool m_SelectionStillActive;
    // 0x0400019D
    bool m_ReleaseSelection;
    // 0x0400019E
    UnityEngine.GameObject m_PreviouslySelectedObject;
    // 0x0400019F
    bool m_RestoreOriginalTextOnEscape;
    // 0x040001A0
    bool m_isRichTextEditingAllowed;
    // 0x040001A1
    int m_LineLimit;
    // 0x040001A2
    TMPro.TMP_InputValidator m_InputValidator;
    // 0x040001A3
    bool m_isSelected;
    // 0x040001A4
    bool m_IsStringPositionDirty;
    // 0x040001A5
    bool m_IsCaretPositionDirty;
    // 0x040001A6
    bool m_forceRectTransformAdjustment;
    // 0x040001A7
    UnityEngine.Event m_ProcessingEvent;
    // 0x06000199  slot 65535  RVA 0x0372929C
    private UnityEngine.EventSystems.BaseInput get_inputSystem();
    // 0x0600019A  slot 65535  RVA 0x037293E4
    private string get_compositionString();
    // 0x0600019B  slot 65535  RVA 0x03729484
    private int get_compositionLength();
    // 0x0600019C  slot 65535  RVA 0x037294B4
    protected void .ctor();
    // 0x0600019D  slot 65535  RVA 0x03729834
    protected UnityEngine.Mesh get_mesh();
    // 0x0600019E  slot 65535  RVA 0x037298E0
    public bool get_shouldHideMobileInput();
    // 0x0600019F  slot 65535  RVA 0x03729934
    public void set_shouldHideMobileInput(bool value);
    // 0x060001A0  slot 65535  RVA 0x037299D0
    public bool get_shouldHideSoftKeyboard();
    // 0x060001A1  slot 65535  RVA 0x03729A70
    public void set_shouldHideSoftKeyboard(bool value);
    // 0x060001A2  slot 65535  RVA 0x03729B90
    private bool isKeyboardUsingEvents();
    // 0x060001A3  slot 65535  RVA 0x03729BE8
    public string get_text();
    // 0x060001A4  slot 65535  RVA 0x03729BF0
    public void set_text(string value);
    // 0x060001A5  slot 65535  RVA 0x03729D30
    public void SetTextWithoutNotify(string input);
    // 0x060001A6  slot 65535  RVA 0x03729BF8
    private void SetText(string value, bool sendCallback);
    // 0x060001A7  slot 65535  RVA 0x0372A2F0
    public bool get_isFocused();
    // 0x060001A8  slot 65535  RVA 0x0372A2F8
    public float get_caretBlinkRate();
    // 0x060001A9  slot 65535  RVA 0x0372A300
    public void set_caretBlinkRate(float value);
    // 0x060001AA  slot 65535  RVA 0x0372A3E0
    public int get_caretWidth();
    // 0x060001AB  slot 65535  RVA 0x0372A3E8
    public void set_caretWidth(int value);
    // 0x060001AC  slot 65535  RVA 0x0372A4C4
    public UnityEngine.RectTransform get_textViewport();
    // 0x060001AD  slot 65535  RVA 0x0372A4CC
    public void set_textViewport(UnityEngine.RectTransform value);
    // 0x060001AE  slot 65535  RVA 0x0372A528
    public TMPro.TMP_Text get_textComponent();
    // 0x060001AF  slot 65535  RVA 0x0372A530
    public void set_textComponent(TMPro.TMP_Text value);
    // 0x060001B0  slot 65535  RVA 0x0372A5A8
    public UnityEngine.UI.Graphic get_placeholder();
    // 0x060001B1  slot 65535  RVA 0x0372A5B0
    public void set_placeholder(UnityEngine.UI.Graphic value);
    // 0x060001B2  slot 65535  RVA 0x0372A60C
    public UnityEngine.UI.Scrollbar get_verticalScrollbar();
    // 0x060001B3  slot 65535  RVA 0x0372A614
    public void set_verticalScrollbar(UnityEngine.UI.Scrollbar value);
    // 0x060001B4  slot 65535  RVA 0x0372A7F8
    public float get_scrollSensitivity();
    // 0x060001B5  slot 65535  RVA 0x0372A800
    public void set_scrollSensitivity(float value);
    // 0x060001B6  slot 65535  RVA 0x0372A878
    public UnityEngine.Color get_caretColor();
    // 0x060001B7  slot 65535  RVA 0x0372A8C0
    public void set_caretColor(UnityEngine.Color value);
    // 0x060001B8  slot 65535  RVA 0x0372A8FC
    public bool get_customCaretColor();
    // 0x060001B9  slot 65535  RVA 0x0372A904
    public void set_customCaretColor(bool value);
    // 0x060001BA  slot 65535  RVA 0x0372A928
    public UnityEngine.Color get_selectionColor();
    // 0x060001BB  slot 65535  RVA 0x0372A93C
    public void set_selectionColor(UnityEngine.Color value);
    // 0x060001BC  slot 65535  RVA 0x0372A978
    public SubmitEvent get_onEndEdit();
    // 0x060001BD  slot 65535  RVA 0x0372A980
    public void set_onEndEdit(SubmitEvent value);
    // 0x060001BE  slot 65535  RVA 0x0372A9DC
    public SubmitEvent get_onSubmit();
    // 0x060001BF  slot 65535  RVA 0x0372A9E4
    public void set_onSubmit(SubmitEvent value);
    // 0x060001C0  slot 65535  RVA 0x0372AA40
    public SelectionEvent get_onSelect();
    // 0x060001C1  slot 65535  RVA 0x0372AA48
    public void set_onSelect(SelectionEvent value);
    // 0x060001C2  slot 65535  RVA 0x0372AAA4
    public SelectionEvent get_onDeselect();
    // 0x060001C3  slot 65535  RVA 0x0372AAAC
    public void set_onDeselect(SelectionEvent value);
    // 0x060001C4  slot 65535  RVA 0x0372AB08
    public TextSelectionEvent get_onTextSelection();
    // 0x060001C5  slot 65535  RVA 0x0372AB10
    public void set_onTextSelection(TextSelectionEvent value);
    // 0x060001C6  slot 65535  RVA 0x0372AB6C
    public TextSelectionEvent get_onEndTextSelection();
    // 0x060001C7  slot 65535  RVA 0x0372AB74
    public void set_onEndTextSelection(TextSelectionEvent value);
    // 0x060001C8  slot 65535  RVA 0x0372ABD0
    public OnChangeEvent get_onValueChanged();
    // 0x060001C9  slot 65535  RVA 0x0372ABD8
    public void set_onValueChanged(OnChangeEvent value);
    // 0x060001CA  slot 65535  RVA 0x0372AC34
    public TouchScreenKeyboardEvent get_onTouchScreenKeyboardStatusChanged();
    // 0x060001CB  slot 65535  RVA 0x0372AC3C
    public void set_onTouchScreenKeyboardStatusChanged(TouchScreenKeyboardEvent value);
    // 0x060001CC  slot 65535  RVA 0x0372AC98
    public OnValidateInput get_onValidateInput();
    // 0x060001CD  slot 65535  RVA 0x0372ACA0
    public void set_onValidateInput(OnValidateInput value);
    // 0x060001CE  slot 65535  RVA 0x0372ACFC
    public int get_characterLimit();
    // 0x060001CF  slot 65535  RVA 0x0372AD04
    public void set_characterLimit(int value);
    // 0x060001D0  slot 65535  RVA 0x0372ADD0
    public float get_pointSize();
    // 0x060001D1  slot 65535  RVA 0x0372ADD8
    public void set_pointSize(float value);
    // 0x060001D2  slot 65535  RVA 0x0372AF8C
    public TMPro.TMP_FontAsset get_fontAsset();
    // 0x060001D3  slot 65535  RVA 0x0372AF94
    public void set_fontAsset(TMPro.TMP_FontAsset value);
    // 0x060001D4  slot 65535  RVA 0x0372B10C
    public bool get_onFocusSelectAll();
    // 0x060001D5  slot 65535  RVA 0x0372B114
    public void set_onFocusSelectAll(bool value);
    // 0x060001D6  slot 65535  RVA 0x0372B120
    public bool get_resetOnDeActivation();
    // 0x060001D7  slot 65535  RVA 0x0372B128
    public void set_resetOnDeActivation(bool value);
    // 0x060001D8  slot 65535  RVA 0x0372B134
    public bool get_restoreOriginalTextOnEscape();
    // 0x060001D9  slot 65535  RVA 0x0372B13C
    public void set_restoreOriginalTextOnEscape(bool value);
    // 0x060001DA  slot 65535  RVA 0x0372B148
    public bool get_isRichTextEditingAllowed();
    // 0x060001DB  slot 65535  RVA 0x0372B150
    public void set_isRichTextEditingAllowed(bool value);
    // 0x060001DC  slot 65535  RVA 0x0372B15C
    public ContentType get_contentType();
    // 0x060001DD  slot 65535  RVA 0x0372B164
    public void set_contentType(ContentType value);
    // 0x060001DE  slot 65535  RVA 0x0372B294
    public LineType get_lineType();
    // 0x060001DF  slot 65535  RVA 0x0372B29C
    public void set_lineType(LineType value);
    // 0x060001E0  slot 65535  RVA 0x0372B3D8
    public int get_lineLimit();
    // 0x060001E1  slot 65535  RVA 0x0372B3E0
    public void set_lineLimit(int value);
    // 0x060001E2  slot 65535  RVA 0x0372B45C
    public InputType get_inputType();
    // 0x060001E3  slot 65535  RVA 0x0372B464
    public void set_inputType(InputType value);
    // 0x060001E4  slot 65535  RVA 0x0372B504
    public UnityEngine.TouchScreenKeyboardType get_keyboardType();
    // 0x060001E5  slot 65535  RVA 0x0372B50C
    public void set_keyboardType(UnityEngine.TouchScreenKeyboardType value);
    // 0x060001E6  slot 65535  RVA 0x0372B594
    public CharacterValidation get_characterValidation();
    // 0x060001E7  slot 65535  RVA 0x0372B59C
    public void set_characterValidation(CharacterValidation value);
    // 0x060001E8  slot 65535  RVA 0x0372B624
    public TMPro.TMP_InputValidator get_inputValidator();
    // 0x060001E9  slot 65535  RVA 0x0372B62C
    public void set_inputValidator(TMPro.TMP_InputValidator value);
    // 0x060001EA  slot 65535  RVA 0x0372B6CC
    public bool get_readOnly();
    // 0x060001EB  slot 65535  RVA 0x0372B6D4
    public void set_readOnly(bool value);
    // 0x060001EC  slot 65535  RVA 0x0372B6E0
    public bool get_richText();
    // 0x060001ED  slot 65535  RVA 0x0372B6E8
    public void set_richText(bool value);
    // 0x060001EE  slot 65535  RVA 0x0372B788
    public bool get_multiLine();
    // 0x060001EF  slot 65535  RVA 0x0372B79C
    public char get_asteriskChar();
    // 0x060001F0  slot 65535  RVA 0x0372B7A4
    public void set_asteriskChar(char value);
    // 0x060001F1  slot 65535  RVA 0x0372B81C
    public bool get_wasCanceled();
    // 0x060001F2  slot 65535  RVA 0x0372B824
    protected void ClampStringPos(int pos);
    // 0x060001F3  slot 65535  RVA 0x0372B85C
    protected void ClampCaretPos(int pos);
    // 0x060001F4  slot 65535  RVA 0x0372B8A4
    protected int get_caretPositionInternal();
    // 0x060001F5  slot 65535  RVA 0x0372B8C8
    protected void set_caretPositionInternal(int value);
    // 0x060001F6  slot 65535  RVA 0x0372B8D8
    protected int get_stringPositionInternal();
    // 0x060001F7  slot 65535  RVA 0x0372B8FC
    protected void set_stringPositionInternal(int value);
    // 0x060001F8  slot 65535  RVA 0x0372B934
    protected int get_caretSelectPositionInternal();
    // 0x060001F9  slot 65535  RVA 0x0372B958
    protected void set_caretSelectPositionInternal(int value);
    // 0x060001FA  slot 65535  RVA 0x0372B968
    protected int get_stringSelectPositionInternal();
    // 0x060001FB  slot 65535  RVA 0x0372B98C
    protected void set_stringSelectPositionInternal(int value);
    // 0x060001FC  slot 65535  RVA 0x0372B9C4
    private bool get_hasSelection();
    // 0x060001FD  slot 65535  RVA 0x0372BA0C
    public int get_caretPosition();
    // 0x060001FE  slot 65535  RVA 0x0372BA30
    public void set_caretPosition(int value);
    // 0x060001FF  slot 65535  RVA 0x0372BAE8
    public int get_selectionAnchorPosition();
    // 0x06000200  slot 65535  RVA 0x0372BA68
    public void set_selectionAnchorPosition(int value);
    // 0x06000201  slot 65535  RVA 0x0372BB0C
    public int get_selectionFocusPosition();
    // 0x06000202  slot 65535  RVA 0x0372BAA8
    public void set_selectionFocusPosition(int value);
    // 0x06000203  slot 65535  RVA 0x0372BB30
    public int get_stringPosition();
    // 0x06000204  slot 65535  RVA 0x0372BB54
    public void set_stringPosition(int value);
    // 0x06000205  slot 65535  RVA 0x0372BC44
    public int get_selectionStringAnchorPosition();
    // 0x06000206  slot 65535  RVA 0x0372BB8C
    public void set_selectionStringAnchorPosition(int value);
    // 0x06000207  slot 65535  RVA 0x0372BC68
    public int get_selectionStringFocusPosition();
    // 0x06000208  slot 65535  RVA 0x0372BBE8
    public void set_selectionStringFocusPosition(int value);
    // 0x06000209  slot 5  RVA 0x0372BC8C
    protected virtual void OnEnable();
    // 0x0600020A  slot 7  RVA 0x0372C940
    protected virtual void OnDisable();
    // 0x0600020B  slot 65535  RVA 0x0372CEB8
    private void ON_TEXT_CHANGED(UnityEngine.Object obj);
    // 0x0600020C  slot 65535  RVA 0x0372D154
    private System.Collections.IEnumerator CaretBlink();
    // 0x0600020D  slot 65535  RVA 0x0372D1C0
    private void SetCaretVisible();
    // 0x0600020E  slot 65535  RVA 0x0372A380
    private void SetCaretActive();
    // 0x0600020F  slot 65535  RVA 0x0372D200
    protected void OnFocus();
    // 0x06000210  slot 65535  RVA 0x0372D210
    protected void SelectAll();
    // 0x06000211  slot 65535  RVA 0x0372D264
    public void MoveTextEnd(bool shift);
    // 0x06000212  slot 65535  RVA 0x0372D440
    public void MoveTextStart(bool shift);
    // 0x06000213  slot 65535  RVA 0x0372D580
    public void MoveToEndOfLine(bool shift, bool ctrl);
    // 0x06000214  slot 65535  RVA 0x0372D714
    public void MoveToStartOfLine(bool shift, bool ctrl);
    // 0x06000215  slot 65535  RVA 0x0372D8B8
    private static string get_clipboard();
    // 0x06000216  slot 65535  RVA 0x0372D914
    private static void set_clipboard(string value);
    // 0x06000217  slot 65535  RVA 0x0372D978
    private bool InPlaceEditing();
    // 0x06000218  slot 65535  RVA 0x0372DA48
    private void UpdateStringPositionFromKeyboard();
    // 0x06000219  slot 60  RVA 0x0372DB9C
    protected virtual void LateUpdate();
    // 0x0600021A  slot 65535  RVA 0x0372EFA8
    private bool MayDrag(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x0600021B  slot 61  RVA 0x0372F0C0
    public virtual void OnBeginDrag(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x0600021C  slot 62  RVA 0x0372F0EC
    public virtual void OnDrag(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x0600021D  slot 65535  RVA 0x0372F39C
    private System.Collections.IEnumerator MouseDragOutsideRect(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x0600021E  slot 63  RVA 0x0372F414
    public virtual void OnEndDrag(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x0600021F  slot 32  RVA 0x0372F43C
    public virtual void OnPointerDown(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x06000220  slot 65535  RVA 0x0372FB88
    protected EditState KeyPressed(UnityEngine.Event evt);
    // 0x06000221  slot 64  RVA 0x037310BC
    protected virtual bool IsValidChar(char c);
    // 0x06000222  slot 65535  RVA 0x037310DC
    public void ProcessEvent(UnityEngine.Event e);
    // 0x06000223  slot 65  RVA 0x037310E0
    public virtual void OnUpdateSelected(UnityEngine.EventSystems.BaseEventData eventData);
    // 0x06000224  slot 66  RVA 0x037312D0
    public virtual void OnScroll(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x06000225  slot 65535  RVA 0x037314A8
    private float GetScrollPositionRelativeToViewport();
    // 0x06000226  slot 65535  RVA 0x037305B4
    private string GetSelectedString();
    // 0x06000227  slot 65535  RVA 0x037317A8
    private int FindNextWordBegin();
    // 0x06000228  slot 65535  RVA 0x03730C78
    private void MoveRight(bool shift, bool ctrl);
    // 0x06000229  slot 65535  RVA 0x03731888
    private int FindPrevWordBegin();
    // 0x0600022A  slot 65535  RVA 0x037308A4
    private void MoveLeft(bool shift, bool ctrl);
    // 0x0600022B  slot 65535  RVA 0x0373194C
    private int LineUpCharacterPosition(int originalPos, bool goToFirstChar);
    // 0x0600022C  slot 65535  RVA 0x03731AA0
    private int LineDownCharacterPosition(int originalPos, bool goToLastChar);
    // 0x0600022D  slot 65535  RVA 0x03731BF0
    private int PageUpCharacterPosition(int originalPos, bool goToFirstChar);
    // 0x0600022E  slot 65535  RVA 0x03731E08
    private int PageDownCharacterPosition(int originalPos, bool goToLastChar);
    // 0x0600022F  slot 65535  RVA 0x03731098
    private void MoveDown(bool shift);
    // 0x06000230  slot 65535  RVA 0x03732020
    private void MoveDown(bool shift, bool goToLastChar);
    // 0x06000231  slot 65535  RVA 0x0373108C
    private void MoveUp(bool shift);
    // 0x06000232  slot 65535  RVA 0x037321F8
    private void MoveUp(bool shift, bool goToFirstChar);
    // 0x06000233  slot 65535  RVA 0x037310A4
    private void MovePageUp(bool shift);
    // 0x06000234  slot 65535  RVA 0x037323BC
    private void MovePageUp(bool shift, bool goToFirstChar);
    // 0x06000235  slot 65535  RVA 0x037310B0
    private void MovePageDown(bool shift);
    // 0x06000236  slot 65535  RVA 0x037326B8
    private void MovePageDown(bool shift, bool goToLastChar);
    // 0x06000237  slot 65535  RVA 0x03730684
    private void Delete();
    // 0x06000238  slot 65535  RVA 0x0373037C
    private void DeleteKey();
    // 0x06000239  slot 65535  RVA 0x0372FFE0
    private void Backspace();
    // 0x0600023A  slot 67  RVA 0x037329C8
    protected virtual void Append(string input);
    // 0x0600023B  slot 68  RVA 0x03732A7C
    protected virtual void Append(char input);
    // 0x0600023C  slot 65535  RVA 0x03732CEC
    private void Insert(char c);
    // 0x0600023D  slot 65535  RVA 0x03730858
    private void UpdateTouchKeyboardFromEditChanges();
    // 0x0600023E  slot 65535  RVA 0x0372EF84
    private void SendOnValueChangedAndUpdateLabel();
    // 0x0600023F  slot 65535  RVA 0x0372A290
    private void SendOnValueChanged();
    // 0x06000240  slot 65535  RVA 0x03732DF8
    protected void SendOnEndEdit();
    // 0x06000241  slot 65535  RVA 0x03731270
    protected void SendOnSubmit();
    // 0x06000242  slot 65535  RVA 0x03732E58
    protected void SendOnFocus();
    // 0x06000243  slot 65535  RVA 0x03732EB8
    protected void SendOnFocusLost();
    // 0x06000244  slot 65535  RVA 0x03732F18
    protected void SendOnTextSelection();
    // 0x06000245  slot 65535  RVA 0x03732FC4
    protected void SendOnEndTextSelection();
    // 0x06000246  slot 65535  RVA 0x0372E6B0
    protected void SendTouchScreenKeyboardStatusChanged();
    // 0x06000247  slot 65535  RVA 0x03729D38
    protected void UpdateLabel();
    // 0x06000248  slot 65535  RVA 0x0372D05C
    private void UpdateScrollbar();
    // 0x06000249  slot 65535  RVA 0x03733064
    private void OnScrollbarValueChange(float value);
    // 0x0600024A  slot 65535  RVA 0x0372C93C
    private void UpdateMaskRegions();
    // 0x0600024B  slot 65535  RVA 0x037315CC
    private void AdjustTextPositionRelativeToViewport(float relativePosition);
    // 0x0600024C  slot 65535  RVA 0x0372CFE0
    private int GetCaretPositionFromStringIndex(int stringIndex);
    // 0x0600024D  slot 65535  RVA 0x037330AC
    private int GetMinCaretPositionFromStringIndex(int stringIndex);
    // 0x0600024E  slot 65535  RVA 0x0373312C
    private int GetMaxCaretPositionFromStringIndex(int stringIndex);
    // 0x0600024F  slot 65535  RVA 0x0372D3D4
    private int GetStringIndexFromCaretPosition(int caretPosition);
    // 0x06000250  slot 65535  RVA 0x037331A8
    public void ForceLabelUpdate();
    // 0x06000251  slot 65535  RVA 0x0372A460
    private void MarkGeometryAsDirty();
    // 0x06000252  slot 69  RVA 0x037331AC
    public virtual void Rebuild(UnityEngine.UI.CanvasUpdate update);
    // 0x06000253  slot 70  RVA 0x0373327C
    public virtual void LayoutComplete();
    // 0x06000254  slot 71  RVA 0x03733280
    public virtual void GraphicUpdateComplete();
    // 0x06000255  slot 65535  RVA 0x037331BC
    private void UpdateGeometry();
    // 0x06000256  slot 65535  RVA 0x0372C430
    private void AssignPositioningIfNeeded();
    // 0x06000257  slot 65535  RVA 0x03733284
    private void OnFillVBO(UnityEngine.Mesh vbo);
    // 0x06000258  slot 65535  RVA 0x03733588
    private void GenerateCaret(UnityEngine.UI.VertexHelper vbo, UnityEngine.Vector2 roundingOffset);
    // 0x06000259  slot 65535  RVA 0x03734230
    private void CreateCursorVerts();
    // 0x0600025A  slot 65535  RVA 0x03733B84
    private void GenerateHightlight(UnityEngine.UI.VertexHelper vbo, UnityEngine.Vector2 roundingOffset);
    // 0x0600025B  slot 65535  RVA 0x0373436C
    private void AdjustRectTransformRelativeToViewport(UnityEngine.Vector2 startPosition, float height, bool isCharVisible);
    // 0x0600025C  slot 65535  RVA 0x0372E728
    protected char Validate(string text, int pos, char ch);
    // 0x0600025D  slot 65535  RVA 0x037348B8
    public void ActivateInputField();
    // 0x0600025E  slot 65535  RVA 0x0372E22C
    private void ActivateInputFieldInternal();
    // 0x0600025F  slot 36  RVA 0x037349E8
    public virtual void OnSelect(UnityEngine.EventSystems.BaseEventData eventData);
    // 0x06000260  slot 72  RVA 0x03734A18
    public virtual void OnPointerClick(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x06000261  slot 65535  RVA 0x03734A38
    public void OnControlClick();
    // 0x06000262  slot 65535  RVA 0x0372E678
    public void ReleaseSelection();
    // 0x06000263  slot 65535  RVA 0x0372CCCC
    public void DeactivateInputField(bool clearSelection);
    // 0x06000264  slot 37  RVA 0x03734A3C
    public virtual void OnDeselect(UnityEngine.EventSystems.BaseEventData eventData);
    // 0x06000265  slot 73  RVA 0x03734A78
    public virtual void OnSubmit(UnityEngine.EventSystems.BaseEventData eventData);
    // 0x06000266  slot 65535  RVA 0x0372B1DC
    private void EnforceContentType();
    // 0x06000267  slot 65535  RVA 0x03729788
    private void SetTextComponentWrapMode();
    // 0x06000268  slot 65535  RVA 0x0372B6F4
    private void SetTextComponentRichTextMode();
    // 0x06000269  slot 65535  RVA 0x0372B368
    private void SetToCustomIfContentTypeIsNot(ContentType[] allowedContentTypes);
    // 0x0600026A  slot 65535  RVA 0x0372B4EC
    private void SetToCustom();
    // 0x0600026B  slot 65535  RVA 0x0372B6B4
    private void SetToCustom(CharacterValidation characterValidation);
    // 0x0600026C  slot 26  RVA 0x03734ADC
    protected virtual void DoStateTransition(SelectionState state, bool instant);
    // 0x0600026D  slot 74  RVA 0x03734B08
    public virtual void CalculateLayoutInputHorizontal();
    // 0x0600026E  slot 75  RVA 0x03734B0C
    public virtual void CalculateLayoutInputVertical();
    // 0x0600026F  slot 76  RVA 0x03734B10
    public virtual float get_minWidth();
    // 0x06000270  slot 77  RVA 0x03734B18
    public virtual float get_preferredWidth();
    // 0x06000271  slot 78  RVA 0x03734C6C
    public virtual float get_flexibleWidth();
    // 0x06000272  slot 79  RVA 0x03734C74
    public virtual float get_minHeight();
    // 0x06000273  slot 80  RVA 0x03734C7C
    public virtual float get_preferredHeight();
    // 0x06000274  slot 81  RVA 0x03734DD0
    public virtual float get_flexibleHeight();
    // 0x06000275  slot 82  RVA 0x03734DD8
    public virtual int get_layoutPriority();
    // 0x06000276  slot 65535  RVA 0x0372AE98
    public void SetGlobalPointSize(float pointSize);
    // 0x06000277  slot 65535  RVA 0x0372B018
    public void SetGlobalFontAsset(TMPro.TMP_FontAsset fontAsset);
    // 0x06000278  slot 65535  RVA 0x03734DE0
    private static void .cctor();
    // 0x06000279  slot 46  RVA 0x03734E70
    private virtual sealed UnityEngine.Transform UnityEngine.UI.ICanvasElement.get_transform();
    // 0x17000054
    public T inputSystem { get; set; }
    // 0x17000055
    public T compositionString { get; set; }
    // 0x17000056
    public T compositionLength { get; set; }
    // 0x17000057
    public T mesh { get; set; }
    // 0x17000058
    public T shouldHideMobileInput { get; set; }
    // 0x17000059
    public T shouldHideSoftKeyboard { get; set; }
    // 0x1700005A
    public T text { get; set; }
    // 0x1700005B
    public FieldType isFocused { get; set; }
    // 0x1700005C
    public ReturnType caretBlinkRate { get; set; }
    // 0x1700005D
    public FieldType caretWidth { get; set; }
    // 0x1700005E
    public FieldType textViewport { get; set; }
    // 0x1700005F
    public ReturnType textComponent { get; set; }
    // 0x17000060
    public ReturnType placeholder { get; set; }
    // 0x17000061
    public ReturnType verticalScrollbar { get; set; }
    // 0x17000062
    public T scrollSensitivity { get; set; }
    // 0x17000063
    public FieldType caretColor { get; set; }
    // 0x17000064
    public FieldType customCaretColor { get; set; }
    // 0x17000065
    public U selectionColor { get; set; }
    // 0x17000066
    public T onEndEdit { get; set; }
    // 0x17000067
    public T onSubmit { get; set; }
    // 0x17000068
    public T onSelect { get; set; }
    // 0x17000069
    public T onDeselect { get; set; }
    // 0x1700006A
    public T onTextSelection { get; set; }
    // 0x1700006B
    public T onEndTextSelection { get; set; }
    // 0x1700006C
    public T onValueChanged { get; set; }
    // 0x1700006D
    public T onTouchScreenKeyboardStatusChanged { get; set; }
    // 0x1700006E
    public T onValidateInput { get; set; }
    // 0x1700006F
    public T characterLimit { get; set; }
    // 0x17000070
    public T pointSize { get; set; }
    // 0x17000071
    public T fontAsset { get; set; }
    // 0x17000072
    public T onFocusSelectAll { get; set; }
    // 0x17000073
    public T resetOnDeActivation { get; set; }
    // 0x17000074
    public T restoreOriginalTextOnEscape { get; set; }
    // 0x17000075
    public T isRichTextEditingAllowed { get; set; }
    // 0x17000076
    public T contentType { get; set; }
    // 0x17000077
    public T lineType { get; set; }
    // 0x17000078
    public T lineLimit { get; set; }
    // 0x17000079
    public T inputType { get; set; }
    // 0x1700007A
    public T keyboardType { get; set; }
    // 0x1700007B
    public T characterValidation { get; set; }
    // 0x1700007C
    public T inputValidator { get; set; }
    // 0x1700007D
    public T readOnly { get; set; }
    // 0x1700007E
    public T richText { get; set; }
    // 0x1700007F
    public T multiLine { get; set; }
    // 0x17000080
    public T asteriskChar { get; set; }
    // 0x17000081
    public T wasCanceled { get; set; }
    // 0x17000082
    public T caretPositionInternal { get; set; }
    // 0x17000083
    public T stringPositionInternal { get; set; }
    // 0x17000084
    public T caretSelectPositionInternal { get; set; }
    // 0x17000085
    public T stringSelectPositionInternal { get; set; }
    // 0x17000086
    public T hasSelection { get; set; }
    // 0x17000087
    public T caretPosition { get; set; }
    // 0x17000088
    public T selectionAnchorPosition { get; set; }
    // 0x17000089
    public T selectionFocusPosition { get; set; }
    // 0x1700008A
    public T stringPosition { get; set; }
    // 0x1700008B
    public TStateMachine selectionStringAnchorPosition { get; set; }
    // 0x1700008C
    public TStateMachine selectionStringFocusPosition { get; set; }
    // 0x1700008D
    public T clipboard { get; set; }
    // 0x1700008E
    public T minWidth { get; set; }
    // 0x1700008F
    public T preferredWidth { get; set; }
    // 0x17000090
    public T flexibleWidth { get; set; }
    // 0x17000091
    public T minHeight { get; set; }
    // 0x17000092
    public T preferredHeight { get; set; }
    // 0x17000093
    public T flexibleHeight { get; set; }
    // 0x17000094
    public T layoutPriority { get; set; }
  }
}

namespace TMPro
{
  // token 0x0200004B
  internal sealed interface SetPropertyUtility
  {
    // 0x0600028F  slot 65535  RVA 0x02BCDE14
    public static bool SetColor(UnityEngine.Color currentValue, UnityEngine.Color newValue);
    // 0x06000290  slot 65535  no body
    public static bool SetEquatableStruct(T currentValue, T newValue);
    // 0x06000291  slot 65535  no body
    public static bool SetStruct(T currentValue, T newValue);
    // 0x06000292  slot 65535  no body
    public static bool SetClass(T currentValue, T newValue);
  }
}

namespace TMPro
{
  // token 0x0200004C
  public interface TMP_InputValidator : UnityEngine.ScriptableObject
  {
    // 0x06000293  slot 4  no body
    public virtual char Validate(string text, int pos, char ch);
    // 0x06000294  slot 65535  RVA 0x03734E78
    protected void .ctor();
  }
}

namespace TMPro
{
  // token 0x0200004D
  public sealed struct TMP_LineInfo
  {
    // 0x040001CF
    int controlCharacterCount;
    // 0x040001D0
    int characterCount;
    // 0x040001D1
    int visibleCharacterCount;
    // 0x040001D2
    int spaceCount;
    // 0x040001D3
    int wordCount;
    // 0x040001D4
    int firstCharacterIndex;
    // 0x040001D5
    int firstVisibleCharacterIndex;
    // 0x040001D6
    int lastCharacterIndex;
    // 0x040001D7
    int lastVisibleCharacterIndex;
    // 0x040001D8
    float length;
    // 0x040001D9
    float lineHeight;
    // 0x040001DA
    float ascender;
    // 0x040001DB
    float baseline;
    // 0x040001DC
    float descender;
    // 0x040001DD
    float maxAdvance;
    // 0x040001DE
    float width;
    // 0x040001DF
    float marginLeft;
    // 0x040001E0
    float marginRight;
    // 0x040001E1
    TMPro.HorizontalAlignmentOptions alignment;
    // 0x040001E2
    TMPro.Extents lineExtents;
  }
}

  // token 0x0200004F
  private sealed class <>c
  {
    // 0x040001E4
    <T> <>9;
    // 0x06000298  slot 65535  no body
    private static void .cctor();
    // 0x06000299  slot 65535  no body
    public void .ctor();
    // 0x0600029A  slot 65535  no body
    internal void <.cctor>b__3_0(System.Collections.Generic.List<T> l);
  }

namespace TMPro
{
  // token 0x0200004E
  internal sealed interface TMP_ListPool`1
  {
    // 0x040001E3
    TMPro.TMP_ObjectPool<System.Collections.Generic.List<T>> s_ListPool;
    // 0x06000295  slot 65535  no body
    public static System.Collections.Generic.List<T> Get();
    // 0x06000296  slot 65535  no body
    public static void Release(System.Collections.Generic.List<T> toRelease);
    // 0x06000297  slot 65535  no body
    private static void .cctor();
  }
}

  // token 0x02000051
  private class FallbackMaterial
  {
    // 0x040001EA
    long fallbackID;
    // 0x040001EB
    UnityEngine.Material sourceMaterial;
    // 0x040001EC
    int sourceMaterialCRC;
    // 0x040001ED
    UnityEngine.Material fallbackMaterial;
    // 0x040001EE
    int count;
    // 0x060002AF  slot 65535  RVA 0x04E17470
    public void .ctor();
  }

  // token 0x02000052
  private class MaskingMaterial
  {
    // 0x040001EF
    UnityEngine.Material baseMaterial;
    // 0x040001F0
    UnityEngine.Material stencilMaterial;
    // 0x040001F1
    int count;
    // 0x040001F2
    int stencilID;
    // 0x060002B0  slot 65535  RVA 0x04E17478
    public void .ctor();
  }

  // token 0x02000053
  private sealed class <>c__DisplayClass9_0
  {
    // 0x040001F3
    UnityEngine.Material stencilMaterial;
    // 0x060002B1  slot 65535  RVA 0x04E173E4
    public void .ctor();
    // 0x060002B2  slot 65535  RVA 0x04E173EC
    internal bool <GetBaseMaterial>b__0(MaskingMaterial item);
  }

  // token 0x02000054
  private sealed class <>c__DisplayClass11_0
  {
    // 0x040001F4
    UnityEngine.Material stencilMaterial;
    // 0x060002B3  slot 65535  RVA 0x04E17240
    public void .ctor();
    // 0x060002B4  slot 65535  RVA 0x04E17248
    internal bool <AddMaskingMaterial>b__0(MaskingMaterial item);
  }

  // token 0x02000055
  private sealed class <>c__DisplayClass12_0
  {
    // 0x040001F5
    UnityEngine.Material stencilMaterial;
    // 0x060002B5  slot 65535  RVA 0x04E172CC
    public void .ctor();
    // 0x060002B6  slot 65535  RVA 0x04E172D4
    internal bool <RemoveStencilMaterial>b__0(MaskingMaterial item);
  }

  // token 0x02000056
  private sealed class <>c__DisplayClass13_0
  {
    // 0x040001F6
    UnityEngine.Material baseMaterial;
    // 0x060002B7  slot 65535  RVA 0x04E17358
    public void .ctor();
    // 0x060002B8  slot 65535  RVA 0x04E17360
    internal bool <ReleaseBaseMaterial>b__0(MaskingMaterial item);
  }

namespace TMPro
{
  // token 0x02000050
  public sealed interface TMP_MaterialManager
  {
    // 0x040001E5
    System.Collections.Generic.List<MaskingMaterial> m_materialList;
    // 0x040001E6
    System.Collections.Generic.Dictionary<long, FallbackMaterial> m_fallbackMaterials;
    // 0x040001E7
    System.Collections.Generic.Dictionary<int, long> m_fallbackMaterialLookup;
    // 0x040001E8
    System.Collections.Generic.List<FallbackMaterial> m_fallbackCleanupList;
    // 0x040001E9
    bool isFallbackListDirty;
    // 0x0600029B  slot 65535  RVA 0x03735120
    private static void .cctor();
    // 0x0600029C  slot 65535  RVA 0x037352CC
    private static void OnPreRender();
    // 0x0600029D  slot 65535  RVA 0x037355AC
    public static UnityEngine.Material GetStencilMaterial(UnityEngine.Material baseMaterial, int stencilID);
    // 0x0600029E  slot 65535  RVA 0x037359A0
    public static void ReleaseStencilMaterial(UnityEngine.Material stencilMaterial);
    // 0x0600029F  slot 65535  RVA 0x03735C30
    public static UnityEngine.Material GetBaseMaterial(UnityEngine.Material stencilMaterial);
    // 0x060002A0  slot 65535  RVA 0x03735DC4
    public static UnityEngine.Material SetStencil(UnityEngine.Material material, int stencilID);
    // 0x060002A1  slot 65535  RVA 0x03735EAC
    public static void AddMaskingMaterial(UnityEngine.Material baseMaterial, UnityEngine.Material stencilMaterial, int stencilID);
    // 0x060002A2  slot 65535  RVA 0x03736128
    public static void RemoveStencilMaterial(UnityEngine.Material stencilMaterial);
    // 0x060002A3  slot 65535  RVA 0x037362AC
    public static void ReleaseBaseMaterial(UnityEngine.Material baseMaterial);
    // 0x060002A4  slot 65535  RVA 0x037368D0
    public static void ClearMaterials();
    // 0x060002A5  slot 65535  RVA 0x03736ABC
    public static int GetStencilID(UnityEngine.GameObject obj);
    // 0x060002A6  slot 65535  RVA 0x03736F94
    public static UnityEngine.Material GetMaterialForRendering(UnityEngine.UI.MaskableGraphic graphic, UnityEngine.Material baseMaterial);
    // 0x060002A7  slot 65535  RVA 0x03736DD4
    private static UnityEngine.Transform FindRootSortOverrideCanvas(UnityEngine.Transform start);
    // 0x060002A8  slot 65535  RVA 0x037371B4
    internal static UnityEngine.Material GetFallbackMaterial(TMPro.TMP_FontAsset fontAsset, UnityEngine.Material sourceMaterial, int atlasIndex);
    // 0x060002A9  slot 65535  RVA 0x03737738
    public static UnityEngine.Material GetFallbackMaterial(UnityEngine.Material sourceMaterial, UnityEngine.Material targetMaterial);
    // 0x060002AA  slot 65535  RVA 0x03737B98
    public static void AddFallbackMaterialReference(UnityEngine.Material targetMaterial);
    // 0x060002AB  slot 65535  RVA 0x03737CF8
    public static void RemoveFallbackMaterialReference(UnityEngine.Material targetMaterial);
    // 0x060002AC  slot 65535  RVA 0x03735358
    public static void CleanupFallbackMaterials();
    // 0x060002AD  slot 65535  RVA 0x03737EA8
    public static void ReleaseFallbackMaterial(UnityEngine.Material fallbackMaterial);
    // 0x060002AE  slot 65535  RVA 0x037374B0
    public static void CopyMaterialPresetProperties(UnityEngine.Material source, UnityEngine.Material destination);
  }
}

namespace TMPro
{
  // token 0x02000057
  public sealed enum VertexSortingOrder
  {
    // 0x040001F7
    int value__;
    // 0x040001F8
    TMPro.VertexSortingOrder Normal;
    // 0x040001F9
    TMPro.VertexSortingOrder Reverse;
  }
}

namespace TMPro
{
  // token 0x02000058
  public sealed struct TMP_MeshInfo
  {
    // 0x040001FA
    UnityEngine.Color32 s_DefaultColor;
    // 0x040001FB
    UnityEngine.Vector3 s_DefaultNormal;
    // 0x040001FC
    UnityEngine.Vector4 s_DefaultTangent;
    // 0x040001FD
    UnityEngine.Bounds s_DefaultBounds;
    // 0x040001FE
    UnityEngine.Mesh mesh;
    // 0x040001FF
    int vertexCount;
    // 0x04000200
    UnityEngine.Vector3[] vertices;
    // 0x04000201
    UnityEngine.Vector3[] normals;
    // 0x04000202
    UnityEngine.Vector4[] tangents;
    // 0x04000203
    UnityEngine.Vector2[] uvs0;
    // 0x04000204
    UnityEngine.Vector2[] uvs2;
    // 0x04000205
    UnityEngine.Color32[] colors32;
    // 0x04000206
    int[] triangles;
    // 0x04000207
    UnityEngine.Material material;
    // 0x060002B9  slot 65535  RVA 0x02036AD8
    public void .ctor(UnityEngine.Mesh mesh, int size);
    // 0x060002BA  slot 65535  RVA 0x02036FD0
    public void .ctor(UnityEngine.Mesh mesh, int size, bool isVolumetric);
    // 0x060002BB  slot 65535  RVA 0x020378D0
    public void ResizeMeshInfo(int size);
    // 0x060002BC  slot 65535  RVA 0x02037DB8
    public void ResizeMeshInfo(int size, bool isVolumetric);
    // 0x060002BD  slot 65535  RVA 0x02038868
    public void Clear();
    // 0x060002BE  slot 65535  RVA 0x02038918
    public void Clear(bool uploadChanges);
    // 0x060002BF  slot 65535  RVA 0x02038A7C
    public void ClearUnusedVertices();
    // 0x060002C0  slot 65535  RVA 0x02038AB4
    public void ClearUnusedVertices(int startIndex);
    // 0x060002C1  slot 65535  RVA 0x02038AE4
    public void ClearUnusedVertices(int startIndex, bool updateMesh);
    // 0x060002C2  slot 65535  RVA 0x02038BB4
    public void SortGeometry(TMPro.VertexSortingOrder order);
    // 0x060002C3  slot 65535  RVA 0x020391CC
    public void SortGeometry(System.Collections.Generic.IList<int> sortingOrder);
    // 0x060002C4  slot 65535  RVA 0x02038C34
    public void SwapVertexData(int src, int dst);
    // 0x060002C5  slot 65535  RVA 0x020393C0
    private static void .cctor();
  }
}

namespace TMPro
{
  // token 0x02000059
  internal class TMP_ObjectPool`1
  {
    // 0x04000208
    System.Collections.Generic.Stack<T> m_Stack;
    // 0x04000209
    UnityEngine.Events.UnityAction<T> m_ActionOnGet;
    // 0x0400020A
    UnityEngine.Events.UnityAction<T> m_ActionOnRelease;
    // 0x0400020B
    int <countAll>k__BackingField;
    // 0x060002C6  slot 65535  no body
    public int get_countAll();
    // 0x060002C7  slot 65535  no body
    private void set_countAll(int value);
    // 0x060002C8  slot 65535  no body
    public int get_countActive();
    // 0x060002C9  slot 65535  no body
    public int get_countInactive();
    // 0x060002CA  slot 65535  no body
    public void .ctor(UnityEngine.Events.UnityAction<T> actionOnGet, UnityEngine.Events.UnityAction<T> actionOnRelease);
    // 0x060002CB  slot 65535  no body
    public T Get();
    // 0x060002CC  slot 65535  no body
    public void Release(T element);
    // 0x17000099
    public T countAll { get; set; }
    // 0x1700009A
    public T countActive { get; set; }
    // 0x1700009B
    public T countInactive { get; set; }
  }
}

namespace TMPro
{
  // token 0x0200005A
  public class TMP_ResourceManager
  {
    // 0x0400020C
    TMPro.TMP_ResourceManager s_instance;
    // 0x0400020D
    TMPro.TMP_Settings s_TextSettings;
    // 0x0400020E
    System.Collections.Generic.List<TMPro.TMP_FontAsset> s_FontAssetReferences;
    // 0x0400020F
    System.Collections.Generic.Dictionary<int, TMPro.TMP_FontAsset> s_FontAssetReferenceLookup;
    // 0x060002CD  slot 65535  RVA 0x02039864
    private static void .cctor();
    // 0x060002CE  slot 65535  RVA 0x0203995C
    internal static TMPro.TMP_Settings GetTextSettings();
    // 0x060002CF  slot 65535  RVA 0x02039A90
    public static void AddFontAsset(TMPro.TMP_FontAsset fontAsset);
    // 0x060002D0  slot 65535  RVA 0x02039BBC
    public static bool TryGetFontAsset(int hashcode, TMPro.TMP_FontAsset fontAsset);
    // 0x060002D1  slot 65535  RVA 0x02039C5C
    internal static void RebuildFontAssetCache(int instanceID);
    // 0x060002D2  slot 65535  RVA 0x02039954
    public void .ctor();
  }
}

namespace TMPro
{
  // token 0x0200005B
  internal sealed enum MarkupTag
  {
    // 0x04000210
    int value__;
    // 0x04000211
    TMPro.MarkupTag BOLD;
    // 0x04000212
    TMPro.MarkupTag SLASH_BOLD;
    // 0x04000213
    TMPro.MarkupTag ITALIC;
    // 0x04000214
    TMPro.MarkupTag SLASH_ITALIC;
    // 0x04000215
    TMPro.MarkupTag UNDERLINE;
    // 0x04000216
    TMPro.MarkupTag SLASH_UNDERLINE;
    // 0x04000217
    TMPro.MarkupTag STRIKETHROUGH;
    // 0x04000218
    TMPro.MarkupTag SLASH_STRIKETHROUGH;
    // 0x04000219
    TMPro.MarkupTag MARK;
    // 0x0400021A
    TMPro.MarkupTag SLASH_MARK;
    // 0x0400021B
    TMPro.MarkupTag SUBSCRIPT;
    // 0x0400021C
    TMPro.MarkupTag SLASH_SUBSCRIPT;
    // 0x0400021D
    TMPro.MarkupTag SUPERSCRIPT;
    // 0x0400021E
    TMPro.MarkupTag SLASH_SUPERSCRIPT;
    // 0x0400021F
    TMPro.MarkupTag COLOR;
    // 0x04000220
    TMPro.MarkupTag SLASH_COLOR;
    // 0x04000221
    TMPro.MarkupTag ALPHA;
    // 0x04000222
    TMPro.MarkupTag A;
    // 0x04000223
    TMPro.MarkupTag SLASH_A;
    // 0x04000224
    TMPro.MarkupTag SIZE;
    // 0x04000225
    TMPro.MarkupTag SLASH_SIZE;
    // 0x04000226
    TMPro.MarkupTag SPRITE;
    // 0x04000227
    TMPro.MarkupTag NO_BREAK;
    // 0x04000228
    TMPro.MarkupTag SLASH_NO_BREAK;
    // 0x04000229
    TMPro.MarkupTag STYLE;
    // 0x0400022A
    TMPro.MarkupTag SLASH_STYLE;
    // 0x0400022B
    TMPro.MarkupTag FONT;
    // 0x0400022C
    TMPro.MarkupTag SLASH_FONT;
    // 0x0400022D
    TMPro.MarkupTag SLASH_MATERIAL;
    // 0x0400022E
    TMPro.MarkupTag LINK;
    // 0x0400022F
    TMPro.MarkupTag SLASH_LINK;
    // 0x04000230
    TMPro.MarkupTag FONT_WEIGHT;
    // 0x04000231
    TMPro.MarkupTag SLASH_FONT_WEIGHT;
    // 0x04000232
    TMPro.MarkupTag NO_PARSE;
    // 0x04000233
    TMPro.MarkupTag SLASH_NO_PARSE;
    // 0x04000234
    TMPro.MarkupTag POSITION;
    // 0x04000235
    TMPro.MarkupTag SLASH_POSITION;
    // 0x04000236
    TMPro.MarkupTag VERTICAL_OFFSET;
    // 0x04000237
    TMPro.MarkupTag SLASH_VERTICAL_OFFSET;
    // 0x04000238
    TMPro.MarkupTag SPACE;
    // 0x04000239
    TMPro.MarkupTag SLASH_SPACE;
    // 0x0400023A
    TMPro.MarkupTag PAGE;
    // 0x0400023B
    TMPro.MarkupTag SLASH_PAGE;
    // 0x0400023C
    TMPro.MarkupTag ALIGN;
    // 0x0400023D
    TMPro.MarkupTag SLASH_ALIGN;
    // 0x0400023E
    TMPro.MarkupTag WIDTH;
    // 0x0400023F
    TMPro.MarkupTag SLASH_WIDTH;
    // 0x04000240
    TMPro.MarkupTag GRADIENT;
    // 0x04000241
    TMPro.MarkupTag SLASH_GRADIENT;
    // 0x04000242
    TMPro.MarkupTag CHARACTER_SPACE;
    // 0x04000243
    TMPro.MarkupTag SLASH_CHARACTER_SPACE;
    // 0x04000244
    TMPro.MarkupTag MONOSPACE;
    // 0x04000245
    TMPro.MarkupTag SLASH_MONOSPACE;
    // 0x04000246
    TMPro.MarkupTag CLASS;
    // 0x04000247
    TMPro.MarkupTag INDENT;
    // 0x04000248
    TMPro.MarkupTag SLASH_INDENT;
    // 0x04000249
    TMPro.MarkupTag LINE_INDENT;
    // 0x0400024A
    TMPro.MarkupTag SLASH_LINE_INDENT;
    // 0x0400024B
    TMPro.MarkupTag MARGIN;
    // 0x0400024C
    TMPro.MarkupTag SLASH_MARGIN;
    // 0x0400024D
    TMPro.MarkupTag MARGIN_LEFT;
    // 0x0400024E
    TMPro.MarkupTag MARGIN_RIGHT;
    // 0x0400024F
    TMPro.MarkupTag LINE_HEIGHT;
    // 0x04000250
    TMPro.MarkupTag SLASH_LINE_HEIGHT;
    // 0x04000251
    TMPro.MarkupTag ACTION;
    // 0x04000252
    TMPro.MarkupTag SLASH_ACTION;
    // 0x04000253
    TMPro.MarkupTag SCALE;
    // 0x04000254
    TMPro.MarkupTag SLASH_SCALE;
    // 0x04000255
    TMPro.MarkupTag ROTATE;
    // 0x04000256
    TMPro.MarkupTag SLASH_ROTATE;
    // 0x04000257
    TMPro.MarkupTag LOWERCASE;
    // 0x04000258
    TMPro.MarkupTag SLASH_LOWERCASE;
    // 0x04000259
    TMPro.MarkupTag ALLCAPS;
    // 0x0400025A
    TMPro.MarkupTag SLASH_ALLCAPS;
    // 0x0400025B
    TMPro.MarkupTag UPPERCASE;
    // 0x0400025C
    TMPro.MarkupTag SLASH_UPPERCASE;
    // 0x0400025D
    TMPro.MarkupTag SMALLCAPS;
    // 0x0400025E
    TMPro.MarkupTag SLASH_SMALLCAPS;
    // 0x0400025F
    TMPro.MarkupTag LIGA;
    // 0x04000260
    TMPro.MarkupTag SLASH_LIGA;
    // 0x04000261
    TMPro.MarkupTag FRAC;
    // 0x04000262
    TMPro.MarkupTag SLASH_FRAC;
    // 0x04000263
    TMPro.MarkupTag NAME;
    // 0x04000264
    TMPro.MarkupTag INDEX;
    // 0x04000265
    TMPro.MarkupTag TINT;
    // 0x04000266
    TMPro.MarkupTag ANIM;
    // 0x04000267
    TMPro.MarkupTag MATERIAL;
    // 0x04000268
    TMPro.MarkupTag HREF;
    // 0x04000269
    TMPro.MarkupTag ANGLE;
    // 0x0400026A
    TMPro.MarkupTag RED;
    // 0x0400026B
    TMPro.MarkupTag GREEN;
    // 0x0400026C
    TMPro.MarkupTag BLUE;
    // 0x0400026D
    TMPro.MarkupTag YELLOW;
    // 0x0400026E
    TMPro.MarkupTag ORANGE;
    // 0x0400026F
    TMPro.MarkupTag BLACK;
    // 0x04000270
    TMPro.MarkupTag WHITE;
    // 0x04000271
    TMPro.MarkupTag PURPLE;
    // 0x04000272
    TMPro.MarkupTag BR;
    // 0x04000273
    TMPro.MarkupTag ZWSP;
    // 0x04000274
    TMPro.MarkupTag NBSP;
    // 0x04000275
    TMPro.MarkupTag SHY;
    // 0x04000276
    TMPro.MarkupTag LEFT;
    // 0x04000277
    TMPro.MarkupTag RIGHT;
    // 0x04000278
    TMPro.MarkupTag CENTER;
    // 0x04000279
    TMPro.MarkupTag JUSTIFIED;
    // 0x0400027A
    TMPro.MarkupTag FLUSH;
    // 0x0400027B
    TMPro.MarkupTag NONE;
    // 0x0400027C
    TMPro.MarkupTag PLUS;
    // 0x0400027D
    TMPro.MarkupTag MINUS;
    // 0x0400027E
    TMPro.MarkupTag PX;
    // 0x0400027F
    TMPro.MarkupTag PLUS_PX;
    // 0x04000280
    TMPro.MarkupTag MINUS_PX;
    // 0x04000281
    TMPro.MarkupTag EM;
    // 0x04000282
    TMPro.MarkupTag PLUS_EM;
    // 0x04000283
    TMPro.MarkupTag MINUS_EM;
    // 0x04000284
    TMPro.MarkupTag PCT;
    // 0x04000285
    TMPro.MarkupTag PLUS_PCT;
    // 0x04000286
    TMPro.MarkupTag MINUS_PCT;
    // 0x04000287
    TMPro.MarkupTag PERCENTAGE;
    // 0x04000288
    TMPro.MarkupTag PLUS_PERCENTAGE;
    // 0x04000289
    TMPro.MarkupTag MINUS_PERCENTAGE;
    // 0x0400028A
    TMPro.MarkupTag TRUE;
    // 0x0400028B
    TMPro.MarkupTag FALSE;
    // 0x0400028C
    TMPro.MarkupTag INVALID;
    // 0x0400028D
    TMPro.MarkupTag NORMAL;
    // 0x0400028E
    TMPro.MarkupTag DEFAULT;
  }
}

namespace TMPro
{
  // token 0x0200005C
  public sealed enum TagValueType
  {
    // 0x0400028F
    int value__;
    // 0x04000290
    TMPro.TagValueType None;
    // 0x04000291
    TMPro.TagValueType NumericalValue;
    // 0x04000292
    TMPro.TagValueType StringValue;
    // 0x04000293
    TMPro.TagValueType ColorValue;
  }
}

namespace TMPro
{
  // token 0x0200005D
  public sealed enum TagUnitType
  {
    // 0x04000294
    int value__;
    // 0x04000295
    TMPro.TagUnitType Pixels;
    // 0x04000296
    TMPro.TagUnitType FontUnits;
    // 0x04000297
    TMPro.TagUnitType Percentage;
  }
}

namespace TMPro
{
  // token 0x0200005E
  internal sealed interface CodePoint
  {
    // 0x04000298
    uint SPACE;
    // 0x04000299
    uint DOUBLE_QUOTE;
    // 0x0400029A
    uint NUMBER_SIGN;
    // 0x0400029B
    uint PERCENTAGE;
    // 0x0400029C
    uint PLUS;
    // 0x0400029D
    uint MINUS;
    // 0x0400029E
    uint PERIOD;
    // 0x0400029F
    uint HYPHEN_MINUS;
    // 0x040002A0
    uint SOFT_HYPHEN;
    // 0x040002A1
    uint HYPHEN;
    // 0x040002A2
    uint NON_BREAKING_HYPHEN;
    // 0x040002A3
    uint ZERO_WIDTH_SPACE;
    // 0x040002A4
    uint RIGHT_SINGLE_QUOTATION;
    // 0x040002A5
    uint APOSTROPHE;
    // 0x040002A6
    uint WORD_JOINER;
    // 0x040002A7
    uint HIGH_SURROGATE_START;
    // 0x040002A8
    uint HIGH_SURROGATE_END;
    // 0x040002A9
    uint LOW_SURROGATE_START;
    // 0x040002AA
    uint LOW_SURROGATE_END;
    // 0x040002AB
    uint UNICODE_PLANE01_START;
  }
}

namespace TMPro
{
  // token 0x0200005F
  public class TMP_ScrollbarEventHandler : UnityEngine.MonoBehaviour
  {
    // 0x040002AC
    bool isSelected;
    // 0x060002D3  slot 4  RVA 0x02039D8C
    public virtual sealed void OnPointerClick(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060002D4  slot 5  RVA 0x02039E00
    public virtual sealed void OnSelect(UnityEngine.EventSystems.BaseEventData eventData);
    // 0x060002D5  slot 6  RVA 0x02039E84
    public virtual sealed void OnDeselect(UnityEngine.EventSystems.BaseEventData eventData);
    // 0x060002D6  slot 65535  RVA 0x02039F04
    public void .ctor();
  }
}

namespace TMPro
{
  // token 0x02000060
  public class TMP_SelectionCaret : UnityEngine.UI.MaskableGraphic
  {
    // 0x060002D7  slot 59  RVA 0x02039F0C
    public virtual void Cull(UnityEngine.Rect clipRect, bool validRect);
    // 0x060002D8  slot 41  RVA 0x02039FF4
    protected virtual void UpdateGeometry();
    // 0x060002D9  slot 65535  RVA 0x02039FF8
    public void .ctor();
  }
}

  // token 0x02000062
  public class LineBreakingTable
  {
    // 0x040002CD
    System.Collections.Generic.Dictionary<int, char> leadingCharacters;
    // 0x040002CE
    System.Collections.Generic.Dictionary<int, char> followingCharacters;
    // 0x06000308  slot 65535  RVA 0x04E17480
    public void .ctor();
  }

namespace TMPro
{
  // token 0x02000061
  public class TMP_Settings : UnityEngine.ScriptableObject
  {
    // 0x040002AD
    TMPro.TMP_Settings s_Instance;
    // 0x040002AE
    bool m_enableWordWrapping;
    // 0x040002AF
    bool m_enableKerning;
    // 0x040002B0
    bool m_enableExtraPadding;
    // 0x040002B1
    bool m_enableTintAllSprites;
    // 0x040002B2
    bool m_enableParseEscapeCharacters;
    // 0x040002B3
    bool m_EnableRaycastTarget;
    // 0x040002B4
    bool m_GetFontFeaturesAtRuntime;
    // 0x040002B5
    int m_missingGlyphCharacter;
    // 0x040002B6
    bool m_warningsDisabled;
    // 0x040002B7
    TMPro.TMP_FontAsset m_defaultFontAsset;
    // 0x040002B8
    string m_defaultFontAssetPath;
    // 0x040002B9
    float m_defaultFontSize;
    // 0x040002BA
    float m_defaultAutoSizeMinRatio;
    // 0x040002BB
    float m_defaultAutoSizeMaxRatio;
    // 0x040002BC
    UnityEngine.Vector2 m_defaultTextMeshProTextContainerSize;
    // 0x040002BD
    UnityEngine.Vector2 m_defaultTextMeshProUITextContainerSize;
    // 0x040002BE
    bool m_autoSizeTextContainer;
    // 0x040002BF
    bool m_IsTextObjectScaleStatic;
    // 0x040002C0
    System.Collections.Generic.List<TMPro.TMP_FontAsset> m_fallbackFontAssets;
    // 0x040002C1
    bool m_matchMaterialPreset;
    // 0x040002C2
    TMPro.TMP_SpriteAsset m_defaultSpriteAsset;
    // 0x040002C3
    string m_defaultSpriteAssetPath;
    // 0x040002C4
    bool m_enableEmojiSupport;
    // 0x040002C5
    uint m_MissingCharacterSpriteUnicode;
    // 0x040002C6
    string m_defaultColorGradientPresetsPath;
    // 0x040002C7
    TMPro.TMP_StyleSheet m_defaultStyleSheet;
    // 0x040002C8
    string m_StyleSheetsResourcePath;
    // 0x040002C9
    UnityEngine.TextAsset m_leadingCharacters;
    // 0x040002CA
    UnityEngine.TextAsset m_followingCharacters;
    // 0x040002CB
    LineBreakingTable m_linebreakingRules;
    // 0x040002CC
    bool m_UseModernHangulLineBreakingRules;
    // 0x060002DA  slot 65535  RVA 0x0203A000
    public static string get_version();
    // 0x060002DB  slot 65535  RVA 0x0203A044
    public static bool get_enableWordWrapping();
    // 0x060002DC  slot 65535  RVA 0x0203A13C
    public static bool get_enableKerning();
    // 0x060002DD  slot 65535  RVA 0x0203A15C
    public static bool get_enableExtraPadding();
    // 0x060002DE  slot 65535  RVA 0x0203A17C
    public static bool get_enableTintAllSprites();
    // 0x060002DF  slot 65535  RVA 0x0203A19C
    public static bool get_enableParseEscapeCharacters();
    // 0x060002E0  slot 65535  RVA 0x0203A1BC
    public static bool get_enableRaycastTarget();
    // 0x060002E1  slot 65535  RVA 0x0203A1DC
    public static bool get_getFontFeaturesAtRuntime();
    // 0x060002E2  slot 65535  RVA 0x0203A1FC
    public static int get_missingGlyphCharacter();
    // 0x060002E3  slot 65535  RVA 0x0203A21C
    public static void set_missingGlyphCharacter(int value);
    // 0x060002E4  slot 65535  RVA 0x0203A248
    public static bool get_warningsDisabled();
    // 0x060002E5  slot 65535  RVA 0x0203A268
    public static TMPro.TMP_FontAsset get_defaultFontAsset();
    // 0x060002E6  slot 65535  RVA 0x0203A288
    public static string get_defaultFontAssetPath();
    // 0x060002E7  slot 65535  RVA 0x0203A2A8
    public static float get_defaultFontSize();
    // 0x060002E8  slot 65535  RVA 0x0203A2C8
    public static float get_defaultTextAutoSizingMinRatio();
    // 0x060002E9  slot 65535  RVA 0x0203A2E8
    public static float get_defaultTextAutoSizingMaxRatio();
    // 0x060002EA  slot 65535  RVA 0x0203A308
    public static UnityEngine.Vector2 get_defaultTextMeshProTextContainerSize();
    // 0x060002EB  slot 65535  RVA 0x0203A328
    public static UnityEngine.Vector2 get_defaultTextMeshProUITextContainerSize();
    // 0x060002EC  slot 65535  RVA 0x0203A348
    public static bool get_autoSizeTextContainer();
    // 0x060002ED  slot 65535  RVA 0x0203A368
    public static bool get_isTextObjectScaleStatic();
    // 0x060002EE  slot 65535  RVA 0x0203A388
    public static void set_isTextObjectScaleStatic(bool value);
    // 0x060002EF  slot 65535  RVA 0x0203A3B8
    public static System.Collections.Generic.List<TMPro.TMP_FontAsset> get_fallbackFontAssets();
    // 0x060002F0  slot 65535  RVA 0x0203A3D8
    public static bool get_matchMaterialPreset();
    // 0x060002F1  slot 65535  RVA 0x0203A3F8
    public static TMPro.TMP_SpriteAsset get_defaultSpriteAsset();
    // 0x060002F2  slot 65535  RVA 0x0203A418
    public static string get_defaultSpriteAssetPath();
    // 0x060002F3  slot 65535  RVA 0x0203A438
    public static bool get_enableEmojiSupport();
    // 0x060002F4  slot 65535  RVA 0x0203A458
    public static void set_enableEmojiSupport(bool value);
    // 0x060002F5  slot 65535  RVA 0x0203A488
    public static uint get_missingCharacterSpriteUnicode();
    // 0x060002F6  slot 65535  RVA 0x0203A4A8
    public static void set_missingCharacterSpriteUnicode(uint value);
    // 0x060002F7  slot 65535  RVA 0x0203A4D4
    public static string get_defaultColorGradientPresetsPath();
    // 0x060002F8  slot 65535  RVA 0x0203A4F4
    public static TMPro.TMP_StyleSheet get_defaultStyleSheet();
    // 0x060002F9  slot 65535  RVA 0x0203A514
    public static string get_styleSheetsResourcePath();
    // 0x060002FA  slot 65535  RVA 0x0203A534
    public static UnityEngine.TextAsset get_leadingCharacters();
    // 0x060002FB  slot 65535  RVA 0x0203A554
    public static UnityEngine.TextAsset get_followingCharacters();
    // 0x060002FC  slot 65535  RVA 0x0203A574
    public static LineBreakingTable get_linebreakingRules();
    // 0x060002FD  slot 65535  RVA 0x0203A6C8
    public static bool get_useModernHangulLineBreakingRules();
    // 0x060002FE  slot 65535  RVA 0x0203A6E8
    public static void set_useModernHangulLineBreakingRules(bool value);
    // 0x060002FF  slot 65535  RVA 0x0203A064
    public static TMPro.TMP_Settings get_instance();
    // 0x06000300  slot 65535  RVA 0x0203A718
    public static TMPro.TMP_Settings LoadDefaultSettings();
    // 0x06000301  slot 65535  RVA 0x0203A82C
    public static TMPro.TMP_Settings GetSettings();
    // 0x06000302  slot 65535  RVA 0x0203A8B4
    public static TMPro.TMP_FontAsset GetFontAsset();
    // 0x06000303  slot 65535  RVA 0x0203A944
    public static TMPro.TMP_SpriteAsset GetSpriteAsset();
    // 0x06000304  slot 65535  RVA 0x0203A9D4
    public static TMPro.TMP_StyleSheet GetStyleSheet();
    // 0x06000305  slot 65535  RVA 0x0203A5A8
    public static void LoadLinebreakingRules();
    // 0x06000306  slot 65535  RVA 0x0203AA64
    private static System.Collections.Generic.Dictionary<int, char> GetCharacters(UnityEngine.TextAsset file);
    // 0x06000307  slot 65535  RVA 0x0203AB94
    public void .ctor();
    // 0x1700009C
    public T version { get; set; }
    // 0x1700009D
    public T enableWordWrapping { get; set; }
    // 0x1700009E
    public T enableKerning { get; set; }
    // 0x1700009F
    public T enableExtraPadding { get; set; }
    // 0x170000A0
    public T enableTintAllSprites { get; set; }
    // 0x170000A1
    public T enableParseEscapeCharacters { get; set; }
    // 0x170000A2
    public T enableRaycastTarget { get; set; }
    // 0x170000A3
    public T getFontFeaturesAtRuntime { get; set; }
    // 0x170000A4
    public T missingGlyphCharacter { get; set; }
    // 0x170000A5
    public T warningsDisabled { get; set; }
    // 0x170000A6
    public T defaultFontAsset { get; set; }
    // 0x170000A7
    public TProcessor defaultFontAssetPath { get; set; }
    // 0x170000A8
    public ArrayType defaultFontSize { get; set; }
    // 0x170000A9
    public FieldType defaultTextAutoSizingMinRatio { get; set; }
    // 0x170000AA
    public ReturnType defaultTextAutoSizingMaxRatio { get; set; }
    // 0x170000AB
    public ReturnType defaultTextMeshProTextContainerSize { get; set; }
    // 0x170000AC
    public FieldType defaultTextMeshProUITextContainerSize { get; set; }
    // 0x170000AD
    public FieldType autoSizeTextContainer { get; set; }
    // 0x170000AE
    public FieldType isTextObjectScaleStatic { get; set; }
    // 0x170000AF
    public ReturnType fallbackFontAssets { get; set; }
    // 0x170000B0
    public ReturnType matchMaterialPreset { get; set; }
    // 0x170000B1
    public ReturnType defaultSpriteAsset { get; set; }
    // 0x170000B2
    public ReturnType defaultSpriteAssetPath { get; set; }
    // 0x170000B3
    public ReturnType enableEmojiSupport { get; set; }
    // 0x170000B4
    public T missingCharacterSpriteUnicode { get; set; }
    // 0x170000B5
    public FieldType defaultColorGradientPresetsPath { get; set; }
    // 0x170000B6
    public FieldType defaultStyleSheet { get; set; }
    // 0x170000B7
    public FieldType styleSheetsResourcePath { get; set; }
    // 0x170000B8
    public T leadingCharacters { get; set; }
    // 0x170000B9
    public U followingCharacters { get; set; }
    // 0x170000BA
    public T linebreakingRules { get; set; }
    // 0x170000BB
    public T useModernHangulLineBreakingRules { get; set; }
    // 0x170000BC
    public T instance { get; set; }
  }
}

namespace TMPro
{
  // token 0x02000063
  public sealed interface ShaderUtilities
  {
    // 0x040002CF
    int ID_MainTex;
    // 0x040002D0
    int ID_FaceTex;
    // 0x040002D1
    int ID_FaceColor;
    // 0x040002D2
    int ID_FaceDilate;
    // 0x040002D3
    int ID_Shininess;
    // 0x040002D4
    int ID_UnderlayColor;
    // 0x040002D5
    int ID_UnderlayOffsetX;
    // 0x040002D6
    int ID_UnderlayOffsetY;
    // 0x040002D7
    int ID_UnderlayDilate;
    // 0x040002D8
    int ID_UnderlaySoftness;
    // 0x040002D9
    int ID_UnderlayOffset;
    // 0x040002DA
    int ID_UnderlayIsoPerimeter;
    // 0x040002DB
    int ID_WeightNormal;
    // 0x040002DC
    int ID_WeightBold;
    // 0x040002DD
    int ID_OutlineTex;
    // 0x040002DE
    int ID_OutlineWidth;
    // 0x040002DF
    int ID_OutlineSoftness;
    // 0x040002E0
    int ID_OutlineColor;
    // 0x040002E1
    int ID_Outline2Color;
    // 0x040002E2
    int ID_Outline2Width;
    // 0x040002E3
    int ID_Padding;
    // 0x040002E4
    int ID_GradientScale;
    // 0x040002E5
    int ID_ScaleX;
    // 0x040002E6
    int ID_ScaleY;
    // 0x040002E7
    int ID_PerspectiveFilter;
    // 0x040002E8
    int ID_Sharpness;
    // 0x040002E9
    int ID_TextureWidth;
    // 0x040002EA
    int ID_TextureHeight;
    // 0x040002EB
    int ID_BevelAmount;
    // 0x040002EC
    int ID_GlowColor;
    // 0x040002ED
    int ID_GlowOffset;
    // 0x040002EE
    int ID_GlowPower;
    // 0x040002EF
    int ID_GlowOuter;
    // 0x040002F0
    int ID_GlowInner;
    // 0x040002F1
    int ID_LightAngle;
    // 0x040002F2
    int ID_EnvMap;
    // 0x040002F3
    int ID_EnvMatrix;
    // 0x040002F4
    int ID_EnvMatrixRotation;
    // 0x040002F5
    int ID_MaskCoord;
    // 0x040002F6
    int ID_ClipRect;
    // 0x040002F7
    int ID_MaskSoftnessX;
    // 0x040002F8
    int ID_MaskSoftnessY;
    // 0x040002F9
    int ID_VertexOffsetX;
    // 0x040002FA
    int ID_VertexOffsetY;
    // 0x040002FB
    int ID_UseClipRect;
    // 0x040002FC
    int ID_StencilID;
    // 0x040002FD
    int ID_StencilOp;
    // 0x040002FE
    int ID_StencilComp;
    // 0x040002FF
    int ID_StencilReadMask;
    // 0x04000300
    int ID_StencilWriteMask;
    // 0x04000301
    int ID_ShaderFlags;
    // 0x04000302
    int ID_ScaleRatio_A;
    // 0x04000303
    int ID_ScaleRatio_B;
    // 0x04000304
    int ID_ScaleRatio_C;
    // 0x04000305
    string Keyword_Bevel;
    // 0x04000306
    string Keyword_Glow;
    // 0x04000307
    string Keyword_Underlay;
    // 0x04000308
    string Keyword_Ratios;
    // 0x04000309
    string Keyword_MASK_SOFT;
    // 0x0400030A
    string Keyword_MASK_HARD;
    // 0x0400030B
    string Keyword_MASK_TEX;
    // 0x0400030C
    string Keyword_Outline;
    // 0x0400030D
    string ShaderTag_ZTestMode;
    // 0x0400030E
    string ShaderTag_CullMode;
    // 0x0400030F
    float m_clamp;
    // 0x04000310
    bool isInitialized;
    // 0x04000311
    UnityEngine.Shader k_ShaderRef_MobileSDF;
    // 0x04000312
    UnityEngine.Shader k_ShaderRef_MobileBitmap;
    // 0x06000309  slot 65535  RVA 0x02BCDE5C
    internal static UnityEngine.Shader get_ShaderRef_MobileSDF();
    // 0x0600030A  slot 65535  RVA 0x02BCDF7C
    internal static UnityEngine.Shader get_ShaderRef_MobileBitmap();
    // 0x0600030B  slot 65535  RVA 0x02BCE09C
    private static void .cctor();
    // 0x0600030C  slot 65535  RVA 0x02BCE234
    public static void GetShaderPropertyIDs();
    // 0x0600030D  slot 65535  RVA 0x02BCED50
    public static void UpdateShaderRatios(UnityEngine.Material mat);
    // 0x0600030E  slot 65535  RVA 0x02BCF264
    public static UnityEngine.Vector4 GetFontExtent(UnityEngine.Material material);
    // 0x0600030F  slot 65535  RVA 0x02BCF26C
    public static bool IsMaskingEnabled(UnityEngine.Material material);
    // 0x06000310  slot 65535  RVA 0x02BCF434
    public static float GetPadding(UnityEngine.Material material, bool enableExtraPadding, bool isBold);
    // 0x06000311  slot 65535  RVA 0x02BCFC58
    public static float GetPadding(UnityEngine.Material[] materials, bool enableExtraPadding, bool isBold);
    // 0x170000BD
    public T ShaderRef_MobileSDF { get; set; }
    // 0x170000BE
    public T ShaderRef_MobileBitmap { get; set; }
  }
}

namespace TMPro
{
  // token 0x02000064
  public class TMP_Sprite : TMPro.TMP_TextElement_Legacy
  {
    // 0x04000313
    string name;
    // 0x04000314
    int hashCode;
    // 0x04000315
    int unicode;
    // 0x04000316
    UnityEngine.Vector2 pivot;
    // 0x04000317
    UnityEngine.Sprite sprite;
    // 0x06000312  slot 65535  RVA 0x0203ABA4
    public void .ctor();
  }
}

  // token 0x02000066
  private sealed class <DoSpriteAnimationInternal>d__7
  {
    // 0x0400031A
    int <>1__state;
    // 0x0400031B
    object <>2__current;
    // 0x0400031C
    TMPro.TMP_SpriteAnimator <>4__this;
    // 0x0400031D
    int start;
    // 0x0400031E
    int end;
    // 0x0400031F
    TMPro.TMP_SpriteAsset spriteAsset;
    // 0x04000320
    int currentCharacter;
    // 0x04000321
    int framerate;
    // 0x04000322
    int <currentFrame>5__2;
    // 0x04000323
    TMPro.TMP_CharacterInfo <charInfo>5__3;
    // 0x04000324
    int <materialIndex>5__4;
    // 0x04000325
    int <vertexIndex>5__5;
    // 0x04000326
    TMPro.TMP_MeshInfo <meshInfo>5__6;
    // 0x04000327
    float <baseSpriteScale>5__7;
    // 0x04000328
    float <elapsedTime>5__8;
    // 0x04000329
    float <targetTime>5__9;
    // 0x0600031A  slot 65535  RVA 0x04E17488
    public void .ctor(int <>1__state);
    // 0x0600031B  slot 5  RVA 0x04E174B4
    private virtual sealed void System.IDisposable.Dispose();
    // 0x0600031C  slot 6  RVA 0x04E174B8
    private virtual sealed bool MoveNext();
    // 0x0600031D  slot 4  RVA 0x04E17D8C
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x0600031E  slot 8  RVA 0x04E17D94
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x0600031F  slot 7  RVA 0x04E17DD4
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x170000BF
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x170000C0
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace TMPro
{
  // token 0x02000065
  public class TMP_SpriteAnimator : UnityEngine.MonoBehaviour
  {
    // 0x04000318
    System.Collections.Generic.Dictionary<int, bool> m_animations;
    // 0x04000319
    TMPro.TMP_Text m_TextComponent;
    // 0x06000313  slot 65535  RVA 0x0203ABAC
    private void Awake();
    // 0x06000314  slot 65535  RVA 0x0203AC00
    private void OnEnable();
    // 0x06000315  slot 65535  RVA 0x0203AC04
    private void OnDisable();
    // 0x06000316  slot 65535  RVA 0x0203AC08
    public void StopAllAnimations();
    // 0x06000317  slot 65535  RVA 0x0203AC68
    public void DoSpriteAnimation(int currentCharacter, TMPro.TMP_SpriteAsset spriteAsset, int start, int end, int framerate);
    // 0x06000318  slot 65535  RVA 0x0203AD54
    private System.Collections.IEnumerator DoSpriteAnimationInternal(int currentCharacter, TMPro.TMP_SpriteAsset spriteAsset, int start, int end, int framerate);
    // 0x06000319  slot 65535  RVA 0x0203ADF8
    public void .ctor();
  }
}

  // token 0x02000068
  private sealed class <>c
  {
    // 0x04000337
    <>c <>9;
    // 0x04000338
    System.Func<TMPro.TMP_SpriteGlyph, uint> <>9__40_0;
    // 0x04000339
    System.Func<TMPro.TMP_SpriteCharacter, uint> <>9__41_0;
    // 0x0600033B  slot 65535  RVA 0x04E17DDC
    private static void .cctor();
    // 0x0600033C  slot 65535  RVA 0x04E17E3C
    public void .ctor();
    // 0x0600033D  slot 65535  RVA 0x04E17E44
    internal uint <SortGlyphTable>b__40_0(TMPro.TMP_SpriteGlyph item);
    // 0x0600033E  slot 65535  RVA 0x04E17E60
    internal uint <SortCharacterTable>b__41_0(TMPro.TMP_SpriteCharacter c);
  }

namespace TMPro
{
  // token 0x02000067
  public class TMP_SpriteAsset : TMPro.TMP_Asset
  {
    // 0x0400032A
    System.Collections.Generic.Dictionary<int, int> m_NameLookup;
    // 0x0400032B
    System.Collections.Generic.Dictionary<uint, int> m_GlyphIndexLookup;
    // 0x0400032C
    string m_Version;
    // 0x0400032D
    UnityEngine.TextCore.FaceInfo m_FaceInfo;
    // 0x0400032E
    UnityEngine.Texture spriteSheet;
    // 0x0400032F
    System.Collections.Generic.List<TMPro.TMP_SpriteCharacter> m_SpriteCharacterTable;
    // 0x04000330
    System.Collections.Generic.Dictionary<uint, TMPro.TMP_SpriteCharacter> m_SpriteCharacterLookup;
    // 0x04000331
    System.Collections.Generic.List<TMPro.TMP_SpriteGlyph> m_SpriteGlyphTable;
    // 0x04000332
    System.Collections.Generic.Dictionary<uint, TMPro.TMP_SpriteGlyph> m_SpriteGlyphLookup;
    // 0x04000333
    System.Collections.Generic.List<TMPro.TMP_Sprite> spriteInfoList;
    // 0x04000334
    System.Collections.Generic.List<TMPro.TMP_SpriteAsset> fallbackSpriteAssets;
    // 0x04000335
    bool m_IsSpriteAssetLookupTablesDirty;
    // 0x04000336
    System.Collections.Generic.HashSet<int> k_searchedSpriteAssets;
    // 0x06000320  slot 65535  RVA 0x0203AE74
    public string get_version();
    // 0x06000321  slot 65535  RVA 0x0203AE7C
    internal void set_version(string value);
    // 0x06000322  slot 65535  RVA 0x0203AE84
    public UnityEngine.TextCore.FaceInfo get_faceInfo();
    // 0x06000323  slot 65535  RVA 0x0203AE94
    internal void set_faceInfo(UnityEngine.TextCore.FaceInfo value);
    // 0x06000324  slot 65535  RVA 0x0203AEB0
    public System.Collections.Generic.List<TMPro.TMP_SpriteCharacter> get_spriteCharacterTable();
    // 0x06000325  slot 65535  RVA 0x0203B414
    internal void set_spriteCharacterTable(System.Collections.Generic.List<TMPro.TMP_SpriteCharacter> value);
    // 0x06000326  slot 65535  RVA 0x0203B41C
    public System.Collections.Generic.Dictionary<uint, TMPro.TMP_SpriteCharacter> get_spriteCharacterLookupTable();
    // 0x06000327  slot 65535  RVA 0x0203B44C
    internal void set_spriteCharacterLookupTable(System.Collections.Generic.Dictionary<uint, TMPro.TMP_SpriteCharacter> value);
    // 0x06000328  slot 65535  RVA 0x0203B454
    public System.Collections.Generic.List<TMPro.TMP_SpriteGlyph> get_spriteGlyphTable();
    // 0x06000329  slot 65535  RVA 0x0203B45C
    internal void set_spriteGlyphTable(System.Collections.Generic.List<TMPro.TMP_SpriteGlyph> value);
    // 0x0600032A  slot 65535  RVA 0x0203B464
    private void Awake();
    // 0x0600032B  slot 65535  RVA 0x0203B9AC
    private UnityEngine.Material GetDefaultSpriteMaterial();
    // 0x0600032C  slot 65535  RVA 0x0203AEE0
    public void UpdateLookupTables();
    // 0x0600032D  slot 65535  RVA 0x0203BAA4
    public int GetSpriteIndexFromHashcode(int hashCode);
    // 0x0600032E  slot 65535  RVA 0x0203BB30
    public int GetSpriteIndexFromUnicode(uint unicode);
    // 0x0600032F  slot 65535  RVA 0x0203BBC8
    public int GetSpriteIndexFromName(string name);
    // 0x06000330  slot 65535  RVA 0x0203BC54
    public static TMPro.TMP_SpriteAsset SearchForSpriteByUnicode(TMPro.TMP_SpriteAsset spriteAsset, uint unicode, bool includeFallbacks, int spriteIndex);
    // 0x06000331  slot 65535  RVA 0x0203BE9C
    private static TMPro.TMP_SpriteAsset SearchForSpriteByUnicodeInternal(System.Collections.Generic.List<TMPro.TMP_SpriteAsset> spriteAssets, uint unicode, bool includeFallbacks, int spriteIndex);
    // 0x06000332  slot 65535  RVA 0x0203C04C
    private static TMPro.TMP_SpriteAsset SearchForSpriteByUnicodeInternal(TMPro.TMP_SpriteAsset spriteAsset, uint unicode, bool includeFallbacks, int spriteIndex);
    // 0x06000333  slot 65535  RVA 0x0203C10C
    public static TMPro.TMP_SpriteAsset SearchForSpriteByHashCode(TMPro.TMP_SpriteAsset spriteAsset, int hashCode, bool includeFallbacks, int spriteIndex);
    // 0x06000334  slot 65535  RVA 0x0203C44C
    private static TMPro.TMP_SpriteAsset SearchForSpriteByHashCodeInternal(System.Collections.Generic.List<TMPro.TMP_SpriteAsset> spriteAssets, int hashCode, bool searchFallbacks, int spriteIndex);
    // 0x06000335  slot 65535  RVA 0x0203C5FC
    private static TMPro.TMP_SpriteAsset SearchForSpriteByHashCodeInternal(TMPro.TMP_SpriteAsset spriteAsset, int hashCode, bool searchFallbacks, int spriteIndex);
    // 0x06000336  slot 65535  RVA 0x0203C6BC
    public void SortGlyphTable();
    // 0x06000337  slot 65535  RVA 0x0203C81C
    internal void SortCharacterTable();
    // 0x06000338  slot 65535  RVA 0x0203C980
    internal void SortGlyphAndCharacterTables();
    // 0x06000339  slot 65535  RVA 0x0203B4F8
    private void UpgradeSpriteAsset();
    // 0x0600033A  slot 65535  RVA 0x0203CA68
    public void .ctor();
    // 0x170000C1
    public T version { get; set; }
    // 0x170000C2
    public T faceInfo { get; set; }
    // 0x170000C3
    public T spriteCharacterTable { get; set; }
    // 0x170000C4
    public T spriteCharacterLookupTable { get; set; }
    // 0x170000C5
    public T spriteGlyphTable { get; set; }
  }
}

namespace TMPro
{
  // token 0x02000069
  public class TMP_SpriteCharacter : TMPro.TMP_TextElement
  {
    // 0x0400033A
    string m_Name;
    // 0x0400033B
    int m_HashCode;
    // 0x0600033F  slot 65535  RVA 0x0203CB20
    public string get_name();
    // 0x06000340  slot 65535  RVA 0x0203C9D8
    public void set_name(string value);
    // 0x06000341  slot 65535  RVA 0x0203CB28
    public int get_hashCode();
    // 0x06000342  slot 65535  RVA 0x0203C9AC
    public void .ctor();
    // 0x06000343  slot 65535  RVA 0x0203CB30
    public void .ctor(uint unicode, TMPro.TMP_SpriteGlyph glyph);
    // 0x06000344  slot 65535  RVA 0x0203CB90
    public void .ctor(uint unicode, TMPro.TMP_SpriteAsset spriteAsset, TMPro.TMP_SpriteGlyph glyph);
    // 0x06000345  slot 65535  RVA 0x0203CBF4
    internal void .ctor(uint unicode, uint glyphIndex);
    // 0x170000C6
    public T name { get; set; }
    // 0x170000C7
    public T hashCode { get; set; }
  }
}

namespace TMPro
{
  // token 0x0200006A
  public class TMP_SpriteGlyph : UnityEngine.TextCore.Glyph
  {
    // 0x0400033C
    UnityEngine.Sprite sprite;
    // 0x06000346  slot 65535  RVA 0x0203C9A4
    public void .ctor();
    // 0x06000347  slot 65535  RVA 0x0203CC40
    public void .ctor(uint index, UnityEngine.TextCore.GlyphMetrics metrics, UnityEngine.TextCore.GlyphRect glyphRect, float scale, int atlasIndex);
    // 0x06000348  slot 65535  RVA 0x0203CD00
    public void .ctor(uint index, UnityEngine.TextCore.GlyphMetrics metrics, UnityEngine.TextCore.GlyphRect glyphRect, float scale, int atlasIndex, UnityEngine.Sprite sprite);
  }
}

namespace TMPro
{
  // token 0x0200006B
  public class TMP_Style
  {
    // 0x0400033D
    TMPro.TMP_Style k_NormalStyle;
    // 0x0400033E
    string m_Name;
    // 0x0400033F
    int m_HashCode;
    // 0x04000340
    string m_OpeningDefinition;
    // 0x04000341
    string m_ClosingDefinition;
    // 0x04000342
    int[] m_OpeningTagArray;
    // 0x04000343
    int[] m_ClosingTagArray;
    // 0x04000344
    uint[] m_OpeningTagUnicodeArray;
    // 0x04000345
    uint[] m_ClosingTagUnicodeArray;
    // 0x06000349  slot 65535  RVA 0x0203CDD0
    public static TMPro.TMP_Style get_NormalStyle();
    // 0x0600034A  slot 65535  RVA 0x0203CF30
    public string get_name();
    // 0x0600034B  slot 65535  RVA 0x0203CF38
    public void set_name(string value);
    // 0x0600034C  slot 65535  RVA 0x0203CF74
    public int get_hashCode();
    // 0x0600034D  slot 65535  RVA 0x0203CF7C
    public void set_hashCode(int value);
    // 0x0600034E  slot 65535  RVA 0x0203CF90
    public string get_styleOpeningDefinition();
    // 0x0600034F  slot 65535  RVA 0x0203CF98
    public string get_styleClosingDefinition();
    // 0x06000350  slot 65535  RVA 0x0203CFA0
    public int[] get_styleOpeningTagArray();
    // 0x06000351  slot 65535  RVA 0x0203CFA8
    public int[] get_styleClosingTagArray();
    // 0x06000352  slot 65535  RVA 0x0203CE90
    internal void .ctor(string styleName, string styleOpeningDefinition, string styleClosingDefinition);
    // 0x06000353  slot 65535  RVA 0x0203CFB0
    public void RefreshStyle();
    // 0x170000C8
    public T NormalStyle { get; set; }
    // 0x170000C9
    public T name { get; set; }
    // 0x170000CA
    public T hashCode { get; set; }
    // 0x170000CB
    public T styleOpeningDefinition { get; set; }
    // 0x170000CC
    public T styleClosingDefinition { get; set; }
    // 0x170000CD
    public T styleOpeningTagArray { get; set; }
    // 0x170000CE
    public T styleClosingTagArray { get; set; }
  }
}

namespace TMPro
{
  // token 0x0200006C
  public class TMP_StyleSheet : UnityEngine.ScriptableObject
  {
    // 0x04000346
    System.Collections.Generic.List<TMPro.TMP_Style> m_StyleList;
    // 0x04000347
    System.Collections.Generic.Dictionary<int, TMPro.TMP_Style> m_StyleLookupDictionary;
    // 0x06000354  slot 65535  RVA 0x0203D1D8
    internal System.Collections.Generic.List<TMPro.TMP_Style> get_styles();
    // 0x06000355  slot 65535  RVA 0x0203D1E0
    private void Reset();
    // 0x06000356  slot 65535  RVA 0x0203D4E0
    public TMPro.TMP_Style GetStyle(int hashCode);
    // 0x06000357  slot 65535  RVA 0x0203D56C
    public TMPro.TMP_Style GetStyle(string name);
    // 0x06000358  slot 65535  RVA 0x0203D634
    public void RefreshStyles();
    // 0x06000359  slot 65535  RVA 0x0203D1E4
    private void LoadStyleDictionaryInternal();
    // 0x0600035A  slot 65535  RVA 0x0203D638
    public void .ctor();
    // 0x170000CF
    public T styles { get; set; }
  }
}

namespace TMPro
{
  // token 0x0200006D
  public class TMP_SubMesh : UnityEngine.MonoBehaviour
  {
    // 0x04000348
    TMPro.TMP_FontAsset m_fontAsset;
    // 0x04000349
    TMPro.TMP_SpriteAsset m_spriteAsset;
    // 0x0400034A
    UnityEngine.Material m_material;
    // 0x0400034B
    UnityEngine.Material m_sharedMaterial;
    // 0x0400034C
    UnityEngine.Material m_fallbackMaterial;
    // 0x0400034D
    UnityEngine.Material m_fallbackSourceMaterial;
    // 0x0400034E
    bool m_isDefaultMaterial;
    // 0x0400034F
    float m_padding;
    // 0x04000350
    UnityEngine.Renderer m_renderer;
    // 0x04000351
    UnityEngine.MeshFilter m_meshFilter;
    // 0x04000352
    UnityEngine.Mesh m_mesh;
    // 0x04000353
    TMPro.TextMeshPro m_TextComponent;
    // 0x04000354
    bool m_isRegisteredForEvents;
    // 0x0600035B  slot 65535  RVA 0x0203D6B4
    public TMPro.TMP_FontAsset get_fontAsset();
    // 0x0600035C  slot 65535  RVA 0x0203D6BC
    public void set_fontAsset(TMPro.TMP_FontAsset value);
    // 0x0600035D  slot 65535  RVA 0x0203D6C4
    public TMPro.TMP_SpriteAsset get_spriteAsset();
    // 0x0600035E  slot 65535  RVA 0x0203D6CC
    public void set_spriteAsset(TMPro.TMP_SpriteAsset value);
    // 0x0600035F  slot 65535  RVA 0x0203D6D4
    public UnityEngine.Material get_material();
    // 0x06000360  slot 65535  RVA 0x0203D818
    public void set_material(UnityEngine.Material value);
    // 0x06000361  slot 65535  RVA 0x0203DA04
    public UnityEngine.Material get_sharedMaterial();
    // 0x06000362  slot 65535  RVA 0x0203DA0C
    public void set_sharedMaterial(UnityEngine.Material value);
    // 0x06000363  slot 65535  RVA 0x0203DA64
    public UnityEngine.Material get_fallbackMaterial();
    // 0x06000364  slot 65535  RVA 0x0203DA6C
    public void set_fallbackMaterial(UnityEngine.Material value);
    // 0x06000365  slot 65535  RVA 0x0203DBE0
    public UnityEngine.Material get_fallbackSourceMaterial();
    // 0x06000366  slot 65535  RVA 0x0203DBE8
    public void set_fallbackSourceMaterial(UnityEngine.Material value);
    // 0x06000367  slot 65535  RVA 0x0203DBF0
    public bool get_isDefaultMaterial();
    // 0x06000368  slot 65535  RVA 0x0203DBF8
    public void set_isDefaultMaterial(bool value);
    // 0x06000369  slot 65535  RVA 0x0203DC04
    public float get_padding();
    // 0x0600036A  slot 65535  RVA 0x0203DC0C
    public void set_padding(float value);
    // 0x0600036B  slot 65535  RVA 0x0203DC14
    public UnityEngine.Renderer get_renderer();
    // 0x0600036C  slot 65535  RVA 0x0203DCB4
    public UnityEngine.MeshFilter get_meshFilter();
    // 0x0600036D  slot 65535  RVA 0x0203DDCC
    public UnityEngine.Mesh get_mesh();
    // 0x0600036E  slot 65535  RVA 0x0203DE88
    public void set_mesh(UnityEngine.Mesh value);
    // 0x0600036F  slot 65535  RVA 0x0203DE90
    public TMPro.TMP_Text get_textComponent();
    // 0x06000370  slot 65535  RVA 0x0203DF30
    public static TMPro.TMP_SubMesh AddSubTextObject(TMPro.TextMeshPro textComponent, TMPro.MaterialReference materialReference);
    // 0x06000371  slot 65535  RVA 0x0203E284
    private void OnEnable();
    // 0x06000372  slot 65535  RVA 0x0203E3E0
    private void OnDisable();
    // 0x06000373  slot 65535  RVA 0x0203E4AC
    private void OnDestroy();
    // 0x06000374  slot 65535  RVA 0x0203E674
    public void DestroySelf();
    // 0x06000375  slot 65535  RVA 0x0203D6DC
    private UnityEngine.Material GetMaterial(UnityEngine.Material mat);
    // 0x06000376  slot 65535  RVA 0x0203E6F0
    private UnityEngine.Material CreateMaterialInstance(UnityEngine.Material source);
    // 0x06000377  slot 65535  RVA 0x0203E7B4
    private UnityEngine.Material GetSharedMaterial();
    // 0x06000378  slot 65535  RVA 0x0203DA38
    private void SetSharedMaterial(UnityEngine.Material mat);
    // 0x06000379  slot 65535  RVA 0x0203D89C
    public float GetPaddingForMaterial();
    // 0x0600037A  slot 65535  RVA 0x0203E864
    public void UpdateMeshPadding(bool isExtraPadding, bool isUsingBold);
    // 0x0600037B  slot 65535  RVA 0x0203D930
    public void SetVerticesDirty();
    // 0x0600037C  slot 65535  RVA 0x0203DA00
    public void SetMaterialDirty();
    // 0x0600037D  slot 65535  RVA 0x0203E8EC
    protected void UpdateMaterial();
    // 0x0600037E  slot 65535  RVA 0x0203EA8C
    public void .ctor();
    // 0x170000D0
    public T fontAsset { get; set; }
    // 0x170000D1
    public T spriteAsset { get; set; }
    // 0x170000D2
    public T material { get; set; }
    // 0x170000D3
    public T sharedMaterial { get; set; }
    // 0x170000D4
    public T fallbackMaterial { get; set; }
    // 0x170000D5
    public T fallbackSourceMaterial { get; set; }
    // 0x170000D6
    public TProcessor isDefaultMaterial { get; set; }
    // 0x170000D7
    public FieldType padding { get; set; }
    // 0x170000D8
    public ReturnType renderer { get; set; }
    // 0x170000D9
    public FieldType meshFilter { get; set; }
    // 0x170000DA
    public FieldType mesh { get; set; }
    // 0x170000DB
    public FieldType textComponent { get; set; }
  }
}

namespace TMPro
{
  // token 0x0200006E
  public class TMP_SubMeshUI : UnityEngine.UI.MaskableGraphic
  {
    // 0x04000355
    TMPro.TMP_FontAsset m_fontAsset;
    // 0x04000356
    TMPro.TMP_SpriteAsset m_spriteAsset;
    // 0x04000357
    UnityEngine.Material m_material;
    // 0x04000358
    UnityEngine.Material m_sharedMaterial;
    // 0x04000359
    UnityEngine.Material m_fallbackMaterial;
    // 0x0400035A
    UnityEngine.Material m_fallbackSourceMaterial;
    // 0x0400035B
    bool m_isDefaultMaterial;
    // 0x0400035C
    float m_padding;
    // 0x0400035D
    UnityEngine.Mesh m_mesh;
    // 0x0400035E
    TMPro.TextMeshProUGUI m_TextComponent;
    // 0x0400035F
    bool m_isRegisteredForEvents;
    // 0x04000360
    bool m_materialDirty;
    // 0x04000361
    int m_materialReferenceIndex;
    // 0x04000362
    UnityEngine.Transform m_RootCanvasTransform;
    // 0x0600037F  slot 65535  RVA 0x0203EA94
    public TMPro.TMP_FontAsset get_fontAsset();
    // 0x06000380  slot 65535  RVA 0x0203EA9C
    public void set_fontAsset(TMPro.TMP_FontAsset value);
    // 0x06000381  slot 65535  RVA 0x0203EAA4
    public TMPro.TMP_SpriteAsset get_spriteAsset();
    // 0x06000382  slot 65535  RVA 0x0203EAAC
    public void set_spriteAsset(TMPro.TMP_SpriteAsset value);
    // 0x06000383  slot 35  RVA 0x0203EAB4
    public virtual UnityEngine.Texture get_mainTexture();
    // 0x06000384  slot 32  RVA 0x0203EB84
    public virtual UnityEngine.Material get_material();
    // 0x06000385  slot 33  RVA 0x0203EC8C
    public virtual void set_material(UnityEngine.Material value);
    // 0x06000386  slot 65535  RVA 0x0203EE14
    public UnityEngine.Material get_sharedMaterial();
    // 0x06000387  slot 65535  RVA 0x0203EE1C
    public void set_sharedMaterial(UnityEngine.Material value);
    // 0x06000388  slot 65535  RVA 0x0203EE94
    public UnityEngine.Material get_fallbackMaterial();
    // 0x06000389  slot 65535  RVA 0x0203EE9C
    public void set_fallbackMaterial(UnityEngine.Material value);
    // 0x0600038A  slot 65535  RVA 0x0203F020
    public UnityEngine.Material get_fallbackSourceMaterial();
    // 0x0600038B  slot 65535  RVA 0x0203F028
    public void set_fallbackSourceMaterial(UnityEngine.Material value);
    // 0x0600038C  slot 34  RVA 0x0203F030
    public virtual UnityEngine.Material get_materialForRendering();
    // 0x0600038D  slot 65535  RVA 0x0203F09C
    public bool get_isDefaultMaterial();
    // 0x0600038E  slot 65535  RVA 0x0203F0A4
    public void set_isDefaultMaterial(bool value);
    // 0x0600038F  slot 65535  RVA 0x0203F0B0
    public float get_padding();
    // 0x06000390  slot 65535  RVA 0x0203F0B8
    public void set_padding(float value);
    // 0x06000391  slot 65535  RVA 0x0203F0C0
    public UnityEngine.Mesh get_mesh();
    // 0x06000392  slot 65535  RVA 0x0203F17C
    public void set_mesh(UnityEngine.Mesh value);
    // 0x06000393  slot 65535  RVA 0x0203F184
    public TMPro.TMP_Text get_textComponent();
    // 0x06000394  slot 65535  RVA 0x0203F224
    public static TMPro.TMP_SubMeshUI AddSubTextObject(TMPro.TextMeshProUGUI textComponent, TMPro.MaterialReference materialReference);
    // 0x06000395  slot 5  RVA 0x0203F6B4
    protected virtual void OnEnable();
    // 0x06000396  slot 7  RVA 0x0203F730
    protected virtual void OnDisable();
    // 0x06000397  slot 8  RVA 0x0203F7F0
    protected virtual void OnDestroy();
    // 0x06000398  slot 12  RVA 0x0203F9FC
    protected virtual void OnTransformParentChanged();
    // 0x06000399  slot 58  RVA 0x0203FA60
    public virtual UnityEngine.Material GetModifiedMaterial(UnityEngine.Material baseMaterial);
    // 0x0600039A  slot 65535  RVA 0x0203ED80
    public float GetPaddingForMaterial();
    // 0x0600039B  slot 65535  RVA 0x0203FB74
    public float GetPaddingForMaterial(UnityEngine.Material mat);
    // 0x0600039C  slot 65535  RVA 0x0203FC08
    public void UpdateMeshPadding(bool isExtraPadding, bool isUsingBold);
    // 0x0600039D  slot 26  RVA 0x0203FC90
    public virtual void SetAllDirty();
    // 0x0600039E  slot 28  RVA 0x0203FC94
    public virtual void SetVerticesDirty();
    // 0x0600039F  slot 27  RVA 0x0203FD68
    public virtual void SetLayoutDirty();
    // 0x060003A0  slot 29  RVA 0x0203FD6C
    public virtual void SetMaterialDirty();
    // 0x060003A1  slot 65535  RVA 0x0203FDB8
    public void SetPivotDirty();
    // 0x060003A2  slot 65535  RVA 0x0203FE2C
    private UnityEngine.Transform GetRootCanvasTransform();
    // 0x060003A3  slot 59  RVA 0x0203FED8
    public virtual void Cull(UnityEngine.Rect clipRect, bool validRect);
    // 0x060003A4  slot 41  RVA 0x0203FEDC
    protected virtual void UpdateGeometry();
    // 0x060003A5  slot 37  RVA 0x0203FEE0
    public virtual void Rebuild(UnityEngine.UI.CanvasUpdate update);
    // 0x060003A6  slot 65535  RVA 0x0203FF24
    public void RefreshMaterial();
    // 0x060003A7  slot 40  RVA 0x0203FF34
    protected virtual void UpdateMaterial();
    // 0x060003A8  slot 63  RVA 0x020400DC
    public virtual void RecalculateClipping();
    // 0x060003A9  slot 65535  RVA 0x020400E4
    private UnityEngine.Material GetMaterial();
    // 0x060003AA  slot 65535  RVA 0x0203EB8C
    private UnityEngine.Material GetMaterial(UnityEngine.Material mat);
    // 0x060003AB  slot 65535  RVA 0x020400EC
    private UnityEngine.Material CreateMaterialInstance(UnityEngine.Material source);
    // 0x060003AC  slot 65535  RVA 0x020401B0
    private UnityEngine.Material GetSharedMaterial();
    // 0x060003AD  slot 65535  RVA 0x0203EE58
    private void SetSharedMaterial(UnityEngine.Material mat);
    // 0x060003AE  slot 65535  RVA 0x020401D4
    public void .ctor();
    // 0x170000DC
    public T fontAsset { get; set; }
    // 0x170000DD
    public T spriteAsset { get; set; }
    // 0x170000DE
    public T mainTexture { get; set; }
    // 0x170000DF
    public T material { get; set; }
    // 0x170000E0
    public T sharedMaterial { get; set; }
    // 0x170000E1
    public T fallbackMaterial { get; set; }
    // 0x170000E2
    public T fallbackSourceMaterial { get; set; }
    // 0x170000E3
    public ArrayType materialForRendering { get; set; }
    // 0x170000E4
    public FieldType isDefaultMaterial { get; set; }
    // 0x170000E5
    public ReturnType padding { get; set; }
    // 0x170000E6
    public FieldType mesh { get; set; }
    // 0x170000E7
    public FieldType textComponent { get; set; }
  }
}

namespace TMPro
{
  // token 0x0200006F
  public interface ITextElement
  {
    // 0x060003AF  slot 0  no body
    public virtual UnityEngine.Material get_sharedMaterial();
    // 0x060003B0  slot 1  no body
    public virtual void Rebuild(UnityEngine.UI.CanvasUpdate update);
    // 0x060003B1  slot 2  no body
    public virtual int GetInstanceID();
    // 0x170000E8
    public T sharedMaterial { get; set; }
  }
}

namespace TMPro
{
  // token 0x02000070
  public sealed enum TextAlignmentOptions
  {
    // 0x04000363
    int value__;
    // 0x04000364
    TMPro.TextAlignmentOptions TopLeft;
    // 0x04000365
    TMPro.TextAlignmentOptions Top;
    // 0x04000366
    TMPro.TextAlignmentOptions TopRight;
    // 0x04000367
    TMPro.TextAlignmentOptions TopJustified;
    // 0x04000368
    TMPro.TextAlignmentOptions TopFlush;
    // 0x04000369
    TMPro.TextAlignmentOptions TopGeoAligned;
    // 0x0400036A
    TMPro.TextAlignmentOptions Left;
    // 0x0400036B
    TMPro.TextAlignmentOptions Center;
    // 0x0400036C
    TMPro.TextAlignmentOptions Right;
    // 0x0400036D
    TMPro.TextAlignmentOptions Justified;
    // 0x0400036E
    TMPro.TextAlignmentOptions Flush;
    // 0x0400036F
    TMPro.TextAlignmentOptions CenterGeoAligned;
    // 0x04000370
    TMPro.TextAlignmentOptions BottomLeft;
    // 0x04000371
    TMPro.TextAlignmentOptions Bottom;
    // 0x04000372
    TMPro.TextAlignmentOptions BottomRight;
    // 0x04000373
    TMPro.TextAlignmentOptions BottomJustified;
    // 0x04000374
    TMPro.TextAlignmentOptions BottomFlush;
    // 0x04000375
    TMPro.TextAlignmentOptions BottomGeoAligned;
    // 0x04000376
    TMPro.TextAlignmentOptions BaselineLeft;
    // 0x04000377
    TMPro.TextAlignmentOptions Baseline;
    // 0x04000378
    TMPro.TextAlignmentOptions BaselineRight;
    // 0x04000379
    TMPro.TextAlignmentOptions BaselineJustified;
    // 0x0400037A
    TMPro.TextAlignmentOptions BaselineFlush;
    // 0x0400037B
    TMPro.TextAlignmentOptions BaselineGeoAligned;
    // 0x0400037C
    TMPro.TextAlignmentOptions MidlineLeft;
    // 0x0400037D
    TMPro.TextAlignmentOptions Midline;
    // 0x0400037E
    TMPro.TextAlignmentOptions MidlineRight;
    // 0x0400037F
    TMPro.TextAlignmentOptions MidlineJustified;
    // 0x04000380
    TMPro.TextAlignmentOptions MidlineFlush;
    // 0x04000381
    TMPro.TextAlignmentOptions MidlineGeoAligned;
    // 0x04000382
    TMPro.TextAlignmentOptions CaplineLeft;
    // 0x04000383
    TMPro.TextAlignmentOptions Capline;
    // 0x04000384
    TMPro.TextAlignmentOptions CaplineRight;
    // 0x04000385
    TMPro.TextAlignmentOptions CaplineJustified;
    // 0x04000386
    TMPro.TextAlignmentOptions CaplineFlush;
    // 0x04000387
    TMPro.TextAlignmentOptions CaplineGeoAligned;
    // 0x04000388
    TMPro.TextAlignmentOptions Converted;
  }
}

namespace TMPro
{
  // token 0x02000071
  public sealed enum HorizontalAlignmentOptions
  {
    // 0x04000389
    int value__;
    // 0x0400038A
    TMPro.HorizontalAlignmentOptions Left;
    // 0x0400038B
    TMPro.HorizontalAlignmentOptions Center;
    // 0x0400038C
    TMPro.HorizontalAlignmentOptions Right;
    // 0x0400038D
    TMPro.HorizontalAlignmentOptions Justified;
    // 0x0400038E
    TMPro.HorizontalAlignmentOptions Flush;
    // 0x0400038F
    TMPro.HorizontalAlignmentOptions Geometry;
  }
}

namespace TMPro
{
  // token 0x02000072
  public sealed enum VerticalAlignmentOptions
  {
    // 0x04000390
    int value__;
    // 0x04000391
    TMPro.VerticalAlignmentOptions Top;
    // 0x04000392
    TMPro.VerticalAlignmentOptions Middle;
    // 0x04000393
    TMPro.VerticalAlignmentOptions Bottom;
    // 0x04000394
    TMPro.VerticalAlignmentOptions Baseline;
    // 0x04000395
    TMPro.VerticalAlignmentOptions Geometry;
    // 0x04000396
    TMPro.VerticalAlignmentOptions Capline;
  }
}

namespace TMPro
{
  // token 0x02000073
  public sealed enum TextRenderFlags
  {
    // 0x04000397
    int value__;
    // 0x04000398
    TMPro.TextRenderFlags DontRender;
    // 0x04000399
    TMPro.TextRenderFlags Render;
  }
}

namespace TMPro
{
  // token 0x02000074
  public sealed enum TMP_TextElementType
  {
    // 0x0400039A
    int value__;
    // 0x0400039B
    TMPro.TMP_TextElementType Character;
    // 0x0400039C
    TMPro.TMP_TextElementType Sprite;
  }
}

namespace TMPro
{
  // token 0x02000075
  public sealed enum MaskingTypes
  {
    // 0x0400039D
    int value__;
    // 0x0400039E
    TMPro.MaskingTypes MaskOff;
    // 0x0400039F
    TMPro.MaskingTypes MaskHard;
    // 0x040003A0
    TMPro.MaskingTypes MaskSoft;
  }
}

namespace TMPro
{
  // token 0x02000076
  public sealed enum TextOverflowModes
  {
    // 0x040003A1
    int value__;
    // 0x040003A2
    TMPro.TextOverflowModes Overflow;
    // 0x040003A3
    TMPro.TextOverflowModes Ellipsis;
    // 0x040003A4
    TMPro.TextOverflowModes Masking;
    // 0x040003A5
    TMPro.TextOverflowModes Truncate;
    // 0x040003A6
    TMPro.TextOverflowModes ScrollRect;
    // 0x040003A7
    TMPro.TextOverflowModes Page;
    // 0x040003A8
    TMPro.TextOverflowModes Linked;
  }
}

namespace TMPro
{
  // token 0x02000077
  public sealed enum MaskingOffsetMode
  {
    // 0x040003A9
    int value__;
    // 0x040003AA
    TMPro.MaskingOffsetMode Percentage;
    // 0x040003AB
    TMPro.MaskingOffsetMode Pixel;
  }
}

namespace TMPro
{
  // token 0x02000078
  public sealed enum TextureMappingOptions
  {
    // 0x040003AC
    int value__;
    // 0x040003AD
    TMPro.TextureMappingOptions Character;
    // 0x040003AE
    TMPro.TextureMappingOptions Line;
    // 0x040003AF
    TMPro.TextureMappingOptions Paragraph;
    // 0x040003B0
    TMPro.TextureMappingOptions MatchAspect;
  }
}

namespace TMPro
{
  // token 0x02000079
  public sealed enum FontStyles
  {
    // 0x040003B1
    int value__;
    // 0x040003B2
    TMPro.FontStyles Normal;
    // 0x040003B3
    TMPro.FontStyles Bold;
    // 0x040003B4
    TMPro.FontStyles Italic;
    // 0x040003B5
    TMPro.FontStyles Underline;
    // 0x040003B6
    TMPro.FontStyles LowerCase;
    // 0x040003B7
    TMPro.FontStyles UpperCase;
    // 0x040003B8
    TMPro.FontStyles SmallCaps;
    // 0x040003B9
    TMPro.FontStyles Strikethrough;
    // 0x040003BA
    TMPro.FontStyles Superscript;
    // 0x040003BB
    TMPro.FontStyles Subscript;
    // 0x040003BC
    TMPro.FontStyles Highlight;
  }
}

namespace TMPro
{
  // token 0x0200007A
  public sealed enum FontWeight
  {
    // 0x040003BD
    int value__;
    // 0x040003BE
    TMPro.FontWeight Thin;
    // 0x040003BF
    TMPro.FontWeight ExtraLight;
    // 0x040003C0
    TMPro.FontWeight Light;
    // 0x040003C1
    TMPro.FontWeight Regular;
    // 0x040003C2
    TMPro.FontWeight Medium;
    // 0x040003C3
    TMPro.FontWeight SemiBold;
    // 0x040003C4
    TMPro.FontWeight Bold;
    // 0x040003C5
    TMPro.FontWeight Heavy;
    // 0x040003C6
    TMPro.FontWeight Black;
  }
}

  // token 0x0200007C
  protected sealed struct CharacterSubstitution
  {
    // 0x040004AC
    int index;
    // 0x040004AD
    uint unicode;
    // 0x060004DE  slot 65535  RVA 0x04E17EE4
    public void .ctor(int index, uint unicode);
  }

  // token 0x0200007D
  internal sealed enum TextInputSources
  {
    // 0x040004AE
    int value__;
    // 0x040004AF
    TextInputSources TextInputBox;
    // 0x040004B0
    TextInputSources SetText;
    // 0x040004B1
    TextInputSources SetTextArray;
    // 0x040004B2
    TextInputSources TextString;
  }

  // token 0x0200007E
  internal sealed struct UnicodeChar
  {
    // 0x040004B3
    int unicode;
    // 0x040004B4
    int stringIndex;
    // 0x040004B5
    int length;
  }

  // token 0x0200007F
  protected sealed struct SpecialCharacter
  {
    // 0x040004B6
    TMPro.TMP_Character character;
    // 0x040004B7
    TMPro.TMP_FontAsset fontAsset;
    // 0x040004B8
    UnityEngine.Material material;
    // 0x040004B9
    int materialIndex;
    // 0x060004DF  slot 65535  RVA 0x04E17EEC
    public void .ctor(TMPro.TMP_Character character, int materialIndex);
  }

  // token 0x02000080
  private sealed struct TextBackingContainer
  {
    // 0x040004BA
    uint[] m_Array;
    // 0x040004BB
    int m_Count;
    // 0x060004E0  slot 65535  RVA 0x04E17FE4
    public int get_Capacity();
    // 0x060004E1  slot 65535  RVA 0x04E18000
    public int get_Count();
    // 0x060004E2  slot 65535  RVA 0x04E18008
    public void set_Count(int value);
    // 0x060004E3  slot 65535  RVA 0x04E18010
    public uint get_Item(int index);
    // 0x060004E4  slot 65535  RVA 0x04E1804C
    public void set_Item(int index, uint value);
    // 0x060004E5  slot 65535  RVA 0x04E18128
    public void .ctor(int size);
    // 0x060004E6  slot 65535  RVA 0x04E180C0
    public void Resize(int size);
    // 0x17000143
    public T Capacity { get; set; }
    // 0x17000144
    public T Count { get; set; }
    // 0x17000145
    public T Item { get; set; }
  }

  // token 0x02000081
  private sealed class <>c
  {
    // 0x040004BC
    <>c <>9;
    // 0x040004BD
    System.Action<TMPro.TMP_TextInfo> <>9__622_0;
    // 0x060004E7  slot 65535  RVA 0x04E17E78
    private static void .cctor();
    // 0x060004E8  slot 65535  RVA 0x04E17ED8
    public void .ctor();
    // 0x060004E9  slot 65535  RVA 0x04E17EE0
    internal void <.ctor>b__622_0(TMPro.TMP_TextInfo <p0>);
  }

namespace TMPro
{
  // token 0x0200007B
  public interface TMP_Text : UnityEngine.UI.MaskableGraphic
  {
    // 0x040003C7
    string m_text;
    // 0x040003C8
    bool m_IsTextBackingStringDirty;
    // 0x040003C9
    TMPro.ITextPreprocessor m_TextPreprocessor;
    // 0x040003CA
    bool m_isRightToLeft;
    // 0x040003CB
    TMPro.TMP_FontAsset m_fontAsset;
    // 0x040003CC
    TMPro.TMP_FontAsset m_currentFontAsset;
    // 0x040003CD
    bool m_isSDFShader;
    // 0x040003CE
    UnityEngine.Material m_sharedMaterial;
    // 0x040003CF
    UnityEngine.Material m_currentMaterial;
    // 0x040003D0
    TMPro.MaterialReference[] m_materialReferences;
    // 0x040003D1
    System.Collections.Generic.Dictionary<int, int> m_materialReferenceIndexLookup;
    // 0x040003D2
    TMPro.TMP_TextProcessingStack<TMPro.MaterialReference> m_materialReferenceStack;
    // 0x040003D3
    int m_currentMaterialIndex;
    // 0x040003D4
    UnityEngine.Material[] m_fontSharedMaterials;
    // 0x040003D5
    UnityEngine.Material m_fontMaterial;
    // 0x040003D6
    UnityEngine.Material[] m_fontMaterials;
    // 0x040003D7
    bool m_isMaterialDirty;
    // 0x040003D8
    UnityEngine.Color32 m_fontColor32;
    // 0x040003D9
    UnityEngine.Color m_fontColor;
    // 0x040003DA
    UnityEngine.Color32 s_colorWhite;
    // 0x040003DB
    UnityEngine.Color32 m_underlineColor;
    // 0x040003DC
    UnityEngine.Color32 m_strikethroughColor;
    // 0x040003DD
    bool m_enableVertexGradient;
    // 0x040003DE
    TMPro.ColorMode m_colorMode;
    // 0x040003DF
    TMPro.VertexGradient m_fontColorGradient;
    // 0x040003E0
    TMPro.TMP_ColorGradient m_fontColorGradientPreset;
    // 0x040003E1
    TMPro.TMP_SpriteAsset m_spriteAsset;
    // 0x040003E2
    bool m_tintAllSprites;
    // 0x040003E3
    bool m_tintSprite;
    // 0x040003E4
    UnityEngine.Color32 m_spriteColor;
    // 0x040003E5
    TMPro.TMP_StyleSheet m_StyleSheet;
    // 0x040003E6
    TMPro.TMP_Style m_TextStyle;
    // 0x040003E7
    int m_TextStyleHashCode;
    // 0x040003E8
    bool m_overrideHtmlColors;
    // 0x040003E9
    UnityEngine.Color32 m_faceColor;
    // 0x040003EA
    UnityEngine.Color32 m_outlineColor;
    // 0x040003EB
    float m_outlineWidth;
    // 0x040003EC
    float m_fontSize;
    // 0x040003ED
    float m_currentFontSize;
    // 0x040003EE
    float m_fontSizeBase;
    // 0x040003EF
    TMPro.TMP_TextProcessingStack<float> m_sizeStack;
    // 0x040003F0
    TMPro.FontWeight m_fontWeight;
    // 0x040003F1
    TMPro.FontWeight m_FontWeightInternal;
    // 0x040003F2
    TMPro.TMP_TextProcessingStack<TMPro.FontWeight> m_FontWeightStack;
    // 0x040003F3
    bool m_enableAutoSizing;
    // 0x040003F4
    float m_maxFontSize;
    // 0x040003F5
    float m_minFontSize;
    // 0x040003F6
    int m_AutoSizeIterationCount;
    // 0x040003F7
    int m_AutoSizeMaxIterationCount;
    // 0x040003F8
    bool m_IsAutoSizePointSizeSet;
    // 0x040003F9
    float m_fontSizeMin;
    // 0x040003FA
    float m_fontSizeMax;
    // 0x040003FB
    TMPro.FontStyles m_fontStyle;
    // 0x040003FC
    TMPro.FontStyles m_FontStyleInternal;
    // 0x040003FD
    TMPro.TMP_FontStyleStack m_fontStyleStack;
    // 0x040003FE
    bool m_isUsingBold;
    // 0x040003FF
    TMPro.HorizontalAlignmentOptions m_HorizontalAlignment;
    // 0x04000400
    TMPro.VerticalAlignmentOptions m_VerticalAlignment;
    // 0x04000401
    TMPro.TextAlignmentOptions m_textAlignment;
    // 0x04000402
    TMPro.HorizontalAlignmentOptions m_lineJustification;
    // 0x04000403
    TMPro.TMP_TextProcessingStack<TMPro.HorizontalAlignmentOptions> m_lineJustificationStack;
    // 0x04000404
    UnityEngine.Vector3[] m_textContainerLocalCorners;
    // 0x04000405
    float m_characterSpacing;
    // 0x04000406
    float m_cSpacing;
    // 0x04000407
    float m_monoSpacing;
    // 0x04000408
    float m_wordSpacing;
    // 0x04000409
    float m_lineSpacing;
    // 0x0400040A
    float m_lineSpacingDelta;
    // 0x0400040B
    float m_lineHeight;
    // 0x0400040C
    bool m_IsDrivenLineSpacing;
    // 0x0400040D
    float m_lineSpacingMax;
    // 0x0400040E
    float m_paragraphSpacing;
    // 0x0400040F
    float m_charWidthMaxAdj;
    // 0x04000410
    float m_charWidthAdjDelta;
    // 0x04000411
    bool m_enableWordWrapping;
    // 0x04000412
    bool m_isCharacterWrappingEnabled;
    // 0x04000413
    bool m_isNonBreakingSpace;
    // 0x04000414
    bool m_isIgnoringAlignment;
    // 0x04000415
    float m_wordWrappingRatios;
    // 0x04000416
    TMPro.TextOverflowModes m_overflowMode;
    // 0x04000417
    int m_firstOverflowCharacterIndex;
    // 0x04000418
    TMPro.TMP_Text m_linkedTextComponent;
    // 0x04000419
    TMPro.TMP_Text parentLinkedComponent;
    // 0x0400041A
    bool m_isTextTruncated;
    // 0x0400041B
    bool m_enableKerning;
    // 0x0400041C
    float m_GlyphHorizontalAdvanceAdjustment;
    // 0x0400041D
    bool m_enableExtraPadding;
    // 0x0400041E
    bool checkPaddingRequired;
    // 0x0400041F
    bool m_isRichText;
    // 0x04000420
    bool m_parseCtrlCharacters;
    // 0x04000421
    bool m_isOverlay;
    // 0x04000422
    bool m_isOrthographic;
    // 0x04000423
    bool m_isCullingEnabled;
    // 0x04000424
    bool m_isMaskingEnabled;
    // 0x04000425
    bool isMaskUpdateRequired;
    // 0x04000426
    bool m_ignoreCulling;
    // 0x04000427
    TMPro.TextureMappingOptions m_horizontalMapping;
    // 0x04000428
    TMPro.TextureMappingOptions m_verticalMapping;
    // 0x04000429
    float m_uvLineOffset;
    // 0x0400042A
    TMPro.TextRenderFlags m_renderMode;
    // 0x0400042B
    TMPro.VertexSortingOrder m_geometrySortingOrder;
    // 0x0400042C
    bool m_IsTextObjectScaleStatic;
    // 0x0400042D
    bool m_VertexBufferAutoSizeReduction;
    // 0x0400042E
    int m_firstVisibleCharacter;
    // 0x0400042F
    int m_maxVisibleCharacters;
    // 0x04000430
    int m_maxVisibleWords;
    // 0x04000431
    int m_maxVisibleLines;
    // 0x04000432
    bool m_useMaxVisibleDescender;
    // 0x04000433
    int m_pageToDisplay;
    // 0x04000434
    bool m_isNewPage;
    // 0x04000435
    UnityEngine.Vector4 m_margin;
    // 0x04000436
    float m_marginLeft;
    // 0x04000437
    float m_marginRight;
    // 0x04000438
    float m_marginWidth;
    // 0x04000439
    float m_marginHeight;
    // 0x0400043A
    float m_width;
    // 0x0400043B
    TMPro.TMP_TextInfo m_textInfo;
    // 0x0400043C
    bool m_havePropertiesChanged;
    // 0x0400043D
    bool m_isUsingLegacyAnimationComponent;
    // 0x0400043E
    UnityEngine.Transform m_transform;
    // 0x0400043F
    UnityEngine.RectTransform m_rectTransform;
    // 0x04000440
    UnityEngine.Vector2 m_PreviousRectTransformSize;
    // 0x04000441
    UnityEngine.Vector2 m_PreviousPivotPosition;
    // 0x04000442
    bool <autoSizeTextContainer>k__BackingField;
    // 0x04000443
    bool m_autoSizeTextContainer;
    // 0x04000444
    UnityEngine.Mesh m_mesh;
    // 0x04000445
    bool m_isVolumetricText;
    // 0x04000446
    System.Func<int, string, TMPro.TMP_FontAsset> OnFontAssetRequest;
    // 0x04000447
    System.Func<int, string, TMPro.TMP_SpriteAsset> OnSpriteAssetRequest;
    // 0x04000448
    System.Action<TMPro.TMP_TextInfo> OnPreRenderText;
    // 0x04000449
    TMPro.TMP_SpriteAnimator m_spriteAnimator;
    // 0x0400044A
    float m_flexibleHeight;
    // 0x0400044B
    float m_flexibleWidth;
    // 0x0400044C
    float m_minWidth;
    // 0x0400044D
    float m_minHeight;
    // 0x0400044E
    float m_maxWidth;
    // 0x0400044F
    float m_maxHeight;
    // 0x04000450
    UnityEngine.UI.LayoutElement m_LayoutElement;
    // 0x04000451
    float m_preferredWidth;
    // 0x04000452
    float m_renderedWidth;
    // 0x04000453
    bool m_isPreferredWidthDirty;
    // 0x04000454
    float m_preferredHeight;
    // 0x04000455
    float m_renderedHeight;
    // 0x04000456
    bool m_isPreferredHeightDirty;
    // 0x04000457
    bool m_isCalculatingPreferredValues;
    // 0x04000458
    int m_layoutPriority;
    // 0x04000459
    bool m_isLayoutDirty;
    // 0x0400045A
    bool m_isAwake;
    // 0x0400045B
    bool m_isWaitingOnResourceLoad;
    // 0x0400045C
    TextInputSources m_inputSource;
    // 0x0400045D
    float m_fontScaleMultiplier;
    // 0x0400045E
    char[] m_htmlTag;
    // 0x0400045F
    TMPro.RichTextTagAttribute[] m_xmlAttribute;
    // 0x04000460
    float[] m_attributeParameterValues;
    // 0x04000461
    float tag_LineIndent;
    // 0x04000462
    float tag_Indent;
    // 0x04000463
    TMPro.TMP_TextProcessingStack<float> m_indentStack;
    // 0x04000464
    bool tag_NoParsing;
    // 0x04000465
    bool m_isParsingText;
    // 0x04000466
    UnityEngine.Matrix4x4 m_FXMatrix;
    // 0x04000467
    bool m_isFXMatrixSet;
    // 0x04000468
    UnicodeChar[] m_TextProcessingArray;
    // 0x04000469
    int m_InternalTextProcessingArraySize;
    // 0x0400046A
    TMPro.TMP_CharacterInfo[] m_internalCharacterInfo;
    // 0x0400046B
    int m_totalCharacterCount;
    // 0x0400046C
    TMPro.WordWrapState m_SavedWordWrapState;
    // 0x0400046D
    TMPro.WordWrapState m_SavedLineState;
    // 0x0400046E
    TMPro.WordWrapState m_SavedEllipsisState;
    // 0x0400046F
    TMPro.WordWrapState m_SavedLastValidState;
    // 0x04000470
    TMPro.WordWrapState m_SavedSoftLineBreakState;
    // 0x04000471
    TMPro.TMP_TextProcessingStack<TMPro.WordWrapState> m_EllipsisInsertionCandidateStack;
    // 0x04000472
    int m_characterCount;
    // 0x04000473
    int m_firstCharacterOfLine;
    // 0x04000474
    int m_firstVisibleCharacterOfLine;
    // 0x04000475
    int m_lastCharacterOfLine;
    // 0x04000476
    int m_lastVisibleCharacterOfLine;
    // 0x04000477
    int m_lineNumber;
    // 0x04000478
    int m_lineVisibleCharacterCount;
    // 0x04000479
    int m_pageNumber;
    // 0x0400047A
    float m_PageAscender;
    // 0x0400047B
    float m_maxTextAscender;
    // 0x0400047C
    float m_maxCapHeight;
    // 0x0400047D
    float m_ElementAscender;
    // 0x0400047E
    float m_ElementDescender;
    // 0x0400047F
    float m_maxLineAscender;
    // 0x04000480
    float m_maxLineDescender;
    // 0x04000481
    float m_startOfLineAscender;
    // 0x04000482
    float m_startOfLineDescender;
    // 0x04000483
    float m_lineOffset;
    // 0x04000484
    TMPro.Extents m_meshExtents;
    // 0x04000485
    UnityEngine.Color32 m_htmlColor;
    // 0x04000486
    TMPro.TMP_TextProcessingStack<UnityEngine.Color32> m_colorStack;
    // 0x04000487
    TMPro.TMP_TextProcessingStack<UnityEngine.Color32> m_underlineColorStack;
    // 0x04000488
    TMPro.TMP_TextProcessingStack<UnityEngine.Color32> m_strikethroughColorStack;
    // 0x04000489
    TMPro.TMP_TextProcessingStack<TMPro.HighlightState> m_HighlightStateStack;
    // 0x0400048A
    TMPro.TMP_ColorGradient m_colorGradientPreset;
    // 0x0400048B
    TMPro.TMP_TextProcessingStack<TMPro.TMP_ColorGradient> m_colorGradientStack;
    // 0x0400048C
    bool m_colorGradientPresetIsTinted;
    // 0x0400048D
    float m_tabSpacing;
    // 0x0400048E
    float m_spacing;
    // 0x0400048F
    TMPro.TMP_TextProcessingStack<int>[] m_TextStyleStacks;
    // 0x04000490
    int m_TextStyleStackDepth;
    // 0x04000491
    TMPro.TMP_TextProcessingStack<int> m_ItalicAngleStack;
    // 0x04000492
    int m_ItalicAngle;
    // 0x04000493
    TMPro.TMP_TextProcessingStack<int> m_actionStack;
    // 0x04000494
    float m_padding;
    // 0x04000495
    float m_baselineOffset;
    // 0x04000496
    TMPro.TMP_TextProcessingStack<float> m_baselineOffsetStack;
    // 0x04000497
    float m_xAdvance;
    // 0x04000498
    TMPro.TMP_TextElementType m_textElementType;
    // 0x04000499
    TMPro.TMP_TextElement m_cached_TextElement;
    // 0x0400049A
    SpecialCharacter m_Ellipsis;
    // 0x0400049B
    SpecialCharacter m_Underline;
    // 0x0400049C
    TMPro.TMP_SpriteAsset m_defaultSpriteAsset;
    // 0x0400049D
    TMPro.TMP_SpriteAsset m_currentSpriteAsset;
    // 0x0400049E
    int m_spriteCount;
    // 0x0400049F
    int m_spriteIndex;
    // 0x040004A0
    int m_spriteAnimationID;
    // 0x040004A1
    Unity.Profiling.ProfilerMarker k_ParseTextMarker;
    // 0x040004A2
    Unity.Profiling.ProfilerMarker k_InsertNewLineMarker;
    // 0x040004A3
    bool m_ignoreActiveState;
    // 0x040004A4
    TextBackingContainer m_TextBackingArray;
    // 0x040004A5
    System.Decimal[] k_Power;
    // 0x040004A6
    UnityEngine.Vector2 k_LargePositiveVector2;
    // 0x040004A7
    UnityEngine.Vector2 k_LargeNegativeVector2;
    // 0x040004A8
    float k_LargePositiveFloat;
    // 0x040004A9
    float k_LargeNegativeFloat;
    // 0x040004AA
    int k_LargePositiveInt;
    // 0x040004AB
    int k_LargeNegativeInt;
    // 0x060003B2  slot 65  RVA 0x020401DC
    public virtual string get_text();
    // 0x060003B3  slot 66  RVA 0x020402D8
    public virtual void set_text(string value);
    // 0x060003B4  slot 65535  RVA 0x02040374
    public TMPro.ITextPreprocessor get_textPreprocessor();
    // 0x060003B5  slot 65535  RVA 0x0204037C
    public void set_textPreprocessor(TMPro.ITextPreprocessor value);
    // 0x060003B6  slot 65535  RVA 0x02040384
    public bool get_isRightToLeftText();
    // 0x060003B7  slot 65535  RVA 0x0204038C
    public void set_isRightToLeftText(bool value);
    // 0x060003B8  slot 65535  RVA 0x020403F0
    public TMPro.TMP_FontAsset get_font();
    // 0x060003B9  slot 65535  RVA 0x020403F8
    public void set_font(TMPro.TMP_FontAsset value);
    // 0x060003BA  slot 67  RVA 0x020404CC
    public virtual UnityEngine.Material get_fontSharedMaterial();
    // 0x060003BB  slot 68  RVA 0x020404D4
    public virtual void set_fontSharedMaterial(UnityEngine.Material value);
    // 0x060003BC  slot 69  RVA 0x020405A8
    public virtual UnityEngine.Material[] get_fontSharedMaterials();
    // 0x060003BD  slot 70  RVA 0x020405B8
    public virtual void set_fontSharedMaterials(UnityEngine.Material[] value);
    // 0x060003BE  slot 65535  RVA 0x02040610
    public UnityEngine.Material get_fontMaterial();
    // 0x060003BF  slot 65535  RVA 0x02040624
    public void set_fontMaterial(UnityEngine.Material value);
    // 0x060003C0  slot 71  RVA 0x0204072C
    public virtual UnityEngine.Material[] get_fontMaterials();
    // 0x060003C1  slot 72  RVA 0x02040740
    public virtual void set_fontMaterials(UnityEngine.Material[] value);
    // 0x060003C2  slot 22  RVA 0x02040798
    public virtual UnityEngine.Color get_color();
    // 0x060003C3  slot 23  RVA 0x020407AC
    public virtual void set_color(UnityEngine.Color value);
    // 0x060003C4  slot 65535  RVA 0x02040854
    public float get_alpha();
    // 0x060003C5  slot 65535  RVA 0x0204085C
    public void set_alpha(float value);
    // 0x060003C6  slot 65535  RVA 0x02040888
    public bool get_enableVertexGradient();
    // 0x060003C7  slot 65535  RVA 0x02040890
    public void set_enableVertexGradient(bool value);
    // 0x060003C8  slot 65535  RVA 0x020408C8
    public TMPro.VertexGradient get_colorGradient();
    // 0x060003C9  slot 65535  RVA 0x020408DC
    public void set_colorGradient(TMPro.VertexGradient value);
    // 0x060003CA  slot 65535  RVA 0x02040904
    public TMPro.TMP_ColorGradient get_colorGradientPreset();
    // 0x060003CB  slot 65535  RVA 0x0204090C
    public void set_colorGradientPreset(TMPro.TMP_ColorGradient value);
    // 0x060003CC  slot 65535  RVA 0x02040928
    public TMPro.TMP_SpriteAsset get_spriteAsset();
    // 0x060003CD  slot 65535  RVA 0x02040930
    public void set_spriteAsset(TMPro.TMP_SpriteAsset value);
    // 0x060003CE  slot 65535  RVA 0x02040978
    public bool get_tintAllSprites();
    // 0x060003CF  slot 65535  RVA 0x02040980
    public void set_tintAllSprites(bool value);
    // 0x060003D0  slot 65535  RVA 0x020409B8
    public TMPro.TMP_StyleSheet get_styleSheet();
    // 0x060003D1  slot 65535  RVA 0x020409C0
    public void set_styleSheet(TMPro.TMP_StyleSheet value);
    // 0x060003D2  slot 65535  RVA 0x02040A08
    public TMPro.TMP_Style get_textStyle();
    // 0x060003D3  slot 65535  RVA 0x02040B4C
    public void set_textStyle(TMPro.TMP_Style value);
    // 0x060003D4  slot 65535  RVA 0x02040BA4
    public bool get_overrideColorTags();
    // 0x060003D5  slot 65535  RVA 0x02040BAC
    public void set_overrideColorTags(bool value);
    // 0x060003D6  slot 65535  RVA 0x02040BE4
    public UnityEngine.Color32 get_faceColor();
    // 0x060003D7  slot 65535  RVA 0x02040CC8
    public void set_faceColor(UnityEngine.Color32 value);
    // 0x060003D8  slot 65535  RVA 0x02040D60
    public UnityEngine.Color32 get_outlineColor();
    // 0x060003D9  slot 65535  RVA 0x02040E44
    public void set_outlineColor(UnityEngine.Color32 value);
    // 0x060003DA  slot 65535  RVA 0x02040EC8
    public float get_outlineWidth();
    // 0x060003DB  slot 65535  RVA 0x02040FA0
    public void set_outlineWidth(float value);
    // 0x060003DC  slot 65535  RVA 0x02041004
    public float get_fontSize();
    // 0x060003DD  slot 65535  RVA 0x0204100C
    public void set_fontSize(float value);
    // 0x060003DE  slot 65535  RVA 0x02041074
    public TMPro.FontWeight get_fontWeight();
    // 0x060003DF  slot 65535  RVA 0x0204107C
    public void set_fontWeight(TMPro.FontWeight value);
    // 0x060003E0  slot 65535  RVA 0x020410D4
    public float get_pixelsPerUnit();
    // 0x060003E1  slot 65535  RVA 0x02041260
    public bool get_enableAutoSizing();
    // 0x060003E2  slot 65535  RVA 0x02041268
    public void set_enableAutoSizing(bool value);
    // 0x060003E3  slot 65535  RVA 0x020412C4
    public float get_fontSizeMin();
    // 0x060003E4  slot 65535  RVA 0x020412CC
    public void set_fontSizeMin(float value);
    // 0x060003E5  slot 65535  RVA 0x0204131C
    public float get_fontSizeMax();
    // 0x060003E6  slot 65535  RVA 0x02041324
    public void set_fontSizeMax(float value);
    // 0x060003E7  slot 65535  RVA 0x02041374
    public TMPro.FontStyles get_fontStyle();
    // 0x060003E8  slot 65535  RVA 0x0204137C
    public void set_fontStyle(TMPro.FontStyles value);
    // 0x060003E9  slot 65535  RVA 0x020413D4
    public bool get_isUsingBold();
    // 0x060003EA  slot 65535  RVA 0x020413DC
    public TMPro.HorizontalAlignmentOptions get_horizontalAlignment();
    // 0x060003EB  slot 65535  RVA 0x020413E4
    public void set_horizontalAlignment(TMPro.HorizontalAlignmentOptions value);
    // 0x060003EC  slot 65535  RVA 0x02041410
    public TMPro.VerticalAlignmentOptions get_verticalAlignment();
    // 0x060003ED  slot 65535  RVA 0x02041418
    public void set_verticalAlignment(TMPro.VerticalAlignmentOptions value);
    // 0x060003EE  slot 65535  RVA 0x02041444
    public TMPro.TextAlignmentOptions get_alignment();
    // 0x060003EF  slot 65535  RVA 0x02041454
    public void set_alignment(TMPro.TextAlignmentOptions value);
    // 0x060003F0  slot 65535  RVA 0x02041498
    public float get_characterSpacing();
    // 0x060003F1  slot 65535  RVA 0x020414A0
    public void set_characterSpacing(float value);
    // 0x060003F2  slot 65535  RVA 0x020414F8
    public float get_wordSpacing();
    // 0x060003F3  slot 65535  RVA 0x02041500
    public void set_wordSpacing(float value);
    // 0x060003F4  slot 65535  RVA 0x02041558
    public float get_lineSpacing();
    // 0x060003F5  slot 65535  RVA 0x02041560
    public void set_lineSpacing(float value);
    // 0x060003F6  slot 65535  RVA 0x020415B8
    public float get_lineSpacingAdjustment();
    // 0x060003F7  slot 65535  RVA 0x020415C0
    public void set_lineSpacingAdjustment(float value);
    // 0x060003F8  slot 65535  RVA 0x02041618
    public float get_paragraphSpacing();
    // 0x060003F9  slot 65535  RVA 0x02041620
    public void set_paragraphSpacing(float value);
    // 0x060003FA  slot 65535  RVA 0x02041678
    public float get_characterWidthAdjustment();
    // 0x060003FB  slot 65535  RVA 0x02041680
    public void set_characterWidthAdjustment(float value);
    // 0x060003FC  slot 65535  RVA 0x020416D8
    public bool get_enableWordWrapping();
    // 0x060003FD  slot 65535  RVA 0x020416E0
    public void set_enableWordWrapping(bool value);
    // 0x060003FE  slot 65535  RVA 0x02041744
    public float get_wordWrappingRatios();
    // 0x060003FF  slot 65535  RVA 0x0204174C
    public void set_wordWrappingRatios(float value);
    // 0x06000400  slot 65535  RVA 0x020417A4
    public TMPro.TextOverflowModes get_overflowMode();
    // 0x06000401  slot 65535  RVA 0x020417AC
    public void set_overflowMode(TMPro.TextOverflowModes value);
    // 0x06000402  slot 65535  RVA 0x02041804
    public bool get_isTextOverflowing();
    // 0x06000403  slot 65535  RVA 0x02041814
    public int get_firstOverflowCharacterIndex();
    // 0x06000404  slot 65535  RVA 0x0204181C
    public TMPro.TMP_Text get_linkedTextComponent();
    // 0x06000405  slot 65535  RVA 0x02041824
    public void set_linkedTextComponent(TMPro.TMP_Text value);
    // 0x06000406  slot 65535  RVA 0x02041B3C
    public bool get_isTextTruncated();
    // 0x06000407  slot 65535  RVA 0x02041B44
    public bool get_enableKerning();
    // 0x06000408  slot 65535  RVA 0x02041B4C
    public void set_enableKerning(bool value);
    // 0x06000409  slot 65535  RVA 0x02041BB0
    public bool get_extraPadding();
    // 0x0600040A  slot 65535  RVA 0x02041BB8
    public void set_extraPadding(bool value);
    // 0x0600040B  slot 65535  RVA 0x02041C1C
    public bool get_richText();
    // 0x0600040C  slot 65535  RVA 0x02041C24
    public void set_richText(bool value);
    // 0x0600040D  slot 65535  RVA 0x02041C88
    public bool get_parseCtrlCharacters();
    // 0x0600040E  slot 65535  RVA 0x02041C90
    public void set_parseCtrlCharacters(bool value);
    // 0x0600040F  slot 65535  RVA 0x02041CF4
    public bool get_isOverlay();
    // 0x06000410  slot 65535  RVA 0x02041CFC
    public void set_isOverlay(bool value);
    // 0x06000411  slot 65535  RVA 0x02041D60
    public bool get_isOrthographic();
    // 0x06000412  slot 65535  RVA 0x02041D68
    public void set_isOrthographic(bool value);
    // 0x06000413  slot 65535  RVA 0x02041DA0
    public bool get_enableCulling();
    // 0x06000414  slot 65535  RVA 0x02041DA8
    public void set_enableCulling(bool value);
    // 0x06000415  slot 65535  RVA 0x02041DF8
    public bool get_ignoreVisibility();
    // 0x06000416  slot 65535  RVA 0x02041E00
    public void set_ignoreVisibility(bool value);
    // 0x06000417  slot 65535  RVA 0x02041E28
    public TMPro.TextureMappingOptions get_horizontalMapping();
    // 0x06000418  slot 65535  RVA 0x02041E30
    public void set_horizontalMapping(TMPro.TextureMappingOptions value);
    // 0x06000419  slot 65535  RVA 0x02041E5C
    public TMPro.TextureMappingOptions get_verticalMapping();
    // 0x0600041A  slot 65535  RVA 0x02041E64
    public void set_verticalMapping(TMPro.TextureMappingOptions value);
    // 0x0600041B  slot 65535  RVA 0x02041E90
    public float get_mappingUvLineOffset();
    // 0x0600041C  slot 65535  RVA 0x02041E98
    public void set_mappingUvLineOffset(float value);
    // 0x0600041D  slot 65535  RVA 0x02041EC4
    public TMPro.TextRenderFlags get_renderMode();
    // 0x0600041E  slot 65535  RVA 0x02041ECC
    public void set_renderMode(TMPro.TextRenderFlags value);
    // 0x0600041F  slot 65535  RVA 0x02041EE8
    public TMPro.VertexSortingOrder get_geometrySortingOrder();
    // 0x06000420  slot 65535  RVA 0x02041EF0
    public void set_geometrySortingOrder(TMPro.VertexSortingOrder value);
    // 0x06000421  slot 65535  RVA 0x02041F0C
    public bool get_isTextObjectScaleStatic();
    // 0x06000422  slot 65535  RVA 0x02041F14
    public void set_isTextObjectScaleStatic(bool value);
    // 0x06000423  slot 65535  RVA 0x02041FB8
    public bool get_vertexBufferAutoSizeReduction();
    // 0x06000424  slot 65535  RVA 0x02041FC0
    public void set_vertexBufferAutoSizeReduction(bool value);
    // 0x06000425  slot 65535  RVA 0x02041FE0
    public int get_firstVisibleCharacter();
    // 0x06000426  slot 65535  RVA 0x02041FE8
    public void set_firstVisibleCharacter(int value);
    // 0x06000427  slot 65535  RVA 0x02042014
    public int get_maxVisibleCharacters();
    // 0x06000428  slot 65535  RVA 0x0204201C
    public void set_maxVisibleCharacters(int value);
    // 0x06000429  slot 65535  RVA 0x02042048
    public int get_maxVisibleWords();
    // 0x0600042A  slot 65535  RVA 0x02042050
    public void set_maxVisibleWords(int value);
    // 0x0600042B  slot 65535  RVA 0x0204207C
    public int get_maxVisibleLines();
    // 0x0600042C  slot 65535  RVA 0x02042084
    public void set_maxVisibleLines(int value);
    // 0x0600042D  slot 65535  RVA 0x020420B0
    public bool get_useMaxVisibleDescender();
    // 0x0600042E  slot 65535  RVA 0x020420B8
    public void set_useMaxVisibleDescender(bool value);
    // 0x0600042F  slot 65535  RVA 0x020420F0
    public int get_pageToDisplay();
    // 0x06000430  slot 65535  RVA 0x020420F8
    public void set_pageToDisplay(int value);
    // 0x06000431  slot 73  RVA 0x02042124
    public virtual UnityEngine.Vector4 get_margin();
    // 0x06000432  slot 74  RVA 0x02042138
    public virtual void set_margin(UnityEngine.Vector4 value);
    // 0x06000433  slot 65535  RVA 0x020421DC
    public TMPro.TMP_TextInfo get_textInfo();
    // 0x06000434  slot 65535  RVA 0x020421E4
    public bool get_havePropertiesChanged();
    // 0x06000435  slot 65535  RVA 0x0203E644
    public void set_havePropertiesChanged(bool value);
    // 0x06000436  slot 65535  RVA 0x020421EC
    public bool get_isUsingLegacyAnimationComponent();
    // 0x06000437  slot 65535  RVA 0x020421F4
    public void set_isUsingLegacyAnimationComponent(bool value);
    // 0x06000438  slot 65535  RVA 0x0203F574
    public UnityEngine.Transform get_transform();
    // 0x06000439  slot 65535  RVA 0x0203F614
    public UnityEngine.RectTransform get_rectTransform();
    // 0x0600043A  slot 75  RVA 0x02042200
    public virtual bool get_autoSizeTextContainer();
    // 0x0600043B  slot 76  RVA 0x02042208
    public virtual void set_autoSizeTextContainer(bool value);
    // 0x0600043C  slot 77  RVA 0x02042214
    public virtual UnityEngine.Mesh get_mesh();
    // 0x0600043D  slot 65535  RVA 0x0204221C
    public bool get_isVolumetricText();
    // 0x0600043E  slot 65535  RVA 0x02042224
    public void set_isVolumetricText(bool value);
    // 0x0600043F  slot 65535  RVA 0x020422A0
    public UnityEngine.Bounds get_bounds();
    // 0x06000440  slot 65535  RVA 0x0204235C
    public UnityEngine.Bounds get_textBounds();
    // 0x06000441  slot 65535  RVA 0x020425C4
    public static void add_OnFontAssetRequest(System.Func<int, string, TMPro.TMP_FontAsset> value);
    // 0x06000442  slot 65535  RVA 0x020426BC
    public static void remove_OnFontAssetRequest(System.Func<int, string, TMPro.TMP_FontAsset> value);
    // 0x06000443  slot 65535  RVA 0x020427B4
    public static void add_OnSpriteAssetRequest(System.Func<int, string, TMPro.TMP_SpriteAsset> value);
    // 0x06000444  slot 65535  RVA 0x020428AC
    public static void remove_OnSpriteAssetRequest(System.Func<int, string, TMPro.TMP_SpriteAsset> value);
    // 0x06000445  slot 78  RVA 0x020429A4
    public virtual void add_OnPreRenderText(System.Action<TMPro.TMP_TextInfo> value);
    // 0x06000446  slot 79  RVA 0x02042A48
    public virtual void remove_OnPreRenderText(System.Action<TMPro.TMP_TextInfo> value);
    // 0x06000447  slot 65535  RVA 0x02042AEC
    protected TMPro.TMP_SpriteAnimator get_spriteAnimator();
    // 0x06000448  slot 80  RVA 0x02042BF4
    public virtual sealed float get_flexibleHeight();
    // 0x06000449  slot 81  RVA 0x02042BFC
    public virtual sealed float get_flexibleWidth();
    // 0x0600044A  slot 82  RVA 0x02042C04
    public virtual sealed float get_minWidth();
    // 0x0600044B  slot 83  RVA 0x02042C0C
    public virtual sealed float get_minHeight();
    // 0x0600044C  slot 65535  RVA 0x02042C14
    public float get_maxWidth();
    // 0x0600044D  slot 65535  RVA 0x02042C1C
    public float get_maxHeight();
    // 0x0600044E  slot 65535  RVA 0x02042C24
    protected UnityEngine.UI.LayoutElement get_layoutElement();
    // 0x0600044F  slot 84  RVA 0x02042CC4
    public virtual float get_preferredWidth();
    // 0x06000450  slot 85  RVA 0x02042E38
    public virtual float get_preferredHeight();
    // 0x06000451  slot 86  RVA 0x02042FF0
    public virtual float get_renderedWidth();
    // 0x06000452  slot 87  RVA 0x02042FF8
    public virtual float get_renderedHeight();
    // 0x06000453  slot 88  RVA 0x02043028
    public virtual sealed int get_layoutPriority();
    // 0x06000454  slot 89  RVA 0x02043030
    protected virtual void LoadFontAsset();
    // 0x06000455  slot 90  RVA 0x02043034
    protected virtual void SetSharedMaterial(UnityEngine.Material mat);
    // 0x06000456  slot 91  RVA 0x02043038
    protected virtual UnityEngine.Material GetMaterial(UnityEngine.Material mat);
    // 0x06000457  slot 92  RVA 0x02043040
    protected virtual void SetFontBaseMaterial(UnityEngine.Material mat);
    // 0x06000458  slot 93  RVA 0x02043044
    protected virtual UnityEngine.Material[] GetSharedMaterials();
    // 0x06000459  slot 94  RVA 0x0204304C
    protected virtual void SetSharedMaterials(UnityEngine.Material[] materials);
    // 0x0600045A  slot 95  RVA 0x02043050
    protected virtual UnityEngine.Material[] GetMaterials(UnityEngine.Material[] mats);
    // 0x0600045B  slot 96  RVA 0x02043058
    protected virtual UnityEngine.Material CreateMaterialInstance(UnityEngine.Material source);
    // 0x0600045C  slot 65535  RVA 0x0204311C
    protected void SetVertexColorGradient(TMPro.TMP_ColorGradient gradient);
    // 0x0600045D  slot 65535  RVA 0x020431E0
    protected void SetTextSortingOrder(TMPro.VertexSortingOrder order);
    // 0x0600045E  slot 65535  RVA 0x020431E4
    protected void SetTextSortingOrder(int[] order);
    // 0x0600045F  slot 97  RVA 0x020431E8
    protected virtual void SetFaceColor(UnityEngine.Color32 color);
    // 0x06000460  slot 98  RVA 0x020431EC
    protected virtual void SetOutlineColor(UnityEngine.Color32 color);
    // 0x06000461  slot 99  RVA 0x020431F0
    protected virtual void SetOutlineThickness(float thickness);
    // 0x06000462  slot 100  RVA 0x020431F4
    protected virtual void SetShaderDepth();
    // 0x06000463  slot 101  RVA 0x020431F8
    protected virtual void SetCulling();
    // 0x06000464  slot 102  RVA 0x020431FC
    internal abstract void UpdateCulling();
    // 0x06000465  slot 103  RVA 0x02043200
    protected virtual float GetPaddingForMaterial();
    // 0x06000466  slot 104  RVA 0x02043344
    protected virtual float GetPaddingForMaterial(UnityEngine.Material mat);
    // 0x06000467  slot 105  RVA 0x02043460
    protected virtual UnityEngine.Vector3[] GetTextContainerLocalCorners();
    // 0x06000468  slot 106  RVA 0x02043468
    public virtual void ForceMeshUpdate(bool ignoreActiveState, bool forceTextReparsing);
    // 0x06000469  slot 107  RVA 0x0204346C
    public virtual void UpdateGeometry(UnityEngine.Mesh mesh, int index);
    // 0x0600046A  slot 108  RVA 0x02043470
    public virtual void UpdateVertexData(TMPro.TMP_VertexDataUpdateFlags flags);
    // 0x0600046B  slot 109  RVA 0x02043474
    public virtual void UpdateVertexData();
    // 0x0600046C  slot 110  RVA 0x02043478
    public virtual void SetVertices(UnityEngine.Vector3[] vertices);
    // 0x0600046D  slot 111  RVA 0x0204347C
    public virtual void UpdateMeshPadding();
    // 0x0600046E  slot 47  RVA 0x02043480
    public virtual void CrossFadeColor(UnityEngine.Color targetColor, float duration, bool ignoreTimeScale, bool useAlpha);
    // 0x0600046F  slot 49  RVA 0x02043514
    public virtual void CrossFadeAlpha(float alpha, float duration, bool ignoreTimeScale);
    // 0x06000470  slot 112  RVA 0x0204356C
    protected virtual void InternalCrossFadeColor(UnityEngine.Color targetColor, float duration, bool ignoreTimeScale, bool useAlpha);
    // 0x06000471  slot 113  RVA 0x02043570
    protected virtual void InternalCrossFadeAlpha(float alpha, float duration, bool ignoreTimeScale);
    // 0x06000472  slot 65535  RVA 0x02043574
    protected void ParseInputText();
    // 0x06000473  slot 65535  RVA 0x02043688
    private void PopulateTextBackingArray(string sourceText);
    // 0x06000474  slot 65535  RVA 0x02044238
    private void PopulateTextBackingArray(string sourceText, int start, int length);
    // 0x06000475  slot 65535  RVA 0x02044350
    private void PopulateTextBackingArray(System.Text.StringBuilder sourceText, int start, int length);
    // 0x06000476  slot 65535  RVA 0x0204448C
    private void PopulateTextBackingArray(char[] sourceText, int start, int length);
    // 0x06000477  slot 65535  RVA 0x020436A0
    private void PopulateTextProcessingArray();
    // 0x06000478  slot 65535  RVA 0x020458A8
    private void SetTextInternal(string sourceText);
    // 0x06000479  slot 65535  RVA 0x020458F8
    public void SetText(string sourceText, bool syncTextInputBox);
    // 0x0600047A  slot 65535  RVA 0x02045978
    public void SetText(string sourceText, float arg0);
    // 0x0600047B  slot 65535  RVA 0x02045C64
    public void SetText(string sourceText, float arg0, float arg1);
    // 0x0600047C  slot 65535  RVA 0x02045C80
    public void SetText(string sourceText, float arg0, float arg1, float arg2);
    // 0x0600047D  slot 65535  RVA 0x02045C98
    public void SetText(string sourceText, float arg0, float arg1, float arg2, float arg3);
    // 0x0600047E  slot 65535  RVA 0x02045CAC
    public void SetText(string sourceText, float arg0, float arg1, float arg2, float arg3, float arg4);
    // 0x0600047F  slot 65535  RVA 0x02045CBC
    public void SetText(string sourceText, float arg0, float arg1, float arg2, float arg3, float arg4, float arg5);
    // 0x06000480  slot 65535  RVA 0x02045CC8
    public void SetText(string sourceText, float arg0, float arg1, float arg2, float arg3, float arg4, float arg5, float arg6);
    // 0x06000481  slot 65535  RVA 0x02045998
    public void SetText(string sourceText, float arg0, float arg1, float arg2, float arg3, float arg4, float arg5, float arg6, float arg7);
    // 0x06000482  slot 65535  RVA 0x02045FC8
    public void SetText(System.Text.StringBuilder sourceText);
    // 0x06000483  slot 65535  RVA 0x02046010
    private void SetText(System.Text.StringBuilder sourceText, int start, int length);
    // 0x06000484  slot 65535  RVA 0x02046070
    public void SetText(char[] sourceText);
    // 0x06000485  slot 65535  RVA 0x020460E8
    public void SetText(char[] sourceText, int start, int length);
    // 0x06000486  slot 65535  RVA 0x020460EC
    public void SetCharArray(char[] sourceText);
    // 0x06000487  slot 65535  RVA 0x02046088
    public void SetCharArray(char[] sourceText, int start, int length);
    // 0x06000488  slot 65535  RVA 0x02040A4C
    private TMPro.TMP_Style GetStyle(int hashCode);
    // 0x06000489  slot 65535  RVA 0x02044CAC
    private bool ReplaceOpeningStyleTag(TextBackingContainer sourceText, int srcIndex, int srcOffset, UnicodeChar[] charBuffer, int writeIndex);
    // 0x0600048A  slot 65535  RVA 0x0204655C
    private bool ReplaceOpeningStyleTag(int[] sourceText, int srcIndex, int srcOffset, UnicodeChar[] charBuffer, int writeIndex);
    // 0x0600048B  slot 65535  RVA 0x020450D8
    private void ReplaceClosingStyleTag(TextBackingContainer sourceText, int srcIndex, UnicodeChar[] charBuffer, int writeIndex);
    // 0x0600048C  slot 65535  RVA 0x02046988
    private void ReplaceClosingStyleTag(int[] sourceText, int srcIndex, UnicodeChar[] charBuffer, int writeIndex);
    // 0x0600048D  slot 65535  RVA 0x020445D0
    private bool InsertOpeningStyleTag(TMPro.TMP_Style style, int srcIndex, UnicodeChar[] charBuffer, int writeIndex);
    // 0x0600048E  slot 65535  RVA 0x020454D4
    private void InsertClosingStyleTag(UnicodeChar[] charBuffer, int writeIndex);
    // 0x0600048F  slot 65535  RVA 0x02046424
    private int GetMarkupTagHashCode(int[] tagDefinition, int readIndex);
    // 0x06000490  slot 65535  RVA 0x02044B94
    private int GetMarkupTagHashCode(TextBackingContainer tagDefinition, int readIndex);
    // 0x06000491  slot 65535  RVA 0x02046D84
    private int GetStyleHashCode(int[] text, int index, int closeIndex);
    // 0x06000492  slot 65535  RVA 0x02046104
    private int GetStyleHashCode(TextBackingContainer text, int index, int closeIndex);
    // 0x06000493  slot 65535  no body
    private void ResizeInternalArray(T[] array);
    // 0x06000494  slot 65535  no body
    private void ResizeInternalArray(T[] array, int size);
    // 0x06000495  slot 65535  RVA 0x02045CD0
    private void AddFloatToInternalTextBackingArray(float value, int padding, int precision, int writeIndex);
    // 0x06000496  slot 65535  RVA 0x02046E7C
    private void AddIntegerToInternalTextBackingArray(double number, int padding, int writeIndex);
    // 0x06000497  slot 65535  RVA 0x020401F0
    private string InternalTextBackingArrayToString();
    // 0x06000498  slot 114  RVA 0x02046FB0
    internal abstract int SetArraySizes(UnicodeChar[] unicodeChars);
    // 0x06000499  slot 65535  RVA 0x02046FB8
    public UnityEngine.Vector2 GetPreferredValues();
    // 0x0600049A  slot 65535  RVA 0x02047008
    public UnityEngine.Vector2 GetPreferredValues(float width, float height);
    // 0x0600049B  slot 65535  RVA 0x020471E0
    public UnityEngine.Vector2 GetPreferredValues(string text);
    // 0x0600049C  slot 65535  RVA 0x02047314
    public UnityEngine.Vector2 GetPreferredValues(string text, float width, float height);
    // 0x0600049D  slot 65535  RVA 0x02042CE8
    protected float GetPreferredWidth();
    // 0x0600049E  slot 65535  RVA 0x020470C8
    private float GetPreferredWidth(UnityEngine.Vector2 margin);
    // 0x0600049F  slot 65535  RVA 0x02042E5C
    protected float GetPreferredHeight();
    // 0x060004A0  slot 65535  RVA 0x02047130
    private float GetPreferredHeight(UnityEngine.Vector2 margin);
    // 0x060004A1  slot 65535  RVA 0x020473EC
    public UnityEngine.Vector2 GetRenderedValues();
    // 0x060004A2  slot 65535  RVA 0x02047430
    public UnityEngine.Vector2 GetRenderedValues(bool onlyVisibleCharacters);
    // 0x060004A3  slot 65535  RVA 0x02042FF4
    private float GetRenderedWidth();
    // 0x060004A4  slot 65535  RVA 0x020476DC
    protected float GetRenderedWidth(bool onlyVisibleCharacters);
    // 0x060004A5  slot 65535  RVA 0x02043010
    private float GetRenderedHeight();
    // 0x060004A6  slot 65535  RVA 0x020476E4
    protected float GetRenderedHeight(bool onlyVisibleCharacters);
    // 0x060004A7  slot 115  RVA 0x02047700
    protected virtual UnityEngine.Vector2 CalculatePreferredValues(float fontSize, UnityEngine.Vector2 marginSize, bool isTextAutoSizingEnabled, bool isWordWrappingEnabled);
    // 0x060004A8  slot 116  RVA 0x02050968
    protected virtual UnityEngine.Bounds GetCompoundBounds();
    // 0x060004A9  slot 117  RVA 0x02050974
    internal abstract UnityEngine.Rect GetCanvasSpaceClippingRect();
    // 0x060004AA  slot 65535  RVA 0x020423AC
    protected UnityEngine.Bounds GetTextBounds();
    // 0x060004AB  slot 65535  RVA 0x02047478
    protected UnityEngine.Bounds GetTextBounds(bool onlyVisibleCharacters);
    // 0x060004AC  slot 65535  RVA 0x0205097C
    protected void AdjustLineOffset(int startIndex, int endIndex, float offset);
    // 0x060004AD  slot 65535  RVA 0x02050BA8
    protected void ResizeLineExtents(int size);
    // 0x060004AE  slot 118  RVA 0x02050D74
    public virtual TMPro.TMP_TextInfo GetTextInfo(string text);
    // 0x060004AF  slot 119  RVA 0x02050D7C
    public virtual void ComputeMarginSize();
    // 0x060004B0  slot 65535  RVA 0x02050D80
    protected void InsertNewLine(int i, float baseScale, float currentElementScale, float currentEmScale, float glyphAdjustment, float boldSpacingAdjustment, float characterSpacingAdjustment, float width, float lineGap, bool isMaxVisibleDescenderSet, float maxVisibleDescender);
    // 0x060004B1  slot 65535  RVA 0x020505FC
    protected void SaveWordWrappingState(TMPro.WordWrapState state, int index, int count);
    // 0x060004B2  slot 65535  RVA 0x02050260
    protected int RestoreWordWrappingState(TMPro.WordWrapState state);
    // 0x060004B3  slot 120  RVA 0x0205146C
    protected virtual void SaveGlyphVertexInfo(float padding, float style_padding, UnityEngine.Color32 vertexColor);
    // 0x060004B4  slot 121  RVA 0x02051FB4
    protected virtual void SaveSpriteVertexInfo(UnityEngine.Color32 vertexColor);
    // 0x060004B5  slot 122  RVA 0x02052708
    protected virtual void FillCharacterVertexBuffers(int i, int index_X4);
    // 0x060004B6  slot 123  RVA 0x02052E04
    protected virtual void FillCharacterVertexBuffers(int i, int index_X4, bool isVolumetric);
    // 0x060004B7  slot 124  RVA 0x0205393C
    protected virtual void FillSpriteVertexBuffers(int i, int index_X4);
    // 0x060004B8  slot 125  RVA 0x02054038
    protected virtual void DrawUnderlineMesh(UnityEngine.Vector3 start, UnityEngine.Vector3 end, int index, float startScale, float endScale, float maxScale, float sdfScale, UnityEngine.Color32 underlineColor);
    // 0x060004B9  slot 126  RVA 0x02054FD0
    protected virtual void DrawTextHighlight(UnityEngine.Vector3 start, UnityEngine.Vector3 end, int index, UnityEngine.Color32 highlightColor);
    // 0x060004BA  slot 65535  RVA 0x020554B4
    protected void LoadDefaultSettings();
    // 0x060004BB  slot 65535  RVA 0x02055720
    protected void GetSpecialCharacters(TMPro.TMP_FontAsset fontAsset);
    // 0x060004BC  slot 65535  RVA 0x0205574C
    protected void GetEllipsisSpecialCharacter(TMPro.TMP_FontAsset fontAsset);
    // 0x060004BD  slot 65535  RVA 0x02054E04
    protected void GetUnderlineSpecialCharacter(TMPro.TMP_FontAsset fontAsset);
    // 0x060004BE  slot 65535  RVA 0x020559D4
    protected void ReplaceTagWithCharacter(int[] chars, int insertionIndex, int tagLength, char c);
    // 0x060004BF  slot 65535  RVA 0x02055A58
    protected TMPro.TMP_FontAsset GetFontAssetForWeight(int fontWeight);
    // 0x060004C0  slot 65535  RVA 0x02055ADC
    internal TMPro.TMP_TextElement GetTextElement(uint unicode, TMPro.TMP_FontAsset fontAsset, TMPro.FontStyles fontStyle, TMPro.FontWeight fontWeight, bool isUsingAlternativeTypeface);
    // 0x060004C1  slot 127  RVA 0x02055F40
    protected virtual void SetActiveSubMeshes(bool state);
    // 0x060004C2  slot 128  RVA 0x02055F44
    protected virtual void DestroySubMeshObjects();
    // 0x060004C3  slot 129  RVA 0x02055F48
    public virtual void ClearMesh();
    // 0x060004C4  slot 130  RVA 0x02055F4C
    public virtual void ClearMesh(bool uploadGeometry);
    // 0x060004C5  slot 131  RVA 0x02055F50
    public virtual string GetParsedText();
    // 0x060004C6  slot 65535  RVA 0x02041A48
    internal bool IsSelfOrLinkedAncestor(TMPro.TMP_Text targetTextComponent);
    // 0x060004C7  slot 65535  RVA 0x0204191C
    internal void ReleaseLinkedTextComponent(TMPro.TMP_Text targetTextComponent);
    // 0x060004C8  slot 65535  RVA 0x02054F70
    protected UnityEngine.Vector2 PackUV(float x, float y, float scale);
    // 0x060004C9  slot 65535  RVA 0x02056058
    protected float PackUV(float x, float y);
    // 0x060004CA  slot 132  RVA 0x020560B8
    internal abstract void InternalUpdate();
    // 0x060004CB  slot 65535  RVA 0x020560BC
    protected int HexToInt(char hex);
    // 0x060004CC  slot 65535  RVA 0x020560E8
    protected int GetUTF16(string text, int i);
    // 0x060004CD  slot 65535  RVA 0x0204621C
    protected int GetUTF16(int[] text, int i);
    // 0x060004CE  slot 65535  RVA 0x0205619C
    internal int GetUTF16(uint[] text, int i);
    // 0x060004CF  slot 65535  RVA 0x02056258
    protected int GetUTF16(System.Text.StringBuilder text, int i);
    // 0x060004D0  slot 65535  RVA 0x020449AC
    private int GetUTF16(TextBackingContainer text, int i);
    // 0x060004D1  slot 65535  RVA 0x0205630C
    protected int GetUTF32(string text, int i);
    // 0x060004D2  slot 65535  RVA 0x020462D8
    protected int GetUTF32(int[] text, int i);
    // 0x060004D3  slot 65535  RVA 0x02056450
    internal int GetUTF32(uint[] text, int i);
    // 0x060004D4  slot 65535  RVA 0x0205659C
    protected int GetUTF32(System.Text.StringBuilder text, int i);
    // 0x060004D5  slot 65535  RVA 0x02044A58
    private int GetUTF32(TextBackingContainer text, int i);
    // 0x060004D6  slot 65535  RVA 0x020566E0
    protected UnityEngine.Color32 HexCharsToColor(char[] hexChars, int tagCount);
    // 0x060004D7  slot 65535  RVA 0x02056B38
    protected UnityEngine.Color32 HexCharsToColor(char[] hexChars, int startIndex, int length);
    // 0x060004D8  slot 65535  RVA 0x02056DB0
    private int GetAttributeParameters(char[] chars, int startIndex, int length, float[] parameters);
    // 0x060004D9  slot 65535  RVA 0x02057000
    protected float ConvertToFloat(char[] chars, int startIndex, int length);
    // 0x060004DA  slot 65535  RVA 0x02056E70
    protected float ConvertToFloat(char[] chars, int startIndex, int length, int lastIndex);
    // 0x060004DB  slot 65535  RVA 0x02049AD8
    internal bool ValidateHtmlTag(UnicodeChar[] chars, int startIndex, int endIndex);
    // 0x060004DC  slot 65535  RVA 0x02057024
    protected void .ctor();
    // 0x060004DD  slot 65535  RVA 0x020579BC
    private static void .cctor();
    // 0x170000E9
    public T text { get; set; }
    // 0x170000EA
    public T textPreprocessor { get; set; }
    // 0x170000EB
    public T isRightToLeftText { get; set; }
    // 0x170000EC
    public T font { get; set; }
    // 0x170000ED
    public T fontSharedMaterial { get; set; }
    // 0x170000EE
    public T fontSharedMaterials { get; set; }
    // 0x170000EF
    public TProcessor fontMaterial { get; set; }
    // 0x170000F0
    public FieldType fontMaterials { get; set; }
    // 0x170000F1
    public ReturnType color { get; set; }
    // 0x170000F2
    public FieldType alpha { get; set; }
    // 0x170000F3
    public FieldType enableVertexGradient { get; set; }
    // 0x170000F4
    public ReturnType colorGradient { get; set; }
    // 0x170000F5
    public ReturnType colorGradientPreset { get; set; }
    // 0x170000F6
    public T spriteAsset { get; set; }
    // 0x170000F7
    public FieldType tintAllSprites { get; set; }
    // 0x170000F8
    public FieldType styleSheet { get; set; }
    // 0x170000F9
    public T textStyle { get; set; }
    // 0x170000FA
    public T overrideColorTags { get; set; }
    // 0x170000FB
    public T faceColor { get; set; }
    // 0x170000FC
    public T outlineColor { get; set; }
    // 0x170000FD
    public T outlineWidth { get; set; }
    // 0x170000FE
    public T fontSize { get; set; }
    // 0x170000FF
    public T fontWeight { get; set; }
    // 0x17000100
    public T pixelsPerUnit { get; set; }
    // 0x17000101
    public T enableAutoSizing { get; set; }
    // 0x17000102
    public T fontSizeMin { get; set; }
    // 0x17000103
    public T fontSizeMax { get; set; }
    // 0x17000104
    public T fontStyle { get; set; }
    // 0x17000105
    public T isUsingBold { get; set; }
    // 0x17000106
    public T horizontalAlignment { get; set; }
    // 0x17000107
    public T verticalAlignment { get; set; }
    // 0x17000108
    public T alignment { get; set; }
    // 0x17000109
    public T characterSpacing { get; set; }
    // 0x1700010A
    public T wordSpacing { get; set; }
    // 0x1700010B
    public T lineSpacing { get; set; }
    // 0x1700010C
    public T lineSpacingAdjustment { get; set; }
    // 0x1700010D
    public T paragraphSpacing { get; set; }
    // 0x1700010E
    public T characterWidthAdjustment { get; set; }
    // 0x1700010F
    public T enableWordWrapping { get; set; }
    // 0x17000110
    public T wordWrappingRatios { get; set; }
    // 0x17000111
    public T overflowMode { get; set; }
    // 0x17000112
    public T isTextOverflowing { get; set; }
    // 0x17000113
    public T firstOverflowCharacterIndex { get; set; }
    // 0x17000114
    public T linkedTextComponent { get; set; }
    // 0x17000115
    public T isTextTruncated { get; set; }
    // 0x17000116
    public T enableKerning { get; set; }
    // 0x17000117
    public T extraPadding { get; set; }
    // 0x17000118
    public T richText { get; set; }
    // 0x17000119
    public T parseCtrlCharacters { get; set; }
    // 0x1700011A
    public T isOverlay { get; set; }
    // 0x1700011B
    public T isOrthographic { get; set; }
    // 0x1700011C
    public T enableCulling { get; set; }
    // 0x1700011D
    public T ignoreVisibility { get; set; }
    // 0x1700011E
    public T horizontalMapping { get; set; }
    // 0x1700011F
    public T verticalMapping { get; set; }
    // 0x17000120
    public T mappingUvLineOffset { get; set; }
    // 0x17000121
    public TResult renderMode { get; set; }
    // 0x17000122
    public TStateMachine geometrySortingOrder { get; set; }
    // 0x17000123
    public TStateMachine isTextObjectScaleStatic { get; set; }
    // 0x17000124
    public T vertexBufferAutoSizeReduction { get; set; }
    // 0x17000125
    public T firstVisibleCharacter { get; set; }
    // 0x17000126
    public TStateMachine maxVisibleCharacters { get; set; }
    // 0x17000127
    public T maxVisibleWords { get; set; }
    // 0x17000128
    public T maxVisibleLines { get; set; }
    // 0x17000129
    public T useMaxVisibleDescender { get; set; }
    // 0x1700012A
    public K pageToDisplay { get; set; }
    // 0x1700012B
    public K margin { get; set; }
    // 0x1700012C
    public K textInfo { get; set; }
    // 0x1700012D
    public T havePropertiesChanged { get; set; }
    // 0x1700012E
    public T isUsingLegacyAnimationComponent { get; set; }
    // 0x1700012F
    public K transform { get; set; }
    // 0x17000130
    public T rectTransform { get; set; }
    // 0x17000131
    public T autoSizeTextContainer { get; set; }
    // 0x17000132
    public T mesh { get; set; }
    // 0x17000133
    public T isVolumetricText { get; set; }
    // 0x17000134
    public T bounds { get; set; }
    // 0x17000135
    public T textBounds { get; set; }
    // 0x17000136
    public ObjectT spriteAnimator { get; set; }
    // 0x17000137
    public ObjectT flexibleHeight { get; set; }
    // 0x17000138
    public TEnum flexibleWidth { get; set; }
    // 0x17000139
    public TEnum minWidth { get; set; }
    // 0x1700013A
    public T1 minHeight { get; set; }
    // 0x1700013B
    public TParam maxWidth { get; set; }
    // 0x1700013C
    public TId maxHeight { get; set; }
    // 0x1700013D
    public TEnum layoutElement { get; set; }
    // 0x1700013E
    public TEnum preferredWidth { get; set; }
    // 0x1700013F
    public T preferredHeight { get; set; }
    // 0x17000140
    public T renderedWidth { get; set; }
    // 0x17000141
    public T renderedHeight { get; set; }
    // 0x17000142
    public T layoutPriority { get; set; }
    // 0x14000001
    public event System.Func<int, string, TMPro.TMP_FontAsset> OnFontAssetRequest;
    // 0x14000002
    public event System.Func<int, string, TMPro.TMP_SpriteAsset> OnSpriteAssetRequest;
    // 0x14000003
    public event System.Action<TMPro.TMP_TextInfo> OnPreRenderText;
  }
}

namespace TMPro
{
  // token 0x02000082
  public sealed enum TextElementType
  {
    // 0x040004BE
    byte value__;
    // 0x040004BF
    TMPro.TextElementType Character;
    // 0x040004C0
    TMPro.TextElementType Sprite;
  }
}

namespace TMPro
{
  // token 0x02000083
  public class TMP_TextElement
  {
    // 0x040004C1
    TMPro.TextElementType m_ElementType;
    // 0x040004C2
    uint m_Unicode;
    // 0x040004C3
    TMPro.TMP_Asset m_TextAsset;
    // 0x040004C4
    UnityEngine.TextCore.Glyph m_Glyph;
    // 0x040004C5
    uint m_GlyphIndex;
    // 0x040004C6
    float m_Scale;
    // 0x060004EA  slot 65535  RVA 0x02DE926C
    public TMPro.TextElementType get_elementType();
    // 0x060004EB  slot 65535  RVA 0x02DE9274
    public uint get_unicode();
    // 0x060004EC  slot 65535  RVA 0x02DE927C
    public void set_unicode(uint value);
    // 0x060004ED  slot 65535  RVA 0x02DE9284
    public TMPro.TMP_Asset get_textAsset();
    // 0x060004EE  slot 65535  RVA 0x02DE928C
    public void set_textAsset(TMPro.TMP_Asset value);
    // 0x060004EF  slot 65535  RVA 0x02DE9294
    public UnityEngine.TextCore.Glyph get_glyph();
    // 0x060004F0  slot 65535  RVA 0x02DE929C
    public void set_glyph(UnityEngine.TextCore.Glyph value);
    // 0x060004F1  slot 65535  RVA 0x02DE92A4
    public uint get_glyphIndex();
    // 0x060004F2  slot 65535  RVA 0x02DE92AC
    public void set_glyphIndex(uint value);
    // 0x060004F3  slot 65535  RVA 0x02DE92B4
    public float get_scale();
    // 0x060004F4  slot 65535  RVA 0x02DE92BC
    public void set_scale(float value);
    // 0x060004F5  slot 65535  RVA 0x02DE92C4
    public void .ctor();
    // 0x17000146
    public T elementType { get; set; }
    // 0x17000147
    public T unicode { get; set; }
    // 0x17000148
    public T textAsset { get; set; }
    // 0x17000149
    public T glyph { get; set; }
    // 0x1700014A
    public T glyphIndex { get; set; }
    // 0x1700014B
    public T scale { get; set; }
  }
}

namespace TMPro
{
  // token 0x02000084
  public class TMP_TextElement_Legacy
  {
    // 0x040004C7
    int id;
    // 0x040004C8
    float x;
    // 0x040004C9
    float y;
    // 0x040004CA
    float width;
    // 0x040004CB
    float height;
    // 0x040004CC
    float xOffset;
    // 0x040004CD
    float yOffset;
    // 0x040004CE
    float xAdvance;
    // 0x040004CF
    float scale;
    // 0x060004F6  slot 65535  RVA 0x02DE92CC
    public void .ctor();
  }
}

namespace TMPro
{
  // token 0x02000085
  public class TMP_TextInfo
  {
    // 0x040004D0
    UnityEngine.Vector2 k_InfinityVectorPositive;
    // 0x040004D1
    UnityEngine.Vector2 k_InfinityVectorNegative;
    // 0x040004D2
    TMPro.TMP_Text textComponent;
    // 0x040004D3
    int characterCount;
    // 0x040004D4
    int spriteCount;
    // 0x040004D5
    int spaceCount;
    // 0x040004D6
    int wordCount;
    // 0x040004D7
    int linkCount;
    // 0x040004D8
    int lineCount;
    // 0x040004D9
    int pageCount;
    // 0x040004DA
    int materialCount;
    // 0x040004DB
    TMPro.TMP_CharacterInfo[] characterInfo;
    // 0x040004DC
    TMPro.TMP_WordInfo[] wordInfo;
    // 0x040004DD
    TMPro.TMP_LinkInfo[] linkInfo;
    // 0x040004DE
    TMPro.TMP_LineInfo[] lineInfo;
    // 0x040004DF
    TMPro.TMP_PageInfo[] pageInfo;
    // 0x040004E0
    TMPro.TMP_MeshInfo[] meshInfo;
    // 0x040004E1
    TMPro.TMP_MeshInfo[] m_CachedMeshInfo;
    // 0x060004F7  slot 65535  RVA 0x02DE92D4
    public void .ctor();
    // 0x060004F8  slot 65535  RVA 0x02DE93E8
    internal void .ctor(int characterCount);
    // 0x060004F9  slot 65535  RVA 0x02DE9508
    public void .ctor(TMPro.TMP_Text textComponent);
    // 0x060004FA  slot 65535  RVA 0x02DE9670
    public void Clear();
    // 0x060004FB  slot 65535  RVA 0x02DE96D4
    internal void ClearAllData();
    // 0x060004FC  slot 65535  RVA 0x02DE97EC
    public void ClearMeshInfo(bool updateMesh);
    // 0x060004FD  slot 65535  RVA 0x02DE986C
    public void ClearAllMeshInfo();
    // 0x060004FE  slot 65535  RVA 0x02DE98E8
    public void ResetVertexLayout(bool isVolumetric);
    // 0x060004FF  slot 65535  RVA 0x02DE996C
    public void ClearUnusedVertices(TMPro.MaterialReference[] materials);
    // 0x06000500  slot 65535  RVA 0x02DE99E8
    public void ClearLineInfo();
    // 0x06000501  slot 65535  RVA 0x02DE9C3C
    internal void ClearPageInfo();
    // 0x06000502  slot 65535  RVA 0x02DE9D74
    public TMPro.TMP_MeshInfo[] CopyMeshInfoVertexData();
    // 0x06000503  slot 65535  no body
    public static void Resize(T[] array, int size);
    // 0x06000504  slot 65535  no body
    public static void Resize(T[] array, int size, bool isBlockAllocated);
    // 0x06000505  slot 65535  RVA 0x02DEA160
    private static void .cctor();
  }
}

namespace TMPro
{
  // token 0x02000086
  public class TMP_TextParsingUtilities
  {
    // 0x040004E2
    TMPro.TMP_TextParsingUtilities s_Instance;
    // 0x040004E3
    string k_LookupStringL;
    // 0x040004E4
    string k_LookupStringU;
    // 0x06000506  slot 65535  RVA 0x02DEA1D0
    private static void .cctor();
    // 0x06000507  slot 65535  RVA 0x02DEA238
    public static TMPro.TMP_TextParsingUtilities get_instance();
    // 0x06000508  slot 65535  RVA 0x02DEA29C
    public static int GetHashCode(string s);
    // 0x06000509  slot 65535  RVA 0x02DEA3E4
    public static int GetHashCodeCaseSensitive(string s);
    // 0x0600050A  slot 65535  RVA 0x02DEA45C
    public static char ToLowerASCIIFast(char c);
    // 0x0600050B  slot 65535  RVA 0x02DEA36C
    public static char ToUpperASCIIFast(char c);
    // 0x0600050C  slot 65535  RVA 0x02DEA4D4
    public static uint ToUpperASCIIFast(uint c);
    // 0x0600050D  slot 65535  RVA 0x02DEA54C
    public static uint ToLowerASCIIFast(uint c);
    // 0x0600050E  slot 65535  RVA 0x02DEA5C4
    public static bool IsHighSurrogate(uint c);
    // 0x0600050F  slot 65535  RVA 0x02DEA5D8
    public static bool IsLowSurrogate(uint c);
    // 0x06000510  slot 65535  RVA 0x02DEA5EC
    internal static uint ConvertToUTF32(uint highSurrogate, uint lowSurrogate);
    // 0x06000511  slot 65535  RVA 0x02DEA230
    public void .ctor();
    // 0x1700014C
    public T instance { get; set; }
  }
}

namespace TMPro
{
  // token 0x02000087
  public sealed struct TMP_FontStyleStack
  {
    // 0x040004E5
    byte bold;
    // 0x040004E6
    byte italic;
    // 0x040004E7
    byte underline;
    // 0x040004E8
    byte strikethrough;
    // 0x040004E9
    byte highlight;
    // 0x040004EA
    byte superscript;
    // 0x040004EB
    byte subscript;
    // 0x040004EC
    byte uppercase;
    // 0x040004ED
    byte lowercase;
    // 0x040004EE
    byte smallcaps;
    // 0x06000512  slot 65535  RVA 0x037288A0
    public void Clear();
    // 0x06000513  slot 65535  RVA 0x037288AC
    public byte Add(TMPro.FontStyles style);
    // 0x06000514  slot 65535  RVA 0x037289A4
    public byte Remove(TMPro.FontStyles style);
  }
}

namespace TMPro
{
  // token 0x02000088
  public sealed struct TMP_TextProcessingStack`1
  {
    // 0x040004EF
    T[] itemStack;
    // 0x040004F0
    int index;
    // 0x040004F1
    T m_DefaultItem;
    // 0x040004F2
    int m_Capacity;
    // 0x040004F3
    int m_RolloverSize;
    // 0x040004F4
    int m_Count;
    // 0x040004F5
    int k_DefaultCapacity;
    // 0x06000515  slot 65535  no body
    public void .ctor(T[] stack);
    // 0x06000516  slot 65535  no body
    public void .ctor(int capacity);
    // 0x06000517  slot 65535  no body
    public void .ctor(int capacity, int rolloverSize);
    // 0x06000518  slot 65535  no body
    public int get_Count();
    // 0x06000519  slot 65535  no body
    public T get_current();
    // 0x0600051A  slot 65535  no body
    public int get_rolloverSize();
    // 0x0600051B  slot 65535  no body
    public void set_rolloverSize(int value);
    // 0x0600051C  slot 65535  no body
    internal static void SetDefault(TMPro.TMP_TextProcessingStack<T>[] stack, T item);
    // 0x0600051D  slot 65535  no body
    public void Clear();
    // 0x0600051E  slot 65535  no body
    public void SetDefault(T item);
    // 0x0600051F  slot 65535  no body
    public void Add(T item);
    // 0x06000520  slot 65535  no body
    public T Remove();
    // 0x06000521  slot 65535  no body
    public void Push(T item);
    // 0x06000522  slot 65535  no body
    public T Pop();
    // 0x06000523  slot 65535  no body
    public T Peek();
    // 0x06000524  slot 65535  no body
    public T CurrentItem();
    // 0x06000525  slot 65535  no body
    public T PreviousItem();
    // 0x1700014D
    public T Count { get; set; }
    // 0x1700014E
    public T current { get; set; }
    // 0x1700014F
    public T rolloverSize { get; set; }
  }
}

namespace TMPro
{
  // token 0x02000089
  public sealed enum CaretPosition
  {
    // 0x040004F6
    int value__;
    // 0x040004F7
    TMPro.CaretPosition None;
    // 0x040004F8
    TMPro.CaretPosition Left;
    // 0x040004F9
    TMPro.CaretPosition Right;
  }
}

namespace TMPro
{
  // token 0x0200008A
  public sealed struct CaretInfo
  {
    // 0x040004FA
    int index;
    // 0x040004FB
    TMPro.CaretPosition position;
    // 0x06000526  slot 65535  RVA 0x02BCB290
    public void .ctor(int index, TMPro.CaretPosition position);
  }
}

  // token 0x0200008C
  private sealed struct LineSegment
  {
    // 0x040004FF
    UnityEngine.Vector3 Point1;
    // 0x04000500
    UnityEngine.Vector3 Point2;
    // 0x06000540  slot 65535  RVA 0x04E1818C
    public void .ctor(UnityEngine.Vector3 p1, UnityEngine.Vector3 p2);
  }

namespace TMPro
{
  // token 0x0200008B
  public sealed interface TMP_TextUtilities
  {
    // 0x040004FC
    UnityEngine.Vector3[] m_rectWorldCorners;
    // 0x040004FD
    string k_lookupStringL;
    // 0x040004FE
    string k_lookupStringU;
    // 0x06000527  slot 65535  RVA 0x02DEA600
    public static int GetCursorIndexFromPosition(TMPro.TMP_Text textComponent, UnityEngine.Vector3 position, UnityEngine.Camera camera);
    // 0x06000528  slot 65535  RVA 0x02DEACA8
    public static int GetCursorIndexFromPosition(TMPro.TMP_Text textComponent, UnityEngine.Vector3 position, UnityEngine.Camera camera, TMPro.CaretPosition cursor);
    // 0x06000529  slot 65535  RVA 0x02DEAEA4
    public static int FindNearestLine(TMPro.TMP_Text text, UnityEngine.Vector3 position, UnityEngine.Camera camera);
    // 0x0600052A  slot 65535  RVA 0x02DEB040
    public static int FindNearestCharacterOnLine(TMPro.TMP_Text text, UnityEngine.Vector3 position, int line, UnityEngine.Camera camera, bool visibleOnly);
    // 0x0600052B  slot 65535  RVA 0x02DEB584
    public static bool IsIntersectingRectTransform(UnityEngine.RectTransform rectTransform, UnityEngine.Vector3 position, UnityEngine.Camera camera);
    // 0x0600052C  slot 65535  RVA 0x02DEB6B4
    public static int FindIntersectingCharacter(TMPro.TMP_Text text, UnityEngine.Vector3 position, UnityEngine.Camera camera, bool visibleOnly);
    // 0x0600052D  slot 65535  RVA 0x02DEA778
    public static int FindNearestCharacter(TMPro.TMP_Text text, UnityEngine.Vector3 position, UnityEngine.Camera camera, bool visibleOnly);
    // 0x0600052E  slot 65535  RVA 0x02DEB8DC
    public static int FindIntersectingWord(TMPro.TMP_Text text, UnityEngine.Vector3 position, UnityEngine.Camera camera);
    // 0x0600052F  slot 65535  RVA 0x02DEBD74
    public static int FindNearestWord(TMPro.TMP_Text text, UnityEngine.Vector3 position, UnityEngine.Camera camera);
    // 0x06000530  slot 65535  RVA 0x02DEC4B0
    public static int FindIntersectingLine(TMPro.TMP_Text text, UnityEngine.Vector3 position, UnityEngine.Camera camera);
    // 0x06000531  slot 65535  RVA 0x02DEC61C
    public static int FindIntersectingLink(TMPro.TMP_Text text, UnityEngine.Vector3 position, UnityEngine.Camera camera);
    // 0x06000532  slot 65535  RVA 0x02DEC968
    public static int FindNearestLink(TMPro.TMP_Text text, UnityEngine.Vector3 position, UnityEngine.Camera camera);
    // 0x06000533  slot 65535  RVA 0x02DEB3FC
    private static bool PointIntersectRectangle(UnityEngine.Vector3 m, UnityEngine.Vector3 a, UnityEngine.Vector3 b, UnityEngine.Vector3 c, UnityEngine.Vector3 d);
    // 0x06000534  slot 65535  RVA 0x02DEAAF0
    public static bool ScreenPointToWorldPointInRectangle(UnityEngine.Transform transform, UnityEngine.Vector2 screenPoint, UnityEngine.Camera cam, UnityEngine.Vector3 worldPoint);
    // 0x06000535  slot 65535  RVA 0x02DED0B4
    private static bool IntersectLinePlane(LineSegment line, UnityEngine.Vector3 point, UnityEngine.Vector3 normal, UnityEngine.Vector3 intersectingPoint);
    // 0x06000536  slot 65535  RVA 0x02DEB4BC
    public static float DistanceToLine(UnityEngine.Vector3 a, UnityEngine.Vector3 b, UnityEngine.Vector3 point);
    // 0x06000537  slot 65535  RVA 0x02DED1FC
    public static char ToLowerFast(char c);
    // 0x06000538  slot 65535  RVA 0x02DED274
    public static char ToUpperFast(char c);
    // 0x06000539  slot 65535  RVA 0x02DED2EC
    internal static uint ToUpperASCIIFast(uint c);
    // 0x0600053A  slot 65535  RVA 0x02DED364
    public static int GetHashCode(string s);
    // 0x0600053B  slot 65535  RVA 0x02DED434
    public static int GetSimpleHashCode(string s);
    // 0x0600053C  slot 65535  RVA 0x02DED4AC
    public static uint GetSimpleHashCodeLowercase(string s);
    // 0x0600053D  slot 65535  RVA 0x02DED57C
    public static int HexToInt(char hex);
    // 0x0600053E  slot 65535  RVA 0x02DED5A8
    public static int StringHexToInt(string s);
    // 0x0600053F  slot 65535  RVA 0x02DED6B8
    private static void .cctor();
  }
}

namespace TMPro
{
  // token 0x0200008D
  public class TMP_UpdateManager
  {
    // 0x04000501
    TMPro.TMP_UpdateManager s_Instance;
    // 0x04000502
    System.Collections.Generic.HashSet<int> m_LayoutQueueLookup;
    // 0x04000503
    System.Collections.Generic.List<TMPro.TMP_Text> m_LayoutRebuildQueue;
    // 0x04000504
    System.Collections.Generic.HashSet<int> m_GraphicQueueLookup;
    // 0x04000505
    System.Collections.Generic.List<TMPro.TMP_Text> m_GraphicRebuildQueue;
    // 0x04000506
    System.Collections.Generic.HashSet<int> m_InternalUpdateLookup;
    // 0x04000507
    System.Collections.Generic.List<TMPro.TMP_Text> m_InternalUpdateQueue;
    // 0x04000508
    System.Collections.Generic.HashSet<int> m_CullingUpdateLookup;
    // 0x04000509
    System.Collections.Generic.List<TMPro.TMP_Text> m_CullingUpdateQueue;
    // 0x0400050A
    Unity.Profiling.ProfilerMarker k_RegisterTextObjectForUpdateMarker;
    // 0x0400050B
    Unity.Profiling.ProfilerMarker k_RegisterTextElementForGraphicRebuildMarker;
    // 0x0400050C
    Unity.Profiling.ProfilerMarker k_RegisterTextElementForCullingUpdateMarker;
    // 0x0400050D
    Unity.Profiling.ProfilerMarker k_UnregisterTextObjectForUpdateMarker;
    // 0x0400050E
    Unity.Profiling.ProfilerMarker k_UnregisterTextElementForGraphicRebuildMarker;
    // 0x06000541  slot 65535  RVA 0x02DED724
    private static TMPro.TMP_UpdateManager get_instance();
    // 0x06000542  slot 65535  RVA 0x02DED7E0
    private void .ctor();
    // 0x06000543  slot 65535  RVA 0x02DED988
    internal static void RegisterTextObjectForUpdate(TMPro.TMP_Text textObject);
    // 0x06000544  slot 65535  RVA 0x02DED9F4
    private void InternalRegisterTextObjectForUpdate(TMPro.TMP_Text textObject);
    // 0x06000545  slot 65535  RVA 0x02DEDAD4
    public static void RegisterTextElementForLayoutRebuild(TMPro.TMP_Text element);
    // 0x06000546  slot 65535  RVA 0x02DEDB40
    private void InternalRegisterTextElementForLayoutRebuild(TMPro.TMP_Text element);
    // 0x06000547  slot 65535  RVA 0x02DEDC20
    public static void RegisterTextElementForGraphicRebuild(TMPro.TMP_Text element);
    // 0x06000548  slot 65535  RVA 0x02DEDC8C
    private void InternalRegisterTextElementForGraphicRebuild(TMPro.TMP_Text element);
    // 0x06000549  slot 65535  RVA 0x02DEDD6C
    public static void RegisterTextElementForCullingUpdate(TMPro.TMP_Text element);
    // 0x0600054A  slot 65535  RVA 0x02DEDDD8
    private void InternalRegisterTextElementForCullingUpdate(TMPro.TMP_Text element);
    // 0x0600054B  slot 65535  RVA 0x02DEDEB8
    private void OnCameraPreCull();
    // 0x0600054C  slot 65535  RVA 0x02DEDEBC
    private void DoRebuilds();
    // 0x0600054D  slot 65535  RVA 0x02DEE138
    internal static void UnRegisterTextObjectForUpdate(TMPro.TMP_Text textObject);
    // 0x0600054E  slot 65535  RVA 0x02DEE248
    public static void UnRegisterTextElementForRebuild(TMPro.TMP_Text element);
    // 0x0600054F  slot 65535  RVA 0x02DEE2D4
    private void InternalUnRegisterTextElementForGraphicRebuild(TMPro.TMP_Text element);
    // 0x06000550  slot 65535  RVA 0x02DEE378
    private void InternalUnRegisterTextElementForLayoutRebuild(TMPro.TMP_Text element);
    // 0x06000551  slot 65535  RVA 0x02DEE1A4
    private void InternalUnRegisterTextObjectForUpdate(TMPro.TMP_Text textObject);
    // 0x06000552  slot 65535  RVA 0x02DEE41C
    private static void .cctor();
    // 0x17000150
    public T instance { get; set; }
  }
}

namespace TMPro
{
  // token 0x0200008E
  public class TMP_UpdateRegistry
  {
    // 0x0400050F
    TMPro.TMP_UpdateRegistry s_Instance;
    // 0x04000510
    System.Collections.Generic.List<UnityEngine.UI.ICanvasElement> m_LayoutRebuildQueue;
    // 0x04000511
    System.Collections.Generic.HashSet<int> m_LayoutQueueLookup;
    // 0x04000512
    System.Collections.Generic.List<UnityEngine.UI.ICanvasElement> m_GraphicRebuildQueue;
    // 0x04000513
    System.Collections.Generic.HashSet<int> m_GraphicQueueLookup;
    // 0x06000553  slot 65535  RVA 0x02DEE574
    public static TMPro.TMP_UpdateRegistry get_instance();
    // 0x06000554  slot 65535  RVA 0x02DEE5EC
    protected void .ctor();
    // 0x06000555  slot 65535  RVA 0x02DEE734
    public static void RegisterCanvasElementForLayoutRebuild(UnityEngine.UI.ICanvasElement element);
    // 0x06000556  slot 65535  RVA 0x02DEE760
    private bool InternalRegisterCanvasElementForLayoutRebuild(UnityEngine.UI.ICanvasElement element);
    // 0x06000557  slot 65535  RVA 0x02DEE880
    public static void RegisterCanvasElementForGraphicRebuild(UnityEngine.UI.ICanvasElement element);
    // 0x06000558  slot 65535  RVA 0x02DEE8AC
    private bool InternalRegisterCanvasElementForGraphicRebuild(UnityEngine.UI.ICanvasElement element);
    // 0x06000559  slot 65535  RVA 0x02DEE9CC
    private void PerformUpdateForCanvasRendererObjects();
    // 0x0600055A  slot 65535  RVA 0x02DEEC38
    private void PerformUpdateForMeshRendererObjects();
    // 0x0600055B  slot 65535  RVA 0x02DEECAC
    public static void UnRegisterCanvasElementForRebuild(UnityEngine.UI.ICanvasElement element);
    // 0x0600055C  slot 65535  RVA 0x02DEECE8
    private void InternalUnRegisterCanvasElementForLayoutRebuild(UnityEngine.UI.ICanvasElement element);
    // 0x0600055D  slot 65535  RVA 0x02DEEDD0
    private void InternalUnRegisterCanvasElementForGraphicRebuild(UnityEngine.UI.ICanvasElement element);
    // 0x17000151
    public T instance { get; set; }
  }
}

namespace TMPro
{
  // token 0x0200008F
  public sealed enum Compute_DistanceTransform_EventTypes
  {
    // 0x04000514
    int value__;
    // 0x04000515
    TMPro.Compute_DistanceTransform_EventTypes Processing;
    // 0x04000516
    TMPro.Compute_DistanceTransform_EventTypes Completed;
  }
}

namespace TMPro
{
  // token 0x02000090
  public sealed interface TMPro_EventManager
  {
    // 0x04000517
    TMPro.FastAction<object, TMPro.Compute_DT_EventArgs> COMPUTE_DT_EVENT;
    // 0x04000518
    TMPro.FastAction<bool, UnityEngine.Material> MATERIAL_PROPERTY_EVENT;
    // 0x04000519
    TMPro.FastAction<bool, UnityEngine.Object> FONT_PROPERTY_EVENT;
    // 0x0400051A
    TMPro.FastAction<bool, UnityEngine.Object> SPRITE_ASSET_PROPERTY_EVENT;
    // 0x0400051B
    TMPro.FastAction<bool, UnityEngine.Object> TEXTMESHPRO_PROPERTY_EVENT;
    // 0x0400051C
    TMPro.FastAction<UnityEngine.GameObject, UnityEngine.Material, UnityEngine.Material> DRAG_AND_DROP_MATERIAL_EVENT;
    // 0x0400051D
    TMPro.FastAction<bool> TEXT_STYLE_PROPERTY_EVENT;
    // 0x0400051E
    TMPro.FastAction<UnityEngine.Object> COLOR_GRADIENT_PROPERTY_EVENT;
    // 0x0400051F
    TMPro.FastAction TMP_SETTINGS_PROPERTY_EVENT;
    // 0x04000520
    TMPro.FastAction RESOURCE_LOAD_EVENT;
    // 0x04000521
    TMPro.FastAction<bool, UnityEngine.Object> TEXTMESHPRO_UGUI_PROPERTY_EVENT;
    // 0x04000522
    TMPro.FastAction<UnityEngine.Object> TEXT_CHANGED_EVENT;
    // 0x0600055E  slot 65535  RVA 0x02DEF020
    public static void ON_MATERIAL_PROPERTY_CHANGED(bool isChanged, UnityEngine.Material mat);
    // 0x0600055F  slot 65535  RVA 0x02DEF0BC
    public static void ON_FONT_PROPERTY_CHANGED(bool isChanged, UnityEngine.Object obj);
    // 0x06000560  slot 65535  RVA 0x02DEF158
    public static void ON_SPRITE_ASSET_PROPERTY_CHANGED(bool isChanged, UnityEngine.Object obj);
    // 0x06000561  slot 65535  RVA 0x02DEF1F4
    public static void ON_TEXTMESHPRO_PROPERTY_CHANGED(bool isChanged, UnityEngine.Object obj);
    // 0x06000562  slot 65535  RVA 0x02DEF290
    public static void ON_DRAG_AND_DROP_MATERIAL_CHANGED(UnityEngine.GameObject sender, UnityEngine.Material currentMaterial, UnityEngine.Material newMaterial);
    // 0x06000563  slot 65535  RVA 0x02DEF334
    public static void ON_TEXT_STYLE_PROPERTY_CHANGED(bool isChanged);
    // 0x06000564  slot 65535  RVA 0x02DEF3C0
    public static void ON_COLOR_GRADIENT_PROPERTY_CHANGED(UnityEngine.Object obj);
    // 0x06000565  slot 65535  RVA 0x02DEF44C
    public static void ON_TEXT_CHANGED(UnityEngine.Object obj);
    // 0x06000566  slot 65535  RVA 0x02DEF4D8
    public static void ON_TMP_SETTINGS_CHANGED();
    // 0x06000567  slot 65535  RVA 0x02DEF548
    public static void ON_RESOURCES_LOADED();
    // 0x06000568  slot 65535  RVA 0x02DEF5B8
    public static void ON_TEXTMESHPRO_UGUI_PROPERTY_CHANGED(bool isChanged, UnityEngine.Object obj);
    // 0x06000569  slot 65535  RVA 0x02DEF654
    public static void ON_COMPUTE_DT_EVENT(object Sender, TMPro.Compute_DT_EventArgs e);
    // 0x0600056A  slot 65535  RVA 0x02DEF6F0
    private static void .cctor();
  }
}

namespace TMPro
{
  // token 0x02000091
  public class Compute_DT_EventArgs
  {
    // 0x04000523
    TMPro.Compute_DistanceTransform_EventTypes EventType;
    // 0x04000524
    float ProgressPercentage;
    // 0x04000525
    UnityEngine.Color[] Colors;
    // 0x0600056B  slot 65535  RVA 0x02BCB478
    public void .ctor(TMPro.Compute_DistanceTransform_EventTypes type, float progress);
    // 0x0600056C  slot 65535  RVA 0x02BCB4B4
    public void .ctor(TMPro.Compute_DistanceTransform_EventTypes type, UnityEngine.Color[] colors);
  }
}

namespace TMPro
{
  // token 0x02000092
  public sealed interface TMPro_ExtensionMethods
  {
    // 0x0600056D  slot 65535  RVA 0x02DEF9CC
    public static int[] ToIntArray(string text);
    // 0x0600056E  slot 65535  RVA 0x02DEFA8C
    public static string ArrayToString(char[] chars);
    // 0x0600056F  slot 65535  RVA 0x02DEFB4C
    public static string IntToString(int[] unicodes);
    // 0x06000570  slot 65535  RVA 0x02DEFC08
    internal static string UintToString(System.Collections.Generic.List<uint> unicodes);
    // 0x06000571  slot 65535  RVA 0x02DEFCF0
    public static string IntToString(int[] unicodes, int start, int length);
    // 0x06000572  slot 65535  no body
    public static int FindInstanceID(System.Collections.Generic.List<T> list, T target);
    // 0x06000573  slot 65535  RVA 0x02DEFE1C
    public static bool Compare(UnityEngine.Color32 a, UnityEngine.Color32 b);
    // 0x06000574  slot 65535  RVA 0x02DEFE60
    public static bool CompareRGB(UnityEngine.Color32 a, UnityEngine.Color32 b);
    // 0x06000575  slot 65535  RVA 0x02DEFE98
    public static bool Compare(UnityEngine.Color a, UnityEngine.Color b);
    // 0x06000576  slot 65535  RVA 0x02DEFEC8
    public static bool CompareRGB(UnityEngine.Color a, UnityEngine.Color b);
    // 0x06000577  slot 65535  RVA 0x02DEFEF0
    public static UnityEngine.Color32 Multiply(UnityEngine.Color32 c1, UnityEngine.Color32 c2);
    // 0x06000578  slot 65535  RVA 0x02DEFFB4
    public static UnityEngine.Color32 Tint(UnityEngine.Color32 c1, UnityEngine.Color32 c2);
    // 0x06000579  slot 65535  RVA 0x02DF0078
    public static UnityEngine.Color32 Tint(UnityEngine.Color32 c1, float tint);
    // 0x0600057A  slot 65535  RVA 0x02DF0190
    public static UnityEngine.Color MinAlpha(UnityEngine.Color c1, UnityEngine.Color c2);
    // 0x0600057B  slot 65535  RVA 0x02DF01C8
    public static bool Compare(UnityEngine.Vector3 v1, UnityEngine.Vector3 v2, int accuracy);
    // 0x0600057C  slot 65535  RVA 0x02DF0288
    public static bool Compare(UnityEngine.Quaternion q1, UnityEngine.Quaternion q2, int accuracy);
  }
}

namespace TMPro
{
  // token 0x02000093
  public sealed interface TMP_Math
  {
    // 0x04000526
    float FLOAT_MAX;
    // 0x04000527
    float FLOAT_MIN;
    // 0x04000528
    int INT_MAX;
    // 0x04000529
    int INT_MIN;
    // 0x0400052A
    float FLOAT_UNSET;
    // 0x0400052B
    int INT_UNSET;
    // 0x0400052C
    UnityEngine.Vector2 MAX_16BIT;
    // 0x0400052D
    UnityEngine.Vector2 MIN_16BIT;
    // 0x0600057D  slot 65535  RVA 0x02036A24
    public static bool Approximately(float a, float b);
    // 0x0600057E  slot 65535  RVA 0x02036A54
    public static int Mod(int a, int b);
    // 0x0600057F  slot 65535  RVA 0x02036A68
    private static void .cctor();
  }
}

namespace TMPro
{
  // token 0x02000094
  public sealed enum TMP_VertexDataUpdateFlags
  {
    // 0x0400052E
    int value__;
    // 0x0400052F
    TMPro.TMP_VertexDataUpdateFlags None;
    // 0x04000530
    TMPro.TMP_VertexDataUpdateFlags Vertices;
    // 0x04000531
    TMPro.TMP_VertexDataUpdateFlags Uv0;
    // 0x04000532
    TMPro.TMP_VertexDataUpdateFlags Uv2;
    // 0x04000533
    TMPro.TMP_VertexDataUpdateFlags Uv4;
    // 0x04000534
    TMPro.TMP_VertexDataUpdateFlags Colors32;
    // 0x04000535
    TMPro.TMP_VertexDataUpdateFlags All;
  }
}

namespace TMPro
{
  // token 0x02000095
  public sealed struct VertexGradient
  {
    // 0x04000536
    UnityEngine.Color topLeft;
    // 0x04000537
    UnityEngine.Color topRight;
    // 0x04000538
    UnityEngine.Color bottomLeft;
    // 0x04000539
    UnityEngine.Color bottomRight;
    // 0x06000580  slot 65535  RVA 0x04E15F58
    public void .ctor(UnityEngine.Color color);
    // 0x06000581  slot 65535  RVA 0x04E15F7C
    public void .ctor(UnityEngine.Color color0, UnityEngine.Color color1, UnityEngine.Color color2, UnityEngine.Color color3);
  }
}

namespace TMPro
{
  // token 0x02000096
  public sealed struct TMP_PageInfo
  {
    // 0x0400053A
    int firstCharacterIndex;
    // 0x0400053B
    int lastCharacterIndex;
    // 0x0400053C
    float ascender;
    // 0x0400053D
    float baseLine;
    // 0x0400053E
    float descender;
  }
}

namespace TMPro
{
  // token 0x02000097
  public sealed struct TMP_LinkInfo
  {
    // 0x0400053F
    TMPro.TMP_Text textComponent;
    // 0x04000540
    int hashCode;
    // 0x04000541
    int linkIdFirstCharacterIndex;
    // 0x04000542
    int linkIdLength;
    // 0x04000543
    int linkTextfirstCharacterIndex;
    // 0x04000544
    int linkTextLength;
    // 0x04000545
    char[] linkID;
    // 0x06000582  slot 65535  RVA 0x03734E80
    internal void SetLinkID(char[] text, int startIndex, int length);
    // 0x06000583  slot 65535  RVA 0x03734F7C
    public string GetLinkText();
    // 0x06000584  slot 65535  RVA 0x0373506C
    public string GetLinkID();
  }
}

namespace TMPro
{
  // token 0x02000098
  public sealed struct TMP_WordInfo
  {
    // 0x04000546
    TMPro.TMP_Text textComponent;
    // 0x04000547
    int firstCharacterIndex;
    // 0x04000548
    int lastCharacterIndex;
    // 0x04000549
    int characterCount;
    // 0x06000585  slot 65535  RVA 0x02DEEF30
    public string GetWord();
  }
}

namespace TMPro
{
  // token 0x02000099
  public sealed struct TMP_SpriteInfo
  {
    // 0x0400054A
    int spriteIndex;
    // 0x0400054B
    int characterIndex;
    // 0x0400054C
    int vertexIndex;
  }
}

namespace TMPro
{
  // token 0x0200009A
  public sealed struct Extents
  {
    // 0x0400054D
    TMPro.Extents zero;
    // 0x0400054E
    TMPro.Extents uninitialized;
    // 0x0400054F
    UnityEngine.Vector2 min;
    // 0x04000550
    UnityEngine.Vector2 max;
    // 0x06000586  slot 65535  RVA 0x02BCB4F0
    public void .ctor(UnityEngine.Vector2 min, UnityEngine.Vector2 max);
    // 0x06000587  slot 3  RVA 0x02BCB4FC
    public virtual string ToString();
    // 0x06000588  slot 65535  RVA 0x02BCB7B4
    private static void .cctor();
  }
}

namespace TMPro
{
  // token 0x0200009B
  public sealed struct Mesh_Extents
  {
    // 0x04000551
    UnityEngine.Vector2 min;
    // 0x04000552
    UnityEngine.Vector2 max;
    // 0x06000589  slot 65535  RVA 0x02BCDB50
    public void .ctor(UnityEngine.Vector2 min, UnityEngine.Vector2 max);
    // 0x0600058A  slot 3  RVA 0x02BCDB5C
    public virtual string ToString();
  }
}

namespace TMPro
{
  // token 0x0200009C
  public sealed struct WordWrapState
  {
    // 0x04000553
    int previous_WordBreak;
    // 0x04000554
    int total_CharacterCount;
    // 0x04000555
    int visible_CharacterCount;
    // 0x04000556
    int visible_SpriteCount;
    // 0x04000557
    int visible_LinkCount;
    // 0x04000558
    int firstCharacterIndex;
    // 0x04000559
    int firstVisibleCharacterIndex;
    // 0x0400055A
    int lastCharacterIndex;
    // 0x0400055B
    int lastVisibleCharIndex;
    // 0x0400055C
    int lineNumber;
    // 0x0400055D
    float maxCapHeight;
    // 0x0400055E
    float maxAscender;
    // 0x0400055F
    float maxDescender;
    // 0x04000560
    float startOfLineAscender;
    // 0x04000561
    float maxLineAscender;
    // 0x04000562
    float maxLineDescender;
    // 0x04000563
    float pageAscender;
    // 0x04000564
    TMPro.HorizontalAlignmentOptions horizontalAlignment;
    // 0x04000565
    float marginLeft;
    // 0x04000566
    float marginRight;
    // 0x04000567
    float xAdvance;
    // 0x04000568
    float preferredWidth;
    // 0x04000569
    float preferredHeight;
    // 0x0400056A
    float previousLineScale;
    // 0x0400056B
    int wordCount;
    // 0x0400056C
    TMPro.FontStyles fontStyle;
    // 0x0400056D
    int italicAngle;
    // 0x0400056E
    float fontScaleMultiplier;
    // 0x0400056F
    float currentFontSize;
    // 0x04000570
    float baselineOffset;
    // 0x04000571
    float lineOffset;
    // 0x04000572
    bool isDrivenLineSpacing;
    // 0x04000573
    float glyphHorizontalAdvanceAdjustment;
    // 0x04000574
    float cSpace;
    // 0x04000575
    float mSpace;
    // 0x04000576
    TMPro.TMP_TextInfo textInfo;
    // 0x04000577
    TMPro.TMP_LineInfo lineInfo;
    // 0x04000578
    UnityEngine.Color32 vertexColor;
    // 0x04000579
    UnityEngine.Color32 underlineColor;
    // 0x0400057A
    UnityEngine.Color32 strikethroughColor;
    // 0x0400057B
    UnityEngine.Color32 highlightColor;
    // 0x0400057C
    TMPro.TMP_FontStyleStack basicStyleStack;
    // 0x0400057D
    TMPro.TMP_TextProcessingStack<int> italicAngleStack;
    // 0x0400057E
    TMPro.TMP_TextProcessingStack<UnityEngine.Color32> colorStack;
    // 0x0400057F
    TMPro.TMP_TextProcessingStack<UnityEngine.Color32> underlineColorStack;
    // 0x04000580
    TMPro.TMP_TextProcessingStack<UnityEngine.Color32> strikethroughColorStack;
    // 0x04000581
    TMPro.TMP_TextProcessingStack<UnityEngine.Color32> highlightColorStack;
    // 0x04000582
    TMPro.TMP_TextProcessingStack<TMPro.HighlightState> highlightStateStack;
    // 0x04000583
    TMPro.TMP_TextProcessingStack<TMPro.TMP_ColorGradient> colorGradientStack;
    // 0x04000584
    TMPro.TMP_TextProcessingStack<float> sizeStack;
    // 0x04000585
    TMPro.TMP_TextProcessingStack<float> indentStack;
    // 0x04000586
    TMPro.TMP_TextProcessingStack<TMPro.FontWeight> fontWeightStack;
    // 0x04000587
    TMPro.TMP_TextProcessingStack<int> styleStack;
    // 0x04000588
    TMPro.TMP_TextProcessingStack<float> baselineStack;
    // 0x04000589
    TMPro.TMP_TextProcessingStack<int> actionStack;
    // 0x0400058A
    TMPro.TMP_TextProcessingStack<TMPro.MaterialReference> materialReferenceStack;
    // 0x0400058B
    TMPro.TMP_TextProcessingStack<TMPro.HorizontalAlignmentOptions> lineJustificationStack;
    // 0x0400058C
    int spriteAnimationID;
    // 0x0400058D
    TMPro.TMP_FontAsset currentFontAsset;
    // 0x0400058E
    TMPro.TMP_SpriteAsset currentSpriteAsset;
    // 0x0400058F
    UnityEngine.Material currentMaterial;
    // 0x04000590
    int currentMaterialIndex;
    // 0x04000591
    TMPro.Extents meshExtents;
    // 0x04000592
    bool tagNoParsing;
    // 0x04000593
    bool isNonBreakingSpace;
  }
}

namespace TMPro
{
  // token 0x0200009D
  public sealed struct TagAttribute
  {
    // 0x04000594
    int startIndex;
    // 0x04000595
    int length;
    // 0x04000596
    int hashCode;
  }
}

namespace TMPro
{
  // token 0x0200009E
  public sealed struct RichTextTagAttribute
  {
    // 0x04000597
    int nameHashCode;
    // 0x04000598
    int valueHashCode;
    // 0x04000599
    TMPro.TagValueType valueType;
    // 0x0400059A
    int valueStartIndex;
    // 0x0400059B
    int valueLength;
    // 0x0400059C
    TMPro.TagUnitType unitType;
  }
}

namespace TMPro
{
  // token 0x0200009F
  public class TextMeshPro : TMPro.TMP_Text
  {
    // 0x0400059D
    bool m_hasFontAssetChanged;
    // 0x0400059E
    float m_previousLossyScaleY;
    // 0x0400059F
    UnityEngine.Renderer m_renderer;
    // 0x040005A0
    UnityEngine.MeshFilter m_meshFilter;
    // 0x040005A1
    bool m_isFirstAllocation;
    // 0x040005A2
    int m_max_characters;
    // 0x040005A3
    int m_max_numberOfLines;
    // 0x040005A4
    TMPro.TMP_SubMesh[] m_subTextObjects;
    // 0x040005A5
    TMPro.MaskingTypes m_maskType;
    // 0x040005A6
    UnityEngine.Matrix4x4 m_EnvMapMatrix;
    // 0x040005A7
    UnityEngine.Vector3[] m_RectTransformCorners;
    // 0x040005A8
    bool m_isRegisteredForEvents;
    // 0x040005A9
    Unity.Profiling.ProfilerMarker k_GenerateTextMarker;
    // 0x040005AA
    Unity.Profiling.ProfilerMarker k_SetArraySizesMarker;
    // 0x040005AB
    Unity.Profiling.ProfilerMarker k_GenerateTextPhaseIMarker;
    // 0x040005AC
    Unity.Profiling.ProfilerMarker k_ParseMarkupTextMarker;
    // 0x040005AD
    Unity.Profiling.ProfilerMarker k_CharacterLookupMarker;
    // 0x040005AE
    Unity.Profiling.ProfilerMarker k_HandleGPOSFeaturesMarker;
    // 0x040005AF
    Unity.Profiling.ProfilerMarker k_CalculateVerticesPositionMarker;
    // 0x040005B0
    Unity.Profiling.ProfilerMarker k_ComputeTextMetricsMarker;
    // 0x040005B1
    Unity.Profiling.ProfilerMarker k_HandleVisibleCharacterMarker;
    // 0x040005B2
    Unity.Profiling.ProfilerMarker k_HandleWhiteSpacesMarker;
    // 0x040005B3
    Unity.Profiling.ProfilerMarker k_HandleHorizontalLineBreakingMarker;
    // 0x040005B4
    Unity.Profiling.ProfilerMarker k_HandleVerticalLineBreakingMarker;
    // 0x040005B5
    Unity.Profiling.ProfilerMarker k_SaveGlyphVertexDataMarker;
    // 0x040005B6
    Unity.Profiling.ProfilerMarker k_ComputeCharacterAdvanceMarker;
    // 0x040005B7
    Unity.Profiling.ProfilerMarker k_HandleCarriageReturnMarker;
    // 0x040005B8
    Unity.Profiling.ProfilerMarker k_HandleLineTerminationMarker;
    // 0x040005B9
    Unity.Profiling.ProfilerMarker k_SavePageInfoMarker;
    // 0x040005BA
    Unity.Profiling.ProfilerMarker k_SaveProcessingStatesMarker;
    // 0x040005BB
    Unity.Profiling.ProfilerMarker k_GenerateTextPhaseIIMarker;
    // 0x040005BC
    Unity.Profiling.ProfilerMarker k_GenerateTextPhaseIIIMarker;
    // 0x040005BD
    int _SortingLayer;
    // 0x040005BE
    int _SortingLayerID;
    // 0x040005BF
    int _SortingOrder;
    // 0x040005C0
    System.Action<TMPro.TMP_TextInfo> OnPreRenderText;
    // 0x040005C1
    bool m_currentAutoSizeMode;
    // 0x0600058B  slot 4  RVA 0x02DF10A4
    protected virtual void Awake();
    // 0x0600058C  slot 5  RVA 0x02DF1504
    protected virtual void OnEnable();
    // 0x0600058D  slot 7  RVA 0x02DF1720
    protected virtual void OnDisable();
    // 0x0600058E  slot 8  RVA 0x02DF17D0
    protected virtual void OnDestroy();
    // 0x0600058F  slot 89  RVA 0x02DF18B0
    protected virtual void LoadFontAsset();
    // 0x06000590  slot 65535  RVA 0x02DF1FB4
    private void UpdateEnvMapMatrix();
    // 0x06000591  slot 65535  RVA 0x02DF221C
    private void SetMask(TMPro.MaskingTypes maskType);
    // 0x06000592  slot 65535  RVA 0x02DF239C
    private void SetMaskCoordinates(UnityEngine.Vector4 coords);
    // 0x06000593  slot 65535  RVA 0x02DF2448
    private void SetMaskCoordinates(UnityEngine.Vector4 coords, float softX, float softY);
    // 0x06000594  slot 65535  RVA 0x02DF254C
    private void EnableMasking();
    // 0x06000595  slot 65535  RVA 0x02DF26F0
    private void DisableMasking();
    // 0x06000596  slot 65535  RVA 0x02DF2664
    private void UpdateMask();
    // 0x06000597  slot 91  RVA 0x02DF28D4
    protected virtual UnityEngine.Material GetMaterial(UnityEngine.Material mat);
    // 0x06000598  slot 95  RVA 0x02DF29F0
    protected virtual UnityEngine.Material[] GetMaterials(UnityEngine.Material[] mats);
    // 0x06000599  slot 90  RVA 0x02DF2BB4
    protected virtual void SetSharedMaterial(UnityEngine.Material mat);
    // 0x0600059A  slot 93  RVA 0x02DF2BF8
    protected virtual UnityEngine.Material[] GetSharedMaterials();
    // 0x0600059B  slot 94  RVA 0x02DF2DA4
    protected virtual void SetSharedMaterials(UnityEngine.Material[] materials);
    // 0x0600059C  slot 99  RVA 0x02DF3168
    protected virtual void SetOutlineThickness(float thickness);
    // 0x0600059D  slot 97  RVA 0x02DF32AC
    protected virtual void SetFaceColor(UnityEngine.Color32 color);
    // 0x0600059E  slot 98  RVA 0x02DF33C0
    protected virtual void SetOutlineColor(UnityEngine.Color32 color);
    // 0x0600059F  slot 65535  RVA 0x02DF2804
    private void CreateMaterialInstance();
    // 0x060005A0  slot 100  RVA 0x02DF34D4
    protected virtual void SetShaderDepth();
    // 0x060005A1  slot 101  RVA 0x02DF35E8
    protected virtual void SetCulling();
    // 0x060005A2  slot 65535  RVA 0x02DF38DC
    private void SetPerspectiveCorrection();
    // 0x060005A3  slot 114  RVA 0x02DF3984
    internal abstract int SetArraySizes(UnicodeChar[] unicodeChars);
    // 0x060005A4  slot 119  RVA 0x02DF59A4
    public virtual void ComputeMarginSize();
    // 0x060005A5  slot 13  RVA 0x02DF5AD4
    protected virtual void OnDidApplyAnimationProperties();
    // 0x060005A6  slot 12  RVA 0x02DF5AF0
    protected virtual void OnTransformParentChanged();
    // 0x060005A7  slot 10  RVA 0x02DF5B2C
    protected virtual void OnRectTransformDimensionsChange();
    // 0x060005A8  slot 132  RVA 0x02DF5CB4
    internal abstract void InternalUpdate();
    // 0x060005A9  slot 65535  RVA 0x02DF5F04
    private void OnPreRenderObject();
    // 0x060005AA  slot 142  RVA 0x02DF62C4
    protected virtual void GenerateTextMesh();
    // 0x060005AB  slot 105  RVA 0x02DFE798
    protected virtual UnityEngine.Vector3[] GetTextContainerLocalCorners();
    // 0x060005AC  slot 65535  RVA 0x02DFE840
    private void SetMeshFilters(bool state);
    // 0x060005AD  slot 127  RVA 0x02DFEA28
    protected virtual void SetActiveSubMeshes(bool state);
    // 0x060005AE  slot 65535  RVA 0x02DF617C
    protected void SetActiveSubTextObjectRenderers(bool state);
    // 0x060005AF  slot 128  RVA 0x02DFEB44
    protected virtual void DestroySubMeshObjects();
    // 0x060005B0  slot 65535  RVA 0x02DFEC44
    internal void UpdateSubMeshSortingLayerID(int id);
    // 0x060005B1  slot 65535  RVA 0x02DFED6C
    internal void UpdateSubMeshSortingOrder(int order);
    // 0x060005B2  slot 116  RVA 0x02DFEE94
    protected virtual UnityEngine.Bounds GetCompoundBounds();
    // 0x060005B3  slot 65535  RVA 0x02DF5D68
    private void UpdateSDFScale(float scaleDelta);
    // 0x060005B4  slot 65535  RVA 0x02DFF0F0
    public int get_sortingLayerID();
    // 0x060005B5  slot 65535  RVA 0x02DFF230
    public void set_sortingLayerID(int value);
    // 0x060005B6  slot 65535  RVA 0x02DFF2F0
    public int get_sortingOrder();
    // 0x060005B7  slot 65535  RVA 0x02DFF390
    public void set_sortingOrder(int value);
    // 0x060005B8  slot 75  RVA 0x02DFF450
    public virtual bool get_autoSizeTextContainer();
    // 0x060005B9  slot 76  RVA 0x02DFF458
    public virtual void set_autoSizeTextContainer(bool value);
    // 0x060005BA  slot 65535  RVA 0x02DFF508
    public TMPro.TextContainer get_textContainer();
    // 0x060005BB  slot 65535  RVA 0x02DF1464
    public UnityEngine.Transform get_transform();
    // 0x060005BC  slot 65535  RVA 0x02DFF190
    public UnityEngine.Renderer get_renderer();
    // 0x060005BD  slot 77  RVA 0x02DFF510
    public virtual UnityEngine.Mesh get_mesh();
    // 0x060005BE  slot 65535  RVA 0x02DF1608
    public UnityEngine.MeshFilter get_meshFilter();
    // 0x060005BF  slot 65535  RVA 0x02DFF5CC
    public TMPro.MaskingTypes get_maskType();
    // 0x060005C0  slot 65535  RVA 0x02DFF5D4
    public void set_maskType(TMPro.MaskingTypes value);
    // 0x060005C1  slot 65535  RVA 0x02DFF5DC
    public void SetMask(TMPro.MaskingTypes type, UnityEngine.Vector4 maskCoords);
    // 0x060005C2  slot 65535  RVA 0x02DFF630
    public void SetMask(TMPro.MaskingTypes type, UnityEngine.Vector4 maskCoords, float softnessX, float softnessY);
    // 0x060005C3  slot 28  RVA 0x02DFF69C
    public virtual void SetVerticesDirty();
    // 0x060005C4  slot 27  RVA 0x02DFF75C
    public virtual void SetLayoutDirty();
    // 0x060005C5  slot 29  RVA 0x02DFF840
    public virtual void SetMaterialDirty();
    // 0x060005C6  slot 26  RVA 0x02DFF850
    public virtual void SetAllDirty();
    // 0x060005C7  slot 37  RVA 0x02DFF8A0
    public virtual void Rebuild(UnityEngine.UI.CanvasUpdate update);
    // 0x060005C8  slot 40  RVA 0x02DFF994
    protected virtual void UpdateMaterial();
    // 0x060005C9  slot 111  RVA 0x02DFFAF0
    public virtual void UpdateMeshPadding();
    // 0x060005CA  slot 106  RVA 0x02DFFC04
    public virtual void ForceMeshUpdate(bool ignoreActiveState, bool forceTextReparsing);
    // 0x060005CB  slot 118  RVA 0x02DFFC18
    public virtual TMPro.TMP_TextInfo GetTextInfo(string text);
    // 0x060005CC  slot 130  RVA 0x02DFFC90
    public virtual void ClearMesh(bool updateMesh);
    // 0x060005CD  slot 78  RVA 0x02DFFD64
    public virtual void add_OnPreRenderText(System.Action<TMPro.TMP_TextInfo> value);
    // 0x060005CE  slot 79  RVA 0x02DFFE08
    public virtual void remove_OnPreRenderText(System.Action<TMPro.TMP_TextInfo> value);
    // 0x060005CF  slot 107  RVA 0x02DFFEAC
    public virtual void UpdateGeometry(UnityEngine.Mesh mesh, int index);
    // 0x060005D0  slot 108  RVA 0x02DFFEC8
    public virtual void UpdateVertexData(TMPro.TMP_VertexDataUpdateFlags flags);
    // 0x060005D1  slot 109  RVA 0x02E0006C
    public virtual void UpdateVertexData();
    // 0x060005D2  slot 65535  RVA 0x02E0020C
    public void UpdateFontAsset();
    // 0x060005D3  slot 133  RVA 0x02E0021C
    public virtual sealed void CalculateLayoutInputHorizontal();
    // 0x060005D4  slot 134  RVA 0x02E00220
    public virtual sealed void CalculateLayoutInputVertical();
    // 0x060005D5  slot 65535  RVA 0x02E00224
    public void .ctor();
    // 0x060005D6  slot 65535  RVA 0x02E002E8
    private static void .cctor();
    // 0x17000152
    public T sortingLayerID { get; set; }
    // 0x17000153
    public T sortingOrder { get; set; }
    // 0x17000154
    public T autoSizeTextContainer { get; set; }
    // 0x17000155
    public T textContainer { get; set; }
    // 0x17000156
    public T transform { get; set; }
    // 0x17000157
    public T renderer { get; set; }
    // 0x17000158
    public T mesh { get; set; }
    // 0x17000159
    public T meshFilter { get; set; }
    // 0x1700015A
    public T maskType { get; set; }
    // 0x14000004
    public event System.Action<TMPro.TMP_TextInfo> OnPreRenderText;
  }
}

  // token 0x020000A1
  private sealed class <DelayedGraphicRebuild>d__89
  {
    // 0x040005EA
    int <>1__state;
    // 0x040005EB
    object <>2__current;
    // 0x040005EC
    TMPro.TextMeshProUGUI <>4__this;
    // 0x06000620  slot 65535  RVA 0x04E1819C
    public void .ctor(int <>1__state);
    // 0x06000621  slot 5  RVA 0x04E181C8
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000622  slot 6  RVA 0x04E181CC
    private virtual sealed bool MoveNext();
    // 0x06000623  slot 4  RVA 0x04E18288
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x06000624  slot 8  RVA 0x04E18290
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000625  slot 7  RVA 0x04E182D0
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x17000160
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x17000161
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x020000A2
  private sealed class <DelayedMaterialRebuild>d__90
  {
    // 0x040005ED
    int <>1__state;
    // 0x040005EE
    object <>2__current;
    // 0x040005EF
    TMPro.TextMeshProUGUI <>4__this;
    // 0x06000626  slot 65535  RVA 0x04E182D8
    public void .ctor(int <>1__state);
    // 0x06000627  slot 5  RVA 0x04E18304
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000628  slot 6  RVA 0x04E18308
    private virtual sealed bool MoveNext();
    // 0x06000629  slot 4  RVA 0x04E183CC
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x0600062A  slot 8  RVA 0x04E183D4
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x0600062B  slot 7  RVA 0x04E18414
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x17000162
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x17000163
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace TMPro
{
  // token 0x020000A0
  public class TextMeshProUGUI : TMPro.TMP_Text
  {
    // 0x040005C2
    bool m_hasFontAssetChanged;
    // 0x040005C3
    TMPro.TMP_SubMeshUI[] m_subTextObjects;
    // 0x040005C4
    float m_previousLossyScaleY;
    // 0x040005C5
    UnityEngine.Vector3[] m_RectTransformCorners;
    // 0x040005C6
    UnityEngine.CanvasRenderer m_canvasRenderer;
    // 0x040005C7
    UnityEngine.Canvas m_canvas;
    // 0x040005C8
    float m_CanvasScaleFactor;
    // 0x040005C9
    bool m_isFirstAllocation;
    // 0x040005CA
    int m_max_characters;
    // 0x040005CB
    UnityEngine.Material m_baseMaterial;
    // 0x040005CC
    bool m_isScrollRegionSet;
    // 0x040005CD
    UnityEngine.Vector4 m_maskOffset;
    // 0x040005CE
    UnityEngine.Matrix4x4 m_EnvMapMatrix;
    // 0x040005CF
    bool m_isRegisteredForEvents;
    // 0x040005D0
    Unity.Profiling.ProfilerMarker k_GenerateTextMarker;
    // 0x040005D1
    Unity.Profiling.ProfilerMarker k_SetArraySizesMarker;
    // 0x040005D2
    Unity.Profiling.ProfilerMarker k_GenerateTextPhaseIMarker;
    // 0x040005D3
    Unity.Profiling.ProfilerMarker k_ParseMarkupTextMarker;
    // 0x040005D4
    Unity.Profiling.ProfilerMarker k_CharacterLookupMarker;
    // 0x040005D5
    Unity.Profiling.ProfilerMarker k_HandleGPOSFeaturesMarker;
    // 0x040005D6
    Unity.Profiling.ProfilerMarker k_CalculateVerticesPositionMarker;
    // 0x040005D7
    Unity.Profiling.ProfilerMarker k_ComputeTextMetricsMarker;
    // 0x040005D8
    Unity.Profiling.ProfilerMarker k_HandleVisibleCharacterMarker;
    // 0x040005D9
    Unity.Profiling.ProfilerMarker k_HandleWhiteSpacesMarker;
    // 0x040005DA
    Unity.Profiling.ProfilerMarker k_HandleHorizontalLineBreakingMarker;
    // 0x040005DB
    Unity.Profiling.ProfilerMarker k_HandleVerticalLineBreakingMarker;
    // 0x040005DC
    Unity.Profiling.ProfilerMarker k_SaveGlyphVertexDataMarker;
    // 0x040005DD
    Unity.Profiling.ProfilerMarker k_ComputeCharacterAdvanceMarker;
    // 0x040005DE
    Unity.Profiling.ProfilerMarker k_HandleCarriageReturnMarker;
    // 0x040005DF
    Unity.Profiling.ProfilerMarker k_HandleLineTerminationMarker;
    // 0x040005E0
    Unity.Profiling.ProfilerMarker k_SavePageInfoMarker;
    // 0x040005E1
    Unity.Profiling.ProfilerMarker k_SaveProcessingStatesMarker;
    // 0x040005E2
    Unity.Profiling.ProfilerMarker k_GenerateTextPhaseIIMarker;
    // 0x040005E3
    Unity.Profiling.ProfilerMarker k_GenerateTextPhaseIIIMarker;
    // 0x040005E4
    bool m_isRebuildingLayout;
    // 0x040005E5
    UnityEngine.Coroutine m_DelayedGraphicRebuild;
    // 0x040005E6
    UnityEngine.Coroutine m_DelayedMaterialRebuild;
    // 0x040005E7
    UnityEngine.Rect m_ClipRect;
    // 0x040005E8
    bool m_ValidRect;
    // 0x040005E9
    System.Action<TMPro.TMP_TextInfo> OnPreRenderText;
    // 0x060005D7  slot 4  RVA 0x03C4296C
    protected virtual void Awake();
    // 0x060005D8  slot 5  RVA 0x03C42D10
    protected virtual void OnEnable();
    // 0x060005D9  slot 7  RVA 0x03C42FE0
    protected virtual void OnDisable();
    // 0x060005DA  slot 8  RVA 0x03C431A4
    protected virtual void OnDestroy();
    // 0x060005DB  slot 89  RVA 0x03C43334
    protected virtual void LoadFontAsset();
    // 0x060005DC  slot 65535  RVA 0x03C42E54
    private UnityEngine.Canvas GetCanvas();
    // 0x060005DD  slot 65535  RVA 0x03C43980
    private void UpdateEnvMapMatrix();
    // 0x060005DE  slot 65535  RVA 0x03C43BE8
    private void EnableMasking();
    // 0x060005DF  slot 65535  RVA 0x03C441E4
    private void DisableMasking();
    // 0x060005E0  slot 65535  RVA 0x03C43DC0
    private void UpdateMask();
    // 0x060005E1  slot 91  RVA 0x03C441E8
    protected virtual UnityEngine.Material GetMaterial(UnityEngine.Material mat);
    // 0x060005E2  slot 95  RVA 0x03C44340
    protected virtual UnityEngine.Material[] GetMaterials(UnityEngine.Material[] mats);
    // 0x060005E3  slot 90  RVA 0x03C4450C
    protected virtual void SetSharedMaterial(UnityEngine.Material mat);
    // 0x060005E4  slot 93  RVA 0x03C44550
    protected virtual UnityEngine.Material[] GetSharedMaterials();
    // 0x060005E5  slot 94  RVA 0x03C446FC
    protected virtual void SetSharedMaterials(UnityEngine.Material[] materials);
    // 0x060005E6  slot 99  RVA 0x03C44B54
    protected virtual void SetOutlineThickness(float thickness);
    // 0x060005E7  slot 97  RVA 0x03C44D98
    protected virtual void SetFaceColor(UnityEngine.Color32 color);
    // 0x060005E8  slot 98  RVA 0x03C44EBC
    protected virtual void SetOutlineColor(UnityEngine.Color32 color);
    // 0x060005E9  slot 100  RVA 0x03C44FE0
    protected virtual void SetShaderDepth();
    // 0x060005EA  slot 101  RVA 0x03C4513C
    protected virtual void SetCulling();
    // 0x060005EB  slot 65535  RVA 0x03C45480
    private void SetPerspectiveCorrection();
    // 0x060005EC  slot 65535  RVA 0x03C45528
    private void SetMeshArrays(int size);
    // 0x060005ED  slot 114  RVA 0x03C455A0
    internal abstract int SetArraySizes(UnicodeChar[] unicodeChars);
    // 0x060005EE  slot 119  RVA 0x03C47708
    public virtual void ComputeMarginSize();
    // 0x060005EF  slot 13  RVA 0x03C47838
    protected virtual void OnDidApplyAnimationProperties();
    // 0x060005F0  slot 15  RVA 0x03C4787C
    protected virtual void OnCanvasHierarchyChanged();
    // 0x060005F1  slot 12  RVA 0x03C479B8
    protected virtual void OnTransformParentChanged();
    // 0x060005F2  slot 10  RVA 0x03C47A08
    protected virtual void OnRectTransformDimensionsChange();
    // 0x060005F3  slot 132  RVA 0x03C47D10
    internal abstract void InternalUpdate();
    // 0x060005F4  slot 65535  RVA 0x03C47FF0
    private void OnPreRenderCanvas();
    // 0x060005F5  slot 142  RVA 0x03C482A4
    protected virtual void GenerateTextMesh();
    // 0x060005F6  slot 105  RVA 0x03C50AFC
    protected virtual UnityEngine.Vector3[] GetTextContainerLocalCorners();
    // 0x060005F7  slot 127  RVA 0x03C50BA4
    protected virtual void SetActiveSubMeshes(bool state);
    // 0x060005F8  slot 128  RVA 0x03C50CC0
    protected virtual void DestroySubMeshObjects();
    // 0x060005F9  slot 116  RVA 0x03C50DC0
    protected virtual UnityEngine.Bounds GetCompoundBounds();
    // 0x060005FA  slot 117  RVA 0x03C5101C
    internal abstract UnityEngine.Rect GetCanvasSpaceClippingRect();
    // 0x060005FB  slot 65535  RVA 0x03C47DC4
    private void UpdateSDFScale(float scaleDelta);
    // 0x060005FC  slot 34  RVA 0x03C51230
    public virtual UnityEngine.Material get_materialForRendering();
    // 0x060005FD  slot 75  RVA 0x03C5129C
    public virtual bool get_autoSizeTextContainer();
    // 0x060005FE  slot 76  RVA 0x03C512A4
    public virtual void set_autoSizeTextContainer(bool value);
    // 0x060005FF  slot 77  RVA 0x03C51358
    public virtual UnityEngine.Mesh get_mesh();
    // 0x06000600  slot 65535  RVA 0x03C51360
    public UnityEngine.CanvasRenderer get_canvasRenderer();
    // 0x06000601  slot 133  RVA 0x03C51400
    public virtual sealed void CalculateLayoutInputHorizontal();
    // 0x06000602  slot 134  RVA 0x03C51404
    public virtual sealed void CalculateLayoutInputVertical();
    // 0x06000603  slot 28  RVA 0x03C51408
    public virtual void SetVerticesDirty();
    // 0x06000604  slot 27  RVA 0x03C51500
    public virtual void SetLayoutDirty();
    // 0x06000605  slot 29  RVA 0x03C515FC
    public virtual void SetMaterialDirty();
    // 0x06000606  slot 26  RVA 0x03C516FC
    public virtual void SetAllDirty();
    // 0x06000607  slot 65535  RVA 0x03C5174C
    private System.Collections.IEnumerator DelayedGraphicRebuild();
    // 0x06000608  slot 65535  RVA 0x03C517B8
    private System.Collections.IEnumerator DelayedMaterialRebuild();
    // 0x06000609  slot 37  RVA 0x03C51824
    public virtual void Rebuild(UnityEngine.UI.CanvasUpdate update);
    // 0x0600060A  slot 65535  RVA 0x03C47C20
    private void UpdateSubObjectPivot();
    // 0x0600060B  slot 58  RVA 0x03C51918
    public virtual UnityEngine.Material GetModifiedMaterial(UnityEngine.Material baseMaterial);
    // 0x0600060C  slot 40  RVA 0x03C51A2C
    protected virtual void UpdateMaterial();
    // 0x0600060D  slot 65535  RVA 0x03C51B38
    public UnityEngine.Vector4 get_maskOffset();
    // 0x0600060E  slot 65535  RVA 0x03C51B4C
    public void set_maskOffset(UnityEngine.Vector4 value);
    // 0x0600060F  slot 63  RVA 0x03C51B84
    public virtual void RecalculateClipping();
    // 0x06000610  slot 59  RVA 0x03C51B8C
    public virtual void Cull(UnityEngine.Rect clipRect, bool validRect);
    // 0x06000611  slot 102  RVA 0x03C51DEC
    internal abstract void UpdateCulling();
    // 0x06000612  slot 111  RVA 0x03C51FCC
    public virtual void UpdateMeshPadding();
    // 0x06000613  slot 112  RVA 0x03C520E0
    protected virtual void InternalCrossFadeColor(UnityEngine.Color targetColor, float duration, bool ignoreTimeScale, bool useAlpha);
    // 0x06000614  slot 113  RVA 0x03C521C4
    protected virtual void InternalCrossFadeAlpha(float alpha, float duration, bool ignoreTimeScale);
    // 0x06000615  slot 106  RVA 0x03C52270
    public virtual void ForceMeshUpdate(bool ignoreActiveState, bool forceTextReparsing);
    // 0x06000616  slot 118  RVA 0x03C52328
    public virtual TMPro.TMP_TextInfo GetTextInfo(string text);
    // 0x06000617  slot 129  RVA 0x03C5241C
    public virtual void ClearMesh();
    // 0x06000618  slot 78  RVA 0x03C52528
    public virtual void add_OnPreRenderText(System.Action<TMPro.TMP_TextInfo> value);
    // 0x06000619  slot 79  RVA 0x03C525CC
    public virtual void remove_OnPreRenderText(System.Action<TMPro.TMP_TextInfo> value);
    // 0x0600061A  slot 107  RVA 0x03C52670
    public virtual void UpdateGeometry(UnityEngine.Mesh mesh, int index);
    // 0x0600061B  slot 108  RVA 0x03C526FC
    public virtual void UpdateVertexData(TMPro.TMP_VertexDataUpdateFlags flags);
    // 0x0600061C  slot 109  RVA 0x03C528F4
    public virtual void UpdateVertexData();
    // 0x0600061D  slot 65535  RVA 0x03C52ADC
    public void UpdateFontAsset();
    // 0x0600061E  slot 65535  RVA 0x03C52AEC
    public void .ctor();
    // 0x0600061F  slot 65535  RVA 0x03C52BA8
    private static void .cctor();
    // 0x1700015B
    public T materialForRendering { get; set; }
    // 0x1700015C
    public T autoSizeTextContainer { get; set; }
    // 0x1700015D
    public T mesh { get; set; }
    // 0x1700015E
    public T canvasRenderer { get; set; }
    // 0x1700015F
    public T maskOffset { get; set; }
    // 0x14000005
    public event System.Action<TMPro.TMP_TextInfo> OnPreRenderText;
  }
}

namespace TMPro
{
  // token 0x020000A3
  public sealed enum TextContainerAnchors
  {
    // 0x040005F0
    int value__;
    // 0x040005F1
    TMPro.TextContainerAnchors TopLeft;
    // 0x040005F2
    TMPro.TextContainerAnchors Top;
    // 0x040005F3
    TMPro.TextContainerAnchors TopRight;
    // 0x040005F4
    TMPro.TextContainerAnchors Left;
    // 0x040005F5
    TMPro.TextContainerAnchors Middle;
    // 0x040005F6
    TMPro.TextContainerAnchors Right;
    // 0x040005F7
    TMPro.TextContainerAnchors BottomLeft;
    // 0x040005F8
    TMPro.TextContainerAnchors Bottom;
    // 0x040005F9
    TMPro.TextContainerAnchors BottomRight;
    // 0x040005FA
    TMPro.TextContainerAnchors Custom;
  }
}

namespace TMPro
{
  // token 0x020000A4
  public class TextContainer : UnityEngine.EventSystems.UIBehaviour
  {
    // 0x040005FB
    bool m_hasChanged;
    // 0x040005FC
    UnityEngine.Vector2 m_pivot;
    // 0x040005FD
    TMPro.TextContainerAnchors m_anchorPosition;
    // 0x040005FE
    UnityEngine.Rect m_rect;
    // 0x040005FF
    bool m_isDefaultWidth;
    // 0x04000600
    bool m_isDefaultHeight;
    // 0x04000601
    bool m_isAutoFitting;
    // 0x04000602
    UnityEngine.Vector3[] m_corners;
    // 0x04000603
    UnityEngine.Vector3[] m_worldCorners;
    // 0x04000604
    UnityEngine.Vector4 m_margins;
    // 0x04000605
    UnityEngine.RectTransform m_rectTransform;
    // 0x04000606
    UnityEngine.Vector2 k_defaultSize;
    // 0x04000607
    TMPro.TextMeshPro m_textMeshPro;
    // 0x0600062C  slot 65535  RVA 0x02DF0384
    public bool get_hasChanged();
    // 0x0600062D  slot 65535  RVA 0x02DF038C
    public void set_hasChanged(bool value);
    // 0x0600062E  slot 65535  RVA 0x02DF0398
    public UnityEngine.Vector2 get_pivot();
    // 0x0600062F  slot 65535  RVA 0x02DF03A0
    public void set_pivot(UnityEngine.Vector2 value);
    // 0x06000630  slot 65535  RVA 0x02DF0654
    public TMPro.TextContainerAnchors get_anchorPosition();
    // 0x06000631  slot 65535  RVA 0x02DF065C
    public void set_anchorPosition(TMPro.TextContainerAnchors value);
    // 0x06000632  slot 65535  RVA 0x02DF06E4
    public UnityEngine.Rect get_rect();
    // 0x06000633  slot 65535  RVA 0x02DF06F0
    public void set_rect(UnityEngine.Rect value);
    // 0x06000634  slot 65535  RVA 0x02DF077C
    public UnityEngine.Vector2 get_size();
    // 0x06000635  slot 65535  RVA 0x02DF07C4
    public void set_size(UnityEngine.Vector2 value);
    // 0x06000636  slot 65535  RVA 0x02DF08F4
    public float get_width();
    // 0x06000637  slot 65535  RVA 0x02DF0900
    public void set_width(float value);
    // 0x06000638  slot 65535  RVA 0x02DF0954
    public float get_height();
    // 0x06000639  slot 65535  RVA 0x02DF0960
    public void set_height(float value);
    // 0x0600063A  slot 65535  RVA 0x02DF09B0
    public bool get_isDefaultWidth();
    // 0x0600063B  slot 65535  RVA 0x02DF09B8
    public bool get_isDefaultHeight();
    // 0x0600063C  slot 65535  RVA 0x02DF09C0
    public bool get_isAutoFitting();
    // 0x0600063D  slot 65535  RVA 0x02DF09C8
    public void set_isAutoFitting(bool value);
    // 0x0600063E  slot 65535  RVA 0x02DF09D4
    public UnityEngine.Vector3[] get_corners();
    // 0x0600063F  slot 65535  RVA 0x02DF09DC
    public UnityEngine.Vector3[] get_worldCorners();
    // 0x06000640  slot 65535  RVA 0x02DF09E4
    public UnityEngine.Vector4 get_margins();
    // 0x06000641  slot 65535  RVA 0x02DF09F0
    public void set_margins(UnityEngine.Vector4 value);
    // 0x06000642  slot 65535  RVA 0x02DF0A4C
    public UnityEngine.RectTransform get_rectTransform();
    // 0x06000643  slot 65535  RVA 0x02DF0AEC
    public TMPro.TextMeshPro get_textMeshPro();
    // 0x06000644  slot 4  RVA 0x02DF0B8C
    protected virtual void Awake();
    // 0x06000645  slot 5  RVA 0x02DF0C58
    protected virtual void OnEnable();
    // 0x06000646  slot 7  RVA 0x02DF0C5C
    protected virtual void OnDisable();
    // 0x06000647  slot 65535  RVA 0x02DF04F0
    private void OnContainerChanged();
    // 0x06000648  slot 10  RVA 0x02DF0E58
    protected virtual void OnRectTransformDimensionsChange();
    // 0x06000649  slot 65535  RVA 0x02DF0870
    private void SetRect(UnityEngine.Vector2 size);
    // 0x0600064A  slot 65535  RVA 0x02DF0C60
    private void UpdateCorners();
    // 0x0600064B  slot 65535  RVA 0x02DF06A0
    private UnityEngine.Vector2 GetPivot(TMPro.TextContainerAnchors anchor);
    // 0x0600064C  slot 65535  RVA 0x02DF0400
    private TMPro.TextContainerAnchors GetAnchorPosition(UnityEngine.Vector2 pivot);
    // 0x0600064D  slot 65535  RVA 0x02DF0FDC
    public void .ctor();
    // 0x0600064E  slot 65535  RVA 0x02DF1050
    private static void .cctor();
    // 0x17000164
    public T hasChanged { get; set; }
    // 0x17000165
    public T pivot { get; set; }
    // 0x17000166
    public T anchorPosition { get; set; }
    // 0x17000167
    public T rect { get; set; }
    // 0x17000168
    public T size { get; set; }
    // 0x17000169
    public T width { get; set; }
    // 0x1700016A
    public TProcessor height { get; set; }
    // 0x1700016B
    public FieldType isDefaultWidth { get; set; }
    // 0x1700016C
    public ReturnType isDefaultHeight { get; set; }
    // 0x1700016D
    public ReturnType isAutoFitting { get; set; }
    // 0x1700016E
    public FieldType corners { get; set; }
    // 0x1700016F
    public FieldType worldCorners { get; set; }
    // 0x17000170
    public FieldType margins { get; set; }
    // 0x17000171
    public ReturnType rectTransform { get; set; }
    // 0x17000172
    public ReturnType textMeshPro { get; set; }
  }
}

namespace TMPro.SpriteAssetUtilities
{
  // token 0x020000A5
  public sealed enum SpriteAssetImportFormats
  {
    // 0x04000608
    int value__;
    // 0x04000609
    TMPro.SpriteAssetUtilities.SpriteAssetImportFormats None;
    // 0x0400060A
    TMPro.SpriteAssetUtilities.SpriteAssetImportFormats TexturePackerJsonArray;
  }
}

  // token 0x020000A7
  public sealed struct SpriteFrame
  {
    // 0x0400060B
    float x;
    // 0x0400060C
    float y;
    // 0x0400060D
    float w;
    // 0x0400060E
    float h;
    // 0x06000650  slot 3  RVA 0x04E18424
    public virtual string ToString();
  }

  // token 0x020000A8
  public sealed struct SpriteSize
  {
    // 0x0400060F
    float w;
    // 0x04000610
    float h;
    // 0x06000651  slot 3  RVA 0x04E186A8
    public virtual string ToString();
  }

  // token 0x020000A9
  public sealed struct Frame
  {
    // 0x04000611
    string filename;
    // 0x04000612
    SpriteFrame frame;
    // 0x04000613
    bool rotated;
    // 0x04000614
    bool trimmed;
    // 0x04000615
    SpriteFrame spriteSourceSize;
    // 0x04000616
    SpriteSize sourceSize;
    // 0x04000617
    UnityEngine.Vector2 pivot;
  }

  // token 0x020000AA
  public sealed struct Meta
  {
    // 0x04000618
    string app;
    // 0x04000619
    string version;
    // 0x0400061A
    string image;
    // 0x0400061B
    string format;
    // 0x0400061C
    SpriteSize size;
    // 0x0400061D
    float scale;
    // 0x0400061E
    string smartupdate;
  }

  // token 0x020000AB
  public class SpriteDataObject
  {
    // 0x0400061F
    System.Collections.Generic.List<Frame> frames;
    // 0x04000620
    Meta meta;
    // 0x06000652  slot 65535  RVA 0x04E1841C
    public void .ctor();
  }

namespace TMPro.SpriteAssetUtilities
{
  // token 0x020000A6
  public class TexturePacker_JsonArray
  {
    // 0x0600064F  slot 65535  RVA 0x04E15F50
    public void .ctor();
  }
}

  // token 0x020000AD
  private sealed struct __StaticArrayInitTypeSize=12
  {
  }

  // token 0x020000AC
  internal sealed class <PrivateImplementationDetails>
  {
    // 0x04000621
    __StaticArrayInitTypeSize=12 1C3635C112D556F4C11A4FE6BDE6ED3F126C4B2B546811BDB64DE7BDED3A05CB;
  }