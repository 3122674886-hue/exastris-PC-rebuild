// UnityEngine.TextCoreModule.dll (16 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace UnityEngine.TextCore
{
  // token 0x02000002
  public sealed struct FaceInfo
  {
    // 0x04000001
    int m_FaceIndex;
    // 0x04000002
    string m_FamilyName;
    // 0x04000003
    string m_StyleName;
    // 0x04000004
    int m_PointSize;
    // 0x04000005
    float m_Scale;
    // 0x04000006
    float m_LineHeight;
    // 0x04000007
    float m_AscentLine;
    // 0x04000008
    float m_CapLine;
    // 0x04000009
    float m_MeanLine;
    // 0x0400000A
    float m_Baseline;
    // 0x0400000B
    float m_DescentLine;
    // 0x0400000C
    float m_SuperscriptOffset;
    // 0x0400000D
    float m_SuperscriptSize;
    // 0x0400000E
    float m_SubscriptOffset;
    // 0x0400000F
    float m_SubscriptSize;
    // 0x04000010
    float m_UnderlineOffset;
    // 0x04000011
    float m_UnderlineThickness;
    // 0x04000012
    float m_StrikethroughOffset;
    // 0x04000013
    float m_StrikethroughThickness;
    // 0x04000014
    float m_TabWidth;
    // 0x06000001  slot 65535  RVA 0x04F237C0
    public void set_familyName(string value);
    // 0x06000002  slot 65535  RVA 0x04F237C8
    public void set_styleName(string value);
    // 0x06000003  slot 65535  RVA 0x04F237D0
    public int get_pointSize();
    // 0x06000004  slot 65535  RVA 0x04F237D8
    public void set_pointSize(int value);
    // 0x06000005  slot 65535  RVA 0x04F237E0
    public float get_scale();
    // 0x06000006  slot 65535  RVA 0x04F237E8
    public void set_scale(float value);
    // 0x06000007  slot 65535  RVA 0x04F237F0
    public float get_lineHeight();
    // 0x06000008  slot 65535  RVA 0x04F237F8
    public void set_lineHeight(float value);
    // 0x06000009  slot 65535  RVA 0x04F23800
    public float get_ascentLine();
    // 0x0600000A  slot 65535  RVA 0x04F23808
    public void set_ascentLine(float value);
    // 0x0600000B  slot 65535  RVA 0x04F23810
    public float get_capLine();
    // 0x0600000C  slot 65535  RVA 0x04F23818
    public void set_capLine(float value);
    // 0x0600000D  slot 65535  RVA 0x04F23820
    public float get_meanLine();
    // 0x0600000E  slot 65535  RVA 0x04F23828
    public void set_meanLine(float value);
    // 0x0600000F  slot 65535  RVA 0x04F23830
    public float get_baseline();
    // 0x06000010  slot 65535  RVA 0x04F23838
    public void set_baseline(float value);
    // 0x06000011  slot 65535  RVA 0x04F23840
    public float get_descentLine();
    // 0x06000012  slot 65535  RVA 0x04F23848
    public void set_descentLine(float value);
    // 0x06000013  slot 65535  RVA 0x04F23850
    public float get_superscriptOffset();
    // 0x06000014  slot 65535  RVA 0x04F23858
    public void set_superscriptOffset(float value);
    // 0x06000015  slot 65535  RVA 0x04F23860
    public float get_superscriptSize();
    // 0x06000016  slot 65535  RVA 0x04F23868
    public void set_superscriptSize(float value);
    // 0x06000017  slot 65535  RVA 0x04F23870
    public float get_subscriptOffset();
    // 0x06000018  slot 65535  RVA 0x04F23878
    public void set_subscriptOffset(float value);
    // 0x06000019  slot 65535  RVA 0x04F23880
    public float get_subscriptSize();
    // 0x0600001A  slot 65535  RVA 0x04F23888
    public void set_subscriptSize(float value);
    // 0x0600001B  slot 65535  RVA 0x04F23890
    public float get_underlineOffset();
    // 0x0600001C  slot 65535  RVA 0x04F23898
    public void set_underlineOffset(float value);
    // 0x0600001D  slot 65535  RVA 0x04F238A0
    public float get_underlineThickness();
    // 0x0600001E  slot 65535  RVA 0x04F238A8
    public void set_underlineThickness(float value);
    // 0x0600001F  slot 65535  RVA 0x04F238B0
    public float get_strikethroughOffset();
    // 0x06000020  slot 65535  RVA 0x04F238B8
    public void set_strikethroughOffset(float value);
    // 0x06000021  slot 65535  RVA 0x04F238C0
    public void set_strikethroughThickness(float value);
    // 0x06000022  slot 65535  RVA 0x04F238C8
    public float get_tabWidth();
    // 0x06000023  slot 65535  RVA 0x04F238D0
    public void set_tabWidth(float value);
    // 0x17000001
    public void familyName { get; set; }
    // 0x17000002
    public void styleName { get; set; }
    // 0x17000003
    public T pointSize { get; set; }
    // 0x17000004
    public T scale { get; set; }
    // 0x17000005
    public T lineHeight { get; set; }
    // 0x17000006
    public T ascentLine { get; set; }
    // 0x17000007
    public T capLine { get; set; }
    // 0x17000008
    public TProcessor meanLine { get; set; }
    // 0x17000009
    public FieldType baseline { get; set; }
    // 0x1700000A
    public ReturnType descentLine { get; set; }
    // 0x1700000B
    public FieldType superscriptOffset { get; set; }
    // 0x1700000C
    public FieldType superscriptSize { get; set; }
    // 0x1700000D
    public ReturnType subscriptOffset { get; set; }
    // 0x1700000E
    public ReturnType subscriptSize { get; set; }
    // 0x1700000F
    public T underlineOffset { get; set; }
    // 0x17000010
    public FieldType underlineThickness { get; set; }
    // 0x17000011
    public FieldType strikethroughOffset { get; set; }
    // 0x17000012
    public void strikethroughThickness { get; set; }
    // 0x17000013
    public U tabWidth { get; set; }
  }
}

