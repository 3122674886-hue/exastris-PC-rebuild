// UnityEngine.VRModule.dll (2 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace UnityEngine.XR
{
  // token 0x02000002
  public sealed interface XRDevice
  {
    // 0x04000001
    System.Action<string> deviceLoaded;
    // 0x06000001  slot 65535  RVA 0x04F4C328
    private static void InvokeDeviceLoaded(string loadedDeviceName);
    // 0x06000002  slot 65535  RVA 0x04F4C3E8
    private static void .cctor();
  }
}