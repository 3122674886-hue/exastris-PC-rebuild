// UnityEngine.AIModule.dll (26 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace Microsoft.CodeAnalysis
{
  // token 0x02000002
  internal sealed class EmbeddedAttribute : System.Attribute
  {
    // 0x06000001  slot 65535  RVA 0x04F05DA4
    public void .ctor();
  }
}

namespace System.Runtime.CompilerServices
{
  // token 0x02000003
  internal sealed class IsReadOnlyAttribute : System.Attribute
  {
    // 0x06000002  slot 65535  RVA 0x04F05DAC
    public void .ctor();
  }
}

namespace UnityEngine.AI
{
  // token 0x02000004
  public sealed enum NavMeshPathStatus
  {
    // 0x04000001
    int value__;
    // 0x04000002
    UnityEngine.AI.NavMeshPathStatus PathComplete;
    // 0x04000003
    UnityEngine.AI.NavMeshPathStatus PathPartial;
    // 0x04000004
    UnityEngine.AI.NavMeshPathStatus PathInvalid;
  }
}

namespace UnityEngine.AI
{
  // token 0x02000005
  public sealed class NavMeshPath
  {
    // 0x04000005
    System.IntPtr m_Ptr;
    // 0x04000006
    UnityEngine.Vector3[] m_Corners;
    // 0x06000003  slot 65535  RVA 0x04F0898C
    public void .ctor();
    // 0x06000004  slot 1  RVA 0x04F0AD8C
    protected virtual void Finalize();
    // 0x06000005  slot 65535  RVA 0x04F0AD58
    private static System.IntPtr InitializeNavMeshPath();
    // 0x06000006  slot 65535  RVA 0x04F0AE4C
    private static void DestroyNavMeshPath(System.IntPtr ptr);
    // 0x06000007  slot 65535  RVA 0x04F0AE8C
    public int GetCornersNonAlloc(UnityEngine.Vector3[] results);
    // 0x06000008  slot 65535  RVA 0x04F0AEDC
    private UnityEngine.Vector3[] CalculateCornersInternal();
    // 0x06000009  slot 65535  RVA 0x04F0AF1C
    private void ClearCornersInternal();
    // 0x0600000A  slot 65535  RVA 0x04F061A8
    public void ClearCorners();
    // 0x0600000B  slot 65535  RVA 0x04F0AF5C
    private void CalculateCorners();
    // 0x0600000C  slot 65535  RVA 0x04F0AFB0
    public UnityEngine.Vector3[] get_corners();
    // 0x0600000D  slot 65535  RVA 0x04F0B000
    public UnityEngine.AI.NavMeshPathStatus get_status();
    // 0x17000001
    public T corners { get; set; }
    // 0x17000002
    public T status { get; set; }
  }
}

namespace UnityEngine.AI
{
  // token 0x02000006
  public sealed interface NavMeshBuilder
  {
    // 0x0600000E  slot 65535  RVA 0x04F099DC
    public static void CollectSources(UnityEngine.Bounds includedWorldBounds, int includedLayerMask, UnityEngine.AI.NavMeshCollectGeometry geometry, int defaultArea, System.Collections.Generic.List<UnityEngine.AI.NavMeshBuildMarkup> markups, System.Collections.Generic.List<UnityEngine.AI.NavMeshBuildSource> results);
    // 0x0600000F  slot 65535  RVA 0x04F09C90
    public static void CollectSources(UnityEngine.Transform root, int includedLayerMask, UnityEngine.AI.NavMeshCollectGeometry geometry, int defaultArea, System.Collections.Generic.List<UnityEngine.AI.NavMeshBuildMarkup> markups, System.Collections.Generic.List<UnityEngine.AI.NavMeshBuildSource> results);
    // 0x06000010  slot 65535  RVA 0x04F09C08
    private static UnityEngine.AI.NavMeshBuildSource[] CollectSourcesInternal(int includedLayerMask, UnityEngine.Bounds includedWorldBounds, UnityEngine.Transform root, bool useBounds, UnityEngine.AI.NavMeshCollectGeometry geometry, int defaultArea, UnityEngine.AI.NavMeshBuildMarkup[] markups);
    // 0x06000011  slot 65535  RVA 0x04F09EA0
    public static UnityEngine.AI.NavMeshData BuildNavMeshData(UnityEngine.AI.NavMeshBuildSettings buildSettings, System.Collections.Generic.List<UnityEngine.AI.NavMeshBuildSource> sources, UnityEngine.Bounds localBounds, UnityEngine.Vector3 position, UnityEngine.Quaternion rotation);
    // 0x06000012  slot 65535  RVA 0x04F0A1E4
    public static bool UpdateNavMeshData(UnityEngine.AI.NavMeshData data, UnityEngine.AI.NavMeshBuildSettings buildSettings, System.Collections.Generic.List<UnityEngine.AI.NavMeshBuildSource> sources, UnityEngine.Bounds localBounds);
    // 0x06000013  slot 65535  RVA 0x04F0A17C
    private static bool UpdateNavMeshDataListInternal(UnityEngine.AI.NavMeshData data, UnityEngine.AI.NavMeshBuildSettings buildSettings, object sources, UnityEngine.Bounds localBounds);
    // 0x06000014  slot 65535  RVA 0x04F0A3A4
    public static UnityEngine.AsyncOperation UpdateNavMeshDataAsync(UnityEngine.AI.NavMeshData data, UnityEngine.AI.NavMeshBuildSettings buildSettings, System.Collections.Generic.List<UnityEngine.AI.NavMeshBuildSource> sources, UnityEngine.Bounds localBounds);
    // 0x06000015  slot 65535  RVA 0x04F0A4F8
    private static UnityEngine.AsyncOperation UpdateNavMeshDataAsyncListInternal(UnityEngine.AI.NavMeshData data, UnityEngine.AI.NavMeshBuildSettings buildSettings, object sources, UnityEngine.Bounds localBounds);
    // 0x06000016  slot 65535  RVA 0x04F09E18
    private static UnityEngine.AI.NavMeshBuildSource[] CollectSourcesInternal_Injected(int includedLayerMask, UnityEngine.Bounds includedWorldBounds, UnityEngine.Transform root, bool useBounds, UnityEngine.AI.NavMeshCollectGeometry geometry, int defaultArea, UnityEngine.AI.NavMeshBuildMarkup[] markups);
    // 0x06000017  slot 65535  RVA 0x04F0A33C
    private static bool UpdateNavMeshDataListInternal_Injected(UnityEngine.AI.NavMeshData data, UnityEngine.AI.NavMeshBuildSettings buildSettings, object sources, UnityEngine.Bounds localBounds);
    // 0x06000018  slot 65535  RVA 0x04F0A560
    private static UnityEngine.AsyncOperation UpdateNavMeshDataAsyncListInternal_Injected(UnityEngine.AI.NavMeshData data, UnityEngine.AI.NavMeshBuildSettings buildSettings, object sources, UnityEngine.Bounds localBounds);
  }
}

