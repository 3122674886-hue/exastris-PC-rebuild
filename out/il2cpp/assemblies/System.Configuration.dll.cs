// System.Configuration.dll (10 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace System.Configuration
{
  // token 0x02000002
  public interface ConfigurationSection : System.Configuration.ConfigurationElement
  {
    // 0x06000001  slot 8  RVA 0x04F4AE7C
    protected internal virtual void DeserializeSection(System.Xml.XmlReader reader);
    // 0x06000002  slot 5  RVA 0x04F4AEB8
    protected internal virtual bool IsModified();
    // 0x06000003  slot 7  RVA 0x04F4AEF4
    protected internal virtual void ResetModified();
    // 0x06000004  slot 9  RVA 0x04F4AF30
    protected internal virtual string SerializeSection(System.Configuration.ConfigurationElement parentElement, string name, System.Configuration.ConfigurationSaveMode saveMode);
  }
}

namespace System.Configuration
{
  // token 0x02000003
  public interface ConfigurationElement
  {
    // 0x06000005  slot 4  RVA 0x04F4AD8C
    protected internal virtual System.Configuration.ConfigurationPropertyCollection get_Properties();
    // 0x06000006  slot 5  RVA 0x04F4ADC8
    protected internal virtual bool IsModified();
    // 0x06000007  slot 6  RVA 0x04F4AE04
    protected internal virtual void Reset(System.Configuration.ConfigurationElement parentElement);
    // 0x06000008  slot 7  RVA 0x04F4AE40
    protected internal virtual void ResetModified();
    // 0x17000001
    public T Properties { get; set; }
  }
}

namespace System.Configuration
{
  // token 0x02000004
  public interface ConfigurationElementCollection : System.Configuration.ConfigurationElement
  {
  }
}

namespace System.Configuration
{
  // token 0x02000005
  public sealed enum ConfigurationSaveMode
  {
    // 0x04000001
    int value__;
    // 0x04000002
    System.Configuration.ConfigurationSaveMode Full;
    // 0x04000003
    System.Configuration.ConfigurationSaveMode Minimal;
    // 0x04000004
    System.Configuration.ConfigurationSaveMode Modified;
  }
}

namespace System.Configuration
{
  // token 0x02000006
  public class ConfigurationPropertyCollection
  {
  }
}

namespace System.Configuration
{
  // token 0x02000007
  public sealed class ConfigurationCollectionAttribute : System.Attribute
  {
    // 0x06000009  slot 65535  RVA 0x04F4AD88
    public void .ctor(System.Type itemType);
  }
}

namespace System.Configuration
{
  // token 0x02000008
  public class ConfigurationSectionGroup
  {
  }
}

namespace System.Configuration
{
  // token 0x02000009
  public sealed class IgnoreSection : System.Configuration.ConfigurationSection
  {
    // 0x0600000A  slot 65535  RVA 0x04F4AF6C
    public void .ctor();
    // 0x0600000B  slot 4  RVA 0x04F4AFA8
    protected internal virtual System.Configuration.ConfigurationPropertyCollection get_Properties();
    // 0x0600000C  slot 8  RVA 0x04F4AFE4
    protected internal virtual void DeserializeSection(System.Xml.XmlReader xmlReader);
    // 0x0600000D  slot 5  RVA 0x04F4B020
    protected internal virtual bool IsModified();
    // 0x0600000E  slot 6  RVA 0x04F4B05C
    protected internal virtual void Reset(System.Configuration.ConfigurationElement parentSection);
    // 0x0600000F  slot 7  RVA 0x04F4B098
    protected internal virtual void ResetModified();
    // 0x06000010  slot 9  RVA 0x04F4B0D4
    protected internal virtual string SerializeSection(System.Configuration.ConfigurationElement parentSection, string name, System.Configuration.ConfigurationSaveMode saveMode);
    // 0x17000002
    public T Properties { get; set; }
  }
}

namespace Unity
{
  // token 0x0200000A
  internal sealed class ThrowStub : System.ObjectDisposedException
  {
    // 0x06000011  slot 65535  RVA 0x04F4B110
    public static void ThrowNotSupportedException();
  }
}