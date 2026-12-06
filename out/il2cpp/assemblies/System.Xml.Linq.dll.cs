// System.Xml.Linq.dll (57 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace System.Xml.Linq
{
  // token 0x02000002
  public sealed class XName
  {
    // 0x04000001
    System.Xml.Linq.XNamespace ns;
    // 0x04000002
    string localName;
    // 0x04000003
    int hashCode;
    // 0x06000001  slot 65535  RVA 0x04E89D78
    internal void .ctor(System.Xml.Linq.XNamespace ns, string localName);
    // 0x06000002  slot 65535  RVA 0x04E89E3C
    public string get_LocalName();
    // 0x06000003  slot 65535  RVA 0x04E89E44
    public System.Xml.Linq.XNamespace get_Namespace();
    // 0x06000004  slot 65535  RVA 0x04E810E8
    public string get_NamespaceName();
    // 0x06000005  slot 3  RVA 0x04E89E4C
    public virtual string ToString();
    // 0x06000006  slot 65535  RVA 0x04E81548
    public static System.Xml.Linq.XName Get(string expandedName);
    // 0x06000007  slot 65535  RVA 0x04E8A348
    public static System.Xml.Linq.XName Get(string localName, string namespaceName);
    // 0x06000008  slot 65535  RVA 0x04E8A378
    public static System.Xml.Linq.XName op_Implicit(string expandedName);
    // 0x06000009  slot 0  RVA 0x04E8A384
    public virtual bool Equals(object obj);
    // 0x0600000A  slot 2  RVA 0x04E8A390
    public virtual int GetHashCode();
    // 0x0600000B  slot 65535  RVA 0x04E823C8
    public static bool op_Equality(System.Xml.Linq.XName left, System.Xml.Linq.XName right);
    // 0x0600000C  slot 65535  RVA 0x04E84B20
    public static bool op_Inequality(System.Xml.Linq.XName left, System.Xml.Linq.XName right);
    // 0x0600000D  slot 4  RVA 0x04E8A398
    private virtual sealed bool System.IEquatable<System.Xml.Linq.XName>.Equals(System.Xml.Linq.XName other);
    // 0x0600000E  slot 5  RVA 0x04E8A3A4
    private virtual sealed void System.Runtime.Serialization.ISerializable.GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x0600000F  slot 65535  RVA 0x04E8A4C0
    internal void .ctor();
    // 0x17000001
    public T LocalName { get; set; }
    // 0x17000002
    public T Namespace { get; set; }
    // 0x17000003
    public T NamespaceName { get; set; }
  }
}

namespace System.Xml.Linq
{
  // token 0x02000003
  internal sealed class NameSerializer
  {
    // 0x04000004
    string expandedName;
    // 0x06000010  slot 65535  RVA 0x04E81484
    private void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x06000011  slot 4  RVA 0x04E81540
    private virtual sealed object System.Runtime.Serialization.IObjectReference.GetRealObject(System.Runtime.Serialization.StreamingContext context);
    // 0x06000012  slot 5  RVA 0x04E816CC
    private virtual sealed void System.Runtime.Serialization.ISerializable.GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
  }
}

namespace System.Xml.Linq
{
  // token 0x02000004
  public sealed class XNamespace
  {
    // 0x04000005
    System.Xml.Linq.XHashtable<System.WeakReference> namespaces;
    // 0x04000006
    System.WeakReference refNone;
    // 0x04000007
    System.WeakReference refXml;
    // 0x04000008
    System.WeakReference refXmlns;
    // 0x04000009
    string namespaceName;
    // 0x0400000A
    int hashCode;
    // 0x0400000B
    System.Xml.Linq.XHashtable<System.Xml.Linq.XName> names;
    // 0x06000013  slot 65535  RVA 0x04E8A4FC
    internal void .ctor(string namespaceName);
    // 0x06000014  slot 65535  RVA 0x04E8A604
    public string get_NamespaceName();
    // 0x06000015  slot 65535  RVA 0x04E85E14
    public System.Xml.Linq.XName GetName(string localName);
    // 0x06000016  slot 3  RVA 0x04E8A60C
    public virtual string ToString();
    // 0x06000017  slot 65535  RVA 0x04E8A2DC
    public static System.Xml.Linq.XNamespace get_None();
    // 0x06000018  slot 65535  RVA 0x04E8A6FC
    public static System.Xml.Linq.XNamespace get_Xml();
    // 0x06000019  slot 65535  RVA 0x04E8A760
    public static System.Xml.Linq.XNamespace get_Xmlns();
    // 0x0600001A  slot 65535  RVA 0x04E81104
    public static System.Xml.Linq.XNamespace Get(string namespaceName);
    // 0x0600001B  slot 65535  RVA 0x04E8A7C4
    public static System.Xml.Linq.XNamespace op_Implicit(string namespaceName);
    // 0x0600001C  slot 0  RVA 0x04E8A7D0
    public virtual bool Equals(object obj);
    // 0x0600001D  slot 2  RVA 0x04E8A7DC
    public virtual int GetHashCode();
    // 0x0600001E  slot 65535  RVA 0x04E81754
    public static bool op_Equality(System.Xml.Linq.XNamespace left, System.Xml.Linq.XNamespace right);
    // 0x0600001F  slot 65535  RVA 0x04E8A7E4
    public static bool op_Inequality(System.Xml.Linq.XNamespace left, System.Xml.Linq.XNamespace right);
    // 0x06000020  slot 65535  RVA 0x04E8A1D0
    internal System.Xml.Linq.XName GetName(string localName, int index, int count);
    // 0x06000021  slot 65535  RVA 0x04E89EE0
    internal static System.Xml.Linq.XNamespace Get(string namespaceName, int index, int count);
    // 0x06000022  slot 65535  RVA 0x04E8A7F0
    private static string ExtractLocalName(System.Xml.Linq.XName n);
    // 0x06000023  slot 65535  RVA 0x04E8A808
    private static string ExtractNamespace(System.WeakReference r);
    // 0x06000024  slot 65535  RVA 0x04E8A614
    private static System.Xml.Linq.XNamespace EnsureNamespace(System.WeakReference refNmsp, string namespaceName);
    // 0x17000004
    public T NamespaceName { get; set; }
    // 0x17000005
    public T None { get; set; }
    // 0x17000006
    public T Xml { get; set; }
    // 0x17000007
    public T Xmlns { get; set; }
  }
}

  // token 0x02000006
  public sealed class ExtractKeyDelegate : System.MulticastDelegate
  {
    // 0x06000028  slot 65535  no body
    public void .ctor(object object, System.IntPtr method);
    // 0x06000029  slot 13  no body
    public virtual string Invoke(TValue value);
    // 0x0600002A  slot 14  no body
    public virtual System.IAsyncResult BeginInvoke(TValue value, System.AsyncCallback callback, object object);
    // 0x0600002B  slot 15  no body
    public virtual string EndInvoke(System.IAsyncResult result);
  }

  // token 0x02000008
  private sealed struct Entry
  {
    // 0x04000011
    TValue Value;
    // 0x04000012
    int HashCode;
    // 0x04000013
    int Next;
  }

  // token 0x02000007
  private sealed class XHashtableState
  {
    // 0x0400000D
    int[] buckets;
    // 0x0400000E
    Entry<TValue>[] entries;
    // 0x0400000F
    int numEntries;
    // 0x04000010
    ExtractKeyDelegate<TValue> extractKey;
    // 0x0600002C  slot 65535  no body
    public void .ctor(ExtractKeyDelegate<TValue> extractKey, int capacity);
    // 0x0600002D  slot 65535  no body
    public XHashtableState<TValue> Resize();
    // 0x0600002E  slot 65535  no body
    public bool TryGetValue(string key, int index, int count, TValue value);
    // 0x0600002F  slot 65535  no body
    public bool TryAdd(TValue value, TValue newValue);
    // 0x06000030  slot 65535  no body
    private bool FindEntry(int hashCode, string key, int index, int count, int entryIndex);
    // 0x06000031  slot 65535  no body
    private static int ComputeHashCode(string key, int index, int count);
  }