namespace UnityEngine.AI
{
  // token 0x02000007
  public sealed enum ObstacleAvoidanceType
  {
    // 0x04000007
    int value__;
    // 0x04000008
    UnityEngine.AI.ObstacleAvoidanceType NoObstacleAvoidance;
    // 0x04000009
    UnityEngine.AI.ObstacleAvoidanceType LowQualityObstacleAvoidance;
    // 0x0400000A
    UnityEngine.AI.ObstacleAvoidanceType MedQualityObstacleAvoidance;
    // 0x0400000B
    UnityEngine.AI.ObstacleAvoidanceType GoodQualityObstacleAvoidance;
    // 0x0400000C
    UnityEngine.AI.ObstacleAvoidanceType HighQualityObstacleAvoidance;
  }
}

namespace UnityEngine.AI
{
  // token 0x02000008
  public sealed class NavMeshAgent : UnityEngine.Behaviour
  {
    // 0x06000019  slot 65535  RVA 0x04F077A8
    public bool SetDestination(UnityEngine.Vector3 target);
    // 0x0600001A  slot 65535  RVA 0x04F07854
    public UnityEngine.Vector3 get_destination();
    // 0x0600001B  slot 65535  RVA 0x04F07904
    public void set_destination(UnityEngine.Vector3 value);
    // 0x0600001C  slot 65535  RVA 0x04F079AC
    public float get_stoppingDistance();
    // 0x0600001D  slot 65535  RVA 0x04F079EC
    public void set_stoppingDistance(float value);
    // 0x0600001E  slot 65535  RVA 0x04F07A3C
    public UnityEngine.Vector3 get_velocity();
    // 0x0600001F  slot 65535  RVA 0x04F07AEC
    public void set_velocity(UnityEngine.Vector3 value);
    // 0x06000020  slot 65535  RVA 0x04F07B94
    public UnityEngine.Vector3 get_nextPosition();
    // 0x06000021  slot 65535  RVA 0x04F07C44
    public void set_nextPosition(UnityEngine.Vector3 value);
    // 0x06000022  slot 65535  RVA 0x04F07CEC
    public UnityEngine.Vector3 get_steeringTarget();
    // 0x06000023  slot 65535  RVA 0x04F07D9C
    public UnityEngine.Vector3 get_desiredVelocity();
    // 0x06000024  slot 65535  RVA 0x04F07E4C
    public float get_remainingDistance();
    // 0x06000025  slot 65535  RVA 0x04F07E8C
    public float get_baseOffset();
    // 0x06000026  slot 65535  RVA 0x04F07ECC
    public void set_baseOffset(float value);
    // 0x06000027  slot 65535  RVA 0x04F07F1C
    public bool get_isOnOffMeshLink();
    // 0x06000028  slot 65535  RVA 0x04F07F5C
    public void ActivateCurrentOffMeshLink(bool activated);
    // 0x06000029  slot 65535  RVA 0x04F07FAC
    public UnityEngine.AI.OffMeshLinkData get_currentOffMeshLinkData();
    // 0x0600002A  slot 65535  RVA 0x04F08024
    internal UnityEngine.AI.OffMeshLinkData GetCurrentOffMeshLinkDataInternal();
    // 0x0600002B  slot 65535  RVA 0x04F080EC
    public UnityEngine.AI.OffMeshLinkData get_nextOffMeshLinkData();
    // 0x0600002C  slot 65535  RVA 0x04F08164
    internal UnityEngine.AI.OffMeshLinkData GetNextOffMeshLinkDataInternal();
    // 0x0600002D  slot 65535  RVA 0x04F0822C
    public void CompleteOffMeshLink();
    // 0x0600002E  slot 65535  RVA 0x04F0826C
    public bool get_autoTraverseOffMeshLink();
    // 0x0600002F  slot 65535  RVA 0x04F082AC
    public void set_autoTraverseOffMeshLink(bool value);
    // 0x06000030  slot 65535  RVA 0x04F082FC
    public bool get_autoBraking();
    // 0x06000031  slot 65535  RVA 0x04F0833C
    public void set_autoBraking(bool value);
    // 0x06000032  slot 65535  RVA 0x04F0838C
    public bool get_autoRepath();
    // 0x06000033  slot 65535  RVA 0x04F083CC
    public void set_autoRepath(bool value);
    // 0x06000034  slot 65535  RVA 0x04F0841C
    public bool get_hasPath();
    // 0x06000035  slot 65535  RVA 0x04F0845C
    public bool get_pathPending();
    // 0x06000036  slot 65535  RVA 0x04F0849C
    public bool get_isPathStale();
    // 0x06000037  slot 65535  RVA 0x04F084DC
    public UnityEngine.AI.NavMeshPathStatus get_pathStatus();
    // 0x06000038  slot 65535  RVA 0x04F0851C
    public UnityEngine.Vector3 get_pathEndPosition();
    // 0x06000039  slot 65535  RVA 0x04F085CC
    public bool Warp(UnityEngine.Vector3 newPosition);
    // 0x0600003A  slot 65535  RVA 0x04F08678
    public void Move(UnityEngine.Vector3 offset);
    // 0x0600003B  slot 65535  RVA 0x04F08720
    public void Stop();
    // 0x0600003C  slot 65535  RVA 0x04F08760
    public void Stop(bool stopUpdates);
    // 0x0600003D  slot 65535  RVA 0x04F087A0
    public void Resume();
    // 0x0600003E  slot 65535  RVA 0x04F087E0
    public bool get_isStopped();
    // 0x0600003F  slot 65535  RVA 0x04F08820
    public void set_isStopped(bool value);
    // 0x06000040  slot 65535  RVA 0x04F08870
    public void ResetPath();
    // 0x06000041  slot 65535  RVA 0x04F088B0
    public bool SetPath(UnityEngine.AI.NavMeshPath path);
    // 0x06000042  slot 65535  RVA 0x04F08900
    public UnityEngine.AI.NavMeshPath get_path();
    // 0x06000043  slot 65535  RVA 0x04F08A28
    public void set_path(UnityEngine.AI.NavMeshPath value);
    // 0x06000044  slot 65535  RVA 0x04F089D8
    internal void CopyPathTo(UnityEngine.AI.NavMeshPath path);
    // 0x06000045  slot 65535  RVA 0x04F08AB0
    public bool FindClosestEdge(UnityEngine.AI.NavMeshHit hit);
    // 0x06000046  slot 65535  RVA 0x04F08B00
    public bool Raycast(UnityEngine.Vector3 targetPosition, UnityEngine.AI.NavMeshHit hit);
    // 0x06000047  slot 65535  RVA 0x04F08BC4
    public bool CalculatePath(UnityEngine.Vector3 targetPosition, UnityEngine.AI.NavMeshPath path);
    // 0x06000048  slot 65535  RVA 0x04F08C50
    private bool CalculatePathInternal(UnityEngine.Vector3 targetPosition, UnityEngine.AI.NavMeshPath path);
    // 0x06000049  slot 65535  RVA 0x04F08D14
    public bool SamplePathPosition(int areaMask, float maxDistance, UnityEngine.AI.NavMeshHit hit);
    // 0x0600004A  slot 65535  RVA 0x04F08D7C
    public void SetLayerCost(int layer, float cost);
    // 0x0600004B  slot 65535  RVA 0x04F08DDC
    public float GetLayerCost(int layer);
    // 0x0600004C  slot 65535  RVA 0x04F08E2C
    public void SetAreaCost(int areaIndex, float areaCost);
    // 0x0600004D  slot 65535  RVA 0x04F08E8C
    public float GetAreaCost(int areaIndex);
    // 0x0600004E  slot 65535  RVA 0x04F08EDC
    public UnityEngine.Object get_navMeshOwner();
    // 0x0600004F  slot 65535  RVA 0x04F08F5C
    public int get_agentTypeID();
    // 0x06000050  slot 65535  RVA 0x04F08F9C
    public void set_agentTypeID(int value);
    // 0x06000051  slot 65535  RVA 0x04F08F1C
    private UnityEngine.Object GetOwnerInternal();
    // 0x06000052  slot 65535  RVA 0x04F08FEC
    public int get_walkableMask();
    // 0x06000053  slot 65535  RVA 0x04F0906C
    public void set_walkableMask(int value);
    // 0x06000054  slot 65535  RVA 0x04F0902C
    public int get_areaMask();
    // 0x06000055  slot 65535  RVA 0x04F090BC
    public void set_areaMask(int value);
    // 0x06000056  slot 65535  RVA 0x04F0910C
    public float get_speed();
    // 0x06000057  slot 65535  RVA 0x04F0914C
    public void set_speed(float value);
    // 0x06000058  slot 65535  RVA 0x04F0919C
    public float get_angularSpeed();
    // 0x06000059  slot 65535  RVA 0x04F091DC
    public void set_angularSpeed(float value);
    // 0x0600005A  slot 65535  RVA 0x04F0922C
    public float get_acceleration();
    // 0x0600005B  slot 65535  RVA 0x04F0926C
    public void set_acceleration(float value);
    // 0x0600005C  slot 65535  RVA 0x04F092BC
    public bool get_updatePosition();
    // 0x0600005D  slot 65535  RVA 0x04F092FC
    public void set_updatePosition(bool value);
    // 0x0600005E  slot 65535  RVA 0x04F0934C
    public bool get_updateRotation();
    // 0x0600005F  slot 65535  RVA 0x04F0938C
    public void set_updateRotation(bool value);
    // 0x06000060  slot 65535  RVA 0x04F093DC
    public bool get_updateUpAxis();
    // 0x06000061  slot 65535  RVA 0x04F0941C
    public void set_updateUpAxis(bool value);
    // 0x06000062  slot 65535  RVA 0x04F0946C
    public float get_radius();
    // 0x06000063  slot 65535  RVA 0x04F094AC
    public void set_radius(float value);
    // 0x06000064  slot 65535  RVA 0x04F094FC
    public float get_height();
    // 0x06000065  slot 65535  RVA 0x04F0953C
    public void set_height(float value);
    // 0x06000066  slot 65535  RVA 0x04F0958C
    public UnityEngine.AI.ObstacleAvoidanceType get_obstacleAvoidanceType();
    // 0x06000067  slot 65535  RVA 0x04F095CC
    public void set_obstacleAvoidanceType(UnityEngine.AI.ObstacleAvoidanceType value);
    // 0x06000068  slot 65535  RVA 0x04F0961C
    public int get_avoidancePriority();
    // 0x06000069  slot 65535  RVA 0x04F0965C
    public void set_avoidancePriority(int value);
    // 0x0600006A  slot 65535  RVA 0x04F096AC
    public bool get_isOnNavMesh();
    // 0x0600006B  slot 65535  RVA 0x04F096EC
    public void .ctor();
    // 0x0600006C  slot 65535  RVA 0x04F07804
    private bool SetDestination_Injected(UnityEngine.Vector3 target);
    // 0x0600006D  slot 65535  RVA 0x04F078B4
    private void get_destination_Injected(UnityEngine.Vector3 ret);
    // 0x0600006E  slot 65535  RVA 0x04F0795C
    private void set_destination_Injected(UnityEngine.Vector3 value);
    // 0x0600006F  slot 65535  RVA 0x04F07A9C
    private void get_velocity_Injected(UnityEngine.Vector3 ret);
    // 0x06000070  slot 65535  RVA 0x04F07B44
    private void set_velocity_Injected(UnityEngine.Vector3 value);
    // 0x06000071  slot 65535  RVA 0x04F07BF4
    private void get_nextPosition_Injected(UnityEngine.Vector3 ret);
    // 0x06000072  slot 65535  RVA 0x04F07C9C
    private void set_nextPosition_Injected(UnityEngine.Vector3 value);
    // 0x06000073  slot 65535  RVA 0x04F07D4C
    private void get_steeringTarget_Injected(UnityEngine.Vector3 ret);
    // 0x06000074  slot 65535  RVA 0x04F07DFC
    private void get_desiredVelocity_Injected(UnityEngine.Vector3 ret);
    // 0x06000075  slot 65535  RVA 0x04F0809C
    private void GetCurrentOffMeshLinkDataInternal_Injected(UnityEngine.AI.OffMeshLinkData ret);
    // 0x06000076  slot 65535  RVA 0x04F081DC
    private void GetNextOffMeshLinkDataInternal_Injected(UnityEngine.AI.OffMeshLinkData ret);
    // 0x06000077  slot 65535  RVA 0x04F0857C
    private void get_pathEndPosition_Injected(UnityEngine.Vector3 ret);
    // 0x06000078  slot 65535  RVA 0x04F08628
    private bool Warp_Injected(UnityEngine.Vector3 newPosition);
    // 0x06000079  slot 65535  RVA 0x04F086D0
    private void Move_Injected(UnityEngine.Vector3 offset);
    // 0x0600007A  slot 65535  RVA 0x04F08B6C
    private bool Raycast_Injected(UnityEngine.Vector3 targetPosition, UnityEngine.AI.NavMeshHit hit);
    // 0x0600007B  slot 65535  RVA 0x04F08CBC
    private bool CalculatePathInternal_Injected(UnityEngine.Vector3 targetPosition, UnityEngine.AI.NavMeshPath path);
    // 0x17000003
    public T destination { get; set; }
    // 0x17000004
    public T stoppingDistance { get; set; }
    // 0x17000005
    public T velocity { get; set; }
    // 0x17000006
    public T nextPosition { get; set; }
    // 0x17000007
    public T steeringTarget { get; set; }
    // 0x17000008
    public T desiredVelocity { get; set; }
    // 0x17000009
    public T remainingDistance { get; set; }
    // 0x1700000A
    public TProcessor baseOffset { get; set; }
    // 0x1700000B
    public FieldType isOnOffMeshLink { get; set; }
    // 0x1700000C
    public ReturnType currentOffMeshLinkData { get; set; }
    // 0x1700000D
    public FieldType nextOffMeshLinkData { get; set; }
    // 0x1700000E
    public ReturnType autoTraverseOffMeshLink { get; set; }
    // 0x1700000F
    public ReturnType autoBraking { get; set; }
    // 0x17000010
    public ReturnType autoRepath { get; set; }
    // 0x17000011
    public T hasPath { get; set; }
    // 0x17000012
    public FieldType pathPending { get; set; }
    // 0x17000013
    public FieldType isPathStale { get; set; }
    // 0x17000014
    public FieldType pathStatus { get; set; }
    // 0x17000015
    public FieldType pathEndPosition { get; set; }
    // 0x17000016
    public T isStopped { get; set; }
    // 0x17000017
    public T path { get; set; }
    // 0x17000018
    public T navMeshOwner { get; set; }
    // 0x17000019
    public T agentTypeID { get; set; }
    // 0x1700001A
    public T walkableMask { get; set; }
    // 0x1700001B
    public T areaMask { get; set; }
    // 0x1700001C
    public T speed { get; set; }
    // 0x1700001D
    public T angularSpeed { get; set; }
    // 0x1700001E
    public T acceleration { get; set; }
    // 0x1700001F
    public T updatePosition { get; set; }
    // 0x17000020
    public T updateRotation { get; set; }
    // 0x17000021
    public T updateUpAxis { get; set; }
    // 0x17000022
    public T radius { get; set; }
    // 0x17000023
    public T height { get; set; }
    // 0x17000024
    public T obstacleAvoidanceType { get; set; }
    // 0x17000025
    public T avoidancePriority { get; set; }
    // 0x17000026
    public T isOnNavMesh { get; set; }
  }
}

