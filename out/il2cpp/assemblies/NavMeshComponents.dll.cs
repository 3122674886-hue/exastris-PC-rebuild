// NavMeshComponents.dll (7 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace UnityEngine.AI
{
  // token 0x02000002
  public class NavMeshLink : UnityEngine.MonoBehaviour
  {
    // 0x04000001
    int m_AgentTypeID;
    // 0x04000002
    UnityEngine.Vector3 m_StartPoint;
    // 0x04000003
    UnityEngine.Vector3 m_EndPoint;
    // 0x04000004
    float m_Width;
    // 0x04000005
    int m_CostModifier;
    // 0x04000006
    bool m_Bidirectional;
    // 0x04000007
    bool m_AutoUpdatePosition;
    // 0x04000008
    int m_Area;
    // 0x04000009
    UnityEngine.AI.NavMeshLinkInstance m_LinkInstance;
    // 0x0400000A
    UnityEngine.Vector3 m_LastPosition;
    // 0x0400000B
    UnityEngine.Quaternion m_LastRotation;
    // 0x0400000C
    System.Collections.Generic.List<UnityEngine.AI.NavMeshLink> s_Tracked;
    // 0x06000001  slot 65535  RVA 0x04F01BA0
    public int get_agentTypeID();
    // 0x06000002  slot 65535  RVA 0x04F01BA8
    public void set_agentTypeID(int value);
    // 0x06000003  slot 65535  RVA 0x04F01C04
    public UnityEngine.Vector3 get_startPoint();
    // 0x06000004  slot 65535  RVA 0x04F01C10
    public void set_startPoint(UnityEngine.Vector3 value);
    // 0x06000005  slot 65535  RVA 0x04F01C44
    public UnityEngine.Vector3 get_endPoint();
    // 0x06000006  slot 65535  RVA 0x04F01C50
    public void set_endPoint(UnityEngine.Vector3 value);
    // 0x06000007  slot 65535  RVA 0x04F01C84
    public float get_width();
    // 0x06000008  slot 65535  RVA 0x04F01C8C
    public void set_width(float value);
    // 0x06000009  slot 65535  RVA 0x04F01CBC
    public int get_costModifier();
    // 0x0600000A  slot 65535  RVA 0x04F01CC4
    public void set_costModifier(int value);
    // 0x0600000B  slot 65535  RVA 0x04F01CF4
    public bool get_bidirectional();
    // 0x0600000C  slot 65535  RVA 0x04F01CFC
    public void set_bidirectional(bool value);
    // 0x0600000D  slot 65535  RVA 0x04F01D30
    public bool get_autoUpdate();
    // 0x0600000E  slot 65535  RVA 0x04F01D38
    public void set_autoUpdate(bool value);
    // 0x0600000F  slot 65535  RVA 0x04F01E00
    public int get_area();
    // 0x06000010  slot 65535  RVA 0x04F01E08
    public void set_area(int value);
    // 0x06000011  slot 65535  RVA 0x04F01E38
    private void OnEnable();
    // 0x06000012  slot 65535  RVA 0x04F021F4
    private void OnDisable();
    // 0x06000013  slot 65535  RVA 0x04F01BD8
    public void UpdateLink();
    // 0x06000014  slot 65535  RVA 0x04F02084
    private static void AddTracking(UnityEngine.AI.NavMeshLink link);
    // 0x06000015  slot 65535  RVA 0x04F02260
    private static void RemoveTracking(UnityEngine.AI.NavMeshLink link);
    // 0x06000016  slot 65535  RVA 0x04F01D40
    private void SetAutoUpdate(bool value);
    // 0x06000017  slot 65535  RVA 0x04F01EC4
    private void AddLink();
    // 0x06000018  slot 65535  RVA 0x04F023B4
    private bool HasTransformChanged();
    // 0x06000019  slot 65535  RVA 0x04F02480
    private void OnDidApplyAnimationProperties();
    // 0x0600001A  slot 65535  RVA 0x04F024AC
    private static void UpdateTrackedInstances();
    // 0x0600001B  slot 65535  RVA 0x04F02610
    public void .ctor();
    // 0x0600001C  slot 65535  RVA 0x04F02678
    private static void .cctor();
    // 0x17000001
    public T agentTypeID { get; set; }
    // 0x17000002
    public T startPoint { get; set; }
    // 0x17000003
    public T endPoint { get; set; }
    // 0x17000004
    public T width { get; set; }
    // 0x17000005
    public T costModifier { get; set; }
    // 0x17000006
    public T bidirectional { get; set; }
    // 0x17000007
    public TProcessor autoUpdate { get; set; }
    // 0x17000008
    public FieldType area { get; set; }
  }
}

