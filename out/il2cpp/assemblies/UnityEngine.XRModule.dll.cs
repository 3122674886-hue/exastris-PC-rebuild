// UnityEngine.XRModule.dll (29 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace Microsoft.CodeAnalysis
{
  // token 0x02000002
  internal sealed class EmbeddedAttribute : System.Attribute
  {
    // 0x06000001  slot 65535  RVA 0x04F25C40
    public void .ctor();
  }
}

namespace System.Runtime.CompilerServices
{
  // token 0x02000003
  internal sealed class IsReadOnlyAttribute : System.Attribute
  {
    // 0x06000002  slot 65535  RVA 0x04F26494
    public void .ctor();
  }
}

  // token 0x02000005
  private sealed enum TrackingStateEventType
  {
    // 0x04000005
    int value__;
    // 0x04000006
    TrackingStateEventType NodeAdded;
    // 0x04000007
    TrackingStateEventType NodeRemoved;
    // 0x04000008
    TrackingStateEventType TrackingAcquired;
    // 0x04000009
    TrackingStateEventType TrackingLost;
  }

namespace UnityEngine.XR
{
  // token 0x02000004
  public sealed interface InputTracking
  {
    // 0x04000001
    System.Action<UnityEngine.XR.XRNodeState> trackingAcquired;
    // 0x04000002
    System.Action<UnityEngine.XR.XRNodeState> trackingLost;
    // 0x04000003
    System.Action<UnityEngine.XR.XRNodeState> nodeAdded;
    // 0x04000004
    System.Action<UnityEngine.XR.XRNodeState> nodeRemoved;
    // 0x06000003  slot 65535  RVA 0x04F261DC
    private static void InvokeTrackingEvent(TrackingStateEventType eventType, UnityEngine.XR.XRNode nodeType, long uniqueID, bool tracked);
    // 0x06000004  slot 65535  RVA 0x04F2642C
    private static void .cctor();
  }
}

namespace UnityEngine.XR
{
  // token 0x02000006
  public sealed enum XRNode
  {
    // 0x0400000A
    int value__;
    // 0x0400000B
    UnityEngine.XR.XRNode LeftEye;
    // 0x0400000C
    UnityEngine.XR.XRNode RightEye;
    // 0x0400000D
    UnityEngine.XR.XRNode CenterEye;
    // 0x0400000E
    UnityEngine.XR.XRNode Head;
    // 0x0400000F
    UnityEngine.XR.XRNode LeftHand;
    // 0x04000010
    UnityEngine.XR.XRNode RightHand;
    // 0x04000011
    UnityEngine.XR.XRNode GameController;
    // 0x04000012
    UnityEngine.XR.XRNode TrackingReference;
    // 0x04000013
    UnityEngine.XR.XRNode HardwareTracker;
  }
}

namespace UnityEngine.XR
{
  // token 0x02000007
  internal sealed enum AvailableTrackingData
  {
    // 0x04000014
    int value__;
    // 0x04000015
    UnityEngine.XR.AvailableTrackingData None;
    // 0x04000016
    UnityEngine.XR.AvailableTrackingData PositionAvailable;
    // 0x04000017
    UnityEngine.XR.AvailableTrackingData RotationAvailable;
    // 0x04000018
    UnityEngine.XR.AvailableTrackingData VelocityAvailable;
    // 0x04000019
    UnityEngine.XR.AvailableTrackingData AngularVelocityAvailable;
    // 0x0400001A
    UnityEngine.XR.AvailableTrackingData AccelerationAvailable;
    // 0x0400001B
    UnityEngine.XR.AvailableTrackingData AngularAccelerationAvailable;
  }
}

