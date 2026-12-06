// System.Memory.dll (40 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace Microsoft.CodeAnalysis
{
  // token 0x02000002
  internal sealed class EmbeddedAttribute : System.Attribute
  {
    // 0x06000001  slot 65535  RVA 0x04E61B04
    public void .ctor();
  }
}

namespace System.Runtime.CompilerServices
{
  // token 0x02000003
  internal sealed class IsReadOnlyAttribute : System.Attribute
  {
    // 0x06000002  slot 65535  RVA 0x04E622E8
    public void .ctor();
  }
}

namespace System.Runtime.CompilerServices
{
  // token 0x02000004
  internal sealed class IsByRefLikeAttribute : System.Attribute
  {
    // 0x06000003  slot 65535  RVA 0x04E622E0
    public void .ctor();
  }
}

namespace FxResources.System.Memory
{
  // token 0x02000005
  internal sealed interface SR
  {
  }
}

namespace System
{
  // token 0x02000006
  internal sealed interface ThrowHelper
  {
    // 0x06000004  slot 65535  RVA 0x04E67350
    internal static void ThrowArrayTypeMismatchException();
    // 0x06000005  slot 65535  RVA 0x04E6737C
    private static System.Exception CreateArrayTypeMismatchException();
    // 0x06000006  slot 65535  RVA 0x04E673D4
    internal static void ThrowArgumentException_InvalidTypeWithPointersNotSupported(System.Type type);
    // 0x06000007  slot 65535  RVA 0x04E67400
    private static System.Exception CreateArgumentException_InvalidTypeWithPointersNotSupported(System.Type type);
    // 0x06000008  slot 65535  RVA 0x04E674A0
    internal static void ThrowArgumentException_DestinationTooShort();
    // 0x06000009  slot 65535  RVA 0x04E674CC
    private static System.Exception CreateArgumentException_DestinationTooShort();
    // 0x0600000A  slot 65535  RVA 0x04E67560
    internal static void ThrowIndexOutOfRangeException();
    // 0x0600000B  slot 65535  RVA 0x04E6758C
    private static System.Exception CreateIndexOutOfRangeException();
    // 0x0600000C  slot 65535  RVA 0x04E675E4
    internal static void ThrowArgumentOutOfRangeException();
    // 0x0600000D  slot 65535  RVA 0x04E67610
    private static System.Exception CreateArgumentOutOfRangeException();
    // 0x0600000E  slot 65535  RVA 0x04E63050
    internal static void ThrowArgumentOutOfRangeException(System.ExceptionArgument argument);
    // 0x0600000F  slot 65535  RVA 0x04E67668
    private static System.Exception CreateArgumentOutOfRangeException(System.ExceptionArgument argument);
    // 0x06000010  slot 65535  RVA 0x04E66EA4
    internal static void ThrowArgumentOutOfRangeException_PrecisionTooLarge();
    // 0x06000011  slot 65535  RVA 0x04E6771C
    private static System.Exception CreateArgumentOutOfRangeException_PrecisionTooLarge();
    // 0x06000012  slot 65535  RVA 0x04E66ED0
    internal static void ThrowArgumentOutOfRangeException_SymbolDoesNotFit();
    // 0x06000013  slot 65535  RVA 0x04E67808
    private static System.Exception CreateArgumentOutOfRangeException_SymbolDoesNotFit();
    // 0x06000014  slot 65535  RVA 0x04E678B4
    internal static void ThrowFormatException_BadFormatSpecifier();
    // 0x06000015  slot 65535  RVA 0x04E678E0
    private static System.Exception CreateFormatException_BadFormatSpecifier();
    // 0x06000016  slot 65535  RVA 0x04E67974
    public static bool TryFormatThrowFormatException(int bytesWritten);
  }
}

namespace System
{
  // token 0x02000007
  internal sealed enum ExceptionArgument
  {
    // 0x04000001
    int value__;
    // 0x04000002
    System.ExceptionArgument length;
    // 0x04000003
    System.ExceptionArgument start;
    // 0x04000004
    System.ExceptionArgument minimumBufferSize;
    // 0x04000005
    System.ExceptionArgument elementIndex;
    // 0x04000006
    System.ExceptionArgument comparable;
    // 0x04000007
    System.ExceptionArgument comparer;
    // 0x04000008
    System.ExceptionArgument destination;
    // 0x04000009
    System.ExceptionArgument offset;
    // 0x0400000A
    System.ExceptionArgument startSegment;
    // 0x0400000B
    System.ExceptionArgument endSegment;
    // 0x0400000C
    System.ExceptionArgument startIndex;
    // 0x0400000D
    System.ExceptionArgument endIndex;
    // 0x0400000E
    System.ExceptionArgument array;
    // 0x0400000F
    System.ExceptionArgument culture;
    // 0x04000010
    System.ExceptionArgument manager;
  }
}

namespace System
{
  // token 0x02000008
  internal sealed interface DecimalDecCalc
  {
    // 0x06000017  slot 65535  RVA 0x04E61A94
    private static uint D32DivMod1E9(uint hi32, uint lo32);
    // 0x06000018  slot 65535  RVA 0x04E61AB8
    internal static uint DecDivMod1E9(System.MutableDecimal value);
  }
}

namespace System
{
  // token 0x02000009
  internal sealed interface Number
  {
    // 0x04000011
    ulong[] s_rgval64Power10;
    // 0x04000012
    sbyte[] s_rgexp64Power10;
    // 0x04000013
    ulong[] s_rgval64Power10By16;
    // 0x04000014
    short[] s_rgexp64Power10By16;
    // 0x06000019  slot 65535  RVA 0x04E6318C
    public static void RoundNumber(System.NumberBuffer number, int pos);
    // 0x0600001A  slot 65535  RVA 0x04E633A8
    public static void DecimalToNumber(System.Decimal value, System.NumberBuffer number);
    // 0x0600001B  slot 65535  RVA 0x04E63600
    private static void .cctor();
  }
}