namespace UnityEngine.AI
{
  // token 0x02000003
  public class NavMeshModifier : UnityEngine.MonoBehaviour
  {
    // 0x0400000D
    bool m_OverrideArea;
    // 0x0400000E
    int m_Area;
    // 0x0400000F
    bool m_IgnoreFromBuild;
    // 0x04000010
    System.Collections.Generic.List<int> m_AffectedAgents;
    // 0x04000011
    System.Collections.Generic.List<UnityEngine.AI.NavMeshModifier> s_NavMeshModifiers;
    // 0x0600001D  slot 65535  RVA 0x04F02700
    public bool get_overrideArea();
    // 0x0600001E  slot 65535  RVA 0x04F02708
    public void set_overrideArea(bool value);
    // 0x0600001F  slot 65535  RVA 0x04F02714
    public int get_area();
    // 0x06000020  slot 65535  RVA 0x04F0271C
    public void set_area(int value);
    // 0x06000021  slot 65535  RVA 0x04F02724
    public bool get_ignoreFromBuild();
    // 0x06000022  slot 65535  RVA 0x04F0272C
    public void set_ignoreFromBuild(bool value);
    // 0x06000023  slot 65535  RVA 0x04F02738
    public static System.Collections.Generic.List<UnityEngine.AI.NavMeshModifier> get_activeModifiers();
    // 0x06000024  slot 65535  RVA 0x04F0279C
    private void OnEnable();
    // 0x06000025  slot 65535  RVA 0x04F02880
    private void OnDisable();
    // 0x06000026  slot 65535  RVA 0x04F0290C
    public bool AffectsAgentType(int agentTypeID);
    // 0x06000027  slot 65535  RVA 0x04F029BC
    public void .ctor();
    // 0x06000028  slot 65535  RVA 0x04F02A88
    private static void .cctor();
    // 0x17000009
    public T overrideArea { get; set; }
    // 0x1700000A
    public T area { get; set; }
    // 0x1700000B
    public T ignoreFromBuild { get; set; }
    // 0x1700000C
    public T activeModifiers { get; set; }
  }
}

namespace UnityEngine.AI
{
  // token 0x02000004
  public class NavMeshModifierVolume : UnityEngine.MonoBehaviour
  {
    // 0x04000012
    UnityEngine.Vector3 m_Size;
    // 0x04000013
    UnityEngine.Vector3 m_Center;
    // 0x04000014
    int m_Area;
    // 0x04000015
    System.Collections.Generic.List<int> m_AffectedAgents;
    // 0x04000016
    System.Collections.Generic.List<UnityEngine.AI.NavMeshModifierVolume> s_NavMeshModifiers;
    // 0x06000029  slot 65535  RVA 0x04F02B10
    public UnityEngine.Vector3 get_size();
    // 0x0600002A  slot 65535  RVA 0x04F02B1C
    public void set_size(UnityEngine.Vector3 value);
    // 0x0600002B  slot 65535  RVA 0x04F02B28
    public UnityEngine.Vector3 get_center();
    // 0x0600002C  slot 65535  RVA 0x04F02B34
    public void set_center(UnityEngine.Vector3 value);
    // 0x0600002D  slot 65535  RVA 0x04F02B40
    public int get_area();
    // 0x0600002E  slot 65535  RVA 0x04F02B48
    public void set_area(int value);
    // 0x0600002F  slot 65535  RVA 0x04F02B50
    public static System.Collections.Generic.List<UnityEngine.AI.NavMeshModifierVolume> get_activeModifiers();
    // 0x06000030  slot 65535  RVA 0x04F02BB4
    private void OnEnable();
    // 0x06000031  slot 65535  RVA 0x04F02C98
    private void OnDisable();
    // 0x06000032  slot 65535  RVA 0x04F02D24
    public bool AffectsAgentType(int agentTypeID);
    // 0x06000033  slot 65535  RVA 0x04F02DD4
    public void .ctor();
    // 0x06000034  slot 65535  RVA 0x04F02EB4
    private static void .cctor();
    // 0x1700000D
    public T size { get; set; }
    // 0x1700000E
    public T center { get; set; }
    // 0x1700000F
    public T area { get; set; }
    // 0x17000010
    public T activeModifiers { get; set; }
  }
}

