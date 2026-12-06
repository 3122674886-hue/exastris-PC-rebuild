// Coffee.SoftMaskForUGUI.dll (10 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace Coffee.UISoftMask
{
  // token 0x02000002
  internal sealed interface GraphicConnectorExtension
  {
    // 0x06000001  slot 65535  RVA 0x04EF2D5C
    public static void SetVerticesDirtyEx(UnityEngine.UI.Graphic graphic);
    // 0x06000002  slot 65535  RVA 0x04EF2DD4
    public static void SetMaterialDirtyEx(UnityEngine.UI.Graphic graphic);
    // 0x06000003  slot 65535  no body
    public static T GetComponentInParentEx(UnityEngine.Component component, bool includeInactive);
  }
}

  // token 0x02000004
  private sealed class <>c
  {
    // 0x04000004
    <>c <>9;
    // 0x04000005
    System.Comparison<Coffee.UISoftMask.GraphicConnector> <>9__4_0;
    // 0x0600000D  slot 65535  RVA 0x04EF761C
    private static void .cctor();
    // 0x0600000E  slot 65535  RVA 0x04EF767C
    public void .ctor();
    // 0x0600000F  slot 65535  RVA 0x04EF7684
    internal int <AddConnector>b__4_0(Coffee.UISoftMask.GraphicConnector x, Coffee.UISoftMask.GraphicConnector y);
  }

namespace Coffee.UISoftMask
{
  // token 0x02000003
  public class GraphicConnector
  {
    // 0x04000001
    System.Collections.Generic.List<Coffee.UISoftMask.GraphicConnector> s_Connectors;
    // 0x04000002
    System.Collections.Generic.Dictionary<System.Type, Coffee.UISoftMask.GraphicConnector> s_ConnectorMap;
    // 0x04000003
    Coffee.UISoftMask.GraphicConnector s_EmptyConnector;
    // 0x06000004  slot 65535  RVA 0x04EF2654
    private static void Init();
    // 0x06000005  slot 65535  RVA 0x04EF26CC
    protected static void AddConnector(Coffee.UISoftMask.GraphicConnector connector);
    // 0x06000006  slot 65535  RVA 0x04EF2854
    public static Coffee.UISoftMask.GraphicConnector FindConnector(UnityEngine.UI.Graphic graphic);
    // 0x06000007  slot 4  RVA 0x04EF2B40
    protected virtual int get_priority();
    // 0x06000008  slot 5  RVA 0x04EF2B48
    protected virtual bool IsValid(UnityEngine.UI.Graphic graphic);
    // 0x06000009  slot 6  RVA 0x04EF2B50
    public virtual void SetVerticesDirty(UnityEngine.UI.Graphic graphic);
    // 0x0600000A  slot 7  RVA 0x04EF2BE0
    public virtual void SetMaterialDirty(UnityEngine.UI.Graphic graphic);
    // 0x0600000B  slot 65535  RVA 0x04EF26C4
    public void .ctor();
    // 0x0600000C  slot 65535  RVA 0x04EF2C70
    private static void .cctor();
    // 0x17000001
    public T priority { get; set; }
  }
}

namespace Coffee.UISoftMask
{
  // token 0x02000005
  internal class MaterialEntry
  {
    // 0x04000006
    UnityEngine.Material material;
    // 0x04000007
    int referenceCount;
    // 0x06000010  slot 65535  RVA 0x04EF3144
    public void Release();
    // 0x06000011  slot 65535  RVA 0x04EF3020
    public void .ctor();
  }
}

namespace Coffee.UISoftMask
{
  // token 0x02000006
  internal sealed interface MaterialCache
  {
    // 0x04000008
    System.Collections.Generic.Dictionary<UnityEngine.Hash128, Coffee.UISoftMask.MaterialEntry> s_MaterialMap;
    // 0x06000012  slot 65535  RVA 0x04EF2E4C
    public static UnityEngine.Material Register(UnityEngine.Material material, UnityEngine.Hash128 hash, System.Action<UnityEngine.Material> onModify);
    // 0x06000013  slot 65535  RVA 0x04EF3028
    public static void Unregister(UnityEngine.Hash128 hash);
    // 0x06000014  slot 65535  RVA 0x04EF31E8
    private static void .cctor();
  }
}

  // token 0x02000008
  public sealed enum DownSamplingRate
  {
    // 0x0400002B
    int value__;
    // 0x0400002C
    DownSamplingRate None;
    // 0x0400002D
    DownSamplingRate x1;
    // 0x0400002E
    DownSamplingRate x2;
    // 0x0400002F
    DownSamplingRate x4;
    // 0x04000030
    DownSamplingRate x8;
  }

  // token 0x02000009
  private sealed class <>c
  {
    // 0x04000031
    <>c <>9;
    // 0x04000032
    System.Predicate<Coffee.UISoftMask.SoftMask> <>9__81_0;
    // 0x0600003B  slot 65535  RVA 0x04EF76D4
    private static void .cctor();
    // 0x0600003C  slot 65535  RVA 0x04EF7734
    public void .ctor();
    // 0x0600003D  slot 65535  RVA 0x04EF773C
    internal bool <SetParent>b__81_0(Coffee.UISoftMask.SoftMask x);
  }