namespace System.Xml.Linq
{
  // token 0x02000005
  internal sealed class XHashtable`1
  {
    // 0x0400000C
    XHashtableState<TValue> state;
    // 0x06000025  slot 65535  no body
    public void .ctor(ExtractKeyDelegate<TValue> extractKey, int capacity);
    // 0x06000026  slot 65535  no body
    public bool TryGetValue(string key, int index, int count, TValue value);
    // 0x06000027  slot 65535  no body
    public TValue Add(TValue value);
  }
}

  // token 0x0200000A
  private sealed class <Annotations>d__16`1
  {
    // 0x04000016
    int <>1__state;
    // 0x04000017
    T <>2__current;
    // 0x04000018
    int <>l__initialThreadId;
    // 0x04000019
    System.Xml.Linq.XObject <>4__this;
    // 0x0400001A
    object[] <a>5__1;
    // 0x0400001B
    int <i>5__2;
    // 0x06000044  slot 65535  no body
    public void .ctor(int <>1__state);
    // 0x06000045  slot 7  no body
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000046  slot 8  no body
    private virtual sealed bool MoveNext();
    // 0x06000047  slot 6  no body
    private virtual sealed T System.Collections.Generic.IEnumerator<T>.get_Current();
    // 0x06000048  slot 10  no body
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000049  slot 9  no body
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x0600004A  slot 4  no body
    private virtual sealed System.Collections.Generic.IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator();
    // 0x0600004B  slot 5  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x1700000E
    public T System.Collections.Generic.IEnumerator<T>.Current { get; set; }
    // 0x1700000F
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace System.Xml.Linq
{
  // token 0x02000009
  public interface XObject
  {
    // 0x04000014
    System.Xml.Linq.XContainer parent;
    // 0x04000015
    object annotations;
    // 0x06000032  slot 65535  RVA 0x04E823C0
    internal void .ctor();
    // 0x06000033  slot 65535  RVA 0x04E86F08
    public string get_BaseUri();
    // 0x06000034  slot 7  no body
    public virtual System.Xml.XmlNodeType get_NodeType();
    // 0x06000035  slot 65535  RVA 0x04E8ADE8
    public System.Xml.Linq.XElement get_Parent();
    // 0x06000036  slot 65535  RVA 0x04E88E68
    public void AddAnnotation(object annotation);
    // 0x06000037  slot 65535  RVA 0x04E8AE68
    public object Annotation(System.Type type);
    // 0x06000038  slot 65535  no body
    public T Annotation();
    // 0x06000039  slot 65535  no body
    public System.Collections.Generic.IEnumerable<T> Annotations();
    // 0x0600003A  slot 4  RVA 0x04E8AFF8
    private virtual sealed bool System.Xml.IXmlLineInfo.HasLineInfo();
    // 0x0600003B  slot 5  RVA 0x04E8B050
    private virtual sealed int System.Xml.IXmlLineInfo.get_LineNumber();
    // 0x0600003C  slot 6  RVA 0x04E8B0A8
    private virtual sealed int System.Xml.IXmlLineInfo.get_LinePosition();
    // 0x0600003D  slot 65535  RVA 0x04E86EB0
    internal bool get_HasBaseUri();
    // 0x0600003E  slot 65535  RVA 0x04E82CBC
    internal bool NotifyChanged(object sender, System.Xml.Linq.XObjectChangeEventArgs e);
    // 0x0600003F  slot 65535  RVA 0x04E82BFC
    internal bool NotifyChanging(object sender, System.Xml.Linq.XObjectChangeEventArgs e);
    // 0x06000040  slot 65535  RVA 0x04E86D58
    internal void SetBaseUri(string baseUri);
    // 0x06000041  slot 65535  RVA 0x04E86DC8
    internal void SetLineInfo(int lineNumber, int linePosition);
    // 0x06000042  slot 65535  RVA 0x04E841FC
    internal bool SkipNotify();
    // 0x06000043  slot 65535  RVA 0x04E8A914
    internal System.Xml.Linq.SaveOptions GetSaveOptionsFromAnnotations();
    // 0x17000008
    public T BaseUri { get; set; }
    // 0x17000009
    public T NodeType { get; set; }
    // 0x1700000A
    public T Parent { get; set; }
    // 0x1700000B
    public T System.Xml.IXmlLineInfo.LineNumber { get; set; }
    // 0x1700000C
    public T System.Xml.IXmlLineInfo.LinePosition { get; set; }
    // 0x1700000D
    public T HasBaseUri { get; set; }
  }
}

namespace System.Xml.Linq
{
  // token 0x0200000B
  internal class BaseUriAnnotation
  {
    // 0x0400001C
    string baseUri;
    // 0x0600004C  slot 65535  RVA 0x04E8096C
    public void .ctor(string baseUri);
  }
}

namespace System.Xml.Linq
{
  // token 0x0200000C
  internal class LineInfoAnnotation
  {
    // 0x0400001D
    int lineNumber;
    // 0x0400001E
    int linePosition;
    // 0x0600004D  slot 65535  RVA 0x04E81414
    public void .ctor(int lineNumber, int linePosition);
  }
}

namespace System.Xml.Linq
{
  // token 0x0200000D
  internal class LineInfoEndElementAnnotation : System.Xml.Linq.LineInfoAnnotation
  {
    // 0x0600004E  slot 65535  RVA 0x04E8144C
    public void .ctor(int lineNumber, int linePosition);
  }
}

namespace System.Xml.Linq
{
  // token 0x0200000E
  internal class XObjectChangeAnnotation
  {
    // 0x0400001F
    System.EventHandler<System.Xml.Linq.XObjectChangeEventArgs> changing;
    // 0x04000020
    System.EventHandler<System.Xml.Linq.XObjectChangeEventArgs> changed;
  }
}

namespace System.Xml.Linq
{
  // token 0x0200000F
  public sealed enum XObjectChange
  {
    // 0x04000021
    int value__;
    // 0x04000022
    System.Xml.Linq.XObjectChange Add;
    // 0x04000023
    System.Xml.Linq.XObjectChange Remove;
    // 0x04000024
    System.Xml.Linq.XObjectChange Name;
    // 0x04000025
    System.Xml.Linq.XObjectChange Value;
  }
}

namespace System.Xml.Linq
{
  // token 0x02000010
  public class XObjectChangeEventArgs : System.EventArgs
  {
    // 0x04000026
    System.Xml.Linq.XObjectChange objectChange;
    // 0x04000027
    System.Xml.Linq.XObjectChangeEventArgs Add;
    // 0x04000028
    System.Xml.Linq.XObjectChangeEventArgs Remove;
    // 0x04000029
    System.Xml.Linq.XObjectChangeEventArgs Name;
    // 0x0400002A
    System.Xml.Linq.XObjectChangeEventArgs Value;
    // 0x0600004F  slot 65535  RVA 0x04E8B100
    public void .ctor(System.Xml.Linq.XObjectChange objectChange);
    // 0x06000050  slot 65535  RVA 0x04E8B178
    private static void .cctor();
  }
}

namespace System.Xml.Linq
{
  // token 0x02000011
  public interface XNode : System.Xml.Linq.XObject
  {
    // 0x0400002B
    System.Xml.Linq.XNode next;
    // 0x06000051  slot 65535  RVA 0x04E83898
    internal void .ctor();
    // 0x06000052  slot 65535  RVA 0x04E8A884
    public void Remove();
    // 0x06000053  slot 3  RVA 0x04E8A8EC
    public virtual string ToString();
    // 0x06000054  slot 65535  RVA 0x04E89D74
    public string ToString(System.Xml.Linq.SaveOptions options);
    // 0x06000055  slot 8  no body
    public virtual void WriteTo(System.Xml.XmlWriter writer);
    // 0x06000056  slot 9  RVA 0x04E8ADE4
    internal abstract void AppendText(System.Text.StringBuilder sb);
    // 0x06000057  slot 10  no body
    internal abstract System.Xml.Linq.XNode CloneNode();
    // 0x06000058  slot 65535  RVA 0x04E8AA00
    private string GetXmlString(System.Xml.Linq.SaveOptions o);
  }
}

namespace System.Xml.Linq
{
  // token 0x02000012
  public class XText : System.Xml.Linq.XNode
  {
    // 0x0400002C
    string text;
    // 0x06000059  slot 65535  RVA 0x04E83650
    public void .ctor(string value);
    // 0x0600005A  slot 65535  RVA 0x04E836CC
    public void .ctor(System.Xml.Linq.XText other);
    // 0x0600005B  slot 7  RVA 0x04E8B4B8
    public virtual System.Xml.XmlNodeType get_NodeType();
    // 0x0600005C  slot 65535  RVA 0x04E8B4C0
    public string get_Value();
    // 0x0600005D  slot 65535  RVA 0x04E85530
    public void set_Value(string value);
    // 0x0600005E  slot 8  RVA 0x04E8B4C8
    public virtual void WriteTo(System.Xml.XmlWriter writer);
    // 0x0600005F  slot 9  RVA 0x04E8B5C4
    internal abstract void AppendText(System.Text.StringBuilder sb);
    // 0x06000060  slot 10  RVA 0x04E8B5E8
    internal abstract System.Xml.Linq.XNode CloneNode();
    // 0x17000010
    public T NodeType { get; set; }
    // 0x17000011
    public T Value { get; set; }
  }
}

namespace System.Xml.Linq
{
  // token 0x02000013
  public class XCData : System.Xml.Linq.XText
  {
    // 0x06000061  slot 65535  RVA 0x04E8364C
    public void .ctor(string value);
    // 0x06000062  slot 65535  RVA 0x04E836C8
    public void .ctor(System.Xml.Linq.XCData other);
    // 0x06000063  slot 7  RVA 0x04E83748
    public virtual System.Xml.XmlNodeType get_NodeType();
    // 0x06000064  slot 8  RVA 0x04E83750
    public virtual void WriteTo(System.Xml.XmlWriter writer);
    // 0x06000065  slot 10  RVA 0x04E837C4
    internal abstract System.Xml.Linq.XNode CloneNode();
    // 0x17000012
    public T NodeType { get; set; }
  }
}

