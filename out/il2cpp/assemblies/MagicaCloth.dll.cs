// MagicaCloth.dll (306 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace Microsoft.CodeAnalysis
{
  // token 0x02000002
  internal sealed class EmbeddedAttribute : System.Attribute
  {
    // 0x06000001  slot 65535  RVA 0x0295D5CC
    public void .ctor();
  }
}

namespace System.Runtime.CompilerServices
{
  // token 0x02000003
  internal sealed class IsReadOnlyAttribute : System.Attribute
  {
    // 0x06000002  slot 65535  RVA 0x0295FF68
    public void .ctor();
  }
}

namespace System.Runtime.CompilerServices
{
  // token 0x02000004
  internal sealed class IsUnmanagedAttribute : System.Attribute
  {
    // 0x06000003  slot 65535  RVA 0x0295FF70
    public void .ctor();
  }
}

  // token 0x02000006
  public sealed enum ReductionWeightMode
  {
    // 0x04000005
    int value__;
    // 0x04000006
    ReductionWeightMode Distance;
    // 0x04000007
    ReductionWeightMode Average;
    // 0x04000008
    ReductionWeightMode DistanceAverage;
  }

namespace MagicaReductionMesh
{
  // token 0x02000005
  public class ReductionMesh
  {
    // 0x04000001
    ReductionWeightMode <WeightMode>k__BackingField;
    // 0x04000002
    MagicaReductionMesh.MeshData meshData;
    // 0x04000003
    MagicaReductionMesh.ReductionData reductionData;
    // 0x04000004
    MagicaReductionMesh.DebugData debugData;
    // 0x06000004  slot 65535  RVA 0x0279A508
    public ReductionWeightMode get_WeightMode();
    // 0x06000005  slot 65535  RVA 0x0279A510
    public void set_WeightMode(ReductionWeightMode value);
    // 0x06000006  slot 65535  RVA 0x0279A518
    public MagicaReductionMesh.MeshData get_MeshData();
    // 0x06000007  slot 65535  RVA 0x0279A554
    public MagicaReductionMesh.ReductionData get_ReductionData();
    // 0x06000008  slot 65535  RVA 0x0279A590
    public MagicaReductionMesh.DebugData get_DebugData();
    // 0x06000009  slot 65535  RVA 0x0279A5CC
    public int AddMesh(bool isSkinning, UnityEngine.Mesh mesh, System.Collections.Generic.List<UnityEngine.Transform> bones, UnityEngine.Matrix4x4[] bindPoseList, UnityEngine.BoneWeight[] boneWeightList);
    // 0x0600000A  slot 65535  RVA 0x0279A648
    public int AddMesh(UnityEngine.Renderer ren);
    // 0x0600000B  slot 65535  RVA 0x0279A924
    public int AddMesh(UnityEngine.Transform root, System.Collections.Generic.List<UnityEngine.Vector3> posList, System.Collections.Generic.List<UnityEngine.Vector3> norList, System.Collections.Generic.List<UnityEngine.Vector4> tanList, System.Collections.Generic.List<UnityEngine.Vector2> uvList, System.Collections.Generic.List<int> triangleList);
    // 0x0600000C  slot 65535  RVA 0x0279A9B0
    public void Reduction(float zeroRadius, float radius, float polygonLength, bool createTetra);
    // 0x0600000D  slot 65535  RVA 0x0279AACC
    public MagicaReductionMesh.FinalData GetFinalData(UnityEngine.Transform root);
    // 0x0600000E  slot 65535  RVA 0x0279AB18
    public void .ctor();
    // 0x17000001
    public T WeightMode { get; set; }
    // 0x17000002
    public T MeshData { get; set; }
    // 0x17000003
    public T ReductionData { get; set; }
    // 0x17000004
    public T DebugData { get; set; }
  }
}

namespace MagicaReductionMesh
{
  // token 0x02000007
  public interface ReductionMeshAccess
  {
    // 0x04000009
    MagicaReductionMesh.ReductionMesh parent;
    // 0x0600000F  slot 65535  RVA 0x02799EFC
    protected MagicaReductionMesh.MeshData get_MeshData();
    // 0x06000010  slot 65535  RVA 0x0279ABD4
    protected MagicaReductionMesh.ReductionData get_ReductionData();
    // 0x06000011  slot 65535  RVA 0x0279AC14
    protected MagicaReductionMesh.DebugData get_DebugData();
    // 0x06000012  slot 4  RVA 0x0279AC54
    public virtual void SetParent(MagicaReductionMesh.ReductionMesh parent);
    // 0x06000013  slot 65535  RVA 0x0279A500
    protected void .ctor();
    // 0x17000005
    public T MeshData { get; set; }
    // 0x17000006
    public T ReductionData { get; set; }
    // 0x17000007
    public T DebugData { get; set; }
  }
}

namespace MagicaReductionMesh
{
  // token 0x02000008
  public class DebugData : MagicaReductionMesh.ReductionMeshAccess
  {
    // 0x06000014  slot 65535  RVA 0x0295A470
    public void DispMeshInfo(string header);
    // 0x06000015  slot 65535  RVA 0x0295A8B0
    public static void DebugDrawShared(MagicaReductionMesh.FinalData final, bool drawTriangle, bool drawLine, bool drawTetra, bool drawVertexNormal, bool drawVertexTangent, bool drawNumber, int maxPolygonCount, int layer, int tetraIndex, float tetraSize, System.Collections.Generic.List<int> drawNumberList, float axisSize);
    // 0x06000016  slot 65535  RVA 0x0295B3F4
    private static void DrawTetra(MagicaReductionMesh.FinalData final, int tetraIndex, System.Collections.Generic.List<UnityEngine.Vector3> wposList, float tetraSize);
    // 0x06000017  slot 65535  RVA 0x0295B7B8
    public static void DebugDrawChild(MagicaReductionMesh.FinalData final, bool drawPosition, bool drawNormal, bool drawTriangle, bool drawNumber, int maxVertexCount, float positionSize, float axisSize);
    // 0x06000018  slot 65535  RVA 0x0295BC5C
    public void .ctor();
  }
}

  // token 0x0200000A
  public class MeshIndexData
  {
    // 0x0400001B
    System.Collections.Generic.List<uint> meshIndexPackList;
    // 0x06000022  slot 65535  RVA 0x020B684C
    public void .ctor();
  }

  // token 0x0200000B
  public class MeshInfo
  {
    // 0x0400001C
    int meshIndex;
    // 0x0400001D
    UnityEngine.Mesh mesh;
    // 0x0400001E
    System.Collections.Generic.List<UnityEngine.Vector3> vertices;
    // 0x0400001F
    System.Collections.Generic.List<UnityEngine.Vector3> normals;
    // 0x04000020
    System.Collections.Generic.List<UnityEngine.Vector4> tangents;
    // 0x04000021
    System.Collections.Generic.List<UnityEngine.BoneWeight> boneWeights;
    // 0x04000022
    System.Collections.Generic.List<int> parents;
    // 0x06000023  slot 65535  RVA 0x020A9F78
    public int get_VertexCount();
    // 0x06000024  slot 65535  RVA 0x020B68C4
    public void .ctor();
    // 0x17000010
    public T VertexCount { get; set; }
  }

namespace MagicaReductionMesh
{
  // token 0x02000009
  public class FinalData
  {
    // 0x0400000A
    System.Collections.Generic.List<UnityEngine.Vector3> vertices;
    // 0x0400000B
    System.Collections.Generic.List<UnityEngine.Vector3> normals;
    // 0x0400000C
    System.Collections.Generic.List<UnityEngine.Vector4> tangents;
    // 0x0400000D
    System.Collections.Generic.List<UnityEngine.Vector2> uvs;
    // 0x0400000E
    System.Collections.Generic.List<UnityEngine.BoneWeight> boneWeights;
    // 0x0400000F
    System.Collections.Generic.List<UnityEngine.Matrix4x4> bindPoses;
    // 0x04000010
    System.Collections.Generic.List<UnityEngine.Transform> bones;
    // 0x04000011
    System.Collections.Generic.List<int> lines;
    // 0x04000012
    System.Collections.Generic.List<int> triangles;
    // 0x04000013
    System.Collections.Generic.List<int> tetras;
    // 0x04000014
    System.Collections.Generic.List<float> tetraSizes;
    // 0x04000015
    System.Collections.Generic.List<UnityEngine.Matrix4x4> vertexBindPoses;
    // 0x04000016
    System.Collections.Generic.List<MeshIndexData> vertexToMeshIndexList;
    // 0x04000017
    System.Collections.Generic.List<int> vertexToTriangleCountList;
    // 0x04000018
    System.Collections.Generic.List<int> vertexToTriangleStartList;
    // 0x04000019
    System.Collections.Generic.List<int> vertexToTriangleIndexList;
    // 0x0400001A
    System.Collections.Generic.List<MeshInfo> meshList;
    // 0x06000019  slot 65535  RVA 0x0295D5D4
    public bool get_IsValid();
    // 0x0600001A  slot 65535  RVA 0x0295B76C
    public int get_VertexCount();
    // 0x0600001B  slot 65535  RVA 0x0295B340
    public int get_LineCount();
    // 0x0600001C  slot 65535  RVA 0x0295B2DC
    public int get_TriangleCount();
    // 0x0600001D  slot 65535  RVA 0x0295B398
    public int get_TetraCount();
    // 0x0600001E  slot 65535  RVA 0x0295D628
    public int get_BoneCount();
    // 0x0600001F  slot 65535  RVA 0x0295D674
    public bool get_IsSkinning();
    // 0x06000020  slot 65535  RVA 0x0295BC10
    public int get_MeshCount();
    // 0x06000021  slot 65535  RVA 0x0295D67C
    public void .ctor();
    // 0x17000008
    public T IsValid { get; set; }
    // 0x17000009
    public T VertexCount { get; set; }
    // 0x1700000A
    public T LineCount { get; set; }
    // 0x1700000B
    public T TriangleCount { get; set; }
    // 0x1700000C
    public T TetraCount { get; set; }
    // 0x1700000D
    public T BoneCount { get; set; }
    // 0x1700000E
    public T IsSkinning { get; set; }
    // 0x1700000F
    public T MeshCount { get; set; }
  }
}

  // token 0x0200000D
  public class WeightData
  {
    // 0x0400002F
    int boneIndex;
    // 0x04000030
    float boneWeight;
    // 0x0600004C  slot 65535  RVA 0x03932D64
    public void .ctor();
  }

  // token 0x0200000E
  public class Vertex
  {
    // 0x04000031
    int meshIndex;
    // 0x04000032
    int vertexIndex;
    // 0x04000033
    UnityEngine.Vector3 wpos;
    // 0x04000034
    UnityEngine.Vector3 wnor;
    // 0x04000035
    UnityEngine.Vector3 wtan;
    // 0x04000036
    float tanw;
    // 0x04000037
    UnityEngine.Vector2 uv;
    // 0x04000038
    int parentIndex;
    // 0x04000039
    System.Collections.Generic.List<WeightData> boneWeightList;
    // 0x0600004D  slot 65535  RVA 0x03932CE4
    public void .ctor();
  }

  // token 0x0200000F
  public class MeshInfo
  {
    // 0x0400003A
    int index;
    // 0x0400003B
    UnityEngine.Mesh mesh;
    // 0x0400003C
    int vertexCount;
    // 0x0400003D
    System.Collections.Generic.List<Vertex> vertexList;
    // 0x0600004E  slot 65535  RVA 0x020B7FA0
    public void .ctor();
  }

  // token 0x02000011
  private sealed class <>c__DisplayClass20_0
  {
    // 0x0400004A
    WeightData w;
    // 0x0600005D  slot 65535  RVA 0x04F4A4F8
    public void .ctor();
    // 0x0600005E  slot 65535  RVA 0x04F4A500
    internal bool <CalcBoneWeight_DistanceAverage>b__1(WeightData wdata);
  }

  // token 0x02000012
  private sealed class <>c
  {
    // 0x0400004B
    <>c <>9;
    // 0x0400004C
    System.Comparison<WeightData> <>9__20_0;
    // 0x0400004D
    System.Comparison<WeightData> <>9__21_0;
    // 0x0400004E
    System.Comparison<WeightData> <>9__23_0;
    // 0x0600005F  slot 65535  RVA 0x04F4A3F4
    private static void .cctor();
    // 0x06000060  slot 65535  RVA 0x04F4A454
    public void .ctor();
    // 0x06000061  slot 65535  RVA 0x04F4A45C
    internal int <CalcBoneWeight_DistanceAverage>b__20_0(WeightData a, WeightData b);
    // 0x06000062  slot 65535  RVA 0x04F4A490
    internal int <CalcBoneWeight_Average>b__21_0(WeightData a, WeightData b);
    // 0x06000063  slot 65535  RVA 0x04F4A4C4
    internal int <CalcBoneWeight_Distance>b__23_0(WeightData a, WeightData b);
  }

  // token 0x02000013
  private sealed class <>c__DisplayClass21_0
  {
    // 0x0400004F
    WeightData w;
    // 0x06000064  slot 65535  RVA 0x04F4A530
    public void .ctor();
    // 0x06000065  slot 65535  RVA 0x04F4A538
    internal bool <CalcBoneWeight_Average>b__1(WeightData wdata);
  }

  // token 0x02000014
  private sealed class <>c__DisplayClass23_0
  {
    // 0x04000050
    WeightData w;
    // 0x06000066  slot 65535  RVA 0x04F4A568
    public void .ctor();
    // 0x06000067  slot 65535  RVA 0x04F4A570
    internal bool <CalcBoneWeight_Distance>b__1(WeightData wdata);
  }

  // token 0x02000010
  public class ShareVertex
  {
    // 0x0400003E
    int sindex;
    // 0x0400003F
    UnityEngine.Vector3 wpos;
    // 0x04000040
    UnityEngine.Vector3 wnor;
    // 0x04000041
    UnityEngine.Vector3 wtan;
    // 0x04000042
    float tanw;
    // 0x04000043
    UnityEngine.Vector2 uv;
    // 0x04000044
    UnityEngine.Matrix4x4 worldToLocalMatrix;
    // 0x04000045
    UnityEngine.Matrix4x4 bindpose;
    // 0x04000046
    System.Collections.Generic.List<WeightData> boneWeightList;
    // 0x04000047
    System.Collections.Generic.List<Vertex> vertexList;
    // 0x04000048
    System.Collections.Generic.HashSet<ShareVertex> linkShareVertexSet;
    // 0x04000049
    System.Collections.Generic.HashSet<Triangle> linkTriangleSet;
    // 0x0600004F  slot 65535  RVA 0x020B8018
    public void AddLink(ShareVertex mv);
    // 0x06000050  slot 65535  RVA 0x020B807C
    public void ReplaseLink(ShareVertex old, ShareVertex mv);
    // 0x06000051  slot 65535  RVA 0x020B8148
    public void RecalcCoordinate();
    // 0x06000052  slot 65535  RVA 0x020B839C
    public void CalcNormalTangentFromTriangle();
    // 0x06000053  slot 65535  RVA 0x020B8550
    public UnityEngine.Vector3 CalcLocalPos(UnityEngine.Vector3 pos);
    // 0x06000054  slot 65535  RVA 0x020B85C0
    public UnityEngine.Vector3 CalcLocalDir(UnityEngine.Vector3 dir);
    // 0x06000055  slot 65535  RVA 0x020B861C
    public UnityEngine.Matrix4x4 CalcWorldToLocalMatrix();
    // 0x06000056  slot 65535  RVA 0x020B8734
    public void CalcBoneWeight(ReductionWeightMode weightMode, float weightPow);
    // 0x06000057  slot 65535  RVA 0x020B94E0
    private void CalcBoneWeight_DistanceAverage(float weightPow);
    // 0x06000058  slot 65535  RVA 0x020B8E84
    private void CalcBoneWeight_Average();
    // 0x06000059  slot 65535  RVA 0x020B9E14
    private void AdjustWeight(System.Collections.Generic.List<WeightData> sumlist);
    // 0x0600005A  slot 65535  RVA 0x020B8758
    private void CalcBoneWeight_Distance(float weightPow);
    // 0x0600005B  slot 65535  RVA 0x020BA038
    public UnityEngine.BoneWeight GetBoneWeight();
    // 0x0600005C  slot 65535  RVA 0x020BA1B0
    public void .ctor();
  }

  // token 0x02000016
  private sealed class <>c__DisplayClass9_0
  {
    // 0x04000056
    int edgev0;
    // 0x04000057
    int edgev1;
    // 0x06000071  slot 65535  RVA 0x04F4A5A0
    public void .ctor();
    // 0x06000072  slot 65535  RVA 0x04F4A5A8
    internal bool <GetNonEdgeVertex>b__0(ShareVertex sv);
  }

  // token 0x02000015
  public class Triangle
  {
    // 0x04000051
    int tindex;
    // 0x04000052
    System.Collections.Generic.List<ShareVertex> shareVertexList;
    // 0x04000053
    UnityEngine.Vector3 wnor;
    // 0x04000054
    UnityEngine.Vector3 wtan;
    // 0x04000055
    bool flipLock;
    // 0x06000068  slot 65535  RVA 0x03932020
    public void GetEdge(uint edge0, uint edge1, uint edge2);
    // 0x06000069  slot 65535  RVA 0x039321AC
    public UnityEngine.Vector3 CalcTriangleNormal();
    // 0x0600006A  slot 65535  RVA 0x03932498
    public void Flip();
    // 0x0600006B  slot 65535  RVA 0x03932580
    public UnityEngine.Vector3 CalcTriangleTangent();
    // 0x0600006C  slot 65535  RVA 0x039327F0
    public ShareVertex GetNonEdgeVertex(int edgev0, int edgev1);
    // 0x0600006D  slot 65535  RVA 0x039328E4
    public ulong GetTriangleHash();
    // 0x0600006E  slot 65535  RVA 0x039329B8
    public static float GetTriangleArea(ShareVertex sv0, ShareVertex sv1, ShareVertex sv2);
    // 0x0600006F  slot 3  RVA 0x03932A34
    public virtual string ToString();
    // 0x06000070  slot 65535  RVA 0x03932C6C
    public void .ctor();
  }

  // token 0x02000017
  private class Line
  {
    // 0x04000058
    System.Collections.Generic.List<ShareVertex> shareVertexList;
    // 0x06000073  slot 65535  RVA 0x020B7F20
    public void .ctor();
  }

  // token 0x02000018
  public sealed enum UvWrapMode
  {
    // 0x04000059
    int value__;
    // 0x0400005A
    UvWrapMode None;
    // 0x0400005B
    UvWrapMode Sphere;
  }

  // token 0x02000019
  public class Square
  {
    // 0x0400005C
    ulong shash;
    // 0x0400005D
    System.Collections.Generic.List<Triangle> triangleList;
    // 0x0400005E
    float angle;
    // 0x06000074  slot 3  RVA 0x039311B0
    public virtual string ToString();
    // 0x06000075  slot 65535  RVA 0x0393139C
    public void .ctor();
  }

  // token 0x0200001A
  public class Tetra
  {
    // 0x0400005F
    System.Collections.Generic.List<ShareVertex> shareVertexList;
    // 0x04000060
    UnityEngine.Vector3 circumCenter;
    // 0x04000061
    float circumRadius;
    // 0x04000062
    UnityEngine.Vector3 tetraCenter;
    // 0x04000063
    float tetraSize;
    // 0x06000076  slot 65535  RVA 0x03931414
    public void .ctor();
    // 0x06000077  slot 65535  RVA 0x0393148C
    public void .ctor(ShareVertex a, ShareVertex b, ShareVertex c, ShareVertex d);
    // 0x06000078  slot 65535  RVA 0x039317B0
    public ulong GetTetraHash();
    // 0x06000079  slot 65535  RVA 0x039318B4
    public void CalcCircumcircle();
    // 0x0600007A  slot 65535  RVA 0x03931C8C
    public bool IntersectCircumcircle(UnityEngine.Vector3 pos);
    // 0x0600007B  slot 65535  RVA 0x03931CC4
    public bool CheckSame(Tetra tri);
    // 0x0600007C  slot 65535  RVA 0x03931D20
    public bool ContainsPoint(ShareVertex p1);
    // 0x0600007D  slot 65535  RVA 0x03931D84
    public bool ContainsPoint(ShareVertex p1, ShareVertex p2, ShareVertex p3, ShareVertex p4);
    // 0x0600007E  slot 65535  RVA 0x03931594
    public void CalcSize();
    // 0x0600007F  slot 65535  RVA 0x03931E5C
    public bool Verification();
  }

  // token 0x0200001B
  private class LinkInfo
  {
    // 0x04000064
    ShareVertex sv;
    // 0x04000065
    float length;
    // 0x04000066
    int count;
    // 0x06000080  slot 65535  RVA 0x020B7F98
    public void .ctor();
  }

  // token 0x0200001C
  private class VertexLengthInfo
  {
    // 0x04000067
    ShareVertex sv;
    // 0x04000068
    float length;
    // 0x06000081  slot 65535  RVA 0x03932D5C
    public void .ctor();
  }

  // token 0x0200001D
  private sealed class <>c__DisplayClass65_0
  {
    // 0x04000069
    float weightLength;
    // 0x06000082  slot 65535  RVA 0x020B7EB8
    public void .ctor();
  }

  // token 0x0200001E
  private sealed class <>c__DisplayClass65_1
  {
    // 0x0400006A
    Vertex vt;
    // 0x0400006B
    <>c__DisplayClass65_0 CS$<>8__locals1;
    // 0x06000083  slot 65535  RVA 0x020B7EC0
    public void .ctor();
    // 0x06000084  slot 65535  RVA 0x020B7EC8
    internal bool <CreateOriginalMeshInfo>b__0(ShareVertex sv);
  }

  // token 0x0200001F
  private sealed class <>c
  {
    // 0x0400006C
    <>c <>9;
    // 0x0400006D
    System.Comparison<VertexLengthInfo> <>9__69_0;
    // 0x06000085  slot 65535  RVA 0x020B7E20
    private static void .cctor();
    // 0x06000086  slot 65535  RVA 0x020B7E80
    public void .ctor();
    // 0x06000087  slot 65535  RVA 0x020B7E88
    internal int <SearchNearPointList>b__69_0(VertexLengthInfo a, VertexLengthInfo b);
  }

namespace MagicaReductionMesh
{
  // token 0x0200000C
  public class MeshData : MagicaReductionMesh.ReductionMeshAccess
  {
    // 0x04000023
    System.Collections.Generic.List<Vertex> originalVertexList;
    // 0x04000024
    System.Collections.Generic.List<MeshInfo> meshInfoList;
    // 0x04000025
    System.Collections.Generic.List<ShareVertex> shareVertexList;
    // 0x04000026
    System.Collections.Generic.Dictionary<ulong, Triangle> triangleDict;
    // 0x04000027
    System.Collections.Generic.Dictionary<uint, Line> lineDict;
    // 0x04000028
    System.Collections.Generic.List<UnityEngine.Transform> boneList;
    // 0x04000029
    System.Collections.Generic.List<Tetra> tetraList;
    // 0x0400002A
    float weightPow;
    // 0x0400002B
    int maxWeightCount;
    // 0x0400002C
    float sameSurfaceAngle;
    // 0x0400002D
    bool removeSameTrianglePair;
    // 0x0400002E
    float removeSameTrianglePairAngle;
    // 0x06000025  slot 65535  RVA 0x02734D98
    public int get_VertexCount();
    // 0x06000026  slot 65535  RVA 0x02734DE4
    public int get_LineCount();
    // 0x06000027  slot 65535  RVA 0x02734E38
    public int get_TriangleCount();
    // 0x06000028  slot 65535  RVA 0x02734E8C
    public int get_TetraCount();
    // 0x06000029  slot 65535  RVA 0x02734ED8
    public int get_MeshCount();
    // 0x0600002A  slot 65535  RVA 0x02734F24
    public float get_WeightPow();
    // 0x0600002B  slot 65535  RVA 0x02734F2C
    public void set_WeightPow(float value);
    // 0x0600002C  slot 65535  RVA 0x02734F34
    public int get_MaxWeightCount();
    // 0x0600002D  slot 65535  RVA 0x02734F3C
    public void set_MaxWeightCount(int value);
    // 0x0600002E  slot 65535  RVA 0x02734F44
    public float get_SameSurfaceAngle();
    // 0x0600002F  slot 65535  RVA 0x02734F4C
    public void set_SameSurfaceAngle(float value);
    // 0x06000030  slot 65535  RVA 0x02734F54
    public bool get_RemoveSameTrianglePair();
    // 0x06000031  slot 65535  RVA 0x02734F5C
    public void set_RemoveSameTrianglePair(bool value);
    // 0x06000032  slot 65535  RVA 0x02734F68
    public float get_RemoveSameTrianglePairAngle();
    // 0x06000033  slot 65535  RVA 0x02734F70
    public void set_RemoveSameTrianglePairAngle(float value);
    // 0x06000034  slot 65535  RVA 0x02734F78
    public int AddMesh(bool isSkinning, UnityEngine.Mesh mesh, System.Collections.Generic.List<UnityEngine.Transform> bones, UnityEngine.Matrix4x4[] bindPoseList, UnityEngine.BoneWeight[] boneWeightList);
    // 0x06000035  slot 65535  RVA 0x02736538
    public int AddMesh(UnityEngine.Transform root, System.Collections.Generic.List<UnityEngine.Vector3> posList, System.Collections.Generic.List<UnityEngine.Vector3> norList, System.Collections.Generic.List<UnityEngine.Vector4> tanList, System.Collections.Generic.List<UnityEngine.Vector2> uvList, System.Collections.Generic.List<int> triangleList);
    // 0x06000036  slot 65535  RVA 0x02736D38
    public void CombineVertex(ShareVertex sv0, ShareVertex sv1);
    // 0x06000037  slot 65535  RVA 0x0273700C
    public void UpdateMeshData(bool createTetra);
    // 0x06000038  slot 65535  RVA 0x02737070
    private void CalcVertexIndex();
    // 0x06000039  slot 65535  RVA 0x0273724C
    private void CalcUV(UvWrapMode wrapMode);
    // 0x0600003A  slot 65535  RVA 0x027375D8
    private void CreateTriangleAndLine();
    // 0x0600003B  slot 65535  RVA 0x02738BB8
    private void CalcShareVertexWeight();
    // 0x0600003C  slot 65535  RVA 0x02738CE8
    private void AdjustTriangleNormal();
    // 0x0600003D  slot 65535  RVA 0x0273B5AC
    private bool CheckTwoTriangleOpen(Triangle tri1, Triangle tri2, uint edge);
    // 0x0600003E  slot 65535  RVA 0x0273B32C
    private float CalcTwoTriangleAngle(Triangle tri1, Triangle tri2, uint edge);
    // 0x0600003F  slot 65535  RVA 0x0273AD2C
    private System.Collections.Generic.Dictionary<uint, System.Collections.Generic.List<ulong>> GetEdgeToTriangleDict();
    // 0x06000040  slot 65535  RVA 0x027396AC
    private void CalcVertexNormalFromTriangle();
    // 0x06000041  slot 65535  RVA 0x0273AB54
    private void RemoveTriangle(ulong thash);
    // 0x06000042  slot 65535  RVA 0x0273A3A8
    private System.Collections.Generic.Dictionary<ulong, System.Collections.Generic.List<Square>> GetSquareDict();
    // 0x06000043  slot 65535  RVA 0x0273B6BC
    private void RemoveOverlappingSquareTriangles();
    // 0x06000044  slot 65535  RVA 0x027397C4
    private void CreateTetraMesh();
    // 0x06000045  slot 65535  RVA 0x0273B7C0
    private UnityEngine.Bounds CalcBounding();
    // 0x06000046  slot 65535  RVA 0x0273B984
    public MagicaReductionMesh.FinalData GetFinalData(UnityEngine.Transform root);
    // 0x06000047  slot 65535  RVA 0x0273CE80
    private void CreateOriginalMeshInfo(MagicaReductionMesh.FinalData final, UnityEngine.Transform root, float weightLength);
    // 0x06000048  slot 65535  RVA 0x0273E3EC
    private void AddVertexToMeshIndexData(MagicaReductionMesh.FinalData final, int sindex, int meshIndex, int meshVertexIndex);
    // 0x06000049  slot 65535  RVA 0x0273DD74
    private System.Collections.Generic.List<ShareVertex> SearchNearPointList(UnityEngine.Vector3 basePos, ShareVertex sv, float weightLength, int maxCount);
    // 0x0600004A  slot 65535  RVA 0x02735C00
    public void CalcMeshWorldPositionNormalTangent(bool isSkinning, UnityEngine.Mesh mesh, System.Collections.Generic.List<UnityEngine.Transform> bones, UnityEngine.Matrix4x4[] bindPoseList, UnityEngine.BoneWeight[] boneWeightList, System.Collections.Generic.List<UnityEngine.Vector3> wposList, System.Collections.Generic.List<UnityEngine.Vector3> wnorList, System.Collections.Generic.List<UnityEngine.Vector4> wtanList);
    // 0x0600004B  slot 65535  RVA 0x0273E4B0
    public void .ctor();
    // 0x17000011
    public T VertexCount { get; set; }
    // 0x17000012
    public T LineCount { get; set; }
    // 0x17000013
    public T TriangleCount { get; set; }
    // 0x17000014
    public T TetraCount { get; set; }
    // 0x17000015
    public T MeshCount { get; set; }
    // 0x17000016
    public T WeightPow { get; set; }
    // 0x17000017
    public T MaxWeightCount { get; set; }
    // 0x17000018
    public T SameSurfaceAngle { get; set; }
    // 0x17000019
    public T RemoveSameTrianglePair { get; set; }
    // 0x1700001A
    public ArrayType RemoveSameTrianglePairAngle { get; set; }
  }
}

namespace MagicaReductionMesh
{
  // token 0x02000020
  public class ReductionData : MagicaReductionMesh.ReductionMeshAccess
  {
    // 0x06000088  slot 65535  RVA 0x02799E6C
    public void ReductionZeroDistance(float radius);
    // 0x06000089  slot 65535  RVA 0x02799F3C
    public void ReductionRadius(float radius);
    // 0x0600008A  slot 65535  RVA 0x02799FCC
    public void ReductionPolygonLink(float length);
    // 0x0600008B  slot 65535  RVA 0x0279A050
    public void ReductionBone();
    // 0x0600008C  slot 65535  RVA 0x0279A4F8
    public void .ctor();
  }
}

  // token 0x02000022
  public class Point
  {
    // 0x04000074
    ShareVertex shareVertex;
    // 0x04000075
    UnityEngine.Vector3 pos;
    // 0x04000076
    UnityEngine.Vector3Int grid;
    // 0x04000077
    Point nearPoint;
    // 0x04000078
    float nearDist;
    // 0x0600009A  slot 65535  RVA 0x03934210
    public void .ctor();
  }

namespace MagicaReductionMesh
{
  // token 0x02000021
  public class NearPointReduction
  {
    // 0x0400006E
    MagicaReductionMesh.MeshData meshData;
    // 0x0400006F
    System.Collections.Generic.List<Point> pointList;
    // 0x04000070
    System.Collections.Generic.Dictionary<UnityEngine.Vector3Int, System.Collections.Generic.List<Point>> gridMap;
    // 0x04000071
    float gridSize;
    // 0x04000072
    float searchRadius;
    // 0x04000073
    System.Collections.Generic.Dictionary<Point, System.Collections.Generic.List<Point>> nearPointDict;
    // 0x0600008D  slot 65535  RVA 0x022CBB94
    public void .ctor(float radius);
    // 0x0600008E  slot 65535  RVA 0x022CBCB0
    public int get_PointCount();
    // 0x0600008F  slot 65535  RVA 0x022CBCFC
    public void Create(MagicaReductionMesh.MeshData meshData);
    // 0x06000090  slot 65535  RVA 0x022CC1EC
    public void Reduction();
    // 0x06000091  slot 65535  RVA 0x022CBE38
    private Point AddPoint(ShareVertex sv, UnityEngine.Vector3 pos);
    // 0x06000092  slot 65535  RVA 0x022CCE94
    private void AddGrid(Point p);
    // 0x06000093  slot 65535  RVA 0x022CD07C
    private void RemoveGrid(Point p);
    // 0x06000094  slot 65535  RVA 0x022CC6E4
    private void Move(Point p, UnityEngine.Vector3 newpos);
    // 0x06000095  slot 65535  RVA 0x022CC674
    private void Remove(Point p);
    // 0x06000096  slot 65535  RVA 0x022CD014
    protected UnityEngine.Vector3Int GetGridPos(UnityEngine.Vector3 pos);
    // 0x06000097  slot 65535  RVA 0x022CBF04
    private void SearchNearPointAll();
    // 0x06000098  slot 65535  RVA 0x022CC73C
    private void SearchNearPoint(Point p, float radius, Point ignorePoint);
    // 0x06000099  slot 65535  RVA 0x022CCD54
    private Point GetNearPointPair();
    // 0x1700001B
    public T PointCount { get; set; }
  }
}

  // token 0x02000024
  public class Point
  {
    // 0x0400007D
    ShareVertex shareVertex;
    // 0x0400007E
    Point nearPoint;
    // 0x0400007F
    float nearDist;
    // 0x060000A5  slot 65535  RVA 0x03939F40
    public void .ctor();
  }

namespace MagicaReductionMesh
{
  // token 0x02000023
  public class PolygonLinkReduction
  {
    // 0x04000079
    MagicaReductionMesh.MeshData meshData;
    // 0x0400007A
    float reductionLength;
    // 0x0400007B
    System.Collections.Generic.List<Point> pointList;
    // 0x0400007C
    System.Collections.Generic.Dictionary<ShareVertex, Point> pointDict;
    // 0x0600009B  slot 65535  RVA 0x0279907C
    public void .ctor(float length);
    // 0x0600009C  slot 65535  RVA 0x02799148
    public int get_PointCount();
    // 0x0600009D  slot 65535  RVA 0x02799194
    public void Create(MagicaReductionMesh.MeshData meshData);
    // 0x0600009E  slot 65535  RVA 0x02799488
    public void Reduction();
    // 0x0600009F  slot 65535  RVA 0x027992BC
    private void AddPoint(ShareVertex sv);
    // 0x060000A0  slot 65535  RVA 0x02799DD0
    private Point GetPoint(ShareVertex sv);
    // 0x060000A1  slot 65535  RVA 0x02799A38
    private void Remove(Point p);
    // 0x060000A2  slot 65535  RVA 0x0279937C
    private void SearchNearPointAll();
    // 0x060000A3  slot 65535  RVA 0x02799AC8
    private void SearchNearPoint(Point p);
    // 0x060000A4  slot 65535  RVA 0x02799C90
    private Point GetNearPointPair();
    // 0x1700001C
    public T PointCount { get; set; }
  }
}

namespace MagicaReductionMesh
{
  // token 0x02000025
  public class Utility
  {
    // 0x060000A6  slot 65535  RVA 0x020A87F0
    public static uint PackPair(int v0, int v1);
    // 0x060000A7  slot 65535  RVA 0x020A8808
    public static void UnpackPair(uint pack, int v0, int v1);
    // 0x060000A8  slot 65535  RVA 0x020A881C
    public static ulong PackTriple(int v0, int v1, int v2);
    // 0x060000A9  slot 65535  RVA 0x020A8974
    public static void UnpackTriple(ulong pack, int v0, int v1, int v2);
    // 0x060000AA  slot 65535  RVA 0x020A8990
    public static ulong PackQuater(int v0, int v1, int v2, int v3);
    // 0x060000AB  slot 65535  RVA 0x020A8B1C
    public static void UnpackQuater(ulong pack, int v0, int v1, int v2, int v3);
    // 0x060000AC  slot 65535  RVA 0x020A8B40
    public static uint Pack16(int hi, int low);
    // 0x060000AD  slot 65535  RVA 0x020A8B4C
    public static int Unpack16Hi(uint pack);
    // 0x060000AE  slot 65535  RVA 0x020A8B54
    public static int Unpack16Low(uint pack);
    // 0x060000AF  slot 65535  RVA 0x020A8B5C
    public static ulong Pack32(int hi, int low);
    // 0x060000B0  slot 65535  RVA 0x020A8B6C
    public static int Unpack32Hi(ulong pack);
    // 0x060000B1  slot 65535  RVA 0x020A8B74
    public static int Unpack32Low(ulong pack);
    // 0x060000B2  slot 65535  RVA 0x020A8B78
    public static void CalcFinalDataWorldPositionNormalTangent(MagicaReductionMesh.FinalData final, System.Collections.Generic.List<UnityEngine.Vector3> wposList, System.Collections.Generic.List<UnityEngine.Vector3> wnorList, System.Collections.Generic.List<UnityEngine.Vector4> wtanList);
    // 0x060000B3  slot 65535  RVA 0x020A95A8
    public static void CalcFinalDataChildWorldPositionNormalTangent(MagicaReductionMesh.FinalData final, int meshIndex, System.Collections.Generic.List<UnityEngine.Vector3> sposList, System.Collections.Generic.List<UnityEngine.Vector3> snorList, System.Collections.Generic.List<UnityEngine.Vector4> stanList, System.Collections.Generic.List<UnityEngine.Vector3> wposList, System.Collections.Generic.List<UnityEngine.Vector3> wnorList, System.Collections.Generic.List<UnityEngine.Vector4> wtanList);
    // 0x060000B4  slot 65535  RVA 0x020A9FC4
    public static void CalcLocalPositionNormalTangent(UnityEngine.Transform root, System.Collections.Generic.List<UnityEngine.Vector3> wposList, System.Collections.Generic.List<UnityEngine.Vector3> wnorList, System.Collections.Generic.List<UnityEngine.Vector4> wtanList);
    // 0x060000B5  slot 65535  RVA 0x020AA234
    public void .ctor();
  }
}

  // token 0x02000027
  private sealed class <>c
  {
    // 0x0400008F
    <>c <>9;
    // 0x04000090
    System.Func<UnityEngine.Renderer, bool> <>9__103_0;
    // 0x0600011A  slot 65535  RVA 0x020B06C8
    private static void .cctor();
    // 0x0600011B  slot 65535  RVA 0x020B0728
    public void .ctor();
    // 0x0600011C  slot 65535  RVA 0x020B0730
    internal bool <GetCullRenderListCount>b__103_0(UnityEngine.Renderer x);
  }

namespace MagicaCloth
{
  // token 0x02000026
  public interface BaseCloth : MagicaCloth.PhysicsTeam
  {
    // 0x04000080
    bool calcHalfFrame;
    // 0x04000081
    MagicaCloth.ClothParams clothParams;
    // 0x04000082
    System.Collections.Generic.List<int> clothParamDataHashList;
    // 0x04000083
    MagicaCloth.ClothData clothData;
    // 0x04000084
    int clothDataHash;
    // 0x04000085
    int clothDataVersion;
    // 0x04000086
    MagicaCloth.SelectionData clothSelection;
    // 0x04000087
    int clothSelectionHash;
    // 0x04000088
    int clothSelectionVersion;
    // 0x04000089
    System.Collections.Generic.List<UnityEngine.Renderer> cullRendererList;
    // 0x0400008A
    MagicaCloth.ClothSetup setup;
    // 0x0400008B
    float oldBlendRatio;
    // 0x0400008C
    TeamUpdateMode oldUpdateMode;
    // 0x0400008D
    TeamCullingMode oldCullingMode;
    // 0x0400008E
    bool oldUseAnimatedDistance;
    // 0x060000B6  slot 65535  RVA 0x0277B714
    public void ResetCloth();
    // 0x060000B7  slot 65535  RVA 0x0277B908
    public void ResetCloth(float resetStabilizationTime);
    // 0x060000B8  slot 65535  RVA 0x0277B948
    public void ResetCloth(TeleportMode teleportMode, float resetStabilizationTime);
    // 0x060000B9  slot 65535  RVA 0x0277B94C
    public void SetTimeScale(float timeScale);
    // 0x060000BA  slot 65535  RVA 0x0277B9F8
    public float GetTimeScale();
    // 0x060000BB  slot 65535  RVA 0x0277BA80
    public void AddForce(UnityEngine.Vector3 force, ForceMode mode);
    // 0x060000BC  slot 65535  RVA 0x0277BB6C
    public float get_BlendWeight();
    // 0x060000BD  slot 65535  RVA 0x0277BB74
    public void set_BlendWeight(float value);
    // 0x060000BE  slot 65535  RVA 0x0277BB7C
    public void AddCollider(MagicaCloth.ColliderComponent collider);
    // 0x060000BF  slot 65535  RVA 0x0277BC60
    public void RemoveCollider(MagicaCloth.ColliderComponent collider);
    // 0x060000C0  slot 65535  RVA 0x0277BD20
    public void SetUpdateMode(TeamUpdateMode updateMode);
    // 0x060000C1  slot 65535  RVA 0x0277BD28
    public void SetCullingMode(TeamCullingMode cullingMode);
    // 0x060000C2  slot 65535  RVA 0x0277BD30
    public void Radius_SetRadius(float startVal, float endVal, float curveVal);
    // 0x060000C3  slot 65535  RVA 0x0277BFD8
    public void Mass_SetMass(float startVal, float endVal, float curveVal);
    // 0x060000C4  slot 65535  RVA 0x0277C120
    public void ClampPosition_SetPositionLength(float startVal, float endVal, float curveVal);
    // 0x060000C5  slot 65535  RVA 0x0277C424
    public void Gravity_SetGravity(float startVal, float endVal, float curveVal);
    // 0x060000C6  slot 65535  RVA 0x0277C4F8
    public UnityEngine.Vector3 get_Gravity_GravityDirection();
    // 0x060000C7  slot 65535  RVA 0x0277C518
    public void set_Gravity_GravityDirection(UnityEngine.Vector3 value);
    // 0x060000C8  slot 65535  RVA 0x0277C5F0
    public void Drag_SetDrag(float startVal, float endVal, float curveVal);
    // 0x060000C9  slot 65535  RVA 0x0277C6C4
    public bool get_DistanceDisable_Active();
    // 0x060000CA  slot 65535  RVA 0x0277C6E0
    public void set_DistanceDisable_Active(bool value);
    // 0x060000CB  slot 65535  RVA 0x0277C700
    public UnityEngine.Transform get_DistanceDisable_ReferenceObject();
    // 0x060000CC  slot 65535  RVA 0x0277C71C
    public void set_DistanceDisable_ReferenceObject(UnityEngine.Transform value);
    // 0x060000CD  slot 65535  RVA 0x0277C738
    public float get_DistanceDisable_Distance();
    // 0x060000CE  slot 65535  RVA 0x0277C754
    public void set_DistanceDisable_Distance(float value);
    // 0x060000CF  slot 65535  RVA 0x0277C788
    public float get_DistanceDisable_FadeDistance();
    // 0x060000D0  slot 65535  RVA 0x0277C7A4
    public void set_DistanceDisable_FadeDistance(float value);
    // 0x060000D1  slot 65535  RVA 0x0277C7D8
    public void ExternalForce_DepthInfluence(float startVal, float endVal, float curveVal);
    // 0x060000D2  slot 65535  RVA 0x0277C8A8
    public float get_ExternalForce_WindInfluence();
    // 0x060000D3  slot 65535  RVA 0x0277C8C4
    public void set_ExternalForce_WindInfluence(float value);
    // 0x060000D4  slot 65535  RVA 0x0277C978
    public float get_ExternalForce_WindRandomScale();
    // 0x060000D5  slot 65535  RVA 0x0277C994
    public void set_ExternalForce_WindRandomScale(float value);
    // 0x060000D6  slot 65535  RVA 0x0277CA48
    public void WorldInfluence_SetMovementInfluence(float startVal, float endVal, float curveVal);
    // 0x060000D7  slot 65535  RVA 0x0277CB28
    public void WorldInfluence_SetRotationInfluence(float startVal, float endVal, float curveVal);
    // 0x060000D8  slot 65535  RVA 0x0277CC08
    public float get_WorldInfluence_MaxMoveSpeed();
    // 0x060000D9  slot 65535  RVA 0x0277CC24
    public void set_WorldInfluence_MaxMoveSpeed(float value);
    // 0x060000DA  slot 65535  RVA 0x0277CCE4
    public bool get_WorldInfluence_ResetAfterTeleport();
    // 0x060000DB  slot 65535  RVA 0x0277CD00
    public void set_WorldInfluence_ResetAfterTeleport(bool value);
    // 0x060000DC  slot 65535  RVA 0x0277CDB8
    public float get_WorldInfluence_TeleportDistance();
    // 0x060000DD  slot 65535  RVA 0x0277CDD4
    public void set_WorldInfluence_TeleportDistance(float value);
    // 0x060000DE  slot 65535  RVA 0x0277CE88
    public float get_WorldInfluence_TeleportRotation();
    // 0x060000DF  slot 65535  RVA 0x0277CEA4
    public void set_WorldInfluence_TeleportRotation(float value);
    // 0x060000E0  slot 65535  RVA 0x0277CF58
    public TeleportMode get_WorldInfluence_TeleportMode();
    // 0x060000E1  slot 65535  RVA 0x0277CF74
    public void set_WorldInfluence_TeleportMode(TeleportMode value);
    // 0x060000E2  slot 65535  RVA 0x0277D028
    public float get_WorldInfluence_StabilizationTime();
    // 0x060000E3  slot 65535  RVA 0x0277D044
    public void set_WorldInfluence_StabilizationTime(float value);
    // 0x060000E4  slot 65535  RVA 0x0277D100
    public void WorldInfluence_ReplaceInfluenceTarget(UnityEngine.Transform target);
    // 0x060000E5  slot 65535  RVA 0x0277D250
    public bool get_ColliderCollision_Active();
    // 0x060000E6  slot 65535  RVA 0x0277D26C
    public void set_ColliderCollision_Active(bool value);
    // 0x060000E7  slot 65535  RVA 0x0277D330
    public bool get_Penetration_Active();
    // 0x060000E8  slot 65535  RVA 0x0277D34C
    public void set_Penetration_Active(bool value);
    // 0x060000E9  slot 65535  RVA 0x0277D410
    public void Penetration_SetMovingRadius(float startVal, float endVal, float curveVal);
    // 0x060000EA  slot 19  RVA 0x0277D520
    public virtual int GetDataHash();
    // 0x060000EB  slot 65535  RVA 0x0277D618
    public MagicaCloth.ClothParams get_Params();
    // 0x060000EC  slot 65535  RVA 0x0277D620
    public MagicaCloth.ClothData get_ClothData();
    // 0x060000ED  slot 65535  RVA 0x0277D628
    public void set_ClothData(MagicaCloth.ClothData value);
    // 0x060000EE  slot 65535  RVA 0x0277D630
    public MagicaCloth.SelectionData get_ClothSelection();
    // 0x060000EF  slot 65535  RVA 0x0277D638
    public MagicaCloth.ClothSetup get_Setup();
    // 0x060000F0  slot 21  RVA 0x0277D640
    public virtual void OnEnable();
    // 0x060000F1  slot 22  RVA 0x0277D688
    public virtual void OnDisable();
    // 0x060000F2  slot 49  RVA 0x0277D6D0
    protected virtual void Reset();
    // 0x060000F3  slot 50  RVA 0x0277D6D4
    protected virtual void OnValidate();
    // 0x060000F4  slot 24  RVA 0x0277D724
    protected virtual void OnInit();
    // 0x060000F5  slot 27  RVA 0x0277D88C
    protected virtual void OnActive();
    // 0x060000F6  slot 28  RVA 0x0277DAB0
    protected virtual void OnInactive();
    // 0x060000F7  slot 25  RVA 0x0277DC08
    protected virtual void OnDispose();
    // 0x060000F8  slot 34  RVA 0x0277DD14
    internal abstract void UpdateCullingMode(MagicaCloth.CoreComponent caller);
    // 0x060000F9  slot 35  RVA 0x0277E094
    protected virtual void OnChangeCalculation();
    // 0x060000FA  slot 65535  RVA 0x0277E1D4
    public int GetCullRenderListCount();
    // 0x060000FB  slot 65535  RVA 0x0277D760
    private void BaseClothInit();
    // 0x060000FC  slot 65535  RVA 0x0277DC30
    private void BaseClothDispose();
    // 0x060000FD  slot 51  RVA 0x0277E3A4
    protected virtual void ClothInit();
    // 0x060000FE  slot 52  RVA 0x0277E47C
    protected virtual void ClothActive();
    // 0x060000FF  slot 53  RVA 0x0277E528
    protected virtual void ClothInactive();
    // 0x06000100  slot 54  RVA 0x0277E548
    protected virtual void ClothDispose();
    // 0x06000101  slot 55  no body
    protected virtual uint UserFlag(int vindex);
    // 0x06000102  slot 56  no body
    protected virtual UnityEngine.Transform UserTransform(int vindex);
    // 0x06000103  slot 57  no body
    protected virtual Unity.Mathematics.float3 UserTransformLocalPosition(int vindex);
    // 0x06000104  slot 58  no body
    protected virtual Unity.Mathematics.quaternion UserTransformLocalRotation(int vindex);
    // 0x06000105  slot 59  no body
    public virtual bool IsRequiresDeformer();
    // 0x06000106  slot 60  no body
    public virtual MagicaCloth.BaseMeshDeformer GetDeformer();
    // 0x06000107  slot 61  no body
    protected virtual MagicaCloth.MeshData GetMeshData();
    // 0x06000108  slot 62  no body
    protected virtual void WorkerInit();
    // 0x06000109  slot 65535  RVA 0x0277D9F4
    private void SetUseMesh(bool sw);
    // 0x0600010A  slot 65535  RVA 0x0277E308
    private void SetUseVertex(bool sw);
    // 0x0600010B  slot 63  no body
    protected virtual void SetDeformerUseVertex(bool sw, MagicaCloth.BaseMeshDeformer deformer);
    // 0x0600010C  slot 65535  RVA 0x0277E54C
    internal void DeformerForEach(System.Action<MagicaCloth.BaseMeshDeformer> act);
    // 0x0600010D  slot 65535  RVA 0x0277E5D8
    public void UpdateBlend();
    // 0x0600010E  slot 42  no body
    public virtual void ReplaceBone(System.Collections.Generic.Dictionary<T, UnityEngine.Transform> boneReplaceDict);
    // 0x0600010F  slot 43  RVA 0x0277E7C0
    public virtual System.Collections.Generic.HashSet<UnityEngine.Transform> GetUsedBones();
    // 0x06000110  slot 31  RVA 0x0277E84C
    protected virtual void ChangeUseUnityPhysics(bool sw);
    // 0x06000111  slot 39  RVA 0x0277E8F4
    public virtual void CreateVerifyData();
    // 0x06000112  slot 38  RVA 0x0277EAE4
    public virtual Error VerifyData();
    // 0x06000113  slot 65535  RVA 0x0277EC4C
    public bool HasChangedParam(ParamType ptype);
    // 0x06000114  slot 65535  RVA 0x0277ED1C
    public Error VerifyAlgorithmVersion();
    // 0x06000115  slot 41  RVA 0x0277EDD4
    public virtual bool UpgradeFormat();
    // 0x06000116  slot 32  RVA 0x0277EE1C
    public virtual System.Collections.Generic.List<MagicaCloth.ShareDataObject> GetAllShareDataObject();
    // 0x06000117  slot 33  RVA 0x0277EEA0
    public virtual MagicaCloth.ShareDataObject DuplicateShareDataObject(MagicaCloth.ShareDataObject source);
    // 0x06000118  slot 65535  RVA 0x0277B734
    private void ResetClothInternal(TeleportMode teleportMode, float resetStabilizationTime);
    // 0x06000119  slot 65535  RVA 0x0277EFA4
    protected void .ctor();
    // 0x1700001D
    public T BlendWeight { get; set; }
    // 0x1700001E
    public ReturnType Gravity_GravityDirection { get; set; }
    // 0x1700001F
    public FieldType DistanceDisable_Active { get; set; }
    // 0x17000020
    public ReturnType DistanceDisable_ReferenceObject { get; set; }
    // 0x17000021
    public ReturnType DistanceDisable_Distance { get; set; }
    // 0x17000022
    public ReturnType DistanceDisable_FadeDistance { get; set; }
    // 0x17000023
    public FieldType ExternalForce_WindInfluence { get; set; }
    // 0x17000024
    public FieldType ExternalForce_WindRandomScale { get; set; }
    // 0x17000025
    public T WorldInfluence_MaxMoveSpeed { get; set; }
    // 0x17000026
    public T WorldInfluence_ResetAfterTeleport { get; set; }
    // 0x17000027
    public T WorldInfluence_TeleportDistance { get; set; }
    // 0x17000028
    public T WorldInfluence_TeleportRotation { get; set; }
    // 0x17000029
    public T WorldInfluence_TeleportMode { get; set; }
    // 0x1700002A
    public T WorldInfluence_StabilizationTime { get; set; }
    // 0x1700002B
    public T ColliderCollision_Active { get; set; }
    // 0x1700002C
    public T Penetration_Active { get; set; }
    // 0x1700002D
    public T Params { get; set; }
    // 0x1700002E
    public T ClothData { get; set; }
    // 0x1700002F
    public T ClothSelection { get; set; }
    // 0x17000030
    public T Setup { get; set; }
  }
}

namespace MagicaCloth
{
  // token 0x02000028
  public interface CoreComponent : MagicaCloth.BaseComponent
  {
    // 0x04000091
    bool isCalcPersistent;
    // 0x04000092
    int dataHash;
    // 0x04000093
    int dataVersion;
    // 0x04000094
    MagicaCloth.RuntimeStatus status;
    // 0x04000095
    int useUnityPhysicsCount;
    // 0x04000096
    bool nowUseUnityPhysics;
    // 0x04000097
    bool <IsVisible>k__BackingField;
    // 0x04000098
    int calculateValue;
    // 0x0600011D  slot 65535  RVA 0x02959014
    public System.Collections.Generic.Dictionary<string, UnityEngine.Transform> GetUsedComponentBones();
    // 0x0600011E  slot 65535  RVA 0x02959350
    public System.Collections.Generic.List<string> GetUsedComponentBoneNames();
    // 0x0600011F  slot 65535  RVA 0x029593F8
    public void ReplaceComponentBone(System.Collections.Generic.Dictionary<UnityEngine.Transform, UnityEngine.Transform> boneReplaceDict);
    // 0x06000120  slot 65535  RVA 0x02959454
    public void ReplaceComponentBone(System.Collections.Generic.Dictionary<string, UnityEngine.Transform> boneReplaceDict);
    // 0x06000121  slot 65535  RVA 0x029594B0
    public bool get_IsPersistent();
    // 0x06000122  slot 65535  RVA 0x029594B8
    public MagicaCloth.RuntimeStatus get_Status();
    // 0x06000123  slot 65535  RVA 0x029594C0
    public bool get_IsVisible();
    // 0x06000124  slot 65535  RVA 0x029594C8
    protected void set_IsVisible(bool value);
    // 0x06000125  slot 65535  RVA 0x029594D4
    public bool get_IsCalculate();
    // 0x06000126  slot 19  no body
    public virtual int GetDataHash();
    // 0x06000127  slot 65535  RVA 0x029594E4
    public int get_SaveDataHash();
    // 0x06000128  slot 65535  RVA 0x029594EC
    public int get_SaveDataVersion();
    // 0x06000129  slot 20  RVA 0x029594F4
    protected virtual void Start();
    // 0x0600012A  slot 21  RVA 0x029596FC
    public virtual void OnEnable();
    // 0x0600012B  slot 22  RVA 0x02959740
    public virtual void OnDisable();
    // 0x0600012C  slot 23  RVA 0x02959784
    protected virtual void OnDestroy();
    // 0x0600012D  slot 65535  RVA 0x029594F8
    public void Init();
    // 0x0600012E  slot 24  no body
    protected virtual void OnInit();
    // 0x0600012F  slot 25  no body
    protected virtual void OnDispose();
    // 0x06000130  slot 26  no body
    protected virtual void OnUpdate();
    // 0x06000131  slot 27  no body
    protected virtual void OnActive();
    // 0x06000132  slot 28  no body
    protected virtual void OnInactive();
    // 0x06000133  slot 29  RVA 0x02959844
    protected virtual void OnUpdateStatus();
    // 0x06000134  slot 30  RVA 0x02959970
    protected virtual void OnDisconnectedStatus();
    // 0x06000135  slot 65535  RVA 0x02959980
    public void SetUseUnityPhysics(bool sw);
    // 0x06000136  slot 65535  RVA 0x02959918
    private void ActiveUseUnityPhysics();
    // 0x06000137  slot 65535  RVA 0x0295994C
    private void InactiveUseUnityPhysics();
    // 0x06000138  slot 31  RVA 0x02959A28
    protected virtual void ChangeUseUnityPhysics(bool sw);
    // 0x06000139  slot 65535  RVA 0x02959A18
    protected bool IsUseUnityPhysics();
    // 0x0600013A  slot 32  RVA 0x02959A2C
    public virtual System.Collections.Generic.List<MagicaCloth.ShareDataObject> GetAllShareDataObject();
    // 0x0600013B  slot 33  no body
    public virtual MagicaCloth.ShareDataObject DuplicateShareDataObject(MagicaCloth.ShareDataObject source);
    // 0x0600013C  slot 65535  RVA 0x02959A98
    protected void SetUserEnable(bool sw);
    // 0x0600013D  slot 34  RVA 0x02959B04
    internal abstract void UpdateCullingMode(MagicaCloth.CoreComponent Caller);
    // 0x0600013E  slot 35  RVA 0x02959B08
    protected virtual void OnChangeCalculation();
    // 0x0600013F  slot 36  no body
    public virtual int GetVersion();
    // 0x06000140  slot 37  no body
    public virtual int GetErrorVersion();
    // 0x06000141  slot 38  RVA 0x02959B0C
    public virtual Error VerifyData();
    // 0x06000142  slot 65535  RVA 0x02959BB8
    public Error VerifyDataVersion();
    // 0x06000143  slot 65535  RVA 0x02959BFC
    public bool IsOldDataVertion();
    // 0x06000144  slot 39  RVA 0x02959C30
    public virtual void CreateVerifyData();
    // 0x06000145  slot 40  RVA 0x02959C78
    public virtual string GetInformation();
    // 0x06000146  slot 41  RVA 0x02959CBC
    public virtual bool UpgradeFormat();
    // 0x06000147  slot 65535  no body
    public void ChangeAvatar(System.Collections.Generic.Dictionary<T, UnityEngine.Transform> boneReplaceDict);
    // 0x06000148  slot 42  no body
    public virtual void ReplaceBone(System.Collections.Generic.Dictionary<T, UnityEngine.Transform> boneReplaceDict);
    // 0x06000149  slot 43  RVA 0x02959CC4
    public virtual System.Collections.Generic.HashSet<UnityEngine.Transform> GetUsedBones();
    // 0x0600014A  slot 44  RVA 0x02959D6C
    public virtual int GetEditorPositionNormalTangent(System.Collections.Generic.List<UnityEngine.Vector3> wposList, System.Collections.Generic.List<UnityEngine.Vector3> wnorList, System.Collections.Generic.List<UnityEngine.Vector3> wtanList);
    // 0x0600014B  slot 45  RVA 0x02959DAC
    public virtual System.Collections.Generic.List<int> GetEditorTriangleList();
    // 0x0600014C  slot 46  RVA 0x02959DEC
    public virtual System.Collections.Generic.List<int> GetEditorLineList();
    // 0x0600014D  slot 47  RVA 0x02959E2C
    public virtual System.Collections.Generic.List<int> GetSelectionList();
    // 0x0600014E  slot 48  RVA 0x02959E34
    public virtual System.Collections.Generic.List<int> GetUseList();
    // 0x0600014F  slot 65535  RVA 0x02959E3C
    protected void .ctor();
    // 0x06000150  slot 65535  RVA 0x02959EA8
    private object <Init>b__30_0();
    // 0x17000031
    public T IsPersistent { get; set; }
    // 0x17000032
    public T Status { get; set; }
    // 0x17000033
    public T IsVisible { get; set; }
    // 0x17000034
    public T IsCalculate { get; set; }
    // 0x17000035
    public T SaveDataHash { get; set; }
    // 0x17000036
    public T SaveDataVersion { get; set; }
  }
}

namespace MagicaCloth
{
  // token 0x02000029
  public class AvatarPartsAttachEvent : UnityEngine.Events.UnityEvent<MagicaCloth.MagicaAvatar, MagicaCloth.MagicaAvatarParts>
  {
    // 0x06000151  slot 65535  RVA 0x0277B67C
    public void .ctor();
  }
}

namespace MagicaCloth
{
  // token 0x0200002A
  public class AvatarPartsDetachEvent : UnityEngine.Events.UnityEvent<MagicaCloth.MagicaAvatar>
  {
    // 0x06000152  slot 65535  RVA 0x0277B6C8
    public void .ctor();
  }
}

namespace MagicaCloth
{
  // token 0x0200002B
  public class PhysicsManagerPreUpdateEvent : UnityEngine.Events.UnityEvent
  {
    // 0x06000153  slot 65535  RVA 0x02792808
    public void .ctor();
  }
}

namespace MagicaCloth
{
  // token 0x0200002C
  public class PhysicsManagerPostUpdateEvent : UnityEngine.Events.UnityEvent
  {
    // 0x06000154  slot 65535  RVA 0x02792800
    public void .ctor();
  }
}

namespace MagicaCloth
{
  // token 0x0200002D
  public class MagicaAreaWind : MagicaCloth.WindComponent
  {
    // 0x04000099
    ShapeType shapeType;
    // 0x0400009A
    bool isAddition;
    // 0x06000155  slot 65535  RVA 0x02960560
    public ShapeType get_ShapeType();
    // 0x06000156  slot 65535  RVA 0x02960568
    public void set_ShapeType(ShapeType value);
    // 0x06000157  slot 65535  RVA 0x0296058C
    public bool get_Addition();
    // 0x06000158  slot 65535  RVA 0x02960594
    public void set_Addition(bool value);
    // 0x06000159  slot 4  RVA 0x029605BC
    public virtual MagicaCloth.ComponentType GetComponentType();
    // 0x0600015A  slot 18  RVA 0x029605C4
    public virtual WindType GetWindType();
    // 0x0600015B  slot 19  RVA 0x029605CC
    public virtual ShapeType GetShapeType();
    // 0x0600015C  slot 20  RVA 0x029605D4
    public virtual DirectionType GetDirectionType();
    // 0x0600015D  slot 21  RVA 0x029605EC
    public virtual bool IsAddition();
    // 0x0600015E  slot 22  RVA 0x029605F4
    public virtual UnityEngine.Vector3 GetAreaSize();
    // 0x0600015F  slot 23  RVA 0x029606A4
    public virtual float GetAreaVolume();
    // 0x06000160  slot 24  RVA 0x0296077C
    public virtual float GetAreaLength();
    // 0x06000161  slot 25  RVA 0x029607D8
    protected virtual void ResetParams();
    // 0x06000162  slot 65535  RVA 0x0296082C
    public void .ctor();
    // 0x17000037
    public T ShapeType { get; set; }
    // 0x17000038
    public T Addition { get; set; }
  }
}

namespace MagicaCloth
{
  // token 0x0200002E
  public class MagicaAvatar : MagicaCloth.CoreComponent
  {
    // 0x0400009B
    int DATA_VERSION;
    // 0x0400009C
    bool dataReset;
    // 0x0400009D
    MagicaCloth.MagicaAvatarRuntime runtime;
    // 0x0400009E
    MagicaCloth.AvatarPartsAttachEvent OnAttachParts;
    // 0x0400009F
    MagicaCloth.AvatarPartsDetachEvent OnDetachParts;
    // 0x06000163  slot 65535  RVA 0x0295C458
    public int AttachAvatarParts(UnityEngine.GameObject avatarPartsPrefab, System.Action<UnityEngine.GameObject> instanceAction);
    // 0x06000164  slot 65535  RVA 0x0295C430
    public void DetachAvatarParts(int partsId);
    // 0x06000165  slot 65535  RVA 0x029614FC
    public void DetachAvatarParts(UnityEngine.GameObject avatarPartsObject);
    // 0x06000166  slot 65535  RVA 0x02961ED0
    public void DetachAvatarParts(MagicaCloth.MagicaAvatarParts parts);
    // 0x06000167  slot 4  RVA 0x02961EF8
    public virtual MagicaCloth.ComponentType GetComponentType();
    // 0x06000168  slot 19  RVA 0x02961F00
    public virtual int GetDataHash();
    // 0x06000169  slot 65535  RVA 0x02961F08
    public void set_DataReset(bool value);
    // 0x0600016A  slot 65535  RVA 0x02961F14
    public bool get_DataReset();
    // 0x0600016B  slot 65535  RVA 0x02960834
    public MagicaCloth.MagicaAvatarRuntime get_Runtime();
    // 0x0600016C  slot 65535  RVA 0x02961F1C
    private void Reset();
    // 0x0600016D  slot 65535  RVA 0x02961F28
    private void OnValidate();
    // 0x0600016E  slot 24  RVA 0x02961F2C
    protected virtual void OnInit();
    // 0x0600016F  slot 25  RVA 0x02961F5C
    protected virtual void OnDispose();
    // 0x06000170  slot 26  RVA 0x02961F8C
    protected virtual void OnUpdate();
    // 0x06000171  slot 27  RVA 0x02961F90
    protected virtual void OnActive();
    // 0x06000172  slot 28  RVA 0x02961FC0
    protected virtual void OnInactive();
    // 0x06000173  slot 36  RVA 0x02961FF0
    public virtual int GetVersion();
    // 0x06000174  slot 37  RVA 0x02961FF8
    public virtual int GetErrorVersion();
    // 0x06000175  slot 39  RVA 0x02962000
    public virtual void CreateVerifyData();
    // 0x06000176  slot 38  RVA 0x02962048
    public virtual Error VerifyData();
    // 0x06000177  slot 40  RVA 0x029622F4
    public virtual string GetInformation();
    // 0x06000178  slot 32  RVA 0x02962B58
    public virtual System.Collections.Generic.List<MagicaCloth.ShareDataObject> GetAllShareDataObject();
    // 0x06000179  slot 33  RVA 0x02962B5C
    public virtual MagicaCloth.ShareDataObject DuplicateShareDataObject(MagicaCloth.ShareDataObject source);
    // 0x0600017A  slot 65535  RVA 0x02962B64
    public void .ctor();
    // 0x17000039
    public T DataReset { get; set; }
    // 0x1700003A
    public T Runtime { get; set; }
  }
}

namespace MagicaCloth
{
  // token 0x0200002F
  public class MagicaDirectionalWind : MagicaCloth.WindComponent
  {
    // 0x0600017B  slot 4  RVA 0x02726C18
    public virtual MagicaCloth.ComponentType GetComponentType();
    // 0x0600017C  slot 18  RVA 0x02726C20
    public virtual WindType GetWindType();
    // 0x0600017D  slot 19  RVA 0x02726C28
    public virtual ShapeType GetShapeType();
    // 0x0600017E  slot 20  RVA 0x02726C30
    public virtual DirectionType GetDirectionType();
    // 0x0600017F  slot 21  RVA 0x02726C38
    public virtual bool IsAddition();
    // 0x06000180  slot 22  RVA 0x02726C40
    public virtual UnityEngine.Vector3 GetAreaSize();
    // 0x06000181  slot 23  RVA 0x02726C54
    public virtual float GetAreaVolume();
    // 0x06000182  slot 24  RVA 0x02726C60
    public virtual float GetAreaLength();
    // 0x06000183  slot 25  RVA 0x02726C6C
    protected virtual void ResetParams();
    // 0x06000184  slot 65535  RVA 0x02726CC0
    public void .ctor();
  }
}

  // token 0x02000031
  private sealed class <>c
  {
    // 0x040000B0
    <>c <>9;
    // 0x040000B1
    UpdateFunction <>9__70_12;
    // 0x040000B2
    UpdateFunction <>9__70_13;
    // 0x040000B3
    UpdateFunction <>9__70_14;
    // 0x040000B4
    UpdateFunction <>9__70_15;
    // 0x040000B5
    UpdateFunction <>9__70_16;
    // 0x040000B6
    UpdateFunction <>9__70_17;
    // 0x040000B7
    UpdateFunction <>9__70_18;
    // 0x040000B8
    System.Predicate<UnityEngine.LowLevel.PlayerLoopSystem> <>9__70_0;
    // 0x040000B9
    System.Predicate<UnityEngine.LowLevel.PlayerLoopSystem> <>9__70_1;
    // 0x040000BA
    System.Predicate<UnityEngine.LowLevel.PlayerLoopSystem> <>9__70_2;
    // 0x040000BB
    System.Predicate<UnityEngine.LowLevel.PlayerLoopSystem> <>9__70_3;
    // 0x040000BC
    System.Predicate<UnityEngine.LowLevel.PlayerLoopSystem> <>9__70_4;
    // 0x040000BD
    System.Predicate<UnityEngine.LowLevel.PlayerLoopSystem> <>9__70_5;
    // 0x040000BE
    System.Predicate<UnityEngine.LowLevel.PlayerLoopSystem> <>9__70_6;
    // 0x040000BF
    System.Predicate<UnityEngine.LowLevel.PlayerLoopSystem> <>9__70_7;
    // 0x040000C0
    System.Predicate<UnityEngine.LowLevel.PlayerLoopSystem> <>9__70_8;
    // 0x040000C1
    System.Predicate<UnityEngine.LowLevel.PlayerLoopSystem> <>9__70_9;
    // 0x040000C2
    System.Predicate<UnityEngine.LowLevel.PlayerLoopSystem> <>9__70_10;
    // 0x040000C3
    System.Predicate<UnityEngine.LowLevel.PlayerLoopSystem> <>9__70_11;
    // 0x060001B0  slot 65535  RVA 0x020B7470
    private static void .cctor();
    // 0x060001B1  slot 65535  RVA 0x020B74D0
    public void .ctor();
    // 0x060001B2  slot 65535  RVA 0x020B74D8
    internal void <SetCustomGameLoop>b__70_12();
    // 0x060001B3  slot 65535  RVA 0x020B7558
    internal void <SetCustomGameLoop>b__70_13();
    // 0x060001B4  slot 65535  RVA 0x020B75D8
    internal void <SetCustomGameLoop>b__70_14();
    // 0x060001B5  slot 65535  RVA 0x020B7658
    internal void <SetCustomGameLoop>b__70_15();
    // 0x060001B6  slot 65535  RVA 0x020B76D8
    internal void <SetCustomGameLoop>b__70_16();
    // 0x060001B7  slot 65535  RVA 0x020B7758
    internal void <SetCustomGameLoop>b__70_17();
    // 0x060001B8  slot 65535  RVA 0x020B77D8
    internal void <SetCustomGameLoop>b__70_18();
    // 0x060001B9  slot 65535  RVA 0x020B7858
    internal bool <SetCustomGameLoop>b__70_0(UnityEngine.LowLevel.PlayerLoopSystem s);
    // 0x060001BA  slot 65535  RVA 0x020B78BC
    internal bool <SetCustomGameLoop>b__70_1(UnityEngine.LowLevel.PlayerLoopSystem s);
    // 0x060001BB  slot 65535  RVA 0x020B7920
    internal bool <SetCustomGameLoop>b__70_2(UnityEngine.LowLevel.PlayerLoopSystem h);
    // 0x060001BC  slot 65535  RVA 0x020B7988
    internal bool <SetCustomGameLoop>b__70_3(UnityEngine.LowLevel.PlayerLoopSystem s);
    // 0x060001BD  slot 65535  RVA 0x020B79EC
    internal bool <SetCustomGameLoop>b__70_4(UnityEngine.LowLevel.PlayerLoopSystem h);
    // 0x060001BE  slot 65535  RVA 0x020B7A54
    internal bool <SetCustomGameLoop>b__70_5(UnityEngine.LowLevel.PlayerLoopSystem s);
    // 0x060001BF  slot 65535  RVA 0x020B7AB8
    internal bool <SetCustomGameLoop>b__70_6(UnityEngine.LowLevel.PlayerLoopSystem h);
    // 0x060001C0  slot 65535  RVA 0x020B7B20
    internal bool <SetCustomGameLoop>b__70_7(UnityEngine.LowLevel.PlayerLoopSystem s);
    // 0x060001C1  slot 65535  RVA 0x020B7B84
    internal bool <SetCustomGameLoop>b__70_8(UnityEngine.LowLevel.PlayerLoopSystem h);
    // 0x060001C2  slot 65535  RVA 0x020B7BEC
    internal bool <SetCustomGameLoop>b__70_9(UnityEngine.LowLevel.PlayerLoopSystem h);
    // 0x060001C3  slot 65535  RVA 0x020B7C54
    internal bool <SetCustomGameLoop>b__70_10(UnityEngine.LowLevel.PlayerLoopSystem s);
    // 0x060001C4  slot 65535  RVA 0x020B7CB8
    internal bool <SetCustomGameLoop>b__70_11(UnityEngine.LowLevel.PlayerLoopSystem h);
  }

  // token 0x02000032
  private sealed class <>c__DisplayClass71_0
  {
    // 0x040000C4
    System.Type t;
    // 0x040000C5
    System.Func<UnityEngine.LowLevel.PlayerLoopSystem, bool> <>9__0;
    // 0x060001C5  slot 65535  RVA 0x020B7D20
    public void .ctor();
    // 0x060001C6  slot 65535  RVA 0x020B7D28
    internal bool <CheckRegist>b__0(UnityEngine.LowLevel.PlayerLoopSystem x);
  }

namespace MagicaCloth
{
  // token 0x02000030
  public class MagicaPhysicsManager : MagicaCloth.CreateSingleton<MagicaCloth.MagicaPhysicsManager>
  {
    // 0x040000A0
    bool hierarchyScheduleNoFence;
    // 0x040000A1
    MagicaCloth.UpdateTimeManager updateTime;
    // 0x040000A2
    MagicaCloth.PhysicsManagerParticleData particle;
    // 0x040000A3
    MagicaCloth.PhysicsManagerBoneData bone;
    // 0x040000A4
    MagicaCloth.PhysicsManagerMeshData mesh;
    // 0x040000A5
    MagicaCloth.PhysicsManagerTeamData team;
    // 0x040000A6
    MagicaCloth.PhysicsManagerWindData wind;
    // 0x040000A7
    MagicaCloth.PhysicsManagerComponent component;
    // 0x040000A8
    MagicaCloth.PhysicsManagerCompute compute;
    // 0x040000A9
    bool useFasterWrite;
    // 0x040000AA
    UnityEngine.ComputeShader meshWriter;
    // 0x040000AB
    MagicaCloth.PhysicsManagerPreUpdateEvent OnPreUpdate;
    // 0x040000AC
    MagicaCloth.PhysicsManagerPostUpdateEvent OnPostUpdate;
    // 0x040000AD
    bool useDelay;
    // 0x040000AE
    bool updatePlayerLoop;
    // 0x040000AF
    bool isActive;
    // 0x06000185  slot 65535  RVA 0x0272A1C0
    public UpdateCount get_UpdatePerSeccond();
    // 0x06000186  slot 65535  RVA 0x0272A1DC
    public void set_UpdatePerSeccond(UpdateCount value);
    // 0x06000187  slot 65535  RVA 0x0272A1F8
    public UpdateMode get_UpdateMode();
    // 0x06000188  slot 65535  RVA 0x0272A214
    public void set_UpdateMode(UpdateMode value);
    // 0x06000189  slot 65535  RVA 0x0272A230
    public void SetGlobalTimeScale(float timeScale);
    // 0x0600018A  slot 65535  RVA 0x0272A264
    public float GetGlobalTimeScale();
    // 0x0600018B  slot 65535  RVA 0x0272A280
    public float get_FuturePredictionRate();
    // 0x0600018C  slot 65535  RVA 0x0272A29C
    public void set_FuturePredictionRate(float value);
    // 0x0600018D  slot 65535  RVA 0x0272A2B8
    public MagicaCloth.UpdateTimeManager get_UpdateTime();
    // 0x0600018E  slot 65535  RVA 0x027248D8
    public MagicaCloth.PhysicsManagerParticleData get_Particle();
    // 0x0600018F  slot 65535  RVA 0x0272A2C0
    public MagicaCloth.PhysicsManagerBoneData get_Bone();
    // 0x06000190  slot 65535  RVA 0x027272FC
    public MagicaCloth.PhysicsManagerMeshData get_Mesh();
    // 0x06000191  slot 65535  RVA 0x02724460
    public MagicaCloth.PhysicsManagerTeamData get_Team();
    // 0x06000192  slot 65535  RVA 0x0272A2E0
    public MagicaCloth.PhysicsManagerWindData get_Wind();
    // 0x06000193  slot 65535  RVA 0x0272A300
    public MagicaCloth.PhysicsManagerComponent get_Component();
    // 0x06000194  slot 65535  RVA 0x027272DC
    public MagicaCloth.PhysicsManagerCompute get_Compute();
    // 0x06000195  slot 65535  RVA 0x0272A320
    public bool get_IsDelay();
    // 0x06000196  slot 65535  RVA 0x0272A328
    public bool get_IsActive();
    // 0x06000197  slot 65535  RVA 0x0272A330
    public void set_IsActive(bool value);
    // 0x06000198  slot 65535  RVA 0x0272A33C
    public bool get_IsFasterWrite();
    // 0x06000199  slot 65535  RVA 0x0272A344
    internal UnityEngine.ComputeShader get_MeshWriterShader();
    // 0x0600019A  slot 4  RVA 0x0272A410
    protected virtual void Awake();
    // 0x0600019B  slot 7  RVA 0x0272A45C
    protected virtual void InitSingleton();
    // 0x0600019C  slot 6  RVA 0x0272A558
    protected virtual void DuplicateDetection(MagicaCloth.MagicaPhysicsManager duplicate);
    // 0x0600019D  slot 65535  RVA 0x0272A5B8
    protected void OnEnable();
    // 0x0600019E  slot 65535  RVA 0x0272A5FC
    public void SwitchStatusIndividual(bool sw);
    // 0x0600019F  slot 65535  RVA 0x0272A64C
    protected void OnDisable();
    // 0x060001A0  slot 65535  RVA 0x0272A68C
    private void Update();
    // 0x060001A1  slot 65535  RVA 0x0272A7D0
    private void FixedUpdate();
    // 0x060001A2  slot 5  RVA 0x0272A7EC
    protected virtual void OnDestroy();
    // 0x060001A3  slot 65535  RVA 0x0272A91C
    private void AfterEarlyUpdate();
    // 0x060001A4  slot 65535  RVA 0x0272A948
    private void AfterFixedUpdate();
    // 0x060001A5  slot 65535  RVA 0x0272AA00
    private void AfterUpdate();
    // 0x060001A6  slot 65535  RVA 0x0272AAC0
    private void AfterLateUpdate();
    // 0x060001A7  slot 65535  RVA 0x0272AC9C
    private void PostLateUpdate();
    // 0x060001A8  slot 65535  RVA 0x0272AEE4
    private void BeforeUpdateAllRenderers();
    // 0x060001A9  slot 65535  RVA 0x0272AF6C
    private void AfterRendering();
    // 0x060001AA  slot 65535  RVA 0x0272B004
    private static void Init();
    // 0x060001AB  slot 65535  RVA 0x0272A6FC
    public static void InitCustomGameLoop();
    // 0x060001AC  slot 65535  RVA 0x0272B204
    public static void SetCustomGameLoop(UnityEngine.LowLevel.PlayerLoopSystem playerLoop);
    // 0x060001AD  slot 65535  RVA 0x0272B048
    private static bool CheckRegist(UnityEngine.LowLevel.PlayerLoopSystem playerLoop);
    // 0x060001AE  slot 65535  RVA 0x0272C78C
    public void .ctor();
    // 0x060001AF  slot 65535  RVA 0x0272C998
    private static void .cctor();
    // 0x1700003B
    public T UpdatePerSeccond { get; set; }
    // 0x1700003C
    public T UpdateMode { get; set; }
    // 0x1700003D
    public T FuturePredictionRate { get; set; }
    // 0x1700003E
    public T UpdateTime { get; set; }
    // 0x1700003F
    public T Particle { get; set; }
    // 0x17000040
    public T Bone { get; set; }
    // 0x17000041
    public T Mesh { get; set; }
    // 0x17000042
    public TProcessor Team { get; set; }
    // 0x17000043
    public ArrayType Wind { get; set; }
    // 0x17000044
    public FieldType Component { get; set; }
    // 0x17000045
    public ReturnType Compute { get; set; }
    // 0x17000046
    public ReturnType IsDelay { get; set; }
    // 0x17000047
    public FieldType IsActive { get; set; }
    // 0x17000048
    public FieldType IsFasterWrite { get; set; }
    // 0x17000049
    public FieldType MeshWriterShader { get; set; }
  }
}

namespace MagicaCloth
{
  // token 0x02000033
  public interface WindComponent : MagicaCloth.BaseComponent
  {
    // 0x040000C6
    bool <OnlyForGrass>k__BackingField;
    // 0x040000C7
    float main;
    // 0x040000C8
    float turbulence;
    // 0x040000C9
    float frequency;
    // 0x040000CA
    UnityEngine.Vector3 areaSize;
    // 0x040000CB
    float areaRadius;
    // 0x040000CC
    float directionAngleX;
    // 0x040000CD
    float directionAngleY;
    // 0x040000CE
    DirectionType directionType;
    // 0x040000CF
    MagicaCloth.BezierParam attenuation;
    // 0x040000D0
    int windId;
    // 0x040000D1
    MagicaCloth.RuntimeStatus status;
    // 0x060001C7  slot 65535  RVA 0x020AE42C
    public float get_Main();
    // 0x060001C8  slot 65535  RVA 0x020AE434
    public void set_Main(float value);
    // 0x060001C9  slot 65535  RVA 0x020AE478
    public float get_Turbulence();
    // 0x060001CA  slot 65535  RVA 0x020AE480
    public void set_Turbulence(float value);
    // 0x060001CB  slot 65535  RVA 0x020AE4B8
    public float get_Frequency();
    // 0x060001CC  slot 65535  RVA 0x020AE4C0
    public void set_Frequency(float value);
    // 0x060001CD  slot 65535  RVA 0x020AE4F8
    public UnityEngine.Vector3 get_MainDirection();
    // 0x060001CE  slot 65535  RVA 0x020AE5A0
    public void set_MainDirection(UnityEngine.Vector3 value);
    // 0x060001CF  slot 65535  RVA 0x020AE644
    public float get_DirectionAngleX();
    // 0x060001D0  slot 65535  RVA 0x020AE64C
    public void set_DirectionAngleX(float value);
    // 0x060001D1  slot 65535  RVA 0x020AE670
    public float get_DirectionAngleY();
    // 0x060001D2  slot 65535  RVA 0x020AE678
    public void set_DirectionAngleY(float value);
    // 0x060001D3  slot 65535  RVA 0x020AE69C
    public UnityEngine.Vector3 get_AreaSize();
    // 0x060001D4  slot 65535  RVA 0x020AE6A8
    public void set_AreaSize(UnityEngine.Vector3 value);
    // 0x060001D5  slot 65535  RVA 0x020AE778
    public float get_AreaRadius();
    // 0x060001D6  slot 65535  RVA 0x020AE780
    public void set_AreaRadius(float value);
    // 0x060001D7  slot 65535  RVA 0x020AE7E4
    public DirectionType get_DirectionType();
    // 0x060001D8  slot 65535  RVA 0x020AE7EC
    public void set_DirectionType(DirectionType value);
    // 0x060001D9  slot 65535  RVA 0x020AE810
    public bool get_OnlyForGrass();
    // 0x060001DA  slot 65535  RVA 0x020AE818
    public void set_OnlyForGrass(bool value);
    // 0x060001DB  slot 65535  RVA 0x020AE824
    public void SetAttenuation(float sval, float eval, bool useEval, float cval, bool useCval);
    // 0x060001DC  slot 65535  RVA 0x020AE868
    internal MagicaCloth.RuntimeStatus get_Status();
    // 0x060001DD  slot 5  RVA 0x020AE870
    protected virtual void Reset();
    // 0x060001DE  slot 6  RVA 0x020AE880
    protected virtual void OnValidate();
    // 0x060001DF  slot 65535  RVA 0x020AE9A8
    private void OnDidApplyAnimationProperties();
    // 0x060001E0  slot 7  RVA 0x020AE9EC
    protected virtual void Start();
    // 0x060001E1  slot 8  RVA 0x020AEB88
    internal abstract void OnEnable();
    // 0x060001E2  slot 9  RVA 0x020AEBCC
    internal abstract void OnDisable();
    // 0x060001E3  slot 10  RVA 0x020AEC10
    protected virtual void OnDestroy();
    // 0x060001E4  slot 11  RVA 0x020AEC4C
    protected virtual void Update();
    // 0x060001E5  slot 65535  RVA 0x020AE9F0
    private void Init();
    // 0x060001E6  slot 65535  RVA 0x020AECDC
    protected void OnUpdateStatus();
    // 0x060001E7  slot 12  RVA 0x020AED2C
    internal abstract bool VerifyData();
    // 0x060001E8  slot 13  RVA 0x020AED34
    protected virtual void OnInit();
    // 0x060001E9  slot 14  RVA 0x020AF278
    protected virtual void OnDispose();
    // 0x060001EA  slot 15  RVA 0x020AF3B8
    protected virtual void OnUpdate();
    // 0x060001EB  slot 16  RVA 0x020AF6B0
    protected virtual void OnActive();
    // 0x060001EC  slot 17  RVA 0x020AF6B4
    protected virtual void OnInactive();
    // 0x060001ED  slot 65535  RVA 0x020AF070
    protected void EnableWind();
    // 0x060001EE  slot 65535  RVA 0x020AF168
    protected void DisableWind();
    // 0x060001EF  slot 65535  RVA 0x020AF2D8
    private void RemoveWind();
    // 0x060001F0  slot 65535  RVA 0x020AED80
    private void CreateWind();
    // 0x060001F1  slot 65535  RVA 0x020AE538
    internal UnityEngine.Vector3 GetLocalDirection();
    // 0x060001F2  slot 65535  RVA 0x020AF400
    private void ChangeParameter();
    // 0x060001F3  slot 18  no body
    public virtual WindType GetWindType();
    // 0x060001F4  slot 19  no body
    public virtual ShapeType GetShapeType();
    // 0x060001F5  slot 20  no body
    public virtual DirectionType GetDirectionType();
    // 0x060001F6  slot 21  no body
    public virtual bool IsAddition();
    // 0x060001F7  slot 22  no body
    public virtual UnityEngine.Vector3 GetAreaSize();
    // 0x060001F8  slot 23  no body
    public virtual float GetAreaVolume();
    // 0x060001F9  slot 24  no body
    public virtual float GetAreaLength();
    // 0x060001FA  slot 25  no body
    protected virtual void ResetParams();
    // 0x060001FB  slot 65535  RVA 0x020AF6B8
    protected void .ctor();
    // 0x060001FC  slot 65535  RVA 0x020AF784
    private object <Init>b__53_0();
    // 0x1700004A
    public T Main { get; set; }
    // 0x1700004B
    public T Turbulence { get; set; }
    // 0x1700004C
    public T Frequency { get; set; }
    // 0x1700004D
    public T MainDirection { get; set; }
    // 0x1700004E
    public T DirectionAngleX { get; set; }
    // 0x1700004F
    public T DirectionAngleY { get; set; }
    // 0x17000050
    public TProcessor AreaSize { get; set; }
    // 0x17000051
    public FieldType AreaRadius { get; set; }
    // 0x17000052
    public ReturnType DirectionType { get; set; }
    // 0x17000053
    public FieldType OnlyForGrass { get; set; }
    // 0x17000054
    public ReturnType Status { get; set; }
  }
}

namespace MagicaCloth
{
  // token 0x02000034
  public interface MagicaAvatarAccess
  {
    // 0x040000D2
    MagicaCloth.MagicaAvatar owner;
    // 0x060001FD  slot 65535  RVA 0x02962D50
    protected MagicaCloth.MagicaAvatarRuntime get_Runtime();
    // 0x060001FE  slot 65535  RVA 0x02962D7C
    public void SetParent(MagicaCloth.MagicaAvatar avatar);
    // 0x060001FF  slot 5  no body
    public virtual void Create();
    // 0x06000200  slot 6  no body
    public virtual void Dispose();
    // 0x06000201  slot 7  no body
    public virtual void Active();
    // 0x06000202  slot 8  no body
    public virtual void Inactive();
    // 0x06000203  slot 65535  RVA 0x02962D84
    protected void .ctor();
    // 0x17000055
    public T Runtime { get; set; }
  }
}

namespace MagicaCloth
{
  // token 0x02000035
  public class MagicaAvatarParts : MagicaCloth.BaseComponent
  {
    // 0x040000D3
    MagicaCloth.MagicaAvatar parentAvatar;
    // 0x040000D4
    System.Collections.Generic.Dictionary<string, UnityEngine.Transform> boneDict;
    // 0x040000D5
    System.Collections.Generic.List<MagicaCloth.CoreComponent> magicaComponentList;
    // 0x06000204  slot 4  RVA 0x02962D8C
    public virtual MagicaCloth.ComponentType GetComponentType();
    // 0x06000205  slot 65535  RVA 0x02962D94
    public MagicaCloth.MagicaAvatar get_ParentAvatar();
    // 0x06000206  slot 65535  RVA 0x02962D9C
    public void set_ParentAvatar(MagicaCloth.MagicaAvatar value);
    // 0x06000207  slot 65535  RVA 0x02962DA4
    public bool get_HasParent();
    // 0x06000208  slot 65535  RVA 0x02962E10
    public int get_PartsId();
    // 0x06000209  slot 65535  RVA 0x02962E18
    private void OnDestroy();
    // 0x0600020A  slot 65535  RVA 0x02962E1C
    public void Dispose();
    // 0x0600020B  slot 65535  RVA 0x02962EB8
    public System.Collections.Generic.List<UnityEngine.Transform> CheckOverlappingTransform();
    // 0x0600020C  slot 65535  RVA 0x029630D8
    public System.Collections.Generic.Dictionary<string, UnityEngine.Transform> GetBoneDict();
    // 0x0600020D  slot 65535  RVA 0x029632F0
    public System.Collections.Generic.List<MagicaCloth.CoreComponent> GetMagicaComponentList();
    // 0x0600020E  slot 5  RVA 0x029633A0
    public virtual sealed int GetVersion();
    // 0x0600020F  slot 6  RVA 0x029633A8
    public virtual sealed void CreateVerifyData();
    // 0x06000210  slot 7  RVA 0x029633E8
    public virtual sealed Error VerifyData();
    // 0x06000211  slot 8  RVA 0x02963458
    public virtual sealed string GetInformation();
    // 0x06000212  slot 65535  RVA 0x02963A28
    public void .ctor();
    // 0x17000056
    public T ParentAvatar { get; set; }
    // 0x17000057
    public T HasParent { get; set; }
    // 0x17000058
    public T PartsId { get; set; }
  }
}

  // token 0x02000037
  private sealed class <>c__DisplayClass20_0
  {
    // 0x040000DA
    int partsId;
    // 0x06000224  slot 65535  RVA 0x020B742C
    public void .ctor();
    // 0x06000225  slot 65535  RVA 0x020B7434
    internal bool <RemoveAvatarParts>b__0(MagicaCloth.MagicaAvatarParts p);
  }

namespace MagicaCloth
{
  // token 0x02000036
  public class MagicaAvatarRuntime : MagicaCloth.MagicaAvatarAccess
  {
    // 0x040000D6
    System.Collections.Generic.Dictionary<string, UnityEngine.Transform> boneDict;
    // 0x040000D7
    System.Collections.Generic.Dictionary<UnityEngine.Transform, int> boneReferenceDict;
    // 0x040000D8
    System.Collections.Generic.List<MagicaCloth.MagicaAvatarParts> avatarPartsList;
    // 0x040000D9
    System.Collections.Generic.List<MagicaCloth.ColliderComponent> colliderList;
    // 0x06000213  slot 5  RVA 0x02963AA0
    public virtual void Create();
    // 0x06000214  slot 6  RVA 0x02963D44
    public virtual void Dispose();
    // 0x06000215  slot 7  RVA 0x02963D48
    public virtual void Active();
    // 0x06000216  slot 8  RVA 0x02963D4C
    public virtual void Inactive();
    // 0x06000217  slot 65535  RVA 0x02962A10
    public int get_AvatarPartsCount();
    // 0x06000218  slot 65535  RVA 0x02962A5C
    public MagicaCloth.MagicaAvatarParts GetAvatarParts(int index);
    // 0x06000219  slot 65535  RVA 0x02963AC4
    private void CreateBoneDict();
    // 0x0600021A  slot 65535  RVA 0x02963CB0
    private void CreateColliderList();
    // 0x0600021B  slot 65535  RVA 0x02962AD0
    public int GetColliderCount();
    // 0x0600021C  slot 65535  RVA 0x029620C8
    public System.Collections.Generic.List<UnityEngine.Transform> CheckOverlappingTransform();
    // 0x0600021D  slot 65535  RVA 0x02960854
    public int AddAvatarParts(MagicaCloth.MagicaAvatarParts parts);
    // 0x0600021E  slot 65535  RVA 0x02963D50
    private void AddBone(UnityEngine.Transform root, UnityEngine.Transform croot, UnityEngine.Transform bone);
    // 0x0600021F  slot 65535  RVA 0x02964080
    private void ReplaceSkinMeshRenderer(UnityEngine.SkinnedMeshRenderer skinRenderer, System.Collections.Generic.Dictionary<UnityEngine.Transform, UnityEngine.Transform> boneReplaceDict);
    // 0x06000220  slot 65535  RVA 0x029641B0
    private void ReplaceMagicaComponent(MagicaCloth.CoreComponent comp, System.Collections.Generic.Dictionary<UnityEngine.Transform, UnityEngine.Transform> boneReplaceDict);
    // 0x06000221  slot 65535  RVA 0x0296157C
    public void RemoveAvatarParts(MagicaCloth.MagicaAvatarParts parts);
    // 0x06000222  slot 65535  RVA 0x02961400
    public void RemoveAvatarParts(int partsId);
    // 0x06000223  slot 65535  RVA 0x02962C18
    public void .ctor();
    // 0x17000059
    public T AvatarPartsCount { get; set; }
  }
}

  // token 0x02000039
  public sealed enum ConnectionMode
  {
    // 0x040000DF
    int value__;
    // 0x040000E0
    ConnectionMode Line;
    // 0x040000E1
    ConnectionMode MeshAutomatic;
    // 0x040000E2
    ConnectionMode MeshSequentialLoop;
    // 0x040000E3
    ConnectionMode MeshSequentialNoLoop;
  }

namespace MagicaCloth
{
  // token 0x02000038
  public class BoneClothTarget
  {
    // 0x040000DB
    System.Collections.Generic.List<UnityEngine.Transform> rootList;
    // 0x040000DC
    ConnectionMode connection;
    // 0x040000DD
    float sameSurfaceAngle;
    // 0x040000DE
    int[] parentIndexList;
    // 0x06000226  slot 4  RVA 0x027806D8
    public virtual sealed int GetDataHash();
    // 0x06000227  slot 65535  RVA 0x02780724
    public int get_RootCount();
    // 0x06000228  slot 65535  RVA 0x02780770
    public UnityEngine.Transform GetRoot(int index);
    // 0x06000229  slot 65535  RVA 0x027807FC
    public int GetRootIndex(UnityEngine.Transform root);
    // 0x0600022A  slot 65535  RVA 0x02780860
    public void AddParentTransform();
    // 0x0600022B  slot 65535  RVA 0x02780CCC
    public void RemoveParentTransform();
    // 0x0600022C  slot 65535  RVA 0x02780DBC
    public void ResetFuturePredictionParentTransform();
    // 0x0600022D  slot 65535  RVA 0x02780E84
    public void ChangeUnityPhysicsCount(bool sw);
    // 0x0600022E  slot 65535  RVA 0x02780F60
    public ConnectionMode get_Connection();
    // 0x0600022F  slot 65535  RVA 0x02780F68
    public void set_Connection(ConnectionMode value);
    // 0x06000230  slot 65535  RVA 0x02780F70
    public float get_SameSurfaceAngle();
    // 0x06000231  slot 65535  RVA 0x02780F78
    public bool get_IsMeshConnection();
    // 0x06000232  slot 6  no body
    public virtual sealed void ReplaceBone(System.Collections.Generic.Dictionary<T, UnityEngine.Transform> boneReplaceDict);
    // 0x06000233  slot 5  RVA 0x02780F9C
    public virtual sealed System.Collections.Generic.HashSet<UnityEngine.Transform> GetUsedBones();
    // 0x06000234  slot 65535  RVA 0x02781014
    public void .ctor();
    // 0x1700005A
    public T RootCount { get; set; }
    // 0x1700005B
    public T Connection { get; set; }
    // 0x1700005C
    public T SameSurfaceAngle { get; set; }
    // 0x1700005D
    public T IsMeshConnection { get; set; }
  }
}

  // token 0x0200003B
  private class RestoreDistanceWork
  {
    // 0x04000118
    uint vertexPair;
    // 0x04000119
    float dist;
    // 0x06000262  slot 65535  RVA 0x020B2D90
    public void .ctor();
  }

  // token 0x0200003C
  private class PenetrationBone
  {
    // 0x0400011A
    UnityEngine.Transform bone;
    // 0x0400011B
    UnityEngine.Transform childBone;
    // 0x06000263  slot 65535  RVA 0x020B2D80
    public void .ctor();
  }

  // token 0x0200003D
  private class PenetrationWork
  {
    // 0x0400011C
    UnityEngine.Transform bone;
    // 0x0400011D
    UnityEngine.Transform childBone;
    // 0x0400011E
    int boneIndex;
    // 0x0400011F
    float distance;
    // 0x04000120
    float weight;
    // 0x06000264  slot 65535  RVA 0x020B2D88
    public void .ctor();
  }

  // token 0x0200003E
  private class VertexInfo
  {
    // 0x04000121
    int vertexIndex;
    // 0x04000122
    int parentVertexIndex;
    // 0x04000123
    System.Collections.Generic.List<int> childVertexList;
    // 0x04000124
    VertexInfo parentInfo;
    // 0x04000125
    System.Collections.Generic.List<VertexInfo> childInfoList;
    // 0x06000265  slot 65535  RVA 0x020B2D98
    public void .ctor();
  }

  // token 0x0200003F
  private sealed class <>c
  {
    // 0x04000126
    <>c <>9;
    // 0x04000127
    System.Comparison<RestoreDistanceWork> <>9__108_0;
    // 0x04000128
    System.Comparison<RestoreDistanceWork> <>9__108_1;
    // 0x04000129
    System.Comparison<PenetrationData> <>9__108_2;
    // 0x06000266  slot 65535  RVA 0x020B282C
    private static void .cctor();
    // 0x06000267  slot 65535  RVA 0x020B288C
    public void .ctor();
    // 0x06000268  slot 65535  RVA 0x020B2894
    internal int <CreateConstraintData>b__108_0(RestoreDistanceWork a, RestoreDistanceWork b);
    // 0x06000269  slot 65535  RVA 0x020B28C4
    internal int <CreateConstraintData>b__108_1(RestoreDistanceWork a, RestoreDistanceWork b);
    // 0x0600026A  slot 65535  RVA 0x020B28F4
    internal int <CreateConstraintData>b__108_2(PenetrationData a, PenetrationData b);
  }

  // token 0x02000040
  private sealed class <>c__DisplayClass110_0
  {
    // 0x0400012A
    System.Collections.Generic.List<float> meshVertexDepthList;
    // 0x0600026B  slot 65535  RVA 0x020B290C
    public void .ctor();
    // 0x0600026C  slot 65535  RVA 0x020B2914
    internal int <SortTetra>b__0(int a, int b);
  }

  // token 0x02000041
  private sealed class <>c__DisplayClass111_0
  {
    // 0x0400012B
    System.Collections.Generic.List<float> meshVertexDepthList;
    // 0x0600026D  slot 65535  RVA 0x020B29DC
    public void .ctor();
    // 0x0600026E  slot 65535  RVA 0x020B29E4
    internal int <CheckTetraDirection>b__0(ulong a, ulong b);
  }

  // token 0x02000042
  private sealed class <>c__DisplayClass114_0
  {
    // 0x0400012C
    System.Collections.Generic.List<float> depthList;
    // 0x0400012D
    System.Collections.Generic.List<float> nearFixedDistList;
    // 0x0600026F  slot 65535  RVA 0x020B2BD8
    public void .ctor();
    // 0x06000270  slot 65535  RVA 0x020B2BE0
    internal int <GetUseParentVertexList>b__0(int a, int b);
  }

namespace MagicaCloth
{
  // token 0x0200003A
  public class ClothData : MagicaCloth.ShareDataObject
  {
    // 0x040000E4
    int DATA_VERSION;
    // 0x040000E5
    uint VertexFlag_End;
    // 0x040000E6
    uint VertexFlag_TriangleRotation;
    // 0x040000E7
    Algorithm triangleBendAlgorithm;
    // 0x040000E8
    Algorithm restoreRotationAlgorithm;
    // 0x040000E9
    Algorithm clampRotationAlgorithm;
    // 0x040000EA
    System.Collections.Generic.List<int> useVertexList;
    // 0x040000EB
    System.Collections.Generic.List<int> selectionData;
    // 0x040000EC
    uint maxLevel;
    // 0x040000ED
    System.Collections.Generic.List<uint> vertexFlagLevelList;
    // 0x040000EE
    System.Collections.Generic.List<float> vertexDepthList;
    // 0x040000EF
    System.Collections.Generic.List<int> rootList;
    // 0x040000F0
    System.Collections.Generic.List<int> parentList;
    // 0x040000F1
    RestoreDistanceData[] structDistanceDataList;
    // 0x040000F2
    MagicaCloth.ReferenceDataIndex[] structDistanceReferenceList;
    // 0x040000F3
    RestoreDistanceData[] bendDistanceDataList;
    // 0x040000F4
    MagicaCloth.ReferenceDataIndex[] bendDistanceReferenceList;
    // 0x040000F5
    RestoreDistanceData[] nearDistanceDataList;
    // 0x040000F6
    MagicaCloth.ReferenceDataIndex[] nearDistanceReferenceList;
    // 0x040000F7
    ClampDistanceData[] rootDistanceDataList;
    // 0x040000F8
    MagicaCloth.ReferenceDataIndex[] rootDistanceReferenceList;
    // 0x040000F9
    ClampDistance2Data[] clampDistance2DataList;
    // 0x040000FA
    ClampDistance2RootInfo[] clampDistance2RootInfoList;
    // 0x040000FB
    RotationData[] restoreRotationDataList;
    // 0x040000FC
    MagicaCloth.ReferenceDataIndex[] restoreRotationReferenceList;
    // 0x040000FD
    ClampRotationData[] clampRotationDataList;
    // 0x040000FE
    ClampRotationRootInfo[] clampRotationRootInfoList;
    // 0x040000FF
    RotationData[] compositeRotationDataList;
    // 0x04000100
    RootInfo[] compositeRotationRootInfoList;
    // 0x04000101
    TwistData[] twistDataList;
    // 0x04000102
    MagicaCloth.ReferenceDataIndex[] twistReferenceList;
    // 0x04000103
    AdjustRotationData[] adjustRotationDataList;
    // 0x04000104
    TriangleBendData[] triangleBendDataList;
    // 0x04000105
    MagicaCloth.ReferenceDataIndex[] triangleBendReferenceList;
    // 0x04000106
    int triangleBendWriteBufferCount;
    // 0x04000107
    VolumeData[] volumeDataList;
    // 0x04000108
    MagicaCloth.ReferenceDataIndex[] volumeReferenceList;
    // 0x04000109
    int volumeWriteBufferCount;
    // 0x0400010A
    LineRotationData[] lineRotationDataList;
    // 0x0400010B
    LineRotationRootInfo[] lineRotationRootInfoList;
    // 0x0400010C
    TriangleRotationData[] triangleRotationDataList;
    // 0x0400010D
    int[] triangleRotationIndexList;
    // 0x0400010E
    EdgeCollisionData[] edgeCollisionDataList;
    // 0x0400010F
    MagicaCloth.ReferenceDataIndex[] edgeCollisionReferenceList;
    // 0x04000110
    int edgeCollisionWriteBufferCount;
    // 0x04000111
    PenetrationData[] penetrationDataList;
    // 0x04000112
    MagicaCloth.ReferenceDataIndex[] penetrationReferenceList;
    // 0x04000113
    Unity.Mathematics.float3[] penetrationDirectionDataList;
    // 0x04000114
    PenetrationMode penetrationMode;
    // 0x04000115
    BaseSkinningData[] baseSkinningDataList;
    // 0x04000116
    Unity.Mathematics.float4x4[] baseSkinningBindPoseList;
    // 0x04000117
    UnityEngine.Vector3 initScale;
    // 0x06000235  slot 9  RVA 0x0278458C
    public virtual int GetDataHash();
    // 0x06000236  slot 65535  RVA 0x02784A74
    public int get_VertexUseCount();
    // 0x06000237  slot 65535  RVA 0x02784AC0
    public int get_StructDistanceConstraintCount();
    // 0x06000238  slot 65535  RVA 0x02784AD8
    public int get_BendDistanceConstraintCount();
    // 0x06000239  slot 65535  RVA 0x02784AF0
    public int get_NearDistanceConstraintCount();
    // 0x0600023A  slot 65535  RVA 0x02784B08
    public int get_ClampDistanceConstraintCount();
    // 0x0600023B  slot 65535  RVA 0x02784B20
    public int get_ClampDistance2ConstraintCount();
    // 0x0600023C  slot 65535  RVA 0x02784B38
    public int get_RestoreRotationConstraintCount();
    // 0x0600023D  slot 65535  RVA 0x02784B50
    public int get_ClampRotationConstraintDataCount();
    // 0x0600023E  slot 65535  RVA 0x02784BE0
    public int get_ClampRotationConstraintRootCount();
    // 0x0600023F  slot 65535  RVA 0x02784B68
    public int get_AdjustRotationConstraintCount();
    // 0x06000240  slot 65535  RVA 0x02784BF8
    public int get_CompositeRotationCount();
    // 0x06000241  slot 65535  RVA 0x02784BC8
    public int get_TwistConstraintCount();
    // 0x06000242  slot 65535  RVA 0x02784B80
    public int get_TriangleBendConstraintCount();
    // 0x06000243  slot 65535  RVA 0x02784C10
    public int get_EdgeCollisionConstraintCount();
    // 0x06000244  slot 65535  RVA 0x02784B98
    public int get_VolumeConstraintCount();
    // 0x06000245  slot 65535  RVA 0x02784BB0
    public int get_LineRotationWorkerCount();
    // 0x06000246  slot 65535  RVA 0x02784C28
    public int get_TriangleRotationWorkerCount();
    // 0x06000247  slot 65535  RVA 0x02784C40
    public int get_PenetrationCount();
    // 0x06000248  slot 65535  RVA 0x02784C70
    public int get_BaseSkinningCount();
    // 0x06000249  slot 65535  RVA 0x02784C88
    public int GetClampRotationCount();
    // 0x0600024A  slot 65535  RVA 0x02784CB8
    public int GetRestoreRotationCount();
    // 0x0600024B  slot 65535  RVA 0x02784CE8
    public bool IsInvalidVertex(int vindex);
    // 0x0600024C  slot 65535  RVA 0x02784D64
    public bool IsFixedVertex(int vindex);
    // 0x0600024D  slot 65535  RVA 0x02784DE0
    public bool IsMoveVertex(int vindex);
    // 0x0600024E  slot 65535  RVA 0x02784E5C
    public bool IsExtendVertex(int vindex);
    // 0x0600024F  slot 65535  RVA 0x02784ED8
    public bool IsLastLevel(int vindex);
    // 0x06000250  slot 65535  RVA 0x02784EE0
    public bool IsFlag(int vindex, uint flag);
    // 0x06000251  slot 65535  RVA 0x02784F60
    public void SetFlag(int vindex, uint flag);
    // 0x06000252  slot 65535  RVA 0x02784FFC
    public int GetLevel(int vindex);
    // 0x06000253  slot 10  RVA 0x02785070
    public virtual int GetVersion();
    // 0x06000254  slot 11  RVA 0x02785078
    public virtual Error VerifyData();
    // 0x06000255  slot 65535  RVA 0x02785168
    public void CreateData(MagicaCloth.PhysicsTeam team, MagicaCloth.ClothParams clothParams, MagicaCloth.PhysicsTeamData teamData, MagicaCloth.MeshData meshData, MagicaCloth.IEditorMesh editMesh, System.Collections.Generic.List<int> selData, System.Action<System.Collections.Generic.List<int>, System.Collections.Generic.List<int>, System.Collections.Generic.List<UnityEngine.Vector3>, System.Collections.Generic.List<UnityEngine.Vector3>, System.Collections.Generic.List<UnityEngine.Vector3>, System.Collections.Generic.List<int>, System.Collections.Generic.List<int>> extensionAction);
    // 0x06000256  slot 65535  RVA 0x027854CC
    private void CreateVertexData(int vertexCount, System.Collections.Generic.List<int> lineList, System.Collections.Generic.List<int> triangleList);
    // 0x06000257  slot 65535  RVA 0x02785C0C
    private void CreateConstraintData(MagicaCloth.PhysicsTeam team, MagicaCloth.ClothParams clothParams, MagicaCloth.PhysicsTeamData teamData, int vertexCount, System.Collections.Generic.List<UnityEngine.Vector3> wposList, System.Collections.Generic.List<UnityEngine.Vector3> wnorList, System.Collections.Generic.List<UnityEngine.Vector3> wtanList, System.Collections.Generic.List<int> lineList, System.Collections.Generic.List<int> triangleList);
    // 0x06000258  slot 65535  RVA 0x0278DC3C
    private void RegistTriangleBend(int v0, int v1, int v2, int v3, System.Collections.Generic.List<UnityEngine.Vector3> wposList, MagicaCloth.ClothParams clothParams, System.Collections.Generic.List<TriangleBendData> triangleBendData);
    // 0x06000259  slot 65535  RVA 0x0278E4A0
    private System.Collections.Generic.List<int> SortTetra(int v0, int v1, int v2, int v3, System.Collections.Generic.List<float> meshVertexDepthList);
    // 0x0600025A  slot 65535  RVA 0x0278E640
    private System.Collections.Generic.List<int> CheckTetraDirection(int v0, int v1, int v2, int v3, System.Collections.Generic.HashSet<ulong> trianglePackSet, System.Collections.Generic.List<float> meshVertexDepthList);
    // 0x0600025B  slot 65535  RVA 0x0278E2E4
    private bool CalcTriangleBendRestAngle(UnityEngine.Vector3 p0, UnityEngine.Vector3 p1, UnityEngine.Vector3 p2, UnityEngine.Vector3 p3, float restAngle);
    // 0x0600025C  slot 65535  RVA 0x0278D344
    private System.Collections.Generic.List<float> GetMeshVertexDepthList(int vertexCount, System.Collections.Generic.List<float> depthList);
    // 0x0600025D  slot 65535  RVA 0x0278C4F8
    private System.Collections.Generic.List<int> GetUseParentVertexList(int vertexCount, System.Collections.Generic.List<System.Collections.Generic.HashSet<int>> vlink, System.Collections.Generic.List<UnityEngine.Vector3> wposList, System.Collections.Generic.List<float> depthList);
    // 0x0600025E  slot 65535  RVA 0x0278D1FC
    private System.Collections.Generic.List<int> GetUseRootVertexList(System.Collections.Generic.List<int> parentVertexList);
    // 0x0600025F  slot 65535  RVA 0x0278DA20
    private System.Collections.Generic.List<VertexInfo> GetUseVertexInfoList(System.Collections.Generic.List<int> parentVertexList);
    // 0x06000260  slot 65535  RVA 0x0278D480
    private System.Collections.Generic.List<System.Collections.Generic.List<int>> GetUseRootLineList(System.Collections.Generic.List<int> parentVertexList);
    // 0x06000261  slot 65535  RVA 0x0278EB0C
    public void .ctor();
    // 0x1700005E
    public T VertexUseCount { get; set; }
    // 0x1700005F
    public T StructDistanceConstraintCount { get; set; }
    // 0x17000060
    public T BendDistanceConstraintCount { get; set; }
    // 0x17000061
    public T NearDistanceConstraintCount { get; set; }
    // 0x17000062
    public T ClampDistanceConstraintCount { get; set; }
    // 0x17000063
    public T ClampDistance2ConstraintCount { get; set; }
    // 0x17000064
    public T RestoreRotationConstraintCount { get; set; }
    // 0x17000065
    public T ClampRotationConstraintDataCount { get; set; }
    // 0x17000066
    public T ClampRotationConstraintRootCount { get; set; }
    // 0x17000067
    public T AdjustRotationConstraintCount { get; set; }
    // 0x17000068
    public T CompositeRotationCount { get; set; }
    // 0x17000069
    public TProcessor TwistConstraintCount { get; set; }
    // 0x1700006A
    public ArrayType TriangleBendConstraintCount { get; set; }
    // 0x1700006B
    public FieldType EdgeCollisionConstraintCount { get; set; }
    // 0x1700006C
    public ReturnType VolumeConstraintCount { get; set; }
    // 0x1700006D
    public ReturnType LineRotationWorkerCount { get; set; }
    // 0x1700006E
    public FieldType TriangleRotationWorkerCount { get; set; }
    // 0x1700006F
    public FieldType PenetrationCount { get; set; }
    // 0x17000070
    public FieldType BaseSkinningCount { get; set; }
  }
}

  // token 0x02000044
  public sealed enum Algorithm
  {
    // 0x0400018A
    int value__;
    // 0x0400018B
    Algorithm Algorithm_1;
    // 0x0400018C
    Algorithm Algorithm_2;
  }

  // token 0x02000045
  public sealed enum TeleportMode
  {
    // 0x0400018D
    int value__;
    // 0x0400018E
    TeleportMode Reset;
    // 0x0400018F
    TeleportMode Keep;
  }

  // token 0x02000046
  public sealed enum AdjustMode
  {
    // 0x04000190
    int value__;
    // 0x04000191
    AdjustMode Fixed;
    // 0x04000192
    AdjustMode XYMove;
    // 0x04000193
    AdjustMode XZMove;
    // 0x04000194
    AdjustMode YZMove;
  }

  // token 0x02000047
  public sealed enum PenetrationMode
  {
    // 0x04000195
    int value__;
    // 0x04000196
    PenetrationMode SurfacePenetration;
    // 0x04000197
    PenetrationMode ColliderPenetration;
  }

  // token 0x02000048
  public sealed enum PenetrationAxis
  {
    // 0x04000198
    int value__;
    // 0x04000199
    PenetrationAxis X;
    // 0x0400019A
    PenetrationAxis Y;
    // 0x0400019B
    PenetrationAxis Z;
    // 0x0400019C
    PenetrationAxis InverseX;
    // 0x0400019D
    PenetrationAxis InverseY;
    // 0x0400019E
    PenetrationAxis InverseZ;
  }

  // token 0x02000049
  public sealed enum ParamType
  {
    // 0x0400019F
    int value__;
    // 0x040001A0
    ParamType Radius;
    // 0x040001A1
    ParamType Mass;
    // 0x040001A2
    ParamType Gravity;
    // 0x040001A3
    ParamType Drag;
    // 0x040001A4
    ParamType MaxVelocity;
    // 0x040001A5
    ParamType WorldInfluence;
    // 0x040001A6
    ParamType ClampDistance;
    // 0x040001A7
    ParamType ClampPosition;
    // 0x040001A8
    ParamType ClampRotation;
    // 0x040001A9
    ParamType RestoreDistance;
    // 0x040001AA
    ParamType RestoreRotation;
    // 0x040001AB
    ParamType Spring;
    // 0x040001AC
    ParamType AdjustRotation;
    // 0x040001AD
    ParamType AirLine;
    // 0x040001AE
    ParamType TriangleBend;
    // 0x040001AF
    ParamType Volume;
    // 0x040001B0
    ParamType ColliderCollision;
    // 0x040001B1
    ParamType RotationInterpolation;
    // 0x040001B2
    ParamType DistanceDisable;
    // 0x040001B3
    ParamType ExternalForce;
    // 0x040001B4
    ParamType Penetration;
    // 0x040001B5
    ParamType Algorithm;
    // 0x040001B6
    ParamType BaseSkinning;
    // 0x040001B7
    ParamType Max;
  }

namespace MagicaCloth
{
  // token 0x02000043
  public class ClothParams
  {
    // 0x0400012E
    Algorithm algorithm;
    // 0x0400012F
    MagicaCloth.BezierParam radius;
    // 0x04000130
    MagicaCloth.BezierParam mass;
    // 0x04000131
    bool useGravity;
    // 0x04000132
    MagicaCloth.BezierParam gravity;
    // 0x04000133
    UnityEngine.Vector3 gravityDirection;
    // 0x04000134
    bool useDrag;
    // 0x04000135
    MagicaCloth.BezierParam drag;
    // 0x04000136
    bool useMaxVelocity;
    // 0x04000137
    MagicaCloth.BezierParam maxVelocity;
    // 0x04000138
    UnityEngine.Transform influenceTarget;
    // 0x04000139
    float maxMoveSpeed;
    // 0x0400013A
    float maxRotationSpeed;
    // 0x0400013B
    MagicaCloth.BezierParam worldMoveInfluence;
    // 0x0400013C
    MagicaCloth.BezierParam worldRotationInfluence;
    // 0x0400013D
    float massInfluence;
    // 0x0400013E
    MagicaCloth.BezierParam depthInfluence;
    // 0x0400013F
    float windInfluence;
    // 0x04000140
    float windRandomScale;
    // 0x04000141
    float windSynchronization;
    // 0x04000142
    bool useDistanceDisable;
    // 0x04000143
    UnityEngine.Transform disableReferenceObject;
    // 0x04000144
    float disableDistance;
    // 0x04000145
    float disableFadeDistance;
    // 0x04000146
    bool useResetTeleport;
    // 0x04000147
    float teleportDistance;
    // 0x04000148
    float teleportRotation;
    // 0x04000149
    TeleportMode teleportMode;
    // 0x0400014A
    float resetStabilizationTime;
    // 0x0400014B
    bool useClampDistanceRatio;
    // 0x0400014C
    float clampDistanceMinRatio;
    // 0x0400014D
    float clampDistanceMaxRatio;
    // 0x0400014E
    float clampDistanceVelocityInfluence;
    // 0x0400014F
    bool useClampPositionLength;
    // 0x04000150
    MagicaCloth.BezierParam clampPositionLength;
    // 0x04000151
    float clampPositionRatioX;
    // 0x04000152
    float clampPositionRatioY;
    // 0x04000153
    float clampPositionRatioZ;
    // 0x04000154
    float clampPositionVelocityInfluence;
    // 0x04000155
    bool useClampRotation;
    // 0x04000156
    MagicaCloth.BezierParam clampRotationAngle;
    // 0x04000157
    MagicaCloth.BezierParam clampRotationAngle2;
    // 0x04000158
    float clampRotationVelocityLimit;
    // 0x04000159
    float clampRotationVelocityInfluence;
    // 0x0400015A
    float restoreDistanceVelocityInfluence;
    // 0x0400015B
    MagicaCloth.BezierParam structDistanceStiffness;
    // 0x0400015C
    bool useBendDistance;
    // 0x0400015D
    int bendDistanceMaxCount;
    // 0x0400015E
    MagicaCloth.BezierParam bendDistanceStiffness;
    // 0x0400015F
    bool useNearDistance;
    // 0x04000160
    int nearDistanceMaxCount;
    // 0x04000161
    float nearDistanceMaxDepth;
    // 0x04000162
    MagicaCloth.BezierParam nearDistanceLength;
    // 0x04000163
    MagicaCloth.BezierParam nearDistanceStiffness;
    // 0x04000164
    bool useRestoreRotation;
    // 0x04000165
    MagicaCloth.BezierParam restoreRotation;
    // 0x04000166
    MagicaCloth.BezierParam restoreRotation2;
    // 0x04000167
    float restoreRotationVelocityInfluence;
    // 0x04000168
    float restoreRotationVelocityInfluence2;
    // 0x04000169
    bool useSpring;
    // 0x0400016A
    float springPower;
    // 0x0400016B
    float springRadius;
    // 0x0400016C
    float springScaleX;
    // 0x0400016D
    float springScaleY;
    // 0x0400016E
    float springScaleZ;
    // 0x0400016F
    float springIntensity;
    // 0x04000170
    MagicaCloth.BezierParam springDirectionAtten;
    // 0x04000171
    MagicaCloth.BezierParam springDistanceAtten;
    // 0x04000172
    AdjustMode adjustMode;
    // 0x04000173
    float adjustRotationPower;
    // 0x04000174
    bool useTriangleBend;
    // 0x04000175
    MagicaCloth.BezierParam triangleBend;
    // 0x04000176
    MagicaCloth.BezierParam triangleBend2;
    // 0x04000177
    bool useTwistCorrection;
    // 0x04000178
    float twistRecoveryPower;
    // 0x04000179
    bool useVolume;
    // 0x0400017A
    float maxVolumeLength;
    // 0x0400017B
    MagicaCloth.BezierParam volumeStretchStiffness;
    // 0x0400017C
    MagicaCloth.BezierParam volumeShearStiffness;
    // 0x0400017D
    bool useCollision;
    // 0x0400017E
    float friction;
    // 0x0400017F
    float staticFriction;
    // 0x04000180
    bool usePenetration;
    // 0x04000181
    PenetrationMode penetrationMode;
    // 0x04000182
    PenetrationAxis penetrationAxis;
    // 0x04000183
    float penetrationMaxDepth;
    // 0x04000184
    MagicaCloth.BezierParam penetrationConnectDistance;
    // 0x04000185
    MagicaCloth.BezierParam penetrationDistance;
    // 0x04000186
    MagicaCloth.BezierParam penetrationRadius;
    // 0x04000187
    bool useLineAvarageRotation;
    // 0x04000188
    bool useFixedNonRotation;
    // 0x04000189
    System.Collections.Generic.HashSet<ParamType> changeSet;
    // 0x06000271  slot 65535  RVA 0x02952DC4
    public void SetChangeParam(ParamType ptype);
    // 0x06000272  slot 65535  RVA 0x02952E28
    public bool ChangedParam(ParamType ptype);
    // 0x06000273  slot 65535  RVA 0x02952E8C
    public void ClearChangeParam();
    // 0x06000274  slot 65535  RVA 0x02952EE0
    public int GetParamHash(MagicaCloth.BaseCloth cloth, ParamType ptype);
    // 0x06000275  slot 65535  RVA 0x029536F8
    public Algorithm get_AlgorithmType();
    // 0x06000276  slot 65535  RVA 0x02953700
    public void set_AlgorithmType(Algorithm value);
    // 0x06000277  slot 65535  RVA 0x02953708
    public void SetRadius(float sval, float eval);
    // 0x06000278  slot 65535  RVA 0x02953730
    public float GetRadius(float depth);
    // 0x06000279  slot 65535  RVA 0x0295374C
    public MagicaCloth.BezierParam GetRadius();
    // 0x0600027A  slot 65535  RVA 0x02953754
    public void SetMass(float sval, float eval, bool useEval, float cval, bool useCval);
    // 0x0600027B  slot 65535  RVA 0x02953778
    public MagicaCloth.BezierParam GetMass();
    // 0x0600027C  slot 65535  RVA 0x02953780
    public void SetGravity(bool sw, float sval, float eval);
    // 0x0600027D  slot 65535  RVA 0x029537B4
    public bool get_UseGravity();
    // 0x0600027E  slot 65535  RVA 0x029537BC
    public MagicaCloth.BezierParam GetGravity();
    // 0x0600027F  slot 65535  RVA 0x0295382C
    public UnityEngine.Vector3 get_GravityDirection();
    // 0x06000280  slot 65535  RVA 0x02953838
    public void set_GravityDirection(UnityEngine.Vector3 value);
    // 0x06000281  slot 65535  RVA 0x02953844
    public void SetDrag(bool sw, float sval, float eval);
    // 0x06000282  slot 65535  RVA 0x02953878
    public bool get_UseDrag();
    // 0x06000283  slot 65535  RVA 0x02953880
    public MagicaCloth.BezierParam GetDrag();
    // 0x06000284  slot 65535  RVA 0x029538F0
    public void SetMaxVelocity(bool sw, float sval, float eval);
    // 0x06000285  slot 65535  RVA 0x02953924
    public bool get_UseMaxVelocity();
    // 0x06000286  slot 65535  RVA 0x0295392C
    public MagicaCloth.BezierParam GetMaxVelocity();
    // 0x06000287  slot 65535  RVA 0x029539A0
    public void SetExternalForce(float massInfluence, float windInfluence, float windRandomScale, float windSynchronization);
    // 0x06000288  slot 65535  RVA 0x029539B0
    public float get_MassInfluence();
    // 0x06000289  slot 65535  RVA 0x029539B8
    public void set_MassInfluence(float value);
    // 0x0600028A  slot 65535  RVA 0x029539C0
    public MagicaCloth.BezierParam GetDepthInfluence();
    // 0x0600028B  slot 65535  RVA 0x029539C8
    public float get_WindInfluence();
    // 0x0600028C  slot 65535  RVA 0x029539D0
    public void set_WindInfluence(float value);
    // 0x0600028D  slot 65535  RVA 0x029539D8
    public float get_WindRandomScale();
    // 0x0600028E  slot 65535  RVA 0x029539E0
    public void set_WindRandomScale(float value);
    // 0x0600028F  slot 65535  RVA 0x029539E8
    public float get_WindSynchronization();
    // 0x06000290  slot 65535  RVA 0x029539F0
    public void set_WindSynchronization(float value);
    // 0x06000291  slot 65535  RVA 0x029539F8
    public void SetWorldInfluence(float maxspeed, float moveval, float rotval);
    // 0x06000292  slot 65535  RVA 0x02953A68
    public MagicaCloth.BezierParam GetWorldMoveInfluence();
    // 0x06000293  slot 65535  RVA 0x02953A70
    public MagicaCloth.BezierParam GetWorldRotationInfluence();
    // 0x06000294  slot 65535  RVA 0x02953A78
    public UnityEngine.Transform GetInfluenceTarget();
    // 0x06000295  slot 65535  RVA 0x02953A80
    public void SetInfluenceTarget(UnityEngine.Transform t);
    // 0x06000296  slot 65535  RVA 0x02953A88
    public float get_MaxMoveSpeed();
    // 0x06000297  slot 65535  RVA 0x02953A90
    public void set_MaxMoveSpeed(float value);
    // 0x06000298  slot 65535  RVA 0x02953A98
    public float get_MaxRotationSpeed();
    // 0x06000299  slot 65535  RVA 0x02953AA0
    public void set_MaxRotationSpeed(float value);
    // 0x0600029A  slot 65535  RVA 0x02953AA8
    public void SetTeleport(bool sw, float distance, float rotation, TeleportMode mode);
    // 0x0600029B  slot 65535  RVA 0x02953ABC
    public bool get_UseResetTeleport();
    // 0x0600029C  slot 65535  RVA 0x02953AC4
    public void set_UseResetTeleport(bool value);
    // 0x0600029D  slot 65535  RVA 0x02953AD0
    public float get_TeleportDistance();
    // 0x0600029E  slot 65535  RVA 0x02953AD8
    public void set_TeleportDistance(float value);
    // 0x0600029F  slot 65535  RVA 0x02953AE0
    public float get_TeleportRotation();
    // 0x060002A0  slot 65535  RVA 0x02953AE8
    public void set_TeleportRotation(float value);
    // 0x060002A1  slot 65535  RVA 0x02953AF0
    public TeleportMode get_TeleportResetMode();
    // 0x060002A2  slot 65535  RVA 0x02953AF8
    public void set_TeleportResetMode(TeleportMode value);
    // 0x060002A3  slot 65535  RVA 0x02953B00
    public float get_ResetStabilizationTime();
    // 0x060002A4  slot 65535  RVA 0x02953B08
    public void set_ResetStabilizationTime(float value);
    // 0x060002A5  slot 65535  RVA 0x02953B10
    public void SetDistanceDisable(bool sw, float distance, float fadeDistance, UnityEngine.Transform referenceObject);
    // 0x060002A6  slot 65535  RVA 0x02953B24
    public bool get_UseDistanceDisable();
    // 0x060002A7  slot 65535  RVA 0x02953B2C
    public void set_UseDistanceDisable(bool value);
    // 0x060002A8  slot 65535  RVA 0x02953B38
    public UnityEngine.Transform get_DisableReferenceObject();
    // 0x060002A9  slot 65535  RVA 0x02953B40
    public void set_DisableReferenceObject(UnityEngine.Transform value);
    // 0x060002AA  slot 65535  RVA 0x02953B48
    public float get_DisableDistance();
    // 0x060002AB  slot 65535  RVA 0x02953B50
    public void set_DisableDistance(float value);
    // 0x060002AC  slot 65535  RVA 0x02953B58
    public float get_DisableFadeDistance();
    // 0x060002AD  slot 65535  RVA 0x02953B60
    public void set_DisableFadeDistance(float value);
    // 0x060002AE  slot 65535  RVA 0x02953B68
    public void SetClampDistanceRatio(bool sw, float minval, float maxval, float influence);
    // 0x060002AF  slot 65535  RVA 0x02953B7C
    public bool get_UseClampDistanceRatio();
    // 0x060002B0  slot 65535  RVA 0x02953B84
    public float get_ClampDistanceMinRatio();
    // 0x060002B1  slot 65535  RVA 0x02953B9C
    public float get_ClampDistanceMaxRatio();
    // 0x060002B2  slot 65535  RVA 0x02953BB4
    public float get_ClampDistanceVelocityInfluence();
    // 0x060002B3  slot 65535  RVA 0x02953BCC
    public void SetClampPositionLength(bool sw, float sval, float eval, float ratioX, float ratioY, float ratioZ, float influence);
    // 0x060002B4  slot 65535  RVA 0x02953C38
    public bool get_UseClampPositionLength();
    // 0x060002B5  slot 65535  RVA 0x02953C40
    public UnityEngine.Vector3 get_ClampPositionAxisRatio();
    // 0x060002B6  slot 65535  RVA 0x02953C4C
    public MagicaCloth.BezierParam GetClampPositionLength();
    // 0x060002B7  slot 65535  RVA 0x02953C54
    public float get_ClampPositionVelocityInfluence();
    // 0x060002B8  slot 65535  RVA 0x02953C6C
    public void SetClampRotationAngle(bool sw, float sval, float eval, float influence);
    // 0x060002B9  slot 65535  RVA 0x02953CF4
    public bool get_UseClampRotation();
    // 0x060002BA  slot 65535  RVA 0x02953CFC
    public MagicaCloth.BezierParam GetClampRotationAngle(Algorithm algo);
    // 0x060002BB  slot 65535  RVA 0x02953D14
    public float get_ClampRotationVelocityInfluence();
    // 0x060002BC  slot 65535  RVA 0x02953D2C
    public float GetClampRotationVelocityLimit(Algorithm algo);
    // 0x060002BD  slot 65535  RVA 0x02953D54
    public void SetRestoreDistance(float influence, float structStiffness);
    // 0x060002BE  slot 65535  RVA 0x02953D88
    public float get_RestoreDistanceVelocityInfluence();
    // 0x060002BF  slot 65535  RVA 0x02953D90
    public MagicaCloth.BezierParam GetStructDistanceStiffness();
    // 0x060002C0  slot 65535  RVA 0x02953D98
    public bool get_UseBendDistance();
    // 0x060002C1  slot 65535  RVA 0x02953DA0
    public int get_BendDistanceMaxCount();
    // 0x060002C2  slot 65535  RVA 0x02953DA8
    public MagicaCloth.BezierParam GetBendDistanceStiffness();
    // 0x060002C3  slot 65535  RVA 0x02953DB0
    public bool get_UseNearDistance();
    // 0x060002C4  slot 65535  RVA 0x02953DB8
    public int get_NearDistanceMaxCount();
    // 0x060002C5  slot 65535  RVA 0x02953DC0
    public float get_NearDistanceMaxDepth();
    // 0x060002C6  slot 65535  RVA 0x02953DC8
    public MagicaCloth.BezierParam GetNearDistanceLength();
    // 0x060002C7  slot 65535  RVA 0x02953DD0
    public MagicaCloth.BezierParam GetNearDistanceStiffness();
    // 0x060002C8  slot 65535  RVA 0x02953DD8
    public void SetRestoreRotation(bool sw, float sval, float eval, float influence);
    // 0x060002C9  slot 65535  RVA 0x02953E64
    public bool get_UseRestoreRotation();
    // 0x060002CA  slot 65535  RVA 0x02953E6C
    public MagicaCloth.BezierParam GetRestoreRotationPower(Algorithm algo);
    // 0x060002CB  slot 65535  RVA 0x02953E84
    public float GetRestoreRotationVelocityInfluence(Algorithm algo);
    // 0x060002CC  slot 65535  RVA 0x02953E9C
    public void SetSpring(bool sw, float power, float r, float sclx, float scly, float sclz, float intensity);
    // 0x060002CD  slot 65535  RVA 0x02953EC0
    public void SetSpringDirectionAtten(float sval, float eval, float cval);
    // 0x060002CE  slot 65535  RVA 0x02953EE4
    public void SetSpringDistanceAtten(float sval, float eval, float cval);
    // 0x060002CF  slot 65535  RVA 0x02953F08
    public bool get_UseSpring();
    // 0x060002D0  slot 65535  RVA 0x02953F10
    public float GetSpringPower();
    // 0x060002D1  slot 65535  RVA 0x02953F28
    public float get_SpringRadius();
    // 0x060002D2  slot 65535  RVA 0x02953F30
    public UnityEngine.Vector3 get_SpringRadiusScale();
    // 0x060002D3  slot 65535  RVA 0x02953F40
    public float get_SpringIntensity();
    // 0x060002D4  slot 65535  RVA 0x02953F48
    public float GetSpringDirectionAtten(float ratio);
    // 0x060002D5  slot 65535  RVA 0x02953F64
    public float GetSpringDistanceAtten(float ratio);
    // 0x060002D6  slot 65535  RVA 0x02953F80
    public void SetAdjustRotation(AdjustMode amode, float power);
    // 0x060002D7  slot 65535  RVA 0x02953F8C
    public AdjustMode get_AdjustRotationMode();
    // 0x060002D8  slot 65535  RVA 0x02953F94
    public UnityEngine.Vector3 get_AdjustRotationVector();
    // 0x060002D9  slot 65535  RVA 0x02953FC8
    public void SetTriangleBend(bool sw, float sval, float eval);
    // 0x060002DA  slot 65535  RVA 0x0295403C
    public bool get_UseTriangleBend();
    // 0x060002DB  slot 65535  RVA 0x02954044
    public MagicaCloth.BezierParam GetTriangleBendStiffness(Algorithm algo);
    // 0x060002DC  slot 65535  RVA 0x0295405C
    internal bool GetUseTwistCorrection(Algorithm algo);
    // 0x060002DD  slot 65535  RVA 0x0295407C
    internal float get_TwistRecoveryPower();
    // 0x060002DE  slot 65535  RVA 0x02954084
    public void SetVolume(bool sw, float maxLength, float stiffness, float shear);
    // 0x060002DF  slot 65535  RVA 0x029540FC
    public bool get_UseVolume();
    // 0x060002E0  slot 65535  RVA 0x02954104
    public float GetMaxVolumeLength();
    // 0x060002E1  slot 65535  RVA 0x0295411C
    public MagicaCloth.BezierParam GetVolumeStretchStiffness();
    // 0x060002E2  slot 65535  RVA 0x02954124
    public MagicaCloth.BezierParam GetVolumeShearStiffness();
    // 0x060002E3  slot 65535  RVA 0x0295412C
    public void SetCollision(bool sw, float dynamicFriction, float staticFriction);
    // 0x060002E4  slot 65535  RVA 0x02954140
    public bool get_UseCollision();
    // 0x060002E5  slot 65535  RVA 0x02954148
    public float get_DynamicFriction();
    // 0x060002E6  slot 65535  RVA 0x02954150
    public float get_StaticFriction();
    // 0x060002E7  slot 65535  RVA 0x02954158
    public bool get_UsePenetration();
    // 0x060002E8  slot 65535  RVA 0x02954160
    public void set_UsePenetration(bool value);
    // 0x060002E9  slot 65535  RVA 0x0295416C
    public PenetrationMode GetPenetrationMode();
    // 0x060002EA  slot 65535  RVA 0x02954174
    public PenetrationAxis GetPenetrationAxis();
    // 0x060002EB  slot 65535  RVA 0x0295417C
    public float get_PenetrationMaxDepth();
    // 0x060002EC  slot 65535  RVA 0x02954184
    public MagicaCloth.BezierParam GetPenetrationConnectDistance();
    // 0x060002ED  slot 65535  RVA 0x0295418C
    public MagicaCloth.BezierParam GetPenetrationRadius();
    // 0x060002EE  slot 65535  RVA 0x02954194
    public MagicaCloth.BezierParam GetPenetrationDistance();
    // 0x060002EF  slot 65535  RVA 0x0295419C
    public bool get_UseLineAvarageRotation();
    // 0x060002F0  slot 65535  RVA 0x029541A4
    public bool get_UseFixedNonRotation();
    // 0x060002F1  slot 65535  RVA 0x029541AC
    public void ConvertToLatestAlgorithmParameter();
    // 0x060002F2  slot 65535  RVA 0x02954218
    public void .ctor();
    // 0x17000071
    public T AlgorithmType { get; set; }
    // 0x17000072
    public TProcessor UseGravity { get; set; }
    // 0x17000073
    public FieldType GravityDirection { get; set; }
    // 0x17000074
    public FieldType UseDrag { get; set; }
    // 0x17000075
    public FieldType UseMaxVelocity { get; set; }
    // 0x17000076
    public ReturnType MassInfluence { get; set; }
    // 0x17000077
    public T WindInfluence { get; set; }
    // 0x17000078
    public FieldType WindRandomScale { get; set; }
    // 0x17000079
    public FieldType WindSynchronization { get; set; }
    // 0x1700007A
    public T MaxMoveSpeed { get; set; }
    // 0x1700007B
    public T MaxRotationSpeed { get; set; }
    // 0x1700007C
    public T UseResetTeleport { get; set; }
    // 0x1700007D
    public T TeleportDistance { get; set; }
    // 0x1700007E
    public T TeleportRotation { get; set; }
    // 0x1700007F
    public T TeleportResetMode { get; set; }
    // 0x17000080
    public T ResetStabilizationTime { get; set; }
    // 0x17000081
    public T UseDistanceDisable { get; set; }
    // 0x17000082
    public T DisableReferenceObject { get; set; }
    // 0x17000083
    public T DisableDistance { get; set; }
    // 0x17000084
    public T DisableFadeDistance { get; set; }
    // 0x17000085
    public T UseClampDistanceRatio { get; set; }
    // 0x17000086
    public T ClampDistanceMinRatio { get; set; }
    // 0x17000087
    public T ClampDistanceMaxRatio { get; set; }
    // 0x17000088
    public T ClampDistanceVelocityInfluence { get; set; }
    // 0x17000089
    public T UseClampPositionLength { get; set; }
    // 0x1700008A
    public T ClampPositionAxisRatio { get; set; }
    // 0x1700008B
    public T ClampPositionVelocityInfluence { get; set; }
    // 0x1700008C
    public T UseClampRotation { get; set; }
    // 0x1700008D
    public T ClampRotationVelocityInfluence { get; set; }
    // 0x1700008E
    public T RestoreDistanceVelocityInfluence { get; set; }
    // 0x1700008F
    public T UseBendDistance { get; set; }
    // 0x17000090
    public T BendDistanceMaxCount { get; set; }
    // 0x17000091
    public T UseNearDistance { get; set; }
    // 0x17000092
    public T NearDistanceMaxCount { get; set; }
    // 0x17000093
    public T NearDistanceMaxDepth { get; set; }
    // 0x17000094
    public T UseRestoreRotation { get; set; }
    // 0x17000095
    public T UseSpring { get; set; }
    // 0x17000096
    public T SpringRadius { get; set; }
    // 0x17000097
    public T SpringRadiusScale { get; set; }
    // 0x17000098
    public T SpringIntensity { get; set; }
    // 0x17000099
    public T AdjustRotationMode { get; set; }
    // 0x1700009A
    public T AdjustRotationVector { get; set; }
    // 0x1700009B
    public T UseTriangleBend { get; set; }
    // 0x1700009C
    public TStateMachine TwistRecoveryPower { get; set; }
    // 0x1700009D
    public TStateMachine UseVolume { get; set; }
    // 0x1700009E
    public T UseCollision { get; set; }
    // 0x1700009F
    public T DynamicFriction { get; set; }
    // 0x170000A0
    public TStateMachine StaticFriction { get; set; }
    // 0x170000A1
    public TStateMachine UsePenetration { get; set; }
    // 0x170000A2
    public T PenetrationMaxDepth { get; set; }
    // 0x170000A3
    public K UseLineAvarageRotation { get; set; }
    // 0x170000A4
    public K UseFixedNonRotation { get; set; }
  }
}

  // token 0x0200004B
  private sealed class <>c__DisplayClass3_0
  {
    // 0x040001BB
    MagicaCloth.ClothData clothData;
    // 0x040001BC
    System.Func<int, uint> funcUserFlag;
    // 0x040001BD
    MagicaCloth.ClothParams param;
    // 0x060002FE  slot 65535  RVA 0x020B2E58
    public void .ctor();
    // 0x060002FF  slot 65535  RVA 0x020B2E60
    internal uint <ClothInit>b__0(int i);
    // 0x06000300  slot 65535  RVA 0x020B2F40
    internal float <ClothInit>b__1(int i);
    // 0x06000301  slot 65535  RVA 0x020B2FBC
    internal Unity.Mathematics.float3 <ClothInit>b__2(int i);
  }

namespace MagicaCloth
{
  // token 0x0200004A
  public class ClothSetup
  {
    // 0x040001B8
    bool calcHalfFrame;
    // 0x040001B9
    int teamBoneIndex;
    // 0x040001BA
    float distanceBlendRatio;
    // 0x060002F3  slot 65535  RVA 0x029548B8
    public void ClothInit(MagicaCloth.PhysicsTeam team, MagicaCloth.MeshData meshData, MagicaCloth.ClothData clothData, MagicaCloth.ClothParams param, System.Func<int, uint> funcUserFlag);
    // 0x060002F4  slot 65535  RVA 0x02956760
    public void ClothDispose(MagicaCloth.PhysicsTeam team);
    // 0x060002F5  slot 65535  RVA 0x02956804
    public void ClothActive(MagicaCloth.PhysicsTeam team, MagicaCloth.ClothParams param, MagicaCloth.ClothData clothData);
    // 0x060002F6  slot 65535  RVA 0x0295693C
    public void ClothInactive(MagicaCloth.PhysicsTeam team);
    // 0x060002F7  slot 65535  no body
    internal void ReplaceBone(MagicaCloth.PhysicsTeam team, MagicaCloth.ClothParams param, System.Collections.Generic.Dictionary<T, UnityEngine.Transform> boneReplaceDict);
    // 0x060002F8  slot 65535  RVA 0x02956A3C
    internal System.Collections.Generic.HashSet<UnityEngine.Transform> GetUsedBones(MagicaCloth.PhysicsTeam team, MagicaCloth.ClothParams param);
    // 0x060002F9  slot 65535  RVA 0x02956ADC
    public void ChangeUseUnityPhysics(bool sw);
    // 0x060002FA  slot 65535  RVA 0x02956B54
    public float get_DistanceBlendRatio();
    // 0x060002FB  slot 65535  RVA 0x02956B5C
    public void set_DistanceBlendRatio(float value);
    // 0x060002FC  slot 65535  RVA 0x02956B64
    public void ChangeData(MagicaCloth.PhysicsTeam team, MagicaCloth.ClothParams param, MagicaCloth.ClothData clothData);
    // 0x060002FD  slot 65535  RVA 0x02957768
    public void .ctor();
    // 0x170000A5
    public T DistanceBlendRatio { get; set; }
  }
}

namespace MagicaCloth
{
  // token 0x0200004C
  public class MagicaBoneCloth : MagicaCloth.BaseCloth
  {
    // 0x040001BE
    int DATA_VERSION;
    // 0x040001BF
    int ERR_DATA_VERSION;
    // 0x040001C0
    MagicaCloth.MeshData meshData;
    // 0x040001C1
    int meshDataHash;
    // 0x040001C2
    int meshDataVersion;
    // 0x040001C3
    MagicaCloth.BoneClothTarget clothTarget;
    // 0x040001C4
    System.Collections.Generic.List<UnityEngine.Transform> useTransformList;
    // 0x040001C5
    System.Collections.Generic.List<UnityEngine.Vector3> useTransformPositionList;
    // 0x040001C6
    System.Collections.Generic.List<UnityEngine.Quaternion> useTransformRotationList;
    // 0x040001C7
    System.Collections.Generic.List<UnityEngine.Vector3> useTransformScaleList;
    // 0x040001C8
    bool refreshComp;
    // 0x06000302  slot 4  RVA 0x02964214
    public virtual MagicaCloth.ComponentType GetComponentType();
    // 0x06000303  slot 19  RVA 0x0296421C
    public virtual int GetDataHash();
    // 0x06000304  slot 65535  RVA 0x0296434C
    public MagicaCloth.BoneClothTarget get_ClothTarget();
    // 0x06000305  slot 65535  RVA 0x02964354
    public MagicaCloth.MeshData get_MeshData();
    // 0x06000306  slot 49  RVA 0x0296435C
    protected virtual void Reset();
    // 0x06000307  slot 50  RVA 0x029645F0
    protected virtual void OnValidate();
    // 0x06000308  slot 51  RVA 0x029645F8
    protected virtual void ClothInit();
    // 0x06000309  slot 54  RVA 0x02964630
    protected virtual void ClothDispose();
    // 0x0600030A  slot 52  RVA 0x02964668
    protected virtual void ClothActive();
    // 0x0600030B  slot 55  RVA 0x02964670
    protected virtual uint UserFlag(int index);
    // 0x0600030C  slot 56  RVA 0x029646A8
    protected virtual UnityEngine.Transform UserTransform(int index);
    // 0x0600030D  slot 57  RVA 0x0296475C
    protected virtual Unity.Mathematics.float3 UserTransformLocalPosition(int vindex);
    // 0x0600030E  slot 58  RVA 0x02964818
    protected virtual Unity.Mathematics.quaternion UserTransformLocalRotation(int vindex);
    // 0x0600030F  slot 60  RVA 0x029648D0
    public virtual MagicaCloth.BaseMeshDeformer GetDeformer();
    // 0x06000310  slot 61  RVA 0x029648D8
    protected virtual MagicaCloth.MeshData GetMeshData();
    // 0x06000311  slot 62  RVA 0x029648E0
    protected virtual void WorkerInit();
    // 0x06000312  slot 59  RVA 0x029648E4
    public virtual bool IsRequiresDeformer();
    // 0x06000313  slot 63  RVA 0x029648EC
    protected virtual void SetDeformerUseVertex(bool sw, MagicaCloth.BaseMeshDeformer deformer);
    // 0x06000314  slot 31  RVA 0x029648F0
    protected virtual void ChangeUseUnityPhysics(bool sw);
    // 0x06000315  slot 35  RVA 0x02964948
    protected virtual void OnChangeCalculation();
    // 0x06000316  slot 65535  RVA 0x02964A58
    public System.Collections.Generic.List<UnityEngine.Transform> GetTransformList();
    // 0x06000317  slot 65535  RVA 0x029646AC
    private UnityEngine.Transform GetUseTransform(int index);
    // 0x06000318  slot 65535  RVA 0x02964D3C
    private int get_UseTransformCount();
    // 0x06000319  slot 65535  RVA 0x02964D88
    public System.Collections.Generic.List<System.Collections.Generic.List<System.Collections.Generic.List<UnityEngine.Transform>>> GetTransformGrid(int maxLevel);
    // 0x0600031A  slot 36  RVA 0x029651A8
    public virtual int GetVersion();
    // 0x0600031B  slot 37  RVA 0x029651B0
    public virtual int GetErrorVersion();
    // 0x0600031C  slot 39  RVA 0x029651B8
    public virtual void CreateVerifyData();
    // 0x0600031D  slot 38  RVA 0x029651F8
    public virtual Error VerifyData();
    // 0x0600031E  slot 40  RVA 0x02965488
    public virtual string GetInformation();
    // 0x0600031F  slot 42  no body
    public virtual void ReplaceBone(System.Collections.Generic.Dictionary<T, UnityEngine.Transform> boneReplaceDict);
    // 0x06000320  slot 43  RVA 0x02966454
    public virtual System.Collections.Generic.HashSet<UnityEngine.Transform> GetUsedBones();
    // 0x06000321  slot 44  RVA 0x029664E8
    public virtual int GetEditorPositionNormalTangent(System.Collections.Generic.List<UnityEngine.Vector3> wposList, System.Collections.Generic.List<UnityEngine.Vector3> wnorList, System.Collections.Generic.List<UnityEngine.Vector3> wtanList);
    // 0x06000322  slot 45  RVA 0x0296676C
    public virtual System.Collections.Generic.List<int> GetEditorTriangleList();
    // 0x06000323  slot 46  RVA 0x02966864
    public virtual System.Collections.Generic.List<int> GetEditorLineList();
    // 0x06000324  slot 47  RVA 0x0296695C
    public virtual System.Collections.Generic.List<int> GetSelectionList();
    // 0x06000325  slot 48  RVA 0x02966A34
    public virtual System.Collections.Generic.List<int> GetUseList();
    // 0x06000326  slot 32  RVA 0x02966A3C
    public virtual System.Collections.Generic.List<MagicaCloth.ShareDataObject> GetAllShareDataObject();
    // 0x06000327  slot 33  RVA 0x02966AA8
    public virtual MagicaCloth.ShareDataObject DuplicateShareDataObject(MagicaCloth.ShareDataObject source);
    // 0x06000328  slot 65535  RVA 0x02964384
    private void ResetParams();
    // 0x06000329  slot 65535  RVA 0x02966B9C
    public void .ctor();
    // 0x170000A6
    public T ClothTarget { get; set; }
    // 0x170000A7
    public T MeshData { get; set; }
    // 0x170000A8
    public ReturnType UseTransformCount { get; set; }
  }
}

namespace MagicaCloth
{
  // token 0x0200004D
  public class MagicaBoneSpring : MagicaCloth.BaseCloth
  {
    // 0x040001C9
    int DATA_VERSION;
    // 0x040001CA
    int ERR_DATA_VERSION;
    // 0x040001CB
    MagicaCloth.MeshData meshData;
    // 0x040001CC
    int meshDataHash;
    // 0x040001CD
    int meshDataVersion;
    // 0x040001CE
    MagicaCloth.BoneClothTarget clothTarget;
    // 0x040001CF
    System.Collections.Generic.List<UnityEngine.Transform> useTransformList;
    // 0x040001D0
    System.Collections.Generic.List<UnityEngine.Vector3> useTransformPositionList;
    // 0x040001D1
    System.Collections.Generic.List<UnityEngine.Quaternion> useTransformRotationList;
    // 0x040001D2
    System.Collections.Generic.List<UnityEngine.Vector3> useTransformScaleList;
    // 0x0600032A  slot 4  RVA 0x02723FA8
    public virtual MagicaCloth.ComponentType GetComponentType();
    // 0x0600032B  slot 19  RVA 0x02723FB0
    public virtual int GetDataHash();
    // 0x0600032C  slot 65535  RVA 0x027240E0
    public MagicaCloth.BoneClothTarget get_ClothTarget();
    // 0x0600032D  slot 65535  RVA 0x027240E8
    public MagicaCloth.MeshData get_MeshData();
    // 0x0600032E  slot 49  RVA 0x027240F0
    protected virtual void Reset();
    // 0x0600032F  slot 50  RVA 0x027243C4
    protected virtual void OnValidate();
    // 0x06000330  slot 51  RVA 0x027243CC
    protected virtual void ClothInit();
    // 0x06000331  slot 54  RVA 0x02724480
    protected virtual void ClothDispose();
    // 0x06000332  slot 52  RVA 0x027244B8
    protected virtual void ClothActive();
    // 0x06000333  slot 55  RVA 0x027244C0
    protected virtual uint UserFlag(int index);
    // 0x06000334  slot 56  RVA 0x027244F8
    protected virtual UnityEngine.Transform UserTransform(int index);
    // 0x06000335  slot 57  RVA 0x027245AC
    protected virtual Unity.Mathematics.float3 UserTransformLocalPosition(int vindex);
    // 0x06000336  slot 58  RVA 0x02724668
    protected virtual Unity.Mathematics.quaternion UserTransformLocalRotation(int vindex);
    // 0x06000337  slot 59  RVA 0x02724720
    public virtual bool IsRequiresDeformer();
    // 0x06000338  slot 60  RVA 0x02724728
    public virtual MagicaCloth.BaseMeshDeformer GetDeformer();
    // 0x06000339  slot 61  RVA 0x02724730
    protected virtual MagicaCloth.MeshData GetMeshData();
    // 0x0600033A  slot 62  RVA 0x02724738
    protected virtual void WorkerInit();
    // 0x0600033B  slot 63  RVA 0x0272473C
    protected virtual void SetDeformerUseVertex(bool sw, MagicaCloth.BaseMeshDeformer deformer);
    // 0x0600033C  slot 31  RVA 0x02724740
    protected virtual void ChangeUseUnityPhysics(bool sw);
    // 0x0600033D  slot 35  RVA 0x02724798
    protected virtual void OnChangeCalculation();
    // 0x0600033E  slot 65535  RVA 0x027248F8
    public System.Collections.Generic.List<UnityEngine.Transform> GetTransformList();
    // 0x0600033F  slot 65535  RVA 0x027244FC
    private UnityEngine.Transform GetUseTransform(int index);
    // 0x06000340  slot 65535  RVA 0x02724A34
    private int get_UseTransformCount();
    // 0x06000341  slot 36  RVA 0x02724A80
    public virtual int GetVersion();
    // 0x06000342  slot 37  RVA 0x02724A88
    public virtual int GetErrorVersion();
    // 0x06000343  slot 39  RVA 0x02724A90
    public virtual void CreateVerifyData();
    // 0x06000344  slot 38  RVA 0x02724AD0
    public virtual Error VerifyData();
    // 0x06000345  slot 40  RVA 0x02724D8C
    public virtual string GetInformation();
    // 0x06000346  slot 42  no body
    public virtual void ReplaceBone(System.Collections.Generic.Dictionary<T, UnityEngine.Transform> boneReplaceDict);
    // 0x06000347  slot 43  RVA 0x02725588
    public virtual System.Collections.Generic.HashSet<UnityEngine.Transform> GetUsedBones();
    // 0x06000348  slot 44  RVA 0x0272561C
    public virtual int GetEditorPositionNormalTangent(System.Collections.Generic.List<UnityEngine.Vector3> wposList, System.Collections.Generic.List<UnityEngine.Vector3> wnorList, System.Collections.Generic.List<UnityEngine.Vector3> wtanList);
    // 0x06000349  slot 45  RVA 0x027258A0
    public virtual System.Collections.Generic.List<int> GetEditorTriangleList();
    // 0x0600034A  slot 46  RVA 0x02725998
    public virtual System.Collections.Generic.List<int> GetEditorLineList();
    // 0x0600034B  slot 47  RVA 0x02725A90
    public virtual System.Collections.Generic.List<int> GetSelectionList();
    // 0x0600034C  slot 48  RVA 0x02725B68
    public virtual System.Collections.Generic.List<int> GetUseList();
    // 0x0600034D  slot 32  RVA 0x02725D58
    public virtual System.Collections.Generic.List<MagicaCloth.ShareDataObject> GetAllShareDataObject();
    // 0x0600034E  slot 33  RVA 0x02725DC4
    public virtual MagicaCloth.ShareDataObject DuplicateShareDataObject(MagicaCloth.ShareDataObject source);
    // 0x0600034F  slot 65535  RVA 0x02724118
    private void ResetParams();
    // 0x06000350  slot 65535  RVA 0x02725EB8
    public void .ctor();
    // 0x170000A9
    public T ClothTarget { get; set; }
    // 0x170000AA
    public T MeshData { get; set; }
    // 0x170000AB
    public ReturnType UseTransformCount { get; set; }
  }
}

namespace MagicaCloth
{
  // token 0x0200004E
  public class MagicaMeshCloth : MagicaCloth.BaseCloth
  {
    // 0x040001D3
    int DATA_VERSION;
    // 0x040001D4
    int ERR_DATA_VERSION;
    // 0x040001D5
    MagicaCloth.MagicaVirtualDeformer virtualDeformer;
    // 0x040001D6
    int virtualDeformerHash;
    // 0x040001D7
    int virtualDeformerVersion;
    // 0x06000351  slot 4  RVA 0x02726CC8
    public virtual MagicaCloth.ComponentType GetComponentType();
    // 0x06000352  slot 19  RVA 0x02726CD0
    public virtual int GetDataHash();
    // 0x06000353  slot 65535  RVA 0x02726D1C
    public MagicaCloth.VirtualMeshDeformer get_Deformer();
    // 0x06000354  slot 49  RVA 0x02726DD4
    protected virtual void Reset();
    // 0x06000355  slot 50  RVA 0x027270AC
    protected virtual void OnValidate();
    // 0x06000356  slot 24  RVA 0x027270B4
    protected virtual void OnInit();
    // 0x06000357  slot 27  RVA 0x027270BC
    protected virtual void OnActive();
    // 0x06000358  slot 28  RVA 0x027270C4
    protected virtual void OnInactive();
    // 0x06000359  slot 25  RVA 0x027270CC
    protected virtual void OnDispose();
    // 0x0600035A  slot 55  RVA 0x027270D4
    protected virtual uint UserFlag(int index);
    // 0x0600035B  slot 56  RVA 0x027270DC
    protected virtual UnityEngine.Transform UserTransform(int index);
    // 0x0600035C  slot 57  RVA 0x027270E4
    protected virtual Unity.Mathematics.float3 UserTransformLocalPosition(int vindex);
    // 0x0600035D  slot 58  RVA 0x027270F4
    protected virtual Unity.Mathematics.quaternion UserTransformLocalRotation(int vindex);
    // 0x0600035E  slot 59  RVA 0x02727144
    public virtual bool IsRequiresDeformer();
    // 0x0600035F  slot 60  RVA 0x0272714C
    public virtual MagicaCloth.BaseMeshDeformer GetDeformer();
    // 0x06000360  slot 61  RVA 0x02727150
    protected virtual MagicaCloth.MeshData GetMeshData();
    // 0x06000361  slot 62  RVA 0x02727174
    protected virtual void WorkerInit();
    // 0x06000362  slot 63  RVA 0x0272731C
    protected virtual void SetDeformerUseVertex(bool sw, MagicaCloth.BaseMeshDeformer deformer);
    // 0x06000363  slot 31  RVA 0x02727434
    protected virtual void ChangeUseUnityPhysics(bool sw);
    // 0x06000364  slot 36  RVA 0x0272747C
    public virtual int GetVersion();
    // 0x06000365  slot 37  RVA 0x02727484
    public virtual int GetErrorVersion();
    // 0x06000366  slot 39  RVA 0x0272748C
    public virtual void CreateVerifyData();
    // 0x06000367  slot 38  RVA 0x027274CC
    public virtual Error VerifyData();
    // 0x06000368  slot 40  RVA 0x027275EC
    public virtual string GetInformation();
    // 0x06000369  slot 65535  RVA 0x02728398
    public bool IsValidPointSelect();
    // 0x0600036A  slot 44  RVA 0x027284A4
    public virtual int GetEditorPositionNormalTangent(System.Collections.Generic.List<UnityEngine.Vector3> wposList, System.Collections.Generic.List<UnityEngine.Vector3> wnorList, System.Collections.Generic.List<UnityEngine.Vector3> wtanList);
    // 0x0600036B  slot 45  RVA 0x027284F4
    public virtual System.Collections.Generic.List<int> GetEditorTriangleList();
    // 0x0600036C  slot 46  RVA 0x0272851C
    public virtual System.Collections.Generic.List<int> GetEditorLineList();
    // 0x0600036D  slot 47  RVA 0x02728544
    public virtual System.Collections.Generic.List<int> GetSelectionList();
    // 0x0600036E  slot 48  RVA 0x0272869C
    public virtual System.Collections.Generic.List<int> GetUseList();
    // 0x0600036F  slot 32  RVA 0x02728884
    public virtual System.Collections.Generic.List<MagicaCloth.ShareDataObject> GetAllShareDataObject();
    // 0x06000370  slot 33  RVA 0x02728918
    public virtual MagicaCloth.ShareDataObject DuplicateShareDataObject(MagicaCloth.ShareDataObject source);
    // 0x06000371  slot 65535  RVA 0x02726DFC
    private void ResetParams();
    // 0x06000372  slot 65535  RVA 0x02728A7C
    public void .ctor();
    // 0x170000AC
    public T Deformer { get; set; }
  }
}

  // token 0x02000050
  public sealed enum Axis
  {
    // 0x040001E2
    int value__;
    // 0x040001E3
    Axis X;
    // 0x040001E4
    Axis Y;
    // 0x040001E5
    Axis Z;
    // 0x040001E6
    Axis InverseX;
    // 0x040001E7
    Axis InverseY;
    // 0x040001E8
    Axis InverseZ;
  }

namespace MagicaCloth
{
  // token 0x0200004F
  public class MagicaMeshSpring : MagicaCloth.BaseCloth
  {
    // 0x040001D8
    int DATA_VERSION;
    // 0x040001D9
    int ERR_DATA_VERSION;
    // 0x040001DA
    MagicaCloth.MagicaVirtualDeformer virtualDeformer;
    // 0x040001DB
    int virtualDeformerHash;
    // 0x040001DC
    int virtualDeformerVersion;
    // 0x040001DD
    UnityEngine.Transform centerTransform;
    // 0x040001DE
    Axis directionAxis;
    // 0x040001DF
    MagicaCloth.SpringData springData;
    // 0x040001E0
    int springDataHash;
    // 0x040001E1
    int springDataVersion;
    // 0x06000373  slot 4  RVA 0x02728A84
    public virtual MagicaCloth.ComponentType GetComponentType();
    // 0x06000374  slot 19  RVA 0x02728A8C
    public virtual int GetDataHash();
    // 0x06000375  slot 65535  RVA 0x02728B18
    public MagicaCloth.VirtualMeshDeformer get_Deformer();
    // 0x06000376  slot 65535  RVA 0x02728BB0
    public MagicaCloth.SpringData get_SpringData();
    // 0x06000377  slot 65535  RVA 0x02728BB8
    public int get_UseVertexCount();
    // 0x06000378  slot 65535  RVA 0x02728C4C
    public UnityEngine.Transform get_CenterTransform();
    // 0x06000379  slot 65535  RVA 0x02728C54
    public void set_CenterTransform(UnityEngine.Transform value);
    // 0x0600037A  slot 65535  RVA 0x02728C5C
    public Axis get_DirectionAxis();
    // 0x0600037B  slot 65535  RVA 0x02728C64
    public void set_DirectionAxis(Axis value);
    // 0x0600037C  slot 65535  RVA 0x02728C6C
    public UnityEngine.Vector3 get_CenterTransformDirection();
    // 0x0600037D  slot 65535  RVA 0x02728DBC
    public DeformerData GetDeformerData();
    // 0x0600037E  slot 49  RVA 0x02728DD8
    protected virtual void Reset();
    // 0x0600037F  slot 50  RVA 0x027290E8
    protected virtual void OnValidate();
    // 0x06000380  slot 51  RVA 0x027290F0
    protected virtual void ClothInit();
    // 0x06000381  slot 52  RVA 0x027292AC
    protected virtual void ClothActive();
    // 0x06000382  slot 55  RVA 0x027292B4
    protected virtual uint UserFlag(int index);
    // 0x06000383  slot 56  RVA 0x027292BC
    protected virtual UnityEngine.Transform UserTransform(int index);
    // 0x06000384  slot 57  RVA 0x027292C4
    protected virtual Unity.Mathematics.float3 UserTransformLocalPosition(int vindex);
    // 0x06000385  slot 58  RVA 0x027292EC
    protected virtual Unity.Mathematics.quaternion UserTransformLocalRotation(int vindex);
    // 0x06000386  slot 59  RVA 0x02729314
    public virtual bool IsRequiresDeformer();
    // 0x06000387  slot 60  RVA 0x0272931C
    public virtual MagicaCloth.BaseMeshDeformer GetDeformer();
    // 0x06000388  slot 61  RVA 0x027293B0
    protected virtual MagicaCloth.MeshData GetMeshData();
    // 0x06000389  slot 62  RVA 0x027293B8
    protected virtual void WorkerInit();
    // 0x0600038A  slot 63  RVA 0x02729544
    protected virtual void SetDeformerUseVertex(bool sw, MagicaCloth.BaseMeshDeformer deformer);
    // 0x0600038B  slot 31  RVA 0x02729604
    protected virtual void ChangeUseUnityPhysics(bool sw);
    // 0x0600038C  slot 35  RVA 0x0272964C
    protected virtual void OnChangeCalculation();
    // 0x0600038D  slot 36  RVA 0x027296FC
    public virtual int GetVersion();
    // 0x0600038E  slot 37  RVA 0x02729704
    public virtual int GetErrorVersion();
    // 0x0600038F  slot 39  RVA 0x0272970C
    public virtual void CreateVerifyData();
    // 0x06000390  slot 38  RVA 0x02729764
    public virtual Error VerifyData();
    // 0x06000391  slot 40  RVA 0x02729904
    public virtual string GetInformation();
    // 0x06000392  slot 65535  RVA 0x02729E3C
    public void VerifyDeformer();
    // 0x06000393  slot 42  no body
    public virtual void ReplaceBone(System.Collections.Generic.Dictionary<T, UnityEngine.Transform> boneReplaceDict);
    // 0x06000394  slot 43  RVA 0x02729E40
    public virtual System.Collections.Generic.HashSet<UnityEngine.Transform> GetUsedBones();
    // 0x06000395  slot 44  RVA 0x02729EAC
    public virtual int GetEditorPositionNormalTangent(System.Collections.Generic.List<UnityEngine.Vector3> wposList, System.Collections.Generic.List<UnityEngine.Vector3> wnorList, System.Collections.Generic.List<UnityEngine.Vector3> wtanList);
    // 0x06000396  slot 45  RVA 0x0272A038
    public virtual System.Collections.Generic.List<int> GetEditorTriangleList();
    // 0x06000397  slot 46  RVA 0x0272A040
    public virtual System.Collections.Generic.List<int> GetEditorLineList();
    // 0x06000398  slot 47  RVA 0x0272A048
    public virtual System.Collections.Generic.List<int> GetSelectionList();
    // 0x06000399  slot 48  RVA 0x0272A050
    public virtual System.Collections.Generic.List<int> GetUseList();
    // 0x0600039A  slot 32  RVA 0x0272A058
    public virtual System.Collections.Generic.List<MagicaCloth.ShareDataObject> GetAllShareDataObject();
    // 0x0600039B  slot 33  RVA 0x0272A0C4
    public virtual MagicaCloth.ShareDataObject DuplicateShareDataObject(MagicaCloth.ShareDataObject source);
    // 0x0600039C  slot 65535  RVA 0x02728E00
    private void ResetParams();
    // 0x0600039D  slot 65535  RVA 0x0272A1B8
    public void .ctor();
    // 0x170000AD
    public T Deformer { get; set; }
    // 0x170000AE
    public T SpringData { get; set; }
    // 0x170000AF
    public T UseVertexCount { get; set; }
    // 0x170000B0
    public T CenterTransform { get; set; }
    // 0x170000B1
    public T DirectionAxis { get; set; }
    // 0x170000B2
    public T CenterTransformDirection { get; set; }
  }
}

  // token 0x02000052
  public class DeformerSelection
  {
    // 0x040001EF
    System.Collections.Generic.List<int> selectData;
    // 0x040001F0
    System.Collections.Generic.List<ulong> vertexHashList;
    // 0x060003A8  slot 4  RVA 0x0393CC5C
    public virtual sealed int GetDataHash();
    // 0x060003A9  slot 65535  RVA 0x0393CCA8
    public bool Compare(DeformerSelection data);
    // 0x060003AA  slot 65535  RVA 0x0393CE58
    public void .ctor();
  }

namespace MagicaCloth
{
  // token 0x02000051
  public class SelectionData : MagicaCloth.ShareDataObject
  {
    // 0x040001E9
    int DATA_VERSION;
    // 0x040001EA
    int Invalid;
    // 0x040001EB
    int Move;
    // 0x040001EC
    int Fixed;
    // 0x040001ED
    int Extend;
    // 0x040001EE
    System.Collections.Generic.List<DeformerSelection> selectionList;
    // 0x0600039E  slot 65535  RVA 0x027A1830
    public int get_DeformerCount();
    // 0x0600039F  slot 9  RVA 0x027A187C
    public virtual int GetDataHash();
    // 0x060003A0  slot 10  RVA 0x027A18C8
    public virtual int GetVersion();
    // 0x060003A1  slot 11  RVA 0x027A18D0
    public virtual Error VerifyData();
    // 0x060003A2  slot 65535  RVA 0x027A1938
    public bool Compare(MagicaCloth.SelectionData sel);
    // 0x060003A3  slot 65535  RVA 0x027A1A48
    public System.Collections.Generic.List<int> GetSelectionData(MagicaCloth.MeshData meshData, System.Collections.Generic.List<MagicaCloth.MeshData> childMeshDataList);
    // 0x060003A4  slot 65535  RVA 0x027A1EA0
    private int GetSelection(MagicaCloth.MeshData meshData, int vindex, System.Collections.Generic.Dictionary<int, System.Collections.Generic.List<uint>> dict, System.Collections.Generic.List<MagicaCloth.MeshData> childMeshDataList, System.Collections.Generic.List<System.Collections.Generic.Dictionary<ulong, int>> hashList);
    // 0x060003A5  slot 65535  RVA 0x027A2420
    public void SetSelectionData(MagicaCloth.MeshData meshData, System.Collections.Generic.List<int> selects, System.Collections.Generic.List<MagicaCloth.MeshData> childMeshDataList);
    // 0x060003A6  slot 65535  RVA 0x027A1C10
    private System.Collections.Generic.List<System.Collections.Generic.Dictionary<ulong, int>> GetSelectionVertexHashList();
    // 0x060003A7  slot 65535  RVA 0x027A2BA8
    public void .ctor();
    // 0x170000B3
    public T DeformerCount { get; set; }
  }
}

  // token 0x02000054
  public class DeformerData
  {
    // 0x040001F4
    int deformerDataHash;
    // 0x040001F5
    int vertexCount;
    // 0x040001F6
    int[] useVertexIndexList;
    // 0x040001F7
    float[] weightList;
    // 0x060003B0  slot 65535  RVA 0x0393D098
    public int get_UseVertexCount();
    // 0x060003B1  slot 4  RVA 0x0393D0B0
    public virtual sealed int GetDataHash();
    // 0x060003B2  slot 65535  RVA 0x0393D148
    public void .ctor();
    // 0x170000B5
    public T UseVertexCount { get; set; }
  }

namespace MagicaCloth
{
  // token 0x02000053
  public class SpringData : MagicaCloth.ShareDataObject
  {
    // 0x040001F1
    int DATA_VERSION;
    // 0x040001F2
    DeformerData deformerData;
    // 0x040001F3
    UnityEngine.Vector3 initScale;
    // 0x060003AB  slot 9  RVA 0x020A57B4
    public virtual int GetDataHash();
    // 0x060003AC  slot 65535  RVA 0x020A57C8
    public int get_UseVertexCount();
    // 0x060003AD  slot 10  RVA 0x020A57DC
    public virtual int GetVersion();
    // 0x060003AE  slot 11  RVA 0x020A57E4
    public virtual Error VerifyData();
    // 0x060003AF  slot 65535  RVA 0x020A5808
    public void .ctor();
    // 0x170000B4
    public T UseVertexCount { get; set; }
  }
}

  // token 0x02000056
  public sealed interface Compute
  {
    // 0x040001F8
    float Epsilon;
    // 0x040001F9
    float CollisionFrictionRange;
    // 0x040001FA
    float FrictionDampingRate;
    // 0x040001FB
    float FrictionMoveRatio;
    // 0x040001FC
    float FrictionPower;
    // 0x040001FD
    float ClampPositionMaxVelocity;
    // 0x040001FE
    float GlobalColliderMaxMoveDistance;
    // 0x040001FF
    float GlobalColliderMaxRotationAngle;
    // 0x04000200
    float ColliderExtrusionMaxPower;
    // 0x04000201
    float ColliderExtrusionDirectionPower;
    // 0x04000202
    float ColliderExtrusionDistPower;
    // 0x04000203
    float ColliderExtrusionVelocityInfluence;
    // 0x04000204
    float MaxWindMain;
    // 0x04000205
    float ClampRotationMaxVelocity;
    // 0x04000206
    float ClampRotationMaxVelocity2;
    // 0x04000207
    float TriangleBendVelocityInfluence;
  }

  // token 0x02000057
  public sealed enum Error
  {
    // 0x04000208
    int value__;
    // 0x04000209
    Error None;
    // 0x0400020A
    Error Cancel;
    // 0x0400020B
    Error EmptyData;
    // 0x0400020C
    Error InvalidDataHash;
    // 0x0400020D
    Error TooOldDataVersion;
    // 0x0400020E
    Error HigherDataVersion;
    // 0x0400020F
    Error MeshDataNull;
    // 0x04000210
    Error MeshDataHashMismatch;
    // 0x04000211
    Error MeshDataVersionMismatch;
    // 0x04000212
    Error ClothDataNull;
    // 0x04000213
    Error ClothDataHashMismatch;
    // 0x04000214
    Error ClothDataVersionMismatch;
    // 0x04000215
    Error ClothSelectionHashMismatch;
    // 0x04000216
    Error ClothSelectionVersionMismatch;
    // 0x04000217
    Error ClothTargetRootCountMismatch;
    // 0x04000218
    Error UseTransformNull;
    // 0x04000219
    Error UseTransformCountZero;
    // 0x0400021A
    Error UseTransformCountMismatch;
    // 0x0400021B
    Error DeformerNull;
    // 0x0400021C
    Error DeformerHashMismatch;
    // 0x0400021D
    Error DeformerVersionMismatch;
    // 0x0400021E
    Error DeformerCountZero;
    // 0x0400021F
    Error DeformerCountMismatch;
    // 0x04000220
    Error VertexCountZero;
    // 0x04000221
    Error VertexUseCountZero;
    // 0x04000222
    Error VertexCountMismatch;
    // 0x04000223
    Error RootListCountMismatch;
    // 0x04000224
    Error SelectionDataCountMismatch;
    // 0x04000225
    Error SelectionCountZero;
    // 0x04000226
    Error CenterTransformNull;
    // 0x04000227
    Error SpringDataNull;
    // 0x04000228
    Error SpringDataHashMismatch;
    // 0x04000229
    Error SpringDataVersionMismatch;
    // 0x0400022A
    Error TargetObjectNull;
    // 0x0400022B
    Error SharedMeshNull;
    // 0x0400022C
    Error SharedMeshCannotRead;
    // 0x0400022D
    Error SharedMeshDifferent;
    // 0x0400022E
    Error SharedMeshDifferentVertexCount;
    // 0x0400022F
    Error MeshOptimizeMismatch;
    // 0x04000230
    Error MeshVertexCount65535Over;
    // 0x04000231
    Error MeshKeepQuads;
    // 0x04000232
    Error BoneListZero;
    // 0x04000233
    Error BoneListNull;
    // 0x04000234
    Error RendererNotFound;
    // 0x04000235
    Error MeshFilterNotFound;
    // 0x04000236
    Error BuildNoTransformList;
    // 0x04000237
    Error BuildReadOnlyPrefab;
    // 0x04000238
    Error BuildFailedSaveAssets;
    // 0x04000239
    Error BuildPrefabCannotSaved;
    // 0x0400023A
    Error BuildNotSceneObject;
    // 0x0400023B
    Error BuildInvalidComponent;
    // 0x0400023C
    Error BuildInvalidData;
    // 0x0400023D
    Error BuildInvalidMeshData;
    // 0x0400023E
    Error BuildInvalidGameObject;
    // 0x0400023F
    Error BuildInvalidPrefab;
    // 0x04000240
    Error BuildInvalidRenderDeformer;
    // 0x04000241
    Error BuildInvalidScene;
    // 0x04000242
    Error BuildInvalidSelection;
    // 0x04000243
    Error BuildMissingDeformer;
    // 0x04000244
    Error BuildMissingSelection;
    // 0x04000245
    Error BuildMissingMesh;
    // 0x04000246
    Error BuildMissingScriptOnPrefab;
    // 0x04000247
    Error OverlappingTransform;
    // 0x04000248
    Error AddOverlappingTransform;
    // 0x04000249
    Error OldDataVersion;
    // 0x0400024A
    Error OldAlgorithm;
  }

  // token 0x02000058
  public sealed interface OptimizeMesh
  {
    // 0x0400024B
    int Unknown;
    // 0x0400024C
    int Nothing;
    // 0x0400024D
    int Unity2018_On;
    // 0x0400024E
    int Unity2019_PolygonOrder;
    // 0x0400024F
    int Unity2019_VertexOrder;
  }

  // token 0x02000059
  public sealed interface RenderMesh
  {
    // 0x04000250
    int WorkerMultiplesOfVertexCollection;
  }

namespace MagicaCloth
{
  // token 0x02000055
  public sealed interface Define
  {
    // 0x060003B3  slot 65535  RVA 0x0295BC64
    public static bool IsNormal(Error err);
    // 0x060003B4  slot 65535  RVA 0x0295BC70
    public static bool IsError(Error err);
    // 0x060003B5  slot 65535  RVA 0x0295BC88
    public static bool IsWarning(Error err);
    // 0x060003B6  slot 65535  RVA 0x0295BC98
    public static string GetErrorMessage(Error err);
  }
}

namespace MagicaCloth
{
  // token 0x0200005A
  public interface BaseMeshDeformer
  {
    // 0x04000251
    MagicaCloth.MeshData meshData;
    // 0x04000252
    UnityEngine.GameObject targetObject;
    // 0x04000253
    int dataHash;
    // 0x04000254
    int dataVersion;
    // 0x04000255
    MagicaCloth.RuntimeStatus status;
    // 0x04000256
    MagicaCloth.CoreComponent parent;
    // 0x04000257
    int <MeshIndex>k__BackingField;
    // 0x04000258
    int <VertexCount>k__BackingField;
    // 0x04000259
    int <SkinningVertexCount>k__BackingField;
    // 0x0400025A
    int <TriangleCount>k__BackingField;
    // 0x060003B7  slot 65535  RVA 0x0277F0C4
    public MagicaCloth.CoreComponent get_Parent();
    // 0x060003B8  slot 65535  RVA 0x0277F0CC
    public void set_Parent(MagicaCloth.CoreComponent value);
    // 0x060003B9  slot 12  RVA 0x0277F0D4
    public virtual MagicaCloth.MeshData get_MeshData();
    // 0x060003BA  slot 13  RVA 0x0277F0DC
    public virtual void set_MeshData(MagicaCloth.MeshData value);
    // 0x060003BB  slot 65535  RVA 0x0277F0E4
    public UnityEngine.GameObject get_TargetObject();
    // 0x060003BC  slot 65535  RVA 0x0277F0EC
    public void set_TargetObject(UnityEngine.GameObject value);
    // 0x060003BD  slot 65535  RVA 0x0277F0F4
    public MagicaCloth.RuntimeStatus get_Status();
    // 0x060003BE  slot 65535  RVA 0x0277F0FC
    public int get_MeshIndex();
    // 0x060003BF  slot 65535  RVA 0x0277F104
    protected void set_MeshIndex(int value);
    // 0x060003C0  slot 65535  RVA 0x0277F10C
    public int get_VertexCount();
    // 0x060003C1  slot 65535  RVA 0x0277F114
    protected void set_VertexCount(int value);
    // 0x060003C2  slot 65535  RVA 0x0277F11C
    public int get_SkinningVertexCount();
    // 0x060003C3  slot 65535  RVA 0x0277F124
    protected void set_SkinningVertexCount(int value);
    // 0x060003C4  slot 65535  RVA 0x0277F12C
    public int get_TriangleCount();
    // 0x060003C5  slot 65535  RVA 0x0277F134
    protected void set_TriangleCount(int value);
    // 0x060003C6  slot 14  RVA 0x0277F13C
    public virtual void Init();
    // 0x060003C7  slot 15  RVA 0x0277F2C4
    protected virtual void OnInit();
    // 0x060003C8  slot 16  RVA 0x0277F334
    public virtual void Dispose();
    // 0x060003C9  slot 17  RVA 0x0277F3CC
    public virtual void OnEnable();
    // 0x060003CA  slot 18  RVA 0x0277F410
    public virtual void OnDisable();
    // 0x060003CB  slot 19  RVA 0x0277F454
    public virtual void Update();
    // 0x060003CC  slot 20  no body
    internal abstract void MeshCalculation(int bufferIndex);
    // 0x060003CD  slot 21  no body
    internal abstract void NormalWriting(int bufferIndex);
    // 0x060003CE  slot 65535  RVA 0x0277F4B0
    protected void OnUpdateStatus();
    // 0x060003CF  slot 22  RVA 0x0277F500
    protected virtual void OnActive();
    // 0x060003D0  slot 23  RVA 0x0277F504
    protected virtual void OnInactive();
    // 0x060003D1  slot 24  RVA 0x0277F508
    public virtual bool IsMeshUse();
    // 0x060003D2  slot 25  RVA 0x0277F510
    public virtual bool IsActiveMesh();
    // 0x060003D3  slot 65535  RVA 0x0277F518
    public bool get_IsSkinning();
    // 0x060003D4  slot 65535  RVA 0x0277F5CC
    public int get_BoneCount();
    // 0x060003D5  slot 26  RVA 0x0277F69C
    public virtual void AddUseMesh(object parent);
    // 0x060003D6  slot 27  RVA 0x0277F6A0
    public virtual void RemoveUseMesh(object parent);
    // 0x060003D7  slot 28  RVA 0x0277F6A4
    public virtual bool AddUseVertex(int vindex, bool fix);
    // 0x060003D8  slot 29  RVA 0x0277F6AC
    public virtual bool RemoveUseVertex(int vindex, bool fix);
    // 0x060003D9  slot 30  RVA 0x0277F6B4
    public virtual void ResetFuturePrediction();
    // 0x060003DA  slot 31  RVA 0x0277F6B8
    public virtual void ChangeUseUnityPhysics(bool sw);
    // 0x060003DB  slot 32  RVA 0x0277F6BC
    public virtual int GetDataHash();
    // 0x060003DC  slot 65535  RVA 0x0277F7BC
    public int get_SaveDataHash();
    // 0x060003DD  slot 65535  RVA 0x0277F7C4
    public int get_SaveDataVersion();
    // 0x060003DE  slot 33  no body
    public virtual int GetVersion();
    // 0x060003DF  slot 34  RVA 0x0277F7CC
    public virtual Error VerifyData();
    // 0x060003E0  slot 35  RVA 0x0277F8E8
    public virtual void CreateVerifyData();
    // 0x060003E1  slot 36  RVA 0x0277F930
    public virtual string GetInformation();
    // 0x060003E2  slot 37  no body
    public virtual int GetEditorPositionNormalTangent(System.Collections.Generic.List<UnityEngine.Vector3> wposList, System.Collections.Generic.List<UnityEngine.Vector3> wnorList, System.Collections.Generic.List<UnityEngine.Vector3> wtanList);
    // 0x060003E3  slot 38  no body
    public virtual System.Collections.Generic.List<int> GetEditorTriangleList();
    // 0x060003E4  slot 39  no body
    public virtual System.Collections.Generic.List<int> GetEditorLineList();
    // 0x060003E5  slot 65535  RVA 0x0277F974
    protected void .ctor();
    // 0x060003E6  slot 65535  RVA 0x0277F9E0
    private object <Init>b__33_0();
    // 0x170000B6
    public T Parent { get; set; }
    // 0x170000B7
    public T MeshData { get; set; }
    // 0x170000B8
    public T TargetObject { get; set; }
    // 0x170000B9
    public T Status { get; set; }
    // 0x170000BA
    public T MeshIndex { get; set; }
    // 0x170000BB
    public T VertexCount { get; set; }
    // 0x170000BC
    public T SkinningVertexCount { get; set; }
    // 0x170000BD
    public ArrayType TriangleCount { get; set; }
    // 0x170000BE
    public FieldType IsSkinning { get; set; }
    // 0x170000BF
    public FieldType BoneCount { get; set; }
    // 0x170000C0
    public T SaveDataHash { get; set; }
    // 0x170000C1
    public T SaveDataVersion { get; set; }
  }
}

namespace MagicaCloth
{
  // token 0x0200005B
  public class MagicaRenderDeformer : MagicaCloth.CoreComponent
  {
    // 0x0400025B
    int DATA_VERSION;
    // 0x0400025C
    int ERR_DATA_VERSION;
    // 0x0400025D
    MagicaCloth.RenderMeshDeformer deformer;
    // 0x0400025E
    int deformerHash;
    // 0x0400025F
    int deformerVersion;
    // 0x04000260
    TeamCullingMode <cullModeCash>k__BackingField;
    // 0x060003E7  slot 65535  RVA 0x0272CE38
    internal TeamCullingMode get_cullModeCash();
    // 0x060003E8  slot 65535  RVA 0x0272CE40
    private void set_cullModeCash(TeamCullingMode value);
    // 0x060003E9  slot 4  RVA 0x0272CE48
    public virtual MagicaCloth.ComponentType GetComponentType();
    // 0x060003EA  slot 19  RVA 0x0272CE50
    public virtual int GetDataHash();
    // 0x060003EB  slot 65535  RVA 0x0272CE84
    public MagicaCloth.RenderMeshDeformer get_Deformer();
    // 0x060003EC  slot 65535  RVA 0x0272CEA4
    private void OnValidate();
    // 0x060003ED  slot 24  RVA 0x0272CED0
    protected virtual void OnInit();
    // 0x060003EE  slot 25  RVA 0x0272CF04
    protected virtual void OnDispose();
    // 0x060003EF  slot 26  RVA 0x0272CF38
    protected virtual void OnUpdate();
    // 0x060003F0  slot 27  RVA 0x0272CF6C
    protected virtual void OnActive();
    // 0x060003F1  slot 28  RVA 0x0272CFA0
    protected virtual void OnInactive();
    // 0x060003F2  slot 65535  RVA 0x0272CFD4
    protected void OnBecameVisible();
    // 0x060003F3  slot 65535  RVA 0x0272D044
    protected void OnBecameInvisible();
    // 0x060003F4  slot 34  RVA 0x0272D0B4
    internal abstract void UpdateCullingMode(MagicaCloth.CoreComponent caller);
    // 0x060003F5  slot 35  RVA 0x0272D52C
    protected virtual void OnChangeCalculation();
    // 0x060003F6  slot 36  RVA 0x0272D5EC
    public virtual int GetVersion();
    // 0x060003F7  slot 37  RVA 0x0272D5F4
    public virtual int GetErrorVersion();
    // 0x060003F8  slot 39  RVA 0x0272D5FC
    public virtual void CreateVerifyData();
    // 0x060003F9  slot 38  RVA 0x0272D654
    public virtual Error VerifyData();
    // 0x060003FA  slot 40  RVA 0x0272D708
    public virtual string GetInformation();
    // 0x060003FB  slot 42  no body
    public virtual void ReplaceBone(System.Collections.Generic.Dictionary<T, UnityEngine.Transform> boneReplaceDict);
    // 0x060003FC  slot 43  RVA 0x0272D754
    public virtual System.Collections.Generic.HashSet<UnityEngine.Transform> GetUsedBones();
    // 0x060003FD  slot 31  RVA 0x0272D7E0
    protected virtual void ChangeUseUnityPhysics(bool sw);
    // 0x060003FE  slot 44  RVA 0x0272D818
    public virtual int GetEditorPositionNormalTangent(System.Collections.Generic.List<UnityEngine.Vector3> wposList, System.Collections.Generic.List<UnityEngine.Vector3> wnorList, System.Collections.Generic.List<UnityEngine.Vector3> wtanList);
    // 0x060003FF  slot 45  RVA 0x0272D84C
    public virtual System.Collections.Generic.List<int> GetEditorTriangleList();
    // 0x06000400  slot 46  RVA 0x0272D880
    public virtual System.Collections.Generic.List<int> GetEditorLineList();
    // 0x06000401  slot 48  RVA 0x0272D8B4
    public virtual System.Collections.Generic.List<int> GetUseList();
    // 0x06000402  slot 32  RVA 0x0272D8E0
    public virtual System.Collections.Generic.List<MagicaCloth.ShareDataObject> GetAllShareDataObject();
    // 0x06000403  slot 33  RVA 0x0272D970
    public virtual MagicaCloth.ShareDataObject DuplicateShareDataObject(MagicaCloth.ShareDataObject source);
    // 0x06000404  slot 65535  RVA 0x0272DAA0
    public void .ctor();
    // 0x170000C2
    public T cullModeCash { get; set; }
    // 0x170000C3
    public T Deformer { get; set; }
  }
}

namespace MagicaCloth
{
  // token 0x0200005C
  public class MagicaVirtualDeformer : MagicaCloth.CoreComponent
  {
    // 0x04000261
    int DATA_VERSION;
    // 0x04000262
    int ERR_DATA_VERSION;
    // 0x04000263
    MagicaCloth.VirtualMeshDeformer deformer;
    // 0x04000264
    int deformerHash;
    // 0x04000265
    int deformerVersion;
    // 0x04000266
    TeamCullingMode <cullModeCash>k__BackingField;
    // 0x06000405  slot 65535  RVA 0x0272E078
    internal TeamCullingMode get_cullModeCash();
    // 0x06000406  slot 65535  RVA 0x0272E080
    private void set_cullModeCash(TeamCullingMode value);
    // 0x06000407  slot 4  RVA 0x0272E088
    public virtual MagicaCloth.ComponentType GetComponentType();
    // 0x06000408  slot 19  RVA 0x0272E090
    public virtual int GetDataHash();
    // 0x06000409  slot 65535  RVA 0x02726DB4
    public MagicaCloth.VirtualMeshDeformer get_Deformer();
    // 0x0600040A  slot 65535  RVA 0x0272E0C4
    private void OnValidate();
    // 0x0600040B  slot 24  RVA 0x0272E0C8
    protected virtual void OnInit();
    // 0x0600040C  slot 25  RVA 0x0272E21C
    protected virtual void OnDispose();
    // 0x0600040D  slot 26  RVA 0x0272E268
    protected virtual void OnUpdate();
    // 0x0600040E  slot 27  RVA 0x0272E29C
    protected virtual void OnActive();
    // 0x0600040F  slot 28  RVA 0x0272E2D0
    protected virtual void OnInactive();
    // 0x06000410  slot 65535  RVA 0x0272E110
    private void LinkRenderDeformerStatus(bool sw);
    // 0x06000411  slot 31  RVA 0x0272E304
    protected virtual void ChangeUseUnityPhysics(bool sw);
    // 0x06000412  slot 34  RVA 0x0272E3D0
    internal abstract void UpdateCullingMode(MagicaCloth.CoreComponent caller);
    // 0x06000413  slot 35  RVA 0x0272E8C4
    protected virtual void OnChangeCalculation();
    // 0x06000414  slot 36  RVA 0x0272E908
    public virtual int GetVersion();
    // 0x06000415  slot 37  RVA 0x0272E910
    public virtual int GetErrorVersion();
    // 0x06000416  slot 39  RVA 0x0272E918
    public virtual void CreateVerifyData();
    // 0x06000417  slot 38  RVA 0x0272E970
    public virtual Error VerifyData();
    // 0x06000418  slot 40  RVA 0x0272EA00
    public virtual string GetInformation();
    // 0x06000419  slot 42  no body
    public virtual void ReplaceBone(System.Collections.Generic.Dictionary<T, UnityEngine.Transform> boneReplaceDict);
    // 0x0600041A  slot 43  RVA 0x0272EA4C
    public virtual System.Collections.Generic.HashSet<UnityEngine.Transform> GetUsedBones();
    // 0x0600041B  slot 44  RVA 0x0272EAD8
    public virtual int GetEditorPositionNormalTangent(System.Collections.Generic.List<UnityEngine.Vector3> wposList, System.Collections.Generic.List<UnityEngine.Vector3> wnorList, System.Collections.Generic.List<UnityEngine.Vector3> wtanList);
    // 0x0600041C  slot 45  RVA 0x0272EB0C
    public virtual System.Collections.Generic.List<int> GetEditorTriangleList();
    // 0x0600041D  slot 46  RVA 0x0272EB40
    public virtual System.Collections.Generic.List<int> GetEditorLineList();
    // 0x0600041E  slot 48  RVA 0x0272EB74
    public virtual System.Collections.Generic.List<int> GetUseList();
    // 0x0600041F  slot 32  RVA 0x0272ED04
    public virtual System.Collections.Generic.List<MagicaCloth.ShareDataObject> GetAllShareDataObject();
    // 0x06000420  slot 33  RVA 0x0272ED94
    public virtual MagicaCloth.ShareDataObject DuplicateShareDataObject(MagicaCloth.ShareDataObject source);
    // 0x06000421  slot 65535  RVA 0x0272EEC4
    public void .ctor();
    // 0x170000C4
    public T cullModeCash { get; set; }
    // 0x170000C5
    public T Deformer { get; set; }
  }
}

  // token 0x0200005E
  public sealed struct VertexWeight
  {
    // 0x04000277
    UnityEngine.Vector3 localPos;
    // 0x04000278
    UnityEngine.Vector3 localNor;
    // 0x04000279
    UnityEngine.Vector3 localTan;
    // 0x0400027A
    int parentIndex;
    // 0x0400027B
    float weight;
  }

  // token 0x0200005F
  public class ChildData
  {
    // 0x0400027C
    int childDataHash;
    // 0x0400027D
    int vertexCount;
    // 0x0400027E
    uint[] vertexInfoList;
    // 0x0400027F
    VertexWeight[] vertexWeightList;
    // 0x04000280
    int[] parentIndexList;
    // 0x0600042F  slot 65535  RVA 0x020B7DA4
    public int get_VertexCount();
    // 0x06000430  slot 4  RVA 0x020B7DAC
    public virtual sealed int GetDataHash();
    // 0x06000431  slot 65535  RVA 0x020B7E18
    public void .ctor();
    // 0x170000CD
    public T VertexCount { get; set; }
  }

namespace MagicaCloth
{
  // token 0x0200005D
  public class MeshData : MagicaCloth.ShareDataObject
  {
    // 0x04000267
    int DATA_VERSION;
    // 0x04000268
    bool isSkinning;
    // 0x04000269
    int vertexCount;
    // 0x0400026A
    uint[] vertexInfoList;
    // 0x0400026B
    VertexWeight[] vertexWeightList;
    // 0x0400026C
    ulong[] vertexHashList;
    // 0x0400026D
    UnityEngine.Vector2[] uvList;
    // 0x0400026E
    int lineCount;
    // 0x0400026F
    int[] lineList;
    // 0x04000270
    int triangleCount;
    // 0x04000271
    int[] triangleList;
    // 0x04000272
    int boneCount;
    // 0x04000273
    uint[] vertexToTriangleInfoList;
    // 0x04000274
    int[] vertexToTriangleIndexList;
    // 0x04000275
    System.Collections.Generic.List<ChildData> childDataList;
    // 0x04000276
    UnityEngine.Vector3 baseScale;
    // 0x06000422  slot 65535  RVA 0x02734000
    public int get_VertexCount();
    // 0x06000423  slot 65535  RVA 0x02734008
    public int get_VertexHashCount();
    // 0x06000424  slot 65535  RVA 0x02734020
    public int get_WeightCount();
    // 0x06000425  slot 65535  RVA 0x02734038
    public int get_LineCount();
    // 0x06000426  slot 65535  RVA 0x02734040
    public int get_TriangleCount();
    // 0x06000427  slot 65535  RVA 0x02734048
    public int get_BoneCount();
    // 0x06000428  slot 65535  RVA 0x02728458
    public int get_ChildCount();
    // 0x06000429  slot 9  RVA 0x02734050
    public virtual int GetDataHash();
    // 0x0600042A  slot 10  RVA 0x027342A0
    public virtual int GetVersion();
    // 0x0600042B  slot 11  RVA 0x027342A8
    public virtual Error VerifyData();
    // 0x0600042C  slot 65535  RVA 0x027342CC
    public System.Collections.Generic.Dictionary<int, System.Collections.Generic.List<uint>> GetVirtualToChildVertexDict();
    // 0x0600042D  slot 65535  RVA 0x027344EC
    public System.Collections.Generic.List<int> ExtendSelection(System.Collections.Generic.List<int> originalSelection, bool extendNext, bool extendWeight);
    // 0x0600042E  slot 65535  RVA 0x02734D20
    public void .ctor();
    // 0x170000C6
    public T VertexCount { get; set; }
    // 0x170000C7
    public T VertexHashCount { get; set; }
    // 0x170000C8
    public T WeightCount { get; set; }
    // 0x170000C9
    public T LineCount { get; set; }
    // 0x170000CA
    public T TriangleCount { get; set; }
    // 0x170000CB
    public T BoneCount { get; set; }
    // 0x170000CC
    public T ChildCount { get; set; }
  }
}

  // token 0x02000061
  public sealed enum RecalculateMode
  {
    // 0x04000298
    int value__;
    // 0x04000299
    RecalculateMode None;
    // 0x0400029A
    RecalculateMode UpdateNormalPerFrame;
    // 0x0400029B
    RecalculateMode UpdateNormalAndTangentPerFrame;
  }

  // token 0x02000062
  public sealed enum BoundsMode
  {
    // 0x0400029C
    int value__;
    // 0x0400029D
    BoundsMode None;
    // 0x0400029E
    BoundsMode ExpandedAtInitialization;
  }

namespace MagicaCloth
{
  // token 0x02000060
  public class RenderMeshDeformer : MagicaCloth.BaseMeshDeformer
  {
    // 0x04000281
    int DATA_VERSION;
    // 0x04000282
    RecalculateMode normalAndTangentUpdateMode;
    // 0x04000283
    BoundsMode boundsUpdateMode;
    // 0x04000284
    UnityEngine.Mesh sharedMesh;
    // 0x04000285
    int meshOptimize;
    // 0x04000286
    UnityEngine.Renderer renderer;
    // 0x04000287
    UnityEngine.MeshFilter meshFilter;
    // 0x04000288
    UnityEngine.SkinnedMeshRenderer skinMeshRenderer;
    // 0x04000289
    UnityEngine.Transform[] originalBones;
    // 0x0400028A
    UnityEngine.Transform[] boneList;
    // 0x0400028B
    UnityEngine.Mesh cloneMesh;
    // 0x0400028C
    UnityEngine.GraphicsBuffer vertexBuffer;
    // 0x0400028D
    bool <IsChangePosition>k__BackingField;
    // 0x0400028E
    bool <IsChangeNormalTangent>k__BackingField;
    // 0x0400028F
    bool <IsChangeBoneWeights>k__BackingField;
    // 0x04000290
    bool oldUse;
    // 0x04000291
    bool <IsWriteSkip>k__BackingField;
    // 0x04000292
    bool <IsFasterWriteUpdate>k__BackingField;
    // 0x04000293
    bool <IsWriteMeshPosition>k__BackingField;
    // 0x04000294
    bool <IsWriteMeshBoneWeight>k__BackingField;
    // 0x04000295
    bool IsWriteMeshNormal;
    // 0x04000296
    bool IsWriteMeshTangent;
    // 0x04000297
    bool <IsFasterWrite>k__BackingField;
    // 0x06000432  slot 65535  RVA 0x0279AC5C
    private bool get_IsChangePosition();
    // 0x06000433  slot 65535  RVA 0x0279AC64
    private void set_IsChangePosition(bool value);
    // 0x06000434  slot 65535  RVA 0x0279AC70
    private bool get_IsChangeNormalTangent();
    // 0x06000435  slot 65535  RVA 0x0279AC78
    private void set_IsChangeNormalTangent(bool value);
    // 0x06000436  slot 65535  RVA 0x0279AC84
    private bool get_IsChangeBoneWeights();
    // 0x06000437  slot 65535  RVA 0x0279AC8C
    private void set_IsChangeBoneWeights(bool value);
    // 0x06000438  slot 65535  RVA 0x0279AC98
    internal bool get_IsWriteSkip();
    // 0x06000439  slot 65535  RVA 0x0279ACA0
    internal void set_IsWriteSkip(bool value);
    // 0x0600043A  slot 65535  RVA 0x0279ACAC
    internal bool get_IsFasterWriteUpdate();
    // 0x0600043B  slot 65535  RVA 0x0279ACB4
    private void set_IsFasterWriteUpdate(bool value);
    // 0x0600043C  slot 65535  RVA 0x0279ACC0
    internal bool get_IsWriteMeshPosition();
    // 0x0600043D  slot 65535  RVA 0x0279ACC8
    private void set_IsWriteMeshPosition(bool value);
    // 0x0600043E  slot 65535  RVA 0x0279ACD4
    internal bool get_IsWriteMeshBoneWeight();
    // 0x0600043F  slot 65535  RVA 0x0279ACDC
    private void set_IsWriteMeshBoneWeight(bool value);
    // 0x06000440  slot 32  RVA 0x0279ACE8
    public virtual int GetDataHash();
    // 0x06000441  slot 65535  RVA 0x0279AD80
    public UnityEngine.Mesh get_SharedMesh();
    // 0x06000442  slot 65535  RVA 0x0279AD88
    internal bool get_IsFasterWrite();
    // 0x06000443  slot 65535  RVA 0x0279AD90
    private void set_IsFasterWrite(bool value);
    // 0x06000444  slot 65535  RVA 0x0279AD9C
    public void OnValidate();
    // 0x06000445  slot 15  RVA 0x0279AEA4
    protected virtual void OnInit();
    // 0x06000446  slot 22  RVA 0x0279B6FC
    protected virtual void OnActive();
    // 0x06000447  slot 23  RVA 0x0279B854
    protected virtual void OnInactive();
    // 0x06000448  slot 16  RVA 0x0279B940
    public virtual void Dispose();
    // 0x06000449  slot 65535  RVA 0x0279ADF0
    private void SetRecalculateNormalAndTangentMode();
    // 0x0600044A  slot 31  RVA 0x0279BA54
    public virtual void ChangeUseUnityPhysics(bool sw);
    // 0x0600044B  slot 65535  RVA 0x0279BAF4
    public void ChangeCalculation(bool sw);
    // 0x0600044C  slot 24  RVA 0x0279BB9C
    public virtual bool IsMeshUse();
    // 0x0600044D  slot 25  RVA 0x0279BC2C
    public virtual bool IsActiveMesh();
    // 0x0600044E  slot 26  RVA 0x0279BCBC
    public virtual void AddUseMesh(object parent);
    // 0x0600044F  slot 27  RVA 0x0279BF3C
    public virtual void RemoveUseMesh(object parent);
    // 0x06000450  slot 65535  RVA 0x0279C1BC
    public bool get_IsRendererVisible();
    // 0x06000451  slot 65535  RVA 0x0279C24C
    internal bool get_HasNormal();
    // 0x06000452  slot 20  RVA 0x0279C260
    internal abstract void MeshCalculation(int bufferIndex);
    // 0x06000453  slot 21  RVA 0x0279C66C
    internal abstract void NormalWriting(int bufferIndex);
    // 0x06000454  slot 65535  RVA 0x0279C784
    internal bool FasterWriting(int bufferIndex, UnityEngine.ComputeShader compute, int kernel, int index, int maxVertexCount);
    // 0x06000455  slot 65535  RVA 0x0279C7A0
    public void ChangeNormalTangentUpdateMode();
    // 0x06000456  slot 41  no body
    public virtual sealed void ReplaceBone(System.Collections.Generic.Dictionary<T, UnityEngine.Transform> boneReplaceDict);
    // 0x06000457  slot 40  RVA 0x0279C7AC
    public virtual sealed System.Collections.Generic.HashSet<UnityEngine.Transform> GetUsedBones();
    // 0x06000458  slot 37  RVA 0x0279C8F0
    public virtual int GetEditorPositionNormalTangent(System.Collections.Generic.List<UnityEngine.Vector3> wposList, System.Collections.Generic.List<UnityEngine.Vector3> wnorList, System.Collections.Generic.List<UnityEngine.Vector3> wtanList);
    // 0x06000459  slot 38  RVA 0x0279CC28
    public virtual System.Collections.Generic.List<int> GetEditorTriangleList();
    // 0x0600045A  slot 39  RVA 0x0279CCFC
    public virtual System.Collections.Generic.List<int> GetEditorLineList();
    // 0x0600045B  slot 65535  RVA 0x0279CD04
    public System.Collections.Generic.List<int> GetEditorUseList();
    // 0x0600045C  slot 33  RVA 0x0279CDA0
    public virtual int GetVersion();
    // 0x0600045D  slot 34  RVA 0x0279CDA8
    public virtual Error VerifyData();
    // 0x0600045E  slot 65535  RVA 0x0279CF34
    private UnityEngine.Mesh GetTargetSharedMesh();
    // 0x0600045F  slot 36  RVA 0x0279D0AC
    public virtual string GetInformation();
    // 0x06000460  slot 65535  RVA 0x0279D8A0
    public void .ctor();
    // 0x170000CE
    public T IsChangePosition { get; set; }
    // 0x170000CF
    public T IsChangeNormalTangent { get; set; }
    // 0x170000D0
    public T IsChangeBoneWeights { get; set; }
    // 0x170000D1
    public T IsWriteSkip { get; set; }
    // 0x170000D2
    public T IsFasterWriteUpdate { get; set; }
    // 0x170000D3
    public T IsWriteMeshPosition { get; set; }
    // 0x170000D4
    public TProcessor IsWriteMeshBoneWeight { get; set; }
    // 0x170000D5
    public ReturnType SharedMesh { get; set; }
    // 0x170000D6
    public ReturnType IsFasterWrite { get; set; }
    // 0x170000D7
    public FieldType IsRendererVisible { get; set; }
    // 0x170000D8
    public FieldType HasNormal { get; set; }
  }
}

  // token 0x02000064
  private sealed class <>c__DisplayClass43_0
  {
    // 0x040002AD
    MagicaCloth.RenderMeshDeformer deformer;
    // 0x06000488  slot 65535  RVA 0x0393EB90
    public void .ctor();
    // 0x06000489  slot 65535  RVA 0x0393EB98
    internal bool <GetRenderMeshDeformerIndex>b__0(MagicaCloth.MagicaRenderDeformer d);
  }

namespace MagicaCloth
{
  // token 0x02000063
  public class VirtualMeshDeformer : MagicaCloth.BaseMeshDeformer
  {
    // 0x0400029F
    int DATA_VERSION;
    // 0x040002A0
    bool useCustomMesh;
    // 0x040002A1
    System.Collections.Generic.List<UnityEngine.Mesh> customMeshes;
    // 0x040002A2
    System.Collections.Generic.List<MagicaCloth.MagicaRenderDeformer> renderDeformerList;
    // 0x040002A3
    System.Collections.Generic.List<int> renderDeformerHashList;
    // 0x040002A4
    int renderDeformerVersion;
    // 0x040002A5
    float mergeVertexDistance;
    // 0x040002A6
    float mergeTriangleDistance;
    // 0x040002A7
    float sameSurfaceAngle;
    // 0x040002A8
    bool useSkinning;
    // 0x040002A9
    int maxWeightCount;
    // 0x040002AA
    float weightPow;
    // 0x040002AB
    System.Collections.Generic.List<UnityEngine.Transform> boneList;
    // 0x040002AC
    System.Collections.Generic.List<int> sharedChildMeshIndexList;
    // 0x06000461  slot 65535  RVA 0x020AA23C
    public System.Collections.Generic.List<UnityEngine.Mesh> get_CustomMeshes();
    // 0x06000462  slot 65535  RVA 0x020AA244
    public System.Collections.Generic.List<MagicaCloth.MagicaRenderDeformer> get_RenderDeformerList();
    // 0x06000463  slot 32  RVA 0x020AA24C
    public virtual int GetDataHash();
    // 0x06000464  slot 15  RVA 0x020AA3AC
    protected virtual void OnInit();
    // 0x06000465  slot 16  RVA 0x020AA984
    public virtual void Dispose();
    // 0x06000466  slot 22  RVA 0x020AAB68
    protected virtual void OnActive();
    // 0x06000467  slot 23  RVA 0x020AAC28
    protected virtual void OnInactive();
    // 0x06000468  slot 20  RVA 0x020AAD04
    internal abstract void MeshCalculation(int bufferIndex);
    // 0x06000469  slot 21  RVA 0x020AAD08
    internal abstract void NormalWriting(int bufferIndex);
    // 0x0600046A  slot 41  no body
    public virtual sealed void ReplaceBone(System.Collections.Generic.Dictionary<T, UnityEngine.Transform> boneReplaceDict);
    // 0x0600046B  slot 40  RVA 0x020AAD0C
    public virtual sealed System.Collections.Generic.HashSet<UnityEngine.Transform> GetUsedBones();
    // 0x0600046C  slot 65535  RVA 0x020AAD84
    public MagicaCloth.BaseMeshDeformer GetDeformer();
    // 0x0600046D  slot 65535  RVA 0x020AAD88
    public float get_MergeVertexDistance();
    // 0x0600046E  slot 65535  RVA 0x020AAD90
    public float get_MergeTriangleDistance();
    // 0x0600046F  slot 65535  RVA 0x020AAD98
    public float get_SameSurfaceAngle();
    // 0x06000470  slot 65535  RVA 0x020AADA0
    public int get_MaxWeightCount();
    // 0x06000471  slot 65535  RVA 0x020AADD8
    public float get_WeightPow();
    // 0x06000472  slot 65535  RVA 0x020AADE0
    public bool get_UseCustomMesh();
    // 0x06000473  slot 65535  RVA 0x020AA360
    public int get_RenderDeformerCount();
    // 0x06000474  slot 65535  RVA 0x020AADE8
    public MagicaCloth.MagicaRenderDeformer GetRenderDeformer(int index);
    // 0x06000475  slot 65535  RVA 0x020AAE5C
    public int GetRenderMeshDeformerIndex(MagicaCloth.RenderMeshDeformer deformer);
    // 0x06000476  slot 65535  RVA 0x020AAF4C
    public System.Collections.Generic.List<MagicaCloth.MeshData> GetRenderDeformerMeshList();
    // 0x06000477  slot 24  RVA 0x020AB0E0
    public virtual bool IsMeshUse();
    // 0x06000478  slot 25  RVA 0x020AB16C
    public virtual bool IsActiveMesh();
    // 0x06000479  slot 26  RVA 0x020AB1F8
    public virtual void AddUseMesh(object parent);
    // 0x0600047A  slot 27  RVA 0x020AB2FC
    public virtual void RemoveUseMesh(object parent);
    // 0x0600047B  slot 28  RVA 0x020AB400
    public virtual bool AddUseVertex(int vindex, bool fix);
    // 0x0600047C  slot 29  RVA 0x020AB4A8
    public virtual bool RemoveUseVertex(int vindex, bool fix);
    // 0x0600047D  slot 30  RVA 0x020AB550
    public virtual void ResetFuturePrediction();
    // 0x0600047E  slot 31  RVA 0x020AB5C4
    public virtual void ChangeUseUnityPhysics(bool sw);
    // 0x0600047F  slot 65535  RVA 0x020AB660
    public void ChangeCalculation(bool sw);
    // 0x06000480  slot 37  RVA 0x020AB704
    public virtual int GetEditorPositionNormalTangent(System.Collections.Generic.List<UnityEngine.Vector3> wposList, System.Collections.Generic.List<UnityEngine.Vector3> wnorList, System.Collections.Generic.List<UnityEngine.Vector3> wtanList);
    // 0x06000481  slot 38  RVA 0x020AB9E4
    public virtual System.Collections.Generic.List<int> GetEditorTriangleList();
    // 0x06000482  slot 39  RVA 0x020ABAF4
    public virtual System.Collections.Generic.List<int> GetEditorLineList();
    // 0x06000483  slot 33  RVA 0x020ABC04
    public virtual int GetVersion();
    // 0x06000484  slot 35  RVA 0x020ABC0C
    public virtual void CreateVerifyData();
    // 0x06000485  slot 34  RVA 0x020ABD90
    public virtual Error VerifyData();
    // 0x06000486  slot 36  RVA 0x020AC264
    public virtual string GetInformation();
    // 0x06000487  slot 65535  RVA 0x020AC99C
    public void .ctor();
    // 0x170000D9
    public T CustomMeshes { get; set; }
    // 0x170000DA
    public T RenderDeformerList { get; set; }
    // 0x170000DB
    public TProcessor MergeVertexDistance { get; set; }
    // 0x170000DC
    public ArrayType MergeTriangleDistance { get; set; }
    // 0x170000DD
    public FieldType SameSurfaceAngle { get; set; }
    // 0x170000DE
    public ReturnType MaxWeightCount { get; set; }
    // 0x170000DF
    public ReturnType WeightPow { get; set; }
    // 0x170000E0
    public FieldType UseCustomMesh { get; set; }
    // 0x170000E1
    public FieldType RenderDeformerCount { get; set; }
  }
}

  // token 0x02000066
  public sealed struct ClampDistance2Data
  {
    // 0x040002B2
    int vertexIndex;
    // 0x040002B3
    int parentVertexIndex;
    // 0x040002B4
    float length;
  }

  // token 0x02000067
  public sealed struct ClampDistance2RootInfo
  {
    // 0x040002B5
    ushort startIndex;
    // 0x040002B6
    ushort dataLength;
  }

  // token 0x02000068
  public sealed struct GroupData
  {
    // 0x040002B7
    int teamId;
    // 0x040002B8
    int active;
    // 0x040002B9
    float minRatio;
    // 0x040002BA
    float maxRatio;
    // 0x040002BB
    float velocityInfluence;
    // 0x040002BC
    MagicaCloth.ChunkData dataChunk;
    // 0x040002BD
    MagicaCloth.ChunkData rootInfoChunk;
  }

  // token 0x02000069
  private sealed struct ClampDistance2Job
  {
    // 0x040002BE
    bool skipFrame;
    // 0x040002BF
    int runCount;
    // 0x040002C0
    Unity.Collections.NativeArray<ClampDistance2Data> dataList;
    // 0x040002C1
    Unity.Collections.NativeArray<ClampDistance2RootInfo> rootInfoList;
    // 0x040002C2
    Unity.Collections.NativeArray<int> rootTeamList;
    // 0x040002C3
    Unity.Collections.NativeArray<GroupData> groupList;
    // 0x040002C4
    Unity.Collections.NativeArray<TeamData> teamDataList;
    // 0x040002C5
    Unity.Collections.NativeArray<ParticleFlag> flagList;
    // 0x040002C6
    Unity.Collections.NativeArray<float> frictionList;
    // 0x040002C7
    Unity.Collections.NativeArray<Unity.Mathematics.float3> nextPosList;
    // 0x040002C8
    Unity.Collections.NativeArray<Unity.Mathematics.float3> posList;
    // 0x06000491  slot 4  RVA 0x020B11B0
    public virtual sealed void Execute(int rootIndex);
  }

namespace MagicaCloth
{
  // token 0x02000065
  public class ClampDistance2Constraint : MagicaCloth.PhysicsManagerConstraint
  {
    // 0x040002AE
    MagicaCloth.FixedChunkNativeArray<ClampDistance2Data> dataList;
    // 0x040002AF
    MagicaCloth.FixedChunkNativeArray<ClampDistance2RootInfo> rootInfoList;
    // 0x040002B0
    MagicaCloth.FixedNativeList<GroupData> groupList;
    // 0x040002B1
    MagicaCloth.FixedChunkNativeArray<int> rootTeamList;
    // 0x0600048A  slot 4  RVA 0x02781E7C
    public virtual void Create();
    // 0x0600048B  slot 6  RVA 0x02781FAC
    public virtual void Release();
    // 0x0600048C  slot 65535  RVA 0x0278206C
    public int AddGroup(int teamId, bool active, float minRatio, float maxRatio, float velocityInfluence, ClampDistance2Data[] dataArray, ClampDistance2RootInfo[] rootInfoArray);
    // 0x0600048D  slot 5  RVA 0x0278233C
    public virtual void RemoveTeam(int teamId);
    // 0x0600048E  slot 65535  RVA 0x027824CC
    public void ChangeParam(int teamId, bool active, float minRatio, float maxRatio, float velocityInfluence);
    // 0x0600048F  slot 8  RVA 0x0278265C
    public virtual Unity.Jobs.JobHandle SolverConstraint(int runCount, float dtime, float updatePower, int iteration, Unity.Jobs.JobHandle jobHandle, bool skipFrame);
    // 0x06000490  slot 65535  RVA 0x0278292C
    public void .ctor();
  }
}

  // token 0x0200006B
  public sealed struct ClampDistanceData
  {
    // 0x040002CC
    ushort vertexIndex;
    // 0x040002CD
    ushort targetVertexIndex;
    // 0x040002CE
    float length;
    // 0x06000499  slot 65535  RVA 0x020B1490
    public bool IsValid();
  }

  // token 0x0200006C
  public sealed struct GroupData
  {
    // 0x040002CF
    int teamId;
    // 0x040002D0
    int active;
    // 0x040002D1
    float minRatio;
    // 0x040002D2
    float maxRatio;
    // 0x040002D3
    float velocityInfluence;
    // 0x040002D4
    MagicaCloth.ChunkData dataChunk;
    // 0x040002D5
    MagicaCloth.ChunkData refChunk;
  }

  // token 0x0200006D
  private sealed struct ClampDistanceJob
  {
    // 0x040002D6
    bool skipFrame;
    // 0x040002D7
    int runCount;
    // 0x040002D8
    Unity.Collections.NativeArray<ClampDistanceData> clampDistanceList;
    // 0x040002D9
    Unity.Collections.NativeArray<GroupData> groupList;
    // 0x040002DA
    Unity.Collections.NativeArray<MagicaCloth.ReferenceDataIndex> refDataList;
    // 0x040002DB
    Unity.Collections.NativeArray<TeamData> teamDataList;
    // 0x040002DC
    Unity.Collections.NativeArray<int> teamIdList;
    // 0x040002DD
    Unity.Collections.NativeArray<ParticleFlag> flagList;
    // 0x040002DE
    Unity.Collections.NativeArray<Unity.Mathematics.float3> nextPosList;
    // 0x040002DF
    Unity.Collections.NativeArray<Unity.Mathematics.float3> basePosList;
    // 0x040002E0
    Unity.Collections.NativeArray<Unity.Mathematics.float3> posList;
    // 0x040002E1
    Unity.Collections.NativeArray<float> frictionList;
    // 0x0600049A  slot 4  RVA 0x020B14B0
    public virtual sealed void Execute(int index);
  }

namespace MagicaCloth
{
  // token 0x0200006A
  public class ClampDistanceConstraint : MagicaCloth.PhysicsManagerConstraint
  {
    // 0x040002C9
    MagicaCloth.FixedChunkNativeArray<ClampDistanceData> dataList;
    // 0x040002CA
    MagicaCloth.FixedChunkNativeArray<MagicaCloth.ReferenceDataIndex> refDataList;
    // 0x040002CB
    MagicaCloth.FixedNativeList<GroupData> groupList;
    // 0x06000492  slot 4  RVA 0x02782934
    public virtual void Create();
    // 0x06000493  slot 6  RVA 0x02782A24
    public virtual void Release();
    // 0x06000494  slot 65535  RVA 0x02782AC0
    public int AddGroup(int teamId, bool active, float minRatio, float maxRatio, float velocityInfluence, ClampDistanceData[] dataArray, MagicaCloth.ReferenceDataIndex[] refDataArray);
    // 0x06000495  slot 5  RVA 0x02782D24
    public virtual void RemoveTeam(int teamId);
    // 0x06000496  slot 65535  RVA 0x02782E88
    public void ChangeParam(int teamId, bool active, float minRatio, float maxRatio, float velocityInfluence);
    // 0x06000497  slot 8  RVA 0x02783018
    public virtual Unity.Jobs.JobHandle SolverConstraint(int runCount, float dtime, float updatePower, int iteration, Unity.Jobs.JobHandle jobHandle, bool skipFrame);
    // 0x06000498  slot 65535  RVA 0x02783348
    public void .ctor();
  }
}

  // token 0x0200006F
  public sealed struct GroupData
  {
    // 0x040002E3
    int teamId;
    // 0x040002E4
    int active;
    // 0x040002E5
    MagicaCloth.CurveParam limitLength;
    // 0x040002E6
    Unity.Mathematics.float3 axisRatio;
    // 0x040002E7
    float velocityInfluence;
    // 0x060004A2  slot 65535  RVA 0x020B1E10
    public bool IsAxisCheck();
  }

  // token 0x02000070
  private sealed struct ClampPositionJob
  {
    // 0x040002E8
    bool skipFrame;
    // 0x040002E9
    int runCount;
    // 0x040002EA
    float maxMoveLength;
    // 0x040002EB
    Unity.Collections.NativeArray<GroupData> clampPositionGroupList;
    // 0x040002EC
    Unity.Collections.NativeArray<TeamData> teamDataList;
    // 0x040002ED
    Unity.Collections.NativeArray<int> teamIdList;
    // 0x040002EE
    Unity.Collections.NativeArray<ParticleFlag> flagList;
    // 0x040002EF
    Unity.Collections.NativeArray<float> depthList;
    // 0x040002F0
    Unity.Collections.NativeArray<Unity.Mathematics.float3> basePosList;
    // 0x040002F1
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> baseRotList;
    // 0x040002F2
    Unity.Collections.NativeArray<float> frictionList;
    // 0x040002F3
    Unity.Collections.NativeArray<Unity.Mathematics.float3> nextPosList;
    // 0x040002F4
    Unity.Collections.NativeArray<Unity.Mathematics.float3> posList;
    // 0x060004A3  slot 4  RVA 0x020B1874
    public virtual sealed void Execute(int index);
  }

namespace MagicaCloth
{
  // token 0x0200006E
  public class ClampPositionConstraint : MagicaCloth.PhysicsManagerConstraint
  {
    // 0x040002E2
    MagicaCloth.FixedNativeList<GroupData> groupList;
    // 0x0600049B  slot 4  RVA 0x02783350
    public virtual void Create();
    // 0x0600049C  slot 6  RVA 0x027833C0
    public virtual void Release();
    // 0x0600049D  slot 65535  RVA 0x02783414
    public int AddGroup(int teamId, bool active, MagicaCloth.BezierParam limitLength, Unity.Mathematics.float3 axisRatio, float velocityInfluence);
    // 0x0600049E  slot 5  RVA 0x02783574
    public virtual void RemoveTeam(int teamId);
    // 0x0600049F  slot 65535  RVA 0x0277C294
    public void ChangeParam(int teamId, bool active, MagicaCloth.BezierParam limitLength, Unity.Mathematics.float3 axisRatio, float velocityInfluence);
    // 0x060004A0  slot 8  RVA 0x02783640
    public virtual Unity.Jobs.JobHandle SolverConstraint(int runCount, float dtime, float updatePower, int iteration, Unity.Jobs.JobHandle jobHandle, bool skipFrame);
    // 0x060004A1  slot 65535  RVA 0x027839A0
    public void .ctor();
  }
}

  // token 0x02000072
  public sealed struct ClampRotationData
  {
    // 0x040002FA
    int vertexIndex;
    // 0x040002FB
    int parentVertexIndex;
    // 0x040002FC
    Unity.Mathematics.float3 localPos;
    // 0x040002FD
    Unity.Mathematics.quaternion localRot;
    // 0x060004AB  slot 65535  RVA 0x020B1E48
    public bool IsValid();
  }

  // token 0x02000073
  public sealed struct ClampRotationRootInfo
  {
    // 0x040002FE
    ushort startIndex;
    // 0x040002FF
    ushort dataLength;
  }

  // token 0x02000074
  public sealed struct GroupData
  {
    // 0x04000300
    int teamId;
    // 0x04000301
    int active;
    // 0x04000302
    MagicaCloth.CurveParam maxAngle;
    // 0x04000303
    float velocityInfluence;
    // 0x04000304
    MagicaCloth.ChunkData dataChunk;
    // 0x04000305
    MagicaCloth.ChunkData rootInfoChunk;
  }

  // token 0x02000075
  private sealed struct ClampRotationJob
  {
    // 0x04000306
    bool skipFrame;
    // 0x04000307
    int runCount;
    // 0x04000308
    float maxMoveLength;
    // 0x04000309
    Unity.Collections.NativeArray<ClampRotationData> dataList;
    // 0x0400030A
    Unity.Collections.NativeArray<ClampRotationRootInfo> rootInfoList;
    // 0x0400030B
    Unity.Collections.NativeArray<int> rootTeamList;
    // 0x0400030C
    Unity.Collections.NativeArray<GroupData> groupList;
    // 0x0400030D
    Unity.Collections.NativeArray<TeamData> teamDataList;
    // 0x0400030E
    Unity.Collections.NativeArray<float> depthList;
    // 0x0400030F
    Unity.Collections.NativeArray<ParticleFlag> flagList;
    // 0x04000310
    Unity.Collections.NativeArray<float> frictionList;
    // 0x04000311
    Unity.Collections.NativeArray<Unity.Mathematics.float3> nextPosList;
    // 0x04000312
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> nextRotList;
    // 0x04000313
    Unity.Collections.NativeArray<Unity.Mathematics.float3> posList;
    // 0x04000314
    Unity.Collections.NativeArray<float> lengthBuffer;
    // 0x060004AC  slot 4  RVA 0x020B1E6C
    public virtual sealed void Execute(int rootIndex);
  }

namespace MagicaCloth
{
  // token 0x02000071
  public class ClampRotationConstraint : MagicaCloth.PhysicsManagerConstraint
  {
    // 0x040002F5
    MagicaCloth.FixedChunkNativeArray<ClampRotationData> dataList;
    // 0x040002F6
    MagicaCloth.FixedChunkNativeArray<ClampRotationRootInfo> rootInfoList;
    // 0x040002F7
    MagicaCloth.FixedNativeList<GroupData> groupList;
    // 0x040002F8
    MagicaCloth.FixedChunkNativeArray<int> rootTeamList;
    // 0x040002F9
    MagicaCloth.FixedChunkNativeArray<float> lengthBuffer;
    // 0x060004A4  slot 4  RVA 0x027839A8
    public virtual void Create();
    // 0x060004A5  slot 6  RVA 0x02783B18
    public virtual void Release();
    // 0x060004A6  slot 65535  RVA 0x02783BFC
    public int AddGroup(int teamId, bool active, MagicaCloth.BezierParam maxAngle, float velocityInfluence, ClampRotationData[] dataArray, ClampRotationRootInfo[] rootInfoArray);
    // 0x060004A7  slot 5  RVA 0x02783EA0
    public virtual void RemoveTeam(int teamId);
    // 0x060004A8  slot 65535  RVA 0x0278406C
    public void ChangeParam(int teamId, bool active, MagicaCloth.BezierParam maxAngle, float velocityInfluence);
    // 0x060004A9  slot 8  RVA 0x02784208
    public virtual Unity.Jobs.JobHandle SolverConstraint(int runCount, float dtime, float updatePower, int iteration, Unity.Jobs.JobHandle jobHandle, bool skipFrame);
    // 0x060004AA  slot 65535  RVA 0x02784584
    public void .ctor();
  }
}

  // token 0x02000077
  private sealed struct CollisionJob
  {
    // 0x04000315
    bool skipFrame;
    // 0x04000316
    int runCount;
    // 0x04000317
    Unity.Collections.NativeArray<ParticleFlag> flagList;
    // 0x04000318
    Unity.Collections.NativeArray<int> teamIdList;
    // 0x04000319
    Unity.Collections.NativeArray<Unity.Mathematics.float3> radiusList;
    // 0x0400031A
    Unity.Collections.NativeArray<Unity.Mathematics.float3> nextPosList;
    // 0x0400031B
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> nextRotList;
    // 0x0400031C
    Unity.Collections.NativeArray<Unity.Mathematics.float3> posList;
    // 0x0400031D
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> rotList;
    // 0x0400031E
    Unity.Collections.NativeArray<Unity.Mathematics.float3> localPosList;
    // 0x0400031F
    Unity.Collections.NativeArray<Unity.Mathematics.float3> basePosList;
    // 0x04000320
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> baseRotList;
    // 0x04000321
    Unity.Collections.NativeArray<int> transformIndexList;
    // 0x04000322
    Unity.Collections.NativeArray<int> colliderList;
    // 0x04000323
    Unity.Collections.NativeArray<Unity.Mathematics.float3> boneSclList;
    // 0x04000324
    Unity.Collections.NativeArray<TeamData> teamDataList;
    // 0x04000325
    Unity.Collections.NativeArray<float> frictionList;
    // 0x04000326
    Unity.Collections.NativeArray<int> collisionLinkIdList;
    // 0x04000327
    Unity.Collections.NativeArray<Unity.Mathematics.float3> collisionNormalList;
    // 0x060004B3  slot 4  RVA 0x020B3050
    public virtual sealed void Execute(int index);
    // 0x060004B4  slot 65535  RVA 0x020B3C6C
    private float SphereColliderDetection(Unity.Mathematics.float3 nextpos, float radius, int cindex, Unity.Mathematics.float3 normal);
    // 0x060004B5  slot 65535  RVA 0x020B35DC
    private float CapsuleColliderDetection(Unity.Mathematics.float3 nextpos, float radius, int cindex, Unity.Mathematics.float3 dir, Unity.Mathematics.float3 normal);
    // 0x060004B6  slot 65535  RVA 0x020B3418
    private float PlaneColliderDetection(Unity.Mathematics.float3 nextpos, float radius, int cindex, Unity.Mathematics.float3 normal);
  }

namespace MagicaCloth
{
  // token 0x02000076
  public class ColliderCollisionConstraint : MagicaCloth.PhysicsManagerConstraint
  {
    // 0x060004AD  slot 4  RVA 0x0295777C
    public virtual void Create();
    // 0x060004AE  slot 5  RVA 0x02957780
    public virtual void RemoveTeam(int teamId);
    // 0x060004AF  slot 65535  RVA 0x029575D4
    public void ChangeParam(int teamId, bool useCollision);
    // 0x060004B0  slot 6  RVA 0x02957784
    public virtual void Release();
    // 0x060004B1  slot 8  RVA 0x02957788
    public virtual Unity.Jobs.JobHandle SolverConstraint(int runCount, float dtime, float updatePower, int iteration, Unity.Jobs.JobHandle jobHandle, bool skipFrame);
    // 0x060004B2  slot 65535  RVA 0x02957C68
    public void .ctor();
  }
}

  // token 0x02000079
  private sealed struct CollisionExtrusionJob
  {
    // 0x04000328
    bool skipFrame;
    // 0x04000329
    int runCount;
    // 0x0400032A
    Unity.Collections.NativeArray<ParticleFlag> flagList;
    // 0x0400032B
    Unity.Collections.NativeArray<int> teamIdList;
    // 0x0400032C
    Unity.Collections.NativeArray<Unity.Mathematics.float3> nextPosList;
    // 0x0400032D
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> nextRotList;
    // 0x0400032E
    Unity.Collections.NativeArray<int> collisionLinkIdList;
    // 0x0400032F
    Unity.Collections.NativeArray<Unity.Mathematics.float3> posList;
    // 0x04000330
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> rotList;
    // 0x04000331
    Unity.Collections.NativeArray<float> frictionList;
    // 0x04000332
    Unity.Collections.NativeArray<Unity.Mathematics.float3> collisionNormalList;
    // 0x04000333
    Unity.Collections.NativeArray<TeamData> teamDataList;
    // 0x060004BC  slot 4  RVA 0x020B3EE8
    public virtual sealed void Execute(int index);
  }

namespace MagicaCloth
{
  // token 0x02000078
  public class ColliderExtrusionConstraint : MagicaCloth.PhysicsManagerConstraint
  {
    // 0x060004B7  slot 4  RVA 0x029582CC
    public virtual void Create();
    // 0x060004B8  slot 5  RVA 0x029582D0
    public virtual void RemoveTeam(int teamId);
    // 0x060004B9  slot 6  RVA 0x029582D4
    public virtual void Release();
    // 0x060004BA  slot 8  RVA 0x029582D8
    public virtual Unity.Jobs.JobHandle SolverConstraint(int runCount, float dtime, float updatePower, int iteration, Unity.Jobs.JobHandle jobHandle, bool skipFrame);
    // 0x060004BB  slot 65535  RVA 0x02958630
    public void .ctor();
  }
}

  // token 0x0200007B
  public sealed struct RotationData
  {
    // 0x04000339
    int vertexIndex;
    // 0x0400033A
    int parentVertexIndex;
    // 0x0400033B
    Unity.Mathematics.float3 localPos;
    // 0x0400033C
    Unity.Mathematics.quaternion localRot;
    // 0x060004C4  slot 65535  RVA 0x020B43A4
    public bool IsValid();
  }

  // token 0x0200007C
  public sealed struct RootInfo
  {
    // 0x0400033D
    ushort startIndex;
    // 0x0400033E
    ushort dataLength;
  }

  // token 0x0200007D
  public sealed struct GroupData
  {
    // 0x0400033F
    int teamId;
    // 0x04000340
    int useClamp;
    // 0x04000341
    int useRestore;
    // 0x04000342
    MagicaCloth.CurveParam maxAngle;
    // 0x04000343
    MagicaCloth.CurveParam restorePower;
    // 0x04000344
    float restoreVelocityInfluence;
    // 0x04000345
    MagicaCloth.ChunkData dataChunk;
    // 0x04000346
    MagicaCloth.ChunkData rootInfoChunk;
  }

  // token 0x0200007E
  private sealed struct RotationRootLineJob
  {
    // 0x04000347
    bool skipFrame;
    // 0x04000348
    float updatePower;
    // 0x04000349
    int runCount;
    // 0x0400034A
    float maxMoveSpeed;
    // 0x0400034B
    Unity.Collections.NativeArray<RotationData> dataList;
    // 0x0400034C
    Unity.Collections.NativeArray<RootInfo> rootInfoList;
    // 0x0400034D
    Unity.Collections.NativeArray<int> rootTeamList;
    // 0x0400034E
    Unity.Collections.NativeArray<GroupData> groupList;
    // 0x0400034F
    Unity.Collections.NativeArray<TeamData> teamDataList;
    // 0x04000350
    Unity.Collections.NativeArray<MagicaCloth.CurveParam> teamGravityList;
    // 0x04000351
    Unity.Collections.NativeArray<float> depthList;
    // 0x04000352
    Unity.Collections.NativeArray<ParticleFlag> flagList;
    // 0x04000353
    Unity.Collections.NativeArray<float> frictionList;
    // 0x04000354
    Unity.Collections.NativeArray<Unity.Mathematics.float3> basePosList;
    // 0x04000355
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> baseRotList;
    // 0x04000356
    Unity.Collections.NativeArray<Unity.Mathematics.float3> nextPosList;
    // 0x04000357
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> nextRotList;
    // 0x04000358
    Unity.Collections.NativeArray<Unity.Mathematics.float3> posList;
    // 0x04000359
    Unity.Collections.NativeArray<float> lengthBuffer;
    // 0x060004C5  slot 4  RVA 0x020B43C8
    public virtual sealed void Execute(int rootIndex);
    // 0x060004C6  slot 65535  RVA 0x020B5570
    private float GetRotRatio(Unity.Mathematics.float3 tv, Unity.Mathematics.float3 gravityVector, float gravity, float minRatio, float maxRatio);
  }

namespace MagicaCloth
{
  // token 0x0200007A
  public class CompositeRotationConstraint : MagicaCloth.PhysicsManagerConstraint
  {
    // 0x04000334
    MagicaCloth.FixedChunkNativeArray<RotationData> dataList;
    // 0x04000335
    MagicaCloth.FixedChunkNativeArray<RootInfo> rootInfoList;
    // 0x04000336
    MagicaCloth.FixedNativeList<GroupData> groupList;
    // 0x04000337
    MagicaCloth.FixedChunkNativeArray<int> rootTeamList;
    // 0x04000338
    MagicaCloth.FixedChunkNativeArray<float> lengthBuffer;
    // 0x060004BD  slot 4  RVA 0x02958638
    public virtual void Create();
    // 0x060004BE  slot 6  RVA 0x029587A8
    public virtual void Release();
    // 0x060004BF  slot 65535  RVA 0x0295621C
    public int AddGroup(int teamId, bool useClamp, MagicaCloth.BezierParam maxAngle, bool useRestore, MagicaCloth.BezierParam restorePower, float velocityInfluence, RotationData[] dataArray, RootInfo[] rootInfoArray);
    // 0x060004C0  slot 5  RVA 0x02958968
    public virtual void RemoveTeam(int teamId);
    // 0x060004C1  slot 65535  RVA 0x02957430
    public void ChangeParam(int teamId, bool useClamp, MagicaCloth.BezierParam maxAngle, bool useRestore, MagicaCloth.BezierParam restorePower, float velocityInfluence);
    // 0x060004C2  slot 8  RVA 0x02958B2C
    public virtual Unity.Jobs.JobHandle SolverConstraint(int runCount, float dtime, float updatePower, int iteration, Unity.Jobs.JobHandle jobHandle, bool skipFrame);
    // 0x060004C3  slot 65535  RVA 0x02958F5C
    public void .ctor();
  }
}

  // token 0x02000080
  public sealed struct EdgeCollisionData
  {
    // 0x0400035F
    ushort vindex0;
    // 0x04000360
    ushort vindex1;
    // 0x04000361
    int writeIndex0;
    // 0x04000362
    int writeIndex1;
    // 0x060004CE  slot 65535  RVA 0x020B5D34
    public bool IsValid();
  }

  // token 0x02000081
  public sealed struct GroupData
  {
    // 0x04000363
    int teamId;
    // 0x04000364
    int active;
    // 0x04000365
    float edgeRadius;
    // 0x04000366
    MagicaCloth.ChunkData dataChunk;
    // 0x04000367
    MagicaCloth.ChunkData groupIndexChunk;
    // 0x04000368
    MagicaCloth.ChunkData refDataChunk;
    // 0x04000369
    MagicaCloth.ChunkData writeDataChunk;
  }

  // token 0x02000082
  private sealed struct EdgeCollisionCalcJob
  {
    // 0x0400036A
    bool skipFrame;
    // 0x0400036B
    float updatePower;
    // 0x0400036C
    int runCount;
    // 0x0400036D
    Unity.Collections.NativeArray<GroupData> groupDataList;
    // 0x0400036E
    Unity.Collections.NativeArray<EdgeCollisionData> dataList;
    // 0x0400036F
    Unity.Collections.NativeArray<short> groupIndexList;
    // 0x04000370
    Unity.Collections.NativeArray<int> colliderList;
    // 0x04000371
    Unity.Collections.NativeArray<TeamData> teamDataList;
    // 0x04000372
    Unity.Collections.NativeArray<ParticleFlag> flagList;
    // 0x04000373
    Unity.Collections.NativeArray<Unity.Mathematics.float3> radiusList;
    // 0x04000374
    Unity.Collections.NativeArray<Unity.Mathematics.float3> posList;
    // 0x04000375
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> rotList;
    // 0x04000376
    Unity.Collections.NativeArray<Unity.Mathematics.float3> nextPosList;
    // 0x04000377
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> nextRotList;
    // 0x04000378
    Unity.Collections.NativeArray<Unity.Mathematics.float3> localPosList;
    // 0x04000379
    Unity.Collections.NativeArray<int> transformIndexList;
    // 0x0400037A
    Unity.Collections.NativeArray<Unity.Mathematics.float3> boneSclList;
    // 0x0400037B
    Unity.Collections.NativeArray<Unity.Mathematics.float3> writeBuffer;
    // 0x060004CF  slot 4  RVA 0x020B5A10
    public virtual sealed void Execute(int index);
    // 0x060004D0  slot 65535  RVA 0x020B6380
    private bool SphereColliderDetection(Unity.Mathematics.float3 nextpos0, Unity.Mathematics.float3 nextpos1, Unity.Mathematics.float3 corr0, Unity.Mathematics.float3 corr1, float radius, int cindex);
    // 0x060004D1  slot 65535  RVA 0x020B5D54
    private bool CapsuleColliderDetection(Unity.Mathematics.float3 nextpos0, Unity.Mathematics.float3 nextpos1, Unity.Mathematics.float3 corr0, Unity.Mathematics.float3 corr1, float radius, int cindex, Unity.Mathematics.float3 dir);
  }

  // token 0x02000083
  private sealed struct EdgeCollisionSumJob
  {
    // 0x0400037C
    bool skipFrame;
    // 0x0400037D
    int runCount;
    // 0x0400037E
    Unity.Collections.NativeArray<GroupData> groupDataList;
    // 0x0400037F
    Unity.Collections.NativeArray<MagicaCloth.ReferenceDataIndex> refDataList;
    // 0x04000380
    Unity.Collections.NativeArray<Unity.Mathematics.float3> writeBuffer;
    // 0x04000381
    Unity.Collections.NativeArray<TeamData> teamDataList;
    // 0x04000382
    Unity.Collections.NativeArray<int> teamIdList;
    // 0x04000383
    Unity.Collections.NativeArray<ParticleFlag> flagList;
    // 0x04000384
    Unity.Collections.NativeArray<Unity.Mathematics.float3> inoutNextPosList;
    // 0x04000385
    Unity.Collections.NativeArray<float> frictionList;
    // 0x060004D2  slot 4  RVA 0x020B66D8
    public virtual sealed void Execute(int pindex);
  }

namespace MagicaCloth
{
  // token 0x0200007F
  public class EdgeCollisionConstraint : MagicaCloth.PhysicsManagerConstraint
  {
    // 0x0400035A
    MagicaCloth.FixedChunkNativeArray<EdgeCollisionData> dataList;
    // 0x0400035B
    MagicaCloth.FixedChunkNativeArray<short> groupIndexList;
    // 0x0400035C
    MagicaCloth.FixedChunkNativeArray<MagicaCloth.ReferenceDataIndex> refDataList;
    // 0x0400035D
    MagicaCloth.FixedChunkNativeArray<Unity.Mathematics.float3> writeBuffer;
    // 0x0400035E
    MagicaCloth.FixedNativeList<GroupData> groupList;
    // 0x060004C7  slot 4  RVA 0x0295C708
    public virtual void Create();
    // 0x060004C8  slot 6  RVA 0x0295C878
    public virtual void Release();
    // 0x060004C9  slot 65535  RVA 0x0295C95C
    public int AddGroup(int teamId, bool active, float edgeRadius, EdgeCollisionData[] dataArray, MagicaCloth.ReferenceDataIndex[] refDataArray, int writeBufferCount);
    // 0x060004CA  slot 5  RVA 0x0295CC5C
    public virtual void RemoveTeam(int teamId);
    // 0x060004CB  slot 65535  RVA 0x0295CE38
    public void ChangeParam(int teamId, bool active, float edgeRadius);
    // 0x060004CC  slot 8  RVA 0x0295CFA4
    public virtual Unity.Jobs.JobHandle SolverConstraint(int runCount, float dtime, float updatePower, int iteration, Unity.Jobs.JobHandle jobHandle, bool skipFrame);
    // 0x060004CD  slot 65535  RVA 0x0295D5C4
    public void .ctor();
  }
}

  // token 0x02000085
  public sealed struct PenetrationData
  {
    // 0x0400038A
    short vertexIndex;
    // 0x0400038B
    short colliderIndex;
    // 0x0400038C
    Unity.Mathematics.float3 localPos;
    // 0x0400038D
    Unity.Mathematics.float3 localDir;
    // 0x0400038E
    float distance;
    // 0x060004DA  slot 65535  RVA 0x03934218
    public bool IsValid();
  }

  // token 0x02000086
  public sealed struct GroupData
  {
    // 0x0400038F
    int teamId;
    // 0x04000390
    int active;
    // 0x04000391
    int mode;
    // 0x04000392
    float maxDepth;
    // 0x04000393
    MagicaCloth.CurveParam radius;
    // 0x04000394
    MagicaCloth.CurveParam distance;
    // 0x04000395
    MagicaCloth.ChunkData dataChunk;
    // 0x04000396
    MagicaCloth.ChunkData refDataChunk;
    // 0x04000397
    MagicaCloth.ChunkData bonePenetrationDataChunk;
  }

  // token 0x02000087
  private sealed struct PenetrationJob
  {
    // 0x04000398
    bool skipFrame;
    // 0x04000399
    int runCount;
    // 0x0400039A
    Unity.Collections.NativeArray<GroupData> groupList;
    // 0x0400039B
    Unity.Collections.NativeArray<PenetrationData> dataList;
    // 0x0400039C
    Unity.Collections.NativeArray<MagicaCloth.ReferenceDataIndex> refDataList;
    // 0x0400039D
    Unity.Collections.NativeArray<Unity.Mathematics.float3> bonePenetrationDataList;
    // 0x0400039E
    Unity.Collections.NativeArray<ParticleFlag> flagList;
    // 0x0400039F
    Unity.Collections.NativeArray<int> teamIdList;
    // 0x040003A0
    Unity.Collections.NativeArray<Unity.Mathematics.float3> nextPosList;
    // 0x040003A1
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> nextRotList;
    // 0x040003A2
    Unity.Collections.NativeArray<int> transformIndexList;
    // 0x040003A3
    Unity.Collections.NativeArray<float> depthList;
    // 0x040003A4
    Unity.Collections.NativeArray<Unity.Mathematics.float3> basePosList;
    // 0x040003A5
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> baseRotList;
    // 0x040003A6
    Unity.Collections.NativeArray<int> colliderList;
    // 0x040003A7
    Unity.Collections.NativeArray<Unity.Mathematics.float3> bonePosList;
    // 0x040003A8
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> boneRotList;
    // 0x040003A9
    Unity.Collections.NativeArray<Unity.Mathematics.float3> boneSclList;
    // 0x040003AA
    Unity.Collections.NativeArray<TeamData> teamDataList;
    // 0x040003AB
    Unity.Collections.NativeArray<int> skinningBoneList;
    // 0x040003AC
    Unity.Collections.NativeArray<Unity.Mathematics.float3> outNextPosList;
    // 0x040003AD
    Unity.Collections.NativeArray<Unity.Mathematics.float3> posList;
    // 0x060004DB  slot 4  RVA 0x03934228
    public virtual sealed void Execute(int index);
    // 0x060004DC  slot 65535  RVA 0x039348DC
    private Unity.Mathematics.float3 InverseSpherePosition(PenetrationData data, float teamScale, Unity.Mathematics.float3 scaleDirection, float distance, int cindex, float cr);
    // 0x060004DD  slot 65535  RVA 0x03934A4C
    private Unity.Mathematics.float3 InverseSpherePenetration(Unity.Mathematics.float3 c, float cr, Unity.Mathematics.float3 nextpos);
  }

namespace MagicaCloth
{
  // token 0x02000084
  public class PenetrationConstraint : MagicaCloth.PhysicsManagerConstraint
  {
    // 0x04000386
    MagicaCloth.FixedChunkNativeArray<PenetrationData> dataList;
    // 0x04000387
    MagicaCloth.FixedChunkNativeArray<MagicaCloth.ReferenceDataIndex> refDataList;
    // 0x04000388
    MagicaCloth.FixedChunkNativeArray<Unity.Mathematics.float3> bonePenetrationDataList;
    // 0x04000389
    MagicaCloth.FixedNativeList<GroupData> groupList;
    // 0x060004D3  slot 4  RVA 0x022CF948
    public virtual void Create();
    // 0x060004D4  slot 6  RVA 0x022CFA78
    public virtual void Release();
    // 0x060004D5  slot 65535  RVA 0x022CFB38
    public int AddGroup(int teamId, bool active, PenetrationMode mode, MagicaCloth.BezierParam distance, MagicaCloth.BezierParam radius, float maxDepth, PenetrationData[] moveLimitDataList, MagicaCloth.ReferenceDataIndex[] refDataArray, Unity.Mathematics.float3[] bonePenetrationDataArray);
    // 0x060004D6  slot 5  RVA 0x022CFDA4
    public virtual void RemoveTeam(int teamId);
    // 0x060004D7  slot 65535  RVA 0x022CFF38
    public void ChangeParam(int teamId, bool active, MagicaCloth.BezierParam distance, MagicaCloth.BezierParam radius, float maxDepth);
    // 0x060004D8  slot 8  RVA 0x022D00C0
    public virtual Unity.Jobs.JobHandle SolverConstraint(int runCount, float dtime, float updatePower, int iteration, Unity.Jobs.JobHandle jobHandle, bool skipFrame);
    // 0x060004D9  slot 65535  RVA 0x022D066C
    public void .ctor();
  }
}

  // token 0x02000089
  public sealed struct RestoreDistanceData
  {
    // 0x040003B5
    ushort vertexIndex;
    // 0x040003B6
    ushort targetVertexIndex;
    // 0x040003B7
    float length;
    // 0x060004E6  slot 65535  RVA 0x0393C7A0
    public bool IsValid();
  }

  // token 0x0200008A
  public sealed struct RestoreDistanceGroupData
  {
    // 0x040003B8
    int teamId;
    // 0x040003B9
    MagicaCloth.CurveParam mass;
    // 0x040003BA
    float velocityInfluence;
    // 0x040003BB
    MagicaCloth.CurveParam structStiffness;
    // 0x040003BC
    MagicaCloth.ChunkData structDataChunk;
    // 0x040003BD
    MagicaCloth.ChunkData structRefChunk;
    // 0x040003BE
    int useBend;
    // 0x040003BF
    MagicaCloth.CurveParam bendStiffness;
    // 0x040003C0
    MagicaCloth.ChunkData bendDataChunk;
    // 0x040003C1
    MagicaCloth.ChunkData bendRefChunk;
    // 0x040003C2
    int useNear;
    // 0x040003C3
    MagicaCloth.CurveParam nearStiffness;
    // 0x040003C4
    MagicaCloth.ChunkData nearDataChunk;
    // 0x040003C5
    MagicaCloth.ChunkData nearRefChunk;
    // 0x060004E7  slot 65535  RVA 0x0393C6C8
    public bool IsValid(int type);
    // 0x060004E8  slot 65535  RVA 0x0393C768
    public MagicaCloth.CurveParam GetStiffness(int type);
    // 0x060004E9  slot 65535  RVA 0x0393C6F8
    public MagicaCloth.ChunkData GetDataChunk(int type);
    // 0x060004EA  slot 65535  RVA 0x0393C730
    public MagicaCloth.ChunkData GetRefChunk(int type);
  }

  // token 0x0200008B
  private sealed struct DistanceJob
  {
    // 0x040003C6
    float updatePower;
    // 0x040003C7
    int runCount;
    // 0x040003C8
    int type;
    // 0x040003C9
    bool skipFrame;
    // 0x040003CA
    Unity.Collections.NativeArray<RestoreDistanceData> restoreDistanceDataList;
    // 0x040003CB
    Unity.Collections.NativeArray<RestoreDistanceGroupData> restoreDistanceGroupDataList;
    // 0x040003CC
    Unity.Collections.NativeArray<MagicaCloth.ReferenceDataIndex> refDataList;
    // 0x040003CD
    Unity.Collections.NativeArray<TeamData> teamDataList;
    // 0x040003CE
    Unity.Collections.NativeArray<int> teamIdList;
    // 0x040003CF
    Unity.Collections.NativeArray<ParticleFlag> flagList;
    // 0x040003D0
    Unity.Collections.NativeArray<float> depthList;
    // 0x040003D1
    Unity.Collections.NativeArray<float> frictionList;
    // 0x040003D2
    Unity.Collections.NativeArray<Unity.Mathematics.float3> basePosList;
    // 0x040003D3
    Unity.Collections.NativeArray<Unity.Mathematics.float3> nextPosList;
    // 0x040003D4
    Unity.Collections.NativeArray<Unity.Mathematics.float3> outNextPosList;
    // 0x040003D5
    Unity.Collections.NativeArray<Unity.Mathematics.float3> posList;
    // 0x060004EB  slot 4  RVA 0x0393C1C4
    public virtual sealed void Execute(int index);
  }

namespace MagicaCloth
{
  // token 0x02000088
  public class RestoreDistanceConstraint : MagicaCloth.PhysicsManagerConstraint
  {
    // 0x040003AE
    int StructType;
    // 0x040003AF
    int BendType;
    // 0x040003B0
    int NearType;
    // 0x040003B1
    int TypeCount;
    // 0x040003B2
    MagicaCloth.FixedChunkNativeArray<RestoreDistanceData>[] dataList;
    // 0x040003B3
    MagicaCloth.FixedChunkNativeArray<MagicaCloth.ReferenceDataIndex>[] refDataList;
    // 0x040003B4
    MagicaCloth.FixedNativeList<RestoreDistanceGroupData> groupList;
    // 0x060004DE  slot 4  RVA 0x0279F2A8
    public virtual void Create();
    // 0x060004DF  slot 6  RVA 0x0279F488
    public virtual void Release();
    // 0x060004E0  slot 65535  RVA 0x0279F590
    public int AddGroup(int teamId, MagicaCloth.BezierParam mass, float velocityInfluence, MagicaCloth.BezierParam structStiffness, RestoreDistanceData[] structDataArray, MagicaCloth.ReferenceDataIndex[] structRefDataArray, bool useBend, MagicaCloth.BezierParam bendStiffness, RestoreDistanceData[] bendDataArray, MagicaCloth.ReferenceDataIndex[] bendRefDataArray, bool useNear, MagicaCloth.BezierParam nearStiffness, RestoreDistanceData[] nearDataArray, MagicaCloth.ReferenceDataIndex[] nearRefDataArray);
    // 0x060004E1  slot 5  RVA 0x0279FA44
    public virtual void RemoveTeam(int teamId);
    // 0x060004E2  slot 65535  RVA 0x0279FC5C
    public void ChangeParam(int teamId, MagicaCloth.BezierParam mass, float velocityInfluence, MagicaCloth.BezierParam structStiffness, bool useBend, MagicaCloth.BezierParam bendStiffness, bool useNear, MagicaCloth.BezierParam nearStiffness);
    // 0x060004E3  slot 7  RVA 0x0279FE38
    public virtual int GetIterationCount();
    // 0x060004E4  slot 8  RVA 0x0279FE40
    public virtual Unity.Jobs.JobHandle SolverConstraint(int runCount, float dtime, float updatePower, int iteration, Unity.Jobs.JobHandle jobHandle, bool skipFrame);
    // 0x060004E5  slot 65535  RVA 0x027A0320
    public void .ctor();
  }
}

  // token 0x0200008D
  public sealed struct RotationData
  {
    // 0x040003D9
    ushort vertexIndex;
    // 0x040003DA
    ushort targetVertexIndex;
    // 0x040003DB
    Unity.Mathematics.float3 localPos;
    // 0x060004F3  slot 65535  RVA 0x0393C7C0
    public bool IsValid();
  }

  // token 0x0200008E
  public sealed struct GroupData
  {
    // 0x040003DC
    int teamId;
    // 0x040003DD
    int active;
    // 0x040003DE
    MagicaCloth.CurveParam restorePower;
    // 0x040003DF
    float velocityInfluence;
    // 0x040003E0
    MagicaCloth.ChunkData dataChunk;
    // 0x040003E1
    MagicaCloth.ChunkData refChunk;
  }

  // token 0x0200008F
  private sealed struct RotationJob
  {
    // 0x040003E2
    bool skipFrame;
    // 0x040003E3
    float updatePower;
    // 0x040003E4
    int runCount;
    // 0x040003E5
    Unity.Collections.NativeArray<RotationData> dataList;
    // 0x040003E6
    Unity.Collections.NativeArray<GroupData> groupList;
    // 0x040003E7
    Unity.Collections.NativeArray<MagicaCloth.ReferenceDataIndex> refDataList;
    // 0x040003E8
    Unity.Collections.NativeArray<TeamData> teamDataList;
    // 0x040003E9
    Unity.Collections.NativeArray<int> teamIdList;
    // 0x040003EA
    Unity.Collections.NativeArray<ParticleFlag> flagList;
    // 0x040003EB
    Unity.Collections.NativeArray<float> depthList;
    // 0x040003EC
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> baseRotList;
    // 0x040003ED
    Unity.Collections.NativeArray<Unity.Mathematics.float3> nextPosList;
    // 0x040003EE
    Unity.Collections.NativeArray<float> frictionList;
    // 0x040003EF
    Unity.Collections.NativeArray<Unity.Mathematics.float3> outNextPosList;
    // 0x040003F0
    Unity.Collections.NativeArray<Unity.Mathematics.float3> posList;
    // 0x060004F4  slot 4  RVA 0x0393C7E0
    public virtual sealed void Execute(int index);
  }

namespace MagicaCloth
{
  // token 0x0200008C
  public class RestoreRotationConstraint : MagicaCloth.PhysicsManagerConstraint
  {
    // 0x040003D6
    MagicaCloth.FixedChunkNativeArray<RotationData> dataList;
    // 0x040003D7
    MagicaCloth.FixedChunkNativeArray<MagicaCloth.ReferenceDataIndex> refDataList;
    // 0x040003D8
    MagicaCloth.FixedNativeList<GroupData> groupList;
    // 0x060004EC  slot 4  RVA 0x027A0328
    public virtual void Create();
    // 0x060004ED  slot 6  RVA 0x027A0418
    public virtual void Release();
    // 0x060004EE  slot 65535  RVA 0x027A04B4
    public int AddGroup(int teamId, bool active, MagicaCloth.BezierParam power, float velocityInfluence, RotationData[] dataArray, MagicaCloth.ReferenceDataIndex[] refDataArray);
    // 0x060004EF  slot 5  RVA 0x027A0720
    public virtual void RemoveTeam(int teamId);
    // 0x060004F0  slot 65535  RVA 0x027A0884
    public void ChangeParam(int teamId, bool active, MagicaCloth.BezierParam power, float velocityInfluence);
    // 0x060004F1  slot 8  RVA 0x027A0A20
    public virtual Unity.Jobs.JobHandle SolverConstraint(int runCount, float dtime, float updatePower, int iteration, Unity.Jobs.JobHandle jobHandle, bool skipFrame);
    // 0x060004F2  slot 65535  RVA 0x027A0E84
    public void .ctor();
  }
}

  // token 0x02000091
  public sealed struct GroupData
  {
    // 0x040003F2
    int teamId;
    // 0x040003F3
    int active;
    // 0x040003F4
    float spring;
  }

  // token 0x02000092
  private sealed struct SpringJob
  {
    // 0x040003F5
    bool skipFrame;
    // 0x040003F6
    float updatePower;
    // 0x040003F7
    int runCount;
    // 0x040003F8
    Unity.Collections.NativeArray<GroupData> groupList;
    // 0x040003F9
    Unity.Collections.NativeArray<TeamData> teamDataList;
    // 0x040003FA
    Unity.Collections.NativeArray<int> teamIdList;
    // 0x040003FB
    Unity.Collections.NativeArray<ParticleFlag> flagList;
    // 0x040003FC
    Unity.Collections.NativeArray<Unity.Mathematics.float3> basePosList;
    // 0x040003FD
    Unity.Collections.NativeArray<Unity.Mathematics.float3> nextPosList;
    // 0x060004FC  slot 4  RVA 0x0393CF10
    public virtual sealed void Execute(int index);
  }

namespace MagicaCloth
{
  // token 0x02000090
  public class SpringConstraint : MagicaCloth.PhysicsManagerConstraint
  {
    // 0x040003F1
    MagicaCloth.FixedNativeList<GroupData> groupList;
    // 0x060004F5  slot 4  RVA 0x020A5180
    public virtual void Create();
    // 0x060004F6  slot 6  RVA 0x020A51F0
    public virtual void Release();
    // 0x060004F7  slot 65535  RVA 0x020A5244
    public int AddGroup(int teamId, bool active, float spring);
    // 0x060004F8  slot 5  RVA 0x020A533C
    public virtual void RemoveTeam(int teamId);
    // 0x060004F9  slot 65535  RVA 0x020A5408
    public void ChangeParam(int teamId, bool active, float spring);
    // 0x060004FA  slot 8  RVA 0x020A5538
    public virtual Unity.Jobs.JobHandle SolverConstraint(int runCount, float dtime, float updatePower, int iteration, Unity.Jobs.JobHandle jobHandle, bool skipFrame);
    // 0x060004FB  slot 65535  RVA 0x020A57AC
    public void .ctor();
  }
}

  // token 0x02000094
  public sealed struct TriangleBendData
  {
    // 0x04000403
    int vindex0;
    // 0x04000404
    int vindex1;
    // 0x04000405
    int vindex2;
    // 0x04000406
    int vindex3;
    // 0x04000407
    float restAngle;
    // 0x04000408
    float direction;
    // 0x04000409
    float depth;
    // 0x0400040A
    int writeIndex0;
    // 0x0400040B
    int writeIndex1;
    // 0x0400040C
    int writeIndex2;
    // 0x0400040D
    int writeIndex3;
    // 0x06000504  slot 65535  RVA 0x0393DFA4
    public bool IsValid();
    // 0x06000505  slot 65535  RVA 0x0393DFC8
    public bool IsPositionBend();
  }

  // token 0x02000095
  public sealed struct TriangleBendGroupData
  {
    // 0x0400040E
    int teamId;
    // 0x0400040F
    int active;
    // 0x04000410
    int algorithm;
    // 0x04000411
    MagicaCloth.CurveParam stiffness;
    // 0x04000412
    MagicaCloth.ChunkData dataChunk;
    // 0x04000413
    MagicaCloth.ChunkData groupIndexChunk;
    // 0x04000414
    MagicaCloth.ChunkData refDataChunk;
    // 0x04000415
    MagicaCloth.ChunkData writeDataChunk;
  }

  // token 0x02000096
  private sealed struct TriangleBendCalcJob
  {
    // 0x04000416
    bool skipFrame;
    // 0x04000417
    float updatePower;
    // 0x04000418
    int runCount;
    // 0x04000419
    Unity.Collections.NativeArray<TriangleBendGroupData> triangleBendGroupDataList;
    // 0x0400041A
    Unity.Collections.NativeArray<TriangleBendData> triangleBendList;
    // 0x0400041B
    Unity.Collections.NativeArray<short> groupIndexList;
    // 0x0400041C
    Unity.Collections.NativeArray<TeamData> teamDataList;
    // 0x0400041D
    Unity.Collections.NativeArray<Unity.Mathematics.float3> nextPosList;
    // 0x0400041E
    Unity.Collections.NativeArray<Unity.Mathematics.float3> basePosList;
    // 0x0400041F
    Unity.Collections.NativeArray<Unity.Mathematics.float3> writeBuffer;
    // 0x06000506  slot 4  RVA 0x0393D4E8
    public virtual sealed void Execute(int index);
  }

  // token 0x02000097
  private sealed struct TriangleBendSumJob
  {
    // 0x04000420
    bool skipFrame;
    // 0x04000421
    int runCount;
    // 0x04000422
    Unity.Collections.NativeArray<TriangleBendGroupData> triangleBendGroupDataList;
    // 0x04000423
    Unity.Collections.NativeArray<MagicaCloth.ReferenceDataIndex> refDataList;
    // 0x04000424
    Unity.Collections.NativeArray<Unity.Mathematics.float3> writeBuffer;
    // 0x04000425
    Unity.Collections.NativeArray<TeamData> teamDataList;
    // 0x04000426
    Unity.Collections.NativeArray<int> teamIdList;
    // 0x04000427
    Unity.Collections.NativeArray<ParticleFlag> flagList;
    // 0x04000428
    Unity.Collections.NativeArray<Unity.Mathematics.float3> inoutNextPosList;
    // 0x04000429
    Unity.Collections.NativeArray<Unity.Mathematics.float3> posList;
    // 0x06000507  slot 4  RVA 0x0393DFD4
    public virtual sealed void Execute(int pindex);
  }

namespace MagicaCloth
{
  // token 0x02000093
  public class TriangleBendConstraint : MagicaCloth.PhysicsManagerConstraint
  {
    // 0x040003FE
    MagicaCloth.FixedChunkNativeArray<TriangleBendData> dataList;
    // 0x040003FF
    MagicaCloth.FixedChunkNativeArray<short> groupIndexList;
    // 0x04000400
    MagicaCloth.FixedChunkNativeArray<MagicaCloth.ReferenceDataIndex> refDataList;
    // 0x04000401
    MagicaCloth.FixedChunkNativeArray<Unity.Mathematics.float3> writeBuffer;
    // 0x04000402
    MagicaCloth.FixedNativeList<TriangleBendGroupData> groupList;
    // 0x060004FD  slot 4  RVA 0x020A6718
    public virtual void Create();
    // 0x060004FE  slot 6  RVA 0x020A6888
    public virtual void Release();
    // 0x060004FF  slot 65535  RVA 0x020A696C
    public int AddGroup(int teamId, bool active, Algorithm algorithm, MagicaCloth.BezierParam stiffness, TriangleBendData[] dataArray, MagicaCloth.ReferenceDataIndex[] refDataArray, int writeBufferCount);
    // 0x06000500  slot 5  RVA 0x020A6C6C
    public virtual void RemoveTeam(int teamId);
    // 0x06000501  slot 65535  RVA 0x020A6E48
    public void ChangeParam(int teamId, bool active, MagicaCloth.BezierParam stiffness);
    // 0x06000502  slot 8  RVA 0x020A6FBC
    public virtual Unity.Jobs.JobHandle SolverConstraint(int runCount, float dtime, float updatePower, int iteration, Unity.Jobs.JobHandle jobHandle, bool skipFrame);
    // 0x06000503  slot 65535  RVA 0x020A73EC
    public void .ctor();
  }
}

  // token 0x02000099
  public sealed struct TwistData
  {
    // 0x0400042D
    ushort vertexIndex0;
    // 0x0400042E
    ushort vertexIndex1;
    // 0x0600050F  slot 65535  RVA 0x0393E6C8
    public bool IsValid();
  }

  // token 0x0200009A
  public sealed struct GroupData
  {
    // 0x0400042F
    int teamId;
    // 0x04000430
    int active;
    // 0x04000431
    float recoveryPower;
    // 0x04000432
    MagicaCloth.ChunkData dataChunk;
    // 0x04000433
    MagicaCloth.ChunkData refChunk;
  }

  // token 0x0200009B
  private sealed struct TwistJob2
  {
    // 0x04000434
    bool skipFrame;
    // 0x04000435
    int runCount;
    // 0x04000436
    float updatePower;
    // 0x04000437
    Unity.Collections.NativeArray<TwistData> dataList;
    // 0x04000438
    Unity.Collections.NativeArray<MagicaCloth.ReferenceDataIndex> refDataList;
    // 0x04000439
    Unity.Collections.NativeArray<GroupData> groupList;
    // 0x0400043A
    Unity.Collections.NativeArray<TeamData> teamDataList;
    // 0x0400043B
    Unity.Collections.NativeArray<int> teamIdList;
    // 0x0400043C
    Unity.Collections.NativeArray<ParticleFlag> flagList;
    // 0x0400043D
    Unity.Collections.NativeArray<Unity.Mathematics.float3> basePosList;
    // 0x0400043E
    Unity.Collections.NativeArray<Unity.Mathematics.float3> nextPosList;
    // 0x0400043F
    Unity.Collections.NativeArray<float> frictionList;
    // 0x04000440
    Unity.Collections.NativeArray<Unity.Mathematics.float3> outNextPosList;
    // 0x04000441
    Unity.Collections.NativeArray<Unity.Mathematics.float3> posList;
    // 0x06000510  slot 4  RVA 0x0393E6E8
    public virtual sealed void Execute(int index);
  }

namespace MagicaCloth
{
  // token 0x02000098
  public class TwistConstraint : MagicaCloth.PhysicsManagerConstraint
  {
    // 0x0400042A
    MagicaCloth.FixedChunkNativeArray<TwistData> dataList;
    // 0x0400042B
    MagicaCloth.FixedChunkNativeArray<MagicaCloth.ReferenceDataIndex> refDataList;
    // 0x0400042C
    MagicaCloth.FixedNativeList<GroupData> groupList;
    // 0x06000508  slot 4  RVA 0x020A7B4C
    public virtual void Create();
    // 0x06000509  slot 6  RVA 0x020A7C3C
    public virtual void Release();
    // 0x0600050A  slot 65535  RVA 0x020A7CD8
    public int AddGroup(int teamId, bool active, float recoveryPower, TwistData[] dataArray, MagicaCloth.ReferenceDataIndex[] refArray);
    // 0x0600050B  slot 5  RVA 0x020A7EA4
    public virtual void RemoveTeam(int teamId);
    // 0x0600050C  slot 65535  RVA 0x020A8008
    public void ChangeParam(int teamId, bool active, float recoveryPower);
    // 0x0600050D  slot 8  RVA 0x020A8170
    public virtual Unity.Jobs.JobHandle SolverConstraint(int runCount, float dtime, float updatePower, int iteration, Unity.Jobs.JobHandle jobHandle, bool skipFrame);
    // 0x0600050E  slot 65535  RVA 0x020A8520
    public void .ctor();
  }
}

  // token 0x0200009D
  public sealed struct VolumeData
  {
    // 0x04000447
    int vindex0;
    // 0x04000448
    int vindex1;
    // 0x04000449
    int vindex2;
    // 0x0400044A
    int vindex3;
    // 0x0400044B
    Unity.Mathematics.float3x3 ivMat;
    // 0x0400044C
    float depth;
    // 0x0400044D
    int direction;
    // 0x0400044E
    int writeIndex0;
    // 0x0400044F
    int writeIndex1;
    // 0x04000450
    int writeIndex2;
    // 0x04000451
    int writeIndex3;
    // 0x06000519  slot 65535  RVA 0x039409E8
    public bool IsValid();
  }

  // token 0x0200009E
  public sealed struct GroupData
  {
    // 0x04000452
    int teamId;
    // 0x04000453
    int active;
    // 0x04000454
    MagicaCloth.CurveParam stretchStiffness;
    // 0x04000455
    MagicaCloth.CurveParam shearStiffness;
    // 0x04000456
    MagicaCloth.ChunkData dataChunk;
    // 0x04000457
    MagicaCloth.ChunkData groupIndexChunk;
    // 0x04000458
    MagicaCloth.ChunkData refDataChunk;
    // 0x04000459
    MagicaCloth.ChunkData writeDataChunk;
  }

  // token 0x0200009F
  private sealed struct VolumeCalcJob
  {
    // 0x0400045A
    bool skipFrame;
    // 0x0400045B
    float updatePower;
    // 0x0400045C
    int runCount;
    // 0x0400045D
    Unity.Collections.NativeArray<GroupData> groupDataList;
    // 0x0400045E
    Unity.Collections.NativeArray<VolumeData> dataList;
    // 0x0400045F
    Unity.Collections.NativeArray<short> groupIndexList;
    // 0x04000460
    Unity.Collections.NativeArray<TeamData> teamDataList;
    // 0x04000461
    Unity.Collections.NativeArray<Unity.Mathematics.float3> nextPosList;
    // 0x04000462
    Unity.Collections.NativeArray<Unity.Mathematics.float3> writeBuffer;
    // 0x0600051A  slot 4  RVA 0x039401F0
    public virtual sealed void Execute(int index);
  }

  // token 0x020000A0
  private sealed struct VolumeSumJob
  {
    // 0x04000463
    bool skipFrame;
    // 0x04000464
    int runCount;
    // 0x04000465
    Unity.Collections.NativeArray<GroupData> groupDataList;
    // 0x04000466
    Unity.Collections.NativeArray<MagicaCloth.ReferenceDataIndex> refDataList;
    // 0x04000467
    Unity.Collections.NativeArray<Unity.Mathematics.float3> writeBuffer;
    // 0x04000468
    Unity.Collections.NativeArray<TeamData> teamDataList;
    // 0x04000469
    Unity.Collections.NativeArray<int> teamIdList;
    // 0x0400046A
    Unity.Collections.NativeArray<ParticleFlag> flagList;
    // 0x0400046B
    Unity.Collections.NativeArray<Unity.Mathematics.float3> inoutNextPosList;
    // 0x0600051B  slot 4  RVA 0x03940A0C
    public virtual sealed void Execute(int pindex);
  }

namespace MagicaCloth
{
  // token 0x0200009C
  public class VolumeConstraint : MagicaCloth.PhysicsManagerConstraint
  {
    // 0x04000442
    MagicaCloth.FixedChunkNativeArray<VolumeData> dataList;
    // 0x04000443
    MagicaCloth.FixedChunkNativeArray<short> groupIndexList;
    // 0x04000444
    MagicaCloth.FixedChunkNativeArray<MagicaCloth.ReferenceDataIndex> refDataList;
    // 0x04000445
    MagicaCloth.FixedChunkNativeArray<Unity.Mathematics.float3> writeBuffer;
    // 0x04000446
    MagicaCloth.FixedNativeList<GroupData> groupList;
    // 0x06000511  slot 4  RVA 0x020AD7BC
    public virtual void Create();
    // 0x06000512  slot 6  RVA 0x020AD92C
    public virtual void Release();
    // 0x06000513  slot 65535  RVA 0x020ADA10
    public int AddGroup(int teamId, bool active, MagicaCloth.BezierParam stretchStiffness, MagicaCloth.BezierParam shearStiffness, VolumeData[] dataArray, MagicaCloth.ReferenceDataIndex[] refDataArray, int writeBufferCount);
    // 0x06000514  slot 5  RVA 0x020ADD04
    public virtual void RemoveTeam(int teamId);
    // 0x06000515  slot 65535  RVA 0x020ADED0
    public void ChangeParam(int teamId, bool active, MagicaCloth.BezierParam stretchStiffness, MagicaCloth.BezierParam shearStiffness);
    // 0x06000516  slot 7  RVA 0x020AE060
    public virtual int GetIterationCount();
    // 0x06000517  slot 8  RVA 0x020AE068
    public virtual Unity.Jobs.JobHandle SolverConstraint(int runCount, float dtime, float updatePower, int iteration, Unity.Jobs.JobHandle jobHandle, bool skipFrame);
    // 0x06000518  slot 65535  RVA 0x020AE424
    public void .ctor();
  }
}

namespace MagicaCloth
{
  // token 0x020000A1
  public sealed struct CurveParam
  {
    // 0x0400046C
    float sval;
    // 0x0400046D
    float eval;
    // 0x0400046E
    float cval;
    // 0x0400046F
    int useCurve;
    // 0x0600051C  slot 65535  RVA 0x02959EAC
    public void .ctor(float value);
    // 0x0600051D  slot 65535  RVA 0x02959EB8
    public void .ctor(float svalue, float evalue);
    // 0x0600051E  slot 65535  RVA 0x02959EC4
    public void .ctor(MagicaCloth.BezierParam bezier);
    // 0x0600051F  slot 65535  RVA 0x0295888C
    public void Setup(MagicaCloth.BezierParam bezier);
    // 0x06000520  slot 65535  RVA 0x02959ECC
    public float Evaluate(float t);
  }
}

namespace MagicaCloth
{
  // token 0x020000A2
  public interface BaseComponent : UnityEngine.MonoBehaviour
  {
    // 0x06000521  slot 4  no body
    public virtual MagicaCloth.ComponentType GetComponentType();
    // 0x06000522  slot 65535  RVA 0x0277F0BC
    protected void .ctor();
  }
}

namespace MagicaCloth
{
  // token 0x020000A3
  public sealed enum ComponentType
  {
    // 0x04000470
    int value__;
    // 0x04000471
    MagicaCloth.ComponentType None;
    // 0x04000472
    MagicaCloth.ComponentType SphereCollider;
    // 0x04000473
    MagicaCloth.ComponentType CapsuleCollider;
    // 0x04000474
    MagicaCloth.ComponentType PlaneCollider;
    // 0x04000475
    MagicaCloth.ComponentType DirectionalWind;
    // 0x04000476
    MagicaCloth.ComponentType AreaWind;
    // 0x04000477
    MagicaCloth.ComponentType RenderDeformer;
    // 0x04000478
    MagicaCloth.ComponentType VirtualDeformer;
    // 0x04000479
    MagicaCloth.ComponentType BoneCloth;
    // 0x0400047A
    MagicaCloth.ComponentType BoneSpring;
    // 0x0400047B
    MagicaCloth.ComponentType MeshCloth;
    // 0x0400047C
    MagicaCloth.ComponentType MeshSpring;
    // 0x0400047D
    MagicaCloth.ComponentType Avatar;
    // 0x0400047E
    MagicaCloth.ComponentType AvatarParts;
  }
}

namespace MagicaCloth
{
  // token 0x020000A4
  public interface PhysicsManagerAccess
  {
    // 0x0400047F
    MagicaCloth.MagicaPhysicsManager manager;
    // 0x06000523  slot 65535  RVA 0x022D068C
    public MagicaCloth.UpdateTimeManager get_UpdateTime();
    // 0x06000524  slot 65535  RVA 0x022D06A8
    protected MagicaCloth.PhysicsManagerParticleData get_Particle();
    // 0x06000525  slot 65535  RVA 0x022D06C4
    protected MagicaCloth.PhysicsManagerBoneData get_Bone();
    // 0x06000526  slot 65535  RVA 0x022D06E0
    protected MagicaCloth.PhysicsManagerMeshData get_Mesh();
    // 0x06000527  slot 65535  RVA 0x022D06FC
    protected MagicaCloth.PhysicsManagerTeamData get_Team();
    // 0x06000528  slot 65535  RVA 0x022D0718
    protected MagicaCloth.PhysicsManagerWindData get_Wind();
    // 0x06000529  slot 65535  RVA 0x022D0734
    protected MagicaCloth.PhysicsManagerComponent get_Component();
    // 0x0600052A  slot 65535  RVA 0x022D0750
    protected MagicaCloth.PhysicsManagerCompute get_Compute();
    // 0x0600052B  slot 65535  RVA 0x022D076C
    public void SetParent(MagicaCloth.MagicaPhysicsManager manager);
    // 0x0600052C  slot 5  no body
    public virtual void Create();
    // 0x0600052D  slot 6  no body
    public virtual void Dispose();
    // 0x0600052E  slot 65535  RVA 0x022D0774
    protected void .ctor();
    // 0x170000E2
    public T UpdateTime { get; set; }
    // 0x170000E3
    public T Particle { get; set; }
    // 0x170000E4
    public T Bone { get; set; }
    // 0x170000E5
    public T Mesh { get; set; }
    // 0x170000E6
    public T Team { get; set; }
    // 0x170000E7
    public T Wind { get; set; }
    // 0x170000E8
    public T Component { get; set; }
    // 0x170000E9
    public T Compute { get; set; }
  }
}

  // token 0x020000A6
  private sealed struct RestoreBoneJob
  {
    // 0x0400049A
    bool fixedUpdate;
    // 0x0400049B
    Unity.Collections.NativeArray<short> boneUnityPhysicsList;
    // 0x0400049C
    Unity.Collections.NativeArray<byte> boneFlagList;
    // 0x0400049D
    Unity.Collections.NativeArray<Unity.Mathematics.float3> restoreBoneLocalPosList;
    // 0x0400049E
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> restoreBoneLocalRotList;
    // 0x0400049F
    Unity.Collections.NativeArray<int> restoreBoneIndexList;
    // 0x06000544  slot 4  RVA 0x03935AEC
    public virtual sealed void Execute(int index, UnityEngine.Jobs.TransformAccess transform);
  }

  // token 0x020000A7
  private sealed struct ReadBoneJob0
  {
    // 0x040004A0
    int fixedUpdateCount;
    // 0x040004A1
    Unity.Collections.NativeArray<Unity.Mathematics.float3> bonePosList;
    // 0x040004A2
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> boneRotList;
    // 0x040004A3
    Unity.Collections.NativeArray<Unity.Mathematics.float3> boneSclList;
    // 0x040004A4
    Unity.Collections.NativeArray<Unity.Mathematics.float3> basePosList;
    // 0x040004A5
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> baseRotList;
    // 0x040004A6
    Unity.Collections.NativeArray<Unity.Mathematics.float3> futurePosList;
    // 0x040004A7
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> futureRotList;
    // 0x040004A8
    Unity.Collections.NativeArray<short> boneUnityPhysicsList;
    // 0x040004A9
    Unity.Collections.NativeArray<byte> boneFlagList;
    // 0x06000545  slot 4  RVA 0x03934E78
    public virtual sealed void Execute(int index, UnityEngine.Jobs.TransformAccess transform);
  }

  // token 0x020000A8
  private sealed struct ReadBoneJob1
  {
    // 0x040004AA
    int fixedUpdateCount;
    // 0x040004AB
    float normalFutureRatio;
    // 0x040004AC
    float fixedFutureRatio;
    // 0x040004AD
    float normalDeltaTime;
    // 0x040004AE
    float fixedDeltaTime;
    // 0x040004AF
    Unity.Collections.NativeArray<Unity.Mathematics.float3> bonePosList;
    // 0x040004B0
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> boneRotList;
    // 0x040004B1
    Unity.Collections.NativeArray<Unity.Mathematics.float3> boneSclList;
    // 0x040004B2
    Unity.Collections.NativeArray<Unity.Mathematics.float3> basePosList;
    // 0x040004B3
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> baseRotList;
    // 0x040004B4
    Unity.Collections.NativeArray<short> boneUnityPhysicsList;
    // 0x040004B5
    Unity.Collections.NativeArray<Unity.Mathematics.float3> futurePosList;
    // 0x040004B6
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> futureRotList;
    // 0x040004B7
    Unity.Collections.NativeArray<byte> boneFlagList;
    // 0x06000546  slot 4  RVA 0x039351B4
    public virtual sealed void Execute(int index, UnityEngine.Jobs.TransformAccess transform);
  }

  // token 0x020000A9
  private sealed struct ConvertWorldToLocalJob
  {
    // 0x040004B8
    Unity.Collections.NativeArray<int> writeBoneIndexList;
    // 0x040004B9
    Unity.Collections.NativeArray<byte> boneFlagList;
    // 0x040004BA
    Unity.Collections.NativeArray<Unity.Mathematics.float3> bonePosList;
    // 0x040004BB
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> boneRotList;
    // 0x040004BC
    Unity.Collections.NativeArray<Unity.Mathematics.float3> boneSclList;
    // 0x040004BD
    Unity.Collections.NativeArray<int> boneParentIndexList;
    // 0x040004BE
    Unity.Collections.NativeArray<Unity.Mathematics.float3> writeBonePosList;
    // 0x040004BF
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> writeBoneRotList;
    // 0x06000547  slot 4  RVA 0x03934B68
    public virtual sealed void Execute(int index);
  }

  // token 0x020000AA
  private sealed struct WriteBontToTransformJob2
  {
    // 0x040004C0
    int fixedUpdateCount;
    // 0x040004C1
    Unity.Collections.NativeArray<byte> boneFlagList;
    // 0x040004C2
    Unity.Collections.NativeArray<int> writeBoneIndexList;
    // 0x040004C3
    Unity.Collections.NativeArray<int> boneParentIndexList;
    // 0x040004C4
    Unity.Collections.NativeArray<Unity.Mathematics.float3> writeBonePosList;
    // 0x040004C5
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> writeBoneRotList;
    // 0x040004C6
    Unity.Collections.NativeArray<short> boneUnityPhysicsList;
    // 0x06000548  slot 4  RVA 0x03935BAC
    public virtual sealed void Execute(int index, UnityEngine.Jobs.TransformAccess transform);
  }

  // token 0x020000AB
  private sealed struct CopyBoneJob0
  {
    // 0x040004C7
    Unity.Collections.NativeArray<Unity.Mathematics.float3> bonePosList;
    // 0x040004C8
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> boneRotList;
    // 0x040004C9
    Unity.Collections.NativeArray<Unity.Mathematics.float3> backBonePosList;
    // 0x040004CA
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> backBoneRotList;
    // 0x06000549  slot 4  RVA 0x03934DF8
    public virtual sealed void Execute(int index);
  }

  // token 0x020000AC
  private sealed struct CopyBoneJob1
  {
    // 0x040004CB
    Unity.Collections.NativeArray<int> writeBoneIndexList;
    // 0x040004CC
    Unity.Collections.NativeArray<int> backWriteBoneIndexList;
    // 0x0600054A  slot 4  RVA 0x03934E50
    public virtual sealed void Execute(int index);
  }

  // token 0x020000AD
  private sealed struct CopyBoneJob2
  {
    // 0x040004CD
    Unity.Collections.NativeArray<byte> boneFlagList;
    // 0x040004CE
    Unity.Collections.NativeArray<byte> backBoneFlagList;
    // 0x0600054B  slot 4  RVA 0x03934E64
    public virtual sealed void Execute(int index);
  }

namespace MagicaCloth
{
  // token 0x020000A5
  public class PhysicsManagerBoneData : MagicaCloth.PhysicsManagerAccess
  {
    // 0x04000480
    byte Flag_Reset;
    // 0x04000481
    byte Flag_Restore;
    // 0x04000482
    byte Flag_Write;
    // 0x04000483
    MagicaCloth.FixedTransformAccessArray boneList;
    // 0x04000484
    MagicaCloth.FixedNativeList<byte> boneFlagList;
    // 0x04000485
    MagicaCloth.FixedNativeList<Unity.Mathematics.float3> bonePosList;
    // 0x04000486
    MagicaCloth.FixedNativeList<Unity.Mathematics.quaternion> boneRotList;
    // 0x04000487
    MagicaCloth.FixedNativeList<Unity.Mathematics.float3> boneSclList;
    // 0x04000488
    MagicaCloth.FixedNativeList<int> boneParentIndexList;
    // 0x04000489
    MagicaCloth.FixedNativeList<Unity.Mathematics.float3> basePosList;
    // 0x0400048A
    MagicaCloth.FixedNativeList<Unity.Mathematics.quaternion> baseRotList;
    // 0x0400048B
    MagicaCloth.FixedNativeList<short> boneUnityPhysicsList;
    // 0x0400048C
    MagicaCloth.FixedNativeList<Unity.Mathematics.float3> futurePosList;
    // 0x0400048D
    MagicaCloth.FixedNativeList<Unity.Mathematics.quaternion> futureRotList;
    // 0x0400048E
    MagicaCloth.FixedTransformAccessArray restoreBoneList;
    // 0x0400048F
    MagicaCloth.FixedNativeList<Unity.Mathematics.float3> restoreBoneLocalPosList;
    // 0x04000490
    MagicaCloth.FixedNativeList<Unity.Mathematics.quaternion> restoreBoneLocalRotList;
    // 0x04000491
    MagicaCloth.FixedNativeList<int> restoreBoneIndexList;
    // 0x04000492
    MagicaCloth.FixedTransformAccessArray writeBoneList;
    // 0x04000493
    MagicaCloth.FixedNativeList<int> writeBoneIndexList;
    // 0x04000494
    MagicaCloth.ExNativeMultiHashMap<int, int> writeBoneParticleIndexMap;
    // 0x04000495
    System.Collections.Generic.Dictionary<int, int> boneToWriteIndexDict;
    // 0x04000496
    MagicaCloth.FixedNativeList<Unity.Mathematics.float3> writeBonePosList;
    // 0x04000497
    MagicaCloth.FixedNativeList<Unity.Mathematics.quaternion> writeBoneRotList;
    // 0x04000498
    bool <hasBoneChanged>k__BackingField;
    // 0x04000499
    UnityEngine.Profiling.CustomSampler <SamplerReadBoneScale>k__BackingField;
    // 0x0600052F  slot 65535  RVA 0x022D077C
    public bool get_hasBoneChanged();
    // 0x06000530  slot 65535  RVA 0x022D0784
    private void set_hasBoneChanged(bool value);
    // 0x06000531  slot 65535  RVA 0x022D0790
    private UnityEngine.Profiling.CustomSampler get_SamplerReadBoneScale();
    // 0x06000532  slot 65535  RVA 0x022D0798
    private void set_SamplerReadBoneScale(UnityEngine.Profiling.CustomSampler value);
    // 0x06000533  slot 5  RVA 0x022D07A0
    public virtual void Create();
    // 0x06000534  slot 6  RVA 0x022D0B34
    public virtual void Dispose();
    // 0x06000535  slot 65535  RVA 0x022D0D34
    public int AddRestoreBone(UnityEngine.Transform target, Unity.Mathematics.float3 lpos, Unity.Mathematics.quaternion lrot, int boneIndex);
    // 0x06000536  slot 65535  RVA 0x022D0E84
    public void RemoveRestoreBone(int restoreBoneIndex);
    // 0x06000537  slot 65535  RVA 0x022D0F70
    public int get_RestoreBoneCount();
    // 0x06000538  slot 65535  RVA 0x022D0F8C
    public int AddBone(UnityEngine.Transform target, int pindex, bool addParent);
    // 0x06000539  slot 65535  RVA 0x022D14CC
    public bool RemoveBone(int boneIndex, int pindex);
    // 0x0600053A  slot 65535  RVA 0x022D17F8
    public void ChangeUnityPhysicsCount(int boneIndex, bool sw);
    // 0x0600053B  slot 65535  RVA 0x022D1898
    public void ResetFuturePrediction(int boneIndex);
    // 0x0600053C  slot 65535  RVA 0x022D192C
    public int get_ReadBoneCount();
    // 0x0600053D  slot 65535  RVA 0x022D1948
    public int get_WriteBoneCount();
    // 0x0600053E  slot 65535  RVA 0x022D1964
    public void ResetBoneFromTransform(bool fixedUpdate);
    // 0x0600053F  slot 65535  RVA 0x022D1C54
    public void ReadBoneFromTransform();
    // 0x06000540  slot 65535  RVA 0x022D228C
    public void ConvertWorldToLocal();
    // 0x06000541  slot 65535  RVA 0x022D247C
    public void WriteBoneToTransform(int bufferIndex);
    // 0x06000542  slot 65535  RVA 0x022D276C
    public void CopyBoneBuffer();
    // 0x06000543  slot 65535  RVA 0x022D29FC
    public void .ctor();
    // 0x170000EA
    public T hasBoneChanged { get; set; }
    // 0x170000EB
    public T SamplerReadBoneScale { get; set; }
    // 0x170000EC
    public T RestoreBoneCount { get; set; }
    // 0x170000ED
    public ArrayType ReadBoneCount { get; set; }
    // 0x170000EE
    public FieldType WriteBoneCount { get; set; }
  }
}

namespace MagicaCloth
{
  // token 0x020000AE
  public class PhysicsManagerComponent : MagicaCloth.PhysicsManagerAccess
  {
    // 0x040004CF
    System.Collections.Generic.HashSet<MagicaCloth.CoreComponent> componentSet;
    // 0x040004D0
    System.Collections.Generic.HashSet<MagicaCloth.ParticleComponent> dataUpdateParticleSet;
    // 0x0600054C  slot 5  RVA 0x022D2A74
    public virtual void Create();
    // 0x0600054D  slot 6  RVA 0x022D2A78
    public virtual void Dispose();
    // 0x0600054E  slot 65535  RVA 0x022D2A7C
    public int get_ComponentCount();
    // 0x0600054F  slot 65535  RVA 0x022D2AC8
    public void ComponentAction(System.Action<MagicaCloth.CoreComponent> act);
    // 0x06000550  slot 65535  RVA 0x022D2C58
    public void UpdateComponentStatus();
    // 0x06000551  slot 65535  RVA 0x022D2E04
    public void UpdateComponentStatusIndividual();
    // 0x06000552  slot 65535  RVA 0x022D2FAC
    public void AddComponent(MagicaCloth.CoreComponent comp);
    // 0x06000553  slot 65535  RVA 0x022D3010
    public void RemoveComponent(MagicaCloth.CoreComponent comp);
    // 0x06000554  slot 65535  RVA 0x022CF488
    internal void ReserveDataUpdateParticleComponent(MagicaCloth.ParticleComponent comp);
    // 0x06000555  slot 65535  RVA 0x022D30B0
    internal void DataUpdateParticleComponent();
    // 0x06000556  slot 65535  RVA 0x022D3204
    public void .ctor();
    // 0x170000EF
    public T ComponentCount { get; set; }
  }
}

  // token 0x020000B0
  private sealed struct ForceAndVelocityJob
  {
    // 0x040004EE
    float updateDeltaTime;
    // 0x040004EF
    float updatePower;
    // 0x040004F0
    int runCount;
    // 0x040004F1
    Unity.Collections.NativeArray<TeamData> teamDataList;
    // 0x040004F2
    Unity.Collections.NativeArray<MagicaCloth.CurveParam> teamMassList;
    // 0x040004F3
    Unity.Collections.NativeArray<MagicaCloth.CurveParam> teamGravityList;
    // 0x040004F4
    Unity.Collections.NativeArray<MagicaCloth.CurveParam> teamDragList;
    // 0x040004F5
    Unity.Collections.NativeArray<MagicaCloth.CurveParam> teamDepthInfluenceList;
    // 0x040004F6
    Unity.Collections.NativeArray<WindInfo> teamWindInfoList;
    // 0x040004F7
    Unity.Collections.NativeArray<ParticleFlag> flagList;
    // 0x040004F8
    Unity.Collections.NativeArray<int> teamIdList;
    // 0x040004F9
    Unity.Collections.NativeArray<float> depthList;
    // 0x040004FA
    Unity.Collections.NativeArray<Unity.Mathematics.float3> snapBasePosList;
    // 0x040004FB
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> snapBaseRotList;
    // 0x040004FC
    Unity.Collections.NativeArray<Unity.Mathematics.float3> basePosList;
    // 0x040004FD
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> baseRotList;
    // 0x040004FE
    Unity.Collections.NativeArray<Unity.Mathematics.float3> oldBasePosList;
    // 0x040004FF
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> oldBaseRotList;
    // 0x04000500
    Unity.Collections.NativeArray<Unity.Mathematics.float3> nextPosList;
    // 0x04000501
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> nextRotList;
    // 0x04000502
    Unity.Collections.NativeArray<float> frictionList;
    // 0x04000503
    Unity.Collections.NativeArray<Unity.Mathematics.float3> posList;
    // 0x04000504
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> rotList;
    // 0x04000505
    Unity.Collections.NativeArray<Unity.Mathematics.float3> oldPosList;
    // 0x04000506
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> oldRotList;
    // 0x04000507
    Unity.Collections.NativeArray<Unity.Mathematics.float3> velocityList;
    // 0x04000508
    Unity.Collections.NativeArray<WindData> windDataList;
    // 0x04000509
    Unity.Collections.NativeArray<Unity.Mathematics.float3> bonePosList;
    // 0x0400050A
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> boneRotList;
    // 0x0600059B  slot 4  RVA 0x03936404
    public virtual sealed void Execute(int index);
    // 0x0600059C  slot 65535  RVA 0x03937160
    private Unity.Mathematics.float3 Wind(int teamId, TeamData teamData, Unity.Mathematics.float3 pos);
  }

  // token 0x020000B1
  private sealed struct FixPositionJob
  {
    // 0x0400050B
    float updatePower;
    // 0x0400050C
    float updateDeltaTime;
    // 0x0400050D
    int runCount;
    // 0x0400050E
    Unity.Collections.NativeArray<TeamData> teamDataList;
    // 0x0400050F
    Unity.Collections.NativeArray<MagicaCloth.CurveParam> teamMaxVelocityList;
    // 0x04000510
    Unity.Collections.NativeArray<ParticleFlag> flagList;
    // 0x04000511
    Unity.Collections.NativeArray<int> teamIdList;
    // 0x04000512
    Unity.Collections.NativeArray<float> depthList;
    // 0x04000513
    Unity.Collections.NativeArray<Unity.Mathematics.float3> nextPosList;
    // 0x04000514
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> nextRotList;
    // 0x04000515
    Unity.Collections.NativeArray<float> frictionList;
    // 0x04000516
    Unity.Collections.NativeArray<Unity.Mathematics.float3> velocityList;
    // 0x04000517
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> rotList;
    // 0x04000518
    Unity.Collections.NativeArray<Unity.Mathematics.float3> oldPosList;
    // 0x04000519
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> oldRotList;
    // 0x0400051A
    Unity.Collections.NativeArray<Unity.Mathematics.float3> posList;
    // 0x0400051B
    Unity.Collections.NativeArray<Unity.Mathematics.float3> localPosList;
    // 0x0400051C
    Unity.Collections.NativeArray<Unity.Mathematics.float3> collisionNormalList;
    // 0x0400051D
    Unity.Collections.NativeArray<float> staticFrictionList;
    // 0x0600059D  slot 4  RVA 0x03935CC0
    public virtual sealed void Execute(int index);
  }

  // token 0x020000B2
  private sealed struct PostUpdatePhysicsJob
  {
    // 0x0400051E
    float updateDeltaTime;
    // 0x0400051F
    Unity.Collections.NativeArray<TeamData> teamDataList;
    // 0x04000520
    Unity.Collections.NativeArray<ParticleFlag> flagList;
    // 0x04000521
    Unity.Collections.NativeArray<int> teamIdList;
    // 0x04000522
    Unity.Collections.NativeArray<Unity.Mathematics.float3> snapBasePosList;
    // 0x04000523
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> snapBaseRotList;
    // 0x04000524
    Unity.Collections.NativeArray<Unity.Mathematics.float3> basePosList;
    // 0x04000525
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> baseRotList;
    // 0x04000526
    Unity.Collections.NativeArray<Unity.Mathematics.float3> oldBasePosList;
    // 0x04000527
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> oldBaseRotList;
    // 0x04000528
    Unity.Collections.NativeArray<Unity.Mathematics.float3> velocityList;
    // 0x04000529
    Unity.Collections.NativeArray<Unity.Mathematics.float3> localPosList;
    // 0x0400052A
    Unity.Collections.NativeArray<Unity.Mathematics.float3> oldPosList;
    // 0x0400052B
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> oldRotList;
    // 0x0400052C
    Unity.Collections.NativeArray<Unity.Mathematics.float3> posList;
    // 0x0400052D
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> rotList;
    // 0x0400052E
    Unity.Collections.NativeArray<Unity.Mathematics.float3> nextPosList;
    // 0x0400052F
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> nextRotList;
    // 0x04000530
    Unity.Collections.NativeArray<Unity.Mathematics.float3> oldSlowPosList;
    // 0x0600059E  slot 4  RVA 0x039372FC
    public virtual sealed void Execute(int index);
  }

namespace MagicaCloth
{
  // token 0x020000AF
  public class PhysicsManagerCompute : MagicaCloth.PhysicsManagerAccess
  {
    // 0x040004D1
    int solverIteration;
    // 0x040004D2
    bool skipFrame;
    // 0x040004D3
    System.Collections.Generic.List<MagicaCloth.PhysicsManagerConstraint> constraints;
    // 0x040004D4
    MagicaCloth.ClampPositionConstraint <ClampPosition>k__BackingField;
    // 0x040004D5
    MagicaCloth.ClampDistanceConstraint <ClampDistance>k__BackingField;
    // 0x040004D6
    MagicaCloth.ClampRotationConstraint <ClampRotation>k__BackingField;
    // 0x040004D7
    MagicaCloth.SpringConstraint <Spring>k__BackingField;
    // 0x040004D8
    MagicaCloth.RestoreDistanceConstraint <RestoreDistance>k__BackingField;
    // 0x040004D9
    MagicaCloth.RestoreRotationConstraint <RestoreRotation>k__BackingField;
    // 0x040004DA
    MagicaCloth.TriangleBendConstraint <TriangleBend>k__BackingField;
    // 0x040004DB
    MagicaCloth.ColliderCollisionConstraint <Collision>k__BackingField;
    // 0x040004DC
    MagicaCloth.PenetrationConstraint <Penetration>k__BackingField;
    // 0x040004DD
    MagicaCloth.ColliderExtrusionConstraint <ColliderExtrusion>k__BackingField;
    // 0x040004DE
    MagicaCloth.TwistConstraint <Twist>k__BackingField;
    // 0x040004DF
    MagicaCloth.CompositeRotationConstraint <CompositeRotation>k__BackingField;
    // 0x040004E0
    System.Collections.Generic.List<MagicaCloth.PhysicsManagerWorker> workers;
    // 0x040004E1
    MagicaCloth.RenderMeshWorker <RenderMeshWorker>k__BackingField;
    // 0x040004E2
    MagicaCloth.VirtualMeshWorker <VirtualMeshWorker>k__BackingField;
    // 0x040004E3
    MagicaCloth.MeshParticleWorker <MeshParticleWorker>k__BackingField;
    // 0x040004E4
    MagicaCloth.SpringMeshWorker <SpringMeshWorker>k__BackingField;
    // 0x040004E5
    MagicaCloth.AdjustRotationWorker <AdjustRotationWorker>k__BackingField;
    // 0x040004E6
    MagicaCloth.LineWorker <LineWorker>k__BackingField;
    // 0x040004E7
    MagicaCloth.TriangleWorker <TriangleWorker>k__BackingField;
    // 0x040004E8
    MagicaCloth.BaseSkinningWorker <BaseSkinningWorker>k__BackingField;
    // 0x040004E9
    Unity.Jobs.JobHandle jobHandle;
    // 0x040004EA
    bool runMasterJob;
    // 0x040004EB
    int swapIndex;
    // 0x040004EC
    UnityEngine.Profiling.CustomSampler <SamplerCalcMesh>k__BackingField;
    // 0x040004ED
    UnityEngine.Profiling.CustomSampler <SamplerWriteMesh>k__BackingField;
    // 0x06000557  slot 65535  RVA 0x022D32BC
    public MagicaCloth.ClampPositionConstraint get_ClampPosition();
    // 0x06000558  slot 65535  RVA 0x022D32C4
    private void set_ClampPosition(MagicaCloth.ClampPositionConstraint value);
    // 0x06000559  slot 65535  RVA 0x022D32CC
    public MagicaCloth.ClampDistanceConstraint get_ClampDistance();
    // 0x0600055A  slot 65535  RVA 0x022D32D4
    private void set_ClampDistance(MagicaCloth.ClampDistanceConstraint value);
    // 0x0600055B  slot 65535  RVA 0x022D32DC
    public MagicaCloth.ClampRotationConstraint get_ClampRotation();
    // 0x0600055C  slot 65535  RVA 0x022D32E4
    private void set_ClampRotation(MagicaCloth.ClampRotationConstraint value);
    // 0x0600055D  slot 65535  RVA 0x022D32EC
    public MagicaCloth.SpringConstraint get_Spring();
    // 0x0600055E  slot 65535  RVA 0x022D32F4
    private void set_Spring(MagicaCloth.SpringConstraint value);
    // 0x0600055F  slot 65535  RVA 0x022D32FC
    public MagicaCloth.RestoreDistanceConstraint get_RestoreDistance();
    // 0x06000560  slot 65535  RVA 0x022D3304
    private void set_RestoreDistance(MagicaCloth.RestoreDistanceConstraint value);
    // 0x06000561  slot 65535  RVA 0x022D330C
    public MagicaCloth.RestoreRotationConstraint get_RestoreRotation();
    // 0x06000562  slot 65535  RVA 0x022D3314
    private void set_RestoreRotation(MagicaCloth.RestoreRotationConstraint value);
    // 0x06000563  slot 65535  RVA 0x022D331C
    public MagicaCloth.TriangleBendConstraint get_TriangleBend();
    // 0x06000564  slot 65535  RVA 0x022D3324
    private void set_TriangleBend(MagicaCloth.TriangleBendConstraint value);
    // 0x06000565  slot 65535  RVA 0x022D332C
    public MagicaCloth.ColliderCollisionConstraint get_Collision();
    // 0x06000566  slot 65535  RVA 0x022D3334
    private void set_Collision(MagicaCloth.ColliderCollisionConstraint value);
    // 0x06000567  slot 65535  RVA 0x022D333C
    public MagicaCloth.PenetrationConstraint get_Penetration();
    // 0x06000568  slot 65535  RVA 0x022D3344
    private void set_Penetration(MagicaCloth.PenetrationConstraint value);
    // 0x06000569  slot 65535  RVA 0x022D334C
    public MagicaCloth.ColliderExtrusionConstraint get_ColliderExtrusion();
    // 0x0600056A  slot 65535  RVA 0x022D3354
    private void set_ColliderExtrusion(MagicaCloth.ColliderExtrusionConstraint value);
    // 0x0600056B  slot 65535  RVA 0x022D335C
    public MagicaCloth.TwistConstraint get_Twist();
    // 0x0600056C  slot 65535  RVA 0x022D3364
    private void set_Twist(MagicaCloth.TwistConstraint value);
    // 0x0600056D  slot 65535  RVA 0x022D336C
    public MagicaCloth.CompositeRotationConstraint get_CompositeRotation();
    // 0x0600056E  slot 65535  RVA 0x022D3374
    private void set_CompositeRotation(MagicaCloth.CompositeRotationConstraint value);
    // 0x0600056F  slot 65535  RVA 0x022D337C
    public MagicaCloth.RenderMeshWorker get_RenderMeshWorker();
    // 0x06000570  slot 65535  RVA 0x022D3384
    private void set_RenderMeshWorker(MagicaCloth.RenderMeshWorker value);
    // 0x06000571  slot 65535  RVA 0x022D338C
    public MagicaCloth.VirtualMeshWorker get_VirtualMeshWorker();
    // 0x06000572  slot 65535  RVA 0x022D3394
    private void set_VirtualMeshWorker(MagicaCloth.VirtualMeshWorker value);
    // 0x06000573  slot 65535  RVA 0x022D339C
    public MagicaCloth.MeshParticleWorker get_MeshParticleWorker();
    // 0x06000574  slot 65535  RVA 0x022D33A4
    private void set_MeshParticleWorker(MagicaCloth.MeshParticleWorker value);
    // 0x06000575  slot 65535  RVA 0x022D33AC
    public MagicaCloth.SpringMeshWorker get_SpringMeshWorker();
    // 0x06000576  slot 65535  RVA 0x022D33B4
    private void set_SpringMeshWorker(MagicaCloth.SpringMeshWorker value);
    // 0x06000577  slot 65535  RVA 0x022D33BC
    public MagicaCloth.AdjustRotationWorker get_AdjustRotationWorker();
    // 0x06000578  slot 65535  RVA 0x022D33C4
    private void set_AdjustRotationWorker(MagicaCloth.AdjustRotationWorker value);
    // 0x06000579  slot 65535  RVA 0x022D33CC
    public MagicaCloth.LineWorker get_LineWorker();
    // 0x0600057A  slot 65535  RVA 0x022D33D4
    private void set_LineWorker(MagicaCloth.LineWorker value);
    // 0x0600057B  slot 65535  RVA 0x022D33DC
    public MagicaCloth.TriangleWorker get_TriangleWorker();
    // 0x0600057C  slot 65535  RVA 0x022D33E4
    private void set_TriangleWorker(MagicaCloth.TriangleWorker value);
    // 0x0600057D  slot 65535  RVA 0x022D33EC
    public MagicaCloth.BaseSkinningWorker get_BaseSkinningWorker();
    // 0x0600057E  slot 65535  RVA 0x022D33F4
    private void set_BaseSkinningWorker(MagicaCloth.BaseSkinningWorker value);
    // 0x0600057F  slot 65535  RVA 0x022D33FC
    public UnityEngine.Profiling.CustomSampler get_SamplerCalcMesh();
    // 0x06000580  slot 65535  RVA 0x022D3404
    public void set_SamplerCalcMesh(UnityEngine.Profiling.CustomSampler value);
    // 0x06000581  slot 65535  RVA 0x022D340C
    public UnityEngine.Profiling.CustomSampler get_SamplerWriteMesh();
    // 0x06000582  slot 65535  RVA 0x022D3414
    public void set_SamplerWriteMesh(UnityEngine.Profiling.CustomSampler value);
    // 0x06000583  slot 5  RVA 0x022D341C
    public virtual void Create();
    // 0x06000584  slot 6  RVA 0x022D3C30
    public virtual void Dispose();
    // 0x06000585  slot 65535  RVA 0x022D3E7C
    public void RemoveTeam(int teamId);
    // 0x06000586  slot 65535  RVA 0x022D4120
    internal void UpdateRestoreBone(TeamUpdateMode updateMode);
    // 0x06000587  slot 65535  RVA 0x022D418C
    internal void UpdateReadBone();
    // 0x06000588  slot 65535  RVA 0x022D41EC
    internal void UpdateTeamAlways();
    // 0x06000589  slot 65535  RVA 0x022D4218
    internal void UpdateStartSimulation(MagicaCloth.UpdateTimeManager update);
    // 0x0600058A  slot 65535  RVA 0x022D567C
    internal void UpdateCompleteSimulation();
    // 0x0600058B  slot 65535  RVA 0x022D56DC
    internal void UpdateWriteBone();
    // 0x0600058C  slot 65535  RVA 0x022D571C
    internal void MeshCalculation();
    // 0x0600058D  slot 65535  RVA 0x022D5AA0
    internal void NormalWritingMesh();
    // 0x0600058E  slot 65535  RVA 0x022D5C68
    internal void UpdateReadWriteBone();
    // 0x0600058F  slot 65535  RVA 0x022D5CF4
    internal void UpdateSyncBuffer();
    // 0x06000590  slot 65535  RVA 0x022D5E40
    internal void UpdateSwapBuffer();
    // 0x06000591  slot 65535  RVA 0x022D60F4
    public Unity.Jobs.JobHandle get_MasterJob();
    // 0x06000592  slot 65535  RVA 0x022D6100
    public void set_MasterJob(Unity.Jobs.JobHandle value);
    // 0x06000593  slot 65535  RVA 0x022D5E38
    public void InitJob();
    // 0x06000594  slot 65535  RVA 0x022D6108
    public void ScheduleJob();
    // 0x06000595  slot 65535  RVA 0x022D56B0
    public void CompleteJob();
    // 0x06000596  slot 65535  RVA 0x022D6110
    public int get_SwapIndex();
    // 0x06000597  slot 65535  RVA 0x022D4608
    private void UpdatePhysics(int updateCount, int runCount, float updatePower, float updateDeltaTime);
    // 0x06000598  slot 65535  RVA 0x022D51E4
    private void PostUpdatePhysics(float updateDeltaTime);
    // 0x06000599  slot 65535  RVA 0x022D4558
    private void WarmupWorker();
    // 0x0600059A  slot 65535  RVA 0x022D6118
    public void .ctor();
    // 0x170000F0
    public T ClampPosition { get; set; }
    // 0x170000F1
    public T ClampDistance { get; set; }
    // 0x170000F2
    public T ClampRotation { get; set; }
    // 0x170000F3
    public T Spring { get; set; }
    // 0x170000F4
    public T RestoreDistance { get; set; }
    // 0x170000F5
    public T RestoreRotation { get; set; }
    // 0x170000F6
    public TProcessor TriangleBend { get; set; }
    // 0x170000F7
    public FieldType Collision { get; set; }
    // 0x170000F8
    public ReturnType Penetration { get; set; }
    // 0x170000F9
    public FieldType ColliderExtrusion { get; set; }
    // 0x170000FA
    public FieldType Twist { get; set; }
    // 0x170000FB
    public ReturnType CompositeRotation { get; set; }
    // 0x170000FC
    public ReturnType RenderMeshWorker { get; set; }
    // 0x170000FD
    public T VirtualMeshWorker { get; set; }
    // 0x170000FE
    public FieldType MeshParticleWorker { get; set; }
    // 0x170000FF
    public FieldType SpringMeshWorker { get; set; }
    // 0x17000100
    public T AdjustRotationWorker { get; set; }
    // 0x17000101
    public T LineWorker { get; set; }
    // 0x17000102
    public T TriangleWorker { get; set; }
    // 0x17000103
    public T BaseSkinningWorker { get; set; }
    // 0x17000104
    public T SamplerCalcMesh { get; set; }
    // 0x17000105
    public T SamplerWriteMesh { get; set; }
    // 0x17000106
    public T MasterJob { get; set; }
    // 0x17000107
    public T SwapIndex { get; set; }
  }
}

namespace MagicaCloth
{
  // token 0x020000B3
  public interface PhysicsManagerConstraint
  {
    // 0x04000531
    int iteration;
    // 0x04000532
    MagicaCloth.MagicaPhysicsManager <Manager>k__BackingField;
    // 0x0600059F  slot 65535  RVA 0x022D61DC
    public MagicaCloth.MagicaPhysicsManager get_Manager();
    // 0x060005A0  slot 65535  RVA 0x022D61E4
    public void set_Manager(MagicaCloth.MagicaPhysicsManager value);
    // 0x060005A1  slot 65535  RVA 0x022D3C20
    public void Init(MagicaCloth.MagicaPhysicsManager manager);
    // 0x060005A2  slot 4  no body
    public virtual void Create();
    // 0x060005A3  slot 5  no body
    public virtual void RemoveTeam(int teamId);
    // 0x060005A4  slot 6  no body
    public virtual void Release();
    // 0x060005A5  slot 7  RVA 0x022D61EC
    public virtual int GetIterationCount();
    // 0x060005A6  slot 8  no body
    public virtual Unity.Jobs.JobHandle SolverConstraint(int runCount, float dtime, float updatePower, int iteration, Unity.Jobs.JobHandle jobHandle, bool skipFrame);
    // 0x060005A7  slot 65535  RVA 0x022D067C
    protected void .ctor();
    // 0x17000108
    public T Manager { get; set; }
  }
}

  // token 0x020000B5
  public sealed struct SharedVirtualMeshInfo
  {
    // 0x04000571
    int uid;
    // 0x04000572
    int useCount;
    // 0x04000573
    int sharedChildMeshStartIndex;
    // 0x04000574
    int sharedChildMeshCount;
    // 0x04000575
    MagicaCloth.ChunkData vertexChunk;
    // 0x04000576
    MagicaCloth.ChunkData weightChunk;
    // 0x04000577
    MagicaCloth.ChunkData triangleChunk;
    // 0x04000578
    MagicaCloth.ChunkData vertexToTriangleChunk;
  }

  // token 0x020000B6
  public sealed struct VirtualMeshInfo
  {
    // 0x04000579
    uint flag;
    // 0x0400057A
    int sharedVirtualMeshIndex;
    // 0x0400057B
    int meshUseCount;
    // 0x0400057C
    int vertexUseCount;
    // 0x0400057D
    MagicaCloth.ChunkData vertexChunk;
    // 0x0400057E
    MagicaCloth.ChunkData boneChunk;
    // 0x0400057F
    MagicaCloth.ChunkData triangleChunk;
    // 0x04000580
    int transformIndex;
    // 0x060005EC  slot 65535  RVA 0x03937E48
    public bool IsFlag(uint flag);
    // 0x060005ED  slot 65535  RVA 0x03937E58
    public void SetFlag(uint flag, bool sw);
    // 0x060005EE  slot 65535  RVA 0x03937E74
    public bool IsActive();
    // 0x060005EF  slot 65535  RVA 0x03937E80
    public bool IsUse();
    // 0x060005F0  slot 65535  RVA 0x03937EAC
    public bool IsPause();
  }

  // token 0x020000B7
  public sealed struct SharedChildMeshInfo
  {
    // 0x04000581
    long cuid;
    // 0x04000582
    int sharedVirtualMeshIndex;
    // 0x04000583
    int virtualMeshIndex;
    // 0x04000584
    int meshUseCount;
    // 0x04000585
    MagicaCloth.ChunkData vertexChunk;
    // 0x04000586
    MagicaCloth.ChunkData weightChunk;
  }

  // token 0x020000B8
  public sealed struct SharedRenderMeshInfo
  {
    // 0x04000587
    int uid;
    // 0x04000588
    int useCount;
    // 0x04000589
    uint flag;
    // 0x0400058A
    MagicaCloth.ChunkData vertexChunk;
    // 0x0400058B
    MagicaCloth.ChunkData bonePerVertexChunk;
    // 0x0400058C
    MagicaCloth.ChunkData boneWeightsChunk;
    // 0x0400058D
    int rendererBoneIndex;
    // 0x060005F1  slot 65535  RVA 0x03937E10
    public bool IsFlag(uint flag);
    // 0x060005F2  slot 65535  RVA 0x03937E20
    public void SetFlag(uint flag, bool sw);
    // 0x060005F3  slot 65535  RVA 0x03937E3C
    public bool IsSkinning();
  }

  // token 0x020000B9
  public sealed struct RenderMeshInfo
  {
    // 0x0400058E
    uint flag;
    // 0x0400058F
    int renderSharedMeshIndex;
    // 0x04000590
    int sharedRenderMeshVertexStartIndex;
    // 0x04000591
    int meshUseCount;
    // 0x04000592
    Unity.Mathematics.int4 childMeshVertexStartIndex;
    // 0x04000593
    Unity.Mathematics.int4 childMeshWeightStartIndex;
    // 0x04000594
    Unity.Mathematics.int4 virtualMeshVertexStartIndex;
    // 0x04000595
    Unity.Mathematics.int4 sharedVirtualMeshVertexStartIndex;
    // 0x04000596
    Unity.Mathematics.int4 linkMeshCount;
    // 0x04000597
    MagicaCloth.ChunkData vertexChunk;
    // 0x04000598
    MagicaCloth.ChunkData boneWeightsChunk;
    // 0x04000599
    int transformIndex;
    // 0x0400059A
    float baseScale;
    // 0x060005F4  slot 65535  RVA 0x03937AA4
    public bool IsFlag(uint flag);
    // 0x060005F5  slot 65535  RVA 0x03937AB4
    public void SetFlag(uint flag, bool sw);
    // 0x060005F6  slot 65535  RVA 0x03937AD0
    public bool IsActive();
    // 0x060005F7  slot 65535  RVA 0x03937ADC
    public bool IsUse();
    // 0x060005F8  slot 65535  RVA 0x03937AFC
    public bool IsLinkMesh(int index);
    // 0x060005F9  slot 65535  RVA 0x03937B14
    public bool IsPause();
    // 0x060005FA  slot 65535  RVA 0x03937B20
    public bool IsFasterWrite();
    // 0x060005FB  slot 65535  RVA 0x03937B2C
    public bool IsSkinning();
    // 0x060005FC  slot 65535  RVA 0x03937B38
    public bool AddLinkMesh(int renderMeshIndex, int childMeshVertexStart, int childMeshWeightStart, int virtualMeshVertexStart, int sharedVirtualMeshVertexStart);
    // 0x060005FD  slot 65535  RVA 0x03937CA0
    public bool RemoveLinkMesh(int renderMeshIndex, int childMeshVertexStart, int childMeshWeightStart, int virtualMeshVertexStart, int sharedVirtualMeshVertexStart);
  }

  // token 0x020000BA
  public class RenderMeshState
  {
    // 0x0400059B
    uint flag;
    // 0x0400059C
    int RenderSharedMeshIndex;
    // 0x0400059D
    int RenderSharedMeshId;
    // 0x0400059E
    int VertexChunkStart;
    // 0x0400059F
    int VertexChunkLength;
    // 0x040005A0
    int BoneWeightChunkStart;
    // 0x040005A1
    int BoneWeightChunkLength;
    // 0x060005FE  slot 65535  RVA 0x03937DDC
    public bool IsFlag(uint flag);
    // 0x060005FF  slot 65535  RVA 0x03937DEC
    public void SetFlag(uint flag, bool sw);
    // 0x06000600  slot 65535  RVA 0x03937E08
    public void .ctor();
  }

namespace MagicaCloth
{
  // token 0x020000B4
  public class PhysicsManagerMeshData : MagicaCloth.PhysicsManagerAccess
  {
    // 0x04000533
    uint MeshFlag_Active;
    // 0x04000534
    uint MeshFlag_Skinning;
    // 0x04000535
    uint Meshflag_CalcNormal;
    // 0x04000536
    uint Meshflag_CalcTangent;
    // 0x04000537
    uint Meshflag_Pause;
    // 0x04000538
    uint MeshFlag_ExistNormals;
    // 0x04000539
    uint MeshFlag_ExistTangents;
    // 0x0400053A
    uint MeshFlag_ExistWeights;
    // 0x0400053B
    uint MeshFlag_UpdateUseVertexFront;
    // 0x0400053C
    uint MeshFlag_UpdateUseVertexBack;
    // 0x0400053D
    uint MeshFlag_FasterWrite;
    // 0x0400053E
    uint MeshFlag_MeshLink;
    // 0x0400053F
    MagicaCloth.FixedNativeList<SharedVirtualMeshInfo> sharedVirtualMeshInfoList;
    // 0x04000540
    System.Collections.Generic.Dictionary<int, int> sharedVirtualMeshIdToIndexDict;
    // 0x04000541
    MagicaCloth.FixedChunkNativeArray<Unity.Mathematics.float2> sharedVirtualUvList;
    // 0x04000542
    MagicaCloth.FixedChunkNativeArray<uint> sharedVirtualVertexInfoList;
    // 0x04000543
    MagicaCloth.FixedChunkNativeArray<VertexWeight> sharedVirtualWeightList;
    // 0x04000544
    MagicaCloth.FixedChunkNativeArray<int> sharedVirtualTriangleList;
    // 0x04000545
    MagicaCloth.FixedChunkNativeArray<uint> sharedVirtualVertexToTriangleInfoList;
    // 0x04000546
    MagicaCloth.FixedChunkNativeArray<int> sharedVirtualVertexToTriangleIndexList;
    // 0x04000547
    byte VirtualVertexFlag_Use;
    // 0x04000548
    MagicaCloth.FixedNativeList<VirtualMeshInfo> virtualMeshInfoList;
    // 0x04000549
    MagicaCloth.FixedChunkNativeArray<short> virtualVertexMeshIndexList;
    // 0x0400054A
    MagicaCloth.FixedChunkNativeArray<byte> virtualVertexUseList;
    // 0x0400054B
    MagicaCloth.FixedChunkNativeArray<byte> virtualVertexFixList;
    // 0x0400054C
    MagicaCloth.FixedChunkNativeArray<byte> virtualVertexFlagList;
    // 0x0400054D
    MagicaCloth.FixedChunkNativeArray<Unity.Mathematics.float3> virtualPosList;
    // 0x0400054E
    MagicaCloth.FixedChunkNativeArray<Unity.Mathematics.quaternion> virtualRotList;
    // 0x0400054F
    MagicaCloth.FixedChunkNativeArray<int> virtualTransformIndexList;
    // 0x04000550
    MagicaCloth.FixedChunkNativeArray<Unity.Mathematics.float3> virtualTriangleNormalList;
    // 0x04000551
    MagicaCloth.FixedChunkNativeArray<Unity.Mathematics.float3> virtualTriangleTangentList;
    // 0x04000552
    MagicaCloth.FixedChunkNativeArray<ushort> virtualTriangleMeshIndexList;
    // 0x04000553
    MagicaCloth.FixedNativeList<SharedChildMeshInfo> sharedChildMeshInfoList;
    // 0x04000554
    System.Collections.Generic.Dictionary<long, int> sharedChildMeshIdToSharedVirtualMeshIndexDict;
    // 0x04000555
    MagicaCloth.FixedChunkNativeArray<uint> sharedChildVertexInfoList;
    // 0x04000556
    MagicaCloth.FixedChunkNativeArray<VertexWeight> sharedChildWeightList;
    // 0x04000557
    MagicaCloth.FixedNativeList<SharedRenderMeshInfo> sharedRenderMeshInfoList;
    // 0x04000558
    System.Collections.Generic.Dictionary<int, int> sharedRenderMeshIdToIndexDict;
    // 0x04000559
    MagicaCloth.FixedChunkNativeArray<Unity.Mathematics.float3> sharedRenderVertices;
    // 0x0400055A
    MagicaCloth.FixedChunkNativeArray<Unity.Mathematics.float3> sharedRenderNormals;
    // 0x0400055B
    MagicaCloth.FixedChunkNativeArray<Unity.Mathematics.float4> sharedRenderTangents;
    // 0x0400055C
    MagicaCloth.FixedChunkNativeArray<byte> sharedBonesPerVertexList;
    // 0x0400055D
    MagicaCloth.FixedChunkNativeArray<int> sharedBonesPerVertexStartList;
    // 0x0400055E
    MagicaCloth.FixedChunkNativeArray<UnityEngine.BoneWeight1> sharedBoneWeightList;
    // 0x0400055F
    uint RenderVertexFlag_Use;
    // 0x04000560
    int MaxRenderMeshLinkCount;
    // 0x04000561
    MagicaCloth.FixedNativeList<RenderMeshInfo> renderMeshInfoList;
    // 0x04000562
    uint RenderStateFlag_Use;
    // 0x04000563
    uint RenderStateFlag_ExistNormal;
    // 0x04000564
    uint RenderStateFlag_ExistTangent;
    // 0x04000565
    uint RenderStateFlag_FasterWrite;
    // 0x04000566
    uint RenderStateFlag_DelayedCalculated;
    // 0x04000567
    System.Collections.Generic.Dictionary<int, RenderMeshState> renderMeshStateDict;
    // 0x04000568
    MagicaCloth.FixedChunkNativeArray<uint> renderVertexFlagList;
    // 0x04000569
    MagicaCloth.FixedChunkNativeArray<Unity.Mathematics.float3> renderPosList;
    // 0x0400056A
    MagicaCloth.FixedChunkNativeArray<Unity.Mathematics.float3> renderNormalList;
    // 0x0400056B
    MagicaCloth.FixedChunkNativeArray<Unity.Mathematics.float4> renderTangentList;
    // 0x0400056C
    MagicaCloth.FixedChunkNativeArray<UnityEngine.BoneWeight1> renderBoneWeightList;
    // 0x0400056D
    System.Collections.Generic.HashSet<MagicaCloth.BaseMeshDeformer> renderMeshSet;
    // 0x0400056E
    System.Collections.Generic.List<MagicaCloth.RenderMeshDeformer> normalWriteList;
    // 0x0400056F
    System.Collections.Generic.List<MagicaCloth.RenderMeshDeformer> fasterWritePositionList;
    // 0x04000570
    System.Collections.Generic.List<MagicaCloth.RenderMeshDeformer> fasterWritePositionNormalList;
    // 0x060005A8  slot 5  RVA 0x022D61F4
    public virtual void Create();
    // 0x060005A9  slot 6  RVA 0x022D681C
    public virtual void Dispose();
    // 0x060005AA  slot 65535  RVA 0x022D6BD0
    public void AddMesh(MagicaCloth.BaseMeshDeformer bmesh);
    // 0x060005AB  slot 65535  RVA 0x022D6C88
    public void RemoveMesh(MagicaCloth.BaseMeshDeformer bmesh);
    // 0x060005AC  slot 65535  RVA 0x022D6D28
    public int AddVirtualMesh(int uid, int vertexCount, int weightCount, int boneCount, int triangleCount, int vertexToTriangleIndexCount, UnityEngine.Transform transform);
    // 0x060005AD  slot 65535  RVA 0x022D727C
    public bool IsEmptySharedVirtualMesh(int uid);
    // 0x060005AE  slot 65535  RVA 0x022D72EC
    public void SetSharedVirtualMeshData(int virtualMeshIndex, uint[] sharedVertexInfoList, VertexWeight[] sharedWeightList, UnityEngine.Vector2[] sharedUv, int[] sharedTriangles, uint[] vertexToTriangleInfoList, int[] vertexToTriangleIndexList);
    // 0x060005AF  slot 65535  RVA 0x022D754C
    public void RemoveVirtualMesh(int virtualMeshIndex);
    // 0x060005B0  slot 65535  RVA 0x022D7998
    public bool ExistsVirtualMesh(int virtualMeshIndex);
    // 0x060005B1  slot 65535  RVA 0x022D79FC
    public VirtualMeshInfo GetVirtualMeshInfo(int virtualMeshIndex);
    // 0x060005B2  slot 65535  RVA 0x022D7A84
    public bool IsUseVirtualMesh(int virtualMeshIndex);
    // 0x060005B3  slot 65535  RVA 0x022D7B1C
    public bool IsActiveVirtualMesh(int virtualMeshIndex);
    // 0x060005B4  slot 65535  RVA 0x022D7B98
    public void SetVirtualMeshActive(int virtualMeshIndex, bool sw);
    // 0x060005B5  slot 65535  RVA 0x022D7CD8
    public void AddUseVirtualMesh(int virtualMeshIndex);
    // 0x060005B6  slot 65535  RVA 0x022D7E1C
    public void RemoveUseVirtualMesh(int virtualMeshIndex);
    // 0x060005B7  slot 65535  RVA 0x022D7F60
    public bool AddUseVirtualVertex(int virtualMeshIndex, int vindex, bool fix);
    // 0x060005B8  slot 65535  RVA 0x022D8178
    public bool RemoveUseVirtualVertex(int virtualMeshIndex, int vindex, bool fix);
    // 0x060005B9  slot 65535  RVA 0x022D8394
    public void CopyToVirtualMeshWorldData(int virtualMeshIndex, UnityEngine.Vector3[] vertices, UnityEngine.Vector3[] normals, UnityEngine.Vector3[] tangents);
    // 0x060005BA  slot 65535  RVA 0x022D8614
    public void AddVirtualMeshBone(int virtualMeshIndex, System.Collections.Generic.List<UnityEngine.Transform> boneList);
    // 0x060005BB  slot 65535  RVA 0x022D8840
    public void RemoveVirtualMeshBone(int virtualMeshIndex);
    // 0x060005BC  slot 65535  RVA 0x022D8A5C
    public void ResetFuturePredictionVirtualMeshBone(int virtualMeshIndex);
    // 0x060005BD  slot 65535  RVA 0x022D8B78
    public void ChangeVirtualMeshUseUnityPhysics(int virtualMeshIndex, bool sw);
    // 0x060005BE  slot 65535  RVA 0x022D8CC4
    public void SetVirtualMeshFlag(int virtualMeshIndex, uint flag, bool sw);
    // 0x060005BF  slot 65535  RVA 0x022D8E08
    public int get_SharedVirtualMeshCount();
    // 0x060005C0  slot 65535  RVA 0x022D581C
    public int get_VirtualMeshCount();
    // 0x060005C1  slot 65535  RVA 0x022D8E5C
    public int get_VirtualMeshVertexCount();
    // 0x060005C2  slot 65535  RVA 0x022D8F04
    public int get_VirtualMeshTriangleCount();
    // 0x060005C3  slot 65535  RVA 0x022D8FAC
    public int get_VirtualMeshVertexUseCount();
    // 0x060005C4  slot 65535  RVA 0x022D9074
    public int get_VirtualMeshUseCount();
    // 0x060005C5  slot 65535  RVA 0x022D9138
    public int get_VirtualMeshPauseCount();
    // 0x060005C6  slot 65535  RVA 0x022D921C
    public int AddSharedChildMesh(long cuid, int virtualMeshIndex, int vertexCount, int weightCount);
    // 0x060005C7  slot 65535  RVA 0x022D94B4
    public bool IsEmptySharedChildMesh(long cuid);
    // 0x060005C8  slot 65535  RVA 0x022D9524
    public void SetSharedChildMeshData(int sharedMeshIndex, uint[] sharedVertexInfoList, VertexWeight[] sharedVertexWeightList);
    // 0x060005C9  slot 65535  RVA 0x022D9634
    public void RemoveSharedChildMesh(int sharedChildMeshIndex);
    // 0x060005CA  slot 65535  RVA 0x022D97B8
    public int get_SharedRenderMeshCount();
    // 0x060005CB  slot 65535  RVA 0x022D980C
    public int get_SharedChildMeshCount();
    // 0x060005CC  slot 65535  RVA 0x022D9860
    public int AddRenderMesh(int uid, bool isSkinning, bool isFasterWrite, UnityEngine.Vector3 baseScale, int vertexCount, int rendererBoneIndex, int boneWeightCount);
    // 0x060005CD  slot 65535  RVA 0x022D9E48
    public void UpdateMeshState(int renderMeshIndex);
    // 0x060005CE  slot 65535  RVA 0x022D9F18
    public void AddRenderMeshBone(int renderMeshIndex, UnityEngine.Transform rendererTransform);
    // 0x060005CF  slot 65535  RVA 0x022DA03C
    public bool IsEmptySharedRenderMesh(int uid);
    // 0x060005D0  slot 65535  RVA 0x022DA0AC
    public void SetRenderSharedMeshData(int renderMeshIndex, bool isSkinning, UnityEngine.Vector3[] sharedVertices, UnityEngine.Vector3[] sharedNormals, UnityEngine.Vector4[] sharedTangents, Unity.Collections.NativeArray<byte> sharedBonesPerVertex, Unity.Collections.NativeArray<UnityEngine.BoneWeight1> sharedBoneWeights);
    // 0x060005D1  slot 65535  RVA 0x022DA480
    public void RemoveRenderMesh(int renderMeshIndex);
    // 0x060005D2  slot 65535  RVA 0x022DA83C
    public void RemoveRenderMeshBone(int renderMeshIndex);
    // 0x060005D3  slot 65535  RVA 0x022DA958
    public void ChangeRenderMeshUseUnityPhysics(int renderMeshIndex, bool sw);
    // 0x060005D4  slot 65535  RVA 0x022DA9F8
    public bool IsUseRenderMesh(int renderMeshIndex);
    // 0x060005D5  slot 65535  RVA 0x022DAA6C
    public bool IsActiveRenderMesh(int renderMeshIndex);
    // 0x060005D6  slot 65535  RVA 0x022DAAE8
    public void SetRenderMeshFlag(int renderMeshIndex, uint flag, bool sw);
    // 0x060005D7  slot 65535  RVA 0x022DAC34
    public bool IsRenderMeshFlag(int renderMeshIndex, uint flag);
    // 0x060005D8  slot 65535  RVA 0x022DACEC
    public void SetRenderMeshActive(int renderMeshIndex, bool sw);
    // 0x060005D9  slot 65535  RVA 0x022DAEC8
    public void AddUseRenderMesh(int renderMeshIndex);
    // 0x060005DA  slot 65535  RVA 0x022DB060
    public void RemoveUseRenderMesh(int renderMeshIndex);
    // 0x060005DB  slot 65535  RVA 0x022DB1F8
    public void LinkRenderMesh(int renderMeshIndex, int childMeshVertexStart, int childMeshWeightStart, int virtualMeshVertexStart, int sharedVirtualMeshVertexStart);
    // 0x060005DC  slot 65535  RVA 0x022DB3A0
    public void UnlinkRenderMesh(int renderMeshIndex, int childMeshVertexStart, int childMeshWeightStart, int virtualMeshVertexStart, int sharedVirtualMeshVertexStart);
    // 0x060005DD  slot 65535  RVA 0x022DB574
    internal void CopyToRenderMeshLocalPositionData(int renderMeshIndex, UnityEngine.Mesh mesh, int bufferIndex);
    // 0x060005DE  slot 65535  RVA 0x022DB658
    internal void CopyToRenderMeshLocalNormalTangentData(int renderMeshIndex, UnityEngine.Mesh mesh, int bufferIndex, bool normal, bool tangent);
    // 0x060005DF  slot 65535  RVA 0x022DB7F0
    internal void CopyToRenderMeshBoneWeightData(int renderMeshIndex, UnityEngine.Mesh mesh, UnityEngine.Mesh sharedMesh, int bufferIndex);
    // 0x060005E0  slot 65535  RVA 0x022DB94C
    internal void CopyToRenderMeshWorldData(int renderMeshIndex, UnityEngine.Transform target, UnityEngine.Vector3[] vertices, UnityEngine.Vector3[] normals, UnityEngine.Vector3[] tangents);
    // 0x060005E1  slot 65535  RVA 0x022DBBAC
    internal System.Collections.Generic.List<int> GetVertexUseList(int renderMeshIndex);
    // 0x060005E2  slot 65535  RVA 0x022DBCF0
    public int get_RenderMeshCount();
    // 0x060005E3  slot 65535  RVA 0x022DBD44
    public int get_RenderMeshVertexCount();
    // 0x060005E4  slot 65535  RVA 0x022DBDEC
    public int get_RenderMeshUseCount();
    // 0x060005E5  slot 65535  RVA 0x022DBF38
    public int get_RenderMeshVertexUseCount();
    // 0x060005E6  slot 65535  RVA 0x022DC000
    public int get_RenderMeshPauseCount();
    // 0x060005E7  slot 65535  RVA 0x022D5F60
    internal void SetDelayedCalculatedFlag();
    // 0x060005E8  slot 65535  RVA 0x022D57A8
    internal void ClearWritingList();
    // 0x060005E9  slot 65535  RVA 0x022D5870
    internal void MeshCalculation(int bufferIndex);
    // 0x060005EA  slot 65535  RVA 0x022D5B14
    internal void NormalWriting(int bufferIndex);
    // 0x060005EB  slot 65535  RVA 0x022DC0D8
    public void .ctor();
    // 0x17000109
    public ReturnType SharedVirtualMeshCount { get; set; }
    // 0x1700010A
    public ReturnType VirtualMeshCount { get; set; }
    // 0x1700010B
    public ReturnType VirtualMeshVertexCount { get; set; }
    // 0x1700010C
    public T VirtualMeshTriangleCount { get; set; }
    // 0x1700010D
    public T VirtualMeshVertexUseCount { get; set; }
    // 0x1700010E
    public FieldType VirtualMeshUseCount { get; set; }
    // 0x1700010F
    public FieldType VirtualMeshPauseCount { get; set; }
    // 0x17000110
    public T SharedRenderMeshCount { get; set; }
    // 0x17000111
    public T SharedChildMeshCount { get; set; }
    // 0x17000112
    public T RenderMeshCount { get; set; }
    // 0x17000113
    public T RenderMeshVertexCount { get; set; }
    // 0x17000114
    public T RenderMeshUseCount { get; set; }
    // 0x17000115
    public T RenderMeshVertexUseCount { get; set; }
    // 0x17000116
    public T RenderMeshPauseCount { get; set; }
  }
}

  // token 0x020000BC
  public sealed struct ParticleFlag
  {
    // 0x040005D5
    uint flag;
    // 0x0600061A  slot 65535  RVA 0x0393889C
    public void .ctor(uint[] flags);
    // 0x0600061B  slot 65535  RVA 0x0393879C
    public bool IsFlag(uint flag);
    // 0x0600061C  slot 65535  RVA 0x03938904
    public void SetFlag(uint flag, bool sw);
    // 0x0600061D  slot 65535  RVA 0x039348B4
    public bool IsValid();
    // 0x0600061E  slot 65535  RVA 0x03938920
    public void SetEnable(bool sw);
    // 0x0600061F  slot 65535  RVA 0x039348C0
    public bool IsFixed();
    // 0x06000620  slot 65535  RVA 0x0393893C
    public bool IsMove();
    // 0x06000621  slot 65535  RVA 0x03933288
    public bool IsKinematic();
    // 0x06000622  slot 65535  RVA 0x0393894C
    public bool IsHold();
    // 0x06000623  slot 65535  RVA 0x039348D0
    public bool IsCollider();
    // 0x06000624  slot 65535  RVA 0x0393878C
    public bool IsReadTransform();
    // 0x06000625  slot 65535  RVA 0x03938958
    public bool IsWriteTransform();
    // 0x06000626  slot 65535  RVA 0x03938964
    public bool IsRestoreTransform();
    // 0x06000627  slot 65535  RVA 0x03938970
    public bool IsUnityPhysics();
    // 0x06000628  slot 65535  RVA 0x0393897C
    public bool IsReadSclTransform();
    // 0x06000629  slot 65535  RVA 0x03938988
    public bool IsParentTransform();
  }

  // token 0x020000BD
  private sealed struct CopyBoneToParticleJob
  {
    // 0x040005D6
    Unity.Collections.NativeArray<TeamData> teamData;
    // 0x040005D7
    Unity.Collections.NativeArray<WorldInfluence> teamWorldInfluenceList;
    // 0x040005D8
    Unity.Collections.NativeArray<ParticleFlag> flagList;
    // 0x040005D9
    Unity.Collections.NativeArray<float> depthList;
    // 0x040005DA
    Unity.Collections.NativeArray<int> transformIndexList;
    // 0x040005DB
    Unity.Collections.NativeArray<Unity.Mathematics.float3> localPosList;
    // 0x040005DC
    Unity.Collections.NativeArray<int> teamIdList;
    // 0x040005DD
    Unity.Collections.NativeArray<Unity.Mathematics.float3> velocityList;
    // 0x040005DE
    Unity.Collections.NativeArray<Unity.Mathematics.float3> bonePosList;
    // 0x040005DF
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> boneRotList;
    // 0x040005E0
    Unity.Collections.NativeArray<Unity.Mathematics.float3> boneSclList;
    // 0x040005E1
    Unity.Collections.NativeArray<Unity.Mathematics.float3> posList;
    // 0x040005E2
    Unity.Collections.NativeArray<Unity.Mathematics.float3> oldPosList;
    // 0x040005E3
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> oldRotList;
    // 0x040005E4
    Unity.Collections.NativeArray<Unity.Mathematics.float3> oldSlowPosList;
    // 0x040005E5
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> rotList;
    // 0x040005E6
    Unity.Collections.NativeArray<Unity.Mathematics.float3> snapBasePosList;
    // 0x040005E7
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> snapBaseRotList;
    // 0x040005E8
    Unity.Collections.NativeArray<Unity.Mathematics.float3> oldBasePosList;
    // 0x040005E9
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> oldBaseRotList;
    // 0x040005EA
    Unity.Collections.NativeArray<Unity.Mathematics.float3> nextPosList;
    // 0x0600062A  slot 4  RVA 0x03937EB8
    public virtual sealed void Execute(int index);
  }

  // token 0x020000BE
  private sealed struct ResetParticleJob
  {
    // 0x040005EB
    Unity.Collections.NativeArray<TeamData> teamData;
    // 0x040005EC
    Unity.Collections.NativeArray<ParticleFlag> flagList;
    // 0x040005ED
    Unity.Collections.NativeArray<int> teamIdList;
    // 0x040005EE
    Unity.Collections.NativeArray<Unity.Mathematics.float3> snapBasePosList;
    // 0x040005EF
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> snapBaseRotList;
    // 0x040005F0
    Unity.Collections.NativeArray<Unity.Mathematics.float3> basePosList;
    // 0x040005F1
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> baseRotList;
    // 0x040005F2
    Unity.Collections.NativeArray<Unity.Mathematics.float3> oldBasePosList;
    // 0x040005F3
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> oldBaseRotList;
    // 0x040005F4
    Unity.Collections.NativeArray<Unity.Mathematics.float3> posList;
    // 0x040005F5
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> rotList;
    // 0x040005F6
    Unity.Collections.NativeArray<Unity.Mathematics.float3> oldPosList;
    // 0x040005F7
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> oldRotList;
    // 0x040005F8
    Unity.Collections.NativeArray<Unity.Mathematics.float3> oldSlowPosList;
    // 0x040005F9
    Unity.Collections.NativeArray<Unity.Mathematics.float3> velocityList;
    // 0x040005FA
    Unity.Collections.NativeArray<Unity.Mathematics.float3> nextPosList;
    // 0x040005FB
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> nextRotList;
    // 0x040005FC
    Unity.Collections.NativeArray<Unity.Mathematics.float3> localPosList;
    // 0x0600062B  slot 4  RVA 0x03938994
    public virtual sealed void Execute(int index);
  }

  // token 0x020000BF
  private sealed struct CopyParticleToBoneJob
  {
    // 0x040005FD
    Unity.Collections.NativeArray<ParticleFlag> flagList;
    // 0x040005FE
    Unity.Collections.NativeArray<Unity.Mathematics.float3> posList;
    // 0x040005FF
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> rotList;
    // 0x04000600
    Unity.Collections.NativeMultiHashMap<int, int> transformParticleIndexMap;
    // 0x04000601
    Unity.Collections.NativeArray<int> writeBoneIndexList;
    // 0x04000602
    Unity.Collections.NativeArray<Unity.Mathematics.float3> bonePosList;
    // 0x04000603
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> boneRotList;
    // 0x0600062C  slot 4  RVA 0x039387AC
    public virtual sealed void Execute(int index);
  }

namespace MagicaCloth
{
  // token 0x020000BB
  public class PhysicsManagerParticleData : MagicaCloth.PhysicsManagerAccess
  {
    // 0x040005A2
    uint Flag_Enable;
    // 0x040005A3
    uint Flag_Kinematic;
    // 0x040005A4
    uint Flag_Hold;
    // 0x040005A5
    uint Flag_Collider;
    // 0x040005A6
    uint Flag_Plane;
    // 0x040005A7
    uint Flag_CapsuleX;
    // 0x040005A8
    uint Flag_CapsuleY;
    // 0x040005A9
    uint Flag_CapsuleZ;
    // 0x040005AA
    uint Flag_Box;
    // 0x040005AB
    uint Flag_TriangleRotation;
    // 0x040005AC
    uint Flag_Transform_Read_Pos;
    // 0x040005AD
    uint Flag_Transform_Read_Rot;
    // 0x040005AE
    uint Flag_Transform_Read_Base;
    // 0x040005AF
    uint Flag_Transform_Read_Local;
    // 0x040005B0
    uint Flag_Transform_Read_Scl;
    // 0x040005B1
    uint Flag_Transform_Write;
    // 0x040005B2
    uint Flag_Transform_Restore;
    // 0x040005B3
    uint Flag_Transform_UnityPhysics;
    // 0x040005B4
    uint Flag_Transform_Parent;
    // 0x040005B5
    uint Flag_Step_Update;
    // 0x040005B6
    uint Flag_Reset_Position;
    // 0x040005B7
    MagicaCloth.FixedChunkNativeArray<ParticleFlag> flagList;
    // 0x040005B8
    MagicaCloth.FixedChunkNativeArray<int> teamIdList;
    // 0x040005B9
    MagicaCloth.FixedChunkNativeArray<Unity.Mathematics.float3> posList;
    // 0x040005BA
    MagicaCloth.FixedChunkNativeArray<Unity.Mathematics.quaternion> rotList;
    // 0x040005BB
    MagicaCloth.FixedChunkNativeArray<Unity.Mathematics.float3> oldPosList;
    // 0x040005BC
    MagicaCloth.FixedChunkNativeArray<Unity.Mathematics.quaternion> oldRotList;
    // 0x040005BD
    MagicaCloth.FixedChunkNativeArray<Unity.Mathematics.float3> oldSlowPosList;
    // 0x040005BE
    MagicaCloth.FixedChunkNativeArray<Unity.Mathematics.float3> localPosList;
    // 0x040005BF
    MagicaCloth.FixedChunkNativeArray<Unity.Mathematics.float3> basePosList;
    // 0x040005C0
    MagicaCloth.FixedChunkNativeArray<Unity.Mathematics.quaternion> baseRotList;
    // 0x040005C1
    MagicaCloth.FixedChunkNativeArray<Unity.Mathematics.float3> snapBasePosList;
    // 0x040005C2
    MagicaCloth.FixedChunkNativeArray<Unity.Mathematics.quaternion> snapBaseRotList;
    // 0x040005C3
    MagicaCloth.FixedChunkNativeArray<Unity.Mathematics.float3> oldBasePosList;
    // 0x040005C4
    MagicaCloth.FixedChunkNativeArray<Unity.Mathematics.quaternion> oldBaseRotList;
    // 0x040005C5
    MagicaCloth.FixedChunkNativeArray<float> depthList;
    // 0x040005C6
    MagicaCloth.FixedChunkNativeArray<Unity.Mathematics.float3> radiusList;
    // 0x040005C7
    MagicaCloth.FixedChunkNativeArray<int> restoreTransformIndexList;
    // 0x040005C8
    MagicaCloth.FixedChunkNativeArray<int> transformIndexList;
    // 0x040005C9
    MagicaCloth.FixedChunkNativeArray<float> frictionList;
    // 0x040005CA
    MagicaCloth.FixedChunkNativeArray<float> staticFrictionList;
    // 0x040005CB
    MagicaCloth.FixedChunkNativeArray<Unity.Mathematics.float3> velocityList;
    // 0x040005CC
    MagicaCloth.FixedChunkNativeArray<int> collisionLinkIdList;
    // 0x040005CD
    MagicaCloth.FixedChunkNativeArray<Unity.Mathematics.float3> collisionNormalList;
    // 0x040005CE
    MagicaCloth.FixedChunkNativeArray<Unity.Mathematics.float3> nextPos0List;
    // 0x040005CF
    MagicaCloth.FixedChunkNativeArray<Unity.Mathematics.float3> nextPos1List;
    // 0x040005D0
    int nextPosSwitch;
    // 0x040005D1
    MagicaCloth.FixedChunkNativeArray<Unity.Mathematics.quaternion> nextRot0List;
    // 0x040005D2
    MagicaCloth.FixedChunkNativeArray<Unity.Mathematics.quaternion> nextRot1List;
    // 0x040005D3
    int nextRotSwitch;
    // 0x040005D4
    int colliderCount;
    // 0x06000601  slot 5  RVA 0x0278FC54
    public virtual void Create();
    // 0x06000602  slot 6  RVA 0x027909FC
    public virtual void Dispose();
    // 0x06000603  slot 65535  RVA 0x0279007C
    public MagicaCloth.ChunkData CreateParticle(uint flag, int team, Unity.Mathematics.float3 wpos, Unity.Mathematics.quaternion wrot, float depth, Unity.Mathematics.float3 radius, Unity.Mathematics.float3 targetLocalPos);
    // 0x06000604  slot 65535  RVA 0x02790C64
    public MagicaCloth.ChunkData CreateParticle(int team, int count, System.Func<int, uint> funcFlag, System.Func<int, Unity.Mathematics.float3> funcWpos, System.Func<int, Unity.Mathematics.quaternion> funcWrot, System.Func<int, float> funcDepth, System.Func<int, Unity.Mathematics.float3> funcRadius, System.Func<int, Unity.Mathematics.float3> funcTargetLocalPos);
    // 0x06000605  slot 65535  RVA 0x027914AC
    public void RemoveParticle(MagicaCloth.ChunkData c);
    // 0x06000606  slot 65535  RVA 0x027904D0
    public void SetEnable(MagicaCloth.ChunkData c, bool sw, System.Func<int, UnityEngine.Transform> funcTarget, System.Func<int, Unity.Mathematics.float3> funcLpos, System.Func<int, Unity.Mathematics.quaternion> funcLrot);
    // 0x06000607  slot 65535  RVA 0x02791864
    public void SetRadius(int index, Unity.Mathematics.float3 radius);
    // 0x06000608  slot 65535  RVA 0x027918F0
    public void SetLocalPos(int index, UnityEngine.Vector3 lpos);
    // 0x06000609  slot 65535  RVA 0x02791988
    public int get_Count();
    // 0x0600060A  slot 65535  RVA 0x027919F4
    public int get_Length();
    // 0x0600060B  slot 65535  RVA 0x02791A44
    public int get_ColliderCount();
    // 0x0600060C  slot 65535  RVA 0x02791A4C
    public bool IsValid(int index);
    // 0x0600060D  slot 65535  RVA 0x02791B10
    public int GetTeamId(int index);
    // 0x0600060E  slot 65535  RVA 0x02791B74
    public void ResetFuturePredictionTransform(int index);
    // 0x0600060F  slot 65535  RVA 0x02791C0C
    public void ResetFuturePredictionTransform(MagicaCloth.ChunkData c);
    // 0x06000610  slot 65535  RVA 0x02791C58
    public MagicaCloth.FixedChunkNativeArray<Unity.Mathematics.float3> get_InNextPosList();
    // 0x06000611  slot 65535  RVA 0x02791C74
    public MagicaCloth.FixedChunkNativeArray<Unity.Mathematics.float3> get_OutNextPosList();
    // 0x06000612  slot 65535  RVA 0x02791C90
    public void SwitchingNextPosList();
    // 0x06000613  slot 65535  RVA 0x02791CB4
    public MagicaCloth.FixedChunkNativeArray<Unity.Mathematics.quaternion> get_InNextRotList();
    // 0x06000614  slot 65535  RVA 0x02791CD0
    public MagicaCloth.FixedChunkNativeArray<Unity.Mathematics.quaternion> get_OutNextRotList();
    // 0x06000615  slot 65535  RVA 0x02791CEC
    public void SwitchingNextRotList();
    // 0x06000616  slot 65535  RVA 0x02791D10
    public void UpdateBoneToParticle();
    // 0x06000617  slot 65535  RVA 0x027921BC
    public void UpdateResetParticle();
    // 0x06000618  slot 65535  RVA 0x027925B8
    public bool UpdateParticleToBone();
    // 0x06000619  slot 65535  RVA 0x027927F8
    public void .ctor();
    // 0x17000117
    public T Count { get; set; }
    // 0x17000118
    public T Length { get; set; }
    // 0x17000119
    public T ColliderCount { get; set; }
    // 0x1700011A
    public ReturnType InNextPosList { get; set; }
    // 0x1700011B
    public ReturnType OutNextPosList { get; set; }
    // 0x1700011C
    public FieldType InNextRotList { get; set; }
    // 0x1700011D
    public FieldType OutNextRotList { get; set; }
  }
}

  // token 0x020000C1
  public sealed enum ForceMode
  {
    // 0x0400061F
    int value__;
    // 0x04000620
    ForceMode None;
    // 0x04000621
    ForceMode VelocityAdd;
    // 0x04000622
    ForceMode VelocityChange;
    // 0x04000623
    ForceMode VelocityAddWithoutMass;
    // 0x04000624
    ForceMode VelocityChangeWithoutMass;
  }

  // token 0x020000C2
  public sealed struct TeamData
  {
    // 0x04000625
    MagicaCloth.ChunkData particleChunk;
    // 0x04000626
    MagicaCloth.ChunkData colliderChunk;
    // 0x04000627
    MagicaCloth.ChunkData skinningBoneChunk;
    // 0x04000628
    uint flag;
    // 0x04000629
    float dynamicFriction;
    // 0x0400062A
    float staticFriction;
    // 0x0400062B
    float selfCollisionRange;
    // 0x0400062C
    int boneIndex;
    // 0x0400062D
    Unity.Mathematics.float3 initScale;
    // 0x0400062E
    float scaleRatio;
    // 0x0400062F
    Unity.Mathematics.float3 scaleDirection;
    // 0x04000630
    Unity.Mathematics.float4 quaternionScale;
    // 0x04000631
    float time;
    // 0x04000632
    float oldTime;
    // 0x04000633
    float addTime;
    // 0x04000634
    float timeScale;
    // 0x04000635
    float nowTime;
    // 0x04000636
    float startTime;
    // 0x04000637
    int updateCount;
    // 0x04000638
    float blendRatio;
    // 0x04000639
    Unity.Mathematics.float3 externalForce;
    // 0x0400063A
    float forceMassInfluence;
    // 0x0400063B
    float forceWindInfluence;
    // 0x0400063C
    float forceWindRandomScale;
    // 0x0400063D
    float forceWindSynchronization;
    // 0x0400063E
    float velocityWeight;
    // 0x0400063F
    float velocityRecoverySpeed;
    // 0x04000640
    Unity.Mathematics.float3 gravityDirection;
    // 0x04000641
    ForceMode forceMode;
    // 0x04000642
    Unity.Mathematics.float3 impactForce;
    // 0x04000643
    int calcCount;
    // 0x04000644
    bool lowAccuracy;
    // 0x04000645
    short restoreDistanceGroupIndex;
    // 0x04000646
    short triangleBendGroupIndex;
    // 0x04000647
    short clampDistanceGroupIndex;
    // 0x04000648
    short clampDistance2GroupIndex;
    // 0x04000649
    short clampPositionGroupIndex;
    // 0x0400064A
    short clampRotationGroupIndex;
    // 0x0400064B
    short restoreRotationGroupIndex;
    // 0x0400064C
    short adjustRotationGroupIndex;
    // 0x0400064D
    short springGroupIndex;
    // 0x0400064E
    short volumeGroupIndex;
    // 0x0400064F
    short airLineGroupIndex;
    // 0x04000650
    short lineWorkerGroupIndex;
    // 0x04000651
    short triangleWorkerGroupIndex;
    // 0x04000652
    short selfCollisionGroupIndex;
    // 0x04000653
    short edgeCollisionGroupIndex;
    // 0x04000654
    short penetrationGroupIndex;
    // 0x04000655
    short baseSkinningGroupIndex;
    // 0x04000656
    short twistGroupIndex;
    // 0x04000657
    short compositeRotationGroupIndex;
    // 0x06000666  slot 65535  RVA 0x03939E7C
    public bool IsActive();
    // 0x06000667  slot 65535  RVA 0x03939E88
    public bool IsRunning();
    // 0x06000668  slot 65535  RVA 0x03939E98
    public bool IsUpdate(int runCount);
    // 0x06000669  slot 65535  RVA 0x03939EA8
    public bool IsInterpolate();
    // 0x0600066A  slot 65535  RVA 0x03939EB4
    public bool IsPhysicsUpdate();
    // 0x0600066B  slot 65535  RVA 0x03939EC0
    public bool IsFlag(uint flag);
    // 0x0600066C  slot 65535  RVA 0x03939ED0
    public void SetFlag(uint flag, bool sw);
    // 0x0600066D  slot 65535  RVA 0x03939EEC
    public bool IsReset();
    // 0x0600066E  slot 65535  RVA 0x03939EFC
    public bool IsPause();
  }

  // token 0x020000C3
  public sealed struct WorldInfluence
  {
    // 0x04000658
    MagicaCloth.CurveParam moveInfluence;
    // 0x04000659
    MagicaCloth.CurveParam rotInfluence;
    // 0x0400065A
    float maxMoveSpeed;
    // 0x0400065B
    float maxRotationSpeed;
    // 0x0400065C
    Unity.Mathematics.float3 nowPosition;
    // 0x0400065D
    Unity.Mathematics.float3 oldPosition;
    // 0x0400065E
    Unity.Mathematics.float3 moveOffset;
    // 0x0400065F
    float moveIgnoreRatio;
    // 0x04000660
    Unity.Mathematics.quaternion nowRotation;
    // 0x04000661
    Unity.Mathematics.quaternion oldRotation;
    // 0x04000662
    Unity.Mathematics.quaternion rotationOffset;
    // 0x04000663
    float rotationIgnoreRatio;
    // 0x04000664
    int resetTeleport;
    // 0x04000665
    float teleportDistance;
    // 0x04000666
    float teleportRotation;
    // 0x04000667
    TeleportMode teleportMode;
    // 0x04000668
    float stabilizationTime;
    // 0x04000669
    float clampRotationLimit;
  }

  // token 0x020000C4
  public sealed struct WindInfo
  {
    // 0x0400066A
    int windCount;
    // 0x0400066B
    Unity.Mathematics.int4 windDataIndexList;
    // 0x0400066C
    Unity.Mathematics.float3x4 windDirectionList;
    // 0x0400066D
    Unity.Mathematics.float4 windMainList;
  }

  // token 0x020000C5
  private sealed struct PreProcessTeamDataJob
  {
    // 0x0400066E
    float deltaTime;
    // 0x0400066F
    float physicsDeltaTime;
    // 0x04000670
    float updateDeltaTime;
    // 0x04000671
    float globalTimeScale;
    // 0x04000672
    int maxUpdateCount;
    // 0x04000673
    float unityTimeScale;
    // 0x04000674
    float elapsedTime;
    // 0x04000675
    Unity.Collections.NativeArray<TeamData> teamData;
    // 0x04000676
    Unity.Collections.NativeArray<WorldInfluence> teamWorldInfluenceList;
    // 0x04000677
    Unity.Collections.NativeArray<WindInfo> teamWindInfoList;
    // 0x04000678
    Unity.Collections.NativeArray<Unity.Mathematics.float3> bonePosList;
    // 0x04000679
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> boneRotList;
    // 0x0400067A
    Unity.Collections.NativeArray<Unity.Mathematics.float3> boneSclList;
    // 0x0400067B
    int windCount;
    // 0x0400067C
    Unity.Collections.NativeArray<WindData> windData;
    // 0x0600066F  slot 4  RVA 0x03938E5C
    public virtual sealed void Execute(int teamId);
    // 0x06000670  slot 65535  RVA 0x0393978C
    private void UpdateTime(TeamData tdata, bool reset, float dtime);
    // 0x06000671  slot 65535  RVA 0x039398A4
    private void Wind(TeamData tdata, Unity.Mathematics.float3 pos, int teamId);
  }

  // token 0x020000C6
  private sealed struct PostProcessTeamDataJob
  {
    // 0x0400067D
    int fixedUpdateCount;
    // 0x0400067E
    Unity.Collections.NativeArray<TeamData> teamData;
    // 0x0400067F
    Unity.Collections.NativeArray<WorldInfluence> teamWorldInfluenceList;
    // 0x06000672  slot 4  RVA 0x03938BEC
    public virtual sealed void Execute(int index);
  }

  // token 0x020000C7
  private sealed class <>c
  {
    // 0x04000680
    <>c <>9;
    // 0x04000681
    System.Action<int> <>9__76_0;
    // 0x06000673  slot 65535  RVA 0x03938B1C
    private static void .cctor();
    // 0x06000674  slot 65535  RVA 0x03938B7C
    public void .ctor();
    // 0x06000675  slot 65535  RVA 0x03938B84
    internal void <ResetFuturePredictionCollidere>b__76_0(int pindex);
  }

namespace MagicaCloth
{
  // token 0x020000C0
  public class PhysicsManagerTeamData : MagicaCloth.PhysicsManagerAccess
  {
    // 0x04000604
    uint Flag_Enable;
    // 0x04000605
    uint Flag_Interpolate;
    // 0x04000606
    uint Flag_FixedNonRotation;
    // 0x04000607
    uint Flag_AnimatedPose;
    // 0x04000608
    uint Flag_IgnoreClampPositionVelocity;
    // 0x04000609
    uint Flag_Collision;
    // 0x0400060A
    uint Flag_AfterCollision;
    // 0x0400060B
    uint Flag_UpdatePhysics;
    // 0x0400060C
    uint Flag_Pause;
    // 0x0400060D
    uint Flag_Reset_WorldInfluence;
    // 0x0400060E
    uint Flag_Reset_Position;
    // 0x0400060F
    uint Flag_Reset_Keep;
    // 0x04000610
    uint Flag_Wind;
    // 0x04000611
    MagicaCloth.FixedNativeList<TeamData> teamDataList;
    // 0x04000612
    MagicaCloth.FixedNativeList<MagicaCloth.CurveParam> teamMassList;
    // 0x04000613
    MagicaCloth.FixedNativeList<MagicaCloth.CurveParam> teamGravityList;
    // 0x04000614
    MagicaCloth.FixedNativeList<MagicaCloth.CurveParam> teamDragList;
    // 0x04000615
    MagicaCloth.FixedNativeList<MagicaCloth.CurveParam> teamMaxVelocityList;
    // 0x04000616
    MagicaCloth.FixedNativeList<MagicaCloth.CurveParam> teamDepthInfluenceList;
    // 0x04000617
    MagicaCloth.FixedNativeList<WorldInfluence> teamWorldInfluenceList;
    // 0x04000618
    MagicaCloth.FixedNativeList<WindInfo> teamWindInfoList;
    // 0x04000619
    MagicaCloth.FixedMultiNativeList<int> colliderList;
    // 0x0400061A
    MagicaCloth.FixedMultiNativeList<int> skinningBoneList;
    // 0x0400061B
    System.Collections.Generic.Dictionary<int, MagicaCloth.PhysicsTeam> teamComponentDict;
    // 0x0400061C
    int activeTeamCount;
    // 0x0400061D
    int normalUpdateCount;
    // 0x0400061E
    int physicsUpdateCount;
    // 0x0600062D  slot 5  RVA 0x02792810
    public virtual void Create();
    // 0x0600062E  slot 6  RVA 0x02792E18
    public virtual void Dispose();
    // 0x0600062F  slot 65535  RVA 0x02792F84
    public int get_TeamCount();
    // 0x06000630  slot 65535  RVA 0x02792FE0
    public int get_TeamLength();
    // 0x06000631  slot 65535  RVA 0x0279302C
    public int get_ActiveTeamCount();
    // 0x06000632  slot 65535  RVA 0x02793034
    public int get_ColliderCount();
    // 0x06000633  slot 65535  RVA 0x02793090
    public int get_NormalUpdateCount();
    // 0x06000634  slot 65535  RVA 0x02793098
    public int get_PhysicsUpdateCount();
    // 0x06000635  slot 65535  RVA 0x027930A0
    public int get_PauseCount();
    // 0x06000636  slot 65535  RVA 0x02792A0C
    public int CreateTeam(MagicaCloth.PhysicsTeam team, uint flag);
    // 0x06000637  slot 65535  RVA 0x02793158
    public void RemoveTeam(int teamId);
    // 0x06000638  slot 65535  RVA 0x027932C0
    public void SetEnable(int teamId, bool sw);
    // 0x06000639  slot 65535  RVA 0x02793464
    public bool IsValid(int teamId);
    // 0x0600063A  slot 65535  RVA 0x02793470
    public bool IsValidData(int teamId);
    // 0x0600063B  slot 65535  RVA 0x027934EC
    public bool IsActive(int teamId);
    // 0x0600063C  slot 65535  RVA 0x027932D8
    public void SetFlag(int teamId, uint flag, bool sw);
    // 0x0600063D  slot 65535  RVA 0x02793574
    public bool IsFlag(int teamId, uint flag);
    // 0x0600063E  slot 65535  RVA 0x0279360C
    public void SetParticleChunk(int teamId, MagicaCloth.ChunkData chunk);
    // 0x0600063F  slot 65535  RVA 0x02793718
    public void SetFriction(int teamId, float dynamicFriction, float staticFriction);
    // 0x06000640  slot 65535  RVA 0x02793880
    public void SetMass(int teamId, MagicaCloth.BezierParam mass);
    // 0x06000641  slot 65535  RVA 0x02793910
    public void SetGravity(int teamId, MagicaCloth.BezierParam gravity);
    // 0x06000642  slot 65535  RVA 0x027939A0
    public void SetGravityDirection(int teamId, Unity.Mathematics.float3 dir);
    // 0x06000643  slot 65535  RVA 0x02793BA8
    public void SetDrag(int teamId, MagicaCloth.BezierParam drag);
    // 0x06000644  slot 65535  RVA 0x02793C38
    public void SetMaxVelocity(int teamId, MagicaCloth.BezierParam maxVelocity);
    // 0x06000645  slot 65535  RVA 0x02793CC8
    public void SetExternalForce(int teamId, float massInfluence, float windInfluence, float windRandomScale, float windSynchronization);
    // 0x06000646  slot 65535  RVA 0x02793E30
    public void SetDepthInfluence(int teamId, MagicaCloth.BezierParam depthInfluence);
    // 0x06000647  slot 65535  RVA 0x02793EC0
    public void SetWorldInfluence(int teamId, float maxSpeed, float maxRotatinSpeed, MagicaCloth.BezierParam moveInfluence, MagicaCloth.BezierParam rotInfluence, bool resetTeleport, float teleportDistance, float teleportRotation, float resetStabilizationTime, TeleportMode teleportMode, bool useClampRotation, MagicaCloth.BezierParam clampRotation);
    // 0x06000648  slot 65535  RVA 0x02794068
    private float CalcClampRotationLimit(bool useClampRotation, MagicaCloth.BezierParam clampRotation);
    // 0x06000649  slot 65535  RVA 0x02794164
    public void SetWorldInfluence(int teamId, float maxSpeed, float maxRotationSpeed, MagicaCloth.BezierParam moveInfluence, MagicaCloth.BezierParam rotInfluence);
    // 0x0600064A  slot 65535  RVA 0x027942C0
    public void SetAfterTeleport(int teamId, bool resetTeleport, float teleportDistance, float teleportRotation, TeleportMode teleportMode);
    // 0x0600064B  slot 65535  RVA 0x027943DC
    public void SetStabilizationTime(int teamId, float resetStabilizationTime);
    // 0x0600064C  slot 65535  RVA 0x027944E4
    public void ResetWorldInfluenceTarget(int teamId, UnityEngine.Transform target);
    // 0x0600064D  slot 65535  RVA 0x027946CC
    public void SetClampRotation(int teamId, bool useClampRotation, MagicaCloth.BezierParam clampRotation);
    // 0x0600064E  slot 65535  RVA 0x027947E0
    public void SetSelfCollisionRange(int teamId, float range);
    // 0x0600064F  slot 65535  RVA 0x0279494C
    public void SetBoneIndex(int teamId, int boneIndex, UnityEngine.Vector3 initScale);
    // 0x06000650  slot 65535  RVA 0x02794AD0
    public void AddCollider(int teamId, int particleIndex);
    // 0x06000651  slot 65535  RVA 0x02794C7C
    public void RemoveCollider(int teamId, int particleIndex);
    // 0x06000652  slot 65535  RVA 0x02794DFC
    public void RemoveCollider(int teamId);
    // 0x06000653  slot 65535  RVA 0x02794F60
    public void ResetFuturePredictionCollidere(int teamId);
    // 0x06000654  slot 65535  RVA 0x027950F8
    public void AddSkinningBoneIndex(int teamId, System.Collections.Generic.List<UnityEngine.Transform> boneList);
    // 0x06000655  slot 65535  RVA 0x02795410
    public void RemoveSkinningBoneIndex(int teamId);
    // 0x06000656  slot 65535  RVA 0x02795600
    public void SetTimeScale(int teamId, float timeScale);
    // 0x06000657  slot 65535  RVA 0x02795758
    public float GetTimeScale(int teamId);
    // 0x06000658  slot 65535  RVA 0x027957D0
    public void SetBlendRatio(int teamId, float blendRatio);
    // 0x06000659  slot 65535  RVA 0x02795928
    public float GetBlendRatio(int teamId);
    // 0x0600065A  slot 65535  RVA 0x027959A0
    public void SetImpactForce(int teamId, Unity.Mathematics.float3 force, ForceMode mode);
    // 0x0600065B  slot 65535  RVA 0x02795B08
    public void ResetStabilizationTime(int teamId, float resetStabilizationTime);
    // 0x0600065C  slot 65535  RVA 0x02795C8C
    public void SetUpdateMode(int teamId, TeamUpdateMode updateMode);
    // 0x0600065D  slot 65535  RVA 0x02795DF0
    public void ChangeUseUnityPhysics(int teamId, bool sw);
    // 0x0600065E  slot 65535  RVA 0x02795F70
    private void ChangeParticleUseUnityPhysics(int pindex, bool unityPhysics);
    // 0x0600065F  slot 65535  RVA 0x027960BC
    internal void ChangeBoneFlag(int teamId, TeamCullingMode cullingMode, bool isCalculation);
    // 0x06000660  slot 65535  RVA 0x027962E4
    internal void EarlyUpdateTeamAlways();
    // 0x06000661  slot 65535  RVA 0x027964CC
    internal void PreUpdateTeamAlways();
    // 0x06000662  slot 65535  RVA 0x027969C4
    internal int CalcMaxUpdateCount(int ups, float deltaTime, float physicsDeltaTime, float updateDeltaTime);
    // 0x06000663  slot 65535  RVA 0x02796C8C
    internal void PreUpdateTeamData(float deltaTime, float physicsDeltaTime, float updateDeltaTime, int ups, int maxUpdateCount);
    // 0x06000664  slot 65535  RVA 0x02796F68
    internal void PostUpdateTeamData();
    // 0x06000665  slot 65535  RVA 0x02797078
    public void .ctor();
    // 0x1700011E
    public T TeamCount { get; set; }
    // 0x1700011F
    public T TeamLength { get; set; }
    // 0x17000120
    public T ActiveTeamCount { get; set; }
    // 0x17000121
    public T ColliderCount { get; set; }
    // 0x17000122
    public T NormalUpdateCount { get; set; }
    // 0x17000123
    public T PhysicsUpdateCount { get; set; }
    // 0x17000124
    public T PauseCount { get; set; }
  }
}

  // token 0x020000C9
  public sealed enum WindType
  {
    // 0x04000685
    int value__;
    // 0x04000686
    WindType None;
    // 0x04000687
    WindType Direction;
    // 0x04000688
    WindType Area;
  }

  // token 0x020000CA
  public sealed enum ShapeType
  {
    // 0x04000689
    int value__;
    // 0x0400068A
    ShapeType Box;
    // 0x0400068B
    ShapeType Sphere;
  }

  // token 0x020000CB
  public sealed enum DirectionType
  {
    // 0x0400068C
    int value__;
    // 0x0400068D
    DirectionType OneDirection;
    // 0x0400068E
    DirectionType Radial;
  }

  // token 0x020000CC
  public sealed struct WindData
  {
    // 0x0400068F
    uint flag;
    // 0x04000690
    WindType windType;
    // 0x04000691
    ShapeType shapeType;
    // 0x04000692
    int transformIndex;
    // 0x04000693
    Unity.Mathematics.float3 areaSize;
    // 0x04000694
    float main;
    // 0x04000695
    float turbulence;
    // 0x04000696
    float frequency;
    // 0x04000697
    Unity.Mathematics.float3 direction;
    // 0x04000698
    DirectionType directionType;
    // 0x04000699
    float areaVolume;
    // 0x0400069A
    float areaLength;
    // 0x0400069B
    MagicaCloth.CurveParam attenuation;
    // 0x06000681  slot 65535  RVA 0x03939E6C
    public bool IsFlag(uint flag);
    // 0x06000682  slot 65535  RVA 0x03939F08
    public void SetFlag(uint flag, bool sw);
    // 0x06000683  slot 65535  RVA 0x03939F24
    public void SetEnable(bool sw);
    // 0x06000684  slot 65535  RVA 0x03939E60
    public bool IsActive();
  }

namespace MagicaCloth
{
  // token 0x020000C8
  public class PhysicsManagerWindData : MagicaCloth.PhysicsManagerAccess
  {
    // 0x04000682
    uint Flag_Enable;
    // 0x04000683
    uint Flag_Addition;
    // 0x04000684
    MagicaCloth.FixedNativeList<WindData> windDataList;
    // 0x06000676  slot 5  RVA 0x027970F0
    public virtual void Create();
    // 0x06000677  slot 6  RVA 0x02797160
    public virtual void Dispose();
    // 0x06000678  slot 65535  RVA 0x027971BC
    public int CreateWind(WindType windType, ShapeType shapeType, Unity.Mathematics.float3 areaSize, bool addition, float main, float turbulence, float frequency, Unity.Mathematics.float3 direction, DirectionType directinType, float areaVolume, float areaLength, MagicaCloth.BezierParam attenuation);
    // 0x06000679  slot 65535  RVA 0x02797314
    public void RemoveWind(int windId);
    // 0x0600067A  slot 65535  RVA 0x0279738C
    public void SetEnable(int windId, bool sw, UnityEngine.Transform target);
    // 0x0600067B  slot 65535  RVA 0x02797500
    public bool IsActive(int windId);
    // 0x0600067C  slot 65535  RVA 0x027975B0
    public void SetFlag(int windId, uint flag, bool sw);
    // 0x0600067D  slot 65535  RVA 0x027976C0
    public void SetParameter(int windId, Unity.Mathematics.float3 areaSize, bool addition, float main, float turbulence, float frequency, Unity.Mathematics.float3 direction, float areaVolume, float areaLength, MagicaCloth.BezierParam attenuation);
    // 0x0600067E  slot 65535  RVA 0x02797858
    public int get_Count();
    // 0x0600067F  slot 65535  RVA 0x027978B4
    internal static Unity.Mathematics.float3 CalcWindForce(float time, Unity.Mathematics.float2 noiseBasePos, Unity.Mathematics.float3 mainDir, float main, float turbulence, float frequency, float randomScale);
    // 0x06000680  slot 65535  RVA 0x02798018
    public void .ctor();
    // 0x17000125
    public T Count { get; set; }
  }
}

namespace MagicaCloth
{
  // token 0x020000CD
  public interface PhysicsManagerWorker
  {
    // 0x0400069C
    MagicaCloth.MagicaPhysicsManager <Manager>k__BackingField;
    // 0x06000685  slot 65535  RVA 0x02798020
    public MagicaCloth.MagicaPhysicsManager get_Manager();
    // 0x06000686  slot 65535  RVA 0x02798028
    public void set_Manager(MagicaCloth.MagicaPhysicsManager value);
    // 0x06000687  slot 4  RVA 0x02798030
    protected virtual void Start();
    // 0x06000688  slot 65535  RVA 0x02798034
    public void Init(MagicaCloth.MagicaPhysicsManager manager);
    // 0x06000689  slot 5  no body
    public virtual void Create();
    // 0x0600068A  slot 6  no body
    public virtual void RemoveGroup(int group);
    // 0x0600068B  slot 7  no body
    public virtual void Release();
    // 0x0600068C  slot 8  no body
    public virtual void Warmup();
    // 0x0600068D  slot 9  no body
    public virtual Unity.Jobs.JobHandle PreUpdate(Unity.Jobs.JobHandle jobHandle);
    // 0x0600068E  slot 10  no body
    public virtual Unity.Jobs.JobHandle PostUpdate(Unity.Jobs.JobHandle jobHandle);
    // 0x0600068F  slot 65535  RVA 0x02798044
    protected void .ctor();
    // 0x17000126
    public T Manager { get; set; }
  }
}

namespace MagicaCloth
{
  // token 0x020000CE
  public interface ColliderComponent : MagicaCloth.ParticleComponent
  {
    // 0x0400069D
    bool isGlobal;
    // 0x0400069E
    UnityEngine.Vector3 center;
    // 0x06000690  slot 65535  RVA 0x02957C70
    public UnityEngine.Vector3 get_Center();
    // 0x06000691  slot 65535  RVA 0x02957C7C
    public void set_Center(UnityEngine.Vector3 value);
    // 0x06000692  slot 12  RVA 0x02957C8C
    protected virtual void OnInit();
    // 0x06000693  slot 13  RVA 0x02957D48
    protected virtual void OnDispose();
    // 0x06000694  slot 6  RVA 0x02958158
    public virtual int GetDataHash();
    // 0x06000695  slot 18  no body
    public virtual bool CalcNearPoint(UnityEngine.Vector3 pos, UnityEngine.Vector3 p, UnityEngine.Vector3 dir, UnityEngine.Vector3 d, bool skinning);
    // 0x06000696  slot 65535  RVA 0x029581BC
    public UnityEngine.Vector3 CalcLocalPos(UnityEngine.Vector3 pos);
    // 0x06000697  slot 65535  RVA 0x02958278
    public UnityEngine.Vector3 CalcLocalDir(UnityEngine.Vector3 dir);
    // 0x06000698  slot 65535  RVA 0x02957CCC
    public MagicaCloth.ChunkData CreateColliderParticle(int teamId);
    // 0x06000699  slot 65535  RVA 0x02958020
    public void RemoveColliderParticle(int teamId);
    // 0x0600069A  slot 19  no body
    protected virtual MagicaCloth.ChunkData CreateColliderParticleReal(int teamId);
    // 0x0600069B  slot 65535  RVA 0x029582C4
    protected void .ctor();
    // 0x17000127
    public T Center { get; set; }
  }
}

  // token 0x020000D0
  public sealed enum Axis
  {
    // 0x040006A3
    int value__;
    // 0x040006A4
    Axis X;
    // 0x040006A5
    Axis Y;
    // 0x040006A6
    Axis Z;
  }

namespace MagicaCloth
{
  // token 0x020000CF
  public class MagicaCapsuleCollider : MagicaCloth.ColliderComponent
  {
    // 0x0400069F
    Axis axis;
    // 0x040006A0
    float length;
    // 0x040006A1
    float startRadius;
    // 0x040006A2
    float endRadius;
    // 0x0600069C  slot 4  RVA 0x02725FFC
    public virtual MagicaCloth.ComponentType GetComponentType();
    // 0x0600069D  slot 65535  RVA 0x02726004
    private void OnValidate();
    // 0x0600069E  slot 17  RVA 0x02726048
    internal abstract void DataUpdate();
    // 0x0600069F  slot 6  RVA 0x02726410
    public virtual int GetDataHash();
    // 0x060006A0  slot 65535  RVA 0x0272651C
    public Axis get_AxisMode();
    // 0x060006A1  slot 65535  RVA 0x02726524
    public void set_AxisMode(Axis value);
    // 0x060006A2  slot 65535  RVA 0x02726530
    public float get_Length();
    // 0x060006A3  slot 65535  RVA 0x02726538
    public void set_Length(float value);
    // 0x060006A4  slot 65535  RVA 0x02726544
    public float get_StartRadius();
    // 0x060006A5  slot 65535  RVA 0x0272654C
    public void set_StartRadius(float value);
    // 0x060006A6  slot 65535  RVA 0x02726558
    public float get_EndRadius();
    // 0x060006A7  slot 65535  RVA 0x02726560
    public void set_EndRadius(float value);
    // 0x060006A8  slot 19  RVA 0x0272656C
    protected virtual MagicaCloth.ChunkData CreateColliderParticleReal(int teamId);
    // 0x060006A9  slot 65535  RVA 0x027263EC
    private uint GetCapsuleFlag();
    // 0x060006AA  slot 65535  RVA 0x0272668C
    public UnityEngine.Vector3 GetLocalDir();
    // 0x060006AB  slot 65535  RVA 0x027266B0
    public UnityEngine.Vector3 GetLocalUp();
    // 0x060006AC  slot 65535  RVA 0x027266CC
    public float GetScale();
    // 0x060006AD  slot 18  RVA 0x0272671C
    public virtual bool CalcNearPoint(UnityEngine.Vector3 pos, UnityEngine.Vector3 p, UnityEngine.Vector3 dir, UnityEngine.Vector3 d, bool skinning);
    // 0x060006AE  slot 65535  RVA 0x02726BF8
    public void .ctor();
    // 0x17000128
    public T AxisMode { get; set; }
    // 0x17000129
    public T Length { get; set; }
    // 0x1700012A
    public T StartRadius { get; set; }
    // 0x1700012B
    public T EndRadius { get; set; }
  }
}

namespace MagicaCloth
{
  // token 0x020000D1
  public class MagicaPlaneCollider : MagicaCloth.ColliderComponent
  {
    // 0x060006AF  slot 4  RVA 0x0272C9E8
    public virtual MagicaCloth.ComponentType GetComponentType();
    // 0x060006B0  slot 65535  RVA 0x0272C9F0
    private void OnValidate();
    // 0x060006B1  slot 17  RVA 0x0272CA34
    internal abstract void DataUpdate();
    // 0x060006B2  slot 19  RVA 0x0272CBFC
    protected virtual MagicaCloth.ChunkData CreateColliderParticleReal(int teamId);
    // 0x060006B3  slot 18  RVA 0x0272CCE4
    public virtual bool CalcNearPoint(UnityEngine.Vector3 pos, UnityEngine.Vector3 p, UnityEngine.Vector3 dir, UnityEngine.Vector3 d, bool skinning);
    // 0x060006B4  slot 65535  RVA 0x0272CE30
    public void .ctor();
  }
}

namespace MagicaCloth
{
  // token 0x020000D2
  public class MagicaSphereCollider : MagicaCloth.ColliderComponent
  {
    // 0x040006A7
    float radius;
    // 0x060006B5  slot 4  RVA 0x0272DB0C
    public virtual MagicaCloth.ComponentType GetComponentType();
    // 0x060006B6  slot 65535  RVA 0x0272DB14
    private void OnValidate();
    // 0x060006B7  slot 17  RVA 0x0272DB58
    internal abstract void DataUpdate();
    // 0x060006B8  slot 65535  RVA 0x0272DD84
    public float get_Radius();
    // 0x060006B9  slot 65535  RVA 0x0272DD8C
    public void set_Radius(float value);
    // 0x060006BA  slot 6  RVA 0x0272DD98
    public virtual int GetDataHash();
    // 0x060006BB  slot 19  RVA 0x0272DE14
    protected virtual MagicaCloth.ChunkData CreateColliderParticleReal(int teamId);
    // 0x060006BC  slot 65535  RVA 0x0272DF04
    public float GetScale();
    // 0x060006BD  slot 18  RVA 0x0272DF28
    public virtual bool CalcNearPoint(UnityEngine.Vector3 pos, UnityEngine.Vector3 p, UnityEngine.Vector3 dir, UnityEngine.Vector3 d, bool skinning);
    // 0x060006BE  slot 65535  RVA 0x0272E064
    public void .ctor();
    // 0x1700012C
    public T Radius { get; set; }
  }
}

namespace MagicaCloth
{
  // token 0x020000D3
  public interface ParticleComponent : MagicaCloth.BaseComponent
  {
    // 0x040006A8
    System.Collections.Generic.Dictionary<int, MagicaCloth.ChunkData> particleDict;
    // 0x040006A9
    MagicaCloth.RuntimeStatus status;
    // 0x060006BF  slot 65535  RVA 0x022CE868
    public MagicaCloth.RuntimeStatus get_Status();
    // 0x060006C0  slot 6  no body
    public virtual int GetDataHash();
    // 0x060006C1  slot 65535  RVA 0x022CE870
    public int get_CenterParticleIndex();
    // 0x060006C2  slot 7  RVA 0x022CE904
    protected virtual void Start();
    // 0x060006C3  slot 8  RVA 0x022CEA9C
    public virtual void OnEnable();
    // 0x060006C4  slot 9  RVA 0x022CEAE0
    public virtual void OnDisable();
    // 0x060006C5  slot 10  RVA 0x022CEB24
    protected virtual void OnDestroy();
    // 0x060006C6  slot 65535  RVA 0x022CE908
    private void Init();
    // 0x060006C7  slot 65535  RVA 0x022CEB60
    protected void OnUpdateStatus();
    // 0x060006C8  slot 11  RVA 0x022CEBB0
    public virtual bool VerifyData();
    // 0x060006C9  slot 12  RVA 0x022CEBB8
    protected virtual void OnInit();
    // 0x060006CA  slot 13  RVA 0x022CEBBC
    protected virtual void OnDispose();
    // 0x060006CB  slot 14  RVA 0x022CED9C
    protected virtual void OnUpdate();
    // 0x060006CC  slot 15  RVA 0x022CEDA0
    protected virtual void OnActive();
    // 0x060006CD  slot 16  RVA 0x022CEEE0
    protected virtual void OnInactive();
    // 0x060006CE  slot 65535  RVA 0x022CEDA4
    protected void EnableParticle();
    // 0x060006CF  slot 65535  RVA 0x022CEEE4
    protected void DisableParticle();
    // 0x060006D0  slot 65535  RVA 0x022CF040
    protected void EnableTeamParticle(int teamId);
    // 0x060006D1  slot 65535  RVA 0x022CF21C
    protected void DisableTeamParticle(int teamId);
    // 0x060006D2  slot 65535  RVA 0x022CF3F8
    protected void ReserveDataUpdate();
    // 0x060006D3  slot 17  RVA 0x022CF4EC
    internal abstract void DataUpdate();
    // 0x060006D4  slot 65535  RVA 0x022CF4F0
    internal void UpdateStatus();
    // 0x060006D5  slot 65535  RVA 0x022CF510
    protected MagicaCloth.ChunkData CreateParticle(uint flag, int teamId, float depth, Unity.Mathematics.float3 radius, Unity.Mathematics.float3 localPos);
    // 0x060006D6  slot 65535  RVA 0x022CF734
    protected void RemoveTeamParticle(int teamId);
    // 0x060006D7  slot 65535  RVA 0x022CEC1C
    protected void RemoveParticle();
    // 0x060006D8  slot 65535  RVA 0x022CF840
    protected UnityEngine.Transform UserTransform(int vindex);
    // 0x060006D9  slot 65535  RVA 0x022CF848
    protected Unity.Mathematics.float3 UserTransformLocalPosition(int vindex);
    // 0x060006DA  slot 65535  RVA 0x022CF874
    protected Unity.Mathematics.quaternion UserTransformLocalRotation(int vindex);
    // 0x060006DB  slot 65535  RVA 0x022CF8A0
    protected void .ctor();
    // 0x060006DC  slot 65535  RVA 0x022CF944
    private object <Init>b__11_0();
    // 0x1700012D
    public T Status { get; set; }
    // 0x1700012E
    public T CenterParticleIndex { get; set; }
  }
}

  // token 0x020000D5
  public sealed enum TeamUpdateMode
  {
    // 0x040006B2
    int value__;
    // 0x040006B3
    TeamUpdateMode Normal;
    // 0x040006B4
    TeamUpdateMode UnityPhysics;
  }

  // token 0x020000D6
  public sealed enum TeamCullingMode
  {
    // 0x040006B5
    int value__;
    // 0x040006B6
    TeamCullingMode Reset;
    // 0x040006B7
    TeamCullingMode Pause;
    // 0x040006B8
    TeamCullingMode Off;
  }

  // token 0x020000D7
  public sealed enum TeamSkinningMode
  {
    // 0x040006B9
    int value__;
    // 0x040006BA
    TeamSkinningMode None;
    // 0x040006BB
    TeamSkinningMode UserAnimation;
  }

namespace MagicaCloth
{
  // token 0x020000D4
  public interface PhysicsTeam : MagicaCloth.CoreComponent
  {
    // 0x040006AA
    MagicaCloth.PhysicsTeamData teamData;
    // 0x040006AB
    float userBlendWeight;
    // 0x040006AC
    TeamUpdateMode updateMode;
    // 0x040006AD
    TeamCullingMode cullingMode;
    // 0x040006AE
    TeamSkinningMode skinningMode;
    // 0x040006AF
    int teamId;
    // 0x040006B0
    MagicaCloth.ChunkData particleChunk;
    // 0x040006B1
    UnityEngine.Transform influenceTarget;
    // 0x060006DD  slot 19  RVA 0x0279804C
    public virtual int GetDataHash();
    // 0x060006DE  slot 65535  RVA 0x027980B0
    public int get_TeamId();
    // 0x060006DF  slot 65535  RVA 0x027980B8
    public MagicaCloth.PhysicsTeamData get_TeamData();
    // 0x060006E0  slot 65535  RVA 0x027980C0
    public MagicaCloth.ChunkData get_ParticleChunk();
    // 0x060006E1  slot 65535  RVA 0x027980D0
    public void set_InfluenceTarget(UnityEngine.Transform value);
    // 0x060006E2  slot 65535  RVA 0x027980D8
    public UnityEngine.Transform get_InfluenceTarget();
    // 0x060006E3  slot 65535  RVA 0x027980E0
    public float get_UserBlendWeight();
    // 0x060006E4  slot 65535  RVA 0x027980E8
    public void set_UserBlendWeight(float value);
    // 0x060006E5  slot 65535  RVA 0x02798110
    public TeamUpdateMode get_UpdateMode();
    // 0x060006E6  slot 65535  RVA 0x02798118
    protected void set_UpdateMode(TeamUpdateMode value);
    // 0x060006E7  slot 65535  RVA 0x02798120
    public TeamCullingMode get_CullingMode();
    // 0x060006E8  slot 65535  RVA 0x02798128
    public void set_CullingMode(TeamCullingMode value);
    // 0x060006E9  slot 65535  RVA 0x02798130
    public TeamSkinningMode get_SkinningMode();
    // 0x060006EA  slot 65535  RVA 0x02798138
    public void set_SkinningMode(TeamSkinningMode value);
    // 0x060006EB  slot 65535  RVA 0x02798140
    internal bool get_UseAnimatedPose();
    // 0x060006EC  slot 24  RVA 0x02798150
    protected virtual void OnInit();
    // 0x060006ED  slot 25  RVA 0x02798340
    protected virtual void OnDispose();
    // 0x060006EE  slot 26  RVA 0x027986D4
    protected virtual void OnUpdate();
    // 0x060006EF  slot 27  RVA 0x027986D8
    protected virtual void OnActive();
    // 0x060006F0  slot 28  RVA 0x02798758
    protected virtual void OnInactive();
    // 0x060006F1  slot 65535  RVA 0x027987F8
    public bool IsActive();
    // 0x060006F2  slot 65535  RVA 0x0279888C
    public bool IsValid();
    // 0x060006F3  slot 65535  RVA 0x02798920
    public MagicaCloth.ChunkData CreateParticle(int team, int count, System.Func<int, uint> funcFlag, System.Func<int, Unity.Mathematics.float3> funcWpos, System.Func<int, Unity.Mathematics.quaternion> funcWrot, System.Func<int, float> funcDepth, System.Func<int, Unity.Mathematics.float3> funcRadius, System.Func<int, Unity.Mathematics.float3> funcTargetLocalPos);
    // 0x060006F4  slot 65535  RVA 0x027989F4
    public void RemoveAllParticle();
    // 0x060006F5  slot 65535  RVA 0x02798A6C
    public void EnableParticle(System.Func<int, UnityEngine.Transform> funcTarget, System.Func<int, Unity.Mathematics.float3> funcLpos, System.Func<int, Unity.Mathematics.quaternion> funcLrot);
    // 0x060006F6  slot 65535  RVA 0x02798B00
    public void DisableParticle(System.Func<int, UnityEngine.Transform> funcTarget, System.Func<int, Unity.Mathematics.float3> funcLpos, System.Func<int, Unity.Mathematics.quaternion> funcLrot);
    // 0x060006F7  slot 38  RVA 0x02798BC8
    public virtual Error VerifyData();
    // 0x060006F8  slot 65535  RVA 0x02798BD0
    protected void .ctor();
    // 0x1700012F
    public T TeamId { get; set; }
    // 0x17000130
    public T TeamData { get; set; }
    // 0x17000131
    public T ParticleChunk { get; set; }
    // 0x17000132
    public T InfluenceTarget { get; set; }
    // 0x17000133
    public T UserBlendWeight { get; set; }
    // 0x17000134
    public T UpdateMode { get; set; }
    // 0x17000135
    public T CullingMode { get; set; }
    // 0x17000136
    public TProcessor SkinningMode { get; set; }
    // 0x17000137
    public FieldType UseAnimatedPose { get; set; }
  }
}

namespace MagicaCloth
{
  // token 0x020000D8
  public class PhysicsTeamData
  {
    // 0x040006BC
    System.Collections.Generic.List<MagicaCloth.ColliderComponent> colliderList;
    // 0x040006BD
    System.Collections.Generic.List<MagicaCloth.ColliderComponent> penetrationIgnoreColliderList;
    // 0x040006BE
    bool mergeAvatarCollider;
    // 0x040006BF
    System.Collections.Generic.List<MagicaCloth.ColliderComponent> addColliderList;
    // 0x060006F9  slot 4  RVA 0x02798064
    public virtual sealed int GetDataHash();
    // 0x060006FA  slot 65535  RVA 0x027981D0
    public void Init(int teamId);
    // 0x060006FB  slot 65535  RVA 0x027983E4
    public void Dispose(int teamId);
    // 0x060006FC  slot 65535  RVA 0x02798CFC
    public void AddCollider(MagicaCloth.ColliderComponent collider);
    // 0x060006FD  slot 65535  RVA 0x02798DD8
    public void RemoveCollider(MagicaCloth.ColliderComponent collider);
    // 0x060006FE  slot 65535  RVA 0x02798EB4
    internal void UpdateStatus();
    // 0x060006FF  slot 65535  RVA 0x02798FCC
    public int get_ColliderCount();
    // 0x06000700  slot 65535  RVA 0x02799018
    public System.Collections.Generic.List<MagicaCloth.ColliderComponent> get_ColliderList();
    // 0x06000701  slot 65535  RVA 0x02799020
    public System.Collections.Generic.List<MagicaCloth.ColliderComponent> get_PenetrationIgnoreColliderList();
    // 0x06000702  slot 65535  RVA 0x02799028
    public bool get_MergeAvatarCollider();
    // 0x06000703  slot 65535  RVA 0x02799030
    public void ValidateColliderList();
    // 0x06000704  slot 65535  RVA 0x02798C44
    public void .ctor();
    // 0x17000138
    public T ColliderCount { get; set; }
    // 0x17000139
    public T ColliderList { get; set; }
    // 0x1700013A
    public T PenetrationIgnoreColliderList { get; set; }
    // 0x1700013B
    public T MergeAvatarCollider { get; set; }
  }
}

  // token 0x020000DA
  public sealed struct AdjustRotationData
  {
    // 0x040006C7
    int keyIndex;
    // 0x040006C8
    int targetIndex;
    // 0x040006C9
    Unity.Mathematics.float3 localPos;
    // 0x0600070E  slot 65535  RVA 0x020AFDD0
    public bool IsValid();
  }

  // token 0x020000DB
  public sealed struct GroupData
  {
    // 0x040006CA
    int teamId;
    // 0x040006CB
    int active;
    // 0x040006CC
    int adjustMode;
    // 0x040006CD
    Unity.Mathematics.float3 axisRotationPower;
    // 0x040006CE
    MagicaCloth.ChunkData chunk;
  }

  // token 0x020000DC
  private sealed struct AdjustRotationJob
  {
    // 0x040006CF
    Unity.Collections.NativeArray<AdjustRotationData> dataList;
    // 0x040006D0
    Unity.Collections.NativeArray<GroupData> groupList;
    // 0x040006D1
    Unity.Collections.NativeMultiHashMap<int, int> particleMap;
    // 0x040006D2
    Unity.Collections.NativeArray<TeamData> teamDataList;
    // 0x040006D3
    Unity.Collections.NativeArray<int> teamIdList;
    // 0x040006D4
    Unity.Collections.NativeArray<ParticleFlag> flagList;
    // 0x040006D5
    Unity.Collections.NativeArray<Unity.Mathematics.float3> snapBasePosList;
    // 0x040006D6
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> snapBaseRotList;
    // 0x040006D7
    Unity.Collections.NativeArray<Unity.Mathematics.float3> posList;
    // 0x040006D8
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> rotList;
    // 0x0600070F  slot 4  RVA 0x020AFDF0
    public virtual sealed void Execute(int index);
  }

namespace MagicaCloth
{
  // token 0x020000D9
  public class AdjustRotationWorker : MagicaCloth.PhysicsManagerWorker
  {
    // 0x040006C0
    int AdjustMode_Fixed;
    // 0x040006C1
    int AdjustMode_XYMove;
    // 0x040006C2
    int AdjustMode_XZMove;
    // 0x040006C3
    int AdjustMode_YZMove;
    // 0x040006C4
    MagicaCloth.FixedChunkNativeArray<AdjustRotationData> dataList;
    // 0x040006C5
    MagicaCloth.FixedNativeList<GroupData> groupList;
    // 0x040006C6
    MagicaCloth.ExNativeMultiHashMap<int, int> particleMap;
    // 0x06000705  slot 5  RVA 0x0277A9F8
    public virtual void Create();
    // 0x06000706  slot 7  RVA 0x0277AAE8
    public virtual void Release();
    // 0x06000707  slot 65535  RVA 0x0277AB84
    public int AddGroup(int teamId, bool active, int adjustMode, Unity.Mathematics.float3 axisRotationPower, AdjustRotationData[] dataArray);
    // 0x06000708  slot 6  RVA 0x0277ADC0
    public virtual void RemoveGroup(int teamId);
    // 0x06000709  slot 65535  RVA 0x0277AF8C
    public void ChangeParam(int teamId, bool active, int adjustMode, Unity.Mathematics.float3 axisRotationPower);
    // 0x0600070A  slot 8  RVA 0x0277B100
    public virtual void Warmup();
    // 0x0600070B  slot 9  RVA 0x0277B104
    public virtual Unity.Jobs.JobHandle PreUpdate(Unity.Jobs.JobHandle jobHandle);
    // 0x0600070C  slot 10  RVA 0x0277B110
    public virtual Unity.Jobs.JobHandle PostUpdate(Unity.Jobs.JobHandle jobHandle);
    // 0x0600070D  slot 65535  RVA 0x0277B3E0
    public void .ctor();
  }
}

  // token 0x020000DE
  public sealed struct BaseSkinningData
  {
    // 0x040006DC
    Unity.Mathematics.float3 localPos;
    // 0x040006DD
    Unity.Mathematics.float3 localNor;
    // 0x040006DE
    Unity.Mathematics.float3 localTan;
    // 0x040006DF
    Unity.Mathematics.int4 boneIndices;
    // 0x040006E0
    Unity.Mathematics.float4 weights;
    // 0x040006E1
    short weightCount;
    // 0x06000719  slot 65535  RVA 0x020B0798
    public bool IsValid();
  }

  // token 0x020000DF
  public sealed struct GroupData
  {
    // 0x040006E2
    int teamId;
    // 0x040006E3
    int active;
    // 0x040006E4
    int updateFixed;
    // 0x040006E5
    MagicaCloth.ChunkData dataChunk;
    // 0x040006E6
    MagicaCloth.ChunkData bindPoseChunk;
  }

  // token 0x020000E0
  private sealed struct BaseSkinningJob
  {
    // 0x040006E7
    Unity.Collections.NativeArray<GroupData> groupList;
    // 0x040006E8
    Unity.Collections.NativeArray<BaseSkinningData> dataList;
    // 0x040006E9
    Unity.Collections.NativeArray<Unity.Mathematics.float4x4> bindPoseList;
    // 0x040006EA
    Unity.Collections.NativeArray<TeamData> teamDataList;
    // 0x040006EB
    Unity.Collections.NativeArray<int> skinningBoneList;
    // 0x040006EC
    Unity.Collections.NativeArray<Unity.Mathematics.float3> bonePosList;
    // 0x040006ED
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> boneRotList;
    // 0x040006EE
    Unity.Collections.NativeArray<Unity.Mathematics.float3> boneSclList;
    // 0x040006EF
    Unity.Collections.NativeArray<ParticleFlag> flagList;
    // 0x040006F0
    Unity.Collections.NativeArray<int> teamIdList;
    // 0x040006F1
    Unity.Collections.NativeArray<Unity.Mathematics.float3> snapBasePosList;
    // 0x040006F2
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> snapBaseRotList;
    // 0x0600071A  slot 4  RVA 0x020B07A8
    public virtual sealed void Execute(int index);
  }

namespace MagicaCloth
{
  // token 0x020000DD
  public class BaseSkinningWorker : MagicaCloth.PhysicsManagerWorker
  {
    // 0x040006D9
    MagicaCloth.FixedChunkNativeArray<BaseSkinningData> dataList;
    // 0x040006DA
    MagicaCloth.FixedChunkNativeArray<Unity.Mathematics.float4x4> bindPoseList;
    // 0x040006DB
    MagicaCloth.FixedNativeList<GroupData> groupList;
    // 0x06000710  slot 5  RVA 0x0277F9E8
    public virtual void Create();
    // 0x06000711  slot 7  RVA 0x0277FAD8
    public virtual void Release();
    // 0x06000712  slot 65535  RVA 0x0277FB74
    public int AddGroup(int teamId, bool active, bool updateFixed, BaseSkinningData[] skinningDataList, Unity.Mathematics.float4x4[] skinningBindPoseList);
    // 0x06000713  slot 6  RVA 0x0277FD28
    public virtual void RemoveGroup(int teamId);
    // 0x06000714  slot 65535  RVA 0x0277FE8C
    public void ChangeParam(int teamId, bool updateFixed);
    // 0x06000715  slot 8  RVA 0x0277FFCC
    public virtual void Warmup();
    // 0x06000716  slot 9  RVA 0x0277FFD0
    public virtual Unity.Jobs.JobHandle PreUpdate(Unity.Jobs.JobHandle jobHandle);
    // 0x06000717  slot 10  RVA 0x0278032C
    public virtual Unity.Jobs.JobHandle PostUpdate(Unity.Jobs.JobHandle jobHandle);
    // 0x06000718  slot 65535  RVA 0x02780338
    public void .ctor();
  }
}

  // token 0x020000E2
  public sealed struct LineRotationData
  {
    // 0x040006F7
    int vertexIndex;
    // 0x040006F8
    int childCount;
    // 0x040006F9
    int childStartDataIndex;
    // 0x040006FA
    Unity.Mathematics.float3 localPos;
    // 0x040006FB
    Unity.Mathematics.quaternion localRot;
  }

  // token 0x020000E3
  public sealed struct LineRotationRootInfo
  {
    // 0x040006FC
    ushort startIndex;
    // 0x040006FD
    ushort dataLength;
  }

  // token 0x020000E4
  public sealed struct GroupData
  {
    // 0x040006FE
    int teamId;
    // 0x040006FF
    int avarage;
    // 0x04000700
    MagicaCloth.ChunkData dataChunk;
    // 0x04000701
    MagicaCloth.ChunkData rootInfoChunk;
  }

  // token 0x020000E5
  private sealed struct LineRotationJob
  {
    // 0x04000702
    int fixedUpdateCount;
    // 0x04000703
    Unity.Collections.NativeArray<LineRotationData> dataList;
    // 0x04000704
    Unity.Collections.NativeArray<LineRotationRootInfo> rootInfoList;
    // 0x04000705
    Unity.Collections.NativeArray<int> rootTeamList;
    // 0x04000706
    Unity.Collections.NativeArray<GroupData> groupList;
    // 0x04000707
    Unity.Collections.NativeArray<TeamData> teamDataList;
    // 0x04000708
    Unity.Collections.NativeArray<ParticleFlag> flagList;
    // 0x04000709
    Unity.Collections.NativeArray<Unity.Mathematics.float3> posList;
    // 0x0400070A
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> rotList;
    // 0x06000724  slot 4  RVA 0x020B6A24
    public virtual sealed void Execute(int rootIndex);
  }

namespace MagicaCloth
{
  // token 0x020000E1
  public class LineWorker : MagicaCloth.PhysicsManagerWorker
  {
    // 0x040006F3
    MagicaCloth.FixedChunkNativeArray<LineRotationData> dataList;
    // 0x040006F4
    MagicaCloth.FixedChunkNativeArray<LineRotationRootInfo> rootInfoList;
    // 0x040006F5
    MagicaCloth.FixedNativeList<GroupData> groupList;
    // 0x040006F6
    MagicaCloth.FixedChunkNativeArray<int> rootTeamList;
    // 0x0600071B  slot 5  RVA 0x0295FF78
    public virtual void Create();
    // 0x0600071C  slot 7  RVA 0x029600A8
    public virtual void Release();
    // 0x0600071D  slot 65535  RVA 0x029564D0
    public int AddGroup(int teamId, bool avarage, LineRotationData[] dataArray, LineRotationRootInfo[] rootInfoArray);
    // 0x0600071E  slot 6  RVA 0x02960168
    public virtual void RemoveGroup(int teamId);
    // 0x0600071F  slot 65535  RVA 0x0295761C
    public void ChangeParam(int teamId, bool avarage);
    // 0x06000720  slot 8  RVA 0x029602F0
    public virtual void Warmup();
    // 0x06000721  slot 9  RVA 0x029602F4
    public virtual Unity.Jobs.JobHandle PreUpdate(Unity.Jobs.JobHandle jobHandle);
    // 0x06000722  slot 10  RVA 0x02960300
    public virtual Unity.Jobs.JobHandle PostUpdate(Unity.Jobs.JobHandle jobHandle);
    // 0x06000723  slot 65535  RVA 0x02960558
    public void .ctor();
  }
}

  // token 0x020000E7
  private sealed struct CreateData
  {
    // 0x0400070E
    int vertexIndex;
    // 0x0400070F
    int particleIndex;
  }

  // token 0x020000E8
  private sealed struct VertexToParticleJob
  {
    // 0x04000710
    Unity.Collections.NativeArray<VirtualMeshInfo> virtualMeshInfoList;
    // 0x04000711
    Unity.Collections.NativeArray<int> vertexToParticleList;
    // 0x04000712
    Unity.Collections.NativeMultiHashMap<int, int> vertexToParticleMap;
    // 0x04000713
    Unity.Collections.NativeArray<Unity.Mathematics.float3> posList;
    // 0x04000714
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> rotList;
    // 0x04000715
    Unity.Collections.NativeArray<short> virtualVertexMeshIndexList;
    // 0x04000716
    Unity.Collections.NativeArray<Unity.Mathematics.float3> snapBasePosList;
    // 0x04000717
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> snapBaseRotList;
    // 0x04000718
    Unity.Collections.NativeMultiHashMapIterator<int> iterator;
    // 0x0600072D  slot 4  RVA 0x03933294
    public virtual sealed void Execute(int index);
  }

  // token 0x020000E9
  private sealed struct ParticleToVertexJob
  {
    // 0x04000719
    Unity.Collections.NativeArray<int> vertexToParticleList;
    // 0x0400071A
    Unity.Collections.NativeMultiHashMap<int, int> vertexToParticleMap;
    // 0x0400071B
    Unity.Collections.NativeArray<Unity.Mathematics.float3> virtualPosList;
    // 0x0400071C
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> virtualRotList;
    // 0x0400071D
    Unity.Collections.NativeArray<byte> virtualVertexFlagList;
    // 0x0400071E
    Unity.Collections.NativeArray<short> virtualVertexMeshIndexList;
    // 0x0400071F
    Unity.Collections.NativeArray<VirtualMeshInfo> virtualMeshInfoList;
    // 0x04000720
    Unity.Collections.NativeArray<TeamData> teamDataList;
    // 0x04000721
    Unity.Collections.NativeArray<int> teamIdList;
    // 0x04000722
    Unity.Collections.NativeArray<ParticleFlag> particleFlagList;
    // 0x04000723
    Unity.Collections.NativeArray<Unity.Mathematics.float3> particlePosList;
    // 0x04000724
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> particleRotList;
    // 0x04000725
    Unity.Collections.NativeMultiHashMapIterator<int> iterator;
    // 0x0600072E  slot 4  RVA 0x03932D6C
    public virtual sealed void Execute(int index);
  }

namespace MagicaCloth
{
  // token 0x020000E6
  public class MeshParticleWorker : MagicaCloth.PhysicsManagerWorker
  {
    // 0x0400070B
    MagicaCloth.ExNativeMultiHashMap<int, int> vertexToParticleMap;
    // 0x0400070C
    MagicaCloth.FixedNativeListWithCount<int> vertexToParticleList;
    // 0x0400070D
    System.Collections.Generic.Dictionary<int, System.Collections.Generic.List<CreateData>> groupCreateDict;
    // 0x06000725  slot 5  RVA 0x022C65AC
    public virtual void Create();
    // 0x06000726  slot 7  RVA 0x022C6678
    public virtual void Release();
    // 0x06000727  slot 65535  RVA 0x022C66F0
    public void Add(int group, int vindex, int pindex);
    // 0x06000728  slot 6  RVA 0x022C6878
    public virtual void RemoveGroup(int group);
    // 0x06000729  slot 8  RVA 0x022C6A80
    public virtual void Warmup();
    // 0x0600072A  slot 9  RVA 0x022C6A84
    public virtual Unity.Jobs.JobHandle PreUpdate(Unity.Jobs.JobHandle jobHandle);
    // 0x0600072B  slot 10  RVA 0x022C6D04
    public virtual Unity.Jobs.JobHandle PostUpdate(Unity.Jobs.JobHandle jobHandle);
    // 0x0600072C  slot 65535  RVA 0x022C707C
    public void .ctor();
  }
}

  // token 0x020000EB
  private sealed struct CalcVertexUseFlagJob
  {
    // 0x04000726
    uint updateFlag;
    // 0x04000727
    Unity.Collections.NativeArray<RenderMeshInfo> renderMeshInfoList;
    // 0x04000728
    Unity.Collections.NativeArray<SharedRenderMeshInfo> sharedRenderMeshInfoList;
    // 0x04000729
    Unity.Collections.NativeArray<byte> virtualVertexUseList;
    // 0x0400072A
    Unity.Collections.NativeArray<byte> virtualVertexFixList;
    // 0x0400072B
    Unity.Collections.NativeArray<uint> sharedChildVertexInfoList;
    // 0x0400072C
    Unity.Collections.NativeArray<VertexWeight> sharedChildVertexWeightList;
    // 0x0400072D
    Unity.Collections.NativeArray<Unity.Mathematics.float3> sharedRenderVertices;
    // 0x0400072E
    Unity.Collections.NativeArray<Unity.Mathematics.float3> sharedRenderNormals;
    // 0x0400072F
    Unity.Collections.NativeArray<Unity.Mathematics.float4> sharedRenderTangents;
    // 0x04000730
    Unity.Collections.NativeArray<byte> sharedBonesPerVertexList;
    // 0x04000731
    Unity.Collections.NativeArray<int> sharedBonesPerVertexStartList;
    // 0x04000732
    Unity.Collections.NativeArray<UnityEngine.BoneWeight1> sharedBoneWeightList;
    // 0x04000733
    Unity.Collections.NativeArray<Unity.Mathematics.float3> renderPosList;
    // 0x04000734
    Unity.Collections.NativeArray<Unity.Mathematics.float3> renderNormalList;
    // 0x04000735
    Unity.Collections.NativeArray<Unity.Mathematics.float4> renderTangentList;
    // 0x04000736
    Unity.Collections.NativeArray<UnityEngine.BoneWeight1> renderBoneWeightList;
    // 0x04000737
    Unity.Collections.NativeArray<uint> renderVertexFlagList;
    // 0x06000738  slot 4  RVA 0x03939F48
    public virtual sealed void Execute(int rmindex);
  }

  // token 0x020000EC
  private sealed struct CollectLocalPositionNormalTangentForEachMeshJob
  {
    // 0x04000738
    Unity.Collections.NativeArray<RenderMeshInfo> renderMeshInfoList;
    // 0x04000739
    Unity.Collections.NativeArray<Unity.Mathematics.float3> transformPosList;
    // 0x0400073A
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> transformRotList;
    // 0x0400073B
    Unity.Collections.NativeArray<Unity.Mathematics.float3> transformSclList;
    // 0x0400073C
    Unity.Collections.NativeArray<uint> sharedChildVertexInfoList;
    // 0x0400073D
    Unity.Collections.NativeArray<VertexWeight> sharedChildVertexWeightList;
    // 0x0400073E
    Unity.Collections.NativeArray<Unity.Mathematics.float3> virtualPosList;
    // 0x0400073F
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> virtualRotList;
    // 0x04000740
    Unity.Collections.NativeArray<uint> renderVertexFlagList;
    // 0x04000741
    Unity.Collections.NativeArray<Unity.Mathematics.float3> renderPosList;
    // 0x04000742
    Unity.Collections.NativeArray<Unity.Mathematics.float3> renderNormalList;
    // 0x04000743
    Unity.Collections.NativeArray<Unity.Mathematics.float4> renderTangentList;
    // 0x06000739  slot 4  RVA 0x0393A354
    public virtual sealed void Execute(int rmindex);
  }

  // token 0x020000ED
  private sealed struct CollectLocalPositionNormalTangentForEachVertexJob
  {
    // 0x04000744
    Unity.Collections.NativeArray<RenderMeshInfo> renderMeshInfoList;
    // 0x04000745
    Unity.Collections.NativeArray<Unity.Mathematics.float3> transformPosList;
    // 0x04000746
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> transformRotList;
    // 0x04000747
    Unity.Collections.NativeArray<Unity.Mathematics.float3> transformSclList;
    // 0x04000748
    Unity.Collections.NativeArray<uint> sharedChildVertexInfoList;
    // 0x04000749
    Unity.Collections.NativeArray<VertexWeight> sharedChildVertexWeightList;
    // 0x0400074A
    Unity.Collections.NativeArray<Unity.Mathematics.float3> virtualPosList;
    // 0x0400074B
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> virtualRotList;
    // 0x0400074C
    Unity.Collections.NativeArray<uint> renderVertexFlagList;
    // 0x0400074D
    Unity.Collections.NativeArray<Unity.Mathematics.float3> renderPosList;
    // 0x0400074E
    Unity.Collections.NativeArray<Unity.Mathematics.float3> renderNormalList;
    // 0x0400074F
    Unity.Collections.NativeArray<Unity.Mathematics.float4> renderTangentList;
    // 0x0600073A  slot 4  RVA 0x0393B254
    public virtual sealed void Execute(int vindex);
  }

namespace MagicaCloth
{
  // token 0x020000EA
  public class RenderMeshWorker : MagicaCloth.PhysicsManagerWorker
  {
    // 0x0600072F  slot 5  RVA 0x0279D8B0
    public virtual void Create();
    // 0x06000730  slot 7  RVA 0x0279D8B4
    public virtual void Release();
    // 0x06000731  slot 6  RVA 0x0279D8B8
    public virtual void RemoveGroup(int group);
    // 0x06000732  slot 65535  RVA 0x0279D8BC
    private bool IsPerformMeshProcessForEachParticle();
    // 0x06000733  slot 8  RVA 0x0279D950
    public virtual void Warmup();
    // 0x06000734  slot 9  RVA 0x0279DE50
    public virtual Unity.Jobs.JobHandle PreUpdate(Unity.Jobs.JobHandle jobHandle);
    // 0x06000735  slot 10  RVA 0x0279DE5C
    public virtual Unity.Jobs.JobHandle PostUpdate(Unity.Jobs.JobHandle jobHandle);
    // 0x06000736  slot 65535  RVA 0x0279E488
    private static void CollectionVertex(RenderMeshInfo r_minfo, Unity.Collections.NativeArray<uint> sharedChildVertexInfoList, Unity.Collections.NativeArray<VertexWeight> sharedChildVertexWeightList, Unity.Collections.NativeArray<Unity.Mathematics.float3> virtualPosList, Unity.Collections.NativeArray<Unity.Mathematics.quaternion> virtualRotList, Unity.Mathematics.float3 tpos, Unity.Mathematics.quaternion trot, Unity.Mathematics.float3 tscl, Unity.Mathematics.quaternion itrot, float scaleRatio, Unity.Mathematics.float3 scaleDirection, bool calcNormal, bool calcTangent, int vindex, int i, uint flag, bool isFasterWrite, Unity.Collections.NativeArray<Unity.Mathematics.float3> renderPosList, Unity.Collections.NativeArray<Unity.Mathematics.float3> renderNormalList, Unity.Collections.NativeArray<Unity.Mathematics.float4> renderTangentList);
    // 0x06000737  slot 65535  RVA 0x0279F2A0
    public void .ctor();
  }
}

  // token 0x020000EF
  public sealed struct SpringData
  {
    // 0x04000753
    int particleIndex;
    // 0x04000754
    float weight;
  }

  // token 0x020000F0
  private sealed struct SpringJob
  {
    // 0x04000755
    Unity.Collections.NativeArray<int> springVertexList;
    // 0x04000756
    Unity.Collections.NativeMultiHashMap<int, SpringData> springMap;
    // 0x04000757
    Unity.Collections.NativeArray<ParticleFlag> flagList;
    // 0x04000758
    Unity.Collections.NativeArray<Unity.Mathematics.float3> particlePosList;
    // 0x04000759
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> particleRotList;
    // 0x0400075A
    Unity.Collections.NativeArray<Unity.Mathematics.float3> snapBasePosList;
    // 0x0400075B
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> snapBaseRotList;
    // 0x0400075C
    Unity.Collections.NativeArray<Unity.Mathematics.float3> virtualPosList;
    // 0x0400075D
    Unity.Collections.NativeArray<byte> virtualVertexFlagList;
    // 0x0400075E
    Unity.Collections.NativeArray<short> virtualVertexMeshIndexList;
    // 0x0400075F
    Unity.Collections.NativeArray<VirtualMeshInfo> virtualMeshInfoList;
    // 0x04000760
    Unity.Collections.NativeMultiHashMapIterator<int> iterator;
    // 0x06000743  slot 4  RVA 0x0393D150
    public virtual sealed void Execute(int index);
  }

namespace MagicaCloth
{
  // token 0x020000EE
  public class SpringMeshWorker : MagicaCloth.PhysicsManagerWorker
  {
    // 0x04000750
    MagicaCloth.ExNativeMultiHashMap<int, SpringData> springMap;
    // 0x04000751
    MagicaCloth.FixedNativeListWithCount<int> springVertexList;
    // 0x04000752
    System.Collections.Generic.Dictionary<int, System.Collections.Generic.List<int>> groupIndexDict;
    // 0x0600073B  slot 5  RVA 0x020A5810
    public virtual void Create();
    // 0x0600073C  slot 7  RVA 0x020A58DC
    public virtual void Release();
    // 0x0600073D  slot 65535  RVA 0x020A5954
    public void Add(int group, int vertexIndex, int particleIndex, float weight);
    // 0x0600073E  slot 6  RVA 0x020A5B38
    public virtual void RemoveGroup(int group);
    // 0x0600073F  slot 8  RVA 0x020A5D3C
    public virtual void Warmup();
    // 0x06000740  slot 9  RVA 0x020A5D40
    public virtual Unity.Jobs.JobHandle PreUpdate(Unity.Jobs.JobHandle jobHandle);
    // 0x06000741  slot 10  RVA 0x020A5D4C
    public virtual Unity.Jobs.JobHandle PostUpdate(Unity.Jobs.JobHandle jobHandle);
    // 0x06000742  slot 65535  RVA 0x020A606C
    public void .ctor();
  }
}

  // token 0x020000F2
  public sealed struct TriangleRotationData
  {
    // 0x04000764
    int targetIndex;
    // 0x04000765
    int triangleCount;
    // 0x04000766
    int triangleStartIndex;
    // 0x04000767
    Unity.Mathematics.quaternion localRot;
    // 0x0600074C  slot 65535  RVA 0x0393E134
    public bool IsValid();
  }

  // token 0x020000F3
  public sealed struct GroupData
  {
    // 0x04000768
    int teamId;
    // 0x04000769
    MagicaCloth.ChunkData triangleDataChunk;
    // 0x0400076A
    MagicaCloth.ChunkData triangleIndexChunk;
  }

  // token 0x020000F4
  private sealed struct TriangleRotationJob
  {
    // 0x0400076B
    Unity.Collections.NativeArray<TriangleRotationData> triangleDataList;
    // 0x0400076C
    Unity.Collections.NativeArray<int> triangleIndexList;
    // 0x0400076D
    Unity.Collections.NativeArray<GroupData> groupList;
    // 0x0400076E
    Unity.Collections.NativeArray<TeamData> teamDataList;
    // 0x0400076F
    Unity.Collections.NativeArray<int> teamIdList;
    // 0x04000770
    Unity.Collections.NativeArray<ParticleFlag> flagList;
    // 0x04000771
    Unity.Collections.NativeArray<Unity.Mathematics.float3> posList;
    // 0x04000772
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> rotList;
    // 0x0600074D  slot 4  RVA 0x0393E144
    public virtual sealed void Execute(int index);
  }

namespace MagicaCloth
{
  // token 0x020000F1
  public class TriangleWorker : MagicaCloth.PhysicsManagerWorker
  {
    // 0x04000761
    MagicaCloth.FixedChunkNativeArray<TriangleRotationData> triangleDataList;
    // 0x04000762
    MagicaCloth.FixedChunkNativeArray<int> triangleIndexList;
    // 0x04000763
    MagicaCloth.FixedNativeList<GroupData> groupList;
    // 0x06000744  slot 5  RVA 0x020A73F4
    public virtual void Create();
    // 0x06000745  slot 7  RVA 0x020A74E4
    public virtual void Release();
    // 0x06000746  slot 65535  RVA 0x020A7580
    public int AddGroup(int teamId, TriangleRotationData[] dataArray, int[] indexArray);
    // 0x06000747  slot 6  RVA 0x020A7778
    public virtual void RemoveGroup(int teamId);
    // 0x06000748  slot 8  RVA 0x020A78DC
    public virtual void Warmup();
    // 0x06000749  slot 9  RVA 0x020A78E0
    public virtual Unity.Jobs.JobHandle PreUpdate(Unity.Jobs.JobHandle jobHandle);
    // 0x0600074A  slot 10  RVA 0x020A78EC
    public virtual Unity.Jobs.JobHandle PostUpdate(Unity.Jobs.JobHandle jobHandle);
    // 0x0600074B  slot 65535  RVA 0x020A7B44
    public void .ctor();
  }
}

  // token 0x020000F6
  private sealed struct ReadMeshPositionJob
  {
    // 0x04000773
    Unity.Collections.NativeArray<VirtualMeshInfo> virtualMeshInfoList;
    // 0x04000774
    Unity.Collections.NativeArray<SharedVirtualMeshInfo> sharedVirtualMeshInfoList;
    // 0x04000775
    Unity.Collections.NativeArray<short> virtualVertexMeshIndexList;
    // 0x04000776
    Unity.Collections.NativeArray<byte> virtualVertexUseList;
    // 0x04000777
    Unity.Collections.NativeArray<int> virtualTransformIndexList;
    // 0x04000778
    Unity.Collections.NativeArray<uint> sharedVirtualVertexInfoList;
    // 0x04000779
    Unity.Collections.NativeArray<VertexWeight> sharedVirtualWeightList;
    // 0x0400077A
    Unity.Collections.NativeArray<Unity.Mathematics.float3> transformPosList;
    // 0x0400077B
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> transformRotList;
    // 0x0400077C
    Unity.Collections.NativeArray<Unity.Mathematics.float3> transformSclList;
    // 0x0400077D
    Unity.Collections.NativeArray<Unity.Mathematics.float3> virtualPosList;
    // 0x0400077E
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> virtualRotList;
    // 0x0400077F
    Unity.Collections.NativeArray<byte> virtualVertexFlagList;
    // 0x06000756  slot 4  RVA 0x0393F950
    public virtual sealed void Execute(int vindex);
  }

  // token 0x020000F7
  private sealed struct CalcMeshTriangleNormalTangentJob
  {
    // 0x04000780
    Unity.Collections.NativeArray<VirtualMeshInfo> virtualMeshInfoList;
    // 0x04000781
    Unity.Collections.NativeArray<SharedVirtualMeshInfo> sharedVirtualMeshInfoList;
    // 0x04000782
    Unity.Collections.NativeArray<ushort> virtualTriangleMeshIndexList;
    // 0x04000783
    Unity.Collections.NativeArray<byte> virtualVertexUseList;
    // 0x04000784
    Unity.Collections.NativeArray<Unity.Mathematics.float3> virtualPosList;
    // 0x04000785
    Unity.Collections.NativeArray<int> sharedTriangles;
    // 0x04000786
    Unity.Collections.NativeArray<Unity.Mathematics.float2> sharedMeshUv;
    // 0x04000787
    Unity.Collections.NativeArray<Unity.Mathematics.float3> virtualTriangleNormalList;
    // 0x04000788
    Unity.Collections.NativeArray<Unity.Mathematics.float3> virtualTriangleTangentList;
    // 0x04000789
    Unity.Collections.NativeArray<Unity.Mathematics.float3> transformSclList;
    // 0x06000757  slot 4  RVA 0x0393F278
    public virtual sealed void Execute(int tindex);
  }

  // token 0x020000F8
  private sealed struct CalcVertexNormalTangentFromTriangleJob
  {
    // 0x0400078A
    Unity.Collections.NativeArray<VirtualMeshInfo> virtualMeshInfoList;
    // 0x0400078B
    Unity.Collections.NativeArray<SharedVirtualMeshInfo> sharedVirtualMeshInfoList;
    // 0x0400078C
    Unity.Collections.NativeArray<short> virtualVertexMeshIndexList;
    // 0x0400078D
    Unity.Collections.NativeArray<byte> virtualVertexUseList;
    // 0x0400078E
    Unity.Collections.NativeArray<byte> virtualVertexFlagList;
    // 0x0400078F
    Unity.Collections.NativeArray<uint> sharedVirtualVertexToTriangleInfoList;
    // 0x04000790
    Unity.Collections.NativeArray<int> sharedVirtualVertexToTriangleIndexList;
    // 0x04000791
    Unity.Collections.NativeArray<Unity.Mathematics.float3> virtualTriangleNormalList;
    // 0x04000792
    Unity.Collections.NativeArray<Unity.Mathematics.float3> virtualTriangleTangentList;
    // 0x04000793
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> virtualRotList;
    // 0x06000758  slot 4  RVA 0x0393F5A0
    public virtual sealed void Execute(int vindex);
  }

  // token 0x020000F9
  private sealed struct CalcMeshTriangleNormalTangentForEachMeshJob
  {
    // 0x04000794
    Unity.Collections.NativeArray<VirtualMeshInfo> virtualMeshInfoList;
    // 0x04000795
    Unity.Collections.NativeArray<SharedVirtualMeshInfo> sharedVirtualMeshInfoList;
    // 0x04000796
    Unity.Collections.NativeArray<byte> virtualVertexUseList;
    // 0x04000797
    Unity.Collections.NativeArray<byte> virtualVertexFlagList;
    // 0x04000798
    Unity.Collections.NativeArray<Unity.Mathematics.float3> virtualPosList;
    // 0x04000799
    Unity.Collections.NativeArray<int> sharedTriangles;
    // 0x0400079A
    Unity.Collections.NativeArray<Unity.Mathematics.float2> sharedMeshUv;
    // 0x0400079B
    Unity.Collections.NativeArray<uint> sharedVirtualVertexToTriangleInfoList;
    // 0x0400079C
    Unity.Collections.NativeArray<int> sharedVirtualVertexToTriangleIndexList;
    // 0x0400079D
    Unity.Collections.NativeArray<Unity.Mathematics.float3> transformSclList;
    // 0x0400079E
    Unity.Collections.NativeArray<Unity.Mathematics.float3> virtualTriangleNormalList;
    // 0x0400079F
    Unity.Collections.NativeArray<Unity.Mathematics.float3> virtualTriangleTangentList;
    // 0x040007A0
    Unity.Collections.NativeArray<Unity.Mathematics.quaternion> virtualRotList;
    // 0x06000759  slot 4  RVA 0x0393EBD4
    public virtual sealed void Execute(int mindex);
  }

namespace MagicaCloth
{
  // token 0x020000F5
  public class VirtualMeshWorker : MagicaCloth.PhysicsManagerWorker
  {
    // 0x0600074E  slot 5  RVA 0x020ACB1C
    public virtual void Create();
    // 0x0600074F  slot 7  RVA 0x020ACB20
    public virtual void Release();
    // 0x06000750  slot 6  RVA 0x020ACB24
    public virtual void RemoveGroup(int group);
    // 0x06000751  slot 65535  RVA 0x020ACB28
    private bool IsPerformMeshProcessForEachParticle();
    // 0x06000752  slot 8  RVA 0x020ACBBC
    public virtual void Warmup();
    // 0x06000753  slot 9  RVA 0x020ACBC0
    public virtual Unity.Jobs.JobHandle PreUpdate(Unity.Jobs.JobHandle jobHandle);
    // 0x06000754  slot 10  RVA 0x020ACF90
    public virtual Unity.Jobs.JobHandle PostUpdate(Unity.Jobs.JobHandle jobHandle);
    // 0x06000755  slot 65535  RVA 0x020AD7B4
    public void .ctor();
  }
}

namespace MagicaCloth
{
  // token 0x020000FA
  public class AutoMove : UnityEngine.MonoBehaviour
  {
    // 0x040007A1
    UnityEngine.Vector3 direction;
    // 0x040007A2
    float length;
    // 0x040007A3
    float interval;
    // 0x040007A4
    UnityEngine.Vector3 startPosition;
    // 0x040007A5
    float time;
    // 0x0600075A  slot 65535  RVA 0x0277B3E8
    private void Start();
    // 0x0600075B  slot 65535  RVA 0x0277B424
    private void Update();
    // 0x0600075C  slot 65535  RVA 0x0277B508
    public void OnMoveButton();
    // 0x0600075D  slot 65535  RVA 0x0277B53C
    public void .ctor();
  }
}

namespace MagicaCloth
{
  // token 0x020000FB
  public class AutoRotate : UnityEngine.MonoBehaviour
  {
    // 0x040007A6
    UnityEngine.Vector3 rotateAngle;
    // 0x040007A7
    float interval;
    // 0x040007A8
    float time;
    // 0x0600075E  slot 65535  RVA 0x0277B57C
    private void Start();
    // 0x0600075F  slot 65535  RVA 0x0277B580
    private void Update();
    // 0x06000760  slot 65535  RVA 0x0277B60C
    public void OnMoveButton();
    // 0x06000761  slot 65535  RVA 0x0277B640
    public void .ctor();
  }
}

  // token 0x020000FD
  private sealed class <Start>d__3
  {
    // 0x040007AC
    int <>1__state;
    // 0x040007AD
    object <>2__current;
    // 0x040007AE
    MagicaCloth.BlastWaveController <>4__this;
    // 0x040007AF
    float <main>5__2;
    // 0x040007B0
    float <time>5__3;
    // 0x06000764  slot 65535  RVA 0x020B0F6C
    public void .ctor(int <>1__state);
    // 0x06000765  slot 5  RVA 0x020B0F98
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000766  slot 6  RVA 0x020B0F9C
    private virtual sealed bool MoveNext();
    // 0x06000767  slot 4  RVA 0x020B1160
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x06000768  slot 8  RVA 0x020B1168
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000769  slot 7  RVA 0x020B11A8
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x1700013C
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x1700013D
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace MagicaCloth
{
  // token 0x020000FC
  public class BlastWaveController : UnityEngine.MonoBehaviour
  {
    // 0x040007A9
    MagicaCloth.MagicaAreaWind wind;
    // 0x040007AA
    float attenuationStartTime;
    // 0x040007AB
    float attenuationTime;
    // 0x06000762  slot 65535  RVA 0x0278065C
    private System.Collections.IEnumerator Start();
    // 0x06000763  slot 65535  RVA 0x027806C8
    public void .ctor();
  }
}

  // token 0x020000FF
  public sealed enum MoveMode
  {
    // 0x040007CA
    int value__;
    // 0x040007CB
    MoveMode None;
    // 0x040007CC
    MoveMode UpDown;
    // 0x040007CD
    MoveMode Free;
  }

namespace MagicaCloth
{
  // token 0x020000FE
  public class CameraOrbit : UnityEngine.MonoBehaviour
  {
    // 0x040007B1
    UnityEngine.Transform cameraTransform;
    // 0x040007B2
    UnityEngine.Transform cameraTarget;
    // 0x040007B3
    UnityEngine.Vector3 cameraTargetPos;
    // 0x040007B4
    UnityEngine.Vector3 cameraTargetOffset;
    // 0x040007B5
    float cameraDist;
    // 0x040007B6
    float cameraPitch;
    // 0x040007B7
    float cameraYaw;
    // 0x040007B8
    float cameraDistHokanTime;
    // 0x040007B9
    float cameraAngleHokanTime;
    // 0x040007BA
    float cameraDistSpeed;
    // 0x040007BB
    float cameraDistMax;
    // 0x040007BC
    float cameraDistMin;
    // 0x040007BD
    float cameraYawSpeed;
    // 0x040007BE
    float cameraPitchSpeed;
    // 0x040007BF
    float cameraMaxAngleSpeed;
    // 0x040007C0
    float cameraPitchMax;
    // 0x040007C1
    float cameraPitchMin;
    // 0x040007C2
    MoveMode moveMode;
    // 0x040007C3
    float moveSpeed;
    // 0x040007C4
    float setCameraDist;
    // 0x040007C5
    float setCameraPitch;
    // 0x040007C6
    float setCameraYaw;
    // 0x040007C7
    float cameraDistVelocity;
    // 0x040007C8
    float cameraPitchVelocity;
    // 0x040007C9
    float cameraYawVelocity;
    // 0x0600076A  slot 65535  RVA 0x02781094
    private void Start();
    // 0x0600076B  slot 65535  RVA 0x027811C8
    private void OnEnable();
    // 0x0600076C  slot 65535  RVA 0x027813AC
    private void OnDisable();
    // 0x0600076D  slot 65535  RVA 0x02781590
    private void LateUpdate();
    // 0x0600076E  slot 65535  RVA 0x02781594
    private void updateCamera();
    // 0x0600076F  slot 65535  RVA 0x027817B4
    private void updatePitchYaw(UnityEngine.Vector2 speed);
    // 0x06000770  slot 65535  RVA 0x02781800
    private void updateOffset(UnityEngine.Vector2 speed);
    // 0x06000771  slot 65535  RVA 0x02781934
    private void updateZoom(float speed);
    // 0x06000772  slot 65535  RVA 0x027819A8
    private void OnTouchMove(int fid, UnityEngine.Vector2 screenPos, UnityEngine.Vector2 screenVelocity, UnityEngine.Vector2 cmVelocity);
    // 0x06000773  slot 65535  RVA 0x02781A34
    private void OnDoubleTouchMove(int fid, UnityEngine.Vector2 screenPos, UnityEngine.Vector2 screenVelocity, UnityEngine.Vector2 cmVelocity);
    // 0x06000774  slot 65535  RVA 0x02781AC4
    private void OnTouchPinch(float speedscr, float speedcm);
    // 0x06000775  slot 65535  RVA 0x02781B4C
    public void .ctor();
  }
}

  // token 0x02000101
  private sealed class <CreateObject>d__7
  {
    // 0x040007D3
    int <>1__state;
    // 0x040007D4
    object <>2__current;
    // 0x040007D5
    MagicaCloth.CopyObject <>4__this;
    // 0x040007D6
    int <i>5__2;
    // 0x040007D7
    int <j>5__3;
    // 0x0600077A  slot 65535  RVA 0x020B5768
    public void .ctor(int <>1__state);
    // 0x0600077B  slot 5  RVA 0x020B5794
    private virtual sealed void System.IDisposable.Dispose();
    // 0x0600077C  slot 6  RVA 0x020B5798
    private virtual sealed bool MoveNext();
    // 0x0600077D  slot 4  RVA 0x020B5948
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x0600077E  slot 8  RVA 0x020B5950
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x0600077F  slot 7  RVA 0x020B5990
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x1700013E
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x1700013F
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace MagicaCloth
{
  // token 0x02000100
  public class CopyObject : UnityEngine.MonoBehaviour
  {
    // 0x040007CE
    int seed;
    // 0x040007CF
    int count;
    // 0x040007D0
    float radius;
    // 0x040007D1
    UnityEngine.GameObject prefab;
    // 0x040007D2
    int delayFrame;
    // 0x06000776  slot 65535  RVA 0x02958F64
    private void Awake();
    // 0x06000777  slot 65535  RVA 0x02958F68
    private void Start();
    // 0x06000778  slot 65535  RVA 0x02958F94
    private System.Collections.IEnumerator CreateObject();
    // 0x06000779  slot 65535  RVA 0x02959000
    public void .ctor();
  }
}

  // token 0x02000103
  public class AvatarPartsGroup
  {
    // 0x040007DC
    string groupName;
    // 0x040007DD
    System.Collections.Generic.List<UnityEngine.GameObject> partsPrefabList;
    // 0x040007DE
    int id;
    // 0x040007DF
    int handle;
    // 0x040007E0
    int index;
    // 0x06000788  slot 65535  RVA 0x020B5998
    public void .ctor();
  }

namespace MagicaCloth
{
  // token 0x02000102
  public class DressUpControl : UnityEngine.MonoBehaviour
  {
    // 0x040007D8
    UnityEngine.GameObject partsItemPrefab;
    // 0x040007D9
    UnityEngine.UI.VerticalLayoutGroup verticalLayoutGroup;
    // 0x040007DA
    MagicaCloth.MagicaAvatar avatar;
    // 0x040007DB
    System.Collections.Generic.List<AvatarPartsGroup> avatarPartsGroupList;
    // 0x06000780  slot 65535  RVA 0x0295C0F0
    private void Start();
    // 0x06000781  slot 65535  RVA 0x0295C30C
    private void Update();
    // 0x06000782  slot 65535  RVA 0x0295C310
    private void OnDestroy();
    // 0x06000783  slot 65535  RVA 0x0295C0F4
    private void Init();
    // 0x06000784  slot 65535  RVA 0x0295C31C
    private void ChangeParts(int id, int dir);
    // 0x06000785  slot 65535  RVA 0x0295C554
    public void Clear();
    // 0x06000786  slot 65535  RVA 0x0295C68C
    public void .ctor();
    // 0x06000787  slot 65535  RVA 0x0295C704
    private void <Init>b__8_0(int id, int dir);
  }
}

  // token 0x02000105
  private sealed class <>c
  {
    // 0x040007E4
    <>c <>9;
    // 0x040007E5
    System.Action<UnityEngine.Animator> <>9__7_0;
    // 0x040007E6
    System.Action<UnityEngine.Animator> <>9__8_0;
    // 0x040007E7
    System.Action<MagicaCloth.BaseCloth> <>9__10_0;
    // 0x06000792  slot 65535  RVA 0x03934050
    private static void .cctor();
    // 0x06000793  slot 65535  RVA 0x039340B0
    public void .ctor();
    // 0x06000794  slot 65535  RVA 0x039340B8
    internal void <OnNextButton>b__7_0(UnityEngine.Animator ani);
    // 0x06000795  slot 65535  RVA 0x03934110
    internal void <OnBackButton>b__8_0(UnityEngine.Animator ani);
    // 0x06000796  slot 65535  RVA 0x03934168
    internal void <OnActiveButton>b__10_0(MagicaCloth.BaseCloth cloth);
  }

  // token 0x02000106
  private sealed class <>c__DisplayClass9_0
  {
    // 0x040007E8
    float timeScale;
    // 0x06000797  slot 65535  RVA 0x039341C8
    public void .ctor();
    // 0x06000798  slot 65535  RVA 0x039341D0
    internal void <OnSlowButton>b__0(UnityEngine.Animator ani);
    // 0x06000799  slot 65535  RVA 0x039341F0
    internal void <OnSlowButton>b__1(MagicaCloth.BaseCloth cloth);
  }

namespace MagicaCloth
{
  // token 0x02000104
  public class ModelController : UnityEngine.MonoBehaviour
  {
    // 0x040007E1
    System.Collections.Generic.List<UnityEngine.GameObject> characterList;
    // 0x040007E2
    float slowTime;
    // 0x040007E3
    bool slow;
    // 0x06000789  slot 65535  RVA 0x022CB25C
    private void Start();
    // 0x0600078A  slot 65535  RVA 0x022CB260
    private void Update();
    // 0x0600078B  slot 65535  RVA 0x022CB264
    private void AnimatorAction(System.Action<UnityEngine.Animator> act);
    // 0x0600078C  slot 65535  RVA 0x022CB478
    private void ClothAction(System.Action<MagicaCloth.BaseCloth> act);
    // 0x0600078D  slot 65535  RVA 0x022CB6AC
    public void OnNextButton();
    // 0x0600078E  slot 65535  RVA 0x022CB7B4
    public void OnBackButton();
    // 0x0600078F  slot 65535  RVA 0x022CB8BC
    public void OnSlowButton();
    // 0x06000790  slot 65535  RVA 0x022CBA08
    public void OnActiveButton();
    // 0x06000791  slot 65535  RVA 0x022CBB10
    public void .ctor();
  }
}

namespace MagicaCloth
{
  // token 0x02000107
  public sealed interface ObjectUtility
  {
    // 0x0600079A  slot 65535  RVA 0x022CE424
    public static UnityEngine.GameObject[] PlaceRandomCubes(int count, UnityEngine.Vector3 center, float radius);
    // 0x0600079B  slot 65535  RVA 0x022CE6AC
    public static UnityEngine.GameObject[] PlaceRandomCubes(int count);
    // 0x0600079C  slot 65535  RVA 0x022CE5F4
    public static UnityEngine.GameObject MakeStrippedCube();
    // 0x0600079D  slot 65535  RVA 0x022CE6D8
    public static UnityEngine.GameObject[] PlaceRandomGameObject(int count, UnityEngine.Vector3 center, float radius, UnityEngine.GameObject prefab);
  }
}

namespace MagicaCloth
{
  // token 0x02000108
  public class SimpleInputManager : MagicaCloth.CreateSingleton<MagicaCloth.SimpleInputManager>
  {
    // 0x040007E9
    int MaxFinger;
    // 0x040007EA
    float tapRadiusCm;
    // 0x040007EB
    float flickRangeCm;
    // 0x040007EC
    float flickCheckSpeed;
    // 0x040007ED
    float mouseWheelSpeed;
    // 0x040007EE
    int mainFingerId;
    // 0x040007EF
    int subFingerId;
    // 0x040007F0
    UnityEngine.Vector2[] downPos;
    // 0x040007F1
    UnityEngine.Vector2[] lastPos;
    // 0x040007F2
    UnityEngine.Vector2[] flickDownPos;
    // 0x040007F3
    float[] flickDownTime;
    // 0x040007F4
    float lastTime;
    // 0x040007F5
    bool mobilePlatform;
    // 0x040007F6
    bool[] mouseDown;
    // 0x040007F7
    UnityEngine.Vector2[] mouseOldMovePos;
    // 0x040007F8
    float screenDpi;
    // 0x040007F9
    float screenDpc;
    // 0x040007FA
    UnityEngine.Events.UnityAction<int, UnityEngine.Vector2> OnTouchDown;
    // 0x040007FB
    UnityEngine.Events.UnityAction<int, UnityEngine.Vector2, UnityEngine.Vector2, UnityEngine.Vector2> OnTouchMove;
    // 0x040007FC
    UnityEngine.Events.UnityAction<int, UnityEngine.Vector2, UnityEngine.Vector2, UnityEngine.Vector2> OnDoubleTouchMove;
    // 0x040007FD
    UnityEngine.Events.UnityAction<int, UnityEngine.Vector2> OnTouchUp;
    // 0x040007FE
    UnityEngine.Events.UnityAction<int, UnityEngine.Vector2> OnTouchMoveCancel;
    // 0x040007FF
    UnityEngine.Events.UnityAction<int, UnityEngine.Vector2> OnTouchTap;
    // 0x04000800
    UnityEngine.Events.UnityAction<int, UnityEngine.Vector2, UnityEngine.Vector2, UnityEngine.Vector2> OnTouchFlick;
    // 0x04000801
    UnityEngine.Events.UnityAction<float, float> OnTouchPinch;
    // 0x04000802
    UnityEngine.Events.UnityAction OnBackButton;
    // 0x0600079E  slot 65535  RVA 0x027A2CCC
    private static void Init();
    // 0x0600079F  slot 7  RVA 0x027A2D10
    protected virtual void InitSingleton();
    // 0x060007A0  slot 65535  RVA 0x027A2EB4
    private void Update();
    // 0x060007A1  slot 65535  RVA 0x027A3CF8
    public static float get_ScreenDpi();
    // 0x060007A2  slot 65535  RVA 0x027A3D4C
    public static float get_ScreenDpc();
    // 0x060007A3  slot 65535  RVA 0x027A2E1C
    private void CalcScreenDpi();
    // 0x060007A4  slot 65535  RVA 0x027A2E60
    private void AllResetTouchInfo();
    // 0x060007A5  slot 65535  RVA 0x027A3DA0
    public int GetTouchCount();
    // 0x060007A6  slot 65535  RVA 0x027A3DA8
    public bool IsUI();
    // 0x060007A7  slot 65535  RVA 0x027A2EC4
    private void UpdateMobile();
    // 0x060007A8  slot 65535  RVA 0x027A3EA0
    private UnityEngine.Vector2 CalcScreenRatioVector(UnityEngine.Vector2 vec);
    // 0x060007A9  slot 65535  RVA 0x027A3EEC
    private bool CheckFlic(int fid, UnityEngine.Vector2 oldpos, UnityEngine.Vector2 nowpos, UnityEngine.Vector2 downpos, float flicktime);
    // 0x060007AA  slot 65535  RVA 0x027A36F0
    private void UpdateMouse();
    // 0x060007AB  slot 65535  RVA 0x027A4058
    public void .ctor();
    // 0x17000140
    public T ScreenDpi { get; set; }
    // 0x17000141
    public T ScreenDpc { get; set; }
  }
}

namespace MagicaCloth
{
  // token 0x02000109
  public class SliderStart : UnityEngine.MonoBehaviour
  {
    // 0x04000803
    UnityEngine.UI.Text text;
    // 0x04000804
    string lable;
    // 0x04000805
    string format;
    // 0x04000806
    string formatString;
    // 0x060007AC  slot 65535  RVA 0x020A4E58
    private void Start();
    // 0x060007AD  slot 65535  RVA 0x020A5024
    private void OnChangeValue(float value);
    // 0x060007AE  slot 65535  RVA 0x020A5110
    public void .ctor();
  }
}

  // token 0x0200010B
  private sealed class <>c__DisplayClass5_0
  {
    // 0x0400080B
    System.Action<int, int> onClick;
    // 0x0400080C
    MagicaCloth.UIPartsItem <>4__this;
    // 0x060007B2  slot 65535  RVA 0x0393EAC0
    public void .ctor();
    // 0x060007B3  slot 65535  RVA 0x0393EAC8
    internal void <Init>b__0();
    // 0x060007B4  slot 65535  RVA 0x0393EB2C
    internal void <Init>b__1();
  }

namespace MagicaCloth
{
  // token 0x0200010A
  public class UIPartsItem : UnityEngine.MonoBehaviour
  {
    // 0x04000807
    UnityEngine.UI.Text text;
    // 0x04000808
    UnityEngine.UI.Button prefButton;
    // 0x04000809
    UnityEngine.UI.Button nextButton;
    // 0x0400080A
    int id;
    // 0x060007AF  slot 65535  RVA 0x020A8528
    private void Start();
    // 0x060007B0  slot 65535  RVA 0x020A852C
    public void Init(string title, int id, System.Action<int, int> onClick);
    // 0x060007B1  slot 65535  RVA 0x020A867C
    public void .ctor();
  }
}

namespace MagicaCloth
{
  // token 0x0200010C
  public class WindController : UnityEngine.MonoBehaviour
  {
    // 0x0400080D
    UnityEngine.WindZone unityWindZone;
    // 0x0400080E
    float unityWindZoneScale;
    // 0x0400080F
    UnityEngine.Renderer arrowRenderer;
    // 0x04000810
    UnityEngine.Gradient arrowGradient;
    // 0x04000811
    System.Collections.Generic.List<UnityEngine.Transform> rotationTransforms;
    // 0x04000812
    UnityEngine.GameObject blastWavePrefab;
    // 0x04000813
    float blastWaveSpawnRadius;
    // 0x04000814
    float angleY;
    // 0x04000815
    float angleX;
    // 0x060007B5  slot 65535  RVA 0x020AF788
    private void Start();
    // 0x060007B6  slot 65535  RVA 0x020AF78C
    public void OnDirectionY(float value);
    // 0x060007B7  slot 65535  RVA 0x020AF99C
    public void OnDirectionX(float value);
    // 0x060007B8  slot 65535  RVA 0x020AF9A4
    public void OnMain(float value);
    // 0x060007B9  slot 65535  RVA 0x020AFB50
    public void OnTurbulence(float value);
    // 0x060007BA  slot 65535  RVA 0x020AFB7C
    public void OnFrequency(float value);
    // 0x060007BB  slot 65535  RVA 0x020AFBA8
    public void OnBlastWave();
    // 0x060007BC  slot 65535  RVA 0x020AFB04
    private MagicaCloth.MagicaDirectionalWind get_Wind();
    // 0x060007BD  slot 65535  RVA 0x020AF794
    private void UpdateDirection();
    // 0x060007BE  slot 65535  RVA 0x020AFD18
    public void .ctor();
    // 0x17000142
    public T Wind { get; set; }
  }
}

namespace MagicaCloth
{
  // token 0x0200010D
  public class BezierParam
  {
    // 0x04000816
    float startValue;
    // 0x04000817
    float endValue;
    // 0x04000818
    bool useEndValue;
    // 0x04000819
    float curveValue;
    // 0x0400081A
    bool useCurveValue;
    // 0x060007BF  slot 65535  RVA 0x02780340
    public void .ctor();
    // 0x060007C0  slot 65535  RVA 0x02780348
    public void .ctor(float val);
    // 0x060007C1  slot 65535  RVA 0x02780388
    public void .ctor(float sval, float eval);
    // 0x060007C2  slot 65535  RVA 0x027803D0
    public void .ctor(float sval, float eval, bool useEval, float cval, bool useCval);
    // 0x060007C3  slot 65535  RVA 0x02780438
    public void SetParam(float sval, float eval, bool useEval, float cval, bool useCval);
    // 0x060007C4  slot 65535  RVA 0x02780454
    public float get_StartValue();
    // 0x060007C5  slot 65535  RVA 0x0278045C
    public float get_EndValue();
    // 0x060007C6  slot 65535  RVA 0x02780478
    public float get_CurveValue();
    // 0x060007C7  slot 65535  RVA 0x02780494
    public bool get_UseCurve();
    // 0x060007C8  slot 65535  RVA 0x0277BF24
    public float Evaluate(float x);
    // 0x060007C9  slot 65535  RVA 0x0277BE98
    public MagicaCloth.BezierParam AutoSetup(float startVal, float endVal, float curveVal);
    // 0x060007CA  slot 4  RVA 0x027804B4
    public virtual sealed int GetDataHash();
    // 0x060007CB  slot 65535  RVA 0x027805D0
    public MagicaCloth.BezierParam Clone();
    // 0x17000143
    public T StartValue { get; set; }
    // 0x17000144
    public T EndValue { get; set; }
    // 0x17000145
    public T CurveValue { get; set; }
    // 0x17000146
    public T UseCurve { get; set; }
  }
}

namespace MagicaCloth
{
  // token 0x0200010E
  public interface IBoneReplace
  {
    // 0x060007CC  slot 0  no body
    public virtual System.Collections.Generic.HashSet<UnityEngine.Transform> GetUsedBones();
    // 0x060007CD  slot 1  no body
    public virtual void ReplaceBone(System.Collections.Generic.Dictionary<T, UnityEngine.Transform> boneReplaceDict);
  }
}

namespace MagicaCloth
{
  // token 0x0200010F
  public interface IDataVerify
  {
    // 0x060007CE  slot 0  no body
    public virtual int GetVersion();
    // 0x060007CF  slot 1  no body
    public virtual void CreateVerifyData();
    // 0x060007D0  slot 2  no body
    public virtual Error VerifyData();
    // 0x060007D1  slot 3  no body
    public virtual string GetInformation();
  }
}

namespace MagicaCloth
{
  // token 0x02000110
  public interface IEditorCloth
  {
    // 0x060007D2  slot 0  no body
    public virtual System.Collections.Generic.List<int> GetSelectionList();
    // 0x060007D3  slot 1  no body
    public virtual System.Collections.Generic.List<int> GetUseList();
  }
}

namespace MagicaCloth
{
  // token 0x02000111
  public interface IEditorMesh
  {
    // 0x060007D4  slot 0  no body
    public virtual int GetEditorPositionNormalTangent(System.Collections.Generic.List<UnityEngine.Vector3> wposList, System.Collections.Generic.List<UnityEngine.Vector3> wnorList, System.Collections.Generic.List<UnityEngine.Vector3> wtanList);
    // 0x060007D5  slot 1  no body
    public virtual System.Collections.Generic.List<int> GetEditorTriangleList();
    // 0x060007D6  slot 2  no body
    public virtual System.Collections.Generic.List<int> GetEditorLineList();
  }
}

namespace MagicaCloth
{
  // token 0x02000112
  public class RuntimeStatus
  {
    // 0x0400081B
    bool initStart;
    // 0x0400081C
    bool init;
    // 0x0400081D
    bool initError;
    // 0x0400081E
    bool enable;
    // 0x0400081F
    bool userEnable;
    // 0x04000820
    bool runtimeError;
    // 0x04000821
    bool dispose;
    // 0x04000822
    bool isActive;
    // 0x04000823
    bool isDirty;
    // 0x04000824
    bool isPersistent;
    // 0x04000825
    System.Collections.Generic.HashSet<MagicaCloth.RuntimeStatus> <parentStatusSet>k__BackingField;
    // 0x04000826
    System.Collections.Generic.HashSet<MagicaCloth.RuntimeStatus> <childStatusSet>k__BackingField;
    // 0x04000827
    System.Action UpdateStatusAction;
    // 0x04000828
    System.Action DisconnectedAction;
    // 0x04000829
    System.Func<object> OwnerFunc;
    // 0x060007D7  slot 65535  RVA 0x027A0E8C
    public bool get_IsPersistent();
    // 0x060007D8  slot 65535  RVA 0x027A0E94
    internal System.Collections.Generic.HashSet<MagicaCloth.RuntimeStatus> get_parentStatusSet();
    // 0x060007D9  slot 65535  RVA 0x027A0E9C
    private void set_parentStatusSet(System.Collections.Generic.HashSet<MagicaCloth.RuntimeStatus> value);
    // 0x060007DA  slot 65535  RVA 0x027A0EA4
    internal System.Collections.Generic.HashSet<MagicaCloth.RuntimeStatus> get_childStatusSet();
    // 0x060007DB  slot 65535  RVA 0x027A0EAC
    private void set_childStatusSet(System.Collections.Generic.HashSet<MagicaCloth.RuntimeStatus> value);
    // 0x060007DC  slot 65535  RVA 0x027969A4
    public bool get_IsActive();
    // 0x060007DD  slot 65535  RVA 0x027A0EB4
    public bool get_IsInitStart();
    // 0x060007DE  slot 65535  RVA 0x027A0EBC
    public bool get_IsInitComplete();
    // 0x060007DF  slot 65535  RVA 0x0279B834
    public bool get_IsInitSuccess();
    // 0x060007E0  slot 65535  RVA 0x0279B6D0
    public bool get_IsInitError();
    // 0x060007E1  slot 65535  RVA 0x027A0EC4
    public bool get_IsDispose();
    // 0x060007E2  slot 65535  RVA 0x027A0ECC
    public bool get_IsDirty();
    // 0x060007E3  slot 65535  RVA 0x027A0ED4
    public void SetInitStart();
    // 0x060007E4  slot 65535  RVA 0x027A0EE0
    public void SetInitComplete();
    // 0x060007E5  slot 65535  RVA 0x0279B6F0
    public void SetInitError();
    // 0x060007E6  slot 65535  RVA 0x027A0EEC
    public void SetCalcPersistent(bool sw);
    // 0x060007E7  slot 65535  RVA 0x027A0EF8
    public bool SetEnable(bool sw);
    // 0x060007E8  slot 65535  RVA 0x027A0F1C
    public bool SetUserEnable(bool sw);
    // 0x060007E9  slot 65535  RVA 0x027A0F40
    public bool SetRuntimeError(bool sw);
    // 0x060007EA  slot 65535  RVA 0x027A0F64
    public void SetDispose();
    // 0x060007EB  slot 65535  RVA 0x027A0F70
    public void SetDirty();
    // 0x060007EC  slot 65535  RVA 0x027A0F7C
    public void ClearDirty();
    // 0x060007ED  slot 65535  RVA 0x027A0F84
    public bool UpdateStatus(bool wind);
    // 0x060007EE  slot 65535  RVA 0x027A12D0
    public bool UpdateStatusIndividual();
    // 0x060007EF  slot 65535  RVA 0x027A14D8
    public void AddParentStatus(MagicaCloth.RuntimeStatus status);
    // 0x060007F0  slot 65535  RVA 0x027A153C
    public void RemoveParentStatus(MagicaCloth.RuntimeStatus status);
    // 0x060007F1  slot 65535  RVA 0x027A1600
    public void AddChildStatus(MagicaCloth.RuntimeStatus status);
    // 0x060007F2  slot 65535  RVA 0x027A1664
    public void RemoveChildStatus(MagicaCloth.RuntimeStatus status);
    // 0x060007F3  slot 65535  RVA 0x027A1728
    public void LinkParentStatus(MagicaCloth.RuntimeStatus parent);
    // 0x060007F4  slot 65535  RVA 0x027A175C
    public void UnlinkParentStatus(MagicaCloth.RuntimeStatus parent);
    // 0x060007F5  slot 65535  RVA 0x027A1180
    private bool IsParentStatusActive();
    // 0x060007F6  slot 65535  RVA 0x027A1790
    public void .ctor();
    // 0x17000147
    public T IsPersistent { get; set; }
    // 0x17000148
    public T parentStatusSet { get; set; }
    // 0x17000149
    public T childStatusSet { get; set; }
    // 0x1700014A
    public T IsActive { get; set; }
    // 0x1700014B
    public T IsInitStart { get; set; }
    // 0x1700014C
    public T IsInitComplete { get; set; }
    // 0x1700014D
    public T IsInitSuccess { get; set; }
    // 0x1700014E
    public T IsInitError { get; set; }
    // 0x1700014F
    public T IsDispose { get; set; }
    // 0x17000150
    public T IsDirty { get; set; }
  }
}

namespace MagicaCloth
{
  // token 0x02000113
  public sealed interface DataHashExtensions
  {
    // 0x0400082A
    int NullHash;
    // 0x0400082B
    int NumberHash;
    // 0x060007F7  slot 65535  RVA 0x0295349C
    public static int GetDataHash(object data);
    // 0x060007F8  slot 65535  RVA 0x02959F84
    public static int GetDataHash(MagicaCloth.IDataHash data);
    // 0x060007F9  slot 65535  no body
    public static int GetDataHash(T[] data);
    // 0x060007FA  slot 65535  no body
    public static int GetDataHash(System.Collections.Generic.List<T> data);
    // 0x060007FB  slot 65535  no body
    public static int GetDataCountHash(T[] data);
    // 0x060007FC  slot 65535  no body
    public static int GetDataCountHash(System.Collections.Generic.List<T> data);
    // 0x060007FD  slot 65535  RVA 0x0295A02C
    public static ulong GetVectorDataHash(UnityEngine.Vector3 v);
  }
}

  // token 0x02000115
  public class Point
  {
    // 0x0400082E
    int id;
    // 0x0400082F
    Unity.Mathematics.float3 pos;
    // 0x06000806  slot 65535  RVA 0x020B6A1C
    public void .ctor();
  }

namespace MagicaCloth
{
  // token 0x02000114
  public class GridHash
  {
    // 0x0400082C
    System.Collections.Generic.Dictionary<uint, System.Collections.Generic.List<Point>> gridMap;
    // 0x0400082D
    float gridSize;
    // 0x060007FE  slot 4  RVA 0x0295F94C
    public virtual void Create(float gridSize);
    // 0x060007FF  slot 5  RVA 0x0295F9CC
    public virtual void AddPoint(Unity.Mathematics.float3 pos, int id);
    // 0x06000800  slot 6  RVA 0x0295FBBC
    public virtual void Remove(Unity.Mathematics.float3 pos, int id);
    // 0x06000801  slot 65535  RVA 0x0295FD98
    public void Clear();
    // 0x06000802  slot 65535  RVA 0x0295FDEC
    public static Unity.Mathematics.int3 GetGridPos(Unity.Mathematics.float3 pos, float gridSize);
    // 0x06000803  slot 65535  RVA 0x0295FF3C
    public static uint GetGridHash(Unity.Mathematics.int3 pos);
    // 0x06000804  slot 65535  RVA 0x0295FB94
    public static uint GetGridHash(Unity.Mathematics.float3 pos, float gridSize);
    // 0x06000805  slot 65535  RVA 0x0295FF54
    public void .ctor();
  }
}

namespace MagicaCloth
{
  // token 0x02000116
  public class NearPointSearch : MagicaCloth.GridHash
  {
    // 0x04000830
    float radius;
    // 0x04000831
    System.Collections.Generic.Dictionary<int, int> nearDict;
    // 0x04000832
    System.Collections.Generic.Dictionary<int, float> distDict;
    // 0x04000833
    System.Collections.Generic.HashSet<uint> lockPairSet;
    // 0x06000807  slot 65535  RVA 0x022CD1F4
    public void Create(Unity.Mathematics.float3[] positionList, float radius);
    // 0x06000808  slot 65535  RVA 0x022CD294
    public void SearchNearPointAll();
    // 0x06000809  slot 65535  RVA 0x022CD56C
    public void SearchNearPoint(int id, Unity.Mathematics.float3 pos);
    // 0x0600080A  slot 65535  RVA 0x022CDA1C
    public void SearchNearPoint(Unity.Mathematics.float3 pos, float r);
    // 0x0600080B  slot 5  RVA 0x022CDD20
    public virtual void AddPoint(Unity.Mathematics.float3 pos, int id);
    // 0x0600080C  slot 6  RVA 0x022CDD28
    public virtual void Remove(Unity.Mathematics.float3 pos, int id);
    // 0x0600080D  slot 65535  RVA 0x022CDE30
    public void AddLockPair(int id1, int id2);
    // 0x0600080E  slot 65535  RVA 0x022CDEAC
    public bool GetNearPointPair(int id1, int id2);
    // 0x0600080F  slot 3  RVA 0x022CE0DC
    public virtual string ToString();
    // 0x06000810  slot 65535  RVA 0x022CE32C
    public void .ctor();
  }
}

namespace MagicaCloth
{
  // token 0x02000117
  public sealed struct ChunkData
  {
    // 0x04000834
    int chunkNo;
    // 0x04000835
    int startIndex;
    // 0x04000836
    int dataLength;
    // 0x04000837
    int useLength;
    // 0x06000811  slot 65535  RVA 0x02781B8C
    public void Clear();
    // 0x06000812  slot 65535  RVA 0x0277BC50
    public bool IsValid();
    // 0x06000813  slot 3  RVA 0x02781B94
    public virtual string ToString();
  }
}

namespace MagicaCloth
{
  // token 0x02000118
  public class DoubleComputeBuffer`1
  {
    // 0x04000838
    UnityEngine.ComputeBuffer buffer0;
    // 0x04000839
    UnityEngine.ComputeBuffer buffer1;
    // 0x0400083A
    Unity.Collections.NativeArray<T> nativeArrya;
    // 0x06000814  slot 4  no body
    public virtual sealed void Dispose();
    // 0x06000815  slot 65535  no body
    public void Swap();
    // 0x06000816  slot 65535  no body
    public void Create(int size, UnityEngine.ComputeBufferType type, UnityEngine.ComputeBufferMode usage);
    // 0x06000817  slot 65535  no body
    public Unity.Collections.NativeArray<T> GetNativeArray();
    // 0x06000818  slot 65535  no body
    public UnityEngine.ComputeBuffer GetBuffer(int bufferIndex);
    // 0x06000819  slot 65535  no body
    public int get_Count();
    // 0x0600081A  slot 65535  no body
    public void .ctor();
    // 0x17000151
    public T Count { get; set; }
  }
}

namespace MagicaCloth
{
  // token 0x02000119
  public class ExNativeHashMap`2
  {
    // 0x0400083B
    Unity.Collections.NativeHashMap<TKey, TValue> nativeHashMap;
    // 0x0400083C
    int nativeLength;
    // 0x0400083D
    System.Collections.Generic.HashSet<TKey> useKeySet;
    // 0x0600081B  slot 65535  no body
    public void .ctor();
    // 0x0600081C  slot 65535  no body
    public void Dispose();
    // 0x0600081D  slot 65535  no body
    private int get_NativeCount();
    // 0x0600081E  slot 65535  no body
    public void Add(TKey key, TValue value);
    // 0x0600081F  slot 65535  no body
    public TValue Get(TKey key);
    // 0x06000820  slot 65535  no body
    public void Remove(System.Func<TKey, TValue, bool> func);
    // 0x06000821  slot 65535  no body
    public void Replace(System.Func<TKey, TValue, bool> func, System.Func<TValue, TValue> datafunc);
    // 0x06000822  slot 65535  no body
    public void Remove(TKey key);
    // 0x06000823  slot 65535  no body
    public int get_Count();
    // 0x06000824  slot 65535  no body
    public void Clear();
    // 0x06000825  slot 65535  no body
    public Unity.Collections.NativeHashMap<TKey, TValue> get_Map();
    // 0x06000826  slot 65535  no body
    public System.Collections.Generic.HashSet<TKey> get_UseKeySet();
    // 0x17000152
    public T NativeCount { get; set; }
    // 0x17000153
    public T Count { get; set; }
    // 0x17000154
    public T Map { get; set; }
    // 0x17000155
    public T UseKeySet { get; set; }
  }
}

namespace MagicaCloth
{
  // token 0x0200011A
  public class ExNativeMultiHashMap`2
  {
    // 0x0400083E
    Unity.Collections.NativeMultiHashMap<TKey, TValue> nativeMultiHashMap;
    // 0x0400083F
    int nativeLength;
    // 0x04000840
    System.Collections.Generic.Dictionary<TKey, int> useKeyDict;
    // 0x06000827  slot 65535  no body
    public void .ctor();
    // 0x06000828  slot 65535  no body
    public void Dispose();
    // 0x06000829  slot 65535  no body
    private int get_NativeCount();
    // 0x0600082A  slot 65535  no body
    public bool get_IsCreated();
    // 0x0600082B  slot 65535  no body
    public void Add(TKey key, TValue value);
    // 0x0600082C  slot 65535  no body
    public void Remove(TKey key, TValue value);
    // 0x0600082D  slot 65535  no body
    public void Remove(System.Func<TKey, TValue, bool> func);
    // 0x0600082E  slot 65535  no body
    public void Replace(System.Func<TKey, TValue, bool> func, System.Func<TValue, TValue> datafunc);
    // 0x0600082F  slot 65535  no body
    public void Process(System.Action<TKey, TValue> act);
    // 0x06000830  slot 65535  no body
    public void Process(TKey key, System.Action<TValue> act);
    // 0x06000831  slot 65535  no body
    public bool Contains(TKey key, TValue value);
    // 0x06000832  slot 65535  no body
    public bool Contains(TKey key);
    // 0x06000833  slot 65535  no body
    public void Remove(TKey key);
    // 0x06000834  slot 65535  no body
    public int get_Count();
    // 0x06000835  slot 65535  no body
    public void Clear();
    // 0x06000836  slot 65535  no body
    public Unity.Collections.NativeMultiHashMap<TKey, TValue> get_Map();
    // 0x17000156
    public T NativeCount { get; set; }
    // 0x17000157
    public T IsCreated { get; set; }
    // 0x17000158
    public ArrayType Count { get; set; }
    // 0x17000159
    public ReturnType Map { get; set; }
  }
}

namespace MagicaCloth
{
  // token 0x0200011B
  public class FixedChunkNativeArray`1
  {
    // 0x04000841
    Unity.Collections.NativeArray<T> nativeArray0;
    // 0x04000842
    Unity.Collections.NativeArray<T> nativeArray1;
    // 0x04000843
    int nativeLength;
    // 0x04000844
    System.Collections.Generic.List<MagicaCloth.ChunkData> emptyChunkList;
    // 0x04000845
    System.Collections.Generic.List<MagicaCloth.ChunkData> useChunkList;
    // 0x04000846
    int chunkSeed;
    // 0x04000847
    int initLength;
    // 0x04000848
    T emptyElement;
    // 0x04000849
    int useLength;
    // 0x06000837  slot 65535  no body
    public void .ctor();
    // 0x06000838  slot 4  no body
    public virtual sealed void Dispose();
    // 0x06000839  slot 65535  no body
    public void SetEmptyElement(T empty);
    // 0x0600083A  slot 65535  no body
    public MagicaCloth.ChunkData AddChunk(int length);
    // 0x0600083B  slot 65535  no body
    public MagicaCloth.ChunkData Add(T data);
    // 0x0600083C  slot 65535  no body
    public void RemoveChunk(int chunkNo);
    // 0x0600083D  slot 65535  no body
    public void RemoveChunk(MagicaCloth.ChunkData chunk);
    // 0x0600083E  slot 65535  no body
    public void Fill(MagicaCloth.ChunkData chunk, T data);
    // 0x0600083F  slot 65535  no body
    public int get_Length();
    // 0x06000840  slot 65535  no body
    public int get_ChunkCount();
    // 0x06000841  slot 65535  no body
    public int get_Count();
    // 0x06000842  slot 65535  no body
    public T get_Item(int index);
    // 0x06000843  slot 65535  no body
    public void set_Item(int index, T value);
    // 0x06000844  slot 65535  no body
    public Unity.Collections.NativeArray<T> ToJobArray();
    // 0x06000845  slot 65535  no body
    public Unity.Collections.NativeArray<T> ToJobArray(int bufferIndex);
    // 0x06000846  slot 65535  no body
    public void SwapBuffer();
    // 0x06000847  slot 3  no body
    public virtual string ToString();
    // 0x1700015A
    public T Length { get; set; }
    // 0x1700015B
    public T ChunkCount { get; set; }
    // 0x1700015C
    public T Count { get; set; }
    // 0x1700015D
    public T Item { get; set; }
  }
}

namespace MagicaCloth
{
  // token 0x0200011C
  public class FixedMultiNativeList`1
  {
    // 0x0400084A
    Unity.Collections.NativeArray<T> nativeArray;
    // 0x0400084B
    int nativeLength;
    // 0x0400084C
    System.Collections.Generic.List<MagicaCloth.ChunkData> emptyChunkList;
    // 0x0400084D
    System.Collections.Generic.List<MagicaCloth.ChunkData> useChunkList;
    // 0x0400084E
    int chunkSeed;
    // 0x0400084F
    int initLength;
    // 0x04000850
    T emptyElement;
    // 0x04000851
    int useLength;
    // 0x06000848  slot 65535  no body
    public void .ctor();
    // 0x06000849  slot 4  no body
    public virtual sealed void Dispose();
    // 0x0600084A  slot 65535  no body
    public void SetEmptyElement(T empty);
    // 0x0600084B  slot 65535  no body
    public MagicaCloth.ChunkData AddChunk(int length);
    // 0x0600084C  slot 65535  no body
    public void RemoveChunk(int chunkNo);
    // 0x0600084D  slot 65535  no body
    public void RemoveChunk(MagicaCloth.ChunkData chunk);
    // 0x0600084E  slot 65535  no body
    public MagicaCloth.ChunkData AddData(MagicaCloth.ChunkData chunk, T data);
    // 0x0600084F  slot 65535  no body
    public MagicaCloth.ChunkData RemoveData(MagicaCloth.ChunkData chunk, T data);
    // 0x06000850  slot 65535  no body
    public MagicaCloth.ChunkData ClearData(MagicaCloth.ChunkData chunk);
    // 0x06000851  slot 65535  no body
    public void Process(MagicaCloth.ChunkData chunk, System.Action<T> act);
    // 0x06000852  slot 65535  no body
    public int get_Length();
    // 0x06000853  slot 65535  no body
    public int get_ChunkCount();
    // 0x06000854  slot 65535  no body
    public int get_Count();
    // 0x06000855  slot 65535  no body
    public T get_Item(int index);
    // 0x06000856  slot 65535  no body
    public Unity.Collections.NativeArray<T> ToJobArray();
    // 0x06000857  slot 3  no body
    public virtual string ToString();
    // 0x1700015E
    public T Length { get; set; }
    // 0x1700015F
    public T ChunkCount { get; set; }
    // 0x17000160
    public TProcessor Count { get; set; }
    // 0x17000161
    public ArrayType Item { get; set; }
  }
}

namespace MagicaCloth
{
  // token 0x0200011D
  public class FixedNativeList`1
  {
    // 0x04000852
    Unity.Collections.NativeArray<T> nativeArray0;
    // 0x04000853
    Unity.Collections.NativeArray<T> nativeArray1;
    // 0x04000854
    int nativeLength;
    // 0x04000855
    System.Collections.Generic.Queue<int> emptyStack;
    // 0x04000856
    System.Collections.Generic.HashSet<int> useIndexSet;
    // 0x04000857
    int useLength;
    // 0x06000858  slot 65535  no body
    public void .ctor();
    // 0x06000859  slot 4  no body
    public virtual sealed void Dispose();
    // 0x0600085A  slot 65535  no body
    public int Add(T element);
    // 0x0600085B  slot 65535  no body
    public void Remove(int index);
    // 0x0600085C  slot 65535  no body
    public bool Exists(int index);
    // 0x0600085D  slot 65535  no body
    public int get_Length();
    // 0x0600085E  slot 65535  no body
    public int get_Count();
    // 0x0600085F  slot 65535  no body
    public T get_Item(int index);
    // 0x06000860  slot 65535  no body
    public void set_Item(int index, T value);
    // 0x06000861  slot 65535  no body
    public void Clear();
    // 0x06000862  slot 65535  no body
    public Unity.Collections.NativeArray<T> ToJobArray();
    // 0x06000863  slot 65535  no body
    public Unity.Collections.NativeArray<T> ToJobArray(int bufferIndex);
    // 0x06000864  slot 65535  no body
    public void SyncBuffer();
    // 0x17000162
    public T Length { get; set; }
    // 0x17000163
    public T Count { get; set; }
    // 0x17000164
    public T Item { get; set; }
  }
}

namespace MagicaCloth
{
  // token 0x0200011E
  public class FixedNativeListWithCount`1
  {
    // 0x04000858
    Unity.Collections.NativeList<T> nativeList;
    // 0x04000859
    int nativeLength;
    // 0x0400085A
    System.Collections.Generic.Queue<int> emptyStack;
    // 0x0400085B
    System.Collections.Generic.HashSet<int> useIndexSet;
    // 0x0400085C
    System.Collections.Generic.Dictionary<T, int> indexDict;
    // 0x0400085D
    System.Collections.Generic.Dictionary<T, int> countDict;
    // 0x0400085E
    T emptyElement;
    // 0x06000865  slot 65535  no body
    public void .ctor();
    // 0x06000866  slot 65535  no body
    public void .ctor(int capacity);
    // 0x06000867  slot 4  no body
    public virtual sealed void Dispose();
    // 0x06000868  slot 65535  no body
    public void SetEmptyElement(T empty);
    // 0x06000869  slot 65535  no body
    public int Add(T element);
    // 0x0600086A  slot 65535  no body
    public void Remove(T element);
    // 0x0600086B  slot 65535  no body
    public bool Exist(T element);
    // 0x0600086C  slot 65535  no body
    public int GetUseCount(T element);
    // 0x0600086D  slot 65535  no body
    public int get_Length();
    // 0x0600086E  slot 65535  no body
    public int get_Count();
    // 0x0600086F  slot 65535  no body
    public T get_Item(int index);
    // 0x06000870  slot 65535  no body
    public void set_Item(int index, T value);
    // 0x06000871  slot 65535  no body
    public void Clear();
    // 0x06000872  slot 65535  no body
    public T[] ToArray();
    // 0x06000873  slot 65535  no body
    public Unity.Collections.NativeArray<T> ToJobArray();
    // 0x17000165
    public T Length { get; set; }
    // 0x17000166
    public T Count { get; set; }
    // 0x17000167
    public T Item { get; set; }
  }
}

namespace MagicaCloth
{
  // token 0x0200011F
  public class FixedTransformAccessArray
  {
    // 0x0400085F
    UnityEngine.Jobs.TransformAccessArray transformArray;
    // 0x04000860
    int nativeLength;
    // 0x04000861
    System.Collections.Generic.Queue<int> emptyStack;
    // 0x04000862
    System.Collections.Generic.Dictionary<int, int> useIndexDict;
    // 0x04000863
    System.Collections.Generic.Dictionary<int, int> indexDict;
    // 0x04000864
    System.Collections.Generic.Dictionary<int, int> referenceDict;
    // 0x06000874  slot 65535  RVA 0x0295D9EC
    public void .ctor(int desiredJobCount);
    // 0x06000875  slot 65535  RVA 0x0295DB1C
    public void .ctor(int capacity, int desiredJobCount);
    // 0x06000876  slot 65535  RVA 0x0295DC58
    public int Add(UnityEngine.Transform element);
    // 0x06000877  slot 65535  RVA 0x0295DE48
    public void Remove(int index);
    // 0x06000878  slot 65535  RVA 0x0295DFE4
    public bool Exist(int index);
    // 0x06000879  slot 65535  RVA 0x0295E048
    public bool Exist(UnityEngine.Transform element);
    // 0x0600087A  slot 65535  RVA 0x0295E114
    public int get_Count();
    // 0x0600087B  slot 65535  RVA 0x0295E168
    public int get_Length();
    // 0x0600087C  slot 65535  RVA 0x0295E170
    public UnityEngine.Transform get_Item(int index);
    // 0x0600087D  slot 65535  RVA 0x0295E17C
    public int GetIndex(UnityEngine.Transform element);
    // 0x0600087E  slot 65535  RVA 0x0295E278
    public void Clear();
    // 0x0600087F  slot 4  RVA 0x0295E464
    public virtual sealed void Dispose();
    // 0x06000880  slot 65535  RVA 0x0295E524
    public UnityEngine.Jobs.TransformAccessArray GetTransformAccessArray();
    // 0x17000168
    public T Count { get; set; }
    // 0x17000169
    public T Length { get; set; }
    // 0x1700016A
    public T Item { get; set; }
  }
}

namespace MagicaCloth
{
  // token 0x02000120
  public sealed interface NativeArrayExtension
  {
    // 0x06000881  slot 65535  no body
    public static void CopyToFast(Unity.Collections.NativeArray<T> nativeArray, int startIndex, T2[] array);
    // 0x06000882  slot 65535  no body
    public static void CopyToFast(Unity.Collections.NativeArray<T> nativeArray, int startIndex, Unity.Collections.NativeArray<T> array);
    // 0x06000883  slot 65535  no body
    public static void CopyBlock(Unity.Collections.NativeArray<T> nativeArray, int sourceIndex, int destinationIndex, int count);
    // 0x06000884  slot 65535  no body
    public static void CopyFromFast(Unity.Collections.NativeArray<T> nativeArray, Unity.Collections.NativeArray<T> array);
    // 0x06000885  slot 65535  no body
    public static void CopyFromFast(Unity.Collections.NativeArray<T> nativeArray, int startIndex, T2[] array);
    // 0x06000886  slot 65535  no body
    public static void SetValue(Unity.Collections.NativeArray<T> nativeArray, int startIndex, int count, T value);
  }
}

namespace MagicaCloth
{
  // token 0x02000121
  public interface CreateSingleton`1 : UnityEngine.MonoBehaviour
  {
    // 0x04000865
    T instance;
    // 0x04000866
    T initInstance;
    // 0x04000867
    bool isDestroy;
    // 0x06000887  slot 65535  no body
    protected static void InitMember();
    // 0x06000888  slot 65535  no body
    public static T get_Instance();
    // 0x06000889  slot 65535  no body
    private static void InitInstance();
    // 0x0600088A  slot 65535  no body
    public static bool IsInstance();
    // 0x0600088B  slot 4  no body
    protected virtual void Awake();
    // 0x0600088C  slot 5  no body
    protected virtual void OnDestroy();
    // 0x0600088D  slot 6  no body
    protected virtual void DuplicateDetection(T duplicate);
    // 0x0600088E  slot 7  no body
    protected virtual void InitSingleton();
    // 0x0600088F  slot 65535  no body
    protected void .ctor();
    // 0x1700016B
    public T Instance { get; set; }
  }
}

namespace MagicaCloth
{
  // token 0x02000122
  public sealed interface DataUtility
  {
    // 0x06000890  slot 65535  RVA 0x0295A0B0
    public static uint PackPair(int v0, int v1);
    // 0x06000891  slot 65535  RVA 0x0295A0C8
    public static void UnpackPair(uint pack, int v0, int v1);
    // 0x06000892  slot 65535  RVA 0x0295A0DC
    public static uint Pack16(int hi, int low);
    // 0x06000893  slot 65535  RVA 0x0295A0E8
    public static int Unpack16Hi(uint pack);
    // 0x06000894  slot 65535  RVA 0x0295A0F0
    public static int Unpack16Low(uint pack);
    // 0x06000895  slot 65535  RVA 0x0295A0F8
    public static uint Pack4_28(int hi, int low);
    // 0x06000896  slot 65535  RVA 0x0295A104
    public static int Unpack4_28Hi(uint pack);
    // 0x06000897  slot 65535  RVA 0x0295A10C
    public static int Unpack4_28Low(uint pack);
    // 0x06000898  slot 65535  RVA 0x0295A114
    public static uint Pack8_24(int hi, int low);
    // 0x06000899  slot 65535  RVA 0x0295A120
    public static int Unpack8_24Hi(uint pack);
    // 0x0600089A  slot 65535  RVA 0x0295A128
    public static int Unpack8_24Low(uint pack);
    // 0x0600089B  slot 65535  RVA 0x0295A130
    public static ulong Pack32(int hi, int low);
    // 0x0600089C  slot 65535  RVA 0x0295A140
    public static int Unpack32Hi(ulong pack);
    // 0x0600089D  slot 65535  RVA 0x0295A148
    public static int Unpack32Low(ulong pack);
    // 0x0600089E  slot 65535  RVA 0x0295A14C
    public static ulong PackTriple(int v0, int v1, int v2);
    // 0x0600089F  slot 65535  RVA 0x0295A2A4
    public static void UnpackTriple(ulong pack, int v0, int v1, int v2);
    // 0x060008A0  slot 65535  RVA 0x0295A2C0
    public static ulong PackQuater(int v0, int v1, int v2, int v3);
    // 0x060008A1  slot 65535  RVA 0x0295A44C
    public static void UnpackQuater(ulong pack, int v0, int v1, int v2, int v3);
  }
}

namespace MagicaCloth
{
  // token 0x02000123
  public sealed interface Develop
  {
    // 0x060008A2  slot 65535  RVA 0x0295C08C
    public static void Log(string str);
  }
}

namespace MagicaCloth
{
  // token 0x02000124
  public sealed interface GizmoUtility
  {
    // 0x04000868
    UnityEngine.Color ColorDynamic;
    // 0x04000869
    UnityEngine.Color ColorKinematic;
    // 0x0400086A
    UnityEngine.Color ColorInvalid;
    // 0x0400086B
    UnityEngine.Color ColorCollider;
    // 0x0400086C
    UnityEngine.Color ColorNonSelectedCollider;
    // 0x0400086D
    UnityEngine.Color ColorTriangle;
    // 0x0400086E
    UnityEngine.Color ColorStructLine;
    // 0x0400086F
    UnityEngine.Color ColorBendLine;
    // 0x04000870
    UnityEngine.Color ColorNearLine;
    // 0x04000871
    UnityEngine.Color ColorRotationLine;
    // 0x04000872
    UnityEngine.Color ColorAdjustLine;
    // 0x04000873
    UnityEngine.Color ColorAirLine;
    // 0x04000874
    UnityEngine.Color ColorBasePosition;
    // 0x04000875
    UnityEngine.Color ColorDirectionMoveLimit;
    // 0x04000876
    UnityEngine.Color ColorPenetration;
    // 0x04000877
    UnityEngine.Color ColorCollisionNormal;
    // 0x04000878
    UnityEngine.Color ColorVelocity;
    // 0x04000879
    UnityEngine.Color ColorSkinningBone;
    // 0x0400087A
    UnityEngine.Color ColorDeformerPoint;
    // 0x0400087B
    UnityEngine.Color ColorDeformerPointRange;
    // 0x0400087C
    UnityEngine.Color ColorWind;
    // 0x060008A3  slot 65535  RVA 0x0295E52C
    public static void DrawWireCapsule(UnityEngine.Vector3 pos, UnityEngine.Quaternion rot, UnityEngine.Vector3 scl, UnityEngine.Vector3 ldir, UnityEngine.Vector3 lup, float length, float startRadius, float endRadius, bool resetMatrix);
    // 0x060008A4  slot 65535  RVA 0x0295E81C
    public static void DrawWireSphere(UnityEngine.Vector3 pos, UnityEngine.Quaternion rot, UnityEngine.Vector3 scl, float radius, bool drawSphere, bool drawAxis, bool resetMatrix);
    // 0x060008A5  slot 65535  RVA 0x0295E9DC
    public static void DrawWireCube(UnityEngine.Vector3 pos, UnityEngine.Quaternion rot, UnityEngine.Vector3 size, bool resetMatrix);
    // 0x060008A6  slot 65535  RVA 0x0295EAE4
    public static void DrawWireCone(UnityEngine.Vector3 pos, UnityEngine.Quaternion rot, float length, float radius, int div);
    // 0x060008A7  slot 65535  RVA 0x0295ED78
    public static void DrawWireArrow(UnityEngine.Vector3 pos, UnityEngine.Quaternion rot, UnityEngine.Vector3 size, bool cross);
    // 0x060008A8  slot 65535  RVA 0x0295F084
    public static void DrawAxis(UnityEngine.Vector3 pos, UnityEngine.Quaternion rot, float size, bool resetMatrix);
    // 0x060008A9  slot 65535  RVA 0x0295F24C
    public static void DrawBone(UnityEngine.Vector3 pos, UnityEngine.Vector3 tpos, float size);
    // 0x060008AA  slot 65535  RVA 0x0295F514
    private static void .cctor();
  }
}

namespace MagicaCloth
{
  // token 0x02000125
  public sealed interface MathUtility
  {
    // 0x060008AB  slot 65535  RVA 0x0272EF30
    public static float Clamp1(float a);
    // 0x060008AC  slot 65535  RVA 0x0272EF90
    public static float Clamp01(float a);
    // 0x060008AD  slot 65535  RVA 0x0272EFF0
    public static Unity.Mathematics.float3 Project(Unity.Mathematics.float3 v, Unity.Mathematics.float3 n);
    // 0x060008AE  slot 65535  RVA 0x0272F014
    public static float Angle(Unity.Mathematics.float3 v1, Unity.Mathematics.float3 v2);
    // 0x060008AF  slot 65535  RVA 0x0272F1F4
    public static Unity.Mathematics.float3 ClampVector(Unity.Mathematics.float3 v, float minlength, float maxlength);
    // 0x060008B0  slot 65535  RVA 0x0272F2EC
    public static Unity.Mathematics.float3 ClampVector(Unity.Mathematics.float3 v, float maxlength);
    // 0x060008B1  slot 65535  RVA 0x0272F3C8
    public static Unity.Mathematics.float3 ClampDistance(Unity.Mathematics.float3 from, Unity.Mathematics.float3 to, float maxlength);
    // 0x060008B2  slot 65535  RVA 0x0272F4E4
    public static bool ClampAngle(Unity.Mathematics.float3 dir, Unity.Mathematics.float3 basedir, float maxAngle, Unity.Mathematics.float3 outdir);
    // 0x060008B3  slot 65535  RVA 0x0272F958
    public static Unity.Mathematics.quaternion FromToRotation(Unity.Mathematics.float3 from, Unity.Mathematics.float3 to, float t);
    // 0x060008B4  slot 65535  RVA 0x0272FD60
    public static Unity.Mathematics.quaternion FromToRotation(Unity.Mathematics.quaternion from, Unity.Mathematics.quaternion to);
    // 0x060008B5  slot 65535  RVA 0x0272FE0C
    public static float Angle(Unity.Mathematics.quaternion a, Unity.Mathematics.quaternion b);
    // 0x060008B6  slot 65535  RVA 0x0272FF0C
    public static Unity.Mathematics.quaternion ClampAngle(Unity.Mathematics.quaternion from, Unity.Mathematics.quaternion to, float maxAngle);
    // 0x060008B7  slot 65535  RVA 0x02730320
    public static Unity.Mathematics.float3 AxisToEuler(Unity.Mathematics.float3 axis);
    // 0x060008B8  slot 65535  RVA 0x02730468
    public static Unity.Mathematics.quaternion AxisQuaternion(Unity.Mathematics.float3 dir);
    // 0x060008B9  slot 65535  RVA 0x027307A8
    public static float ClosestPtPointSegmentRatio(Unity.Mathematics.float3 c, Unity.Mathematics.float3 a, Unity.Mathematics.float3 b);
    // 0x060008BA  slot 65535  RVA 0x02730854
    public static float ClosestPtPointSegmentRatioNoClamp(Unity.Mathematics.float3 c, Unity.Mathematics.float3 a, Unity.Mathematics.float3 b);
    // 0x060008BB  slot 65535  RVA 0x027308A4
    public static Unity.Mathematics.float3 ClosestPtPointSegment(Unity.Mathematics.float3 c, Unity.Mathematics.float3 a, Unity.Mathematics.float3 b);
    // 0x060008BC  slot 65535  RVA 0x0273098C
    public static Unity.Mathematics.float3 ClosestPtPointSegmentNoClamp(Unity.Mathematics.float3 c, Unity.Mathematics.float3 a, Unity.Mathematics.float3 b);
    // 0x060008BD  slot 65535  RVA 0x027309F4
    public static bool IntersectPointPlane(Unity.Mathematics.float3 planePos, Unity.Mathematics.float3 planeDir, Unity.Mathematics.float3 pos, Unity.Mathematics.float3 outpos);
    // 0x060008BE  slot 65535  RVA 0x02730A58
    public static float IntersectPointPlaneDist(Unity.Mathematics.float3 planePos, Unity.Mathematics.float3 planeDir, Unity.Mathematics.float3 pos, Unity.Mathematics.float3 outPos);
    // 0x060008BF  slot 65535  RVA 0x02730B70
    public static bool IntersectSegmentPlane(Unity.Mathematics.float3 a, Unity.Mathematics.float3 b, Unity.Mathematics.float3 p, Unity.Mathematics.float3 pn, Unity.Mathematics.float3 opos);
    // 0x060008C0  slot 65535  RVA 0x02730C2C
    public static bool IntersectPointSphere(Unity.Mathematics.float3 sc, float sr, Unity.Mathematics.float3 pos, Unity.Mathematics.float3 outPos);
    // 0x060008C1  slot 65535  RVA 0x02730DA0
    public static bool IntersectPointSphere(Unity.Mathematics.float3 p, Unity.Mathematics.float3 sc, float sr);
    // 0x060008C2  slot 65535  RVA 0x02730DD0
    public static bool IntersectRaySphere(Unity.Mathematics.float3 p, Unity.Mathematics.float3 d, Unity.Mathematics.float3 sc, float sr, Unity.Mathematics.float3 q, float t);
    // 0x060008C3  slot 65535  RVA 0x02730F3C
    public static bool IntersectLineSphare(Unity.Mathematics.float3 a, Unity.Mathematics.float3 b, Unity.Mathematics.float3 sc, float sr, Unity.Mathematics.float3 q);
    // 0x060008C4  slot 65535  RVA 0x02731190
    public static bool IntersectRayCone(Unity.Mathematics.float3 o, Unity.Mathematics.float3 d, Unity.Mathematics.float3 c, Unity.Mathematics.float3 v, float cost, float t, Unity.Mathematics.float3 p);
    // 0x060008C5  slot 65535  RVA 0x027314BC
    public static bool IntersectLineConeSurface(Unity.Mathematics.float3 a, Unity.Mathematics.float3 b, Unity.Mathematics.float3 d, float dlen, Unity.Mathematics.float3 c, Unity.Mathematics.float3 v, float cost, Unity.Mathematics.float3 c1, Unity.Mathematics.float3 c2, Unity.Mathematics.float3 p);
    // 0x060008C6  slot 65535  RVA 0x027315BC
    public static bool IntersectLineCylinderSurface(Unity.Mathematics.float3 sa, Unity.Mathematics.float3 sb, Unity.Mathematics.float3 p, Unity.Mathematics.float3 q, float r, float t);
    // 0x060008C7  slot 65535  RVA 0x02731858
    public static bool IntersectLineCylinderSurface(Unity.Mathematics.float3 a, Unity.Mathematics.float3 b, Unity.Mathematics.float3 c1, Unity.Mathematics.float3 c2, float r1, float r2, Unity.Mathematics.float3 p);
    // 0x060008C8  slot 65535  RVA 0x02731CA8
    public static bool IntersectLineCapsule(Unity.Mathematics.float3 a, Unity.Mathematics.float3 b, Unity.Mathematics.float3 c1, Unity.Mathematics.float3 c2, float r1, float r2, Unity.Mathematics.float3 p);
    // 0x060008C9  slot 65535  RVA 0x02731FEC
    public static bool IntersectTrianglePointDistance(Unity.Mathematics.float3 p, Unity.Mathematics.float3 p0, Unity.Mathematics.float3 p1, Unity.Mathematics.float3 p2, float restDist, float compressionStiffness, float stretchStiffness, Unity.Mathematics.float3 corr, Unity.Mathematics.float3 corr0, Unity.Mathematics.float3 corr1, Unity.Mathematics.float3 corr2);
    // 0x060008CA  slot 65535  RVA 0x0273245C
    public static bool IntersectTrianglePointDistanceSide(Unity.Mathematics.float3 p, Unity.Mathematics.float3 p0, Unity.Mathematics.float3 p1, Unity.Mathematics.float3 p2, float restDist, float compressionStiffness, float stretchStiffness, float side, Unity.Mathematics.float3 corr, Unity.Mathematics.float3 corr0, Unity.Mathematics.float3 corr1, Unity.Mathematics.float3 corr2);
    // 0x060008CB  slot 65535  RVA 0x02732960
    public static bool IntersectTrianglePointDistanceSide2(Unity.Mathematics.float3 p, Unity.Mathematics.float3 p0, Unity.Mathematics.float3 p1, Unity.Mathematics.float3 p2, float radius, float restDist, float compressionStiffness, float stretchStiffness, float side, Unity.Mathematics.float3 corr, Unity.Mathematics.float3 corr0, Unity.Mathematics.float3 corr1, Unity.Mathematics.float3 corr2);
    // 0x060008CC  slot 65535  RVA 0x02732DD0
    public static float DistanceTrianglePoint(Unity.Mathematics.float3 p, Unity.Mathematics.float3 p0, Unity.Mathematics.float3 p1, Unity.Mathematics.float3 p2);
    // 0x060008CD  slot 65535  RVA 0x027330A0
    public static Unity.Mathematics.float3 TriangleCenter(Unity.Mathematics.float3 p0, Unity.Mathematics.float3 p1, Unity.Mathematics.float3 p2);
    // 0x060008CE  slot 65535  RVA 0x027330D4
    public static Unity.Mathematics.float3 TriangleNormal(Unity.Mathematics.float3 p0, Unity.Mathematics.float3 p1, Unity.Mathematics.float3 p2);
    // 0x060008CF  slot 65535  RVA 0x027331C4
    public static Unity.Mathematics.quaternion TriangleRotation(Unity.Mathematics.float3 p0, Unity.Mathematics.float3 p1, Unity.Mathematics.float3 p2);
    // 0x060008D0  slot 65535  RVA 0x027334C0
    public static Unity.Mathematics.quaternion TriangleCenterRotation(Unity.Mathematics.float3 p0, Unity.Mathematics.float3 p1, Unity.Mathematics.float3 p2, Unity.Mathematics.float3 p3);
    // 0x060008D1  slot 65535  RVA 0x02733898
    public static float DistanceTriangleCenter(Unity.Mathematics.float3 p, Unity.Mathematics.float3 p0, Unity.Mathematics.float3 p1, Unity.Mathematics.float3 p2);
    // 0x060008D2  slot 65535  RVA 0x02733970
    public static float DirectionPointTriangle(Unity.Mathematics.float3 p, Unity.Mathematics.float3 a, Unity.Mathematics.float3 b, Unity.Mathematics.float3 c);
    // 0x060008D3  slot 65535  RVA 0x027339F8
    public static bool IntersectLineTriangle(Unity.Mathematics.float3 p, Unity.Mathematics.float3 q, Unity.Mathematics.float3 a, Unity.Mathematics.float3 b, Unity.Mathematics.float3 c, Unity.Mathematics.float3 hitpos, float t, Unity.Mathematics.float3 n);
    // 0x060008D4  slot 65535  RVA 0x02733BC4
    public static float ClosestPtSegmentSegment(Unity.Mathematics.float3 p1, Unity.Mathematics.float3 q1, Unity.Mathematics.float3 p2, Unity.Mathematics.float3 q2, float s, float t, Unity.Mathematics.float3 c1, Unity.Mathematics.float3 c2);
    // 0x060008D5  slot 65535  RVA 0x02733EF8
    public static float GetBezierValue(MagicaCloth.BezierParam bparam, float t);
    // 0x060008D6  slot 65535  RVA 0x02733FA4
    public static float GetBezierValue(float sval, float eval, float curve, float t);
  }
}

  // token 0x02000127
  private class TetraVertex
  {
    // 0x0400087D
    int index;
    // 0x0400087E
    UnityEngine.Vector3 pos;
    // 0x060008E8  slot 65535  RVA 0x03933FF8
    public void .ctor();
    // 0x060008E9  slot 65535  RVA 0x03934000
    public void .ctor(UnityEngine.Vector3 pos, int index);
  }

  // token 0x02000128
  private class Tetra
  {
    // 0x0400087F
    System.Collections.Generic.List<TetraVertex> vertexList;
    // 0x04000880
    UnityEngine.Vector3 circumCenter;
    // 0x04000881
    float circumRadius;
    // 0x04000882
    UnityEngine.Vector3 tetraCenter;
    // 0x04000883
    float tetraSize;
    // 0x060008EA  slot 65535  RVA 0x039333EC
    public void .ctor();
    // 0x060008EB  slot 65535  RVA 0x03933464
    public void .ctor(TetraVertex a, TetraVertex b, TetraVertex c, TetraVertex d);
    // 0x060008EC  slot 65535  RVA 0x03933788
    public ulong GetTetraHash();
    // 0x060008ED  slot 65535  RVA 0x0393388C
    public void CalcCircumcircle();
    // 0x060008EE  slot 65535  RVA 0x03933C64
    public bool IntersectCircumcircle(UnityEngine.Vector3 pos);
    // 0x060008EF  slot 65535  RVA 0x03933C9C
    public bool CheckSame(Tetra tri);
    // 0x060008F0  slot 65535  RVA 0x03933CF8
    public bool ContainsPoint(TetraVertex p1);
    // 0x060008F1  slot 65535  RVA 0x03933D5C
    public bool ContainsPoint(TetraVertex p1, TetraVertex p2, TetraVertex p3, TetraVertex p4);
    // 0x060008F2  slot 65535  RVA 0x0393356C
    public void CalcSize();
    // 0x060008F3  slot 65535  RVA 0x03933E34
    public bool Verification();
  }

namespace MagicaCloth
{
  // token 0x02000126
  public sealed interface MeshUtility
  {
    // 0x060008D7  slot 65535  RVA 0x022C70F4
    public static UnityEngine.GameObject ReplaceSkinnedMeshRendererToMeshRenderer(UnityEngine.SkinnedMeshRenderer sren, bool replaceSkinnedMeshRenderer);
    // 0x060008D8  slot 65535  RVA 0x022C73CC
    public static bool CalcMeshWorldPositionNormalTangent(MagicaCloth.MeshData meshData, System.Collections.Generic.List<UnityEngine.Transform> boneList, System.Collections.Generic.List<UnityEngine.Vector3> wposList, System.Collections.Generic.List<UnityEngine.Vector3> wnorList, System.Collections.Generic.List<UnityEngine.Vector3> wtanList);
    // 0x060008D9  slot 65535  RVA 0x022C7904
    public static bool CalcMeshWorldPositionNormalTangent(UnityEngine.Renderer ren, UnityEngine.Mesh mesh, System.Collections.Generic.List<UnityEngine.Vector3> wposList, System.Collections.Generic.List<UnityEngine.Vector3> wnorList, System.Collections.Generic.List<UnityEngine.Vector3> wtanList);
    // 0x060008DA  slot 65535  RVA 0x022C8258
    public static bool CalcMeshLocalNormalTangent(System.Collections.Generic.List<int> selectList, UnityEngine.Vector3[] vlist, UnityEngine.Vector2[] uvlist, int[] triangles, System.Collections.Generic.List<UnityEngine.Vector3> lnorList, System.Collections.Generic.List<UnityEngine.Vector3> ltanList);
    // 0x060008DB  slot 65535  RVA 0x022C8B2C
    public static System.Collections.Generic.List<System.Collections.Generic.HashSet<int>> GetTriangleToVertexLinkList(int vcnt, System.Collections.Generic.List<int> lineList, System.Collections.Generic.List<int> triangleList);
    // 0x060008DC  slot 65535  RVA 0x022C8F68
    public static System.Collections.Generic.List<System.Collections.Generic.HashSet<int>> GetVertexLinkList(int vcnt, System.Collections.Generic.HashSet<uint> lineSet);
    // 0x060008DD  slot 65535  RVA 0x022C921C
    public static System.Collections.Generic.Dictionary<int, System.Collections.Generic.HashSet<int>> GetVertexToTriangles(System.Collections.Generic.List<int> triangleList);
    // 0x060008DE  slot 65535  RVA 0x022C93F0
    public static int RestTriangleVertex(int tindex, int v0, int v1, System.Collections.Generic.List<int> triangleList);
    // 0x060008DF  slot 65535  RVA 0x022C94A4
    public static void RestTriangleVertex(int tindex, int v0, System.Collections.Generic.List<int> triangleList, int v1, int v2);
    // 0x060008E0  slot 65535  RVA 0x022C9600
    public static bool CheckAdjacentTriangle(int tindex0, int tindex1, System.Collections.Generic.List<int> triangleList);
    // 0x060008E1  slot 65535  RVA 0x022C96EC
    public static System.Collections.Generic.Dictionary<uint, System.Collections.Generic.List<int>> GetTriangleEdgePair(System.Collections.Generic.List<int> triangleList);
    // 0x060008E2  slot 65535  RVA 0x022C989C
    private static void AddTriangleEdge(int v0, int v1, int tindex, System.Collections.Generic.Dictionary<uint, System.Collections.Generic.List<int>> triangleEdgeDict);
    // 0x060008E3  slot 65535  RVA 0x022C99E4
    public static System.Collections.Generic.List<ulong> GetTrianglePackList(System.Collections.Generic.List<int> triangleList);
    // 0x060008E4  slot 65535  RVA 0x022C9B90
    public static float ClosestPtBoneLine(UnityEngine.Vector3 pos, UnityEngine.Transform bone, float lineWidth, UnityEngine.Vector3 d);
    // 0x060008E5  slot 65535  RVA 0x022C9E70
    public static System.Collections.Generic.List<UnityEngine.Transform> GetUseBoneTransformList(UnityEngine.Transform[] bones, UnityEngine.Mesh mesh);
    // 0x060008E6  slot 65535  RVA 0x022CA234
    public static void CalcTetraMesh(System.Collections.Generic.List<UnityEngine.Vector3> posList, int tetraCount, System.Collections.Generic.List<int> tetraIndexList, System.Collections.Generic.List<float> tetraSizeList);
    // 0x060008E7  slot 65535  no body
    public static UnityEngine.Transform GetReplaceBone(UnityEngine.Transform now, System.Collections.Generic.Dictionary<T, UnityEngine.Transform> boneReplaceDict);
  }
}

namespace MagicaCloth
{
  // token 0x02000129
  public class StaticStringBuilder
  {
    // 0x04000884
    System.Text.StringBuilder stringBuilder;
    // 0x060008F4  slot 65535  RVA 0x020A60E4
    public static System.Text.StringBuilder get_Instance();
    // 0x060008F5  slot 65535  RVA 0x020A6148
    public static void Clear();
    // 0x060008F6  slot 65535  RVA 0x020A61BC
    public static System.Text.StringBuilder Append(object[] args);
    // 0x060008F7  slot 65535  RVA 0x020A62B0
    public static System.Text.StringBuilder AppendLine(object[] args);
    // 0x060008F8  slot 65535  RVA 0x020A63D4
    public static System.Text.StringBuilder AppendLine();
    // 0x060008F9  slot 65535  RVA 0x020A646C
    public static string AppendToString(object[] args);
    // 0x060008FA  slot 65535  RVA 0x020A65A0
    public static string ToString();
    // 0x060008FB  slot 65535  RVA 0x020A6614
    public void .ctor();
    // 0x060008FC  slot 65535  RVA 0x020A661C
    private static void .cctor();
    // 0x1700016C
    public T Instance { get; set; }
  }
}

  // token 0x0200012B
  public sealed enum UpdateCount
  {
    // 0x0400088C
    int value__;
    // 0x0400088D
    UpdateCount _60;
    // 0x0400088E
    UpdateCount _90_Default;
    // 0x0400088F
    UpdateCount _120;
    // 0x04000890
    UpdateCount _150;
    // 0x04000891
    UpdateCount _180;
  }

  // token 0x0200012C
  public sealed enum UpdateMode
  {
    // 0x04000892
    int value__;
    // 0x04000893
    UpdateMode UnscaledTime;
    // 0x04000894
    UpdateMode OncePerFrame;
    // 0x04000895
    UpdateMode DelayUnscaledTime;
  }

namespace MagicaCloth
{
  // token 0x0200012A
  public class UpdateTimeManager
  {
    // 0x04000885
    UpdateCount updatePerSeccond;
    // 0x04000886
    UpdateMode updateMode;
    // 0x04000887
    bool usePhysicsSkinnedCloth;
    // 0x04000888
    float timeScale;
    // 0x04000889
    float futurePredictionRate;
    // 0x0400088A
    bool updateBoneScale;
    // 0x0400088B
    int fixedUpdateCount;
    // 0x060008FD  slot 65535  RVA 0x020A8684
    public void ResetFixedUpdateCount();
    // 0x060008FE  slot 65535  RVA 0x020A868C
    public void AddFixedUpdateCount();
    // 0x060008FF  slot 65535  RVA 0x020A869C
    public int get_FixedUpdateCount();
    // 0x06000900  slot 65535  RVA 0x020A86A4
    public UpdateMode GetUpdateMode();
    // 0x06000901  slot 65535  RVA 0x020A86AC
    public void SetUpdateMode(UpdateMode mode);
    // 0x06000902  slot 65535  RVA 0x020A86B4
    public int get_UpdatePerSecond();
    // 0x06000903  slot 65535  RVA 0x020A86BC
    public void SetUpdatePerSecond(UpdateCount ucount);
    // 0x06000904  slot 65535  RVA 0x020A86C4
    public float get_UpdateIntervalTime();
    // 0x06000905  slot 65535  RVA 0x020A86D8
    public float get_UpdatePower();
    // 0x06000906  slot 65535  RVA 0x020A86F0
    public float get_TimeScale();
    // 0x06000907  slot 65535  RVA 0x020A86F8
    public void set_TimeScale(float value);
    // 0x06000908  slot 65535  RVA 0x020A8720
    public float get_DeltaTime();
    // 0x06000909  slot 65535  RVA 0x020A8728
    public float get_PhysicsDeltaTime();
    // 0x0600090A  slot 65535  RVA 0x020A8758
    public float get_AverageDeltaTime();
    // 0x0600090B  slot 65535  RVA 0x020A8760
    public bool get_IsUnscaledUpdate();
    // 0x0600090C  slot 65535  RVA 0x020A877C
    public bool get_IsDelay();
    // 0x0600090D  slot 65535  RVA 0x020A878C
    public float get_FuturePredictionRate();
    // 0x0600090E  slot 65535  RVA 0x020A8794
    public void set_FuturePredictionRate(float value);
    // 0x0600090F  slot 65535  RVA 0x020A87BC
    public bool get_UpdateBoneScale();
    // 0x06000910  slot 65535  RVA 0x020A87C4
    public void set_UpdateBoneScale(bool value);
    // 0x06000911  slot 65535  RVA 0x020A87D0
    public int get_WorkerMaximumCount();
    // 0x06000912  slot 65535  RVA 0x020A87D8
    public void .ctor();
    // 0x1700016D
    public T FixedUpdateCount { get; set; }
    // 0x1700016E
    public T UpdatePerSecond { get; set; }
    // 0x1700016F
    public T UpdateIntervalTime { get; set; }
    // 0x17000170
    public T UpdatePower { get; set; }
    // 0x17000171
    public T TimeScale { get; set; }
    // 0x17000172
    public T DeltaTime { get; set; }
    // 0x17000173
    public TProcessor PhysicsDeltaTime { get; set; }
    // 0x17000174
    public ArrayType AverageDeltaTime { get; set; }
    // 0x17000175
    public FieldType IsUnscaledUpdate { get; set; }
    // 0x17000176
    public ReturnType IsDelay { get; set; }
    // 0x17000177
    public ReturnType FuturePredictionRate { get; set; }
    // 0x17000178
    public FieldType UpdateBoneScale { get; set; }
    // 0x17000179
    public FieldType WorkerMaximumCount { get; set; }
  }
}

namespace MagicaCloth
{
  // token 0x0200012D
  public class ReferenceDataBuilder`1
  {
    // 0x04000896
    int indexCount;
    // 0x04000897
    System.Collections.Generic.List<T> dataList;
    // 0x04000898
    System.Collections.Generic.List<System.Collections.Generic.List<int>> indexToDataIndexList;
    // 0x04000899
    System.Collections.Generic.List<System.Collections.Generic.List<int>> dataIndexToIndexList;
    // 0x06000913  slot 65535  no body
    public void Init(int indexCount);
    // 0x06000914  slot 65535  no body
    public void AddData(T data, int[] indexes);
    // 0x06000915  slot 65535  no body
    public System.ValueTuple<System.Collections.Generic.List<MagicaCloth.ReferenceDataIndex>, System.Collections.Generic.List<T>> GetDirectReferenceData();
    // 0x06000916  slot 65535  no body
    public System.ValueTuple<System.Collections.Generic.List<MagicaCloth.ReferenceDataIndex>, System.Collections.Generic.List<int>, System.Collections.Generic.List<System.Collections.Generic.List<int>>> GetIndirectReferenceData();
    // 0x06000917  slot 65535  no body
    public void .ctor();
  }
}

namespace MagicaCloth
{
  // token 0x0200012E
  public sealed struct ReferenceDataIndex
  {
    // 0x0400089A
    int startIndex;
    // 0x0400089B
    int count;
  }
}

namespace MagicaCloth
{
  // token 0x0200012F
  public interface IDataHash
  {
    // 0x06000918  slot 0  no body
    public virtual int GetDataHash();
  }
}

namespace MagicaCloth
{
  // token 0x02000130
  public interface IShareDataObject
  {
    // 0x06000919  slot 0  no body
    public virtual System.Collections.Generic.List<MagicaCloth.ShareDataObject> GetAllShareDataObject();
    // 0x0600091A  slot 1  no body
    public virtual MagicaCloth.ShareDataObject DuplicateShareDataObject(MagicaCloth.ShareDataObject source);
  }
}

namespace MagicaCloth
{
  // token 0x02000131
  public interface ShareDataObject : UnityEngine.ScriptableObject
  {
    // 0x0400089C
    int dataHash;
    // 0x0400089D
    int dataVersion;
    // 0x0600091B  slot 9  no body
    public virtual int GetDataHash();
    // 0x0600091C  slot 65535  RVA 0x027A2C28
    public void set_SaveDataHash(int value);
    // 0x0600091D  slot 65535  RVA 0x027A2C30
    public int get_SaveDataHash();
    // 0x0600091E  slot 65535  RVA 0x027A2C38
    public void set_SaveDataVersion(int value);
    // 0x0600091F  slot 65535  RVA 0x027A2C40
    public int get_SaveDataVersion();
    // 0x06000920  slot 10  no body
    public virtual int GetVersion();
    // 0x06000921  slot 11  no body
    public virtual Error VerifyData();
    // 0x06000922  slot 12  RVA 0x027A2C48
    public virtual void CreateVerifyData();
    // 0x06000923  slot 13  RVA 0x027A2C88
    public virtual string GetInformation();
    // 0x06000924  slot 65535  no body
    public static T CreateShareData(string dataName);
    // 0x06000925  slot 65535  no body
    public static bool RemoveNullAndDuplication(System.Collections.Generic.List<T> data);
    // 0x06000926  slot 65535  no body
    public static T Clone(T source);
    // 0x06000927  slot 65535  RVA 0x027A2C20
    protected void .ctor();
    // 0x1700017A
    public T SaveDataHash { get; set; }
    // 0x1700017B
    public T SaveDataVersion { get; set; }
  }
}

namespace MagicaCloth
{
  // token 0x02000132
  public class StopWatch
  {
    // 0x0400089E
    float startTime;
    // 0x0400089F
    float endTime;
    // 0x06000928  slot 65535  RVA 0x020A6694
    public MagicaCloth.StopWatch Start();
    // 0x06000929  slot 65535  RVA 0x020A66C0
    public MagicaCloth.StopWatch Stop();
    // 0x0600092A  slot 65535  RVA 0x020A66EC
    public float get_ElapsedSeconds();
    // 0x0600092B  slot 65535  RVA 0x020A66F8
    public float get_ElapsedMilliseconds();
    // 0x0600092C  slot 65535  RVA 0x020A6710
    public void .ctor();
    // 0x1700017C
    public T ElapsedSeconds { get; set; }
    // 0x1700017D
    public T ElapsedMilliseconds { get; set; }
  }
}