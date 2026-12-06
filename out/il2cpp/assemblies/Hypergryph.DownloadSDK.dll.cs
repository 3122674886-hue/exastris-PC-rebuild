// Hypergryph.DownloadSDK.dll (4 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace Hypergryph.SDK
{
  // token 0x02000002
  public interface IHGDownloadSDK
  {
    // 0x06000001  slot 0  no body
    public virtual int init(string config);
    // 0x06000002  slot 1  no body
    public virtual long download(string versionId, string downloadFiles, string decompressPath, bool useMobileData, bool needCompress, bool usePatch, string rootPath);
    // 0x06000003  slot 2  no body
    public virtual int resume(long taskId);
    // 0x06000004  slot 3  no body
    public virtual int clearAllTasks();
    // 0x06000005  slot 4  no body
    public virtual int finish(long taskId);
    // 0x06000006  slot 5  no body
    public virtual int getSDKState();
    // 0x06000007  slot 6  no body
    public virtual int getTaskState(long taskId);
    // 0x06000008  slot 7  no body
    public virtual string getTaskInfo(long taskId);
    // 0x06000009  slot 8  no body
    public virtual long getDownloadedSize(long taskId);
    // 0x0600000A  slot 9  no body
    public virtual int getDecompressedProgress(long taskId);
  }
}

namespace Hypergryph.SDK
{
  // token 0x02000003
  public sealed interface HGDownloadSDK
  {
    // 0x04000001
    Hypergryph.SDK.IHGDownloadSDK s_dl;
    // 0x0600000B  slot 65535  RVA 0x04F48B74
    private static Hypergryph.SDK.IHGDownloadSDK get_downloadSDK();
    // 0x0600000C  slot 65535  RVA 0x04F48DD4
    public static int Init(string config);
    // 0x0600000D  slot 65535  RVA 0x04F48E88
    public static long Download(string versionId, string downloadFiles, bool useMobileData, string decompressPath, bool needCompress, bool usePatch, string rootPath);
    // 0x0600000E  slot 65535  RVA 0x04F48F98
    public static int Resume(long taskId);
    // 0x0600000F  slot 65535  RVA 0x04F49050
    public static int ClearAllTasks();
    // 0x06000010  slot 65535  RVA 0x04F49100
    public static int Finish(long taskId);
    // 0x06000011  slot 65535  RVA 0x04F491B8
    public static int GetSDKState();
    // 0x06000012  slot 65535  RVA 0x04F49268
    public static int GetTaskState(long taskId);
    // 0x06000013  slot 65535  RVA 0x04F49320
    public static string GetTaskInfo(long taskId);
    // 0x06000014  slot 65535  RVA 0x04F493D8
    public static long GetDownloadedSize(long taskId);
    // 0x06000015  slot 65535  RVA 0x04F49490
    public static int GetDecompressedProgress(long taskId);
    // 0x17000001
    public T downloadSDK { get; set; }
  }
}

namespace Hypergryph.SDK
{
  // token 0x02000004
  public class HGDownloadSDKPluginAndroid
  {
    // 0x04000002
    UnityEngine.AndroidJavaClass jc;
    // 0x04000003
    UnityEngine.AndroidJavaObject currentActivity;
    // 0x04000004
    UnityEngine.AndroidJavaClass downloadModule;
    // 0x04000005
    UnityEngine.AndroidJavaObject appController;
    // 0x06000016  slot 65535  RVA 0x04F48C00
    public void .ctor();
    // 0x06000017  slot 4  RVA 0x04F49548
    public virtual sealed int init(string config);
    // 0x06000018  slot 5  RVA 0x04F49658
    public virtual sealed long download(string versionId, string downloadFiles, string decompressPath, bool useMobileData, bool needCompress, bool usePatch, string rootPath);
    // 0x06000019  slot 6  RVA 0x04F498F0
    public virtual sealed int resume(long taskId);
    // 0x0600001A  slot 7  RVA 0x04F49A00
    public virtual sealed int clearAllTasks();
    // 0x0600001B  slot 8  RVA 0x04F49B10
    public virtual sealed int finish(long taskId);
    // 0x0600001C  slot 9  RVA 0x04F49C20
    public virtual sealed int getSDKState();
    // 0x0600001D  slot 10  RVA 0x04F49D30
    public virtual sealed int getTaskState(long taskId);
    // 0x0600001E  slot 11  RVA 0x04F49E40
    public virtual sealed string getTaskInfo(long taskId);
    // 0x0600001F  slot 12  RVA 0x04F49F50
    public virtual sealed long getDownloadedSize(long taskId);
    // 0x06000020  slot 13  RVA 0x04F4A060
    public virtual sealed int getDecompressedProgress(long taskId);
  }
}