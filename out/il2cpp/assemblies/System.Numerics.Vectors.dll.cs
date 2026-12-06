// System.Numerics.Vectors.dll (9 types)


  // token 0x02000001
  internal class <Module>
  {
  }

  // token 0x02000002
  internal sealed interface SR
  {
    // 0x06000001  slot 65535  RVA 0x04F465B0
    internal static string Format(string resourceFormat, object p1);
  }

namespace System.Numerics
{
  // token 0x02000003
  internal class ConstantHelper
  {
    // 0x06000002  slot 65535  RVA 0x04F464A4
    public static byte GetByteWithAllBitsSet();
    // 0x06000003  slot 65535  RVA 0x04F464AC
    public static sbyte GetSByteWithAllBitsSet();
    // 0x06000004  slot 65535  RVA 0x04F464B4
    public static ushort GetUInt16WithAllBitsSet();
    // 0x06000005  slot 65535  RVA 0x04F464BC
    public static short GetInt16WithAllBitsSet();
    // 0x06000006  slot 65535  RVA 0x04F464C4
    public static uint GetUInt32WithAllBitsSet();
    // 0x06000007  slot 65535  RVA 0x04F464CC
    public static int GetInt32WithAllBitsSet();
    // 0x06000008  slot 65535  RVA 0x04F464D4
    public static ulong GetUInt64WithAllBitsSet();
    // 0x06000009  slot 65535  RVA 0x04F464DC
    public static long GetInt64WithAllBitsSet();
    // 0x0600000A  slot 65535  RVA 0x04F464E4
    public static float GetSingleWithAllBitsSet();
    // 0x0600000B  slot 65535  RVA 0x04F464F0
    public static double GetDoubleWithAllBitsSet();
  }
}

namespace System.Numerics
{
  // token 0x02000004
  internal class JitIntrinsicAttribute : System.Attribute
  {
    // 0x0600000C  slot 65535  RVA 0x04F465A8
    public void .ctor();
  }
}

namespace System.Numerics
{
  // token 0x02000005
  internal sealed struct Register
  {
    // 0x04000001
    byte byte_0;
    // 0x04000002
    byte byte_1;
    // 0x04000003
    byte byte_2;
    // 0x04000004
    byte byte_3;
    // 0x04000005
    byte byte_4;
    // 0x04000006
    byte byte_5;
    // 0x04000007
    byte byte_6;
    // 0x04000008
    byte byte_7;
    // 0x04000009
    byte byte_8;
    // 0x0400000A
    byte byte_9;
    // 0x0400000B
    byte byte_10;
    // 0x0400000C
    byte byte_11;
    // 0x0400000D
    byte byte_12;
    // 0x0400000E
    byte byte_13;
    // 0x0400000F
    byte byte_14;
    // 0x04000010
    byte byte_15;
    // 0x04000011
    sbyte sbyte_0;
    // 0x04000012
    sbyte sbyte_1;
    // 0x04000013
    sbyte sbyte_2;
    // 0x04000014
    sbyte sbyte_3;
    // 0x04000015
    sbyte sbyte_4;
    // 0x04000016
    sbyte sbyte_5;
    // 0x04000017
    sbyte sbyte_6;
    // 0x04000018
    sbyte sbyte_7;
    // 0x04000019
    sbyte sbyte_8;
    // 0x0400001A
    sbyte sbyte_9;
    // 0x0400001B
    sbyte sbyte_10;
    // 0x0400001C
    sbyte sbyte_11;
    // 0x0400001D
    sbyte sbyte_12;
    // 0x0400001E
    sbyte sbyte_13;
    // 0x0400001F
    sbyte sbyte_14;
    // 0x04000020
    sbyte sbyte_15;
    // 0x04000021
    ushort uint16_0;
    // 0x04000022
    ushort uint16_1;
    // 0x04000023
    ushort uint16_2;
    // 0x04000024
    ushort uint16_3;
    // 0x04000025
    ushort uint16_4;
    // 0x04000026
    ushort uint16_5;
    // 0x04000027
    ushort uint16_6;
    // 0x04000028
    ushort uint16_7;
    // 0x04000029
    short int16_0;
    // 0x0400002A
    short int16_1;
    // 0x0400002B
    short int16_2;
    // 0x0400002C
    short int16_3;
    // 0x0400002D
    short int16_4;
    // 0x0400002E
    short int16_5;
    // 0x0400002F
    short int16_6;
    // 0x04000030
    short int16_7;
    // 0x04000031
    uint uint32_0;
    // 0x04000032
    uint uint32_1;
    // 0x04000033
    uint uint32_2;
    // 0x04000034
    uint uint32_3;
    // 0x04000035
    int int32_0;
    // 0x04000036
    int int32_1;
    // 0x04000037
    int int32_2;
    // 0x04000038
    int int32_3;
    // 0x04000039
    ulong uint64_0;
    // 0x0400003A
    ulong uint64_1;
    // 0x0400003B
    long int64_0;
    // 0x0400003C
    long int64_1;
    // 0x0400003D
    float single_0;
    // 0x0400003E
    float single_1;
    // 0x0400003F
    float single_2;
    // 0x04000040
    float single_3;
    // 0x04000041
    double double_0;
    // 0x04000042
    double double_1;
  }
}

  // token 0x02000007
  private sealed struct VectorSizeHelper
  {
    // 0x04000048
    System.Numerics.Vector<T> _placeholder;
    // 0x04000049
    byte _byte;
  }

