// UnityEngine.InputModule.dll (5 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace UnityEngineInternal.Input
{
  // token 0x02000002
  internal sealed class NativeUpdateCallback : System.MulticastDelegate
  {
    // 0x06000001  slot 65535  RVA 0x04F4B6C4
    public void .ctor(object object, System.IntPtr method);
    // 0x06000002  slot 13  RVA 0x04F4B2FC
    public virtual void Invoke(UnityEngineInternal.Input.NativeInputUpdateType updateType, UnityEngineInternal.Input.NativeInputEventBuffer* buffer);
    // 0x06000003  slot 14  RVA 0x04F4B724
    public virtual System.IAsyncResult BeginInvoke(UnityEngineInternal.Input.NativeInputUpdateType updateType, UnityEngineInternal.Input.NativeInputEventBuffer* buffer, System.AsyncCallback callback, object object);
    // 0x06000004  slot 15  RVA 0x04F4B7B8
    public virtual void EndInvoke(System.IAsyncResult result);
  }
}

namespace UnityEngineInternal.Input
{
  // token 0x02000003
  internal sealed struct NativeInputEventBuffer
  {
    // 0x04000001
    void* eventBuffer;
    // 0x04000002
    int eventCount;
    // 0x04000003
    int sizeInBytes;
    // 0x04000004
    int capacityInBytes;
  }
}

namespace UnityEngineInternal.Input
{
  // token 0x02000004
  internal sealed enum NativeInputUpdateType
  {
    // 0x04000005
    int value__;
    // 0x04000006
    UnityEngineInternal.Input.NativeInputUpdateType Dynamic;
    // 0x04000007
    UnityEngineInternal.Input.NativeInputUpdateType Fixed;
    // 0x04000008
    UnityEngineInternal.Input.NativeInputUpdateType BeforeRender;
    // 0x04000009
    UnityEngineInternal.Input.NativeInputUpdateType Editor;
    // 0x0400000A
    UnityEngineInternal.Input.NativeInputUpdateType IgnoreFocus;
  }
}

namespace UnityEngineInternal.Input
{
  // token 0x02000005
  internal class NativeInputSystem
  {
    // 0x0400000B
    UnityEngineInternal.Input.NativeUpdateCallback onUpdate;
    // 0x0400000C
    System.Action<UnityEngineInternal.Input.NativeInputUpdateType> onBeforeUpdate;
    // 0x0400000D
    System.Func<UnityEngineInternal.Input.NativeInputUpdateType, bool> onShouldRunUpdate;
    // 0x0400000E
    System.Action<int, string> s_OnDeviceDiscoveredCallback;
    // 0x06000005  slot 65535  RVA 0x04F4B150
    private static void .cctor();
    // 0x06000006  slot 65535  RVA 0x04F4B1CC
    internal static void NotifyBeforeUpdate(UnityEngineInternal.Input.NativeInputUpdateType updateType);
    // 0x06000007  slot 65535  RVA 0x04F4B260
    internal static void NotifyUpdate(UnityEngineInternal.Input.NativeInputUpdateType updateType, System.IntPtr eventBuffer);
    // 0x06000008  slot 65535  RVA 0x04F4B574
    internal static void NotifyDeviceDiscovered(int deviceId, string deviceDescriptor);
    // 0x06000009  slot 65535  RVA 0x04F4B61C
    internal static void ShouldRunUpdate(UnityEngineInternal.Input.NativeInputUpdateType updateType, bool retval);
    // 0x0600000A  slot 65535  RVA 0x04F4B18C
    internal static void set_hasDeviceDiscoveredCallback(bool value);
    // 0x17000001
    public void hasDeviceDiscoveredCallback { get; set; }
  }
}