namespace System
{
  // token 0x0200000A
  internal sealed struct NumberBuffer
  {
    // 0x04000015
    int Scale;
    // 0x04000016
    bool IsNegative;
    // 0x04000017
    byte _b0;
    // 0x04000018
    byte _b1;
    // 0x04000019
    byte _b2;
    // 0x0400001A
    byte _b3;
    // 0x0400001B
    byte _b4;
    // 0x0400001C
    byte _b5;
    // 0x0400001D
    byte _b6;
    // 0x0400001E
    byte _b7;
    // 0x0400001F
    byte _b8;
    // 0x04000020
    byte _b9;
    // 0x04000021
    byte _b10;
    // 0x04000022
    byte _b11;
    // 0x04000023
    byte _b12;
    // 0x04000024
    byte _b13;
    // 0x04000025
    byte _b14;
    // 0x04000026
    byte _b15;
    // 0x04000027
    byte _b16;
    // 0x04000028
    byte _b17;
    // 0x04000029
    byte _b18;
    // 0x0400002A
    byte _b19;
    // 0x0400002B
    byte _b20;
    // 0x0400002C
    byte _b21;
    // 0x0400002D
    byte _b22;
    // 0x0400002E
    byte _b23;
    // 0x0400002F
    byte _b24;
    // 0x04000030
    byte _b25;
    // 0x04000031
    byte _b26;
    // 0x04000032
    byte _b27;
    // 0x04000033
    byte _b28;
    // 0x04000034
    byte _b29;
    // 0x04000035
    byte _b30;
    // 0x04000036
    byte _b31;
    // 0x04000037
    byte _b32;
    // 0x04000038
    byte _b33;
    // 0x04000039
    byte _b34;
    // 0x0400003A
    byte _b35;
    // 0x0400003B
    byte _b36;
    // 0x0400003C
    byte _b37;
    // 0x0400003D
    byte _b38;
    // 0x0400003E
    byte _b39;
    // 0x0400003F
    byte _b40;
    // 0x04000040
    byte _b41;
    // 0x04000041
    byte _b42;
    // 0x04000042
    byte _b43;
    // 0x04000043
    byte _b44;
    // 0x04000044
    byte _b45;
    // 0x04000045
    byte _b46;
    // 0x04000046
    byte _b47;
    // 0x04000047
    byte _b48;
    // 0x04000048
    byte _b49;
    // 0x04000049
    byte _b50;
    // 0x0600001C  slot 65535  RVA 0x04E63334
    public System.Span<byte> get_Digits();
    // 0x0600001D  slot 65535  RVA 0x04E63774
    public int get_NumDigits();
    // 0x0600001E  slot 3  RVA 0x04E63828
    public virtual string ToString();
    // 0x17000001
    public T Digits { get; set; }
    // 0x17000002
    public T NumDigits { get; set; }
  }
}

namespace System
{
  // token 0x0200000B
  public sealed struct Memory`1
  {
    // 0x0400004A
    object _object;
    // 0x0400004B
    int _index;
    // 0x0400004C
    int _length;
    // 0x0600001F  slot 65535  no body
    internal void .ctor(T[] array, int start);
    // 0x06000020  slot 65535  no body
    public void .ctor(T[] array, int start, int length);
    // 0x06000021  slot 65535  no body
    public static System.ReadOnlyMemory<T> op_Implicit(System.Memory<T> memory);
    // 0x06000022  slot 3  no body
    public virtual string ToString();
    // 0x06000023  slot 65535  no body
    public System.Span<T> get_Span();
    // 0x06000024  slot 0  no body
    public virtual bool Equals(object obj);
    // 0x06000025  slot 65535  no body
    public bool Equals(System.Memory<T> other);
    // 0x06000026  slot 2  no body
    public virtual int GetHashCode();
    // 0x06000027  slot 65535  no body
    private static int CombineHashCodes(int left, int right);
    // 0x06000028  slot 65535  no body
    private static int CombineHashCodes(int h1, int h2, int h3);
    // 0x17000003
    public T Span { get; set; }
  }
}

namespace System
{
  // token 0x0200000C
  internal sealed class MemoryDebugView`1
  {
  }
}

