// UnityEngine.SubsystemsModule.dll (14 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace UnityEngine
{
  // token 0x02000002
  public interface ISubsystemDescriptor
  {
    // 0x06000001  slot 0  no body
    public virtual string get_id();
    // 0x17000001
    public T id { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000003
  public class IntegratedSubsystem
  {
    // 0x04000001
    System.IntPtr m_Ptr;
    // 0x04000002
    UnityEngine.ISubsystemDescriptor m_SubsystemDescriptor;
    // 0x06000002  slot 65535  RVA 0x04F3F224
    internal void SetHandle(UnityEngine.IntegratedSubsystem subsystem);
    // 0x06000003  slot 65535  RVA 0x04F3F274
    public void .ctor();
  }
}

namespace UnityEngine
{
  // token 0x02000004
  public class IntegratedSubsystem`1 : UnityEngine.IntegratedSubsystem
  {
    // 0x06000004  slot 65535  no body
    public void .ctor();
  }
}

namespace UnityEngine
{
  // token 0x02000005
  public interface IntegratedSubsystemDescriptor
  {
    // 0x04000003
    System.IntPtr m_Ptr;
    // 0x06000005  slot 4  RVA 0x04F3F27C
    public virtual sealed string get_id();
    // 0x06000006  slot 65535  RVA 0x04F3F2FC
    protected void .ctor();
    // 0x17000002
    public T id { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000006
  public class IntegratedSubsystemDescriptor`1 : UnityEngine.IntegratedSubsystemDescriptor
  {
    // 0x06000007  slot 65535  no body
    public void .ctor();
  }
}

namespace UnityEngine
{
  // token 0x02000007
  internal sealed interface SubsystemDescriptorBindings
  {
    // 0x06000008  slot 65535  RVA 0x04F3F2BC
    public static string GetId(System.IntPtr descriptorPtr);
  }
}

namespace UnityEngine
{
  // token 0x02000008
  public interface Subsystem
  {
    // 0x06000009  slot 65535  RVA 0x04F3F3E8
    protected void .ctor();
  }
}

namespace UnityEngine
{
  // token 0x02000009
  public interface SubsystemDescriptor
  {
    // 0x04000004
    string <id>k__BackingField;
    // 0x0600000A  slot 4  RVA 0x04F3F3F0
    public virtual sealed string get_id();
    // 0x0600000B  slot 65535  RVA 0x04F3F3F8
    protected void .ctor();
    // 0x17000003
    public T id { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x0200000A
  internal sealed interface Internal_SubsystemDescriptors
  {
    // 0x0600000C  slot 65535  RVA 0x04F3F304
    internal static void Internal_AddDescriptor(UnityEngine.SubsystemDescriptor descriptor);
  }
}

namespace UnityEngine
{
  // token 0x0200000B
  public sealed interface SubsystemManager
  {
    // 0x04000005
    System.Action beforeReloadSubsystems;
    // 0x04000006
    System.Action afterReloadSubsystems;
    // 0x04000007
    System.Collections.Generic.List<UnityEngine.IntegratedSubsystem> s_IntegratedSubsystems;
    // 0x04000008
    System.Collections.Generic.List<UnityEngine.SubsystemsImplementation.SubsystemWithProvider> s_StandaloneSubsystems;
    // 0x04000009
    System.Collections.Generic.List<UnityEngine.Subsystem> s_DeprecatedSubsystems;
    // 0x0400000A
    System.Action reloadSubsytemsStarted;
    // 0x0400000B
    System.Action reloadSubsytemsCompleted;
    // 0x0600000D  slot 65535  RVA 0x04F3F798
    private static void ReloadSubsystemsStarted();
    // 0x0600000E  slot 65535  RVA 0x04F3F894
    private static void ReloadSubsystemsCompleted();
    // 0x0600000F  slot 65535  RVA 0x04F3F990
    private static void InitializeIntegratedSubsystem(System.IntPtr ptr, UnityEngine.IntegratedSubsystem subsystem);
    // 0x06000010  slot 65535  RVA 0x04F3FA5C
    private static void ClearSubsystems();
    // 0x06000011  slot 65535  RVA 0x04F3FC44
    private static void StaticConstructScriptingClassMap();
    // 0x06000012  slot 65535  RVA 0x04F3FC78
    private static void .cctor();
    // 0x06000013  slot 65535  RVA 0x04F3FDAC
    internal static UnityEngine.IntegratedSubsystem GetIntegratedSubsystemByPtr(System.IntPtr ptr);
  }
}

namespace UnityEngine.SubsystemsImplementation
{
  // token 0x0200000C
  public sealed interface SubsystemDescriptorStore
  {
    // 0x0400000C
    System.Collections.Generic.List<UnityEngine.IntegratedSubsystemDescriptor> s_IntegratedDescriptors;
    // 0x0400000D
    System.Collections.Generic.List<UnityEngine.SubsystemsImplementation.SubsystemDescriptorWithProvider> s_StandaloneDescriptors;
    // 0x0400000E
    System.Collections.Generic.List<UnityEngine.SubsystemDescriptor> s_DeprecatedDescriptors;
    // 0x06000014  slot 65535  RVA 0x04F3F400
    internal static void InitializeManagedDescriptor(System.IntPtr ptr, UnityEngine.IntegratedSubsystemDescriptor desc);
    // 0x06000015  slot 65535  RVA 0x04F3F4A0
    internal static void ClearManagedDescriptors();
    // 0x06000016  slot 65535  RVA 0x04F3F630
    private static void ReportSingleSubsystemAnalytics(string id);
    // 0x06000017  slot 65535  no body
    internal static void RegisterDescriptor(TDescriptor descriptor, System.Collections.Generic.List<TBaseTypeInList> storeInList);
    // 0x06000018  slot 65535  RVA 0x04F3F364
    internal static void RegisterDeprecatedDescriptor(UnityEngine.SubsystemDescriptor descriptor);
    // 0x06000019  slot 65535  RVA 0x04F3F670
    private static void .cctor();
  }
}

namespace UnityEngine.SubsystemsImplementation
{
  // token 0x0200000D
  public interface SubsystemDescriptorWithProvider
  {
    // 0x0400000F
    string <id>k__BackingField;
    // 0x0600001A  slot 4  RVA 0x04F3F788
    public virtual sealed string get_id();
    // 0x0600001B  slot 65535  RVA 0x04F3F790
    protected void .ctor();
    // 0x17000004
    public T id { get; set; }
  }
}

namespace UnityEngine.SubsystemsImplementation
{
  // token 0x0200000E
  public interface SubsystemWithProvider
  {
    // 0x0600001C  slot 65535  RVA 0x04F3FF28
    protected void .ctor();
  }
}