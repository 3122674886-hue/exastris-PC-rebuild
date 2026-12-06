// Sirenix.Serialization.dll (303 types)


  // token 0x02000001
  internal class <Module>
  {
  }

  // token 0x02000002
  internal sealed class <>f__AnonymousType0`2
  {
    // 0x04000001
    <Assembly>j__TPar <Assembly>i__Field;
    // 0x04000002
    <Attribute>j__TPar <Attribute>i__Field;
    // 0x06000001  slot 65535  no body
    public <Assembly>j__TPar get_Assembly();
    // 0x06000002  slot 65535  no body
    public <Attribute>j__TPar get_Attribute();
    // 0x06000003  slot 65535  no body
    public void .ctor(<Assembly>j__TPar Assembly, <Attribute>j__TPar Attribute);
    // 0x06000004  slot 0  no body
    public virtual bool Equals(object value);
    // 0x06000005  slot 2  no body
    public virtual int GetHashCode();
    // 0x06000006  slot 3  no body
    public virtual string ToString();
    // 0x17000001
    public T Assembly { get; set; }
    // 0x17000002
    public T Attribute { get; set; }
  }

namespace Sirenix.OdinInspector
{
  // token 0x02000003
  public interface SerializedBehaviour : UnityEngine.Behaviour
  {
    // 0x04000003
    Sirenix.Serialization.SerializationData serializationData;
    // 0x06000007  slot 6  RVA 0x0424C44C
    private virtual sealed Sirenix.Serialization.SerializationData Sirenix.Serialization.ISupportsPrefabSerialization.get_SerializationData();
    // 0x06000008  slot 7  RVA 0x0424C468
    private virtual sealed void Sirenix.Serialization.ISupportsPrefabSerialization.set_SerializationData(Sirenix.Serialization.SerializationData value);
    // 0x06000009  slot 5  RVA 0x0424C484
    private virtual sealed void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize();
    // 0x0600000A  slot 4  RVA 0x0424C504
    private virtual sealed void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize();
    // 0x0600000B  slot 8  RVA 0x0424C588
    protected virtual void OnAfterDeserialize();
    // 0x0600000C  slot 9  RVA 0x0424C58C
    protected virtual void OnBeforeSerialize();
    // 0x0600000D  slot 65535  RVA 0x0424C590
    protected void .ctor();
    // 0x17000003
    public T Sirenix.Serialization.ISupportsPrefabSerialization.SerializationData { get; set; }
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000004
  public interface SerializedComponent : UnityEngine.Component
  {
    // 0x04000004
    Sirenix.Serialization.SerializationData serializationData;
    // 0x0600000E  slot 6  RVA 0x0424C598
    private virtual sealed Sirenix.Serialization.SerializationData Sirenix.Serialization.ISupportsPrefabSerialization.get_SerializationData();
    // 0x0600000F  slot 7  RVA 0x0424C5B4
    private virtual sealed void Sirenix.Serialization.ISupportsPrefabSerialization.set_SerializationData(Sirenix.Serialization.SerializationData value);
    // 0x06000010  slot 5  RVA 0x0424C5D0
    private virtual sealed void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize();
    // 0x06000011  slot 4  RVA 0x0424C650
    private virtual sealed void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize();
    // 0x06000012  slot 8  RVA 0x0424C6D4
    protected virtual void OnAfterDeserialize();
    // 0x06000013  slot 9  RVA 0x0424C6D8
    protected virtual void OnBeforeSerialize();
    // 0x06000014  slot 65535  RVA 0x0424C6DC
    protected void .ctor();
    // 0x17000004
    public T Sirenix.Serialization.ISupportsPrefabSerialization.SerializationData { get; set; }
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000005
  public interface SerializedMonoBehaviour : UnityEngine.MonoBehaviour
  {
    // 0x04000005
    Sirenix.Serialization.SerializationData serializationData;
    // 0x06000015  slot 6  RVA 0x0424C6E4
    private virtual sealed Sirenix.Serialization.SerializationData Sirenix.Serialization.ISupportsPrefabSerialization.get_SerializationData();
    // 0x06000016  slot 7  RVA 0x0424C700
    private virtual sealed void Sirenix.Serialization.ISupportsPrefabSerialization.set_SerializationData(Sirenix.Serialization.SerializationData value);
    // 0x06000017  slot 5  RVA 0x0424C71C
    private virtual sealed void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize();
    // 0x06000018  slot 4  RVA 0x0424C79C
    private virtual sealed void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize();
    // 0x06000019  slot 8  RVA 0x0424C820
    protected virtual void OnAfterDeserialize();
    // 0x0600001A  slot 9  RVA 0x0424C824
    protected virtual void OnBeforeSerialize();
    // 0x0600001B  slot 65535  RVA 0x0424C828
    protected void .ctor();
    // 0x17000005
    public T Sirenix.Serialization.ISupportsPrefabSerialization.SerializationData { get; set; }
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000006
  public interface SerializedScriptableObject : UnityEngine.ScriptableObject
  {
    // 0x04000006
    Sirenix.Serialization.SerializationData serializationData;
    // 0x0600001C  slot 5  RVA 0x0424C830
    private virtual sealed void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize();
    // 0x0600001D  slot 4  RVA 0x0424C8B0
    private virtual sealed void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize();
    // 0x0600001E  slot 6  RVA 0x0424C934
    protected virtual void OnAfterDeserialize();
    // 0x0600001F  slot 7  RVA 0x0424C938
    protected virtual void OnBeforeSerialize();
    // 0x06000020  slot 65535  RVA 0x0424C93C
    protected void .ctor();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000007
  public interface SerializedStateMachineBehaviour : UnityEngine.StateMachineBehaviour
  {
    // 0x04000007
    Sirenix.Serialization.SerializationData serializationData;
    // 0x06000021  slot 19  RVA 0x0424C944
    private virtual sealed void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize();
    // 0x06000022  slot 18  RVA 0x0424C9C8
    private virtual sealed void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize();
    // 0x06000023  slot 20  RVA 0x0424CA50
    protected virtual void OnAfterDeserialize();
    // 0x06000024  slot 21  RVA 0x0424CA54
    protected virtual void OnBeforeSerialize();
    // 0x06000025  slot 65535  RVA 0x0424CA58
    protected void .ctor();
  }
}

namespace Sirenix.OdinInspector
{
  // token 0x02000008
  public interface SerializedUnityObject
  {
    // 0x04000008
    Sirenix.Serialization.SerializationData serializationData;
    // 0x06000026  slot 5  RVA 0x0424CA60
    private virtual sealed void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize();
    // 0x06000027  slot 4  RVA 0x0424CAE0
    private virtual sealed void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize();
    // 0x06000028  slot 6  RVA 0x0424CB64
    protected virtual void OnAfterDeserialize();
    // 0x06000029  slot 7  RVA 0x0424CB68
    protected virtual void OnBeforeSerialize();
    // 0x0600002A  slot 65535  RVA 0x0424CB6C
    protected void .ctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000009
  public interface BaseDataReader : Sirenix.Serialization.BaseDataReaderWriter
  {
    // 0x04000009
    Sirenix.Serialization.DeserializationContext context;
    // 0x0400000A
    System.IO.Stream stream;
    // 0x0600002B  slot 65535  RVA 0x0486AC90
    protected void .ctor(System.IO.Stream stream, Sirenix.Serialization.DeserializationContext context);
    // 0x0600002C  slot 13  RVA 0x0486AD48
    public virtual sealed int get_CurrentNodeId();
    // 0x0600002D  slot 14  RVA 0x0486AE24
    public virtual sealed int get_CurrentNodeDepth();
    // 0x0600002E  slot 12  RVA 0x0486AE2C
    public virtual sealed string get_CurrentNodeName();
    // 0x0600002F  slot 47  RVA 0x0486AE50
    public virtual System.IO.Stream get_Stream();
    // 0x06000030  slot 48  RVA 0x0486AE58
    public virtual void set_Stream(System.IO.Stream value);
    // 0x06000031  slot 15  RVA 0x0486AF10
    public virtual sealed Sirenix.Serialization.DeserializationContext get_Context();
    // 0x06000032  slot 16  RVA 0x0486AF78
    public virtual sealed void set_Context(Sirenix.Serialization.DeserializationContext value);
    // 0x06000033  slot 49  no body
    public virtual bool EnterNode(System.Type type);
    // 0x06000034  slot 50  no body
    public virtual bool ExitNode();
    // 0x06000035  slot 51  no body
    public virtual bool EnterArray(long length);
    // 0x06000036  slot 52  no body
    public virtual bool ExitArray();
    // 0x06000037  slot 53  no body
    public virtual bool ReadPrimitiveArray(T[] array);
    // 0x06000038  slot 54  no body
    public virtual Sirenix.Serialization.EntryType PeekEntry(string name);
    // 0x06000039  slot 55  no body
    public virtual bool ReadInternalReference(int id);
    // 0x0600003A  slot 56  no body
    public virtual bool ReadExternalReference(int index);
    // 0x0600003B  slot 57  no body
    public virtual bool ReadExternalReference(System.Guid guid);
    // 0x0600003C  slot 58  no body
    public virtual bool ReadExternalReference(string id);
    // 0x0600003D  slot 59  no body
    public virtual bool ReadChar(char value);
    // 0x0600003E  slot 60  no body
    public virtual bool ReadString(string value);
    // 0x0600003F  slot 61  no body
    public virtual bool ReadGuid(System.Guid value);
    // 0x06000040  slot 62  no body
    public virtual bool ReadSByte(sbyte value);
    // 0x06000041  slot 63  no body
    public virtual bool ReadInt16(short value);
    // 0x06000042  slot 64  no body
    public virtual bool ReadInt32(int value);
    // 0x06000043  slot 65  no body
    public virtual bool ReadInt64(long value);
    // 0x06000044  slot 66  no body
    public virtual bool ReadByte(byte value);
    // 0x06000045  slot 67  no body
    public virtual bool ReadUInt16(ushort value);
    // 0x06000046  slot 68  no body
    public virtual bool ReadUInt32(uint value);
    // 0x06000047  slot 69  no body
    public virtual bool ReadUInt64(ulong value);
    // 0x06000048  slot 70  no body
    public virtual bool ReadDecimal(System.Decimal value);
    // 0x06000049  slot 71  no body
    public virtual bool ReadSingle(float value);
    // 0x0600004A  slot 72  no body
    public virtual bool ReadDouble(double value);
    // 0x0600004B  slot 73  no body
    public virtual bool ReadBoolean(bool value);
    // 0x0600004C  slot 74  no body
    public virtual bool ReadNull();
    // 0x0600004D  slot 75  RVA 0x0486AF80
    public virtual void SkipEntry();
    // 0x0600004E  slot 76  no body
    public virtual void Dispose();
    // 0x0600004F  slot 77  RVA 0x0486B52C
    public virtual void PrepareNewSerializationSession();
    // 0x06000050  slot 78  no body
    public virtual string GetDataDump();
    // 0x06000051  slot 79  no body
    protected virtual Sirenix.Serialization.EntryType PeekEntry();
    // 0x06000052  slot 80  no body
    protected virtual Sirenix.Serialization.EntryType ReadToNextEntry();
    // 0x17000006
    public T CurrentNodeId { get; set; }
    // 0x17000007
    public T CurrentNodeDepth { get; set; }
    // 0x17000008
    public T CurrentNodeName { get; set; }
    // 0x17000009
    public T Stream { get; set; }
    // 0x1700000A
    public T Context { get; set; }
  }
}

namespace Sirenix.Serialization
{
  // token 0x0200000A
  public interface BaseDataReaderWriter
  {
    // 0x0400000B
    Sirenix.Serialization.NodeInfo[] nodes;
    // 0x0400000C
    int nodesLength;
    // 0x06000053  slot 4  RVA 0x0486B53C
    public virtual sealed Sirenix.Serialization.TwoWaySerializationBinder get_Binder();
    // 0x06000054  slot 5  RVA 0x0486B728
    public virtual sealed void set_Binder(Sirenix.Serialization.TwoWaySerializationBinder value);
    // 0x06000055  slot 6  RVA 0x0486B8B0
    public virtual sealed bool get_IsInArrayNode();
    // 0x06000056  slot 65535  RVA 0x0486B90C
    protected int get_NodeDepth();
    // 0x06000057  slot 65535  RVA 0x0486B914
    protected Sirenix.Serialization.NodeInfo[] get_NodesArray();
    // 0x06000058  slot 65535  RVA 0x0486AD6C
    protected Sirenix.Serialization.NodeInfo get_CurrentNode();
    // 0x06000059  slot 65535  RVA 0x0486B91C
    protected void PushNode(Sirenix.Serialization.NodeInfo node);
    // 0x0600005A  slot 65535  RVA 0x0486BAAC
    protected void PushNode(string name, int id, System.Type type);
    // 0x0600005B  slot 65535  RVA 0x0486BB7C
    protected void PushArray();
    // 0x0600005C  slot 65535  RVA 0x0486B9CC
    private void ExpandNodes();
    // 0x0600005D  slot 65535  RVA 0x0486BCA0
    protected void PopNode(string name);
    // 0x0600005E  slot 65535  RVA 0x0486BD08
    protected void PopArray();
    // 0x0600005F  slot 65535  RVA 0x0486B534
    protected void ClearNodes();
    // 0x06000060  slot 65535  RVA 0x0486ACEC
    protected void .ctor();
    // 0x1700000B
    public T Binder { get; set; }
    // 0x1700000C
    public T IsInArrayNode { get; set; }
    // 0x1700000D
    public T NodeDepth { get; set; }
    // 0x1700000E
    public T NodesArray { get; set; }
    // 0x1700000F
    public T CurrentNode { get; set; }
  }
}

namespace Sirenix.Serialization
{
  // token 0x0200000B
  public interface BaseDataWriter : Sirenix.Serialization.BaseDataReaderWriter
  {
    // 0x0400000D
    Sirenix.Serialization.SerializationContext context;
    // 0x0400000E
    System.IO.Stream stream;
    // 0x06000061  slot 65535  RVA 0x0486BDCC
    protected void .ctor(System.IO.Stream stream, Sirenix.Serialization.SerializationContext context);
    // 0x06000062  slot 44  RVA 0x0486BE28
    public virtual System.IO.Stream get_Stream();
    // 0x06000063  slot 45  RVA 0x0486BE30
    public virtual void set_Stream(System.IO.Stream value);
    // 0x06000064  slot 12  RVA 0x0486BEE8
    public virtual sealed Sirenix.Serialization.SerializationContext get_Context();
    // 0x06000065  slot 13  RVA 0x0486BF50
    public virtual sealed void set_Context(Sirenix.Serialization.SerializationContext value);
    // 0x06000066  slot 46  RVA 0x0486BF58
    public virtual void FlushToStream();
    // 0x06000067  slot 47  no body
    public virtual void BeginReferenceNode(string name, System.Type type, int id);
    // 0x06000068  slot 48  no body
    public virtual void BeginStructNode(string name, System.Type type);
    // 0x06000069  slot 49  no body
    public virtual void EndNode(string name);
    // 0x0600006A  slot 50  no body
    public virtual void BeginArrayNode(long length);
    // 0x0600006B  slot 51  no body
    public virtual void EndArrayNode();
    // 0x0600006C  slot 52  no body
    public virtual void WritePrimitiveArray(T[] array);
    // 0x0600006D  slot 53  no body
    public virtual void WriteNull(string name);
    // 0x0600006E  slot 54  no body
    public virtual void WriteInternalReference(string name, int id);
    // 0x0600006F  slot 55  no body
    public virtual void WriteExternalReference(string name, int index);
    // 0x06000070  slot 56  no body
    public virtual void WriteExternalReference(string name, System.Guid guid);
    // 0x06000071  slot 57  no body
    public virtual void WriteExternalReference(string name, string id);
    // 0x06000072  slot 58  no body
    public virtual void WriteChar(string name, char value);
    // 0x06000073  slot 59  no body
    public virtual void WriteString(string name, string value);
    // 0x06000074  slot 60  no body
    public virtual void WriteGuid(string name, System.Guid value);
    // 0x06000075  slot 61  no body
    public virtual void WriteSByte(string name, sbyte value);
    // 0x06000076  slot 62  no body
    public virtual void WriteInt16(string name, short value);
    // 0x06000077  slot 63  no body
    public virtual void WriteInt32(string name, int value);
    // 0x06000078  slot 64  no body
    public virtual void WriteInt64(string name, long value);
    // 0x06000079  slot 65  no body
    public virtual void WriteByte(string name, byte value);
    // 0x0600007A  slot 66  no body
    public virtual void WriteUInt16(string name, ushort value);
    // 0x0600007B  slot 67  no body
    public virtual void WriteUInt32(string name, uint value);
    // 0x0600007C  slot 68  no body
    public virtual void WriteUInt64(string name, ulong value);
    // 0x0600007D  slot 69  no body
    public virtual void WriteDecimal(string name, System.Decimal value);
    // 0x0600007E  slot 70  no body
    public virtual void WriteSingle(string name, float value);
    // 0x0600007F  slot 71  no body
    public virtual void WriteDouble(string name, double value);
    // 0x06000080  slot 72  no body
    public virtual void WriteBoolean(string name, bool value);
    // 0x06000081  slot 73  no body
    public virtual void Dispose();
    // 0x06000082  slot 74  RVA 0x0486BF8C
    public virtual void PrepareNewSerializationSession();
    // 0x06000083  slot 75  no body
    public virtual string GetDataDump();
    // 0x17000010
    public T Stream { get; set; }
    // 0x17000011
    public T Context { get; set; }
  }
}

  // token 0x0200000D
  private sealed struct Struct256Bit
  {
    // 0x04000018
    System.Decimal d1;
    // 0x04000019
    System.Decimal d2;
  }

  // token 0x0200000E
  private sealed class <>c
  {
    // 0x0400001A
    <>c <>9;
    // 0x060000BB  slot 65535  RVA 0x04DF5A68
    private static void .cctor();
    // 0x060000BC  slot 65535  RVA 0x04DF5AC8
    public void .ctor();
    // 0x060000BD  slot 65535  RVA 0x04DF5AD0
    internal char <.cctor>b__64_0(byte[] b, int i);
    // 0x060000BE  slot 65535  RVA 0x04DF5B44
    internal byte <.cctor>b__64_1(byte[] b, int i);
    // 0x060000BF  slot 65535  RVA 0x04DF5B7C
    internal sbyte <.cctor>b__64_2(byte[] b, int i);
    // 0x060000C0  slot 65535  RVA 0x04DF5BB4
    internal bool <.cctor>b__64_3(byte[] b, int i);
  }

namespace Sirenix.Serialization
{
  // token 0x0200000C
  public class BinaryDataReader : Sirenix.Serialization.BaseDataReader
  {
    // 0x0400000F
    System.Collections.Generic.Dictionary<System.Type, System.Delegate> PrimitiveFromByteMethods;
    // 0x04000010
    byte[] internalBufferBackup;
    // 0x04000011
    byte[] buffer;
    // 0x04000012
    int bufferIndex;
    // 0x04000013
    int bufferEnd;
    // 0x04000014
    System.Nullable<Sirenix.Serialization.EntryType> peekedEntryType;
    // 0x04000015
    Sirenix.Serialization.BinaryEntryType peekedBinaryEntryType;
    // 0x04000016
    string peekedEntryName;
    // 0x04000017
    System.Collections.Generic.Dictionary<int, System.Type> types;
    // 0x06000084  slot 65535  RVA 0x0486BF94
    public void .ctor();
    // 0x06000085  slot 65535  RVA 0x0486C044
    public void .ctor(System.IO.Stream stream, Sirenix.Serialization.DeserializationContext context);
    // 0x06000086  slot 76  RVA 0x0486C120
    public virtual void Dispose();
    // 0x06000087  slot 54  RVA 0x0486C124
    public virtual Sirenix.Serialization.EntryType PeekEntry(string name);
    // 0x06000088  slot 51  RVA 0x04870520
    public virtual bool EnterArray(long length);
    // 0x06000089  slot 49  RVA 0x048707FC
    public virtual bool EnterNode(System.Type type);
    // 0x0600008A  slot 52  RVA 0x04871CAC
    public virtual bool ExitArray();
    // 0x0600008B  slot 50  RVA 0x04871DD8
    public virtual bool ExitNode();
    // 0x0600008C  slot 53  no body
    public virtual bool ReadPrimitiveArray(T[] array);
    // 0x0600008D  slot 73  RVA 0x04871F10
    public virtual bool ReadBoolean(bool value);
    // 0x0600008E  slot 62  RVA 0x04872030
    public virtual bool ReadSByte(sbyte value);
    // 0x0600008F  slot 66  RVA 0x04872144
    public virtual bool ReadByte(byte value);
    // 0x06000090  slot 63  RVA 0x04872258
    public virtual bool ReadInt16(short value);
    // 0x06000091  slot 67  RVA 0x0487236C
    public virtual bool ReadUInt16(ushort value);
    // 0x06000092  slot 64  RVA 0x04872480
    public virtual bool ReadInt32(int value);
    // 0x06000093  slot 68  RVA 0x04872598
    public virtual bool ReadUInt32(uint value);
    // 0x06000094  slot 65  RVA 0x048726AC
    public virtual bool ReadInt64(long value);
    // 0x06000095  slot 69  RVA 0x04872F64
    public virtual bool ReadUInt64(ulong value);
    // 0x06000096  slot 59  RVA 0x048737D8
    public virtual bool ReadChar(char value);
    // 0x06000097  slot 71  RVA 0x04873CD4
    public virtual bool ReadSingle(float value);
    // 0x06000098  slot 72  RVA 0x0487433C
    public virtual bool ReadDouble(double value);
    // 0x06000099  slot 70  RVA 0x048749A4
    public virtual bool ReadDecimal(System.Decimal value);
    // 0x0600009A  slot 57  RVA 0x04875138
    public virtual bool ReadExternalReference(System.Guid guid);
    // 0x0600009B  slot 61  RVA 0x048753AC
    public virtual bool ReadGuid(System.Guid value);
    // 0x0600009C  slot 56  RVA 0x04875620
    public virtual bool ReadExternalReference(int index);
    // 0x0600009D  slot 58  RVA 0x048757CC
    public virtual bool ReadExternalReference(string id);
    // 0x0600009E  slot 74  RVA 0x04875BBC
    public virtual bool ReadNull();
    // 0x0600009F  slot 55  RVA 0x04875C60
    public virtual bool ReadInternalReference(int id);
    // 0x060000A0  slot 60  RVA 0x04875E0C
    public virtual bool ReadString(string value);
    // 0x060000A1  slot 77  RVA 0x048761FC
    public virtual void PrepareNewSerializationSession();
    // 0x060000A2  slot 78  RVA 0x0487626C
    public virtual string GetDataDump();
    // 0x060000A3  slot 65535  RVA 0x04876374
    private string ReadStringValue();
    // 0x060000A4  slot 65535  RVA 0x048766C8
    private void SkipStringValue();
    // 0x060000A5  slot 65535  RVA 0x04876860
    private void SkipPeekedEntryContent();
    // 0x060000A6  slot 65535  RVA 0x048785B4
    private bool SkipBuffer(int amount);
    // 0x060000A7  slot 65535  RVA 0x048785D4
    private System.Type ReadTypeEntry();
    // 0x060000A8  slot 65535  RVA 0x04878F80
    private void MarkEntryContentConsumed();
    // 0x060000A9  slot 79  RVA 0x04878F90
    protected virtual Sirenix.Serialization.EntryType PeekEntry();
    // 0x060000AA  slot 80  RVA 0x04878FC0
    protected virtual Sirenix.Serialization.EntryType ReadToNextEntry();
    // 0x060000AB  slot 65535  RVA 0x04878FFC
    private bool UNSAFE_Read_1_Byte(byte value);
    // 0x060000AC  slot 65535  RVA 0x04879084
    private bool UNSAFE_Read_1_SByte(sbyte value);
    // 0x060000AD  slot 65535  RVA 0x0487910C
    private bool UNSAFE_Read_2_Int16(short value);
    // 0x060000AE  slot 65535  RVA 0x04879224
    private bool UNSAFE_Read_2_UInt16(ushort value);
    // 0x060000AF  slot 65535  RVA 0x0487933C
    private bool UNSAFE_Read_2_Char(char value);
    // 0x060000B0  slot 65535  RVA 0x04879454
    private bool UNSAFE_Read_4_Int32(int value);
    // 0x060000B1  slot 65535  RVA 0x0487957C
    private bool UNSAFE_Read_4_UInt32(uint value);
    // 0x060000B2  slot 65535  RVA 0x048796A4
    private bool UNSAFE_Read_4_Float32(float value);
    // 0x060000B3  slot 65535  RVA 0x048797F8
    private bool UNSAFE_Read_8_Int64(long value);
    // 0x060000B4  slot 65535  RVA 0x048799A0
    private bool UNSAFE_Read_8_UInt64(ulong value);
    // 0x060000B5  slot 65535  RVA 0x04879B48
    private bool UNSAFE_Read_8_Float64(double value);
    // 0x060000B6  slot 65535  RVA 0x04879CF0
    private bool UNSAFE_Read_16_Decimal(System.Decimal value);
    // 0x060000B7  slot 65535  RVA 0x04879EE8
    private bool UNSAFE_Read_16_Guid(System.Guid value);
    // 0x060000B8  slot 65535  RVA 0x0487A0E0
    private bool HasBufferData(int amount);
    // 0x060000B9  slot 65535  RVA 0x0487A124
    private void ReadEntireStreamToBuffer();
    // 0x060000BA  slot 65535  RVA 0x0487A430
    private static void .cctor();
  }
}

  // token 0x02000010
  private sealed struct Struct256Bit
  {
    // 0x04000023
    System.Decimal d1;
    // 0x04000024
    System.Decimal d2;
  }

  // token 0x02000011
  private sealed class <>c
  {
    // 0x04000025
    <>c <>9;
    // 0x060000FF  slot 65535  RVA 0x04DF5BF4
    private static void .cctor();
    // 0x06000100  slot 65535  RVA 0x04DF5C54
    public void .ctor();
    // 0x06000101  slot 65535  RVA 0x04DF5C5C
    internal void <.cctor>b__70_0(byte[] b, int i, char v);
    // 0x06000102  slot 65535  RVA 0x04DF5CD8
    internal void <.cctor>b__70_1(byte[] b, int i, byte v);
    // 0x06000103  slot 65535  RVA 0x04DF5D10
    internal void <.cctor>b__70_2(byte[] b, int i, sbyte v);
    // 0x06000104  slot 65535  RVA 0x04DF5D48
    internal void <.cctor>b__70_3(byte[] b, int i, bool v);
  }

namespace Sirenix.Serialization
{
  // token 0x0200000F
  public class BinaryDataWriter : Sirenix.Serialization.BaseDataWriter
  {
    // 0x0400001B
    System.Collections.Generic.Dictionary<System.Type, System.Delegate> PrimitiveGetBytesMethods;
    // 0x0400001C
    System.Collections.Generic.Dictionary<System.Type, int> PrimitiveSizes;
    // 0x0400001D
    byte[] small_buffer;
    // 0x0400001E
    byte[] buffer;
    // 0x0400001F
    int bufferIndex;
    // 0x04000020
    System.Collections.Generic.Dictionary<System.Type, int> types;
    // 0x04000021
    bool CompressStringsTo8BitWhenPossible;
    // 0x04000022
    System.Collections.Generic.Dictionary<System.Type, System.Action<Sirenix.Serialization.BinaryDataWriter, object>> PrimitiveArrayWriters;
    // 0x060000C1  slot 65535  RVA 0x0487AD88
    public void .ctor();
    // 0x060000C2  slot 65535  RVA 0x0487AE84
    public void .ctor(System.IO.Stream stream, Sirenix.Serialization.SerializationContext context);
    // 0x060000C3  slot 50  RVA 0x0487AFBC
    public virtual void BeginArrayNode(long length);
    // 0x060000C4  slot 47  RVA 0x0487B1DC
    public virtual void BeginReferenceNode(string name, System.Type type, int id);
    // 0x060000C5  slot 48  RVA 0x0487C184
    public virtual void BeginStructNode(string name, System.Type type);
    // 0x060000C6  slot 73  RVA 0x0487C6B0
    public virtual void Dispose();
    // 0x060000C7  slot 51  RVA 0x0487C6C0
    public virtual void EndArrayNode();
    // 0x060000C8  slot 49  RVA 0x0487C7A0
    public virtual void EndNode(string name);
    // 0x060000C9  slot 65535  RVA 0x0487C880
    private static void WritePrimitiveArray_byte(Sirenix.Serialization.BinaryDataWriter writer, object o);
    // 0x060000CA  slot 65535  RVA 0x0487CB5C
    private static void WritePrimitiveArray_sbyte(Sirenix.Serialization.BinaryDataWriter writer, object o);
    // 0x060000CB  slot 65535  RVA 0x0487D070
    private static void WritePrimitiveArray_bool(Sirenix.Serialization.BinaryDataWriter writer, object o);
    // 0x060000CC  slot 65535  RVA 0x0487D584
    private static void WritePrimitiveArray_char(Sirenix.Serialization.BinaryDataWriter writer, object o);
    // 0x060000CD  slot 65535  RVA 0x0487DCAC
    private static void WritePrimitiveArray_short(Sirenix.Serialization.BinaryDataWriter writer, object o);
    // 0x060000CE  slot 65535  RVA 0x0487E3D4
    private static void WritePrimitiveArray_int(Sirenix.Serialization.BinaryDataWriter writer, object o);
    // 0x060000CF  slot 65535  RVA 0x0487EB08
    private static void WritePrimitiveArray_long(Sirenix.Serialization.BinaryDataWriter writer, object o);
    // 0x060000D0  slot 65535  RVA 0x0487F2BC
    private static void WritePrimitiveArray_ushort(Sirenix.Serialization.BinaryDataWriter writer, object o);
    // 0x060000D1  slot 65535  RVA 0x0487F9E4
    private static void WritePrimitiveArray_uint(Sirenix.Serialization.BinaryDataWriter writer, object o);
    // 0x060000D2  slot 65535  RVA 0x0488011C
    private static void WritePrimitiveArray_ulong(Sirenix.Serialization.BinaryDataWriter writer, object o);
    // 0x060000D3  slot 65535  RVA 0x048808D0
    private static void WritePrimitiveArray_decimal(Sirenix.Serialization.BinaryDataWriter writer, object o);
    // 0x060000D4  slot 65535  RVA 0x048810E4
    private static void WritePrimitiveArray_float(Sirenix.Serialization.BinaryDataWriter writer, object o);
    // 0x060000D5  slot 65535  RVA 0x04881888
    private static void WritePrimitiveArray_double(Sirenix.Serialization.BinaryDataWriter writer, object o);
    // 0x060000D6  slot 65535  RVA 0x04882040
    private static void WritePrimitiveArray_Guid(Sirenix.Serialization.BinaryDataWriter writer, object o);
    // 0x060000D7  slot 52  no body
    public virtual void WritePrimitiveArray(T[] array);
    // 0x060000D8  slot 72  RVA 0x048828B0
    public virtual void WriteBoolean(string name, bool value);
    // 0x060000D9  slot 65  RVA 0x04882A8C
    public virtual void WriteByte(string name, byte value);
    // 0x060000DA  slot 58  RVA 0x04882C64
    public virtual void WriteChar(string name, char value);
    // 0x060000DB  slot 69  RVA 0x04882F34
    public virtual void WriteDecimal(string name, System.Decimal value);
    // 0x060000DC  slot 71  RVA 0x04883260
    public virtual void WriteDouble(string name, double value);
    // 0x060000DD  slot 60  RVA 0x04883540
    public virtual void WriteGuid(string name, System.Guid value);
    // 0x060000DE  slot 56  RVA 0x04883868
    public virtual void WriteExternalReference(string name, System.Guid guid);
    // 0x060000DF  slot 55  RVA 0x04883B90
    public virtual void WriteExternalReference(string name, int index);
    // 0x060000E0  slot 57  RVA 0x04883E80
    public virtual void WriteExternalReference(string name, string id);
    // 0x060000E1  slot 63  RVA 0x04883FDC
    public virtual void WriteInt32(string name, int value);
    // 0x060000E2  slot 64  RVA 0x048842CC
    public virtual void WriteInt64(string name, long value);
    // 0x060000E3  slot 53  RVA 0x048845A0
    public virtual void WriteNull(string name);
    // 0x060000E4  slot 54  RVA 0x048846AC
    public virtual void WriteInternalReference(string name, int id);
    // 0x060000E5  slot 61  RVA 0x0488499C
    public virtual void WriteSByte(string name, sbyte value);
    // 0x060000E6  slot 62  RVA 0x04884B74
    public virtual void WriteInt16(string name, short value);
    // 0x060000E7  slot 70  RVA 0x04884E44
    public virtual void WriteSingle(string name, float value);
    // 0x060000E8  slot 59  RVA 0x04885208
    public virtual void WriteString(string name, string value);
    // 0x060000E9  slot 67  RVA 0x04885324
    public virtual void WriteUInt32(string name, uint value);
    // 0x060000EA  slot 68  RVA 0x04885614
    public virtual void WriteUInt64(string name, ulong value);
    // 0x060000EB  slot 66  RVA 0x048858E8
    public virtual void WriteUInt16(string name, ushort value);
    // 0x060000EC  slot 74  RVA 0x04885BB8
    public virtual void PrepareNewSerializationSession();
    // 0x060000ED  slot 75  RVA 0x04885C18
    public virtual string GetDataDump();
    // 0x060000EE  slot 65535  RVA 0x04885E38
    private void WriteType(System.Type type);
    // 0x060000EF  slot 65535  RVA 0x0487B7F0
    private void WriteStringFast(string value);
    // 0x060000F0  slot 46  RVA 0x048862B8
    public virtual void FlushToStream();
    // 0x060000F1  slot 65535  RVA 0x04886320
    private void UNSAFE_WriteToBuffer_2_Char(char value);
    // 0x060000F2  slot 65535  RVA 0x048863EC
    private void UNSAFE_WriteToBuffer_2_Int16(short value);
    // 0x060000F3  slot 65535  RVA 0x048864B8
    private void UNSAFE_WriteToBuffer_2_UInt16(ushort value);
    // 0x060000F4  slot 65535  RVA 0x04886584
    private void UNSAFE_WriteToBuffer_4_Int32(int value);
    // 0x060000F5  slot 65535  RVA 0x04886660
    private void UNSAFE_WriteToBuffer_4_UInt32(uint value);
    // 0x060000F6  slot 65535  RVA 0x0488673C
    private void UNSAFE_WriteToBuffer_4_Float32(float value);
    // 0x060000F7  slot 65535  RVA 0x04886888
    private void UNSAFE_WriteToBuffer_8_Int64(long value);
    // 0x060000F8  slot 65535  RVA 0x048869DC
    private void UNSAFE_WriteToBuffer_8_UInt64(ulong value);
    // 0x060000F9  slot 65535  RVA 0x04886B30
    private void UNSAFE_WriteToBuffer_8_Float64(double value);
    // 0x060000FA  slot 65535  RVA 0x04886C8C
    private void UNSAFE_WriteToBuffer_16_Decimal(System.Decimal value);
    // 0x060000FB  slot 65535  RVA 0x04886E34
    private void UNSAFE_WriteToBuffer_16_Guid(System.Guid value);
    // 0x060000FC  slot 65535  RVA 0x04886FD8
    private void EnsureBufferSpace(int space);
    // 0x060000FD  slot 65535  RVA 0x04887078
    private bool TryEnsureBufferSpace(int space);
    // 0x060000FE  slot 65535  RVA 0x048870CC
    private static void .cctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000012
  public sealed enum BinaryEntryType
  {
    // 0x04000026
    byte value__;
    // 0x04000027
    Sirenix.Serialization.BinaryEntryType Invalid;
    // 0x04000028
    Sirenix.Serialization.BinaryEntryType NamedStartOfReferenceNode;
    // 0x04000029
    Sirenix.Serialization.BinaryEntryType UnnamedStartOfReferenceNode;
    // 0x0400002A
    Sirenix.Serialization.BinaryEntryType NamedStartOfStructNode;
    // 0x0400002B
    Sirenix.Serialization.BinaryEntryType UnnamedStartOfStructNode;
    // 0x0400002C
    Sirenix.Serialization.BinaryEntryType EndOfNode;
    // 0x0400002D
    Sirenix.Serialization.BinaryEntryType StartOfArray;
    // 0x0400002E
    Sirenix.Serialization.BinaryEntryType EndOfArray;
    // 0x0400002F
    Sirenix.Serialization.BinaryEntryType PrimitiveArray;
    // 0x04000030
    Sirenix.Serialization.BinaryEntryType NamedInternalReference;
    // 0x04000031
    Sirenix.Serialization.BinaryEntryType UnnamedInternalReference;
    // 0x04000032
    Sirenix.Serialization.BinaryEntryType NamedExternalReferenceByIndex;
    // 0x04000033
    Sirenix.Serialization.BinaryEntryType UnnamedExternalReferenceByIndex;
    // 0x04000034
    Sirenix.Serialization.BinaryEntryType NamedExternalReferenceByGuid;
    // 0x04000035
    Sirenix.Serialization.BinaryEntryType UnnamedExternalReferenceByGuid;
    // 0x04000036
    Sirenix.Serialization.BinaryEntryType NamedSByte;
    // 0x04000037
    Sirenix.Serialization.BinaryEntryType UnnamedSByte;
    // 0x04000038
    Sirenix.Serialization.BinaryEntryType NamedByte;
    // 0x04000039
    Sirenix.Serialization.BinaryEntryType UnnamedByte;
    // 0x0400003A
    Sirenix.Serialization.BinaryEntryType NamedShort;
    // 0x0400003B
    Sirenix.Serialization.BinaryEntryType UnnamedShort;
    // 0x0400003C
    Sirenix.Serialization.BinaryEntryType NamedUShort;
    // 0x0400003D
    Sirenix.Serialization.BinaryEntryType UnnamedUShort;
    // 0x0400003E
    Sirenix.Serialization.BinaryEntryType NamedInt;
    // 0x0400003F
    Sirenix.Serialization.BinaryEntryType UnnamedInt;
    // 0x04000040
    Sirenix.Serialization.BinaryEntryType NamedUInt;
    // 0x04000041
    Sirenix.Serialization.BinaryEntryType UnnamedUInt;
    // 0x04000042
    Sirenix.Serialization.BinaryEntryType NamedLong;
    // 0x04000043
    Sirenix.Serialization.BinaryEntryType UnnamedLong;
    // 0x04000044
    Sirenix.Serialization.BinaryEntryType NamedULong;
    // 0x04000045
    Sirenix.Serialization.BinaryEntryType UnnamedULong;
    // 0x04000046
    Sirenix.Serialization.BinaryEntryType NamedFloat;
    // 0x04000047
    Sirenix.Serialization.BinaryEntryType UnnamedFloat;
    // 0x04000048
    Sirenix.Serialization.BinaryEntryType NamedDouble;
    // 0x04000049
    Sirenix.Serialization.BinaryEntryType UnnamedDouble;
    // 0x0400004A
    Sirenix.Serialization.BinaryEntryType NamedDecimal;
    // 0x0400004B
    Sirenix.Serialization.BinaryEntryType UnnamedDecimal;
    // 0x0400004C
    Sirenix.Serialization.BinaryEntryType NamedChar;
    // 0x0400004D
    Sirenix.Serialization.BinaryEntryType UnnamedChar;
    // 0x0400004E
    Sirenix.Serialization.BinaryEntryType NamedString;
    // 0x0400004F
    Sirenix.Serialization.BinaryEntryType UnnamedString;
    // 0x04000050
    Sirenix.Serialization.BinaryEntryType NamedGuid;
    // 0x04000051
    Sirenix.Serialization.BinaryEntryType UnnamedGuid;
    // 0x04000052
    Sirenix.Serialization.BinaryEntryType NamedBoolean;
    // 0x04000053
    Sirenix.Serialization.BinaryEntryType UnnamedBoolean;
    // 0x04000054
    Sirenix.Serialization.BinaryEntryType NamedNull;
    // 0x04000055
    Sirenix.Serialization.BinaryEntryType UnnamedNull;
    // 0x04000056
    Sirenix.Serialization.BinaryEntryType TypeName;
    // 0x04000057
    Sirenix.Serialization.BinaryEntryType TypeID;
    // 0x04000058
    Sirenix.Serialization.BinaryEntryType EndOfStream;
    // 0x04000059
    Sirenix.Serialization.BinaryEntryType NamedExternalReferenceByString;
    // 0x0400005A
    Sirenix.Serialization.BinaryEntryType UnnamedExternalReferenceByString;
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000013
  public interface IDataReader
  {
    // 0x06000105  slot 0  no body
    public virtual Sirenix.Serialization.TwoWaySerializationBinder get_Binder();
    // 0x06000106  slot 1  no body
    public virtual void set_Binder(Sirenix.Serialization.TwoWaySerializationBinder value);
    // 0x06000107  slot 2  no body
    public virtual System.IO.Stream get_Stream();
    // 0x06000108  slot 3  no body
    public virtual void set_Stream(System.IO.Stream value);
    // 0x06000109  slot 4  no body
    public virtual bool get_IsInArrayNode();
    // 0x0600010A  slot 5  no body
    public virtual string get_CurrentNodeName();
    // 0x0600010B  slot 6  no body
    public virtual int get_CurrentNodeId();
    // 0x0600010C  slot 7  no body
    public virtual int get_CurrentNodeDepth();
    // 0x0600010D  slot 8  no body
    public virtual Sirenix.Serialization.DeserializationContext get_Context();
    // 0x0600010E  slot 9  no body
    public virtual void set_Context(Sirenix.Serialization.DeserializationContext value);
    // 0x0600010F  slot 10  no body
    public virtual string GetDataDump();
    // 0x06000110  slot 11  no body
    public virtual bool EnterNode(System.Type type);
    // 0x06000111  slot 12  no body
    public virtual bool ExitNode();
    // 0x06000112  slot 13  no body
    public virtual bool EnterArray(long length);
    // 0x06000113  slot 14  no body
    public virtual bool ExitArray();
    // 0x06000114  slot 15  no body
    public virtual bool ReadPrimitiveArray(T[] array);
    // 0x06000115  slot 16  no body
    public virtual Sirenix.Serialization.EntryType PeekEntry(string name);
    // 0x06000116  slot 17  no body
    public virtual bool ReadInternalReference(int id);
    // 0x06000117  slot 18  no body
    public virtual bool ReadExternalReference(int index);
    // 0x06000118  slot 19  no body
    public virtual bool ReadExternalReference(System.Guid guid);
    // 0x06000119  slot 20  no body
    public virtual bool ReadExternalReference(string id);
    // 0x0600011A  slot 21  no body
    public virtual bool ReadChar(char value);
    // 0x0600011B  slot 22  no body
    public virtual bool ReadString(string value);
    // 0x0600011C  slot 23  no body
    public virtual bool ReadGuid(System.Guid value);
    // 0x0600011D  slot 24  no body
    public virtual bool ReadSByte(sbyte value);
    // 0x0600011E  slot 25  no body
    public virtual bool ReadInt16(short value);
    // 0x0600011F  slot 26  no body
    public virtual bool ReadInt32(int value);
    // 0x06000120  slot 27  no body
    public virtual bool ReadInt64(long value);
    // 0x06000121  slot 28  no body
    public virtual bool ReadByte(byte value);
    // 0x06000122  slot 29  no body
    public virtual bool ReadUInt16(ushort value);
    // 0x06000123  slot 30  no body
    public virtual bool ReadUInt32(uint value);
    // 0x06000124  slot 31  no body
    public virtual bool ReadUInt64(ulong value);
    // 0x06000125  slot 32  no body
    public virtual bool ReadDecimal(System.Decimal value);
    // 0x06000126  slot 33  no body
    public virtual bool ReadSingle(float value);
    // 0x06000127  slot 34  no body
    public virtual bool ReadDouble(double value);
    // 0x06000128  slot 35  no body
    public virtual bool ReadBoolean(bool value);
    // 0x06000129  slot 36  no body
    public virtual bool ReadNull();
    // 0x0600012A  slot 37  no body
    public virtual void SkipEntry();
    // 0x0600012B  slot 38  no body
    public virtual void PrepareNewSerializationSession();
    // 0x17000012
    public T Binder { get; set; }
    // 0x17000013
    public T Stream { get; set; }
    // 0x17000014
    public T IsInArrayNode { get; set; }
    // 0x17000015
    public T CurrentNodeName { get; set; }
    // 0x17000016
    public T CurrentNodeId { get; set; }
    // 0x17000017
    public T CurrentNodeDepth { get; set; }
    // 0x17000018
    public T Context { get; set; }
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000014
  public interface IDataWriter
  {
    // 0x0600012C  slot 0  no body
    public virtual Sirenix.Serialization.TwoWaySerializationBinder get_Binder();
    // 0x0600012D  slot 1  no body
    public virtual void set_Binder(Sirenix.Serialization.TwoWaySerializationBinder value);
    // 0x0600012E  slot 2  no body
    public virtual System.IO.Stream get_Stream();
    // 0x0600012F  slot 3  no body
    public virtual void set_Stream(System.IO.Stream value);
    // 0x06000130  slot 4  no body
    public virtual bool get_IsInArrayNode();
    // 0x06000131  slot 5  no body
    public virtual Sirenix.Serialization.SerializationContext get_Context();
    // 0x06000132  slot 6  no body
    public virtual void set_Context(Sirenix.Serialization.SerializationContext value);
    // 0x06000133  slot 7  no body
    public virtual string GetDataDump();
    // 0x06000134  slot 8  no body
    public virtual void FlushToStream();
    // 0x06000135  slot 9  no body
    public virtual void BeginReferenceNode(string name, System.Type type, int id);
    // 0x06000136  slot 10  no body
    public virtual void BeginStructNode(string name, System.Type type);
    // 0x06000137  slot 11  no body
    public virtual void EndNode(string name);
    // 0x06000138  slot 12  no body
    public virtual void BeginArrayNode(long length);
    // 0x06000139  slot 13  no body
    public virtual void EndArrayNode();
    // 0x0600013A  slot 14  no body
    public virtual void WritePrimitiveArray(T[] array);
    // 0x0600013B  slot 15  no body
    public virtual void WriteNull(string name);
    // 0x0600013C  slot 16  no body
    public virtual void WriteInternalReference(string name, int id);
    // 0x0600013D  slot 17  no body
    public virtual void WriteExternalReference(string name, int index);
    // 0x0600013E  slot 18  no body
    public virtual void WriteExternalReference(string name, System.Guid guid);
    // 0x0600013F  slot 19  no body
    public virtual void WriteExternalReference(string name, string id);
    // 0x06000140  slot 20  no body
    public virtual void WriteChar(string name, char value);
    // 0x06000141  slot 21  no body
    public virtual void WriteString(string name, string value);
    // 0x06000142  slot 22  no body
    public virtual void WriteGuid(string name, System.Guid value);
    // 0x06000143  slot 23  no body
    public virtual void WriteSByte(string name, sbyte value);
    // 0x06000144  slot 24  no body
    public virtual void WriteInt16(string name, short value);
    // 0x06000145  slot 25  no body
    public virtual void WriteInt32(string name, int value);
    // 0x06000146  slot 26  no body
    public virtual void WriteInt64(string name, long value);
    // 0x06000147  slot 27  no body
    public virtual void WriteByte(string name, byte value);
    // 0x06000148  slot 28  no body
    public virtual void WriteUInt16(string name, ushort value);
    // 0x06000149  slot 29  no body
    public virtual void WriteUInt32(string name, uint value);
    // 0x0600014A  slot 30  no body
    public virtual void WriteUInt64(string name, ulong value);
    // 0x0600014B  slot 31  no body
    public virtual void WriteDecimal(string name, System.Decimal value);
    // 0x0600014C  slot 32  no body
    public virtual void WriteSingle(string name, float value);
    // 0x0600014D  slot 33  no body
    public virtual void WriteDouble(string name, double value);
    // 0x0600014E  slot 34  no body
    public virtual void WriteBoolean(string name, bool value);
    // 0x0600014F  slot 35  no body
    public virtual void PrepareNewSerializationSession();
    // 0x17000019
    public T Binder { get; set; }
    // 0x1700001A
    public T Stream { get; set; }
    // 0x1700001B
    public T IsInArrayNode { get; set; }
    // 0x1700001C
    public T Context { get; set; }
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000015
  public sealed interface JsonConfig
  {
    // 0x0400005B
    string ID_SIG;
    // 0x0400005C
    string TYPE_SIG;
    // 0x0400005D
    string REGULAR_ARRAY_LENGTH_SIG;
    // 0x0400005E
    string PRIMITIVE_ARRAY_LENGTH_SIG;
    // 0x0400005F
    string REGULAR_ARRAY_CONTENT_SIG;
    // 0x04000060
    string PRIMITIVE_ARRAY_CONTENT_SIG;
    // 0x04000061
    string INTERNAL_REF_SIG;
    // 0x04000062
    string EXTERNAL_INDEX_REF_SIG;
    // 0x04000063
    string EXTERNAL_GUID_REF_SIG;
    // 0x04000064
    string EXTERNAL_STRING_REF_SIG_OLD;
    // 0x04000065
    string EXTERNAL_STRING_REF_SIG_FIXED;
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000016
  public class JsonDataReader : Sirenix.Serialization.BaseDataReader
  {
    // 0x04000066
    Sirenix.Serialization.JsonTextReader reader;
    // 0x04000067
    System.Nullable<Sirenix.Serialization.EntryType> peekedEntryType;
    // 0x04000068
    string peekedEntryName;
    // 0x04000069
    string peekedEntryContent;
    // 0x0400006A
    System.Collections.Generic.Dictionary<int, System.Type> seenTypes;
    // 0x0400006B
    System.Collections.Generic.Dictionary<System.Type, System.Delegate> primitiveArrayReaders;
    // 0x06000150  slot 65535  RVA 0x0388A4F0
    public void .ctor();
    // 0x06000151  slot 65535  RVA 0x0388A4FC
    public void .ctor(System.IO.Stream stream, Sirenix.Serialization.DeserializationContext context);
    // 0x06000152  slot 47  RVA 0x0388AE40
    public virtual System.IO.Stream get_Stream();
    // 0x06000153  slot 48  RVA 0x0388AE48
    public virtual void set_Stream(System.IO.Stream value);
    // 0x06000154  slot 76  RVA 0x0388AEE0
    public virtual void Dispose();
    // 0x06000155  slot 54  RVA 0x0388AEFC
    public virtual Sirenix.Serialization.EntryType PeekEntry(string name);
    // 0x06000156  slot 49  RVA 0x0388AFD8
    public virtual bool EnterNode(System.Type type);
    // 0x06000157  slot 50  RVA 0x0388B4B4
    public virtual bool ExitNode();
    // 0x06000158  slot 51  RVA 0x0388B5FC
    public virtual bool EnterArray(long length);
    // 0x06000159  slot 52  RVA 0x0388B858
    public virtual bool ExitArray();
    // 0x0600015A  slot 53  no body
    public virtual bool ReadPrimitiveArray(T[] array);
    // 0x0600015B  slot 73  RVA 0x0388B990
    public virtual bool ReadBoolean(bool value);
    // 0x0600015C  slot 55  RVA 0x0388BB0C
    public virtual bool ReadInternalReference(int id);
    // 0x0600015D  slot 56  RVA 0x0388BDD4
    public virtual bool ReadExternalReference(int index);
    // 0x0600015E  slot 57  RVA 0x0388BEC4
    public virtual bool ReadExternalReference(System.Guid guid);
    // 0x0600015F  slot 58  RVA 0x0388C1E0
    public virtual bool ReadExternalReference(string id);
    // 0x06000160  slot 59  RVA 0x0388C348
    public virtual bool ReadChar(char value);
    // 0x06000161  slot 60  RVA 0x0388C444
    public virtual bool ReadString(string value);
    // 0x06000162  slot 61  RVA 0x0388C548
    public virtual bool ReadGuid(System.Guid value);
    // 0x06000163  slot 62  RVA 0x0388C81C
    public virtual bool ReadSByte(sbyte value);
    // 0x06000164  slot 63  RVA 0x0388C930
    public virtual bool ReadInt16(short value);
    // 0x06000165  slot 64  RVA 0x0388CA44
    public virtual bool ReadInt32(int value);
    // 0x06000166  slot 65  RVA 0x0388CB5C
    public virtual bool ReadInt64(long value);
    // 0x06000167  slot 66  RVA 0x0388CD14
    public virtual bool ReadByte(byte value);
    // 0x06000168  slot 67  RVA 0x0388CE28
    public virtual bool ReadUInt16(ushort value);
    // 0x06000169  slot 68  RVA 0x0388CF3C
    public virtual bool ReadUInt32(uint value);
    // 0x0600016A  slot 69  RVA 0x0388D050
    public virtual bool ReadUInt64(ulong value);
    // 0x0600016B  slot 70  RVA 0x0388D208
    public virtual bool ReadDecimal(System.Decimal value);
    // 0x0600016C  slot 71  RVA 0x0388D3F8
    public virtual bool ReadSingle(float value);
    // 0x0600016D  slot 72  RVA 0x0388D5B4
    public virtual bool ReadDouble(double value);
    // 0x0600016E  slot 74  RVA 0x0388D7A4
    public virtual bool ReadNull();
    // 0x0600016F  slot 77  RVA 0x0388D840
    public virtual void PrepareNewSerializationSession();
    // 0x06000170  slot 78  RVA 0x0388D8B8
    public virtual string GetDataDump();
    // 0x06000171  slot 79  RVA 0x0388DA98
    protected virtual Sirenix.Serialization.EntryType PeekEntry();
    // 0x06000172  slot 80  RVA 0x0388DAC8
    protected virtual Sirenix.Serialization.EntryType ReadToNextEntry();
    // 0x06000173  slot 65535  RVA 0x0388BA98
    private void MarkEntryConsumed();
    // 0x06000174  slot 65535  RVA 0x0388BBFC
    private bool ReadAnyIntReference(int value);
    // 0x06000175  slot 65535  RVA 0x0388DAFC
    private char <.ctor>b__7_0();
    // 0x06000176  slot 65535  RVA 0x0388DB30
    private sbyte <.ctor>b__7_1();
    // 0x06000177  slot 65535  RVA 0x0388DB64
    private short <.ctor>b__7_2();
    // 0x06000178  slot 65535  RVA 0x0388DB98
    private int <.ctor>b__7_3();
    // 0x06000179  slot 65535  RVA 0x0388DBCC
    private long <.ctor>b__7_4();
    // 0x0600017A  slot 65535  RVA 0x0388DC00
    private byte <.ctor>b__7_5();
    // 0x0600017B  slot 65535  RVA 0x0388DC34
    private ushort <.ctor>b__7_6();
    // 0x0600017C  slot 65535  RVA 0x0388DC68
    private uint <.ctor>b__7_7();
    // 0x0600017D  slot 65535  RVA 0x0388DC9C
    private ulong <.ctor>b__7_8();
    // 0x0600017E  slot 65535  RVA 0x0388DCD0
    private System.Decimal <.ctor>b__7_9();
    // 0x0600017F  slot 65535  RVA 0x0388DD04
    private bool <.ctor>b__7_10();
    // 0x06000180  slot 65535  RVA 0x0388DD38
    private float <.ctor>b__7_11();
    // 0x06000181  slot 65535  RVA 0x0388DD6C
    private double <.ctor>b__7_12();
    // 0x06000182  slot 65535  RVA 0x0388DDA0
    private System.Guid <.ctor>b__7_13();
    // 0x1700001D
    public T Stream { get; set; }
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000017
  public class JsonDataWriter : Sirenix.Serialization.BaseDataWriter
  {
    // 0x0400006C
    uint[] ByteToHexCharLookup;
    // 0x0400006D
    string NEW_LINE;
    // 0x0400006E
    bool justStarted;
    // 0x0400006F
    bool forceNoSeparatorNextLine;
    // 0x04000070
    System.Collections.Generic.Dictionary<System.Type, System.Delegate> primitiveTypeWriters;
    // 0x04000071
    System.Collections.Generic.Dictionary<System.Type, int> seenTypes;
    // 0x04000072
    byte[] buffer;
    // 0x04000073
    int bufferIndex;
    // 0x04000074
    bool FormatAsReadable;
    // 0x04000075
    bool EnableTypeOptimization;
    // 0x06000183  slot 65535  RVA 0x0388DDD4
    public void .ctor();
    // 0x06000184  slot 65535  RVA 0x0388DDE4
    public void .ctor(System.IO.Stream stream, Sirenix.Serialization.SerializationContext context, bool formatAsReadable);
    // 0x06000185  slot 65535  RVA 0x0388E688
    public void MarkJustStarted();
    // 0x06000186  slot 46  RVA 0x0388E694
    public virtual void FlushToStream();
    // 0x06000187  slot 47  RVA 0x0388E700
    public virtual void BeginReferenceNode(string name, System.Type type, int id);
    // 0x06000188  slot 48  RVA 0x0388EC28
    public virtual void BeginStructNode(string name, System.Type type);
    // 0x06000189  slot 49  RVA 0x0388ED04
    public virtual void EndNode(string name);
    // 0x0600018A  slot 50  RVA 0x0388F008
    public virtual void BeginArrayNode(long length);
    // 0x0600018B  slot 51  RVA 0x0388F0BC
    public virtual void EndArrayNode();
    // 0x0600018C  slot 52  no body
    public virtual void WritePrimitiveArray(T[] array);
    // 0x0600018D  slot 72  RVA 0x0388F134
    public virtual void WriteBoolean(string name, bool value);
    // 0x0600018E  slot 65  RVA 0x0388F1B8
    public virtual void WriteByte(string name, byte value);
    // 0x0600018F  slot 58  RVA 0x0388F1CC
    public virtual void WriteChar(string name, char value);
    // 0x06000190  slot 69  RVA 0x0388F26C
    public virtual void WriteDecimal(string name, System.Decimal value);
    // 0x06000191  slot 71  RVA 0x0388F320
    public virtual void WriteDouble(string name, double value);
    // 0x06000192  slot 63  RVA 0x0388F3CC
    public virtual void WriteInt32(string name, int value);
    // 0x06000193  slot 64  RVA 0x0388F3E0
    public virtual void WriteInt64(string name, long value);
    // 0x06000194  slot 53  RVA 0x0388F48C
    public virtual void WriteNull(string name);
    // 0x06000195  slot 54  RVA 0x0388F4E8
    public virtual void WriteInternalReference(string name, int id);
    // 0x06000196  slot 61  RVA 0x0388F5BC
    public virtual void WriteSByte(string name, sbyte value);
    // 0x06000197  slot 62  RVA 0x0388F5D0
    public virtual void WriteInt16(string name, short value);
    // 0x06000198  slot 70  RVA 0x0388F5E4
    public virtual void WriteSingle(string name, float value);
    // 0x06000199  slot 59  RVA 0x0388F690
    public virtual void WriteString(string name, string value);
    // 0x0600019A  slot 60  RVA 0x0388FE30
    public virtual void WriteGuid(string name, System.Guid value);
    // 0x0600019B  slot 67  RVA 0x0388FEE4
    public virtual void WriteUInt32(string name, uint value);
    // 0x0600019C  slot 68  RVA 0x0388FEF8
    public virtual void WriteUInt64(string name, ulong value);
    // 0x0600019D  slot 55  RVA 0x0388FFA4
    public virtual void WriteExternalReference(string name, int index);
    // 0x0600019E  slot 56  RVA 0x03890078
    public virtual void WriteExternalReference(string name, System.Guid guid);
    // 0x0600019F  slot 57  RVA 0x03890154
    public virtual void WriteExternalReference(string name, string id);
    // 0x060001A0  slot 66  RVA 0x038902B4
    public virtual void WriteUInt16(string name, ushort value);
    // 0x060001A1  slot 73  RVA 0x038902C8
    public virtual void Dispose();
    // 0x060001A2  slot 74  RVA 0x038902CC
    public virtual void PrepareNewSerializationSession();
    // 0x060001A3  slot 75  RVA 0x03890338
    public virtual string GetDataDump();
    // 0x060001A4  slot 65535  RVA 0x0388E81C
    private void WriteEntry(string name, string contents);
    // 0x060001A5  slot 65535  RVA 0x03890534
    private void WriteEntry(string name, string contents, char surroundContentsWith);
    // 0x060001A6  slot 65535  RVA 0x0388EA04
    private void WriteTypeEntry(System.Type type);
    // 0x060001A7  slot 65535  RVA 0x0388ED7C
    private void StartNewLine(bool noSeparator);
    // 0x060001A8  slot 65535  RVA 0x0388EF68
    private void EnsureBufferSpace(int space);
    // 0x060001A9  slot 65535  RVA 0x0388F8A0
    private void Buffer_WriteString_WithEscape(string str);
    // 0x060001AA  slot 65535  RVA 0x03890798
    private static uint[] CreateByteToHexLookup();
    // 0x060001AB  slot 65535  RVA 0x038908D0
    private static void .cctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000018
  public class JsonTextReader
  {
    // 0x04000076
    System.Collections.Generic.Dictionary<char, System.Nullable<Sirenix.Serialization.EntryType>> EntryDelineators;
    // 0x04000077
    System.Collections.Generic.Dictionary<char, char> UnescapeDictionary;
    // 0x04000078
    System.IO.StreamReader reader;
    // 0x04000079
    int bufferIndex;
    // 0x0400007A
    char[] buffer;
    // 0x0400007B
    System.Nullable<char> lastReadChar;
    // 0x0400007C
    System.Nullable<char> peekedChar;
    // 0x0400007D
    System.Collections.Generic.Queue<char> emergencyPlayback;
    // 0x0400007E
    Sirenix.Serialization.DeserializationContext <Context>k__BackingField;
    // 0x060001AC  slot 65535  RVA 0x0423551C
    public Sirenix.Serialization.DeserializationContext get_Context();
    // 0x060001AD  slot 65535  RVA 0x04235524
    private void set_Context(Sirenix.Serialization.DeserializationContext value);
    // 0x060001AE  slot 65535  RVA 0x0423552C
    public void .ctor(System.IO.Stream stream, Sirenix.Serialization.DeserializationContext context);
    // 0x060001AF  slot 65535  RVA 0x04235688
    public void Reset();
    // 0x060001B0  slot 4  RVA 0x042356E8
    public virtual sealed void Dispose();
    // 0x060001B1  slot 65535  RVA 0x042356EC
    public void ReadToNextEntry(string name, string valueContent, Sirenix.Serialization.EntryType entry);
    // 0x060001B2  slot 65535  RVA 0x042368E8
    private void ParseEntryFromBuffer(string name, string valueContent, Sirenix.Serialization.EntryType entry, int valueSeparatorIndex, System.Nullable<Sirenix.Serialization.EntryType> hintEntry);
    // 0x060001B3  slot 65535  RVA 0x0423651C
    private bool IsHex(char c);
    // 0x060001B4  slot 65535  RVA 0x042371F8
    private uint ParseSingleChar(char c, uint multiplier);
    // 0x060001B5  slot 65535  RVA 0x04236558
    private char ParseHexChar(char c1, char c2, char c3, char c4);
    // 0x060001B6  slot 65535  RVA 0x042367CC
    private char ReadCharIntoBuffer();
    // 0x060001B7  slot 65535  RVA 0x04236FC8
    private System.Nullable<Sirenix.Serialization.EntryType> GuessPrimitiveType(string content);
    // 0x060001B8  slot 65535  RVA 0x04236280
    private char PeekChar();
    // 0x060001B9  slot 65535  RVA 0x04236398
    private void SkipChar();
    // 0x060001BA  slot 65535  RVA 0x04236444
    private char ConsumeChar();
    // 0x060001BB  slot 65535  RVA 0x04237250
    private static void .cctor();
    // 0x1700001E
    public T Context { get; set; }
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000019
  public sealed struct SerializationNode
  {
    // 0x0400007F
    string Name;
    // 0x04000080
    Sirenix.Serialization.EntryType Entry;
    // 0x04000081
    string Data;
  }
}

namespace Sirenix.Serialization
{
  // token 0x0200001A
  public class SerializationNodeDataReader : Sirenix.Serialization.BaseDataReader
  {
    // 0x04000082
    string peekedEntryName;
    // 0x04000083
    System.Nullable<Sirenix.Serialization.EntryType> peekedEntryType;
    // 0x04000084
    string peekedEntryData;
    // 0x04000085
    int currentIndex;
    // 0x04000086
    System.Collections.Generic.List<Sirenix.Serialization.SerializationNode> nodes;
    // 0x04000087
    System.Collections.Generic.Dictionary<System.Type, System.Delegate> primitiveTypeReaders;
    // 0x060001BC  slot 65535  RVA 0x04243244
    public void .ctor(Sirenix.Serialization.DeserializationContext context);
    // 0x060001BD  slot 65535  RVA 0x04243B48
    private bool get_IndexIsValid();
    // 0x060001BE  slot 65535  RVA 0x04243BA8
    public System.Collections.Generic.List<Sirenix.Serialization.SerializationNode> get_Nodes();
    // 0x060001BF  slot 65535  RVA 0x04243C24
    public void set_Nodes(System.Collections.Generic.List<Sirenix.Serialization.SerializationNode> value);
    // 0x060001C0  slot 47  RVA 0x04243C70
    public virtual System.IO.Stream get_Stream();
    // 0x060001C1  slot 48  RVA 0x04243CC4
    public virtual void set_Stream(System.IO.Stream value);
    // 0x060001C2  slot 76  RVA 0x04243D18
    public virtual void Dispose();
    // 0x060001C3  slot 77  RVA 0x04243D28
    public virtual void PrepareNewSerializationSession();
    // 0x060001C4  slot 54  RVA 0x04243D54
    public virtual Sirenix.Serialization.EntryType PeekEntry(string name);
    // 0x060001C5  slot 51  RVA 0x04243EC4
    public virtual bool EnterArray(long length);
    // 0x060001C6  slot 49  RVA 0x042440BC
    public virtual bool EnterNode(System.Type type);
    // 0x060001C7  slot 52  RVA 0x04244498
    public virtual bool ExitArray();
    // 0x060001C8  slot 50  RVA 0x042445DC
    public virtual bool ExitNode();
    // 0x060001C9  slot 73  RVA 0x04244730
    public virtual bool ReadBoolean(bool value);
    // 0x060001CA  slot 66  RVA 0x04244834
    public virtual bool ReadByte(byte value);
    // 0x060001CB  slot 59  RVA 0x04244948
    public virtual bool ReadChar(char value);
    // 0x060001CC  slot 70  RVA 0x04244AC0
    public virtual bool ReadDecimal(System.Decimal value);
    // 0x060001CD  slot 72  RVA 0x04244CCC
    public virtual bool ReadDouble(double value);
    // 0x060001CE  slot 57  RVA 0x04244ED8
    public virtual bool ReadExternalReference(System.Guid guid);
    // 0x060001CF  slot 58  RVA 0x042451F4
    public virtual bool ReadExternalReference(string id);
    // 0x060001D0  slot 56  RVA 0x042452A8
    public virtual bool ReadExternalReference(int index);
    // 0x060001D1  slot 61  RVA 0x0424549C
    public virtual bool ReadGuid(System.Guid value);
    // 0x060001D2  slot 63  RVA 0x042457B8
    public virtual bool ReadInt16(short value);
    // 0x060001D3  slot 64  RVA 0x042458CC
    public virtual bool ReadInt32(int value);
    // 0x060001D4  slot 65  RVA 0x042459E4
    public virtual bool ReadInt64(long value);
    // 0x060001D5  slot 55  RVA 0x04245BB8
    public virtual bool ReadInternalReference(int id);
    // 0x060001D6  slot 74  RVA 0x04245DAC
    public virtual bool ReadNull();
    // 0x060001D7  slot 53  no body
    public virtual bool ReadPrimitiveArray(T[] array);
    // 0x060001D8  slot 62  RVA 0x04245E48
    public virtual bool ReadSByte(sbyte value);
    // 0x060001D9  slot 71  RVA 0x04245F5C
    public virtual bool ReadSingle(float value);
    // 0x060001DA  slot 60  RVA 0x04246134
    public virtual bool ReadString(string value);
    // 0x060001DB  slot 67  RVA 0x042461E8
    public virtual bool ReadUInt16(ushort value);
    // 0x060001DC  slot 68  RVA 0x042462FC
    public virtual bool ReadUInt32(uint value);
    // 0x060001DD  slot 69  RVA 0x04246410
    public virtual bool ReadUInt64(ulong value);
    // 0x060001DE  slot 78  RVA 0x042465E4
    public virtual string GetDataDump();
    // 0x060001DF  slot 65535  RVA 0x04244050
    private void ConsumeCurrentEntry();
    // 0x060001E0  slot 79  RVA 0x042467FC
    protected virtual Sirenix.Serialization.EntryType PeekEntry();
    // 0x060001E1  slot 80  RVA 0x0424682C
    protected virtual Sirenix.Serialization.EntryType ReadToNextEntry();
    // 0x060001E2  slot 65535  RVA 0x04246868
    private char <.ctor>b__6_0();
    // 0x060001E3  slot 65535  RVA 0x0424689C
    private sbyte <.ctor>b__6_1();
    // 0x060001E4  slot 65535  RVA 0x042468D0
    private short <.ctor>b__6_2();
    // 0x060001E5  slot 65535  RVA 0x04246904
    private int <.ctor>b__6_3();
    // 0x060001E6  slot 65535  RVA 0x04246938
    private long <.ctor>b__6_4();
    // 0x060001E7  slot 65535  RVA 0x0424696C
    private byte <.ctor>b__6_5();
    // 0x060001E8  slot 65535  RVA 0x042469A0
    private ushort <.ctor>b__6_6();
    // 0x060001E9  slot 65535  RVA 0x042469D4
    private uint <.ctor>b__6_7();
    // 0x060001EA  slot 65535  RVA 0x04246A08
    private ulong <.ctor>b__6_8();
    // 0x060001EB  slot 65535  RVA 0x04246A3C
    private System.Decimal <.ctor>b__6_9();
    // 0x060001EC  slot 65535  RVA 0x04246A70
    private bool <.ctor>b__6_10();
    // 0x060001ED  slot 65535  RVA 0x04246AA4
    private float <.ctor>b__6_11();
    // 0x060001EE  slot 65535  RVA 0x04246AD8
    private double <.ctor>b__6_12();
    // 0x060001EF  slot 65535  RVA 0x04246B0C
    private System.Guid <.ctor>b__6_13();
    // 0x1700001F
    public T IndexIsValid { get; set; }
    // 0x17000020
    public T Nodes { get; set; }
    // 0x17000021
    public T Stream { get; set; }
  }
}

namespace Sirenix.Serialization
{
  // token 0x0200001B
  public sealed interface SerializationNodeDataReaderWriterConfig
  {
    // 0x04000088
    string NodeIdSeparator;
  }
}

namespace Sirenix.Serialization
{
  // token 0x0200001C
  public class SerializationNodeDataWriter : Sirenix.Serialization.BaseDataWriter
  {
    // 0x04000089
    System.Collections.Generic.List<Sirenix.Serialization.SerializationNode> nodes;
    // 0x0400008A
    System.Collections.Generic.Dictionary<System.Type, System.Delegate> primitiveTypeWriters;
    // 0x060001F0  slot 65535  RVA 0x04246B40
    public System.Collections.Generic.List<Sirenix.Serialization.SerializationNode> get_Nodes();
    // 0x060001F1  slot 65535  RVA 0x04246BBC
    public void set_Nodes(System.Collections.Generic.List<Sirenix.Serialization.SerializationNode> value);
    // 0x060001F2  slot 65535  RVA 0x04246C08
    public void .ctor(Sirenix.Serialization.SerializationContext context);
    // 0x060001F3  slot 44  RVA 0x04247428
    public virtual System.IO.Stream get_Stream();
    // 0x060001F4  slot 45  RVA 0x0424747C
    public virtual void set_Stream(System.IO.Stream value);
    // 0x060001F5  slot 50  RVA 0x042474D0
    public virtual void BeginArrayNode(long length);
    // 0x060001F6  slot 47  RVA 0x0424760C
    public virtual void BeginReferenceNode(string name, System.Type type, int id);
    // 0x060001F7  slot 48  RVA 0x0424781C
    public virtual void BeginStructNode(string name, System.Type type);
    // 0x060001F8  slot 73  RVA 0x042479A0
    public virtual void Dispose();
    // 0x060001F9  slot 51  RVA 0x042479A8
    public virtual void EndArrayNode();
    // 0x060001FA  slot 49  RVA 0x04247A70
    public virtual void EndNode(string name);
    // 0x060001FB  slot 74  RVA 0x04247B48
    public virtual void PrepareNewSerializationSession();
    // 0x060001FC  slot 72  RVA 0x04247B50
    public virtual void WriteBoolean(string name, bool value);
    // 0x060001FD  slot 65  RVA 0x04247C28
    public virtual void WriteByte(string name, byte value);
    // 0x060001FE  slot 58  RVA 0x04247D54
    public virtual void WriteChar(string name, char value);
    // 0x060001FF  slot 69  RVA 0x04247E68
    public virtual void WriteDecimal(string name, System.Decimal value);
    // 0x06000200  slot 70  RVA 0x04247F94
    public virtual void WriteSingle(string name, float value);
    // 0x06000201  slot 71  RVA 0x042480C0
    public virtual void WriteDouble(string name, double value);
    // 0x06000202  slot 56  RVA 0x042481EC
    public virtual void WriteExternalReference(string name, System.Guid guid);
    // 0x06000203  slot 57  RVA 0x04248318
    public virtual void WriteExternalReference(string name, string id);
    // 0x06000204  slot 55  RVA 0x042483C4
    public virtual void WriteExternalReference(string name, int index);
    // 0x06000205  slot 60  RVA 0x042484F0
    public virtual void WriteGuid(string name, System.Guid value);
    // 0x06000206  slot 62  RVA 0x0424861C
    public virtual void WriteInt16(string name, short value);
    // 0x06000207  slot 63  RVA 0x04248748
    public virtual void WriteInt32(string name, int value);
    // 0x06000208  slot 64  RVA 0x04248874
    public virtual void WriteInt64(string name, long value);
    // 0x06000209  slot 54  RVA 0x042489A0
    public virtual void WriteInternalReference(string name, int id);
    // 0x0600020A  slot 53  RVA 0x04248ACC
    public virtual void WriteNull(string name);
    // 0x0600020B  slot 52  no body
    public virtual void WritePrimitiveArray(T[] array);
    // 0x0600020C  slot 61  RVA 0x04248B94
    public virtual void WriteSByte(string name, sbyte value);
    // 0x0600020D  slot 59  RVA 0x04248CC0
    public virtual void WriteString(string name, string value);
    // 0x0600020E  slot 66  RVA 0x04248D6C
    public virtual void WriteUInt16(string name, ushort value);
    // 0x0600020F  slot 67  RVA 0x04248E98
    public virtual void WriteUInt32(string name, uint value);
    // 0x06000210  slot 68  RVA 0x04248FC4
    public virtual void WriteUInt64(string name, ulong value);
    // 0x06000211  slot 46  RVA 0x042490F0
    public virtual void FlushToStream();
    // 0x06000212  slot 75  RVA 0x042490F4
    public virtual string GetDataDump();
    // 0x17000022
    public T Nodes { get; set; }
    // 0x17000023
    public T Stream { get; set; }
  }
}

namespace Sirenix.Serialization
{
  // token 0x0200001D
  internal class ArrayFormatterLocator
  {
    // 0x06000213  slot 4  RVA 0x04869700
    public virtual sealed bool TryGetFormatter(System.Type type, Sirenix.Serialization.FormatterLocationStep step, Sirenix.Serialization.ISerializationPolicy policy, bool allowWeakFallbackFormatters, Sirenix.Serialization.IFormatter formatter);
    // 0x06000214  slot 65535  RVA 0x04869EBC
    public void .ctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x0200001E
  internal class DelegateFormatterLocator
  {
    // 0x06000215  slot 4  RVA 0x038783F8
    public virtual sealed bool TryGetFormatter(System.Type type, Sirenix.Serialization.FormatterLocationStep step, Sirenix.Serialization.ISerializationPolicy policy, bool allowWeakFallbackFormatters, Sirenix.Serialization.IFormatter formatter);
    // 0x06000216  slot 65535  RVA 0x0387870C
    public void .ctor();
  }
}

  // token 0x02000020
  private sealed struct FormatterInfo
  {
    // 0x04000092
    System.Type FormatterType;
    // 0x04000093
    System.Type TargetType;
    // 0x04000094
    System.Type WeakFallbackType;
    // 0x04000095
    bool AskIfCanFormatTypes;
    // 0x04000096
    int Priority;
  }

  // token 0x02000021
  private sealed struct FormatterLocatorInfo
  {
    // 0x04000097
    Sirenix.Serialization.IFormatterLocator LocatorInstance;
    // 0x04000098
    int Priority;
  }

  // token 0x02000022
  private sealed class <>c
  {
    // 0x04000099
    <>c <>9;
    // 0x06000222  slot 65535  RVA 0x04DF68BC
    private static void .cctor();
    // 0x06000223  slot 65535  RVA 0x04DF691C
    public void .ctor();
    // 0x06000224  slot 65535  RVA 0x04DF6924
    internal int <.cctor>b__9_0(FormatterInfo a, FormatterInfo b);
    // 0x06000225  slot 65535  RVA 0x04DF69B0
    internal int <.cctor>b__9_1(FormatterLocatorInfo a, FormatterLocatorInfo b);
  }

  // token 0x02000023
  private sealed class <GetAllPossibleMissingAOTTypes>d__17
  {
    // 0x0400009A
    int <>1__state;
    // 0x0400009B
    string <>2__current;
    // 0x0400009C
    int <>l__initialThreadId;
    // 0x0400009D
    System.Type type;
    // 0x0400009E
    System.Type <>3__type;
    // 0x0400009F
    System.Type[] <>7__wrap1;
    // 0x040000A0
    int <>7__wrap2;
    // 0x040000A1
    System.Type <arg>5__4;
    // 0x040000A2
    System.Collections.Generic.IEnumerator<string> <>7__wrap4;
    // 0x06000226  slot 65535  RVA 0x04DF6A54
    public void .ctor(int <>1__state);
    // 0x06000227  slot 7  RVA 0x04DF6A8C
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000228  slot 8  RVA 0x04DF6B64
    private virtual sealed bool MoveNext();
    // 0x06000229  slot 65535  RVA 0x04DF6AA8
    private void <>m__Finally1();
    // 0x0600022A  slot 6  RVA 0x04DF70D8
    private virtual sealed string System.Collections.Generic.IEnumerator<System.String>.get_Current();
    // 0x0600022B  slot 10  RVA 0x04DF70E0
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x0600022C  slot 9  RVA 0x04DF7120
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x0600022D  slot 4  RVA 0x04DF7128
    private virtual sealed System.Collections.Generic.IEnumerator<string> System.Collections.Generic.IEnumerable<System.String>.GetEnumerator();
    // 0x0600022E  slot 5  RVA 0x04DF71D0
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x17000024
    public T System.Collections.Generic.IEnumerator<System.String>.Current { get; set; }
    // 0x17000025
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace Sirenix.Serialization
{
  // token 0x0200001F
  public sealed interface FormatterLocator
  {
    // 0x0400008B
    object StrongFormatters_LOCK;
    // 0x0400008C
    object WeakFormatters_LOCK;
    // 0x0400008D
    System.Collections.Generic.Dictionary<System.Type, Sirenix.Serialization.IFormatter> FormatterInstances;
    // 0x0400008E
    Sirenix.Serialization.Utilities.DoubleLookupDictionary<System.Type, Sirenix.Serialization.ISerializationPolicy, Sirenix.Serialization.IFormatter> StrongTypeFormatterMap;
    // 0x0400008F
    Sirenix.Serialization.Utilities.DoubleLookupDictionary<System.Type, Sirenix.Serialization.ISerializationPolicy, Sirenix.Serialization.IFormatter> WeakTypeFormatterMap;
    // 0x04000090
    System.Collections.Generic.List<FormatterLocatorInfo> FormatterLocators;
    // 0x04000091
    System.Collections.Generic.List<FormatterInfo> FormatterInfos;
    // 0x06000217  slot 65535  RVA 0x0387F6B0
    private static void .cctor();
    // 0x06000218  slot 65535  RVA 0x03880894
    public static void add_FormatterResolve(System.Func<System.Type, Sirenix.Serialization.IFormatter> value);
    // 0x06000219  slot 65535  RVA 0x038808D4
    public static void remove_FormatterResolve(System.Func<System.Type, Sirenix.Serialization.IFormatter> value);
    // 0x0600021A  slot 65535  no body
    public static Sirenix.Serialization.IFormatter<T> GetFormatter(Sirenix.Serialization.ISerializationPolicy policy);
    // 0x0600021B  slot 65535  RVA 0x03880914
    public static Sirenix.Serialization.IFormatter GetFormatter(System.Type type, Sirenix.Serialization.ISerializationPolicy policy);
    // 0x0600021C  slot 65535  RVA 0x03880988
    public static Sirenix.Serialization.IFormatter GetFormatter(System.Type type, Sirenix.Serialization.ISerializationPolicy policy, bool allowWeakFallbackFormatters);
    // 0x0600021D  slot 65535  RVA 0x038823C0
    private static void LogAOTError(System.Type type, System.Exception ex);
    // 0x0600021E  slot 65535  RVA 0x03882720
    private static System.Collections.Generic.IEnumerable<string> GetAllPossibleMissingAOTTypes(System.Type type);
    // 0x0600021F  slot 65535  RVA 0x0388278C
    internal static System.Collections.Generic.List<Sirenix.Serialization.IFormatter> GetAllCompatiblePredefinedFormatters(System.Type type, Sirenix.Serialization.ISerializationPolicy policy);
    // 0x06000220  slot 65535  RVA 0x03880F8C
    private static Sirenix.Serialization.IFormatter CreateFormatter(System.Type type, Sirenix.Serialization.ISerializationPolicy policy, bool allowWeakFormatters);
    // 0x06000221  slot 65535  RVA 0x03883780
    private static Sirenix.Serialization.IFormatter GetFormatterInstance(System.Type type);
    // 0x14000001
    public event System.Func<System.Type, Sirenix.Serialization.IFormatter> FormatterResolve;
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000024
  internal class GenericCollectionFormatterLocator
  {
    // 0x0600022F  slot 4  RVA 0x03886304
    public virtual sealed bool TryGetFormatter(System.Type type, Sirenix.Serialization.FormatterLocationStep step, Sirenix.Serialization.ISerializationPolicy policy, bool allowWeakFallbackFormatters, Sirenix.Serialization.IFormatter formatter);
    // 0x06000230  slot 65535  RVA 0x03886638
    public void .ctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000025
  public interface IFormatterLocator
  {
    // 0x06000231  slot 0  no body
    public virtual bool TryGetFormatter(System.Type type, Sirenix.Serialization.FormatterLocationStep step, Sirenix.Serialization.ISerializationPolicy policy, bool allowWeakFallbackFormatters, Sirenix.Serialization.IFormatter formatter);
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000026
  internal class ISerializableFormatterLocator
  {
    // 0x06000232  slot 4  RVA 0x03887B04
    public virtual sealed bool TryGetFormatter(System.Type type, Sirenix.Serialization.FormatterLocationStep step, Sirenix.Serialization.ISerializationPolicy policy, bool allowWeakFallbackFormatters, Sirenix.Serialization.IFormatter formatter);
    // 0x06000233  slot 65535  RVA 0x03887E24
    public void .ctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000027
  internal class SelfFormatterLocator
  {
    // 0x06000234  slot 4  RVA 0x04241A18
    public virtual sealed bool TryGetFormatter(System.Type type, Sirenix.Serialization.FormatterLocationStep step, Sirenix.Serialization.ISerializationPolicy policy, bool allowWeakFallbackFormatters, Sirenix.Serialization.IFormatter formatter);
    // 0x06000235  slot 65535  RVA 0x04241D84
    public void .ctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000028
  internal class TypeFormatterLocator
  {
    // 0x06000236  slot 4  RVA 0x03BCC968
    public virtual sealed bool TryGetFormatter(System.Type type, Sirenix.Serialization.FormatterLocationStep step, Sirenix.Serialization.ISerializationPolicy policy, bool allowWeakFallbackFormatters, Sirenix.Serialization.IFormatter formatter);
    // 0x06000237  slot 65535  RVA 0x03BCCA4C
    public void .ctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000029
  public sealed class ArrayFormatter`1 : Sirenix.Serialization.BaseFormatter<T[]>
  {
    // 0x040000A3
    Sirenix.Serialization.Serializer<T> valueReaderWriter;
    // 0x06000238  slot 9  no body
    protected virtual T[] GetUninitializedObject();
    // 0x06000239  slot 10  no body
    protected virtual void DeserializeImplementation(T[] value, Sirenix.Serialization.IDataReader reader);
    // 0x0600023A  slot 11  no body
    protected virtual void SerializeImplementation(T[] value, Sirenix.Serialization.IDataWriter writer);
    // 0x0600023B  slot 65535  no body
    public void .ctor();
    // 0x0600023C  slot 65535  no body
    private static void .cctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x0200002A
  public sealed class WeakArrayFormatter : Sirenix.Serialization.WeakBaseFormatter
  {
    // 0x040000A4
    Sirenix.Serialization.Serializer ValueReaderWriter;
    // 0x040000A5
    System.Type ElementType;
    // 0x0600023D  slot 65535  RVA 0x03BDCE08
    public void .ctor(System.Type arrayType, System.Type elementType);
    // 0x0600023E  slot 7  RVA 0x03BDD304
    protected virtual object GetUninitializedObject();
    // 0x0600023F  slot 8  RVA 0x03BDD30C
    protected virtual void DeserializeImplementation(object value, Sirenix.Serialization.IDataReader reader);
    // 0x06000240  slot 9  RVA 0x03BDDA6C
    protected virtual void SerializeImplementation(object value, Sirenix.Serialization.IDataWriter writer);
  }
}

namespace Sirenix.Serialization
{
  // token 0x0200002B
  public class ArrayListFormatter : Sirenix.Serialization.BaseFormatter<System.Collections.ArrayList>
  {
    // 0x040000A6
    Sirenix.Serialization.Serializer<object> ObjectSerializer;
    // 0x06000241  slot 9  RVA 0x04869EC4
    protected virtual System.Collections.ArrayList GetUninitializedObject();
    // 0x06000242  slot 10  RVA 0x04869ECC
    protected virtual void DeserializeImplementation(System.Collections.ArrayList value, Sirenix.Serialization.IDataReader reader);
    // 0x06000243  slot 11  RVA 0x0486A72C
    protected virtual void SerializeImplementation(System.Collections.ArrayList value, Sirenix.Serialization.IDataWriter writer);
    // 0x06000244  slot 65535  RVA 0x0486AB84
    public void .ctor();
    // 0x06000245  slot 65535  RVA 0x0486ABFC
    private static void .cctor();
  }
}

  // token 0x0200002D
  protected sealed class SerializationCallback : System.MulticastDelegate
  {
    // 0x06000255  slot 65535  no body
    public void .ctor(object object, System.IntPtr method);
    // 0x06000256  slot 13  no body
    public virtual void Invoke(T value, System.Runtime.Serialization.StreamingContext context);
    // 0x06000257  slot 14  no body
    public virtual System.IAsyncResult BeginInvoke(T value, System.Runtime.Serialization.StreamingContext context, System.AsyncCallback callback, object object);
    // 0x06000258  slot 15  no body
    public virtual void EndInvoke(T value, System.IAsyncResult result);
  }

  // token 0x0200002E
  private sealed class <>c__DisplayClass11_0
  {
    // 0x040000AF
    System.Reflection.MethodInfo info;
    // 0x06000259  slot 65535  no body
    public void .ctor();
    // 0x0600025A  slot 65535  no body
    internal void <CreateCallback>b__0(T value, System.Runtime.Serialization.StreamingContext context);
    // 0x0600025B  slot 65535  no body
    internal void <CreateCallback>b__1(T value, System.Runtime.Serialization.StreamingContext context);
  }

namespace Sirenix.Serialization
{
  // token 0x0200002C
  public interface BaseFormatter`1
  {
    // 0x040000A7
    SerializationCallback<T>[] OnSerializingCallbacks;
    // 0x040000A8
    SerializationCallback<T>[] OnSerializedCallbacks;
    // 0x040000A9
    SerializationCallback<T>[] OnDeserializingCallbacks;
    // 0x040000AA
    SerializationCallback<T>[] OnDeserializedCallbacks;
    // 0x040000AB
    bool IsValueType;
    // 0x040000AC
    bool ImplementsISerializationCallbackReceiver;
    // 0x040000AD
    bool ImplementsIDeserializationCallback;
    // 0x040000AE
    bool ImplementsIObjectReference;
    // 0x06000246  slot 65535  no body
    private static void .cctor();
    // 0x06000247  slot 65535  no body
    private static SerializationCallback<T>[] GetCallbacks(System.Reflection.MethodInfo[] methods, System.Type callbackAttribute, System.Collections.Generic.List<SerializationCallback<T>> list);
    // 0x06000248  slot 65535  no body
    private static SerializationCallback<T> CreateCallback(System.Reflection.MethodInfo info);
    // 0x06000249  slot 6  no body
    public virtual sealed System.Type get_SerializedType();
    // 0x0600024A  slot 7  no body
    private virtual sealed void Sirenix.Serialization.IFormatter.Serialize(object value, Sirenix.Serialization.IDataWriter writer);
    // 0x0600024B  slot 8  no body
    private virtual sealed object Sirenix.Serialization.IFormatter.Deserialize(Sirenix.Serialization.IDataReader reader);
    // 0x0600024C  slot 5  no body
    public virtual sealed T Deserialize(Sirenix.Serialization.IDataReader reader);
    // 0x0600024D  slot 4  no body
    public virtual sealed void Serialize(T value, Sirenix.Serialization.IDataWriter writer);
    // 0x0600024E  slot 9  no body
    protected virtual T GetUninitializedObject();
    // 0x0600024F  slot 65535  no body
    protected void RegisterReferenceID(T value, Sirenix.Serialization.IDataReader reader);
    // 0x06000250  slot 65535  no body
    protected void InvokeOnDeserializingCallbacks(T value, Sirenix.Serialization.DeserializationContext context);
    // 0x06000251  slot 65535  no body
    protected void InvokeOnDeserializingCallbacks(T value, Sirenix.Serialization.DeserializationContext context);
    // 0x06000252  slot 10  no body
    protected virtual void DeserializeImplementation(T value, Sirenix.Serialization.IDataReader reader);
    // 0x06000253  slot 11  no body
    protected virtual void SerializeImplementation(T value, Sirenix.Serialization.IDataWriter writer);
    // 0x06000254  slot 65535  no body
    protected void .ctor();
    // 0x17000026
    public T SerializedType { get; set; }
  }
}

  // token 0x02000030
  protected sealed class SerializationCallback : System.MulticastDelegate
  {
    // 0x06000267  slot 65535  RVA 0x04DF9054
    public void .ctor(object object, System.IntPtr method);
    // 0x06000268  slot 13  RVA 0x04DF90B4
    public virtual void Invoke(object value, System.Runtime.Serialization.StreamingContext context);
    // 0x06000269  slot 14  RVA 0x04DF946C
    public virtual System.IAsyncResult BeginInvoke(object value, System.Runtime.Serialization.StreamingContext context, System.AsyncCallback callback, object object);
    // 0x0600026A  slot 15  RVA 0x04DF9504
    public virtual void EndInvoke(System.IAsyncResult result);
  }

  // token 0x02000031
  private sealed class <>c__DisplayClass14_0
  {
    // 0x040000B9
    System.Reflection.MethodInfo info;
    // 0x0600026B  slot 65535  RVA 0x04DF8F2C
    public void .ctor();
    // 0x0600026C  slot 65535  RVA 0x04DF8F34
    internal void <CreateCallback>b__0(object value, System.Runtime.Serialization.StreamingContext context);
    // 0x0600026D  slot 65535  RVA 0x04DF8F54
    internal void <CreateCallback>b__1(object value, System.Runtime.Serialization.StreamingContext context);
  }

namespace Sirenix.Serialization
{
  // token 0x0200002F
  public interface WeakBaseFormatter
  {
    // 0x040000B0
    System.Type SerializedType;
    // 0x040000B1
    SerializationCallback[] OnSerializingCallbacks;
    // 0x040000B2
    SerializationCallback[] OnSerializedCallbacks;
    // 0x040000B3
    SerializationCallback[] OnDeserializingCallbacks;
    // 0x040000B4
    SerializationCallback[] OnDeserializedCallbacks;
    // 0x040000B5
    bool IsValueType;
    // 0x040000B6
    bool ImplementsISerializationCallbackReceiver;
    // 0x040000B7
    bool ImplementsIDeserializationCallback;
    // 0x040000B8
    bool ImplementsIObjectReference;
    // 0x0600025C  slot 4  RVA 0x03BDDCD8
    private virtual sealed System.Type Sirenix.Serialization.IFormatter.get_SerializedType();
    // 0x0600025D  slot 65535  RVA 0x03BDCE90
    public void .ctor(System.Type serializedType);
    // 0x0600025E  slot 65535  RVA 0x03BDDCE0
    private static SerializationCallback[] GetCallbacks(System.Reflection.MethodInfo[] methods, System.Type callbackAttribute, System.Collections.Generic.List<SerializationCallback> list);
    // 0x0600025F  slot 65535  RVA 0x03BDDE18
    private static SerializationCallback CreateCallback(System.Reflection.MethodInfo info);
    // 0x06000260  slot 5  RVA 0x03BDE0EC
    public virtual sealed void Serialize(object value, Sirenix.Serialization.IDataWriter writer);
    // 0x06000261  slot 6  RVA 0x03BDE6B4
    public virtual sealed object Deserialize(Sirenix.Serialization.IDataReader reader);
    // 0x06000262  slot 65535  RVA 0x03BDD8D4
    protected void RegisterReferenceID(object value, Sirenix.Serialization.IDataReader reader);
    // 0x06000263  slot 65535  RVA 0x03BDEDE0
    protected void InvokeOnDeserializingCallbacks(object value, Sirenix.Serialization.DeserializationContext context);
    // 0x06000264  slot 7  RVA 0x03BDEF84
    protected virtual object GetUninitializedObject();
    // 0x06000265  slot 8  no body
    protected virtual void DeserializeImplementation(object value, Sirenix.Serialization.IDataReader reader);
    // 0x06000266  slot 9  no body
    protected virtual void SerializeImplementation(object value, Sirenix.Serialization.IDataWriter writer);
    // 0x17000027
    public T Sirenix.Serialization.IFormatter.SerializedType { get; set; }
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000032
  public sealed class DateTimeFormatter : Sirenix.Serialization.MinimalBaseFormatter<System.DateTime>
  {
    // 0x0600026E  slot 10  RVA 0x03873C7C
    protected virtual void Read(System.DateTime value, Sirenix.Serialization.IDataReader reader);
    // 0x0600026F  slot 11  RVA 0x03873E00
    protected virtual void Write(System.DateTime value, Sirenix.Serialization.IDataWriter writer);
    // 0x06000270  slot 65535  RVA 0x03873ED0
    public void .ctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000033
  public sealed class DateTimeOffsetFormatter : Sirenix.Serialization.MinimalBaseFormatter<System.DateTimeOffset>
  {
    // 0x06000271  slot 10  RVA 0x03873F48
    protected virtual void Read(System.DateTimeOffset value, Sirenix.Serialization.IDataReader reader);
    // 0x06000272  slot 11  RVA 0x038740CC
    protected virtual void Write(System.DateTimeOffset value, Sirenix.Serialization.IDataWriter writer);
    // 0x06000273  slot 65535  RVA 0x038741EC
    public void .ctor();
  }
}

  // token 0x02000035
  private sealed class <>c
  {
    // 0x040000C0
    <T> <>9;
    // 0x040000C1
    System.Func<System.Type, string> <>9__8_0;
    // 0x040000C2
    System.Func<System.Type, string> <>9__8_1;
    // 0x0600027A  slot 65535  no body
    private static void .cctor();
    // 0x0600027B  slot 65535  no body
    public void .ctor();
    // 0x0600027C  slot 65535  no body
    internal string <DeserializeImplementation>b__8_0(System.Type p);
    // 0x0600027D  slot 65535  no body
    internal string <DeserializeImplementation>b__8_1(System.Type p);
  }

namespace Sirenix.Serialization
{
  // token 0x02000034
  public class DelegateFormatter`1 : Sirenix.Serialization.BaseFormatter<T>
  {
    // 0x040000BA
    Sirenix.Serialization.Serializer<object> ObjectSerializer;
    // 0x040000BB
    Sirenix.Serialization.Serializer<string> StringSerializer;
    // 0x040000BC
    Sirenix.Serialization.Serializer<System.Type> TypeSerializer;
    // 0x040000BD
    Sirenix.Serialization.Serializer<System.Type[]> TypeArraySerializer;
    // 0x040000BE
    Sirenix.Serialization.Serializer<System.Delegate[]> DelegateArraySerializer;
    // 0x040000BF
    System.Type DelegateType;
    // 0x06000274  slot 65535  no body
    public void .ctor();
    // 0x06000275  slot 65535  no body
    public void .ctor(System.Type delegateType);
    // 0x06000276  slot 10  no body
    protected virtual void DeserializeImplementation(T value, Sirenix.Serialization.IDataReader reader);
    // 0x06000277  slot 11  no body
    protected virtual void SerializeImplementation(T value, Sirenix.Serialization.IDataWriter writer);
    // 0x06000278  slot 9  no body
    protected virtual T GetUninitializedObject();
    // 0x06000279  slot 65535  no body
    private static void .cctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000036
  public class WeakDelegateFormatter : Sirenix.Serialization.DelegateFormatter<System.Delegate>
  {
    // 0x0600027E  slot 65535  RVA 0x04DE6320
    public void .ctor(System.Type delegateType);
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000037
  internal sealed class DerivedDictionaryFormatter`3 : Sirenix.Serialization.BaseFormatter<TDictionary>
  {
    // 0x040000C3
    bool KeyIsValueType;
    // 0x040000C4
    Sirenix.Serialization.Serializer<System.Collections.Generic.IEqualityComparer<TKey>> EqualityComparerSerializer;
    // 0x040000C5
    Sirenix.Serialization.Serializer<TKey> KeyReaderWriter;
    // 0x040000C6
    Sirenix.Serialization.Serializer<TValue> ValueReaderWriter;
    // 0x040000C7
    System.Reflection.ConstructorInfo ComparerConstructor;
    // 0x0600027F  slot 65535  no body
    private static void .cctor();
    // 0x06000280  slot 65535  no body
    public void .ctor();
    // 0x06000281  slot 9  no body
    protected virtual TDictionary GetUninitializedObject();
    // 0x06000282  slot 10  no body
    protected virtual void DeserializeImplementation(TDictionary value, Sirenix.Serialization.IDataReader reader);
    // 0x06000283  slot 11  no body
    protected virtual void SerializeImplementation(TDictionary value, Sirenix.Serialization.IDataWriter writer);
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000038
  public sealed class DictionaryFormatter`2 : Sirenix.Serialization.BaseFormatter<System.Collections.Generic.Dictionary<TKey, TValue>>
  {
    // 0x040000C8
    bool KeyIsValueType;
    // 0x040000C9
    Sirenix.Serialization.Serializer<System.Collections.Generic.IEqualityComparer<TKey>> EqualityComparerSerializer;
    // 0x040000CA
    Sirenix.Serialization.Serializer<TKey> KeyReaderWriter;
    // 0x040000CB
    Sirenix.Serialization.Serializer<TValue> ValueReaderWriter;
    // 0x06000284  slot 65535  no body
    private static void .cctor();
    // 0x06000285  slot 65535  no body
    public void .ctor();
    // 0x06000286  slot 9  no body
    protected virtual System.Collections.Generic.Dictionary<TKey, TValue> GetUninitializedObject();
    // 0x06000287  slot 10  no body
    protected virtual void DeserializeImplementation(System.Collections.Generic.Dictionary<TKey, TValue> value, Sirenix.Serialization.IDataReader reader);
    // 0x06000288  slot 11  no body
    protected virtual void SerializeImplementation(System.Collections.Generic.Dictionary<TKey, TValue> value, Sirenix.Serialization.IDataWriter writer);
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000039
  internal sealed class WeakDictionaryFormatter : Sirenix.Serialization.WeakBaseFormatter
  {
    // 0x040000CC
    bool KeyIsValueType;
    // 0x040000CD
    Sirenix.Serialization.Serializer EqualityComparerSerializer;
    // 0x040000CE
    Sirenix.Serialization.Serializer KeyReaderWriter;
    // 0x040000CF
    Sirenix.Serialization.Serializer ValueReaderWriter;
    // 0x040000D0
    System.Reflection.ConstructorInfo ComparerConstructor;
    // 0x040000D1
    System.Reflection.PropertyInfo ComparerProperty;
    // 0x040000D2
    System.Reflection.PropertyInfo CountProperty;
    // 0x040000D3
    System.Type KeyType;
    // 0x040000D4
    System.Type ValueType;
    // 0x06000289  slot 65535  RVA 0x04DE63A8
    public void .ctor(System.Type serializedType);
    // 0x0600028A  slot 7  RVA 0x04DE689C
    protected virtual object GetUninitializedObject();
    // 0x0600028B  slot 8  RVA 0x04DE68A4
    protected virtual void DeserializeImplementation(object value, Sirenix.Serialization.IDataReader reader);
    // 0x0600028C  slot 9  RVA 0x04DE77A4
    protected virtual void SerializeImplementation(object value, Sirenix.Serialization.IDataWriter writer);
  }
}

namespace Sirenix.Serialization
{
  // token 0x0200003A
  internal sealed class DoubleLookupDictionaryFormatter`3 : Sirenix.Serialization.BaseFormatter<Sirenix.Serialization.Utilities.DoubleLookupDictionary<TPrimary, TSecondary, TValue>>
  {
    // 0x040000D5
    Sirenix.Serialization.Serializer<TPrimary> PrimaryReaderWriter;
    // 0x040000D6
    Sirenix.Serialization.Serializer<System.Collections.Generic.Dictionary<TSecondary, TValue>> InnerReaderWriter;
    // 0x0600028D  slot 65535  no body
    private static void .cctor();
    // 0x0600028E  slot 65535  no body
    public void .ctor();
    // 0x0600028F  slot 9  no body
    protected virtual Sirenix.Serialization.Utilities.DoubleLookupDictionary<TPrimary, TSecondary, TValue> GetUninitializedObject();
    // 0x06000290  slot 11  no body
    protected virtual void SerializeImplementation(Sirenix.Serialization.Utilities.DoubleLookupDictionary<TPrimary, TSecondary, TValue> value, Sirenix.Serialization.IDataWriter writer);
    // 0x06000291  slot 10  no body
    protected virtual void DeserializeImplementation(Sirenix.Serialization.Utilities.DoubleLookupDictionary<TPrimary, TSecondary, TValue> value, Sirenix.Serialization.IDataReader reader);
  }
}

namespace Sirenix.Serialization
{
  // token 0x0200003B
  internal sealed class WeakDoubleLookupDictionaryFormatter : Sirenix.Serialization.WeakBaseFormatter
  {
    // 0x040000D7
    Sirenix.Serialization.Serializer PrimaryReaderWriter;
    // 0x040000D8
    Sirenix.Serialization.Serializer InnerReaderWriter;
    // 0x06000292  slot 65535  RVA 0x04DE81E8
    public void .ctor(System.Type serializedType);
    // 0x06000293  slot 7  RVA 0x04DE8344
    protected virtual object GetUninitializedObject();
    // 0x06000294  slot 9  RVA 0x04DE834C
    protected virtual void SerializeImplementation(object value, Sirenix.Serialization.IDataWriter writer);
    // 0x06000295  slot 8  RVA 0x04DE8D54
    protected virtual void DeserializeImplementation(object value, Sirenix.Serialization.IDataReader reader);
  }
}

namespace Sirenix.Serialization
{
  // token 0x0200003C
  public interface EasyBaseFormatter`1 : Sirenix.Serialization.BaseFormatter<T>
  {
    // 0x06000296  slot 10  no body
    protected virtual sealed void DeserializeImplementation(T value, Sirenix.Serialization.IDataReader reader);
    // 0x06000297  slot 11  no body
    protected virtual sealed void SerializeImplementation(T value, Sirenix.Serialization.IDataWriter writer);
    // 0x06000298  slot 12  no body
    protected virtual void ReadDataEntry(T value, string entryName, Sirenix.Serialization.EntryType entryType, Sirenix.Serialization.IDataReader reader);
    // 0x06000299  slot 13  no body
    protected virtual void WriteDataEntries(T value, Sirenix.Serialization.IDataWriter writer);
    // 0x0600029A  slot 65535  no body
    protected void .ctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x0200003D
  public class EmittedFormatterAttribute : System.Attribute
  {
    // 0x0600029B  slot 65535  RVA 0x0387F4AC
    public void .ctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x0200003E
  public class EmptyTypeFormatter`1 : Sirenix.Serialization.EasyBaseFormatter<T>
  {
    // 0x0600029C  slot 12  no body
    protected virtual void ReadDataEntry(T value, string entryName, Sirenix.Serialization.EntryType entryType, Sirenix.Serialization.IDataReader reader);
    // 0x0600029D  slot 13  no body
    protected virtual void WriteDataEntries(T value, Sirenix.Serialization.IDataWriter writer);
    // 0x0600029E  slot 65535  no body
    public void .ctor();
  }
}

  // token 0x02000040
  public interface AOTEmittedFormatter`1 : Sirenix.Serialization.EasyBaseFormatter<T>
  {
    // 0x060002A0  slot 65535  no body
    protected void .ctor();
  }

  // token 0x02000041
  public interface EmptyAOTEmittedFormatter`1 : AOTEmittedFormatter<T>
  {
    // 0x060002A1  slot 12  no body
    protected virtual void ReadDataEntry(T value, string entryName, Sirenix.Serialization.EntryType entryType, Sirenix.Serialization.IDataReader reader);
    // 0x060002A2  slot 13  no body
    protected virtual void WriteDataEntries(T value, Sirenix.Serialization.IDataWriter writer);
    // 0x060002A3  slot 65535  no body
    protected void .ctor();
  }

namespace Sirenix.Serialization
{
  // token 0x0200003F
  public sealed interface FormatterEmitter
  {
    // 0x040000D9
    int helperFormatterNameId;
    // 0x040000DA
    string PRE_EMITTED_ASSEMBLY_NAME;
    // 0x040000DB
    string RUNTIME_EMITTED_ASSEMBLY_NAME;
    // 0x0600029F  slot 65535  RVA 0x0387F634
    public static Sirenix.Serialization.IFormatter GetEmittedFormatter(System.Type type, Sirenix.Serialization.ISerializationPolicy policy);
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000042
  public sealed interface GenericCollectionFormatter
  {
    // 0x060002A4  slot 65535  RVA 0x03886088
    public static bool CanFormat(System.Type type, System.Type elementType);
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000043
  public sealed class GenericCollectionFormatter`2 : Sirenix.Serialization.BaseFormatter<TCollection>
  {
    // 0x040000DC
    Sirenix.Serialization.Serializer<TElement> valueReaderWriter;
    // 0x060002A5  slot 65535  no body
    private static void .cctor();
    // 0x060002A6  slot 65535  no body
    public void .ctor();
    // 0x060002A7  slot 9  no body
    protected virtual TCollection GetUninitializedObject();
    // 0x060002A8  slot 10  no body
    protected virtual void DeserializeImplementation(TCollection value, Sirenix.Serialization.IDataReader reader);
    // 0x060002A9  slot 11  no body
    protected virtual void SerializeImplementation(TCollection value, Sirenix.Serialization.IDataWriter writer);
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000044
  public sealed class WeakGenericCollectionFormatter : Sirenix.Serialization.WeakBaseFormatter
  {
    // 0x040000DD
    Sirenix.Serialization.Serializer ValueReaderWriter;
    // 0x040000DE
    System.Type ElementType;
    // 0x040000DF
    System.Reflection.PropertyInfo CountProperty;
    // 0x040000E0
    System.Reflection.MethodInfo AddMethod;
    // 0x060002AA  slot 65535  RVA 0x04DE9984
    public void .ctor(System.Type collectionType, System.Type elementType);
    // 0x060002AB  slot 7  RVA 0x04DE9DF0
    protected virtual object GetUninitializedObject();
    // 0x060002AC  slot 8  RVA 0x04DE9DFC
    protected virtual void DeserializeImplementation(object value, Sirenix.Serialization.IDataReader reader);
    // 0x060002AD  slot 9  RVA 0x04DEA924
    protected virtual void SerializeImplementation(object value, Sirenix.Serialization.IDataWriter writer);
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000045
  public class HashSetFormatter`1 : Sirenix.Serialization.BaseFormatter<System.Collections.Generic.HashSet<T>>
  {
    // 0x040000E1
    Sirenix.Serialization.Serializer<T> TSerializer;
    // 0x060002AE  slot 65535  no body
    private static void .cctor();
    // 0x060002AF  slot 65535  no body
    public void .ctor();
    // 0x060002B0  slot 9  no body
    protected virtual System.Collections.Generic.HashSet<T> GetUninitializedObject();
    // 0x060002B1  slot 10  no body
    protected virtual void DeserializeImplementation(System.Collections.Generic.HashSet<T> value, Sirenix.Serialization.IDataReader reader);
    // 0x060002B2  slot 11  no body
    protected virtual void SerializeImplementation(System.Collections.Generic.HashSet<T> value, Sirenix.Serialization.IDataWriter writer);
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000046
  public class WeakHashSetFormatter : Sirenix.Serialization.WeakBaseFormatter
  {
    // 0x040000E2
    Sirenix.Serialization.Serializer ElementSerializer;
    // 0x040000E3
    System.Reflection.MethodInfo AddMethod;
    // 0x040000E4
    System.Reflection.PropertyInfo CountProperty;
    // 0x060002B3  slot 65535  RVA 0x04DEADDC
    public void .ctor(System.Type serializedType);
    // 0x060002B4  slot 7  RVA 0x04DEB12C
    protected virtual object GetUninitializedObject();
    // 0x060002B5  slot 8  RVA 0x04DEB134
    protected virtual void DeserializeImplementation(object value, Sirenix.Serialization.IDataReader reader);
    // 0x060002B6  slot 9  RVA 0x04DEB990
    protected virtual void SerializeImplementation(object value, Sirenix.Serialization.IDataWriter writer);
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000047
  public interface IFormatter
  {
    // 0x060002B7  slot 0  no body
    public virtual System.Type get_SerializedType();
    // 0x060002B8  slot 1  no body
    public virtual void Serialize(object value, Sirenix.Serialization.IDataWriter writer);
    // 0x060002B9  slot 2  no body
    public virtual object Deserialize(Sirenix.Serialization.IDataReader reader);
    // 0x17000028
    public T SerializedType { get; set; }
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000048
  public interface IFormatter`1
  {
    // 0x060002BA  slot 0  no body
    public virtual void Serialize(T value, Sirenix.Serialization.IDataWriter writer);
    // 0x060002BB  slot 1  no body
    public virtual T Deserialize(Sirenix.Serialization.IDataReader reader);
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000049
  public sealed class KeyValuePairFormatter`2 : Sirenix.Serialization.BaseFormatter<System.Collections.Generic.KeyValuePair<TKey, TValue>>
  {
    // 0x040000E5
    Sirenix.Serialization.Serializer<TKey> KeySerializer;
    // 0x040000E6
    Sirenix.Serialization.Serializer<TValue> ValueSerializer;
    // 0x060002BC  slot 11  no body
    protected virtual void SerializeImplementation(System.Collections.Generic.KeyValuePair<TKey, TValue> value, Sirenix.Serialization.IDataWriter writer);
    // 0x060002BD  slot 10  no body
    protected virtual void DeserializeImplementation(System.Collections.Generic.KeyValuePair<TKey, TValue> value, Sirenix.Serialization.IDataReader reader);
    // 0x060002BE  slot 65535  no body
    public void .ctor();
    // 0x060002BF  slot 65535  no body
    private static void .cctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x0200004A
  public sealed class WeakKeyValuePairFormatter : Sirenix.Serialization.WeakBaseFormatter
  {
    // 0x040000E7
    Sirenix.Serialization.Serializer KeySerializer;
    // 0x040000E8
    Sirenix.Serialization.Serializer ValueSerializer;
    // 0x040000E9
    System.Reflection.PropertyInfo KeyProperty;
    // 0x040000EA
    System.Reflection.PropertyInfo ValueProperty;
    // 0x060002C0  slot 65535  RVA 0x04DEC00C
    public void .ctor(System.Type serializedType);
    // 0x060002C1  slot 9  RVA 0x04DEC13C
    protected virtual void SerializeImplementation(object value, Sirenix.Serialization.IDataWriter writer);
    // 0x060002C2  slot 8  RVA 0x04DEC1E0
    protected virtual void DeserializeImplementation(object value, Sirenix.Serialization.IDataReader reader);
  }
}

namespace Sirenix.Serialization
{
  // token 0x0200004B
  public class ListFormatter`1 : Sirenix.Serialization.BaseFormatter<System.Collections.Generic.List<T>>
  {
    // 0x040000EB
    Sirenix.Serialization.Serializer<T> TSerializer;
    // 0x060002C3  slot 65535  no body
    private static void .cctor();
    // 0x060002C4  slot 65535  no body
    public void .ctor();
    // 0x060002C5  slot 9  no body
    protected virtual System.Collections.Generic.List<T> GetUninitializedObject();
    // 0x060002C6  slot 10  no body
    protected virtual void DeserializeImplementation(System.Collections.Generic.List<T> value, Sirenix.Serialization.IDataReader reader);
    // 0x060002C7  slot 11  no body
    protected virtual void SerializeImplementation(System.Collections.Generic.List<T> value, Sirenix.Serialization.IDataWriter writer);
  }
}

namespace Sirenix.Serialization
{
  // token 0x0200004C
  public class WeakListFormatter : Sirenix.Serialization.WeakBaseFormatter
  {
    // 0x040000EC
    Sirenix.Serialization.Serializer ElementSerializer;
    // 0x060002C8  slot 65535  RVA 0x04DEC30C
    public void .ctor(System.Type serializedType);
    // 0x060002C9  slot 7  RVA 0x04DEC44C
    protected virtual object GetUninitializedObject();
    // 0x060002CA  slot 8  RVA 0x04DEC454
    protected virtual void DeserializeImplementation(object value, Sirenix.Serialization.IDataReader reader);
    // 0x060002CB  slot 9  RVA 0x04DECD98
    protected virtual void SerializeImplementation(object value, Sirenix.Serialization.IDataWriter writer);
  }
}

  // token 0x0200004E
  private sealed class <>c
  {
    // 0x040000F0
    <T> <>9;
    // 0x040000F1
    System.Func<System.Type, string> <>9__3_0;
    // 0x040000F2
    System.Func<System.Type, string> <>9__3_1;
    // 0x060002D1  slot 65535  no body
    private static void .cctor();
    // 0x060002D2  slot 65535  no body
    public void .ctor();
    // 0x060002D3  slot 65535  no body
    internal string <DeserializeImplementation>b__3_0(System.Type p);
    // 0x060002D4  slot 65535  no body
    internal string <DeserializeImplementation>b__3_1(System.Type p);
  }

namespace Sirenix.Serialization
{
  // token 0x0200004D
  public class MethodInfoFormatter`1 : Sirenix.Serialization.BaseFormatter<T>
  {
    // 0x040000ED
    Sirenix.Serialization.Serializer<string> StringSerializer;
    // 0x040000EE
    Sirenix.Serialization.Serializer<System.Type> TypeSerializer;
    // 0x040000EF
    Sirenix.Serialization.Serializer<System.Type[]> TypeArraySerializer;
    // 0x060002CC  slot 10  no body
    protected virtual void DeserializeImplementation(T value, Sirenix.Serialization.IDataReader reader);
    // 0x060002CD  slot 11  no body
    protected virtual void SerializeImplementation(T value, Sirenix.Serialization.IDataWriter writer);
    // 0x060002CE  slot 9  no body
    protected virtual T GetUninitializedObject();
    // 0x060002CF  slot 65535  no body
    public void .ctor();
    // 0x060002D0  slot 65535  no body
    private static void .cctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x0200004F
  public class WeakMethodInfoFormatter : Sirenix.Serialization.MethodInfoFormatter<System.Reflection.MethodInfo>
  {
    // 0x060002D5  slot 65535  RVA 0x04DED2B4
    public void .ctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000050
  public interface MinimalBaseFormatter`1
  {
    // 0x040000F3
    bool IsValueType;
    // 0x060002D6  slot 6  no body
    public virtual sealed System.Type get_SerializedType();
    // 0x060002D7  slot 5  no body
    public virtual sealed T Deserialize(Sirenix.Serialization.IDataReader reader);
    // 0x060002D8  slot 4  no body
    public virtual sealed void Serialize(T value, Sirenix.Serialization.IDataWriter writer);
    // 0x060002D9  slot 7  no body
    private virtual sealed void Sirenix.Serialization.IFormatter.Serialize(object value, Sirenix.Serialization.IDataWriter writer);
    // 0x060002DA  slot 8  no body
    private virtual sealed object Sirenix.Serialization.IFormatter.Deserialize(Sirenix.Serialization.IDataReader reader);
    // 0x060002DB  slot 9  no body
    protected virtual T GetUninitializedObject();
    // 0x060002DC  slot 10  no body
    protected virtual void Read(T value, Sirenix.Serialization.IDataReader reader);
    // 0x060002DD  slot 11  no body
    protected virtual void Write(T value, Sirenix.Serialization.IDataWriter writer);
    // 0x060002DE  slot 65535  no body
    protected void RegisterReferenceID(T value, Sirenix.Serialization.IDataReader reader);
    // 0x060002DF  slot 65535  no body
    protected void .ctor();
    // 0x060002E0  slot 65535  no body
    private static void .cctor();
    // 0x17000029
    public T SerializedType { get; set; }
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000051
  public interface WeakMinimalBaseFormatter
  {
    // 0x040000F4
    System.Type SerializedType;
    // 0x040000F5
    bool IsValueType;
    // 0x060002E1  slot 4  RVA 0x04DED32C
    private virtual sealed System.Type Sirenix.Serialization.IFormatter.get_SerializedType();
    // 0x060002E2  slot 65535  RVA 0x04DED334
    public void .ctor(System.Type serializedType);
    // 0x060002E3  slot 6  RVA 0x04DED37C
    public virtual sealed object Deserialize(Sirenix.Serialization.IDataReader reader);
    // 0x060002E4  slot 5  RVA 0x04DED58C
    public virtual sealed void Serialize(object value, Sirenix.Serialization.IDataWriter writer);
    // 0x060002E5  slot 7  RVA 0x04DED5B8
    protected virtual object GetUninitializedObject();
    // 0x060002E6  slot 8  no body
    protected virtual void Read(object value, Sirenix.Serialization.IDataReader reader);
    // 0x060002E7  slot 9  no body
    protected virtual void Write(object value, Sirenix.Serialization.IDataWriter writer);
    // 0x060002E8  slot 65535  RVA 0x04DED3F4
    protected void RegisterReferenceID(object value, Sirenix.Serialization.IDataReader reader);
    // 0x1700002A
    public T Sirenix.Serialization.IFormatter.SerializedType { get; set; }
  }
}

  // token 0x02000053
  private sealed class <>c__DisplayClass6_0
  {
    // 0x040000FA
    Sirenix.Serialization.IDataReader reader;
    // 0x040000FB
    string name;
    // 0x040000FC
    int elements;
    // 0x040000FD
    long length;
    // 0x060002F2  slot 65535  no body
    public void .ctor();
    // 0x060002F3  slot 65535  no body
    internal TElement <DeserializeImplementation>b__0();
  }

  // token 0x02000054
  private sealed class <>c__DisplayClass7_0
  {
    // 0x040000FE
    Sirenix.Serialization.IDataWriter writer;
    // 0x060002F4  slot 65535  no body
    public void .ctor();
    // 0x060002F5  slot 65535  no body
    internal void <SerializeImplementation>b__0(TElement v);
  }

namespace Sirenix.Serialization
{
  // token 0x02000052
  public sealed class MultiDimensionalArrayFormatter`2 : Sirenix.Serialization.BaseFormatter<TArray>
  {
    // 0x040000F6
    string RANKS_NAME;
    // 0x040000F7
    char RANKS_SEPARATOR;
    // 0x040000F8
    int ArrayRank;
    // 0x040000F9
    Sirenix.Serialization.Serializer<TElement> ValueReaderWriter;
    // 0x060002E9  slot 65535  no body
    private static void .cctor();
    // 0x060002EA  slot 9  no body
    protected virtual TArray GetUninitializedObject();
    // 0x060002EB  slot 10  no body
    protected virtual void DeserializeImplementation(TArray value, Sirenix.Serialization.IDataReader reader);
    // 0x060002EC  slot 11  no body
    protected virtual void SerializeImplementation(TArray value, Sirenix.Serialization.IDataWriter writer);
    // 0x060002ED  slot 65535  no body
    private void IterateArrayWrite(System.Array a, System.Func<TElement> write);
    // 0x060002EE  slot 65535  no body
    private void IterateArrayWrite(System.Array a, int rank, int[] indices, System.Func<TElement> write);
    // 0x060002EF  slot 65535  no body
    private void IterateArrayRead(System.Array a, System.Action<TElement> read);
    // 0x060002F0  slot 65535  no body
    private void IterateArrayRead(System.Array a, int rank, int[] indices, System.Action<TElement> read);
    // 0x060002F1  slot 65535  no body
    public void .ctor();
  }
}

  // token 0x02000056
  private sealed class <>c__DisplayClass7_0
  {
    // 0x04000104
    Sirenix.Serialization.IDataReader reader;
    // 0x04000105
    string name;
    // 0x04000106
    Sirenix.Serialization.WeakMultiDimensionalArrayFormatter <>4__this;
    // 0x04000107
    int elements;
    // 0x04000108
    long length;
    // 0x060002FE  slot 65535  RVA 0x04DEDF10
    public void .ctor();
    // 0x060002FF  slot 65535  RVA 0x04DF9510
    internal object <DeserializeImplementation>b__0();
  }

  // token 0x02000057
  private sealed class <>c__DisplayClass8_0
  {
    // 0x04000109
    Sirenix.Serialization.WeakMultiDimensionalArrayFormatter <>4__this;
    // 0x0400010A
    Sirenix.Serialization.IDataWriter writer;
    // 0x06000300  slot 65535  RVA 0x04DEE4D4
    public void .ctor();
    // 0x06000301  slot 65535  RVA 0x04DF9900
    internal void <SerializeImplementation>b__0(object v);
  }

namespace Sirenix.Serialization
{
  // token 0x02000055
  public sealed class WeakMultiDimensionalArrayFormatter : Sirenix.Serialization.WeakBaseFormatter
  {
    // 0x040000FF
    string RANKS_NAME;
    // 0x04000100
    char RANKS_SEPARATOR;
    // 0x04000101
    int ArrayRank;
    // 0x04000102
    System.Type ElementType;
    // 0x04000103
    Sirenix.Serialization.Serializer ValueReaderWriter;
    // 0x060002F6  slot 65535  RVA 0x04DED63C
    public void .ctor(System.Type arrayType, System.Type elementType);
    // 0x060002F7  slot 7  RVA 0x04DED6EC
    protected virtual object GetUninitializedObject();
    // 0x060002F8  slot 8  RVA 0x04DED6F4
    protected virtual void DeserializeImplementation(object value, Sirenix.Serialization.IDataReader reader);
    // 0x060002F9  slot 9  RVA 0x04DEDF8C
    protected virtual void SerializeImplementation(object value, Sirenix.Serialization.IDataWriter writer);
    // 0x060002FA  slot 65535  RVA 0x04DEDF18
    private void IterateArrayWrite(System.Array a, System.Func<object> write);
    // 0x060002FB  slot 65535  RVA 0x04DEE550
    private void IterateArrayWrite(System.Array a, int rank, int[] indices, System.Func<object> write);
    // 0x060002FC  slot 65535  RVA 0x04DEE4DC
    private void IterateArrayRead(System.Array a, System.Action<object> read);
    // 0x060002FD  slot 65535  RVA 0x04DEE684
    private void IterateArrayRead(System.Array a, int rank, int[] indices, System.Action<object> read);
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000058
  public sealed class NullableFormatter`1 : Sirenix.Serialization.BaseFormatter<System.Nullable<T>>
  {
    // 0x0400010B
    Sirenix.Serialization.Serializer<T> TSerializer;
    // 0x06000302  slot 65535  no body
    private static void .cctor();
    // 0x06000303  slot 65535  no body
    public void .ctor();
    // 0x06000304  slot 10  no body
    protected virtual void DeserializeImplementation(System.Nullable<T> value, Sirenix.Serialization.IDataReader reader);
    // 0x06000305  slot 11  no body
    protected virtual void SerializeImplementation(System.Nullable<T> value, Sirenix.Serialization.IDataWriter writer);
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000059
  public sealed class WeakNullableFormatter : Sirenix.Serialization.WeakBaseFormatter
  {
    // 0x0400010C
    Sirenix.Serialization.Serializer ValueSerializer;
    // 0x06000306  slot 65535  RVA 0x04DEE7B8
    public void .ctor(System.Type nullableType);
    // 0x06000307  slot 8  RVA 0x04DEE87C
    protected virtual void DeserializeImplementation(object value, Sirenix.Serialization.IDataReader reader);
    // 0x06000308  slot 9  RVA 0x04DEE9E0
    protected virtual void SerializeImplementation(object value, Sirenix.Serialization.IDataWriter writer);
    // 0x06000309  slot 7  RVA 0x04DEEAC8
    protected virtual object GetUninitializedObject();
  }
}

namespace Sirenix.Serialization
{
  // token 0x0200005A
  public sealed class PrimitiveArrayFormatter`1 : Sirenix.Serialization.MinimalBaseFormatter<T[]>
  {
    // 0x0600030A  slot 9  no body
    protected virtual T[] GetUninitializedObject();
    // 0x0600030B  slot 10  no body
    protected virtual void Read(T[] value, Sirenix.Serialization.IDataReader reader);
    // 0x0600030C  slot 11  no body
    protected virtual void Write(T[] value, Sirenix.Serialization.IDataWriter writer);
    // 0x0600030D  slot 65535  no body
    public void .ctor();
  }
}

  // token 0x0200005C
  public sealed enum PrimitiveArrayType
  {
    // 0x04000110
    int value__;
    // 0x04000111
    PrimitiveArrayType PrimitiveArray_char;
    // 0x04000112
    PrimitiveArrayType PrimitiveArray_sbyte;
    // 0x04000113
    PrimitiveArrayType PrimitiveArray_short;
    // 0x04000114
    PrimitiveArrayType PrimitiveArray_int;
    // 0x04000115
    PrimitiveArrayType PrimitiveArray_long;
    // 0x04000116
    PrimitiveArrayType PrimitiveArray_byte;
    // 0x04000117
    PrimitiveArrayType PrimitiveArray_ushort;
    // 0x04000118
    PrimitiveArrayType PrimitiveArray_uint;
    // 0x04000119
    PrimitiveArrayType PrimitiveArray_ulong;
    // 0x0400011A
    PrimitiveArrayType PrimitiveArray_decimal;
    // 0x0400011B
    PrimitiveArrayType PrimitiveArray_bool;
    // 0x0400011C
    PrimitiveArrayType PrimitiveArray_float;
    // 0x0400011D
    PrimitiveArrayType PrimitiveArray_double;
    // 0x0400011E
    PrimitiveArrayType PrimitiveArray_Guid;
  }

namespace Sirenix.Serialization
{
  // token 0x0200005B
  public sealed class WeakPrimitiveArrayFormatter : Sirenix.Serialization.WeakMinimalBaseFormatter
  {
    // 0x0400010D
    System.Collections.Generic.Dictionary<System.Type, PrimitiveArrayType> PrimitiveTypes;
    // 0x0400010E
    System.Type ElementType;
    // 0x0400010F
    PrimitiveArrayType PrimitiveType;
    // 0x0600030E  slot 65535  RVA 0x04DEEAD0
    public void .ctor(System.Type arrayType, System.Type elementType);
    // 0x0600030F  slot 7  RVA 0x04DEEC3C
    protected virtual object GetUninitializedObject();
    // 0x06000310  slot 8  RVA 0x04DEEC44
    protected virtual void Read(object value, Sirenix.Serialization.IDataReader reader);
    // 0x06000311  slot 9  RVA 0x04DEF5F0
    protected virtual void Write(object value, Sirenix.Serialization.IDataWriter writer);
    // 0x06000312  slot 65535  RVA 0x04DEFEFC
    private static void .cctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x0200005D
  public class QueueFormatter`2 : Sirenix.Serialization.BaseFormatter<TQueue>
  {
    // 0x0400011F
    Sirenix.Serialization.Serializer<TValue> TSerializer;
    // 0x04000120
    bool IsPlainQueue;
    // 0x06000313  slot 65535  no body
    private static void .cctor();
    // 0x06000314  slot 65535  no body
    public void .ctor();
    // 0x06000315  slot 9  no body
    protected virtual TQueue GetUninitializedObject();
    // 0x06000316  slot 10  no body
    protected virtual void DeserializeImplementation(TQueue value, Sirenix.Serialization.IDataReader reader);
    // 0x06000317  slot 11  no body
    protected virtual void SerializeImplementation(TQueue value, Sirenix.Serialization.IDataWriter writer);
  }
}

namespace Sirenix.Serialization
{
  // token 0x0200005E
  public class WeakQueueFormatter : Sirenix.Serialization.WeakBaseFormatter
  {
    // 0x04000121
    Sirenix.Serialization.Serializer ElementSerializer;
    // 0x04000122
    bool IsPlainQueue;
    // 0x04000123
    System.Reflection.MethodInfo EnqueueMethod;
    // 0x06000318  slot 65535  RVA 0x04DF02E4
    public void .ctor(System.Type serializedType);
    // 0x06000319  slot 7  RVA 0x04DF060C
    protected virtual object GetUninitializedObject();
    // 0x0600031A  slot 8  RVA 0x04DF0614
    protected virtual void DeserializeImplementation(object value, Sirenix.Serialization.IDataReader reader);
    // 0x0600031B  slot 9  RVA 0x04DF0F80
    protected virtual void SerializeImplementation(object value, Sirenix.Serialization.IDataWriter writer);
  }
}

namespace Sirenix.Serialization
{
  // token 0x0200005F
  public class ReflectionFormatter`1 : Sirenix.Serialization.BaseFormatter<T>
  {
    // 0x04000124
    Sirenix.Serialization.ISerializationPolicy <OverridePolicy>k__BackingField;
    // 0x0600031C  slot 65535  no body
    public void .ctor();
    // 0x0600031D  slot 65535  no body
    public void .ctor(Sirenix.Serialization.ISerializationPolicy overridePolicy);
    // 0x0600031E  slot 65535  no body
    public Sirenix.Serialization.ISerializationPolicy get_OverridePolicy();
    // 0x0600031F  slot 65535  no body
    private void set_OverridePolicy(Sirenix.Serialization.ISerializationPolicy value);
    // 0x06000320  slot 10  no body
    protected virtual void DeserializeImplementation(T value, Sirenix.Serialization.IDataReader reader);
    // 0x06000321  slot 11  no body
    protected virtual void SerializeImplementation(T value, Sirenix.Serialization.IDataWriter writer);
    // 0x1700002B
    public T OverridePolicy { get; set; }
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000060
  public class WeakReflectionFormatter : Sirenix.Serialization.WeakBaseFormatter
  {
    // 0x06000322  slot 65535  RVA 0x04DF15F0
    public void .ctor(System.Type serializedType);
    // 0x06000323  slot 8  RVA 0x04DF15F8
    protected virtual void DeserializeImplementation(object value, Sirenix.Serialization.IDataReader reader);
    // 0x06000324  slot 9  RVA 0x04DF2100
    protected virtual void SerializeImplementation(object value, Sirenix.Serialization.IDataWriter writer);
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000061
  public interface ReflectionOrEmittedBaseFormatter`1 : Sirenix.Serialization.ReflectionFormatter<T>
  {
    // 0x06000325  slot 65535  no body
    protected void .ctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000062
  public sealed class SelfFormatterFormatter`1 : Sirenix.Serialization.BaseFormatter<T>
  {
    // 0x06000326  slot 10  no body
    protected virtual void DeserializeImplementation(T value, Sirenix.Serialization.IDataReader reader);
    // 0x06000327  slot 11  no body
    protected virtual void SerializeImplementation(T value, Sirenix.Serialization.IDataWriter writer);
    // 0x06000328  slot 65535  no body
    public void .ctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000063
  public sealed class WeakSelfFormatterFormatter : Sirenix.Serialization.WeakBaseFormatter
  {
    // 0x06000329  slot 65535  RVA 0x04DF248C
    public void .ctor(System.Type serializedType);
    // 0x0600032A  slot 8  RVA 0x04DF2494
    protected virtual void DeserializeImplementation(object value, Sirenix.Serialization.IDataReader reader);
    // 0x0600032B  slot 9  RVA 0x04DF2598
    protected virtual void SerializeImplementation(object value, Sirenix.Serialization.IDataWriter writer);
  }
}

  // token 0x02000065
  private sealed class <>c__DisplayClass2_0
  {
    // 0x04000127
    System.Reflection.ConstructorInfo constructor;
    // 0x06000333  slot 65535  no body
    public void .ctor();
    // 0x06000334  slot 65535  no body
    internal T <.cctor>b__0(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
  }

namespace Sirenix.Serialization
{
  // token 0x02000064
  public sealed class SerializableFormatter`1 : Sirenix.Serialization.BaseFormatter<T>
  {
    // 0x04000125
    System.Func<System.Runtime.Serialization.SerializationInfo, System.Runtime.Serialization.StreamingContext, T> ISerializableConstructor;
    // 0x04000126
    Sirenix.Serialization.ReflectionFormatter<T> ReflectionFormatter;
    // 0x0600032C  slot 65535  no body
    private static void .cctor();
    // 0x0600032D  slot 9  no body
    protected virtual T GetUninitializedObject();
    // 0x0600032E  slot 10  no body
    protected virtual void DeserializeImplementation(T value, Sirenix.Serialization.IDataReader reader);
    // 0x0600032F  slot 11  no body
    protected virtual void SerializeImplementation(T value, Sirenix.Serialization.IDataWriter writer);
    // 0x06000330  slot 65535  no body
    private System.Runtime.Serialization.SerializationInfo ReadSerializationInfo(Sirenix.Serialization.IDataReader reader);
    // 0x06000331  slot 65535  no body
    private void WriteSerializationInfo(System.Runtime.Serialization.SerializationInfo info, Sirenix.Serialization.IDataWriter writer);
    // 0x06000332  slot 65535  no body
    public void .ctor();
  }
}

  // token 0x02000067
  private sealed class <>c__DisplayClass2_0
  {
    // 0x0400012A
    Sirenix.Serialization.WeakSerializableFormatter <>4__this;
    // 0x0400012B
    System.Reflection.ConstructorInfo constructor;
    // 0x0600033B  slot 65535  RVA 0x04DF2C38
    public void .ctor();
    // 0x0600033C  slot 65535  RVA 0x04DF9930
    internal System.Runtime.Serialization.ISerializable <.ctor>b__0(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
  }

namespace Sirenix.Serialization
{
  // token 0x02000066
  public sealed class WeakSerializableFormatter : Sirenix.Serialization.WeakBaseFormatter
  {
    // 0x04000128
    System.Func<System.Runtime.Serialization.SerializationInfo, System.Runtime.Serialization.StreamingContext, System.Runtime.Serialization.ISerializable> ISerializableConstructor;
    // 0x04000129
    Sirenix.Serialization.WeakReflectionFormatter ReflectionFormatter;
    // 0x06000335  slot 65535  RVA 0x04DF2698
    public void .ctor(System.Type serializedType);
    // 0x06000336  slot 7  RVA 0x04DF2C40
    protected virtual object GetUninitializedObject();
    // 0x06000337  slot 8  RVA 0x04DF2C48
    protected virtual void DeserializeImplementation(object value, Sirenix.Serialization.IDataReader reader);
    // 0x06000338  slot 9  RVA 0x04DF3704
    protected virtual void SerializeImplementation(object value, Sirenix.Serialization.IDataWriter writer);
    // 0x06000339  slot 65535  RVA 0x04DF3008
    private System.Runtime.Serialization.SerializationInfo ReadSerializationInfo(Sirenix.Serialization.IDataReader reader);
    // 0x0600033A  slot 65535  RVA 0x04DF3A78
    private void WriteSerializationInfo(System.Runtime.Serialization.SerializationInfo info, Sirenix.Serialization.IDataWriter writer);
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000068
  public class StackFormatter`2 : Sirenix.Serialization.BaseFormatter<TStack>
  {
    // 0x0400012C
    Sirenix.Serialization.Serializer<TValue> TSerializer;
    // 0x0400012D
    bool IsPlainStack;
    // 0x0600033D  slot 65535  no body
    private static void .cctor();
    // 0x0600033E  slot 65535  no body
    public void .ctor();
    // 0x0600033F  slot 9  no body
    protected virtual TStack GetUninitializedObject();
    // 0x06000340  slot 10  no body
    protected virtual void DeserializeImplementation(TStack value, Sirenix.Serialization.IDataReader reader);
    // 0x06000341  slot 11  no body
    protected virtual void SerializeImplementation(TStack value, Sirenix.Serialization.IDataWriter writer);
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000069
  public class WeakStackFormatter : Sirenix.Serialization.WeakBaseFormatter
  {
    // 0x0400012E
    Sirenix.Serialization.Serializer ElementSerializer;
    // 0x0400012F
    bool IsPlainStack;
    // 0x04000130
    System.Reflection.MethodInfo PushMethod;
    // 0x06000342  slot 65535  RVA 0x04DF406C
    public void .ctor(System.Type serializedType);
    // 0x06000343  slot 7  RVA 0x04DF42FC
    protected virtual object GetUninitializedObject();
    // 0x06000344  slot 8  RVA 0x04DF4304
    protected virtual void DeserializeImplementation(object value, Sirenix.Serialization.IDataReader reader);
    // 0x06000345  slot 9  RVA 0x04DF4C2C
    protected virtual void SerializeImplementation(object value, Sirenix.Serialization.IDataWriter writer);
  }
}

namespace Sirenix.Serialization
{
  // token 0x0200006A
  public sealed class TimeSpanFormatter : Sirenix.Serialization.MinimalBaseFormatter<System.TimeSpan>
  {
    // 0x06000346  slot 10  RVA 0x03BC1748
    protected virtual void Read(System.TimeSpan value, Sirenix.Serialization.IDataReader reader);
    // 0x06000347  slot 11  RVA 0x03BC1894
    protected virtual void Write(System.TimeSpan value, Sirenix.Serialization.IDataWriter writer);
    // 0x06000348  slot 65535  RVA 0x03BC1958
    public void .ctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x0200006B
  public sealed class TypeFormatter : Sirenix.Serialization.MinimalBaseFormatter<System.Type>
  {
    // 0x06000349  slot 10  RVA 0x03BCC450
    protected virtual void Read(System.Type value, Sirenix.Serialization.IDataReader reader);
    // 0x0600034A  slot 11  RVA 0x03BCC714
    protected virtual void Write(System.Type value, Sirenix.Serialization.IDataWriter writer);
    // 0x0600034B  slot 9  RVA 0x03BCC8E8
    protected virtual System.Type GetUninitializedObject();
    // 0x0600034C  slot 65535  RVA 0x03BCC8F0
    public void .ctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x0200006C
  public sealed class VersionFormatter : Sirenix.Serialization.MinimalBaseFormatter<System.Version>
  {
    // 0x0600034D  slot 9  RVA 0x03BDC89C
    protected virtual System.Version GetUninitializedObject();
    // 0x0600034E  slot 10  RVA 0x03BDC8A4
    protected virtual void Read(System.Version value, Sirenix.Serialization.IDataReader reader);
    // 0x0600034F  slot 11  RVA 0x03BDCB5C
    protected virtual void Write(System.Version value, Sirenix.Serialization.IDataWriter writer);
    // 0x06000350  slot 65535  RVA 0x03BDCD90
    public void .ctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x0200006D
  public class AllowDeserializeInvalidDataAttribute : System.Attribute
  {
    // 0x06000351  slot 65535  RVA 0x04863B0C
    public void .ctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x0200006E
  public sealed class AlwaysFormatsSelfAttribute : System.Attribute
  {
    // 0x06000352  slot 65535  RVA 0x04863B14
    public void .ctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x0200006F
  public sealed interface ArchitectureInfo
  {
    // 0x04000131
    bool Architecture_Supports_Unaligned_Float32_Reads;
    // 0x04000132
    bool Architecture_Supports_All_Unaligned_ReadWrites;
    // 0x06000353  slot 65535  RVA 0x0486924C
    private static void .cctor();
    // 0x06000354  slot 65535  RVA 0x048692EC
    internal static void SetRuntimePlatform(UnityEngine.RuntimePlatform platform);
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000070
  public sealed class Buffer`1
  {
    // 0x04000133
    object LOCK;
    // 0x04000134
    System.Collections.Generic.List<Sirenix.Serialization.Buffer<T>> FreeBuffers;
    // 0x04000135
    int count;
    // 0x04000136
    T[] array;
    // 0x04000137
    bool isFree;
    // 0x06000355  slot 65535  no body
    private void .ctor(int count);
    // 0x06000356  slot 65535  no body
    public int get_Count();
    // 0x06000357  slot 65535  no body
    public T[] get_Array();
    // 0x06000358  slot 65535  no body
    public bool get_IsFree();
    // 0x06000359  slot 65535  no body
    public static Sirenix.Serialization.Buffer<T> Claim(int minimumCapacity);
    // 0x0600035A  slot 65535  no body
    public static void Free(Sirenix.Serialization.Buffer<T> buffer);
    // 0x0600035B  slot 65535  no body
    public void Free();
    // 0x0600035C  slot 4  no body
    public virtual sealed void Dispose();
    // 0x0600035D  slot 65535  no body
    private static int NextPowerOfTwo(int v);
    // 0x0600035E  slot 65535  no body
    private static void .cctor();
    // 0x1700002C
    public T Count { get; set; }
    // 0x1700002D
    public T Array { get; set; }
    // 0x1700002E
    public T IsFree { get; set; }
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000071
  internal sealed class CachedMemoryStream
  {
    // 0x04000138
    int InitialCapacity;
    // 0x04000139
    int MaxCapacity;
    // 0x0400013A
    System.IO.MemoryStream memoryStream;
    // 0x0600035F  slot 65535  RVA 0x0387248C
    public System.IO.MemoryStream get_MemoryStream();
    // 0x06000360  slot 65535  RVA 0x03872554
    public void .ctor();
    // 0x06000361  slot 4  RVA 0x03872600
    public virtual sealed void OnFreed();
    // 0x06000362  slot 5  RVA 0x0387271C
    public virtual sealed void OnClaimed();
    // 0x06000363  slot 65535  RVA 0x0387276C
    public static Sirenix.Serialization.Utilities.Cache<Sirenix.Serialization.CachedMemoryStream> Claim(int minCapacity);
    // 0x06000364  slot 65535  RVA 0x03872840
    public static Sirenix.Serialization.Utilities.Cache<Sirenix.Serialization.CachedMemoryStream> Claim(byte[] bytes);
    // 0x06000365  slot 65535  RVA 0x03872918
    private static void .cctor();
    // 0x1700002F
    public T MemoryStream { get; set; }
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000072
  public class CustomFormatterAttribute : System.Attribute
  {
    // 0x0400013B
    int Priority;
    // 0x06000366  slot 65535  RVA 0x0387398C
    public void .ctor();
    // 0x06000367  slot 65535  RVA 0x038739B4
    public void .ctor(int priority);
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000073
  public class CustomGenericFormatterAttribute : Sirenix.Serialization.CustomFormatterAttribute
  {
    // 0x0400013C
    System.Type SerializedGenericTypeDefinition;
    // 0x06000368  slot 65535  RVA 0x038739E0
    public void .ctor(System.Type serializedGenericTypeDefinition, int priority);
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000074
  public class CustomSerializationPolicy
  {
    // 0x0400013D
    string id;
    // 0x0400013E
    bool allowNonSerializableTypes;
    // 0x0400013F
    System.Func<System.Reflection.MemberInfo, bool> shouldSerializeFunc;
    // 0x06000369  slot 65535  RVA 0x03873B50
    public void .ctor(string id, bool allowNonSerializableTypes, System.Func<System.Reflection.MemberInfo, bool> shouldSerializeFunc);
    // 0x0600036A  slot 4  RVA 0x03873C08
    public virtual sealed string get_ID();
    // 0x0600036B  slot 5  RVA 0x03873C10
    public virtual sealed bool get_AllowNonSerializableTypes();
    // 0x0600036C  slot 6  RVA 0x03873C18
    public virtual sealed bool ShouldSerializeMember(System.Reflection.MemberInfo member);
    // 0x17000030
    public T ID { get; set; }
    // 0x17000031
    public T AllowNonSerializableTypes { get; set; }
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000075
  public sealed class BindTypeNameToTypeAttribute : System.Attribute
  {
    // 0x04000140
    System.Type NewType;
    // 0x04000141
    string OldTypeName;
    // 0x0600036D  slot 65535  RVA 0x038712E4
    public void .ctor(string oldFullTypeName, System.Type newType);
  }
}

  // token 0x02000077
  private sealed class <>c
  {
    // 0x0400014C
    <>c <>9;
    // 0x0600037D  slot 65535  RVA 0x04DF5D84
    private static void .cctor();
    // 0x0600037E  slot 65535  RVA 0x04DF5DE4
    public void .ctor();
    // 0x0600037F  slot 65535  RVA 0x04DF5DEC
    internal void <.cctor>b__10_0(object sender, System.AssemblyLoadEventArgs args);
  }

namespace Sirenix.Serialization
{
  // token 0x02000076
  public class DefaultSerializationBinder : Sirenix.Serialization.TwoWaySerializationBinder
  {
    // 0x04000142
    object ASSEMBLY_LOOKUP_LOCK;
    // 0x04000143
    System.Collections.Generic.Dictionary<string, System.Reflection.Assembly> assemblyNameLookUp;
    // 0x04000144
    System.Collections.Generic.Dictionary<string, System.Type> customTypeNameToTypeBindings;
    // 0x04000145
    object TYPETONAME_LOCK;
    // 0x04000146
    System.Collections.Generic.Dictionary<System.Type, string> nameMap;
    // 0x04000147
    object NAMETOTYPE_LOCK;
    // 0x04000148
    System.Collections.Generic.Dictionary<string, System.Type> typeMap;
    // 0x04000149
    object ASSEMBLY_REGISTER_QUEUE_LOCK;
    // 0x0400014A
    System.Collections.Generic.List<System.Reflection.Assembly> assembliesQueuedForRegister;
    // 0x0400014B
    System.Collections.Generic.List<System.AssemblyLoadEventArgs> assemblyLoadEventsQueuedForRegister;
    // 0x0600036E  slot 65535  RVA 0x038750CC
    private static void .cctor();
    // 0x0600036F  slot 65535  RVA 0x03875570
    private static void RegisterAllQueuedAssembliesRepeating();
    // 0x06000370  slot 65535  RVA 0x038755F0
    private static bool RegisterQueuedAssemblies();
    // 0x06000371  slot 65535  RVA 0x0387584C
    private static bool RegisterQueuedAssemblyLoadEvents();
    // 0x06000372  slot 65535  RVA 0x03875B60
    private static void RegisterAssembly(System.Reflection.Assembly assembly);
    // 0x06000373  slot 4  RVA 0x038760D8
    public virtual string BindToName(System.Type type, Sirenix.Serialization.DebugContext debugContext);
    // 0x06000374  slot 6  RVA 0x0387689C
    public virtual bool ContainsType(string typeName);
    // 0x06000375  slot 5  RVA 0x03876A04
    public virtual System.Type BindToType(string typeName, Sirenix.Serialization.DebugContext debugContext);
    // 0x06000376  slot 65535  RVA 0x03876CDC
    private System.Type ParseTypeName(string typeName, Sirenix.Serialization.DebugContext debugContext);
    // 0x06000377  slot 65535  RVA 0x03877D94
    private static void ParseName(string fullName, string typeName, string assemblyName);
    // 0x06000378  slot 65535  RVA 0x03877500
    private System.Type ParseGenericAndOrArrayType(string typeName, Sirenix.Serialization.DebugContext debugContext);
    // 0x06000379  slot 65535  RVA 0x03877F2C
    private static bool TryParseGenericAndOrArrayTypeName(string typeName, string actualTypeName, bool isGeneric, System.Collections.Generic.List<string> genericArgNames, bool isArray, int arrayRank);
    // 0x0600037A  slot 65535  RVA 0x03878270
    private static char Peek(string str, int i, int ahead);
    // 0x0600037B  slot 65535  RVA 0x038782A0
    private static bool ReadGenericArg(string typeName, int i, string argName);
    // 0x0600037C  slot 65535  RVA 0x03878394
    public void .ctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000078
  public sealed class DeserializationContext
  {
    // 0x0400014D
    Sirenix.Serialization.SerializationConfig config;
    // 0x0400014E
    System.Collections.Generic.Dictionary<int, object> internalIdReferenceMap;
    // 0x0400014F
    System.Runtime.Serialization.StreamingContext streamingContext;
    // 0x04000150
    System.Runtime.Serialization.IFormatterConverter formatterConverter;
    // 0x04000151
    Sirenix.Serialization.TwoWaySerializationBinder binder;
    // 0x04000152
    Sirenix.Serialization.IExternalStringReferenceResolver <StringReferenceResolver>k__BackingField;
    // 0x04000153
    Sirenix.Serialization.IExternalGuidReferenceResolver <GuidReferenceResolver>k__BackingField;
    // 0x04000154
    Sirenix.Serialization.IExternalIndexReferenceResolver <IndexReferenceResolver>k__BackingField;
    // 0x06000380  slot 65535  RVA 0x03878714
    public void .ctor();
    // 0x06000381  slot 65535  RVA 0x03878870
    public void .ctor(System.Runtime.Serialization.StreamingContext context);
    // 0x06000382  slot 65535  RVA 0x038788E8
    public void .ctor(System.Runtime.Serialization.FormatterConverter formatterConverter);
    // 0x06000383  slot 65535  RVA 0x0387877C
    public void .ctor(System.Runtime.Serialization.StreamingContext context, System.Runtime.Serialization.FormatterConverter formatterConverter);
    // 0x06000384  slot 65535  RVA 0x0387896C
    public Sirenix.Serialization.TwoWaySerializationBinder get_Binder();
    // 0x06000385  slot 65535  RVA 0x038789E0
    public void set_Binder(Sirenix.Serialization.TwoWaySerializationBinder value);
    // 0x06000386  slot 65535  RVA 0x038789E8
    public Sirenix.Serialization.IExternalStringReferenceResolver get_StringReferenceResolver();
    // 0x06000387  slot 65535  RVA 0x038789F0
    public void set_StringReferenceResolver(Sirenix.Serialization.IExternalStringReferenceResolver value);
    // 0x06000388  slot 65535  RVA 0x038789F8
    public Sirenix.Serialization.IExternalGuidReferenceResolver get_GuidReferenceResolver();
    // 0x06000389  slot 65535  RVA 0x03878A00
    public void set_GuidReferenceResolver(Sirenix.Serialization.IExternalGuidReferenceResolver value);
    // 0x0600038A  slot 65535  RVA 0x03878A08
    public Sirenix.Serialization.IExternalIndexReferenceResolver get_IndexReferenceResolver();
    // 0x0600038B  slot 65535  RVA 0x03878A10
    public void set_IndexReferenceResolver(Sirenix.Serialization.IExternalIndexReferenceResolver value);
    // 0x0600038C  slot 65535  RVA 0x03878A18
    public System.Runtime.Serialization.StreamingContext get_StreamingContext();
    // 0x0600038D  slot 65535  RVA 0x03878A24
    public System.Runtime.Serialization.IFormatterConverter get_FormatterConverter();
    // 0x0600038E  slot 65535  RVA 0x03871884
    public Sirenix.Serialization.SerializationConfig get_Config();
    // 0x0600038F  slot 65535  RVA 0x03878A2C
    public void set_Config(Sirenix.Serialization.SerializationConfig value);
    // 0x06000390  slot 65535  RVA 0x03878A34
    public void RegisterInternalReference(int id, object reference);
    // 0x06000391  slot 65535  RVA 0x03878AA0
    public object GetInternalReference(int id);
    // 0x06000392  slot 65535  RVA 0x03878B14
    public object GetExternalObject(int index);
    // 0x06000393  slot 65535  RVA 0x03878CBC
    public object GetExternalObject(System.Guid guid);
    // 0x06000394  slot 65535  RVA 0x03878EE8
    public object GetExternalObject(string id);
    // 0x06000395  slot 65535  RVA 0x038788F8
    public void Reset();
    // 0x06000396  slot 4  RVA 0x038790DC
    private virtual sealed void Sirenix.Serialization.Utilities.ICacheNotificationReceiver.OnFreed();
    // 0x06000397  slot 5  RVA 0x038790E0
    private virtual sealed void Sirenix.Serialization.Utilities.ICacheNotificationReceiver.OnClaimed();
    // 0x17000032
    public T Binder { get; set; }
    // 0x17000033
    public T StringReferenceResolver { get; set; }
    // 0x17000034
    public T GuidReferenceResolver { get; set; }
    // 0x17000035
    public T IndexReferenceResolver { get; set; }
    // 0x17000036
    public TProcessor StreamingContext { get; set; }
    // 0x17000037
    public ArrayType FormatterConverter { get; set; }
    // 0x17000038
    public FieldType Config { get; set; }
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000079
  public sealed class EmittedAssemblyAttribute : System.Attribute
  {
    // 0x06000398  slot 65535  RVA 0x0387F4A4
    public void .ctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x0200007A
  public sealed enum EntryType
  {
    // 0x04000155
    byte value__;
    // 0x04000156
    Sirenix.Serialization.EntryType Invalid;
    // 0x04000157
    Sirenix.Serialization.EntryType String;
    // 0x04000158
    Sirenix.Serialization.EntryType Guid;
    // 0x04000159
    Sirenix.Serialization.EntryType Integer;
    // 0x0400015A
    Sirenix.Serialization.EntryType FloatingPoint;
    // 0x0400015B
    Sirenix.Serialization.EntryType Boolean;
    // 0x0400015C
    Sirenix.Serialization.EntryType Null;
    // 0x0400015D
    Sirenix.Serialization.EntryType StartOfNode;
    // 0x0400015E
    Sirenix.Serialization.EntryType EndOfNode;
    // 0x0400015F
    Sirenix.Serialization.EntryType InternalReference;
    // 0x04000160
    Sirenix.Serialization.EntryType ExternalReferenceByIndex;
    // 0x04000161
    Sirenix.Serialization.EntryType ExternalReferenceByGuid;
    // 0x04000162
    Sirenix.Serialization.EntryType StartOfArray;
    // 0x04000163
    Sirenix.Serialization.EntryType EndOfArray;
    // 0x04000164
    Sirenix.Serialization.EntryType PrimitiveArray;
    // 0x04000165
    Sirenix.Serialization.EntryType EndOfStream;
    // 0x04000166
    Sirenix.Serialization.EntryType ExternalReferenceByString;
  }
}

namespace Sirenix.Serialization
{
  // token 0x0200007B
  public sealed class ExcludeDataFromInspectorAttribute : System.Attribute
  {
    // 0x06000399  slot 65535  RVA 0x0387F4B4
    public void .ctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x0200007C
  public sealed enum FormatterLocationStep
  {
    // 0x04000167
    int value__;
    // 0x04000168
    Sirenix.Serialization.FormatterLocationStep BeforeRegisteredFormatters;
    // 0x04000169
    Sirenix.Serialization.FormatterLocationStep AfterRegisteredFormatters;
  }
}

  // token 0x0200007E
  private sealed class <>c
  {
    // 0x04000170
    <>c <>9;
    // 0x04000171
    System.Func<System.Reflection.MemberInfo, string> <>9__15_0;
    // 0x04000172
    System.Func<System.Reflection.MemberInfo, System.Reflection.MemberInfo> <>9__15_1;
    // 0x04000173
    System.Func<System.Reflection.MemberInfo, bool> <>9__16_0;
    // 0x060003A7  slot 65535  RVA 0x04DF71D4
    private static void .cctor();
    // 0x060003A8  slot 65535  RVA 0x04DF7234
    public void .ctor();
    // 0x060003A9  slot 65535  RVA 0x04DF723C
    internal string <FindSerializableMembersMap>b__15_0(System.Reflection.MemberInfo n);
    // 0x060003AA  slot 65535  RVA 0x04DF725C
    internal System.Reflection.MemberInfo <FindSerializableMembersMap>b__15_1(System.Reflection.MemberInfo n);
    // 0x060003AB  slot 65535  RVA 0x04DF7264
    internal bool <FindSerializableMembers>b__16_0(System.Reflection.MemberInfo n);
  }

  // token 0x0200007F
  private sealed class <>c__DisplayClass16_0
  {
    // 0x04000174
    System.Reflection.MemberInfo member;
    // 0x060003AC  slot 65535  RVA 0x04DF7320
    public void .ctor();
    // 0x060003AD  slot 65535  RVA 0x04DF7328
    internal bool <FindSerializableMembers>b__1(System.Reflection.MemberInfo n);
  }

namespace Sirenix.Serialization
{
  // token 0x0200007D
  public sealed interface FormatterUtilities
  {
    // 0x0400016A
    Sirenix.Serialization.Utilities.DoubleLookupDictionary<Sirenix.Serialization.ISerializationPolicy, System.Type, System.Reflection.MemberInfo[]> MemberArrayCache;
    // 0x0400016B
    Sirenix.Serialization.Utilities.DoubleLookupDictionary<Sirenix.Serialization.ISerializationPolicy, System.Type, System.Collections.Generic.Dictionary<string, System.Reflection.MemberInfo>> MemberMapCache;
    // 0x0400016C
    object LOCK;
    // 0x0400016D
    System.Collections.Generic.HashSet<System.Type> PrimitiveArrayTypes;
    // 0x0400016E
    System.Reflection.FieldInfo UnityObjectRuntimeErrorStringField;
    // 0x0400016F
    string UnityObjectRuntimeErrorString;
    // 0x0600039A  slot 65535  RVA 0x03883AA4
    private static void .cctor();
    // 0x0600039B  slot 65535  RVA 0x03883F20
    public static System.Collections.Generic.Dictionary<string, System.Reflection.MemberInfo> GetSerializableMembersMap(System.Type type, Sirenix.Serialization.ISerializationPolicy policy);
    // 0x0600039C  slot 65535  RVA 0x03884818
    public static System.Reflection.MemberInfo[] GetSerializableMembers(System.Type type, Sirenix.Serialization.ISerializationPolicy policy);
    // 0x0600039D  slot 65535  RVA 0x03885218
    public static UnityEngine.Object CreateUnityNull(System.Type nullType, System.Type owningType);
    // 0x0600039E  slot 65535  RVA 0x03883608
    public static bool IsPrimitiveType(System.Type type);
    // 0x0600039F  slot 65535  RVA 0x03885604
    public static bool IsPrimitiveArrayType(System.Type type);
    // 0x060003A0  slot 65535  RVA 0x03885690
    public static System.Type GetContainedType(System.Reflection.MemberInfo member);
    // 0x060003A1  slot 65535  RVA 0x038857D8
    public static object GetMemberValue(System.Reflection.MemberInfo member, object obj);
    // 0x060003A2  slot 65535  RVA 0x0388595C
    public static void SetMemberValue(System.Reflection.MemberInfo member, object obj, object value);
    // 0x060003A3  slot 65535  RVA 0x03884144
    private static System.Collections.Generic.Dictionary<string, System.Reflection.MemberInfo> FindSerializableMembersMap(System.Type type, Sirenix.Serialization.ISerializationPolicy policy);
    // 0x060003A4  slot 65535  RVA 0x03884AB0
    private static void FindSerializableMembers(System.Type type, System.Collections.Generic.List<System.Reflection.MemberInfo> members, Sirenix.Serialization.ISerializationPolicy policy);
    // 0x060003A5  slot 65535  RVA 0x03885D58
    internal static System.Reflection.MemberInfo GetPrivateMemberAlias(System.Reflection.MemberInfo member, string prefixString, string separatorString);
    // 0x060003A6  slot 65535  RVA 0x03885BB0
    private static bool MemberIsPrivate(System.Reflection.MemberInfo member);
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000080
  public interface IAskIfCanFormatTypes
  {
    // 0x060003AE  slot 0  no body
    public virtual bool CanFormatType(System.Type type);
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000081
  public interface IExternalGuidReferenceResolver
  {
    // 0x060003AF  slot 0  no body
    public virtual Sirenix.Serialization.IExternalGuidReferenceResolver get_NextResolver();
    // 0x060003B0  slot 1  no body
    public virtual void set_NextResolver(Sirenix.Serialization.IExternalGuidReferenceResolver value);
    // 0x060003B1  slot 2  no body
    public virtual bool TryResolveReference(System.Guid guid, object value);
    // 0x060003B2  slot 3  no body
    public virtual bool CanReference(object value, System.Guid guid);
    // 0x17000039
    public T NextResolver { get; set; }
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000082
  public interface IExternalIndexReferenceResolver
  {
    // 0x060003B3  slot 0  no body
    public virtual bool TryResolveReference(int index, object value);
    // 0x060003B4  slot 1  no body
    public virtual bool CanReference(object value, int index);
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000083
  public interface IExternalStringReferenceResolver
  {
    // 0x060003B5  slot 0  no body
    public virtual Sirenix.Serialization.IExternalStringReferenceResolver get_NextResolver();
    // 0x060003B6  slot 1  no body
    public virtual void set_NextResolver(Sirenix.Serialization.IExternalStringReferenceResolver value);
    // 0x060003B7  slot 2  no body
    public virtual bool TryResolveReference(string id, object value);
    // 0x060003B8  slot 3  no body
    public virtual bool CanReference(object value, string id);
    // 0x1700003A
    public T NextResolver { get; set; }
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000084
  public interface ISelfFormatter
  {
    // 0x060003B9  slot 0  no body
    public virtual void Serialize(Sirenix.Serialization.IDataWriter writer);
    // 0x060003BA  slot 1  no body
    public virtual void Deserialize(Sirenix.Serialization.IDataReader reader);
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000085
  public interface ISerializationPolicy
  {
    // 0x060003BB  slot 0  no body
    public virtual string get_ID();
    // 0x060003BC  slot 1  no body
    public virtual bool get_AllowNonSerializableTypes();
    // 0x060003BD  slot 2  no body
    public virtual bool ShouldSerializeMember(System.Reflection.MemberInfo member);
    // 0x1700003B
    public T ID { get; set; }
    // 0x1700003C
    public T AllowNonSerializableTypes { get; set; }
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000086
  public sealed struct NodeInfo
  {
    // 0x04000175
    Sirenix.Serialization.NodeInfo Empty;
    // 0x04000176
    string Name;
    // 0x04000177
    int Id;
    // 0x04000178
    System.Type Type;
    // 0x04000179
    bool IsArray;
    // 0x0400017A
    bool IsEmpty;
    // 0x060003BE  slot 65535  RVA 0x04239CA4
    public void .ctor(string name, int id, System.Type type, bool isArray);
    // 0x060003BF  slot 65535  RVA 0x04239CC0
    private void .ctor(bool parameter);
    // 0x060003C0  slot 65535  RVA 0x04239CDC
    public static bool op_Equality(Sirenix.Serialization.NodeInfo a, Sirenix.Serialization.NodeInfo b);
    // 0x060003C1  slot 65535  RVA 0x04239DC8
    public static bool op_Inequality(Sirenix.Serialization.NodeInfo a, Sirenix.Serialization.NodeInfo b);
    // 0x060003C2  slot 0  RVA 0x04239E6C
    public virtual bool Equals(object obj);
    // 0x060003C3  slot 2  RVA 0x04239F48
    public virtual int GetHashCode();
    // 0x060003C4  slot 65535  RVA 0x0423A08C
    private static void .cctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000087
  public class OdinSerializeAttribute : System.Attribute
  {
    // 0x060003C5  slot 65535  RVA 0x0423A0F4
    public void .ctor();
  }
}

  // token 0x02000089
  private sealed class <>c
  {
    // 0x04000182
    <>c <>9;
    // 0x04000183
    System.Func<System.Reflection.MemberInfo, bool> <>9__13_0;
    // 0x04000184
    System.Func<System.Reflection.MemberInfo, bool> <>9__16_0;
    // 0x060003D1  slot 65535  RVA 0x04DF775C
    private static void .cctor();
    // 0x060003D2  slot 65535  RVA 0x04DF77BC
    public void .ctor();
    // 0x060003D3  slot 65535  RVA 0x04DF77C4
    internal bool <GetInstanceOfStep>b__13_0(System.Reflection.MemberInfo n);
    // 0x060003D4  slot 65535  RVA 0x04DF7880
    internal bool <TrySetInstanceOfStep>b__16_0(System.Reflection.MemberInfo n);
  }

namespace Sirenix.Serialization
{
  // token 0x02000088
  public sealed class PrefabModification
  {
    // 0x0400017B
    Sirenix.Serialization.PrefabModificationType ModificationType;
    // 0x0400017C
    string Path;
    // 0x0400017D
    System.Collections.Generic.List<string> ReferencePaths;
    // 0x0400017E
    object ModifiedValue;
    // 0x0400017F
    int NewLength;
    // 0x04000180
    object[] DictionaryKeysAdded;
    // 0x04000181
    object[] DictionaryKeysRemoved;
    // 0x060003C6  slot 65535  RVA 0x0423A25C
    public void Apply(UnityEngine.Object unityObject);
    // 0x060003C7  slot 65535  RVA 0x0423A330
    private void ApplyValue(UnityEngine.Object unityObject);
    // 0x060003C8  slot 65535  RVA 0x0423A558
    private void ApplyListLength(UnityEngine.Object unityObject);
    // 0x060003C9  slot 65535  RVA 0x0423AF9C
    private void ApplyDictionaryModifications(UnityEngine.Object unityObject);
    // 0x060003CA  slot 65535  RVA 0x0423B5E4
    private static void ReplaceAllReferencesInGraph(object graph, object oldReference, object newReference, System.Collections.Generic.HashSet<object> processedReferences);
    // 0x060003CB  slot 65535  RVA 0x0423B440
    private static object GetInstanceFromPath(string path, object instance);
    // 0x060003CC  slot 65535  RVA 0x0423BB5C
    private static object GetInstanceOfStep(string step, object instance);
    // 0x060003CD  slot 65535  RVA 0x0423B524
    private static void SetInstanceToPath(string path, object instance, object value);
    // 0x060003CE  slot 65535  RVA 0x0423C930
    private static void SetInstanceToPath(string path, string[] steps, int index, object instance, object value, bool setParentInstance);
    // 0x060003CF  slot 65535  RVA 0x0423CA24
    private static bool TrySetInstanceOfStep(string step, object instance, object value, bool setParentInstance);
    // 0x060003D0  slot 65535  RVA 0x0423DA84
    public void .ctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x0200008A
  public sealed enum PrefabModificationType
  {
    // 0x04000185
    int value__;
    // 0x04000186
    Sirenix.Serialization.PrefabModificationType Value;
    // 0x04000187
    Sirenix.Serialization.PrefabModificationType ListLength;
    // 0x04000188
    Sirenix.Serialization.PrefabModificationType Dictionary;
  }
}

namespace Sirenix.Serialization
{
  // token 0x0200008B
  public class PreviouslySerializedAsAttribute : System.Attribute
  {
    // 0x04000189
    string <Name>k__BackingField;
    // 0x060003D5  slot 65535  RVA 0x0423DA8C
    public string get_Name();
    // 0x060003D6  slot 65535  RVA 0x0423DA94
    private void set_Name(string value);
    // 0x060003D7  slot 65535  RVA 0x0423DA9C
    public void .ctor(string name);
    // 0x1700003D
    public T Name { get; set; }
  }
}

  // token 0x0200008D
  private sealed struct SingleByteUnion
  {
    // 0x0400018D
    byte Byte0;
    // 0x0400018E
    byte Byte1;
    // 0x0400018F
    byte Byte2;
    // 0x04000190
    byte Byte3;
    // 0x04000191
    float Value;
  }

  // token 0x0200008E
  private sealed struct DoubleByteUnion
  {
    // 0x04000192
    byte Byte0;
    // 0x04000193
    byte Byte1;
    // 0x04000194
    byte Byte2;
    // 0x04000195
    byte Byte3;
    // 0x04000196
    byte Byte4;
    // 0x04000197
    byte Byte5;
    // 0x04000198
    byte Byte6;
    // 0x04000199
    byte Byte7;
    // 0x0400019A
    double Value;
  }

  // token 0x0200008F
  private sealed struct DecimalByteUnion
  {
    // 0x0400019B
    byte Byte0;
    // 0x0400019C
    byte Byte1;
    // 0x0400019D
    byte Byte2;
    // 0x0400019E
    byte Byte3;
    // 0x0400019F
    byte Byte4;
    // 0x040001A0
    byte Byte5;
    // 0x040001A1
    byte Byte6;
    // 0x040001A2
    byte Byte7;
    // 0x040001A3
    byte Byte8;
    // 0x040001A4
    byte Byte9;
    // 0x040001A5
    byte Byte10;
    // 0x040001A6
    byte Byte11;
    // 0x040001A7
    byte Byte12;
    // 0x040001A8
    byte Byte13;
    // 0x040001A9
    byte Byte14;
    // 0x040001AA
    byte Byte15;
    // 0x040001AB
    System.Decimal Value;
  }

  // token 0x02000090
  private sealed struct GuidByteUnion
  {
    // 0x040001AC
    byte Byte0;
    // 0x040001AD
    byte Byte1;
    // 0x040001AE
    byte Byte2;
    // 0x040001AF
    byte Byte3;
    // 0x040001B0
    byte Byte4;
    // 0x040001B1
    byte Byte5;
    // 0x040001B2
    byte Byte6;
    // 0x040001B3
    byte Byte7;
    // 0x040001B4
    byte Byte8;
    // 0x040001B5
    byte Byte9;
    // 0x040001B6
    byte Byte10;
    // 0x040001B7
    byte Byte11;
    // 0x040001B8
    byte Byte12;
    // 0x040001B9
    byte Byte13;
    // 0x040001BA
    byte Byte14;
    // 0x040001BB
    byte Byte15;
    // 0x040001BC
    System.Guid Value;
  }

namespace Sirenix.Serialization
{
  // token 0x0200008C
  public sealed interface ProperBitConverter
  {
    // 0x0400018A
    uint[] ByteToHexCharLookupLowerCase;
    // 0x0400018B
    uint[] ByteToHexCharLookupUpperCase;
    // 0x0400018C
    byte[] HexToByteLookup;
    // 0x060003D8  slot 65535  RVA 0x0423DAC8
    private static uint[] CreateByteToHexLookup(bool upperCase);
    // 0x060003D9  slot 65535  RVA 0x0423DCC0
    public static string BytesToHexString(byte[] bytes, bool lowerCaseHexChars);
    // 0x060003DA  slot 65535  RVA 0x0423DE24
    public static byte[] HexStringToBytes(string hex);
    // 0x060003DB  slot 65535  RVA 0x0423E854
    public static short ToInt16(byte[] buffer, int index);
    // 0x060003DC  slot 65535  RVA 0x0423E8A0
    public static ushort ToUInt16(byte[] buffer, int index);
    // 0x060003DD  slot 65535  RVA 0x0423E8EC
    public static int ToInt32(byte[] buffer, int index);
    // 0x060003DE  slot 65535  RVA 0x0423E960
    public static uint ToUInt32(byte[] buffer, int index);
    // 0x060003DF  slot 65535  RVA 0x0423E9D4
    public static long ToInt64(byte[] buffer, int index);
    // 0x060003E0  slot 65535  RVA 0x0423EA98
    public static ulong ToUInt64(byte[] buffer, int index);
    // 0x060003E1  slot 65535  RVA 0x0423EB5C
    public static float ToSingle(byte[] buffer, int index);
    // 0x060003E2  slot 65535  RVA 0x0423EC88
    public static double ToDouble(byte[] buffer, int index);
    // 0x060003E3  slot 65535  RVA 0x0423EE64
    public static System.Decimal ToDecimal(byte[] buffer, int index);
    // 0x060003E4  slot 65535  RVA 0x0423F17C
    public static System.Guid ToGuid(byte[] buffer, int index);
    // 0x060003E5  slot 65535  RVA 0x0423F428
    public static void GetBytes(byte[] buffer, int index, short value);
    // 0x060003E6  slot 65535  RVA 0x0423F510
    public static void GetBytes(byte[] buffer, int index, ushort value);
    // 0x060003E7  slot 65535  RVA 0x0423F5F8
    public static void GetBytes(byte[] buffer, int index, int value);
    // 0x060003E8  slot 65535  RVA 0x0423F750
    public static void GetBytes(byte[] buffer, int index, uint value);
    // 0x060003E9  slot 65535  RVA 0x0423F8A8
    public static void GetBytes(byte[] buffer, int index, long value);
    // 0x060003EA  slot 65535  RVA 0x0423FAE0
    public static void GetBytes(byte[] buffer, int index, ulong value);
    // 0x060003EB  slot 65535  RVA 0x0423FD18
    public static void GetBytes(byte[] buffer, int index, float value);
    // 0x060003EC  slot 65535  RVA 0x0423FE84
    public static void GetBytes(byte[] buffer, int index, double value);
    // 0x060003ED  slot 65535  RVA 0x042400D0
    public static void GetBytes(byte[] buffer, int index, System.Decimal value);
    // 0x060003EE  slot 65535  RVA 0x042404D4
    public static void GetBytes(byte[] buffer, int index, System.Guid value);
    // 0x060003EF  slot 65535  RVA 0x042407B8
    private static void .cctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000091
  public class RegisterFormatterAttribute : System.Attribute
  {
    // 0x040001BD
    System.Type <FormatterType>k__BackingField;
    // 0x040001BE
    System.Type <WeakFallback>k__BackingField;
    // 0x040001BF
    int <Priority>k__BackingField;
    // 0x060003F0  slot 65535  RVA 0x04241298
    public System.Type get_FormatterType();
    // 0x060003F1  slot 65535  RVA 0x042412A0
    private void set_FormatterType(System.Type value);
    // 0x060003F2  slot 65535  RVA 0x042412A8
    public System.Type get_WeakFallback();
    // 0x060003F3  slot 65535  RVA 0x042412B0
    private void set_WeakFallback(System.Type value);
    // 0x060003F4  slot 65535  RVA 0x042412B8
    public int get_Priority();
    // 0x060003F5  slot 65535  RVA 0x042412C0
    private void set_Priority(int value);
    // 0x060003F6  slot 65535  RVA 0x042412C8
    public void .ctor(System.Type formatterType, int priority);
    // 0x060003F7  slot 65535  RVA 0x04241304
    public void .ctor(System.Type formatterType, System.Type weakFallback, int priority);
    // 0x1700003E
    public T FormatterType { get; set; }
    // 0x1700003F
    public T WeakFallback { get; set; }
    // 0x17000040
    public T Priority { get; set; }
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000092
  public class RegisterFormatterLocatorAttribute : System.Attribute
  {
    // 0x040001C0
    System.Type <FormatterLocatorType>k__BackingField;
    // 0x040001C1
    int <Priority>k__BackingField;
    // 0x060003F8  slot 65535  RVA 0x04241344
    public System.Type get_FormatterLocatorType();
    // 0x060003F9  slot 65535  RVA 0x0424134C
    private void set_FormatterLocatorType(System.Type value);
    // 0x060003FA  slot 65535  RVA 0x04241354
    public int get_Priority();
    // 0x060003FB  slot 65535  RVA 0x0424135C
    private void set_Priority(int value);
    // 0x060003FC  slot 65535  RVA 0x04241364
    public void .ctor(System.Type formatterLocatorType, int priority);
    // 0x17000041
    public T FormatterLocatorType { get; set; }
    // 0x17000042
    public T Priority { get; set; }
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000093
  public class SerializationAbortException : System.Exception
  {
    // 0x060003FD  slot 65535  RVA 0x04241D8C
    public void .ctor(string message);
    // 0x060003FE  slot 65535  RVA 0x04241E00
    public void .ctor(string message, System.Exception innerException);
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000094
  public class SerializationConfig
  {
    // 0x040001C2
    object LOCK;
    // 0x040001C3
    Sirenix.Serialization.ISerializationPolicy serializationPolicy;
    // 0x040001C4
    Sirenix.Serialization.DebugContext debugContext;
    // 0x040001C5
    bool AllowDeserializeInvalidData;
    // 0x060003FF  slot 65535  RVA 0x04241E7C
    public void .ctor();
    // 0x06000400  slot 65535  RVA 0x04241FE0
    public Sirenix.Serialization.ISerializationPolicy get_SerializationPolicy();
    // 0x06000401  slot 65535  RVA 0x042424F4
    public void set_SerializationPolicy(Sirenix.Serialization.ISerializationPolicy value);
    // 0x06000402  slot 65535  RVA 0x04236698
    public Sirenix.Serialization.DebugContext get_DebugContext();
    // 0x06000403  slot 65535  RVA 0x042425C0
    public void set_DebugContext(Sirenix.Serialization.DebugContext value);
    // 0x06000404  slot 65535  RVA 0x04241EE8
    public void ResetToDefault();
    // 0x17000043
    public T SerializationPolicy { get; set; }
    // 0x17000044
    public T DebugContext { get; set; }
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000095
  public sealed class DebugContext
  {
    // 0x040001C6
    object LOCK;
    // 0x040001C7
    Sirenix.Serialization.ILogger logger;
    // 0x040001C8
    Sirenix.Serialization.LoggingPolicy loggingPolicy;
    // 0x040001C9
    Sirenix.Serialization.ErrorHandlingPolicy errorHandlingPolicy;
    // 0x06000405  slot 65535  RVA 0x03874264
    public Sirenix.Serialization.ILogger get_Logger();
    // 0x06000406  slot 65535  RVA 0x038743AC
    public void set_Logger(Sirenix.Serialization.ILogger value);
    // 0x06000407  slot 65535  RVA 0x03874478
    public Sirenix.Serialization.LoggingPolicy get_LoggingPolicy();
    // 0x06000408  slot 65535  RVA 0x0387449C
    public void set_LoggingPolicy(Sirenix.Serialization.LoggingPolicy value);
    // 0x06000409  slot 65535  RVA 0x038744C4
    public Sirenix.Serialization.ErrorHandlingPolicy get_ErrorHandlingPolicy();
    // 0x0600040A  slot 65535  RVA 0x038744E8
    public void set_ErrorHandlingPolicy(Sirenix.Serialization.ErrorHandlingPolicy value);
    // 0x0600040B  slot 65535  RVA 0x038718EC
    public void LogWarning(string message);
    // 0x0600040C  slot 65535  RVA 0x03874510
    public void LogError(string message);
    // 0x0600040D  slot 65535  RVA 0x03874688
    public void LogException(System.Exception exception);
    // 0x0600040E  slot 65535  RVA 0x038748A8
    public void ResetToDefault();
    // 0x0600040F  slot 65535  RVA 0x0387497C
    public void .ctor();
    // 0x17000045
    public T Logger { get; set; }
    // 0x17000046
    public T LoggingPolicy { get; set; }
    // 0x17000047
    public T ErrorHandlingPolicy { get; set; }
  }
}

namespace Sirenix.Serialization
{
  // token 0x02000096
  public sealed class SerializationContext
  {
    // 0x040001CA
    Sirenix.Serialization.SerializationConfig config;
    // 0x040001CB
    System.Collections.Generic.Dictionary<object, int> internalReferenceIdMap;
    // 0x040001CC
    System.Runtime.Serialization.StreamingContext streamingContext;
    // 0x040001CD
    System.Runtime.Serialization.IFormatterConverter formatterConverter;
    // 0x040001CE
    Sirenix.Serialization.TwoWaySerializationBinder binder;
    // 0x040001CF
    Sirenix.Serialization.IExternalIndexReferenceResolver <IndexReferenceResolver>k__BackingField;
    // 0x040001D0
    Sirenix.Serialization.IExternalStringReferenceResolver <StringReferenceResolver>k__BackingField;
    // 0x040001D1
    Sirenix.Serialization.IExternalGuidReferenceResolver <GuidReferenceResolver>k__BackingField;
    // 0x06000410  slot 65535  RVA 0x0424268C
    public void .ctor();
    // 0x06000411  slot 65535  RVA 0x04242824
    public void .ctor(System.Runtime.Serialization.StreamingContext context);
    // 0x06000412  slot 65535  RVA 0x0424289C
    public void .ctor(System.Runtime.Serialization.FormatterConverter formatterConverter);
    // 0x06000413  slot 65535  RVA 0x042426F4
    public void .ctor(System.Runtime.Serialization.StreamingContext context, System.Runtime.Serialization.FormatterConverter formatterConverter);
    // 0x06000414  slot 65535  RVA 0x0424291C
    public Sirenix.Serialization.TwoWaySerializationBinder get_Binder();
    // 0x06000415  slot 65535  RVA 0x04242990
    public void set_Binder(Sirenix.Serialization.TwoWaySerializationBinder value);
    // 0x06000416  slot 65535  RVA 0x04242998
    public System.Runtime.Serialization.StreamingContext get_StreamingContext();
    // 0x06000417  slot 65535  RVA 0x042429A4
    public System.Runtime.Serialization.IFormatterConverter get_FormatterConverter();
    // 0x06000418  slot 65535  RVA 0x042429AC
    public Sirenix.Serialization.IExternalIndexReferenceResolver get_IndexReferenceResolver();
    // 0x06000419  slot 65535  RVA 0x042429B4
    public void set_IndexReferenceResolver(Sirenix.Serialization.IExternalIndexReferenceResolver value);
    // 0x0600041A  slot 65535  RVA 0x042429BC
    public Sirenix.Serialization.IExternalStringReferenceResolver get_StringReferenceResolver();
    // 0x0600041B  slot 65535  RVA 0x042429C4
    public void set_StringReferenceResolver(Sirenix.Serialization.IExternalStringReferenceResolver value);
    // 0x0600041C  slot 65535  RVA 0x042429CC
    public Sirenix.Serialization.IExternalGuidReferenceResolver get_GuidReferenceResolver();
    // 0x0600041D  slot 65535  RVA 0x042429D4
    public void set_GuidReferenceResolver(Sirenix.Serialization.IExternalGuidReferenceResolver value);
    // 0x0600041E  slot 65535  RVA 0x042429DC
    public Sirenix.Serialization.SerializationConfig get_Config();
    // 0x0600041F  slot 65535  RVA 0x04242A40
    public void set_Config(Sirenix.Serialization.SerializationConfig value);
    // 0x06000420  slot 65535  RVA 0x04242A48
    public bool TryGetInternalReferenceId(object reference, int id);
    // 0x06000421  slot 65535  RVA 0x04242AB4
    public bool TryRegisterInternalReference(object reference, int id);
    // 0x06000422  slot 65535  RVA 0x04242B88
    public bool TryRegisterExternalReference(object obj, int index);
    // 0x06000423  slot 65535  RVA 0x04242C68
    public bool TryRegisterExternalReference(object obj, System.Guid guid);
    // 0x06000424  slot 65535  RVA 0x04242DE8
    public bool TryRegisterExternalReference(object obj, string id);
    // 0x06000425  slot 65535  RVA 0x04242F2C
    public void ResetInternalReferences();
    // 0x06000426  slot 65535  RVA 0x042428AC
    public void ResetToDefault();
    // 0x06000427  slot 4  RVA 0x04242F80
    private virtual sealed void Sirenix.Serialization.Utilities.ICacheNotificationReceiver.OnFreed();
    // 0x06000428  slot 5  RVA 0x04242F84
    private virtual sealed void Sirenix.Serialization.Utilities.ICacheNotificationReceiver.OnClaimed();
    // 0x17000048
    public T Binder { get; set; }
    // 0x17000049
    public T StreamingContext { get; set; }
    // 0x1700004A
    public T FormatterConverter { get; set; }
    // 0x1700004B
    public T IndexReferenceResolver { get; set; }
    // 0x1700004C
    public T StringReferenceResolver { get; set; }
    // 0x1700004D
    public TProcessor GuidReferenceResolver { get; set; }
    // 0x1700004E
    public FieldType Config { get; set; }
  }
}

  // token 0x02000098
  private sealed class <>c
  {
    // 0x040001D6
    <>c <>9;
    // 0x040001D7
    System.Func<System.Reflection.MemberInfo, bool> <>9__6_0;
    // 0x040001D8
    System.Func<System.Reflection.MemberInfo, bool> <>9__10_0;
    // 0x0600042E  slot 65535  RVA 0x04DF793C
    private static void .cctor();
    // 0x0600042F  slot 65535  RVA 0x04DF799C
    public void .ctor();
    // 0x06000430  slot 65535  RVA 0x04DF79A4
    internal bool <get_Everything>b__6_0(System.Reflection.MemberInfo member);
    // 0x06000431  slot 65535  RVA 0x04DF7A78
    internal bool <get_Strict>b__10_0(System.Reflection.MemberInfo member);
  }

  // token 0x02000099
  private sealed class <>c__DisplayClass8_0
  {
    // 0x040001D9
    System.Type tupleInterface;
    // 0x06000432  slot 65535  RVA 0x04DF7D24
    public void .ctor();
    // 0x06000433  slot 65535  RVA 0x04DF7D2C
    internal bool <get_Unity>b__0(System.Reflection.MemberInfo member);
  }

namespace Sirenix.Serialization
{
  // token 0x02000097
  public sealed interface SerializationPolicies
  {
    // 0x040001D2
    object LOCK;
    // 0x040001D3
    Sirenix.Serialization.ISerializationPolicy everythingPolicy;
    // 0x040001D4
    Sirenix.Serialization.ISerializationPolicy unityPolicy;
    // 0x040001D5
    Sirenix.Serialization.ISerializationPolicy strictPolicy;
    // 0x06000429  slot 65535  RVA 0x042492C4
    public static bool TryGetByID(string name, Sirenix.Serialization.ISerializationPolicy policy);
    // 0x0600042A  slot 65535  RVA 0x04237788
    public static Sirenix.Serialization.ISerializationPolicy get_Everything();
    // 0x0600042B  slot 65535  RVA 0x04242124
    public static Sirenix.Serialization.ISerializationPolicy get_Unity();
    // 0x0600042C  slot 65535  RVA 0x04249410
    public static Sirenix.Serialization.ISerializationPolicy get_Strict();
    // 0x0600042D  slot 65535  RVA 0x042496E8
    private static void .cctor();
    // 0x1700004F
    public T Everything { get; set; }
    // 0x17000050
    public T Unity { get; set; }
    // 0x17000051
    public T Strict { get; set; }
  }
}

namespace Sirenix.Serialization
{
  // token 0x0200009A
  public sealed interface SerializationUtility
  {
    // 0x06000434  slot 65535  RVA 0x0424975C
    public static Sirenix.Serialization.IDataWriter CreateWriter(System.IO.Stream stream, Sirenix.Serialization.SerializationContext context, Sirenix.Serialization.DataFormat format);
    // 0x06000435  slot 65535  RVA 0x0424997C
    public static Sirenix.Serialization.IDataReader CreateReader(System.IO.Stream stream, Sirenix.Serialization.DeserializationContext context, Sirenix.Serialization.DataFormat format);
    // 0x06000436  slot 65535  RVA 0x04249B98
    private static Sirenix.Serialization.IDataWriter GetCachedWriter(System.IDisposable cache, Sirenix.Serialization.DataFormat format, System.IO.Stream stream, Sirenix.Serialization.SerializationContext context);
    // 0x06000437  slot 65535  RVA 0x04249E04
    private static Sirenix.Serialization.IDataReader GetCachedReader(System.IDisposable cache, Sirenix.Serialization.DataFormat format, System.IO.Stream stream, Sirenix.Serialization.DeserializationContext context);
    // 0x06000438  slot 65535  RVA 0x0424A070
    public static void SerializeValueWeak(object value, Sirenix.Serialization.IDataWriter writer);
    // 0x06000439  slot 65535  RVA 0x0424A25C
    public static void SerializeValueWeak(object value, Sirenix.Serialization.IDataWriter writer, System.Collections.Generic.List<UnityEngine.Object> unityObjects);
    // 0x0600043A  slot 65535  no body
    public static void SerializeValue(T value, Sirenix.Serialization.IDataWriter writer);
    // 0x0600043B  slot 65535  no body
    public static void SerializeValue(T value, Sirenix.Serialization.IDataWriter writer, System.Collections.Generic.List<UnityEngine.Object> unityObjects);
    // 0x0600043C  slot 65535  RVA 0x0424A550
    public static void SerializeValueWeak(object value, System.IO.Stream stream, Sirenix.Serialization.DataFormat format, Sirenix.Serialization.SerializationContext context);
    // 0x0600043D  slot 65535  RVA 0x0424A8A0
    public static void SerializeValueWeak(object value, System.IO.Stream stream, Sirenix.Serialization.DataFormat format, System.Collections.Generic.List<UnityEngine.Object> unityObjects, Sirenix.Serialization.SerializationContext context);
    // 0x0600043E  slot 65535  no body
    public static void SerializeValue(T value, System.IO.Stream stream, Sirenix.Serialization.DataFormat format, Sirenix.Serialization.SerializationContext context);
    // 0x0600043F  slot 65535  no body
    public static void SerializeValue(T value, System.IO.Stream stream, Sirenix.Serialization.DataFormat format, System.Collections.Generic.List<UnityEngine.Object> unityObjects, Sirenix.Serialization.SerializationContext context);
    // 0x06000440  slot 65535  RVA 0x0424ABFC
    public static byte[] SerializeValueWeak(object value, Sirenix.Serialization.DataFormat format, Sirenix.Serialization.SerializationContext context);
    // 0x06000441  slot 65535  RVA 0x0424ADDC
    public static byte[] SerializeValueWeak(object value, Sirenix.Serialization.DataFormat format, System.Collections.Generic.List<UnityEngine.Object> unityObjects);
    // 0x06000442  slot 65535  no body
    public static byte[] SerializeValue(T value, Sirenix.Serialization.DataFormat format, Sirenix.Serialization.SerializationContext context);
    // 0x06000443  slot 65535  no body
    public static byte[] SerializeValue(T value, Sirenix.Serialization.DataFormat format, System.Collections.Generic.List<UnityEngine.Object> unityObjects, Sirenix.Serialization.SerializationContext context);
    // 0x06000444  slot 65535  RVA 0x0424AFC0
    public static object DeserializeValueWeak(Sirenix.Serialization.IDataReader reader);
    // 0x06000445  slot 65535  RVA 0x0424B0F4
    public static object DeserializeValueWeak(Sirenix.Serialization.IDataReader reader, System.Collections.Generic.List<UnityEngine.Object> referencedUnityObjects);
    // 0x06000446  slot 65535  no body
    public static T DeserializeValue(Sirenix.Serialization.IDataReader reader);
    // 0x06000447  slot 65535  no body
    public static T DeserializeValue(Sirenix.Serialization.IDataReader reader, System.Collections.Generic.List<UnityEngine.Object> referencedUnityObjects);
    // 0x06000448  slot 65535  RVA 0x0424B3E0
    public static object DeserializeValueWeak(System.IO.Stream stream, Sirenix.Serialization.DataFormat format, Sirenix.Serialization.DeserializationContext context);
    // 0x06000449  slot 65535  RVA 0x0424B730
    public static object DeserializeValueWeak(System.IO.Stream stream, Sirenix.Serialization.DataFormat format, System.Collections.Generic.List<UnityEngine.Object> referencedUnityObjects, Sirenix.Serialization.DeserializationContext context);
    // 0x0600044A  slot 65535  no body
    public static T DeserializeValue(System.IO.Stream stream, Sirenix.Serialization.DataFormat format, Sirenix.Serialization.DeserializationContext context);
    // 0x0600044B  slot 65535  no body
    public static T DeserializeValue(System.IO.Stream stream, Sirenix.Serialization.DataFormat format, System.Collections.Generic.List<UnityEngine.Object> referencedUnityObjects, Sirenix.Serialization.DeserializationContext context);
    // 0x0600044C  slot 65535  RVA 0x0424BA94
    public static object DeserializeValueWeak(byte[] bytes, Sirenix.Serialization.DataFormat format, Sirenix.Serialization.DeserializationContext context);
    // 0x0600044D  slot 65535  RVA 0x0424BC34
    public static object DeserializeValueWeak(byte[] bytes, Sirenix.Serialization.DataFormat format, System.Collections.Generic.List<UnityEngine.Object> referencedUnityObjects);
    // 0x0600044E  slot 65535  no body
    public static T DeserializeValue(byte[] bytes, Sirenix.Serialization.DataFormat format, Sirenix.Serialization.DeserializationContext context);
    // 0x0600044F  slot 65535  no body
    public static T DeserializeValue(byte[] bytes, Sirenix.Serialization.DataFormat format, System.Collections.Generic.List<UnityEngine.Object> referencedUnityObjects, Sirenix.Serialization.DeserializationContext context);
    // 0x06000450  slot 65535  RVA 0x0424BDD8
    public static object CreateCopy(object obj);
  }
}

namespace Sirenix.Serialization
{
  // token 0x0200009B
  public interface TwoWaySerializationBinder
  {
    // 0x040001DA
    Sirenix.Serialization.TwoWaySerializationBinder Default;
    // 0x06000451  slot 4  no body
    public virtual string BindToName(System.Type type, Sirenix.Serialization.DebugContext debugContext);
    // 0x06000452  slot 5  no body
    public virtual System.Type BindToType(string typeName, Sirenix.Serialization.DebugContext debugContext);
    // 0x06000453  slot 6  no body
    public virtual bool ContainsType(string typeName);
    // 0x06000454  slot 65535  RVA 0x03BC19D0
    protected void .ctor();
    // 0x06000455  slot 65535  RVA 0x03BC19D8
    private static void .cctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x0200009C
  public sealed class AnySerializer : Sirenix.Serialization.Serializer
  {
    // 0x040001DB
    Sirenix.Serialization.ISerializationPolicy UnityPolicy;
    // 0x040001DC
    Sirenix.Serialization.ISerializationPolicy StrictPolicy;
    // 0x040001DD
    Sirenix.Serialization.ISerializationPolicy EverythingPolicy;
    // 0x040001DE
    System.Type SerializedType;
    // 0x040001DF
    bool IsEnum;
    // 0x040001E0
    bool IsValueType;
    // 0x040001E1
    bool MayBeBoxedValueType;
    // 0x040001E2
    bool IsAbstract;
    // 0x040001E3
    bool IsNullable;
    // 0x040001E4
    bool AllowDeserializeInvalidData;
    // 0x040001E5
    Sirenix.Serialization.IFormatter UnityPolicyFormatter;
    // 0x040001E6
    Sirenix.Serialization.IFormatter StrictPolicyFormatter;
    // 0x040001E7
    Sirenix.Serialization.IFormatter EverythingPolicyFormatter;
    // 0x040001E8
    System.Collections.Generic.Dictionary<Sirenix.Serialization.ISerializationPolicy, Sirenix.Serialization.IFormatter> FormattersByPolicy;
    // 0x040001E9
    object FormattersByPolicy_LOCK;
    // 0x06000456  slot 65535  RVA 0x04863EC4
    public void .ctor(System.Type serializedType);
    // 0x06000457  slot 4  RVA 0x0486429C
    public virtual object ReadValueWeak(Sirenix.Serialization.IDataReader reader);
    // 0x06000458  slot 5  RVA 0x04868244
    public virtual void WriteValueWeak(string name, object value, Sirenix.Serialization.IDataWriter writer);
    // 0x06000459  slot 65535  RVA 0x04867F44
    private Sirenix.Serialization.IFormatter GetBaseFormatter(Sirenix.Serialization.ISerializationPolicy serializationPolicy);
    // 0x0600045A  slot 65535  RVA 0x048691A4
    private static void .cctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x0200009D
  public sealed class BooleanSerializer : Sirenix.Serialization.Serializer<bool>
  {
    // 0x0600045B  slot 6  RVA 0x0387131C
    public virtual bool ReadValue(Sirenix.Serialization.IDataReader reader);
    // 0x0600045C  slot 7  RVA 0x03871A64
    public virtual void WriteValue(string name, bool value, Sirenix.Serialization.IDataWriter writer);
    // 0x0600045D  slot 65535  RVA 0x03871B28
    public void .ctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x0200009E
  public sealed class ByteSerializer : Sirenix.Serialization.Serializer<byte>
  {
    // 0x0600045E  slot 6  RVA 0x03871E1C
    public virtual byte ReadValue(Sirenix.Serialization.IDataReader reader);
    // 0x0600045F  slot 7  RVA 0x0387237C
    public virtual void WriteValue(string name, byte value, Sirenix.Serialization.IDataWriter writer);
    // 0x06000460  slot 65535  RVA 0x03872440
    public void .ctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x0200009F
  public sealed class CharSerializer : Sirenix.Serialization.Serializer<char>
  {
    // 0x06000461  slot 6  RVA 0x03872978
    public virtual char ReadValue(Sirenix.Serialization.IDataReader reader);
    // 0x06000462  slot 7  RVA 0x03872ED8
    public virtual void WriteValue(string name, char value, Sirenix.Serialization.IDataWriter writer);
    // 0x06000463  slot 65535  RVA 0x03872F9C
    public void .ctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000A0
  public class ComplexTypeSerializer`1 : Sirenix.Serialization.Serializer<T>
  {
    // 0x040001EA
    bool ComplexTypeMayBeBoxedValueType;
    // 0x040001EB
    bool ComplexTypeIsAbstract;
    // 0x040001EC
    bool ComplexTypeIsNullable;
    // 0x040001ED
    bool ComplexTypeIsValueType;
    // 0x040001EE
    System.Type TypeOf_T;
    // 0x040001EF
    bool AllowDeserializeInvalidDataForT;
    // 0x040001F0
    System.Collections.Generic.Dictionary<Sirenix.Serialization.ISerializationPolicy, Sirenix.Serialization.IFormatter<T>> FormattersByPolicy;
    // 0x040001F1
    object FormattersByPolicy_LOCK;
    // 0x040001F2
    Sirenix.Serialization.ISerializationPolicy UnityPolicy;
    // 0x040001F3
    Sirenix.Serialization.ISerializationPolicy StrictPolicy;
    // 0x040001F4
    Sirenix.Serialization.ISerializationPolicy EverythingPolicy;
    // 0x040001F5
    Sirenix.Serialization.IFormatter<T> UnityPolicyFormatter;
    // 0x040001F6
    Sirenix.Serialization.IFormatter<T> StrictPolicyFormatter;
    // 0x040001F7
    Sirenix.Serialization.IFormatter<T> EverythingPolicyFormatter;
    // 0x06000464  slot 6  no body
    public virtual T ReadValue(Sirenix.Serialization.IDataReader reader);
    // 0x06000465  slot 65535  no body
    private static Sirenix.Serialization.IFormatter<T> GetBaseFormatter(Sirenix.Serialization.ISerializationPolicy serializationPolicy);
    // 0x06000466  slot 7  no body
    public virtual void WriteValue(string name, T value, Sirenix.Serialization.IDataWriter writer);
    // 0x06000467  slot 65535  no body
    public void .ctor();
    // 0x06000468  slot 65535  no body
    private static void .cctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000A1
  public sealed class DecimalSerializer : Sirenix.Serialization.Serializer<System.Decimal>
  {
    // 0x06000469  slot 6  RVA 0x038749E0
    public virtual System.Decimal ReadValue(Sirenix.Serialization.IDataReader reader);
    // 0x0600046A  slot 7  RVA 0x03874FAC
    public virtual void WriteValue(string name, System.Decimal value, Sirenix.Serialization.IDataWriter writer);
    // 0x0600046B  slot 65535  RVA 0x03875080
    public void .ctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000A2
  public sealed class DoubleSerializer : Sirenix.Serialization.Serializer<double>
  {
    // 0x0600046C  slot 6  RVA 0x0387DB50
    public virtual double ReadValue(Sirenix.Serialization.IDataReader reader);
    // 0x0600046D  slot 7  RVA 0x0387E158
    public virtual void WriteValue(string name, double value, Sirenix.Serialization.IDataWriter writer);
    // 0x0600046E  slot 65535  RVA 0x0387E224
    public void .ctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000A3
  public sealed class EnumSerializer`1 : Sirenix.Serialization.Serializer<T>
  {
    // 0x0600046F  slot 65535  no body
    private static void .cctor();
    // 0x06000470  slot 6  no body
    public virtual T ReadValue(Sirenix.Serialization.IDataReader reader);
    // 0x06000471  slot 7  no body
    public virtual void WriteValue(string name, T value, Sirenix.Serialization.IDataWriter writer);
    // 0x06000472  slot 65535  no body
    public void .ctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000A4
  public sealed class GuidSerializer : Sirenix.Serialization.Serializer<System.Guid>
  {
    // 0x06000473  slot 6  RVA 0x03887480
    public virtual System.Guid ReadValue(Sirenix.Serialization.IDataReader reader);
    // 0x06000474  slot 7  RVA 0x038879E4
    public virtual void WriteValue(string name, System.Guid value, Sirenix.Serialization.IDataWriter writer);
    // 0x06000475  slot 65535  RVA 0x03887AB8
    public void .ctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000A5
  public sealed class Int16Serializer : Sirenix.Serialization.Serializer<short>
  {
    // 0x06000476  slot 6  RVA 0x03888B0C
    public virtual short ReadValue(Sirenix.Serialization.IDataReader reader);
    // 0x06000477  slot 7  RVA 0x0388906C
    public virtual void WriteValue(string name, short value, Sirenix.Serialization.IDataWriter writer);
    // 0x06000478  slot 65535  RVA 0x03889130
    public void .ctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000A6
  public sealed class Int32Serializer : Sirenix.Serialization.Serializer<int>
  {
    // 0x06000479  slot 6  RVA 0x0388917C
    public virtual int ReadValue(Sirenix.Serialization.IDataReader reader);
    // 0x0600047A  slot 7  RVA 0x038896DC
    public virtual void WriteValue(string name, int value, Sirenix.Serialization.IDataWriter writer);
    // 0x0600047B  slot 65535  RVA 0x038897A0
    public void .ctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000A7
  public sealed class Int64Serializer : Sirenix.Serialization.Serializer<long>
  {
    // 0x0600047C  slot 6  RVA 0x038897EC
    public virtual long ReadValue(Sirenix.Serialization.IDataReader reader);
    // 0x0600047D  slot 7  RVA 0x03889D4C
    public virtual void WriteValue(string name, long value, Sirenix.Serialization.IDataWriter writer);
    // 0x0600047E  slot 65535  RVA 0x03889E10
    public void .ctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000A8
  public sealed class IntPtrSerializer : Sirenix.Serialization.Serializer<System.IntPtr>
  {
    // 0x0600047F  slot 6  RVA 0x03889E5C
    public virtual System.IntPtr ReadValue(Sirenix.Serialization.IDataReader reader);
    // 0x06000480  slot 7  RVA 0x0388A3D0
    public virtual void WriteValue(string name, System.IntPtr value, Sirenix.Serialization.IDataWriter writer);
    // 0x06000481  slot 65535  RVA 0x0388A4A4
    public void .ctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000A9
  public sealed class SByteSerializer : Sirenix.Serialization.Serializer<sbyte>
  {
    // 0x06000482  slot 6  RVA 0x042413A0
    public virtual sbyte ReadValue(Sirenix.Serialization.IDataReader reader);
    // 0x06000483  slot 7  RVA 0x04241908
    public virtual void WriteValue(string name, sbyte value, Sirenix.Serialization.IDataWriter writer);
    // 0x06000484  slot 65535  RVA 0x042419CC
    public void .ctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000AA
  public interface Serializer
  {
    // 0x040001F8
    System.Collections.Generic.Dictionary<System.Type, System.Type> PrimitiveReaderWriterTypes;
    // 0x040001F9
    object LOCK;
    // 0x040001FA
    System.Collections.Generic.Dictionary<System.Type, Sirenix.Serialization.Serializer> Weak_ReaderWriterCache;
    // 0x040001FB
    System.Collections.Generic.Dictionary<System.Type, Sirenix.Serialization.Serializer> Strong_ReaderWriterCache;
    // 0x06000485  slot 65535  RVA 0x0424CBD0
    protected static void FireOnSerializedType(System.Type type);
    // 0x06000486  slot 65535  RVA 0x0424A178
    public static Sirenix.Serialization.Serializer GetForValue(object value);
    // 0x06000487  slot 65535  no body
    public static Sirenix.Serialization.Serializer<T> Get();
    // 0x06000488  slot 65535  RVA 0x0424B090
    public static Sirenix.Serialization.Serializer Get(System.Type type);
    // 0x06000489  slot 65535  RVA 0x0424CBD4
    private static Sirenix.Serialization.Serializer Get(System.Type type, bool allowWeakFallback);
    // 0x0600048A  slot 4  no body
    public virtual object ReadValueWeak(Sirenix.Serialization.IDataReader reader);
    // 0x0600048B  slot 65535  RVA 0x0424A244
    public void WriteValueWeak(object value, Sirenix.Serialization.IDataWriter writer);
    // 0x0600048C  slot 5  no body
    public virtual void WriteValueWeak(string name, object value, Sirenix.Serialization.IDataWriter writer);
    // 0x0600048D  slot 65535  RVA 0x0424CE40
    private static Sirenix.Serialization.Serializer Create(System.Type type, bool allowWeakfallback);
    // 0x0600048E  slot 65535  RVA 0x0424D520
    private static void LogAOTError(System.Type type, System.ExecutionEngineException ex);
    // 0x0600048F  slot 65535  RVA 0x0424D790
    protected void .ctor();
    // 0x06000490  slot 65535  RVA 0x0424D798
    private static void .cctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000AB
  public interface Serializer`1 : Sirenix.Serialization.Serializer
  {
    // 0x06000491  slot 4  no body
    public virtual object ReadValueWeak(Sirenix.Serialization.IDataReader reader);
    // 0x06000492  slot 5  no body
    public virtual void WriteValueWeak(string name, object value, Sirenix.Serialization.IDataWriter writer);
    // 0x06000493  slot 6  no body
    public virtual T ReadValue(Sirenix.Serialization.IDataReader reader);
    // 0x06000494  slot 65535  no body
    public void WriteValue(T value, Sirenix.Serialization.IDataWriter writer);
    // 0x06000495  slot 7  no body
    public virtual void WriteValue(string name, T value, Sirenix.Serialization.IDataWriter writer);
    // 0x06000496  slot 65535  no body
    protected static void FireOnSerializedType();
    // 0x06000497  slot 65535  no body
    protected void .ctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000AC
  public sealed class SingleSerializer : Sirenix.Serialization.Serializer<float>
  {
    // 0x06000498  slot 6  RVA 0x0424DF80
    public virtual float ReadValue(Sirenix.Serialization.IDataReader reader);
    // 0x06000499  slot 7  RVA 0x0424E590
    public virtual void WriteValue(string name, float value, Sirenix.Serialization.IDataWriter writer);
    // 0x0600049A  slot 65535  RVA 0x0424E65C
    public void .ctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000AD
  public sealed class StringSerializer : Sirenix.Serialization.Serializer<string>
  {
    // 0x0600049B  slot 6  RVA 0x03BC0E44
    public virtual string ReadValue(Sirenix.Serialization.IDataReader reader);
    // 0x0600049C  slot 7  RVA 0x03BC15CC
    public virtual void WriteValue(string name, string value, Sirenix.Serialization.IDataWriter writer);
    // 0x0600049D  slot 65535  RVA 0x03BC16FC
    public void .ctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000AE
  public sealed class UInt16Serializer : Sirenix.Serialization.Serializer<ushort>
  {
    // 0x0600049E  slot 6  RVA 0x03BCCA54
    public virtual ushort ReadValue(Sirenix.Serialization.IDataReader reader);
    // 0x0600049F  slot 7  RVA 0x03BCCFC4
    public virtual void WriteValue(string name, ushort value, Sirenix.Serialization.IDataWriter writer);
    // 0x060004A0  slot 65535  RVA 0x03BCD088
    public void .ctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000AF
  public sealed class UInt32Serializer : Sirenix.Serialization.Serializer<uint>
  {
    // 0x060004A1  slot 6  RVA 0x03BCD0D4
    public virtual uint ReadValue(Sirenix.Serialization.IDataReader reader);
    // 0x060004A2  slot 7  RVA 0x03BCD644
    public virtual void WriteValue(string name, uint value, Sirenix.Serialization.IDataWriter writer);
    // 0x060004A3  slot 65535  RVA 0x03BCD708
    public void .ctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000B0
  public sealed class UInt64Serializer : Sirenix.Serialization.Serializer<ulong>
  {
    // 0x060004A4  slot 6  RVA 0x03BCD754
    public virtual ulong ReadValue(Sirenix.Serialization.IDataReader reader);
    // 0x060004A5  slot 7  RVA 0x03BCDCC4
    public virtual void WriteValue(string name, ulong value, Sirenix.Serialization.IDataWriter writer);
    // 0x060004A6  slot 65535  RVA 0x03BCDD88
    public void .ctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000B1
  public sealed class UIntPtrSerializer : Sirenix.Serialization.Serializer<System.UIntPtr>
  {
    // 0x060004A7  slot 6  RVA 0x03BCDDD4
    public virtual System.UIntPtr ReadValue(Sirenix.Serialization.IDataReader reader);
    // 0x060004A8  slot 7  RVA 0x03BCE358
    public virtual void WriteValue(string name, System.UIntPtr value, Sirenix.Serialization.IDataWriter writer);
    // 0x060004A9  slot 65535  RVA 0x03BCE458
    public void .ctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000B2
  public interface BaseDictionaryKeyPathProvider`1
  {
    // 0x060004AA  slot 12  no body
    public virtual string get_ProviderID();
    // 0x060004AB  slot 13  no body
    public virtual T GetKeyFromPathString(string pathStr);
    // 0x060004AC  slot 14  no body
    public virtual string GetPathStringFromKey(T key);
    // 0x060004AD  slot 15  no body
    public virtual int Compare(T x, T y);
    // 0x060004AE  slot 10  no body
    private virtual sealed int Sirenix.Serialization.IDictionaryKeyPathProvider.Compare(object x, object y);
    // 0x060004AF  slot 9  no body
    private virtual sealed object Sirenix.Serialization.IDictionaryKeyPathProvider.GetKeyFromPathString(string pathStr);
    // 0x060004B0  slot 8  no body
    private virtual sealed string Sirenix.Serialization.IDictionaryKeyPathProvider.GetPathStringFromKey(object key);
    // 0x060004B1  slot 65535  no body
    protected void .ctor();
    // 0x17000052
    public T ProviderID { get; set; }
  }
}

  // token 0x020000B4
  private class UnityObjectKeyComparer`1
  {
    // 0x060004BA  slot 4  no body
    public virtual sealed int Compare(T x, T y);
    // 0x060004BB  slot 65535  no body
    public void .ctor();
  }

  // token 0x020000B5
  private class FallbackKeyComparer`1
  {
    // 0x060004BC  slot 4  no body
    public virtual sealed int Compare(T x, T y);
    // 0x060004BD  slot 65535  no body
    public void .ctor();
  }

  // token 0x020000B6
  public class KeyComparer`1
  {
    // 0x04000205
    KeyComparer<T> Default;
    // 0x04000206
    System.Collections.Generic.IComparer<T> actualComparer;
    // 0x060004BE  slot 65535  no body
    public void .ctor();
    // 0x060004BF  slot 4  no body
    public virtual sealed int Compare(T x, T y);
    // 0x060004C0  slot 65535  no body
    private static void .cctor();
  }

  // token 0x020000B7
  private sealed class <>c
  {
    // 0x04000207
    <>c <>9;
    // 0x060004C1  slot 65535  RVA 0x04DF5F44
    private static void .cctor();
    // 0x060004C2  slot 65535  RVA 0x04DF5FA4
    public void .ctor();
    // 0x060004C3  slot 65535  RVA 0x04DF5FAC
    internal System.Collections.Generic.IEnumerable<<System.Reflection.Assembly, Sirenix.Serialization.RegisterDictionaryKeyPathProviderAttribute>> <.cctor>b__12_0(System.Reflection.Assembly ass);
    // 0x060004C4  slot 65535  RVA 0x04DF6138
    internal bool <.cctor>b__12_1(<System.Reflection.Assembly, Sirenix.Serialization.RegisterDictionaryKeyPathProviderAttribute> n);
  }

  // token 0x020000B8
  private sealed class <>c__DisplayClass12_0
  {
    // 0x04000208
    System.Reflection.Assembly ass;
    // 0x060004C5  slot 65535  RVA 0x04DF6130
    public void .ctor();
    // 0x060004C6  slot 65535  RVA 0x04DF61C0
    internal <System.Reflection.Assembly, Sirenix.Serialization.RegisterDictionaryKeyPathProviderAttribute> <.cctor>b__2(object attr);
  }

  // token 0x020000B9
  private sealed class <GetPersistentPathKeyTypes>d__14
  {
    // 0x04000209
    int <>1__state;
    // 0x0400020A
    System.Type <>2__current;
    // 0x0400020B
    int <>l__initialThreadId;
    // 0x0400020C
    Enumerator<System.Type> <>7__wrap1;
    // 0x0400020D
    Enumerator<System.Type, Sirenix.Serialization.IDictionaryKeyPathProvider> <>7__wrap2;
    // 0x060004C7  slot 65535  RVA 0x04DF627C
    public void .ctor(int <>1__state);
    // 0x060004C8  slot 7  RVA 0x04DF62B4
    private virtual sealed void System.IDisposable.Dispose();
    // 0x060004C9  slot 8  RVA 0x04DF63EC
    private virtual sealed bool MoveNext();
    // 0x060004CA  slot 65535  RVA 0x04DF6344
    private void <>m__Finally1();
    // 0x060004CB  slot 65535  RVA 0x04DF6398
    private void <>m__Finally2();
    // 0x060004CC  slot 6  RVA 0x04DF6690
    private virtual sealed System.Type System.Collections.Generic.IEnumerator<System.Type>.get_Current();
    // 0x060004CD  slot 10  RVA 0x04DF6698
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060004CE  slot 9  RVA 0x04DF66D8
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x060004CF  slot 4  RVA 0x04DF66E0
    private virtual sealed System.Collections.Generic.IEnumerator<System.Type> System.Collections.Generic.IEnumerable<System.Type>.GetEnumerator();
    // 0x060004D0  slot 5  RVA 0x04DF6774
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x17000053
    public T System.Collections.Generic.IEnumerator<System.Type>.Current { get; set; }
    // 0x17000054
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace Sirenix.Serialization
{
  // token 0x020000B3
  public sealed interface DictionaryKeyUtility
  {
    // 0x040001FC
    System.Collections.Generic.Dictionary<System.Type, bool> GetSupportedDictionaryKeyTypesResults;
    // 0x040001FD
    System.Collections.Generic.HashSet<System.Type> BaseSupportedDictionaryKeyTypes;
    // 0x040001FE
    System.Collections.Generic.HashSet<char> AllowedSpecialKeyStrChars;
    // 0x040001FF
    System.Collections.Generic.Dictionary<System.Type, Sirenix.Serialization.IDictionaryKeyPathProvider> TypeToKeyPathProviders;
    // 0x04000200
    System.Collections.Generic.Dictionary<string, Sirenix.Serialization.IDictionaryKeyPathProvider> IDToKeyPathProviders;
    // 0x04000201
    System.Collections.Generic.Dictionary<Sirenix.Serialization.IDictionaryKeyPathProvider, string> ProviderToID;
    // 0x04000202
    System.Collections.Generic.Dictionary<object, string> ObjectsToTempKeys;
    // 0x04000203
    System.Collections.Generic.Dictionary<string, object> TempKeysToObjects;
    // 0x04000204
    long tempKeyCounter;
    // 0x060004B2  slot 65535  RVA 0x038790E4
    private static void .cctor();
    // 0x060004B3  slot 65535  RVA 0x0387B2E0
    private static void LogInvalidKeyPathProvider(System.Type type, System.Reflection.Assembly assembly, string reason);
    // 0x060004B4  slot 65535  RVA 0x0387B544
    public static System.Collections.Generic.IEnumerable<System.Type> GetPersistentPathKeyTypes();
    // 0x060004B5  slot 65535  RVA 0x0387B5A0
    public static bool KeyTypeSupportsPersistentPaths(System.Type type);
    // 0x060004B6  slot 65535  RVA 0x0387B6A0
    private static bool PrivateIsSupportedDictionaryKeyType(System.Type type);
    // 0x060004B7  slot 65535  RVA 0x0387B7A4
    public static string GetDictionaryKeyString(object key);
    // 0x060004B8  slot 65535  RVA 0x0387CF6C
    public static object GetDictionaryKeyValue(string keyStr, System.Type expectedType);
    // 0x060004B9  slot 65535  RVA 0x0387DB34
    private static string FromTo(string str, int from, int to);
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000BA
  public interface IDictionaryKeyPathProvider
  {
    // 0x060004D1  slot 0  no body
    public virtual string get_ProviderID();
    // 0x060004D2  slot 1  no body
    public virtual string GetPathStringFromKey(object key);
    // 0x060004D3  slot 2  no body
    public virtual object GetKeyFromPathString(string pathStr);
    // 0x060004D4  slot 3  no body
    public virtual int Compare(object x, object y);
    // 0x17000055
    public T ProviderID { get; set; }
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000BB
  public interface IDictionaryKeyPathProvider`1
  {
    // 0x060004D5  slot 0  no body
    public virtual string GetPathStringFromKey(T key);
    // 0x060004D6  slot 1  no body
    public virtual T GetKeyFromPathString(string pathStr);
    // 0x060004D7  slot 2  no body
    public virtual int Compare(T x, T y);
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000BC
  public sealed class RegisterDictionaryKeyPathProviderAttribute : System.Attribute
  {
    // 0x0400020E
    System.Type ProviderType;
    // 0x060004D8  slot 65535  RVA 0x0424126C
    public void .ctor(System.Type providerType);
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000BD
  public sealed class Vector2DictionaryKeyPathProvider : Sirenix.Serialization.BaseDictionaryKeyPathProvider<UnityEngine.Vector2>
  {
    // 0x060004D9  slot 12  RVA 0x03BDAC18
    public virtual string get_ProviderID();
    // 0x060004DA  slot 15  RVA 0x03BDAC5C
    public virtual int Compare(UnityEngine.Vector2 x, UnityEngine.Vector2 y);
    // 0x060004DB  slot 13  RVA 0x03BDACB4
    public virtual UnityEngine.Vector2 GetKeyFromPathString(string pathStr);
    // 0x060004DC  slot 14  RVA 0x03BDAD74
    public virtual string GetPathStringFromKey(UnityEngine.Vector2 key);
    // 0x060004DD  slot 65535  RVA 0x03BDAFB0
    public void .ctor();
    // 0x17000056
    public T ProviderID { get; set; }
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000BE
  public sealed class Vector3DictionaryKeyPathProvider : Sirenix.Serialization.BaseDictionaryKeyPathProvider<UnityEngine.Vector3>
  {
    // 0x060004DE  slot 12  RVA 0x03BDB4F4
    public virtual string get_ProviderID();
    // 0x060004DF  slot 15  RVA 0x03BDB538
    public virtual int Compare(UnityEngine.Vector3 x, UnityEngine.Vector3 y);
    // 0x060004E0  slot 13  RVA 0x03BDB5AC
    public virtual UnityEngine.Vector3 GetKeyFromPathString(string pathStr);
    // 0x060004E1  slot 14  RVA 0x03BDB6C0
    public virtual string GetPathStringFromKey(UnityEngine.Vector3 key);
    // 0x060004E2  slot 65535  RVA 0x03BDB980
    public void .ctor();
    // 0x17000057
    public T ProviderID { get; set; }
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000BF
  public sealed class Vector4DictionaryKeyPathProvider : Sirenix.Serialization.BaseDictionaryKeyPathProvider<UnityEngine.Vector4>
  {
    // 0x060004E3  slot 12  RVA 0x03BDBFA4
    public virtual string get_ProviderID();
    // 0x060004E4  slot 15  RVA 0x03BDBFE8
    public virtual int Compare(UnityEngine.Vector4 x, UnityEngine.Vector4 y);
    // 0x060004E5  slot 13  RVA 0x03BDC07C
    public virtual UnityEngine.Vector4 GetKeyFromPathString(string pathStr);
    // 0x060004E6  slot 14  RVA 0x03BDC214
    public virtual string GetPathStringFromKey(UnityEngine.Vector4 key);
    // 0x060004E7  slot 65535  RVA 0x03BDC54C
    public void .ctor();
    // 0x17000058
    public T ProviderID { get; set; }
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000C0
  public class AnimationCurveFormatter : Sirenix.Serialization.MinimalBaseFormatter<UnityEngine.AnimationCurve>
  {
    // 0x0400020F
    Sirenix.Serialization.Serializer<UnityEngine.Keyframe[]> KeyframeSerializer;
    // 0x04000210
    Sirenix.Serialization.Serializer<UnityEngine.WrapMode> WrapModeSerializer;
    // 0x060004E8  slot 9  RVA 0x04863B1C
    protected virtual UnityEngine.AnimationCurve GetUninitializedObject();
    // 0x060004E9  slot 10  RVA 0x04863B24
    protected virtual void Read(UnityEngine.AnimationCurve value, Sirenix.Serialization.IDataReader reader);
    // 0x060004EA  slot 11  RVA 0x04863C58
    protected virtual void Write(UnityEngine.AnimationCurve value, Sirenix.Serialization.IDataWriter writer);
    // 0x060004EB  slot 65535  RVA 0x04863D90
    public void .ctor();
    // 0x060004EC  slot 65535  RVA 0x04863E08
    private static void .cctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000C1
  public class BoundsFormatter : Sirenix.Serialization.MinimalBaseFormatter<UnityEngine.Bounds>
  {
    // 0x04000211
    Sirenix.Serialization.Serializer<UnityEngine.Vector3> Vector3Serializer;
    // 0x060004ED  slot 10  RVA 0x03871B74
    protected virtual void Read(UnityEngine.Bounds value, Sirenix.Serialization.IDataReader reader);
    // 0x060004EE  slot 11  RVA 0x03871C34
    protected virtual void Write(UnityEngine.Bounds value, Sirenix.Serialization.IDataWriter writer);
    // 0x060004EF  slot 65535  RVA 0x03871D10
    public void .ctor();
    // 0x060004F0  slot 65535  RVA 0x03871D88
    private static void .cctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000C2
  public class Color32Formatter : Sirenix.Serialization.MinimalBaseFormatter<UnityEngine.Color32>
  {
    // 0x04000212
    Sirenix.Serialization.Serializer<byte> ByteSerializer;
    // 0x060004F1  slot 10  RVA 0x03872FE8
    protected virtual void Read(UnityEngine.Color32 value, Sirenix.Serialization.IDataReader reader);
    // 0x060004F2  slot 11  RVA 0x038730E4
    protected virtual void Write(UnityEngine.Color32 value, Sirenix.Serialization.IDataWriter writer);
    // 0x060004F3  slot 65535  RVA 0x038731E0
    public void .ctor();
    // 0x060004F4  slot 65535  RVA 0x03873258
    private static void .cctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000C3
  public class ColorBlockFormatterLocator
  {
    // 0x060004F5  slot 4  RVA 0x038732EC
    public virtual sealed bool TryGetFormatter(System.Type type, Sirenix.Serialization.FormatterLocationStep step, Sirenix.Serialization.ISerializationPolicy policy, bool allowWeakFallbackFormatters, Sirenix.Serialization.IFormatter formatter);
    // 0x060004F6  slot 65535  RVA 0x038735E8
    public void .ctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000C4
  public class ColorBlockFormatter`1 : Sirenix.Serialization.MinimalBaseFormatter<T>
  {
    // 0x04000213
    Sirenix.Serialization.Serializer<float> FloatSerializer;
    // 0x04000214
    Sirenix.Serialization.Serializer<UnityEngine.Color> ColorSerializer;
    // 0x04000215
    System.Reflection.PropertyInfo normalColor;
    // 0x04000216
    System.Reflection.PropertyInfo highlightedColor;
    // 0x04000217
    System.Reflection.PropertyInfo pressedColor;
    // 0x04000218
    System.Reflection.PropertyInfo disabledColor;
    // 0x04000219
    System.Reflection.PropertyInfo colorMultiplier;
    // 0x0400021A
    System.Reflection.PropertyInfo fadeDuration;
    // 0x060004F7  slot 10  no body
    protected virtual void Read(T value, Sirenix.Serialization.IDataReader reader);
    // 0x060004F8  slot 11  no body
    protected virtual void Write(T value, Sirenix.Serialization.IDataWriter writer);
    // 0x060004F9  slot 65535  no body
    public void .ctor();
    // 0x060004FA  slot 65535  no body
    private static void .cctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000C5
  public class WeakColorBlockFormatter : Sirenix.Serialization.WeakBaseFormatter
  {
    // 0x0400021B
    Sirenix.Serialization.Serializer<float> FloatSerializer;
    // 0x0400021C
    Sirenix.Serialization.Serializer<UnityEngine.Color> ColorSerializer;
    // 0x0400021D
    System.Reflection.PropertyInfo normalColor;
    // 0x0400021E
    System.Reflection.PropertyInfo highlightedColor;
    // 0x0400021F
    System.Reflection.PropertyInfo pressedColor;
    // 0x04000220
    System.Reflection.PropertyInfo disabledColor;
    // 0x04000221
    System.Reflection.PropertyInfo colorMultiplier;
    // 0x04000222
    System.Reflection.PropertyInfo fadeDuration;
    // 0x060004FB  slot 65535  RVA 0x03BDF008
    public void .ctor(System.Type colorBlockType);
    // 0x060004FC  slot 8  RVA 0x03BDF148
    protected virtual void DeserializeImplementation(object value, Sirenix.Serialization.IDataReader reader);
    // 0x060004FD  slot 9  RVA 0x03BDF434
    protected virtual void SerializeImplementation(object value, Sirenix.Serialization.IDataWriter writer);
    // 0x060004FE  slot 65535  RVA 0x03BDF770
    private static void .cctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000C6
  public class ColorFormatter : Sirenix.Serialization.MinimalBaseFormatter<UnityEngine.Color>
  {
    // 0x04000223
    Sirenix.Serialization.Serializer<float> FloatSerializer;
    // 0x060004FF  slot 10  RVA 0x038735F0
    protected virtual void Read(UnityEngine.Color value, Sirenix.Serialization.IDataReader reader);
    // 0x06000500  slot 11  RVA 0x038736EC
    protected virtual void Write(UnityEngine.Color value, Sirenix.Serialization.IDataWriter writer);
    // 0x06000501  slot 65535  RVA 0x038737E8
    public void .ctor();
    // 0x06000502  slot 65535  RVA 0x03873860
    private static void .cctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000C7
  public sealed class CoroutineFormatter
  {
    // 0x06000503  slot 6  RVA 0x038738F4
    public virtual sealed System.Type get_SerializedType();
    // 0x06000504  slot 8  RVA 0x0387396C
    private virtual sealed object Sirenix.Serialization.IFormatter.Deserialize(Sirenix.Serialization.IDataReader reader);
    // 0x06000505  slot 5  RVA 0x03873974
    public virtual sealed UnityEngine.Coroutine Deserialize(Sirenix.Serialization.IDataReader reader);
    // 0x06000506  slot 7  RVA 0x0387397C
    public virtual sealed void Serialize(object value, Sirenix.Serialization.IDataWriter writer);
    // 0x06000507  slot 4  RVA 0x03873980
    public virtual sealed void Serialize(UnityEngine.Coroutine value, Sirenix.Serialization.IDataWriter writer);
    // 0x06000508  slot 65535  RVA 0x03873984
    public void .ctor();
    // 0x17000059
    public T SerializedType { get; set; }
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000C8
  public class GradientAlphaKeyFormatter : Sirenix.Serialization.MinimalBaseFormatter<UnityEngine.GradientAlphaKey>
  {
    // 0x04000224
    Sirenix.Serialization.Serializer<float> FloatSerializer;
    // 0x06000509  slot 10  RVA 0x03886640
    protected virtual void Read(UnityEngine.GradientAlphaKey value, Sirenix.Serialization.IDataReader reader);
    // 0x0600050A  slot 11  RVA 0x038866F4
    protected virtual void Write(UnityEngine.GradientAlphaKey value, Sirenix.Serialization.IDataWriter writer);
    // 0x0600050B  slot 65535  RVA 0x038867B0
    public void .ctor();
    // 0x0600050C  slot 65535  RVA 0x03886828
    private static void .cctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000C9
  public class GradientColorKeyFormatter : Sirenix.Serialization.MinimalBaseFormatter<UnityEngine.GradientColorKey>
  {
    // 0x04000225
    Sirenix.Serialization.Serializer<UnityEngine.Color> ColorSerializer;
    // 0x04000226
    Sirenix.Serialization.Serializer<float> FloatSerializer;
    // 0x0600050D  slot 10  RVA 0x038868BC
    protected virtual void Read(UnityEngine.GradientColorKey value, Sirenix.Serialization.IDataReader reader);
    // 0x0600050E  slot 11  RVA 0x03886974
    protected virtual void Write(UnityEngine.GradientColorKey value, Sirenix.Serialization.IDataWriter writer);
    // 0x0600050F  slot 65535  RVA 0x03886A48
    public void .ctor();
    // 0x06000510  slot 65535  RVA 0x03886AC0
    private static void .cctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000CA
  public class GradientFormatter : Sirenix.Serialization.MinimalBaseFormatter<UnityEngine.Gradient>
  {
    // 0x04000227
    Sirenix.Serialization.Serializer<UnityEngine.GradientAlphaKey[]> AlphaKeysSerializer;
    // 0x04000228
    Sirenix.Serialization.Serializer<UnityEngine.GradientColorKey[]> ColorKeysSerializer;
    // 0x04000229
    System.Reflection.PropertyInfo ModeProperty;
    // 0x0400022A
    Sirenix.Serialization.Serializer<object> EnumSerializer;
    // 0x06000511  slot 9  RVA 0x03886B7C
    protected virtual UnityEngine.Gradient GetUninitializedObject();
    // 0x06000512  slot 10  RVA 0x03886BD4
    protected virtual void Read(UnityEngine.Gradient value, Sirenix.Serialization.IDataReader reader);
    // 0x06000513  slot 11  RVA 0x03886F90
    protected virtual void Write(UnityEngine.Gradient value, Sirenix.Serialization.IDataWriter writer);
    // 0x06000514  slot 65535  RVA 0x0388725C
    public void .ctor();
    // 0x06000515  slot 65535  RVA 0x038872D4
    private static void .cctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000CB
  public class KeyframeFormatter : Sirenix.Serialization.MinimalBaseFormatter<UnityEngine.Keyframe>
  {
    // 0x0400022B
    Sirenix.Serialization.Serializer<float> FloatSerializer;
    // 0x0400022C
    Sirenix.Serialization.Serializer<int> IntSerializer;
    // 0x0400022D
    bool Is_In_2018_1_Or_Above;
    // 0x0400022E
    Sirenix.Serialization.IFormatter<UnityEngine.Keyframe> Formatter;
    // 0x06000516  slot 65535  RVA 0x042374B8
    private static void .cctor();
    // 0x06000517  slot 10  RVA 0x04237A60
    protected virtual void Read(UnityEngine.Keyframe value, Sirenix.Serialization.IDataReader reader);
    // 0x06000518  slot 11  RVA 0x04237E78
    protected virtual void Write(UnityEngine.Keyframe value, Sirenix.Serialization.IDataWriter writer);
    // 0x06000519  slot 65535  RVA 0x042381A8
    public void .ctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000CC
  public class LayerMaskFormatter : Sirenix.Serialization.MinimalBaseFormatter<UnityEngine.LayerMask>
  {
    // 0x0400022F
    Sirenix.Serialization.Serializer<int> IntSerializer;
    // 0x0600051A  slot 10  RVA 0x04238220
    protected virtual void Read(UnityEngine.LayerMask value, Sirenix.Serialization.IDataReader reader);
    // 0x0600051B  slot 11  RVA 0x042382B8
    protected virtual void Write(UnityEngine.LayerMask value, Sirenix.Serialization.IDataWriter writer);
    // 0x0600051C  slot 65535  RVA 0x04238364
    public void .ctor();
    // 0x0600051D  slot 65535  RVA 0x042383DC
    private static void .cctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000CD
  public class QuaternionFormatter : Sirenix.Serialization.MinimalBaseFormatter<UnityEngine.Quaternion>
  {
    // 0x04000230
    Sirenix.Serialization.Serializer<float> FloatSerializer;
    // 0x0600051E  slot 10  RVA 0x04240C10
    protected virtual void Read(UnityEngine.Quaternion value, Sirenix.Serialization.IDataReader reader);
    // 0x0600051F  slot 11  RVA 0x04240D0C
    protected virtual void Write(UnityEngine.Quaternion value, Sirenix.Serialization.IDataWriter writer);
    // 0x06000520  slot 65535  RVA 0x04240E08
    public void .ctor();
    // 0x06000521  slot 65535  RVA 0x04240E80
    private static void .cctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000CE
  public class RectFormatter : Sirenix.Serialization.MinimalBaseFormatter<UnityEngine.Rect>
  {
    // 0x04000231
    Sirenix.Serialization.Serializer<float> FloatSerializer;
    // 0x06000522  slot 10  RVA 0x04240F14
    protected virtual void Read(UnityEngine.Rect value, Sirenix.Serialization.IDataReader reader);
    // 0x06000523  slot 11  RVA 0x0424102C
    protected virtual void Write(UnityEngine.Rect value, Sirenix.Serialization.IDataWriter writer);
    // 0x06000524  slot 65535  RVA 0x04241160
    public void .ctor();
    // 0x06000525  slot 65535  RVA 0x042411D8
    private static void .cctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000CF
  public class UnityEventFormatter`1 : Sirenix.Serialization.ReflectionFormatter<T>
  {
    // 0x06000526  slot 9  no body
    protected virtual T GetUninitializedObject();
    // 0x06000527  slot 65535  no body
    public void .ctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000D0
  public class WeakUnityEventFormatter : Sirenix.Serialization.WeakReflectionFormatter
  {
    // 0x06000528  slot 65535  RVA 0x04DF5468
    public void .ctor(System.Type serializedType);
    // 0x06000529  slot 7  RVA 0x04DF5470
    protected virtual object GetUninitializedObject();
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000D1
  public class Vector2Formatter : Sirenix.Serialization.MinimalBaseFormatter<UnityEngine.Vector2>
  {
    // 0x04000232
    Sirenix.Serialization.Serializer<float> FloatSerializer;
    // 0x0600052A  slot 10  RVA 0x03BDAFFC
    protected virtual void Read(UnityEngine.Vector2 value, Sirenix.Serialization.IDataReader reader);
    // 0x0600052B  slot 11  RVA 0x03BDB0B0
    protected virtual void Write(UnityEngine.Vector2 value, Sirenix.Serialization.IDataWriter writer);
    // 0x0600052C  slot 65535  RVA 0x03BDB16C
    public void .ctor();
    // 0x0600052D  slot 65535  RVA 0x03BDB1E4
    private static void .cctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000D2
  public class Vector3Formatter : Sirenix.Serialization.MinimalBaseFormatter<UnityEngine.Vector3>
  {
    // 0x04000233
    Sirenix.Serialization.Serializer<float> FloatSerializer;
    // 0x0600052E  slot 10  RVA 0x03BDB9CC
    protected virtual void Read(UnityEngine.Vector3 value, Sirenix.Serialization.IDataReader reader);
    // 0x0600052F  slot 11  RVA 0x03BDBAA4
    protected virtual void Write(UnityEngine.Vector3 value, Sirenix.Serialization.IDataWriter writer);
    // 0x06000530  slot 65535  RVA 0x03BDBB80
    public void .ctor();
    // 0x06000531  slot 65535  RVA 0x03BDBBF8
    private static void .cctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000D3
  public class Vector4Formatter : Sirenix.Serialization.MinimalBaseFormatter<UnityEngine.Vector4>
  {
    // 0x04000234
    Sirenix.Serialization.Serializer<float> FloatSerializer;
    // 0x06000532  slot 10  RVA 0x03BDC598
    protected virtual void Read(UnityEngine.Vector4 value, Sirenix.Serialization.IDataReader reader);
    // 0x06000533  slot 11  RVA 0x03BDC694
    protected virtual void Write(UnityEngine.Vector4 value, Sirenix.Serialization.IDataWriter writer);
    // 0x06000534  slot 65535  RVA 0x03BDC790
    public void .ctor();
    // 0x06000535  slot 65535  RVA 0x03BDC808
    private static void .cctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000D4
  public class Vector2IntFormatter : Sirenix.Serialization.MinimalBaseFormatter<UnityEngine.Vector2Int>
  {
    // 0x04000235
    Sirenix.Serialization.Serializer<int> Serializer;
    // 0x06000536  slot 10  RVA 0x03BDB278
    protected virtual void Read(UnityEngine.Vector2Int value, Sirenix.Serialization.IDataReader reader);
    // 0x06000537  slot 11  RVA 0x03BDB32C
    protected virtual void Write(UnityEngine.Vector2Int value, Sirenix.Serialization.IDataWriter writer);
    // 0x06000538  slot 65535  RVA 0x03BDB3E8
    public void .ctor();
    // 0x06000539  slot 65535  RVA 0x03BDB460
    private static void .cctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000D5
  public class Vector3IntFormatter : Sirenix.Serialization.MinimalBaseFormatter<UnityEngine.Vector3Int>
  {
    // 0x04000236
    Sirenix.Serialization.Serializer<int> Serializer;
    // 0x0600053A  slot 10  RVA 0x03BDBC8C
    protected virtual void Read(UnityEngine.Vector3Int value, Sirenix.Serialization.IDataReader reader);
    // 0x0600053B  slot 11  RVA 0x03BDBD84
    protected virtual void Write(UnityEngine.Vector3Int value, Sirenix.Serialization.IDataWriter writer);
    // 0x0600053C  slot 65535  RVA 0x03BDBE98
    public void .ctor();
    // 0x0600053D  slot 65535  RVA 0x03BDBF10
    private static void .cctor();
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000D6
  public interface IOverridesSerializationFormat
  {
    // 0x0600053E  slot 0  no body
    public virtual Sirenix.Serialization.DataFormat GetFormatToSerializeAs(bool isPlayer);
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000D7
  public interface IOverridesSerializationPolicy
  {
    // 0x0600053F  slot 0  no body
    public virtual Sirenix.Serialization.ISerializationPolicy get_SerializationPolicy();
    // 0x06000540  slot 1  no body
    public virtual bool get_OdinSerializesUnityFields();
    // 0x1700005A
    public T SerializationPolicy { get; set; }
    // 0x1700005B
    public T OdinSerializesUnityFields { get; set; }
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000D8
  public interface ISupportsPrefabSerialization
  {
    // 0x06000541  slot 0  no body
    public virtual Sirenix.Serialization.SerializationData get_SerializationData();
    // 0x06000542  slot 1  no body
    public virtual void set_SerializationData(Sirenix.Serialization.SerializationData value);
    // 0x1700005C
    public T SerializationData { get; set; }
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000D9
  public sealed struct SerializationData
  {
    // 0x04000237
    string PrefabModificationsReferencedUnityObjectsFieldName;
    // 0x04000238
    string PrefabModificationsFieldName;
    // 0x04000239
    string PrefabFieldName;
    // 0x0400023A
    Sirenix.Serialization.DataFormat SerializedFormat;
    // 0x0400023B
    byte[] SerializedBytes;
    // 0x0400023C
    System.Collections.Generic.List<UnityEngine.Object> ReferencedUnityObjects;
    // 0x0400023D
    string SerializedBytesString;
    // 0x0400023E
    UnityEngine.Object Prefab;
    // 0x0400023F
    System.Collections.Generic.List<UnityEngine.Object> PrefabModificationsReferencedUnityObjects;
    // 0x04000240
    System.Collections.Generic.List<string> PrefabModifications;
    // 0x04000241
    System.Collections.Generic.List<Sirenix.Serialization.SerializationNode> SerializationNodes;
    // 0x06000543  slot 65535  RVA 0x04242F88
    public bool get_HasEditorData();
    // 0x06000544  slot 65535  RVA 0x04243090
    public bool get_ContainsData();
    // 0x06000545  slot 65535  RVA 0x042430C0
    public void Reset();
    // 0x1700005D
    public T HasEditorData { get; set; }
    // 0x1700005E
    public T ContainsData { get; set; }
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000DA
  public sealed class UnityReferenceResolver
  {
    // 0x04000242
    System.Collections.Generic.Dictionary<UnityEngine.Object, int> referenceIndexMapping;
    // 0x04000243
    System.Collections.Generic.List<UnityEngine.Object> referencedUnityObjects;
    // 0x06000546  slot 65535  RVA 0x03BCE708
    public void .ctor();
    // 0x06000547  slot 65535  RVA 0x03BCE80C
    public void .ctor(System.Collections.Generic.List<UnityEngine.Object> referencedUnityObjects);
    // 0x06000548  slot 65535  RVA 0x03BCEA94
    public System.Collections.Generic.List<UnityEngine.Object> GetReferencedUnityObjects();
    // 0x06000549  slot 65535  RVA 0x03BCE8DC
    public void SetReferencedUnityObjects(System.Collections.Generic.List<UnityEngine.Object> referencedUnityObjects);
    // 0x0600054A  slot 5  RVA 0x03BCEA9C
    public virtual sealed bool CanReference(object value, int index);
    // 0x0600054B  slot 4  RVA 0x03BCEC28
    public virtual sealed bool TryResolveReference(int index, object value);
    // 0x0600054C  slot 65535  RVA 0x03BCECC4
    public void Reset();
    // 0x0600054D  slot 6  RVA 0x03BCED1C
    private virtual sealed void Sirenix.Serialization.Utilities.ICacheNotificationReceiver.OnFreed();
    // 0x0600054E  slot 7  RVA 0x03BCED20
    private virtual sealed void Sirenix.Serialization.Utilities.ICacheNotificationReceiver.OnClaimed();
  }
}

namespace Sirenix.Serialization
{
  // token 0x020000DB
  public sealed interface UnitySerializationInitializer
  {
    // 0x04000244
    object LOCK;
    // 0x04000245
    bool initialized;
    // 0x04000246
    UnityEngine.RuntimePlatform <CurrentPlatform>k__BackingField;
    // 0x0600054F  slot 65535  RVA 0x03BCED24
    public static bool get_Initialized();
    // 0x06000550  slot 65535  RVA 0x03BCED88
    public static UnityEngine.RuntimePlatform get_CurrentPlatform();
    // 0x06000551  slot 65535  RVA 0x03BCEDEC
    private static void set_CurrentPlatform(UnityEngine.RuntimePlatform value);
    // 0x06000552  slot 65535  RVA 0x03BCEE54
    public static void Initialize();
    // 0x06000553  slot 65535  RVA 0x03BCF184
    private static void InitializeRuntime();
    // 0x06000554  slot 65535  RVA 0x03BCF1DC
    private static void .cctor();
    // 0x1700005F
    public T Initialized { get; set; }
    // 0x17000060
    public T CurrentPlatform { get; set; }
  }
}

  // token 0x020000DD
  private sealed struct CachedSerializationBackendResult
  {
    // 0x04000258
    bool HasCalculatedSerializeUnityFieldsTrueResult;
    // 0x04000259
    bool HasCalculatedSerializeUnityFieldsFalseResult;
    // 0x0400025A
    bool SerializeUnityFieldsTrueResult;
    // 0x0400025B
    bool SerializeUnityFieldsFalseResult;
  }

  // token 0x020000DE
  private sealed class <>c
  {
    // 0x0400025C
    <>c <>9;
    // 0x0400025D
    System.Comparison<Sirenix.Serialization.PrefabModification> <>9__33_0;
    // 0x0600056F  slot 65535  RVA 0x04DF8D34
    private static void .cctor();
    // 0x06000570  slot 65535  RVA 0x04DF8D94
    public void .ctor();
    // 0x06000571  slot 65535  RVA 0x04DF8D9C
    internal int <SerializePrefabModifications>b__33_0(Sirenix.Serialization.PrefabModification a, Sirenix.Serialization.PrefabModification b);
  }

  // token 0x020000DF
  private sealed class <>c__DisplayClass39_0
  {
    // 0x0400025E
    System.Reflection.MemberInfo member;
    // 0x06000572  slot 65535  RVA 0x04DF8E1C
    public void .ctor();
    // 0x06000573  slot 65535  RVA 0x04DF8E24
    internal object <GetCachedUnityMemberGetter>b__0(object instance);
  }

  // token 0x020000E0
  private sealed class <>c__DisplayClass40_0
  {
    // 0x0400025F
    System.Reflection.MemberInfo member;
    // 0x06000574  slot 65535  RVA 0x04DF8EA0
    public void .ctor();
    // 0x06000575  slot 65535  RVA 0x04DF8EA8
    internal void <GetCachedUnityMemberSetter>b__0(object instance, object value);
  }

namespace Sirenix.Serialization
{
  // token 0x020000DC
  public sealed interface UnitySerializationUtility
  {
    // 0x04000247
    System.Type SerializeReferenceAttributeType;
    // 0x04000248
    System.Reflection.Assembly String_Assembly;
    // 0x04000249
    System.Reflection.Assembly HashSet_Assembly;
    // 0x0400024A
    System.Reflection.Assembly LinkedList_Assembly;
    // 0x0400024B
    System.Collections.Generic.Dictionary<System.Reflection.MemberInfo, Sirenix.Serialization.Utilities.WeakValueGetter> UnityMemberGetters;
    // 0x0400024C
    System.Collections.Generic.Dictionary<System.Reflection.MemberInfo, Sirenix.Serialization.Utilities.WeakValueSetter> UnityMemberSetters;
    // 0x0400024D
    System.Collections.Generic.Dictionary<System.Reflection.MemberInfo, bool> UnityWillSerializeMembersCache;
    // 0x0400024E
    System.Collections.Generic.Dictionary<System.Type, bool> UnityWillSerializeTypesCache;
    // 0x0400024F
    System.Collections.Generic.HashSet<System.Type> UnityNeverSerializesTypes;
    // 0x04000250
    System.Collections.Generic.HashSet<string> UnityNeverSerializesTypeNames;
    // 0x04000251
    Sirenix.Serialization.ISerializationPolicy UnityPolicy;
    // 0x04000252
    Sirenix.Serialization.ISerializationPolicy EverythingPolicy;
    // 0x04000253
    Sirenix.Serialization.ISerializationPolicy StrictPolicy;
    // 0x04000254
    System.Collections.Generic.Dictionary<System.Reflection.MemberInfo, CachedSerializationBackendResult> OdinWillSerializeCache_UnityPolicy;
    // 0x04000255
    System.Collections.Generic.Dictionary<System.Reflection.MemberInfo, CachedSerializationBackendResult> OdinWillSerializeCache_EverythingPolicy;
    // 0x04000256
    System.Collections.Generic.Dictionary<System.Reflection.MemberInfo, CachedSerializationBackendResult> OdinWillSerializeCache_StrictPolicy;
    // 0x04000257
    System.Collections.Generic.Dictionary<Sirenix.Serialization.ISerializationPolicy, System.Collections.Generic.Dictionary<System.Reflection.MemberInfo, CachedSerializationBackendResult>> OdinWillSerializeCache_CustomPolicies;
    // 0x06000555  slot 65535  RVA 0x03BCF25C
    public static bool OdinWillSerialize(System.Reflection.MemberInfo member, bool serializeUnityFields, Sirenix.Serialization.ISerializationPolicy policy);
    // 0x06000556  slot 65535  RVA 0x03BCF8FC
    private static bool CalculateOdinWillSerialize(System.Reflection.MemberInfo member, bool serializeUnityFields, Sirenix.Serialization.ISerializationPolicy policy);
    // 0x06000557  slot 65535  RVA 0x03BCFC50
    public static bool GuessIfUnityWillSerialize(System.Reflection.MemberInfo member);
    // 0x06000558  slot 65535  RVA 0x03BCFE80
    private static bool GuessIfUnityWillSerializePrivate(System.Reflection.MemberInfo member);
    // 0x06000559  slot 65535  RVA 0x03BD02BC
    public static bool GuessIfUnityWillSerialize(System.Type type);
    // 0x0600055A  slot 65535  RVA 0x03BD0518
    private static bool GuessIfUnityWillSerializePrivate(System.Type type);
    // 0x0600055B  slot 65535  RVA 0x03BD1190
    public static void SerializeUnityObject(UnityEngine.Object unityObject, Sirenix.Serialization.SerializationData data, bool serializeUnityFields, Sirenix.Serialization.SerializationContext context);
    // 0x0600055C  slot 65535  RVA 0x03BD232C
    public static void SerializeUnityObject(UnityEngine.Object unityObject, string base64Bytes, System.Collections.Generic.List<UnityEngine.Object> referencedUnityObjects, Sirenix.Serialization.DataFormat format, bool serializeUnityFields, Sirenix.Serialization.SerializationContext context);
    // 0x0600055D  slot 65535  RVA 0x03BD15C8
    public static void SerializeUnityObject(UnityEngine.Object unityObject, byte[] bytes, System.Collections.Generic.List<UnityEngine.Object> referencedUnityObjects, Sirenix.Serialization.DataFormat format, bool serializeUnityFields, Sirenix.Serialization.SerializationContext context);
    // 0x0600055E  slot 65535  RVA 0x03BD26EC
    public static void SerializeUnityObject(UnityEngine.Object unityObject, Sirenix.Serialization.IDataWriter writer, bool serializeUnityFields);
    // 0x0600055F  slot 65535  RVA 0x03BD34AC
    public static void DeserializeUnityObject(UnityEngine.Object unityObject, Sirenix.Serialization.SerializationData data, Sirenix.Serialization.DeserializationContext context);
    // 0x06000560  slot 65535  RVA 0x03BD352C
    private static void DeserializeUnityObject(UnityEngine.Object unityObject, Sirenix.Serialization.SerializationData data, Sirenix.Serialization.DeserializationContext context, bool isPrefabData, System.Collections.Generic.List<UnityEngine.Object> prefabInstanceUnityObjects);
    // 0x06000561  slot 65535  RVA 0x03BD68FC
    public static void DeserializeUnityObject(UnityEngine.Object unityObject, string base64Bytes, System.Collections.Generic.List<UnityEngine.Object> referencedUnityObjects, Sirenix.Serialization.DataFormat format, Sirenix.Serialization.DeserializationContext context);
    // 0x06000562  slot 65535  RVA 0x03BD46C4
    public static void DeserializeUnityObject(UnityEngine.Object unityObject, byte[] bytes, System.Collections.Generic.List<UnityEngine.Object> referencedUnityObjects, Sirenix.Serialization.DataFormat format, Sirenix.Serialization.DeserializationContext context);
    // 0x06000563  slot 65535  RVA 0x03BD5778
    public static void DeserializeUnityObject(UnityEngine.Object unityObject, Sirenix.Serialization.IDataReader reader);
    // 0x06000564  slot 65535  RVA 0x03BD7190
    public static System.Collections.Generic.List<string> SerializePrefabModifications(System.Collections.Generic.List<Sirenix.Serialization.PrefabModification> modifications, System.Collections.Generic.List<UnityEngine.Object> referencedUnityObjects);
    // 0x06000565  slot 65535  RVA 0x03BD7E9C
    private static string GetStringFromStreamAndReset(System.IO.Stream stream);
    // 0x06000566  slot 65535  RVA 0x03BD7F80
    public static System.Collections.Generic.List<Sirenix.Serialization.PrefabModification> DeserializePrefabModifications(System.Collections.Generic.List<string> modifications, System.Collections.Generic.List<UnityEngine.Object> referencedUnityObjects);
    // 0x06000567  slot 65535  RVA 0x03BD8DC0
    public static object CreateDefaultUnityInitializedObject(System.Type type);
    // 0x06000568  slot 65535  RVA 0x03BD8E24
    private static object CreateDefaultUnityInitializedObject(System.Type type, int depth);
    // 0x06000569  slot 65535  RVA 0x03BD547C
    private static void ApplyPrefabModifications(UnityEngine.Object unityObject, System.Collections.Generic.List<string> modificationData, System.Collections.Generic.List<UnityEngine.Object> referencedUnityObjects);
    // 0x0600056A  slot 65535  RVA 0x03BD30C0
    private static Sirenix.Serialization.Utilities.WeakValueGetter GetCachedUnityMemberGetter(System.Reflection.MemberInfo member);
    // 0x0600056B  slot 65535  RVA 0x03BD6DA4
    private static Sirenix.Serialization.Utilities.WeakValueSetter GetCachedUnityMemberSetter(System.Reflection.MemberInfo member);
    // 0x0600056C  slot 65535  RVA 0x03BD2414
    private static Sirenix.Serialization.Utilities.ICache GetCachedUnityWriter(Sirenix.Serialization.DataFormat format, System.IO.Stream stream, Sirenix.Serialization.SerializationContext context);
    // 0x0600056D  slot 65535  RVA 0x03BD6ACC
    private static Sirenix.Serialization.Utilities.ICache GetCachedUnityReader(Sirenix.Serialization.DataFormat format, System.IO.Stream stream, Sirenix.Serialization.DeserializationContext context);
    // 0x0600056E  slot 65535  RVA 0x03BD95B0
    private static void .cctor();
  }
}

namespace Sirenix.Serialization.Utilities
{
  // token 0x020000E1
  internal sealed interface FieldInfoExtensions
  {
    // 0x06000576  slot 65535  RVA 0x0387F5D4
    public static bool IsAliasField(System.Reflection.FieldInfo fieldInfo);
    // 0x06000577  slot 65535  RVA 0x0387E4F8
    public static System.Reflection.FieldInfo DeAliasField(System.Reflection.FieldInfo fieldInfo, bool throwOnNotAliased);
  }
}

  // token 0x020000E3
  public sealed struct ListIterator`1
  {
    // 0x04000260
    bool isNull;
    // 0x04000261
    System.Collections.Generic.List<T> list;
    // 0x04000262
    Enumerator<T> enumerator;
    // 0x0600057C  slot 65535  no body
    public void .ctor(System.Collections.Generic.List<T> list);
    // 0x0600057D  slot 65535  no body
    public ListIterator<T> GetEnumerator();
    // 0x0600057E  slot 65535  no body
    public T get_Current();
    // 0x0600057F  slot 65535  no body
    public bool MoveNext();
    // 0x06000580  slot 4  no body
    public virtual sealed void Dispose();
    // 0x17000061
    public T Current { get; set; }
  }

  // token 0x020000E4
  public sealed struct HashsetIterator`1
  {
    // 0x04000263
    bool isNull;
    // 0x04000264
    System.Collections.Generic.HashSet<T> hashset;
    // 0x04000265
    Enumerator<T> enumerator;
    // 0x06000581  slot 65535  no body
    public void .ctor(System.Collections.Generic.HashSet<T> hashset);
    // 0x06000582  slot 65535  no body
    public HashsetIterator<T> GetEnumerator();
    // 0x06000583  slot 65535  no body
    public T get_Current();
    // 0x06000584  slot 65535  no body
    public bool MoveNext();
    // 0x06000585  slot 4  no body
    public virtual sealed void Dispose();
    // 0x17000062
    public T Current { get; set; }
  }

  // token 0x020000E5
  public sealed struct DictionaryIterator`2
  {
    // 0x04000266
    System.Collections.Generic.Dictionary<T1, T2> dictionary;
    // 0x04000267
    Enumerator<T1, T2> enumerator;
    // 0x04000268
    bool isNull;
    // 0x06000586  slot 65535  no body
    public void .ctor(System.Collections.Generic.Dictionary<T1, T2> dictionary);
    // 0x06000587  slot 65535  no body
    public DictionaryIterator<T1, T2> GetEnumerator();
    // 0x06000588  slot 65535  no body
    public System.Collections.Generic.KeyValuePair<T1, T2> get_Current();
    // 0x06000589  slot 65535  no body
    public bool MoveNext();
    // 0x0600058A  slot 4  no body
    public virtual sealed void Dispose();
    // 0x17000063
    public T Current { get; set; }
  }

  // token 0x020000E6
  public sealed struct DictionaryValueIterator`2
  {
    // 0x04000269
    System.Collections.Generic.Dictionary<T1, T2> dictionary;
    // 0x0400026A
    Enumerator<T1, T2> enumerator;
    // 0x0400026B
    bool isNull;
    // 0x0600058B  slot 65535  no body
    public void .ctor(System.Collections.Generic.Dictionary<T1, T2> dictionary);
    // 0x0600058C  slot 65535  no body
    public DictionaryValueIterator<T1, T2> GetEnumerator();
    // 0x0600058D  slot 65535  no body
    public T2 get_Current();
    // 0x0600058E  slot 65535  no body
    public bool MoveNext();
    // 0x0600058F  slot 4  no body
    public virtual sealed void Dispose();
    // 0x17000064
    public T Current { get; set; }
  }

namespace Sirenix.Serialization.Utilities
{
  // token 0x020000E2
  internal sealed interface GarbageFreeIterators
  {
    // 0x06000578  slot 65535  no body
    public static ListIterator<T> GFIterator(System.Collections.Generic.List<T> list);
    // 0x06000579  slot 65535  no body
    public static DictionaryIterator<T1, T2> GFIterator(System.Collections.Generic.Dictionary<T1, T2> dictionary);
    // 0x0600057A  slot 65535  no body
    public static DictionaryValueIterator<T1, T2> GFValueIterator(System.Collections.Generic.Dictionary<T1, T2> dictionary);
    // 0x0600057B  slot 65535  no body
    public static HashsetIterator<T> GFIterator(System.Collections.Generic.HashSet<T> hashset);
  }
}

  // token 0x020000E8
  private sealed class <Append>d__2`1
  {
    // 0x0400026C
    int <>1__state;
    // 0x0400026D
    T <>2__current;
    // 0x0400026E
    int <>l__initialThreadId;
    // 0x0400026F
    System.Collections.Generic.IEnumerable<T> source;
    // 0x04000270
    System.Collections.Generic.IEnumerable<T> <>3__source;
    // 0x04000271
    System.Collections.Generic.IEnumerable<T> append;
    // 0x04000272
    System.Collections.Generic.IEnumerable<T> <>3__append;
    // 0x04000273
    System.Collections.Generic.IEnumerator<T> <>7__wrap1;
    // 0x06000593  slot 65535  no body
    public void .ctor(int <>1__state);
    // 0x06000594  slot 7  no body
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000595  slot 8  no body
    private virtual sealed bool MoveNext();
    // 0x06000596  slot 65535  no body
    private void <>m__Finally1();
    // 0x06000597  slot 65535  no body
    private void <>m__Finally2();
    // 0x06000598  slot 6  no body
    private virtual sealed T System.Collections.Generic.IEnumerator<T>.get_Current();
    // 0x06000599  slot 10  no body
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x0600059A  slot 9  no body
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x0600059B  slot 4  no body
    private virtual sealed System.Collections.Generic.IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator();
    // 0x0600059C  slot 5  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x17000065
    public T System.Collections.Generic.IEnumerator<T>.Current { get; set; }
    // 0x17000066
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace Sirenix.Serialization.Utilities
{
  // token 0x020000E7
  internal sealed interface LinqExtensions
  {
    // 0x06000590  slot 65535  no body
    public static System.Collections.Generic.IEnumerable<T> ForEach(System.Collections.Generic.IEnumerable<T> source, System.Action<T> action);
    // 0x06000591  slot 65535  no body
    public static System.Collections.Generic.IEnumerable<T> ForEach(System.Collections.Generic.IEnumerable<T> source, System.Action<T, int> action);
    // 0x06000592  slot 65535  no body
    public static System.Collections.Generic.IEnumerable<T> Append(System.Collections.Generic.IEnumerable<T> source, System.Collections.Generic.IEnumerable<T> append);
  }
}

namespace Sirenix.Serialization.Utilities
{
  // token 0x020000E9
  internal sealed interface MemberInfoExtensions
  {
    // 0x0600059D  slot 65535  no body
    public static bool IsDefined(System.Reflection.ICustomAttributeProvider member, bool inherit);
    // 0x0600059E  slot 65535  no body
    public static bool IsDefined(System.Reflection.ICustomAttributeProvider member);
    // 0x0600059F  slot 65535  no body
    public static T GetAttribute(System.Reflection.ICustomAttributeProvider member, bool inherit);
    // 0x060005A0  slot 65535  no body
    public static T GetAttribute(System.Reflection.ICustomAttributeProvider member);
    // 0x060005A1  slot 65535  no body
    public static System.Collections.Generic.IEnumerable<T> GetAttributes(System.Reflection.ICustomAttributeProvider member);
    // 0x060005A2  slot 65535  no body
    public static System.Collections.Generic.IEnumerable<T> GetAttributes(System.Reflection.ICustomAttributeProvider member, bool inherit);
    // 0x060005A3  slot 65535  RVA 0x04238D88
    public static System.Attribute[] GetAttributes(System.Reflection.ICustomAttributeProvider member);
    // 0x060005A4  slot 65535  RVA 0x04238E7C
    public static System.Attribute[] GetAttributes(System.Reflection.ICustomAttributeProvider member, bool inherit);
    // 0x060005A5  slot 65535  RVA 0x04238F80
    public static string GetNiceName(System.Reflection.MemberInfo member);
    // 0x060005A6  slot 65535  RVA 0x04239084
    public static bool IsStatic(System.Reflection.MemberInfo member);
    // 0x060005A7  slot 65535  RVA 0x042394A8
    public static bool IsAlias(System.Reflection.MemberInfo memberInfo);
    // 0x060005A8  slot 65535  RVA 0x0423954C
    public static System.Reflection.MemberInfo DeAlias(System.Reflection.MemberInfo memberInfo, bool throwOnNotAliased);
  }
}

namespace Sirenix.Serialization.Utilities
{
  // token 0x020000EA
  internal sealed interface MethodInfoExtensions
  {
    // 0x060005A9  slot 65535  RVA 0x042396E4
    public static string GetFullName(System.Reflection.MethodBase method, string extensionMethodPrefix);
    // 0x060005AA  slot 65535  RVA 0x042398FC
    public static string GetParamsNames(System.Reflection.MethodBase method);
    // 0x060005AB  slot 65535  RVA 0x04239038
    public static string GetFullName(System.Reflection.MethodBase method);
    // 0x060005AC  slot 65535  RVA 0x04239800
    public static bool IsExtensionMethod(System.Reflection.MethodBase method);
    // 0x060005AD  slot 65535  RVA 0x04239B14
    public static bool IsAliasMethod(System.Reflection.MethodInfo methodInfo);
    // 0x060005AE  slot 65535  RVA 0x04239B74
    public static System.Reflection.MethodInfo DeAliasMethod(System.Reflection.MethodInfo methodInfo, bool throwOnNotAliased);
  }
}

namespace Sirenix.Serialization.Utilities
{
  // token 0x020000EB
  internal sealed enum Operator
  {
    // 0x04000274
    int value__;
    // 0x04000275
    Sirenix.Serialization.Utilities.Operator Equality;
    // 0x04000276
    Sirenix.Serialization.Utilities.Operator Inequality;
    // 0x04000277
    Sirenix.Serialization.Utilities.Operator Addition;
    // 0x04000278
    Sirenix.Serialization.Utilities.Operator Subtraction;
    // 0x04000279
    Sirenix.Serialization.Utilities.Operator Multiply;
    // 0x0400027A
    Sirenix.Serialization.Utilities.Operator Division;
    // 0x0400027B
    Sirenix.Serialization.Utilities.Operator LessThan;
    // 0x0400027C
    Sirenix.Serialization.Utilities.Operator GreaterThan;
    // 0x0400027D
    Sirenix.Serialization.Utilities.Operator LessThanOrEqual;
    // 0x0400027E
    Sirenix.Serialization.Utilities.Operator GreaterThanOrEqual;
    // 0x0400027F
    Sirenix.Serialization.Utilities.Operator Modulus;
    // 0x04000280
    Sirenix.Serialization.Utilities.Operator RightShift;
    // 0x04000281
    Sirenix.Serialization.Utilities.Operator LeftShift;
    // 0x04000282
    Sirenix.Serialization.Utilities.Operator BitwiseAnd;
    // 0x04000283
    Sirenix.Serialization.Utilities.Operator BitwiseOr;
    // 0x04000284
    Sirenix.Serialization.Utilities.Operator ExclusiveOr;
    // 0x04000285
    Sirenix.Serialization.Utilities.Operator BitwiseComplement;
    // 0x04000286
    Sirenix.Serialization.Utilities.Operator LogicalAnd;
    // 0x04000287
    Sirenix.Serialization.Utilities.Operator LogicalOr;
    // 0x04000288
    Sirenix.Serialization.Utilities.Operator LogicalNot;
  }
}

namespace Sirenix.Serialization.Utilities
{
  // token 0x020000EC
  internal sealed interface PathUtilities
  {
    // 0x060005AF  slot 65535  RVA 0x0423A0FC
    public static bool HasSubDirectory(System.IO.DirectoryInfo parentDir, System.IO.DirectoryInfo subDir);
  }
}

namespace Sirenix.Serialization.Utilities
{
  // token 0x020000ED
  internal sealed interface PropertyInfoExtensions
  {
    // 0x060005B0  slot 65535  RVA 0x04240870
    public static bool IsAutoProperty(System.Reflection.PropertyInfo propInfo, bool allowVirtual);
    // 0x060005B1  slot 65535  RVA 0x04240A80
    public static bool IsAliasProperty(System.Reflection.PropertyInfo propertyInfo);
    // 0x060005B2  slot 65535  RVA 0x04240AE0
    public static System.Reflection.PropertyInfo DeAliasProperty(System.Reflection.PropertyInfo propertyInfo, bool throwOnNotAliased);
  }
}

namespace Sirenix.Serialization.Utilities
{
  // token 0x020000EE
  internal sealed interface StringExtensions
  {
    // 0x060005B3  slot 65535  RVA 0x03BC0BB4
    public static string ToTitleCase(string input);
    // 0x060005B4  slot 65535  RVA 0x03BC0D74
    public static bool IsNullOrWhitespace(string str);
  }
}

  // token 0x020000F0
  private sealed class <>c__37`1
  {
    // 0x040002A1
    <T> <>9;
    // 0x040002A2
    System.Func<T, T, bool> <>9__37_0;
    // 0x040002A3
    System.Func<T, T, bool> <>9__37_1;
    // 0x060005F7  slot 65535  no body
    private static void .cctor();
    // 0x060005F8  slot 65535  no body
    public void .ctor();
    // 0x060005F9  slot 65535  no body
    internal bool <GetEqualityComparerDelegate>b__37_0(T a, T b);
    // 0x060005FA  slot 65535  no body
    internal bool <GetEqualityComparerDelegate>b__37_1(T a, T b);
  }

  // token 0x020000F1
  private sealed class <>c__DisplayClass31_0
  {
    // 0x040002A4
    System.Reflection.MethodInfo method;
    // 0x060005FB  slot 65535  RVA 0x04DF80B8
    public void .ctor();
    // 0x060005FC  slot 65535  RVA 0x04DF80C0
    internal object <GetCastMethodDelegate>b__0(object obj);
  }

  // token 0x020000F2
  private sealed class <>c__DisplayClass47_0
  {
    // 0x040002A5
    string methodName;
    // 0x060005FD  slot 65535  RVA 0x04DF817C
    public void .ctor();
    // 0x060005FE  slot 65535  RVA 0x04DF8184
    internal bool <GetOperatorMethod>b__0(System.Reflection.MethodInfo m);
  }

  // token 0x020000F3
  private sealed class <>c__DisplayClass48_0
  {
    // 0x040002A6
    string methodName;
    // 0x060005FF  slot 65535  RVA 0x04DF81C4
    public void .ctor();
    // 0x06000600  slot 65535  RVA 0x04DF81CC
    internal bool <GetOperatorMethods>b__0(System.Reflection.MethodInfo x);
  }

  // token 0x020000F4
  private sealed class <GetAllMembers>d__49
  {
    // 0x040002A7
    int <>1__state;
    // 0x040002A8
    System.Reflection.MemberInfo <>2__current;
    // 0x040002A9
    int <>l__initialThreadId;
    // 0x040002AA
    System.Type type;
    // 0x040002AB
    System.Type <>3__type;
    // 0x040002AC
    System.Reflection.BindingFlags flags;
    // 0x040002AD
    System.Reflection.BindingFlags <>3__flags;
    // 0x040002AE
    System.Type <currentType>5__2;
    // 0x040002AF
    System.Reflection.MemberInfo[] <>7__wrap2;
    // 0x040002B0
    int <>7__wrap3;
    // 0x06000601  slot 65535  RVA 0x04DF820C
    public void .ctor(int <>1__state);
    // 0x06000602  slot 7  RVA 0x04DF8244
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000603  slot 8  RVA 0x04DF8248
    private virtual sealed bool MoveNext();
    // 0x06000604  slot 6  RVA 0x04DF8424
    private virtual sealed System.Reflection.MemberInfo System.Collections.Generic.IEnumerator<System.Reflection.MemberInfo>.get_Current();
    // 0x06000605  slot 10  RVA 0x04DF842C
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000606  slot 9  RVA 0x04DF846C
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x06000607  slot 4  RVA 0x04DF8474
    private virtual sealed System.Collections.Generic.IEnumerator<System.Reflection.MemberInfo> System.Collections.Generic.IEnumerable<System.Reflection.MemberInfo>.GetEnumerator();
    // 0x06000608  slot 5  RVA 0x04DF8524
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x17000067
    public T System.Collections.Generic.IEnumerator<System.Reflection.MemberInfo>.Current { get; set; }
    // 0x17000068
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x020000F5
  private sealed class <GetAllMembers>d__50
  {
    // 0x040002B1
    int <>1__state;
    // 0x040002B2
    System.Reflection.MemberInfo <>2__current;
    // 0x040002B3
    int <>l__initialThreadId;
    // 0x040002B4
    System.Type type;
    // 0x040002B5
    System.Type <>3__type;
    // 0x040002B6
    System.Reflection.BindingFlags flags;
    // 0x040002B7
    System.Reflection.BindingFlags <>3__flags;
    // 0x040002B8
    string name;
    // 0x040002B9
    string <>3__name;
    // 0x040002BA
    System.Collections.Generic.IEnumerator<System.Reflection.MemberInfo> <>7__wrap1;
    // 0x06000609  slot 65535  RVA 0x04DF8528
    public void .ctor(int <>1__state);
    // 0x0600060A  slot 7  RVA 0x04DF8560
    private virtual sealed void System.IDisposable.Dispose();
    // 0x0600060B  slot 8  RVA 0x04DF8638
    private virtual sealed bool MoveNext();
    // 0x0600060C  slot 65535  RVA 0x04DF857C
    private void <>m__Finally1();
    // 0x0600060D  slot 6  RVA 0x04DF8930
    private virtual sealed System.Reflection.MemberInfo System.Collections.Generic.IEnumerator<System.Reflection.MemberInfo>.get_Current();
    // 0x0600060E  slot 10  RVA 0x04DF8938
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x0600060F  slot 9  RVA 0x04DF8978
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x06000610  slot 4  RVA 0x04DF8980
    private virtual sealed System.Collections.Generic.IEnumerator<System.Reflection.MemberInfo> System.Collections.Generic.IEnumerable<System.Reflection.MemberInfo>.GetEnumerator();
    // 0x06000611  slot 5  RVA 0x04DF8A38
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x17000069
    public T System.Collections.Generic.IEnumerator<System.Reflection.MemberInfo>.Current { get; set; }
    // 0x1700006A
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x020000F6
  private sealed class <GetAllMembers>d__51`1
  {
    // 0x040002BB
    int <>1__state;
    // 0x040002BC
    T <>2__current;
    // 0x040002BD
    int <>l__initialThreadId;
    // 0x040002BE
    System.Type type;
    // 0x040002BF
    System.Type <>3__type;
    // 0x040002C0
    System.Reflection.BindingFlags flags;
    // 0x040002C1
    System.Reflection.BindingFlags <>3__flags;
    // 0x040002C2
    System.Type <currentType>5__2;
    // 0x040002C3
    System.Reflection.MemberInfo[] <>7__wrap2;
    // 0x040002C4
    int <>7__wrap3;
    // 0x06000612  slot 65535  no body
    public void .ctor(int <>1__state);
    // 0x06000613  slot 7  no body
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000614  slot 8  no body
    private virtual sealed bool MoveNext();
    // 0x06000615  slot 6  no body
    private virtual sealed T System.Collections.Generic.IEnumerator<T>.get_Current();
    // 0x06000616  slot 10  no body
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000617  slot 9  no body
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x06000618  slot 4  no body
    private virtual sealed System.Collections.Generic.IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator();
    // 0x06000619  slot 5  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x1700006B
    public T System.Collections.Generic.IEnumerator<T>.Current { get; set; }
    // 0x1700006C
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x020000F7
  private sealed class <GetBaseClasses>d__55
  {
    // 0x040002C5
    int <>1__state;
    // 0x040002C6
    System.Type <>2__current;
    // 0x040002C7
    int <>l__initialThreadId;
    // 0x040002C8
    System.Type type;
    // 0x040002C9
    System.Type <>3__type;
    // 0x040002CA
    bool includeSelf;
    // 0x040002CB
    bool <>3__includeSelf;
    // 0x040002CC
    System.Type <current>5__2;
    // 0x0600061A  slot 65535  RVA 0x04DF8A3C
    public void .ctor(int <>1__state);
    // 0x0600061B  slot 7  RVA 0x04DF8A74
    private virtual sealed void System.IDisposable.Dispose();
    // 0x0600061C  slot 8  RVA 0x04DF8A78
    private virtual sealed bool MoveNext();
    // 0x0600061D  slot 6  RVA 0x04DF8C30
    private virtual sealed System.Type System.Collections.Generic.IEnumerator<System.Type>.get_Current();
    // 0x0600061E  slot 10  RVA 0x04DF8C38
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x0600061F  slot 9  RVA 0x04DF8C78
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x06000620  slot 4  RVA 0x04DF8C80
    private virtual sealed System.Collections.Generic.IEnumerator<System.Type> System.Collections.Generic.IEnumerable<System.Type>.GetEnumerator();
    // 0x06000621  slot 5  RVA 0x04DF8D30
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x1700006D
    public T System.Collections.Generic.IEnumerator<System.Type>.Current { get; set; }
    // 0x1700006E
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x020000F8
  private sealed class <GetCustomAttributes>d__64`1
  {
    // 0x040002CD
    int <>1__state;
    // 0x040002CE
    T <>2__current;
    // 0x040002CF
    int <>l__initialThreadId;
    // 0x040002D0
    System.Type type;
    // 0x040002D1
    System.Type <>3__type;
    // 0x040002D2
    bool inherit;
    // 0x040002D3
    bool <>3__inherit;
    // 0x040002D4
    object[] <attrs>5__2;
    // 0x040002D5
    int <i>5__3;
    // 0x06000622  slot 65535  no body
    public void .ctor(int <>1__state);
    // 0x06000623  slot 7  no body
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000624  slot 8  no body
    private virtual sealed bool MoveNext();
    // 0x06000625  slot 6  no body
    private virtual sealed T System.Collections.Generic.IEnumerator<T>.get_Current();
    // 0x06000626  slot 10  no body
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000627  slot 9  no body
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x06000628  slot 4  no body
    private virtual sealed System.Collections.Generic.IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator();
    // 0x06000629  slot 5  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x1700006F
    public T System.Collections.Generic.IEnumerator<T>.Current { get; set; }
    // 0x17000070
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace Sirenix.Serialization.Utilities
{
  // token 0x020000EF
  internal sealed interface TypeExtensions
  {
    // 0x04000289
    System.Func<float, float, bool> FloatEqualityComparerFunc;
    // 0x0400028A
    System.Func<double, double, bool> DoubleEqualityComparerFunc;
    // 0x0400028B
    System.Func<UnityEngine.Quaternion, UnityEngine.Quaternion, bool> QuaternionEqualityComparerFunc;
    // 0x0400028C
    object GenericConstraintsSatisfaction_LOCK;
    // 0x0400028D
    System.Collections.Generic.Dictionary<System.Type, System.Type> GenericConstraintsSatisfactionInferredParameters;
    // 0x0400028E
    System.Collections.Generic.Dictionary<System.Type, System.Type> GenericConstraintsSatisfactionResolvedMap;
    // 0x0400028F
    System.Collections.Generic.HashSet<System.Type> GenericConstraintsSatisfactionProcessedParams;
    // 0x04000290
    System.Collections.Generic.HashSet<System.Type> GenericConstraintsSatisfactionTypesToCheck;
    // 0x04000291
    System.Collections.Generic.List<System.Type> GenericConstraintsSatisfactionTypesToCheck_ToAdd;
    // 0x04000292
    System.Type GenericListInterface;
    // 0x04000293
    System.Type GenericCollectionInterface;
    // 0x04000294
    object WeaklyTypedTypeCastDelegates_LOCK;
    // 0x04000295
    object StronglyTypedTypeCastDelegates_LOCK;
    // 0x04000296
    Sirenix.Serialization.Utilities.DoubleLookupDictionary<System.Type, System.Type, System.Func<object, object>> WeaklyTypedTypeCastDelegates;
    // 0x04000297
    Sirenix.Serialization.Utilities.DoubleLookupDictionary<System.Type, System.Type, System.Delegate> StronglyTypedTypeCastDelegates;
    // 0x04000298
    System.Type[] TwoLengthTypeArray_Cached;
    // 0x04000299
    System.Collections.Generic.Stack<System.Type> GenericArgumentsContainsTypes_ArgsToCheckCached;
    // 0x0400029A
    System.Collections.Generic.HashSet<string> ReservedCSharpKeywords;
    // 0x0400029B
    System.Collections.Generic.Dictionary<string, string> TypeNameAlternatives;
    // 0x0400029C
    object CachedNiceNames_LOCK;
    // 0x0400029D
    System.Collections.Generic.Dictionary<System.Type, string> CachedNiceNames;
    // 0x0400029E
    System.Type VoidPointerType;
    // 0x0400029F
    System.Collections.Generic.Dictionary<System.Type, System.Collections.Generic.HashSet<System.Type>> PrimitiveImplicitCasts;
    // 0x040002A0
    System.Collections.Generic.HashSet<System.Type> ExplicitCastIntegrals;
    // 0x060005B5  slot 65535  RVA 0x03BC1A4C
    private static string GetCachedNiceName(System.Type type);
    // 0x060005B6  slot 65535  RVA 0x03BC1C1C
    private static string CreateNiceName(System.Type type);
    // 0x060005B7  slot 65535  RVA 0x03BC2450
    internal static bool HasCastDefined(System.Type from, System.Type to, bool requireImplicitCast);
    // 0x060005B8  slot 65535  RVA 0x03BC3384
    public static bool IsValidIdentifier(string identifier);
    // 0x060005B9  slot 65535  RVA 0x03BC35AC
    private static bool IsValidIdentifierStartCharacter(char c);
    // 0x060005BA  slot 65535  RVA 0x03BC3648
    private static bool IsValidIdentifierPartCharacter(char c);
    // 0x060005BB  slot 65535  RVA 0x03BC2964
    public static bool IsCastableTo(System.Type from, System.Type to, bool requireImplicitCast);
    // 0x060005BC  slot 65535  RVA 0x03BC36F8
    public static System.Func<object, object> GetCastMethodDelegate(System.Type from, System.Type to, bool requireImplicitCast);
    // 0x060005BD  slot 65535  no body
    public static System.Func<TFrom, TTo> GetCastMethodDelegate(bool requireImplicitCast);
    // 0x060005BE  slot 65535  RVA 0x03BC2B14
    public static System.Reflection.MethodInfo GetCastMethod(System.Type from, System.Type to, bool requireImplicitCast);
    // 0x060005BF  slot 65535  RVA 0x03BC39B4
    private static bool FloatEqualityComparer(float a, float b);
    // 0x060005C0  slot 65535  RVA 0x03BC3A00
    private static bool DoubleEqualityComparer(double a, double b);
    // 0x060005C1  slot 65535  RVA 0x03BC3AB0
    private static bool QuaternionEqualityComparer(UnityEngine.Quaternion a, UnityEngine.Quaternion b);
    // 0x060005C2  slot 65535  no body
    public static System.Func<T, T, bool> GetEqualityComparerDelegate();
    // 0x060005C3  slot 65535  no body
    public static T GetAttribute(System.Type type, bool inherit);
    // 0x060005C4  slot 65535  RVA 0x03BC3AE0
    public static bool ImplementsOrInherits(System.Type type, System.Type to);
    // 0x060005C5  slot 65535  RVA 0x03BC3B0C
    public static bool ImplementsOpenGenericType(System.Type candidateType, System.Type openGenericType);
    // 0x060005C6  slot 65535  RVA 0x03BC3BC4
    public static bool ImplementsOpenGenericInterface(System.Type candidateType, System.Type openGenericInterfaceType);
    // 0x060005C7  slot 65535  RVA 0x03BC3D54
    public static bool ImplementsOpenGenericClass(System.Type candidateType, System.Type openGenericType);
    // 0x060005C8  slot 65535  RVA 0x03BC3EA4
    public static System.Type[] GetArgumentsOfInheritedOpenGenericType(System.Type candidateType, System.Type openGenericType);
    // 0x060005C9  slot 65535  RVA 0x03BC4260
    public static System.Type[] GetArgumentsOfInheritedOpenGenericClass(System.Type candidateType, System.Type openGenericType);
    // 0x060005CA  slot 65535  RVA 0x03BC3F5C
    public static System.Type[] GetArgumentsOfInheritedOpenGenericInterface(System.Type candidateType, System.Type openGenericInterfaceType);
    // 0x060005CB  slot 65535  RVA 0x03BC43C4
    public static System.Reflection.MethodInfo GetOperatorMethod(System.Type type, Sirenix.Serialization.Utilities.Operator op, System.Type leftOperand, System.Type rightOperand);
    // 0x060005CC  slot 65535  RVA 0x03BC4B08
    public static System.Reflection.MethodInfo GetOperatorMethod(System.Type type, Sirenix.Serialization.Utilities.Operator op);
    // 0x060005CD  slot 65535  RVA 0x03BC4E98
    public static System.Reflection.MethodInfo[] GetOperatorMethods(System.Type type, Sirenix.Serialization.Utilities.Operator op);
    // 0x060005CE  slot 65535  RVA 0x03BC5244
    public static System.Collections.Generic.IEnumerable<System.Reflection.MemberInfo> GetAllMembers(System.Type type, System.Reflection.BindingFlags flags);
    // 0x060005CF  slot 65535  RVA 0x03BC52C0
    public static System.Collections.Generic.IEnumerable<System.Reflection.MemberInfo> GetAllMembers(System.Type type, string name, System.Reflection.BindingFlags flags);
    // 0x060005D0  slot 65535  no body
    public static System.Collections.Generic.IEnumerable<T> GetAllMembers(System.Type type, System.Reflection.BindingFlags flags);
    // 0x060005D1  slot 65535  RVA 0x03BC5344
    public static System.Type GetGenericBaseType(System.Type type, System.Type baseType);
    // 0x060005D2  slot 65535  RVA 0x03BC53C0
    public static System.Type GetGenericBaseType(System.Type type, System.Type baseType, int depthCount);
    // 0x060005D3  slot 65535  RVA 0x03BC5878
    public static System.Collections.Generic.IEnumerable<System.Type> GetBaseTypes(System.Type type, bool includeSelf);
    // 0x060005D4  slot 65535  RVA 0x03BC59BC
    public static System.Collections.Generic.IEnumerable<System.Type> GetBaseClasses(System.Type type, bool includeSelf);
    // 0x060005D5  slot 65535  RVA 0x03BC2364
    private static string TypeNameGauntlet(System.Type type);
    // 0x060005D6  slot 65535  RVA 0x03BC206C
    public static string GetNiceName(System.Type type);
    // 0x060005D7  slot 65535  RVA 0x03BC5A3C
    public static string GetNiceFullName(System.Type type);
    // 0x060005D8  slot 65535  RVA 0x03BC5B90
    public static string GetCompilableNiceName(System.Type type);
    // 0x060005D9  slot 65535  RVA 0x03BC5C78
    public static string GetCompilableNiceFullName(System.Type type);
    // 0x060005DA  slot 65535  no body
    public static T GetCustomAttribute(System.Type type, bool inherit);
    // 0x060005DB  slot 65535  no body
    public static T GetCustomAttribute(System.Type type);
    // 0x060005DC  slot 65535  no body
    public static System.Collections.Generic.IEnumerable<T> GetCustomAttributes(System.Type type);
    // 0x060005DD  slot 65535  no body
    public static System.Collections.Generic.IEnumerable<T> GetCustomAttributes(System.Type type, bool inherit);
    // 0x060005DE  slot 65535  no body
    public static bool IsDefined(System.Type type);
    // 0x060005DF  slot 65535  no body
    public static bool IsDefined(System.Type type, bool inherit);
    // 0x060005E0  slot 65535  no body
    public static bool InheritsFrom(System.Type type);
    // 0x060005E1  slot 65535  RVA 0x03BC2178
    public static bool InheritsFrom(System.Type type, System.Type baseType);
    // 0x060005E2  slot 65535  RVA 0x03BC5D60
    public static int GetInheritanceDistance(System.Type type, System.Type baseType);
    // 0x060005E3  slot 65535  RVA 0x03BC61E8
    public static bool HasParamaters(System.Reflection.MethodInfo methodInfo, System.Collections.Generic.IList<System.Type> paramTypes, bool inherit);
    // 0x060005E4  slot 65535  RVA 0x03BC64D8
    public static System.Type GetReturnType(System.Reflection.MemberInfo memberInfo);
    // 0x060005E5  slot 65535  RVA 0x03BC66F0
    public static object GetMemberValue(System.Reflection.MemberInfo member, object obj);
    // 0x060005E6  slot 65535  RVA 0x03BC6874
    public static void SetMemberValue(System.Reflection.MemberInfo member, object obj, object value);
    // 0x060005E7  slot 65535  RVA 0x03BC6AC8
    public static bool TryInferGenericParameters(System.Type genericTypeDefinition, System.Type[] inferredParams, System.Type[] knownParameters);
    // 0x060005E8  slot 65535  RVA 0x03BC7C7C
    public static bool AreGenericConstraintsSatisfiedBy(System.Type genericType, System.Type[] parameters);
    // 0x060005E9  slot 65535  RVA 0x03BC8060
    public static bool AreGenericConstraintsSatisfiedBy(System.Reflection.MethodBase genericMethod, System.Type[] parameters);
    // 0x060005EA  slot 65535  RVA 0x03BC7E08
    public static bool AreGenericConstraintsSatisfiedBy(System.Type[] definitions, System.Type[] parameters);
    // 0x060005EB  slot 65535  RVA 0x03BC8B14
    public static bool GenericParameterIsFulfilledBy(System.Type genericParameterDefinition, System.Type parameterType);
    // 0x060005EC  slot 65535  RVA 0x03BC81C0
    private static bool GenericParameterIsFulfilledBy(System.Type genericParameterDefinition, System.Type parameterType, System.Collections.Generic.Dictionary<System.Type, System.Type> resolvedMap, System.Collections.Generic.HashSet<System.Type> processedParams);
    // 0x060005ED  slot 65535  RVA 0x03BC8C98
    public static string GetGenericConstraintsString(System.Type type, bool useFullTypeNames);
    // 0x060005EE  slot 65535  RVA 0x03BC8F58
    public static string GetGenericParameterConstraintsString(System.Type type, bool useFullTypeNames);
    // 0x060005EF  slot 65535  RVA 0x03BC9424
    public static bool GenericArgumentsContainsTypes(System.Type type, System.Type[] types);
    // 0x060005F0  slot 65535  RVA 0x03BC7A58
    public static bool IsFullyConstructedGenericType(System.Type type);
    // 0x060005F1  slot 65535  RVA 0x03BC99F8
    public static bool IsNullableType(System.Type type);
    // 0x060005F2  slot 65535  RVA 0x03BC9A5C
    public static ulong GetEnumBitmask(object value, System.Type enumType);
    // 0x060005F3  slot 65535  RVA 0x03BC9C80
    public static System.Type[] SafeGetTypes(System.Reflection.Assembly assembly);
    // 0x060005F4  slot 65535  RVA 0x03BC9D70
    public static bool SafeIsDefined(System.Reflection.Assembly assembly, System.Type attribute, bool inherit);
    // 0x060005F5  slot 65535  RVA 0x03BC9E1C
    public static object[] SafeGetCustomAttributes(System.Reflection.Assembly assembly, System.Type type, bool inherit);
    // 0x060005F6  slot 65535  RVA 0x03BC9ED8
    private static void .cctor();
  }
}

namespace Sirenix.Serialization.Utilities
{
  // token 0x020000F9
  internal sealed interface UnityExtensions
  {
    // 0x040002D6
    Sirenix.Serialization.Utilities.ValueGetter<UnityEngine.Object, System.IntPtr> UnityObjectCachedPtrFieldGetter;
    // 0x0600062A  slot 65535  RVA 0x03BCE4A4
    private static void .cctor();
    // 0x0600062B  slot 65535  RVA 0x03BCE5D4
    public static bool SafeIsUnityNull(UnityEngine.Object obj);
  }
}

namespace Sirenix.Serialization.Utilities
{
  // token 0x020000FA
  public interface ICache
  {
    // 0x0600062C  slot 0  no body
    public virtual object get_Value();
    // 0x17000071
    public T Value { get; set; }
  }
}

namespace Sirenix.Serialization.Utilities
{
  // token 0x020000FB
  public sealed class Cache`1
  {
    // 0x040002D7
    bool IsNotificationReceiver;
    // 0x040002D8
    object[] FreeValues;
    // 0x040002D9
    bool isFree;
    // 0x040002DA
    int THREAD_LOCK_TOKEN;
    // 0x040002DB
    int maxCacheSize;
    // 0x040002DC
    T Value;
    // 0x0600062D  slot 65535  no body
    public static int get_MaxCacheSize();
    // 0x0600062E  slot 65535  no body
    public static void set_MaxCacheSize(int value);
    // 0x0600062F  slot 65535  no body
    private void .ctor();
    // 0x06000630  slot 65535  no body
    public bool get_IsFree();
    // 0x06000631  slot 4  no body
    private virtual sealed object Sirenix.Serialization.Utilities.ICache.get_Value();
    // 0x06000632  slot 65535  no body
    public static Sirenix.Serialization.Utilities.Cache<T> Claim();
    // 0x06000633  slot 65535  no body
    public static void Release(Sirenix.Serialization.Utilities.Cache<T> cache);
    // 0x06000634  slot 65535  no body
    public static T op_Implicit(Sirenix.Serialization.Utilities.Cache<T> cache);
    // 0x06000635  slot 65535  no body
    public void Release();
    // 0x06000636  slot 5  no body
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000637  slot 65535  no body
    private static void .cctor();
    // 0x17000072
    public T MaxCacheSize { get; set; }
    // 0x17000073
    public T IsFree { get; set; }
    // 0x17000074
    public T Sirenix.Serialization.Utilities.ICache.Value { get; set; }
  }
}

namespace Sirenix.Serialization.Utilities
{
  // token 0x020000FC
  internal class DoubleLookupDictionary`3 : System.Collections.Generic.Dictionary<TFirstKey, System.Collections.Generic.Dictionary<TSecondKey, TValue>>
  {
    // 0x040002DD
    System.Collections.Generic.IEqualityComparer<TSecondKey> secondKeyComparer;
    // 0x06000638  slot 65535  no body
    public void .ctor();
    // 0x06000639  slot 65535  no body
    public void .ctor(System.Collections.Generic.IEqualityComparer<TFirstKey> firstKeyComparer, System.Collections.Generic.IEqualityComparer<TSecondKey> secondKeyComparer);
    // 0x0600063A  slot 65535  no body
    public System.Collections.Generic.Dictionary<TSecondKey, TValue> get_Item(TFirstKey firstKey);
    // 0x0600063B  slot 65535  no body
    public int InnerCount(TFirstKey firstKey);
    // 0x0600063C  slot 65535  no body
    public int TotalInnerCount();
    // 0x0600063D  slot 65535  no body
    public bool ContainsKeys(TFirstKey firstKey, TSecondKey secondKey);
    // 0x0600063E  slot 65535  no body
    public bool TryGetInnerValue(TFirstKey firstKey, TSecondKey secondKey, TValue value);
    // 0x0600063F  slot 65535  no body
    public TValue AddInner(TFirstKey firstKey, TSecondKey secondKey, TValue value);
    // 0x06000640  slot 65535  no body
    public bool RemoveInner(TFirstKey firstKey, TSecondKey secondKey);
    // 0x06000641  slot 65535  no body
    public void RemoveWhere(System.Func<TValue, bool> predicate);
    // 0x17000075
    public T Item { get; set; }
  }
}

namespace Sirenix.Serialization.Utilities
{
  // token 0x020000FD
  internal sealed class WeakValueGetter : System.MulticastDelegate
  {
    // 0x06000642  slot 65535  RVA 0x04DF547C
    public void .ctor(object object, System.IntPtr method);
    // 0x06000643  slot 13  RVA 0x04DF54DC
    public virtual object Invoke(object instance);
    // 0x06000644  slot 14  RVA 0x04DF5714
    public virtual System.IAsyncResult BeginInvoke(object instance, System.AsyncCallback callback, object object);
    // 0x06000645  slot 15  RVA 0x04DF573C
    public virtual object EndInvoke(object instance, System.IAsyncResult result);
  }
}

namespace Sirenix.Serialization.Utilities
{
  // token 0x020000FE
  internal sealed class WeakValueSetter : System.MulticastDelegate
  {
    // 0x06000646  slot 65535  RVA 0x04DF5764
    public void .ctor(object object, System.IntPtr method);
    // 0x06000647  slot 13  RVA 0x04DF57C4
    public virtual void Invoke(object instance, object value);
    // 0x06000648  slot 14  RVA 0x04DF5A0C
    public virtual System.IAsyncResult BeginInvoke(object instance, object value, System.AsyncCallback callback, object object);
    // 0x06000649  slot 15  RVA 0x04DF5A40
    public virtual void EndInvoke(object instance, System.IAsyncResult result);
  }
}

namespace Sirenix.Serialization.Utilities
{
  // token 0x020000FF
  internal sealed class WeakValueGetter`1 : System.MulticastDelegate
  {
    // 0x0600064A  slot 65535  no body
    public void .ctor(object object, System.IntPtr method);
    // 0x0600064B  slot 13  no body
    public virtual FieldType Invoke(object instance);
    // 0x0600064C  slot 14  no body
    public virtual System.IAsyncResult BeginInvoke(object instance, System.AsyncCallback callback, object object);
    // 0x0600064D  slot 15  no body
    public virtual FieldType EndInvoke(object instance, System.IAsyncResult result);
  }
}

namespace Sirenix.Serialization.Utilities
{
  // token 0x02000100
  internal sealed class WeakValueSetter`1 : System.MulticastDelegate
  {
    // 0x0600064E  slot 65535  no body
    public void .ctor(object object, System.IntPtr method);
    // 0x0600064F  slot 13  no body
    public virtual void Invoke(object instance, FieldType value);
    // 0x06000650  slot 14  no body
    public virtual System.IAsyncResult BeginInvoke(object instance, FieldType value, System.AsyncCallback callback, object object);
    // 0x06000651  slot 15  no body
    public virtual void EndInvoke(object instance, System.IAsyncResult result);
  }
}

namespace Sirenix.Serialization.Utilities
{
  // token 0x02000101
  internal sealed class ValueGetter`2 : System.MulticastDelegate
  {
    // 0x06000652  slot 65535  no body
    public void .ctor(object object, System.IntPtr method);
    // 0x06000653  slot 13  no body
    public virtual FieldType Invoke(InstanceType instance);
    // 0x06000654  slot 14  no body
    public virtual System.IAsyncResult BeginInvoke(InstanceType instance, System.AsyncCallback callback, object object);
    // 0x06000655  slot 15  no body
    public virtual FieldType EndInvoke(InstanceType instance, System.IAsyncResult result);
  }
}

namespace Sirenix.Serialization.Utilities
{
  // token 0x02000102
  internal sealed class ValueSetter`2 : System.MulticastDelegate
  {
    // 0x06000656  slot 65535  no body
    public void .ctor(object object, System.IntPtr method);
    // 0x06000657  slot 13  no body
    public virtual void Invoke(InstanceType instance, FieldType value);
    // 0x06000658  slot 14  no body
    public virtual System.IAsyncResult BeginInvoke(InstanceType instance, FieldType value, System.AsyncCallback callback, object object);
    // 0x06000659  slot 15  no body
    public virtual void EndInvoke(InstanceType instance, System.IAsyncResult result);
  }
}

  // token 0x02000104
  public sealed class InstanceRefMethodCaller`1 : System.MulticastDelegate
  {
    // 0x06000678  slot 65535  no body
    public void .ctor(object object, System.IntPtr method);
    // 0x06000679  slot 13  no body
    public virtual void Invoke(InstanceType instance);
    // 0x0600067A  slot 14  no body
    public virtual System.IAsyncResult BeginInvoke(InstanceType instance, System.AsyncCallback callback, object object);
    // 0x0600067B  slot 15  no body
    public virtual void EndInvoke(InstanceType instance, System.IAsyncResult result);
  }

  // token 0x02000105
  public sealed class InstanceRefMethodCaller`2 : System.MulticastDelegate
  {
    // 0x0600067C  slot 65535  no body
    public void .ctor(object object, System.IntPtr method);
    // 0x0600067D  slot 13  no body
    public virtual void Invoke(InstanceType instance, TArg1 arg1);
    // 0x0600067E  slot 14  no body
    public virtual System.IAsyncResult BeginInvoke(InstanceType instance, TArg1 arg1, System.AsyncCallback callback, object object);
    // 0x0600067F  slot 15  no body
    public virtual void EndInvoke(InstanceType instance, System.IAsyncResult result);
  }

  // token 0x02000106
  private sealed class <>c__DisplayClass10_0
  {
    // 0x040002DF
    System.Reflection.FieldInfo fieldInfo;
    // 0x06000680  slot 65535  RVA 0x04DF6778
    public void .ctor();
    // 0x06000681  slot 65535  RVA 0x04DF6780
    internal object <CreateWeakInstanceFieldGetter>b__0(object classInstance);
  }

  // token 0x02000107
  private sealed class <>c__DisplayClass11_0`2
  {
    // 0x040002E0
    System.Reflection.FieldInfo fieldInfo;
    // 0x06000682  slot 65535  no body
    public void .ctor();
    // 0x06000683  slot 65535  no body
    internal void <CreateInstanceFieldSetter>b__0(InstanceType classInstance, FieldType value);
  }

  // token 0x02000108
  private sealed class <>c__DisplayClass12_0`1
  {
    // 0x040002E1
    System.Reflection.FieldInfo fieldInfo;
    // 0x06000684  slot 65535  no body
    public void .ctor();
    // 0x06000685  slot 65535  no body
    internal void <CreateWeakInstanceFieldSetter>b__0(object classInstance, FieldType value);
  }

  // token 0x02000109
  private sealed class <>c__DisplayClass13_0
  {
    // 0x040002E2
    System.Reflection.FieldInfo fieldInfo;
    // 0x06000686  slot 65535  RVA 0x04DF67A8
    public void .ctor();
    // 0x06000687  slot 65535  RVA 0x04DF67B0
    internal void <CreateWeakInstanceFieldSetter>b__0(object classInstance, object value);
  }

  // token 0x0200010A
  private sealed class <>c__DisplayClass14_0
  {
    // 0x040002E3
    System.Reflection.PropertyInfo propertyInfo;
    // 0x06000688  slot 65535  RVA 0x04DF67D0
    public void .ctor();
    // 0x06000689  slot 65535  RVA 0x04DF67D8
    internal object <CreateWeakInstancePropertyGetter>b__0(object classInstance);
  }

  // token 0x0200010B
  private sealed class <>c__DisplayClass15_0
  {
    // 0x040002E4
    System.Reflection.PropertyInfo propertyInfo;
    // 0x0600068A  slot 65535  RVA 0x04DF6804
    public void .ctor();
    // 0x0600068B  slot 65535  RVA 0x04DF680C
    internal void <CreateWeakInstancePropertySetter>b__0(object classInstance, object value);
  }

  // token 0x0200010C
  private sealed class <>c__DisplayClass16_0`1
  {
    // 0x040002E5
    System.Reflection.PropertyInfo propertyInfo;
    // 0x0600068C  slot 65535  no body
    public void .ctor();
    // 0x0600068D  slot 65535  no body
    internal void <CreateStaticPropertySetter>b__0(PropType value);
  }

  // token 0x0200010D
  private sealed class <>c__DisplayClass17_0`1
  {
    // 0x040002E6
    System.Reflection.PropertyInfo propertyInfo;
    // 0x0600068E  slot 65535  no body
    public void .ctor();
    // 0x0600068F  slot 65535  no body
    internal PropType <CreateStaticPropertyGetter>b__0();
  }

  // token 0x0200010E
  private sealed class <>c__DisplayClass18_0`2
  {
    // 0x040002E7
    System.Reflection.PropertyInfo propertyInfo;
    // 0x06000690  slot 65535  no body
    public void .ctor();
    // 0x06000691  slot 65535  no body
    internal void <CreateInstancePropertySetter>b__0(InstanceType classInstance, PropType value);
  }

  // token 0x0200010F
  private sealed class <>c__DisplayClass19_0`2
  {
    // 0x040002E8
    System.Reflection.PropertyInfo propertyInfo;
    // 0x06000692  slot 65535  no body
    public void .ctor();
    // 0x06000693  slot 65535  no body
    internal PropType <CreateInstancePropertyGetter>b__0(InstanceType classInstance);
  }

  // token 0x02000110
  private sealed class <>c__DisplayClass22_0`1
  {
    // 0x040002E9
    System.Reflection.MethodInfo methodInfo;
    // 0x06000694  slot 65535  no body
    public void .ctor();
    // 0x06000695  slot 65535  no body
    internal void <CreateWeakInstanceMethodCaller>b__0(object classInstance, TArg1 arg);
  }

  // token 0x02000111
  private sealed class <>c__DisplayClass23_0
  {
    // 0x040002EA
    System.Reflection.MethodInfo methodInfo;
    // 0x06000696  slot 65535  RVA 0x04DF6838
    public void .ctor();
    // 0x06000697  slot 65535  RVA 0x04DF6840
    internal void <CreateWeakInstanceMethodCaller>b__0(object classInstance);
  }

  // token 0x02000112
  private sealed class <>c__DisplayClass24_0`2
  {
    // 0x040002EB
    System.Reflection.MethodInfo methodInfo;
    // 0x06000698  slot 65535  no body
    public void .ctor();
    // 0x06000699  slot 65535  no body
    internal TResult <CreateWeakInstanceMethodCaller>b__0(object classInstance, TArg1 arg1);
  }

  // token 0x02000113
  private sealed class <>c__DisplayClass25_0`1
  {
    // 0x040002EC
    System.Reflection.MethodInfo methodInfo;
    // 0x0600069A  slot 65535  no body
    public void .ctor();
    // 0x0600069B  slot 65535  no body
    internal TResult <CreateWeakInstanceMethodCallerFunc>b__0(object classInstance);
  }

  // token 0x02000114
  private sealed class <>c__DisplayClass26_0`2
  {
    // 0x040002ED
    System.Reflection.MethodInfo methodInfo;
    // 0x0600069C  slot 65535  no body
    public void .ctor();
    // 0x0600069D  slot 65535  no body
    internal TResult <CreateWeakInstanceMethodCallerFunc>b__0(object classInstance, TArg arg);
  }

  // token 0x02000115
  private sealed class <>c__DisplayClass31_0`1
  {
    // 0x040002EE
    System.Reflection.MethodInfo methodInfo;
    // 0x0600069E  slot 65535  no body
    public void .ctor();
    // 0x0600069F  slot 65535  no body
    internal void <CreateInstanceRefMethodCaller>b__0(InstanceType instance);
  }

  // token 0x02000116
  private sealed class <>c__DisplayClass32_0`2
  {
    // 0x040002EF
    System.Reflection.MethodInfo methodInfo;
    // 0x060006A0  slot 65535  no body
    public void .ctor();
    // 0x060006A1  slot 65535  no body
    internal void <CreateInstanceRefMethodCaller>b__0(InstanceType instance, Arg1 arg1);
  }

  // token 0x02000117
  private sealed class <>c__DisplayClass4_0`1
  {
    // 0x040002F0
    System.Reflection.FieldInfo fieldInfo;
    // 0x060006A2  slot 65535  no body
    public void .ctor();
    // 0x060006A3  slot 65535  no body
    internal FieldType <CreateStaticFieldGetter>b__0();
  }

  // token 0x02000118
  private sealed class <>c__DisplayClass4_1`1
  {
    // 0x040002F1
    FieldType value;
    // 0x060006A4  slot 65535  no body
    public void .ctor();
    // 0x060006A5  slot 65535  no body
    internal FieldType <CreateStaticFieldGetter>b__1();
  }

  // token 0x02000119
  private sealed class <>c__DisplayClass5_0
  {
    // 0x040002F2
    System.Reflection.FieldInfo fieldInfo;
    // 0x060006A6  slot 65535  RVA 0x04DF6860
    public void .ctor();
    // 0x060006A7  slot 65535  RVA 0x04DF6868
    internal object <CreateWeakStaticFieldGetter>b__0();
  }

  // token 0x0200011A
  private sealed class <>c__DisplayClass6_0`1
  {
    // 0x040002F3
    System.Reflection.FieldInfo fieldInfo;
    // 0x060006A8  slot 65535  no body
    public void .ctor();
    // 0x060006A9  slot 65535  no body
    internal void <CreateStaticFieldSetter>b__0(FieldType value);
  }

  // token 0x0200011B
  private sealed class <>c__DisplayClass7_0
  {
    // 0x040002F4
    System.Reflection.FieldInfo fieldInfo;
    // 0x060006AA  slot 65535  RVA 0x04DF6890
    public void .ctor();
    // 0x060006AB  slot 65535  RVA 0x04DF6898
    internal void <CreateWeakStaticFieldSetter>b__0(object value);
  }

  // token 0x0200011C
  private sealed class <>c__DisplayClass8_0`2
  {
    // 0x040002F5
    System.Reflection.FieldInfo fieldInfo;
    // 0x060006AC  slot 65535  no body
    public void .ctor();
    // 0x060006AD  slot 65535  no body
    internal FieldType <CreateInstanceFieldGetter>b__0(InstanceType classInstance);
  }

  // token 0x0200011D
  private sealed class <>c__DisplayClass9_0`1
  {
    // 0x040002F6
    System.Reflection.FieldInfo fieldInfo;
    // 0x060006AE  slot 65535  no body
    public void .ctor();
    // 0x060006AF  slot 65535  no body
    internal FieldType <CreateWeakInstanceFieldGetter>b__0(object classInstance);
  }

namespace Sirenix.Serialization.Utilities
{
  // token 0x02000103
  internal sealed interface EmitUtilities
  {
    // 0x040002DE
    System.Reflection.Assembly EngineAssembly;
    // 0x0600065A  slot 65535  RVA 0x0387E270
    public static bool get_CanEmit();
    // 0x0600065B  slot 65535  RVA 0x0387E278
    private static bool EmitIsIllegalForMember(System.Reflection.MemberInfo member);
    // 0x0600065C  slot 65535  no body
    public static System.Func<FieldType> CreateStaticFieldGetter(System.Reflection.FieldInfo fieldInfo);
    // 0x0600065D  slot 65535  RVA 0x0387E384
    public static System.Func<object> CreateWeakStaticFieldGetter(System.Reflection.FieldInfo fieldInfo);
    // 0x0600065E  slot 65535  no body
    public static System.Action<FieldType> CreateStaticFieldSetter(System.Reflection.FieldInfo fieldInfo);
    // 0x0600065F  slot 65535  RVA 0x0387E62C
    public static System.Action<object> CreateWeakStaticFieldSetter(System.Reflection.FieldInfo fieldInfo);
    // 0x06000660  slot 65535  no body
    public static Sirenix.Serialization.Utilities.ValueGetter<InstanceType, FieldType> CreateInstanceFieldGetter(System.Reflection.FieldInfo fieldInfo);
    // 0x06000661  slot 65535  no body
    public static Sirenix.Serialization.Utilities.WeakValueGetter<FieldType> CreateWeakInstanceFieldGetter(System.Type instanceType, System.Reflection.FieldInfo fieldInfo);
    // 0x06000662  slot 65535  RVA 0x0387E7A0
    public static Sirenix.Serialization.Utilities.WeakValueGetter CreateWeakInstanceFieldGetter(System.Type instanceType, System.Reflection.FieldInfo fieldInfo);
    // 0x06000663  slot 65535  no body
    public static Sirenix.Serialization.Utilities.ValueSetter<InstanceType, FieldType> CreateInstanceFieldSetter(System.Reflection.FieldInfo fieldInfo);
    // 0x06000664  slot 65535  no body
    public static Sirenix.Serialization.Utilities.WeakValueSetter<FieldType> CreateWeakInstanceFieldSetter(System.Type instanceType, System.Reflection.FieldInfo fieldInfo);
    // 0x06000665  slot 65535  RVA 0x0387E96C
    public static Sirenix.Serialization.Utilities.WeakValueSetter CreateWeakInstanceFieldSetter(System.Type instanceType, System.Reflection.FieldInfo fieldInfo);
    // 0x06000666  slot 65535  RVA 0x0387EB38
    public static Sirenix.Serialization.Utilities.WeakValueGetter CreateWeakInstancePropertyGetter(System.Type instanceType, System.Reflection.PropertyInfo propertyInfo);
    // 0x06000667  slot 65535  RVA 0x0387ED98
    public static Sirenix.Serialization.Utilities.WeakValueSetter CreateWeakInstancePropertySetter(System.Type instanceType, System.Reflection.PropertyInfo propertyInfo);
    // 0x06000668  slot 65535  no body
    public static System.Action<PropType> CreateStaticPropertySetter(System.Reflection.PropertyInfo propertyInfo);
    // 0x06000669  slot 65535  no body
    public static System.Func<PropType> CreateStaticPropertyGetter(System.Reflection.PropertyInfo propertyInfo);
    // 0x0600066A  slot 65535  no body
    public static Sirenix.Serialization.Utilities.ValueSetter<InstanceType, PropType> CreateInstancePropertySetter(System.Reflection.PropertyInfo propertyInfo);
    // 0x0600066B  slot 65535  no body
    public static Sirenix.Serialization.Utilities.ValueGetter<InstanceType, PropType> CreateInstancePropertyGetter(System.Reflection.PropertyInfo propertyInfo);
    // 0x0600066C  slot 65535  no body
    public static System.Func<InstanceType, ReturnType> CreateMethodReturner(System.Reflection.MethodInfo methodInfo);
    // 0x0600066D  slot 65535  RVA 0x0387EFC0
    public static System.Action CreateStaticMethodCaller(System.Reflection.MethodInfo methodInfo);
    // 0x0600066E  slot 65535  no body
    public static System.Action<object, TArg1> CreateWeakInstanceMethodCaller(System.Reflection.MethodInfo methodInfo);
    // 0x0600066F  slot 65535  RVA 0x0387F1D4
    public static System.Action<object> CreateWeakInstanceMethodCaller(System.Reflection.MethodInfo methodInfo);
    // 0x06000670  slot 65535  no body
    public static System.Func<object, TArg1, TResult> CreateWeakInstanceMethodCaller(System.Reflection.MethodInfo methodInfo);
    // 0x06000671  slot 65535  no body
    public static System.Func<object, TResult> CreateWeakInstanceMethodCallerFunc(System.Reflection.MethodInfo methodInfo);
    // 0x06000672  slot 65535  no body
    public static System.Func<object, TArg, TResult> CreateWeakInstanceMethodCallerFunc(System.Reflection.MethodInfo methodInfo);
    // 0x06000673  slot 65535  no body
    public static System.Action<InstanceType> CreateInstanceMethodCaller(System.Reflection.MethodInfo methodInfo);
    // 0x06000674  slot 65535  no body
    public static System.Action<InstanceType, Arg1> CreateInstanceMethodCaller(System.Reflection.MethodInfo methodInfo);
    // 0x06000675  slot 65535  no body
    public static InstanceRefMethodCaller<InstanceType> CreateInstanceRefMethodCaller(System.Reflection.MethodInfo methodInfo);
    // 0x06000676  slot 65535  no body
    public static InstanceRefMethodCaller<InstanceType, Arg1> CreateInstanceRefMethodCaller(System.Reflection.MethodInfo methodInfo);
    // 0x06000677  slot 65535  RVA 0x0387F3F0
    private static void .cctor();
    // 0x17000076
    public T CanEmit { get; set; }
  }
}

namespace Sirenix.Serialization.Utilities
{
  // token 0x0200011E
  public class FastTypeComparer
  {
    // 0x040002F7
    Sirenix.Serialization.Utilities.FastTypeComparer Instance;
    // 0x060006B0  slot 4  RVA 0x0387F4BC
    public virtual sealed bool Equals(System.Type x, System.Type y);
    // 0x060006B1  slot 5  RVA 0x0387F54C
    public virtual sealed int GetHashCode(System.Type obj);
    // 0x060006B2  slot 65535  RVA 0x0387F56C
    public void .ctor();
    // 0x060006B3  slot 65535  RVA 0x0387F574
    private static void .cctor();
  }
}

namespace Sirenix.Serialization.Utilities
{
  // token 0x0200011F
  internal sealed interface Flags
  {
    // 0x040002F8
    System.Reflection.BindingFlags AnyVisibility;
    // 0x040002F9
    System.Reflection.BindingFlags InstancePublic;
    // 0x040002FA
    System.Reflection.BindingFlags InstancePrivate;
    // 0x040002FB
    System.Reflection.BindingFlags InstanceAnyVisibility;
    // 0x040002FC
    System.Reflection.BindingFlags StaticPublic;
    // 0x040002FD
    System.Reflection.BindingFlags StaticPrivate;
    // 0x040002FE
    System.Reflection.BindingFlags StaticAnyVisibility;
    // 0x040002FF
    System.Reflection.BindingFlags InstancePublicDeclaredOnly;
    // 0x04000300
    System.Reflection.BindingFlags InstancePrivateDeclaredOnly;
    // 0x04000301
    System.Reflection.BindingFlags InstanceAnyDeclaredOnly;
    // 0x04000302
    System.Reflection.BindingFlags StaticPublicDeclaredOnly;
    // 0x04000303
    System.Reflection.BindingFlags StaticPrivateDeclaredOnly;
    // 0x04000304
    System.Reflection.BindingFlags StaticAnyDeclaredOnly;
    // 0x04000305
    System.Reflection.BindingFlags StaticInstanceAnyVisibility;
    // 0x04000306
    System.Reflection.BindingFlags AllMembers;
  }
}

namespace Sirenix.Serialization.Utilities
{
  // token 0x02000120
  public interface ICacheNotificationReceiver
  {
    // 0x060006B4  slot 0  no body
    public virtual void OnFreed();
    // 0x060006B5  slot 1  no body
    public virtual void OnClaimed();
  }
}

namespace Sirenix.Serialization.Utilities
{
  // token 0x02000121
  internal interface IImmutableList
  {
  }
}

namespace Sirenix.Serialization.Utilities
{
  // token 0x02000122
  internal interface IImmutableList`1
  {
    // 0x060006B6  slot 0  no body
    public virtual T get_Item(int index);
    // 0x17000077
    public T Item { get; set; }
  }
}

  // token 0x02000124
  private sealed class <System-Collections-Generic-IEnumerable<System-Object>-GetEnumerator>d__25
  {
    // 0x04000308
    int <>1__state;
    // 0x04000309
    object <>2__current;
    // 0x0400030A
    Sirenix.Serialization.Utilities.ImmutableList <>4__this;
    // 0x0400030B
    System.Collections.IEnumerator <>7__wrap1;
    // 0x060006D3  slot 65535  RVA 0x04DF7388
    public void .ctor(int <>1__state);
    // 0x060006D4  slot 5  RVA 0x04DF73B4
    private virtual sealed void System.IDisposable.Dispose();
    // 0x060006D5  slot 6  RVA 0x04DF7498
    private virtual sealed bool MoveNext();
    // 0x060006D6  slot 65535  RVA 0x04DF73D0
    private void <>m__Finally1();
    // 0x060006D7  slot 4  RVA 0x04DF770C
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x060006D8  slot 8  RVA 0x04DF7714
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060006D9  slot 7  RVA 0x04DF7754
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x17000080
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x17000081
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace Sirenix.Serialization.Utilities
{
  // token 0x02000123
  internal sealed class ImmutableList
  {
    // 0x04000307
    System.Collections.IList innerList;
    // 0x060006B7  slot 65535  RVA 0x03887E2C
    public void .ctor(System.Collections.IList innerList);
    // 0x060006B8  slot 26  RVA 0x03887EA4
    public virtual sealed int get_Count();
    // 0x060006B9  slot 11  RVA 0x03887F54
    public virtual sealed bool get_IsFixedSize();
    // 0x060006BA  slot 27  RVA 0x03887F5C
    public virtual sealed bool get_IsReadOnly();
    // 0x060006BB  slot 19  RVA 0x03887F64
    public virtual sealed bool get_IsSynchronized();
    // 0x060006BC  slot 18  RVA 0x03888014
    public virtual sealed object get_SyncRoot();
    // 0x060006BD  slot 5  RVA 0x038880C4
    private virtual sealed object System.Collections.IList.get_Item(int index);
    // 0x060006BE  slot 6  RVA 0x03888180
    private virtual sealed void System.Collections.IList.set_Item(int index, object value);
    // 0x060006BF  slot 21  RVA 0x038881D4
    private virtual sealed object System.Collections.Generic.IList<System.Object>.get_Item(int index);
    // 0x060006C0  slot 22  RVA 0x03888290
    private virtual sealed void System.Collections.Generic.IList<System.Object>.set_Item(int index, object value);
    // 0x060006C1  slot 4  RVA 0x038882E4
    public virtual sealed object get_Item(int index);
    // 0x060006C2  slot 30  RVA 0x038883A0
    public virtual sealed bool Contains(object value);
    // 0x060006C3  slot 31  RVA 0x03888460
    public virtual sealed void CopyTo(object[] array, int arrayIndex);
    // 0x060006C4  slot 16  RVA 0x03888524
    public virtual sealed void CopyTo(System.Array array, int index);
    // 0x060006C5  slot 65535  RVA 0x038885E8
    public System.Collections.IEnumerator GetEnumerator();
    // 0x060006C6  slot 20  RVA 0x03888694
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x060006C7  slot 33  RVA 0x03888698
    private virtual sealed System.Collections.Generic.IEnumerator<object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator();
    // 0x060006C8  slot 7  RVA 0x03888704
    private virtual sealed int System.Collections.IList.Add(object value);
    // 0x060006C9  slot 9  RVA 0x03888758
    private virtual sealed void System.Collections.IList.Clear();
    // 0x060006CA  slot 13  RVA 0x038887AC
    private virtual sealed void System.Collections.IList.Insert(int index, object value);
    // 0x060006CB  slot 14  RVA 0x03888800
    private virtual sealed void System.Collections.IList.Remove(object value);
    // 0x060006CC  slot 15  RVA 0x03888854
    private virtual sealed void System.Collections.IList.RemoveAt(int index);
    // 0x060006CD  slot 23  RVA 0x038888A8
    public virtual sealed int IndexOf(object value);
    // 0x060006CE  slot 25  RVA 0x03888968
    private virtual sealed void System.Collections.Generic.IList<System.Object>.RemoveAt(int index);
    // 0x060006CF  slot 24  RVA 0x038889BC
    private virtual sealed void System.Collections.Generic.IList<System.Object>.Insert(int index, object item);
    // 0x060006D0  slot 28  RVA 0x03888A10
    private virtual sealed void System.Collections.Generic.ICollection<System.Object>.Add(object item);
    // 0x060006D1  slot 29  RVA 0x03888A64
    private virtual sealed void System.Collections.Generic.ICollection<System.Object>.Clear();
    // 0x060006D2  slot 32  RVA 0x03888AB8
    private virtual sealed bool System.Collections.Generic.ICollection<System.Object>.Remove(object item);
    // 0x17000078
    public T Count { get; set; }
    // 0x17000079
    public T IsFixedSize { get; set; }
    // 0x1700007A
    public T IsReadOnly { get; set; }
    // 0x1700007B
    public T IsSynchronized { get; set; }
    // 0x1700007C
    public T SyncRoot { get; set; }
    // 0x1700007D
    public T System.Collections.IList.Item { get; set; }
    // 0x1700007E
    public T System.Collections.Generic.IList<System.Object>.Item { get; set; }
    // 0x1700007F
    public T Item { get; set; }
  }
}

namespace Sirenix.Serialization.Utilities
{
  // token 0x02000125
  public sealed class ImmutableList`1
  {
    // 0x0400030C
    System.Collections.Generic.IList<T> innerList;
    // 0x060006DA  slot 65535  no body
    public void .ctor(System.Collections.Generic.IList<T> innerList);
    // 0x060006DB  slot 26  no body
    public virtual sealed int get_Count();
    // 0x060006DC  slot 19  no body
    private virtual sealed bool System.Collections.ICollection.get_IsSynchronized();
    // 0x060006DD  slot 18  no body
    private virtual sealed object System.Collections.ICollection.get_SyncRoot();
    // 0x060006DE  slot 11  no body
    private virtual sealed bool System.Collections.IList.get_IsFixedSize();
    // 0x060006DF  slot 10  no body
    private virtual sealed bool System.Collections.IList.get_IsReadOnly();
    // 0x060006E0  slot 27  no body
    public virtual sealed bool get_IsReadOnly();
    // 0x060006E1  slot 5  no body
    private virtual sealed object System.Collections.IList.get_Item(int index);
    // 0x060006E2  slot 6  no body
    private virtual sealed void System.Collections.IList.set_Item(int index, object value);
    // 0x060006E3  slot 21  no body
    private virtual sealed T System.Collections.Generic.IList<T>.get_Item(int index);
    // 0x060006E4  slot 22  no body
    private virtual sealed void System.Collections.Generic.IList<T>.set_Item(int index, T value);
    // 0x060006E5  slot 4  no body
    public virtual sealed T get_Item(int index);
    // 0x060006E6  slot 30  no body
    public virtual sealed bool Contains(T item);
    // 0x060006E7  slot 31  no body
    public virtual sealed void CopyTo(T[] array, int arrayIndex);
    // 0x060006E8  slot 33  no body
    public virtual sealed System.Collections.Generic.IEnumerator<T> GetEnumerator();
    // 0x060006E9  slot 16  no body
    private virtual sealed void System.Collections.ICollection.CopyTo(System.Array array, int index);
    // 0x060006EA  slot 28  no body
    private virtual sealed void System.Collections.Generic.ICollection<T>.Add(T item);
    // 0x060006EB  slot 29  no body
    private virtual sealed void System.Collections.Generic.ICollection<T>.Clear();
    // 0x060006EC  slot 32  no body
    private virtual sealed bool System.Collections.Generic.ICollection<T>.Remove(T item);
    // 0x060006ED  slot 20  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x060006EE  slot 7  no body
    private virtual sealed int System.Collections.IList.Add(object value);
    // 0x060006EF  slot 9  no body
    private virtual sealed void System.Collections.IList.Clear();
    // 0x060006F0  slot 8  no body
    private virtual sealed bool System.Collections.IList.Contains(object value);
    // 0x060006F1  slot 12  no body
    private virtual sealed int System.Collections.IList.IndexOf(object value);
    // 0x060006F2  slot 13  no body
    private virtual sealed void System.Collections.IList.Insert(int index, object value);
    // 0x060006F3  slot 14  no body
    private virtual sealed void System.Collections.IList.Remove(object value);
    // 0x060006F4  slot 24  no body
    private virtual sealed void System.Collections.Generic.IList<T>.Insert(int index, T item);
    // 0x060006F5  slot 15  no body
    private virtual sealed void System.Collections.IList.RemoveAt(int index);
    // 0x060006F6  slot 23  no body
    public virtual sealed int IndexOf(T item);
    // 0x060006F7  slot 25  no body
    private virtual sealed void System.Collections.Generic.IList<T>.RemoveAt(int index);
    // 0x17000082
    public T Count { get; set; }
    // 0x17000083
    public T System.Collections.ICollection.IsSynchronized { get; set; }
    // 0x17000084
    public T System.Collections.ICollection.SyncRoot { get; set; }
    // 0x17000085
    public T System.Collections.IList.IsFixedSize { get; set; }
    // 0x17000086
    public T System.Collections.IList.IsReadOnly { get; set; }
    // 0x17000087
    public T IsReadOnly { get; set; }
    // 0x17000088
    public T System.Collections.IList.Item { get; set; }
    // 0x17000089
    public T System.Collections.Generic.IList<T>.Item { get; set; }
    // 0x1700008A
    public T Item { get; set; }
  }
}

namespace Sirenix.Serialization.Utilities
{
  // token 0x02000126
  public sealed class ImmutableList`2
  {
    // 0x0400030D
    TList innerList;
    // 0x060006F8  slot 65535  no body
    public void .ctor(TList innerList);
    // 0x060006F9  slot 26  no body
    public virtual sealed int get_Count();
    // 0x060006FA  slot 19  no body
    private virtual sealed bool System.Collections.ICollection.get_IsSynchronized();
    // 0x060006FB  slot 18  no body
    private virtual sealed object System.Collections.ICollection.get_SyncRoot();
    // 0x060006FC  slot 11  no body
    private virtual sealed bool System.Collections.IList.get_IsFixedSize();
    // 0x060006FD  slot 10  no body
    private virtual sealed bool System.Collections.IList.get_IsReadOnly();
    // 0x060006FE  slot 27  no body
    public virtual sealed bool get_IsReadOnly();
    // 0x060006FF  slot 5  no body
    private virtual sealed object System.Collections.IList.get_Item(int index);
    // 0x06000700  slot 6  no body
    private virtual sealed void System.Collections.IList.set_Item(int index, object value);
    // 0x06000701  slot 21  no body
    private virtual sealed TElement System.Collections.Generic.IList<TElement>.get_Item(int index);
    // 0x06000702  slot 22  no body
    private virtual sealed void System.Collections.Generic.IList<TElement>.set_Item(int index, TElement value);
    // 0x06000703  slot 4  no body
    public virtual sealed TElement get_Item(int index);
    // 0x06000704  slot 30  no body
    public virtual sealed bool Contains(TElement item);
    // 0x06000705  slot 31  no body
    public virtual sealed void CopyTo(TElement[] array, int arrayIndex);
    // 0x06000706  slot 33  no body
    public virtual sealed System.Collections.Generic.IEnumerator<TElement> GetEnumerator();
    // 0x06000707  slot 16  no body
    private virtual sealed void System.Collections.ICollection.CopyTo(System.Array array, int index);
    // 0x06000708  slot 28  no body
    private virtual sealed void System.Collections.Generic.ICollection<TElement>.Add(TElement item);
    // 0x06000709  slot 29  no body
    private virtual sealed void System.Collections.Generic.ICollection<TElement>.Clear();
    // 0x0600070A  slot 32  no body
    private virtual sealed bool System.Collections.Generic.ICollection<TElement>.Remove(TElement item);
    // 0x0600070B  slot 20  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x0600070C  slot 7  no body
    private virtual sealed int System.Collections.IList.Add(object value);
    // 0x0600070D  slot 9  no body
    private virtual sealed void System.Collections.IList.Clear();
    // 0x0600070E  slot 8  no body
    private virtual sealed bool System.Collections.IList.Contains(object value);
    // 0x0600070F  slot 12  no body
    private virtual sealed int System.Collections.IList.IndexOf(object value);
    // 0x06000710  slot 13  no body
    private virtual sealed void System.Collections.IList.Insert(int index, object value);
    // 0x06000711  slot 14  no body
    private virtual sealed void System.Collections.IList.Remove(object value);
    // 0x06000712  slot 24  no body
    private virtual sealed void System.Collections.Generic.IList<TElement>.Insert(int index, TElement item);
    // 0x06000713  slot 15  no body
    private virtual sealed void System.Collections.IList.RemoveAt(int index);
    // 0x06000714  slot 23  no body
    public virtual sealed int IndexOf(TElement item);
    // 0x06000715  slot 25  no body
    private virtual sealed void System.Collections.Generic.IList<TElement>.RemoveAt(int index);
    // 0x1700008B
    public T Count { get; set; }
    // 0x1700008C
    public T System.Collections.ICollection.IsSynchronized { get; set; }
    // 0x1700008D
    public T System.Collections.ICollection.SyncRoot { get; set; }
    // 0x1700008E
    public T System.Collections.IList.IsFixedSize { get; set; }
    // 0x1700008F
    public T System.Collections.IList.IsReadOnly { get; set; }
    // 0x17000090
    public T IsReadOnly { get; set; }
    // 0x17000091
    public T System.Collections.IList.Item { get; set; }
    // 0x17000092
    public T System.Collections.Generic.IList<TElement>.Item { get; set; }
    // 0x17000093
    public T Item { get; set; }
  }
}

namespace Sirenix.Serialization.Utilities
{
  // token 0x02000127
  internal sealed class MemberAliasFieldInfo : System.Reflection.FieldInfo
  {
    // 0x0400030E
    string FAKE_NAME_SEPARATOR_STRING;
    // 0x0400030F
    System.Reflection.FieldInfo aliasedField;
    // 0x04000310
    string mangledName;
    // 0x06000716  slot 65535  RVA 0x04238470
    public void .ctor(System.Reflection.FieldInfo field, string namePrefix);
    // 0x06000717  slot 65535  RVA 0x04238504
    public void .ctor(System.Reflection.FieldInfo field, string namePrefix, string separatorString);
    // 0x06000718  slot 65535  RVA 0x04238570
    public System.Reflection.FieldInfo get_AliasedField();
    // 0x06000719  slot 16  RVA 0x04238578
    public virtual System.Reflection.Module get_Module();
    // 0x0600071A  slot 15  RVA 0x0423859C
    public virtual int get_MetadataToken();
    // 0x0600071B  slot 8  RVA 0x042385C0
    public virtual string get_Name();
    // 0x0600071C  slot 9  RVA 0x042385C8
    public virtual System.Type get_DeclaringType();
    // 0x0600071D  slot 10  RVA 0x042385E8
    public virtual System.Type get_ReflectedType();
    // 0x0600071E  slot 19  RVA 0x04238608
    public virtual System.Type get_FieldType();
    // 0x0600071F  slot 18  RVA 0x0423862C
    public virtual System.RuntimeFieldHandle get_FieldHandle();
    // 0x06000720  slot 17  RVA 0x04238650
    public virtual System.Reflection.FieldAttributes get_Attributes();
    // 0x06000721  slot 11  RVA 0x04238674
    public virtual object[] GetCustomAttributes(bool inherit);
    // 0x06000722  slot 12  RVA 0x04238698
    public virtual object[] GetCustomAttributes(System.Type attributeType, bool inherit);
    // 0x06000723  slot 13  RVA 0x042386BC
    public virtual bool IsDefined(System.Type attributeType, bool inherit);
    // 0x06000724  slot 20  RVA 0x042386E4
    public virtual object GetValue(object obj);
    // 0x06000725  slot 27  RVA 0x04238708
    public virtual void SetValue(object obj, object value, System.Reflection.BindingFlags invokeAttr, System.Reflection.Binder binder, System.Globalization.CultureInfo culture);
    // 0x17000094
    public T AliasedField { get; set; }
    // 0x17000095
    public T Module { get; set; }
    // 0x17000096
    public T MetadataToken { get; set; }
    // 0x17000097
    public T Name { get; set; }
    // 0x17000098
    public T DeclaringType { get; set; }
    // 0x17000099
    public T ReflectedType { get; set; }
    // 0x1700009A
    public T FieldType { get; set; }
    // 0x1700009B
    public T FieldHandle { get; set; }
    // 0x1700009C
    public T Attributes { get; set; }
  }
}

namespace Sirenix.Serialization.Utilities
{
  // token 0x02000128
  internal sealed class MemberAliasMethodInfo : System.Reflection.MethodInfo
  {
    // 0x04000311
    string FAKE_NAME_SEPARATOR_STRING;
    // 0x04000312
    System.Reflection.MethodInfo aliasedMethod;
    // 0x04000313
    string mangledName;
    // 0x06000726  slot 65535  RVA 0x0423872C
    public void .ctor(System.Reflection.MethodInfo method, string namePrefix);
    // 0x06000727  slot 65535  RVA 0x042387C0
    public void .ctor(System.Reflection.MethodInfo method, string namePrefix, string separatorString);
    // 0x06000728  slot 65535  RVA 0x0423882C
    public System.Reflection.MethodInfo get_AliasedMethod();
    // 0x06000729  slot 42  RVA 0x04238834
    public virtual System.Reflection.ICustomAttributeProvider get_ReturnTypeCustomAttributes();
    // 0x0600072A  slot 20  RVA 0x04238858
    public virtual System.RuntimeMethodHandle get_MethodHandle();
    // 0x0600072B  slot 21  RVA 0x0423887C
    public virtual System.Reflection.MethodAttributes get_Attributes();
    // 0x0600072C  slot 41  RVA 0x042388A0
    public virtual System.Type get_ReturnType();
    // 0x0600072D  slot 9  RVA 0x042388C4
    public virtual System.Type get_DeclaringType();
    // 0x0600072E  slot 8  RVA 0x042388E4
    public virtual string get_Name();
    // 0x0600072F  slot 10  RVA 0x042388EC
    public virtual System.Type get_ReflectedType();
    // 0x06000730  slot 43  RVA 0x0423890C
    public virtual System.Reflection.MethodInfo GetBaseDefinition();
    // 0x06000731  slot 11  RVA 0x04238930
    public virtual object[] GetCustomAttributes(bool inherit);
    // 0x06000732  slot 12  RVA 0x04238954
    public virtual object[] GetCustomAttributes(System.Type attributeType, bool inherit);
    // 0x06000733  slot 19  RVA 0x04238978
    public virtual System.Reflection.MethodImplAttributes GetMethodImplementationFlags();
    // 0x06000734  slot 18  RVA 0x0423899C
    public virtual System.Reflection.ParameterInfo[] GetParameters();
    // 0x06000735  slot 22  RVA 0x042389C0
    public virtual object Invoke(object obj, System.Reflection.BindingFlags invokeAttr, System.Reflection.Binder binder, object[] parameters, System.Globalization.CultureInfo culture);
    // 0x06000736  slot 13  RVA 0x042389E4
    public virtual bool IsDefined(System.Type attributeType, bool inherit);
    // 0x1700009D
    public T AliasedMethod { get; set; }
    // 0x1700009E
    public T ReturnTypeCustomAttributes { get; set; }
    // 0x1700009F
    public T MethodHandle { get; set; }
    // 0x170000A0
    public T Attributes { get; set; }
    // 0x170000A1
    public T ReturnType { get; set; }
    // 0x170000A2
    public T DeclaringType { get; set; }
    // 0x170000A3
    public T Name { get; set; }
    // 0x170000A4
    public T ReflectedType { get; set; }
  }
}

namespace Sirenix.Serialization.Utilities
{
  // token 0x02000129
  internal sealed class MemberAliasPropertyInfo : System.Reflection.PropertyInfo
  {
    // 0x04000314
    string FakeNameSeparatorString;
    // 0x04000315
    System.Reflection.PropertyInfo aliasedProperty;
    // 0x04000316
    string mangledName;
    // 0x06000737  slot 65535  RVA 0x04238A0C
    public void .ctor(System.Reflection.PropertyInfo prop, string namePrefix);
    // 0x06000738  slot 65535  RVA 0x04238AA0
    public void .ctor(System.Reflection.PropertyInfo prop, string namePrefix, string separatorString);
    // 0x06000739  slot 65535  RVA 0x04238B0C
    public System.Reflection.PropertyInfo get_AliasedProperty();
    // 0x0600073A  slot 16  RVA 0x04238B14
    public virtual System.Reflection.Module get_Module();
    // 0x0600073B  slot 15  RVA 0x04238B38
    public virtual int get_MetadataToken();
    // 0x0600073C  slot 8  RVA 0x04238B5C
    public virtual string get_Name();
    // 0x0600073D  slot 9  RVA 0x04238B64
    public virtual System.Type get_DeclaringType();
    // 0x0600073E  slot 10  RVA 0x04238B84
    public virtual System.Type get_ReflectedType();
    // 0x0600073F  slot 20  RVA 0x04238BA4
    public virtual System.Type get_PropertyType();
    // 0x06000740  slot 17  RVA 0x04238BC8
    public virtual System.Reflection.PropertyAttributes get_Attributes();
    // 0x06000741  slot 18  RVA 0x04238BEC
    public virtual bool get_CanRead();
    // 0x06000742  slot 19  RVA 0x04238C10
    public virtual bool get_CanWrite();
    // 0x06000743  slot 11  RVA 0x04238C34
    public virtual object[] GetCustomAttributes(bool inherit);
    // 0x06000744  slot 12  RVA 0x04238C58
    public virtual object[] GetCustomAttributes(System.Type attributeType, bool inherit);
    // 0x06000745  slot 13  RVA 0x04238C7C
    public virtual bool IsDefined(System.Type attributeType, bool inherit);
    // 0x06000746  slot 21  RVA 0x04238CA4
    public virtual System.Reflection.MethodInfo[] GetAccessors(bool nonPublic);
    // 0x06000747  slot 23  RVA 0x04238CCC
    public virtual System.Reflection.MethodInfo GetGetMethod(bool nonPublic);
    // 0x06000748  slot 24  RVA 0x04238CF4
    public virtual System.Reflection.ParameterInfo[] GetIndexParameters();
    // 0x06000749  slot 26  RVA 0x04238D18
    public virtual System.Reflection.MethodInfo GetSetMethod(bool nonPublic);
    // 0x0600074A  slot 28  RVA 0x04238D40
    public virtual object GetValue(object obj, System.Reflection.BindingFlags invokeAttr, System.Reflection.Binder binder, object[] index, System.Globalization.CultureInfo culture);
    // 0x0600074B  slot 30  RVA 0x04238D64
    public virtual void SetValue(object obj, object value, System.Reflection.BindingFlags invokeAttr, System.Reflection.Binder binder, object[] index, System.Globalization.CultureInfo culture);
    // 0x170000A5
    public T AliasedProperty { get; set; }
    // 0x170000A6
    public T Module { get; set; }
    // 0x170000A7
    public T MetadataToken { get; set; }
    // 0x170000A8
    public T Name { get; set; }
    // 0x170000A9
    public T DeclaringType { get; set; }
    // 0x170000AA
    public T ReflectedType { get; set; }
    // 0x170000AB
    public T PropertyType { get; set; }
    // 0x170000AC
    public T Attributes { get; set; }
    // 0x170000AD
    public T CanRead { get; set; }
    // 0x170000AE
    public T CanWrite { get; set; }
  }
}

namespace Sirenix.Serialization.Utilities
{
  // token 0x0200012A
  internal class ReferenceEqualityComparer`1
  {
    // 0x04000317
    Sirenix.Serialization.Utilities.ReferenceEqualityComparer<T> Default;
    // 0x0600074C  slot 4  no body
    public virtual sealed bool Equals(T x, T y);
    // 0x0600074D  slot 5  no body
    public virtual sealed int GetHashCode(T obj);
    // 0x0600074E  slot 65535  no body
    public void .ctor();
    // 0x0600074F  slot 65535  no body
    private static void .cctor();
  }
}

namespace Sirenix.Serialization.Utilities
{
  // token 0x0200012B
  internal sealed interface UnityVersion
  {
    // 0x04000318
    int Major;
    // 0x04000319
    int Minor;
    // 0x06000750  slot 65535  RVA 0x03BD9B64
    private static void .cctor();
    // 0x06000751  slot 65535  RVA 0x03BD9FD0
    private static void EnsureLoaded();
    // 0x06000752  slot 65535  RVA 0x03BD01E0
    public static bool IsVersionOrGreater(int major, int minor);
  }
}

  // token 0x0200012D
  private sealed struct Struct256Bit
  {
    // 0x0400031A
    System.Decimal d1;
    // 0x0400031B
    System.Decimal d2;
  }

namespace Sirenix.Serialization.Utilities.Unsafe
{
  // token 0x0200012C
  internal sealed interface UnsafeUtilities
  {
    // 0x06000753  slot 65535  no body
    public static T[] StructArrayFromBytes(byte[] bytes, int byteLength);
    // 0x06000754  slot 65535  no body
    public static T[] StructArrayFromBytes(byte[] bytes, int byteLength, int byteOffset);
    // 0x06000755  slot 65535  no body
    public static byte[] StructArrayToBytes(T[] array);
    // 0x06000756  slot 65535  no body
    public static byte[] StructArrayToBytes(T[] array, byte[] bytes, int byteOffset);
    // 0x06000757  slot 65535  RVA 0x03BD9FD4
    public static string StringFromBytes(byte[] buffer, int charLength, bool needs16BitSupport);
    // 0x06000758  slot 65535  RVA 0x03BDA4AC
    public static int StringToBytes(byte[] buffer, string value, bool needs16BitSupport);
    // 0x06000759  slot 65535  RVA 0x03BDA958
    public static void MemoryCopy(void* from, void* to, int bytes);
    // 0x0600075A  slot 65535  RVA 0x03BDA9B0
    public static void MemoryCopy(object from, object to, int byteCount, int fromByteOffset, int toByteOffset);
  }
}

  // token 0x0200012F
  private sealed struct __StaticArrayInitTypeSize=256
  {
  }

  // token 0x0200012E
  internal sealed class <PrivateImplementationDetails>
  {
    // 0x0400031C
    __StaticArrayInitTypeSize=256 21244F82B210125632917591768F6BF22EB6861F80C6C25A25BD26DFB580EA7B;
    // 0x0600075B  slot 65535  RVA 0x04863A8C
    internal static uint ComputeStringHash(string s);
  }