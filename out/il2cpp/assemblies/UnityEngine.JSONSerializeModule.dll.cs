// UnityEngine.JSONSerializeModule.dll (2 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace UnityEngine
{
  // token 0x02000002
  public sealed interface JsonUtility
  {
    // 0x06000001  slot 65535  RVA 0x04F4B7C4
    private static string ToJsonInternal(object obj, bool prettyPrint);
    // 0x06000002  slot 65535  RVA 0x04F4B814
    private static object FromJsonInternal(string json, object objectToOverwrite, System.Type type);
    // 0x06000003  slot 65535  RVA 0x04F4B86C
    public static string ToJson(object obj);
    // 0x06000004  slot 65535  RVA 0x04F4B874
    public static string ToJson(object obj, bool prettyPrint);
    // 0x06000005  slot 65535  no body
    public static T FromJson(string json);
    // 0x06000006  slot 65535  RVA 0x04F4B9F4
    public static object FromJson(string json, System.Type type);
  }
}