namespace UnityEngine.AI
{
  // token 0x02000009
  public sealed class NavMeshObstacle : UnityEngine.Behaviour
  {
    // 0x0600007C  slot 65535  RVA 0x04F0AC08
    public void set_center(UnityEngine.Vector3 value);
    // 0x0600007D  slot 65535  RVA 0x04F0ACB0
    public void set_size(UnityEngine.Vector3 value);
    // 0x0600007E  slot 65535  RVA 0x04F0AC60
    private void set_center_Injected(UnityEngine.Vector3 value);
    // 0x0600007F  slot 65535  RVA 0x04F0AD08
    private void set_size_Injected(UnityEngine.Vector3 value);
    // 0x17000027
    public void center { get; set; }
    // 0x17000028
    public void size { get; set; }
  }
}

namespace UnityEngine.AI
{
  // token 0x0200000A
  public sealed enum OffMeshLinkType
  {
    // 0x0400000D
    int value__;
    // 0x0400000E
    UnityEngine.AI.OffMeshLinkType LinkTypeManual;
    // 0x0400000F
    UnityEngine.AI.OffMeshLinkType LinkTypeDropDown;
    // 0x04000010
    UnityEngine.AI.OffMeshLinkType LinkTypeJumpAcross;
  }
}

namespace UnityEngine.AI
{
  // token 0x0200000B
  public sealed struct OffMeshLinkData
  {
    // 0x04000011
    int m_Valid;
    // 0x04000012
    int m_Activated;
    // 0x04000013
    int m_InstanceID;
    // 0x04000014
    UnityEngine.AI.OffMeshLinkType m_LinkType;
    // 0x04000015
    UnityEngine.Vector3 m_StartPos;
    // 0x04000016
    UnityEngine.Vector3 m_EndPos;
  }
}