namespace System
{
  // token 0x0200000D
  public sealed interface MemoryExtensions
  {
    // 0x0400004D
    System.IntPtr StringAdjustment;
    // 0x06000029  slot 65535  RVA 0x04E622F0
    public static System.ReadOnlySpan<char> Trim(System.ReadOnlySpan<char> span);
    // 0x0600002A  slot 65535  RVA 0x04E623A8
    public static System.ReadOnlySpan<char> TrimStart(System.ReadOnlySpan<char> span);
    // 0x0600002B  slot 65535  RVA 0x04E62538
    public static System.ReadOnlySpan<char> TrimEnd(System.ReadOnlySpan<char> span);
    // 0x0600002C  slot 65535  no body
    public static int IndexOf(System.Span<T> span, T value);
    // 0x0600002D  slot 65535  no body
    public static int IndexOf(System.ReadOnlySpan<T> span, T value);
    // 0x0600002E  slot 65535  no body
    public static int IndexOf(System.ReadOnlySpan<T> span, System.ReadOnlySpan<T> value);
    // 0x0600002F  slot 65535  no body
    public static int LastIndexOf(System.ReadOnlySpan<T> span, T value);
    // 0x06000030  slot 65535  no body
    public static bool StartsWith(System.ReadOnlySpan<T> span, System.ReadOnlySpan<T> value);
    // 0x06000031  slot 65535  no body
    public static System.Span<T> AsSpan(T[] array);
    // 0x06000032  slot 65535  no body
    public static System.Span<T> AsSpan(T[] array, int start, int length);
    // 0x06000033  slot 65535  no body
    public static System.Memory<T> AsMemory(T[] array, int start);
    // 0x06000034  slot 65535  no body
    public static System.Memory<T> AsMemory(T[] array, int start, int length);
    // 0x06000035  slot 65535  no body
    private static bool IsTypeComparableAsBytes(System.NUInt size);
    // 0x06000036  slot 65535  no body
    public static System.Span<T> AsSpan(T[] array, int start);
    // 0x06000037  slot 65535  RVA 0x04E626A8
    private static bool EqualsOrdinalIgnoreCase(System.ReadOnlySpan<char> span, System.ReadOnlySpan<char> other);
    // 0x06000038  slot 65535  RVA 0x04E62788
    private static int CompareToOrdinalIgnoreCase(System.ReadOnlySpan<char> strA, System.ReadOnlySpan<char> strB);
    // 0x06000039  slot 65535  RVA 0x04E62A94
    public static int IndexOf(System.ReadOnlySpan<char> span, System.ReadOnlySpan<char> value, System.StringComparison comparisonType);
    // 0x0600003A  slot 65535  RVA 0x04E62BD0
    public static bool StartsWith(System.ReadOnlySpan<char> span, System.ReadOnlySpan<char> value, System.StringComparison comparisonType);
    // 0x0600003B  slot 65535  RVA 0x04E62EBC
    public static System.ReadOnlySpan<char> AsSpan(string text);
    // 0x0600003C  slot 65535  RVA 0x04E62F68
    public static System.ReadOnlySpan<char> AsSpan(string text, int start, int length);
    // 0x0600003D  slot 65535  RVA 0x04E6307C
    private static System.IntPtr MeasureStringAdjustment();
    // 0x0600003E  slot 65535  RVA 0x04E63100
    private static void .cctor();
  }
}

namespace System
{
  // token 0x0200000E
  public sealed struct ReadOnlyMemory`1
  {
    // 0x0400004E
    object _object;
    // 0x0400004F
    int _index;
    // 0x04000050
    int _length;
    // 0x0600003F  slot 3  no body
    public virtual string ToString();
    // 0x06000040  slot 65535  no body
    public System.ReadOnlySpan<T> get_Span();
    // 0x06000041  slot 0  no body
    public virtual bool Equals(object obj);
    // 0x06000042  slot 65535  no body
    public bool Equals(System.ReadOnlyMemory<T> other);
    // 0x06000043  slot 2  no body
    public virtual int GetHashCode();
    // 0x06000044  slot 65535  no body
    private static int CombineHashCodes(int left, int right);
    // 0x06000045  slot 65535  no body
    private static int CombineHashCodes(int h1, int h2, int h3);
    // 0x17000004
    public T Span { get; set; }
  }
}

namespace System
{
  // token 0x0200000F
  public sealed struct ReadOnlySpan`1
  {
    // 0x04000051
    System.Pinnable<T> _pinnable;
    // 0x04000052
    System.IntPtr _byteOffset;
    // 0x04000053
    int _length;
    // 0x06000046  slot 65535  no body
    public int get_Length();
    // 0x06000047  slot 65535  no body
    public bool get_IsEmpty();
    // 0x06000048  slot 0  no body
    public virtual bool Equals(object obj);
    // 0x06000049  slot 2  no body
    public virtual int GetHashCode();
    // 0x0600004A  slot 65535  no body
    public static System.ReadOnlySpan<T> get_Empty();
    // 0x0600004B  slot 65535  no body
    public void .ctor(T[] array, int start, int length);
    // 0x0600004C  slot 65535  no body
    public void .ctor(void* pointer, int length);
    // 0x0600004D  slot 65535  no body
    internal void .ctor(System.Pinnable<T> pinnable, System.IntPtr byteOffset, int length);
    // 0x0600004E  slot 65535  no body
    public T get_Item(int index);
    // 0x0600004F  slot 65535  no body
    public T GetPinnableReference();
    // 0x06000050  slot 65535  no body
    public void CopyTo(System.Span<T> destination);
    // 0x06000051  slot 65535  no body
    public bool TryCopyTo(System.Span<T> destination);
    // 0x06000052  slot 3  no body
    public virtual string ToString();
    // 0x06000053  slot 65535  no body
    public System.ReadOnlySpan<T> Slice(int start);
    // 0x06000054  slot 65535  no body
    public System.ReadOnlySpan<T> Slice(int start, int length);
    // 0x06000055  slot 65535  no body
    internal T DangerousGetPinnableReference();
    // 0x06000056  slot 65535  no body
    internal System.Pinnable<T> get_Pinnable();
    // 0x06000057  slot 65535  no body
    internal System.IntPtr get_ByteOffset();
    // 0x17000005
    public T Length { get; set; }
    // 0x17000006
    public T IsEmpty { get; set; }
    // 0x17000007
    public T Empty { get; set; }
    // 0x17000008
    public T Item { get; set; }
    // 0x17000009
    public ReturnType Pinnable { get; set; }
    // 0x1700000A
    public FieldType ByteOffset { get; set; }
  }
}

