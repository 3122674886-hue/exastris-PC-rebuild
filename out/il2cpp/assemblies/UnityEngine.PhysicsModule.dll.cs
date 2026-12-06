// UnityEngine.PhysicsModule.dll (23 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace UnityEngine
{
  // token 0x02000002
  public sealed enum RigidbodyConstraints
  {
    // 0x04000001
    int value__;
    // 0x04000002
    UnityEngine.RigidbodyConstraints None;
    // 0x04000003
    UnityEngine.RigidbodyConstraints FreezePositionX;
    // 0x04000004
    UnityEngine.RigidbodyConstraints FreezePositionY;
    // 0x04000005
    UnityEngine.RigidbodyConstraints FreezePositionZ;
    // 0x04000006
    UnityEngine.RigidbodyConstraints FreezeRotationX;
    // 0x04000007
    UnityEngine.RigidbodyConstraints FreezeRotationY;
    // 0x04000008
    UnityEngine.RigidbodyConstraints FreezeRotationZ;
    // 0x04000009
    UnityEngine.RigidbodyConstraints FreezePosition;
    // 0x0400000A
    UnityEngine.RigidbodyConstraints FreezeRotation;
    // 0x0400000B
    UnityEngine.RigidbodyConstraints FreezeAll;
  }
}

namespace UnityEngine
{
  // token 0x02000003
  public sealed enum ForceMode
  {
    // 0x0400000C
    int value__;
    // 0x0400000D
    UnityEngine.ForceMode Force;
    // 0x0400000E
    UnityEngine.ForceMode Acceleration;
    // 0x0400000F
    UnityEngine.ForceMode Impulse;
    // 0x04000010
    UnityEngine.ForceMode VelocityChange;
  }
}

namespace UnityEngine
{
  // token 0x02000004
  public sealed enum RigidbodyInterpolation
  {
    // 0x04000011
    int value__;
    // 0x04000012
    UnityEngine.RigidbodyInterpolation None;
    // 0x04000013
    UnityEngine.RigidbodyInterpolation Interpolate;
    // 0x04000014
    UnityEngine.RigidbodyInterpolation Extrapolate;
  }
}

