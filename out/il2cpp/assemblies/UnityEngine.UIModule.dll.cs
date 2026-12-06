// UnityEngine.UIModule.dll (11 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace UnityEngine
{
  // token 0x02000002
  public interface ICanvasRaycastFilter
  {
    // 0x06000001  slot 0  no body
    public virtual bool IsRaycastLocationValid(UnityEngine.Vector2 sp, UnityEngine.Camera eventCamera);
  }
}

namespace UnityEngine
{
  // token 0x02000003
  public sealed class CanvasGroup : UnityEngine.Behaviour
  {
    // 0x06000002  slot 65535  RVA 0x04F3095C
    public float get_alpha();
    // 0x06000003  slot 65535  RVA 0x04F3099C
    public void set_alpha(float value);
    // 0x06000004  slot 65535  RVA 0x04F309EC
    public bool get_interactable();
    // 0x06000005  slot 65535  RVA 0x04F30A2C
    public void set_interactable(bool value);
    // 0x06000006  slot 65535  RVA 0x04F30A7C
    public bool get_blocksRaycasts();
    // 0x06000007  slot 65535  RVA 0x04F30ABC
    public void set_blocksRaycasts(bool value);
    // 0x06000008  slot 65535  RVA 0x04F30B0C
    public bool get_ignoreParentGroups();
    // 0x06000009  slot 65535  RVA 0x04F30B4C
    public void set_ignoreParentGroups(bool value);
    // 0x0600000A  slot 4  RVA 0x04F30B9C
    public virtual sealed bool IsRaycastLocationValid(UnityEngine.Vector2 sp, UnityEngine.Camera eventCamera);
    // 0x17000001
    public T alpha { get; set; }
    // 0x17000002
    public T interactable { get; set; }
    // 0x17000003
    public T blocksRaycasts { get; set; }
    // 0x17000004
    public T ignoreParentGroups { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000004
  public sealed class CanvasRenderer : UnityEngine.Component
  {
    // 0x04000001
    bool <isMask>k__BackingField;
    // 0x0600000B  slot 65535  RVA 0x04F30BDC
    public void set_hasPopInstruction(bool value);
    // 0x0600000C  slot 65535  RVA 0x04F30C2C
    public int get_materialCount();
    // 0x0600000D  slot 65535  RVA 0x04F30C6C
    public void set_materialCount(int value);
    // 0x0600000E  slot 65535  RVA 0x04F30CBC
    public void set_popMaterialCount(int value);
    // 0x0600000F  slot 65535  RVA 0x04F30D0C
    public int get_absoluteDepth();
    // 0x06000010  slot 65535  RVA 0x04F30D4C
    public bool get_hasMoved();
    // 0x06000011  slot 65535  RVA 0x04F30D8C
    public bool get_cullTransparentMesh();
    // 0x06000012  slot 65535  RVA 0x04F30DCC
    public void set_cullTransparentMesh(bool value);
    // 0x06000013  slot 65535  RVA 0x04F30E1C
    public bool get_cull();
    // 0x06000014  slot 65535  RVA 0x04F30E5C
    public void set_cull(bool value);
    // 0x06000015  slot 65535  RVA 0x04F30EAC
    public void SetColor(UnityEngine.Color color);
    // 0x06000016  slot 65535  RVA 0x04F30F54
    public UnityEngine.Color GetColor();
    // 0x06000017  slot 65535  RVA 0x04F31000
    public void EnableRectClipping(UnityEngine.Rect rect);
    // 0x06000018  slot 65535  RVA 0x04F310A8
    public void set_clippingSoftness(UnityEngine.Vector2 value);
    // 0x06000019  slot 65535  RVA 0x04F3114C
    public void DisableRectClipping();
    // 0x0600001A  slot 65535  RVA 0x04F3118C
    public void SetMaterial(UnityEngine.Material material, int index);
    // 0x0600001B  slot 65535  RVA 0x04F311E4
    public UnityEngine.Material GetMaterial(int index);
    // 0x0600001C  slot 65535  RVA 0x04F31234
    public void SetPopMaterial(UnityEngine.Material material, int index);
    // 0x0600001D  slot 65535  RVA 0x04F3128C
    public void SetTexture(UnityEngine.Texture texture);
    // 0x0600001E  slot 65535  RVA 0x04F312DC
    public void SetAlphaTexture(UnityEngine.Texture texture);
    // 0x0600001F  slot 65535  RVA 0x04F3132C
    public void SetMesh(UnityEngine.Mesh mesh);
    // 0x06000020  slot 65535  RVA 0x04F3137C
    public void Clear();
    // 0x06000021  slot 65535  RVA 0x04F313BC
    public void SetAlpha(float alpha);
    // 0x06000022  slot 65535  RVA 0x04F313F0
    public void SetMaterial(UnityEngine.Material material, UnityEngine.Texture texture);
    // 0x06000023  slot 65535  RVA 0x04F3152C
    public UnityEngine.Material GetMaterial();
    // 0x06000024  slot 65535  RVA 0x04F31570
    public static void SplitUIVertexStreams(System.Collections.Generic.List<UnityEngine.UIVertex> verts, System.Collections.Generic.List<UnityEngine.Vector3> positions, System.Collections.Generic.List<UnityEngine.Color32> colors, System.Collections.Generic.List<UnityEngine.Vector4> uv0S, System.Collections.Generic.List<UnityEngine.Vector4> uv1S, System.Collections.Generic.List<UnityEngine.Vector4> uv2S, System.Collections.Generic.List<UnityEngine.Vector4> uv3S, System.Collections.Generic.List<UnityEngine.Vector3> normals, System.Collections.Generic.List<UnityEngine.Vector4> tangents, System.Collections.Generic.List<int> indices);
    // 0x06000025  slot 65535  RVA 0x04F3173C
    public static void CreateUIVertexStream(System.Collections.Generic.List<UnityEngine.UIVertex> verts, System.Collections.Generic.List<UnityEngine.Vector3> positions, System.Collections.Generic.List<UnityEngine.Color32> colors, System.Collections.Generic.List<UnityEngine.Vector4> uv0S, System.Collections.Generic.List<UnityEngine.Vector4> uv1S, System.Collections.Generic.List<UnityEngine.Vector4> uv2S, System.Collections.Generic.List<UnityEngine.Vector4> uv3S, System.Collections.Generic.List<UnityEngine.Vector3> normals, System.Collections.Generic.List<UnityEngine.Vector4> tangents, System.Collections.Generic.List<int> indices);
    // 0x06000026  slot 65535  RVA 0x04F31884
    public static void AddUIVertexStream(System.Collections.Generic.List<UnityEngine.UIVertex> verts, System.Collections.Generic.List<UnityEngine.Vector3> positions, System.Collections.Generic.List<UnityEngine.Color32> colors, System.Collections.Generic.List<UnityEngine.Vector4> uv0S, System.Collections.Generic.List<UnityEngine.Vector4> uv1S, System.Collections.Generic.List<UnityEngine.Vector4> uv2S, System.Collections.Generic.List<UnityEngine.Vector4> uv3S, System.Collections.Generic.List<UnityEngine.Vector3> normals, System.Collections.Generic.List<UnityEngine.Vector4> tangents);
    // 0x06000027  slot 65535  RVA 0x04F316EC
    private static void SplitIndicesStreamsInternal(object verts, object indices);
    // 0x06000028  slot 65535  RVA 0x04F3164C
    private static void SplitUIVertexStreamsInternal(object verts, object positions, object colors, object uv0S, object uv1S, object uv2S, object uv3S, object normals, object tangents);
    // 0x06000029  slot 65535  RVA 0x04F317E0
    private static void CreateUIVertexStreamInternal(object verts, object positions, object colors, object uv0S, object uv1S, object uv2S, object uv3S, object normals, object tangents, object indices);
    // 0x0600002A  slot 65535  RVA 0x04F30F04
    private void SetColor_Injected(UnityEngine.Color color);
    // 0x0600002B  slot 65535  RVA 0x04F30FB0
    private void GetColor_Injected(UnityEngine.Color ret);
    // 0x0600002C  slot 65535  RVA 0x04F31058
    private void EnableRectClipping_Injected(UnityEngine.Rect rect);
    // 0x0600002D  slot 65535  RVA 0x04F310FC
    private void set_clippingSoftness_Injected(UnityEngine.Vector2 value);
    // 0x17000005
    public void hasPopInstruction { get; set; }
    // 0x17000006
    public T materialCount { get; set; }
    // 0x17000007
    public void popMaterialCount { get; set; }
    // 0x17000008
    public T absoluteDepth { get; set; }
    // 0x17000009
    public T hasMoved { get; set; }
    // 0x1700000A
    public T cullTransparentMesh { get; set; }
    // 0x1700000B
    public T cull { get; set; }
    // 0x1700000C
    public void clippingSoftness { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000005
  public sealed class RectTransformUtility
  {
    // 0x04000002
    UnityEngine.Vector3[] s_Corners;
    // 0x0600002E  slot 65535  RVA 0x04F31924
    public static UnityEngine.Vector2 PixelAdjustPoint(UnityEngine.Vector2 point, UnityEngine.Transform elementTransform, UnityEngine.Canvas canvas);
    // 0x0600002F  slot 65535  RVA 0x04F31A3C
    public static UnityEngine.Rect PixelAdjustRect(UnityEngine.RectTransform rectTransform, UnityEngine.Canvas canvas);
    // 0x06000030  slot 65535  RVA 0x04F31B40
    private static bool PointInRectangle(UnityEngine.Vector2 screenPoint, UnityEngine.RectTransform rect, UnityEngine.Camera cam, UnityEngine.Vector4 offset);
    // 0x06000031  slot 65535  RVA 0x04F31C5C
    public static bool RectangleContainsScreenPoint(UnityEngine.RectTransform rect, UnityEngine.Vector2 screenPoint);
    // 0x06000032  slot 65535  RVA 0x04F31CD8
    public static bool RectangleContainsScreenPoint(UnityEngine.RectTransform rect, UnityEngine.Vector2 screenPoint, UnityEngine.Camera cam);
    // 0x06000033  slot 65535  RVA 0x04F31D98
    public static bool RectangleContainsScreenPoint(UnityEngine.RectTransform rect, UnityEngine.Vector2 screenPoint, UnityEngine.Camera cam, UnityEngine.Vector4 offset);
    // 0x06000034  slot 65535  RVA 0x04F31E50
    public static bool ScreenPointToWorldPointInRectangle(UnityEngine.RectTransform rect, UnityEngine.Vector2 screenPoint, UnityEngine.Camera cam, UnityEngine.Vector3 worldPoint);
    // 0x06000035  slot 65535  RVA 0x04F32100
    public static bool ScreenPointToLocalPointInRectangle(UnityEngine.RectTransform rect, UnityEngine.Vector2 screenPoint, UnityEngine.Camera cam, UnityEngine.Vector2 localPoint);
    // 0x06000036  slot 65535  RVA 0x04F31FE8
    public static UnityEngine.Ray ScreenPointToRay(UnityEngine.Camera cam, UnityEngine.Vector2 screenPos);
    // 0x06000037  slot 65535  RVA 0x04F321E0
    public static UnityEngine.Vector2 WorldToScreenPoint(UnityEngine.Camera cam, UnityEngine.Vector3 worldPoint);
    // 0x06000038  slot 65535  RVA 0x04F3229C
    public static void FlipLayoutOnAxis(UnityEngine.RectTransform rect, int axis, bool keepPositioning, bool recursive);
    // 0x06000039  slot 65535  RVA 0x04F32554
    public static void FlipLayoutAxes(UnityEngine.RectTransform rect, bool keepPositioning, bool recursive);
    // 0x0600003A  slot 65535  RVA 0x04F327E4
    private static UnityEngine.Vector2 GetTransposed(UnityEngine.Vector2 input);
    // 0x0600003B  slot 65535  RVA 0x04F327F4
    private static void .cctor();
    // 0x0600003C  slot 65535  RVA 0x04F319D4
    private static void PixelAdjustPoint_Injected(UnityEngine.Vector2 point, UnityEngine.Transform elementTransform, UnityEngine.Canvas canvas, UnityEngine.Vector2 ret);
    // 0x0600003D  slot 65535  RVA 0x04F31AE8
    private static void PixelAdjustRect_Injected(UnityEngine.RectTransform rectTransform, UnityEngine.Canvas canvas, UnityEngine.Rect ret);
    // 0x0600003E  slot 65535  RVA 0x04F31BF4
    private static bool PointInRectangle_Injected(UnityEngine.Vector2 screenPoint, UnityEngine.RectTransform rect, UnityEngine.Camera cam, UnityEngine.Vector4 offset);
  }
}

namespace UnityEngine
{
  // token 0x02000006
  public sealed enum RenderMode
  {
    // 0x04000003
    int value__;
    // 0x04000004
    UnityEngine.RenderMode ScreenSpaceOverlay;
    // 0x04000005
    UnityEngine.RenderMode ScreenSpaceCamera;
    // 0x04000006
    UnityEngine.RenderMode WorldSpace;
  }
}

namespace UnityEngine
{
  // token 0x02000007
  public sealed enum AdditionalCanvasShaderChannels
  {
    // 0x04000007
    int value__;
    // 0x04000008
    UnityEngine.AdditionalCanvasShaderChannels None;
    // 0x04000009
    UnityEngine.AdditionalCanvasShaderChannels TexCoord1;
    // 0x0400000A
    UnityEngine.AdditionalCanvasShaderChannels TexCoord2;
    // 0x0400000B
    UnityEngine.AdditionalCanvasShaderChannels TexCoord3;
    // 0x0400000C
    UnityEngine.AdditionalCanvasShaderChannels Normal;
    // 0x0400000D
    UnityEngine.AdditionalCanvasShaderChannels Tangent;
  }
}

  // token 0x02000009
  public sealed class WillRenderCanvases : System.MulticastDelegate
  {
    // 0x06000061  slot 65535  RVA 0x04F32930
    public void .ctor(object object, System.IntPtr method);
    // 0x06000062  slot 13  RVA 0x04F30748
    public virtual void Invoke();
    // 0x06000063  slot 14  RVA 0x04F32990
    public virtual System.IAsyncResult BeginInvoke(System.AsyncCallback callback, object object);
    // 0x06000064  slot 15  RVA 0x04F329BC
    public virtual void EndInvoke(System.IAsyncResult result);
  }

namespace UnityEngine
{
  // token 0x02000008
  public sealed class Canvas : UnityEngine.Behaviour
  {
    // 0x0400000E
    WillRenderCanvases preWillRenderCanvases;
    // 0x0400000F
    WillRenderCanvases willRenderCanvases;
    // 0x0600003F  slot 65535  RVA 0x04F2FC64
    public static void add_preWillRenderCanvases(WillRenderCanvases value);
    // 0x06000040  slot 65535  RVA 0x04F2FD20
    public static void remove_preWillRenderCanvases(WillRenderCanvases value);
    // 0x06000041  slot 65535  RVA 0x04F2FDDC
    public static void add_willRenderCanvases(WillRenderCanvases value);
    // 0x06000042  slot 65535  RVA 0x04F2FE9C
    public static void remove_willRenderCanvases(WillRenderCanvases value);
    // 0x06000043  slot 65535  RVA 0x04F2FF5C
    public UnityEngine.RenderMode get_renderMode();
    // 0x06000044  slot 65535  RVA 0x04F2FF9C
    public void set_renderMode(UnityEngine.RenderMode value);
    // 0x06000045  slot 65535  RVA 0x04F2FFEC
    public bool get_isRootCanvas();
    // 0x06000046  slot 65535  RVA 0x04F3002C
    public float get_scaleFactor();
    // 0x06000047  slot 65535  RVA 0x04F3006C
    public void set_scaleFactor(float value);
    // 0x06000048  slot 65535  RVA 0x04F300BC
    public float get_referencePixelsPerUnit();
    // 0x06000049  slot 65535  RVA 0x04F300FC
    public void set_referencePixelsPerUnit(float value);
    // 0x0600004A  slot 65535  RVA 0x04F3014C
    public bool get_pixelPerfect();
    // 0x0600004B  slot 65535  RVA 0x04F3018C
    public void set_planeDistance(float value);
    // 0x0600004C  slot 65535  RVA 0x04F301DC
    public int get_renderOrder();
    // 0x0600004D  slot 65535  RVA 0x04F3021C
    public bool get_overrideSorting();
    // 0x0600004E  slot 65535  RVA 0x04F3025C
    public void set_overrideSorting(bool value);
    // 0x0600004F  slot 65535  RVA 0x04F302AC
    public int get_sortingOrder();
    // 0x06000050  slot 65535  RVA 0x04F302EC
    public void set_sortingOrder(int value);
    // 0x06000051  slot 65535  RVA 0x04F3033C
    public int get_targetDisplay();
    // 0x06000052  slot 65535  RVA 0x04F3037C
    public int get_sortingLayerID();
    // 0x06000053  slot 65535  RVA 0x04F303BC
    public void set_sortingLayerID(int value);
    // 0x06000054  slot 65535  RVA 0x04F3040C
    public UnityEngine.AdditionalCanvasShaderChannels get_additionalShaderChannels();
    // 0x06000055  slot 65535  RVA 0x04F3044C
    public void set_additionalShaderChannels(UnityEngine.AdditionalCanvasShaderChannels value);
    // 0x06000056  slot 65535  RVA 0x04F3049C
    public UnityEngine.Canvas get_rootCanvas();
    // 0x06000057  slot 65535  RVA 0x04F304DC
    public UnityEngine.Vector2 get_renderingDisplaySize();
    // 0x06000058  slot 65535  RVA 0x04F30584
    public UnityEngine.Camera get_worldCamera();
    // 0x06000059  slot 65535  RVA 0x04F305C4
    public void set_worldCamera(UnityEngine.Camera value);
    // 0x0600005A  slot 65535  RVA 0x04F30614
    public static UnityEngine.Material GetDefaultCanvasMaterial();
    // 0x0600005B  slot 65535  RVA 0x04F30648
    public static UnityEngine.Material GetETC1SupportedCanvasMaterial();
    // 0x0600005C  slot 65535  RVA 0x04F3067C
    public static void ForceUpdateCanvases();
    // 0x0600005D  slot 65535  RVA 0x04F30690
    private static void SendPreWillRenderCanvases();
    // 0x0600005E  slot 65535  RVA 0x04F306EC
    private static void SendWillRenderCanvases();
    // 0x0600005F  slot 65535  RVA 0x04F30954
    public void .ctor();
    // 0x06000060  slot 65535  RVA 0x04F30534
    private void get_renderingDisplaySize_Injected(UnityEngine.Vector2 ret);
    // 0x1700000D
    public T renderMode { get; set; }
    // 0x1700000E
    public T isRootCanvas { get; set; }
    // 0x1700000F
    public T scaleFactor { get; set; }
    // 0x17000010
    public T referencePixelsPerUnit { get; set; }
    // 0x17000011
    public T pixelPerfect { get; set; }
    // 0x17000012
    public void planeDistance { get; set; }
    // 0x17000013
    public ArrayType renderOrder { get; set; }
    // 0x17000014
    public FieldType overrideSorting { get; set; }
    // 0x17000015
    public ReturnType sortingOrder { get; set; }
    // 0x17000016
    public FieldType targetDisplay { get; set; }
    // 0x17000017
    public FieldType sortingLayerID { get; set; }
    // 0x17000018
    public ReturnType additionalShaderChannels { get; set; }
    // 0x17000019
    public ReturnType rootCanvas { get; set; }
    // 0x1700001A
    public ReturnType renderingDisplaySize { get; set; }
    // 0x1700001B
    public ReturnType worldCamera { get; set; }
    // 0x14000001
    public event WillRenderCanvases preWillRenderCanvases;
    // 0x14000002
    public event WillRenderCanvases willRenderCanvases;
  }
}

  // token 0x0200000B
  public sealed enum SampleType
  {
    // 0x04000010
    int value__;
    // 0x04000011
    SampleType Layout;
    // 0x04000012
    SampleType Render;
  }

namespace UnityEngine
{
  // token 0x0200000A
  public sealed interface UISystemProfilerApi
  {
    // 0x06000065  slot 65535  RVA 0x04F32860
    public static void BeginSample(SampleType type);
    // 0x06000066  slot 65535  RVA 0x04F328A0
    public static void EndSample(SampleType type);
    // 0x06000067  slot 65535  RVA 0x04F328E0
    public static void AddMarker(string name, UnityEngine.Object obj);
  }
}