namespace UnityEngine.AI
{
  // token 0x0200000C
  public sealed struct NavMeshHit
  {
    // 0x04000017
    UnityEngine.Vector3 m_Position;
    // 0x04000018
    UnityEngine.Vector3 m_Normal;
    // 0x04000019
    float m_Distance;
    // 0x0400001A
    int m_Mask;
    // 0x0400001B
    int m_Hit;
    // 0x06000080  slot 65535  RVA 0x04F0A9D0
    public UnityEngine.Vector3 get_position();
    // 0x06000081  slot 65535  RVA 0x04F0A9DC
    public UnityEngine.Vector3 get_normal();
    // 0x06000082  slot 65535  RVA 0x04F0A9E8
    public float get_distance();
    // 0x06000083  slot 65535  RVA 0x04F0A9F0
    public int get_mask();
    // 0x17000029
    public T position { get; set; }
    // 0x1700002A
    public T normal { get; set; }
    // 0x1700002B
    public T distance { get; set; }
    // 0x1700002C
    public T mask { get; set; }
  }
}

namespace UnityEngine.AI
{
  // token 0x0200000D
  public sealed struct NavMeshTriangulation
  {
    // 0x0400001C
    UnityEngine.Vector3[] vertices;
    // 0x0400001D
    int[] indices;
    // 0x0400001E
    int[] areas;
  }
}