  // token 0x02000015
  private sealed class <Nodes>d__18
  {
    // 0x0400002E
    int <>1__state;
    // 0x0400002F
    System.Xml.Linq.XNode <>2__current;
    // 0x04000030
    int <>l__initialThreadId;
    // 0x04000031
    System.Xml.Linq.XContainer <>4__this;
    // 0x04000032
    System.Xml.Linq.XNode <n>5__1;
    // 0x06000087  slot 65535  RVA 0x04E84DC0
    public void .ctor(int <>1__state);
    // 0x06000088  slot 7  RVA 0x04E8BBD0
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000089  slot 8  RVA 0x04E8BBD4
    private virtual sealed bool MoveNext();
    // 0x0600008A  slot 6  RVA 0x04E8BC78
    private virtual sealed System.Xml.Linq.XNode System.Collections.Generic.IEnumerator<System.Xml.Linq.XNode>.get_Current();
    // 0x0600008B  slot 10  RVA 0x04E8BC80
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x0600008C  slot 9  RVA 0x04E8BCC0
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x0600008D  slot 4  RVA 0x04E8BCC8
    private virtual sealed System.Collections.Generic.IEnumerator<System.Xml.Linq.XNode> System.Collections.Generic.IEnumerable<System.Xml.Linq.XNode>.GetEnumerator();
    // 0x0600008E  slot 5  RVA 0x04E8BD70
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x17000014
    public T System.Collections.Generic.IEnumerator<System.Xml.Linq.XNode>.Current { get; set; }
    // 0x17000015
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x02000016
  private sealed class <GetDescendants>d__39
  {
    // 0x04000033
    int <>1__state;
    // 0x04000034
    System.Xml.Linq.XElement <>2__current;
    // 0x04000035
    int <>l__initialThreadId;
    // 0x04000036
    bool self;
    // 0x04000037
    bool <>3__self;
    // 0x04000038
    System.Xml.Linq.XContainer <>4__this;
    // 0x04000039
    System.Xml.Linq.XName name;
    // 0x0400003A
    System.Xml.Linq.XName <>3__name;
    // 0x0400003B
    System.Xml.Linq.XNode <n>5__1;
    // 0x0400003C
    System.Xml.Linq.XElement <e>5__2;
    // 0x0600008F  slot 65535  RVA 0x04E857A4
    public void .ctor(int <>1__state);
    // 0x06000090  slot 7  RVA 0x04E8B644
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000091  slot 8  RVA 0x04E8B648
    private virtual sealed bool MoveNext();
    // 0x06000092  slot 6  RVA 0x04E8B864
    private virtual sealed System.Xml.Linq.XElement System.Collections.Generic.IEnumerator<System.Xml.Linq.XElement>.get_Current();
    // 0x06000093  slot 10  RVA 0x04E8B86C
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000094  slot 9  RVA 0x04E8B8AC
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x06000095  slot 4  RVA 0x04E8B8B4
    private virtual sealed System.Collections.Generic.IEnumerator<System.Xml.Linq.XElement> System.Collections.Generic.IEnumerable<System.Xml.Linq.XElement>.GetEnumerator();
    // 0x06000096  slot 5  RVA 0x04E8B96C
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x17000016
    public T System.Collections.Generic.IEnumerator<System.Xml.Linq.XElement>.Current { get; set; }
    // 0x17000017
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x02000017
  private sealed class <GetElements>d__40
  {
    // 0x0400003D
    int <>1__state;
    // 0x0400003E
    System.Xml.Linq.XElement <>2__current;
    // 0x0400003F
    int <>l__initialThreadId;
    // 0x04000040
    System.Xml.Linq.XContainer <>4__this;
    // 0x04000041
    System.Xml.Linq.XNode <n>5__1;
    // 0x04000042
    System.Xml.Linq.XName name;
    // 0x04000043
    System.Xml.Linq.XName <>3__name;
    // 0x06000097  slot 65535  RVA 0x04E857DC
    public void .ctor(int <>1__state);
    // 0x06000098  slot 7  RVA 0x04E8B970
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000099  slot 8  RVA 0x04E8B974
    private virtual sealed bool MoveNext();
    // 0x0600009A  slot 6  RVA 0x04E8BACC
    private virtual sealed System.Xml.Linq.XElement System.Collections.Generic.IEnumerator<System.Xml.Linq.XElement>.get_Current();
    // 0x0600009B  slot 10  RVA 0x04E8BAD4
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x0600009C  slot 9  RVA 0x04E8BB14
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x0600009D  slot 4  RVA 0x04E8BB1C
    private virtual sealed System.Collections.Generic.IEnumerator<System.Xml.Linq.XElement> System.Collections.Generic.IEnumerable<System.Xml.Linq.XElement>.GetEnumerator();
    // 0x0600009E  slot 5  RVA 0x04E8BBCC
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x17000018
    public T System.Collections.Generic.IEnumerator<System.Xml.Linq.XElement>.Current { get; set; }
    // 0x17000019
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace System.Xml.Linq
{
  // token 0x02000014
  public interface XContainer : System.Xml.Linq.XNode
  {
    // 0x0400002D
    object content;
    // 0x06000066  slot 65535  RVA 0x04E839FC
    internal void .ctor();
    // 0x06000067  slot 65535  RVA 0x04E83A04
    internal void .ctor(System.Xml.Linq.XContainer other);
    // 0x06000068  slot 65535  RVA 0x04E83C14
    public System.Xml.Linq.XNode get_LastNode();
    // 0x06000069  slot 65535  RVA 0x04E83D5C
    public void Add(object content);
    // 0x0600006A  slot 65535  RVA 0x04E84A6C
    public System.Collections.Generic.IEnumerable<System.Xml.Linq.XElement> Descendants();
    // 0x0600006B  slot 65535  RVA 0x04E84B10
    public System.Collections.Generic.IEnumerable<System.Xml.Linq.XElement> Descendants(System.Xml.Linq.XName name);
    // 0x0600006C  slot 65535  RVA 0x04E84BB4
    public System.Xml.Linq.XElement Element(System.Xml.Linq.XName name);
    // 0x0600006D  slot 65535  RVA 0x04E84CA4
    public System.Collections.Generic.IEnumerable<System.Xml.Linq.XElement> Elements();
    // 0x0600006E  slot 65535  RVA 0x04E84D38
    public System.Collections.Generic.IEnumerable<System.Xml.Linq.XElement> Elements(System.Xml.Linq.XName name);
    // 0x0600006F  slot 65535  RVA 0x04E84D44
    public System.Collections.Generic.IEnumerable<System.Xml.Linq.XNode> Nodes();
    // 0x06000070  slot 65535  RVA 0x04E84DF8
    public void RemoveNodes();
    // 0x06000071  slot 11  RVA 0x04E85218
    internal abstract void AddAttribute(System.Xml.Linq.XAttribute a);
    // 0x06000072  slot 12  RVA 0x04E8521C
    internal abstract void AddAttributeSkipNotify(System.Xml.Linq.XAttribute a);
    // 0x06000073  slot 65535  RVA 0x04E84270
    internal void AddContentSkipNotify(object content);
    // 0x06000074  slot 65535  RVA 0x04E846F4
    internal void AddNode(System.Xml.Linq.XNode n);
    // 0x06000075  slot 65535  RVA 0x04E85220
    internal void AddNodeSkipNotify(System.Xml.Linq.XNode n);
    // 0x06000076  slot 65535  RVA 0x04E84778
    internal void AddString(string s);
    // 0x06000077  slot 65535  RVA 0x04E852A4
    internal void AddStringSkipNotify(string s);
    // 0x06000078  slot 65535  RVA 0x04E85404
    internal void AppendNode(System.Xml.Linq.XNode n);
    // 0x06000079  slot 65535  RVA 0x04E83B48
    internal void AppendNodeSkipNotify(System.Xml.Linq.XNode n);
    // 0x0600007A  slot 9  RVA 0x04E85640
    internal abstract void AppendText(System.Text.StringBuilder sb);
    // 0x0600007B  slot 65535  RVA 0x04E85164
    internal void ConvertTextToNode();
    // 0x0600007C  slot 65535  RVA 0x04E8573C
    internal static string GetDateTimeString(System.DateTime value);
    // 0x0600007D  slot 65535  RVA 0x04E84A78
    internal System.Collections.Generic.IEnumerable<System.Xml.Linq.XElement> GetDescendants(System.Xml.Linq.XName name, bool self);
    // 0x0600007E  slot 65535  RVA 0x04E84CAC
    private System.Collections.Generic.IEnumerable<System.Xml.Linq.XElement> GetElements(System.Xml.Linq.XName name);
    // 0x0600007F  slot 65535  RVA 0x04E823D4
    internal static string GetStringValue(object value);
    // 0x06000080  slot 65535  RVA 0x04E85814
    internal void ReadContentFrom(System.Xml.XmlReader r);
    // 0x06000081  slot 65535  RVA 0x04E85FE4
    internal void ReadContentFrom(System.Xml.XmlReader r, System.Xml.Linq.LoadOptions o);
    // 0x06000082  slot 65535  RVA 0x04E86F98
    internal void RemoveNode(System.Xml.Linq.XNode n);
    // 0x06000083  slot 65535  RVA 0x04E850C4
    private void RemoveNodesSkipNotify();
    // 0x06000084  slot 13  RVA 0x04E8714C
    internal abstract void ValidateNode(System.Xml.Linq.XNode node, System.Xml.Linq.XNode previous);
    // 0x06000085  slot 14  RVA 0x04E87150
    internal abstract void ValidateString(string s);
    // 0x06000086  slot 65535  RVA 0x04E87154
    internal void WriteContentTo(System.Xml.XmlWriter writer);
    // 0x17000013
    public T LastNode { get; set; }
  }
}

namespace System.Xml.Linq
{
  // token 0x02000018
  internal sealed struct NamespaceCache
  {
    // 0x04000044
    System.Xml.Linq.XNamespace ns;
    // 0x04000045
    string namespaceName;
    // 0x0600009F  slot 65535  RVA 0x04E8170C
    public System.Xml.Linq.XNamespace Get(string namespaceName);
  }
}

