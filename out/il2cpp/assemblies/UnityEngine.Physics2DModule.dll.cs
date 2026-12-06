// UnityEngine.Physics2DModule.dll (24 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace UnityEngine
{
  // token 0x02000002
  public sealed struct PhysicsScene2D
  {
    // 0x04000001
    int m_Handle;
    // 0x06000001  slot 3  RVA 0x048C2A50
    public virtual string ToString();
    // 0x06000002  slot 2  RVA 0x048C2B40
    public virtual int GetHashCode();
    // 0x06000003  slot 0  RVA 0x048C2B48
    public virtual bool Equals(object other);
    // 0x06000004  slot 4  RVA 0x048C2BCC
    public virtual sealed bool Equals(UnityEngine.PhysicsScene2D other);
    // 0x06000005  slot 65535  RVA 0x048B5878
    public UnityEngine.RaycastHit2D Linecast(UnityEngine.Vector2 start, UnityEngine.Vector2 end, int layerMask);
    // 0x06000006  slot 65535  RVA 0x048B5A68
    public UnityEngine.RaycastHit2D Linecast(UnityEngine.Vector2 start, UnityEngine.Vector2 end, UnityEngine.ContactFilter2D contactFilter);
    // 0x06000007  slot 65535  RVA 0x048C2BDC
    private static UnityEngine.RaycastHit2D Linecast_Internal(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 start, UnityEngine.Vector2 end, UnityEngine.ContactFilter2D contactFilter);
    // 0x06000008  slot 65535  RVA 0x048B6444
    public int Linecast(UnityEngine.Vector2 start, UnityEngine.Vector2 end, UnityEngine.RaycastHit2D[] results, int layerMask);
    // 0x06000009  slot 65535  RVA 0x048B5DF8
    public int Linecast(UnityEngine.Vector2 start, UnityEngine.Vector2 end, UnityEngine.ContactFilter2D contactFilter, UnityEngine.RaycastHit2D[] results);
    // 0x0600000A  slot 65535  RVA 0x048C2CE4
    private static int LinecastArray_Internal(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 start, UnityEngine.Vector2 end, UnityEngine.ContactFilter2D contactFilter, UnityEngine.RaycastHit2D[] results);
    // 0x0600000B  slot 65535  RVA 0x048B5EEC
    public int Linecast(UnityEngine.Vector2 start, UnityEngine.Vector2 end, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.RaycastHit2D> results);
    // 0x0600000C  slot 65535  RVA 0x048C2DC8
    private static int LinecastNonAllocList_Internal(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 start, UnityEngine.Vector2 end, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.RaycastHit2D> results);
    // 0x0600000D  slot 65535  RVA 0x048B687C
    public UnityEngine.RaycastHit2D Raycast(UnityEngine.Vector2 origin, UnityEngine.Vector2 direction, float distance, int layerMask);
    // 0x0600000E  slot 65535  RVA 0x048B6B6C
    public UnityEngine.RaycastHit2D Raycast(UnityEngine.Vector2 origin, UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter);
    // 0x0600000F  slot 65535  RVA 0x048C2EAC
    private static UnityEngine.RaycastHit2D Raycast_Internal(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 origin, UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter);
    // 0x06000010  slot 65535  RVA 0x048B71D8
    public int Raycast(UnityEngine.Vector2 origin, UnityEngine.Vector2 direction, float distance, UnityEngine.RaycastHit2D[] results, int layerMask);
    // 0x06000011  slot 65535  RVA 0x048B6F1C
    public int Raycast(UnityEngine.Vector2 origin, UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter, UnityEngine.RaycastHit2D[] results);
    // 0x06000012  slot 65535  RVA 0x048C2FCC
    private static int RaycastArray_Internal(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 origin, UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter, UnityEngine.RaycastHit2D[] results);
    // 0x06000013  slot 65535  RVA 0x048B70F0
    public int Raycast(UnityEngine.Vector2 origin, UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.RaycastHit2D> results);
    // 0x06000014  slot 65535  RVA 0x048C30D0
    private static int RaycastList_Internal(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 origin, UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.RaycastHit2D> results);
    // 0x06000015  slot 65535  RVA 0x048B7CC8
    public UnityEngine.RaycastHit2D CircleCast(UnityEngine.Vector2 origin, float radius, UnityEngine.Vector2 direction, float distance, int layerMask);
    // 0x06000016  slot 65535  RVA 0x048B7FC8
    public UnityEngine.RaycastHit2D CircleCast(UnityEngine.Vector2 origin, float radius, UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter);
    // 0x06000017  slot 65535  RVA 0x048C31D4
    private static UnityEngine.RaycastHit2D CircleCast_Internal(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 origin, float radius, UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter);
    // 0x06000018  slot 65535  RVA 0x048B8C68
    public int CircleCast(UnityEngine.Vector2 origin, float radius, UnityEngine.Vector2 direction, float distance, UnityEngine.RaycastHit2D[] results, int layerMask);
    // 0x06000019  slot 65535  RVA 0x048B83A0
    public int CircleCast(UnityEngine.Vector2 origin, float radius, UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter, UnityEngine.RaycastHit2D[] results);
    // 0x0600001A  slot 65535  RVA 0x048C330C
    private static int CircleCastArray_Internal(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 origin, float radius, UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter, UnityEngine.RaycastHit2D[] results);
    // 0x0600001B  slot 65535  RVA 0x048B8584
    public int CircleCast(UnityEngine.Vector2 origin, float radius, UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.RaycastHit2D> results);
    // 0x0600001C  slot 65535  RVA 0x048C3420
    private static int CircleCastList_Internal(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 origin, float radius, UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.RaycastHit2D> results);
    // 0x0600001D  slot 65535  RVA 0x048B91F4
    public UnityEngine.RaycastHit2D BoxCast(UnityEngine.Vector2 origin, UnityEngine.Vector2 size, float angle, UnityEngine.Vector2 direction, float distance, int layerMask);
    // 0x0600001E  slot 65535  RVA 0x048B953C
    public UnityEngine.RaycastHit2D BoxCast(UnityEngine.Vector2 origin, UnityEngine.Vector2 size, float angle, UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter);
    // 0x0600001F  slot 65535  RVA 0x048C3534
    private static UnityEngine.RaycastHit2D BoxCast_Internal(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 origin, UnityEngine.Vector2 size, float angle, UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter);
    // 0x06000020  slot 65535  RVA 0x048BA2C4
    public int BoxCast(UnityEngine.Vector2 origin, UnityEngine.Vector2 size, float angle, UnityEngine.Vector2 direction, float distance, UnityEngine.RaycastHit2D[] results, int layerMask);
    // 0x06000021  slot 65535  RVA 0x048B9944
    public int BoxCast(UnityEngine.Vector2 origin, UnityEngine.Vector2 size, float angle, UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter, UnityEngine.RaycastHit2D[] results);
    // 0x06000022  slot 65535  RVA 0x048C367C
    private static int BoxCastArray_Internal(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 origin, UnityEngine.Vector2 size, float angle, UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter, UnityEngine.RaycastHit2D[] results);
    // 0x06000023  slot 65535  RVA 0x048B9B58
    public int BoxCast(UnityEngine.Vector2 origin, UnityEngine.Vector2 size, float angle, UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.RaycastHit2D> results);
    // 0x06000024  slot 65535  RVA 0x048C37A8
    private static int BoxCastList_Internal(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 origin, UnityEngine.Vector2 size, float angle, UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.RaycastHit2D> results);
    // 0x06000025  slot 65535  RVA 0x048BA8B8
    public UnityEngine.RaycastHit2D CapsuleCast(UnityEngine.Vector2 origin, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D capsuleDirection, float angle, UnityEngine.Vector2 direction, float distance, int layerMask);
    // 0x06000026  slot 65535  RVA 0x048BAC38
    public UnityEngine.RaycastHit2D CapsuleCast(UnityEngine.Vector2 origin, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D capsuleDirection, float angle, UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter);
    // 0x06000027  slot 65535  RVA 0x048C38D4
    private static UnityEngine.RaycastHit2D CapsuleCast_Internal(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 origin, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D capsuleDirection, float angle, UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter);
    // 0x06000028  slot 65535  RVA 0x048BBA70
    public int CapsuleCast(UnityEngine.Vector2 origin, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D capsuleDirection, float angle, UnityEngine.Vector2 direction, float distance, UnityEngine.RaycastHit2D[] results, int layerMask);
    // 0x06000029  slot 65535  RVA 0x048BB068
    public int CapsuleCast(UnityEngine.Vector2 origin, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D capsuleDirection, float angle, UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter, UnityEngine.RaycastHit2D[] results);
    // 0x0600002A  slot 65535  RVA 0x048C3A34
    private static int CapsuleCastArray_Internal(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 origin, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D capsuleDirection, float angle, UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter, UnityEngine.RaycastHit2D[] results);
    // 0x0600002B  slot 65535  RVA 0x048BB28C
    public int CapsuleCast(UnityEngine.Vector2 origin, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D capsuleDirection, float angle, UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.RaycastHit2D> results);
    // 0x0600002C  slot 65535  RVA 0x048C3B70
    private static int CapsuleCastList_Internal(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 origin, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D capsuleDirection, float angle, UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.RaycastHit2D> results);
    // 0x0600002D  slot 65535  RVA 0x048BC054
    public UnityEngine.RaycastHit2D GetRayIntersection(UnityEngine.Ray ray, float distance, int layerMask);
    // 0x0600002E  slot 65535  RVA 0x048C3CAC
    private static UnityEngine.RaycastHit2D GetRayIntersection_Internal(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector3 origin, UnityEngine.Vector3 direction, float distance, int layerMask);
    // 0x0600002F  slot 65535  RVA 0x048BC6BC
    public int GetRayIntersection(UnityEngine.Ray ray, float distance, UnityEngine.RaycastHit2D[] results, int layerMask);
    // 0x06000030  slot 65535  RVA 0x048C3DD4
    private static int GetRayIntersectionArray_Internal(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector3 origin, UnityEngine.Vector3 direction, float distance, int layerMask, UnityEngine.RaycastHit2D[] results);
    // 0x06000031  slot 65535  RVA 0x048BC92C
    public UnityEngine.Collider2D OverlapPoint(UnityEngine.Vector2 point, int layerMask);
    // 0x06000032  slot 65535  RVA 0x048BCA6C
    public UnityEngine.Collider2D OverlapPoint(UnityEngine.Vector2 point, UnityEngine.ContactFilter2D contactFilter);
    // 0x06000033  slot 65535  RVA 0x048C3EE0
    private static UnityEngine.Collider2D OverlapPoint_Internal(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 point, UnityEngine.ContactFilter2D contactFilter);
    // 0x06000034  slot 65535  RVA 0x048BD27C
    public int OverlapPoint(UnityEngine.Vector2 point, UnityEngine.Collider2D[] results, int layerMask);
    // 0x06000035  slot 65535  RVA 0x048BCCD8
    public int OverlapPoint(UnityEngine.Vector2 point, UnityEngine.ContactFilter2D contactFilter, UnityEngine.Collider2D[] results);
    // 0x06000036  slot 65535  RVA 0x048C3F94
    private static int OverlapPointArray_Internal(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 point, UnityEngine.ContactFilter2D contactFilter, UnityEngine.Collider2D[] results);
    // 0x06000037  slot 65535  RVA 0x048BCDB4
    public int OverlapPoint(UnityEngine.Vector2 point, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.Collider2D> results);
    // 0x06000038  slot 65535  RVA 0x048C4068
    private static int OverlapPointList_Internal(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 point, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.Collider2D> results);
    // 0x06000039  slot 65535  RVA 0x048BD620
    public UnityEngine.Collider2D OverlapCircle(UnityEngine.Vector2 point, float radius, int layerMask);
    // 0x0600003A  slot 65535  RVA 0x048BD780
    public UnityEngine.Collider2D OverlapCircle(UnityEngine.Vector2 point, float radius, UnityEngine.ContactFilter2D contactFilter);
    // 0x0600003B  slot 65535  RVA 0x048C413C
    private static UnityEngine.Collider2D OverlapCircle_Internal(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 point, float radius, UnityEngine.ContactFilter2D contactFilter);
    // 0x0600003C  slot 65535  RVA 0x048BE028
    public int OverlapCircle(UnityEngine.Vector2 point, float radius, UnityEngine.Collider2D[] results, int layerMask);
    // 0x0600003D  slot 65535  RVA 0x048BDA14
    public int OverlapCircle(UnityEngine.Vector2 point, float radius, UnityEngine.ContactFilter2D contactFilter, UnityEngine.Collider2D[] results);
    // 0x0600003E  slot 65535  RVA 0x048C4210
    private static int OverlapCircleArray_Internal(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 point, float radius, UnityEngine.ContactFilter2D contactFilter, UnityEngine.Collider2D[] results);
    // 0x0600003F  slot 65535  RVA 0x048BDB00
    public int OverlapCircle(UnityEngine.Vector2 point, float radius, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.Collider2D> results);
    // 0x06000040  slot 65535  RVA 0x048C4304
    private static int OverlapCircleList_Internal(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 point, float radius, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.Collider2D> results);
    // 0x06000041  slot 65535  RVA 0x048BE41C
    public UnityEngine.Collider2D OverlapBox(UnityEngine.Vector2 point, UnityEngine.Vector2 size, float angle, int layerMask);
    // 0x06000042  slot 65535  RVA 0x048BE5AC
    public UnityEngine.Collider2D OverlapBox(UnityEngine.Vector2 point, UnityEngine.Vector2 size, float angle, UnityEngine.ContactFilter2D contactFilter);
    // 0x06000043  slot 65535  RVA 0x048C43F8
    private static UnityEngine.Collider2D OverlapBox_Internal(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 point, UnityEngine.Vector2 size, float angle, UnityEngine.ContactFilter2D contactFilter);
    // 0x06000044  slot 65535  RVA 0x048BEF44
    public int OverlapBox(UnityEngine.Vector2 point, UnityEngine.Vector2 size, float angle, UnityEngine.Collider2D[] results, int layerMask);
    // 0x06000045  slot 65535  RVA 0x048BE888
    public int OverlapBox(UnityEngine.Vector2 point, UnityEngine.Vector2 size, float angle, UnityEngine.ContactFilter2D contactFilter, UnityEngine.Collider2D[] results);
    // 0x06000046  slot 65535  RVA 0x048C44E4
    private static int OverlapBoxArray_Internal(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 point, UnityEngine.Vector2 size, float angle, UnityEngine.ContactFilter2D contactFilter, UnityEngine.Collider2D[] results);
    // 0x06000047  slot 65535  RVA 0x048BE98C
    public int OverlapBox(UnityEngine.Vector2 point, UnityEngine.Vector2 size, float angle, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.Collider2D> results);
    // 0x06000048  slot 65535  RVA 0x048C45E8
    private static int OverlapBoxList_Internal(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 point, UnityEngine.Vector2 size, float angle, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.Collider2D> results);
    // 0x06000049  slot 65535  RVA 0x048BF380
    public UnityEngine.Collider2D OverlapArea(UnityEngine.Vector2 pointA, UnityEngine.Vector2 pointB, int layerMask);
    // 0x0600004A  slot 65535  RVA 0x048BF4F8
    public UnityEngine.Collider2D OverlapArea(UnityEngine.Vector2 pointA, UnityEngine.Vector2 pointB, UnityEngine.ContactFilter2D contactFilter);
    // 0x0600004B  slot 65535  RVA 0x048C46EC
    private UnityEngine.Collider2D OverlapAreaToBoxArray_Internal(UnityEngine.Vector2 pointA, UnityEngine.Vector2 pointB, UnityEngine.ContactFilter2D contactFilter);
    // 0x0600004C  slot 65535  RVA 0x048BFD38
    public int OverlapArea(UnityEngine.Vector2 pointA, UnityEngine.Vector2 pointB, UnityEngine.Collider2D[] results, int layerMask);
    // 0x0600004D  slot 65535  RVA 0x048BF7C0
    public int OverlapArea(UnityEngine.Vector2 pointA, UnityEngine.Vector2 pointB, UnityEngine.ContactFilter2D contactFilter, UnityEngine.Collider2D[] results);
    // 0x0600004E  slot 65535  RVA 0x048C47DC
    private int OverlapAreaToBoxArray_Internal(UnityEngine.Vector2 pointA, UnityEngine.Vector2 pointB, UnityEngine.ContactFilter2D contactFilter, UnityEngine.Collider2D[] results);
    // 0x0600004F  slot 65535  RVA 0x048BF8B8
    public int OverlapArea(UnityEngine.Vector2 pointA, UnityEngine.Vector2 pointB, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.Collider2D> results);
    // 0x06000050  slot 65535  RVA 0x048C48D4
    private int OverlapAreaToBoxList_Internal(UnityEngine.Vector2 pointA, UnityEngine.Vector2 pointB, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.Collider2D> results);
    // 0x06000051  slot 65535  RVA 0x048C016C
    public UnityEngine.Collider2D OverlapCapsule(UnityEngine.Vector2 point, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D direction, float angle, int layerMask);
    // 0x06000052  slot 65535  RVA 0x048C0314
    public UnityEngine.Collider2D OverlapCapsule(UnityEngine.Vector2 point, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D direction, float angle, UnityEngine.ContactFilter2D contactFilter);
    // 0x06000053  slot 65535  RVA 0x048C49CC
    private static UnityEngine.Collider2D OverlapCapsule_Internal(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 point, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D direction, float angle, UnityEngine.ContactFilter2D contactFilter);
    // 0x06000054  slot 65535  RVA 0x048C0D44
    public int OverlapCapsule(UnityEngine.Vector2 point, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D direction, float angle, UnityEngine.Collider2D[] results, int layerMask);
    // 0x06000055  slot 65535  RVA 0x048C0618
    public int OverlapCapsule(UnityEngine.Vector2 point, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D direction, float angle, UnityEngine.ContactFilter2D contactFilter, UnityEngine.Collider2D[] results);
    // 0x06000056  slot 65535  RVA 0x048C4AD0
    private static int OverlapCapsuleArray_Internal(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 point, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D direction, float angle, UnityEngine.ContactFilter2D contactFilter, UnityEngine.Collider2D[] results);
    // 0x06000057  slot 65535  RVA 0x048C0724
    public int OverlapCapsule(UnityEngine.Vector2 point, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D direction, float angle, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.Collider2D> results);
    // 0x06000058  slot 65535  RVA 0x048C4BEC
    private static int OverlapCapsuleList_Internal(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 point, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D direction, float angle, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.Collider2D> results);
    // 0x06000059  slot 65535  RVA 0x048B0CE0
    public static int OverlapCollider(UnityEngine.Collider2D collider, UnityEngine.ContactFilter2D contactFilter, UnityEngine.Collider2D[] results);
    // 0x0600005A  slot 65535  RVA 0x048C4D08
    private static int OverlapColliderArray_Internal(UnityEngine.Collider2D collider, UnityEngine.ContactFilter2D contactFilter, UnityEngine.Collider2D[] results);
    // 0x0600005B  slot 65535  RVA 0x048B0DC0
    public static int OverlapCollider(UnityEngine.Collider2D collider, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.Collider2D> results);
    // 0x0600005C  slot 65535  RVA 0x048C4DB8
    private static int OverlapColliderList_Internal(UnityEngine.Collider2D collider, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.Collider2D> results);
    // 0x0600005D  slot 65535  RVA 0x048C2C74
    private static void Linecast_Internal_Injected(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 start, UnityEngine.Vector2 end, UnityEngine.ContactFilter2D contactFilter, UnityEngine.RaycastHit2D ret);
    // 0x0600005E  slot 65535  RVA 0x048C2D58
    private static int LinecastArray_Internal_Injected(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 start, UnityEngine.Vector2 end, UnityEngine.ContactFilter2D contactFilter, UnityEngine.RaycastHit2D[] results);
    // 0x0600005F  slot 65535  RVA 0x048C2E3C
    private static int LinecastNonAllocList_Internal_Injected(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 start, UnityEngine.Vector2 end, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.RaycastHit2D> results);
    // 0x06000060  slot 65535  RVA 0x048C2F4C
    private static void Raycast_Internal_Injected(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 origin, UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter, UnityEngine.RaycastHit2D ret);
    // 0x06000061  slot 65535  RVA 0x048C3050
    private static int RaycastArray_Internal_Injected(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 origin, UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter, UnityEngine.RaycastHit2D[] results);
    // 0x06000062  slot 65535  RVA 0x048C3154
    private static int RaycastList_Internal_Injected(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 origin, UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.RaycastHit2D> results);
    // 0x06000063  slot 65535  RVA 0x048C3284
    private static void CircleCast_Internal_Injected(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 origin, float radius, UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter, UnityEngine.RaycastHit2D ret);
    // 0x06000064  slot 65535  RVA 0x048C3398
    private static int CircleCastArray_Internal_Injected(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 origin, float radius, UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter, UnityEngine.RaycastHit2D[] results);
    // 0x06000065  slot 65535  RVA 0x048C34AC
    private static int CircleCastList_Internal_Injected(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 origin, float radius, UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.RaycastHit2D> results);
    // 0x06000066  slot 65535  RVA 0x048C35E4
    private static void BoxCast_Internal_Injected(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 origin, UnityEngine.Vector2 size, float angle, UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter, UnityEngine.RaycastHit2D ret);
    // 0x06000067  slot 65535  RVA 0x048C3710
    private static int BoxCastArray_Internal_Injected(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 origin, UnityEngine.Vector2 size, float angle, UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter, UnityEngine.RaycastHit2D[] results);
    // 0x06000068  slot 65535  RVA 0x048C383C
    private static int BoxCastList_Internal_Injected(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 origin, UnityEngine.Vector2 size, float angle, UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.RaycastHit2D> results);
    // 0x06000069  slot 65535  RVA 0x048C3994
    private static void CapsuleCast_Internal_Injected(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 origin, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D capsuleDirection, float angle, UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter, UnityEngine.RaycastHit2D ret);
    // 0x0600006A  slot 65535  RVA 0x048C3AD0
    private static int CapsuleCastArray_Internal_Injected(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 origin, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D capsuleDirection, float angle, UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter, UnityEngine.RaycastHit2D[] results);
    // 0x0600006B  slot 65535  RVA 0x048C3C0C
    private static int CapsuleCastList_Internal_Injected(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 origin, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D capsuleDirection, float angle, UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.RaycastHit2D> results);
    // 0x0600006C  slot 65535  RVA 0x048C3D54
    private static void GetRayIntersection_Internal_Injected(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector3 origin, UnityEngine.Vector3 direction, float distance, int layerMask, UnityEngine.RaycastHit2D ret);
    // 0x0600006D  slot 65535  RVA 0x048C3E60
    private static int GetRayIntersectionArray_Internal_Injected(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector3 origin, UnityEngine.Vector3 direction, float distance, int layerMask, UnityEngine.RaycastHit2D[] results);
    // 0x0600006E  slot 65535  RVA 0x048C3F3C
    private static UnityEngine.Collider2D OverlapPoint_Internal_Injected(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 point, UnityEngine.ContactFilter2D contactFilter);
    // 0x0600006F  slot 65535  RVA 0x048C4000
    private static int OverlapPointArray_Internal_Injected(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 point, UnityEngine.ContactFilter2D contactFilter, UnityEngine.Collider2D[] results);
    // 0x06000070  slot 65535  RVA 0x048C40D4
    private static int OverlapPointList_Internal_Injected(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 point, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.Collider2D> results);
    // 0x06000071  slot 65535  RVA 0x048C41A8
    private static UnityEngine.Collider2D OverlapCircle_Internal_Injected(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 point, float radius, UnityEngine.ContactFilter2D contactFilter);
    // 0x06000072  slot 65535  RVA 0x048C428C
    private static int OverlapCircleArray_Internal_Injected(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 point, float radius, UnityEngine.ContactFilter2D contactFilter, UnityEngine.Collider2D[] results);
    // 0x06000073  slot 65535  RVA 0x048C4380
    private static int OverlapCircleList_Internal_Injected(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 point, float radius, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.Collider2D> results);
    // 0x06000074  slot 65535  RVA 0x048C446C
    private static UnityEngine.Collider2D OverlapBox_Internal_Injected(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 point, UnityEngine.Vector2 size, float angle, UnityEngine.ContactFilter2D contactFilter);
    // 0x06000075  slot 65535  RVA 0x048C4568
    private static int OverlapBoxArray_Internal_Injected(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 point, UnityEngine.Vector2 size, float angle, UnityEngine.ContactFilter2D contactFilter, UnityEngine.Collider2D[] results);
    // 0x06000076  slot 65535  RVA 0x048C466C
    private static int OverlapBoxList_Internal_Injected(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 point, UnityEngine.Vector2 size, float angle, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.Collider2D> results);
    // 0x06000077  slot 65535  RVA 0x048C4A50
    private static UnityEngine.Collider2D OverlapCapsule_Internal_Injected(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 point, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D direction, float angle, UnityEngine.ContactFilter2D contactFilter);
    // 0x06000078  slot 65535  RVA 0x048C4B5C
    private static int OverlapCapsuleArray_Internal_Injected(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 point, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D direction, float angle, UnityEngine.ContactFilter2D contactFilter, UnityEngine.Collider2D[] results);
    // 0x06000079  slot 65535  RVA 0x048C4C78
    private static int OverlapCapsuleList_Internal_Injected(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 point, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D direction, float angle, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.Collider2D> results);
    // 0x0600007A  slot 65535  RVA 0x048C4D60
    private static int OverlapColliderArray_Internal_Injected(UnityEngine.Collider2D collider, UnityEngine.ContactFilter2D contactFilter, UnityEngine.Collider2D[] results);
    // 0x0600007B  slot 65535  RVA 0x048C4E10
    private static int OverlapColliderList_Internal_Injected(UnityEngine.Collider2D collider, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.Collider2D> results);
  }
}