namespace UnityEngine.AI
{
  // token 0x0200000E
  public sealed class NavMeshData
  {
    // 0x06000084  slot 65535  RVA 0x04F0A5C8
    public void .ctor();
    // 0x06000085  slot 65535  RVA 0x04F0A030
    public void .ctor(int agentTypeID);
    // 0x06000086  slot 65535  RVA 0x04F0A658
    private static void Internal_Create(UnityEngine.AI.NavMeshData mono, int agentTypeID);
    // 0x06000087  slot 65535  RVA 0x04F0A6A8
    public UnityEngine.Bounds get_sourceBounds();
    // 0x06000088  slot 65535  RVA 0x04F0A0CC
    public void set_position(UnityEngine.Vector3 value);
    // 0x06000089  slot 65535  RVA 0x04F0A124
    public void set_rotation(UnityEngine.Quaternion value);
    // 0x0600008A  slot 65535  RVA 0x04F0A714
    private void get_sourceBounds_Injected(UnityEngine.Bounds ret);
    // 0x0600008B  slot 65535  RVA 0x04F0A764
    private void set_position_Injected(UnityEngine.Vector3 value);
    // 0x0600008C  slot 65535  RVA 0x04F0A7B4
    private void set_rotation_Injected(UnityEngine.Quaternion value);
    // 0x1700002D
    public T sourceBounds { get; set; }
    // 0x1700002E
    public void position { get; set; }
    // 0x1700002F
    public void rotation { get; set; }
  }
}

namespace UnityEngine.AI
{
  // token 0x0200000F
  public sealed struct NavMeshDataInstance
  {
    // 0x0400001F
    int <id>k__BackingField;
    // 0x0600008D  slot 65535  RVA 0x04F0A804
    public bool get_valid();
    // 0x0600008E  slot 65535  RVA 0x04F0A858
    internal int get_id();
    // 0x0600008F  slot 65535  RVA 0x04F0A860
    internal void set_id(int value);
    // 0x06000090  slot 65535  RVA 0x04F0A868
    public void Remove();
    // 0x06000091  slot 65535  RVA 0x04F0A8A8
    public void set_owner(UnityEngine.Object value);
    // 0x17000030
    public T valid { get; set; }
    // 0x17000031
    public T id { get; set; }
    // 0x17000032
    public void owner { get; set; }
  }
}

namespace UnityEngine.AI
{
  // token 0x02000010
  public sealed struct NavMeshLinkData
  {
    // 0x04000020
    UnityEngine.Vector3 m_StartPosition;
    // 0x04000021
    UnityEngine.Vector3 m_EndPosition;
    // 0x04000022
    float m_CostModifier;
    // 0x04000023
    int m_Bidirectional;
    // 0x04000024
    float m_Width;
    // 0x04000025
    int m_Area;
    // 0x04000026
    int m_AgentTypeID;
    // 0x06000092  slot 65535  RVA 0x04F0A9F8
    public void set_startPosition(UnityEngine.Vector3 value);
    // 0x06000093  slot 65535  RVA 0x04F0AA04
    public void set_endPosition(UnityEngine.Vector3 value);
    // 0x06000094  slot 65535  RVA 0x04F0AA10
    public void set_costModifier(float value);
    // 0x06000095  slot 65535  RVA 0x04F0AA18
    public void set_bidirectional(bool value);
    // 0x06000096  slot 65535  RVA 0x04F0AA24
    public void set_width(float value);
    // 0x06000097  slot 65535  RVA 0x04F0AA2C
    public void set_area(int value);
    // 0x06000098  slot 65535  RVA 0x04F0AA34
    public void set_agentTypeID(int value);
    // 0x17000033
    public void startPosition { get; set; }
    // 0x17000034
    public void endPosition { get; set; }
    // 0x17000035
    public void costModifier { get; set; }
    // 0x17000036
    public void bidirectional { get; set; }
    // 0x17000037
    public void width { get; set; }
    // 0x17000038
    public void area { get; set; }
    // 0x17000039
    public void agentTypeID { get; set; }
  }
}

namespace UnityEngine.AI
{
  // token 0x02000011
  public sealed struct NavMeshLinkInstance
  {
    // 0x04000027
    int <id>k__BackingField;
    // 0x06000099  slot 65535  RVA 0x04F0AA3C
    public bool get_valid();
    // 0x0600009A  slot 65535  RVA 0x04F0AA90
    internal int get_id();
    // 0x0600009B  slot 65535  RVA 0x04F0AA98
    internal void set_id(int value);
    // 0x0600009C  slot 65535  RVA 0x04F0AAA0
    public void Remove();
    // 0x0600009D  slot 65535  RVA 0x04F0AAE0
    public void set_owner(UnityEngine.Object value);
    // 0x1700003A
    public T valid { get; set; }
    // 0x1700003B
    public T id { get; set; }
    // 0x1700003C
    public void owner { get; set; }
  }
}

namespace UnityEngine.AI
{
  // token 0x02000012
  public sealed struct NavMeshQueryFilter
  {
    // 0x04000028
    float[] <costs>k__BackingField;
    // 0x04000029
    int <areaMask>k__BackingField;
    // 0x0400002A
    int <agentTypeID>k__BackingField;
    // 0x0600009E  slot 65535  RVA 0x04F0B040
    internal float[] get_costs();
    // 0x0600009F  slot 65535  RVA 0x04F0B048
    public int get_areaMask();
    // 0x060000A0  slot 65535  RVA 0x04F0B050
    public int get_agentTypeID();
    // 0x1700003D
    public T costs { get; set; }
    // 0x1700003E
    public T areaMask { get; set; }
    // 0x1700003F
    public T agentTypeID { get; set; }
  }
}

  // token 0x02000014
  public sealed class OnNavMeshPreUpdate : System.MulticastDelegate
  {
    // 0x060000E5  slot 65535  RVA 0x04F0B058
    public void .ctor(object object, System.IntPtr method);
    // 0x060000E6  slot 13  RVA 0x04F05E10
    public virtual void Invoke();
    // 0x060000E7  slot 14  RVA 0x04F0B0B8
    public virtual System.IAsyncResult BeginInvoke(System.AsyncCallback callback, object object);
    // 0x060000E8  slot 15  RVA 0x04F0B0E4
    public virtual void EndInvoke(System.IAsyncResult result);
  }