  // token 0x0200001A
  private sealed class <GetAttributes>d__105
  {
    // 0x04000049
    int <>1__state;
    // 0x0400004A
    System.Xml.Linq.XAttribute <>2__current;
    // 0x0400004B
    int <>l__initialThreadId;
    // 0x0400004C
    System.Xml.Linq.XElement <>4__this;
    // 0x0400004D
    System.Xml.Linq.XAttribute <a>5__1;
    // 0x0400004E
    System.Xml.Linq.XName name;
    // 0x0400004F
    System.Xml.Linq.XName <>3__name;
    // 0x060000BB  slot 65535  RVA 0x04E88E30
    public void .ctor(int <>1__state);
    // 0x060000BC  slot 7  RVA 0x04E8BD74
    private virtual sealed void System.IDisposable.Dispose();
    // 0x060000BD  slot 8  RVA 0x04E8BD78
    private virtual sealed bool MoveNext();
    // 0x060000BE  slot 6  RVA 0x04E8BE2C
    private virtual sealed System.Xml.Linq.XAttribute System.Collections.Generic.IEnumerator<System.Xml.Linq.XAttribute>.get_Current();
    // 0x060000BF  slot 10  RVA 0x04E8BE34
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060000C0  slot 9  RVA 0x04E8BE74
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x060000C1  slot 4  RVA 0x04E8BE7C
    private virtual sealed System.Collections.Generic.IEnumerator<System.Xml.Linq.XAttribute> System.Collections.Generic.IEnumerable<System.Xml.Linq.XAttribute>.GetEnumerator();
    // 0x060000C2  slot 5  RVA 0x04E8BF2C
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x17000020
    public T System.Collections.Generic.IEnumerator<System.Xml.Linq.XAttribute>.Current { get; set; }
    // 0x17000021
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace System.Xml.Linq
{
  // token 0x02000019
  public class XElement : System.Xml.Linq.XContainer
  {
    // 0x04000046
    System.Collections.Generic.IEnumerable<System.Xml.Linq.XElement> emptySequence;
    // 0x04000047
    System.Xml.Linq.XName name;
    // 0x04000048
    System.Xml.Linq.XAttribute lastAttr;
    // 0x060000A0  slot 65535  RVA 0x04E84B2C
    public static System.Collections.Generic.IEnumerable<System.Xml.Linq.XElement> get_EmptySequence();
    // 0x060000A1  slot 65535  RVA 0x04E85E78
    public void .ctor(System.Xml.Linq.XName name);
    // 0x060000A2  slot 65535  RVA 0x04E87EFC
    public void .ctor(System.Xml.Linq.XElement other);
    // 0x060000A3  slot 65535  RVA 0x04E849E8
    public void .ctor(System.Xml.Linq.XStreamingElement other);
    // 0x060000A4  slot 65535  RVA 0x04E87FAC
    public bool get_HasAttributes();
    // 0x060000A5  slot 65535  RVA 0x04E87FBC
    public bool get_IsEmpty();
    // 0x060000A6  slot 65535  RVA 0x04E87FCC
    public System.Xml.Linq.XName get_Name();
    // 0x060000A7  slot 7  RVA 0x04E87FD4
    public virtual System.Xml.XmlNodeType get_NodeType();
    // 0x060000A8  slot 65535  RVA 0x04E87FDC
    public string get_Value();
    // 0x060000A9  slot 65535  RVA 0x04E880A0
    public void set_Value(string value);
    // 0x060000AA  slot 65535  RVA 0x04E88118
    public System.Xml.Linq.XAttribute Attribute(System.Xml.Linq.XName name);
    // 0x060000AB  slot 65535  RVA 0x04E88154
    public System.Collections.Generic.IEnumerable<System.Xml.Linq.XAttribute> Attributes();
    // 0x060000AC  slot 65535  RVA 0x04E8323C
    public string GetPrefixOfNamespace(System.Xml.Linq.XNamespace ns);
    // 0x060000AD  slot 8  RVA 0x04E882E8
    public virtual void WriteTo(System.Xml.XmlWriter writer);
    // 0x060000AE  slot 15  RVA 0x04E88374
    private virtual sealed System.Xml.Schema.XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema();
    // 0x060000AF  slot 16  RVA 0x04E8837C
    private virtual sealed void System.Xml.Serialization.IXmlSerializable.ReadXml(System.Xml.XmlReader reader);
    // 0x060000B0  slot 17  RVA 0x04E88AAC
    private virtual sealed void System.Xml.Serialization.IXmlSerializable.WriteXml(System.Xml.XmlWriter writer);
    // 0x060000B1  slot 11  RVA 0x04E88AB8
    internal abstract void AddAttribute(System.Xml.Linq.XAttribute a);
    // 0x060000B2  slot 12  RVA 0x04E88CDC
    internal abstract void AddAttributeSkipNotify(System.Xml.Linq.XAttribute a);
    // 0x060000B3  slot 65535  RVA 0x04E88BB0
    internal void AppendAttribute(System.Xml.Linq.XAttribute a);
    // 0x060000B4  slot 65535  RVA 0x04E85EF0
    internal void AppendAttributeSkipNotify(System.Xml.Linq.XAttribute a);
    // 0x060000B5  slot 10  RVA 0x04E88DD4
    internal abstract System.Xml.Linq.XNode CloneNode();
    // 0x060000B6  slot 65535  RVA 0x04E8815C
    private System.Collections.Generic.IEnumerable<System.Xml.Linq.XAttribute> GetAttributes(System.Xml.Linq.XName name);
    // 0x060000B7  slot 65535  RVA 0x04E881E8
    private string GetNamespaceOfPrefixInScope(string prefix, System.Xml.Linq.XElement outOfScope);
    // 0x060000B8  slot 65535  RVA 0x04E88558
    private void ReadElementFrom(System.Xml.XmlReader r, System.Xml.Linq.LoadOptions o);
    // 0x060000B9  slot 65535  RVA 0x04E86E3C
    internal void SetEndElementLineInfo(int lineNumber, int linePosition);
    // 0x060000BA  slot 13  RVA 0x04E89094
    internal abstract void ValidateNode(System.Xml.Linq.XNode node, System.Xml.Linq.XNode previous);
    // 0x1700001A
    public T EmptySequence { get; set; }
    // 0x1700001B
    public T HasAttributes { get; set; }
    // 0x1700001C
    public T IsEmpty { get; set; }
    // 0x1700001D
    public T Name { get; set; }
    // 0x1700001E
    public T NodeType { get; set; }
    // 0x1700001F
    public T Value { get; set; }
  }
}

namespace System.Xml.Linq
{
  // token 0x0200001B
  internal sealed struct ElementWriter
  {
    // 0x04000050
    System.Xml.XmlWriter writer;
    // 0x04000051
    System.Xml.Linq.NamespaceResolver resolver;
    // 0x060000C3  slot 65535  RVA 0x04E80998
    public void .ctor(System.Xml.XmlWriter writer);
    // 0x060000C4  slot 65535  RVA 0x04E809A4
    public void WriteElement(System.Xml.Linq.XElement e);
    // 0x060000C5  slot 65535  RVA 0x04E80E60
    private string GetPrefixOfNamespace(System.Xml.Linq.XNamespace ns, bool allowDefaultNamespace);
    // 0x060000C6  slot 65535  RVA 0x04E80B58
    private void PushAncestors(System.Xml.Linq.XElement e);
    // 0x060000C7  slot 65535  RVA 0x04E81210
    private void PushElement(System.Xml.Linq.XElement e);
    // 0x060000C8  slot 65535  RVA 0x04E80DF0
    private void WriteEndElement();
    // 0x060000C9  slot 65535  RVA 0x04E80E28
    private void WriteFullEndElement();
    // 0x060000CA  slot 65535  RVA 0x04E80C84
    private void WriteStartElement(System.Xml.Linq.XElement e);
  }
}

