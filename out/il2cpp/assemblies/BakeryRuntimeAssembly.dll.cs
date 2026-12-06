// BakeryRuntimeAssembly.dll (33 types)


  // token 0x02000001
  internal class <Module>
  {
  }

  // token 0x02000002
  public class BakeryAlwaysRender : UnityEngine.MonoBehaviour
  {
    // 0x06000001  slot 65535  RVA 0x04EE47FC
    public void .ctor();
  }

  // token 0x02000003
  public class BakeryDirectLight : BakeryLight
  {
    // 0x04000001
    float shadowSpread;
    // 0x04000002
    int samples;
    // 0x04000003
    int bitmask;
    // 0x04000004
    bool bakeToIndirect;
    // 0x04000005
    bool shadowmask;
    // 0x04000006
    bool shadowmaskDenoise;
    // 0x04000007
    UnityEngine.Texture2D cloudShadow;
    // 0x04000008
    float cloudShadowTilingX;
    // 0x04000009
    float cloudShadowTilingY;
    // 0x0400000A
    float cloudShadowOffsetX;
    // 0x0400000B
    float cloudShadowOffsetY;
    // 0x0400000C
    int UID;
    // 0x0400000D
    int lightsChanged;
    // 0x06000002  slot 65535  RVA 0x04EE4804
    public void .ctor();
    // 0x06000003  slot 65535  RVA 0x04EE4864
    private static void .cctor();
  }

  // token 0x02000005
  public sealed enum BakeryLightType
  {
    // 0x04000011
    int value__;
    // 0x04000012
    BakeryLightType Point;
    // 0x04000013
    BakeryLightType Direct;
    // 0x04000014
    BakeryLightType Sky;
    // 0x04000015
    BakeryLightType Mesh;
  }

  // token 0x02000004
  public interface BakeryLight : UnityEngine.MonoBehaviour
  {
    // 0x0400000E
    UnityEngine.Color color;
    // 0x0400000F
    float intensity;
    // 0x04000010
    float indirectIntensity;
    // 0x06000004  slot 65535  RVA 0x04EE4828
    protected void .ctor();
  }

  // token 0x02000006
  public class BakeryLightMesh : BakeryLight
  {
    // 0x04000016
    int UID;
    // 0x04000017
    UnityEngine.Texture2D texture;
    // 0x04000018
    float cutoff;
    // 0x04000019
    int samples;
    // 0x0400001A
    int samples2;
    // 0x0400001B
    int bitmask;
    // 0x0400001C
    bool selfShadow;
    // 0x0400001D
    bool bakeToIndirect;
    // 0x0400001E
    int lmid;
    // 0x0400001F
    int lightsChanged;
    // 0x06000005  slot 65535  RVA 0x04EE4868
    private void OnDrawGizmosSelected();
    // 0x06000006  slot 65535  RVA 0x04EE496C
    public void .ctor();
    // 0x06000007  slot 65535  RVA 0x04EE499C
    private static void .cctor();
  }

  // token 0x02000007
  public sealed struct BakeryLightmapGroupPlain
  {
    // 0x04000020
    string name;
    // 0x04000021
    string outputPath;
    // 0x04000022
    int resolution;
    // 0x04000023
    int id;
    // 0x04000024
    int renderMode;
    // 0x04000025
    int renderDirMode;
    // 0x04000026
    int atlasPacker;
    // 0x04000027
    bool vertexBake;
    // 0x04000028
    bool containsTerrains;
    // 0x04000029
    bool probes;
    // 0x0400002A
    bool isImplicit;
    // 0x0400002B
    bool computeSSS;
    // 0x0400002C
    int sssSamples;
    // 0x0400002D
    float sssDensity;
    // 0x0400002E
    float sssR;
    // 0x0400002F
    float sssG;
    // 0x04000030
    float sssB;
    // 0x04000031
    float fakeShadowBias;
    // 0x04000032
    bool transparentSelfShadow;
    // 0x04000033
    bool flipNormal;
    // 0x04000034
    string parentName;
    // 0x04000035
    int sceneLodLevel;
  }

  // token 0x02000009
  public sealed enum ftLMGroupMode
  {
    // 0x04000056
    int value__;
    // 0x04000057
    ftLMGroupMode OriginalUV;
    // 0x04000058
    ftLMGroupMode PackAtlas;
    // 0x04000059
    ftLMGroupMode Vertex;
  }

  // token 0x0200000A
  public sealed enum RenderMode
  {
    // 0x0400005A
    int value__;
    // 0x0400005B
    RenderMode FullLighting;
    // 0x0400005C
    RenderMode Indirect;
    // 0x0400005D
    RenderMode Shadowmask;
    // 0x0400005E
    RenderMode Subtractive;
    // 0x0400005F
    RenderMode AmbientOcclusionOnly;
    // 0x04000060
    RenderMode Auto;
  }

  // token 0x0200000B
  public sealed enum RenderDirMode
  {
    // 0x04000061
    int value__;
    // 0x04000062
    RenderDirMode None;
    // 0x04000063
    RenderDirMode BakedNormalMaps;
    // 0x04000064
    RenderDirMode DominantDirection;
    // 0x04000065
    RenderDirMode RNM;
    // 0x04000066
    RenderDirMode SH;
    // 0x04000067
    RenderDirMode ProbeSH;
    // 0x04000068
    RenderDirMode Auto;
  }

  // token 0x0200000C
  public sealed enum AtlasPacker
  {
    // 0x04000069
    int value__;
    // 0x0400006A
    AtlasPacker Default;
    // 0x0400006B
    AtlasPacker xatlas;
    // 0x0400006C
    AtlasPacker Auto;
  }

  // token 0x02000008
  public class BakeryLightmapGroup : UnityEngine.ScriptableObject
  {
    // 0x04000036
    int resolution;
    // 0x04000037
    int bitmask;
    // 0x04000038
    int id;
    // 0x04000039
    int sortingID;
    // 0x0400003A
    bool isImplicit;
    // 0x0400003B
    float area;
    // 0x0400003C
    int totalVertexCount;
    // 0x0400003D
    int vertexCounter;
    // 0x0400003E
    int sceneLodLevel;
    // 0x0400003F
    string sceneName;
    // 0x04000040
    string prefixName;
    // 0x04000041
    string explicitGroupName;
    // 0x04000042
    string outputPath;
    // 0x04000043
    bool containsTerrains;
    // 0x04000044
    bool probes;
    // 0x04000045
    ftLMGroupMode mode;
    // 0x04000046
    RenderMode renderMode;
    // 0x04000047
    RenderDirMode renderDirMode;
    // 0x04000048
    AtlasPacker atlasPacker;
    // 0x04000049
    bool computeSSS;
    // 0x0400004A
    int sssSamples;
    // 0x0400004B
    float sssDensity;
    // 0x0400004C
    UnityEngine.Color sssColor;
    // 0x0400004D
    float sssScale;
    // 0x0400004E
    float fakeShadowBias;
    // 0x0400004F
    bool transparentSelfShadow;
    // 0x04000050
    bool flipNormal;
    // 0x04000051
    string parentName;
    // 0x04000052
    string overridePath;
    // 0x04000053
    bool fixPos3D;
    // 0x04000054
    UnityEngine.Vector3 voxelSize;
    // 0x04000055
    int passedFilter;
    // 0x06000008  slot 65535  RVA 0x04EE49A0
    public BakeryLightmapGroupPlain GetPlainStruct();
    // 0x06000009  slot 65535  RVA 0x04EE4A7C
    public void .ctor();
  }

  // token 0x0200000D
  public class BakeryLightmapGroupSelector : UnityEngine.MonoBehaviour
  {
    // 0x0400006D
    UnityEngine.Object lmgroupAsset;
    // 0x0400006E
    bool instanceResolutionOverride;
    // 0x0400006F
    int instanceResolution;
    // 0x04000070
    System.Collections.Generic.List<BakeryLightmapGroup> containedSubGroups;
    // 0x0600000A  slot 65535  RVA 0x04EE4B24
    public void .ctor();
  }

  // token 0x0200000E
  public class BakeryLightmappedPrefab : UnityEngine.MonoBehaviour
  {
    // 0x04000071
    System.EventHandler OnClearLods;
    // 0x04000072
    System.EventHandler OnReimportLods;
    // 0x0600000B  slot 65535  RVA 0x04EE4B34
    public static void add_OnClearLods(System.EventHandler value);
    // 0x0600000C  slot 65535  RVA 0x04EE4BF0
    public static void remove_OnClearLods(System.EventHandler value);
    // 0x0600000D  slot 65535  RVA 0x04EE4CAC
    public static void add_OnReimportLods(System.EventHandler value);
    // 0x0600000E  slot 65535  RVA 0x04EE4D6C
    public static void remove_OnReimportLods(System.EventHandler value);
    // 0x0600000F  slot 65535  RVA 0x04EE4E2C
    public void ClearLods();
    // 0x06000010  slot 65535  RVA 0x04EE4E98
    public void ReimpotLods();
    // 0x06000011  slot 65535  RVA 0x04EE4F04
    public ftLightmapsStorage FindPrefabStorage();
    // 0x06000012  slot 65535  RVA 0x04EE4FEC
    public void .ctor();
    // 0x14000001
    public event System.EventHandler OnClearLods;
    // 0x14000002
    public event System.EventHandler OnReimportLods;
  }

  // token 0x0200000F
  public class BakeryPackAsSingleSquare : UnityEngine.MonoBehaviour
  {
    // 0x06000013  slot 65535  RVA 0x04EE4FF4
    public void .ctor();
  }

  // token 0x02000011
  public sealed enum ftLightProjectionMode
  {
    // 0x04000088
    int value__;
    // 0x04000089
    ftLightProjectionMode Omni;
    // 0x0400008A
    ftLightProjectionMode Cookie;
    // 0x0400008B
    ftLightProjectionMode Cubemap;
    // 0x0400008C
    ftLightProjectionMode IES;
    // 0x0400008D
    ftLightProjectionMode Cone;
  }

  // token 0x02000012
  public sealed enum Direction
  {
    // 0x0400008E
    int value__;
    // 0x0400008F
    Direction NegativeY;
    // 0x04000090
    Direction PositiveZ;
  }

  // token 0x02000010
  public class BakeryPointLight : BakeryLight
  {
    // 0x04000073
    int UID;
    // 0x04000074
    float shadowSpread;
    // 0x04000075
    float cutoff;
    // 0x04000076
    bool realisticFalloff;
    // 0x04000077
    int samples;
    // 0x04000078
    ftLightProjectionMode projMode;
    // 0x04000079
    UnityEngine.Texture2D cookie;
    // 0x0400007A
    float angle;
    // 0x0400007B
    float innerAngle;
    // 0x0400007C
    UnityEngine.Cubemap cubemap;
    // 0x0400007D
    UnityEngine.Object iesFile;
    // 0x0400007E
    int bitmask;
    // 0x0400007F
    bool bakeToIndirect;
    // 0x04000080
    bool shadowmask;
    // 0x04000081
    float falloffMinRadius;
    // 0x04000082
    int shadowmaskGroupID;
    // 0x04000083
    Direction directionMode;
    // 0x04000084
    float GIZMO_MAXSIZE;
    // 0x04000085
    float GIZMO_SCALE;
    // 0x04000086
    float screenRadius;
    // 0x04000087
    int lightsChanged;
    // 0x06000014  slot 65535  RVA 0x04EE4FFC
    public void .ctor();
    // 0x06000015  slot 65535  RVA 0x04EE5038
    private static void .cctor();
  }

  // token 0x02000014
  public sealed enum CaptureMode
  {
    // 0x04000097
    int value__;
    // 0x04000098
    CaptureMode None;
    // 0x04000099
    CaptureMode CaptureInPlace;
    // 0x0400009A
    CaptureMode CaptureToAsset;
    // 0x0400009B
    CaptureMode LoadCaptured;
  }

  // token 0x02000013
  public class BakerySector : UnityEngine.MonoBehaviour
  {
    // 0x04000091
    CaptureMode captureMode;
    // 0x04000092
    string captureAssetName;
    // 0x04000093
    BakerySectorCapture captureAsset;
    // 0x04000094
    bool allowUVPaddingAdjustment;
    // 0x04000095
    System.Collections.Generic.List<UnityEngine.Transform> tforms;
    // 0x04000096
    System.Collections.Generic.List<UnityEngine.Transform> cpoints;
    // 0x06000016  slot 65535  RVA 0x04EE503C
    private void OnDrawGizmosSelected();
    // 0x06000017  slot 65535  RVA 0x04EE5174
    public void .ctor();
  }

  // token 0x02000015
  public class BakerySectorCapture : UnityEngine.ScriptableObject
  {
    // 0x06000018  slot 65535  RVA 0x04EE5228
    public void .ctor();
  }

  // token 0x02000016
  public class BakerySkyLight : BakeryLight
  {
    // 0x0400009C
    string texName;
    // 0x0400009D
    int samples;
    // 0x0400009E
    bool hemispherical;
    // 0x0400009F
    int bitmask;
    // 0x040000A0
    bool bakeToIndirect;
    // 0x040000A1
    bool tangentSH;
    // 0x040000A2
    bool correctRotation;
    // 0x040000A3
    UnityEngine.Cubemap cubemap;
    // 0x040000A4
    int UID;
    // 0x040000A5
    int lightsChanged;
    // 0x06000019  slot 65535  RVA 0x04EE5230
    public void .ctor();
    // 0x0600001A  slot 65535  RVA 0x04EE5294
    private static void .cctor();
  }

  // token 0x02000018
  public sealed enum Encoding
  {
    // 0x040000B9
    int value__;
    // 0x040000BA
    Encoding Half4;
    // 0x040000BB
    Encoding RGBA8;
    // 0x040000BC
    Encoding RGBA8Mono;
  }

  // token 0x02000019
  public sealed enum ShadowmaskEncoding
  {
    // 0x040000BD
    int value__;
    // 0x040000BE
    ShadowmaskEncoding RGBA8;
    // 0x040000BF
    ShadowmaskEncoding A8;
  }

  // token 0x02000017
  public class BakeryVolume : UnityEngine.MonoBehaviour
  {
    // 0x040000A6
    bool enableBaking;
    // 0x040000A7
    UnityEngine.Bounds bounds;
    // 0x040000A8
    bool adaptiveRes;
    // 0x040000A9
    float voxelsPerUnit;
    // 0x040000AA
    int resolutionX;
    // 0x040000AB
    int resolutionY;
    // 0x040000AC
    int resolutionZ;
    // 0x040000AD
    Encoding encoding;
    // 0x040000AE
    ShadowmaskEncoding shadowmaskEncoding;
    // 0x040000AF
    bool denoise;
    // 0x040000B0
    bool isGlobal;
    // 0x040000B1
    UnityEngine.Texture3D bakedTexture0;
    // 0x040000B2
    UnityEngine.Texture3D bakedTexture1;
    // 0x040000B3
    UnityEngine.Texture3D bakedTexture2;
    // 0x040000B4
    UnityEngine.Texture3D bakedTexture3;
    // 0x040000B5
    UnityEngine.Texture3D bakedMask;
    // 0x040000B6
    bool supportRotationAfterBake;
    // 0x040000B7
    BakeryVolume globalVolume;
    // 0x040000B8
    UnityEngine.Transform tform;
    // 0x0600001B  slot 65535  RVA 0x04EE5298
    public UnityEngine.Vector3 GetMin();
    // 0x0600001C  slot 65535  RVA 0x04EE52A4
    public UnityEngine.Vector3 GetInvSize();
    // 0x0600001D  slot 65535  RVA 0x04EE5310
    public UnityEngine.Matrix4x4 GetMatrix();
    // 0x0600001E  slot 65535  RVA 0x04EE5484
    public void SetGlobalParams();
    // 0x0600001F  slot 65535  RVA 0x04EE56D8
    public void UpdateBounds();
    // 0x06000020  slot 65535  RVA 0x04EE5778
    public void OnEnable();
    // 0x06000021  slot 65535  RVA 0x04EE57E0
    public void .ctor();
  }

  // token 0x0200001A
  public class BakeryVolumeReceiver : UnityEngine.MonoBehaviour
  {
    // 0x040000C0
    bool forceUsage;
    // 0x040000C1
    int enterCounter;
    // 0x040000C2
    BakeryVolumeTrigger movableTrigger;
    // 0x040000C3
    UnityEngine.MeshRenderer[] renderers;
    // 0x040000C4
    UnityEngine.MaterialPropertyBlock current;
    // 0x06000022  slot 65535  RVA 0x04EE589C
    private void Awake();
    // 0x06000023  slot 65535  RVA 0x04EE5934
    public void SetPropertyBlock(UnityEngine.MaterialPropertyBlock mb);
    // 0x06000024  slot 65535  RVA 0x04EE59B4
    private void LateUpdate();
    // 0x06000025  slot 65535  RVA 0x04EE5B1C
    public void .ctor();
  }

  // token 0x0200001B
  public class BakeryVolumeTrigger : UnityEngine.MonoBehaviour
  {
    // 0x040000C5
    bool movable;
    // 0x040000C6
    BakeryVolume vol;
    // 0x040000C7
    UnityEngine.MaterialPropertyBlock mb;
    // 0x040000C8
    UnityEngine.MaterialPropertyBlock mbEmpty;
    // 0x040000C9
    int mVolumeMin;
    // 0x040000CA
    int mVolumeInvSize;
    // 0x06000026  slot 65535  RVA 0x04EE5B24
    private void Awake();
    // 0x06000027  slot 65535  RVA 0x04EE5E34
    private void OnTriggerEnter(UnityEngine.Collider c);
    // 0x06000028  slot 65535  RVA 0x04EE5F9C
    private void OnTriggerExit(UnityEngine.Collider c);
    // 0x06000029  slot 65535  RVA 0x04EE5A4C
    public void UpdateBounds();
    // 0x0600002A  slot 65535  RVA 0x04EE6114
    public void .ctor();
  }

  // token 0x0200001C
  public class ftGlobalStorage : UnityEngine.ScriptableObject
  {
    // 0x0600002B  slot 65535  RVA 0x04EE611C
    public void .ctor();
  }

  // token 0x0200001E
  private sealed struct LightmapAdditionalData
  {
    // 0x040000CF
    UnityEngine.Texture2D rnm0;
    // 0x040000D0
    UnityEngine.Texture2D rnm1;
    // 0x040000D1
    UnityEngine.Texture2D rnm2;
    // 0x040000D2
    int mode;
  }

  // token 0x0200001D
  public class ftLightmaps
  {
    // 0x040000CB
    System.EventHandler OnRefreshScene;
    // 0x040000CC
    System.Collections.Generic.List<int> lightmapRefCount;
    // 0x040000CD
    System.Collections.Generic.List<LightmapAdditionalData> globalMapsAdditional;
    // 0x040000CE
    int directionalMode;
    // 0x0600002C  slot 65535  RVA 0x04EE6124
    public static void add_OnRefreshScene(System.EventHandler value);
    // 0x0600002D  slot 65535  RVA 0x04EE6218
    public static void remove_OnRefreshScene(System.EventHandler value);
    // 0x0600002E  slot 65535  RVA 0x04EE630C
    private static void .cctor();
    // 0x0600002F  slot 65535  RVA 0x04EE63F4
    private static void SetDirectionalMode();
    // 0x06000030  slot 65535  RVA 0x04EE6494
    private static void OnSceneChangedPlay(UnityEngine.SceneManagement.Scene prev, UnityEngine.SceneManagement.Scene next);
    // 0x06000031  slot 65535  RVA 0x04EE64EC
    public static void RefreshFull();
    // 0x06000032  slot 65535  RVA 0x04EE84C4
    public static UnityEngine.GameObject FindInScene(string nm, UnityEngine.SceneManagement.Scene scn);
    // 0x06000033  slot 65535  RVA 0x04EE8608
    private static UnityEngine.Texture2D GetEmptyDirectionTex(ftLightmapsStorage storage);
    // 0x06000034  slot 65535  RVA 0x04EE66DC
    public static void RefreshScene(UnityEngine.SceneManagement.Scene scene, ftLightmapsStorage storage, bool updateNonBaked);
    // 0x06000035  slot 65535  RVA 0x04EE8620
    public static void UnloadScene(ftLightmapsStorage storage);
    // 0x06000036  slot 65535  RVA 0x04EE88F8
    public static void RefreshScene2(UnityEngine.SceneManagement.Scene scene, ftLightmapsStorage storage);
    // 0x06000037  slot 65535  RVA 0x04EE8B94
    private static void SetRendererLODLightmaps(UnityEngine.Renderer renderer);
    // 0x06000038  slot 65535  RVA 0x04EE9224
    public void .ctor();
    // 0x14000003
    public event System.EventHandler OnRefreshScene;
  }

  // token 0x0200001F
  public class ftLightmapsStorage : UnityEngine.MonoBehaviour
  {
    // 0x040000D3
    System.Collections.Generic.List<UnityEngine.Texture2D> maps;
    // 0x040000D4
    System.Collections.Generic.List<UnityEngine.Texture2D> masks;
    // 0x040000D5
    System.Collections.Generic.List<UnityEngine.Texture2D> dirMaps;
    // 0x040000D6
    System.Collections.Generic.List<UnityEngine.Texture2D> rnmMaps0;
    // 0x040000D7
    System.Collections.Generic.List<UnityEngine.Texture2D> rnmMaps1;
    // 0x040000D8
    System.Collections.Generic.List<UnityEngine.Texture2D> rnmMaps2;
    // 0x040000D9
    System.Collections.Generic.List<int> mapsMode;
    // 0x040000DA
    System.Collections.Generic.List<UnityEngine.Renderer> bakedRenderers;
    // 0x040000DB
    System.Collections.Generic.List<int> bakedIDs;
    // 0x040000DC
    System.Collections.Generic.List<UnityEngine.Vector4> bakedScaleOffset;
    // 0x040000DD
    System.Collections.Generic.List<UnityEngine.Mesh> bakedVertexColorMesh;
    // 0x040000DE
    System.Collections.Generic.List<UnityEngine.Renderer> nonBakedRenderers;
    // 0x040000DF
    System.Collections.Generic.List<UnityEngine.Light> bakedLights;
    // 0x040000E0
    System.Collections.Generic.List<int> bakedLightChannels;
    // 0x040000E1
    System.Collections.Generic.List<UnityEngine.Terrain> bakedRenderersTerrain;
    // 0x040000E2
    System.Collections.Generic.List<int> bakedIDsTerrain;
    // 0x040000E3
    System.Collections.Generic.List<UnityEngine.Vector4> bakedScaleOffsetTerrain;
    // 0x040000E4
    System.Collections.Generic.List<string> bakedLightProbesPaths;
    // 0x040000E5
    System.Collections.Generic.List<UnityEngine.OrientedBounds> bakedObbs;
    // 0x040000E6
    System.Collections.Generic.List<string> assetList;
    // 0x040000E7
    System.Collections.Generic.List<int> uvOverlapAssetList;
    // 0x040000E8
    int[] idremap;
    // 0x040000E9
    bool usesRealtimeGI;
    // 0x040000EA
    UnityEngine.Texture2D emptyDirectionTex;
    // 0x040000EB
    bool anyVolumes;
    // 0x040000EC
    bool compressedVolumes;
    // 0x06000039  slot 65535  RVA 0x04EE922C
    public void SetMaps(System.Collections.Generic.List<UnityEngine.Texture2D> newMapsList);
    // 0x0600003A  slot 65535  RVA 0x04EE92D0
    private void Awake();
    // 0x0600003B  slot 65535  RVA 0x04EE935C
    private void Start();
    // 0x0600003C  slot 65535  RVA 0x04EE93D8
    private void OnDestroy();
    // 0x0600003D  slot 65535  RVA 0x04EE9438
    public void .ctor();
  }

  // token 0x02000020
  public class ftLocalStorage : UnityEngine.ScriptableObject
  {
    // 0x040000ED
    System.Collections.Generic.List<string> modifiedAssetPathList;
    // 0x040000EE
    System.Collections.Generic.List<int> modifiedAssetPaddingHash;
    // 0x0600003E  slot 65535  RVA 0x04EE97E8
    public void .ctor();
  }

  // token 0x02000021
  public sealed interface ftUniqueIDRegistry
  {
    // 0x040000EF
    System.Collections.Generic.Dictionary<int, int> Mapping;
    // 0x040000F0
    System.Collections.Generic.Dictionary<int, int> MappingInv;
    // 0x0600003F  slot 65535  RVA 0x04EE98A0
    public static void Deregister(int id);
    // 0x06000040  slot 65535  RVA 0x04EE9A34
    public static void Register(int id, int value);
    // 0x06000041  slot 65535  RVA 0x04EE9988
    public static int GetInstanceId(int id);
    // 0x06000042  slot 65535  RVA 0x04EE9B4C
    public static int GetUID(int instanceId);
    // 0x06000043  slot 65535  RVA 0x04EE9BF8
    private static void .cctor();
  }