namespace UnityEngine.TextCore
{
  // token 0x02000003
  public sealed struct GlyphRect
  {
    // 0x04000015
    int m_X;
    // 0x04000016
    int m_Y;
    // 0x04000017
    int m_Width;
    // 0x04000018
    int m_Height;
    // 0x04000019
    UnityEngine.TextCore.GlyphRect s_ZeroGlyphRect;
    // 0x06000024  slot 65535  RVA 0x04F256EC
    public int get_x();
    // 0x06000025  slot 65535  RVA 0x04F256F4
    public int get_y();
    // 0x06000026  slot 65535  RVA 0x04F256FC
    public int get_width();
    // 0x06000027  slot 65535  RVA 0x04F25704
    public int get_height();
    // 0x06000028  slot 65535  RVA 0x04F2570C
    public static UnityEngine.TextCore.GlyphRect get_zero();
    // 0x06000029  slot 65535  RVA 0x04F25770
    public void .ctor(int x, int y, int width, int height);
    // 0x0600002A  slot 2  RVA 0x04F2577C
    public virtual int GetHashCode();
    // 0x0600002B  slot 0  RVA 0x04F257EC
    public virtual bool Equals(object obj);
    // 0x0600002C  slot 4  RVA 0x04F25870
    public virtual sealed bool Equals(UnityEngine.TextCore.GlyphRect other);
    // 0x0600002D  slot 65535  RVA 0x04F25910
    private static void .cctor();
    // 0x17000014
    public T x { get; set; }
    // 0x17000015
    public T y { get; set; }
    // 0x17000016
    public T width { get; set; }
    // 0x17000017
    public T height { get; set; }
    // 0x17000018
    public T zero { get; set; }
  }
}