namespace UnityEngine.AI
{
  // token 0x02000013
  public sealed interface NavMesh
  {
    // 0x0400002B
    int AllAreas;
    // 0x0400002C
    OnNavMeshPreUpdate onPreUpdate;
    // 0x060000A1  slot 65535  RVA 0x04F05DB4
    private static void Internal_CallOnNavMeshPreUpdate();
    // 0x060000A2  slot 65535  RVA 0x04F0601C
    public static bool Raycast(UnityEngine.Vector3 sourcePosition, UnityEngine.Vector3 targetPosition, UnityEngine.AI.NavMeshHit hit, int areaMask);
    // 0x060000A3  slot 65535  RVA 0x04F060FC
    public static bool CalculatePath(UnityEngine.Vector3 sourcePosition, UnityEngine.Vector3 targetPosition, int areaMask, UnityEngine.AI.NavMeshPath path);
    // 0x060000A4  slot 65535  RVA 0x04F061F0
    private static bool CalculatePathInternal(UnityEngine.Vector3 sourcePosition, UnityEngine.Vector3 targetPosition, int areaMask, UnityEngine.AI.NavMeshPath path);
    // 0x060000A5  slot 65535  RVA 0x04F062D0
    public static bool FindClosestEdge(UnityEngine.Vector3 sourcePosition, UnityEngine.AI.NavMeshHit hit, int areaMask);
    // 0x060000A6  slot 65535  RVA 0x04F06394
    public static bool SamplePosition(UnityEngine.Vector3 sourcePosition, UnityEngine.AI.NavMeshHit hit, float maxDistance, int areaMask);
    // 0x060000A7  slot 65535  RVA 0x04F06478
    public static void SetLayerCost(int layer, float cost);
    // 0x060000A8  slot 65535  RVA 0x04F064C8
    public static float GetLayerCost(int layer);
    // 0x060000A9  slot 65535  RVA 0x04F06508
    public static int GetNavMeshLayerFromName(string layerName);
    // 0x060000AA  slot 65535  RVA 0x04F06548
    public static void SetAreaCost(int areaIndex, float cost);
    // 0x060000AB  slot 65535  RVA 0x04F06598
    public static float GetAreaCost(int areaIndex);
    // 0x060000AC  slot 65535  RVA 0x04F065D8
    public static int GetAreaFromName(string areaName);
    // 0x060000AD  slot 65535  RVA 0x04F06618
    public static UnityEngine.AI.NavMeshTriangulation CalculateTriangulation();
    // 0x060000AE  slot 65535  RVA 0x04F066BC
    public static UnityEngine.AI.NavMeshTriangulation CalculateDetailedTriangulation();
    // 0x060000AF  slot 65535  RVA 0x04F06760
    public static void Triangulate(UnityEngine.Vector3[] vertices, int[] indices);
    // 0x060000B0  slot 65535  RVA 0x04F067C8
    public static void AddOffMeshLinks();
    // 0x060000B1  slot 65535  RVA 0x04F067CC
    public static void RestoreNavMesh();
    // 0x060000B2  slot 65535  RVA 0x04F067D0
    public static float get_avoidancePredictionTime();
    // 0x060000B3  slot 65535  RVA 0x04F06804
    public static void set_avoidancePredictionTime(float value);
    // 0x060000B4  slot 65535  RVA 0x04F06848
    public static int get_pathfindingIterationsPerFrame();
    // 0x060000B5  slot 65535  RVA 0x04F0687C
    public static void set_pathfindingIterationsPerFrame(int value);
    // 0x060000B6  slot 65535  RVA 0x04F068BC
    public static UnityEngine.AI.NavMeshDataInstance AddNavMeshData(UnityEngine.AI.NavMeshData navMeshData);
    // 0x060000B7  slot 65535  RVA 0x04F069E0
    public static UnityEngine.AI.NavMeshDataInstance AddNavMeshData(UnityEngine.AI.NavMeshData navMeshData, UnityEngine.Vector3 position, UnityEngine.Quaternion rotation);
    // 0x060000B8  slot 65535  RVA 0x04F06B60
    public static void RemoveNavMeshData(UnityEngine.AI.NavMeshDataInstance handle);
    // 0x060000B9  slot 65535  RVA 0x04F06BE0
    internal static bool IsValidNavMeshDataHandle(int handle);
    // 0x060000BA  slot 65535  RVA 0x04F06C20
    internal static bool IsValidLinkHandle(int handle);
    // 0x060000BB  slot 65535  RVA 0x04F06C60
    internal static UnityEngine.Object InternalGetOwner(int dataID);
    // 0x060000BC  slot 65535  RVA 0x04F06CA0
    internal static bool InternalSetOwner(int dataID, int ownerID);
    // 0x060000BD  slot 65535  RVA 0x04F06CF0
    internal static UnityEngine.Object InternalGetLinkOwner(int linkID);
    // 0x060000BE  slot 65535  RVA 0x04F06D30
    internal static bool InternalSetLinkOwner(int linkID, int ownerID);
    // 0x060000BF  slot 65535  RVA 0x04F069A0
    internal static int AddNavMeshDataInternal(UnityEngine.AI.NavMeshData navMeshData);
    // 0x060000C0  slot 65535  RVA 0x04F06AFC
    internal static int AddNavMeshDataTransformedInternal(UnityEngine.AI.NavMeshData navMeshData, UnityEngine.Vector3 position, UnityEngine.Quaternion rotation);
    // 0x060000C1  slot 65535  RVA 0x04F06BA0
    internal static void RemoveNavMeshDataInternal(int handle);
    // 0x060000C2  slot 65535  RVA 0x04F06DD8
    public static UnityEngine.AI.NavMeshLinkInstance AddLink(UnityEngine.AI.NavMeshLinkData link);
    // 0x060000C3  slot 65535  RVA 0x04F06EC8
    public static UnityEngine.AI.NavMeshLinkInstance AddLink(UnityEngine.AI.NavMeshLinkData link, UnityEngine.Vector3 position, UnityEngine.Quaternion rotation);
    // 0x060000C4  slot 65535  RVA 0x04F06EFC
    public static void RemoveLink(UnityEngine.AI.NavMeshLinkInstance handle);
    // 0x060000C5  slot 65535  RVA 0x04F06E64
    internal static int AddLinkInternal(UnityEngine.AI.NavMeshLinkData link, UnityEngine.Vector3 position, UnityEngine.Quaternion rotation);
    // 0x060000C6  slot 65535  RVA 0x04F06F3C
    internal static void RemoveLinkInternal(int handle);
    // 0x060000C7  slot 65535  RVA 0x04F06FD4
    public static bool SamplePosition(UnityEngine.Vector3 sourcePosition, UnityEngine.AI.NavMeshHit hit, float maxDistance, UnityEngine.AI.NavMeshQueryFilter filter);
    // 0x060000C8  slot 65535  RVA 0x04F06FDC
    private static bool SamplePositionFilter(UnityEngine.Vector3 sourcePosition, UnityEngine.AI.NavMeshHit hit, float maxDistance, int type, int mask);
    // 0x060000C9  slot 65535  RVA 0x04F070D8
    public static bool FindClosestEdge(UnityEngine.Vector3 sourcePosition, UnityEngine.AI.NavMeshHit hit, UnityEngine.AI.NavMeshQueryFilter filter);
    // 0x060000CA  slot 65535  RVA 0x04F070E0
    private static bool FindClosestEdgeFilter(UnityEngine.Vector3 sourcePosition, UnityEngine.AI.NavMeshHit hit, int type, int mask);
    // 0x060000CB  slot 65535  RVA 0x04F071BC
    public static bool Raycast(UnityEngine.Vector3 sourcePosition, UnityEngine.Vector3 targetPosition, UnityEngine.AI.NavMeshHit hit, UnityEngine.AI.NavMeshQueryFilter filter);
    // 0x060000CC  slot 65535  RVA 0x04F071C4
    private static bool RaycastFilter(UnityEngine.Vector3 sourcePosition, UnityEngine.Vector3 targetPosition, UnityEngine.AI.NavMeshHit hit, int type, int mask);
    // 0x060000CD  slot 65535  RVA 0x04F072B4
    public static bool CalculatePath(UnityEngine.Vector3 sourcePosition, UnityEngine.Vector3 targetPosition, UnityEngine.AI.NavMeshQueryFilter filter, UnityEngine.AI.NavMeshPath path);
    // 0x060000CE  slot 65535  RVA 0x04F07378
    private static bool CalculatePathFilterInternal(UnityEngine.Vector3 sourcePosition, UnityEngine.Vector3 targetPosition, UnityEngine.AI.NavMeshPath path, int type, int mask, float[] costs);
    // 0x060000CF  slot 65535  RVA 0x04F07488
    public static UnityEngine.AI.NavMeshBuildSettings CreateSettings();
    // 0x060000D0  slot 65535  RVA 0x04F07530
    public static void RemoveSettings(int agentTypeID);
    // 0x060000D1  slot 65535  RVA 0x04F07570
    public static UnityEngine.AI.NavMeshBuildSettings GetSettingsByID(int agentTypeID);
    // 0x060000D2  slot 65535  RVA 0x04F07638
    public static int GetSettingsCount();
    // 0x060000D3  slot 65535  RVA 0x04F0766C
    public static UnityEngine.AI.NavMeshBuildSettings GetSettingsByIndex(int index);
    // 0x060000D4  slot 65535  RVA 0x04F07734
    public static string GetSettingsNameFromID(int agentTypeID);
    // 0x060000D5  slot 65535  RVA 0x04F07774
    public static void RemoveAllNavMeshData();
    // 0x060000D6  slot 65535  RVA 0x04F06094
    private static bool Raycast_Injected(UnityEngine.Vector3 sourcePosition, UnityEngine.Vector3 targetPosition, UnityEngine.AI.NavMeshHit hit, int areaMask);
    // 0x060000D7  slot 65535  RVA 0x04F06268
    private static bool CalculatePathInternal_Injected(UnityEngine.Vector3 sourcePosition, UnityEngine.Vector3 targetPosition, int areaMask, UnityEngine.AI.NavMeshPath path);
    // 0x060000D8  slot 65535  RVA 0x04F0633C
    private static bool FindClosestEdge_Injected(UnityEngine.Vector3 sourcePosition, UnityEngine.AI.NavMeshHit hit, int areaMask);
    // 0x060000D9  slot 65535  RVA 0x04F06410
    private static bool SamplePosition_Injected(UnityEngine.Vector3 sourcePosition, UnityEngine.AI.NavMeshHit hit, float maxDistance, int areaMask);
    // 0x060000DA  slot 65535  RVA 0x04F0667C
    private static void CalculateTriangulation_Injected(UnityEngine.AI.NavMeshTriangulation ret);
    // 0x060000DB  slot 65535  RVA 0x04F06720
    private static void CalculateDetailedTriangulation_Injected(UnityEngine.AI.NavMeshTriangulation ret);
    // 0x060000DC  slot 65535  RVA 0x04F06D80
    private static int AddNavMeshDataTransformedInternal_Injected(UnityEngine.AI.NavMeshData navMeshData, UnityEngine.Vector3 position, UnityEngine.Quaternion rotation);
    // 0x060000DD  slot 65535  RVA 0x04F06F7C
    private static int AddLinkInternal_Injected(UnityEngine.AI.NavMeshLinkData link, UnityEngine.Vector3 position, UnityEngine.Quaternion rotation);
    // 0x060000DE  slot 65535  RVA 0x04F07060
    private static bool SamplePositionFilter_Injected(UnityEngine.Vector3 sourcePosition, UnityEngine.AI.NavMeshHit hit, float maxDistance, int type, int mask);
    // 0x060000DF  slot 65535  RVA 0x04F07154
    private static bool FindClosestEdgeFilter_Injected(UnityEngine.Vector3 sourcePosition, UnityEngine.AI.NavMeshHit hit, int type, int mask);
    // 0x060000E0  slot 65535  RVA 0x04F07244
    private static bool RaycastFilter_Injected(UnityEngine.Vector3 sourcePosition, UnityEngine.Vector3 targetPosition, UnityEngine.AI.NavMeshHit hit, int type, int mask);
    // 0x060000E1  slot 65535  RVA 0x04F07408
    private static bool CalculatePathFilterInternal_Injected(UnityEngine.Vector3 sourcePosition, UnityEngine.Vector3 targetPosition, UnityEngine.AI.NavMeshPath path, int type, int mask, float[] costs);
    // 0x060000E2  slot 65535  RVA 0x04F074F0
    private static void CreateSettings_Injected(UnityEngine.AI.NavMeshBuildSettings ret);
    // 0x060000E3  slot 65535  RVA 0x04F075E8
    private static void GetSettingsByID_Injected(int agentTypeID, UnityEngine.AI.NavMeshBuildSettings ret);
    // 0x060000E4  slot 65535  RVA 0x04F076E4
    private static void GetSettingsByIndex_Injected(int index, UnityEngine.AI.NavMeshBuildSettings ret);
    // 0x17000040
    public FieldType avoidancePredictionTime { get; set; }
    // 0x17000041
    public FieldType pathfindingIterationsPerFrame { get; set; }
  }
}