namespace UnityEngine.XR
{
  // token 0x02000008
  public sealed struct XRNodeState
  {
    // 0x0400001C
    UnityEngine.XR.XRNode m_Type;
    // 0x0400001D
    UnityEngine.XR.AvailableTrackingData m_AvailableFields;
    // 0x0400001E
    UnityEngine.Vector3 m_Position;
    // 0x0400001F
    UnityEngine.Quaternion m_Rotation;
    // 0x04000020
    UnityEngine.Vector3 m_Velocity;
    // 0x04000021
    UnityEngine.Vector3 m_AngularVelocity;
    // 0x04000022
    UnityEngine.Vector3 m_Acceleration;
    // 0x04000023
    UnityEngine.Vector3 m_AngularAcceleration;
    // 0x04000024
    int m_Tracked;
    // 0x04000025
    ulong m_UniqueID;
    // 0x06000005  slot 65535  RVA 0x04F26410
    public void set_uniqueID(ulong value);
    // 0x06000006  slot 65535  RVA 0x04F26418
    public void set_nodeType(UnityEngine.XR.XRNode value);
    // 0x06000007  slot 65535  RVA 0x04F26420
    public void set_tracked(bool value);
    // 0x17000001
    public void uniqueID { get; set; }
    // 0x17000002
    public void nodeType { get; set; }
    // 0x17000003
    public void tracked { get; set; }
  }
}

namespace UnityEngine.XR
{
  // token 0x02000009
  internal sealed enum InputFeatureType
  {
    // 0x04000026
    uint value__;
    // 0x04000027
    UnityEngine.XR.InputFeatureType Custom;
    // 0x04000028
    UnityEngine.XR.InputFeatureType Binary;
    // 0x04000029
    UnityEngine.XR.InputFeatureType DiscreteStates;
    // 0x0400002A
    UnityEngine.XR.InputFeatureType Axis1D;
    // 0x0400002B
    UnityEngine.XR.InputFeatureType Axis2D;
    // 0x0400002C
    UnityEngine.XR.InputFeatureType Axis3D;
    // 0x0400002D
    UnityEngine.XR.InputFeatureType Rotation;
    // 0x0400002E
    UnityEngine.XR.InputFeatureType Hand;
    // 0x0400002F
    UnityEngine.XR.InputFeatureType Bone;
    // 0x04000030
    UnityEngine.XR.InputFeatureType Eyes;
    // 0x04000031
    UnityEngine.XR.InputFeatureType kUnityXRInputFeatureTypeInvalid;
  }
}

namespace UnityEngine.XR
{
  // token 0x0200000A
  internal sealed enum ConnectionChangeType
  {
    // 0x04000032
    uint value__;
    // 0x04000033
    UnityEngine.XR.ConnectionChangeType Connected;
    // 0x04000034
    UnityEngine.XR.ConnectionChangeType Disconnected;
    // 0x04000035
    UnityEngine.XR.ConnectionChangeType ConfigChange;
  }
}

namespace UnityEngine.XR
{
  // token 0x0200000B
  public sealed struct InputFeatureUsage
  {
    // 0x04000036
    string m_Name;
    // 0x04000037
    UnityEngine.XR.InputFeatureType m_InternalType;
    // 0x06000008  slot 65535  RVA 0x04F26098
    public string get_name();
    // 0x06000009  slot 65535  RVA 0x04F260A0
    internal UnityEngine.XR.InputFeatureType get_internalType();
    // 0x0600000A  slot 0  RVA 0x04F260A8
    public virtual bool Equals(object obj);
    // 0x0600000B  slot 4  RVA 0x04F2613C
    public virtual sealed bool Equals(UnityEngine.XR.InputFeatureUsage other);
    // 0x0600000C  slot 2  RVA 0x04F26180
    public virtual int GetHashCode();
    // 0x17000004
    public T name { get; set; }
    // 0x17000005
    public T internalType { get; set; }
  }
}

namespace UnityEngine.XR
{
  // token 0x0200000C
  public sealed struct InputDevice
  {
    // 0x04000038
    ulong m_DeviceId;
    // 0x04000039
    bool m_Initialized;
    // 0x0600000D  slot 65535  RVA 0x04F25E90
    internal void .ctor(ulong deviceId);
    // 0x0600000E  slot 65535  RVA 0x04F25EA0
    private ulong get_deviceId();
    // 0x0600000F  slot 0  RVA 0x04F25EB8
    public virtual bool Equals(object obj);
    // 0x06000010  slot 4  RVA 0x04F25F58
    public virtual sealed bool Equals(UnityEngine.XR.InputDevice other);
    // 0x06000011  slot 2  RVA 0x04F25F80
    public virtual int GetHashCode();
    // 0x17000006
    public T deviceId { get; set; }
  }
}