namespace UnityEngine.TextCore
{
  // token 0x02000004
  public sealed struct GlyphMetrics
  {
    // 0x0400001A
    float m_Width;
    // 0x0400001B
    float m_Height;
    // 0x0400001C
    float m_HorizontalBearingX;
    // 0x0400001D
    float m_HorizontalBearingY;
    // 0x0400001E
    float m_HorizontalAdvance;
    // 0x0600002E  slot 65535  RVA 0x04F254D8
    public float get_width();
    // 0x0600002F  slot 65535  RVA 0x04F254E0
    public float get_height();
    // 0x06000030  slot 65535  RVA 0x04F254E8
    public float get_horizontalBearingX();
    // 0x06000031  slot 65535  RVA 0x04F254F0
    public float get_horizontalBearingY();
    // 0x06000032  slot 65535  RVA 0x04F254F8
    public float get_horizontalAdvance();
    // 0x06000033  slot 65535  RVA 0x04F25500
    public void .ctor(float width, float height, float bearingX, float bearingY, float advance);
    // 0x06000034  slot 2  RVA 0x04F25510
    public virtual int GetHashCode();
    // 0x06000035  slot 0  RVA 0x04F25588
    public virtual bool Equals(object obj);
    // 0x06000036  slot 4  RVA 0x04F25614
    public virtual sealed bool Equals(UnityEngine.TextCore.GlyphMetrics other);
    // 0x17000019
    public T width { get; set; }
    // 0x1700001A
    public T height { get; set; }
    // 0x1700001B
    public T horizontalBearingX { get; set; }
    // 0x1700001C
    public T horizontalBearingY { get; set; }
    // 0x1700001D
    public T horizontalAdvance { get; set; }
  }
}

namespace UnityEngine.TextCore
{
  // token 0x02000005
  public class Glyph
  {
    // 0x0400001F
    uint m_Index;
    // 0x04000020
    UnityEngine.TextCore.GlyphMetrics m_Metrics;
    // 0x04000021
    UnityEngine.TextCore.GlyphRect m_GlyphRect;
    // 0x04000022
    float m_Scale;
    // 0x04000023
    int m_AtlasIndex;
    // 0x06000037  slot 65535  RVA 0x04F253B0
    public uint get_index();
    // 0x06000038  slot 65535  RVA 0x04F253B8
    public void set_index(uint value);
    // 0x06000039  slot 65535  RVA 0x04F253C0
    public UnityEngine.TextCore.GlyphMetrics get_metrics();
    // 0x0600003A  slot 65535  RVA 0x04F253D4
    public void set_metrics(UnityEngine.TextCore.GlyphMetrics value);
    // 0x0600003B  slot 65535  RVA 0x04F253E8
    public UnityEngine.TextCore.GlyphRect get_glyphRect();
    // 0x0600003C  slot 65535  RVA 0x04F253F4
    public void set_glyphRect(UnityEngine.TextCore.GlyphRect value);
    // 0x0600003D  slot 65535  RVA 0x04F253FC
    public float get_scale();
    // 0x0600003E  slot 65535  RVA 0x04F25404
    public void set_scale(float value);
    // 0x0600003F  slot 65535  RVA 0x04F2540C
    public int get_atlasIndex();
    // 0x06000040  slot 65535  RVA 0x04F25414
    public void set_atlasIndex(int value);
    // 0x06000041  slot 65535  RVA 0x04F2541C
    public void .ctor();
    // 0x06000042  slot 65535  RVA 0x04F23D10
    internal void .ctor(UnityEngine.TextCore.LowLevel.GlyphMarshallingStruct glyphStruct);
    // 0x06000043  slot 65535  RVA 0x04F25450
    public void .ctor(uint index, UnityEngine.TextCore.GlyphMetrics metrics, UnityEngine.TextCore.GlyphRect glyphRect, float scale, int atlasIndex);
    // 0x1700001E
    public T index { get; set; }
    // 0x1700001F
    public T metrics { get; set; }
    // 0x17000020
    public T glyphRect { get; set; }
    // 0x17000021
    public T scale { get; set; }
    // 0x17000022
    public T atlasIndex { get; set; }
  }
}

namespace UnityEngine.TextCore.LowLevel
{
  // token 0x02000006
  public sealed enum FontFeatureLookupFlags
  {
    // 0x04000024
    int value__;
    // 0x04000025
    UnityEngine.TextCore.LowLevel.FontFeatureLookupFlags None;
    // 0x04000026
    UnityEngine.TextCore.LowLevel.FontFeatureLookupFlags IgnoreLigatures;
    // 0x04000027
    UnityEngine.TextCore.LowLevel.FontFeatureLookupFlags IgnoreSpacingAdjustments;
  }
}