namespace System
{
  // token 0x02000010
  public sealed struct Span`1
  {
    // 0x04000054
    System.Pinnable<T> _pinnable;
    // 0x04000055
    System.IntPtr _byteOffset;
    // 0x04000056
    int _length;
    // 0x06000058  slot 65535  no body
    public int get_Length();
    // 0x06000059  slot 0  no body
    public virtual bool Equals(object obj);
    // 0x0600005A  slot 2  no body
    public virtual int GetHashCode();
    // 0x0600005B  slot 65535  no body
    public static System.Span<T> op_Implicit(T[] array);
    // 0x0600005C  slot 65535  no body
    public void .ctor(T[] array);
    // 0x0600005D  slot 65535  no body
    internal static System.Span<T> Create(T[] array, int start);
    // 0x0600005E  slot 65535  no body
    public void .ctor(T[] array, int start, int length);
    // 0x0600005F  slot 65535  no body
    public void .ctor(void* pointer, int length);
    // 0x06000060  slot 65535  no body
    internal void .ctor(System.Pinnable<T> pinnable, System.IntPtr byteOffset, int length);
    // 0x06000061  slot 65535  no body
    public T get_Item(int index);
    // 0x06000062  slot 65535  no body
    public T GetPinnableReference();
    // 0x06000063  slot 65535  no body
    public void Fill(T value);
    // 0x06000064  slot 65535  no body
    public void CopyTo(System.Span<T> destination);
    // 0x06000065  slot 65535  no body
    public bool TryCopyTo(System.Span<T> destination);
    // 0x06000066  slot 65535  no body
    public static System.ReadOnlySpan<T> op_Implicit(System.Span<T> span);
    // 0x06000067  slot 3  no body
    public virtual string ToString();
    // 0x06000068  slot 65535  no body
    public System.Span<T> Slice(int start);
    // 0x06000069  slot 65535  no body
    public System.Span<T> Slice(int start, int length);
    // 0x0600006A  slot 65535  no body
    internal T DangerousGetPinnableReference();
    // 0x0600006B  slot 65535  no body
    internal System.Pinnable<T> get_Pinnable();
    // 0x0600006C  slot 65535  no body
    internal System.IntPtr get_ByteOffset();
    // 0x1700000B
    public T Length { get; set; }
    // 0x1700000C
    public T Item { get; set; }
    // 0x1700000D
    public FieldType Pinnable { get; set; }
    // 0x1700000E
    public FieldType ByteOffset { get; set; }
  }
}

namespace System
{
  // token 0x02000011
  internal sealed class SpanDebugView`1
  {
  }
}

  // token 0x02000013
  public sealed interface PerTypeValues`1
  {
    // 0x04000057
    bool IsReferenceOrContainsReferences;
    // 0x04000058
    T[] EmptyArray;
    // 0x04000059
    System.IntPtr ArrayAdjustment;
    // 0x06000084  slot 65535  no body
    private static System.IntPtr MeasureArrayAdjustment();
    // 0x06000085  slot 65535  no body
    private static void .cctor();
  }

namespace System
{
  // token 0x02000012
  internal sealed interface SpanHelpers
  {
    // 0x0600006D  slot 65535  RVA 0x04E64168
    public static int IndexOf(byte searchSpace, int searchSpaceLength, byte value, int valueLength);
    // 0x0600006E  slot 65535  RVA 0x04E6424C
    public static int IndexOf(byte searchSpace, byte value, int length);
    // 0x0600006F  slot 65535  RVA 0x04E64AB0
    public static int LastIndexOf(byte searchSpace, byte value, int length);
    // 0x06000070  slot 65535  RVA 0x04E6533C
    public static bool SequenceEqual(byte first, byte second, System.NUInt length);
    // 0x06000071  slot 65535  RVA 0x04E65778
    private static int LocateFirstFoundByte(System.Numerics.Vector<byte> match);
    // 0x06000072  slot 65535  RVA 0x04E65910
    private static int LocateLastFoundByte(System.Numerics.Vector<byte> match);
    // 0x06000073  slot 65535  RVA 0x04E65AA4
    private static int LocateFirstFoundByte(ulong match);
    // 0x06000074  slot 65535  RVA 0x04E65AC8
    private static int LocateLastFoundByte(ulong match);
    // 0x06000075  slot 65535  RVA 0x04E65AF4
    private static System.Numerics.Vector<byte> GetVector(byte vectorByte);
    // 0x06000076  slot 65535  RVA 0x04E65BF8
    public static int IndexOf(char searchSpace, char value, int length);
    // 0x06000077  slot 65535  RVA 0x04E66144
    public static int LastIndexOf(char searchSpace, char value, int length);
    // 0x06000078  slot 65535  RVA 0x04E666A4
    private static int LocateFirstFoundChar(System.Numerics.Vector<ushort> match);
    // 0x06000079  slot 65535  RVA 0x04E66838
    private static int LocateFirstFoundChar(ulong match);
    // 0x0600007A  slot 65535  RVA 0x04E66858
    private static int LocateLastFoundChar(System.Numerics.Vector<ushort> match);
    // 0x0600007B  slot 65535  RVA 0x04E669EC
    private static int LocateLastFoundChar(ulong match);
    // 0x0600007C  slot 65535  no body
    public static int IndexOf(T searchSpace, int searchSpaceLength, T value, int valueLength);
    // 0x0600007D  slot 65535  no body
    public static int IndexOf(T searchSpace, T value, int length);
    // 0x0600007E  slot 65535  no body
    public static int LastIndexOf(T searchSpace, T value, int length);
    // 0x0600007F  slot 65535  no body
    public static bool SequenceEqual(T first, T second, int length);
    // 0x06000080  slot 65535  no body
    public static void CopyTo(T dst, int dstLength, T src, int srcLength);
    // 0x06000081  slot 65535  no body
    public static System.IntPtr Add(System.IntPtr start, int index);
    // 0x06000082  slot 65535  no body
    public static bool IsReferenceOrContainsReferences();
    // 0x06000083  slot 65535  RVA 0x04E66A18
    private static bool IsReferenceOrContainsReferencesCore(System.Type type);
  }
}

namespace System
{
  // token 0x02000014
  internal sealed struct NUInt
  {
    // 0x0400005A
    void* _value;
    // 0x06000086  slot 65535  RVA 0x04E63164
    private void .ctor(uint value);
    // 0x06000087  slot 65535  RVA 0x04E63170
    private void .ctor(ulong value);
    // 0x06000088  slot 65535  RVA 0x04E63178
    public static System.NUInt op_Explicit(int value);
    // 0x06000089  slot 65535  RVA 0x04E63180
    public static void* op_Explicit(System.NUInt value);
    // 0x0600008A  slot 65535  RVA 0x04E63184
    public static System.NUInt op_Multiply(System.NUInt left, System.NUInt right);
  }
}

namespace System
{
  // token 0x02000015
  internal sealed class Pinnable`1
  {
    // 0x0400005B
    T Data;
  }
}

