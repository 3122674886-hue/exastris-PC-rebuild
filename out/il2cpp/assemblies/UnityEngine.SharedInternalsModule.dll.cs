// UnityEngine.SharedInternalsModule.dll (28 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace UnityEngine
{
  // token 0x02000002
  internal sealed class AssetFileNameExtensionAttribute : System.Attribute
  {
    // 0x04000001
    string <preferredExtension>k__BackingField;
    // 0x04000002
    System.Collections.Generic.IEnumerable<string> <otherExtensions>k__BackingField;
    // 0x06000001  slot 65535  RVA 0x04F38868
    public void .ctor(string preferredExtension, string[] otherExtensions);
  }
}

namespace UnityEngine
{
  // token 0x02000003
  internal class ThreadAndSerializationSafeAttribute : System.Attribute
  {
    // 0x06000002  slot 65535  RVA 0x04F39198
    public void .ctor();
  }
}

namespace UnityEngine
{
  // token 0x02000004
  internal class WritableAttribute : System.Attribute
  {
    // 0x06000003  slot 65535  RVA 0x04F392B4
    public void .ctor();
  }
}

namespace UnityEngine
{
  // token 0x02000005
  internal class UnityEngineModuleAssembly : System.Attribute
  {
    // 0x06000004  slot 65535  RVA 0x04F391CC
    public void .ctor();
  }
}

