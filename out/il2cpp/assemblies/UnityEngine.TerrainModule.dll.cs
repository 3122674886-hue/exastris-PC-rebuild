// UnityEngine.TerrainModule.dll (18 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace UnityEngine
{
  // token 0x02000002
  public sealed class Terrain : UnityEngine.Behaviour
  {
    // 0x06000001  slot 65535  RVA 0x04F11B6C
    public UnityEngine.TerrainData get_terrainData();
    // 0x06000002  slot 65535  RVA 0x04F11BAC
    public float get_treeDistance();
    // 0x06000003  slot 65535  RVA 0x04F11BEC
    public void set_treeDistance(float value);
    // 0x06000004  slot 65535  RVA 0x04F11C3C
    public float get_detailObjectDistance();
    // 0x06000005  slot 65535  RVA 0x04F11C7C
    public void set_detailObjectDistance(float value);
    // 0x06000006  slot 65535  RVA 0x04F11CCC
    public float get_detailObjectDensity();
    // 0x06000007  slot 65535  RVA 0x04F11D0C
    public int get_lightmapIndex();
    // 0x06000008  slot 65535  RVA 0x04F11D4C
    public void set_lightmapIndex(int value);
    // 0x06000009  slot 65535  RVA 0x04F11D9C
    public void set_lightmapScaleOffset(UnityEngine.Vector4 value);
    // 0x0600000A  slot 65535  RVA 0x04F11E44
    public void set_materialTemplate(UnityEngine.Material value);
    // 0x0600000B  slot 65535  RVA 0x04F11E94
    public bool get_allowAutoConnect();
    // 0x0600000C  slot 65535  RVA 0x04F11ED4
    public int get_groupingID();
    // 0x0600000D  slot 65535  RVA 0x04F11F14
    public UnityEngine.RenderTexture get_normalmapTexture();
    // 0x0600000E  slot 65535  RVA 0x04F11F54
    public void SetNeighbors(UnityEngine.Terrain left, UnityEngine.Terrain top, UnityEngine.Terrain right, UnityEngine.Terrain bottom);
    // 0x0600000F  slot 65535  RVA 0x04F11FC4
    public void SetSplatMaterialPropertyBlock(UnityEngine.MaterialPropertyBlock properties);
    // 0x06000010  slot 65535  RVA 0x04F12014
    public static UnityEngine.Terrain[] get_activeTerrains();
    // 0x06000011  slot 65535  RVA 0x04F12048
    public void .ctor();
    // 0x06000012  slot 65535  RVA 0x04F11DF4
    private void set_lightmapScaleOffset_Injected(UnityEngine.Vector4 value);
    // 0x17000001
    public T terrainData { get; set; }
    // 0x17000002
    public T treeDistance { get; set; }
    // 0x17000003
    public T detailObjectDistance { get; set; }
    // 0x17000004
    public T detailObjectDensity { get; set; }
    // 0x17000005
    public T lightmapIndex { get; set; }
    // 0x17000006
    public void lightmapScaleOffset { get; set; }
    // 0x17000007
    public void materialTemplate { get; set; }
    // 0x17000008
    public T allowAutoConnect { get; set; }
    // 0x17000009
    public T groupingID { get; set; }
    // 0x1700000A
    public TProcessor normalmapTexture { get; set; }
    // 0x1700000B
    public ReturnType activeTerrains { get; set; }
  }
}

  // token 0x02000004
  private sealed enum BoundaryValueType
  {
    // 0x04000010
    int value__;
    // 0x04000011
    BoundaryValueType MaxHeightmapRes;
    // 0x04000012
    BoundaryValueType MinDetailResPerPatch;
    // 0x04000013
    BoundaryValueType MaxDetailResPerPatch;
    // 0x04000014
    BoundaryValueType MaxDetailPatchCount;
    // 0x04000015
    BoundaryValueType MaxDetailsPerRes;
    // 0x04000016
    BoundaryValueType MinAlphamapRes;
    // 0x04000017
    BoundaryValueType MaxAlphamapRes;
    // 0x04000018
    BoundaryValueType MinBaseMapRes;
    // 0x04000019
    BoundaryValueType MaxBaseMapRes;
  }