namespace UnityEngine.XR
{
  // token 0x0200000D
  public sealed struct Hand
  {
    // 0x0400003A
    ulong m_DeviceId;
    // 0x0400003B
    uint m_FeatureIndex;
    // 0x06000012  slot 65535  RVA 0x04F25D64
    internal ulong get_deviceId();
    // 0x06000013  slot 65535  RVA 0x04F25D6C
    internal uint get_featureIndex();
    // 0x06000014  slot 0  RVA 0x04F25D74
    public virtual bool Equals(object obj);
    // 0x06000015  slot 4  RVA 0x04F25E08
    public virtual sealed bool Equals(UnityEngine.XR.Hand other);
    // 0x06000016  slot 2  RVA 0x04F25E2C
    public virtual int GetHashCode();
    // 0x17000007
    public T deviceId { get; set; }
    // 0x17000008
    public T featureIndex { get; set; }
  }
}

namespace UnityEngine.XR
{
  // token 0x0200000E
  public sealed struct Eyes
  {
    // 0x0400003C
    ulong m_DeviceId;
    // 0x0400003D
    uint m_FeatureIndex;
    // 0x06000017  slot 65535  RVA 0x04F25C48
    internal ulong get_deviceId();
    // 0x06000018  slot 65535  RVA 0x04F25C50
    internal uint get_featureIndex();
    // 0x06000019  slot 0  RVA 0x04F25C58
    public virtual bool Equals(object obj);
    // 0x0600001A  slot 4  RVA 0x04F25CEC
    public virtual sealed bool Equals(UnityEngine.XR.Eyes other);
    // 0x0600001B  slot 2  RVA 0x04F25D10
    public virtual int GetHashCode();
    // 0x17000009
    public T deviceId { get; set; }
    // 0x1700000A
    public T featureIndex { get; set; }
  }
}

namespace UnityEngine.XR
{
  // token 0x0200000F
  public sealed struct Bone
  {
    // 0x0400003E
    ulong m_DeviceId;
    // 0x0400003F
    uint m_FeatureIndex;
    // 0x0600001C  slot 65535  RVA 0x04F25B24
    internal ulong get_deviceId();
    // 0x0600001D  slot 65535  RVA 0x04F25B2C
    internal uint get_featureIndex();
    // 0x0600001E  slot 0  RVA 0x04F25B34
    public virtual bool Equals(object obj);
    // 0x0600001F  slot 4  RVA 0x04F25BC8
    public virtual sealed bool Equals(UnityEngine.XR.Bone other);
    // 0x06000020  slot 2  RVA 0x04F25BEC
    public virtual int GetHashCode();
    // 0x1700000B
    public T deviceId { get; set; }
    // 0x1700000C
    public T featureIndex { get; set; }
  }
}

namespace UnityEngine.XR
{
  // token 0x02000010
  public class InputDevices
  {
    // 0x04000040
    System.Action<UnityEngine.XR.InputDevice> deviceConnected;
    // 0x04000041
    System.Action<UnityEngine.XR.InputDevice> deviceDisconnected;
    // 0x04000042
    System.Action<UnityEngine.XR.InputDevice> deviceConfigChanged;
    // 0x06000021  slot 65535  RVA 0x04F25FC0
    private static void InvokeConnectionEvent(ulong deviceId, UnityEngine.XR.ConnectionChangeType change);
  }
}

  // token 0x02000012
  public sealed struct XRRenderPass
  {
    // 0x04000044
    System.IntPtr displaySubsystemInstance;
    // 0x04000045
    int renderPassIndex;
    // 0x04000046
    UnityEngine.Rendering.RenderTargetIdentifier renderTarget;
    // 0x04000047
    UnityEngine.RenderTextureDescriptor renderTargetDesc;
    // 0x04000048
    bool hasMotionVectorPass;
    // 0x04000049
    UnityEngine.Rendering.RenderTargetIdentifier motionVectorRenderTarget;
    // 0x0400004A
    UnityEngine.RenderTextureDescriptor motionVectorRenderTargetDesc;
    // 0x0400004B
    bool shouldFillOutDepth;
    // 0x0400004C
    int cullingPassIndex;
  }

  // token 0x02000013
  public sealed struct XRMirrorViewBlitDesc
  {
    // 0x0400004D
    System.IntPtr displaySubsystemInstance;
    // 0x0400004E
    bool nativeBlitAvailable;
    // 0x0400004F
    bool nativeBlitInvalidStates;
    // 0x04000050
    int blitParamsCount;
  }