namespace System
{
  // token 0x02000016
  internal sealed struct MutableDecimal
  {
    // 0x0400005C
    uint Flags;
    // 0x0400005D
    uint High;
    // 0x0400005E
    uint Low;
    // 0x0400005F
    uint Mid;
    // 0x0600008B  slot 65535  RVA 0x04E63150
    public bool get_IsNegative();
    // 0x0600008C  slot 65535  RVA 0x04E6315C
    public int get_Scale();
    // 0x1700000F
    public T IsNegative { get; set; }
    // 0x17000010
    public T Scale { get; set; }
  }
}

namespace System
{
  // token 0x02000017
  internal sealed interface SR
  {
    // 0x04000060
    System.Resources.ResourceManager s_resourceManager;
    // 0x04000061
    System.Type <ResourceType>k__BackingField;
    // 0x0600008D  slot 65535  RVA 0x04E639F8
    private static System.Resources.ResourceManager get_ResourceManager();
    // 0x0600008E  slot 65535  RVA 0x04E63AFC
    private static bool UsingResourceKeys();
    // 0x0600008F  slot 65535  RVA 0x04E63B04
    internal static string GetResourceString(string resourceKey, string defaultString);
    // 0x06000090  slot 65535  RVA 0x04E63C3C
    internal static string Format(string resourceFormat, object p1);
    // 0x06000091  slot 65535  RVA 0x04E63CC8
    internal static System.Type get_ResourceType();
    // 0x06000092  slot 65535  RVA 0x04E63D2C
    internal static string get_NotSupported_CannotCallEqualsOnSpan();
    // 0x06000093  slot 65535  RVA 0x04E63DA0
    internal static string get_NotSupported_CannotCallGetHashCodeOnSpan();
    // 0x06000094  slot 65535  RVA 0x04E63E14
    internal static string get_Argument_InvalidTypeWithPointersNotSupported();
    // 0x06000095  slot 65535  RVA 0x04E63E88
    internal static string get_Argument_DestinationTooShort();
    // 0x06000096  slot 65535  RVA 0x04E63EFC
    internal static string get_Argument_BadFormatSpecifier();
    // 0x06000097  slot 65535  RVA 0x04E63F70
    internal static string get_Argument_GWithPrecisionNotSupported();
    // 0x06000098  slot 65535  RVA 0x04E63FE4
    internal static string get_Argument_CannotParsePrecision();
    // 0x06000099  slot 65535  RVA 0x04E64058
    internal static string get_Argument_PrecisionTooLarge();
    // 0x0600009A  slot 65535  RVA 0x04E640CC
    private static void .cctor();
    // 0x17000011
    public T ResourceManager { get; set; }
    // 0x17000012
    public T ResourceType { get; set; }
    // 0x17000013
    public T NotSupported_CannotCallEqualsOnSpan { get; set; }
    // 0x17000014
    public T NotSupported_CannotCallGetHashCodeOnSpan { get; set; }
    // 0x17000015
    public T Argument_InvalidTypeWithPointersNotSupported { get; set; }
    // 0x17000016
    public T Argument_DestinationTooShort { get; set; }
    // 0x17000017
    public T Argument_BadFormatSpecifier { get; set; }
    // 0x17000018
    public T Argument_GWithPrecisionNotSupported { get; set; }
    // 0x17000019
    public T Argument_CannotParsePrecision { get; set; }
    // 0x1700001A
    public TProcessor Argument_PrecisionTooLarge { get; set; }
  }
}

namespace System.Runtime.InteropServices
{
  // token 0x02000018
  public sealed interface MemoryMarshal
  {
    // 0x0600009B  slot 65535  no body
    public static void Write(System.Span<byte> destination, T value);
    // 0x0600009C  slot 65535  no body
    public static bool TryWrite(System.Span<byte> destination, T value);
    // 0x0600009D  slot 65535  no body
    public static T GetReference(System.Span<T> span);
    // 0x0600009E  slot 65535  no body
    public static T GetReference(System.ReadOnlySpan<T> span);
  }
}