  // token 0x0200001D
  private class NamespaceDeclaration
  {
    // 0x04000055
    string prefix;
    // 0x04000056
    System.Xml.Linq.XNamespace ns;
    // 0x04000057
    int scope;
    // 0x04000058
    NamespaceDeclaration prev;
    // 0x060000D0  slot 65535  RVA 0x04E8174C
    public void .ctor();
  }

namespace System.Xml.Linq
{
  // token 0x0200001C
  internal sealed struct NamespaceResolver
  {
    // 0x04000052
    int scope;
    // 0x04000053
    NamespaceDeclaration declaration;
    // 0x04000054
    NamespaceDeclaration rover;
    // 0x060000CB  slot 65535  RVA 0x04E812F0
    public void PushScope();
    // 0x060000CC  slot 65535  RVA 0x04E813A8
    public void PopScope();
    // 0x060000CD  slot 65535  RVA 0x04E81300
    public void Add(string prefix, System.Xml.Linq.XNamespace ns);
    // 0x060000CE  slot 65535  RVA 0x04E81168
    public void AddFirst(string prefix, System.Xml.Linq.XNamespace ns);
    // 0x060000CF  slot 65535  RVA 0x04E80F60
    public string GetPrefixOfNamespace(System.Xml.Linq.XNamespace ns, bool allowDefaultNamespace);
  }
}

namespace System.Xml.Linq
{
  // token 0x0200001E
  public sealed enum LoadOptions
  {
    // 0x04000059
    int value__;
    // 0x0400005A
    System.Xml.Linq.LoadOptions None;
    // 0x0400005B
    System.Xml.Linq.LoadOptions PreserveWhitespace;
    // 0x0400005C
    System.Xml.Linq.LoadOptions SetBaseUri;
    // 0x0400005D
    System.Xml.Linq.LoadOptions SetLineInfo;
  }
}

namespace System.Xml.Linq
{
  // token 0x0200001F
  public sealed enum SaveOptions
  {
    // 0x0400005E
    int value__;
    // 0x0400005F
    System.Xml.Linq.SaveOptions None;
    // 0x04000060
    System.Xml.Linq.SaveOptions DisableFormatting;
    // 0x04000061
    System.Xml.Linq.SaveOptions OmitDuplicateNamespaces;
  }
}

namespace System.Xml.Linq
{
  // token 0x02000020
  public class XDocument : System.Xml.Linq.XContainer
  {
    // 0x04000062
    System.Xml.Linq.XDeclaration declaration;
    // 0x060000D1  slot 65535  RVA 0x04E87558
    public void .ctor();
    // 0x060000D2  slot 65535  RVA 0x04E87560
    public void .ctor(System.Xml.Linq.XDocument other);
    // 0x060000D3  slot 65535  RVA 0x04E875E4
    public System.Xml.Linq.XDeclaration get_Declaration();
    // 0x060000D4  slot 65535  RVA 0x04E875EC
    public void set_Declaration(System.Xml.Linq.XDeclaration value);
    // 0x060000D5  slot 7  RVA 0x04E875F4
    public virtual System.Xml.XmlNodeType get_NodeType();
    // 0x060000D6  slot 65535  RVA 0x04E875FC
    public System.Xml.Linq.XElement get_Root();
    // 0x060000D7  slot 8  RVA 0x04E87648
    public virtual void WriteTo(System.Xml.XmlWriter writer);
    // 0x060000D8  slot 11  RVA 0x04E87780
    internal abstract void AddAttribute(System.Xml.Linq.XAttribute a);
    // 0x060000D9  slot 12  RVA 0x04E877D8
    internal abstract void AddAttributeSkipNotify(System.Xml.Linq.XAttribute a);
    // 0x060000DA  slot 10  RVA 0x04E87830
    internal abstract System.Xml.Linq.XNode CloneNode();
    // 0x060000DB  slot 65535  no body
    private T GetFirstNode();
    // 0x060000DC  slot 65535  RVA 0x04E8788C
    internal static bool IsWhitespace(string s);
    // 0x060000DD  slot 13  RVA 0x04E8791C
    internal abstract void ValidateNode(System.Xml.Linq.XNode node, System.Xml.Linq.XNode previous);
    // 0x060000DE  slot 65535  RVA 0x04E87B24
    private void ValidateDocument(System.Xml.Linq.XNode previous, System.Xml.XmlNodeType allowBefore, System.Xml.XmlNodeType allowAfter);
    // 0x060000DF  slot 14  RVA 0x04E87C5C
    internal abstract void ValidateString(string s);
    // 0x17000022
    public T Declaration { get; set; }
    // 0x17000023
    public T NodeType { get; set; }
    // 0x17000024
    public T Root { get; set; }
  }
}

namespace System.Xml.Linq
{
  // token 0x02000021
  public class XComment : System.Xml.Linq.XNode
  {
    // 0x04000063
    string value;
    // 0x060000E0  slot 65535  RVA 0x04E83820
    public void .ctor(string value);
    // 0x060000E1  slot 65535  RVA 0x04E838A0
    public void .ctor(System.Xml.Linq.XComment other);
    // 0x060000E2  slot 7  RVA 0x04E8391C
    public virtual System.Xml.XmlNodeType get_NodeType();
    // 0x060000E3  slot 65535  RVA 0x04E83924
    public string get_Value();
    // 0x060000E4  slot 8  RVA 0x04E8392C
    public virtual void WriteTo(System.Xml.XmlWriter writer);
    // 0x060000E5  slot 10  RVA 0x04E839A0
    internal abstract System.Xml.Linq.XNode CloneNode();
    // 0x17000025
    public T NodeType { get; set; }
    // 0x17000026
    public T Value { get; set; }
  }
}

namespace System.Xml.Linq
{
  // token 0x02000022
  public class XProcessingInstruction : System.Xml.Linq.XNode
  {
    // 0x04000064
    string target;
    // 0x04000065
    string data;
    // 0x060000E6  slot 65535  RVA 0x04E85F30
    public void .ctor(string target, string data);
    // 0x060000E7  slot 65535  RVA 0x04E8B34C
    public void .ctor(System.Xml.Linq.XProcessingInstruction other);
    // 0x060000E8  slot 65535  RVA 0x04E8B3D0
    public string get_Data();
    // 0x060000E9  slot 7  RVA 0x04E8B3D8
    public virtual System.Xml.XmlNodeType get_NodeType();
    // 0x060000EA  slot 65535  RVA 0x04E8B3E0
    public string get_Target();
    // 0x060000EB  slot 8  RVA 0x04E8B3E8
    public virtual void WriteTo(System.Xml.XmlWriter writer);
    // 0x060000EC  slot 10  RVA 0x04E8B45C
    internal abstract System.Xml.Linq.XNode CloneNode();
    // 0x060000ED  slot 65535  RVA 0x04E8B230
    private static void ValidateName(string name);
    // 0x17000027
    public T Data { get; set; }
    // 0x17000028
    public T NodeType { get; set; }
    // 0x17000029
    public T Target { get; set; }
  }
}

namespace System.Xml.Linq
{
  // token 0x02000023
  public class XDeclaration
  {
    // 0x04000066
    string version;
    // 0x04000067
    string encoding;
    // 0x04000068
    string standalone;
    // 0x060000EE  slot 65535  RVA 0x04E872B4
    public void .ctor(string version, string encoding, string standalone);
    // 0x060000EF  slot 65535  RVA 0x04E872F4
    public void .ctor(System.Xml.Linq.XDeclaration other);
    // 0x060000F0  slot 65535  RVA 0x04E87380
    public string get_Encoding();
    // 0x060000F1  slot 65535  RVA 0x04E87388
    public string get_Standalone();
    // 0x060000F2  slot 65535  RVA 0x04E87390
    public string get_Version();
    // 0x060000F3  slot 3  RVA 0x04E87398
    public virtual string ToString();
    // 0x1700002A
    public T Encoding { get; set; }
    // 0x1700002B
    public T Standalone { get; set; }
    // 0x1700002C
    public T Version { get; set; }
  }
}

namespace System.Xml.Linq
{
  // token 0x02000024
  public class XDocumentType : System.Xml.Linq.XNode
  {
    // 0x04000069
    string name;
    // 0x0400006A
    string publicId;
    // 0x0400006B
    string systemId;
    // 0x0400006C
    string internalSubset;
    // 0x0400006D
    System.Xml.IDtdInfo dtdInfo;
    // 0x060000F4  slot 65535  RVA 0x04E87CCC
    public void .ctor(string name, string publicId, string systemId, string internalSubset);
    // 0x060000F5  slot 65535  RVA 0x04E87D68
    public void .ctor(System.Xml.Linq.XDocumentType other);
    // 0x060000F6  slot 65535  RVA 0x04E85FBC
    internal void .ctor(string name, string publicId, string systemId, string internalSubset, System.Xml.IDtdInfo dtdInfo);
    // 0x060000F7  slot 65535  RVA 0x04E87E04
    public string get_InternalSubset();
    // 0x060000F8  slot 65535  RVA 0x04E87E0C
    public string get_Name();
    // 0x060000F9  slot 7  RVA 0x04E87E14
    public virtual System.Xml.XmlNodeType get_NodeType();
    // 0x060000FA  slot 65535  RVA 0x04E87E1C
    public string get_PublicId();
    // 0x060000FB  slot 65535  RVA 0x04E87E24
    public string get_SystemId();
    // 0x060000FC  slot 8  RVA 0x04E87E2C
    public virtual void WriteTo(System.Xml.XmlWriter writer);
    // 0x060000FD  slot 10  RVA 0x04E87EA0
    internal abstract System.Xml.Linq.XNode CloneNode();
    // 0x1700002D
    public T InternalSubset { get; set; }
    // 0x1700002E
    public T Name { get; set; }
    // 0x1700002F
    public T NodeType { get; set; }
    // 0x17000030
    public T PublicId { get; set; }
    // 0x17000031
    public T SystemId { get; set; }
  }
}

namespace System.Xml.Linq
{
  // token 0x02000025
  public class XAttribute : System.Xml.Linq.XObject
  {
    // 0x0400006E
    System.Xml.Linq.XAttribute next;
    // 0x0400006F
    System.Xml.Linq.XName name;
    // 0x04000070
    string value;
    // 0x060000FE  slot 65535  RVA 0x04E82300
    public void .ctor(System.Xml.Linq.XName name, object value);
    // 0x060000FF  slot 65535  RVA 0x04E82A44
    public void .ctor(System.Xml.Linq.XAttribute other);
    // 0x06000100  slot 65535  RVA 0x04E81048
    public bool get_IsNamespaceDeclaration();
    // 0x06000101  slot 65535  RVA 0x04E82AC8
    public System.Xml.Linq.XName get_Name();
    // 0x06000102  slot 7  RVA 0x04E82AD0
    public virtual System.Xml.XmlNodeType get_NodeType();
    // 0x06000103  slot 65535  RVA 0x04E82AD8
    public string get_Value();
    // 0x06000104  slot 65535  RVA 0x04E82AE0
    public void set_Value(string value);
    // 0x06000105  slot 3  RVA 0x04E82D7C
    public virtual string ToString();
    // 0x06000106  slot 65535  RVA 0x04E830F4
    internal string GetPrefixOfNamespace(System.Xml.Linq.XNamespace ns);
    // 0x06000107  slot 65535  RVA 0x04E82814
    private static void ValidateAttribute(System.Xml.Linq.XName name, string value);
    // 0x17000032
    public T IsNamespaceDeclaration { get; set; }
    // 0x17000033
    public T Name { get; set; }
    // 0x17000034
    public T NodeType { get; set; }
    // 0x17000035
    public T Value { get; set; }
  }
}

namespace System.Xml.Linq
{
  // token 0x02000026
  public class XStreamingElement
  {
    // 0x04000071
    System.Xml.Linq.XName name;
    // 0x04000072
    object content;
  }
}

namespace System.Xml.Linq
{
  // token 0x02000027
  internal sealed interface Res
  {
    // 0x06000108  slot 65535  RVA 0x04E81760
    public static string GetString(string name);
    // 0x06000109  slot 65535  RVA 0x04E82218
    public static string GetString(string name, object[] args);
  }
}

namespace MS.Internal.Xml.Linq.ComponentModel
{
  // token 0x02000028
  internal class XTypeDescriptionProvider`1 : System.ComponentModel.TypeDescriptionProvider
  {
    // 0x0600010A  slot 65535  no body
    public void .ctor();
    // 0x0600010B  slot 9  no body
    public virtual System.ComponentModel.ICustomTypeDescriptor GetTypeDescriptor(System.Type type, object instance);
  }
}

namespace MS.Internal.Xml.Linq.ComponentModel
{
  // token 0x02000029
  internal class XTypeDescriptor`1 : System.ComponentModel.CustomTypeDescriptor
  {
    // 0x0600010C  slot 65535  no body
    public void .ctor(System.ComponentModel.ICustomTypeDescriptor parent);
    // 0x0600010D  slot 11  no body
    public virtual System.ComponentModel.PropertyDescriptorCollection GetProperties();
    // 0x0600010E  slot 12  no body
    public virtual System.ComponentModel.PropertyDescriptorCollection GetProperties(System.Attribute[] attributes);
  }
}

namespace MS.Internal.Xml.Linq.ComponentModel
{
  // token 0x0200002A
  internal interface XPropertyDescriptor`2 : System.ComponentModel.PropertyDescriptor
  {
    // 0x0600010F  slot 65535  no body
    public void .ctor(string name);
    // 0x06000110  slot 13  no body
    public virtual System.Type get_ComponentType();
    // 0x06000111  slot 15  no body
    public virtual bool get_IsReadOnly();
    // 0x06000112  slot 16  no body
    public virtual System.Type get_PropertyType();
    // 0x06000113  slot 19  no body
    public virtual void SetValue(object component, object value);
    // 0x06000114  slot 20  no body
    public virtual bool ShouldSerializeValue(object component);
    // 0x17000036
    public T ComponentType { get; set; }
    // 0x17000037
    public T IsReadOnly { get; set; }
    // 0x17000038
    public T PropertyType { get; set; }
  }
}

  // token 0x0200002C
  private sealed class <>c
  {
    // 0x04000074
    <>c <>9;
    // 0x04000075
    System.Func<System.Xml.Linq.XElement, System.Xml.Linq.XName, System.Xml.Linq.XAttribute> <>9__3_0;
    // 0x06000117  slot 65535  RVA 0x04E8BF30
    private static void .cctor();
    // 0x06000118  slot 65535  RVA 0x04E8BF90
    public void .ctor();
    // 0x06000119  slot 65535  RVA 0x04E8BF98
    internal System.Xml.Linq.XAttribute <GetValue>b__3_0(System.Xml.Linq.XElement e, System.Xml.Linq.XName n);
  }

namespace MS.Internal.Xml.Linq.ComponentModel
{
  // token 0x0200002B
  internal class XElementAttributePropertyDescriptor : MS.Internal.Xml.Linq.ComponentModel.XPropertyDescriptor<System.Xml.Linq.XElement, object>
  {
    // 0x04000073
    MS.Internal.Xml.Linq.ComponentModel.XDeferredSingleton<System.Xml.Linq.XAttribute> value;
    // 0x06000115  slot 65535  RVA 0x04E89228
    public void .ctor();
    // 0x06000116  slot 17  RVA 0x04E8928C
    public virtual object GetValue(object component);
  }
}

  // token 0x0200002E
  private sealed class <>c
  {
    // 0x04000077
    <>c <>9;
    // 0x04000078
    System.Func<System.Xml.Linq.XElement, System.Xml.Linq.XName, System.Collections.Generic.IEnumerable<System.Xml.Linq.XElement>> <>9__3_0;
    // 0x0600011C  slot 65535  RVA 0x04E8BFDC
    private static void .cctor();
    // 0x0600011D  slot 65535  RVA 0x04E8C03C
    public void .ctor();
    // 0x0600011E  slot 65535  RVA 0x04E8C044
    internal System.Collections.Generic.IEnumerable<System.Xml.Linq.XElement> <GetValue>b__3_0(System.Xml.Linq.XElement e, System.Xml.Linq.XName n);
  }

namespace MS.Internal.Xml.Linq.ComponentModel
{
  // token 0x0200002D
  internal class XElementDescendantsPropertyDescriptor : MS.Internal.Xml.Linq.ComponentModel.XPropertyDescriptor<System.Xml.Linq.XElement, System.Collections.Generic.IEnumerable<System.Xml.Linq.XElement>>
  {
    // 0x04000076
    MS.Internal.Xml.Linq.ComponentModel.XDeferredAxis<System.Xml.Linq.XElement> value;
    // 0x0600011A  slot 65535  RVA 0x04E89434
    public void .ctor();
    // 0x0600011B  slot 17  RVA 0x04E89498
    public virtual object GetValue(object component);
  }
}

  // token 0x02000030
  private sealed class <>c
  {
    // 0x0400007A
    <>c <>9;
    // 0x0400007B
    System.Func<System.Xml.Linq.XElement, System.Xml.Linq.XName, System.Xml.Linq.XElement> <>9__3_0;
    // 0x06000121  slot 65535  RVA 0x04E8C06C
    private static void .cctor();
    // 0x06000122  slot 65535  RVA 0x04E8C0CC
    public void .ctor();
    // 0x06000123  slot 65535  RVA 0x04E8C0D4
    internal System.Xml.Linq.XElement <GetValue>b__3_0(System.Xml.Linq.XElement e, System.Xml.Linq.XName n);
  }

namespace MS.Internal.Xml.Linq.ComponentModel
{
  // token 0x0200002F
  internal class XElementElementPropertyDescriptor : MS.Internal.Xml.Linq.ComponentModel.XPropertyDescriptor<System.Xml.Linq.XElement, object>
  {
    // 0x04000079
    MS.Internal.Xml.Linq.ComponentModel.XDeferredSingleton<System.Xml.Linq.XElement> value;
    // 0x0600011F  slot 65535  RVA 0x04E89640
    public void .ctor();
    // 0x06000120  slot 17  RVA 0x04E896A4
    public virtual object GetValue(object component);
  }
}

  // token 0x02000032
  private sealed class <>c
  {
    // 0x0400007D
    <>c <>9;
    // 0x0400007E
    System.Func<System.Xml.Linq.XElement, System.Xml.Linq.XName, System.Collections.Generic.IEnumerable<System.Xml.Linq.XElement>> <>9__3_0;
    // 0x06000126  slot 65535  RVA 0x04E8C0F0
    private static void .cctor();
    // 0x06000127  slot 65535  RVA 0x04E8C150
    public void .ctor();
    // 0x06000128  slot 65535  RVA 0x04E8C158
    internal System.Collections.Generic.IEnumerable<System.Xml.Linq.XElement> <GetValue>b__3_0(System.Xml.Linq.XElement e, System.Xml.Linq.XName n);
  }

namespace MS.Internal.Xml.Linq.ComponentModel
{
  // token 0x02000031
  internal class XElementElementsPropertyDescriptor : MS.Internal.Xml.Linq.ComponentModel.XPropertyDescriptor<System.Xml.Linq.XElement, System.Collections.Generic.IEnumerable<System.Xml.Linq.XElement>>
  {
    // 0x0400007C
    MS.Internal.Xml.Linq.ComponentModel.XDeferredAxis<System.Xml.Linq.XElement> value;
    // 0x06000124  slot 65535  RVA 0x04E8984C
    public void .ctor();
    // 0x06000125  slot 17  RVA 0x04E898B0
    public virtual object GetValue(object component);
  }
}

namespace MS.Internal.Xml.Linq.ComponentModel
{
  // token 0x02000033
  internal class XElementValuePropertyDescriptor : MS.Internal.Xml.Linq.ComponentModel.XPropertyDescriptor<System.Xml.Linq.XElement, string>
  {
    // 0x0400007F
    System.Xml.Linq.XElement element;
    // 0x06000129  slot 65535  RVA 0x04E89A58
    public void .ctor();
    // 0x0600012A  slot 15  RVA 0x04E89ABC
    public virtual bool get_IsReadOnly();
    // 0x0600012B  slot 17  RVA 0x04E89AC4
    public virtual object GetValue(object component);
    // 0x0600012C  slot 19  RVA 0x04E89B80
    public virtual void SetValue(object component, object value);
    // 0x17000039
    public T IsReadOnly { get; set; }
  }
}

namespace MS.Internal.Xml.Linq.ComponentModel
{
  // token 0x02000034
  internal class XElementXmlPropertyDescriptor : MS.Internal.Xml.Linq.ComponentModel.XPropertyDescriptor<System.Xml.Linq.XElement, string>
  {
    // 0x04000080
    System.Xml.Linq.XElement element;
    // 0x0600012D  slot 65535  RVA 0x04E89C50
    public void .ctor();
    // 0x0600012E  slot 17  RVA 0x04E89CB4
    public virtual object GetValue(object component);
  }
}

namespace MS.Internal.Xml.Linq.ComponentModel
{
  // token 0x02000035
  internal class XAttributeValuePropertyDescriptor : MS.Internal.Xml.Linq.ComponentModel.XPropertyDescriptor<System.Xml.Linq.XAttribute, string>
  {
    // 0x04000081
    System.Xml.Linq.XAttribute attribute;
    // 0x0600012F  slot 65535  RVA 0x04E83460
    public void .ctor();
    // 0x06000130  slot 15  RVA 0x04E834C4
    public virtual bool get_IsReadOnly();
    // 0x06000131  slot 17  RVA 0x04E834CC
    public virtual object GetValue(object component);
    // 0x06000132  slot 19  RVA 0x04E8357C
    public virtual void SetValue(object component, object value);
    // 0x1700003A
    public T IsReadOnly { get; set; }
  }
}

namespace MS.Internal.Xml.Linq.ComponentModel
{
  // token 0x02000036
  internal class XDeferredAxis`1
  {
    // 0x04000082
    System.Func<System.Xml.Linq.XElement, System.Xml.Linq.XName, System.Collections.Generic.IEnumerable<T>> func;
    // 0x04000083
    System.Xml.Linq.XElement element;
    // 0x04000084
    System.Xml.Linq.XName name;
    // 0x06000133  slot 65535  no body
    public void .ctor(System.Func<System.Xml.Linq.XElement, System.Xml.Linq.XName, System.Collections.Generic.IEnumerable<T>> func, System.Xml.Linq.XElement element, System.Xml.Linq.XName name);
    // 0x06000134  slot 4  no body
    public virtual sealed System.Collections.Generic.IEnumerator<T> GetEnumerator();
    // 0x06000135  slot 5  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
  }
}

namespace MS.Internal.Xml.Linq.ComponentModel
{
  // token 0x02000037
  internal class XDeferredSingleton`1
  {
    // 0x04000085
    System.Func<System.Xml.Linq.XElement, System.Xml.Linq.XName, T> func;
    // 0x04000086
    System.Xml.Linq.XElement element;
    // 0x04000087
    System.Xml.Linq.XName name;
    // 0x06000136  slot 65535  no body
    public void .ctor(System.Func<System.Xml.Linq.XElement, System.Xml.Linq.XName, T> func, System.Xml.Linq.XElement element, System.Xml.Linq.XName name);
  }
}

  // token 0x02000038
  internal sealed class <PrivateImplementationDetails>
  {
    // 0x06000137  slot 65535  RVA 0x04E808EC
    internal static uint ComputeStringHash(string s);
  }

namespace Unity
{
  // token 0x02000039
  internal sealed class ThrowStub : System.ObjectDisposedException
  {
    // 0x06000138  slot 65535  RVA 0x04E822C0
    public static void ThrowNotSupportedException();
  }
}