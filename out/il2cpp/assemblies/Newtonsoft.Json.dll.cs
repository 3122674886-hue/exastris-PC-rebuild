// Newtonsoft.Json.dll (282 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace Microsoft.CodeAnalysis
{
  // token 0x02000002
  internal sealed class EmbeddedAttribute : System.Attribute
  {
    // 0x06000001  slot 65535  RVA 0x02E3C7B0
    public void .ctor();
  }
}

namespace System.Runtime.CompilerServices
{
  // token 0x02000003
  internal sealed class IsReadOnlyAttribute : System.Attribute
  {
    // 0x06000002  slot 65535  RVA 0x032E420C
    public void .ctor();
  }
}

namespace System.Runtime.CompilerServices
{
  // token 0x02000004
  internal sealed class NullableAttribute : System.Attribute
  {
    // 0x04000001
    byte[] NullableFlags;
    // 0x06000003  slot 65535  RVA 0x03E1FC84
    public void .ctor(byte arg);
    // 0x06000004  slot 65535  RVA 0x03E1FD10
    public void .ctor(byte[] arg);
  }
}

namespace System.Runtime.CompilerServices
{
  // token 0x02000005
  internal sealed class NullableContextAttribute : System.Attribute
  {
    // 0x04000002
    byte Flag;
    // 0x06000005  slot 65535  RVA 0x03E1FD3C
    public void .ctor(byte arg);
  }
}

namespace System.Diagnostics.CodeAnalysis
{
  // token 0x02000006
  internal sealed class NotNullAttribute : System.Attribute
  {
    // 0x06000006  slot 65535  RVA 0x03E1FC4C
    public void .ctor();
  }
}

namespace System.Diagnostics.CodeAnalysis
{
  // token 0x02000007
  internal sealed class NotNullWhenAttribute : System.Attribute
  {
    // 0x04000003
    bool <ReturnValue>k__BackingField;
    // 0x06000007  slot 65535  RVA 0x03E1FC54
    public void .ctor(bool returnValue);
  }
}

namespace System.Diagnostics.CodeAnalysis
{
  // token 0x02000008
  internal sealed class MaybeNullAttribute : System.Attribute
  {
    // 0x06000008  slot 65535  RVA 0x03E1EE80
    public void .ctor();
  }
}

namespace System.Diagnostics.CodeAnalysis
{
  // token 0x02000009
  internal sealed class AllowNullAttribute : System.Attribute
  {
    // 0x06000009  slot 65535  RVA 0x02E25540
    public void .ctor();
  }
}

namespace Newtonsoft.Json
{
  // token 0x0200000A
  public sealed enum ConstructorHandling
  {
    // 0x04000004
    int value__;
    // 0x04000005
    Newtonsoft.Json.ConstructorHandling Default;
    // 0x04000006
    Newtonsoft.Json.ConstructorHandling AllowNonPublicDefaultConstructor;
  }
}

namespace Newtonsoft.Json
{
  // token 0x0200000B
  public sealed enum DateFormatHandling
  {
    // 0x04000007
    int value__;
    // 0x04000008
    Newtonsoft.Json.DateFormatHandling IsoDateFormat;
    // 0x04000009
    Newtonsoft.Json.DateFormatHandling MicrosoftDateFormat;
  }
}

namespace Newtonsoft.Json
{
  // token 0x0200000C
  public sealed enum DateParseHandling
  {
    // 0x0400000A
    int value__;
    // 0x0400000B
    Newtonsoft.Json.DateParseHandling None;
    // 0x0400000C
    Newtonsoft.Json.DateParseHandling DateTime;
    // 0x0400000D
    Newtonsoft.Json.DateParseHandling DateTimeOffset;
  }
}

namespace Newtonsoft.Json
{
  // token 0x0200000D
  public sealed enum DateTimeZoneHandling
  {
    // 0x0400000E
    int value__;
    // 0x0400000F
    Newtonsoft.Json.DateTimeZoneHandling Local;
    // 0x04000010
    Newtonsoft.Json.DateTimeZoneHandling Utc;
    // 0x04000011
    Newtonsoft.Json.DateTimeZoneHandling Unspecified;
    // 0x04000012
    Newtonsoft.Json.DateTimeZoneHandling RoundtripKind;
  }
}

  // token 0x0200000F
  private class Entry
  {
    // 0x04000017
    string Value;
    // 0x04000018
    int HashCode;
    // 0x04000019
    Entry Next;
    // 0x06000011  slot 65535  RVA 0x043240B0
    internal void .ctor(string value, int hashCode, Entry next);
  }

namespace Newtonsoft.Json
{
  // token 0x0200000E
  public class DefaultJsonNameTable : Newtonsoft.Json.JsonNameTable
  {
    // 0x04000013
    int HashCodeRandomizer;
    // 0x04000014
    int _count;
    // 0x04000015
    Entry[] _entries;
    // 0x04000016
    int _mask;
    // 0x0600000A  slot 65535  RVA 0x02E397C0
    private static void .cctor();
    // 0x0600000B  slot 65535  RVA 0x02E31B44
    public void .ctor();
    // 0x0600000C  slot 4  RVA 0x02E39814
    public virtual string Get(char[] key, int start, int length);
    // 0x0600000D  slot 65535  RVA 0x02E38880
    public string Add(string key);
    // 0x0600000E  slot 65535  RVA 0x02E39A7C
    private string AddEntry(string str, int hashCode);
    // 0x0600000F  slot 65535  RVA 0x02E39BA0
    private void Grow();
    // 0x06000010  slot 65535  RVA 0x02E399BC
    private static bool TextEquals(string str1, char[] str2, int str2Start, int str2Length);
  }
}

namespace Newtonsoft.Json
{
  // token 0x02000010
  public sealed enum DefaultValueHandling
  {
    // 0x0400001A
    int value__;
    // 0x0400001B
    Newtonsoft.Json.DefaultValueHandling Include;
    // 0x0400001C
    Newtonsoft.Json.DefaultValueHandling Ignore;
    // 0x0400001D
    Newtonsoft.Json.DefaultValueHandling Populate;
    // 0x0400001E
    Newtonsoft.Json.DefaultValueHandling IgnoreAndPopulate;
  }
}

namespace Newtonsoft.Json
{
  // token 0x02000011
  public sealed enum FloatFormatHandling
  {
    // 0x0400001F
    int value__;
    // 0x04000020
    Newtonsoft.Json.FloatFormatHandling String;
    // 0x04000021
    Newtonsoft.Json.FloatFormatHandling Symbol;
    // 0x04000022
    Newtonsoft.Json.FloatFormatHandling DefaultValue;
  }
}

namespace Newtonsoft.Json
{
  // token 0x02000012
  public sealed enum FloatParseHandling
  {
    // 0x04000023
    int value__;
    // 0x04000024
    Newtonsoft.Json.FloatParseHandling Double;
    // 0x04000025
    Newtonsoft.Json.FloatParseHandling Decimal;
  }
}

namespace Newtonsoft.Json
{
  // token 0x02000013
  public sealed enum Formatting
  {
    // 0x04000026
    int value__;
    // 0x04000027
    Newtonsoft.Json.Formatting None;
    // 0x04000028
    Newtonsoft.Json.Formatting Indented;
  }
}

namespace Newtonsoft.Json
{
  // token 0x02000014
  public interface IArrayPool`1
  {
    // 0x06000012  slot 0  no body
    public virtual T[] Rent(int minimumLength);
    // 0x06000013  slot 1  no body
    public virtual void Return(T[] array);
  }
}

namespace Newtonsoft.Json
{
  // token 0x02000015
  public interface IJsonLineInfo
  {
    // 0x06000014  slot 0  no body
    public virtual bool HasLineInfo();
    // 0x06000015  slot 1  no body
    public virtual int get_LineNumber();
    // 0x06000016  slot 2  no body
    public virtual int get_LinePosition();
    // 0x17000001
    public T LineNumber { get; set; }
    // 0x17000002
    public T LinePosition { get; set; }
  }
}

namespace Newtonsoft.Json
{
  // token 0x02000016
  public sealed class JsonArrayAttribute : Newtonsoft.Json.JsonContainerAttribute
  {
  }
}

namespace Newtonsoft.Json
{
  // token 0x02000017
  public sealed class JsonConstructorAttribute : System.Attribute
  {
  }
}

namespace Newtonsoft.Json
{
  // token 0x02000018
  public interface JsonContainerAttribute : System.Attribute
  {
    // 0x04000029
    System.Type <ItemConverterType>k__BackingField;
    // 0x0400002A
    object[] <ItemConverterParameters>k__BackingField;
    // 0x0400002B
    Newtonsoft.Json.Serialization.NamingStrategy <NamingStrategyInstance>k__BackingField;
    // 0x0400002C
    System.Nullable<bool> _isReference;
    // 0x0400002D
    System.Nullable<bool> _itemIsReference;
    // 0x0400002E
    System.Nullable<Newtonsoft.Json.ReferenceLoopHandling> _itemReferenceLoopHandling;
    // 0x0400002F
    System.Nullable<Newtonsoft.Json.TypeNameHandling> _itemTypeNameHandling;
    // 0x04000030
    System.Type _namingStrategyType;
    // 0x04000031
    object[] _namingStrategyParameters;
    // 0x06000017  slot 65535  RVA 0x032FC644
    public System.Type get_ItemConverterType();
    // 0x06000018  slot 65535  RVA 0x032FC64C
    public object[] get_ItemConverterParameters();
    // 0x06000019  slot 65535  RVA 0x032FC654
    public System.Type get_NamingStrategyType();
    // 0x0600001A  slot 65535  RVA 0x032FC65C
    public object[] get_NamingStrategyParameters();
    // 0x0600001B  slot 65535  RVA 0x032FC664
    internal Newtonsoft.Json.Serialization.NamingStrategy get_NamingStrategyInstance();
    // 0x0600001C  slot 65535  RVA 0x032FC66C
    internal void set_NamingStrategyInstance(Newtonsoft.Json.Serialization.NamingStrategy value);
    // 0x17000003
    public T ItemConverterType { get; set; }
    // 0x17000004
    public T ItemConverterParameters { get; set; }
    // 0x17000005
    public T NamingStrategyType { get; set; }
    // 0x17000006
    public T NamingStrategyParameters { get; set; }
    // 0x17000007
    public T NamingStrategyInstance { get; set; }
  }
}

namespace Newtonsoft.Json
{
  // token 0x02000019
  public sealed interface JsonConvert
  {
    // 0x04000032
    System.Func<Newtonsoft.Json.JsonSerializerSettings> <DefaultSettings>k__BackingField;
    // 0x04000033
    string True;
    // 0x04000034
    string False;
    // 0x04000035
    string Null;
    // 0x04000036
    string Undefined;
    // 0x04000037
    string PositiveInfinity;
    // 0x04000038
    string NegativeInfinity;
    // 0x04000039
    string NaN;
    // 0x0600001D  slot 65535  RVA 0x032FD2D4
    public static System.Func<Newtonsoft.Json.JsonSerializerSettings> get_DefaultSettings();
    // 0x0600001E  slot 65535  RVA 0x032FD338
    public static string ToString(bool value);
    // 0x0600001F  slot 65535  RVA 0x032FD3C8
    public static string ToString(char value);
    // 0x06000020  slot 65535  RVA 0x032FD4CC
    internal static string ToString(float value, Newtonsoft.Json.FloatFormatHandling floatFormatHandling, char quoteChar, bool nullable);
    // 0x06000021  slot 65535  RVA 0x032FD6F4
    private static string EnsureFloatFormat(double value, string text, Newtonsoft.Json.FloatFormatHandling floatFormatHandling, char quoteChar, bool nullable);
    // 0x06000022  slot 65535  RVA 0x032FD84C
    internal static string ToString(double value, Newtonsoft.Json.FloatFormatHandling floatFormatHandling, char quoteChar, bool nullable);
    // 0x06000023  slot 65535  RVA 0x032FD5D0
    private static string EnsureDecimalPlace(double value, string text);
    // 0x06000024  slot 65535  RVA 0x032FD94C
    private static string EnsureDecimalPlace(string text);
    // 0x06000025  slot 65535  RVA 0x032FD9CC
    public static string ToString(System.Decimal value);
    // 0x06000026  slot 65535  RVA 0x032FD468
    public static string ToString(string value);
    // 0x06000027  slot 65535  RVA 0x032FDA88
    public static string ToString(string value, char delimiter);
    // 0x06000028  slot 65535  RVA 0x032FDAFC
    public static string ToString(string value, char delimiter, Newtonsoft.Json.StringEscapeHandling stringEscapeHandling);
    // 0x06000029  slot 65535  RVA 0x032FDBE8
    public static string SerializeObject(object value);
    // 0x0600002A  slot 65535  RVA 0x032FDCDC
    public static string SerializeObject(object value, Newtonsoft.Json.JsonConverter[] converters);
    // 0x0600002B  slot 65535  RVA 0x032FDC50
    public static string SerializeObject(object value, System.Type type, Newtonsoft.Json.JsonSerializerSettings settings);
    // 0x0600002C  slot 65535  RVA 0x032FDD98
    private static string SerializeObjectInternal(object value, System.Type type, Newtonsoft.Json.JsonSerializer jsonSerializer);
    // 0x0600002D  slot 65535  no body
    public static T DeserializeObject(string value);
    // 0x0600002E  slot 65535  no body
    public static T DeserializeObject(string value, Newtonsoft.Json.JsonSerializerSettings settings);
    // 0x0600002F  slot 65535  RVA 0x032FDFF4
    public static object DeserializeObject(string value, System.Type type, Newtonsoft.Json.JsonSerializerSettings settings);
    // 0x06000030  slot 65535  RVA 0x032FE1F4
    private static void .cctor();
    // 0x17000008
    public T DefaultSettings { get; set; }
  }
}

namespace Newtonsoft.Json
{
  // token 0x0200001A
  public interface JsonConverter
  {
    // 0x06000031  slot 4  no body
    public virtual void WriteJson(Newtonsoft.Json.JsonWriter writer, object value, Newtonsoft.Json.JsonSerializer serializer);
    // 0x06000032  slot 5  no body
    public virtual object ReadJson(Newtonsoft.Json.JsonReader reader, System.Type objectType, object existingValue, Newtonsoft.Json.JsonSerializer serializer);
    // 0x06000033  slot 6  no body
    public virtual bool CanConvert(System.Type objectType);
    // 0x06000034  slot 7  RVA 0x032FE318
    public virtual bool get_CanRead();
    // 0x06000035  slot 8  RVA 0x032FE320
    public virtual bool get_CanWrite();
    // 0x06000036  slot 65535  RVA 0x032FE328
    protected void .ctor();
    // 0x17000009
    public T CanRead { get; set; }
    // 0x1700000A
    public T CanWrite { get; set; }
  }
}

namespace Newtonsoft.Json
{
  // token 0x0200001B
  public interface JsonConverter`1 : Newtonsoft.Json.JsonConverter
  {
    // 0x06000037  slot 4  no body
    public virtual sealed void WriteJson(Newtonsoft.Json.JsonWriter writer, object value, Newtonsoft.Json.JsonSerializer serializer);
    // 0x06000038  slot 9  no body
    public virtual void WriteJson(Newtonsoft.Json.JsonWriter writer, T value, Newtonsoft.Json.JsonSerializer serializer);
    // 0x06000039  slot 5  no body
    public virtual sealed object ReadJson(Newtonsoft.Json.JsonReader reader, System.Type objectType, object existingValue, Newtonsoft.Json.JsonSerializer serializer);
    // 0x0600003A  slot 10  no body
    public virtual T ReadJson(Newtonsoft.Json.JsonReader reader, System.Type objectType, T existingValue, bool hasExistingValue, Newtonsoft.Json.JsonSerializer serializer);
    // 0x0600003B  slot 6  no body
    public virtual sealed bool CanConvert(System.Type objectType);
    // 0x0600003C  slot 65535  no body
    protected void .ctor();
  }
}

namespace Newtonsoft.Json
{
  // token 0x0200001C
  public sealed class JsonConverterAttribute : System.Attribute
  {
    // 0x0400003A
    System.Type _converterType;
    // 0x0400003B
    object[] <ConverterParameters>k__BackingField;
    // 0x0600003D  slot 65535  RVA 0x032FE330
    public System.Type get_ConverterType();
    // 0x0600003E  slot 65535  RVA 0x032FE338
    public object[] get_ConverterParameters();
    // 0x1700000B
    public T ConverterType { get; set; }
    // 0x1700000C
    public T ConverterParameters { get; set; }
  }
}

namespace Newtonsoft.Json
{
  // token 0x0200001D
  public class JsonConverterCollection : System.Collections.ObjectModel.Collection<Newtonsoft.Json.JsonConverter>
  {
    // 0x0600003F  slot 65535  RVA 0x032FE340
    public void .ctor();
  }
}

namespace Newtonsoft.Json
{
  // token 0x0200001E
  public sealed class JsonDictionaryAttribute : Newtonsoft.Json.JsonContainerAttribute
  {
  }
}

namespace Newtonsoft.Json
{
  // token 0x0200001F
  public class JsonException : System.Exception
  {
    // 0x06000040  slot 65535  RVA 0x032FFB98
    public void .ctor();
    // 0x06000041  slot 65535  RVA 0x032EABA4
    public void .ctor(string message);
    // 0x06000042  slot 65535  RVA 0x032FFBFC
    public void .ctor(string message, System.Exception innerException);
    // 0x06000043  slot 65535  RVA 0x032FFC78
    public void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
  }
}

namespace Newtonsoft.Json
{
  // token 0x02000020
  public class JsonExtensionDataAttribute : System.Attribute
  {
    // 0x0400003C
    bool <WriteData>k__BackingField;
    // 0x0400003D
    bool <ReadData>k__BackingField;
    // 0x06000044  slot 65535  RVA 0x032FFD04
    public bool get_WriteData();
    // 0x06000045  slot 65535  RVA 0x032FFD0C
    public bool get_ReadData();
    // 0x1700000D
    public T WriteData { get; set; }
    // 0x1700000E
    public T ReadData { get; set; }
  }
}

namespace Newtonsoft.Json
{
  // token 0x02000021
  public sealed class JsonIgnoreAttribute : System.Attribute
  {
  }
}

namespace Newtonsoft.Json
{
  // token 0x02000022
  public interface JsonNameTable
  {
    // 0x06000046  slot 4  no body
    public virtual string Get(char[] key, int start, int length);
    // 0x06000047  slot 65535  RVA 0x03300120
    protected void .ctor();
  }
}

namespace Newtonsoft.Json
{
  // token 0x02000023
  public sealed class JsonObjectAttribute : Newtonsoft.Json.JsonContainerAttribute
  {
    // 0x0400003E
    Newtonsoft.Json.MemberSerialization _memberSerialization;
    // 0x0400003F
    System.Nullable<Newtonsoft.Json.MissingMemberHandling> _missingMemberHandling;
    // 0x04000040
    System.Nullable<Newtonsoft.Json.Required> _itemRequired;
    // 0x04000041
    System.Nullable<Newtonsoft.Json.NullValueHandling> _itemNullValueHandling;
    // 0x06000048  slot 65535  RVA 0x03300128
    public Newtonsoft.Json.MemberSerialization get_MemberSerialization();
    // 0x1700000F
    public T MemberSerialization { get; set; }
  }
}

namespace Newtonsoft.Json
{
  // token 0x02000024
  internal sealed enum JsonContainerType
  {
    // 0x04000042
    int value__;
    // 0x04000043
    Newtonsoft.Json.JsonContainerType None;
    // 0x04000044
    Newtonsoft.Json.JsonContainerType Object;
    // 0x04000045
    Newtonsoft.Json.JsonContainerType Array;
    // 0x04000046
    Newtonsoft.Json.JsonContainerType Constructor;
  }
}

namespace Newtonsoft.Json
{
  // token 0x02000025
  internal sealed struct JsonPosition
  {
    // 0x04000047
    char[] SpecialCharacters;
    // 0x04000048
    Newtonsoft.Json.JsonContainerType Type;
    // 0x04000049
    int Position;
    // 0x0400004A
    string PropertyName;
    // 0x0400004B
    bool HasIndex;
    // 0x06000049  slot 65535  RVA 0x032EC418
    public void .ctor(Newtonsoft.Json.JsonContainerType type);
    // 0x0600004A  slot 65535  RVA 0x033008C8
    internal int CalculateLength();
    // 0x0600004B  slot 65535  RVA 0x03300968
    internal void WriteTo(System.Text.StringBuilder sb, System.IO.StringWriter writer, char[] buffer);
    // 0x0600004C  slot 65535  RVA 0x033008B8
    internal static bool TypeHasIndex(Newtonsoft.Json.JsonContainerType type);
    // 0x0600004D  slot 65535  RVA 0x032EC4A0
    internal static string BuildPath(System.Collections.Generic.List<Newtonsoft.Json.JsonPosition> positions, System.Nullable<Newtonsoft.Json.JsonPosition> currentPosition);
    // 0x0600004E  slot 65535  RVA 0x03300B94
    internal static string FormatMessage(Newtonsoft.Json.IJsonLineInfo lineInfo, string path, string message);
    // 0x0600004F  slot 65535  RVA 0x03300EEC
    private static void .cctor();
  }
}

namespace Newtonsoft.Json
{
  // token 0x02000026
  public sealed class JsonPropertyAttribute : System.Attribute
  {
    // 0x0400004C
    System.Nullable<Newtonsoft.Json.NullValueHandling> _nullValueHandling;
    // 0x0400004D
    System.Nullable<Newtonsoft.Json.DefaultValueHandling> _defaultValueHandling;
    // 0x0400004E
    System.Nullable<Newtonsoft.Json.ReferenceLoopHandling> _referenceLoopHandling;
    // 0x0400004F
    System.Nullable<Newtonsoft.Json.ObjectCreationHandling> _objectCreationHandling;
    // 0x04000050
    System.Nullable<Newtonsoft.Json.TypeNameHandling> _typeNameHandling;
    // 0x04000051
    System.Nullable<bool> _isReference;
    // 0x04000052
    System.Nullable<int> _order;
    // 0x04000053
    System.Nullable<Newtonsoft.Json.Required> _required;
    // 0x04000054
    System.Nullable<bool> _itemIsReference;
    // 0x04000055
    System.Nullable<Newtonsoft.Json.ReferenceLoopHandling> _itemReferenceLoopHandling;
    // 0x04000056
    System.Nullable<Newtonsoft.Json.TypeNameHandling> _itemTypeNameHandling;
    // 0x04000057
    System.Type <ItemConverterType>k__BackingField;
    // 0x04000058
    object[] <ItemConverterParameters>k__BackingField;
    // 0x04000059
    System.Type <NamingStrategyType>k__BackingField;
    // 0x0400005A
    object[] <NamingStrategyParameters>k__BackingField;
    // 0x0400005B
    string <PropertyName>k__BackingField;
    // 0x06000050  slot 65535  RVA 0x035260B8
    public System.Type get_ItemConverterType();
    // 0x06000051  slot 65535  RVA 0x035260C0
    public object[] get_ItemConverterParameters();
    // 0x06000052  slot 65535  RVA 0x035260C8
    public System.Type get_NamingStrategyType();
    // 0x06000053  slot 65535  RVA 0x035260D0
    public object[] get_NamingStrategyParameters();
    // 0x06000054  slot 65535  RVA 0x035260D8
    public string get_PropertyName();
    // 0x17000010
    public T ItemConverterType { get; set; }
    // 0x17000011
    public T ItemConverterParameters { get; set; }
    // 0x17000012
    public T NamingStrategyType { get; set; }
    // 0x17000013
    public T NamingStrategyParameters { get; set; }
    // 0x17000014
    public T PropertyName { get; set; }
  }
}

  // token 0x02000028
  protected sealed enum State
  {
    // 0x0400006B
    int value__;
    // 0x0400006C
    State Start;
    // 0x0400006D
    State Complete;
    // 0x0400006E
    State Property;
    // 0x0400006F
    State ObjectStart;
    // 0x04000070
    State Object;
    // 0x04000071
    State ArrayStart;
    // 0x04000072
    State Array;
    // 0x04000073
    State Closed;
    // 0x04000074
    State PostValue;
    // 0x04000075
    State ConstructorStart;
    // 0x04000076
    State Constructor;
    // 0x04000077
    State Error;
    // 0x04000078
    State Finished;
  }

namespace Newtonsoft.Json
{
  // token 0x02000027
  public interface JsonReader
  {
    // 0x0400005C
    Newtonsoft.Json.JsonToken _tokenType;
    // 0x0400005D
    object _value;
    // 0x0400005E
    char _quoteChar;
    // 0x0400005F
    State _currentState;
    // 0x04000060
    Newtonsoft.Json.JsonPosition _currentPosition;
    // 0x04000061
    System.Globalization.CultureInfo _culture;
    // 0x04000062
    Newtonsoft.Json.DateTimeZoneHandling _dateTimeZoneHandling;
    // 0x04000063
    System.Nullable<int> _maxDepth;
    // 0x04000064
    bool _hasExceededMaxDepth;
    // 0x04000065
    Newtonsoft.Json.DateParseHandling _dateParseHandling;
    // 0x04000066
    Newtonsoft.Json.FloatParseHandling _floatParseHandling;
    // 0x04000067
    string _dateFormatString;
    // 0x04000068
    System.Collections.Generic.List<Newtonsoft.Json.JsonPosition> _stack;
    // 0x04000069
    bool <CloseInput>k__BackingField;
    // 0x0400006A
    bool <SupportMultipleContent>k__BackingField;
    // 0x06000055  slot 65535  RVA 0x03526770
    protected State get_CurrentState();
    // 0x06000056  slot 65535  RVA 0x03526778
    public bool get_CloseInput();
    // 0x06000057  slot 65535  RVA 0x03526780
    public void set_CloseInput(bool value);
    // 0x06000058  slot 65535  RVA 0x0352678C
    public bool get_SupportMultipleContent();
    // 0x06000059  slot 65535  RVA 0x03526794
    public void set_SupportMultipleContent(bool value);
    // 0x0600005A  slot 65535  RVA 0x035267A0
    public Newtonsoft.Json.DateTimeZoneHandling get_DateTimeZoneHandling();
    // 0x0600005B  slot 65535  RVA 0x035267A8
    public void set_DateTimeZoneHandling(Newtonsoft.Json.DateTimeZoneHandling value);
    // 0x0600005C  slot 65535  RVA 0x0352680C
    public Newtonsoft.Json.DateParseHandling get_DateParseHandling();
    // 0x0600005D  slot 65535  RVA 0x03526814
    public void set_DateParseHandling(Newtonsoft.Json.DateParseHandling value);
    // 0x0600005E  slot 65535  RVA 0x03526878
    public Newtonsoft.Json.FloatParseHandling get_FloatParseHandling();
    // 0x0600005F  slot 65535  RVA 0x03526880
    public void set_FloatParseHandling(Newtonsoft.Json.FloatParseHandling value);
    // 0x06000060  slot 65535  RVA 0x035268E4
    public string get_DateFormatString();
    // 0x06000061  slot 65535  RVA 0x035268EC
    public void set_DateFormatString(string value);
    // 0x06000062  slot 65535  RVA 0x035268F4
    public System.Nullable<int> get_MaxDepth();
    // 0x06000063  slot 65535  RVA 0x035268FC
    public void set_MaxDepth(System.Nullable<int> value);
    // 0x06000064  slot 5  RVA 0x035269C0
    public virtual Newtonsoft.Json.JsonToken get_TokenType();
    // 0x06000065  slot 6  RVA 0x035269C8
    public virtual object get_Value();
    // 0x06000066  slot 7  RVA 0x035269D0
    public virtual System.Type get_ValueType();
    // 0x06000067  slot 8  RVA 0x035269E4
    public virtual int get_Depth();
    // 0x06000068  slot 9  RVA 0x03526A64
    public virtual string get_Path();
    // 0x06000069  slot 65535  RVA 0x03526B94
    public System.Globalization.CultureInfo get_Culture();
    // 0x0600006A  slot 65535  RVA 0x03526C08
    public void set_Culture(System.Globalization.CultureInfo value);
    // 0x0600006B  slot 65535  RVA 0x03526C10
    internal Newtonsoft.Json.JsonPosition GetPosition(int depth);
    // 0x0600006C  slot 65535  RVA 0x03526CB4
    protected void .ctor();
    // 0x0600006D  slot 65535  RVA 0x03526CF8
    private void Push(Newtonsoft.Json.JsonContainerType value);
    // 0x0600006E  slot 65535  RVA 0x03526F80
    private Newtonsoft.Json.JsonContainerType Pop();
    // 0x0600006F  slot 65535  RVA 0x03527080
    private Newtonsoft.Json.JsonContainerType Peek();
    // 0x06000070  slot 10  no body
    public virtual bool Read();
    // 0x06000071  slot 11  RVA 0x03527088
    public virtual System.Nullable<int> ReadAsInt32();
    // 0x06000072  slot 65535  RVA 0x03527704
    internal System.Nullable<int> ReadInt32String(string s);
    // 0x06000073  slot 12  RVA 0x03527950
    public virtual string ReadAsString();
    // 0x06000074  slot 13  RVA 0x03527C2C
    public virtual byte[] ReadAsBytes();
    // 0x06000075  slot 65535  RVA 0x035282E0
    internal byte[] ReadArrayIntoByteArray();
    // 0x06000076  slot 65535  RVA 0x03528430
    private bool ReadArrayElementIntoByteArrayReportDone(System.Collections.Generic.List<byte> buffer);
    // 0x06000077  slot 14  RVA 0x03528628
    public virtual System.Nullable<double> ReadAsDouble();
    // 0x06000078  slot 65535  RVA 0x0352896C
    internal System.Nullable<double> ReadDoubleString(string s);
    // 0x06000079  slot 15  RVA 0x03528BD0
    public virtual System.Nullable<bool> ReadAsBoolean();
    // 0x0600007A  slot 65535  RVA 0x03528F40
    internal System.Nullable<bool> ReadBooleanString(string s);
    // 0x0600007B  slot 16  RVA 0x03529194
    public virtual System.Nullable<System.Decimal> ReadAsDecimal();
    // 0x0600007C  slot 65535  RVA 0x03529600
    internal System.Nullable<System.Decimal> ReadDecimalString(string s);
    // 0x0600007D  slot 17  RVA 0x035298E0
    public virtual System.Nullable<System.DateTime> ReadAsDateTime();
    // 0x0600007E  slot 65535  RVA 0x03529BA4
    internal System.Nullable<System.DateTime> ReadDateTimeString(string s);
    // 0x0600007F  slot 18  RVA 0x03529E9C
    public virtual System.Nullable<System.DateTimeOffset> ReadAsDateTimeOffset();
    // 0x06000080  slot 65535  RVA 0x0352A168
    internal System.Nullable<System.DateTimeOffset> ReadDateTimeOffsetString(string s);
    // 0x06000081  slot 65535  RVA 0x03528290
    internal void ReaderReadAndAssert();
    // 0x06000082  slot 65535  RVA 0x0352A450
    internal Newtonsoft.Json.JsonReaderException CreateUnexpectedEndException();
    // 0x06000083  slot 65535  RVA 0x03528098
    internal void ReadIntoWrappedTypeObject();
    // 0x06000084  slot 65535  RVA 0x0352A4A0
    public void Skip();
    // 0x06000085  slot 65535  RVA 0x03528424
    protected void SetToken(Newtonsoft.Json.JsonToken newToken);
    // 0x06000086  slot 65535  RVA 0x0352A53C
    protected void SetToken(Newtonsoft.Json.JsonToken newToken, object value);
    // 0x06000087  slot 65535  RVA 0x035275B0
    protected void SetToken(Newtonsoft.Json.JsonToken newToken, object value, bool updateIndex);
    // 0x06000088  slot 65535  RVA 0x0352A674
    internal void SetPostValueState(bool updateIndex);
    // 0x06000089  slot 65535  RVA 0x03526F60
    private void UpdateScopeWithFinishedValue();
    // 0x0600008A  slot 65535  RVA 0x0352A544
    private void ValidateEnd(Newtonsoft.Json.JsonToken endToken);
    // 0x0600008B  slot 65535  RVA 0x0352A7A8
    protected void SetStateBasedOnCurrent();
    // 0x0600008C  slot 65535  RVA 0x0352A6B0
    private void SetFinished();
    // 0x0600008D  slot 65535  RVA 0x0352A6D8
    private Newtonsoft.Json.JsonContainerType GetTypeForCloseToken(Newtonsoft.Json.JsonToken token);
    // 0x0600008E  slot 4  RVA 0x0352A8B8
    private virtual sealed void System.IDisposable.Dispose();
    // 0x0600008F  slot 19  RVA 0x0352A934
    protected virtual void Dispose(bool disposing);
    // 0x06000090  slot 20  RVA 0x0352A958
    public virtual void Close();
    // 0x06000091  slot 65535  RVA 0x0352A96C
    internal void ReadAndAssert();
    // 0x06000092  slot 65535  RVA 0x0352A9D4
    internal void ReadForTypeAndAssert(Newtonsoft.Json.Serialization.JsonContract contract, bool hasConverter);
    // 0x06000093  slot 65535  RVA 0x0352AA30
    internal bool ReadForType(Newtonsoft.Json.Serialization.JsonContract contract, bool hasConverter);
    // 0x06000094  slot 65535  RVA 0x0352ACE0
    internal bool ReadAndMoveToContent();
    // 0x06000095  slot 65535  RVA 0x0352AD20
    internal bool MoveToContent();
    // 0x06000096  slot 65535  RVA 0x035274B0
    private Newtonsoft.Json.JsonToken GetContentToken();
    // 0x17000015
    public T CurrentState { get; set; }
    // 0x17000016
    public T CloseInput { get; set; }
    // 0x17000017
    public T SupportMultipleContent { get; set; }
    // 0x17000018
    public T DateTimeZoneHandling { get; set; }
    // 0x17000019
    public T DateParseHandling { get; set; }
    // 0x1700001A
    public T FloatParseHandling { get; set; }
    // 0x1700001B
    public T DateFormatString { get; set; }
    // 0x1700001C
    public ArrayType MaxDepth { get; set; }
    // 0x1700001D
    public ReturnType TokenType { get; set; }
    // 0x1700001E
    public ReturnType Value { get; set; }
    // 0x1700001F
    public FieldType ValueType { get; set; }
    // 0x17000020
    public FieldType Depth { get; set; }
    // 0x17000021
    public FieldType Path { get; set; }
    // 0x17000022
    public FieldType Culture { get; set; }
  }
}

namespace Newtonsoft.Json
{
  // token 0x02000029
  public class JsonReaderException : Newtonsoft.Json.JsonException
  {
    // 0x04000079
    int <LineNumber>k__BackingField;
    // 0x0400007A
    int <LinePosition>k__BackingField;
    // 0x0400007B
    string <Path>k__BackingField;
    // 0x06000097  slot 65535  RVA 0x0352AD84
    public void .ctor();
    // 0x06000098  slot 65535  RVA 0x0352AD8C
    public void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x06000099  slot 65535  RVA 0x0352AD94
    public void .ctor(string message, string path, int lineNumber, int linePosition, System.Exception innerException);
    // 0x0600009A  slot 65535  RVA 0x03526F78
    internal static Newtonsoft.Json.JsonReaderException Create(Newtonsoft.Json.JsonReader reader, string message);
    // 0x0600009B  slot 65535  RVA 0x03527528
    internal static Newtonsoft.Json.JsonReaderException Create(Newtonsoft.Json.JsonReader reader, string message, System.Exception ex);
    // 0x0600009C  slot 65535  RVA 0x0352ADD8
    internal static Newtonsoft.Json.JsonReaderException Create(Newtonsoft.Json.IJsonLineInfo lineInfo, string path, string message, System.Exception ex);
  }
}

namespace Newtonsoft.Json
{
  // token 0x0200002A
  public sealed class JsonRequiredAttribute : System.Attribute
  {
  }
}

namespace Newtonsoft.Json
{
  // token 0x0200002B
  public class JsonSerializationException : Newtonsoft.Json.JsonException
  {
    // 0x0400007C
    int <LineNumber>k__BackingField;
    // 0x0400007D
    int <LinePosition>k__BackingField;
    // 0x0400007E
    string <Path>k__BackingField;
    // 0x0600009D  slot 65535  RVA 0x0352AFFC
    public void .ctor();
    // 0x0600009E  slot 65535  RVA 0x03526548
    public void .ctor(string message);
    // 0x0600009F  slot 65535  RVA 0x0352B004
    public void .ctor(string message, System.Exception innerException);
    // 0x060000A0  slot 65535  RVA 0x0352B00C
    public void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x060000A1  slot 65535  RVA 0x0352B014
    public void .ctor(string message, string path, int lineNumber, int linePosition, System.Exception innerException);
    // 0x060000A2  slot 65535  RVA 0x0352A9CC
    internal static Newtonsoft.Json.JsonSerializationException Create(Newtonsoft.Json.JsonReader reader, string message);
    // 0x060000A3  slot 65535  RVA 0x0352B058
    internal static Newtonsoft.Json.JsonSerializationException Create(Newtonsoft.Json.JsonReader reader, string message, System.Exception ex);
    // 0x060000A4  slot 65535  RVA 0x0352B0E0
    internal static Newtonsoft.Json.JsonSerializationException Create(Newtonsoft.Json.IJsonLineInfo lineInfo, string path, string message, System.Exception ex);
  }
}

namespace Newtonsoft.Json
{
  // token 0x0200002C
  public class JsonSerializer
  {
    // 0x0400007F
    Newtonsoft.Json.TypeNameHandling _typeNameHandling;
    // 0x04000080
    Newtonsoft.Json.TypeNameAssemblyFormatHandling _typeNameAssemblyFormatHandling;
    // 0x04000081
    Newtonsoft.Json.PreserveReferencesHandling _preserveReferencesHandling;
    // 0x04000082
    Newtonsoft.Json.ReferenceLoopHandling _referenceLoopHandling;
    // 0x04000083
    Newtonsoft.Json.MissingMemberHandling _missingMemberHandling;
    // 0x04000084
    Newtonsoft.Json.ObjectCreationHandling _objectCreationHandling;
    // 0x04000085
    Newtonsoft.Json.NullValueHandling _nullValueHandling;
    // 0x04000086
    Newtonsoft.Json.DefaultValueHandling _defaultValueHandling;
    // 0x04000087
    Newtonsoft.Json.ConstructorHandling _constructorHandling;
    // 0x04000088
    Newtonsoft.Json.MetadataPropertyHandling _metadataPropertyHandling;
    // 0x04000089
    Newtonsoft.Json.JsonConverterCollection _converters;
    // 0x0400008A
    Newtonsoft.Json.Serialization.IContractResolver _contractResolver;
    // 0x0400008B
    Newtonsoft.Json.Serialization.ITraceWriter _traceWriter;
    // 0x0400008C
    System.Collections.IEqualityComparer _equalityComparer;
    // 0x0400008D
    Newtonsoft.Json.Serialization.ISerializationBinder _serializationBinder;
    // 0x0400008E
    System.Runtime.Serialization.StreamingContext _context;
    // 0x0400008F
    Newtonsoft.Json.Serialization.IReferenceResolver _referenceResolver;
    // 0x04000090
    System.Nullable<Newtonsoft.Json.Formatting> _formatting;
    // 0x04000091
    System.Nullable<Newtonsoft.Json.DateFormatHandling> _dateFormatHandling;
    // 0x04000092
    System.Nullable<Newtonsoft.Json.DateTimeZoneHandling> _dateTimeZoneHandling;
    // 0x04000093
    System.Nullable<Newtonsoft.Json.DateParseHandling> _dateParseHandling;
    // 0x04000094
    System.Nullable<Newtonsoft.Json.FloatFormatHandling> _floatFormatHandling;
    // 0x04000095
    System.Nullable<Newtonsoft.Json.FloatParseHandling> _floatParseHandling;
    // 0x04000096
    System.Nullable<Newtonsoft.Json.StringEscapeHandling> _stringEscapeHandling;
    // 0x04000097
    System.Globalization.CultureInfo _culture;
    // 0x04000098
    System.Nullable<int> _maxDepth;
    // 0x04000099
    bool _maxDepthSet;
    // 0x0400009A
    System.Nullable<bool> _checkAdditionalContent;
    // 0x0400009B
    string _dateFormatString;
    // 0x0400009C
    bool _dateFormatStringSet;
    // 0x0400009D
    System.EventHandler<Newtonsoft.Json.Serialization.ErrorEventArgs> Error;
    // 0x060000A5  slot 4  RVA 0x0352B304
    public virtual void add_Error(System.EventHandler<Newtonsoft.Json.Serialization.ErrorEventArgs> value);
    // 0x060000A6  slot 5  RVA 0x0352B3A4
    public virtual void remove_Error(System.EventHandler<Newtonsoft.Json.Serialization.ErrorEventArgs> value);
    // 0x060000A7  slot 6  RVA 0x0352B444
    public virtual void set_ReferenceResolver(Newtonsoft.Json.Serialization.IReferenceResolver value);
    // 0x060000A8  slot 7  RVA 0x0352B4B8
    public virtual void set_SerializationBinder(Newtonsoft.Json.Serialization.ISerializationBinder value);
    // 0x060000A9  slot 8  RVA 0x0352B52C
    public virtual Newtonsoft.Json.Serialization.ITraceWriter get_TraceWriter();
    // 0x060000AA  slot 9  RVA 0x0352B534
    public virtual void set_TraceWriter(Newtonsoft.Json.Serialization.ITraceWriter value);
    // 0x060000AB  slot 10  RVA 0x0352B53C
    public virtual void set_EqualityComparer(System.Collections.IEqualityComparer value);
    // 0x060000AC  slot 11  RVA 0x0352B544
    public virtual void set_TypeNameHandling(Newtonsoft.Json.TypeNameHandling value);
    // 0x060000AD  slot 12  RVA 0x0352B5A8
    public virtual void set_TypeNameAssemblyFormatHandling(Newtonsoft.Json.TypeNameAssemblyFormatHandling value);
    // 0x060000AE  slot 13  RVA 0x0352B60C
    public virtual void set_PreserveReferencesHandling(Newtonsoft.Json.PreserveReferencesHandling value);
    // 0x060000AF  slot 14  RVA 0x0352B670
    public virtual void set_ReferenceLoopHandling(Newtonsoft.Json.ReferenceLoopHandling value);
    // 0x060000B0  slot 15  RVA 0x0352B6D4
    public virtual void set_MissingMemberHandling(Newtonsoft.Json.MissingMemberHandling value);
    // 0x060000B1  slot 16  RVA 0x0352B738
    public virtual Newtonsoft.Json.NullValueHandling get_NullValueHandling();
    // 0x060000B2  slot 17  RVA 0x0352B740
    public virtual void set_NullValueHandling(Newtonsoft.Json.NullValueHandling value);
    // 0x060000B3  slot 18  RVA 0x0352B7A4
    public virtual void set_DefaultValueHandling(Newtonsoft.Json.DefaultValueHandling value);
    // 0x060000B4  slot 19  RVA 0x0352B808
    public virtual void set_ObjectCreationHandling(Newtonsoft.Json.ObjectCreationHandling value);
    // 0x060000B5  slot 20  RVA 0x0352B86C
    public virtual void set_ConstructorHandling(Newtonsoft.Json.ConstructorHandling value);
    // 0x060000B6  slot 21  RVA 0x0352B8D0
    public virtual Newtonsoft.Json.MetadataPropertyHandling get_MetadataPropertyHandling();
    // 0x060000B7  slot 22  RVA 0x0352B8D8
    public virtual void set_MetadataPropertyHandling(Newtonsoft.Json.MetadataPropertyHandling value);
    // 0x060000B8  slot 23  RVA 0x0352B93C
    public virtual Newtonsoft.Json.JsonConverterCollection get_Converters();
    // 0x060000B9  slot 24  RVA 0x0352B9A4
    public virtual Newtonsoft.Json.Serialization.IContractResolver get_ContractResolver();
    // 0x060000BA  slot 25  RVA 0x0352B9AC
    public virtual void set_ContractResolver(Newtonsoft.Json.Serialization.IContractResolver value);
    // 0x060000BB  slot 26  RVA 0x0352BA70
    public virtual System.Runtime.Serialization.StreamingContext get_Context();
    // 0x060000BC  slot 27  RVA 0x0352BA7C
    public virtual void set_Context(System.Runtime.Serialization.StreamingContext value);
    // 0x060000BD  slot 28  RVA 0x0352BA84
    public virtual Newtonsoft.Json.Formatting get_Formatting();
    // 0x060000BE  slot 29  RVA 0x0352BAC4
    public virtual bool get_CheckAdditionalContent();
    // 0x060000BF  slot 30  RVA 0x0352BB04
    public virtual void set_CheckAdditionalContent(bool value);
    // 0x060000C0  slot 65535  RVA 0x0352BB70
    internal bool IsCheckAdditionalContentSet();
    // 0x060000C1  slot 65535  RVA 0x0352BBB0
    public void .ctor();
    // 0x060000C2  slot 65535  RVA 0x0352BD04
    public static Newtonsoft.Json.JsonSerializer Create();
    // 0x060000C3  slot 65535  RVA 0x0352BD58
    public static Newtonsoft.Json.JsonSerializer Create(Newtonsoft.Json.JsonSerializerSettings settings);
    // 0x060000C4  slot 65535  RVA 0x0352C414
    public static Newtonsoft.Json.JsonSerializer CreateDefault();
    // 0x060000C5  slot 65535  RVA 0x0352C4D0
    public static Newtonsoft.Json.JsonSerializer CreateDefault(Newtonsoft.Json.JsonSerializerSettings settings);
    // 0x060000C6  slot 65535  RVA 0x0352BD90
    private static void ApplySerializerSettings(Newtonsoft.Json.JsonSerializer serializer, Newtonsoft.Json.JsonSerializerSettings settings);
    // 0x060000C7  slot 65535  RVA 0x0352C508
    public void Populate(Newtonsoft.Json.JsonReader reader, object target);
    // 0x060000C8  slot 31  RVA 0x0352C518
    internal abstract void PopulateInternal(Newtonsoft.Json.JsonReader reader, object target);
    // 0x060000C9  slot 65535  no body
    public T Deserialize(Newtonsoft.Json.JsonReader reader);
    // 0x060000CA  slot 65535  RVA 0x0352D368
    public object Deserialize(Newtonsoft.Json.JsonReader reader, System.Type objectType);
    // 0x060000CB  slot 32  RVA 0x0352D378
    internal abstract object DeserializeInternal(Newtonsoft.Json.JsonReader reader, System.Type objectType);
    // 0x060000CC  slot 65535  RVA 0x0352C7A4
    private void SetupReader(Newtonsoft.Json.JsonReader reader, System.Globalization.CultureInfo previousCulture, System.Nullable<Newtonsoft.Json.DateTimeZoneHandling> previousDateTimeZoneHandling, System.Nullable<Newtonsoft.Json.DateParseHandling> previousDateParseHandling, System.Nullable<Newtonsoft.Json.FloatParseHandling> previousFloatParseHandling, System.Nullable<int> previousMaxDepth, string previousDateFormatString);
    // 0x060000CD  slot 65535  RVA 0x0352D16C
    private void ResetReader(Newtonsoft.Json.JsonReader reader, System.Globalization.CultureInfo previousCulture, System.Nullable<Newtonsoft.Json.DateTimeZoneHandling> previousDateTimeZoneHandling, System.Nullable<Newtonsoft.Json.DateParseHandling> previousDateParseHandling, System.Nullable<Newtonsoft.Json.FloatParseHandling> previousFloatParseHandling, System.Nullable<int> previousMaxDepth, string previousDateFormatString);
    // 0x060000CE  slot 65535  RVA 0x0352D960
    public void Serialize(Newtonsoft.Json.JsonWriter jsonWriter, object value, System.Type objectType);
    // 0x060000CF  slot 65535  RVA 0x0352D970
    public void Serialize(Newtonsoft.Json.JsonWriter jsonWriter, object value);
    // 0x060000D0  slot 65535  RVA 0x0352CB30
    private Newtonsoft.Json.Serialization.TraceJsonReader CreateTraceJsonReader(Newtonsoft.Json.JsonReader reader);
    // 0x060000D1  slot 33  RVA 0x0352D984
    internal abstract void SerializeInternal(Newtonsoft.Json.JsonWriter jsonWriter, object value, System.Type objectType);
    // 0x060000D2  slot 65535  RVA 0x0352E218
    internal Newtonsoft.Json.Serialization.IReferenceResolver GetReferenceResolver();
    // 0x060000D3  slot 65535  RVA 0x0352E280
    internal Newtonsoft.Json.JsonConverter GetMatchingConverter(System.Type type);
    // 0x060000D4  slot 65535  RVA 0x0352E288
    internal static Newtonsoft.Json.JsonConverter GetMatchingConverter(System.Collections.Generic.IList<Newtonsoft.Json.JsonConverter> converters, System.Type objectType);
    // 0x060000D5  slot 65535  RVA 0x0352E3F8
    internal void OnError(Newtonsoft.Json.Serialization.ErrorEventArgs e);
    // 0x17000023
    public void ReferenceResolver { get; set; }
    // 0x17000024
    public void SerializationBinder { get; set; }
    // 0x17000025
    public T TraceWriter { get; set; }
    // 0x17000026
    public void EqualityComparer { get; set; }
    // 0x17000027
    public void TypeNameHandling { get; set; }
    // 0x17000028
    public void TypeNameAssemblyFormatHandling { get; set; }
    // 0x17000029
    public void PreserveReferencesHandling { get; set; }
    // 0x1700002A
    public void ReferenceLoopHandling { get; set; }
    // 0x1700002B
    public void MissingMemberHandling { get; set; }
    // 0x1700002C
    public TProcessor NullValueHandling { get; set; }
    // 0x1700002D
    public void DefaultValueHandling { get; set; }
    // 0x1700002E
    public void ObjectCreationHandling { get; set; }
    // 0x1700002F
    public void ConstructorHandling { get; set; }
    // 0x17000030
    public FieldType MetadataPropertyHandling { get; set; }
    // 0x17000031
    public FieldType Converters { get; set; }
    // 0x17000032
    public FieldType ContractResolver { get; set; }
    // 0x17000033
    public ReturnType Context { get; set; }
    // 0x17000034
    public ReturnType Formatting { get; set; }
    // 0x17000035
    public ReturnType CheckAdditionalContent { get; set; }
    // 0x14000001
    public event System.EventHandler<Newtonsoft.Json.Serialization.ErrorEventArgs> Error;
  }
}

namespace Newtonsoft.Json
{
  // token 0x0200002D
  public class JsonSerializerSettings
  {
    // 0x0400009E
    System.Runtime.Serialization.StreamingContext DefaultContext;
    // 0x0400009F
    System.Globalization.CultureInfo DefaultCulture;
    // 0x040000A0
    System.Nullable<Newtonsoft.Json.Formatting> _formatting;
    // 0x040000A1
    System.Nullable<Newtonsoft.Json.DateFormatHandling> _dateFormatHandling;
    // 0x040000A2
    System.Nullable<Newtonsoft.Json.DateTimeZoneHandling> _dateTimeZoneHandling;
    // 0x040000A3
    System.Nullable<Newtonsoft.Json.DateParseHandling> _dateParseHandling;
    // 0x040000A4
    System.Nullable<Newtonsoft.Json.FloatFormatHandling> _floatFormatHandling;
    // 0x040000A5
    System.Nullable<Newtonsoft.Json.FloatParseHandling> _floatParseHandling;
    // 0x040000A6
    System.Nullable<Newtonsoft.Json.StringEscapeHandling> _stringEscapeHandling;
    // 0x040000A7
    System.Globalization.CultureInfo _culture;
    // 0x040000A8
    System.Nullable<bool> _checkAdditionalContent;
    // 0x040000A9
    System.Nullable<int> _maxDepth;
    // 0x040000AA
    bool _maxDepthSet;
    // 0x040000AB
    string _dateFormatString;
    // 0x040000AC
    bool _dateFormatStringSet;
    // 0x040000AD
    System.Nullable<Newtonsoft.Json.TypeNameAssemblyFormatHandling> _typeNameAssemblyFormatHandling;
    // 0x040000AE
    System.Nullable<Newtonsoft.Json.DefaultValueHandling> _defaultValueHandling;
    // 0x040000AF
    System.Nullable<Newtonsoft.Json.PreserveReferencesHandling> _preserveReferencesHandling;
    // 0x040000B0
    System.Nullable<Newtonsoft.Json.NullValueHandling> _nullValueHandling;
    // 0x040000B1
    System.Nullable<Newtonsoft.Json.ObjectCreationHandling> _objectCreationHandling;
    // 0x040000B2
    System.Nullable<Newtonsoft.Json.MissingMemberHandling> _missingMemberHandling;
    // 0x040000B3
    System.Nullable<Newtonsoft.Json.ReferenceLoopHandling> _referenceLoopHandling;
    // 0x040000B4
    System.Nullable<System.Runtime.Serialization.StreamingContext> _context;
    // 0x040000B5
    System.Nullable<Newtonsoft.Json.ConstructorHandling> _constructorHandling;
    // 0x040000B6
    System.Nullable<Newtonsoft.Json.TypeNameHandling> _typeNameHandling;
    // 0x040000B7
    System.Nullable<Newtonsoft.Json.MetadataPropertyHandling> _metadataPropertyHandling;
    // 0x040000B8
    System.Collections.Generic.IList<Newtonsoft.Json.JsonConverter> <Converters>k__BackingField;
    // 0x040000B9
    Newtonsoft.Json.Serialization.IContractResolver <ContractResolver>k__BackingField;
    // 0x040000BA
    System.Collections.IEqualityComparer <EqualityComparer>k__BackingField;
    // 0x040000BB
    System.Func<Newtonsoft.Json.Serialization.IReferenceResolver> <ReferenceResolverProvider>k__BackingField;
    // 0x040000BC
    Newtonsoft.Json.Serialization.ITraceWriter <TraceWriter>k__BackingField;
    // 0x040000BD
    Newtonsoft.Json.Serialization.ISerializationBinder <SerializationBinder>k__BackingField;
    // 0x040000BE
    System.EventHandler<Newtonsoft.Json.Serialization.ErrorEventArgs> <Error>k__BackingField;
    // 0x060000D6  slot 65535  RVA 0x03E0D834
    public Newtonsoft.Json.ReferenceLoopHandling get_ReferenceLoopHandling();
    // 0x060000D7  slot 65535  RVA 0x03E0D874
    public Newtonsoft.Json.MissingMemberHandling get_MissingMemberHandling();
    // 0x060000D8  slot 65535  RVA 0x03E0D8B4
    public Newtonsoft.Json.ObjectCreationHandling get_ObjectCreationHandling();
    // 0x060000D9  slot 65535  RVA 0x03E0D8F4
    public Newtonsoft.Json.NullValueHandling get_NullValueHandling();
    // 0x060000DA  slot 65535  RVA 0x03E0D934
    public Newtonsoft.Json.DefaultValueHandling get_DefaultValueHandling();
    // 0x060000DB  slot 65535  RVA 0x03E0D974
    public System.Collections.Generic.IList<Newtonsoft.Json.JsonConverter> get_Converters();
    // 0x060000DC  slot 65535  RVA 0x03E0D97C
    public void set_Converters(System.Collections.Generic.IList<Newtonsoft.Json.JsonConverter> value);
    // 0x060000DD  slot 65535  RVA 0x03E0D984
    public Newtonsoft.Json.PreserveReferencesHandling get_PreserveReferencesHandling();
    // 0x060000DE  slot 65535  RVA 0x03E0D9C4
    public Newtonsoft.Json.TypeNameHandling get_TypeNameHandling();
    // 0x060000DF  slot 65535  RVA 0x03E0DA04
    public Newtonsoft.Json.MetadataPropertyHandling get_MetadataPropertyHandling();
    // 0x060000E0  slot 65535  RVA 0x03E0DA44
    public Newtonsoft.Json.TypeNameAssemblyFormatHandling get_TypeNameAssemblyFormatHandling();
    // 0x060000E1  slot 65535  RVA 0x03E0DA84
    public Newtonsoft.Json.ConstructorHandling get_ConstructorHandling();
    // 0x060000E2  slot 65535  RVA 0x03E0DAC4
    public Newtonsoft.Json.Serialization.IContractResolver get_ContractResolver();
    // 0x060000E3  slot 65535  RVA 0x03E0DACC
    public System.Collections.IEqualityComparer get_EqualityComparer();
    // 0x060000E4  slot 65535  RVA 0x03E0DAD4
    public System.Func<Newtonsoft.Json.Serialization.IReferenceResolver> get_ReferenceResolverProvider();
    // 0x060000E5  slot 65535  RVA 0x03E0DADC
    public Newtonsoft.Json.Serialization.ITraceWriter get_TraceWriter();
    // 0x060000E6  slot 65535  RVA 0x03E0DAE4
    public Newtonsoft.Json.Serialization.ISerializationBinder get_SerializationBinder();
    // 0x060000E7  slot 65535  RVA 0x03E0DAEC
    public System.EventHandler<Newtonsoft.Json.Serialization.ErrorEventArgs> get_Error();
    // 0x060000E8  slot 65535  RVA 0x03E0DAF4
    public System.Runtime.Serialization.StreamingContext get_Context();
    // 0x060000E9  slot 65535  RVA 0x03E0DB90
    private static void .cctor();
    // 0x060000EA  slot 65535  RVA 0x03E0DC1C
    public void .ctor();
    // 0x17000036
    public T ReferenceLoopHandling { get; set; }
    // 0x17000037
    public T MissingMemberHandling { get; set; }
    // 0x17000038
    public T ObjectCreationHandling { get; set; }
    // 0x17000039
    public T NullValueHandling { get; set; }
    // 0x1700003A
    public T DefaultValueHandling { get; set; }
    // 0x1700003B
    public T Converters { get; set; }
    // 0x1700003C
    public T PreserveReferencesHandling { get; set; }
    // 0x1700003D
    public T TypeNameHandling { get; set; }
    // 0x1700003E
    public T MetadataPropertyHandling { get; set; }
    // 0x1700003F
    public T TypeNameAssemblyFormatHandling { get; set; }
    // 0x17000040
    public T ConstructorHandling { get; set; }
    // 0x17000041
    public TProcessor ContractResolver { get; set; }
    // 0x17000042
    public ArrayType EqualityComparer { get; set; }
    // 0x17000043
    public FieldType ReferenceResolverProvider { get; set; }
    // 0x17000044
    public ReturnType TraceWriter { get; set; }
    // 0x17000045
    public ReturnType SerializationBinder { get; set; }
    // 0x17000046
    public FieldType Error { get; set; }
    // 0x17000047
    public FieldType Context { get; set; }
  }
}

namespace Newtonsoft.Json
{
  // token 0x0200002E
  public class JsonTextReader : Newtonsoft.Json.JsonReader
  {
    // 0x040000BF
    bool _safeAsync;
    // 0x040000C0
    System.IO.TextReader _reader;
    // 0x040000C1
    char[] _chars;
    // 0x040000C2
    int _charsUsed;
    // 0x040000C3
    int _charPos;
    // 0x040000C4
    int _lineStartPos;
    // 0x040000C5
    int _lineNumber;
    // 0x040000C6
    bool _isEndOfFile;
    // 0x040000C7
    Newtonsoft.Json.Utilities.StringBuffer _stringBuffer;
    // 0x040000C8
    Newtonsoft.Json.Utilities.StringReference _stringReference;
    // 0x040000C9
    Newtonsoft.Json.IArrayPool<char> _arrayPool;
    // 0x040000CA
    Newtonsoft.Json.JsonNameTable <PropertyNameTable>k__BackingField;
    // 0x060000EB  slot 65535  RVA 0x03E0DD18
    public void .ctor(System.IO.TextReader reader);
    // 0x060000EC  slot 65535  RVA 0x03E0DE34
    public Newtonsoft.Json.JsonNameTable get_PropertyNameTable();
    // 0x060000ED  slot 65535  RVA 0x03E0DE3C
    public void set_PropertyNameTable(Newtonsoft.Json.JsonNameTable value);
    // 0x060000EE  slot 65535  RVA 0x03E0DE44
    private void EnsureBufferNotEmpty();
    // 0x060000EF  slot 65535  RVA 0x03E0DE98
    private void SetNewLine(bool hasNextChar);
    // 0x060000F0  slot 65535  RVA 0x03E0DF04
    private void OnNewLine(int pos);
    // 0x060000F1  slot 65535  RVA 0x03E0DF14
    private void ParseString(char quote, Newtonsoft.Json.ReadType readType);
    // 0x060000F2  slot 65535  RVA 0x03E0E514
    private void ParseReadString(char quote, Newtonsoft.Json.ReadType readType);
    // 0x060000F3  slot 65535  RVA 0x03E0E898
    private static void BlockCopyChars(char[] src, int srcOffset, char[] dst, int dstOffset, int count);
    // 0x060000F4  slot 65535  RVA 0x03E0DF68
    private void ShiftBufferIfNeeded();
    // 0x060000F5  slot 65535  RVA 0x03E0E8AC
    private int ReadData(bool append);
    // 0x060000F6  slot 65535  RVA 0x03E0E95C
    private void PrepareBufferForReadData(bool append, int charsRequired);
    // 0x060000F7  slot 65535  RVA 0x03E0E8B8
    private int ReadData(bool append, int charsRequired);
    // 0x060000F8  slot 65535  RVA 0x03E0EB00
    private bool EnsureChars(int relativePosition, bool append);
    // 0x060000F9  slot 65535  RVA 0x03E0EB20
    private bool ReadChars(int relativePosition, bool append);
    // 0x060000FA  slot 10  RVA 0x03E0EB94
    public virtual bool Read();
    // 0x060000FB  slot 11  RVA 0x03E0FB14
    public virtual System.Nullable<int> ReadAsInt32();
    // 0x060000FC  slot 17  RVA 0x03E0FF90
    public virtual System.Nullable<System.DateTime> ReadAsDateTime();
    // 0x060000FD  slot 12  RVA 0x03E10518
    public virtual string ReadAsString();
    // 0x060000FE  slot 13  RVA 0x03E10580
    public virtual byte[] ReadAsBytes();
    // 0x060000FF  slot 65535  RVA 0x03E10018
    private object ReadStringValue(Newtonsoft.Json.ReadType readType);
    // 0x06000100  slot 65535  RVA 0x03E10EB4
    private object FinishReadQuotedStringValue(Newtonsoft.Json.ReadType readType);
    // 0x06000101  slot 65535  RVA 0x03E10BEC
    private Newtonsoft.Json.JsonReaderException CreateUnexpectedCharacterException(char c);
    // 0x06000102  slot 15  RVA 0x03E113E0
    public virtual System.Nullable<bool> ReadAsBoolean();
    // 0x06000103  slot 65535  RVA 0x03E10B7C
    private void ProcessValueComma();
    // 0x06000104  slot 65535  RVA 0x03E0FB9C
    private object ReadNumberValue(Newtonsoft.Json.ReadType readType);
    // 0x06000105  slot 65535  RVA 0x03E11960
    private object FinishReadQuotedNumber(Newtonsoft.Json.ReadType readType);
    // 0x06000106  slot 18  RVA 0x03E11AE0
    public virtual System.Nullable<System.DateTimeOffset> ReadAsDateTimeOffset();
    // 0x06000107  slot 16  RVA 0x03E11B80
    public virtual System.Nullable<System.Decimal> ReadAsDecimal();
    // 0x06000108  slot 14  RVA 0x03E11C20
    public virtual System.Nullable<double> ReadAsDouble();
    // 0x06000109  slot 65535  RVA 0x03E10A94
    private void HandleNull();
    // 0x0600010A  slot 65535  RVA 0x03E10D30
    private void ReadFinished();
    // 0x0600010B  slot 65535  RVA 0x03E10A38
    private bool ReadNullChar();
    // 0x0600010C  slot 65535  RVA 0x03E0EE00
    private void EnsureBuffer();
    // 0x0600010D  slot 65535  RVA 0x03E0E028
    private void ReadStringIntoBuffer(char quote);
    // 0x0600010E  slot 65535  RVA 0x03E11E0C
    private void FinishReadStringIntoBuffer(int charPos, int initialPosition, int lastWritePosition);
    // 0x0600010F  slot 65535  RVA 0x03E11DAC
    private void WriteCharToBuffer(char writeChar, int lastWritePosition, int writeToPosition);
    // 0x06000110  slot 65535  RVA 0x03E11EB0
    private char ConvertUnicode(bool enoughChars);
    // 0x06000111  slot 65535  RVA 0x03E11D60
    private char ParseUnicode();
    // 0x06000112  slot 65535  RVA 0x03E12044
    private void ReadNumberIntoBuffer();
    // 0x06000113  slot 65535  RVA 0x03E120DC
    private bool ReadNumberCharIntoBuffer(char currentChar, int charPos);
    // 0x06000114  slot 65535  RVA 0x03E12298
    private void ClearRecentString();
    // 0x06000115  slot 65535  RVA 0x03E0F43C
    private bool ParsePostValue(bool ignoreComments);
    // 0x06000116  slot 65535  RVA 0x03E0F298
    private bool ParseObject();
    // 0x06000117  slot 65535  RVA 0x03E122A4
    private bool ParseProperty();
    // 0x06000118  slot 65535  RVA 0x03E12530
    private bool ValidIdentifierChar(char value);
    // 0x06000119  slot 65535  RVA 0x03E125BC
    private void ParseUnquotedProperty();
    // 0x0600011A  slot 65535  RVA 0x03E126C0
    private bool ReadUnquotedPropertyReportIfDone(char currentChar, int initialPosition);
    // 0x0600011B  slot 65535  RVA 0x03E0EE58
    private bool ParseValue();
    // 0x0600011C  slot 65535  RVA 0x03E10D14
    private void ProcessLineFeed();
    // 0x0600011D  slot 65535  RVA 0x03E10CC0
    private void ProcessCarriageReturn(bool append);
    // 0x0600011E  slot 65535  RVA 0x03E0F710
    private void EatWhitespace();
    // 0x0600011F  slot 65535  RVA 0x03E12A20
    private void ParseConstructor();
    // 0x06000120  slot 65535  RVA 0x03E111A4
    private void ParseNumber(Newtonsoft.Json.ReadType readType);
    // 0x06000121  slot 65535  RVA 0x03E12E70
    private void ParseReadNumber(Newtonsoft.Json.ReadType readType, char firstChar, int initialPosition);
    // 0x06000122  slot 65535  RVA 0x03E1401C
    private Newtonsoft.Json.JsonReaderException ThrowReaderError(string message, System.Exception ex);
    // 0x06000123  slot 65535  RVA 0x03E1406C
    private static object BigIntegerParse(string number, System.Globalization.CultureInfo culture);
    // 0x06000124  slot 65535  RVA 0x03E0F840
    private void ParseComment(bool setToken);
    // 0x06000125  slot 65535  RVA 0x03E14100
    private void EndComment(bool setToken, int initialPosition, int endPosition);
    // 0x06000126  slot 65535  RVA 0x03E14148
    private bool MatchValue(string value);
    // 0x06000127  slot 65535  RVA 0x03E141A8
    private bool MatchValue(bool enoughChars, string value);
    // 0x06000128  slot 65535  RVA 0x03E11218
    private bool MatchValueWithTrailingSeparator(string value);
    // 0x06000129  slot 65535  RVA 0x03E14298
    private bool IsSeparator(char c);
    // 0x0600012A  slot 65535  RVA 0x03E12844
    private void ParseTrue();
    // 0x0600012B  slot 65535  RVA 0x03E11CA8
    private void ParseNull();
    // 0x0600012C  slot 65535  RVA 0x03E12DB8
    private void ParseUndefined();
    // 0x0600012D  slot 65535  RVA 0x03E12934
    private void ParseFalse();
    // 0x0600012E  slot 65535  RVA 0x03E1111C
    private object ParseNumberNegativeInfinity(Newtonsoft.Json.ReadType readType);
    // 0x0600012F  slot 65535  RVA 0x03E1440C
    private object ParseNumberNegativeInfinity(Newtonsoft.Json.ReadType readType, bool matched);
    // 0x06000130  slot 65535  RVA 0x03E112D0
    private object ParseNumberPositiveInfinity(Newtonsoft.Json.ReadType readType);
    // 0x06000131  slot 65535  RVA 0x03E1455C
    private object ParseNumberPositiveInfinity(Newtonsoft.Json.ReadType readType, bool matched);
    // 0x06000132  slot 65535  RVA 0x03E11358
    private object ParseNumberNaN(Newtonsoft.Json.ReadType readType);
    // 0x06000133  slot 65535  RVA 0x03E146AC
    private object ParseNumberNaN(Newtonsoft.Json.ReadType readType, bool matched);
    // 0x06000134  slot 20  RVA 0x03E147FC
    public virtual void Close();
    // 0x06000135  slot 21  RVA 0x03E14860
    public virtual sealed bool HasLineInfo();
    // 0x06000136  slot 22  RVA 0x03E14868
    public virtual sealed int get_LineNumber();
    // 0x06000137  slot 23  RVA 0x03E148BC
    public virtual sealed int get_LinePosition();
    // 0x17000048
    public T PropertyNameTable { get; set; }
    // 0x17000049
    public T LineNumber { get; set; }
    // 0x1700004A
    public T LinePosition { get; set; }
  }
}

namespace Newtonsoft.Json
{
  // token 0x0200002F
  internal sealed enum ReadType
  {
    // 0x040000CB
    int value__;
    // 0x040000CC
    Newtonsoft.Json.ReadType Read;
    // 0x040000CD
    Newtonsoft.Json.ReadType ReadAsInt32;
    // 0x040000CE
    Newtonsoft.Json.ReadType ReadAsInt64;
    // 0x040000CF
    Newtonsoft.Json.ReadType ReadAsBytes;
    // 0x040000D0
    Newtonsoft.Json.ReadType ReadAsString;
    // 0x040000D1
    Newtonsoft.Json.ReadType ReadAsDecimal;
    // 0x040000D2
    Newtonsoft.Json.ReadType ReadAsDateTime;
    // 0x040000D3
    Newtonsoft.Json.ReadType ReadAsDateTimeOffset;
    // 0x040000D4
    Newtonsoft.Json.ReadType ReadAsDouble;
    // 0x040000D5
    Newtonsoft.Json.ReadType ReadAsBoolean;
  }
}

namespace Newtonsoft.Json
{
  // token 0x02000030
  public class JsonTextWriter : Newtonsoft.Json.JsonWriter
  {
    // 0x040000D6
    bool _safeAsync;
    // 0x040000D7
    System.IO.TextWriter _writer;
    // 0x040000D8
    Newtonsoft.Json.Utilities.Base64Encoder _base64Encoder;
    // 0x040000D9
    char _indentChar;
    // 0x040000DA
    int _indentation;
    // 0x040000DB
    char _quoteChar;
    // 0x040000DC
    bool _quoteName;
    // 0x040000DD
    bool[] _charEscapeFlags;
    // 0x040000DE
    char[] _writeBuffer;
    // 0x040000DF
    Newtonsoft.Json.IArrayPool<char> _arrayPool;
    // 0x040000E0
    char[] _indentChars;
    // 0x06000138  slot 65535  RVA 0x03E148C8
    private Newtonsoft.Json.Utilities.Base64Encoder get_Base64Encoder();
    // 0x06000139  slot 65535  RVA 0x03E14940
    public char get_QuoteChar();
    // 0x0600013A  slot 65535  RVA 0x03E14948
    public void .ctor(System.IO.TextWriter textWriter);
    // 0x0600013B  slot 6  RVA 0x03E14B7C
    public virtual void Close();
    // 0x0600013C  slot 65535  RVA 0x03E14BBC
    private void CloseBufferAndWriter();
    // 0x0600013D  slot 7  RVA 0x03E14C14
    public virtual void WriteStartObject();
    // 0x0600013E  slot 9  RVA 0x03E14C9C
    public virtual void WriteStartArray();
    // 0x0600013F  slot 11  RVA 0x03E14CE0
    public virtual void WriteStartConstructor(string name);
    // 0x06000140  slot 17  RVA 0x03E14D94
    protected virtual void WriteEnd(Newtonsoft.Json.JsonToken token);
    // 0x06000141  slot 13  RVA 0x03E14ED4
    public virtual void WritePropertyName(string name);
    // 0x06000142  slot 14  RVA 0x03E1501C
    public virtual void WritePropertyName(string name, bool escape);
    // 0x06000143  slot 5  RVA 0x03E150F8
    internal abstract void OnStringEscapeHandlingChanged();
    // 0x06000144  slot 65535  RVA 0x03E14AFC
    private void UpdateCharEscapeFlags();
    // 0x06000145  slot 18  RVA 0x03E150FC
    protected virtual void WriteIndent();
    // 0x06000146  slot 65535  RVA 0x03E152B8
    private int SetIndentChars();
    // 0x06000147  slot 19  RVA 0x03E153AC
    protected virtual void WriteValueDelimiter();
    // 0x06000148  slot 20  RVA 0x03E153D4
    protected virtual void WriteIndentSpace();
    // 0x06000149  slot 65535  RVA 0x03E153FC
    private void WriteValueInternal(string value, Newtonsoft.Json.JsonToken token);
    // 0x0600014A  slot 62  RVA 0x03E15420
    public virtual void WriteValue(object value);
    // 0x0600014B  slot 21  RVA 0x03E156C0
    public virtual void WriteNull();
    // 0x0600014C  slot 22  RVA 0x03E15760
    public virtual void WriteUndefined();
    // 0x0600014D  slot 23  RVA 0x03E15800
    public virtual void WriteRaw(string json);
    // 0x0600014E  slot 25  RVA 0x03E15828
    public virtual void WriteValue(string value);
    // 0x0600014F  slot 65535  RVA 0x03E14F3C
    private void WriteEscapedString(string value, bool quote);
    // 0x06000150  slot 26  RVA 0x03E15930
    public virtual void WriteValue(int value);
    // 0x06000151  slot 27  RVA 0x03E159C8
    public virtual void WriteValue(uint value);
    // 0x06000152  slot 28  RVA 0x03E15A60
    public virtual void WriteValue(long value);
    // 0x06000153  slot 29  RVA 0x03E15AA8
    public virtual void WriteValue(ulong value);
    // 0x06000154  slot 30  RVA 0x03E15B74
    public virtual void WriteValue(float value);
    // 0x06000155  slot 47  RVA 0x03E15C44
    public virtual void WriteValue(System.Nullable<float> value);
    // 0x06000156  slot 31  RVA 0x03E15D5C
    public virtual void WriteValue(double value);
    // 0x06000157  slot 48  RVA 0x03E15E2C
    public virtual void WriteValue(System.Nullable<double> value);
    // 0x06000158  slot 32  RVA 0x03E15F48
    public virtual void WriteValue(bool value);
    // 0x06000159  slot 33  RVA 0x03E15FFC
    public virtual void WriteValue(short value);
    // 0x0600015A  slot 34  RVA 0x03E16044
    public virtual void WriteValue(ushort value);
    // 0x0600015B  slot 35  RVA 0x03E1608C
    public virtual void WriteValue(char value);
    // 0x0600015C  slot 36  RVA 0x03E16140
    public virtual void WriteValue(byte value);
    // 0x0600015D  slot 37  RVA 0x03E16188
    public virtual void WriteValue(sbyte value);
    // 0x0600015E  slot 38  RVA 0x03E161D0
    public virtual void WriteValue(System.Decimal value);
    // 0x0600015F  slot 39  RVA 0x03E1628C
    public virtual void WriteValue(System.DateTime value);
    // 0x06000160  slot 65535  RVA 0x03E16400
    private int WriteValueToBuffer(System.DateTime value);
    // 0x06000161  slot 60  RVA 0x03E16590
    public virtual void WriteValue(byte[] value);
    // 0x06000162  slot 40  RVA 0x03E1665C
    public virtual void WriteValue(System.DateTimeOffset value);
    // 0x06000163  slot 65535  RVA 0x03E16788
    private int WriteValueToBuffer(System.DateTimeOffset value);
    // 0x06000164  slot 41  RVA 0x03E168DC
    public virtual void WriteValue(System.Guid value);
    // 0x06000165  slot 42  RVA 0x03E169F4
    public virtual void WriteValue(System.TimeSpan value);
    // 0x06000166  slot 61  RVA 0x03E16AF8
    public virtual void WriteValue(System.Uri value);
    // 0x06000167  slot 63  RVA 0x03E16BD4
    public virtual void WriteComment(string text);
    // 0x06000168  slot 65535  RVA 0x03E158F4
    private void EnsureWriteBuffer();
    // 0x06000169  slot 65535  RVA 0x03E15A10
    private void WriteIntegerValue(long value);
    // 0x0600016A  slot 65535  RVA 0x03E15AF4
    private void WriteIntegerValue(ulong value, bool negative);
    // 0x0600016B  slot 65535  RVA 0x03E16CA0
    private int WriteNumberToBuffer(ulong value, bool negative);
    // 0x0600016C  slot 65535  RVA 0x03E15978
    private void WriteIntegerValue(int value);
    // 0x0600016D  slot 65535  RVA 0x03E17024
    private void WriteIntegerValue(uint value, bool negative);
    // 0x0600016E  slot 65535  RVA 0x03E16D90
    private int WriteNumberToBuffer(uint value, bool negative);
    // 0x1700004B
    public T Base64Encoder { get; set; }
    // 0x1700004C
    public T QuoteChar { get; set; }
  }
}

namespace Newtonsoft.Json
{
  // token 0x02000031
  public sealed enum JsonToken
  {
    // 0x040000E1
    int value__;
    // 0x040000E2
    Newtonsoft.Json.JsonToken None;
    // 0x040000E3
    Newtonsoft.Json.JsonToken StartObject;
    // 0x040000E4
    Newtonsoft.Json.JsonToken StartArray;
    // 0x040000E5
    Newtonsoft.Json.JsonToken StartConstructor;
    // 0x040000E6
    Newtonsoft.Json.JsonToken PropertyName;
    // 0x040000E7
    Newtonsoft.Json.JsonToken Comment;
    // 0x040000E8
    Newtonsoft.Json.JsonToken Raw;
    // 0x040000E9
    Newtonsoft.Json.JsonToken Integer;
    // 0x040000EA
    Newtonsoft.Json.JsonToken Float;
    // 0x040000EB
    Newtonsoft.Json.JsonToken String;
    // 0x040000EC
    Newtonsoft.Json.JsonToken Boolean;
    // 0x040000ED
    Newtonsoft.Json.JsonToken Null;
    // 0x040000EE
    Newtonsoft.Json.JsonToken Undefined;
    // 0x040000EF
    Newtonsoft.Json.JsonToken EndObject;
    // 0x040000F0
    Newtonsoft.Json.JsonToken EndArray;
    // 0x040000F1
    Newtonsoft.Json.JsonToken EndConstructor;
    // 0x040000F2
    Newtonsoft.Json.JsonToken Date;
    // 0x040000F3
    Newtonsoft.Json.JsonToken Bytes;
  }
}

  // token 0x02000033
  internal sealed enum State
  {
    // 0x04000102
    int value__;
    // 0x04000103
    State Start;
    // 0x04000104
    State Property;
    // 0x04000105
    State ObjectStart;
    // 0x04000106
    State Object;
    // 0x04000107
    State ArrayStart;
    // 0x04000108
    State Array;
    // 0x04000109
    State ConstructorStart;
    // 0x0400010A
    State Constructor;
    // 0x0400010B
    State Closed;
    // 0x0400010C
    State Error;
  }

namespace Newtonsoft.Json
{
  // token 0x02000032
  public interface JsonWriter
  {
    // 0x040000F4
    State[][] StateArray;
    // 0x040000F5
    State[][] StateArrayTempate;
    // 0x040000F6
    System.Collections.Generic.List<Newtonsoft.Json.JsonPosition> _stack;
    // 0x040000F7
    Newtonsoft.Json.JsonPosition _currentPosition;
    // 0x040000F8
    State _currentState;
    // 0x040000F9
    Newtonsoft.Json.Formatting _formatting;
    // 0x040000FA
    bool <CloseOutput>k__BackingField;
    // 0x040000FB
    bool <AutoCompleteOnClose>k__BackingField;
    // 0x040000FC
    Newtonsoft.Json.DateFormatHandling _dateFormatHandling;
    // 0x040000FD
    Newtonsoft.Json.DateTimeZoneHandling _dateTimeZoneHandling;
    // 0x040000FE
    Newtonsoft.Json.StringEscapeHandling _stringEscapeHandling;
    // 0x040000FF
    Newtonsoft.Json.FloatFormatHandling _floatFormatHandling;
    // 0x04000100
    string _dateFormatString;
    // 0x04000101
    System.Globalization.CultureInfo _culture;
    // 0x0600016F  slot 65535  RVA 0x03E18F58
    internal static State[][] BuildStateArray();
    // 0x06000170  slot 65535  RVA 0x03E19184
    private static void .cctor();
    // 0x06000171  slot 65535  RVA 0x03E194EC
    public bool get_CloseOutput();
    // 0x06000172  slot 65535  RVA 0x03E194F4
    public void set_CloseOutput(bool value);
    // 0x06000173  slot 65535  RVA 0x03E19500
    public bool get_AutoCompleteOnClose();
    // 0x06000174  slot 65535  RVA 0x03E19508
    public void set_AutoCompleteOnClose(bool value);
    // 0x06000175  slot 65535  RVA 0x03E15264
    protected internal int get_Top();
    // 0x06000176  slot 65535  RVA 0x03E1951C
    public Newtonsoft.Json.WriteState get_WriteState();
    // 0x06000177  slot 65535  RVA 0x03E195E4
    internal string get_ContainerPath();
    // 0x06000178  slot 65535  RVA 0x03E1969C
    public string get_Path();
    // 0x06000179  slot 65535  RVA 0x03E197CC
    public Newtonsoft.Json.Formatting get_Formatting();
    // 0x0600017A  slot 65535  RVA 0x03E197D4
    public void set_Formatting(Newtonsoft.Json.Formatting value);
    // 0x0600017B  slot 65535  RVA 0x03E19838
    public Newtonsoft.Json.DateFormatHandling get_DateFormatHandling();
    // 0x0600017C  slot 65535  RVA 0x03E19840
    public void set_DateFormatHandling(Newtonsoft.Json.DateFormatHandling value);
    // 0x0600017D  slot 65535  RVA 0x03E198A4
    public Newtonsoft.Json.DateTimeZoneHandling get_DateTimeZoneHandling();
    // 0x0600017E  slot 65535  RVA 0x03E198AC
    public void set_DateTimeZoneHandling(Newtonsoft.Json.DateTimeZoneHandling value);
    // 0x0600017F  slot 65535  RVA 0x03E19910
    public Newtonsoft.Json.StringEscapeHandling get_StringEscapeHandling();
    // 0x06000180  slot 65535  RVA 0x03E19918
    public void set_StringEscapeHandling(Newtonsoft.Json.StringEscapeHandling value);
    // 0x06000181  slot 5  RVA 0x03E19984
    internal abstract void OnStringEscapeHandlingChanged();
    // 0x06000182  slot 65535  RVA 0x03E19988
    public Newtonsoft.Json.FloatFormatHandling get_FloatFormatHandling();
    // 0x06000183  slot 65535  RVA 0x03E19990
    public void set_FloatFormatHandling(Newtonsoft.Json.FloatFormatHandling value);
    // 0x06000184  slot 65535  RVA 0x03E199F4
    public string get_DateFormatString();
    // 0x06000185  slot 65535  RVA 0x03E199FC
    public void set_DateFormatString(string value);
    // 0x06000186  slot 65535  RVA 0x03E1651C
    public System.Globalization.CultureInfo get_Culture();
    // 0x06000187  slot 65535  RVA 0x03E19A04
    public void set_Culture(System.Globalization.CultureInfo value);
    // 0x06000188  slot 65535  RVA 0x03E14AC4
    protected void .ctor();
    // 0x06000189  slot 65535  RVA 0x03E19A0C
    internal void UpdateScopeWithFinishedValue();
    // 0x0600018A  slot 65535  RVA 0x03E19A24
    private void Push(Newtonsoft.Json.JsonContainerType value);
    // 0x0600018B  slot 65535  RVA 0x03E19B4C
    private Newtonsoft.Json.JsonContainerType Pop();
    // 0x0600018C  slot 65535  RVA 0x03E19514
    private Newtonsoft.Json.JsonContainerType Peek();
    // 0x0600018D  slot 6  RVA 0x03E14BAC
    public virtual void Close();
    // 0x0600018E  slot 7  RVA 0x03E19C7C
    public virtual void WriteStartObject();
    // 0x0600018F  slot 8  RVA 0x03E19C88
    public virtual void WriteEndObject();
    // 0x06000190  slot 9  RVA 0x03E19C94
    public virtual void WriteStartArray();
    // 0x06000191  slot 10  RVA 0x03E19CA0
    public virtual void WriteEndArray();
    // 0x06000192  slot 11  RVA 0x03E19CA8
    public virtual void WriteStartConstructor(string name);
    // 0x06000193  slot 12  RVA 0x03E19CB4
    public virtual void WriteEndConstructor();
    // 0x06000194  slot 13  RVA 0x03E19CBC
    public virtual void WritePropertyName(string name);
    // 0x06000195  slot 14  RVA 0x03E19CCC
    public virtual void WritePropertyName(string name, bool escape);
    // 0x06000196  slot 15  RVA 0x03E19CDC
    public virtual void WriteEnd();
    // 0x06000197  slot 65535  RVA 0x03E19DCC
    public void WriteToken(Newtonsoft.Json.JsonReader reader);
    // 0x06000198  slot 65535  RVA 0x03E19DD4
    public void WriteToken(Newtonsoft.Json.JsonReader reader, bool writeChildren);
    // 0x06000199  slot 65535  RVA 0x03E19E58
    public void WriteToken(Newtonsoft.Json.JsonToken token, object value);
    // 0x0600019A  slot 16  RVA 0x03E1A668
    internal abstract void WriteToken(Newtonsoft.Json.JsonReader reader, bool writeChildren, bool writeDateConstructorAsDate, bool writeComments);
    // 0x0600019B  slot 65535  RVA 0x03E1A998
    private bool IsWriteTokenIncomplete(Newtonsoft.Json.JsonReader reader, bool writeChildren, int initialDepth);
    // 0x0600019C  slot 65535  RVA 0x03E1A868
    private int CalculateWriteTokenInitialDepth(Newtonsoft.Json.JsonReader reader);
    // 0x0600019D  slot 65535  RVA 0x03E1AA10
    private int CalculateWriteTokenFinalDepth(Newtonsoft.Json.JsonReader reader);
    // 0x0600019E  slot 65535  RVA 0x03E1A8C4
    private void WriteConstructorDate(Newtonsoft.Json.JsonReader reader);
    // 0x0600019F  slot 65535  RVA 0x03E19CE4
    private void WriteEnd(Newtonsoft.Json.JsonContainerType type);
    // 0x060001A0  slot 65535  RVA 0x03E19BFC
    private void AutoCompleteAll();
    // 0x060001A1  slot 65535  RVA 0x03E1AA70
    private Newtonsoft.Json.JsonToken GetCloseTokenForType(Newtonsoft.Json.JsonContainerType type);
    // 0x060001A2  slot 65535  RVA 0x03E1AB30
    private void AutoCompleteClose(Newtonsoft.Json.JsonContainerType type);
    // 0x060001A3  slot 65535  RVA 0x03E1ABF8
    private int CalculateLevelsToComplete(Newtonsoft.Json.JsonContainerType type);
    // 0x060001A4  slot 65535  RVA 0x03E1AD4C
    private void UpdateCurrentState();
    // 0x060001A5  slot 17  RVA 0x03E1AE18
    protected virtual void WriteEnd(Newtonsoft.Json.JsonToken token);
    // 0x060001A6  slot 18  RVA 0x03E1AE1C
    protected virtual void WriteIndent();
    // 0x060001A7  slot 19  RVA 0x03E1AE20
    protected virtual void WriteValueDelimiter();
    // 0x060001A8  slot 20  RVA 0x03E1AE24
    protected virtual void WriteIndentSpace();
    // 0x060001A9  slot 65535  RVA 0x03E1AE28
    internal void AutoComplete(Newtonsoft.Json.JsonToken tokenBeingWritten);
    // 0x060001AA  slot 21  RVA 0x03E1B0A8
    public virtual void WriteNull();
    // 0x060001AB  slot 22  RVA 0x03E1B0C4
    public virtual void WriteUndefined();
    // 0x060001AC  slot 23  RVA 0x03E1B0E0
    public virtual void WriteRaw(string json);
    // 0x060001AD  slot 24  RVA 0x03E1B0E4
    public virtual void WriteRawValue(string json);
    // 0x060001AE  slot 25  RVA 0x03E1B138
    public virtual void WriteValue(string value);
    // 0x060001AF  slot 26  RVA 0x03E1B154
    public virtual void WriteValue(int value);
    // 0x060001B0  slot 27  RVA 0x03E1B170
    public virtual void WriteValue(uint value);
    // 0x060001B1  slot 28  RVA 0x03E1B18C
    public virtual void WriteValue(long value);
    // 0x060001B2  slot 29  RVA 0x03E1B1A8
    public virtual void WriteValue(ulong value);
    // 0x060001B3  slot 30  RVA 0x03E1B1C4
    public virtual void WriteValue(float value);
    // 0x060001B4  slot 31  RVA 0x03E1B1E0
    public virtual void WriteValue(double value);
    // 0x060001B5  slot 32  RVA 0x03E1B1FC
    public virtual void WriteValue(bool value);
    // 0x060001B6  slot 33  RVA 0x03E1B218
    public virtual void WriteValue(short value);
    // 0x060001B7  slot 34  RVA 0x03E1B234
    public virtual void WriteValue(ushort value);
    // 0x060001B8  slot 35  RVA 0x03E1B250
    public virtual void WriteValue(char value);
    // 0x060001B9  slot 36  RVA 0x03E1B26C
    public virtual void WriteValue(byte value);
    // 0x060001BA  slot 37  RVA 0x03E1B288
    public virtual void WriteValue(sbyte value);
    // 0x060001BB  slot 38  RVA 0x03E1B2A4
    public virtual void WriteValue(System.Decimal value);
    // 0x060001BC  slot 39  RVA 0x03E1B2C0
    public virtual void WriteValue(System.DateTime value);
    // 0x060001BD  slot 40  RVA 0x03E1B2DC
    public virtual void WriteValue(System.DateTimeOffset value);
    // 0x060001BE  slot 41  RVA 0x03E1B2F8
    public virtual void WriteValue(System.Guid value);
    // 0x060001BF  slot 42  RVA 0x03E1B314
    public virtual void WriteValue(System.TimeSpan value);
    // 0x060001C0  slot 43  RVA 0x03E1B330
    public virtual void WriteValue(System.Nullable<int> value);
    // 0x060001C1  slot 44  RVA 0x03E1B3BC
    public virtual void WriteValue(System.Nullable<uint> value);
    // 0x060001C2  slot 45  RVA 0x03E1B448
    public virtual void WriteValue(System.Nullable<long> value);
    // 0x060001C3  slot 46  RVA 0x03E1B4D8
    public virtual void WriteValue(System.Nullable<ulong> value);
    // 0x060001C4  slot 47  RVA 0x03E1B568
    public virtual void WriteValue(System.Nullable<float> value);
    // 0x060001C5  slot 48  RVA 0x03E1B5F4
    public virtual void WriteValue(System.Nullable<double> value);
    // 0x060001C6  slot 49  RVA 0x03E1B688
    public virtual void WriteValue(System.Nullable<bool> value);
    // 0x060001C7  slot 50  RVA 0x03E1B71C
    public virtual void WriteValue(System.Nullable<short> value);
    // 0x060001C8  slot 51  RVA 0x03E1B7A8
    public virtual void WriteValue(System.Nullable<ushort> value);
    // 0x060001C9  slot 52  RVA 0x03E1B834
    public virtual void WriteValue(System.Nullable<char> value);
    // 0x060001CA  slot 53  RVA 0x03E1B8C0
    public virtual void WriteValue(System.Nullable<byte> value);
    // 0x060001CB  slot 54  RVA 0x03E1B94C
    public virtual void WriteValue(System.Nullable<sbyte> value);
    // 0x060001CC  slot 55  RVA 0x03E1B9D8
    public virtual void WriteValue(System.Nullable<System.Decimal> value);
    // 0x060001CD  slot 56  RVA 0x03E1BA68
    public virtual void WriteValue(System.Nullable<System.DateTime> value);
    // 0x060001CE  slot 57  RVA 0x03E1BAF8
    public virtual void WriteValue(System.Nullable<System.DateTimeOffset> value);
    // 0x060001CF  slot 58  RVA 0x03E1BB88
    public virtual void WriteValue(System.Nullable<System.Guid> value);
    // 0x060001D0  slot 59  RVA 0x03E1BC18
    public virtual void WriteValue(System.Nullable<System.TimeSpan> value);
    // 0x060001D1  slot 60  RVA 0x03E1BCA8
    public virtual void WriteValue(byte[] value);
    // 0x060001D2  slot 61  RVA 0x03E1BCD8
    public virtual void WriteValue(System.Uri value);
    // 0x060001D3  slot 62  RVA 0x03E15550
    public virtual void WriteValue(object value);
    // 0x060001D4  slot 63  RVA 0x03E1CFC8
    public virtual void WriteComment(string text);
    // 0x060001D5  slot 4  RVA 0x03E1CFD0
    private virtual sealed void System.IDisposable.Dispose();
    // 0x060001D6  slot 64  RVA 0x03E1D04C
    protected virtual void Dispose(bool disposing);
    // 0x060001D7  slot 65535  RVA 0x03E1BE50
    internal static void WriteValue(Newtonsoft.Json.JsonWriter writer, Newtonsoft.Json.Utilities.PrimitiveTypeCode typeCode, object value);
    // 0x060001D8  slot 65535  RVA 0x03E1D06C
    private static void ResolveConvertibleValue(System.IConvertible convertible, Newtonsoft.Json.Utilities.PrimitiveTypeCode typeCode, object value);
    // 0x060001D9  slot 65535  RVA 0x03E1BD90
    private static Newtonsoft.Json.JsonWriterException CreateUnsupportedTypeException(Newtonsoft.Json.JsonWriter writer, object value);
    // 0x060001DA  slot 65535  RVA 0x03E1D228
    protected void SetWriteState(Newtonsoft.Json.JsonToken token, object value);
    // 0x060001DB  slot 65535  RVA 0x03E19C90
    internal void InternalWriteEnd(Newtonsoft.Json.JsonContainerType container);
    // 0x060001DC  slot 65535  RVA 0x03E14F2C
    internal void InternalWritePropertyName(string name);
    // 0x060001DD  slot 65535  RVA 0x03E15824
    internal void InternalWriteRaw();
    // 0x060001DE  slot 65535  RVA 0x03E14C58
    internal void InternalWriteStart(Newtonsoft.Json.JsonToken token, Newtonsoft.Json.JsonContainerType container);
    // 0x060001DF  slot 65535  RVA 0x03E15538
    internal void InternalWriteValue(Newtonsoft.Json.JsonToken token);
    // 0x060001E0  slot 65535  RVA 0x03E16C98
    internal void InternalWriteComment();
    // 0x1700004D
    public T CloseOutput { get; set; }
    // 0x1700004E
    public T AutoCompleteOnClose { get; set; }
    // 0x1700004F
    public T Top { get; set; }
    // 0x17000050
    public T WriteState { get; set; }
    // 0x17000051
    public T ContainerPath { get; set; }
    // 0x17000052
    public T Path { get; set; }
    // 0x17000053
    public T Formatting { get; set; }
    // 0x17000054
    public TProcessor DateFormatHandling { get; set; }
    // 0x17000055
    public FieldType DateTimeZoneHandling { get; set; }
    // 0x17000056
    public ReturnType StringEscapeHandling { get; set; }
    // 0x17000057
    public FieldType FloatFormatHandling { get; set; }
    // 0x17000058
    public ReturnType DateFormatString { get; set; }
    // 0x17000059
    public ReturnType Culture { get; set; }
  }
}

namespace Newtonsoft.Json
{
  // token 0x02000034
  public class JsonWriterException : Newtonsoft.Json.JsonException
  {
    // 0x0400010D
    string <Path>k__BackingField;
    // 0x060001E1  slot 65535  RVA 0x03E1D3E0
    public void .ctor();
    // 0x060001E2  slot 65535  RVA 0x03E1D3E8
    public void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x060001E3  slot 65535  RVA 0x03E1D3F0
    public void .ctor(string message, string path, System.Exception innerException);
    // 0x060001E4  slot 65535  RVA 0x03E14EA0
    internal static Newtonsoft.Json.JsonWriterException Create(Newtonsoft.Json.JsonWriter writer, string message, System.Exception ex);
    // 0x060001E5  slot 65535  RVA 0x03E1D420
    internal static Newtonsoft.Json.JsonWriterException Create(string path, string message, System.Exception ex);
  }
}

namespace Newtonsoft.Json
{
  // token 0x02000035
  public sealed enum MemberSerialization
  {
    // 0x0400010E
    int value__;
    // 0x0400010F
    Newtonsoft.Json.MemberSerialization OptOut;
    // 0x04000110
    Newtonsoft.Json.MemberSerialization OptIn;
    // 0x04000111
    Newtonsoft.Json.MemberSerialization Fields;
  }
}

namespace Newtonsoft.Json
{
  // token 0x02000036
  public sealed enum MetadataPropertyHandling
  {
    // 0x04000112
    int value__;
    // 0x04000113
    Newtonsoft.Json.MetadataPropertyHandling Default;
    // 0x04000114
    Newtonsoft.Json.MetadataPropertyHandling ReadAhead;
    // 0x04000115
    Newtonsoft.Json.MetadataPropertyHandling Ignore;
  }
}

namespace Newtonsoft.Json
{
  // token 0x02000037
  public sealed enum MissingMemberHandling
  {
    // 0x04000116
    int value__;
    // 0x04000117
    Newtonsoft.Json.MissingMemberHandling Ignore;
    // 0x04000118
    Newtonsoft.Json.MissingMemberHandling Error;
  }
}

namespace Newtonsoft.Json
{
  // token 0x02000038
  public sealed enum NullValueHandling
  {
    // 0x04000119
    int value__;
    // 0x0400011A
    Newtonsoft.Json.NullValueHandling Include;
    // 0x0400011B
    Newtonsoft.Json.NullValueHandling Ignore;
  }
}

namespace Newtonsoft.Json
{
  // token 0x02000039
  public sealed enum ObjectCreationHandling
  {
    // 0x0400011C
    int value__;
    // 0x0400011D
    Newtonsoft.Json.ObjectCreationHandling Auto;
    // 0x0400011E
    Newtonsoft.Json.ObjectCreationHandling Reuse;
    // 0x0400011F
    Newtonsoft.Json.ObjectCreationHandling Replace;
  }
}

namespace Newtonsoft.Json
{
  // token 0x0200003A
  public sealed enum PreserveReferencesHandling
  {
    // 0x04000120
    int value__;
    // 0x04000121
    Newtonsoft.Json.PreserveReferencesHandling None;
    // 0x04000122
    Newtonsoft.Json.PreserveReferencesHandling Objects;
    // 0x04000123
    Newtonsoft.Json.PreserveReferencesHandling Arrays;
    // 0x04000124
    Newtonsoft.Json.PreserveReferencesHandling All;
  }
}

namespace Newtonsoft.Json
{
  // token 0x0200003B
  public sealed enum ReferenceLoopHandling
  {
    // 0x04000125
    int value__;
    // 0x04000126
    Newtonsoft.Json.ReferenceLoopHandling Error;
    // 0x04000127
    Newtonsoft.Json.ReferenceLoopHandling Ignore;
    // 0x04000128
    Newtonsoft.Json.ReferenceLoopHandling Serialize;
  }
}

namespace Newtonsoft.Json
{
  // token 0x0200003C
  public sealed enum Required
  {
    // 0x04000129
    int value__;
    // 0x0400012A
    Newtonsoft.Json.Required Default;
    // 0x0400012B
    Newtonsoft.Json.Required AllowNull;
    // 0x0400012C
    Newtonsoft.Json.Required Always;
    // 0x0400012D
    Newtonsoft.Json.Required DisallowNull;
  }
}

namespace Newtonsoft.Json
{
  // token 0x0200003D
  public sealed enum StringEscapeHandling
  {
    // 0x0400012E
    int value__;
    // 0x0400012F
    Newtonsoft.Json.StringEscapeHandling Default;
    // 0x04000130
    Newtonsoft.Json.StringEscapeHandling EscapeNonAscii;
    // 0x04000131
    Newtonsoft.Json.StringEscapeHandling EscapeHtml;
  }
}

namespace Newtonsoft.Json
{
  // token 0x0200003E
  public sealed enum TypeNameAssemblyFormatHandling
  {
    // 0x04000132
    int value__;
    // 0x04000133
    Newtonsoft.Json.TypeNameAssemblyFormatHandling Simple;
    // 0x04000134
    Newtonsoft.Json.TypeNameAssemblyFormatHandling Full;
  }
}

namespace Newtonsoft.Json
{
  // token 0x0200003F
  public sealed enum TypeNameHandling
  {
    // 0x04000135
    int value__;
    // 0x04000136
    Newtonsoft.Json.TypeNameHandling None;
    // 0x04000137
    Newtonsoft.Json.TypeNameHandling Objects;
    // 0x04000138
    Newtonsoft.Json.TypeNameHandling Arrays;
    // 0x04000139
    Newtonsoft.Json.TypeNameHandling All;
    // 0x0400013A
    Newtonsoft.Json.TypeNameHandling Auto;
  }
}

namespace Newtonsoft.Json
{
  // token 0x02000040
  public sealed enum WriteState
  {
    // 0x0400013B
    int value__;
    // 0x0400013C
    Newtonsoft.Json.WriteState Error;
    // 0x0400013D
    Newtonsoft.Json.WriteState Closed;
    // 0x0400013E
    Newtonsoft.Json.WriteState Object;
    // 0x0400013F
    Newtonsoft.Json.WriteState Array;
    // 0x04000140
    Newtonsoft.Json.WriteState Constructor;
    // 0x04000141
    Newtonsoft.Json.WriteState Property;
    // 0x04000142
    Newtonsoft.Json.WriteState Start;
  }
}

namespace Newtonsoft.Json.Utilities
{
  // token 0x02000041
  internal class Base64Encoder
  {
    // 0x04000143
    char[] _charsLine;
    // 0x04000144
    System.IO.TextWriter _writer;
    // 0x04000145
    byte[] _leftOverBytes;
    // 0x04000146
    int _leftOverBytesCount;
    // 0x060001E6  slot 65535  RVA 0x02E25548
    public void .ctor(System.IO.TextWriter writer);
    // 0x060001E7  slot 65535  RVA 0x02E255DC
    private void ValidateEncode(byte[] buffer, int index, int count);
    // 0x060001E8  slot 65535  RVA 0x02E256AC
    public void Encode(byte[] buffer, int index, int count);
    // 0x060001E9  slot 65535  RVA 0x02E25930
    private void StoreLeftOverBytes(byte[] buffer, int index, int count);
    // 0x060001EA  slot 65535  RVA 0x02E25860
    private bool FulfillFromLeftover(byte[] buffer, int index, int count);
    // 0x060001EB  slot 65535  RVA 0x02E25A64
    public void Flush();
    // 0x060001EC  slot 65535  RVA 0x02E2590C
    private void WriteChars(char[] chars, int index, int count);
  }
}

namespace Newtonsoft.Json.Utilities
{
  // token 0x02000042
  internal class BidirectionalDictionary`2
  {
    // 0x04000147
    System.Collections.Generic.IDictionary<TFirst, TSecond> _firstToSecond;
    // 0x04000148
    System.Collections.Generic.IDictionary<TSecond, TFirst> _secondToFirst;
    // 0x04000149
    string _duplicateFirstErrorMessage;
    // 0x0400014A
    string _duplicateSecondErrorMessage;
    // 0x060001ED  slot 65535  no body
    public void .ctor(System.Collections.Generic.IEqualityComparer<TFirst> firstEqualityComparer, System.Collections.Generic.IEqualityComparer<TSecond> secondEqualityComparer, string duplicateFirstErrorMessage, string duplicateSecondErrorMessage);
    // 0x060001EE  slot 65535  no body
    public void Set(TFirst first, TSecond second);
    // 0x060001EF  slot 65535  no body
    public bool TryGetByFirst(TFirst first, TSecond second);
    // 0x060001F0  slot 65535  no body
    public bool TryGetBySecond(TSecond second, TFirst first);
  }
}

  // token 0x02000044
  private sealed interface EmptyArrayContainer`1
  {
    // 0x0400014B
    T[] Empty;
    // 0x060001FF  slot 65535  no body
    private static void .cctor();
  }

namespace Newtonsoft.Json.Utilities
{
  // token 0x02000043
  internal sealed interface CollectionUtils
  {
    // 0x060001F1  slot 65535  no body
    public static bool IsNullOrEmpty(System.Collections.Generic.ICollection<T> collection);
    // 0x060001F2  slot 65535  no body
    public static void AddRange(System.Collections.Generic.IList<T> initial, System.Collections.Generic.IEnumerable<T> collection);
    // 0x060001F3  slot 65535  RVA 0x02E275D4
    public static bool IsDictionaryType(System.Type type);
    // 0x060001F4  slot 65535  RVA 0x02E277A0
    public static System.Reflection.ConstructorInfo ResolveEnumerableCollectionConstructor(System.Type collectionType, System.Type collectionItemType);
    // 0x060001F5  slot 65535  RVA 0x02E278C4
    public static System.Reflection.ConstructorInfo ResolveEnumerableCollectionConstructor(System.Type collectionType, System.Type collectionItemType, System.Type constructorArgumentType);
    // 0x060001F6  slot 65535  no body
    public static int IndexOf(System.Collections.Generic.IEnumerable<T> collection, System.Func<T, bool> predicate);
    // 0x060001F7  slot 65535  no body
    public static bool Contains(System.Collections.Generic.List<T> list, T value, System.Collections.IEqualityComparer comparer);
    // 0x060001F8  slot 65535  no body
    public static int IndexOfReference(System.Collections.Generic.List<T> list, T item);
    // 0x060001F9  slot 65535  no body
    public static void FastReverse(System.Collections.Generic.List<T> list);
    // 0x060001FA  slot 65535  RVA 0x02E27C28
    private static System.Collections.Generic.IList<int> GetDimensions(System.Collections.IList values, int dimensionsCount);
    // 0x060001FB  slot 65535  RVA 0x02E27F10
    private static void CopyFromJaggedToMultidimensionalArray(System.Collections.IList values, System.Array multidimensionalArray, int[] indices);
    // 0x060001FC  slot 65535  RVA 0x02E281EC
    private static object JaggedArrayGetValue(System.Collections.IList values, int[] indices);
    // 0x060001FD  slot 65535  RVA 0x02E2833C
    public static System.Array ToMultidimensionalArray(System.Collections.IList values, System.Type type, int rank);
    // 0x060001FE  slot 65535  no body
    public static T[] ArrayEmpty();
  }
}

namespace Newtonsoft.Json.Utilities
{
  // token 0x02000045
  internal interface IWrappedCollection
  {
    // 0x06000200  slot 0  no body
    public virtual object get_UnderlyingCollection();
    // 0x1700005A
    public T UnderlyingCollection { get; set; }
  }
}

namespace Newtonsoft.Json.Utilities
{
  // token 0x02000046
  internal class CollectionWrapper`1
  {
  }
}

namespace Newtonsoft.Json.Utilities
{
  // token 0x02000047
  internal sealed enum PrimitiveTypeCode
  {
    // 0x0400014C
    int value__;
    // 0x0400014D
    Newtonsoft.Json.Utilities.PrimitiveTypeCode Empty;
    // 0x0400014E
    Newtonsoft.Json.Utilities.PrimitiveTypeCode Object;
    // 0x0400014F
    Newtonsoft.Json.Utilities.PrimitiveTypeCode Char;
    // 0x04000150
    Newtonsoft.Json.Utilities.PrimitiveTypeCode CharNullable;
    // 0x04000151
    Newtonsoft.Json.Utilities.PrimitiveTypeCode Boolean;
    // 0x04000152
    Newtonsoft.Json.Utilities.PrimitiveTypeCode BooleanNullable;
    // 0x04000153
    Newtonsoft.Json.Utilities.PrimitiveTypeCode SByte;
    // 0x04000154
    Newtonsoft.Json.Utilities.PrimitiveTypeCode SByteNullable;
    // 0x04000155
    Newtonsoft.Json.Utilities.PrimitiveTypeCode Int16;
    // 0x04000156
    Newtonsoft.Json.Utilities.PrimitiveTypeCode Int16Nullable;
    // 0x04000157
    Newtonsoft.Json.Utilities.PrimitiveTypeCode UInt16;
    // 0x04000158
    Newtonsoft.Json.Utilities.PrimitiveTypeCode UInt16Nullable;
    // 0x04000159
    Newtonsoft.Json.Utilities.PrimitiveTypeCode Int32;
    // 0x0400015A
    Newtonsoft.Json.Utilities.PrimitiveTypeCode Int32Nullable;
    // 0x0400015B
    Newtonsoft.Json.Utilities.PrimitiveTypeCode Byte;
    // 0x0400015C
    Newtonsoft.Json.Utilities.PrimitiveTypeCode ByteNullable;
    // 0x0400015D
    Newtonsoft.Json.Utilities.PrimitiveTypeCode UInt32;
    // 0x0400015E
    Newtonsoft.Json.Utilities.PrimitiveTypeCode UInt32Nullable;
    // 0x0400015F
    Newtonsoft.Json.Utilities.PrimitiveTypeCode Int64;
    // 0x04000160
    Newtonsoft.Json.Utilities.PrimitiveTypeCode Int64Nullable;
    // 0x04000161
    Newtonsoft.Json.Utilities.PrimitiveTypeCode UInt64;
    // 0x04000162
    Newtonsoft.Json.Utilities.PrimitiveTypeCode UInt64Nullable;
    // 0x04000163
    Newtonsoft.Json.Utilities.PrimitiveTypeCode Single;
    // 0x04000164
    Newtonsoft.Json.Utilities.PrimitiveTypeCode SingleNullable;
    // 0x04000165
    Newtonsoft.Json.Utilities.PrimitiveTypeCode Double;
    // 0x04000166
    Newtonsoft.Json.Utilities.PrimitiveTypeCode DoubleNullable;
    // 0x04000167
    Newtonsoft.Json.Utilities.PrimitiveTypeCode DateTime;
    // 0x04000168
    Newtonsoft.Json.Utilities.PrimitiveTypeCode DateTimeNullable;
    // 0x04000169
    Newtonsoft.Json.Utilities.PrimitiveTypeCode DateTimeOffset;
    // 0x0400016A
    Newtonsoft.Json.Utilities.PrimitiveTypeCode DateTimeOffsetNullable;
    // 0x0400016B
    Newtonsoft.Json.Utilities.PrimitiveTypeCode Decimal;
    // 0x0400016C
    Newtonsoft.Json.Utilities.PrimitiveTypeCode DecimalNullable;
    // 0x0400016D
    Newtonsoft.Json.Utilities.PrimitiveTypeCode Guid;
    // 0x0400016E
    Newtonsoft.Json.Utilities.PrimitiveTypeCode GuidNullable;
    // 0x0400016F
    Newtonsoft.Json.Utilities.PrimitiveTypeCode TimeSpan;
    // 0x04000170
    Newtonsoft.Json.Utilities.PrimitiveTypeCode TimeSpanNullable;
    // 0x04000171
    Newtonsoft.Json.Utilities.PrimitiveTypeCode BigInteger;
    // 0x04000172
    Newtonsoft.Json.Utilities.PrimitiveTypeCode BigIntegerNullable;
    // 0x04000173
    Newtonsoft.Json.Utilities.PrimitiveTypeCode Uri;
    // 0x04000174
    Newtonsoft.Json.Utilities.PrimitiveTypeCode String;
    // 0x04000175
    Newtonsoft.Json.Utilities.PrimitiveTypeCode Bytes;
    // 0x04000176
    Newtonsoft.Json.Utilities.PrimitiveTypeCode DBNull;
  }
}

namespace Newtonsoft.Json.Utilities
{
  // token 0x02000048
  internal class TypeInformation
  {
    // 0x04000177
    System.Type <Type>k__BackingField;
    // 0x04000178
    Newtonsoft.Json.Utilities.PrimitiveTypeCode <TypeCode>k__BackingField;
    // 0x06000201  slot 65535  RVA 0x04316DD4
    public System.Type get_Type();
    // 0x06000202  slot 65535  RVA 0x04316DDC
    public Newtonsoft.Json.Utilities.PrimitiveTypeCode get_TypeCode();
    // 0x06000203  slot 65535  RVA 0x04316DE4
    public void .ctor(System.Type type, Newtonsoft.Json.Utilities.PrimitiveTypeCode typeCode);
    // 0x1700005B
    public T Type { get; set; }
    // 0x1700005C
    public T TypeCode { get; set; }
  }
}

namespace Newtonsoft.Json.Utilities
{
  // token 0x02000049
  internal sealed enum ParseResult
  {
    // 0x04000179
    int value__;
    // 0x0400017A
    Newtonsoft.Json.Utilities.ParseResult None;
    // 0x0400017B
    Newtonsoft.Json.Utilities.ParseResult Success;
    // 0x0400017C
    Newtonsoft.Json.Utilities.ParseResult Overflow;
    // 0x0400017D
    Newtonsoft.Json.Utilities.ParseResult Invalid;
  }
}

  // token 0x0200004B
  internal sealed enum ConvertResult
  {
    // 0x04000181
    int value__;
    // 0x04000182
    ConvertResult Success;
    // 0x04000183
    ConvertResult CannotConvertNull;
    // 0x04000184
    ConvertResult NotInstantiableType;
    // 0x04000185
    ConvertResult NoValidConversion;
  }

  // token 0x0200004C
  private sealed class <>c__DisplayClass8_0
  {
    // 0x04000186
    Newtonsoft.Json.Utilities.MethodCall<object, object> call;
    // 0x06000218  slot 65535  RVA 0x0432318C
    public void .ctor();
    // 0x06000219  slot 65535  RVA 0x04323194
    internal object <CreateCastConverter>b__0(object o);
  }

namespace Newtonsoft.Json.Utilities
{
  // token 0x0200004A
  internal sealed interface ConvertUtils
  {
    // 0x0400017E
    System.Collections.Generic.Dictionary<System.Type, Newtonsoft.Json.Utilities.PrimitiveTypeCode> TypeCodeMap;
    // 0x0400017F
    Newtonsoft.Json.Utilities.TypeInformation[] PrimitiveTypeCodes;
    // 0x04000180
    Newtonsoft.Json.Utilities.ThreadSafeStore<Newtonsoft.Json.Utilities.StructMultiKey<System.Type, System.Type>, System.Func<object, object>> CastConverters;
    // 0x06000204  slot 65535  RVA 0x02E28560
    public static Newtonsoft.Json.Utilities.PrimitiveTypeCode GetTypeCode(System.Type t);
    // 0x06000205  slot 65535  RVA 0x02E285D4
    public static Newtonsoft.Json.Utilities.PrimitiveTypeCode GetTypeCode(System.Type t, bool isEnum);
    // 0x06000206  slot 65535  RVA 0x02E28884
    public static Newtonsoft.Json.Utilities.TypeInformation GetTypeInformation(System.IConvertible convertable);
    // 0x06000207  slot 65535  RVA 0x02E2898C
    public static bool IsConvertible(System.Type t);
    // 0x06000208  slot 65535  RVA 0x02E28A24
    public static System.TimeSpan ParseTimeSpan(string input);
    // 0x06000209  slot 65535  RVA 0x02E28AC8
    private static System.Func<object, object> CreateCastConverter(Newtonsoft.Json.Utilities.StructMultiKey<System.Type, System.Type> t);
    // 0x0600020A  slot 65535  RVA 0x02E28D2C
    internal static System.Numerics.BigInteger ToBigInteger(object value);
    // 0x0600020B  slot 65535  RVA 0x02E290DC
    public static object FromBigInteger(System.Numerics.BigInteger i, System.Type targetType);
    // 0x0600020C  slot 65535  RVA 0x02E29668
    private static bool TryConvert(object initialValue, System.Globalization.CultureInfo culture, System.Type targetType, object value);
    // 0x0600020D  slot 65535  RVA 0x02E2977C
    private static ConvertResult TryConvertInternal(object initialValue, System.Globalization.CultureInfo culture, System.Type targetType, object value);
    // 0x0600020E  slot 65535  RVA 0x02E2A5E0
    public static object ConvertOrCast(object initialValue, System.Globalization.CultureInfo culture, System.Type targetType);
    // 0x0600020F  slot 65535  RVA 0x02E2A378
    private static object EnsureTypeAssignable(object value, System.Type initialType, System.Type targetType);
    // 0x06000210  slot 65535  RVA 0x02E2A304
    public static bool VersionTryParse(string input, System.Version result);
    // 0x06000211  slot 65535  RVA 0x02E2A268
    public static bool IsInteger(object value);
    // 0x06000212  slot 65535  RVA 0x02E2A788
    public static Newtonsoft.Json.Utilities.ParseResult Int32TryParse(char[] chars, int start, int length, int value);
    // 0x06000213  slot 65535  RVA 0x02E2A910
    public static Newtonsoft.Json.Utilities.ParseResult Int64TryParse(char[] chars, int start, int length, long value);
    // 0x06000214  slot 65535  RVA 0x02E2AA80
    public static Newtonsoft.Json.Utilities.ParseResult DecimalTryParse(char[] chars, int start, int length, System.Decimal value);
    // 0x06000215  slot 65535  RVA 0x02E2B3F4
    public static bool TryConvertGuid(string s, System.Guid g);
    // 0x06000216  slot 65535  RVA 0x02E2B480
    public static bool TryHexTextToInt(char[] text, int start, int end, int value);
    // 0x06000217  slot 65535  RVA 0x02E2B540
    private static void .cctor();
  }
}

namespace Newtonsoft.Json.Utilities
{
  // token 0x0200004D
  internal sealed enum ParserTimeZone
  {
    // 0x04000187
    int value__;
    // 0x04000188
    Newtonsoft.Json.Utilities.ParserTimeZone Unspecified;
    // 0x04000189
    Newtonsoft.Json.Utilities.ParserTimeZone Utc;
    // 0x0400018A
    Newtonsoft.Json.Utilities.ParserTimeZone LocalWestOfUtc;
    // 0x0400018B
    Newtonsoft.Json.Utilities.ParserTimeZone LocalEastOfUtc;
  }
}

namespace Newtonsoft.Json.Utilities
{
  // token 0x0200004E
  internal sealed struct DateTimeParser
  {
    // 0x0400018C
    int Year;
    // 0x0400018D
    int Month;
    // 0x0400018E
    int Day;
    // 0x0400018F
    int Hour;
    // 0x04000190
    int Minute;
    // 0x04000191
    int Second;
    // 0x04000192
    int Fraction;
    // 0x04000193
    int ZoneHour;
    // 0x04000194
    int ZoneMinute;
    // 0x04000195
    Newtonsoft.Json.Utilities.ParserTimeZone Zone;
    // 0x04000196
    char[] _text;
    // 0x04000197
    int _end;
    // 0x04000198
    int[] Power10;
    // 0x04000199
    int Lzyyyy;
    // 0x0400019A
    int Lzyyyy_;
    // 0x0400019B
    int Lzyyyy_MM;
    // 0x0400019C
    int Lzyyyy_MM_;
    // 0x0400019D
    int Lzyyyy_MM_dd;
    // 0x0400019E
    int Lzyyyy_MM_ddT;
    // 0x0400019F
    int LzHH;
    // 0x040001A0
    int LzHH_;
    // 0x040001A1
    int LzHH_mm;
    // 0x040001A2
    int LzHH_mm_;
    // 0x040001A3
    int LzHH_mm_ss;
    // 0x040001A4
    int Lz_;
    // 0x040001A5
    int Lz_zz;
    // 0x0600021A  slot 65535  RVA 0x02E2E078
    private static void .cctor();
    // 0x0600021B  slot 65535  RVA 0x02E2E318
    public bool Parse(char[] text, int startIndex, int length);
    // 0x0600021C  slot 65535  RVA 0x02E2E40C
    private bool ParseDate(int start);
    // 0x0600021D  slot 65535  RVA 0x02E2E628
    private bool ParseTimeAndZoneAndWhitespace(int start);
    // 0x0600021E  slot 65535  RVA 0x02E2E810
    private bool ParseTime(int start);
    // 0x0600021F  slot 65535  RVA 0x02E2EB18
    private bool ParseZone(int start);
    // 0x06000220  slot 65535  RVA 0x02E2E66C
    private bool Parse4Digit(int start, int num);
    // 0x06000221  slot 65535  RVA 0x02E2E768
    private bool Parse2Digit(int start, int num);
    // 0x06000222  slot 65535  RVA 0x02E2E5D0
    private bool ParseChar(int start, char ch);
  }
}

namespace Newtonsoft.Json.Utilities
{
  // token 0x0200004F
  internal sealed interface DateTimeUtils
  {
    // 0x040001A6
    long InitialJavaScriptDateTicks;
    // 0x040001A7
    int[] DaysToMonth365;
    // 0x040001A8
    int[] DaysToMonth366;
    // 0x06000223  slot 65535  RVA 0x02E2ED0C
    private static void .cctor();
    // 0x06000224  slot 65535  RVA 0x02E2EDFC
    public static System.TimeSpan GetUtcOffset(System.DateTime d);
    // 0x06000225  slot 65535  RVA 0x02E2EE30
    public static System.Xml.XmlDateTimeSerializationMode ToSerializationMode(System.DateTimeKind kind);
    // 0x06000226  slot 65535  RVA 0x02E2EEBC
    internal static System.DateTime EnsureDateTime(System.DateTime value, Newtonsoft.Json.DateTimeZoneHandling timeZone);
    // 0x06000227  slot 65535  RVA 0x02E2EFF8
    private static System.DateTime SwitchToLocalTime(System.DateTime value);
    // 0x06000228  slot 65535  RVA 0x02E2F078
    private static System.DateTime SwitchToUtcTime(System.DateTime value);
    // 0x06000229  slot 65535  RVA 0x02E2F0F8
    private static long ToUniversalTicks(System.DateTime dateTime, System.TimeSpan offset);
    // 0x0600022A  slot 65535  RVA 0x02E2F214
    internal static long ConvertDateTimeToJavaScriptTicks(System.DateTime dateTime, System.TimeSpan offset);
    // 0x0600022B  slot 65535  RVA 0x02E2F288
    private static long UniversialTicksToJavaScriptTicks(long universialTicks);
    // 0x0600022C  slot 65535  RVA 0x02E2F310
    internal static System.DateTime ConvertJavaScriptTicksToDateTime(long javaScriptTicks);
    // 0x0600022D  slot 65535  RVA 0x02E2F3A4
    internal static bool TryParseDateTimeIso(Newtonsoft.Json.Utilities.StringReference text, Newtonsoft.Json.DateTimeZoneHandling dateTimeZoneHandling, System.DateTime dt);
    // 0x0600022E  slot 65535  RVA 0x02E2F804
    internal static bool TryParseDateTimeOffsetIso(Newtonsoft.Json.Utilities.StringReference text, System.DateTimeOffset dt);
    // 0x0600022F  slot 65535  RVA 0x02E2F778
    private static System.DateTime CreateDateTime(Newtonsoft.Json.Utilities.DateTimeParser dateTimeParser);
    // 0x06000230  slot 65535  RVA 0x02E2F9B4
    internal static bool TryParseDateTime(Newtonsoft.Json.Utilities.StringReference s, Newtonsoft.Json.DateTimeZoneHandling dateTimeZoneHandling, string dateFormatString, System.Globalization.CultureInfo culture, System.DateTime dt);
    // 0x06000231  slot 65535  RVA 0x02E2FE8C
    internal static bool TryParseDateTime(string s, Newtonsoft.Json.DateTimeZoneHandling dateTimeZoneHandling, string dateFormatString, System.Globalization.CultureInfo culture, System.DateTime dt);
    // 0x06000232  slot 65535  RVA 0x02E30190
    internal static bool TryParseDateTimeOffset(Newtonsoft.Json.Utilities.StringReference s, string dateFormatString, System.Globalization.CultureInfo culture, System.DateTimeOffset dt);
    // 0x06000233  slot 65535  RVA 0x02E305EC
    internal static bool TryParseDateTimeOffset(string s, string dateFormatString, System.Globalization.CultureInfo culture, System.DateTimeOffset dt);
    // 0x06000234  slot 65535  RVA 0x02E30904
    private static bool TryParseMicrosoftDate(Newtonsoft.Json.Utilities.StringReference text, long ticks, System.TimeSpan offset, System.DateTimeKind kind);
    // 0x06000235  slot 65535  RVA 0x02E2FC10
    private static bool TryParseDateTimeMicrosoft(Newtonsoft.Json.Utilities.StringReference text, Newtonsoft.Json.DateTimeZoneHandling dateTimeZoneHandling, System.DateTime dt);
    // 0x06000236  slot 65535  RVA 0x02E2FD90
    private static bool TryParseDateTimeExact(string text, Newtonsoft.Json.DateTimeZoneHandling dateTimeZoneHandling, string dateFormatString, System.Globalization.CultureInfo culture, System.DateTime dt);
    // 0x06000237  slot 65535  RVA 0x02E303D4
    private static bool TryParseDateTimeOffsetMicrosoft(Newtonsoft.Json.Utilities.StringReference text, System.DateTimeOffset dt);
    // 0x06000238  slot 65535  RVA 0x02E30530
    private static bool TryParseDateTimeOffsetExact(string text, string dateFormatString, System.Globalization.CultureInfo culture, System.DateTimeOffset dt);
    // 0x06000239  slot 65535  RVA 0x02E30A9C
    private static bool TryReadOffset(Newtonsoft.Json.Utilities.StringReference offsetText, int startIndex, System.TimeSpan offset);
    // 0x0600023A  slot 65535  RVA 0x02E30C30
    internal static void WriteDateTimeString(System.IO.TextWriter writer, System.DateTime value, Newtonsoft.Json.DateFormatHandling format, string formatString, System.Globalization.CultureInfo culture);
    // 0x0600023B  slot 65535  RVA 0x02E30D7C
    internal static int WriteDateTimeString(char[] chars, int start, System.DateTime value, System.Nullable<System.TimeSpan> offset, System.DateTimeKind kind, Newtonsoft.Json.DateFormatHandling format);
    // 0x0600023C  slot 65535  RVA 0x02E31290
    internal static int WriteDefaultIsoDate(char[] chars, int start, System.DateTime dt);
    // 0x0600023D  slot 65535  RVA 0x02E31790
    private static void CopyIntToCharArray(char[] chars, int start, int value, int digits);
    // 0x0600023E  slot 65535  RVA 0x02E310EC
    internal static int WriteDateTimeOffset(char[] chars, int start, System.TimeSpan offset, Newtonsoft.Json.DateFormatHandling format);
    // 0x0600023F  slot 65535  RVA 0x02E31804
    internal static void WriteDateTimeOffsetString(System.IO.TextWriter writer, System.DateTimeOffset value, Newtonsoft.Json.DateFormatHandling format, string formatString, System.Globalization.CultureInfo culture);
    // 0x06000240  slot 65535  RVA 0x02E31548
    private static void GetDateValues(System.DateTime td, int year, int month, int day);
  }
}

namespace Newtonsoft.Json.Utilities
{
  // token 0x02000050
  internal interface IWrappedDictionary
  {
    // 0x06000241  slot 0  no body
    public virtual object get_UnderlyingDictionary();
    // 0x1700005D
    public T UnderlyingDictionary { get; set; }
  }
}

namespace Newtonsoft.Json.Utilities
{
  // token 0x02000051
  internal class DictionaryWrapper`2
  {
  }
}

namespace Newtonsoft.Json.Utilities
{
  // token 0x02000052
  internal class DynamicProxy`1
  {
    // 0x06000242  slot 4  no body
    public virtual System.Collections.Generic.IEnumerable<string> GetDynamicMemberNames(T instance);
    // 0x06000243  slot 65535  no body
    public void .ctor();
  }
}

  // token 0x02000054
  private sealed class Fallback : System.MulticastDelegate
  {
    // 0x06000250  slot 65535  no body
    public void .ctor(object object, System.IntPtr method);
    // 0x06000251  slot 13  no body
    public virtual System.Dynamic.DynamicMetaObject Invoke(System.Dynamic.DynamicMetaObject errorSuggestion);
    // 0x06000252  slot 14  no body
    public virtual System.IAsyncResult BeginInvoke(System.Dynamic.DynamicMetaObject errorSuggestion, System.AsyncCallback callback, object object);
    // 0x06000253  slot 15  no body
    public virtual System.Dynamic.DynamicMetaObject EndInvoke(System.IAsyncResult result);
  }

  // token 0x02000055
  private sealed class <>c__DisplayClass3_0
  {
    // 0x040001AA
    System.Dynamic.GetMemberBinder binder;
    // 0x040001AB
    Newtonsoft.Json.Utilities.DynamicProxyMetaObject<T> <>4__this;
    // 0x06000254  slot 65535  no body
    public void .ctor();
    // 0x06000255  slot 65535  no body
    internal System.Dynamic.DynamicMetaObject <BindGetMember>b__0(System.Dynamic.DynamicMetaObject e);
  }

  // token 0x02000056
  private sealed class <>c__DisplayClass4_0
  {
    // 0x040001AC
    System.Dynamic.SetMemberBinder binder;
    // 0x040001AD
    Newtonsoft.Json.Utilities.DynamicProxyMetaObject<T> <>4__this;
    // 0x040001AE
    System.Dynamic.DynamicMetaObject value;
    // 0x06000256  slot 65535  no body
    public void .ctor();
    // 0x06000257  slot 65535  no body
    internal System.Dynamic.DynamicMetaObject <BindSetMember>b__0(System.Dynamic.DynamicMetaObject e);
  }

  // token 0x02000057
  private sealed class <>c
  {
    // 0x040001AF
    <T> <>9;
    // 0x040001B0
    System.Func<System.Dynamic.DynamicMetaObject, System.Linq.Expressions.Expression> <>9__18_0;
    // 0x06000258  slot 65535  no body
    private static void .cctor();
    // 0x06000259  slot 65535  no body
    public void .ctor();
    // 0x0600025A  slot 65535  no body
    internal System.Linq.Expressions.Expression <GetArgs>b__18_0(System.Dynamic.DynamicMetaObject arg);
  }

namespace Newtonsoft.Json.Utilities
{
  // token 0x02000053
  internal sealed class DynamicProxyMetaObject`1 : System.Dynamic.DynamicMetaObject
  {
    // 0x040001A9
    Newtonsoft.Json.Utilities.DynamicProxy<T> _proxy;
    // 0x06000244  slot 65535  no body
    internal void .ctor(System.Linq.Expressions.Expression expression, T value, Newtonsoft.Json.Utilities.DynamicProxy<T> proxy);
    // 0x06000245  slot 65535  no body
    private bool IsOverridden(string method);
    // 0x06000246  slot 4  no body
    public virtual System.Dynamic.DynamicMetaObject BindGetMember(System.Dynamic.GetMemberBinder binder);
    // 0x06000247  slot 5  no body
    public virtual System.Dynamic.DynamicMetaObject BindSetMember(System.Dynamic.SetMemberBinder binder, System.Dynamic.DynamicMetaObject value);
    // 0x06000248  slot 65535  no body
    private static System.Linq.Expressions.Expression[] get_NoArgs();
    // 0x06000249  slot 65535  no body
    private static System.Collections.Generic.IEnumerable<System.Linq.Expressions.Expression> GetArgs(System.Dynamic.DynamicMetaObject[] args);
    // 0x0600024A  slot 65535  no body
    private static System.Linq.Expressions.ConstantExpression Constant(System.Dynamic.DynamicMetaObjectBinder binder);
    // 0x0600024B  slot 65535  no body
    private System.Dynamic.DynamicMetaObject CallMethodWithResult(string methodName, System.Dynamic.DynamicMetaObjectBinder binder, System.Collections.Generic.IEnumerable<System.Linq.Expressions.Expression> args, Fallback<T> fallback, Fallback<T> fallbackInvoke);
    // 0x0600024C  slot 65535  no body
    private System.Dynamic.DynamicMetaObject BuildCallMethodWithResult(string methodName, System.Dynamic.DynamicMetaObjectBinder binder, System.Collections.Generic.IEnumerable<System.Linq.Expressions.Expression> args, System.Dynamic.DynamicMetaObject fallbackResult, Fallback<T> fallbackInvoke);
    // 0x0600024D  slot 65535  no body
    private System.Dynamic.DynamicMetaObject CallMethodReturnLast(string methodName, System.Dynamic.DynamicMetaObjectBinder binder, System.Collections.Generic.IEnumerable<System.Linq.Expressions.Expression> args, Fallback<T> fallback);
    // 0x0600024E  slot 65535  no body
    private System.Dynamic.BindingRestrictions GetRestrictions();
    // 0x0600024F  slot 6  no body
    public virtual System.Collections.Generic.IEnumerable<string> GetDynamicMemberNames();
    // 0x1700005E
    public T NoArgs { get; set; }
  }
}

  // token 0x02000059
  internal sealed interface BinderWrapper
  {
    // 0x040001B1
    object _getCSharpArgumentInfoArray;
    // 0x040001B2
    object _setCSharpArgumentInfoArray;
    // 0x040001B3
    Newtonsoft.Json.Utilities.MethodCall<object, object> _getMemberCall;
    // 0x040001B4
    Newtonsoft.Json.Utilities.MethodCall<object, object> _setMemberCall;
    // 0x040001B5
    bool _init;
    // 0x0600025C  slot 65535  RVA 0x043241D8
    private static void Init();
    // 0x0600025D  slot 65535  RVA 0x043243E8
    private static object CreateSharpArgumentInfoArray(int[] values);
    // 0x0600025E  slot 65535  RVA 0x043246D4
    private static void CreateMemberCalls();
    // 0x0600025F  slot 65535  RVA 0x04324BC4
    public static System.Runtime.CompilerServices.CallSiteBinder GetMember(string name, System.Type context);
    // 0x06000260  slot 65535  RVA 0x04324DBC
    public static System.Runtime.CompilerServices.CallSiteBinder SetMember(string name, System.Type context);
  }

namespace Newtonsoft.Json.Utilities
{
  // token 0x02000058
  internal sealed interface DynamicUtils
  {
    // 0x0600025B  slot 65535  RVA 0x02E3C6B8
    public static System.Collections.Generic.IEnumerable<string> GetDynamicMemberNames(System.Dynamic.IDynamicMetaObjectProvider dynamicProvider);
  }
}

namespace Newtonsoft.Json.Utilities
{
  // token 0x0200005A
  internal class NoThrowGetBinderMember : System.Dynamic.GetMemberBinder
  {
    // 0x040001B6
    System.Dynamic.GetMemberBinder _innerBinder;
    // 0x06000261  slot 65535  RVA 0x03E1F900
    public void .ctor(System.Dynamic.GetMemberBinder innerBinder);
    // 0x06000262  slot 9  RVA 0x03E1F93C
    public virtual System.Dynamic.DynamicMetaObject FallbackGetMember(System.Dynamic.DynamicMetaObject target, System.Dynamic.DynamicMetaObject errorSuggestion);
  }
}

namespace Newtonsoft.Json.Utilities
{
  // token 0x0200005B
  internal class NoThrowSetBinderMember : System.Dynamic.SetMemberBinder
  {
    // 0x040001B7
    System.Dynamic.SetMemberBinder _innerBinder;
    // 0x06000263  slot 65535  RVA 0x03E1FABC
    public void .ctor(System.Dynamic.SetMemberBinder innerBinder);
    // 0x06000264  slot 9  RVA 0x03E1FAF8
    public virtual System.Dynamic.DynamicMetaObject FallbackSetMember(System.Dynamic.DynamicMetaObject target, System.Dynamic.DynamicMetaObject value, System.Dynamic.DynamicMetaObject errorSuggestion);
  }
}

namespace Newtonsoft.Json.Utilities
{
  // token 0x0200005C
  internal class NoThrowExpressionVisitor : System.Linq.Expressions.ExpressionVisitor
  {
    // 0x040001B8
    object ErrorResult;
    // 0x06000265  slot 7  RVA 0x03E1F778
    protected virtual System.Linq.Expressions.Expression VisitConditional(System.Linq.Expressions.ConditionalExpression node);
    // 0x06000266  slot 65535  RVA 0x03E1F884
    public void .ctor();
    // 0x06000267  slot 65535  RVA 0x03E1F88C
    private static void .cctor();
  }
}

namespace Newtonsoft.Json.Utilities
{
  // token 0x0200005D
  internal class EnumInfo
  {
    // 0x040001B9
    bool IsFlags;
    // 0x040001BA
    ulong[] Values;
    // 0x040001BB
    string[] Names;
    // 0x040001BC
    string[] ResolvedNames;
    // 0x06000268  slot 65535  RVA 0x02E3D0DC
    public void .ctor(bool isFlags, ulong[] values, string[] names, string[] resolvedNames);
  }
}

  // token 0x0200005F
  private sealed class <>c
  {
    // 0x040001BF
    <>c <>9;
    // 0x040001C0
    System.Func<System.Runtime.Serialization.EnumMemberAttribute, string> <>9__3_0;
    // 0x06000272  slot 65535  RVA 0x04324FB4
    private static void .cctor();
    // 0x06000273  slot 65535  RVA 0x04325014
    public void .ctor();
    // 0x06000274  slot 65535  RVA 0x0432501C
    internal string <InitializeValuesAndNames>b__3_0(System.Runtime.Serialization.EnumMemberAttribute a);
  }

namespace Newtonsoft.Json.Utilities
{
  // token 0x0200005E
  internal sealed interface EnumUtils
  {
    // 0x040001BD
    Newtonsoft.Json.Utilities.ThreadSafeStore<Newtonsoft.Json.Utilities.StructMultiKey<System.Type, Newtonsoft.Json.Serialization.NamingStrategy>, Newtonsoft.Json.Utilities.EnumInfo> ValuesAndNamesPerEnum;
    // 0x040001BE
    Newtonsoft.Json.Serialization.CamelCaseNamingStrategy _camelCaseNamingStrategy;
    // 0x06000269  slot 65535  RVA 0x02E3D130
    private static Newtonsoft.Json.Utilities.EnumInfo InitializeValuesAndNames(Newtonsoft.Json.Utilities.StructMultiKey<System.Type, Newtonsoft.Json.Serialization.NamingStrategy> key);
    // 0x0600026A  slot 65535  RVA 0x02E3D9F0
    public static bool TryToString(System.Type enumType, object value, Newtonsoft.Json.Serialization.NamingStrategy namingStrategy, string name);
    // 0x0600026B  slot 65535  RVA 0x02E3DB88
    private static string InternalFlagsFormat(Newtonsoft.Json.Utilities.EnumInfo entry, ulong result);
    // 0x0600026C  slot 65535  RVA 0x02E3DD2C
    public static Newtonsoft.Json.Utilities.EnumInfo GetEnumValuesAndNames(System.Type enumType);
    // 0x0600026D  slot 65535  RVA 0x02E3D6AC
    private static ulong ToUInt64(object value);
    // 0x0600026E  slot 65535  RVA 0x02E3DDF4
    public static object ParseEnum(System.Type enumType, Newtonsoft.Json.Serialization.NamingStrategy namingStrategy, string value, bool disallowNumber);
    // 0x0600026F  slot 65535  RVA 0x02E3E798
    private static System.Nullable<int> MatchName(string value, string[] enumNames, string[] resolvedNames, int valueIndex, int valueSubstringLength, System.StringComparison comparison);
    // 0x06000270  slot 65535  RVA 0x02E3E694
    private static System.Nullable<int> FindIndexByName(string[] enumNames, string value, int valueIndex, int valueSubstringLength, System.StringComparison comparison);
    // 0x06000271  slot 65535  RVA 0x02E3E884
    private static void .cctor();
  }
}

namespace Newtonsoft.Json.Utilities
{
  // token 0x02000060
  internal class FSharpFunction
  {
    // 0x040001C1
    object _instance;
    // 0x040001C2
    Newtonsoft.Json.Utilities.MethodCall<object, object> _invoker;
    // 0x06000275  slot 65535  RVA 0x02E3F7BC
    public void .ctor(object instance, Newtonsoft.Json.Utilities.MethodCall<object, object> invoker);
    // 0x06000276  slot 65535  RVA 0x02E3B93C
    public object Invoke(object[] args);
  }
}

  // token 0x02000062
  private sealed class <>c__DisplayClass52_0
  {
    // 0x040001D1
    Newtonsoft.Json.Utilities.MethodCall<object, object> call;
    // 0x040001D2
    Newtonsoft.Json.Utilities.MethodCall<object, object> invoke;
    // 0x06000293  slot 65535  RVA 0x04325034
    public void .ctor();
    // 0x06000294  slot 65535  RVA 0x0432503C
    internal object <CreateFSharpFuncCall>b__0(object target, object[] args);
  }

  // token 0x02000063
  private sealed class <>c__DisplayClass55_0`2
  {
    // 0x040001D3
    Newtonsoft.Json.Serialization.ObjectConstructor<object> ctorDelegate;
    // 0x06000295  slot 65535  no body
    public void .ctor();
    // 0x06000296  slot 65535  no body
    internal object <BuildMapCreator>b__0(object[] args);
  }

  // token 0x02000064
  private sealed class <>c__55`2
  {
    // 0x040001D4
    <TKey, TValue> <>9;
    // 0x040001D5
    System.Func<System.Collections.Generic.KeyValuePair<TKey, TValue>, System.Tuple<TKey, TValue>> <>9__55_1;
    // 0x06000297  slot 65535  no body
    private static void .cctor();
    // 0x06000298  slot 65535  no body
    public void .ctor();
    // 0x06000299  slot 65535  no body
    internal System.Tuple<TKey, TValue> <BuildMapCreator>b__55_1(System.Collections.Generic.KeyValuePair<TKey, TValue> kv);
  }

namespace Newtonsoft.Json.Utilities
{
  // token 0x02000061
  internal class FSharpUtils
  {
    // 0x040001C3
    object Lock;
    // 0x040001C4
    Newtonsoft.Json.Utilities.FSharpUtils _instance;
    // 0x040001C5
    System.Reflection.MethodInfo _ofSeq;
    // 0x040001C6
    System.Type _mapType;
    // 0x040001C7
    System.Reflection.Assembly <FSharpCoreAssembly>k__BackingField;
    // 0x040001C8
    Newtonsoft.Json.Utilities.MethodCall<object, object> <IsUnion>k__BackingField;
    // 0x040001C9
    Newtonsoft.Json.Utilities.MethodCall<object, object> <GetUnionCases>k__BackingField;
    // 0x040001CA
    Newtonsoft.Json.Utilities.MethodCall<object, object> <PreComputeUnionTagReader>k__BackingField;
    // 0x040001CB
    Newtonsoft.Json.Utilities.MethodCall<object, object> <PreComputeUnionReader>k__BackingField;
    // 0x040001CC
    Newtonsoft.Json.Utilities.MethodCall<object, object> <PreComputeUnionConstructor>k__BackingField;
    // 0x040001CD
    System.Func<object, object> <GetUnionCaseInfoDeclaringType>k__BackingField;
    // 0x040001CE
    System.Func<object, object> <GetUnionCaseInfoName>k__BackingField;
    // 0x040001CF
    System.Func<object, object> <GetUnionCaseInfoTag>k__BackingField;
    // 0x040001D0
    Newtonsoft.Json.Utilities.MethodCall<object, object> <GetUnionCaseInfoFields>k__BackingField;
    // 0x06000277  slot 65535  RVA 0x02E3F7F4
    private void .ctor(System.Reflection.Assembly fsharpCoreAssembly);
    // 0x06000278  slot 65535  RVA 0x02E3FF5C
    public static Newtonsoft.Json.Utilities.FSharpUtils get_Instance();
    // 0x06000279  slot 65535  RVA 0x02E3FFC0
    private void set_FSharpCoreAssembly(System.Reflection.Assembly value);
    // 0x0600027A  slot 65535  RVA 0x02E3FFC8
    public Newtonsoft.Json.Utilities.MethodCall<object, object> get_IsUnion();
    // 0x0600027B  slot 65535  RVA 0x02E3FFD0
    private void set_IsUnion(Newtonsoft.Json.Utilities.MethodCall<object, object> value);
    // 0x0600027C  slot 65535  RVA 0x02E3FFD8
    public Newtonsoft.Json.Utilities.MethodCall<object, object> get_GetUnionCases();
    // 0x0600027D  slot 65535  RVA 0x02E3FFE0
    private void set_GetUnionCases(Newtonsoft.Json.Utilities.MethodCall<object, object> value);
    // 0x0600027E  slot 65535  RVA 0x02E3FFE8
    public Newtonsoft.Json.Utilities.MethodCall<object, object> get_PreComputeUnionTagReader();
    // 0x0600027F  slot 65535  RVA 0x02E3FFF0
    private void set_PreComputeUnionTagReader(Newtonsoft.Json.Utilities.MethodCall<object, object> value);
    // 0x06000280  slot 65535  RVA 0x02E3FFF8
    public Newtonsoft.Json.Utilities.MethodCall<object, object> get_PreComputeUnionReader();
    // 0x06000281  slot 65535  RVA 0x02E40000
    private void set_PreComputeUnionReader(Newtonsoft.Json.Utilities.MethodCall<object, object> value);
    // 0x06000282  slot 65535  RVA 0x02E40008
    public Newtonsoft.Json.Utilities.MethodCall<object, object> get_PreComputeUnionConstructor();
    // 0x06000283  slot 65535  RVA 0x02E40010
    private void set_PreComputeUnionConstructor(Newtonsoft.Json.Utilities.MethodCall<object, object> value);
    // 0x06000284  slot 65535  RVA 0x02E40018
    public System.Func<object, object> get_GetUnionCaseInfoDeclaringType();
    // 0x06000285  slot 65535  RVA 0x02E40020
    private void set_GetUnionCaseInfoDeclaringType(System.Func<object, object> value);
    // 0x06000286  slot 65535  RVA 0x02E40028
    public System.Func<object, object> get_GetUnionCaseInfoName();
    // 0x06000287  slot 65535  RVA 0x02E40030
    private void set_GetUnionCaseInfoName(System.Func<object, object> value);
    // 0x06000288  slot 65535  RVA 0x02E40038
    public System.Func<object, object> get_GetUnionCaseInfoTag();
    // 0x06000289  slot 65535  RVA 0x02E40040
    private void set_GetUnionCaseInfoTag(System.Func<object, object> value);
    // 0x0600028A  slot 65535  RVA 0x02E40048
    public Newtonsoft.Json.Utilities.MethodCall<object, object> get_GetUnionCaseInfoFields();
    // 0x0600028B  slot 65535  RVA 0x02E40050
    private void set_GetUnionCaseInfoFields(Newtonsoft.Json.Utilities.MethodCall<object, object> value);
    // 0x0600028C  slot 65535  RVA 0x02E3C398
    public static void EnsureInitialized(System.Reflection.Assembly fsharpCoreAssembly);
    // 0x0600028D  slot 65535  RVA 0x02E3FCD0
    private static System.Reflection.MethodInfo GetMethodWithNonPublicFallback(System.Type type, string methodName, System.Reflection.BindingFlags bindingFlags);
    // 0x0600028E  slot 65535  RVA 0x02E3FD48
    private static Newtonsoft.Json.Utilities.MethodCall<object, object> CreateFSharpFuncCall(System.Type type, string methodName);
    // 0x0600028F  slot 65535  RVA 0x02E40058
    public Newtonsoft.Json.Serialization.ObjectConstructor<object> CreateSeq(System.Type t);
    // 0x06000290  slot 65535  RVA 0x02E40168
    public Newtonsoft.Json.Serialization.ObjectConstructor<object> CreateMap(System.Type keyType, System.Type valueType);
    // 0x06000291  slot 65535  no body
    public Newtonsoft.Json.Serialization.ObjectConstructor<object> BuildMapCreator();
    // 0x06000292  slot 65535  RVA 0x02E40318
    private static void .cctor();
    // 0x1700005F
    public T Instance { get; set; }
    // 0x17000060
    public void FSharpCoreAssembly { get; set; }
    // 0x17000061
    public T IsUnion { get; set; }
    // 0x17000062
    public T GetUnionCases { get; set; }
    // 0x17000063
    public T PreComputeUnionTagReader { get; set; }
    // 0x17000064
    public T PreComputeUnionReader { get; set; }
    // 0x17000065
    public T PreComputeUnionConstructor { get; set; }
    // 0x17000066
    public ArrayType GetUnionCaseInfoDeclaringType { get; set; }
    // 0x17000067
    public ReturnType GetUnionCaseInfoName { get; set; }
    // 0x17000068
    public FieldType GetUnionCaseInfoTag { get; set; }
    // 0x17000069
    public FieldType GetUnionCaseInfoFields { get; set; }
  }
}

  // token 0x02000066
  internal class ImmutableCollectionTypeInfo
  {
    // 0x040001D8
    string <ContractTypeName>k__BackingField;
    // 0x040001D9
    string <CreatedTypeName>k__BackingField;
    // 0x040001DA
    string <BuilderTypeName>k__BackingField;
    // 0x0600029D  slot 65535  RVA 0x043253B4
    public void .ctor(string contractTypeName, string createdTypeName, string builderTypeName);
    // 0x0600029E  slot 65535  RVA 0x043253F4
    public string get_ContractTypeName();
    // 0x0600029F  slot 65535  RVA 0x043253FC
    public void set_ContractTypeName(string value);
    // 0x060002A0  slot 65535  RVA 0x04325404
    public string get_CreatedTypeName();
    // 0x060002A1  slot 65535  RVA 0x0432540C
    public void set_CreatedTypeName(string value);
    // 0x060002A2  slot 65535  RVA 0x04325414
    public string get_BuilderTypeName();
    // 0x060002A3  slot 65535  RVA 0x0432541C
    public void set_BuilderTypeName(string value);
    // 0x1700006A
    public T ContractTypeName { get; set; }
    // 0x1700006B
    public T CreatedTypeName { get; set; }
    // 0x1700006C
    public T BuilderTypeName { get; set; }
  }

  // token 0x02000067
  private sealed class <>c__DisplayClass24_0
  {
    // 0x040001DB
    string name;
    // 0x060002A4  slot 65535  RVA 0x0432535C
    public void .ctor();
    // 0x060002A5  slot 65535  RVA 0x04325364
    internal bool <TryBuildImmutableForArrayContract>b__0(ImmutableCollectionTypeInfo d);
  }

  // token 0x02000068
  private sealed class <>c
  {
    // 0x040001DC
    <>c <>9;
    // 0x040001DD
    System.Func<System.Reflection.MethodInfo, bool> <>9__24_1;
    // 0x040001DE
    System.Func<System.Reflection.MethodInfo, bool> <>9__25_1;
    // 0x060002A6  slot 65535  RVA 0x043250EC
    private static void .cctor();
    // 0x060002A7  slot 65535  RVA 0x0432514C
    public void .ctor();
    // 0x060002A8  slot 65535  RVA 0x04325154
    internal bool <TryBuildImmutableForArrayContract>b__24_1(System.Reflection.MethodInfo m);
    // 0x060002A9  slot 65535  RVA 0x043251EC
    internal bool <TryBuildImmutableForDictionaryContract>b__25_1(System.Reflection.MethodInfo m);
  }

  // token 0x02000069
  private sealed class <>c__DisplayClass25_0
  {
    // 0x040001DF
    string name;
    // 0x060002AA  slot 65535  RVA 0x04325388
    public void .ctor();
    // 0x060002AB  slot 65535  RVA 0x04325390
    internal bool <TryBuildImmutableForDictionaryContract>b__0(ImmutableCollectionTypeInfo d);
  }

namespace Newtonsoft.Json.Utilities
{
  // token 0x02000065
  internal sealed interface ImmutableCollectionsUtils
  {
    // 0x040001D6
    System.Collections.Generic.IList<ImmutableCollectionTypeInfo> ArrayContractImmutableCollectionDefinitions;
    // 0x040001D7
    System.Collections.Generic.IList<ImmutableCollectionTypeInfo> DictionaryContractImmutableCollectionDefinitions;
    // 0x0600029A  slot 65535  RVA 0x032E3370
    internal static bool TryBuildImmutableForArrayContract(System.Type underlyingType, System.Type collectionItemType, System.Type createdType, Newtonsoft.Json.Serialization.ObjectConstructor<object> parameterizedCreator);
    // 0x0600029B  slot 65535  RVA 0x032E380C
    internal static bool TryBuildImmutableForDictionaryContract(System.Type underlyingType, System.Type keyItemType, System.Type valueItemType, System.Type createdType, Newtonsoft.Json.Serialization.ObjectConstructor<object> parameterizedCreator);
    // 0x0600029C  slot 65535  RVA 0x032E3D04
    private static void .cctor();
  }
}

namespace Newtonsoft.Json.Utilities
{
  // token 0x0200006A
  internal sealed interface BufferUtils
  {
    // 0x060002AC  slot 65535  RVA 0x02E272C0
    public static char[] RentBuffer(Newtonsoft.Json.IArrayPool<char> bufferPool, int minSize);
    // 0x060002AD  slot 65535  RVA 0x02E273A0
    public static void ReturnBuffer(Newtonsoft.Json.IArrayPool<char> bufferPool, char[] buffer);
    // 0x060002AE  slot 65535  RVA 0x02E27468
    public static char[] EnsureBufferSize(Newtonsoft.Json.IArrayPool<char> bufferPool, int size, char[] buffer);
  }
}

namespace Newtonsoft.Json.Utilities
{
  // token 0x0200006B
  internal sealed interface JavaScriptUtils
  {
    // 0x040001E0
    bool[] SingleQuoteCharEscapeFlags;
    // 0x040001E1
    bool[] DoubleQuoteCharEscapeFlags;
    // 0x040001E2
    bool[] HtmlCharEscapeFlags;
    // 0x060002AF  slot 65535  RVA 0x032F9228
    private static void .cctor();
    // 0x060002B0  slot 65535  RVA 0x032F9C68
    public static bool[] GetCharEscapeFlags(Newtonsoft.Json.StringEscapeHandling stringEscapeHandling, char quoteChar);
    // 0x060002B1  slot 65535  RVA 0x032F9D40
    public static bool ShouldEscapeJavaScriptString(string s, bool[] charEscapeFlags);
    // 0x060002B2  slot 65535  RVA 0x032F9DDC
    public static void WriteEscapedJavaScriptString(System.IO.TextWriter writer, string s, char delimiter, bool appendDelimiters, bool[] charEscapeFlags, Newtonsoft.Json.StringEscapeHandling stringEscapeHandling, Newtonsoft.Json.IArrayPool<char> bufferPool, char[] writeBuffer);
    // 0x060002B3  slot 65535  RVA 0x032FA494
    public static string ToEscapedJavaScriptString(string value, char delimiter, bool appendDelimiters, Newtonsoft.Json.StringEscapeHandling stringEscapeHandling);
    // 0x060002B4  slot 65535  RVA 0x032FA3CC
    private static int FirstCharToEscape(string s, bool[] charEscapeFlags, Newtonsoft.Json.StringEscapeHandling stringEscapeHandling);
    // 0x060002B5  slot 65535  RVA 0x032FA690
    public static bool TryGetDateFromConstructorJson(Newtonsoft.Json.JsonReader reader, System.DateTime dateTime, string errorMessage);
    // 0x060002B6  slot 65535  RVA 0x032FAA3C
    private static bool TryGetDateConstructorValue(Newtonsoft.Json.JsonReader reader, System.Nullable<long> integer, string errorMessage);
  }
}

namespace Newtonsoft.Json.Utilities
{
  // token 0x0200006C
  internal sealed interface JsonTokenUtils
  {
    // 0x060002B7  slot 65535  RVA 0x03E170A4
    internal static bool IsEndToken(Newtonsoft.Json.JsonToken token);
    // 0x060002B8  slot 65535  RVA 0x03E170B4
    internal static bool IsStartToken(Newtonsoft.Json.JsonToken token);
    // 0x060002B9  slot 65535  RVA 0x03E170C4
    internal static bool IsPrimitiveToken(Newtonsoft.Json.JsonToken token);
  }
}

  // token 0x0200006E
  private sealed class <>c__DisplayClass3_0
  {
    // 0x040001E4
    System.Reflection.ConstructorInfo c;
    // 0x040001E5
    System.Reflection.MethodBase method;
    // 0x060002C4  slot 65535  RVA 0x043265E8
    public void .ctor();
    // 0x060002C5  slot 65535  RVA 0x043265F0
    internal object <CreateParameterizedConstructor>b__0(object[] a);
    // 0x060002C6  slot 65535  RVA 0x0432660C
    internal object <CreateParameterizedConstructor>b__1(object[] a);
  }

  // token 0x0200006F
  private sealed class <>c__DisplayClass4_0`1
  {
    // 0x040001E6
    System.Reflection.ConstructorInfo c;
    // 0x040001E7
    System.Reflection.MethodBase method;
    // 0x060002C7  slot 65535  no body
    public void .ctor();
    // 0x060002C8  slot 65535  no body
    internal object <CreateMethodCall>b__0(T o, object[] a);
    // 0x060002C9  slot 65535  no body
    internal object <CreateMethodCall>b__1(T o, object[] a);
  }

  // token 0x02000070
  private sealed class <>c__DisplayClass5_0`1
  {
    // 0x040001E8
    System.Type type;
    // 0x040001E9
    System.Reflection.ConstructorInfo constructorInfo;
    // 0x060002CA  slot 65535  no body
    public void .ctor();
    // 0x060002CB  slot 65535  no body
    internal T <CreateDefaultConstructor>b__0();
    // 0x060002CC  slot 65535  no body
    internal T <CreateDefaultConstructor>b__1();
  }

  // token 0x02000071
  private sealed class <>c__DisplayClass6_0`1
  {
    // 0x040001EA
    System.Reflection.PropertyInfo propertyInfo;
    // 0x060002CD  slot 65535  no body
    public void .ctor();
    // 0x060002CE  slot 65535  no body
    internal object <CreateGet>b__0(T o);
  }

  // token 0x02000072
  private sealed class <>c__DisplayClass7_0`1
  {
    // 0x040001EB
    System.Reflection.FieldInfo fieldInfo;
    // 0x060002CF  slot 65535  no body
    public void .ctor();
    // 0x060002D0  slot 65535  no body
    internal object <CreateGet>b__0(T o);
  }

  // token 0x02000073
  private sealed class <>c__DisplayClass8_0`1
  {
    // 0x040001EC
    System.Reflection.FieldInfo fieldInfo;
    // 0x060002D1  slot 65535  no body
    public void .ctor();
    // 0x060002D2  slot 65535  no body
    internal void <CreateSet>b__0(T o, object v);
  }

  // token 0x02000074
  private sealed class <>c__DisplayClass9_0`1
  {
    // 0x040001ED
    System.Reflection.PropertyInfo propertyInfo;
    // 0x060002D3  slot 65535  no body
    public void .ctor();
    // 0x060002D4  slot 65535  no body
    internal void <CreateSet>b__0(T o, object v);
  }

namespace Newtonsoft.Json.Utilities
{
  // token 0x0200006D
  internal class LateBoundReflectionDelegateFactory : Newtonsoft.Json.Utilities.ReflectionDelegateFactory
  {
    // 0x040001E3
    Newtonsoft.Json.Utilities.LateBoundReflectionDelegateFactory _instance;
    // 0x060002BA  slot 65535  RVA 0x03E1EB80
    internal static Newtonsoft.Json.Utilities.ReflectionDelegateFactory get_Instance();
    // 0x060002BB  slot 5  RVA 0x03E1EBE4
    public virtual Newtonsoft.Json.Serialization.ObjectConstructor<object> CreateParameterizedConstructor(System.Reflection.MethodBase method);
    // 0x060002BC  slot 4  no body
    public virtual Newtonsoft.Json.Utilities.MethodCall<T, object> CreateMethodCall(System.Reflection.MethodBase method);
    // 0x060002BD  slot 6  no body
    public virtual System.Func<T> CreateDefaultConstructor(System.Type type);
    // 0x060002BE  slot 7  no body
    public virtual System.Func<T, object> CreateGet(System.Reflection.PropertyInfo propertyInfo);
    // 0x060002BF  slot 8  no body
    public virtual System.Func<T, object> CreateGet(System.Reflection.FieldInfo fieldInfo);
    // 0x060002C0  slot 9  no body
    public virtual System.Action<T, object> CreateSet(System.Reflection.FieldInfo fieldInfo);
    // 0x060002C1  slot 10  no body
    public virtual System.Action<T, object> CreateSet(System.Reflection.PropertyInfo propertyInfo);
    // 0x060002C2  slot 65535  RVA 0x03E1ED44
    public void .ctor();
    // 0x060002C3  slot 65535  RVA 0x03E1ED54
    private static void .cctor();
    // 0x1700006D
    public T Instance { get; set; }
  }
}

namespace Newtonsoft.Json.Utilities
{
  // token 0x02000075
  internal sealed interface MathUtils
  {
    // 0x060002D5  slot 65535  RVA 0x03E16E5C
    public static int IntLength(ulong i);
    // 0x060002D6  slot 65535  RVA 0x03E1EDB4
    public static char IntToHex(int n);
    // 0x060002D7  slot 65535  RVA 0x03E1EDCC
    public static bool ApproxEquals(double d1, double d2);
  }
}

namespace Newtonsoft.Json.Utilities
{
  // token 0x02000076
  internal sealed class MethodCall`2 : System.MulticastDelegate
  {
    // 0x060002D8  slot 65535  no body
    public void .ctor(object object, System.IntPtr method);
    // 0x060002D9  slot 13  no body
    public virtual TResult Invoke(T target, object[] args);
    // 0x060002DA  slot 14  no body
    public virtual System.IAsyncResult BeginInvoke(T target, object[] args, System.AsyncCallback callback, object object);
    // 0x060002DB  slot 15  no body
    public virtual TResult EndInvoke(System.IAsyncResult result);
  }
}

namespace Newtonsoft.Json.Utilities
{
  // token 0x02000077
  internal sealed interface MiscellaneousUtils
  {
    // 0x060002DC  slot 65535  RVA 0x03E1EE88
    public static bool ValueEquals(object objA, object objB);
    // 0x060002DD  slot 65535  RVA 0x03E1A568
    public static System.ArgumentOutOfRangeException CreateArgumentOutOfRangeException(string paramName, object actualValue, string message);
    // 0x060002DE  slot 65535  RVA 0x03E1F1A4
    public static string ToString(object value);
    // 0x060002DF  slot 65535  RVA 0x03E1F258
    public static int ByteArrayCompare(byte[] a1, byte[] a2);
    // 0x060002E0  slot 65535  RVA 0x03E1F318
    public static string GetPrefix(string qualifiedName);
    // 0x060002E1  slot 65535  RVA 0x03E1F3DC
    public static string GetLocalName(string qualifiedName);
    // 0x060002E2  slot 65535  RVA 0x03E1F344
    public static void GetQualifiedNameParts(string qualifiedName, string prefix, string localName);
    // 0x060002E3  slot 65535  RVA 0x03E1F408
    internal static System.Text.RegularExpressions.RegexOptions GetRegexOptions(string optionsText);
  }
}

namespace Newtonsoft.Json.Utilities
{
  // token 0x02000078
  internal interface ReflectionDelegateFactory
  {
    // 0x060002E4  slot 65535  no body
    public System.Func<T, object> CreateGet(System.Reflection.MemberInfo memberInfo);
    // 0x060002E5  slot 65535  no body
    public System.Action<T, object> CreateSet(System.Reflection.MemberInfo memberInfo);
    // 0x060002E6  slot 4  no body
    public virtual Newtonsoft.Json.Utilities.MethodCall<T, object> CreateMethodCall(System.Reflection.MethodBase method);
    // 0x060002E7  slot 5  no body
    public virtual Newtonsoft.Json.Serialization.ObjectConstructor<object> CreateParameterizedConstructor(System.Reflection.MethodBase method);
    // 0x060002E8  slot 6  no body
    public virtual System.Func<T> CreateDefaultConstructor(System.Type type);
    // 0x060002E9  slot 7  no body
    public virtual System.Func<T, object> CreateGet(System.Reflection.PropertyInfo propertyInfo);
    // 0x060002EA  slot 8  no body
    public virtual System.Func<T, object> CreateGet(System.Reflection.FieldInfo fieldInfo);
    // 0x060002EB  slot 9  no body
    public virtual System.Action<T, object> CreateSet(System.Reflection.FieldInfo fieldInfo);
    // 0x060002EC  slot 10  no body
    public virtual System.Action<T, object> CreateSet(System.Reflection.PropertyInfo propertyInfo);
    // 0x060002ED  slot 65535  RVA 0x03E1ED4C
    protected void .ctor();
  }
}

namespace Newtonsoft.Json.Utilities
{
  // token 0x02000079
  internal class ReflectionMember
  {
    // 0x040001EE
    System.Type <MemberType>k__BackingField;
    // 0x040001EF
    System.Func<object, object> <Getter>k__BackingField;
    // 0x040001F0
    System.Action<object, object> <Setter>k__BackingField;
    // 0x060002EE  slot 65535  RVA 0x03E1FDD8
    public System.Type get_MemberType();
    // 0x060002EF  slot 65535  RVA 0x03E1FDE0
    public void set_MemberType(System.Type value);
    // 0x060002F0  slot 65535  RVA 0x03E1FDE8
    public System.Func<object, object> get_Getter();
    // 0x060002F1  slot 65535  RVA 0x03E1FDF0
    public void set_Getter(System.Func<object, object> value);
    // 0x060002F2  slot 65535  RVA 0x03E1FDF8
    public System.Action<object, object> get_Setter();
    // 0x060002F3  slot 65535  RVA 0x03E1FE00
    public void set_Setter(System.Action<object, object> value);
    // 0x060002F4  slot 65535  RVA 0x03E1FE08
    public void .ctor();
    // 0x1700006E
    public T MemberType { get; set; }
    // 0x1700006F
    public T Getter { get; set; }
    // 0x17000070
    public T Setter { get; set; }
  }
}

  // token 0x0200007B
  private sealed class <>c__DisplayClass11_0
  {
    // 0x040001F3
    System.Func<object> ctor;
    // 0x060002FD  slot 65535  RVA 0x04326630
    public void .ctor();
    // 0x060002FE  slot 65535  RVA 0x04326638
    internal object <Create>b__0(object[] args);
  }

  // token 0x0200007C
  private sealed class <>c__DisplayClass11_1
  {
    // 0x040001F4
    Newtonsoft.Json.Utilities.MethodCall<object, object> call;
    // 0x060002FF  slot 65535  RVA 0x0432668C
    public void .ctor();
    // 0x06000300  slot 65535  RVA 0x04326694
    internal object <Create>b__1(object target);
  }

  // token 0x0200007D
  private sealed class <>c__DisplayClass11_2
  {
    // 0x040001F5
    Newtonsoft.Json.Utilities.MethodCall<object, object> call;
    // 0x06000301  slot 65535  RVA 0x04326794
    public void .ctor();
    // 0x06000302  slot 65535  RVA 0x0432679C
    internal void <Create>b__2(object target, object arg);
  }

namespace Newtonsoft.Json.Utilities
{
  // token 0x0200007A
  internal class ReflectionObject
  {
    // 0x040001F1
    Newtonsoft.Json.Serialization.ObjectConstructor<object> <Creator>k__BackingField;
    // 0x040001F2
    System.Collections.Generic.IDictionary<string, Newtonsoft.Json.Utilities.ReflectionMember> <Members>k__BackingField;
    // 0x060002F5  slot 65535  RVA 0x03E1FE10
    public Newtonsoft.Json.Serialization.ObjectConstructor<object> get_Creator();
    // 0x060002F6  slot 65535  RVA 0x03E1FE18
    public System.Collections.Generic.IDictionary<string, Newtonsoft.Json.Utilities.ReflectionMember> get_Members();
    // 0x060002F7  slot 65535  RVA 0x03E1FE20
    private void .ctor(Newtonsoft.Json.Serialization.ObjectConstructor<object> creator);
    // 0x060002F8  slot 65535  RVA 0x03E18B24
    public object GetValue(object target, string member);
    // 0x060002F9  slot 65535  RVA 0x03E1FEA8
    public void SetValue(object target, string member, object value);
    // 0x060002FA  slot 65535  RVA 0x03E1E2CC
    public System.Type GetType(string member);
    // 0x060002FB  slot 65535  RVA 0x03E18B18
    public static Newtonsoft.Json.Utilities.ReflectionObject Create(System.Type t, string[] memberNames);
    // 0x060002FC  slot 65535  RVA 0x03E1D778
    public static Newtonsoft.Json.Utilities.ReflectionObject Create(System.Type t, System.Reflection.MethodBase creator, string[] memberNames);
    // 0x17000071
    public T Creator { get; set; }
    // 0x17000072
    public T Members { get; set; }
  }
}

  // token 0x0200007F
  private sealed class <>c
  {
    // 0x040001F7
    <>c <>9;
    // 0x040001F8
    System.Func<System.Reflection.ConstructorInfo, bool> <>9__11_0;
    // 0x040001F9
    System.Func<System.Reflection.MemberInfo, string> <>9__31_0;
    // 0x040001FA
    System.Func<System.Reflection.ParameterInfo, System.Type> <>9__39_0;
    // 0x040001FB
    System.Func<System.Reflection.FieldInfo, bool> <>9__41_0;
    // 0x06000331  slot 65535  RVA 0x04326870
    private static void .cctor();
    // 0x06000332  slot 65535  RVA 0x043268D0
    public void .ctor();
    // 0x06000333  slot 65535  RVA 0x043268D8
    internal bool <GetDefaultConstructor>b__11_0(System.Reflection.ConstructorInfo c);
    // 0x06000334  slot 65535  RVA 0x04326948
    internal string <GetFieldsAndProperties>b__31_0(System.Reflection.MemberInfo m);
    // 0x06000335  slot 65535  RVA 0x04326968
    internal System.Type <GetMemberInfoFromType>b__39_0(System.Reflection.ParameterInfo p);
    // 0x06000336  slot 65535  RVA 0x04326988
    internal bool <GetChildPrivateFields>b__41_0(System.Reflection.FieldInfo f);
  }

  // token 0x02000080
  private sealed class <>c__DisplayClass31_0
  {
    // 0x040001FC
    System.Reflection.MemberInfo memberInfo;
    // 0x06000337  slot 65535  RVA 0x043269A4
    public void .ctor();
    // 0x06000338  slot 65535  RVA 0x043269AC
    internal bool <GetFieldsAndProperties>b__1(System.Reflection.MemberInfo m);
  }

  // token 0x02000081
  private sealed class <>c__DisplayClass44_0
  {
    // 0x040001FD
    System.Reflection.PropertyInfo subTypeProperty;
    // 0x06000339  slot 65535  RVA 0x04326A5C
    public void .ctor();
    // 0x0600033A  slot 65535  RVA 0x04326A64
    internal bool <GetChildPrivateProperties>b__0(System.Reflection.PropertyInfo p);
    // 0x0600033B  slot 65535  RVA 0x04326AC4
    internal bool <GetChildPrivateProperties>b__1(System.Reflection.PropertyInfo p);
  }

  // token 0x02000082
  private sealed class <>c__DisplayClass44_1
  {
    // 0x040001FE
    System.Type subTypePropertyDeclaringType;
    // 0x040001FF
    <>c__DisplayClass44_0 CS$<>8__locals1;
    // 0x0600033C  slot 65535  RVA 0x04326BC8
    public void .ctor();
    // 0x0600033D  slot 65535  RVA 0x04326BD0
    internal bool <GetChildPrivateProperties>b__2(System.Reflection.PropertyInfo p);
  }

  // token 0x02000083
  private sealed class <>c__DisplayClass45_0
  {
    // 0x04000200
    string method;
    // 0x04000201
    System.Type methodDeclaringType;
    // 0x0600033E  slot 65535  RVA 0x04326D04
    public void .ctor();
    // 0x0600033F  slot 65535  RVA 0x04326D0C
    internal bool <IsMethodOverridden>b__0(System.Reflection.MethodInfo info);
  }

namespace Newtonsoft.Json.Utilities
{
  // token 0x0200007E
  internal sealed interface ReflectionUtils
  {
    // 0x040001F6
    System.Type[] EmptyTypes;
    // 0x06000303  slot 65535  RVA 0x03E20568
    private static void .cctor();
    // 0x06000304  slot 65535  RVA 0x03E17688
    public static bool IsVirtual(System.Reflection.PropertyInfo propertyInfo);
    // 0x06000305  slot 65535  RVA 0x03E205EC
    public static System.Reflection.MethodInfo GetBaseDefinition(System.Reflection.PropertyInfo propertyInfo);
    // 0x06000306  slot 65535  RVA 0x03E206B8
    public static bool IsPublic(System.Reflection.PropertyInfo property);
    // 0x06000307  slot 65535  RVA 0x03E2074C
    public static System.Type GetObjectType(object v);
    // 0x06000308  slot 65535  RVA 0x03E2075C
    public static string GetTypeName(System.Type t, Newtonsoft.Json.TypeNameAssemblyFormatHandling assemblyFormat, Newtonsoft.Json.Serialization.ISerializationBinder binder);
    // 0x06000309  slot 65535  RVA 0x03E20848
    private static string GetFullyQualifiedTypeName(System.Type t, Newtonsoft.Json.Serialization.ISerializationBinder binder);
    // 0x0600030A  slot 65535  RVA 0x03E20994
    private static string RemoveAssemblyDetails(string fullyQualifiedTypeName);
    // 0x0600030B  slot 65535  RVA 0x03E1811C
    public static bool HasDefaultConstructor(System.Type t, bool nonPublic);
    // 0x0600030C  slot 65535  RVA 0x03E20C24
    public static System.Reflection.ConstructorInfo GetDefaultConstructor(System.Type t);
    // 0x0600030D  slot 65535  RVA 0x03E20AD0
    public static System.Reflection.ConstructorInfo GetDefaultConstructor(System.Type t, bool nonPublic);
    // 0x0600030E  slot 65535  RVA 0x03E20C88
    public static bool IsNullable(System.Type t);
    // 0x0600030F  slot 65535  RVA 0x03E1E878
    public static bool IsNullableType(System.Type t);
    // 0x06000310  slot 65535  RVA 0x03E20D2C
    public static System.Type EnsureNotNullableType(System.Type t);
    // 0x06000311  slot 65535  RVA 0x03E20DAC
    public static System.Type EnsureNotByRefType(System.Type t);
    // 0x06000312  slot 65535  RVA 0x03E20E0C
    public static bool IsGenericDefinition(System.Type type, System.Type genericInterfaceDefinition);
    // 0x06000313  slot 65535  RVA 0x03E20EC8
    public static bool ImplementsGenericDefinition(System.Type type, System.Type genericInterfaceDefinition);
    // 0x06000314  slot 65535  RVA 0x03E20F48
    public static bool ImplementsGenericDefinition(System.Type type, System.Type genericInterfaceDefinition, System.Type implementingType);
    // 0x06000315  slot 65535  RVA 0x03E211FC
    public static bool InheritsGenericDefinition(System.Type type, System.Type genericClassDefinition);
    // 0x06000316  slot 65535  RVA 0x03E2127C
    public static bool InheritsGenericDefinition(System.Type type, System.Type genericClassDefinition, System.Type implementingType);
    // 0x06000317  slot 65535  RVA 0x03E213F8
    private static bool InheritsGenericDefinitionInternal(System.Type currentType, System.Type genericClassDefinition, System.Type implementingType);
    // 0x06000318  slot 65535  RVA 0x03E21508
    public static System.Type GetCollectionItemType(System.Type type);
    // 0x06000319  slot 65535  RVA 0x03E21774
    public static void GetDictionaryKeyValueTypes(System.Type dictionaryType, System.Type keyType, System.Type valueType);
    // 0x0600031A  slot 65535  RVA 0x03E20298
    public static System.Type GetMemberUnderlyingType(System.Reflection.MemberInfo member);
    // 0x0600031B  slot 65535  RVA 0x03E219E0
    public static bool IsByRefLikeType(System.Type type);
    // 0x0600031C  slot 65535  RVA 0x03E21B00
    public static bool IsIndexedProperty(System.Reflection.PropertyInfo property);
    // 0x0600031D  slot 65535  RVA 0x03E21B80
    public static object GetMemberValue(System.Reflection.MemberInfo member, object target);
    // 0x0600031E  slot 65535  RVA 0x03E21F4C
    public static void SetMemberValue(System.Reflection.MemberInfo member, object target, object value);
    // 0x0600031F  slot 65535  RVA 0x03E1FFA4
    public static bool CanReadMemberValue(System.Reflection.MemberInfo member, bool nonPublic);
    // 0x06000320  slot 65535  RVA 0x03E2010C
    public static bool CanSetMemberValue(System.Reflection.MemberInfo member, bool nonPublic, bool canSetReadOnly);
    // 0x06000321  slot 65535  RVA 0x03E221B0
    public static System.Collections.Generic.List<System.Reflection.MemberInfo> GetFieldsAndProperties(System.Type type, System.Reflection.BindingFlags bindingAttr);
    // 0x06000322  slot 65535  RVA 0x03E22FB0
    private static bool IsOverridenGenericMember(System.Reflection.MemberInfo memberInfo, System.Reflection.BindingFlags bindingAttr);
    // 0x06000323  slot 65535  no body
    public static T GetAttribute(object attributeProvider);
    // 0x06000324  slot 65535  no body
    public static T GetAttribute(object attributeProvider, bool inherit);
    // 0x06000325  slot 65535  no body
    public static T[] GetAttributes(object attributeProvider, bool inherit);
    // 0x06000326  slot 65535  RVA 0x03E185CC
    public static System.Attribute[] GetAttributes(object attributeProvider, System.Type attributeType, bool inherit);
    // 0x06000327  slot 65535  RVA 0x03E231A4
    public static Newtonsoft.Json.Utilities.StructMultiKey<string, string> SplitFullyQualifiedTypeName(string fullyQualifiedTypeName);
    // 0x06000328  slot 65535  RVA 0x03E232B4
    private static System.Nullable<int> GetAssemblyDelimiterIndex(string fullyQualifiedTypeName);
    // 0x06000329  slot 65535  RVA 0x03E17770
    public static System.Reflection.MemberInfo GetMemberInfoFromType(System.Type targetType, System.Reflection.MemberInfo memberInfo);
    // 0x0600032A  slot 65535  RVA 0x03E22B64
    public static System.Collections.Generic.IEnumerable<System.Reflection.FieldInfo> GetFields(System.Type targetType, System.Reflection.BindingFlags bindingAttr);
    // 0x0600032B  slot 65535  RVA 0x03E23390
    private static void GetChildPrivateFields(System.Collections.Generic.IList<System.Reflection.MemberInfo> initialFields, System.Type targetType, System.Reflection.BindingFlags bindingAttr);
    // 0x0600032C  slot 65535  RVA 0x03E22C84
    public static System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo> GetProperties(System.Type targetType, System.Reflection.BindingFlags bindingAttr);
    // 0x0600032D  slot 65535  RVA 0x03E235A8
    public static System.Reflection.BindingFlags RemoveFlag(System.Reflection.BindingFlags bindingAttr, System.Reflection.BindingFlags flag);
    // 0x0600032E  slot 65535  RVA 0x03E235B8
    private static void GetChildPrivateProperties(System.Collections.Generic.IList<System.Reflection.PropertyInfo> initialProperties, System.Type targetType, System.Reflection.BindingFlags bindingAttr);
    // 0x0600032F  slot 65535  RVA 0x03E23BBC
    public static bool IsMethodOverridden(System.Type currentType, System.Type methodDeclaringType, string method);
    // 0x06000330  slot 65535  RVA 0x03E23CCC
    public static object GetDefaultValue(System.Type type);
  }
}

namespace Newtonsoft.Json.Utilities
{
  // token 0x02000084
  internal sealed struct StringBuffer
  {
    // 0x04000202
    char[] _buffer;
    // 0x04000203
    int _position;
    // 0x06000340  slot 65535  RVA 0x04313218
    public int get_Position();
    // 0x06000341  slot 65535  RVA 0x04313220
    public void set_Position(int value);
    // 0x06000342  slot 65535  RVA 0x04313228
    public bool get_IsEmpty();
    // 0x06000343  slot 65535  RVA 0x04313238
    public void .ctor(Newtonsoft.Json.IArrayPool<char> bufferPool, int initalSize);
    // 0x06000344  slot 65535  RVA 0x0431326C
    private void .ctor(char[] buffer);
    // 0x06000345  slot 65535  RVA 0x04313278
    public void Append(Newtonsoft.Json.IArrayPool<char> bufferPool, char value);
    // 0x06000346  slot 65535  RVA 0x04313370
    public void Append(Newtonsoft.Json.IArrayPool<char> bufferPool, char[] buffer, int startIndex, int count);
    // 0x06000347  slot 65535  RVA 0x043133F4
    public void Clear(Newtonsoft.Json.IArrayPool<char> bufferPool);
    // 0x06000348  slot 65535  RVA 0x043132FC
    private void EnsureSize(Newtonsoft.Json.IArrayPool<char> bufferPool, int appendLength);
    // 0x06000349  slot 3  RVA 0x04313430
    public virtual string ToString();
    // 0x0600034A  slot 65535  RVA 0x04313448
    public string ToString(int start, int length);
    // 0x0600034B  slot 65535  RVA 0x04313464
    public char[] get_InternalBuffer();
    // 0x17000073
    public T Position { get; set; }
    // 0x17000074
    public T IsEmpty { get; set; }
    // 0x17000075
    public T InternalBuffer { get; set; }
  }
}

namespace Newtonsoft.Json.Utilities
{
  // token 0x02000085
  internal sealed struct StringReference
  {
    // 0x04000204
    char[] _chars;
    // 0x04000205
    int _startIndex;
    // 0x04000206
    int _length;
    // 0x0600034C  slot 65535  RVA 0x0431346C
    public char get_Item(int i);
    // 0x0600034D  slot 65535  RVA 0x043134A8
    public char[] get_Chars();
    // 0x0600034E  slot 65535  RVA 0x043134B0
    public int get_StartIndex();
    // 0x0600034F  slot 65535  RVA 0x043134B8
    public int get_Length();
    // 0x06000350  slot 65535  RVA 0x043134C0
    public void .ctor(char[] chars, int startIndex, int length);
    // 0x06000351  slot 3  RVA 0x043134CC
    public virtual string ToString();
    // 0x17000076
    public T Item { get; set; }
    // 0x17000077
    public T Chars { get; set; }
    // 0x17000078
    public T StartIndex { get; set; }
    // 0x17000079
    public T Length { get; set; }
  }
}

namespace Newtonsoft.Json.Utilities
{
  // token 0x02000086
  internal sealed interface StringReferenceExtensions
  {
    // 0x06000352  slot 65535  RVA 0x043134E0
    public static int IndexOf(Newtonsoft.Json.Utilities.StringReference s, char c, int startIndex, int length);
    // 0x06000353  slot 65535  RVA 0x04313568
    public static bool StartsWith(Newtonsoft.Json.Utilities.StringReference s, string text);
    // 0x06000354  slot 65535  RVA 0x0431362C
    public static bool EndsWith(Newtonsoft.Json.Utilities.StringReference s, string text);
  }
}

  // token 0x02000088
  private sealed class <>c__DisplayClass14_0`1
  {
    // 0x04000207
    System.Func<TSource, string> valueSelector;
    // 0x04000208
    string testValue;
    // 0x06000365  slot 65535  no body
    public void .ctor();
    // 0x06000366  slot 65535  no body
    internal bool <ForgivingCaseSensitiveFind>b__0(TSource s);
    // 0x06000367  slot 65535  no body
    internal bool <ForgivingCaseSensitiveFind>b__1(TSource s);
  }

namespace Newtonsoft.Json.Utilities
{
  // token 0x02000087
  internal sealed interface StringUtils
  {
    // 0x06000355  slot 65535  RVA 0x043136F4
    public static bool IsNullOrEmpty(string value);
    // 0x06000356  slot 65535  RVA 0x04311DEC
    public static string FormatWith(string format, System.IFormatProvider provider, object arg0);
    // 0x06000357  slot 65535  RVA 0x04311A20
    public static string FormatWith(string format, System.IFormatProvider provider, object arg0, object arg1);
    // 0x06000358  slot 65535  RVA 0x0431376C
    public static string FormatWith(string format, System.IFormatProvider provider, object arg0, object arg1, object arg2);
    // 0x06000359  slot 65535  RVA 0x04313880
    public static string FormatWith(string format, System.IFormatProvider provider, object arg0, object arg1, object arg2, object arg3);
    // 0x0600035A  slot 65535  RVA 0x043136FC
    private static string FormatWith(string format, System.IFormatProvider provider, object[] args);
    // 0x0600035B  slot 65535  RVA 0x043139C8
    public static System.IO.StringWriter CreateStringWriter(int capacity);
    // 0x0600035C  slot 65535  RVA 0x04313A9C
    public static void ToCharAsUnicode(char c, char[] buffer);
    // 0x0600035D  slot 65535  no body
    public static TSource ForgivingCaseSensitiveFind(System.Collections.Generic.IEnumerable<TSource> source, System.Func<TSource, string> valueSelector, string testValue);
    // 0x0600035E  slot 65535  RVA 0x04313B64
    public static string ToCamelCase(string s);
    // 0x0600035F  slot 65535  RVA 0x04313D84
    private static char ToLower(char c);
    // 0x06000360  slot 65535  RVA 0x04313E28
    public static bool IsHighSurrogate(char c);
    // 0x06000361  slot 65535  RVA 0x04313E8C
    public static bool IsLowSurrogate(char c);
    // 0x06000362  slot 65535  RVA 0x04313EF0
    public static bool StartsWith(string source, char value);
    // 0x06000363  slot 65535  RVA 0x04313F40
    public static bool EndsWith(string source, char value);
    // 0x06000364  slot 65535  RVA 0x04313F8C
    public static string Trim(string s, int start, int length);
  }
}

namespace Newtonsoft.Json.Utilities
{
  // token 0x02000089
  internal sealed struct StructMultiKey`2
  {
    // 0x04000209
    T1 Value1;
    // 0x0400020A
    T2 Value2;
    // 0x06000368  slot 65535  no body
    public void .ctor(T1 v1, T2 v2);
    // 0x06000369  slot 2  no body
    public virtual int GetHashCode();
    // 0x0600036A  slot 0  no body
    public virtual bool Equals(object obj);
    // 0x0600036B  slot 4  no body
    public virtual sealed bool Equals(Newtonsoft.Json.Utilities.StructMultiKey<T1, T2> other);
  }
}

namespace Newtonsoft.Json.Utilities
{
  // token 0x0200008A
  internal class ThreadSafeStore`2
  {
    // 0x0400020B
    System.Collections.Concurrent.ConcurrentDictionary<TKey, TValue> _concurrentStore;
    // 0x0400020C
    System.Func<TKey, TValue> _creator;
    // 0x0600036C  slot 65535  no body
    public void .ctor(System.Func<TKey, TValue> creator);
    // 0x0600036D  slot 65535  no body
    public TValue Get(TKey key);
  }
}

namespace Newtonsoft.Json.Utilities
{
  // token 0x0200008B
  internal sealed interface TypeExtensions
  {
    // 0x0600036E  slot 65535  RVA 0x043166C4
    public static System.Reflection.MemberTypes MemberType(System.Reflection.MemberInfo memberInfo);
    // 0x0600036F  slot 65535  RVA 0x043166E0
    public static bool ContainsGenericParameters(System.Type type);
    // 0x06000370  slot 65535  RVA 0x04316700
    public static bool IsInterface(System.Type type);
    // 0x06000371  slot 65535  RVA 0x04316718
    public static bool IsGenericType(System.Type type);
    // 0x06000372  slot 65535  RVA 0x04316738
    public static bool IsGenericTypeDefinition(System.Type type);
    // 0x06000373  slot 65535  RVA 0x04316758
    public static System.Type BaseType(System.Type type);
    // 0x06000374  slot 65535  RVA 0x04316778
    public static System.Reflection.Assembly Assembly(System.Type type);
    // 0x06000375  slot 65535  RVA 0x04316798
    public static bool IsEnum(System.Type type);
    // 0x06000376  slot 65535  RVA 0x043167B8
    public static bool IsClass(System.Type type);
    // 0x06000377  slot 65535  RVA 0x043167D0
    public static bool IsSealed(System.Type type);
    // 0x06000378  slot 65535  RVA 0x043167E8
    public static bool IsAbstract(System.Type type);
    // 0x06000379  slot 65535  RVA 0x04316800
    public static bool IsVisible(System.Type type);
    // 0x0600037A  slot 65535  RVA 0x04316818
    public static bool IsValueType(System.Type type);
    // 0x0600037B  slot 65535  RVA 0x04316830
    public static bool AssignableToTypeName(System.Type type, string fullTypeName, bool searchInterfaces, System.Type match);
    // 0x0600037C  slot 65535  RVA 0x043169B4
    public static bool AssignableToTypeName(System.Type type, string fullTypeName, bool searchInterfaces);
    // 0x0600037D  slot 65535  RVA 0x043169E0
    public static bool ImplementInterface(System.Type type, System.Type interfaceType);
  }
}

namespace Newtonsoft.Json.Utilities
{
  // token 0x0200008C
  internal sealed interface ValidationUtils
  {
    // 0x0600037E  slot 65535  RVA 0x04311804
    public static void ArgumentNotNull(object value, string parameterName);
  }
}

namespace Newtonsoft.Json.Serialization
{
  // token 0x0200008D
  internal sealed interface CachedAttributeGetter`1
  {
    // 0x0400020D
    Newtonsoft.Json.Utilities.ThreadSafeStore<object, T> TypeAttributeCache;
    // 0x0600037F  slot 65535  no body
    public static T GetAttribute(object type);
    // 0x06000380  slot 65535  no body
    private static void .cctor();
  }
}

namespace Newtonsoft.Json.Serialization
{
  // token 0x0200008E
  public class CamelCaseNamingStrategy : Newtonsoft.Json.Serialization.NamingStrategy
  {
    // 0x06000381  slot 65535  RVA 0x02E275C0
    public void .ctor();
    // 0x06000382  slot 7  RVA 0x02E275C8
    protected virtual string ResolvePropertyName(string name);
  }
}

  // token 0x02000091
  private sealed class <GetEnumerator>d__2
  {
    // 0x0400021B
    int <>1__state;
    // 0x0400021C
    System.Collections.Generic.KeyValuePair<object, object> <>2__current;
    // 0x0400021D
    EnumerableDictionaryWrapper<TEnumeratorKey, TEnumeratorValue> <>4__this;
    // 0x0400021E
    System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<TEnumeratorKey, TEnumeratorValue>> <>7__wrap1;
    // 0x060003C1  slot 65535  no body
    public void .ctor(int <>1__state);
    // 0x060003C2  slot 5  no body
    private virtual sealed void System.IDisposable.Dispose();
    // 0x060003C3  slot 6  no body
    private virtual sealed bool MoveNext();
    // 0x060003C4  slot 65535  no body
    private void <>m__Finally1();
    // 0x060003C5  slot 4  no body
    private virtual sealed System.Collections.Generic.KeyValuePair<object, object> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.Object,System.Object>>.get_Current();
    // 0x060003C6  slot 8  no body
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060003C7  slot 7  no body
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x17000082
    public T System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.Object,System.Object>>.Current { get; set; }
    // 0x17000083
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x02000090
  internal class EnumerableDictionaryWrapper`2
  {
    // 0x0400021A
    System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TEnumeratorKey, TEnumeratorValue>> _e;
    // 0x060003BE  slot 65535  no body
    public void .ctor(System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TEnumeratorKey, TEnumeratorValue>> e);
    // 0x060003BF  slot 4  no body
    public virtual sealed System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<object, object>> GetEnumerator();
    // 0x060003C0  slot 5  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
  }

  // token 0x02000092
  private sealed class <>c
  {
    // 0x0400021F
    <>c <>9;
    // 0x04000220
    System.Func<System.Reflection.MemberInfo, bool> <>9__40_0;
    // 0x04000221
    System.Func<System.Reflection.MemberInfo, bool> <>9__40_1;
    // 0x04000222
    System.Func<System.Type, System.Collections.Generic.IEnumerable<System.Reflection.MemberInfo>> <>9__44_0;
    // 0x04000223
    System.Func<System.Reflection.MemberInfo, bool> <>9__44_1;
    // 0x04000224
    System.Func<System.Reflection.ConstructorInfo, bool> <>9__47_0;
    // 0x04000225
    System.Func<Newtonsoft.Json.Serialization.JsonProperty, int> <>9__75_0;
    // 0x060003C8  slot 65535  RVA 0x04323264
    private static void .cctor();
    // 0x060003C9  slot 65535  RVA 0x043232C4
    public void .ctor();
    // 0x060003CA  slot 65535  RVA 0x043232CC
    internal bool <GetSerializableMembers>b__40_0(System.Reflection.MemberInfo m);
    // 0x060003CB  slot 65535  RVA 0x0432338C
    internal bool <GetSerializableMembers>b__40_1(System.Reflection.MemberInfo m);
    // 0x060003CC  slot 65535  RVA 0x04323400
    internal System.Collections.Generic.IEnumerable<System.Reflection.MemberInfo> <GetExtensionDataMemberForType>b__44_0(System.Type baseType);
    // 0x060003CD  slot 65535  RVA 0x043234E4
    internal bool <GetExtensionDataMemberForType>b__44_1(System.Reflection.MemberInfo m);
    // 0x060003CE  slot 65535  RVA 0x04323990
    internal bool <GetAttributeConstructor>b__47_0(System.Reflection.ConstructorInfo c);
    // 0x060003CF  slot 65535  RVA 0x04323A30
    internal int <CreateProperties>b__75_0(Newtonsoft.Json.Serialization.JsonProperty p);
  }

  // token 0x02000093
  private sealed class <>c__DisplayClass42_0
  {
    // 0x04000226
    Newtonsoft.Json.Serialization.NamingStrategy namingStrategy;
    // 0x060003D0  slot 65535  RVA 0x04323A8C
    public void .ctor();
    // 0x060003D1  slot 65535  RVA 0x04323A94
    internal string <CreateObjectContract>b__0(string s);
  }

  // token 0x02000094
  private sealed class <>c__DisplayClass45_0
  {
    // 0x04000227
    System.Func<object, object> getExtensionDataDictionary;
    // 0x04000228
    System.Reflection.MemberInfo member;
    // 0x060003D2  slot 65535  RVA 0x04323AB4
    public void .ctor();
  }

  // token 0x02000095
  private sealed class <>c__DisplayClass45_1
  {
    // 0x04000229
    System.Action<object, object> setExtensionDataDictionary;
    // 0x0400022A
    System.Func<object> createExtensionDataDictionary;
    // 0x0400022B
    Newtonsoft.Json.Utilities.MethodCall<object, object> setExtensionDataDictionaryValue;
    // 0x0400022C
    <>c__DisplayClass45_0 CS$<>8__locals1;
    // 0x060003D3  slot 65535  RVA 0x04323ABC
    public void .ctor();
    // 0x060003D4  slot 65535  RVA 0x04323AC4
    internal void <SetExtensionDataDelegates>b__0(object o, string key, object value);
  }

  // token 0x02000096
  private sealed class <>c__DisplayClass45_2
  {
    // 0x0400022D
    Newtonsoft.Json.Serialization.ObjectConstructor<object> createEnumerableWrapper;
    // 0x0400022E
    <>c__DisplayClass45_0 CS$<>8__locals2;
    // 0x060003D5  slot 65535  RVA 0x04323D28
    public void .ctor();
    // 0x060003D6  slot 65535  RVA 0x04323D30
    internal System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<object, object>> <SetExtensionDataDelegates>b__1(object o);
  }

  // token 0x02000097
  private sealed class <>c__DisplayClass62_0
  {
    // 0x0400022F
    Newtonsoft.Json.Serialization.NamingStrategy namingStrategy;
    // 0x060003D7  slot 65535  RVA 0x04323E6C
    public void .ctor();
    // 0x060003D8  slot 65535  RVA 0x04323E74
    internal string <CreateDictionaryContract>b__0(string s);
  }

  // token 0x02000098
  private sealed class <>c__DisplayClass67_0
  {
    // 0x04000230
    Newtonsoft.Json.Serialization.NamingStrategy namingStrategy;
    // 0x060003D9  slot 65535  RVA 0x04323E94
    public void .ctor();
    // 0x060003DA  slot 65535  RVA 0x04323E9C
    internal string <CreateDynamicContract>b__0(string s);
  }

  // token 0x02000099
  private sealed class <>c__DisplayClass80_0
  {
    // 0x04000231
    Newtonsoft.Json.Utilities.MethodCall<object, object> shouldSerializeCall;
    // 0x060003DB  slot 65535  RVA 0x04323EBC
    public void .ctor();
    // 0x060003DC  slot 65535  RVA 0x04323EC4
    internal bool <CreateShouldSerializeTest>b__0(object o);
  }

  // token 0x0200009A
  private sealed class <>c__DisplayClass81_0
  {
    // 0x04000232
    System.Func<object, object> specifiedPropertyGet;
    // 0x060003DD  slot 65535  RVA 0x04324004
    public void .ctor();
    // 0x060003DE  slot 65535  RVA 0x0432400C
    internal bool <SetIsSpecifiedActions>b__0(object o);
  }

namespace Newtonsoft.Json.Serialization
{
  // token 0x0200008F
  public class DefaultContractResolver
  {
    // 0x0400020E
    Newtonsoft.Json.Serialization.IContractResolver _instance;
    // 0x0400020F
    string[] BlacklistedTypeNames;
    // 0x04000210
    Newtonsoft.Json.JsonConverter[] BuiltInConverters;
    // 0x04000211
    Newtonsoft.Json.DefaultJsonNameTable _nameTable;
    // 0x04000212
    Newtonsoft.Json.Utilities.ThreadSafeStore<System.Type, Newtonsoft.Json.Serialization.JsonContract> _contractCache;
    // 0x04000213
    System.Reflection.BindingFlags <DefaultMembersSearchFlags>k__BackingField;
    // 0x04000214
    bool <SerializeCompilerGeneratedMembers>k__BackingField;
    // 0x04000215
    bool <IgnoreSerializableInterface>k__BackingField;
    // 0x04000216
    bool <IgnoreSerializableAttribute>k__BackingField;
    // 0x04000217
    bool <IgnoreIsSpecifiedMembers>k__BackingField;
    // 0x04000218
    bool <IgnoreShouldSerializeMembers>k__BackingField;
    // 0x04000219
    Newtonsoft.Json.Serialization.NamingStrategy <NamingStrategy>k__BackingField;
    // 0x06000383  slot 65535  RVA 0x02E31984
    internal static Newtonsoft.Json.Serialization.IContractResolver get_Instance();
    // 0x06000384  slot 65535  RVA 0x02E319E8
    public System.Reflection.BindingFlags get_DefaultMembersSearchFlags();
    // 0x06000385  slot 65535  RVA 0x02E319F0
    public void set_DefaultMembersSearchFlags(System.Reflection.BindingFlags value);
    // 0x06000386  slot 65535  RVA 0x02E319F8
    public bool get_SerializeCompilerGeneratedMembers();
    // 0x06000387  slot 65535  RVA 0x02E31A00
    public bool get_IgnoreSerializableInterface();
    // 0x06000388  slot 65535  RVA 0x02E31A08
    public bool get_IgnoreSerializableAttribute();
    // 0x06000389  slot 65535  RVA 0x02E31A10
    public void set_IgnoreSerializableAttribute(bool value);
    // 0x0600038A  slot 65535  RVA 0x02E31A1C
    public bool get_IgnoreIsSpecifiedMembers();
    // 0x0600038B  slot 65535  RVA 0x02E31A24
    public bool get_IgnoreShouldSerializeMembers();
    // 0x0600038C  slot 65535  RVA 0x02E31A2C
    public Newtonsoft.Json.Serialization.NamingStrategy get_NamingStrategy();
    // 0x0600038D  slot 65535  RVA 0x02E31A34
    public void .ctor();
    // 0x0600038E  slot 5  RVA 0x02E31BB0
    public virtual Newtonsoft.Json.Serialization.JsonContract ResolveContract(System.Type type);
    // 0x0600038F  slot 65535  RVA 0x02E31C38
    private static bool FilterMembers(System.Reflection.MemberInfo member);
    // 0x06000390  slot 6  RVA 0x02E31DA4
    protected virtual System.Collections.Generic.List<System.Reflection.MemberInfo> GetSerializableMembers(System.Type objectType);
    // 0x06000391  slot 65535  RVA 0x02E329C0
    private bool ShouldSerializeEntityMember(System.Reflection.MemberInfo memberInfo);
    // 0x06000392  slot 7  RVA 0x02E32AC0
    protected virtual Newtonsoft.Json.Serialization.JsonObjectContract CreateObjectContract(System.Type objectType);
    // 0x06000393  slot 65535  RVA 0x02E346E8
    private static void ThrowUnableToSerializeError(object o, System.Runtime.Serialization.StreamingContext context);
    // 0x06000394  slot 65535  RVA 0x02E33C14
    private System.Reflection.MemberInfo GetExtensionDataMemberForType(System.Type type);
    // 0x06000395  slot 65535  RVA 0x02E33E1C
    private static void SetExtensionDataDelegates(Newtonsoft.Json.Serialization.JsonObjectContract contract, System.Reflection.MemberInfo member);
    // 0x06000396  slot 65535  RVA 0x02E33394
    private System.Reflection.ConstructorInfo GetAttributeConstructor(System.Type objectType);
    // 0x06000397  slot 65535  RVA 0x02E3392C
    private System.Reflection.ConstructorInfo GetImmutableConstructor(System.Type objectType, Newtonsoft.Json.Serialization.JsonPropertyCollection memberProperties);
    // 0x06000398  slot 65535  RVA 0x02E338E0
    private System.Reflection.ConstructorInfo GetParameterizedConstructor(System.Type objectType);
    // 0x06000399  slot 8  RVA 0x02E34A94
    protected virtual System.Collections.Generic.IList<Newtonsoft.Json.Serialization.JsonProperty> CreateConstructorParameters(System.Reflection.ConstructorInfo constructor, Newtonsoft.Json.Serialization.JsonPropertyCollection memberProperties);
    // 0x0600039A  slot 65535  RVA 0x02E349E0
    private Newtonsoft.Json.Serialization.JsonProperty MatchProperty(Newtonsoft.Json.Serialization.JsonPropertyCollection properties, string name, System.Type type);
    // 0x0600039B  slot 9  RVA 0x02E34C24
    protected virtual Newtonsoft.Json.Serialization.JsonProperty CreatePropertyFromConstructorParameter(Newtonsoft.Json.Serialization.JsonProperty matchingMemberProperty, System.Reflection.ParameterInfo parameterInfo);
    // 0x0600039C  slot 10  RVA 0x02E355B0
    protected virtual Newtonsoft.Json.JsonConverter ResolveContractConverter(System.Type objectType);
    // 0x0600039D  slot 65535  RVA 0x02E35614
    private System.Func<object> GetDefaultCreator(System.Type createdType);
    // 0x0600039E  slot 65535  RVA 0x02E33120
    private void InitializeContract(Newtonsoft.Json.Serialization.JsonContract contract);
    // 0x0600039F  slot 65535  RVA 0x02E356C0
    private void ResolveCallbackMethods(Newtonsoft.Json.Serialization.JsonContract contract, System.Type t);
    // 0x060003A0  slot 65535  RVA 0x02E35824
    private void GetCallbackMethodsForType(System.Type type, System.Collections.Generic.List<Newtonsoft.Json.Serialization.SerializationCallback> onSerializing, System.Collections.Generic.List<Newtonsoft.Json.Serialization.SerializationCallback> onSerialized, System.Collections.Generic.List<Newtonsoft.Json.Serialization.SerializationCallback> onDeserializing, System.Collections.Generic.List<Newtonsoft.Json.Serialization.SerializationCallback> onDeserialized, System.Collections.Generic.List<Newtonsoft.Json.Serialization.SerializationErrorCallback> onError);
    // 0x060003A1  slot 65535  RVA 0x02E36AB8
    private static bool IsConcurrentOrObservableCollection(System.Type t);
    // 0x060003A2  slot 65535  RVA 0x02E36128
    private static bool ShouldSkipDeserialized(System.Type t);
    // 0x060003A3  slot 65535  RVA 0x02E36048
    private static bool ShouldSkipSerializing(System.Type t);
    // 0x060003A4  slot 65535  RVA 0x02E347AC
    private System.Collections.Generic.List<System.Type> GetClassHierarchyForType(System.Type type);
    // 0x060003A5  slot 11  RVA 0x02E36C00
    protected virtual Newtonsoft.Json.Serialization.JsonDictionaryContract CreateDictionaryContract(System.Type objectType);
    // 0x060003A6  slot 12  RVA 0x02E371D4
    protected virtual Newtonsoft.Json.Serialization.JsonArrayContract CreateArrayContract(System.Type objectType);
    // 0x060003A7  slot 13  RVA 0x02E37570
    protected virtual Newtonsoft.Json.Serialization.JsonPrimitiveContract CreatePrimitiveContract(System.Type objectType);
    // 0x060003A8  slot 14  RVA 0x02E375E8
    protected virtual Newtonsoft.Json.Serialization.JsonLinqContract CreateLinqContract(System.Type objectType);
    // 0x060003A9  slot 15  RVA 0x02E37660
    protected virtual Newtonsoft.Json.Serialization.JsonISerializableContract CreateISerializableContract(System.Type objectType);
    // 0x060003AA  slot 16  RVA 0x02E378A8
    protected virtual Newtonsoft.Json.Serialization.JsonDynamicContract CreateDynamicContract(System.Type objectType);
    // 0x060003AB  slot 17  RVA 0x02E37AF4
    protected virtual Newtonsoft.Json.Serialization.JsonStringContract CreateStringContract(System.Type objectType);
    // 0x060003AC  slot 18  RVA 0x02E37B6C
    protected virtual Newtonsoft.Json.Serialization.JsonContract CreateContract(System.Type objectType);
    // 0x060003AD  slot 65535  RVA 0x02E37FE0
    internal static bool IsJsonPrimitiveType(System.Type t);
    // 0x060003AE  slot 65535  RVA 0x02E38188
    internal static bool IsIConvertible(System.Type t);
    // 0x060003AF  slot 65535  RVA 0x02E3804C
    internal static bool CanConvertToString(System.Type type);
    // 0x060003B0  slot 65535  RVA 0x02E36208
    private static bool IsValidCallback(System.Reflection.MethodInfo method, System.Reflection.ParameterInfo[] parameters, System.Type attributeType, System.Reflection.MethodInfo currentCallback, System.Type prevAttributeType);
    // 0x060003B1  slot 65535  RVA 0x02E38328
    internal static string GetClrTypeFullName(System.Type type);
    // 0x060003B2  slot 19  RVA 0x02E38438
    protected virtual System.Collections.Generic.IList<Newtonsoft.Json.Serialization.JsonProperty> CreateProperties(System.Type type, Newtonsoft.Json.MemberSerialization memberSerialization);
    // 0x060003B3  slot 20  RVA 0x02E38A48
    internal abstract Newtonsoft.Json.DefaultJsonNameTable GetNameTable();
    // 0x060003B4  slot 21  RVA 0x02E38A50
    protected virtual Newtonsoft.Json.Serialization.IValueProvider CreateMemberValueProvider(System.Reflection.MemberInfo member);
    // 0x060003B5  slot 22  RVA 0x02E38AB0
    protected virtual Newtonsoft.Json.Serialization.JsonProperty CreateProperty(System.Reflection.MemberInfo member, Newtonsoft.Json.MemberSerialization memberSerialization);
    // 0x060003B6  slot 65535  RVA 0x02E34EB8
    private void SetPropertySettingsFromAttributes(Newtonsoft.Json.Serialization.JsonProperty property, object attributeProvider, string name, System.Type declaringType, Newtonsoft.Json.MemberSerialization memberSerialization, bool allowNonPublicAccess);
    // 0x060003B7  slot 65535  RVA 0x02E38CC0
    private System.Predicate<object> CreateShouldSerializeTest(System.Reflection.MemberInfo member);
    // 0x060003B8  slot 65535  RVA 0x02E38F48
    private void SetIsSpecifiedActions(Newtonsoft.Json.Serialization.JsonProperty property, System.Reflection.MemberInfo member, bool allowNonPublicAccess);
    // 0x060003B9  slot 23  RVA 0x02E3927C
    protected virtual string ResolvePropertyName(string propertyName);
    // 0x060003BA  slot 24  RVA 0x02E3929C
    protected virtual string ResolveExtensionDataName(string extensionDataName);
    // 0x060003BB  slot 25  RVA 0x02E392B8
    protected virtual string ResolveDictionaryKey(string dictionaryKey);
    // 0x060003BC  slot 65535  RVA 0x02E2CA90
    public string GetResolvedPropertyName(string propertyName);
    // 0x060003BD  slot 65535  RVA 0x02E392E4
    private static void .cctor();
    // 0x1700007A
    public T Instance { get; set; }
    // 0x1700007B
    public T DefaultMembersSearchFlags { get; set; }
    // 0x1700007C
    public T SerializeCompilerGeneratedMembers { get; set; }
    // 0x1700007D
    public T IgnoreSerializableInterface { get; set; }
    // 0x1700007E
    public T IgnoreSerializableAttribute { get; set; }
    // 0x1700007F
    public T IgnoreIsSpecifiedMembers { get; set; }
    // 0x17000080
    public T IgnoreShouldSerializeMembers { get; set; }
    // 0x17000081
    public T NamingStrategy { get; set; }
  }
}

namespace Newtonsoft.Json.Serialization
{
  // token 0x0200009B
  internal class DefaultReferenceResolver
  {
    // 0x04000233
    int _referenceCount;
    // 0x060003DF  slot 65535  RVA 0x02E39CD8
    private Newtonsoft.Json.Utilities.BidirectionalDictionary<string, object> GetMappings(object context);
    // 0x060003E0  slot 4  RVA 0x02E39DEC
    public virtual sealed object ResolveReference(object context, string reference);
    // 0x060003E1  slot 5  RVA 0x02E39E64
    public virtual sealed string GetReference(object context, object value);
    // 0x060003E2  slot 7  RVA 0x02E39F6C
    public virtual sealed void AddReference(object context, string reference, object value);
    // 0x060003E3  slot 6  RVA 0x02E39FDC
    public virtual sealed bool IsReferenced(object context, object value);
    // 0x060003E4  slot 65535  RVA 0x02E3A054
    public void .ctor();
  }
}

namespace Newtonsoft.Json.Serialization
{
  // token 0x0200009C
  public class DefaultSerializationBinder : System.Runtime.Serialization.SerializationBinder
  {
    // 0x04000234
    Newtonsoft.Json.Serialization.DefaultSerializationBinder Instance;
    // 0x04000235
    Newtonsoft.Json.Utilities.ThreadSafeStore<Newtonsoft.Json.Utilities.StructMultiKey<string, string>, System.Type> _typeCache;
    // 0x060003E5  slot 65535  RVA 0x02E3A05C
    public void .ctor();
    // 0x060003E6  slot 65535  RVA 0x02E3A13C
    private System.Type GetTypeFromTypeNameKey(Newtonsoft.Json.Utilities.StructMultiKey<string, string> typeNameKey);
    // 0x060003E7  slot 65535  RVA 0x02E3A5DC
    private System.Type GetGenericTypeFromTypeName(string typeName, System.Reflection.Assembly assembly);
    // 0x060003E8  slot 65535  RVA 0x02E3A860
    private System.Type GetTypeByName(Newtonsoft.Json.Utilities.StructMultiKey<string, string> typeNameKey);
    // 0x060003E9  slot 5  RVA 0x02E3A8CC
    public virtual System.Type BindToType(string assemblyName, string typeName);
    // 0x060003EA  slot 4  RVA 0x02E3A94C
    public virtual void BindToName(System.Type serializedType, string assemblyName, string typeName);
    // 0x060003EB  slot 65535  RVA 0x02E3A9C0
    private static void .cctor();
  }
}

namespace Newtonsoft.Json.Serialization
{
  // token 0x0200009D
  public class ErrorContext
  {
    // 0x04000236
    bool <Traced>k__BackingField;
    // 0x04000237
    System.Exception <Error>k__BackingField;
    // 0x04000238
    object <OriginalObject>k__BackingField;
    // 0x04000239
    object <Member>k__BackingField;
    // 0x0400023A
    string <Path>k__BackingField;
    // 0x0400023B
    bool <Handled>k__BackingField;
    // 0x060003EC  slot 65535  RVA 0x02E3E9A4
    internal void .ctor(object originalObject, object member, string path, System.Exception error);
    // 0x060003ED  slot 65535  RVA 0x02E3E9F0
    internal bool get_Traced();
    // 0x060003EE  slot 65535  RVA 0x02E3E9F8
    internal void set_Traced(bool value);
    // 0x060003EF  slot 65535  RVA 0x02E3EA04
    public System.Exception get_Error();
    // 0x060003F0  slot 65535  RVA 0x02E3EA0C
    public bool get_Handled();
    // 0x17000084
    public T Traced { get; set; }
    // 0x17000085
    public T Error { get; set; }
    // 0x17000086
    public T Handled { get; set; }
  }
}

namespace Newtonsoft.Json.Serialization
{
  // token 0x0200009E
  public class ErrorEventArgs : System.EventArgs
  {
    // 0x0400023C
    object <CurrentObject>k__BackingField;
    // 0x0400023D
    Newtonsoft.Json.Serialization.ErrorContext <ErrorContext>k__BackingField;
    // 0x060003F1  slot 65535  RVA 0x02E3EA14
    public void .ctor(object currentObject, Newtonsoft.Json.Serialization.ErrorContext errorContext);
  }
}

namespace Newtonsoft.Json.Serialization
{
  // token 0x0200009F
  public interface IAttributeProvider
  {
  }
}

namespace Newtonsoft.Json.Serialization
{
  // token 0x020000A0
  public interface IContractResolver
  {
    // 0x060003F2  slot 0  no body
    public virtual Newtonsoft.Json.Serialization.JsonContract ResolveContract(System.Type type);
  }
}

namespace Newtonsoft.Json.Serialization
{
  // token 0x020000A1
  public interface IReferenceResolver
  {
    // 0x060003F3  slot 0  no body
    public virtual object ResolveReference(object context, string reference);
    // 0x060003F4  slot 1  no body
    public virtual string GetReference(object context, object value);
    // 0x060003F5  slot 2  no body
    public virtual bool IsReferenced(object context, object value);
    // 0x060003F6  slot 3  no body
    public virtual void AddReference(object context, string reference, object value);
  }
}

namespace Newtonsoft.Json.Serialization
{
  // token 0x020000A2
  public interface ISerializationBinder
  {
    // 0x060003F7  slot 0  no body
    public virtual System.Type BindToType(string assemblyName, string typeName);
    // 0x060003F8  slot 1  no body
    public virtual void BindToName(System.Type serializedType, string assemblyName, string typeName);
  }
}

namespace Newtonsoft.Json.Serialization
{
  // token 0x020000A3
  public interface ITraceWriter
  {
    // 0x060003F9  slot 0  no body
    public virtual System.Diagnostics.TraceLevel get_LevelFilter();
    // 0x060003FA  slot 1  no body
    public virtual void Trace(System.Diagnostics.TraceLevel level, string message, System.Exception ex);
    // 0x17000087
    public T LevelFilter { get; set; }
  }
}

namespace Newtonsoft.Json.Serialization
{
  // token 0x020000A4
  public interface IValueProvider
  {
    // 0x060003FB  slot 0  no body
    public virtual void SetValue(object target, object value);
    // 0x060003FC  slot 1  no body
    public virtual object GetValue(object target);
  }
}

namespace Newtonsoft.Json.Serialization
{
  // token 0x020000A5
  public class JsonArrayContract : Newtonsoft.Json.Serialization.JsonContainerContract
  {
    // 0x0400023E
    System.Type <CollectionItemType>k__BackingField;
    // 0x0400023F
    bool <IsMultidimensionalArray>k__BackingField;
    // 0x04000240
    System.Type _genericCollectionDefinitionType;
    // 0x04000241
    System.Type _genericWrapperType;
    // 0x04000242
    Newtonsoft.Json.Serialization.ObjectConstructor<object> _genericWrapperCreator;
    // 0x04000243
    System.Func<object> _genericTemporaryCollectionCreator;
    // 0x04000244
    bool <IsArray>k__BackingField;
    // 0x04000245
    bool <ShouldCreateWrapper>k__BackingField;
    // 0x04000246
    bool <CanDeserialize>k__BackingField;
    // 0x04000247
    System.Reflection.ConstructorInfo _parameterizedConstructor;
    // 0x04000248
    Newtonsoft.Json.Serialization.ObjectConstructor<object> _parameterizedCreator;
    // 0x04000249
    Newtonsoft.Json.Serialization.ObjectConstructor<object> _overrideCreator;
    // 0x0400024A
    bool <HasParameterizedCreator>k__BackingField;
    // 0x060003FD  slot 65535  RVA 0x032FAC08
    public System.Type get_CollectionItemType();
    // 0x060003FE  slot 65535  RVA 0x032FAC10
    public bool get_IsMultidimensionalArray();
    // 0x060003FF  slot 65535  RVA 0x032FAC18
    internal bool get_IsArray();
    // 0x06000400  slot 65535  RVA 0x032FAC20
    internal bool get_ShouldCreateWrapper();
    // 0x06000401  slot 65535  RVA 0x032FAC28
    internal bool get_CanDeserialize();
    // 0x06000402  slot 65535  RVA 0x032FAC30
    private void set_CanDeserialize(bool value);
    // 0x06000403  slot 65535  RVA 0x032FAC3C
    internal Newtonsoft.Json.Serialization.ObjectConstructor<object> get_ParameterizedCreator();
    // 0x06000404  slot 65535  RVA 0x032FAD10
    public Newtonsoft.Json.Serialization.ObjectConstructor<object> get_OverrideCreator();
    // 0x06000405  slot 65535  RVA 0x032FAD18
    public void set_OverrideCreator(Newtonsoft.Json.Serialization.ObjectConstructor<object> value);
    // 0x06000406  slot 65535  RVA 0x032FAD28
    public bool get_HasParameterizedCreator();
    // 0x06000407  slot 65535  RVA 0x032FAD30
    public void set_HasParameterizedCreator(bool value);
    // 0x06000408  slot 65535  RVA 0x032FAD3C
    internal bool get_HasParameterizedCreatorInternal();
    // 0x06000409  slot 65535  RVA 0x032FADC8
    public void .ctor(System.Type underlyingType);
    // 0x0600040A  slot 65535  RVA 0x032FBFA8
    internal Newtonsoft.Json.Utilities.IWrappedCollection CreateWrapper(object list);
    // 0x0600040B  slot 65535  RVA 0x032FC3B8
    internal System.Collections.IList CreateTemporaryCollection();
    // 0x0600040C  slot 65535  RVA 0x032FBE80
    private void StoreFSharpListCreatorIfNecessary(System.Type underlyingType);
    // 0x17000088
    public T CollectionItemType { get; set; }
    // 0x17000089
    public T IsMultidimensionalArray { get; set; }
    // 0x1700008A
    public T IsArray { get; set; }
    // 0x1700008B
    public T ShouldCreateWrapper { get; set; }
    // 0x1700008C
    public T CanDeserialize { get; set; }
    // 0x1700008D
    public T ParameterizedCreator { get; set; }
    // 0x1700008E
    public T OverrideCreator { get; set; }
    // 0x1700008F
    public T HasParameterizedCreator { get; set; }
    // 0x17000090
    public T HasParameterizedCreatorInternal { get; set; }
  }
}

namespace Newtonsoft.Json.Serialization
{
  // token 0x020000A6
  public class JsonContainerContract : Newtonsoft.Json.Serialization.JsonContract
  {
    // 0x0400024B
    Newtonsoft.Json.Serialization.JsonContract _itemContract;
    // 0x0400024C
    Newtonsoft.Json.Serialization.JsonContract _finalItemContract;
    // 0x0400024D
    Newtonsoft.Json.JsonConverter <ItemConverter>k__BackingField;
    // 0x0400024E
    System.Nullable<bool> <ItemIsReference>k__BackingField;
    // 0x0400024F
    System.Nullable<Newtonsoft.Json.ReferenceLoopHandling> <ItemReferenceLoopHandling>k__BackingField;
    // 0x04000250
    System.Nullable<Newtonsoft.Json.TypeNameHandling> <ItemTypeNameHandling>k__BackingField;
    // 0x0600040D  slot 65535  RVA 0x032FC674
    internal Newtonsoft.Json.Serialization.JsonContract get_ItemContract();
    // 0x0600040E  slot 65535  RVA 0x032FC67C
    internal void set_ItemContract(Newtonsoft.Json.Serialization.JsonContract value);
    // 0x0600040F  slot 65535  RVA 0x032FC6C4
    internal Newtonsoft.Json.Serialization.JsonContract get_FinalItemContract();
    // 0x06000410  slot 65535  RVA 0x032FC6CC
    public Newtonsoft.Json.JsonConverter get_ItemConverter();
    // 0x06000411  slot 65535  RVA 0x032FC6D4
    public void set_ItemConverter(Newtonsoft.Json.JsonConverter value);
    // 0x06000412  slot 65535  RVA 0x032FC6DC
    public System.Nullable<bool> get_ItemIsReference();
    // 0x06000413  slot 65535  RVA 0x032FC6E4
    public void set_ItemIsReference(System.Nullable<bool> value);
    // 0x06000414  slot 65535  RVA 0x032FC6EC
    public System.Nullable<Newtonsoft.Json.ReferenceLoopHandling> get_ItemReferenceLoopHandling();
    // 0x06000415  slot 65535  RVA 0x032FC6F4
    public void set_ItemReferenceLoopHandling(System.Nullable<Newtonsoft.Json.ReferenceLoopHandling> value);
    // 0x06000416  slot 65535  RVA 0x032FC6FC
    public System.Nullable<Newtonsoft.Json.TypeNameHandling> get_ItemTypeNameHandling();
    // 0x06000417  slot 65535  RVA 0x032FC704
    public void set_ItemTypeNameHandling(System.Nullable<Newtonsoft.Json.TypeNameHandling> value);
    // 0x06000418  slot 65535  RVA 0x032FBCAC
    internal void .ctor(System.Type underlyingType);
    // 0x17000091
    public T ItemContract { get; set; }
    // 0x17000092
    public T FinalItemContract { get; set; }
    // 0x17000093
    public T ItemConverter { get; set; }
    // 0x17000094
    public T ItemIsReference { get; set; }
    // 0x17000095
    public T ItemReferenceLoopHandling { get; set; }
    // 0x17000096
    public T ItemTypeNameHandling { get; set; }
  }
}

namespace Newtonsoft.Json.Serialization
{
  // token 0x020000A7
  internal sealed enum JsonContractType
  {
    // 0x04000251
    int value__;
    // 0x04000252
    Newtonsoft.Json.Serialization.JsonContractType None;
    // 0x04000253
    Newtonsoft.Json.Serialization.JsonContractType Object;
    // 0x04000254
    Newtonsoft.Json.Serialization.JsonContractType Array;
    // 0x04000255
    Newtonsoft.Json.Serialization.JsonContractType Primitive;
    // 0x04000256
    Newtonsoft.Json.Serialization.JsonContractType String;
    // 0x04000257
    Newtonsoft.Json.Serialization.JsonContractType Dictionary;
    // 0x04000258
    Newtonsoft.Json.Serialization.JsonContractType Dynamic;
    // 0x04000259
    Newtonsoft.Json.Serialization.JsonContractType Serializable;
    // 0x0400025A
    Newtonsoft.Json.Serialization.JsonContractType Linq;
  }
}

namespace Newtonsoft.Json.Serialization
{
  // token 0x020000A8
  public sealed class SerializationCallback : System.MulticastDelegate
  {
    // 0x06000419  slot 65535  RVA 0x0431287C
    public void .ctor(object object, System.IntPtr method);
    // 0x0600041A  slot 13  RVA 0x043128DC
    public virtual void Invoke(object o, System.Runtime.Serialization.StreamingContext context);
    // 0x0600041B  slot 14  RVA 0x04312C94
    public virtual System.IAsyncResult BeginInvoke(object o, System.Runtime.Serialization.StreamingContext context, System.AsyncCallback callback, object object);
    // 0x0600041C  slot 15  RVA 0x04312D2C
    public virtual void EndInvoke(System.IAsyncResult result);
  }
}

namespace Newtonsoft.Json.Serialization
{
  // token 0x020000A9
  public sealed class SerializationErrorCallback : System.MulticastDelegate
  {
    // 0x0600041D  slot 65535  RVA 0x04312D38
    public void .ctor(object object, System.IntPtr method);
    // 0x0600041E  slot 13  RVA 0x04312D98
    public virtual void Invoke(object o, System.Runtime.Serialization.StreamingContext context, Newtonsoft.Json.Serialization.ErrorContext errorContext);
    // 0x0600041F  slot 14  RVA 0x04313170
    public virtual System.IAsyncResult BeginInvoke(object o, System.Runtime.Serialization.StreamingContext context, Newtonsoft.Json.Serialization.ErrorContext errorContext, System.AsyncCallback callback, object object);
    // 0x06000420  slot 15  RVA 0x0431320C
    public virtual void EndInvoke(System.IAsyncResult result);
  }
}

namespace Newtonsoft.Json.Serialization
{
  // token 0x020000AA
  public sealed class ExtensionDataSetter : System.MulticastDelegate
  {
    // 0x06000421  slot 65535  RVA 0x02E34920
    public void .ctor(object object, System.IntPtr method);
    // 0x06000422  slot 13  RVA 0x02E3F3C8
    public virtual void Invoke(object o, string key, object value);
    // 0x06000423  slot 14  RVA 0x02E3F780
    public virtual System.IAsyncResult BeginInvoke(object o, string key, object value, System.AsyncCallback callback, object object);
    // 0x06000424  slot 15  RVA 0x02E3F7B0
    public virtual void EndInvoke(System.IAsyncResult result);
  }
}

namespace Newtonsoft.Json.Serialization
{
  // token 0x020000AB
  public sealed class ExtensionDataGetter : System.MulticastDelegate
  {
    // 0x06000425  slot 65535  RVA 0x02E34980
    public void .ctor(object object, System.IntPtr method);
    // 0x06000426  slot 13  RVA 0x02E3F018
    public virtual System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<object, object>> Invoke(object o);
    // 0x06000427  slot 14  RVA 0x02E3F398
    public virtual System.IAsyncResult BeginInvoke(object o, System.AsyncCallback callback, object object);
    // 0x06000428  slot 15  RVA 0x02E3F3BC
    public virtual System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<object, object>> EndInvoke(System.IAsyncResult result);
  }
}

  // token 0x020000AD
  private sealed class <>c__DisplayClass57_0
  {
    // 0x04000270
    System.Reflection.MethodInfo callbackMethodInfo;
    // 0x06000443  slot 65535  RVA 0x04325CE0
    public void .ctor();
    // 0x06000444  slot 65535  RVA 0x04325CE8
    internal void <CreateSerializationCallback>b__0(object o, System.Runtime.Serialization.StreamingContext context);
  }

  // token 0x020000AE
  private sealed class <>c__DisplayClass58_0
  {
    // 0x04000271
    System.Reflection.MethodInfo callbackMethodInfo;
    // 0x06000445  slot 65535  RVA 0x04325DE8
    public void .ctor();
    // 0x06000446  slot 65535  RVA 0x04325DF0
    internal void <CreateSerializationErrorCallback>b__0(object o, System.Runtime.Serialization.StreamingContext context, Newtonsoft.Json.Serialization.ErrorContext econtext);
  }

namespace Newtonsoft.Json.Serialization
{
  // token 0x020000AC
  public interface JsonContract
  {
    // 0x0400025B
    bool IsNullable;
    // 0x0400025C
    bool IsConvertable;
    // 0x0400025D
    bool IsEnum;
    // 0x0400025E
    System.Type NonNullableUnderlyingType;
    // 0x0400025F
    Newtonsoft.Json.ReadType InternalReadType;
    // 0x04000260
    Newtonsoft.Json.Serialization.JsonContractType ContractType;
    // 0x04000261
    bool IsReadOnlyOrFixedSize;
    // 0x04000262
    bool IsSealed;
    // 0x04000263
    bool IsInstantiable;
    // 0x04000264
    System.Collections.Generic.List<Newtonsoft.Json.Serialization.SerializationCallback> _onDeserializedCallbacks;
    // 0x04000265
    System.Collections.Generic.List<Newtonsoft.Json.Serialization.SerializationCallback> _onDeserializingCallbacks;
    // 0x04000266
    System.Collections.Generic.List<Newtonsoft.Json.Serialization.SerializationCallback> _onSerializedCallbacks;
    // 0x04000267
    System.Collections.Generic.List<Newtonsoft.Json.Serialization.SerializationCallback> _onSerializingCallbacks;
    // 0x04000268
    System.Collections.Generic.List<Newtonsoft.Json.Serialization.SerializationErrorCallback> _onErrorCallbacks;
    // 0x04000269
    System.Type _createdType;
    // 0x0400026A
    System.Type <UnderlyingType>k__BackingField;
    // 0x0400026B
    System.Nullable<bool> <IsReference>k__BackingField;
    // 0x0400026C
    Newtonsoft.Json.JsonConverter <Converter>k__BackingField;
    // 0x0400026D
    Newtonsoft.Json.JsonConverter <InternalConverter>k__BackingField;
    // 0x0400026E
    System.Func<object> <DefaultCreator>k__BackingField;
    // 0x0400026F
    bool <DefaultCreatorNonPublic>k__BackingField;
    // 0x06000429  slot 65535  RVA 0x032FC878
    public System.Type get_UnderlyingType();
    // 0x0600042A  slot 65535  RVA 0x032FC880
    public System.Type get_CreatedType();
    // 0x0600042B  slot 65535  RVA 0x032FBDD4
    public void set_CreatedType(System.Type value);
    // 0x0600042C  slot 65535  RVA 0x032FC888
    public System.Nullable<bool> get_IsReference();
    // 0x0600042D  slot 65535  RVA 0x032FC890
    public void set_IsReference(System.Nullable<bool> value);
    // 0x0600042E  slot 65535  RVA 0x032FC898
    public Newtonsoft.Json.JsonConverter get_Converter();
    // 0x0600042F  slot 65535  RVA 0x032FC8A0
    public void set_Converter(Newtonsoft.Json.JsonConverter value);
    // 0x06000430  slot 65535  RVA 0x032FC8A8
    public Newtonsoft.Json.JsonConverter get_InternalConverter();
    // 0x06000431  slot 65535  RVA 0x032FC8B0
    internal void set_InternalConverter(Newtonsoft.Json.JsonConverter value);
    // 0x06000432  slot 65535  RVA 0x032FC8B8
    public System.Collections.Generic.IList<Newtonsoft.Json.Serialization.SerializationCallback> get_OnDeserializedCallbacks();
    // 0x06000433  slot 65535  RVA 0x032FC934
    public System.Collections.Generic.IList<Newtonsoft.Json.Serialization.SerializationCallback> get_OnDeserializingCallbacks();
    // 0x06000434  slot 65535  RVA 0x032FC9B0
    public System.Collections.Generic.IList<Newtonsoft.Json.Serialization.SerializationCallback> get_OnSerializedCallbacks();
    // 0x06000435  slot 65535  RVA 0x032FCA2C
    public System.Collections.Generic.IList<Newtonsoft.Json.Serialization.SerializationCallback> get_OnSerializingCallbacks();
    // 0x06000436  slot 65535  RVA 0x032FCAA8
    public System.Collections.Generic.IList<Newtonsoft.Json.Serialization.SerializationErrorCallback> get_OnErrorCallbacks();
    // 0x06000437  slot 65535  RVA 0x032FCB24
    public System.Func<object> get_DefaultCreator();
    // 0x06000438  slot 65535  RVA 0x032FCB2C
    public void set_DefaultCreator(System.Func<object> value);
    // 0x06000439  slot 65535  RVA 0x032FCB34
    public bool get_DefaultCreatorNonPublic();
    // 0x0600043A  slot 65535  RVA 0x032FCB3C
    public void set_DefaultCreatorNonPublic(bool value);
    // 0x0600043B  slot 65535  RVA 0x032FC70C
    internal void .ctor(System.Type underlyingType);
    // 0x0600043C  slot 65535  RVA 0x032FCB48
    internal void InvokeOnSerializing(object o, System.Runtime.Serialization.StreamingContext context);
    // 0x0600043D  slot 65535  RVA 0x032FCC84
    internal void InvokeOnSerialized(object o, System.Runtime.Serialization.StreamingContext context);
    // 0x0600043E  slot 65535  RVA 0x032FCDC0
    internal void InvokeOnDeserializing(object o, System.Runtime.Serialization.StreamingContext context);
    // 0x0600043F  slot 65535  RVA 0x032FCEFC
    internal void InvokeOnDeserialized(object o, System.Runtime.Serialization.StreamingContext context);
    // 0x06000440  slot 65535  RVA 0x032FD038
    internal void InvokeOnError(object o, System.Runtime.Serialization.StreamingContext context, Newtonsoft.Json.Serialization.ErrorContext errorContext);
    // 0x06000441  slot 65535  RVA 0x032FD17C
    internal static Newtonsoft.Json.Serialization.SerializationCallback CreateSerializationCallback(System.Reflection.MethodInfo callbackMethodInfo);
    // 0x06000442  slot 65535  RVA 0x032FD228
    internal static Newtonsoft.Json.Serialization.SerializationErrorCallback CreateSerializationErrorCallback(System.Reflection.MethodInfo callbackMethodInfo);
    // 0x17000097
    public T UnderlyingType { get; set; }
    // 0x17000098
    public T CreatedType { get; set; }
    // 0x17000099
    public T IsReference { get; set; }
    // 0x1700009A
    public T Converter { get; set; }
    // 0x1700009B
    public T InternalConverter { get; set; }
    // 0x1700009C
    public T OnDeserializedCallbacks { get; set; }
    // 0x1700009D
    public T OnDeserializingCallbacks { get; set; }
    // 0x1700009E
    public T OnSerializedCallbacks { get; set; }
    // 0x1700009F
    public TProcessor OnSerializingCallbacks { get; set; }
    // 0x170000A0
    public ArrayType OnErrorCallbacks { get; set; }
    // 0x170000A1
    public FieldType DefaultCreator { get; set; }
    // 0x170000A2
    public ReturnType DefaultCreatorNonPublic { get; set; }
  }
}

namespace Newtonsoft.Json.Serialization
{
  // token 0x020000AF
  public class JsonDictionaryContract : Newtonsoft.Json.Serialization.JsonContainerContract
  {
    // 0x04000272
    System.Func<string, string> <DictionaryKeyResolver>k__BackingField;
    // 0x04000273
    System.Type <DictionaryKeyType>k__BackingField;
    // 0x04000274
    System.Type <DictionaryValueType>k__BackingField;
    // 0x04000275
    Newtonsoft.Json.Serialization.JsonContract <KeyContract>k__BackingField;
    // 0x04000276
    System.Type _genericCollectionDefinitionType;
    // 0x04000277
    System.Type _genericWrapperType;
    // 0x04000278
    Newtonsoft.Json.Serialization.ObjectConstructor<object> _genericWrapperCreator;
    // 0x04000279
    System.Func<object> _genericTemporaryDictionaryCreator;
    // 0x0400027A
    bool <ShouldCreateWrapper>k__BackingField;
    // 0x0400027B
    System.Reflection.ConstructorInfo _parameterizedConstructor;
    // 0x0400027C
    Newtonsoft.Json.Serialization.ObjectConstructor<object> _overrideCreator;
    // 0x0400027D
    Newtonsoft.Json.Serialization.ObjectConstructor<object> _parameterizedCreator;
    // 0x0400027E
    bool <HasParameterizedCreator>k__BackingField;
    // 0x06000447  slot 65535  RVA 0x032FE38C
    public System.Func<string, string> get_DictionaryKeyResolver();
    // 0x06000448  slot 65535  RVA 0x032FE394
    public void set_DictionaryKeyResolver(System.Func<string, string> value);
    // 0x06000449  slot 65535  RVA 0x032FE39C
    public System.Type get_DictionaryKeyType();
    // 0x0600044A  slot 65535  RVA 0x032FE3A4
    public System.Type get_DictionaryValueType();
    // 0x0600044B  slot 65535  RVA 0x032FE3AC
    internal Newtonsoft.Json.Serialization.JsonContract get_KeyContract();
    // 0x0600044C  slot 65535  RVA 0x032FE3B4
    internal void set_KeyContract(Newtonsoft.Json.Serialization.JsonContract value);
    // 0x0600044D  slot 65535  RVA 0x032FE3BC
    internal bool get_ShouldCreateWrapper();
    // 0x0600044E  slot 65535  RVA 0x032FE3C4
    internal Newtonsoft.Json.Serialization.ObjectConstructor<object> get_ParameterizedCreator();
    // 0x0600044F  slot 65535  RVA 0x032FE498
    public Newtonsoft.Json.Serialization.ObjectConstructor<object> get_OverrideCreator();
    // 0x06000450  slot 65535  RVA 0x032FE4A0
    public void set_OverrideCreator(Newtonsoft.Json.Serialization.ObjectConstructor<object> value);
    // 0x06000451  slot 65535  RVA 0x032FE4A8
    public bool get_HasParameterizedCreator();
    // 0x06000452  slot 65535  RVA 0x032FE4B0
    public void set_HasParameterizedCreator(bool value);
    // 0x06000453  slot 65535  RVA 0x032FE4BC
    internal bool get_HasParameterizedCreatorInternal();
    // 0x06000454  slot 65535  RVA 0x032FE548
    public void .ctor(System.Type underlyingType);
    // 0x06000455  slot 65535  RVA 0x032FEFCC
    internal Newtonsoft.Json.Utilities.IWrappedDictionary CreateWrapper(object dictionary);
    // 0x06000456  slot 65535  RVA 0x032FF280
    internal System.Collections.IDictionary CreateTemporaryDictionary();
    // 0x170000A3
    public T DictionaryKeyResolver { get; set; }
    // 0x170000A4
    public T DictionaryKeyType { get; set; }
    // 0x170000A5
    public T DictionaryValueType { get; set; }
    // 0x170000A6
    public T KeyContract { get; set; }
    // 0x170000A7
    public T ShouldCreateWrapper { get; set; }
    // 0x170000A8
    public T ParameterizedCreator { get; set; }
    // 0x170000A9
    public T OverrideCreator { get; set; }
    // 0x170000AA
    public T HasParameterizedCreator { get; set; }
    // 0x170000AB
    public TProcessor HasParameterizedCreatorInternal { get; set; }
  }
}

namespace Newtonsoft.Json.Serialization
{
  // token 0x020000B0
  public class JsonDynamicContract : Newtonsoft.Json.Serialization.JsonContainerContract
  {
    // 0x0400027F
    Newtonsoft.Json.Serialization.JsonPropertyCollection <Properties>k__BackingField;
    // 0x04000280
    System.Func<string, string> <PropertyNameResolver>k__BackingField;
    // 0x04000281
    Newtonsoft.Json.Utilities.ThreadSafeStore<string, System.Runtime.CompilerServices.CallSite<System.Func<System.Runtime.CompilerServices.CallSite, object, object>>> _callSiteGetters;
    // 0x04000282
    Newtonsoft.Json.Utilities.ThreadSafeStore<string, System.Runtime.CompilerServices.CallSite<System.Func<System.Runtime.CompilerServices.CallSite, object, object, object>>> _callSiteSetters;
    // 0x06000457  slot 65535  RVA 0x032FF530
    public Newtonsoft.Json.Serialization.JsonPropertyCollection get_Properties();
    // 0x06000458  slot 65535  RVA 0x032FF538
    public System.Func<string, string> get_PropertyNameResolver();
    // 0x06000459  slot 65535  RVA 0x032FF540
    public void set_PropertyNameResolver(System.Func<string, string> value);
    // 0x0600045A  slot 65535  RVA 0x032FF548
    private static System.Runtime.CompilerServices.CallSite<System.Func<System.Runtime.CompilerServices.CallSite, object, object>> CreateCallSiteGetter(string name);
    // 0x0600045B  slot 65535  RVA 0x032FF678
    private static System.Runtime.CompilerServices.CallSite<System.Func<System.Runtime.CompilerServices.CallSite, object, object, object>> CreateCallSiteSetter(string name);
    // 0x0600045C  slot 65535  RVA 0x032FF7A8
    public void .ctor(System.Type underlyingType);
    // 0x0600045D  slot 65535  RVA 0x032FF964
    internal bool TryGetMember(System.Dynamic.IDynamicMetaObjectProvider dynamicProvider, string name, object value);
    // 0x0600045E  slot 65535  RVA 0x032FFA80
    internal bool TrySetMember(System.Dynamic.IDynamicMetaObjectProvider dynamicProvider, string name, object value);
    // 0x170000AC
    public T Properties { get; set; }
    // 0x170000AD
    public T PropertyNameResolver { get; set; }
  }
}

namespace Newtonsoft.Json.Serialization
{
  // token 0x020000B1
  internal class JsonFormatterConverter
  {
    // 0x04000283
    Newtonsoft.Json.Serialization.JsonSerializerInternalReader _reader;
    // 0x04000284
    Newtonsoft.Json.Serialization.JsonISerializableContract _contract;
    // 0x04000285
    Newtonsoft.Json.Serialization.JsonProperty _member;
    // 0x0600045F  slot 65535  RVA 0x032FFD14
    public void .ctor(Newtonsoft.Json.Serialization.JsonSerializerInternalReader reader, Newtonsoft.Json.Serialization.JsonISerializableContract contract, Newtonsoft.Json.Serialization.JsonProperty member);
    // 0x06000460  slot 65535  no body
    private T GetTokenValue(object value);
    // 0x06000461  slot 4  RVA 0x032FFDBC
    public virtual sealed object Convert(object value, System.Type type);
    // 0x06000462  slot 5  RVA 0x032FFEDC
    public virtual sealed bool ToBoolean(object value);
    // 0x06000463  slot 6  RVA 0x032FFF38
    public virtual sealed int ToInt32(object value);
    // 0x06000464  slot 7  RVA 0x032FFF94
    public virtual sealed long ToInt64(object value);
    // 0x06000465  slot 8  RVA 0x032FFFF0
    public virtual sealed float ToSingle(object value);
    // 0x06000466  slot 9  RVA 0x0330004C
    public virtual sealed string ToString(object value);
  }
}

namespace Newtonsoft.Json.Serialization
{
  // token 0x020000B2
  public class JsonISerializableContract : Newtonsoft.Json.Serialization.JsonContainerContract
  {
    // 0x04000286
    Newtonsoft.Json.Serialization.ObjectConstructor<object> <ISerializableCreator>k__BackingField;
    // 0x06000467  slot 65535  RVA 0x033000A8
    public Newtonsoft.Json.Serialization.ObjectConstructor<object> get_ISerializableCreator();
    // 0x06000468  slot 65535  RVA 0x033000B0
    public void set_ISerializableCreator(Newtonsoft.Json.Serialization.ObjectConstructor<object> value);
    // 0x06000469  slot 65535  RVA 0x033000B8
    public void .ctor(System.Type underlyingType);
    // 0x170000AE
    public T ISerializableCreator { get; set; }
  }
}

namespace Newtonsoft.Json.Serialization
{
  // token 0x020000B3
  public class JsonLinqContract : Newtonsoft.Json.Serialization.JsonContract
  {
    // 0x0600046A  slot 65535  RVA 0x033000E0
    public void .ctor(System.Type underlyingType);
  }
}

namespace Newtonsoft.Json.Serialization
{
  // token 0x020000B4
  public class JsonObjectContract : Newtonsoft.Json.Serialization.JsonContainerContract
  {
    // 0x04000287
    Newtonsoft.Json.MemberSerialization <MemberSerialization>k__BackingField;
    // 0x04000288
    System.Nullable<Newtonsoft.Json.MissingMemberHandling> <MissingMemberHandling>k__BackingField;
    // 0x04000289
    System.Nullable<Newtonsoft.Json.Required> <ItemRequired>k__BackingField;
    // 0x0400028A
    System.Nullable<Newtonsoft.Json.NullValueHandling> <ItemNullValueHandling>k__BackingField;
    // 0x0400028B
    Newtonsoft.Json.Serialization.JsonPropertyCollection <Properties>k__BackingField;
    // 0x0400028C
    Newtonsoft.Json.Serialization.ExtensionDataSetter <ExtensionDataSetter>k__BackingField;
    // 0x0400028D
    Newtonsoft.Json.Serialization.ExtensionDataGetter <ExtensionDataGetter>k__BackingField;
    // 0x0400028E
    System.Func<string, string> <ExtensionDataNameResolver>k__BackingField;
    // 0x0400028F
    bool ExtensionDataIsJToken;
    // 0x04000290
    System.Nullable<bool> _hasRequiredOrDefaultValueProperties;
    // 0x04000291
    Newtonsoft.Json.Serialization.ObjectConstructor<object> _overrideCreator;
    // 0x04000292
    Newtonsoft.Json.Serialization.ObjectConstructor<object> _parameterizedCreator;
    // 0x04000293
    Newtonsoft.Json.Serialization.JsonPropertyCollection _creatorParameters;
    // 0x04000294
    System.Type _extensionDataValueType;
    // 0x0600046B  slot 65535  RVA 0x03300130
    public Newtonsoft.Json.MemberSerialization get_MemberSerialization();
    // 0x0600046C  slot 65535  RVA 0x03300138
    public void set_MemberSerialization(Newtonsoft.Json.MemberSerialization value);
    // 0x0600046D  slot 65535  RVA 0x03300140
    public System.Nullable<Newtonsoft.Json.MissingMemberHandling> get_MissingMemberHandling();
    // 0x0600046E  slot 65535  RVA 0x03300148
    public void set_MissingMemberHandling(System.Nullable<Newtonsoft.Json.MissingMemberHandling> value);
    // 0x0600046F  slot 65535  RVA 0x03300150
    public System.Nullable<Newtonsoft.Json.Required> get_ItemRequired();
    // 0x06000470  slot 65535  RVA 0x03300158
    public void set_ItemRequired(System.Nullable<Newtonsoft.Json.Required> value);
    // 0x06000471  slot 65535  RVA 0x03300160
    public System.Nullable<Newtonsoft.Json.NullValueHandling> get_ItemNullValueHandling();
    // 0x06000472  slot 65535  RVA 0x03300168
    public void set_ItemNullValueHandling(System.Nullable<Newtonsoft.Json.NullValueHandling> value);
    // 0x06000473  slot 65535  RVA 0x03300170
    public Newtonsoft.Json.Serialization.JsonPropertyCollection get_Properties();
    // 0x06000474  slot 65535  RVA 0x03300178
    public Newtonsoft.Json.Serialization.JsonPropertyCollection get_CreatorParameters();
    // 0x06000475  slot 65535  RVA 0x033001F0
    public Newtonsoft.Json.Serialization.ObjectConstructor<object> get_OverrideCreator();
    // 0x06000476  slot 65535  RVA 0x033001F8
    public void set_OverrideCreator(Newtonsoft.Json.Serialization.ObjectConstructor<object> value);
    // 0x06000477  slot 65535  RVA 0x03300200
    internal Newtonsoft.Json.Serialization.ObjectConstructor<object> get_ParameterizedCreator();
    // 0x06000478  slot 65535  RVA 0x03300208
    internal void set_ParameterizedCreator(Newtonsoft.Json.Serialization.ObjectConstructor<object> value);
    // 0x06000479  slot 65535  RVA 0x03300210
    public Newtonsoft.Json.Serialization.ExtensionDataSetter get_ExtensionDataSetter();
    // 0x0600047A  slot 65535  RVA 0x03300218
    public void set_ExtensionDataSetter(Newtonsoft.Json.Serialization.ExtensionDataSetter value);
    // 0x0600047B  slot 65535  RVA 0x03300220
    public Newtonsoft.Json.Serialization.ExtensionDataGetter get_ExtensionDataGetter();
    // 0x0600047C  slot 65535  RVA 0x03300228
    public void set_ExtensionDataGetter(Newtonsoft.Json.Serialization.ExtensionDataGetter value);
    // 0x0600047D  slot 65535  RVA 0x03300230
    public void set_ExtensionDataValueType(System.Type value);
    // 0x0600047E  slot 65535  RVA 0x03300318
    public System.Func<string, string> get_ExtensionDataNameResolver();
    // 0x0600047F  slot 65535  RVA 0x03300320
    public void set_ExtensionDataNameResolver(System.Func<string, string> value);
    // 0x06000480  slot 65535  RVA 0x03300328
    internal bool get_HasRequiredOrDefaultValueProperties();
    // 0x06000481  slot 65535  RVA 0x033006F8
    public void .ctor(System.Type underlyingType);
    // 0x06000482  slot 65535  RVA 0x0330077C
    internal object GetUninitializedObject();
    // 0x170000AF
    public T MemberSerialization { get; set; }
    // 0x170000B0
    public T MissingMemberHandling { get; set; }
    // 0x170000B1
    public T ItemRequired { get; set; }
    // 0x170000B2
    public T ItemNullValueHandling { get; set; }
    // 0x170000B3
    public T Properties { get; set; }
    // 0x170000B4
    public T CreatorParameters { get; set; }
    // 0x170000B5
    public T OverrideCreator { get; set; }
    // 0x170000B6
    public TProcessor ParameterizedCreator { get; set; }
    // 0x170000B7
    public FieldType ExtensionDataSetter { get; set; }
    // 0x170000B8
    public ReturnType ExtensionDataGetter { get; set; }
    // 0x170000B9
    public void ExtensionDataValueType { get; set; }
    // 0x170000BA
    public FieldType ExtensionDataNameResolver { get; set; }
    // 0x170000BB
    public ReturnType HasRequiredOrDefaultValueProperties { get; set; }
  }
}

namespace Newtonsoft.Json.Serialization
{
  // token 0x020000B5
  public class JsonPrimitiveContract : Newtonsoft.Json.Serialization.JsonContract
  {
    // 0x04000295
    Newtonsoft.Json.Utilities.PrimitiveTypeCode <TypeCode>k__BackingField;
    // 0x04000296
    System.Collections.Generic.Dictionary<System.Type, Newtonsoft.Json.ReadType> ReadTypeMap;
    // 0x06000483  slot 65535  RVA 0x03300F7C
    internal Newtonsoft.Json.Utilities.PrimitiveTypeCode get_TypeCode();
    // 0x06000484  slot 65535  RVA 0x03300F84
    internal void set_TypeCode(Newtonsoft.Json.Utilities.PrimitiveTypeCode value);
    // 0x06000485  slot 65535  RVA 0x03300F8C
    public void .ctor(System.Type underlyingType);
    // 0x06000486  slot 65535  RVA 0x03301094
    private static void .cctor();
    // 0x170000BC
    public T TypeCode { get; set; }
  }
}

namespace Newtonsoft.Json.Serialization
{
  // token 0x020000B6
  public class JsonProperty
  {
    // 0x04000297
    System.Nullable<Newtonsoft.Json.Required> _required;
    // 0x04000298
    bool _hasExplicitDefaultValue;
    // 0x04000299
    object _defaultValue;
    // 0x0400029A
    bool _hasGeneratedDefaultValue;
    // 0x0400029B
    string _propertyName;
    // 0x0400029C
    bool _skipPropertyNameEscape;
    // 0x0400029D
    System.Type _propertyType;
    // 0x0400029E
    Newtonsoft.Json.Serialization.JsonContract <PropertyContract>k__BackingField;
    // 0x0400029F
    System.Type <DeclaringType>k__BackingField;
    // 0x040002A0
    System.Nullable<int> <Order>k__BackingField;
    // 0x040002A1
    string <UnderlyingName>k__BackingField;
    // 0x040002A2
    Newtonsoft.Json.Serialization.IValueProvider <ValueProvider>k__BackingField;
    // 0x040002A3
    Newtonsoft.Json.Serialization.IAttributeProvider <AttributeProvider>k__BackingField;
    // 0x040002A4
    Newtonsoft.Json.JsonConverter <Converter>k__BackingField;
    // 0x040002A5
    bool <Ignored>k__BackingField;
    // 0x040002A6
    bool <Readable>k__BackingField;
    // 0x040002A7
    bool <Writable>k__BackingField;
    // 0x040002A8
    bool <HasMemberAttribute>k__BackingField;
    // 0x040002A9
    System.Nullable<bool> <IsReference>k__BackingField;
    // 0x040002AA
    System.Nullable<Newtonsoft.Json.NullValueHandling> <NullValueHandling>k__BackingField;
    // 0x040002AB
    System.Nullable<Newtonsoft.Json.DefaultValueHandling> <DefaultValueHandling>k__BackingField;
    // 0x040002AC
    System.Nullable<Newtonsoft.Json.ReferenceLoopHandling> <ReferenceLoopHandling>k__BackingField;
    // 0x040002AD
    System.Nullable<Newtonsoft.Json.ObjectCreationHandling> <ObjectCreationHandling>k__BackingField;
    // 0x040002AE
    System.Nullable<Newtonsoft.Json.TypeNameHandling> <TypeNameHandling>k__BackingField;
    // 0x040002AF
    System.Predicate<object> <ShouldSerialize>k__BackingField;
    // 0x040002B0
    System.Predicate<object> <ShouldDeserialize>k__BackingField;
    // 0x040002B1
    System.Predicate<object> <GetIsSpecified>k__BackingField;
    // 0x040002B2
    System.Action<object, object> <SetIsSpecified>k__BackingField;
    // 0x040002B3
    Newtonsoft.Json.JsonConverter <ItemConverter>k__BackingField;
    // 0x040002B4
    System.Nullable<bool> <ItemIsReference>k__BackingField;
    // 0x040002B5
    System.Nullable<Newtonsoft.Json.TypeNameHandling> <ItemTypeNameHandling>k__BackingField;
    // 0x040002B6
    System.Nullable<Newtonsoft.Json.ReferenceLoopHandling> <ItemReferenceLoopHandling>k__BackingField;
    // 0x06000487  slot 65535  RVA 0x03525C18
    internal Newtonsoft.Json.Serialization.JsonContract get_PropertyContract();
    // 0x06000488  slot 65535  RVA 0x03525C20
    internal void set_PropertyContract(Newtonsoft.Json.Serialization.JsonContract value);
    // 0x06000489  slot 65535  RVA 0x03525C28
    public string get_PropertyName();
    // 0x0600048A  slot 65535  RVA 0x03525C30
    public void set_PropertyName(string value);
    // 0x0600048B  slot 65535  RVA 0x03525CC0
    public System.Type get_DeclaringType();
    // 0x0600048C  slot 65535  RVA 0x03525CC8
    public void set_DeclaringType(System.Type value);
    // 0x0600048D  slot 65535  RVA 0x03525CD0
    public System.Nullable<int> get_Order();
    // 0x0600048E  slot 65535  RVA 0x03525CD8
    public void set_Order(System.Nullable<int> value);
    // 0x0600048F  slot 65535  RVA 0x03525CE0
    public string get_UnderlyingName();
    // 0x06000490  slot 65535  RVA 0x03525CE8
    public void set_UnderlyingName(string value);
    // 0x06000491  slot 65535  RVA 0x03525CF0
    public Newtonsoft.Json.Serialization.IValueProvider get_ValueProvider();
    // 0x06000492  slot 65535  RVA 0x03525CF8
    public void set_ValueProvider(Newtonsoft.Json.Serialization.IValueProvider value);
    // 0x06000493  slot 65535  RVA 0x03525D00
    public void set_AttributeProvider(Newtonsoft.Json.Serialization.IAttributeProvider value);
    // 0x06000494  slot 65535  RVA 0x03525D08
    public System.Type get_PropertyType();
    // 0x06000495  slot 65535  RVA 0x03525D10
    public void set_PropertyType(System.Type value);
    // 0x06000496  slot 65535  RVA 0x03525D98
    public Newtonsoft.Json.JsonConverter get_Converter();
    // 0x06000497  slot 65535  RVA 0x03525DA0
    public void set_Converter(Newtonsoft.Json.JsonConverter value);
    // 0x06000498  slot 65535  RVA 0x03525DA8
    public bool get_Ignored();
    // 0x06000499  slot 65535  RVA 0x03525DB0
    public void set_Ignored(bool value);
    // 0x0600049A  slot 65535  RVA 0x03525DBC
    public bool get_Readable();
    // 0x0600049B  slot 65535  RVA 0x03525DC4
    public void set_Readable(bool value);
    // 0x0600049C  slot 65535  RVA 0x03525DD0
    public bool get_Writable();
    // 0x0600049D  slot 65535  RVA 0x03525DD8
    public void set_Writable(bool value);
    // 0x0600049E  slot 65535  RVA 0x03525DE4
    public bool get_HasMemberAttribute();
    // 0x0600049F  slot 65535  RVA 0x03525DEC
    public void set_HasMemberAttribute(bool value);
    // 0x060004A0  slot 65535  RVA 0x03525DF8
    public object get_DefaultValue();
    // 0x060004A1  slot 65535  RVA 0x03525E10
    public void set_DefaultValue(object value);
    // 0x060004A2  slot 65535  RVA 0x03525E20
    internal object GetResolvedDefaultValue();
    // 0x060004A3  slot 65535  RVA 0x03525EF8
    public Newtonsoft.Json.Required get_Required();
    // 0x060004A4  slot 65535  RVA 0x03525F38
    public System.Nullable<bool> get_IsReference();
    // 0x060004A5  slot 65535  RVA 0x03525F40
    public void set_IsReference(System.Nullable<bool> value);
    // 0x060004A6  slot 65535  RVA 0x03525F48
    public System.Nullable<Newtonsoft.Json.NullValueHandling> get_NullValueHandling();
    // 0x060004A7  slot 65535  RVA 0x03525F50
    public void set_NullValueHandling(System.Nullable<Newtonsoft.Json.NullValueHandling> value);
    // 0x060004A8  slot 65535  RVA 0x03525F58
    public System.Nullable<Newtonsoft.Json.DefaultValueHandling> get_DefaultValueHandling();
    // 0x060004A9  slot 65535  RVA 0x03525F60
    public void set_DefaultValueHandling(System.Nullable<Newtonsoft.Json.DefaultValueHandling> value);
    // 0x060004AA  slot 65535  RVA 0x03525F68
    public System.Nullable<Newtonsoft.Json.ReferenceLoopHandling> get_ReferenceLoopHandling();
    // 0x060004AB  slot 65535  RVA 0x03525F70
    public void set_ReferenceLoopHandling(System.Nullable<Newtonsoft.Json.ReferenceLoopHandling> value);
    // 0x060004AC  slot 65535  RVA 0x03525F78
    public System.Nullable<Newtonsoft.Json.ObjectCreationHandling> get_ObjectCreationHandling();
    // 0x060004AD  slot 65535  RVA 0x03525F80
    public void set_ObjectCreationHandling(System.Nullable<Newtonsoft.Json.ObjectCreationHandling> value);
    // 0x060004AE  slot 65535  RVA 0x03525F88
    public System.Nullable<Newtonsoft.Json.TypeNameHandling> get_TypeNameHandling();
    // 0x060004AF  slot 65535  RVA 0x03525F90
    public void set_TypeNameHandling(System.Nullable<Newtonsoft.Json.TypeNameHandling> value);
    // 0x060004B0  slot 65535  RVA 0x03525F98
    public System.Predicate<object> get_ShouldSerialize();
    // 0x060004B1  slot 65535  RVA 0x03525FA0
    public void set_ShouldSerialize(System.Predicate<object> value);
    // 0x060004B2  slot 65535  RVA 0x03525FA8
    public System.Predicate<object> get_ShouldDeserialize();
    // 0x060004B3  slot 65535  RVA 0x03525FB0
    public System.Predicate<object> get_GetIsSpecified();
    // 0x060004B4  slot 65535  RVA 0x03525FB8
    public void set_GetIsSpecified(System.Predicate<object> value);
    // 0x060004B5  slot 65535  RVA 0x03525FC0
    public System.Action<object, object> get_SetIsSpecified();
    // 0x060004B6  slot 65535  RVA 0x03525FC8
    public void set_SetIsSpecified(System.Action<object, object> value);
    // 0x060004B7  slot 3  RVA 0x03525FD0
    public virtual string ToString();
    // 0x060004B8  slot 65535  RVA 0x03526028
    public Newtonsoft.Json.JsonConverter get_ItemConverter();
    // 0x060004B9  slot 65535  RVA 0x03526030
    public void set_ItemConverter(Newtonsoft.Json.JsonConverter value);
    // 0x060004BA  slot 65535  RVA 0x03526038
    public System.Nullable<bool> get_ItemIsReference();
    // 0x060004BB  slot 65535  RVA 0x03526040
    public void set_ItemIsReference(System.Nullable<bool> value);
    // 0x060004BC  slot 65535  RVA 0x03526048
    public System.Nullable<Newtonsoft.Json.TypeNameHandling> get_ItemTypeNameHandling();
    // 0x060004BD  slot 65535  RVA 0x03526050
    public void set_ItemTypeNameHandling(System.Nullable<Newtonsoft.Json.TypeNameHandling> value);
    // 0x060004BE  slot 65535  RVA 0x03526058
    public System.Nullable<Newtonsoft.Json.ReferenceLoopHandling> get_ItemReferenceLoopHandling();
    // 0x060004BF  slot 65535  RVA 0x03526060
    public void set_ItemReferenceLoopHandling(System.Nullable<Newtonsoft.Json.ReferenceLoopHandling> value);
    // 0x060004C0  slot 65535  RVA 0x03526068
    internal void WritePropertyName(Newtonsoft.Json.JsonWriter writer);
    // 0x060004C1  slot 65535  RVA 0x035260B0
    public void .ctor();
    // 0x170000BD
    public T PropertyContract { get; set; }
    // 0x170000BE
    public T PropertyName { get; set; }
    // 0x170000BF
    public T DeclaringType { get; set; }
    // 0x170000C0
    public T Order { get; set; }
    // 0x170000C1
    public T UnderlyingName { get; set; }
    // 0x170000C2
    public T ValueProvider { get; set; }
    // 0x170000C3
    public void AttributeProvider { get; set; }
    // 0x170000C4
    public ArrayType PropertyType { get; set; }
    // 0x170000C5
    public ReturnType Converter { get; set; }
    // 0x170000C6
    public FieldType Ignored { get; set; }
    // 0x170000C7
    public FieldType Readable { get; set; }
    // 0x170000C8
    public ReturnType Writable { get; set; }
    // 0x170000C9
    public ReturnType HasMemberAttribute { get; set; }
    // 0x170000CA
    public ReturnType DefaultValue { get; set; }
    // 0x170000CB
    public FieldType Required { get; set; }
    // 0x170000CC
    public FieldType IsReference { get; set; }
    // 0x170000CD
    public FieldType NullValueHandling { get; set; }
    // 0x170000CE
    public U DefaultValueHandling { get; set; }
    // 0x170000CF
    public T ReferenceLoopHandling { get; set; }
    // 0x170000D0
    public T ObjectCreationHandling { get; set; }
    // 0x170000D1
    public T TypeNameHandling { get; set; }
    // 0x170000D2
    public T ShouldSerialize { get; set; }
    // 0x170000D3
    public T ShouldDeserialize { get; set; }
    // 0x170000D4
    public T GetIsSpecified { get; set; }
    // 0x170000D5
    public T SetIsSpecified { get; set; }
    // 0x170000D6
    public T ItemConverter { get; set; }
    // 0x170000D7
    public T ItemIsReference { get; set; }
    // 0x170000D8
    public T ItemTypeNameHandling { get; set; }
    // 0x170000D9
    public T ItemReferenceLoopHandling { get; set; }
  }
}

namespace Newtonsoft.Json.Serialization
{
  // token 0x020000B7
  public class JsonPropertyCollection : System.Collections.ObjectModel.KeyedCollection<string, Newtonsoft.Json.Serialization.JsonProperty>
  {
    // 0x040002B7
    System.Type _type;
    // 0x040002B8
    System.Collections.Generic.List<Newtonsoft.Json.Serialization.JsonProperty> _list;
    // 0x060004C2  slot 65535  RVA 0x035260E0
    public void .ctor(System.Type type);
    // 0x060004C3  slot 39  RVA 0x03526230
    protected virtual string GetKeyForItem(Newtonsoft.Json.Serialization.JsonProperty item);
    // 0x060004C4  slot 65535  RVA 0x03526248
    public void AddProperty(Newtonsoft.Json.Serialization.JsonProperty property);
    // 0x060004C5  slot 65535  RVA 0x03526550
    public Newtonsoft.Json.Serialization.JsonProperty GetClosestMatchProperty(string propertyName);
    // 0x060004C6  slot 65535  RVA 0x03526688
    private bool TryGetValue(string key, Newtonsoft.Json.Serialization.JsonProperty item);
    // 0x060004C7  slot 65535  RVA 0x03526594
    public Newtonsoft.Json.Serialization.JsonProperty GetProperty(string propertyName, System.StringComparison comparisonType);
  }
}

  // token 0x020000B9
  private class ReferenceEqualsEqualityComparer
  {
    // 0x060004CE  slot 4  RVA 0x04325F1C
    private virtual sealed bool System.Collections.Generic.IEqualityComparer<System.Object>.Equals(object x, object y);
    // 0x060004CF  slot 5  RVA 0x04325F28
    private virtual sealed int System.Collections.Generic.IEqualityComparer<System.Object>.GetHashCode(object obj);
    // 0x060004D0  slot 65535  RVA 0x04325F34
    public void .ctor();
  }

namespace Newtonsoft.Json.Serialization
{
  // token 0x020000B8
  internal interface JsonSerializerInternalBase
  {
    // 0x040002B9
    Newtonsoft.Json.Serialization.ErrorContext _currentErrorContext;
    // 0x040002BA
    Newtonsoft.Json.Utilities.BidirectionalDictionary<string, object> _mappings;
    // 0x040002BB
    Newtonsoft.Json.JsonSerializer Serializer;
    // 0x040002BC
    Newtonsoft.Json.Serialization.ITraceWriter TraceWriter;
    // 0x040002BD
    Newtonsoft.Json.Serialization.JsonSerializerProxy InternalSerializer;
    // 0x060004C8  slot 65535  RVA 0x0352E46C
    protected void .ctor(Newtonsoft.Json.JsonSerializer serializer);
    // 0x060004C9  slot 65535  RVA 0x0352E4F8
    internal Newtonsoft.Json.Utilities.BidirectionalDictionary<string, object> get_DefaultReferenceMappings();
    // 0x060004CA  slot 65535  RVA 0x0352E600
    protected Newtonsoft.Json.NullValueHandling ResolvedNullValueHandling(Newtonsoft.Json.Serialization.JsonObjectContract containerContract, Newtonsoft.Json.Serialization.JsonProperty property);
    // 0x060004CB  slot 65535  RVA 0x0352E688
    private Newtonsoft.Json.Serialization.ErrorContext GetErrorContext(object currentObject, object member, string path, System.Exception error);
    // 0x060004CC  slot 65535  RVA 0x0352E77C
    protected void ClearErrorContext();
    // 0x060004CD  slot 65535  RVA 0x0352E7E0
    protected bool IsErrorHandled(object currentObject, Newtonsoft.Json.Serialization.JsonContract contract, object keyValue, Newtonsoft.Json.IJsonLineInfo lineInfo, string path, System.Exception ex);
    // 0x170000DA
    public T DefaultReferenceMappings { get; set; }
  }
}

  // token 0x020000BB
  internal sealed enum PropertyPresence
  {
    // 0x040002BE
    int value__;
    // 0x040002BF
    PropertyPresence None;
    // 0x040002C0
    PropertyPresence Null;
    // 0x040002C1
    PropertyPresence Value;
  }

  // token 0x020000BC
  internal class CreatorPropertyContext
  {
    // 0x040002C2
    string Name;
    // 0x040002C3
    Newtonsoft.Json.Serialization.JsonProperty Property;
    // 0x040002C4
    Newtonsoft.Json.Serialization.JsonProperty ConstructorProperty;
    // 0x040002C5
    System.Nullable<PropertyPresence> Presence;
    // 0x040002C6
    object Value;
    // 0x040002C7
    bool Used;
    // 0x06000501  slot 65535  RVA 0x04326010
    public void .ctor(string name);
  }

  // token 0x020000BD
  private sealed class <>c__DisplayClass38_0
  {
    // 0x040002C8
    Newtonsoft.Json.Serialization.JsonProperty property;
    // 0x06000502  slot 65535  RVA 0x04325FE4
    public void .ctor();
    // 0x06000503  slot 65535  RVA 0x04325FEC
    internal bool <CreateObjectUsingCreatorWithParameters>b__1(CreatorPropertyContext p);
  }

  // token 0x020000BE
  private sealed class <>c
  {
    // 0x040002C9
    <>c <>9;
    // 0x040002CA
    System.Func<Newtonsoft.Json.Serialization.JsonProperty, string> <>9__38_0;
    // 0x040002CB
    System.Func<Newtonsoft.Json.Serialization.JsonProperty, string> <>9__38_2;
    // 0x040002CC
    System.Func<Newtonsoft.Json.Serialization.JsonProperty, Newtonsoft.Json.Serialization.JsonProperty> <>9__42_0;
    // 0x040002CD
    System.Func<Newtonsoft.Json.Serialization.JsonProperty, PropertyPresence> <>9__42_1;
    // 0x06000504  slot 65535  RVA 0x04325F3C
    private static void .cctor();
    // 0x06000505  slot 65535  RVA 0x04325F9C
    public void .ctor();
    // 0x06000506  slot 65535  RVA 0x04325FA4
    internal string <CreateObjectUsingCreatorWithParameters>b__38_0(Newtonsoft.Json.Serialization.JsonProperty p);
    // 0x06000507  slot 65535  RVA 0x04325FBC
    internal string <CreateObjectUsingCreatorWithParameters>b__38_2(Newtonsoft.Json.Serialization.JsonProperty p);
    // 0x06000508  slot 65535  RVA 0x04325FD4
    internal Newtonsoft.Json.Serialization.JsonProperty <PopulateObject>b__42_0(Newtonsoft.Json.Serialization.JsonProperty m);
    // 0x06000509  slot 65535  RVA 0x04325FDC
    internal PropertyPresence <PopulateObject>b__42_1(Newtonsoft.Json.Serialization.JsonProperty m);
  }

namespace Newtonsoft.Json.Serialization
{
  // token 0x020000BA
  internal class JsonSerializerInternalReader : Newtonsoft.Json.Serialization.JsonSerializerInternalBase
  {
    // 0x060004D1  slot 65535  RVA 0x0352CBBC
    public void .ctor(Newtonsoft.Json.JsonSerializer serializer);
    // 0x060004D2  slot 65535  RVA 0x0352CBC0
    public void Populate(Newtonsoft.Json.JsonReader reader, object target);
    // 0x060004D3  slot 65535  RVA 0x03530680
    private Newtonsoft.Json.Serialization.JsonContract GetContractSafe(System.Type type);
    // 0x060004D4  slot 65535  RVA 0x03530718
    private Newtonsoft.Json.Serialization.JsonContract GetContract(System.Type type);
    // 0x060004D5  slot 65535  RVA 0x0352D600
    public object Deserialize(Newtonsoft.Json.JsonReader reader, System.Type objectType, bool checkAdditionalContent);
    // 0x060004D6  slot 65535  RVA 0x035311A4
    private Newtonsoft.Json.Serialization.JsonSerializerProxy GetInternalSerializer();
    // 0x060004D7  slot 65535  RVA 0x03531210
    private Newtonsoft.Json.Linq.JToken CreateJToken(Newtonsoft.Json.JsonReader reader, Newtonsoft.Json.Serialization.JsonContract contract);
    // 0x060004D8  slot 65535  RVA 0x035314FC
    private Newtonsoft.Json.Linq.JToken CreateJObject(Newtonsoft.Json.JsonReader reader);
    // 0x060004D9  slot 65535  RVA 0x03530CA8
    private object CreateValueInternal(Newtonsoft.Json.JsonReader reader, System.Type objectType, Newtonsoft.Json.Serialization.JsonContract contract, Newtonsoft.Json.Serialization.JsonProperty member, Newtonsoft.Json.Serialization.JsonContainerContract containerContract, Newtonsoft.Json.Serialization.JsonProperty containerMember, object existingValue);
    // 0x060004DA  slot 65535  RVA 0x035332E4
    private static bool CoerceEmptyStringToNull(System.Type objectType, Newtonsoft.Json.Serialization.JsonContract contract, string s);
    // 0x060004DB  slot 65535  RVA 0x03533434
    internal string GetExpectedDescription(Newtonsoft.Json.Serialization.JsonContract contract);
    // 0x060004DC  slot 65535  RVA 0x035307DC
    private Newtonsoft.Json.JsonConverter GetConverter(Newtonsoft.Json.Serialization.JsonContract contract, Newtonsoft.Json.JsonConverter memberConverter, Newtonsoft.Json.Serialization.JsonContainerContract containerContract, Newtonsoft.Json.Serialization.JsonProperty containerProperty);
    // 0x060004DD  slot 65535  RVA 0x0353193C
    private object CreateObject(Newtonsoft.Json.JsonReader reader, System.Type objectType, Newtonsoft.Json.Serialization.JsonContract contract, Newtonsoft.Json.Serialization.JsonProperty member, Newtonsoft.Json.Serialization.JsonContainerContract containerContract, Newtonsoft.Json.Serialization.JsonProperty containerMember, object existingValue);
    // 0x060004DE  slot 65535  RVA 0x035334F0
    private bool ReadMetadataPropertiesToken(Newtonsoft.Json.Linq.JTokenReader reader, System.Type objectType, Newtonsoft.Json.Serialization.JsonContract contract, Newtonsoft.Json.Serialization.JsonProperty member, Newtonsoft.Json.Serialization.JsonContainerContract containerContract, Newtonsoft.Json.Serialization.JsonProperty containerMember, object existingValue, object newValue, string id);
    // 0x060004DF  slot 65535  RVA 0x03533C80
    private bool ReadMetadataProperties(Newtonsoft.Json.JsonReader reader, System.Type objectType, Newtonsoft.Json.Serialization.JsonContract contract, Newtonsoft.Json.Serialization.JsonProperty member, Newtonsoft.Json.Serialization.JsonContainerContract containerContract, Newtonsoft.Json.Serialization.JsonProperty containerMember, object existingValue, object newValue, string id);
    // 0x060004E0  slot 65535  RVA 0x03535914
    private void ResolveTypeName(Newtonsoft.Json.JsonReader reader, System.Type objectType, Newtonsoft.Json.Serialization.JsonContract contract, Newtonsoft.Json.Serialization.JsonProperty member, Newtonsoft.Json.Serialization.JsonContainerContract containerContract, Newtonsoft.Json.Serialization.JsonProperty containerMember, string qualifiedTypeName);
    // 0x060004E1  slot 65535  RVA 0x03535FB0
    private Newtonsoft.Json.Serialization.JsonArrayContract EnsureArrayContract(Newtonsoft.Json.JsonReader reader, System.Type objectType, Newtonsoft.Json.Serialization.JsonContract contract);
    // 0x060004E2  slot 65535  RVA 0x03532538
    private object CreateList(Newtonsoft.Json.JsonReader reader, System.Type objectType, Newtonsoft.Json.Serialization.JsonContract contract, Newtonsoft.Json.Serialization.JsonProperty member, object existingValue, string id);
    // 0x060004E3  slot 65535  RVA 0x03534358
    private bool HasNoDefinedType(Newtonsoft.Json.Serialization.JsonContract contract);
    // 0x060004E4  slot 65535  RVA 0x03532C90
    private object EnsureType(Newtonsoft.Json.JsonReader reader, object value, System.Globalization.CultureInfo culture, Newtonsoft.Json.Serialization.JsonContract contract, System.Type targetType);
    // 0x060004E5  slot 65535  RVA 0x03536C2C
    private bool SetPropertyValue(Newtonsoft.Json.Serialization.JsonProperty property, Newtonsoft.Json.JsonConverter propertyConverter, Newtonsoft.Json.Serialization.JsonContainerContract containerContract, Newtonsoft.Json.Serialization.JsonProperty containerProperty, Newtonsoft.Json.JsonReader reader, object target);
    // 0x060004E6  slot 65535  RVA 0x03537150
    private bool CalculatePropertyDetails(Newtonsoft.Json.Serialization.JsonProperty property, Newtonsoft.Json.JsonConverter propertyConverter, Newtonsoft.Json.Serialization.JsonContainerContract containerContract, Newtonsoft.Json.Serialization.JsonProperty containerProperty, Newtonsoft.Json.JsonReader reader, object target, bool useExistingValue, object currentValue, Newtonsoft.Json.Serialization.JsonContract propertyContract, bool gottenCurrentValue, bool ignoredValue);
    // 0x060004E7  slot 65535  RVA 0x035377E4
    private void AddReference(Newtonsoft.Json.JsonReader reader, string id, object value);
    // 0x060004E8  slot 65535  RVA 0x035377D8
    private bool HasFlag(Newtonsoft.Json.DefaultValueHandling value, Newtonsoft.Json.DefaultValueHandling flag);
    // 0x060004E9  slot 65535  RVA 0x035376D8
    private bool ShouldSetPropertyValue(Newtonsoft.Json.Serialization.JsonProperty property, Newtonsoft.Json.Serialization.JsonObjectContract contract, object value);
    // 0x060004EA  slot 65535  RVA 0x03536180
    private System.Collections.IList CreateNewList(Newtonsoft.Json.JsonReader reader, Newtonsoft.Json.Serialization.JsonArrayContract contract, bool createdFromNonDefaultCreator);
    // 0x060004EB  slot 65535  RVA 0x03534758
    private System.Collections.IDictionary CreateNewDictionary(Newtonsoft.Json.JsonReader reader, Newtonsoft.Json.Serialization.JsonDictionaryContract contract, bool createdFromNonDefaultCreator);
    // 0x060004EC  slot 65535  RVA 0x03537BF4
    private void OnDeserializing(Newtonsoft.Json.JsonReader reader, Newtonsoft.Json.Serialization.JsonContract contract, object value);
    // 0x060004ED  slot 65535  RVA 0x03537E48
    private void OnDeserialized(Newtonsoft.Json.JsonReader reader, Newtonsoft.Json.Serialization.JsonContract contract, object value);
    // 0x060004EE  slot 65535  RVA 0x0352F150
    private object PopulateDictionary(System.Collections.IDictionary dictionary, Newtonsoft.Json.JsonReader reader, Newtonsoft.Json.Serialization.JsonDictionaryContract contract, Newtonsoft.Json.Serialization.JsonProperty containerProperty, string id);
    // 0x060004EF  slot 65535  RVA 0x0353650C
    private object PopulateMultidimensionalArray(System.Collections.IList list, Newtonsoft.Json.JsonReader reader, Newtonsoft.Json.Serialization.JsonArrayContract contract, Newtonsoft.Json.Serialization.JsonProperty containerProperty, string id);
    // 0x060004F0  slot 65535  RVA 0x0353809C
    private void ThrowUnexpectedEndException(Newtonsoft.Json.JsonReader reader, Newtonsoft.Json.Serialization.JsonContract contract, object currentObject, string message);
    // 0x060004F1  slot 65535  RVA 0x0352EBDC
    private object PopulateList(System.Collections.IList list, Newtonsoft.Json.JsonReader reader, Newtonsoft.Json.Serialization.JsonArrayContract contract, Newtonsoft.Json.Serialization.JsonProperty containerProperty, string id);
    // 0x060004F2  slot 65535  RVA 0x03535184
    private object CreateISerializable(Newtonsoft.Json.JsonReader reader, Newtonsoft.Json.Serialization.JsonISerializableContract contract, Newtonsoft.Json.Serialization.JsonProperty member, string id);
    // 0x060004F3  slot 65535  RVA 0x035381E4
    internal object CreateISerializableItem(Newtonsoft.Json.Linq.JToken token, System.Type type, Newtonsoft.Json.Serialization.JsonISerializableContract contract, Newtonsoft.Json.Serialization.JsonProperty member);
    // 0x060004F4  slot 65535  RVA 0x03534A70
    private object CreateDynamic(Newtonsoft.Json.JsonReader reader, Newtonsoft.Json.Serialization.JsonDynamicContract contract, Newtonsoft.Json.Serialization.JsonProperty member, string id);
    // 0x060004F5  slot 65535  RVA 0x035382E4
    private object CreateObjectUsingCreatorWithParameters(Newtonsoft.Json.JsonReader reader, Newtonsoft.Json.Serialization.JsonObjectContract contract, Newtonsoft.Json.Serialization.JsonProperty containerProperty, Newtonsoft.Json.Serialization.ObjectConstructor<object> creator, string id);
    // 0x060004F6  slot 65535  RVA 0x03530854
    private object DeserializeConvertable(Newtonsoft.Json.JsonConverter converter, Newtonsoft.Json.JsonReader reader, System.Type objectType, object existingValue);
    // 0x060004F7  slot 65535  RVA 0x03539FB0
    private System.Collections.Generic.List<CreatorPropertyContext> ResolvePropertyAndCreatorValues(Newtonsoft.Json.Serialization.JsonObjectContract contract, Newtonsoft.Json.Serialization.JsonProperty containerProperty, Newtonsoft.Json.JsonReader reader, System.Type objectType);
    // 0x060004F8  slot 65535  RVA 0x03534468
    public object CreateNewObject(Newtonsoft.Json.JsonReader reader, Newtonsoft.Json.Serialization.JsonObjectContract objectContract, Newtonsoft.Json.Serialization.JsonProperty containerMember, Newtonsoft.Json.Serialization.JsonProperty containerProperty, string id, bool createdFromNonDefaultCreator);
    // 0x060004F9  slot 65535  RVA 0x0352FB3C
    private object PopulateObject(object newObject, Newtonsoft.Json.JsonReader reader, Newtonsoft.Json.Serialization.JsonObjectContract contract, Newtonsoft.Json.Serialization.JsonProperty member, string id);
    // 0x060004FA  slot 65535  RVA 0x0353ADF0
    private bool ShouldDeserialize(Newtonsoft.Json.JsonReader reader, Newtonsoft.Json.Serialization.JsonProperty property, object target);
    // 0x060004FB  slot 65535  RVA 0x03531814
    private bool CheckPropertyName(Newtonsoft.Json.JsonReader reader, string memberName);
    // 0x060004FC  slot 65535  RVA 0x0353AC60
    private void SetExtensionData(Newtonsoft.Json.Serialization.JsonObjectContract contract, Newtonsoft.Json.Serialization.JsonProperty member, Newtonsoft.Json.JsonReader reader, string memberName, object o);
    // 0x060004FD  slot 65535  RVA 0x0353AB8C
    private object ReadExtensionDataValue(Newtonsoft.Json.Serialization.JsonObjectContract contract, Newtonsoft.Json.Serialization.JsonProperty member, Newtonsoft.Json.JsonReader reader);
    // 0x060004FE  slot 65535  RVA 0x0353A65C
    private void EndProcessProperty(object newObject, Newtonsoft.Json.JsonReader reader, Newtonsoft.Json.Serialization.JsonObjectContract contract, int initialDepth, Newtonsoft.Json.Serialization.JsonProperty property, PropertyPresence presence, bool setDefaultValue);
    // 0x060004FF  slot 65535  RVA 0x0353B08C
    private void SetPropertyPresence(Newtonsoft.Json.JsonReader reader, Newtonsoft.Json.Serialization.JsonProperty property, System.Collections.Generic.Dictionary<Newtonsoft.Json.Serialization.JsonProperty, PropertyPresence> requiredProperties);
    // 0x06000500  slot 65535  RVA 0x03531134
    private void HandleError(Newtonsoft.Json.JsonReader reader, bool readPastError, int initialDepth);
  }
}

namespace Newtonsoft.Json.Serialization
{
  // token 0x020000BF
  internal class JsonSerializerInternalWriter : Newtonsoft.Json.Serialization.JsonSerializerInternalBase
  {
    // 0x040002CE
    System.Type _rootType;
    // 0x040002CF
    int _rootLevel;
    // 0x040002D0
    System.Collections.Generic.List<object> _serializeStack;
    // 0x0600050A  slot 65535  RVA 0x0352DF34
    public void .ctor(Newtonsoft.Json.JsonSerializer serializer);
    // 0x0600050B  slot 65535  RVA 0x0352DFB8
    public void Serialize(Newtonsoft.Json.JsonWriter jsonWriter, object value, System.Type objectType);
    // 0x0600050C  slot 65535  RVA 0x0353BCE0
    private Newtonsoft.Json.Serialization.JsonSerializerProxy GetInternalSerializer();
    // 0x0600050D  slot 65535  RVA 0x0353B1A4
    private Newtonsoft.Json.Serialization.JsonContract GetContractSafe(object value);
    // 0x0600050E  slot 65535  RVA 0x0353BD4C
    private Newtonsoft.Json.Serialization.JsonContract GetContract(object value);
    // 0x0600050F  slot 65535  RVA 0x0353BE24
    private void SerializePrimitive(Newtonsoft.Json.JsonWriter writer, object value, Newtonsoft.Json.Serialization.JsonPrimitiveContract contract, Newtonsoft.Json.Serialization.JsonProperty member, Newtonsoft.Json.Serialization.JsonContainerContract containerContract, Newtonsoft.Json.Serialization.JsonProperty containerProperty);
    // 0x06000510  slot 65535  RVA 0x0353B608
    private void SerializeValue(Newtonsoft.Json.JsonWriter writer, object value, Newtonsoft.Json.Serialization.JsonContract valueContract, Newtonsoft.Json.Serialization.JsonProperty member, Newtonsoft.Json.Serialization.JsonContainerContract containerContract, Newtonsoft.Json.Serialization.JsonProperty containerProperty);
    // 0x06000511  slot 65535  RVA 0x0353EF0C
    private System.Nullable<bool> ResolveIsReference(Newtonsoft.Json.Serialization.JsonContract contract, Newtonsoft.Json.Serialization.JsonProperty property, Newtonsoft.Json.Serialization.JsonContainerContract collectionContract, Newtonsoft.Json.Serialization.JsonProperty containerProperty);
    // 0x06000512  slot 65535  RVA 0x0353B1B4
    private bool ShouldWriteReference(object value, Newtonsoft.Json.Serialization.JsonProperty property, Newtonsoft.Json.Serialization.JsonContract valueContract, Newtonsoft.Json.Serialization.JsonContainerContract collectionContract, Newtonsoft.Json.Serialization.JsonProperty containerProperty);
    // 0x06000513  slot 65535  RVA 0x0353EFC8
    private bool ShouldWriteProperty(object memberValue, Newtonsoft.Json.Serialization.JsonObjectContract containerContract, Newtonsoft.Json.Serialization.JsonProperty property);
    // 0x06000514  slot 65535  RVA 0x0353F0A8
    private bool CheckForCircularReference(Newtonsoft.Json.JsonWriter writer, object value, Newtonsoft.Json.Serialization.JsonProperty property, Newtonsoft.Json.Serialization.JsonContract contract, Newtonsoft.Json.Serialization.JsonContainerContract containerContract, Newtonsoft.Json.Serialization.JsonProperty containerProperty);
    // 0x06000515  slot 65535  RVA 0x0353B360
    private void WriteReference(Newtonsoft.Json.JsonWriter writer, object value);
    // 0x06000516  slot 65535  RVA 0x0353F66C
    private string GetReference(Newtonsoft.Json.JsonWriter writer, object value);
    // 0x06000517  slot 65535  RVA 0x0353F884
    internal static bool TryConvertToString(object value, System.Type type, string s);
    // 0x06000518  slot 65535  RVA 0x0353D9E0
    private void SerializeString(Newtonsoft.Json.JsonWriter writer, object value, Newtonsoft.Json.Serialization.JsonStringContract contract);
    // 0x06000519  slot 65535  RVA 0x0353F998
    private void OnSerializing(Newtonsoft.Json.JsonWriter writer, Newtonsoft.Json.Serialization.JsonContract contract, object value);
    // 0x0600051A  slot 65535  RVA 0x0353FBCC
    private void OnSerialized(Newtonsoft.Json.JsonWriter writer, Newtonsoft.Json.Serialization.JsonContract contract, object value);
    // 0x0600051B  slot 65535  RVA 0x0353C9C8
    private void SerializeObject(Newtonsoft.Json.JsonWriter writer, object value, Newtonsoft.Json.Serialization.JsonObjectContract contract, Newtonsoft.Json.Serialization.JsonProperty member, Newtonsoft.Json.Serialization.JsonContainerContract collectionContract, Newtonsoft.Json.Serialization.JsonProperty containerProperty);
    // 0x0600051C  slot 65535  RVA 0x0353FF44
    private bool CalculatePropertyValues(Newtonsoft.Json.JsonWriter writer, object value, Newtonsoft.Json.Serialization.JsonContainerContract contract, Newtonsoft.Json.Serialization.JsonProperty member, Newtonsoft.Json.Serialization.JsonProperty property, Newtonsoft.Json.Serialization.JsonContract memberContract, object memberValue);
    // 0x0600051D  slot 65535  RVA 0x0353FE00
    private void WriteObjectStart(Newtonsoft.Json.JsonWriter writer, object value, Newtonsoft.Json.Serialization.JsonContract contract, Newtonsoft.Json.Serialization.JsonProperty member, Newtonsoft.Json.Serialization.JsonContainerContract collectionContract, Newtonsoft.Json.Serialization.JsonProperty containerProperty);
    // 0x0600051E  slot 65535  RVA 0x03540E34
    private bool HasCreatorParameter(Newtonsoft.Json.Serialization.JsonContainerContract contract, Newtonsoft.Json.Serialization.JsonProperty property);
    // 0x0600051F  slot 65535  RVA 0x03540F00
    private void WriteReferenceIdProperty(Newtonsoft.Json.JsonWriter writer, System.Type type, object value);
    // 0x06000520  slot 65535  RVA 0x0353C1F4
    private void WriteTypeProperty(Newtonsoft.Json.JsonWriter writer, System.Type type);
    // 0x06000521  slot 65535  RVA 0x0353F09C
    private bool HasFlag(Newtonsoft.Json.DefaultValueHandling value, Newtonsoft.Json.DefaultValueHandling flag);
    // 0x06000522  slot 65535  RVA 0x0353EFBC
    private bool HasFlag(Newtonsoft.Json.PreserveReferencesHandling value, Newtonsoft.Json.PreserveReferencesHandling flag);
    // 0x06000523  slot 65535  RVA 0x03541170
    private bool HasFlag(Newtonsoft.Json.TypeNameHandling value, Newtonsoft.Json.TypeNameHandling flag);
    // 0x06000524  slot 65535  RVA 0x0353C4A0
    private void SerializeConvertable(Newtonsoft.Json.JsonWriter writer, Newtonsoft.Json.JsonConverter converter, object value, Newtonsoft.Json.Serialization.JsonContract contract, Newtonsoft.Json.Serialization.JsonContainerContract collectionContract, Newtonsoft.Json.Serialization.JsonProperty containerProperty);
    // 0x06000525  slot 65535  RVA 0x0353D0CC
    private void SerializeList(Newtonsoft.Json.JsonWriter writer, System.Collections.IEnumerable values, Newtonsoft.Json.Serialization.JsonArrayContract contract, Newtonsoft.Json.Serialization.JsonProperty member, Newtonsoft.Json.Serialization.JsonContainerContract collectionContract, Newtonsoft.Json.Serialization.JsonProperty containerProperty);
    // 0x06000526  slot 65535  RVA 0x0353D7F0
    private void SerializeMultidimensionalArray(Newtonsoft.Json.JsonWriter writer, System.Array values, Newtonsoft.Json.Serialization.JsonArrayContract contract, Newtonsoft.Json.Serialization.JsonProperty member, Newtonsoft.Json.Serialization.JsonContainerContract collectionContract, Newtonsoft.Json.Serialization.JsonProperty containerProperty);
    // 0x06000527  slot 65535  RVA 0x03541438
    private void SerializeMultidimensionalArray(Newtonsoft.Json.JsonWriter writer, System.Array values, Newtonsoft.Json.Serialization.JsonArrayContract contract, Newtonsoft.Json.Serialization.JsonProperty member, int initialDepth, int[] indices);
    // 0x06000528  slot 65535  RVA 0x0354117C
    private bool WriteStartArray(Newtonsoft.Json.JsonWriter writer, object values, Newtonsoft.Json.Serialization.JsonArrayContract contract, Newtonsoft.Json.Serialization.JsonProperty member, Newtonsoft.Json.Serialization.JsonContainerContract containerContract, Newtonsoft.Json.Serialization.JsonProperty containerProperty);
    // 0x06000529  slot 65535  RVA 0x0353EAA4
    private void SerializeISerializable(Newtonsoft.Json.JsonWriter writer, System.Runtime.Serialization.ISerializable value, Newtonsoft.Json.Serialization.JsonISerializableContract contract, Newtonsoft.Json.Serialization.JsonProperty member, Newtonsoft.Json.Serialization.JsonContainerContract collectionContract, Newtonsoft.Json.Serialization.JsonProperty containerProperty);
    // 0x0600052A  slot 65535  RVA 0x0353E2EC
    private void SerializeDynamic(Newtonsoft.Json.JsonWriter writer, System.Dynamic.IDynamicMetaObjectProvider value, Newtonsoft.Json.Serialization.JsonDynamicContract contract, Newtonsoft.Json.Serialization.JsonProperty member, Newtonsoft.Json.Serialization.JsonContainerContract collectionContract, Newtonsoft.Json.Serialization.JsonProperty containerProperty);
    // 0x0600052B  slot 65535  RVA 0x035417F0
    private bool ShouldWriteDynamicProperty(object memberValue);
    // 0x0600052C  slot 65535  RVA 0x0353BFA8
    private bool ShouldWriteType(Newtonsoft.Json.TypeNameHandling typeNameHandlingFlag, Newtonsoft.Json.Serialization.JsonContract contract, Newtonsoft.Json.Serialization.JsonProperty member, Newtonsoft.Json.Serialization.JsonContainerContract containerContract, Newtonsoft.Json.Serialization.JsonProperty containerProperty);
    // 0x0600052D  slot 65535  RVA 0x0353DA70
    private void SerializeDictionary(Newtonsoft.Json.JsonWriter writer, System.Collections.IDictionary values, Newtonsoft.Json.Serialization.JsonDictionaryContract contract, Newtonsoft.Json.Serialization.JsonProperty member, Newtonsoft.Json.Serialization.JsonContainerContract collectionContract, Newtonsoft.Json.Serialization.JsonProperty containerProperty);
    // 0x0600052E  slot 65535  RVA 0x035403C0
    private string GetPropertyName(Newtonsoft.Json.JsonWriter writer, object name, Newtonsoft.Json.Serialization.JsonContract contract, bool escape);
    // 0x0600052F  slot 65535  RVA 0x0353BC68
    private void HandleError(Newtonsoft.Json.JsonWriter writer, int initialDepth);
    // 0x06000530  slot 65535  RVA 0x03540904
    private bool ShouldSerialize(Newtonsoft.Json.JsonWriter writer, Newtonsoft.Json.Serialization.JsonProperty property, object target);
    // 0x06000531  slot 65535  RVA 0x03540B9C
    private bool IsSpecified(Newtonsoft.Json.JsonWriter writer, Newtonsoft.Json.Serialization.JsonProperty property, object target);
  }
}

namespace Newtonsoft.Json.Serialization
{
  // token 0x020000C0
  internal class JsonSerializerProxy : Newtonsoft.Json.JsonSerializer
  {
    // 0x040002D1
    Newtonsoft.Json.Serialization.JsonSerializerInternalReader _serializerReader;
    // 0x040002D2
    Newtonsoft.Json.Serialization.JsonSerializerInternalWriter _serializerWriter;
    // 0x040002D3
    Newtonsoft.Json.JsonSerializer _serializer;
    // 0x06000532  slot 4  RVA 0x03E0D2DC
    public virtual void add_Error(System.EventHandler<Newtonsoft.Json.Serialization.ErrorEventArgs> value);
    // 0x06000533  slot 5  RVA 0x03E0D2FC
    public virtual void remove_Error(System.EventHandler<Newtonsoft.Json.Serialization.ErrorEventArgs> value);
    // 0x06000534  slot 6  RVA 0x03E0D31C
    public virtual void set_ReferenceResolver(Newtonsoft.Json.Serialization.IReferenceResolver value);
    // 0x06000535  slot 8  RVA 0x03E0D33C
    public virtual Newtonsoft.Json.Serialization.ITraceWriter get_TraceWriter();
    // 0x06000536  slot 9  RVA 0x03E0D35C
    public virtual void set_TraceWriter(Newtonsoft.Json.Serialization.ITraceWriter value);
    // 0x06000537  slot 10  RVA 0x03E0D37C
    public virtual void set_EqualityComparer(System.Collections.IEqualityComparer value);
    // 0x06000538  slot 23  RVA 0x03E0D39C
    public virtual Newtonsoft.Json.JsonConverterCollection get_Converters();
    // 0x06000539  slot 18  RVA 0x03E0D3C0
    public virtual void set_DefaultValueHandling(Newtonsoft.Json.DefaultValueHandling value);
    // 0x0600053A  slot 24  RVA 0x03E0D3E4
    public virtual Newtonsoft.Json.Serialization.IContractResolver get_ContractResolver();
    // 0x0600053B  slot 25  RVA 0x03E0D408
    public virtual void set_ContractResolver(Newtonsoft.Json.Serialization.IContractResolver value);
    // 0x0600053C  slot 15  RVA 0x03E0D42C
    public virtual void set_MissingMemberHandling(Newtonsoft.Json.MissingMemberHandling value);
    // 0x0600053D  slot 16  RVA 0x03E0D450
    public virtual Newtonsoft.Json.NullValueHandling get_NullValueHandling();
    // 0x0600053E  slot 17  RVA 0x03E0D474
    public virtual void set_NullValueHandling(Newtonsoft.Json.NullValueHandling value);
    // 0x0600053F  slot 19  RVA 0x03E0D498
    public virtual void set_ObjectCreationHandling(Newtonsoft.Json.ObjectCreationHandling value);
    // 0x06000540  slot 14  RVA 0x03E0D4BC
    public virtual void set_ReferenceLoopHandling(Newtonsoft.Json.ReferenceLoopHandling value);
    // 0x06000541  slot 13  RVA 0x03E0D4E0
    public virtual void set_PreserveReferencesHandling(Newtonsoft.Json.PreserveReferencesHandling value);
    // 0x06000542  slot 11  RVA 0x03E0D504
    public virtual void set_TypeNameHandling(Newtonsoft.Json.TypeNameHandling value);
    // 0x06000543  slot 21  RVA 0x03E0D524
    public virtual Newtonsoft.Json.MetadataPropertyHandling get_MetadataPropertyHandling();
    // 0x06000544  slot 22  RVA 0x03E0D548
    public virtual void set_MetadataPropertyHandling(Newtonsoft.Json.MetadataPropertyHandling value);
    // 0x06000545  slot 12  RVA 0x03E0D56C
    public virtual void set_TypeNameAssemblyFormatHandling(Newtonsoft.Json.TypeNameAssemblyFormatHandling value);
    // 0x06000546  slot 20  RVA 0x03E0D58C
    public virtual void set_ConstructorHandling(Newtonsoft.Json.ConstructorHandling value);
    // 0x06000547  slot 7  RVA 0x03E0D5B0
    public virtual void set_SerializationBinder(Newtonsoft.Json.Serialization.ISerializationBinder value);
    // 0x06000548  slot 26  RVA 0x03E0D5D0
    public virtual System.Runtime.Serialization.StreamingContext get_Context();
    // 0x06000549  slot 27  RVA 0x03E0D5F4
    public virtual void set_Context(System.Runtime.Serialization.StreamingContext value);
    // 0x0600054A  slot 28  RVA 0x03E0D618
    public virtual Newtonsoft.Json.Formatting get_Formatting();
    // 0x0600054B  slot 29  RVA 0x03E0D63C
    public virtual bool get_CheckAdditionalContent();
    // 0x0600054C  slot 30  RVA 0x03E0D660
    public virtual void set_CheckAdditionalContent(bool value);
    // 0x0600054D  slot 65535  RVA 0x03E0D688
    internal Newtonsoft.Json.Serialization.JsonSerializerInternalBase GetInternalSerializer();
    // 0x0600054E  slot 65535  RVA 0x03E0D6A0
    public void .ctor(Newtonsoft.Json.Serialization.JsonSerializerInternalReader serializerReader);
    // 0x0600054F  slot 65535  RVA 0x03E0D720
    public void .ctor(Newtonsoft.Json.Serialization.JsonSerializerInternalWriter serializerWriter);
    // 0x06000550  slot 32  RVA 0x03E0D7A0
    internal abstract object DeserializeInternal(Newtonsoft.Json.JsonReader reader, System.Type objectType);
    // 0x06000551  slot 31  RVA 0x03E0D7D4
    internal abstract void PopulateInternal(Newtonsoft.Json.JsonReader reader, object target);
    // 0x06000552  slot 33  RVA 0x03E0D804
    internal abstract void SerializeInternal(Newtonsoft.Json.JsonWriter jsonWriter, object value, System.Type rootType);
    // 0x170000DB
    public void ReferenceResolver { get; set; }
    // 0x170000DC
    public T TraceWriter { get; set; }
    // 0x170000DD
    public void EqualityComparer { get; set; }
    // 0x170000DE
    public T Converters { get; set; }
    // 0x170000DF
    public void DefaultValueHandling { get; set; }
    // 0x170000E0
    public T ContractResolver { get; set; }
    // 0x170000E1
    public void MissingMemberHandling { get; set; }
    // 0x170000E2
    public T NullValueHandling { get; set; }
    // 0x170000E3
    public void ObjectCreationHandling { get; set; }
    // 0x170000E4
    public void ReferenceLoopHandling { get; set; }
    // 0x170000E5
    public void PreserveReferencesHandling { get; set; }
    // 0x170000E6
    public void TypeNameHandling { get; set; }
    // 0x170000E7
    public FieldType MetadataPropertyHandling { get; set; }
    // 0x170000E8
    public void TypeNameAssemblyFormatHandling { get; set; }
    // 0x170000E9
    public void ConstructorHandling { get; set; }
    // 0x170000EA
    public void SerializationBinder { get; set; }
    // 0x170000EB
    public ReturnType Context { get; set; }
    // 0x170000EC
    public ReturnType Formatting { get; set; }
    // 0x170000ED
    public ReturnType CheckAdditionalContent { get; set; }
    // 0x14000002
    public event System.EventHandler<Newtonsoft.Json.Serialization.ErrorEventArgs> Error;
  }
}

namespace Newtonsoft.Json.Serialization
{
  // token 0x020000C1
  public class JsonStringContract : Newtonsoft.Json.Serialization.JsonPrimitiveContract
  {
    // 0x06000553  slot 65535  RVA 0x03E0DC98
    public void .ctor(System.Type underlyingType);
  }
}

  // token 0x020000C3
  private sealed class <>c__DisplayClass22_0
  {
    // 0x040002D8
    System.Type type;
    // 0x040002D9
    System.Func<object> defaultConstructor;
    // 0x06000568  slot 65535  RVA 0x04326108
    public void .ctor();
    // 0x06000569  slot 65535  RVA 0x04326110
    internal object <GetCreator>b__0(object[] parameters);
  }

  // token 0x020000C4
  private sealed class <>c
  {
    // 0x040002DA
    <>c <>9;
    // 0x040002DB
    System.Func<object, System.Type> <>9__22_1;
    // 0x0600056A  slot 65535  RVA 0x0432603C
    private static void .cctor();
    // 0x0600056B  slot 65535  RVA 0x0432609C
    public void .ctor();
    // 0x0600056C  slot 65535  RVA 0x043260A4
    internal System.Type <GetCreator>b__22_1(object param);
  }

namespace Newtonsoft.Json.Serialization
{
  // token 0x020000C2
  internal sealed interface JsonTypeReflector
  {
    // 0x040002D4
    System.Nullable<bool> _fullyTrusted;
    // 0x040002D5
    Newtonsoft.Json.Utilities.ThreadSafeStore<System.Type, System.Func<object[], object>> CreatorCache;
    // 0x040002D6
    Newtonsoft.Json.Utilities.ThreadSafeStore<System.Type, System.Type> AssociatedMetadataTypesCache;
    // 0x040002D7
    Newtonsoft.Json.Utilities.ReflectionObject _metadataTypeAttributeReflectionObject;
    // 0x06000554  slot 65535  no body
    public static T GetCachedAttribute(object attributeProvider);
    // 0x06000555  slot 65535  RVA 0x03E170E8
    public static bool CanTypeDescriptorConvertString(System.Type type, System.ComponentModel.TypeConverter typeConverter);
    // 0x06000556  slot 65535  RVA 0x03E172F0
    public static System.Runtime.Serialization.DataContractAttribute GetDataContractAttribute(System.Type type);
    // 0x06000557  slot 65535  RVA 0x03E173C8
    public static System.Runtime.Serialization.DataMemberAttribute GetDataMemberAttribute(System.Reflection.MemberInfo memberInfo);
    // 0x06000558  slot 65535  RVA 0x03E179F4
    public static Newtonsoft.Json.MemberSerialization GetObjectMemberSerialization(System.Type objectType, bool ignoreSerializableAttribute);
    // 0x06000559  slot 65535  RVA 0x03E17B70
    public static Newtonsoft.Json.JsonConverter GetJsonConverter(object attributeProvider);
    // 0x0600055A  slot 65535  RVA 0x03E17CAC
    public static Newtonsoft.Json.JsonConverter CreateJsonConverterInstance(System.Type converterType, object[] args);
    // 0x0600055B  slot 65535  RVA 0x03E17DB4
    public static Newtonsoft.Json.Serialization.NamingStrategy CreateNamingStrategyInstance(System.Type namingStrategyType, object[] args);
    // 0x0600055C  slot 65535  RVA 0x03E17EBC
    public static Newtonsoft.Json.Serialization.NamingStrategy GetContainerNamingStrategy(Newtonsoft.Json.JsonContainerAttribute containerAttribute);
    // 0x0600055D  slot 65535  RVA 0x03E17F90
    private static System.Func<object[], object> GetCreator(System.Type type);
    // 0x0600055E  slot 65535  RVA 0x03E182B4
    private static System.Type GetAssociatedMetadataType(System.Type type);
    // 0x0600055F  slot 65535  RVA 0x03E18340
    private static System.Type GetAssociateMetadataTypeFromAttribute(System.Type type);
    // 0x06000560  slot 65535  no body
    private static T GetAttribute(System.Type type);
    // 0x06000561  slot 65535  no body
    private static T GetAttribute(System.Reflection.MemberInfo memberInfo);
    // 0x06000562  slot 65535  RVA 0x03E18C10
    public static bool IsNonSerializable(object provider);
    // 0x06000563  slot 65535  RVA 0x03E17AE8
    public static bool IsSerializable(object provider);
    // 0x06000564  slot 65535  no body
    public static T GetAttribute(object provider);
    // 0x06000565  slot 65535  RVA 0x03E18C98
    public static bool get_FullyTrusted();
    // 0x06000566  slot 65535  RVA 0x03E18218
    public static Newtonsoft.Json.Utilities.ReflectionDelegateFactory get_ReflectionDelegateFactory();
    // 0x06000567  slot 65535  RVA 0x03E18DC8
    private static void .cctor();
    // 0x170000EE
    public FieldType FullyTrusted { get; set; }
    // 0x170000EF
    public FieldType ReflectionDelegateFactory { get; set; }
  }
}

namespace Newtonsoft.Json.Serialization
{
  // token 0x020000C5
  public interface NamingStrategy
  {
    // 0x040002DC
    bool <ProcessDictionaryKeys>k__BackingField;
    // 0x040002DD
    bool <ProcessExtensionDataNames>k__BackingField;
    // 0x040002DE
    bool <OverrideSpecifiedNames>k__BackingField;
    // 0x0600056D  slot 65535  RVA 0x03E1F4BC
    public bool get_ProcessDictionaryKeys();
    // 0x0600056E  slot 65535  RVA 0x03E1F4C4
    public bool get_ProcessExtensionDataNames();
    // 0x0600056F  slot 65535  RVA 0x03E1F4CC
    public bool get_OverrideSpecifiedNames();
    // 0x06000570  slot 4  RVA 0x03E1F4D4
    public virtual string GetPropertyName(string name, bool hasSpecifiedName);
    // 0x06000571  slot 5  RVA 0x03E1F4F4
    public virtual string GetExtensionDataName(string name);
    // 0x06000572  slot 6  RVA 0x03E1F510
    public virtual string GetDictionaryKey(string key);
    // 0x06000573  slot 7  no body
    protected virtual string ResolvePropertyName(string name);
    // 0x06000574  slot 2  RVA 0x03E1F52C
    public virtual int GetHashCode();
    // 0x06000575  slot 0  RVA 0x03E1F5DC
    public virtual bool Equals(object obj);
    // 0x06000576  slot 65535  RVA 0x03E1F668
    protected bool Equals(Newtonsoft.Json.Serialization.NamingStrategy other);
    // 0x06000577  slot 65535  RVA 0x03E1F770
    protected void .ctor();
    // 0x170000F0
    public T ProcessDictionaryKeys { get; set; }
    // 0x170000F1
    public T ProcessExtensionDataNames { get; set; }
    // 0x170000F2
    public T OverrideSpecifiedNames { get; set; }
  }
}

namespace Newtonsoft.Json.Serialization
{
  // token 0x020000C6
  public sealed class ObjectConstructor`1 : System.MulticastDelegate
  {
    // 0x06000578  slot 65535  no body
    public void .ctor(object object, System.IntPtr method);
    // 0x06000579  slot 13  no body
    public virtual object Invoke(object[] args);
    // 0x0600057A  slot 14  no body
    public virtual System.IAsyncResult BeginInvoke(object[] args, System.AsyncCallback callback, object object);
    // 0x0600057B  slot 15  no body
    public virtual object EndInvoke(System.IAsyncResult result);
  }
}

namespace Newtonsoft.Json.Serialization
{
  // token 0x020000C7
  public sealed class OnErrorAttribute : System.Attribute
  {
  }
}

namespace Newtonsoft.Json.Serialization
{
  // token 0x020000C8
  public class ReflectionAttributeProvider
  {
    // 0x040002DF
    object _attributeProvider;
    // 0x0600057C  slot 65535  RVA 0x03E1FD68
    public void .ctor(object attributeProvider);
  }
}

namespace Newtonsoft.Json.Serialization
{
  // token 0x020000C9
  public class ReflectionValueProvider
  {
    // 0x040002E0
    System.Reflection.MemberInfo _memberInfo;
    // 0x0600057D  slot 65535  RVA 0x04311798
    public void .ctor(System.Reflection.MemberInfo memberInfo);
    // 0x0600057E  slot 4  RVA 0x04311854
    public virtual sealed void SetValue(object target, object value);
    // 0x0600057F  slot 5  RVA 0x04311B08
    public virtual sealed object GetValue(object target);
  }
}

namespace Newtonsoft.Json.Serialization
{
  // token 0x020000CA
  internal class TraceJsonReader : Newtonsoft.Json.JsonReader
  {
    // 0x040002E1
    Newtonsoft.Json.JsonReader _innerReader;
    // 0x040002E2
    Newtonsoft.Json.JsonTextWriter _textWriter;
    // 0x040002E3
    System.IO.StringWriter _sw;
    // 0x06000580  slot 65535  RVA 0x04314158
    public void .ctor(Newtonsoft.Json.JsonReader innerReader);
    // 0x06000581  slot 65535  RVA 0x043142A4
    public string GetDeserializedJsonMessage();
    // 0x06000582  slot 10  RVA 0x043142C4
    public virtual bool Read();
    // 0x06000583  slot 11  RVA 0x04314340
    public virtual System.Nullable<int> ReadAsInt32();
    // 0x06000584  slot 12  RVA 0x04314384
    public virtual string ReadAsString();
    // 0x06000585  slot 13  RVA 0x043143C8
    public virtual byte[] ReadAsBytes();
    // 0x06000586  slot 16  RVA 0x04314410
    public virtual System.Nullable<System.Decimal> ReadAsDecimal();
    // 0x06000587  slot 14  RVA 0x04314470
    public virtual System.Nullable<double> ReadAsDouble();
    // 0x06000588  slot 15  RVA 0x043144C8
    public virtual System.Nullable<bool> ReadAsBoolean();
    // 0x06000589  slot 17  RVA 0x04314510
    public virtual System.Nullable<System.DateTime> ReadAsDateTime();
    // 0x0600058A  slot 18  RVA 0x04314568
    public virtual System.Nullable<System.DateTimeOffset> ReadAsDateTimeOffset();
    // 0x0600058B  slot 65535  RVA 0x04314308
    public void WriteCurrentToken();
    // 0x0600058C  slot 8  RVA 0x043145C8
    public virtual int get_Depth();
    // 0x0600058D  slot 9  RVA 0x043145E8
    public virtual string get_Path();
    // 0x0600058E  slot 5  RVA 0x04314608
    public virtual Newtonsoft.Json.JsonToken get_TokenType();
    // 0x0600058F  slot 6  RVA 0x04314628
    public virtual object get_Value();
    // 0x06000590  slot 7  RVA 0x04314648
    public virtual System.Type get_ValueType();
    // 0x06000591  slot 20  RVA 0x04314668
    public virtual void Close();
    // 0x06000592  slot 21  RVA 0x0431468C
    private virtual sealed bool Newtonsoft.Json.IJsonLineInfo.HasLineInfo();
    // 0x06000593  slot 22  RVA 0x0431474C
    private virtual sealed int Newtonsoft.Json.IJsonLineInfo.get_LineNumber();
    // 0x06000594  slot 23  RVA 0x04314810
    private virtual sealed int Newtonsoft.Json.IJsonLineInfo.get_LinePosition();
    // 0x170000F3
    public TProcessor Depth { get; set; }
    // 0x170000F4
    public ArrayType Path { get; set; }
    // 0x170000F5
    public FieldType TokenType { get; set; }
    // 0x170000F6
    public ReturnType Value { get; set; }
    // 0x170000F7
    public ReturnType ValueType { get; set; }
    // 0x170000F8
    public FieldType Newtonsoft.Json.IJsonLineInfo.LineNumber { get; set; }
    // 0x170000F9
    public FieldType Newtonsoft.Json.IJsonLineInfo.LinePosition { get; set; }
  }
}

namespace Newtonsoft.Json.Serialization
{
  // token 0x020000CB
  internal class TraceJsonWriter : Newtonsoft.Json.JsonWriter
  {
    // 0x040002E4
    Newtonsoft.Json.JsonWriter _innerWriter;
    // 0x040002E5
    Newtonsoft.Json.JsonTextWriter _textWriter;
    // 0x040002E6
    System.IO.StringWriter _sw;
    // 0x06000595  slot 65535  RVA 0x043148D4
    public void .ctor(Newtonsoft.Json.JsonWriter innerWriter);
    // 0x06000596  slot 65535  RVA 0x04314AB4
    public string GetSerializedJsonMessage();
    // 0x06000597  slot 38  RVA 0x04314AD4
    public virtual void WriteValue(System.Decimal value);
    // 0x06000598  slot 55  RVA 0x04314B4C
    public virtual void WriteValue(System.Nullable<System.Decimal> value);
    // 0x06000599  slot 32  RVA 0x04314C4C
    public virtual void WriteValue(bool value);
    // 0x0600059A  slot 49  RVA 0x04314CB4
    public virtual void WriteValue(System.Nullable<bool> value);
    // 0x0600059B  slot 36  RVA 0x04314D78
    public virtual void WriteValue(byte value);
    // 0x0600059C  slot 53  RVA 0x04314DDC
    public virtual void WriteValue(System.Nullable<byte> value);
    // 0x0600059D  slot 35  RVA 0x04314E98
    public virtual void WriteValue(char value);
    // 0x0600059E  slot 52  RVA 0x04314EFC
    public virtual void WriteValue(System.Nullable<char> value);
    // 0x0600059F  slot 60  RVA 0x04314FB8
    public virtual void WriteValue(byte[] value);
    // 0x060005A0  slot 39  RVA 0x04315030
    public virtual void WriteValue(System.DateTime value);
    // 0x060005A1  slot 56  RVA 0x04315094
    public virtual void WriteValue(System.Nullable<System.DateTime> value);
    // 0x060005A2  slot 40  RVA 0x04315158
    public virtual void WriteValue(System.DateTimeOffset value);
    // 0x060005A3  slot 57  RVA 0x043151D0
    public virtual void WriteValue(System.Nullable<System.DateTimeOffset> value);
    // 0x060005A4  slot 31  RVA 0x043152D0
    public virtual void WriteValue(double value);
    // 0x060005A5  slot 48  RVA 0x0431533C
    public virtual void WriteValue(System.Nullable<double> value);
    // 0x060005A6  slot 22  RVA 0x04315404
    public virtual void WriteUndefined();
    // 0x060005A7  slot 21  RVA 0x0431545C
    public virtual void WriteNull();
    // 0x060005A8  slot 30  RVA 0x043154B4
    public virtual void WriteValue(float value);
    // 0x060005A9  slot 47  RVA 0x04315520
    public virtual void WriteValue(System.Nullable<float> value);
    // 0x060005AA  slot 41  RVA 0x043155DC
    public virtual void WriteValue(System.Guid value);
    // 0x060005AB  slot 58  RVA 0x04315654
    public virtual void WriteValue(System.Nullable<System.Guid> value);
    // 0x060005AC  slot 26  RVA 0x04315754
    public virtual void WriteValue(int value);
    // 0x060005AD  slot 43  RVA 0x043157B8
    public virtual void WriteValue(System.Nullable<int> value);
    // 0x060005AE  slot 28  RVA 0x04315870
    public virtual void WriteValue(long value);
    // 0x060005AF  slot 45  RVA 0x043158D4
    public virtual void WriteValue(System.Nullable<long> value);
    // 0x060005B0  slot 62  RVA 0x04315998
    public virtual void WriteValue(object value);
    // 0x060005B1  slot 37  RVA 0x04315A74
    public virtual void WriteValue(sbyte value);
    // 0x060005B2  slot 54  RVA 0x04315AD8
    public virtual void WriteValue(System.Nullable<sbyte> value);
    // 0x060005B3  slot 33  RVA 0x04315B94
    public virtual void WriteValue(short value);
    // 0x060005B4  slot 50  RVA 0x04315BF8
    public virtual void WriteValue(System.Nullable<short> value);
    // 0x060005B5  slot 25  RVA 0x04315CB4
    public virtual void WriteValue(string value);
    // 0x060005B6  slot 42  RVA 0x04315D18
    public virtual void WriteValue(System.TimeSpan value);
    // 0x060005B7  slot 59  RVA 0x04315D7C
    public virtual void WriteValue(System.Nullable<System.TimeSpan> value);
    // 0x060005B8  slot 27  RVA 0x04315E40
    public virtual void WriteValue(uint value);
    // 0x060005B9  slot 44  RVA 0x04315EA4
    public virtual void WriteValue(System.Nullable<uint> value);
    // 0x060005BA  slot 29  RVA 0x04315F5C
    public virtual void WriteValue(ulong value);
    // 0x060005BB  slot 46  RVA 0x04315FC0
    public virtual void WriteValue(System.Nullable<ulong> value);
    // 0x060005BC  slot 61  RVA 0x04316084
    public virtual void WriteValue(System.Uri value);
    // 0x060005BD  slot 34  RVA 0x04316160
    public virtual void WriteValue(ushort value);
    // 0x060005BE  slot 51  RVA 0x043161C4
    public virtual void WriteValue(System.Nullable<ushort> value);
    // 0x060005BF  slot 63  RVA 0x04316280
    public virtual void WriteComment(string text);
    // 0x060005C0  slot 9  RVA 0x043162E4
    public virtual void WriteStartArray();
    // 0x060005C1  slot 10  RVA 0x04316334
    public virtual void WriteEndArray();
    // 0x060005C2  slot 11  RVA 0x04316384
    public virtual void WriteStartConstructor(string name);
    // 0x060005C3  slot 12  RVA 0x043163E0
    public virtual void WriteEndConstructor();
    // 0x060005C4  slot 13  RVA 0x04316430
    public virtual void WritePropertyName(string name);
    // 0x060005C5  slot 14  RVA 0x04316494
    public virtual void WritePropertyName(string name, bool escape);
    // 0x060005C6  slot 7  RVA 0x0431650C
    public virtual void WriteStartObject();
    // 0x060005C7  slot 8  RVA 0x0431655C
    public virtual void WriteEndObject();
    // 0x060005C8  slot 24  RVA 0x043165AC
    public virtual void WriteRawValue(string json);
    // 0x060005C9  slot 23  RVA 0x04316610
    public virtual void WriteRaw(string json);
    // 0x060005CA  slot 6  RVA 0x04316674
    public virtual void Close();
  }
}

namespace Newtonsoft.Json.Linq
{
  // token 0x020000CC
  public sealed enum CommentHandling
  {
    // 0x040002E7
    int value__;
    // 0x040002E8
    Newtonsoft.Json.Linq.CommentHandling Ignore;
    // 0x040002E9
    Newtonsoft.Json.Linq.CommentHandling Load;
  }
}

namespace Newtonsoft.Json.Linq
{
  // token 0x020000CD
  public sealed enum DuplicatePropertyNameHandling
  {
    // 0x040002EA
    int value__;
    // 0x040002EB
    Newtonsoft.Json.Linq.DuplicatePropertyNameHandling Replace;
    // 0x040002EC
    Newtonsoft.Json.Linq.DuplicatePropertyNameHandling Ignore;
    // 0x040002ED
    Newtonsoft.Json.Linq.DuplicatePropertyNameHandling Error;
  }
}

namespace Newtonsoft.Json.Linq
{
  // token 0x020000CE
  public class JArray : Newtonsoft.Json.Linq.JContainer
  {
    // 0x040002EE
    System.Collections.Generic.List<Newtonsoft.Json.Linq.JToken> _values;
    // 0x060005CB  slot 46  RVA 0x032E4214
    protected virtual System.Collections.Generic.IList<Newtonsoft.Json.Linq.JToken> get_ChildrenTokens();
    // 0x060005CC  slot 12  RVA 0x032E421C
    public virtual Newtonsoft.Json.Linq.JTokenType get_Type();
    // 0x060005CD  slot 65535  RVA 0x032E4224
    public void .ctor();
    // 0x060005CE  slot 65535  RVA 0x032E42FC
    public void .ctor(Newtonsoft.Json.Linq.JArray other);
    // 0x060005CF  slot 65535  RVA 0x032E4670
    public void .ctor(object content);
    // 0x060005D0  slot 11  RVA 0x032E4708
    internal abstract Newtonsoft.Json.Linq.JToken CloneToken();
    // 0x060005D1  slot 65535  RVA 0x032E4764
    public static Newtonsoft.Json.Linq.JArray Load(Newtonsoft.Json.JsonReader reader, Newtonsoft.Json.Linq.JsonLoadSettings settings);
    // 0x060005D2  slot 17  RVA 0x032E4C9C
    public virtual void WriteTo(Newtonsoft.Json.JsonWriter writer, Newtonsoft.Json.JsonConverter[] converters);
    // 0x060005D3  slot 19  RVA 0x032E4D7C
    public virtual sealed Newtonsoft.Json.Linq.JToken get_Item(int index);
    // 0x060005D4  slot 20  RVA 0x032E4D8C
    public virtual sealed void set_Item(int index, Newtonsoft.Json.Linq.JToken value);
    // 0x060005D5  slot 49  RVA 0x032E4D9C
    internal abstract int IndexOfItem(Newtonsoft.Json.Linq.JToken item);
    // 0x060005D6  slot 21  RVA 0x032E4E10
    public virtual sealed int IndexOf(Newtonsoft.Json.Linq.JToken item);
    // 0x060005D7  slot 22  RVA 0x032E4E20
    public virtual sealed void Insert(int index, Newtonsoft.Json.Linq.JToken item);
    // 0x060005D8  slot 23  RVA 0x032E4E34
    public virtual sealed void RemoveAt(int index);
    // 0x060005D9  slot 4  RVA 0x032E4E44
    public virtual sealed System.Collections.Generic.IEnumerator<Newtonsoft.Json.Linq.JToken> GetEnumerator();
    // 0x060005DA  slot 26  RVA 0x032E4EB8
    public virtual sealed void Add(Newtonsoft.Json.Linq.JToken item);
    // 0x060005DB  slot 27  RVA 0x032E4EC8
    public virtual sealed void Clear();
    // 0x060005DC  slot 28  RVA 0x032E4ED8
    public virtual sealed bool Contains(Newtonsoft.Json.Linq.JToken item);
    // 0x060005DD  slot 29  RVA 0x032E4EE8
    public virtual sealed void CopyTo(Newtonsoft.Json.Linq.JToken[] array, int arrayIndex);
    // 0x060005DE  slot 25  RVA 0x032E4EF8
    public virtual sealed bool get_IsReadOnly();
    // 0x060005DF  slot 30  RVA 0x032E4F00
    public virtual sealed bool Remove(Newtonsoft.Json.Linq.JToken item);
    // 0x170000FA
    public T ChildrenTokens { get; set; }
    // 0x170000FB
    public T Type { get; set; }
    // 0x170000FC
    public T Item { get; set; }
    // 0x170000FD
    public FieldType IsReadOnly { get; set; }
  }
}

namespace Newtonsoft.Json.Linq
{
  // token 0x020000CF
  public class JConstructor : Newtonsoft.Json.Linq.JContainer
  {
    // 0x040002EF
    string _name;
    // 0x040002F0
    System.Collections.Generic.List<Newtonsoft.Json.Linq.JToken> _values;
    // 0x060005E0  slot 46  RVA 0x032E4F10
    protected virtual System.Collections.Generic.IList<Newtonsoft.Json.Linq.JToken> get_ChildrenTokens();
    // 0x060005E1  slot 49  RVA 0x032E4F18
    internal abstract int IndexOfItem(Newtonsoft.Json.Linq.JToken item);
    // 0x060005E2  slot 65535  RVA 0x032E4F8C
    public string get_Name();
    // 0x060005E3  slot 12  RVA 0x032E4F94
    public virtual Newtonsoft.Json.Linq.JTokenType get_Type();
    // 0x060005E4  slot 65535  RVA 0x032E4F9C
    public void .ctor(Newtonsoft.Json.Linq.JConstructor other);
    // 0x060005E5  slot 65535  RVA 0x032E5034
    public void .ctor(string name);
    // 0x060005E6  slot 11  RVA 0x032E5158
    internal abstract Newtonsoft.Json.Linq.JToken CloneToken();
    // 0x060005E7  slot 17  RVA 0x032E51B4
    public virtual void WriteTo(Newtonsoft.Json.JsonWriter writer, Newtonsoft.Json.JsonConverter[] converters);
    // 0x060005E8  slot 65535  RVA 0x032E52A4
    public static Newtonsoft.Json.Linq.JConstructor Load(Newtonsoft.Json.JsonReader reader, Newtonsoft.Json.Linq.JsonLoadSettings settings);
    // 0x170000FE
    public T ChildrenTokens { get; set; }
    // 0x170000FF
    public T Name { get; set; }
    // 0x17000100
    public T Type { get; set; }
  }
}

namespace Newtonsoft.Json.Linq
{
  // token 0x020000D0
  public interface JContainer : Newtonsoft.Json.Linq.JToken
  {
    // 0x040002F1
    System.ComponentModel.ListChangedEventHandler _listChanged;
    // 0x040002F2
    System.Collections.Specialized.NotifyCollectionChangedEventHandler _collectionChanged;
    // 0x040002F3
    object _syncRoot;
    // 0x040002F4
    bool _busy;
    // 0x060005E9  slot 46  no body
    protected virtual System.Collections.Generic.IList<Newtonsoft.Json.Linq.JToken> get_ChildrenTokens();
    // 0x060005EA  slot 65535  RVA 0x032E4298
    internal void .ctor();
    // 0x060005EB  slot 65535  RVA 0x032E4380
    internal void .ctor(Newtonsoft.Json.Linq.JContainer other);
    // 0x060005EC  slot 65535  RVA 0x032E5824
    internal void CheckReentrancy();
    // 0x060005ED  slot 47  RVA 0x032E58F0
    protected virtual void OnListChanged(System.ComponentModel.ListChangedEventArgs e);
    // 0x060005EE  slot 48  RVA 0x032E595C
    protected virtual void OnCollectionChanged(System.Collections.Specialized.NotifyCollectionChangedEventArgs e);
    // 0x060005EF  slot 13  RVA 0x032E59C8
    public virtual bool get_HasValues();
    // 0x060005F0  slot 14  RVA 0x032E5A94
    public virtual Newtonsoft.Json.Linq.JToken get_First();
    // 0x060005F1  slot 15  RVA 0x032E5BE4
    public virtual Newtonsoft.Json.Linq.JToken get_Last();
    // 0x060005F2  slot 16  RVA 0x032E5D34
    public virtual Newtonsoft.Json.Linq.JEnumerable<Newtonsoft.Json.Linq.JToken> Children();
    // 0x060005F3  slot 65535  RVA 0x032E5DAC
    internal bool IsMultiContent(object content);
    // 0x060005F4  slot 65535  RVA 0x032E5E94
    internal Newtonsoft.Json.Linq.JToken EnsureParentToken(Newtonsoft.Json.Linq.JToken item, bool skipParentCheck);
    // 0x060005F5  slot 49  no body
    internal abstract int IndexOfItem(Newtonsoft.Json.Linq.JToken item);
    // 0x060005F6  slot 50  RVA 0x032E5F9C
    internal abstract void InsertItem(int index, Newtonsoft.Json.Linq.JToken item, bool skipParentCheck);
    // 0x060005F7  slot 51  RVA 0x032E63C8
    internal abstract void RemoveItemAt(int index);
    // 0x060005F8  slot 52  RVA 0x032E6858
    internal abstract bool RemoveItem(Newtonsoft.Json.Linq.JToken item);
    // 0x060005F9  slot 53  RVA 0x032E68B0
    internal abstract Newtonsoft.Json.Linq.JToken GetItem(int index);
    // 0x060005FA  slot 54  RVA 0x032E6980
    internal abstract void SetItem(int index, Newtonsoft.Json.Linq.JToken item);
    // 0x060005FB  slot 55  RVA 0x032E6F2C
    internal abstract void ClearItems();
    // 0x060005FC  slot 56  RVA 0x032E7314
    internal abstract void ReplaceItem(Newtonsoft.Json.Linq.JToken existing, Newtonsoft.Json.Linq.JToken replacement);
    // 0x060005FD  slot 57  RVA 0x032E737C
    internal abstract bool ContainsItem(Newtonsoft.Json.Linq.JToken item);
    // 0x060005FE  slot 58  RVA 0x032E73A4
    internal abstract void CopyItemsTo(System.Array array, int arrayIndex);
    // 0x060005FF  slot 65535  RVA 0x032E6E64
    internal static bool IsTokenUnchanged(Newtonsoft.Json.Linq.JToken currentValue, Newtonsoft.Json.Linq.JToken newValue);
    // 0x06000600  slot 59  RVA 0x032E7874
    internal abstract void ValidateToken(Newtonsoft.Json.Linq.JToken o, Newtonsoft.Json.Linq.JToken existing);
    // 0x06000601  slot 60  RVA 0x032E79BC
    public virtual void Add(object content);
    // 0x06000602  slot 65535  RVA 0x032E7A9C
    internal void AddAndSkipParentCheck(Newtonsoft.Json.Linq.JToken token);
    // 0x06000603  slot 65535  RVA 0x032E54D0
    internal void AddInternal(int index, object content, bool skipParentCheck);
    // 0x06000604  slot 65535  RVA 0x032E7B7C
    internal static Newtonsoft.Json.Linq.JToken CreateFromContent(object content);
    // 0x06000605  slot 65535  RVA 0x032E7C68
    public void RemoveAll();
    // 0x06000606  slot 65535  RVA 0x032E4AEC
    internal void ReadTokenFrom(Newtonsoft.Json.JsonReader reader, Newtonsoft.Json.Linq.JsonLoadSettings options);
    // 0x06000607  slot 65535  RVA 0x032E7C78
    internal void ReadContentFrom(Newtonsoft.Json.JsonReader r, Newtonsoft.Json.Linq.JsonLoadSettings settings);
    // 0x06000608  slot 65535  RVA 0x032E81D8
    private static Newtonsoft.Json.Linq.JProperty ReadProperty(Newtonsoft.Json.JsonReader r, Newtonsoft.Json.Linq.JsonLoadSettings settings, Newtonsoft.Json.IJsonLineInfo lineInfo, Newtonsoft.Json.Linq.JContainer parent);
    // 0x06000609  slot 21  RVA 0x032E86B0
    private virtual sealed int System.Collections.Generic.IList<Newtonsoft.Json.Linq.JToken>.IndexOf(Newtonsoft.Json.Linq.JToken item);
    // 0x0600060A  slot 22  RVA 0x032E86C0
    private virtual sealed void System.Collections.Generic.IList<Newtonsoft.Json.Linq.JToken>.Insert(int index, Newtonsoft.Json.Linq.JToken item);
    // 0x0600060B  slot 23  RVA 0x032E86D4
    private virtual sealed void System.Collections.Generic.IList<Newtonsoft.Json.Linq.JToken>.RemoveAt(int index);
    // 0x0600060C  slot 19  RVA 0x032E86E4
    private virtual sealed Newtonsoft.Json.Linq.JToken System.Collections.Generic.IList<Newtonsoft.Json.Linq.JToken>.get_Item(int index);
    // 0x0600060D  slot 20  RVA 0x032E86F4
    private virtual sealed void System.Collections.Generic.IList<Newtonsoft.Json.Linq.JToken>.set_Item(int index, Newtonsoft.Json.Linq.JToken value);
    // 0x0600060E  slot 26  RVA 0x032E8704
    private virtual sealed void System.Collections.Generic.ICollection<Newtonsoft.Json.Linq.JToken>.Add(Newtonsoft.Json.Linq.JToken item);
    // 0x0600060F  slot 27  RVA 0x032E8714
    private virtual sealed void System.Collections.Generic.ICollection<Newtonsoft.Json.Linq.JToken>.Clear();
    // 0x06000610  slot 28  RVA 0x032E8724
    private virtual sealed bool System.Collections.Generic.ICollection<Newtonsoft.Json.Linq.JToken>.Contains(Newtonsoft.Json.Linq.JToken item);
    // 0x06000611  slot 29  RVA 0x032E8734
    private virtual sealed void System.Collections.Generic.ICollection<Newtonsoft.Json.Linq.JToken>.CopyTo(Newtonsoft.Json.Linq.JToken[] array, int arrayIndex);
    // 0x06000612  slot 25  RVA 0x032E8744
    private virtual sealed bool System.Collections.Generic.ICollection<Newtonsoft.Json.Linq.JToken>.get_IsReadOnly();
    // 0x06000613  slot 30  RVA 0x032E874C
    private virtual sealed bool System.Collections.Generic.ICollection<Newtonsoft.Json.Linq.JToken>.Remove(Newtonsoft.Json.Linq.JToken item);
    // 0x06000614  slot 65535  RVA 0x032E875C
    private Newtonsoft.Json.Linq.JToken EnsureValue(object value);
    // 0x06000615  slot 33  RVA 0x032E881C
    private virtual sealed int System.Collections.IList.Add(object value);
    // 0x06000616  slot 35  RVA 0x032E8860
    private virtual sealed void System.Collections.IList.Clear();
    // 0x06000617  slot 34  RVA 0x032E8870
    private virtual sealed bool System.Collections.IList.Contains(object value);
    // 0x06000618  slot 38  RVA 0x032E88A4
    private virtual sealed int System.Collections.IList.IndexOf(object value);
    // 0x06000619  slot 39  RVA 0x032E88D8
    private virtual sealed void System.Collections.IList.Insert(int index, object value);
    // 0x0600061A  slot 37  RVA 0x032E891C
    private virtual sealed bool System.Collections.IList.get_IsFixedSize();
    // 0x0600061B  slot 36  RVA 0x032E8924
    private virtual sealed bool System.Collections.IList.get_IsReadOnly();
    // 0x0600061C  slot 40  RVA 0x032E892C
    private virtual sealed void System.Collections.IList.Remove(object value);
    // 0x0600061D  slot 41  RVA 0x032E8960
    private virtual sealed void System.Collections.IList.RemoveAt(int index);
    // 0x0600061E  slot 31  RVA 0x032E8970
    private virtual sealed object System.Collections.IList.get_Item(int index);
    // 0x0600061F  slot 32  RVA 0x032E8980
    private virtual sealed void System.Collections.IList.set_Item(int index, object value);
    // 0x06000620  slot 42  RVA 0x032E89C0
    private virtual sealed void System.Collections.ICollection.CopyTo(System.Array array, int index);
    // 0x06000621  slot 43  RVA 0x032E77B4
    public virtual sealed int get_Count();
    // 0x06000622  slot 45  RVA 0x032E89D0
    private virtual sealed bool System.Collections.ICollection.get_IsSynchronized();
    // 0x06000623  slot 44  RVA 0x032E89D8
    private virtual sealed object System.Collections.ICollection.get_SyncRoot();
    // 0x17000101
    public T ChildrenTokens { get; set; }
    // 0x17000102
    public T HasValues { get; set; }
    // 0x17000103
    public T First { get; set; }
    // 0x17000104
    public T Last { get; set; }
    // 0x17000105
    public T System.Collections.Generic.IList<Newtonsoft.Json.Linq.JToken>.Item { get; set; }
    // 0x17000106
    public T System.Collections.Generic.ICollection<Newtonsoft.Json.Linq.JToken>.IsReadOnly { get; set; }
    // 0x17000107
    public T System.Collections.IList.IsFixedSize { get; set; }
    // 0x17000108
    public T System.Collections.IList.IsReadOnly { get; set; }
    // 0x17000109
    public T System.Collections.IList.Item { get; set; }
    // 0x1700010A
    public T Count { get; set; }
    // 0x1700010B
    public T System.Collections.ICollection.IsSynchronized { get; set; }
    // 0x1700010C
    public T System.Collections.ICollection.SyncRoot { get; set; }
  }
}

namespace Newtonsoft.Json.Linq
{
  // token 0x020000D1
  public sealed struct JEnumerable`1
  {
    // 0x040002F5
    Newtonsoft.Json.Linq.JEnumerable<T> Empty;
    // 0x040002F6
    System.Collections.Generic.IEnumerable<T> _enumerable;
    // 0x06000624  slot 65535  no body
    public void .ctor(System.Collections.Generic.IEnumerable<T> enumerable);
    // 0x06000625  slot 4  no body
    public virtual sealed System.Collections.Generic.IEnumerator<T> GetEnumerator();
    // 0x06000626  slot 5  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x06000627  slot 6  no body
    public virtual sealed bool Equals(Newtonsoft.Json.Linq.JEnumerable<T> other);
    // 0x06000628  slot 0  no body
    public virtual bool Equals(object obj);
    // 0x06000629  slot 2  no body
    public virtual int GetHashCode();
    // 0x0600062A  slot 65535  no body
    private static void .cctor();
  }
}

  // token 0x020000D4
  private sealed class <>c
  {
    // 0x040002FA
    <>c <>9;
    // 0x040002FB
    System.Func<Newtonsoft.Json.Linq.JProperty, string> <>9__2_0;
    // 0x06000652  slot 65535  RVA 0x04326E40
    private static void .cctor();
    // 0x06000653  slot 65535  RVA 0x04326EA0
    public void .ctor();
    // 0x06000654  slot 65535  RVA 0x04326EA8
    internal string <GetDynamicMemberNames>b__2_0(Newtonsoft.Json.Linq.JProperty p);
  }

  // token 0x020000D3
  private class JObjectDynamicProxy : Newtonsoft.Json.Utilities.DynamicProxy<Newtonsoft.Json.Linq.JObject>
  {
    // 0x06000650  slot 4  RVA 0x0432589C
    public virtual System.Collections.Generic.IEnumerable<string> GetDynamicMemberNames(Newtonsoft.Json.Linq.JObject instance);
    // 0x06000651  slot 65535  RVA 0x043259D4
    public void .ctor();
  }

  // token 0x020000D5
  private sealed class <GetEnumerator>d__63
  {
    // 0x040002FC
    int <>1__state;
    // 0x040002FD
    System.Collections.Generic.KeyValuePair<string, Newtonsoft.Json.Linq.JToken> <>2__current;
    // 0x040002FE
    Newtonsoft.Json.Linq.JObject <>4__this;
    // 0x040002FF
    System.Collections.Generic.IEnumerator<Newtonsoft.Json.Linq.JToken> <>7__wrap1;
    // 0x06000655  slot 65535  RVA 0x04325424
    public void .ctor(int <>1__state);
    // 0x06000656  slot 5  RVA 0x04325450
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000657  slot 6  RVA 0x04325528
    private virtual sealed bool MoveNext();
    // 0x06000658  slot 65535  RVA 0x0432546C
    private void <>m__Finally1();
    // 0x06000659  slot 4  RVA 0x043257F0
    private virtual sealed System.Collections.Generic.KeyValuePair<string, Newtonsoft.Json.Linq.JToken> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,Newtonsoft.Json.Linq.JToken>>.get_Current();
    // 0x0600065A  slot 8  RVA 0x043257FC
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x0600065B  slot 7  RVA 0x0432583C
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x17000113
    public T System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,Newtonsoft.Json.Linq.JToken>>.Current { get; set; }
    // 0x17000114
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace Newtonsoft.Json.Linq
{
  // token 0x020000D2
  public class JObject : Newtonsoft.Json.Linq.JContainer
  {
    // 0x040002F7
    Newtonsoft.Json.Linq.JPropertyKeyedCollection _properties;
    // 0x040002F8
    System.ComponentModel.PropertyChangedEventHandler PropertyChanged;
    // 0x040002F9
    System.ComponentModel.PropertyChangingEventHandler PropertyChanging;
    // 0x0600062B  slot 46  RVA 0x032E8A50
    protected virtual System.Collections.Generic.IList<Newtonsoft.Json.Linq.JToken> get_ChildrenTokens();
    // 0x0600062C  slot 65535  RVA 0x032E80C0
    public void .ctor();
    // 0x0600062D  slot 65535  RVA 0x032E8AE4
    public void .ctor(Newtonsoft.Json.Linq.JObject other);
    // 0x0600062E  slot 49  RVA 0x032E8B50
    internal abstract int IndexOfItem(Newtonsoft.Json.Linq.JToken item);
    // 0x0600062F  slot 50  RVA 0x032E8C24
    internal abstract void InsertItem(int index, Newtonsoft.Json.Linq.JToken item, bool skipParentCheck);
    // 0x06000630  slot 59  RVA 0x032E8C90
    internal abstract void ValidateToken(Newtonsoft.Json.Linq.JToken o, Newtonsoft.Json.Linq.JToken existing);
    // 0x06000631  slot 65535  RVA 0x032E8F7C
    internal void InternalPropertyChanged(Newtonsoft.Json.Linq.JProperty childProperty);
    // 0x06000632  slot 65535  RVA 0x032E90CC
    internal void InternalPropertyChanging(Newtonsoft.Json.Linq.JProperty childProperty);
    // 0x06000633  slot 11  RVA 0x032E90F0
    internal abstract Newtonsoft.Json.Linq.JToken CloneToken();
    // 0x06000634  slot 12  RVA 0x032E914C
    public virtual Newtonsoft.Json.Linq.JTokenType get_Type();
    // 0x06000635  slot 65535  RVA 0x032E9154
    public System.Collections.Generic.IEnumerable<Newtonsoft.Json.Linq.JProperty> Properties();
    // 0x06000636  slot 65535  RVA 0x032E8408
    public Newtonsoft.Json.Linq.JProperty Property(string name, System.StringComparison comparison);
    // 0x06000637  slot 61  RVA 0x032E91A0
    public virtual sealed Newtonsoft.Json.Linq.JToken get_Item(string propertyName);
    // 0x06000638  slot 62  RVA 0x032E9224
    public virtual sealed void set_Item(string propertyName, Newtonsoft.Json.Linq.JToken value);
    // 0x06000639  slot 65535  RVA 0x032E93AC
    public static Newtonsoft.Json.Linq.JObject Load(Newtonsoft.Json.JsonReader reader, Newtonsoft.Json.Linq.JsonLoadSettings settings);
    // 0x0600063A  slot 17  RVA 0x032E959C
    public virtual void WriteTo(Newtonsoft.Json.JsonWriter writer, Newtonsoft.Json.JsonConverter[] converters);
    // 0x0600063B  slot 66  RVA 0x032E932C
    public virtual sealed void Add(string propertyName, Newtonsoft.Json.Linq.JToken value);
    // 0x0600063C  slot 65  RVA 0x032E9770
    public virtual sealed bool ContainsKey(string propertyName);
    // 0x0600063D  slot 63  RVA 0x032E989C
    private virtual sealed System.Collections.Generic.ICollection<string> System.Collections.Generic.IDictionary<System.String,Newtonsoft.Json.Linq.JToken>.get_Keys();
    // 0x0600063E  slot 67  RVA 0x032E9910
    public virtual sealed bool Remove(string propertyName);
    // 0x0600063F  slot 68  RVA 0x032E99A4
    public virtual sealed bool TryGetValue(string propertyName, Newtonsoft.Json.Linq.JToken value);
    // 0x06000640  slot 64  RVA 0x032E99EC
    private virtual sealed System.Collections.Generic.ICollection<Newtonsoft.Json.Linq.JToken> System.Collections.Generic.IDictionary<System.String,Newtonsoft.Json.Linq.JToken>.get_Values();
    // 0x06000641  slot 71  RVA 0x032E9A2C
    private virtual sealed void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,Newtonsoft.Json.Linq.JToken>>.Add(System.Collections.Generic.KeyValuePair<string, Newtonsoft.Json.Linq.JToken> item);
    // 0x06000642  slot 72  RVA 0x032E9AC4
    private virtual sealed void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,Newtonsoft.Json.Linq.JToken>>.Clear();
    // 0x06000643  slot 73  RVA 0x032E9AD4
    private virtual sealed bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,Newtonsoft.Json.Linq.JToken>>.Contains(System.Collections.Generic.KeyValuePair<string, Newtonsoft.Json.Linq.JToken> item);
    // 0x06000644  slot 74  RVA 0x032E9B58
    private virtual sealed void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,Newtonsoft.Json.Linq.JToken>>.CopyTo(System.Collections.Generic.KeyValuePair<string, Newtonsoft.Json.Linq.JToken>[] array, int arrayIndex);
    // 0x06000645  slot 70  RVA 0x032E9FA0
    private virtual sealed bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,Newtonsoft.Json.Linq.JToken>>.get_IsReadOnly();
    // 0x06000646  slot 75  RVA 0x032E9FA8
    private virtual sealed bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,Newtonsoft.Json.Linq.JToken>>.Remove(System.Collections.Generic.KeyValuePair<string, Newtonsoft.Json.Linq.JToken> item);
    // 0x06000647  slot 76  RVA 0x032EA100
    public virtual sealed System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<string, Newtonsoft.Json.Linq.JToken>> GetEnumerator();
    // 0x06000648  slot 82  RVA 0x032EA16C
    protected virtual void OnPropertyChanged(string propertyName);
    // 0x06000649  slot 83  RVA 0x032EA1FC
    protected virtual void OnPropertyChanging(string propertyName);
    // 0x0600064A  slot 79  RVA 0x032EA28C
    private virtual sealed System.ComponentModel.PropertyDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetProperties();
    // 0x0600064B  slot 80  RVA 0x032EA334
    private virtual sealed System.ComponentModel.PropertyDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetProperties(System.Attribute[] attributes);
    // 0x0600064C  slot 77  RVA 0x032EA678
    private virtual sealed System.ComponentModel.AttributeCollection System.ComponentModel.ICustomTypeDescriptor.GetAttributes();
    // 0x0600064D  slot 78  RVA 0x032EA6DC
    private virtual sealed System.ComponentModel.TypeConverter System.ComponentModel.ICustomTypeDescriptor.GetConverter();
    // 0x0600064E  slot 81  RVA 0x032EA734
    private virtual sealed object System.ComponentModel.ICustomTypeDescriptor.GetPropertyOwner(System.ComponentModel.PropertyDescriptor pd);
    // 0x0600064F  slot 18  RVA 0x032EA7BC
    protected virtual System.Dynamic.DynamicMetaObject GetMetaObject(System.Linq.Expressions.Expression parameter);
    // 0x1700010D
    public T ChildrenTokens { get; set; }
    // 0x1700010E
    public T Type { get; set; }
    // 0x1700010F
    public TProcessor Item { get; set; }
    // 0x17000110
    public FieldType System.Collections.Generic.IDictionary<System.String,Newtonsoft.Json.Linq.JToken>.Keys { get; set; }
    // 0x17000111
    public ReturnType System.Collections.Generic.IDictionary<System.String,Newtonsoft.Json.Linq.JToken>.Values { get; set; }
    // 0x17000112
    public T System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,Newtonsoft.Json.Linq.JToken>>.IsReadOnly { get; set; }
  }
}

  // token 0x020000D8
  private sealed class <GetEnumerator>d__1
  {
    // 0x04000303
    int <>1__state;
    // 0x04000304
    Newtonsoft.Json.Linq.JToken <>2__current;
    // 0x04000305
    JPropertyList <>4__this;
    // 0x0600067E  slot 65535  RVA 0x04325A8C
    public void .ctor(int <>1__state);
    // 0x0600067F  slot 5  RVA 0x04326EC0
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000680  slot 6  RVA 0x04326EC4
    private virtual sealed bool MoveNext();
    // 0x06000681  slot 4  RVA 0x04326F24
    private virtual sealed Newtonsoft.Json.Linq.JToken System.Collections.Generic.IEnumerator<Newtonsoft.Json.Linq.JToken>.get_Current();
    // 0x06000682  slot 8  RVA 0x04326F2C
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000683  slot 7  RVA 0x04326F6C
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x1700011C
    public T System.Collections.Generic.IEnumerator<Newtonsoft.Json.Linq.JToken>.Current { get; set; }
    // 0x1700011D
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x020000D7
  private class JPropertyList
  {
    // 0x04000302
    Newtonsoft.Json.Linq.JToken _token;
    // 0x0600066F  slot 16  RVA 0x04325A20
    public virtual sealed System.Collections.Generic.IEnumerator<Newtonsoft.Json.Linq.JToken> GetEnumerator();
    // 0x06000670  slot 17  RVA 0x04325AB8
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x06000671  slot 11  RVA 0x04325ABC
    public virtual sealed void Add(Newtonsoft.Json.Linq.JToken item);
    // 0x06000672  slot 12  RVA 0x04325AC4
    public virtual sealed void Clear();
    // 0x06000673  slot 13  RVA 0x04325ACC
    public virtual sealed bool Contains(Newtonsoft.Json.Linq.JToken item);
    // 0x06000674  slot 14  RVA 0x04325ADC
    public virtual sealed void CopyTo(Newtonsoft.Json.Linq.JToken[] array, int arrayIndex);
    // 0x06000675  slot 15  RVA 0x04325B54
    public virtual sealed bool Remove(Newtonsoft.Json.Linq.JToken item);
    // 0x06000676  slot 9  RVA 0x04325B74
    public virtual sealed int get_Count();
    // 0x06000677  slot 10  RVA 0x04325B84
    public virtual sealed bool get_IsReadOnly();
    // 0x06000678  slot 6  RVA 0x04325B8C
    public virtual sealed int IndexOf(Newtonsoft.Json.Linq.JToken item);
    // 0x06000679  slot 7  RVA 0x04325B9C
    public virtual sealed void Insert(int index, Newtonsoft.Json.Linq.JToken item);
    // 0x0600067A  slot 8  RVA 0x04325BAC
    public virtual sealed void RemoveAt(int index);
    // 0x0600067B  slot 4  RVA 0x04325BBC
    public virtual sealed Newtonsoft.Json.Linq.JToken get_Item(int index);
    // 0x0600067C  slot 5  RVA 0x04325C08
    public virtual sealed void set_Item(int index, Newtonsoft.Json.Linq.JToken value);
    // 0x0600067D  slot 65535  RVA 0x04325C54
    public void .ctor();
    // 0x17000119
    public T Count { get; set; }
    // 0x1700011A
    public T IsReadOnly { get; set; }
    // 0x1700011B
    public TProcessor Item { get; set; }
  }

namespace Newtonsoft.Json.Linq
{
  // token 0x020000D6
  public class JProperty : Newtonsoft.Json.Linq.JContainer
  {
    // 0x04000300
    JPropertyList _content;
    // 0x04000301
    string _name;
    // 0x0600065C  slot 46  RVA 0x032EA86C
    protected virtual System.Collections.Generic.IList<Newtonsoft.Json.Linq.JToken> get_ChildrenTokens();
    // 0x0600065D  slot 65535  RVA 0x032EA874
    public string get_Name();
    // 0x0600065E  slot 65535  RVA 0x032E80A4
    public Newtonsoft.Json.Linq.JToken get_Value();
    // 0x0600065F  slot 65535  RVA 0x032E92AC
    public void set_Value(Newtonsoft.Json.Linq.JToken value);
    // 0x06000660  slot 65535  RVA 0x032EA87C
    public void .ctor(Newtonsoft.Json.Linq.JProperty other);
    // 0x06000661  slot 53  RVA 0x032EA900
    internal abstract Newtonsoft.Json.Linq.JToken GetItem(int index);
    // 0x06000662  slot 54  RVA 0x032EA960
    internal abstract void SetItem(int index, Newtonsoft.Json.Linq.JToken item);
    // 0x06000663  slot 52  RVA 0x032EAAA8
    internal abstract bool RemoveItem(Newtonsoft.Json.Linq.JToken item);
    // 0x06000664  slot 51  RVA 0x032EAC18
    internal abstract void RemoveItemAt(int index);
    // 0x06000665  slot 49  RVA 0x032EAD14
    internal abstract int IndexOfItem(Newtonsoft.Json.Linq.JToken item);
    // 0x06000666  slot 50  RVA 0x032EAD3C
    internal abstract void InsertItem(int index, Newtonsoft.Json.Linq.JToken item, bool skipParentCheck);
    // 0x06000667  slot 57  RVA 0x032EAE98
    internal abstract bool ContainsItem(Newtonsoft.Json.Linq.JToken item);
    // 0x06000668  slot 55  RVA 0x032EAEBC
    internal abstract void ClearItems();
    // 0x06000669  slot 11  RVA 0x032EAFB8
    internal abstract Newtonsoft.Json.Linq.JToken CloneToken();
    // 0x0600066A  slot 12  RVA 0x032EB014
    public virtual Newtonsoft.Json.Linq.JTokenType get_Type();
    // 0x0600066B  slot 65535  RVA 0x032E85A0
    internal void .ctor(string name);
    // 0x0600066C  slot 65535  RVA 0x032E9688
    public void .ctor(string name, object content);
    // 0x0600066D  slot 17  RVA 0x032EB01C
    public virtual void WriteTo(Newtonsoft.Json.JsonWriter writer, Newtonsoft.Json.JsonConverter[] converters);
    // 0x0600066E  slot 65535  RVA 0x032EB0AC
    public static Newtonsoft.Json.Linq.JProperty Load(Newtonsoft.Json.JsonReader reader, Newtonsoft.Json.Linq.JsonLoadSettings settings);
    // 0x17000115
    public T ChildrenTokens { get; set; }
    // 0x17000116
    public T Name { get; set; }
    // 0x17000117
    public T Value { get; set; }
    // 0x17000118
    public FieldType Type { get; set; }
  }
}

namespace Newtonsoft.Json.Linq
{
  // token 0x020000D9
  public class JPropertyDescriptor : System.ComponentModel.PropertyDescriptor
  {
    // 0x06000684  slot 65535  RVA 0x032EA66C
    public void .ctor(string name);
    // 0x06000685  slot 17  RVA 0x032EB2D0
    public virtual object GetValue(object component);
    // 0x06000686  slot 19  RVA 0x032EB374
    public virtual void SetValue(object component, object value);
    // 0x06000687  slot 20  RVA 0x032EB4B4
    public virtual bool ShouldSerializeValue(object component);
    // 0x06000688  slot 13  RVA 0x032EB4BC
    public virtual System.Type get_ComponentType();
    // 0x06000689  slot 15  RVA 0x032EB534
    public virtual bool get_IsReadOnly();
    // 0x0600068A  slot 16  RVA 0x032EB53C
    public virtual System.Type get_PropertyType();
    // 0x0600068B  slot 8  RVA 0x032EB5B4
    protected virtual int get_NameHashCode();
    // 0x1700011E
    public T ComponentType { get; set; }
    // 0x1700011F
    public T IsReadOnly { get; set; }
    // 0x17000120
    public T PropertyType { get; set; }
    // 0x17000121
    public T NameHashCode { get; set; }
  }
}

namespace Newtonsoft.Json.Linq
{
  // token 0x020000DA
  internal class JPropertyKeyedCollection : System.Collections.ObjectModel.Collection<Newtonsoft.Json.Linq.JToken>
  {
    // 0x04000306
    System.Collections.Generic.IEqualityComparer<string> Comparer;
    // 0x04000307
    System.Collections.Generic.Dictionary<string, Newtonsoft.Json.Linq.JToken> _dictionary;
    // 0x0600068C  slot 65535  RVA 0x032E8A58
    public void .ctor();
    // 0x0600068D  slot 65535  RVA 0x032EB5BC
    private void AddKey(string key, Newtonsoft.Json.Linq.JToken item);
    // 0x0600068E  slot 35  RVA 0x032EB6EC
    protected virtual void ClearItems();
    // 0x0600068F  slot 65535  RVA 0x032E97E0
    public bool Contains(string key);
    // 0x06000690  slot 65535  RVA 0x032EB630
    private void EnsureDictionary();
    // 0x06000691  slot 65535  RVA 0x032EB768
    private string GetKeyForItem(Newtonsoft.Json.Linq.JToken item);
    // 0x06000692  slot 36  RVA 0x032EB7EC
    protected virtual void InsertItem(int index, Newtonsoft.Json.Linq.JToken item);
    // 0x06000693  slot 37  RVA 0x032EB868
    protected virtual void RemoveItem(int index);
    // 0x06000694  slot 65535  RVA 0x032EB968
    private void RemoveKey(string key);
    // 0x06000695  slot 38  RVA 0x032EB9D8
    protected virtual void SetItem(int index, Newtonsoft.Json.Linq.JToken item);
    // 0x06000696  slot 65535  RVA 0x032E8F00
    public bool TryGetValue(string key, Newtonsoft.Json.Linq.JToken value);
    // 0x06000697  slot 65535  RVA 0x032E98B4
    public System.Collections.Generic.ICollection<string> get_Keys();
    // 0x06000698  slot 65535  RVA 0x032E8B74
    public int IndexOfReference(Newtonsoft.Json.Linq.JToken t);
    // 0x06000699  slot 65535  RVA 0x032EBBFC
    private static void .cctor();
    // 0x17000122
    public T Keys { get; set; }
  }
}

namespace Newtonsoft.Json.Linq
{
  // token 0x020000DB
  public class JRaw : Newtonsoft.Json.Linq.JValue
  {
    // 0x0600069A  slot 65535  RVA 0x032EBCB8
    public void .ctor(Newtonsoft.Json.Linq.JRaw other);
    // 0x0600069B  slot 65535  RVA 0x032EBD4C
    public void .ctor(object rawJson);
    // 0x0600069C  slot 65535  RVA 0x032EBDD4
    public static Newtonsoft.Json.Linq.JRaw Create(Newtonsoft.Json.JsonReader reader);
    // 0x0600069D  slot 11  RVA 0x032EC0A8
    internal abstract Newtonsoft.Json.Linq.JToken CloneToken();
  }
}

namespace Newtonsoft.Json.Linq
{
  // token 0x020000DC
  public class JsonLoadSettings
  {
    // 0x04000308
    Newtonsoft.Json.Linq.CommentHandling _commentHandling;
    // 0x04000309
    Newtonsoft.Json.Linq.LineInfoHandling _lineInfoHandling;
    // 0x0400030A
    Newtonsoft.Json.Linq.DuplicatePropertyNameHandling _duplicatePropertyNameHandling;
    // 0x0600069E  slot 65535  RVA 0x03300108
    public Newtonsoft.Json.Linq.CommentHandling get_CommentHandling();
    // 0x0600069F  slot 65535  RVA 0x03300110
    public Newtonsoft.Json.Linq.LineInfoHandling get_LineInfoHandling();
    // 0x060006A0  slot 65535  RVA 0x03300118
    public Newtonsoft.Json.Linq.DuplicatePropertyNameHandling get_DuplicatePropertyNameHandling();
    // 0x17000123
    public T CommentHandling { get; set; }
    // 0x17000124
    public T LineInfoHandling { get; set; }
    // 0x17000125
    public T DuplicatePropertyNameHandling { get; set; }
  }
}

  // token 0x020000DE
  private class LineInfoAnnotation
  {
    // 0x04000319
    int LineNumber;
    // 0x0400031A
    int LinePosition;
    // 0x060006F1  slot 65535  RVA 0x04325C5C
    public void .ctor(int lineNumber, int linePosition);
  }

namespace Newtonsoft.Json.Linq
{
  // token 0x020000DD
  public interface JToken
  {
    // 0x0400030B
    Newtonsoft.Json.Linq.JContainer _parent;
    // 0x0400030C
    Newtonsoft.Json.Linq.JToken _previous;
    // 0x0400030D
    Newtonsoft.Json.Linq.JToken _next;
    // 0x0400030E
    object _annotations;
    // 0x0400030F
    Newtonsoft.Json.Linq.JTokenType[] BooleanTypes;
    // 0x04000310
    Newtonsoft.Json.Linq.JTokenType[] NumberTypes;
    // 0x04000311
    Newtonsoft.Json.Linq.JTokenType[] BigIntegerTypes;
    // 0x04000312
    Newtonsoft.Json.Linq.JTokenType[] StringTypes;
    // 0x04000313
    Newtonsoft.Json.Linq.JTokenType[] GuidTypes;
    // 0x04000314
    Newtonsoft.Json.Linq.JTokenType[] TimeSpanTypes;
    // 0x04000315
    Newtonsoft.Json.Linq.JTokenType[] UriTypes;
    // 0x04000316
    Newtonsoft.Json.Linq.JTokenType[] CharTypes;
    // 0x04000317
    Newtonsoft.Json.Linq.JTokenType[] DateTimeTypes;
    // 0x04000318
    Newtonsoft.Json.Linq.JTokenType[] BytesTypes;
    // 0x060006A1  slot 65535  RVA 0x032EC104
    public Newtonsoft.Json.Linq.JContainer get_Parent();
    // 0x060006A2  slot 65535  RVA 0x032EC10C
    internal void set_Parent(Newtonsoft.Json.Linq.JContainer value);
    // 0x060006A3  slot 65535  RVA 0x032E5F84
    public Newtonsoft.Json.Linq.JToken get_Root();
    // 0x060006A4  slot 11  no body
    internal abstract Newtonsoft.Json.Linq.JToken CloneToken();
    // 0x060006A5  slot 12  no body
    public virtual Newtonsoft.Json.Linq.JTokenType get_Type();
    // 0x060006A6  slot 13  no body
    public virtual bool get_HasValues();
    // 0x060006A7  slot 65535  RVA 0x032EC114
    public Newtonsoft.Json.Linq.JToken get_Next();
    // 0x060006A8  slot 65535  RVA 0x032EC11C
    internal void set_Next(Newtonsoft.Json.Linq.JToken value);
    // 0x060006A9  slot 65535  RVA 0x032EC124
    public Newtonsoft.Json.Linq.JToken get_Previous();
    // 0x060006AA  slot 65535  RVA 0x032EC12C
    internal void set_Previous(Newtonsoft.Json.Linq.JToken value);
    // 0x060006AB  slot 65535  RVA 0x032EC134
    public string get_Path();
    // 0x060006AC  slot 65535  RVA 0x032E54C8
    internal void .ctor();
    // 0x060006AD  slot 14  RVA 0x032EC740
    public virtual Newtonsoft.Json.Linq.JToken get_First();
    // 0x060006AE  slot 15  RVA 0x032EC7FC
    public virtual Newtonsoft.Json.Linq.JToken get_Last();
    // 0x060006AF  slot 16  RVA 0x032EC8B8
    public virtual Newtonsoft.Json.Linq.JEnumerable<Newtonsoft.Json.Linq.JToken> Children();
    // 0x060006B0  slot 65535  RVA 0x032E9934
    public void Remove();
    // 0x060006B1  slot 65535  RVA 0x032E8638
    public void Replace(Newtonsoft.Json.Linq.JToken value);
    // 0x060006B2  slot 17  no body
    public virtual void WriteTo(Newtonsoft.Json.JsonWriter writer, Newtonsoft.Json.JsonConverter[] converters);
    // 0x060006B3  slot 3  RVA 0x032EC91C
    public virtual string ToString();
    // 0x060006B4  slot 65535  RVA 0x032EC9F4
    public string ToString(Newtonsoft.Json.Formatting formatting, Newtonsoft.Json.JsonConverter[] converters);
    // 0x060006B5  slot 65535  RVA 0x032ECC14
    private static Newtonsoft.Json.Linq.JValue EnsureValue(Newtonsoft.Json.Linq.JToken value);
    // 0x060006B6  slot 65535  RVA 0x032ECD2C
    private static string GetType(Newtonsoft.Json.Linq.JToken token);
    // 0x060006B7  slot 65535  RVA 0x032ECE40
    private static bool ValidateToken(Newtonsoft.Json.Linq.JToken o, Newtonsoft.Json.Linq.JTokenType[] validTypes, bool nullable);
    // 0x060006B8  slot 65535  RVA 0x032ECF04
    public static bool op_Explicit(Newtonsoft.Json.Linq.JToken value);
    // 0x060006B9  slot 65535  RVA 0x032ED1A4
    public static System.DateTimeOffset op_Explicit(Newtonsoft.Json.Linq.JToken value);
    // 0x060006BA  slot 65535  RVA 0x032ED484
    public static System.Nullable<bool> op_Explicit(Newtonsoft.Json.Linq.JToken value);
    // 0x060006BB  slot 65535  RVA 0x032ED758
    public static long op_Explicit(Newtonsoft.Json.Linq.JToken value);
    // 0x060006BC  slot 65535  RVA 0x032ED9C4
    public static System.Nullable<System.DateTime> op_Explicit(Newtonsoft.Json.Linq.JToken value);
    // 0x060006BD  slot 65535  RVA 0x032EDC54
    public static System.Nullable<System.DateTimeOffset> op_Explicit(Newtonsoft.Json.Linq.JToken value);
    // 0x060006BE  slot 65535  RVA 0x032EDFAC
    public static System.Nullable<System.Decimal> op_Explicit(Newtonsoft.Json.Linq.JToken value);
    // 0x060006BF  slot 65535  RVA 0x032EE268
    public static System.Nullable<double> op_Explicit(Newtonsoft.Json.Linq.JToken value);
    // 0x060006C0  slot 65535  RVA 0x032EE50C
    public static System.Nullable<char> op_Explicit(Newtonsoft.Json.Linq.JToken value);
    // 0x060006C1  slot 65535  RVA 0x032EE7AC
    public static int op_Explicit(Newtonsoft.Json.Linq.JToken value);
    // 0x060006C2  slot 65535  RVA 0x032EEA18
    public static short op_Explicit(Newtonsoft.Json.Linq.JToken value);
    // 0x060006C3  slot 65535  RVA 0x032EEC84
    public static ushort op_Explicit(Newtonsoft.Json.Linq.JToken value);
    // 0x060006C4  slot 65535  RVA 0x032EEEF0
    public static char op_Explicit(Newtonsoft.Json.Linq.JToken value);
    // 0x060006C5  slot 65535  RVA 0x032EF15C
    public static byte op_Explicit(Newtonsoft.Json.Linq.JToken value);
    // 0x060006C6  slot 65535  RVA 0x032EF3C8
    public static sbyte op_Explicit(Newtonsoft.Json.Linq.JToken value);
    // 0x060006C7  slot 65535  RVA 0x032EF634
    public static System.Nullable<int> op_Explicit(Newtonsoft.Json.Linq.JToken value);
    // 0x060006C8  slot 65535  RVA 0x032EF8D4
    public static System.Nullable<short> op_Explicit(Newtonsoft.Json.Linq.JToken value);
    // 0x060006C9  slot 65535  RVA 0x032EFB74
    public static System.Nullable<ushort> op_Explicit(Newtonsoft.Json.Linq.JToken value);
    // 0x060006CA  slot 65535  RVA 0x032EFE14
    public static System.Nullable<byte> op_Explicit(Newtonsoft.Json.Linq.JToken value);
    // 0x060006CB  slot 65535  RVA 0x032F00B4
    public static System.Nullable<sbyte> op_Explicit(Newtonsoft.Json.Linq.JToken value);
    // 0x060006CC  slot 65535  RVA 0x032F0354
    public static System.DateTime op_Explicit(Newtonsoft.Json.Linq.JToken value);
    // 0x060006CD  slot 65535  RVA 0x032F05AC
    public static System.Nullable<long> op_Explicit(Newtonsoft.Json.Linq.JToken value);
    // 0x060006CE  slot 65535  RVA 0x032F0854
    public static System.Nullable<float> op_Explicit(Newtonsoft.Json.Linq.JToken value);
    // 0x060006CF  slot 65535  RVA 0x032F0AF0
    public static System.Decimal op_Explicit(Newtonsoft.Json.Linq.JToken value);
    // 0x060006D0  slot 65535  RVA 0x032F0D5C
    public static System.Nullable<uint> op_Explicit(Newtonsoft.Json.Linq.JToken value);
    // 0x060006D1  slot 65535  RVA 0x032F0FFC
    public static System.Nullable<ulong> op_Explicit(Newtonsoft.Json.Linq.JToken value);
    // 0x060006D2  slot 65535  RVA 0x032F12A4
    public static double op_Explicit(Newtonsoft.Json.Linq.JToken value);
    // 0x060006D3  slot 65535  RVA 0x032F1510
    public static float op_Explicit(Newtonsoft.Json.Linq.JToken value);
    // 0x060006D4  slot 65535  RVA 0x032F177C
    public static string op_Explicit(Newtonsoft.Json.Linq.JToken value);
    // 0x060006D5  slot 65535  RVA 0x032F1A68
    public static uint op_Explicit(Newtonsoft.Json.Linq.JToken value);
    // 0x060006D6  slot 65535  RVA 0x032F1CD4
    public static ulong op_Explicit(Newtonsoft.Json.Linq.JToken value);
    // 0x060006D7  slot 65535  RVA 0x032F1F40
    public static System.Guid op_Explicit(Newtonsoft.Json.Linq.JToken value);
    // 0x060006D8  slot 65535  RVA 0x032F21DC
    public static System.Nullable<System.Guid> op_Explicit(Newtonsoft.Json.Linq.JToken value);
    // 0x060006D9  slot 65535  RVA 0x032F24B4
    public static System.TimeSpan op_Explicit(Newtonsoft.Json.Linq.JToken value);
    // 0x060006DA  slot 65535  RVA 0x032F2738
    public static System.Nullable<System.TimeSpan> op_Explicit(Newtonsoft.Json.Linq.JToken value);
    // 0x060006DB  slot 65535  RVA 0x032F29F4
    public static System.Uri op_Explicit(Newtonsoft.Json.Linq.JToken value);
    // 0x060006DC  slot 65535  RVA 0x032F2C64
    private static System.Numerics.BigInteger ToBigInteger(Newtonsoft.Json.Linq.JToken value);
    // 0x060006DD  slot 65535  RVA 0x032F2E24
    private static System.Nullable<System.Numerics.BigInteger> ToBigIntegerNullable(Newtonsoft.Json.Linq.JToken value);
    // 0x060006DE  slot 5  RVA 0x032F303C
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x060006DF  slot 4  RVA 0x032F30DC
    private virtual sealed System.Collections.Generic.IEnumerator<Newtonsoft.Json.Linq.JToken> System.Collections.Generic.IEnumerable<Newtonsoft.Json.Linq.JToken>.GetEnumerator();
    // 0x060006E0  slot 65535  RVA 0x032F3150
    public Newtonsoft.Json.JsonReader CreateReader();
    // 0x060006E1  slot 65535  RVA 0x032F321C
    public object ToObject(System.Type objectType);
    // 0x060006E2  slot 65535  RVA 0x032F4010
    public object ToObject(System.Type objectType, Newtonsoft.Json.JsonSerializer jsonSerializer);
    // 0x060006E3  slot 65535  RVA 0x032F41B0
    public static Newtonsoft.Json.Linq.JToken ReadFrom(Newtonsoft.Json.JsonReader reader);
    // 0x060006E4  slot 65535  RVA 0x032F4214
    public static Newtonsoft.Json.Linq.JToken ReadFrom(Newtonsoft.Json.JsonReader reader, Newtonsoft.Json.Linq.JsonLoadSettings settings);
    // 0x060006E5  slot 65535  RVA 0x032E4930
    internal void SetLineInfo(Newtonsoft.Json.IJsonLineInfo lineInfo, Newtonsoft.Json.Linq.JsonLoadSettings settings);
    // 0x060006E6  slot 65535  RVA 0x032F4508
    internal void SetLineInfo(int lineNumber, int linePosition);
    // 0x060006E7  slot 6  RVA 0x032F47AC
    private virtual sealed bool Newtonsoft.Json.IJsonLineInfo.HasLineInfo();
    // 0x060006E8  slot 7  RVA 0x032F4804
    private virtual sealed int Newtonsoft.Json.IJsonLineInfo.get_LineNumber();
    // 0x060006E9  slot 8  RVA 0x032F485C
    private virtual sealed int Newtonsoft.Json.IJsonLineInfo.get_LinePosition();
    // 0x060006EA  slot 18  RVA 0x032F48B4
    protected virtual System.Dynamic.DynamicMetaObject GetMetaObject(System.Linq.Expressions.Expression parameter);
    // 0x060006EB  slot 10  RVA 0x032F4978
    private virtual sealed System.Dynamic.DynamicMetaObject System.Dynamic.IDynamicMetaObjectProvider.GetMetaObject(System.Linq.Expressions.Expression parameter);
    // 0x060006EC  slot 9  RVA 0x032F4988
    private virtual sealed object System.ICloneable.Clone();
    // 0x060006ED  slot 65535  RVA 0x032F4994
    public Newtonsoft.Json.Linq.JToken DeepClone();
    // 0x060006EE  slot 65535  RVA 0x032F4580
    public void AddAnnotation(object annotation);
    // 0x060006EF  slot 65535  no body
    public T Annotation();
    // 0x060006F0  slot 65535  RVA 0x032F49A0
    private static void .cctor();
    // 0x17000126
    public T Parent { get; set; }
    // 0x17000127
    public T Root { get; set; }
    // 0x17000128
    public T Type { get; set; }
    // 0x17000129
    public T HasValues { get; set; }
    // 0x1700012A
    public T Next { get; set; }
    // 0x1700012B
    public T Previous { get; set; }
    // 0x1700012C
    public T Path { get; set; }
    // 0x1700012D
    public TProcessor First { get; set; }
    // 0x1700012E
    public ArrayType Last { get; set; }
    // 0x1700012F
    public T Newtonsoft.Json.IJsonLineInfo.LineNumber { get; set; }
    // 0x17000130
    public T Newtonsoft.Json.IJsonLineInfo.LinePosition { get; set; }
  }
}

namespace Newtonsoft.Json.Linq
{
  // token 0x020000DF
  public class JTokenReader : Newtonsoft.Json.JsonReader
  {
    // 0x0400031B
    Newtonsoft.Json.Linq.JToken _root;
    // 0x0400031C
    string _initialPath;
    // 0x0400031D
    Newtonsoft.Json.Linq.JToken _parent;
    // 0x0400031E
    Newtonsoft.Json.Linq.JToken _current;
    // 0x060006F2  slot 65535  RVA 0x032F4C40
    public Newtonsoft.Json.Linq.JToken get_CurrentToken();
    // 0x060006F3  slot 65535  RVA 0x032F31AC
    public void .ctor(Newtonsoft.Json.Linq.JToken token);
    // 0x060006F4  slot 10  RVA 0x032F4C48
    public virtual bool Read();
    // 0x060006F5  slot 65535  RVA 0x032F4D94
    private bool ReadOver(Newtonsoft.Json.Linq.JToken t);
    // 0x060006F6  slot 65535  RVA 0x032F5458
    private bool ReadToEnd();
    // 0x060006F7  slot 65535  RVA 0x032F5510
    private System.Nullable<Newtonsoft.Json.JsonToken> GetEndToken(Newtonsoft.Json.Linq.JContainer c);
    // 0x060006F8  slot 65535  RVA 0x032F4D1C
    private bool ReadInto(Newtonsoft.Json.Linq.JContainer c);
    // 0x060006F9  slot 65535  RVA 0x032F547C
    private bool SetEnd(Newtonsoft.Json.Linq.JContainer c);
    // 0x060006FA  slot 65535  RVA 0x032F4E58
    private void SetToken(Newtonsoft.Json.Linq.JToken token);
    // 0x060006FB  slot 65535  RVA 0x032F5664
    private string SafeToString(object value);
    // 0x060006FC  slot 21  RVA 0x032F5684
    private virtual sealed bool Newtonsoft.Json.IJsonLineInfo.HasLineInfo();
    // 0x060006FD  slot 22  RVA 0x032F5744
    private virtual sealed int Newtonsoft.Json.IJsonLineInfo.get_LineNumber();
    // 0x060006FE  slot 23  RVA 0x032F5808
    private virtual sealed int Newtonsoft.Json.IJsonLineInfo.get_LinePosition();
    // 0x060006FF  slot 9  RVA 0x032F58CC
    public virtual string get_Path();
    // 0x17000131
    public T CurrentToken { get; set; }
    // 0x17000132
    public T Newtonsoft.Json.IJsonLineInfo.LineNumber { get; set; }
    // 0x17000133
    public TProcessor Newtonsoft.Json.IJsonLineInfo.LinePosition { get; set; }
    // 0x17000134
    public ArrayType Path { get; set; }
  }
}

namespace Newtonsoft.Json.Linq
{
  // token 0x020000E0
  public sealed enum JTokenType
  {
    // 0x0400031F
    int value__;
    // 0x04000320
    Newtonsoft.Json.Linq.JTokenType None;
    // 0x04000321
    Newtonsoft.Json.Linq.JTokenType Object;
    // 0x04000322
    Newtonsoft.Json.Linq.JTokenType Array;
    // 0x04000323
    Newtonsoft.Json.Linq.JTokenType Constructor;
    // 0x04000324
    Newtonsoft.Json.Linq.JTokenType Property;
    // 0x04000325
    Newtonsoft.Json.Linq.JTokenType Comment;
    // 0x04000326
    Newtonsoft.Json.Linq.JTokenType Integer;
    // 0x04000327
    Newtonsoft.Json.Linq.JTokenType Float;
    // 0x04000328
    Newtonsoft.Json.Linq.JTokenType String;
    // 0x04000329
    Newtonsoft.Json.Linq.JTokenType Boolean;
    // 0x0400032A
    Newtonsoft.Json.Linq.JTokenType Null;
    // 0x0400032B
    Newtonsoft.Json.Linq.JTokenType Undefined;
    // 0x0400032C
    Newtonsoft.Json.Linq.JTokenType Date;
    // 0x0400032D
    Newtonsoft.Json.Linq.JTokenType Raw;
    // 0x0400032E
    Newtonsoft.Json.Linq.JTokenType Bytes;
    // 0x0400032F
    Newtonsoft.Json.Linq.JTokenType Guid;
    // 0x04000330
    Newtonsoft.Json.Linq.JTokenType Uri;
    // 0x04000331
    Newtonsoft.Json.Linq.JTokenType TimeSpan;
  }
}

namespace Newtonsoft.Json.Linq
{
  // token 0x020000E1
  public class JTokenWriter : Newtonsoft.Json.JsonWriter
  {
    // 0x04000332
    Newtonsoft.Json.Linq.JContainer _token;
    // 0x04000333
    Newtonsoft.Json.Linq.JContainer _parent;
    // 0x04000334
    Newtonsoft.Json.Linq.JValue _value;
    // 0x04000335
    Newtonsoft.Json.Linq.JToken _current;
    // 0x06000700  slot 65535  RVA 0x032F59B4
    public Newtonsoft.Json.Linq.JToken get_Token();
    // 0x06000701  slot 65535  RVA 0x032F59CC
    public void .ctor();
    // 0x06000702  slot 6  RVA 0x032F5A30
    public virtual void Close();
    // 0x06000703  slot 7  RVA 0x032F5A38
    public virtual void WriteStartObject();
    // 0x06000704  slot 65535  RVA 0x032F5AB8
    private void AddParent(Newtonsoft.Json.Linq.JContainer container);
    // 0x06000705  slot 65535  RVA 0x032F5AF8
    private void RemoveParent();
    // 0x06000706  slot 9  RVA 0x032F5B54
    public virtual void WriteStartArray();
    // 0x06000707  slot 11  RVA 0x032F5BD4
    public virtual void WriteStartConstructor(string name);
    // 0x06000708  slot 17  RVA 0x032F5C68
    protected virtual void WriteEnd(Newtonsoft.Json.JsonToken token);
    // 0x06000709  slot 13  RVA 0x032F5C6C
    public virtual void WritePropertyName(string name);
    // 0x0600070A  slot 65535  RVA 0x032F5D4C
    private void AddValue(object value, Newtonsoft.Json.JsonToken token);
    // 0x0600070B  slot 65535  RVA 0x032F5DCC
    internal void AddValue(Newtonsoft.Json.Linq.JValue value, Newtonsoft.Json.JsonToken token);
    // 0x0600070C  slot 62  RVA 0x032F5E64
    public virtual void WriteValue(object value);
    // 0x0600070D  slot 21  RVA 0x032F5F00
    public virtual void WriteNull();
    // 0x0600070E  slot 22  RVA 0x032F5F2C
    public virtual void WriteUndefined();
    // 0x0600070F  slot 23  RVA 0x032F5F58
    public virtual void WriteRaw(string json);
    // 0x06000710  slot 63  RVA 0x032F5FD8
    public virtual void WriteComment(string text);
    // 0x06000711  slot 25  RVA 0x032F6010
    public virtual void WriteValue(string value);
    // 0x06000712  slot 26  RVA 0x032F6044
    public virtual void WriteValue(int value);
    // 0x06000713  slot 27  RVA 0x032F60C4
    public virtual void WriteValue(uint value);
    // 0x06000714  slot 28  RVA 0x032F6144
    public virtual void WriteValue(long value);
    // 0x06000715  slot 29  RVA 0x032F61C4
    public virtual void WriteValue(ulong value);
    // 0x06000716  slot 30  RVA 0x032F6244
    public virtual void WriteValue(float value);
    // 0x06000717  slot 31  RVA 0x032F62C4
    public virtual void WriteValue(double value);
    // 0x06000718  slot 32  RVA 0x032F6344
    public virtual void WriteValue(bool value);
    // 0x06000719  slot 33  RVA 0x032F63C4
    public virtual void WriteValue(short value);
    // 0x0600071A  slot 34  RVA 0x032F6444
    public virtual void WriteValue(ushort value);
    // 0x0600071B  slot 35  RVA 0x032F64C4
    public virtual void WriteValue(char value);
    // 0x0600071C  slot 36  RVA 0x032F6568
    public virtual void WriteValue(byte value);
    // 0x0600071D  slot 37  RVA 0x032F65E8
    public virtual void WriteValue(sbyte value);
    // 0x0600071E  slot 38  RVA 0x032F6668
    public virtual void WriteValue(System.Decimal value);
    // 0x0600071F  slot 39  RVA 0x032F66F8
    public virtual void WriteValue(System.DateTime value);
    // 0x06000720  slot 40  RVA 0x032F67BC
    public virtual void WriteValue(System.DateTimeOffset value);
    // 0x06000721  slot 60  RVA 0x032F684C
    public virtual void WriteValue(byte[] value);
    // 0x06000722  slot 42  RVA 0x032F6880
    public virtual void WriteValue(System.TimeSpan value);
    // 0x06000723  slot 41  RVA 0x032F6900
    public virtual void WriteValue(System.Guid value);
    // 0x06000724  slot 61  RVA 0x032F6990
    public virtual void WriteValue(System.Uri value);
    // 0x06000725  slot 16  RVA 0x032F69C4
    internal abstract void WriteToken(Newtonsoft.Json.JsonReader reader, bool writeChildren, bool writeDateConstructorAsDate, bool writeComments);
    // 0x17000135
    public T Token { get; set; }
  }
}

  // token 0x020000E3
  private class JValueDynamicProxy : Newtonsoft.Json.Utilities.DynamicProxy<Newtonsoft.Json.Linq.JValue>
  {
    // 0x06000750  slot 65535  RVA 0x04325C94
    public void .ctor();
  }

namespace Newtonsoft.Json.Linq
{
  // token 0x020000E2
  public class JValue : Newtonsoft.Json.Linq.JToken
  {
    // 0x04000336
    Newtonsoft.Json.Linq.JTokenType _valueType;
    // 0x04000337
    object _value;
    // 0x06000726  slot 65535  RVA 0x032EBD54
    internal void .ctor(object value, Newtonsoft.Json.Linq.JTokenType type);
    // 0x06000727  slot 65535  RVA 0x032EBCBC
    public void .ctor(Newtonsoft.Json.Linq.JValue other);
    // 0x06000728  slot 65535  RVA 0x032E7C34
    public void .ctor(object value);
    // 0x06000729  slot 13  RVA 0x032F70B4
    public virtual bool get_HasValues();
    // 0x0600072A  slot 65535  RVA 0x032F70BC
    private static int CompareBigInteger(System.Numerics.BigInteger i1, object i2);
    // 0x0600072B  slot 65535  RVA 0x032F7348
    internal static int Compare(Newtonsoft.Json.Linq.JTokenType valueType, object objA, object objB);
    // 0x0600072C  slot 65535  RVA 0x032F7D84
    private static int CompareFloat(object objA, object objB);
    // 0x0600072D  slot 11  RVA 0x032F7E94
    internal abstract Newtonsoft.Json.Linq.JToken CloneToken();
    // 0x0600072E  slot 65535  RVA 0x032E811C
    public static Newtonsoft.Json.Linq.JValue CreateComment(string value);
    // 0x0600072F  slot 65535  RVA 0x032E5F28
    public static Newtonsoft.Json.Linq.JValue CreateNull();
    // 0x06000730  slot 65535  RVA 0x032E817C
    public static Newtonsoft.Json.Linq.JValue CreateUndefined();
    // 0x06000731  slot 65535  RVA 0x032F6C30
    private static Newtonsoft.Json.Linq.JTokenType GetValueType(System.Nullable<Newtonsoft.Json.Linq.JTokenType> current, object value);
    // 0x06000732  slot 65535  RVA 0x032F7EF0
    private static Newtonsoft.Json.Linq.JTokenType GetStringValueType(System.Nullable<Newtonsoft.Json.Linq.JTokenType> current);
    // 0x06000733  slot 12  RVA 0x032F7F6C
    public virtual Newtonsoft.Json.Linq.JTokenType get_Type();
    // 0x06000734  slot 65535  RVA 0x032F7F74
    public object get_Value();
    // 0x06000735  slot 17  RVA 0x032F7F7C
    public virtual void WriteTo(Newtonsoft.Json.JsonWriter writer, Newtonsoft.Json.JsonConverter[] converters);
    // 0x06000736  slot 65535  RVA 0x032F87B0
    private static bool ValuesEquals(Newtonsoft.Json.Linq.JValue v1, Newtonsoft.Json.Linq.JValue v2);
    // 0x06000737  slot 19  RVA 0x032F8810
    public virtual sealed bool Equals(Newtonsoft.Json.Linq.JValue other);
    // 0x06000738  slot 0  RVA 0x032F8820
    public virtual bool Equals(object obj);
    // 0x06000739  slot 2  RVA 0x032F88BC
    public virtual int GetHashCode();
    // 0x0600073A  slot 3  RVA 0x032F88D4
    public virtual string ToString();
    // 0x0600073B  slot 38  RVA 0x032F8940
    public virtual sealed string ToString(System.IFormatProvider formatProvider);
    // 0x0600073C  slot 20  RVA 0x032F894C
    public virtual sealed string ToString(string format, System.IFormatProvider formatProvider);
    // 0x0600073D  slot 18  RVA 0x032F8A80
    protected virtual System.Dynamic.DynamicMetaObject GetMetaObject(System.Linq.Expressions.Expression parameter);
    // 0x0600073E  slot 21  RVA 0x032F8B30
    private virtual sealed int System.IComparable.CompareTo(object obj);
    // 0x0600073F  slot 22  RVA 0x032F8BEC
    public virtual sealed int CompareTo(Newtonsoft.Json.Linq.JValue obj);
    // 0x06000740  slot 23  RVA 0x032F8C1C
    private virtual sealed System.TypeCode System.IConvertible.GetTypeCode();
    // 0x06000741  slot 24  RVA 0x032F8CE4
    private virtual sealed bool System.IConvertible.ToBoolean(System.IFormatProvider provider);
    // 0x06000742  slot 25  RVA 0x032F8D44
    private virtual sealed char System.IConvertible.ToChar(System.IFormatProvider provider);
    // 0x06000743  slot 26  RVA 0x032F8DA4
    private virtual sealed sbyte System.IConvertible.ToSByte(System.IFormatProvider provider);
    // 0x06000744  slot 27  RVA 0x032F8E04
    private virtual sealed byte System.IConvertible.ToByte(System.IFormatProvider provider);
    // 0x06000745  slot 28  RVA 0x032F8E64
    private virtual sealed short System.IConvertible.ToInt16(System.IFormatProvider provider);
    // 0x06000746  slot 29  RVA 0x032F8EC4
    private virtual sealed ushort System.IConvertible.ToUInt16(System.IFormatProvider provider);
    // 0x06000747  slot 30  RVA 0x032F8F24
    private virtual sealed int System.IConvertible.ToInt32(System.IFormatProvider provider);
    // 0x06000748  slot 31  RVA 0x032F8F84
    private virtual sealed uint System.IConvertible.ToUInt32(System.IFormatProvider provider);
    // 0x06000749  slot 32  RVA 0x032F8FE4
    private virtual sealed long System.IConvertible.ToInt64(System.IFormatProvider provider);
    // 0x0600074A  slot 33  RVA 0x032F9044
    private virtual sealed ulong System.IConvertible.ToUInt64(System.IFormatProvider provider);
    // 0x0600074B  slot 34  RVA 0x032F90A4
    private virtual sealed float System.IConvertible.ToSingle(System.IFormatProvider provider);
    // 0x0600074C  slot 35  RVA 0x032F9104
    private virtual sealed double System.IConvertible.ToDouble(System.IFormatProvider provider);
    // 0x0600074D  slot 36  RVA 0x032F9164
    private virtual sealed System.Decimal System.IConvertible.ToDecimal(System.IFormatProvider provider);
    // 0x0600074E  slot 37  RVA 0x032F91C4
    private virtual sealed System.DateTime System.IConvertible.ToDateTime(System.IFormatProvider provider);
    // 0x0600074F  slot 39  RVA 0x032F9224
    private virtual sealed object System.IConvertible.ToType(System.Type conversionType, System.IFormatProvider provider);
    // 0x17000136
    public T HasValues { get; set; }
    // 0x17000137
    public ArrayType Type { get; set; }
    // 0x17000138
    public FieldType Value { get; set; }
  }
}

namespace Newtonsoft.Json.Linq
{
  // token 0x020000E4
  public sealed enum LineInfoHandling
  {
    // 0x04000338
    int value__;
    // 0x04000339
    Newtonsoft.Json.Linq.LineInfoHandling Ignore;
    // 0x0400033A
    Newtonsoft.Json.Linq.LineInfoHandling Load;
  }
}

namespace Newtonsoft.Json.Converters
{
  // token 0x020000E5
  public class BinaryConverter : Newtonsoft.Json.JsonConverter
  {
    // 0x0400033B
    Newtonsoft.Json.Utilities.ReflectionObject _reflectionObject;
    // 0x06000751  slot 4  RVA 0x02E25B28
    public virtual void WriteJson(Newtonsoft.Json.JsonWriter writer, object value, Newtonsoft.Json.JsonSerializer serializer);
    // 0x06000752  slot 65535  RVA 0x02E25B8C
    private byte[] GetByteArray(object value);
    // 0x06000753  slot 65535  RVA 0x02E25D98
    private static void EnsureReflectionObject(System.Type t);
    // 0x06000754  slot 5  RVA 0x02E25F5C
    public virtual object ReadJson(Newtonsoft.Json.JsonReader reader, System.Type objectType, object existingValue, Newtonsoft.Json.JsonSerializer serializer);
    // 0x06000755  slot 65535  RVA 0x02E26408
    private byte[] ReadByteArray(Newtonsoft.Json.JsonReader reader);
    // 0x06000756  slot 6  RVA 0x02E2668C
    public virtual bool CanConvert(System.Type objectType);
    // 0x06000757  slot 65535  RVA 0x02E267C4
    public void .ctor();
  }
}

namespace Newtonsoft.Json.Converters
{
  // token 0x020000E6
  public class BsonObjectIdConverter : Newtonsoft.Json.JsonConverter
  {
    // 0x06000758  slot 4  RVA 0x02E26A68
    public virtual void WriteJson(Newtonsoft.Json.JsonWriter writer, object value, Newtonsoft.Json.JsonSerializer serializer);
    // 0x06000759  slot 5  RVA 0x02E26C44
    public virtual object ReadJson(Newtonsoft.Json.JsonReader reader, System.Type objectType, object existingValue, Newtonsoft.Json.JsonSerializer serializer);
    // 0x0600075A  slot 6  RVA 0x02E26DF0
    public virtual bool CanConvert(System.Type objectType);
    // 0x0600075B  slot 65535  RVA 0x02E26E7C
    public void .ctor();
  }
}

namespace Newtonsoft.Json.Converters
{
  // token 0x020000E7
  public class DataSetConverter : Newtonsoft.Json.JsonConverter
  {
    // 0x0600075C  slot 4  RVA 0x02E2C64C
    public virtual void WriteJson(Newtonsoft.Json.JsonWriter writer, object value, Newtonsoft.Json.JsonSerializer serializer);
    // 0x0600075D  slot 5  RVA 0x02E2CAA0
    public virtual object ReadJson(Newtonsoft.Json.JsonReader reader, System.Type objectType, object existingValue, Newtonsoft.Json.JsonSerializer serializer);
    // 0x0600075E  slot 6  RVA 0x02E2CD9C
    public virtual bool CanConvert(System.Type valueType);
    // 0x0600075F  slot 65535  RVA 0x02E2CE34
    public void .ctor();
  }
}

namespace Newtonsoft.Json.Converters
{
  // token 0x020000E8
  public class DataTableConverter : Newtonsoft.Json.JsonConverter
  {
    // 0x06000760  slot 4  RVA 0x02E2CE3C
    public virtual void WriteJson(Newtonsoft.Json.JsonWriter writer, object value, Newtonsoft.Json.JsonSerializer serializer);
    // 0x06000761  slot 5  RVA 0x02E2D5B4
    public virtual object ReadJson(Newtonsoft.Json.JsonReader reader, System.Type objectType, object existingValue, Newtonsoft.Json.JsonSerializer serializer);
    // 0x06000762  slot 65535  RVA 0x02E2D8D4
    private static void CreateRow(Newtonsoft.Json.JsonReader reader, System.Data.DataTable dt, Newtonsoft.Json.JsonSerializer serializer);
    // 0x06000763  slot 65535  RVA 0x02E2DDE4
    private static System.Type GetColumnDataType(Newtonsoft.Json.JsonReader reader);
    // 0x06000764  slot 6  RVA 0x02E2DFE0
    public virtual bool CanConvert(System.Type valueType);
    // 0x06000765  slot 65535  RVA 0x02E2CA88
    public void .ctor();
  }
}

  // token 0x020000EA
  internal class Union
  {
    // 0x0400033E
    Newtonsoft.Json.Utilities.FSharpFunction TagReader;
    // 0x0400033F
    System.Collections.Generic.List<UnionCase> Cases;
    // 0x0600076D  slot 65535  RVA 0x0432414C
    public void .ctor(Newtonsoft.Json.Utilities.FSharpFunction tagReader, System.Collections.Generic.List<UnionCase> cases);
  }

  // token 0x020000EB
  internal class UnionCase
  {
    // 0x04000340
    int Tag;
    // 0x04000341
    string Name;
    // 0x04000342
    System.Reflection.PropertyInfo[] Fields;
    // 0x04000343
    Newtonsoft.Json.Utilities.FSharpFunction FieldReader;
    // 0x04000344
    Newtonsoft.Json.Utilities.FSharpFunction Constructor;
    // 0x0600076E  slot 65535  RVA 0x04324184
    public void .ctor(int tag, string name, System.Reflection.PropertyInfo[] fields, Newtonsoft.Json.Utilities.FSharpFunction fieldReader, Newtonsoft.Json.Utilities.FSharpFunction constructor);
  }

  // token 0x020000EC
  private sealed class <>c__DisplayClass8_0
  {
    // 0x04000345
    int tag;
    // 0x0600076F  slot 65535  RVA 0x043240F4
    public void .ctor();
    // 0x06000770  slot 65535  RVA 0x043240FC
    internal bool <WriteJson>b__0(UnionCase c);
  }

  // token 0x020000ED
  private sealed class <>c__DisplayClass9_0
  {
    // 0x04000346
    string caseName;
    // 0x04000347
    System.Func<UnionCase, bool> <>9__0;
    // 0x06000771  slot 65535  RVA 0x04324120
    public void .ctor();
    // 0x06000772  slot 65535  RVA 0x04324128
    internal bool <ReadJson>b__0(UnionCase c);
  }

namespace Newtonsoft.Json.Converters
{
  // token 0x020000E9
  public class DiscriminatedUnionConverter : Newtonsoft.Json.JsonConverter
  {
    // 0x0400033C
    Newtonsoft.Json.Utilities.ThreadSafeStore<System.Type, Union> UnionCache;
    // 0x0400033D
    Newtonsoft.Json.Utilities.ThreadSafeStore<System.Type, System.Type> UnionTypeLookupCache;
    // 0x06000766  slot 65535  RVA 0x02E3AA1C
    private static System.Type CreateUnionTypeLookup(System.Type t);
    // 0x06000767  slot 65535  RVA 0x02E3AC5C
    private static Union CreateUnion(System.Type t);
    // 0x06000768  slot 4  RVA 0x02E3B468
    public virtual void WriteJson(Newtonsoft.Json.JsonWriter writer, object value, Newtonsoft.Json.JsonSerializer serializer);
    // 0x06000769  slot 5  RVA 0x02E3B9A4
    public virtual object ReadJson(Newtonsoft.Json.JsonReader reader, System.Type objectType, object existingValue, Newtonsoft.Json.JsonSerializer serializer);
    // 0x0600076A  slot 6  RVA 0x02E3C0CC
    public virtual bool CanConvert(System.Type objectType);
    // 0x0600076B  slot 65535  RVA 0x02E397B8
    public void .ctor();
    // 0x0600076C  slot 65535  RVA 0x02E3C528
    private static void .cctor();
  }
}

namespace Newtonsoft.Json.Converters
{
  // token 0x020000EE
  public class EntityKeyMemberConverter : Newtonsoft.Json.JsonConverter
  {
    // 0x04000348
    Newtonsoft.Json.Utilities.ReflectionObject _reflectionObject;
    // 0x06000773  slot 4  RVA 0x02E3C7B8
    public virtual void WriteJson(Newtonsoft.Json.JsonWriter writer, object value, Newtonsoft.Json.JsonSerializer serializer);
    // 0x06000774  slot 65535  RVA 0x02E3CC68
    private static void ReadAndAssertProperty(Newtonsoft.Json.JsonReader reader, string propertyName);
    // 0x06000775  slot 5  RVA 0x02E3CD80
    public virtual object ReadJson(Newtonsoft.Json.JsonReader reader, System.Type objectType, object existingValue, Newtonsoft.Json.JsonSerializer serializer);
    // 0x06000776  slot 65535  RVA 0x02E3CB30
    private static void EnsureReflectionObject(System.Type objectType);
    // 0x06000777  slot 6  RVA 0x02E3D088
    public virtual bool CanConvert(System.Type objectType);
    // 0x06000778  slot 65535  RVA 0x02E397A8
    public void .ctor();
  }
}

namespace Newtonsoft.Json.Converters
{
  // token 0x020000EF
  public class ExpandoObjectConverter : Newtonsoft.Json.JsonConverter
  {
    // 0x06000779  slot 4  RVA 0x02E3EA90
    public virtual void WriteJson(Newtonsoft.Json.JsonWriter writer, object value, Newtonsoft.Json.JsonSerializer serializer);
    // 0x0600077A  slot 5  RVA 0x02E3EA94
    public virtual object ReadJson(Newtonsoft.Json.JsonReader reader, System.Type objectType, object existingValue, Newtonsoft.Json.JsonSerializer serializer);
    // 0x0600077B  slot 65535  RVA 0x02E3EA98
    private object ReadValue(Newtonsoft.Json.JsonReader reader);
    // 0x0600077C  slot 65535  RVA 0x02E3EDE8
    private object ReadList(Newtonsoft.Json.JsonReader reader);
    // 0x0600077D  slot 65535  RVA 0x02E3EC20
    private object ReadObject(Newtonsoft.Json.JsonReader reader);
    // 0x0600077E  slot 6  RVA 0x02E3EF84
    public virtual bool CanConvert(System.Type objectType);
    // 0x0600077F  slot 8  RVA 0x02E3F010
    public virtual bool get_CanWrite();
    // 0x06000780  slot 65535  RVA 0x02E397B0
    public void .ctor();
    // 0x17000139
    public T CanWrite { get; set; }
  }
}

namespace Newtonsoft.Json.Converters
{
  // token 0x020000F0
  public class KeyValuePairConverter : Newtonsoft.Json.JsonConverter
  {
    // 0x04000349
    Newtonsoft.Json.Utilities.ThreadSafeStore<System.Type, Newtonsoft.Json.Utilities.ReflectionObject> ReflectionObjectPerType;
    // 0x06000781  slot 65535  RVA 0x03E1D4E0
    private static Newtonsoft.Json.Utilities.ReflectionObject InitializeReflectionObject(System.Type t);
    // 0x06000782  slot 4  RVA 0x03E1E07C
    public virtual void WriteJson(Newtonsoft.Json.JsonWriter writer, object value, Newtonsoft.Json.JsonSerializer serializer);
    // 0x06000783  slot 5  RVA 0x03E1E394
    public virtual object ReadJson(Newtonsoft.Json.JsonReader reader, System.Type objectType, object existingValue, Newtonsoft.Json.JsonSerializer serializer);
    // 0x06000784  slot 6  RVA 0x03E1E96C
    public virtual bool CanConvert(System.Type objectType);
    // 0x06000785  slot 65535  RVA 0x03E1EA94
    public void .ctor();
    // 0x06000786  slot 65535  RVA 0x03E1EA9C
    private static void .cctor();
  }
}

namespace Newtonsoft.Json.Converters
{
  // token 0x020000F1
  public class RegexConverter : Newtonsoft.Json.JsonConverter
  {
    // 0x06000787  slot 4  RVA 0x04311EA0
    public virtual void WriteJson(Newtonsoft.Json.JsonWriter writer, object value, Newtonsoft.Json.JsonSerializer serializer);
    // 0x06000788  slot 65535  RVA 0x043122D8
    private bool HasFlag(System.Text.RegularExpressions.RegexOptions options, System.Text.RegularExpressions.RegexOptions flag);
    // 0x06000789  slot 65535  RVA 0x04311FD4
    private void WriteBson(Newtonsoft.Json.Bson.BsonWriter writer, System.Text.RegularExpressions.Regex regex);
    // 0x0600078A  slot 65535  RVA 0x04312118
    private void WriteJson(Newtonsoft.Json.JsonWriter writer, System.Text.RegularExpressions.Regex regex, Newtonsoft.Json.JsonSerializer serializer);
    // 0x0600078B  slot 5  RVA 0x043122E4
    public virtual object ReadJson(Newtonsoft.Json.JsonReader reader, System.Type objectType, object existingValue, Newtonsoft.Json.JsonSerializer serializer);
    // 0x0600078C  slot 65535  RVA 0x04312600
    private object ReadRegexString(Newtonsoft.Json.JsonReader reader);
    // 0x0600078D  slot 65535  RVA 0x04312390
    private System.Text.RegularExpressions.Regex ReadRegexObject(Newtonsoft.Json.JsonReader reader, Newtonsoft.Json.JsonSerializer serializer);
    // 0x0600078E  slot 6  RVA 0x04312768
    public virtual bool CanConvert(System.Type objectType);
    // 0x0600078F  slot 65535  RVA 0x043127E8
    private bool IsRegex(System.Type objectType);
    // 0x06000790  slot 65535  RVA 0x04312874
    public void .ctor();
  }
}

namespace Newtonsoft.Json.Converters
{
  // token 0x020000F2
  internal class XmlDocumentWrapper : Newtonsoft.Json.Converters.XmlNodeWrapper
  {
    // 0x0400034A
    System.Xml.XmlDocument _document;
    // 0x06000791  slot 65535  RVA 0x043196AC
    public void .ctor(System.Xml.XmlDocument document);
    // 0x06000792  slot 15  RVA 0x043196DC
    public virtual sealed Newtonsoft.Json.Converters.IXmlNode CreateComment(string data);
    // 0x06000793  slot 16  RVA 0x04319770
    public virtual sealed Newtonsoft.Json.Converters.IXmlNode CreateTextNode(string text);
    // 0x06000794  slot 17  RVA 0x04319804
    public virtual sealed Newtonsoft.Json.Converters.IXmlNode CreateCDataSection(string data);
    // 0x06000795  slot 18  RVA 0x04319898
    public virtual sealed Newtonsoft.Json.Converters.IXmlNode CreateWhitespace(string text);
    // 0x06000796  slot 19  RVA 0x0431992C
    public virtual sealed Newtonsoft.Json.Converters.IXmlNode CreateSignificantWhitespace(string text);
    // 0x06000797  slot 20  RVA 0x043199C0
    public virtual sealed Newtonsoft.Json.Converters.IXmlNode CreateXmlDeclaration(string version, string encoding, string standalone);
    // 0x06000798  slot 21  RVA 0x04319A70
    public virtual sealed Newtonsoft.Json.Converters.IXmlNode CreateXmlDocumentType(string name, string publicId, string systemId, string internalSubset);
    // 0x06000799  slot 22  RVA 0x04319B24
    public virtual sealed Newtonsoft.Json.Converters.IXmlNode CreateProcessingInstruction(string target, string data);
    // 0x0600079A  slot 23  RVA 0x04319BC0
    public virtual sealed Newtonsoft.Json.Converters.IXmlElement CreateElement(string elementName);
    // 0x0600079B  slot 24  RVA 0x04319C80
    public virtual sealed Newtonsoft.Json.Converters.IXmlElement CreateElement(string qualifiedName, string namespaceUri);
    // 0x0600079C  slot 25  RVA 0x04319D18
    public virtual sealed Newtonsoft.Json.Converters.IXmlNode CreateAttribute(string name, string value);
    // 0x0600079D  slot 26  RVA 0x04319DE4
    public virtual sealed Newtonsoft.Json.Converters.IXmlNode CreateAttribute(string qualifiedName, string namespaceUri, string value);
    // 0x0600079E  slot 27  RVA 0x04319EA0
    public virtual sealed Newtonsoft.Json.Converters.IXmlElement get_DocumentElement();
    // 0x1700013A
    public ArrayType DocumentElement { get; set; }
  }
}

namespace Newtonsoft.Json.Converters
{
  // token 0x020000F3
  internal class XmlElementWrapper : Newtonsoft.Json.Converters.XmlNodeWrapper
  {
    // 0x0400034B
    System.Xml.XmlElement _element;
    // 0x0600079F  slot 65535  RVA 0x04319C50
    public void .ctor(System.Xml.XmlElement element);
    // 0x060007A0  slot 15  RVA 0x04319F3C
    public virtual sealed void SetAttributeNode(Newtonsoft.Json.Converters.IXmlNode attribute);
    // 0x060007A1  slot 16  RVA 0x0431A030
    public virtual sealed string GetPrefixOfNamespace(string namespaceUri);
    // 0x060007A2  slot 17  RVA 0x0431A054
    public virtual sealed bool get_IsEmpty();
    // 0x1700013B
    public T IsEmpty { get; set; }
  }
}

namespace Newtonsoft.Json.Converters
{
  // token 0x020000F4
  internal class XmlDeclarationWrapper : Newtonsoft.Json.Converters.XmlNodeWrapper
  {
    // 0x0400034C
    System.Xml.XmlDeclaration _declaration;
    // 0x060007A3  slot 65535  RVA 0x04319514
    public void .ctor(System.Xml.XmlDeclaration declaration);
    // 0x060007A4  slot 15  RVA 0x04319570
    public virtual sealed string get_Version();
    // 0x060007A5  slot 16  RVA 0x0431958C
    public virtual sealed string get_Encoding();
    // 0x060007A6  slot 17  RVA 0x043195A8
    public virtual sealed string get_Standalone();
    // 0x1700013C
    public T Version { get; set; }
    // 0x1700013D
    public T Encoding { get; set; }
    // 0x1700013E
    public T Standalone { get; set; }
  }
}

namespace Newtonsoft.Json.Converters
{
  // token 0x020000F5
  internal class XmlDocumentTypeWrapper : Newtonsoft.Json.Converters.XmlNodeWrapper
  {
    // 0x0400034D
    System.Xml.XmlDocumentType _documentType;
    // 0x060007A7  slot 65535  RVA 0x043195C4
    public void .ctor(System.Xml.XmlDocumentType documentType);
    // 0x060007A8  slot 15  RVA 0x043195F4
    public virtual sealed string get_Name();
    // 0x060007A9  slot 16  RVA 0x04319614
    public virtual sealed string get_System();
    // 0x060007AA  slot 17  RVA 0x04319630
    public virtual sealed string get_Public();
    // 0x060007AB  slot 18  RVA 0x0431964C
    public virtual sealed string get_InternalSubset();
    // 0x060007AC  slot 13  RVA 0x04319668
    public virtual string get_LocalName();
    // 0x1700013F
    public T Name { get; set; }
    // 0x17000140
    public T System { get; set; }
    // 0x17000141
    public T Public { get; set; }
    // 0x17000142
    public T InternalSubset { get; set; }
    // 0x17000143
    public T LocalName { get; set; }
  }
}

namespace Newtonsoft.Json.Converters
{
  // token 0x020000F6
  internal class XmlNodeWrapper
  {
    // 0x0400034E
    System.Xml.XmlNode _node;
    // 0x0400034F
    System.Collections.Generic.List<Newtonsoft.Json.Converters.IXmlNode> _childNodes;
    // 0x04000350
    System.Collections.Generic.List<Newtonsoft.Json.Converters.IXmlNode> _attributes;
    // 0x060007AD  slot 65535  RVA 0x04319544
    public void .ctor(System.Xml.XmlNode node);
    // 0x060007AE  slot 12  RVA 0x043227A0
    public virtual sealed object get_WrappedNode();
    // 0x060007AF  slot 4  RVA 0x043227A8
    public virtual sealed System.Xml.XmlNodeType get_NodeType();
    // 0x060007B0  slot 13  RVA 0x043227C8
    public virtual string get_LocalName();
    // 0x060007B1  slot 6  RVA 0x043227EC
    public virtual sealed System.Collections.Generic.List<Newtonsoft.Json.Converters.IXmlNode> get_ChildNodes();
    // 0x060007B2  slot 65535  RVA 0x0431C24C
    internal static Newtonsoft.Json.Converters.IXmlNode WrapNode(System.Xml.XmlNode node);
    // 0x060007B3  slot 7  RVA 0x04322B9C
    public virtual sealed System.Collections.Generic.List<Newtonsoft.Json.Converters.IXmlNode> get_Attributes();
    // 0x060007B4  slot 65535  RVA 0x04322F44
    private bool get_HasAttributes();
    // 0x060007B5  slot 8  RVA 0x04322FF8
    public virtual sealed Newtonsoft.Json.Converters.IXmlNode get_ParentNode();
    // 0x060007B6  slot 9  RVA 0x04323098
    public virtual sealed string get_Value();
    // 0x060007B7  slot 14  RVA 0x04319DC4
    public virtual sealed void set_Value(string value);
    // 0x060007B8  slot 10  RVA 0x043230B8
    public virtual sealed Newtonsoft.Json.Converters.IXmlNode AppendChild(Newtonsoft.Json.Converters.IXmlNode newChild);
    // 0x060007B9  slot 11  RVA 0x04323168
    public virtual sealed string get_NamespaceUri();
    // 0x17000144
    public T WrappedNode { get; set; }
    // 0x17000145
    public T NodeType { get; set; }
    // 0x17000146
    public T LocalName { get; set; }
    // 0x17000147
    public T ChildNodes { get; set; }
    // 0x17000148
    public T Attributes { get; set; }
    // 0x17000149
    public T HasAttributes { get; set; }
    // 0x1700014A
    public T ParentNode { get; set; }
    // 0x1700014B
    public T Value { get; set; }
    // 0x1700014C
    public TProcessor NamespaceUri { get; set; }
  }
}

namespace Newtonsoft.Json.Converters
{
  // token 0x020000F7
  internal interface IXmlDocument
  {
    // 0x060007BA  slot 0  no body
    public virtual Newtonsoft.Json.Converters.IXmlNode CreateComment(string text);
    // 0x060007BB  slot 1  no body
    public virtual Newtonsoft.Json.Converters.IXmlNode CreateTextNode(string text);
    // 0x060007BC  slot 2  no body
    public virtual Newtonsoft.Json.Converters.IXmlNode CreateCDataSection(string data);
    // 0x060007BD  slot 3  no body
    public virtual Newtonsoft.Json.Converters.IXmlNode CreateWhitespace(string text);
    // 0x060007BE  slot 4  no body
    public virtual Newtonsoft.Json.Converters.IXmlNode CreateSignificantWhitespace(string text);
    // 0x060007BF  slot 5  no body
    public virtual Newtonsoft.Json.Converters.IXmlNode CreateXmlDeclaration(string version, string encoding, string standalone);
    // 0x060007C0  slot 6  no body
    public virtual Newtonsoft.Json.Converters.IXmlNode CreateXmlDocumentType(string name, string publicId, string systemId, string internalSubset);
    // 0x060007C1  slot 7  no body
    public virtual Newtonsoft.Json.Converters.IXmlNode CreateProcessingInstruction(string target, string data);
    // 0x060007C2  slot 8  no body
    public virtual Newtonsoft.Json.Converters.IXmlElement CreateElement(string elementName);
    // 0x060007C3  slot 9  no body
    public virtual Newtonsoft.Json.Converters.IXmlElement CreateElement(string qualifiedName, string namespaceUri);
    // 0x060007C4  slot 10  no body
    public virtual Newtonsoft.Json.Converters.IXmlNode CreateAttribute(string name, string value);
    // 0x060007C5  slot 11  no body
    public virtual Newtonsoft.Json.Converters.IXmlNode CreateAttribute(string qualifiedName, string namespaceUri, string value);
    // 0x060007C6  slot 12  no body
    public virtual Newtonsoft.Json.Converters.IXmlElement get_DocumentElement();
    // 0x1700014D
    public TProcessor DocumentElement { get; set; }
  }
}

namespace Newtonsoft.Json.Converters
{
  // token 0x020000F8
  internal interface IXmlDeclaration
  {
    // 0x060007C7  slot 0  no body
    public virtual string get_Version();
    // 0x060007C8  slot 1  no body
    public virtual string get_Encoding();
    // 0x060007C9  slot 2  no body
    public virtual string get_Standalone();
    // 0x1700014E
    public T Version { get; set; }
    // 0x1700014F
    public T Encoding { get; set; }
    // 0x17000150
    public T Standalone { get; set; }
  }
}

namespace Newtonsoft.Json.Converters
{
  // token 0x020000F9
  internal interface IXmlDocumentType
  {
    // 0x060007CA  slot 0  no body
    public virtual string get_Name();
    // 0x060007CB  slot 1  no body
    public virtual string get_System();
    // 0x060007CC  slot 2  no body
    public virtual string get_Public();
    // 0x060007CD  slot 3  no body
    public virtual string get_InternalSubset();
    // 0x17000151
    public T Name { get; set; }
    // 0x17000152
    public T System { get; set; }
    // 0x17000153
    public T Public { get; set; }
    // 0x17000154
    public T InternalSubset { get; set; }
  }
}

namespace Newtonsoft.Json.Converters
{
  // token 0x020000FA
  internal interface IXmlElement
  {
    // 0x060007CE  slot 0  no body
    public virtual void SetAttributeNode(Newtonsoft.Json.Converters.IXmlNode attribute);
    // 0x060007CF  slot 1  no body
    public virtual string GetPrefixOfNamespace(string namespaceUri);
    // 0x060007D0  slot 2  no body
    public virtual bool get_IsEmpty();
    // 0x17000155
    public T IsEmpty { get; set; }
  }
}

namespace Newtonsoft.Json.Converters
{
  // token 0x020000FB
  internal interface IXmlNode
  {
    // 0x060007D1  slot 0  no body
    public virtual System.Xml.XmlNodeType get_NodeType();
    // 0x060007D2  slot 1  no body
    public virtual string get_LocalName();
    // 0x060007D3  slot 2  no body
    public virtual System.Collections.Generic.List<Newtonsoft.Json.Converters.IXmlNode> get_ChildNodes();
    // 0x060007D4  slot 3  no body
    public virtual System.Collections.Generic.List<Newtonsoft.Json.Converters.IXmlNode> get_Attributes();
    // 0x060007D5  slot 4  no body
    public virtual Newtonsoft.Json.Converters.IXmlNode get_ParentNode();
    // 0x060007D6  slot 5  no body
    public virtual string get_Value();
    // 0x060007D7  slot 6  no body
    public virtual Newtonsoft.Json.Converters.IXmlNode AppendChild(Newtonsoft.Json.Converters.IXmlNode newChild);
    // 0x060007D8  slot 7  no body
    public virtual string get_NamespaceUri();
    // 0x060007D9  slot 8  no body
    public virtual object get_WrappedNode();
    // 0x17000156
    public T NodeType { get; set; }
    // 0x17000157
    public T LocalName { get; set; }
    // 0x17000158
    public T ChildNodes { get; set; }
    // 0x17000159
    public T Attributes { get; set; }
    // 0x1700015A
    public T ParentNode { get; set; }
    // 0x1700015B
    public T Value { get; set; }
    // 0x1700015C
    public T NamespaceUri { get; set; }
    // 0x1700015D
    public T WrappedNode { get; set; }
  }
}

namespace Newtonsoft.Json.Converters
{
  // token 0x020000FC
  internal class XDeclarationWrapper : Newtonsoft.Json.Converters.XObjectWrapper
  {
    // 0x04000351
    System.Xml.Linq.XDeclaration <Declaration>k__BackingField;
    // 0x060007DA  slot 65535  RVA 0x04317A68
    internal System.Xml.Linq.XDeclaration get_Declaration();
    // 0x060007DB  slot 65535  RVA 0x04317A70
    public void .ctor(System.Xml.Linq.XDeclaration declaration);
    // 0x060007DC  slot 13  RVA 0x04317A9C
    public virtual System.Xml.XmlNodeType get_NodeType();
    // 0x060007DD  slot 21  RVA 0x04317AA4
    public virtual sealed string get_Version();
    // 0x060007DE  slot 22  RVA 0x04317AC0
    public virtual sealed string get_Encoding();
    // 0x060007DF  slot 23  RVA 0x04317ADC
    public virtual sealed string get_Standalone();
    // 0x1700015E
    public T Declaration { get; set; }
    // 0x1700015F
    public T NodeType { get; set; }
    // 0x17000160
    public T Version { get; set; }
    // 0x17000161
    public T Encoding { get; set; }
    // 0x17000162
    public T Standalone { get; set; }
  }
}

namespace Newtonsoft.Json.Converters
{
  // token 0x020000FD
  internal class XDocumentTypeWrapper : Newtonsoft.Json.Converters.XObjectWrapper
  {
    // 0x04000352
    System.Xml.Linq.XDocumentType _documentType;
    // 0x060007E0  slot 65535  RVA 0x04317958
    public void .ctor(System.Xml.Linq.XDocumentType documentType);
    // 0x060007E1  slot 21  RVA 0x04317AF8
    public virtual sealed string get_Name();
    // 0x060007E2  slot 22  RVA 0x04317B14
    public virtual sealed string get_System();
    // 0x060007E3  slot 23  RVA 0x04317B30
    public virtual sealed string get_Public();
    // 0x060007E4  slot 24  RVA 0x04317B4C
    public virtual sealed string get_InternalSubset();
    // 0x060007E5  slot 14  RVA 0x04317B68
    public virtual string get_LocalName();
    // 0x17000163
    public T Name { get; set; }
    // 0x17000164
    public T System { get; set; }
    // 0x17000165
    public T Public { get; set; }
    // 0x17000166
    public T InternalSubset { get; set; }
    // 0x17000167
    public T LocalName { get; set; }
  }
}

namespace Newtonsoft.Json.Converters
{
  // token 0x020000FE
  internal class XDocumentWrapper : Newtonsoft.Json.Converters.XContainerWrapper
  {
    // 0x060007E6  slot 65535  RVA 0x04317BAC
    private System.Xml.Linq.XDocument get_Document();
    // 0x060007E7  slot 65535  RVA 0x043178A8
    public void .ctor(System.Xml.Linq.XDocument document);
    // 0x060007E8  slot 15  RVA 0x04317C28
    public virtual System.Collections.Generic.List<Newtonsoft.Json.Converters.IXmlNode> get_ChildNodes();
    // 0x060007E9  slot 21  RVA 0x04317D98
    protected virtual bool get_HasChildNodes();
    // 0x060007EA  slot 22  RVA 0x04317DE0
    public virtual sealed Newtonsoft.Json.Converters.IXmlNode CreateComment(string text);
    // 0x060007EB  slot 23  RVA 0x04317E6C
    public virtual sealed Newtonsoft.Json.Converters.IXmlNode CreateTextNode(string text);
    // 0x060007EC  slot 24  RVA 0x04317EF8
    public virtual sealed Newtonsoft.Json.Converters.IXmlNode CreateCDataSection(string data);
    // 0x060007ED  slot 25  RVA 0x04317F84
    public virtual sealed Newtonsoft.Json.Converters.IXmlNode CreateWhitespace(string text);
    // 0x060007EE  slot 26  RVA 0x04318010
    public virtual sealed Newtonsoft.Json.Converters.IXmlNode CreateSignificantWhitespace(string text);
    // 0x060007EF  slot 27  RVA 0x0431809C
    public virtual sealed Newtonsoft.Json.Converters.IXmlNode CreateXmlDeclaration(string version, string encoding, string standalone);
    // 0x060007F0  slot 28  RVA 0x04318140
    public virtual sealed Newtonsoft.Json.Converters.IXmlNode CreateXmlDocumentType(string name, string publicId, string systemId, string internalSubset);
    // 0x060007F1  slot 29  RVA 0x043181F4
    public virtual sealed Newtonsoft.Json.Converters.IXmlNode CreateProcessingInstruction(string target, string data);
    // 0x060007F2  slot 30  RVA 0x04318290
    public virtual sealed Newtonsoft.Json.Converters.IXmlElement CreateElement(string elementName);
    // 0x060007F3  slot 31  RVA 0x04318330
    public virtual sealed Newtonsoft.Json.Converters.IXmlElement CreateElement(string qualifiedName, string namespaceUri);
    // 0x060007F4  slot 32  RVA 0x043183E8
    public virtual sealed Newtonsoft.Json.Converters.IXmlNode CreateAttribute(string name, string value);
    // 0x060007F5  slot 33  RVA 0x04318498
    public virtual sealed Newtonsoft.Json.Converters.IXmlNode CreateAttribute(string qualifiedName, string namespaceUri, string value);
    // 0x060007F6  slot 34  RVA 0x04318558
    public virtual sealed Newtonsoft.Json.Converters.IXmlElement get_DocumentElement();
    // 0x060007F7  slot 19  RVA 0x043185F8
    public virtual Newtonsoft.Json.Converters.IXmlNode AppendChild(Newtonsoft.Json.Converters.IXmlNode newChild);
    // 0x17000168
    public T Document { get; set; }
    // 0x17000169
    public T ChildNodes { get; set; }
    // 0x1700016A
    public T HasChildNodes { get; set; }
    // 0x1700016B
    public ReturnType DocumentElement { get; set; }
  }
}

namespace Newtonsoft.Json.Converters
{
  // token 0x020000FF
  internal class XTextWrapper : Newtonsoft.Json.Converters.XObjectWrapper
  {
    // 0x060007F8  slot 65535  RVA 0x04319424
    private System.Xml.Linq.XText get_Text();
    // 0x060007F9  slot 65535  RVA 0x0431792C
    public void .ctor(System.Xml.Linq.XText text);
    // 0x060007FA  slot 18  RVA 0x043194A0
    public virtual string get_Value();
    // 0x060007FB  slot 17  RVA 0x043194C0
    public virtual Newtonsoft.Json.Converters.IXmlNode get_ParentNode();
    // 0x1700016C
    public T Text { get; set; }
    // 0x1700016D
    public T Value { get; set; }
    // 0x1700016E
    public T ParentNode { get; set; }
  }
}

namespace Newtonsoft.Json.Converters
{
  // token 0x02000100
  internal class XCommentWrapper : Newtonsoft.Json.Converters.XObjectWrapper
  {
    // 0x060007FC  slot 65535  RVA 0x043172C4
    private System.Xml.Linq.XComment get_Text();
    // 0x060007FD  slot 65535  RVA 0x04317340
    public void .ctor(System.Xml.Linq.XComment text);
    // 0x060007FE  slot 18  RVA 0x0431736C
    public virtual string get_Value();
    // 0x060007FF  slot 17  RVA 0x0431738C
    public virtual Newtonsoft.Json.Converters.IXmlNode get_ParentNode();
    // 0x1700016F
    public T Text { get; set; }
    // 0x17000170
    public T Value { get; set; }
    // 0x17000171
    public T ParentNode { get; set; }
  }
}

namespace Newtonsoft.Json.Converters
{
  // token 0x02000101
  internal class XProcessingInstructionWrapper : Newtonsoft.Json.Converters.XObjectWrapper
  {
    // 0x06000800  slot 65535  RVA 0x04319368
    private System.Xml.Linq.XProcessingInstruction get_ProcessingInstruction();
    // 0x06000801  slot 65535  RVA 0x04317900
    public void .ctor(System.Xml.Linq.XProcessingInstruction processingInstruction);
    // 0x06000802  slot 14  RVA 0x043193E4
    public virtual string get_LocalName();
    // 0x06000803  slot 18  RVA 0x04319404
    public virtual string get_Value();
    // 0x17000172
    public T ProcessingInstruction { get; set; }
    // 0x17000173
    public T LocalName { get; set; }
    // 0x17000174
    public T Value { get; set; }
  }
}

namespace Newtonsoft.Json.Converters
{
  // token 0x02000102
  internal class XContainerWrapper : Newtonsoft.Json.Converters.XObjectWrapper
  {
    // 0x04000353
    System.Collections.Generic.List<Newtonsoft.Json.Converters.IXmlNode> _childNodes;
    // 0x06000804  slot 65535  RVA 0x043173E0
    private System.Xml.Linq.XContainer get_Container();
    // 0x06000805  slot 65535  RVA 0x0431745C
    public void .ctor(System.Xml.Linq.XContainer container);
    // 0x06000806  slot 15  RVA 0x04317488
    public virtual System.Collections.Generic.List<Newtonsoft.Json.Converters.IXmlNode> get_ChildNodes();
    // 0x06000807  slot 21  RVA 0x04317828
    protected virtual bool get_HasChildNodes();
    // 0x06000808  slot 17  RVA 0x04317854
    public virtual Newtonsoft.Json.Converters.IXmlNode get_ParentNode();
    // 0x06000809  slot 65535  RVA 0x04316FB8
    internal static Newtonsoft.Json.Converters.IXmlNode WrapNode(System.Xml.Linq.XObject node);
    // 0x0600080A  slot 19  RVA 0x04317984
    public virtual Newtonsoft.Json.Converters.IXmlNode AppendChild(Newtonsoft.Json.Converters.IXmlNode newChild);
    // 0x17000175
    public T Container { get; set; }
    // 0x17000176
    public T ChildNodes { get; set; }
    // 0x17000177
    public T HasChildNodes { get; set; }
    // 0x17000178
    public T ParentNode { get; set; }
  }
}

namespace Newtonsoft.Json.Converters
{
  // token 0x02000103
  internal class XObjectWrapper
  {
    // 0x04000354
    System.Xml.Linq.XObject _xmlObject;
    // 0x0600080B  slot 65535  RVA 0x04316EC8
    public void .ctor(System.Xml.Linq.XObject xmlObject);
    // 0x0600080C  slot 12  RVA 0x04319220
    public virtual sealed object get_WrappedNode();
    // 0x0600080D  slot 13  RVA 0x04319228
    public virtual System.Xml.XmlNodeType get_NodeType();
    // 0x0600080E  slot 14  RVA 0x04319240
    public virtual string get_LocalName();
    // 0x0600080F  slot 15  RVA 0x04319248
    public virtual System.Collections.Generic.List<Newtonsoft.Json.Converters.IXmlNode> get_ChildNodes();
    // 0x06000810  slot 16  RVA 0x043192AC
    public virtual System.Collections.Generic.List<Newtonsoft.Json.Converters.IXmlNode> get_Attributes();
    // 0x06000811  slot 17  RVA 0x04319310
    public virtual Newtonsoft.Json.Converters.IXmlNode get_ParentNode();
    // 0x06000812  slot 18  RVA 0x04319318
    public virtual string get_Value();
    // 0x06000813  slot 19  RVA 0x04319320
    public virtual Newtonsoft.Json.Converters.IXmlNode AppendChild(Newtonsoft.Json.Converters.IXmlNode newChild);
    // 0x06000814  slot 20  RVA 0x04319360
    public virtual string get_NamespaceUri();
    // 0x17000179
    public T WrappedNode { get; set; }
    // 0x1700017A
    public T NodeType { get; set; }
    // 0x1700017B
    public T LocalName { get; set; }
    // 0x1700017C
    public T ChildNodes { get; set; }
    // 0x1700017D
    public T Attributes { get; set; }
    // 0x1700017E
    public T ParentNode { get; set; }
    // 0x1700017F
    public T Value { get; set; }
    // 0x17000180
    public T NamespaceUri { get; set; }
  }
}

namespace Newtonsoft.Json.Converters
{
  // token 0x02000104
  internal class XAttributeWrapper : Newtonsoft.Json.Converters.XObjectWrapper
  {
    // 0x06000815  slot 65535  RVA 0x04316E20
    private System.Xml.Linq.XAttribute get_Attribute();
    // 0x06000816  slot 65535  RVA 0x04316E9C
    public void .ctor(System.Xml.Linq.XAttribute attribute);
    // 0x06000817  slot 18  RVA 0x04316EF4
    public virtual string get_Value();
    // 0x06000818  slot 14  RVA 0x04316F14
    public virtual string get_LocalName();
    // 0x06000819  slot 20  RVA 0x04316F3C
    public virtual string get_NamespaceUri();
    // 0x0600081A  slot 17  RVA 0x04316F64
    public virtual Newtonsoft.Json.Converters.IXmlNode get_ParentNode();
    // 0x17000181
    public T Attribute { get; set; }
    // 0x17000182
    public T Value { get; set; }
    // 0x17000183
    public T LocalName { get; set; }
    // 0x17000184
    public T NamespaceUri { get; set; }
    // 0x17000185
    public T ParentNode { get; set; }
  }
}

namespace Newtonsoft.Json.Converters
{
  // token 0x02000105
  internal class XElementWrapper : Newtonsoft.Json.Converters.XContainerWrapper
  {
    // 0x04000355
    System.Collections.Generic.List<Newtonsoft.Json.Converters.IXmlNode> _attributes;
    // 0x0600081B  slot 65535  RVA 0x043186AC
    private System.Xml.Linq.XElement get_Element();
    // 0x0600081C  slot 65535  RVA 0x043178D4
    public void .ctor(System.Xml.Linq.XElement element);
    // 0x0600081D  slot 22  RVA 0x04318728
    public virtual sealed void SetAttributeNode(Newtonsoft.Json.Converters.IXmlNode attribute);
    // 0x0600081E  slot 16  RVA 0x043187DC
    public virtual System.Collections.Generic.List<Newtonsoft.Json.Converters.IXmlNode> get_Attributes();
    // 0x0600081F  slot 65535  RVA 0x04318CA8
    private bool HasImplicitNamespaceAttribute(string namespaceUri);
    // 0x06000820  slot 19  RVA 0x0431916C
    public virtual Newtonsoft.Json.Converters.IXmlNode AppendChild(Newtonsoft.Json.Converters.IXmlNode newChild);
    // 0x06000821  slot 18  RVA 0x04319190
    public virtual string get_Value();
    // 0x06000822  slot 14  RVA 0x043191B0
    public virtual string get_LocalName();
    // 0x06000823  slot 20  RVA 0x043191D8
    public virtual string get_NamespaceUri();
    // 0x06000824  slot 23  RVA 0x04319128
    public virtual sealed string GetPrefixOfNamespace(string namespaceUri);
    // 0x06000825  slot 24  RVA 0x04319200
    public virtual sealed bool get_IsEmpty();
    // 0x17000186
    public T Element { get; set; }
    // 0x17000187
    public T Attributes { get; set; }
    // 0x17000188
    public T Value { get; set; }
    // 0x17000189
    public T LocalName { get; set; }
    // 0x1700018A
    public T NamespaceUri { get; set; }
    // 0x1700018B
    public T IsEmpty { get; set; }
  }
}

namespace Newtonsoft.Json.Converters
{
  // token 0x02000106
  public class XmlNodeConverter : Newtonsoft.Json.JsonConverter
  {
    // 0x04000356
    System.Collections.Generic.List<Newtonsoft.Json.Converters.IXmlNode> EmptyChildNodes;
    // 0x04000357
    string <DeserializeRootElementName>k__BackingField;
    // 0x04000358
    bool <WriteArrayAttribute>k__BackingField;
    // 0x04000359
    bool <OmitRootObject>k__BackingField;
    // 0x0400035A
    bool <EncodeSpecialCharacters>k__BackingField;
    // 0x06000826  slot 65535  RVA 0x0431A070
    public string get_DeserializeRootElementName();
    // 0x06000827  slot 65535  RVA 0x0431A078
    public bool get_WriteArrayAttribute();
    // 0x06000828  slot 65535  RVA 0x0431A080
    public bool get_OmitRootObject();
    // 0x06000829  slot 65535  RVA 0x0431A088
    public bool get_EncodeSpecialCharacters();
    // 0x0600082A  slot 4  RVA 0x0431A090
    public virtual void WriteJson(Newtonsoft.Json.JsonWriter writer, object value, Newtonsoft.Json.JsonSerializer serializer);
    // 0x0600082B  slot 65535  RVA 0x0431A1D4
    private Newtonsoft.Json.Converters.IXmlNode WrapXml(object value);
    // 0x0600082C  slot 65535  RVA 0x0431A2F0
    private void PushParentNamespaces(Newtonsoft.Json.Converters.IXmlNode node, System.Xml.XmlNamespaceManager manager);
    // 0x0600082D  slot 65535  RVA 0x0431C3C4
    private string ResolveFullName(Newtonsoft.Json.Converters.IXmlNode node, System.Xml.XmlNamespaceManager manager);
    // 0x0600082E  slot 65535  RVA 0x0431C72C
    private string GetPropertyName(Newtonsoft.Json.Converters.IXmlNode node, System.Xml.XmlNamespaceManager manager);
    // 0x0600082F  slot 65535  RVA 0x0431CBA0
    private bool IsArray(Newtonsoft.Json.Converters.IXmlNode node);
    // 0x06000830  slot 65535  RVA 0x0431CF2C
    private void SerializeGroupedNodes(Newtonsoft.Json.JsonWriter writer, Newtonsoft.Json.Converters.IXmlNode node, System.Xml.XmlNamespaceManager manager, bool writePropertyName);
    // 0x06000831  slot 65535  RVA 0x0431D820
    private void WriteGroupedNodes(Newtonsoft.Json.JsonWriter writer, System.Xml.XmlNamespaceManager manager, bool writePropertyName, System.Collections.Generic.List<Newtonsoft.Json.Converters.IXmlNode> groupedNodes, string elementNames);
    // 0x06000832  slot 65535  RVA 0x0431D98C
    private void WriteGroupedNodes(Newtonsoft.Json.JsonWriter writer, System.Xml.XmlNamespaceManager manager, bool writePropertyName, Newtonsoft.Json.Converters.IXmlNode node, string elementNames);
    // 0x06000833  slot 65535  RVA 0x0431A98C
    private void SerializeNode(Newtonsoft.Json.JsonWriter writer, Newtonsoft.Json.Converters.IXmlNode node, System.Xml.XmlNamespaceManager manager, bool writePropertyName);
    // 0x06000834  slot 65535  RVA 0x0431DA60
    private static bool AllSameName(Newtonsoft.Json.Converters.IXmlNode node);
    // 0x06000835  slot 5  RVA 0x0431E000
    public virtual object ReadJson(Newtonsoft.Json.JsonReader reader, System.Type objectType, object existingValue, Newtonsoft.Json.JsonSerializer serializer);
    // 0x06000836  slot 65535  RVA 0x0431F454
    private void DeserializeValue(Newtonsoft.Json.JsonReader reader, Newtonsoft.Json.Converters.IXmlDocument document, System.Xml.XmlNamespaceManager manager, string propertyName, Newtonsoft.Json.Converters.IXmlNode currentNode);
    // 0x06000837  slot 65535  RVA 0x0431E8F8
    private void ReadElement(Newtonsoft.Json.JsonReader reader, Newtonsoft.Json.Converters.IXmlDocument document, Newtonsoft.Json.Converters.IXmlNode currentNode, string propertyName, System.Xml.XmlNamespaceManager manager);
    // 0x06000838  slot 65535  RVA 0x0432186C
    private void CreateElement(Newtonsoft.Json.JsonReader reader, Newtonsoft.Json.Converters.IXmlDocument document, Newtonsoft.Json.Converters.IXmlNode currentNode, string elementName, System.Xml.XmlNamespaceManager manager, string elementPrefix, System.Collections.Generic.Dictionary<string, string> attributeNameValues);
    // 0x06000839  slot 65535  RVA 0x04321498
    private static void AddAttribute(Newtonsoft.Json.JsonReader reader, Newtonsoft.Json.Converters.IXmlDocument document, Newtonsoft.Json.Converters.IXmlNode currentNode, string propertyName, string attributeName, System.Xml.XmlNamespaceManager manager, string attributePrefix);
    // 0x0600083A  slot 65535  RVA 0x0431FA80
    private static string ConvertTokenToXmlValue(Newtonsoft.Json.JsonReader reader);
    // 0x0600083B  slot 65535  RVA 0x04320AA8
    private void ReadArrayElements(Newtonsoft.Json.JsonReader reader, Newtonsoft.Json.Converters.IXmlDocument document, string propertyName, Newtonsoft.Json.Converters.IXmlNode currentNode, System.Xml.XmlNamespaceManager manager);
    // 0x0600083C  slot 65535  RVA 0x043220C4
    private void AddJsonArrayAttribute(Newtonsoft.Json.Converters.IXmlElement element, Newtonsoft.Json.Converters.IXmlDocument document);
    // 0x0600083D  slot 65535  RVA 0x04320E2C
    private bool ShouldReadInto(Newtonsoft.Json.JsonReader reader);
    // 0x0600083E  slot 65535  RVA 0x04320E78
    private System.Collections.Generic.Dictionary<string, string> ReadAttributeElements(Newtonsoft.Json.JsonReader reader, System.Xml.XmlNamespaceManager manager);
    // 0x0600083F  slot 65535  RVA 0x04320184
    private void CreateInstruction(Newtonsoft.Json.JsonReader reader, Newtonsoft.Json.Converters.IXmlDocument document, Newtonsoft.Json.Converters.IXmlNode currentNode, string propertyName);
    // 0x06000840  slot 65535  RVA 0x04320680
    private void CreateDocumentType(Newtonsoft.Json.JsonReader reader, Newtonsoft.Json.Converters.IXmlDocument document, Newtonsoft.Json.Converters.IXmlNode currentNode);
    // 0x06000841  slot 65535  RVA 0x04321ED4
    private Newtonsoft.Json.Converters.IXmlElement CreateElement(string elementName, Newtonsoft.Json.Converters.IXmlDocument document, string elementPrefix, System.Xml.XmlNamespaceManager manager);
    // 0x06000842  slot 65535  RVA 0x0431EC40
    private void DeserializeNode(Newtonsoft.Json.JsonReader reader, Newtonsoft.Json.Converters.IXmlDocument document, System.Xml.XmlNamespaceManager manager, Newtonsoft.Json.Converters.IXmlNode currentNode);
    // 0x06000843  slot 65535  RVA 0x04322430
    private bool IsNamespaceAttribute(string attributeName, string prefix);
    // 0x06000844  slot 65535  RVA 0x0431DD00
    private bool ValueAttributes(System.Collections.Generic.List<Newtonsoft.Json.Converters.IXmlNode> c);
    // 0x06000845  slot 6  RVA 0x0432251C
    public virtual bool CanConvert(System.Type valueType);
    // 0x06000846  slot 65535  RVA 0x043225E0
    private bool IsXObject(System.Type valueType);
    // 0x06000847  slot 65535  RVA 0x04322678
    private bool IsXmlNode(System.Type valueType);
    // 0x06000848  slot 65535  RVA 0x04322710
    public void .ctor();
    // 0x06000849  slot 65535  RVA 0x04322718
    private static void .cctor();
    // 0x1700018C
    public T DeserializeRootElementName { get; set; }
    // 0x1700018D
    public T WriteArrayAttribute { get; set; }
    // 0x1700018E
    public T OmitRootObject { get; set; }
    // 0x1700018F
    public T EncodeSpecialCharacters { get; set; }
  }
}

namespace Newtonsoft.Json.Bson
{
  // token 0x02000107
  public class BsonObjectId
  {
    // 0x0400035B
    byte[] <Value>k__BackingField;
    // 0x0600084A  slot 65535  RVA 0x02E26980
    public byte[] get_Value();
    // 0x0600084B  slot 65535  RVA 0x02E26988
    public void .ctor(byte[] value);
    // 0x17000190
    public T Value { get; set; }
  }
}

namespace Newtonsoft.Json.Bson
{
  // token 0x02000108
  internal interface BsonToken
  {
    // 0x0400035C
    Newtonsoft.Json.Bson.BsonToken <Parent>k__BackingField;
    // 0x0600084C  slot 4  no body
    public virtual Newtonsoft.Json.Bson.BsonType get_Type();
    // 0x0600084D  slot 65535  RVA 0x02E26F9C
    public void set_Parent(Newtonsoft.Json.Bson.BsonToken value);
    // 0x0600084E  slot 65535  RVA 0x02E26F50
    protected void .ctor();
    // 0x17000191
    public T Type { get; set; }
    // 0x17000192
    public void Parent { get; set; }
  }
}

namespace Newtonsoft.Json.Bson
{
  // token 0x02000109
  internal class BsonObject : Newtonsoft.Json.Bson.BsonToken
  {
    // 0x0400035D
    System.Collections.Generic.List<Newtonsoft.Json.Bson.BsonProperty> _children;
    // 0x0600084F  slot 65535  RVA 0x02E26844
    public void Add(string name, Newtonsoft.Json.Bson.BsonToken token);
    // 0x06000850  slot 4  RVA 0x02E26978
    public virtual Newtonsoft.Json.Bson.BsonType get_Type();
    // 0x17000193
    public T Type { get; set; }
  }
}

namespace Newtonsoft.Json.Bson
{
  // token 0x0200010A
  internal class BsonArray : Newtonsoft.Json.Bson.BsonToken
  {
    // 0x0400035E
    System.Collections.Generic.List<Newtonsoft.Json.Bson.BsonToken> _children;
    // 0x06000851  slot 65535  RVA 0x02E267CC
    public void Add(Newtonsoft.Json.Bson.BsonToken token);
    // 0x06000852  slot 4  RVA 0x02E2683C
    public virtual Newtonsoft.Json.Bson.BsonType get_Type();
    // 0x17000194
    public T Type { get; set; }
  }
}

namespace Newtonsoft.Json.Bson
{
  // token 0x0200010B
  internal class BsonValue : Newtonsoft.Json.Bson.BsonToken
  {
    // 0x0400035F
    object _value;
    // 0x04000360
    Newtonsoft.Json.Bson.BsonType _type;
    // 0x06000853  slot 65535  RVA 0x02E26F60
    public void .ctor(object value, Newtonsoft.Json.Bson.BsonType type);
    // 0x06000854  slot 4  RVA 0x02E26FA4
    public virtual Newtonsoft.Json.Bson.BsonType get_Type();
    // 0x17000195
    public T Type { get; set; }
  }
}

namespace Newtonsoft.Json.Bson
{
  // token 0x0200010C
  internal class BsonString : Newtonsoft.Json.Bson.BsonValue
  {
    // 0x04000361
    bool <IncludeLength>k__BackingField;
    // 0x06000855  slot 65535  RVA 0x02E26930
    public void .ctor(object value, bool includeLength);
  }
}

namespace Newtonsoft.Json.Bson
{
  // token 0x0200010D
  internal class BsonRegex : Newtonsoft.Json.Bson.BsonToken
  {
    // 0x04000362
    Newtonsoft.Json.Bson.BsonString <Pattern>k__BackingField;
    // 0x04000363
    Newtonsoft.Json.Bson.BsonString <Options>k__BackingField;
    // 0x06000856  slot 65535  RVA 0x02E26E94
    public void set_Pattern(Newtonsoft.Json.Bson.BsonString value);
    // 0x06000857  slot 65535  RVA 0x02E26E9C
    public void set_Options(Newtonsoft.Json.Bson.BsonString value);
    // 0x06000858  slot 65535  RVA 0x02E26EA4
    public void .ctor(string pattern, string options);
    // 0x06000859  slot 4  RVA 0x02E26F58
    public virtual Newtonsoft.Json.Bson.BsonType get_Type();
    // 0x17000196
    public void Pattern { get; set; }
    // 0x17000197
    public void Options { get; set; }
    // 0x17000198
    public T Type { get; set; }
  }
}

namespace Newtonsoft.Json.Bson
{
  // token 0x0200010E
  internal class BsonProperty
  {
    // 0x04000364
    Newtonsoft.Json.Bson.BsonString <Name>k__BackingField;
    // 0x04000365
    Newtonsoft.Json.Bson.BsonToken <Value>k__BackingField;
    // 0x0600085A  slot 65535  RVA 0x02E26E84
    public void set_Name(Newtonsoft.Json.Bson.BsonString value);
    // 0x0600085B  slot 65535  RVA 0x02E26E8C
    public void set_Value(Newtonsoft.Json.Bson.BsonToken value);
    // 0x0600085C  slot 65535  RVA 0x02E26928
    public void .ctor();
    // 0x17000199
    public void Name { get; set; }
    // 0x1700019A
    public void Value { get; set; }
  }
}

namespace Newtonsoft.Json.Bson
{
  // token 0x0200010F
  internal sealed enum BsonType
  {
    // 0x04000366
    sbyte value__;
    // 0x04000367
    Newtonsoft.Json.Bson.BsonType Number;
    // 0x04000368
    Newtonsoft.Json.Bson.BsonType String;
    // 0x04000369
    Newtonsoft.Json.Bson.BsonType Object;
    // 0x0400036A
    Newtonsoft.Json.Bson.BsonType Array;
    // 0x0400036B
    Newtonsoft.Json.Bson.BsonType Binary;
    // 0x0400036C
    Newtonsoft.Json.Bson.BsonType Undefined;
    // 0x0400036D
    Newtonsoft.Json.Bson.BsonType Oid;
    // 0x0400036E
    Newtonsoft.Json.Bson.BsonType Boolean;
    // 0x0400036F
    Newtonsoft.Json.Bson.BsonType Date;
    // 0x04000370
    Newtonsoft.Json.Bson.BsonType Null;
    // 0x04000371
    Newtonsoft.Json.Bson.BsonType Regex;
    // 0x04000372
    Newtonsoft.Json.Bson.BsonType Reference;
    // 0x04000373
    Newtonsoft.Json.Bson.BsonType Code;
    // 0x04000374
    Newtonsoft.Json.Bson.BsonType Symbol;
    // 0x04000375
    Newtonsoft.Json.Bson.BsonType CodeWScope;
    // 0x04000376
    Newtonsoft.Json.Bson.BsonType Integer;
    // 0x04000377
    Newtonsoft.Json.Bson.BsonType TimeStamp;
    // 0x04000378
    Newtonsoft.Json.Bson.BsonType Long;
    // 0x04000379
    Newtonsoft.Json.Bson.BsonType MinKey;
    // 0x0400037A
    Newtonsoft.Json.Bson.BsonType MaxKey;
  }
}

namespace Newtonsoft.Json.Bson
{
  // token 0x02000110
  public class BsonWriter : Newtonsoft.Json.JsonWriter
  {
    // 0x0400037B
    Newtonsoft.Json.Bson.BsonToken _root;
    // 0x0400037C
    Newtonsoft.Json.Bson.BsonToken _parent;
    // 0x0400037D
    string _propertyName;
    // 0x0600085D  slot 65535  RVA 0x02E26FAC
    private void AddValue(object value, Newtonsoft.Json.Bson.BsonType type);
    // 0x0600085E  slot 65535  RVA 0x02E27024
    internal void AddToken(Newtonsoft.Json.Bson.BsonToken token);
    // 0x0600085F  slot 65535  RVA 0x02E26B74
    public void WriteObjectId(byte[] value);
    // 0x06000860  slot 65535  RVA 0x02E27214
    public void WriteRegex(string pattern, string options);
  }
}

  // token 0x02000112
  private sealed struct __StaticArrayInitTypeSize=10
  {
  }

  // token 0x02000113
  private sealed struct __StaticArrayInitTypeSize=16
  {
  }

  // token 0x02000114
  private sealed struct __StaticArrayInitTypeSize=20
  {
  }

  // token 0x02000115
  private sealed struct __StaticArrayInitTypeSize=24
  {
  }

  // token 0x02000116
  private sealed struct __StaticArrayInitTypeSize=28
  {
  }

  // token 0x02000117
  private sealed struct __StaticArrayInitTypeSize=36
  {
  }

  // token 0x02000118
  private sealed struct __StaticArrayInitTypeSize=40
  {
  }

  // token 0x02000119
  private sealed struct __StaticArrayInitTypeSize=44
  {
  }

  // token 0x0200011A
  private sealed struct __StaticArrayInitTypeSize=52
  {
  }

  // token 0x02000111
  internal sealed class <PrivateImplementationDetails>
  {
    // 0x0400037E
    __StaticArrayInitTypeSize=20 0F002A59EC63CCA50A3CC2C062C42A4935A05C35;
    // 0x0400037F
    __StaticArrayInitTypeSize=16 2DD83A8B0A7366E2EAC75009078BFE8632CDC70D;
    // 0x04000380
    __StaticArrayInitTypeSize=20 54B7E4C5C88483847DA5B1EFB2E217B53FEF9666;
    // 0x04000381
    __StaticArrayInitTypeSize=40 610F3BBD757449636B52AB1E8670DE917884C641;
    // 0x04000382
    __StaticArrayInitTypeSize=20 6F297923D21BE95CE222BF981C2B5FB1B824C582;
    // 0x04000383
    __StaticArrayInitTypeSize=40 804BD52EB3CDCB7BB0E8C8567DDEE46653FC624E;
    // 0x04000384
    __StaticArrayInitTypeSize=16 9A14E82BEEDCA749BDA3423758C6033328AE9D16;
    // 0x04000385
    __StaticArrayInitTypeSize=28 9E31F24F64765FCAA589F589324D17C9FCF6A06D;
    // 0x04000386
    __StaticArrayInitTypeSize=44 A2ABD69721A03D7D0642D81CF0763E03FF1FFBB4;
    // 0x04000387
    __StaticArrayInitTypeSize=16 A578D03ED416447261A6B1B139697ADD728B35B8;
    // 0x04000388
    __StaticArrayInitTypeSize=40 A6DC2102A5AEF8F5B8C5387A080F381336A1853F;
    // 0x04000389
    __StaticArrayInitTypeSize=40 C4C312E2FC5BDFB59C5C048BCB568D6DD6D44220;
    // 0x0400038A
    __StaticArrayInitTypeSize=40 D06BCCE559D1067E5035085507D7504CDC37BF0A;
    // 0x0400038B
    __StaticArrayInitTypeSize=24 D288968AD84532DC3EF6F9F09DC70F2ACA02C7C6;
    // 0x0400038C
    __StaticArrayInitTypeSize=10 D40004AB0E92BF6C8DFE481B56BE3D04ABDA76EB;
    // 0x0400038D
    __StaticArrayInitTypeSize=40 D68E65A98602F8616EEDC785B546177DF94150BD;
    // 0x0400038E
    __StaticArrayInitTypeSize=52 DD3AEFEADB1CD615F3017763F1568179FEE640B0;
    // 0x0400038F
    __StaticArrayInitTypeSize=36 E289D9D3D233BC253E8C0FA8C2AFDD86A407CE30;
    // 0x04000390
    __StaticArrayInitTypeSize=52 E92B39D8233061927D9ACDE54665E68E7535635A;
    // 0x04000391
    __StaticArrayInitTypeSize=40 F0126FF7D771FAC4CE63479D6D4CF5934A341EC6;
    // 0x04000392
    __StaticArrayInitTypeSize=28 FAD59F79E931A8B88E11F4B140DC08CFBFEFDF45;
  }