namespace UnityEngine.XR
{
  // token 0x02000011
  public class XRDisplaySubsystem : UnityEngine.IntegratedSubsystem<UnityEngine.XR.XRDisplaySubsystemDescriptor>
  {
    // 0x04000043
    System.Action<bool> displayFocusChanged;
    // 0x06000022  slot 65535  RVA 0x04F269AC
    private void InvokeDisplayFocusChanged(bool focus);
    // 0x06000023  slot 65535  RVA 0x04F26A1C
    public void .ctor();
  }
}

namespace UnityEngine.XR
{
  // token 0x02000014
  public class XRDisplaySubsystemDescriptor : UnityEngine.IntegratedSubsystemDescriptor<UnityEngine.XR.XRDisplaySubsystem>
  {
    // 0x06000024  slot 65535  RVA 0x04F26A68
    public void .ctor();
  }
}

namespace UnityEngine.XR
{
  // token 0x02000015
  public class XRInputSubsystem : UnityEngine.IntegratedSubsystem<UnityEngine.XR.XRInputSubsystemDescriptor>
  {
    // 0x04000051
    System.Action<UnityEngine.XR.XRInputSubsystem> trackingOriginUpdated;
    // 0x04000052
    System.Action<UnityEngine.XR.XRInputSubsystem> boundaryChanged;
    // 0x06000025  slot 65535  RVA 0x04F26AB4
    private static void InvokeTrackingOriginUpdatedEvent(System.IntPtr internalPtr);
    // 0x06000026  slot 65535  RVA 0x04F26B90
    private static void InvokeBoundaryChangedEvent(System.IntPtr internalPtr);
    // 0x06000027  slot 65535  RVA 0x04F26C6C
    public void .ctor();
  }
}

namespace UnityEngine.XR
{
  // token 0x02000016
  public class XRInputSubsystemDescriptor : UnityEngine.IntegratedSubsystemDescriptor<UnityEngine.XR.XRInputSubsystem>
  {
    // 0x06000028  slot 65535  RVA 0x04F26CB8
    public void .ctor();
  }
}

namespace UnityEngine.XR
{
  // token 0x02000017
  public sealed struct MeshId
  {
    // 0x04000053
    UnityEngine.XR.MeshId s_InvalidId;
    // 0x04000054
    ulong m_SubId1;
    // 0x04000055
    ulong m_SubId2;
    // 0x06000029  slot 3  RVA 0x04F26834
    public virtual string ToString();
    // 0x0600002A  slot 2  RVA 0x04F267FC
    public virtual int GetHashCode();
    // 0x0600002B  slot 0  RVA 0x04F268CC
    public virtual bool Equals(object obj);
    // 0x0600002C  slot 4  RVA 0x04F266FC
    public virtual sealed bool Equals(UnityEngine.XR.MeshId other);
    // 0x0600002D  slot 65535  RVA 0x04F26960
    private static void .cctor();
  }
}

namespace UnityEngine.XR
{
  // token 0x02000018
  public sealed enum MeshGenerationStatus
  {
    // 0x04000056
    int value__;
    // 0x04000057
    UnityEngine.XR.MeshGenerationStatus Success;
    // 0x04000058
    UnityEngine.XR.MeshGenerationStatus InvalidMeshId;
    // 0x04000059
    UnityEngine.XR.MeshGenerationStatus GenerationAlreadyInProgress;
    // 0x0400005A
    UnityEngine.XR.MeshGenerationStatus Canceled;
    // 0x0400005B
    UnityEngine.XR.MeshGenerationStatus UnknownError;
  }
}