namespace System.Buffers
{
  // token 0x02000019
  public interface IBufferWriter`1
  {
    // 0x0600009F  slot 0  no body
    public virtual void Advance(int count);
    // 0x060000A0  slot 1  no body
    public virtual System.Span<T> GetSpan(int sizeHint);
  }
}

namespace System.Buffers
{
  // token 0x0200001A
  public sealed struct StandardFormat
  {
    // 0x04000062
    byte _format;
    // 0x04000063
    byte _precision;
    // 0x060000A1  slot 65535  RVA 0x04E66E20
    public char get_Symbol();
    // 0x060000A2  slot 65535  RVA 0x04E66E28
    public byte get_Precision();
    // 0x060000A3  slot 65535  RVA 0x04E66E30
    public bool get_HasPrecision();
    // 0x060000A4  slot 65535  RVA 0x04E66E40
    public bool get_IsDefault();
    // 0x060000A5  slot 65535  RVA 0x04E66E60
    public void .ctor(char symbol, byte precision);
    // 0x060000A6  slot 65535  RVA 0x04E66EFC
    public static System.Buffers.StandardFormat op_Implicit(char symbol);
    // 0x060000A7  slot 65535  RVA 0x04E66F20
    public static System.Buffers.StandardFormat Parse(System.ReadOnlySpan<char> format);
    // 0x060000A8  slot 0  RVA 0x04E67134
    public virtual bool Equals(object obj);
    // 0x060000A9  slot 2  RVA 0x04E671EC
    public virtual int GetHashCode();
    // 0x060000AA  slot 4  RVA 0x04E671C4
    public virtual sealed bool Equals(System.Buffers.StandardFormat other);
    // 0x060000AB  slot 3  RVA 0x04E67240
    public virtual string ToString();
    // 0x060000AC  slot 65535  RVA 0x04E6732C
    public static bool op_Inequality(System.Buffers.StandardFormat left, System.Buffers.StandardFormat right);
    // 0x1700001B
    public T Symbol { get; set; }
    // 0x1700001C
    public T Precision { get; set; }
    // 0x1700001D
    public T HasPrecision { get; set; }
    // 0x1700001E
    public T IsDefault { get; set; }
  }
}

namespace System.Buffers
{
  // token 0x0200001B
  public interface MemoryManager`1
  {
    // 0x060000AD  slot 4  no body
    public virtual System.Span<T> GetSpan();
  }
}

namespace System.Buffers.Text
{
  // token 0x0200001C
  internal sealed interface Utf8Constants
  {
    // 0x04000064
    System.TimeSpan s_nullUtcOffset;
    // 0x060000AE  slot 65535  RVA 0x04E67984
    private static void .cctor();
  }
}

  // token 0x0200001E
  public sealed enum HexCasing
  {
    // 0x04000065
    uint value__;
    // 0x04000066
    HexCasing Uppercase;
    // 0x04000067
    HexCasing Lowercase;
  }

namespace System.Buffers.Text
{
  // token 0x0200001D
  internal sealed interface FormattingHelpers
  {
    // 0x060000AF  slot 65535  RVA 0x04E61B0C
    public static char GetSymbolOrDefault(System.Buffers.StandardFormat format, char defaultSymbol);
    // 0x060000B0  slot 65535  RVA 0x04E61B2C
    public static void FillWithAsciiZeros(System.Span<byte> buffer);
    // 0x060000B1  slot 65535  RVA 0x04E61BBC
    public static void WriteHexByte(byte value, System.Span<byte> buffer, int startingIndex, HexCasing casing);
    // 0x060000B2  slot 65535  RVA 0x04E61C74
    public static void WriteDigits(ulong value, System.Span<byte> buffer);
    // 0x060000B3  slot 65535  RVA 0x04E61D58
    public static void WriteDigitsWithGroupSeparator(ulong value, System.Span<byte> buffer);
    // 0x060000B4  slot 65535  RVA 0x04E61E7C
    public static void WriteDigits(uint value, System.Span<byte> buffer);
    // 0x060000B5  slot 65535  RVA 0x04E61F60
    public static void WriteFourDecimalDigits(uint value, System.Span<byte> buffer, int startingIndex);
    // 0x060000B6  slot 65535  RVA 0x04E62064
    public static void WriteTwoDecimalDigits(uint value, System.Span<byte> buffer, int startingIndex);
    // 0x060000B7  slot 65535  RVA 0x04E62108
    public static ulong DivMod(ulong numerator, ulong denominator, ulong modulo);
    // 0x060000B8  slot 65535  RVA 0x04E6211C
    public static uint DivMod(uint numerator, uint denominator, uint modulo);
    // 0x060000B9  slot 65535  RVA 0x04E62130
    public static int CountDecimalTrailingZeros(uint value, uint valueWithoutTrailingZeros);
    // 0x060000BA  slot 65535  RVA 0x04E62170
    public static int CountDigits(ulong value);
    // 0x060000BB  slot 65535  RVA 0x04E6222C
    public static int CountDigits(uint value);
    // 0x060000BC  slot 65535  RVA 0x04E62298
    public static int CountHexDigits(ulong value);
  }
}

  // token 0x02000020
  private sealed struct DecomposedGuid
  {
    // 0x0400006C
    System.Guid Guid;
    // 0x0400006D
    byte Byte00;
    // 0x0400006E
    byte Byte01;
    // 0x0400006F
    byte Byte02;
    // 0x04000070
    byte Byte03;
    // 0x04000071
    byte Byte04;
    // 0x04000072
    byte Byte05;
    // 0x04000073
    byte Byte06;
    // 0x04000074
    byte Byte07;
    // 0x04000075
    byte Byte08;
    // 0x04000076
    byte Byte09;
    // 0x04000077
    byte Byte10;
    // 0x04000078
    byte Byte11;
    // 0x04000079
    byte Byte12;
    // 0x0400007A
    byte Byte13;
    // 0x0400007B
    byte Byte14;
    // 0x0400007C
    byte Byte15;
  }