namespace UnityEngine.TextCore.LowLevel
{
  // token 0x02000007
  public sealed struct GlyphValueRecord
  {
    // 0x04000028
    float m_XPlacement;
    // 0x04000029
    float m_YPlacement;
    // 0x0400002A
    float m_XAdvance;
    // 0x0400002B
    float m_YAdvance;
    // 0x06000044  slot 65535  RVA 0x04F2595C
    public float get_xPlacement();
    // 0x06000045  slot 65535  RVA 0x04F25964
    public float get_yPlacement();
    // 0x06000046  slot 65535  RVA 0x04F2596C
    public float get_xAdvance();
    // 0x06000047  slot 65535  RVA 0x04F25974
    public float get_yAdvance();
    // 0x06000048  slot 2  RVA 0x04F2597C
    public virtual int GetHashCode();
    // 0x06000049  slot 0  RVA 0x04F259EC
    public virtual bool Equals(object obj);
    // 0x0600004A  slot 4  RVA 0x04F25A70
    public virtual sealed bool Equals(UnityEngine.TextCore.LowLevel.GlyphValueRecord other);
    // 0x17000023
    public T xPlacement { get; set; }
    // 0x17000024
    public T yPlacement { get; set; }
    // 0x17000025
    public T xAdvance { get; set; }
    // 0x17000026
    public T yAdvance { get; set; }
  }
}

namespace UnityEngine.TextCore.LowLevel
{
  // token 0x02000008
  public sealed struct GlyphAdjustmentRecord
  {
    // 0x0400002C
    uint m_GlyphIndex;
    // 0x0400002D
    UnityEngine.TextCore.LowLevel.GlyphValueRecord m_GlyphValueRecord;
    // 0x0600004B  slot 65535  RVA 0x04F254C4
    public uint get_glyphIndex();
    // 0x0600004C  slot 65535  RVA 0x04F254CC
    public UnityEngine.TextCore.LowLevel.GlyphValueRecord get_glyphValueRecord();
    // 0x17000027
    public T glyphIndex { get; set; }
    // 0x17000028
    public T glyphValueRecord { get; set; }
  }
}

namespace UnityEngine.TextCore.LowLevel
{
  // token 0x02000009
  public sealed struct GlyphPairAdjustmentRecord
  {
    // 0x0400002E
    UnityEngine.TextCore.LowLevel.GlyphAdjustmentRecord m_FirstAdjustmentRecord;
    // 0x0400002F
    UnityEngine.TextCore.LowLevel.GlyphAdjustmentRecord m_SecondAdjustmentRecord;
    // 0x04000030
    UnityEngine.TextCore.LowLevel.FontFeatureLookupFlags m_FeatureLookupFlags;
    // 0x0600004D  slot 65535  RVA 0x04F256C4
    public UnityEngine.TextCore.LowLevel.GlyphAdjustmentRecord get_firstAdjustmentRecord();
    // 0x0600004E  slot 65535  RVA 0x04F256D8
    public UnityEngine.TextCore.LowLevel.GlyphAdjustmentRecord get_secondAdjustmentRecord();
    // 0x17000029
    public T firstAdjustmentRecord { get; set; }
    // 0x1700002A
    public T secondAdjustmentRecord { get; set; }
  }
}

namespace UnityEngine.TextCore.LowLevel
{
  // token 0x0200000A
  public sealed enum GlyphLoadFlags
  {
    // 0x04000031
    int value__;
    // 0x04000032
    UnityEngine.TextCore.LowLevel.GlyphLoadFlags LOAD_DEFAULT;
    // 0x04000033
    UnityEngine.TextCore.LowLevel.GlyphLoadFlags LOAD_NO_SCALE;
    // 0x04000034
    UnityEngine.TextCore.LowLevel.GlyphLoadFlags LOAD_NO_HINTING;
    // 0x04000035
    UnityEngine.TextCore.LowLevel.GlyphLoadFlags LOAD_RENDER;
    // 0x04000036
    UnityEngine.TextCore.LowLevel.GlyphLoadFlags LOAD_NO_BITMAP;
    // 0x04000037
    UnityEngine.TextCore.LowLevel.GlyphLoadFlags LOAD_FORCE_AUTOHINT;
    // 0x04000038
    UnityEngine.TextCore.LowLevel.GlyphLoadFlags LOAD_MONOCHROME;
    // 0x04000039
    UnityEngine.TextCore.LowLevel.GlyphLoadFlags LOAD_NO_AUTOHINT;
    // 0x0400003A
    UnityEngine.TextCore.LowLevel.GlyphLoadFlags LOAD_COMPUTE_METRICS;
    // 0x0400003B
    UnityEngine.TextCore.LowLevel.GlyphLoadFlags LOAD_BITMAP_METRICS_ONLY;
  }
}