namespace UnityEngine
{
  // token 0x02000003
  public sealed class TerrainData
  {
    // 0x04000001
    string k_ScriptingInterfaceName;
    // 0x04000002
    string k_ScriptingInterfacePrefix;
    // 0x04000003
    string k_HeightmapPrefix;
    // 0x04000004
    string k_DetailDatabasePrefix;
    // 0x04000005
    string k_TreeDatabasePrefix;
    // 0x04000006
    string k_SplatDatabasePrefix;
    // 0x04000007
    int k_MaximumResolution;
    // 0x04000008
    int k_MinimumDetailResolutionPerPatch;
    // 0x04000009
    int k_MaximumDetailResolutionPerPatch;
    // 0x0400000A
    int k_MaximumDetailPatchCount;
    // 0x0400000B
    int k_MaximumDetailsPerRes;
    // 0x0400000C
    int k_MinimumAlphamapResolution;
    // 0x0400000D
    int k_MaximumAlphamapResolution;
    // 0x0400000E
    int k_MinimumBaseMapResolution;
    // 0x0400000F
    int k_MaximumBaseMapResolution;
    // 0x06000013  slot 65535  RVA 0x04F12AA8
    private static int GetBoundaryValue(BoundaryValueType type);
    // 0x06000014  slot 65535  RVA 0x04F12AE8
    public void .ctor();
    // 0x06000015  slot 65535  RVA 0x04F12BA0
    private static void Internal_Create(UnityEngine.TerrainData terrainData);
    // 0x06000016  slot 65535  RVA 0x04F12BE0
    public UnityEngine.RenderTexture get_heightmapTexture();
    // 0x06000017  slot 65535  RVA 0x04F12C20
    public int get_heightmapResolution();
    // 0x06000018  slot 65535  RVA 0x04F12C60
    private int get_internalHeightmapResolution();
    // 0x06000019  slot 65535  RVA 0x04F12CA0
    public UnityEngine.Vector3 get_heightmapScale();
    // 0x0600001A  slot 65535  RVA 0x04F12D50
    public UnityEngine.Vector3 get_size();
    // 0x0600001B  slot 65535  RVA 0x04F12E00
    public float GetHeight(int x, int y);
    // 0x0600001C  slot 65535  RVA 0x04F12E58
    public float[,] GetHeights(int xBase, int yBase, int width, int height);
    // 0x0600001D  slot 65535  RVA 0x04F12F8C
    private float[,] Internal_GetHeights(int xBase, int yBase, int width, int height);
    // 0x0600001E  slot 65535  RVA 0x04F12FFC
    public void SetHeights(int xBase, int yBase, float[,] heights);
    // 0x0600001F  slot 65535  RVA 0x04F13308
    private void Internal_SetHeights(int xBase, int yBase, int width, int height, float[,] heights);
    // 0x06000020  slot 65535  RVA 0x04F13388
    public UnityEngine.DetailPrototype[] get_detailPrototypes();
    // 0x06000021  slot 65535  RVA 0x04F133C8
    public int get_alphamapLayers();
    // 0x06000022  slot 65535  RVA 0x04F13408
    internal float GetAlphamapResolutionInternal();
    // 0x06000023  slot 65535  RVA 0x04F13448
    public UnityEngine.Texture2D GetAlphamapTexture(int index);
    // 0x06000024  slot 65535  RVA 0x04F13498
    public int get_alphamapTextureCount();
    // 0x06000025  slot 65535  RVA 0x04F134D8
    public UnityEngine.TerrainLayer[] get_terrainLayers();
    // 0x06000026  slot 65535  RVA 0x04F12164
    internal UnityEngine.Terrain[] get_users();
    // 0x06000027  slot 65535  RVA 0x04F13518
    private static void .cctor();
    // 0x06000028  slot 65535  RVA 0x04F12D00
    private void get_heightmapScale_Injected(UnityEngine.Vector3 ret);
    // 0x06000029  slot 65535  RVA 0x04F12DB0
    private void get_size_Injected(UnityEngine.Vector3 ret);
    // 0x1700000C
    public T heightmapTexture { get; set; }
    // 0x1700000D
    public T heightmapResolution { get; set; }
    // 0x1700000E
    public T internalHeightmapResolution { get; set; }
    // 0x1700000F
    public T heightmapScale { get; set; }
    // 0x17000010
    public T size { get; set; }
    // 0x17000011
    public ArrayType detailPrototypes { get; set; }
    // 0x17000012
    public FieldType alphamapLayers { get; set; }
    // 0x17000013
    public FieldType alphamapTextureCount { get; set; }
    // 0x17000014
    public FieldType terrainLayers { get; set; }
    // 0x17000015
    public FieldType users { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000005
  public sealed class DetailPrototype
  {
    // 0x0400001A
    UnityEngine.GameObject m_Prototype;
    // 0x0400001B
    UnityEngine.Texture2D m_PrototypeTexture;
    // 0x0400001C
    UnityEngine.Color m_HealthyColor;
    // 0x0400001D
    UnityEngine.Color m_DryColor;
    // 0x0400001E
    float m_MinWidth;
    // 0x0400001F
    float m_MaxWidth;
    // 0x04000020
    float m_MinHeight;
    // 0x04000021
    float m_MaxHeight;
    // 0x04000022
    float m_NoiseSpread;
    // 0x04000023
    float m_HoleEdgePadding;
    // 0x04000024
    int m_RenderMode;
    // 0x04000025
    int m_UsePrototypeMesh;
    // 0x0600002A  slot 65535  RVA 0x04F11854
    public float get_minWidth();
    // 0x0600002B  slot 65535  RVA 0x04F1185C
    public float get_maxWidth();
    // 0x0600002C  slot 65535  RVA 0x04F11864
    public float get_minHeight();
    // 0x0600002D  slot 65535  RVA 0x04F1186C
    public float get_maxHeight();
    // 0x0600002E  slot 65535  RVA 0x04F11874
    public void .ctor();
    // 0x0600002F  slot 0  RVA 0x04F1193C
    public virtual bool Equals(object obj);
    // 0x06000030  slot 2  RVA 0x04F11B64
    public virtual int GetHashCode();
    // 0x06000031  slot 65535  RVA 0x04F119AC
    private bool Equals(UnityEngine.DetailPrototype other);
    // 0x17000016
    public T minWidth { get; set; }
    // 0x17000017
    public T maxWidth { get; set; }
    // 0x17000018
    public T minHeight { get; set; }
    // 0x17000019
    public T maxHeight { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000006
  public sealed class TerrainLayer
  {
    // 0x06000032  slot 65535  RVA 0x04F1370C
    public void .ctor();
    // 0x06000033  slot 65535  RVA 0x04F13798
    private static void Internal_Create(UnityEngine.TerrainLayer layer);
    // 0x06000034  slot 65535  RVA 0x04F137D8
    public UnityEngine.Texture2D get_diffuseTexture();
    // 0x06000035  slot 65535  RVA 0x04F13818
    public UnityEngine.Texture2D get_normalMapTexture();
    // 0x06000036  slot 65535  RVA 0x04F13858
    public UnityEngine.Vector2 get_tileSize();
    // 0x06000037  slot 65535  RVA 0x04F138B0
    private void get_tileSize_Injected(UnityEngine.Vector2 ret);
    // 0x1700001A
    public T diffuseTexture { get; set; }
    // 0x1700001B
    public T normalMapTexture { get; set; }
    // 0x1700001C
    public T tileSize { get; set; }
  }
}

  // token 0x02000008
  public sealed class HeightmapChangedCallback : System.MulticastDelegate
  {
    // 0x0600003A  slot 65535  RVA 0x04F14544
    public void .ctor(object object, System.IntPtr method);
    // 0x0600003B  slot 13  RVA 0x04F121A4
    public virtual void Invoke(UnityEngine.Terrain terrain, UnityEngine.RectInt heightRegion, bool synched);
    // 0x0600003C  slot 14  RVA 0x04F145A4
    public virtual System.IAsyncResult BeginInvoke(UnityEngine.Terrain terrain, UnityEngine.RectInt heightRegion, bool synched, System.AsyncCallback callback, object object);
    // 0x0600003D  slot 15  RVA 0x04F1466C
    public virtual void EndInvoke(System.IAsyncResult result);
  }

  // token 0x02000009
  public sealed class TextureChangedCallback : System.MulticastDelegate
  {
    // 0x0600003E  slot 65535  RVA 0x04F14678
    public void .ctor(object object, System.IntPtr method);
    // 0x0600003F  slot 13  RVA 0x04F12698
    public virtual void Invoke(UnityEngine.Terrain terrain, string textureName, UnityEngine.RectInt texelRegion, bool synched);
    // 0x06000040  slot 14  RVA 0x04F146D8
    public virtual System.IAsyncResult BeginInvoke(UnityEngine.Terrain terrain, string textureName, UnityEngine.RectInt texelRegion, bool synched, System.AsyncCallback callback, object object);
    // 0x06000041  slot 15  RVA 0x04F147A4
    public virtual void EndInvoke(System.IAsyncResult result);
  }

namespace UnityEngine.Experimental.TerrainAPI
{
  // token 0x02000007
  public sealed interface TerrainCallbacks
  {
    // 0x04000026
    HeightmapChangedCallback heightmapChanged;
    // 0x04000027
    TextureChangedCallback textureChanged;
    // 0x06000038  slot 65535  RVA 0x04F12050
    internal static void InvokeHeightmapChangedCallback(UnityEngine.TerrainData terrainData, UnityEngine.RectInt heightRegion, bool synched);
    // 0x06000039  slot 65535  RVA 0x04F1257C
    internal static void InvokeTextureChangedCallback(UnityEngine.TerrainData terrainData, string textureName, UnityEngine.RectInt texelRegion, bool synched);
  }
}

  // token 0x0200000C
  public sealed class TerrainFilter : System.MulticastDelegate
  {
    // 0x0600004E  slot 65535  RVA 0x04F13DF0
    public void .ctor(object object, System.IntPtr method);
    // 0x0600004F  slot 13  RVA 0x04F14BC4
    public virtual bool Invoke(UnityEngine.Terrain terrain);
    // 0x06000050  slot 14  RVA 0x04F1581C
    public virtual System.IAsyncResult BeginInvoke(UnityEngine.Terrain terrain, System.AsyncCallback callback, object object);
    // 0x06000051  slot 15  RVA 0x04F15840
    public virtual bool EndInvoke(System.IAsyncResult result);
  }

  // token 0x0200000D
  public sealed struct TileCoord
  {
    // 0x0400002B
    int tileX;
    // 0x0400002C
    int tileZ;
    // 0x06000052  slot 65535  RVA 0x04F1489C
    public void .ctor(int tileX, int tileZ);
  }

  // token 0x0200000E
  public sealed enum ErrorCode
  {
    // 0x0400002D
    int value__;
    // 0x0400002E
    ErrorCode OK;
    // 0x0400002F
    ErrorCode Overlapping;
    // 0x04000030
    ErrorCode SizeMismatch;
    // 0x04000031
    ErrorCode EdgeAlignmentMismatch;
  }

  // token 0x0200000F
  private sealed class <>c__DisplayClass4_0
  {
    // 0x04000032
    int groupID;
    // 0x06000053  slot 65535  RVA 0x04F148A4
    public void .ctor();
    // 0x06000054  slot 65535  RVA 0x04F157B8
    internal bool <CreateFromPlacement>b__0(UnityEngine.Terrain x);
  }

  // token 0x0200000B
  public class TerrainMap
  {
    // 0x04000028
    UnityEngine.Vector3 m_patchSize;
    // 0x04000029
    ErrorCode m_errorCode;
    // 0x0400002A
    System.Collections.Generic.Dictionary<TileCoord, UnityEngine.Terrain> m_terrainTiles;
    // 0x06000046  slot 65535  RVA 0x04F144C0
    public UnityEngine.Terrain GetTerrain(int tileX, int tileZ);
    // 0x06000047  slot 65535  RVA 0x04F13E50
    public static TerrainMap CreateFromPlacement(UnityEngine.Terrain originTerrain, TerrainFilter filter, bool fullValidation);
    // 0x06000048  slot 65535  RVA 0x04F148AC
    public static TerrainMap CreateFromPlacement(UnityEngine.Vector2 gridOrigin, UnityEngine.Vector2 gridSize, TerrainFilter filter, bool fullValidation);
    // 0x06000049  slot 65535  RVA 0x04F14B44
    public void .ctor();
    // 0x0600004A  slot 65535  RVA 0x04F151A8
    private void AddTerrainInternal(int x, int z, UnityEngine.Terrain terrain);
    // 0x0600004B  slot 65535  RVA 0x04F14F48
    private bool TryToAddTerrain(int tileX, int tileZ, UnityEngine.Terrain terrain);
    // 0x0600004C  slot 65535  RVA 0x04F152B0
    private void ValidateTerrain(int tileX, int tileZ);
    // 0x0600004D  slot 65535  RVA 0x04F15078
    private ErrorCode Validate();
  }

  // token 0x02000010
  public class TerrainGroups : System.Collections.Generic.Dictionary<int, TerrainMap>
  {
    // 0x06000055  slot 65535  RVA 0x04F13D9C
    public void .ctor();
  }

  // token 0x02000011
  private sealed class <>c__DisplayClass4_0
  {
    // 0x04000033
    bool onlyAutoConnectedTerrains;
    // 0x06000056  slot 65535  RVA 0x04F13D94
    public void .ctor();
  }

  // token 0x02000012
  private sealed class <>c__DisplayClass4_1
  {
    // 0x04000034
    UnityEngine.Terrain t;
    // 0x04000035
    <>c__DisplayClass4_0 CS$<>8__locals1;
    // 0x06000057  slot 65535  RVA 0x04F13DE8
    public void .ctor();
    // 0x06000058  slot 65535  RVA 0x04F147B0
    internal bool <CollectTerrains>b__0(UnityEngine.Terrain x);
  }

namespace UnityEngine.Experimental.TerrainAPI
{
  // token 0x0200000A
  public sealed interface TerrainUtility
  {
    // 0x06000042  slot 65535  RVA 0x04F13900
    internal static bool HasValidTerrains();
    // 0x06000043  slot 65535  RVA 0x04F13974
    internal static void ClearConnectivity();
    // 0x06000044  slot 65535  RVA 0x04F13A80
    internal static TerrainGroups CollectTerrains(bool onlyAutoConnectedTerrains);
    // 0x06000045  slot 65535  RVA 0x04F1410C
    public static void AutoConnect();
  }
}