namespace System.Buffers.Text
{
  // token 0x0200001F
  public sealed interface Utf8Formatter
  {
    // 0x04000068
    uint[] DayAbbreviations;
    // 0x04000069
    uint[] DayAbbreviationsLowercase;
    // 0x0400006A
    uint[] MonthAbbreviations;
    // 0x0400006B
    uint[] MonthAbbreviationsLowercase;
    // 0x060000BD  slot 65535  RVA 0x04E67A08
    public static bool TryFormat(bool value, System.Span<byte> destination, int bytesWritten, System.Buffers.StandardFormat format);
    // 0x060000BE  slot 65535  RVA 0x04E67D90
    public static bool TryFormat(System.DateTimeOffset value, System.Span<byte> destination, int bytesWritten, System.Buffers.StandardFormat format);
    // 0x060000BF  slot 65535  RVA 0x04E69B30
    public static bool TryFormat(System.DateTime value, System.Span<byte> destination, int bytesWritten, System.Buffers.StandardFormat format);
    // 0x060000C0  slot 65535  RVA 0x04E69430
    private static bool TryFormatDateTimeG(System.DateTime value, System.TimeSpan offset, System.Span<byte> destination, int bytesWritten);
    // 0x060000C1  slot 65535  RVA 0x04E68B88
    private static bool TryFormatDateTimeO(System.DateTime value, System.TimeSpan offset, System.Span<byte> destination, int bytesWritten);
    // 0x060000C2  slot 65535  RVA 0x04E68038
    private static bool TryFormatDateTimeR(System.DateTime value, System.Span<byte> destination, int bytesWritten);
    // 0x060000C3  slot 65535  RVA 0x04E685E0
    private static bool TryFormatDateTimeL(System.DateTime value, System.Span<byte> destination, int bytesWritten);
    // 0x060000C4  slot 65535  RVA 0x04E69D98
    public static bool TryFormat(System.Decimal value, System.Span<byte> destination, int bytesWritten, System.Buffers.StandardFormat format);
    // 0x060000C5  slot 65535  RVA 0x04E6A880
    private static bool TryFormatDecimalE(System.NumberBuffer number, System.Span<byte> destination, int bytesWritten, byte precision, byte exponentSymbol);
    // 0x060000C6  slot 65535  RVA 0x04E6A4DC
    private static bool TryFormatDecimalF(System.NumberBuffer number, System.Span<byte> destination, int bytesWritten, byte precision);
    // 0x060000C7  slot 65535  RVA 0x04E6A1B4
    private static bool TryFormatDecimalG(System.NumberBuffer number, System.Span<byte> destination, int bytesWritten);
    // 0x060000C8  slot 65535  RVA 0x04E6ABD0
    public static bool TryFormat(double value, System.Span<byte> destination, int bytesWritten, System.Buffers.StandardFormat format);
    // 0x060000C9  slot 65535  RVA 0x04E6ACA0
    public static bool TryFormat(float value, System.Span<byte> destination, int bytesWritten, System.Buffers.StandardFormat format);
    // 0x060000CA  slot 65535  no body
    private static bool TryFormatFloatingPoint(T value, System.Span<byte> destination, int bytesWritten, System.Buffers.StandardFormat format);
    // 0x060000CB  slot 65535  RVA 0x04E6AD70
    public static bool TryFormat(System.Guid value, System.Span<byte> destination, int bytesWritten, System.Buffers.StandardFormat format);
    // 0x060000CC  slot 65535  RVA 0x04E6BD44
    public static bool TryFormat(byte value, System.Span<byte> destination, int bytesWritten, System.Buffers.StandardFormat format);
    // 0x060000CD  slot 65535  RVA 0x04E6C3E8
    public static bool TryFormat(sbyte value, System.Span<byte> destination, int bytesWritten, System.Buffers.StandardFormat format);
    // 0x060000CE  slot 65535  RVA 0x04E6D178
    public static bool TryFormat(ushort value, System.Span<byte> destination, int bytesWritten, System.Buffers.StandardFormat format);
    // 0x060000CF  slot 65535  RVA 0x04E6D868
    public static bool TryFormat(short value, System.Span<byte> destination, int bytesWritten, System.Buffers.StandardFormat format);
    // 0x060000D0  slot 65535  RVA 0x04E6E640
    public static bool TryFormat(uint value, System.Span<byte> destination, int bytesWritten, System.Buffers.StandardFormat format);
    // 0x060000D1  slot 65535  RVA 0x04E6EDDC
    public static bool TryFormat(int value, System.Span<byte> destination, int bytesWritten, System.Buffers.StandardFormat format);
    // 0x060000D2  slot 65535  RVA 0x04E6FC38
    public static bool TryFormat(ulong value, System.Span<byte> destination, int bytesWritten, System.Buffers.StandardFormat format);
    // 0x060000D3  slot 65535  RVA 0x04E7047C
    public static bool TryFormat(long value, System.Span<byte> destination, int bytesWritten, System.Buffers.StandardFormat format);
    // 0x060000D4  slot 65535  RVA 0x04E71490
    private static bool TryFormatInt64(long value, ulong mask, System.Span<byte> destination, int bytesWritten, System.Buffers.StandardFormat format);
    // 0x060000D5  slot 65535  RVA 0x04E72620
    private static bool TryFormatInt64D(long value, byte precision, System.Span<byte> destination, int bytesWritten);
    // 0x060000D6  slot 65535  RVA 0x04E72B70
    private static bool TryFormatInt64Default(long value, System.Span<byte> destination, int bytesWritten);
    // 0x060000D7  slot 65535  RVA 0x04E74868
    private static bool TryFormatInt32MultipleDigits(int value, System.Span<byte> destination, int bytesWritten);
    // 0x060000D8  slot 65535  RVA 0x04E74CC0
    private static bool TryFormatInt64MultipleDigits(long value, System.Span<byte> destination, int bytesWritten);
    // 0x060000D9  slot 65535  RVA 0x04E73AE4
    private static bool TryFormatInt64MoreThanNegativeBillionMaxUInt(long value, System.Span<byte> destination, int bytesWritten);
    // 0x060000DA  slot 65535  RVA 0x04E74370
    private static bool TryFormatInt64LessThanNegativeBillionMaxUInt(long value, System.Span<byte> destination, int bytesWritten);
    // 0x060000DB  slot 65535  RVA 0x04E751C0
    private static bool TryFormatInt64N(long value, byte precision, System.Span<byte> destination, int bytesWritten);
    // 0x060000DC  slot 65535  RVA 0x04E75794
    private static bool TryFormatUInt64(ulong value, System.Span<byte> destination, int bytesWritten, System.Buffers.StandardFormat format);
    // 0x060000DD  slot 65535  RVA 0x04E726E8
    private static bool TryFormatUInt64D(ulong value, byte precision, System.Span<byte> destination, bool insertNegationSign, int bytesWritten);
    // 0x060000DE  slot 65535  RVA 0x04E7604C
    private static bool TryFormatUInt64Default(ulong value, System.Span<byte> destination, int bytesWritten);
    // 0x060000DF  slot 65535  RVA 0x04E7667C
    private static bool TryFormatUInt32SingleDigit(uint value, System.Span<byte> destination, int bytesWritten);
    // 0x060000E0  slot 65535  RVA 0x04E7670C
    private static bool TryFormatUInt32MultipleDigits(uint value, System.Span<byte> destination, int bytesWritten);
    // 0x060000E1  slot 65535  RVA 0x04E7693C
    private static bool TryFormatUInt64MultipleDigits(ulong value, System.Span<byte> destination, int bytesWritten);
    // 0x060000E2  slot 65535  RVA 0x04E73740
    private static bool TryFormatUInt64LessThanBillionMaxUInt(ulong value, System.Span<byte> destination, int bytesWritten);
    // 0x060000E3  slot 65535  RVA 0x04E73EBC
    private static bool TryFormatUInt64MoreThanBillionMaxUInt(ulong value, System.Span<byte> destination, int bytesWritten);
    // 0x060000E4  slot 65535  RVA 0x04E75288
    private static bool TryFormatUInt64N(ulong value, byte precision, System.Span<byte> destination, bool insertNegationSign, int bytesWritten);
    // 0x060000E5  slot 65535  RVA 0x04E72478
    private static bool TryFormatUInt64X(ulong value, byte precision, bool useLower, System.Span<byte> destination, int bytesWritten);
    // 0x060000E6  slot 65535  RVA 0x04E76BC0
    public static bool TryFormat(System.TimeSpan value, System.Span<byte> destination, int bytesWritten, System.Buffers.StandardFormat format);
    // 0x060000E7  slot 65535  RVA 0x04E7761C
    private static void .cctor();
  }
}

