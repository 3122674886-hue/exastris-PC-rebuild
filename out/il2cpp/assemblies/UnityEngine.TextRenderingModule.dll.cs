// UnityEngine.TextRenderingModule.dll (16 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace UnityEngine
{
  // token 0x02000002
  public sealed enum FontStyle
  {
    // 0x04000001
    int value__;
    // 0x04000002
    UnityEngine.FontStyle Normal;
    // 0x04000003
    UnityEngine.FontStyle Bold;
    // 0x04000004
    UnityEngine.FontStyle Italic;
    // 0x04000005
    UnityEngine.FontStyle BoldAndItalic;
  }
}

namespace UnityEngine
{
  // token 0x02000003
  internal sealed enum TextGenerationError
  {
    // 0x04000006
    int value__;
    // 0x04000007
    UnityEngine.TextGenerationError None;
    // 0x04000008
    UnityEngine.TextGenerationError CustomSizeOnNonDynamicFont;
    // 0x04000009
    UnityEngine.TextGenerationError CustomStyleOnNonDynamicFont;
    // 0x0400000A
    UnityEngine.TextGenerationError NoFont;
  }
}

namespace UnityEngine
{
  // token 0x02000004
  public sealed struct TextGenerationSettings
  {
    // 0x0400000B
    UnityEngine.Font font;
    // 0x0400000C
    UnityEngine.Color color;
    // 0x0400000D
    int fontSize;
    // 0x0400000E
    float lineSpacing;
    // 0x0400000F
    bool richText;
    // 0x04000010
    float scaleFactor;
    // 0x04000011
    UnityEngine.FontStyle fontStyle;
    // 0x04000012
    UnityEngine.TextAnchor textAnchor;
    // 0x04000013
    bool alignByGeometry;
    // 0x04000014
    bool resizeTextForBestFit;
    // 0x04000015
    int resizeTextMinSize;
    // 0x04000016
    int resizeTextMaxSize;
    // 0x04000017
    bool updateBounds;
    // 0x04000018
    UnityEngine.VerticalWrapMode verticalOverflow;
    // 0x04000019
    UnityEngine.HorizontalWrapMode horizontalOverflow;
    // 0x0400001A
    UnityEngine.Vector2 generationExtents;
    // 0x0400001B
    UnityEngine.Vector2 pivot;
    // 0x0400001C
    bool generateOutOfBounds;
    // 0x06000001  slot 65535  RVA 0x04F2A638
    private bool CompareColors(UnityEngine.Color left, UnityEngine.Color right);
    // 0x06000002  slot 65535  RVA 0x04F2A6D4
    private bool CompareVector2(UnityEngine.Vector2 left, UnityEngine.Vector2 right);
    // 0x06000003  slot 65535  RVA 0x04F2A720
    public bool Equals(UnityEngine.TextGenerationSettings other);
  }
}

