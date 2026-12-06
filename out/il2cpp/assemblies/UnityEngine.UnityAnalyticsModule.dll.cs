// UnityEngine.UnityAnalyticsModule.dll (11 types)


  // token 0x02000001
  internal class <Module>
  {
  }

  // token 0x02000003
  public sealed class UpdatedEventHandler : System.MulticastDelegate
  {
    // 0x06000004  slot 65535  RVA 0x04F48ADC
    public void .ctor(object object, System.IntPtr method);
    // 0x06000005  slot 13  RVA 0x04F485E0
    public virtual void Invoke();
    // 0x06000006  slot 14  RVA 0x04F48B3C
    public virtual System.IAsyncResult BeginInvoke(System.AsyncCallback callback, object object);
    // 0x06000007  slot 15  RVA 0x04F48B68
    public virtual void EndInvoke(System.IAsyncResult result);
  }

namespace UnityEngine
{
  // token 0x02000002
  public sealed interface RemoteSettings
  {
    // 0x04000001
    UpdatedEventHandler Updated;
    // 0x04000002
    System.Action BeforeFetchFromServer;
    // 0x04000003
    System.Action<bool, bool, int> Completed;
    // 0x06000001  slot 65535  RVA 0x04F48584
    internal static void RemoteSettingsUpdated(bool wasLastUpdatedFromServer);
    // 0x06000002  slot 65535  RVA 0x04F487EC
    internal static void RemoteSettingsBeforeFetchFromServer();
    // 0x06000003  slot 65535  RVA 0x04F4884C
    internal static void RemoteSettingsUpdateCompleted(bool wasLastUpdatedFromServer, bool settingsChanged, int response);
  }
}

namespace UnityEngine
{
  // token 0x02000004
  public class RemoteConfigSettings
  {
    // 0x04000004
    System.IntPtr m_Ptr;
    // 0x04000005
    System.Action<bool> Updated;
    // 0x06000008  slot 65535  RVA 0x04F4850C
    internal static void RemoteConfigSettingsUpdated(UnityEngine.RemoteConfigSettings rcs, bool wasLastUpdatedFromServer);
  }
}

  // token 0x02000006
  internal sealed enum Tag
  {
    // 0x04000006
    int value__;
    // 0x04000007
    Tag kUnknown;
    // 0x04000008
    Tag kIntVal;
    // 0x04000009
    Tag kInt64Val;
    // 0x0400000A
    Tag kUInt64Val;
    // 0x0400000B
    Tag kDoubleVal;
    // 0x0400000C
    Tag kBoolVal;
    // 0x0400000D
    Tag kStringVal;
    // 0x0400000E
    Tag kArrayVal;
    // 0x0400000F
    Tag kMixedArrayVal;
    // 0x04000010
    Tag kMapVal;
    // 0x04000011
    Tag kMaxTags;
  }

namespace UnityEngine
{
  // token 0x02000005
  internal sealed interface RemoteConfigSettingsHelper
  {
  }
}

namespace UnityEngine.Analytics
{
  // token 0x02000007
  public class ContinuousEvent
  {
  }
}

namespace UnityEngine.Analytics
{
  // token 0x02000008
  public sealed enum AnalyticsSessionState
  {
    // 0x04000012
    int value__;
    // 0x04000013
    UnityEngine.Analytics.AnalyticsSessionState kSessionStopped;
    // 0x04000014
    UnityEngine.Analytics.AnalyticsSessionState kSessionStarted;
    // 0x04000015
    UnityEngine.Analytics.AnalyticsSessionState kSessionPaused;
    // 0x04000016
    UnityEngine.Analytics.AnalyticsSessionState kSessionResumed;
  }
}

  // token 0x0200000A
  public sealed class SessionStateChanged : System.MulticastDelegate
  {
    // 0x0600000B  slot 65535  RVA 0x04F48974
    public void .ctor(object object, System.IntPtr method);
    // 0x0600000C  slot 13  RVA 0x04F47E7C
    public virtual void Invoke(UnityEngine.Analytics.AnalyticsSessionState sessionState, long sessionId, long sessionElapsedTime, bool sessionChanged);
    // 0x0600000D  slot 14  RVA 0x04F489D4
    public virtual System.IAsyncResult BeginInvoke(UnityEngine.Analytics.AnalyticsSessionState sessionState, long sessionId, long sessionElapsedTime, bool sessionChanged, System.AsyncCallback callback, object object);
    // 0x0600000E  slot 15  RVA 0x04F48AD0
    public virtual void EndInvoke(System.IAsyncResult result);
  }

  // token 0x0200000B
  public sealed class IdentityTokenChanged : System.MulticastDelegate
  {
    // 0x0600000F  slot 65535  RVA 0x04F488E4
    public void .ctor(object object, System.IntPtr method);
    // 0x06000010  slot 13  RVA 0x04F48194
    public virtual void Invoke(string token);
    // 0x06000011  slot 14  RVA 0x04F48944
    public virtual System.IAsyncResult BeginInvoke(string token, System.AsyncCallback callback, object object);
    // 0x06000012  slot 15  RVA 0x04F48968
    public virtual void EndInvoke(System.IAsyncResult result);
  }

namespace UnityEngine.Analytics
{
  // token 0x02000009
  public sealed interface AnalyticsSessionInfo
  {
    // 0x04000017
    SessionStateChanged sessionStateChanged;
    // 0x04000018
    IdentityTokenChanged identityTokenChanged;
    // 0x06000009  slot 65535  RVA 0x04F47DE8
    internal static void CallSessionStateChanged(UnityEngine.Analytics.AnalyticsSessionState sessionState, long sessionId, long sessionElapsedTime, bool sessionChanged);
    // 0x0600000A  slot 65535  RVA 0x04F48130
    internal static void CallIdentityTokenChanged(string token);
  }
}