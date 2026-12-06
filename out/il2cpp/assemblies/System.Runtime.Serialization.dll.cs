// System.Runtime.Serialization.dll (6 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace System.Runtime.Serialization
{
  // token 0x02000002
  public sealed class DataContractAttribute : System.Attribute
  {
    // 0x04000001
    bool isReference;
    // 0x06000001  slot 65535  RVA 0x04F4C2CC
    public bool get_IsReference();
    // 0x17000001
    public T IsReference { get; set; }
  }
}

namespace System.Runtime.Serialization
{
  // token 0x02000003
  public sealed class DataMemberAttribute : System.Attribute
  {
    // 0x04000002
    string name;
    // 0x04000003
    int order;
    // 0x04000004
    bool isRequired;
    // 0x04000005
    bool emitDefaultValue;
    // 0x06000002  slot 65535  RVA 0x04F4C2D4
    public string get_Name();
    // 0x06000003  slot 65535  RVA 0x04F4C2DC
    public int get_Order();
    // 0x06000004  slot 65535  RVA 0x04F4C2E4
    public bool get_IsRequired();
    // 0x06000005  slot 65535  RVA 0x04F4C2EC
    public bool get_EmitDefaultValue();
    // 0x17000002
    public T Name { get; set; }
    // 0x17000003
    public T Order { get; set; }
    // 0x17000004
    public T IsRequired { get; set; }
    // 0x17000005
    public T EmitDefaultValue { get; set; }
  }
}

namespace System.Runtime.Serialization
{
  // token 0x02000004
  public sealed class EnumMemberAttribute : System.Attribute
  {
    // 0x04000006
    string value;
    // 0x06000006  slot 65535  RVA 0x04F4C2F4
    public string get_Value();
    // 0x17000006
    public T Value { get; set; }
  }
}

namespace System.Runtime.Serialization
{
  // token 0x02000005
  public sealed class IgnoreDataMemberAttribute : System.Attribute
  {
  }
}

namespace System.Runtime.Serialization
{
  // token 0x02000006
  public sealed class KnownTypeAttribute : System.Attribute
  {
    // 0x04000007
    System.Type type;
    // 0x06000007  slot 65535  RVA 0x04F4C2FC
    public void .ctor(System.Type type);
  }
}