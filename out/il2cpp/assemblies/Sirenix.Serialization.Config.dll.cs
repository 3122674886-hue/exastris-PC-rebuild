// Sirenix.Serialization.Config.dll (8 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace Sirenix.Serialization
{
  // token 0x02000002
  public class CustomLogger
  {
    // 0x04000001
    System.Action<string> logWarningDelegate;
    // 0x04000002
    System.Action<string> logErrorDelegate;
    // 0x04000003
    System.Action<System.Exception> logExceptionDelegate;
    // 0x06000001  slot 65535  RVA 0x04F3C37C
    public void .ctor(System.Action<string> logWarningDelegate, System.Action<string> logErrorDelegate, System.Action<System.Exception> logExceptionDelegate);
    // 0x06000002  slot 4  RVA 0x04F3C450
    public virtual sealed void LogWarning(string warning);
    // 0x06000003  slot 5  RVA 0x04F3C4B4
    public virtual sealed void LogError(string error);
    // 0x06000004  slot 6  RVA 0x04F3C518
    public virtual sealed void LogException(System.Exception exception);
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000003
  public sealed enum DataFormat
  {
    // 0x04000004
    int value__;
    // 0x04000005
    Sirenix.Serialization.DataFormat Binary;
    // 0x04000006
    Sirenix.Serialization.DataFormat JSON;
    // 0x04000007
    Sirenix.Serialization.DataFormat Nodes;
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000004
  public sealed interface DefaultLoggers
  {
    // 0x04000008
    object LOCK;
    // 0x04000009
    Sirenix.Serialization.ILogger unityLogger;
    // 0x06000005  slot 65535  RVA 0x04F3C57C
    public static Sirenix.Serialization.ILogger get_DefaultLogger();
    // 0x06000006  slot 65535  RVA 0x04F3C5D4
    public static Sirenix.Serialization.ILogger get_UnityLogger();
    // 0x06000007  slot 65535  RVA 0x04F3C8B4
    private static void .cctor();
    // 0x17000001
    public T DefaultLogger { get; set; }
    // 0x17000002
    public T UnityLogger { get; set; }
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000005
  public sealed enum ErrorHandlingPolicy
  {
    // 0x0400000A
    int value__;
    // 0x0400000B
    Sirenix.Serialization.ErrorHandlingPolicy Resilient;
    // 0x0400000C
    Sirenix.Serialization.ErrorHandlingPolicy ThrowOnErrors;
    // 0x0400000D
    Sirenix.Serialization.ErrorHandlingPolicy ThrowOnWarningsAndErrors;
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000006
  public class GlobalSerializationConfig : Sirenix.Utilities.GlobalConfig<Sirenix.Serialization.GlobalSerializationConfig>
  {
    // 0x0400000E
    string ODIN_SERIALIZATION_CAUTIONARY_WARNING_TEXT;
    // 0x0400000F
    string ODIN_PREFAB_CAUTIONARY_WARNING_TEXT;
    // 0x04000010
    string ODIN_SERIALIZATION_CAUTIONARY_WARNING_BUTTON_TEXT;
    // 0x04000011
    string ODIN_PREFAB_CAUTIONARY_WARNING_BUTTON_TEXT;
    // 0x04000012
    Sirenix.Serialization.DataFormat[] BuildFormats;
    // 0x04000013
    bool HideSerializationCautionaryMessage;
    // 0x04000014
    bool HidePrefabCautionaryMessage;
    // 0x04000015
    bool HideOdinSerializeAttributeWarningMessages;
    // 0x04000016
    bool HideNonSerializedShowInInspectorWarningMessages;
    // 0x04000017
    Sirenix.Serialization.DataFormat buildSerializationFormat;
    // 0x04000018
    Sirenix.Serialization.DataFormat editorSerializationFormat;
    // 0x04000019
    Sirenix.Serialization.LoggingPolicy loggingPolicy;
    // 0x0400001A
    Sirenix.Serialization.ErrorHandlingPolicy errorHandlingPolicy;
    // 0x06000008  slot 65535  RVA 0x04F3C928
    public Sirenix.Serialization.ILogger get_Logger();
    // 0x06000009  slot 65535  RVA 0x04F3C980
    public Sirenix.Serialization.DataFormat get_EditorSerializationFormat();
    // 0x0600000A  slot 65535  RVA 0x04F3C988
    public void set_EditorSerializationFormat(Sirenix.Serialization.DataFormat value);
    // 0x0600000B  slot 65535  RVA 0x04F3C990
    public Sirenix.Serialization.DataFormat get_BuildSerializationFormat();
    // 0x0600000C  slot 65535  RVA 0x04F3C998
    public void set_BuildSerializationFormat(Sirenix.Serialization.DataFormat value);
    // 0x0600000D  slot 65535  RVA 0x04F3C9A0
    public Sirenix.Serialization.LoggingPolicy get_LoggingPolicy();
    // 0x0600000E  slot 65535  RVA 0x04F3C9A8
    public void set_LoggingPolicy(Sirenix.Serialization.LoggingPolicy value);
    // 0x0600000F  slot 65535  RVA 0x04F3C9B0
    public Sirenix.Serialization.ErrorHandlingPolicy get_ErrorHandlingPolicy();
    // 0x06000010  slot 65535  RVA 0x04F3C9B8
    public void set_ErrorHandlingPolicy(Sirenix.Serialization.ErrorHandlingPolicy value);
    // 0x06000011  slot 65535  RVA 0x04F3C9C0
    private void OnInspectorGUI();
    // 0x06000012  slot 65535  RVA 0x04F3D004
    public void .ctor();
    // 0x06000013  slot 65535  RVA 0x04F3D058
    private static void .cctor();
    // 0x17000003
    public T Logger { get; set; }
    // 0x17000004
    public T EditorSerializationFormat { get; set; }
    // 0x17000005
    public T BuildSerializationFormat { get; set; }
    // 0x17000006
    public T LoggingPolicy { get; set; }
    // 0x17000007
    public T ErrorHandlingPolicy { get; set; }
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000007
  public interface ILogger
  {
    // 0x06000014  slot 0  no body
    public virtual void LogWarning(string warning);
    // 0x06000015  slot 1  no body
    public virtual void LogError(string error);
    // 0x06000016  slot 2  no body
    public virtual void LogException(System.Exception exception);
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000008
  public sealed enum LoggingPolicy
  {
    // 0x0400001B
    int value__;
    // 0x0400001C
    Sirenix.Serialization.LoggingPolicy LogErrors;
    // 0x0400001D
    Sirenix.Serialization.LoggingPolicy LogWarningsAndErrors;
    // 0x0400001E
    Sirenix.Serialization.LoggingPolicy Silent;
  }
}