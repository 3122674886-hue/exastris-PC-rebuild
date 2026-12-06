// UnityEngine.ImageConversionModule.dll (2 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace UnityEngine
{
  // token 0x02000002
  public sealed interface ImageConversion
  {
    // 0x06000001  slot 65535  RVA 0x04F4C4C4
    public static byte[] EncodeToJPG(UnityEngine.Texture2D tex, int quality);
    // 0x06000002  slot 65535  RVA 0x04F4C514
    public static byte[] EncodeToJPG(UnityEngine.Texture2D tex);
    // 0x06000003  slot 65535  RVA 0x04F4C558
    public static bool LoadImage(UnityEngine.Texture2D tex, byte[] data, bool markNonReadable);
    // 0x06000004  slot 65535  RVA 0x04F4C5B0
    public static bool LoadImage(UnityEngine.Texture2D tex, byte[] data);
  }
}