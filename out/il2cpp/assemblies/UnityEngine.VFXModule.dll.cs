// UnityEngine.VFXModule.dll (10 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace UnityEngine.VFX
{
  // token 0x02000002
  public sealed class VFXEventAttribute
  {
    // 0x04000001
    System.IntPtr m_Ptr;
    // 0x04000002
    bool m_Owner;
    // 0x04000003
    UnityEngine.VFX.VisualEffectAsset m_VfxAsset;
    // 0x06000001  slot 65535  RVA 0x04F46BA4
    private void .ctor(System.IntPtr ptr, bool owner, UnityEngine.VFX.VisualEffectAsset vfxAsset);
    // 0x06000002  slot 65535  RVA 0x04F46BEC
    internal static System.IntPtr Internal_Create();
    // 0x06000003  slot 65535  RVA 0x04F46C20
    internal static UnityEngine.VFX.VFXEventAttribute Internal_InstanciateVFXEventAttribute(UnityEngine.VFX.VisualEffectAsset vfxAsset);
    // 0x06000004  slot 65535  RVA 0x04F46CF4
    internal void Internal_InitFromAsset(UnityEngine.VFX.VisualEffectAsset vfxAsset);
    // 0x06000005  slot 65535  RVA 0x04F46D44
    private void Release();
    // 0x06000006  slot 1  RVA 0x04F46E18
    protected virtual void Finalize();
    // 0x06000007  slot 4  RVA 0x04F46E80
    public virtual sealed void Dispose();
    // 0x06000008  slot 65535  RVA 0x04F46DD8
    internal static void Internal_Destroy(System.IntPtr ptr);
  }
}

namespace UnityEngine.VFX
{
  // token 0x02000003
  public class VFXExpressionValues
  {
    // 0x04000004
    System.IntPtr m_Ptr;
    // 0x06000009  slot 65535  RVA 0x04F46EEC
    private void .ctor();
    // 0x0600000A  slot 65535  RVA 0x04F46EF4
    internal static UnityEngine.VFX.VFXExpressionValues CreateExpressionValuesWrapper(System.IntPtr ptr);
  }
}

namespace UnityEngine.VFX
{
  // token 0x02000004
  public sealed interface VFXManager
  {
  }
}

namespace UnityEngine.VFX
{
  // token 0x02000005
  public interface VFXSpawnerCallbacks : UnityEngine.ScriptableObject
  {
    // 0x0600000B  slot 4  no body
    public virtual void OnPlay(UnityEngine.VFX.VFXSpawnerState state, UnityEngine.VFX.VFXExpressionValues vfxValues, UnityEngine.VFX.VisualEffect vfxComponent);
    // 0x0600000C  slot 5  no body
    public virtual void OnUpdate(UnityEngine.VFX.VFXSpawnerState state, UnityEngine.VFX.VFXExpressionValues vfxValues, UnityEngine.VFX.VisualEffect vfxComponent);
    // 0x0600000D  slot 6  no body
    public virtual void OnStop(UnityEngine.VFX.VFXSpawnerState state, UnityEngine.VFX.VFXExpressionValues vfxValues, UnityEngine.VFX.VisualEffect vfxComponent);
    // 0x0600000E  slot 65535  RVA 0x04F46F68
    protected void .ctor();
  }
}

namespace UnityEngine.VFX
{
  // token 0x02000006
  public sealed class VFXSpawnerState
  {
    // 0x04000005
    System.IntPtr m_Ptr;
    // 0x04000006
    bool m_Owner;
    // 0x0600000F  slot 65535  RVA 0x04F46F70
    internal void .ctor(System.IntPtr ptr, bool owner);
    // 0x06000010  slot 65535  RVA 0x04F46FB0
    internal static UnityEngine.VFX.VFXSpawnerState CreateSpawnerStateWrapper();
    // 0x06000011  slot 65535  RVA 0x04F4701C
    internal void SetWrapValue(System.IntPtr ptr);
    // 0x06000012  slot 65535  RVA 0x04F47080
    private void Release();
    // 0x06000013  slot 1  RVA 0x04F47150
    protected virtual void Finalize();
    // 0x06000014  slot 4  RVA 0x04F471B8
    public virtual sealed void Dispose();
    // 0x06000015  slot 65535  RVA 0x04F47110
    private static void Internal_Destroy(System.IntPtr ptr);
  }
}

namespace UnityEngine.VFX
{
  // token 0x02000007
  public interface VisualEffectObject
  {
    // 0x06000016  slot 65535  RVA 0x04F473FC
    protected void .ctor();
  }
}

namespace UnityEngine.VFX
{
  // token 0x02000008
  public class VisualEffectAsset : UnityEngine.VFX.VisualEffectObject
  {
    // 0x04000007
    int PlayEventID;
    // 0x04000008
    int StopEventID;
    // 0x06000017  slot 65535  RVA 0x04F473F8
    public void .ctor();
    // 0x06000018  slot 65535  RVA 0x04F47460
    private static void .cctor();
  }
}

namespace UnityEngine.VFX
{
  // token 0x02000009
  public sealed struct VFXOutputEventArgs
  {
    // 0x04000009
    int <nameId>k__BackingField;
    // 0x0400000A
    UnityEngine.VFX.VFXEventAttribute <eventAttribute>k__BackingField;
    // 0x06000019  slot 65535  RVA 0x04F46F5C
    public void .ctor(int nameId, UnityEngine.VFX.VFXEventAttribute eventAttribute);
  }
}

namespace UnityEngine.VFX
{
  // token 0x0200000A
  public class VisualEffect : UnityEngine.Behaviour
  {
    // 0x0400000B
    UnityEngine.VFX.VFXEventAttribute m_cachedEventAttribute;
    // 0x0400000C
    System.Action<UnityEngine.VFX.VFXOutputEventArgs> outputEventReceived;
    // 0x0600001A  slot 65535  RVA 0x04F47224
    public UnityEngine.VFX.VisualEffectAsset get_visualEffectAsset();
    // 0x0600001B  slot 65535  RVA 0x04F47264
    public UnityEngine.VFX.VFXEventAttribute CreateVFXEventAttribute();
    // 0x0600001C  slot 65535  RVA 0x04F47344
    private static UnityEngine.VFX.VFXEventAttribute InvokeGetCachedEventAttributeForOutputEvent_Internal(UnityEngine.VFX.VisualEffect source);
    // 0x0600001D  slot 65535  RVA 0x04F4738C
    private static void InvokeOutputEventReceived_Internal(UnityEngine.VFX.VisualEffect source, int eventNameId);
    // 0x17000001
    public T visualEffectAsset { get; set; }
  }
}