namespace UnityEngine.AI
{
  // token 0x02000015
  public sealed enum NavMeshBuildSourceShape
  {
    // 0x0400002D
    int value__;
    // 0x0400002E
    UnityEngine.AI.NavMeshBuildSourceShape Mesh;
    // 0x0400002F
    UnityEngine.AI.NavMeshBuildSourceShape Terrain;
    // 0x04000030
    UnityEngine.AI.NavMeshBuildSourceShape Box;
    // 0x04000031
    UnityEngine.AI.NavMeshBuildSourceShape Sphere;
    // 0x04000032
    UnityEngine.AI.NavMeshBuildSourceShape Capsule;
    // 0x04000033
    UnityEngine.AI.NavMeshBuildSourceShape ModifierBox;
  }
}

namespace UnityEngine.AI
{
  // token 0x02000016
  public sealed enum NavMeshCollectGeometry
  {
    // 0x04000034
    int value__;
    // 0x04000035
    UnityEngine.AI.NavMeshCollectGeometry RenderMeshes;
    // 0x04000036
    UnityEngine.AI.NavMeshCollectGeometry PhysicsColliders;
  }
}

namespace UnityEngine.AI
{
  // token 0x02000017
  public sealed struct NavMeshBuildSource
  {
    // 0x04000037
    UnityEngine.Matrix4x4 m_Transform;
    // 0x04000038
    UnityEngine.Vector3 m_Size;
    // 0x04000039
    UnityEngine.AI.NavMeshBuildSourceShape m_Shape;
    // 0x0400003A
    int m_Area;
    // 0x0400003B
    int m_InstanceID;
    // 0x0400003C
    int m_ComponentID;
    // 0x060000E9  slot 65535  RVA 0x04F097E8
    public UnityEngine.Matrix4x4 get_transform();
    // 0x060000EA  slot 65535  RVA 0x04F097FC
    public void set_transform(UnityEngine.Matrix4x4 value);
    // 0x060000EB  slot 65535  RVA 0x04F09810
    public UnityEngine.Vector3 get_size();
    // 0x060000EC  slot 65535  RVA 0x04F0981C
    public void set_size(UnityEngine.Vector3 value);
    // 0x060000ED  slot 65535  RVA 0x04F09828
    public UnityEngine.AI.NavMeshBuildSourceShape get_shape();
    // 0x060000EE  slot 65535  RVA 0x04F09830
    public void set_shape(UnityEngine.AI.NavMeshBuildSourceShape value);
    // 0x060000EF  slot 65535  RVA 0x04F09838
    public void set_area(int value);
    // 0x060000F0  slot 65535  RVA 0x04F09840
    public UnityEngine.Object get_sourceObject();
    // 0x060000F1  slot 65535  RVA 0x04F098C0
    public void set_sourceObject(UnityEngine.Object value);
    // 0x060000F2  slot 65535  RVA 0x04F0995C
    public UnityEngine.Component get_component();
    // 0x060000F3  slot 65535  RVA 0x04F0999C
    private static UnityEngine.Component InternalGetComponent(int instanceID);
    // 0x060000F4  slot 65535  RVA 0x04F09880
    private static UnityEngine.Object InternalGetObject(int instanceID);
    // 0x17000042
    public T transform { get; set; }
    // 0x17000043
    public T size { get; set; }
    // 0x17000044
    public T shape { get; set; }
    // 0x17000045
    public void area { get; set; }
    // 0x17000046
    public T sourceObject { get; set; }
    // 0x17000047
    public T component { get; set; }
  }
}