namespace System.Buffers.Binary
{
  // token 0x02000021
  public sealed interface BinaryPrimitives
  {
    // 0x060000E8  slot 65535  RVA 0x04E61908
    public static uint ReverseEndianness(uint value);
    // 0x060000E9  slot 65535  RVA 0x04E61910
    public static void WriteUInt32BigEndian(System.Span<byte> destination, uint value);
    // 0x060000EA  slot 65535  RVA 0x04E619D0
    public static bool TryWriteUInt32BigEndian(System.Span<byte> destination, uint value);
  }
}

  // token 0x02000023
  private sealed struct __StaticArrayInitTypeSize=15
  {
  }

  // token 0x02000024
  private sealed struct __StaticArrayInitTypeSize=28
  {
  }

  // token 0x02000025
  private sealed struct __StaticArrayInitTypeSize=42
  {
  }

  // token 0x02000026
  private sealed struct __StaticArrayInitTypeSize=48
  {
  }

  // token 0x02000027
  private sealed struct __StaticArrayInitTypeSize=240
  {
  }

  // token 0x02000028
  private sealed struct __StaticArrayInitTypeSize=336
  {
  }

  // token 0x02000022
  internal sealed class <PrivateImplementationDetails>
  {
    // 0x0400007D
    __StaticArrayInitTypeSize=336 2B2055E39CBB1C111FB5C1C05492B3E5AAC607ED;
    // 0x0400007E
    __StaticArrayInitTypeSize=240 608454F961E288A48E34666C94032BEDEFD399E1;
    // 0x0400007F
    __StaticArrayInitTypeSize=48 B8B960BE929E7BAB90AE2CAEF2468C56CD5414C1;
    // 0x04000080
    __StaticArrayInitTypeSize=28 BD20BFA840DDF83194ECD4397DA071ECD4C1C72F;
    // 0x04000081
    __StaticArrayInitTypeSize=15 C3FB1115E83603E7E71244A6F2D43E22B790B5D1;
    // 0x04000082
    __StaticArrayInitTypeSize=48 C4C38BC485A320D4B7D737DB85E705077FA38BEF;
    // 0x04000083
    __StaticArrayInitTypeSize=42 DB5930245CE35BDE5EDC35035275D8DD55E139CF;
    // 0x04000084
    __StaticArrayInitTypeSize=28 EE0B1C00D481FCA3559F2937C3DD3127C35B2FE3;
  }