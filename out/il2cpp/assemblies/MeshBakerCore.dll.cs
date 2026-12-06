// MeshBakerCore.dll (227 types)


  // token 0x02000001
  internal class <Module>
  {
  }

  // token 0x02000002
  public class AssemblyInfo
  {
    // 0x06000001  slot 65535  RVA 0x03F41248
    public void .ctor();
  }

  // token 0x02000003
  public class MB_AtlasesAndRects
  {
    // 0x04000001
    UnityEngine.Texture2D[] atlases;
    // 0x04000002
    System.Collections.Generic.List<MB_MaterialAndUVRect> mat2rect_map;
    // 0x04000003
    string[] texPropertyNames;
    // 0x06000002  slot 65535  RVA 0x03CE4504
    public void .ctor();
  }

  // token 0x02000004
  public class MB_TextureArrayResultMaterial
  {
    // 0x04000004
    MB_AtlasesAndRects[] slices;
    // 0x06000003  slot 65535  RVA 0x03CE66EC
    public void .ctor();
  }

  // token 0x02000005
  public class MB_MultiMaterial
  {
    // 0x04000005
    UnityEngine.Material combinedMaterial;
    // 0x04000006
    bool considerMeshUVs;
    // 0x04000007
    System.Collections.Generic.List<UnityEngine.Material> sourceMaterials;
    // 0x06000004  slot 65535  RVA 0x03CE4918
    public void .ctor();
  }

  // token 0x02000006
  public class MB_TexArraySliceRendererMatPair
  {
    // 0x04000008
    UnityEngine.Material sourceMaterial;
    // 0x04000009
    UnityEngine.GameObject renderer;
    // 0x06000005  slot 65535  RVA 0x03CE5640
    public void .ctor();
  }

  // token 0x02000007
  public class MB_TexArraySlice
  {
    // 0x0400000A
    bool considerMeshUVs;
    // 0x0400000B
    System.Collections.Generic.List<MB_TexArraySliceRendererMatPair> sourceMaterials;
    // 0x06000006  slot 65535  RVA 0x03CE5030
    public bool ContainsMaterial(UnityEngine.Material mat);
    // 0x06000007  slot 65535  RVA 0x03CE5124
    public System.Collections.Generic.HashSet<UnityEngine.Material> GetDistinctMaterials();
    // 0x06000008  slot 65535  RVA 0x03CE522C
    public bool ContainsMaterialAndMesh(UnityEngine.Material mat, UnityEngine.Mesh mesh);
    // 0x06000009  slot 65535  RVA 0x03CE53C4
    public System.Collections.Generic.List<UnityEngine.Material> GetAllUsedMaterials(System.Collections.Generic.List<UnityEngine.Material> usedMats);
    // 0x0600000A  slot 65535  RVA 0x03CE54B4
    public System.Collections.Generic.List<UnityEngine.GameObject> GetAllUsedRenderers(System.Collections.Generic.List<UnityEngine.GameObject> allObjsFromTextureBaker);
    // 0x0600000B  slot 65535  RVA 0x03CE55C8
    public void .ctor();
  }

  // token 0x02000008
  public class MB_TextureArrayReference
  {
    // 0x0400000C
    string texFromatSetName;
    // 0x0400000D
    UnityEngine.Texture2DArray texArray;
    // 0x0600000C  slot 65535  RVA 0x03CE66B4
    public void .ctor(string formatSetName, UnityEngine.Texture2DArray ta);
  }

  // token 0x02000009
  public class MB_TexArrayForProperty
  {
    // 0x0400000E
    string texPropertyName;
    // 0x0400000F
    MB_TextureArrayReference[] formats;
    // 0x0600000D  slot 65535  RVA 0x03CE4FBC
    public void .ctor(string name, MB_TextureArrayReference[] texRefs);
  }

  // token 0x0200000A
  public class MB_MultiMaterialTexArray
  {
    // 0x04000010
    UnityEngine.Material combinedMaterial;
    // 0x04000011
    System.Collections.Generic.List<MB_TexArraySlice> slices;
    // 0x04000012
    System.Collections.Generic.List<MB_TexArrayForProperty> textureProperties;
    // 0x0600000E  slot 65535  RVA 0x03CE4990
    public void .ctor();
  }

  // token 0x0200000B
  public class MB_TextureArrayFormat
  {
    // 0x04000013
    string propertyName;
    // 0x04000014
    UnityEngine.TextureFormat format;
    // 0x04000015
    DigitalOpus.MB.Core.MB_TextureCompressionQuality compressionQuality;
    // 0x0600000F  slot 65535  RVA 0x03CE610C
    public void .ctor();
  }

  // token 0x0200000C
  public class MB_TextureArrayFormatSet
  {
    // 0x04000016
    string name;
    // 0x04000017
    UnityEngine.TextureFormat defaultFormat;
    // 0x04000018
    DigitalOpus.MB.Core.MB_TextureCompressionQuality defaultCompressionQuality;
    // 0x04000019
    MB_TextureArrayFormat[] formatOverrides;
    // 0x06000010  slot 65535  RVA 0x03CE611C
    public bool ValidateTextureImporterFormatsExistsForTextureFormats(DigitalOpus.MB.Core.MB2_EditorMethodsInterface editorMethods, int idx);
    // 0x06000011  slot 65535  RVA 0x03CE65C8
    public UnityEngine.TextureFormat GetFormatForProperty(string propName, DigitalOpus.MB.Core.MB_TextureCompressionQuality compressionQuality);
    // 0x06000012  slot 65535  RVA 0x03CE66A4
    public void .ctor();
  }

  // token 0x0200000D
  public class MB_MaterialAndUVRect
  {
    // 0x0400001A
    UnityEngine.Material material;
    // 0x0400001B
    UnityEngine.Rect atlasRect;
    // 0x0400001C
    string srcObjName;
    // 0x0400001D
    int textureArraySliceIdx;
    // 0x0400001E
    bool allPropsUseSameTiling;
    // 0x0400001F
    UnityEngine.Rect allPropsUseSameTiling_sourceMaterialTiling;
    // 0x04000020
    UnityEngine.Rect allPropsUseSameTiling_samplingEncapsulatinRect;
    // 0x04000021
    UnityEngine.Rect propsUseDifferntTiling_srcUVsamplingRect;
    // 0x04000022
    System.Collections.Generic.List<UnityEngine.GameObject> objectsThatUse;
    // 0x04000023
    DigitalOpus.MB.Core.MB_TextureTilingTreatment tilingTreatment;
    // 0x06000013  slot 65535  RVA 0x03CDE394
    public void .ctor(UnityEngine.Material mat, UnityEngine.Rect destRect, bool allPropsUseSameTiling, UnityEngine.Rect sourceMaterialTiling, UnityEngine.Rect samplingEncapsulatingRect, UnityEngine.Rect srcUVsamplingRect, DigitalOpus.MB.Core.MB_TextureTilingTreatment treatment, string objName);
    // 0x06000014  slot 2  RVA 0x03CE46C4
    public virtual int GetHashCode();
    // 0x06000015  slot 0  RVA 0x03CE4724
    public virtual bool Equals(object obj);
    // 0x06000016  slot 65535  RVA 0x03CE486C
    public UnityEngine.Rect GetEncapsulatingRect();
    // 0x06000017  slot 65535  RVA 0x03CE48AC
    public UnityEngine.Rect GetMaterialTilingRect();
  }

  // token 0x0200000F
  public class CoroutineResult
  {
    // 0x0400002A
    bool isComplete;
    // 0x06000026  slot 65535  RVA 0x0458D030
    public void .ctor();
  }

  // token 0x02000010
  public sealed enum ResultType
  {
    // 0x0400002B
    int value__;
    // 0x0400002C
    ResultType atlas;
    // 0x0400002D
    ResultType textureArray;
  }

  // token 0x02000011
  private sealed class <FindRuntimeMaterialsFromAddresses>d__14
  {
    // 0x0400002E
    int <>1__state;
    // 0x0400002F
    object <>2__current;
    // 0x04000030
    MB2_TextureBakeResults <>4__this;
    // 0x04000031
    CoroutineResult isComplete;
    // 0x06000027  slot 65535  RVA 0x0458CF38
    public void .ctor(int <>1__state);
    // 0x06000028  slot 5  RVA 0x0458CF64
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000029  slot 6  RVA 0x0458CF68
    private virtual sealed bool MoveNext();
    // 0x0600002A  slot 4  RVA 0x0458CFE0
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x0600002B  slot 8  RVA 0x0458CFE8
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x0600002C  slot 7  RVA 0x0458D028
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x17000002
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x17000003
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x0200000E
  public class MB2_TextureBakeResults : UnityEngine.ScriptableObject
  {
    // 0x04000024
    int version;
    // 0x04000025
    ResultType resultType;
    // 0x04000026
    MB_MaterialAndUVRect[] materialsAndUVRects;
    // 0x04000027
    MB_MultiMaterial[] resultMaterials;
    // 0x04000028
    MB_MultiMaterialTexArray[] resultMaterialsTexArray;
    // 0x04000029
    bool doMultiMaterial;
    // 0x06000018  slot 65535  RVA 0x03F42988
    public static int get_VERSION();
    // 0x06000019  slot 65535  RVA 0x03F42990
    public void .ctor();
    // 0x0600001A  slot 65535  RVA 0x03F429BC
    private void OnEnable();
    // 0x0600001B  slot 65535  RVA 0x03F42A30
    public int NumResultMaterials();
    // 0x0600001C  slot 65535  RVA 0x03F42A60
    public UnityEngine.Material GetCombinedMaterialForSubmesh(int idx);
    // 0x0600001D  slot 65535  RVA 0x03F42ABC
    public System.Collections.IEnumerator FindRuntimeMaterialsFromAddresses(CoroutineResult isComplete);
    // 0x0600001E  slot 65535  RVA 0x03F42B34
    public bool GetConsiderMeshUVs(int idxInSrcMats, UnityEngine.Material srcMaterial);
    // 0x0600001F  slot 65535  RVA 0x03F42CCC
    public System.Collections.Generic.List<UnityEngine.Material> GetSourceMaterialsUsedByResultMaterial(int resultMatIdx);
    // 0x06000020  slot 65535  RVA 0x03F42F14
    public static MB2_TextureBakeResults CreateForMaterialsOnRenderer(UnityEngine.GameObject[] gos, System.Collections.Generic.List<UnityEngine.Material> matsOnTargetRenderer);
    // 0x06000021  slot 65535  RVA 0x03F43738
    public bool DoAnyResultMatsUseConsiderMeshUVs();
    // 0x06000022  slot 65535  RVA 0x03F4387C
    public bool ContainsMaterial(UnityEngine.Material m);
    // 0x06000023  slot 65535  RVA 0x03F43958
    public string GetDescription();
    // 0x06000024  slot 65535  RVA 0x03F43D70
    public void UpgradeToCurrentVersion(MB2_TextureBakeResults tbr);
    // 0x06000025  slot 65535  RVA 0x03F43DE0
    public static bool IsMeshAndMaterialRectEnclosedByAtlasRect(DigitalOpus.MB.Core.MB_TextureTilingTreatment tilingTreatment, UnityEngine.Rect uvR, UnityEngine.Rect sourceMaterialTiling, UnityEngine.Rect samplingEncapsulatinRect, DigitalOpus.MB.Core.MB2_LogLevel logLevel);
    // 0x17000001
    public T VERSION { get; set; }
  }

  // token 0x02000012
  public class MB2_UpdateSkinnedMeshBoundsFromBones : UnityEngine.MonoBehaviour
  {
    // 0x04000032
    UnityEngine.SkinnedMeshRenderer smr;
    // 0x04000033
    UnityEngine.Transform[] bones;
    // 0x0600002D  slot 65535  RVA 0x03F4B6F0
    private void Start();
    // 0x0600002E  slot 65535  RVA 0x03F4B834
    private void Update();
    // 0x0600002F  slot 65535  RVA 0x03F4B8BC
    public void .ctor();
  }

  // token 0x02000013
  public class MB2_UpdateSkinnedMeshBoundsFromBounds : UnityEngine.MonoBehaviour
  {
    // 0x04000034
    System.Collections.Generic.List<UnityEngine.GameObject> objects;
    // 0x04000035
    UnityEngine.SkinnedMeshRenderer smr;
    // 0x06000030  slot 65535  RVA 0x03F4B8C4
    private void Start();
    // 0x06000031  slot 65535  RVA 0x03F4BBDC
    private void Update();
    // 0x06000032  slot 65535  RVA 0x03F4BC6C
    public void .ctor();
  }

  // token 0x02000015
  public class MB3_PrefabBakerRow
  {
    // 0x04000039
    UnityEngine.GameObject sourcePrefab;
    // 0x0400003A
    UnityEngine.GameObject resultPrefab;
    // 0x06000035  slot 65535  RVA 0x0458F208
    public void .ctor();
  }

  // token 0x02000014
  public class MB3_BatchPrefabBaker : UnityEngine.MonoBehaviour
  {
    // 0x04000036
    DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL;
    // 0x04000037
    MB3_PrefabBakerRow[] prefabRows;
    // 0x04000038
    string outputPrefabFolder;
    // 0x06000033  slot 65535  RVA 0x03F4DE74
    public void CreateSourceAndResultPrefabInstances();
    // 0x06000034  slot 65535  RVA 0x03F4DEE8
    public void .ctor();
  }

  // token 0x02000016
  public class MB3_BoneWeightCopier : UnityEngine.MonoBehaviour
  {
    // 0x0400003B
    UnityEngine.GameObject inputGameObject;
    // 0x0400003C
    UnityEngine.GameObject outputPrefab;
    // 0x0400003D
    float radius;
    // 0x0400003E
    UnityEngine.SkinnedMeshRenderer seamMesh;
    // 0x0400003F
    string outputFolder;
    // 0x06000036  slot 65535  RVA 0x03F4DF68
    public void .ctor();
  }

  // token 0x02000017
  public class MB3_DisableHiddenAnimations : UnityEngine.MonoBehaviour
  {
    // 0x04000040
    System.Collections.Generic.List<UnityEngine.Animation> animationsToCull;
    // 0x06000037  slot 65535  RVA 0x03F4F584
    private void Start();
    // 0x06000038  slot 65535  RVA 0x03F4F6B0
    private void OnBecameVisible();
    // 0x06000039  slot 65535  RVA 0x03F4F7C4
    private void OnBecameInvisible();
    // 0x0600003A  slot 65535  RVA 0x03F4F8D8
    public void .ctor();
  }

  // token 0x02000018
  public class MB3_MeshBaker : MB3_MeshBakerCommon
  {
    // 0x04000041
    DigitalOpus.MB.Core.MB3_MeshCombinerSingle _meshCombiner;
    // 0x0600003B  slot 8  RVA 0x03F50734
    public virtual DigitalOpus.MB.Core.MB3_MeshCombiner get_meshCombiner();
    // 0x0600003C  slot 65535  RVA 0x03F5073C
    public void BuildSceneMeshObject();
    // 0x0600003D  slot 28  RVA 0x03F50760
    public virtual bool ShowHide(UnityEngine.GameObject[] gos, UnityEngine.GameObject[] deleteGOs);
    // 0x0600003E  slot 29  RVA 0x03F5077C
    public virtual void ApplyShowHide();
    // 0x0600003F  slot 15  RVA 0x03F507A0
    public virtual bool AddDeleteGameObjects(UnityEngine.GameObject[] gos, UnityEngine.GameObject[] deleteGOs, bool disableRendererInSource);
    // 0x06000040  slot 16  RVA 0x03F508B4
    public virtual bool AddDeleteGameObjectsByID(UnityEngine.GameObject[] gos, int[] deleteGOinstanceIDs, bool disableRendererInSource);
    // 0x06000041  slot 65535  RVA 0x03F50964
    public void OnDestroy();
    // 0x06000042  slot 65535  RVA 0x03F509B8
    public void .ctor();
    // 0x17000004
    public T meshCombiner { get; set; }
  }

  // token 0x0200001A
  private sealed class <>c
  {
    // 0x0400004A
    <>c <>9;
    // 0x0400004B
    System.Predicate<UnityEngine.GameObject> <>9__20_0;
    // 0x06000062  slot 65535  RVA 0x0458F370
    private static void .cctor();
    // 0x06000063  slot 65535  RVA 0x0458F3D0
    public void .ctor();
    // 0x06000064  slot 65535  RVA 0x0458F3D8
    internal bool <PurgeNullsFromObjectsToCombine>b__20_0(UnityEngine.GameObject obj);
  }

  // token 0x02000019
  public interface MB3_MeshBakerCommon : MB3_MeshBakerRoot
  {
    // 0x04000042
    int version;
    // 0x04000043
    System.Collections.Generic.List<UnityEngine.GameObject> objsToMesh;
    // 0x04000044
    bool useObjsToMeshFromTexBaker;
    // 0x04000045
    bool _clearBuffersAfterBake;
    // 0x04000046
    string bakeAssetsInPlaceFolderPath;
    // 0x04000047
    UnityEngine.GameObject resultPrefab;
    // 0x04000048
    bool resultPrefabLeaveInstanceInSceneAfterBake;
    // 0x04000049
    UnityEngine.Transform parentSceneObject;
    // 0x06000043  slot 65535  RVA 0x03F50A34
    public static int get_VERSION();
    // 0x06000044  slot 8  no body
    public virtual DigitalOpus.MB.Core.MB3_MeshCombiner get_meshCombiner();
    // 0x06000045  slot 65535  RVA 0x03F50A3C
    public bool get_clearBuffersAfterBake();
    // 0x06000046  slot 65535  RVA 0x03F50B00
    public void set_clearBuffersAfterBake(bool value);
    // 0x06000047  slot 65535  RVA 0x03F50850
    public void UpgradeToCurrentVersionIfNecessary();
    // 0x06000048  slot 4  RVA 0x03F50BDC
    public virtual MB2_TextureBakeResults get_textureBakeResults();
    // 0x06000049  slot 5  RVA 0x03F50C0C
    public virtual void set_textureBakeResults(MB2_TextureBakeResults value);
    // 0x0600004A  slot 6  RVA 0x03F50C50
    public virtual System.Collections.Generic.List<UnityEngine.GameObject> GetObjectsToCombine();
    // 0x0600004B  slot 7  RVA 0x03F50EB4
    public virtual void PurgeNullsFromObjectsToCombine();
    // 0x0600004C  slot 65535  RVA 0x03F51274
    public void EnableDisableSourceObjectRenderers(bool show);
    // 0x0600004D  slot 9  RVA 0x03F51578
    public virtual void ClearMesh();
    // 0x0600004E  slot 10  RVA 0x03F515BC
    public virtual void ClearMesh(DigitalOpus.MB.Core.MB2_EditorMethodsInterface editorMethods);
    // 0x0600004F  slot 11  RVA 0x03F51608
    public virtual void DestroyMesh();
    // 0x06000050  slot 12  RVA 0x03F5164C
    public virtual void DestroyMeshEditor(DigitalOpus.MB.Core.MB2_EditorMethodsInterface editorMethods);
    // 0x06000051  slot 13  RVA 0x03F51690
    public virtual int GetNumObjectsInCombined();
    // 0x06000052  slot 14  RVA 0x03F516C0
    public virtual int GetNumVerticesFor(UnityEngine.GameObject go);
    // 0x06000053  slot 65535  RVA 0x03F51704
    public MB3_TextureBaker GetTextureBaker();
    // 0x06000054  slot 15  no body
    public virtual bool AddDeleteGameObjects(UnityEngine.GameObject[] gos, UnityEngine.GameObject[] deleteGOs, bool disableRendererInSource);
    // 0x06000055  slot 16  no body
    public virtual bool AddDeleteGameObjectsByID(UnityEngine.GameObject[] gos, int[] deleteGOinstanceIDs, bool disableRendererInSource);
    // 0x06000056  slot 17  RVA 0x03F51880
    public virtual bool Apply(GenerateUV2Delegate uv2GenerationMethod);
    // 0x06000057  slot 18  RVA 0x03F51A20
    public virtual bool Apply(bool triangles, bool vertices, bool normals, bool tangents, bool uvs, bool uv2, bool uv3, bool uv4, bool colors, bool bones, bool blendShapesFlag, GenerateUV2Delegate uv2GenerationMethod);
    // 0x06000058  slot 19  RVA 0x03F51C48
    public virtual bool CombinedMeshContains(UnityEngine.GameObject go);
    // 0x06000059  slot 20  RVA 0x03F51C8C
    public virtual bool UpdateGameObjects(UnityEngine.GameObject[] gos);
    // 0x0600005A  slot 21  RVA 0x03F51D8C
    public virtual bool UpdateGameObjects(UnityEngine.GameObject[] gos, bool updateBounds);
    // 0x0600005B  slot 22  RVA 0x03F51E8C
    public virtual bool UpdateGameObjects(UnityEngine.GameObject[] gos, bool recalcBounds, bool updateVertices, bool updateNormals, bool updateTangents, bool updateUV, bool updateUV1, bool updateUV2, bool updateColors, bool updateSkinningInfo);
    // 0x0600005C  slot 23  RVA 0x03F51FB4
    public virtual bool UpdateGameObjects(UnityEngine.GameObject[] gos, bool recalcBounds, bool updateVertices, bool updateNormals, bool updateTangents, bool updateUV, bool updateUV2, bool updateUV3, bool updateUV4, bool updateUV5, bool updateUV6, bool updateUV7, bool updateUV8, bool updateColors, bool updateSkinningInfo);
    // 0x0600005D  slot 24  RVA 0x03F52128
    public virtual void UpdateSkinnedMeshApproximateBounds();
    // 0x0600005E  slot 25  RVA 0x03F52188
    public virtual void UpdateSkinnedMeshApproximateBoundsFromBones();
    // 0x0600005F  slot 26  RVA 0x03F521E8
    public virtual void UpdateSkinnedMeshApproximateBoundsFromBounds();
    // 0x06000060  slot 27  RVA 0x03F52248
    protected virtual bool _ValidateForUpdateSkinnedMeshBounds();
    // 0x06000061  slot 65535  RVA 0x03F50A24
    protected void .ctor();
    // 0x17000005
    public T VERSION { get; set; }
    // 0x17000006
    public T meshCombiner { get; set; }
    // 0x17000007
    public T clearBuffersAfterBake { get; set; }
    // 0x17000008
    public T textureBakeResults { get; set; }
  }

  // token 0x0200001C
  public sealed enum ClusterType
  {
    // 0x04000057
    int value__;
    // 0x04000058
    ClusterType none;
    // 0x04000059
    ClusterType grid;
    // 0x0400005A
    ClusterType pie;
    // 0x0400005B
    ClusterType agglomerative;
  }

  // token 0x0200001B
  public class MB3_MeshBakerGrouper : UnityEngine.MonoBehaviour
  {
    // 0x0400004C
    UnityEngine.Color WHITE_TRANSP;
    // 0x0400004D
    DigitalOpus.MB.Core.MB3_MeshBakerGrouperCore grouper;
    // 0x0400004E
    ClusterType clusterType;
    // 0x0400004F
    UnityEngine.Transform parentSceneObject;
    // 0x04000050
    DigitalOpus.MB.Core.GrouperData data;
    // 0x04000051
    UnityEngine.Bounds sourceObjectBounds;
    // 0x04000052
    string prefabOptions_outputFolder;
    // 0x04000053
    bool prefabOptions_autoGeneratePrefabs;
    // 0x04000054
    bool prefabOptions_mergeOutputIntoSinglePrefab;
    // 0x04000055
    DigitalOpus.MB.Core.MB3_MeshCombinerSettings meshBakerSettingsAsset;
    // 0x04000056
    DigitalOpus.MB.Core.MB3_MeshCombinerSettingsData meshBakerSettings;
    // 0x06000065  slot 4  RVA 0x03F5245C
    public virtual sealed DigitalOpus.MB.Core.MB_IMeshBakerSettings GetMeshBakerSettings();
    // 0x06000066  slot 5  RVA 0x03F5251C
    public virtual sealed void GetMeshBakerSettingsAsSerializedProperty(string propertyName, UnityEngine.Object targetObj);
    // 0x06000067  slot 65535  RVA 0x03F525DC
    private void OnDrawGizmosSelected();
    // 0x06000068  slot 65535  RVA 0x03F5268C
    public DigitalOpus.MB.Core.MB3_MeshBakerGrouperCore CreateGrouper(ClusterType t, DigitalOpus.MB.Core.GrouperData data);
    // 0x06000069  slot 65535  RVA 0x03F52934
    public void DeleteAllChildMeshBakers();
    // 0x0600006A  slot 65535  RVA 0x03F52A58
    public System.Collections.Generic.List<MB3_MeshBakerCommon> GenerateMeshBakers();
    // 0x0600006B  slot 65535  RVA 0x03F53ED0
    public void .ctor();
    // 0x0600006C  slot 65535  RVA 0x03F53FC0
    private static void .cctor();
  }

  // token 0x0200001F
  public class Item
  {
    // 0x0400005E
    UnityEngine.GameObject go;
    // 0x0400005F
    UnityEngine.Vector3 point;
    // 0x06000075  slot 65535  RVA 0x0480BEB4
    public void .ctor();
  }

  // token 0x02000020
  public class ItemComparer
  {
    // 0x06000076  slot 4  RVA 0x0480BEBC
    public virtual sealed int Compare(Item a, Item b);
    // 0x06000077  slot 65535  RVA 0x0480BF08
    public void .ctor();
  }

  // token 0x0200001E
  public class ZSortObjects
  {
    // 0x0400005D
    UnityEngine.Vector3 sortAxis;
    // 0x06000073  slot 65535  RVA 0x0458F580
    public void SortByDistanceAlongAxis(System.Collections.Generic.List<UnityEngine.GameObject> gos);
    // 0x06000074  slot 65535  RVA 0x0458F9A4
    public void .ctor();
  }

  // token 0x0200001D
  public interface MB3_MeshBakerRoot : UnityEngine.MonoBehaviour
  {
    // 0x0400005C
    UnityEngine.Vector3 sortAxis;
    // 0x0600006D  slot 4  no body
    public virtual MB2_TextureBakeResults get_textureBakeResults();
    // 0x0600006E  slot 5  no body
    public virtual void set_textureBakeResults(MB2_TextureBakeResults value);
    // 0x0600006F  slot 6  RVA 0x0373903C
    public virtual System.Collections.Generic.List<UnityEngine.GameObject> GetObjectsToCombine();
    // 0x06000070  slot 7  RVA 0x03739044
    public virtual void PurgeNullsFromObjectsToCombine();
    // 0x06000071  slot 65535  RVA 0x03739048
    public static bool DoCombinedValidate(MB3_MeshBakerRoot mom, DigitalOpus.MB.Core.MB_ObjsToCombineTypes objToCombineType, DigitalOpus.MB.Core.MB2_EditorMethodsInterface editorMethods, DigitalOpus.MB.Core.MB2_ValidationLevel validationLevel);
    // 0x06000072  slot 65535  RVA 0x03739EF4
    protected void .ctor();
    // 0x17000009
    public T textureBakeResults { get; set; }
  }

  // token 0x02000021
  public class MB3_MultiMeshBaker : MB3_MeshBakerCommon
  {
    // 0x04000060
    DigitalOpus.MB.Core.MB3_MultiMeshCombiner _meshCombiner;
    // 0x06000078  slot 8  RVA 0x03745FF8
    public virtual DigitalOpus.MB.Core.MB3_MeshCombiner get_meshCombiner();
    // 0x06000079  slot 15  RVA 0x03746000
    public virtual bool AddDeleteGameObjects(UnityEngine.GameObject[] gos, UnityEngine.GameObject[] deleteGOs, bool disableRendererInSource);
    // 0x0600007A  slot 16  RVA 0x037461B4
    public virtual bool AddDeleteGameObjectsByID(UnityEngine.GameObject[] gos, int[] deleteGOs, bool disableRendererInSource);
    // 0x0600007B  slot 65535  RVA 0x03746368
    public void OnDestroy();
    // 0x0600007C  slot 65535  RVA 0x03746388
    public void .ctor();
    // 0x1700000A
    public T meshCombiner { get; set; }
  }

  // token 0x02000023
  public sealed class OnCombinedTexturesCoroutineSuccess : System.MulticastDelegate
  {
    // 0x060000BB  slot 65535  RVA 0x0421B48C
    public void .ctor(object object, System.IntPtr method);
    // 0x060000BC  slot 13  RVA 0x04219610
    public virtual void Invoke();
    // 0x060000BD  slot 14  RVA 0x0421B4EC
    public virtual System.IAsyncResult BeginInvoke(System.AsyncCallback callback, object object);
    // 0x060000BE  slot 15  RVA 0x0421B518
    public virtual void EndInvoke(System.IAsyncResult result);
  }

  // token 0x02000024
  public sealed class OnCombinedTexturesCoroutineFail : System.MulticastDelegate
  {
    // 0x060000BF  slot 65535  RVA 0x0421B3F4
    public void .ctor(object object, System.IntPtr method);
    // 0x060000C0  slot 13  RVA 0x0421981C
    public virtual void Invoke();
    // 0x060000C1  slot 14  RVA 0x0421B454
    public virtual System.IAsyncResult BeginInvoke(System.AsyncCallback callback, object object);
    // 0x060000C2  slot 15  RVA 0x0421B480
    public virtual void EndInvoke(System.IAsyncResult result);
  }

  // token 0x02000025
  private sealed class <>c
  {
    // 0x04000081
    <>c <>9;
    // 0x04000082
    System.Predicate<UnityEngine.GameObject> <>9__101_0;
    // 0x060000C3  slot 65535  RVA 0x04219458
    private static void .cctor();
    // 0x060000C4  slot 65535  RVA 0x042194B8
    public void .ctor();
    // 0x060000C5  slot 65535  RVA 0x042194C0
    internal bool <PurgeNullsFromObjectsToCombine>b__101_0(UnityEngine.GameObject obj);
  }

  // token 0x02000026
  private sealed class <CreateAtlasesCoroutine>d__108
  {
    // 0x04000083
    int <>1__state;
    // 0x04000084
    object <>2__current;
    // 0x04000085
    MB3_TextureBaker <>4__this;
    // 0x04000086
    DigitalOpus.MB.Core.ProgressUpdateDelegate progressInfo;
    // 0x04000087
    CreateAtlasesCoroutineResult coroutineResult;
    // 0x04000088
    bool saveAtlasesAsAssets;
    // 0x04000089
    DigitalOpus.MB.Core.MB2_EditorMethodsInterface editorMethods;
    // 0x0400008A
    float maxTimePerFrame;
    // 0x060000C6  slot 65535  RVA 0x04219528
    public void .ctor(int <>1__state);
    // 0x060000C7  slot 5  RVA 0x04219554
    private virtual sealed void System.IDisposable.Dispose();
    // 0x060000C8  slot 6  RVA 0x04219558
    private virtual sealed bool MoveNext();
    // 0x060000C9  slot 4  RVA 0x04219A28
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x060000CA  slot 8  RVA 0x04219A30
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060000CB  slot 7  RVA 0x04219A70
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x17000023
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x17000024
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x02000027
  private sealed class <_CreateAtlasesCoroutineAtlases>d__109
  {
    // 0x0400008B
    int <>1__state;
    // 0x0400008C
    object <>2__current;
    // 0x0400008D
    MB3_TextureBaker <>4__this;
    // 0x0400008E
    DigitalOpus.MB.Core.MB3_TextureCombiner combiner;
    // 0x0400008F
    DigitalOpus.MB.Core.ProgressUpdateDelegate progressInfo;
    // 0x04000090
    DigitalOpus.MB.Core.MB2_EditorMethodsInterface editorMethods;
    // 0x04000091
    float maxTimePerFrame;
    // 0x04000092
    CreateAtlasesCoroutineResult coroutineResult;
    // 0x04000093
    int <i>5__2;
    // 0x04000094
    CombineTexturesIntoAtlasesCoroutineResult <coroutineResult2>5__3;
    // 0x060000CC  slot 65535  RVA 0x0421A2A8
    public void .ctor(int <>1__state);
    // 0x060000CD  slot 5  RVA 0x0421A2D4
    private virtual sealed void System.IDisposable.Dispose();
    // 0x060000CE  slot 6  RVA 0x0421A2D8
    private virtual sealed bool MoveNext();
    // 0x060000CF  slot 4  RVA 0x0421A8FC
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x060000D0  slot 8  RVA 0x0421A904
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060000D1  slot 7  RVA 0x0421A944
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x17000025
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x17000026
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x02000028
  private sealed class <_CreateAtlasesCoroutineTextureArray>d__110
  {
    // 0x04000095
    int <>1__state;
    // 0x04000096
    object <>2__current;
    // 0x04000097
    MB3_TextureBaker <>4__this;
    // 0x04000098
    CreateAtlasesCoroutineResult coroutineResult;
    // 0x04000099
    DigitalOpus.MB.Core.MB2_EditorMethodsInterface editorMethods;
    // 0x0400009A
    DigitalOpus.MB.Core.MB3_TextureCombiner combiner;
    // 0x0400009B
    DigitalOpus.MB.Core.ProgressUpdateDelegate progressInfo;
    // 0x0400009C
    bool saveAtlasesAsAssets;
    // 0x0400009D
    float maxTimePerFrame;
    // 0x0400009E
    MB_TextureArrayResultMaterial[] <bakedMatsAndSlices>5__2;
    // 0x0400009F
    int <resMatIdx>5__3;
    // 0x060000D2  slot 65535  RVA 0x0421A94C
    public void .ctor(int <>1__state);
    // 0x060000D3  slot 5  RVA 0x0421A978
    private virtual sealed void System.IDisposable.Dispose();
    // 0x060000D4  slot 6  RVA 0x0421A97C
    private virtual sealed bool MoveNext();
    // 0x060000D5  slot 4  RVA 0x0421B3A4
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x060000D6  slot 8  RVA 0x0421B3AC
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060000D7  slot 7  RVA 0x0421B3EC
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x17000027
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x17000028
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x02000029
  private sealed class <_CreateAtlasesCoroutine>d__111
  {
    // 0x040000A0
    int <>1__state;
    // 0x040000A1
    object <>2__current;
    // 0x040000A2
    CreateAtlasesCoroutineResult coroutineResult;
    // 0x040000A3
    MB3_TextureBaker <>4__this;
    // 0x040000A4
    float maxTimePerFrame;
    // 0x040000A5
    bool saveAtlasesAsAssets;
    // 0x040000A6
    DigitalOpus.MB.Core.ProgressUpdateDelegate progressInfo;
    // 0x040000A7
    DigitalOpus.MB.Core.MB2_EditorMethodsInterface editorMethods;
    // 0x060000D8  slot 65535  RVA 0x04219A78
    public void .ctor(int <>1__state);
    // 0x060000D9  slot 5  RVA 0x04219AA4
    private virtual sealed void System.IDisposable.Dispose();
    // 0x060000DA  slot 6  RVA 0x04219AA8
    private virtual sealed bool MoveNext();
    // 0x060000DB  slot 4  RVA 0x0421A258
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x060000DC  slot 8  RVA 0x0421A260
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060000DD  slot 7  RVA 0x0421A2A0
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x17000029
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x1700002A
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x02000022
  public class MB3_TextureBaker : MB3_MeshBakerRoot
  {
    // 0x04000061
    DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL;
    // 0x04000062
    MB2_TextureBakeResults _textureBakeResults;
    // 0x04000063
    int _atlasPadding;
    // 0x04000064
    int _maxAtlasSize;
    // 0x04000065
    bool _useMaxAtlasWidthOverride;
    // 0x04000066
    int _maxAtlasWidthOverride;
    // 0x04000067
    bool _useMaxAtlasHeightOverride;
    // 0x04000068
    int _maxAtlasHeightOverride;
    // 0x04000069
    bool _resizePowerOfTwoTextures;
    // 0x0400006A
    bool _fixOutOfBoundsUVs;
    // 0x0400006B
    int _maxTilingBakeSize;
    // 0x0400006C
    DigitalOpus.MB.Core.MB2_PackingAlgorithmEnum _packingAlgorithm;
    // 0x0400006D
    int _layerTexturePackerFastMesh;
    // 0x0400006E
    bool _meshBakerTexturePackerForcePowerOfTwo;
    // 0x0400006F
    System.Collections.Generic.List<DigitalOpus.MB.Core.ShaderTextureProperty> _customShaderProperties;
    // 0x04000070
    System.Collections.Generic.List<string> _texturePropNamesToIgnore;
    // 0x04000071
    System.Collections.Generic.List<string> _customShaderPropNames_Depricated;
    // 0x04000072
    ResultType _resultType;
    // 0x04000073
    bool _doMultiMaterial;
    // 0x04000074
    bool _doMultiMaterialSplitAtlasesIfTooBig;
    // 0x04000075
    bool _doMultiMaterialSplitAtlasesIfOBUVs;
    // 0x04000076
    UnityEngine.Material _resultMaterial;
    // 0x04000077
    bool _considerNonTextureProperties;
    // 0x04000078
    bool _doSuggestTreatment;
    // 0x04000079
    CreateAtlasesCoroutineResult _coroutineResult;
    // 0x0400007A
    MB_MultiMaterial[] resultMaterials;
    // 0x0400007B
    MB_MultiMaterialTexArray[] resultMaterialsTexArray;
    // 0x0400007C
    MB_TextureArrayFormatSet[] textureArrayOutputFormats;
    // 0x0400007D
    System.Collections.Generic.List<UnityEngine.GameObject> objsToMesh;
    // 0x0400007E
    OnCombinedTexturesCoroutineSuccess onBuiltAtlasesSuccess;
    // 0x0400007F
    OnCombinedTexturesCoroutineFail onBuiltAtlasesFail;
    // 0x04000080
    MB_AtlasesAndRects[] OnCombinedTexturesCoroutineAtlasesAndRects;
    // 0x0600007D  slot 4  RVA 0x0374B2D8
    public virtual MB2_TextureBakeResults get_textureBakeResults();
    // 0x0600007E  slot 5  RVA 0x0374B2E0
    public virtual void set_textureBakeResults(MB2_TextureBakeResults value);
    // 0x0600007F  slot 8  RVA 0x0374B2E8
    public virtual int get_atlasPadding();
    // 0x06000080  slot 9  RVA 0x0374B2F0
    public virtual void set_atlasPadding(int value);
    // 0x06000081  slot 10  RVA 0x0374B2F8
    public virtual int get_maxAtlasSize();
    // 0x06000082  slot 11  RVA 0x0374B300
    public virtual void set_maxAtlasSize(int value);
    // 0x06000083  slot 12  RVA 0x0374B308
    public virtual bool get_useMaxAtlasWidthOverride();
    // 0x06000084  slot 13  RVA 0x0374B310
    public virtual void set_useMaxAtlasWidthOverride(bool value);
    // 0x06000085  slot 14  RVA 0x0374B31C
    public virtual int get_maxAtlasWidthOverride();
    // 0x06000086  slot 15  RVA 0x0374B324
    public virtual void set_maxAtlasWidthOverride(int value);
    // 0x06000087  slot 16  RVA 0x0374B32C
    public virtual bool get_useMaxAtlasHeightOverride();
    // 0x06000088  slot 17  RVA 0x0374B334
    public virtual void set_useMaxAtlasHeightOverride(bool value);
    // 0x06000089  slot 18  RVA 0x0374B340
    public virtual int get_maxAtlasHeightOverride();
    // 0x0600008A  slot 19  RVA 0x0374B348
    public virtual void set_maxAtlasHeightOverride(int value);
    // 0x0600008B  slot 20  RVA 0x0374B350
    public virtual bool get_resizePowerOfTwoTextures();
    // 0x0600008C  slot 21  RVA 0x0374B358
    public virtual void set_resizePowerOfTwoTextures(bool value);
    // 0x0600008D  slot 22  RVA 0x0374B364
    public virtual bool get_fixOutOfBoundsUVs();
    // 0x0600008E  slot 23  RVA 0x0374B36C
    public virtual void set_fixOutOfBoundsUVs(bool value);
    // 0x0600008F  slot 24  RVA 0x0374B378
    public virtual int get_maxTilingBakeSize();
    // 0x06000090  slot 25  RVA 0x0374B380
    public virtual void set_maxTilingBakeSize(int value);
    // 0x06000091  slot 26  RVA 0x0374B388
    public virtual DigitalOpus.MB.Core.MB2_PackingAlgorithmEnum get_packingAlgorithm();
    // 0x06000092  slot 27  RVA 0x0374B390
    public virtual void set_packingAlgorithm(DigitalOpus.MB.Core.MB2_PackingAlgorithmEnum value);
    // 0x06000093  slot 28  RVA 0x0374B398
    public virtual int get_layerForTexturePackerFastMesh();
    // 0x06000094  slot 29  RVA 0x0374B3A0
    public virtual void set_layerForTexturePackerFastMesh(int value);
    // 0x06000095  slot 65535  RVA 0x0374B3A8
    public bool get_meshBakerTexturePackerForcePowerOfTwo();
    // 0x06000096  slot 65535  RVA 0x0374B3B0
    public void set_meshBakerTexturePackerForcePowerOfTwo(bool value);
    // 0x06000097  slot 30  RVA 0x0374B3BC
    public virtual System.Collections.Generic.List<DigitalOpus.MB.Core.ShaderTextureProperty> get_customShaderProperties();
    // 0x06000098  slot 31  RVA 0x0374B3C4
    public virtual void set_customShaderProperties(System.Collections.Generic.List<DigitalOpus.MB.Core.ShaderTextureProperty> value);
    // 0x06000099  slot 32  RVA 0x0374B3CC
    public virtual System.Collections.Generic.List<string> get_texturePropNamesToIgnore();
    // 0x0600009A  slot 33  RVA 0x0374B3D4
    public virtual void set_texturePropNamesToIgnore(System.Collections.Generic.List<string> value);
    // 0x0600009B  slot 34  RVA 0x0374B3DC
    public virtual System.Collections.Generic.List<string> get_customShaderPropNames();
    // 0x0600009C  slot 35  RVA 0x0374B3E4
    public virtual void set_customShaderPropNames(System.Collections.Generic.List<string> value);
    // 0x0600009D  slot 36  RVA 0x0374B3EC
    public virtual ResultType get_resultType();
    // 0x0600009E  slot 37  RVA 0x0374B3F4
    public virtual void set_resultType(ResultType value);
    // 0x0600009F  slot 38  RVA 0x0374B3FC
    public virtual bool get_doMultiMaterial();
    // 0x060000A0  slot 39  RVA 0x0374B404
    public virtual void set_doMultiMaterial(bool value);
    // 0x060000A1  slot 40  RVA 0x0374B410
    public virtual bool get_doMultiMaterialSplitAtlasesIfTooBig();
    // 0x060000A2  slot 41  RVA 0x0374B418
    public virtual void set_doMultiMaterialSplitAtlasesIfTooBig(bool value);
    // 0x060000A3  slot 42  RVA 0x0374B424
    public virtual bool get_doMultiMaterialSplitAtlasesIfOBUVs();
    // 0x060000A4  slot 43  RVA 0x0374B42C
    public virtual void set_doMultiMaterialSplitAtlasesIfOBUVs(bool value);
    // 0x060000A5  slot 44  RVA 0x0374B438
    public virtual UnityEngine.Material get_resultMaterial();
    // 0x060000A6  slot 45  RVA 0x0374B440
    public virtual void set_resultMaterial(UnityEngine.Material value);
    // 0x060000A7  slot 65535  RVA 0x0374B448
    public bool get_considerNonTextureProperties();
    // 0x060000A8  slot 65535  RVA 0x0374B450
    public void set_considerNonTextureProperties(bool value);
    // 0x060000A9  slot 65535  RVA 0x0374B45C
    public bool get_doSuggestTreatment();
    // 0x060000AA  slot 65535  RVA 0x0374B464
    public void set_doSuggestTreatment(bool value);
    // 0x060000AB  slot 65535  RVA 0x0374B470
    public CreateAtlasesCoroutineResult get_CoroutineResult();
    // 0x060000AC  slot 6  RVA 0x0374B478
    public virtual System.Collections.Generic.List<UnityEngine.GameObject> GetObjectsToCombine();
    // 0x060000AD  slot 7  RVA 0x0374B4F4
    public virtual void PurgeNullsFromObjectsToCombine();
    // 0x060000AE  slot 65535  RVA 0x0374B6F8
    public MB_AtlasesAndRects[] CreateAtlases();
    // 0x060000AF  slot 65535  RVA 0x0374BBB0
    public System.Collections.IEnumerator CreateAtlasesCoroutine(DigitalOpus.MB.Core.ProgressUpdateDelegate progressInfo, CreateAtlasesCoroutineResult coroutineResult, bool saveAtlasesAsAssets, DigitalOpus.MB.Core.MB2_EditorMethodsInterface editorMethods, float maxTimePerFrame);
    // 0x060000B0  slot 65535  RVA 0x0374BC5C
    private System.Collections.IEnumerator _CreateAtlasesCoroutineAtlases(DigitalOpus.MB.Core.MB3_TextureCombiner combiner, DigitalOpus.MB.Core.ProgressUpdateDelegate progressInfo, CreateAtlasesCoroutineResult coroutineResult, bool saveAtlasesAsAssets, DigitalOpus.MB.Core.MB2_EditorMethodsInterface editorMethods, float maxTimePerFrame);
    // 0x060000B1  slot 65535  RVA 0x0374BD00
    internal System.Collections.IEnumerator _CreateAtlasesCoroutineTextureArray(DigitalOpus.MB.Core.MB3_TextureCombiner combiner, DigitalOpus.MB.Core.ProgressUpdateDelegate progressInfo, CreateAtlasesCoroutineResult coroutineResult, bool saveAtlasesAsAssets, DigitalOpus.MB.Core.MB2_EditorMethodsInterface editorMethods, float maxTimePerFrame);
    // 0x060000B2  slot 65535  RVA 0x0374BDB8
    private System.Collections.IEnumerator _CreateAtlasesCoroutine(DigitalOpus.MB.Core.ProgressUpdateDelegate progressInfo, CreateAtlasesCoroutineResult coroutineResult, bool saveAtlasesAsAssets, DigitalOpus.MB.Core.MB2_EditorMethodsInterface editorMethods, float maxTimePerFrame);
    // 0x060000B3  slot 65535  RVA 0x0374B708
    public MB_AtlasesAndRects[] CreateAtlases(DigitalOpus.MB.Core.ProgressUpdateDelegate progressInfo, bool saveAtlasesAsAssets, DigitalOpus.MB.Core.MB2_EditorMethodsInterface editorMethods);
    // 0x060000B4  slot 65535  RVA 0x0374C190
    private void unpackMat2RectMap(MB_AtlasesAndRects[] rawResults);
    // 0x060000B5  slot 65535  RVA 0x0374C378
    internal void unpackMat2RectMap(MB_TextureArrayResultMaterial[] rawResults);
    // 0x060000B6  slot 65535  RVA 0x0374C598
    public DigitalOpus.MB.Core.MB3_TextureCombiner CreateAndConfigureTextureCombiner();
    // 0x060000B7  slot 65535  RVA 0x0374C788
    public static void ConfigureNewMaterialToMatchOld(UnityEngine.Material newMat, UnityEngine.Material original);
    // 0x060000B8  slot 65535  RVA 0x0374CA30
    private string PrintSet(System.Collections.Generic.HashSet<UnityEngine.Material> s);
    // 0x060000B9  slot 65535  RVA 0x0374CBF0
    private bool _ValidateResultMaterials();
    // 0x060000BA  slot 65535  RVA 0x0374D604
    public void .ctor();
    // 0x1700000B
    public T textureBakeResults { get; set; }
    // 0x1700000C
    public T atlasPadding { get; set; }
    // 0x1700000D
    public T maxAtlasSize { get; set; }
    // 0x1700000E
    public T useMaxAtlasWidthOverride { get; set; }
    // 0x1700000F
    public T maxAtlasWidthOverride { get; set; }
    // 0x17000010
    public T useMaxAtlasHeightOverride { get; set; }
    // 0x17000011
    public TProcessor maxAtlasHeightOverride { get; set; }
    // 0x17000012
    public FieldType resizePowerOfTwoTextures { get; set; }
    // 0x17000013
    public ReturnType fixOutOfBoundsUVs { get; set; }
    // 0x17000014
    public FieldType maxTilingBakeSize { get; set; }
    // 0x17000015
    public FieldType packingAlgorithm { get; set; }
    // 0x17000016
    public ReturnType layerForTexturePackerFastMesh { get; set; }
    // 0x17000017
    public ReturnType meshBakerTexturePackerForcePowerOfTwo { get; set; }
    // 0x17000018
    public T customShaderProperties { get; set; }
    // 0x17000019
    public FieldType texturePropNamesToIgnore { get; set; }
    // 0x1700001A
    public FieldType customShaderPropNames { get; set; }
    // 0x1700001B
    public T resultType { get; set; }
    // 0x1700001C
    public T doMultiMaterial { get; set; }
    // 0x1700001D
    public T doMultiMaterialSplitAtlasesIfTooBig { get; set; }
    // 0x1700001E
    public T doMultiMaterialSplitAtlasesIfOBUVs { get; set; }
    // 0x1700001F
    public T resultMaterial { get; set; }
    // 0x17000020
    public T considerNonTextureProperties { get; set; }
    // 0x17000021
    public T doSuggestTreatment { get; set; }
    // 0x17000022
    public T CoroutineResult { get; set; }
  }

  // token 0x0200002A
  public class MB_PreserveLightmapData : UnityEngine.MonoBehaviour
  {
    // 0x040000A8
    int lightmapIndex;
    // 0x040000A9
    UnityEngine.Vector4 lightmapScaleOffset;
    // 0x060000DE  slot 65535  RVA 0x03CE4A48
    private void Awake();
    // 0x060000DF  slot 65535  RVA 0x03CE4BF4
    public void .ctor();
  }

  // token 0x0200002B
  public class MB_TextureCombinerRenderTexture
  {
    // 0x040000AA
    DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL;
    // 0x040000AB
    UnityEngine.Material mat;
    // 0x040000AC
    UnityEngine.RenderTexture _destinationTexture;
    // 0x040000AD
    UnityEngine.Camera myCamera;
    // 0x040000AE
    int _padding;
    // 0x040000AF
    bool _isNormalMap;
    // 0x040000B0
    bool _fixOutOfBoundsUVs;
    // 0x040000B1
    bool _doRenderAtlas;
    // 0x040000B2
    UnityEngine.Rect[] rs;
    // 0x040000B3
    System.Collections.Generic.List<DigitalOpus.MB.Core.MB_TexSet> textureSets;
    // 0x040000B4
    int indexOfTexSetToRender;
    // 0x040000B5
    DigitalOpus.MB.Core.ShaderTextureProperty _texPropertyName;
    // 0x040000B6
    DigitalOpus.MB.Core.MB3_TextureCombinerNonTextureProperties _resultMaterialTextureBlender;
    // 0x040000B7
    UnityEngine.Texture2D targTex;
    // 0x060000E0  slot 65535  RVA 0x03CE8200
    public UnityEngine.Texture2D DoRenderAtlas(UnityEngine.GameObject gameObject, int width, int height, int padding, UnityEngine.Rect[] rss, System.Collections.Generic.List<DigitalOpus.MB.Core.MB_TexSet> textureSetss, int indexOfTexSetToRenders, DigitalOpus.MB.Core.ShaderTextureProperty texPropertyname, DigitalOpus.MB.Core.MB3_TextureCombinerNonTextureProperties resultMaterialTextureBlender, bool isNormalMap, bool fixOutOfBoundsUVs, bool considerNonTextureProperties, DigitalOpus.MB.Core.MB3_TextureCombiner texCombiner, DigitalOpus.MB.Core.MB2_LogLevel LOG_LEV);
    // 0x060000E1  slot 65535  RVA 0x03CE888C
    public void OnRenderObject();
    // 0x060000E2  slot 65535  RVA 0x03CEA37C
    public static void ConvertRenderTextureToTexture2D(UnityEngine.RenderTexture _destinationTexture, bool yIsFlipped, bool doLinearColorSpace, DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL, UnityEngine.Texture2D tempTexture);
    // 0x060000E3  slot 65535  RVA 0x03CEAA64
    private UnityEngine.Color32 ConvertNormalFormatFromUnity_ToStandard(UnityEngine.Color32 c);
    // 0x060000E4  slot 65535  RVA 0x03CE9258
    public static bool YisFlipped(DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL);
    // 0x060000E5  slot 65535  RVA 0x03CE9360
    private void CopyScaledAndTiledToAtlas(DigitalOpus.MB.Core.MB_TexSet texSet, DigitalOpus.MB.Core.MeshBakerMaterialTexture source, UnityEngine.Vector2 obUVoffset, UnityEngine.Vector2 obUVscale, UnityEngine.Rect rec, DigitalOpus.MB.Core.ShaderTextureProperty texturePropertyName, DigitalOpus.MB.Core.MB3_TextureCombinerNonTextureProperties resultMatTexBlender, bool yIsFlipped);
    // 0x060000E6  slot 65535  RVA 0x03CEA70C
    private static void _printTexture(UnityEngine.Texture2D t);
    // 0x060000E7  slot 65535  RVA 0x03CEAB3C
    public void .ctor();
  }

  // token 0x0200002C
  public class MB3_AtlasPackerRenderTexture : UnityEngine.MonoBehaviour
  {
    // 0x040000B8
    MB_TextureCombinerRenderTexture fastRenderer;
    // 0x040000B9
    bool _doRenderAtlas;
    // 0x040000BA
    int width;
    // 0x040000BB
    int height;
    // 0x040000BC
    int padding;
    // 0x040000BD
    bool isNormalMap;
    // 0x040000BE
    bool fixOutOfBoundsUVs;
    // 0x040000BF
    bool considerNonTextureProperties;
    // 0x040000C0
    DigitalOpus.MB.Core.MB3_TextureCombinerNonTextureProperties resultMaterialTextureBlender;
    // 0x040000C1
    UnityEngine.Rect[] rects;
    // 0x040000C2
    UnityEngine.Texture2D tex1;
    // 0x040000C3
    System.Collections.Generic.List<DigitalOpus.MB.Core.MB_TexSet> textureSets;
    // 0x040000C4
    int indexOfTexSetToRender;
    // 0x040000C5
    DigitalOpus.MB.Core.ShaderTextureProperty texPropertyName;
    // 0x040000C6
    DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL;
    // 0x040000C7
    UnityEngine.Texture2D testTex;
    // 0x040000C8
    UnityEngine.Material testMat;
    // 0x060000E8  slot 65535  RVA 0x03F4D49C
    public UnityEngine.Texture2D OnRenderAtlas(DigitalOpus.MB.Core.MB3_TextureCombiner combiner);
    // 0x060000E9  slot 65535  RVA 0x03F4D57C
    private void OnRenderObject();
    // 0x060000EA  slot 65535  RVA 0x03F4D5B8
    public void .ctor();
  }

namespace DigitalOpus.MB.Core
{
  // token 0x0200002D
  public class CustomizerPutSliceIndexInUV0_z : DigitalOpus.MB.Core.MB_DefaultMeshAssignCustomizer
  {
    // 0x060000EB  slot 13  RVA 0x03F41658
    public virtual void meshAssign_UV0(int channel, DigitalOpus.MB.Core.MB_IMeshBakerSettings settings, MB2_TextureBakeResults textureBakeResults, UnityEngine.Mesh mesh, UnityEngine.Vector2[] uvs, float[] sliceIndexes);
    // 0x060000EC  slot 65535  RVA 0x03F41828
    public void .ctor();
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x0200002E
  public class MB3_Comment : UnityEngine.MonoBehaviour
  {
    // 0x040000C9
    string comment;
    // 0x060000ED  slot 65535  RVA 0x03F4DF7C
    public void .ctor();
  }
}

  // token 0x02000030
  private sealed class <>c
  {
    // 0x040000CB
    <>c <>9;
    // 0x040000CC
    System.Predicate<DigitalOpus.MB.Core.ShaderTextureProperty> <>9__25_0;
    // 0x040000CD
    System.Predicate<DigitalOpus.MB.Core.ShaderTextureProperty> <>9__25_1;
    // 0x040000CE
    System.Predicate<DigitalOpus.MB.Core.ShaderTextureProperty> <>9__25_2;
    // 0x0600010E  slot 65535  RVA 0x04809200
    private static void .cctor();
    // 0x0600010F  slot 65535  RVA 0x04809260
    public void .ctor();
    // 0x06000110  slot 65535  RVA 0x04809268
    internal bool <CollectPropertyNames>b__25_0(DigitalOpus.MB.Core.ShaderTextureProperty pn);
    // 0x06000111  slot 65535  RVA 0x048092C4
    internal bool <CollectPropertyNames>b__25_1(DigitalOpus.MB.Core.ShaderTextureProperty pn);
    // 0x06000112  slot 65535  RVA 0x04809320
    internal bool <CollectPropertyNames>b__25_2(DigitalOpus.MB.Core.ShaderTextureProperty pn);
  }

  // token 0x02000031
  private sealed class <FindRuntimeMaterialsFromAddresses>d__30
  {
    // 0x040000CF
    int <>1__state;
    // 0x040000D0
    object <>2__current;
    // 0x040000D1
    CoroutineResult isComplete;
    // 0x06000113  slot 65535  RVA 0x0480937C
    public void .ctor(int <>1__state);
    // 0x06000114  slot 5  RVA 0x048093A8
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000115  slot 6  RVA 0x048093AC
    private virtual sealed bool MoveNext();
    // 0x06000116  slot 4  RVA 0x0480949C
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x06000117  slot 8  RVA 0x048094A4
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000118  slot 7  RVA 0x048094E4
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x1700002B
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x1700002C
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace DigitalOpus.MB.Core
{
  // token 0x0200002F
  public class MBVersionConcrete
  {
    // 0x040000CA
    UnityEngine.Vector2 _HALF_UV;
    // 0x060000EE  slot 4  RVA 0x03CE2950
    public virtual sealed string version();
    // 0x060000EF  slot 5  RVA 0x03CE2994
    public virtual sealed int GetMajorVersion();
    // 0x060000F0  slot 6  RVA 0x03CE2A3C
    public virtual sealed int GetMinorVersion();
    // 0x060000F1  slot 7  RVA 0x03CE2AE8
    public virtual sealed bool GetActive(UnityEngine.GameObject go);
    // 0x060000F2  slot 8  RVA 0x03CE2B04
    public virtual sealed void SetActive(UnityEngine.GameObject go, bool isActive);
    // 0x060000F3  slot 9  RVA 0x03CE2B24
    public virtual sealed void SetActiveRecursively(UnityEngine.GameObject go, bool isActive);
    // 0x060000F4  slot 10  RVA 0x03CE2B44
    public virtual sealed UnityEngine.Object[] FindSceneObjectsOfType(System.Type t);
    // 0x060000F5  slot 17  RVA 0x03CE2BA8
    public virtual sealed void OptimizeMesh(UnityEngine.Mesh m);
    // 0x060000F6  slot 11  RVA 0x03CE2BAC
    public virtual sealed bool IsRunningAndMeshNotReadWriteable(UnityEngine.Mesh m);
    // 0x060000F7  slot 65535  RVA 0x03CE2BF8
    public UnityEngine.Vector2[] GetMeshUV1s(UnityEngine.Mesh m, DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL);
    // 0x060000F8  slot 12  RVA 0x03CE2F18
    public virtual sealed UnityEngine.Vector2[] GetMeshUVChannel(int channel, UnityEngine.Mesh m, DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL);
    // 0x060000F9  slot 13  RVA 0x03CE337C
    public virtual sealed void MeshClear(UnityEngine.Mesh m, bool t);
    // 0x060000FA  slot 14  RVA 0x03CE339C
    public virtual sealed void MeshAssignUVChannel(int channel, UnityEngine.Mesh m, UnityEngine.Vector2[] uvs);
    // 0x060000FB  slot 15  RVA 0x03CE35A0
    public virtual sealed UnityEngine.Vector4 GetLightmapTilingOffset(UnityEngine.Renderer r);
    // 0x060000FC  slot 16  RVA 0x03CE35BC
    public virtual sealed UnityEngine.Transform[] GetBones(UnityEngine.Renderer r, bool isSkinnedMeshWithBones);
    // 0x060000FD  slot 18  RVA 0x03CE37A0
    public virtual sealed int GetBlendShapeFrameCount(UnityEngine.Mesh m, int shapeIndex);
    // 0x060000FE  slot 19  RVA 0x03CE37C0
    public virtual sealed float GetBlendShapeFrameWeight(UnityEngine.Mesh m, int shapeIndex, int frameIndex);
    // 0x060000FF  slot 20  RVA 0x03CE37E4
    public virtual sealed void GetBlendShapeFrameVertices(UnityEngine.Mesh m, int shapeIndex, int frameIndex, UnityEngine.Vector3[] vs, UnityEngine.Vector3[] ns, UnityEngine.Vector3[] ts);
    // 0x06000100  slot 21  RVA 0x03CE3814
    public virtual sealed void ClearBlendShapes(UnityEngine.Mesh m);
    // 0x06000101  slot 22  RVA 0x03CE3830
    public virtual sealed void AddBlendShapeFrame(UnityEngine.Mesh m, string nm, float wt, UnityEngine.Vector3[] vs, UnityEngine.Vector3[] ns, UnityEngine.Vector3[] ts);
    // 0x06000102  slot 23  RVA 0x03CE385C
    public virtual sealed int MaxMeshVertexCount();
    // 0x06000103  slot 24  RVA 0x03CE3864
    public virtual sealed void SetMeshIndexFormatAndClearMesh(UnityEngine.Mesh m, int numVerts, bool vertices, bool justClearTriangles);
    // 0x06000104  slot 25  RVA 0x03CE3918
    public virtual sealed bool GraphicsUVStartsAtTop();
    // 0x06000105  slot 26  RVA 0x03CE3920
    public virtual sealed bool IsTextureReadable(UnityEngine.Texture2D tex);
    // 0x06000106  slot 27  RVA 0x03CE3940
    public virtual sealed bool CollectPropertyNames(System.Collections.Generic.List<DigitalOpus.MB.Core.ShaderTextureProperty> texPropertyNames, DigitalOpus.MB.Core.ShaderTextureProperty[] shaderTexPropertyNames, System.Collections.Generic.List<DigitalOpus.MB.Core.ShaderTextureProperty> _customShaderPropNames, UnityEngine.Material resultMaterial, DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL);
    // 0x06000107  slot 28  RVA 0x03CE41D4
    public virtual sealed void DoSpecialRenderPipeline_TexturePackerFastSetup(UnityEngine.GameObject cameraGameObject);
    // 0x06000108  slot 29  RVA 0x03CE41D8
    public virtual sealed UnityEngine.ColorSpace GetProjectColorSpace();
    // 0x06000109  slot 30  RVA 0x03CE4098
    public virtual sealed PipelineType DetectPipeline();
    // 0x0600010A  slot 31  RVA 0x03CE4474
    public virtual sealed string UnescapeURL(string url);
    // 0x0600010B  slot 32  RVA 0x03CE4480
    public virtual sealed System.Collections.IEnumerator FindRuntimeMaterialsFromAddresses(MB2_TextureBakeResults texBakeResult, CoroutineResult isComplete);
    // 0x0600010C  slot 33  RVA 0x03CE44EC
    public virtual sealed bool IsAssetInProject(UnityEngine.Object target);
    // 0x0600010D  slot 65535  RVA 0x03CE44F4
    public void .ctor();
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x02000032
  public class GrouperData
  {
    // 0x040000D2
    bool clusterOnLMIndex;
    // 0x040000D3
    bool clusterByLODLevel;
    // 0x040000D4
    UnityEngine.Vector3 origin;
    // 0x040000D5
    UnityEngine.Vector3 cellSize;
    // 0x040000D6
    int pieNumSegments;
    // 0x040000D7
    UnityEngine.Vector3 pieAxis;
    // 0x040000D8
    float ringSpacing;
    // 0x040000D9
    bool combineSegmentsInInnermostRing;
    // 0x040000DA
    int height;
    // 0x040000DB
    float maxDistBetweenClusters;
    // 0x040000DC
    bool includeCellsWithOnlyOneRenderer;
    // 0x06000119  slot 65535  RVA 0x03F42230
    public void .ctor();
  }
}

  // token 0x02000034
  private sealed class <>c__DisplayClass3_0
  {
    // 0x040000DE
    UnityEngine.Renderer r;
    // 0x040000DF
    System.Predicate<UnityEngine.Renderer> <>9__0;
    // 0x06000121  slot 65535  RVA 0x0458F500
    public void .ctor();
    // 0x06000122  slot 65535  RVA 0x0458F508
    internal bool <DoClustering>b__0(UnityEngine.Renderer x);
  }

namespace DigitalOpus.MB.Core
{
  // token 0x02000033
  public interface MB3_MeshBakerGrouperCore
  {
    // 0x040000DD
    DigitalOpus.MB.Core.GrouperData d;
    // 0x0600011A  slot 4  no body
    public virtual System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<UnityEngine.Renderer>> FilterIntoGroups(System.Collections.Generic.List<UnityEngine.GameObject> selection);
    // 0x0600011B  slot 5  no body
    public virtual void DrawGizmos(UnityEngine.Bounds sourceObjectBounds);
    // 0x0600011C  slot 65535  RVA 0x03F52F98
    public System.Collections.Generic.List<MB3_MeshBakerCommon> DoClustering(MB3_TextureBaker tb, MB3_MeshBakerGrouper grouper);
    // 0x0600011D  slot 65535  RVA 0x03F54F9C
    private System.Collections.Generic.Dictionary<int, System.Collections.Generic.List<UnityEngine.Renderer>> GroupByLightmapIndex(System.Collections.Generic.List<UnityEngine.Renderer> gaws);
    // 0x0600011E  slot 65535  RVA 0x03F551F0
    private MB3_MeshBakerCommon AddMeshBaker(MB3_MeshBakerGrouper grouper, MB3_TextureBaker tb, string key, System.Collections.Generic.List<UnityEngine.Renderer> gaws);
    // 0x0600011F  slot 6  RVA 0x03F5553C
    public virtual ClusterType GetClusterType();
    // 0x06000120  slot 65535  RVA 0x03F5403C
    protected void .ctor();
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x02000035
  public class MB3_MeshBakerGrouperNone : DigitalOpus.MB.Core.MB3_MeshBakerGrouperCore
  {
    // 0x06000123  slot 65535  RVA 0x03738080
    public void .ctor(DigitalOpus.MB.Core.GrouperData d);
    // 0x06000124  slot 4  RVA 0x037380AC
    public virtual System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<UnityEngine.Renderer>> FilterIntoGroups(System.Collections.Generic.List<UnityEngine.GameObject> selection);
    // 0x06000125  slot 5  RVA 0x03738308
    public virtual void DrawGizmos(UnityEngine.Bounds sourceObjectBounds);
    // 0x06000126  slot 6  RVA 0x0373830C
    public virtual ClusterType GetClusterType();
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x02000036
  public class MB3_MeshBakerGrouperGrid : DigitalOpus.MB.Core.MB3_MeshBakerGrouperCore
  {
    // 0x06000127  slot 65535  RVA 0x03F52870
    public void .ctor(DigitalOpus.MB.Core.GrouperData d);
    // 0x06000128  slot 4  RVA 0x03F55544
    public virtual System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<UnityEngine.Renderer>> FilterIntoGroups(System.Collections.Generic.List<UnityEngine.GameObject> selection);
    // 0x06000129  slot 5  RVA 0x03F55A50
    public virtual void DrawGizmos(UnityEngine.Bounds sourceObjectBounds);
    // 0x0600012A  slot 6  RVA 0x03F55FF8
    public virtual ClusterType GetClusterType();
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x02000037
  public class MB3_MeshBakerGrouperPie : DigitalOpus.MB.Core.MB3_MeshBakerGrouperCore
  {
    // 0x0600012B  slot 65535  RVA 0x03738314
    public void .ctor(DigitalOpus.MB.Core.GrouperData data);
    // 0x0600012C  slot 4  RVA 0x03738340
    public virtual System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<UnityEngine.Renderer>> FilterIntoGroups(System.Collections.Generic.List<UnityEngine.GameObject> selection);
    // 0x0600012D  slot 5  RVA 0x03738A88
    public virtual void DrawGizmos(UnityEngine.Bounds sourceObjectBounds);
    // 0x0600012E  slot 65535  RVA 0x03739018
    private static int MaxIndexInVector3(UnityEngine.Vector3 v);
    // 0x0600012F  slot 65535  RVA 0x03738DF0
    public static void DrawCircle(UnityEngine.Vector3 axis, UnityEngine.Vector3 center, float radius, int subdiv);
    // 0x06000130  slot 6  RVA 0x03739034
    public virtual ClusterType GetClusterType();
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x02000038
  public class MB3_MeshBakerGrouperKMeans : DigitalOpus.MB.Core.MB3_MeshBakerGrouperCore
  {
    // 0x040000E0
    int numClusters;
    // 0x040000E1
    UnityEngine.Vector3[] clusterCenters;
    // 0x040000E2
    float[] clusterSizes;
    // 0x06000131  slot 65535  RVA 0x03F56000
    public void .ctor(DigitalOpus.MB.Core.GrouperData data);
    // 0x06000132  slot 4  RVA 0x03F5609C
    public virtual System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<UnityEngine.Renderer>> FilterIntoGroups(System.Collections.Generic.List<UnityEngine.GameObject> selection);
    // 0x06000133  slot 5  RVA 0x03F56508
    public virtual void DrawGizmos(UnityEngine.Bounds sceneObjectBounds);
  }
}

  // token 0x0200003A
  private sealed class <>c__DisplayClass8_0
  {
    // 0x040000E9
    System.Collections.Generic.List<UnityEngine.GameObject> gos;
    // 0x040000EA
    int i;
    // 0x040000EB
    System.Predicate<item_s> <>9__0;
    // 0x0600013A  slot 65535  RVA 0x0458F440
    public void .ctor();
    // 0x0600013B  slot 65535  RVA 0x0458F448
    internal bool <BuildClusters>b__0(item_s x);
  }

namespace DigitalOpus.MB.Core
{
  // token 0x02000039
  public class MB3_MeshBakerGrouperCluster : DigitalOpus.MB.Core.MB3_MeshBakerGrouperCore
  {
    // 0x040000E3
    DigitalOpus.MB.Core.MB3_AgglomerativeClustering cluster;
    // 0x040000E4
    float _lastMaxDistBetweenClusters;
    // 0x040000E5
    float _ObjsExtents;
    // 0x040000E6
    float _minDistBetweenClusters;
    // 0x040000E7
    System.Collections.Generic.List<ClusterNode> _clustersToDraw;
    // 0x040000E8
    float[] _radii;
    // 0x06000134  slot 65535  RVA 0x03F5289C
    public void .ctor(DigitalOpus.MB.Core.GrouperData data, System.Collections.Generic.List<UnityEngine.GameObject> gos);
    // 0x06000135  slot 4  RVA 0x03F54044
    public virtual System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<UnityEngine.Renderer>> FilterIntoGroups(System.Collections.Generic.List<UnityEngine.GameObject> selection);
    // 0x06000136  slot 65535  RVA 0x03F54320
    public void BuildClusters(System.Collections.Generic.List<UnityEngine.GameObject> gos, DigitalOpus.MB.Core.ProgressUpdateCancelableDelegate progFunc);
    // 0x06000137  slot 65535  RVA 0x03F547F0
    private void _BuildListOfClustersToDraw(DigitalOpus.MB.Core.ProgressUpdateCancelableDelegate progFunc, float smallest, float largest);
    // 0x06000138  slot 5  RVA 0x03F54DEC
    public virtual void DrawGizmos(UnityEngine.Bounds sceneObjectBounds);
    // 0x06000139  slot 6  RVA 0x03F54F94
    public virtual ClusterType GetClusterType();
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x0200003B
  public interface TextureBlender
  {
    // 0x0600013C  slot 0  no body
    public virtual bool DoesShaderNameMatch(string shaderName);
    // 0x0600013D  slot 1  no body
    public virtual void OnBeforeTintTexture(UnityEngine.Material sourceMat, string shaderTexturePropertyName);
    // 0x0600013E  slot 2  no body
    public virtual UnityEngine.Color OnBlendTexturePixel(string shaderPropertyName, UnityEngine.Color pixelColor);
    // 0x0600013F  slot 3  no body
    public virtual bool NonTexturePropertiesAreEqual(UnityEngine.Material a, UnityEngine.Material b);
    // 0x06000140  slot 4  no body
    public virtual void SetNonTexturePropertyValuesOnResultMaterial(UnityEngine.Material resultMaterial);
    // 0x06000141  slot 5  no body
    public virtual UnityEngine.Color GetColorIfNoTexture(UnityEngine.Material m, DigitalOpus.MB.Core.ShaderTextureProperty texPropertyName);
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x0200003C
  public class TextureBlenderFallback
  {
    // 0x040000EC
    bool m_doTintColor;
    // 0x040000ED
    UnityEngine.Color m_tintColor;
    // 0x040000EE
    UnityEngine.Color m_defaultColor;
    // 0x06000142  slot 4  RVA 0x04583A04
    public virtual sealed bool DoesShaderNameMatch(string shaderName);
    // 0x06000143  slot 5  RVA 0x04583A0C
    public virtual sealed void OnBeforeTintTexture(UnityEngine.Material sourceMat, string shaderTexturePropertyName);
    // 0x06000144  slot 6  RVA 0x04583B08
    public virtual sealed UnityEngine.Color OnBlendTexturePixel(string shaderPropertyName, UnityEngine.Color pixelColor);
    // 0x06000145  slot 7  RVA 0x04583B64
    public virtual sealed bool NonTexturePropertiesAreEqual(UnityEngine.Material a, UnityEngine.Material b);
    // 0x06000146  slot 8  RVA 0x04583D30
    public virtual sealed void SetNonTexturePropertyValuesOnResultMaterial(UnityEngine.Material resultMaterial);
    // 0x06000147  slot 9  RVA 0x04583DE8
    public virtual sealed UnityEngine.Color GetColorIfNoTexture(UnityEngine.Material mat, DigitalOpus.MB.Core.ShaderTextureProperty texProperty);
    // 0x06000148  slot 65535  RVA 0x04583C24
    public static bool _compareColor(UnityEngine.Material a, UnityEngine.Material b, UnityEngine.Color defaultVal, string propertyName);
    // 0x06000149  slot 65535  RVA 0x04584774
    public static bool _compareFloat(UnityEngine.Material a, UnityEngine.Material b, float defaultVal, string propertyName);
    // 0x0600014A  slot 65535  RVA 0x04584810
    public void .ctor();
  }
}

  // token 0x0200003E
  private sealed enum Prop
  {
    // 0x04000101
    int value__;
    // 0x04000102
    Prop doColor;
    // 0x04000103
    Prop doMask;
    // 0x04000104
    Prop doSpecular;
    // 0x04000105
    Prop doEmission;
    // 0x04000106
    Prop doNone;
  }

  // token 0x0200003F
  private sealed enum MaterialType
  {
    // 0x04000107
    int value__;
    // 0x04000108
    MaterialType unknown;
    // 0x04000109
    MaterialType subsurfaceScattering;
    // 0x0400010A
    MaterialType standard;
    // 0x0400010B
    MaterialType anisotropy;
    // 0x0400010C
    MaterialType iridescence;
    // 0x0400010D
    MaterialType specularColor;
    // 0x0400010E
    MaterialType translucent;
  }

namespace DigitalOpus.MB.Core
{
  // token 0x0200003D
  public class TextureBlenderHDRPLit
  {
    // 0x040000EF
    DigitalOpus.MB.Core.TextureBlenderMaterialPropertyCacheHelper sourceMaterialPropertyCache;
    // 0x040000F0
    MaterialType m_materialType;
    // 0x040000F1
    UnityEngine.Color m_tintColor;
    // 0x040000F2
    bool m_hasMaskMap;
    // 0x040000F3
    float m_smoothness;
    // 0x040000F4
    float m_metallic;
    // 0x040000F5
    bool m_hasSpecMap;
    // 0x040000F6
    UnityEngine.Color m_specularColor;
    // 0x040000F7
    UnityEngine.Color m_emissiveColor;
    // 0x040000F8
    Prop propertyToDo;
    // 0x040000F9
    UnityEngine.Color m_generatingTintedAtlaColor;
    // 0x040000FA
    UnityEngine.Color m_generatingTintedAtlaSpecular;
    // 0x040000FB
    UnityEngine.Color m_generatingTintedAtlaEmission;
    // 0x040000FC
    UnityEngine.Color m_notGeneratingAtlasDefaultColor;
    // 0x040000FD
    float m_notGeneratingAtlasDefaultMetallic;
    // 0x040000FE
    float m_notGeneratingAtlasDefaultSmoothness;
    // 0x040000FF
    UnityEngine.Color m_notGeneratingAtlasDefaultSpecular;
    // 0x04000100
    UnityEngine.Color m_notGeneratingAtlasDefaultEmissiveColor;
    // 0x0600014B  slot 4  RVA 0x04584844
    public virtual sealed bool DoesShaderNameMatch(string shaderName);
    // 0x0600014C  slot 65535  RVA 0x0458489C
    private MaterialType _MapFloatToMaterialType(float materialType);
    // 0x0600014D  slot 65535  RVA 0x04584910
    private float _MapMaterialTypeToFloat(MaterialType materialType);
    // 0x0600014E  slot 5  RVA 0x04584940
    public virtual sealed void OnBeforeTintTexture(UnityEngine.Material sourceMat, string shaderTexturePropertyName);
    // 0x0600014F  slot 6  RVA 0x04584E6C
    public virtual sealed UnityEngine.Color OnBlendTexturePixel(string propertyToDoshaderPropertyName, UnityEngine.Color pixelColor);
    // 0x06000150  slot 7  RVA 0x04584F54
    public virtual sealed bool NonTexturePropertiesAreEqual(UnityEngine.Material a, UnityEngine.Material b);
    // 0x06000151  slot 8  RVA 0x045851AC
    public virtual sealed void SetNonTexturePropertyValuesOnResultMaterial(UnityEngine.Material resultMaterial);
    // 0x06000152  slot 9  RVA 0x045858A8
    public virtual sealed UnityEngine.Color GetColorIfNoTexture(UnityEngine.Material mat, DigitalOpus.MB.Core.ShaderTextureProperty texPropertyName);
    // 0x06000153  slot 65535  RVA 0x04585FA0
    public void .ctor();
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x02000040
  public class TextureBlenderLegacyBumpDiffuse
  {
    // 0x0400010F
    bool doColor;
    // 0x04000110
    UnityEngine.Color m_tintColor;
    // 0x04000111
    UnityEngine.Color m_defaultTintColor;
    // 0x06000154  slot 4  RVA 0x045860E8
    public virtual sealed bool DoesShaderNameMatch(string shaderName);
    // 0x06000155  slot 5  RVA 0x04586178
    public virtual sealed void OnBeforeTintTexture(UnityEngine.Material sourceMat, string shaderTexturePropertyName);
    // 0x06000156  slot 6  RVA 0x04586228
    public virtual sealed UnityEngine.Color OnBlendTexturePixel(string propertyToDoshaderPropertyName, UnityEngine.Color pixelColor);
    // 0x06000157  slot 7  RVA 0x04586284
    public virtual sealed bool NonTexturePropertiesAreEqual(UnityEngine.Material a, UnityEngine.Material b);
    // 0x06000158  slot 8  RVA 0x045862EC
    public virtual sealed void SetNonTexturePropertyValuesOnResultMaterial(UnityEngine.Material resultMaterial);
    // 0x06000159  slot 9  RVA 0x0458634C
    public virtual sealed UnityEngine.Color GetColorIfNoTexture(UnityEngine.Material m, DigitalOpus.MB.Core.ShaderTextureProperty texPropertyName);
    // 0x0600015A  slot 65535  RVA 0x04586440
    public void .ctor();
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x02000041
  public class TextureBlenderLegacyDiffuse
  {
    // 0x04000112
    bool doColor;
    // 0x04000113
    UnityEngine.Color m_tintColor;
    // 0x04000114
    UnityEngine.Color m_defaultTintColor;
    // 0x0600015B  slot 4  RVA 0x04586474
    public virtual sealed bool DoesShaderNameMatch(string shaderName);
    // 0x0600015C  slot 5  RVA 0x04586504
    public virtual sealed void OnBeforeTintTexture(UnityEngine.Material sourceMat, string shaderTexturePropertyName);
    // 0x0600015D  slot 6  RVA 0x045865B4
    public virtual sealed UnityEngine.Color OnBlendTexturePixel(string propertyToDoshaderPropertyName, UnityEngine.Color pixelColor);
    // 0x0600015E  slot 7  RVA 0x04586610
    public virtual sealed bool NonTexturePropertiesAreEqual(UnityEngine.Material a, UnityEngine.Material b);
    // 0x0600015F  slot 8  RVA 0x04586678
    public virtual sealed void SetNonTexturePropertyValuesOnResultMaterial(UnityEngine.Material resultMaterial);
    // 0x06000160  slot 9  RVA 0x045866D8
    public virtual sealed UnityEngine.Color GetColorIfNoTexture(UnityEngine.Material m, DigitalOpus.MB.Core.ShaderTextureProperty texPropertyName);
    // 0x06000161  slot 65535  RVA 0x045867F8
    public void .ctor();
  }
}

  // token 0x02000043
  private sealed struct MaterialPropertyPair
  {
    // 0x04000116
    UnityEngine.Material material;
    // 0x04000117
    string property;
    // 0x06000166  slot 65535  RVA 0x0480BD8C
    public void .ctor(UnityEngine.Material m, string prop);
    // 0x06000167  slot 0  RVA 0x0480BD94
    public virtual bool Equals(object obj);
    // 0x06000168  slot 2  RVA 0x0480BE44
    public virtual int GetHashCode();
  }

namespace DigitalOpus.MB.Core
{
  // token 0x02000042
  public class TextureBlenderMaterialPropertyCacheHelper
  {
    // 0x04000115
    System.Collections.Generic.Dictionary<MaterialPropertyPair, object> nonTexturePropertyValuesForSourceMaterials;
    // 0x06000162  slot 65535  RVA 0x0458682C
    private bool AllNonTexturePropertyValuesAreEqual(string prop);
    // 0x06000163  slot 65535  RVA 0x04585F00
    public void CacheMaterialProperty(UnityEngine.Material m, string property, object value);
    // 0x06000164  slot 65535  RVA 0x045856DC
    public object GetValueIfAllSourceAreTheSameOrDefault(string property, object defaultValue);
    // 0x06000165  slot 65535  RVA 0x04586070
    public void .ctor();
  }
}

  // token 0x02000045
  private sealed enum Prop
  {
    // 0x04000130
    int value__;
    // 0x04000131
    Prop doColor;
    // 0x04000132
    Prop doMetallic;
    // 0x04000133
    Prop doEmission;
    // 0x04000134
    Prop doBump;
    // 0x04000135
    Prop doNone;
  }

namespace DigitalOpus.MB.Core
{
  // token 0x02000044
  public class TextureBlenderStandardMetallic
  {
    // 0x04000118
    UnityEngine.Color NeutralNormalMap;
    // 0x04000119
    DigitalOpus.MB.Core.TextureBlenderMaterialPropertyCacheHelper sourceMaterialPropertyCache;
    // 0x0400011A
    UnityEngine.Color m_tintColor;
    // 0x0400011B
    bool m_doScaleAlphaCutoff;
    // 0x0400011C
    float m_alphaCutoff;
    // 0x0400011D
    float m_glossiness;
    // 0x0400011E
    float m_glossMapScale;
    // 0x0400011F
    float m_metallic;
    // 0x04000120
    bool m_hasMetallicGlossMap;
    // 0x04000121
    float m_bumpScale;
    // 0x04000122
    bool m_shaderDoesEmission;
    // 0x04000123
    UnityEngine.Color m_emissionColor;
    // 0x04000124
    Prop propertyToDo;
    // 0x04000125
    UnityEngine.Color m_generatingTintedAtlasColor;
    // 0x04000126
    float m_generatingTintedAtlasMetallic;
    // 0x04000127
    float m_generatingTintedAtlasGlossiness;
    // 0x04000128
    float m_generatingTintedAtlasGlossMapScale;
    // 0x04000129
    float m_generatingTintedAtlasBumpScale;
    // 0x0400012A
    UnityEngine.Color m_generatingTintedAtlasEmission;
    // 0x0400012B
    float m_generatedAlphaCutoff;
    // 0x0400012C
    UnityEngine.Color m_notGeneratingAtlasDefaultColor;
    // 0x0400012D
    float m_notGeneratingAtlasDefaultMetallic;
    // 0x0400012E
    float m_notGeneratingAtlasDefaultGlossiness;
    // 0x0400012F
    UnityEngine.Color m_notGeneratingAtlasDefaultEmisionColor;
    // 0x06000169  slot 4  RVA 0x04586A50
    public virtual sealed bool DoesShaderNameMatch(string shaderName);
    // 0x0600016A  slot 5  RVA 0x04586AE0
    public virtual sealed void OnBeforeTintTexture(UnityEngine.Material sourceMat, string shaderTexturePropertyName);
    // 0x0600016B  slot 6  RVA 0x04586F0C
    public virtual sealed UnityEngine.Color OnBlendTexturePixel(string propertyToDoshaderPropertyName, UnityEngine.Color pixelColor);
    // 0x0600016C  slot 7  RVA 0x04587100
    public virtual sealed bool NonTexturePropertiesAreEqual(UnityEngine.Material a, UnityEngine.Material b);
    // 0x0600016D  slot 8  RVA 0x04587470
    public virtual sealed void SetNonTexturePropertyValuesOnResultMaterial(UnityEngine.Material resultMaterial);
    // 0x0600016E  slot 9  RVA 0x045879A0
    public virtual sealed UnityEngine.Color GetColorIfNoTexture(UnityEngine.Material mat, DigitalOpus.MB.Core.ShaderTextureProperty texPropertyName);
    // 0x0600016F  slot 65535  RVA 0x04588068
    public void .ctor();
    // 0x06000170  slot 65535  RVA 0x04588128
    private static void .cctor();
  }
}

  // token 0x02000047
  private sealed enum Prop
  {
    // 0x0400014A
    int value__;
    // 0x0400014B
    Prop doColor;
    // 0x0400014C
    Prop doMetallic;
    // 0x0400014D
    Prop doRoughness;
    // 0x0400014E
    Prop doEmission;
    // 0x0400014F
    Prop doBump;
    // 0x04000150
    Prop doNone;
  }

namespace DigitalOpus.MB.Core
{
  // token 0x02000046
  public class TextureBlenderStandardMetallicRoughness
  {
    // 0x04000136
    UnityEngine.Color NeutralNormalMap;
    // 0x04000137
    DigitalOpus.MB.Core.TextureBlenderMaterialPropertyCacheHelper sourceMaterialPropertyCache;
    // 0x04000138
    UnityEngine.Color m_tintColor;
    // 0x04000139
    float m_roughness;
    // 0x0400013A
    float m_metallic;
    // 0x0400013B
    bool m_hasMetallicGlossMap;
    // 0x0400013C
    bool m_hasSpecGlossMap;
    // 0x0400013D
    float m_bumpScale;
    // 0x0400013E
    bool m_shaderDoesEmission;
    // 0x0400013F
    UnityEngine.Color m_emissionColor;
    // 0x04000140
    Prop propertyToDo;
    // 0x04000141
    UnityEngine.Color m_generatingTintedAtlasColor;
    // 0x04000142
    float m_generatingTintedAtlasMetallic;
    // 0x04000143
    float m_generatingTintedAtlasRoughness;
    // 0x04000144
    float m_generatingTintedAtlasBumpScale;
    // 0x04000145
    UnityEngine.Color m_generatingTintedAtlasEmission;
    // 0x04000146
    UnityEngine.Color m_notGeneratingAtlasDefaultColor;
    // 0x04000147
    float m_notGeneratingAtlasDefaultMetallic;
    // 0x04000148
    float m_notGeneratingAtlasDefaultGlossiness;
    // 0x04000149
    UnityEngine.Color m_notGeneratingAtlasDefaultEmisionColor;
    // 0x06000171  slot 4  RVA 0x0458819C
    public virtual sealed bool DoesShaderNameMatch(string shaderName);
    // 0x06000172  slot 5  RVA 0x045881F4
    public virtual sealed void OnBeforeTintTexture(UnityEngine.Material sourceMat, string shaderTexturePropertyName);
    // 0x06000173  slot 6  RVA 0x045885C0
    public virtual sealed UnityEngine.Color OnBlendTexturePixel(string propertyToDoshaderPropertyName, UnityEngine.Color pixelColor);
    // 0x06000174  slot 7  RVA 0x04588740
    public virtual sealed bool NonTexturePropertiesAreEqual(UnityEngine.Material a, UnityEngine.Material b);
    // 0x06000175  slot 8  RVA 0x04588AE0
    public virtual sealed void SetNonTexturePropertyValuesOnResultMaterial(UnityEngine.Material resultMaterial);
    // 0x06000176  slot 9  RVA 0x04588FC8
    public virtual sealed UnityEngine.Color GetColorIfNoTexture(UnityEngine.Material mat, DigitalOpus.MB.Core.ShaderTextureProperty texPropertyName);
    // 0x06000177  slot 65535  RVA 0x045897A0
    public void .ctor();
    // 0x06000178  slot 65535  RVA 0x0458985C
    private static void .cctor();
  }
}

  // token 0x02000049
  private sealed enum Prop
  {
    // 0x04000169
    int value__;
    // 0x0400016A
    Prop doColor;
    // 0x0400016B
    Prop doSpecular;
    // 0x0400016C
    Prop doEmission;
    // 0x0400016D
    Prop doBump;
    // 0x0400016E
    Prop doNone;
  }

namespace DigitalOpus.MB.Core
{
  // token 0x02000048
  public class TextureBlenderStandardSpecular
  {
    // 0x04000151
    UnityEngine.Color NeutralNormalMap;
    // 0x04000152
    DigitalOpus.MB.Core.TextureBlenderMaterialPropertyCacheHelper sourceMaterialPropertyCache;
    // 0x04000153
    UnityEngine.Color m_tintColor;
    // 0x04000154
    bool m_doScaleAlphaCutoff;
    // 0x04000155
    float m_alphaCutoff;
    // 0x04000156
    float m_glossiness;
    // 0x04000157
    float m_SpecGlossMapScale;
    // 0x04000158
    UnityEngine.Color m_specColor;
    // 0x04000159
    bool m_hasSpecGlossMap;
    // 0x0400015A
    float m_bumpScale;
    // 0x0400015B
    bool m_shaderDoesEmission;
    // 0x0400015C
    UnityEngine.Color m_emissionColor;
    // 0x0400015D
    Prop propertyToDo;
    // 0x0400015E
    UnityEngine.Color m_generatingTintedAtlaColor;
    // 0x0400015F
    UnityEngine.Color m_generatingTintedAtlaSpecular;
    // 0x04000160
    float m_generatingTintedAtlaGlossiness;
    // 0x04000161
    float m_generatingTintedAtlaSpecGlossMapScale;
    // 0x04000162
    float m_generatingTintedAtlaBumpScale;
    // 0x04000163
    UnityEngine.Color m_generatingTintedAtlaEmission;
    // 0x04000164
    float m_generatedAlphaCutoff;
    // 0x04000165
    UnityEngine.Color m_notGeneratingAtlasDefaultColor;
    // 0x04000166
    UnityEngine.Color m_notGeneratingAtlasDefaultSpecularColor;
    // 0x04000167
    float m_notGeneratingAtlasDefaultGlossiness;
    // 0x04000168
    UnityEngine.Color m_notGeneratingAtlasDefaultEmisionColor;
    // 0x06000179  slot 4  RVA 0x045898D0
    public virtual sealed bool DoesShaderNameMatch(string shaderName);
    // 0x0600017A  slot 5  RVA 0x04589928
    public virtual sealed void OnBeforeTintTexture(UnityEngine.Material sourceMat, string shaderTexturePropertyName);
    // 0x0600017B  slot 6  RVA 0x04589D88
    public virtual sealed UnityEngine.Color OnBlendTexturePixel(string propertyToDoshaderPropertyName, UnityEngine.Color pixelColor);
    // 0x0600017C  slot 7  RVA 0x04589F78
    public virtual sealed bool NonTexturePropertiesAreEqual(UnityEngine.Material a, UnityEngine.Material b);
    // 0x0600017D  slot 8  RVA 0x0458A318
    public virtual sealed void SetNonTexturePropertyValuesOnResultMaterial(UnityEngine.Material resultMaterial);
    // 0x0600017E  slot 9  RVA 0x0458A854
    public virtual sealed UnityEngine.Color GetColorIfNoTexture(UnityEngine.Material mat, DigitalOpus.MB.Core.ShaderTextureProperty texPropertyName);
    // 0x0600017F  slot 65535  RVA 0x0458AF10
    public void .ctor();
    // 0x06000180  slot 65535  RVA 0x0458B014
    private static void .cctor();
  }
}

  // token 0x0200004B
  private sealed enum Prop
  {
    // 0x0400018D
    int value__;
    // 0x0400018E
    Prop doColor;
    // 0x0400018F
    Prop doSpecular;
    // 0x04000190
    Prop doMetallic;
    // 0x04000191
    Prop doEmission;
    // 0x04000192
    Prop doBump;
    // 0x04000193
    Prop doNone;
  }

  // token 0x0200004C
  private sealed enum WorkflowMode
  {
    // 0x04000194
    int value__;
    // 0x04000195
    WorkflowMode unknown;
    // 0x04000196
    WorkflowMode metallic;
    // 0x04000197
    WorkflowMode specular;
  }

  // token 0x0200004D
  private sealed enum SmoothnessTextureChannel
  {
    // 0x04000198
    int value__;
    // 0x04000199
    SmoothnessTextureChannel unknown;
    // 0x0400019A
    SmoothnessTextureChannel albedo;
    // 0x0400019B
    SmoothnessTextureChannel metallicSpecular;
  }

namespace DigitalOpus.MB.Core
{
  // token 0x0200004A
  public class TextureBlenderURPLit
  {
    // 0x0400016F
    UnityEngine.Color NeutralNormalMap;
    // 0x04000170
    DigitalOpus.MB.Core.TextureBlenderMaterialPropertyCacheHelper sourceMaterialPropertyCache;
    // 0x04000171
    WorkflowMode m_workflowMode;
    // 0x04000172
    SmoothnessTextureChannel m_smoothnessTextureChannel;
    // 0x04000173
    UnityEngine.Color m_tintColor;
    // 0x04000174
    bool m_doScaleAlphaCutoff;
    // 0x04000175
    float m_alphaCutoff;
    // 0x04000176
    float m_smoothness;
    // 0x04000177
    UnityEngine.Color m_specColor;
    // 0x04000178
    bool m_hasSpecGlossMap;
    // 0x04000179
    float m_metallic;
    // 0x0400017A
    bool m_hasMetallicGlossMap;
    // 0x0400017B
    float m_bumpScale;
    // 0x0400017C
    bool m_shaderDoesEmission;
    // 0x0400017D
    UnityEngine.Color m_emissionColor;
    // 0x0400017E
    Prop propertyToDo;
    // 0x0400017F
    UnityEngine.Color m_generatingTintedAtlaColor;
    // 0x04000180
    float m_generatingTintedAtlasMetallic;
    // 0x04000181
    UnityEngine.Color m_generatingTintedAtlaSpecular;
    // 0x04000182
    float m_generatingTintedAtlasMetallic_smoothness;
    // 0x04000183
    float m_generatingTintedAtlasSpecular_somoothness;
    // 0x04000184
    float m_generatingTintedAtlaBumpScale;
    // 0x04000185
    UnityEngine.Color m_generatingTintedAtlaEmission;
    // 0x04000186
    float m_generatedAlphaCutoff;
    // 0x04000187
    UnityEngine.Color m_notGeneratingAtlasDefaultColor;
    // 0x04000188
    float m_notGeneratingAtlasDefaultMetallic;
    // 0x04000189
    float m_notGeneratingAtlasDefaultSmoothness_MetallicWorkflow;
    // 0x0400018A
    float m_notGeneratingAtlasDefaultSmoothness_SpecularWorkflow;
    // 0x0400018B
    UnityEngine.Color m_notGeneratingAtlasDefaultSpecularColor;
    // 0x0400018C
    UnityEngine.Color m_notGeneratingAtlasDefaultEmisionColor;
    // 0x06000181  slot 4  RVA 0x0458B088
    public virtual sealed bool DoesShaderNameMatch(string shaderName);
    // 0x06000182  slot 65535  RVA 0x0458B140
    private WorkflowMode _MapFloatToWorkflowMode(float workflowMode);
    // 0x06000183  slot 65535  RVA 0x0458B150
    private float _MapWorkflowModeToFloat(WorkflowMode workflowMode);
    // 0x06000184  slot 65535  RVA 0x0458B164
    private SmoothnessTextureChannel _MapFloatToTextureChannel(float texChannel);
    // 0x06000185  slot 65535  RVA 0x0458B174
    private float _MapTextureChannelToFloat(SmoothnessTextureChannel workflowMode);
    // 0x06000186  slot 5  RVA 0x0458B188
    public virtual sealed void OnBeforeTintTexture(UnityEngine.Material sourceMat, string shaderTexturePropertyName);
    // 0x06000187  slot 6  RVA 0x0458B87C
    public virtual sealed UnityEngine.Color OnBlendTexturePixel(string propertyToDoshaderPropertyName, UnityEngine.Color pixelColor);
    // 0x06000188  slot 7  RVA 0x0458BA84
    public virtual sealed bool NonTexturePropertiesAreEqual(UnityEngine.Material a, UnityEngine.Material b);
    // 0x06000189  slot 8  RVA 0x0458BFAC
    public virtual sealed void SetNonTexturePropertyValuesOnResultMaterial(UnityEngine.Material resultMaterial);
    // 0x0600018A  slot 9  RVA 0x0458C654
    public virtual sealed UnityEngine.Color GetColorIfNoTexture(UnityEngine.Material mat, DigitalOpus.MB.Core.ShaderTextureProperty texPropertyName);
    // 0x0600018B  slot 65535  RVA 0x0458CDC0
    public void .ctor();
    // 0x0600018C  slot 65535  RVA 0x0458CEC4
    private static void .cctor();
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x0200004E
  public sealed class ProgressUpdateDelegate : System.MulticastDelegate
  {
    // 0x0600018D  slot 65535  RVA 0x04582D0C
    public void .ctor(object object, System.IntPtr method);
    // 0x0600018E  slot 13  RVA 0x04582D6C
    public virtual void Invoke(string msg, float progress);
    // 0x0600018F  slot 14  RVA 0x04583100
    public virtual System.IAsyncResult BeginInvoke(string msg, float progress, System.AsyncCallback callback, object object);
    // 0x06000190  slot 15  RVA 0x04583198
    public virtual void EndInvoke(System.IAsyncResult result);
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x0200004F
  public sealed class ProgressUpdateCancelableDelegate : System.MulticastDelegate
  {
    // 0x06000191  slot 65535  RVA 0x04582848
    public void .ctor(object object, System.IntPtr method);
    // 0x06000192  slot 13  RVA 0x045828A8
    public virtual bool Invoke(string msg, float progress);
    // 0x06000193  slot 14  RVA 0x04582C48
    public virtual System.IAsyncResult BeginInvoke(string msg, float progress, System.AsyncCallback callback, object object);
    // 0x06000194  slot 15  RVA 0x04582CE0
    public virtual bool EndInvoke(System.IAsyncResult result);
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x02000050
  public sealed enum MB_ObjsToCombineTypes
  {
    // 0x0400019C
    int value__;
    // 0x0400019D
    DigitalOpus.MB.Core.MB_ObjsToCombineTypes prefabOnly;
    // 0x0400019E
    DigitalOpus.MB.Core.MB_ObjsToCombineTypes sceneObjOnly;
    // 0x0400019F
    DigitalOpus.MB.Core.MB_ObjsToCombineTypes dontCare;
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x02000051
  public sealed enum MB_OutputOptions
  {
    // 0x040001A0
    int value__;
    // 0x040001A1
    DigitalOpus.MB.Core.MB_OutputOptions bakeIntoPrefab;
    // 0x040001A2
    DigitalOpus.MB.Core.MB_OutputOptions bakeMeshsInPlace;
    // 0x040001A3
    DigitalOpus.MB.Core.MB_OutputOptions bakeTextureAtlasesOnly;
    // 0x040001A4
    DigitalOpus.MB.Core.MB_OutputOptions bakeIntoSceneObject;
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x02000052
  public sealed enum MB_RenderType
  {
    // 0x040001A5
    int value__;
    // 0x040001A6
    DigitalOpus.MB.Core.MB_RenderType meshRenderer;
    // 0x040001A7
    DigitalOpus.MB.Core.MB_RenderType skinnedMeshRenderer;
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x02000053
  public sealed enum MB2_OutputOptions
  {
    // 0x040001A8
    int value__;
    // 0x040001A9
    DigitalOpus.MB.Core.MB2_OutputOptions bakeIntoSceneObject;
    // 0x040001AA
    DigitalOpus.MB.Core.MB2_OutputOptions bakeMeshAssetsInPlace;
    // 0x040001AB
    DigitalOpus.MB.Core.MB2_OutputOptions bakeIntoPrefab;
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x02000054
  public sealed enum MB2_LightmapOptions
  {
    // 0x040001AC
    int value__;
    // 0x040001AD
    DigitalOpus.MB.Core.MB2_LightmapOptions preserve_current_lightmapping;
    // 0x040001AE
    DigitalOpus.MB.Core.MB2_LightmapOptions ignore_UV2;
    // 0x040001AF
    DigitalOpus.MB.Core.MB2_LightmapOptions copy_UV2_unchanged;
    // 0x040001B0
    DigitalOpus.MB.Core.MB2_LightmapOptions generate_new_UV2_layout;
    // 0x040001B1
    DigitalOpus.MB.Core.MB2_LightmapOptions copy_UV2_unchanged_to_separate_rects;
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x02000055
  public sealed enum MB2_PackingAlgorithmEnum
  {
    // 0x040001B2
    int value__;
    // 0x040001B3
    DigitalOpus.MB.Core.MB2_PackingAlgorithmEnum UnitysPackTextures;
    // 0x040001B4
    DigitalOpus.MB.Core.MB2_PackingAlgorithmEnum MeshBakerTexturePacker;
    // 0x040001B5
    DigitalOpus.MB.Core.MB2_PackingAlgorithmEnum MeshBakerTexturePacker_Fast;
    // 0x040001B6
    DigitalOpus.MB.Core.MB2_PackingAlgorithmEnum MeshBakerTexturePacker_Horizontal;
    // 0x040001B7
    DigitalOpus.MB.Core.MB2_PackingAlgorithmEnum MeshBakerTexturePacker_Vertical;
    // 0x040001B8
    DigitalOpus.MB.Core.MB2_PackingAlgorithmEnum MeshBakerTexturePaker_Fast_V2_Beta;
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x02000056
  public sealed enum MB_TextureTilingTreatment
  {
    // 0x040001B9
    int value__;
    // 0x040001BA
    DigitalOpus.MB.Core.MB_TextureTilingTreatment none;
    // 0x040001BB
    DigitalOpus.MB.Core.MB_TextureTilingTreatment considerUVs;
    // 0x040001BC
    DigitalOpus.MB.Core.MB_TextureTilingTreatment edgeToEdgeX;
    // 0x040001BD
    DigitalOpus.MB.Core.MB_TextureTilingTreatment edgeToEdgeY;
    // 0x040001BE
    DigitalOpus.MB.Core.MB_TextureTilingTreatment edgeToEdgeXY;
    // 0x040001BF
    DigitalOpus.MB.Core.MB_TextureTilingTreatment unknown;
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x02000057
  public sealed enum MB2_ValidationLevel
  {
    // 0x040001C0
    int value__;
    // 0x040001C1
    DigitalOpus.MB.Core.MB2_ValidationLevel none;
    // 0x040001C2
    DigitalOpus.MB.Core.MB2_ValidationLevel quick;
    // 0x040001C3
    DigitalOpus.MB.Core.MB2_ValidationLevel robust;
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x02000058
  public sealed enum MB_TextureCompressionQuality
  {
    // 0x040001C4
    int value__;
    // 0x040001C5
    DigitalOpus.MB.Core.MB_TextureCompressionQuality fast;
    // 0x040001C6
    DigitalOpus.MB.Core.MB_TextureCompressionQuality normal;
    // 0x040001C7
    DigitalOpus.MB.Core.MB_TextureCompressionQuality best;
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x02000059
  public interface MB2_EditorMethodsInterface
  {
    // 0x06000195  slot 0  no body
    public virtual void Clear();
    // 0x06000196  slot 1  no body
    public virtual void RestoreReadFlagsAndFormats(DigitalOpus.MB.Core.ProgressUpdateDelegate progressInfo);
    // 0x06000197  slot 2  no body
    public virtual void SetReadWriteFlag(UnityEngine.Texture2D tx, bool isReadable, bool addToList);
    // 0x06000198  slot 3  no body
    public virtual void ConvertTextureFormat_DefaultPlatform(UnityEngine.Texture2D tx, UnityEngine.TextureFormat targetFormat, bool isNormalMap);
    // 0x06000199  slot 4  no body
    public virtual void ConvertTextureFormat_PlatformOverride(UnityEngine.Texture2D tx, UnityEngine.TextureFormat targetFormat, DigitalOpus.MB.Core.MB_TextureCompressionQuality compressionQuality, bool isNormalMap);
    // 0x0600019A  slot 5  no body
    public virtual void SaveTextureArrayToAssetDatabase(UnityEngine.Texture2DArray atlas, UnityEngine.TextureFormat foramt, string texPropertyName, int atlasNum, UnityEngine.Material resMat);
    // 0x0600019B  slot 6  no body
    public virtual void SaveAtlasToAssetDatabase(UnityEngine.Texture2D atlas, DigitalOpus.MB.Core.ShaderTextureProperty texPropertyName, int atlasNum, bool doAnySrcMatsHaveProperty, UnityEngine.Material resMat);
    // 0x0600019C  slot 7  no body
    public virtual bool IsNormalMap(UnityEngine.Texture2D tx);
    // 0x0600019D  slot 8  no body
    public virtual string GetPlatformString();
    // 0x0600019E  slot 9  no body
    public virtual void SetTextureSize(UnityEngine.Texture2D tx, int size);
    // 0x0600019F  slot 10  no body
    public virtual bool IsCompressed(UnityEngine.Texture2D tx);
    // 0x060001A0  slot 11  no body
    public virtual void CheckBuildSettings(long estimatedAtlasSize);
    // 0x060001A1  slot 12  no body
    public virtual bool CheckPrefabTypes(DigitalOpus.MB.Core.MB_ObjsToCombineTypes prefabType, System.Collections.Generic.List<UnityEngine.GameObject> gos);
    // 0x060001A2  slot 13  no body
    public virtual bool ValidateSkinnedMeshes(System.Collections.Generic.List<UnityEngine.GameObject> mom);
    // 0x060001A3  slot 14  no body
    public virtual void CommitChangesToAssets();
    // 0x060001A4  slot 15  no body
    public virtual void OnPreTextureBake();
    // 0x060001A5  slot 16  no body
    public virtual void OnPostTextureBake();
    // 0x060001A6  slot 17  no body
    public virtual void Destroy(UnityEngine.Object o);
    // 0x060001A7  slot 18  no body
    public virtual void DestroyAsset(UnityEngine.Object o);
    // 0x060001A8  slot 19  no body
    public virtual bool IsAnAsset(UnityEngine.Object o);
    // 0x060001A9  slot 20  no body
    public virtual UnityEngine.Texture2D CreateTemporaryAssetCopy(DigitalOpus.MB.Core.ShaderTextureProperty prop, UnityEngine.Texture2D sliceTex, int w, int h, UnityEngine.TextureFormat format, DigitalOpus.MB.Core.MB2_LogLevel logLevel);
    // 0x060001AA  slot 21  no body
    public virtual bool TextureImporterFormatExistsForTextureFormat(UnityEngine.TextureFormat texFormat);
    // 0x060001AB  slot 22  no body
    public virtual bool ConvertTexture2DArray(UnityEngine.Texture2DArray inArray, UnityEngine.Texture2DArray outArray, UnityEngine.TextureFormat outFormat);
    // 0x060001AC  slot 23  no body
    public virtual void GetMaterialPrimaryKeysIfAddressables(MB2_TextureBakeResults textureBakeResults);
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x0200005A
  public sealed enum MB2_LogLevel
  {
    // 0x040001C8
    int value__;
    // 0x040001C9
    DigitalOpus.MB.Core.MB2_LogLevel none;
    // 0x040001CA
    DigitalOpus.MB.Core.MB2_LogLevel error;
    // 0x040001CB
    DigitalOpus.MB.Core.MB2_LogLevel warn;
    // 0x040001CC
    DigitalOpus.MB.Core.MB2_LogLevel info;
    // 0x040001CD
    DigitalOpus.MB.Core.MB2_LogLevel debug;
    // 0x040001CE
    DigitalOpus.MB.Core.MB2_LogLevel trace;
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x0200005B
  public class MB2_Log
  {
    // 0x060001AD  slot 65535  RVA 0x03F42288
    public static void Log(DigitalOpus.MB.Core.MB2_LogLevel l, string msg, DigitalOpus.MB.Core.MB2_LogLevel currentThreshold);
    // 0x060001AE  slot 65535  RVA 0x03F424D0
    public static string Error(string msg, object[] args);
    // 0x060001AF  slot 65535  RVA 0x03F425C0
    public static string Warn(string msg, object[] args);
    // 0x060001B0  slot 65535  RVA 0x03F426B0
    public static string Info(string msg, object[] args);
    // 0x060001B1  slot 65535  RVA 0x03F427A0
    public static string LogDebug(string msg, object[] args);
    // 0x060001B2  slot 65535  RVA 0x03F42890
    public static string Trace(string msg, object[] args);
    // 0x060001B3  slot 65535  RVA 0x03F42980
    public void .ctor();
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x0200005C
  public class ObjectLog
  {
    // 0x040001CF
    int pos;
    // 0x040001D0
    string[] logMessages;
    // 0x060001B4  slot 65535  RVA 0x045824F0
    private void _CacheLogMessage(string msg);
    // 0x060001B5  slot 65535  RVA 0x04582598
    public void .ctor(short bufferSize);
    // 0x060001B6  slot 65535  RVA 0x04582604
    public void Log(DigitalOpus.MB.Core.MB2_LogLevel l, string msg, DigitalOpus.MB.Core.MB2_LogLevel currentThreshold);
    // 0x060001B7  slot 65535  RVA 0x04582640
    public void Error(string msg, object[] args);
    // 0x060001B8  slot 65535  RVA 0x04582674
    public void Warn(string msg, object[] args);
    // 0x060001B9  slot 65535  RVA 0x045826A8
    public void Info(string msg, object[] args);
    // 0x060001BA  slot 65535  RVA 0x045826DC
    public void LogDebug(string msg, object[] args);
    // 0x060001BB  slot 65535  RVA 0x04582710
    public void Trace(string msg, object[] args);
    // 0x060001BC  slot 65535  RVA 0x04582744
    public string Dump();
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x0200005D
  public interface MBVersionInterface
  {
    // 0x060001BD  slot 0  no body
    public virtual string version();
    // 0x060001BE  slot 1  no body
    public virtual int GetMajorVersion();
    // 0x060001BF  slot 2  no body
    public virtual int GetMinorVersion();
    // 0x060001C0  slot 3  no body
    public virtual bool GetActive(UnityEngine.GameObject go);
    // 0x060001C1  slot 4  no body
    public virtual void SetActive(UnityEngine.GameObject go, bool isActive);
    // 0x060001C2  slot 5  no body
    public virtual void SetActiveRecursively(UnityEngine.GameObject go, bool isActive);
    // 0x060001C3  slot 6  no body
    public virtual UnityEngine.Object[] FindSceneObjectsOfType(System.Type t);
    // 0x060001C4  slot 7  no body
    public virtual bool IsRunningAndMeshNotReadWriteable(UnityEngine.Mesh m);
    // 0x060001C5  slot 8  no body
    public virtual UnityEngine.Vector2[] GetMeshUVChannel(int channel, UnityEngine.Mesh m, DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL);
    // 0x060001C6  slot 9  no body
    public virtual void MeshClear(UnityEngine.Mesh m, bool t);
    // 0x060001C7  slot 10  no body
    public virtual void MeshAssignUVChannel(int channel, UnityEngine.Mesh m, UnityEngine.Vector2[] uvs);
    // 0x060001C8  slot 11  no body
    public virtual UnityEngine.Vector4 GetLightmapTilingOffset(UnityEngine.Renderer r);
    // 0x060001C9  slot 12  no body
    public virtual UnityEngine.Transform[] GetBones(UnityEngine.Renderer r, bool isSkinnedMeshWithBones);
    // 0x060001CA  slot 13  no body
    public virtual void OptimizeMesh(UnityEngine.Mesh m);
    // 0x060001CB  slot 14  no body
    public virtual int GetBlendShapeFrameCount(UnityEngine.Mesh m, int shapeIndex);
    // 0x060001CC  slot 15  no body
    public virtual float GetBlendShapeFrameWeight(UnityEngine.Mesh m, int shapeIndex, int frameIndex);
    // 0x060001CD  slot 16  no body
    public virtual void GetBlendShapeFrameVertices(UnityEngine.Mesh m, int shapeIndex, int frameIndex, UnityEngine.Vector3[] vs, UnityEngine.Vector3[] ns, UnityEngine.Vector3[] ts);
    // 0x060001CE  slot 17  no body
    public virtual void ClearBlendShapes(UnityEngine.Mesh m);
    // 0x060001CF  slot 18  no body
    public virtual void AddBlendShapeFrame(UnityEngine.Mesh m, string nm, float wt, UnityEngine.Vector3[] vs, UnityEngine.Vector3[] ns, UnityEngine.Vector3[] ts);
    // 0x060001D0  slot 19  no body
    public virtual int MaxMeshVertexCount();
    // 0x060001D1  slot 20  no body
    public virtual void SetMeshIndexFormatAndClearMesh(UnityEngine.Mesh m, int numVerts, bool vertices, bool justClearTriangles);
    // 0x060001D2  slot 21  no body
    public virtual bool GraphicsUVStartsAtTop();
    // 0x060001D3  slot 22  no body
    public virtual bool IsTextureReadable(UnityEngine.Texture2D tex);
    // 0x060001D4  slot 23  no body
    public virtual bool CollectPropertyNames(System.Collections.Generic.List<DigitalOpus.MB.Core.ShaderTextureProperty> texPropertyNames, DigitalOpus.MB.Core.ShaderTextureProperty[] shaderTexPropertyNames, System.Collections.Generic.List<DigitalOpus.MB.Core.ShaderTextureProperty> _customShaderPropNames, UnityEngine.Material resultMaterial, DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL);
    // 0x060001D5  slot 24  no body
    public virtual void DoSpecialRenderPipeline_TexturePackerFastSetup(UnityEngine.GameObject cameraGameObject);
    // 0x060001D6  slot 25  no body
    public virtual UnityEngine.ColorSpace GetProjectColorSpace();
    // 0x060001D7  slot 26  no body
    public virtual PipelineType DetectPipeline();
    // 0x060001D8  slot 27  no body
    public virtual string UnescapeURL(string url);
    // 0x060001D9  slot 28  no body
    public virtual System.Collections.IEnumerator FindRuntimeMaterialsFromAddresses(MB2_TextureBakeResults textureBakeResult, CoroutineResult isComplete);
    // 0x060001DA  slot 29  no body
    public virtual bool IsAssetInProject(UnityEngine.Object target);
  }
}

  // token 0x0200005F
  public sealed enum PipelineType
  {
    // 0x040001D3
    int value__;
    // 0x040001D4
    PipelineType Unsupported;
    // 0x040001D5
    PipelineType Default;
    // 0x040001D6
    PipelineType URP;
    // 0x040001D7
    PipelineType HDRP;
  }

  // token 0x02000060
  private sealed class <FindRuntimeMaterialsFromAddresses>d__34
  {
    // 0x040001D8
    int <>1__state;
    // 0x040001D9
    object <>2__current;
    // 0x040001DA
    MB2_TextureBakeResults textureBakeResult;
    // 0x040001DB
    CoroutineResult isComplete;
    // 0x060001FC  slot 65535  RVA 0x04809044
    public void .ctor(int <>1__state);
    // 0x060001FD  slot 5  RVA 0x04809070
    private virtual sealed void System.IDisposable.Dispose();
    // 0x060001FE  slot 6  RVA 0x04809074
    private virtual sealed bool MoveNext();
    // 0x060001FF  slot 4  RVA 0x048091B0
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x06000200  slot 8  RVA 0x048091B8
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000201  slot 7  RVA 0x048091F8
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x1700002D
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x1700002E
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace DigitalOpus.MB.Core
{
  // token 0x0200005E
  public class MBVersion
  {
    // 0x040001D1
    string MB_USING_HDRP;
    // 0x040001D2
    DigitalOpus.MB.Core.MBVersionInterface _MBVersion;
    // 0x060001DB  slot 65535  RVA 0x03CE0B0C
    private static DigitalOpus.MB.Core.MBVersionInterface _CreateMBVersionConcrete();
    // 0x060001DC  slot 65535  RVA 0x03CE0BC8
    public static string version();
    // 0x060001DD  slot 65535  RVA 0x03CE0CAC
    public static int GetMajorVersion();
    // 0x060001DE  slot 65535  RVA 0x03CE0D94
    public static int GetMinorVersion();
    // 0x060001DF  slot 65535  RVA 0x03CE0E7C
    public static bool GetActive(UnityEngine.GameObject go);
    // 0x060001E0  slot 65535  RVA 0x03CE0F74
    public static void SetActive(UnityEngine.GameObject go, bool isActive);
    // 0x060001E1  slot 65535  RVA 0x03CE1074
    public static void SetActiveRecursively(UnityEngine.GameObject go, bool isActive);
    // 0x060001E2  slot 65535  RVA 0x03CE1174
    public static UnityEngine.Object[] FindSceneObjectsOfType(System.Type t);
    // 0x060001E3  slot 65535  RVA 0x03CE126C
    public static bool IsRunningAndMeshNotReadWriteable(UnityEngine.Mesh m);
    // 0x060001E4  slot 65535  RVA 0x03CE1364
    public static UnityEngine.Vector2[] GetMeshChannel(int channel, UnityEngine.Mesh m, DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL);
    // 0x060001E5  slot 65535  RVA 0x03CE1474
    public static void MeshClear(UnityEngine.Mesh m, bool t);
    // 0x060001E6  slot 65535  RVA 0x03CE1574
    public static void MeshAssignUVChannel(int channel, UnityEngine.Mesh m, UnityEngine.Vector2[] uvs);
    // 0x060001E7  slot 65535  RVA 0x03CE1684
    public static UnityEngine.Vector4 GetLightmapTilingOffset(UnityEngine.Renderer r);
    // 0x060001E8  slot 65535  RVA 0x03CE177C
    public static UnityEngine.Transform[] GetBones(UnityEngine.Renderer r, bool isSkinnedMeshWithBones);
    // 0x060001E9  slot 65535  RVA 0x03CE187C
    public static void OptimizeMesh(UnityEngine.Mesh m);
    // 0x060001EA  slot 65535  RVA 0x03CE1974
    public static int GetBlendShapeFrameCount(UnityEngine.Mesh m, int shapeIndex);
    // 0x060001EB  slot 65535  RVA 0x03CE1A74
    public static float GetBlendShapeFrameWeight(UnityEngine.Mesh m, int shapeIndex, int frameIndex);
    // 0x060001EC  slot 65535  RVA 0x03CE1B84
    public static void GetBlendShapeFrameVertices(UnityEngine.Mesh m, int shapeIndex, int frameIndex, UnityEngine.Vector3[] vs, UnityEngine.Vector3[] ns, UnityEngine.Vector3[] ts);
    // 0x060001ED  slot 65535  RVA 0x03CE1CB4
    public static void ClearBlendShapes(UnityEngine.Mesh m);
    // 0x060001EE  slot 65535  RVA 0x03CE1DAC
    public static void AddBlendShapeFrame(UnityEngine.Mesh m, string nm, float wt, UnityEngine.Vector3[] vs, UnityEngine.Vector3[] ns, UnityEngine.Vector3[] ts);
    // 0x060001EF  slot 65535  RVA 0x03CE1EE4
    public static int MaxMeshVertexCount();
    // 0x060001F0  slot 65535  RVA 0x03CE1FCC
    public static void SetMeshIndexFormatAndClearMesh(UnityEngine.Mesh m, int numVerts, bool vertices, bool justClearTriangles);
    // 0x060001F1  slot 65535  RVA 0x03CE20E4
    public static bool GraphicsUVStartsAtTop();
    // 0x060001F2  slot 65535  RVA 0x03CE21CC
    public static bool IsTextureReadable(UnityEngine.Texture2D tex);
    // 0x060001F3  slot 65535  RVA 0x03CDCCB4
    public static void CollectPropertyNames(System.Collections.Generic.List<DigitalOpus.MB.Core.ShaderTextureProperty> texPropertyNames, DigitalOpus.MB.Core.ShaderTextureProperty[] shaderTexPropertyNames, System.Collections.Generic.List<DigitalOpus.MB.Core.ShaderTextureProperty> _customShaderPropNames, UnityEngine.Material resultMaterial, DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL);
    // 0x060001F4  slot 65535  RVA 0x03CE22C4
    internal static void DoSpecialRenderPipeline_TexturePackerFastSetup(UnityEngine.GameObject cameraGameObject);
    // 0x060001F5  slot 65535  RVA 0x03CE23BC
    public static UnityEngine.ColorSpace GetProjectColorSpace();
    // 0x060001F6  slot 65535  RVA 0x03CE24A4
    public static PipelineType DetectPipeline();
    // 0x060001F7  slot 65535  RVA 0x03CE258C
    public static string UnescapeURL(string url);
    // 0x060001F8  slot 65535  RVA 0x03CE2684
    public static bool IsAssetInProject(UnityEngine.Object target);
    // 0x060001F9  slot 65535  RVA 0x03CE277C
    public static bool IsUsingAddressables();
    // 0x060001FA  slot 65535  RVA 0x03CE28D0
    internal static System.Collections.IEnumerator FindRuntimeMaterialsFromAddresses(MB2_TextureBakeResults textureBakeResult, CoroutineResult isComplete);
    // 0x060001FB  slot 65535  RVA 0x03CE2948
    public void .ctor();
  }
}

  // token 0x02000062
  public class ClusterNode
  {
    // 0x040001E0
    item_s leaf;
    // 0x040001E1
    ClusterNode cha;
    // 0x040001E2
    ClusterNode chb;
    // 0x040001E3
    int height;
    // 0x040001E4
    float distToMergedCentroid;
    // 0x040001E5
    UnityEngine.Vector3 centroid;
    // 0x040001E6
    int[] leafs;
    // 0x040001E7
    int idx;
    // 0x040001E8
    bool isUnclustered;
    // 0x0600020C  slot 65535  RVA 0x0458D978
    public void .ctor(item_s ii, int index);
    // 0x0600020D  slot 65535  RVA 0x0458DA30
    public void .ctor(ClusterNode a, ClusterNode b, int index, int h, float dist, ClusterNode[] clusters);
  }

  // token 0x02000063
  public class item_s
  {
    // 0x040001E9
    UnityEngine.GameObject go;
    // 0x040001EA
    UnityEngine.Vector3 coord;
    // 0x0600020E  slot 65535  RVA 0x0458DBD8
    public void .ctor();
  }

  // token 0x02000064
  public class ClusterDistance
  {
    // 0x040001EB
    ClusterNode a;
    // 0x040001EC
    ClusterNode b;
    // 0x0600020F  slot 65535  RVA 0x0458D940
    public void .ctor(ClusterNode aa, ClusterNode bb);
  }

namespace DigitalOpus.MB.Core
{
  // token 0x02000061
  public class MB3_AgglomerativeClustering
  {
    // 0x040001DC
    System.Collections.Generic.List<item_s> items;
    // 0x040001DD
    ClusterNode[] clusters;
    // 0x040001DE
    bool wasCanceled;
    // 0x040001DF
    int MAX_PRIORITY_Q_SIZE;
    // 0x06000202  slot 65535  RVA 0x03F4BC74
    private float euclidean_distance(UnityEngine.Vector3 a, UnityEngine.Vector3 b);
    // 0x06000203  slot 65535  RVA 0x03F4BC7C
    public bool agglomerate(DigitalOpus.MB.Core.ProgressUpdateCancelableDelegate progFunc);
    // 0x06000204  slot 65535  RVA 0x03F4CC7C
    private float _RefillPriorityQWithSome(DigitalOpus.MB.Core.PriorityQueue<float, ClusterDistance> pq, System.Collections.Generic.List<ClusterNode> unclustered, ClusterNode[] clusters, DigitalOpus.MB.Core.ProgressUpdateCancelableDelegate progFunc);
    // 0x06000205  slot 65535  RVA 0x03F4D0F4
    public int TestRun(System.Collections.Generic.List<UnityEngine.GameObject> gos);
    // 0x06000206  slot 65535  RVA 0x03F4D2A8
    public static void Main();
    // 0x06000207  slot 65535  no body
    public static T NthSmallestElement(System.Collections.Generic.List<T> array, int n);
    // 0x06000208  slot 65535  no body
    private static System.Collections.Generic.List<T> QuickSelectSmallest(System.Collections.Generic.List<T> input, int n);
    // 0x06000209  slot 65535  no body
    private static int QuickSelectPartition(System.Collections.Generic.List<T> array, int startIndex, int endIndex, int pivotIndex);
    // 0x0600020A  slot 65535  no body
    private static void Swap(System.Collections.Generic.List<T> array, int index1, int index2);
    // 0x0600020B  slot 65535  RVA 0x03F4D424
    public void .ctor();
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x02000065
  public class MB3_CopyBoneWeights
  {
    // 0x06000210  slot 65535  RVA 0x03F4DF84
    public static void CopyBoneWeightsFromSeamMeshToOtherMeshes(float radius, UnityEngine.Mesh seamMesh, UnityEngine.Mesh[] targetMeshes, UnityEngine.Transform[][] newBonesForSMRs, UnityEngine.Transform[] seamMeshBones, UnityEngine.Transform[][] targMeshBones);
    // 0x06000211  slot 65535  RVA 0x03F4F270
    private static void RemapBoneWeightIndexes(string nm, UnityEngine.BoneWeight seamMeshBw, int[] map_seamMeshIdx2targMeshIdx, UnityEngine.Transform[] targBones, System.Collections.Generic.Dictionary<int, int> extraBones, UnityEngine.Transform[] seamBones);
    // 0x06000212  slot 65535  RVA 0x03F4F57C
    public void .ctor();
  }
}

  // token 0x02000067
  private class DataPoint
  {
    // 0x040001F0
    UnityEngine.Vector3 center;
    // 0x040001F1
    UnityEngine.GameObject gameObject;
    // 0x040001F2
    int Cluster;
    // 0x0600021C  slot 65535  RVA 0x0458F210
    public void .ctor(UnityEngine.GameObject go);
  }

namespace DigitalOpus.MB.Core
{
  // token 0x02000066
  public class MB3_KMeansClustering
  {
    // 0x040001ED
    System.Collections.Generic.List<DataPoint> _normalizedDataToCluster;
    // 0x040001EE
    UnityEngine.Vector3[] _clusters;
    // 0x040001EF
    int _numberOfClusters;
    // 0x06000213  slot 65535  RVA 0x03F4F950
    public void .ctor(System.Collections.Generic.List<UnityEngine.GameObject> gos, int numClusters);
    // 0x06000214  slot 65535  RVA 0x03F4FCA0
    private void InitializeCentroids();
    // 0x06000215  slot 65535  RVA 0x03F4FDA0
    private bool UpdateDataPointMeans(bool force);
    // 0x06000216  slot 65535  RVA 0x03F4FFEC
    private bool AnyAreEmpty(System.Collections.Generic.List<DataPoint> data);
    // 0x06000217  slot 65535  RVA 0x03F50118
    private bool UpdateClusterMembership();
    // 0x06000218  slot 65535  RVA 0x03F502F4
    private float ElucidanDistance(DataPoint dataPoint, UnityEngine.Vector3 mean);
    // 0x06000219  slot 65535  RVA 0x03F50320
    private int MinIndex(float[] distances);
    // 0x0600021A  slot 65535  RVA 0x03F50390
    public System.Collections.Generic.List<UnityEngine.Renderer> GetCluster(int idx, UnityEngine.Vector3 mean, float size);
    // 0x0600021B  slot 65535  RVA 0x03F50698
    public void Cluster();
  }
}

  // token 0x02000069
  public sealed class GenerateUV2Delegate : System.MulticastDelegate
  {
    // 0x06000281  slot 65535  RVA 0x0458F9AC
    public void .ctor(object object, System.IntPtr method);
    // 0x06000282  slot 13  RVA 0x0458FA0C
    public virtual void Invoke(UnityEngine.Mesh m, float hardAngle, float packMargin);
    // 0x06000283  slot 14  RVA 0x0458FDC4
    public virtual System.IAsyncResult BeginInvoke(UnityEngine.Mesh m, float hardAngle, float packMargin, System.AsyncCallback callback, object object);
    // 0x06000284  slot 15  RVA 0x0458FE74
    public virtual void EndInvoke(System.IAsyncResult result);
  }

  // token 0x0200006A
  public class MBBlendShapeKey
  {
    // 0x04000213
    UnityEngine.GameObject gameObject;
    // 0x04000214
    int blendShapeIndexInSrc;
    // 0x06000285  slot 65535  RVA 0x0458374C
    public void .ctor(UnityEngine.GameObject srcSkinnedMeshRenderGameObject, int blendShapeIndexInSource);
    // 0x06000286  slot 0  RVA 0x0458FE80
    public virtual bool Equals(object obj);
    // 0x06000287  slot 2  RVA 0x0458FF60
    public virtual int GetHashCode();
  }

  // token 0x0200006B
  public class MBBlendShapeValue
  {
    // 0x04000215
    UnityEngine.GameObject combinedMeshGameObject;
    // 0x04000216
    int blendShapeIndex;
    // 0x06000288  slot 65535  RVA 0x04583788
    public void .ctor();
  }

namespace DigitalOpus.MB.Core
{
  // token 0x02000068
  public interface MB3_MeshCombiner
  {
    // 0x040001F3
    DigitalOpus.MB.Core.MB2_ValidationLevel _validationLevel;
    // 0x040001F4
    string _name;
    // 0x040001F5
    MB2_TextureBakeResults _textureBakeResults;
    // 0x040001F6
    UnityEngine.GameObject _resultSceneObject;
    // 0x040001F7
    UnityEngine.Renderer _targetRenderer;
    // 0x040001F8
    DigitalOpus.MB.Core.MB2_LogLevel _LOG_LEVEL;
    // 0x040001F9
    UnityEngine.Object _settingsHolder;
    // 0x040001FA
    DigitalOpus.MB.Core.MB2_OutputOptions _outputOption;
    // 0x040001FB
    DigitalOpus.MB.Core.MB_RenderType _renderType;
    // 0x040001FC
    DigitalOpus.MB.Core.MB2_LightmapOptions _lightmapOption;
    // 0x040001FD
    bool _doNorm;
    // 0x040001FE
    bool _doTan;
    // 0x040001FF
    bool _doCol;
    // 0x04000200
    bool _doUV;
    // 0x04000201
    bool _doUV3;
    // 0x04000202
    bool _doUV4;
    // 0x04000203
    bool _doUV5;
    // 0x04000204
    bool _doUV6;
    // 0x04000205
    bool _doUV7;
    // 0x04000206
    bool _doUV8;
    // 0x04000207
    bool _doBlendShapes;
    // 0x04000208
    DigitalOpus.MB.Core.MB_MeshPivotLocation _pivotLocationType;
    // 0x04000209
    UnityEngine.Vector3 _pivotLocation;
    // 0x0400020A
    bool _clearBuffersAfterBake;
    // 0x0400020B
    bool _optimizeAfterBake;
    // 0x0400020C
    float _uv2UnwrappingParamsHardAngle;
    // 0x0400020D
    float _uv2UnwrappingParamsPackMargin;
    // 0x0400020E
    bool _smrNoExtraBonesWhenCombiningMeshRenderers;
    // 0x0400020F
    bool _smrMergeBlendShapesWithSameNames;
    // 0x04000210
    UnityEngine.Object _assignToMeshCustomizer;
    // 0x04000211
    bool _usingTemporaryTextureBakeResult;
    // 0x04000212
    bool _disposed;
    // 0x0600021D  slot 65535  RVA 0x03739EFC
    public static bool get_EVAL_VERSION();
    // 0x0600021E  slot 49  RVA 0x03739F04
    public virtual DigitalOpus.MB.Core.MB2_ValidationLevel get_validationLevel();
    // 0x0600021F  slot 50  RVA 0x03739F0C
    public virtual void set_validationLevel(DigitalOpus.MB.Core.MB2_ValidationLevel value);
    // 0x06000220  slot 65535  RVA 0x03739F14
    public string get_name();
    // 0x06000221  slot 65535  RVA 0x03739F1C
    public void set_name(string value);
    // 0x06000222  slot 51  RVA 0x03739F24
    public virtual MB2_TextureBakeResults get_textureBakeResults();
    // 0x06000223  slot 52  RVA 0x03739F2C
    public virtual void set_textureBakeResults(MB2_TextureBakeResults value);
    // 0x06000224  slot 53  RVA 0x03739F34
    public virtual UnityEngine.GameObject get_resultSceneObject();
    // 0x06000225  slot 54  RVA 0x03739F3C
    public virtual void set_resultSceneObject(UnityEngine.GameObject value);
    // 0x06000226  slot 55  RVA 0x03739F44
    public virtual UnityEngine.Renderer get_targetRenderer();
    // 0x06000227  slot 56  RVA 0x03739F4C
    public virtual void set_targetRenderer(UnityEngine.Renderer value);
    // 0x06000228  slot 57  RVA 0x0373A144
    public virtual DigitalOpus.MB.Core.MB2_LogLevel get_LOG_LEVEL();
    // 0x06000229  slot 58  RVA 0x0373A14C
    public virtual void set_LOG_LEVEL(DigitalOpus.MB.Core.MB2_LogLevel value);
    // 0x0600022A  slot 65535  RVA 0x03739DE0
    public DigitalOpus.MB.Core.MB_IMeshBakerSettings get_settings();
    // 0x0600022B  slot 59  RVA 0x0373A154
    public virtual DigitalOpus.MB.Core.MB_IMeshBakerSettingsHolder get_settingsHolder();
    // 0x0600022C  slot 60  RVA 0x0373A228
    public virtual void set_settingsHolder(DigitalOpus.MB.Core.MB_IMeshBakerSettingsHolder value);
    // 0x0600022D  slot 61  RVA 0x0373A304
    public virtual DigitalOpus.MB.Core.MB2_OutputOptions get_outputOption();
    // 0x0600022E  slot 62  RVA 0x0373A30C
    public virtual void set_outputOption(DigitalOpus.MB.Core.MB2_OutputOptions value);
    // 0x0600022F  slot 63  RVA 0x0373A314
    public virtual DigitalOpus.MB.Core.MB_RenderType get_renderType();
    // 0x06000230  slot 64  RVA 0x0373A31C
    public virtual void set_renderType(DigitalOpus.MB.Core.MB_RenderType value);
    // 0x06000231  slot 65  RVA 0x0373A324
    public virtual DigitalOpus.MB.Core.MB2_LightmapOptions get_lightmapOption();
    // 0x06000232  slot 66  RVA 0x0373A32C
    public virtual void set_lightmapOption(DigitalOpus.MB.Core.MB2_LightmapOptions value);
    // 0x06000233  slot 67  RVA 0x0373A334
    public virtual bool get_doNorm();
    // 0x06000234  slot 68  RVA 0x0373A33C
    public virtual void set_doNorm(bool value);
    // 0x06000235  slot 69  RVA 0x0373A348
    public virtual bool get_doTan();
    // 0x06000236  slot 70  RVA 0x0373A350
    public virtual void set_doTan(bool value);
    // 0x06000237  slot 71  RVA 0x0373A35C
    public virtual bool get_doCol();
    // 0x06000238  slot 72  RVA 0x0373A364
    public virtual void set_doCol(bool value);
    // 0x06000239  slot 73  RVA 0x0373A370
    public virtual bool get_doUV();
    // 0x0600023A  slot 74  RVA 0x0373A378
    public virtual void set_doUV(bool value);
    // 0x0600023B  slot 75  RVA 0x0373A384
    public virtual bool get_doUV1();
    // 0x0600023C  slot 76  RVA 0x0373A38C
    public virtual void set_doUV1(bool value);
    // 0x0600023D  slot 77  RVA 0x0373A390
    public virtual bool doUV2();
    // 0x0600023E  slot 78  RVA 0x0373A558
    public virtual bool get_doUV3();
    // 0x0600023F  slot 79  RVA 0x0373A560
    public virtual void set_doUV3(bool value);
    // 0x06000240  slot 80  RVA 0x0373A56C
    public virtual bool get_doUV4();
    // 0x06000241  slot 81  RVA 0x0373A574
    public virtual void set_doUV4(bool value);
    // 0x06000242  slot 82  RVA 0x0373A580
    public virtual bool get_doUV5();
    // 0x06000243  slot 83  RVA 0x0373A588
    public virtual void set_doUV5(bool value);
    // 0x06000244  slot 84  RVA 0x0373A594
    public virtual bool get_doUV6();
    // 0x06000245  slot 85  RVA 0x0373A59C
    public virtual void set_doUV6(bool value);
    // 0x06000246  slot 86  RVA 0x0373A5A8
    public virtual bool get_doUV7();
    // 0x06000247  slot 87  RVA 0x0373A5B0
    public virtual void set_doUV7(bool value);
    // 0x06000248  slot 88  RVA 0x0373A5BC
    public virtual bool get_doUV8();
    // 0x06000249  slot 89  RVA 0x0373A5C4
    public virtual void set_doUV8(bool value);
    // 0x0600024A  slot 90  RVA 0x0373A5D0
    public virtual bool get_doBlendShapes();
    // 0x0600024B  slot 91  RVA 0x0373A5D8
    public virtual void set_doBlendShapes(bool value);
    // 0x0600024C  slot 92  RVA 0x0373A5E4
    public virtual DigitalOpus.MB.Core.MB_MeshPivotLocation get_pivotLocationType();
    // 0x0600024D  slot 93  RVA 0x0373A5EC
    public virtual void set_pivotLocationType(DigitalOpus.MB.Core.MB_MeshPivotLocation value);
    // 0x0600024E  slot 94  RVA 0x0373A5F4
    public virtual UnityEngine.Vector3 get_pivotLocation();
    // 0x0600024F  slot 95  RVA 0x0373A600
    public virtual void set_pivotLocation(UnityEngine.Vector3 value);
    // 0x06000250  slot 96  RVA 0x0373A60C
    public virtual bool get_clearBuffersAfterBake();
    // 0x06000251  slot 97  RVA 0x0373A614
    public virtual void set_clearBuffersAfterBake(bool value);
    // 0x06000252  slot 32  RVA 0x0373A620
    public virtual sealed bool get_optimizeAfterBake();
    // 0x06000253  slot 33  RVA 0x0373A628
    public virtual sealed void set_optimizeAfterBake(bool value);
    // 0x06000254  slot 28  RVA 0x0373A634
    public virtual sealed float get_uv2UnwrappingParamsHardAngle();
    // 0x06000255  slot 29  RVA 0x0373A63C
    public virtual sealed void set_uv2UnwrappingParamsHardAngle(float value);
    // 0x06000256  slot 30  RVA 0x0373A644
    public virtual sealed float get_uv2UnwrappingParamsPackMargin();
    // 0x06000257  slot 31  RVA 0x0373A64C
    public virtual sealed void set_uv2UnwrappingParamsPackMargin(float value);
    // 0x06000258  slot 42  RVA 0x0373A654
    public virtual sealed bool get_smrNoExtraBonesWhenCombiningMeshRenderers();
    // 0x06000259  slot 43  RVA 0x0373A65C
    public virtual sealed void set_smrNoExtraBonesWhenCombiningMeshRenderers(bool value);
    // 0x0600025A  slot 44  RVA 0x0373A668
    public virtual sealed bool get_smrMergeBlendShapesWithSameNames();
    // 0x0600025B  slot 45  RVA 0x0373A670
    public virtual sealed void set_smrMergeBlendShapesWithSameNames(bool value);
    // 0x0600025C  slot 46  RVA 0x0373A67C
    public virtual sealed DigitalOpus.MB.Core.IAssignToMeshCustomizer get_assignToMeshCustomizer();
    // 0x0600025D  slot 47  RVA 0x0373A704
    public virtual sealed void set_assignToMeshCustomizer(DigitalOpus.MB.Core.IAssignToMeshCustomizer value);
    // 0x0600025E  slot 48  RVA 0x0373A790
    public virtual sealed void Dispose();
    // 0x0600025F  slot 65535  RVA 0x0373A7A4
    public bool IsDisposed();
    // 0x06000260  slot 98  RVA 0x0373A7AC
    protected virtual void Dispose(bool disposing);
    // 0x06000261  slot 99  no body
    public virtual int GetLightmapIndex();
    // 0x06000262  slot 100  no body
    public virtual void ClearBuffers();
    // 0x06000263  slot 101  no body
    public virtual void ClearMesh();
    // 0x06000264  slot 102  no body
    public virtual void ClearMesh(DigitalOpus.MB.Core.MB2_EditorMethodsInterface editorMethods);
    // 0x06000265  slot 103  no body
    internal abstract void _DisposeRuntimeCreated();
    // 0x06000266  slot 104  no body
    public virtual void DestroyMesh();
    // 0x06000267  slot 105  no body
    public virtual void DestroyMeshEditor(DigitalOpus.MB.Core.MB2_EditorMethodsInterface editorMethods);
    // 0x06000268  slot 106  no body
    public virtual System.Collections.Generic.List<UnityEngine.GameObject> GetObjectsInCombined();
    // 0x06000269  slot 107  no body
    public virtual int GetNumObjectsInCombined();
    // 0x0600026A  slot 108  no body
    public virtual int GetNumVerticesFor(UnityEngine.GameObject go);
    // 0x0600026B  slot 109  no body
    public virtual int GetNumVerticesFor(int instanceID);
    // 0x0600026C  slot 110  no body
    public virtual System.Collections.Generic.Dictionary<MBBlendShapeKey, MBBlendShapeValue> BuildSourceBlendShapeToCombinedIndexMap();
    // 0x0600026D  slot 111  RVA 0x0373A7EC
    public virtual bool Apply();
    // 0x0600026E  slot 112  no body
    public virtual bool Apply(GenerateUV2Delegate uv2GenerationMethod);
    // 0x0600026F  slot 113  no body
    public virtual bool Apply(bool triangles, bool vertices, bool normals, bool tangents, bool uvs, bool uv2, bool uv3, bool uv4, bool uv5, bool uv6, bool uv7, bool uv8, bool colors, bool bones, bool blendShapeFlag, GenerateUV2Delegate uv2GenerationMethod);
    // 0x06000270  slot 114  no body
    public virtual bool Apply(bool triangles, bool vertices, bool normals, bool tangents, bool uvs, bool uv2, bool uv3, bool uv4, bool colors, bool bones, bool blendShapeFlag, GenerateUV2Delegate uv2GenerationMethod);
    // 0x06000271  slot 115  RVA 0x0373A800
    public virtual bool UpdateGameObjects(UnityEngine.GameObject[] gos);
    // 0x06000272  slot 116  RVA 0x0373A868
    public virtual bool UpdateGameObjects(UnityEngine.GameObject[] gos, bool updateBounds);
    // 0x06000273  slot 117  no body
    public virtual bool UpdateGameObjects(UnityEngine.GameObject[] gos, bool recalcBounds, bool updateVertices, bool updateNormals, bool updateTangents, bool updateUV, bool updateUV2, bool updateUV3, bool updateUV4, bool updateColors, bool updateSkinningInfo);
    // 0x06000274  slot 118  no body
    public virtual bool UpdateGameObjects(UnityEngine.GameObject[] gos, bool recalcBounds, bool updateVertices, bool updateNormals, bool updateTangents, bool updateUV, bool updateUV2, bool updateUV3, bool updateUV4, bool updateUV5, bool updateUV6, bool updateUV7, bool updateUV8, bool updateColors, bool updateSkinningInfo);
    // 0x06000275  slot 119  no body
    public virtual bool AddDeleteGameObjects(UnityEngine.GameObject[] gos, UnityEngine.GameObject[] deleteGOs, bool disableRendererInSource);
    // 0x06000276  slot 120  no body
    public virtual bool AddDeleteGameObjectsByID(UnityEngine.GameObject[] gos, int[] deleteGOinstanceIDs, bool disableRendererInSource);
    // 0x06000277  slot 121  no body
    public virtual bool CombinedMeshContains(UnityEngine.GameObject go);
    // 0x06000278  slot 122  no body
    public virtual void UpdateSkinnedMeshApproximateBounds();
    // 0x06000279  slot 123  no body
    public virtual void UpdateSkinnedMeshApproximateBoundsFromBones();
    // 0x0600027A  slot 124  no body
    public virtual void CheckIntegrity();
    // 0x0600027B  slot 125  no body
    public virtual void UpdateSkinnedMeshApproximateBoundsFromBounds();
    // 0x0600027C  slot 65535  RVA 0x0373A8D0
    public static void UpdateSkinnedMeshApproximateBoundsFromBonesStatic(UnityEngine.Transform[] bs, UnityEngine.SkinnedMeshRenderer smr);
    // 0x0600027D  slot 65535  RVA 0x0373AB14
    public static void UpdateSkinnedMeshApproximateBoundsFromBoundsStatic(System.Collections.Generic.List<UnityEngine.GameObject> objectsInCombined, UnityEngine.SkinnedMeshRenderer smr);
    // 0x0600027E  slot 126  RVA 0x0373AD08
    protected virtual bool _CreateTemporaryTextrueBakeResult(UnityEngine.GameObject[] gos, System.Collections.Generic.List<UnityEngine.Material> matsOnTargetRenderer);
    // 0x0600027F  slot 127  no body
    public virtual System.Collections.Generic.List<UnityEngine.Material> GetMaterialsOnTargetRenderer();
    // 0x06000280  slot 65535  RVA 0x0373ADD8
    protected void .ctor();
    // 0x1700002F
    public T EVAL_VERSION { get; set; }
    // 0x17000030
    public T validationLevel { get; set; }
    // 0x17000031
    public T name { get; set; }
    // 0x17000032
    public T textureBakeResults { get; set; }
    // 0x17000033
    public T resultSceneObject { get; set; }
    // 0x17000034
    public T targetRenderer { get; set; }
    // 0x17000035
    public T LOG_LEVEL { get; set; }
    // 0x17000036
    public ArrayType settings { get; set; }
    // 0x17000037
    public FieldType settingsHolder { get; set; }
    // 0x17000038
    public ReturnType outputOption { get; set; }
    // 0x17000039
    public FieldType renderType { get; set; }
    // 0x1700003A
    public FieldType lightmapOption { get; set; }
    // 0x1700003B
    public ReturnType doNorm { get; set; }
    // 0x1700003C
    public ReturnType doTan { get; set; }
    // 0x1700003D
    public T doCol { get; set; }
    // 0x1700003E
    public FieldType doUV { get; set; }
    // 0x1700003F
    public FieldType doUV1 { get; set; }
    // 0x17000040
    public U doUV3 { get; set; }
    // 0x17000041
    public T doUV4 { get; set; }
    // 0x17000042
    public T doUV5 { get; set; }
    // 0x17000043
    public T doUV6 { get; set; }
    // 0x17000044
    public T doUV7 { get; set; }
    // 0x17000045
    public T doUV8 { get; set; }
    // 0x17000046
    public T doBlendShapes { get; set; }
    // 0x17000047
    public T pivotLocationType { get; set; }
    // 0x17000048
    public T pivotLocation { get; set; }
    // 0x17000049
    public T clearBuffersAfterBake { get; set; }
    // 0x1700004A
    public T optimizeAfterBake { get; set; }
    // 0x1700004B
    public T uv2UnwrappingParamsHardAngle { get; set; }
    // 0x1700004C
    public T uv2UnwrappingParamsPackMargin { get; set; }
    // 0x1700004D
    public T smrNoExtraBonesWhenCombiningMeshRenderers { get; set; }
    // 0x1700004E
    public T smrMergeBlendShapesWithSameNames { get; set; }
    // 0x1700004F
    public T assignToMeshCustomizer { get; set; }
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x0200006C
  public sealed enum MB_MeshPivotLocation
  {
    // 0x04000217
    int value__;
    // 0x04000218
    DigitalOpus.MB.Core.MB_MeshPivotLocation worldOrigin;
    // 0x04000219
    DigitalOpus.MB.Core.MB_MeshPivotLocation boundsCenter;
    // 0x0400021A
    DigitalOpus.MB.Core.MB_MeshPivotLocation customLocation;
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x0200006D
  public class MB3_MeshCombinerSettingsData
  {
    // 0x0400021B
    DigitalOpus.MB.Core.MB_RenderType _renderType;
    // 0x0400021C
    DigitalOpus.MB.Core.MB2_OutputOptions _outputOption;
    // 0x0400021D
    DigitalOpus.MB.Core.MB2_LightmapOptions _lightmapOption;
    // 0x0400021E
    bool _doNorm;
    // 0x0400021F
    bool _doTan;
    // 0x04000220
    bool _doCol;
    // 0x04000221
    bool _doUV;
    // 0x04000222
    bool _doUV3;
    // 0x04000223
    bool _doUV4;
    // 0x04000224
    bool _doUV5;
    // 0x04000225
    bool _doUV6;
    // 0x04000226
    bool _doUV7;
    // 0x04000227
    bool _doUV8;
    // 0x04000228
    bool _doBlendShapes;
    // 0x04000229
    DigitalOpus.MB.Core.MB_MeshPivotLocation _pivotLocationType;
    // 0x0400022A
    UnityEngine.Vector3 _pivotLocation;
    // 0x0400022B
    bool _clearBuffersAfterBake;
    // 0x0400022C
    bool _optimizeAfterBake;
    // 0x0400022D
    float _uv2UnwrappingParamsHardAngle;
    // 0x0400022E
    float _uv2UnwrappingParamsPackMargin;
    // 0x0400022F
    bool _smrNoExtraBonesWhenCombiningMeshRenderers;
    // 0x04000230
    bool _smrMergeBlendShapesWithSameNames;
    // 0x04000231
    UnityEngine.Object _assignToMeshCustomizer;
    // 0x06000289  slot 48  RVA 0x0373AE84
    public virtual DigitalOpus.MB.Core.MB_RenderType get_renderType();
    // 0x0600028A  slot 49  RVA 0x0373AE8C
    public virtual void set_renderType(DigitalOpus.MB.Core.MB_RenderType value);
    // 0x0600028B  slot 50  RVA 0x0373AE94
    public virtual DigitalOpus.MB.Core.MB2_OutputOptions get_outputOption();
    // 0x0600028C  slot 51  RVA 0x0373AE9C
    public virtual void set_outputOption(DigitalOpus.MB.Core.MB2_OutputOptions value);
    // 0x0600028D  slot 52  RVA 0x0373AEA4
    public virtual DigitalOpus.MB.Core.MB2_LightmapOptions get_lightmapOption();
    // 0x0600028E  slot 53  RVA 0x0373AEAC
    public virtual void set_lightmapOption(DigitalOpus.MB.Core.MB2_LightmapOptions value);
    // 0x0600028F  slot 54  RVA 0x0373AEB4
    public virtual bool get_doNorm();
    // 0x06000290  slot 55  RVA 0x0373AEBC
    public virtual void set_doNorm(bool value);
    // 0x06000291  slot 56  RVA 0x0373AEC8
    public virtual bool get_doTan();
    // 0x06000292  slot 57  RVA 0x0373AED0
    public virtual void set_doTan(bool value);
    // 0x06000293  slot 58  RVA 0x0373AEDC
    public virtual bool get_doCol();
    // 0x06000294  slot 59  RVA 0x0373AEE4
    public virtual void set_doCol(bool value);
    // 0x06000295  slot 60  RVA 0x0373AEF0
    public virtual bool get_doUV();
    // 0x06000296  slot 61  RVA 0x0373AEF8
    public virtual void set_doUV(bool value);
    // 0x06000297  slot 62  RVA 0x0373AF04
    public virtual bool get_doUV3();
    // 0x06000298  slot 63  RVA 0x0373AF0C
    public virtual void set_doUV3(bool value);
    // 0x06000299  slot 64  RVA 0x0373AF18
    public virtual bool get_doUV4();
    // 0x0600029A  slot 65  RVA 0x0373AF20
    public virtual void set_doUV4(bool value);
    // 0x0600029B  slot 66  RVA 0x0373AF2C
    public virtual bool get_doUV5();
    // 0x0600029C  slot 67  RVA 0x0373AF34
    public virtual void set_doUV5(bool value);
    // 0x0600029D  slot 68  RVA 0x0373AF40
    public virtual bool get_doUV6();
    // 0x0600029E  slot 69  RVA 0x0373AF48
    public virtual void set_doUV6(bool value);
    // 0x0600029F  slot 70  RVA 0x0373AF54
    public virtual bool get_doUV7();
    // 0x060002A0  slot 71  RVA 0x0373AF5C
    public virtual void set_doUV7(bool value);
    // 0x060002A1  slot 72  RVA 0x0373AF68
    public virtual bool get_doUV8();
    // 0x060002A2  slot 73  RVA 0x0373AF70
    public virtual void set_doUV8(bool value);
    // 0x060002A3  slot 74  RVA 0x0373AF7C
    public virtual bool get_doBlendShapes();
    // 0x060002A4  slot 75  RVA 0x0373AF84
    public virtual void set_doBlendShapes(bool value);
    // 0x060002A5  slot 76  RVA 0x0373AF90
    public virtual DigitalOpus.MB.Core.MB_MeshPivotLocation get_pivotLocationType();
    // 0x060002A6  slot 77  RVA 0x0373AF98
    public virtual void set_pivotLocationType(DigitalOpus.MB.Core.MB_MeshPivotLocation value);
    // 0x060002A7  slot 78  RVA 0x0373AFA0
    public virtual UnityEngine.Vector3 get_pivotLocation();
    // 0x060002A8  slot 79  RVA 0x0373AFAC
    public virtual void set_pivotLocation(UnityEngine.Vector3 value);
    // 0x060002A9  slot 38  RVA 0x0373AFB8
    public virtual sealed bool get_clearBuffersAfterBake();
    // 0x060002AA  slot 39  RVA 0x0373AFC0
    public virtual sealed void set_clearBuffersAfterBake(bool value);
    // 0x060002AB  slot 32  RVA 0x0373AFCC
    public virtual sealed bool get_optimizeAfterBake();
    // 0x060002AC  slot 33  RVA 0x0373AFD4
    public virtual sealed void set_optimizeAfterBake(bool value);
    // 0x060002AD  slot 28  RVA 0x0373AFE0
    public virtual sealed float get_uv2UnwrappingParamsHardAngle();
    // 0x060002AE  slot 29  RVA 0x0373AFE8
    public virtual sealed void set_uv2UnwrappingParamsHardAngle(float value);
    // 0x060002AF  slot 30  RVA 0x0373AFF0
    public virtual sealed float get_uv2UnwrappingParamsPackMargin();
    // 0x060002B0  slot 31  RVA 0x0373AFF8
    public virtual sealed void set_uv2UnwrappingParamsPackMargin(float value);
    // 0x060002B1  slot 42  RVA 0x0373B000
    public virtual sealed bool get_smrNoExtraBonesWhenCombiningMeshRenderers();
    // 0x060002B2  slot 43  RVA 0x0373B008
    public virtual sealed void set_smrNoExtraBonesWhenCombiningMeshRenderers(bool value);
    // 0x060002B3  slot 44  RVA 0x0373B014
    public virtual sealed bool get_smrMergeBlendShapesWithSameNames();
    // 0x060002B4  slot 45  RVA 0x0373B01C
    public virtual sealed void set_smrMergeBlendShapesWithSameNames(bool value);
    // 0x060002B5  slot 46  RVA 0x0373B028
    public virtual sealed DigitalOpus.MB.Core.IAssignToMeshCustomizer get_assignToMeshCustomizer();
    // 0x060002B6  slot 47  RVA 0x0373B0B0
    public virtual sealed void set_assignToMeshCustomizer(DigitalOpus.MB.Core.IAssignToMeshCustomizer value);
    // 0x060002B7  slot 65535  RVA 0x0373B13C
    public void .ctor();
    // 0x17000050
    public T renderType { get; set; }
    // 0x17000051
    public T outputOption { get; set; }
    // 0x17000052
    public T lightmapOption { get; set; }
    // 0x17000053
    public T doNorm { get; set; }
    // 0x17000054
    public T doTan { get; set; }
    // 0x17000055
    public T doCol { get; set; }
    // 0x17000056
    public TProcessor doUV { get; set; }
    // 0x17000057
    public FieldType doUV3 { get; set; }
    // 0x17000058
    public ReturnType doUV4 { get; set; }
    // 0x17000059
    public FieldType doUV5 { get; set; }
    // 0x1700005A
    public FieldType doUV6 { get; set; }
    // 0x1700005B
    public ReturnType doUV7 { get; set; }
    // 0x1700005C
    public ReturnType doUV8 { get; set; }
    // 0x1700005D
    public T doBlendShapes { get; set; }
    // 0x1700005E
    public FieldType pivotLocationType { get; set; }
    // 0x1700005F
    public FieldType pivotLocation { get; set; }
    // 0x17000060
    public T clearBuffersAfterBake { get; set; }
    // 0x17000061
    public T optimizeAfterBake { get; set; }
    // 0x17000062
    public T uv2UnwrappingParamsHardAngle { get; set; }
    // 0x17000063
    public T uv2UnwrappingParamsPackMargin { get; set; }
    // 0x17000064
    public T smrNoExtraBonesWhenCombiningMeshRenderers { get; set; }
    // 0x17000065
    public T smrMergeBlendShapesWithSameNames { get; set; }
    // 0x17000066
    public T assignToMeshCustomizer { get; set; }
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x0200006E
  public class MB3_MeshCombinerSettings : UnityEngine.ScriptableObject
  {
    // 0x04000232
    DigitalOpus.MB.Core.MB3_MeshCombinerSettingsData data;
    // 0x060002B8  slot 4  RVA 0x0373AE14
    public virtual sealed DigitalOpus.MB.Core.MB_IMeshBakerSettings GetMeshBakerSettings();
    // 0x060002B9  slot 5  RVA 0x0373AE1C
    public virtual sealed void GetMeshBakerSettingsAsSerializedProperty(string propertyName, UnityEngine.Object targetObj);
    // 0x060002BA  slot 65535  RVA 0x0373AE7C
    public void .ctor();
  }
}

  // token 0x02000070
  public class MB3_MeshCombinerSimpleBones
  {
    // 0x04000250
    DigitalOpus.MB.Core.MB3_MeshCombinerSingle combiner;
    // 0x04000251
    System.Collections.Generic.List<MB_DynamicGameObject>[] boneIdx2dgoMap;
    // 0x04000252
    System.Collections.Generic.HashSet<int> boneIdxsToDelete;
    // 0x04000253
    System.Collections.Generic.HashSet<BoneAndBindpose> bonesToAdd;
    // 0x04000254
    System.Collections.Generic.Dictionary<BoneAndBindpose, int> boneAndBindPose2idx;
    // 0x04000255
    UnityEngine.Transform[] nbones;
    // 0x04000256
    UnityEngine.Matrix4x4[] nbindPoses;
    // 0x04000257
    UnityEngine.BoneWeight[] nboneWeights;
    // 0x04000258
    UnityEngine.BoneWeight[] boneWeights;
    // 0x04000259
    int _newBonesStartAtIdx;
    // 0x0400025A
    bool _disposed;
    // 0x0400025B
    bool _didSetup;
    // 0x06000301  slot 65535  RVA 0x04590300
    protected void Dispose(bool disposing);
    // 0x06000302  slot 19  RVA 0x0459032C
    public virtual sealed void Dispose();
    // 0x06000303  slot 10  RVA 0x04590354
    public virtual sealed int GetNewBonesSize();
    // 0x06000304  slot 65535  RVA 0x04590370
    public void .ctor(DigitalOpus.MB.Core.MB3_MeshCombinerSingle cm);
    // 0x06000305  slot 65535  RVA 0x045904A0
    public System.Collections.Generic.HashSet<BoneAndBindpose> GetBonesToAdd();
    // 0x06000306  slot 65535  RVA 0x045904A8
    public int GetNumBonesToDelete();
    // 0x06000307  slot 7  RVA 0x045904F4
    public virtual sealed void BuildBoneIdx2DGOMapIfNecessary(int[] _goToDelete);
    // 0x06000308  slot 11  RVA 0x045908D0
    public virtual sealed void RemoveBonesForDgosWeAreDeleting(MB_DynamicGameObject dgo);
    // 0x06000309  slot 6  RVA 0x04590A08
    public virtual sealed void AllocateAndSetupSMRDataStructures(System.Collections.Generic.List<MB_DynamicGameObject> toAddDGOs, System.Collections.Generic.List<MB_DynamicGameObject> mbDynamicObjectsInCombinedMesh, int newVertSize);
    // 0x0600030A  slot 16  RVA 0x04590E5C
    public virtual sealed void UpdateGameObjects_ReadBoneWeightInfoFromCombinedMesh();
    // 0x0600030B  slot 65535  RVA 0x04590D3C
    public int GetNewBonesLength();
    // 0x0600030C  slot 65535  RVA 0x04590BAC
    internal void _CollectSkinningDataForDGOsInCombinedMesh(System.Collections.Generic.List<MB_DynamicGameObject> objsToAdd);
    // 0x0600030D  slot 65535  RVA 0x04591368
    public bool CollectBonesToAddForDGO(MB_DynamicGameObject dgo, UnityEngine.Renderer r, bool noExtraBonesForMeshRenderers);
    // 0x0600030E  slot 65535  RVA 0x045906DC
    private System.Collections.Generic.List<MB_DynamicGameObject>[] _buildBoneIdx2dgoMap();
    // 0x0600030F  slot 8  RVA 0x04591D60
    public virtual sealed void CopyBonesWeAreKeepingToNewBonesArrayAndAdjustBWIndexes(int totalDeleteVerts);
    // 0x06000310  slot 9  RVA 0x04592224
    public virtual sealed void InsertNewBonesIntoBonesArray();
    // 0x06000311  slot 5  RVA 0x04592508
    public virtual sealed void AddBonesToNewBonesArrayAndAdjustBWIndexes1(MB_DynamicGameObject dgo, int vertsIdx);
    // 0x06000312  slot 17  RVA 0x04592A50
    public virtual sealed void UpdateGameObjects_UpdateBWIndexes(MB_DynamicGameObject dgo);
    // 0x06000313  slot 13  RVA 0x04592D6C
    public virtual sealed void CopyVertsNormsTansToBuffers(MB_DynamicGameObject dgo, DigitalOpus.MB.Core.MB_IMeshBakerSettings settings, int vertsIdx, UnityEngine.Vector3[] nnorms, UnityEngine.Vector4[] ntangs, UnityEngine.Vector3[] nverts, UnityEngine.Vector3[] normals, UnityEngine.Vector4[] tangents, UnityEngine.Vector3[] verts);
    // 0x06000314  slot 14  RVA 0x045934BC
    public virtual sealed void DisposeOfTemporarySMRData();
    // 0x06000315  slot 12  RVA 0x04593570
    public virtual sealed void CopyBoneWeightsFromMeshForDGOsInCombined(MB_DynamicGameObject dgo, int targVidx);
    // 0x06000316  slot 15  RVA 0x0459359C
    public virtual sealed void ApplySMRdataToMesh(DigitalOpus.MB.Core.MB3_MeshCombinerSingle combiner, UnityEngine.Mesh mesh);
    // 0x06000317  slot 4  RVA 0x045935E4
    public virtual sealed bool GetCachedSMRMeshData(MB_DynamicGameObject dgo);
    // 0x06000318  slot 18  RVA 0x045935EC
    public virtual sealed bool DB_CheckIntegrity();
  }

  // token 0x02000071
  public class MB_MeshCombinerSimpleBonesNewAPI
  {
    // 0x0400025C
    bool _initialized;
    // 0x0400025D
    bool _disposed;
    // 0x0400025E
    DigitalOpus.MB.Core.MB3_MeshCombinerSingle combiner;
    // 0x0400025F
    System.Collections.Generic.HashSet<BoneAndBindpose> bonesToAddAndInCombined;
    // 0x04000260
    System.Collections.Generic.List<BoneAndBindpose> masterList;
    // 0x04000261
    UnityEngine.Matrix4x4[] nBindPoses;
    // 0x04000262
    UnityEngine.Transform[] nbones;
    // 0x04000263
    int boneWeightSize;
    // 0x04000264
    int targBoneWeightIdx;
    // 0x04000265
    System.Collections.Generic.Dictionary<MB_DynamicGameObject, int> dgo2firstIdxInBoneWeightsArray;
    // 0x04000266
    Unity.Collections.NativeArray<byte> bonesPerVertex_nvarr;
    // 0x04000267
    Unity.Collections.NativeArray<UnityEngine.BoneWeight1> boneWeight1s_nvarr;
    // 0x06000319  slot 65535  RVA 0x042130A0
    public void .ctor(DigitalOpus.MB.Core.MB3_MeshCombinerSingle cm);
    // 0x0600031A  slot 10  RVA 0x04213170
    public virtual sealed int GetNewBonesSize();
    // 0x0600031B  slot 7  RVA 0x042131BC
    public virtual sealed void BuildBoneIdx2DGOMapIfNecessary(int[] _goToDelete);
    // 0x0600031C  slot 11  RVA 0x042132B8
    public virtual sealed void RemoveBonesForDgosWeAreDeleting(MB_DynamicGameObject dgo);
    // 0x0600031D  slot 4  RVA 0x042132BC
    public virtual sealed bool GetCachedSMRMeshData(MB_DynamicGameObject dgo);
    // 0x0600031E  slot 6  RVA 0x042139E8
    public virtual sealed void AllocateAndSetupSMRDataStructures(System.Collections.Generic.List<MB_DynamicGameObject> dgosToAdd, System.Collections.Generic.List<MB_DynamicGameObject> dgosInCombinedMesh, int newVertSize);
    // 0x0600031F  slot 16  RVA 0x042145EC
    public virtual sealed void UpdateGameObjects_ReadBoneWeightInfoFromCombinedMesh();
    // 0x06000320  slot 12  RVA 0x042148E8
    public virtual sealed void CopyBoneWeightsFromMeshForDGOsInCombined(MB_DynamicGameObject dgo, int targVidx);
    // 0x06000321  slot 5  RVA 0x042148EC
    public virtual sealed void AddBonesToNewBonesArrayAndAdjustBWIndexes1(MB_DynamicGameObject dgo, int firstVertexIdxForThisDGO);
    // 0x06000322  slot 8  RVA 0x04214A44
    public virtual sealed void CopyBonesWeAreKeepingToNewBonesArrayAndAdjustBWIndexes(int totalDeleteVerts);
    // 0x06000323  slot 9  RVA 0x04214A48
    public virtual sealed void InsertNewBonesIntoBonesArray();
    // 0x06000324  slot 13  RVA 0x04214BAC
    public virtual sealed void CopyVertsNormsTansToBuffers(MB_DynamicGameObject dgo, DigitalOpus.MB.Core.MB_IMeshBakerSettings settings, int vertsIdx, UnityEngine.Vector3[] nnorms, UnityEngine.Vector4[] ntangs, UnityEngine.Vector3[] nverts, UnityEngine.Vector3[] normals, UnityEngine.Vector4[] tangents, UnityEngine.Vector3[] verts);
    // 0x06000325  slot 15  RVA 0x042152FC
    public virtual sealed void ApplySMRdataToMesh(DigitalOpus.MB.Core.MB3_MeshCombinerSingle combiner, UnityEngine.Mesh mesh);
    // 0x06000326  slot 17  RVA 0x042153B4
    public virtual sealed void UpdateGameObjects_UpdateBWIndexes(MB_DynamicGameObject dgo);
    // 0x06000327  slot 65535  RVA 0x042154C8
    protected void Dispose(bool disposing);
    // 0x06000328  slot 19  RVA 0x042155A8
    public virtual sealed void Dispose();
    // 0x06000329  slot 14  RVA 0x042155B0
    public virtual sealed void DisposeOfTemporarySMRData();
    // 0x0600032A  slot 65535  RVA 0x04214304
    internal void _AllocateNewArraysForCombinedMesh(int newVertSize);
    // 0x0600032B  slot 65535  RVA 0x042156DC
    private bool _CollectBonesToAddForDGO_Pass2(MB_DynamicGameObject dgo, bool noExtraBonesForMeshRenderers);
    // 0x0600032C  slot 65535  RVA 0x04213D80
    private int _BuildMasterBonesArray(System.Collections.Generic.List<MB_DynamicGameObject> dgosToAdd, System.Collections.Generic.List<MB_DynamicGameObject> dgosInCombinedMesh);
    // 0x0600032D  slot 65535  RVA 0x04213B14
    internal void _CollectSkinningDataForDGOsInCombinedMesh(System.Collections.Generic.List<MB_DynamicGameObject> dgosAdding, System.Collections.Generic.List<MB_DynamicGameObject> dgosInCombinedMesh, MeshChannelsCache meshChannelsCache);
    // 0x0600032E  slot 18  RVA 0x04215B54
    public virtual sealed bool DB_CheckIntegrity();
  }

  // token 0x02000072
  public sealed enum MeshCreationConditions
  {
    // 0x04000268
    int value__;
    // 0x04000269
    MeshCreationConditions NoMesh;
    // 0x0400026A
    MeshCreationConditions CreatedInEditor;
    // 0x0400026B
    MeshCreationConditions CreatedAtRuntime;
    // 0x0400026C
    MeshCreationConditions AssignedByUser;
  }

  // token 0x02000073
  public sealed enum MeshCombiningStatus
  {
    // 0x0400026D
    int value__;
    // 0x0400026E
    MeshCombiningStatus preAddDeleteOrUpdate;
    // 0x0400026F
    MeshCombiningStatus readyForApply;
  }

  // token 0x02000074
  public class SerializableIntArray
  {
    // 0x04000270
    int[] data;
    // 0x0600032F  slot 65535  RVA 0x04217A80
    public void .ctor();
    // 0x06000330  slot 65535  RVA 0x0420942C
    public void .ctor(int len);
  }

  // token 0x02000075
  public class MB_DynamicGameObject
  {
    // 0x04000271
    int instanceID;
    // 0x04000272
    UnityEngine.GameObject gameObject;
    // 0x04000273
    string name;
    // 0x04000274
    int vertIdx;
    // 0x04000275
    int blendShapeIdx;
    // 0x04000276
    int numVerts;
    // 0x04000277
    int numBlendShapes;
    // 0x04000278
    int numBoneWeights;
    // 0x04000279
    bool isSkinnedMeshWithBones;
    // 0x0400027A
    int[] indexesOfBonesUsed;
    // 0x0400027B
    int lightmapIndex;
    // 0x0400027C
    UnityEngine.Vector4 lightmapTilingOffset;
    // 0x0400027D
    UnityEngine.Vector3 meshSize;
    // 0x0400027E
    bool show;
    // 0x0400027F
    bool invertTriangles;
    // 0x04000280
    int[] submeshTriIdxs;
    // 0x04000281
    int[] submeshNumTris;
    // 0x04000282
    int[] targetSubmeshIdxs;
    // 0x04000283
    UnityEngine.Rect[] uvRects;
    // 0x04000284
    UnityEngine.Rect[] encapsulatingRect;
    // 0x04000285
    UnityEngine.Rect[] sourceMaterialTiling;
    // 0x04000286
    UnityEngine.Rect[] obUVRects;
    // 0x04000287
    int[] textureArraySliceIdx;
    // 0x04000288
    UnityEngine.Material[] sourceSharedMaterials;
    // 0x04000289
    bool _initialized;
    // 0x0400028A
    bool _beingDeleted;
    // 0x0400028B
    UnityEngine.Mesh _mesh;
    // 0x0400028C
    UnityEngine.Renderer _renderer;
    // 0x0400028D
    SerializableIntArray[] _tmpSubmeshTris;
    // 0x0400028E
    UnityEngine.Transform[] _tmpSMR_CachedBones;
    // 0x0400028F
    UnityEngine.Matrix4x4[] _tmpSMR_CachedBindposes;
    // 0x04000290
    BoneAndBindpose[] _tmpSMR_CachedBoneAndBindPose;
    // 0x04000291
    int[] _tmpSMR_srcMeshBoneIdx2masterListBoneIdx;
    // 0x04000292
    UnityEngine.BoneWeight[] _tmpSMR_CachedBoneWeights;
    // 0x04000293
    BoneWeightDataForMesh _tmpSMR_CachedBoneWeightData;
    // 0x06000331  slot 65535  RVA 0x04212D6C
    public bool Initialize(bool beingDeleted);
    // 0x06000332  slot 65535  RVA 0x04212E90
    public bool InitializeNew(bool beingDeleted, UnityEngine.GameObject go);
    // 0x06000333  slot 65535  RVA 0x0420F1D4
    public void UnInitialize();
    // 0x06000334  slot 4  RVA 0x04212FD0
    public virtual sealed int CompareTo(MB_DynamicGameObject b);
    // 0x06000335  slot 65535  RVA 0x04212FF0
    public void .ctor();
  }

  // token 0x02000076
  public class MeshChannels
  {
    // 0x04000294
    bool _disposed;
    // 0x04000295
    UnityEngine.Vector3[] vertices;
    // 0x04000296
    UnityEngine.Vector3[] normals;
    // 0x04000297
    UnityEngine.Vector4[] tangents;
    // 0x04000298
    UnityEngine.Vector2[] uv0raw;
    // 0x04000299
    UnityEngine.Vector2[] uv0modified;
    // 0x0400029A
    UnityEngine.Vector2[] uv2raw;
    // 0x0400029B
    UnityEngine.Vector2[] uv2modified;
    // 0x0400029C
    UnityEngine.Vector2[] uv3;
    // 0x0400029D
    UnityEngine.Vector2[] uv4;
    // 0x0400029E
    UnityEngine.Vector2[] uv5;
    // 0x0400029F
    UnityEngine.Vector2[] uv6;
    // 0x040002A0
    UnityEngine.Vector2[] uv7;
    // 0x040002A1
    UnityEngine.Vector2[] uv8;
    // 0x040002A2
    UnityEngine.Color[] colors;
    // 0x040002A3
    UnityEngine.BoneWeight[] boneWeights;
    // 0x040002A4
    UnityEngine.Matrix4x4[] bindPoses;
    // 0x040002A5
    int[] triangles;
    // 0x040002A6
    MBBlendShape[] blendShapes;
    // 0x040002A7
    BoneWeightDataForMesh boneWeightData;
    // 0x06000336  slot 4  RVA 0x04215B5C
    public virtual sealed void Dispose();
    // 0x06000337  slot 65535  RVA 0x04215B6C
    public bool IsDisposed();
    // 0x06000338  slot 5  RVA 0x04215B74
    protected virtual void Dispose(bool disposing);
    // 0x06000339  slot 65535  RVA 0x04215BC0
    public void .ctor();
  }

  // token 0x02000077
  public sealed struct BoneWeightDataForMesh
  {
    // 0x040002A8
    bool _disposed;
    // 0x040002A9
    bool initialized;
    // 0x040002AA
    bool weMustDispose;
    // 0x040002AB
    Unity.Collections.NativeArray<byte> bonesPerVertex;
    // 0x040002AC
    Unity.Collections.NativeArray<UnityEngine.BoneWeight1> boneWeights;
    // 0x040002AD
    bool[] UsedBoneIdxsInSrcMesh;
    // 0x040002AE
    int numUsedbones;
    // 0x0600033A  slot 65535  RVA 0x04590210
    internal void Dispose();
    // 0x0600033B  slot 65535  RVA 0x04590218
    private void Dispose(bool disposing);
  }

  // token 0x02000078
  public class MBBlendShapeFrame
  {
    // 0x040002AF
    float frameWeight;
    // 0x040002B0
    UnityEngine.Vector3[] vertices;
    // 0x040002B1
    UnityEngine.Vector3[] normals;
    // 0x040002B2
    UnityEngine.Vector3[] tangents;
    // 0x0600033C  slot 65535  RVA 0x04212D64
    public void .ctor();
  }

  // token 0x02000079
  public class MBBlendShape
  {
    // 0x040002B3
    int gameObjectID;
    // 0x040002B4
    UnityEngine.GameObject gameObject;
    // 0x040002B5
    string name;
    // 0x040002B6
    int indexInSource;
    // 0x040002B7
    MBBlendShapeFrame[] frames;
    // 0x0600033D  slot 65535  RVA 0x04212D5C
    public void .ctor();
  }

  // token 0x0200007A
  public class MeshChannelsCache
  {
    // 0x040002B8
    DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL;
    // 0x040002B9
    DigitalOpus.MB.Core.MB2_LightmapOptions lightmapOption;
    // 0x040002BA
    System.Collections.Generic.Dictionary<int, MeshChannels> meshID2MeshChannels;
    // 0x040002BB
    bool _disposed;
    // 0x040002BC
    UnityEngine.Vector2 _HALF_UV;
    // 0x0600033E  slot 65535  RVA 0x04215BC8
    public void .ctor(DigitalOpus.MB.Core.MB2_LogLevel ll, DigitalOpus.MB.Core.MB2_LightmapOptions lo);
    // 0x0600033F  slot 4  RVA 0x04215C60
    public virtual sealed void Dispose();
    // 0x06000340  slot 5  RVA 0x04215C70
    protected virtual void Dispose(bool disposing);
    // 0x06000341  slot 65535  RVA 0x04209498
    internal UnityEngine.Vector3[] GetVertices(UnityEngine.Mesh m);
    // 0x06000342  slot 65535  RVA 0x042095B4
    internal UnityEngine.Vector3[] GetNormals(UnityEngine.Mesh m);
    // 0x06000343  slot 65535  RVA 0x042096D0
    internal UnityEngine.Vector4[] GetTangents(UnityEngine.Mesh m);
    // 0x06000344  slot 65535  RVA 0x04216324
    internal UnityEngine.Vector2[] GetUv0Raw(UnityEngine.Mesh m);
    // 0x06000345  slot 65535  RVA 0x04216514
    internal UnityEngine.Vector2[] GetUv0Modified(UnityEngine.Mesh m);
    // 0x06000346  slot 65535  RVA 0x04204560
    internal UnityEngine.Vector2[] GetUv2Modified(UnityEngine.Mesh m);
    // 0x06000347  slot 65535  RVA 0x042041F8
    internal UnityEngine.Vector2[] GetUVChannel(int channel, UnityEngine.Mesh m);
    // 0x06000348  slot 65535  RVA 0x04209E3C
    internal UnityEngine.Color[] GetColors(UnityEngine.Mesh m);
    // 0x06000349  slot 65535  RVA 0x04213670
    internal UnityEngine.Matrix4x4[] GetBindposes(UnityEngine.Renderer r, bool isSkinnedMeshWithBones);
    // 0x0600034A  slot 65535  RVA 0x04216CB0
    internal UnityEngine.BoneWeight[] GetBoneWeights(UnityEngine.Renderer r, int numVertsInMeshBeingAdded, bool isSkinnedMeshWithBones);
    // 0x0600034B  slot 65535  RVA 0x04213844
    internal BoneWeightDataForMesh GetBoneWeightData(UnityEngine.Renderer r, int numbones, bool isSkinnedMeshWithBones);
    // 0x0600034C  slot 65535  RVA 0x04217484
    internal int[] GetTriangles(UnityEngine.Mesh m);
    // 0x0600034D  slot 65535  RVA 0x04209F58
    internal MBBlendShape[] GetBlendShapes(UnityEngine.Mesh m, int gameObjectID, UnityEngine.GameObject gameObject);
    // 0x0600034E  slot 65535  RVA 0x042166F4
    private UnityEngine.Color[] _getMeshColors(UnityEngine.Mesh m);
    // 0x0600034F  slot 65535  RVA 0x04215DC0
    private UnityEngine.Vector3[] _getMeshNormals(UnityEngine.Mesh m);
    // 0x06000350  slot 65535  RVA 0x04216068
    private UnityEngine.Vector4[] _getMeshTangents(UnityEngine.Mesh m);
    // 0x06000351  slot 65535  RVA 0x04216440
    private UnityEngine.Vector2[] _getMeshUVs(UnityEngine.Mesh m);
    // 0x06000352  slot 65535  RVA 0x04216618
    private UnityEngine.Vector2[] _getMeshUV2s(UnityEngine.Mesh m, UnityEngine.Vector2[] uv2modified);
    // 0x06000353  slot 65535  RVA 0x04216978
    public static UnityEngine.Matrix4x4[] _getBindPoses(UnityEngine.Renderer r, bool isSkinnedMeshWithBones);
    // 0x06000354  slot 65535  RVA 0x042170B4
    private static void _getBoneWeightData(BoneWeightDataForMesh bwd, UnityEngine.Renderer r, int numBones, bool isSkinnedMeshWithBones);
    // 0x06000355  slot 65535  RVA 0x04216E38
    public static UnityEngine.BoneWeight[] _getBoneWeights(UnityEngine.Renderer r, int numVertsInMeshBeingAdded, bool isSkinnedMeshWithBones);
    // 0x06000356  slot 65535  RVA 0x042175A0
    private void _generateTangents(int[] triangles, UnityEngine.Vector3[] verts, UnityEngine.Vector2[] uvs, UnityEngine.Vector3[] normals, UnityEngine.Vector4[] outTangents);
  }

  // token 0x0200007B
  public sealed struct BoneAndBindpose
  {
    // 0x040002BD
    UnityEngine.Transform bone;
    // 0x040002BE
    UnityEngine.Matrix4x4 bindPose;
    // 0x06000357  slot 65535  RVA 0x04590010
    public void .ctor(UnityEngine.Transform t, UnityEngine.Matrix4x4 bp);
    // 0x06000358  slot 0  RVA 0x04590030
    public virtual bool Equals(object obj);
    // 0x06000359  slot 2  RVA 0x0459018C
    public virtual int GetHashCode();
  }

  // token 0x0200007C
  public class MB3_MeshCombinerSimpleSubCombinerLegacy
  {
    // 0x0600035A  slot 65535  RVA 0x0420355C
    public static bool doUV2(DigitalOpus.MB.Core.MB_IMeshBakerSettings settings);
    // 0x0600035B  slot 65535  RVA 0x0420370C
    public static bool InstanceID2DGO(System.Collections.Generic.List<MB_DynamicGameObject> mbDynamicObjectsInCombinedMesh, int instanceID, MB_DynamicGameObject dgoGameObject);
    // 0x0600035C  slot 65535  RVA 0x042037FC
    public static void instance2Combined_MapAdd(System.Collections.Generic.Dictionary<UnityEngine.GameObject, MB_DynamicGameObject> _instance2combined_map, UnityEngine.GameObject gameObjectID, MB_DynamicGameObject dgo);
    // 0x0600035D  slot 65535  RVA 0x04203868
    public static void instance2Combined_MapRemove(System.Collections.Generic.Dictionary<UnityEngine.GameObject, MB_DynamicGameObject> _instance2combined_map, UnityEngine.GameObject gameObjectID);
    // 0x0600035E  slot 65535  RVA 0x042038CC
    public static void _copyUV2unchangedToSeparateRects(System.Collections.Generic.List<MB_DynamicGameObject> mbDynamicObjectsInCombinedMesh, UnityEngine.Vector2[] uv2s);
    // 0x0600035F  slot 65535  RVA 0x04203D30
    public static void _copyAndAdjustUV2FromMesh(DigitalOpus.MB.Core.MB_IMeshBakerSettings settings, MeshChannelsCache meshChannelsCache, UnityEngine.Vector2[] uv2s, MB_DynamicGameObject dgo, UnityEngine.Mesh mesh, int vertsIdx, DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL);
    // 0x06000360  slot 65535  RVA 0x04204688
    public static bool _CreateQuadMesh(DigitalOpus.MB.Core.MB3_MeshCombinerSingle combiner, int totalAddVerts, int totalDeleteVerts, int totalAddBlendShapes, int totalDeleteBlendShapes, int numResultMats, int[] totalAddSubmeshTris, int[] totalDeleteSubmeshTris, int[] _goToDelete, MB3_MeshCombinerSimpleBones boneProcessor, System.Collections.Generic.List<MB_DynamicGameObject> toAddDGOs, UnityEngine.GameObject[] _goToAdd, UVAdjuster_Atlas uvAdjuster, System.Diagnostics.Stopwatch sw);
    // 0x06000361  slot 65535  RVA 0x042049F8
    public static bool CreateQuadMesh(int totalAddVerts, int totalDeleteVerts, int totalAddBlendShapes, int totalDeleteBlendShapes, int numResultMats, int[] totalAddSubmeshTris, int[] totalDeleteSubmeshTris, int[] _goToDelete, MB3_MeshCombinerSimpleBones boneProcessor, System.Collections.Generic.List<MB_DynamicGameObject> toAddDGOs, UnityEngine.GameObject[] _goToAdd, MeshChannelsCache meshChannelCache, UVAdjuster_Atlas uvAdjuster, System.Diagnostics.Stopwatch sw, MB2_TextureBakeResults textureBakeResults, DigitalOpus.MB.Core.MB_IMeshBakerSettings settings, DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL, System.Collections.Generic.List<MB_DynamicGameObject> mbDynamicObjectsInCombinedMesh, System.Collections.Generic.List<UnityEngine.GameObject> objectsInCombinedMesh, System.Collections.Generic.Dictionary<UnityEngine.GameObject, MB_DynamicGameObject> _instance2combined_map, UnityEngine.Vector3[] verts, UnityEngine.Vector3[] normals, UnityEngine.Vector4[] tangents, UnityEngine.Vector2[] uvs, UnityEngine.Vector2[] uv2s, UnityEngine.Vector2[] uv3s, UnityEngine.Vector2[] uv4s, UnityEngine.Vector2[] uv5s, UnityEngine.Vector2[] uv6s, UnityEngine.Vector2[] uv7s, UnityEngine.Vector2[] uv8s, float[] uvsSliceIdx, UnityEngine.Color[] colors, MBBlendShape[] blendShapes, UnityEngine.Matrix4x4[] bindPoses, UnityEngine.Transform[] bones, SerializableIntArray[] submeshTris);
    // 0x06000362  slot 65535  RVA 0x04204DB4
    public static bool SetBuffers(UnityEngine.Vector3[] verts, MBBlendShape[] blendShapes, SerializableIntArray[] submeshTris, MB2_TextureBakeResults textureBakeResults, DigitalOpus.MB.Core.MB_IMeshBakerSettings settings, DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL, int totalAddVerts, int totalDeleteVerts, int totalAddBlendShapes, int totalDeleteBlendShapes, int numResultMats, int[] totalAddSubmeshTris, int[] totalDeleteSubmeshTris, int[] _goToDelete, MB3_MeshCombinerSimpleBones boneProcessor, System.Collections.Generic.List<MB_DynamicGameObject> mbDynamicObjectsInCombinedMesh, UnityEngine.Vector3[] nverts, UnityEngine.Vector3[] nnormals, UnityEngine.Vector4[] ntangents, UnityEngine.Vector2[] nuvs, UnityEngine.Vector2[] nuv2s, UnityEngine.Vector2[] nuv3s, UnityEngine.Vector2[] nuv4s, UnityEngine.Vector2[] nuv5s, UnityEngine.Vector2[] nuv6s, UnityEngine.Vector2[] nuv7s, UnityEngine.Vector2[] nuv8s, float[] nuvsSliceIdx, UnityEngine.Color[] ncolors, MBBlendShape[] nblendShapes, UnityEngine.BoneWeight[] nboneWeights, UnityEngine.Matrix4x4[] nbindPoses, UnityEngine.Transform[] nbones, SerializableIntArray[] nsubmeshTris);
    // 0x06000363  slot 65535  RVA 0x04206104
    public static bool CopyDataToBuffers(UnityEngine.Vector3[] verts, UnityEngine.Vector3[] normals, UnityEngine.Vector4[] tangents, UnityEngine.Vector2[] uvs, UnityEngine.Vector2[] uv2s, UnityEngine.Vector2[] uv3s, UnityEngine.Vector2[] uv4s, UnityEngine.Vector2[] uv5s, UnityEngine.Vector2[] uv6s, UnityEngine.Vector2[] uv7s, UnityEngine.Vector2[] uv8s, float[] uvsSliceIdx, UnityEngine.Color[] colors, MBBlendShape[] blendShapes, UnityEngine.BoneWeight[] boneWeights, UnityEngine.Matrix4x4[] bindPoses, UnityEngine.Transform[] bones, SerializableIntArray[] submeshTris, MB2_TextureBakeResults textureBakeResults, System.Collections.Generic.List<MB_DynamicGameObject> mbDynamicObjectsInCombinedMesh, System.Collections.Generic.List<UnityEngine.GameObject> objectsInCombinedMesh, DigitalOpus.MB.Core.MB_IMeshBakerSettings settings, DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL, int totalDeleteVerts, int numResultMats, MB3_MeshCombinerSimpleBones boneProcessor, System.Collections.Generic.List<MB_DynamicGameObject> toAddDGOs, UnityEngine.GameObject[] _goToAdd, MeshChannelsCache meshChannelCache, UVAdjuster_Atlas uvAdjuster, System.Diagnostics.Stopwatch sw, System.Collections.Generic.Dictionary<UnityEngine.GameObject, MB_DynamicGameObject> _instance2combined_map, UnityEngine.Vector3[] nverts, UnityEngine.Vector3[] nnormals, UnityEngine.Vector4[] ntangents, UnityEngine.Vector2[] nuvs, UnityEngine.Vector2[] nuv2s, UnityEngine.Vector2[] nuv3s, UnityEngine.Vector2[] nuv4s, UnityEngine.Vector2[] nuv5s, UnityEngine.Vector2[] nuv6s, UnityEngine.Vector2[] nuv7s, UnityEngine.Vector2[] nuv8s, float[] nuvsSliceIdx, UnityEngine.Color[] ncolors, MBBlendShape[] nblendShapes, UnityEngine.BoneWeight[] nboneWeights, UnityEngine.Matrix4x4[] nbindPoses, UnityEngine.Transform[] nbones, SerializableIntArray[] nsubmeshTris);
    // 0x06000364  slot 65535  RVA 0x04209F74
    public static bool _AddToCombined(DigitalOpus.MB.Core.MB3_MeshCombinerSingle c, int totalAddVerts, int totalDeleteVerts, int numResultMats, int totalAddBlendShapes, int totalDeleteBlendShapes, int[] totalAddSubmeshTris, int[] totalDeleteSubmeshTris, int[] _goToDelete, System.Collections.Generic.List<MB_DynamicGameObject> toAddDGOs, UnityEngine.GameObject[] _goToAdd, UVAdjuster_Atlas uvAdjuster, System.Diagnostics.Stopwatch sw);
    // 0x06000365  slot 65535  RVA 0x0420E068
    public static bool _UpdateGameObjects(DigitalOpus.MB.Core.MB3_MeshCombinerSingle combiner, System.Collections.Generic.List<MB_DynamicGameObject> dgosToUpdate, bool updateVertices, bool updateNormals, bool updateTangents, bool updateUV, bool updateUV2, bool updateUV3, bool updateUV4, bool updateUV5, bool updateUV6, bool updateUV7, bool updateUV8, bool updateColors, bool updateSkinningInfo, UVAdjuster_Atlas uVAdjuster, DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL);
    // 0x06000366  slot 65535  RVA 0x0420F1E0
    public static bool Apply(DigitalOpus.MB.Core.MB3_MeshCombinerSingle combiner, GenerateUV2Delegate uv2GenerationMethod);
    // 0x06000367  slot 65535  RVA 0x0421272C
    public static bool Apply(DigitalOpus.MB.Core.MB3_MeshCombinerSingle combiner, bool triangles, bool vertices, bool normals, bool tangents, bool uvs, bool uv2, bool uv3, bool uv4, bool colors, bool bones, bool blendShapesFlag, GenerateUV2Delegate uv2GenerationMethod);
    // 0x06000368  slot 65535  RVA 0x0420F7E8
    public static bool Apply(DigitalOpus.MB.Core.MB3_MeshCombinerSingle combiner, bool triangles, bool vertices, bool normals, bool tangents, bool uvs, bool uv2, bool uv3, bool uv4, bool uv5, bool uv6, bool uv7, bool uv8, bool colors, bool bones, bool blendShapesFlag, GenerateUV2Delegate uv2GenerationMethod);
    // 0x06000369  slot 65535  RVA 0x042127B0
    public static void ApplyShowHide(DigitalOpus.MB.Core.MB3_MeshCombinerSingle combiner);
    // 0x0600036A  slot 65535  RVA 0x04212D54
    public void .ctor();
  }

  // token 0x0200007D
  public class UVAdjuster_Atlas
  {
    // 0x040002BF
    MB2_TextureBakeResults textureBakeResults;
    // 0x040002C0
    DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL;
    // 0x040002C1
    int[] numTimesMatAppearsInAtlas;
    // 0x040002C2
    MB_MaterialAndUVRect[] matsAndSrcUVRect;
    // 0x040002C3
    bool compareNamesWhenComparingMaterials;
    // 0x0600036B  slot 65535  RVA 0x04217A88
    public void .ctor(MB2_TextureBakeResults tbr, DigitalOpus.MB.Core.MB2_LogLevel ll);
    // 0x0600036C  slot 65535  RVA 0x04217D28
    public bool MapSharedMaterialsToAtlasRects(UnityEngine.Material[] sharedMaterials, bool checkTargetSubmeshIdxsFromPreviousBake, UnityEngine.Mesh m, MeshChannelsCache meshChannelsCache, System.Collections.Generic.Dictionary<int, MeshAnalysisResult[]> meshAnalysisResultsCache, System.Collections.Specialized.OrderedDictionary sourceMats2submeshIdx_map, UnityEngine.GameObject go, MB_DynamicGameObject dgoOut);
    // 0x0600036D  slot 65535  RVA 0x042185C8
    public bool IsSameMaterialInTextureBakeResult(UnityEngine.Material a, UnityEngine.Material b);
    // 0x0600036E  slot 65535  RVA 0x042097EC
    public void _copyAndAdjustUVsFromMesh(MB2_TextureBakeResults tbr, MB_DynamicGameObject dgo, UnityEngine.Mesh mesh, int uvChannel, int vertsIdx, UnityEngine.Vector2[] uvsOut, float[] uvsSliceIdx, MeshChannelsCache meshChannelsCache);
    // 0x0600036F  slot 65535  RVA 0x042186F4
    public bool TryMapMaterialToUVRect(UnityEngine.Material mat, UnityEngine.Mesh m, int submeshIdx, int idxInResultMats, MeshChannelsCache meshChannelCache, System.Collections.Generic.Dictionary<int, MeshAnalysisResult[]> meshAnalysisCache, DigitalOpus.MB.Core.MB_TextureTilingTreatment tilingTreatment, UnityEngine.Rect rectInAtlas, UnityEngine.Rect encapsulatingRectOut, UnityEngine.Rect sourceMaterialTilingOut, int sliceIdx, string errorMsg, DigitalOpus.MB.Core.MB2_LogLevel logLevel);
  }

  // token 0x0200007E
  private sealed class <>c__DisplayClass58_0
  {
    // 0x040002C4
    UnityEngine.GameObject[] _goToAdd;
    // 0x040002C5
    int i;
    // 0x040002C6
    System.Predicate<int> <>9__0;
    // 0x06000370  slot 65535  RVA 0x0458FFA8
    public void .ctor();
    // 0x06000371  slot 65535  RVA 0x0458FFB0
    internal bool <__AddToCombined>b__0(int o);
  }

namespace DigitalOpus.MB.Core
{
  // token 0x0200006F
  public class MB3_MeshCombinerSingle : DigitalOpus.MB.Core.MB3_MeshCombiner
  {
    // 0x04000233
    System.Collections.Generic.List<UnityEngine.GameObject> objectsInCombinedMesh;
    // 0x04000234
    int lightmapIndex;
    // 0x04000235
    System.Collections.Generic.List<MB_DynamicGameObject> mbDynamicObjectsInCombinedMesh;
    // 0x04000236
    System.Collections.Generic.Dictionary<UnityEngine.GameObject, MB_DynamicGameObject> _instance2combined_map;
    // 0x04000237
    UnityEngine.Vector3[] verts;
    // 0x04000238
    UnityEngine.Vector3[] normals;
    // 0x04000239
    UnityEngine.Vector4[] tangents;
    // 0x0400023A
    UnityEngine.Vector2[] uvs;
    // 0x0400023B
    float[] uvsSliceIdx;
    // 0x0400023C
    UnityEngine.Vector2[] uv2s;
    // 0x0400023D
    UnityEngine.Vector2[] uv3s;
    // 0x0400023E
    UnityEngine.Vector2[] uv4s;
    // 0x0400023F
    UnityEngine.Vector2[] uv5s;
    // 0x04000240
    UnityEngine.Vector2[] uv6s;
    // 0x04000241
    UnityEngine.Vector2[] uv7s;
    // 0x04000242
    UnityEngine.Vector2[] uv8s;
    // 0x04000243
    UnityEngine.Color[] colors;
    // 0x04000244
    UnityEngine.Matrix4x4[] bindPoses;
    // 0x04000245
    UnityEngine.Transform[] bones;
    // 0x04000246
    MBBlendShape[] blendShapes;
    // 0x04000247
    MBBlendShape[] blendShapesInCombined;
    // 0x04000248
    SerializableIntArray[] submeshTris;
    // 0x04000249
    MeshCreationConditions _meshBirth;
    // 0x0400024A
    UnityEngine.Mesh _mesh;
    // 0x0400024B
    MeshCombiningStatus bakeStatus;
    // 0x0400024C
    DigitalOpus.MB.Core.MB_IMeshCombinerSimpleBones _boneProcessor;
    // 0x0400024D
    MeshChannelsCache _meshChannelsCache;
    // 0x0400024E
    UnityEngine.GameObject[] empty;
    // 0x0400024F
    int[] emptyIDs;
    // 0x060002BB  slot 98  RVA 0x0373B168
    protected virtual void Dispose(bool disposing);
    // 0x060002BC  slot 52  RVA 0x0373B2D4
    public virtual void set_textureBakeResults(MB2_TextureBakeResults value);
    // 0x060002BD  slot 64  RVA 0x0373B404
    public virtual void set_renderType(DigitalOpus.MB.Core.MB_RenderType value);
    // 0x060002BE  slot 54  RVA 0x0373B4C8
    public virtual void set_resultSceneObject(UnityEngine.GameObject value);
    // 0x060002BF  slot 65535  RVA 0x0373B618
    private MB_DynamicGameObject instance2Combined_MapGet(UnityEngine.GameObject gameObjectID);
    // 0x060002C0  slot 65535  RVA 0x0373B67C
    private void instance2Combined_MapAdd(UnityEngine.GameObject gameObjectID, MB_DynamicGameObject dgo);
    // 0x060002C1  slot 65535  RVA 0x0373B6E8
    private void instance2Combined_MapRemove(UnityEngine.GameObject gameObjectID);
    // 0x060002C2  slot 65535  RVA 0x0373B74C
    private bool instance2Combined_MapTryGetValue(UnityEngine.GameObject gameObjectID, MB_DynamicGameObject dgo);
    // 0x060002C3  slot 65535  RVA 0x0373B7B8
    private int instance2Combined_MapCount();
    // 0x060002C4  slot 65535  RVA 0x0373B80C
    private void instance2Combined_MapClear();
    // 0x060002C5  slot 65535  RVA 0x0373B860
    private bool instance2Combined_MapContainsKey(UnityEngine.GameObject gameObjectID);
    // 0x060002C6  slot 65535  RVA 0x0373B8C4
    private bool InstanceID2DGO(int instanceID, MB_DynamicGameObject dgoGameObject);
    // 0x060002C7  slot 107  RVA 0x0373B9B4
    public virtual int GetNumObjectsInCombined();
    // 0x060002C8  slot 106  RVA 0x0373BA00
    public virtual System.Collections.Generic.List<UnityEngine.GameObject> GetObjectsInCombined();
    // 0x060002C9  slot 65535  RVA 0x0373BA9C
    public UnityEngine.Mesh GetMesh();
    // 0x060002CA  slot 65535  RVA 0x0373BB98
    public MeshCreationConditions SetMesh(UnityEngine.Mesh m);
    // 0x060002CB  slot 65535  RVA 0x0373BC24
    public UnityEngine.Transform[] GetBones();
    // 0x060002CC  slot 99  RVA 0x0373BC2C
    public virtual int GetLightmapIndex();
    // 0x060002CD  slot 108  RVA 0x0373BD7C
    public virtual int GetNumVerticesFor(UnityEngine.GameObject go);
    // 0x060002CE  slot 109  RVA 0x0373BDC0
    public virtual int GetNumVerticesFor(int instanceID);
    // 0x060002CF  slot 65535  RVA 0x0373BDF8
    private bool _Initialize(int numResultMats);
    // 0x060002D0  slot 65535  RVA 0x0373C2A8
    private bool _collectMaterialTriangles(UnityEngine.Mesh m, MB_DynamicGameObject dgo, UnityEngine.Material[] sharedMaterials, System.Collections.Specialized.OrderedDictionary sourceMats2submeshIdx_map);
    // 0x060002D1  slot 65535  RVA 0x0373C930
    private bool _collectOutOfBoundsUVRects2(UnityEngine.Mesh m, MB_DynamicGameObject dgo, UnityEngine.Material[] sharedMaterials, System.Collections.Specialized.OrderedDictionary sourceMats2submeshIdx_map, System.Collections.Generic.Dictionary<int, MeshAnalysisResult[]> meshAnalysisResults);
    // 0x060002D2  slot 65535  RVA 0x0373CC7C
    private bool _validateTextureBakeResults();
    // 0x060002D3  slot 65535  RVA 0x0373CEE8
    internal bool _ShowHide(UnityEngine.GameObject[] goToShow, UnityEngine.GameObject[] goToHide);
    // 0x060002D4  slot 65535  RVA 0x0373D1D8
    internal bool _AddToCombined(UnityEngine.GameObject[] goToAdd, int[] goToDelete, bool disableRendererInSource);
    // 0x060002D5  slot 65535  RVA 0x0373E748
    internal bool __AddToCombined(UnityEngine.GameObject[] _goToAdd, int[] _goToDelete, bool disableRendererInSource, int numResultMats, System.Collections.Specialized.OrderedDictionary sourceMats2submeshIdx_map, System.Diagnostics.Stopwatch sw);
    // 0x060002D6  slot 65535  RVA 0x0373FDD8
    private UnityEngine.Transform[] _getBones(UnityEngine.Renderer r, bool isSkinnedMeshWithBones);
    // 0x060002D7  slot 112  RVA 0x0373FDEC
    public virtual bool Apply(GenerateUV2Delegate uv2GenerationMethod);
    // 0x060002D8  slot 128  RVA 0x0373FDF4
    public virtual void ApplyShowHide();
    // 0x060002D9  slot 114  RVA 0x0373FE3C
    public virtual bool Apply(bool triangles, bool vertices, bool normals, bool tangents, bool uvs, bool uv2, bool uv3, bool uv4, bool colors, bool bones, bool blendShapesFlag, GenerateUV2Delegate uv2GenerationMethod);
    // 0x060002DA  slot 113  RVA 0x0373FE94
    public virtual bool Apply(bool triangles, bool vertices, bool normals, bool tangents, bool uvs, bool uv2, bool uv3, bool uv4, bool uv5, bool uv6, bool uv7, bool uv8, bool colors, bool bones, bool blendShapesFlag, GenerateUV2Delegate uv2GenerationMethod);
    // 0x060002DB  slot 117  RVA 0x0373FF1C
    public virtual bool UpdateGameObjects(UnityEngine.GameObject[] gos, bool recalcBounds, bool updateVertices, bool updateNormals, bool updateTangents, bool updateUV, bool updateUV2, bool updateUV3, bool updateUV4, bool updateColors, bool updateSkinningInfo);
    // 0x060002DC  slot 118  RVA 0x0374067C
    public virtual bool UpdateGameObjects(UnityEngine.GameObject[] gos, bool recalcBounds, bool updateVertices, bool updateNormals, bool updateTangents, bool updateUV, bool updateUV2, bool updateUV3, bool updateUV4, bool updateUV5, bool updateUV6, bool updateUV7, bool updateUV8, bool updateColors, bool updateSkinningInfo);
    // 0x060002DD  slot 65535  RVA 0x0373FF94
    internal bool _UpdateGameObjects(UnityEngine.GameObject[] gos, bool recalcBounds, bool updateVertices, bool updateNormals, bool updateTangents, bool updateUV, bool updateUV2, bool updateUV3, bool updateUV4, bool updateUV5, bool updateUV6, bool updateUV7, bool updateUV8, bool updateColors, bool updateSkinningInfo);
    // 0x060002DE  slot 65535  RVA 0x037406F8
    private bool __UpdateGameObjects(UnityEngine.GameObject[] gos, bool recalcBounds, bool updateVertices, bool updateNormals, bool updateTangents, bool updateUV, bool updateUV2, bool updateUV3, bool updateUV4, bool updateUV5, bool updateUV6, bool updateUV7, bool updateUV8, bool updateColors, bool updateSkinningInfo, System.Collections.Generic.Dictionary<int, MeshAnalysisResult[]> meshAnalysisResultsCache, System.Collections.Specialized.OrderedDictionary sourceMats2submeshIdx_map, UVAdjuster_Atlas uVAdjuster);
    // 0x060002DF  slot 65535  RVA 0x03740C10
    public bool ShowHideGameObjects(UnityEngine.GameObject[] toShow, UnityEngine.GameObject[] toHide);
    // 0x060002E0  slot 119  RVA 0x03740D18
    public virtual bool AddDeleteGameObjects(UnityEngine.GameObject[] gos, UnityEngine.GameObject[] deleteGOs, bool disableRendererInSource);
    // 0x060002E1  slot 120  RVA 0x03740F2C
    public virtual bool AddDeleteGameObjectsByID(UnityEngine.GameObject[] gos, int[] deleteGOinstanceIDs, bool disableRendererInSource);
    // 0x060002E2  slot 121  RVA 0x037418A4
    public virtual bool CombinedMeshContains(UnityEngine.GameObject go);
    // 0x060002E3  slot 100  RVA 0x03741908
    public virtual void ClearBuffers();
    // 0x060002E4  slot 65535  RVA 0x0373BB24
    private UnityEngine.Mesh _NewMesh();
    // 0x060002E5  slot 101  RVA 0x03741C8C
    public virtual void ClearMesh();
    // 0x060002E6  slot 102  RVA 0x03741D30
    public virtual void ClearMesh(DigitalOpus.MB.Core.MB2_EditorMethodsInterface editorMethods);
    // 0x060002E7  slot 103  RVA 0x03741D40
    internal abstract void _DisposeRuntimeCreated();
    // 0x060002E8  slot 104  RVA 0x03741E00
    public virtual void DestroyMesh();
    // 0x060002E9  slot 105  RVA 0x03741FA0
    public virtual void DestroyMeshEditor(DigitalOpus.MB.Core.MB2_EditorMethodsInterface editorMethods);
    // 0x060002EA  slot 65535  RVA 0x0373DFF4
    public bool ValidateTargRendererAndMeshAndResultSceneObj();
    // 0x060002EB  slot 65535  RVA 0x0373E4EC
    private System.Collections.Specialized.OrderedDictionary BuildSourceMatsToSubmeshIdxMap(int numResultMats);
    // 0x060002EC  slot 65535  RVA 0x03742194
    internal UnityEngine.Renderer BuildSceneHierarchPreBake(DigitalOpus.MB.Core.MB3_MeshCombinerSingle mom, UnityEngine.GameObject root, UnityEngine.Mesh m, bool createNewChild, UnityEngine.GameObject[] objsToBeAdded);
    // 0x060002ED  slot 65535  RVA 0x03742C6C
    private static void _ConfigureSceneHierarch(DigitalOpus.MB.Core.MB3_MeshCombinerSingle mom, UnityEngine.GameObject root, UnityEngine.MeshRenderer mr, UnityEngine.MeshFilter mf, UnityEngine.SkinnedMeshRenderer smr, UnityEngine.Mesh m, UnityEngine.GameObject[] objsToBeAdded);
    // 0x060002EE  slot 65535  RVA 0x0374168C
    private void _SetLightmapIndexIfPreserveLightmapping(UnityEngine.Renderer tr);
    // 0x060002EF  slot 65535  RVA 0x03741574
    public void BuildSceneMeshObject(UnityEngine.GameObject[] gos, bool createNewChild);
    // 0x060002F0  slot 65535  RVA 0x0373FCF4
    private bool IsMirrored(UnityEngine.Matrix4x4 tm);
    // 0x060002F1  slot 124  RVA 0x037430E0
    public virtual void CheckIntegrity();
    // 0x060002F2  slot 127  RVA 0x03743334
    public virtual System.Collections.Generic.List<UnityEngine.Material> GetMaterialsOnTargetRenderer();
    // 0x060002F3  slot 65535  RVA 0x0374342C
    public static MBBlendShape[] GetBlendShapes(UnityEngine.Mesh m, int gameObjectID, UnityEngine.GameObject gameObject, System.Collections.Generic.Dictionary<int, MeshChannels> meshID2MeshChannels);
    // 0x060002F4  slot 65535  RVA 0x0374394C
    private static void ApplyBlendShapeFramesToMeshAndBuildMap(DigitalOpus.MB.Core.MB3_MeshCombinerSingle combiner);
    // 0x060002F5  slot 65535  RVA 0x03743F10
    private static string ConvertBlendShapeNameToOutputName(string bs);
    // 0x060002F6  slot 65535  RVA 0x03744250
    private static void ApplyBlendShapeFramesToMeshAndBuildMap_MergeBlendShapesWithTheSameName(DigitalOpus.MB.Core.MB3_MeshCombinerSingle combiner);
    // 0x060002F7  slot 65535  RVA 0x03744034
    private static void BuildSrcShape2CombinedMap(DigitalOpus.MB.Core.MB3_MeshCombinerSingle combiner, DigitalOpus.MB.Core.SerializableSourceBlendShape2Combined map, MBBlendShape[] bs);
    // 0x060002F8  slot 110  RVA 0x03744EFC
    public virtual System.Collections.Generic.Dictionary<MBBlendShapeKey, MBBlendShapeValue> BuildSourceBlendShapeToCombinedIndexMap();
    // 0x060002F9  slot 65535  RVA 0x03743FB4
    private static void _ZeroArray(UnityEngine.Vector3[] arr, int idx, int length);
    // 0x060002FA  slot 122  RVA 0x03745034
    public virtual void UpdateSkinnedMeshApproximateBounds();
    // 0x060002FB  slot 123  RVA 0x03745044
    public virtual void UpdateSkinnedMeshApproximateBoundsFromBones();
    // 0x060002FC  slot 125  RVA 0x03745378
    public virtual void UpdateSkinnedMeshApproximateBoundsFromBounds();
    // 0x060002FD  slot 65535  RVA 0x037456B8
    private static int _numNonZeroLengthSubmeshTris(SerializableIntArray[] subTris);
    // 0x060002FE  slot 65535  RVA 0x03745730
    private static void _updateMaterialsOnTargetRenderer(MB2_TextureBakeResults textureBakeResults, UnityEngine.Renderer targetRenderer, SerializableIntArray[] subTris, int numNonZeroLengthSubmeshTris);
    // 0x060002FF  slot 65535  RVA 0x037458D0
    private static SerializableIntArray[] GetSubmeshTrisWithShowHideApplied(DigitalOpus.MB.Core.MB3_MeshCombinerSingle combiner);
    // 0x06000300  slot 65535  RVA 0x03745CA4
    public void .ctor();
    // 0x17000067
    public void textureBakeResults { get; set; }
    // 0x17000068
    public void renderType { get; set; }
    // 0x17000069
    public void resultSceneObject { get; set; }
  }
}

  // token 0x02000080
  public class CombinedMesh
  {
    // 0x040002CC
    DigitalOpus.MB.Core.MB3_MeshCombinerSingle combinedMesh;
    // 0x040002CD
    int extraSpace;
    // 0x040002CE
    int numVertsInListToDelete;
    // 0x040002CF
    int numVertsInListToAdd;
    // 0x040002D0
    System.Collections.Generic.List<UnityEngine.GameObject> gosToAdd;
    // 0x040002D1
    System.Collections.Generic.List<int> gosToDelete;
    // 0x040002D2
    System.Collections.Generic.List<UnityEngine.GameObject> gosToUpdate;
    // 0x040002D3
    bool isDirty;
    // 0x06000398  slot 65535  RVA 0x04219128
    public void .ctor(int maxNumVertsInMesh, UnityEngine.GameObject resultSceneObject, DigitalOpus.MB.Core.MB2_LogLevel ll);
    // 0x06000399  slot 65535  RVA 0x04219290
    public bool isEmpty();
  }

namespace DigitalOpus.MB.Core
{
  // token 0x0200007F
  public class MB3_MultiMeshCombiner : DigitalOpus.MB.Core.MB3_MeshCombiner
  {
    // 0x040002C7
    UnityEngine.GameObject[] empty;
    // 0x040002C8
    int[] emptyIDs;
    // 0x040002C9
    System.Collections.Generic.Dictionary<int, CombinedMesh> obj2MeshCombinerMap;
    // 0x040002CA
    System.Collections.Generic.List<CombinedMesh> meshCombiners;
    // 0x040002CB
    int _maxVertsInMesh;
    // 0x06000372  slot 57  RVA 0x037464DC
    public virtual DigitalOpus.MB.Core.MB2_LogLevel get_LOG_LEVEL();
    // 0x06000373  slot 58  RVA 0x037464E4
    public virtual void set_LOG_LEVEL(DigitalOpus.MB.Core.MB2_LogLevel value);
    // 0x06000374  slot 50  RVA 0x037465A0
    public virtual void set_validationLevel(DigitalOpus.MB.Core.MB2_ValidationLevel value);
    // 0x06000375  slot 49  RVA 0x0374665C
    public virtual DigitalOpus.MB.Core.MB2_ValidationLevel get_validationLevel();
    // 0x06000376  slot 65535  RVA 0x03746664
    public int get_maxVertsInMesh();
    // 0x06000377  slot 65535  RVA 0x0374666C
    public void set_maxVertsInMesh(int value);
    // 0x06000378  slot 107  RVA 0x037467E8
    public virtual int GetNumObjectsInCombined();
    // 0x06000379  slot 108  RVA 0x0374683C
    public virtual int GetNumVerticesFor(UnityEngine.GameObject go);
    // 0x0600037A  slot 109  RVA 0x037468F0
    public virtual int GetNumVerticesFor(int gameObjectID);
    // 0x0600037B  slot 106  RVA 0x03746990
    public virtual System.Collections.Generic.List<UnityEngine.GameObject> GetObjectsInCombined();
    // 0x0600037C  slot 99  RVA 0x03746AB0
    public virtual int GetLightmapIndex();
    // 0x0600037D  slot 121  RVA 0x03746B40
    public virtual bool CombinedMeshContains(UnityEngine.GameObject go);
    // 0x0600037E  slot 65535  RVA 0x03746BB8
    private bool _validateTextureBakeResults();
    // 0x0600037F  slot 112  RVA 0x03746D1C
    public virtual bool Apply(GenerateUV2Delegate uv2GenerationMethod);
    // 0x06000380  slot 114  RVA 0x03746F04
    public virtual bool Apply(bool triangles, bool vertices, bool normals, bool tangents, bool uvs, bool uv2, bool uv3, bool uv4, bool colors, bool bones, bool blendShapeFlag, GenerateUV2Delegate uv2GenerationMethod);
    // 0x06000381  slot 113  RVA 0x03746F94
    public virtual bool Apply(bool triangles, bool vertices, bool normals, bool tangents, bool uvs, bool uv2, bool uv3, bool uv4, bool uv5, bool uv6, bool uv7, bool uv8, bool colors, bool bones, bool blendShapesFlag, GenerateUV2Delegate uv2GenerationMethod);
    // 0x06000382  slot 122  RVA 0x03747230
    public virtual void UpdateSkinnedMeshApproximateBounds();
    // 0x06000383  slot 123  RVA 0x037472E0
    public virtual void UpdateSkinnedMeshApproximateBoundsFromBones();
    // 0x06000384  slot 125  RVA 0x03747390
    public virtual void UpdateSkinnedMeshApproximateBoundsFromBounds();
    // 0x06000385  slot 117  RVA 0x03747440
    public virtual bool UpdateGameObjects(UnityEngine.GameObject[] gos, bool recalcBounds, bool updateVertices, bool updateNormals, bool updateTangents, bool updateUV, bool updateUV2, bool updateUV3, bool updateUV4, bool updateColors, bool updateSkinningInfo);
    // 0x06000386  slot 118  RVA 0x037474C8
    public virtual bool UpdateGameObjects(UnityEngine.GameObject[] gos, bool recalcBounds, bool updateVertices, bool updateNormals, bool updateTangents, bool updateUV, bool updateUV2, bool updateUV3, bool updateUV4, bool updateUV5, bool updateUV6, bool updateUV7, bool updateUV8, bool updateColors, bool updateSkinningInfo);
    // 0x06000387  slot 119  RVA 0x03747A08
    public virtual bool AddDeleteGameObjects(UnityEngine.GameObject[] gos, UnityEngine.GameObject[] deleteGOs, bool disableRendererInSource);
    // 0x06000388  slot 120  RVA 0x03747C1C
    public virtual bool AddDeleteGameObjectsByID(UnityEngine.GameObject[] gos, int[] deleteGOinstanceIDs, bool disableRendererInSource);
    // 0x06000389  slot 65535  RVA 0x037481A8
    private bool _validate(UnityEngine.GameObject[] gos, int[] deleteGOinstanceIDs);
    // 0x0600038A  slot 65535  RVA 0x0374876C
    private void _distributeAmongBakers(UnityEngine.GameObject[] gos, int[] deleteGOinstanceIDs);
    // 0x0600038B  slot 65535  RVA 0x03749128
    private bool _bakeStep1(UnityEngine.GameObject[] gos, int[] deleteGOinstanceIDs, bool disableRendererInSource);
    // 0x0600038C  slot 110  RVA 0x0374A264
    public virtual System.Collections.Generic.Dictionary<MBBlendShapeKey, MBBlendShapeValue> BuildSourceBlendShapeToCombinedIndexMap();
    // 0x0600038D  slot 100  RVA 0x0374A5E4
    public virtual void ClearBuffers();
    // 0x0600038E  slot 101  RVA 0x0374A6B8
    public virtual void ClearMesh();
    // 0x0600038F  slot 102  RVA 0x0374A6C8
    public virtual void ClearMesh(DigitalOpus.MB.Core.MB2_EditorMethodsInterface editorMethods);
    // 0x06000390  slot 103  RVA 0x0374A6D8
    internal abstract void _DisposeRuntimeCreated();
    // 0x06000391  slot 104  RVA 0x0374A788
    public virtual void DestroyMesh();
    // 0x06000392  slot 105  RVA 0x0374A9A0
    public virtual void DestroyMeshEditor(DigitalOpus.MB.Core.MB2_EditorMethodsInterface editorMethods);
    // 0x06000393  slot 65535  RVA 0x03749F08
    private void _setMBValues(DigitalOpus.MB.Core.MB3_MeshCombinerSingle targ);
    // 0x06000394  slot 127  RVA 0x0374AB34
    public virtual System.Collections.Generic.List<UnityEngine.Material> GetMaterialsOnTargetRenderer();
    // 0x06000395  slot 124  RVA 0x0374AC94
    public virtual void CheckIntegrity();
    // 0x06000396  slot 65535  RVA 0x037463E8
    public void .ctor();
    // 0x06000397  slot 65535  RVA 0x0374AD80
    private static void .cctor();
    // 0x1700006A
    public T LOG_LEVEL { get; set; }
    // 0x1700006B
    public T validationLevel { get; set; }
    // 0x1700006C
    public T maxVertsInMesh { get; set; }
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x02000081
  public class PriorityQueue`2
  {
    // 0x040002D4
    System.Collections.Generic.List<System.Collections.Generic.KeyValuePair<TPriority, TValue>> _baseHeap;
    // 0x040002D5
    System.Collections.Generic.IComparer<TPriority> _comparer;
    // 0x0600039A  slot 65535  no body
    public void .ctor();
    // 0x0600039B  slot 65535  no body
    public void .ctor(int capacity);
    // 0x0600039C  slot 65535  no body
    public void .ctor(int capacity, System.Collections.Generic.IComparer<TPriority> comparer);
    // 0x0600039D  slot 65535  no body
    public void .ctor(System.Collections.Generic.IComparer<TPriority> comparer);
    // 0x0600039E  slot 65535  no body
    public void .ctor(System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TPriority, TValue>> data);
    // 0x0600039F  slot 65535  no body
    public void .ctor(System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TPriority, TValue>> data, System.Collections.Generic.IComparer<TPriority> comparer);
    // 0x060003A0  slot 65535  no body
    public static DigitalOpus.MB.Core.PriorityQueue<TPriority, TValue> MergeQueues(DigitalOpus.MB.Core.PriorityQueue<TPriority, TValue> pq1, DigitalOpus.MB.Core.PriorityQueue<TPriority, TValue> pq2);
    // 0x060003A1  slot 65535  no body
    public static DigitalOpus.MB.Core.PriorityQueue<TPriority, TValue> MergeQueues(DigitalOpus.MB.Core.PriorityQueue<TPriority, TValue> pq1, DigitalOpus.MB.Core.PriorityQueue<TPriority, TValue> pq2, System.Collections.Generic.IComparer<TPriority> comparer);
    // 0x060003A2  slot 65535  no body
    public void Enqueue(TPriority priority, TValue value);
    // 0x060003A3  slot 65535  no body
    public System.Collections.Generic.KeyValuePair<TPriority, TValue> Dequeue();
    // 0x060003A4  slot 65535  no body
    public TValue DequeueValue();
    // 0x060003A5  slot 65535  no body
    public System.Collections.Generic.KeyValuePair<TPriority, TValue> Peek();
    // 0x060003A6  slot 65535  no body
    public TValue PeekValue();
    // 0x060003A7  slot 65535  no body
    public bool get_IsEmpty();
    // 0x060003A8  slot 65535  no body
    private void ExchangeElements(int pos1, int pos2);
    // 0x060003A9  slot 65535  no body
    private void Insert(TPriority priority, TValue value);
    // 0x060003AA  slot 65535  no body
    private int HeapifyFromEndToBeginning(int pos);
    // 0x060003AB  slot 65535  no body
    private void DeleteRoot();
    // 0x060003AC  slot 65535  no body
    private void HeapifyFromBeginningToEnd(int pos);
    // 0x060003AD  slot 6  no body
    public virtual sealed void Add(System.Collections.Generic.KeyValuePair<TPriority, TValue> item);
    // 0x060003AE  slot 7  no body
    public virtual sealed void Clear();
    // 0x060003AF  slot 8  no body
    public virtual sealed bool Contains(System.Collections.Generic.KeyValuePair<TPriority, TValue> item);
    // 0x060003B0  slot 65535  no body
    public bool TryFindValue(TPriority item, TValue foundVersion);
    // 0x060003B1  slot 4  no body
    public virtual sealed int get_Count();
    // 0x060003B2  slot 9  no body
    public virtual sealed void CopyTo(System.Collections.Generic.KeyValuePair<TPriority, TValue>[] array, int arrayIndex);
    // 0x060003B3  slot 5  no body
    public virtual sealed bool get_IsReadOnly();
    // 0x060003B4  slot 10  no body
    public virtual sealed bool Remove(System.Collections.Generic.KeyValuePair<TPriority, TValue> item);
    // 0x060003B5  slot 11  no body
    public virtual sealed System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<TPriority, TValue>> GetEnumerator();
    // 0x060003B6  slot 12  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x1700006D
    public ArrayType IsEmpty { get; set; }
    // 0x1700006E
    public ReturnType Count { get; set; }
    // 0x1700006F
    public ReturnType IsReadOnly { get; set; }
  }
}

  // token 0x02000083
  public sealed struct ShaderThatSharesTiling
  {
    // 0x040002D8
    string shadername;
    // 0x040002D9
    bool allPropsShareTiling;
    // 0x040002DA
    string tilingTexturePropName;
  }

namespace DigitalOpus.MB.Core
{
  // token 0x02000082
  public class MB3_ShadersThatShareTiling
  {
    // 0x040002D6
    DigitalOpus.MB.Core.MB3_ShadersThatShareTiling _singleton;
    // 0x040002D7
    System.Collections.Generic.Dictionary<string, ShaderThatSharesTiling> shadersThatShareTiling;
    // 0x060003B7  slot 65535  RVA 0x0374AE18
    public static DigitalOpus.MB.Core.MB3_ShadersThatShareTiling GetShadersThatShareTiling();
    // 0x060003B8  slot 65535  RVA 0x0374B1B8
    public static void GetScaleAndOffsetForTextureProp(UnityEngine.Material m, string texturePropName, UnityEngine.Vector2 offset, UnityEngine.Vector2 scale);
    // 0x060003B9  slot 65535  RVA 0x0374AE78
    private static void Init();
    // 0x060003BA  slot 65535  RVA 0x0374B2D0
    public void .ctor();
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x02000084
  public sealed struct DVector2
  {
    // 0x040002DB
    double epsilon;
    // 0x040002DC
    double x;
    // 0x040002DD
    double y;
    // 0x060003BB  slot 65535  RVA 0x03F41E48
    public static DigitalOpus.MB.Core.DVector2 Subtract(DigitalOpus.MB.Core.DVector2 a, DigitalOpus.MB.Core.DVector2 b);
    // 0x060003BC  slot 65535  RVA 0x03F4194C
    public void .ctor(double xx, double yy);
    // 0x060003BD  slot 65535  RVA 0x03F41E54
    public void .ctor(DigitalOpus.MB.Core.DVector2 r);
    // 0x060003BE  slot 65535  RVA 0x03F41E5C
    public UnityEngine.Vector2 GetVector2();
    // 0x060003BF  slot 65535  RVA 0x03F41E6C
    public bool IsContainedIn(DigitalOpus.MB.Core.DRect r);
    // 0x060003C0  slot 65535  RVA 0x03F41EAC
    public bool IsContainedInWithMargin(DigitalOpus.MB.Core.DRect r);
    // 0x060003C1  slot 3  RVA 0x03F41FF0
    public virtual string ToString();
    // 0x060003C2  slot 65535  RVA 0x03F4209C
    public string ToString(string formatS);
    // 0x060003C3  slot 65535  RVA 0x03F42124
    public static double Distance(DigitalOpus.MB.Core.DVector2 a, DigitalOpus.MB.Core.DVector2 b);
    // 0x060003C4  slot 65535  RVA 0x03F421D4
    private static void .cctor();
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x02000085
  public sealed struct DRect
  {
    // 0x040002DE
    double x;
    // 0x040002DF
    double y;
    // 0x040002E0
    double width;
    // 0x040002E1
    double height;
    // 0x060003C5  slot 65535  RVA 0x03F41830
    public void .ctor(UnityEngine.Rect r);
    // 0x060003C6  slot 65535  RVA 0x03F418AC
    public void .ctor(UnityEngine.Vector2 o, UnityEngine.Vector2 s);
    // 0x060003C7  slot 65535  RVA 0x03F418C8
    public void .ctor(DigitalOpus.MB.Core.DRect r);
    // 0x060003C8  slot 65535  RVA 0x03F418D4
    public void .ctor(float xx, float yy, float w, float h);
    // 0x060003C9  slot 65535  RVA 0x03F418F0
    public void .ctor(double xx, double yy, double w, double h);
    // 0x060003CA  slot 65535  RVA 0x03F418FC
    public UnityEngine.Rect GetRect();
    // 0x060003CB  slot 65535  RVA 0x03F41944
    public DigitalOpus.MB.Core.DVector2 get_minD();
    // 0x060003CC  slot 65535  RVA 0x03F41954
    public DigitalOpus.MB.Core.DVector2 get_maxD();
    // 0x060003CD  slot 65535  RVA 0x03F41964
    public UnityEngine.Vector2 get_min();
    // 0x060003CE  slot 65535  RVA 0x03F41974
    public UnityEngine.Vector2 get_max();
    // 0x060003CF  slot 65535  RVA 0x03F41988
    public UnityEngine.Vector2 get_size();
    // 0x060003D0  slot 65535  RVA 0x03F41998
    public DigitalOpus.MB.Core.DVector2 get_center();
    // 0x060003D1  slot 0  RVA 0x03F419B0
    public virtual bool Equals(object obj);
    // 0x060003D2  slot 65535  RVA 0x03F41A78
    public static bool op_Equality(DigitalOpus.MB.Core.DRect a, DigitalOpus.MB.Core.DRect b);
    // 0x060003D3  slot 65535  RVA 0x03F41B10
    public static bool op_Inequality(DigitalOpus.MB.Core.DRect a, DigitalOpus.MB.Core.DRect b);
    // 0x060003D4  slot 3  RVA 0x03F41BAC
    public virtual string ToString();
    // 0x060003D5  slot 65535  RVA 0x03F41D48
    public void Expand(float amt);
    // 0x060003D6  slot 65535  RVA 0x03F41D70
    public bool Encloses(DigitalOpus.MB.Core.DRect smallToTestIfFits);
    // 0x060003D7  slot 2  RVA 0x03F41DE0
    public virtual int GetHashCode();
    // 0x17000070
    public T minD { get; set; }
    // 0x17000071
    public T maxD { get; set; }
    // 0x17000072
    public T min { get; set; }
    // 0x17000073
    public T max { get; set; }
    // 0x17000074
    public T size { get; set; }
    // 0x17000075
    public T center { get; set; }
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x02000086
  public class MB3_UVTransformUtility
  {
    // 0x060003D8  slot 65535  RVA 0x03CE002C
    public static void Test();
    // 0x060003D9  slot 65535  RVA 0x03CE035C
    public static float TransformX(DigitalOpus.MB.Core.DRect r, double x);
    // 0x060003DA  slot 65535  RVA 0x03CD3B28
    public static DigitalOpus.MB.Core.DRect CombineTransforms(DigitalOpus.MB.Core.DRect r1, DigitalOpus.MB.Core.DRect r2);
    // 0x060003DB  slot 65535  RVA 0x03CE036C
    public static UnityEngine.Rect CombineTransforms(UnityEngine.Rect r1, UnityEngine.Rect r2);
    // 0x060003DC  slot 65535  RVA 0x03CD3B00
    public static DigitalOpus.MB.Core.DRect InverseTransform(DigitalOpus.MB.Core.DRect t);
    // 0x060003DD  slot 65535  RVA 0x03CD3B84
    public static DigitalOpus.MB.Core.DRect GetShiftTransformToFitBinA(DigitalOpus.MB.Core.DRect A, DigitalOpus.MB.Core.DRect B);
    // 0x060003DE  slot 65535  RVA 0x03CD58FC
    public static DigitalOpus.MB.Core.DRect GetEncapsulatingRectShifted(DigitalOpus.MB.Core.DRect uvRect1, DigitalOpus.MB.Core.DRect willBeIn);
    // 0x060003DF  slot 65535  RVA 0x03CE0484
    public static DigitalOpus.MB.Core.DRect GetEncapsulatingRect(DigitalOpus.MB.Core.DRect uvRect1, DigitalOpus.MB.Core.DRect uvRect2);
    // 0x060003E0  slot 65535  RVA 0x03CE0520
    public static bool RectContainsShifted(DigitalOpus.MB.Core.DRect bucket, DigitalOpus.MB.Core.DRect tryFit);
    // 0x060003E1  slot 65535  RVA 0x03CE0674
    public static bool RectContainsShifted(UnityEngine.Rect bucket, UnityEngine.Rect tryFit);
    // 0x060003E2  slot 65535  RVA 0x03CE092C
    public static bool LineSegmentContainsShifted(float bucketOffset, float bucketLength, float tryFitOffset, float tryFitLength);
    // 0x060003E3  slot 65535  RVA 0x03CE0A20
    public static bool RectContains(DigitalOpus.MB.Core.DRect bigRect, DigitalOpus.MB.Core.DRect smallToTestIfFits);
    // 0x060003E4  slot 65535  RVA 0x03CE079C
    public static bool RectContains(UnityEngine.Rect bigRect, UnityEngine.Rect smallToTestIfFits);
    // 0x060003E5  slot 65535  RVA 0x03CE033C
    public static UnityEngine.Vector2 TransformPoint(DigitalOpus.MB.Core.DRect r, UnityEngine.Vector2 p);
    // 0x060003E6  slot 65535  RVA 0x03CE0AC0
    public static DigitalOpus.MB.Core.DVector2 TransformPoint(DigitalOpus.MB.Core.DRect r, DigitalOpus.MB.Core.DVector2 p);
    // 0x060003E7  slot 65535  RVA 0x03CE0B04
    public void .ctor();
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x02000087
  public class MB_BlendShape2CombinedMap : UnityEngine.MonoBehaviour
  {
    // 0x040002E2
    DigitalOpus.MB.Core.SerializableSourceBlendShape2Combined srcToCombinedMap;
    // 0x060003E8  slot 65535  RVA 0x03CE450C
    public DigitalOpus.MB.Core.SerializableSourceBlendShape2Combined GetMap();
    // 0x060003E9  slot 65535  RVA 0x03CE4574
    public void .ctor();
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x02000088
  public class MB_DefaultMeshAssignCustomizer : UnityEngine.ScriptableObject
  {
    // 0x060003EA  slot 13  RVA 0x03CE457C
    public virtual void meshAssign_UV0(int channel, DigitalOpus.MB.Core.MB_IMeshBakerSettings settings, MB2_TextureBakeResults textureBakeResults, UnityEngine.Mesh mesh, UnityEngine.Vector2[] uvs, float[] sliceIndexes);
    // 0x060003EB  slot 14  RVA 0x03CE459C
    public virtual void meshAssign_UV2(int channel, DigitalOpus.MB.Core.MB_IMeshBakerSettings settings, MB2_TextureBakeResults textureBakeResults, UnityEngine.Mesh mesh, UnityEngine.Vector2[] uvs, float[] sliceIndexes);
    // 0x060003EC  slot 15  RVA 0x03CE45BC
    public virtual void meshAssign_UV3(int channel, DigitalOpus.MB.Core.MB_IMeshBakerSettings settings, MB2_TextureBakeResults textureBakeResults, UnityEngine.Mesh mesh, UnityEngine.Vector2[] uvs, float[] sliceIndexes);
    // 0x060003ED  slot 16  RVA 0x03CE45DC
    public virtual void meshAssign_UV4(int channel, DigitalOpus.MB.Core.MB_IMeshBakerSettings settings, MB2_TextureBakeResults textureBakeResults, UnityEngine.Mesh mesh, UnityEngine.Vector2[] uvs, float[] sliceIndexes);
    // 0x060003EE  slot 17  RVA 0x03CE45FC
    public virtual void meshAssign_UV5(int channel, DigitalOpus.MB.Core.MB_IMeshBakerSettings settings, MB2_TextureBakeResults textureBakeResults, UnityEngine.Mesh mesh, UnityEngine.Vector2[] uvs, float[] sliceIndexes);
    // 0x060003EF  slot 18  RVA 0x03CE461C
    public virtual void meshAssign_UV6(int channel, DigitalOpus.MB.Core.MB_IMeshBakerSettings settings, MB2_TextureBakeResults textureBakeResults, UnityEngine.Mesh mesh, UnityEngine.Vector2[] uvs, float[] sliceIndexes);
    // 0x060003F0  slot 19  RVA 0x03CE463C
    public virtual void meshAssign_UV7(int channel, DigitalOpus.MB.Core.MB_IMeshBakerSettings settings, MB2_TextureBakeResults textureBakeResults, UnityEngine.Mesh mesh, UnityEngine.Vector2[] uvs, float[] sliceIndexes);
    // 0x060003F1  slot 20  RVA 0x03CE465C
    public virtual void meshAssign_UV8(int channel, DigitalOpus.MB.Core.MB_IMeshBakerSettings settings, MB2_TextureBakeResults textureBakeResults, UnityEngine.Mesh mesh, UnityEngine.Vector2[] uvs, float[] sliceIndexes);
    // 0x060003F2  slot 21  RVA 0x03CE467C
    public virtual void meshAssign_colors(DigitalOpus.MB.Core.MB_IMeshBakerSettings settings, MB2_TextureBakeResults textureBakeResults, UnityEngine.Mesh mesh, UnityEngine.Color[] colors, float[] sliceIndexes);
    // 0x060003F3  slot 65535  RVA 0x03CE469C
    public static void DefaultDelegateAssignMeshColors(DigitalOpus.MB.Core.MB_IMeshBakerSettings settings, MB2_TextureBakeResults textureBakeResults, UnityEngine.Mesh mesh, UnityEngine.Color[] colors, float[] sliceIndexes);
    // 0x060003F4  slot 65535  RVA 0x03CE46BC
    public void .ctor();
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x02000089
  public interface IAssignToMeshCustomizer
  {
    // 0x060003F5  slot 0  no body
    public virtual void meshAssign_UV0(int channel, DigitalOpus.MB.Core.MB_IMeshBakerSettings settings, MB2_TextureBakeResults textureBakeResults, UnityEngine.Mesh mesh, UnityEngine.Vector2[] uvs, float[] sliceIndexes);
    // 0x060003F6  slot 1  no body
    public virtual void meshAssign_UV2(int channel, DigitalOpus.MB.Core.MB_IMeshBakerSettings settings, MB2_TextureBakeResults textureBakeResults, UnityEngine.Mesh mesh, UnityEngine.Vector2[] uvs, float[] sliceIndexes);
    // 0x060003F7  slot 2  no body
    public virtual void meshAssign_UV3(int channel, DigitalOpus.MB.Core.MB_IMeshBakerSettings settings, MB2_TextureBakeResults textureBakeResults, UnityEngine.Mesh mesh, UnityEngine.Vector2[] uvs, float[] sliceIndexes);
    // 0x060003F8  slot 3  no body
    public virtual void meshAssign_UV4(int channel, DigitalOpus.MB.Core.MB_IMeshBakerSettings settings, MB2_TextureBakeResults textureBakeResults, UnityEngine.Mesh mesh, UnityEngine.Vector2[] uvs, float[] sliceIndexes);
    // 0x060003F9  slot 4  no body
    public virtual void meshAssign_UV5(int channel, DigitalOpus.MB.Core.MB_IMeshBakerSettings settings, MB2_TextureBakeResults textureBakeResults, UnityEngine.Mesh mesh, UnityEngine.Vector2[] uvs, float[] sliceIndexes);
    // 0x060003FA  slot 5  no body
    public virtual void meshAssign_UV6(int channel, DigitalOpus.MB.Core.MB_IMeshBakerSettings settings, MB2_TextureBakeResults textureBakeResults, UnityEngine.Mesh mesh, UnityEngine.Vector2[] uvs, float[] sliceIndexes);
    // 0x060003FB  slot 6  no body
    public virtual void meshAssign_UV7(int channel, DigitalOpus.MB.Core.MB_IMeshBakerSettings settings, MB2_TextureBakeResults textureBakeResults, UnityEngine.Mesh mesh, UnityEngine.Vector2[] uvs, float[] sliceIndexes);
    // 0x060003FC  slot 7  no body
    public virtual void meshAssign_UV8(int channel, DigitalOpus.MB.Core.MB_IMeshBakerSettings settings, MB2_TextureBakeResults textureBakeResults, UnityEngine.Mesh mesh, UnityEngine.Vector2[] uvs, float[] sliceIndexes);
    // 0x060003FD  slot 8  no body
    public virtual void meshAssign_colors(DigitalOpus.MB.Core.MB_IMeshBakerSettings settings, MB2_TextureBakeResults textureBakeResults, UnityEngine.Mesh mesh, UnityEngine.Color[] colors, float[] sliceIndexes);
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x0200008A
  public interface MB_IMeshBakerSettingsHolder
  {
    // 0x060003FE  slot 0  no body
    public virtual DigitalOpus.MB.Core.MB_IMeshBakerSettings GetMeshBakerSettings();
    // 0x060003FF  slot 1  no body
    public virtual void GetMeshBakerSettingsAsSerializedProperty(string propertyName, UnityEngine.Object targetObj);
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x0200008B
  public interface MB_IMeshBakerSettings
  {
    // 0x06000400  slot 0  no body
    public virtual bool get_doBlendShapes();
    // 0x06000401  slot 1  no body
    public virtual void set_doBlendShapes(bool value);
    // 0x06000402  slot 2  no body
    public virtual bool get_doCol();
    // 0x06000403  slot 3  no body
    public virtual void set_doCol(bool value);
    // 0x06000404  slot 4  no body
    public virtual bool get_doNorm();
    // 0x06000405  slot 5  no body
    public virtual void set_doNorm(bool value);
    // 0x06000406  slot 6  no body
    public virtual bool get_doTan();
    // 0x06000407  slot 7  no body
    public virtual void set_doTan(bool value);
    // 0x06000408  slot 8  no body
    public virtual bool get_doUV();
    // 0x06000409  slot 9  no body
    public virtual void set_doUV(bool value);
    // 0x0600040A  slot 10  no body
    public virtual bool get_doUV3();
    // 0x0600040B  slot 11  no body
    public virtual void set_doUV3(bool value);
    // 0x0600040C  slot 12  no body
    public virtual bool get_doUV4();
    // 0x0600040D  slot 13  no body
    public virtual void set_doUV4(bool value);
    // 0x0600040E  slot 14  no body
    public virtual bool get_doUV5();
    // 0x0600040F  slot 15  no body
    public virtual void set_doUV5(bool value);
    // 0x06000410  slot 16  no body
    public virtual bool get_doUV6();
    // 0x06000411  slot 17  no body
    public virtual void set_doUV6(bool value);
    // 0x06000412  slot 18  no body
    public virtual bool get_doUV7();
    // 0x06000413  slot 19  no body
    public virtual void set_doUV7(bool value);
    // 0x06000414  slot 20  no body
    public virtual bool get_doUV8();
    // 0x06000415  slot 21  no body
    public virtual void set_doUV8(bool value);
    // 0x06000416  slot 22  no body
    public virtual DigitalOpus.MB.Core.MB2_LightmapOptions get_lightmapOption();
    // 0x06000417  slot 23  no body
    public virtual void set_lightmapOption(DigitalOpus.MB.Core.MB2_LightmapOptions value);
    // 0x06000418  slot 24  no body
    public virtual float get_uv2UnwrappingParamsHardAngle();
    // 0x06000419  slot 25  no body
    public virtual void set_uv2UnwrappingParamsHardAngle(float value);
    // 0x0600041A  slot 26  no body
    public virtual float get_uv2UnwrappingParamsPackMargin();
    // 0x0600041B  slot 27  no body
    public virtual void set_uv2UnwrappingParamsPackMargin(float value);
    // 0x0600041C  slot 28  no body
    public virtual bool get_optimizeAfterBake();
    // 0x0600041D  slot 29  no body
    public virtual void set_optimizeAfterBake(bool value);
    // 0x0600041E  slot 30  no body
    public virtual DigitalOpus.MB.Core.MB_MeshPivotLocation get_pivotLocationType();
    // 0x0600041F  slot 31  no body
    public virtual void set_pivotLocationType(DigitalOpus.MB.Core.MB_MeshPivotLocation value);
    // 0x06000420  slot 32  no body
    public virtual UnityEngine.Vector3 get_pivotLocation();
    // 0x06000421  slot 33  no body
    public virtual void set_pivotLocation(UnityEngine.Vector3 value);
    // 0x06000422  slot 34  no body
    public virtual bool get_clearBuffersAfterBake();
    // 0x06000423  slot 35  no body
    public virtual void set_clearBuffersAfterBake(bool value);
    // 0x06000424  slot 36  no body
    public virtual DigitalOpus.MB.Core.MB_RenderType get_renderType();
    // 0x06000425  slot 37  no body
    public virtual void set_renderType(DigitalOpus.MB.Core.MB_RenderType value);
    // 0x06000426  slot 38  no body
    public virtual bool get_smrNoExtraBonesWhenCombiningMeshRenderers();
    // 0x06000427  slot 39  no body
    public virtual void set_smrNoExtraBonesWhenCombiningMeshRenderers(bool value);
    // 0x06000428  slot 40  no body
    public virtual bool get_smrMergeBlendShapesWithSameNames();
    // 0x06000429  slot 41  no body
    public virtual void set_smrMergeBlendShapesWithSameNames(bool value);
    // 0x0600042A  slot 42  no body
    public virtual DigitalOpus.MB.Core.IAssignToMeshCustomizer get_assignToMeshCustomizer();
    // 0x0600042B  slot 43  no body
    public virtual void set_assignToMeshCustomizer(DigitalOpus.MB.Core.IAssignToMeshCustomizer value);
    // 0x17000076
    public T doBlendShapes { get; set; }
    // 0x17000077
    public T doCol { get; set; }
    // 0x17000078
    public T doNorm { get; set; }
    // 0x17000079
    public T doTan { get; set; }
    // 0x1700007A
    public T doUV { get; set; }
    // 0x1700007B
    public T doUV3 { get; set; }
    // 0x1700007C
    public TProcessor doUV4 { get; set; }
    // 0x1700007D
    public FieldType doUV5 { get; set; }
    // 0x1700007E
    public ReturnType doUV6 { get; set; }
    // 0x1700007F
    public FieldType doUV7 { get; set; }
    // 0x17000080
    public FieldType doUV8 { get; set; }
    // 0x17000081
    public ReturnType lightmapOption { get; set; }
    // 0x17000082
    public ReturnType uv2UnwrappingParamsHardAngle { get; set; }
    // 0x17000083
    public T uv2UnwrappingParamsPackMargin { get; set; }
    // 0x17000084
    public FieldType optimizeAfterBake { get; set; }
    // 0x17000085
    public FieldType pivotLocationType { get; set; }
    // 0x17000086
    public T pivotLocation { get; set; }
    // 0x17000087
    public T clearBuffersAfterBake { get; set; }
    // 0x17000088
    public T renderType { get; set; }
    // 0x17000089
    public T smrNoExtraBonesWhenCombiningMeshRenderers { get; set; }
    // 0x1700008A
    public T smrMergeBlendShapesWithSameNames { get; set; }
    // 0x1700008B
    public T assignToMeshCustomizer { get; set; }
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x0200008C
  public interface MB_IMeshCombinerSimpleBones
  {
    // 0x0600042C  slot 0  no body
    public virtual bool GetCachedSMRMeshData(MB_DynamicGameObject dgo);
    // 0x0600042D  slot 1  no body
    public virtual void AddBonesToNewBonesArrayAndAdjustBWIndexes1(MB_DynamicGameObject dgo, int vertsIdx);
    // 0x0600042E  slot 2  no body
    public virtual void AllocateAndSetupSMRDataStructures(System.Collections.Generic.List<MB_DynamicGameObject> toAddDGOs, System.Collections.Generic.List<MB_DynamicGameObject> mbDynamicObjectsInCombinedMesh, int newVertSize);
    // 0x0600042F  slot 3  no body
    public virtual void BuildBoneIdx2DGOMapIfNecessary(int[] _goToDelete);
    // 0x06000430  slot 4  no body
    public virtual void CopyBonesWeAreKeepingToNewBonesArrayAndAdjustBWIndexes(int totalDeleteVerts);
    // 0x06000431  slot 5  no body
    public virtual void InsertNewBonesIntoBonesArray();
    // 0x06000432  slot 6  no body
    public virtual int GetNewBonesSize();
    // 0x06000433  slot 7  no body
    public virtual void RemoveBonesForDgosWeAreDeleting(MB_DynamicGameObject dgo);
    // 0x06000434  slot 8  no body
    public virtual void CopyBoneWeightsFromMeshForDGOsInCombined(MB_DynamicGameObject dgo, int targVidx);
    // 0x06000435  slot 9  no body
    public virtual void CopyVertsNormsTansToBuffers(MB_DynamicGameObject dgo, DigitalOpus.MB.Core.MB_IMeshBakerSettings settings, int vertsIdx, UnityEngine.Vector3[] nnorms, UnityEngine.Vector4[] ntangs, UnityEngine.Vector3[] nverts, UnityEngine.Vector3[] normals, UnityEngine.Vector4[] tangents, UnityEngine.Vector3[] verts);
    // 0x06000436  slot 10  no body
    public virtual void DisposeOfTemporarySMRData();
    // 0x06000437  slot 11  no body
    public virtual void ApplySMRdataToMesh(DigitalOpus.MB.Core.MB3_MeshCombinerSingle combiner, UnityEngine.Mesh mesh);
    // 0x06000438  slot 12  no body
    public virtual void UpdateGameObjects_ReadBoneWeightInfoFromCombinedMesh();
    // 0x06000439  slot 13  no body
    public virtual void UpdateGameObjects_UpdateBWIndexes(MB_DynamicGameObject dgo);
    // 0x0600043A  slot 14  no body
    public virtual bool DB_CheckIntegrity();
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x0200008D
  public class SerializableSourceBlendShape2Combined
  {
    // 0x040002E3
    UnityEngine.GameObject[] srcGameObject;
    // 0x040002E4
    int[] srcBlendShapeIdx;
    // 0x040002E5
    UnityEngine.GameObject[] combinedMeshTargetGameObject;
    // 0x040002E6
    int[] blendShapeIdx;
    // 0x0600043B  slot 65535  RVA 0x045831A4
    public void SetBuffers(UnityEngine.GameObject[] srcGameObjs, int[] srcBlendShapeIdxs, UnityEngine.GameObject[] targGameObjs, int[] targBlendShapeIdx);
    // 0x0600043C  slot 65535  RVA 0x045831B0
    public void DebugPrint();
    // 0x0600043D  slot 65535  RVA 0x04583458
    public System.Collections.Generic.Dictionary<MBBlendShapeKey, MBBlendShapeValue> GenerateMapFromSerializedData();
    // 0x0600043E  slot 65535  RVA 0x04583790
    public void .ctor();
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x0200008E
  public sealed interface MB_TGAWriter
  {
    // 0x0600043F  slot 65535  RVA 0x03CE4BFC
    public static void Write(UnityEngine.Color[] pixels, int width, int height, string path);
    // 0x06000440  slot 65535  RVA 0x03CE4C64
    public static void Write(UnityEngine.Color[] pixels, int width, int height, System.IO.Stream output);
  }
}

  // token 0x02000090
  public sealed struct MeshAnalysisResult
  {
    // 0x040002E8
    UnityEngine.Rect uvRect;
    // 0x040002E9
    bool hasOutOfBoundsUVs;
    // 0x040002EA
    bool hasOverlappingSubmeshVerts;
    // 0x040002EB
    bool hasOverlappingSubmeshTris;
    // 0x040002EC
    bool hasUVs;
    // 0x040002ED
    float submeshArea;
  }

  // token 0x02000091
  private class MB_Triangle
  {
    // 0x040002EE
    int submeshIdx;
    // 0x040002EF
    int[] vs;
    // 0x06000456  slot 65535  RVA 0x0480B9D0
    public bool isSame(object obj);
    // 0x06000457  slot 65535  RVA 0x0480BAF8
    public bool sharesVerts(MB_Triangle obj);
    // 0x06000458  slot 65535  RVA 0x0480BC28
    public void Initialize(int[] ts, int idx, int sIdx);
    // 0x06000459  slot 65535  RVA 0x0480BD30
    public void .ctor();
  }

namespace DigitalOpus.MB.Core
{
  // token 0x0200008F
  public class MB_Utility
  {
    // 0x040002E7
    bool DO_INTEGRITY_CHECKS;
    // 0x06000441  slot 65535  RVA 0x0457FB40
    public static UnityEngine.Texture2D createTextureCopy(UnityEngine.Texture2D source);
    // 0x06000442  slot 65535  RVA 0x0457FC08
    public static bool ArrayBIsSubsetOfA(object[] a, object[] b);
    // 0x06000443  slot 65535  RVA 0x0457FCAC
    public static UnityEngine.Material[] GetGOMaterials(UnityEngine.GameObject go);
    // 0x06000444  slot 65535  RVA 0x045802C8
    public static UnityEngine.Mesh GetMesh(UnityEngine.GameObject go);
    // 0x06000445  slot 65535  RVA 0x0458042C
    public static void SetMesh(UnityEngine.GameObject go, UnityEngine.Mesh m);
    // 0x06000446  slot 65535  RVA 0x04580598
    public static UnityEngine.Renderer GetRenderer(UnityEngine.GameObject go);
    // 0x06000447  slot 65535  RVA 0x045806D0
    public static void DisableRendererInSource(UnityEngine.GameObject go);
    // 0x06000448  slot 65535  RVA 0x04580824
    public static bool hasOutOfBoundsUVs(UnityEngine.Mesh m, UnityEngine.Rect uvBounds);
    // 0x06000449  slot 65535  RVA 0x045808BC
    public static bool hasOutOfBoundsUVs(UnityEngine.Mesh m, MeshAnalysisResult putResultHere, int submeshIndex, int uvChannel);
    // 0x0600044A  slot 65535  RVA 0x04580A08
    public static bool hasOutOfBoundsUVs(UnityEngine.Vector2[] uvs, UnityEngine.Mesh m, MeshAnalysisResult putResultHere, int submeshIndex);
    // 0x0600044B  slot 65535  RVA 0x04580C2C
    public static void setSolidColor(UnityEngine.Texture2D t, UnityEngine.Color c);
    // 0x0600044C  slot 65535  RVA 0x04580CDC
    public static UnityEngine.Texture2D resampleTexture(UnityEngine.Texture2D source, int newWidth, int newHeight);
    // 0x0600044D  slot 65535  RVA 0x04580F20
    public static bool AreAllSharedMaterialsDistinct(UnityEngine.Material[] sharedMaterials);
    // 0x0600044E  slot 65535  RVA 0x04581044
    public static int doSubmeshesShareVertsOrTris(UnityEngine.Mesh m, MeshAnalysisResult mar);
    // 0x0600044F  slot 65535  RVA 0x04581350
    public static bool GetBounds(UnityEngine.GameObject go, UnityEngine.Bounds b);
    // 0x06000450  slot 65535  RVA 0x0458160C
    public static void Destroy(UnityEngine.Object o);
    // 0x06000451  slot 65535  RVA 0x045816AC
    public static string ConvertAssetsRelativePathToFullSystemPath(string pth);
    // 0x06000452  slot 65535  RVA 0x0458172C
    public static bool IsSceneInstance(UnityEngine.GameObject go);
    // 0x06000453  slot 65535  RVA 0x04581770
    public static string BoneWeightToString(UnityEngine.BoneWeight bw);
    // 0x06000454  slot 65535  RVA 0x04581A94
    public void .ctor();
    // 0x06000455  slot 65535  RVA 0x04581A9C
    private static void .cctor();
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x02000092
  public sealed struct AtlasPadding
  {
    // 0x040002F0
    int topBottom;
    // 0x040002F1
    int leftRight;
    // 0x0600045A  slot 65535  RVA 0x03F41648
    public void .ctor(int p);
    // 0x0600045B  slot 65535  RVA 0x03F41650
    public void .ctor(int px, int py);
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x02000093
  public class AtlasPackingResult
  {
    // 0x040002F2
    int atlasX;
    // 0x040002F3
    int atlasY;
    // 0x040002F4
    int usedW;
    // 0x040002F5
    int usedH;
    // 0x040002F6
    UnityEngine.Rect[] rects;
    // 0x040002F7
    DigitalOpus.MB.Core.AtlasPadding[] padding;
    // 0x040002F8
    int[] srcImgIdxs;
    // 0x040002F9
    object data;
    // 0x0600045C  slot 65535  RVA 0x03F41250
    public void .ctor(DigitalOpus.MB.Core.AtlasPadding[] pds);
    // 0x0600045D  slot 65535  RVA 0x03F4127C
    public void CalcUsedWidthAndHeight();
    // 0x0600045E  slot 3  RVA 0x03F41448
    public virtual string ToString();
  }
}

  // token 0x02000095
  internal sealed enum NodeType
  {
    // 0x040002FE
    int value__;
    // 0x040002FF
    NodeType Container;
    // 0x04000300
    NodeType maxDim;
    // 0x04000301
    NodeType regular;
  }

  // token 0x02000096
  internal class PixRect
  {
    // 0x04000302
    int x;
    // 0x04000303
    int y;
    // 0x04000304
    int w;
    // 0x04000305
    int h;
    // 0x06000466  slot 65535  RVA 0x0458D230
    public void .ctor();
    // 0x06000467  slot 65535  RVA 0x0458D238
    public void .ctor(int xx, int yy, int ww, int hh);
    // 0x06000468  slot 3  RVA 0x0458D284
    public virtual string ToString();
  }

  // token 0x02000097
  internal class Image
  {
    // 0x04000306
    int imgId;
    // 0x04000307
    int w;
    // 0x04000308
    int h;
    // 0x04000309
    int x;
    // 0x0400030A
    int y;
    // 0x06000469  slot 65535  RVA 0x0458D038
    public void .ctor(int id, int tw, int th, DigitalOpus.MB.Core.AtlasPadding padding, int minImageSizeX, int minImageSizeY);
    // 0x0600046A  slot 65535  RVA 0x0458D0C0
    public void .ctor(Image im);
  }

  // token 0x02000098
  internal class ImgIDComparer
  {
    // 0x0600046B  slot 4  RVA 0x0458D1EC
    public virtual sealed int Compare(Image x, Image y);
    // 0x0600046C  slot 65535  RVA 0x0458D228
    public void .ctor();
  }

  // token 0x02000099
  internal class ImageHeightComparer
  {
    // 0x0600046D  slot 4  RVA 0x0458D164
    public virtual sealed int Compare(Image x, Image y);
    // 0x0600046E  slot 65535  RVA 0x0458D1A0
    public void .ctor();
  }

  // token 0x0200009A
  internal class ImageWidthComparer
  {
    // 0x0600046F  slot 4  RVA 0x0458D1A8
    public virtual sealed int Compare(Image x, Image y);
    // 0x06000470  slot 65535  RVA 0x0458D1E4
    public void .ctor();
  }

  // token 0x0200009B
  internal class ImageAreaComparer
  {
    // 0x06000471  slot 4  RVA 0x0458D118
    public virtual sealed int Compare(Image x, Image y);
    // 0x06000472  slot 65535  RVA 0x0458D15C
    public void .ctor();
  }

namespace DigitalOpus.MB.Core
{
  // token 0x02000094
  public interface MB2_TexturePacker
  {
    // 0x040002FA
    int MAX_ATLAS_SIZE;
    // 0x040002FB
    DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL;
    // 0x040002FC
    int MAX_RECURSION_DEPTH;
    // 0x040002FD
    bool atlasMustBePowerOfTwo;
    // 0x0600045F  slot 65535  RVA 0x03F44280
    public static int RoundToNearestPositivePowerOfTwo(int x);
    // 0x06000460  slot 65535  RVA 0x03F442DC
    public static int CeilToNearestPowerOfTwo(int x);
    // 0x06000461  slot 4  no body
    public virtual DigitalOpus.MB.Core.AtlasPackingResult[] GetRects(System.Collections.Generic.List<UnityEngine.Vector2> imgWidthHeights, int maxDimensionX, int maxDimensionY, int padding);
    // 0x06000462  slot 5  no body
    public virtual DigitalOpus.MB.Core.AtlasPackingResult[] GetRects(System.Collections.Generic.List<UnityEngine.Vector2> imgWidthHeights, System.Collections.Generic.List<DigitalOpus.MB.Core.AtlasPadding> paddings, int maxDimensionX, int maxDimensionY, bool doMultiAtlas);
    // 0x06000463  slot 65535  RVA 0x03F44330
    internal bool ScaleAtlasToFitMaxDim(UnityEngine.Vector2 rootWH, System.Collections.Generic.List<Image> images, int maxDimensionX, int maxDimensionY, DigitalOpus.MB.Core.AtlasPadding padding, int minImageSizeX, int minImageSizeY, int masterImageSizeX, int masterImageSizeY, int outW, int outH, float padX, float padY, int newMinSizeX, int newMinSizeY);
    // 0x06000464  slot 65535  RVA 0x03F44810
    public void ConvertToRectsWithoutPaddingAndNormalize01(DigitalOpus.MB.Core.AtlasPackingResult rr, DigitalOpus.MB.Core.AtlasPadding padding);
    // 0x06000465  slot 65535  RVA 0x03F449CC
    protected void .ctor();
  }
}

  // token 0x0200009D
  private class ProbeResult
  {
    // 0x0400030D
    int w;
    // 0x0400030E
    int h;
    // 0x0400030F
    int outW;
    // 0x04000310
    int outH;
    // 0x04000311
    Node root;
    // 0x04000312
    bool largerOrEqualToMaxDim;
    // 0x04000313
    float efficiency;
    // 0x04000314
    float squareness;
    // 0x04000315
    float totalAtlasArea;
    // 0x04000316
    int numAtlases;
    // 0x06000481  slot 65535  RVA 0x0458D894
    public void Set(int ww, int hh, int outw, int outh, Node r, bool fits, float e, float sq);
    // 0x06000482  slot 65535  RVA 0x0458D8B0
    public float GetScore(bool doPowerOfTwoScore);
    // 0x06000483  slot 65535  RVA 0x0458D8E8
    public void PrintTree();
    // 0x06000484  slot 65535  RVA 0x0458D938
    public void .ctor();
  }

  // token 0x0200009E
  internal class Node
  {
    // 0x04000317
    NodeType isFullAtlas;
    // 0x04000318
    Node[] child;
    // 0x04000319
    PixRect r;
    // 0x0400031A
    Image img;
    // 0x0400031B
    ProbeResult bestRoot;
    // 0x06000485  slot 65535  RVA 0x0458D43C
    internal void .ctor(NodeType rootType);
    // 0x06000486  slot 65535  RVA 0x0458D4AC
    private bool isLeaf();
    // 0x06000487  slot 65535  RVA 0x0458D504
    internal Node Insert(Image im, bool handed);
  }

namespace DigitalOpus.MB.Core
{
  // token 0x0200009C
  public class MB2_TexturePackerRegular : DigitalOpus.MB.Core.MB2_TexturePacker
  {
    // 0x0400030B
    ProbeResult bestRoot;
    // 0x0400030C
    int atlasY;
    // 0x06000473  slot 65535  RVA 0x03F471FC
    private static void printTree(Node r, string spc);
    // 0x06000474  slot 65535  RVA 0x03F47490
    private static void flattenTree(Node r, System.Collections.Generic.List<Image> putHere);
    // 0x06000475  slot 65535  RVA 0x03F47578
    private static void drawGizmosNode(Node r);
    // 0x06000476  slot 65535  RVA 0x03F47760
    private static UnityEngine.Texture2D createFilledTex(UnityEngine.Color c, int w, int h);
    // 0x06000477  slot 65535  RVA 0x03F47864
    public void DrawGizmos();
    // 0x06000478  slot 65535  RVA 0x03F478E4
    private bool ProbeSingleAtlas(Image[] imgsToAdd, int idealAtlasW, int idealAtlasH, float imgArea, int maxAtlasDimX, int maxAtlasDimY, ProbeResult pr);
    // 0x06000479  slot 65535  RVA 0x03F480A8
    private bool ProbeMultiAtlas(Image[] imgsToAdd, int idealAtlasW, int idealAtlasH, float imgArea, int maxAtlasDimX, int maxAtlasDimY, ProbeResult pr);
    // 0x0600047A  slot 65535  RVA 0x03F47FC8
    internal void GetExtent(Node r, int x, int y);
    // 0x0600047B  slot 65535  RVA 0x03F484C4
    private int StepWidthHeight(int oldVal, int step, int maxDim);
    // 0x0600047C  slot 4  RVA 0x03F484F4
    public virtual DigitalOpus.MB.Core.AtlasPackingResult[] GetRects(System.Collections.Generic.List<UnityEngine.Vector2> imgWidthHeights, int maxDimensionX, int maxDimensionY, int atPadding);
    // 0x0600047D  slot 5  RVA 0x03F4860C
    public virtual DigitalOpus.MB.Core.AtlasPackingResult[] GetRects(System.Collections.Generic.List<UnityEngine.Vector2> imgWidthHeights, System.Collections.Generic.List<DigitalOpus.MB.Core.AtlasPadding> paddings, int maxDimensionX, int maxDimensionY, bool doMultiAtlas);
    // 0x0600047E  slot 65535  RVA 0x03F49B18
    private DigitalOpus.MB.Core.AtlasPackingResult _GetRectsSingleAtlas(System.Collections.Generic.List<UnityEngine.Vector2> imgWidthHeights, System.Collections.Generic.List<DigitalOpus.MB.Core.AtlasPadding> paddings, int maxDimensionX, int maxDimensionY, int minImageSizeX, int minImageSizeY, int masterImageSizeX, int masterImageSizeY, int recursionDepth);
    // 0x0600047F  slot 65535  RVA 0x03F487FC
    private DigitalOpus.MB.Core.AtlasPackingResult[] _GetRectsMultiAtlas(System.Collections.Generic.List<UnityEngine.Vector2> imgWidthHeights, System.Collections.Generic.List<DigitalOpus.MB.Core.AtlasPadding> paddings, int maxDimensionPassedX, int maxDimensionPassedY, int minImageSizeX, int minImageSizeY, int masterImageSizeX, int masterImageSizeY);
    // 0x06000480  slot 65535  RVA 0x03F4B6D8
    public void .ctor();
  }
}

  // token 0x020000A0
  public sealed enum TexturePackingOrientation
  {
    // 0x0400031E
    int value__;
    // 0x0400031F
    TexturePackingOrientation horizontal;
    // 0x04000320
    TexturePackingOrientation vertical;
  }

namespace DigitalOpus.MB.Core
{
  // token 0x0200009F
  public class MB2_TexturePackerHorizontalVert : DigitalOpus.MB.Core.MB2_TexturePacker
  {
    // 0x0400031C
    TexturePackingOrientation packingOrientation;
    // 0x0400031D
    bool stretchImagesToEdges;
    // 0x06000488  slot 4  RVA 0x03F449E4
    public virtual DigitalOpus.MB.Core.AtlasPackingResult[] GetRects(System.Collections.Generic.List<UnityEngine.Vector2> imgWidthHeights, int maxDimensionX, int maxDimensionY, int padding);
    // 0x06000489  slot 5  RVA 0x03F44B08
    public virtual DigitalOpus.MB.Core.AtlasPackingResult[] GetRects(System.Collections.Generic.List<UnityEngine.Vector2> imgWidthHeights, System.Collections.Generic.List<DigitalOpus.MB.Core.AtlasPadding> paddings, int maxDimensionX, int maxDimensionY, bool doMultiAtlas);
    // 0x0600048A  slot 65535  RVA 0x03F4620C
    private DigitalOpus.MB.Core.AtlasPackingResult _GetRectsSingleAtlas(System.Collections.Generic.List<UnityEngine.Vector2> imgWidthHeights, System.Collections.Generic.List<DigitalOpus.MB.Core.AtlasPadding> paddings, int maxDimensionX, int maxDimensionY, int minImageSizeX, int minImageSizeY, int masterImageSizeX, int masterImageSizeY, int recursionDepth);
    // 0x0600048B  slot 65535  RVA 0x03F44D24
    private DigitalOpus.MB.Core.AtlasPackingResult[] _GetRectsMultiAtlasVertical(System.Collections.Generic.List<UnityEngine.Vector2> imgWidthHeights, System.Collections.Generic.List<DigitalOpus.MB.Core.AtlasPadding> paddings, int maxDimensionPassedX, int maxDimensionPassedY, int minImageSizeX, int minImageSizeY, int masterImageSizeX, int masterImageSizeY);
    // 0x0600048C  slot 65535  RVA 0x03F457A4
    private DigitalOpus.MB.Core.AtlasPackingResult[] _GetRectsMultiAtlasHorizontal(System.Collections.Generic.List<UnityEngine.Vector2> imgWidthHeights, System.Collections.Generic.List<DigitalOpus.MB.Core.AtlasPadding> paddings, int maxDimensionPassedX, int maxDimensionPassedY, int minImageSizeX, int minImageSizeY, int masterImageSizeX, int masterImageSizeY);
    // 0x0600048D  slot 65535  RVA 0x03F470C8
    private Image PopLargestThatFits(System.Collections.Generic.List<Image> images, int spaceRemaining, int maxDim, bool emptyAtlas);
    // 0x0600048E  slot 65535  RVA 0x03F471E0
    public void .ctor();
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x020000A1
  internal interface MB_ITextureCombinerPacker
  {
    // 0x0600048F  slot 0  no body
    public virtual bool Validate(TexturePipelineData data);
    // 0x06000490  slot 1  no body
    public virtual System.Collections.IEnumerator ConvertTexturesToReadableFormats(DigitalOpus.MB.Core.ProgressUpdateDelegate progressInfo, CombineTexturesIntoAtlasesCoroutineResult result, TexturePipelineData data, DigitalOpus.MB.Core.MB3_TextureCombiner combiner, DigitalOpus.MB.Core.MB2_EditorMethodsInterface textureEditorMethods, DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL);
    // 0x06000491  slot 2  no body
    public virtual DigitalOpus.MB.Core.AtlasPackingResult[] CalculateAtlasRectangles(TexturePipelineData data, bool doMultiAtlas, DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL);
    // 0x06000492  slot 3  no body
    public virtual System.Collections.IEnumerator CreateAtlases(DigitalOpus.MB.Core.ProgressUpdateDelegate progressInfo, TexturePipelineData data, DigitalOpus.MB.Core.MB3_TextureCombiner combiner, DigitalOpus.MB.Core.AtlasPackingResult packedAtlasRects, UnityEngine.Texture2D[] atlases, DigitalOpus.MB.Core.MB2_EditorMethodsInterface textureEditorMethods, DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL);
  }
}

  // token 0x020000A3
  private sealed class <ConvertTexturesToReadableFormats>d__5
  {
    // 0x04000321
    int <>1__state;
    // 0x04000322
    object <>2__current;
    // 0x04000323
    TexturePipelineData data;
    // 0x04000324
    DigitalOpus.MB.Core.MB2_EditorMethodsInterface textureEditorMethods;
    // 0x04000325
    DigitalOpus.MB.Core.ProgressUpdateDelegate progressInfo;
    // 0x0600049C  slot 65535  RVA 0x04803250
    public void .ctor(int <>1__state);
    // 0x0600049D  slot 5  RVA 0x0480327C
    private virtual sealed void System.IDisposable.Dispose();
    // 0x0600049E  slot 6  RVA 0x04803280
    private virtual sealed bool MoveNext();
    // 0x0600049F  slot 4  RVA 0x04803540
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x060004A0  slot 8  RVA 0x04803548
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060004A1  slot 7  RVA 0x04803588
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x1700008C
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x1700008D
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace DigitalOpus.MB.Core
{
  // token 0x020000A2
  internal interface MB3_TextureCombinerPackerRoot
  {
    // 0x06000493  slot 8  no body
    public virtual bool Validate(TexturePipelineData data);
    // 0x06000494  slot 65535  RVA 0x03CDB4DC
    internal static void CreateTemporaryTexturesForAtlas(System.Collections.Generic.List<DigitalOpus.MB.Core.MB_TexSet> distinctMaterialTextures, DigitalOpus.MB.Core.MB3_TextureCombiner combiner, int propIdx, TexturePipelineData data);
    // 0x06000495  slot 65535  RVA 0x03CDB858
    internal static void SaveAtlasAndConfigureResultMaterial(TexturePipelineData data, DigitalOpus.MB.Core.MB2_EditorMethodsInterface textureEditorMethods, UnityEngine.Texture2D atlas, DigitalOpus.MB.Core.ShaderTextureProperty property, int propIdx);
    // 0x06000496  slot 65535  RVA 0x03CD8DC0
    public static DigitalOpus.MB.Core.AtlasPackingResult[] CalculateAtlasRectanglesStatic(TexturePipelineData data, bool doMultiAtlas, DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL);
    // 0x06000497  slot 65535  RVA 0x03CDBA5C
    public static void MakeProceduralTexturesReadable(DigitalOpus.MB.Core.ProgressUpdateDelegate progressInfo, CombineTexturesIntoAtlasesCoroutineResult result, TexturePipelineData data, DigitalOpus.MB.Core.MB3_TextureCombiner combiner, DigitalOpus.MB.Core.MB2_EditorMethodsInterface textureEditorMethods, DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL);
    // 0x06000498  slot 9  RVA 0x03CDBA60
    public virtual System.Collections.IEnumerator ConvertTexturesToReadableFormats(DigitalOpus.MB.Core.ProgressUpdateDelegate progressInfo, CombineTexturesIntoAtlasesCoroutineResult result, TexturePipelineData data, DigitalOpus.MB.Core.MB3_TextureCombiner combiner, DigitalOpus.MB.Core.MB2_EditorMethodsInterface textureEditorMethods, DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL);
    // 0x06000499  slot 10  RVA 0x03CDBAE0
    public virtual DigitalOpus.MB.Core.AtlasPackingResult[] CalculateAtlasRectangles(TexturePipelineData data, bool doMultiAtlas, DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL);
    // 0x0600049A  slot 11  no body
    public virtual System.Collections.IEnumerator CreateAtlases(DigitalOpus.MB.Core.ProgressUpdateDelegate progressInfo, TexturePipelineData data, DigitalOpus.MB.Core.MB3_TextureCombiner combiner, DigitalOpus.MB.Core.AtlasPackingResult packedAtlasRects, UnityEngine.Texture2D[] atlases, DigitalOpus.MB.Core.MB2_EditorMethodsInterface textureEditorMethods, DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL);
    // 0x0600049B  slot 65535  RVA 0x03CD8D44
    protected void .ctor();
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x020000A4
  public class ShaderTextureProperty
  {
    // 0x04000326
    string name;
    // 0x04000327
    bool isNormalMap;
    // 0x04000328
    bool isNormalDontKnow;
    // 0x060004A2  slot 65535  RVA 0x04583798
    public void .ctor(string n, bool norm);
    // 0x060004A3  slot 65535  RVA 0x045837DC
    public void .ctor(string n, bool norm, bool isNormalDontKnow);
    // 0x060004A4  slot 0  RVA 0x04583828
    public virtual bool Equals(object obj);
    // 0x060004A5  slot 2  RVA 0x045838E8
    public virtual int GetHashCode();
    // 0x060004A6  slot 65535  RVA 0x045838F0
    public static string[] GetNames(System.Collections.Generic.List<DigitalOpus.MB.Core.ShaderTextureProperty> props);
  }
}

  // token 0x020000A6
  public class CreateAtlasesCoroutineResult
  {
    // 0x04000340
    bool success;
    // 0x04000341
    bool isFinished;
    // 0x060004DF  slot 65535  RVA 0x047FCE6C
    public void .ctor();
  }

  // token 0x020000A7
  internal class TemporaryTexture
  {
    // 0x04000342
    string property;
    // 0x04000343
    UnityEngine.Texture2D texture;
    // 0x060004E0  slot 65535  RVA 0x047FCE7C
    public void .ctor(string prop, UnityEngine.Texture2D tex);
  }

  // token 0x020000A8
  public class CombineTexturesIntoAtlasesCoroutineResult
  {
    // 0x04000344
    bool success;
    // 0x04000345
    bool isFinished;
    // 0x060004E1  slot 65535  RVA 0x047FCE5C
    public void .ctor();
  }

  // token 0x020000A9
  private sealed class <CombineTexturesIntoAtlasesCoroutine>d__82
  {
    // 0x04000346
    int <>1__state;
    // 0x04000347
    object <>2__current;
    // 0x04000348
    CombineTexturesIntoAtlasesCoroutineResult coroutineResult;
    // 0x04000349
    float maxTimePerFrame;
    // 0x0400034A
    DigitalOpus.MB.Core.MB3_TextureCombiner <>4__this;
    // 0x0400034B
    DigitalOpus.MB.Core.ProgressUpdateDelegate progressInfo;
    // 0x0400034C
    MB_AtlasesAndRects resultAtlasesAndRects;
    // 0x0400034D
    UnityEngine.Material resultMaterial;
    // 0x0400034E
    System.Collections.Generic.List<UnityEngine.GameObject> objsToMesh;
    // 0x0400034F
    System.Collections.Generic.List<UnityEngine.Material> allowedMaterialsFilter;
    // 0x04000350
    System.Collections.Generic.List<string> texPropsToIgnore;
    // 0x04000351
    DigitalOpus.MB.Core.MB2_EditorMethodsInterface textureEditorMethods;
    // 0x04000352
    System.Collections.Generic.List<DigitalOpus.MB.Core.AtlasPackingResult> packingResults;
    // 0x04000353
    bool onlyPackRects;
    // 0x04000354
    bool splitAtlasWhenPackingIfTooBig;
    // 0x060004E2  slot 65535  RVA 0x047FB2EC
    public void .ctor(int <>1__state);
    // 0x060004E3  slot 5  RVA 0x047FB318
    private virtual sealed void System.IDisposable.Dispose();
    // 0x060004E4  slot 6  RVA 0x047FB31C
    private virtual sealed bool MoveNext();
    // 0x060004E5  slot 4  RVA 0x047FB538
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x060004E6  slot 8  RVA 0x047FB540
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060004E7  slot 7  RVA 0x047FB580
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x170000A0
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x170000A1
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x020000AA
  private sealed class <_CombineTexturesIntoAtlases>d__83
  {
    // 0x04000355
    int <>1__state;
    // 0x04000356
    object <>2__current;
    // 0x04000357
    DigitalOpus.MB.Core.MB3_TextureCombiner <>4__this;
    // 0x04000358
    DigitalOpus.MB.Core.MB2_EditorMethodsInterface textureEditorMethods;
    // 0x04000359
    bool splitAtlasWhenPackingIfTooBig;
    // 0x0400035A
    bool onlyPackRects;
    // 0x0400035B
    CombineTexturesIntoAtlasesCoroutineResult result;
    // 0x0400035C
    System.Collections.Generic.List<UnityEngine.GameObject> objsToMesh;
    // 0x0400035D
    DigitalOpus.MB.Core.ProgressUpdateDelegate progressInfo;
    // 0x0400035E
    UnityEngine.Material resultMaterial;
    // 0x0400035F
    System.Collections.Generic.List<UnityEngine.Material> allowedMaterialsFilter;
    // 0x04000360
    System.Collections.Generic.List<string> texPropsToIgnore;
    // 0x04000361
    MB_AtlasesAndRects resultAtlasesAndRects;
    // 0x04000362
    System.Collections.Generic.List<DigitalOpus.MB.Core.AtlasPackingResult> atlasPackingResult;
    // 0x04000363
    System.Diagnostics.Stopwatch <sw>5__2;
    // 0x060004E8  slot 65535  RVA 0x047FB588
    public void .ctor(int <>1__state);
    // 0x060004E9  slot 5  RVA 0x047FB5B4
    private virtual sealed void System.IDisposable.Dispose();
    // 0x060004EA  slot 6  RVA 0x047FB814
    private virtual sealed bool MoveNext();
    // 0x060004EB  slot 65535  RVA 0x047FB5E0
    private void <>m__Finally1();
    // 0x060004EC  slot 4  RVA 0x047FC0DC
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x060004ED  slot 8  RVA 0x047FC0E4
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060004EE  slot 7  RVA 0x047FC124
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x170000A2
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x170000A3
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x020000AB
  private sealed class <__CombineTexturesIntoAtlases>d__85
  {
    // 0x04000364
    int <>1__state;
    // 0x04000365
    object <>2__current;
    // 0x04000366
    DigitalOpus.MB.Core.MB3_TextureCombiner <>4__this;
    // 0x04000367
    TexturePipelineData data;
    // 0x04000368
    DigitalOpus.MB.Core.ProgressUpdateDelegate progressInfo;
    // 0x04000369
    CombineTexturesIntoAtlasesCoroutineResult result;
    // 0x0400036A
    DigitalOpus.MB.Core.MB2_EditorMethodsInterface textureEditorMethods;
    // 0x0400036B
    MB_AtlasesAndRects resultAtlasesAndRects;
    // 0x0400036C
    DigitalOpus.MB.Core.MB3_TextureCombinerPipeline <pipeline>5__2;
    // 0x0400036D
    System.Text.StringBuilder <report>5__3;
    // 0x0400036E
    DigitalOpus.MB.Core.MB_ITextureCombinerPacker <texturePaker>5__4;
    // 0x060004EF  slot 65535  RVA 0x047FC12C
    public void .ctor(int <>1__state);
    // 0x060004F0  slot 5  RVA 0x047FC158
    private virtual sealed void System.IDisposable.Dispose();
    // 0x060004F1  slot 6  RVA 0x047FC15C
    private virtual sealed bool MoveNext();
    // 0x060004F2  slot 4  RVA 0x047FC8AC
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x060004F3  slot 8  RVA 0x047FC8B4
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060004F4  slot 7  RVA 0x047FC8F4
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x170000A4
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x170000A5
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x020000AC
  private sealed class <__RunTexturePackerOnly>d__86
  {
    // 0x0400036F
    int <>1__state;
    // 0x04000370
    object <>2__current;
    // 0x04000371
    DigitalOpus.MB.Core.MB3_TextureCombiner <>4__this;
    // 0x04000372
    TexturePipelineData data;
    // 0x04000373
    CombineTexturesIntoAtlasesCoroutineResult result;
    // 0x04000374
    DigitalOpus.MB.Core.MB2_EditorMethodsInterface textureEditorMethods;
    // 0x04000375
    bool splitAtlasWhenPackingIfTooBig;
    // 0x04000376
    MB_AtlasesAndRects resultAtlasesAndRects;
    // 0x04000377
    System.Collections.Generic.List<DigitalOpus.MB.Core.AtlasPackingResult> packingResult;
    // 0x04000378
    DigitalOpus.MB.Core.MB3_TextureCombinerPipeline <pipeline>5__2;
    // 0x060004F5  slot 65535  RVA 0x047FC8FC
    public void .ctor(int <>1__state);
    // 0x060004F6  slot 5  RVA 0x047FC928
    private virtual sealed void System.IDisposable.Dispose();
    // 0x060004F7  slot 6  RVA 0x047FC92C
    private virtual sealed bool MoveNext();
    // 0x060004F8  slot 4  RVA 0x047FCE0C
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x060004F9  slot 8  RVA 0x047FCE14
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060004FA  slot 7  RVA 0x047FCE54
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x170000A6
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x170000A7
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace DigitalOpus.MB.Core
{
  // token 0x020000A5
  public class MB3_TextureCombiner
  {
    // 0x04000329
    int TEMP_SOLID_COLOR_TEXTURE_SIZE;
    // 0x0400032A
    DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL;
    // 0x0400032B
    MB2_TextureBakeResults _textureBakeResults;
    // 0x0400032C
    int _atlasPadding;
    // 0x0400032D
    int _maxAtlasSize;
    // 0x0400032E
    int _maxAtlasWidthOverride;
    // 0x0400032F
    int _maxAtlasHeightOverride;
    // 0x04000330
    bool _useMaxAtlasWidthOverride;
    // 0x04000331
    bool _useMaxAtlasHeightOverride;
    // 0x04000332
    bool _resizePowerOfTwoTextures;
    // 0x04000333
    bool _fixOutOfBoundsUVs;
    // 0x04000334
    int _layerTexturePackerFastMesh;
    // 0x04000335
    int _maxTilingBakeSize;
    // 0x04000336
    bool _saveAtlasesAsAssets;
    // 0x04000337
    ResultType _resultType;
    // 0x04000338
    DigitalOpus.MB.Core.MB2_PackingAlgorithmEnum _packingAlgorithm;
    // 0x04000339
    bool _meshBakerTexturePackerForcePowerOfTwo;
    // 0x0400033A
    System.Collections.Generic.List<DigitalOpus.MB.Core.ShaderTextureProperty> _customShaderPropNames;
    // 0x0400033B
    bool _normalizeTexelDensity;
    // 0x0400033C
    bool _considerNonTextureProperties;
    // 0x0400033D
    bool _doMergeDistinctMaterialTexturesThatWouldExceedAtlasSize;
    // 0x0400033E
    System.Collections.Generic.List<TemporaryTexture> _temporaryTextures;
    // 0x0400033F
    bool _RunCorutineWithoutPauseIsRunning;
    // 0x060004A7  slot 65535  RVA 0x0374D774
    public MB2_TextureBakeResults get_textureBakeResults();
    // 0x060004A8  slot 65535  RVA 0x0374D77C
    public void set_textureBakeResults(MB2_TextureBakeResults value);
    // 0x060004A9  slot 65535  RVA 0x0374D784
    public int get_atlasPadding();
    // 0x060004AA  slot 65535  RVA 0x0374D78C
    public void set_atlasPadding(int value);
    // 0x060004AB  slot 65535  RVA 0x0374D794
    public int get_maxAtlasSize();
    // 0x060004AC  slot 65535  RVA 0x0374D79C
    public void set_maxAtlasSize(int value);
    // 0x060004AD  slot 4  RVA 0x0374D7A4
    public virtual int get_maxAtlasWidthOverride();
    // 0x060004AE  slot 5  RVA 0x0374D7AC
    public virtual void set_maxAtlasWidthOverride(int value);
    // 0x060004AF  slot 6  RVA 0x0374D7B4
    public virtual int get_maxAtlasHeightOverride();
    // 0x060004B0  slot 7  RVA 0x0374D7BC
    public virtual void set_maxAtlasHeightOverride(int value);
    // 0x060004B1  slot 8  RVA 0x0374D7C4
    public virtual bool get_useMaxAtlasWidthOverride();
    // 0x060004B2  slot 9  RVA 0x0374D7CC
    public virtual void set_useMaxAtlasWidthOverride(bool value);
    // 0x060004B3  slot 10  RVA 0x0374D7D8
    public virtual bool get_useMaxAtlasHeightOverride();
    // 0x060004B4  slot 11  RVA 0x0374D7E0
    public virtual void set_useMaxAtlasHeightOverride(bool value);
    // 0x060004B5  slot 65535  RVA 0x0374D7EC
    public bool get_resizePowerOfTwoTextures();
    // 0x060004B6  slot 65535  RVA 0x0374D7F4
    public void set_resizePowerOfTwoTextures(bool value);
    // 0x060004B7  slot 65535  RVA 0x0374D800
    public bool get_fixOutOfBoundsUVs();
    // 0x060004B8  slot 65535  RVA 0x0374D808
    public void set_fixOutOfBoundsUVs(bool value);
    // 0x060004B9  slot 65535  RVA 0x0374D814
    public int get_layerTexturePackerFastMesh();
    // 0x060004BA  slot 65535  RVA 0x0374D81C
    public void set_layerTexturePackerFastMesh(int value);
    // 0x060004BB  slot 65535  RVA 0x0374D824
    public int get_maxTilingBakeSize();
    // 0x060004BC  slot 65535  RVA 0x0374D82C
    public void set_maxTilingBakeSize(int value);
    // 0x060004BD  slot 65535  RVA 0x0374D834
    public bool get_saveAtlasesAsAssets();
    // 0x060004BE  slot 65535  RVA 0x0374D83C
    public void set_saveAtlasesAsAssets(bool value);
    // 0x060004BF  slot 65535  RVA 0x0374D848
    public ResultType get_resultType();
    // 0x060004C0  slot 65535  RVA 0x0374D850
    public void set_resultType(ResultType value);
    // 0x060004C1  slot 65535  RVA 0x0374D858
    public DigitalOpus.MB.Core.MB2_PackingAlgorithmEnum get_packingAlgorithm();
    // 0x060004C2  slot 65535  RVA 0x0374D860
    public void set_packingAlgorithm(DigitalOpus.MB.Core.MB2_PackingAlgorithmEnum value);
    // 0x060004C3  slot 65535  RVA 0x0374D868
    public bool get_meshBakerTexturePackerForcePowerOfTwo();
    // 0x060004C4  slot 65535  RVA 0x0374D870
    public void set_meshBakerTexturePackerForcePowerOfTwo(bool value);
    // 0x060004C5  slot 65535  RVA 0x0374D87C
    public System.Collections.Generic.List<DigitalOpus.MB.Core.ShaderTextureProperty> get_customShaderPropNames();
    // 0x060004C6  slot 65535  RVA 0x0374D884
    public void set_customShaderPropNames(System.Collections.Generic.List<DigitalOpus.MB.Core.ShaderTextureProperty> value);
    // 0x060004C7  slot 65535  RVA 0x0374D88C
    public bool get_considerNonTextureProperties();
    // 0x060004C8  slot 65535  RVA 0x0374D894
    public void set_considerNonTextureProperties(bool value);
    // 0x060004C9  slot 65535  RVA 0x0374D8A0
    public bool get_doMergeDistinctMaterialTexturesThatWouldExceedAtlasSize();
    // 0x060004CA  slot 65535  RVA 0x0374D8A8
    public void set_doMergeDistinctMaterialTexturesThatWouldExceedAtlasSize(bool value);
    // 0x060004CB  slot 65535  RVA 0x0374BE60
    public static void RunCorutineWithoutPause(System.Collections.IEnumerator cor, int recursionDepth);
    // 0x060004CC  slot 65535  RVA 0x0374D8B4
    public bool CombineTexturesIntoAtlases(DigitalOpus.MB.Core.ProgressUpdateDelegate progressInfo, MB_AtlasesAndRects resultAtlasesAndRects, UnityEngine.Material resultMaterial, System.Collections.Generic.List<UnityEngine.GameObject> objsToMesh, System.Collections.Generic.List<UnityEngine.Material> allowedMaterialsFilter, System.Collections.Generic.List<string> texPropsToIgnore, DigitalOpus.MB.Core.MB2_EditorMethodsInterface textureEditorMethods, System.Collections.Generic.List<DigitalOpus.MB.Core.AtlasPackingResult> packingResults, bool onlyPackRects, bool splitAtlasWhenPackingIfTooBig);
    // 0x060004CD  slot 65535  RVA 0x0374DB10
    public System.Collections.IEnumerator CombineTexturesIntoAtlasesCoroutine(DigitalOpus.MB.Core.ProgressUpdateDelegate progressInfo, MB_AtlasesAndRects resultAtlasesAndRects, UnityEngine.Material resultMaterial, System.Collections.Generic.List<UnityEngine.GameObject> objsToMesh, System.Collections.Generic.List<UnityEngine.Material> allowedMaterialsFilter, System.Collections.Generic.List<string> texPropsToIgnore, DigitalOpus.MB.Core.MB2_EditorMethodsInterface textureEditorMethods, CombineTexturesIntoAtlasesCoroutineResult coroutineResult, float maxTimePerFrame, System.Collections.Generic.List<DigitalOpus.MB.Core.AtlasPackingResult> packingResults, bool onlyPackRects, bool splitAtlasWhenPackingIfTooBig);
    // 0x060004CE  slot 65535  RVA 0x0374DA3C
    private System.Collections.IEnumerator _CombineTexturesIntoAtlases(DigitalOpus.MB.Core.ProgressUpdateDelegate progressInfo, CombineTexturesIntoAtlasesCoroutineResult result, MB_AtlasesAndRects resultAtlasesAndRects, UnityEngine.Material resultMaterial, System.Collections.Generic.List<UnityEngine.GameObject> objsToMesh, System.Collections.Generic.List<UnityEngine.Material> allowedMaterialsFilter, System.Collections.Generic.List<string> texPropsToIgnore, DigitalOpus.MB.Core.MB2_EditorMethodsInterface textureEditorMethods, System.Collections.Generic.List<DigitalOpus.MB.Core.AtlasPackingResult> atlasPackingResult, bool onlyPackRects, bool splitAtlasWhenPackingIfTooBig);
    // 0x060004CF  slot 65535  RVA 0x0374DBF8
    private TexturePipelineData LoadPipelineData(UnityEngine.Material resultMaterial, System.Collections.Generic.List<DigitalOpus.MB.Core.ShaderTextureProperty> texPropertyNames, System.Collections.Generic.List<UnityEngine.GameObject> objsToMesh, System.Collections.Generic.List<UnityEngine.Material> allowedMaterialsFilter, System.Collections.Generic.List<string> texPropsToIgnore, System.Collections.Generic.List<DigitalOpus.MB.Core.MB_TexSet> distinctMaterialTextures);
    // 0x060004D0  slot 65535  RVA 0x0374DDB0
    private System.Collections.IEnumerator __CombineTexturesIntoAtlases(DigitalOpus.MB.Core.ProgressUpdateDelegate progressInfo, CombineTexturesIntoAtlasesCoroutineResult result, MB_AtlasesAndRects resultAtlasesAndRects, TexturePipelineData data, DigitalOpus.MB.Core.MB2_EditorMethodsInterface textureEditorMethods);
    // 0x060004D1  slot 65535  RVA 0x0374DE50
    private System.Collections.IEnumerator __RunTexturePackerOnly(CombineTexturesIntoAtlasesCoroutineResult result, MB_AtlasesAndRects resultAtlasesAndRects, TexturePipelineData data, bool splitAtlasWhenPackingIfTooBig, DigitalOpus.MB.Core.MB2_EditorMethodsInterface textureEditorMethods, System.Collections.Generic.List<DigitalOpus.MB.Core.AtlasPackingResult> packingResult);
    // 0x060004D2  slot 65535  RVA 0x0374DEFC
    internal int _getNumTemporaryTextures();
    // 0x060004D3  slot 65535  RVA 0x0374DF48
    public UnityEngine.Texture2D _createTemporaryTexture(string propertyName, int w, int h, UnityEngine.TextureFormat texFormat, bool mipMaps, bool linear);
    // 0x060004D4  slot 65535  RVA 0x0374E164
    internal void AddTemporaryTexture(TemporaryTexture tt);
    // 0x060004D5  slot 65535  RVA 0x0374E1C8
    internal UnityEngine.Texture2D _createTextureCopy(string propertyName, UnityEngine.Texture2D t);
    // 0x060004D6  slot 65535  RVA 0x0374E384
    internal UnityEngine.Texture2D _resizeTexture(string propertyName, UnityEngine.Texture2D t, int w, int h);
    // 0x060004D7  slot 65535  RVA 0x0374E530
    internal void _destroyAllTemporaryTextures();
    // 0x060004D8  slot 65535  RVA 0x0374E6D8
    internal void _destroyTemporaryTextures(string propertyName);
    // 0x060004D9  slot 65535  RVA 0x0374EA48
    public void _restoreProceduralMaterials();
    // 0x060004DA  slot 65535  RVA 0x0374EA4C
    public void SuggestTreatment(System.Collections.Generic.List<UnityEngine.GameObject> objsToMesh, UnityEngine.Material[] resultMaterials, System.Collections.Generic.List<DigitalOpus.MB.Core.ShaderTextureProperty> _customShaderPropNames, System.Collections.Generic.List<string> texPropsToIgnore);
    // 0x060004DB  slot 65535  RVA 0x037506D8
    public static bool ShouldTextureBeLinear(DigitalOpus.MB.Core.ShaderTextureProperty shaderTextureProperty);
    // 0x060004DC  slot 65535  RVA 0x037505A4
    private string PrintList(System.Collections.Generic.List<UnityEngine.GameObject> gos);
    // 0x060004DD  slot 65535  RVA 0x0374C6A8
    public void .ctor();
    // 0x060004DE  slot 65535  RVA 0x037506F0
    private static void .cctor();
    // 0x1700008E
    public T textureBakeResults { get; set; }
    // 0x1700008F
    public T atlasPadding { get; set; }
    // 0x17000090
    public T maxAtlasSize { get; set; }
    // 0x17000091
    public T maxAtlasWidthOverride { get; set; }
    // 0x17000092
    public T maxAtlasHeightOverride { get; set; }
    // 0x17000093
    public T useMaxAtlasWidthOverride { get; set; }
    // 0x17000094
    public TProcessor useMaxAtlasHeightOverride { get; set; }
    // 0x17000095
    public FieldType resizePowerOfTwoTextures { get; set; }
    // 0x17000096
    public ReturnType fixOutOfBoundsUVs { get; set; }
    // 0x17000097
    public FieldType layerTexturePackerFastMesh { get; set; }
    // 0x17000098
    public FieldType maxTilingBakeSize { get; set; }
    // 0x17000099
    public ReturnType saveAtlasesAsAssets { get; set; }
    // 0x1700009A
    public ReturnType resultType { get; set; }
    // 0x1700009B
    public T packingAlgorithm { get; set; }
    // 0x1700009C
    public FieldType meshBakerTexturePackerForcePowerOfTwo { get; set; }
    // 0x1700009D
    public FieldType customShaderPropNames { get; set; }
    // 0x1700009E
    public T considerNonTextureProperties { get; set; }
    // 0x1700009F
    public T doMergeDistinctMaterialTexturesThatWouldExceedAtlasSize { get; set; }
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x020000AD
  public class MeshBakerMaterialTexture
  {
    // 0x04000379
    UnityEngine.Texture2D _t;
    // 0x0400037A
    float texelDensity;
    // 0x0400037B
    bool readyToBuildAtlases;
    // 0x0400037C
    DigitalOpus.MB.Core.DRect encapsulatingSamplingRect;
    // 0x0400037D
    DigitalOpus.MB.Core.DRect <matTilingRect>k__BackingField;
    // 0x0400037E
    int <isImportedAsNormalMap>k__BackingField;
    // 0x060004FB  slot 65535  RVA 0x04581F30
    public void set_t(UnityEngine.Texture2D value);
    // 0x060004FC  slot 65535  RVA 0x04581F38
    public DigitalOpus.MB.Core.DRect get_matTilingRect();
    // 0x060004FD  slot 65535  RVA 0x04581F44
    private void set_matTilingRect(DigitalOpus.MB.Core.DRect value);
    // 0x060004FE  slot 65535  RVA 0x04581F50
    public int get_isImportedAsNormalMap();
    // 0x060004FF  slot 65535  RVA 0x04581F58
    private void set_isImportedAsNormalMap(int value);
    // 0x06000500  slot 65535  RVA 0x04581F60
    public void .ctor(UnityEngine.Texture tx, UnityEngine.Vector2 matTilingOffset, UnityEngine.Vector2 matTilingScale, float texelDens, int isImportedAsNormalMap);
    // 0x06000501  slot 65535  RVA 0x04582108
    public DigitalOpus.MB.Core.DRect GetEncapsulatingSamplingRect();
    // 0x06000502  slot 65535  RVA 0x04582114
    public void SetEncapsulatingSamplingRect(DigitalOpus.MB.Core.MB_TexSet ts, DigitalOpus.MB.Core.DRect r);
    // 0x06000503  slot 65535  RVA 0x04582120
    public UnityEngine.Texture2D GetTexture2D();
    // 0x06000504  slot 65535  RVA 0x04582224
    public bool get_isNull();
    // 0x06000505  slot 65535  RVA 0x04582290
    public int get_width();
    // 0x06000506  slot 65535  RVA 0x04582328
    public int get_height();
    // 0x06000507  slot 65535  RVA 0x045823C0
    public string GetTexName();
    // 0x06000508  slot 65535  RVA 0x04582468
    public bool AreTexturesEqual(DigitalOpus.MB.Core.MeshBakerMaterialTexture b);
    // 0x06000509  slot 65535  RVA 0x045824EC
    private static void .cctor();
    // 0x170000A8
    public void t { get; set; }
    // 0x170000A9
    public T matTilingRect { get; set; }
    // 0x170000AA
    public T isImportedAsNormalMap { get; set; }
    // 0x170000AB
    public T isNull { get; set; }
    // 0x170000AC
    public T width { get; set; }
    // 0x170000AD
    public T height { get; set; }
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x020000AE
  public class MatAndTransformToMerged
  {
    // 0x0400037F
    UnityEngine.Material mat;
    // 0x04000380
    DigitalOpus.MB.Core.DRect <obUVRectIfTilingSame>k__BackingField;
    // 0x04000381
    DigitalOpus.MB.Core.DRect <samplingRectMatAndUVTiling>k__BackingField;
    // 0x04000382
    DigitalOpus.MB.Core.DRect <materialTiling>k__BackingField;
    // 0x04000383
    string objName;
    // 0x0600050A  slot 65535  RVA 0x04581AA0
    public DigitalOpus.MB.Core.DRect get_obUVRectIfTilingSame();
    // 0x0600050B  slot 65535  RVA 0x04581AAC
    private void set_obUVRectIfTilingSame(DigitalOpus.MB.Core.DRect value);
    // 0x0600050C  slot 65535  RVA 0x04581AB8
    public DigitalOpus.MB.Core.DRect get_samplingRectMatAndUVTiling();
    // 0x0600050D  slot 65535  RVA 0x04581AC4
    private void set_samplingRectMatAndUVTiling(DigitalOpus.MB.Core.DRect value);
    // 0x0600050E  slot 65535  RVA 0x04581AD0
    public DigitalOpus.MB.Core.DRect get_materialTiling();
    // 0x0600050F  slot 65535  RVA 0x04581ADC
    private void set_materialTiling(DigitalOpus.MB.Core.DRect value);
    // 0x06000510  slot 65535  RVA 0x04581AE8
    public void .ctor(DigitalOpus.MB.Core.DRect obUVrect, bool fixOutOfBoundsUVs);
    // 0x06000511  slot 65535  RVA 0x04581BB8
    public void .ctor(DigitalOpus.MB.Core.DRect obUVrect, bool fixOutOfBoundsUVs, UnityEngine.Material m);
    // 0x06000512  slot 65535  RVA 0x04581B4C
    private void _init(DigitalOpus.MB.Core.DRect obUVrect, bool fixOutOfBoundsUVs, UnityEngine.Material m);
    // 0x06000513  slot 0  RVA 0x04581C28
    public virtual bool Equals(object obj);
    // 0x06000514  slot 2  RVA 0x04581D18
    public virtual int GetHashCode();
    // 0x06000515  slot 65535  RVA 0x04581DA4
    public string GetMaterialName();
    // 0x06000516  slot 65535  RVA 0x04581E7C
    public void AssignInitialValuesForMaterialTilingAndSamplingRectMatAndUVTiling(bool allTexturesUseSameMatTiling, DigitalOpus.MB.Core.DRect matTiling);
    // 0x170000AE
    public T obUVRectIfTilingSame { get; set; }
    // 0x170000AF
    public T samplingRectMatAndUVTiling { get; set; }
    // 0x170000B0
    public T materialTiling { get; set; }
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x020000AF
  public class MatsAndGOs
  {
    // 0x04000384
    System.Collections.Generic.List<DigitalOpus.MB.Core.MatAndTransformToMerged> mats;
    // 0x04000385
    System.Collections.Generic.List<UnityEngine.GameObject> gos;
    // 0x06000517  slot 65535  RVA 0x04581F28
    public void .ctor();
  }
}

  // token 0x020000B1
  private interface PipelineVariation
  {
    // 0x06000537  slot 0  no body
    public virtual void GetRectsForTextureBakeResults(UnityEngine.Rect allPropsUseSameTiling_encapsulatingSamplingRect, UnityEngine.Rect propsUseDifferntTiling_obUVRect);
    // 0x06000538  slot 1  no body
    public virtual void SetTilingTreatmentAndAdjustEncapsulatingSamplingRect(DigitalOpus.MB.Core.MB_TextureTilingTreatment newTilingTreatment);
    // 0x06000539  slot 2  no body
    public virtual UnityEngine.Rect GetMaterialTilingRectForTextureBakerResults(int materialIndex);
    // 0x0600053A  slot 3  no body
    public virtual void AdjustResultMaterialNonTextureProperties(UnityEngine.Material resultMaterial, System.Collections.Generic.List<DigitalOpus.MB.Core.ShaderTextureProperty> props);
  }

  // token 0x020000B2
  private class PipelineVariationAllTexturesUseSameMatTiling
  {
    // 0x04000390
    DigitalOpus.MB.Core.MB_TexSet texSet;
    // 0x0600053B  slot 65535  RVA 0x048094EC
    public void .ctor(DigitalOpus.MB.Core.MB_TexSet ts);
    // 0x0600053C  slot 4  RVA 0x04809518
    public virtual sealed void GetRectsForTextureBakeResults(UnityEngine.Rect allPropsUseSameTiling_encapsulatingSamplingRect, UnityEngine.Rect propsUseDifferntTiling_obUVRect);
    // 0x0600053D  slot 5  RVA 0x04809624
    public virtual sealed void SetTilingTreatmentAndAdjustEncapsulatingSamplingRect(DigitalOpus.MB.Core.MB_TextureTilingTreatment newTilingTreatment);
    // 0x0600053E  slot 6  RVA 0x04809794
    public virtual sealed UnityEngine.Rect GetMaterialTilingRectForTextureBakerResults(int materialIndex);
    // 0x0600053F  slot 7  RVA 0x04809844
    public virtual sealed void AdjustResultMaterialNonTextureProperties(UnityEngine.Material resultMaterial, System.Collections.Generic.List<DigitalOpus.MB.Core.ShaderTextureProperty> props);
  }

  // token 0x020000B3
  private class PipelineVariationSomeTexturesUseDifferentMatTiling
  {
    // 0x04000391
    DigitalOpus.MB.Core.MB_TexSet texSet;
    // 0x06000540  slot 65535  RVA 0x04809848
    public void .ctor(DigitalOpus.MB.Core.MB_TexSet ts);
    // 0x06000541  slot 4  RVA 0x04809874
    public virtual sealed void GetRectsForTextureBakeResults(UnityEngine.Rect allPropsUseSameTiling_encapsulatingSamplingRect, UnityEngine.Rect propsUseDifferntTiling_obUVRect);
    // 0x06000542  slot 5  RVA 0x0480999C
    public virtual sealed void SetTilingTreatmentAndAdjustEncapsulatingSamplingRect(DigitalOpus.MB.Core.MB_TextureTilingTreatment newTilingTreatment);
    // 0x06000543  slot 6  RVA 0x04809B0C
    public virtual sealed UnityEngine.Rect GetMaterialTilingRectForTextureBakerResults(int materialIndex);
    // 0x06000544  slot 7  RVA 0x04809B4C
    public virtual sealed void AdjustResultMaterialNonTextureProperties(UnityEngine.Material resultMaterial, System.Collections.Generic.List<DigitalOpus.MB.Core.ShaderTextureProperty> props);
  }

namespace DigitalOpus.MB.Core
{
  // token 0x020000B0
  public class MB_TexSet
  {
    // 0x04000386
    DigitalOpus.MB.Core.MeshBakerMaterialTexture[] ts;
    // 0x04000387
    DigitalOpus.MB.Core.MatsAndGOs matsAndGOs;
    // 0x04000388
    bool <allTexturesUseSameMatTiling>k__BackingField;
    // 0x04000389
    bool <thisIsOnlyTexSetInAtlas>k__BackingField;
    // 0x0400038A
    DigitalOpus.MB.Core.MB_TextureTilingTreatment <tilingTreatment>k__BackingField;
    // 0x0400038B
    UnityEngine.Vector2 <obUVoffset>k__BackingField;
    // 0x0400038C
    UnityEngine.Vector2 <obUVscale>k__BackingField;
    // 0x0400038D
    int idealWidth_pix;
    // 0x0400038E
    int idealHeight_pix;
    // 0x0400038F
    PipelineVariation pipelineVariation;
    // 0x06000518  slot 65535  RVA 0x03CE5648
    public bool get_allTexturesUseSameMatTiling();
    // 0x06000519  slot 65535  RVA 0x03CE5650
    private void set_allTexturesUseSameMatTiling(bool value);
    // 0x0600051A  slot 65535  RVA 0x03CE565C
    public bool get_thisIsOnlyTexSetInAtlas();
    // 0x0600051B  slot 65535  RVA 0x03CE5664
    private void set_thisIsOnlyTexSetInAtlas(bool value);
    // 0x0600051C  slot 65535  RVA 0x03CE5670
    public DigitalOpus.MB.Core.MB_TextureTilingTreatment get_tilingTreatment();
    // 0x0600051D  slot 65535  RVA 0x03CE5678
    private void set_tilingTreatment(DigitalOpus.MB.Core.MB_TextureTilingTreatment value);
    // 0x0600051E  slot 65535  RVA 0x03CE5680
    public UnityEngine.Vector2 get_obUVoffset();
    // 0x0600051F  slot 65535  RVA 0x03CE5688
    private void set_obUVoffset(UnityEngine.Vector2 value);
    // 0x06000520  slot 65535  RVA 0x03CE5690
    public UnityEngine.Vector2 get_obUVscale();
    // 0x06000521  slot 65535  RVA 0x03CE5698
    private void set_obUVscale(UnityEngine.Vector2 value);
    // 0x06000522  slot 65535  RVA 0x03CE56A0
    internal DigitalOpus.MB.Core.DRect get_obUVrect();
    // 0x06000523  slot 65535  RVA 0x03CE56DC
    public void .ctor(DigitalOpus.MB.Core.MeshBakerMaterialTexture[] tss, UnityEngine.Vector2 uvOffset, UnityEngine.Vector2 uvScale, DigitalOpus.MB.Core.MB_TextureTilingTreatment treatment);
    // 0x06000524  slot 65535  RVA 0x03CE5848
    internal bool IsEqual(object obj, bool fixOutOfBoundsUVs, DigitalOpus.MB.Core.MB3_TextureCombinerNonTextureProperties resultMaterialTextureBlender);
    // 0x06000525  slot 65535  RVA 0x03CD725C
    public UnityEngine.Vector2 GetMaxRawTextureHeightWidth();
    // 0x06000526  slot 65535  RVA 0x03CE5AA0
    private UnityEngine.Rect GetEncapsulatingSamplingRectIfTilingSame();
    // 0x06000527  slot 65535  RVA 0x03CD5ABC
    public void SetEncapsulatingSamplingRectWhenMergingTexSets(DigitalOpus.MB.Core.DRect newEncapsulatingSamplingRect);
    // 0x06000528  slot 65535  RVA 0x03CE5B34
    public void SetEncapsulatingSamplingRectForTesting(int propIdx, DigitalOpus.MB.Core.DRect newEncapsulatingSamplingRect);
    // 0x06000529  slot 65535  RVA 0x03CE5B80
    public void SetEncapsulatingRect(int propIdx, bool considerMeshUVs);
    // 0x0600052A  slot 65535  RVA 0x03CDB734
    public void CreateColoredTexToReplaceNull(string propName, int propIdx, bool considerMeshUVs, DigitalOpus.MB.Core.MB3_TextureCombiner combiner, UnityEngine.Color col, bool isLinear);
    // 0x0600052B  slot 65535  RVA 0x03CE5C3C
    public void SetThisIsOnlyTexSetInAtlasTrue();
    // 0x0600052C  slot 65535  RVA 0x03CD52E0
    public void SetAllTexturesUseSameMatTilingTrue();
    // 0x0600052D  slot 65535  RVA 0x03CE5C48
    public void AdjustResultMaterialNonTextureProperties(UnityEngine.Material resultMaterial, System.Collections.Generic.List<DigitalOpus.MB.Core.ShaderTextureProperty> props);
    // 0x0600052E  slot 65535  RVA 0x03CDA6E0
    public void SetTilingTreatmentAndAdjustEncapsulatingSamplingRect(DigitalOpus.MB.Core.MB_TextureTilingTreatment newTilingTreatment);
    // 0x0600052F  slot 65535  RVA 0x03CDE210
    internal void GetRectsForTextureBakeResults(UnityEngine.Rect allPropsUseSameTiling_encapsulatingSamplingRect, UnityEngine.Rect propsUseDifferntTiling_obUVRect);
    // 0x06000530  slot 65535  RVA 0x03CDE2D4
    internal UnityEngine.Rect GetMaterialTilingRectForTextureBakerResults(int materialIndex);
    // 0x06000531  slot 65535  RVA 0x03CD5348
    internal void CalcInitialFullSamplingRects(bool fixOutOfBoundsUVs);
    // 0x06000532  slot 65535  RVA 0x03CD5550
    internal void CalcMatAndUVSamplingRects();
    // 0x06000533  slot 65535  RVA 0x03CD56B0
    public bool AllTexturesAreSameForMerge(DigitalOpus.MB.Core.MB_TexSet other, bool considerNonTextureProperties, DigitalOpus.MB.Core.MB3_TextureCombinerNonTextureProperties resultMaterialTextureBlender);
    // 0x06000534  slot 65535  RVA 0x03CE5D10
    public void DrawRectsToMergeGizmos(UnityEngine.Color encC, UnityEngine.Color innerC);
    // 0x06000535  slot 65535  RVA 0x03CD4FC4
    internal string GetDescription();
    // 0x06000536  slot 65535  RVA 0x03CE5F78
    internal string GetMatSubrectDescriptions();
    // 0x170000B1
    public T allTexturesUseSameMatTiling { get; set; }
    // 0x170000B2
    public T thisIsOnlyTexSetInAtlas { get; set; }
    // 0x170000B3
    public T tilingTreatment { get; set; }
    // 0x170000B4
    public T obUVoffset { get; set; }
    // 0x170000B5
    public T obUVscale { get; set; }
    // 0x170000B6
    public T obUVrect { get; set; }
  }
}

namespace DigitalOpus.MB.Core
{
  // token 0x020000B4
  public class MB3_TextureCombinerMerging
  {
    // 0x04000392
    bool DO_INTEGRITY_CHECKS;
    // 0x04000393
    bool _HasBeenInitialized;
    // 0x04000394
    bool _considerNonTextureProperties;
    // 0x04000395
    DigitalOpus.MB.Core.MB3_TextureCombinerNonTextureProperties resultMaterialTextureBlender;
    // 0x04000396
    bool fixOutOfBoundsUVs;
    // 0x04000397
    DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL;
    // 0x04000398
    bool LOG_LEVEL_TRACE_MERGE_MAT_SUBRECTS;
    // 0x06000545  slot 65535  RVA 0x03CD3910
    public static UnityEngine.Rect BuildTransformMeshUV2AtlasRect(bool considerMeshUVs, UnityEngine.Rect _atlasRect, UnityEngine.Rect _obUVRect, UnityEngine.Rect _sourceMaterialTiling, UnityEngine.Rect _encapsulatingRect);
    // 0x06000546  slot 65535  RVA 0x03CD3CC0
    public void .ctor(bool considerNonTextureProps, DigitalOpus.MB.Core.MB3_TextureCombinerNonTextureProperties resultMaterialTexBlender, bool fixObUVs, DigitalOpus.MB.Core.MB2_LogLevel logLevel);
    // 0x06000547  slot 65535  RVA 0x03CD3D2C
    public void MergeOverlappingDistinctMaterialTexturesAndCalcMaterialSubrects(System.Collections.Generic.List<DigitalOpus.MB.Core.MB_TexSet> distinctMaterialTextures);
    // 0x06000548  slot 65535  RVA 0x03CD64B8
    public void MergeDistinctMaterialTexturesThatWouldExceedMaxAtlasSizeAndCalcMaterialSubrects(System.Collections.Generic.List<DigitalOpus.MB.Core.MB_TexSet> distinctMaterialTextures, int maxAtlasSize);
    // 0x06000549  slot 65535  RVA 0x03CD5B5C
    public void DoIntegrityCheckMergedEncapsulatingSamplingRects(System.Collections.Generic.List<DigitalOpus.MB.Core.MB_TexSet> distinctMaterialTextures);
    // 0x0600054A  slot 65535  RVA 0x03CD7330
    private static void .cctor();
  }
}

  // token 0x020000B6
  public interface MaterialProperty
  {
    // 0x06000558  slot 0  no body
    public virtual string get_PropertyName();
    // 0x06000559  slot 1  no body
    public virtual void set_PropertyName(string value);
    // 0x0600055A  slot 2  no body
    public virtual MaterialPropertyValueAveraged GetAverageCalculator();
    // 0x0600055B  slot 3  no body
    public virtual object GetDefaultValue();
    // 0x170000B7
    public T PropertyName { get; set; }
  }

  // token 0x020000B7
  public class MaterialPropertyFloat
  {
    // 0x040003A2
    string <PropertyName>k__BackingField;
    // 0x040003A3
    MaterialPropertyValueAveragedFloat _averageCalc;
    // 0x040003A4
    float _defaultValue;
    // 0x0600055C  slot 4  RVA 0x047FCFD0
    public virtual sealed string get_PropertyName();
    // 0x0600055D  slot 5  RVA 0x047FCFD8
    public virtual sealed void set_PropertyName(string value);
    // 0x0600055E  slot 65535  RVA 0x047FCFE0
    public void .ctor(string name, float defValue);
    // 0x0600055F  slot 6  RVA 0x047FD06C
    public virtual sealed MaterialPropertyValueAveraged GetAverageCalculator();
    // 0x06000560  slot 7  RVA 0x047FD074
    public virtual sealed object GetDefaultValue();
    // 0x170000B8
    public T PropertyName { get; set; }
  }

  // token 0x020000B8
  public class MaterialPropertyColor
  {
    // 0x040003A5
    string <PropertyName>k__BackingField;
    // 0x040003A6
    MaterialPropertyValueAveragedColor _averageCalc;
    // 0x040003A7
    UnityEngine.Color _defaultValue;
    // 0x06000561  slot 4  RVA 0x047FCEB4
    public virtual sealed string get_PropertyName();
    // 0x06000562  slot 5  RVA 0x047FCEBC
    public virtual sealed void set_PropertyName(string value);
    // 0x06000563  slot 65535  RVA 0x047FCEC4
    public void .ctor(string name, UnityEngine.Color defaultVal);
    // 0x06000564  slot 6  RVA 0x047FCF68
    public virtual sealed MaterialPropertyValueAveraged GetAverageCalculator();
    // 0x06000565  slot 7  RVA 0x047FCF70
    public virtual sealed object GetDefaultValue();
    // 0x170000B9
    public T PropertyName { get; set; }
  }

  // token 0x020000B9
  public interface MaterialPropertyValueAveraged
  {
    // 0x06000566  slot 0  no body
    public virtual void TryGetPropValueFromMaterialAndBlendIntoAverage(UnityEngine.Material mat, MaterialProperty property);
    // 0x06000567  slot 1  no body
    public virtual object GetAverage();
    // 0x06000568  slot 2  no body
    public virtual int NumValues();
    // 0x06000569  slot 3  no body
    public virtual void SetAverageValueOrDefaultOnMaterial(UnityEngine.Material mat, MaterialProperty property);
  }

  // token 0x020000BA
  public class MaterialPropertyValueAveragedFloat
  {
    // 0x040003A8
    float averageVal;
    // 0x040003A9
    int numValues;
    // 0x0600056A  slot 4  RVA 0x047FD568
    public virtual sealed void TryGetPropValueFromMaterialAndBlendIntoAverage(UnityEngine.Material mat, MaterialProperty property);
    // 0x0600056B  slot 5  RVA 0x047FD6D8
    public virtual sealed object GetAverage();
    // 0x0600056C  slot 6  RVA 0x047FD738
    public virtual sealed int NumValues();
    // 0x0600056D  slot 7  RVA 0x047FD740
    public virtual sealed void SetAverageValueOrDefaultOnMaterial(UnityEngine.Material mat, MaterialProperty property);
    // 0x0600056E  slot 65535  RVA 0x047FD064
    public void .ctor();
  }

  // token 0x020000BB
  public class MaterialPropertyValueAveragedColor
  {
    // 0x040003AA
    UnityEngine.Color averageVal;
    // 0x040003AB
    int numValues;
    // 0x0600056F  slot 4  RVA 0x047FD0D4
    public virtual sealed void TryGetPropValueFromMaterialAndBlendIntoAverage(UnityEngine.Material mat, MaterialProperty property);
    // 0x06000570  slot 5  RVA 0x047FD2E4
    public virtual sealed object GetAverage();
    // 0x06000571  slot 6  RVA 0x047FD344
    public virtual sealed int NumValues();
    // 0x06000572  slot 7  RVA 0x047FD34C
    public virtual sealed void SetAverageValueOrDefaultOnMaterial(UnityEngine.Material mat, MaterialProperty property);
    // 0x06000573  slot 65535  RVA 0x047FCF60
    public void .ctor();
  }

  // token 0x020000BC
  public sealed struct TexPropertyNameColorPair
  {
    // 0x040003AC
    string name;
    // 0x040003AD
    UnityEngine.Color color;
    // 0x06000574  slot 65535  RVA 0x047FE79C
    public void .ctor(string nm, UnityEngine.Color col);
  }

  // token 0x020000BD
  private interface NonTextureProperties
  {
    // 0x06000575  slot 0  no body
    public virtual bool NonTexturePropertiesAreEqual(UnityEngine.Material a, UnityEngine.Material b);
    // 0x06000576  slot 1  no body
    public virtual UnityEngine.Texture2D TintTextureWithTextureCombiner(UnityEngine.Texture2D t, DigitalOpus.MB.Core.MB_TexSet sourceMaterial, DigitalOpus.MB.Core.ShaderTextureProperty shaderPropertyName);
    // 0x06000577  slot 2  no body
    public virtual void AdjustNonTextureProperties(UnityEngine.Material resultMat, System.Collections.Generic.List<DigitalOpus.MB.Core.ShaderTextureProperty> texPropertyNames, DigitalOpus.MB.Core.MB2_EditorMethodsInterface editorMethods);
    // 0x06000578  slot 3  no body
    public virtual UnityEngine.Color GetColorForTemporaryTexture(UnityEngine.Material matIfBlender, DigitalOpus.MB.Core.ShaderTextureProperty texProperty);
    // 0x06000579  slot 4  no body
    public virtual UnityEngine.Color GetColorAsItWouldAppearInAtlasIfNoTexture(UnityEngine.Material matIfBlender, DigitalOpus.MB.Core.ShaderTextureProperty texProperty);
  }

  // token 0x020000BE
  private class NonTexturePropertiesDontBlendProps
  {
    // 0x040003AE
    DigitalOpus.MB.Core.MB3_TextureCombinerNonTextureProperties _textureProperties;
    // 0x0600057A  slot 65535  RVA 0x047FE2B0
    public void .ctor(DigitalOpus.MB.Core.MB3_TextureCombinerNonTextureProperties textureProperties);
    // 0x0600057B  slot 4  RVA 0x047FE2DC
    public virtual sealed bool NonTexturePropertiesAreEqual(UnityEngine.Material a, UnityEngine.Material b);
    // 0x0600057C  slot 5  RVA 0x047FE2E4
    public virtual sealed UnityEngine.Texture2D TintTextureWithTextureCombiner(UnityEngine.Texture2D t, DigitalOpus.MB.Core.MB_TexSet sourceMaterial, DigitalOpus.MB.Core.ShaderTextureProperty shaderPropertyName);
    // 0x0600057D  slot 6  RVA 0x047FE364
    public virtual sealed void AdjustNonTextureProperties(UnityEngine.Material resultMat, System.Collections.Generic.List<DigitalOpus.MB.Core.ShaderTextureProperty> texPropertyNames, DigitalOpus.MB.Core.MB2_EditorMethodsInterface editorMethods);
    // 0x0600057E  slot 8  RVA 0x047FE650
    public virtual sealed UnityEngine.Color GetColorAsItWouldAppearInAtlasIfNoTexture(UnityEngine.Material matIfBlender, DigitalOpus.MB.Core.ShaderTextureProperty texProperty);
    // 0x0600057F  slot 7  RVA 0x047FE658
    public virtual sealed UnityEngine.Color GetColorForTemporaryTexture(UnityEngine.Material matIfBlender, DigitalOpus.MB.Core.ShaderTextureProperty texProperty);
  }

  // token 0x020000BF
  private class NonTexturePropertiesBlendProps
  {
    // 0x040003AF
    DigitalOpus.MB.Core.MB3_TextureCombinerNonTextureProperties _textureProperties;
    // 0x040003B0
    DigitalOpus.MB.Core.TextureBlender resultMaterialTextureBlender;
    // 0x06000580  slot 65535  RVA 0x047FD954
    public void .ctor(DigitalOpus.MB.Core.MB3_TextureCombinerNonTextureProperties textureProperties, DigitalOpus.MB.Core.TextureBlender resultMats);
    // 0x06000581  slot 4  RVA 0x047FD98C
    public virtual sealed bool NonTexturePropertiesAreEqual(UnityEngine.Material a, UnityEngine.Material b);
    // 0x06000582  slot 5  RVA 0x047FDA54
    public virtual sealed UnityEngine.Texture2D TintTextureWithTextureCombiner(UnityEngine.Texture2D t, DigitalOpus.MB.Core.MB_TexSet sourceMaterial, DigitalOpus.MB.Core.ShaderTextureProperty shaderPropertyName);
    // 0x06000583  slot 6  RVA 0x047FDE20
    public virtual sealed void AdjustNonTextureProperties(UnityEngine.Material resultMat, System.Collections.Generic.List<DigitalOpus.MB.Core.ShaderTextureProperty> texPropertyNames, DigitalOpus.MB.Core.MB2_EditorMethodsInterface editorMethods);
    // 0x06000584  slot 8  RVA 0x047FE05C
    public virtual sealed UnityEngine.Color GetColorAsItWouldAppearInAtlasIfNoTexture(UnityEngine.Material matIfBlender, DigitalOpus.MB.Core.ShaderTextureProperty texProperty);
    // 0x06000585  slot 7  RVA 0x047FE1E8
    public virtual sealed UnityEngine.Color GetColorForTemporaryTexture(UnityEngine.Material matIfBlender, DigitalOpus.MB.Core.ShaderTextureProperty texProperty);
  }

namespace DigitalOpus.MB.Core
{
  // token 0x020000B5
  public class MB3_TextureCombinerNonTextureProperties
  {
    // 0x04000399
    UnityEngine.Color NEUTRAL_NORMAL_MAP_COLOR;
    // 0x0400039A
    TexPropertyNameColorPair[] defaultTextureProperty2DefaultColorMap;
    // 0x0400039B
    MaterialProperty[] _nonTextureProperties;
    // 0x0400039C
    DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL;
    // 0x0400039D
    bool _considerNonTextureProperties;
    // 0x0400039E
    DigitalOpus.MB.Core.TextureBlender resultMaterialTextureBlender;
    // 0x0400039F
    DigitalOpus.MB.Core.TextureBlender[] textureBlenders;
    // 0x040003A0
    System.Collections.Generic.Dictionary<string, UnityEngine.Color> textureProperty2DefaultColorMap;
    // 0x040003A1
    NonTextureProperties _nonTexturePropertiesBlender;
    // 0x0600054B  slot 65535  RVA 0x03CD7334
    public void .ctor(DigitalOpus.MB.Core.MB2_LogLevel ll, bool considerNonTextureProps);
    // 0x0600054C  slot 65535  RVA 0x03CD7B74
    internal void CollectAverageValuesOfNonTextureProperties(UnityEngine.Material resultMaterial, UnityEngine.Material mat);
    // 0x0600054D  slot 65535  RVA 0x03CD7D7C
    internal void LoadTextureBlendersIfNeeded(UnityEngine.Material resultMaterial);
    // 0x0600054E  slot 65535  RVA 0x03CD8538
    private static bool InterfaceFilter(System.Type typeObj, object criteriaObj);
    // 0x0600054F  slot 65535  RVA 0x03CD8390
    private void FindBestTextureBlender(UnityEngine.Material resultMaterial);
    // 0x06000550  slot 65535  RVA 0x03CD7DB4
    private void LoadTextureBlenders();
    // 0x06000551  slot 65535  RVA 0x03CD86BC
    internal bool NonTexturePropertiesAreEqual(UnityEngine.Material a, UnityEngine.Material b);
    // 0x06000552  slot 65535  RVA 0x03CD8780
    internal UnityEngine.Texture2D TintTextureWithTextureCombiner(UnityEngine.Texture2D t, DigitalOpus.MB.Core.MB_TexSet sourceMaterial, DigitalOpus.MB.Core.ShaderTextureProperty shaderPropertyName);
    // 0x06000553  slot 65535  RVA 0x03CD8858
    internal void AdjustNonTextureProperties(UnityEngine.Material resultMat, System.Collections.Generic.List<DigitalOpus.MB.Core.ShaderTextureProperty> texPropertyNames, DigitalOpus.MB.Core.MB2_EditorMethodsInterface editorMethods);
    // 0x06000554  slot 65535  RVA 0x03CD8988
    internal UnityEngine.Color GetColorAsItWouldAppearInAtlasIfNoTexture(UnityEngine.Material matIfBlender, DigitalOpus.MB.Core.ShaderTextureProperty texProperty);
    // 0x06000555  slot 65535  RVA 0x03CD8A50
    internal UnityEngine.Color GetColorForTemporaryTexture(UnityEngine.Material matIfBlender, DigitalOpus.MB.Core.ShaderTextureProperty texProperty);
    // 0x06000556  slot 65535  RVA 0x03CD858C
    private DigitalOpus.MB.Core.TextureBlender FindMatchingTextureBlender(string shaderName);
    // 0x06000557  slot 65535  RVA 0x03CD8B18
    private static void .cctor();
  }
}

  // token 0x020000C1
  private sealed class <CreateAtlases>d__1
  {
    // 0x040003B1
    int <>1__state;
    // 0x040003B2
    object <>2__current;
    // 0x040003B3
    DigitalOpus.MB.Core.AtlasPackingResult packedAtlasRects;
    // 0x040003B4
    DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL;
    // 0x040003B5
    TexturePipelineData data;
    // 0x040003B6
    DigitalOpus.MB.Core.MB3_TextureCombiner combiner;
    // 0x040003B7
    DigitalOpus.MB.Core.ProgressUpdateDelegate progressInfo;
    // 0x040003B8
    DigitalOpus.MB.Core.MB2_EditorMethodsInterface textureEditorMethods;
    // 0x040003B9
    UnityEngine.Texture2D[] atlases;
    // 0x040003BA
    UnityEngine.Rect[] <uvRects>5__2;
    // 0x040003BB
    int <atlasSizeX>5__3;
    // 0x040003BC
    int <atlasSizeY>5__4;
    // 0x040003BD
    int <propIdx>5__5;
    // 0x040003BE
    DigitalOpus.MB.Core.ShaderTextureProperty <property>5__6;
    // 0x040003BF
    UnityEngine.Color[][] <atlasPixels>5__7;
    // 0x040003C0
    bool <isNormalMap>5__8;
    // 0x040003C1
    int <texSetIdx>5__9;
    // 0x0600058A  slot 65535  RVA 0x047FF230
    public void .ctor(int <>1__state);
    // 0x0600058B  slot 5  RVA 0x047FF25C
    private virtual sealed void System.IDisposable.Dispose();
    // 0x0600058C  slot 6  RVA 0x047FF260
    private virtual sealed bool MoveNext();
    // 0x0600058D  slot 4  RVA 0x04800238
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x0600058E  slot 8  RVA 0x04800240
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x0600058F  slot 7  RVA 0x04800280
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x170000BA
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x170000BB
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x020000C2
  private sealed class <CopyScaledAndTiledToAtlas>d__2
  {
    // 0x040003C2
    int <>1__state;
    // 0x040003C3
    object <>2__current;
    // 0x040003C4
    DigitalOpus.MB.Core.MeshBakerMaterialTexture source;
    // 0x040003C5
    DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL;
    // 0x040003C6
    int targX;
    // 0x040003C7
    int targY;
    // 0x040003C8
    int targW;
    // 0x040003C9
    int targH;
    // 0x040003CA
    DigitalOpus.MB.Core.AtlasPadding padding;
    // 0x040003CB
    DigitalOpus.MB.Core.DRect srcSamplingRect;
    // 0x040003CC
    TexturePipelineData data;
    // 0x040003CD
    DigitalOpus.MB.Core.MB3_TextureCombiner combiner;
    // 0x040003CE
    DigitalOpus.MB.Core.ShaderTextureProperty shaderPropertyName;
    // 0x040003CF
    DigitalOpus.MB.Core.MB_TexSet sourceMaterial;
    // 0x040003D0
    DigitalOpus.MB.Core.ProgressUpdateDelegate progressInfo;
    // 0x040003D1
    UnityEngine.Color[][] atlasPixels;
    // 0x040003D2
    int <w>5__2;
    // 0x040003D3
    int <h>5__3;
    // 0x040003D4
    int <i>5__4;
    // 0x040003D5
    int <j>5__5;
    // 0x06000590  slot 65535  RVA 0x047FE7AC
    public void .ctor(int <>1__state);
    // 0x06000591  slot 5  RVA 0x047FE7D8
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000592  slot 6  RVA 0x047FE7DC
    private virtual sealed bool MoveNext();
    // 0x06000593  slot 4  RVA 0x047FF1E0
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x06000594  slot 8  RVA 0x047FF1E8
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000595  slot 7  RVA 0x047FF228
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x170000BC
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x170000BD
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace DigitalOpus.MB.Core
{
  // token 0x020000C0
  internal class MB3_TextureCombinerPackerMeshBaker : DigitalOpus.MB.Core.MB3_TextureCombinerPackerRoot
  {
    // 0x06000586  slot 8  RVA 0x03CD8B8C
    public virtual bool Validate(TexturePipelineData data);
    // 0x06000587  slot 11  RVA 0x03CD8B94
    public virtual System.Collections.IEnumerator CreateAtlases(DigitalOpus.MB.Core.ProgressUpdateDelegate progressInfo, TexturePipelineData data, DigitalOpus.MB.Core.MB3_TextureCombiner combiner, DigitalOpus.MB.Core.AtlasPackingResult packedAtlasRects, UnityEngine.Texture2D[] atlases, DigitalOpus.MB.Core.MB2_EditorMethodsInterface textureEditorMethods, DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL);
    // 0x06000588  slot 65535  RVA 0x03CD8C40
    internal static System.Collections.IEnumerator CopyScaledAndTiledToAtlas(DigitalOpus.MB.Core.MeshBakerMaterialTexture source, DigitalOpus.MB.Core.MB_TexSet sourceMaterial, DigitalOpus.MB.Core.ShaderTextureProperty shaderPropertyName, DigitalOpus.MB.Core.DRect srcSamplingRect, int targX, int targY, int targW, int targH, DigitalOpus.MB.Core.AtlasPadding padding, UnityEngine.Color[][] atlasPixels, bool isNormalMap, TexturePipelineData data, DigitalOpus.MB.Core.MB3_TextureCombiner combiner, DigitalOpus.MB.Core.ProgressUpdateDelegate progressInfo, DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL);
    // 0x06000589  slot 65535  RVA 0x03CD8D3C
    public void .ctor();
  }
}

  // token 0x020000C4
  private sealed class <ConvertTexturesToReadableFormats>d__1
  {
    // 0x040003D6
    int <>1__state;
    // 0x040003D7
    object <>2__current;
    // 0x0600059B  slot 65535  RVA 0x04800288
    public void .ctor(int <>1__state);
    // 0x0600059C  slot 5  RVA 0x048002B4
    private virtual sealed void System.IDisposable.Dispose();
    // 0x0600059D  slot 6  RVA 0x048002B8
    private virtual sealed bool MoveNext();
    // 0x0600059E  slot 4  RVA 0x048002D0
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x0600059F  slot 8  RVA 0x048002D8
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060005A0  slot 7  RVA 0x04800318
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x170000BE
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x170000BF
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x020000C5
  private sealed class <CreateAtlases>d__3
  {
    // 0x040003D8
    int <>1__state;
    // 0x040003D9
    object <>2__current;
    // 0x040003DA
    DigitalOpus.MB.Core.AtlasPackingResult packedAtlasRects;
    // 0x040003DB
    DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL;
    // 0x040003DC
    TexturePipelineData data;
    // 0x040003DD
    DigitalOpus.MB.Core.MB3_TextureCombiner combiner;
    // 0x040003DE
    DigitalOpus.MB.Core.ProgressUpdateDelegate progressInfo;
    // 0x040003DF
    UnityEngine.Texture2D[] atlases;
    // 0x040003E0
    DigitalOpus.MB.Core.MB2_EditorMethodsInterface textureEditorMethods;
    // 0x060005A1  slot 65535  RVA 0x04800320
    public void .ctor(int <>1__state);
    // 0x060005A2  slot 5  RVA 0x0480034C
    private virtual sealed void System.IDisposable.Dispose();
    // 0x060005A3  slot 6  RVA 0x04800350
    private virtual sealed bool MoveNext();
    // 0x060005A4  slot 4  RVA 0x04801330
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x060005A5  slot 8  RVA 0x04801338
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060005A6  slot 7  RVA 0x04801378
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x170000C0
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x170000C1
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace DigitalOpus.MB.Core
{
  // token 0x020000C3
  internal class MB3_TextureCombinerPackerMeshBakerFast
  {
    // 0x06000596  slot 4  RVA 0x03CD8D4C
    public virtual sealed bool Validate(TexturePipelineData data);
    // 0x06000597  slot 5  RVA 0x03CD8D54
    public virtual sealed System.Collections.IEnumerator ConvertTexturesToReadableFormats(DigitalOpus.MB.Core.ProgressUpdateDelegate progressInfo, CombineTexturesIntoAtlasesCoroutineResult result, TexturePipelineData data, DigitalOpus.MB.Core.MB3_TextureCombiner combiner, DigitalOpus.MB.Core.MB2_EditorMethodsInterface textureEditorMethods, DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL);
    // 0x06000598  slot 8  RVA 0x03CD8DB0
    public virtual DigitalOpus.MB.Core.AtlasPackingResult[] CalculateAtlasRectangles(TexturePipelineData data, bool doMultiAtlas, DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL);
    // 0x06000599  slot 7  RVA 0x03CD9048
    public virtual sealed System.Collections.IEnumerator CreateAtlases(DigitalOpus.MB.Core.ProgressUpdateDelegate progressInfo, TexturePipelineData data, DigitalOpus.MB.Core.MB3_TextureCombiner combiner, DigitalOpus.MB.Core.AtlasPackingResult packedAtlasRects, UnityEngine.Texture2D[] atlases, DigitalOpus.MB.Core.MB2_EditorMethodsInterface textureEditorMethods, DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL);
    // 0x0600059A  slot 65535  RVA 0x03CD90F4
    public void .ctor();
  }
}

  // token 0x020000C7
  private sealed class <ConvertTexturesToReadableFormats>d__4
  {
    // 0x040003E4
    int <>1__state;
    // 0x040003E5
    object <>2__current;
    // 0x060005AD  slot 65535  RVA 0x04801380
    public void .ctor(int <>1__state);
    // 0x060005AE  slot 5  RVA 0x048013AC
    private virtual sealed void System.IDisposable.Dispose();
    // 0x060005AF  slot 6  RVA 0x048013B0
    private virtual sealed bool MoveNext();
    // 0x060005B0  slot 4  RVA 0x048013C8
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x060005B1  slot 8  RVA 0x048013D0
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060005B2  slot 7  RVA 0x04801410
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x170000C2
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x170000C3
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x020000C8
  private sealed class <CreateAtlases>d__6
  {
    // 0x040003E6
    int <>1__state;
    // 0x040003E7
    object <>2__current;
    // 0x040003E8
    DigitalOpus.MB.Core.AtlasPackingResult packedAtlasRects;
    // 0x040003E9
    DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL;
    // 0x040003EA
    TexturePipelineData data;
    // 0x040003EB
    DigitalOpus.MB.Core.MB3_TextureCombinerPackerMeshBakerFastV2 <>4__this;
    // 0x040003EC
    DigitalOpus.MB.Core.ProgressUpdateDelegate progressInfo;
    // 0x040003ED
    DigitalOpus.MB.Core.MB3_TextureCombiner combiner;
    // 0x040003EE
    DigitalOpus.MB.Core.MB2_EditorMethodsInterface textureEditorMethods;
    // 0x040003EF
    UnityEngine.Texture2D[] atlases;
    // 0x060005B3  slot 65535  RVA 0x04801418
    public void .ctor(int <>1__state);
    // 0x060005B4  slot 5  RVA 0x04801444
    private virtual sealed void System.IDisposable.Dispose();
    // 0x060005B5  slot 6  RVA 0x04801448
    private virtual sealed bool MoveNext();
    // 0x060005B6  slot 4  RVA 0x048028A0
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x060005B7  slot 8  RVA 0x048028A8
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060005B8  slot 7  RVA 0x048028E8
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x170000C4
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x170000C5
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace DigitalOpus.MB.Core
{
  // token 0x020000C6
  internal class MB3_TextureCombinerPackerMeshBakerFastV2
  {
    // 0x040003E1
    UnityEngine.Mesh mesh;
    // 0x040003E2
    UnityEngine.GameObject renderAtlasesGO;
    // 0x040003E3
    UnityEngine.GameObject cameraGameObject;
    // 0x060005A7  slot 4  RVA 0x03CD90FC
    public virtual sealed bool Validate(TexturePipelineData data);
    // 0x060005A8  slot 5  RVA 0x03CD92EC
    public virtual sealed System.Collections.IEnumerator ConvertTexturesToReadableFormats(DigitalOpus.MB.Core.ProgressUpdateDelegate progressInfo, CombineTexturesIntoAtlasesCoroutineResult result, TexturePipelineData data, DigitalOpus.MB.Core.MB3_TextureCombiner combiner, DigitalOpus.MB.Core.MB2_EditorMethodsInterface textureEditorMethods, DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL);
    // 0x060005A9  slot 8  RVA 0x03CD9348
    public virtual DigitalOpus.MB.Core.AtlasPackingResult[] CalculateAtlasRectangles(TexturePipelineData data, bool doMultiAtlas, DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL);
    // 0x060005AA  slot 7  RVA 0x03CD9358
    public virtual sealed System.Collections.IEnumerator CreateAtlases(DigitalOpus.MB.Core.ProgressUpdateDelegate progressInfo, TexturePipelineData data, DigitalOpus.MB.Core.MB3_TextureCombiner combiner, DigitalOpus.MB.Core.AtlasPackingResult packedAtlasRects, UnityEngine.Texture2D[] atlases, DigitalOpus.MB.Core.MB2_EditorMethodsInterface textureEditorMethods, DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL);
    // 0x060005AB  slot 65535  RVA 0x03CD9410
    private void OneTimeSetup(DigitalOpus.MB.Core.MB3_AtlasPackerRenderTextureUsingMesh atlasRenderer, UnityEngine.GameObject atlasMesh, UnityEngine.GameObject cameraGameObject, int atlasWidth, int atlasHeight, int padding, int layer, DigitalOpus.MB.Core.MB2_LogLevel logLevel);
    // 0x060005AC  slot 65535  RVA 0x03CD9568
    public void .ctor();
  }
}

  // token 0x020000CA
  public class MeshRectInfo
  {
    // 0x040003F7
    int vertIdx;
    // 0x040003F8
    int triIdx;
    // 0x040003F9
    int atlasIdx;
    // 0x060005BD  slot 65535  RVA 0x0458F1F8
    public void .ctor();
  }

  // token 0x020000CB
  public class MeshAtlas
  {
    // 0x060005BE  slot 65535  RVA 0x0458DBE0
    internal static void BuildAtlas(DigitalOpus.MB.Core.AtlasPackingResult packedAtlasRects, System.Collections.Generic.List<DigitalOpus.MB.Core.MB_TexSet> distinctMaterialTextures, int propIdx, int atlasSizeX, int atlasSizeY, UnityEngine.Mesh m, System.Collections.Generic.List<UnityEngine.Material> generatedMats, DigitalOpus.MB.Core.ShaderTextureProperty property, TexturePipelineData data, DigitalOpus.MB.Core.MB3_TextureCombiner combiner, DigitalOpus.MB.Core.MB2_EditorMethodsInterface textureEditorMethods, DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL);
    // 0x060005BF  slot 65535  RVA 0x0458ECD4
    private static void ConfigureMaterial_DefaultPipeline(UnityEngine.Material mt, UnityEngine.Texture2D t, bool isSavingAsANormalMapAssetThatWillBeImported, DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL);
    // 0x060005C0  slot 65535  RVA 0x0458EE64
    public static MeshRectInfo AddQuad(UnityEngine.Rect wldRect, UnityEngine.Rect uvRect, System.Collections.Generic.List<UnityEngine.Vector3> verts, System.Collections.Generic.List<UnityEngine.Vector2> uvs, System.Collections.Generic.List<int> tris);
    // 0x060005C1  slot 65535  RVA 0x0458E54C
    public static void AddNineSlicedRect(UnityEngine.Rect atlasRectRaw, float paddingX, float paddingY, UnityEngine.Rect srcUVRectt, System.Collections.Generic.List<UnityEngine.Vector3> verts, System.Collections.Generic.List<UnityEngine.Vector2> uvs, System.Collections.Generic.List<int> tris, float srcTexWidth, float srcTexHeight, string texName);
    // 0x060005C2  slot 65535  RVA 0x0458F200
    public void .ctor();
  }

namespace DigitalOpus.MB.Core
{
  // token 0x020000C9
  public class MB3_AtlasPackerRenderTextureUsingMesh
  {
    // 0x040003F0
    int camMaskLayer;
    // 0x040003F1
    int width;
    // 0x040003F2
    int height;
    // 0x040003F3
    int padding;
    // 0x040003F4
    DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL;
    // 0x040003F5
    bool _initialized;
    // 0x040003F6
    bool _camSetup;
    // 0x060005B9  slot 65535  RVA 0x03F4D5C8
    public void Initialize(int camMaskLayer, int width, int height, int padding, DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL);
    // 0x060005BA  slot 65535  RVA 0x03F4D5E0
    internal void SetupCameraGameObject(UnityEngine.GameObject camGameObject);
    // 0x060005BB  slot 65535  RVA 0x03F4D7A4
    internal UnityEngine.Texture2D DoRenderAtlas(UnityEngine.GameObject go, int width, int height, bool isNormalMap, DigitalOpus.MB.Core.ShaderTextureProperty propertyName);
    // 0x060005BC  slot 65535  RVA 0x03F4DE64
    public void .ctor();
  }
}

  // token 0x020000CD
  private interface IPipeline
  {
    // 0x060005C8  slot 0  no body
    public virtual DigitalOpus.MB.Core.MB2_PackingAlgorithmEnum GetPackingAlg();
    // 0x060005C9  slot 1  no body
    public virtual void SortTexSetIntoBins(DigitalOpus.MB.Core.MB_TexSet texSet, System.Collections.Generic.List<DigitalOpus.MB.Core.MB_TexSet> horizontalVert, System.Collections.Generic.List<DigitalOpus.MB.Core.MB_TexSet> regular, int maxAtlasWidth, int maxAtlasHeight);
    // 0x060005CA  slot 2  no body
    public virtual DigitalOpus.MB.Core.MB_TextureTilingTreatment GetEdge2EdgeTreatment();
    // 0x060005CB  slot 3  no body
    public virtual void InitializeAtlasPadding(DigitalOpus.MB.Core.AtlasPadding padding, int paddingValue);
    // 0x060005CC  slot 4  no body
    public virtual void MergeAtlasPackingResultStackBonAInternal(DigitalOpus.MB.Core.AtlasPackingResult a, DigitalOpus.MB.Core.AtlasPackingResult b, UnityEngine.Rect AatlasToFinal, UnityEngine.Rect BatlasToFinal, bool stretchBToAtlasWidth, int maxWidthDim, int maxHeightDim, int atlasX, int atlasY);
    // 0x060005CD  slot 5  no body
    public virtual void GetExtraRoomForRegularAtlas(int usedHorizontalVertWidth, int usedHorizontalVertHeight, int maxAtlasWidth, int maxAtlasHeight, int atlasRegularMaxWidth, int atlasRegularMaxHeight);
  }

  // token 0x020000CE
  private class VerticalPipeline
  {
    // 0x060005CE  slot 4  RVA 0x04802BAC
    public virtual sealed DigitalOpus.MB.Core.MB2_PackingAlgorithmEnum GetPackingAlg();
    // 0x060005CF  slot 5  RVA 0x04802BB4
    public virtual sealed void SortTexSetIntoBins(DigitalOpus.MB.Core.MB_TexSet texSet, System.Collections.Generic.List<DigitalOpus.MB.Core.MB_TexSet> horizontalVert, System.Collections.Generic.List<DigitalOpus.MB.Core.MB_TexSet> regular, int maxAtlasWidth, int maxAtlasHeight);
    // 0x060005D0  slot 6  RVA 0x04802C80
    public virtual sealed DigitalOpus.MB.Core.MB_TextureTilingTreatment GetEdge2EdgeTreatment();
    // 0x060005D1  slot 7  RVA 0x04802C88
    public virtual sealed void InitializeAtlasPadding(DigitalOpus.MB.Core.AtlasPadding padding, int paddingValue);
    // 0x060005D2  slot 8  RVA 0x04802C90
    public virtual sealed void MergeAtlasPackingResultStackBonAInternal(DigitalOpus.MB.Core.AtlasPackingResult a, DigitalOpus.MB.Core.AtlasPackingResult b, UnityEngine.Rect AatlasToFinal, UnityEngine.Rect BatlasToFinal, bool stretchBToAtlasWidth, int maxWidthDim, int maxHeightDim, int atlasX, int atlasY);
    // 0x060005D3  slot 9  RVA 0x04802E50
    public virtual sealed void GetExtraRoomForRegularAtlas(int usedHorizontalVertWidth, int usedHorizontalVertHeight, int maxAtlasWidth, int maxAtlasHeight, int atlasRegularMaxWidth, int atlasRegularMaxHeight);
    // 0x060005D4  slot 65535  RVA 0x04802E60
    public void .ctor();
  }

  // token 0x020000CF
  private class HorizontalPipeline
  {
    // 0x060005D5  slot 4  RVA 0x048028F0
    public virtual sealed DigitalOpus.MB.Core.MB2_PackingAlgorithmEnum GetPackingAlg();
    // 0x060005D6  slot 5  RVA 0x048028F8
    public virtual sealed void SortTexSetIntoBins(DigitalOpus.MB.Core.MB_TexSet texSet, System.Collections.Generic.List<DigitalOpus.MB.Core.MB_TexSet> horizontalVert, System.Collections.Generic.List<DigitalOpus.MB.Core.MB_TexSet> regular, int maxAtlasWidth, int maxAtlasHeight);
    // 0x060005D7  slot 6  RVA 0x048029C4
    public virtual sealed DigitalOpus.MB.Core.MB_TextureTilingTreatment GetEdge2EdgeTreatment();
    // 0x060005D8  slot 7  RVA 0x048029CC
    public virtual sealed void InitializeAtlasPadding(DigitalOpus.MB.Core.AtlasPadding padding, int paddingValue);
    // 0x060005D9  slot 8  RVA 0x048029D4
    public virtual sealed void MergeAtlasPackingResultStackBonAInternal(DigitalOpus.MB.Core.AtlasPackingResult a, DigitalOpus.MB.Core.AtlasPackingResult b, UnityEngine.Rect AatlasToFinal, UnityEngine.Rect BatlasToFinal, bool stretchBToAtlasWidth, int maxWidthDim, int maxHeightDim, int atlasX, int atlasY);
    // 0x060005DA  slot 9  RVA 0x04802B94
    public virtual sealed void GetExtraRoomForRegularAtlas(int usedHorizontalVertWidth, int usedHorizontalVertHeight, int maxAtlasWidth, int maxAtlasHeight, int atlasRegularMaxWidth, int atlasRegularMaxHeight);
    // 0x060005DB  slot 65535  RVA 0x04802BA4
    public void .ctor();
  }

  // token 0x020000D0
  public sealed enum AtlasDirection
  {
    // 0x040003FB
    int value__;
    // 0x040003FC
    AtlasDirection horizontal;
    // 0x040003FD
    AtlasDirection vertical;
  }

namespace DigitalOpus.MB.Core
{
  // token 0x020000CC
  internal class MB3_TextureCombinerPackerMeshBakerHorizontalVertical : DigitalOpus.MB.Core.MB3_TextureCombinerPackerMeshBaker
  {
    // 0x040003FA
    AtlasDirection _atlasDirection;
    // 0x060005C3  slot 65535  RVA 0x03CD9570
    public void .ctor(AtlasDirection ad);
    // 0x060005C4  slot 10  RVA 0x03CD959C
    public virtual DigitalOpus.MB.Core.AtlasPackingResult[] CalculateAtlasRectangles(TexturePipelineData data, bool doMultiAtlas, DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL);
    // 0x060005C5  slot 65535  RVA 0x03CDAEA8
    public static DigitalOpus.MB.Core.AtlasPackingResult TestStackRectanglesHorizontal(DigitalOpus.MB.Core.AtlasPackingResult a, DigitalOpus.MB.Core.AtlasPackingResult b, int maxHeightDim, int maxWidthDim, bool stretchBToAtlasWidth);
    // 0x060005C6  slot 65535  RVA 0x03CDAF38
    public static DigitalOpus.MB.Core.AtlasPackingResult TestStackRectanglesVertical(DigitalOpus.MB.Core.AtlasPackingResult a, DigitalOpus.MB.Core.AtlasPackingResult b, int maxHeightDim, int maxWidthDim, bool stretchBToAtlasWidth);
    // 0x060005C7  slot 65535  RVA 0x03CDA8D8
    private static DigitalOpus.MB.Core.AtlasPackingResult MergeAtlasPackingResultStackBonA(DigitalOpus.MB.Core.AtlasPackingResult a, DigitalOpus.MB.Core.AtlasPackingResult b, int maxWidthDim, int maxHeightDim, bool stretchBToAtlasWidth, IPipeline pipeline);
  }
}

  // token 0x020000D2
  private sealed class <ConvertTexturesToReadableFormats>d__1
  {
    // 0x040003FE
    int <>1__state;
    // 0x040003FF
    object <>2__current;
    // 0x060005E1  slot 65535  RVA 0x04802E68
    public void .ctor(int <>1__state);
    // 0x060005E2  slot 5  RVA 0x04802E94
    private virtual sealed void System.IDisposable.Dispose();
    // 0x060005E3  slot 6  RVA 0x04802E98
    private virtual sealed bool MoveNext();
    // 0x060005E4  slot 4  RVA 0x04802EB0
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x060005E5  slot 8  RVA 0x04802EB8
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060005E6  slot 7  RVA 0x04802EF8
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x170000C6
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x170000C7
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x020000D3
  private sealed class <CreateAtlases>d__3
  {
    // 0x04000400
    int <>1__state;
    // 0x04000401
    object <>2__current;
    // 0x04000402
    DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL;
    // 0x04000403
    TexturePipelineData data;
    // 0x04000404
    UnityEngine.Texture2D[] atlases;
    // 0x060005E7  slot 65535  RVA 0x04802F00
    public void .ctor(int <>1__state);
    // 0x060005E8  slot 5  RVA 0x04802F2C
    private virtual sealed void System.IDisposable.Dispose();
    // 0x060005E9  slot 6  RVA 0x04802F30
    private virtual sealed bool MoveNext();
    // 0x060005EA  slot 4  RVA 0x04803200
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x060005EB  slot 8  RVA 0x04803208
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060005EC  slot 7  RVA 0x04803248
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x170000C8
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x170000C9
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace DigitalOpus.MB.Core
{
  // token 0x020000D1
  internal class MB3_TextureCombinerPackerOneTextureInAtlas
  {
    // 0x060005DC  slot 8  RVA 0x03CDAFC8
    public virtual bool Validate(TexturePipelineData data);
    // 0x060005DD  slot 5  RVA 0x03CDB068
    public virtual sealed System.Collections.IEnumerator ConvertTexturesToReadableFormats(DigitalOpus.MB.Core.ProgressUpdateDelegate progressInfo, CombineTexturesIntoAtlasesCoroutineResult result, TexturePipelineData data, DigitalOpus.MB.Core.MB3_TextureCombiner combiner, DigitalOpus.MB.Core.MB2_EditorMethodsInterface textureEditorMethods, DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL);
    // 0x060005DE  slot 6  RVA 0x03CDB0C4
    public virtual sealed DigitalOpus.MB.Core.AtlasPackingResult[] CalculateAtlasRectangles(TexturePipelineData data, bool doMultiAtlas, DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL);
    // 0x060005DF  slot 7  RVA 0x03CDB454
    public virtual sealed System.Collections.IEnumerator CreateAtlases(DigitalOpus.MB.Core.ProgressUpdateDelegate progressInfo, TexturePipelineData data, DigitalOpus.MB.Core.MB3_TextureCombiner combiner, DigitalOpus.MB.Core.AtlasPackingResult packedAtlasRects, UnityEngine.Texture2D[] atlases, DigitalOpus.MB.Core.MB2_EditorMethodsInterface textureEditorMethods, DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL);
    // 0x060005E0  slot 65535  RVA 0x03CDB4D4
    public void .ctor();
  }
}

  // token 0x020000D5
  private sealed class <CreateAtlases>d__2
  {
    // 0x04000405
    int <>1__state;
    // 0x04000406
    object <>2__current;
    // 0x04000407
    TexturePipelineData data;
    // 0x04000408
    DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL;
    // 0x04000409
    DigitalOpus.MB.Core.MB3_TextureCombiner combiner;
    // 0x0400040A
    DigitalOpus.MB.Core.ProgressUpdateDelegate progressInfo;
    // 0x0400040B
    DigitalOpus.MB.Core.MB2_EditorMethodsInterface textureEditorMethods;
    // 0x0400040C
    UnityEngine.Texture2D[] atlases;
    // 0x0400040D
    DigitalOpus.MB.Core.AtlasPackingResult packedAtlasRects;
    // 0x060005F3  slot 65535  RVA 0x04803590
    public void .ctor(int <>1__state);
    // 0x060005F4  slot 5  RVA 0x048035BC
    private virtual sealed void System.IDisposable.Dispose();
    // 0x060005F5  slot 6  RVA 0x048035C0
    private virtual sealed bool MoveNext();
    // 0x060005F6  slot 4  RVA 0x048046FC
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x060005F7  slot 8  RVA 0x04804704
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060005F8  slot 7  RVA 0x04804744
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x170000CA
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x170000CB
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace DigitalOpus.MB.Core
{
  // token 0x020000D4
  internal class MB3_TextureCombinerPackerUnity : DigitalOpus.MB.Core.MB3_TextureCombinerPackerRoot
  {
    // 0x060005ED  slot 8  RVA 0x03CDBAF0
    public virtual bool Validate(TexturePipelineData data);
    // 0x060005EE  slot 10  RVA 0x03CDBAF8
    public virtual DigitalOpus.MB.Core.AtlasPackingResult[] CalculateAtlasRectangles(TexturePipelineData data, bool doMultiAtlas, DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL);
    // 0x060005EF  slot 11  RVA 0x03CDBBF0
    public virtual System.Collections.IEnumerator CreateAtlases(DigitalOpus.MB.Core.ProgressUpdateDelegate progressInfo, TexturePipelineData data, DigitalOpus.MB.Core.MB3_TextureCombiner combiner, DigitalOpus.MB.Core.AtlasPackingResult packedAtlasRects, UnityEngine.Texture2D[] atlases, DigitalOpus.MB.Core.MB2_EditorMethodsInterface textureEditorMethods, DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL);
    // 0x060005F0  slot 65535  RVA 0x03CDBC9C
    internal static UnityEngine.Texture2D _copyTexturesIntoAtlas(UnityEngine.Texture2D[] texToPack, int padding, UnityEngine.Rect[] rs, int w, int h, DigitalOpus.MB.Core.MB3_TextureCombiner combiner);
    // 0x060005F1  slot 65535  RVA 0x03CDBFB4
    internal static UnityEngine.Texture2D GetAdjustedForScaleAndOffset2(DigitalOpus.MB.Core.ShaderTextureProperty propertyName, DigitalOpus.MB.Core.MeshBakerMaterialTexture source, UnityEngine.Vector2 obUVoffset, UnityEngine.Vector2 obUVscale, TexturePipelineData data, DigitalOpus.MB.Core.MB3_TextureCombiner combiner, DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL);
    // 0x060005F2  slot 65535  RVA 0x03CDC85C
    public void .ctor();
  }
}

  // token 0x020000D7
  public sealed struct CreateAtlasForProperty
  {
    // 0x04000410
    bool allTexturesAreNull;
    // 0x04000411
    bool allTexturesAreSame;
    // 0x04000412
    bool allNonTexturePropsAreSame;
    // 0x04000413
    bool allSrcMatsOmittedTextureProperty;
    // 0x0600060F  slot 3  RVA 0x04808DF0
    public virtual string ToString();
  }

  // token 0x020000D8
  internal class TexturePipelineData
  {
    // 0x04000414
    MB2_TextureBakeResults _textureBakeResults;
    // 0x04000415
    int _atlasPadding_pix;
    // 0x04000416
    int _maxAtlasWidth;
    // 0x04000417
    int _maxAtlasHeight;
    // 0x04000418
    bool _useMaxAtlasHeightOverride;
    // 0x04000419
    bool _useMaxAtlasWidthOverride;
    // 0x0400041A
    bool _resizePowerOfTwoTextures;
    // 0x0400041B
    bool _fixOutOfBoundsUVs;
    // 0x0400041C
    int _maxTilingBakeSize;
    // 0x0400041D
    bool _saveAtlasesAsAssets;
    // 0x0400041E
    DigitalOpus.MB.Core.MB2_PackingAlgorithmEnum _packingAlgorithm;
    // 0x0400041F
    int _layerTexturePackerFastV2;
    // 0x04000420
    bool _meshBakerTexturePackerForcePowerOfTwo;
    // 0x04000421
    System.Collections.Generic.List<DigitalOpus.MB.Core.ShaderTextureProperty> _customShaderPropNames;
    // 0x04000422
    bool _normalizeTexelDensity;
    // 0x04000423
    bool _considerNonTextureProperties;
    // 0x04000424
    bool doMergeDistinctMaterialTexturesThatWouldExceedAtlasSize;
    // 0x04000425
    UnityEngine.ColorSpace colorSpace;
    // 0x04000426
    DigitalOpus.MB.Core.MB3_TextureCombinerNonTextureProperties nonTexturePropertyBlender;
    // 0x04000427
    System.Collections.Generic.List<DigitalOpus.MB.Core.MB_TexSet> distinctMaterialTextures;
    // 0x04000428
    System.Collections.Generic.List<UnityEngine.GameObject> allObjsToMesh;
    // 0x04000429
    System.Collections.Generic.List<UnityEngine.Material> allowedMaterialsFilter;
    // 0x0400042A
    System.Collections.Generic.List<DigitalOpus.MB.Core.ShaderTextureProperty> texPropertyNames;
    // 0x0400042B
    System.Collections.Generic.List<string> texPropNamesToIgnore;
    // 0x0400042C
    CreateAtlasForProperty[] allTexturesAreNullAndSameColor;
    // 0x0400042D
    ResultType resultType;
    // 0x0400042E
    UnityEngine.Material resultMaterial;
    // 0x06000610  slot 65535  RVA 0x048001E8
    internal int get_numAtlases();
    // 0x06000611  slot 65535  RVA 0x047FC81C
    internal bool OnlyOneTextureInAtlasReuseTextures();
    // 0x06000612  slot 65535  RVA 0x04808FA8
    public void .ctor();
    // 0x170000CC
    public T numAtlases { get; set; }
  }

  // token 0x020000D9
  private sealed class <>c__DisplayClass7_0
  {
    // 0x0400042F
    System.Collections.Generic.List<DigitalOpus.MB.Core.ShaderTextureProperty> texPropertyNames;
    // 0x04000430
    int i;
    // 0x04000431
    System.Predicate<DigitalOpus.MB.Core.ShaderTextureProperty> <>9__0;
    // 0x06000613  slot 65535  RVA 0x0480474C
    public void .ctor();
    // 0x06000614  slot 65535  RVA 0x04804754
    internal bool <_CollectPropertyNames>b__0(DigitalOpus.MB.Core.ShaderTextureProperty x);
  }

  // token 0x020000DA
  private sealed class <>c__DisplayClass9_0
  {
    // 0x04000432
    TexturePipelineData data;
    // 0x06000615  slot 65535  RVA 0x048047E8
    public void .ctor();
  }

  // token 0x020000DB
  private sealed class <>c__DisplayClass9_1
  {
    // 0x04000433
    DigitalOpus.MB.Core.MB_TexSet setOfTexs;
    // 0x04000434
    <>c__DisplayClass9_0 CS$<>8__locals1;
    // 0x06000616  slot 65535  RVA 0x048047F0
    public void .ctor();
    // 0x06000617  slot 65535  RVA 0x048047F8
    internal bool <__Step1_CollectDistinctMatTexturesAndUsedObjects>b__0(DigitalOpus.MB.Core.MB_TexSet x);
  }

  // token 0x020000DC
  private sealed class <__Step1_CollectDistinctMatTexturesAndUsedObjects>d__9
  {
    // 0x04000435
    int <>1__state;
    // 0x04000436
    object <>2__current;
    // 0x04000437
    TexturePipelineData data;
    // 0x04000438
    DigitalOpus.MB.Core.ProgressUpdateDelegate progressInfo;
    // 0x04000439
    DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL;
    // 0x0400043A
    CombineTexturesIntoAtlasesCoroutineResult result;
    // 0x0400043B
    DigitalOpus.MB.Core.MB2_EditorMethodsInterface textureEditorMethods;
    // 0x0400043C
    System.Collections.Generic.List<UnityEngine.GameObject> usedObjsToMesh;
    // 0x06000618  slot 65535  RVA 0x04806374
    public void .ctor(int <>1__state);
    // 0x06000619  slot 5  RVA 0x048063A0
    private virtual sealed void System.IDisposable.Dispose();
    // 0x0600061A  slot 6  RVA 0x048063A4
    private virtual sealed bool MoveNext();
    // 0x0600061B  slot 4  RVA 0x04808304
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x0600061C  slot 8  RVA 0x0480830C
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x0600061D  slot 7  RVA 0x0480834C
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x170000CD
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x170000CE
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x020000DD
  private sealed class <CalculateIdealSizesForTexturesInAtlasAndPadding>d__11
  {
    // 0x0400043D
    int <>1__state;
    // 0x0400043E
    object <>2__current;
    // 0x0400043F
    TexturePipelineData data;
    // 0x04000440
    DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL;
    // 0x0600061E  slot 65535  RVA 0x04804838
    public void .ctor(int <>1__state);
    // 0x0600061F  slot 5  RVA 0x04804864
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000620  slot 6  RVA 0x04804868
    private virtual sealed bool MoveNext();
    // 0x06000621  slot 4  RVA 0x04806324
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x06000622  slot 8  RVA 0x0480632C
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000623  slot 7  RVA 0x0480636C
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x170000CF
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x170000D0
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x020000DE
  private sealed class <__Step3_BuildAndSaveAtlasesAndStoreResults>d__14
  {
    // 0x04000441
    int <>1__state;
    // 0x04000442
    object <>2__current;
    // 0x04000443
    TexturePipelineData data;
    // 0x04000444
    DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL;
    // 0x04000445
    DigitalOpus.MB.Core.MB_ITextureCombinerPacker packer;
    // 0x04000446
    DigitalOpus.MB.Core.ProgressUpdateDelegate progressInfo;
    // 0x04000447
    DigitalOpus.MB.Core.MB3_TextureCombiner combiner;
    // 0x04000448
    DigitalOpus.MB.Core.AtlasPackingResult atlasPackingResult;
    // 0x04000449
    DigitalOpus.MB.Core.MB2_EditorMethodsInterface textureEditorMethods;
    // 0x0400044A
    System.Text.StringBuilder report;
    // 0x0400044B
    DigitalOpus.MB.Core.MB3_TextureCombinerPipeline <>4__this;
    // 0x0400044C
    MB_AtlasesAndRects resultAtlasesAndRects;
    // 0x0400044D
    System.Diagnostics.Stopwatch <sw>5__2;
    // 0x0400044E
    UnityEngine.Texture2D[] <atlases>5__3;
    // 0x06000624  slot 65535  RVA 0x04808354
    public void .ctor(int <>1__state);
    // 0x06000625  slot 5  RVA 0x04808380
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000626  slot 6  RVA 0x04808384
    private virtual sealed bool MoveNext();
    // 0x06000627  slot 4  RVA 0x04808DA0
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x06000628  slot 8  RVA 0x04808DA8
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000629  slot 7  RVA 0x04808DE8
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x170000D1
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x170000D2
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace DigitalOpus.MB.Core
{
  // token 0x020000D6
  public class MB3_TextureCombinerPipeline
  {
    // 0x0400040E
    bool USE_EXPERIMENTAL_HOIZONTALVERTICAL;
    // 0x0400040F
    DigitalOpus.MB.Core.ShaderTextureProperty[] shaderTexPropertyNames;
    // 0x060005F9  slot 65535  RVA 0x03CDC864
    internal static bool _ShouldWeCreateAtlasForThisProperty(int propertyIndex, bool considerNonTextureProperties, CreateAtlasForProperty[] allTexturesAreNullAndSameColor);
    // 0x060005FA  slot 65535  RVA 0x03CDBA1C
    internal static bool _DoAnySrcMatsHaveProperty(int propertyIndex, CreateAtlasForProperty[] allTexturesAreNullAndSameColor);
    // 0x060005FB  slot 65535  RVA 0x03CDC8B8
    internal static bool _CollectPropertyNames(TexturePipelineData data, DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL);
    // 0x060005FC  slot 65535  RVA 0x03CDC950
    internal static bool _CollectPropertyNames(System.Collections.Generic.List<DigitalOpus.MB.Core.ShaderTextureProperty> texPropertyNames, System.Collections.Generic.List<DigitalOpus.MB.Core.ShaderTextureProperty> _customShaderPropNames, System.Collections.Generic.List<string> texPropsToIgnore, UnityEngine.Material resultMaterial, DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL);
    // 0x060005FD  slot 65535  RVA 0x03CDCDDC
    public static UnityEngine.Texture GetTextureConsideringStandardShaderKeywords(string shaderName, UnityEngine.Material mat, string propertyName);
    // 0x060005FE  slot 4  RVA 0x03CDCF18
    internal abstract System.Collections.IEnumerator __Step1_CollectDistinctMatTexturesAndUsedObjects(DigitalOpus.MB.Core.ProgressUpdateDelegate progressInfo, CombineTexturesIntoAtlasesCoroutineResult result, TexturePipelineData data, DigitalOpus.MB.Core.MB3_TextureCombiner combiner, DigitalOpus.MB.Core.MB2_EditorMethodsInterface textureEditorMethods, System.Collections.Generic.List<UnityEngine.GameObject> usedObjsToMesh, DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL);
    // 0x060005FF  slot 65535  RVA 0x03CDCFBC
    private static CreateAtlasForProperty[] CalculateAllTexturesAreNullAndSameColor(TexturePipelineData data, DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL);
    // 0x06000600  slot 5  RVA 0x03CDD5A4
    internal abstract System.Collections.IEnumerator CalculateIdealSizesForTexturesInAtlasAndPadding(DigitalOpus.MB.Core.ProgressUpdateDelegate progressInfo, CombineTexturesIntoAtlasesCoroutineResult result, TexturePipelineData data, DigitalOpus.MB.Core.MB3_TextureCombiner combiner, DigitalOpus.MB.Core.MB2_EditorMethodsInterface textureEditorMethods, DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL);
    // 0x06000601  slot 6  RVA 0x03CDD620
    internal abstract DigitalOpus.MB.Core.AtlasPackingResult[] RunTexturePackerOnly(TexturePipelineData data, bool doSplitIntoMultiAtlasIfTooBig, MB_AtlasesAndRects resultAtlasesAndRects, DigitalOpus.MB.Core.MB_ITextureCombinerPacker texturePacker, DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL);
    // 0x06000602  slot 7  RVA 0x03CDDED4
    internal abstract DigitalOpus.MB.Core.MB_ITextureCombinerPacker CreatePacker(bool onlyOneTextureInAtlasReuseTextures, DigitalOpus.MB.Core.MB2_PackingAlgorithmEnum packingAlgorithm);
    // 0x06000603  slot 8  RVA 0x03CDE158
    internal abstract System.Collections.IEnumerator __Step3_BuildAndSaveAtlasesAndStoreResults(CombineTexturesIntoAtlasesCoroutineResult result, DigitalOpus.MB.Core.ProgressUpdateDelegate progressInfo, TexturePipelineData data, DigitalOpus.MB.Core.MB3_TextureCombiner combiner, DigitalOpus.MB.Core.MB_ITextureCombinerPacker packer, DigitalOpus.MB.Core.AtlasPackingResult atlasPackingResult, DigitalOpus.MB.Core.MB2_EditorMethodsInterface textureEditorMethods, MB_AtlasesAndRects resultAtlasesAndRects, System.Text.StringBuilder report, DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL);
    // 0x06000604  slot 65535  RVA 0x03CDD778
    private void FillAtlasPackingResultAuxillaryData(TexturePipelineData data, DigitalOpus.MB.Core.AtlasPackingResult[] atlasPackingResults);
    // 0x06000605  slot 65535  RVA 0x03CDDB5C
    private void FillResultAtlasesAndRects(TexturePipelineData data, DigitalOpus.MB.Core.AtlasPackingResult atlasPackingResult, MB_AtlasesAndRects resultAtlasesAndRects, UnityEngine.Texture2D[] atlases);
    // 0x06000606  slot 9  RVA 0x03CDE47C
    internal abstract System.Text.StringBuilder GenerateReport(TexturePipelineData data);
    // 0x06000607  slot 65535  RVA 0x03CDA7A4
    internal static DigitalOpus.MB.Core.MB2_TexturePacker CreateTexturePacker(DigitalOpus.MB.Core.MB2_PackingAlgorithmEnum _packingAlgorithm);
    // 0x06000608  slot 65535  RVA 0x03CDC4CC
    internal static UnityEngine.Vector2 GetAdjustedForScaleAndOffset2Dimensions(DigitalOpus.MB.Core.MeshBakerMaterialTexture source, UnityEngine.Vector2 obUVoffset, UnityEngine.Vector2 obUVscale, TexturePipelineData data, DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL);
    // 0x06000609  slot 65535  RVA 0x03CDF074
    internal static UnityEngine.Color32 ConvertNormalFormatFromUnity_ToStandard(UnityEngine.Color32 c);
    // 0x0600060A  slot 65535  RVA 0x03CDF14C
    internal static void GetMaterialScaleAndOffset(UnityEngine.Material mat, string propertyName, UnityEngine.Vector2 offset, UnityEngine.Vector2 scale);
    // 0x0600060B  slot 65535  RVA 0x03CDF264
    internal static float GetSubmeshArea(UnityEngine.Mesh m, int submeshIdx);
    // 0x0600060C  slot 65535  RVA 0x03CDF3F4
    internal static bool IsPowerOfTwo(int x);
    // 0x0600060D  slot 65535  RVA 0x03CDF404
    public void .ctor();
    // 0x0600060E  slot 65535  RVA 0x03CDF40C
    private static void .cctor();
  }
}

  // token 0x020000E0
  internal class TexturePropertyData
  {
    // 0x0400044F
    bool[] doMips;
    // 0x04000450
    int[] numMipMaps;
    // 0x04000451
    UnityEngine.TextureFormat[] formats;
    // 0x04000452
    DigitalOpus.MB.Core.MB_TextureCompressionQuality[] compressionQualities;
    // 0x04000453
    UnityEngine.Vector2[] sizes;
    // 0x06000631  slot 65535  RVA 0x0480B978
    public void .ctor();
  }

  // token 0x020000E1
  private sealed class <_CreateAtlasesCoroutineSingleResultMaterial>d__6
  {
    // 0x04000454
    int <>1__state;
    // 0x04000455
    object <>2__current;
    // 0x04000456
    DigitalOpus.MB.Core.MB3_TextureCombiner combiner;
    // 0x04000457
    int resMatIdx;
    // 0x04000458
    MB_MultiMaterialTexArray resMatConfig;
    // 0x04000459
    MB_TextureArrayResultMaterial bakedMatsAndSlicesResMat;
    // 0x0400045A
    DigitalOpus.MB.Core.ProgressUpdateDelegate progressInfo;
    // 0x0400045B
    System.Collections.Generic.List<UnityEngine.GameObject> objsToMesh;
    // 0x0400045C
    System.Collections.Generic.List<string> texPropNamesToIgnore;
    // 0x0400045D
    DigitalOpus.MB.Core.MB2_EditorMethodsInterface editorMethods;
    // 0x0400045E
    float maxTimePerFrame;
    // 0x0400045F
    CreateAtlasesCoroutineResult coroutineResult;
    // 0x04000460
    bool saveAtlasesAsAssets;
    // 0x04000461
    System.Collections.Generic.List<DigitalOpus.MB.Core.ShaderTextureProperty> customShaderProperties;
    // 0x04000462
    MB_TextureArrayFormatSet[] textureArrayOutputFormats;
    // 0x04000463
    DigitalOpus.MB.Core.MB2_LogLevel <LOG_LEVEL>5__2;
    // 0x04000464
    System.Collections.Generic.List<TemporaryTexture> <generatedTemporaryAtlases>5__3;
    // 0x04000465
    System.Collections.Generic.List<MB_TexArraySlice> <slicesConfig>5__4;
    // 0x04000466
    int <sliceIdx>5__5;
    // 0x04000467
    System.Collections.Generic.List<MB_TexArraySliceRendererMatPair> <srcMatAndObjPairs>5__6;
    // 0x04000468
    CombineTexturesIntoAtlasesCoroutineResult <coroutineResult2>5__7;
    // 0x04000469
    MB_AtlasesAndRects <sliceAtlasesAndRectOutput>5__8;
    // 0x06000632  slot 65535  RVA 0x04809D24
    public void .ctor(int <>1__state);
    // 0x06000633  slot 5  RVA 0x04809D50
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000634  slot 6  RVA 0x04809D54
    private virtual sealed bool MoveNext();
    // 0x06000635  slot 4  RVA 0x0480B980
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x06000636  slot 8  RVA 0x0480B988
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000637  slot 7  RVA 0x0480B9C8
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x170000D3
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x170000D4
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace DigitalOpus.MB.Core
{
  // token 0x020000DF
  public class MB_TextureArrays
  {
    // 0x0600062A  slot 65535  RVA 0x03CE66F4
    internal static bool[] DetermineWhichPropertiesHaveTextures(MB_AtlasesAndRects[] resultAtlasesAndRectSlices);
    // 0x0600062B  slot 65535  RVA 0x03CE689C
    private static bool IsLinearProperty(System.Collections.Generic.List<DigitalOpus.MB.Core.ShaderTextureProperty> shaderPropertyNames, string shaderProperty);
    // 0x0600062C  slot 65535  RVA 0x03CE6988
    internal static UnityEngine.Texture2DArray[] CreateTextureArraysForResultMaterial(TexturePropertyData texPropertyData, System.Collections.Generic.List<DigitalOpus.MB.Core.ShaderTextureProperty> masterListOfTexProperties, MB_AtlasesAndRects[] resultAtlasesAndRectSlices, bool[] hasTexForProperty, DigitalOpus.MB.Core.MB3_TextureCombiner combiner, DigitalOpus.MB.Core.MB2_LogLevel LOG_LEVEL);
    // 0x0600062D  slot 65535  RVA 0x03CE70FC
    internal static bool ConvertTexturesToReadableFormat(TexturePropertyData texturePropertyData, MB_AtlasesAndRects[] resultAtlasesAndRectSlices, bool[] hasTexForProperty, System.Collections.Generic.List<DigitalOpus.MB.Core.ShaderTextureProperty> textureShaderProperties, DigitalOpus.MB.Core.MB3_TextureCombiner combiner, DigitalOpus.MB.Core.MB2_LogLevel logLevel, System.Collections.Generic.List<UnityEngine.Texture2D> createdTemporaryTextureAssets, DigitalOpus.MB.Core.MB2_EditorMethodsInterface textureEditorMethods);
    // 0x0600062E  slot 65535  RVA 0x03CE7CC4
    internal static void FindBestSizeAndMipCountAndFormatForTextureArrays(System.Collections.Generic.List<DigitalOpus.MB.Core.ShaderTextureProperty> texPropertyNames, int maxAtlasSize, MB_TextureArrayFormatSet targetFormatSet, MB_AtlasesAndRects[] resultAtlasesAndRectSlices, TexturePropertyData texturePropertyData);
    // 0x0600062F  slot 65535  RVA 0x03CE811C
    public static System.Collections.IEnumerator _CreateAtlasesCoroutineSingleResultMaterial(int resMatIdx, MB_TextureArrayResultMaterial bakedMatsAndSlicesResMat, MB_MultiMaterialTexArray resMatConfig, System.Collections.Generic.List<UnityEngine.GameObject> objsToMesh, DigitalOpus.MB.Core.MB3_TextureCombiner combiner, MB_TextureArrayFormatSet[] textureArrayOutputFormats, MB_MultiMaterialTexArray[] resultMaterialsTexArray, System.Collections.Generic.List<DigitalOpus.MB.Core.ShaderTextureProperty> customShaderProperties, System.Collections.Generic.List<string> texPropNamesToIgnore, DigitalOpus.MB.Core.ProgressUpdateDelegate progressInfo, CreateAtlasesCoroutineResult coroutineResult, bool saveAtlasesAsAssets, DigitalOpus.MB.Core.MB2_EditorMethodsInterface editorMethods, float maxTimePerFrame);
    // 0x06000630  slot 65535  RVA 0x03CE81F8
    public void .ctor();
  }
}

  // token 0x020000E3
  private sealed struct __StaticArrayInitTypeSize=40
  {
  }

  // token 0x020000E2
  internal sealed class <PrivateImplementationDetails>
  {
    // 0x0400046A
    __StaticArrayInitTypeSize=40 68C62C206E59AE7FE850FC50881958F8A65C1EAE004DD66B65F16AB183AF3D64;
  }