namespace UnityEngine
{
  // token 0x02000005
  public sealed class TextGenerator
  {
    // 0x0400001D
    System.IntPtr m_Ptr;
    // 0x0400001E
    string m_LastString;
    // 0x0400001F
    UnityEngine.TextGenerationSettings m_LastSettings;
    // 0x04000020
    bool m_HasGenerated;
    // 0x04000021
    UnityEngine.TextGenerationError m_LastValid;
    // 0x04000022
    System.Collections.Generic.List<UnityEngine.UIVertex> m_Verts;
    // 0x04000023
    System.Collections.Generic.List<UnityEngine.UICharInfo> m_Characters;
    // 0x04000024
    System.Collections.Generic.List<UnityEngine.UILineInfo> m_Lines;
    // 0x04000025
    bool m_CachedVerts;
    // 0x04000026
    bool m_CachedCharacters;
    // 0x04000027
    bool m_CachedLines;
    // 0x06000004  slot 65535  RVA 0x04F2A900
    public void .ctor();
    // 0x06000005  slot 65535  RVA 0x04F2A908
    public void .ctor(int initialCapacity);
    // 0x06000006  slot 1  RVA 0x04F2AA7C
    protected virtual void Finalize();
    // 0x06000007  slot 4  RVA 0x04F2AB68
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000008  slot 65535  RVA 0x04F2AC30
    public int get_characterCountVisible();
    // 0x06000009  slot 65535  RVA 0x04F2ACB8
    private UnityEngine.TextGenerationSettings ValidatedSettings(UnityEngine.TextGenerationSettings settings);
    // 0x0600000A  slot 65535  RVA 0x04F2AFAC
    public void Invalidate();
    // 0x0600000B  slot 65535  RVA 0x04F2AFB4
    public void GetCharacters(System.Collections.Generic.List<UnityEngine.UICharInfo> characters);
    // 0x0600000C  slot 65535  RVA 0x04F2B054
    public void GetLines(System.Collections.Generic.List<UnityEngine.UILineInfo> lines);
    // 0x0600000D  slot 65535  RVA 0x04F2B0F4
    public void GetVertices(System.Collections.Generic.List<UnityEngine.UIVertex> vertices);
    // 0x0600000E  slot 65535  RVA 0x04F2B194
    public float GetPreferredWidth(string str, UnityEngine.TextGenerationSettings settings);
    // 0x0600000F  slot 65535  RVA 0x04F2B2BC
    public float GetPreferredHeight(string str, UnityEngine.TextGenerationSettings settings);
    // 0x06000010  slot 65535  RVA 0x04F2B330
    public bool PopulateWithErrors(string str, UnityEngine.TextGenerationSettings settings, UnityEngine.GameObject context);
    // 0x06000011  slot 65535  RVA 0x04F2B20C
    public bool Populate(string str, UnityEngine.TextGenerationSettings settings);
    // 0x06000012  slot 65535  RVA 0x04F2B50C
    private UnityEngine.TextGenerationError PopulateWithError(string str, UnityEngine.TextGenerationSettings settings);
    // 0x06000013  slot 65535  RVA 0x04F2B5A8
    private UnityEngine.TextGenerationError PopulateAlways(string str, UnityEngine.TextGenerationSettings settings);
    // 0x06000014  slot 65535  RVA 0x04F2B878
    public System.Collections.Generic.IList<UnityEngine.UIVertex> get_verts();
    // 0x06000015  slot 65535  RVA 0x04F2B8E0
    public System.Collections.Generic.IList<UnityEngine.UICharInfo> get_characters();
    // 0x06000016  slot 65535  RVA 0x04F2B948
    public System.Collections.Generic.IList<UnityEngine.UILineInfo> get_lines();
    // 0x06000017  slot 65535  RVA 0x04F2B260
    public UnityEngine.Rect get_rectExtents();
    // 0x06000018  slot 65535  RVA 0x04F2AC78
    public int get_characterCount();
    // 0x06000019  slot 65535  RVA 0x04F2BA00
    public int get_lineCount();
    // 0x0600001A  slot 65535  RVA 0x04F2AA48
    private static System.IntPtr Internal_Create();
    // 0x0600001B  slot 65535  RVA 0x04F2ABF0
    private static void Internal_Destroy(System.IntPtr ptr);
    // 0x0600001C  slot 65535  RVA 0x04F2BA40
    internal bool Populate_Internal(string str, UnityEngine.Font font, UnityEngine.Color color, int fontSize, float scaleFactor, float lineSpacing, UnityEngine.FontStyle style, bool richText, bool resizeTextForBestFit, int resizeTextMinSize, int resizeTextMaxSize, int verticalOverFlow, int horizontalOverflow, bool updateBounds, UnityEngine.TextAnchor anchor, float extentsX, float extentsY, float pivotX, float pivotY, bool generateOutOfBounds, bool alignByGeometry, uint error);
    // 0x0600001D  slot 65535  RVA 0x04F2B6C4
    internal bool Populate_Internal(string str, UnityEngine.Font font, UnityEngine.Color color, int fontSize, float scaleFactor, float lineSpacing, UnityEngine.FontStyle style, bool richText, bool resizeTextForBestFit, int resizeTextMinSize, int resizeTextMaxSize, UnityEngine.VerticalWrapMode verticalOverFlow, UnityEngine.HorizontalWrapMode horizontalOverflow, bool updateBounds, UnityEngine.TextAnchor anchor, UnityEngine.Vector2 extents, UnityEngine.Vector2 pivot, bool generateOutOfBounds, bool alignByGeometry, UnityEngine.TextGenerationError error);
    // 0x0600001E  slot 65535  RVA 0x04F2B144
    private void GetVerticesInternal(object vertices);
    // 0x0600001F  slot 65535  RVA 0x04F2B004
    private void GetCharactersInternal(object characters);
    // 0x06000020  slot 65535  RVA 0x04F2B0A4
    private void GetLinesInternal(object lines);
    // 0x06000021  slot 65535  RVA 0x04F2B9B0
    private void get_rectExtents_Injected(UnityEngine.Rect ret);
    // 0x06000022  slot 65535  RVA 0x04F2BB90
    private bool Populate_Internal_Injected(string str, UnityEngine.Font font, UnityEngine.Color color, int fontSize, float scaleFactor, float lineSpacing, UnityEngine.FontStyle style, bool richText, bool resizeTextForBestFit, int resizeTextMinSize, int resizeTextMaxSize, int verticalOverFlow, int horizontalOverflow, bool updateBounds, UnityEngine.TextAnchor anchor, float extentsX, float extentsY, float pivotX, float pivotY, bool generateOutOfBounds, bool alignByGeometry, uint error);
    // 0x17000001
    public T characterCountVisible { get; set; }
    // 0x17000002
    public ReturnType verts { get; set; }
    // 0x17000003
    public FieldType characters { get; set; }
    // 0x17000004
    public FieldType lines { get; set; }
    // 0x17000005
    public FieldType rectExtents { get; set; }
    // 0x17000006
    public FieldType characterCount { get; set; }
    // 0x17000007
    public ReturnType lineCount { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000006
  public sealed enum TextAlignment
  {
    // 0x04000028
    int value__;
    // 0x04000029
    UnityEngine.TextAlignment Left;
    // 0x0400002A
    UnityEngine.TextAlignment Center;
    // 0x0400002B
    UnityEngine.TextAlignment Right;
  }
}

namespace UnityEngine
{
  // token 0x02000007
  public sealed enum TextAnchor
  {
    // 0x0400002C
    int value__;
    // 0x0400002D
    UnityEngine.TextAnchor UpperLeft;
    // 0x0400002E
    UnityEngine.TextAnchor UpperCenter;
    // 0x0400002F
    UnityEngine.TextAnchor UpperRight;
    // 0x04000030
    UnityEngine.TextAnchor MiddleLeft;
    // 0x04000031
    UnityEngine.TextAnchor MiddleCenter;
    // 0x04000032
    UnityEngine.TextAnchor MiddleRight;
    // 0x04000033
    UnityEngine.TextAnchor LowerLeft;
    // 0x04000034
    UnityEngine.TextAnchor LowerCenter;
    // 0x04000035
    UnityEngine.TextAnchor LowerRight;
  }
}

namespace UnityEngine
{
  // token 0x02000008
  public sealed enum HorizontalWrapMode
  {
    // 0x04000036
    int value__;
    // 0x04000037
    UnityEngine.HorizontalWrapMode Wrap;
    // 0x04000038
    UnityEngine.HorizontalWrapMode Overflow;
  }
}

namespace UnityEngine
{
  // token 0x02000009
  public sealed enum VerticalWrapMode
  {
    // 0x04000039
    int value__;
    // 0x0400003A
    UnityEngine.VerticalWrapMode Truncate;
    // 0x0400003B
    UnityEngine.VerticalWrapMode Overflow;
  }
}

namespace UnityEngine
{
  // token 0x0200000A
  public sealed class TextMesh : UnityEngine.Component
  {
    // 0x06000023  slot 65535  RVA 0x04F2BCC8
    public string get_text();
    // 0x06000024  slot 65535  RVA 0x04F2BD08
    public void set_text(string value);
    // 0x06000025  slot 65535  RVA 0x04F2BD58
    public UnityEngine.Font get_font();
    // 0x06000026  slot 65535  RVA 0x04F2BD98
    public void set_font(UnityEngine.Font value);
    // 0x06000027  slot 65535  RVA 0x04F2BDE8
    public int get_fontSize();
    // 0x06000028  slot 65535  RVA 0x04F2BE28
    public void set_fontSize(int value);
    // 0x06000029  slot 65535  RVA 0x04F2BE78
    public UnityEngine.FontStyle get_fontStyle();
    // 0x0600002A  slot 65535  RVA 0x04F2BEB8
    public void set_fontStyle(UnityEngine.FontStyle value);
    // 0x0600002B  slot 65535  RVA 0x04F2BF08
    public float get_offsetZ();
    // 0x0600002C  slot 65535  RVA 0x04F2BF48
    public void set_offsetZ(float value);
    // 0x0600002D  slot 65535  RVA 0x04F2BF98
    public UnityEngine.TextAlignment get_alignment();
    // 0x0600002E  slot 65535  RVA 0x04F2BFD8
    public void set_alignment(UnityEngine.TextAlignment value);
    // 0x0600002F  slot 65535  RVA 0x04F2C028
    public UnityEngine.TextAnchor get_anchor();
    // 0x06000030  slot 65535  RVA 0x04F2C068
    public void set_anchor(UnityEngine.TextAnchor value);
    // 0x06000031  slot 65535  RVA 0x04F2C0B8
    public float get_characterSize();
    // 0x06000032  slot 65535  RVA 0x04F2C0F8
    public void set_characterSize(float value);
    // 0x06000033  slot 65535  RVA 0x04F2C148
    public float get_lineSpacing();
    // 0x06000034  slot 65535  RVA 0x04F2C188
    public void set_lineSpacing(float value);
    // 0x06000035  slot 65535  RVA 0x04F2C1D8
    public float get_tabSize();
    // 0x06000036  slot 65535  RVA 0x04F2C218
    public void set_tabSize(float value);
    // 0x06000037  slot 65535  RVA 0x04F2C268
    public bool get_richText();
    // 0x06000038  slot 65535  RVA 0x04F2C2A8
    public void set_richText(bool value);
    // 0x06000039  slot 65535  RVA 0x04F2C2F8
    public void set_color(UnityEngine.Color value);
    // 0x0600003A  slot 65535  RVA 0x04F2C350
    private void set_color_Injected(UnityEngine.Color value);
    // 0x17000008
    public T text { get; set; }
    // 0x17000009
    public T font { get; set; }
    // 0x1700000A
    public T fontSize { get; set; }
    // 0x1700000B
    public T fontStyle { get; set; }
    // 0x1700000C
    public T offsetZ { get; set; }
    // 0x1700000D
    public T alignment { get; set; }
    // 0x1700000E
    public TProcessor anchor { get; set; }
    // 0x1700000F
    public FieldType characterSize { get; set; }
    // 0x17000010
    public ReturnType lineSpacing { get; set; }
    // 0x17000011
    public FieldType tabSize { get; set; }
    // 0x17000012
    public FieldType richText { get; set; }
    // 0x17000013
    public void color { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x0200000B
  public sealed struct CharacterInfo
  {
    // 0x0400003C
    int index;
    // 0x0400003D
    UnityEngine.Rect uv;
    // 0x0400003E
    UnityEngine.Rect vert;
    // 0x0400003F
    float width;
    // 0x04000040
    int size;
    // 0x04000041
    UnityEngine.FontStyle style;
    // 0x04000042
    bool flipped;
    // 0x0600003B  slot 65535  RVA 0x04F29D78
    public int get_advance();
    // 0x0600003C  slot 65535  RVA 0x04F29E08
    public int get_glyphHeight();
    // 0x17000014
    public T advance { get; set; }
    // 0x17000015
    public T glyphHeight { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x0200000C
  public sealed struct UICharInfo
  {
    // 0x04000043
    UnityEngine.Vector2 cursorPos;
    // 0x04000044
    float charWidth;
  }
}

namespace UnityEngine
{
  // token 0x0200000D
  public sealed struct UILineInfo
  {
    // 0x04000045
    int startCharIdx;
    // 0x04000046
    int height;
    // 0x04000047
    float topY;
    // 0x04000048
    float leading;
  }
}

namespace UnityEngine
{
  // token 0x0200000E
  public sealed struct UIVertex
  {
    // 0x04000049
    UnityEngine.Vector3 position;
    // 0x0400004A
    UnityEngine.Vector3 normal;
    // 0x0400004B
    UnityEngine.Vector4 tangent;
    // 0x0400004C
    UnityEngine.Color32 color;
    // 0x0400004D
    UnityEngine.Vector4 uv0;
    // 0x0400004E
    UnityEngine.Vector4 uv1;
    // 0x0400004F
    UnityEngine.Vector4 uv2;
    // 0x04000050
    UnityEngine.Vector4 uv3;
    // 0x04000051
    UnityEngine.Color32 s_DefaultColor;
    // 0x04000052
    UnityEngine.Vector4 s_DefaultTangent;
    // 0x04000053
    UnityEngine.UIVertex simpleVert;
    // 0x0600003D  slot 65535  RVA 0x04F2C3A0
    private static void .cctor();
  }
}

  // token 0x02000010
  public sealed class FontTextureRebuildCallback : System.MulticastDelegate
  {
    // 0x0600004C  slot 65535  RVA 0x04F2C568
    public void .ctor(object object, System.IntPtr method);
    // 0x0600004D  slot 13  RVA 0x04F2A1EC
    public virtual void Invoke();
    // 0x0600004E  slot 14  RVA 0x04F2C5C8
    public virtual System.IAsyncResult BeginInvoke(System.AsyncCallback callback, object object);
    // 0x0600004F  slot 15  RVA 0x04F2C5F4
    public virtual void EndInvoke(System.IAsyncResult result);
  }

namespace UnityEngine
{
  // token 0x0200000F
  public sealed class Font
  {
    // 0x04000054
    System.Action<UnityEngine.Font> textureRebuilt;
    // 0x04000055
    FontTextureRebuildCallback m_FontTextureRebuildCallback;
    // 0x0600003E  slot 65535  RVA 0x04F29E44
    public static void add_textureRebuilt(System.Action<UnityEngine.Font> value);
    // 0x0600003F  slot 65535  RVA 0x04F29F00
    public static void remove_textureRebuilt(System.Action<UnityEngine.Font> value);
    // 0x06000040  slot 65535  RVA 0x04F29FBC
    public UnityEngine.Material get_material();
    // 0x06000041  slot 65535  RVA 0x04F29FFC
    public bool get_dynamic();
    // 0x06000042  slot 65535  RVA 0x04F2A03C
    public int get_fontSize();
    // 0x06000043  slot 65535  RVA 0x04F2A07C
    public void .ctor();
    // 0x06000044  slot 65535  RVA 0x04F2A15C
    internal static void InvokeTextureRebuilt_Internal(UnityEngine.Font font);
    // 0x06000045  slot 65535  RVA 0x04F2A3F8
    public bool HasCharacter(char c);
    // 0x06000046  slot 65535  RVA 0x04F2A448
    private bool HasCharacter(int c);
    // 0x06000047  slot 65535  RVA 0x04F2A10C
    private static void Internal_CreateFont(UnityEngine.Font self, string name);
    // 0x06000048  slot 65535  RVA 0x04F2A498
    public bool GetCharacterInfo(char ch, UnityEngine.CharacterInfo info, int size, UnityEngine.FontStyle style);
    // 0x06000049  slot 65535  RVA 0x04F2A508
    public bool GetCharacterInfo(char ch, UnityEngine.CharacterInfo info, int size);
    // 0x0600004A  slot 65535  RVA 0x04F2A574
    public void RequestCharactersInTexture(string characters, int size, UnityEngine.FontStyle style);
    // 0x0600004B  slot 65535  RVA 0x04F2A5DC
    public void RequestCharactersInTexture(string characters, int size);
    // 0x17000016
    public T material { get; set; }
    // 0x17000017
    public T dynamic { get; set; }
    // 0x17000018
    public T fontSize { get; set; }
    // 0x14000001
    public event System.Action<UnityEngine.Font> textureRebuilt;
  }
}