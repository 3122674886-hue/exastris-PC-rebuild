// Hypergryph.EventLogSDK.dll (5 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace Hypergryph.SDK
{
  // token 0x02000002
  public interface IEventLogSDK
  {
    // 0x06000001  slot 0  no body
    public virtual bool setEnvironment(string env);
    // 0x06000002  slot 1  no body
    public virtual bool init(string appId, string regionTag);
    // 0x06000003  slot 2  no body
    public virtual bool setGlobalProperties(string appId, string globalProperties);
    // 0x06000004  slot 3  no body
    public virtual bool unsetGlobalProperties(string appId, string propertyKeys);
    // 0x06000005  slot 4  no body
    public virtual void clearGlobalProperties(string appId);
    // 0x06000006  slot 5  no body
    public virtual bool eventTrack(string appId, string name, string properties);
    // 0x06000007  slot 6  no body
    public virtual bool appStartEvent(string appId, string channel1, string channel2, bool beat, string properties);
    // 0x06000008  slot 7  no body
    public virtual void pauseBeat(string appId);
    // 0x06000009  slot 8  no body
    public virtual void resumeBeat(string appId);
    // 0x0600000A  slot 9  no body
    public virtual bool userLoginEvent(string appId, string userId, string properties);
    // 0x0600000B  slot 10  no body
    public virtual void unsetUser(string appId);
    // 0x0600000C  slot 11  no body
    public virtual bool characterLoginEvent(string appId, string characterId, string serverId, string properties);
    // 0x0600000D  slot 12  no body
    public virtual void unsetCharacter(string appId);
    // 0x0600000E  slot 13  no body
    public virtual string getPresetProperties(string appId);
    // 0x0600000F  slot 14  no body
    public virtual void flush(string appId);
  }
}

namespace Hypergryph.SDK
{
  // token 0x02000003
  internal sealed interface HGEventLogSDKBridge
  {
    // 0x04000001
    Hypergryph.SDK.IEventLogSDK s_el;
    // 0x06000010  slot 65535  RVA 0x04F3FF30
    public static Hypergryph.SDK.IEventLogSDK get_eventLogSdk();
    // 0x17000001
    public T eventLogSdk { get; set; }
  }
}

namespace Hypergryph.SDK
{
  // token 0x02000004
  public class HGEventLogSDKMgr : UnityEngine.MonoBehaviour
  {
    // 0x04000002
    string appIdForInstance;
    // 0x06000011  slot 65535  RVA 0x04F40190
    public static bool SetEnvironment(string env);
    // 0x06000012  slot 65535  RVA 0x04F40290
    public static bool Init(string appId, string regionTag);
    // 0x06000013  slot 65535  RVA 0x04F403CC
    public static bool SetGlobalProperties(string globalProperties);
    // 0x06000014  slot 65535  RVA 0x04F40508
    public static bool UnsetGlobalProperties(string propertyKeys);
    // 0x06000015  slot 65535  RVA 0x04F40644
    public static void ClearGlobalProperties();
    // 0x06000016  slot 65535  RVA 0x04F40768
    public static bool EventTrack(string name, string properties);
    // 0x06000017  slot 65535  RVA 0x04F408AC
    public static bool AppStartEvent(string channel1, string channel2, bool beat, string properties);
    // 0x06000018  slot 65535  RVA 0x04F40A0C
    public static bool UserLoginEvent(string userId, string properties);
    // 0x06000019  slot 65535  RVA 0x04F40B50
    public static void UnsetUser();
    // 0x0600001A  slot 65535  RVA 0x04F40C74
    public static bool CharacterLoginEvent(string characterId, string serverId, string properties);
    // 0x0600001B  slot 65535  RVA 0x04F40DCC
    public static void UnsetCharacter();
    // 0x0600001C  slot 65535  RVA 0x04F40EF0
    public static string GetPresetProperties();
    // 0x0600001D  slot 65535  RVA 0x04F41018
    public static void PauseBeat();
    // 0x0600001E  slot 65535  RVA 0x04F4113C
    public static void ResumeBeat();
    // 0x0600001F  slot 65535  RVA 0x04F41260
    public static void Flush();
    // 0x06000020  slot 65535  RVA 0x04F41384
    private void OnApplicationPause(bool pause);
    // 0x06000021  slot 65535  RVA 0x04F41558
    public void .ctor();
    // 0x06000022  slot 65535  RVA 0x04F41560
    private static void .cctor();
  }
}

namespace Hypergryph.SDK
{
  // token 0x02000005
  public class HGEventLogSDKPluginAndroid
  {
    // 0x04000003
    UnityEngine.AndroidJavaClass jc;
    // 0x04000004
    UnityEngine.AndroidJavaObject currentActivity;
    // 0x04000005
    UnityEngine.AndroidJavaClass eventLogModule;
    // 0x04000006
    UnityEngine.AndroidJavaObject appController;
    // 0x06000023  slot 65535  RVA 0x04F3FFBC
    public void .ctor();
    // 0x06000024  slot 4  RVA 0x04F41564
    public virtual sealed bool setEnvironment(string env);
    // 0x06000025  slot 5  RVA 0x04F416D0
    public virtual sealed bool init(string appId, string regionTag);
    // 0x06000026  slot 6  RVA 0x04F418D4
    public virtual sealed bool setGlobalProperties(string appId, string globalProperties);
    // 0x06000027  slot 7  RVA 0x04F41A40
    public virtual sealed bool unsetGlobalProperties(string appId, string propertyKeys);
    // 0x06000028  slot 8  RVA 0x04F41BAC
    public virtual sealed void clearGlobalProperties(string appId);
    // 0x06000029  slot 9  RVA 0x04F41D3C
    public virtual sealed bool eventTrack(string appId, string name, string properties);
    // 0x0600002A  slot 10  RVA 0x04F41EF0
    public virtual sealed bool appStartEvent(string appId, string channel1, string channel2, bool beat, string properties);
    // 0x0600002B  slot 11  RVA 0x04F42170
    public virtual sealed void pauseBeat(string appId);
    // 0x0600002C  slot 12  RVA 0x04F42300
    public virtual sealed void resumeBeat(string appId);
    // 0x0600002D  slot 13  RVA 0x04F42490
    public virtual sealed bool userLoginEvent(string appId, string userId, string properties);
    // 0x0600002E  slot 14  RVA 0x04F42644
    public virtual sealed void unsetUser(string appId);
    // 0x0600002F  slot 15  RVA 0x04F427D4
    public virtual sealed bool characterLoginEvent(string appId, string characterId, string serverId, string properties);
    // 0x06000030  slot 16  RVA 0x04F429D8
    public virtual sealed void unsetCharacter(string appId);
    // 0x06000031  slot 17  RVA 0x04F42B68
    public virtual sealed string getPresetProperties(string appId);
    // 0x06000032  slot 18  RVA 0x04F42CF4
    public virtual sealed void flush(string appId);
  }
}