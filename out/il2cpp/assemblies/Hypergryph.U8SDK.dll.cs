// Hypergryph.U8SDK.dll (7 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace Hypergryph.U8SDK
{
  // token 0x02000002
  public interface IU8MockPlugin
  {
    // 0x06000001  slot 0  no body
    public virtual void MockLogin(System.Action<string, string> onResult);
    // 0x06000002  slot 1  no body
    public virtual void MockQueryProductList(System.Action<string> onResult);
    // 0x06000003  slot 2  no body
    public virtual void MockQueryPurchasedDLCList(System.Action<string> onResult);
  }
}

  // token 0x02000004
  private sealed class <>c__DisplayClass85_0
  {
    // 0x04000016
    UnityEngine.GameObject go;
    // 0x04000017
    string methodName;
    // 0x04000018
    object value;
    // 0x0600003E  slot 65535  RVA 0x04F2DE7C
    public void .ctor();
    // 0x0600003F  slot 65535  RVA 0x04F2FB84
    internal void <_SendMessage>b__0();
  }

  // token 0x02000005
  private sealed class <_InvokeNextFrame>d__86
  {
    // 0x04000019
    int <>1__state;
    // 0x0400001A
    object <>2__current;
    // 0x0400001B
    System.Action action;
    // 0x06000040  slot 65535  RVA 0x04F2DEF0
    public void .ctor(int <>1__state);
    // 0x06000041  slot 5  RVA 0x04F2FBA8
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000042  slot 6  RVA 0x04F2FBAC
    private virtual sealed bool MoveNext();
    // 0x06000043  slot 4  RVA 0x04F2FC14
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x06000044  slot 8  RVA 0x04F2FC1C
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000045  slot 7  RVA 0x04F2FC5C
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x17000002
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x17000003
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace Hypergryph.U8SDK
{
  // token 0x02000003
  public interface U8Main
  {
    // 0x04000001
    Hypergryph.U8SDK.U8Main m_instance;
    // 0x04000002
    int m_appId;
    // 0x04000003
    string m_mockUid;
    // 0x04000004
    Hypergryph.U8SDK.IU8MockPlugin m_mockPlugin;
    // 0x04000005
    System.Action<string> m_loadExtraConfigPromise;
    // 0x04000006
    System.Action m_loginInvalidPromise;
    // 0x04000007
    System.Action<bool> m_SDKUIStateChangedPromise;
    // 0x04000008
    System.Action<bool> m_loginOnShouldLoadingPromise;
    // 0x04000009
    System.Action<string> m_loginResultPromise;
    // 0x0400000A
    System.Action<string> m_getOauth2TokenPromise;
    // 0x0400000B
    System.Action<string> m_queryProductListPromise;
    // 0x0400000C
    System.Action<string> m_queryPurchasedDLCListPromise;
    // 0x0400000D
    System.Action<bool> m_payOnShouldLoadingPromise;
    // 0x0400000E
    System.Action<string> m_payResultPromise;
    // 0x0400000F
    System.Action<string> m_logoutPromise;
    // 0x04000010
    System.Action<string> m_setDataPromise;
    // 0x04000011
    System.Action<string> m_getBindingCodePromise;
    // 0x04000012
    System.Action<string> m_reportAchievementPromise;
    // 0x04000013
    System.Action<string> m_deleteAccountPromise;
    // 0x04000014
    System.Action<string> m_initPromise;
    // 0x04000015
    System.Action<string> m_displaySplashProtocolPromise;
    // 0x06000004  slot 65535  RVA 0x04F2C600
    public static Hypergryph.U8SDK.U8Main get_Instance();
    // 0x06000005  slot 65535  RVA 0x04F2CA4C
    public void CallbackLoadExtraConfig(string extConfigs);
    // 0x06000006  slot 65535  RVA 0x04F2CABC
    public void CallbackLoginInvalid();
    // 0x06000007  slot 65535  RVA 0x04F2CAD0
    public void CallbackSDKUIStateChanged(bool flag);
    // 0x06000008  slot 65535  RVA 0x04F2CB40
    public void CallbackLoginOnShouldLoading(bool flag);
    // 0x06000009  slot 65535  RVA 0x04F2CBB0
    public void CallbackLoginResult(string extension);
    // 0x0600000A  slot 65535  RVA 0x04F2CC20
    public void CallbackGetOauth2Token(string info);
    // 0x0600000B  slot 65535  RVA 0x04F2CC90
    public void CallbackQueryProductList(string info);
    // 0x0600000C  slot 65535  RVA 0x04F2CD00
    public void CallbackQueryPurchasedDLCList(string info);
    // 0x0600000D  slot 65535  RVA 0x04F2CD70
    public void CallbackPayOnShouldLoading(bool flag);
    // 0x0600000E  slot 65535  RVA 0x04F2CDE0
    public void CallbackPayResult(string extension);
    // 0x0600000F  slot 65535  RVA 0x04F2CE50
    public void CallbackLogout(string extension);
    // 0x06000010  slot 65535  RVA 0x04F2CEC0
    public void CallbackSetData(string extension);
    // 0x06000011  slot 65535  RVA 0x04F2CF30
    public void CallbackGetBindingCode(string extension);
    // 0x06000012  slot 65535  RVA 0x04F2CFA0
    public void CallbackReportAchievement(string extension);
    // 0x06000013  slot 65535  RVA 0x04F2D010
    public void CallbackDeleteAccount(string extension);
    // 0x06000014  slot 65535  RVA 0x04F2D080
    public void CallbackInit(string extension);
    // 0x06000015  slot 65535  RVA 0x04F2D0F0
    public void CallbackDisplaySplashProtocol(string extension);
    // 0x06000016  slot 65535  RVA 0x04F2D160
    public int GetChannelId();
    // 0x06000017  slot 65535  RVA 0x04F2D16C
    public bool SetEnv(string env);
    // 0x06000018  slot 65535  RVA 0x04F2D178
    public bool SetLanguage(string language);
    // 0x06000019  slot 65535  RVA 0x04F2D184
    public void Init(int appId, System.Action onLogout, System.Action<bool> onSDKUIStateChanged, System.Action<string> onResult);
    // 0x0600001A  slot 65535  RVA 0x04F2D19C
    public void Login(System.Action<bool> onShouldLoading, System.Action<string> onResult);
    // 0x0600001B  slot 65535  RVA 0x04F2D2FC
    public void GetOauth2Token(System.Action<string> onResult);
    // 0x0600001C  slot 65535  RVA 0x04F2D97C
    public bool IsSupportedAccountCenter();
    // 0x0600001D  slot 65535  RVA 0x04F2D988
    public void ShowAccountCenter();
    // 0x0600001E  slot 65535  RVA 0x04F2D994
    public void QueryProductList(System.Action<string> onResult);
    // 0x0600001F  slot 65535  RVA 0x04F2DA98
    public void QueryPurchasedDLCList(System.Action<string> onResult);
    // 0x06000020  slot 65535  RVA 0x04F2DBA0
    public void SubmitEvent(int type, string data);
    // 0x06000021  slot 65535  RVA 0x04F2DBB0
    public void Logout(System.Action<string> onResult);
    // 0x06000022  slot 65535  RVA 0x04F2DE1C
    public void GetBindingCode(System.Action<string> onResult);
    // 0x06000023  slot 65535  RVA 0x04F2DE30
    public void ReportAchievement(string paramJson, System.Action<string> onResult);
    // 0x06000024  slot 65535  RVA 0x04F2DE44
    public void DeleteAccount(string paramJson, System.Action<string> onResult);
    // 0x06000025  slot 65535  RVA 0x04F2DE58
    public void UpdateAPP();
    // 0x06000026  slot 65535  RVA 0x04F2DE68
    public void DisplaySplashProtocol(System.Action<string> onResult);
    // 0x06000027  slot 4  no body
    protected virtual int _GetChannelId();
    // 0x06000028  slot 5  no body
    protected virtual bool _SetEnv(string env);
    // 0x06000029  slot 6  no body
    protected virtual bool _SetLanguage(string language);
    // 0x0600002A  slot 7  no body
    protected virtual void _Init(int appId);
    // 0x0600002B  slot 8  no body
    protected virtual void _Login();
    // 0x0600002C  slot 9  no body
    protected virtual void _GetOauth2Token();
    // 0x0600002D  slot 10  no body
    protected virtual bool _IsSupportedAccountCenter();
    // 0x0600002E  slot 11  no body
    protected virtual void _ShowAccountCenter();
    // 0x0600002F  slot 12  no body
    protected virtual void _QueryProductList();
    // 0x06000030  slot 13  no body
    protected virtual void _QueryPurchasedDLCList();
    // 0x06000031  slot 14  no body
    protected virtual void _SubmitEvent(int type, string data);
    // 0x06000032  slot 15  no body
    protected virtual void _Logout();
    // 0x06000033  slot 16  no body
    protected virtual void _GetBindingCode();
    // 0x06000034  slot 17  no body
    protected virtual void _ReportAchievement(string parameJson);
    // 0x06000035  slot 18  no body
    protected virtual void _DeleteAccount(string parameJson);
    // 0x06000036  slot 19  no body
    protected virtual void _UpdateAPP();
    // 0x06000037  slot 20  no body
    protected virtual void _DisplaySplashProtocol();
    // 0x06000038  slot 65535  RVA 0x04F2D748
    private long _TimeStampNow();
    // 0x06000039  slot 65535  RVA 0x04F2D820
    private string _BinaryToBase64(byte[] binary, int index, int length);
    // 0x0600003A  slot 65535  RVA 0x04F2DCAC
    protected void _SendMessage(string methodName, object value);
    // 0x0600003B  slot 65535  RVA 0x04F2DE84
    private System.Collections.IEnumerator _InvokeNextFrame(System.Action action);
    // 0x0600003C  slot 65535  RVA 0x04F2DF1C
    protected void .ctor();
    // 0x0600003D  slot 65535  RVA 0x04F2DF80
    private void <Login>b__46_0(string uid, string result);
    // 0x17000001
    public T Instance { get; set; }
  }
}

namespace Hypergryph.U8SDK
{
  // token 0x02000006
  public class U8SDKCallback : UnityEngine.MonoBehaviour
  {
    // 0x0400001C
    string CALLBACK_GO_NAME;
    // 0x0400001D
    Hypergryph.U8SDK.U8SDKCallback m_instance;
    // 0x0400001E
    object m_lock;
    // 0x06000046  slot 65535  RVA 0x04F2C72C
    public static Hypergryph.U8SDK.U8SDKCallback InitCallback();
    // 0x06000047  slot 65535  RVA 0x04F2E438
    public void OnLoadExtraConfig(string extConfigs);
    // 0x06000048  slot 65535  RVA 0x04F2E464
    public void OnLoginInvalid(string padding);
    // 0x06000049  slot 65535  RVA 0x04F2E494
    public void onSDKUIStateChanged(string flagStr);
    // 0x0600004A  slot 65535  RVA 0x04F2E558
    public void OnLoginShouldLoading(string flagStr);
    // 0x0600004B  slot 65535  RVA 0x04F2E61C
    public void OnLoginResult(string extension);
    // 0x0600004C  slot 65535  RVA 0x04F2E648
    public void OnGetOauth2Token(string info);
    // 0x0600004D  slot 65535  RVA 0x04F2E674
    public void OnQueryProductList(string info);
    // 0x0600004E  slot 65535  RVA 0x04F2E6A0
    public void OnQueryPurchasedDLCList(string info);
    // 0x0600004F  slot 65535  RVA 0x04F2E6CC
    public void OnPayShouldLoading(string flagStr);
    // 0x06000050  slot 65535  RVA 0x04F2E790
    public void OnPayResult(string extension);
    // 0x06000051  slot 65535  RVA 0x04F2E7BC
    public void OnLogout(string extension);
    // 0x06000052  slot 65535  RVA 0x04F2E7E8
    public void OnExtraInfo(string extension);
    // 0x06000053  slot 65535  RVA 0x04F2E814
    public void OnGetBinding(string extension);
    // 0x06000054  slot 65535  RVA 0x04F2E840
    public void OnReportAchievement(string extension);
    // 0x06000055  slot 65535  RVA 0x04F2E86C
    public void OnDeleteAccount(string extension);
    // 0x06000056  slot 65535  RVA 0x04F2E898
    public void OnInitResult(string extension);
    // 0x06000057  slot 65535  RVA 0x04F2E8C4
    public void OnDisplaySplashProtocol(string extension);
    // 0x06000058  slot 65535  RVA 0x04F2E8F0
    public void .ctor();
    // 0x06000059  slot 65535  RVA 0x04F2E8F8
    private static void .cctor();
  }
}

namespace Hypergryph.U8SDK
{
  // token 0x02000007
  public class U8SDKPluginAndroid : Hypergryph.U8SDK.U8Main
  {
    // 0x0400001F
    UnityEngine.AndroidJavaObject jo;
    // 0x0600005A  slot 65535  RVA 0x04F2C6BC
    public void .ctor();
    // 0x0600005B  slot 65535  RVA 0x04F2E96C
    private static UnityEngine.AndroidJavaObject GetItemStatic(string className, string fieldName);
    // 0x0600005C  slot 65535  no body
    private T SDKCall(string method, object[] param);
    // 0x0600005D  slot 65535  RVA 0x04F2EAF4
    private void SDKCall(string method, object[] param);
    // 0x0600005E  slot 4  RVA 0x04F2EBDC
    protected virtual int _GetChannelId();
    // 0x0600005F  slot 5  RVA 0x04F2ECE0
    protected virtual bool _SetEnv(string env);
    // 0x06000060  slot 6  RVA 0x04F2EDBC
    protected virtual bool _SetLanguage(string language);
    // 0x06000061  slot 7  RVA 0x04F2EE98
    protected virtual void _Init(int appId);
    // 0x06000062  slot 8  RVA 0x04F2EF88
    protected virtual void _Login();
    // 0x06000063  slot 9  RVA 0x04F2F074
    protected virtual void _GetOauth2Token();
    // 0x06000064  slot 10  RVA 0x04F2F160
    protected virtual bool _IsSupportedAccountCenter();
    // 0x06000065  slot 11  RVA 0x04F2F264
    protected virtual void _ShowAccountCenter();
    // 0x06000066  slot 12  RVA 0x04F2F350
    protected virtual void _QueryProductList();
    // 0x06000067  slot 13  RVA 0x04F2F43C
    protected virtual void _QueryPurchasedDLCList();
    // 0x06000068  slot 14  RVA 0x04F2F528
    protected virtual void _SubmitEvent(int type, string data);
    // 0x06000069  slot 15  RVA 0x04F2F64C
    protected virtual void _Logout();
    // 0x0600006A  slot 18  RVA 0x04F2F738
    protected virtual void _DeleteAccount(string info);
    // 0x0600006B  slot 16  RVA 0x04F2F7FC
    protected virtual void _GetBindingCode();
    // 0x0600006C  slot 17  RVA 0x04F2F8E8
    protected virtual void _ReportAchievement(string paramJson);
    // 0x0600006D  slot 19  RVA 0x04F2F9AC
    protected virtual void _UpdateAPP();
    // 0x0600006E  slot 20  RVA 0x04F2FA98
    protected virtual void _DisplaySplashProtocol();
  }
}