namespace UnityEngine.TextCore.LowLevel
{
  // token 0x0200000B
  public sealed enum FontEngineError
  {
    // 0x0400003C
    int value__;
    // 0x0400003D
    UnityEngine.TextCore.LowLevel.FontEngineError Success;
    // 0x0400003E
    UnityEngine.TextCore.LowLevel.FontEngineError Invalid_File_Path;
    // 0x0400003F
    UnityEngine.TextCore.LowLevel.FontEngineError Invalid_File_Format;
    // 0x04000040
    UnityEngine.TextCore.LowLevel.FontEngineError Invalid_File_Structure;
    // 0x04000041
    UnityEngine.TextCore.LowLevel.FontEngineError Invalid_File;
    // 0x04000042
    UnityEngine.TextCore.LowLevel.FontEngineError Invalid_Table;
    // 0x04000043
    UnityEngine.TextCore.LowLevel.FontEngineError Invalid_Glyph_Index;
    // 0x04000044
    UnityEngine.TextCore.LowLevel.FontEngineError Invalid_Character_Code;
    // 0x04000045
    UnityEngine.TextCore.LowLevel.FontEngineError Invalid_Pixel_Size;
    // 0x04000046
    UnityEngine.TextCore.LowLevel.FontEngineError Invalid_Library;
    // 0x04000047
    UnityEngine.TextCore.LowLevel.FontEngineError Invalid_Face;
    // 0x04000048
    UnityEngine.TextCore.LowLevel.FontEngineError Invalid_Library_or_Face;
    // 0x04000049
    UnityEngine.TextCore.LowLevel.FontEngineError Atlas_Generation_Cancelled;
    // 0x0400004A
    UnityEngine.TextCore.LowLevel.FontEngineError Invalid_SharedTextureData;
  }
}

namespace UnityEngine.TextCore.LowLevel
{
  // token 0x0200000C
  public sealed enum GlyphRenderMode
  {
    // 0x0400004B
    int value__;
    // 0x0400004C
    UnityEngine.TextCore.LowLevel.GlyphRenderMode SMOOTH_HINTED;
    // 0x0400004D
    UnityEngine.TextCore.LowLevel.GlyphRenderMode SMOOTH;
    // 0x0400004E
    UnityEngine.TextCore.LowLevel.GlyphRenderMode RASTER_HINTED;
    // 0x0400004F
    UnityEngine.TextCore.LowLevel.GlyphRenderMode RASTER;
    // 0x04000050
    UnityEngine.TextCore.LowLevel.GlyphRenderMode SDF;
    // 0x04000051
    UnityEngine.TextCore.LowLevel.GlyphRenderMode SDF8;
    // 0x04000052
    UnityEngine.TextCore.LowLevel.GlyphRenderMode SDF16;
    // 0x04000053
    UnityEngine.TextCore.LowLevel.GlyphRenderMode SDF32;
    // 0x04000054
    UnityEngine.TextCore.LowLevel.GlyphRenderMode SDFAA_HINTED;
    // 0x04000055
    UnityEngine.TextCore.LowLevel.GlyphRenderMode SDFAA;
  }
}

namespace UnityEngine.TextCore.LowLevel
{
  // token 0x0200000D
  public sealed enum GlyphPackingMode
  {
    // 0x04000056
    int value__;
    // 0x04000057
    UnityEngine.TextCore.LowLevel.GlyphPackingMode BestShortSideFit;
    // 0x04000058
    UnityEngine.TextCore.LowLevel.GlyphPackingMode BestLongSideFit;
    // 0x04000059
    UnityEngine.TextCore.LowLevel.GlyphPackingMode BestAreaFit;
    // 0x0400005A
    UnityEngine.TextCore.LowLevel.GlyphPackingMode BottomLeftRule;
    // 0x0400005B
    UnityEngine.TextCore.LowLevel.GlyphPackingMode ContactPointRule;
  }
}