namespace Coffee.UISoftMask
{
  // token 0x02000007
  public class SoftMask : UnityEngine.UI.Mask
  {
    // 0x04000009
    System.Collections.Generic.List<Coffee.UISoftMask.SoftMask>[] s_TmpSoftMasks;
    // 0x0400000A
    UnityEngine.Color[] s_ClearColors;
    // 0x0400000B
    bool s_UVStartsAtTop;
    // 0x0400000C
    bool s_IsMetal;
    // 0x0400000D
    UnityEngine.Shader s_SoftMaskShader;
    // 0x0400000E
    UnityEngine.Texture2D s_ReadTexture;
    // 0x0400000F
    System.Collections.Generic.List<Coffee.UISoftMask.SoftMask> s_ActiveSoftMasks;
    // 0x04000010
    System.Collections.Generic.List<Coffee.UISoftMask.SoftMask> s_TempRelatables;
    // 0x04000011
    System.Collections.Generic.Dictionary<int, UnityEngine.Matrix4x4> s_PreviousViewProjectionMatrices;
    // 0x04000012
    System.Collections.Generic.Dictionary<int, UnityEngine.Matrix4x4> s_NowViewProjectionMatrices;
    // 0x04000013
    int s_StencilCompId;
    // 0x04000014
    int s_ColorMaskId;
    // 0x04000015
    int s_MainTexId;
    // 0x04000016
    int s_SoftnessId;
    // 0x04000017
    int s_Alpha;
    // 0x04000018
    int s_PreviousWidth;
    // 0x04000019
    int s_PreviousHeight;
    // 0x0400001A
    UnityEngine.MaterialPropertyBlock _mpb;
    // 0x0400001B
    UnityEngine.Rendering.CommandBuffer _cb;
    // 0x0400001C
    UnityEngine.Material _material;
    // 0x0400001D
    UnityEngine.RenderTexture _softMaskBuffer;
    // 0x0400001E
    int _stencilDepth;
    // 0x0400001F
    UnityEngine.Mesh _mesh;
    // 0x04000020
    Coffee.UISoftMask.SoftMask _parent;
    // 0x04000021
    System.Collections.Generic.List<Coffee.UISoftMask.SoftMask> _children;
    // 0x04000022
    bool _hasChanged;
    // 0x04000023
    bool _hasStencilStateChanged;
    // 0x04000024
    DownSamplingRate m_DownSamplingRate;
    // 0x04000025
    float m_Softness;
    // 0x04000026
    float m_Alpha;
    // 0x04000027
    bool m_IgnoreParent;
    // 0x04000028
    bool m_PartOfParent;
    // 0x04000029
    bool m_IgnoreSelfGraphic;
    // 0x0400002A
    bool m_IgnoreSelfStencil;
    // 0x06000015  slot 65535  RVA 0x04EF3270
    public DownSamplingRate get_downSamplingRate();
    // 0x06000016  slot 65535  RVA 0x04EF3278
    public void set_downSamplingRate(DownSamplingRate value);
    // 0x06000017  slot 65535  RVA 0x04EF3330
    public float get_softness();
    // 0x06000018  slot 65535  RVA 0x04EF3338
    public void set_softness(float value);
    // 0x06000019  slot 65535  RVA 0x04EF339C
    public float get_alpha();
    // 0x0600001A  slot 65535  RVA 0x04EF33A4
    public void set_alpha(float value);
    // 0x0600001B  slot 65535  RVA 0x04EF3408
    public bool get_ignoreParent();
    // 0x0600001C  slot 65535  RVA 0x04EF3410
    public void set_ignoreParent(bool value);
    // 0x0600001D  slot 65535  RVA 0x04EF3460
    public bool get_partOfParent();
    // 0x0600001E  slot 65535  RVA 0x04EF3468
    public void set_partOfParent(bool value);
    // 0x0600001F  slot 65535  RVA 0x04EF34B8
    public UnityEngine.RenderTexture get_softMaskBuffer();
    // 0x06000020  slot 65535  RVA 0x04EF3854
    public bool get_hasChanged();
    // 0x06000021  slot 65535  RVA 0x04EF3298
    private void set_hasChanged(bool value);
    // 0x06000022  slot 65535  RVA 0x04EF38E0
    public Coffee.UISoftMask.SoftMask get_parent();
    // 0x06000023  slot 65535  RVA 0x04EF38E8
    public bool get_ignoreSelfGraphic();
    // 0x06000024  slot 65535  RVA 0x04EF38F0
    public void set_ignoreSelfGraphic(bool value);
    // 0x06000025  slot 65535  RVA 0x04EF3940
    public bool get_ignoreSelfStencil();
    // 0x06000026  slot 65535  RVA 0x04EF3948
    public void set_ignoreSelfStencil(bool value);
    // 0x06000027  slot 65535  RVA 0x04EF39A8
    private UnityEngine.Material get_material();
    // 0x06000028  slot 65535  RVA 0x04EF3B60
    private UnityEngine.Mesh get_mesh();
    // 0x06000029  slot 22  RVA 0x04EF3C20
    public virtual UnityEngine.Material GetModifiedMaterial(UnityEngine.Material baseMaterial);
    // 0x0600002A  slot 23  RVA 0x04EF3D28
    private virtual sealed void UnityEngine.UI.IMeshModifier.ModifyMesh(UnityEngine.Mesh mesh);
    // 0x0600002B  slot 24  RVA 0x04EF3D54
    private virtual sealed void UnityEngine.UI.IMeshModifier.ModifyMesh(UnityEngine.UI.VertexHelper verts);
    // 0x0600002C  slot 65535  RVA 0x04EF3DF8
    public bool IsRaycastLocationValid(UnityEngine.Vector2 sp, UnityEngine.Camera eventCamera, UnityEngine.UI.Graphic g, int[] interactions);
    // 0x0600002D  slot 21  RVA 0x04EF440C
    public virtual bool IsRaycastLocationValid(UnityEngine.Vector2 sp, UnityEngine.Camera eventCamera);
    // 0x0600002E  slot 5  RVA 0x04EF4414
    protected virtual void OnEnable();
    // 0x0600002F  slot 7  RVA 0x04EF481C
    protected virtual void OnDisable();
    // 0x06000030  slot 12  RVA 0x04EF4D9C
    protected virtual void OnTransformParentChanged();
    // 0x06000031  slot 10  RVA 0x04EF4EF4
    protected virtual void OnRectTransformDimensionsChange();
    // 0x06000032  slot 65535  RVA 0x04EF4EFC
    private static void UpdateMaskTextures();
    // 0x06000033  slot 65535  RVA 0x04EF5784
    private void UpdateMaskTexture();
    // 0x06000034  slot 65535  RVA 0x04EF3748
    private static void GetDownSamplingSize(DownSamplingRate rate, int w, int h);
    // 0x06000035  slot 65535  RVA 0x04EF36B4
    private static void ReleaseRt(UnityEngine.RenderTexture tmpRT);
    // 0x06000036  slot 65535  RVA 0x04EF4D04
    private static void ReleaseObject(UnityEngine.Object obj);
    // 0x06000037  slot 65535  RVA 0x04EF4A24
    private void SetParent(Coffee.UISoftMask.SoftMask newParent);
    // 0x06000038  slot 65535  RVA 0x04EF4050
    private float GetPixelValue(int x, int y, int[] interactions);
    // 0x06000039  slot 65535  RVA 0x04EF61C4
    public void .ctor();
    // 0x0600003A  slot 65535  RVA 0x04EF624C
    private static void .cctor();
    // 0x17000002
    public T downSamplingRate { get; set; }
    // 0x17000003
    public T softness { get; set; }
    // 0x17000004
    public T alpha { get; set; }
    // 0x17000005
    public T ignoreParent { get; set; }
    // 0x17000006
    public T partOfParent { get; set; }
    // 0x17000007
    public T softMaskBuffer { get; set; }
    // 0x17000008
    public T hasChanged { get; set; }
    // 0x17000009
    public ArrayType parent { get; set; }
    // 0x1700000A
    public FieldType ignoreSelfGraphic { get; set; }
    // 0x1700000B
    public ReturnType ignoreSelfStencil { get; set; }
    // 0x1700000C
    public FieldType material { get; set; }
    // 0x1700000D
    public FieldType mesh { get; set; }
  }
}