namespace UnityEngine.AI
{
  // token 0x02000018
  public sealed struct NavMeshBuildMarkup
  {
    // 0x0400003D
    int m_OverrideArea;
    // 0x0400003E
    int m_Area;
    // 0x0400003F
    int m_IgnoreFromBuild;
    // 0x04000040
    int m_InstanceID;
    // 0x060000F5  slot 65535  RVA 0x04F096F4
    public void set_overrideArea(bool value);
    // 0x060000F6  slot 65535  RVA 0x04F09700
    public void set_area(int value);
    // 0x060000F7  slot 65535  RVA 0x04F09708
    public void set_ignoreFromBuild(bool value);
    // 0x060000F8  slot 65535  RVA 0x04F09714
    public void set_root(UnityEngine.Transform value);
    // 0x17000048
    public void overrideArea { get; set; }
    // 0x17000049
    public void area { get; set; }
    // 0x1700004A
    public void ignoreFromBuild { get; set; }
    // 0x1700004B
    public void root { get; set; }
  }
}

namespace UnityEngine.AI
{
  // token 0x02000019
  public sealed struct NavMeshBuildSettings
  {
    // 0x04000041
    int m_AgentTypeID;
    // 0x04000042
    float m_AgentRadius;
    // 0x04000043
    float m_AgentHeight;
    // 0x04000044
    float m_AgentSlope;
    // 0x04000045
    float m_AgentClimb;
    // 0x04000046
    float m_LedgeDropHeight;
    // 0x04000047
    float m_MaxJumpAcrossDistance;
    // 0x04000048
    float m_MinRegionArea;
    // 0x04000049
    int m_OverrideVoxelSize;
    // 0x0400004A
    float m_VoxelSize;
    // 0x0400004B
    int m_OverrideTileSize;
    // 0x0400004C
    int m_TileSize;
    // 0x0400004D
    int m_AccuratePlacement;
    // 0x0400004E
    uint m_MaxJobWorkers;
    // 0x0400004F
    int m_PreserveTilesOutsideBounds;
    // 0x04000050
    UnityEngine.AI.NavMeshBuildDebugSettings m_Debug;
    // 0x060000F9  slot 65535  RVA 0x04F097B0
    public int get_agentTypeID();
    // 0x060000FA  slot 65535  RVA 0x04F097B8
    public void set_agentTypeID(int value);
    // 0x060000FB  slot 65535  RVA 0x04F097C0
    public void set_overrideVoxelSize(bool value);
    // 0x060000FC  slot 65535  RVA 0x04F097CC
    public void set_voxelSize(float value);
    // 0x060000FD  slot 65535  RVA 0x04F097D4
    public void set_overrideTileSize(bool value);
    // 0x060000FE  slot 65535  RVA 0x04F097E0
    public void set_tileSize(int value);
    // 0x1700004C
    public T agentTypeID { get; set; }
    // 0x1700004D
    public void overrideVoxelSize { get; set; }
    // 0x1700004E
    public void voxelSize { get; set; }
    // 0x1700004F
    public void overrideTileSize { get; set; }
    // 0x17000050
    public void tileSize { get; set; }
  }
}

namespace UnityEngine.AI
{
  // token 0x0200001A
  public sealed struct NavMeshBuildDebugSettings
  {
    // 0x04000051
    byte m_Flags;
  }
}