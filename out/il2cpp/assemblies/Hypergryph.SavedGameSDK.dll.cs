// Hypergryph.SavedGameSDK.dll (5 types)


  // token 0x02000001
  internal class <Module>
  {
  }

  // token 0x02000002
  public class SavedGameListener : UnityEngine.AndroidJavaProxy
  {
    // 0x04000001
    System.Action<string> callback;
    // 0x06000001  slot 65535  RVA 0x04F3D0EC
    public void .ctor(System.Action<string> callback);
    // 0x06000002  slot 65535  RVA 0x04F3D17C
    public void onResult(string json);
  }

namespace Hypergryph.SavedGameSDK
{
  // token 0x02000003
  public interface ISavedGameSDK
  {
    // 0x06000003  slot 0  no body
    public virtual int setEnvironment(string env);
    // 0x06000004  slot 1  no body
    public virtual int init(int appId, string regionTag);
    // 0x06000005  slot 2  no body
    public virtual int login(string code, System.Action<string> callback);
    // 0x06000006  slot 3  no body
    public virtual int logout();
    // 0x06000007  slot 4  no body
    public virtual int isLoggedin();
    // 0x06000008  slot 5  no body
    public virtual int uploadByFile(string filePath, string info, System.Action<string> callback);
    // 0x06000009  slot 6  no body
    public virtual int getInfo(int slotId, System.Action<string> callback);
    // 0x0600000A  slot 7  no body
    public virtual int downloadToFile(int slotId, string filePath, System.Action<string> callback);
    // 0x0600000B  slot 8  no body
    public virtual int deleteSlotId(int slotId, System.Action<string> callback);
  }
}

namespace Hypergryph.SavedGameSDK
{
  // token 0x02000004
  public sealed interface SavedGameSDK
  {
    // 0x04000002
    System.Collections.Generic.Dictionary<string, System.Action<object>> _eventIdCallbackDic;
    // 0x04000003
    Hypergryph.SavedGameSDK.ISavedGameSDK s_dl;
    // 0x04000004
    System.Action<string> loginCallback;
    // 0x04000005
    System.Action<string> uploadCallback;
    // 0x04000006
    System.Action<string> getInfoCallback;
    // 0x04000007
    System.Action<string> downloadCallback;
    // 0x04000008
    System.Action<string> deleteCallback;
    // 0x0600000C  slot 65535  RVA 0x04F3D728
    private static Hypergryph.SavedGameSDK.ISavedGameSDK get_savedGameSDK();
    // 0x0600000D  slot 65535  RVA 0x04F3D9E0
    public static int SetEnvironment(string env);
    // 0x0600000E  slot 65535  RVA 0x04F3DAC0
    public static int Init(int appId, string regionTag);
    // 0x0600000F  slot 65535  RVA 0x04F3DBB4
    public static int Login(string code, System.Action<string> callback);
    // 0x06000010  slot 65535  RVA 0x04F3D250
    public static void LoginCallBackParse(string json);
    // 0x06000011  slot 65535  RVA 0x04F3DD10
    public static int Logout();
    // 0x06000012  slot 65535  RVA 0x04F3DDEC
    public static bool IsLoggedin();
    // 0x06000013  slot 65535  RVA 0x04F3D348
    public static void UploadCallBackParse(string json);
    // 0x06000014  slot 65535  RVA 0x04F3DF48
    public static int UploadByFile(string filePath, string info, System.Action<string> callback);
    // 0x06000015  slot 65535  RVA 0x04F3D440
    public static void GetInfoCallBackParse(string json);
    // 0x06000016  slot 65535  RVA 0x04F3E0AC
    public static int GetInfo(int slotId, System.Action<string> callback);
    // 0x06000017  slot 65535  RVA 0x04F3D538
    public static void DownloadCallBackParse(string json);
    // 0x06000018  slot 65535  RVA 0x04F3E208
    public static int DownloadToFile(int slotId, string filePath, System.Action<string> callback);
    // 0x06000019  slot 65535  RVA 0x04F3D630
    public static void DeleteCallBackParse(string json);
    // 0x0600001A  slot 65535  RVA 0x04F3E36C
    public static int Delete(int slotId, System.Action<string> callback);
    // 0x0600001B  slot 65535  RVA 0x04F3E4C8
    private static void .cctor();
    // 0x17000001
    public T savedGameSDK { get; set; }
  }
}

namespace Hypergryph.SavedGameSDK
{
  // token 0x02000005
  public class SavedGamedSDKPluginAndroid
  {
    // 0x04000009
    UnityEngine.AndroidJavaClass jc;
    // 0x0400000A
    UnityEngine.AndroidJavaObject currentActivity;
    // 0x0400000B
    UnityEngine.AndroidJavaClass SavedGameModule;
    // 0x0400000C
    UnityEngine.AndroidJavaObject appController;
    // 0x0600001C  slot 65535  RVA 0x04F3D80C
    public void .ctor();
    // 0x0600001D  slot 5  RVA 0x04F3E55C
    public virtual sealed int init(int appId, string regionTag);
    // 0x0600001E  slot 6  RVA 0x04F3E744
    public virtual sealed int login(string code, System.Action<string> callback);
    // 0x0600001F  slot 7  RVA 0x04F3E8B0
    public virtual sealed int logout();
    // 0x06000020  slot 8  RVA 0x04F3E994
    public virtual sealed int isLoggedin();
    // 0x06000021  slot 9  RVA 0x04F3EAAC
    public virtual sealed int uploadByFile(string filePath, string info, System.Action<string> callback);
    // 0x06000022  slot 10  RVA 0x04F3EC44
    public virtual sealed int getInfo(int slotId, System.Action<string> callback);
    // 0x06000023  slot 11  RVA 0x04F3EDDC
    public virtual sealed int downloadToFile(int slotId, string filePath, System.Action<string> callback);
    // 0x06000024  slot 12  RVA 0x04F3EFA8
    public virtual sealed int deleteSlotId(int slotId, System.Action<string> callback);
    // 0x06000025  slot 4  RVA 0x04F3F140
    public virtual sealed int setEnvironment(string env);
  }
}