namespace UnityEngine
{
  // token 0x02000006
  internal sealed class NativeClassAttribute : System.Attribute
  {
    // 0x04000003
    string <QualifiedNativeName>k__BackingField;
    // 0x04000004
    string <Declaration>k__BackingField;
    // 0x06000005  slot 65535  RVA 0x04F389B8
    private void set_QualifiedNativeName(string value);
    // 0x06000006  slot 65535  RVA 0x04F389C0
    private void set_Declaration(string value);
    // 0x06000007  slot 65535  RVA 0x04F389C8
    public void .ctor(string qualifiedCppName);
    // 0x06000008  slot 65535  RVA 0x04F38A3C
    public void .ctor(string qualifiedCppName, string declaration);
    // 0x17000001
    public void QualifiedNativeName { get; set; }
    // 0x17000002
    public void Declaration { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000007
  internal sealed class UnityString
  {
    // 0x06000009  slot 65535  RVA 0x04F391D4
    public static string Format(string fmt, object[] args);
  }
}

namespace UnityEngine.Bindings
{
  // token 0x02000008
  internal class VisibleToOtherModulesAttribute : System.Attribute
  {
    // 0x0600000A  slot 65535  RVA 0x04F392A4
    public void .ctor();
    // 0x0600000B  slot 65535  RVA 0x04F392AC
    public void .ctor(string[] modules);
  }
}

namespace UnityEngine.Bindings
{
  // token 0x02000009
  internal class NativeConditionalAttribute : System.Attribute
  {
    // 0x04000005
    string <Condition>k__BackingField;
    // 0x04000006
    bool <Enabled>k__BackingField;
    // 0x0600000C  slot 65535  RVA 0x04F38A74
    public void set_Condition(string value);
    // 0x0600000D  slot 65535  RVA 0x04F38A7C
    public void set_Enabled(bool value);
    // 0x0600000E  slot 65535  RVA 0x04F38A88
    public void .ctor(string condition);
    // 0x17000003
    public void Condition { get; set; }
    // 0x17000004
    public void Enabled { get; set; }
  }
}

namespace UnityEngine.Bindings
{
  // token 0x0200000A
  internal class NativeHeaderAttribute : System.Attribute
  {
    // 0x04000007
    string <Header>k__BackingField;
    // 0x0600000F  slot 7  RVA 0x04F38ABC
    public virtual sealed void set_Header(string value);
    // 0x06000010  slot 65535  RVA 0x04F38AC4
    public void .ctor(string header);
    // 0x17000005
    public void Header { get; set; }
  }
}

namespace UnityEngine.Bindings
{
  // token 0x0200000B
  internal class NativeNameAttribute : System.Attribute
  {
    // 0x04000008
    string <Name>k__BackingField;
    // 0x06000011  slot 7  RVA 0x04F38D0C
    public virtual sealed void set_Name(string value);
    // 0x06000012  slot 65535  RVA 0x04F38D14
    public void .ctor(string name);
    // 0x17000006
    public void Name { get; set; }
  }
}

namespace UnityEngine.Bindings
{
  // token 0x0200000C
  internal sealed class NativeWritableSelfAttribute : System.Attribute
  {
    // 0x04000009
    bool <WritableSelf>k__BackingField;
    // 0x06000013  slot 7  RVA 0x04F39058
    public virtual sealed void set_WritableSelf(bool value);
    // 0x06000014  slot 65535  RVA 0x04F39064
    public void .ctor();
    // 0x17000007
    public void WritableSelf { get; set; }
  }
}

namespace UnityEngine.Bindings
{
  // token 0x0200000D
  internal class NativeMethodAttribute : System.Attribute
  {
    // 0x0400000A
    string <Name>k__BackingField;
    // 0x0400000B
    bool <IsThreadSafe>k__BackingField;
    // 0x0400000C
    bool <IsFreeFunction>k__BackingField;
    // 0x0400000D
    bool <ThrowsException>k__BackingField;
    // 0x0400000E
    bool <HasExplicitThis>k__BackingField;
    // 0x06000015  slot 7  RVA 0x04F38BCC
    public virtual sealed void set_Name(string value);
    // 0x06000016  slot 8  RVA 0x04F38BD4
    public virtual sealed void set_IsThreadSafe(bool value);
    // 0x06000017  slot 9  RVA 0x04F38BE0
    public virtual sealed void set_IsFreeFunction(bool value);
    // 0x06000018  slot 10  RVA 0x04F38BEC
    public virtual sealed void set_ThrowsException(bool value);
    // 0x06000019  slot 11  RVA 0x04F38BF8
    public virtual sealed void set_HasExplicitThis(bool value);
    // 0x0600001A  slot 65535  RVA 0x04F388CC
    public void .ctor();
    // 0x0600001B  slot 65535  RVA 0x04F38C04
    public void .ctor(string name);
    // 0x0600001C  slot 65535  RVA 0x04F388FC
    public void .ctor(string name, bool isFreeFunction);
    // 0x0600001D  slot 65535  RVA 0x04F3895C
    public void .ctor(string name, bool isFreeFunction, bool isThreadSafe);
    // 0x17000008
    public void Name { get; set; }
    // 0x17000009
    public void IsThreadSafe { get; set; }
    // 0x1700000A
    public void IsFreeFunction { get; set; }
    // 0x1700000B
    public void ThrowsException { get; set; }
    // 0x1700000C
    public void HasExplicitThis { get; set; }
  }
}

namespace UnityEngine.Bindings
{
  // token 0x0200000E
  internal sealed enum TargetType
  {
    // 0x0400000F
    int value__;
    // 0x04000010
    UnityEngine.Bindings.TargetType Function;
    // 0x04000011
    UnityEngine.Bindings.TargetType Field;
  }
}

namespace UnityEngine.Bindings
{
  // token 0x0200000F
  internal class NativePropertyAttribute : UnityEngine.Bindings.NativeMethodAttribute
  {
    // 0x04000012
    UnityEngine.Bindings.TargetType <TargetType>k__BackingField;
    // 0x0600001E  slot 65535  RVA 0x04F38E1C
    public void set_TargetType(UnityEngine.Bindings.TargetType value);
    // 0x0600001F  slot 65535  RVA 0x04F38E24
    public void .ctor();
    // 0x06000020  slot 65535  RVA 0x04F38E2C
    public void .ctor(string name);
    // 0x06000021  slot 65535  RVA 0x04F38E30
    public void .ctor(string name, bool isFree, UnityEngine.Bindings.TargetType targetType);
    // 0x1700000D
    public void TargetType { get; set; }
  }
}

namespace UnityEngine.Bindings
{
  // token 0x02000010
  internal sealed enum CodegenOptions
  {
    // 0x04000013
    int value__;
    // 0x04000014
    UnityEngine.Bindings.CodegenOptions Auto;
    // 0x04000015
    UnityEngine.Bindings.CodegenOptions Custom;
    // 0x04000016
    UnityEngine.Bindings.CodegenOptions Force;
  }
}

namespace UnityEngine.Bindings
{
  // token 0x02000011
  internal class NativeAsStructAttribute : System.Attribute
  {
    // 0x06000022  slot 65535  RVA 0x04F389B0
    public void .ctor();
  }
}

namespace UnityEngine.Bindings
{
  // token 0x02000012
  internal class NativeTypeAttribute : System.Attribute
  {
    // 0x04000017
    string <Header>k__BackingField;
    // 0x04000018
    string <IntermediateScriptingStructName>k__BackingField;
    // 0x04000019
    UnityEngine.Bindings.CodegenOptions <CodegenOptions>k__BackingField;
    // 0x06000023  slot 7  RVA 0x04F38EA4
    public virtual sealed void set_Header(string value);
    // 0x06000024  slot 65535  RVA 0x04F38EAC
    public void set_IntermediateScriptingStructName(string value);
    // 0x06000025  slot 8  RVA 0x04F38EB4
    public virtual sealed void set_CodegenOptions(UnityEngine.Bindings.CodegenOptions value);
    // 0x06000026  slot 65535  RVA 0x04F38EBC
    public void .ctor();
    // 0x06000027  slot 65535  RVA 0x04F38EE4
    public void .ctor(UnityEngine.Bindings.CodegenOptions codegenOptions);
    // 0x06000028  slot 65535  RVA 0x04F38F10
    public void .ctor(string header);
    // 0x06000029  slot 65535  RVA 0x04F3901C
    public void .ctor(UnityEngine.Bindings.CodegenOptions codegenOptions, string intermediateStructName);
    // 0x1700000E
    public void Header { get; set; }
    // 0x1700000F
    public void IntermediateScriptingStructName { get; set; }
    // 0x17000010
    public void CodegenOptions { get; set; }
  }
}

namespace UnityEngine.Bindings
{
  // token 0x02000013
  internal class NotNullAttribute : System.Attribute
  {
    // 0x0400001A
    string <Exception>k__BackingField;
    // 0x0600002A  slot 65535  RVA 0x04F39090
    public void set_Exception(string value);
    // 0x0600002B  slot 65535  RVA 0x04F39098
    public void .ctor(string exception);
    // 0x17000011
    public void Exception { get; set; }
  }
}

namespace UnityEngine.Bindings
{
  // token 0x02000014
  internal class FreeFunctionAttribute : UnityEngine.Bindings.NativeMethodAttribute
  {
    // 0x0600002C  slot 65535  RVA 0x04F388A0
    public void .ctor();
    // 0x0600002D  slot 65535  RVA 0x04F388D4
    public void .ctor(string name);
    // 0x0600002E  slot 65535  RVA 0x04F38928
    public void .ctor(string name, bool isThreadSafe);
  }
}

namespace UnityEngine.Bindings
{
  // token 0x02000015
  internal class ThreadSafeAttribute : UnityEngine.Bindings.NativeMethodAttribute
  {
    // 0x0600002F  slot 65535  RVA 0x04F391A0
    public void .ctor();
  }
}

namespace UnityEngine.Bindings
{
  // token 0x02000016
  internal sealed enum StaticAccessorType
  {
    // 0x0400001B
    int value__;
    // 0x0400001C
    UnityEngine.Bindings.StaticAccessorType Dot;
    // 0x0400001D
    UnityEngine.Bindings.StaticAccessorType Arrow;
    // 0x0400001E
    UnityEngine.Bindings.StaticAccessorType DoubleColon;
    // 0x0400001F
    UnityEngine.Bindings.StaticAccessorType ArrowWithDefaultReturnIfNull;
  }
}

namespace UnityEngine.Bindings
{
  // token 0x02000017
  internal class StaticAccessorAttribute : System.Attribute
  {
    // 0x04000020
    string <Name>k__BackingField;
    // 0x04000021
    UnityEngine.Bindings.StaticAccessorType <Type>k__BackingField;
    // 0x06000030  slot 65535  RVA 0x04F39120
    public void set_Name(string value);
    // 0x06000031  slot 65535  RVA 0x04F39128
    public void set_Type(UnityEngine.Bindings.StaticAccessorType value);
    // 0x06000032  slot 65535  RVA 0x04F39130
    internal void .ctor(string name);
    // 0x06000033  slot 65535  RVA 0x04F3915C
    public void .ctor(string name, UnityEngine.Bindings.StaticAccessorType type);
    // 0x17000012
    public void Name { get; set; }
    // 0x17000013
    public void Type { get; set; }
  }
}

namespace UnityEngine.Bindings
{
  // token 0x02000018
  internal class NativeThrowsAttribute : System.Attribute
  {
    // 0x04000022
    bool <ThrowsException>k__BackingField;
    // 0x06000034  slot 7  RVA 0x04F38E6C
    public virtual sealed void set_ThrowsException(bool value);
    // 0x06000035  slot 65535  RVA 0x04F38E78
    public void .ctor();
    // 0x17000014
    public void ThrowsException { get; set; }
  }
}

namespace UnityEngine.Bindings
{
  // token 0x02000019
  internal class IgnoreAttribute : System.Attribute
  {
    // 0x04000023
    bool <DoesNotContributeToSize>k__BackingField;
    // 0x06000036  slot 65535  RVA 0x04F3899C
    public void set_DoesNotContributeToSize(bool value);
    // 0x06000037  slot 65535  RVA 0x04F389A8
    public void .ctor();
    // 0x17000015
    public void DoesNotContributeToSize { get; set; }
  }
}

namespace UnityEngine.Bindings
{
  // token 0x0200001A
  internal class PreventReadOnlyInstanceModificationAttribute : System.Attribute
  {
    // 0x06000038  slot 65535  RVA 0x04F390C4
    public void .ctor();
  }
}

namespace UnityEngine.Scripting
{
  // token 0x0200001B
  internal class UsedByNativeCodeAttribute : System.Attribute
  {
    // 0x04000024
    string <Name>k__BackingField;
    // 0x06000039  slot 65535  RVA 0x04F39268
    public void .ctor();
    // 0x0600003A  slot 65535  RVA 0x04F39270
    public void .ctor(string name);
    // 0x0600003B  slot 65535  RVA 0x04F3929C
    public void set_Name(string value);
    // 0x17000016
    public void Name { get; set; }
  }
}

namespace UnityEngine.Scripting
{
  // token 0x0200001C
  internal class RequiredByNativeCodeAttribute : System.Attribute
  {
    // 0x04000025
    string <Name>k__BackingField;
    // 0x04000026
    bool <Optional>k__BackingField;
    // 0x04000027
    bool <GenerateProxy>k__BackingField;
    // 0x0600003C  slot 65535  RVA 0x04F390CC
    public void .ctor();
    // 0x0600003D  slot 65535  RVA 0x04F390D4
    public void .ctor(string name);
    // 0x0600003E  slot 65535  RVA 0x04F39100
    public void set_Name(string value);
    // 0x0600003F  slot 65535  RVA 0x04F39108
    public void set_Optional(bool value);
    // 0x06000040  slot 65535  RVA 0x04F39114
    public void set_GenerateProxy(bool value);
    // 0x17000017
    public void Name { get; set; }
    // 0x17000018
    public void Optional { get; set; }
    // 0x17000019
    public void GenerateProxy { get; set; }
  }
}