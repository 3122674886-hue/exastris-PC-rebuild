// RemoteInspectorRuntime.dll (450 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace ZeroFormatter
{
  // token 0x02000002
  public sealed interface ZeroFormatterInitializer
  {
    // 0x04000001
    bool registered;
    // 0x06000001  slot 65535  RVA 0x02A2A7D8
    public static void Register();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UnityEngine
{
  // token 0x02000003
  public class Vector3Formatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UnityEngine.Vector3>
  {
    // 0x04000002
    ZeroFormatter.Formatters.Formatter<TTypeResolver, float> formatter0;
    // 0x04000003
    ZeroFormatter.Formatters.Formatter<TTypeResolver, float> formatter1;
    // 0x04000004
    ZeroFormatter.Formatters.Formatter<TTypeResolver, float> formatter2;
    // 0x06000002  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x06000003  slot 65535  no body
    public void .ctor();
    // 0x06000004  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000005  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UnityEngine.Vector3 value);
    // 0x06000006  slot 8  no body
    public virtual UnityEngine.Vector3 Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x17000001
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UnityEngine
{
  // token 0x02000004
  public class BoundsFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UnityEngine.Bounds>
  {
    // 0x04000005
    ZeroFormatter.Formatters.Formatter<TTypeResolver, UnityEngine.Vector3> formatter0;
    // 0x04000006
    ZeroFormatter.Formatters.Formatter<TTypeResolver, UnityEngine.Vector3> formatter1;
    // 0x06000007  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x06000008  slot 65535  no body
    public void .ctor();
    // 0x06000009  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x0600000A  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UnityEngine.Bounds value);
    // 0x0600000B  slot 8  no body
    public virtual UnityEngine.Bounds Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x17000002
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UnityEngine
{
  // token 0x02000005
  public class Vector2Formatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UnityEngine.Vector2>
  {
    // 0x04000007
    ZeroFormatter.Formatters.Formatter<TTypeResolver, float> formatter0;
    // 0x04000008
    ZeroFormatter.Formatters.Formatter<TTypeResolver, float> formatter1;
    // 0x0600000C  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x0600000D  slot 65535  no body
    public void .ctor();
    // 0x0600000E  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x0600000F  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UnityEngine.Vector2 value);
    // 0x06000010  slot 8  no body
    public virtual UnityEngine.Vector2 Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x17000003
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UnityEngine
{
  // token 0x02000006
  public class Vector4Formatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UnityEngine.Vector4>
  {
    // 0x04000009
    ZeroFormatter.Formatters.Formatter<TTypeResolver, float> formatter0;
    // 0x0400000A
    ZeroFormatter.Formatters.Formatter<TTypeResolver, float> formatter1;
    // 0x0400000B
    ZeroFormatter.Formatters.Formatter<TTypeResolver, float> formatter2;
    // 0x0400000C
    ZeroFormatter.Formatters.Formatter<TTypeResolver, float> formatter3;
    // 0x06000011  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x06000012  slot 65535  no body
    public void .ctor();
    // 0x06000013  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000014  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UnityEngine.Vector4 value);
    // 0x06000015  slot 8  no body
    public virtual UnityEngine.Vector4 Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x17000004
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UnityEngine
{
  // token 0x02000007
  public class ColorFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UnityEngine.Color>
  {
    // 0x0400000D
    ZeroFormatter.Formatters.Formatter<TTypeResolver, float> formatter0;
    // 0x0400000E
    ZeroFormatter.Formatters.Formatter<TTypeResolver, float> formatter1;
    // 0x0400000F
    ZeroFormatter.Formatters.Formatter<TTypeResolver, float> formatter2;
    // 0x04000010
    ZeroFormatter.Formatters.Formatter<TTypeResolver, float> formatter3;
    // 0x06000016  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x06000017  slot 65535  no body
    public void .ctor();
    // 0x06000018  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000019  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UnityEngine.Color value);
    // 0x0600001A  slot 8  no body
    public virtual UnityEngine.Color Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x17000005
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UnityEngine
{
  // token 0x02000008
  public class RectFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UnityEngine.Rect>
  {
    // 0x04000011
    ZeroFormatter.Formatters.Formatter<TTypeResolver, float> formatter0;
    // 0x04000012
    ZeroFormatter.Formatters.Formatter<TTypeResolver, float> formatter1;
    // 0x04000013
    ZeroFormatter.Formatters.Formatter<TTypeResolver, float> formatter2;
    // 0x04000014
    ZeroFormatter.Formatters.Formatter<TTypeResolver, float> formatter3;
    // 0x0600001B  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x0600001C  slot 65535  no body
    public void .ctor();
    // 0x0600001D  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x0600001E  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UnityEngine.Rect value);
    // 0x0600001F  slot 8  no body
    public virtual UnityEngine.Rect Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x17000006
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UnityEngine
{
  // token 0x02000009
  public class Vector3IntFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UnityEngine.Vector3Int>
  {
    // 0x04000015
    ZeroFormatter.Formatters.Formatter<TTypeResolver, int> formatter0;
    // 0x04000016
    ZeroFormatter.Formatters.Formatter<TTypeResolver, int> formatter1;
    // 0x04000017
    ZeroFormatter.Formatters.Formatter<TTypeResolver, int> formatter2;
    // 0x06000020  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x06000021  slot 65535  no body
    public void .ctor();
    // 0x06000022  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000023  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UnityEngine.Vector3Int value);
    // 0x06000024  slot 8  no body
    public virtual UnityEngine.Vector3Int Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x17000007
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UnityEngine
{
  // token 0x0200000A
  public class BoundsIntFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UnityEngine.BoundsInt>
  {
    // 0x04000018
    ZeroFormatter.Formatters.Formatter<TTypeResolver, UnityEngine.Vector3Int> formatter0;
    // 0x04000019
    ZeroFormatter.Formatters.Formatter<TTypeResolver, UnityEngine.Vector3Int> formatter1;
    // 0x06000025  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x06000026  slot 65535  no body
    public void .ctor();
    // 0x06000027  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000028  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UnityEngine.BoundsInt value);
    // 0x06000029  slot 8  no body
    public virtual UnityEngine.BoundsInt Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x17000008
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UnityEngine
{
  // token 0x0200000B
  public class RectIntFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UnityEngine.RectInt>
  {
    // 0x0400001A
    ZeroFormatter.Formatters.Formatter<TTypeResolver, int> formatter0;
    // 0x0400001B
    ZeroFormatter.Formatters.Formatter<TTypeResolver, int> formatter1;
    // 0x0400001C
    ZeroFormatter.Formatters.Formatter<TTypeResolver, int> formatter2;
    // 0x0400001D
    ZeroFormatter.Formatters.Formatter<TTypeResolver, int> formatter3;
    // 0x0600002A  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x0600002B  slot 65535  no body
    public void .ctor();
    // 0x0600002C  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x0600002D  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UnityEngine.RectInt value);
    // 0x0600002E  slot 8  no body
    public virtual UnityEngine.RectInt Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x17000009
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UnityEngine
{
  // token 0x0200000C
  public class Vector2IntFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UnityEngine.Vector2Int>
  {
    // 0x0400001E
    ZeroFormatter.Formatters.Formatter<TTypeResolver, int> formatter0;
    // 0x0400001F
    ZeroFormatter.Formatters.Formatter<TTypeResolver, int> formatter1;
    // 0x0600002F  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x06000030  slot 65535  no body
    public void .ctor();
    // 0x06000031  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000032  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UnityEngine.Vector2Int value);
    // 0x06000033  slot 8  no body
    public virtual UnityEngine.Vector2Int Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x1700000A
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200000D
  public class BaseRequestFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.BaseRequest>
  {
    // 0x06000034  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000035  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.BaseRequest value);
    // 0x06000036  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.BaseRequest Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x06000037  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200000E
  public class BaseRequestObjectSegment`1 : UsingTheirs.RemoteInspector.BaseRequest
  {
    // 0x04000020
    int[] __elementSizes;
    // 0x04000021
    System.ArraySegment<byte> __originalBytes;
    // 0x04000022
    ZeroFormatter.DirtyTracker __tracker;
    // 0x04000023
    int __binaryLastIndex;
    // 0x04000024
    byte[] __extraFixedBytes;
    // 0x06000038  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x06000039  slot 4  no body
    public virtual sealed bool CanDirectCopy();
    // 0x0600003A  slot 5  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x0600003B  slot 6  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x0600003C  slot 65535  no body
    private static void .cctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200000F
  public class BaseResponseFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.BaseResponse>
  {
    // 0x0600003D  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x0600003E  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.BaseResponse value);
    // 0x0600003F  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.BaseResponse Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x06000040  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000010
  public class BaseResponseObjectSegment`1 : UsingTheirs.RemoteInspector.BaseResponse
  {
    // 0x04000025
    int[] __elementSizes;
    // 0x04000026
    System.ArraySegment<byte> __originalBytes;
    // 0x04000027
    ZeroFormatter.DirtyTracker __tracker;
    // 0x04000028
    int __binaryLastIndex;
    // 0x04000029
    byte[] __extraFixedBytes;
    // 0x0400002A
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, string> _error;
    // 0x06000041  slot 4  no body
    public virtual string get_error();
    // 0x06000042  slot 5  no body
    public virtual void set_error(string value);
    // 0x06000043  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x06000044  slot 6  no body
    public virtual sealed bool CanDirectCopy();
    // 0x06000045  slot 7  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x06000046  slot 8  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x06000047  slot 65535  no body
    private static void .cctor();
    // 0x1700000B
    public T error { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000011
  public class ChangedComponentFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.ChangedComponent>
  {
    // 0x06000048  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000049  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.ChangedComponent value);
    // 0x0600004A  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.ChangedComponent Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x0600004B  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000012
  public class ChangedComponentObjectSegment`1 : UsingTheirs.RemoteInspector.ChangedComponent
  {
    // 0x0400002B
    int[] __elementSizes;
    // 0x0400002C
    System.ArraySegment<byte> __originalBytes;
    // 0x0400002D
    ZeroFormatter.DirtyTracker __tracker;
    // 0x0400002E
    int __binaryLastIndex;
    // 0x0400002F
    byte[] __extraFixedBytes;
    // 0x04000030
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, UsingTheirs.RemoteInspector.ChangedMember> _changedMember;
    // 0x0600004C  slot 4  no body
    public virtual int get_instanceId();
    // 0x0600004D  slot 5  no body
    public virtual void set_instanceId(int value);
    // 0x0600004E  slot 6  no body
    public virtual bool get_hasEnabled();
    // 0x0600004F  slot 7  no body
    public virtual void set_hasEnabled(bool value);
    // 0x06000050  slot 8  no body
    public virtual bool get_enabled();
    // 0x06000051  slot 9  no body
    public virtual void set_enabled(bool value);
    // 0x06000052  slot 10  no body
    public virtual UsingTheirs.RemoteInspector.ChangedMember get_changedMember();
    // 0x06000053  slot 11  no body
    public virtual void set_changedMember(UsingTheirs.RemoteInspector.ChangedMember value);
    // 0x06000054  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x06000055  slot 12  no body
    public virtual sealed bool CanDirectCopy();
    // 0x06000056  slot 13  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x06000057  slot 14  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x06000058  slot 65535  no body
    private static void .cctor();
    // 0x1700000C
    public T instanceId { get; set; }
    // 0x1700000D
    public T hasEnabled { get; set; }
    // 0x1700000E
    public T enabled { get; set; }
    // 0x1700000F
    public T changedMember { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000013
  public class ChangedGameObjectFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.ChangedGameObject>
  {
    // 0x06000059  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x0600005A  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.ChangedGameObject value);
    // 0x0600005B  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.ChangedGameObject Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x0600005C  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000014
  public class ChangedGameObjectObjectSegment`1 : UsingTheirs.RemoteInspector.ChangedGameObject
  {
    // 0x04000031
    int[] __elementSizes;
    // 0x04000032
    System.ArraySegment<byte> __originalBytes;
    // 0x04000033
    ZeroFormatter.DirtyTracker __tracker;
    // 0x04000034
    int __binaryLastIndex;
    // 0x04000035
    byte[] __extraFixedBytes;
    // 0x04000036
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, UsingTheirs.RemoteInspector.ChangedMember> _changedMember;
    // 0x04000037
    UsingTheirs.RemoteInspector.ChangedComponent _component;
    // 0x0600005D  slot 4  no body
    public virtual int get_instanceId();
    // 0x0600005E  slot 5  no body
    public virtual void set_instanceId(int value);
    // 0x0600005F  slot 6  no body
    public virtual UsingTheirs.RemoteInspector.ChangedMember get_changedMember();
    // 0x06000060  slot 7  no body
    public virtual void set_changedMember(UsingTheirs.RemoteInspector.ChangedMember value);
    // 0x06000061  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.ChangedComponent get_component();
    // 0x06000062  slot 9  no body
    public virtual void set_component(UsingTheirs.RemoteInspector.ChangedComponent value);
    // 0x06000063  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x06000064  slot 10  no body
    public virtual sealed bool CanDirectCopy();
    // 0x06000065  slot 11  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x06000066  slot 12  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x06000067  slot 65535  no body
    private static void .cctor();
    // 0x17000010
    public T instanceId { get; set; }
    // 0x17000011
    public T changedMember { get; set; }
    // 0x17000012
    public T component { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000015
  public class ChangedValueFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.ChangedValue>
  {
    // 0x06000068  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000069  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.ChangedValue value);
    // 0x0600006A  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.ChangedValue Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x0600006B  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000016
  public class ChangedValueObjectSegment`1 : UsingTheirs.RemoteInspector.ChangedValue
  {
    // 0x04000038
    int[] __elementSizes;
    // 0x04000039
    System.ArraySegment<byte> __originalBytes;
    // 0x0400003A
    ZeroFormatter.DirtyTracker __tracker;
    // 0x0400003B
    int __binaryLastIndex;
    // 0x0400003C
    byte[] __extraFixedBytes;
    // 0x0400003D
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, string> _ownerPath;
    // 0x0400003E
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, string> _name;
    // 0x0400003F
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, UsingTheirs.RemoteInspector.RemoteValue> _value;
    // 0x0600006C  slot 5  no body
    public virtual string get_ownerPath();
    // 0x0600006D  slot 6  no body
    public virtual void set_ownerPath(string value);
    // 0x0600006E  slot 7  no body
    public virtual string get_name();
    // 0x0600006F  slot 8  no body
    public virtual void set_name(string value);
    // 0x06000070  slot 9  no body
    public virtual UsingTheirs.RemoteInspector.RemoteValue get_value();
    // 0x06000071  slot 10  no body
    public virtual void set_value(UsingTheirs.RemoteInspector.RemoteValue value);
    // 0x06000072  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x06000073  slot 11  no body
    public virtual sealed bool CanDirectCopy();
    // 0x06000074  slot 12  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x06000075  slot 13  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x06000076  slot 65535  no body
    private static void .cctor();
    // 0x17000013
    public T ownerPath { get; set; }
    // 0x17000014
    public T name { get; set; }
    // 0x17000015
    public T value { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000017
  public class ModifedArrayFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.ModifedArray>
  {
    // 0x06000077  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000078  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.ModifedArray value);
    // 0x06000079  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.ModifedArray Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x0600007A  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000018
  public class ModifedArrayObjectSegment`1 : UsingTheirs.RemoteInspector.ModifedArray
  {
    // 0x04000040
    int[] __elementSizes;
    // 0x04000041
    System.ArraySegment<byte> __originalBytes;
    // 0x04000042
    ZeroFormatter.DirtyTracker __tracker;
    // 0x04000043
    int __binaryLastIndex;
    // 0x04000044
    byte[] __extraFixedBytes;
    // 0x04000045
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, string> _ownerPath;
    // 0x04000046
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, string> _name;
    // 0x04000047
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, UsingTheirs.RemoteInspector.RemoteValue> _value;
    // 0x0600007B  slot 5  no body
    public virtual string get_ownerPath();
    // 0x0600007C  slot 6  no body
    public virtual void set_ownerPath(string value);
    // 0x0600007D  slot 7  no body
    public virtual string get_name();
    // 0x0600007E  slot 8  no body
    public virtual void set_name(string value);
    // 0x0600007F  slot 9  no body
    public virtual UsingTheirs.RemoteInspector.ArrayChangeType get_type();
    // 0x06000080  slot 10  no body
    public virtual void set_type(UsingTheirs.RemoteInspector.ArrayChangeType value);
    // 0x06000081  slot 11  no body
    public virtual int get_length();
    // 0x06000082  slot 12  no body
    public virtual void set_length(int value);
    // 0x06000083  slot 13  no body
    public virtual int get_index();
    // 0x06000084  slot 14  no body
    public virtual void set_index(int value);
    // 0x06000085  slot 15  no body
    public virtual UsingTheirs.RemoteInspector.RemoteValue get_value();
    // 0x06000086  slot 16  no body
    public virtual void set_value(UsingTheirs.RemoteInspector.RemoteValue value);
    // 0x06000087  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x06000088  slot 17  no body
    public virtual sealed bool CanDirectCopy();
    // 0x06000089  slot 18  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x0600008A  slot 19  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x0600008B  slot 65535  no body
    private static void .cctor();
    // 0x17000016
    public T ownerPath { get; set; }
    // 0x17000017
    public T name { get; set; }
    // 0x17000018
    public T type { get; set; }
    // 0x17000019
    public T length { get; set; }
    // 0x1700001A
    public T index { get; set; }
    // 0x1700001B
    public T value { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000019
  public class RemoteTypeFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RemoteType>
  {
    // 0x0600008C  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x0600008D  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RemoteType value);
    // 0x0600008E  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RemoteType Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x0600008F  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200001A
  public class RemoteTypeObjectSegment`1 : UsingTheirs.RemoteInspector.RemoteType
  {
    // 0x04000048
    int[] __elementSizes;
    // 0x04000049
    System.ArraySegment<byte> __originalBytes;
    // 0x0400004A
    ZeroFormatter.DirtyTracker __tracker;
    // 0x0400004B
    int __binaryLastIndex;
    // 0x0400004C
    byte[] __extraFixedBytes;
    // 0x0400004D
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, string> _aqn;
    // 0x0400004E
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, string> _name;
    // 0x06000090  slot 6  no body
    public virtual UsingTheirs.RemoteInspector.RemoteValueType get_remoteValueType();
    // 0x06000091  slot 7  no body
    public virtual void set_remoteValueType(UsingTheirs.RemoteInspector.RemoteValueType value);
    // 0x06000092  slot 8  no body
    public virtual string get_aqn();
    // 0x06000093  slot 9  no body
    public virtual void set_aqn(string value);
    // 0x06000094  slot 10  no body
    public virtual string get_name();
    // 0x06000095  slot 11  no body
    public virtual void set_name(string value);
    // 0x06000096  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x06000097  slot 12  no body
    public virtual sealed bool CanDirectCopy();
    // 0x06000098  slot 13  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x06000099  slot 14  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x0600009A  slot 65535  no body
    private static void .cctor();
    // 0x1700001C
    public T remoteValueType { get; set; }
    // 0x1700001D
    public T aqn { get; set; }
    // 0x1700001E
    public T name { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200001B
  public class RemoteMethodArgumentFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RemoteMethodArgument>
  {
    // 0x0600009B  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x0600009C  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RemoteMethodArgument value);
    // 0x0600009D  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RemoteMethodArgument Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x0600009E  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200001C
  public class RemoteMethodArgumentObjectSegment`1 : UsingTheirs.RemoteInspector.RemoteMethodArgument
  {
    // 0x0400004F
    int[] __elementSizes;
    // 0x04000050
    System.ArraySegment<byte> __originalBytes;
    // 0x04000051
    ZeroFormatter.DirtyTracker __tracker;
    // 0x04000052
    int __binaryLastIndex;
    // 0x04000053
    byte[] __extraFixedBytes;
    // 0x04000054
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, string> _name;
    // 0x04000055
    UsingTheirs.RemoteInspector.RemoteType _underlyingType;
    // 0x04000056
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, UsingTheirs.RemoteInspector.RemoteValue> _value;
    // 0x0600009F  slot 4  no body
    public virtual string get_name();
    // 0x060000A0  slot 5  no body
    public virtual void set_name(string value);
    // 0x060000A1  slot 6  no body
    public virtual UsingTheirs.RemoteInspector.RemoteType get_underlyingType();
    // 0x060000A2  slot 7  no body
    public virtual void set_underlyingType(UsingTheirs.RemoteInspector.RemoteType value);
    // 0x060000A3  slot 8  no body
    public virtual OutType get_outType();
    // 0x060000A4  slot 9  no body
    public virtual void set_outType(OutType value);
    // 0x060000A5  slot 10  no body
    public virtual UsingTheirs.RemoteInspector.RemoteValue get_value();
    // 0x060000A6  slot 11  no body
    public virtual void set_value(UsingTheirs.RemoteInspector.RemoteValue value);
    // 0x060000A7  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x060000A8  slot 12  no body
    public virtual sealed bool CanDirectCopy();
    // 0x060000A9  slot 13  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x060000AA  slot 14  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x060000AB  slot 65535  no body
    private static void .cctor();
    // 0x1700001F
    public T name { get; set; }
    // 0x17000020
    public T underlyingType { get; set; }
    // 0x17000021
    public T outType { get; set; }
    // 0x17000022
    public T value { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200001D
  public class RemoteMethodCallFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RemoteMethodCall>
  {
    // 0x060000AC  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060000AD  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RemoteMethodCall value);
    // 0x060000AE  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RemoteMethodCall Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x060000AF  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200001E
  public class RemoteMethodCallObjectSegment`1 : UsingTheirs.RemoteInspector.RemoteMethodCall
  {
    // 0x04000057
    int[] __elementSizes;
    // 0x04000058
    System.ArraySegment<byte> __originalBytes;
    // 0x04000059
    ZeroFormatter.DirtyTracker __tracker;
    // 0x0400005A
    int __binaryLastIndex;
    // 0x0400005B
    byte[] __extraFixedBytes;
    // 0x0400005C
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, string> _ownerPath;
    // 0x0400005D
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, string> _name;
    // 0x0400005E
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, UsingTheirs.RemoteInspector.RemoteMethodArgument[]> _arguments;
    // 0x060000B0  slot 5  no body
    public virtual string get_ownerPath();
    // 0x060000B1  slot 6  no body
    public virtual void set_ownerPath(string value);
    // 0x060000B2  slot 7  no body
    public virtual string get_name();
    // 0x060000B3  slot 8  no body
    public virtual void set_name(string value);
    // 0x060000B4  slot 9  no body
    public virtual UsingTheirs.RemoteInspector.RemoteMethodArgument[] get_arguments();
    // 0x060000B5  slot 10  no body
    public virtual void set_arguments(UsingTheirs.RemoteInspector.RemoteMethodArgument[] value);
    // 0x060000B6  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x060000B7  slot 11  no body
    public virtual sealed bool CanDirectCopy();
    // 0x060000B8  slot 12  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x060000B9  slot 13  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x060000BA  slot 65535  no body
    private static void .cctor();
    // 0x17000023
    public T ownerPath { get; set; }
    // 0x17000024
    public T name { get; set; }
    // 0x17000025
    public T arguments { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200001F
  public class ChangedSceneFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.ChangedScene>
  {
    // 0x060000BB  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060000BC  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.ChangedScene value);
    // 0x060000BD  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.ChangedScene Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x060000BE  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000020
  public class ChangedSceneObjectSegment`1 : UsingTheirs.RemoteInspector.ChangedScene
  {
    // 0x0400005F
    int[] __elementSizes;
    // 0x04000060
    System.ArraySegment<byte> __originalBytes;
    // 0x04000061
    ZeroFormatter.DirtyTracker __tracker;
    // 0x04000062
    int __binaryLastIndex;
    // 0x04000063
    byte[] __extraFixedBytes;
    // 0x04000064
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, string> _path;
    // 0x04000065
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, UsingTheirs.RemoteInspector.ChangedGameObject[]> _rootGameObjects;
    // 0x060000BF  slot 4  no body
    public virtual string get_path();
    // 0x060000C0  slot 5  no body
    public virtual void set_path(string value);
    // 0x060000C1  slot 6  no body
    public virtual UsingTheirs.RemoteInspector.ChangedGameObject[] get_rootGameObjects();
    // 0x060000C2  slot 7  no body
    public virtual void set_rootGameObjects(UsingTheirs.RemoteInspector.ChangedGameObject[] value);
    // 0x060000C3  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x060000C4  slot 8  no body
    public virtual sealed bool CanDirectCopy();
    // 0x060000C5  slot 9  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x060000C6  slot 10  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x060000C7  slot 65535  no body
    private static void .cctor();
    // 0x17000026
    public T path { get; set; }
    // 0x17000027
    public T rootGameObjects { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000021
  public class RemoteMemberOptionsFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RemoteMemberOptions>
  {
    // 0x060000C8  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060000C9  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RemoteMemberOptions value);
    // 0x060000CA  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RemoteMemberOptions Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x060000CB  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000022
  public class RemoteMemberOptionsObjectSegment`1 : UsingTheirs.RemoteInspector.RemoteMemberOptions
  {
    // 0x04000066
    int[] __elementSizes;
    // 0x04000067
    System.ArraySegment<byte> __originalBytes;
    // 0x04000068
    ZeroFormatter.DirtyTracker __tracker;
    // 0x04000069
    int __binaryLastIndex;
    // 0x0400006A
    byte[] __extraFixedBytes;
    // 0x060000CC  slot 4  no body
    public virtual bool get_includeFields();
    // 0x060000CD  slot 5  no body
    public virtual void set_includeFields(bool value);
    // 0x060000CE  slot 6  no body
    public virtual bool get_includeProperties();
    // 0x060000CF  slot 7  no body
    public virtual void set_includeProperties(bool value);
    // 0x060000D0  slot 8  no body
    public virtual bool get_includeMethods();
    // 0x060000D1  slot 9  no body
    public virtual void set_includeMethods(bool value);
    // 0x060000D2  slot 10  no body
    public virtual bool get_includeNonPublic();
    // 0x060000D3  slot 11  no body
    public virtual void set_includeNonPublic(bool value);
    // 0x060000D4  slot 12  no body
    public virtual bool get_includeReadonlyProperties();
    // 0x060000D5  slot 13  no body
    public virtual void set_includeReadonlyProperties(bool value);
    // 0x060000D6  slot 14  no body
    public virtual bool get_includeInheritedMethods();
    // 0x060000D7  slot 15  no body
    public virtual void set_includeInheritedMethods(bool value);
    // 0x060000D8  slot 16  no body
    public virtual bool get_includeFieldsOnlyInNested();
    // 0x060000D9  slot 17  no body
    public virtual void set_includeFieldsOnlyInNested(bool value);
    // 0x060000DA  slot 18  no body
    public virtual int get_maxObjectDepth();
    // 0x060000DB  slot 19  no body
    public virtual void set_maxObjectDepth(int value);
    // 0x060000DC  slot 20  no body
    public virtual int get_maxArrayLength();
    // 0x060000DD  slot 21  no body
    public virtual void set_maxArrayLength(int value);
    // 0x060000DE  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x060000DF  slot 22  no body
    public virtual sealed bool CanDirectCopy();
    // 0x060000E0  slot 23  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x060000E1  slot 24  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x060000E2  slot 65535  no body
    private static void .cctor();
    // 0x17000028
    public T includeFields { get; set; }
    // 0x17000029
    public T includeProperties { get; set; }
    // 0x1700002A
    public T includeMethods { get; set; }
    // 0x1700002B
    public T includeNonPublic { get; set; }
    // 0x1700002C
    public T includeReadonlyProperties { get; set; }
    // 0x1700002D
    public T includeInheritedMethods { get; set; }
    // 0x1700002E
    public TProcessor includeFieldsOnlyInNested { get; set; }
    // 0x1700002F
    public FieldType maxObjectDepth { get; set; }
    // 0x17000030
    public ReturnType maxArrayLength { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000023
  public class ChangeGameObjectReqFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.ChangeGameObjectReq>
  {
    // 0x060000E3  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060000E4  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.ChangeGameObjectReq value);
    // 0x060000E5  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.ChangeGameObjectReq Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x060000E6  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000024
  public class ChangeGameObjectReqObjectSegment`1 : UsingTheirs.RemoteInspector.ChangeGameObjectReq
  {
    // 0x0400006B
    int[] __elementSizes;
    // 0x0400006C
    System.ArraySegment<byte> __originalBytes;
    // 0x0400006D
    ZeroFormatter.DirtyTracker __tracker;
    // 0x0400006E
    int __binaryLastIndex;
    // 0x0400006F
    byte[] __extraFixedBytes;
    // 0x04000070
    UsingTheirs.RemoteInspector.ChangedGameObject _gameObject;
    // 0x04000071
    UsingTheirs.RemoteInspector.RemoteMemberOptions _remoteMemberOptions;
    // 0x060000E7  slot 4  no body
    public virtual UsingTheirs.RemoteInspector.ChangedGameObject get_gameObject();
    // 0x060000E8  slot 5  no body
    public virtual void set_gameObject(UsingTheirs.RemoteInspector.ChangedGameObject value);
    // 0x060000E9  slot 6  no body
    public virtual UsingTheirs.RemoteInspector.RemoteMemberOptions get_remoteMemberOptions();
    // 0x060000EA  slot 7  no body
    public virtual void set_remoteMemberOptions(UsingTheirs.RemoteInspector.RemoteMemberOptions value);
    // 0x060000EB  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x060000EC  slot 8  no body
    public virtual sealed bool CanDirectCopy();
    // 0x060000ED  slot 9  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x060000EE  slot 10  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x060000EF  slot 65535  no body
    private static void .cctor();
    // 0x17000031
    public T gameObject { get; set; }
    // 0x17000032
    public T remoteMemberOptions { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000025
  public class RemoteMethodCallResultFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RemoteMethodCallResult>
  {
    // 0x060000F0  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060000F1  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RemoteMethodCallResult value);
    // 0x060000F2  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RemoteMethodCallResult Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x060000F3  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000026
  public class RemoteMethodCallResultObjectSegment`1 : UsingTheirs.RemoteInspector.RemoteMethodCallResult
  {
    // 0x04000072
    int[] __elementSizes;
    // 0x04000073
    System.ArraySegment<byte> __originalBytes;
    // 0x04000074
    ZeroFormatter.DirtyTracker __tracker;
    // 0x04000075
    int __binaryLastIndex;
    // 0x04000076
    byte[] __extraFixedBytes;
    // 0x04000077
    UsingTheirs.RemoteInspector.RemoteType _returnType;
    // 0x04000078
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, UsingTheirs.RemoteInspector.RemoteValue> _returnValue;
    // 0x04000079
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, UsingTheirs.RemoteInspector.RemoteMethodArgument[]> _outValues;
    // 0x060000F4  slot 4  no body
    public virtual UsingTheirs.RemoteInspector.RemoteType get_returnType();
    // 0x060000F5  slot 5  no body
    public virtual void set_returnType(UsingTheirs.RemoteInspector.RemoteType value);
    // 0x060000F6  slot 6  no body
    public virtual UsingTheirs.RemoteInspector.RemoteValue get_returnValue();
    // 0x060000F7  slot 7  no body
    public virtual void set_returnValue(UsingTheirs.RemoteInspector.RemoteValue value);
    // 0x060000F8  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RemoteMethodArgument[] get_outValues();
    // 0x060000F9  slot 9  no body
    public virtual void set_outValues(UsingTheirs.RemoteInspector.RemoteMethodArgument[] value);
    // 0x060000FA  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x060000FB  slot 10  no body
    public virtual sealed bool CanDirectCopy();
    // 0x060000FC  slot 11  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x060000FD  slot 12  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x060000FE  slot 65535  no body
    private static void .cctor();
    // 0x17000033
    public T returnType { get; set; }
    // 0x17000034
    public T returnValue { get; set; }
    // 0x17000035
    public T outValues { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000027
  public class ChangeGameObjectResFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.ChangeGameObjectRes>
  {
    // 0x060000FF  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000100  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.ChangeGameObjectRes value);
    // 0x06000101  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.ChangeGameObjectRes Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x06000102  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000028
  public class ChangeGameObjectResObjectSegment`1 : UsingTheirs.RemoteInspector.ChangeGameObjectRes
  {
    // 0x0400007A
    int[] __elementSizes;
    // 0x0400007B
    System.ArraySegment<byte> __originalBytes;
    // 0x0400007C
    ZeroFormatter.DirtyTracker __tracker;
    // 0x0400007D
    int __binaryLastIndex;
    // 0x0400007E
    byte[] __extraFixedBytes;
    // 0x0400007F
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, string> _error;
    // 0x04000080
    UsingTheirs.RemoteInspector.RemoteMethodCallResult _callResult;
    // 0x06000103  slot 4  no body
    public virtual string get_error();
    // 0x06000104  slot 5  no body
    public virtual void set_error(string value);
    // 0x06000105  slot 6  no body
    public virtual UsingTheirs.RemoteInspector.RemoteMethodCallResult get_callResult();
    // 0x06000106  slot 7  no body
    public virtual void set_callResult(UsingTheirs.RemoteInspector.RemoteMethodCallResult value);
    // 0x06000107  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x06000108  slot 8  no body
    public virtual sealed bool CanDirectCopy();
    // 0x06000109  slot 9  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x0600010A  slot 10  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x0600010B  slot 65535  no body
    private static void .cctor();
    // 0x17000036
    public T error { get; set; }
    // 0x17000037
    public T callResult { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000029
  public class ContextMenuGameObjectReqFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.ContextMenuGameObjectReq>
  {
    // 0x0600010C  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x0600010D  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.ContextMenuGameObjectReq value);
    // 0x0600010E  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.ContextMenuGameObjectReq Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x0600010F  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200002A
  public class ContextMenuGameObjectReqObjectSegment`1 : UsingTheirs.RemoteInspector.ContextMenuGameObjectReq
  {
    // 0x04000081
    int[] __elementSizes;
    // 0x04000082
    System.ArraySegment<byte> __originalBytes;
    // 0x04000083
    ZeroFormatter.DirtyTracker __tracker;
    // 0x04000084
    int __binaryLastIndex;
    // 0x04000085
    byte[] __extraFixedBytes;
    // 0x06000110  slot 4  no body
    public virtual int get_instanceId();
    // 0x06000111  slot 5  no body
    public virtual void set_instanceId(int value);
    // 0x06000112  slot 6  no body
    public virtual Action get_action();
    // 0x06000113  slot 7  no body
    public virtual void set_action(Action value);
    // 0x06000114  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x06000115  slot 8  no body
    public virtual sealed bool CanDirectCopy();
    // 0x06000116  slot 9  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x06000117  slot 10  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x06000118  slot 65535  no body
    private static void .cctor();
    // 0x17000038
    public T instanceId { get; set; }
    // 0x17000039
    public T action { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200002B
  public class RemoteUnityComponentFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RemoteUnityComponent>
  {
    // 0x06000119  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x0600011A  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RemoteUnityComponent value);
    // 0x0600011B  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RemoteUnityComponent Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x0600011C  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200002C
  public class RemoteUnityComponentObjectSegment`1 : UsingTheirs.RemoteInspector.RemoteUnityComponent
  {
    // 0x04000086
    int[] __elementSizes;
    // 0x04000087
    System.ArraySegment<byte> __originalBytes;
    // 0x04000088
    ZeroFormatter.DirtyTracker __tracker;
    // 0x04000089
    int __binaryLastIndex;
    // 0x0400008A
    byte[] __extraFixedBytes;
    // 0x0400008B
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, System.Collections.Generic.List<UsingTheirs.RemoteInspector.RemoteMember>> _members;
    // 0x0400008C
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, string> _name;
    // 0x0400008D
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, string> _aqn;
    // 0x0400008E
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, string> _error;
    // 0x0600011D  slot 6  no body
    public virtual int get_rid();
    // 0x0600011E  slot 7  no body
    public virtual void set_rid(int value);
    // 0x0600011F  slot 8  no body
    public virtual System.Collections.Generic.List<UsingTheirs.RemoteInspector.RemoteMember> get_members();
    // 0x06000120  slot 9  no body
    public virtual void set_members(System.Collections.Generic.List<UsingTheirs.RemoteInspector.RemoteMember> value);
    // 0x06000121  slot 10  no body
    public virtual int get_instanceId();
    // 0x06000122  slot 11  no body
    public virtual void set_instanceId(int value);
    // 0x06000123  slot 12  no body
    public virtual string get_name();
    // 0x06000124  slot 13  no body
    public virtual void set_name(string value);
    // 0x06000125  slot 14  no body
    public virtual string get_aqn();
    // 0x06000126  slot 15  no body
    public virtual void set_aqn(string value);
    // 0x06000127  slot 16  no body
    public virtual bool get_hasEnabled();
    // 0x06000128  slot 17  no body
    public virtual void set_hasEnabled(bool value);
    // 0x06000129  slot 18  no body
    public virtual bool get_enabled();
    // 0x0600012A  slot 19  no body
    public virtual void set_enabled(bool value);
    // 0x0600012B  slot 20  no body
    public virtual string get_error();
    // 0x0600012C  slot 21  no body
    public virtual void set_error(string value);
    // 0x0600012D  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x0600012E  slot 22  no body
    public virtual sealed bool CanDirectCopy();
    // 0x0600012F  slot 23  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x06000130  slot 24  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x06000131  slot 65535  no body
    private static void .cctor();
    // 0x1700003A
    public T rid { get; set; }
    // 0x1700003B
    public T members { get; set; }
    // 0x1700003C
    public T instanceId { get; set; }
    // 0x1700003D
    public T name { get; set; }
    // 0x1700003E
    public T aqn { get; set; }
    // 0x1700003F
    public T hasEnabled { get; set; }
    // 0x17000040
    public TProcessor enabled { get; set; }
    // 0x17000041
    public FieldType error { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200002D
  public class RemoteUnityGameObjectFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RemoteUnityGameObject>
  {
    // 0x06000132  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000133  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RemoteUnityGameObject value);
    // 0x06000134  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RemoteUnityGameObject Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x06000135  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200002E
  public class RemoteUnityGameObjectObjectSegment`1 : UsingTheirs.RemoteInspector.RemoteUnityGameObject
  {
    // 0x0400008F
    int[] __elementSizes;
    // 0x04000090
    System.ArraySegment<byte> __originalBytes;
    // 0x04000091
    ZeroFormatter.DirtyTracker __tracker;
    // 0x04000092
    int __binaryLastIndex;
    // 0x04000093
    byte[] __extraFixedBytes;
    // 0x04000094
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, System.Collections.Generic.List<UsingTheirs.RemoteInspector.RemoteMember>> _members;
    // 0x04000095
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, string> _name;
    // 0x04000096
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, UsingTheirs.RemoteInspector.RemoteValue> _active;
    // 0x04000097
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, UsingTheirs.RemoteInspector.RemoteUnityComponent[]> _components;
    // 0x04000098
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, System.Collections.Generic.List<UsingTheirs.RemoteInspector.RemoteUnityGameObject>> _childGameObjects;
    // 0x06000136  slot 6  no body
    public virtual int get_rid();
    // 0x06000137  slot 7  no body
    public virtual void set_rid(int value);
    // 0x06000138  slot 8  no body
    public virtual System.Collections.Generic.List<UsingTheirs.RemoteInspector.RemoteMember> get_members();
    // 0x06000139  slot 9  no body
    public virtual void set_members(System.Collections.Generic.List<UsingTheirs.RemoteInspector.RemoteMember> value);
    // 0x0600013A  slot 10  no body
    public virtual int get_instanceId();
    // 0x0600013B  slot 11  no body
    public virtual void set_instanceId(int value);
    // 0x0600013C  slot 12  no body
    public virtual string get_name();
    // 0x0600013D  slot 13  no body
    public virtual void set_name(string value);
    // 0x0600013E  slot 14  no body
    public virtual UsingTheirs.RemoteInspector.RemoteValue get_active();
    // 0x0600013F  slot 15  no body
    public virtual void set_active(UsingTheirs.RemoteInspector.RemoteValue value);
    // 0x06000140  slot 16  no body
    public virtual UsingTheirs.RemoteInspector.RemoteUnityComponent[] get_components();
    // 0x06000141  slot 17  no body
    public virtual void set_components(UsingTheirs.RemoteInspector.RemoteUnityComponent[] value);
    // 0x06000142  slot 18  no body
    public virtual int get_pendingChildCount();
    // 0x06000143  slot 19  no body
    public virtual void set_pendingChildCount(int value);
    // 0x06000144  slot 20  no body
    public virtual System.Collections.Generic.List<UsingTheirs.RemoteInspector.RemoteUnityGameObject> get_childGameObjects();
    // 0x06000145  slot 21  no body
    public virtual void set_childGameObjects(System.Collections.Generic.List<UsingTheirs.RemoteInspector.RemoteUnityGameObject> value);
    // 0x06000146  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x06000147  slot 24  no body
    public virtual sealed bool CanDirectCopy();
    // 0x06000148  slot 25  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x06000149  slot 26  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x0600014A  slot 65535  no body
    private static void .cctor();
    // 0x17000042
    public T rid { get; set; }
    // 0x17000043
    public T members { get; set; }
    // 0x17000044
    public T instanceId { get; set; }
    // 0x17000045
    public T name { get; set; }
    // 0x17000046
    public T active { get; set; }
    // 0x17000047
    public T components { get; set; }
    // 0x17000048
    public TProcessor pendingChildCount { get; set; }
    // 0x17000049
    public FieldType childGameObjects { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200002F
  public class ContextMenuGameObjectResFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.ContextMenuGameObjectRes>
  {
    // 0x0600014B  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x0600014C  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.ContextMenuGameObjectRes value);
    // 0x0600014D  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.ContextMenuGameObjectRes Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x0600014E  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000030
  public class ContextMenuGameObjectResObjectSegment`1 : UsingTheirs.RemoteInspector.ContextMenuGameObjectRes
  {
    // 0x04000099
    int[] __elementSizes;
    // 0x0400009A
    System.ArraySegment<byte> __originalBytes;
    // 0x0400009B
    ZeroFormatter.DirtyTracker __tracker;
    // 0x0400009C
    int __binaryLastIndex;
    // 0x0400009D
    byte[] __extraFixedBytes;
    // 0x0400009E
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, string> _error;
    // 0x0400009F
    UsingTheirs.RemoteInspector.RemoteUnityGameObject _newGameObject;
    // 0x0600014F  slot 4  no body
    public virtual string get_error();
    // 0x06000150  slot 5  no body
    public virtual void set_error(string value);
    // 0x06000151  slot 6  no body
    public virtual UsingTheirs.RemoteInspector.RemoteUnityGameObject get_newGameObject();
    // 0x06000152  slot 7  no body
    public virtual void set_newGameObject(UsingTheirs.RemoteInspector.RemoteUnityGameObject value);
    // 0x06000153  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x06000154  slot 8  no body
    public virtual sealed bool CanDirectCopy();
    // 0x06000155  slot 9  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x06000156  slot 10  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x06000157  slot 65535  no body
    private static void .cctor();
    // 0x1700004A
    public T error { get; set; }
    // 0x1700004B
    public T newGameObject { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000031
  public class CallStaticObjectMethodReqFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.CallStaticObjectMethodReq>
  {
    // 0x06000158  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000159  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.CallStaticObjectMethodReq value);
    // 0x0600015A  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.CallStaticObjectMethodReq Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x0600015B  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000032
  public class CallStaticObjectMethodReqObjectSegment`1 : UsingTheirs.RemoteInspector.CallStaticObjectMethodReq
  {
    // 0x040000A0
    int[] __elementSizes;
    // 0x040000A1
    System.ArraySegment<byte> __originalBytes;
    // 0x040000A2
    ZeroFormatter.DirtyTracker __tracker;
    // 0x040000A3
    int __binaryLastIndex;
    // 0x040000A4
    byte[] __extraFixedBytes;
    // 0x040000A5
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, string> _staticObjectAqn;
    // 0x040000A6
    UsingTheirs.RemoteInspector.RemoteMethodCall _methodCall;
    // 0x0600015C  slot 4  no body
    public virtual string get_staticObjectAqn();
    // 0x0600015D  slot 5  no body
    public virtual void set_staticObjectAqn(string value);
    // 0x0600015E  slot 6  no body
    public virtual UsingTheirs.RemoteInspector.RemoteMethodCall get_methodCall();
    // 0x0600015F  slot 7  no body
    public virtual void set_methodCall(UsingTheirs.RemoteInspector.RemoteMethodCall value);
    // 0x06000160  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x06000161  slot 8  no body
    public virtual sealed bool CanDirectCopy();
    // 0x06000162  slot 9  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x06000163  slot 10  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x06000164  slot 65535  no body
    private static void .cctor();
    // 0x1700004C
    public T staticObjectAqn { get; set; }
    // 0x1700004D
    public T methodCall { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000033
  public class CallStaticObjectMethodResFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.CallStaticObjectMethodRes>
  {
    // 0x06000165  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000166  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.CallStaticObjectMethodRes value);
    // 0x06000167  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.CallStaticObjectMethodRes Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x06000168  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000034
  public class CallStaticObjectMethodResObjectSegment`1 : UsingTheirs.RemoteInspector.CallStaticObjectMethodRes
  {
    // 0x040000A7
    int[] __elementSizes;
    // 0x040000A8
    System.ArraySegment<byte> __originalBytes;
    // 0x040000A9
    ZeroFormatter.DirtyTracker __tracker;
    // 0x040000AA
    int __binaryLastIndex;
    // 0x040000AB
    byte[] __extraFixedBytes;
    // 0x040000AC
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, string> _error;
    // 0x06000169  slot 4  no body
    public virtual string get_error();
    // 0x0600016A  slot 5  no body
    public virtual void set_error(string value);
    // 0x0600016B  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x0600016C  slot 6  no body
    public virtual sealed bool CanDirectCopy();
    // 0x0600016D  slot 7  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x0600016E  slot 8  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x0600016F  slot 65535  no body
    private static void .cctor();
    // 0x1700004E
    public T error { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000035
  public class ChangeStaticObjectReqFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.ChangeStaticObjectReq>
  {
    // 0x06000170  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000171  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.ChangeStaticObjectReq value);
    // 0x06000172  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.ChangeStaticObjectReq Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x06000173  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000036
  public class ChangeStaticObjectReqObjectSegment`1 : UsingTheirs.RemoteInspector.ChangeStaticObjectReq
  {
    // 0x040000AD
    int[] __elementSizes;
    // 0x040000AE
    System.ArraySegment<byte> __originalBytes;
    // 0x040000AF
    ZeroFormatter.DirtyTracker __tracker;
    // 0x040000B0
    int __binaryLastIndex;
    // 0x040000B1
    byte[] __extraFixedBytes;
    // 0x040000B2
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, string> _staticObjectAqn;
    // 0x040000B3
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, UsingTheirs.RemoteInspector.ChangedMember> _changedMember;
    // 0x040000B4
    UsingTheirs.RemoteInspector.RemoteMemberOptions _remoteMemberOptions;
    // 0x06000174  slot 4  no body
    public virtual string get_staticObjectAqn();
    // 0x06000175  slot 5  no body
    public virtual void set_staticObjectAqn(string value);
    // 0x06000176  slot 6  no body
    public virtual UsingTheirs.RemoteInspector.ChangedMember get_changedMember();
    // 0x06000177  slot 7  no body
    public virtual void set_changedMember(UsingTheirs.RemoteInspector.ChangedMember value);
    // 0x06000178  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RemoteMemberOptions get_remoteMemberOptions();
    // 0x06000179  slot 9  no body
    public virtual void set_remoteMemberOptions(UsingTheirs.RemoteInspector.RemoteMemberOptions value);
    // 0x0600017A  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x0600017B  slot 10  no body
    public virtual sealed bool CanDirectCopy();
    // 0x0600017C  slot 11  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x0600017D  slot 12  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x0600017E  slot 65535  no body
    private static void .cctor();
    // 0x1700004F
    public T staticObjectAqn { get; set; }
    // 0x17000050
    public T changedMember { get; set; }
    // 0x17000051
    public T remoteMemberOptions { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000037
  public class ChangeStaticObjectResFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.ChangeStaticObjectRes>
  {
    // 0x0600017F  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000180  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.ChangeStaticObjectRes value);
    // 0x06000181  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.ChangeStaticObjectRes Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x06000182  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000038
  public class ChangeStaticObjectResObjectSegment`1 : UsingTheirs.RemoteInspector.ChangeStaticObjectRes
  {
    // 0x040000B5
    int[] __elementSizes;
    // 0x040000B6
    System.ArraySegment<byte> __originalBytes;
    // 0x040000B7
    ZeroFormatter.DirtyTracker __tracker;
    // 0x040000B8
    int __binaryLastIndex;
    // 0x040000B9
    byte[] __extraFixedBytes;
    // 0x040000BA
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, string> _error;
    // 0x040000BB
    UsingTheirs.RemoteInspector.RemoteMethodCallResult _callResult;
    // 0x06000183  slot 4  no body
    public virtual string get_error();
    // 0x06000184  slot 5  no body
    public virtual void set_error(string value);
    // 0x06000185  slot 6  no body
    public virtual UsingTheirs.RemoteInspector.RemoteMethodCallResult get_callResult();
    // 0x06000186  slot 7  no body
    public virtual void set_callResult(UsingTheirs.RemoteInspector.RemoteMethodCallResult value);
    // 0x06000187  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x06000188  slot 8  no body
    public virtual sealed bool CanDirectCopy();
    // 0x06000189  slot 9  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x0600018A  slot 10  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x0600018B  slot 65535  no body
    private static void .cctor();
    // 0x17000052
    public T error { get; set; }
    // 0x17000053
    public T callResult { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000039
  public class RefreshStaticObjectsReqFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RefreshStaticObjectsReq>
  {
    // 0x0600018C  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x0600018D  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RefreshStaticObjectsReq value);
    // 0x0600018E  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RefreshStaticObjectsReq Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x0600018F  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200003A
  public class RefreshStaticObjectsReqObjectSegment`1 : UsingTheirs.RemoteInspector.RefreshStaticObjectsReq
  {
    // 0x040000BC
    int[] __elementSizes;
    // 0x040000BD
    System.ArraySegment<byte> __originalBytes;
    // 0x040000BE
    ZeroFormatter.DirtyTracker __tracker;
    // 0x040000BF
    int __binaryLastIndex;
    // 0x040000C0
    byte[] __extraFixedBytes;
    // 0x040000C1
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, string[]> _aqns;
    // 0x040000C2
    UsingTheirs.RemoteInspector.RemoteMemberOptions _remoteMemberOptions;
    // 0x06000190  slot 4  no body
    public virtual string[] get_aqns();
    // 0x06000191  slot 5  no body
    public virtual void set_aqns(string[] value);
    // 0x06000192  slot 6  no body
    public virtual UsingTheirs.RemoteInspector.RemoteMemberOptions get_remoteMemberOptions();
    // 0x06000193  slot 7  no body
    public virtual void set_remoteMemberOptions(UsingTheirs.RemoteInspector.RemoteMemberOptions value);
    // 0x06000194  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x06000195  slot 8  no body
    public virtual sealed bool CanDirectCopy();
    // 0x06000196  slot 9  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x06000197  slot 10  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x06000198  slot 65535  no body
    private static void .cctor();
    // 0x17000054
    public T aqns { get; set; }
    // 0x17000055
    public T remoteMemberOptions { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200003B
  public class RemoteStaticObjectFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RemoteStaticObject>
  {
    // 0x06000199  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x0600019A  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RemoteStaticObject value);
    // 0x0600019B  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RemoteStaticObject Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x0600019C  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200003C
  public class RemoteStaticObjectObjectSegment`1 : UsingTheirs.RemoteInspector.RemoteStaticObject
  {
    // 0x040000C3
    int[] __elementSizes;
    // 0x040000C4
    System.ArraySegment<byte> __originalBytes;
    // 0x040000C5
    ZeroFormatter.DirtyTracker __tracker;
    // 0x040000C6
    int __binaryLastIndex;
    // 0x040000C7
    byte[] __extraFixedBytes;
    // 0x040000C8
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, System.Collections.Generic.List<UsingTheirs.RemoteInspector.RemoteMember>> _members;
    // 0x040000C9
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, string> _aqn;
    // 0x0600019D  slot 6  no body
    public virtual int get_rid();
    // 0x0600019E  slot 7  no body
    public virtual void set_rid(int value);
    // 0x0600019F  slot 8  no body
    public virtual System.Collections.Generic.List<UsingTheirs.RemoteInspector.RemoteMember> get_members();
    // 0x060001A0  slot 9  no body
    public virtual void set_members(System.Collections.Generic.List<UsingTheirs.RemoteInspector.RemoteMember> value);
    // 0x060001A1  slot 10  no body
    public virtual string get_aqn();
    // 0x060001A2  slot 11  no body
    public virtual void set_aqn(string value);
    // 0x060001A3  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x060001A4  slot 12  no body
    public virtual sealed bool CanDirectCopy();
    // 0x060001A5  slot 13  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x060001A6  slot 14  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x060001A7  slot 65535  no body
    private static void .cctor();
    // 0x17000056
    public T rid { get; set; }
    // 0x17000057
    public T members { get; set; }
    // 0x17000058
    public T aqn { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200003D
  public class RefreshStaticObjectsResFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RefreshStaticObjectsRes>
  {
    // 0x060001A8  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060001A9  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RefreshStaticObjectsRes value);
    // 0x060001AA  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RefreshStaticObjectsRes Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x060001AB  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200003E
  public class RefreshStaticObjectsResObjectSegment`1 : UsingTheirs.RemoteInspector.RefreshStaticObjectsRes
  {
    // 0x040000CA
    int[] __elementSizes;
    // 0x040000CB
    System.ArraySegment<byte> __originalBytes;
    // 0x040000CC
    ZeroFormatter.DirtyTracker __tracker;
    // 0x040000CD
    int __binaryLastIndex;
    // 0x040000CE
    byte[] __extraFixedBytes;
    // 0x040000CF
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, string> _error;
    // 0x040000D0
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, UsingTheirs.RemoteInspector.RemoteStaticObject[]> _staticObjects;
    // 0x060001AC  slot 4  no body
    public virtual string get_error();
    // 0x060001AD  slot 5  no body
    public virtual void set_error(string value);
    // 0x060001AE  slot 6  no body
    public virtual UsingTheirs.RemoteInspector.RemoteStaticObject[] get_staticObjects();
    // 0x060001AF  slot 7  no body
    public virtual void set_staticObjects(UsingTheirs.RemoteInspector.RemoteStaticObject[] value);
    // 0x060001B0  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x060001B1  slot 8  no body
    public virtual sealed bool CanDirectCopy();
    // 0x060001B2  slot 9  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x060001B3  slot 10  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x060001B4  slot 65535  no body
    private static void .cctor();
    // 0x17000059
    public T error { get; set; }
    // 0x1700005A
    public T staticObjects { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200003F
  public class RefreshGameObjectReqFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RefreshGameObjectReq>
  {
    // 0x060001B5  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060001B6  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RefreshGameObjectReq value);
    // 0x060001B7  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RefreshGameObjectReq Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x060001B8  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000040
  public class RefreshGameObjectReqObjectSegment`1 : UsingTheirs.RemoteInspector.RefreshGameObjectReq
  {
    // 0x040000D1
    int[] __elementSizes;
    // 0x040000D2
    System.ArraySegment<byte> __originalBytes;
    // 0x040000D3
    ZeroFormatter.DirtyTracker __tracker;
    // 0x040000D4
    int __binaryLastIndex;
    // 0x040000D5
    byte[] __extraFixedBytes;
    // 0x040000D6
    UsingTheirs.RemoteInspector.RemoteMemberOptions _remoteMemberOptions;
    // 0x060001B9  slot 4  no body
    public virtual int get_instanceId();
    // 0x060001BA  slot 5  no body
    public virtual void set_instanceId(int value);
    // 0x060001BB  slot 6  no body
    public virtual bool get_includeComponents();
    // 0x060001BC  slot 7  no body
    public virtual void set_includeComponents(bool value);
    // 0x060001BD  slot 8  no body
    public virtual bool get_includeChildren();
    // 0x060001BE  slot 9  no body
    public virtual void set_includeChildren(bool value);
    // 0x060001BF  slot 10  no body
    public virtual UsingTheirs.RemoteInspector.RemoteMemberOptions get_remoteMemberOptions();
    // 0x060001C0  slot 11  no body
    public virtual void set_remoteMemberOptions(UsingTheirs.RemoteInspector.RemoteMemberOptions value);
    // 0x060001C1  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x060001C2  slot 12  no body
    public virtual sealed bool CanDirectCopy();
    // 0x060001C3  slot 13  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x060001C4  slot 14  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x060001C5  slot 65535  no body
    private static void .cctor();
    // 0x1700005B
    public T instanceId { get; set; }
    // 0x1700005C
    public T includeComponents { get; set; }
    // 0x1700005D
    public T includeChildren { get; set; }
    // 0x1700005E
    public T remoteMemberOptions { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000041
  public class RefreshGameObjectResFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RefreshGameObjectRes>
  {
    // 0x060001C6  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060001C7  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RefreshGameObjectRes value);
    // 0x060001C8  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RefreshGameObjectRes Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x060001C9  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000042
  public class RefreshGameObjectResObjectSegment`1 : UsingTheirs.RemoteInspector.RefreshGameObjectRes
  {
    // 0x040000D7
    int[] __elementSizes;
    // 0x040000D8
    System.ArraySegment<byte> __originalBytes;
    // 0x040000D9
    ZeroFormatter.DirtyTracker __tracker;
    // 0x040000DA
    int __binaryLastIndex;
    // 0x040000DB
    byte[] __extraFixedBytes;
    // 0x040000DC
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, string> _error;
    // 0x040000DD
    UsingTheirs.RemoteInspector.RemoteUnityGameObject _gameObject;
    // 0x060001CA  slot 4  no body
    public virtual string get_error();
    // 0x060001CB  slot 5  no body
    public virtual void set_error(string value);
    // 0x060001CC  slot 6  no body
    public virtual UsingTheirs.RemoteInspector.RemoteUnityGameObject get_gameObject();
    // 0x060001CD  slot 7  no body
    public virtual void set_gameObject(UsingTheirs.RemoteInspector.RemoteUnityGameObject value);
    // 0x060001CE  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x060001CF  slot 8  no body
    public virtual sealed bool CanDirectCopy();
    // 0x060001D0  slot 9  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x060001D1  slot 10  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x060001D2  slot 65535  no body
    private static void .cctor();
    // 0x1700005F
    public T error { get; set; }
    // 0x17000060
    public T gameObject { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000043
  public class RefreshHierarchyReqFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RefreshHierarchyReq>
  {
    // 0x060001D3  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060001D4  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RefreshHierarchyReq value);
    // 0x060001D5  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RefreshHierarchyReq Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x060001D6  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000044
  public class RefreshHierarchyReqObjectSegment`1 : UsingTheirs.RemoteInspector.RefreshHierarchyReq
  {
    // 0x040000DE
    int[] __elementSizes;
    // 0x040000DF
    System.ArraySegment<byte> __originalBytes;
    // 0x040000E0
    ZeroFormatter.DirtyTracker __tracker;
    // 0x040000E1
    int __binaryLastIndex;
    // 0x040000E2
    byte[] __extraFixedBytes;
    // 0x060001D7  slot 4  no body
    public virtual bool get_rootObjectsOnly();
    // 0x060001D8  slot 5  no body
    public virtual void set_rootObjectsOnly(bool value);
    // 0x060001D9  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x060001DA  slot 6  no body
    public virtual sealed bool CanDirectCopy();
    // 0x060001DB  slot 7  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x060001DC  slot 8  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x060001DD  slot 65535  no body
    private static void .cctor();
    // 0x17000061
    public T rootObjectsOnly { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000045
  public class RemoteSceneFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RemoteScene>
  {
    // 0x060001DE  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060001DF  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RemoteScene value);
    // 0x060001E0  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RemoteScene Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x060001E1  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000046
  public class RemoteSceneObjectSegment`1 : UsingTheirs.RemoteInspector.RemoteScene
  {
    // 0x040000E3
    int[] __elementSizes;
    // 0x040000E4
    System.ArraySegment<byte> __originalBytes;
    // 0x040000E5
    ZeroFormatter.DirtyTracker __tracker;
    // 0x040000E6
    int __binaryLastIndex;
    // 0x040000E7
    byte[] __extraFixedBytes;
    // 0x040000E8
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, string> _path;
    // 0x040000E9
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, UsingTheirs.RemoteInspector.RemoteUnityGameObject[]> _rootGameObjects;
    // 0x060001E2  slot 4  no body
    public virtual string get_path();
    // 0x060001E3  slot 5  no body
    public virtual void set_path(string value);
    // 0x060001E4  slot 6  no body
    public virtual bool get_isActive();
    // 0x060001E5  slot 7  no body
    public virtual void set_isActive(bool value);
    // 0x060001E6  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RemoteUnityGameObject[] get_rootGameObjects();
    // 0x060001E7  slot 9  no body
    public virtual void set_rootGameObjects(UsingTheirs.RemoteInspector.RemoteUnityGameObject[] value);
    // 0x060001E8  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x060001E9  slot 10  no body
    public virtual sealed bool CanDirectCopy();
    // 0x060001EA  slot 11  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x060001EB  slot 12  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x060001EC  slot 65535  no body
    private static void .cctor();
    // 0x17000062
    public T path { get; set; }
    // 0x17000063
    public T isActive { get; set; }
    // 0x17000064
    public T rootGameObjects { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000047
  public class RefreshHierarchyResFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RefreshHierarchyRes>
  {
    // 0x060001ED  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060001EE  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RefreshHierarchyRes value);
    // 0x060001EF  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RefreshHierarchyRes Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x060001F0  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000048
  public class RefreshHierarchyResObjectSegment`1 : UsingTheirs.RemoteInspector.RefreshHierarchyRes
  {
    // 0x040000EA
    int[] __elementSizes;
    // 0x040000EB
    System.ArraySegment<byte> __originalBytes;
    // 0x040000EC
    ZeroFormatter.DirtyTracker __tracker;
    // 0x040000ED
    int __binaryLastIndex;
    // 0x040000EE
    byte[] __extraFixedBytes;
    // 0x040000EF
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, string> _error;
    // 0x040000F0
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, UsingTheirs.RemoteInspector.RemoteScene[]> _scenes;
    // 0x060001F1  slot 4  no body
    public virtual string get_error();
    // 0x060001F2  slot 5  no body
    public virtual void set_error(string value);
    // 0x060001F3  slot 6  no body
    public virtual UsingTheirs.RemoteInspector.RemoteScene[] get_scenes();
    // 0x060001F4  slot 7  no body
    public virtual void set_scenes(UsingTheirs.RemoteInspector.RemoteScene[] value);
    // 0x060001F5  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x060001F6  slot 8  no body
    public virtual sealed bool CanDirectCopy();
    // 0x060001F7  slot 9  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x060001F8  slot 10  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x060001F9  slot 65535  no body
    private static void .cctor();
    // 0x17000065
    public T error { get; set; }
    // 0x17000066
    public T scenes { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000049
  public class RemoteFieldFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RemoteField>
  {
    // 0x060001FA  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060001FB  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RemoteField value);
    // 0x060001FC  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RemoteField Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x060001FD  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200004A
  public class RemoteFieldObjectSegment`1 : UsingTheirs.RemoteInspector.RemoteField
  {
    // 0x040000F1
    int[] __elementSizes;
    // 0x040000F2
    System.ArraySegment<byte> __originalBytes;
    // 0x040000F3
    ZeroFormatter.DirtyTracker __tracker;
    // 0x040000F4
    int __binaryLastIndex;
    // 0x040000F5
    byte[] __extraFixedBytes;
    // 0x040000F6
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, string> _name;
    // 0x040000F7
    UsingTheirs.RemoteInspector.RemoteType _type;
    // 0x040000F8
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, UsingTheirs.RemoteInspector.RemoteValue> _value;
    // 0x060001FE  slot 5  no body
    public virtual string get_name();
    // 0x060001FF  slot 6  no body
    public virtual void set_name(string value);
    // 0x06000200  slot 7  no body
    public virtual UsingTheirs.RemoteInspector.RemoteType get_type();
    // 0x06000201  slot 8  no body
    public virtual void set_type(UsingTheirs.RemoteInspector.RemoteType value);
    // 0x06000202  slot 9  no body
    public virtual UsingTheirs.RemoteInspector.RemoteValue get_value();
    // 0x06000203  slot 10  no body
    public virtual void set_value(UsingTheirs.RemoteInspector.RemoteValue value);
    // 0x06000204  slot 11  no body
    public virtual bool get_isPublic();
    // 0x06000205  slot 12  no body
    public virtual void set_isPublic(bool value);
    // 0x06000206  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x06000207  slot 13  no body
    public virtual sealed bool CanDirectCopy();
    // 0x06000208  slot 14  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x06000209  slot 15  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x0600020A  slot 65535  no body
    private static void .cctor();
    // 0x17000067
    public T name { get; set; }
    // 0x17000068
    public T type { get; set; }
    // 0x17000069
    public T value { get; set; }
    // 0x1700006A
    public T isPublic { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200004B
  public class RemotePropertyFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RemoteProperty>
  {
    // 0x0600020B  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x0600020C  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RemoteProperty value);
    // 0x0600020D  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RemoteProperty Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x0600020E  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200004C
  public class RemotePropertyObjectSegment`1 : UsingTheirs.RemoteInspector.RemoteProperty
  {
    // 0x040000F9
    int[] __elementSizes;
    // 0x040000FA
    System.ArraySegment<byte> __originalBytes;
    // 0x040000FB
    ZeroFormatter.DirtyTracker __tracker;
    // 0x040000FC
    int __binaryLastIndex;
    // 0x040000FD
    byte[] __extraFixedBytes;
    // 0x040000FE
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, string> _name;
    // 0x040000FF
    UsingTheirs.RemoteInspector.RemoteType _type;
    // 0x04000100
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, UsingTheirs.RemoteInspector.RemoteValue> _value;
    // 0x04000101
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, string> _error;
    // 0x0600020F  slot 5  no body
    public virtual string get_name();
    // 0x06000210  slot 6  no body
    public virtual void set_name(string value);
    // 0x06000211  slot 7  no body
    public virtual UsingTheirs.RemoteInspector.RemoteType get_type();
    // 0x06000212  slot 8  no body
    public virtual void set_type(UsingTheirs.RemoteInspector.RemoteType value);
    // 0x06000213  slot 9  no body
    public virtual UsingTheirs.RemoteInspector.RemoteValue get_value();
    // 0x06000214  slot 10  no body
    public virtual void set_value(UsingTheirs.RemoteInspector.RemoteValue value);
    // 0x06000215  slot 11  no body
    public virtual bool get_isPublicRead();
    // 0x06000216  slot 12  no body
    public virtual void set_isPublicRead(bool value);
    // 0x06000217  slot 13  no body
    public virtual bool get_isPublicWrite();
    // 0x06000218  slot 14  no body
    public virtual void set_isPublicWrite(bool value);
    // 0x06000219  slot 15  no body
    public virtual bool get_canRead();
    // 0x0600021A  slot 16  no body
    public virtual void set_canRead(bool value);
    // 0x0600021B  slot 17  no body
    public virtual bool get_canWrite();
    // 0x0600021C  slot 18  no body
    public virtual void set_canWrite(bool value);
    // 0x0600021D  slot 19  no body
    public virtual string get_error();
    // 0x0600021E  slot 20  no body
    public virtual void set_error(string value);
    // 0x0600021F  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x06000220  slot 21  no body
    public virtual sealed bool CanDirectCopy();
    // 0x06000221  slot 22  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x06000222  slot 23  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x06000223  slot 65535  no body
    private static void .cctor();
    // 0x1700006B
    public T name { get; set; }
    // 0x1700006C
    public T type { get; set; }
    // 0x1700006D
    public T value { get; set; }
    // 0x1700006E
    public T isPublicRead { get; set; }
    // 0x1700006F
    public T isPublicWrite { get; set; }
    // 0x17000070
    public T canRead { get; set; }
    // 0x17000071
    public TProcessor canWrite { get; set; }
    // 0x17000072
    public FieldType error { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200004D
  public class RemoteMethodParameterFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RemoteMethodParameter>
  {
    // 0x06000224  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000225  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RemoteMethodParameter value);
    // 0x06000226  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RemoteMethodParameter Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x06000227  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200004E
  public class RemoteMethodParameterObjectSegment`1 : UsingTheirs.RemoteInspector.RemoteMethodParameter
  {
    // 0x04000102
    int[] __elementSizes;
    // 0x04000103
    System.ArraySegment<byte> __originalBytes;
    // 0x04000104
    ZeroFormatter.DirtyTracker __tracker;
    // 0x04000105
    int __binaryLastIndex;
    // 0x04000106
    byte[] __extraFixedBytes;
    // 0x04000107
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, string> _name;
    // 0x04000108
    UsingTheirs.RemoteInspector.RemoteType _underlyingType;
    // 0x06000228  slot 4  no body
    public virtual string get_name();
    // 0x06000229  slot 5  no body
    public virtual void set_name(string value);
    // 0x0600022A  slot 6  no body
    public virtual UsingTheirs.RemoteInspector.RemoteType get_underlyingType();
    // 0x0600022B  slot 7  no body
    public virtual void set_underlyingType(UsingTheirs.RemoteInspector.RemoteType value);
    // 0x0600022C  slot 8  no body
    public virtual OutType get_outType();
    // 0x0600022D  slot 9  no body
    public virtual void set_outType(OutType value);
    // 0x0600022E  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x0600022F  slot 10  no body
    public virtual sealed bool CanDirectCopy();
    // 0x06000230  slot 11  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x06000231  slot 12  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x06000232  slot 65535  no body
    private static void .cctor();
    // 0x17000073
    public T name { get; set; }
    // 0x17000074
    public T underlyingType { get; set; }
    // 0x17000075
    public T outType { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200004F
  public class RemoteMethodFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RemoteMethod>
  {
    // 0x06000233  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000234  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RemoteMethod value);
    // 0x06000235  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RemoteMethod Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x06000236  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000050
  public class RemoteMethodObjectSegment`1 : UsingTheirs.RemoteInspector.RemoteMethod
  {
    // 0x04000109
    int[] __elementSizes;
    // 0x0400010A
    System.ArraySegment<byte> __originalBytes;
    // 0x0400010B
    ZeroFormatter.DirtyTracker __tracker;
    // 0x0400010C
    int __binaryLastIndex;
    // 0x0400010D
    byte[] __extraFixedBytes;
    // 0x0400010E
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, string> _name;
    // 0x0400010F
    UsingTheirs.RemoteInspector.RemoteType _type;
    // 0x04000110
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, UsingTheirs.RemoteInspector.RemoteValue> _value;
    // 0x04000111
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, UsingTheirs.RemoteInspector.RemoteMethodParameter[]> _parameters;
    // 0x06000237  slot 5  no body
    public virtual string get_name();
    // 0x06000238  slot 6  no body
    public virtual void set_name(string value);
    // 0x06000239  slot 7  no body
    public virtual UsingTheirs.RemoteInspector.RemoteType get_type();
    // 0x0600023A  slot 8  no body
    public virtual void set_type(UsingTheirs.RemoteInspector.RemoteType value);
    // 0x0600023B  slot 9  no body
    public virtual UsingTheirs.RemoteInspector.RemoteValue get_value();
    // 0x0600023C  slot 10  no body
    public virtual void set_value(UsingTheirs.RemoteInspector.RemoteValue value);
    // 0x0600023D  slot 11  no body
    public virtual bool get_isPublic();
    // 0x0600023E  slot 12  no body
    public virtual void set_isPublic(bool value);
    // 0x0600023F  slot 13  no body
    public virtual bool get_inherited();
    // 0x06000240  slot 14  no body
    public virtual void set_inherited(bool value);
    // 0x06000241  slot 15  no body
    public virtual UsingTheirs.RemoteInspector.RemoteMethodParameter[] get_parameters();
    // 0x06000242  slot 16  no body
    public virtual void set_parameters(UsingTheirs.RemoteInspector.RemoteMethodParameter[] value);
    // 0x06000243  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x06000244  slot 17  no body
    public virtual sealed bool CanDirectCopy();
    // 0x06000245  slot 18  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x06000246  slot 19  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x06000247  slot 65535  no body
    private static void .cctor();
    // 0x17000076
    public T name { get; set; }
    // 0x17000077
    public T type { get; set; }
    // 0x17000078
    public T value { get; set; }
    // 0x17000079
    public T isPublic { get; set; }
    // 0x1700007A
    public T inherited { get; set; }
    // 0x1700007B
    public T parameters { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000051
  public class RunScriptReqFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RunScriptReq>
  {
    // 0x06000248  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000249  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RunScriptReq value);
    // 0x0600024A  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RunScriptReq Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x0600024B  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000052
  public class RunScriptReqObjectSegment`1 : UsingTheirs.RemoteInspector.RunScriptReq
  {
    // 0x04000112
    int[] __elementSizes;
    // 0x04000113
    System.ArraySegment<byte> __originalBytes;
    // 0x04000114
    ZeroFormatter.DirtyTracker __tracker;
    // 0x04000115
    int __binaryLastIndex;
    // 0x04000116
    byte[] __extraFixedBytes;
    // 0x04000117
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, string> _scriptText;
    // 0x0600024C  slot 4  no body
    public virtual bool get_clearContext();
    // 0x0600024D  slot 5  no body
    public virtual void set_clearContext(bool value);
    // 0x0600024E  slot 6  no body
    public virtual string get_scriptText();
    // 0x0600024F  slot 7  no body
    public virtual void set_scriptText(string value);
    // 0x06000250  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x06000251  slot 8  no body
    public virtual sealed bool CanDirectCopy();
    // 0x06000252  slot 9  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x06000253  slot 10  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x06000254  slot 65535  no body
    private static void .cctor();
    // 0x1700007C
    public T clearContext { get; set; }
    // 0x1700007D
    public T scriptText { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000053
  public class RunScriptResFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RunScriptRes>
  {
    // 0x06000255  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000256  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RunScriptRes value);
    // 0x06000257  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RunScriptRes Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x06000258  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000054
  public class RunScriptResObjectSegment`1 : UsingTheirs.RemoteInspector.RunScriptRes
  {
    // 0x04000118
    int[] __elementSizes;
    // 0x04000119
    System.ArraySegment<byte> __originalBytes;
    // 0x0400011A
    ZeroFormatter.DirtyTracker __tracker;
    // 0x0400011B
    int __binaryLastIndex;
    // 0x0400011C
    byte[] __extraFixedBytes;
    // 0x0400011D
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, string> _error;
    // 0x0400011E
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, string> _resultText;
    // 0x06000259  slot 4  no body
    public virtual string get_error();
    // 0x0600025A  slot 5  no body
    public virtual void set_error(string value);
    // 0x0600025B  slot 6  no body
    public virtual string get_resultText();
    // 0x0600025C  slot 7  no body
    public virtual void set_resultText(string value);
    // 0x0600025D  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x0600025E  slot 8  no body
    public virtual sealed bool CanDirectCopy();
    // 0x0600025F  slot 9  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x06000260  slot 10  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x06000261  slot 65535  no body
    private static void .cctor();
    // 0x1700007E
    public T error { get; set; }
    // 0x1700007F
    public T resultText { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000055
  public class RemoteUnknownFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RemoteUnknown>
  {
    // 0x06000262  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000263  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RemoteUnknown value);
    // 0x06000264  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RemoteUnknown Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x06000265  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000056
  public class RemoteUnknownObjectSegment`1 : UsingTheirs.RemoteInspector.RemoteUnknown
  {
    // 0x0400011F
    int[] __elementSizes;
    // 0x04000120
    System.ArraySegment<byte> __originalBytes;
    // 0x04000121
    ZeroFormatter.DirtyTracker __tracker;
    // 0x04000122
    int __binaryLastIndex;
    // 0x04000123
    byte[] __extraFixedBytes;
    // 0x04000124
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, string> _message;
    // 0x06000266  slot 6  no body
    public virtual string get_message();
    // 0x06000267  slot 7  no body
    public virtual void set_message(string value);
    // 0x06000268  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x06000269  slot 8  no body
    public virtual sealed bool CanDirectCopy();
    // 0x0600026A  slot 9  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x0600026B  slot 10  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x0600026C  slot 65535  no body
    private static void .cctor();
    // 0x17000080
    public T message { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000057
  public class RemoteObjectFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RemoteObject>
  {
    // 0x0600026D  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x0600026E  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RemoteObject value);
    // 0x0600026F  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RemoteObject Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x06000270  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000058
  public class RemoteObjectObjectSegment`1 : UsingTheirs.RemoteInspector.RemoteObject
  {
    // 0x04000125
    int[] __elementSizes;
    // 0x04000126
    System.ArraySegment<byte> __originalBytes;
    // 0x04000127
    ZeroFormatter.DirtyTracker __tracker;
    // 0x04000128
    int __binaryLastIndex;
    // 0x04000129
    byte[] __extraFixedBytes;
    // 0x0400012A
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, System.Collections.Generic.List<UsingTheirs.RemoteInspector.RemoteMember>> _members;
    // 0x06000271  slot 6  no body
    public virtual int get_rid();
    // 0x06000272  slot 7  no body
    public virtual void set_rid(int value);
    // 0x06000273  slot 8  no body
    public virtual System.Collections.Generic.List<UsingTheirs.RemoteInspector.RemoteMember> get_members();
    // 0x06000274  slot 9  no body
    public virtual void set_members(System.Collections.Generic.List<UsingTheirs.RemoteInspector.RemoteMember> value);
    // 0x06000275  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x06000276  slot 10  no body
    public virtual sealed bool CanDirectCopy();
    // 0x06000277  slot 11  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x06000278  slot 12  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x06000279  slot 65535  no body
    private static void .cctor();
    // 0x17000081
    public T rid { get; set; }
    // 0x17000082
    public T members { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000059
  public class RemoteArrayFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RemoteArray>
  {
    // 0x0600027A  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x0600027B  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RemoteArray value);
    // 0x0600027C  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RemoteArray Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x0600027D  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200005A
  public class RemoteArrayObjectSegment`1 : UsingTheirs.RemoteInspector.RemoteArray
  {
    // 0x0400012B
    int[] __elementSizes;
    // 0x0400012C
    System.ArraySegment<byte> __originalBytes;
    // 0x0400012D
    ZeroFormatter.DirtyTracker __tracker;
    // 0x0400012E
    int __binaryLastIndex;
    // 0x0400012F
    byte[] __extraFixedBytes;
    // 0x04000130
    UsingTheirs.RemoteInspector.RemoteType _elementType;
    // 0x04000131
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, System.Collections.Generic.List<UsingTheirs.RemoteInspector.RemoteValue>> _elements;
    // 0x0600027E  slot 6  no body
    public virtual UsingTheirs.RemoteInspector.RemoteType get_elementType();
    // 0x0600027F  slot 7  no body
    public virtual void set_elementType(UsingTheirs.RemoteInspector.RemoteType value);
    // 0x06000280  slot 8  no body
    public virtual System.Collections.Generic.List<UsingTheirs.RemoteInspector.RemoteValue> get_elements();
    // 0x06000281  slot 9  no body
    public virtual void set_elements(System.Collections.Generic.List<UsingTheirs.RemoteInspector.RemoteValue> value);
    // 0x06000282  slot 10  no body
    public virtual bool get_limitedByShowOption();
    // 0x06000283  slot 11  no body
    public virtual void set_limitedByShowOption(bool value);
    // 0x06000284  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x06000285  slot 12  no body
    public virtual sealed bool CanDirectCopy();
    // 0x06000286  slot 13  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x06000287  slot 14  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x06000288  slot 65535  no body
    private static void .cctor();
    // 0x17000083
    public T elementType { get; set; }
    // 0x17000084
    public T elements { get; set; }
    // 0x17000085
    public T limitedByShowOption { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200005B
  public class RemoteVoidFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RemoteVoid>
  {
    // 0x06000289  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x0600028A  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RemoteVoid value);
    // 0x0600028B  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RemoteVoid Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x0600028C  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200005C
  public class RemoteVoidObjectSegment`1 : UsingTheirs.RemoteInspector.RemoteVoid
  {
    // 0x04000132
    int[] __elementSizes;
    // 0x04000133
    System.ArraySegment<byte> __originalBytes;
    // 0x04000134
    ZeroFormatter.DirtyTracker __tracker;
    // 0x04000135
    int __binaryLastIndex;
    // 0x04000136
    byte[] __extraFixedBytes;
    // 0x0600028D  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x0600028E  slot 6  no body
    public virtual sealed bool CanDirectCopy();
    // 0x0600028F  slot 7  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x06000290  slot 8  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x06000291  slot 65535  no body
    private static void .cctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200005D
  public class RemoteNullFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RemoteNull>
  {
    // 0x06000292  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000293  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RemoteNull value);
    // 0x06000294  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RemoteNull Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x06000295  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200005E
  public class RemoteNullObjectSegment`1 : UsingTheirs.RemoteInspector.RemoteNull
  {
    // 0x04000137
    int[] __elementSizes;
    // 0x04000138
    System.ArraySegment<byte> __originalBytes;
    // 0x04000139
    ZeroFormatter.DirtyTracker __tracker;
    // 0x0400013A
    int __binaryLastIndex;
    // 0x0400013B
    byte[] __extraFixedBytes;
    // 0x06000296  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x06000297  slot 6  no body
    public virtual sealed bool CanDirectCopy();
    // 0x06000298  slot 7  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x06000299  slot 8  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x0600029A  slot 65535  no body
    private static void .cctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200005F
  public class RemoteStringFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RemoteString>
  {
    // 0x0600029B  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x0600029C  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RemoteString value);
    // 0x0600029D  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RemoteString Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x0600029E  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000060
  public class RemoteStringObjectSegment`1 : UsingTheirs.RemoteInspector.RemoteString
  {
    // 0x0400013C
    int[] __elementSizes;
    // 0x0400013D
    System.ArraySegment<byte> __originalBytes;
    // 0x0400013E
    ZeroFormatter.DirtyTracker __tracker;
    // 0x0400013F
    int __binaryLastIndex;
    // 0x04000140
    byte[] __extraFixedBytes;
    // 0x04000141
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, string> _value;
    // 0x0600029F  slot 6  no body
    public virtual string get_value();
    // 0x060002A0  slot 7  no body
    public virtual void set_value(string value);
    // 0x060002A1  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x060002A2  slot 8  no body
    public virtual sealed bool CanDirectCopy();
    // 0x060002A3  slot 9  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x060002A4  slot 10  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x060002A5  slot 65535  no body
    private static void .cctor();
    // 0x17000086
    public T value { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000061
  public class RemoteBoolFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RemoteBool>
  {
    // 0x060002A6  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060002A7  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RemoteBool value);
    // 0x060002A8  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RemoteBool Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x060002A9  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000062
  public class RemoteBoolObjectSegment`1 : UsingTheirs.RemoteInspector.RemoteBool
  {
    // 0x04000142
    int[] __elementSizes;
    // 0x04000143
    System.ArraySegment<byte> __originalBytes;
    // 0x04000144
    ZeroFormatter.DirtyTracker __tracker;
    // 0x04000145
    int __binaryLastIndex;
    // 0x04000146
    byte[] __extraFixedBytes;
    // 0x060002AA  slot 6  no body
    public virtual bool get_value();
    // 0x060002AB  slot 7  no body
    public virtual void set_value(bool value);
    // 0x060002AC  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x060002AD  slot 8  no body
    public virtual sealed bool CanDirectCopy();
    // 0x060002AE  slot 9  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x060002AF  slot 10  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x060002B0  slot 65535  no body
    private static void .cctor();
    // 0x17000087
    public T value { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000063
  public class RemoteIntFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RemoteInt>
  {
    // 0x060002B1  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060002B2  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RemoteInt value);
    // 0x060002B3  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RemoteInt Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x060002B4  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000064
  public class RemoteIntObjectSegment`1 : UsingTheirs.RemoteInspector.RemoteInt
  {
    // 0x04000147
    int[] __elementSizes;
    // 0x04000148
    System.ArraySegment<byte> __originalBytes;
    // 0x04000149
    ZeroFormatter.DirtyTracker __tracker;
    // 0x0400014A
    int __binaryLastIndex;
    // 0x0400014B
    byte[] __extraFixedBytes;
    // 0x060002B5  slot 6  no body
    public virtual int get_value();
    // 0x060002B6  slot 7  no body
    public virtual void set_value(int value);
    // 0x060002B7  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x060002B8  slot 8  no body
    public virtual sealed bool CanDirectCopy();
    // 0x060002B9  slot 9  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x060002BA  slot 10  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x060002BB  slot 65535  no body
    private static void .cctor();
    // 0x17000088
    public T value { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000065
  public class RemoteFloatFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RemoteFloat>
  {
    // 0x060002BC  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060002BD  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RemoteFloat value);
    // 0x060002BE  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RemoteFloat Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x060002BF  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000066
  public class RemoteFloatObjectSegment`1 : UsingTheirs.RemoteInspector.RemoteFloat
  {
    // 0x0400014C
    int[] __elementSizes;
    // 0x0400014D
    System.ArraySegment<byte> __originalBytes;
    // 0x0400014E
    ZeroFormatter.DirtyTracker __tracker;
    // 0x0400014F
    int __binaryLastIndex;
    // 0x04000150
    byte[] __extraFixedBytes;
    // 0x060002C0  slot 6  no body
    public virtual float get_value();
    // 0x060002C1  slot 7  no body
    public virtual void set_value(float value);
    // 0x060002C2  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x060002C3  slot 8  no body
    public virtual sealed bool CanDirectCopy();
    // 0x060002C4  slot 9  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x060002C5  slot 10  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x060002C6  slot 65535  no body
    private static void .cctor();
    // 0x17000089
    public T value { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000067
  public class RemoteDoubleFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RemoteDouble>
  {
    // 0x060002C7  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060002C8  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RemoteDouble value);
    // 0x060002C9  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RemoteDouble Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x060002CA  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000068
  public class RemoteDoubleObjectSegment`1 : UsingTheirs.RemoteInspector.RemoteDouble
  {
    // 0x04000151
    int[] __elementSizes;
    // 0x04000152
    System.ArraySegment<byte> __originalBytes;
    // 0x04000153
    ZeroFormatter.DirtyTracker __tracker;
    // 0x04000154
    int __binaryLastIndex;
    // 0x04000155
    byte[] __extraFixedBytes;
    // 0x060002CB  slot 6  no body
    public virtual double get_value();
    // 0x060002CC  slot 7  no body
    public virtual void set_value(double value);
    // 0x060002CD  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x060002CE  slot 8  no body
    public virtual sealed bool CanDirectCopy();
    // 0x060002CF  slot 9  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x060002D0  slot 10  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x060002D1  slot 65535  no body
    private static void .cctor();
    // 0x1700008A
    public T value { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000069
  public class RemoteLongFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RemoteLong>
  {
    // 0x060002D2  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060002D3  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RemoteLong value);
    // 0x060002D4  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RemoteLong Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x060002D5  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200006A
  public class RemoteLongObjectSegment`1 : UsingTheirs.RemoteInspector.RemoteLong
  {
    // 0x04000156
    int[] __elementSizes;
    // 0x04000157
    System.ArraySegment<byte> __originalBytes;
    // 0x04000158
    ZeroFormatter.DirtyTracker __tracker;
    // 0x04000159
    int __binaryLastIndex;
    // 0x0400015A
    byte[] __extraFixedBytes;
    // 0x060002D6  slot 6  no body
    public virtual long get_value();
    // 0x060002D7  slot 7  no body
    public virtual void set_value(long value);
    // 0x060002D8  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x060002D9  slot 8  no body
    public virtual sealed bool CanDirectCopy();
    // 0x060002DA  slot 9  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x060002DB  slot 10  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x060002DC  slot 65535  no body
    private static void .cctor();
    // 0x1700008B
    public T value { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200006B
  public class RemoteBoundsFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RemoteBounds>
  {
    // 0x060002DD  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060002DE  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RemoteBounds value);
    // 0x060002DF  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RemoteBounds Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x060002E0  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200006C
  public class RemoteBoundsObjectSegment`1 : UsingTheirs.RemoteInspector.RemoteBounds
  {
    // 0x0400015B
    int[] __elementSizes;
    // 0x0400015C
    System.ArraySegment<byte> __originalBytes;
    // 0x0400015D
    ZeroFormatter.DirtyTracker __tracker;
    // 0x0400015E
    int __binaryLastIndex;
    // 0x0400015F
    byte[] __extraFixedBytes;
    // 0x04000160
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, UnityEngine.Bounds> _value;
    // 0x060002E1  slot 6  no body
    public virtual UnityEngine.Bounds get_value();
    // 0x060002E2  slot 7  no body
    public virtual void set_value(UnityEngine.Bounds value);
    // 0x060002E3  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x060002E4  slot 8  no body
    public virtual sealed bool CanDirectCopy();
    // 0x060002E5  slot 9  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x060002E6  slot 10  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x060002E7  slot 65535  no body
    private static void .cctor();
    // 0x1700008C
    public T value { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200006D
  public class RemoteVector2Formatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RemoteVector2>
  {
    // 0x060002E8  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060002E9  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RemoteVector2 value);
    // 0x060002EA  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RemoteVector2 Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x060002EB  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200006E
  public class RemoteVector2ObjectSegment`1 : UsingTheirs.RemoteInspector.RemoteVector2
  {
    // 0x04000161
    int[] __elementSizes;
    // 0x04000162
    System.ArraySegment<byte> __originalBytes;
    // 0x04000163
    ZeroFormatter.DirtyTracker __tracker;
    // 0x04000164
    int __binaryLastIndex;
    // 0x04000165
    byte[] __extraFixedBytes;
    // 0x04000166
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, UnityEngine.Vector2> _value;
    // 0x060002EC  slot 6  no body
    public virtual UnityEngine.Vector2 get_value();
    // 0x060002ED  slot 7  no body
    public virtual void set_value(UnityEngine.Vector2 value);
    // 0x060002EE  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x060002EF  slot 8  no body
    public virtual sealed bool CanDirectCopy();
    // 0x060002F0  slot 9  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x060002F1  slot 10  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x060002F2  slot 65535  no body
    private static void .cctor();
    // 0x1700008D
    public T value { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200006F
  public class RemoteVector3Formatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RemoteVector3>
  {
    // 0x060002F3  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060002F4  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RemoteVector3 value);
    // 0x060002F5  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RemoteVector3 Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x060002F6  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000070
  public class RemoteVector3ObjectSegment`1 : UsingTheirs.RemoteInspector.RemoteVector3
  {
    // 0x04000167
    int[] __elementSizes;
    // 0x04000168
    System.ArraySegment<byte> __originalBytes;
    // 0x04000169
    ZeroFormatter.DirtyTracker __tracker;
    // 0x0400016A
    int __binaryLastIndex;
    // 0x0400016B
    byte[] __extraFixedBytes;
    // 0x0400016C
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, UnityEngine.Vector3> _value;
    // 0x060002F7  slot 6  no body
    public virtual UnityEngine.Vector3 get_value();
    // 0x060002F8  slot 7  no body
    public virtual void set_value(UnityEngine.Vector3 value);
    // 0x060002F9  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x060002FA  slot 8  no body
    public virtual sealed bool CanDirectCopy();
    // 0x060002FB  slot 9  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x060002FC  slot 10  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x060002FD  slot 65535  no body
    private static void .cctor();
    // 0x1700008E
    public T value { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000071
  public class RemoteVector4Formatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RemoteVector4>
  {
    // 0x060002FE  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060002FF  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RemoteVector4 value);
    // 0x06000300  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RemoteVector4 Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x06000301  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000072
  public class RemoteVector4ObjectSegment`1 : UsingTheirs.RemoteInspector.RemoteVector4
  {
    // 0x0400016D
    int[] __elementSizes;
    // 0x0400016E
    System.ArraySegment<byte> __originalBytes;
    // 0x0400016F
    ZeroFormatter.DirtyTracker __tracker;
    // 0x04000170
    int __binaryLastIndex;
    // 0x04000171
    byte[] __extraFixedBytes;
    // 0x04000172
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, UnityEngine.Vector4> _value;
    // 0x06000302  slot 6  no body
    public virtual UnityEngine.Vector4 get_value();
    // 0x06000303  slot 7  no body
    public virtual void set_value(UnityEngine.Vector4 value);
    // 0x06000304  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x06000305  slot 8  no body
    public virtual sealed bool CanDirectCopy();
    // 0x06000306  slot 9  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x06000307  slot 10  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x06000308  slot 65535  no body
    private static void .cctor();
    // 0x1700008F
    public T value { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000073
  public class RemoteColorFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RemoteColor>
  {
    // 0x06000309  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x0600030A  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RemoteColor value);
    // 0x0600030B  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RemoteColor Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x0600030C  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000074
  public class RemoteColorObjectSegment`1 : UsingTheirs.RemoteInspector.RemoteColor
  {
    // 0x04000173
    int[] __elementSizes;
    // 0x04000174
    System.ArraySegment<byte> __originalBytes;
    // 0x04000175
    ZeroFormatter.DirtyTracker __tracker;
    // 0x04000176
    int __binaryLastIndex;
    // 0x04000177
    byte[] __extraFixedBytes;
    // 0x04000178
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, UnityEngine.Color> _value;
    // 0x0600030D  slot 6  no body
    public virtual UnityEngine.Color get_value();
    // 0x0600030E  slot 7  no body
    public virtual void set_value(UnityEngine.Color value);
    // 0x0600030F  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x06000310  slot 8  no body
    public virtual sealed bool CanDirectCopy();
    // 0x06000311  slot 9  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x06000312  slot 10  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x06000313  slot 65535  no body
    private static void .cctor();
    // 0x17000090
    public T value { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000075
  public class RemoteRectFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RemoteRect>
  {
    // 0x06000314  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000315  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RemoteRect value);
    // 0x06000316  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RemoteRect Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x06000317  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000076
  public class RemoteRectObjectSegment`1 : UsingTheirs.RemoteInspector.RemoteRect
  {
    // 0x04000179
    int[] __elementSizes;
    // 0x0400017A
    System.ArraySegment<byte> __originalBytes;
    // 0x0400017B
    ZeroFormatter.DirtyTracker __tracker;
    // 0x0400017C
    int __binaryLastIndex;
    // 0x0400017D
    byte[] __extraFixedBytes;
    // 0x0400017E
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, UnityEngine.Rect> _value;
    // 0x06000318  slot 6  no body
    public virtual UnityEngine.Rect get_value();
    // 0x06000319  slot 7  no body
    public virtual void set_value(UnityEngine.Rect value);
    // 0x0600031A  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x0600031B  slot 8  no body
    public virtual sealed bool CanDirectCopy();
    // 0x0600031C  slot 9  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x0600031D  slot 10  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x0600031E  slot 65535  no body
    private static void .cctor();
    // 0x17000091
    public T value { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000077
  public class RemoteBoundsIntFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RemoteBoundsInt>
  {
    // 0x0600031F  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000320  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RemoteBoundsInt value);
    // 0x06000321  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RemoteBoundsInt Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x06000322  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000078
  public class RemoteBoundsIntObjectSegment`1 : UsingTheirs.RemoteInspector.RemoteBoundsInt
  {
    // 0x0400017F
    int[] __elementSizes;
    // 0x04000180
    System.ArraySegment<byte> __originalBytes;
    // 0x04000181
    ZeroFormatter.DirtyTracker __tracker;
    // 0x04000182
    int __binaryLastIndex;
    // 0x04000183
    byte[] __extraFixedBytes;
    // 0x04000184
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, UnityEngine.BoundsInt> _value;
    // 0x06000323  slot 6  no body
    public virtual UnityEngine.BoundsInt get_value();
    // 0x06000324  slot 7  no body
    public virtual void set_value(UnityEngine.BoundsInt value);
    // 0x06000325  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x06000326  slot 8  no body
    public virtual sealed bool CanDirectCopy();
    // 0x06000327  slot 9  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x06000328  slot 10  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x06000329  slot 65535  no body
    private static void .cctor();
    // 0x17000092
    public T value { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000079
  public class RemoteRectIntFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RemoteRectInt>
  {
    // 0x0600032A  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x0600032B  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RemoteRectInt value);
    // 0x0600032C  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RemoteRectInt Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x0600032D  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200007A
  public class RemoteRectIntObjectSegment`1 : UsingTheirs.RemoteInspector.RemoteRectInt
  {
    // 0x04000185
    int[] __elementSizes;
    // 0x04000186
    System.ArraySegment<byte> __originalBytes;
    // 0x04000187
    ZeroFormatter.DirtyTracker __tracker;
    // 0x04000188
    int __binaryLastIndex;
    // 0x04000189
    byte[] __extraFixedBytes;
    // 0x0400018A
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, UnityEngine.RectInt> _value;
    // 0x0600032E  slot 6  no body
    public virtual UnityEngine.RectInt get_value();
    // 0x0600032F  slot 7  no body
    public virtual void set_value(UnityEngine.RectInt value);
    // 0x06000330  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x06000331  slot 8  no body
    public virtual sealed bool CanDirectCopy();
    // 0x06000332  slot 9  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x06000333  slot 10  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x06000334  slot 65535  no body
    private static void .cctor();
    // 0x17000093
    public T value { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200007B
  public class RemoteVector2IntFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RemoteVector2Int>
  {
    // 0x06000335  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000336  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RemoteVector2Int value);
    // 0x06000337  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RemoteVector2Int Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x06000338  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200007C
  public class RemoteVector2IntObjectSegment`1 : UsingTheirs.RemoteInspector.RemoteVector2Int
  {
    // 0x0400018B
    int[] __elementSizes;
    // 0x0400018C
    System.ArraySegment<byte> __originalBytes;
    // 0x0400018D
    ZeroFormatter.DirtyTracker __tracker;
    // 0x0400018E
    int __binaryLastIndex;
    // 0x0400018F
    byte[] __extraFixedBytes;
    // 0x04000190
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, UnityEngine.Vector2Int> _value;
    // 0x06000339  slot 6  no body
    public virtual UnityEngine.Vector2Int get_value();
    // 0x0600033A  slot 7  no body
    public virtual void set_value(UnityEngine.Vector2Int value);
    // 0x0600033B  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x0600033C  slot 8  no body
    public virtual sealed bool CanDirectCopy();
    // 0x0600033D  slot 9  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x0600033E  slot 10  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x0600033F  slot 65535  no body
    private static void .cctor();
    // 0x17000094
    public T value { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200007D
  public class RemoteVector3IntFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RemoteVector3Int>
  {
    // 0x06000340  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000341  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RemoteVector3Int value);
    // 0x06000342  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RemoteVector3Int Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x06000343  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200007E
  public class RemoteVector3IntObjectSegment`1 : UsingTheirs.RemoteInspector.RemoteVector3Int
  {
    // 0x04000191
    int[] __elementSizes;
    // 0x04000192
    System.ArraySegment<byte> __originalBytes;
    // 0x04000193
    ZeroFormatter.DirtyTracker __tracker;
    // 0x04000194
    int __binaryLastIndex;
    // 0x04000195
    byte[] __extraFixedBytes;
    // 0x04000196
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, UnityEngine.Vector3Int> _value;
    // 0x06000344  slot 6  no body
    public virtual UnityEngine.Vector3Int get_value();
    // 0x06000345  slot 7  no body
    public virtual void set_value(UnityEngine.Vector3Int value);
    // 0x06000346  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x06000347  slot 8  no body
    public virtual sealed bool CanDirectCopy();
    // 0x06000348  slot 9  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x06000349  slot 10  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x0600034A  slot 65535  no body
    private static void .cctor();
    // 0x17000095
    public T value { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200007F
  public class RemoteEnumFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RemoteEnum>
  {
    // 0x0600034B  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x0600034C  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RemoteEnum value);
    // 0x0600034D  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RemoteEnum Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x0600034E  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000080
  public class RemoteEnumObjectSegment`1 : UsingTheirs.RemoteInspector.RemoteEnum
  {
    // 0x04000197
    int[] __elementSizes;
    // 0x04000198
    System.ArraySegment<byte> __originalBytes;
    // 0x04000199
    ZeroFormatter.DirtyTracker __tracker;
    // 0x0400019A
    int __binaryLastIndex;
    // 0x0400019B
    byte[] __extraFixedBytes;
    // 0x0400019C
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, string> _value;
    // 0x0600034F  slot 6  no body
    public virtual string get_value();
    // 0x06000350  slot 7  no body
    public virtual void set_value(string value);
    // 0x06000351  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x06000352  slot 8  no body
    public virtual sealed bool CanDirectCopy();
    // 0x06000353  slot 9  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x06000354  slot 10  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x06000355  slot 65535  no body
    private static void .cctor();
    // 0x17000096
    public T value { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000081
  public class RemoteUnityObjectRefFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RemoteUnityObjectRef>
  {
    // 0x06000356  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000357  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RemoteUnityObjectRef value);
    // 0x06000358  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RemoteUnityObjectRef Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x06000359  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000082
  public class RemoteUnityObjectRefObjectSegment`1 : UsingTheirs.RemoteInspector.RemoteUnityObjectRef
  {
    // 0x0400019D
    int[] __elementSizes;
    // 0x0400019E
    System.ArraySegment<byte> __originalBytes;
    // 0x0400019F
    ZeroFormatter.DirtyTracker __tracker;
    // 0x040001A0
    int __binaryLastIndex;
    // 0x040001A1
    byte[] __extraFixedBytes;
    // 0x040001A2
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, string> _name;
    // 0x040001A3
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, string> _summary;
    // 0x0600035A  slot 6  no body
    public virtual int get_instanceID();
    // 0x0600035B  slot 7  no body
    public virtual void set_instanceID(int value);
    // 0x0600035C  slot 8  no body
    public virtual string get_name();
    // 0x0600035D  slot 9  no body
    public virtual void set_name(string value);
    // 0x0600035E  slot 10  no body
    public virtual string get_summary();
    // 0x0600035F  slot 11  no body
    public virtual void set_summary(string value);
    // 0x06000360  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x06000361  slot 12  no body
    public virtual sealed bool CanDirectCopy();
    // 0x06000362  slot 13  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x06000363  slot 14  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x06000364  slot 65535  no body
    private static void .cctor();
    // 0x17000097
    public T instanceID { get; set; }
    // 0x17000098
    public T name { get; set; }
    // 0x17000099
    public T summary { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000083
  public class RemoteUnityTextureRefFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RemoteUnityTextureRef>
  {
    // 0x06000365  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000366  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RemoteUnityTextureRef value);
    // 0x06000367  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RemoteUnityTextureRef Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x06000368  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000084
  public class RemoteUnityTextureRefObjectSegment`1 : UsingTheirs.RemoteInspector.RemoteUnityTextureRef
  {
    // 0x040001A4
    int[] __elementSizes;
    // 0x040001A5
    System.ArraySegment<byte> __originalBytes;
    // 0x040001A6
    ZeroFormatter.DirtyTracker __tracker;
    // 0x040001A7
    int __binaryLastIndex;
    // 0x040001A8
    byte[] __extraFixedBytes;
    // 0x040001A9
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, string> _name;
    // 0x040001AA
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, string> _summary;
    // 0x06000369  slot 6  no body
    public virtual int get_instanceID();
    // 0x0600036A  slot 7  no body
    public virtual void set_instanceID(int value);
    // 0x0600036B  slot 8  no body
    public virtual string get_name();
    // 0x0600036C  slot 9  no body
    public virtual void set_name(string value);
    // 0x0600036D  slot 10  no body
    public virtual string get_summary();
    // 0x0600036E  slot 11  no body
    public virtual void set_summary(string value);
    // 0x0600036F  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x06000370  slot 12  no body
    public virtual sealed bool CanDirectCopy();
    // 0x06000371  slot 13  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x06000372  slot 14  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x06000373  slot 65535  no body
    private static void .cctor();
    // 0x1700009A
    public T instanceID { get; set; }
    // 0x1700009B
    public T name { get; set; }
    // 0x1700009C
    public T summary { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000085
  public class RemoteUnityMaterialRefFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RemoteUnityMaterialRef>
  {
    // 0x06000374  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000375  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RemoteUnityMaterialRef value);
    // 0x06000376  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RemoteUnityMaterialRef Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x06000377  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000086
  public class RemoteUnityMaterialRefObjectSegment`1 : UsingTheirs.RemoteInspector.RemoteUnityMaterialRef
  {
    // 0x040001AB
    int[] __elementSizes;
    // 0x040001AC
    System.ArraySegment<byte> __originalBytes;
    // 0x040001AD
    ZeroFormatter.DirtyTracker __tracker;
    // 0x040001AE
    int __binaryLastIndex;
    // 0x040001AF
    byte[] __extraFixedBytes;
    // 0x040001B0
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, string> _name;
    // 0x040001B1
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, string> _summary;
    // 0x040001B2
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, string> _shaderName;
    // 0x06000378  slot 6  no body
    public virtual int get_instanceID();
    // 0x06000379  slot 7  no body
    public virtual void set_instanceID(int value);
    // 0x0600037A  slot 8  no body
    public virtual string get_name();
    // 0x0600037B  slot 9  no body
    public virtual void set_name(string value);
    // 0x0600037C  slot 10  no body
    public virtual string get_summary();
    // 0x0600037D  slot 11  no body
    public virtual void set_summary(string value);
    // 0x0600037E  slot 12  no body
    public virtual string get_shaderName();
    // 0x0600037F  slot 13  no body
    public virtual void set_shaderName(string value);
    // 0x06000380  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x06000381  slot 14  no body
    public virtual sealed bool CanDirectCopy();
    // 0x06000382  slot 15  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x06000383  slot 16  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x06000384  slot 65535  no body
    private static void .cctor();
    // 0x1700009D
    public T instanceID { get; set; }
    // 0x1700009E
    public T name { get; set; }
    // 0x1700009F
    public T summary { get; set; }
    // 0x170000A0
    public T shaderName { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000087
  public class RemoteUnityObjectFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RemoteUnityObject>
  {
    // 0x06000385  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000386  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RemoteUnityObject value);
    // 0x06000387  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RemoteUnityObject Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x06000388  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000088
  public class RemoteUnityObjectObjectSegment`1 : UsingTheirs.RemoteInspector.RemoteUnityObject
  {
    // 0x040001B3
    int[] __elementSizes;
    // 0x040001B4
    System.ArraySegment<byte> __originalBytes;
    // 0x040001B5
    ZeroFormatter.DirtyTracker __tracker;
    // 0x040001B6
    int __binaryLastIndex;
    // 0x040001B7
    byte[] __extraFixedBytes;
    // 0x040001B8
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, System.Collections.Generic.List<UsingTheirs.RemoteInspector.RemoteMember>> _members;
    // 0x040001B9
    ZeroFormatter.Segments.CacheSegment<TTypeResolver, string> _name;
    // 0x06000389  slot 6  no body
    public virtual int get_rid();
    // 0x0600038A  slot 7  no body
    public virtual void set_rid(int value);
    // 0x0600038B  slot 8  no body
    public virtual System.Collections.Generic.List<UsingTheirs.RemoteInspector.RemoteMember> get_members();
    // 0x0600038C  slot 9  no body
    public virtual void set_members(System.Collections.Generic.List<UsingTheirs.RemoteInspector.RemoteMember> value);
    // 0x0600038D  slot 10  no body
    public virtual int get_instanceId();
    // 0x0600038E  slot 11  no body
    public virtual void set_instanceId(int value);
    // 0x0600038F  slot 12  no body
    public virtual string get_name();
    // 0x06000390  slot 13  no body
    public virtual void set_name(string value);
    // 0x06000391  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker dirtyTracker, System.ArraySegment<byte> originalBytes);
    // 0x06000392  slot 14  no body
    public virtual sealed bool CanDirectCopy();
    // 0x06000393  slot 15  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x06000394  slot 16  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x06000395  slot 65535  no body
    private static void .cctor();
    // 0x170000A1
    public T rid { get; set; }
    // 0x170000A2
    public T members { get; set; }
    // 0x170000A3
    public T instanceId { get; set; }
    // 0x170000A4
    public T name { get; set; }
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000089
  public class ChangedMemberFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.ChangedMember>
  {
    // 0x040001BA
    System.Collections.Generic.IEqualityComparer<UsingTheirs.RemoteInspector.ChangedMemberType> comparer;
    // 0x040001BB
    UsingTheirs.RemoteInspector.ChangedMemberType[] unionKeys;
    // 0x06000396  slot 65535  no body
    public void .ctor();
    // 0x06000397  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000398  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.ChangedMember value);
    // 0x06000399  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.ChangedMember Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200008A
  public class RemoteMemberFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RemoteMember>
  {
    // 0x040001BC
    System.Collections.Generic.IEqualityComparer<UsingTheirs.RemoteInspector.RemoteMemberType> comparer;
    // 0x040001BD
    UsingTheirs.RemoteInspector.RemoteMemberType[] unionKeys;
    // 0x0600039A  slot 65535  no body
    public void .ctor();
    // 0x0600039B  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x0600039C  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RemoteMember value);
    // 0x0600039D  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RemoteMember Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200008B
  public class RemoteValueFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RemoteValue>
  {
    // 0x040001BE
    System.Collections.Generic.IEqualityComparer<UsingTheirs.RemoteInspector.RemoteValueType> comparer;
    // 0x040001BF
    UsingTheirs.RemoteInspector.RemoteValueType[] unionKeys;
    // 0x0600039E  slot 65535  no body
    public void .ctor();
    // 0x0600039F  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060003A0  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RemoteValue value);
    // 0x060003A1  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RemoteValue Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200008C
  public class ArrayChangeTypeFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.ArrayChangeType>
  {
    // 0x060003A2  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060003A3  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.ArrayChangeType value);
    // 0x060003A4  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.ArrayChangeType Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x060003A5  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200008D
  public class NullableArrayChangeTypeFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, System.Nullable<UsingTheirs.RemoteInspector.ArrayChangeType>>
  {
    // 0x060003A6  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060003A7  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, System.Nullable<UsingTheirs.RemoteInspector.ArrayChangeType> value);
    // 0x060003A8  slot 8  no body
    public virtual System.Nullable<UsingTheirs.RemoteInspector.ArrayChangeType> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x060003A9  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200008E
  public class ArrayChangeTypeEqualityComparer
  {
    // 0x060003AA  slot 4  RVA 0x02A150C4
    public virtual sealed bool Equals(UsingTheirs.RemoteInspector.ArrayChangeType x, UsingTheirs.RemoteInspector.ArrayChangeType y);
    // 0x060003AB  slot 5  RVA 0x02A150D0
    public virtual sealed int GetHashCode(UsingTheirs.RemoteInspector.ArrayChangeType x);
    // 0x060003AC  slot 65535  RVA 0x02A150D8
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200008F
  public class ChangedMemberTypeFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.ChangedMemberType>
  {
    // 0x060003AD  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060003AE  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.ChangedMemberType value);
    // 0x060003AF  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.ChangedMemberType Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x060003B0  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000090
  public class NullableChangedMemberTypeFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, System.Nullable<UsingTheirs.RemoteInspector.ChangedMemberType>>
  {
    // 0x060003B1  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060003B2  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, System.Nullable<UsingTheirs.RemoteInspector.ChangedMemberType> value);
    // 0x060003B3  slot 8  no body
    public virtual System.Nullable<UsingTheirs.RemoteInspector.ChangedMemberType> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x060003B4  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000091
  public class ChangedMemberTypeEqualityComparer
  {
    // 0x060003B5  slot 4  RVA 0x02A17EA8
    public virtual sealed bool Equals(UsingTheirs.RemoteInspector.ChangedMemberType x, UsingTheirs.RemoteInspector.ChangedMemberType y);
    // 0x060003B6  slot 5  RVA 0x02A17EB4
    public virtual sealed int GetHashCode(UsingTheirs.RemoteInspector.ChangedMemberType x);
    // 0x060003B7  slot 65535  RVA 0x02A17EBC
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000092
  public class ContextMenuGameObjectReq_ActionFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, Action>
  {
    // 0x060003B8  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060003B9  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, Action value);
    // 0x060003BA  slot 8  no body
    public virtual Action Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x060003BB  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000093
  public class NullableContextMenuGameObjectReq_ActionFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, System.Nullable<Action>>
  {
    // 0x060003BC  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060003BD  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, System.Nullable<Action> value);
    // 0x060003BE  slot 8  no body
    public virtual System.Nullable<Action> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x060003BF  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000094
  public class ContextMenuGameObjectReq_ActionEqualityComparer
  {
    // 0x060003C0  slot 4  RVA 0x02A17F5C
    public virtual sealed bool Equals(Action x, Action y);
    // 0x060003C1  slot 5  RVA 0x02A17F68
    public virtual sealed int GetHashCode(Action x);
    // 0x060003C2  slot 65535  RVA 0x02A17F70
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000095
  public class RemoteMemberTypeFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RemoteMemberType>
  {
    // 0x060003C3  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060003C4  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RemoteMemberType value);
    // 0x060003C5  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RemoteMemberType Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x060003C6  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000096
  public class NullableRemoteMemberTypeFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, System.Nullable<UsingTheirs.RemoteInspector.RemoteMemberType>>
  {
    // 0x060003C7  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060003C8  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, System.Nullable<UsingTheirs.RemoteInspector.RemoteMemberType> value);
    // 0x060003C9  slot 8  no body
    public virtual System.Nullable<UsingTheirs.RemoteInspector.RemoteMemberType> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x060003CA  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000097
  public class RemoteMemberTypeEqualityComparer
  {
    // 0x060003CB  slot 4  RVA 0x02A259A0
    public virtual sealed bool Equals(UsingTheirs.RemoteInspector.RemoteMemberType x, UsingTheirs.RemoteInspector.RemoteMemberType y);
    // 0x060003CC  slot 5  RVA 0x02A259AC
    public virtual sealed int GetHashCode(UsingTheirs.RemoteInspector.RemoteMemberType x);
    // 0x060003CD  slot 65535  RVA 0x02A259B4
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000098
  public class RemoteMethodParameter_OutTypeFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, OutType>
  {
    // 0x060003CE  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060003CF  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, OutType value);
    // 0x060003D0  slot 8  no body
    public virtual OutType Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x060003D1  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x02000099
  public class NullableRemoteMethodParameter_OutTypeFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, System.Nullable<OutType>>
  {
    // 0x060003D2  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060003D3  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, System.Nullable<OutType> value);
    // 0x060003D4  slot 8  no body
    public virtual System.Nullable<OutType> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x060003D5  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200009A
  public class RemoteMethodParameter_OutTypeEqualityComparer
  {
    // 0x060003D6  slot 4  RVA 0x02A25A8C
    public virtual sealed bool Equals(OutType x, OutType y);
    // 0x060003D7  slot 5  RVA 0x02A25A98
    public virtual sealed int GetHashCode(OutType x);
    // 0x060003D8  slot 65535  RVA 0x02A25AA0
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200009B
  public class RemoteValueTypeFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, UsingTheirs.RemoteInspector.RemoteValueType>
  {
    // 0x060003D9  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060003DA  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, UsingTheirs.RemoteInspector.RemoteValueType value);
    // 0x060003DB  slot 8  no body
    public virtual UsingTheirs.RemoteInspector.RemoteValueType Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x060003DC  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200009C
  public class NullableRemoteValueTypeFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, System.Nullable<UsingTheirs.RemoteInspector.RemoteValueType>>
  {
    // 0x060003DD  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060003DE  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, System.Nullable<UsingTheirs.RemoteInspector.RemoteValueType> value);
    // 0x060003DF  slot 8  no body
    public virtual System.Nullable<UsingTheirs.RemoteInspector.RemoteValueType> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x060003E0  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.DynamicObjectSegments.UsingTheirs.RemoteInspector
{
  // token 0x0200009D
  public class RemoteValueTypeEqualityComparer
  {
    // 0x060003E1  slot 4  RVA 0x02A272C8
    public virtual sealed bool Equals(UsingTheirs.RemoteInspector.RemoteValueType x, UsingTheirs.RemoteInspector.RemoteValueType y);
    // 0x060003E2  slot 5  RVA 0x02A272D4
    public virtual sealed int GetHashCode(UsingTheirs.RemoteInspector.RemoteValueType x);
    // 0x060003E3  slot 65535  RVA 0x02A272DC
    public void .ctor();
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x0200009E
  public sealed interface ArrayUtil
  {
    // 0x060003E4  slot 65535  RVA 0x02A150E0
    public static void ApplyChange(System.Collections.IList value, UsingTheirs.RemoteInspector.ArrayChangeType changeType, int length, int index, UsingTheirs.RemoteInspector.RemoteValue newValue, System.Type listType, System.Type elementType);
    // 0x060003E5  slot 65535  RVA 0x02A15E64
    private static void RemoveElementReadonlyImpl(System.Collections.IList value, int index, System.Type elementType);
    // 0x060003E6  slot 65535  RVA 0x02A15B80
    private static void InsertElementReadonlyImpl(System.Collections.IList value, int index, System.Type elementType, object newObject);
    // 0x060003E7  slot 65535  RVA 0x02A15630
    public static void ResizeArrayImpl(System.Collections.IList value, int newCount, System.Type elementType);
    // 0x060003E8  slot 65535  RVA 0x02A158B0
    public static void ResizeArrayReadonlyImpl(System.Collections.IList value, int newCount, System.Type elementType);
    // 0x060003E9  slot 65535  RVA 0x02A160D0
    public static object GetDefaultValue(System.Type type);
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x0200009F
  public sealed interface HandlerApplyGameObject
  {
    // 0x060003EA  slot 65535  RVA 0x02A19274
    public static UsingTheirs.RemoteInspector.ChangeGameObjectRes HandlerMain(UsingTheirs.RemoteInspector.ChangeGameObjectReq req);
    // 0x060003EB  slot 65535  RVA 0x02A1B0B0
    private static void SetComponentEnabled(UnityEngine.Component component, bool enabled);
    // 0x060003EC  slot 65535  RVA 0x02A1AFDC
    public static UnityEngine.Component FindComponent(int instanceId, UnityEngine.GameObject go);
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000A0
  public sealed interface HandlerApplyStaticObject
  {
    // 0x060003ED  slot 65535  RVA 0x02A1B290
    public static UsingTheirs.RemoteInspector.ChangeStaticObjectRes HandlerMain(UsingTheirs.RemoteInspector.ChangeStaticObjectReq req);
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000A1
  public sealed interface HandlerContextMenuGameObject
  {
    // 0x060003EE  slot 65535  RVA 0x02A1B690
    public static UsingTheirs.RemoteInspector.ContextMenuGameObjectRes HandlerMain(UsingTheirs.RemoteInspector.ContextMenuGameObjectReq req);
    // 0x060003EF  slot 65535  RVA 0x02A1B84C
    private static UnityEngine.GameObject DuplicateGameObject(UnityEngine.GameObject go);
    // 0x060003F0  slot 65535  RVA 0x02A1BC70
    private static void DeleteGameObject(UnityEngine.GameObject go);
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000A2
  public sealed interface HandlerManager
  {
    // 0x060003F1  slot 65535  RVA 0x02A1BCD4
    public static void AddHandlers(UsingTheirs.RemoteInspector.INetServer server);
    // 0x060003F2  slot 65535  RVA 0x02A1C120
    public static void RemoteHandlers(UsingTheirs.RemoteInspector.INetServer server);
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000A3
  public sealed interface HandlerRefreshGameObject
  {
    // 0x060003F3  slot 65535  RVA 0x02A1C370
    public static UsingTheirs.RemoteInspector.RefreshGameObjectRes HandlerMain(UsingTheirs.RemoteInspector.RefreshGameObjectReq req);
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000A4
  public sealed interface HandlerRefreshHierarchy
  {
    // 0x060003F4  slot 65535  RVA 0x02A1C4F0
    public static UsingTheirs.RemoteInspector.RefreshHierarchyRes HandlerMain(UsingTheirs.RemoteInspector.RefreshHierarchyReq req);
    // 0x060003F5  slot 65535  RVA 0x02A1C640
    private static UsingTheirs.RemoteInspector.RemoteScene[] CreateRemoteSceneArray(bool rootObjectsOnly);
    // 0x060003F6  slot 65535  RVA 0x02A1C9D4
    private static UsingTheirs.RemoteInspector.RemoteUnityGameObject[] CreateRemoteGameObjectArray(UnityEngine.GameObject[] gameObjects, bool rootObjectsOnly);
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000A5
  public sealed interface HandlerRefreshStaticObjects
  {
    // 0x060003F7  slot 65535  RVA 0x02A1CBA8
    public static UsingTheirs.RemoteInspector.RefreshStaticObjectsRes HandlerMain(UsingTheirs.RemoteInspector.RefreshStaticObjectsReq req);
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000A6
  public sealed interface HandlerUtil
  {
    // 0x060003F8  slot 65535  no body
    public static T NewResponse(string error);
  }
}

  // token 0x020000A8
  private sealed class <>c
  {
    // 0x040001C0
    <>c <>9;
    // 0x040001C1
    System.Func<string, bool> <>9__0_0;
    // 0x040001C2
    System.Func<UsingTheirs.RemoteInspector.RemoteMethodArgument, System.Type> <>9__0_1;
    // 0x06000402  slot 65535  RVA 0x02A2E7F8
    private static void .cctor();
    // 0x06000403  slot 65535  RVA 0x02A2E858
    public void .ctor();
    // 0x06000404  slot 65535  RVA 0x02A2E860
    internal bool <ApplyChangedMembers>b__0_0(string name);
    // 0x06000405  slot 65535  RVA 0x02A2E884
    internal System.Type <ApplyChangedMembers>b__0_1(UsingTheirs.RemoteInspector.RemoteMethodArgument arg);
  }

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000A7
  public sealed interface HelperChangedRemoteMembersApplier
  {
    // 0x060003F9  slot 65535  RVA 0x02A19778
    public static string ApplyChangedMembers(UsingTheirs.RemoteInspector.ChangedMember changedMember, object rootObject, System.Type rootObjectType, UsingTheirs.RemoteInspector.RemoteMemberOptions remoteMemberOptions, UsingTheirs.RemoteInspector.RemoteMethodCallResult callResult);
    // 0x060003FA  slot 65535  RVA 0x02A1D2E4
    private static object GetFieldOrPropertyValue(string name, object ownerObj, System.Type ownerType);
    // 0x060003FB  slot 65535  RVA 0x02A1D5FC
    private static void SetFieldOrPropertyValue(string name, object ownerObj, System.Type ownerType, UsingTheirs.RemoteInspector.RemoteValue value);
    // 0x060003FC  slot 65535  RVA 0x02A1D914
    private static System.Reflection.MemberInfo FindFieldOrPropertyInfo(string name, object ownerObj, System.Type ownerType);
    // 0x060003FD  slot 65535  RVA 0x02A1D9B4
    private static object GetValue(System.Reflection.MemberInfo memberInfo, object ownerObj);
    // 0x060003FE  slot 65535  RVA 0x02A1DBBC
    private static void SetValue(System.Reflection.MemberInfo memberInfo, object ownerObj, object value);
    // 0x060003FF  slot 65535  RVA 0x02A1E670
    private static System.Type GetType(System.Reflection.MemberInfo memberInfo);
    // 0x06000400  slot 65535  RVA 0x02A1DCDC
    private static System.Reflection.MethodInfo FindMethodInfo(string name, System.Type[] argumentTypes, object obj, System.Type type);
    // 0x06000401  slot 65535  RVA 0x02A1E760
    private static System.Reflection.BindingFlags GetBindingFlags(bool includeInstances, bool includeStatics);
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000A9
  public sealed interface HelperGameObjectFinder
  {
    // 0x040001C3
    UnityEngine.GameObject lastResult;
    // 0x06000406  slot 65535  RVA 0x02A195F0
    public static UnityEngine.GameObject FindGameObject(int instanceId);
    // 0x06000407  slot 65535  RVA 0x02A1E780
    private static UnityEngine.GameObject FindGameObjectInScene(int instanceId, UnityEngine.SceneManagement.Scene scene);
    // 0x06000408  slot 65535  RVA 0x02A1E87C
    private static UnityEngine.GameObject FindGameObjectInChildren(int instanceId, UnityEngine.GameObject gameObject);
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000AA
  public sealed interface HelperRemoteGameObjectCreator
  {
    // 0x06000409  slot 65535  RVA 0x02A1B8EC
    public static UsingTheirs.RemoteInspector.RemoteUnityGameObject CreateRemoteGameObject(UnityEngine.GameObject gameObject, bool includeComponents, bool includeChildren, UsingTheirs.RemoteInspector.RemoteMemberOptions remoteMemberOptions);
    // 0x0600040A  slot 65535  RVA 0x02A1EAE4
    private static UsingTheirs.RemoteInspector.RemoteUnityComponent[] CreateRemoteComponentArray(UnityEngine.GameObject gameObject, UsingTheirs.RemoteInspector.RemoteMemberOptions remoteMemberOptions);
    // 0x0600040B  slot 65535  RVA 0x02A1EF18
    private static void GetComponentEnabled(UnityEngine.Component component, bool hasEnabled, bool enabled);
  }
}

  // token 0x020000AC
  private sealed class <>c
  {
    // 0x040001C4
    <>c <>9;
    // 0x040001C5
    System.Func<System.Reflection.MethodInfo, bool> <>9__4_0;
    // 0x06000417  slot 65535  RVA 0x02A2E90C
    private static void .cctor();
    // 0x06000418  slot 65535  RVA 0x02A2E96C
    public void .ctor();
    // 0x06000419  slot 65535  RVA 0x02A2E974
    internal bool <CreateRemoteMethods>b__4_0(System.Reflection.MethodInfo mi);
  }

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000AB
  public sealed interface HelperRemoteMembersCreator
  {
    // 0x0600040C  slot 65535  RVA 0x02A1CE68
    public static System.Collections.Generic.List<UsingTheirs.RemoteInspector.RemoteMember> CreateRemoteMembers(UsingTheirs.RemoteInspector.MemberPath ownerPath, UsingTheirs.RemoteInspector.RemoteMemberOptions remoteMemberOptions, object obj, System.Type type);
    // 0x0600040D  slot 65535  RVA 0x02A1F088
    public static System.Collections.Generic.IEnumerable<UsingTheirs.RemoteInspector.RemoteMember> CreateRemoteFields(UsingTheirs.RemoteInspector.MemberPath ownerPath, UsingTheirs.RemoteInspector.RemoteMemberOptions remoteMemberOptions, object obj, System.Type type);
    // 0x0600040E  slot 65535  RVA 0x02A1F44C
    public static System.Collections.Generic.IEnumerable<UsingTheirs.RemoteInspector.RemoteMember> CreateRemoteProperties(UsingTheirs.RemoteInspector.MemberPath ownerPath, UsingTheirs.RemoteInspector.RemoteMemberOptions remoteMemberOptions, object obj, System.Type type);
    // 0x0600040F  slot 65535  RVA 0x02A20B18
    public static UsingTheirs.RemoteInspector.RemoteProperty CreateRemoteProperty(UsingTheirs.RemoteInspector.MemberPath ownerPath, UsingTheirs.RemoteInspector.RemoteMemberOptions remoteMemberOptions, object obj, System.Reflection.PropertyInfo property);
    // 0x06000410  slot 65535  RVA 0x02A1F6E8
    public static System.Collections.Generic.IEnumerable<UsingTheirs.RemoteInspector.RemoteMember> CreateRemoteMethods(UsingTheirs.RemoteInspector.MemberPath ownerPath, UsingTheirs.RemoteInspector.RemoteMemberOptions remoteMemberOptions, object obj, System.Type type);
    // 0x06000411  slot 65535  RVA 0x02A21178
    public static UsingTheirs.RemoteInspector.RemoteMethodParameter[] CreateRemoteParameterArray(UsingTheirs.RemoteInspector.MemberPath ownerPath, System.Reflection.MethodInfo mi);
    // 0x06000412  slot 65535  RVA 0x02A1FC60
    private static System.Reflection.BindingFlags GetBindingFlags(object obj, System.Type type, UsingTheirs.RemoteInspector.RemoteMemberOptions remoteMemberOptions);
    // 0x06000413  slot 65535  RVA 0x02A1E664
    public static UsingTheirs.RemoteInspector.RemoteValue CreateRemoteValue(UsingTheirs.RemoteInspector.MemberPath ownerPath, UsingTheirs.RemoteInspector.RemoteMemberOptions remoteMemberOptions, string name, System.Type type, object obj);
    // 0x06000414  slot 65535  RVA 0x02A213F8
    private static UsingTheirs.RemoteInspector.RemoteValue CreateRemoteValueImpl(UsingTheirs.RemoteInspector.MemberPath ownerPath, UsingTheirs.RemoteInspector.RemoteMemberOptions remoteMemberOptions, string name, System.Type type, object obj);
    // 0x06000415  slot 65535  RVA 0x02A2324C
    private static UsingTheirs.RemoteInspector.RemoteValue CreateRemoteObject(UsingTheirs.RemoteInspector.MemberPath ownerPath, UsingTheirs.RemoteInspector.RemoteMemberOptions remoteMemberOptions, string name, System.Type type, object obj);
    // 0x06000416  slot 65535  RVA 0x02A223F8
    private static UsingTheirs.RemoteInspector.RemoteValue CreateRemoteArray(UsingTheirs.RemoteInspector.MemberPath ownerPath, UsingTheirs.RemoteInspector.RemoteMemberOptions remoteMemberOptions, string name, System.Type type, object obj);
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000AD
  public sealed interface HelperSceneList
  {
    // 0x0600041A  slot 65535  RVA 0x02A1C870
    public static System.Collections.Generic.List<UnityEngine.SceneManagement.Scene> GetScenes();
    // 0x0600041B  slot 65535  RVA 0x02A23508
    private static UnityEngine.SceneManagement.Scene GetDontDestroyOnLoadScene();
  }
}

  // token 0x020000AF
  private sealed class <>c__DisplayClass2_0`2
  {
    // 0x040001C7
    System.Func<TReq, TRes> handler;
    // 0x0600041F  slot 65535  no body
    public void .ctor();
    // 0x06000420  slot 65535  no body
    internal int <AddHandler>g__HttpHandler|0(byte[] reqBuf, byte[] outBuf);
  }

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000AE
  public class HttpNetworkServer
  {
    // 0x040001C6
    UsingTheirs.RemoteInspector.ServerHttpJsonPost _impl;
    // 0x0600041C  slot 65535  RVA 0x02A235D4
    public void .ctor(UsingTheirs.RemoteInspector.ServerHttpJsonPost impl);
    // 0x0600041D  slot 4  no body
    public virtual sealed void AddHandler(string urlPath, System.Func<TReq, TRes> handler);
    // 0x0600041E  slot 5  RVA 0x02A23600
    public virtual sealed void RemoveHandler(string urlPath);
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000B0
  public sealed class Handler : System.MulticastDelegate
  {
    // 0x06000421  slot 65535  RVA 0x02A18E64
    public void .ctor(object object, System.IntPtr method);
    // 0x06000422  slot 13  RVA 0x02A18EC4
    public virtual UsingTheirs.RemoteInspector.BaseResponse Invoke(UsingTheirs.RemoteInspector.BaseRequest req);
    // 0x06000423  slot 14  RVA 0x02A19244
    public virtual System.IAsyncResult BeginInvoke(UsingTheirs.RemoteInspector.BaseRequest req, System.AsyncCallback callback, object object);
    // 0x06000424  slot 15  RVA 0x02A19268
    public virtual UsingTheirs.RemoteInspector.BaseResponse EndInvoke(System.IAsyncResult result);
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000B1
  public interface INetServer
  {
    // 0x06000425  slot 0  no body
    public virtual void AddHandler(string urlPath, System.Func<TReq, TRes> handler);
    // 0x06000426  slot 1  no body
    public virtual void RemoveHandler(string urlPath);
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000B2
  public class ObjectRef
  {
    // 0x040001C8
    string name;
    // 0x040001C9
    int instanceID;
    // 0x06000427  slot 65535  RVA 0x02A23860
    public void .ctor();
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000B3
  public class MaterialRef : UsingTheirs.RemoteInspector.ObjectRef
  {
    // 0x040001CA
    string shaderName;
    // 0x06000428  slot 65535  RVA 0x02A23858
    public void .ctor();
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000B4
  public class Texture2DRef : UsingTheirs.RemoteInspector.ObjectRef
  {
    // 0x040001CB
    UnityEngine.TextureFormat format;
    // 0x040001CC
    int width;
    // 0x040001CD
    int height;
    // 0x06000429  slot 65535  RVA 0x02A286C4
    public void .ctor();
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000B5
  public class Texture3DRef : UsingTheirs.RemoteInspector.ObjectRef
  {
    // 0x040001CE
    UnityEngine.TextureFormat format;
    // 0x040001CF
    int width;
    // 0x040001D0
    int height;
    // 0x040001D1
    int depth;
    // 0x0600042A  slot 65535  RVA 0x02A286CC
    public void .ctor();
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000B6
  public class TextureCubeRef : UsingTheirs.RemoteInspector.ObjectRef
  {
    // 0x040001D2
    UnityEngine.TextureFormat format;
    // 0x040001D3
    int width;
    // 0x040001D4
    int height;
    // 0x0600042B  slot 65535  RVA 0x02A286DC
    public void .ctor();
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000B7
  public class Texture2DArrayRef : UsingTheirs.RemoteInspector.ObjectRef
  {
    // 0x040001D5
    UnityEngine.TextureFormat format;
    // 0x040001D6
    int width;
    // 0x040001D7
    int height;
    // 0x040001D8
    int depth;
    // 0x0600042C  slot 65535  RVA 0x02A286BC
    public void .ctor();
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000B8
  public class TextureCubeArrayRef : UsingTheirs.RemoteInspector.ObjectRef
  {
    // 0x040001D9
    UnityEngine.TextureFormat format;
    // 0x040001DA
    int width;
    // 0x040001DB
    int height;
    // 0x040001DC
    int count;
    // 0x0600042D  slot 65535  RVA 0x02A286D4
    public void .ctor();
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000B9
  public class BaseRequest
  {
    // 0x0600042E  slot 65535  RVA 0x02A16118
    public void .ctor();
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000BA
  public class BaseResponse
  {
    // 0x040001DD
    string <error>k__BackingField;
    // 0x0600042F  slot 4  RVA 0x02A16120
    public virtual string get_error();
    // 0x06000430  slot 5  RVA 0x02A16128
    public virtual void set_error(string value);
    // 0x06000431  slot 65535  RVA 0x02A16130
    public void .ctor();
    // 0x170000A5
    public T error { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000BB
  public class ChangedComponent
  {
    // 0x040001DE
    int <instanceId>k__BackingField;
    // 0x040001DF
    bool <hasEnabled>k__BackingField;
    // 0x040001E0
    bool <enabled>k__BackingField;
    // 0x040001E1
    UsingTheirs.RemoteInspector.ChangedMember <changedMember>k__BackingField;
    // 0x06000432  slot 4  RVA 0x02A17DF8
    public virtual int get_instanceId();
    // 0x06000433  slot 5  RVA 0x02A17E00
    public virtual void set_instanceId(int value);
    // 0x06000434  slot 6  RVA 0x02A17E08
    public virtual bool get_hasEnabled();
    // 0x06000435  slot 7  RVA 0x02A17E10
    public virtual void set_hasEnabled(bool value);
    // 0x06000436  slot 8  RVA 0x02A17E1C
    public virtual bool get_enabled();
    // 0x06000437  slot 9  RVA 0x02A17E24
    public virtual void set_enabled(bool value);
    // 0x06000438  slot 10  RVA 0x02A17E30
    public virtual UsingTheirs.RemoteInspector.ChangedMember get_changedMember();
    // 0x06000439  slot 11  RVA 0x02A17E38
    public virtual void set_changedMember(UsingTheirs.RemoteInspector.ChangedMember value);
    // 0x0600043A  slot 65535  RVA 0x02A17E40
    public void .ctor();
    // 0x170000A6
    public T instanceId { get; set; }
    // 0x170000A7
    public T hasEnabled { get; set; }
    // 0x170000A8
    public T enabled { get; set; }
    // 0x170000A9
    public T changedMember { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000BC
  public class ChangedGameObject
  {
    // 0x040001E2
    int <instanceId>k__BackingField;
    // 0x040001E3
    UsingTheirs.RemoteInspector.ChangedMember <changedMember>k__BackingField;
    // 0x040001E4
    UsingTheirs.RemoteInspector.ChangedComponent <component>k__BackingField;
    // 0x0600043B  slot 4  RVA 0x02A17E48
    public virtual int get_instanceId();
    // 0x0600043C  slot 5  RVA 0x02A17E50
    public virtual void set_instanceId(int value);
    // 0x0600043D  slot 6  RVA 0x02A17E58
    public virtual UsingTheirs.RemoteInspector.ChangedMember get_changedMember();
    // 0x0600043E  slot 7  RVA 0x02A17E60
    public virtual void set_changedMember(UsingTheirs.RemoteInspector.ChangedMember value);
    // 0x0600043F  slot 8  RVA 0x02A17E68
    public virtual UsingTheirs.RemoteInspector.ChangedComponent get_component();
    // 0x06000440  slot 9  RVA 0x02A17E70
    public virtual void set_component(UsingTheirs.RemoteInspector.ChangedComponent value);
    // 0x06000441  slot 65535  RVA 0x02A17E78
    public void .ctor();
    // 0x170000AA
    public T instanceId { get; set; }
    // 0x170000AB
    public T changedMember { get; set; }
    // 0x170000AC
    public T component { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000BD
  public sealed enum ArrayChangeType
  {
    // 0x040001E5
    int value__;
    // 0x040001E6
    UsingTheirs.RemoteInspector.ArrayChangeType Resize;
    // 0x040001E7
    UsingTheirs.RemoteInspector.ArrayChangeType Insert;
    // 0x040001E8
    UsingTheirs.RemoteInspector.ArrayChangeType Delete;
    // 0x040001E9
    UsingTheirs.RemoteInspector.ArrayChangeType Append;
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000BE
  public sealed enum ChangedMemberType
  {
    // 0x040001EA
    int value__;
    // 0x040001EB
    UsingTheirs.RemoteInspector.ChangedMemberType SetValue;
    // 0x040001EC
    UsingTheirs.RemoteInspector.ChangedMemberType ModifyArray;
    // 0x040001ED
    UsingTheirs.RemoteInspector.ChangedMemberType MethodCall;
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000BF
  public interface ChangedMember
  {
    // 0x040001EE
    string <ownerPath>k__BackingField;
    // 0x040001EF
    string <name>k__BackingField;
    // 0x06000442  slot 4  no body
    public virtual UsingTheirs.RemoteInspector.ChangedMemberType get_unionKey();
    // 0x06000443  slot 5  RVA 0x02A17E80
    public virtual string get_ownerPath();
    // 0x06000444  slot 6  RVA 0x02A17E88
    public virtual void set_ownerPath(string value);
    // 0x06000445  slot 7  RVA 0x02A17E90
    public virtual string get_name();
    // 0x06000446  slot 8  RVA 0x02A17E98
    public virtual void set_name(string value);
    // 0x06000447  slot 65535  RVA 0x02A17EA0
    protected void .ctor();
    // 0x170000AD
    public T unionKey { get; set; }
    // 0x170000AE
    public T ownerPath { get; set; }
    // 0x170000AF
    public T name { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000C0
  public class ChangedValue : UsingTheirs.RemoteInspector.ChangedMember
  {
    // 0x040001F0
    UsingTheirs.RemoteInspector.RemoteValue <value>k__BackingField;
    // 0x06000448  slot 4  RVA 0x02A17EEC
    public virtual UsingTheirs.RemoteInspector.ChangedMemberType get_unionKey();
    // 0x06000449  slot 9  RVA 0x02A17EF4
    public virtual UsingTheirs.RemoteInspector.RemoteValue get_value();
    // 0x0600044A  slot 10  RVA 0x02A17EFC
    public virtual void set_value(UsingTheirs.RemoteInspector.RemoteValue value);
    // 0x0600044B  slot 65535  RVA 0x02A17F04
    public void .ctor();
    // 0x170000B0
    public T unionKey { get; set; }
    // 0x170000B1
    public T value { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000C1
  public class ModifedArray : UsingTheirs.RemoteInspector.ChangedMember
  {
    // 0x040001F1
    UsingTheirs.RemoteInspector.ArrayChangeType <type>k__BackingField;
    // 0x040001F2
    int <length>k__BackingField;
    // 0x040001F3
    int <index>k__BackingField;
    // 0x040001F4
    UsingTheirs.RemoteInspector.RemoteValue <value>k__BackingField;
    // 0x0600044C  slot 4  RVA 0x02A23B8C
    public virtual UsingTheirs.RemoteInspector.ChangedMemberType get_unionKey();
    // 0x0600044D  slot 9  RVA 0x02A23B94
    public virtual UsingTheirs.RemoteInspector.ArrayChangeType get_type();
    // 0x0600044E  slot 10  RVA 0x02A23B9C
    public virtual void set_type(UsingTheirs.RemoteInspector.ArrayChangeType value);
    // 0x0600044F  slot 11  RVA 0x02A23BA4
    public virtual int get_length();
    // 0x06000450  slot 12  RVA 0x02A23BAC
    public virtual void set_length(int value);
    // 0x06000451  slot 13  RVA 0x02A23BB4
    public virtual int get_index();
    // 0x06000452  slot 14  RVA 0x02A23BBC
    public virtual void set_index(int value);
    // 0x06000453  slot 15  RVA 0x02A23BC4
    public virtual UsingTheirs.RemoteInspector.RemoteValue get_value();
    // 0x06000454  slot 16  RVA 0x02A23BCC
    public virtual void set_value(UsingTheirs.RemoteInspector.RemoteValue value);
    // 0x06000455  slot 3  RVA 0x02A23BD4
    public virtual string ToString();
    // 0x06000456  slot 65535  RVA 0x02A23E10
    public void .ctor();
    // 0x170000B2
    public T unionKey { get; set; }
    // 0x170000B3
    public T type { get; set; }
    // 0x170000B4
    public T length { get; set; }
    // 0x170000B5
    public T index { get; set; }
    // 0x170000B6
    public T value { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000C2
  public class RemoteMethodCall : UsingTheirs.RemoteInspector.ChangedMember
  {
    // 0x040001F5
    UsingTheirs.RemoteInspector.RemoteMethodArgument[] <arguments>k__BackingField;
    // 0x040001F6
    string displayName;
    // 0x06000457  slot 4  RVA 0x02A25A0C
    public virtual UsingTheirs.RemoteInspector.ChangedMemberType get_unionKey();
    // 0x06000458  slot 9  RVA 0x02A25A14
    public virtual UsingTheirs.RemoteInspector.RemoteMethodArgument[] get_arguments();
    // 0x06000459  slot 10  RVA 0x02A25A1C
    public virtual void set_arguments(UsingTheirs.RemoteInspector.RemoteMethodArgument[] value);
    // 0x0600045A  slot 65535  RVA 0x02A25A24
    public void .ctor();
    // 0x170000B7
    public T unionKey { get; set; }
    // 0x170000B8
    public T arguments { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000C3
  public class ChangedScene
  {
    // 0x040001F7
    string <path>k__BackingField;
    // 0x040001F8
    UsingTheirs.RemoteInspector.ChangedGameObject[] <rootGameObjects>k__BackingField;
    // 0x0600045B  slot 4  RVA 0x02A17EC4
    public virtual string get_path();
    // 0x0600045C  slot 5  RVA 0x02A17ECC
    public virtual void set_path(string value);
    // 0x0600045D  slot 6  RVA 0x02A17ED4
    public virtual UsingTheirs.RemoteInspector.ChangedGameObject[] get_rootGameObjects();
    // 0x0600045E  slot 7  RVA 0x02A17EDC
    public virtual void set_rootGameObjects(UsingTheirs.RemoteInspector.ChangedGameObject[] value);
    // 0x0600045F  slot 65535  RVA 0x02A17EE4
    public void .ctor();
    // 0x170000B9
    public T path { get; set; }
    // 0x170000BA
    public T rootGameObjects { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000C4
  public class ChangeGameObjectReq : UsingTheirs.RemoteInspector.BaseRequest
  {
    // 0x040001F9
    UsingTheirs.RemoteInspector.ChangedGameObject <gameObject>k__BackingField;
    // 0x040001FA
    UsingTheirs.RemoteInspector.RemoteMemberOptions <remoteMemberOptions>k__BackingField;
    // 0x06000460  slot 4  RVA 0x02A17D68
    public virtual UsingTheirs.RemoteInspector.ChangedGameObject get_gameObject();
    // 0x06000461  slot 5  RVA 0x02A17D70
    public virtual void set_gameObject(UsingTheirs.RemoteInspector.ChangedGameObject value);
    // 0x06000462  slot 6  RVA 0x02A17D78
    public virtual UsingTheirs.RemoteInspector.RemoteMemberOptions get_remoteMemberOptions();
    // 0x06000463  slot 7  RVA 0x02A17D80
    public virtual void set_remoteMemberOptions(UsingTheirs.RemoteInspector.RemoteMemberOptions value);
    // 0x06000464  slot 65535  RVA 0x02A17D88
    public void .ctor();
    // 0x170000BB
    public T gameObject { get; set; }
    // 0x170000BC
    public T remoteMemberOptions { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000C5
  public class ChangeGameObjectRes : UsingTheirs.RemoteInspector.BaseResponse
  {
    // 0x040001FB
    UsingTheirs.RemoteInspector.RemoteMethodCallResult <callResult>k__BackingField;
    // 0x06000465  slot 6  RVA 0x02A17D90
    public virtual UsingTheirs.RemoteInspector.RemoteMethodCallResult get_callResult();
    // 0x06000466  slot 7  RVA 0x02A17D98
    public virtual void set_callResult(UsingTheirs.RemoteInspector.RemoteMethodCallResult value);
    // 0x06000467  slot 65535  RVA 0x02A17DA0
    public void .ctor();
    // 0x170000BD
    public T callResult { get; set; }
  }
}

  // token 0x020000C7
  public sealed enum Action
  {
    // 0x040001FE
    int value__;
    // 0x040001FF
    Action None;
    // 0x04000200
    Action Duplicate;
    // 0x04000201
    Action Delete;
  }

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000C6
  public class ContextMenuGameObjectReq : UsingTheirs.RemoteInspector.BaseRequest
  {
    // 0x040001FC
    int <instanceId>k__BackingField;
    // 0x040001FD
    Action <action>k__BackingField;
    // 0x06000468  slot 4  RVA 0x02A17F34
    public virtual int get_instanceId();
    // 0x06000469  slot 5  RVA 0x02A17F3C
    public virtual void set_instanceId(int value);
    // 0x0600046A  slot 6  RVA 0x02A17F44
    public virtual Action get_action();
    // 0x0600046B  slot 7  RVA 0x02A17F4C
    public virtual void set_action(Action value);
    // 0x0600046C  slot 65535  RVA 0x02A17F54
    public void .ctor();
    // 0x170000BE
    public T instanceId { get; set; }
    // 0x170000BF
    public T action { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000C8
  public class ContextMenuGameObjectRes : UsingTheirs.RemoteInspector.BaseResponse
  {
    // 0x04000202
    UsingTheirs.RemoteInspector.RemoteUnityGameObject <newGameObject>k__BackingField;
    // 0x0600046D  slot 6  RVA 0x02A17F78
    public virtual UsingTheirs.RemoteInspector.RemoteUnityGameObject get_newGameObject();
    // 0x0600046E  slot 7  RVA 0x02A17F80
    public virtual void set_newGameObject(UsingTheirs.RemoteInspector.RemoteUnityGameObject value);
    // 0x0600046F  slot 65535  RVA 0x02A17F88
    public void .ctor();
    // 0x170000C0
    public T newGameObject { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000C9
  public class RemoteMemberOptions
  {
    // 0x04000203
    bool <includeFields>k__BackingField;
    // 0x04000204
    bool <includeProperties>k__BackingField;
    // 0x04000205
    bool <includeMethods>k__BackingField;
    // 0x04000206
    bool <includeNonPublic>k__BackingField;
    // 0x04000207
    bool <includeReadonlyProperties>k__BackingField;
    // 0x04000208
    bool <includeInheritedMethods>k__BackingField;
    // 0x04000209
    bool <includeFieldsOnlyInNested>k__BackingField;
    // 0x0400020A
    int <maxObjectDepth>k__BackingField;
    // 0x0400020B
    int <maxArrayLength>k__BackingField;
    // 0x06000470  slot 4  RVA 0x02A258F4
    public virtual bool get_includeFields();
    // 0x06000471  slot 5  RVA 0x02A258FC
    public virtual void set_includeFields(bool value);
    // 0x06000472  slot 6  RVA 0x02A25908
    public virtual bool get_includeProperties();
    // 0x06000473  slot 7  RVA 0x02A25910
    public virtual void set_includeProperties(bool value);
    // 0x06000474  slot 8  RVA 0x02A2591C
    public virtual bool get_includeMethods();
    // 0x06000475  slot 9  RVA 0x02A25924
    public virtual void set_includeMethods(bool value);
    // 0x06000476  slot 10  RVA 0x02A25930
    public virtual bool get_includeNonPublic();
    // 0x06000477  slot 11  RVA 0x02A25938
    public virtual void set_includeNonPublic(bool value);
    // 0x06000478  slot 12  RVA 0x02A25944
    public virtual bool get_includeReadonlyProperties();
    // 0x06000479  slot 13  RVA 0x02A2594C
    public virtual void set_includeReadonlyProperties(bool value);
    // 0x0600047A  slot 14  RVA 0x02A25958
    public virtual bool get_includeInheritedMethods();
    // 0x0600047B  slot 15  RVA 0x02A25960
    public virtual void set_includeInheritedMethods(bool value);
    // 0x0600047C  slot 16  RVA 0x02A2596C
    public virtual bool get_includeFieldsOnlyInNested();
    // 0x0600047D  slot 17  RVA 0x02A25974
    public virtual void set_includeFieldsOnlyInNested(bool value);
    // 0x0600047E  slot 18  RVA 0x02A25980
    public virtual int get_maxObjectDepth();
    // 0x0600047F  slot 19  RVA 0x02A25988
    public virtual void set_maxObjectDepth(int value);
    // 0x06000480  slot 20  RVA 0x02A25990
    public virtual int get_maxArrayLength();
    // 0x06000481  slot 21  RVA 0x02A25998
    public virtual void set_maxArrayLength(int value);
    // 0x06000482  slot 65535  RVA 0x02A1F028
    public bool get_excludeAllMembers();
    // 0x06000483  slot 65535  RVA 0x02A1CB58
    public void ExcludeAllMembers();
    // 0x06000484  slot 65535  RVA 0x02A1CB50
    public void .ctor();
    // 0x170000C1
    public T includeFields { get; set; }
    // 0x170000C2
    public T includeProperties { get; set; }
    // 0x170000C3
    public T includeMethods { get; set; }
    // 0x170000C4
    public T includeNonPublic { get; set; }
    // 0x170000C5
    public T includeReadonlyProperties { get; set; }
    // 0x170000C6
    public T includeInheritedMethods { get; set; }
    // 0x170000C7
    public TProcessor includeFieldsOnlyInNested { get; set; }
    // 0x170000C8
    public FieldType maxObjectDepth { get; set; }
    // 0x170000C9
    public ReturnType maxArrayLength { get; set; }
    // 0x170000CA
    public FieldType excludeAllMembers { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000CA
  public class RemoteMethodArgument : UsingTheirs.RemoteInspector.RemoteMethodParameter
  {
    // 0x0400020C
    UsingTheirs.RemoteInspector.RemoteValue <value>k__BackingField;
    // 0x06000485  slot 10  RVA 0x02A259FC
    public virtual UsingTheirs.RemoteInspector.RemoteValue get_value();
    // 0x06000486  slot 11  RVA 0x02A25A04
    public virtual void set_value(UsingTheirs.RemoteInspector.RemoteValue value);
    // 0x06000487  slot 65535  RVA 0x02A1E668
    public void .ctor();
    // 0x170000CB
    public T value { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000CB
  public class CallStaticObjectMethodReq : UsingTheirs.RemoteInspector.BaseRequest
  {
    // 0x0400020D
    string <staticObjectAqn>k__BackingField;
    // 0x0400020E
    UsingTheirs.RemoteInspector.RemoteMethodCall <methodCall>k__BackingField;
    // 0x06000488  slot 4  RVA 0x02A17D38
    public virtual string get_staticObjectAqn();
    // 0x06000489  slot 5  RVA 0x02A17D40
    public virtual void set_staticObjectAqn(string value);
    // 0x0600048A  slot 6  RVA 0x02A17D48
    public virtual UsingTheirs.RemoteInspector.RemoteMethodCall get_methodCall();
    // 0x0600048B  slot 7  RVA 0x02A17D50
    public virtual void set_methodCall(UsingTheirs.RemoteInspector.RemoteMethodCall value);
    // 0x0600048C  slot 65535  RVA 0x02A17D58
    public void .ctor();
    // 0x170000CC
    public T staticObjectAqn { get; set; }
    // 0x170000CD
    public T methodCall { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000CC
  public class CallStaticObjectMethodRes : UsingTheirs.RemoteInspector.BaseResponse
  {
    // 0x0600048D  slot 65535  RVA 0x02A17D60
    public void .ctor();
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000CD
  public class ChangeStaticObjectReq : UsingTheirs.RemoteInspector.BaseRequest
  {
    // 0x0400020F
    string <staticObjectAqn>k__BackingField;
    // 0x04000210
    UsingTheirs.RemoteInspector.ChangedMember <changedMember>k__BackingField;
    // 0x04000211
    UsingTheirs.RemoteInspector.RemoteMemberOptions <remoteMemberOptions>k__BackingField;
    // 0x0600048E  slot 4  RVA 0x02A17DA8
    public virtual string get_staticObjectAqn();
    // 0x0600048F  slot 5  RVA 0x02A17DB0
    public virtual void set_staticObjectAqn(string value);
    // 0x06000490  slot 6  RVA 0x02A17DB8
    public virtual UsingTheirs.RemoteInspector.ChangedMember get_changedMember();
    // 0x06000491  slot 7  RVA 0x02A17DC0
    public virtual void set_changedMember(UsingTheirs.RemoteInspector.ChangedMember value);
    // 0x06000492  slot 8  RVA 0x02A17DC8
    public virtual UsingTheirs.RemoteInspector.RemoteMemberOptions get_remoteMemberOptions();
    // 0x06000493  slot 9  RVA 0x02A17DD0
    public virtual void set_remoteMemberOptions(UsingTheirs.RemoteInspector.RemoteMemberOptions value);
    // 0x06000494  slot 65535  RVA 0x02A17DD8
    public void .ctor();
    // 0x170000CE
    public T staticObjectAqn { get; set; }
    // 0x170000CF
    public T changedMember { get; set; }
    // 0x170000D0
    public T remoteMemberOptions { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000CE
  public class ChangeStaticObjectRes : UsingTheirs.RemoteInspector.BaseResponse
  {
    // 0x04000212
    UsingTheirs.RemoteInspector.RemoteMethodCallResult <callResult>k__BackingField;
    // 0x06000495  slot 6  RVA 0x02A17DE0
    public virtual UsingTheirs.RemoteInspector.RemoteMethodCallResult get_callResult();
    // 0x06000496  slot 7  RVA 0x02A17DE8
    public virtual void set_callResult(UsingTheirs.RemoteInspector.RemoteMethodCallResult value);
    // 0x06000497  slot 65535  RVA 0x02A17DF0
    public void .ctor();
    // 0x170000D1
    public T callResult { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000CF
  public class RefreshStaticObjectsReq : UsingTheirs.RemoteInspector.BaseRequest
  {
    // 0x04000213
    string[] <aqns>k__BackingField;
    // 0x04000214
    UsingTheirs.RemoteInspector.RemoteMemberOptions <remoteMemberOptions>k__BackingField;
    // 0x06000498  slot 4  RVA 0x02A24AF8
    public virtual string[] get_aqns();
    // 0x06000499  slot 5  RVA 0x02A24B00
    public virtual void set_aqns(string[] value);
    // 0x0600049A  slot 6  RVA 0x02A24B08
    public virtual UsingTheirs.RemoteInspector.RemoteMemberOptions get_remoteMemberOptions();
    // 0x0600049B  slot 7  RVA 0x02A24B10
    public virtual void set_remoteMemberOptions(UsingTheirs.RemoteInspector.RemoteMemberOptions value);
    // 0x0600049C  slot 65535  RVA 0x02A24B18
    public void .ctor();
    // 0x170000D2
    public T aqns { get; set; }
    // 0x170000D3
    public T remoteMemberOptions { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000D0
  public class RefreshStaticObjectsRes : UsingTheirs.RemoteInspector.BaseResponse
  {
    // 0x04000215
    UsingTheirs.RemoteInspector.RemoteStaticObject[] <staticObjects>k__BackingField;
    // 0x0600049D  slot 6  RVA 0x02A24B20
    public virtual UsingTheirs.RemoteInspector.RemoteStaticObject[] get_staticObjects();
    // 0x0600049E  slot 7  RVA 0x02A24B28
    public virtual void set_staticObjects(UsingTheirs.RemoteInspector.RemoteStaticObject[] value);
    // 0x0600049F  slot 65535  RVA 0x02A1D00C
    public void .ctor();
    // 0x170000D4
    public T staticObjects { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000D1
  public class RemoteStaticObject : UsingTheirs.RemoteInspector.RemoteObject
  {
    // 0x04000216
    string <aqn>k__BackingField;
    // 0x060004A0  slot 10  RVA 0x02A25D08
    public virtual string get_aqn();
    // 0x060004A1  slot 11  RVA 0x02A25D10
    public virtual void set_aqn(string value);
    // 0x060004A2  slot 65535  RVA 0x02A1CE60
    public void .ctor();
    // 0x170000D5
    public T aqn { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000D2
  public class RefreshGameObjectReq : UsingTheirs.RemoteInspector.BaseRequest
  {
    // 0x04000217
    int <instanceId>k__BackingField;
    // 0x04000218
    bool <includeComponents>k__BackingField;
    // 0x04000219
    bool <includeChildren>k__BackingField;
    // 0x0400021A
    UsingTheirs.RemoteInspector.RemoteMemberOptions <remoteMemberOptions>k__BackingField;
    // 0x060004A3  slot 4  RVA 0x02A24A6C
    public virtual int get_instanceId();
    // 0x060004A4  slot 5  RVA 0x02A24A74
    public virtual void set_instanceId(int value);
    // 0x060004A5  slot 6  RVA 0x02A24A7C
    public virtual bool get_includeComponents();
    // 0x060004A6  slot 7  RVA 0x02A24A84
    public virtual void set_includeComponents(bool value);
    // 0x060004A7  slot 8  RVA 0x02A24A90
    public virtual bool get_includeChildren();
    // 0x060004A8  slot 9  RVA 0x02A24A98
    public virtual void set_includeChildren(bool value);
    // 0x060004A9  slot 10  RVA 0x02A24AA4
    public virtual UsingTheirs.RemoteInspector.RemoteMemberOptions get_remoteMemberOptions();
    // 0x060004AA  slot 11  RVA 0x02A24AAC
    public virtual void set_remoteMemberOptions(UsingTheirs.RemoteInspector.RemoteMemberOptions value);
    // 0x060004AB  slot 65535  RVA 0x02A24AB4
    public void .ctor();
    // 0x170000D6
    public T instanceId { get; set; }
    // 0x170000D7
    public T includeComponents { get; set; }
    // 0x170000D8
    public T includeChildren { get; set; }
    // 0x170000D9
    public T remoteMemberOptions { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000D3
  public class RefreshGameObjectRes : UsingTheirs.RemoteInspector.BaseResponse
  {
    // 0x0400021B
    UsingTheirs.RemoteInspector.RemoteUnityGameObject <gameObject>k__BackingField;
    // 0x060004AC  slot 6  RVA 0x02A24ABC
    public virtual UsingTheirs.RemoteInspector.RemoteUnityGameObject get_gameObject();
    // 0x060004AD  slot 7  RVA 0x02A24AC4
    public virtual void set_gameObject(UsingTheirs.RemoteInspector.RemoteUnityGameObject value);
    // 0x060004AE  slot 65535  RVA 0x02A1C4E8
    public void .ctor();
    // 0x170000DA
    public T gameObject { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000D4
  public class RefreshHierarchyReq : UsingTheirs.RemoteInspector.BaseRequest
  {
    // 0x0400021C
    bool <rootObjectsOnly>k__BackingField;
    // 0x060004AF  slot 4  RVA 0x02A24ACC
    public virtual bool get_rootObjectsOnly();
    // 0x060004B0  slot 5  RVA 0x02A24AD4
    public virtual void set_rootObjectsOnly(bool value);
    // 0x060004B1  slot 65535  RVA 0x02A24AE0
    public void .ctor();
    // 0x170000DB
    public T rootObjectsOnly { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000D5
  public class RefreshHierarchyRes : UsingTheirs.RemoteInspector.BaseResponse
  {
    // 0x0400021D
    UsingTheirs.RemoteInspector.RemoteScene[] <scenes>k__BackingField;
    // 0x060004B2  slot 6  RVA 0x02A24AE8
    public virtual UsingTheirs.RemoteInspector.RemoteScene[] get_scenes();
    // 0x060004B3  slot 7  RVA 0x02A24AF0
    public virtual void set_scenes(UsingTheirs.RemoteInspector.RemoteScene[] value);
    // 0x060004B4  slot 65535  RVA 0x02A1C638
    public void .ctor();
    // 0x170000DC
    public T scenes { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000D6
  public sealed enum RemoteMemberType
  {
    // 0x0400021E
    int value__;
    // 0x0400021F
    UsingTheirs.RemoteInspector.RemoteMemberType Field;
    // 0x04000220
    UsingTheirs.RemoteInspector.RemoteMemberType Property;
    // 0x04000221
    UsingTheirs.RemoteInspector.RemoteMemberType Method;
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000D7
  public interface RemoteMember
  {
    // 0x04000222
    string <name>k__BackingField;
    // 0x04000223
    UsingTheirs.RemoteInspector.RemoteType <type>k__BackingField;
    // 0x04000224
    UsingTheirs.RemoteInspector.RemoteValue <value>k__BackingField;
    // 0x060004B5  slot 4  no body
    public virtual UsingTheirs.RemoteInspector.RemoteMemberType get_unionKey();
    // 0x060004B6  slot 5  RVA 0x02A258C4
    public virtual string get_name();
    // 0x060004B7  slot 6  RVA 0x02A258CC
    public virtual void set_name(string value);
    // 0x060004B8  slot 7  RVA 0x02A258D4
    public virtual UsingTheirs.RemoteInspector.RemoteType get_type();
    // 0x060004B9  slot 8  RVA 0x02A258DC
    public virtual void set_type(UsingTheirs.RemoteInspector.RemoteType value);
    // 0x060004BA  slot 9  RVA 0x02A258E4
    public virtual UsingTheirs.RemoteInspector.RemoteValue get_value();
    // 0x060004BB  slot 10  RVA 0x02A258EC
    public virtual void set_value(UsingTheirs.RemoteInspector.RemoteValue value);
    // 0x060004BC  slot 65535  RVA 0x02A25710
    protected void .ctor();
    // 0x170000DD
    public T unionKey { get; set; }
    // 0x170000DE
    public T name { get; set; }
    // 0x170000DF
    public T type { get; set; }
    // 0x170000E0
    public T value { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000D8
  public class RemoteField : UsingTheirs.RemoteInspector.RemoteMember
  {
    // 0x04000225
    bool <isPublic>k__BackingField;
    // 0x060004BD  slot 4  RVA 0x02A256F4
    public virtual UsingTheirs.RemoteInspector.RemoteMemberType get_unionKey();
    // 0x060004BE  slot 11  RVA 0x02A256FC
    public virtual bool get_isPublic();
    // 0x060004BF  slot 12  RVA 0x02A25704
    public virtual void set_isPublic(bool value);
    // 0x060004C0  slot 65535  RVA 0x02A20AF8
    public void .ctor();
    // 0x170000E1
    public T unionKey { get; set; }
    // 0x170000E2
    public T isPublic { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000D9
  public class RemoteProperty : UsingTheirs.RemoteInspector.RemoteMember
  {
    // 0x04000226
    bool <isPublicRead>k__BackingField;
    // 0x04000227
    bool <isPublicWrite>k__BackingField;
    // 0x04000228
    bool <canRead>k__BackingField;
    // 0x04000229
    bool <canWrite>k__BackingField;
    // 0x0400022A
    string <error>k__BackingField;
    // 0x060004C1  slot 4  RVA 0x02A25B3C
    public virtual UsingTheirs.RemoteInspector.RemoteMemberType get_unionKey();
    // 0x060004C2  slot 11  RVA 0x02A25B44
    public virtual bool get_isPublicRead();
    // 0x060004C3  slot 12  RVA 0x02A25B4C
    public virtual void set_isPublicRead(bool value);
    // 0x060004C4  slot 13  RVA 0x02A25B58
    public virtual bool get_isPublicWrite();
    // 0x060004C5  slot 14  RVA 0x02A25B60
    public virtual void set_isPublicWrite(bool value);
    // 0x060004C6  slot 15  RVA 0x02A25B6C
    public virtual bool get_canRead();
    // 0x060004C7  slot 16  RVA 0x02A25B74
    public virtual void set_canRead(bool value);
    // 0x060004C8  slot 17  RVA 0x02A25B80
    public virtual bool get_canWrite();
    // 0x060004C9  slot 18  RVA 0x02A25B88
    public virtual void set_canWrite(bool value);
    // 0x060004CA  slot 19  RVA 0x02A25B94
    public virtual string get_error();
    // 0x060004CB  slot 20  RVA 0x02A25B9C
    public virtual void set_error(string value);
    // 0x060004CC  slot 65535  RVA 0x02A20F88
    public void .ctor();
    // 0x170000E3
    public T unionKey { get; set; }
    // 0x170000E4
    public T isPublicRead { get; set; }
    // 0x170000E5
    public T isPublicWrite { get; set; }
    // 0x170000E6
    public T canRead { get; set; }
    // 0x170000E7
    public T canWrite { get; set; }
    // 0x170000E8
    public T error { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000DA
  public class RemoteMethod : UsingTheirs.RemoteInspector.RemoteMember
  {
    // 0x0400022B
    bool <isPublic>k__BackingField;
    // 0x0400022C
    bool <inherited>k__BackingField;
    // 0x0400022D
    UsingTheirs.RemoteInspector.RemoteMethodParameter[] <parameters>k__BackingField;
    // 0x0400022E
    string foldoutKey;
    // 0x0400022F
    string displayName;
    // 0x060004CD  slot 4  RVA 0x02A259BC
    public virtual UsingTheirs.RemoteInspector.RemoteMemberType get_unionKey();
    // 0x060004CE  slot 11  RVA 0x02A259C4
    public virtual bool get_isPublic();
    // 0x060004CF  slot 12  RVA 0x02A259CC
    public virtual void set_isPublic(bool value);
    // 0x060004D0  slot 13  RVA 0x02A259D8
    public virtual bool get_inherited();
    // 0x060004D1  slot 14  RVA 0x02A259E0
    public virtual void set_inherited(bool value);
    // 0x060004D2  slot 15  RVA 0x02A259EC
    public virtual UsingTheirs.RemoteInspector.RemoteMethodParameter[] get_parameters();
    // 0x060004D3  slot 16  RVA 0x02A259F4
    public virtual void set_parameters(UsingTheirs.RemoteInspector.RemoteMethodParameter[] value);
    // 0x060004D4  slot 65535  RVA 0x02A213E8
    public void .ctor();
    // 0x170000E9
    public T unionKey { get; set; }
    // 0x170000EA
    public T isPublic { get; set; }
    // 0x170000EB
    public T inherited { get; set; }
    // 0x170000EC
    public T parameters { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000DB
  public class RemoteMethodCallResult
  {
    // 0x04000230
    UsingTheirs.RemoteInspector.RemoteType <returnType>k__BackingField;
    // 0x04000231
    UsingTheirs.RemoteInspector.RemoteValue <returnValue>k__BackingField;
    // 0x04000232
    UsingTheirs.RemoteInspector.RemoteMethodArgument[] <outValues>k__BackingField;
    // 0x060004D5  slot 4  RVA 0x02A25A2C
    public virtual UsingTheirs.RemoteInspector.RemoteType get_returnType();
    // 0x060004D6  slot 5  RVA 0x02A25A34
    public virtual void set_returnType(UsingTheirs.RemoteInspector.RemoteType value);
    // 0x060004D7  slot 6  RVA 0x02A25A3C
    public virtual UsingTheirs.RemoteInspector.RemoteValue get_returnValue();
    // 0x060004D8  slot 7  RVA 0x02A25A44
    public virtual void set_returnValue(UsingTheirs.RemoteInspector.RemoteValue value);
    // 0x060004D9  slot 8  RVA 0x02A25A4C
    public virtual UsingTheirs.RemoteInspector.RemoteMethodArgument[] get_outValues();
    // 0x060004DA  slot 9  RVA 0x02A25A54
    public virtual void set_outValues(UsingTheirs.RemoteInspector.RemoteMethodArgument[] value);
    // 0x060004DB  slot 65535  RVA 0x02A1DD8C
    public void .ctor();
    // 0x170000ED
    public T returnType { get; set; }
    // 0x170000EE
    public T returnValue { get; set; }
    // 0x170000EF
    public T outValues { get; set; }
  }
}

  // token 0x020000DD
  public sealed enum OutType
  {
    // 0x04000237
    int value__;
    // 0x04000238
    OutType None;
    // 0x04000239
    OutType Ref;
    // 0x0400023A
    OutType Out;
  }

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000DC
  public class RemoteMethodParameter
  {
    // 0x04000233
    string <name>k__BackingField;
    // 0x04000234
    UsingTheirs.RemoteInspector.RemoteType <underlyingType>k__BackingField;
    // 0x04000235
    OutType <outType>k__BackingField;
    // 0x04000236
    UsingTheirs.RemoteInspector.RemoteValue guiValue;
    // 0x060004DC  slot 4  RVA 0x02A25A5C
    public virtual string get_name();
    // 0x060004DD  slot 5  RVA 0x02A25A64
    public virtual void set_name(string value);
    // 0x060004DE  slot 6  RVA 0x02A25A6C
    public virtual UsingTheirs.RemoteInspector.RemoteType get_underlyingType();
    // 0x060004DF  slot 7  RVA 0x02A25A74
    public virtual void set_underlyingType(UsingTheirs.RemoteInspector.RemoteType value);
    // 0x060004E0  slot 8  RVA 0x02A25A7C
    public virtual OutType get_outType();
    // 0x060004E1  slot 9  RVA 0x02A25A84
    public virtual void set_outType(OutType value);
    // 0x060004E2  slot 65535  RVA 0x02A213F0
    public void .ctor();
    // 0x170000F0
    public T name { get; set; }
    // 0x170000F1
    public T underlyingType { get; set; }
    // 0x170000F2
    public T outType { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000DE
  public class RemoteScene
  {
    // 0x0400023B
    string <path>k__BackingField;
    // 0x0400023C
    bool <isActive>k__BackingField;
    // 0x0400023D
    UsingTheirs.RemoteInspector.RemoteUnityGameObject[] <rootGameObjects>k__BackingField;
    // 0x060004E3  slot 4  RVA 0x02A25CD4
    public virtual string get_path();
    // 0x060004E4  slot 5  RVA 0x02A25CDC
    public virtual void set_path(string value);
    // 0x060004E5  slot 6  RVA 0x02A25CE4
    public virtual bool get_isActive();
    // 0x060004E6  slot 7  RVA 0x02A25CEC
    public virtual void set_isActive(bool value);
    // 0x060004E7  slot 8  RVA 0x02A25CF8
    public virtual UsingTheirs.RemoteInspector.RemoteUnityGameObject[] get_rootGameObjects();
    // 0x060004E8  slot 9  RVA 0x02A25D00
    public virtual void set_rootGameObjects(UsingTheirs.RemoteInspector.RemoteUnityGameObject[] value);
    // 0x060004E9  slot 65535  RVA 0x02A1C9CC
    public void .ctor();
    // 0x170000F3
    public T path { get; set; }
    // 0x170000F4
    public T isActive { get; set; }
    // 0x170000F5
    public T rootGameObjects { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000DF
  public class RunScriptReq : UsingTheirs.RemoteInspector.BaseRequest
  {
    // 0x0400023E
    bool <clearContext>k__BackingField;
    // 0x0400023F
    string <scriptText>k__BackingField;
    // 0x060004EA  slot 4  RVA 0x02A27630
    public virtual bool get_clearContext();
    // 0x060004EB  slot 5  RVA 0x02A27638
    public virtual void set_clearContext(bool value);
    // 0x060004EC  slot 6  RVA 0x02A27644
    public virtual string get_scriptText();
    // 0x060004ED  slot 7  RVA 0x02A2764C
    public virtual void set_scriptText(string value);
    // 0x060004EE  slot 65535  RVA 0x02A27654
    public void .ctor();
    // 0x170000F6
    public T clearContext { get; set; }
    // 0x170000F7
    public T scriptText { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000E0
  public class RunScriptRes : UsingTheirs.RemoteInspector.BaseResponse
  {
    // 0x04000240
    string <resultText>k__BackingField;
    // 0x060004EF  slot 6  RVA 0x02A2765C
    public virtual string get_resultText();
    // 0x060004F0  slot 7  RVA 0x02A27664
    public virtual void set_resultText(string value);
    // 0x060004F1  slot 65535  RVA 0x02A2766C
    public void .ctor();
    // 0x170000F8
    public T resultText { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000E1
  public sealed enum RemoteValueType
  {
    // 0x04000241
    int value__;
    // 0x04000242
    UsingTheirs.RemoteInspector.RemoteValueType Unknown;
    // 0x04000243
    UsingTheirs.RemoteInspector.RemoteValueType Type;
    // 0x04000244
    UsingTheirs.RemoteInspector.RemoteValueType Object;
    // 0x04000245
    UsingTheirs.RemoteInspector.RemoteValueType Array;
    // 0x04000246
    UsingTheirs.RemoteInspector.RemoteValueType Void;
    // 0x04000247
    UsingTheirs.RemoteInspector.RemoteValueType Null;
    // 0x04000248
    UsingTheirs.RemoteInspector.RemoteValueType String;
    // 0x04000249
    UsingTheirs.RemoteInspector.RemoteValueType Value_BEGIN;
    // 0x0400024A
    UsingTheirs.RemoteInspector.RemoteValueType Bool;
    // 0x0400024B
    UsingTheirs.RemoteInspector.RemoteValueType Int;
    // 0x0400024C
    UsingTheirs.RemoteInspector.RemoteValueType Float;
    // 0x0400024D
    UsingTheirs.RemoteInspector.RemoteValueType Double;
    // 0x0400024E
    UsingTheirs.RemoteInspector.RemoteValueType Long;
    // 0x0400024F
    UsingTheirs.RemoteInspector.RemoteValueType Bounds;
    // 0x04000250
    UsingTheirs.RemoteInspector.RemoteValueType Vector2;
    // 0x04000251
    UsingTheirs.RemoteInspector.RemoteValueType Vector3;
    // 0x04000252
    UsingTheirs.RemoteInspector.RemoteValueType Vector4;
    // 0x04000253
    UsingTheirs.RemoteInspector.RemoteValueType Color;
    // 0x04000254
    UsingTheirs.RemoteInspector.RemoteValueType Rect;
    // 0x04000255
    UsingTheirs.RemoteInspector.RemoteValueType BoundsInt;
    // 0x04000256
    UsingTheirs.RemoteInspector.RemoteValueType RectInt;
    // 0x04000257
    UsingTheirs.RemoteInspector.RemoteValueType Vector2Int;
    // 0x04000258
    UsingTheirs.RemoteInspector.RemoteValueType Vector3Int;
    // 0x04000259
    UsingTheirs.RemoteInspector.RemoteValueType UnityStruct_END;
    // 0x0400025A
    UsingTheirs.RemoteInspector.RemoteValueType Enum;
    // 0x0400025B
    UsingTheirs.RemoteInspector.RemoteValueType UnityObjectRef;
    // 0x0400025C
    UsingTheirs.RemoteInspector.RemoteValueType UnityTextureRef;
    // 0x0400025D
    UsingTheirs.RemoteInspector.RemoteValueType UnityMaterialRef;
    // 0x0400025E
    UsingTheirs.RemoteInspector.RemoteValueType UnityObjectRef_END;
    // 0x0400025F
    UsingTheirs.RemoteInspector.RemoteValueType UnityObject;
    // 0x04000260
    UsingTheirs.RemoteInspector.RemoteValueType UnityGameObject;
    // 0x04000261
    UsingTheirs.RemoteInspector.RemoteValueType UnityComponent;
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000E2
  public interface RemoteValue
  {
    // 0x060004F2  slot 4  no body
    public virtual UsingTheirs.RemoteInspector.RemoteValueType get_unionKey();
    // 0x060004F3  slot 5  RVA 0x02A272C0
    public virtual object ToObject(System.Type type);
    // 0x060004F4  slot 65535  RVA 0x02A24B38
    protected void .ctor();
    // 0x170000F9
    public T unionKey { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000E3
  public class RemoteUnknown : UsingTheirs.RemoteInspector.RemoteValue
  {
    // 0x04000262
    string <message>k__BackingField;
    // 0x04000263
    UnityEngine.GUIContent tempContent;
    // 0x060004F5  slot 65535  RVA 0x02A2724C
    public void .ctor();
    // 0x060004F6  slot 65535  RVA 0x02A2334C
    public void .ctor(System.Type t, object obj);
    // 0x060004F7  slot 4  RVA 0x02A27254
    public virtual UsingTheirs.RemoteInspector.RemoteValueType get_unionKey();
    // 0x060004F8  slot 5  RVA 0x02A2725C
    public virtual object ToObject(System.Type type);
    // 0x060004F9  slot 6  RVA 0x02A272B0
    public virtual string get_message();
    // 0x060004FA  slot 7  RVA 0x02A272B8
    public virtual void set_message(string value);
    // 0x170000FA
    public T unionKey { get; set; }
    // 0x170000FB
    public T message { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000E4
  public class RemoteType : UsingTheirs.RemoteInspector.RemoteValue
  {
    // 0x04000264
    UsingTheirs.RemoteInspector.RemoteValueType <remoteValueType>k__BackingField;
    // 0x04000265
    string <aqn>k__BackingField;
    // 0x04000266
    string <name>k__BackingField;
    // 0x04000267
    System.Type _systemType;
    // 0x04000268
    System.Nullable<bool> _isEnumFlag;
    // 0x060004FB  slot 65535  RVA 0x02A25D50
    public void .ctor();
    // 0x060004FC  slot 65535  RVA 0x02A25D58
    public void .ctor(UsingTheirs.RemoteInspector.RemoteValueType t);
    // 0x060004FD  slot 65535  RVA 0x02A25E2C
    public void .ctor(UsingTheirs.RemoteInspector.RemoteValueType t, System.Type systemType);
    // 0x060004FE  slot 65535  RVA 0x02A25EBC
    private static string TypeToName(System.Type systemType);
    // 0x060004FF  slot 3  RVA 0x02A260BC
    public virtual string ToString();
    // 0x06000500  slot 4  RVA 0x02A2616C
    public virtual UsingTheirs.RemoteInspector.RemoteValueType get_unionKey();
    // 0x06000501  slot 5  RVA 0x02A26174
    public virtual object ToObject(System.Type type);
    // 0x06000502  slot 6  RVA 0x02A261C8
    public virtual UsingTheirs.RemoteInspector.RemoteValueType get_remoteValueType();
    // 0x06000503  slot 7  RVA 0x02A261D0
    public virtual void set_remoteValueType(UsingTheirs.RemoteInspector.RemoteValueType value);
    // 0x06000504  slot 8  RVA 0x02A261D8
    public virtual string get_aqn();
    // 0x06000505  slot 9  RVA 0x02A261E0
    public virtual void set_aqn(string value);
    // 0x06000506  slot 10  RVA 0x02A261E8
    public virtual string get_name();
    // 0x06000507  slot 11  RVA 0x02A261F0
    public virtual void set_name(string value);
    // 0x06000508  slot 65535  RVA 0x02A261F8
    public bool IsUnityObjectRef();
    // 0x06000509  slot 65535  RVA 0x02A26248
    public bool IsValue();
    // 0x0600050A  slot 65535  RVA 0x02A26298
    public bool IsReference();
    // 0x0600050B  slot 65535  RVA 0x02A1DD5C
    public System.Type get_systemType();
    // 0x0600050C  slot 65535  RVA 0x02A267DC
    public UsingTheirs.RemoteInspector.RemoteValue get_defaultValue();
    // 0x0600050D  slot 65535  RVA 0x02A26B88
    public bool get_isEnumFlag();
    // 0x170000FC
    public T unionKey { get; set; }
    // 0x170000FD
    public T remoteValueType { get; set; }
    // 0x170000FE
    public T aqn { get; set; }
    // 0x170000FF
    public T name { get; set; }
    // 0x17000100
    public ReturnType systemType { get; set; }
    // 0x17000101
    public FieldType defaultValue { get; set; }
    // 0x17000102
    public FieldType isEnumFlag { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000E5
  public class RemoteObject : UsingTheirs.RemoteInspector.RemoteValue
  {
    // 0x04000269
    int <rid>k__BackingField;
    // 0x0400026A
    System.Collections.Generic.List<UsingTheirs.RemoteInspector.RemoteMember> <members>k__BackingField;
    // 0x0400026B
    System.Collections.Generic.IEnumerable<UsingTheirs.RemoteInspector.RemoteMember> sortedMembers;
    // 0x0600050E  slot 65535  RVA 0x02A25AB8
    public void .ctor();
    // 0x0600050F  slot 65535  RVA 0x02A233F0
    public void .ctor(object obj, int rid);
    // 0x06000510  slot 4  RVA 0x02A25AC0
    public virtual UsingTheirs.RemoteInspector.RemoteValueType get_unionKey();
    // 0x06000511  slot 5  RVA 0x02A25AC8
    public virtual object ToObject(System.Type type);
    // 0x06000512  slot 6  RVA 0x02A25B1C
    public virtual int get_rid();
    // 0x06000513  slot 7  RVA 0x02A25B24
    public virtual void set_rid(int value);
    // 0x06000514  slot 8  RVA 0x02A25B2C
    public virtual System.Collections.Generic.List<UsingTheirs.RemoteInspector.RemoteMember> get_members();
    // 0x06000515  slot 9  RVA 0x02A25B34
    public virtual void set_members(System.Collections.Generic.List<UsingTheirs.RemoteInspector.RemoteMember> value);
    // 0x17000103
    public T unionKey { get; set; }
    // 0x17000104
    public T rid { get; set; }
    // 0x17000105
    public T members { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000E6
  public class RemoteArray : UsingTheirs.RemoteInspector.RemoteValue
  {
    // 0x0400026C
    UsingTheirs.RemoteInspector.RemoteType <elementType>k__BackingField;
    // 0x0400026D
    System.Collections.Generic.List<UsingTheirs.RemoteInspector.RemoteValue> <elements>k__BackingField;
    // 0x0400026E
    bool <limitedByShowOption>k__BackingField;
    // 0x06000516  slot 65535  RVA 0x02A24B30
    public void .ctor();
    // 0x06000517  slot 65535  RVA 0x02A24B40
    public void .ctor(UsingTheirs.RemoteInspector.RemoteType elementType);
    // 0x06000518  slot 65535  RVA 0x02A23498
    public void .ctor(UsingTheirs.RemoteInspector.RemoteType elementType, System.Collections.Generic.List<UsingTheirs.RemoteInspector.RemoteValue> elements, bool limitedByShowOption);
    // 0x06000519  slot 4  RVA 0x02A24BE8
    public virtual UsingTheirs.RemoteInspector.RemoteValueType get_unionKey();
    // 0x0600051A  slot 5  RVA 0x02A24BF0
    public virtual object ToObject(System.Type type);
    // 0x0600051B  slot 6  RVA 0x02A251C8
    public virtual UsingTheirs.RemoteInspector.RemoteType get_elementType();
    // 0x0600051C  slot 7  RVA 0x02A251D0
    public virtual void set_elementType(UsingTheirs.RemoteInspector.RemoteType value);
    // 0x0600051D  slot 8  RVA 0x02A251D8
    public virtual System.Collections.Generic.List<UsingTheirs.RemoteInspector.RemoteValue> get_elements();
    // 0x0600051E  slot 9  RVA 0x02A251E0
    public virtual void set_elements(System.Collections.Generic.List<UsingTheirs.RemoteInspector.RemoteValue> value);
    // 0x0600051F  slot 10  RVA 0x02A251E8
    public virtual bool get_limitedByShowOption();
    // 0x06000520  slot 11  RVA 0x02A251F0
    public virtual void set_limitedByShowOption(bool value);
    // 0x17000106
    public T unionKey { get; set; }
    // 0x17000107
    public T elementType { get; set; }
    // 0x17000108
    public T elements { get; set; }
    // 0x17000109
    public T limitedByShowOption { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000E7
  public class RemoteVoid : UsingTheirs.RemoteInspector.RemoteValue
  {
    // 0x06000521  slot 65535  RVA 0x02A22860
    public void .ctor();
    // 0x06000522  slot 4  RVA 0x02A275D4
    public virtual UsingTheirs.RemoteInspector.RemoteValueType get_unionKey();
    // 0x06000523  slot 5  RVA 0x02A275DC
    public virtual object ToObject(System.Type type);
    // 0x1700010A
    public T unionKey { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000E8
  public class RemoteNull : UsingTheirs.RemoteInspector.RemoteValue
  {
    // 0x0400026F
    UnityEngine.GUIContent tempContent;
    // 0x06000524  slot 65535  RVA 0x02A223F0
    public void .ctor();
    // 0x06000525  slot 4  RVA 0x02A25AA8
    public virtual UsingTheirs.RemoteInspector.RemoteValueType get_unionKey();
    // 0x06000526  slot 5  RVA 0x02A25AB0
    public virtual object ToObject(System.Type type);
    // 0x1700010B
    public T unionKey { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000E9
  public class RemoteString : UsingTheirs.RemoteInspector.RemoteValue
  {
    // 0x04000270
    string <value>k__BackingField;
    // 0x06000527  slot 65535  RVA 0x02A25D18
    public void .ctor();
    // 0x06000528  slot 65535  RVA 0x02A22868
    public void .ctor(string value);
    // 0x06000529  slot 4  RVA 0x02A25D20
    public virtual UsingTheirs.RemoteInspector.RemoteValueType get_unionKey();
    // 0x0600052A  slot 5  RVA 0x02A25D28
    public virtual object ToObject(System.Type type);
    // 0x0600052B  slot 3  RVA 0x02A25D34
    public virtual string ToString();
    // 0x0600052C  slot 6  RVA 0x02A25D40
    public virtual string get_value();
    // 0x0600052D  slot 7  RVA 0x02A25D48
    public virtual void set_value(string value);
    // 0x1700010C
    public T unionKey { get; set; }
    // 0x1700010D
    public T value { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000EA
  public class RemoteBool : UsingTheirs.RemoteInspector.RemoteValue
  {
    // 0x04000271
    bool <value>k__BackingField;
    // 0x0600052E  slot 65535  RVA 0x02A251FC
    public void .ctor();
    // 0x0600052F  slot 65535  RVA 0x02A228A0
    public void .ctor(bool value);
    // 0x06000530  slot 4  RVA 0x02A25204
    public virtual UsingTheirs.RemoteInspector.RemoteValueType get_unionKey();
    // 0x06000531  slot 5  RVA 0x02A2520C
    public virtual object ToObject(System.Type type);
    // 0x06000532  slot 6  RVA 0x02A25280
    public virtual bool get_value();
    // 0x06000533  slot 7  RVA 0x02A25288
    public virtual void set_value(bool value);
    // 0x1700010E
    public T unionKey { get; set; }
    // 0x1700010F
    public T value { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000EB
  public class RemoteInt : UsingTheirs.RemoteInspector.RemoteValue
  {
    // 0x04000272
    int <value>k__BackingField;
    // 0x06000534  slot 65535  RVA 0x02A257A4
    public void .ctor();
    // 0x06000535  slot 65535  RVA 0x02A228D8
    public void .ctor(int value);
    // 0x06000536  slot 4  RVA 0x02A257AC
    public virtual UsingTheirs.RemoteInspector.RemoteValueType get_unionKey();
    // 0x06000537  slot 5  RVA 0x02A257B4
    public virtual object ToObject(System.Type type);
    // 0x06000538  slot 6  RVA 0x02A25824
    public virtual int get_value();
    // 0x06000539  slot 7  RVA 0x02A2582C
    public virtual void set_value(int value);
    // 0x17000110
    public T unionKey { get; set; }
    // 0x17000111
    public T value { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000EC
  public class RemoteFloat : UsingTheirs.RemoteInspector.RemoteValue
  {
    // 0x04000273
    float <value>k__BackingField;
    // 0x0600053A  slot 65535  RVA 0x02A25718
    public void .ctor();
    // 0x0600053B  slot 65535  RVA 0x02A22910
    public void .ctor(float value);
    // 0x0600053C  slot 4  RVA 0x02A25720
    public virtual UsingTheirs.RemoteInspector.RemoteValueType get_unionKey();
    // 0x0600053D  slot 5  RVA 0x02A25728
    public virtual object ToObject(System.Type type);
    // 0x0600053E  slot 6  RVA 0x02A25794
    public virtual float get_value();
    // 0x0600053F  slot 7  RVA 0x02A2579C
    public virtual void set_value(float value);
    // 0x17000112
    public T unionKey { get; set; }
    // 0x17000113
    public T value { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000ED
  public class RemoteDouble : UsingTheirs.RemoteInspector.RemoteValue
  {
    // 0x04000274
    double <value>k__BackingField;
    // 0x06000540  slot 65535  RVA 0x02A254B0
    public void .ctor();
    // 0x06000541  slot 65535  RVA 0x02A22950
    public void .ctor(double value);
    // 0x06000542  slot 4  RVA 0x02A254B8
    public virtual UsingTheirs.RemoteInspector.RemoteValueType get_unionKey();
    // 0x06000543  slot 5  RVA 0x02A254C0
    public virtual object ToObject(System.Type type);
    // 0x06000544  slot 6  RVA 0x02A2552C
    public virtual double get_value();
    // 0x06000545  slot 7  RVA 0x02A25534
    public virtual void set_value(double value);
    // 0x17000114
    public T unionKey { get; set; }
    // 0x17000115
    public T value { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000EE
  public class RemoteLong : UsingTheirs.RemoteInspector.RemoteValue
  {
    // 0x04000275
    long <value>k__BackingField;
    // 0x06000546  slot 65535  RVA 0x02A25834
    public void .ctor();
    // 0x06000547  slot 65535  RVA 0x02A22990
    public void .ctor(long value);
    // 0x06000548  slot 4  RVA 0x02A2583C
    public virtual UsingTheirs.RemoteInspector.RemoteValueType get_unionKey();
    // 0x06000549  slot 5  RVA 0x02A25844
    public virtual object ToObject(System.Type type);
    // 0x0600054A  slot 6  RVA 0x02A258B4
    public virtual long get_value();
    // 0x0600054B  slot 7  RVA 0x02A258BC
    public virtual void set_value(long value);
    // 0x17000116
    public T unionKey { get; set; }
    // 0x17000117
    public T value { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000EF
  public class RemoteBounds : UsingTheirs.RemoteInspector.RemoteValue
  {
    // 0x04000276
    UnityEngine.Bounds <value>k__BackingField;
    // 0x0600054C  slot 65535  RVA 0x02A25294
    public void .ctor();
    // 0x0600054D  slot 65535  RVA 0x02A229C8
    public void .ctor(UnityEngine.Bounds value);
    // 0x0600054E  slot 4  RVA 0x02A2529C
    public virtual UsingTheirs.RemoteInspector.RemoteValueType get_unionKey();
    // 0x0600054F  slot 5  RVA 0x02A252A4
    public virtual object ToObject(System.Type type);
    // 0x06000550  slot 6  RVA 0x02A2532C
    public virtual UnityEngine.Bounds get_value();
    // 0x06000551  slot 7  RVA 0x02A25340
    public virtual void set_value(UnityEngine.Bounds value);
    // 0x17000118
    public T unionKey { get; set; }
    // 0x17000119
    public T value { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000F0
  public class RemoteVector2 : UsingTheirs.RemoteInspector.RemoteValue
  {
    // 0x04000277
    UnityEngine.Vector2 <value>k__BackingField;
    // 0x06000552  slot 65535  RVA 0x02A272E4
    public void .ctor();
    // 0x06000553  slot 65535  RVA 0x02A22A30
    public void .ctor(UnityEngine.Vector2 value);
    // 0x06000554  slot 4  RVA 0x02A272EC
    public virtual UsingTheirs.RemoteInspector.RemoteValueType get_unionKey();
    // 0x06000555  slot 5  RVA 0x02A272F4
    public virtual object ToObject(System.Type type);
    // 0x06000556  slot 6  RVA 0x02A27360
    public virtual UnityEngine.Vector2 get_value();
    // 0x06000557  slot 7  RVA 0x02A27368
    public virtual void set_value(UnityEngine.Vector2 value);
    // 0x1700011A
    public T unionKey { get; set; }
    // 0x1700011B
    public T value { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000F1
  public class RemoteVector3 : UsingTheirs.RemoteInspector.RemoteValue
  {
    // 0x04000278
    UnityEngine.Vector3 <value>k__BackingField;
    // 0x06000558  slot 65535  RVA 0x02A27400
    public void .ctor();
    // 0x06000559  slot 65535  RVA 0x02A22A78
    public void .ctor(UnityEngine.Vector3 value);
    // 0x0600055A  slot 4  RVA 0x02A27408
    public virtual UsingTheirs.RemoteInspector.RemoteValueType get_unionKey();
    // 0x0600055B  slot 5  RVA 0x02A27410
    public virtual object ToObject(System.Type type);
    // 0x0600055C  slot 6  RVA 0x02A27480
    public virtual UnityEngine.Vector3 get_value();
    // 0x0600055D  slot 7  RVA 0x02A2748C
    public virtual void set_value(UnityEngine.Vector3 value);
    // 0x1700011C
    public T unionKey { get; set; }
    // 0x1700011D
    public T value { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000F2
  public class RemoteVector4 : UsingTheirs.RemoteInspector.RemoteValue
  {
    // 0x04000279
    UnityEngine.Vector4 <value>k__BackingField;
    // 0x0600055E  slot 65535  RVA 0x02A27538
    public void .ctor();
    // 0x0600055F  slot 65535  RVA 0x02A22AD0
    public void .ctor(UnityEngine.Vector4 value);
    // 0x06000560  slot 4  RVA 0x02A27540
    public virtual UsingTheirs.RemoteInspector.RemoteValueType get_unionKey();
    // 0x06000561  slot 5  RVA 0x02A27548
    public virtual object ToObject(System.Type type);
    // 0x06000562  slot 6  RVA 0x02A275BC
    public virtual UnityEngine.Vector4 get_value();
    // 0x06000563  slot 7  RVA 0x02A275C8
    public virtual void set_value(UnityEngine.Vector4 value);
    // 0x1700011E
    public T unionKey { get; set; }
    // 0x1700011F
    public T value { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000F3
  public class RemoteColor : UsingTheirs.RemoteInspector.RemoteValue
  {
    // 0x0400027A
    UnityEngine.Color <value>k__BackingField;
    // 0x06000564  slot 65535  RVA 0x02A25414
    public void .ctor();
    // 0x06000565  slot 65535  RVA 0x02A22B30
    public void .ctor(UnityEngine.Color value);
    // 0x06000566  slot 4  RVA 0x02A2541C
    public virtual UsingTheirs.RemoteInspector.RemoteValueType get_unionKey();
    // 0x06000567  slot 5  RVA 0x02A25424
    public virtual object ToObject(System.Type type);
    // 0x06000568  slot 6  RVA 0x02A25498
    public virtual UnityEngine.Color get_value();
    // 0x06000569  slot 7  RVA 0x02A254A4
    public virtual void set_value(UnityEngine.Color value);
    // 0x17000120
    public T unionKey { get; set; }
    // 0x17000121
    public T value { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000F4
  public class RemoteRect : UsingTheirs.RemoteInspector.RemoteValue
  {
    // 0x0400027B
    UnityEngine.Rect <value>k__BackingField;
    // 0x0600056A  slot 65535  RVA 0x02A25BA4
    public void .ctor();
    // 0x0600056B  slot 65535  RVA 0x02A22B90
    public void .ctor(UnityEngine.Rect value);
    // 0x0600056C  slot 4  RVA 0x02A25BAC
    public virtual UsingTheirs.RemoteInspector.RemoteValueType get_unionKey();
    // 0x0600056D  slot 5  RVA 0x02A25BB4
    public virtual object ToObject(System.Type type);
    // 0x0600056E  slot 6  RVA 0x02A25C28
    public virtual UnityEngine.Rect get_value();
    // 0x0600056F  slot 7  RVA 0x02A25C34
    public virtual void set_value(UnityEngine.Rect value);
    // 0x17000122
    public T unionKey { get; set; }
    // 0x17000123
    public T value { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000F5
  public class RemoteBoundsInt : UsingTheirs.RemoteInspector.RemoteValue
  {
    // 0x0400027C
    UnityEngine.BoundsInt <value>k__BackingField;
    // 0x06000570  slot 65535  RVA 0x02A25354
    public void .ctor();
    // 0x06000571  slot 65535  RVA 0x02A22BF0
    public void .ctor(UnityEngine.BoundsInt value);
    // 0x06000572  slot 4  RVA 0x02A2535C
    public virtual UsingTheirs.RemoteInspector.RemoteValueType get_unionKey();
    // 0x06000573  slot 5  RVA 0x02A25364
    public virtual object ToObject(System.Type type);
    // 0x06000574  slot 6  RVA 0x02A253EC
    public virtual UnityEngine.BoundsInt get_value();
    // 0x06000575  slot 7  RVA 0x02A25400
    public virtual void set_value(UnityEngine.BoundsInt value);
    // 0x17000124
    public T unionKey { get; set; }
    // 0x17000125
    public T value { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000F6
  public class RemoteRectInt : UsingTheirs.RemoteInspector.RemoteValue
  {
    // 0x0400027D
    UnityEngine.RectInt <value>k__BackingField;
    // 0x06000576  slot 65535  RVA 0x02A25C40
    public void .ctor();
    // 0x06000577  slot 65535  RVA 0x02A22C58
    public void .ctor(UnityEngine.RectInt value);
    // 0x06000578  slot 4  RVA 0x02A25C48
    public virtual UsingTheirs.RemoteInspector.RemoteValueType get_unionKey();
    // 0x06000579  slot 5  RVA 0x02A25C50
    public virtual object ToObject(System.Type type);
    // 0x0600057A  slot 6  RVA 0x02A25CC0
    public virtual UnityEngine.RectInt get_value();
    // 0x0600057B  slot 7  RVA 0x02A25CCC
    public virtual void set_value(UnityEngine.RectInt value);
    // 0x17000126
    public T unionKey { get; set; }
    // 0x17000127
    public T value { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000F7
  public class RemoteVector2Int : UsingTheirs.RemoteInspector.RemoteValue
  {
    // 0x0400027E
    UnityEngine.Vector2Int <value>k__BackingField;
    // 0x0600057C  slot 65535  RVA 0x02A27370
    public void .ctor();
    // 0x0600057D  slot 65535  RVA 0x02A22CA0
    public void .ctor(UnityEngine.Vector2Int value);
    // 0x0600057E  slot 4  RVA 0x02A27378
    public virtual UsingTheirs.RemoteInspector.RemoteValueType get_unionKey();
    // 0x0600057F  slot 5  RVA 0x02A27380
    public virtual object ToObject(System.Type type);
    // 0x06000580  slot 6  RVA 0x02A273F0
    public virtual UnityEngine.Vector2Int get_value();
    // 0x06000581  slot 7  RVA 0x02A273F8
    public virtual void set_value(UnityEngine.Vector2Int value);
    // 0x17000128
    public T unionKey { get; set; }
    // 0x17000129
    public T value { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000F8
  public class RemoteVector3Int : UsingTheirs.RemoteInspector.RemoteValue
  {
    // 0x0400027F
    UnityEngine.Vector3Int <value>k__BackingField;
    // 0x06000582  slot 65535  RVA 0x02A27498
    public void .ctor();
    // 0x06000583  slot 65535  RVA 0x02A22CD8
    public void .ctor(UnityEngine.Vector3Int value);
    // 0x06000584  slot 4  RVA 0x02A274A0
    public virtual UsingTheirs.RemoteInspector.RemoteValueType get_unionKey();
    // 0x06000585  slot 5  RVA 0x02A274A8
    public virtual object ToObject(System.Type type);
    // 0x06000586  slot 6  RVA 0x02A2751C
    public virtual UnityEngine.Vector3Int get_value();
    // 0x06000587  slot 7  RVA 0x02A2752C
    public virtual void set_value(UnityEngine.Vector3Int value);
    // 0x1700012A
    public T unionKey { get; set; }
    // 0x1700012B
    public T value { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000F9
  public class RemoteEnum : UsingTheirs.RemoteInspector.RemoteValue
  {
    // 0x04000280
    string <value>k__BackingField;
    // 0x06000588  slot 65535  RVA 0x02A2553C
    public void .ctor();
    // 0x06000589  slot 65535  RVA 0x02A22D20
    public void .ctor(System.Enum e);
    // 0x0600058A  slot 5  RVA 0x02A25544
    public virtual object ToObject(System.Type type);
    // 0x0600058B  slot 4  RVA 0x02A256DC
    public virtual UsingTheirs.RemoteInspector.RemoteValueType get_unionKey();
    // 0x0600058C  slot 6  RVA 0x02A256E4
    public virtual string get_value();
    // 0x0600058D  slot 7  RVA 0x02A256EC
    public virtual void set_value(string value);
    // 0x1700012C
    public T unionKey { get; set; }
    // 0x1700012D
    public T value { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000FA
  public class RemoteUnityObjectRef : UsingTheirs.RemoteInspector.RemoteValue
  {
    // 0x04000281
    int <instanceID>k__BackingField;
    // 0x04000282
    string <name>k__BackingField;
    // 0x04000283
    string <summary>k__BackingField;
    // 0x04000284
    UnityEngine.GUIContent _summayContent;
    // 0x0600058E  slot 65535  RVA 0x02A26F30
    public void .ctor();
    // 0x0600058F  slot 65535  RVA 0x02A26F38
    public void .ctor(int instanceID, string name, string summary);
    // 0x06000590  slot 65535  RVA 0x02A2317C
    public void .ctor(System.Type t, UnityEngine.Object obj);
    // 0x06000591  slot 5  RVA 0x02A270F4
    public virtual object ToObject(System.Type type);
    // 0x06000592  slot 4  RVA 0x02A2716C
    public virtual UsingTheirs.RemoteInspector.RemoteValueType get_unionKey();
    // 0x06000593  slot 6  RVA 0x02A27174
    public virtual int get_instanceID();
    // 0x06000594  slot 7  RVA 0x02A2717C
    public virtual void set_instanceID(int value);
    // 0x06000595  slot 8  RVA 0x02A27184
    public virtual string get_name();
    // 0x06000596  slot 9  RVA 0x02A2718C
    public virtual void set_name(string value);
    // 0x06000597  slot 10  RVA 0x02A27194
    public virtual string get_summary();
    // 0x06000598  slot 11  RVA 0x02A2719C
    public virtual void set_summary(string value);
    // 0x1700012E
    public T unionKey { get; set; }
    // 0x1700012F
    public T instanceID { get; set; }
    // 0x17000130
    public T name { get; set; }
    // 0x17000131
    public T summary { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000FB
  public class RemoteUnityTextureRef : UsingTheirs.RemoteInspector.RemoteUnityObjectRef
  {
    // 0x06000599  slot 65535  RVA 0x02A271A4
    public void .ctor();
    // 0x0600059A  slot 65535  RVA 0x02A22F2C
    public void .ctor(System.Type t, UnityEngine.Texture tex);
    // 0x0600059B  slot 65535  RVA 0x02A271AC
    public void .ctor(System.Type t, object o);
    // 0x0600059C  slot 4  RVA 0x02A27244
    public virtual UsingTheirs.RemoteInspector.RemoteValueType get_unionKey();
    // 0x17000132
    public T unionKey { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000FC
  public class RemoteUnityMaterialRef : UsingTheirs.RemoteInspector.RemoteUnityObjectRef
  {
    // 0x04000285
    string <shaderName>k__BackingField;
    // 0x0600059D  slot 65535  RVA 0x02A26F28
    public void .ctor();
    // 0x0600059E  slot 65535  RVA 0x02A22D70
    public void .ctor(UnityEngine.Material mat);
    // 0x0600059F  slot 4  RVA 0x02A26FA8
    public virtual UsingTheirs.RemoteInspector.RemoteValueType get_unionKey();
    // 0x060005A0  slot 12  RVA 0x02A26FB0
    public virtual string get_shaderName();
    // 0x060005A1  slot 13  RVA 0x02A26FB8
    public virtual void set_shaderName(string value);
    // 0x17000133
    public T unionKey { get; set; }
    // 0x17000134
    public T shaderName { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000FD
  public class RemoteUnityObject : UsingTheirs.RemoteInspector.RemoteObject
  {
    // 0x04000286
    int <instanceId>k__BackingField;
    // 0x04000287
    string <name>k__BackingField;
    // 0x060005A2  slot 65535  RVA 0x02A26CCC
    public void .ctor();
    // 0x060005A3  slot 65535  RVA 0x02A26FC0
    public void .ctor(int instanceID, string name);
    // 0x060005A4  slot 4  RVA 0x02A2701C
    public virtual UsingTheirs.RemoteInspector.RemoteValueType get_unionKey();
    // 0x060005A5  slot 10  RVA 0x02A27024
    public virtual int get_instanceId();
    // 0x060005A6  slot 11  RVA 0x02A2702C
    public virtual void set_instanceId(int value);
    // 0x060005A7  slot 12  RVA 0x02A27034
    public virtual string get_name();
    // 0x060005A8  slot 13  RVA 0x02A2703C
    public virtual void set_name(string value);
    // 0x060005A9  slot 3  RVA 0x02A27044
    public virtual string ToString();
    // 0x17000135
    public T unionKey { get; set; }
    // 0x17000136
    public T instanceId { get; set; }
    // 0x17000137
    public T name { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000FE
  public class RemoteUnityGameObject : UsingTheirs.RemoteInspector.RemoteUnityObject
  {
    // 0x04000288
    UsingTheirs.RemoteInspector.RemoteValue <active>k__BackingField;
    // 0x04000289
    UsingTheirs.RemoteInspector.RemoteUnityComponent[] <components>k__BackingField;
    // 0x0400028A
    int <pendingChildCount>k__BackingField;
    // 0x0400028B
    System.Collections.Generic.List<UsingTheirs.RemoteInspector.RemoteUnityGameObject> <childGameObjects>k__BackingField;
    // 0x0400028C
    UsingTheirs.RemoteInspector.RemoteUnityGameObject <parent>k__BackingField;
    // 0x0400028D
    System.Collections.Generic.HashSet<string> <componentsHashSet>k__BackingField;
    // 0x060005AA  slot 65535  RVA 0x02A1B844
    public void .ctor();
    // 0x060005AB  slot 4  RVA 0x02A26E10
    public virtual UsingTheirs.RemoteInspector.RemoteValueType get_unionKey();
    // 0x060005AC  slot 14  RVA 0x02A26E18
    public virtual UsingTheirs.RemoteInspector.RemoteValue get_active();
    // 0x060005AD  slot 15  RVA 0x02A26E20
    public virtual void set_active(UsingTheirs.RemoteInspector.RemoteValue value);
    // 0x060005AE  slot 16  RVA 0x02A26E28
    public virtual UsingTheirs.RemoteInspector.RemoteUnityComponent[] get_components();
    // 0x060005AF  slot 17  RVA 0x02A26E30
    public virtual void set_components(UsingTheirs.RemoteInspector.RemoteUnityComponent[] value);
    // 0x060005B0  slot 18  RVA 0x02A26E38
    public virtual int get_pendingChildCount();
    // 0x060005B1  slot 19  RVA 0x02A26E40
    public virtual void set_pendingChildCount(int value);
    // 0x060005B2  slot 20  RVA 0x02A26E48
    public virtual System.Collections.Generic.List<UsingTheirs.RemoteInspector.RemoteUnityGameObject> get_childGameObjects();
    // 0x060005B3  slot 21  RVA 0x02A26E50
    public virtual void set_childGameObjects(System.Collections.Generic.List<UsingTheirs.RemoteInspector.RemoteUnityGameObject> value);
    // 0x060005B4  slot 22  RVA 0x02A26E58
    public virtual UsingTheirs.RemoteInspector.RemoteUnityGameObject get_parent();
    // 0x060005B5  slot 23  RVA 0x02A26E60
    public virtual void set_parent(UsingTheirs.RemoteInspector.RemoteUnityGameObject value);
    // 0x060005B6  slot 65535  RVA 0x02A26E68
    public System.Collections.Generic.HashSet<string> get_componentsHashSet();
    // 0x060005B7  slot 65535  RVA 0x02A26E70
    public void set_componentsHashSet(System.Collections.Generic.HashSet<string> value);
    // 0x060005B8  slot 3  RVA 0x02A26E78
    public virtual string ToString();
    // 0x17000138
    public T unionKey { get; set; }
    // 0x17000139
    public T active { get; set; }
    // 0x1700013A
    public T components { get; set; }
    // 0x1700013B
    public T pendingChildCount { get; set; }
    // 0x1700013C
    public T childGameObjects { get; set; }
    // 0x1700013D
    public T parent { get; set; }
    // 0x1700013E
    public TProcessor componentsHashSet { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x020000FF
  public class RemoteUnityComponent : UsingTheirs.RemoteInspector.RemoteUnityObject
  {
    // 0x0400028E
    string <aqn>k__BackingField;
    // 0x0400028F
    bool <hasEnabled>k__BackingField;
    // 0x04000290
    bool <enabled>k__BackingField;
    // 0x04000291
    string <error>k__BackingField;
    // 0x060005B9  slot 65535  RVA 0x02A1EF10
    public void .ctor();
    // 0x060005BA  slot 65535  RVA 0x02A26CD4
    public void .ctor(string aqn);
    // 0x060005BB  slot 4  RVA 0x02A26D10
    public virtual UsingTheirs.RemoteInspector.RemoteValueType get_unionKey();
    // 0x060005BC  slot 14  RVA 0x02A26D18
    public virtual string get_aqn();
    // 0x060005BD  slot 15  RVA 0x02A26D20
    public virtual void set_aqn(string value);
    // 0x060005BE  slot 16  RVA 0x02A26D28
    public virtual bool get_hasEnabled();
    // 0x060005BF  slot 17  RVA 0x02A26D30
    public virtual void set_hasEnabled(bool value);
    // 0x060005C0  slot 18  RVA 0x02A26D3C
    public virtual bool get_enabled();
    // 0x060005C1  slot 19  RVA 0x02A26D44
    public virtual void set_enabled(bool value);
    // 0x060005C2  slot 20  RVA 0x02A26D50
    public virtual string get_error();
    // 0x060005C3  slot 21  RVA 0x02A26D58
    public virtual void set_error(string value);
    // 0x060005C4  slot 3  RVA 0x02A26D60
    public virtual string ToString();
    // 0x1700013F
    public T unionKey { get; set; }
    // 0x17000140
    public T aqn { get; set; }
    // 0x17000141
    public T hasEnabled { get; set; }
    // 0x17000142
    public T enabled { get; set; }
    // 0x17000143
    public T error { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x02000100
  public sealed interface SerializationConfig
  {
    // 0x060005C5  slot 65535  RVA 0x02A1FCBC
    public static bool IsSerializable(bool compulsoryOnly, System.Reflection.MemberInfo memberInfo, System.Type type, string name, System.Type ownerType);
    // 0x060005C6  slot 65535  RVA 0x02A1DACC
    public static System.Type GetArrayElementType(System.Type type);
    // 0x060005C7  slot 65535  RVA 0x02A15564
    public static bool IsGenericList(System.Type type);
    // 0x060005C8  slot 65535  RVA 0x02A276A0
    public static bool IsCompulsorySerializable(System.Reflection.MemberInfo memberInfo, System.Type type, string name, System.Type ownerType);
    // 0x060005C9  slot 65535  no body
    internal static int SerializeMessage(byte[] outBuf, T obj);
    // 0x060005CA  slot 65535  no body
    internal static T DeserializeMessage(byte[] inBuf);
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x02000101
  public class DeserializationException : System.Exception
  {
    // 0x04000292
    System.Type _type;
    // 0x04000293
    string _value;
    // 0x060005CB  slot 65535  RVA 0x02A182E4
    public System.Type get_type();
    // 0x060005CC  slot 65535  RVA 0x02A182EC
    public string get_value();
    // 0x060005CD  slot 65535  RVA 0x02A182F4
    public void .ctor(System.Type type, string value, System.Exception innerException);
    // 0x17000144
    public T type { get; set; }
    // 0x17000145
    public T value { get; set; }
  }
}

  // token 0x02000103
  public sealed class Handler : System.MulticastDelegate
  {
    // 0x060005DA  slot 65535  RVA 0x02A2837C
    public void .ctor(object object, System.IntPtr method);
    // 0x060005DB  slot 13  RVA 0x02A2EAF0
    public virtual int Invoke(byte[] reqBuf, byte[] resBuf);
    // 0x060005DC  slot 14  RVA 0x02A2EE8C
    public virtual System.IAsyncResult BeginInvoke(byte[] reqBuf, byte[] resBuf, System.AsyncCallback callback, object object);
    // 0x060005DD  slot 15  RVA 0x02A2EEC0
    public virtual int EndInvoke(byte[] resBuf, System.IAsyncResult result);
  }

  // token 0x02000104
  private sealed class <>c__DisplayClass15_0
  {
    // 0x0400029A
    Handler handler;
    // 0x0400029B
    byte[] curReqBuf;
    // 0x0400029C
    UsingTheirs.RemoteInspector.ServerHttpJsonPost <>4__this;
    // 0x0400029D
    System.Net.HttpListenerResponse res;
    // 0x060005DE  slot 65535  RVA 0x02A27F3C
    public void .ctor();
    // 0x060005DF  slot 65535  RVA 0x02A2E9A0
    internal void <HandleRequest>b__0();
  }

namespace UsingTheirs.RemoteInspector
{
  // token 0x02000102
  public class ServerHttpJsonPost : UnityEngine.MonoBehaviour
  {
    // 0x04000294
    short listenPort;
    // 0x04000295
    System.Collections.Generic.Dictionary<string, Handler> handlers;
    // 0x04000296
    System.Net.HttpListener httpListener;
    // 0x04000297
    System.Collections.Generic.Queue<System.Action> mainThreadJobs;
    // 0x04000298
    byte[] _resBuf;
    // 0x04000299
    System.Collections.Generic.Queue<byte[]> _reqBufQueue;
    // 0x060005CE  slot 65535  RVA 0x02A277B0
    public void AddHandler(string urlPath, Handler handler);
    // 0x060005CF  slot 65535  RVA 0x02A23618
    public void RemoveHandler(string urlPath);
    // 0x060005D0  slot 65535  RVA 0x02A2781C
    private void Start();
    // 0x060005D1  slot 65535  RVA 0x02A27964
    private void OnDestroy();
    // 0x060005D2  slot 65535  RVA 0x02A27994
    private void Update();
    // 0x060005D3  slot 65535  RVA 0x02A27998
    private void TryRunAMainThreadJob();
    // 0x060005D4  slot 65535  RVA 0x02A27A94
    private void SendMainThreadJob(System.Action job);
    // 0x060005D5  slot 65535  RVA 0x02A27B58
    private void ListenerCallback(System.IAsyncResult result);
    // 0x060005D6  slot 65535  RVA 0x02A27D30
    private void HandleRequest(System.Net.HttpListenerRequest req, System.Net.HttpListenerResponse res, Handler handler);
    // 0x060005D7  slot 65535  RVA 0x02A27F44
    private void ReadBytes(System.Net.HttpListenerRequest req, byte[] buf);
    // 0x060005D8  slot 65535  RVA 0x02A27F00
    private void HandleError(System.Net.HttpListenerRequest req, System.Net.HttpListenerResponse res);
    // 0x060005D9  slot 65535  RVA 0x02A28020
    public void .ctor();
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x02000105
  public class ServerRemoteInspector : UnityEngine.MonoBehaviour
  {
    // 0x0400029E
    UsingTheirs.RemoteInspector.ServerHttpJsonPost _httpServer;
    // 0x0400029F
    UsingTheirs.RemoteInspector.HttpNetworkServer _httpServerAdapter;
    // 0x040002A0
    UsingTheirs.RemoteInspector.ServerRemoteInspector _instance;
    // 0x060005E0  slot 65535  RVA 0x02A28144
    private void Awake();
    // 0x060005E1  slot 65535  RVA 0x02A2822C
    private void Start();
    // 0x060005E2  slot 65535  RVA 0x02A283DC
    private void OnDestroy();
    // 0x060005E3  slot 65535  RVA 0x02A284A4
    private int HandlerConnectionTest(byte[] reqBuf, byte[] outBuf);
    // 0x060005E4  slot 65535  RVA 0x02A2852C
    public void .ctor();
  }
}

  // token 0x02000107
  public sealed interface Unknown
  {
  }

namespace UsingTheirs.RemoteInspector
{
  // token 0x02000106
  public sealed interface RITypeCache
  {
    // 0x040002A1
    System.Type unknownType;
    // 0x040002A2
    System.Collections.Generic.Dictionary<string, System.Type> _cachedTypes;
    // 0x060005E5  slot 65535  RVA 0x02A1B3C4
    public static System.Type FromAqn(string aqn, bool throwException);
    // 0x060005E6  slot 65535  RVA 0x02A248D0
    private static System.Type ThrowOrReturn(string msg, bool throwException);
    // 0x060005E7  slot 65535  RVA 0x02A24980
    private static void .cctor();
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x02000108
  public sealed interface DebugView
  {
    // 0x040002A3
    UsingTheirs.RemoteInspector.RefreshHierarchyRes lastRefreshHierarchyRes;
    // 0x040002A4
    UsingTheirs.RemoteInspector.RefreshGameObjectRes lastRefreshGameObjectRes;
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x02000109
  public interface IGuiApi
  {
    // 0x060005E8  slot 0  no body
    public virtual void BeginChangeCheck();
    // 0x060005E9  slot 1  no body
    public virtual bool EndChangeCheck();
    // 0x060005EA  slot 2  no body
    public virtual int IntField(UnityEngine.GUIContent label, int value);
    // 0x060005EB  slot 3  no body
    public virtual long LongField(UnityEngine.GUIContent label, long value);
    // 0x060005EC  slot 4  no body
    public virtual bool Toggle(UnityEngine.GUIContent label, bool value);
    // 0x060005ED  slot 5  no body
    public virtual float FloatField(UnityEngine.GUIContent label, float value);
    // 0x060005EE  slot 6  no body
    public virtual string TextField(UnityEngine.GUIContent label, string value);
    // 0x060005EF  slot 7  no body
    public virtual System.Enum EnumPopup(UnityEngine.GUIContent label, System.Enum selected);
    // 0x060005F0  slot 8  no body
    public virtual UnityEngine.Bounds BoundsField(UnityEngine.GUIContent label, UnityEngine.Bounds value);
    // 0x060005F1  slot 9  no body
    public virtual UnityEngine.BoundsInt BoundsIntField(UnityEngine.GUIContent label, UnityEngine.BoundsInt value);
    // 0x060005F2  slot 10  no body
    public virtual UnityEngine.Color ColorField(UnityEngine.GUIContent label, UnityEngine.Color color);
    // 0x060005F3  slot 11  no body
    public virtual double DoubleField(UnityEngine.GUIContent label, double value);
    // 0x060005F4  slot 12  no body
    public virtual UnityEngine.Rect RectField(UnityEngine.GUIContent label, UnityEngine.Rect value);
    // 0x060005F5  slot 13  no body
    public virtual UnityEngine.RectInt RectIntField(UnityEngine.GUIContent label, UnityEngine.RectInt value);
    // 0x060005F6  slot 14  no body
    public virtual UnityEngine.Vector2 Vector2Field(UnityEngine.GUIContent label, UnityEngine.Vector2 value);
    // 0x060005F7  slot 15  no body
    public virtual UnityEngine.Vector2Int Vector2IntField(UnityEngine.GUIContent label, UnityEngine.Vector2Int value);
    // 0x060005F8  slot 16  no body
    public virtual UnityEngine.Vector3 Vector3Field(UnityEngine.GUIContent label, UnityEngine.Vector3 value);
    // 0x060005F9  slot 17  no body
    public virtual UnityEngine.Vector3Int Vector3IntField(UnityEngine.GUIContent label, UnityEngine.Vector3Int value);
    // 0x060005FA  slot 18  no body
    public virtual UnityEngine.Vector4 Vector4Field(UnityEngine.GUIContent label, UnityEngine.Vector4 value);
    // 0x060005FB  slot 19  no body
    public virtual void LabelField(UnityEngine.GUIContent label, UnityEngine.GUIContent value);
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x0200010A
  public sealed interface InstanceIdToObjectMap
  {
    // 0x040002A5
    System.Collections.Generic.Dictionary<int, UnityEngine.Object> _map;
    // 0x060005FC  slot 65535  RVA 0x02A236C0
    public static UnityEngine.Object Find(int id);
    // 0x060005FD  slot 65535  RVA 0x02A1E994
    public static void Add(UnityEngine.Object obj);
    // 0x060005FE  slot 65535  RVA 0x02A1C5B4
    public static void Clear();
    // 0x060005FF  slot 65535  RVA 0x02A2376C
    private static void .cctor();
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x0200010B
  public class MemberPath
  {
    // 0x040002A6
    string[] _names;
    // 0x040002A7
    UsingTheirs.RemoteInspector.MemberPath _empty;
    // 0x06000600  slot 65535  RVA 0x02A20B00
    public int get_depth();
    // 0x06000601  slot 65535  RVA 0x02A23868
    public static UsingTheirs.RemoteInspector.MemberPath get_Empty();
    // 0x06000602  slot 65535  RVA 0x02A238CC
    public void .ctor();
    // 0x06000603  slot 65535  RVA 0x02A238F4
    public void .ctor(string path);
    // 0x06000604  slot 65535  RVA 0x02A23998
    private void .ctor(string[] names, string addName);
    // 0x06000605  slot 65535  RVA 0x02A23428
    public UsingTheirs.RemoteInspector.MemberPath AddName(string name);
    // 0x06000606  slot 3  RVA 0x02A23AA8
    public virtual string ToString();
    // 0x06000607  slot 65535  RVA 0x02A23B28
    private static void .cctor();
    // 0x17000146
    public T depth { get; set; }
    // 0x17000147
    public T Empty { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x0200010C
  public sealed interface RILogger
  {
    // 0x040002A8
    string header;
    // 0x06000608  slot 65535  RVA 0x02A2460C
    internal static void Log(string msg, UnityEngine.Object context);
    // 0x06000609  slot 65535  RVA 0x02A246CC
    internal static void LogWarning(string msg, UnityEngine.Object context);
    // 0x0600060A  slot 65535  RVA 0x02A1B1D0
    internal static void LogError(string msg, UnityEngine.Object context);
    // 0x0600060B  slot 65535  RVA 0x02A1D598
    internal static void LogException(System.Exception e);
    // 0x0600060C  slot 65535  RVA 0x02A2478C
    private static void .cctor();
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x0200010D
  public class ReflectionUtil
  {
    // 0x040002A9
    string _version;
    // 0x0600060D  slot 65535  RVA 0x02A2481C
    internal static string get_version();
    // 0x0600060E  slot 65535  RVA 0x02A24A64
    public void .ctor();
    // 0x17000148
    public T version { get; set; }
  }
}

namespace UsingTheirs.RemoteInspector
{
  // token 0x0200010E
  public sealed interface VTable
  {
    // 0x0600060F  slot 65535  RVA 0x02A231F4
    public static bool IsStructOrClass(System.Type type);
    // 0x06000610  slot 65535  RVA 0x02A223D4
    public static bool IsNull(object obj);
    // 0x06000611  slot 65535  RVA 0x02A160A8
    public static object GetObject(System.Type type, UsingTheirs.RemoteInspector.RemoteValue value);
    // 0x06000612  slot 65535  RVA 0x02A1DD94
    public static UsingTheirs.RemoteInspector.RemoteType CreateRemoteType(System.Type type);
    // 0x06000613  slot 65535  RVA 0x02A288D4
    public static UsingTheirs.RemoteInspector.RemoteValue CreateNew(UsingTheirs.RemoteInspector.RemoteType remoteType);
    // 0x06000614  slot 65535  RVA 0x02A267E0
    public static UsingTheirs.RemoteInspector.RemoteValue CreateDefault(UsingTheirs.RemoteInspector.RemoteType remoteType);
    // 0x06000615  slot 65535  RVA 0x02A20F90
    public static object CreateDefault(System.Type type);
    // 0x06000616  slot 65535  RVA 0x02A28A10
    public static string GetTypeName(UsingTheirs.RemoteInspector.RemoteType type);
    // 0x06000617  slot 65535  RVA 0x02A26314
    public static System.Type GetSystemType(UsingTheirs.RemoteInspector.RemoteType type);
    // 0x06000618  slot 65535  RVA 0x02A28DA8
    public static bool IsAssignableReference(UsingTheirs.RemoteInspector.RemoteValue srcValue, UsingTheirs.RemoteInspector.RemoteType targetType);
    // 0x06000619  slot 65535  RVA 0x02A291F8
    public static UsingTheirs.RemoteInspector.RemoteValue CreateAssignedReference(UsingTheirs.RemoteInspector.RemoteValue srcValue, UsingTheirs.RemoteInspector.RemoteType targetType);
  }
}

  // token 0x02000110
  private sealed struct __StaticArrayInitTypeSize=16
  {
  }

  // token 0x02000111
  private sealed struct __StaticArrayInitTypeSize=24
  {
  }

  // token 0x02000112
  private sealed struct __StaticArrayInitTypeSize=32
  {
  }

  // token 0x02000113
  private sealed struct __StaticArrayInitTypeSize=36
  {
  }

  // token 0x0200010F
  internal sealed class <5a2af916-400c-48eb-bf13-ea43f8b64a55><PrivateImplementationDetails>
  {
    // 0x040002AA
    __StaticArrayInitTypeSize=32 022668F3F6D2FE01A81E16CEE0448FD59E663E238E7103FE0FE526F9F25F4E66;
    // 0x040002AB
    __StaticArrayInitTypeSize=32 0E0CC38626E4C2981C3482630CC5720EBE4ACAE8DCD14257B7CA11A52E6FD94D;
    // 0x040002AC
    __StaticArrayInitTypeSize=36 7D420DB94F12BA4AF228BAF667EB26F06D756CE8B8AE83531FF3152853B0719F;
    // 0x040002AD
    __StaticArrayInitTypeSize=36 B664624B1F2CBC0DF530DA67D4B6D4724EEFCD538A2B0C6A7CA37BC9A69D45A9;
    // 0x040002AE
    __StaticArrayInitTypeSize=16 B7CFF6D50403B3246437C73599988C8F501401C2F7B94781118333ECA9845324;
    // 0x040002AF
    __StaticArrayInitTypeSize=24 CCBBFFF25A09D90687047098BE7C1CDB7C8D3743E003BA0B8DC0CED9DA9F0408;
  }

namespace ZeroFormatter
{
  // token 0x02000114
  internal sealed interface EnumerableExtensions
  {
    // 0x0600061A  slot 65535  no body
    public static T[] StartsWith(T[] array, T firstValue);
  }
}

  // token 0x02000116
  private sealed class NullDirtyTracker : ZeroFormatter.DirtyTracker
  {
    // 0x06000622  slot 65535  RVA 0x02A188F0
    public void .ctor();
    // 0x06000623  slot 4  RVA 0x02A2E7E8
    public virtual bool get_IsDirty();
    // 0x06000624  slot 6  RVA 0x02A2E7F0
    public virtual ZeroFormatter.DirtyTracker CreateChild();
    // 0x06000625  slot 5  RVA 0x02A2E7F4
    public virtual void Dirty();
    // 0x1700014A
    public T IsDirty { get; set; }
  }

namespace ZeroFormatter
{
  // token 0x02000115
  internal class DirtyTracker
  {
    // 0x040002B0
    ZeroFormatter.DirtyTracker NullTracker;
    // 0x040002B1
    ZeroFormatter.DirtyTracker parent;
    // 0x040002B2
    bool <IsDirty>k__BackingField;
    // 0x0600061B  slot 4  RVA 0x02A18778
    public virtual bool get_IsDirty();
    // 0x0600061C  slot 65535  RVA 0x02A18780
    private void set_IsDirty(bool value);
    // 0x0600061D  slot 65535  RVA 0x02A1878C
    public void .ctor();
    // 0x0600061E  slot 65535  RVA 0x02A187B4
    private void .ctor(ZeroFormatter.DirtyTracker parent);
    // 0x0600061F  slot 5  RVA 0x02A18800
    public virtual void Dirty();
    // 0x06000620  slot 6  RVA 0x02A18824
    public virtual ZeroFormatter.DirtyTracker CreateChild();
    // 0x06000621  slot 65535  RVA 0x02A18880
    private static void .cctor();
    // 0x17000149
    public T IsDirty { get; set; }
  }
}

  // token 0x02000118
  public sealed interface CustomSerializer`1
  {
    // 0x06000633  slot 65535  no body
    public static byte[] Serialize(T obj);
    // 0x06000634  slot 65535  no body
    public static int Serialize(byte[] buffer, int offset, T obj);
    // 0x06000635  slot 65535  no body
    public static void Serialize(System.IO.Stream stream, T obj);
    // 0x06000636  slot 65535  no body
    public static T Deserialize(byte[] bytes);
    // 0x06000637  slot 65535  no body
    public static T Deserialize(byte[] bytes, int offset);
    // 0x06000638  slot 65535  no body
    public static T Deserialize(System.IO.Stream stream);
    // 0x06000639  slot 65535  no body
    public static T Convert(T obj, bool forceConvert);
  }

namespace ZeroFormatter
{
  // token 0x02000117
  internal sealed interface ZeroFormatterSerializer
  {
    // 0x040002B3
    int DefaultMaxSize;
    // 0x040002B4
    int maxSize;
    // 0x06000626  slot 65535  RVA 0x02A2E330
    public static int get_MaximumLengthOfDeserialize();
    // 0x06000627  slot 65535  RVA 0x02A2E394
    public static void set_MaximumLengthOfDeserialize(int value);
    // 0x06000628  slot 65535  RVA 0x02A2E3FC
    public static void ValidateNewLength(int length);
    // 0x06000629  slot 65535  no body
    public static byte[] Serialize(T obj);
    // 0x0600062A  slot 65535  no body
    public static int Serialize(byte[] buffer, int offset, T obj);
    // 0x0600062B  slot 65535  no body
    public static void Serialize(System.IO.Stream stream, T obj);
    // 0x0600062C  slot 65535  no body
    public static T Deserialize(byte[] bytes);
    // 0x0600062D  slot 65535  no body
    public static T Deserialize(byte[] bytes, int offset);
    // 0x0600062E  slot 65535  no body
    public static T Deserialize(System.IO.Stream stream);
    // 0x0600062F  slot 65535  no body
    public static T Convert(T obj, bool forceConvert);
    // 0x06000630  slot 65535  no body
    public static bool IsFormattedObject(T obj);
    // 0x06000631  slot 65535  RVA 0x02A2E5B0
    private static System.ArraySegment<byte> FillFromStream(System.IO.Stream input);
    // 0x06000632  slot 65535  RVA 0x02A2E714
    private static void .cctor();
    // 0x1700014B
    public T MaximumLengthOfDeserialize { get; set; }
  }
}

namespace ZeroFormatter.Segments
{
  // token 0x02000119
  internal interface IZeroFormatterSegment
  {
    // 0x0600063A  slot 0  no body
    public virtual bool CanDirectCopy();
    // 0x0600063B  slot 1  no body
    public virtual System.ArraySegment<byte> GetBufferReference();
    // 0x0600063C  slot 2  no body
    public virtual int Serialize(byte[] targetBytes, int offset);
  }
}

  // token 0x0200011B
  private sealed class <GetEnumerator>d__38
  {
    // 0x040002BD
    int <>1__state;
    // 0x040002BE
    System.Collections.Generic.KeyValuePair<TKey, TValue> <>2__current;
    // 0x040002BF
    ZeroFormatter.Segments.DictionarySegment<TTypeResolver, TKey, TValue> <>4__this;
    // 0x040002C0
    int <index>5__1;
    // 0x0600065D  slot 65535  no body
    public void .ctor(int <>1__state);
    // 0x0600065E  slot 5  no body
    private virtual sealed void System.IDisposable.Dispose();
    // 0x0600065F  slot 6  no body
    private virtual sealed bool MoveNext();
    // 0x06000660  slot 4  no body
    private virtual sealed System.Collections.Generic.KeyValuePair<TKey, TValue> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_Current();
    // 0x06000661  slot 8  no body
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000662  slot 7  no body
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x17000153
    public T System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Current { get; set; }
    // 0x17000154
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace ZeroFormatter.Segments
{
  // token 0x0200011A
  internal sealed class DictionarySegment`3
  {
    // 0x040002B5
    int count;
    // 0x040002B6
    System.Collections.Generic.IList<int> buckets;
    // 0x040002B7
    System.Collections.Generic.IList<ZeroFormatter.Segments.DictionaryEntry<TTypeResolver, TKey, TValue>> entries;
    // 0x040002B8
    int freeCount;
    // 0x040002B9
    int freeList;
    // 0x040002BA
    ZeroFormatter.DirtyTracker tracker;
    // 0x040002BB
    System.ArraySegment<byte> originalBytes;
    // 0x040002BC
    System.Collections.Generic.IEqualityComparer<TKey> comparer;
    // 0x0600063D  slot 65535  no body
    internal void .ctor(ZeroFormatter.DirtyTracker tracker, int size);
    // 0x0600063E  slot 65535  no body
    internal static ZeroFormatter.Segments.DictionarySegment<TTypeResolver, TKey, TValue> Create(ZeroFormatter.DirtyTracker tracker, byte[] bytes, int offset, int byteSize);
    // 0x0600063F  slot 65535  no body
    private void .ctor(ZeroFormatter.DirtyTracker tracker, System.ArraySegment<byte> originalBytes);
    // 0x06000640  slot 12  no body
    public virtual sealed int get_Count();
    // 0x06000641  slot 6  no body
    private virtual sealed System.Collections.Generic.ICollection<TKey> System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys();
    // 0x06000642  slot 7  no body
    private virtual sealed System.Collections.Generic.ICollection<TValue> System.Collections.Generic.IDictionary<TKey,TValue>.get_Values();
    // 0x06000643  slot 65535  no body
    public System.Collections.Generic.IEnumerable<TKey> get_Keys();
    // 0x06000644  slot 65535  no body
    public System.Collections.Generic.IEnumerable<TValue> get_Values();
    // 0x06000645  slot 4  no body
    public virtual sealed TValue get_Item(TKey key);
    // 0x06000646  slot 5  no body
    public virtual sealed void set_Item(TKey key, TValue value);
    // 0x06000647  slot 9  no body
    public virtual sealed void Add(TKey key, TValue value);
    // 0x06000648  slot 14  no body
    private virtual sealed void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add(System.Collections.Generic.KeyValuePair<TKey, TValue> keyValuePair);
    // 0x06000649  slot 16  no body
    private virtual sealed bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains(System.Collections.Generic.KeyValuePair<TKey, TValue> keyValuePair);
    // 0x0600064A  slot 18  no body
    private virtual sealed bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove(System.Collections.Generic.KeyValuePair<TKey, TValue> keyValuePair);
    // 0x0600064B  slot 15  no body
    public virtual sealed void Clear();
    // 0x0600064C  slot 8  no body
    public virtual sealed bool ContainsKey(TKey key);
    // 0x0600064D  slot 65535  no body
    public bool ContainsValue(TValue value);
    // 0x0600064E  slot 65535  no body
    private void CopyTo(System.Collections.Generic.KeyValuePair<TKey, TValue>[] array, int index);
    // 0x0600064F  slot 65535  no body
    private int FindEntry(TKey key);
    // 0x06000650  slot 10  no body
    public virtual sealed bool Remove(TKey key);
    // 0x06000651  slot 11  no body
    public virtual sealed bool TryGetValue(TKey key, TValue value);
    // 0x06000652  slot 13  no body
    private virtual sealed bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly();
    // 0x06000653  slot 17  no body
    private virtual sealed void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.CopyTo(System.Collections.Generic.KeyValuePair<TKey, TValue>[] array, int index);
    // 0x06000654  slot 65535  no body
    public System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<TKey, TValue>> GetEnumerator();
    // 0x06000655  slot 19  no body
    private virtual sealed System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<TKey, TValue>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator();
    // 0x06000656  slot 20  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x06000657  slot 65535  no body
    private void Insert(TKey key, TValue value, bool add);
    // 0x06000658  slot 65535  no body
    private void Resize();
    // 0x06000659  slot 65535  no body
    private void Resize(int newSize);
    // 0x0600065A  slot 21  no body
    public virtual sealed bool CanDirectCopy();
    // 0x0600065B  slot 22  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x0600065C  slot 23  no body
    public virtual sealed int Serialize(byte[] bytes, int offset);
    // 0x1700014C
    public T Count { get; set; }
    // 0x1700014D
    public T System.Collections.Generic.IDictionary<TKey,TValue>.Keys { get; set; }
    // 0x1700014E
    public T System.Collections.Generic.IDictionary<TKey,TValue>.Values { get; set; }
    // 0x1700014F
    public T Keys { get; set; }
    // 0x17000150
    public T Values { get; set; }
    // 0x17000151
    public T Item { get; set; }
    // 0x17000152
    public ReturnType System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.IsReadOnly { get; set; }
  }
}

namespace ZeroFormatter.Segments
{
  // token 0x0200011C
  internal sealed interface DictionaryEntry
  {
    // 0x06000663  slot 65535  no body
    public static ZeroFormatter.Segments.DictionaryEntry<TTypeResolver, TKey, TValue> Create(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
  }
}

namespace ZeroFormatter.Segments
{
  // token 0x0200011D
  internal sealed struct DictionaryEntry`3
  {
    // 0x040002C1
    int HashCode;
    // 0x040002C2
    int Next;
    // 0x040002C3
    TKey Key;
    // 0x040002C4
    TValue Value;
    // 0x06000664  slot 65535  no body
    public void .ctor(int hashCode, int next, TKey key, TValue value);
    // 0x06000665  slot 65535  no body
    public ZeroFormatter.Segments.DictionaryEntry<TTypeResolver, TKey, TValue> WithNext(int next);
    // 0x06000666  slot 65535  no body
    public ZeroFormatter.Segments.DictionaryEntry<TTypeResolver, TKey, TValue> WithValue(TValue value);
    // 0x06000667  slot 65535  no body
    public int Serialize(byte[] bytes, int offset);
  }
}

  // token 0x0200011F
  private sealed class <GetEnumerator>d__14
  {
    // 0x040002CB
    int <>1__state;
    // 0x040002CC
    System.Linq.IGrouping<TKey, TElement> <>2__current;
    // 0x040002CD
    ZeroFormatter.Segments.LookupSegment<TTypeResolver, TKey, TElement> <>4__this;
    // 0x040002CE
    int <i>5__1;
    // 0x040002CF
    System.Collections.Generic.IEnumerator<ZeroFormatter.Segments.GroupingSegment<TTypeResolver, TKey, TElement>> <>7__wrap1;
    // 0x06000675  slot 65535  no body
    public void .ctor(int <>1__state);
    // 0x06000676  slot 5  no body
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000677  slot 6  no body
    private virtual sealed bool MoveNext();
    // 0x06000678  slot 65535  no body
    private void <>m__Finally1();
    // 0x06000679  slot 4  no body
    private virtual sealed System.Linq.IGrouping<TKey, TElement> System.Collections.Generic.IEnumerator<System.Linq.IGrouping<TKey,TElement>>.get_Current();
    // 0x0600067A  slot 8  no body
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x0600067B  slot 7  no body
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x17000157
    public T System.Collections.Generic.IEnumerator<System.Linq.IGrouping<TKey,TElement>>.Current { get; set; }
    // 0x17000158
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace ZeroFormatter.Segments
{
  // token 0x0200011E
  internal class LookupSegment`3
  {
    // 0x040002C5
    TElement[] EmptyArray;
    // 0x040002C6
    System.Collections.Generic.IEqualityComparer<TKey> comparer;
    // 0x040002C7
    int count;
    // 0x040002C8
    System.Collections.Generic.IList<System.Collections.Generic.IList<ZeroFormatter.Segments.GroupingSegment<TTypeResolver, TKey, TElement>>> groupings;
    // 0x040002C9
    ZeroFormatter.DirtyTracker tracker;
    // 0x040002CA
    System.ArraySegment<byte> originalBytes;
    // 0x06000668  slot 65535  no body
    internal void .ctor(System.Linq.ILookup<TKey, TElement> source);
    // 0x06000669  slot 65535  no body
    public static ZeroFormatter.Segments.LookupSegment<TTypeResolver, TKey, TElement> Create(ZeroFormatter.DirtyTracker tracker, byte[] bytes, int offset, int byteSize);
    // 0x0600066A  slot 65535  no body
    private void .ctor();
    // 0x0600066B  slot 4  no body
    public virtual sealed int get_Count();
    // 0x0600066C  slot 5  no body
    public virtual sealed System.Collections.Generic.IEnumerable<TElement> get_Item(TKey key);
    // 0x0600066D  slot 6  no body
    public virtual sealed bool Contains(TKey key);
    // 0x0600066E  slot 7  no body
    public virtual sealed System.Collections.Generic.IEnumerator<System.Linq.IGrouping<TKey, TElement>> GetEnumerator();
    // 0x0600066F  slot 8  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x06000670  slot 65535  no body
    private ZeroFormatter.Segments.GroupingSegment<TTypeResolver, TKey, TElement> GetGrouping(TKey key, bool create);
    // 0x06000671  slot 9  no body
    public virtual sealed bool CanDirectCopy();
    // 0x06000672  slot 10  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x06000673  slot 11  no body
    public virtual sealed int Serialize(byte[] bytes, int offset);
    // 0x06000674  slot 65535  no body
    private static void .cctor();
    // 0x17000155
    public T Count { get; set; }
    // 0x17000156
    public T Item { get; set; }
  }
}

namespace ZeroFormatter.Segments
{
  // token 0x02000120
  internal class GroupingSegment`3
  {
    // 0x040002D0
    TKey key;
    // 0x040002D1
    int hashCode;
    // 0x040002D2
    System.Collections.Generic.IList<TElement> elements;
    // 0x040002D3
    ZeroFormatter.DirtyTracker tracker;
    // 0x040002D4
    System.ArraySegment<byte> originalBytes;
    // 0x0600067C  slot 65535  no body
    internal static ZeroFormatter.Segments.GroupingSegment<TTypeResolver, TKey, TElement> Create(ZeroFormatter.DirtyTracker tracker, byte[] bytes, int offset, int byteSize);
    // 0x0600067D  slot 65535  no body
    private void .ctor();
    // 0x0600067E  slot 65535  no body
    internal void .ctor(TKey key, int hashCode);
    // 0x0600067F  slot 65535  no body
    internal void Add(TElement element);
    // 0x06000680  slot 5  no body
    public virtual sealed System.Collections.Generic.IEnumerator<TElement> GetEnumerator();
    // 0x06000681  slot 6  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x06000682  slot 4  no body
    public virtual sealed TKey get_Key();
    // 0x06000683  slot 12  no body
    private virtual sealed int System.Collections.Generic.ICollection<TElement>.get_Count();
    // 0x06000684  slot 13  no body
    private virtual sealed bool System.Collections.Generic.ICollection<TElement>.get_IsReadOnly();
    // 0x06000685  slot 14  no body
    private virtual sealed void System.Collections.Generic.ICollection<TElement>.Add(TElement item);
    // 0x06000686  slot 15  no body
    private virtual sealed void System.Collections.Generic.ICollection<TElement>.Clear();
    // 0x06000687  slot 16  no body
    private virtual sealed bool System.Collections.Generic.ICollection<TElement>.Contains(TElement item);
    // 0x06000688  slot 17  no body
    private virtual sealed void System.Collections.Generic.ICollection<TElement>.CopyTo(TElement[] array, int arrayIndex);
    // 0x06000689  slot 18  no body
    private virtual sealed bool System.Collections.Generic.ICollection<TElement>.Remove(TElement item);
    // 0x0600068A  slot 9  no body
    private virtual sealed int System.Collections.Generic.IList<TElement>.IndexOf(TElement item);
    // 0x0600068B  slot 10  no body
    private virtual sealed void System.Collections.Generic.IList<TElement>.Insert(int index, TElement item);
    // 0x0600068C  slot 11  no body
    private virtual sealed void System.Collections.Generic.IList<TElement>.RemoveAt(int index);
    // 0x0600068D  slot 7  no body
    private virtual sealed TElement System.Collections.Generic.IList<TElement>.get_Item(int index);
    // 0x0600068E  slot 8  no body
    private virtual sealed void System.Collections.Generic.IList<TElement>.set_Item(int index, TElement value);
    // 0x0600068F  slot 19  no body
    public virtual sealed bool CanDirectCopy();
    // 0x06000690  slot 20  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x06000691  slot 21  no body
    public virtual sealed int Serialize(byte[] bytes, int offset);
    // 0x17000159
    public T Key { get; set; }
    // 0x1700015A
    public T System.Collections.Generic.ICollection<TElement>.Count { get; set; }
    // 0x1700015B
    public T System.Collections.Generic.ICollection<TElement>.IsReadOnly { get; set; }
    // 0x1700015C
    public FieldType System.Collections.Generic.IList<TElement>.Item { get; set; }
  }
}

  // token 0x02000122
  private sealed class <GetEnumerator>d__22
  {
    // 0x040002DC
    int <>1__state;
    // 0x040002DD
    T <>2__current;
    // 0x040002DE
    ZeroFormatter.Segments.ListSegment<TTypeResolver, T> <>4__this;
    // 0x040002DF
    int <i>5__1;
    // 0x060006A5  slot 65535  no body
    public void .ctor(int <>1__state);
    // 0x060006A6  slot 5  no body
    private virtual sealed void System.IDisposable.Dispose();
    // 0x060006A7  slot 6  no body
    private virtual sealed bool MoveNext();
    // 0x060006A8  slot 4  no body
    private virtual sealed T System.Collections.Generic.IEnumerator<T>.get_Current();
    // 0x060006A9  slot 8  no body
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060006AA  slot 7  no body
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x17000160
    public T System.Collections.Generic.IEnumerator<T>.Current { get; set; }
    // 0x17000161
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace ZeroFormatter.Segments
{
  // token 0x02000121
  internal interface ListSegment`2
  {
    // 0x040002D5
    System.ArraySegment<byte> originalBytes;
    // 0x040002D6
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T> formatter;
    // 0x040002D7
    ZeroFormatter.DirtyTracker tracker;
    // 0x040002D8
    int length;
    // 0x040002D9
    T[] cache;
    // 0x040002DA
    bool[] isCached;
    // 0x040002DB
    bool isAllCached;
    // 0x06000692  slot 65535  no body
    internal void .ctor(ZeroFormatter.DirtyTracker tracker, int length);
    // 0x06000693  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker tracker, System.ArraySegment<byte> originalBytes, int length);
    // 0x06000694  slot 65535  no body
    protected void CreateCacheWhenNotYet();
    // 0x06000695  slot 65535  no body
    protected void CacheAllWhenNotYet();
    // 0x06000696  slot 18  no body
    public virtual T get_Item(int index);
    // 0x06000697  slot 19  no body
    public virtual void set_Item(int index, T value);
    // 0x06000698  slot 20  no body
    protected virtual int GetOffset(int index);
    // 0x06000699  slot 9  no body
    public virtual sealed int get_Count();
    // 0x0600069A  slot 10  no body
    public virtual sealed bool get_IsReadOnly();
    // 0x0600069B  slot 13  no body
    public virtual sealed bool Contains(T item);
    // 0x0600069C  slot 6  no body
    public virtual sealed int IndexOf(T item);
    // 0x0600069D  slot 14  no body
    public virtual sealed void CopyTo(T[] array, int arrayIndex);
    // 0x0600069E  slot 16  no body
    public virtual sealed System.Collections.Generic.IEnumerator<T> GetEnumerator();
    // 0x0600069F  slot 17  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x060006A0  slot 11  no body
    public virtual sealed void Add(T item);
    // 0x060006A1  slot 12  no body
    public virtual sealed void Clear();
    // 0x060006A2  slot 7  no body
    public virtual sealed void Insert(int index, T item);
    // 0x060006A3  slot 15  no body
    public virtual sealed bool Remove(T item);
    // 0x060006A4  slot 8  no body
    public virtual sealed void RemoveAt(int index);
    // 0x1700015D
    public T Item { get; set; }
    // 0x1700015E
    public T Count { get; set; }
    // 0x1700015F
    public T IsReadOnly { get; set; }
  }
}

namespace ZeroFormatter.Segments
{
  // token 0x02000123
  internal class FixedListSegment`2 : ZeroFormatter.Segments.ListSegment<TTypeResolver, T>
  {
    // 0x040002E0
    int elementSize;
    // 0x060006AB  slot 65535  no body
    internal static ZeroFormatter.Segments.FixedListSegment<TTypeResolver, T> Create(ZeroFormatter.DirtyTracker tracker, byte[] bytes, int offset, int byteSize);
    // 0x060006AC  slot 65535  no body
    private void .ctor(ZeroFormatter.DirtyTracker tracker, System.ArraySegment<byte> originalBytes, int length);
    // 0x060006AD  slot 20  no body
    protected virtual int GetOffset(int index);
    // 0x060006AE  slot 18  no body
    public virtual T get_Item(int index);
    // 0x060006AF  slot 19  no body
    public virtual void set_Item(int index, T value);
    // 0x060006B0  slot 21  no body
    public virtual sealed bool CanDirectCopy();
    // 0x060006B1  slot 22  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x060006B2  slot 23  no body
    public virtual sealed int Serialize(byte[] bytes, int offset);
    // 0x17000162
    public T Item { get; set; }
  }
}

namespace ZeroFormatter.Segments
{
  // token 0x02000124
  internal class VariableListSegment`2 : ZeroFormatter.Segments.ListSegment<TTypeResolver, T>
  {
    // 0x060006B3  slot 65535  no body
    internal static ZeroFormatter.Segments.VariableListSegment<TTypeResolver, T> Create(ZeroFormatter.DirtyTracker tracker, byte[] bytes, int offset, int byteSize);
    // 0x060006B4  slot 65535  no body
    private void .ctor(ZeroFormatter.DirtyTracker tracker, System.ArraySegment<byte> originalBytes, int length);
    // 0x060006B5  slot 20  no body
    protected virtual int GetOffset(int index);
    // 0x060006B6  slot 18  no body
    public virtual T get_Item(int index);
    // 0x060006B7  slot 19  no body
    public virtual void set_Item(int index, T value);
    // 0x060006B8  slot 21  no body
    public virtual sealed bool CanDirectCopy();
    // 0x060006B9  slot 22  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x060006BA  slot 23  no body
    public virtual sealed int Serialize(byte[] bytes, int offset);
    // 0x17000163
    public T Item { get; set; }
  }
}

namespace ZeroFormatter.Segments
{
  // token 0x02000125
  internal sealed enum SegmentState
  {
    // 0x040002E1
    int value__;
    // 0x040002E2
    ZeroFormatter.Segments.SegmentState Original;
    // 0x040002E3
    ZeroFormatter.Segments.SegmentState Cached;
    // 0x040002E4
    ZeroFormatter.Segments.SegmentState Dirty;
  }
}

namespace ZeroFormatter.Segments
{
  // token 0x02000126
  internal sealed struct CacheSegment`2
  {
    // 0x040002E5
    ZeroFormatter.DirtyTracker tracker;
    // 0x040002E6
    ZeroFormatter.Segments.SegmentState state;
    // 0x040002E7
    System.ArraySegment<byte> serializedBytes;
    // 0x040002E8
    T cached;
    // 0x060006BB  slot 65535  no body
    public void .ctor(ZeroFormatter.DirtyTracker tracker, System.ArraySegment<byte> originalBytes);
    // 0x060006BC  slot 65535  no body
    public T get_Value();
    // 0x060006BD  slot 65535  no body
    public void set_Value(T value);
    // 0x060006BE  slot 4  no body
    public virtual sealed bool CanDirectCopy();
    // 0x060006BF  slot 5  no body
    public virtual sealed System.ArraySegment<byte> GetBufferReference();
    // 0x060006C0  slot 6  no body
    public virtual sealed int Serialize(byte[] targetBytes, int offset);
    // 0x17000164
    public T Value { get; set; }
  }
}

namespace ZeroFormatter.Segments
{
  // token 0x02000127
  internal sealed interface ObjectSegmentHelper
  {
    // 0x060006C1  slot 65535  RVA 0x02A23E18
    public static int GetByteSize(System.ArraySegment<byte> originalBytes);
    // 0x060006C2  slot 65535  RVA 0x02A23EB8
    public static int GetOffset(System.ArraySegment<byte> originalBytes, int index, int lastIndex, ZeroFormatter.DirtyTracker tracker);
    // 0x060006C3  slot 65535  RVA 0x02A23F88
    public static System.ArraySegment<byte> GetSegment(System.ArraySegment<byte> originalBytes, int index, int lastIndex, ZeroFormatter.DirtyTracker tracker);
    // 0x060006C4  slot 65535  no body
    public static T DeserializeSegment(System.ArraySegment<byte> originalBytes, int index, int lastIndex, ZeroFormatter.DirtyTracker tracker);
    // 0x060006C5  slot 65535  no body
    public static int SerializeFixedLength(byte[] targetBytes, int startOffset, int offset, int index, int lastIndex, System.ArraySegment<byte> originalBytes, byte[] extraBytes, ZeroFormatter.DirtyTracker tracker);
    // 0x060006C6  slot 65535  no body
    public static int SerializeSegment(byte[] targetBytes, int startOffset, int offset, int index, T segment);
    // 0x060006C7  slot 65535  no body
    public static int SerializeCacheSegment(byte[] targetBytes, int startOffset, int offset, int index, ZeroFormatter.Segments.CacheSegment<TTypeResolver, T> segment);
    // 0x060006C8  slot 65535  no body
    public static T GetFixedProperty(System.ArraySegment<byte> bytes, int index, int lastIndex, byte[] extraBytes, ZeroFormatter.DirtyTracker tracker);
    // 0x060006C9  slot 65535  no body
    public static void SetFixedProperty(System.ArraySegment<byte> bytes, int index, int lastIndex, byte[] extraBytes, T value, ZeroFormatter.DirtyTracker tracker);
    // 0x060006CA  slot 65535  RVA 0x02A24060
    public static int WriteSize(byte[] targetBytes, int startOffset, int lastOffset, int lastIndex);
    // 0x060006CB  slot 65535  RVA 0x02A2410C
    public static int DirectCopyAll(System.ArraySegment<byte> originalBytes, byte[] targetBytes, int targetOffset);
    // 0x060006CC  slot 65535  RVA 0x02A241EC
    private static int GetExtraBytesOffset(byte[] extraBytes, int binaryLastIndex, int index);
    // 0x060006CD  slot 65535  RVA 0x02A24280
    public static byte[] CreateExtraFixedBytes(int binaryLastIndex, int schemaLastIndex, int[] elementSizes);
    // 0x060006CE  slot 65535  no body
    public static int SerializeFromFormatter(byte[] bytes, int startOffset, int offset, int index, T value);
    // 0x060006CF  slot 65535  RVA 0x02A243D8
    public static System.Exception GetException1(string msgFormat, object o);
  }
}

  // token 0x02000129
  internal sealed interface Timestamp
  {
    // 0x040002E9
    System.DateTime UnixEpoch;
    // 0x040002EA
    long BclSecondsAtUnixEpoch;
    // 0x040002EB
    long UnixSecondsAtBclMaxValue;
    // 0x040002EC
    long UnixSecondsAtBclMinValue;
    // 0x040002ED
    int MaxNanos;
    // 0x060006FB  slot 65535  RVA 0x02A17CBC
    internal static bool IsNormalized(long seconds, int nanoseconds);
    // 0x060006FC  slot 65535  RVA 0x02A2E764
    private static void .cctor();
  }

  // token 0x0200012A
  internal sealed interface Duration
  {
    // 0x040002EE
    int NanosecondsPerSecond;
    // 0x040002EF
    int NanosecondsPerTick;
    // 0x040002F0
    long MaxSeconds;
    // 0x040002F1
    long MinSeconds;
    // 0x040002F2
    int MaxNanoseconds;
    // 0x040002F3
    int MinNanoseconds;
    // 0x060006FD  slot 65535  RVA 0x02A1791C
    internal static bool IsNormalized(long seconds, int nanoseconds);
  }

namespace ZeroFormatter.Internal
{
  // token 0x02000128
  internal sealed interface BinaryUtil
  {
    // 0x060006D0  slot 65535  RVA 0x02A16138
    private static void .cctor();
    // 0x060006D1  slot 65535  RVA 0x02A161E8
    public static void EnsureCapacity(byte[] bytes, int offset, int appendLength);
    // 0x060006D2  slot 65535  RVA 0x02A162E4
    public static void FastResize(byte[] array, int newSize);
    // 0x060006D3  slot 65535  RVA 0x02A163E8
    public static int WriteBoolean(byte[] bytes, int offset, bool value);
    // 0x060006D4  slot 65535  RVA 0x02A16498
    public static void WriteBooleanUnsafe(byte[] bytes, int offset, bool value);
    // 0x060006D5  slot 65535  RVA 0x02A164D8
    public static void WriteBooleanTrueUnsafe(byte[] bytes, int offset);
    // 0x060006D6  slot 65535  RVA 0x02A16518
    public static void WriteBooleanFalseUnsafe(byte[] bytes, int offset);
    // 0x060006D7  slot 65535  RVA 0x02A16554
    public static bool ReadBoolean(byte[] bytes, int offset);
    // 0x060006D8  slot 65535  RVA 0x02A16598
    public static int WriteByte(byte[] bytes, int offset, byte value);
    // 0x060006D9  slot 65535  RVA 0x02A16644
    public static byte ReadByte(byte[] bytes, int offset);
    // 0x060006DA  slot 65535  RVA 0x02A16680
    public static int WriteBytes(byte[] bytes, int offset, byte[] value);
    // 0x060006DB  slot 65535  RVA 0x02A16724
    public static byte[] ReadBytes(byte[] bytes, int offset, int count);
    // 0x060006DC  slot 65535  RVA 0x02A167AC
    public static int WriteSByte(byte[] bytes, int offset, sbyte value);
    // 0x060006DD  slot 65535  RVA 0x02A16858
    public static sbyte ReadSByte(byte[] bytes, int offset);
    // 0x060006DE  slot 65535  RVA 0x02A16894
    public static int WriteSingle(byte[] bytes, int offset, float value);
    // 0x060006DF  slot 65535  RVA 0x02A169E0
    public static float ReadSingle(byte[] bytes, int offset);
    // 0x060006E0  slot 65535  RVA 0x02A16A8C
    public static int WriteDouble(byte[] bytes, int offset, double value);
    // 0x060006E1  slot 65535  RVA 0x02A16C68
    public static double ReadDouble(byte[] bytes, int offset);
    // 0x060006E2  slot 65535  RVA 0x02A16D70
    public static int WriteInt16(byte[] bytes, int offset, short value);
    // 0x060006E3  slot 65535  RVA 0x02A16E10
    public static short ReadInt16(byte[] bytes, int offset);
    // 0x060006E4  slot 65535  RVA 0x02A16E34
    public static int WriteInt32(byte[] bytes, int offset, int value);
    // 0x060006E5  slot 65535  RVA 0x02A16ED4
    public static void WriteInt32Unsafe(byte[] bytes, int offset, int value);
    // 0x060006E6  slot 65535  RVA 0x02A16EF8
    public static int ReadInt32(byte[] bytes, int offset);
    // 0x060006E7  slot 65535  RVA 0x02A16F1C
    public static int WriteInt64(byte[] bytes, int offset, long value);
    // 0x060006E8  slot 65535  RVA 0x02A16FBC
    public static long ReadInt64(byte[] bytes, int offset);
    // 0x060006E9  slot 65535  RVA 0x02A16FE0
    public static int WriteUInt16(byte[] bytes, int offset, ushort value);
    // 0x060006EA  slot 65535  RVA 0x02A17080
    public static ushort ReadUInt16(byte[] bytes, int offset);
    // 0x060006EB  slot 65535  RVA 0x02A170A4
    public static int WriteUInt32(byte[] bytes, int offset, uint value);
    // 0x060006EC  slot 65535  RVA 0x02A17144
    public static uint ReadUInt32(byte[] bytes, int offset);
    // 0x060006ED  slot 65535  RVA 0x02A17168
    public static int WriteUInt64(byte[] bytes, int offset, ulong value);
    // 0x060006EE  slot 65535  RVA 0x02A17208
    public static ulong ReadUInt64(byte[] bytes, int offset);
    // 0x060006EF  slot 65535  RVA 0x02A1722C
    public static int WriteChar(byte[] bytes, int offset, char value);
    // 0x060006F0  slot 65535  RVA 0x02A172AC
    public static char ReadChar(byte[] bytes, int offset);
    // 0x060006F1  slot 65535  RVA 0x02A17334
    public static int WriteString(byte[] bytes, int offset, string value);
    // 0x060006F2  slot 65535  RVA 0x02A17448
    public static string ReadString(byte[] bytes, int offset, int count);
    // 0x060006F3  slot 65535  RVA 0x02A174E0
    public static int WriteDecimal(byte[] bytes, int offset, System.Decimal value);
    // 0x060006F4  slot 65535  RVA 0x02A17590
    public static System.Decimal ReadDecimal(byte[] bytes, int offset);
    // 0x060006F5  slot 65535  RVA 0x02A175B8
    public static int WriteGuid(byte[] bytes, int offset, System.Guid value);
    // 0x060006F6  slot 65535  RVA 0x02A17668
    public static System.Guid ReadGuid(byte[] bytes, int offset);
    // 0x060006F7  slot 65535  RVA 0x02A17690
    public static int WriteTimeSpan(byte[] bytes, int offset, System.TimeSpan timeSpan);
    // 0x060006F8  slot 65535  RVA 0x02A17788
    public static System.TimeSpan ReadTimeSpan(byte[] bytes, int offset);
    // 0x060006F9  slot 65535  RVA 0x02A179F0
    public static int WriteDateTime(byte[] bytes, int offset, System.DateTime dateTime);
    // 0x060006FA  slot 65535  RVA 0x02A17B04
    public static System.DateTime ReadDateTime(byte[] bytes, int offset);
  }
}

namespace ZeroFormatter.Internal
{
  // token 0x0200012B
  internal sealed interface HashHelpers
  {
    // 0x040002F4
    int[] primes;
    // 0x040002F5
    int MaxPrimeArrayLength;
    // 0x060006FE  slot 65535  RVA 0x02A1D014
    public static int GetPrime(int min);
    // 0x060006FF  slot 65535  RVA 0x02A1D140
    public static int GetMinPrime();
    // 0x06000700  slot 65535  RVA 0x02A1D1C4
    public static int ExpandPrime(int oldSize);
    // 0x06000701  slot 65535  RVA 0x02A1D254
    private static void .cctor();
  }
}

namespace ZeroFormatter.Internal
{
  // token 0x0200012C
  internal class PseudoTypeInfo
  {
    // 0x040002F6
    System.Type type;
    // 0x06000702  slot 65535  RVA 0x02A24464
    public void .ctor(System.Type type);
    // 0x06000703  slot 65535  RVA 0x02A24490
    public System.Type[] GetInterfaces();
    // 0x06000704  slot 65535  RVA 0x02A244B4
    public System.Type[] GetGenericArguments();
    // 0x06000705  slot 65535  RVA 0x02A244D8
    public bool get_IsEnum();
    // 0x06000706  slot 65535  RVA 0x02A244FC
    public bool get_IsGenericType();
    // 0x06000707  slot 65535  RVA 0x02A24520
    public bool get_IsValueType();
    // 0x06000708  slot 65535  RVA 0x02A2453C
    public bool IsNullable();
    // 0x17000165
    public T IsEnum { get; set; }
    // 0x17000166
    public T IsGenericType { get; set; }
    // 0x17000167
    public T IsValueType { get; set; }
  }
}

namespace ZeroFormatter.Internal
{
  // token 0x0200012D
  internal sealed interface TypeInfoExtensions
  {
    // 0x06000709  slot 65535  RVA 0x02A2878C
    internal static ZeroFormatter.Internal.PseudoTypeInfo GetTypeInfo(System.Type type);
  }
}

namespace ZeroFormatter.Internal
{
  // token 0x0200012E
  internal sealed interface SR
  {
    // 0x040002F7
    string InvalidOperation_EnumFailedVersion;
    // 0x040002F8
    string InvalidOperation_EnumOpCantHappen;
    // 0x040002F9
    string ArgumentOutOfRange_Index;
    // 0x040002FA
    string Argument_InvalidArrayType;
    // 0x040002FB
    string NotSupported_ValueCollectionSet;
    // 0x040002FC
    string Arg_RankMultiDimNotSupported;
    // 0x040002FD
    string Arg_ArrayPlusOffTooSmall;
    // 0x040002FE
    string Arg_NonZeroLowerBound;
    // 0x040002FF
    string NotSupported_KeyCollectionSet;
    // 0x04000300
    string Arg_WrongType;
    // 0x04000301
    string ArgumentOutOfRange_NeedNonNegNum;
    // 0x04000302
    string Arg_HTCapacityOverflow;
    // 0x04000303
    string Argument_AddingDuplicate;
    // 0x0600070A  slot 65535  RVA 0x02A27698
    public static string Format(string f, object[] args);
  }
}

namespace ZeroFormatter.Internal
{
  // token 0x0200012F
  internal sealed interface StringEncoding
  {
    // 0x04000304
    System.Text.Encoding UTF8;
    // 0x0600070B  slot 65535  RVA 0x02A285B8
    private static void .cctor();
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000130
  internal class DateTimeOffsetFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, System.DateTimeOffset>
  {
    // 0x0600070C  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x0600070D  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x0600070E  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, System.DateTimeOffset value);
    // 0x0600070F  slot 8  no body
    public virtual System.DateTimeOffset Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x06000710  slot 65535  no body
    public void .ctor();
    // 0x17000168
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000131
  internal class NullableDateTimeOffsetFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, System.Nullable<System.DateTimeOffset>>
  {
    // 0x06000711  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x06000712  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000713  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, System.Nullable<System.DateTimeOffset> value);
    // 0x06000714  slot 8  no body
    public virtual System.Nullable<System.DateTimeOffset> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x06000715  slot 65535  no body
    public void .ctor();
    // 0x17000169
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000132
  internal class Int16ArrayFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, short[]>
  {
    // 0x06000716  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x06000717  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000718  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, short[] value);
    // 0x06000719  slot 8  no body
    public virtual short[] Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x0600071A  slot 65535  no body
    public void .ctor();
    // 0x1700016A
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000133
  internal class Int32ArrayFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, int[]>
  {
    // 0x0600071B  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x0600071C  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x0600071D  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, int[] value);
    // 0x0600071E  slot 8  no body
    public virtual int[] Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x0600071F  slot 65535  no body
    public void .ctor();
    // 0x1700016B
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000134
  internal class Int64ArrayFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, long[]>
  {
    // 0x06000720  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x06000721  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000722  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, long[] value);
    // 0x06000723  slot 8  no body
    public virtual long[] Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x06000724  slot 65535  no body
    public void .ctor();
    // 0x1700016C
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000135
  internal class UInt16ArrayFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, ushort[]>
  {
    // 0x06000725  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x06000726  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000727  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, ushort[] value);
    // 0x06000728  slot 8  no body
    public virtual ushort[] Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x06000729  slot 65535  no body
    public void .ctor();
    // 0x1700016D
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000136
  internal class UInt32ArrayFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, uint[]>
  {
    // 0x0600072A  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x0600072B  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x0600072C  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, uint[] value);
    // 0x0600072D  slot 8  no body
    public virtual uint[] Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x0600072E  slot 65535  no body
    public void .ctor();
    // 0x1700016E
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000137
  internal class UInt64ArrayFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, ulong[]>
  {
    // 0x0600072F  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x06000730  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000731  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, ulong[] value);
    // 0x06000732  slot 8  no body
    public virtual ulong[] Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x06000733  slot 65535  no body
    public void .ctor();
    // 0x1700016F
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000138
  internal class SingleArrayFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, float[]>
  {
    // 0x06000734  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x06000735  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000736  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, float[] value);
    // 0x06000737  slot 8  no body
    public virtual float[] Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x06000738  slot 65535  no body
    public void .ctor();
    // 0x17000170
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000139
  internal class DoubleArrayFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, double[]>
  {
    // 0x06000739  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x0600073A  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x0600073B  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, double[] value);
    // 0x0600073C  slot 8  no body
    public virtual double[] Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x0600073D  slot 65535  no body
    public void .ctor();
    // 0x17000171
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x0200013A
  internal class BooleanArrayFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, bool[]>
  {
    // 0x0600073E  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x0600073F  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000740  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, bool[] value);
    // 0x06000741  slot 8  no body
    public virtual bool[] Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x06000742  slot 65535  no body
    public void .ctor();
    // 0x17000172
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x0200013B
  internal class ByteArrayFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, byte[]>
  {
    // 0x06000743  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x06000744  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000745  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, byte[] value);
    // 0x06000746  slot 8  no body
    public virtual byte[] Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x06000747  slot 65535  no body
    public void .ctor();
    // 0x17000173
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x0200013C
  internal class SByteArrayFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, sbyte[]>
  {
    // 0x06000748  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x06000749  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x0600074A  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, sbyte[] value);
    // 0x0600074B  slot 8  no body
    public virtual sbyte[] Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x0600074C  slot 65535  no body
    public void .ctor();
    // 0x17000174
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x0200013D
  internal class CharArrayFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, char[]>
  {
    // 0x0600074D  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x0600074E  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x0600074F  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, char[] value);
    // 0x06000750  slot 8  no body
    public virtual char[] Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x06000751  slot 65535  no body
    public void .ctor();
    // 0x17000175
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x0200013E
  internal class ArrayFormatter`2 : ZeroFormatter.Formatters.Formatter<TTypeResolver, T[]>
  {
    // 0x04000305
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T> formatter;
    // 0x04000306
    System.Nullable<int> formatterLength;
    // 0x06000752  slot 65535  no body
    public void .ctor();
    // 0x06000753  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x06000754  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000755  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, T[] value);
    // 0x06000756  slot 8  no body
    public virtual T[] Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x17000176
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x0200013F
  internal class CollectionFormatter`3 : ZeroFormatter.Formatters.Formatter<TTypeResolver, TCollection>
  {
    // 0x04000307
    ZeroFormatter.Formatters.Formatter<TTypeResolver, TElement> formatter;
    // 0x04000308
    System.Nullable<int> formatterLength;
    // 0x04000309
    bool isList;
    // 0x06000757  slot 65535  no body
    public void .ctor();
    // 0x06000758  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x06000759  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x0600075A  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, TCollection value);
    // 0x0600075B  slot 8  no body
    public virtual TCollection Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x17000177
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000140
  internal class ReadOnlyCollectionFormatter`2 : ZeroFormatter.Formatters.Formatter<TTypeResolver, System.Collections.ObjectModel.ReadOnlyCollection<T>>
  {
    // 0x0400030A
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T> formatter;
    // 0x0400030B
    System.Nullable<int> formatterLength;
    // 0x0600075C  slot 65535  no body
    public void .ctor();
    // 0x0600075D  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x0600075E  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, System.Collections.ObjectModel.ReadOnlyCollection<T> value);
    // 0x0600075F  slot 8  no body
    public virtual System.Collections.ObjectModel.ReadOnlyCollection<T> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000141
  internal class DictionaryFormatter`3 : ZeroFormatter.Formatters.Formatter<TTypeResolver, System.Collections.Generic.Dictionary<TKey, TValue>>
  {
    // 0x0400030C
    ZeroFormatter.Formatters.Formatter<TTypeResolver, System.Collections.Generic.KeyValuePair<TKey, TValue>> formatter;
    // 0x06000760  slot 65535  no body
    public void .ctor();
    // 0x06000761  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x06000762  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000763  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, System.Collections.Generic.Dictionary<TKey, TValue> value);
    // 0x06000764  slot 8  no body
    public virtual System.Collections.Generic.Dictionary<TKey, TValue> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x17000178
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000142
  internal class InterfaceDictionaryFormatter`3 : ZeroFormatter.Formatters.Formatter<TTypeResolver, System.Collections.Generic.IDictionary<TKey, TValue>>
  {
    // 0x0400030D
    ZeroFormatter.Formatters.Formatter<TTypeResolver, System.Collections.Generic.KeyValuePair<TKey, TValue>> formatter;
    // 0x06000765  slot 65535  no body
    public void .ctor();
    // 0x06000766  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x06000767  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000768  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, System.Collections.Generic.IDictionary<TKey, TValue> value);
    // 0x06000769  slot 8  no body
    public virtual System.Collections.Generic.IDictionary<TKey, TValue> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x17000179
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000143
  internal class InterfaceCollectionFormatter`2 : ZeroFormatter.Formatters.Formatter<TTypeResolver, System.Collections.Generic.ICollection<T>>
  {
    // 0x0400030E
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T> formatter;
    // 0x0400030F
    System.Nullable<int> formatterLength;
    // 0x0600076A  slot 65535  no body
    public void .ctor();
    // 0x0600076B  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x0600076C  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, System.Collections.Generic.ICollection<T> value);
    // 0x0600076D  slot 8  no body
    public virtual System.Collections.Generic.ICollection<T> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000144
  internal class InterfaceEnumerableFormatter`2 : ZeroFormatter.Formatters.Formatter<TTypeResolver, System.Collections.Generic.IEnumerable<T>>
  {
    // 0x04000310
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T> formatter;
    // 0x0600076E  slot 65535  no body
    public void .ctor();
    // 0x0600076F  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000770  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, System.Collections.Generic.IEnumerable<T> value);
    // 0x06000771  slot 8  no body
    public virtual System.Collections.Generic.IEnumerable<T> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
  }
}

  // token 0x02000147
  private sealed class <GetEnumerator>d__7
  {
    // 0x0400031A
    int <>1__state;
    // 0x0400031B
    ZeroFormatter.KeyTuple<TKey, TElement> <>2__current;
    // 0x0400031C
    DeserializeSequence<TTypeResolver, TKey, TElement> <>4__this;
    // 0x0400031D
    byte[] <bytes>5__1;
    // 0x0400031E
    TKey <key>5__2;
    // 0x0400031F
    int <j>5__3;
    // 0x04000320
    int <valuesLength>5__4;
    // 0x04000321
    int <i>5__5;
    // 0x06000779  slot 65535  no body
    public void .ctor(int <>1__state);
    // 0x0600077A  slot 5  no body
    private virtual sealed void System.IDisposable.Dispose();
    // 0x0600077B  slot 6  no body
    private virtual sealed bool MoveNext();
    // 0x0600077C  slot 4  no body
    private virtual sealed ZeroFormatter.KeyTuple<TKey, TElement> System.Collections.Generic.IEnumerator<ZeroFormatter.KeyTuple<TKey,TElement>>.get_Current();
    // 0x0600077D  slot 8  no body
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x0600077E  slot 7  no body
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x1700017A
    public T System.Collections.Generic.IEnumerator<ZeroFormatter.KeyTuple<TKey,TElement>>.Current { get; set; }
    // 0x1700017B
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x02000146
  private class DeserializeSequence
  {
    // 0x04000314
    int offset;
    // 0x04000315
    byte[] refBytes;
    // 0x04000316
    ZeroFormatter.DirtyTracker tracker;
    // 0x04000317
    int length;
    // 0x04000318
    ZeroFormatter.Formatters.Formatter<TTypeResolver, TKey> keyFormatter;
    // 0x04000319
    ZeroFormatter.Formatters.Formatter<TTypeResolver, TElement> valueFormatter;
    // 0x06000776  slot 65535  no body
    public void .ctor(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int length, ZeroFormatter.Formatters.Formatter<TTypeResolver, TKey> keyFormatter, ZeroFormatter.Formatters.Formatter<TTypeResolver, TElement> valueFormatter);
    // 0x06000777  slot 4  no body
    public virtual sealed System.Collections.Generic.IEnumerator<ZeroFormatter.KeyTuple<TKey, TElement>> GetEnumerator();
    // 0x06000778  slot 5  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
  }

  // token 0x02000148
  private sealed class <>c
  {
    // 0x04000322
    <TTypeResolver, TKey, TElement> <>9;
    // 0x04000323
    System.Func<ZeroFormatter.KeyTuple<TKey, TElement>, TKey> <>9__6_0;
    // 0x04000324
    System.Func<ZeroFormatter.KeyTuple<TKey, TElement>, TElement> <>9__6_1;
    // 0x0600077F  slot 65535  no body
    private static void .cctor();
    // 0x06000780  slot 65535  no body
    public void .ctor();
    // 0x06000781  slot 65535  no body
    internal TKey <Deserialize>b__6_0(ZeroFormatter.KeyTuple<TKey, TElement> x);
    // 0x06000782  slot 65535  no body
    internal TElement <Deserialize>b__6_1(ZeroFormatter.KeyTuple<TKey, TElement> x);
  }

namespace ZeroFormatter.Formatters
{
  // token 0x02000145
  internal class LookupFormatter`3 : ZeroFormatter.Formatters.Formatter<TTypeResolver, System.Linq.ILookup<TKey, TElement>>
  {
    // 0x04000311
    ZeroFormatter.Formatters.Formatter<TTypeResolver, TKey> keyFormatter;
    // 0x04000312
    ZeroFormatter.Formatters.Formatter<TTypeResolver, TElement> valueFormatter;
    // 0x04000313
    ZeroFormatter.Formatters.Formatter<TTypeResolver, System.Collections.Generic.IEnumerable<TElement>> valuesFormatter;
    // 0x06000772  slot 65535  no body
    public void .ctor();
    // 0x06000773  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000774  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, System.Linq.ILookup<TKey, TElement> value);
    // 0x06000775  slot 8  no body
    public virtual System.Linq.ILookup<TKey, TElement> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000149
  internal class KeyTupleFormatter`2 : ZeroFormatter.Formatters.Formatter<TTypeResolver, ZeroFormatter.KeyTuple<T1>>
  {
    // 0x04000325
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T1> formatter1;
    // 0x06000783  slot 65535  no body
    public void .ctor();
    // 0x06000784  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x06000785  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000786  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, ZeroFormatter.KeyTuple<T1> value);
    // 0x06000787  slot 8  no body
    public virtual ZeroFormatter.KeyTuple<T1> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x1700017C
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x0200014A
  internal class NullableKeyTupleFormatter`2 : ZeroFormatter.Formatters.Formatter<TTypeResolver, System.Nullable<ZeroFormatter.KeyTuple<T1>>>
  {
    // 0x04000326
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T1> formatter1;
    // 0x06000788  slot 65535  no body
    public void .ctor();
    // 0x06000789  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x0600078A  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x0600078B  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, System.Nullable<ZeroFormatter.KeyTuple<T1>> value);
    // 0x0600078C  slot 8  no body
    public virtual System.Nullable<ZeroFormatter.KeyTuple<T1>> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x1700017D
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x0200014B
  internal class KeyTupleFormatter`3 : ZeroFormatter.Formatters.Formatter<TTypeResolver, ZeroFormatter.KeyTuple<T1, T2>>
  {
    // 0x04000327
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T1> formatter1;
    // 0x04000328
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T2> formatter2;
    // 0x0600078D  slot 65535  no body
    public void .ctor();
    // 0x0600078E  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x0600078F  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000790  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, ZeroFormatter.KeyTuple<T1, T2> value);
    // 0x06000791  slot 8  no body
    public virtual ZeroFormatter.KeyTuple<T1, T2> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x1700017E
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x0200014C
  internal class NullableKeyTupleFormatter`3 : ZeroFormatter.Formatters.Formatter<TTypeResolver, System.Nullable<ZeroFormatter.KeyTuple<T1, T2>>>
  {
    // 0x04000329
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T1> formatter1;
    // 0x0400032A
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T2> formatter2;
    // 0x06000792  slot 65535  no body
    public void .ctor();
    // 0x06000793  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x06000794  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000795  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, System.Nullable<ZeroFormatter.KeyTuple<T1, T2>> value);
    // 0x06000796  slot 8  no body
    public virtual System.Nullable<ZeroFormatter.KeyTuple<T1, T2>> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x1700017F
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x0200014D
  internal class KeyTupleFormatter`4 : ZeroFormatter.Formatters.Formatter<TTypeResolver, ZeroFormatter.KeyTuple<T1, T2, T3>>
  {
    // 0x0400032B
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T1> formatter1;
    // 0x0400032C
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T2> formatter2;
    // 0x0400032D
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T3> formatter3;
    // 0x06000797  slot 65535  no body
    public void .ctor();
    // 0x06000798  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x06000799  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x0600079A  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, ZeroFormatter.KeyTuple<T1, T2, T3> value);
    // 0x0600079B  slot 8  no body
    public virtual ZeroFormatter.KeyTuple<T1, T2, T3> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x17000180
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x0200014E
  internal class NullableKeyTupleFormatter`4 : ZeroFormatter.Formatters.Formatter<TTypeResolver, System.Nullable<ZeroFormatter.KeyTuple<T1, T2, T3>>>
  {
    // 0x0400032E
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T1> formatter1;
    // 0x0400032F
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T2> formatter2;
    // 0x04000330
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T3> formatter3;
    // 0x0600079C  slot 65535  no body
    public void .ctor();
    // 0x0600079D  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x0600079E  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x0600079F  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, System.Nullable<ZeroFormatter.KeyTuple<T1, T2, T3>> value);
    // 0x060007A0  slot 8  no body
    public virtual System.Nullable<ZeroFormatter.KeyTuple<T1, T2, T3>> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x17000181
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x0200014F
  internal class KeyTupleFormatter`5 : ZeroFormatter.Formatters.Formatter<TTypeResolver, ZeroFormatter.KeyTuple<T1, T2, T3, T4>>
  {
    // 0x04000331
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T1> formatter1;
    // 0x04000332
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T2> formatter2;
    // 0x04000333
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T3> formatter3;
    // 0x04000334
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T4> formatter4;
    // 0x060007A1  slot 65535  no body
    public void .ctor();
    // 0x060007A2  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x060007A3  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060007A4  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, ZeroFormatter.KeyTuple<T1, T2, T3, T4> value);
    // 0x060007A5  slot 8  no body
    public virtual ZeroFormatter.KeyTuple<T1, T2, T3, T4> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x17000182
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000150
  internal class NullableKeyTupleFormatter`5 : ZeroFormatter.Formatters.Formatter<TTypeResolver, System.Nullable<ZeroFormatter.KeyTuple<T1, T2, T3, T4>>>
  {
    // 0x04000335
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T1> formatter1;
    // 0x04000336
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T2> formatter2;
    // 0x04000337
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T3> formatter3;
    // 0x04000338
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T4> formatter4;
    // 0x060007A6  slot 65535  no body
    public void .ctor();
    // 0x060007A7  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x060007A8  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060007A9  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, System.Nullable<ZeroFormatter.KeyTuple<T1, T2, T3, T4>> value);
    // 0x060007AA  slot 8  no body
    public virtual System.Nullable<ZeroFormatter.KeyTuple<T1, T2, T3, T4>> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x17000183
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000151
  internal class KeyTupleFormatter`6 : ZeroFormatter.Formatters.Formatter<TTypeResolver, ZeroFormatter.KeyTuple<T1, T2, T3, T4, T5>>
  {
    // 0x04000339
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T1> formatter1;
    // 0x0400033A
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T2> formatter2;
    // 0x0400033B
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T3> formatter3;
    // 0x0400033C
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T4> formatter4;
    // 0x0400033D
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T5> formatter5;
    // 0x060007AB  slot 65535  no body
    public void .ctor();
    // 0x060007AC  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x060007AD  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060007AE  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, ZeroFormatter.KeyTuple<T1, T2, T3, T4, T5> value);
    // 0x060007AF  slot 8  no body
    public virtual ZeroFormatter.KeyTuple<T1, T2, T3, T4, T5> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x17000184
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000152
  internal class NullableKeyTupleFormatter`6 : ZeroFormatter.Formatters.Formatter<TTypeResolver, System.Nullable<ZeroFormatter.KeyTuple<T1, T2, T3, T4, T5>>>
  {
    // 0x0400033E
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T1> formatter1;
    // 0x0400033F
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T2> formatter2;
    // 0x04000340
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T3> formatter3;
    // 0x04000341
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T4> formatter4;
    // 0x04000342
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T5> formatter5;
    // 0x060007B0  slot 65535  no body
    public void .ctor();
    // 0x060007B1  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x060007B2  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060007B3  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, System.Nullable<ZeroFormatter.KeyTuple<T1, T2, T3, T4, T5>> value);
    // 0x060007B4  slot 8  no body
    public virtual System.Nullable<ZeroFormatter.KeyTuple<T1, T2, T3, T4, T5>> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x17000185
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000153
  internal class KeyTupleFormatter`7 : ZeroFormatter.Formatters.Formatter<TTypeResolver, ZeroFormatter.KeyTuple<T1, T2, T3, T4, T5, T6>>
  {
    // 0x04000343
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T1> formatter1;
    // 0x04000344
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T2> formatter2;
    // 0x04000345
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T3> formatter3;
    // 0x04000346
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T4> formatter4;
    // 0x04000347
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T5> formatter5;
    // 0x04000348
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T6> formatter6;
    // 0x060007B5  slot 65535  no body
    public void .ctor();
    // 0x060007B6  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x060007B7  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060007B8  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, ZeroFormatter.KeyTuple<T1, T2, T3, T4, T5, T6> value);
    // 0x060007B9  slot 8  no body
    public virtual ZeroFormatter.KeyTuple<T1, T2, T3, T4, T5, T6> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x17000186
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000154
  internal class NullableKeyTupleFormatter`7 : ZeroFormatter.Formatters.Formatter<TTypeResolver, System.Nullable<ZeroFormatter.KeyTuple<T1, T2, T3, T4, T5, T6>>>
  {
    // 0x04000349
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T1> formatter1;
    // 0x0400034A
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T2> formatter2;
    // 0x0400034B
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T3> formatter3;
    // 0x0400034C
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T4> formatter4;
    // 0x0400034D
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T5> formatter5;
    // 0x0400034E
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T6> formatter6;
    // 0x060007BA  slot 65535  no body
    public void .ctor();
    // 0x060007BB  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x060007BC  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060007BD  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, System.Nullable<ZeroFormatter.KeyTuple<T1, T2, T3, T4, T5, T6>> value);
    // 0x060007BE  slot 8  no body
    public virtual System.Nullable<ZeroFormatter.KeyTuple<T1, T2, T3, T4, T5, T6>> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x17000187
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000155
  internal class KeyTupleFormatter`8 : ZeroFormatter.Formatters.Formatter<TTypeResolver, ZeroFormatter.KeyTuple<T1, T2, T3, T4, T5, T6, T7>>
  {
    // 0x0400034F
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T1> formatter1;
    // 0x04000350
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T2> formatter2;
    // 0x04000351
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T3> formatter3;
    // 0x04000352
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T4> formatter4;
    // 0x04000353
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T5> formatter5;
    // 0x04000354
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T6> formatter6;
    // 0x04000355
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T7> formatter7;
    // 0x060007BF  slot 65535  no body
    public void .ctor();
    // 0x060007C0  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x060007C1  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060007C2  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, ZeroFormatter.KeyTuple<T1, T2, T3, T4, T5, T6, T7> value);
    // 0x060007C3  slot 8  no body
    public virtual ZeroFormatter.KeyTuple<T1, T2, T3, T4, T5, T6, T7> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x17000188
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000156
  internal class NullableKeyTupleFormatter`8 : ZeroFormatter.Formatters.Formatter<TTypeResolver, System.Nullable<ZeroFormatter.KeyTuple<T1, T2, T3, T4, T5, T6, T7>>>
  {
    // 0x04000356
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T1> formatter1;
    // 0x04000357
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T2> formatter2;
    // 0x04000358
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T3> formatter3;
    // 0x04000359
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T4> formatter4;
    // 0x0400035A
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T5> formatter5;
    // 0x0400035B
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T6> formatter6;
    // 0x0400035C
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T7> formatter7;
    // 0x060007C4  slot 65535  no body
    public void .ctor();
    // 0x060007C5  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x060007C6  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060007C7  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, System.Nullable<ZeroFormatter.KeyTuple<T1, T2, T3, T4, T5, T6, T7>> value);
    // 0x060007C8  slot 8  no body
    public virtual System.Nullable<ZeroFormatter.KeyTuple<T1, T2, T3, T4, T5, T6, T7>> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x17000189
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000157
  internal class KeyTupleFormatter`9 : ZeroFormatter.Formatters.Formatter<TTypeResolver, ZeroFormatter.KeyTuple<T1, T2, T3, T4, T5, T6, T7, TRest>>
  {
    // 0x0400035D
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T1> formatter1;
    // 0x0400035E
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T2> formatter2;
    // 0x0400035F
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T3> formatter3;
    // 0x04000360
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T4> formatter4;
    // 0x04000361
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T5> formatter5;
    // 0x04000362
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T6> formatter6;
    // 0x04000363
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T7> formatter7;
    // 0x04000364
    ZeroFormatter.Formatters.Formatter<TTypeResolver, TRest> formatter8;
    // 0x060007C9  slot 65535  no body
    public void .ctor();
    // 0x060007CA  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x060007CB  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060007CC  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, ZeroFormatter.KeyTuple<T1, T2, T3, T4, T5, T6, T7, TRest> value);
    // 0x060007CD  slot 8  no body
    public virtual ZeroFormatter.KeyTuple<T1, T2, T3, T4, T5, T6, T7, TRest> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x1700018A
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000158
  internal class NullableKeyTupleFormatter`9 : ZeroFormatter.Formatters.Formatter<TTypeResolver, System.Nullable<ZeroFormatter.KeyTuple<T1, T2, T3, T4, T5, T6, T7, TRest>>>
  {
    // 0x04000365
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T1> formatter1;
    // 0x04000366
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T2> formatter2;
    // 0x04000367
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T3> formatter3;
    // 0x04000368
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T4> formatter4;
    // 0x04000369
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T5> formatter5;
    // 0x0400036A
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T6> formatter6;
    // 0x0400036B
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T7> formatter7;
    // 0x0400036C
    ZeroFormatter.Formatters.Formatter<TTypeResolver, TRest> formatter8;
    // 0x060007CE  slot 65535  no body
    public void .ctor();
    // 0x060007CF  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x060007D0  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060007D1  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, System.Nullable<ZeroFormatter.KeyTuple<T1, T2, T3, T4, T5, T6, T7, TRest>> value);
    // 0x060007D2  slot 8  no body
    public virtual System.Nullable<ZeroFormatter.KeyTuple<T1, T2, T3, T4, T5, T6, T7, TRest>> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x1700018B
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000159
  internal class KeyValuePairFormatter`3 : ZeroFormatter.Formatters.Formatter<TTypeResolver, System.Collections.Generic.KeyValuePair<TKey, TValue>>
  {
    // 0x060007D3  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060007D4  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, System.Collections.Generic.KeyValuePair<TKey, TValue> value);
    // 0x060007D5  slot 8  no body
    public virtual System.Collections.Generic.KeyValuePair<TKey, TValue> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x060007D6  slot 65535  no body
    public void .ctor();
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x0200015A
  internal class LazyLookupFormatter`3 : ZeroFormatter.Formatters.Formatter<TTypeResolver, ZeroFormatter.ILazyLookup<TKey, TValue>>
  {
    // 0x060007D7  slot 65535  no body
    public void .ctor();
    // 0x060007D8  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060007D9  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, ZeroFormatter.ILazyLookup<TKey, TValue> value);
    // 0x060007DA  slot 8  no body
    public virtual ZeroFormatter.ILazyLookup<TKey, TValue> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x0200015B
  internal class GroupingSegmentFormatter`3 : ZeroFormatter.Formatters.Formatter<TTypeResolver, ZeroFormatter.Segments.GroupingSegment<TTypeResolver, TKey, TValue>>
  {
    // 0x060007DB  slot 65535  no body
    public void .ctor();
    // 0x060007DC  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060007DD  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, ZeroFormatter.Segments.GroupingSegment<TTypeResolver, TKey, TValue> value);
    // 0x060007DE  slot 8  no body
    public virtual ZeroFormatter.Segments.GroupingSegment<TTypeResolver, TKey, TValue> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x0200015C
  internal interface IFormatter
  {
    // 0x060007DF  slot 0  no body
    public virtual System.Nullable<int> GetLength();
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x0200015D
  internal interface ITypeResolver
  {
    // 0x060007E0  slot 0  no body
    public virtual bool get_IsUseBuiltinSerializer();
    // 0x060007E1  slot 1  no body
    public virtual object ResolveFormatter(System.Type type);
    // 0x1700018C
    public T IsUseBuiltinSerializer { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x0200015E
  internal class DynamicUnionResolver
  {
    // 0x0400036D
    bool isStartRegister;
    // 0x0400036E
    System.Type unionKeyType;
    // 0x0400036F
    System.Collections.Generic.List<ZeroFormatter.KeyTuple<object, System.Type>> subTypes;
    // 0x04000370
    System.Type fallbackType;
    // 0x060007E2  slot 65535  RVA 0x02A189F0
    public void RegisterUnionKeyType(System.Type keyType);
    // 0x060007E3  slot 65535  RVA 0x02A18A00
    public void RegisterSubType(object key, System.Type subType);
    // 0x060007E4  slot 65535  RVA 0x02A18AA4
    public void RegisterFallbackType(System.Type type);
    // 0x060007E5  slot 65535  RVA 0x02A18AB4
    public void .ctor();
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x0200015F
  internal class DefaultResolver
  {
    // 0x060007E6  slot 4  RVA 0x02A180E4
    public virtual sealed bool get_IsUseBuiltinSerializer();
    // 0x060007E7  slot 5  RVA 0x02A180EC
    public virtual sealed object ResolveFormatter(System.Type type);
    // 0x060007E8  slot 65535  RVA 0x02A182DC
    public void .ctor();
    // 0x1700018D
    public T IsUseBuiltinSerializer { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000160
  internal sealed interface ResolverCache`1
  {
    // 0x04000371
    T Default;
    // 0x060007E9  slot 65535  no body
    private static void .cctor();
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000161
  internal interface Formatter`2
  {
    // 0x04000372
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T> defaultFormatter;
    // 0x060007EA  slot 65535  no body
    public static ZeroFormatter.Formatters.Formatter<TTypeResolver, T> get_Default();
    // 0x060007EB  slot 65535  no body
    private static void set_Default(ZeroFormatter.Formatters.Formatter<TTypeResolver, T> value);
    // 0x060007EC  slot 65535  no body
    private static void .cctor();
    // 0x060007ED  slot 65535  no body
    public void .ctor();
    // 0x060007EE  slot 65535  no body
    public static void Register(ZeroFormatter.Formatters.Formatter<TTypeResolver, T> formatter);
    // 0x060007EF  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x060007F0  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060007F1  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, T value);
    // 0x060007F2  slot 8  no body
    public virtual T Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x1700018E
    public T Default { get; set; }
    // 0x1700018F
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000162
  internal sealed interface Formatter
  {
    // 0x04000373
    System.Collections.Generic.List<System.Func<System.Type, object>> formatterResolver;
    // 0x04000374
    System.Collections.Generic.List<System.Action<System.Type, ZeroFormatter.Formatters.DynamicUnionResolver>> unionResolver;
    // 0x060007F3  slot 65535  RVA 0x02A18B2C
    public static void AppendFormatterResolver(System.Func<System.Type, object> formatterResolver);
    // 0x060007F4  slot 65535  RVA 0x02A18BB8
    public static void AppendDynamicUnionResolver(System.Action<System.Type, ZeroFormatter.Formatters.DynamicUnionResolver> unionResolver);
    // 0x060007F5  slot 65535  RVA 0x02A1814C
    internal static object ResolveFormatter(System.Type t);
    // 0x060007F6  slot 65535  no body
    internal static object GetBuiltinFormatter(System.Type t, TTypeResolver resolver);
    // 0x060007F7  slot 65535  no body
    public static void RegisterLookup();
    // 0x060007F8  slot 65535  no body
    public static void RegisterLazyLookup();
    // 0x060007F9  slot 65535  no body
    public static void RegisterDictionary();
    // 0x060007FA  slot 65535  no body
    public static void RegisterLazyDictionary();
    // 0x060007FB  slot 65535  no body
    public static void RegisterArray();
    // 0x060007FC  slot 65535  no body
    public static void RegisterCollection();
    // 0x060007FD  slot 65535  no body
    public static void RegisterInterfaceCollection();
    // 0x060007FE  slot 65535  no body
    public static void RegisterEnumerable();
    // 0x060007FF  slot 65535  no body
    public static void RegisterReadOnlyCollection();
    // 0x06000800  slot 65535  no body
    public static void RegisterList();
    // 0x06000801  slot 65535  no body
    public static void RegisterKeyValuePair();
    // 0x06000802  slot 65535  no body
    public static void RegisterKeyTuple();
    // 0x06000803  slot 65535  no body
    public static void RegisterKeyTuple();
    // 0x06000804  slot 65535  no body
    public static void RegisterKeyTuple();
    // 0x06000805  slot 65535  no body
    public static void RegisterKeyTuple();
    // 0x06000806  slot 65535  no body
    public static void RegisterKeyTuple();
    // 0x06000807  slot 65535  no body
    public static void RegisterKeyTuple();
    // 0x06000808  slot 65535  no body
    public static void RegisterKeyTuple();
    // 0x06000809  slot 65535  no body
    public static void RegisterKeyTuple();
    // 0x0600080A  slot 65535  RVA 0x02A18C44
    private static void .cctor();
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000163
  internal interface IErrorFormatter
  {
    // 0x0600080B  slot 0  no body
    public virtual System.InvalidOperationException GetException();
  }
}

  // token 0x02000165
  private sealed class <>c
  {
    // 0x04000376
    <TTypeResolver, T> <>9;
    // 0x04000377
    System.Func<System.Type, string> <>9__1_0;
    // 0x06000813  slot 65535  no body
    private static void .cctor();
    // 0x06000814  slot 65535  no body
    public void .ctor();
    // 0x06000815  slot 65535  no body
    internal string <.ctor>b__1_0(System.Type x);
  }

namespace ZeroFormatter.Formatters
{
  // token 0x02000164
  internal class ErrorFormatter`2 : ZeroFormatter.Formatters.Formatter<TTypeResolver, T>
  {
    // 0x04000375
    System.InvalidOperationException exception;
    // 0x0600080C  slot 65535  no body
    public void .ctor();
    // 0x0600080D  slot 65535  no body
    public void .ctor(System.Exception ex);
    // 0x0600080E  slot 65535  no body
    public void .ctor(System.InvalidOperationException exception);
    // 0x0600080F  slot 9  no body
    public virtual sealed System.InvalidOperationException GetException();
    // 0x06000810  slot 8  no body
    public virtual T Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x06000811  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000812  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, T value);
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000166
  internal class LazyDictionaryFormatter`3 : ZeroFormatter.Formatters.Formatter<TTypeResolver, ZeroFormatter.ILazyDictionary<TKey, TValue>>
  {
    // 0x06000816  slot 65535  no body
    public void .ctor();
    // 0x06000817  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000818  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, ZeroFormatter.ILazyDictionary<TKey, TValue> value);
    // 0x06000819  slot 8  no body
    public virtual ZeroFormatter.ILazyDictionary<TKey, TValue> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000167
  internal class DictionaryEntryFormatter`3 : ZeroFormatter.Formatters.Formatter<TTypeResolver, ZeroFormatter.Segments.DictionaryEntry<TTypeResolver, TKey, TValue>>
  {
    // 0x0600081A  slot 65535  no body
    public void .ctor();
    // 0x0600081B  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x0600081C  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, ZeroFormatter.Segments.DictionaryEntry<TTypeResolver, TKey, TValue> value);
    // 0x0600081D  slot 8  no body
    public virtual ZeroFormatter.Segments.DictionaryEntry<TTypeResolver, TKey, TValue> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000168
  internal class ListFormatter`2 : ZeroFormatter.Formatters.Formatter<TTypeResolver, System.Collections.Generic.IList<T>>
  {
    // 0x04000378
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T> formatter;
    // 0x0600081E  slot 65535  no body
    public void .ctor();
    // 0x0600081F  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000820  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, System.Collections.Generic.IList<T> value);
    // 0x06000821  slot 8  no body
    public virtual System.Collections.Generic.IList<T> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000169
  internal class NullableStructFormatter`2 : ZeroFormatter.Formatters.Formatter<TTypeResolver, System.Nullable<T>>
  {
    // 0x04000379
    ZeroFormatter.Formatters.Formatter<TTypeResolver, T> innerFormatter;
    // 0x06000822  slot 65535  no body
    public void .ctor(ZeroFormatter.Formatters.Formatter<TTypeResolver, T> innerFormatter);
    // 0x06000823  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000824  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, System.Nullable<T> value);
    // 0x06000825  slot 8  no body
    public virtual System.Nullable<T> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x0200016A
  internal class Int16Formatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, short>
  {
    // 0x06000826  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x06000827  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000828  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, short value);
    // 0x06000829  slot 8  no body
    public virtual short Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x0600082A  slot 65535  no body
    public void .ctor();
    // 0x17000190
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x0200016B
  internal class NullableInt16Formatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, System.Nullable<short>>
  {
    // 0x0600082B  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x0600082C  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x0600082D  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, System.Nullable<short> value);
    // 0x0600082E  slot 8  no body
    public virtual System.Nullable<short> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x0600082F  slot 65535  no body
    public void .ctor();
    // 0x17000191
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x0200016C
  internal class Int32Formatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, int>
  {
    // 0x06000830  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x06000831  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000832  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, int value);
    // 0x06000833  slot 8  no body
    public virtual int Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x06000834  slot 65535  no body
    public void .ctor();
    // 0x17000192
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x0200016D
  internal class NullableInt32Formatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, System.Nullable<int>>
  {
    // 0x06000835  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x06000836  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000837  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, System.Nullable<int> value);
    // 0x06000838  slot 8  no body
    public virtual System.Nullable<int> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x06000839  slot 65535  no body
    public void .ctor();
    // 0x17000193
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x0200016E
  internal class Int64Formatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, long>
  {
    // 0x0600083A  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x0600083B  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x0600083C  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, long value);
    // 0x0600083D  slot 8  no body
    public virtual long Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x0600083E  slot 65535  no body
    public void .ctor();
    // 0x17000194
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x0200016F
  internal class NullableInt64Formatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, System.Nullable<long>>
  {
    // 0x0600083F  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x06000840  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000841  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, System.Nullable<long> value);
    // 0x06000842  slot 8  no body
    public virtual System.Nullable<long> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x06000843  slot 65535  no body
    public void .ctor();
    // 0x17000195
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000170
  internal class UInt16Formatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, ushort>
  {
    // 0x06000844  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x06000845  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000846  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, ushort value);
    // 0x06000847  slot 8  no body
    public virtual ushort Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x06000848  slot 65535  no body
    public void .ctor();
    // 0x17000196
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000171
  internal class NullableUInt16Formatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, System.Nullable<ushort>>
  {
    // 0x06000849  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x0600084A  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x0600084B  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, System.Nullable<ushort> value);
    // 0x0600084C  slot 8  no body
    public virtual System.Nullable<ushort> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x0600084D  slot 65535  no body
    public void .ctor();
    // 0x17000197
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000172
  internal class UInt32Formatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, uint>
  {
    // 0x0600084E  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x0600084F  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000850  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, uint value);
    // 0x06000851  slot 8  no body
    public virtual uint Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x06000852  slot 65535  no body
    public void .ctor();
    // 0x17000198
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000173
  internal class NullableUInt32Formatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, System.Nullable<uint>>
  {
    // 0x06000853  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x06000854  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000855  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, System.Nullable<uint> value);
    // 0x06000856  slot 8  no body
    public virtual System.Nullable<uint> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x06000857  slot 65535  no body
    public void .ctor();
    // 0x17000199
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000174
  internal class UInt64Formatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, ulong>
  {
    // 0x06000858  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x06000859  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x0600085A  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, ulong value);
    // 0x0600085B  slot 8  no body
    public virtual ulong Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x0600085C  slot 65535  no body
    public void .ctor();
    // 0x1700019A
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000175
  internal class NullableUInt64Formatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, System.Nullable<ulong>>
  {
    // 0x0600085D  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x0600085E  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x0600085F  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, System.Nullable<ulong> value);
    // 0x06000860  slot 8  no body
    public virtual System.Nullable<ulong> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x06000861  slot 65535  no body
    public void .ctor();
    // 0x1700019B
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000176
  internal class SingleFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, float>
  {
    // 0x06000862  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x06000863  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000864  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, float value);
    // 0x06000865  slot 8  no body
    public virtual float Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x06000866  slot 65535  no body
    public void .ctor();
    // 0x1700019C
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000177
  internal class NullableSingleFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, System.Nullable<float>>
  {
    // 0x06000867  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x06000868  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000869  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, System.Nullable<float> value);
    // 0x0600086A  slot 8  no body
    public virtual System.Nullable<float> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x0600086B  slot 65535  no body
    public void .ctor();
    // 0x1700019D
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000178
  internal class DoubleFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, double>
  {
    // 0x0600086C  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x0600086D  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x0600086E  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, double value);
    // 0x0600086F  slot 8  no body
    public virtual double Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x06000870  slot 65535  no body
    public void .ctor();
    // 0x1700019E
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000179
  internal class NullableDoubleFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, System.Nullable<double>>
  {
    // 0x06000871  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x06000872  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000873  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, System.Nullable<double> value);
    // 0x06000874  slot 8  no body
    public virtual System.Nullable<double> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x06000875  slot 65535  no body
    public void .ctor();
    // 0x1700019F
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x0200017A
  internal class BooleanFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, bool>
  {
    // 0x06000876  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x06000877  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000878  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, bool value);
    // 0x06000879  slot 8  no body
    public virtual bool Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x0600087A  slot 65535  no body
    public void .ctor();
    // 0x170001A0
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x0200017B
  internal class NullableBooleanFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, System.Nullable<bool>>
  {
    // 0x0600087B  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x0600087C  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x0600087D  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, System.Nullable<bool> value);
    // 0x0600087E  slot 8  no body
    public virtual System.Nullable<bool> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x0600087F  slot 65535  no body
    public void .ctor();
    // 0x170001A1
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x0200017C
  internal class ByteFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, byte>
  {
    // 0x06000880  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x06000881  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000882  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, byte value);
    // 0x06000883  slot 8  no body
    public virtual byte Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x06000884  slot 65535  no body
    public void .ctor();
    // 0x170001A2
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x0200017D
  internal class NullableByteFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, System.Nullable<byte>>
  {
    // 0x06000885  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x06000886  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000887  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, System.Nullable<byte> value);
    // 0x06000888  slot 8  no body
    public virtual System.Nullable<byte> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x06000889  slot 65535  no body
    public void .ctor();
    // 0x170001A3
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x0200017E
  internal class SByteFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, sbyte>
  {
    // 0x0600088A  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x0600088B  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x0600088C  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, sbyte value);
    // 0x0600088D  slot 8  no body
    public virtual sbyte Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x0600088E  slot 65535  no body
    public void .ctor();
    // 0x170001A4
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x0200017F
  internal class NullableSByteFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, System.Nullable<sbyte>>
  {
    // 0x0600088F  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x06000890  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000891  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, System.Nullable<sbyte> value);
    // 0x06000892  slot 8  no body
    public virtual System.Nullable<sbyte> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x06000893  slot 65535  no body
    public void .ctor();
    // 0x170001A5
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000180
  internal class CharFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, char>
  {
    // 0x06000894  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x06000895  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x06000896  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, char value);
    // 0x06000897  slot 8  no body
    public virtual char Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x06000898  slot 65535  no body
    public void .ctor();
    // 0x170001A6
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000181
  internal class NullableCharFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, System.Nullable<char>>
  {
    // 0x06000899  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x0600089A  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x0600089B  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, System.Nullable<char> value);
    // 0x0600089C  slot 8  no body
    public virtual System.Nullable<char> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x0600089D  slot 65535  no body
    public void .ctor();
    // 0x170001A7
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000182
  internal class DecimalFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, System.Decimal>
  {
    // 0x0600089E  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x0600089F  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060008A0  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, System.Decimal value);
    // 0x060008A1  slot 8  no body
    public virtual System.Decimal Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x060008A2  slot 65535  no body
    public void .ctor();
    // 0x170001A8
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000183
  internal class NullableDecimalFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, System.Nullable<System.Decimal>>
  {
    // 0x060008A3  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x060008A4  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060008A5  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, System.Nullable<System.Decimal> value);
    // 0x060008A6  slot 8  no body
    public virtual System.Nullable<System.Decimal> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x060008A7  slot 65535  no body
    public void .ctor();
    // 0x170001A9
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000184
  internal class GuidFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, System.Guid>
  {
    // 0x060008A8  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x060008A9  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060008AA  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, System.Guid value);
    // 0x060008AB  slot 8  no body
    public virtual System.Guid Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x060008AC  slot 65535  no body
    public void .ctor();
    // 0x170001AA
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000185
  internal class NullableGuidFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, System.Nullable<System.Guid>>
  {
    // 0x060008AD  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x060008AE  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060008AF  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, System.Nullable<System.Guid> value);
    // 0x060008B0  slot 8  no body
    public virtual System.Nullable<System.Guid> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x060008B1  slot 65535  no body
    public void .ctor();
    // 0x170001AB
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000186
  internal class TimeSpanFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, System.TimeSpan>
  {
    // 0x060008B2  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x060008B3  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060008B4  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, System.TimeSpan value);
    // 0x060008B5  slot 8  no body
    public virtual System.TimeSpan Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x060008B6  slot 65535  no body
    public void .ctor();
    // 0x170001AC
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000187
  internal class NullableTimeSpanFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, System.Nullable<System.TimeSpan>>
  {
    // 0x060008B7  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x060008B8  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060008B9  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, System.Nullable<System.TimeSpan> value);
    // 0x060008BA  slot 8  no body
    public virtual System.Nullable<System.TimeSpan> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x060008BB  slot 65535  no body
    public void .ctor();
    // 0x170001AD
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000188
  internal class DateTimeFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, System.DateTime>
  {
    // 0x060008BC  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x060008BD  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060008BE  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, System.DateTime value);
    // 0x060008BF  slot 8  no body
    public virtual System.DateTime Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x060008C0  slot 65535  no body
    public void .ctor();
    // 0x170001AE
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x02000189
  internal class NullableDateTimeFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, System.Nullable<System.DateTime>>
  {
    // 0x060008C1  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x060008C2  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060008C3  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, System.Nullable<System.DateTime> value);
    // 0x060008C4  slot 8  no body
    public virtual System.Nullable<System.DateTime> Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x060008C5  slot 65535  no body
    public void .ctor();
    // 0x170001AF
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Formatters
{
  // token 0x0200018A
  internal class NullableStringFormatter`1 : ZeroFormatter.Formatters.Formatter<TTypeResolver, string>
  {
    // 0x0400037A
    System.Text.Encoding encoding;
    // 0x060008C6  slot 5  no body
    public virtual bool get_NoUseDirtyTracker();
    // 0x060008C7  slot 6  no body
    public virtual System.Nullable<int> GetLength();
    // 0x060008C8  slot 7  no body
    public virtual int Serialize(byte[] bytes, int offset, string value);
    // 0x060008C9  slot 8  no body
    public virtual string Deserialize(byte[] bytes, int offset, ZeroFormatter.DirtyTracker tracker, int byteSize);
    // 0x060008CA  slot 65535  no body
    public void .ctor();
    // 0x060008CB  slot 65535  no body
    private static void .cctor();
    // 0x170001B0
    public T NoUseDirtyTracker { get; set; }
  }
}

namespace ZeroFormatter.Comparers
{
  // token 0x0200018B
  internal class KeyTupleEqualityComparer`1
  {
    // 0x060008CC  slot 65535  no body
    public void .ctor();
    // 0x060008CD  slot 4  no body
    public virtual sealed bool Equals(ZeroFormatter.KeyTuple<T1> x, ZeroFormatter.KeyTuple<T1> y);
    // 0x060008CE  slot 5  no body
    public virtual sealed int GetHashCode(ZeroFormatter.KeyTuple<T1> obj);
  }
}

namespace ZeroFormatter.Comparers
{
  // token 0x0200018C
  internal class KeyTupleEqualityComparer`2
  {
    // 0x060008CF  slot 65535  no body
    public void .ctor();
    // 0x060008D0  slot 4  no body
    public virtual sealed bool Equals(ZeroFormatter.KeyTuple<T1, T2> x, ZeroFormatter.KeyTuple<T1, T2> y);
    // 0x060008D1  slot 5  no body
    public virtual sealed int GetHashCode(ZeroFormatter.KeyTuple<T1, T2> obj);
  }
}

namespace ZeroFormatter.Comparers
{
  // token 0x0200018D
  internal class KeyTupleEqualityComparer`3
  {
    // 0x060008D2  slot 65535  no body
    public void .ctor();
    // 0x060008D3  slot 4  no body
    public virtual sealed bool Equals(ZeroFormatter.KeyTuple<T1, T2, T3> x, ZeroFormatter.KeyTuple<T1, T2, T3> y);
    // 0x060008D4  slot 5  no body
    public virtual sealed int GetHashCode(ZeroFormatter.KeyTuple<T1, T2, T3> obj);
  }
}

namespace ZeroFormatter.Comparers
{
  // token 0x0200018E
  internal class KeyTupleEqualityComparer`4
  {
    // 0x060008D5  slot 65535  no body
    public void .ctor();
    // 0x060008D6  slot 4  no body
    public virtual sealed bool Equals(ZeroFormatter.KeyTuple<T1, T2, T3, T4> x, ZeroFormatter.KeyTuple<T1, T2, T3, T4> y);
    // 0x060008D7  slot 5  no body
    public virtual sealed int GetHashCode(ZeroFormatter.KeyTuple<T1, T2, T3, T4> obj);
  }
}

namespace ZeroFormatter.Comparers
{
  // token 0x0200018F
  internal class KeyTupleEqualityComparer`5
  {
    // 0x060008D8  slot 65535  no body
    public void .ctor();
    // 0x060008D9  slot 4  no body
    public virtual sealed bool Equals(ZeroFormatter.KeyTuple<T1, T2, T3, T4, T5> x, ZeroFormatter.KeyTuple<T1, T2, T3, T4, T5> y);
    // 0x060008DA  slot 5  no body
    public virtual sealed int GetHashCode(ZeroFormatter.KeyTuple<T1, T2, T3, T4, T5> obj);
  }
}

namespace ZeroFormatter.Comparers
{
  // token 0x02000190
  internal class KeyTupleEqualityComparer`6
  {
    // 0x060008DB  slot 65535  no body
    public void .ctor();
    // 0x060008DC  slot 4  no body
    public virtual sealed bool Equals(ZeroFormatter.KeyTuple<T1, T2, T3, T4, T5, T6> x, ZeroFormatter.KeyTuple<T1, T2, T3, T4, T5, T6> y);
    // 0x060008DD  slot 5  no body
    public virtual sealed int GetHashCode(ZeroFormatter.KeyTuple<T1, T2, T3, T4, T5, T6> obj);
  }
}

namespace ZeroFormatter.Comparers
{
  // token 0x02000191
  internal class KeyTupleEqualityComparer`7
  {
    // 0x060008DE  slot 65535  no body
    public void .ctor();
    // 0x060008DF  slot 4  no body
    public virtual sealed bool Equals(ZeroFormatter.KeyTuple<T1, T2, T3, T4, T5, T6, T7> x, ZeroFormatter.KeyTuple<T1, T2, T3, T4, T5, T6, T7> y);
    // 0x060008E0  slot 5  no body
    public virtual sealed int GetHashCode(ZeroFormatter.KeyTuple<T1, T2, T3, T4, T5, T6, T7> obj);
  }
}

namespace ZeroFormatter.Comparers
{
  // token 0x02000192
  internal class KeyTupleEqualityComparer`8
  {
    // 0x060008E1  slot 65535  no body
    public void .ctor();
    // 0x060008E2  slot 4  no body
    public virtual sealed bool Equals(ZeroFormatter.KeyTuple<T1, T2, T3, T4, T5, T6, T7, TRest> x, ZeroFormatter.KeyTuple<T1, T2, T3, T4, T5, T6, T7, TRest> y);
    // 0x060008E3  slot 5  no body
    public virtual sealed int GetHashCode(ZeroFormatter.KeyTuple<T1, T2, T3, T4, T5, T6, T7, TRest> obj);
  }
}

namespace ZeroFormatter.Comparers
{
  // token 0x02000193
  internal class NullableEqualityComparer`1
  {
    // 0x0400037B
    System.Collections.Generic.IEqualityComparer<T> innerComparer;
    // 0x060008E4  slot 65535  no body
    public void .ctor();
    // 0x060008E5  slot 4  no body
    public virtual sealed bool Equals(System.Nullable<T> x, System.Nullable<T> y);
    // 0x060008E6  slot 5  no body
    public virtual sealed int GetHashCode(System.Nullable<T> obj);
  }
}

namespace ZeroFormatter.Comparers
{
  // token 0x02000194
  internal class BoolEqualityComparer
  {
    // 0x060008E7  slot 4  RVA 0x02A17CFC
    public virtual sealed bool Equals(bool x, bool y);
    // 0x060008E8  slot 5  RVA 0x02A17D08
    public virtual sealed int GetHashCode(bool obj);
    // 0x060008E9  slot 65535  RVA 0x02A17D10
    public void .ctor();
  }
}

namespace ZeroFormatter.Comparers
{
  // token 0x02000195
  internal class CharEqualityComparer
  {
    // 0x060008EA  slot 4  RVA 0x02A17F0C
    public virtual sealed bool Equals(char x, char y);
    // 0x060008EB  slot 5  RVA 0x02A17F1C
    public virtual sealed int GetHashCode(char obj);
    // 0x060008EC  slot 65535  RVA 0x02A17F2C
    public void .ctor();
  }
}

namespace ZeroFormatter.Comparers
{
  // token 0x02000196
  internal class ByteEqualityComparer
  {
    // 0x060008ED  slot 4  RVA 0x02A17D18
    public virtual sealed bool Equals(byte x, byte y);
    // 0x060008EE  slot 5  RVA 0x02A17D28
    public virtual sealed int GetHashCode(byte obj);
    // 0x060008EF  slot 65535  RVA 0x02A17D30
    public void .ctor();
  }
}

namespace ZeroFormatter.Comparers
{
  // token 0x02000197
  internal class SByteEqualityComparer
  {
    // 0x060008F0  slot 4  RVA 0x02A27674
    public virtual sealed bool Equals(sbyte x, sbyte y);
    // 0x060008F1  slot 5  RVA 0x02A27684
    public virtual sealed int GetHashCode(sbyte obj);
    // 0x060008F2  slot 65535  RVA 0x02A27690
    public void .ctor();
  }
}

namespace ZeroFormatter.Comparers
{
  // token 0x02000198
  internal class Int16EqualityComparer
  {
    // 0x060008F3  slot 4  RVA 0x02A237F4
    public virtual sealed bool Equals(short x, short y);
    // 0x060008F4  slot 5  RVA 0x02A23804
    public virtual sealed int GetHashCode(short obj);
    // 0x060008F5  slot 65535  RVA 0x02A23814
    public void .ctor();
  }
}

namespace ZeroFormatter.Comparers
{
  // token 0x02000199
  internal class Int32EqualityComparer
  {
    // 0x060008F6  slot 4  RVA 0x02A2381C
    public virtual sealed bool Equals(int x, int y);
    // 0x060008F7  slot 5  RVA 0x02A23828
    public virtual sealed int GetHashCode(int obj);
    // 0x060008F8  slot 65535  RVA 0x02A23830
    public void .ctor();
  }
}

namespace ZeroFormatter.Comparers
{
  // token 0x0200019A
  internal class Int64EqualityComparer
  {
    // 0x060008F9  slot 4  RVA 0x02A23838
    public virtual sealed bool Equals(long x, long y);
    // 0x060008FA  slot 5  RVA 0x02A23844
    public virtual sealed int GetHashCode(long obj);
    // 0x060008FB  slot 65535  RVA 0x02A23850
    public void .ctor();
  }
}

namespace ZeroFormatter.Comparers
{
  // token 0x0200019B
  internal class UInt16EqualityComparer
  {
    // 0x060008FC  slot 4  RVA 0x02A287EC
    public virtual sealed bool Equals(ushort x, ushort y);
    // 0x060008FD  slot 5  RVA 0x02A287FC
    public virtual sealed int GetHashCode(ushort obj);
    // 0x060008FE  slot 65535  RVA 0x02A28804
    public void .ctor();
  }
}

namespace ZeroFormatter.Comparers
{
  // token 0x0200019C
  internal class UInt32EqualityComparer
  {
    // 0x060008FF  slot 4  RVA 0x02A2880C
    public virtual sealed bool Equals(uint x, uint y);
    // 0x06000900  slot 5  RVA 0x02A28818
    public virtual sealed int GetHashCode(uint obj);
    // 0x06000901  slot 65535  RVA 0x02A28820
    public void .ctor();
  }
}

namespace ZeroFormatter.Comparers
{
  // token 0x0200019D
  internal class UInt64EqualityComparer
  {
    // 0x06000902  slot 4  RVA 0x02A28828
    public virtual sealed bool Equals(ulong x, ulong y);
    // 0x06000903  slot 5  RVA 0x02A28834
    public virtual sealed int GetHashCode(ulong obj);
    // 0x06000904  slot 65535  RVA 0x02A28840
    public void .ctor();
  }
}

namespace ZeroFormatter.Comparers
{
  // token 0x0200019E
  internal class SingleEqualityComparer
  {
    // 0x06000905  slot 4  RVA 0x02A28534
    public virtual sealed bool Equals(float x, float y);
    // 0x06000906  slot 5  RVA 0x02A28540
    public virtual sealed int GetHashCode(float obj);
    // 0x06000907  slot 65535  RVA 0x02A285B0
    public void .ctor();
  }
}

namespace ZeroFormatter.Comparers
{
  // token 0x0200019F
  internal class DoubleEqualityComparer
  {
    // 0x06000908  slot 4  RVA 0x02A1895C
    public virtual sealed bool Equals(double x, double y);
    // 0x06000909  slot 5  RVA 0x02A18968
    public virtual sealed int GetHashCode(double obj);
    // 0x0600090A  slot 65535  RVA 0x02A189E0
    public void .ctor();
  }
}

namespace ZeroFormatter.Comparers
{
  // token 0x020001A0
  internal class DecimalEqualityComparer
  {
    // 0x0600090B  slot 4  RVA 0x02A17F90
    public virtual sealed bool Equals(System.Decimal x, System.Decimal y);
    // 0x0600090C  slot 5  RVA 0x02A1801C
    public virtual sealed int GetHashCode(System.Decimal obj);
    // 0x0600090D  slot 65535  RVA 0x02A180DC
    public void .ctor();
  }
}

namespace ZeroFormatter.Comparers
{
  // token 0x020001A1
  internal class GuidEqualityComparer
  {
    // 0x0600090E  slot 4  RVA 0x02A18D14
    public virtual sealed bool Equals(System.Guid x, System.Guid y);
    // 0x0600090F  slot 5  RVA 0x02A18DA0
    public virtual sealed int GetHashCode(System.Guid obj);
    // 0x06000910  slot 65535  RVA 0x02A18E5C
    public void .ctor();
  }
}

namespace ZeroFormatter.Comparers
{
  // token 0x020001A2
  internal class TimeSpanEqualityComparer
  {
    // 0x06000911  slot 4  RVA 0x02A286E4
    public virtual sealed bool Equals(System.TimeSpan x, System.TimeSpan y);
    // 0x06000912  slot 5  RVA 0x02A28758
    public virtual sealed int GetHashCode(System.TimeSpan timeSpan);
    // 0x06000913  slot 65535  RVA 0x02A28784
    public void .ctor();
  }
}

namespace ZeroFormatter.Comparers
{
  // token 0x020001A3
  internal class DeteTimeEqualityComparer
  {
    // 0x06000914  slot 4  RVA 0x02A18504
    public virtual sealed bool Equals(System.DateTime x, System.DateTime y);
    // 0x06000915  slot 5  RVA 0x02A18578
    public virtual sealed int GetHashCode(System.DateTime dateTime);
    // 0x06000916  slot 65535  RVA 0x02A18600
    public void .ctor();
  }
}

namespace ZeroFormatter.Comparers
{
  // token 0x020001A4
  internal class DeteTimeOffsetEqualityComparer
  {
    // 0x06000917  slot 4  RVA 0x02A18608
    public virtual sealed bool Equals(System.DateTimeOffset x, System.DateTimeOffset y);
    // 0x06000918  slot 5  RVA 0x02A18694
    public virtual sealed int GetHashCode(System.DateTimeOffset dateTime);
    // 0x06000919  slot 65535  RVA 0x02A18770
    public void .ctor();
  }
}

namespace ZeroFormatter.Comparers
{
  // token 0x020001A5
  internal class StringEqualityComparer
  {
    // 0x0600091A  slot 4  RVA 0x02A28630
    public virtual sealed bool Equals(string x, string y);
    // 0x0600091B  slot 5  RVA 0x02A28640
    public virtual sealed int GetHashCode(string value);
    // 0x0600091C  slot 65535  RVA 0x02A286B4
    public void .ctor();
  }
}

namespace ZeroFormatter.Comparers
{
  // token 0x020001A6
  internal sealed interface ZeroFormatterEqualityComparer`1
  {
    // 0x0400037C
    System.Collections.Generic.IEqualityComparer<T> defaultComparer;
    // 0x0600091D  slot 65535  no body
    public static System.Collections.Generic.IEqualityComparer<T> get_Default();
    // 0x0600091E  slot 65535  no body
    private static void set_Default(System.Collections.Generic.IEqualityComparer<T> value);
    // 0x0600091F  slot 65535  no body
    public static System.Collections.Generic.IEqualityComparer<T> get_NondeterministicSafeFallbacked();
    // 0x06000920  slot 65535  no body
    private static void .cctor();
    // 0x06000921  slot 65535  no body
    public static void Register(System.Collections.Generic.IEqualityComparer<T> comparer);
    // 0x170001B1
    public T Default { get; set; }
    // 0x170001B2
    public T NondeterministicSafeFallbacked { get; set; }
  }
}

namespace ZeroFormatter.Comparers
{
  // token 0x020001A7
  internal sealed interface ZeroFormatterEqualityComparerHelper
  {
    // 0x06000922  slot 65535  RVA 0x02A2960C
    internal static bool IsSlowBuiltinComparer(object comparer);
    // 0x06000923  slot 65535  RVA 0x02A29838
    internal static object GetBuiltinComparer(System.Type t);
  }
}

namespace ZeroFormatter.Comparers
{
  // token 0x020001A8
  internal interface IErrorEqualityComparer
  {
  }
}

namespace ZeroFormatter.Comparers
{
  // token 0x020001A9
  internal class ErrorEqualityComparer`1
  {
    // 0x0400037D
    System.Exception exception;
    // 0x06000924  slot 65535  no body
    public void .ctor();
    // 0x06000925  slot 4  no body
    public virtual sealed bool Equals(T x, T y);
    // 0x06000926  slot 5  no body
    public virtual sealed int GetHashCode(T obj);
  }
}

  // token 0x020001AB
  private sealed struct __StaticArrayInitTypeSize=416
  {
  }

  // token 0x020001AA
  internal sealed class <PrivateImplementationDetails>
  {
    // 0x0400037E
    __StaticArrayInitTypeSize=416 112327E801E7B72D46FCD3DEAA913CEBD667189E;
  }

namespace ZeroFormatter
{
  // token 0x020001AC
  internal class ZeroFormattableAttribute : System.Attribute
  {
    // 0x06000927  slot 65535  RVA 0x02A29604
    public void .ctor();
  }
}

namespace ZeroFormatter
{
  // token 0x020001AD
  internal class IndexAttribute : System.Attribute
  {
    // 0x0400037F
    int <Index>k__BackingField;
    // 0x06000928  slot 65535  RVA 0x02A23684
    public int get_Index();
    // 0x06000929  slot 65535  RVA 0x02A2368C
    private void set_Index(int value);
    // 0x0600092A  slot 65535  RVA 0x02A23694
    public void .ctor(int index);
    // 0x170001B3
    public T Index { get; set; }
  }
}

namespace ZeroFormatter
{
  // token 0x020001AE
  internal class IgnoreFormatAttribute : System.Attribute
  {
    // 0x0600092B  slot 65535  RVA 0x02A2367C
    public void .ctor();
  }
}

namespace ZeroFormatter
{
  // token 0x020001AF
  internal class UnionAttribute : System.Attribute
  {
    // 0x04000380
    System.Type[] <SubTypes>k__BackingField;
    // 0x04000381
    System.Type <FallbackType>k__BackingField;
    // 0x0600092C  slot 65535  RVA 0x02A28848
    public System.Type[] get_SubTypes();
    // 0x0600092D  slot 65535  RVA 0x02A28850
    private void set_SubTypes(System.Type[] value);
    // 0x0600092E  slot 65535  RVA 0x02A28858
    public System.Type get_FallbackType();
    // 0x0600092F  slot 65535  RVA 0x02A28860
    private void set_FallbackType(System.Type value);
    // 0x06000930  slot 65535  RVA 0x02A28868
    public void .ctor(System.Type[] subTypes);
    // 0x06000931  slot 65535  RVA 0x02A28894
    public void .ctor(System.Type[] subTypes, System.Type fallbackType);
    // 0x170001B4
    public T SubTypes { get; set; }
    // 0x170001B5
    public T FallbackType { get; set; }
  }
}

namespace ZeroFormatter
{
  // token 0x020001B0
  internal class UnionKeyAttribute : System.Attribute
  {
    // 0x06000932  slot 65535  RVA 0x02A288CC
    public void .ctor();
  }
}

namespace ZeroFormatter
{
  // token 0x020001B1
  internal class DynamicUnionAttribute : System.Attribute
  {
    // 0x06000933  slot 65535  RVA 0x02A189E8
    public void .ctor();
  }
}

namespace ZeroFormatter
{
  // token 0x020001B2
  internal sealed class PreserveAttribute : System.Attribute
  {
    // 0x04000382
    bool AllMembers;
    // 0x04000383
    bool Conditional;
    // 0x06000934  slot 65535  RVA 0x02A2445C
    public void .ctor();
  }
}

namespace ZeroFormatter
{
  // token 0x020001B3
  internal interface ILazyDictionary`2
  {
  }
}

namespace ZeroFormatter
{
  // token 0x020001B4
  internal interface ILazyLookup`2
  {
  }
}

  // token 0x020001B6
  internal class DelegateDictionary`2
  {
    // 0x04000384
    System.Collections.Generic.IDictionary<TKey, TValue> dictionary;
    // 0x06000937  slot 65535  no body
    public void .ctor(System.Collections.Generic.IDictionary<TKey, TValue> dictionary);
    // 0x06000938  slot 4  no body
    public virtual sealed TValue get_Item(TKey key);
    // 0x06000939  slot 5  no body
    public virtual sealed void set_Item(TKey key, TValue value);
    // 0x0600093A  slot 12  no body
    public virtual sealed int get_Count();
    // 0x0600093B  slot 13  no body
    public virtual sealed bool get_IsReadOnly();
    // 0x0600093C  slot 6  no body
    public virtual sealed System.Collections.Generic.ICollection<TKey> get_Keys();
    // 0x0600093D  slot 7  no body
    public virtual sealed System.Collections.Generic.ICollection<TValue> get_Values();
    // 0x0600093E  slot 14  no body
    public virtual sealed void Add(System.Collections.Generic.KeyValuePair<TKey, TValue> item);
    // 0x0600093F  slot 9  no body
    public virtual sealed void Add(TKey key, TValue value);
    // 0x06000940  slot 15  no body
    public virtual sealed void Clear();
    // 0x06000941  slot 16  no body
    public virtual sealed bool Contains(System.Collections.Generic.KeyValuePair<TKey, TValue> item);
    // 0x06000942  slot 8  no body
    public virtual sealed bool ContainsKey(TKey key);
    // 0x06000943  slot 17  no body
    public virtual sealed void CopyTo(System.Collections.Generic.KeyValuePair<TKey, TValue>[] array, int arrayIndex);
    // 0x06000944  slot 19  no body
    public virtual sealed System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<TKey, TValue>> GetEnumerator();
    // 0x06000945  slot 18  no body
    public virtual sealed bool Remove(System.Collections.Generic.KeyValuePair<TKey, TValue> item);
    // 0x06000946  slot 10  no body
    public virtual sealed bool Remove(TKey key);
    // 0x06000947  slot 11  no body
    public virtual sealed bool TryGetValue(TKey key, TValue value);
    // 0x06000948  slot 20  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x170001B6
    public T Item { get; set; }
    // 0x170001B7
    public T Count { get; set; }
    // 0x170001B8
    public T IsReadOnly { get; set; }
    // 0x170001B9
    public T Keys { get; set; }
    // 0x170001BA
    public T Values { get; set; }
  }

  // token 0x020001B7
  internal class DelegateLookup`2
  {
    // 0x04000385
    System.Linq.ILookup<TKey, TElement> lookup;
    // 0x06000949  slot 65535  no body
    public void .ctor(System.Linq.ILookup<TKey, TElement> lookup);
    // 0x0600094A  slot 5  no body
    public virtual sealed System.Collections.Generic.IEnumerable<TElement> get_Item(TKey key);
    // 0x0600094B  slot 4  no body
    public virtual sealed int get_Count();
    // 0x0600094C  slot 6  no body
    public virtual sealed bool Contains(TKey key);
    // 0x0600094D  slot 7  no body
    public virtual sealed System.Collections.Generic.IEnumerator<System.Linq.IGrouping<TKey, TElement>> GetEnumerator();
    // 0x0600094E  slot 8  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x170001BB
    public T Item { get; set; }
    // 0x170001BC
    public T Count { get; set; }
  }

namespace ZeroFormatter
{
  // token 0x020001B5
  internal sealed interface LazyCollectionExtensions
  {
    // 0x06000935  slot 65535  no body
    public static ZeroFormatter.ILazyDictionary<TKey, TValue> AsLazyDictionary(System.Collections.Generic.IDictionary<TKey, TValue> dict);
    // 0x06000936  slot 65535  no body
    public static ZeroFormatter.ILazyLookup<TKey, TElement> AsLazyLookup(System.Linq.ILookup<TKey, TElement> lookup);
  }
}

namespace ZeroFormatter
{
  // token 0x020001B8
  internal interface IKeyTuple
  {
    // 0x0600094F  slot 0  no body
    public virtual string ToString();
  }
}

namespace ZeroFormatter
{
  // token 0x020001B9
  internal sealed interface KeyTuple
  {
    // 0x06000950  slot 65535  no body
    public static ZeroFormatter.KeyTuple<T1, T2, T3, T4, T5, T6, T7, ZeroFormatter.KeyTuple<T8>> Create(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5, T6 item6, T7 item7, T8 item8);
    // 0x06000951  slot 65535  no body
    public static ZeroFormatter.KeyTuple<T1, T2, T3, T4, T5, T6, T7> Create(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5, T6 item6, T7 item7);
    // 0x06000952  slot 65535  no body
    public static ZeroFormatter.KeyTuple<T1, T2, T3, T4, T5, T6> Create(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5, T6 item6);
    // 0x06000953  slot 65535  no body
    public static ZeroFormatter.KeyTuple<T1, T2, T3, T4, T5> Create(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5);
    // 0x06000954  slot 65535  no body
    public static ZeroFormatter.KeyTuple<T1, T2, T3, T4> Create(T1 item1, T2 item2, T3 item3, T4 item4);
    // 0x06000955  slot 65535  no body
    public static ZeroFormatter.KeyTuple<T1, T2, T3> Create(T1 item1, T2 item2, T3 item3);
    // 0x06000956  slot 65535  no body
    public static ZeroFormatter.KeyTuple<T1, T2> Create(T1 item1, T2 item2);
    // 0x06000957  slot 65535  no body
    public static ZeroFormatter.KeyTuple<T1> Create(T1 item1);
  }
}

namespace ZeroFormatter
{
  // token 0x020001BA
  internal sealed struct KeyTuple`1
  {
    // 0x04000386
    T1 item1;
    // 0x06000958  slot 65535  no body
    public void .ctor(T1 item1);
    // 0x06000959  slot 65535  no body
    public T1 get_Item1();
    // 0x0600095A  slot 4  no body
    private virtual sealed string ZeroFormatter.IKeyTuple.ToString();
    // 0x0600095B  slot 3  no body
    public virtual string ToString();
    // 0x170001BD
    public T Item1 { get; set; }
  }
}

namespace ZeroFormatter
{
  // token 0x020001BB
  internal sealed struct KeyTuple`2
  {
    // 0x04000387
    T1 item1;
    // 0x04000388
    T2 item2;
    // 0x0600095C  slot 65535  no body
    public void .ctor(T1 item1, T2 item2);
    // 0x0600095D  slot 65535  no body
    public T1 get_Item1();
    // 0x0600095E  slot 65535  no body
    public T2 get_Item2();
    // 0x0600095F  slot 4  no body
    private virtual sealed string ZeroFormatter.IKeyTuple.ToString();
    // 0x06000960  slot 3  no body
    public virtual string ToString();
    // 0x170001BE
    public T Item1 { get; set; }
    // 0x170001BF
    public T Item2 { get; set; }
  }
}

namespace ZeroFormatter
{
  // token 0x020001BC
  internal sealed struct KeyTuple`3
  {
    // 0x04000389
    T1 item1;
    // 0x0400038A
    T2 item2;
    // 0x0400038B
    T3 item3;
    // 0x06000961  slot 65535  no body
    public void .ctor(T1 item1, T2 item2, T3 item3);
    // 0x06000962  slot 65535  no body
    public T1 get_Item1();
    // 0x06000963  slot 65535  no body
    public T2 get_Item2();
    // 0x06000964  slot 65535  no body
    public T3 get_Item3();
    // 0x06000965  slot 4  no body
    private virtual sealed string ZeroFormatter.IKeyTuple.ToString();
    // 0x06000966  slot 3  no body
    public virtual string ToString();
    // 0x170001C0
    public T Item1 { get; set; }
    // 0x170001C1
    public T Item2 { get; set; }
    // 0x170001C2
    public T Item3 { get; set; }
  }
}

namespace ZeroFormatter
{
  // token 0x020001BD
  internal sealed struct KeyTuple`4
  {
    // 0x0400038C
    T1 item1;
    // 0x0400038D
    T2 item2;
    // 0x0400038E
    T3 item3;
    // 0x0400038F
    T4 item4;
    // 0x06000967  slot 65535  no body
    public void .ctor(T1 item1, T2 item2, T3 item3, T4 item4);
    // 0x06000968  slot 65535  no body
    public T1 get_Item1();
    // 0x06000969  slot 65535  no body
    public T2 get_Item2();
    // 0x0600096A  slot 65535  no body
    public T3 get_Item3();
    // 0x0600096B  slot 65535  no body
    public T4 get_Item4();
    // 0x0600096C  slot 4  no body
    private virtual sealed string ZeroFormatter.IKeyTuple.ToString();
    // 0x0600096D  slot 3  no body
    public virtual string ToString();
    // 0x170001C3
    public T Item1 { get; set; }
    // 0x170001C4
    public T Item2 { get; set; }
    // 0x170001C5
    public T Item3 { get; set; }
    // 0x170001C6
    public T Item4 { get; set; }
  }
}

namespace ZeroFormatter
{
  // token 0x020001BE
  internal sealed struct KeyTuple`5
  {
    // 0x04000390
    T1 item1;
    // 0x04000391
    T2 item2;
    // 0x04000392
    T3 item3;
    // 0x04000393
    T4 item4;
    // 0x04000394
    T5 item5;
    // 0x0600096E  slot 65535  no body
    public void .ctor(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5);
    // 0x0600096F  slot 65535  no body
    public T1 get_Item1();
    // 0x06000970  slot 65535  no body
    public T2 get_Item2();
    // 0x06000971  slot 65535  no body
    public T3 get_Item3();
    // 0x06000972  slot 65535  no body
    public T4 get_Item4();
    // 0x06000973  slot 65535  no body
    public T5 get_Item5();
    // 0x06000974  slot 4  no body
    private virtual sealed string ZeroFormatter.IKeyTuple.ToString();
    // 0x06000975  slot 3  no body
    public virtual string ToString();
    // 0x170001C7
    public T Item1 { get; set; }
    // 0x170001C8
    public T Item2 { get; set; }
    // 0x170001C9
    public T Item3 { get; set; }
    // 0x170001CA
    public T Item4 { get; set; }
    // 0x170001CB
    public T Item5 { get; set; }
  }
}

namespace ZeroFormatter
{
  // token 0x020001BF
  internal sealed struct KeyTuple`6
  {
    // 0x04000395
    T1 item1;
    // 0x04000396
    T2 item2;
    // 0x04000397
    T3 item3;
    // 0x04000398
    T4 item4;
    // 0x04000399
    T5 item5;
    // 0x0400039A
    T6 item6;
    // 0x06000976  slot 65535  no body
    public void .ctor(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5, T6 item6);
    // 0x06000977  slot 65535  no body
    public T1 get_Item1();
    // 0x06000978  slot 65535  no body
    public T2 get_Item2();
    // 0x06000979  slot 65535  no body
    public T3 get_Item3();
    // 0x0600097A  slot 65535  no body
    public T4 get_Item4();
    // 0x0600097B  slot 65535  no body
    public T5 get_Item5();
    // 0x0600097C  slot 65535  no body
    public T6 get_Item6();
    // 0x0600097D  slot 4  no body
    private virtual sealed string ZeroFormatter.IKeyTuple.ToString();
    // 0x0600097E  slot 3  no body
    public virtual string ToString();
    // 0x170001CC
    public T Item1 { get; set; }
    // 0x170001CD
    public T Item2 { get; set; }
    // 0x170001CE
    public T Item3 { get; set; }
    // 0x170001CF
    public T Item4 { get; set; }
    // 0x170001D0
    public T Item5 { get; set; }
    // 0x170001D1
    public T Item6 { get; set; }
  }
}

namespace ZeroFormatter
{
  // token 0x020001C0
  internal sealed struct KeyTuple`7
  {
    // 0x0400039B
    T1 item1;
    // 0x0400039C
    T2 item2;
    // 0x0400039D
    T3 item3;
    // 0x0400039E
    T4 item4;
    // 0x0400039F
    T5 item5;
    // 0x040003A0
    T6 item6;
    // 0x040003A1
    T7 item7;
    // 0x0600097F  slot 65535  no body
    public void .ctor(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5, T6 item6, T7 item7);
    // 0x06000980  slot 65535  no body
    public T1 get_Item1();
    // 0x06000981  slot 65535  no body
    public T2 get_Item2();
    // 0x06000982  slot 65535  no body
    public T3 get_Item3();
    // 0x06000983  slot 65535  no body
    public T4 get_Item4();
    // 0x06000984  slot 65535  no body
    public T5 get_Item5();
    // 0x06000985  slot 65535  no body
    public T6 get_Item6();
    // 0x06000986  slot 65535  no body
    public T7 get_Item7();
    // 0x06000987  slot 4  no body
    private virtual sealed string ZeroFormatter.IKeyTuple.ToString();
    // 0x06000988  slot 3  no body
    public virtual string ToString();
    // 0x170001D2
    public T Item1 { get; set; }
    // 0x170001D3
    public T Item2 { get; set; }
    // 0x170001D4
    public T Item3 { get; set; }
    // 0x170001D5
    public T Item4 { get; set; }
    // 0x170001D6
    public T Item5 { get; set; }
    // 0x170001D7
    public T Item6 { get; set; }
    // 0x170001D8
    public T Item7 { get; set; }
  }
}

namespace ZeroFormatter
{
  // token 0x020001C1
  internal sealed struct KeyTuple`8
  {
    // 0x040003A2
    T1 item1;
    // 0x040003A3
    T2 item2;
    // 0x040003A4
    T3 item3;
    // 0x040003A5
    T4 item4;
    // 0x040003A6
    T5 item5;
    // 0x040003A7
    T6 item6;
    // 0x040003A8
    T7 item7;
    // 0x040003A9
    TRest rest;
    // 0x06000989  slot 65535  no body
    public void .ctor(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5, T6 item6, T7 item7, TRest rest);
    // 0x0600098A  slot 65535  no body
    public T1 get_Item1();
    // 0x0600098B  slot 65535  no body
    public T2 get_Item2();
    // 0x0600098C  slot 65535  no body
    public T3 get_Item3();
    // 0x0600098D  slot 65535  no body
    public T4 get_Item4();
    // 0x0600098E  slot 65535  no body
    public T5 get_Item5();
    // 0x0600098F  slot 65535  no body
    public T6 get_Item6();
    // 0x06000990  slot 65535  no body
    public T7 get_Item7();
    // 0x06000991  slot 65535  no body
    public TRest get_Rest();
    // 0x06000992  slot 4  no body
    private virtual sealed string ZeroFormatter.IKeyTuple.ToString();
    // 0x06000993  slot 3  no body
    public virtual string ToString();
    // 0x170001D9
    public T Item1 { get; set; }
    // 0x170001DA
    public T Item2 { get; set; }
    // 0x170001DB
    public T Item3 { get; set; }
    // 0x170001DC
    public T Item4 { get; set; }
    // 0x170001DD
    public T Item5 { get; set; }
    // 0x170001DE
    public T Item6 { get; set; }
    // 0x170001DF
    public T Item7 { get; set; }
    // 0x170001E0
    public T Rest { get; set; }
  }
}

namespace ZeroFormatter
{
  // token 0x020001C2
  internal sealed interface KeyTupleExtensions
  {
    // 0x06000994  slot 65535  no body
    public static System.Collections.Generic.IEnumerable<TValue> Get(System.Linq.ILookup<ZeroFormatter.KeyTuple<TKey1, TKey2>, TValue> lookup, TKey1 tKey1, TKey2 tKey2);
    // 0x06000995  slot 65535  no body
    public static System.Collections.Generic.IEnumerable<TValue> Get(System.Linq.ILookup<ZeroFormatter.KeyTuple<TKey1, TKey2, TKey3>, TValue> lookup, TKey1 tKey1, TKey2 tKey2, TKey3 tKey3);
    // 0x06000996  slot 65535  no body
    public static System.Collections.Generic.IEnumerable<TValue> Get(System.Linq.ILookup<ZeroFormatter.KeyTuple<TKey1, TKey2, TKey3, TKey4>, TValue> lookup, TKey1 tKey1, TKey2 tKey2, TKey3 tKey3, TKey4 tKey4);
    // 0x06000997  slot 65535  no body
    public static System.Collections.Generic.IEnumerable<TValue> Get(System.Linq.ILookup<ZeroFormatter.KeyTuple<TKey1, TKey2, TKey3, TKey4, TKey5>, TValue> lookup, TKey1 tKey1, TKey2 tKey2, TKey3 tKey3, TKey4 tKey4, TKey5 tKey5);
    // 0x06000998  slot 65535  no body
    public static System.Collections.Generic.IEnumerable<TValue> Get(System.Linq.ILookup<ZeroFormatter.KeyTuple<TKey1, TKey2, TKey3, TKey4, TKey5, TKey6>, TValue> lookup, TKey1 tKey1, TKey2 tKey2, TKey3 tKey3, TKey4 tKey4, TKey5 tKey5, TKey6 tKey6);
    // 0x06000999  slot 65535  no body
    public static System.Collections.Generic.IEnumerable<TValue> Get(System.Linq.ILookup<ZeroFormatter.KeyTuple<TKey1, TKey2, TKey3, TKey4, TKey5, TKey6, TKey7>, TValue> lookup, TKey1 tKey1, TKey2 tKey2, TKey3 tKey3, TKey4 tKey4, TKey5 tKey5, TKey6 tKey6, TKey7 tKey7);
    // 0x0600099A  slot 65535  no body
    public static TValue GetValueOrDefault(System.Collections.Generic.IDictionary<ZeroFormatter.KeyTuple<TKey1, TKey2>, TValue> dictionary, TKey1 tKey1, TKey2 tKey2, TValue defaultValue);
    // 0x0600099B  slot 65535  no body
    public static TValue GetValueOrDefault(System.Collections.Generic.IDictionary<ZeroFormatter.KeyTuple<TKey1, TKey2, TKey3>, TValue> dictionary, TKey1 tKey1, TKey2 tKey2, TKey3 tKey3, TValue defaultValue);
    // 0x0600099C  slot 65535  no body
    public static TValue GetValueOrDefault(System.Collections.Generic.IDictionary<ZeroFormatter.KeyTuple<TKey1, TKey2, TKey3, TKey4>, TValue> dictionary, TKey1 tKey1, TKey2 tKey2, TKey3 tKey3, TKey4 tKey4, TValue defaultValue);
    // 0x0600099D  slot 65535  no body
    public static TValue GetValueOrDefault(System.Collections.Generic.IDictionary<ZeroFormatter.KeyTuple<TKey1, TKey2, TKey3, TKey4, TKey5>, TValue> dictionary, TKey1 tKey1, TKey2 tKey2, TKey3 tKey3, TKey4 tKey4, TKey5 tKey5, TValue defaultValue);
    // 0x0600099E  slot 65535  no body
    public static TValue GetValueOrDefault(System.Collections.Generic.IDictionary<ZeroFormatter.KeyTuple<TKey1, TKey2, TKey3, TKey4, TKey5, TKey6>, TValue> dictionary, TKey1 tKey1, TKey2 tKey2, TKey3 tKey3, TKey4 tKey4, TKey5 tKey5, TKey6 tKey6, TValue defaultValue);
    // 0x0600099F  slot 65535  no body
    public static TValue GetValueOrDefault(System.Collections.Generic.IDictionary<ZeroFormatter.KeyTuple<TKey1, TKey2, TKey3, TKey4, TKey5, TKey6, TKey7>, TValue> dictionary, TKey1 tKey1, TKey2 tKey2, TKey3 tKey3, TKey4 tKey4, TKey5 tKey5, TKey6 tKey6, TKey7 tKey7, TValue defaultValue);
  }
}