namespace UnityEngine.XR
{
  // token 0x02000019
  internal sealed interface HashCodeHelper
  {
    // 0x0600002E  slot 65535  RVA 0x04F25E80
    public static int Combine(int hash1, int hash2);
  }
}

namespace UnityEngine.XR
{
  // token 0x0200001A
  public sealed struct MeshGenerationResult
  {
    // 0x0400005C
    UnityEngine.XR.MeshId <MeshId>k__BackingField;
    // 0x0400005D
    UnityEngine.Mesh <Mesh>k__BackingField;
    // 0x0400005E
    UnityEngine.MeshCollider <MeshCollider>k__BackingField;
    // 0x0400005F
    UnityEngine.XR.MeshGenerationStatus <Status>k__BackingField;
    // 0x04000060
    UnityEngine.XR.MeshVertexAttributes <Attributes>k__BackingField;
    // 0x0600002F  slot 65535  RVA 0x04F2649C
    public UnityEngine.XR.MeshId get_MeshId();
    // 0x06000030  slot 65535  RVA 0x04F264A8
    public UnityEngine.Mesh get_Mesh();
    // 0x06000031  slot 65535  RVA 0x04F264B0
    public UnityEngine.MeshCollider get_MeshCollider();
    // 0x06000032  slot 65535  RVA 0x04F264B8
    public UnityEngine.XR.MeshGenerationStatus get_Status();
    // 0x06000033  slot 65535  RVA 0x04F264C0
    public UnityEngine.XR.MeshVertexAttributes get_Attributes();
    // 0x06000034  slot 0  RVA 0x04F264C8
    public virtual bool Equals(object obj);
    // 0x06000035  slot 4  RVA 0x04F26564
    public virtual sealed bool Equals(UnityEngine.XR.MeshGenerationResult other);
    // 0x06000036  slot 2  RVA 0x04F26720
    public virtual int GetHashCode();
    // 0x1700000D
    public T MeshId { get; set; }
    // 0x1700000E
    public T Mesh { get; set; }
    // 0x1700000F
    public T MeshCollider { get; set; }
    // 0x17000010
    public T Status { get; set; }
    // 0x17000011
    public T Attributes { get; set; }
  }
}

namespace UnityEngine.XR
{
  // token 0x0200001B
  public sealed enum MeshVertexAttributes
  {
    // 0x04000061
    int value__;
    // 0x04000062
    UnityEngine.XR.MeshVertexAttributes None;
    // 0x04000063
    UnityEngine.XR.MeshVertexAttributes Normals;
    // 0x04000064
    UnityEngine.XR.MeshVertexAttributes Tangents;
    // 0x04000065
    UnityEngine.XR.MeshVertexAttributes UVs;
    // 0x04000066
    UnityEngine.XR.MeshVertexAttributes Colors;
  }
}

namespace UnityEngine.XR
{
  // token 0x0200001C
  public class XRMeshSubsystem : UnityEngine.IntegratedSubsystem<UnityEngine.XR.XRMeshSubsystemDescriptor>
  {
    // 0x06000037  slot 65535  RVA 0x04F26D04
    private void InvokeMeshReadyDelegate(UnityEngine.XR.MeshGenerationResult result, System.Action<UnityEngine.XR.MeshGenerationResult> onMeshGenerationComplete);
    // 0x06000038  slot 65535  RVA 0x04F26D8C
    public void .ctor();
  }
}

namespace UnityEngine.XR
{
  // token 0x0200001D
  public class XRMeshSubsystemDescriptor : UnityEngine.IntegratedSubsystemDescriptor<UnityEngine.XR.XRMeshSubsystem>
  {
    // 0x06000039  slot 65535  RVA 0x04F26DD8
    public void .ctor();
  }
}