namespace UnityEngine.AI
{
  // token 0x02000005
  public sealed enum CollectObjects
  {
    // 0x04000017
    int value__;
    // 0x04000018
    UnityEngine.AI.CollectObjects All;
    // 0x04000019
    UnityEngine.AI.CollectObjects Volume;
    // 0x0400001A
    UnityEngine.AI.CollectObjects Children;
  }
}

  // token 0x02000007
  private sealed class <>c
  {
    // 0x0400002E
    <>c <>9;
    // 0x0400002F
    System.Predicate<UnityEngine.AI.NavMeshModifierVolume> <>9__77_0;
    // 0x04000030
    System.Predicate<UnityEngine.AI.NavMeshModifier> <>9__78_0;
    // 0x04000031
    System.Predicate<UnityEngine.AI.NavMeshBuildSource> <>9__78_1;
    // 0x04000032
    System.Predicate<UnityEngine.AI.NavMeshBuildSource> <>9__78_2;
    // 0x06000068  slot 65535  RVA 0x04F05AD4
    private static void .cctor();
    // 0x06000069  slot 65535  RVA 0x04F05B34
    public void .ctor();
    // 0x0600006A  slot 65535  RVA 0x04F05B3C
    internal bool <AppendModifierVolumes>b__77_0(UnityEngine.AI.NavMeshModifierVolume x);
    // 0x0600006B  slot 65535  RVA 0x04F05B68
    internal bool <CollectSources>b__78_0(UnityEngine.AI.NavMeshModifier x);
    // 0x0600006C  slot 65535  RVA 0x04F05B94
    internal bool <CollectSources>b__78_1(UnityEngine.AI.NavMeshBuildSource x);
    // 0x0600006D  slot 65535  RVA 0x04F05C9C
    internal bool <CollectSources>b__78_2(UnityEngine.AI.NavMeshBuildSource x);
  }

