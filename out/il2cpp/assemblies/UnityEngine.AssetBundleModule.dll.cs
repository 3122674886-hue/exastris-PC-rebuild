// UnityEngine.AssetBundleModule.dll (5 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace UnityEngine
{
  // token 0x02000002
  public class AssetBundle
  {
    // 0x06000001  slot 65535  RVA 0x04F474F8
    private void .ctor();
    // 0x06000002  slot 65535  RVA 0x04F4755C
    internal static UnityEngine.AssetBundleCreateRequest LoadFromFileAsync_Internal(string path, uint crc, ulong offset);
    // 0x06000003  slot 65535  RVA 0x04F475B4
    public static UnityEngine.AssetBundleCreateRequest LoadFromFileAsync(string path);
    // 0x06000004  slot 65535  RVA 0x04F475FC
    internal static UnityEngine.AssetBundle LoadFromFile_Internal(string path, uint crc, ulong offset);
    // 0x06000005  slot 65535  RVA 0x04F47654
    public static UnityEngine.AssetBundle LoadFromFile(string path);
    // 0x06000006  slot 65535  no body
    public T LoadAsset(string name);
    // 0x06000007  slot 65535  RVA 0x04F4769C
    public UnityEngine.Object LoadAsset(string name, System.Type type);
    // 0x06000008  slot 65535  RVA 0x04F477A0
    private UnityEngine.Object LoadAsset_Internal(string name, System.Type type);
    // 0x06000009  slot 65535  no body
    public UnityEngine.AssetBundleRequest LoadAssetAsync(string name);
    // 0x0600000A  slot 65535  RVA 0x04F477F8
    public UnityEngine.AssetBundleRequest LoadAssetAsync(string name, System.Type type);
    // 0x0600000B  slot 65535  RVA 0x04F478FC
    private UnityEngine.AssetBundleRequest LoadAssetAsync_Internal(string name, System.Type type);
    // 0x0600000C  slot 65535  RVA 0x04F47954
    public void Unload(bool unloadAllLoadedObjects);
  }
}

namespace UnityEngine
{
  // token 0x02000003
  public class AssetBundleCreateRequest : UnityEngine.AsyncOperation
  {
    // 0x0600000D  slot 65535  RVA 0x04F479A4
    public UnityEngine.AssetBundle get_assetBundle();
    // 0x0600000E  slot 65535  RVA 0x04F479E4
    public void .ctor();
    // 0x17000001
    public T assetBundle { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000004
  public class AssetBundleRecompressOperation : UnityEngine.AsyncOperation
  {
  }
}

namespace UnityEngine
{
  // token 0x02000005
  public class AssetBundleRequest : UnityEngine.ResourceRequest
  {
    // 0x0600000F  slot 4  RVA 0x04F479EC
    protected virtual UnityEngine.Object GetResult();
    // 0x06000010  slot 65535  RVA 0x04F47A2C
    public UnityEngine.Object get_asset();
    // 0x06000011  slot 65535  RVA 0x04F47A38
    public void .ctor();
    // 0x17000002
    public T asset { get; set; }
  }
}