namespace UnityEngine
{
  // token 0x02000003
  public class Physics2D
  {
    // 0x04000002
    int IgnoreRaycastLayer;
    // 0x04000003
    int DefaultRaycastLayers;
    // 0x04000004
    int AllLayers;
    // 0x04000005
    System.Collections.Generic.List<UnityEngine.Rigidbody2D> m_LastDisabledRigidbody2D;
    // 0x0600007C  slot 65535  RVA 0x048B3360
    public static UnityEngine.PhysicsScene2D get_defaultPhysicsScene();
    // 0x0600007D  slot 65535  RVA 0x048B3368
    public static int get_velocityIterations();
    // 0x0600007E  slot 65535  RVA 0x048B339C
    public static void set_velocityIterations(int value);
    // 0x0600007F  slot 65535  RVA 0x048B33DC
    public static int get_positionIterations();
    // 0x06000080  slot 65535  RVA 0x048B3410
    public static void set_positionIterations(int value);
    // 0x06000081  slot 65535  RVA 0x048B3450
    public static UnityEngine.Vector2 get_gravity();
    // 0x06000082  slot 65535  RVA 0x048B3518
    public static void set_gravity(UnityEngine.Vector2 value);
    // 0x06000083  slot 65535  RVA 0x048B17B4
    public static bool get_queriesHitTriggers();
    // 0x06000084  slot 65535  RVA 0x048B35DC
    public static void set_queriesHitTriggers(bool value);
    // 0x06000085  slot 65535  RVA 0x048B361C
    public static bool get_queriesStartInColliders();
    // 0x06000086  slot 65535  RVA 0x048B3650
    public static void set_queriesStartInColliders(bool value);
    // 0x06000087  slot 65535  RVA 0x048B3690
    public static bool get_callbacksOnDisable();
    // 0x06000088  slot 65535  RVA 0x048B36C4
    public static void set_callbacksOnDisable(bool value);
    // 0x06000089  slot 65535  RVA 0x048B3704
    public static bool get_reuseCollisionCallbacks();
    // 0x0600008A  slot 65535  RVA 0x048B3738
    public static void set_reuseCollisionCallbacks(bool value);
    // 0x0600008B  slot 65535  RVA 0x048B3778
    public static bool get_autoSyncTransforms();
    // 0x0600008C  slot 65535  RVA 0x048B37AC
    public static void set_autoSyncTransforms(bool value);
    // 0x0600008D  slot 65535  RVA 0x048B37EC
    public static UnityEngine.SimulationMode2D get_simulationMode();
    // 0x0600008E  slot 65535  RVA 0x048B3820
    public static void set_simulationMode(UnityEngine.SimulationMode2D value);
    // 0x0600008F  slot 65535  RVA 0x048B3860
    public static UnityEngine.PhysicsJobOptions2D get_jobOptions();
    // 0x06000090  slot 65535  RVA 0x048B3948
    public static void set_jobOptions(UnityEngine.PhysicsJobOptions2D value);
    // 0x06000091  slot 65535  RVA 0x048B3A08
    public static float get_velocityThreshold();
    // 0x06000092  slot 65535  RVA 0x048B3A3C
    public static void set_velocityThreshold(float value);
    // 0x06000093  slot 65535  RVA 0x048B3A80
    public static float get_maxLinearCorrection();
    // 0x06000094  slot 65535  RVA 0x048B3AB4
    public static void set_maxLinearCorrection(float value);
    // 0x06000095  slot 65535  RVA 0x048B3AF8
    public static float get_maxAngularCorrection();
    // 0x06000096  slot 65535  RVA 0x048B3B2C
    public static void set_maxAngularCorrection(float value);
    // 0x06000097  slot 65535  RVA 0x048B3B70
    public static float get_maxTranslationSpeed();
    // 0x06000098  slot 65535  RVA 0x048B3BA4
    public static void set_maxTranslationSpeed(float value);
    // 0x06000099  slot 65535  RVA 0x048B3BE8
    public static float get_maxRotationSpeed();
    // 0x0600009A  slot 65535  RVA 0x048B3C1C
    public static void set_maxRotationSpeed(float value);
    // 0x0600009B  slot 65535  RVA 0x048B3C60
    public static float get_defaultContactOffset();
    // 0x0600009C  slot 65535  RVA 0x048B3C94
    public static void set_defaultContactOffset(float value);
    // 0x0600009D  slot 65535  RVA 0x048B3CD8
    public static float get_baumgarteScale();
    // 0x0600009E  slot 65535  RVA 0x048B3D0C
    public static void set_baumgarteScale(float value);
    // 0x0600009F  slot 65535  RVA 0x048B3D50
    public static float get_baumgarteTOIScale();
    // 0x060000A0  slot 65535  RVA 0x048B3D84
    public static void set_baumgarteTOIScale(float value);
    // 0x060000A1  slot 65535  RVA 0x048B3DC8
    public static float get_timeToSleep();
    // 0x060000A2  slot 65535  RVA 0x048B3DFC
    public static void set_timeToSleep(float value);
    // 0x060000A3  slot 65535  RVA 0x048B3E40
    public static float get_linearSleepTolerance();
    // 0x060000A4  slot 65535  RVA 0x048B3E74
    public static void set_linearSleepTolerance(float value);
    // 0x060000A5  slot 65535  RVA 0x048B3EB8
    public static float get_angularSleepTolerance();
    // 0x060000A6  slot 65535  RVA 0x048B3EEC
    public static void set_angularSleepTolerance(float value);
    // 0x060000A7  slot 65535  RVA 0x048B3F30
    public static bool get_alwaysShowColliders();
    // 0x060000A8  slot 65535  RVA 0x048B3F64
    public static void set_alwaysShowColliders(bool value);
    // 0x060000A9  slot 65535  RVA 0x048B3FA4
    public static bool get_showColliderSleep();
    // 0x060000AA  slot 65535  RVA 0x048B3FD8
    public static void set_showColliderSleep(bool value);
    // 0x060000AB  slot 65535  RVA 0x048B4018
    public static bool get_showColliderContacts();
    // 0x060000AC  slot 65535  RVA 0x048B404C
    public static void set_showColliderContacts(bool value);
    // 0x060000AD  slot 65535  RVA 0x048B408C
    public static bool get_showColliderAABB();
    // 0x060000AE  slot 65535  RVA 0x048B40C0
    public static void set_showColliderAABB(bool value);
    // 0x060000AF  slot 65535  RVA 0x048B4100
    public static float get_contactArrowScale();
    // 0x060000B0  slot 65535  RVA 0x048B4134
    public static void set_contactArrowScale(float value);
    // 0x060000B1  slot 65535  RVA 0x048B4178
    public static UnityEngine.Color get_colliderAwakeColor();
    // 0x060000B2  slot 65535  RVA 0x048B424C
    public static void set_colliderAwakeColor(UnityEngine.Color value);
    // 0x060000B3  slot 65535  RVA 0x048B431C
    public static UnityEngine.Color get_colliderAsleepColor();
    // 0x060000B4  slot 65535  RVA 0x048B43F0
    public static void set_colliderAsleepColor(UnityEngine.Color value);
    // 0x060000B5  slot 65535  RVA 0x048B44C0
    public static UnityEngine.Color get_colliderContactColor();
    // 0x060000B6  slot 65535  RVA 0x048B4594
    public static void set_colliderContactColor(UnityEngine.Color value);
    // 0x060000B7  slot 65535  RVA 0x048B4664
    public static UnityEngine.Color get_colliderAABBColor();
    // 0x060000B8  slot 65535  RVA 0x048B4738
    public static void set_colliderAABBColor(UnityEngine.Color value);
    // 0x060000B9  slot 65535  RVA 0x048B4808
    public static bool Simulate(float step);
    // 0x060000BA  slot 65535  RVA 0x048B4874
    internal static bool Simulate_Internal(UnityEngine.PhysicsScene2D physicsScene, float step);
    // 0x060000BB  slot 65535  RVA 0x048B4964
    public static void SyncTransforms();
    // 0x060000BC  slot 65535  RVA 0x048B4998
    public static void IgnoreCollision(UnityEngine.Collider2D collider1, UnityEngine.Collider2D collider2);
    // 0x060000BD  slot 65535  RVA 0x048B4A2C
    public static void IgnoreCollision(UnityEngine.Collider2D collider1, UnityEngine.Collider2D collider2, bool ignore);
    // 0x060000BE  slot 65535  RVA 0x048B4A84
    public static bool GetIgnoreCollision(UnityEngine.Collider2D collider1, UnityEngine.Collider2D collider2);
    // 0x060000BF  slot 65535  RVA 0x048B4AD4
    public static void IgnoreLayerCollision(int layer1, int layer2);
    // 0x060000C0  slot 65535  RVA 0x048B4B48
    public static void IgnoreLayerCollision(int layer1, int layer2, bool ignore);
    // 0x060000C1  slot 65535  RVA 0x048B4C58
    private static void IgnoreLayerCollision_Internal(int layer1, int layer2, bool ignore);
    // 0x060000C2  slot 65535  RVA 0x048B4CB0
    public static bool GetIgnoreLayerCollision(int layer1, int layer2);
    // 0x060000C3  slot 65535  RVA 0x048B4DB8
    private static bool GetIgnoreLayerCollision_Internal(int layer1, int layer2);
    // 0x060000C4  slot 65535  RVA 0x048B4E08
    public static void SetLayerCollisionMask(int layer, int layerMask);
    // 0x060000C5  slot 65535  RVA 0x048B4EE8
    private static void SetLayerCollisionMask_Internal(int layer, int layerMask);
    // 0x060000C6  slot 65535  RVA 0x048B17E8
    public static int GetLayerCollisionMask(int layer);
    // 0x060000C7  slot 65535  RVA 0x048B4F38
    private static int GetLayerCollisionMask_Internal(int layer);
    // 0x060000C8  slot 65535  RVA 0x048B4F78
    public static bool IsTouching(UnityEngine.Collider2D collider1, UnityEngine.Collider2D collider2);
    // 0x060000C9  slot 65535  RVA 0x048B4FC8
    public static bool IsTouching(UnityEngine.Collider2D collider1, UnityEngine.Collider2D collider2, UnityEngine.ContactFilter2D contactFilter);
    // 0x060000CA  slot 65535  RVA 0x048B5070
    private static bool IsTouching_TwoCollidersWithFilter(UnityEngine.Collider2D collider1, UnityEngine.Collider2D collider2, UnityEngine.ContactFilter2D contactFilter);
    // 0x060000CB  slot 65535  RVA 0x048B5160
    public static bool IsTouching(UnityEngine.Collider2D collider, UnityEngine.ContactFilter2D contactFilter);
    // 0x060000CC  slot 65535  RVA 0x048B5200
    private static bool IsTouching_SingleColliderWithFilter(UnityEngine.Collider2D collider, UnityEngine.ContactFilter2D contactFilter);
    // 0x060000CD  slot 65535  RVA 0x048B52E0
    public static bool IsTouchingLayers(UnityEngine.Collider2D collider);
    // 0x060000CE  slot 65535  RVA 0x048B5364
    public static bool IsTouchingLayers(UnityEngine.Collider2D collider, int layerMask);
    // 0x060000CF  slot 65535  RVA 0x048B0AA8
    public static UnityEngine.ColliderDistance2D Distance(UnityEngine.Collider2D colliderA, UnityEngine.Collider2D colliderB);
    // 0x060000D0  slot 65535  RVA 0x048B53B4
    private static UnityEngine.ColliderDistance2D Distance_Internal(UnityEngine.Collider2D colliderA, UnityEngine.Collider2D colliderB);
    // 0x060000D1  slot 65535  RVA 0x048B251C
    public static UnityEngine.Vector2 ClosestPoint(UnityEngine.Vector2 position, UnityEngine.Collider2D collider);
    // 0x060000D2  slot 65535  RVA 0x048B5560
    public static UnityEngine.Vector2 ClosestPoint(UnityEngine.Vector2 position, UnityEngine.Rigidbody2D rigidbody);
    // 0x060000D3  slot 65535  RVA 0x048B54C0
    private static UnityEngine.Vector2 ClosestPoint_Collider(UnityEngine.Vector2 position, UnityEngine.Collider2D collider);
    // 0x060000D4  slot 65535  RVA 0x048B5660
    private static UnityEngine.Vector2 ClosestPoint_Rigidbody(UnityEngine.Vector2 position, UnityEngine.Rigidbody2D rigidbody);
    // 0x060000D5  slot 65535  RVA 0x048B57B0
    public static UnityEngine.RaycastHit2D Linecast(UnityEngine.Vector2 start, UnityEngine.Vector2 end);
    // 0x060000D6  slot 65535  RVA 0x048B593C
    public static UnityEngine.RaycastHit2D Linecast(UnityEngine.Vector2 start, UnityEngine.Vector2 end, int layerMask);
    // 0x060000D7  slot 65535  RVA 0x048B5AD0
    public static UnityEngine.RaycastHit2D Linecast(UnityEngine.Vector2 start, UnityEngine.Vector2 end, int layerMask, float minDepth);
    // 0x060000D8  slot 65535  RVA 0x048B5C04
    public static UnityEngine.RaycastHit2D Linecast(UnityEngine.Vector2 start, UnityEngine.Vector2 end, int layerMask, float minDepth, float maxDepth);
    // 0x060000D9  slot 65535  RVA 0x048B5D38
    public static int Linecast(UnityEngine.Vector2 start, UnityEngine.Vector2 end, UnityEngine.ContactFilter2D contactFilter, UnityEngine.RaycastHit2D[] results);
    // 0x060000DA  slot 65535  RVA 0x048B5E2C
    public static int Linecast(UnityEngine.Vector2 start, UnityEngine.Vector2 end, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.RaycastHit2D> results);
    // 0x060000DB  slot 65535  RVA 0x048B5F20
    public static UnityEngine.RaycastHit2D[] LinecastAll(UnityEngine.Vector2 start, UnityEngine.Vector2 end);
    // 0x060000DC  slot 65535  RVA 0x048B6098
    public static UnityEngine.RaycastHit2D[] LinecastAll(UnityEngine.Vector2 start, UnityEngine.Vector2 end, int layerMask);
    // 0x060000DD  slot 65535  RVA 0x048B6170
    public static UnityEngine.RaycastHit2D[] LinecastAll(UnityEngine.Vector2 start, UnityEngine.Vector2 end, int layerMask, float minDepth);
    // 0x060000DE  slot 65535  RVA 0x048B6250
    public static UnityEngine.RaycastHit2D[] LinecastAll(UnityEngine.Vector2 start, UnityEngine.Vector2 end, int layerMask, float minDepth, float maxDepth);
    // 0x060000DF  slot 65535  RVA 0x048B5FF4
    private static UnityEngine.RaycastHit2D[] LinecastAll_Internal(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 start, UnityEngine.Vector2 end, UnityEngine.ContactFilter2D contactFilter);
    // 0x060000E0  slot 65535  RVA 0x048B6398
    public static int LinecastNonAlloc(UnityEngine.Vector2 start, UnityEngine.Vector2 end, UnityEngine.RaycastHit2D[] results);
    // 0x060000E1  slot 65535  RVA 0x048B64E4
    public static int LinecastNonAlloc(UnityEngine.Vector2 start, UnityEngine.Vector2 end, UnityEngine.RaycastHit2D[] results, int layerMask);
    // 0x060000E2  slot 65535  RVA 0x048B65CC
    public static int LinecastNonAlloc(UnityEngine.Vector2 start, UnityEngine.Vector2 end, UnityEngine.RaycastHit2D[] results, int layerMask, float minDepth);
    // 0x060000E3  slot 65535  RVA 0x048B66BC
    public static int LinecastNonAlloc(UnityEngine.Vector2 start, UnityEngine.Vector2 end, UnityEngine.RaycastHit2D[] results, int layerMask, float minDepth, float maxDepth);
    // 0x060000E4  slot 65535  RVA 0x048B67AC
    public static UnityEngine.RaycastHit2D Raycast(UnityEngine.Vector2 origin, UnityEngine.Vector2 direction);
    // 0x060000E5  slot 65535  RVA 0x048B6950
    public static UnityEngine.RaycastHit2D Raycast(UnityEngine.Vector2 origin, UnityEngine.Vector2 direction, float distance);
    // 0x060000E6  slot 65535  RVA 0x048B6A30
    public static UnityEngine.RaycastHit2D Raycast(UnityEngine.Vector2 origin, UnityEngine.Vector2 direction, float distance, int layerMask);
    // 0x060000E7  slot 65535  RVA 0x048B6BD4
    public static UnityEngine.RaycastHit2D Raycast(UnityEngine.Vector2 origin, UnityEngine.Vector2 direction, float distance, int layerMask, float minDepth);
    // 0x060000E8  slot 65535  RVA 0x048B6D10
    public static UnityEngine.RaycastHit2D Raycast(UnityEngine.Vector2 origin, UnityEngine.Vector2 direction, float distance, int layerMask, float minDepth, float maxDepth);
    // 0x060000E9  slot 65535  RVA 0x048B6E54
    public static int Raycast(UnityEngine.Vector2 origin, UnityEngine.Vector2 direction, UnityEngine.ContactFilter2D contactFilter, UnityEngine.RaycastHit2D[] results);
    // 0x060000EA  slot 65535  RVA 0x048B6F50
    public static int Raycast(UnityEngine.Vector2 origin, UnityEngine.Vector2 direction, UnityEngine.ContactFilter2D contactFilter, UnityEngine.RaycastHit2D[] results, float distance);
    // 0x060000EB  slot 65535  RVA 0x048B7020
    public static int Raycast(UnityEngine.Vector2 origin, UnityEngine.Vector2 direction, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.RaycastHit2D> results, float distance);
    // 0x060000EC  slot 65535  RVA 0x048B7124
    public static int RaycastNonAlloc(UnityEngine.Vector2 origin, UnityEngine.Vector2 direction, UnityEngine.RaycastHit2D[] results);
    // 0x060000ED  slot 65535  RVA 0x048B7288
    public static int RaycastNonAlloc(UnityEngine.Vector2 origin, UnityEngine.Vector2 direction, UnityEngine.RaycastHit2D[] results, float distance);
    // 0x060000EE  slot 65535  RVA 0x048B733C
    public static int RaycastNonAlloc(UnityEngine.Vector2 origin, UnityEngine.Vector2 direction, UnityEngine.RaycastHit2D[] results, float distance, int layerMask);
    // 0x060000EF  slot 65535  RVA 0x048B7434
    public static int RaycastNonAlloc(UnityEngine.Vector2 origin, UnityEngine.Vector2 direction, UnityEngine.RaycastHit2D[] results, float distance, int layerMask, float minDepth);
    // 0x060000F0  slot 65535  RVA 0x048B752C
    public static int RaycastNonAlloc(UnityEngine.Vector2 origin, UnityEngine.Vector2 direction, UnityEngine.RaycastHit2D[] results, float distance, int layerMask, float minDepth, float maxDepth);
    // 0x060000F1  slot 65535  RVA 0x048B762C
    public static UnityEngine.RaycastHit2D[] RaycastAll(UnityEngine.Vector2 origin, UnityEngine.Vector2 direction);
    // 0x060000F2  slot 65535  RVA 0x048B77C4
    public static UnityEngine.RaycastHit2D[] RaycastAll(UnityEngine.Vector2 origin, UnityEngine.Vector2 direction, float distance);
    // 0x060000F3  slot 65535  RVA 0x048B78A8
    public static UnityEngine.RaycastHit2D[] RaycastAll(UnityEngine.Vector2 origin, UnityEngine.Vector2 direction, float distance, int layerMask);
    // 0x060000F4  slot 65535  RVA 0x048B7990
    public static UnityEngine.RaycastHit2D[] RaycastAll(UnityEngine.Vector2 origin, UnityEngine.Vector2 direction, float distance, int layerMask, float minDepth);
    // 0x060000F5  slot 65535  RVA 0x048B7A78
    public static UnityEngine.RaycastHit2D[] RaycastAll(UnityEngine.Vector2 origin, UnityEngine.Vector2 direction, float distance, int layerMask, float minDepth, float maxDepth);
    // 0x060000F6  slot 65535  RVA 0x048B7710
    private static UnityEngine.RaycastHit2D[] RaycastAll_Internal(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 origin, UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter);
    // 0x060000F7  slot 65535  RVA 0x048B7BE0
    public static UnityEngine.RaycastHit2D CircleCast(UnityEngine.Vector2 origin, float radius, UnityEngine.Vector2 direction);
    // 0x060000F8  slot 65535  RVA 0x048B7DA4
    public static UnityEngine.RaycastHit2D CircleCast(UnityEngine.Vector2 origin, float radius, UnityEngine.Vector2 direction, float distance);
    // 0x060000F9  slot 65535  RVA 0x048B7E84
    public static UnityEngine.RaycastHit2D CircleCast(UnityEngine.Vector2 origin, float radius, UnityEngine.Vector2 direction, float distance, int layerMask);
    // 0x060000FA  slot 65535  RVA 0x048B8030
    public static UnityEngine.RaycastHit2D CircleCast(UnityEngine.Vector2 origin, float radius, UnityEngine.Vector2 direction, float distance, int layerMask, float minDepth);
    // 0x060000FB  slot 65535  RVA 0x048B817C
    public static UnityEngine.RaycastHit2D CircleCast(UnityEngine.Vector2 origin, float radius, UnityEngine.Vector2 direction, float distance, int layerMask, float minDepth, float maxDepth);
    // 0x060000FC  slot 65535  RVA 0x048B82C8
    public static int CircleCast(UnityEngine.Vector2 origin, float radius, UnityEngine.Vector2 direction, UnityEngine.ContactFilter2D contactFilter, UnityEngine.RaycastHit2D[] results);
    // 0x060000FD  slot 65535  RVA 0x048B83D4
    public static int CircleCast(UnityEngine.Vector2 origin, float radius, UnityEngine.Vector2 direction, UnityEngine.ContactFilter2D contactFilter, UnityEngine.RaycastHit2D[] results, float distance);
    // 0x060000FE  slot 65535  RVA 0x048B84AC
    public static int CircleCast(UnityEngine.Vector2 origin, float radius, UnityEngine.Vector2 direction, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.RaycastHit2D> results, float distance);
    // 0x060000FF  slot 65535  RVA 0x048B85B8
    public static UnityEngine.RaycastHit2D[] CircleCastAll(UnityEngine.Vector2 origin, float radius, UnityEngine.Vector2 direction);
    // 0x06000100  slot 65535  RVA 0x048B8760
    public static UnityEngine.RaycastHit2D[] CircleCastAll(UnityEngine.Vector2 origin, float radius, UnityEngine.Vector2 direction, float distance);
    // 0x06000101  slot 65535  RVA 0x048B884C
    public static UnityEngine.RaycastHit2D[] CircleCastAll(UnityEngine.Vector2 origin, float radius, UnityEngine.Vector2 direction, float distance, int layerMask);
    // 0x06000102  slot 65535  RVA 0x048B893C
    public static UnityEngine.RaycastHit2D[] CircleCastAll(UnityEngine.Vector2 origin, float radius, UnityEngine.Vector2 direction, float distance, int layerMask, float minDepth);
    // 0x06000103  slot 65535  RVA 0x048B8A34
    public static UnityEngine.RaycastHit2D[] CircleCastAll(UnityEngine.Vector2 origin, float radius, UnityEngine.Vector2 direction, float distance, int layerMask, float minDepth, float maxDepth);
    // 0x06000104  slot 65535  RVA 0x048B86A4
    private static UnityEngine.RaycastHit2D[] CircleCastAll_Internal(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 origin, float radius, UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter);
    // 0x06000105  slot 65535  RVA 0x048B8BAC
    public static int CircleCastNonAlloc(UnityEngine.Vector2 origin, float radius, UnityEngine.Vector2 direction, UnityEngine.RaycastHit2D[] results);
    // 0x06000106  slot 65535  RVA 0x048B8D20
    public static int CircleCastNonAlloc(UnityEngine.Vector2 origin, float radius, UnityEngine.Vector2 direction, UnityEngine.RaycastHit2D[] results, float distance);
    // 0x06000107  slot 65535  RVA 0x048B8DE4
    public static int CircleCastNonAlloc(UnityEngine.Vector2 origin, float radius, UnityEngine.Vector2 direction, UnityEngine.RaycastHit2D[] results, float distance, int layerMask);
    // 0x06000108  slot 65535  RVA 0x048B8EE4
    public static int CircleCastNonAlloc(UnityEngine.Vector2 origin, float radius, UnityEngine.Vector2 direction, UnityEngine.RaycastHit2D[] results, float distance, int layerMask, float minDepth);
    // 0x06000109  slot 65535  RVA 0x048B8FEC
    public static int CircleCastNonAlloc(UnityEngine.Vector2 origin, float radius, UnityEngine.Vector2 direction, UnityEngine.RaycastHit2D[] results, float distance, int layerMask, float minDepth, float maxDepth);
    // 0x0600010A  slot 65535  RVA 0x048B90F4
    public static UnityEngine.RaycastHit2D BoxCast(UnityEngine.Vector2 origin, UnityEngine.Vector2 size, float angle, UnityEngine.Vector2 direction);
    // 0x0600010B  slot 65535  RVA 0x048B92E8
    public static UnityEngine.RaycastHit2D BoxCast(UnityEngine.Vector2 origin, UnityEngine.Vector2 size, float angle, UnityEngine.Vector2 direction, float distance);
    // 0x0600010C  slot 65535  RVA 0x048B93E0
    public static UnityEngine.RaycastHit2D BoxCast(UnityEngine.Vector2 origin, UnityEngine.Vector2 size, float angle, UnityEngine.Vector2 direction, float distance, int layerMask);
    // 0x0600010D  slot 65535  RVA 0x048B95A4
    public static UnityEngine.RaycastHit2D BoxCast(UnityEngine.Vector2 origin, UnityEngine.Vector2 size, float angle, UnityEngine.Vector2 direction, float distance, int layerMask, float minDepth);
    // 0x0600010E  slot 65535  RVA 0x048B9700
    public static UnityEngine.RaycastHit2D BoxCast(UnityEngine.Vector2 origin, UnityEngine.Vector2 size, float angle, UnityEngine.Vector2 direction, float distance, int layerMask, float minDepth, float maxDepth);
    // 0x0600010F  slot 65535  RVA 0x048B9854
    public static int BoxCast(UnityEngine.Vector2 origin, UnityEngine.Vector2 size, float angle, UnityEngine.Vector2 direction, UnityEngine.ContactFilter2D contactFilter, UnityEngine.RaycastHit2D[] results);
    // 0x06000110  slot 65535  RVA 0x048B9978
    public static int BoxCast(UnityEngine.Vector2 origin, UnityEngine.Vector2 size, float angle, UnityEngine.Vector2 direction, UnityEngine.ContactFilter2D contactFilter, UnityEngine.RaycastHit2D[] results, float distance);
    // 0x06000111  slot 65535  RVA 0x048B9A68
    public static int BoxCast(UnityEngine.Vector2 origin, UnityEngine.Vector2 size, float angle, UnityEngine.Vector2 direction, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.RaycastHit2D> results, float distance);
    // 0x06000112  slot 65535  RVA 0x048B9B8C
    public static UnityEngine.RaycastHit2D[] BoxCastAll(UnityEngine.Vector2 origin, UnityEngine.Vector2 size, float angle, UnityEngine.Vector2 direction);
    // 0x06000113  slot 65535  RVA 0x048B9D54
    public static UnityEngine.RaycastHit2D[] BoxCastAll(UnityEngine.Vector2 origin, UnityEngine.Vector2 size, float angle, UnityEngine.Vector2 direction, float distance);
    // 0x06000114  slot 65535  RVA 0x048B9E58
    public static UnityEngine.RaycastHit2D[] BoxCastAll(UnityEngine.Vector2 origin, UnityEngine.Vector2 size, float angle, UnityEngine.Vector2 direction, float distance, int layerMask);
    // 0x06000115  slot 65535  RVA 0x048B9F60
    public static UnityEngine.RaycastHit2D[] BoxCastAll(UnityEngine.Vector2 origin, UnityEngine.Vector2 size, float angle, UnityEngine.Vector2 direction, float distance, int layerMask, float minDepth);
    // 0x06000116  slot 65535  RVA 0x048BA068
    public static UnityEngine.RaycastHit2D[] BoxCastAll(UnityEngine.Vector2 origin, UnityEngine.Vector2 size, float angle, UnityEngine.Vector2 direction, float distance, int layerMask, float minDepth, float maxDepth);
    // 0x06000117  slot 65535  RVA 0x048B9C90
    private static UnityEngine.RaycastHit2D[] BoxCastAll_Internal(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 origin, UnityEngine.Vector2 size, float angle, UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter);
    // 0x06000118  slot 65535  RVA 0x048BA1F0
    public static int BoxCastNonAlloc(UnityEngine.Vector2 origin, UnityEngine.Vector2 size, float angle, UnityEngine.Vector2 direction, UnityEngine.RaycastHit2D[] results);
    // 0x06000119  slot 65535  RVA 0x048BA394
    public static int BoxCastNonAlloc(UnityEngine.Vector2 origin, UnityEngine.Vector2 size, float angle, UnityEngine.Vector2 direction, UnityEngine.RaycastHit2D[] results, float distance);
    // 0x0600011A  slot 65535  RVA 0x048BA470
    public static int BoxCastNonAlloc(UnityEngine.Vector2 origin, UnityEngine.Vector2 size, float angle, UnityEngine.Vector2 direction, UnityEngine.RaycastHit2D[] results, float distance, int layerMask);
    // 0x0600011B  slot 65535  RVA 0x048BA588
    public static int BoxCastNonAlloc(UnityEngine.Vector2 origin, UnityEngine.Vector2 size, float angle, UnityEngine.Vector2 direction, UnityEngine.RaycastHit2D[] results, float distance, int layerMask, float minDepth);
    // 0x0600011C  slot 65535  RVA 0x048BA6A0
    public static int BoxCastNonAlloc(UnityEngine.Vector2 origin, UnityEngine.Vector2 size, float angle, UnityEngine.Vector2 direction, UnityEngine.RaycastHit2D[] results, float distance, int layerMask, float minDepth, float maxDepth);
    // 0x0600011D  slot 65535  RVA 0x048BA7B0
    public static UnityEngine.RaycastHit2D CapsuleCast(UnityEngine.Vector2 origin, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D capsuleDirection, float angle, UnityEngine.Vector2 direction);
    // 0x0600011E  slot 65535  RVA 0x048BA9BC
    public static UnityEngine.RaycastHit2D CapsuleCast(UnityEngine.Vector2 origin, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D capsuleDirection, float angle, UnityEngine.Vector2 direction, float distance);
    // 0x0600011F  slot 65535  RVA 0x048BAACC
    public static UnityEngine.RaycastHit2D CapsuleCast(UnityEngine.Vector2 origin, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D capsuleDirection, float angle, UnityEngine.Vector2 direction, float distance, int layerMask);
    // 0x06000120  slot 65535  RVA 0x048BACA0
    public static UnityEngine.RaycastHit2D CapsuleCast(UnityEngine.Vector2 origin, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D capsuleDirection, float angle, UnityEngine.Vector2 direction, float distance, int layerMask, float minDepth);
    // 0x06000121  slot 65535  RVA 0x048BAE0C
    public static UnityEngine.RaycastHit2D CapsuleCast(UnityEngine.Vector2 origin, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D capsuleDirection, float angle, UnityEngine.Vector2 direction, float distance, int layerMask, float minDepth, float maxDepth);
    // 0x06000122  slot 65535  RVA 0x048BAF70
    public static int CapsuleCast(UnityEngine.Vector2 origin, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D capsuleDirection, float angle, UnityEngine.Vector2 direction, UnityEngine.ContactFilter2D contactFilter, UnityEngine.RaycastHit2D[] results);
    // 0x06000123  slot 65535  RVA 0x048BB09C
    public static int CapsuleCast(UnityEngine.Vector2 origin, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D capsuleDirection, float angle, UnityEngine.Vector2 direction, UnityEngine.ContactFilter2D contactFilter, UnityEngine.RaycastHit2D[] results, float distance);
    // 0x06000124  slot 65535  RVA 0x048BB194
    public static int CapsuleCast(UnityEngine.Vector2 origin, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D capsuleDirection, float angle, UnityEngine.Vector2 direction, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.RaycastHit2D> results, float distance);
    // 0x06000125  slot 65535  RVA 0x048BB2C0
    public static UnityEngine.RaycastHit2D[] CapsuleCastAll(UnityEngine.Vector2 origin, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D capsuleDirection, float angle, UnityEngine.Vector2 direction);
    // 0x06000126  slot 65535  RVA 0x048BB4A0
    public static UnityEngine.RaycastHit2D[] CapsuleCastAll(UnityEngine.Vector2 origin, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D capsuleDirection, float angle, UnityEngine.Vector2 direction, float distance);
    // 0x06000127  slot 65535  RVA 0x048BB3CC
    private static UnityEngine.RaycastHit2D[] CapsuleCastAll_Internal(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 origin, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D capsuleDirection, float angle, UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter);
    // 0x06000128  slot 65535  RVA 0x048BB644
    public static UnityEngine.RaycastHit2D[] CapsuleCastAll(UnityEngine.Vector2 origin, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D capsuleDirection, float angle, UnityEngine.Vector2 direction, float distance, int layerMask);
    // 0x06000129  slot 65535  RVA 0x048BB75C
    public static UnityEngine.RaycastHit2D[] CapsuleCastAll(UnityEngine.Vector2 origin, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D capsuleDirection, float angle, UnityEngine.Vector2 direction, float distance, int layerMask, float minDepth);
    // 0x0600012A  slot 65535  RVA 0x048BB874
    public static UnityEngine.RaycastHit2D[] CapsuleCastAll(UnityEngine.Vector2 origin, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D capsuleDirection, float angle, UnityEngine.Vector2 direction, float distance, int layerMask, float minDepth, float maxDepth);
    // 0x0600012B  slot 65535  RVA 0x048BB984
    public static int CapsuleCastNonAlloc(UnityEngine.Vector2 origin, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D capsuleDirection, float angle, UnityEngine.Vector2 direction, UnityEngine.RaycastHit2D[] results);
    // 0x0600012C  slot 65535  RVA 0x048BBB50
    public static int CapsuleCastNonAlloc(UnityEngine.Vector2 origin, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D capsuleDirection, float angle, UnityEngine.Vector2 direction, UnityEngine.RaycastHit2D[] results, float distance);
    // 0x0600012D  slot 65535  RVA 0x048BBC34
    public static int CapsuleCastNonAlloc(UnityEngine.Vector2 origin, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D capsuleDirection, float angle, UnityEngine.Vector2 direction, UnityEngine.RaycastHit2D[] results, float distance, int layerMask);
    // 0x0600012E  slot 65535  RVA 0x048BBD54
    public static int CapsuleCastNonAlloc(UnityEngine.Vector2 origin, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D capsuleDirection, float angle, UnityEngine.Vector2 direction, UnityEngine.RaycastHit2D[] results, float distance, int layerMask, float minDepth);
    // 0x0600012F  slot 65535  RVA 0x048BBE74
    public static int CapsuleCastNonAlloc(UnityEngine.Vector2 origin, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D capsuleDirection, float angle, UnityEngine.Vector2 direction, UnityEngine.RaycastHit2D[] results, float distance, int layerMask, float minDepth, float maxDepth);
    // 0x06000130  slot 65535  RVA 0x048BBF8C
    public static UnityEngine.RaycastHit2D GetRayIntersection(UnityEngine.Ray ray);
    // 0x06000131  slot 65535  RVA 0x048BC114
    public static UnityEngine.RaycastHit2D GetRayIntersection(UnityEngine.Ray ray, float distance);
    // 0x06000132  slot 65535  RVA 0x048BC1DC
    public static UnityEngine.RaycastHit2D GetRayIntersection(UnityEngine.Ray ray, float distance, int layerMask);
    // 0x06000133  slot 65535  RVA 0x048BC2B0
    public static UnityEngine.RaycastHit2D[] GetRayIntersectionAll(UnityEngine.Ray ray);
    // 0x06000134  slot 65535  RVA 0x048BC424
    public static UnityEngine.RaycastHit2D[] GetRayIntersectionAll(UnityEngine.Ray ray, float distance);
    // 0x06000135  slot 65535  RVA 0x048BC4DC
    public static UnityEngine.RaycastHit2D[] GetRayIntersectionAll(UnityEngine.Ray ray, float distance, int layerMask);
    // 0x06000136  slot 65535  RVA 0x048BC368
    private static UnityEngine.RaycastHit2D[] GetRayIntersectionAll_Internal(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector3 origin, UnityEngine.Vector3 direction, float distance, int layerMask);
    // 0x06000137  slot 65535  RVA 0x048BC618
    public static int GetRayIntersectionNonAlloc(UnityEngine.Ray ray, UnityEngine.RaycastHit2D[] results);
    // 0x06000138  slot 65535  RVA 0x048BC74C
    public static int GetRayIntersectionNonAlloc(UnityEngine.Ray ray, UnityEngine.RaycastHit2D[] results, float distance);
    // 0x06000139  slot 65535  RVA 0x048BC7F8
    public static int GetRayIntersectionNonAlloc(UnityEngine.Ray ray, UnityEngine.RaycastHit2D[] results, float distance, int layerMask);
    // 0x0600013A  slot 65535  RVA 0x048BC8A8
    public static UnityEngine.Collider2D OverlapPoint(UnityEngine.Vector2 point);
    // 0x0600013B  slot 65535  RVA 0x048BC9AC
    public static UnityEngine.Collider2D OverlapPoint(UnityEngine.Vector2 point, int layerMask);
    // 0x0600013C  slot 65535  RVA 0x048BCAA0
    public static UnityEngine.Collider2D OverlapPoint(UnityEngine.Vector2 point, int layerMask, float minDepth);
    // 0x0600013D  slot 65535  RVA 0x048BCB68
    public static UnityEngine.Collider2D OverlapPoint(UnityEngine.Vector2 point, int layerMask, float minDepth, float maxDepth);
    // 0x0600013E  slot 65535  RVA 0x048BCC30
    public static int OverlapPoint(UnityEngine.Vector2 point, UnityEngine.ContactFilter2D contactFilter, UnityEngine.Collider2D[] results);
    // 0x0600013F  slot 65535  RVA 0x048BCD0C
    public static int OverlapPoint(UnityEngine.Vector2 point, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.Collider2D> results);
    // 0x06000140  slot 65535  RVA 0x048BCDE8
    public static UnityEngine.Collider2D[] OverlapPointAll(UnityEngine.Vector2 point);
    // 0x06000141  slot 65535  RVA 0x048BCF40
    public static UnityEngine.Collider2D[] OverlapPointAll(UnityEngine.Vector2 point, int layerMask);
    // 0x06000142  slot 65535  RVA 0x048BD000
    public static UnityEngine.Collider2D[] OverlapPointAll(UnityEngine.Vector2 point, int layerMask, float minDepth);
    // 0x06000143  slot 65535  RVA 0x048BD0C8
    public static UnityEngine.Collider2D[] OverlapPointAll(UnityEngine.Vector2 point, int layerMask, float minDepth, float maxDepth);
    // 0x06000144  slot 65535  RVA 0x048BCEA4
    private static UnityEngine.Collider2D[] OverlapPointAll_Internal(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 point, UnityEngine.ContactFilter2D contactFilter);
    // 0x06000145  slot 65535  RVA 0x048BD1E8
    public static int OverlapPointNonAlloc(UnityEngine.Vector2 point, UnityEngine.Collider2D[] results);
    // 0x06000146  slot 65535  RVA 0x048BD304
    public static int OverlapPointNonAlloc(UnityEngine.Vector2 point, UnityEngine.Collider2D[] results, int layerMask);
    // 0x06000147  slot 65535  RVA 0x048BD3D4
    public static int OverlapPointNonAlloc(UnityEngine.Vector2 point, UnityEngine.Collider2D[] results, int layerMask, float minDepth);
    // 0x06000148  slot 65535  RVA 0x048BD4AC
    public static int OverlapPointNonAlloc(UnityEngine.Vector2 point, UnityEngine.Collider2D[] results, int layerMask, float minDepth, float maxDepth);
    // 0x06000149  slot 65535  RVA 0x048BD584
    public static UnityEngine.Collider2D OverlapCircle(UnityEngine.Vector2 point, float radius);
    // 0x0600014A  slot 65535  RVA 0x048BD6B0
    public static UnityEngine.Collider2D OverlapCircle(UnityEngine.Vector2 point, float radius, int layerMask);
    // 0x0600014B  slot 65535  RVA 0x048BD7B4
    public static UnityEngine.Collider2D OverlapCircle(UnityEngine.Vector2 point, float radius, int layerMask, float minDepth);
    // 0x0600014C  slot 65535  RVA 0x048BD884
    public static UnityEngine.Collider2D OverlapCircle(UnityEngine.Vector2 point, float radius, int layerMask, float minDepth, float maxDepth);
    // 0x0600014D  slot 65535  RVA 0x048BD95C
    public static int OverlapCircle(UnityEngine.Vector2 point, float radius, UnityEngine.ContactFilter2D contactFilter, UnityEngine.Collider2D[] results);
    // 0x0600014E  slot 65535  RVA 0x048BDA48
    public static int OverlapCircle(UnityEngine.Vector2 point, float radius, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.Collider2D> results);
    // 0x0600014F  slot 65535  RVA 0x048BDB34
    public static UnityEngine.Collider2D[] OverlapCircleAll(UnityEngine.Vector2 point, float radius);
    // 0x06000150  slot 65535  RVA 0x048BDCAC
    public static UnityEngine.Collider2D[] OverlapCircleAll(UnityEngine.Vector2 point, float radius, int layerMask);
    // 0x06000151  slot 65535  RVA 0x048BDD7C
    public static UnityEngine.Collider2D[] OverlapCircleAll(UnityEngine.Vector2 point, float radius, int layerMask, float minDepth);
    // 0x06000152  slot 65535  RVA 0x048BDE4C
    public static UnityEngine.Collider2D[] OverlapCircleAll(UnityEngine.Vector2 point, float radius, int layerMask, float minDepth, float maxDepth);
    // 0x06000153  slot 65535  RVA 0x048BDC00
    private static UnityEngine.Collider2D[] OverlapCircleAll_Internal(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 point, float radius, UnityEngine.ContactFilter2D contactFilter);
    // 0x06000154  slot 65535  RVA 0x048BDF8C
    public static int OverlapCircleNonAlloc(UnityEngine.Vector2 point, float radius, UnityEngine.Collider2D[] results);
    // 0x06000155  slot 65535  RVA 0x048BE0C0
    public static int OverlapCircleNonAlloc(UnityEngine.Vector2 point, float radius, UnityEngine.Collider2D[] results, int layerMask);
    // 0x06000156  slot 65535  RVA 0x048BE1A0
    public static int OverlapCircleNonAlloc(UnityEngine.Vector2 point, float radius, UnityEngine.Collider2D[] results, int layerMask, float minDepth);
    // 0x06000157  slot 65535  RVA 0x048BE280
    public static int OverlapCircleNonAlloc(UnityEngine.Vector2 point, float radius, UnityEngine.Collider2D[] results, int layerMask, float minDepth, float maxDepth);
    // 0x06000158  slot 65535  RVA 0x048BE368
    public static UnityEngine.Collider2D OverlapBox(UnityEngine.Vector2 point, UnityEngine.Vector2 size, float angle);
    // 0x06000159  slot 65535  RVA 0x048BE4C4
    public static UnityEngine.Collider2D OverlapBox(UnityEngine.Vector2 point, UnityEngine.Vector2 size, float angle, int layerMask);
    // 0x0600015A  slot 65535  RVA 0x048BE5E0
    public static UnityEngine.Collider2D OverlapBox(UnityEngine.Vector2 point, UnityEngine.Vector2 size, float angle, int layerMask, float minDepth);
    // 0x0600015B  slot 65535  RVA 0x048BE6C8
    public static UnityEngine.Collider2D OverlapBox(UnityEngine.Vector2 point, UnityEngine.Vector2 size, float angle, int layerMask, float minDepth, float maxDepth);
    // 0x0600015C  slot 65535  RVA 0x048BE7B8
    public static int OverlapBox(UnityEngine.Vector2 point, UnityEngine.Vector2 size, float angle, UnityEngine.ContactFilter2D contactFilter, UnityEngine.Collider2D[] results);
    // 0x0600015D  slot 65535  RVA 0x048BE8BC
    public static int OverlapBox(UnityEngine.Vector2 point, UnityEngine.Vector2 size, float angle, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.Collider2D> results);
    // 0x0600015E  slot 65535  RVA 0x048BE9C0
    public static UnityEngine.Collider2D[] OverlapBoxAll(UnityEngine.Vector2 point, UnityEngine.Vector2 size, float angle);
    // 0x0600015F  slot 65535  RVA 0x048BEB58
    public static UnityEngine.Collider2D[] OverlapBoxAll(UnityEngine.Vector2 point, UnityEngine.Vector2 size, float angle, int layerMask);
    // 0x06000160  slot 65535  RVA 0x048BEC40
    public static UnityEngine.Collider2D[] OverlapBoxAll(UnityEngine.Vector2 point, UnityEngine.Vector2 size, float angle, int layerMask, float minDepth);
    // 0x06000161  slot 65535  RVA 0x048BED28
    public static UnityEngine.Collider2D[] OverlapBoxAll(UnityEngine.Vector2 point, UnityEngine.Vector2 size, float angle, int layerMask, float minDepth, float maxDepth);
    // 0x06000162  slot 65535  RVA 0x048BEAA4
    private static UnityEngine.Collider2D[] OverlapBoxAll_Internal(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 point, UnityEngine.Vector2 size, float angle, UnityEngine.ContactFilter2D contactFilter);
    // 0x06000163  slot 65535  RVA 0x048BEE90
    public static int OverlapBoxNonAlloc(UnityEngine.Vector2 point, UnityEngine.Vector2 size, float angle, UnityEngine.Collider2D[] results);
    // 0x06000164  slot 65535  RVA 0x048BEFF4
    public static int OverlapBoxNonAlloc(UnityEngine.Vector2 point, UnityEngine.Vector2 size, float angle, UnityEngine.Collider2D[] results, int layerMask);
    // 0x06000165  slot 65535  RVA 0x048BF0EC
    public static int OverlapBoxNonAlloc(UnityEngine.Vector2 point, UnityEngine.Vector2 size, float angle, UnityEngine.Collider2D[] results, int layerMask, float minDepth);
    // 0x06000166  slot 65535  RVA 0x048BF1E4
    public static int OverlapBoxNonAlloc(UnityEngine.Vector2 point, UnityEngine.Vector2 size, float angle, UnityEngine.Collider2D[] results, int layerMask, float minDepth, float maxDepth);
    // 0x06000167  slot 65535  RVA 0x048BF2E4
    public static UnityEngine.Collider2D OverlapArea(UnityEngine.Vector2 pointA, UnityEngine.Vector2 pointB);
    // 0x06000168  slot 65535  RVA 0x048BF418
    public static UnityEngine.Collider2D OverlapArea(UnityEngine.Vector2 pointA, UnityEngine.Vector2 pointB, int layerMask);
    // 0x06000169  slot 65535  RVA 0x048BF528
    public static UnityEngine.Collider2D OverlapArea(UnityEngine.Vector2 pointA, UnityEngine.Vector2 pointB, int layerMask, float minDepth);
    // 0x0600016A  slot 65535  RVA 0x048BF610
    public static UnityEngine.Collider2D OverlapArea(UnityEngine.Vector2 pointA, UnityEngine.Vector2 pointB, int layerMask, float minDepth, float maxDepth);
    // 0x0600016B  slot 65535  RVA 0x048BF6F8
    public static int OverlapArea(UnityEngine.Vector2 pointA, UnityEngine.Vector2 pointB, UnityEngine.ContactFilter2D contactFilter, UnityEngine.Collider2D[] results);
    // 0x0600016C  slot 65535  RVA 0x048BF7F0
    public static int OverlapArea(UnityEngine.Vector2 pointA, UnityEngine.Vector2 pointB, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.Collider2D> results);
    // 0x0600016D  slot 65535  RVA 0x048BF8E8
    public static UnityEngine.Collider2D[] OverlapAreaAll(UnityEngine.Vector2 pointA, UnityEngine.Vector2 pointB);
    // 0x0600016E  slot 65535  RVA 0x048BFA9C
    public static UnityEngine.Collider2D[] OverlapAreaAll(UnityEngine.Vector2 pointA, UnityEngine.Vector2 pointB, int layerMask);
    // 0x0600016F  slot 65535  RVA 0x048BFB3C
    public static UnityEngine.Collider2D[] OverlapAreaAll(UnityEngine.Vector2 pointA, UnityEngine.Vector2 pointB, int layerMask, float minDepth);
    // 0x06000170  slot 65535  RVA 0x048BFBE4
    public static UnityEngine.Collider2D[] OverlapAreaAll(UnityEngine.Vector2 pointA, UnityEngine.Vector2 pointB, int layerMask, float minDepth, float maxDepth);
    // 0x06000171  slot 65535  RVA 0x048BF984
    private static UnityEngine.Collider2D[] OverlapAreaAllToBox_Internal(UnityEngine.Vector2 pointA, UnityEngine.Vector2 pointB, int layerMask, float minDepth, float maxDepth);
    // 0x06000172  slot 65535  RVA 0x048BFC8C
    public static int OverlapAreaNonAlloc(UnityEngine.Vector2 pointA, UnityEngine.Vector2 pointB, UnityEngine.Collider2D[] results);
    // 0x06000173  slot 65535  RVA 0x048BFDD8
    public static int OverlapAreaNonAlloc(UnityEngine.Vector2 pointA, UnityEngine.Vector2 pointB, UnityEngine.Collider2D[] results, int layerMask);
    // 0x06000174  slot 65535  RVA 0x048BFEC8
    public static int OverlapAreaNonAlloc(UnityEngine.Vector2 pointA, UnityEngine.Vector2 pointB, UnityEngine.Collider2D[] results, int layerMask, float minDepth);
    // 0x06000175  slot 65535  RVA 0x048BFFC0
    public static int OverlapAreaNonAlloc(UnityEngine.Vector2 pointA, UnityEngine.Vector2 pointB, UnityEngine.Collider2D[] results, int layerMask, float minDepth, float maxDepth);
    // 0x06000176  slot 65535  RVA 0x048C00B8
    public static UnityEngine.Collider2D OverlapCapsule(UnityEngine.Vector2 point, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D direction, float angle);
    // 0x06000177  slot 65535  RVA 0x048C021C
    public static UnityEngine.Collider2D OverlapCapsule(UnityEngine.Vector2 point, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D direction, float angle, int layerMask);
    // 0x06000178  slot 65535  RVA 0x048C0348
    public static UnityEngine.Collider2D OverlapCapsule(UnityEngine.Vector2 point, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D direction, float angle, int layerMask, float minDepth);
    // 0x06000179  slot 65535  RVA 0x048C0440
    public static UnityEngine.Collider2D OverlapCapsule(UnityEngine.Vector2 point, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D direction, float angle, int layerMask, float minDepth, float maxDepth);
    // 0x0600017A  slot 65535  RVA 0x048C0540
    public static int OverlapCapsule(UnityEngine.Vector2 point, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D direction, float angle, UnityEngine.ContactFilter2D contactFilter, UnityEngine.Collider2D[] results);
    // 0x0600017B  slot 65535  RVA 0x048C064C
    public static int OverlapCapsule(UnityEngine.Vector2 point, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D direction, float angle, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.Collider2D> results);
    // 0x0600017C  slot 65535  RVA 0x048C0758
    public static UnityEngine.Collider2D[] OverlapCapsuleAll(UnityEngine.Vector2 point, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D direction, float angle);
    // 0x0600017D  slot 65535  RVA 0x048C0908
    public static UnityEngine.Collider2D[] OverlapCapsuleAll(UnityEngine.Vector2 point, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D direction, float angle, int layerMask);
    // 0x0600017E  slot 65535  RVA 0x048C0A00
    public static UnityEngine.Collider2D[] OverlapCapsuleAll(UnityEngine.Vector2 point, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D direction, float angle, int layerMask, float minDepth);
    // 0x0600017F  slot 65535  RVA 0x048C0AF8
    public static UnityEngine.Collider2D[] OverlapCapsuleAll(UnityEngine.Vector2 point, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D direction, float angle, int layerMask, float minDepth, float maxDepth);
    // 0x06000180  slot 65535  RVA 0x048C0844
    private static UnityEngine.Collider2D[] OverlapCapsuleAll_Internal(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 point, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D direction, float angle, UnityEngine.ContactFilter2D contactFilter);
    // 0x06000181  slot 65535  RVA 0x048C0C78
    public static int OverlapCapsuleNonAlloc(UnityEngine.Vector2 point, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D direction, float angle, UnityEngine.Collider2D[] results);
    // 0x06000182  slot 65535  RVA 0x048C0E04
    public static int OverlapCapsuleNonAlloc(UnityEngine.Vector2 point, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D direction, float angle, UnityEngine.Collider2D[] results, int layerMask);
    // 0x06000183  slot 65535  RVA 0x048C0F04
    public static int OverlapCapsuleNonAlloc(UnityEngine.Vector2 point, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D direction, float angle, UnityEngine.Collider2D[] results, int layerMask, float minDepth);
    // 0x06000184  slot 65535  RVA 0x048C1004
    public static int OverlapCapsuleNonAlloc(UnityEngine.Vector2 point, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D direction, float angle, UnityEngine.Collider2D[] results, int layerMask, float minDepth, float maxDepth);
    // 0x06000185  slot 65535  RVA 0x048C110C
    public static int OverlapCollider(UnityEngine.Collider2D collider, UnityEngine.ContactFilter2D contactFilter, UnityEngine.Collider2D[] results);
    // 0x06000186  slot 65535  RVA 0x048C117C
    public static int OverlapCollider(UnityEngine.Collider2D collider, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.Collider2D> results);
    // 0x06000187  slot 65535  RVA 0x048C11EC
    public static int GetContacts(UnityEngine.Collider2D collider1, UnityEngine.Collider2D collider2, UnityEngine.ContactFilter2D contactFilter, UnityEngine.ContactPoint2D[] contacts);
    // 0x06000188  slot 65535  RVA 0x048C1348
    public static int GetContacts(UnityEngine.Collider2D collider, UnityEngine.ContactPoint2D[] contacts);
    // 0x06000189  slot 65535  RVA 0x048B0F40
    public static int GetContacts(UnityEngine.Collider2D collider, UnityEngine.ContactFilter2D contactFilter, UnityEngine.ContactPoint2D[] contacts);
    // 0x0600018A  slot 65535  RVA 0x048C1498
    public static int GetContacts(UnityEngine.Collider2D collider, UnityEngine.Collider2D[] colliders);
    // 0x0600018B  slot 65535  RVA 0x048B1340
    public static int GetContacts(UnityEngine.Collider2D collider, UnityEngine.ContactFilter2D contactFilter, UnityEngine.Collider2D[] colliders);
    // 0x0600018C  slot 65535  RVA 0x048C15E8
    public static int GetContacts(UnityEngine.Rigidbody2D rigidbody, UnityEngine.ContactPoint2D[] contacts);
    // 0x0600018D  slot 65535  RVA 0x048C1738
    public static int GetContacts(UnityEngine.Rigidbody2D rigidbody, UnityEngine.ContactFilter2D contactFilter, UnityEngine.ContactPoint2D[] contacts);
    // 0x0600018E  slot 65535  RVA 0x048C17DC
    public static int GetContacts(UnityEngine.Rigidbody2D rigidbody, UnityEngine.Collider2D[] colliders);
    // 0x0600018F  slot 65535  RVA 0x048C192C
    public static int GetContacts(UnityEngine.Rigidbody2D rigidbody, UnityEngine.ContactFilter2D contactFilter, UnityEngine.Collider2D[] colliders);
    // 0x06000190  slot 65535  RVA 0x048C1400
    private static int GetColliderContactsArray(UnityEngine.Collider2D collider, UnityEngine.ContactFilter2D contactFilter, UnityEngine.ContactPoint2D[] results);
    // 0x06000191  slot 65535  RVA 0x048C12A0
    private static int GetColliderColliderContactsArray(UnityEngine.Collider2D collider1, UnityEngine.Collider2D collider2, UnityEngine.ContactFilter2D contactFilter, UnityEngine.ContactPoint2D[] results);
    // 0x06000192  slot 65535  RVA 0x048C16A0
    private static int GetRigidbodyContactsArray(UnityEngine.Rigidbody2D rigidbody, UnityEngine.ContactFilter2D contactFilter, UnityEngine.ContactPoint2D[] results);
    // 0x06000193  slot 65535  RVA 0x048C1550
    private static int GetColliderContactsCollidersOnlyArray(UnityEngine.Collider2D collider, UnityEngine.ContactFilter2D contactFilter, UnityEngine.Collider2D[] results);
    // 0x06000194  slot 65535  RVA 0x048C1894
    private static int GetRigidbodyContactsCollidersOnlyArray(UnityEngine.Rigidbody2D rigidbody, UnityEngine.ContactFilter2D contactFilter, UnityEngine.Collider2D[] results);
    // 0x06000195  slot 65535  RVA 0x048C1B98
    public static int GetContacts(UnityEngine.Collider2D collider1, UnityEngine.Collider2D collider2, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.ContactPoint2D> contacts);
    // 0x06000196  slot 65535  RVA 0x048C1CF4
    public static int GetContacts(UnityEngine.Collider2D collider, System.Collections.Generic.List<UnityEngine.ContactPoint2D> contacts);
    // 0x06000197  slot 65535  RVA 0x048B109C
    public static int GetContacts(UnityEngine.Collider2D collider, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.ContactPoint2D> contacts);
    // 0x06000198  slot 65535  RVA 0x048C1E44
    public static int GetContacts(UnityEngine.Collider2D collider, System.Collections.Generic.List<UnityEngine.Collider2D> colliders);
    // 0x06000199  slot 65535  RVA 0x048B149C
    public static int GetContacts(UnityEngine.Collider2D collider, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.Collider2D> colliders);
    // 0x0600019A  slot 65535  RVA 0x048C1F94
    public static int GetContacts(UnityEngine.Rigidbody2D rigidbody, System.Collections.Generic.List<UnityEngine.ContactPoint2D> contacts);
    // 0x0600019B  slot 65535  RVA 0x048C20E4
    public static int GetContacts(UnityEngine.Rigidbody2D rigidbody, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.ContactPoint2D> contacts);
    // 0x0600019C  slot 65535  RVA 0x048C2188
    public static int GetContacts(UnityEngine.Rigidbody2D rigidbody, System.Collections.Generic.List<UnityEngine.Collider2D> colliders);
    // 0x0600019D  slot 65535  RVA 0x048C22D8
    public static int GetContacts(UnityEngine.Rigidbody2D rigidbody, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.Collider2D> colliders);
    // 0x0600019E  slot 65535  RVA 0x048C1DAC
    private static int GetColliderContactsList(UnityEngine.Collider2D collider, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.ContactPoint2D> results);
    // 0x0600019F  slot 65535  RVA 0x048C1C4C
    private static int GetColliderColliderContactsList(UnityEngine.Collider2D collider1, UnityEngine.Collider2D collider2, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.ContactPoint2D> results);
    // 0x060001A0  slot 65535  RVA 0x048C204C
    private static int GetRigidbodyContactsList(UnityEngine.Rigidbody2D rigidbody, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.ContactPoint2D> results);
    // 0x060001A1  slot 65535  RVA 0x048C1EFC
    private static int GetColliderContactsCollidersOnlyList(UnityEngine.Collider2D collider, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.Collider2D> results);
    // 0x060001A2  slot 65535  RVA 0x048C2240
    private static int GetRigidbodyContactsCollidersOnlyList(UnityEngine.Rigidbody2D rigidbody, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.Collider2D> results);
    // 0x060001A3  slot 65535  RVA 0x048C2544
    internal static void SetEditorDragMovement(bool dragging, UnityEngine.GameObject[] objs);
    // 0x060001A4  slot 65535  RVA 0x048C28E0
    public void .ctor();
    // 0x060001A5  slot 65535  RVA 0x048C28E8
    private static void .cctor();
    // 0x060001A6  slot 65535  RVA 0x048B34D8
    private static void get_gravity_Injected(UnityEngine.Vector2 ret);
    // 0x060001A7  slot 65535  RVA 0x048B359C
    private static void set_gravity_Injected(UnityEngine.Vector2 value);
    // 0x060001A8  slot 65535  RVA 0x048B3908
    private static void get_jobOptions_Injected(UnityEngine.PhysicsJobOptions2D ret);
    // 0x060001A9  slot 65535  RVA 0x048B39C8
    private static void set_jobOptions_Injected(UnityEngine.PhysicsJobOptions2D value);
    // 0x060001AA  slot 65535  RVA 0x048B420C
    private static void get_colliderAwakeColor_Injected(UnityEngine.Color ret);
    // 0x060001AB  slot 65535  RVA 0x048B42DC
    private static void set_colliderAwakeColor_Injected(UnityEngine.Color value);
    // 0x060001AC  slot 65535  RVA 0x048B43B0
    private static void get_colliderAsleepColor_Injected(UnityEngine.Color ret);
    // 0x060001AD  slot 65535  RVA 0x048B4480
    private static void set_colliderAsleepColor_Injected(UnityEngine.Color value);
    // 0x060001AE  slot 65535  RVA 0x048B4554
    private static void get_colliderContactColor_Injected(UnityEngine.Color ret);
    // 0x060001AF  slot 65535  RVA 0x048B4624
    private static void set_colliderContactColor_Injected(UnityEngine.Color value);
    // 0x060001B0  slot 65535  RVA 0x048B46F8
    private static void get_colliderAABBColor_Injected(UnityEngine.Color ret);
    // 0x060001B1  slot 65535  RVA 0x048B47C8
    private static void set_colliderAABBColor_Injected(UnityEngine.Color value);
    // 0x060001B2  slot 65535  RVA 0x048B4914
    private static bool Simulate_Internal_Injected(UnityEngine.PhysicsScene2D physicsScene, float step);
    // 0x060001B3  slot 65535  RVA 0x048B5108
    private static bool IsTouching_TwoCollidersWithFilter_Injected(UnityEngine.Collider2D collider1, UnityEngine.Collider2D collider2, UnityEngine.ContactFilter2D contactFilter);
    // 0x060001B4  slot 65535  RVA 0x048B5290
    private static bool IsTouching_SingleColliderWithFilter_Injected(UnityEngine.Collider2D collider, UnityEngine.ContactFilter2D contactFilter);
    // 0x060001B5  slot 65535  RVA 0x048B5468
    private static void Distance_Internal_Injected(UnityEngine.Collider2D colliderA, UnityEngine.Collider2D colliderB, UnityEngine.ColliderDistance2D ret);
    // 0x060001B6  slot 65535  RVA 0x048B5700
    private static void ClosestPoint_Collider_Injected(UnityEngine.Vector2 position, UnityEngine.Collider2D collider, UnityEngine.Vector2 ret);
    // 0x060001B7  slot 65535  RVA 0x048B5758
    private static void ClosestPoint_Rigidbody_Injected(UnityEngine.Vector2 position, UnityEngine.Rigidbody2D rigidbody, UnityEngine.Vector2 ret);
    // 0x060001B8  slot 65535  RVA 0x048B6330
    private static UnityEngine.RaycastHit2D[] LinecastAll_Internal_Injected(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 start, UnityEngine.Vector2 end, UnityEngine.ContactFilter2D contactFilter);
    // 0x060001B9  slot 65535  RVA 0x048B7B68
    private static UnityEngine.RaycastHit2D[] RaycastAll_Internal_Injected(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 origin, UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter);
    // 0x060001BA  slot 65535  RVA 0x048B8B2C
    private static UnityEngine.RaycastHit2D[] CircleCastAll_Internal_Injected(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 origin, float radius, UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter);
    // 0x060001BB  slot 65535  RVA 0x048BA168
    private static UnityEngine.RaycastHit2D[] BoxCastAll_Internal_Injected(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 origin, UnityEngine.Vector2 size, float angle, UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter);
    // 0x060001BC  slot 65535  RVA 0x048BB5AC
    private static UnityEngine.RaycastHit2D[] CapsuleCastAll_Internal_Injected(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 origin, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D capsuleDirection, float angle, UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter);
    // 0x060001BD  slot 65535  RVA 0x048BC5A0
    private static UnityEngine.RaycastHit2D[] GetRayIntersectionAll_Internal_Injected(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector3 origin, UnityEngine.Vector3 direction, float distance, int layerMask);
    // 0x060001BE  slot 65535  RVA 0x048BD190
    private static UnityEngine.Collider2D[] OverlapPointAll_Internal_Injected(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 point, UnityEngine.ContactFilter2D contactFilter);
    // 0x060001BF  slot 65535  RVA 0x048BDF24
    private static UnityEngine.Collider2D[] OverlapCircleAll_Internal_Injected(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 point, float radius, UnityEngine.ContactFilter2D contactFilter);
    // 0x060001C0  slot 65535  RVA 0x048BEE18
    private static UnityEngine.Collider2D[] OverlapBoxAll_Internal_Injected(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 point, UnityEngine.Vector2 size, float angle, UnityEngine.ContactFilter2D contactFilter);
    // 0x060001C1  slot 65535  RVA 0x048C0BF8
    private static UnityEngine.Collider2D[] OverlapCapsuleAll_Internal_Injected(UnityEngine.PhysicsScene2D physicsScene, UnityEngine.Vector2 point, UnityEngine.Vector2 size, UnityEngine.CapsuleDirection2D direction, float angle, UnityEngine.ContactFilter2D contactFilter);
    // 0x060001C2  slot 65535  RVA 0x048C19D0
    private static int GetColliderContactsArray_Injected(UnityEngine.Collider2D collider, UnityEngine.ContactFilter2D contactFilter, UnityEngine.ContactPoint2D[] results);
    // 0x060001C3  slot 65535  RVA 0x048C1A28
    private static int GetColliderColliderContactsArray_Injected(UnityEngine.Collider2D collider1, UnityEngine.Collider2D collider2, UnityEngine.ContactFilter2D contactFilter, UnityEngine.ContactPoint2D[] results);
    // 0x060001C4  slot 65535  RVA 0x048C1A90
    private static int GetRigidbodyContactsArray_Injected(UnityEngine.Rigidbody2D rigidbody, UnityEngine.ContactFilter2D contactFilter, UnityEngine.ContactPoint2D[] results);
    // 0x060001C5  slot 65535  RVA 0x048C1AE8
    private static int GetColliderContactsCollidersOnlyArray_Injected(UnityEngine.Collider2D collider, UnityEngine.ContactFilter2D contactFilter, UnityEngine.Collider2D[] results);
    // 0x060001C6  slot 65535  RVA 0x048C1B40
    private static int GetRigidbodyContactsCollidersOnlyArray_Injected(UnityEngine.Rigidbody2D rigidbody, UnityEngine.ContactFilter2D contactFilter, UnityEngine.Collider2D[] results);
    // 0x060001C7  slot 65535  RVA 0x048C237C
    private static int GetColliderContactsList_Injected(UnityEngine.Collider2D collider, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.ContactPoint2D> results);
    // 0x060001C8  slot 65535  RVA 0x048C23D4
    private static int GetColliderColliderContactsList_Injected(UnityEngine.Collider2D collider1, UnityEngine.Collider2D collider2, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.ContactPoint2D> results);
    // 0x060001C9  slot 65535  RVA 0x048C243C
    private static int GetRigidbodyContactsList_Injected(UnityEngine.Rigidbody2D rigidbody, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.ContactPoint2D> results);
    // 0x060001CA  slot 65535  RVA 0x048C2494
    private static int GetColliderContactsCollidersOnlyList_Injected(UnityEngine.Collider2D collider, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.Collider2D> results);
    // 0x060001CB  slot 65535  RVA 0x048C24EC
    private static int GetRigidbodyContactsCollidersOnlyList_Injected(UnityEngine.Rigidbody2D rigidbody, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.Collider2D> results);
    // 0x17000001
    public T defaultPhysicsScene { get; set; }
    // 0x17000002
    public T velocityIterations { get; set; }
    // 0x17000003
    public T positionIterations { get; set; }
    // 0x17000004
    public T gravity { get; set; }
    // 0x17000005
    public T queriesHitTriggers { get; set; }
    // 0x17000006
    public T queriesStartInColliders { get; set; }
    // 0x17000007
    public T callbacksOnDisable { get; set; }
    // 0x17000008
    public ArrayType reuseCollisionCallbacks { get; set; }
    // 0x17000009
    public ReturnType autoSyncTransforms { get; set; }
    // 0x1700000A
    public FieldType simulationMode { get; set; }
    // 0x1700000B
    public FieldType jobOptions { get; set; }
    // 0x1700000C
    public ReturnType velocityThreshold { get; set; }
    // 0x1700000D
    public ReturnType maxLinearCorrection { get; set; }
    // 0x1700000E
    public ReturnType maxAngularCorrection { get; set; }
    // 0x1700000F
    public T maxTranslationSpeed { get; set; }
    // 0x17000010
    public FieldType maxRotationSpeed { get; set; }
    // 0x17000011
    public FieldType defaultContactOffset { get; set; }
    // 0x17000012
    public U baumgarteScale { get; set; }
    // 0x17000013
    public T baumgarteTOIScale { get; set; }
    // 0x17000014
    public T timeToSleep { get; set; }
    // 0x17000015
    public T linearSleepTolerance { get; set; }
    // 0x17000016
    public T angularSleepTolerance { get; set; }
    // 0x17000017
    public T alwaysShowColliders { get; set; }
    // 0x17000018
    public T showColliderSleep { get; set; }
    // 0x17000019
    public T showColliderContacts { get; set; }
    // 0x1700001A
    public T showColliderAABB { get; set; }
    // 0x1700001B
    public T contactArrowScale { get; set; }
    // 0x1700001C
    public T colliderAwakeColor { get; set; }
    // 0x1700001D
    public T colliderAsleepColor { get; set; }
    // 0x1700001E
    public T colliderContactColor { get; set; }
    // 0x1700001F
    public T colliderAABBColor { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000004
  public sealed enum SimulationMode2D
  {
    // 0x04000006
    int value__;
    // 0x04000007
    UnityEngine.SimulationMode2D FixedUpdate;
    // 0x04000008
    UnityEngine.SimulationMode2D Update;
    // 0x04000009
    UnityEngine.SimulationMode2D Script;
  }
}

namespace UnityEngine
{
  // token 0x02000005
  public sealed enum CapsuleDirection2D
  {
    // 0x0400000A
    int value__;
    // 0x0400000B
    UnityEngine.CapsuleDirection2D Vertical;
    // 0x0400000C
    UnityEngine.CapsuleDirection2D Horizontal;
  }
}

namespace UnityEngine
{
  // token 0x02000006
  public sealed enum RigidbodyConstraints2D
  {
    // 0x0400000D
    int value__;
    // 0x0400000E
    UnityEngine.RigidbodyConstraints2D None;
    // 0x0400000F
    UnityEngine.RigidbodyConstraints2D FreezePositionX;
    // 0x04000010
    UnityEngine.RigidbodyConstraints2D FreezePositionY;
    // 0x04000011
    UnityEngine.RigidbodyConstraints2D FreezeRotation;
    // 0x04000012
    UnityEngine.RigidbodyConstraints2D FreezePosition;
    // 0x04000013
    UnityEngine.RigidbodyConstraints2D FreezeAll;
  }
}

namespace UnityEngine
{
  // token 0x02000007
  public sealed enum RigidbodyInterpolation2D
  {
    // 0x04000014
    int value__;
    // 0x04000015
    UnityEngine.RigidbodyInterpolation2D None;
    // 0x04000016
    UnityEngine.RigidbodyInterpolation2D Interpolate;
    // 0x04000017
    UnityEngine.RigidbodyInterpolation2D Extrapolate;
  }
}

namespace UnityEngine
{
  // token 0x02000008
  public sealed enum RigidbodySleepMode2D
  {
    // 0x04000018
    int value__;
    // 0x04000019
    UnityEngine.RigidbodySleepMode2D NeverSleep;
    // 0x0400001A
    UnityEngine.RigidbodySleepMode2D StartAwake;
    // 0x0400001B
    UnityEngine.RigidbodySleepMode2D StartAsleep;
  }
}

namespace UnityEngine
{
  // token 0x02000009
  public sealed enum CollisionDetectionMode2D
  {
    // 0x0400001C
    int value__;
    // 0x0400001D
    UnityEngine.CollisionDetectionMode2D None;
    // 0x0400001E
    UnityEngine.CollisionDetectionMode2D Discrete;
    // 0x0400001F
    UnityEngine.CollisionDetectionMode2D Continuous;
  }
}

namespace UnityEngine
{
  // token 0x0200000A
  public sealed enum RigidbodyType2D
  {
    // 0x04000020
    int value__;
    // 0x04000021
    UnityEngine.RigidbodyType2D Dynamic;
    // 0x04000022
    UnityEngine.RigidbodyType2D Kinematic;
    // 0x04000023
    UnityEngine.RigidbodyType2D Static;
  }
}

namespace UnityEngine
{
  // token 0x0200000B
  public sealed enum ForceMode2D
  {
    // 0x04000024
    int value__;
    // 0x04000025
    UnityEngine.ForceMode2D Force;
    // 0x04000026
    UnityEngine.ForceMode2D Impulse;
  }
}

namespace UnityEngine
{
  // token 0x0200000C
  internal sealed enum ColliderErrorState2D
  {
    // 0x04000027
    int value__;
    // 0x04000028
    UnityEngine.ColliderErrorState2D None;
    // 0x04000029
    UnityEngine.ColliderErrorState2D NoShapes;
    // 0x0400002A
    UnityEngine.ColliderErrorState2D RemovedShapes;
  }
}

namespace UnityEngine
{
  // token 0x0200000D
  public sealed struct ColliderDistance2D
  {
    // 0x0400002B
    UnityEngine.Vector2 m_PointA;
    // 0x0400002C
    UnityEngine.Vector2 m_PointB;
    // 0x0400002D
    UnityEngine.Vector2 m_Normal;
    // 0x0400002E
    float m_Distance;
    // 0x0400002F
    int m_IsValid;
  }
}

namespace UnityEngine
{
  // token 0x0200000E
  public sealed struct ContactFilter2D
  {
    // 0x04000030
    bool useTriggers;
    // 0x04000031
    bool useLayerMask;
    // 0x04000032
    bool useDepth;
    // 0x04000033
    bool useOutsideDepth;
    // 0x04000034
    bool useNormalAngle;
    // 0x04000035
    bool useOutsideNormalAngle;
    // 0x04000036
    UnityEngine.LayerMask layerMask;
    // 0x04000037
    float minDepth;
    // 0x04000038
    float maxDepth;
    // 0x04000039
    float minNormalAngle;
    // 0x0400003A
    float maxNormalAngle;
    // 0x060001CC  slot 65535  RVA 0x048B0EE8
    public UnityEngine.ContactFilter2D NoFilter();
    // 0x060001CD  slot 65535  RVA 0x048B2FBC
    private void CheckConsistency();
    // 0x060001CE  slot 65535  RVA 0x048B18B8
    public void SetLayerMask(UnityEngine.LayerMask layerMask);
    // 0x060001CF  slot 65535  RVA 0x048B303C
    public void SetDepth(float minDepth, float maxDepth);
    // 0x060001D0  slot 65535  RVA 0x048B1ED4
    internal static UnityEngine.ContactFilter2D CreateLegacyFilter(int layerMask, float minDepth, float maxDepth);
    // 0x060001D1  slot 65535  RVA 0x048B2FFC
    private static void CheckConsistency_Injected(UnityEngine.ContactFilter2D _unity_self);
  }
}

namespace UnityEngine
{
  // token 0x0200000F
  public class Collision2D
  {
    // 0x0400003B
    int m_Collider;
    // 0x0400003C
    int m_OtherCollider;
    // 0x0400003D
    int m_Rigidbody;
    // 0x0400003E
    int m_OtherRigidbody;
    // 0x0400003F
    UnityEngine.Vector2 m_RelativeVelocity;
    // 0x04000040
    int m_Enabled;
    // 0x04000041
    int m_ContactCount;
    // 0x04000042
    UnityEngine.ContactPoint2D[] m_ReusedContacts;
    // 0x04000043
    UnityEngine.ContactPoint2D[] m_LegacyContacts;
    // 0x060001D2  slot 65535  RVA 0x048B2624
    private UnityEngine.ContactPoint2D[] GetContacts_Internal();
    // 0x060001D3  slot 65535  RVA 0x048B263C
    public UnityEngine.Collider2D get_collider();
    // 0x060001D4  slot 65535  RVA 0x048B26F4
    public UnityEngine.Collider2D get_otherCollider();
    // 0x060001D5  slot 65535  RVA 0x048B27AC
    public UnityEngine.Rigidbody2D get_rigidbody();
    // 0x060001D6  slot 65535  RVA 0x048B2840
    public UnityEngine.Rigidbody2D get_otherRigidbody();
    // 0x060001D7  slot 65535  RVA 0x048B28D4
    public UnityEngine.Transform get_transform();
    // 0x060001D8  slot 65535  RVA 0x048B2974
    public UnityEngine.GameObject get_gameObject();
    // 0x060001D9  slot 65535  RVA 0x048B2A14
    public UnityEngine.Vector2 get_relativeVelocity();
    // 0x060001DA  slot 65535  RVA 0x048B2A1C
    public bool get_enabled();
    // 0x060001DB  slot 65535  RVA 0x048B2A2C
    public UnityEngine.ContactPoint2D[] get_contacts();
    // 0x060001DC  slot 65535  RVA 0x048B2AA4
    public int get_contactCount();
    // 0x060001DD  slot 65535  RVA 0x048B2AAC
    public UnityEngine.ContactPoint2D GetContact(int index);
    // 0x060001DE  slot 65535  RVA 0x048B2BC0
    public int GetContacts(UnityEngine.ContactPoint2D[] contacts);
    // 0x060001DF  slot 65535  RVA 0x048B2C6C
    public int GetContacts(System.Collections.Generic.List<UnityEngine.ContactPoint2D> contacts);
    // 0x060001E0  slot 65535  RVA 0x048B2D44
    public void .ctor();
    // 0x17000020
    public T collider { get; set; }
    // 0x17000021
    public T otherCollider { get; set; }
    // 0x17000022
    public T rigidbody { get; set; }
    // 0x17000023
    public T otherRigidbody { get; set; }
    // 0x17000024
    public T transform { get; set; }
    // 0x17000025
    public T gameObject { get; set; }
    // 0x17000026
    public T relativeVelocity { get; set; }
    // 0x17000027
    public T enabled { get; set; }
    // 0x17000028
    public T contacts { get; set; }
    // 0x17000029
    public T contactCount { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000010
  public sealed struct ContactPoint2D
  {
    // 0x04000044
    UnityEngine.Vector2 m_Point;
    // 0x04000045
    UnityEngine.Vector2 m_Normal;
    // 0x04000046
    UnityEngine.Vector2 m_RelativeVelocity;
    // 0x04000047
    float m_Separation;
    // 0x04000048
    float m_NormalImpulse;
    // 0x04000049
    float m_TangentImpulse;
    // 0x0400004A
    int m_Collider;
    // 0x0400004B
    int m_OtherCollider;
    // 0x0400004C
    int m_Rigidbody;
    // 0x0400004D
    int m_OtherRigidbody;
    // 0x0400004E
    int m_Enabled;
    // 0x060001E1  slot 65535  RVA 0x048B3088
    public UnityEngine.Vector2 get_point();
    // 0x060001E2  slot 65535  RVA 0x048B3090
    public UnityEngine.Vector2 get_normal();
    // 0x060001E3  slot 65535  RVA 0x048B3098
    public float get_separation();
    // 0x060001E4  slot 65535  RVA 0x048B30A0
    public float get_normalImpulse();
    // 0x060001E5  slot 65535  RVA 0x048B30A8
    public float get_tangentImpulse();
    // 0x060001E6  slot 65535  RVA 0x048B30B0
    public UnityEngine.Vector2 get_relativeVelocity();
    // 0x060001E7  slot 65535  RVA 0x048B30B8
    public UnityEngine.Collider2D get_collider();
    // 0x060001E8  slot 65535  RVA 0x048B3170
    public UnityEngine.Collider2D get_otherCollider();
    // 0x060001E9  slot 65535  RVA 0x048B3228
    public UnityEngine.Rigidbody2D get_rigidbody();
    // 0x060001EA  slot 65535  RVA 0x048B32BC
    public UnityEngine.Rigidbody2D get_otherRigidbody();
    // 0x060001EB  slot 65535  RVA 0x048B3350
    public bool get_enabled();
    // 0x1700002A
    public T point { get; set; }
    // 0x1700002B
    public T normal { get; set; }
    // 0x1700002C
    public T separation { get; set; }
    // 0x1700002D
    public T normalImpulse { get; set; }
    // 0x1700002E
    public T tangentImpulse { get; set; }
    // 0x1700002F
    public T relativeVelocity { get; set; }
    // 0x17000030
    public T collider { get; set; }
    // 0x17000031
    public T otherCollider { get; set; }
    // 0x17000032
    public T rigidbody { get; set; }
    // 0x17000033
    public T otherRigidbody { get; set; }
    // 0x17000034
    public T enabled { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000011
  public sealed struct RaycastHit2D
  {
    // 0x0400004F
    UnityEngine.Vector2 m_Centroid;
    // 0x04000050
    UnityEngine.Vector2 m_Point;
    // 0x04000051
    UnityEngine.Vector2 m_Normal;
    // 0x04000052
    float m_Distance;
    // 0x04000053
    float m_Fraction;
    // 0x04000054
    int m_Collider;
    // 0x060001EC  slot 65535  RVA 0x048C5054
    public UnityEngine.Vector2 get_centroid();
    // 0x060001ED  slot 65535  RVA 0x048C505C
    public void set_centroid(UnityEngine.Vector2 value);
    // 0x060001EE  slot 65535  RVA 0x048C5064
    public UnityEngine.Vector2 get_point();
    // 0x060001EF  slot 65535  RVA 0x048C506C
    public void set_point(UnityEngine.Vector2 value);
    // 0x060001F0  slot 65535  RVA 0x048C5074
    public UnityEngine.Vector2 get_normal();
    // 0x060001F1  slot 65535  RVA 0x048C507C
    public void set_normal(UnityEngine.Vector2 value);
    // 0x060001F2  slot 65535  RVA 0x048C5084
    public float get_distance();
    // 0x060001F3  slot 65535  RVA 0x048C508C
    public void set_distance(float value);
    // 0x060001F4  slot 65535  RVA 0x048C5094
    public float get_fraction();
    // 0x060001F5  slot 65535  RVA 0x048C509C
    public void set_fraction(float value);
    // 0x060001F6  slot 65535  RVA 0x048C50A4
    public UnityEngine.Collider2D get_collider();
    // 0x060001F7  slot 65535  RVA 0x048C515C
    public UnityEngine.Rigidbody2D get_rigidbody();
    // 0x060001F8  slot 65535  RVA 0x048C5224
    public UnityEngine.Transform get_transform();
    // 0x060001F9  slot 65535  RVA 0x048C5320
    public static bool op_Implicit(UnityEngine.RaycastHit2D hit);
    // 0x060001FA  slot 65535  RVA 0x048C5398
    public int CompareTo(UnityEngine.RaycastHit2D other);
    // 0x17000035
    public T centroid { get; set; }
    // 0x17000036
    public T point { get; set; }
    // 0x17000037
    public T normal { get; set; }
    // 0x17000038
    public T distance { get; set; }
    // 0x17000039
    public T fraction { get; set; }
    // 0x1700003A
    public T collider { get; set; }
    // 0x1700003B
    public T rigidbody { get; set; }
    // 0x1700003C
    public TProcessor transform { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000012
  public sealed struct PhysicsJobOptions2D
  {
    // 0x04000055
    bool m_UseMultithreading;
    // 0x04000056
    bool m_UseConsistencySorting;
    // 0x04000057
    int m_InterpolationPosesPerJob;
    // 0x04000058
    int m_NewContactsPerJob;
    // 0x04000059
    int m_CollideContactsPerJob;
    // 0x0400005A
    int m_ClearFlagsPerJob;
    // 0x0400005B
    int m_ClearBodyForcesPerJob;
    // 0x0400005C
    int m_SyncDiscreteFixturesPerJob;
    // 0x0400005D
    int m_SyncContinuousFixturesPerJob;
    // 0x0400005E
    int m_FindNearestContactsPerJob;
    // 0x0400005F
    int m_UpdateTriggerContactsPerJob;
    // 0x04000060
    int m_IslandSolverCostThreshold;
    // 0x04000061
    int m_IslandSolverBodyCostScale;
    // 0x04000062
    int m_IslandSolverContactCostScale;
    // 0x04000063
    int m_IslandSolverJointCostScale;
    // 0x04000064
    int m_IslandSolverBodiesPerJob;
    // 0x04000065
    int m_IslandSolverContactsPerJob;
  }
}

namespace UnityEngine
{
  // token 0x02000013
  public sealed class Rigidbody2D : UnityEngine.Component
  {
    // 0x060001FB  slot 65535  RVA 0x048C5494
    public UnityEngine.Vector2 get_position();
    // 0x060001FC  slot 65535  RVA 0x048C553C
    public void set_position(UnityEngine.Vector2 value);
    // 0x060001FD  slot 65535  RVA 0x048C55E0
    public float get_rotation();
    // 0x060001FE  slot 65535  RVA 0x048C5620
    public void set_rotation(float value);
    // 0x060001FF  slot 65535  RVA 0x048C5670
    public void SetRotation(float angle);
    // 0x06000200  slot 65535  RVA 0x048C56C0
    private void SetRotation_Angle(float angle);
    // 0x06000201  slot 65535  RVA 0x048C5710
    public void SetRotation(UnityEngine.Quaternion rotation);
    // 0x06000202  slot 65535  RVA 0x048C5714
    private void SetRotation_Quaternion(UnityEngine.Quaternion rotation);
    // 0x06000203  slot 65535  RVA 0x048C57BC
    public void MovePosition(UnityEngine.Vector2 position);
    // 0x06000204  slot 65535  RVA 0x048C5860
    public void MoveRotation(float angle);
    // 0x06000205  slot 65535  RVA 0x048C58B0
    private void MoveRotation_Angle(float angle);
    // 0x06000206  slot 65535  RVA 0x048C5900
    public void MoveRotation(UnityEngine.Quaternion rotation);
    // 0x06000207  slot 65535  RVA 0x048C5904
    private void MoveRotation_Quaternion(UnityEngine.Quaternion rotation);
    // 0x06000208  slot 65535  RVA 0x048C59AC
    public UnityEngine.Vector2 get_velocity();
    // 0x06000209  slot 65535  RVA 0x048C5A54
    public void set_velocity(UnityEngine.Vector2 value);
    // 0x0600020A  slot 65535  RVA 0x048C5AF8
    public float get_angularVelocity();
    // 0x0600020B  slot 65535  RVA 0x048C5B38
    public void set_angularVelocity(float value);
    // 0x0600020C  slot 65535  RVA 0x048C5B88
    public bool get_useAutoMass();
    // 0x0600020D  slot 65535  RVA 0x048C5BC8
    public void set_useAutoMass(bool value);
    // 0x0600020E  slot 65535  RVA 0x048C5C18
    public float get_mass();
    // 0x0600020F  slot 65535  RVA 0x048C5C58
    public void set_mass(float value);
    // 0x06000210  slot 65535  RVA 0x048C5CA8
    public UnityEngine.PhysicsMaterial2D get_sharedMaterial();
    // 0x06000211  slot 65535  RVA 0x048C5CE8
    public void set_sharedMaterial(UnityEngine.PhysicsMaterial2D value);
    // 0x06000212  slot 65535  RVA 0x048C5D38
    public UnityEngine.Vector2 get_centerOfMass();
    // 0x06000213  slot 65535  RVA 0x048C5DE0
    public void set_centerOfMass(UnityEngine.Vector2 value);
    // 0x06000214  slot 65535  RVA 0x048C5E84
    public UnityEngine.Vector2 get_worldCenterOfMass();
    // 0x06000215  slot 65535  RVA 0x048C5F2C
    public float get_inertia();
    // 0x06000216  slot 65535  RVA 0x048C5F6C
    public void set_inertia(float value);
    // 0x06000217  slot 65535  RVA 0x048C5FBC
    public float get_drag();
    // 0x06000218  slot 65535  RVA 0x048C5FFC
    public void set_drag(float value);
    // 0x06000219  slot 65535  RVA 0x048C604C
    public float get_angularDrag();
    // 0x0600021A  slot 65535  RVA 0x048C608C
    public void set_angularDrag(float value);
    // 0x0600021B  slot 65535  RVA 0x048C60DC
    public float get_gravityScale();
    // 0x0600021C  slot 65535  RVA 0x048C611C
    public void set_gravityScale(float value);
    // 0x0600021D  slot 65535  RVA 0x048C616C
    public UnityEngine.RigidbodyType2D get_bodyType();
    // 0x0600021E  slot 65535  RVA 0x048C61AC
    public void set_bodyType(UnityEngine.RigidbodyType2D value);
    // 0x0600021F  slot 65535  RVA 0x048C2890
    internal void SetDragBehaviour(bool dragged);
    // 0x06000220  slot 65535  RVA 0x048C61FC
    public bool get_useFullKinematicContacts();
    // 0x06000221  slot 65535  RVA 0x048C623C
    public void set_useFullKinematicContacts(bool value);
    // 0x06000222  slot 65535  RVA 0x048C628C
    public bool get_isKinematic();
    // 0x06000223  slot 65535  RVA 0x048C62D8
    public void set_isKinematic(bool value);
    // 0x06000224  slot 65535  RVA 0x048C6330
    public bool get_fixedAngle();
    // 0x06000225  slot 65535  RVA 0x048C6370
    public void set_fixedAngle(bool value);
    // 0x06000226  slot 65535  RVA 0x048C63C0
    public bool get_freezeRotation();
    // 0x06000227  slot 65535  RVA 0x048C6400
    public void set_freezeRotation(bool value);
    // 0x06000228  slot 65535  RVA 0x048C6450
    public UnityEngine.RigidbodyConstraints2D get_constraints();
    // 0x06000229  slot 65535  RVA 0x048C6490
    public void set_constraints(UnityEngine.RigidbodyConstraints2D value);
    // 0x0600022A  slot 65535  RVA 0x048C64E0
    public bool IsSleeping();
    // 0x0600022B  slot 65535  RVA 0x048C6520
    public bool IsAwake();
    // 0x0600022C  slot 65535  RVA 0x048C6560
    public void Sleep();
    // 0x0600022D  slot 65535  RVA 0x048C65A0
    public void WakeUp();
    // 0x0600022E  slot 65535  RVA 0x048C65E0
    public bool get_simulated();
    // 0x0600022F  slot 65535  RVA 0x048C6620
    public void set_simulated(bool value);
    // 0x06000230  slot 65535  RVA 0x048C6670
    public UnityEngine.RigidbodyInterpolation2D get_interpolation();
    // 0x06000231  slot 65535  RVA 0x048C66B0
    public void set_interpolation(UnityEngine.RigidbodyInterpolation2D value);
    // 0x06000232  slot 65535  RVA 0x048C6700
    public UnityEngine.RigidbodySleepMode2D get_sleepMode();
    // 0x06000233  slot 65535  RVA 0x048C6740
    public void set_sleepMode(UnityEngine.RigidbodySleepMode2D value);
    // 0x06000234  slot 65535  RVA 0x048C6790
    public UnityEngine.CollisionDetectionMode2D get_collisionDetectionMode();
    // 0x06000235  slot 65535  RVA 0x048C67D0
    public void set_collisionDetectionMode(UnityEngine.CollisionDetectionMode2D value);
    // 0x06000236  slot 65535  RVA 0x048C6820
    public int get_attachedColliderCount();
    // 0x06000237  slot 65535  RVA 0x048C6860
    public bool IsTouching(UnityEngine.Collider2D collider);
    // 0x06000238  slot 65535  RVA 0x048C68B0
    public bool IsTouching(UnityEngine.Collider2D collider, UnityEngine.ContactFilter2D contactFilter);
    // 0x06000239  slot 65535  RVA 0x048C6924
    private bool IsTouching_OtherColliderWithFilter_Internal(UnityEngine.Collider2D collider, UnityEngine.ContactFilter2D contactFilter);
    // 0x0600023A  slot 65535  RVA 0x048C69D4
    public bool IsTouching(UnityEngine.ContactFilter2D contactFilter);
    // 0x0600023B  slot 65535  RVA 0x048C6A38
    private bool IsTouching_AnyColliderWithFilter_Internal(UnityEngine.ContactFilter2D contactFilter);
    // 0x0600023C  slot 65535  RVA 0x048C6AD8
    public bool IsTouchingLayers();
    // 0x0600023D  slot 65535  RVA 0x048C6B1C
    public bool IsTouchingLayers(int layerMask);
    // 0x0600023E  slot 65535  RVA 0x048C6B6C
    public bool OverlapPoint(UnityEngine.Vector2 point);
    // 0x0600023F  slot 65535  RVA 0x048C6C14
    public UnityEngine.ColliderDistance2D Distance(UnityEngine.Collider2D collider);
    // 0x06000240  slot 65535  RVA 0x048C6DD4
    private UnityEngine.ColliderDistance2D Distance_Internal(UnityEngine.Collider2D collider);
    // 0x06000241  slot 65535  RVA 0x048C6EA0
    public UnityEngine.Vector2 ClosestPoint(UnityEngine.Vector2 position);
    // 0x06000242  slot 65535  RVA 0x048C6F18
    public void AddForce(UnityEngine.Vector2 force);
    // 0x06000243  slot 65535  RVA 0x048C6F20
    public void AddForce(UnityEngine.Vector2 force, UnityEngine.ForceMode2D mode);
    // 0x06000244  slot 65535  RVA 0x048C6FD4
    public void AddRelativeForce(UnityEngine.Vector2 relativeForce);
    // 0x06000245  slot 65535  RVA 0x048C6FDC
    public void AddRelativeForce(UnityEngine.Vector2 relativeForce, UnityEngine.ForceMode2D mode);
    // 0x06000246  slot 65535  RVA 0x048C7090
    public void AddForceAtPosition(UnityEngine.Vector2 force, UnityEngine.Vector2 position);
    // 0x06000247  slot 65535  RVA 0x048C7098
    public void AddForceAtPosition(UnityEngine.Vector2 force, UnityEngine.Vector2 position, UnityEngine.ForceMode2D mode);
    // 0x06000248  slot 65535  RVA 0x048C716C
    public void AddTorque(float torque);
    // 0x06000249  slot 65535  RVA 0x048C71C0
    public void AddTorque(float torque, UnityEngine.ForceMode2D mode);
    // 0x0600024A  slot 65535  RVA 0x048C7220
    public UnityEngine.Vector2 GetPoint(UnityEngine.Vector2 point);
    // 0x0600024B  slot 65535  RVA 0x048C72D8
    public UnityEngine.Vector2 GetRelativePoint(UnityEngine.Vector2 relativePoint);
    // 0x0600024C  slot 65535  RVA 0x048C7390
    public UnityEngine.Vector2 GetVector(UnityEngine.Vector2 vector);
    // 0x0600024D  slot 65535  RVA 0x048C7448
    public UnityEngine.Vector2 GetRelativeVector(UnityEngine.Vector2 relativeVector);
    // 0x0600024E  slot 65535  RVA 0x048C7500
    public UnityEngine.Vector2 GetPointVelocity(UnityEngine.Vector2 point);
    // 0x0600024F  slot 65535  RVA 0x048C75B8
    public UnityEngine.Vector2 GetRelativePointVelocity(UnityEngine.Vector2 relativePoint);
    // 0x06000250  slot 65535  RVA 0x048C7670
    public int OverlapCollider(UnityEngine.ContactFilter2D contactFilter, UnityEngine.Collider2D[] results);
    // 0x06000251  slot 65535  RVA 0x048C76E0
    private int OverlapColliderArray_Internal(UnityEngine.ContactFilter2D contactFilter, UnityEngine.Collider2D[] results);
    // 0x06000252  slot 65535  RVA 0x048C7790
    public int OverlapCollider(UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.Collider2D> results);
    // 0x06000253  slot 65535  RVA 0x048C7800
    private int OverlapColliderList_Internal(UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.Collider2D> results);
    // 0x06000254  slot 65535  RVA 0x048C78B0
    public int GetContacts(UnityEngine.ContactPoint2D[] contacts);
    // 0x06000255  slot 65535  RVA 0x048C7968
    public int GetContacts(System.Collections.Generic.List<UnityEngine.ContactPoint2D> contacts);
    // 0x06000256  slot 65535  RVA 0x048C7A20
    public int GetContacts(UnityEngine.ContactFilter2D contactFilter, UnityEngine.ContactPoint2D[] contacts);
    // 0x06000257  slot 65535  RVA 0x048C7AC4
    public int GetContacts(UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.ContactPoint2D> contacts);
    // 0x06000258  slot 65535  RVA 0x048C7B68
    public int GetContacts(UnityEngine.Collider2D[] colliders);
    // 0x06000259  slot 65535  RVA 0x048C7C20
    public int GetContacts(System.Collections.Generic.List<UnityEngine.Collider2D> colliders);
    // 0x0600025A  slot 65535  RVA 0x048C7CD8
    public int GetContacts(UnityEngine.ContactFilter2D contactFilter, UnityEngine.Collider2D[] colliders);
    // 0x0600025B  slot 65535  RVA 0x048C7D7C
    public int GetContacts(UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.Collider2D> colliders);
    // 0x0600025C  slot 65535  RVA 0x048C7E20
    public int GetAttachedColliders(UnityEngine.Collider2D[] results);
    // 0x0600025D  slot 65535  RVA 0x048C7E70
    private int GetAttachedCollidersArray_Internal(UnityEngine.Collider2D[] results);
    // 0x0600025E  slot 65535  RVA 0x048C7EC0
    public int GetAttachedColliders(System.Collections.Generic.List<UnityEngine.Collider2D> results);
    // 0x0600025F  slot 65535  RVA 0x048C7F10
    private int GetAttachedCollidersList_Internal(System.Collections.Generic.List<UnityEngine.Collider2D> results);
    // 0x06000260  slot 65535  RVA 0x048C7F60
    public int Cast(UnityEngine.Vector2 direction, UnityEngine.RaycastHit2D[] results);
    // 0x06000261  slot 65535  RVA 0x048C7FE0
    public int Cast(UnityEngine.Vector2 direction, UnityEngine.RaycastHit2D[] results, float distance);
    // 0x06000262  slot 65535  RVA 0x048C7F6C
    private int CastArray_Internal(UnityEngine.Vector2 direction, float distance, UnityEngine.RaycastHit2D[] results);
    // 0x06000263  slot 65535  RVA 0x048C804C
    public int Cast(UnityEngine.Vector2 direction, System.Collections.Generic.List<UnityEngine.RaycastHit2D> results, float distance);
    // 0x06000264  slot 65535  RVA 0x048C8050
    private int CastList_Internal(UnityEngine.Vector2 direction, float distance, System.Collections.Generic.List<UnityEngine.RaycastHit2D> results);
    // 0x06000265  slot 65535  RVA 0x048C812C
    public int Cast(UnityEngine.Vector2 direction, UnityEngine.ContactFilter2D contactFilter, UnityEngine.RaycastHit2D[] results);
    // 0x06000266  slot 65535  RVA 0x048C81D8
    public int Cast(UnityEngine.Vector2 direction, UnityEngine.ContactFilter2D contactFilter, UnityEngine.RaycastHit2D[] results, float distance);
    // 0x06000267  slot 65535  RVA 0x048C8164
    private int CastFilteredArray_Internal(UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter, UnityEngine.RaycastHit2D[] results);
    // 0x06000268  slot 65535  RVA 0x048C8280
    public int Cast(UnityEngine.Vector2 direction, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.RaycastHit2D> results, float distance);
    // 0x06000269  slot 65535  RVA 0x048C82B0
    private int CastFilteredList_Internal(UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.RaycastHit2D> results);
    // 0x0600026A  slot 65535  RVA 0x048C839C
    public void .ctor();
    // 0x0600026B  slot 65535  RVA 0x048C54EC
    private void get_position_Injected(UnityEngine.Vector2 ret);
    // 0x0600026C  slot 65535  RVA 0x048C5590
    private void set_position_Injected(UnityEngine.Vector2 value);
    // 0x0600026D  slot 65535  RVA 0x048C576C
    private void SetRotation_Quaternion_Injected(UnityEngine.Quaternion rotation);
    // 0x0600026E  slot 65535  RVA 0x048C5810
    private void MovePosition_Injected(UnityEngine.Vector2 position);
    // 0x0600026F  slot 65535  RVA 0x048C595C
    private void MoveRotation_Quaternion_Injected(UnityEngine.Quaternion rotation);
    // 0x06000270  slot 65535  RVA 0x048C5A04
    private void get_velocity_Injected(UnityEngine.Vector2 ret);
    // 0x06000271  slot 65535  RVA 0x048C5AA8
    private void set_velocity_Injected(UnityEngine.Vector2 value);
    // 0x06000272  slot 65535  RVA 0x048C5D90
    private void get_centerOfMass_Injected(UnityEngine.Vector2 ret);
    // 0x06000273  slot 65535  RVA 0x048C5E34
    private void set_centerOfMass_Injected(UnityEngine.Vector2 value);
    // 0x06000274  slot 65535  RVA 0x048C5EDC
    private void get_worldCenterOfMass_Injected(UnityEngine.Vector2 ret);
    // 0x06000275  slot 65535  RVA 0x048C697C
    private bool IsTouching_OtherColliderWithFilter_Internal_Injected(UnityEngine.Collider2D collider, UnityEngine.ContactFilter2D contactFilter);
    // 0x06000276  slot 65535  RVA 0x048C6A88
    private bool IsTouching_AnyColliderWithFilter_Internal_Injected(UnityEngine.ContactFilter2D contactFilter);
    // 0x06000277  slot 65535  RVA 0x048C6BC4
    private bool OverlapPoint_Injected(UnityEngine.Vector2 point);
    // 0x06000278  slot 65535  RVA 0x048C6E48
    private void Distance_Internal_Injected(UnityEngine.Collider2D collider, UnityEngine.ColliderDistance2D ret);
    // 0x06000279  slot 65535  RVA 0x048C6F7C
    private void AddForce_Injected(UnityEngine.Vector2 force, UnityEngine.ForceMode2D mode);
    // 0x0600027A  slot 65535  RVA 0x048C7038
    private void AddRelativeForce_Injected(UnityEngine.Vector2 relativeForce, UnityEngine.ForceMode2D mode);
    // 0x0600027B  slot 65535  RVA 0x048C7104
    private void AddForceAtPosition_Injected(UnityEngine.Vector2 force, UnityEngine.Vector2 position, UnityEngine.ForceMode2D mode);
    // 0x0600027C  slot 65535  RVA 0x048C7280
    private void GetPoint_Injected(UnityEngine.Vector2 point, UnityEngine.Vector2 ret);
    // 0x0600027D  slot 65535  RVA 0x048C7338
    private void GetRelativePoint_Injected(UnityEngine.Vector2 relativePoint, UnityEngine.Vector2 ret);
    // 0x0600027E  slot 65535  RVA 0x048C73F0
    private void GetVector_Injected(UnityEngine.Vector2 vector, UnityEngine.Vector2 ret);
    // 0x0600027F  slot 65535  RVA 0x048C74A8
    private void GetRelativeVector_Injected(UnityEngine.Vector2 relativeVector, UnityEngine.Vector2 ret);
    // 0x06000280  slot 65535  RVA 0x048C7560
    private void GetPointVelocity_Injected(UnityEngine.Vector2 point, UnityEngine.Vector2 ret);
    // 0x06000281  slot 65535  RVA 0x048C7618
    private void GetRelativePointVelocity_Injected(UnityEngine.Vector2 relativePoint, UnityEngine.Vector2 ret);
    // 0x06000282  slot 65535  RVA 0x048C7738
    private int OverlapColliderArray_Internal_Injected(UnityEngine.ContactFilter2D contactFilter, UnityEngine.Collider2D[] results);
    // 0x06000283  slot 65535  RVA 0x048C7858
    private int OverlapColliderList_Internal_Injected(UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.Collider2D> results);
    // 0x06000284  slot 65535  RVA 0x048C7FE4
    private int CastArray_Internal_Injected(UnityEngine.Vector2 direction, float distance, UnityEngine.RaycastHit2D[] results);
    // 0x06000285  slot 65535  RVA 0x048C80C4
    private int CastList_Internal_Injected(UnityEngine.Vector2 direction, float distance, System.Collections.Generic.List<UnityEngine.RaycastHit2D> results);
    // 0x06000286  slot 65535  RVA 0x048C8208
    private int CastFilteredArray_Internal_Injected(UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter, UnityEngine.RaycastHit2D[] results);
    // 0x06000287  slot 65535  RVA 0x048C8324
    private int CastFilteredList_Internal_Injected(UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.RaycastHit2D> results);
    // 0x1700003D
    public T position { get; set; }
    // 0x1700003E
    public T rotation { get; set; }
    // 0x1700003F
    public ArrayType velocity { get; set; }
    // 0x17000040
    public ReturnType angularVelocity { get; set; }
    // 0x17000041
    public FieldType useAutoMass { get; set; }
    // 0x17000042
    public FieldType mass { get; set; }
    // 0x17000043
    public ReturnType sharedMaterial { get; set; }
    // 0x17000044
    public ReturnType centerOfMass { get; set; }
    // 0x17000045
    public ReturnType worldCenterOfMass { get; set; }
    // 0x17000046
    public T inertia { get; set; }
    // 0x17000047
    public FieldType drag { get; set; }
    // 0x17000048
    public FieldType angularDrag { get; set; }
    // 0x17000049
    public T gravityScale { get; set; }
    // 0x1700004A
    public T bodyType { get; set; }
    // 0x1700004B
    public T useFullKinematicContacts { get; set; }
    // 0x1700004C
    public T isKinematic { get; set; }
    // 0x1700004D
    public T fixedAngle { get; set; }
    // 0x1700004E
    public T freezeRotation { get; set; }
    // 0x1700004F
    public T constraints { get; set; }
    // 0x17000050
    public T simulated { get; set; }
    // 0x17000051
    public T interpolation { get; set; }
    // 0x17000052
    public T sleepMode { get; set; }
    // 0x17000053
    public T collisionDetectionMode { get; set; }
    // 0x17000054
    public T attachedColliderCount { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000014
  public class Collider2D : UnityEngine.Behaviour
  {
    // 0x06000288  slot 65535  RVA 0x048AFF30
    public float get_density();
    // 0x06000289  slot 65535  RVA 0x048AFF70
    public void set_density(float value);
    // 0x0600028A  slot 65535  RVA 0x048AFFC0
    public bool get_isTrigger();
    // 0x0600028B  slot 65535  RVA 0x048B0000
    public void set_isTrigger(bool value);
    // 0x0600028C  slot 65535  RVA 0x048B0050
    public bool get_usedByEffector();
    // 0x0600028D  slot 65535  RVA 0x048B0090
    public void set_usedByEffector(bool value);
    // 0x0600028E  slot 65535  RVA 0x048B00E0
    public bool get_usedByComposite();
    // 0x0600028F  slot 65535  RVA 0x048B0120
    public void set_usedByComposite(bool value);
    // 0x06000290  slot 65535  RVA 0x048B0170
    public UnityEngine.CompositeCollider2D get_composite();
    // 0x06000291  slot 65535  RVA 0x048B01B0
    public UnityEngine.Vector2 get_offset();
    // 0x06000292  slot 65535  RVA 0x048B0258
    public void set_offset(UnityEngine.Vector2 value);
    // 0x06000293  slot 65535  RVA 0x048B02FC
    public UnityEngine.Rigidbody2D get_attachedRigidbody();
    // 0x06000294  slot 65535  RVA 0x048B033C
    public int get_shapeCount();
    // 0x06000295  slot 65535  RVA 0x048B037C
    public UnityEngine.Mesh CreateMesh(bool useBodyPosition, bool useBodyRotation);
    // 0x06000296  slot 65535  RVA 0x048B03D4
    public uint GetShapeHash();
    // 0x06000297  slot 65535  RVA 0x048B0414
    public UnityEngine.Bounds get_bounds();
    // 0x06000298  slot 65535  RVA 0x048B04D0
    internal UnityEngine.ColliderErrorState2D get_errorState();
    // 0x06000299  slot 65535  RVA 0x048B0510
    internal bool get_compositeCapable();
    // 0x0600029A  slot 65535  RVA 0x048B0550
    public UnityEngine.PhysicsMaterial2D get_sharedMaterial();
    // 0x0600029B  slot 65535  RVA 0x048B0590
    public void set_sharedMaterial(UnityEngine.PhysicsMaterial2D value);
    // 0x0600029C  slot 65535  RVA 0x048B05E0
    public float get_friction();
    // 0x0600029D  slot 65535  RVA 0x048B0620
    public float get_bounciness();
    // 0x0600029E  slot 65535  RVA 0x048B0660
    public bool IsTouching(UnityEngine.Collider2D collider);
    // 0x0600029F  slot 65535  RVA 0x048B06B0
    public bool IsTouching(UnityEngine.Collider2D collider, UnityEngine.ContactFilter2D contactFilter);
    // 0x060002A0  slot 65535  RVA 0x048B0724
    private bool IsTouching_OtherColliderWithFilter(UnityEngine.Collider2D collider, UnityEngine.ContactFilter2D contactFilter);
    // 0x060002A1  slot 65535  RVA 0x048B07D4
    public bool IsTouching(UnityEngine.ContactFilter2D contactFilter);
    // 0x060002A2  slot 65535  RVA 0x048B0838
    private bool IsTouching_AnyColliderWithFilter(UnityEngine.ContactFilter2D contactFilter);
    // 0x060002A3  slot 65535  RVA 0x048B08D8
    public bool IsTouchingLayers();
    // 0x060002A4  slot 65535  RVA 0x048B091C
    public bool IsTouchingLayers(int layerMask);
    // 0x060002A5  slot 65535  RVA 0x048B096C
    public bool OverlapPoint(UnityEngine.Vector2 point);
    // 0x060002A6  slot 65535  RVA 0x048B0A14
    public UnityEngine.ColliderDistance2D Distance(UnityEngine.Collider2D collider);
    // 0x060002A7  slot 65535  RVA 0x048B0C70
    public int OverlapCollider(UnityEngine.ContactFilter2D contactFilter, UnityEngine.Collider2D[] results);
    // 0x060002A8  slot 65535  RVA 0x048B0D50
    public int OverlapCollider(UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.Collider2D> results);
    // 0x060002A9  slot 65535  RVA 0x048B0E30
    public int GetContacts(UnityEngine.ContactPoint2D[] contacts);
    // 0x060002AA  slot 65535  RVA 0x048B0FE4
    public int GetContacts(System.Collections.Generic.List<UnityEngine.ContactPoint2D> contacts);
    // 0x060002AB  slot 65535  RVA 0x048B1140
    public int GetContacts(UnityEngine.ContactFilter2D contactFilter, UnityEngine.ContactPoint2D[] contacts);
    // 0x060002AC  slot 65535  RVA 0x048B11E4
    public int GetContacts(UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.ContactPoint2D> contacts);
    // 0x060002AD  slot 65535  RVA 0x048B1288
    public int GetContacts(UnityEngine.Collider2D[] colliders);
    // 0x060002AE  slot 65535  RVA 0x048B13E4
    public int GetContacts(System.Collections.Generic.List<UnityEngine.Collider2D> colliders);
    // 0x060002AF  slot 65535  RVA 0x048B1540
    public int GetContacts(UnityEngine.ContactFilter2D contactFilter, UnityEngine.Collider2D[] colliders);
    // 0x060002B0  slot 65535  RVA 0x048B15E4
    public int GetContacts(UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.Collider2D> colliders);
    // 0x060002B1  slot 65535  RVA 0x048B1688
    public int Cast(UnityEngine.Vector2 direction, UnityEngine.RaycastHit2D[] results);
    // 0x060002B2  slot 65535  RVA 0x048B1954
    public int Cast(UnityEngine.Vector2 direction, UnityEngine.RaycastHit2D[] results, float distance);
    // 0x060002B3  slot 65535  RVA 0x048B1A88
    public int Cast(UnityEngine.Vector2 direction, UnityEngine.RaycastHit2D[] results, float distance, bool ignoreSiblingColliders);
    // 0x060002B4  slot 65535  RVA 0x048B1BC0
    public int Cast(UnityEngine.Vector2 direction, UnityEngine.ContactFilter2D contactFilter, UnityEngine.RaycastHit2D[] results);
    // 0x060002B5  slot 65535  RVA 0x048B1C00
    public int Cast(UnityEngine.Vector2 direction, UnityEngine.ContactFilter2D contactFilter, UnityEngine.RaycastHit2D[] results, float distance);
    // 0x060002B6  slot 65535  RVA 0x048B1C38
    public int Cast(UnityEngine.Vector2 direction, UnityEngine.ContactFilter2D contactFilter, UnityEngine.RaycastHit2D[] results, float distance, bool ignoreSiblingColliders);
    // 0x060002B7  slot 65535  RVA 0x048B18C8
    private int CastArray_Internal(UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter, bool ignoreSiblingColliders, UnityEngine.RaycastHit2D[] results);
    // 0x060002B8  slot 65535  RVA 0x048B1CF4
    public int Cast(UnityEngine.Vector2 direction, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.RaycastHit2D> results, float distance, bool ignoreSiblingColliders);
    // 0x060002B9  slot 65535  RVA 0x048B1D30
    private int CastList_Internal(UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter, bool ignoreSiblingColliders, System.Collections.Generic.List<UnityEngine.RaycastHit2D> results);
    // 0x060002BA  slot 65535  RVA 0x048B1E3C
    public int Raycast(UnityEngine.Vector2 direction, UnityEngine.RaycastHit2D[] results);
    // 0x060002BB  slot 65535  RVA 0x048B2054
    public int Raycast(UnityEngine.Vector2 direction, UnityEngine.RaycastHit2D[] results, float distance);
    // 0x060002BC  slot 65535  RVA 0x048B20EC
    public int Raycast(UnityEngine.Vector2 direction, UnityEngine.RaycastHit2D[] results, float distance, int layerMask);
    // 0x060002BD  slot 65535  RVA 0x048B2184
    public int Raycast(UnityEngine.Vector2 direction, UnityEngine.RaycastHit2D[] results, float distance, int layerMask, float minDepth);
    // 0x060002BE  slot 65535  RVA 0x048B2218
    public int Raycast(UnityEngine.Vector2 direction, UnityEngine.RaycastHit2D[] results, float distance, int layerMask, float minDepth, float maxDepth);
    // 0x060002BF  slot 65535  RVA 0x048B22A8
    public int Raycast(UnityEngine.Vector2 direction, UnityEngine.ContactFilter2D contactFilter, UnityEngine.RaycastHit2D[] results);
    // 0x060002C0  slot 65535  RVA 0x048B22E0
    public int Raycast(UnityEngine.Vector2 direction, UnityEngine.ContactFilter2D contactFilter, UnityEngine.RaycastHit2D[] results, float distance);
    // 0x060002C1  slot 65535  RVA 0x048B1FE0
    private int RaycastArray_Internal(UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter, UnityEngine.RaycastHit2D[] results);
    // 0x060002C2  slot 65535  RVA 0x048B2388
    public int Raycast(UnityEngine.Vector2 direction, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.RaycastHit2D> results, float distance);
    // 0x060002C3  slot 65535  RVA 0x048B23B8
    private int RaycastList_Internal(UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.RaycastHit2D> results);
    // 0x060002C4  slot 65535  RVA 0x048B24A4
    public UnityEngine.Vector2 ClosestPoint(UnityEngine.Vector2 position);
    // 0x060002C5  slot 65535  RVA 0x048B261C
    public void .ctor();
    // 0x060002C6  slot 65535  RVA 0x048B0208
    private void get_offset_Injected(UnityEngine.Vector2 ret);
    // 0x060002C7  slot 65535  RVA 0x048B02AC
    private void set_offset_Injected(UnityEngine.Vector2 value);
    // 0x060002C8  slot 65535  RVA 0x048B0480
    private void get_bounds_Injected(UnityEngine.Bounds ret);
    // 0x060002C9  slot 65535  RVA 0x048B077C
    private bool IsTouching_OtherColliderWithFilter_Injected(UnityEngine.Collider2D collider, UnityEngine.ContactFilter2D contactFilter);
    // 0x060002CA  slot 65535  RVA 0x048B0888
    private bool IsTouching_AnyColliderWithFilter_Injected(UnityEngine.ContactFilter2D contactFilter);
    // 0x060002CB  slot 65535  RVA 0x048B09C4
    private bool OverlapPoint_Injected(UnityEngine.Vector2 point);
    // 0x060002CC  slot 65535  RVA 0x048B1C74
    private int CastArray_Internal_Injected(UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter, bool ignoreSiblingColliders, UnityEngine.RaycastHit2D[] results);
    // 0x060002CD  slot 65535  RVA 0x048B1DBC
    private int CastList_Internal_Injected(UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter, bool ignoreSiblingColliders, System.Collections.Generic.List<UnityEngine.RaycastHit2D> results);
    // 0x060002CE  slot 65535  RVA 0x048B2310
    private int RaycastArray_Internal_Injected(UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter, UnityEngine.RaycastHit2D[] results);
    // 0x060002CF  slot 65535  RVA 0x048B242C
    private int RaycastList_Internal_Injected(UnityEngine.Vector2 direction, float distance, UnityEngine.ContactFilter2D contactFilter, System.Collections.Generic.List<UnityEngine.RaycastHit2D> results);
    // 0x17000055
    public T density { get; set; }
    // 0x17000056
    public T isTrigger { get; set; }
    // 0x17000057
    public T usedByEffector { get; set; }
    // 0x17000058
    public T usedByComposite { get; set; }
    // 0x17000059
    public T composite { get; set; }
    // 0x1700005A
    public T offset { get; set; }
    // 0x1700005B
    public T attachedRigidbody { get; set; }
    // 0x1700005C
    public TProcessor shapeCount { get; set; }
    // 0x1700005D
    public ReturnType bounds { get; set; }
    // 0x1700005E
    public ReturnType errorState { get; set; }
    // 0x1700005F
    public FieldType compositeCapable { get; set; }
    // 0x17000060
    public FieldType sharedMaterial { get; set; }
    // 0x17000061
    public FieldType friction { get; set; }
    // 0x17000062
    public ReturnType bounciness { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000015
  public sealed class PolygonCollider2D : UnityEngine.Collider2D
  {
    // 0x060002D0  slot 65535  RVA 0x048C4E68
    public int GetTotalPointCount();
    // 0x060002D1  slot 65535  RVA 0x048C4EA8
    public int get_pathCount();
    // 0x060002D2  slot 65535  RVA 0x048C4EE8
    public UnityEngine.Vector2[] GetPath(int index);
    // 0x060002D3  slot 65535  RVA 0x048C5004
    private UnityEngine.Vector2[] GetPath_Internal(int index);
    // 0x17000063
    public T pathCount { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000016
  public sealed class CompositeCollider2D : UnityEngine.Collider2D
  {
    // 0x060002D4  slot 65535  RVA 0x048B2D4C
    public int get_pathCount();
    // 0x060002D5  slot 65535  RVA 0x048B2D8C
    public int get_pointCount();
    // 0x060002D6  slot 65535  RVA 0x048B2DCC
    public int GetPath(int index, UnityEngine.Vector2[] points);
    // 0x060002D7  slot 65535  RVA 0x048B2F5C
    private int GetPathArray_Internal(int index, UnityEngine.Vector2[] points);
    // 0x060002D8  slot 65535  RVA 0x048B2FB4
    public void .ctor();
    // 0x17000064
    public T pathCount { get; set; }
    // 0x17000065
    public T pointCount { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000017
  public class Joint2D : UnityEngine.Behaviour
  {
  }
}

namespace UnityEngine
{
  // token 0x02000018
  public sealed class PhysicsMaterial2D
  {
    // 0x060002D9  slot 65535  RVA 0x048C2970
    public void .ctor();
    // 0x060002DA  slot 65535  RVA 0x048C2A00
    private static void Create_Internal(UnityEngine.PhysicsMaterial2D scriptMaterial, string name);
  }
}