// PSDToUGUI.dll (5 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace Tools.ElrondTools.PSD2UGUI.Script
{
  // token 0x02000002
  public interface IPsd2UGUIProxy
  {
  }
}

namespace Tools.ElrondTools.PSD2UGUI.Script
{
  // token 0x02000003
  public interface IPsdFontMappedProjectFontQueryProxy
  {
    // 0x06000001  slot 0  no body
    public virtual bool TryQueryPsdFontNameMappedProjectFont(string psdFontName, UnityEngine.Font font);
  }
}

namespace Tools.ElrondTools.PSD2UGUI.Script
{
  // token 0x02000004
  public sealed interface Psd2UGUIProxyUtil
  {
    // 0x04000001
    System.Collections.Generic.Dictionary<System.Type, Tools.ElrondTools.PSD2UGUI.Script.IPsd2UGUIProxy> ProxyCache;
    // 0x06000002  slot 65535  no body
    public static void AddProxy(T proxy);
    // 0x06000003  slot 65535  no body
    public static void RemoveProxy(T proxy);
    // 0x06000004  slot 65535  no body
    public static T GetProxy();
    // 0x06000005  slot 65535  RVA 0x04F4C43C
    private static void .cctor();
  }
}

namespace PSDUnity.UGUI
{
  // token 0x02000005
  public class PSD2UGUIExportRecordNode : UnityEngine.MonoBehaviour
  {
    // 0x04000002
    string psdPath;
    // 0x06000006  slot 65535  RVA 0x04F4C434
    public void .ctor();
  }
}