namespace UnityEngine.AI
{
  // token 0x02000006
  public class NavMeshSurface : UnityEngine.MonoBehaviour
  {
    // 0x0400001B
    int m_AgentTypeID;
    // 0x0400001C
    UnityEngine.AI.CollectObjects m_CollectObjects;
    // 0x0400001D
    UnityEngine.Vector3 m_Size;
    // 0x0400001E
    UnityEngine.Vector3 m_Center;
    // 0x0400001F
    UnityEngine.LayerMask m_LayerMask;
    // 0x04000020
    UnityEngine.AI.NavMeshCollectGeometry m_UseGeometry;
    // 0x04000021
    int m_DefaultArea;
    // 0x04000022
    bool m_IgnoreNavMeshAgent;
    // 0x04000023
    bool m_IgnoreNavMeshObstacle;
    // 0x04000024
    bool m_OverrideTileSize;
    // 0x04000025
    int m_TileSize;
    // 0x04000026
    bool m_OverrideVoxelSize;
    // 0x04000027
    float m_VoxelSize;
    // 0x04000028
    bool m_BuildHeightMesh;
    // 0x04000029
    UnityEngine.AI.NavMeshData m_NavMeshData;
    // 0x0400002A
    UnityEngine.AI.NavMeshDataInstance m_NavMeshDataInstance;
    // 0x0400002B
    UnityEngine.Vector3 m_LastPosition;
    // 0x0400002C
    UnityEngine.Quaternion m_LastRotation;
    // 0x0400002D
    System.Collections.Generic.List<UnityEngine.AI.NavMeshSurface> s_NavMeshSurfaces;
    // 0x06000035  slot 65535  RVA 0x04F02F3C
    public int get_agentTypeID();
    // 0x06000036  slot 65535  RVA 0x04F02F44
    public void set_agentTypeID(int value);
    // 0x06000037  slot 65535  RVA 0x04F02F4C
    public UnityEngine.AI.CollectObjects get_collectObjects();
    // 0x06000038  slot 65535  RVA 0x04F02F54
    public void set_collectObjects(UnityEngine.AI.CollectObjects value);
    // 0x06000039  slot 65535  RVA 0x04F02F5C
    public UnityEngine.Vector3 get_size();
    // 0x0600003A  slot 65535  RVA 0x04F02F68
    public void set_size(UnityEngine.Vector3 value);
    // 0x0600003B  slot 65535  RVA 0x04F02F74
    public UnityEngine.Vector3 get_center();
    // 0x0600003C  slot 65535  RVA 0x04F02F80
    public void set_center(UnityEngine.Vector3 value);
    // 0x0600003D  slot 65535  RVA 0x04F02F8C
    public UnityEngine.LayerMask get_layerMask();
    // 0x0600003E  slot 65535  RVA 0x04F02F94
    public void set_layerMask(UnityEngine.LayerMask value);
    // 0x0600003F  slot 65535  RVA 0x04F02F9C
    public UnityEngine.AI.NavMeshCollectGeometry get_useGeometry();
    // 0x06000040  slot 65535  RVA 0x04F02FA4
    public void set_useGeometry(UnityEngine.AI.NavMeshCollectGeometry value);
    // 0x06000041  slot 65535  RVA 0x04F02FAC
    public int get_defaultArea();
    // 0x06000042  slot 65535  RVA 0x04F02FB4
    public void set_defaultArea(int value);
    // 0x06000043  slot 65535  RVA 0x04F02FBC
    public bool get_ignoreNavMeshAgent();
    // 0x06000044  slot 65535  RVA 0x04F02FC4
    public void set_ignoreNavMeshAgent(bool value);
    // 0x06000045  slot 65535  RVA 0x04F02FD0
    public bool get_ignoreNavMeshObstacle();
    // 0x06000046  slot 65535  RVA 0x04F02FD8
    public void set_ignoreNavMeshObstacle(bool value);
    // 0x06000047  slot 65535  RVA 0x04F02FE4
    public bool get_overrideTileSize();
    // 0x06000048  slot 65535  RVA 0x04F02FEC
    public void set_overrideTileSize(bool value);
    // 0x06000049  slot 65535  RVA 0x04F02FF8
    public int get_tileSize();
    // 0x0600004A  slot 65535  RVA 0x04F03000
    public void set_tileSize(int value);
    // 0x0600004B  slot 65535  RVA 0x04F03008
    public bool get_overrideVoxelSize();
    // 0x0600004C  slot 65535  RVA 0x04F03010
    public void set_overrideVoxelSize(bool value);
    // 0x0600004D  slot 65535  RVA 0x04F0301C
    public float get_voxelSize();
    // 0x0600004E  slot 65535  RVA 0x04F03024
    public void set_voxelSize(float value);
    // 0x0600004F  slot 65535  RVA 0x04F0302C
    public bool get_buildHeightMesh();
    // 0x06000050  slot 65535  RVA 0x04F03034
    public void set_buildHeightMesh(bool value);
    // 0x06000051  slot 65535  RVA 0x04F03040
    public UnityEngine.AI.NavMeshData get_navMeshData();
    // 0x06000052  slot 65535  RVA 0x04F03048
    public void set_navMeshData(UnityEngine.AI.NavMeshData value);
    // 0x06000053  slot 65535  RVA 0x04F03050
    public static System.Collections.Generic.List<UnityEngine.AI.NavMeshSurface> get_activeSurfaces();
    // 0x06000054  slot 65535  RVA 0x04F030B4
    private void OnEnable();
    // 0x06000055  slot 65535  RVA 0x04F0345C
    private void OnDisable();
    // 0x06000056  slot 65535  RVA 0x04F032EC
    public void AddData();
    // 0x06000057  slot 65535  RVA 0x04F034CC
    public void RemoveData();
    // 0x06000058  slot 65535  RVA 0x04F0364C
    public UnityEngine.AI.NavMeshBuildSettings GetBuildSettings();
    // 0x06000059  slot 65535  RVA 0x04F037C4
    public void BuildNavMesh();
    // 0x0600005A  slot 65535  RVA 0x04F04E1C
    public UnityEngine.AsyncOperation UpdateNavMesh(UnityEngine.AI.NavMeshData data);
    // 0x0600005B  slot 65535  RVA 0x04F04F50
    public void UpdateNavMeshSync(UnityEngine.AI.NavMeshData data);
    // 0x0600005C  slot 65535  RVA 0x04F0311C
    private static void Register(UnityEngine.AI.NavMeshSurface surface);
    // 0x0600005D  slot 65535  RVA 0x04F034F8
    private static void Unregister(UnityEngine.AI.NavMeshSurface surface);
    // 0x0600005E  slot 65535  RVA 0x04F05084
    private static void UpdateActive();
    // 0x0600005F  slot 65535  RVA 0x04F051B8
    private void AppendModifierVolumes(System.Collections.Generic.List<UnityEngine.AI.NavMeshBuildSource> sources);
    // 0x06000060  slot 65535  RVA 0x04F03A1C
    private System.Collections.Generic.List<UnityEngine.AI.NavMeshBuildSource> CollectSources();
    // 0x06000061  slot 65535  RVA 0x04F04738
    private static UnityEngine.Vector3 Abs(UnityEngine.Vector3 v);
    // 0x06000062  slot 65535  RVA 0x04F05744
    private static UnityEngine.Bounds GetWorldBounds(UnityEngine.Matrix4x4 mat, UnityEngine.Bounds bounds);
    // 0x06000063  slot 65535  RVA 0x04F04748
    private UnityEngine.Bounds CalculateWorldBounds(System.Collections.Generic.List<UnityEngine.AI.NavMeshBuildSource> sources);
    // 0x06000064  slot 65535  RVA 0x04F05908
    private bool HasTransformChanged();
    // 0x06000065  slot 65535  RVA 0x04F05174
    private void UpdateDataIfTransformChanged();
    // 0x06000066  slot 65535  RVA 0x04F059D4
    public void .ctor();
    // 0x06000067  slot 65535  RVA 0x04F05A4C
    private static void .cctor();
    // 0x17000011
    public T agentTypeID { get; set; }
    // 0x17000012
    public T collectObjects { get; set; }
    // 0x17000013
    public T size { get; set; }
    // 0x17000014
    public T center { get; set; }
    // 0x17000015
    public T layerMask { get; set; }
    // 0x17000016
    public T useGeometry { get; set; }
    // 0x17000017
    public TProcessor defaultArea { get; set; }
    // 0x17000018
    public FieldType ignoreNavMeshAgent { get; set; }
    // 0x17000019
    public ReturnType ignoreNavMeshObstacle { get; set; }
    // 0x1700001A
    public FieldType overrideTileSize { get; set; }
    // 0x1700001B
    public FieldType tileSize { get; set; }
    // 0x1700001C
    public ReturnType overrideVoxelSize { get; set; }
    // 0x1700001D
    public ReturnType voxelSize { get; set; }
    // 0x1700001E
    public T buildHeightMesh { get; set; }
    // 0x1700001F
    public FieldType navMeshData { get; set; }
    // 0x17000020
    public FieldType activeSurfaces { get; set; }
  }
}