namespace Coffee.UISoftMask
{
  // token 0x0200000A
  public class SoftMaskable : UnityEngine.MonoBehaviour
  {
    // 0x04000033
    int kVisibleInside;
    // 0x04000034
    int kVisibleOutside;
    // 0x04000035
    UnityEngine.Hash128 k_InvalidHash;
    // 0x04000036
    int s_SoftMaskTexId;
    // 0x04000037
    int s_StencilCompId;
    // 0x04000038
    int s_MaskInteractionId;
    // 0x04000039
    int s_GameVPId;
    // 0x0400003A
    int s_GameTVPId;
    // 0x0400003B
    System.Collections.Generic.List<Coffee.UISoftMask.SoftMaskable> s_ActiveSoftMaskables;
    // 0x0400003C
    int[] s_Interactions;
    // 0x0400003D
    bool m_Inverse;
    // 0x0400003E
    int m_MaskInteraction;
    // 0x0400003F
    bool m_UseStencil;
    // 0x04000040
    bool m_RaycastFilter;
    // 0x04000041
    UnityEngine.UI.Graphic _graphic;
    // 0x04000042
    Coffee.UISoftMask.SoftMask _softMask;
    // 0x04000043
    UnityEngine.Hash128 _effectMaterialHash;
    // 0x04000044
    UnityEngine.Material <modifiedMaterial>k__BackingField;
    // 0x0600003E  slot 65535  RVA 0x04EF65AC
    public bool get_inverse();
    // 0x0600003F  slot 65535  RVA 0x04EF65BC
    public void set_inverse(bool value);
    // 0x06000040  slot 65535  RVA 0x04EF6690
    public bool get_raycastFilter();
    // 0x06000041  slot 65535  RVA 0x04EF6698
    public void set_raycastFilter(bool value);
    // 0x06000042  slot 65535  RVA 0x04EF66A4
    public bool get_useStencil();
    // 0x06000043  slot 65535  RVA 0x04EF66AC
    public void set_useStencil(bool value);
    // 0x06000044  slot 65535  RVA 0x04EF65F4
    public UnityEngine.UI.Graphic get_graphic();
    // 0x06000045  slot 65535  RVA 0x04EF66E0
    public Coffee.UISoftMask.SoftMask get_softMask();
    // 0x06000046  slot 65535  RVA 0x04EF6780
    public UnityEngine.Material get_modifiedMaterial();
    // 0x06000047  slot 65535  RVA 0x04EF6788
    private void set_modifiedMaterial(UnityEngine.Material value);
    // 0x06000048  slot 4  RVA 0x04EF6790
    private virtual sealed UnityEngine.Material UnityEngine.UI.IMaterialModifier.GetModifiedMaterial(UnityEngine.Material baseMaterial);
    // 0x06000049  slot 5  RVA 0x04EF69C0
    private virtual sealed bool UnityEngine.ICanvasRaycastFilter.IsRaycastLocationValid(UnityEngine.Vector2 sp, UnityEngine.Camera eventCamera);
    // 0x0600004A  slot 65535  RVA 0x04EF7044
    public void SetMaskInteraction(UnityEngine.SpriteMaskInteraction intr);
    // 0x0600004B  slot 65535  RVA 0x04EF7064
    public void SetMaskInteraction(UnityEngine.SpriteMaskInteraction layer0, UnityEngine.SpriteMaskInteraction layer1, UnityEngine.SpriteMaskInteraction layer2, UnityEngine.SpriteMaskInteraction layer3);
    // 0x0600004C  slot 65535  RVA 0x04EF7088
    private void OnEnable();
    // 0x0600004D  slot 65535  RVA 0x04EF7240
    private void OnDisable();
    // 0x0600004E  slot 65535  RVA 0x04EF7334
    public void .ctor();
    // 0x0600004F  slot 65535  RVA 0x04EF734C
    private static void .cctor();
    // 0x06000050  slot 65535  RVA 0x04EF73C4
    private void <UnityEngine.UI.IMaterialModifier.GetModifiedMaterial>b__34_0(UnityEngine.Material mat);
    // 0x1700000E
    public T inverse { get; set; }
    // 0x1700000F
    public T raycastFilter { get; set; }
    // 0x17000010
    public T useStencil { get; set; }
    // 0x17000011
    public T graphic { get; set; }
    // 0x17000012
    public T softMask { get; set; }
    // 0x17000013
    public T modifiedMaterial { get; set; }
  }
}