namespace System.Numerics
{
  // token 0x02000006
  public sealed struct Vector`1
  {
    // 0x04000043
    System.Numerics.Register register;
    // 0x04000044
    int s_count;
    // 0x04000045
    System.Numerics.Vector<T> zero;
    // 0x04000046
    System.Numerics.Vector<T> one;
    // 0x04000047
    System.Numerics.Vector<T> allOnes;
    // 0x0600000D  slot 65535  no body
    public static int get_Count();
    // 0x0600000E  slot 65535  no body
    public static System.Numerics.Vector<T> get_Zero();
    // 0x0600000F  slot 65535  no body
    private static int InitializeCount();
    // 0x06000010  slot 65535  no body
    public void .ctor(T value);
    // 0x06000011  slot 65535  no body
    internal void .ctor(void* dataPointer);
    // 0x06000012  slot 65535  no body
    internal void .ctor(void* dataPointer, int offset);
    // 0x06000013  slot 65535  no body
    private void .ctor(System.Numerics.Register existingRegister);
    // 0x06000014  slot 65535  no body
    public T get_Item(int index);
    // 0x06000015  slot 0  no body
    public virtual bool Equals(object obj);
    // 0x06000016  slot 4  no body
    public virtual sealed bool Equals(System.Numerics.Vector<T> other);
    // 0x06000017  slot 2  no body
    public virtual int GetHashCode();
    // 0x06000018  slot 3  no body
    public virtual string ToString();
    // 0x06000019  slot 5  no body
    public virtual sealed string ToString(string format, System.IFormatProvider formatProvider);
    // 0x0600001A  slot 65535  no body
    public static bool op_Equality(System.Numerics.Vector<T> left, System.Numerics.Vector<T> right);
    // 0x0600001B  slot 65535  no body
    public static bool op_Inequality(System.Numerics.Vector<T> left, System.Numerics.Vector<T> right);
    // 0x0600001C  slot 65535  no body
    public static System.Numerics.Vector<byte> op_Explicit(System.Numerics.Vector<T> value);
    // 0x0600001D  slot 65535  no body
    public static System.Numerics.Vector<ulong> op_Explicit(System.Numerics.Vector<T> value);
    // 0x0600001E  slot 65535  no body
    internal static System.Numerics.Vector<T> Equals(System.Numerics.Vector<T> left, System.Numerics.Vector<T> right);
    // 0x0600001F  slot 65535  no body
    private static bool ScalarEquals(T left, T right);
    // 0x06000020  slot 65535  no body
    private static T GetZeroValue();
    // 0x06000021  slot 65535  no body
    private static T GetOneValue();
    // 0x06000022  slot 65535  no body
    private static T GetAllBitsSetValue();
    // 0x06000023  slot 65535  no body
    private static void .cctor();
    // 0x17000001
    public T Count { get; set; }
    // 0x17000002
    public T Zero { get; set; }
    // 0x17000003
    public T Item { get; set; }
  }
}

namespace System.Numerics
{
  // token 0x02000008
  public sealed interface Vector
  {
    // 0x06000024  slot 65535  no body
    public static System.Numerics.Vector<T> Equals(System.Numerics.Vector<T> left, System.Numerics.Vector<T> right);
    // 0x06000025  slot 65535  RVA 0x04F4662C
    public static bool get_IsHardwareAccelerated();
    // 0x06000026  slot 65535  no body
    public static System.Numerics.Vector<byte> AsVectorByte(System.Numerics.Vector<T> value);
    // 0x06000027  slot 65535  no body
    public static System.Numerics.Vector<ulong> AsVectorUInt64(System.Numerics.Vector<T> value);
    // 0x17000004
    public T IsHardwareAccelerated { get; set; }
  }
}

namespace System.Numerics.Hashing
{
  // token 0x02000009
  internal sealed interface HashHelpers
  {
    // 0x0400004A
    int RandomSeed;
    // 0x06000028  slot 65535  RVA 0x04F464FC
    public static int Combine(int h1, int h2);
    // 0x06000029  slot 65535  RVA 0x04F4650C
    private static void .cctor();
  }
}