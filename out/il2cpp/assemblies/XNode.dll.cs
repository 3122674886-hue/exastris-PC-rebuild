// XNode.dll (33 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace Microsoft.CodeAnalysis
{
  // token 0x02000002
  internal sealed class EmbeddedAttribute : System.Attribute
  {
    // 0x06000001  slot 65535  RVA 0x04EB1C34
    public void .ctor();
  }
}

namespace System.Runtime.CompilerServices
{
  // token 0x02000003
  internal sealed class IsUnmanagedAttribute : System.Attribute
  {
    // 0x06000002  slot 65535  RVA 0x04EB1C44
    public void .ctor();
  }
}

  // token 0x02000005
  public sealed enum ShowBackingValue
  {
    // 0x04000005
    int value__;
    // 0x04000006
    ShowBackingValue Never;
    // 0x04000007
    ShowBackingValue Unconnected;
    // 0x04000008
    ShowBackingValue Always;
  }

  // token 0x02000006
  public sealed enum ConnectionType
  {
    // 0x04000009
    int value__;
    // 0x0400000A
    ConnectionType Multiple;
    // 0x0400000B
    ConnectionType Override;
  }

  // token 0x02000007
  public sealed enum TypeConstraint
  {
    // 0x0400000C
    int value__;
    // 0x0400000D
    TypeConstraint None;
    // 0x0400000E
    TypeConstraint Inherited;
    // 0x0400000F
    TypeConstraint Strict;
    // 0x04000010
    TypeConstraint InheritedInverse;
    // 0x04000011
    TypeConstraint InheritedAny;
  }

  // token 0x02000008
  public class InputAttribute : System.Attribute
  {
    // 0x04000012
    ShowBackingValue backingValue;
    // 0x04000013
    ConnectionType connectionType;
    // 0x04000014
    bool dynamicPortList;
    // 0x04000015
    TypeConstraint typeConstraint;
    // 0x06000029  slot 65535  RVA 0x04EB8C44
    public void .ctor(ShowBackingValue backingValue, ConnectionType connectionType, TypeConstraint typeConstraint, bool dynamicPortList);
  }

  // token 0x02000009
  public class OutputAttribute : System.Attribute
  {
    // 0x04000016
    ShowBackingValue backingValue;
    // 0x04000017
    ConnectionType connectionType;
    // 0x04000018
    bool dynamicPortList;
    // 0x04000019
    TypeConstraint typeConstraint;
    // 0x0600002A  slot 65535  RVA 0x04EB9214
    public void .ctor(ShowBackingValue backingValue, ConnectionType connectionType, TypeConstraint typeConstraint, bool dynamicPortList);
  }

  // token 0x0200000A
  public class CreateNodeMenuAttribute : System.Attribute
  {
    // 0x0400001A
    string menuName;
    // 0x0400001B
    int order;
    // 0x0600002B  slot 65535  RVA 0x04EB8C14
    public void .ctor(string menuName);
  }

  // token 0x0200000B
  public class NodeTintAttribute : System.Attribute
  {
    // 0x0400001C
    UnityEngine.Color color;
    // 0x0600002C  slot 65535  RVA 0x04EB9174
    public void .ctor(byte r, byte g, byte b);
  }

  // token 0x0200000C
  public class NodeWidthAttribute : System.Attribute
  {
    // 0x0400001D
    int width;
    // 0x0600002D  slot 65535  RVA 0x04EB91E8
    public void .ctor(int width);
  }

  // token 0x0200000D
  private class NodePortDictionary : System.Collections.Generic.Dictionary<string, XNode.NodePort>
  {
    // 0x0400001E
    System.Collections.Generic.List<string> keys;
    // 0x0400001F
    System.Collections.Generic.List<XNode.NodePort> values;
    // 0x0600002E  slot 39  RVA 0x04EB8C98
    public virtual sealed void OnBeforeSerialize();
    // 0x0600002F  slot 40  RVA 0x04EB8E70
    public virtual sealed void OnAfterDeserialize();
    // 0x06000030  slot 65535  RVA 0x04EB3C14
    public void .ctor();
  }

  // token 0x0200000E
  private sealed class <get_Ports>d__16
  {
    // 0x04000020
    int <>1__state;
    // 0x04000021
    XNode.NodePort <>2__current;
    // 0x04000022
    int <>l__initialThreadId;
    // 0x04000023
    XNode.Node <>4__this;
    // 0x04000024
    Enumerator<string, XNode.NodePort> <>7__wrap1;
    // 0x06000031  slot 65535  RVA 0x04EB23D4
    public void .ctor(int <>1__state);
    // 0x06000032  slot 7  RVA 0x04EB890C
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000033  slot 8  RVA 0x04EB897C
    private virtual sealed bool MoveNext();
    // 0x06000034  slot 65535  RVA 0x04EB8928
    private void <>m__Finally1();
    // 0x06000035  slot 6  RVA 0x04EB8B18
    private virtual sealed XNode.NodePort System.Collections.Generic.IEnumerator<XNode.NodePort>.get_Current();
    // 0x06000036  slot 10  RVA 0x04EB8B20
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000037  slot 9  RVA 0x04EB8B60
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x06000038  slot 4  RVA 0x04EB8B68
    private virtual sealed System.Collections.Generic.IEnumerator<XNode.NodePort> System.Collections.Generic.IEnumerable<XNode.NodePort>.GetEnumerator();
    // 0x06000039  slot 5  RVA 0x04EB8C10
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x1700000A
    public T System.Collections.Generic.IEnumerator<XNode.NodePort>.Current { get; set; }
    // 0x1700000B
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x0200000F
  private sealed class <get_Outputs>d__18
  {
    // 0x04000025
    int <>1__state;
    // 0x04000026
    XNode.NodePort <>2__current;
    // 0x04000027
    int <>l__initialThreadId;
    // 0x04000028
    XNode.Node <>4__this;
    // 0x04000029
    System.Collections.Generic.IEnumerator<XNode.NodePort> <>7__wrap1;
    // 0x0600003A  slot 65535  RVA 0x04EB2488
    public void .ctor(int <>1__state);
    // 0x0600003B  slot 7  RVA 0x04EB8490
    private virtual sealed void System.IDisposable.Dispose();
    // 0x0600003C  slot 8  RVA 0x04EB8568
    private virtual sealed bool MoveNext();
    // 0x0600003D  slot 65535  RVA 0x04EB84AC
    private void <>m__Finally1();
    // 0x0600003E  slot 6  RVA 0x04EB8810
    private virtual sealed XNode.NodePort System.Collections.Generic.IEnumerator<XNode.NodePort>.get_Current();
    // 0x0600003F  slot 10  RVA 0x04EB8818
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000040  slot 9  RVA 0x04EB8858
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x06000041  slot 4  RVA 0x04EB8860
    private virtual sealed System.Collections.Generic.IEnumerator<XNode.NodePort> System.Collections.Generic.IEnumerable<XNode.NodePort>.GetEnumerator();
    // 0x06000042  slot 5  RVA 0x04EB8908
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x1700000C
    public T System.Collections.Generic.IEnumerator<XNode.NodePort>.Current { get; set; }
    // 0x1700000D
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x02000010
  private sealed class <get_Inputs>d__20
  {
    // 0x0400002A
    int <>1__state;
    // 0x0400002B
    XNode.NodePort <>2__current;
    // 0x0400002C
    int <>l__initialThreadId;
    // 0x0400002D
    XNode.Node <>4__this;
    // 0x0400002E
    System.Collections.Generic.IEnumerator<XNode.NodePort> <>7__wrap1;
    // 0x06000043  slot 65535  RVA 0x04EB253C
    public void .ctor(int <>1__state);
    // 0x06000044  slot 7  RVA 0x04EB8018
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000045  slot 8  RVA 0x04EB80F0
    private virtual sealed bool MoveNext();
    // 0x06000046  slot 65535  RVA 0x04EB8034
    private void <>m__Finally1();
    // 0x06000047  slot 6  RVA 0x04EB8394
    private virtual sealed XNode.NodePort System.Collections.Generic.IEnumerator<XNode.NodePort>.get_Current();
    // 0x06000048  slot 10  RVA 0x04EB839C
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000049  slot 9  RVA 0x04EB83DC
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x0600004A  slot 4  RVA 0x04EB83E4
    private virtual sealed System.Collections.Generic.IEnumerator<XNode.NodePort> System.Collections.Generic.IEnumerable<XNode.NodePort>.GetEnumerator();
    // 0x0600004B  slot 5  RVA 0x04EB848C
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x1700000E
    public T System.Collections.Generic.IEnumerator<XNode.NodePort>.Current { get; set; }
    // 0x1700000F
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x02000011
  private sealed class <get_DynamicPorts>d__22
  {
    // 0x0400002F
    int <>1__state;
    // 0x04000030
    XNode.NodePort <>2__current;
    // 0x04000031
    int <>l__initialThreadId;
    // 0x04000032
    XNode.Node <>4__this;
    // 0x04000033
    System.Collections.Generic.IEnumerator<XNode.NodePort> <>7__wrap1;
    // 0x0600004C  slot 65535  RVA 0x04EB2574
    public void .ctor(int <>1__state);
    // 0x0600004D  slot 7  RVA 0x04EB7BA0
    private virtual sealed void System.IDisposable.Dispose();
    // 0x0600004E  slot 8  RVA 0x04EB7C78
    private virtual sealed bool MoveNext();
    // 0x0600004F  slot 65535  RVA 0x04EB7BBC
    private void <>m__Finally1();
    // 0x06000050  slot 6  RVA 0x04EB7F1C
    private virtual sealed XNode.NodePort System.Collections.Generic.IEnumerator<XNode.NodePort>.get_Current();
    // 0x06000051  slot 10  RVA 0x04EB7F24
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000052  slot 9  RVA 0x04EB7F64
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x06000053  slot 4  RVA 0x04EB7F6C
    private virtual sealed System.Collections.Generic.IEnumerator<XNode.NodePort> System.Collections.Generic.IEnumerable<XNode.NodePort>.GetEnumerator();
    // 0x06000054  slot 5  RVA 0x04EB8014
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x17000010
    public T System.Collections.Generic.IEnumerator<XNode.NodePort>.Current { get; set; }
    // 0x17000011
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x02000012
  private sealed class <get_DynamicOutputs>d__24
  {
    // 0x04000034
    int <>1__state;
    // 0x04000035
    XNode.NodePort <>2__current;
    // 0x04000036
    int <>l__initialThreadId;
    // 0x04000037
    XNode.Node <>4__this;
    // 0x04000038
    System.Collections.Generic.IEnumerator<XNode.NodePort> <>7__wrap1;
    // 0x06000055  slot 65535  RVA 0x04EB25AC
    public void .ctor(int <>1__state);
    // 0x06000056  slot 7  RVA 0x04EB7710
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000057  slot 8  RVA 0x04EB77E8
    private virtual sealed bool MoveNext();
    // 0x06000058  slot 65535  RVA 0x04EB772C
    private void <>m__Finally1();
    // 0x06000059  slot 6  RVA 0x04EB7AA4
    private virtual sealed XNode.NodePort System.Collections.Generic.IEnumerator<XNode.NodePort>.get_Current();
    // 0x0600005A  slot 10  RVA 0x04EB7AAC
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x0600005B  slot 9  RVA 0x04EB7AEC
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x0600005C  slot 4  RVA 0x04EB7AF4
    private virtual sealed System.Collections.Generic.IEnumerator<XNode.NodePort> System.Collections.Generic.IEnumerable<XNode.NodePort>.GetEnumerator();
    // 0x0600005D  slot 5  RVA 0x04EB7B9C
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x17000012
    public T System.Collections.Generic.IEnumerator<XNode.NodePort>.Current { get; set; }
    // 0x17000013
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x02000013
  private sealed class <get_DynamicInputs>d__26
  {
    // 0x04000039
    int <>1__state;
    // 0x0400003A
    XNode.NodePort <>2__current;
    // 0x0400003B
    int <>l__initialThreadId;
    // 0x0400003C
    XNode.Node <>4__this;
    // 0x0400003D
    System.Collections.Generic.IEnumerator<XNode.NodePort> <>7__wrap1;
    // 0x0600005E  slot 65535  RVA 0x04EB25E4
    public void .ctor(int <>1__state);
    // 0x0600005F  slot 7  RVA 0x04EB7284
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000060  slot 8  RVA 0x04EB735C
    private virtual sealed bool MoveNext();
    // 0x06000061  slot 65535  RVA 0x04EB72A0
    private void <>m__Finally1();
    // 0x06000062  slot 6  RVA 0x04EB7614
    private virtual sealed XNode.NodePort System.Collections.Generic.IEnumerator<XNode.NodePort>.get_Current();
    // 0x06000063  slot 10  RVA 0x04EB761C
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000064  slot 9  RVA 0x04EB765C
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x06000065  slot 4  RVA 0x04EB7664
    private virtual sealed System.Collections.Generic.IEnumerator<XNode.NodePort> System.Collections.Generic.IEnumerable<XNode.NodePort>.GetEnumerator();
    // 0x06000066  slot 5  RVA 0x04EB770C
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x17000014
    public T System.Collections.Generic.IEnumerator<XNode.NodePort>.Current { get; set; }
    // 0x17000015
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace XNode
{
  // token 0x02000004
  public interface Node : UnityEngine.ScriptableObject
  {
    // 0x04000001
    XNode.NodeGraph graph;
    // 0x04000002
    UnityEngine.Vector2 position;
    // 0x04000003
    NodePortDictionary ports;
    // 0x04000004
    XNode.NodeGraph graphHotfix;
    // 0x06000003  slot 65535  RVA 0x04EB1C4C
    public System.Collections.Generic.IEnumerable<XNode.NodePort> get_InstancePorts();
    // 0x06000004  slot 65535  RVA 0x04EB1CCC
    public System.Collections.Generic.IEnumerable<XNode.NodePort> get_InstanceOutputs();
    // 0x06000005  slot 65535  RVA 0x04EB1D4C
    public System.Collections.Generic.IEnumerable<XNode.NodePort> get_InstanceInputs();
    // 0x06000006  slot 65535  RVA 0x04EB1DCC
    public XNode.NodePort AddInstanceInput(System.Type type, ConnectionType connectionType, TypeConstraint typeConstraint, string fieldName);
    // 0x06000007  slot 65535  RVA 0x04EB1DF4
    public XNode.NodePort AddInstanceOutput(System.Type type, ConnectionType connectionType, TypeConstraint typeConstraint, string fieldName);
    // 0x06000008  slot 65535  RVA 0x04EB1E1C
    private XNode.NodePort AddInstancePort(System.Type type, IO direction, ConnectionType connectionType, TypeConstraint typeConstraint, string fieldName);
    // 0x06000009  slot 65535  RVA 0x04EB204C
    public void RemoveInstancePort(string fieldName);
    // 0x0600000A  slot 65535  RVA 0x04EB20F8
    public void RemoveInstancePort(XNode.NodePort port);
    // 0x0600000B  slot 65535  RVA 0x04EB21F0
    public void ClearInstancePorts();
    // 0x0600000C  slot 65535  RVA 0x04EB2358
    public System.Collections.Generic.IEnumerable<XNode.NodePort> get_Ports();
    // 0x0600000D  slot 65535  RVA 0x04EB240C
    public System.Collections.Generic.IEnumerable<XNode.NodePort> get_Outputs();
    // 0x0600000E  slot 65535  RVA 0x04EB24C0
    public System.Collections.Generic.IEnumerable<XNode.NodePort> get_Inputs();
    // 0x0600000F  slot 65535  RVA 0x04EB1C50
    public System.Collections.Generic.IEnumerable<XNode.NodePort> get_DynamicPorts();
    // 0x06000010  slot 65535  RVA 0x04EB1CD0
    public System.Collections.Generic.IEnumerable<XNode.NodePort> get_DynamicOutputs();
    // 0x06000011  slot 65535  RVA 0x04EB1D50
    public System.Collections.Generic.IEnumerable<XNode.NodePort> get_DynamicInputs();
    // 0x06000012  slot 65535  RVA 0x04EB261C
    protected void OnEnable();
    // 0x06000013  slot 65535  RVA 0x04EB26E4
    public void UpdatePorts();
    // 0x06000014  slot 4  RVA 0x04EB3160
    protected virtual void Init();
    // 0x06000015  slot 65535  RVA 0x04EB3164
    public void VerifyConnections();
    // 0x06000016  slot 65535  RVA 0x04EB1DE0
    public XNode.NodePort AddDynamicInput(System.Type type, ConnectionType connectionType, TypeConstraint typeConstraint, string fieldName);
    // 0x06000017  slot 65535  RVA 0x04EB1E08
    public XNode.NodePort AddDynamicOutput(System.Type type, ConnectionType connectionType, TypeConstraint typeConstraint, string fieldName);
    // 0x06000018  slot 65535  RVA 0x04EB1E20
    private XNode.NodePort AddDynamicPort(System.Type type, IO direction, ConnectionType connectionType, TypeConstraint typeConstraint, string fieldName);
    // 0x06000019  slot 65535  RVA 0x04EB2050
    public void RemoveDynamicPort(string fieldName);
    // 0x0600001A  slot 65535  RVA 0x04EB20FC
    public void RemoveDynamicPort(XNode.NodePort port);
    // 0x0600001B  slot 65535  RVA 0x04EB21F4
    public void ClearDynamicPorts();
    // 0x0600001C  slot 65535  RVA 0x04EB3850
    public XNode.NodePort GetOutputPort(string fieldName);
    // 0x0600001D  slot 65535  RVA 0x04EB3874
    public XNode.NodePort GetInputPort(string fieldName);
    // 0x0600001E  slot 65535  RVA 0x04EB3734
    public XNode.NodePort GetPort(string fieldName);
    // 0x0600001F  slot 65535  RVA 0x04EB3600
    public bool HasPort(string fieldName);
    // 0x06000020  slot 65535  no body
    public T GetInputValue(string fieldName, T fallback);
    // 0x06000021  slot 65535  no body
    public T GetUnmanagedInputValue(string fieldName, T fallback);
    // 0x06000022  slot 65535  no body
    public T[] GetInputValues(string fieldName, T[] fallback);
    // 0x06000023  slot 5  RVA 0x04EB3898
    public virtual object GetValue(XNode.NodePort port);
    // 0x06000024  slot 6  no body
    public virtual T GetUnmanagedValue(XNode.NodePort port);
    // 0x06000025  slot 7  RVA 0x04EB3958
    public virtual void OnCreateConnection(XNode.NodePort from, XNode.NodePort to);
    // 0x06000026  slot 8  RVA 0x04EB395C
    public virtual void OnRemoveConnection(XNode.NodePort port);
    // 0x06000027  slot 65535  RVA 0x04EB3960
    public void ClearConnections();
    // 0x06000028  slot 65535  RVA 0x04EB0DE8
    protected void .ctor();
    // 0x17000001
    public T InstancePorts { get; set; }
    // 0x17000002
    public T InstanceOutputs { get; set; }
    // 0x17000003
    public T InstanceInputs { get; set; }
    // 0x17000004
    public T Ports { get; set; }
    // 0x17000005
    public T Outputs { get; set; }
    // 0x17000006
    public T Inputs { get; set; }
    // 0x17000007
    public TProcessor DynamicPorts { get; set; }
    // 0x17000008
    public ArrayType DynamicOutputs { get; set; }
    // 0x17000009
    public FieldType DynamicInputs { get; set; }
  }
}

  // token 0x02000015
  private class PortDataCache : System.Collections.Generic.Dictionary<System.Type, System.Collections.Generic.List<XNode.NodePort>>
  {
    // 0x04000040
    System.Collections.Generic.List<System.Type> keys;
    // 0x04000041
    System.Collections.Generic.List<System.Collections.Generic.List<XNode.NodePort>> values;
    // 0x0600006E  slot 39  RVA 0x04EB95F0
    public virtual sealed void OnBeforeSerialize();
    // 0x0600006F  slot 40  RVA 0x04EB97C8
    public virtual sealed void OnAfterDeserialize();
    // 0x06000070  slot 65535  RVA 0x04EB4FB0
    public void .ctor();
  }

  // token 0x02000016
  private sealed class <>c
  {
    // 0x04000042
    <>c <>9;
    // 0x04000043
    System.Func<object, bool> <>9__6_0;
    // 0x04000044
    System.Func<object, bool> <>9__9_0;
    // 0x04000045
    System.Func<object, bool> <>9__9_1;
    // 0x04000046
    System.Func<object, bool> <>9__9_2;
    // 0x06000071  slot 65535  RVA 0x04EB9268
    private static void .cctor();
    // 0x06000072  slot 65535  RVA 0x04EB92C8
    public void .ctor();
    // 0x06000073  slot 65535  RVA 0x04EB92D0
    internal bool <IsDynamicListPort>b__6_0(object x);
    // 0x06000074  slot 65535  RVA 0x04EB93BC
    internal bool <CachePorts>b__9_0(object x);
    // 0x06000075  slot 65535  RVA 0x04EB9438
    internal bool <CachePorts>b__9_1(object x);
    // 0x06000076  slot 65535  RVA 0x04EB94B4
    internal bool <CachePorts>b__9_2(object x);
  }

  // token 0x02000017
  private sealed class <>c__DisplayClass7_0
  {
    // 0x04000047
    System.Type baseType;
    // 0x04000048
    System.Func<System.Type, bool> <>9__0;
    // 0x06000077  slot 65535  RVA 0x04EB4FA8
    public void .ctor();
    // 0x06000078  slot 65535  RVA 0x04EB9530
    internal bool <BuildCache>b__0(System.Type t);
  }

  // token 0x02000018
  private sealed class <>c__DisplayClass8_0
  {
    // 0x04000049
    System.Reflection.FieldInfo parentField;
    // 0x06000079  slot 65535  RVA 0x04EB5D40
    public void .ctor();
    // 0x0600007A  slot 65535  RVA 0x04EB9590
    internal bool <GetNodeFields>b__0(System.Reflection.FieldInfo x);
  }

namespace XNode
{
  // token 0x02000014
  public sealed interface NodeDataCache
  {
    // 0x0400003E
    PortDataCache portDataCache;
    // 0x0400003F
    System.Collections.Generic.Dictionary<System.Type, System.Collections.Generic.Dictionary<string, string>> formerlySerializedAsCache;
    // 0x06000067  slot 65535  RVA 0x04EB3CE0
    private static bool get_Initialized();
    // 0x06000068  slot 65535  RVA 0x04EB26EC
    public static void UpdatePorts(XNode.Node node, System.Collections.Generic.Dictionary<string, XNode.NodePort> ports);
    // 0x06000069  slot 65535  RVA 0x04EB4E70
    private static System.Type GetBackingValueType(System.Type portValType);
    // 0x0600006A  slot 65535  RVA 0x04EB42C0
    private static bool IsDynamicListPort(XNode.NodePort port);
    // 0x0600006B  slot 65535  RVA 0x04EB3D34
    private static void BuildCache();
    // 0x0600006C  slot 65535  RVA 0x04EB5AA4
    public static System.Collections.Generic.List<System.Reflection.FieldInfo> GetNodeFields(System.Type nodeType);
    // 0x0600006D  slot 65535  RVA 0x04EB507C
    private static void CachePorts(System.Type nodeType);
    // 0x17000016
    public T Initialized { get; set; }
  }
}

namespace XNode
{
  // token 0x02000019
  public interface NodeGraph : UnityEngine.ScriptableObject
  {
    // 0x0400004A
    System.Collections.Generic.List<XNode.Node> nodes;
    // 0x0600007B  slot 65535  no body
    public T AddNode();
    // 0x0600007C  slot 4  RVA 0x04EB5FB4
    public virtual XNode.Node AddNode(System.Type type);
    // 0x0600007D  slot 5  RVA 0x04EB6084
    public virtual XNode.Node CopyNode(XNode.Node original);
    // 0x0600007E  slot 6  RVA 0x04EB616C
    public virtual void RemoveNode(XNode.Node node);
    // 0x0600007F  slot 7  RVA 0x04EB6230
    public virtual void Clear();
    // 0x06000080  slot 8  RVA 0x04EB632C
    public virtual XNode.NodeGraph Copy();
    // 0x06000081  slot 9  RVA 0x04EB6A1C
    protected virtual void OnDestroy();
    // 0x06000082  slot 65535  RVA 0x04EB6A28
    protected void .ctor();
  }
}

  // token 0x0200001B
  public sealed enum IO
  {
    // 0x04000054
    int value__;
    // 0x04000055
    IO Input;
    // 0x04000056
    IO Output;
  }

  // token 0x0200001C
  private class PortConnection
  {
    // 0x04000057
    string fieldName;
    // 0x04000058
    XNode.Node node;
    // 0x04000059
    XNode.NodePort port;
    // 0x0400005A
    System.Collections.Generic.List<UnityEngine.Vector2> reroutePoints;
    // 0x060000A7  slot 65535  RVA 0x04EB6AEC
    public XNode.NodePort get_Port();
    // 0x060000A8  slot 65535  RVA 0x04EB6E68
    public void .ctor(XNode.NodePort port);
    // 0x060000A9  slot 65535  RVA 0x04EB9970
    private XNode.NodePort GetPort();
    // 0x17000024
    public T Port { get; set; }
  }

namespace XNode
{
  // token 0x0200001A
  public class NodePort
  {
    // 0x0400004B
    System.Type valueType;
    // 0x0400004C
    string _fieldName;
    // 0x0400004D
    XNode.Node _node;
    // 0x0400004E
    string _typeQualifiedName;
    // 0x0400004F
    System.Collections.Generic.List<PortConnection> connections;
    // 0x04000050
    IO _direction;
    // 0x04000051
    ConnectionType _connectionType;
    // 0x04000052
    TypeConstraint _typeConstraint;
    // 0x04000053
    bool _dynamic;
    // 0x06000083  slot 65535  RVA 0x04EB6AA0
    public int get_ConnectionCount();
    // 0x06000084  slot 65535  RVA 0x04EB1260
    public XNode.NodePort get_Connection();
    // 0x06000085  slot 65535  RVA 0x04EB6B1C
    public IO get_direction();
    // 0x06000086  slot 65535  RVA 0x04EB6B24
    internal void set_direction(IO value);
    // 0x06000087  slot 65535  RVA 0x04EB6B2C
    public ConnectionType get_connectionType();
    // 0x06000088  slot 65535  RVA 0x04EB6B34
    internal void set_connectionType(ConnectionType value);
    // 0x06000089  slot 65535  RVA 0x04EB6B3C
    public TypeConstraint get_typeConstraint();
    // 0x0600008A  slot 65535  RVA 0x04EB6B44
    internal void set_typeConstraint(TypeConstraint value);
    // 0x0600008B  slot 65535  RVA 0x04EB6B4C
    public bool get_IsConnected();
    // 0x0600008C  slot 65535  RVA 0x04EB6BA0
    public bool get_IsInput();
    // 0x0600008D  slot 65535  RVA 0x04EB6BB0
    public bool get_IsOutput();
    // 0x0600008E  slot 65535  RVA 0x04EB6BC0
    public string get_fieldName();
    // 0x0600008F  slot 65535  RVA 0x04EB6BC8
    public XNode.Node get_node();
    // 0x06000090  slot 65535  RVA 0x04EB6BD0
    public bool get_IsDynamic();
    // 0x06000091  slot 65535  RVA 0x04EB37B0
    public bool get_IsStatic();
    // 0x06000092  slot 65535  RVA 0x04EB133C
    public System.Type get_ValueType();
    // 0x06000093  slot 65535  RVA 0x04EB4220
    public void set_ValueType(System.Type value);
    // 0x06000094  slot 65535  RVA 0x04EB5D48
    public void .ctor(System.Reflection.FieldInfo fieldInfo);
    // 0x06000095  slot 65535  RVA 0x04EB44C0
    public void .ctor(XNode.NodePort nodePort, XNode.Node node);
    // 0x06000096  slot 65535  RVA 0x04EB3664
    public void .ctor(string fieldName, System.Type type, IO direction, ConnectionType connectionType, TypeConstraint typeConstraint, XNode.Node node);
    // 0x06000097  slot 65535  RVA 0x04EB3418
    public void VerifyConnections();
    // 0x06000098  slot 65535  RVA 0x04EB6BD8
    public object GetOutputValue();
    // 0x06000099  slot 65535  no body
    public T GetUnmanagedOutputValue();
    // 0x0600009A  slot 65535  RVA 0x04EB6C0C
    public object GetInputValue();
    // 0x0600009B  slot 65535  RVA 0x04EB6C2C
    public object[] GetInputValues();
    // 0x0600009C  slot 65535  no body
    public T GetInputValue();
    // 0x0600009D  slot 65535  no body
    public T GetUnmanagedInputValue();
    // 0x0600009E  slot 65535  no body
    public T[] GetInputValues();
    // 0x0600009F  slot 65535  RVA 0x04EB48B4
    public void Connect(XNode.NodePort port);
    // 0x060000A0  slot 65535  RVA 0x04EB413C
    public System.Collections.Generic.List<XNode.NodePort> GetConnections();
    // 0x060000A1  slot 65535  RVA 0x04EB6F0C
    public XNode.NodePort GetConnection(int i);
    // 0x060000A2  slot 65535  RVA 0x04EB6DA4
    public bool IsConnectedTo(XNode.NodePort port);
    // 0x060000A3  slot 65535  RVA 0x04EB458C
    public bool CanConnectTo(XNode.NodePort port);
    // 0x060000A4  slot 65535  RVA 0x04EB70AC
    public void Disconnect(XNode.NodePort port);
    // 0x060000A5  slot 65535  RVA 0x04EB37C0
    public void ClearConnections();
    // 0x060000A6  slot 65535  RVA 0x04EB686C
    public void Redirect(System.Collections.Generic.List<XNode.Node> oldNodes, System.Collections.Generic.List<XNode.Node> newNodes);
    // 0x17000017
    public T ConnectionCount { get; set; }
    // 0x17000018
    public T Connection { get; set; }
    // 0x17000019
    public T direction { get; set; }
    // 0x1700001A
    public T connectionType { get; set; }
    // 0x1700001B
    public T typeConstraint { get; set; }
    // 0x1700001C
    public T IsConnected { get; set; }
    // 0x1700001D
    public T IsInput { get; set; }
    // 0x1700001E
    public T IsOutput { get; set; }
    // 0x1700001F
    public T fieldName { get; set; }
    // 0x17000020
    public TProcessor node { get; set; }
    // 0x17000021
    public ArrayType IsDynamic { get; set; }
    // 0x17000022
    public FieldType IsStatic { get; set; }
    // 0x17000023
    public ReturnType ValueType { get; set; }
  }
}

namespace XNode
{
  // token 0x0200001D
  public class SceneGraph : UnityEngine.MonoBehaviour
  {
    // 0x0400005B
    XNode.NodeGraph graph;
    // 0x060000AA  slot 65535  RVA 0x04EB727C
    public void .ctor();
  }
}

namespace XNode
{
  // token 0x0200001E
  public class SceneGraph`1 : XNode.SceneGraph
  {
    // 0x060000AB  slot 65535  no body
    public T get_graph();
    // 0x060000AC  slot 65535  no body
    public void set_graph(T value);
    // 0x060000AD  slot 65535  no body
    public void .ctor();
    // 0x17000025
    public T graph { get; set; }
  }
}

namespace XNode.CommonNode
{
  // token 0x0200001F
  public class Empty
  {
    // 0x060000AE  slot 65535  RVA 0x04EB1C3C
    public void .ctor();
  }
}

namespace XNode.CommonNode
{
  // token 0x02000020
  public class ConvertNode : XNode.Node
  {
    // 0x0400005C
    XNode.CommonNode.Empty valueIn;
    // 0x0400005D
    XNode.CommonNode.Empty valueOut;
    // 0x060000AF  slot 6  no body
    public virtual T GetUnmanagedValue(XNode.NodePort port);
    // 0x060000B0  slot 65535  RVA 0x04EB0DE4
    public void .ctor();
  }
}

namespace XNode.CommonNode
{
  // token 0x02000021
  public class ConvertNodeTool
  {
    // 0x0400005E
    double m_value;
    // 0x0400005F
    string m_valueStr;
    // 0x04000060
    bool m_isBool;
    // 0x04000061
    bool m_isString;
    // 0x04000062
    UnityEngine.Vector4 m_valueVector;
    // 0x060000B1  slot 65535  RVA 0x04EB0E48
    public static double ConvertNodeValue(XNode.NodePort inputPort);
    // 0x060000B2  slot 65535  RVA 0x04EB1428
    public static UnityEngine.Vector4 ConvertNodeValueV(XNode.NodePort inputPort);
    // 0x060000B3  slot 65535  RVA 0x04EB1698
    public static long ConvertNodeValueToStringAddress(XNode.NodePort inputPort);
  }
}