namespace UnityEngine
{
  // token 0x02000005
  public class ControllerColliderHit
  {
    // 0x04000015
    UnityEngine.CharacterController m_Controller;
    // 0x04000016
    UnityEngine.Collider m_Collider;
    // 0x04000017
    UnityEngine.Vector3 m_Point;
    // 0x04000018
    UnityEngine.Vector3 m_Normal;
    // 0x04000019
    UnityEngine.Vector3 m_MoveDirection;
    // 0x0400001A
    float m_MoveLength;
    // 0x0400001B
    int m_Push;
    // 0x06000001  slot 65535  RVA 0x04EC144C
    public UnityEngine.GameObject get_gameObject();
    // 0x06000002  slot 65535  RVA 0x04EC1468
    public UnityEngine.Vector3 get_point();
    // 0x17000001
    public T gameObject { get; set; }
    // 0x17000002
    public T point { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000006
  public class Collision
  {
    // 0x0400001C
    UnityEngine.Vector3 m_Impulse;
    // 0x0400001D
    UnityEngine.Vector3 m_RelativeVelocity;
    // 0x0400001E
    UnityEngine.Component m_Body;
    // 0x0400001F
    UnityEngine.Collider m_Collider;
    // 0x04000020
    int m_ContactCount;
    // 0x04000021
    UnityEngine.ContactPoint[] m_ReusedContacts;
    // 0x04000022
    UnityEngine.ContactPoint[] m_LegacyContacts;
    // 0x06000003  slot 65535  RVA 0x04EC0D34
    private UnityEngine.ContactPoint[] GetContacts_Internal();
    // 0x06000004  slot 65535  RVA 0x04EC0D4C
    public UnityEngine.Vector3 get_relativeVelocity();
    // 0x06000005  slot 65535  RVA 0x04EC0D58
    public UnityEngine.Rigidbody get_rigidbody();
    // 0x06000006  slot 65535  RVA 0x04EC0DD8
    public UnityEngine.ArticulationBody get_articulationBody();
    // 0x06000007  slot 65535  RVA 0x04EC0E58
    public UnityEngine.Component get_body();
    // 0x06000008  slot 65535  RVA 0x04EC0E60
    public UnityEngine.Collider get_collider();
    // 0x06000009  slot 65535  RVA 0x04EC0E68
    public UnityEngine.Transform get_transform();
    // 0x0600000A  slot 65535  RVA 0x04EC0F04
    public UnityEngine.GameObject get_gameObject();
    // 0x0600000B  slot 65535  RVA 0x04EC0F90
    public int get_contactCount();
    // 0x0600000C  slot 65535  RVA 0x04EC0F98
    public UnityEngine.ContactPoint[] get_contacts();
    // 0x0600000D  slot 65535  RVA 0x04EC1010
    public UnityEngine.ContactPoint GetContact(int index);
    // 0x0600000E  slot 65535  RVA 0x04EC111C
    public int GetContacts(UnityEngine.ContactPoint[] contacts);
    // 0x0600000F  slot 65535  RVA 0x04EC11C8
    public int GetContacts(System.Collections.Generic.List<UnityEngine.ContactPoint> contacts);
    // 0x06000010  slot 4  RVA 0x04EC12A0
    public virtual System.Collections.IEnumerator GetEnumerator();
    // 0x06000011  slot 65535  RVA 0x04EC12C0
    public UnityEngine.Vector3 get_impulse();
    // 0x06000012  slot 65535  RVA 0x04EC12CC
    public UnityEngine.Vector3 get_impactForceSum();
    // 0x06000013  slot 65535  RVA 0x04EC12D8
    public UnityEngine.Vector3 get_frictionForceSum();
    // 0x06000014  slot 65535  RVA 0x04EC12E0
    public UnityEngine.Component get_other();
    // 0x06000015  slot 65535  RVA 0x04EC1364
    public void .ctor();
    // 0x17000003
    public T relativeVelocity { get; set; }
    // 0x17000004
    public T rigidbody { get; set; }
    // 0x17000005
    public T articulationBody { get; set; }
    // 0x17000006
    public T body { get; set; }
    // 0x17000007
    public T collider { get; set; }
    // 0x17000008
    public T transform { get; set; }
    // 0x17000009
    public T gameObject { get; set; }
    // 0x1700000A
    public T contactCount { get; set; }
    // 0x1700000B
    public T contacts { get; set; }
    // 0x1700000C
    public FieldType impulse { get; set; }
    // 0x1700000D
    public ReturnType impactForceSum { get; set; }
    // 0x1700000E
    public ReturnType frictionForceSum { get; set; }
    // 0x1700000F
    public FieldType other { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000007
  public sealed enum CollisionFlags
  {
    // 0x04000023
    int value__;
    // 0x04000024
    UnityEngine.CollisionFlags None;
    // 0x04000025
    UnityEngine.CollisionFlags Sides;
    // 0x04000026
    UnityEngine.CollisionFlags Above;
    // 0x04000027
    UnityEngine.CollisionFlags Below;
    // 0x04000028
    UnityEngine.CollisionFlags CollidedSides;
    // 0x04000029
    UnityEngine.CollisionFlags CollidedAbove;
    // 0x0400002A
    UnityEngine.CollisionFlags CollidedBelow;
  }
}

namespace UnityEngine
{
  // token 0x02000008
  public sealed enum QueryTriggerInteraction
  {
    // 0x0400002B
    int value__;
    // 0x0400002C
    UnityEngine.QueryTriggerInteraction UseGlobal;
    // 0x0400002D
    UnityEngine.QueryTriggerInteraction Ignore;
    // 0x0400002E
    UnityEngine.QueryTriggerInteraction Collide;
  }
}

namespace UnityEngine
{
  // token 0x02000009
  public sealed enum CollisionDetectionMode
  {
    // 0x0400002F
    int value__;
    // 0x04000030
    UnityEngine.CollisionDetectionMode Discrete;
    // 0x04000031
    UnityEngine.CollisionDetectionMode Continuous;
    // 0x04000032
    UnityEngine.CollisionDetectionMode ContinuousDynamic;
    // 0x04000033
    UnityEngine.CollisionDetectionMode ContinuousSpeculative;
  }
}

namespace UnityEngine
{
  // token 0x0200000A
  public class PhysicMaterial
  {
    // 0x06000016  slot 65535  RVA 0x04EC1504
    public void .ctor();
    // 0x06000017  slot 65535  RVA 0x04EC15B4
    private static void Internal_CreateDynamicsMaterial(UnityEngine.PhysicMaterial mat, string name);
  }
}

namespace UnityEngine
{
  // token 0x0200000B
  public sealed struct RaycastHit
  {
    // 0x04000034
    UnityEngine.Vector3 m_Point;
    // 0x04000035
    UnityEngine.Vector3 m_Normal;
    // 0x04000036
    uint m_FaceID;
    // 0x04000037
    float m_Distance;
    // 0x04000038
    UnityEngine.Vector2 m_UV;
    // 0x04000039
    int m_Collider;
    // 0x0400003A
    UnityEngine.Vector3 m_ImpactNormal;
    // 0x06000018  slot 65535  RVA 0x04EC87FC
    public UnityEngine.Collider get_collider();
    // 0x06000019  slot 65535  RVA 0x04EC88B4
    public UnityEngine.Vector3 get_point();
    // 0x0600001A  slot 65535  RVA 0x04EC88C0
    public void set_point(UnityEngine.Vector3 value);
    // 0x0600001B  slot 65535  RVA 0x04EC88CC
    public UnityEngine.Vector3 get_normal();
    // 0x0600001C  slot 65535  RVA 0x04EC88D8
    public void set_normal(UnityEngine.Vector3 value);
    // 0x0600001D  slot 65535  RVA 0x04EC88E4
    public UnityEngine.Vector3 get_barycentricCoordinate();
    // 0x0600001E  slot 65535  RVA 0x04EC88F8
    public void set_barycentricCoordinate(UnityEngine.Vector3 value);
    // 0x0600001F  slot 65535  RVA 0x04EC8900
    public float get_distance();
    // 0x06000020  slot 65535  RVA 0x04EC8908
    public void set_distance(float value);
    // 0x06000021  slot 65535  RVA 0x04EC8910
    public int get_triangleIndex();
    // 0x06000022  slot 65535  RVA 0x04EC8918
    public UnityEngine.Vector3 get_impactNormal();
    // 0x06000023  slot 65535  RVA 0x04EC8924
    private static UnityEngine.Vector2 CalculateRaycastTexCoord(UnityEngine.Collider collider, UnityEngine.Vector2 uv, UnityEngine.Vector3 pos, uint face, int textcoord);
    // 0x06000024  slot 65535  RVA 0x04EC8A28
    public UnityEngine.Vector2 get_textureCoord();
    // 0x06000025  slot 65535  RVA 0x04EC8A5C
    public UnityEngine.Vector2 get_textureCoord2();
    // 0x06000026  slot 65535  RVA 0x04EC8A90
    public UnityEngine.Vector2 get_textureCoord1();
    // 0x06000027  slot 65535  RVA 0x04EC8A94
    public UnityEngine.Transform get_transform();
    // 0x06000028  slot 65535  RVA 0x04EC8B90
    public UnityEngine.Rigidbody get_rigidbody();
    // 0x06000029  slot 65535  RVA 0x04EC8C58
    public UnityEngine.ArticulationBody get_articulationBody();
    // 0x0600002A  slot 65535  RVA 0x04EC8D20
    public UnityEngine.Vector2 get_lightmapCoord();
    // 0x0600002B  slot 65535  RVA 0x04EC89A8
    private static void CalculateRaycastTexCoord_Injected(UnityEngine.Collider collider, UnityEngine.Vector2 uv, UnityEngine.Vector3 pos, uint face, int textcoord, UnityEngine.Vector2 ret);
    // 0x17000010
    public T collider { get; set; }
    // 0x17000011
    public T point { get; set; }
    // 0x17000012
    public T normal { get; set; }
    // 0x17000013
    public T barycentricCoordinate { get; set; }
    // 0x17000014
    public T distance { get; set; }
    // 0x17000015
    public T triangleIndex { get; set; }
    // 0x17000016
    public T impactNormal { get; set; }
    // 0x17000017
    public TProcessor textureCoord { get; set; }
    // 0x17000018
    public ArrayType textureCoord2 { get; set; }
    // 0x17000019
    public FieldType textureCoord1 { get; set; }
    // 0x1700001A
    public ReturnType transform { get; set; }
    // 0x1700001B
    public ReturnType rigidbody { get; set; }
    // 0x1700001C
    public FieldType articulationBody { get; set; }
    // 0x1700001D
    public FieldType lightmapCoord { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x0200000C
  public class Rigidbody : UnityEngine.Component
  {
    // 0x0600002C  slot 65535  RVA 0x04EC8E34
    public UnityEngine.Vector3 get_velocity();
    // 0x0600002D  slot 65535  RVA 0x04EC8EE4
    public void set_velocity(UnityEngine.Vector3 value);
    // 0x0600002E  slot 65535  RVA 0x04EC8F8C
    public UnityEngine.Vector3 get_angularVelocity();
    // 0x0600002F  slot 65535  RVA 0x04EC903C
    public void set_angularVelocity(UnityEngine.Vector3 value);
    // 0x06000030  slot 65535  RVA 0x04EC90E4
    public float get_drag();
    // 0x06000031  slot 65535  RVA 0x04EC9124
    public void set_drag(float value);
    // 0x06000032  slot 65535  RVA 0x04EC9174
    public float get_angularDrag();
    // 0x06000033  slot 65535  RVA 0x04EC91B4
    public void set_angularDrag(float value);
    // 0x06000034  slot 65535  RVA 0x04EC9204
    public float get_mass();
    // 0x06000035  slot 65535  RVA 0x04EC9244
    public void set_mass(float value);
    // 0x06000036  slot 65535  RVA 0x04EC9294
    public void SetDensity(float density);
    // 0x06000037  slot 65535  RVA 0x04EC92E4
    public bool get_useGravity();
    // 0x06000038  slot 65535  RVA 0x04EC9324
    public void set_useGravity(bool value);
    // 0x06000039  slot 65535  RVA 0x04EC9374
    public float get_maxDepenetrationVelocity();
    // 0x0600003A  slot 65535  RVA 0x04EC93B4
    public void set_maxDepenetrationVelocity(float value);
    // 0x0600003B  slot 65535  RVA 0x04EC9404
    public bool get_isKinematic();
    // 0x0600003C  slot 65535  RVA 0x04EC9444
    public void set_isKinematic(bool value);
    // 0x0600003D  slot 65535  RVA 0x04EC9494
    public bool get_freezeRotation();
    // 0x0600003E  slot 65535  RVA 0x04EC94D4
    public void set_freezeRotation(bool value);
    // 0x0600003F  slot 65535  RVA 0x04EC9524
    public UnityEngine.RigidbodyConstraints get_constraints();
    // 0x06000040  slot 65535  RVA 0x04EC9564
    public void set_constraints(UnityEngine.RigidbodyConstraints value);
    // 0x06000041  slot 65535  RVA 0x04EC95B4
    public UnityEngine.CollisionDetectionMode get_collisionDetectionMode();
    // 0x06000042  slot 65535  RVA 0x04EC95F4
    public void set_collisionDetectionMode(UnityEngine.CollisionDetectionMode value);
    // 0x06000043  slot 65535  RVA 0x04EC9644
    public UnityEngine.Vector3 get_centerOfMass();
    // 0x06000044  slot 65535  RVA 0x04EC96F4
    public void set_centerOfMass(UnityEngine.Vector3 value);
    // 0x06000045  slot 65535  RVA 0x04EC979C
    public UnityEngine.Vector3 get_worldCenterOfMass();
    // 0x06000046  slot 65535  RVA 0x04EC984C
    public UnityEngine.Quaternion get_inertiaTensorRotation();
    // 0x06000047  slot 65535  RVA 0x04EC98F8
    public void set_inertiaTensorRotation(UnityEngine.Quaternion value);
    // 0x06000048  slot 65535  RVA 0x04EC99A0
    public UnityEngine.Vector3 get_inertiaTensor();
    // 0x06000049  slot 65535  RVA 0x04EC9A50
    public void set_inertiaTensor(UnityEngine.Vector3 value);
    // 0x0600004A  slot 65535  RVA 0x04EC9AF8
    public bool get_detectCollisions();
    // 0x0600004B  slot 65535  RVA 0x04EC9B38
    public void set_detectCollisions(bool value);
    // 0x0600004C  slot 65535  RVA 0x04EC9B88
    public UnityEngine.Vector3 get_position();
    // 0x0600004D  slot 65535  RVA 0x04EC9C38
    public void set_position(UnityEngine.Vector3 value);
    // 0x0600004E  slot 65535  RVA 0x04EC9CE0
    public UnityEngine.Quaternion get_rotation();
    // 0x0600004F  slot 65535  RVA 0x04EC9D8C
    public void set_rotation(UnityEngine.Quaternion value);
    // 0x06000050  slot 65535  RVA 0x04EC9E34
    public UnityEngine.RigidbodyInterpolation get_interpolation();
    // 0x06000051  slot 65535  RVA 0x04EC9E74
    public void set_interpolation(UnityEngine.RigidbodyInterpolation value);
    // 0x06000052  slot 65535  RVA 0x04EC9EC4
    public int get_solverIterations();
    // 0x06000053  slot 65535  RVA 0x04EC9F04
    public void set_solverIterations(int value);
    // 0x06000054  slot 65535  RVA 0x04EC9F54
    public float get_sleepThreshold();
    // 0x06000055  slot 65535  RVA 0x04EC9F94
    public void set_sleepThreshold(float value);
    // 0x06000056  slot 65535  RVA 0x04EC9FE4
    public float get_maxAngularVelocity();
    // 0x06000057  slot 65535  RVA 0x04ECA024
    public void set_maxAngularVelocity(float value);
    // 0x06000058  slot 65535  RVA 0x04ECA074
    public void MovePosition(UnityEngine.Vector3 position);
    // 0x06000059  slot 65535  RVA 0x04ECA11C
    public void MoveRotation(UnityEngine.Quaternion rot);
    // 0x0600005A  slot 65535  RVA 0x04ECA1C4
    public void Sleep();
    // 0x0600005B  slot 65535  RVA 0x04ECA204
    public bool IsSleeping();
    // 0x0600005C  slot 65535  RVA 0x04ECA244
    public void WakeUp();
    // 0x0600005D  slot 65535  RVA 0x04ECA284
    public void ResetCenterOfMass();
    // 0x0600005E  slot 65535  RVA 0x04ECA2C4
    public void ResetInertiaTensor();
    // 0x0600005F  slot 65535  RVA 0x04ECA304
    public UnityEngine.Vector3 GetRelativePointVelocity(UnityEngine.Vector3 relativePoint);
    // 0x06000060  slot 65535  RVA 0x04ECA3C8
    public UnityEngine.Vector3 GetPointVelocity(UnityEngine.Vector3 worldPoint);
    // 0x06000061  slot 65535  RVA 0x04ECA48C
    public int get_solverVelocityIterations();
    // 0x06000062  slot 65535  RVA 0x04ECA4CC
    public void set_solverVelocityIterations(int value);
    // 0x06000063  slot 65535  RVA 0x04ECA51C
    public float get_sleepVelocity();
    // 0x06000064  slot 65535  RVA 0x04ECA55C
    public void set_sleepVelocity(float value);
    // 0x06000065  slot 65535  RVA 0x04ECA5AC
    public float get_sleepAngularVelocity();
    // 0x06000066  slot 65535  RVA 0x04ECA5EC
    public void set_sleepAngularVelocity(float value);
    // 0x06000067  slot 65535  RVA 0x04ECA63C
    public void SetMaxAngularVelocity(float a);
    // 0x06000068  slot 65535  RVA 0x04ECA68C
    public bool get_useConeFriction();
    // 0x06000069  slot 65535  RVA 0x04ECA694
    public void set_useConeFriction(bool value);
    // 0x0600006A  slot 65535  RVA 0x04ECA698
    public int get_solverIterationCount();
    // 0x0600006B  slot 65535  RVA 0x04ECA6D8
    public void set_solverIterationCount(int value);
    // 0x0600006C  slot 65535  RVA 0x04ECA728
    public int get_solverVelocityIterationCount();
    // 0x0600006D  slot 65535  RVA 0x04ECA768
    public void set_solverVelocityIterationCount(int value);
    // 0x0600006E  slot 65535  RVA 0x04ECA7B8
    public void AddForce(UnityEngine.Vector3 force, UnityEngine.ForceMode mode);
    // 0x0600006F  slot 65535  RVA 0x04ECA878
    public void AddForce(UnityEngine.Vector3 force);
    // 0x06000070  slot 65535  RVA 0x04ECA880
    public void AddForce(float x, float y, float z, UnityEngine.ForceMode mode);
    // 0x06000071  slot 65535  RVA 0x04ECA884
    public void AddForce(float x, float y, float z);
    // 0x06000072  slot 65535  RVA 0x04ECA88C
    public void AddRelativeForce(UnityEngine.Vector3 force, UnityEngine.ForceMode mode);
    // 0x06000073  slot 65535  RVA 0x04ECA94C
    public void AddRelativeForce(UnityEngine.Vector3 force);
    // 0x06000074  slot 65535  RVA 0x04ECA954
    public void AddRelativeForce(float x, float y, float z, UnityEngine.ForceMode mode);
    // 0x06000075  slot 65535  RVA 0x04ECA958
    public void AddRelativeForce(float x, float y, float z);
    // 0x06000076  slot 65535  RVA 0x04ECA960
    public void AddTorque(UnityEngine.Vector3 torque, UnityEngine.ForceMode mode);
    // 0x06000077  slot 65535  RVA 0x04ECAA20
    public void AddTorque(UnityEngine.Vector3 torque);
    // 0x06000078  slot 65535  RVA 0x04ECAA28
    public void AddTorque(float x, float y, float z, UnityEngine.ForceMode mode);
    // 0x06000079  slot 65535  RVA 0x04ECAA2C
    public void AddTorque(float x, float y, float z);
    // 0x0600007A  slot 65535  RVA 0x04ECAA34
    public void AddRelativeTorque(UnityEngine.Vector3 torque, UnityEngine.ForceMode mode);
    // 0x0600007B  slot 65535  RVA 0x04ECAAF4
    public void AddRelativeTorque(UnityEngine.Vector3 torque);
    // 0x0600007C  slot 65535  RVA 0x04ECAAFC
    public void AddRelativeTorque(float x, float y, float z, UnityEngine.ForceMode mode);
    // 0x0600007D  slot 65535  RVA 0x04ECAB00
    public void AddRelativeTorque(float x, float y, float z);
    // 0x0600007E  slot 65535  RVA 0x04ECAB08
    public void AddForceAtPosition(UnityEngine.Vector3 force, UnityEngine.Vector3 position, UnityEngine.ForceMode mode);
    // 0x0600007F  slot 65535  RVA 0x04ECABE4
    public void AddForceAtPosition(UnityEngine.Vector3 force, UnityEngine.Vector3 position);
    // 0x06000080  slot 65535  RVA 0x04ECABEC
    public void AddExplosionForce(float explosionForce, UnityEngine.Vector3 explosionPosition, float explosionRadius, float upwardsModifier, UnityEngine.ForceMode mode);
    // 0x06000081  slot 65535  RVA 0x04ECACFC
    public void AddExplosionForce(float explosionForce, UnityEngine.Vector3 explosionPosition, float explosionRadius, float upwardsModifier);
    // 0x06000082  slot 65535  RVA 0x04ECAD04
    public void AddExplosionForce(float explosionForce, UnityEngine.Vector3 explosionPosition, float explosionRadius);
    // 0x06000083  slot 65535  RVA 0x04ECAD10
    private void Internal_ClosestPointOnBounds(UnityEngine.Vector3 point, UnityEngine.Vector3 outPos, float distance);
    // 0x06000084  slot 65535  RVA 0x04ECADE8
    public UnityEngine.Vector3 ClosestPointOnBounds(UnityEngine.Vector3 position);
    // 0x06000085  slot 65535  RVA 0x04ECAE60
    private UnityEngine.RaycastHit SweepTest(UnityEngine.Vector3 direction, float maxDistance, UnityEngine.QueryTriggerInteraction queryTriggerInteraction, bool hasHit);
    // 0x06000086  slot 65535  RVA 0x04ECAFA0
    public bool SweepTest(UnityEngine.Vector3 direction, UnityEngine.RaycastHit hitInfo, float maxDistance, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x06000087  slot 65535  RVA 0x04ECB078
    public bool SweepTest(UnityEngine.Vector3 direction, UnityEngine.RaycastHit hitInfo, float maxDistance);
    // 0x06000088  slot 65535  RVA 0x04ECB080
    public bool SweepTest(UnityEngine.Vector3 direction, UnityEngine.RaycastHit hitInfo);
    // 0x06000089  slot 65535  RVA 0x04ECB090
    private UnityEngine.RaycastHit[] Internal_SweepTestAll(UnityEngine.Vector3 direction, float maxDistance, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x0600008A  slot 65535  RVA 0x04ECB170
    public UnityEngine.RaycastHit[] SweepTestAll(UnityEngine.Vector3 direction, float maxDistance, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x0600008B  slot 65535  RVA 0x04ECB230
    public UnityEngine.RaycastHit[] SweepTestAll(UnityEngine.Vector3 direction, float maxDistance);
    // 0x0600008C  slot 65535  RVA 0x04ECB238
    public UnityEngine.RaycastHit[] SweepTestAll(UnityEngine.Vector3 direction);
    // 0x0600008D  slot 65535  RVA 0x04ECB248
    public void .ctor();
    // 0x0600008E  slot 65535  RVA 0x04EC8E94
    private void get_velocity_Injected(UnityEngine.Vector3 ret);
    // 0x0600008F  slot 65535  RVA 0x04EC8F3C
    private void set_velocity_Injected(UnityEngine.Vector3 value);
    // 0x06000090  slot 65535  RVA 0x04EC8FEC
    private void get_angularVelocity_Injected(UnityEngine.Vector3 ret);
    // 0x06000091  slot 65535  RVA 0x04EC9094
    private void set_angularVelocity_Injected(UnityEngine.Vector3 value);
    // 0x06000092  slot 65535  RVA 0x04EC96A4
    private void get_centerOfMass_Injected(UnityEngine.Vector3 ret);
    // 0x06000093  slot 65535  RVA 0x04EC974C
    private void set_centerOfMass_Injected(UnityEngine.Vector3 value);
    // 0x06000094  slot 65535  RVA 0x04EC97FC
    private void get_worldCenterOfMass_Injected(UnityEngine.Vector3 ret);
    // 0x06000095  slot 65535  RVA 0x04EC98A8
    private void get_inertiaTensorRotation_Injected(UnityEngine.Quaternion ret);
    // 0x06000096  slot 65535  RVA 0x04EC9950
    private void set_inertiaTensorRotation_Injected(UnityEngine.Quaternion value);
    // 0x06000097  slot 65535  RVA 0x04EC9A00
    private void get_inertiaTensor_Injected(UnityEngine.Vector3 ret);
    // 0x06000098  slot 65535  RVA 0x04EC9AA8
    private void set_inertiaTensor_Injected(UnityEngine.Vector3 value);
    // 0x06000099  slot 65535  RVA 0x04EC9BE8
    private void get_position_Injected(UnityEngine.Vector3 ret);
    // 0x0600009A  slot 65535  RVA 0x04EC9C90
    private void set_position_Injected(UnityEngine.Vector3 value);
    // 0x0600009B  slot 65535  RVA 0x04EC9D3C
    private void get_rotation_Injected(UnityEngine.Quaternion ret);
    // 0x0600009C  slot 65535  RVA 0x04EC9DE4
    private void set_rotation_Injected(UnityEngine.Quaternion value);
    // 0x0600009D  slot 65535  RVA 0x04ECA0CC
    private void MovePosition_Injected(UnityEngine.Vector3 position);
    // 0x0600009E  slot 65535  RVA 0x04ECA174
    private void MoveRotation_Injected(UnityEngine.Quaternion rot);
    // 0x0600009F  slot 65535  RVA 0x04ECA370
    private void GetRelativePointVelocity_Injected(UnityEngine.Vector3 relativePoint, UnityEngine.Vector3 ret);
    // 0x060000A0  slot 65535  RVA 0x04ECA434
    private void GetPointVelocity_Injected(UnityEngine.Vector3 worldPoint, UnityEngine.Vector3 ret);
    // 0x060000A1  slot 65535  RVA 0x04ECA820
    private void AddForce_Injected(UnityEngine.Vector3 force, UnityEngine.ForceMode mode);
    // 0x060000A2  slot 65535  RVA 0x04ECA8F4
    private void AddRelativeForce_Injected(UnityEngine.Vector3 force, UnityEngine.ForceMode mode);
    // 0x060000A3  slot 65535  RVA 0x04ECA9C8
    private void AddTorque_Injected(UnityEngine.Vector3 torque, UnityEngine.ForceMode mode);
    // 0x060000A4  slot 65535  RVA 0x04ECAA9C
    private void AddRelativeTorque_Injected(UnityEngine.Vector3 torque, UnityEngine.ForceMode mode);
    // 0x060000A5  slot 65535  RVA 0x04ECAB7C
    private void AddForceAtPosition_Injected(UnityEngine.Vector3 force, UnityEngine.Vector3 position, UnityEngine.ForceMode mode);
    // 0x060000A6  slot 65535  RVA 0x04ECAC7C
    private void AddExplosionForce_Injected(float explosionForce, UnityEngine.Vector3 explosionPosition, float explosionRadius, float upwardsModifier, UnityEngine.ForceMode mode);
    // 0x060000A7  slot 65535  RVA 0x04ECAD80
    private void Internal_ClosestPointOnBounds_Injected(UnityEngine.Vector3 point, UnityEngine.Vector3 outPos, float distance);
    // 0x060000A8  slot 65535  RVA 0x04ECAF20
    private void SweepTest_Injected(UnityEngine.Vector3 direction, float maxDistance, UnityEngine.QueryTriggerInteraction queryTriggerInteraction, bool hasHit, UnityEngine.RaycastHit ret);
    // 0x060000A9  slot 65535  RVA 0x04ECB108
    private UnityEngine.RaycastHit[] Internal_SweepTestAll_Injected(UnityEngine.Vector3 direction, float maxDistance, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x1700001E
    public T velocity { get; set; }
    // 0x1700001F
    public T angularVelocity { get; set; }
    // 0x17000020
    public T drag { get; set; }
    // 0x17000021
    public T angularDrag { get; set; }
    // 0x17000022
    public T mass { get; set; }
    // 0x17000023
    public T useGravity { get; set; }
    // 0x17000024
    public ArrayType maxDepenetrationVelocity { get; set; }
    // 0x17000025
    public ReturnType isKinematic { get; set; }
    // 0x17000026
    public FieldType freezeRotation { get; set; }
    // 0x17000027
    public FieldType constraints { get; set; }
    // 0x17000028
    public ReturnType collisionDetectionMode { get; set; }
    // 0x17000029
    public ReturnType centerOfMass { get; set; }
    // 0x1700002A
    public ReturnType worldCenterOfMass { get; set; }
    // 0x1700002B
    public T inertiaTensorRotation { get; set; }
    // 0x1700002C
    public FieldType inertiaTensor { get; set; }
    // 0x1700002D
    public FieldType detectCollisions { get; set; }
    // 0x1700002E
    public T position { get; set; }
    // 0x1700002F
    public T rotation { get; set; }
    // 0x17000030
    public T interpolation { get; set; }
    // 0x17000031
    public T solverIterations { get; set; }
    // 0x17000032
    public T sleepThreshold { get; set; }
    // 0x17000033
    public T maxAngularVelocity { get; set; }
    // 0x17000034
    public T solverVelocityIterations { get; set; }
    // 0x17000035
    public T sleepVelocity { get; set; }
    // 0x17000036
    public T sleepAngularVelocity { get; set; }
    // 0x17000037
    public T useConeFriction { get; set; }
    // 0x17000038
    public T solverIterationCount { get; set; }
    // 0x17000039
    public T solverVelocityIterationCount { get; set; }
  }
}

  // token 0x0200000E
  public sealed enum ColliderType
  {
    // 0x0400003B
    int value__;
    // 0x0400003C
    ColliderType Default;
    // 0x0400003D
    ColliderType Floor;
    // 0x0400003E
    ColliderType Stairs;
    // 0x0400003F
    ColliderType Muddy;
    // 0x04000040
    ColliderType Grass;
    // 0x04000041
    ColliderType Water;
    // 0x04000042
    ColliderType Metal;
    // 0x04000043
    ColliderType Sand;
    // 0x04000044
    ColliderType Marble;
    // 0x04000045
    ColliderType Blanket;
    // 0x04000046
    ColliderType Rock;
    // 0x04000047
    ColliderType Snow;
    // 0x04000048
    ColliderType Ice;
    // 0x04000049
    ColliderType Trunk;
    // 0x0400004A
    ColliderType PlaceHolder5;
    // 0x0400004B
    ColliderType PlaceHolder6;
    // 0x0400004C
    ColliderType PlaceHolder7;
    // 0x0400004D
    ColliderType PlaceHolder8;
    // 0x0400004E
    ColliderType PlaceHolder9;
    // 0x0400004F
    ColliderType Temp0;
    // 0x04000050
    ColliderType Temp1;
    // 0x04000051
    ColliderType Temp2;
    // 0x04000052
    ColliderType Temp3;
    // 0x04000053
    ColliderType Temp4;
    // 0x04000054
    ColliderType Temp5;
    // 0x04000055
    ColliderType Temp6;
    // 0x04000056
    ColliderType Temp7;
    // 0x04000057
    ColliderType Temp8;
    // 0x04000058
    ColliderType Temp9;
  }

namespace UnityEngine
{
  // token 0x0200000D
  public class Collider : UnityEngine.Component
  {
    // 0x060000AA  slot 65535  RVA 0x04EC0484
    public bool get_enabled();
    // 0x060000AB  slot 65535  RVA 0x04EC04C4
    public void set_enabled(bool value);
    // 0x060000AC  slot 65535  RVA 0x04EC0514
    public UnityEngine.Rigidbody get_attachedRigidbody();
    // 0x060000AD  slot 65535  RVA 0x04EC0554
    public UnityEngine.ArticulationBody get_attachedArticulationBody();
    // 0x060000AE  slot 65535  RVA 0x04EC0594
    public ColliderType get_colliderType();
    // 0x060000AF  slot 65535  RVA 0x04EC05D4
    public void set_colliderType(ColliderType value);
    // 0x060000B0  slot 65535  RVA 0x04EC0624
    public bool get_isTrigger();
    // 0x060000B1  slot 65535  RVA 0x04EC0664
    public void set_isTrigger(bool value);
    // 0x060000B2  slot 65535  RVA 0x04EC06B4
    public float get_contactOffset();
    // 0x060000B3  slot 65535  RVA 0x04EC06F4
    public void set_contactOffset(float value);
    // 0x060000B4  slot 65535  RVA 0x04EC0744
    public UnityEngine.Vector3 ClosestPoint(UnityEngine.Vector3 position);
    // 0x060000B5  slot 65535  RVA 0x04EC0808
    public UnityEngine.Bounds get_bounds();
    // 0x060000B6  slot 65535  RVA 0x04EC08C4
    public UnityEngine.PhysicMaterial get_sharedMaterial();
    // 0x060000B7  slot 65535  RVA 0x04EC0904
    public void set_sharedMaterial(UnityEngine.PhysicMaterial value);
    // 0x060000B8  slot 65535  RVA 0x04EC0954
    public UnityEngine.PhysicMaterial get_material();
    // 0x060000B9  slot 65535  RVA 0x04EC0994
    public void set_material(UnityEngine.PhysicMaterial value);
    // 0x060000BA  slot 65535  RVA 0x04EC09E4
    private UnityEngine.RaycastHit Raycast(UnityEngine.Ray ray, float maxDistance, bool hasHit);
    // 0x060000BB  slot 65535  RVA 0x04EC0B10
    public bool Raycast(UnityEngine.Ray ray, UnityEngine.RaycastHit hitInfo, float maxDistance);
    // 0x060000BC  slot 65535  RVA 0x04EC0BE4
    private void Internal_ClosestPointOnBounds(UnityEngine.Vector3 point, UnityEngine.Vector3 outPos, float distance);
    // 0x060000BD  slot 65535  RVA 0x04EC0CBC
    public UnityEngine.Vector3 ClosestPointOnBounds(UnityEngine.Vector3 position);
    // 0x060000BE  slot 65535  RVA 0x04EC047C
    public void .ctor();
    // 0x060000BF  slot 65535  RVA 0x04EC07B0
    private void ClosestPoint_Injected(UnityEngine.Vector3 position, UnityEngine.Vector3 ret);
    // 0x060000C0  slot 65535  RVA 0x04EC0874
    private void get_bounds_Injected(UnityEngine.Bounds ret);
    // 0x060000C1  slot 65535  RVA 0x04EC0A98
    private void Raycast_Injected(UnityEngine.Ray ray, float maxDistance, bool hasHit, UnityEngine.RaycastHit ret);
    // 0x060000C2  slot 65535  RVA 0x04EC0C54
    private void Internal_ClosestPointOnBounds_Injected(UnityEngine.Vector3 point, UnityEngine.Vector3 outPos, float distance);
    // 0x1700003A
    public T enabled { get; set; }
    // 0x1700003B
    public T attachedRigidbody { get; set; }
    // 0x1700003C
    public T attachedArticulationBody { get; set; }
    // 0x1700003D
    public T colliderType { get; set; }
    // 0x1700003E
    public T isTrigger { get; set; }
    // 0x1700003F
    public T contactOffset { get; set; }
    // 0x17000040
    public T bounds { get; set; }
    // 0x17000041
    public TProcessor sharedMaterial { get; set; }
    // 0x17000042
    public FieldType material { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x0200000F
  public class CharacterController : UnityEngine.Collider
  {
    // 0x060000C3  slot 65535  RVA 0x04EBFC18
    public bool SimpleMove(UnityEngine.Vector3 speed);
    // 0x060000C4  slot 65535  RVA 0x04EBFCC4
    public UnityEngine.CollisionFlags Move(UnityEngine.Vector3 motion);
    // 0x060000C5  slot 65535  RVA 0x04EBFD6C
    public UnityEngine.Vector3 get_velocity();
    // 0x060000C6  slot 65535  RVA 0x04EBFE1C
    public bool get_isGrounded();
    // 0x060000C7  slot 65535  RVA 0x04EBFE5C
    public UnityEngine.CollisionFlags get_collisionFlags();
    // 0x060000C8  slot 65535  RVA 0x04EBFE9C
    public float get_radius();
    // 0x060000C9  slot 65535  RVA 0x04EBFEDC
    public void set_radius(float value);
    // 0x060000CA  slot 65535  RVA 0x04EBFF2C
    public float get_height();
    // 0x060000CB  slot 65535  RVA 0x04EBFF6C
    public void set_height(float value);
    // 0x060000CC  slot 65535  RVA 0x04EBFFBC
    public UnityEngine.Vector3 get_center();
    // 0x060000CD  slot 65535  RVA 0x04EC006C
    public void set_center(UnityEngine.Vector3 value);
    // 0x060000CE  slot 65535  RVA 0x04EC0114
    public float get_slopeLimit();
    // 0x060000CF  slot 65535  RVA 0x04EC0154
    public void set_slopeLimit(float value);
    // 0x060000D0  slot 65535  RVA 0x04EC01A4
    public float get_stepOffset();
    // 0x060000D1  slot 65535  RVA 0x04EC01E4
    public void set_stepOffset(float value);
    // 0x060000D2  slot 65535  RVA 0x04EC0234
    public float get_skinWidth();
    // 0x060000D3  slot 65535  RVA 0x04EC0274
    public void set_skinWidth(float value);
    // 0x060000D4  slot 65535  RVA 0x04EC02C4
    public float get_minMoveDistance();
    // 0x060000D5  slot 65535  RVA 0x04EC0304
    public void set_minMoveDistance(float value);
    // 0x060000D6  slot 65535  RVA 0x04EC0354
    public bool get_detectCollisions();
    // 0x060000D7  slot 65535  RVA 0x04EC0394
    public void set_detectCollisions(bool value);
    // 0x060000D8  slot 65535  RVA 0x04EC03E4
    public bool get_enableOverlapRecovery();
    // 0x060000D9  slot 65535  RVA 0x04EC0424
    public void set_enableOverlapRecovery(bool value);
    // 0x060000DA  slot 65535  RVA 0x04EC0474
    public void .ctor();
    // 0x060000DB  slot 65535  RVA 0x04EBFC74
    private bool SimpleMove_Injected(UnityEngine.Vector3 speed);
    // 0x060000DC  slot 65535  RVA 0x04EBFD1C
    private UnityEngine.CollisionFlags Move_Injected(UnityEngine.Vector3 motion);
    // 0x060000DD  slot 65535  RVA 0x04EBFDCC
    private void get_velocity_Injected(UnityEngine.Vector3 ret);
    // 0x060000DE  slot 65535  RVA 0x04EC001C
    private void get_center_Injected(UnityEngine.Vector3 ret);
    // 0x060000DF  slot 65535  RVA 0x04EC00C4
    private void set_center_Injected(UnityEngine.Vector3 value);
    // 0x17000043
    public T velocity { get; set; }
    // 0x17000044
    public T isGrounded { get; set; }
    // 0x17000045
    public T collisionFlags { get; set; }
    // 0x17000046
    public T radius { get; set; }
    // 0x17000047
    public T height { get; set; }
    // 0x17000048
    public T center { get; set; }
    // 0x17000049
    public T slopeLimit { get; set; }
    // 0x1700004A
    public ArrayType stepOffset { get; set; }
    // 0x1700004B
    public ReturnType skinWidth { get; set; }
    // 0x1700004C
    public FieldType minMoveDistance { get; set; }
    // 0x1700004D
    public FieldType detectCollisions { get; set; }
    // 0x1700004E
    public ReturnType enableOverlapRecovery { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000010
  public class MeshCollider : UnityEngine.Collider
  {
    // 0x060000E0  slot 65535  RVA 0x04EC1474
    public UnityEngine.Mesh get_sharedMesh();
    // 0x060000E1  slot 65535  RVA 0x04EC14B4
    public void set_sharedMesh(UnityEngine.Mesh value);
    // 0x1700004F
    public T sharedMesh { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000011
  public class CapsuleCollider : UnityEngine.Collider
  {
    // 0x060000E2  slot 65535  RVA 0x04EBF9B0
    public UnityEngine.Vector3 get_center();
    // 0x060000E3  slot 65535  RVA 0x04EBFA60
    public void set_center(UnityEngine.Vector3 value);
    // 0x060000E4  slot 65535  RVA 0x04EBFB08
    public float get_radius();
    // 0x060000E5  slot 65535  RVA 0x04EBFB48
    public float get_height();
    // 0x060000E6  slot 65535  RVA 0x04EBFB88
    public void set_height(float value);
    // 0x060000E7  slot 65535  RVA 0x04EBFBD8
    public int get_direction();
    // 0x060000E8  slot 65535  RVA 0x04EBFA10
    private void get_center_Injected(UnityEngine.Vector3 ret);
    // 0x060000E9  slot 65535  RVA 0x04EBFAB8
    private void set_center_Injected(UnityEngine.Vector3 value);
    // 0x17000050
    public T center { get; set; }
    // 0x17000051
    public T radius { get; set; }
    // 0x17000052
    public T height { get; set; }
    // 0x17000053
    public T direction { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000012
  public class BoxCollider : UnityEngine.Collider
  {
    // 0x060000EA  slot 65535  RVA 0x04EBF700
    public UnityEngine.Vector3 get_center();
    // 0x060000EB  slot 65535  RVA 0x04EBF7B0
    public void set_center(UnityEngine.Vector3 value);
    // 0x060000EC  slot 65535  RVA 0x04EBF858
    public UnityEngine.Vector3 get_size();
    // 0x060000ED  slot 65535  RVA 0x04EBF908
    public void set_size(UnityEngine.Vector3 value);
    // 0x060000EE  slot 65535  RVA 0x04EBF760
    private void get_center_Injected(UnityEngine.Vector3 ret);
    // 0x060000EF  slot 65535  RVA 0x04EBF808
    private void set_center_Injected(UnityEngine.Vector3 value);
    // 0x060000F0  slot 65535  RVA 0x04EBF8B8
    private void get_size_Injected(UnityEngine.Vector3 ret);
    // 0x060000F1  slot 65535  RVA 0x04EBF960
    private void set_size_Injected(UnityEngine.Vector3 value);
    // 0x17000054
    public T center { get; set; }
    // 0x17000055
    public T size { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000013
  public class SphereCollider : UnityEngine.Collider
  {
    // 0x060000F2  slot 65535  RVA 0x04ECB250
    public UnityEngine.Vector3 get_center();
    // 0x060000F3  slot 65535  RVA 0x04ECB300
    public float get_radius();
    // 0x060000F4  slot 65535  RVA 0x04ECB340
    public void set_radius(float value);
    // 0x060000F5  slot 65535  RVA 0x04ECB2B0
    private void get_center_Injected(UnityEngine.Vector3 ret);
    // 0x17000056
    public T center { get; set; }
    // 0x17000057
    public T radius { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000014
  public sealed struct ContactPoint
  {
    // 0x04000059
    UnityEngine.Vector3 m_Point;
    // 0x0400005A
    UnityEngine.Vector3 m_Normal;
    // 0x0400005B
    int m_ThisColliderInstanceID;
    // 0x0400005C
    int m_OtherColliderInstanceID;
    // 0x0400005D
    float m_Separation;
    // 0x060000F6  slot 65535  RVA 0x04EC136C
    public UnityEngine.Vector3 get_point();
    // 0x060000F7  slot 65535  RVA 0x04EC1378
    public UnityEngine.Vector3 get_normal();
    // 0x060000F8  slot 65535  RVA 0x04EC1384
    public UnityEngine.Collider get_thisCollider();
    // 0x060000F9  slot 65535  RVA 0x04EC1404
    public UnityEngine.Collider get_otherCollider();
    // 0x060000FA  slot 65535  RVA 0x04EC1444
    public float get_separation();
    // 0x060000FB  slot 65535  RVA 0x04EC13C4
    private static UnityEngine.Collider GetColliderByInstanceID(int instanceID);
    // 0x17000058
    public T point { get; set; }
    // 0x17000059
    public T normal { get; set; }
    // 0x1700005A
    public T thisCollider { get; set; }
    // 0x1700005B
    public T otherCollider { get; set; }
    // 0x1700005C
    public T separation { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000015
  public sealed struct PhysicsScene
  {
    // 0x0400005E
    int m_Handle;
    // 0x060000FC  slot 3  RVA 0x04EC7554
    public virtual string ToString();
    // 0x060000FD  slot 2  RVA 0x04EC7644
    public virtual int GetHashCode();
    // 0x060000FE  slot 0  RVA 0x04EC764C
    public virtual bool Equals(object other);
    // 0x060000FF  slot 4  RVA 0x04EC76D0
    public virtual sealed bool Equals(UnityEngine.PhysicsScene other);
    // 0x06000100  slot 65535  RVA 0x04EC20B8
    public bool Raycast(UnityEngine.Vector3 origin, UnityEngine.Vector3 direction, float maxDistance, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x06000101  slot 65535  RVA 0x04EC76E0
    private static bool Internal_RaycastTest(UnityEngine.PhysicsScene physicsScene, UnityEngine.Ray ray, float maxDistance, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x06000102  slot 65535  RVA 0x04EC24E4
    public bool Raycast(UnityEngine.Vector3 origin, UnityEngine.Vector3 direction, UnityEngine.RaycastHit hitInfo, float maxDistance, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x06000103  slot 65535  RVA 0x04EC77D0
    private static bool Internal_Raycast(UnityEngine.PhysicsScene physicsScene, UnityEngine.Ray ray, float maxDistance, UnityEngine.RaycastHit hit, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x06000104  slot 65535  RVA 0x04EC4118
    public int Raycast(UnityEngine.Vector3 origin, UnityEngine.Vector3 direction, UnityEngine.RaycastHit[] raycastHits, float maxDistance, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x06000105  slot 65535  RVA 0x04EC78E0
    private static int Internal_RaycastNonAlloc(UnityEngine.PhysicsScene physicsScene, UnityEngine.Ray ray, UnityEngine.RaycastHit[] raycastHits, float maxDistance, int mask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x06000106  slot 65535  RVA 0x04EC79EC
    private static bool Query_CapsuleCast(UnityEngine.PhysicsScene physicsScene, UnityEngine.Vector3 point1, UnityEngine.Vector3 point2, float radius, UnityEngine.Vector3 direction, float maxDistance, UnityEngine.RaycastHit hitInfo, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x06000107  slot 65535  RVA 0x04EC7B40
    private static bool Internal_CapsuleCast(UnityEngine.PhysicsScene physicsScene, UnityEngine.Vector3 point1, UnityEngine.Vector3 point2, float radius, UnityEngine.Vector3 direction, UnityEngine.RaycastHit hitInfo, float maxDistance, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x06000108  slot 65535  RVA 0x04EC3184
    public bool CapsuleCast(UnityEngine.Vector3 point1, UnityEngine.Vector3 point2, float radius, UnityEngine.Vector3 direction, UnityEngine.RaycastHit hitInfo, float maxDistance, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x06000109  slot 65535  RVA 0x04EC7C50
    private static int Internal_CapsuleCastNonAlloc(UnityEngine.PhysicsScene physicsScene, UnityEngine.Vector3 p0, UnityEngine.Vector3 p1, float radius, UnityEngine.Vector3 direction, UnityEngine.RaycastHit[] raycastHits, float maxDistance, int mask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x0600010A  slot 65535  RVA 0x04EC5E84
    public int CapsuleCast(UnityEngine.Vector3 point1, UnityEngine.Vector3 point2, float radius, UnityEngine.Vector3 direction, UnityEngine.RaycastHit[] results, float maxDistance, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x0600010B  slot 65535  RVA 0x04EC7DA0
    private static int OverlapCapsuleNonAlloc_Internal(UnityEngine.PhysicsScene physicsScene, UnityEngine.Vector3 point0, UnityEngine.Vector3 point1, float radius, UnityEngine.Collider[] results, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x0600010C  slot 65535  RVA 0x04EC7330
    public int OverlapCapsule(UnityEngine.Vector3 point0, UnityEngine.Vector3 point1, float radius, UnityEngine.Collider[] results, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x0600010D  slot 65535  RVA 0x04EC7EC4
    private static bool Query_SphereCast(UnityEngine.PhysicsScene physicsScene, UnityEngine.Vector3 origin, float radius, UnityEngine.Vector3 direction, float maxDistance, UnityEngine.RaycastHit hitInfo, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x0600010E  slot 65535  RVA 0x04EC7FFC
    private static bool Internal_SphereCast(UnityEngine.PhysicsScene physicsScene, UnityEngine.Vector3 origin, float radius, UnityEngine.Vector3 direction, UnityEngine.RaycastHit hitInfo, float maxDistance, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x0600010F  slot 65535  RVA 0x04EC3464
    public bool SphereCast(UnityEngine.Vector3 origin, float radius, UnityEngine.Vector3 direction, UnityEngine.RaycastHit hitInfo, float maxDistance, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x06000110  slot 65535  RVA 0x04EC80DC
    private static int Internal_SphereCastNonAlloc(UnityEngine.PhysicsScene physicsScene, UnityEngine.Vector3 origin, float radius, UnityEngine.Vector3 direction, UnityEngine.RaycastHit[] raycastHits, float maxDistance, int mask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x06000111  slot 65535  RVA 0x04EC60D4
    public int SphereCast(UnityEngine.Vector3 origin, float radius, UnityEngine.Vector3 direction, UnityEngine.RaycastHit[] results, float maxDistance, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x06000112  slot 65535  RVA 0x04EC8210
    private static int OverlapSphereNonAlloc_Internal(UnityEngine.PhysicsScene physicsScene, UnityEngine.Vector3 position, float radius, UnityEngine.Collider[] results, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x06000113  slot 65535  RVA 0x04EC5BD8
    public int OverlapSphere(UnityEngine.Vector3 position, float radius, UnityEngine.Collider[] results, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x06000114  slot 65535  RVA 0x04EC8318
    private static bool Query_BoxCast(UnityEngine.PhysicsScene physicsScene, UnityEngine.Vector3 center, UnityEngine.Vector3 halfExtents, UnityEngine.Vector3 direction, UnityEngine.Quaternion orientation, float maxDistance, UnityEngine.RaycastHit outHit, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x06000115  slot 65535  RVA 0x04EC8478
    private static bool Internal_BoxCast(UnityEngine.PhysicsScene physicsScene, UnityEngine.Vector3 center, UnityEngine.Vector3 halfExtents, UnityEngine.Quaternion orientation, UnityEngine.Vector3 direction, UnityEngine.RaycastHit hitInfo, float maxDistance, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x06000116  slot 65535  RVA 0x04EC384C
    public bool BoxCast(UnityEngine.Vector3 center, UnityEngine.Vector3 halfExtents, UnityEngine.Vector3 direction, UnityEngine.RaycastHit hitInfo, UnityEngine.Quaternion orientation, float maxDistance, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x06000117  slot 65535  RVA 0x04EC8588
    private static int OverlapBoxNonAlloc_Internal(UnityEngine.PhysicsScene physicsScene, UnityEngine.Vector3 center, UnityEngine.Vector3 halfExtents, UnityEngine.Collider[] results, UnityEngine.Quaternion orientation, int mask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x06000118  slot 65535  RVA 0x04EC6AB0
    public int OverlapBox(UnityEngine.Vector3 center, UnityEngine.Vector3 halfExtents, UnityEngine.Collider[] results, UnityEngine.Quaternion orientation, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x06000119  slot 65535  RVA 0x04EC86A0
    private static int Internal_BoxCastNonAlloc(UnityEngine.PhysicsScene physicsScene, UnityEngine.Vector3 center, UnityEngine.Vector3 halfExtents, UnityEngine.Vector3 direction, UnityEngine.RaycastHit[] raycastHits, UnityEngine.Quaternion orientation, float maxDistance, int mask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x0600011A  slot 65535  RVA 0x04EC6C5C
    public int BoxCast(UnityEngine.Vector3 center, UnityEngine.Vector3 halfExtents, UnityEngine.Vector3 direction, UnityEngine.RaycastHit[] results, UnityEngine.Quaternion orientation, float maxDistance, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x0600011B  slot 65535  RVA 0x04EC7758
    private static bool Internal_RaycastTest_Injected(UnityEngine.PhysicsScene physicsScene, UnityEngine.Ray ray, float maxDistance, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x0600011C  slot 65535  RVA 0x04EC7860
    private static bool Internal_Raycast_Injected(UnityEngine.PhysicsScene physicsScene, UnityEngine.Ray ray, float maxDistance, UnityEngine.RaycastHit hit, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x0600011D  slot 65535  RVA 0x04EC796C
    private static int Internal_RaycastNonAlloc_Injected(UnityEngine.PhysicsScene physicsScene, UnityEngine.Ray ray, UnityEngine.RaycastHit[] raycastHits, float maxDistance, int mask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x0600011E  slot 65535  RVA 0x04EC7AA0
    private static bool Query_CapsuleCast_Injected(UnityEngine.PhysicsScene physicsScene, UnityEngine.Vector3 point1, UnityEngine.Vector3 point2, float radius, UnityEngine.Vector3 direction, float maxDistance, UnityEngine.RaycastHit hitInfo, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x0600011F  slot 65535  RVA 0x04EC7D00
    private static int Internal_CapsuleCastNonAlloc_Injected(UnityEngine.PhysicsScene physicsScene, UnityEngine.Vector3 p0, UnityEngine.Vector3 p1, float radius, UnityEngine.Vector3 direction, UnityEngine.RaycastHit[] raycastHits, float maxDistance, int mask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x06000120  slot 65535  RVA 0x04EC7E34
    private static int OverlapCapsuleNonAlloc_Internal_Injected(UnityEngine.PhysicsScene physicsScene, UnityEngine.Vector3 point0, UnityEngine.Vector3 point1, float radius, UnityEngine.Collider[] results, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x06000121  slot 65535  RVA 0x04EC7F64
    private static bool Query_SphereCast_Injected(UnityEngine.PhysicsScene physicsScene, UnityEngine.Vector3 origin, float radius, UnityEngine.Vector3 direction, float maxDistance, UnityEngine.RaycastHit hitInfo, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x06000122  slot 65535  RVA 0x04EC8178
    private static int Internal_SphereCastNonAlloc_Injected(UnityEngine.PhysicsScene physicsScene, UnityEngine.Vector3 origin, float radius, UnityEngine.Vector3 direction, UnityEngine.RaycastHit[] raycastHits, float maxDistance, int mask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x06000123  slot 65535  RVA 0x04EC8298
    private static int OverlapSphereNonAlloc_Internal_Injected(UnityEngine.PhysicsScene physicsScene, UnityEngine.Vector3 position, float radius, UnityEngine.Collider[] results, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x06000124  slot 65535  RVA 0x04EC83D0
    private static bool Query_BoxCast_Injected(UnityEngine.PhysicsScene physicsScene, UnityEngine.Vector3 center, UnityEngine.Vector3 halfExtents, UnityEngine.Vector3 direction, UnityEngine.Quaternion orientation, float maxDistance, UnityEngine.RaycastHit outHit, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x06000125  slot 65535  RVA 0x04EC8618
    private static int OverlapBoxNonAlloc_Internal_Injected(UnityEngine.PhysicsScene physicsScene, UnityEngine.Vector3 center, UnityEngine.Vector3 halfExtents, UnityEngine.Collider[] results, UnityEngine.Quaternion orientation, int mask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x06000126  slot 65535  RVA 0x04EC8754
    private static int Internal_BoxCastNonAlloc_Injected(UnityEngine.PhysicsScene physicsScene, UnityEngine.Vector3 center, UnityEngine.Vector3 halfExtents, UnityEngine.Vector3 direction, UnityEngine.RaycastHit[] raycastHits, UnityEngine.Quaternion orientation, float maxDistance, int mask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
  }
}

namespace UnityEngine
{
  // token 0x02000016
  public class ArticulationBody : UnityEngine.Behaviour
  {
    // 0x06000127  slot 65535  RVA 0x04EBF6F8
    public void .ctor();
  }
}

namespace UnityEngine
{
  // token 0x02000017
  public class Physics
  {
    // 0x0400005F
    float k_MaxFloatMinusEpsilon;
    // 0x04000060
    int IgnoreRaycastLayer;
    // 0x04000061
    int DefaultRaycastLayers;
    // 0x04000062
    int AllLayers;
    // 0x04000063
    int kIgnoreRaycastLayer;
    // 0x04000064
    int kDefaultRaycastLayers;
    // 0x04000065
    int kAllLayers;
    // 0x06000128  slot 65535  RVA 0x04EC1604
    public static float get_minPenetrationForPenalty();
    // 0x06000129  slot 65535  RVA 0x04EC160C
    public static void set_minPenetrationForPenalty(float value);
    // 0x0600012A  slot 65535  RVA 0x04EC1610
    public static UnityEngine.Vector3 get_gravity();
    // 0x0600012B  slot 65535  RVA 0x04EC16A8
    public static void set_gravity(UnityEngine.Vector3 value);
    // 0x0600012C  slot 65535  RVA 0x04EC1738
    public static bool get_PvdState();
    // 0x0600012D  slot 65535  RVA 0x04EC176C
    public static void set_PvdState(bool value);
    // 0x0600012E  slot 65535  RVA 0x04EC17AC
    public static float get_defaultContactOffset();
    // 0x0600012F  slot 65535  RVA 0x04EC17E0
    public static void set_defaultContactOffset(float value);
    // 0x06000130  slot 65535  RVA 0x04EC1824
    public static float get_sleepThreshold();
    // 0x06000131  slot 65535  RVA 0x04EC1858
    public static void set_sleepThreshold(float value);
    // 0x06000132  slot 65535  RVA 0x04EC189C
    public static bool get_queriesHitTriggers();
    // 0x06000133  slot 65535  RVA 0x04EC18D0
    public static void set_queriesHitTriggers(bool value);
    // 0x06000134  slot 65535  RVA 0x04EC1910
    public static bool get_queriesHitBackfaces();
    // 0x06000135  slot 65535  RVA 0x04EC1944
    public static void set_queriesHitBackfaces(bool value);
    // 0x06000136  slot 65535  RVA 0x04EC1984
    public static float get_bounceThreshold();
    // 0x06000137  slot 65535  RVA 0x04EC19B8
    public static void set_bounceThreshold(float value);
    // 0x06000138  slot 65535  RVA 0x04EC19FC
    public static float get_defaultMaxDepenetrationVelocity();
    // 0x06000139  slot 65535  RVA 0x04EC1A30
    public static void set_defaultMaxDepenetrationVelocity(float value);
    // 0x0600013A  slot 65535  RVA 0x04EC1A74
    public static int get_defaultSolverIterations();
    // 0x0600013B  slot 65535  RVA 0x04EC1AA8
    public static void set_defaultSolverIterations(int value);
    // 0x0600013C  slot 65535  RVA 0x04EC1AE8
    public static int get_defaultSolverVelocityIterations();
    // 0x0600013D  slot 65535  RVA 0x04EC1B1C
    public static void set_defaultSolverVelocityIterations(int value);
    // 0x0600013E  slot 65535  RVA 0x04EC1B5C
    public static float get_bounceTreshold();
    // 0x0600013F  slot 65535  RVA 0x04EC1B90
    public static void set_bounceTreshold(float value);
    // 0x06000140  slot 65535  RVA 0x04EC1BD4
    public static float get_sleepVelocity();
    // 0x06000141  slot 65535  RVA 0x04EC1BDC
    public static void set_sleepVelocity(float value);
    // 0x06000142  slot 65535  RVA 0x04EC1BE0
    public static float get_sleepAngularVelocity();
    // 0x06000143  slot 65535  RVA 0x04EC1BE8
    public static void set_sleepAngularVelocity(float value);
    // 0x06000144  slot 65535  RVA 0x04EC1BEC
    public static float get_maxAngularVelocity();
    // 0x06000145  slot 65535  RVA 0x04EC1BF4
    public static void set_maxAngularVelocity(float value);
    // 0x06000146  slot 65535  RVA 0x04EC1BF8
    public static int get_solverIterationCount();
    // 0x06000147  slot 65535  RVA 0x04EC1C2C
    public static void set_solverIterationCount(int value);
    // 0x06000148  slot 65535  RVA 0x04EC1C6C
    public static int get_solverVelocityIterationCount();
    // 0x06000149  slot 65535  RVA 0x04EC1CA0
    public static void set_solverVelocityIterationCount(int value);
    // 0x0600014A  slot 65535  RVA 0x04EC1CE0
    public static float get_penetrationPenaltyForce();
    // 0x0600014B  slot 65535  RVA 0x04EC1CE8
    public static void set_penetrationPenaltyForce(float value);
    // 0x0600014C  slot 65535  RVA 0x04EC1CEC
    public static float get_defaultMaxAngularSpeed();
    // 0x0600014D  slot 65535  RVA 0x04EC1D20
    public static void set_defaultMaxAngularSpeed(float value);
    // 0x0600014E  slot 65535  RVA 0x04EC1D64
    public static UnityEngine.PhysicsScene get_defaultPhysicsScene();
    // 0x0600014F  slot 65535  RVA 0x04EC1DEC
    public static void IgnoreCollision(UnityEngine.Collider collider1, UnityEngine.Collider collider2, bool ignore);
    // 0x06000150  slot 65535  RVA 0x04EC1E44
    public static void IgnoreCollision(UnityEngine.Collider collider1, UnityEngine.Collider collider2);
    // 0x06000151  slot 65535  RVA 0x04EC1E98
    public static void IgnoreLayerCollision(int layer1, int layer2, bool ignore);
    // 0x06000152  slot 65535  RVA 0x04EC1EF0
    public static void IgnoreLayerCollision(int layer1, int layer2);
    // 0x06000153  slot 65535  RVA 0x04EC1F44
    public static bool GetIgnoreLayerCollision(int layer1, int layer2);
    // 0x06000154  slot 65535  RVA 0x04EC1F94
    public static bool GetIgnoreCollision(UnityEngine.Collider collider1, UnityEngine.Collider collider2);
    // 0x06000155  slot 65535  RVA 0x04EC1FE4
    public static bool Raycast(UnityEngine.Vector3 origin, UnityEngine.Vector3 direction, float maxDistance, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x06000156  slot 65535  RVA 0x04EC21C0
    public static bool Raycast(UnityEngine.Vector3 origin, UnityEngine.Vector3 direction, float maxDistance, int layerMask);
    // 0x06000157  slot 65535  RVA 0x04EC2288
    public static bool Raycast(UnityEngine.Vector3 origin, UnityEngine.Vector3 direction, float maxDistance);
    // 0x06000158  slot 65535  RVA 0x04EC234C
    public static bool Raycast(UnityEngine.Vector3 origin, UnityEngine.Vector3 direction);
    // 0x06000159  slot 65535  RVA 0x04EC2408
    public static bool Raycast(UnityEngine.Vector3 origin, UnityEngine.Vector3 direction, UnityEngine.RaycastHit hitInfo, float maxDistance, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x0600015A  slot 65535  RVA 0x04EC2604
    public static bool Raycast(UnityEngine.Vector3 origin, UnityEngine.Vector3 direction, UnityEngine.RaycastHit hitInfo, float maxDistance, int layerMask);
    // 0x0600015B  slot 65535  RVA 0x04EC26DC
    public static bool Raycast(UnityEngine.Vector3 origin, UnityEngine.Vector3 direction, UnityEngine.RaycastHit hitInfo, float maxDistance);
    // 0x0600015C  slot 65535  RVA 0x04EC27A8
    public static bool Raycast(UnityEngine.Vector3 origin, UnityEngine.Vector3 direction, UnityEngine.RaycastHit hitInfo);
    // 0x0600015D  slot 65535  RVA 0x04EC286C
    public static bool Raycast(UnityEngine.Ray ray, float maxDistance, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x0600015E  slot 65535  RVA 0x04EC2940
    public static bool Raycast(UnityEngine.Ray ray, float maxDistance, int layerMask);
    // 0x0600015F  slot 65535  RVA 0x04EC2A10
    public static bool Raycast(UnityEngine.Ray ray, float maxDistance);
    // 0x06000160  slot 65535  RVA 0x04EC2AD4
    public static bool Raycast(UnityEngine.Ray ray);
    // 0x06000161  slot 65535  RVA 0x04EC2B98
    public static bool Raycast(UnityEngine.Ray ray, UnityEngine.RaycastHit hitInfo, float maxDistance, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x06000162  slot 65535  RVA 0x04EC2C7C
    public static bool Raycast(UnityEngine.Ray ray, UnityEngine.RaycastHit hitInfo, float maxDistance, int layerMask);
    // 0x06000163  slot 65535  RVA 0x04EC2D04
    public static bool Raycast(UnityEngine.Ray ray, UnityEngine.RaycastHit hitInfo, float maxDistance);
    // 0x06000164  slot 65535  RVA 0x04EC2DD8
    public static bool Raycast(UnityEngine.Ray ray, UnityEngine.RaycastHit hitInfo);
    // 0x06000165  slot 65535  RVA 0x04EC2EAC
    public static bool Linecast(UnityEngine.Vector3 start, UnityEngine.Vector3 end, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x06000166  slot 65535  RVA 0x04EC2F88
    public static bool Linecast(UnityEngine.Vector3 start, UnityEngine.Vector3 end, int layerMask);
    // 0x06000167  slot 65535  RVA 0x04EC2F90
    public static bool Linecast(UnityEngine.Vector3 start, UnityEngine.Vector3 end);
    // 0x06000168  slot 65535  RVA 0x04EC2F9C
    public static bool Linecast(UnityEngine.Vector3 start, UnityEngine.Vector3 end, UnityEngine.RaycastHit hitInfo, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x06000169  slot 65535  RVA 0x04EC3080
    public static bool Linecast(UnityEngine.Vector3 start, UnityEngine.Vector3 end, UnityEngine.RaycastHit hitInfo, int layerMask);
    // 0x0600016A  slot 65535  RVA 0x04EC3088
    public static bool Linecast(UnityEngine.Vector3 start, UnityEngine.Vector3 end, UnityEngine.RaycastHit hitInfo);
    // 0x0600016B  slot 65535  RVA 0x04EC3094
    public static bool CapsuleCast(UnityEngine.Vector3 point1, UnityEngine.Vector3 point2, float radius, UnityEngine.Vector3 direction, float maxDistance, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x0600016C  slot 65535  RVA 0x04EC31A4
    public static bool CapsuleCast(UnityEngine.Vector3 point1, UnityEngine.Vector3 point2, float radius, UnityEngine.Vector3 direction, float maxDistance, int layerMask);
    // 0x0600016D  slot 65535  RVA 0x04EC31C4
    public static bool CapsuleCast(UnityEngine.Vector3 point1, UnityEngine.Vector3 point2, float radius, UnityEngine.Vector3 direction, float maxDistance);
    // 0x0600016E  slot 65535  RVA 0x04EC31E8
    public static bool CapsuleCast(UnityEngine.Vector3 point1, UnityEngine.Vector3 point2, float radius, UnityEngine.Vector3 direction);
    // 0x0600016F  slot 65535  RVA 0x04EC3228
    public static bool CapsuleCast(UnityEngine.Vector3 point1, UnityEngine.Vector3 point2, float radius, UnityEngine.Vector3 direction, UnityEngine.RaycastHit hitInfo, float maxDistance, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x06000170  slot 65535  RVA 0x04EC3308
    public static bool CapsuleCast(UnityEngine.Vector3 point1, UnityEngine.Vector3 point2, float radius, UnityEngine.Vector3 direction, UnityEngine.RaycastHit hitInfo, float maxDistance, int layerMask);
    // 0x06000171  slot 65535  RVA 0x04EC3328
    public static bool CapsuleCast(UnityEngine.Vector3 point1, UnityEngine.Vector3 point2, float radius, UnityEngine.Vector3 direction, UnityEngine.RaycastHit hitInfo, float maxDistance);
    // 0x06000172  slot 65535  RVA 0x04EC334C
    public static bool CapsuleCast(UnityEngine.Vector3 point1, UnityEngine.Vector3 point2, float radius, UnityEngine.Vector3 direction, UnityEngine.RaycastHit hitInfo);
    // 0x06000173  slot 65535  RVA 0x04EC338C
    public static bool SphereCast(UnityEngine.Vector3 origin, float radius, UnityEngine.Vector3 direction, UnityEngine.RaycastHit hitInfo, float maxDistance, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x06000174  slot 65535  RVA 0x04EC346C
    public static bool SphereCast(UnityEngine.Vector3 origin, float radius, UnityEngine.Vector3 direction, UnityEngine.RaycastHit hitInfo, float maxDistance, int layerMask);
    // 0x06000175  slot 65535  RVA 0x04EC3474
    public static bool SphereCast(UnityEngine.Vector3 origin, float radius, UnityEngine.Vector3 direction, UnityEngine.RaycastHit hitInfo, float maxDistance);
    // 0x06000176  slot 65535  RVA 0x04EC3480
    public static bool SphereCast(UnityEngine.Vector3 origin, float radius, UnityEngine.Vector3 direction, UnityEngine.RaycastHit hitInfo);
    // 0x06000177  slot 65535  RVA 0x04EC3494
    public static bool SphereCast(UnityEngine.Ray ray, float radius, float maxDistance, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x06000178  slot 65535  RVA 0x04EC3550
    public static bool SphereCast(UnityEngine.Ray ray, float radius, float maxDistance, int layerMask);
    // 0x06000179  slot 65535  RVA 0x04EC3588
    public static bool SphereCast(UnityEngine.Ray ray, float radius, float maxDistance);
    // 0x0600017A  slot 65535  RVA 0x04EC35C4
    public static bool SphereCast(UnityEngine.Ray ray, float radius);
    // 0x0600017B  slot 65535  RVA 0x04EC3608
    public static bool SphereCast(UnityEngine.Ray ray, float radius, UnityEngine.RaycastHit hitInfo, float maxDistance, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x0600017C  slot 65535  RVA 0x04EC36A4
    public static bool SphereCast(UnityEngine.Ray ray, float radius, UnityEngine.RaycastHit hitInfo, float maxDistance, int layerMask);
    // 0x0600017D  slot 65535  RVA 0x04EC36DC
    public static bool SphereCast(UnityEngine.Ray ray, float radius, UnityEngine.RaycastHit hitInfo, float maxDistance);
    // 0x0600017E  slot 65535  RVA 0x04EC3718
    public static bool SphereCast(UnityEngine.Ray ray, float radius, UnityEngine.RaycastHit hitInfo);
    // 0x0600017F  slot 65535  RVA 0x04EC375C
    public static bool BoxCast(UnityEngine.Vector3 center, UnityEngine.Vector3 halfExtents, UnityEngine.Vector3 direction, UnityEngine.Quaternion orientation, float maxDistance, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x06000180  slot 65535  RVA 0x04EC387C
    public static bool BoxCast(UnityEngine.Vector3 center, UnityEngine.Vector3 halfExtents, UnityEngine.Vector3 direction, UnityEngine.Quaternion orientation, float maxDistance, int layerMask);
    // 0x06000181  slot 65535  RVA 0x04EC38A4
    public static bool BoxCast(UnityEngine.Vector3 center, UnityEngine.Vector3 halfExtents, UnityEngine.Vector3 direction, UnityEngine.Quaternion orientation, float maxDistance);
    // 0x06000182  slot 65535  RVA 0x04EC38D0
    public static bool BoxCast(UnityEngine.Vector3 center, UnityEngine.Vector3 halfExtents, UnityEngine.Vector3 direction, UnityEngine.Quaternion orientation);
    // 0x06000183  slot 65535  RVA 0x04EC3918
    public static bool BoxCast(UnityEngine.Vector3 center, UnityEngine.Vector3 halfExtents, UnityEngine.Vector3 direction);
    // 0x06000184  slot 65535  RVA 0x04EC39C0
    public static bool BoxCast(UnityEngine.Vector3 center, UnityEngine.Vector3 halfExtents, UnityEngine.Vector3 direction, UnityEngine.RaycastHit hitInfo, UnityEngine.Quaternion orientation, float maxDistance, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x06000185  slot 65535  RVA 0x04EC3A98
    public static bool BoxCast(UnityEngine.Vector3 center, UnityEngine.Vector3 halfExtents, UnityEngine.Vector3 direction, UnityEngine.RaycastHit hitInfo, UnityEngine.Quaternion orientation, float maxDistance, int layerMask);
    // 0x06000186  slot 65535  RVA 0x04EC3AC0
    public static bool BoxCast(UnityEngine.Vector3 center, UnityEngine.Vector3 halfExtents, UnityEngine.Vector3 direction, UnityEngine.RaycastHit hitInfo, UnityEngine.Quaternion orientation, float maxDistance);
    // 0x06000187  slot 65535  RVA 0x04EC3AEC
    public static bool BoxCast(UnityEngine.Vector3 center, UnityEngine.Vector3 halfExtents, UnityEngine.Vector3 direction, UnityEngine.RaycastHit hitInfo, UnityEngine.Quaternion orientation);
    // 0x06000188  slot 65535  RVA 0x04EC3B34
    public static bool BoxCast(UnityEngine.Vector3 center, UnityEngine.Vector3 halfExtents, UnityEngine.Vector3 direction, UnityEngine.RaycastHit hitInfo);
    // 0x06000189  slot 65535  RVA 0x04EC3BE4
    private static UnityEngine.RaycastHit[] Internal_RaycastAll(UnityEngine.PhysicsScene physicsScene, UnityEngine.Ray ray, float maxDistance, int mask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x0600018A  slot 65535  RVA 0x04EC3CD0
    public static UnityEngine.RaycastHit[] RaycastAll(UnityEngine.Vector3 origin, UnityEngine.Vector3 direction, float maxDistance, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x0600018B  slot 65535  RVA 0x04EC3E2C
    public static UnityEngine.RaycastHit[] RaycastAll(UnityEngine.Vector3 origin, UnityEngine.Vector3 direction, float maxDistance, int layerMask);
    // 0x0600018C  slot 65535  RVA 0x04EC3E34
    public static UnityEngine.RaycastHit[] RaycastAll(UnityEngine.Vector3 origin, UnityEngine.Vector3 direction, float maxDistance);
    // 0x0600018D  slot 65535  RVA 0x04EC3E40
    public static UnityEngine.RaycastHit[] RaycastAll(UnityEngine.Vector3 origin, UnityEngine.Vector3 direction);
    // 0x0600018E  slot 65535  RVA 0x04EC3E54
    public static UnityEngine.RaycastHit[] RaycastAll(UnityEngine.Ray ray, float maxDistance, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x0600018F  slot 65535  RVA 0x04EC3ED8
    public static UnityEngine.RaycastHit[] RaycastAll(UnityEngine.Ray ray, float maxDistance, int layerMask);
    // 0x06000190  slot 65535  RVA 0x04EC3F50
    public static UnityEngine.RaycastHit[] RaycastAll(UnityEngine.Ray ray, float maxDistance);
    // 0x06000191  slot 65535  RVA 0x04EC3FC4
    public static UnityEngine.RaycastHit[] RaycastAll(UnityEngine.Ray ray);
    // 0x06000192  slot 65535  RVA 0x04EC4038
    public static int RaycastNonAlloc(UnityEngine.Ray ray, UnityEngine.RaycastHit[] results, float maxDistance, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x06000193  slot 65535  RVA 0x04EC4228
    public static int RaycastNonAlloc(UnityEngine.Ray ray, UnityEngine.RaycastHit[] results, float maxDistance, int layerMask);
    // 0x06000194  slot 65535  RVA 0x04EC42FC
    public static int RaycastNonAlloc(UnityEngine.Ray ray, UnityEngine.RaycastHit[] results, float maxDistance);
    // 0x06000195  slot 65535  RVA 0x04EC43CC
    public static int RaycastNonAlloc(UnityEngine.Ray ray, UnityEngine.RaycastHit[] results);
    // 0x06000196  slot 65535  RVA 0x04EC449C
    public static int RaycastNonAlloc(UnityEngine.Vector3 origin, UnityEngine.Vector3 direction, UnityEngine.RaycastHit[] results, float maxDistance, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x06000197  slot 65535  RVA 0x04EC4574
    public static int RaycastNonAlloc(UnityEngine.Vector3 origin, UnityEngine.Vector3 direction, UnityEngine.RaycastHit[] results, float maxDistance, int layerMask);
    // 0x06000198  slot 65535  RVA 0x04EC4648
    public static int RaycastNonAlloc(UnityEngine.Vector3 origin, UnityEngine.Vector3 direction, UnityEngine.RaycastHit[] results, float maxDistance);
    // 0x06000199  slot 65535  RVA 0x04EC4710
    public static int RaycastNonAlloc(UnityEngine.Vector3 origin, UnityEngine.Vector3 direction, UnityEngine.RaycastHit[] results);
    // 0x0600019A  slot 65535  RVA 0x04EC47D0
    private static UnityEngine.RaycastHit[] Query_CapsuleCastAll(UnityEngine.PhysicsScene physicsScene, UnityEngine.Vector3 p0, UnityEngine.Vector3 p1, float radius, UnityEngine.Vector3 direction, float maxDistance, int mask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x0600019B  slot 65535  RVA 0x04EC4910
    public static UnityEngine.RaycastHit[] CapsuleCastAll(UnityEngine.Vector3 point1, UnityEngine.Vector3 point2, float radius, UnityEngine.Vector3 direction, float maxDistance, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x0600019C  slot 65535  RVA 0x04EC4A60
    public static UnityEngine.RaycastHit[] CapsuleCastAll(UnityEngine.Vector3 point1, UnityEngine.Vector3 point2, float radius, UnityEngine.Vector3 direction, float maxDistance, int layerMask);
    // 0x0600019D  slot 65535  RVA 0x04EC4A80
    public static UnityEngine.RaycastHit[] CapsuleCastAll(UnityEngine.Vector3 point1, UnityEngine.Vector3 point2, float radius, UnityEngine.Vector3 direction, float maxDistance);
    // 0x0600019E  slot 65535  RVA 0x04EC4AA4
    public static UnityEngine.RaycastHit[] CapsuleCastAll(UnityEngine.Vector3 point1, UnityEngine.Vector3 point2, float radius, UnityEngine.Vector3 direction);
    // 0x0600019F  slot 65535  RVA 0x04EC4AE0
    private static UnityEngine.RaycastHit[] Query_SphereCastAll(UnityEngine.PhysicsScene physicsScene, UnityEngine.Vector3 origin, float radius, UnityEngine.Vector3 direction, float maxDistance, int mask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x060001A0  slot 65535  RVA 0x04EC4BFC
    public static UnityEngine.RaycastHit[] SphereCastAll(UnityEngine.Vector3 origin, float radius, UnityEngine.Vector3 direction, float maxDistance, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x060001A1  slot 65535  RVA 0x04EC4D2C
    public static UnityEngine.RaycastHit[] SphereCastAll(UnityEngine.Vector3 origin, float radius, UnityEngine.Vector3 direction, float maxDistance, int layerMask);
    // 0x060001A2  slot 65535  RVA 0x04EC4D34
    public static UnityEngine.RaycastHit[] SphereCastAll(UnityEngine.Vector3 origin, float radius, UnityEngine.Vector3 direction, float maxDistance);
    // 0x060001A3  slot 65535  RVA 0x04EC4D40
    public static UnityEngine.RaycastHit[] SphereCastAll(UnityEngine.Vector3 origin, float radius, UnityEngine.Vector3 direction);
    // 0x060001A4  slot 65535  RVA 0x04EC4D54
    public static UnityEngine.RaycastHit[] SphereCastAll(UnityEngine.Ray ray, float radius, float maxDistance, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x060001A5  slot 65535  RVA 0x04EC4DE8
    public static UnityEngine.RaycastHit[] SphereCastAll(UnityEngine.Ray ray, float radius, float maxDistance, int layerMask);
    // 0x060001A6  slot 65535  RVA 0x04EC4E1C
    public static UnityEngine.RaycastHit[] SphereCastAll(UnityEngine.Ray ray, float radius, float maxDistance);
    // 0x060001A7  slot 65535  RVA 0x04EC4E54
    public static UnityEngine.RaycastHit[] SphereCastAll(UnityEngine.Ray ray, float radius);
    // 0x060001A8  slot 65535  RVA 0x04EC4E94
    private static UnityEngine.Collider[] OverlapCapsule_Internal(UnityEngine.PhysicsScene physicsScene, UnityEngine.Vector3 point0, UnityEngine.Vector3 point1, float radius, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x060001A9  slot 65535  RVA 0x04EC4FA0
    public static UnityEngine.Collider[] OverlapCapsule(UnityEngine.Vector3 point0, UnityEngine.Vector3 point1, float radius, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x060001AA  slot 65535  RVA 0x04EC5064
    public static UnityEngine.Collider[] OverlapCapsule(UnityEngine.Vector3 point0, UnityEngine.Vector3 point1, float radius, int layerMask);
    // 0x060001AB  slot 65535  RVA 0x04EC506C
    public static UnityEngine.Collider[] OverlapCapsule(UnityEngine.Vector3 point0, UnityEngine.Vector3 point1, float radius);
    // 0x060001AC  slot 65535  RVA 0x04EC5078
    private static UnityEngine.Collider[] OverlapSphere_Internal(UnityEngine.PhysicsScene physicsScene, UnityEngine.Vector3 position, float radius, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x060001AD  slot 65535  RVA 0x04EC5170
    public static UnityEngine.Collider[] OverlapSphere(UnityEngine.Vector3 position, float radius, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x060001AE  slot 65535  RVA 0x04EC5204
    public static UnityEngine.Collider[] OverlapSphere(UnityEngine.Vector3 position, float radius, int layerMask);
    // 0x060001AF  slot 65535  RVA 0x04EC520C
    public static UnityEngine.Collider[] OverlapSphere(UnityEngine.Vector3 position, float radius);
    // 0x060001B0  slot 65535  RVA 0x04EC5218
    internal static void Simulate_Internal(UnityEngine.PhysicsScene physicsScene, float step);
    // 0x060001B1  slot 65535  RVA 0x04EC52C4
    public static void Simulate(float step);
    // 0x060001B2  slot 65535  RVA 0x04EC53E8
    public static bool get_autoSimulation();
    // 0x060001B3  slot 65535  RVA 0x04EC541C
    public static void set_autoSimulation(bool value);
    // 0x060001B4  slot 65535  RVA 0x04EC545C
    public static void SyncTransforms();
    // 0x060001B5  slot 65535  RVA 0x04EC5490
    public static bool get_autoSyncTransforms();
    // 0x060001B6  slot 65535  RVA 0x04EC54C4
    public static void set_autoSyncTransforms(bool value);
    // 0x060001B7  slot 65535  RVA 0x04EC5504
    public static bool get_reuseCollisionCallbacks();
    // 0x060001B8  slot 65535  RVA 0x04EC5538
    public static void set_reuseCollisionCallbacks(bool value);
    // 0x060001B9  slot 65535  RVA 0x04EC5578
    private static bool Query_ComputePenetration(UnityEngine.Collider colliderA, UnityEngine.Vector3 positionA, UnityEngine.Quaternion rotationA, UnityEngine.Collider colliderB, UnityEngine.Vector3 positionB, UnityEngine.Quaternion rotationB, UnityEngine.Vector3 direction, float distance);
    // 0x060001BA  slot 65535  RVA 0x04EC56C0
    public static bool ComputePenetration(UnityEngine.Collider colliderA, UnityEngine.Vector3 positionA, UnityEngine.Quaternion rotationA, UnityEngine.Collider colliderB, UnityEngine.Vector3 positionB, UnityEngine.Quaternion rotationB, UnityEngine.Vector3 direction, float distance);
    // 0x060001BB  slot 65535  RVA 0x04EC577C
    private static UnityEngine.Vector3 Query_ClosestPoint(UnityEngine.Collider collider, UnityEngine.Vector3 position, UnityEngine.Quaternion rotation, UnityEngine.Vector3 point);
    // 0x060001BC  slot 65535  RVA 0x04EC5878
    public static UnityEngine.Vector3 ClosestPoint(UnityEngine.Vector3 point, UnityEngine.Collider collider, UnityEngine.Vector3 position, UnityEngine.Quaternion rotation);
    // 0x060001BD  slot 65535  RVA 0x04EC58A8
    public static float get_interCollisionDistance();
    // 0x060001BE  slot 65535  RVA 0x04EC58DC
    public static void set_interCollisionDistance(float value);
    // 0x060001BF  slot 65535  RVA 0x04EC5920
    public static float get_interCollisionStiffness();
    // 0x060001C0  slot 65535  RVA 0x04EC5954
    public static void set_interCollisionStiffness(float value);
    // 0x060001C1  slot 65535  RVA 0x04EC5998
    public static bool get_interCollisionSettingsToggle();
    // 0x060001C2  slot 65535  RVA 0x04EC59CC
    public static void set_interCollisionSettingsToggle(bool value);
    // 0x060001C3  slot 65535  RVA 0x04EC5A0C
    public static UnityEngine.Vector3 get_clothGravity();
    // 0x060001C4  slot 65535  RVA 0x04EC5AA4
    public static void set_clothGravity(UnityEngine.Vector3 value);
    // 0x060001C5  slot 65535  RVA 0x04EC5B34
    public static int OverlapSphereNonAlloc(UnityEngine.Vector3 position, float radius, UnityEngine.Collider[] results, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x060001C6  slot 65535  RVA 0x04EC5BE0
    public static int OverlapSphereNonAlloc(UnityEngine.Vector3 position, float radius, UnityEngine.Collider[] results, int layerMask);
    // 0x060001C7  slot 65535  RVA 0x04EC5BE8
    public static int OverlapSphereNonAlloc(UnityEngine.Vector3 position, float radius, UnityEngine.Collider[] results);
    // 0x060001C8  slot 65535  RVA 0x04EC5BF4
    private static bool CheckSphere_Internal(UnityEngine.PhysicsScene physicsScene, UnityEngine.Vector3 position, float radius, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x060001C9  slot 65535  RVA 0x04EC5CF0
    public static bool CheckSphere(UnityEngine.Vector3 position, float radius, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x060001CA  slot 65535  RVA 0x04EC5D88
    public static bool CheckSphere(UnityEngine.Vector3 position, float radius, int layerMask);
    // 0x060001CB  slot 65535  RVA 0x04EC5D90
    public static bool CheckSphere(UnityEngine.Vector3 position, float radius);
    // 0x060001CC  slot 65535  RVA 0x04EC5D9C
    public static int CapsuleCastNonAlloc(UnityEngine.Vector3 point1, UnityEngine.Vector3 point2, float radius, UnityEngine.Vector3 direction, UnityEngine.RaycastHit[] results, float maxDistance, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x060001CD  slot 65535  RVA 0x04EC5F74
    public static int CapsuleCastNonAlloc(UnityEngine.Vector3 point1, UnityEngine.Vector3 point2, float radius, UnityEngine.Vector3 direction, UnityEngine.RaycastHit[] results, float maxDistance, int layerMask);
    // 0x060001CE  slot 65535  RVA 0x04EC5F94
    public static int CapsuleCastNonAlloc(UnityEngine.Vector3 point1, UnityEngine.Vector3 point2, float radius, UnityEngine.Vector3 direction, UnityEngine.RaycastHit[] results, float maxDistance);
    // 0x060001CF  slot 65535  RVA 0x04EC5FB8
    public static int CapsuleCastNonAlloc(UnityEngine.Vector3 point1, UnityEngine.Vector3 point2, float radius, UnityEngine.Vector3 direction, UnityEngine.RaycastHit[] results);
    // 0x060001D0  slot 65535  RVA 0x04EC5FF4
    public static int SphereCastNonAlloc(UnityEngine.Vector3 origin, float radius, UnityEngine.Vector3 direction, UnityEngine.RaycastHit[] results, float maxDistance, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x060001D1  slot 65535  RVA 0x04EC6194
    public static int SphereCastNonAlloc(UnityEngine.Vector3 origin, float radius, UnityEngine.Vector3 direction, UnityEngine.RaycastHit[] results, float maxDistance, int layerMask);
    // 0x060001D2  slot 65535  RVA 0x04EC619C
    public static int SphereCastNonAlloc(UnityEngine.Vector3 origin, float radius, UnityEngine.Vector3 direction, UnityEngine.RaycastHit[] results, float maxDistance);
    // 0x060001D3  slot 65535  RVA 0x04EC61A8
    public static int SphereCastNonAlloc(UnityEngine.Vector3 origin, float radius, UnityEngine.Vector3 direction, UnityEngine.RaycastHit[] results);
    // 0x060001D4  slot 65535  RVA 0x04EC61BC
    public static int SphereCastNonAlloc(UnityEngine.Ray ray, float radius, UnityEngine.RaycastHit[] results, float maxDistance, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x060001D5  slot 65535  RVA 0x04EC6258
    public static int SphereCastNonAlloc(UnityEngine.Ray ray, float radius, UnityEngine.RaycastHit[] results, float maxDistance, int layerMask);
    // 0x060001D6  slot 65535  RVA 0x04EC628C
    public static int SphereCastNonAlloc(UnityEngine.Ray ray, float radius, UnityEngine.RaycastHit[] results, float maxDistance);
    // 0x060001D7  slot 65535  RVA 0x04EC62C4
    public static int SphereCastNonAlloc(UnityEngine.Ray ray, float radius, UnityEngine.RaycastHit[] results);
    // 0x060001D8  slot 65535  RVA 0x04EC6304
    private static bool CheckCapsule_Internal(UnityEngine.PhysicsScene physicsScene, UnityEngine.Vector3 start, UnityEngine.Vector3 end, float radius, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x060001D9  slot 65535  RVA 0x04EC6414
    public static bool CheckCapsule(UnityEngine.Vector3 start, UnityEngine.Vector3 end, float radius, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x060001DA  slot 65535  RVA 0x04EC64DC
    public static bool CheckCapsule(UnityEngine.Vector3 start, UnityEngine.Vector3 end, float radius, int layerMask);
    // 0x060001DB  slot 65535  RVA 0x04EC64E4
    public static bool CheckCapsule(UnityEngine.Vector3 start, UnityEngine.Vector3 end, float radius);
    // 0x060001DC  slot 65535  RVA 0x04EC64F0
    private static bool CheckBox_Internal(UnityEngine.PhysicsScene physicsScene, UnityEngine.Vector3 center, UnityEngine.Vector3 halfExtents, UnityEngine.Quaternion orientation, int layermask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x060001DD  slot 65535  RVA 0x04EC65FC
    public static bool CheckBox(UnityEngine.Vector3 center, UnityEngine.Vector3 halfExtents, UnityEngine.Quaternion orientation, int layermask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x060001DE  slot 65535  RVA 0x04EC66CC
    public static bool CheckBox(UnityEngine.Vector3 center, UnityEngine.Vector3 halfExtents, UnityEngine.Quaternion orientation, int layerMask);
    // 0x060001DF  slot 65535  RVA 0x04EC66DC
    public static bool CheckBox(UnityEngine.Vector3 center, UnityEngine.Vector3 halfExtents, UnityEngine.Quaternion orientation);
    // 0x060001E0  slot 65535  RVA 0x04EC66F0
    public static bool CheckBox(UnityEngine.Vector3 center, UnityEngine.Vector3 halfExtents);
    // 0x060001E1  slot 65535  RVA 0x04EC6770
    private static UnityEngine.Collider[] OverlapBox_Internal(UnityEngine.PhysicsScene physicsScene, UnityEngine.Vector3 center, UnityEngine.Vector3 halfExtents, UnityEngine.Quaternion orientation, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x060001E2  slot 65535  RVA 0x04EC6878
    public static UnityEngine.Collider[] OverlapBox(UnityEngine.Vector3 center, UnityEngine.Vector3 halfExtents, UnityEngine.Quaternion orientation, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x060001E3  slot 65535  RVA 0x04EC6944
    public static UnityEngine.Collider[] OverlapBox(UnityEngine.Vector3 center, UnityEngine.Vector3 halfExtents, UnityEngine.Quaternion orientation, int layerMask);
    // 0x060001E4  slot 65535  RVA 0x04EC6954
    public static UnityEngine.Collider[] OverlapBox(UnityEngine.Vector3 center, UnityEngine.Vector3 halfExtents, UnityEngine.Quaternion orientation);
    // 0x060001E5  slot 65535  RVA 0x04EC6968
    public static UnityEngine.Collider[] OverlapBox(UnityEngine.Vector3 center, UnityEngine.Vector3 halfExtents);
    // 0x060001E6  slot 65535  RVA 0x04EC69E4
    public static int OverlapBoxNonAlloc(UnityEngine.Vector3 center, UnityEngine.Vector3 halfExtents, UnityEngine.Collider[] results, UnityEngine.Quaternion orientation, int mask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x060001E7  slot 65535  RVA 0x04EC6ACC
    public static int OverlapBoxNonAlloc(UnityEngine.Vector3 center, UnityEngine.Vector3 halfExtents, UnityEngine.Collider[] results, UnityEngine.Quaternion orientation, int mask);
    // 0x060001E8  slot 65535  RVA 0x04EC6ADC
    public static int OverlapBoxNonAlloc(UnityEngine.Vector3 center, UnityEngine.Vector3 halfExtents, UnityEngine.Collider[] results, UnityEngine.Quaternion orientation);
    // 0x060001E9  slot 65535  RVA 0x04EC6AF0
    public static int OverlapBoxNonAlloc(UnityEngine.Vector3 center, UnityEngine.Vector3 halfExtents, UnityEngine.Collider[] results);
    // 0x060001EA  slot 65535  RVA 0x04EC6B7C
    public static int BoxCastNonAlloc(UnityEngine.Vector3 center, UnityEngine.Vector3 halfExtents, UnityEngine.Vector3 direction, UnityEngine.RaycastHit[] results, UnityEngine.Quaternion orientation, float maxDistance, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x060001EB  slot 65535  RVA 0x04EC6D4C
    public static int BoxCastNonAlloc(UnityEngine.Vector3 center, UnityEngine.Vector3 halfExtents, UnityEngine.Vector3 direction, UnityEngine.RaycastHit[] results, UnityEngine.Quaternion orientation);
    // 0x060001EC  slot 65535  RVA 0x04EC6D90
    public static int BoxCastNonAlloc(UnityEngine.Vector3 center, UnityEngine.Vector3 halfExtents, UnityEngine.Vector3 direction, UnityEngine.RaycastHit[] results, UnityEngine.Quaternion orientation, float maxDistance);
    // 0x060001ED  slot 65535  RVA 0x04EC6DBC
    public static int BoxCastNonAlloc(UnityEngine.Vector3 center, UnityEngine.Vector3 halfExtents, UnityEngine.Vector3 direction, UnityEngine.RaycastHit[] results, UnityEngine.Quaternion orientation, float maxDistance, int layerMask);
    // 0x060001EE  slot 65535  RVA 0x04EC6DE4
    public static int BoxCastNonAlloc(UnityEngine.Vector3 center, UnityEngine.Vector3 halfExtents, UnityEngine.Vector3 direction, UnityEngine.RaycastHit[] results);
    // 0x060001EF  slot 65535  RVA 0x04EC6E90
    private static UnityEngine.RaycastHit[] Internal_BoxCastAll(UnityEngine.PhysicsScene physicsScene, UnityEngine.Vector3 center, UnityEngine.Vector3 halfExtents, UnityEngine.Vector3 direction, UnityEngine.Quaternion orientation, float maxDistance, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x060001F0  slot 65535  RVA 0x04EC6FD4
    public static UnityEngine.RaycastHit[] BoxCastAll(UnityEngine.Vector3 center, UnityEngine.Vector3 halfExtents, UnityEngine.Vector3 direction, UnityEngine.Quaternion orientation, float maxDistance, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x060001F1  slot 65535  RVA 0x04EC7130
    public static UnityEngine.RaycastHit[] BoxCastAll(UnityEngine.Vector3 center, UnityEngine.Vector3 halfExtents, UnityEngine.Vector3 direction, UnityEngine.Quaternion orientation, float maxDistance, int layerMask);
    // 0x060001F2  slot 65535  RVA 0x04EC7158
    public static UnityEngine.RaycastHit[] BoxCastAll(UnityEngine.Vector3 center, UnityEngine.Vector3 halfExtents, UnityEngine.Vector3 direction, UnityEngine.Quaternion orientation, float maxDistance);
    // 0x060001F3  slot 65535  RVA 0x04EC7184
    public static UnityEngine.RaycastHit[] BoxCastAll(UnityEngine.Vector3 center, UnityEngine.Vector3 halfExtents, UnityEngine.Vector3 direction, UnityEngine.Quaternion orientation);
    // 0x060001F4  slot 65535  RVA 0x04EC71C8
    public static UnityEngine.RaycastHit[] BoxCastAll(UnityEngine.Vector3 center, UnityEngine.Vector3 halfExtents, UnityEngine.Vector3 direction);
    // 0x060001F5  slot 65535  RVA 0x04EC726C
    public static int OverlapCapsuleNonAlloc(UnityEngine.Vector3 point0, UnityEngine.Vector3 point1, float radius, UnityEngine.Collider[] results, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x060001F6  slot 65535  RVA 0x04EC7338
    public static int OverlapCapsuleNonAlloc(UnityEngine.Vector3 point0, UnityEngine.Vector3 point1, float radius, UnityEngine.Collider[] results, int layerMask);
    // 0x060001F7  slot 65535  RVA 0x04EC7340
    public static int OverlapCapsuleNonAlloc(UnityEngine.Vector3 point0, UnityEngine.Vector3 point1, float radius, UnityEngine.Collider[] results);
    // 0x060001F8  slot 65535  RVA 0x04EC734C
    private static void Internal_RebuildBroadphaseRegions(UnityEngine.Bounds bounds, int subdivisions);
    // 0x060001F9  slot 65535  RVA 0x04EC73EC
    public static void RebuildBroadphaseRegions(UnityEngine.Bounds worldBounds, int subdivisions);
    // 0x060001FA  slot 65535  RVA 0x04EC74FC
    public static void BakeMesh(int meshID, bool convex);
    // 0x060001FB  slot 65535  RVA 0x04EC754C
    public void .ctor();
    // 0x060001FC  slot 65535  RVA 0x04EC1668
    private static void get_gravity_Injected(UnityEngine.Vector3 ret);
    // 0x060001FD  slot 65535  RVA 0x04EC16F8
    private static void set_gravity_Injected(UnityEngine.Vector3 value);
    // 0x060001FE  slot 65535  RVA 0x04EC1DAC
    private static void get_defaultPhysicsScene_Injected(UnityEngine.PhysicsScene ret);
    // 0x060001FF  slot 65535  RVA 0x04EC3C58
    private static UnityEngine.RaycastHit[] Internal_RaycastAll_Injected(UnityEngine.PhysicsScene physicsScene, UnityEngine.Ray ray, float maxDistance, int mask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x06000200  slot 65535  RVA 0x04EC4878
    private static UnityEngine.RaycastHit[] Query_CapsuleCastAll_Injected(UnityEngine.PhysicsScene physicsScene, UnityEngine.Vector3 p0, UnityEngine.Vector3 p1, float radius, UnityEngine.Vector3 direction, float maxDistance, int mask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x06000201  slot 65535  RVA 0x04EC4B74
    private static UnityEngine.RaycastHit[] Query_SphereCastAll_Injected(UnityEngine.PhysicsScene physicsScene, UnityEngine.Vector3 origin, float radius, UnityEngine.Vector3 direction, float maxDistance, int mask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x06000202  slot 65535  RVA 0x04EC4F20
    private static UnityEngine.Collider[] OverlapCapsule_Internal_Injected(UnityEngine.PhysicsScene physicsScene, UnityEngine.Vector3 point0, UnityEngine.Vector3 point1, float radius, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x06000203  slot 65535  RVA 0x04EC50F8
    private static UnityEngine.Collider[] OverlapSphere_Internal_Injected(UnityEngine.PhysicsScene physicsScene, UnityEngine.Vector3 position, float radius, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x06000204  slot 65535  RVA 0x04EC5274
    private static void Simulate_Internal_Injected(UnityEngine.PhysicsScene physicsScene, float step);
    // 0x06000205  slot 65535  RVA 0x04EC5628
    private static bool Query_ComputePenetration_Injected(UnityEngine.Collider colliderA, UnityEngine.Vector3 positionA, UnityEngine.Quaternion rotationA, UnityEngine.Collider colliderB, UnityEngine.Vector3 positionB, UnityEngine.Quaternion rotationB, UnityEngine.Vector3 direction, float distance);
    // 0x06000206  slot 65535  RVA 0x04EC5808
    private static void Query_ClosestPoint_Injected(UnityEngine.Collider collider, UnityEngine.Vector3 position, UnityEngine.Quaternion rotation, UnityEngine.Vector3 point, UnityEngine.Vector3 ret);
    // 0x06000207  slot 65535  RVA 0x04EC5A64
    private static void get_clothGravity_Injected(UnityEngine.Vector3 ret);
    // 0x06000208  slot 65535  RVA 0x04EC5AF4
    private static void set_clothGravity_Injected(UnityEngine.Vector3 value);
    // 0x06000209  slot 65535  RVA 0x04EC5C78
    private static bool CheckSphere_Internal_Injected(UnityEngine.PhysicsScene physicsScene, UnityEngine.Vector3 position, float radius, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x0600020A  slot 65535  RVA 0x04EC6394
    private static bool CheckCapsule_Internal_Injected(UnityEngine.PhysicsScene physicsScene, UnityEngine.Vector3 start, UnityEngine.Vector3 end, float radius, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x0600020B  slot 65535  RVA 0x04EC657C
    private static bool CheckBox_Internal_Injected(UnityEngine.PhysicsScene physicsScene, UnityEngine.Vector3 center, UnityEngine.Vector3 halfExtents, UnityEngine.Quaternion orientation, int layermask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x0600020C  slot 65535  RVA 0x04EC67F8
    private static UnityEngine.Collider[] OverlapBox_Internal_Injected(UnityEngine.PhysicsScene physicsScene, UnityEngine.Vector3 center, UnityEngine.Vector3 halfExtents, UnityEngine.Quaternion orientation, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x0600020D  slot 65535  RVA 0x04EC6F3C
    private static UnityEngine.RaycastHit[] Internal_BoxCastAll_Injected(UnityEngine.PhysicsScene physicsScene, UnityEngine.Vector3 center, UnityEngine.Vector3 halfExtents, UnityEngine.Vector3 direction, UnityEngine.Quaternion orientation, float maxDistance, int layerMask, UnityEngine.QueryTriggerInteraction queryTriggerInteraction);
    // 0x0600020E  slot 65535  RVA 0x04EC739C
    private static void Internal_RebuildBroadphaseRegions_Injected(UnityEngine.Bounds bounds, int subdivisions);
    // 0x1700005D
    public T minPenetrationForPenalty { get; set; }
    // 0x1700005E
    public T gravity { get; set; }
    // 0x1700005F
    public T PvdState { get; set; }
    // 0x17000060
    public T defaultContactOffset { get; set; }
    // 0x17000061
    public T sleepThreshold { get; set; }
    // 0x17000062
    public T queriesHitTriggers { get; set; }
    // 0x17000063
    public TProcessor queriesHitBackfaces { get; set; }
    // 0x17000064
    public FieldType bounceThreshold { get; set; }
    // 0x17000065
    public ReturnType defaultMaxDepenetrationVelocity { get; set; }
    // 0x17000066
    public FieldType defaultSolverIterations { get; set; }
    // 0x17000067
    public FieldType defaultSolverVelocityIterations { get; set; }
    // 0x17000068
    public ReturnType bounceTreshold { get; set; }
    // 0x17000069
    public ReturnType sleepVelocity { get; set; }
    // 0x1700006A
    public T sleepAngularVelocity { get; set; }
    // 0x1700006B
    public FieldType maxAngularVelocity { get; set; }
    // 0x1700006C
    public FieldType solverIterationCount { get; set; }
    // 0x1700006D
    public T solverVelocityIterationCount { get; set; }
    // 0x1700006E
    public T penetrationPenaltyForce { get; set; }
    // 0x1700006F
    public T defaultMaxAngularSpeed { get; set; }
    // 0x17000070
    public T defaultPhysicsScene { get; set; }
    // 0x17000071
    public T autoSimulation { get; set; }
    // 0x17000072
    public T autoSyncTransforms { get; set; }
    // 0x17000073
    public T reuseCollisionCallbacks { get; set; }
    // 0x17000074
    public ObjectT interCollisionDistance { get; set; }
    // 0x17000075
    public TEnum interCollisionStiffness { get; set; }
    // 0x17000076
    public T1 interCollisionSettingsToggle { get; set; }
    // 0x17000077
    public TId clothGravity { get; set; }
  }
}