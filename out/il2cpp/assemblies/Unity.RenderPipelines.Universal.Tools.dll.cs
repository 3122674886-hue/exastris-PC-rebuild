// Unity.RenderPipelines.Universal.Tools.dll (3 types)


  // token 0x02000001
  internal class <Module>
  {
  }

  // token 0x02000003
  public sealed class LogDelegate : System.MulticastDelegate
  {
    // 0x06000002  slot 65535  RVA 0x04F4BC58
    public void .ctor(object object, System.IntPtr method);
    // 0x06000003  slot 13  RVA 0x04F4BCB8
    public virtual void Invoke(object log, int channel, System.Nullable<UnityEngine.Color> color, UnityEngine.Object context);
    // 0x06000004  slot 14  RVA 0x04F4C1F0
    public virtual System.IAsyncResult BeginInvoke(object log, int channel, System.Nullable<UnityEngine.Color> color, UnityEngine.Object context, System.AsyncCallback callback, object object);
    // 0x06000005  slot 15  RVA 0x04F4C2C0
    public virtual void EndInvoke(System.IAsyncResult result);
  }

namespace HG.Gryphon
{
  // token 0x02000002
  public sealed interface GRNLogUtils
  {
    // 0x04000001
    LogDelegate s_traceDelegate;
    // 0x04000002
    LogDelegate s_debugDelegate;
    // 0x04000003
    LogDelegate s_warningDelegate;
    // 0x04000004
    LogDelegate s_errorDelegate;
    // 0x06000001  slot 65535  RVA 0x04F4BBD0
    public static void RegisterDelegates(LogDelegate traceDelegate, LogDelegate debugDelegate, LogDelegate warningDelegate, LogDelegate errorDelegate);
  }
}