namespace UnityEngine.TextCore.LowLevel
{
  // token 0x0200000E
  public sealed class FontEngine
  {
    // 0x0400005C
    UnityEngine.TextCore.Glyph[] s_Glyphs;
    // 0x0400005D
    uint[] s_GlyphIndexes_MarshallingArray_A;
    // 0x0400005E
    UnityEngine.TextCore.LowLevel.GlyphMarshallingStruct[] s_GlyphMarshallingStruct_IN;
    // 0x0400005F
    UnityEngine.TextCore.LowLevel.GlyphMarshallingStruct[] s_GlyphMarshallingStruct_OUT;
    // 0x04000060
    UnityEngine.TextCore.GlyphRect[] s_FreeGlyphRects;
    // 0x04000061
    UnityEngine.TextCore.GlyphRect[] s_UsedGlyphRects;
    // 0x04000062
    UnityEngine.TextCore.LowLevel.GlyphPairAdjustmentRecord[] s_PairAdjustmentRecords_MarshallingArray;
    // 0x04000063
    System.Collections.Generic.Dictionary<uint, UnityEngine.TextCore.Glyph> s_GlyphLookupDictionary;
    // 0x0600004F  slot 65535  RVA 0x04F238D8
    public static UnityEngine.TextCore.LowLevel.FontEngineError InitializeFontEngine();
    // 0x06000050  slot 65535  RVA 0x04F2394C
    private static int InitializeFontEngine_Internal();
    // 0x06000051  slot 65535  RVA 0x04F23980
    public static UnityEngine.TextCore.LowLevel.FontEngineError LoadFontFace(UnityEngine.Font font, int pointSize);
    // 0x06000052  slot 65535  RVA 0x04F23A10
    private static int LoadFontFace_With_Size_FromFont_Internal(UnityEngine.Font font, int pointSize);
    // 0x06000053  slot 65535  RVA 0x04F23A60
    public static UnityEngine.TextCore.FaceInfo GetFaceInfo();
    // 0x06000054  slot 65535  RVA 0x04F23B0C
    private static int GetFaceInfo_Internal(UnityEngine.TextCore.FaceInfo faceInfo);
    // 0x06000055  slot 65535  RVA 0x04F23B4C
    internal static uint GetGlyphIndex(uint unicode);
    // 0x06000056  slot 65535  RVA 0x04F23B8C
    public static bool TryGetGlyphWithUnicodeValue(uint unicode, UnityEngine.TextCore.LowLevel.GlyphLoadFlags flags, UnityEngine.TextCore.Glyph glyph);
    // 0x06000057  slot 65535  RVA 0x04F23CB8
    private static bool TryGetGlyphWithUnicodeValue_Internal(uint unicode, UnityEngine.TextCore.LowLevel.GlyphLoadFlags loadFlags, UnityEngine.TextCore.LowLevel.GlyphMarshallingStruct glyphStruct);
    // 0x06000058  slot 65535  RVA 0x04F23D80
    public static bool TryGetGlyphWithIndexValue(uint glyphIndex, UnityEngine.TextCore.LowLevel.GlyphLoadFlags flags, UnityEngine.TextCore.Glyph glyph);
    // 0x06000059  slot 65535  RVA 0x04F23EAC
    private static bool TryGetGlyphWithIndexValue_Internal(uint glyphIndex, UnityEngine.TextCore.LowLevel.GlyphLoadFlags loadFlags, UnityEngine.TextCore.LowLevel.GlyphMarshallingStruct glyphStruct);
    // 0x0600005A  slot 65535  RVA 0x04F23F04
    internal static bool TryAddGlyphToTexture(uint glyphIndex, int padding, UnityEngine.TextCore.LowLevel.GlyphPackingMode packingMode, System.Collections.Generic.List<UnityEngine.TextCore.GlyphRect> freeGlyphRects, System.Collections.Generic.List<UnityEngine.TextCore.GlyphRect> usedGlyphRects, UnityEngine.TextCore.LowLevel.GlyphRenderMode renderMode, UnityEngine.Texture2D texture, UnityEngine.TextCore.Glyph glyph);
    // 0x0600005B  slot 65535  RVA 0x04F243F4
    private static bool TryAddGlyphToTexture_Internal(uint glyphIndex, int padding, UnityEngine.TextCore.LowLevel.GlyphPackingMode packingMode, UnityEngine.TextCore.GlyphRect[] freeGlyphRects, int freeGlyphRectCount, UnityEngine.TextCore.GlyphRect[] usedGlyphRects, int usedGlyphRectCount, UnityEngine.TextCore.LowLevel.GlyphRenderMode renderMode, UnityEngine.Texture2D texture, UnityEngine.TextCore.LowLevel.GlyphMarshallingStruct glyph);
    // 0x0600005C  slot 65535  RVA 0x04F24498
    internal static bool TryAddGlyphsToTexture(System.Collections.Generic.List<uint> glyphIndexes, int padding, UnityEngine.TextCore.LowLevel.GlyphPackingMode packingMode, System.Collections.Generic.List<UnityEngine.TextCore.GlyphRect> freeGlyphRects, System.Collections.Generic.List<UnityEngine.TextCore.GlyphRect> usedGlyphRects, UnityEngine.TextCore.LowLevel.GlyphRenderMode renderMode, UnityEngine.Texture2D texture, UnityEngine.TextCore.Glyph[] glyphs);
    // 0x0600005D  slot 65535  RVA 0x04F24DD0
    private static bool TryAddGlyphsToTexture_Internal(uint[] glyphIndex, int padding, UnityEngine.TextCore.LowLevel.GlyphPackingMode packingMode, UnityEngine.TextCore.GlyphRect[] freeGlyphRects, int freeGlyphRectCount, UnityEngine.TextCore.GlyphRect[] usedGlyphRects, int usedGlyphRectCount, UnityEngine.TextCore.LowLevel.GlyphRenderMode renderMode, UnityEngine.Texture2D texture, UnityEngine.TextCore.LowLevel.GlyphMarshallingStruct[] glyphs, int glyphCount);
    // 0x0600005E  slot 65535  RVA 0x04F24E84
    internal static UnityEngine.TextCore.LowLevel.GlyphPairAdjustmentRecord[] GetGlyphPairAdjustmentTable(uint[] glyphIndexes);
    // 0x0600005F  slot 65535  RVA 0x04F25084
    internal static UnityEngine.TextCore.LowLevel.GlyphPairAdjustmentRecord[] GetGlyphPairAdjustmentRecords(System.Collections.Generic.List<uint> glyphIndexes, int recordCount);
    // 0x06000060  slot 65535  RVA 0x04F24FF4
    private static int PopulatePairAdjustmentRecordMarshallingArray_from_GlyphIndexes(uint[] glyphIndexes, int recordCount);
    // 0x06000061  slot 65535  RVA 0x04F25044
    private static int GetGlyphPairAdjustmentRecordsFromMarshallingArray(UnityEngine.TextCore.LowLevel.GlyphPairAdjustmentRecord[] glyphPairAdjustmentRecords);
    // 0x06000062  slot 65535  no body
    private static void GenericListToMarshallingArray(System.Collections.Generic.List<T> srcList, T[] dstArray);
    // 0x06000063  slot 65535  no body
    private static void SetMarshallingArraySize(T[] marshallingArray, int recordCount);
    // 0x06000064  slot 65535  RVA 0x04F25234
    internal static void ResetAtlasTexture(UnityEngine.Texture2D texture);
    // 0x06000065  slot 65535  RVA 0x04F25274
    private static void .cctor();
  }
}

namespace UnityEngine.TextCore.LowLevel
{
  // token 0x0200000F
  internal sealed struct FontEngineUtilities
  {
    // 0x06000066  slot 65535  RVA 0x04F24DB0
    internal static int MaxValue(int a, int b, int c);
  }
}

namespace UnityEngine.TextCore.LowLevel
{
  // token 0x02000010
  internal sealed struct GlyphMarshallingStruct
  {
    // 0x04000064
    uint index;
    // 0x04000065
    UnityEngine.TextCore.GlyphMetrics metrics;
    // 0x04000066
    UnityEngine.TextCore.GlyphRect glyphRect;
    // 0x04000067
    float scale;
    // 0x04000068
    int atlasIndex;
  }
}