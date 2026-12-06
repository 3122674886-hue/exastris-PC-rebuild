// ZString.dll (98 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace Microsoft.CodeAnalysis
{
  // token 0x02000002
  internal sealed class EmbeddedAttribute : System.Attribute
  {
    // 0x06000001  slot 65535  RVA 0x048E2BDC
    public void .ctor();
  }
}

namespace System.Runtime.CompilerServices
{
  // token 0x02000003
  internal sealed class IsReadOnlyAttribute : System.Attribute
  {
    // 0x06000002  slot 65535  RVA 0x048E550C
    public void .ctor();
  }
}

namespace System.Runtime.CompilerServices
{
  // token 0x02000004
  internal sealed class IsByRefLikeAttribute : System.Attribute
  {
    // 0x06000003  slot 65535  RVA 0x048E5504
    public void .ctor();
  }
}

namespace System
{
  // token 0x02000005
  internal sealed interface BufferEx
  {
    // 0x06000004  slot 65535  RVA 0x048E29D0
    internal static void ZeroMemory(byte* dest, uint len);
    // 0x06000005  slot 65535  RVA 0x048E29F8
    internal static void Memcpy(byte* dest, byte* src, int len);
  }
}

  // token 0x02000007
  private sealed struct DecimalBits
  {
    // 0x04000002
    int flags;
    // 0x04000003
    int hi;
    // 0x04000004
    int lo;
    // 0x04000005
    int mid;
  }

  // token 0x02000008
  private sealed struct DecCalc
  {
    // 0x04000006
    uint TenToPowerNine;
    // 0x04000007
    uint uflags;
    // 0x04000008
    uint uhi;
    // 0x04000009
    uint ulo;
    // 0x0400000A
    uint umid;
    // 0x0400000B
    ulong ulomidLE;
    // 0x0600000D  slot 65535  RVA 0x04EDA0D0
    internal static uint DecDivMod1E9(DecCalc value);
  }

namespace System
{
  // token 0x02000006
  internal sealed interface DecimalEx
  {
    // 0x04000001
    int ScaleShift;
    // 0x06000006  slot 65535  RVA 0x048E2A18
    private static DecCalc AsMutable(System.Decimal d);
    // 0x06000007  slot 65535  RVA 0x048E2A58
    internal static uint High(System.Decimal value);
    // 0x06000008  slot 65535  RVA 0x048E2A98
    internal static uint Low(System.Decimal value);
    // 0x06000009  slot 65535  RVA 0x048E2AD8
    internal static uint Mid(System.Decimal value);
    // 0x0600000A  slot 65535  RVA 0x048E2B18
    internal static bool IsNegative(System.Decimal value);
    // 0x0600000B  slot 65535  RVA 0x048E2B58
    internal static int Scale(System.Decimal value);
    // 0x0600000C  slot 65535  RVA 0x048E2B98
    internal static uint DecDivMod1E9(System.Decimal value);
  }
}

namespace System
{
  // token 0x02000009
  internal sealed interface FloatEx
  {
    // 0x0600000E  slot 65535  RVA 0x048E3E14
    public static bool IsFinite(double d);
    // 0x0600000F  slot 65535  RVA 0x048E3E90
    public static bool IsNegative(double d);
    // 0x06000010  slot 65535  RVA 0x048E3F04
    public static bool IsFinite(float f);
    // 0x06000011  slot 65535  RVA 0x048E3F18
    public static bool IsNegative(float f);
    // 0x06000012  slot 65535  RVA 0x048E3F24
    public static int SingleToInt32Bits(float value);
  }
}

namespace System
{
  // token 0x0200000A
  internal sealed struct GuidEx
  {
    // 0x0400000C
    int _a;
    // 0x0400000D
    short _b;
    // 0x0400000E
    short _c;
    // 0x0400000F
    byte _d;
    // 0x04000010
    byte _e;
    // 0x04000011
    byte _f;
    // 0x04000012
    byte _g;
    // 0x04000013
    byte _h;
    // 0x04000014
    byte _i;
    // 0x04000015
    byte _j;
    // 0x04000016
    byte _k;
    // 0x06000013  slot 65535  RVA 0x048E45B0
    private static int HexsToChars(char* guidChars, int a, int b);
    // 0x06000014  slot 65535  RVA 0x048E461C
    private static int HexsToCharsHexOutput(char* guidChars, int a, int b);
    // 0x06000015  slot 65535  RVA 0x048E46A8
    public bool TryFormat(System.Span<char> destination, int charsWritten, System.ReadOnlySpan<char> format);
  }
}

  // token 0x0200000C
  public sealed enum Casing
  {
    // 0x04000017
    uint value__;
    // 0x04000018
    Casing Upper;
    // 0x04000019
    Casing Lower;
  }

namespace System
{
  // token 0x0200000B
  internal sealed interface HexConverter
  {
    // 0x06000016  slot 65535  RVA 0x048E4B80
    public static void ToBytesBuffer(byte value, System.Span<byte> buffer, int startingIndex, Casing casing);
    // 0x06000017  slot 65535  RVA 0x048E4C38
    public static void ToCharsBuffer(byte value, System.Span<char> buffer, int startingIndex, Casing casing);
    // 0x06000018  slot 65535  RVA 0x048E4CF4
    public static string ToString(System.ReadOnlySpan<byte> bytes, Casing casing);
    // 0x06000019  slot 65535  RVA 0x048E4F90
    public static char ToCharUpper(int value);
    // 0x0600001A  slot 65535  RVA 0x048E4FA8
    public static char ToCharLower(int value);
  }
}

namespace System
{
  // token 0x0200000D
  internal sealed interface InternalSpanEx
  {
    // 0x0600001B  slot 65535  RVA 0x048E50F4
    internal static bool EqualsOrdinalIgnoreCase(System.ReadOnlySpan<char> span, System.ReadOnlySpan<char> value);
    // 0x0600001C  slot 65535  RVA 0x048E51E4
    private static bool EqualsOrdinalIgnoreCase(char charA, char charB, int length);
    // 0x0600001D  slot 65535  RVA 0x048E5478
    internal static bool AllCharsInUInt32AreAscii(uint value);
    // 0x0600001E  slot 65535  RVA 0x048E5484
    internal static bool AllCharsInUInt64AreAscii(ulong value);
    // 0x0600001F  slot 65535  RVA 0x048E5490
    internal static bool UInt32OrdinalIgnoreCaseAscii(uint valueA, uint valueB);
    // 0x06000020  slot 65535  RVA 0x048E54C8
    internal static bool UInt64OrdinalIgnoreCaseAscii(ulong valueA, ulong valueB);
    // 0x06000021  slot 65535  RVA 0x048E53CC
    private static bool EqualsOrdinalIgnoreCaseNonAscii(char charA, char charB, int length);
  }
}

namespace System
{
  // token 0x0200000E
  internal sealed interface MathEx
  {
    // 0x06000022  slot 65535  RVA 0x048E5514
    public static uint DivRem(uint a, uint b, uint result);
    // 0x06000023  slot 65535  RVA 0x048E5528
    public static ulong DivRem(ulong a, ulong b, ulong result);
    // 0x06000024  slot 65535  RVA 0x048E553C
    public static int DivRem(int a, int b, int result);
    // 0x06000025  slot 65535  RVA 0x048E5550
    public static long DivRem(long a, long b, long result);
    // 0x06000026  slot 65535  RVA 0x048E5564
    public static byte Clamp(byte value, byte min, byte max);
    // 0x06000027  slot 65535  RVA 0x048E55F0
    public static System.Decimal Clamp(System.Decimal value, System.Decimal min, System.Decimal max);
    // 0x06000028  slot 65535  RVA 0x048E5738
    public static double Clamp(double value, double min, double max);
    // 0x06000029  slot 65535  RVA 0x048E57C4
    public static short Clamp(short value, short min, short max);
    // 0x0600002A  slot 65535  RVA 0x048E5850
    public static int Clamp(int value, int min, int max);
    // 0x0600002B  slot 65535  RVA 0x048E58D4
    public static long Clamp(long value, long min, long max);
    // 0x0600002C  slot 65535  RVA 0x048E5958
    public static sbyte Clamp(sbyte value, sbyte min, sbyte max);
    // 0x0600002D  slot 65535  RVA 0x048E59E4
    public static float Clamp(float value, float min, float max);
    // 0x0600002E  slot 65535  RVA 0x048E5A70
    public static ushort Clamp(ushort value, ushort min, ushort max);
    // 0x0600002F  slot 65535  RVA 0x048E5AFC
    public static uint Clamp(uint value, uint min, uint max);
    // 0x06000030  slot 65535  RVA 0x048E5B80
    public static ulong Clamp(ulong value, ulong min, ulong max);
    // 0x06000031  slot 65535  no body
    private static void ThrowMinMaxException(T min, T max);
  }
}

  // token 0x02000011
  public sealed struct <_blocks>e__FixedBuffer
  {
    // 0x04000046
    uint FixedElementField;
  }

  // token 0x02000010
  internal sealed struct BigInteger
  {
    // 0x0400003C
    int BitsForLongestBinaryMantissa;
    // 0x0400003D
    int BitsForLongestDigitSequence;
    // 0x0400003E
    int MaxBits;
    // 0x0400003F
    int BitsPerBlock;
    // 0x04000040
    int MaxBlockCount;
    // 0x04000041
    uint[] s_Pow10UInt32Table;
    // 0x04000042
    int[] s_Pow10BigNumTableIndices;
    // 0x04000043
    uint[] s_Pow10BigNumTable;
    // 0x04000044
    int _length;
    // 0x04000045
    <_blocks>e__FixedBuffer _blocks;
    // 0x060000A6  slot 65535  RVA 0x04EDA13C
    public static void Add(BigInteger lhs, BigInteger rhs, BigInteger result);
    // 0x060000A7  slot 65535  RVA 0x04EDA200
    public static int Compare(BigInteger lhs, BigInteger rhs);
    // 0x060000A8  slot 65535  RVA 0x04EDA258
    public static uint CountSignificantBits(uint value);
    // 0x060000A9  slot 65535  RVA 0x04EDA278
    public static uint CountSignificantBits(ulong value);
    // 0x060000AA  slot 65535  RVA 0x04EDA2C8
    public static uint CountSignificantBits(BigInteger value);
    // 0x060000AB  slot 65535  RVA 0x04EDA374
    public static void DivRem(BigInteger lhs, BigInteger rhs, BigInteger quo, BigInteger rem);
    // 0x060000AC  slot 65535  RVA 0x04EDAACC
    public static uint HeuristicDivide(BigInteger dividend, BigInteger divisor);
    // 0x060000AD  slot 65535  RVA 0x04EDAC5C
    public static void Multiply(BigInteger lhs, uint value, BigInteger result);
    // 0x060000AE  slot 65535  RVA 0x04EDAD70
    public static void Multiply(BigInteger lhs, BigInteger rhs, BigInteger result);
    // 0x060000AF  slot 65535  RVA 0x04EDAFBC
    public static void Pow2(uint exponent, BigInteger result);
    // 0x060000B0  slot 65535  RVA 0x04EDB098
    public static void Pow10(uint exponent, BigInteger result);
    // 0x060000B1  slot 65535  RVA 0x04EDAA80
    private static uint AddDivisor(BigInteger lhs, int lhsStartIndex, BigInteger rhs);
    // 0x060000B2  slot 65535  RVA 0x04EDA9E0
    private static bool DivideGuessTooBig(ulong q, ulong valHi, uint valLo, uint divHi, uint divLo);
    // 0x060000B3  slot 65535  RVA 0x04EDAA2C
    private static uint SubtractDivisor(BigInteger lhs, int lhsStartIndex, BigInteger rhs, ulong q);
    // 0x060000B4  slot 65535  RVA 0x04EDB238
    public void Add(uint value);
    // 0x060000B5  slot 65535  RVA 0x04EDB314
    public uint GetBlock(uint index);
    // 0x060000B6  slot 65535  RVA 0x04EDB320
    public int GetLength();
    // 0x060000B7  slot 65535  RVA 0x04EDAF58
    public bool IsOne();
    // 0x060000B8  slot 65535  RVA 0x04EDA364
    public bool IsZero();
    // 0x060000B9  slot 65535  RVA 0x04EDB328
    public void Multiply(uint value);
    // 0x060000BA  slot 65535  RVA 0x04EDB39C
    public void Multiply(BigInteger value);
    // 0x060000BB  slot 65535  RVA 0x04EDB438
    public void Multiply10();
    // 0x060000BC  slot 65535  RVA 0x04EDB490
    public void MultiplyPow10(uint exponent);
    // 0x060000BD  slot 65535  RVA 0x04EDA900
    public static void SetUInt32(BigInteger result, uint value);
    // 0x060000BE  slot 65535  RVA 0x04EDB54C
    public static void SetUInt64(BigInteger result, ulong value);
    // 0x060000BF  slot 65535  RVA 0x04EDA980
    public static void SetValue(BigInteger result, BigInteger value);
    // 0x060000C0  slot 65535  RVA 0x04EDA8F8
    public static void SetZero(BigInteger result);
    // 0x060000C1  slot 65535  RVA 0x04EDB5E0
    public void ShiftLeft(uint shift);
    // 0x060000C2  slot 65535  RVA 0x04EDB784
    public ulong ToUInt64();
    // 0x060000C3  slot 65535  RVA 0x04EDAF7C
    private uint* GetBlocksPointer();
    // 0x060000C4  slot 65535  RVA 0x04EDB088
    private static uint DivRem32(uint value, uint remainder);
    // 0x060000C5  slot 65535  RVA 0x04EDB7B0
    private static void .cctor();
  }

  // token 0x02000012
  internal sealed struct DiyFp
  {
    // 0x04000047
    int DoubleImplicitBitIndex;
    // 0x04000048
    int SingleImplicitBitIndex;
    // 0x04000049
    int SignificandSize;
    // 0x0400004A
    ulong f;
    // 0x0400004B
    int e;
    // 0x060000C6  slot 65535  RVA 0x04EDB8D4
    public static DiyFp CreateAndGetBoundaries(double value, DiyFp mMinus, DiyFp mPlus);
    // 0x060000C7  slot 65535  RVA 0x04EDBA54
    public static DiyFp CreateAndGetBoundaries(float value, DiyFp mMinus, DiyFp mPlus);
    // 0x060000C8  slot 65535  RVA 0x04EDB920
    public void .ctor(double value);
    // 0x060000C9  slot 65535  RVA 0x04EDBAA0
    public void .ctor(float value);
    // 0x060000CA  slot 65535  RVA 0x04EDBB24
    public void .ctor(ulong f, int e);
    // 0x060000CB  slot 65535  RVA 0x04EDBB30
    public DiyFp Multiply(DiyFp other);
    // 0x060000CC  slot 65535  RVA 0x04EDBB8C
    public DiyFp Normalize();
    // 0x060000CD  slot 65535  RVA 0x04EDBBEC
    public DiyFp Subtract(DiyFp other);
    // 0x060000CE  slot 65535  RVA 0x04EDB9A0
    private void GetBoundaries(int implicitBitIndex, DiyFp mMinus, DiyFp mPlus);
  }

  // token 0x02000013
  internal sealed interface Grisu3
  {
    // 0x0400004C
    int CachedPowersDecimalExponentDistance;
    // 0x0400004D
    int CachedPowersMinDecimalExponent;
    // 0x0400004E
    int CachedPowersPowerMaxDecimalExponent;
    // 0x0400004F
    int CachedPowersOffset;
    // 0x04000050
    double D1Log210;
    // 0x04000051
    int MaximalTargetExponent;
    // 0x04000052
    int MinimalTargetExponent;
    // 0x04000053
    short[] s_CachedPowersBinaryExponent;
    // 0x04000054
    short[] s_CachedPowersDecimalExponent;
    // 0x04000055
    ulong[] s_CachedPowersSignificand;
    // 0x04000056
    uint[] s_SmallPowersOfTen;
    // 0x060000CF  slot 65535  RVA 0x04EDBD60
    private static bool IsNegative(double d);
    // 0x060000D0  slot 65535  RVA 0x04EDBDD4
    private static bool IsNegativeInfinity(float f);
    // 0x060000D1  slot 65535  RVA 0x04EDBDE8
    public static bool TryRunDouble(double value, int requestedDigits, NumberBuffer number);
    // 0x060000D2  slot 65535  RVA 0x04EDC240
    public static bool TryRunSingle(float value, int requestedDigits, NumberBuffer number);
    // 0x060000D3  slot 65535  RVA 0x04EDC148
    private static bool TryRunCounted(DiyFp w, int requestedDigits, System.Span<byte> buffer, int length, int decimalExponent);
    // 0x060000D4  slot 65535  RVA 0x04EDC01C
    private static bool TryRunShortest(DiyFp boundaryMinus, DiyFp w, DiyFp boundaryPlus, System.Span<byte> buffer, int length, int decimalExponent);
    // 0x060000D5  slot 65535  RVA 0x04EDCC20
    private static uint BiggestPowerTen(uint number, int numberBits, int exponentPlusOne);
    // 0x060000D6  slot 65535  RVA 0x04EDC5D0
    private static bool TryDigitGenCounted(DiyFp w, int requestedDigits, System.Span<byte> buffer, int length, int kappa);
    // 0x060000D7  slot 65535  RVA 0x04EDC948
    private static bool TryDigitGenShortest(DiyFp low, DiyFp w, DiyFp high, System.Span<byte> buffer, int length, int kappa);
    // 0x060000D8  slot 65535  RVA 0x04EDC478
    private static DiyFp GetCachedPowerForBinaryExponentRange(int minExponent, int maxExponent, int decimalExponent);
    // 0x060000D9  slot 65535  RVA 0x04EDCD24
    private static bool TryRoundWeedCounted(System.Span<byte> buffer, int length, ulong rest, ulong tenKappa, ulong unit, int kappa);
    // 0x060000DA  slot 65535  RVA 0x04EDCEAC
    private static bool TryRoundWeedShortest(System.Span<byte> buffer, int length, ulong distanceTooHighW, ulong unsafeInterval, ulong rest, ulong tenKappa, ulong unit);
    // 0x060000DB  slot 65535  RVA 0x04EDD01C
    private static void .cctor();
  }

  // token 0x02000014
  internal sealed struct NumberBuffer
  {
    // 0x04000057
    int DigitsCount;
    // 0x04000058
    int Scale;
    // 0x04000059
    bool IsNegative;
    // 0x0400005A
    bool HasNonZeroTail;
    // 0x0400005B
    NumberBufferKind Kind;
    // 0x0400005C
    System.Span<byte> Digits;
    // 0x060000DC  slot 65535  RVA 0x04EDD190
    public void .ctor(NumberBufferKind kind, byte* digits, int digitsLength);
    // 0x060000DD  slot 65535  RVA 0x04EDD258
    public void CheckConsistency();
    // 0x060000DE  slot 65535  RVA 0x04EDD25C
    public byte* GetDigitsPointer();
    // 0x060000DF  slot 3  RVA 0x04EDD2B8
    public virtual string ToString();
  }

  // token 0x02000015
  internal sealed enum NumberBufferKind
  {
    // 0x0400005D
    byte value__;
    // 0x0400005E
    NumberBufferKind Unknown;
    // 0x0400005F
    NumberBufferKind Integer;
    // 0x04000060
    NumberBufferKind Decimal;
    // 0x04000061
    NumberBufferKind FloatingPoint;
  }

  // token 0x02000016
  public sealed struct FloatingPointInfo
  {
    // 0x04000062
    FloatingPointInfo Double;
    // 0x04000063
    FloatingPointInfo Single;
    // 0x04000064
    ulong <ZeroBits>k__BackingField;
    // 0x04000065
    ulong <InfinityBits>k__BackingField;
    // 0x04000066
    ulong <NormalMantissaMask>k__BackingField;
    // 0x04000067
    ulong <DenormalMantissaMask>k__BackingField;
    // 0x04000068
    int <MinBinaryExponent>k__BackingField;
    // 0x04000069
    int <MaxBinaryExponent>k__BackingField;
    // 0x0400006A
    int <ExponentBias>k__BackingField;
    // 0x0400006B
    int <OverflowDecimalExponent>k__BackingField;
    // 0x0400006C
    ushort <NormalMantissaBits>k__BackingField;
    // 0x0400006D
    ushort <DenormalMantissaBits>k__BackingField;
    // 0x0400006E
    ushort <ExponentBits>k__BackingField;
    // 0x060000E0  slot 65535  RVA 0x04EDBC00
    public ulong get_ZeroBits();
    // 0x060000E1  slot 65535  RVA 0x04EDBC08
    public ulong get_InfinityBits();
    // 0x060000E2  slot 65535  RVA 0x04EDBC10
    public ulong get_NormalMantissaMask();
    // 0x060000E3  slot 65535  RVA 0x04EDBC18
    public ulong get_DenormalMantissaMask();
    // 0x060000E4  slot 65535  RVA 0x04EDBC20
    public int get_MinBinaryExponent();
    // 0x060000E5  slot 65535  RVA 0x04EDBC28
    public int get_MaxBinaryExponent();
    // 0x060000E6  slot 65535  RVA 0x04EDBC30
    public int get_ExponentBias();
    // 0x060000E7  slot 65535  RVA 0x04EDBC38
    public int get_OverflowDecimalExponent();
    // 0x060000E8  slot 65535  RVA 0x04EDBC40
    public ushort get_NormalMantissaBits();
    // 0x060000E9  slot 65535  RVA 0x04EDBC48
    public ushort get_DenormalMantissaBits();
    // 0x060000EA  slot 65535  RVA 0x04EDBC50
    public ushort get_ExponentBits();
    // 0x060000EB  slot 65535  RVA 0x04EDBC58
    public void .ctor(ushort denormalMantissaBits, ushort exponentBits, int maxBinaryExponent, int exponentBias, ulong infinityBits);
    // 0x060000EC  slot 65535  RVA 0x04EDBCB4
    private static void .cctor();
    // 0x17000002
    public T ZeroBits { get; set; }
    // 0x17000003
    public T InfinityBits { get; set; }
    // 0x17000004
    public T NormalMantissaMask { get; set; }
    // 0x17000005
    public T DenormalMantissaMask { get; set; }
    // 0x17000006
    public T MinBinaryExponent { get; set; }
    // 0x17000007
    public T MaxBinaryExponent { get; set; }
    // 0x17000008
    public T ExponentBias { get; set; }
    // 0x17000009
    public T OverflowDecimalExponent { get; set; }
    // 0x1700000A
    public T NormalMantissaBits { get; set; }
    // 0x1700000B
    public T DenormalMantissaBits { get; set; }
    // 0x1700000C
    public T ExponentBits { get; set; }
  }

  // token 0x02000017
  internal sealed enum ParsingStatus
  {
    // 0x0400006F
    int value__;
    // 0x04000070
    ParsingStatus OK;
    // 0x04000071
    ParsingStatus Failed;
    // 0x04000072
    ParsingStatus Overflow;
  }

namespace System
{
  // token 0x0200000F
  internal sealed interface Number
  {
    // 0x0400001A
    int DecimalPrecision;
    // 0x0400001B
    int SinglePrecision;
    // 0x0400001C
    int DoublePrecision;
    // 0x0400001D
    int SinglePrecisionCustomFormat;
    // 0x0400001E
    int DoublePrecisionCustomFormat;
    // 0x0400001F
    int DefaultPrecisionExponentialFormat;
    // 0x04000020
    int MaxUInt32DecDigits;
    // 0x04000021
    int CharStackBufferSize;
    // 0x04000022
    string PosNumberFormat;
    // 0x04000023
    string[] s_singleDigitStringCache;
    // 0x04000024
    string[] s_posCurrencyFormats;
    // 0x04000025
    string[] s_negCurrencyFormats;
    // 0x04000026
    string[] s_posPercentFormats;
    // 0x04000027
    string[] s_negPercentFormats;
    // 0x04000028
    string[] s_negNumberFormats;
    // 0x04000029
    int DecimalNumberBufferLength;
    // 0x0400002A
    int DoubleNumberBufferLength;
    // 0x0400002B
    int Int32NumberBufferLength;
    // 0x0400002C
    int Int64NumberBufferLength;
    // 0x0400002D
    int SingleNumberBufferLength;
    // 0x0400002E
    int UInt32NumberBufferLength;
    // 0x0400002F
    int UInt64NumberBufferLength;
    // 0x04000030
    float[] s_Pow10SingleTable;
    // 0x04000031
    double[] s_Pow10DoubleTable;
    // 0x04000032
    int Int32Precision;
    // 0x04000033
    int UInt32Precision;
    // 0x04000034
    int Int64Precision;
    // 0x04000035
    int UInt64Precision;
    // 0x04000036
    int DoubleMaxExponent;
    // 0x04000037
    int DoubleMinExponent;
    // 0x04000038
    int FloatingPointMaxExponent;
    // 0x04000039
    int FloatingPointMinExponent;
    // 0x0400003A
    int SingleMaxExponent;
    // 0x0400003B
    int SingleMinExponent;
    // 0x06000032  slot 65535  RVA 0x048E5CA0
    private static bool IsNegative(double d);
    // 0x06000033  slot 65535  RVA 0x048E5D14
    public static bool IsNegativeInfinity(float f);
    // 0x06000034  slot 65535  RVA 0x048E5D28
    public static void Dragon4Double(double value, int cutoffNumber, bool isSignificantDigits, NumberBuffer number);
    // 0x06000035  slot 65535  RVA 0x048E6820
    public static void Dragon4Single(float value, int cutoffNumber, bool isSignificantDigits, NumberBuffer number);
    // 0x06000036  slot 65535  RVA 0x048E5F9C
    private static uint Dragon4(ulong mantissa, int exponent, uint mantissaHighBitIdx, bool hasUnequalMargins, int cutoffNumber, bool isSignificantDigits, System.Span<byte> buffer, int decimalExponent);
    // 0x06000037  slot 65535  RVA 0x048E6A70
    public static string FormatDecimal(System.Decimal value, System.ReadOnlySpan<char> format, System.Globalization.NumberFormatInfo info);
    // 0x06000038  slot 65535  RVA 0x048E8ADC
    public static bool TryFormatDecimal(System.Decimal value, System.ReadOnlySpan<char> format, System.Globalization.NumberFormatInfo info, System.Span<char> destination, int charsWritten);
    // 0x06000039  slot 65535  RVA 0x048E6E7C
    internal static void DecimalToNumber(System.Decimal d, NumberBuffer number);
    // 0x0600003A  slot 65535  RVA 0x048E8D60
    public static string FormatDouble(double value, string format, System.Globalization.NumberFormatInfo info);
    // 0x0600003B  slot 65535  RVA 0x048E9314
    public static bool TryFormatDouble(double value, System.ReadOnlySpan<char> format, System.Globalization.NumberFormatInfo info, System.Span<char> destination, int charsWritten);
    // 0x0600003C  slot 65535  RVA 0x048E9634
    private static int GetFloatingPointMaxDigitsAndPrecision(char fmt, int precision, System.Globalization.NumberFormatInfo info, bool isSignificantDigits);
    // 0x0600003D  slot 65535  RVA 0x048E8F18
    private static string FormatDouble(System.Text.ValueStringBuilder sb, double value, System.ReadOnlySpan<char> format, System.Globalization.NumberFormatInfo info);
    // 0x0600003E  slot 65535  RVA 0x048E9798
    public static string FormatSingle(float value, string format, System.Globalization.NumberFormatInfo info);
    // 0x0600003F  slot 65535  RVA 0x048E9C4C
    public static bool TryFormatSingle(float value, System.ReadOnlySpan<char> format, System.Globalization.NumberFormatInfo info, System.Span<char> destination, int charsWritten);
    // 0x06000040  slot 65535  RVA 0x048E9950
    private static string FormatSingle(System.Text.ValueStringBuilder sb, float value, System.ReadOnlySpan<char> format, System.Globalization.NumberFormatInfo info);
    // 0x06000041  slot 65535  RVA 0x048E94D0
    private static bool TryCopyTo(string source, System.Span<char> destination, int charsWritten);
    // 0x06000042  slot 65535  RVA 0x048E9E08
    public static string FormatInt32(int value, System.ReadOnlySpan<char> format, System.IFormatProvider provider);
    // 0x06000043  slot 65535  RVA 0x048EA7B4
    public static bool TryFormatInt32(int value, System.ReadOnlySpan<char> format, System.IFormatProvider provider, System.Span<char> destination, int charsWritten);
    // 0x06000044  slot 65535  RVA 0x048EB254
    public static string FormatUInt32(uint value, System.ReadOnlySpan<char> format, System.IFormatProvider provider);
    // 0x06000045  slot 65535  RVA 0x048EB620
    public static bool TryFormatUInt32(uint value, System.ReadOnlySpan<char> format, System.IFormatProvider provider, System.Span<char> destination, int charsWritten);
    // 0x06000046  slot 65535  RVA 0x048EBA8C
    public static string FormatInt64(long value, System.ReadOnlySpan<char> format, System.IFormatProvider provider);
    // 0x06000047  slot 65535  RVA 0x048EC7F8
    public static bool TryFormatInt64(long value, System.ReadOnlySpan<char> format, System.IFormatProvider provider, System.Span<char> destination, int charsWritten);
    // 0x06000048  slot 65535  RVA 0x048ED470
    public static string FormatUInt64(ulong value, System.ReadOnlySpan<char> format, System.IFormatProvider provider);
    // 0x06000049  slot 65535  RVA 0x048ED908
    public static bool TryFormatUInt64(ulong value, System.ReadOnlySpan<char> format, System.IFormatProvider provider, System.Span<char> destination, int charsWritten);
    // 0x0600004A  slot 65535  RVA 0x048EDCA0
    private static void Int32ToNumber(int value, NumberBuffer number);
    // 0x0600004B  slot 65535  RVA 0x048EA468
    private static string NegativeInt32ToDecStr(int value, int digits, string sNegative);
    // 0x0600004C  slot 65535  RVA 0x048EAEB0
    private static bool TryNegativeInt32ToDecStr(int value, int digits, string sNegative, System.Span<char> destination, int charsWritten);
    // 0x0600004D  slot 65535  RVA 0x048EA658
    private static string Int32ToHexStr(int value, char hexBase, int digits);
    // 0x0600004E  slot 65535  RVA 0x048EB0D0
    private static bool TryInt32ToHexStr(int value, char hexBase, int digits, System.Span<char> destination, int charsWritten);
    // 0x0600004F  slot 65535  RVA 0x048EDE1C
    private static char* Int32ToHexChars(char* buffer, uint value, int hexBase, int digits);
    // 0x06000050  slot 65535  RVA 0x048EDE5C
    private static void UInt32ToNumber(uint value, NumberBuffer number);
    // 0x06000051  slot 65535  RVA 0x048E8D14
    internal static byte* UInt32ToDecChars(byte* bufferEnd, uint value, int digits);
    // 0x06000052  slot 65535  RVA 0x048EDDD0
    internal static char* UInt32ToDecChars(char* bufferEnd, uint value, int digits);
    // 0x06000053  slot 65535  RVA 0x048EA238
    internal static string UInt32ToDecStr(uint value, int digits);
    // 0x06000054  slot 65535  RVA 0x048EACAC
    private static bool TryUInt32ToDecStr(uint value, int digits, System.Span<char> destination, int charsWritten);
    // 0x06000055  slot 65535  RVA 0x048EC64C
    private static void Int64ToNumber(long input, NumberBuffer number);
    // 0x06000056  slot 65535  RVA 0x048EC100
    private static string NegativeInt64ToDecStr(long input, int digits, string sNegative);
    // 0x06000057  slot 65535  RVA 0x048ECEDC
    private static bool TryNegativeInt64ToDecStr(long input, int digits, string sNegative, System.Span<char> destination, int charsWritten);
    // 0x06000058  slot 65535  RVA 0x048EC3F8
    private static string Int64ToHexStr(long value, char hexBase, int digits);
    // 0x06000059  slot 65535  RVA 0x048ED1F4
    private static bool TryInt64ToHexStr(long value, char hexBase, int digits, System.Span<char> destination, int charsWritten);
    // 0x0600005A  slot 65535  RVA 0x048ED768
    private static void UInt64ToNumber(ulong value, NumberBuffer number);
    // 0x0600005B  slot 65535  RVA 0x048EBDD4
    internal static string UInt64ToDecStr(ulong value, int digits);
    // 0x0600005C  slot 65535  RVA 0x048ECC08
    private static bool TryUInt64ToDecStr(ulong value, int digits, System.Span<char> destination, int charsWritten);
    // 0x0600005D  slot 65535  RVA 0x048E6C78
    internal static char ParseFormatSpecifier(System.ReadOnlySpan<char> format, int digits);
    // 0x0600005E  slot 65535  RVA 0x048E70EC
    internal static void NumberToString(System.Text.ValueStringBuilder sb, NumberBuffer number, char format, int nMaxDigits, System.Globalization.NumberFormatInfo info);
    // 0x0600005F  slot 65535  RVA 0x048E773C
    internal static void NumberToStringFormat(System.Text.ValueStringBuilder sb, NumberBuffer number, System.ReadOnlySpan<char> format, System.Globalization.NumberFormatInfo info);
    // 0x06000060  slot 65535  RVA 0x048EE0F4
    private static void FormatCurrency(System.Text.ValueStringBuilder sb, NumberBuffer number, int nMaxDigits, System.Globalization.NumberFormatInfo info);
    // 0x06000061  slot 65535  RVA 0x048EE3CC
    private static void FormatFixed(System.Text.ValueStringBuilder sb, NumberBuffer number, int nMaxDigits, int[] groupDigits, string sDecimal, string sGroup);
    // 0x06000062  slot 65535  RVA 0x048EEA0C
    private static void FormatNumber(System.Text.ValueStringBuilder sb, NumberBuffer number, int nMaxDigits, System.Globalization.NumberFormatInfo info);
    // 0x06000063  slot 65535  RVA 0x048EECC0
    private static void FormatScientific(System.Text.ValueStringBuilder sb, NumberBuffer number, int nMaxDigits, System.Globalization.NumberFormatInfo info, char expChar);
    // 0x06000064  slot 65535  RVA 0x048EF804
    private static void FormatExponent(System.Text.ValueStringBuilder sb, System.Globalization.NumberFormatInfo info, int value, char expChar, int minDigits, bool positiveSign);
    // 0x06000065  slot 65535  RVA 0x048EEF98
    private static void FormatGeneral(System.Text.ValueStringBuilder sb, NumberBuffer number, int nMaxDigits, System.Globalization.NumberFormatInfo info, char expChar, bool bSuppressScientific);
    // 0x06000066  slot 65535  RVA 0x048EF3E0
    private static void FormatPercent(System.Text.ValueStringBuilder sb, NumberBuffer number, int nMaxDigits, System.Globalization.NumberFormatInfo info);
    // 0x06000067  slot 65535  RVA 0x048EDF90
    internal static void RoundNumber(NumberBuffer number, int pos, bool isCorrectlyRounded);
    // 0x06000068  slot 65535  RVA 0x048EF6B8
    private static int FindSection(System.ReadOnlySpan<char> format, int section);
    // 0x06000069  slot 65535  RVA 0x048EDF8C
    private static uint Low32(ulong value);
    // 0x0600006A  slot 65535  RVA 0x048EDF84
    private static uint High32(ulong value);
    // 0x0600006B  slot 65535  RVA 0x048EDF64
    private static uint Int64DivMod1E9(ulong value);
    // 0x0600006C  slot 65535  RVA 0x048E5EFC
    private static ulong ExtractFractionAndBiasedExponent(double value, int exponent);
    // 0x0600006D  slot 65535  RVA 0x048E69D8
    private static uint ExtractFractionAndBiasedExponent(float value, int exponent);
    // 0x0600006E  slot 65535  RVA 0x048EDDBC
    private static string FastAllocateString(int length);
    // 0x0600006F  slot 65535  RVA 0x048EFB00
    private static int SingleToInt32Bits(float value);
    // 0x06000070  slot 65535  RVA 0x048EFB08
    private static void AccumulateDecimalDigitsIntoBigInteger(NumberBuffer number, uint firstIndex, uint lastIndex, BigInteger result);
    // 0x06000071  slot 65535  RVA 0x048EFCBC
    private static ulong AssembleFloatingPointBits(FloatingPointInfo info, ulong initialMantissa, int initialExponent, bool hasZeroTail);
    // 0x06000072  slot 65535  RVA 0x048EFF48
    private static ulong ConvertBigIntegerToFloatingPointBits(BigInteger value, FloatingPointInfo info, uint integerBitsOfPrecision, bool hasNonZeroFractionalPart);
    // 0x06000073  slot 65535  RVA 0x048EFC80
    private static uint DigitsToUInt32(byte* p, int count);
    // 0x06000074  slot 65535  RVA 0x048F0148
    private static ulong DigitsToUInt64(byte* p, int count);
    // 0x06000075  slot 65535  RVA 0x048F0184
    private static ulong NumberToFloatingPointBits(NumberBuffer number, FloatingPointInfo info);
    // 0x06000076  slot 65535  RVA 0x048F0494
    private static ulong NumberToFloatingPointBitsSlow(NumberBuffer number, FloatingPointInfo info, uint positiveExponent, uint integerDigitsPresent, uint fractionalDigitsPresent);
    // 0x06000077  slot 65535  RVA 0x048EFE80
    private static ulong RightShiftWithRounding(ulong value, int shift, bool hasZeroTail);
    // 0x06000078  slot 65535  RVA 0x048F088C
    private static bool ShouldRoundUp(bool lsbBit, bool roundBit, bool hasTailBits);
    // 0x06000079  slot 65535  RVA 0x048F089C
    internal static System.ReadOnlySpan<byte> get_CharToHexLookup();
    // 0x0600007A  slot 65535  RVA 0x048F0920
    private static bool TryNumberToInt32(NumberBuffer number, int value);
    // 0x0600007B  slot 65535  RVA 0x048F09D8
    private static bool TryNumberToInt64(NumberBuffer number, long value);
    // 0x0600007C  slot 65535  RVA 0x048F0A88
    private static bool TryNumberToUInt32(NumberBuffer number, uint value);
    // 0x0600007D  slot 65535  RVA 0x048F0B2C
    private static bool TryNumberToUInt64(NumberBuffer number, ulong value);
    // 0x0600007E  slot 65535  RVA 0x048F0BD0
    internal static int ParseInt32(System.ReadOnlySpan<char> value, System.Globalization.NumberStyles styles, System.Globalization.NumberFormatInfo info);
    // 0x0600007F  slot 65535  RVA 0x048F0E30
    internal static long ParseInt64(System.ReadOnlySpan<char> value, System.Globalization.NumberStyles styles, System.Globalization.NumberFormatInfo info);
    // 0x06000080  slot 65535  RVA 0x048F101C
    internal static uint ParseUInt32(System.ReadOnlySpan<char> value, System.Globalization.NumberStyles styles, System.Globalization.NumberFormatInfo info);
    // 0x06000081  slot 65535  RVA 0x048F11F8
    internal static ulong ParseUInt64(System.ReadOnlySpan<char> value, System.Globalization.NumberStyles styles, System.Globalization.NumberFormatInfo info);
    // 0x06000082  slot 65535  RVA 0x048F13D4
    private static bool TryParseNumber(char* str, char* strEnd, System.Globalization.NumberStyles styles, NumberBuffer number, System.Globalization.NumberFormatInfo info);
    // 0x06000083  slot 65535  RVA 0x048F1CC0
    internal static ParsingStatus TryParseInt32(System.ReadOnlySpan<char> value, System.Globalization.NumberStyles styles, System.Globalization.NumberFormatInfo info, int result);
    // 0x06000084  slot 65535  RVA 0x048F2B14
    private static ParsingStatus TryParseInt32Number(System.ReadOnlySpan<char> value, System.Globalization.NumberStyles styles, System.Globalization.NumberFormatInfo info, int result);
    // 0x06000085  slot 65535  RVA 0x048F1E3C
    internal static ParsingStatus TryParseInt32IntegerStyle(System.ReadOnlySpan<char> value, System.Globalization.NumberStyles styles, System.Globalization.NumberFormatInfo info, int result);
    // 0x06000086  slot 65535  RVA 0x048F2E50
    internal static ParsingStatus TryParseInt64IntegerStyle(System.ReadOnlySpan<char> value, System.Globalization.NumberStyles styles, System.Globalization.NumberFormatInfo info, long result);
    // 0x06000087  slot 65535  RVA 0x048F366C
    internal static ParsingStatus TryParseInt64(System.ReadOnlySpan<char> value, System.Globalization.NumberStyles styles, System.Globalization.NumberFormatInfo info, long result);
    // 0x06000088  slot 65535  RVA 0x048F3CA8
    private static ParsingStatus TryParseInt64Number(System.ReadOnlySpan<char> value, System.Globalization.NumberStyles styles, System.Globalization.NumberFormatInfo info, long result);
    // 0x06000089  slot 65535  RVA 0x048F3DD4
    internal static ParsingStatus TryParseUInt32(System.ReadOnlySpan<char> value, System.Globalization.NumberStyles styles, System.Globalization.NumberFormatInfo info, uint result);
    // 0x0600008A  slot 65535  RVA 0x048F4740
    private static ParsingStatus TryParseUInt32Number(System.ReadOnlySpan<char> value, System.Globalization.NumberStyles styles, System.Globalization.NumberFormatInfo info, uint result);
    // 0x0600008B  slot 65535  RVA 0x048F3F40
    internal static ParsingStatus TryParseUInt32IntegerStyle(System.ReadOnlySpan<char> value, System.Globalization.NumberStyles styles, System.Globalization.NumberFormatInfo info, uint result);
    // 0x0600008C  slot 65535  RVA 0x048F2654
    private static ParsingStatus TryParseUInt32HexNumberStyle(System.ReadOnlySpan<char> value, System.Globalization.NumberStyles styles, uint result);
    // 0x0600008D  slot 65535  RVA 0x048F4870
    internal static ParsingStatus TryParseUInt64(System.ReadOnlySpan<char> value, System.Globalization.NumberStyles styles, System.Globalization.NumberFormatInfo info, ulong result);
    // 0x0600008E  slot 65535  RVA 0x048F5200
    private static ParsingStatus TryParseUInt64Number(System.ReadOnlySpan<char> value, System.Globalization.NumberStyles styles, System.Globalization.NumberFormatInfo info, ulong result);
    // 0x0600008F  slot 65535  RVA 0x048F49DC
    internal static ParsingStatus TryParseUInt64IntegerStyle(System.ReadOnlySpan<char> value, System.Globalization.NumberStyles styles, System.Globalization.NumberFormatInfo info, ulong result);
    // 0x06000090  slot 65535  RVA 0x048F37E8
    private static ParsingStatus TryParseUInt64HexNumberStyle(System.ReadOnlySpan<char> value, System.Globalization.NumberStyles styles, ulong result);
    // 0x06000091  slot 65535  RVA 0x048F532C
    internal static System.Decimal ParseDecimal(System.ReadOnlySpan<char> value, System.Globalization.NumberStyles styles, System.Globalization.NumberFormatInfo info);
    // 0x06000092  slot 65535  RVA 0x048F5538
    internal static bool TryNumberToDecimal(NumberBuffer number, System.Decimal value);
    // 0x06000093  slot 65535  RVA 0x048F57A4
    internal static double ParseDouble(System.ReadOnlySpan<char> value, System.Globalization.NumberStyles styles, System.Globalization.NumberFormatInfo info);
    // 0x06000094  slot 65535  RVA 0x048F6430
    internal static float ParseSingle(System.ReadOnlySpan<char> value, System.Globalization.NumberStyles styles, System.Globalization.NumberFormatInfo info);
    // 0x06000095  slot 65535  RVA 0x048F5408
    internal static ParsingStatus TryParseDecimal(System.ReadOnlySpan<char> value, System.Globalization.NumberStyles styles, System.Globalization.NumberFormatInfo info, System.Decimal result);
    // 0x06000096  slot 65535  RVA 0x048F587C
    internal static bool TryParseDouble(System.ReadOnlySpan<char> value, System.Globalization.NumberStyles styles, System.Globalization.NumberFormatInfo info, double result);
    // 0x06000097  slot 65535  RVA 0x048F6508
    internal static bool TryParseSingle(System.ReadOnlySpan<char> value, System.Globalization.NumberStyles styles, System.Globalization.NumberFormatInfo info, float result);
    // 0x06000098  slot 65535  RVA 0x048F2C44
    internal static bool TryStringToNumber(System.ReadOnlySpan<char> value, System.Globalization.NumberStyles styles, NumberBuffer number, System.Globalization.NumberFormatInfo info);
    // 0x06000099  slot 65535  RVA 0x048F2DB4
    private static bool TrailingZeros(System.ReadOnlySpan<char> value, int index);
    // 0x0600009A  slot 65535  RVA 0x048F7300
    private static bool IsSpaceReplacingChar(char c);
    // 0x0600009B  slot 65535  RVA 0x048F1BC8
    private static char* MatchChars(char* p, char* pEnd, string value);
    // 0x0600009C  slot 65535  RVA 0x048F1BA0
    private static bool IsWhite(int ch);
    // 0x0600009D  slot 65535  RVA 0x048F1CB0
    private static bool IsDigit(int ch);
    // 0x0600009E  slot 65535  RVA 0x048F0DBC
    internal static void ThrowOverflowOrFormatException(ParsingStatus status, System.TypeCode type);
    // 0x0600009F  slot 65535  RVA 0x048F7454
    internal static void ThrowOverflowException(System.TypeCode type);
    // 0x060000A0  slot 65535  RVA 0x048F7320
    private static System.Exception GetException(ParsingStatus status, System.TypeCode type);
    // 0x060000A1  slot 65535  RVA 0x048F7110
    internal static double NumberToDouble(NumberBuffer number);
    // 0x060000A2  slot 65535  RVA 0x048F7224
    internal static float NumberToSingle(NumberBuffer number);
    // 0x060000A3  slot 65535  RVA 0x048F74C4
    private static float Int32BitsToSingle(int value);
    // 0x060000A4  slot 65535  RVA 0x048F74CC
    private static void .cctor();
    // 0x060000A5  slot 65535  RVA 0x048EFADC
    internal static bool <RoundNumber>g__ShouldRoundUp|70_0(byte* _dig, int _i, NumberBufferKind numberKind, bool _isCorrectlyRounded);
    // 0x17000001
    public T CharToHexLookup { get; set; }
  }
}

namespace System
{
  // token 0x02000018
  internal sealed interface NumberFormatInfoEx
  {
    // 0x060000ED  slot 65535  RVA 0x039F2540
    internal static bool HasInvariantNumberSigns(System.Globalization.NumberFormatInfo info);
  }
}

namespace System.Text
{
  // token 0x02000019
  internal sealed struct ValueStringBuilder
  {
    // 0x04000073
    char[] _arrayToReturnToPool;
    // 0x04000074
    System.Span<char> _chars;
    // 0x04000075
    int _pos;
    // 0x060000EE  slot 65535  RVA 0x04F35F28
    public void .ctor(System.Span<char> initialBuffer);
    // 0x060000EF  slot 65535  RVA 0x04F35F44
    public void .ctor(int initialCapacity);
    // 0x060000F0  slot 65535  RVA 0x04F36088
    public int get_Length();
    // 0x060000F1  slot 65535  RVA 0x04F36090
    public void set_Length(int value);
    // 0x060000F2  slot 65535  RVA 0x04F36098
    public int get_Capacity();
    // 0x060000F3  slot 65535  RVA 0x04F360D8
    public void EnsureCapacity(int capacity);
    // 0x060000F4  slot 65535  RVA 0x04F364A8
    public char GetPinnableReference();
    // 0x060000F5  slot 65535  RVA 0x04F36510
    public char GetPinnableReference(bool terminate);
    // 0x060000F6  slot 65535  RVA 0x04F365CC
    public char get_Item(int index);
    // 0x060000F7  slot 3  RVA 0x04F36628
    public virtual string ToString();
    // 0x060000F8  slot 65535  RVA 0x04F36830
    public System.Span<char> get_RawChars();
    // 0x060000F9  slot 65535  RVA 0x04F36844
    public System.ReadOnlySpan<char> AsSpan(bool terminate);
    // 0x060000FA  slot 65535  RVA 0x04F369C0
    public System.ReadOnlySpan<char> AsSpan();
    // 0x060000FB  slot 65535  RVA 0x04F36AF0
    public System.ReadOnlySpan<char> AsSpan(int start);
    // 0x060000FC  slot 65535  RVA 0x04F36C30
    public System.ReadOnlySpan<char> AsSpan(int start, int length);
    // 0x060000FD  slot 65535  RVA 0x04F36D6C
    public bool TryCopyTo(System.Span<char> destination, int charsWritten);
    // 0x060000FE  slot 65535  RVA 0x04F37094
    public void Insert(int index, char value, int count);
    // 0x060000FF  slot 65535  RVA 0x04F3737C
    public void Insert(int index, string s);
    // 0x06000100  slot 65535  RVA 0x04F376FC
    public void Append(char c);
    // 0x06000101  slot 65535  RVA 0x04F37840
    public void Append(string s);
    // 0x06000102  slot 65535  RVA 0x04F37904
    private void AppendSlow(string s);
    // 0x06000103  slot 65535  RVA 0x04F37B04
    public void Append(char c, int count);
    // 0x06000104  slot 65535  RVA 0x04F37C90
    public void Append(char* value, int length);
    // 0x06000105  slot 65535  RVA 0x04F37E20
    public void Append(System.ReadOnlySpan<char> value);
    // 0x06000106  slot 65535  RVA 0x04F37F8C
    public System.Span<char> AppendSpan(int length);
    // 0x06000107  slot 65535  RVA 0x04F3779C
    private void GrowAndAppend(char c);
    // 0x06000108  slot 65535  RVA 0x04F36148
    private void Grow(int additionalCapacityBeyondPos);
    // 0x06000109  slot 65535  RVA 0x04F380BC
    public void Dispose();
    // 0x1700000D
    public T Length { get; set; }
    // 0x1700000E
    public T Capacity { get; set; }
    // 0x1700000F
    public T Item { get; set; }
    // 0x17000010
    public T RawChars { get; set; }
  }
}

namespace System.Buffers.Text
{
  // token 0x0200001A
  internal sealed interface FormattingHelpers
  {
    // 0x0600010A  slot 65535  RVA 0x048E4404
    public static int CountDigits(ulong value);
    // 0x0600010B  slot 65535  RVA 0x048E44C0
    public static int CountDigits(uint value);
    // 0x0600010C  slot 65535  RVA 0x048E452C
    public static int CountHexDigits(ulong value);
    // 0x0600010D  slot 65535  RVA 0x048E4570
    public static int CountDecimalTrailingZeros(uint value, uint valueWithoutTrailingZeros);
  }
}

namespace System.Numerics
{
  // token 0x0200001B
  public sealed interface BitOperations
  {
    // 0x0600010E  slot 65535  RVA 0x048E2210
    private static System.ReadOnlySpan<byte> get_TrailingZeroCountDeBruijn();
    // 0x0600010F  slot 65535  RVA 0x048E2294
    private static System.ReadOnlySpan<byte> get_Log2DeBruijn();
    // 0x06000110  slot 65535  RVA 0x048E2318
    public static int LeadingZeroCount(uint value);
    // 0x06000111  slot 65535  RVA 0x048E23FC
    public static int LeadingZeroCount(ulong value);
    // 0x06000112  slot 65535  RVA 0x048E2444
    public static int Log2(uint value);
    // 0x06000113  slot 65535  RVA 0x048E2448
    public static int Log2(ulong value);
    // 0x06000114  slot 65535  RVA 0x048E2340
    private static int Log2SoftwareFallback(uint value);
    // 0x06000115  slot 65535  RVA 0x048E2470
    public static int PopCount(uint value);
    // 0x06000116  slot 65535  RVA 0x048E24A4
    public static int PopCount(ulong value);
    // 0x06000117  slot 65535  RVA 0x048E2564
    public static int TrailingZeroCount(int value);
    // 0x06000118  slot 65535  RVA 0x048E2624
    public static int TrailingZeroCount(uint value);
    // 0x06000119  slot 65535  RVA 0x048E26E0
    public static int TrailingZeroCount(long value);
    // 0x0600011A  slot 65535  RVA 0x048E2844
    public static int TrailingZeroCount(ulong value);
    // 0x0600011B  slot 65535  RVA 0x048E29A8
    public static uint RotateLeft(uint value, int offset);
    // 0x0600011C  slot 65535  RVA 0x048E29B4
    public static ulong RotateLeft(ulong value, int offset);
    // 0x0600011D  slot 65535  RVA 0x048E29C0
    public static uint RotateRight(uint value, int offset);
    // 0x0600011E  slot 65535  RVA 0x048E29C8
    public static ulong RotateRight(ulong value, int offset);
    // 0x17000011
    public T TrailingZeroCountDeBruijn { get; set; }
    // 0x17000012
    public T Log2DeBruijn { get; set; }
  }
}

namespace Cysharp.Text
{
  // token 0x0200001C
  internal sealed interface EnumUtil`1
  {
    // 0x04000076
    string InvalidName;
    // 0x04000077
    System.Collections.Generic.Dictionary<T, string> names;
    // 0x04000078
    System.Collections.Generic.Dictionary<T, byte[]> utf8names;
    // 0x0600011F  slot 65535  no body
    private static void .cctor();
    // 0x06000120  slot 65535  no body
    public static bool TryFormatUtf16(T value, System.Span<char> dest, int written, System.ReadOnlySpan<char> _);
    // 0x06000121  slot 65535  no body
    public static bool TryFormatUtf8(T value, System.Span<byte> dest, int written, System.Buffers.StandardFormat _);
  }
}

namespace Cysharp.Text
{
  // token 0x0200001D
  internal sealed interface ExceptionUtil
  {
    // 0x06000122  slot 65535  RVA 0x048E2BE4
    internal static void ThrowArgumentException(string paramName);
    // 0x06000123  slot 65535  RVA 0x048E2C40
    internal static void ThrowFormatException();
    // 0x06000124  slot 65535  RVA 0x048E2C94
    internal static void ThrowFormatError();
  }
}

namespace Cysharp.Text
{
  // token 0x0200001E
  internal sealed interface FastNumberWriter
  {
    // 0x06000125  slot 65535  RVA 0x048E2CE8
    public static bool TryWriteInt64(System.Span<char> buffer, int charsWritten, long value);
    // 0x06000126  slot 65535  RVA 0x048E3624
    public static bool TryWriteUInt64(System.Span<char> buffer, int charsWritten, ulong value);
  }
}

namespace Cysharp.Text
{
  // token 0x0200001F
  internal sealed interface Utf16FormatHelper
  {
    // 0x04000079
    char sp;
    // 0x06000127  slot 65535  no body
    public static void FormatTo(TBufferWriter sb, T arg, int width, System.ReadOnlySpan<char> format, string argName);
    // 0x06000128  slot 65535  no body
    private static void FormatToRightJustify(TBufferWriter sb, T arg, int width, System.ReadOnlySpan<char> format, string argName);
  }
}

namespace Cysharp.Text
{
  // token 0x02000020
  internal sealed interface Utf8FormatHelper
  {
    // 0x0400007A
    byte sp;
    // 0x06000129  slot 65535  no body
    public static void FormatTo(TBufferWriter sb, T arg, int width, System.Buffers.StandardFormat format, string argName);
    // 0x0600012A  slot 65535  no body
    private static void FormatToRightJustify(TBufferWriter sb, T arg, int width, System.Buffers.StandardFormat format, string argName);
  }
}

  // token 0x02000022
  public sealed struct ParseResult
  {
    // 0x0400007D
    int Index;
    // 0x0400007E
    System.ReadOnlySpan<char> FormatString;
    // 0x0400007F
    int LastIndex;
    // 0x04000080
    int Alignment;
    // 0x0600012E  slot 65535  RVA 0x04EDA120
    public void .ctor(int index, System.ReadOnlySpan<char> formatString, int lastIndex, int alignment);
  }

namespace Cysharp.Text
{
  // token 0x02000021
  internal sealed interface FormatParser
  {
    // 0x0400007B
    int ArgLengthLimit;
    // 0x0400007C
    int WidthLimit;
    // 0x0600012B  slot 65535  RVA 0x048E3F2C
    public static Cysharp.Text.ParserScanResult ScanFormatString(System.ReadOnlySpan<char> format, int i);
    // 0x0600012C  slot 65535  RVA 0x048E4034
    private static bool IsDigit(char c);
    // 0x0600012D  slot 65535  RVA 0x048E4048
    public static ParseResult Parse(string format, int i);
  }
}

namespace Cysharp.Text
{
  // token 0x02000023
  internal sealed enum ParserScanResult
  {
    // 0x04000081
    int value__;
    // 0x04000082
    Cysharp.Text.ParserScanResult BraceOpen;
    // 0x04000083
    Cysharp.Text.ParserScanResult EscapedChar;
    // 0x04000084
    Cysharp.Text.ParserScanResult NormalChar;
  }
}

namespace Cysharp.Text
{
  // token 0x02000024
  public interface IResettableBufferWriter`1
  {
    // 0x0600012F  slot 0  no body
    public virtual void Reset();
  }
}

namespace Cysharp.Text
{
  // token 0x02000025
  internal class NestedStringBuilderCreationException : System.InvalidOperationException
  {
    // 0x06000130  slot 65535  RVA 0x048E5C04
    private void .ctor();
    // 0x06000131  slot 65535  RVA 0x048E5C0C
    protected internal void .ctor(string typeName, string extraMessage);
    // 0x06000132  slot 65535  RVA 0x048E5C98
    protected internal void .ctor(string message, System.Exception innerException);
  }
}

namespace Cysharp.Text
{
  // token 0x02000026
  public sealed class Utf16PreparedFormat`1
  {
    // 0x04000085
    string <FormatString>k__BackingField;
    // 0x04000086
    int <MinSize>k__BackingField;
    // 0x04000087
    Cysharp.Text.Utf16FormatSegment[] segments;
    // 0x06000133  slot 65535  no body
    public string get_FormatString();
    // 0x06000134  slot 65535  no body
    public int get_MinSize();
    // 0x06000135  slot 65535  no body
    public void .ctor(string format);
    // 0x06000136  slot 65535  no body
    public string Format(T1 arg1);
    // 0x06000137  slot 65535  no body
    public void FormatTo(TBufferWriter sb, T1 arg1);
    // 0x17000013
    public T FormatString { get; set; }
    // 0x17000014
    public T MinSize { get; set; }
  }
}

namespace Cysharp.Text
{
  // token 0x02000027
  public sealed class Utf16PreparedFormat`2
  {
    // 0x04000088
    string <FormatString>k__BackingField;
    // 0x04000089
    int <MinSize>k__BackingField;
    // 0x0400008A
    Cysharp.Text.Utf16FormatSegment[] segments;
    // 0x06000138  slot 65535  no body
    public string get_FormatString();
    // 0x06000139  slot 65535  no body
    public int get_MinSize();
    // 0x0600013A  slot 65535  no body
    public void .ctor(string format);
    // 0x0600013B  slot 65535  no body
    public string Format(T1 arg1, T2 arg2);
    // 0x0600013C  slot 65535  no body
    public void FormatTo(TBufferWriter sb, T1 arg1, T2 arg2);
    // 0x17000015
    public T FormatString { get; set; }
    // 0x17000016
    public T MinSize { get; set; }
  }
}

namespace Cysharp.Text
{
  // token 0x02000028
  public sealed class Utf16PreparedFormat`3
  {
    // 0x0400008B
    string <FormatString>k__BackingField;
    // 0x0400008C
    int <MinSize>k__BackingField;
    // 0x0400008D
    Cysharp.Text.Utf16FormatSegment[] segments;
    // 0x0600013D  slot 65535  no body
    public string get_FormatString();
    // 0x0600013E  slot 65535  no body
    public int get_MinSize();
    // 0x0600013F  slot 65535  no body
    public void .ctor(string format);
    // 0x06000140  slot 65535  no body
    public string Format(T1 arg1, T2 arg2, T3 arg3);
    // 0x06000141  slot 65535  no body
    public void FormatTo(TBufferWriter sb, T1 arg1, T2 arg2, T3 arg3);
    // 0x17000017
    public T FormatString { get; set; }
    // 0x17000018
    public T MinSize { get; set; }
  }
}

namespace Cysharp.Text
{
  // token 0x02000029
  public sealed class Utf16PreparedFormat`4
  {
    // 0x0400008E
    string <FormatString>k__BackingField;
    // 0x0400008F
    int <MinSize>k__BackingField;
    // 0x04000090
    Cysharp.Text.Utf16FormatSegment[] segments;
    // 0x06000142  slot 65535  no body
    public string get_FormatString();
    // 0x06000143  slot 65535  no body
    public int get_MinSize();
    // 0x06000144  slot 65535  no body
    public void .ctor(string format);
    // 0x06000145  slot 65535  no body
    public string Format(T1 arg1, T2 arg2, T3 arg3, T4 arg4);
    // 0x06000146  slot 65535  no body
    public void FormatTo(TBufferWriter sb, T1 arg1, T2 arg2, T3 arg3, T4 arg4);
    // 0x17000019
    public T FormatString { get; set; }
    // 0x1700001A
    public T MinSize { get; set; }
  }
}

namespace Cysharp.Text
{
  // token 0x0200002A
  public sealed class Utf16PreparedFormat`5
  {
    // 0x04000091
    string <FormatString>k__BackingField;
    // 0x04000092
    int <MinSize>k__BackingField;
    // 0x04000093
    Cysharp.Text.Utf16FormatSegment[] segments;
    // 0x06000147  slot 65535  no body
    public string get_FormatString();
    // 0x06000148  slot 65535  no body
    public int get_MinSize();
    // 0x06000149  slot 65535  no body
    public void .ctor(string format);
    // 0x0600014A  slot 65535  no body
    public string Format(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5);
    // 0x0600014B  slot 65535  no body
    public void FormatTo(TBufferWriter sb, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5);
    // 0x1700001B
    public T FormatString { get; set; }
    // 0x1700001C
    public T MinSize { get; set; }
  }
}

namespace Cysharp.Text
{
  // token 0x0200002B
  public sealed class Utf16PreparedFormat`6
  {
    // 0x04000094
    string <FormatString>k__BackingField;
    // 0x04000095
    int <MinSize>k__BackingField;
    // 0x04000096
    Cysharp.Text.Utf16FormatSegment[] segments;
    // 0x0600014C  slot 65535  no body
    public string get_FormatString();
    // 0x0600014D  slot 65535  no body
    public int get_MinSize();
    // 0x0600014E  slot 65535  no body
    public void .ctor(string format);
    // 0x0600014F  slot 65535  no body
    public string Format(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6);
    // 0x06000150  slot 65535  no body
    public void FormatTo(TBufferWriter sb, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6);
    // 0x1700001D
    public T FormatString { get; set; }
    // 0x1700001E
    public T MinSize { get; set; }
  }
}

namespace Cysharp.Text
{
  // token 0x0200002C
  public sealed class Utf16PreparedFormat`7
  {
    // 0x04000097
    string <FormatString>k__BackingField;
    // 0x04000098
    int <MinSize>k__BackingField;
    // 0x04000099
    Cysharp.Text.Utf16FormatSegment[] segments;
    // 0x06000151  slot 65535  no body
    public string get_FormatString();
    // 0x06000152  slot 65535  no body
    public int get_MinSize();
    // 0x06000153  slot 65535  no body
    public void .ctor(string format);
    // 0x06000154  slot 65535  no body
    public string Format(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7);
    // 0x06000155  slot 65535  no body
    public void FormatTo(TBufferWriter sb, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7);
    // 0x1700001F
    public T FormatString { get; set; }
    // 0x17000020
    public T MinSize { get; set; }
  }
}

namespace Cysharp.Text
{
  // token 0x0200002D
  public sealed class Utf16PreparedFormat`8
  {
    // 0x0400009A
    string <FormatString>k__BackingField;
    // 0x0400009B
    int <MinSize>k__BackingField;
    // 0x0400009C
    Cysharp.Text.Utf16FormatSegment[] segments;
    // 0x06000156  slot 65535  no body
    public string get_FormatString();
    // 0x06000157  slot 65535  no body
    public int get_MinSize();
    // 0x06000158  slot 65535  no body
    public void .ctor(string format);
    // 0x06000159  slot 65535  no body
    public string Format(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8);
    // 0x0600015A  slot 65535  no body
    public void FormatTo(TBufferWriter sb, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8);
    // 0x17000021
    public T FormatString { get; set; }
    // 0x17000022
    public T MinSize { get; set; }
  }
}

namespace Cysharp.Text
{
  // token 0x0200002E
  public sealed class Utf16PreparedFormat`9
  {
    // 0x0400009D
    string <FormatString>k__BackingField;
    // 0x0400009E
    int <MinSize>k__BackingField;
    // 0x0400009F
    Cysharp.Text.Utf16FormatSegment[] segments;
    // 0x0600015B  slot 65535  no body
    public string get_FormatString();
    // 0x0600015C  slot 65535  no body
    public int get_MinSize();
    // 0x0600015D  slot 65535  no body
    public void .ctor(string format);
    // 0x0600015E  slot 65535  no body
    public string Format(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9);
    // 0x0600015F  slot 65535  no body
    public void FormatTo(TBufferWriter sb, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9);
    // 0x17000023
    public T FormatString { get; set; }
    // 0x17000024
    public T MinSize { get; set; }
  }
}

namespace Cysharp.Text
{
  // token 0x0200002F
  public sealed class Utf16PreparedFormat`10
  {
    // 0x040000A0
    string <FormatString>k__BackingField;
    // 0x040000A1
    int <MinSize>k__BackingField;
    // 0x040000A2
    Cysharp.Text.Utf16FormatSegment[] segments;
    // 0x06000160  slot 65535  no body
    public string get_FormatString();
    // 0x06000161  slot 65535  no body
    public int get_MinSize();
    // 0x06000162  slot 65535  no body
    public void .ctor(string format);
    // 0x06000163  slot 65535  no body
    public string Format(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10);
    // 0x06000164  slot 65535  no body
    public void FormatTo(TBufferWriter sb, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10);
    // 0x17000025
    public T FormatString { get; set; }
    // 0x17000026
    public T MinSize { get; set; }
  }
}

namespace Cysharp.Text
{
  // token 0x02000030
  public sealed class Utf16PreparedFormat`11
  {
    // 0x040000A3
    string <FormatString>k__BackingField;
    // 0x040000A4
    int <MinSize>k__BackingField;
    // 0x040000A5
    Cysharp.Text.Utf16FormatSegment[] segments;
    // 0x06000165  slot 65535  no body
    public string get_FormatString();
    // 0x06000166  slot 65535  no body
    public int get_MinSize();
    // 0x06000167  slot 65535  no body
    public void .ctor(string format);
    // 0x06000168  slot 65535  no body
    public string Format(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11);
    // 0x06000169  slot 65535  no body
    public void FormatTo(TBufferWriter sb, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11);
    // 0x17000027
    public T FormatString { get; set; }
    // 0x17000028
    public T MinSize { get; set; }
  }
}

namespace Cysharp.Text
{
  // token 0x02000031
  public sealed class Utf16PreparedFormat`12
  {
    // 0x040000A6
    string <FormatString>k__BackingField;
    // 0x040000A7
    int <MinSize>k__BackingField;
    // 0x040000A8
    Cysharp.Text.Utf16FormatSegment[] segments;
    // 0x0600016A  slot 65535  no body
    public string get_FormatString();
    // 0x0600016B  slot 65535  no body
    public int get_MinSize();
    // 0x0600016C  slot 65535  no body
    public void .ctor(string format);
    // 0x0600016D  slot 65535  no body
    public string Format(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12);
    // 0x0600016E  slot 65535  no body
    public void FormatTo(TBufferWriter sb, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12);
    // 0x17000029
    public T FormatString { get; set; }
    // 0x1700002A
    public T MinSize { get; set; }
  }
}

namespace Cysharp.Text
{
  // token 0x02000032
  public sealed class Utf16PreparedFormat`13
  {
    // 0x040000A9
    string <FormatString>k__BackingField;
    // 0x040000AA
    int <MinSize>k__BackingField;
    // 0x040000AB
    Cysharp.Text.Utf16FormatSegment[] segments;
    // 0x0600016F  slot 65535  no body
    public string get_FormatString();
    // 0x06000170  slot 65535  no body
    public int get_MinSize();
    // 0x06000171  slot 65535  no body
    public void .ctor(string format);
    // 0x06000172  slot 65535  no body
    public string Format(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13);
    // 0x06000173  slot 65535  no body
    public void FormatTo(TBufferWriter sb, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13);
    // 0x1700002B
    public T FormatString { get; set; }
    // 0x1700002C
    public T MinSize { get; set; }
  }
}

namespace Cysharp.Text
{
  // token 0x02000033
  public sealed class Utf16PreparedFormat`14
  {
    // 0x040000AC
    string <FormatString>k__BackingField;
    // 0x040000AD
    int <MinSize>k__BackingField;
    // 0x040000AE
    Cysharp.Text.Utf16FormatSegment[] segments;
    // 0x06000174  slot 65535  no body
    public string get_FormatString();
    // 0x06000175  slot 65535  no body
    public int get_MinSize();
    // 0x06000176  slot 65535  no body
    public void .ctor(string format);
    // 0x06000177  slot 65535  no body
    public string Format(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14);
    // 0x06000178  slot 65535  no body
    public void FormatTo(TBufferWriter sb, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14);
    // 0x1700002D
    public T FormatString { get; set; }
    // 0x1700002E
    public T MinSize { get; set; }
  }
}

namespace Cysharp.Text
{
  // token 0x02000034
  public sealed class Utf16PreparedFormat`15
  {
    // 0x040000AF
    string <FormatString>k__BackingField;
    // 0x040000B0
    int <MinSize>k__BackingField;
    // 0x040000B1
    Cysharp.Text.Utf16FormatSegment[] segments;
    // 0x06000179  slot 65535  no body
    public string get_FormatString();
    // 0x0600017A  slot 65535  no body
    public int get_MinSize();
    // 0x0600017B  slot 65535  no body
    public void .ctor(string format);
    // 0x0600017C  slot 65535  no body
    public string Format(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14, T15 arg15);
    // 0x0600017D  slot 65535  no body
    public void FormatTo(TBufferWriter sb, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14, T15 arg15);
    // 0x1700002F
    public T FormatString { get; set; }
    // 0x17000030
    public T MinSize { get; set; }
  }
}

namespace Cysharp.Text
{
  // token 0x02000035
  public sealed class Utf16PreparedFormat`16
  {
    // 0x040000B2
    string <FormatString>k__BackingField;
    // 0x040000B3
    int <MinSize>k__BackingField;
    // 0x040000B4
    Cysharp.Text.Utf16FormatSegment[] segments;
    // 0x0600017E  slot 65535  no body
    public string get_FormatString();
    // 0x0600017F  slot 65535  no body
    public int get_MinSize();
    // 0x06000180  slot 65535  no body
    public void .ctor(string format);
    // 0x06000181  slot 65535  no body
    public string Format(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14, T15 arg15, T16 arg16);
    // 0x06000182  slot 65535  no body
    public void FormatTo(TBufferWriter sb, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14, T15 arg15, T16 arg16);
    // 0x17000031
    public T FormatString { get; set; }
    // 0x17000032
    public T MinSize { get; set; }
  }
}

namespace Cysharp.Text
{
  // token 0x02000036
  public sealed class Utf8PreparedFormat`1
  {
    // 0x040000B5
    string <FormatString>k__BackingField;
    // 0x040000B6
    int <MinSize>k__BackingField;
    // 0x040000B7
    Cysharp.Text.Utf8FormatSegment[] segments;
    // 0x040000B8
    byte[] utf8PreEncodedbuffer;
    // 0x06000183  slot 65535  no body
    public string get_FormatString();
    // 0x06000184  slot 65535  no body
    public int get_MinSize();
    // 0x06000185  slot 65535  no body
    public void .ctor(string format);
    // 0x06000186  slot 65535  no body
    public string Format(T1 arg1);
    // 0x06000187  slot 65535  no body
    public void FormatTo(TBufferWriter sb, T1 arg1);
    // 0x17000033
    public T FormatString { get; set; }
    // 0x17000034
    public T MinSize { get; set; }
  }
}

namespace Cysharp.Text
{
  // token 0x02000037
  public sealed class Utf8PreparedFormat`2
  {
    // 0x040000B9
    string <FormatString>k__BackingField;
    // 0x040000BA
    int <MinSize>k__BackingField;
    // 0x040000BB
    Cysharp.Text.Utf8FormatSegment[] segments;
    // 0x040000BC
    byte[] utf8PreEncodedbuffer;
    // 0x06000188  slot 65535  no body
    public string get_FormatString();
    // 0x06000189  slot 65535  no body
    public int get_MinSize();
    // 0x0600018A  slot 65535  no body
    public void .ctor(string format);
    // 0x0600018B  slot 65535  no body
    public string Format(T1 arg1, T2 arg2);
    // 0x0600018C  slot 65535  no body
    public void FormatTo(TBufferWriter sb, T1 arg1, T2 arg2);
    // 0x17000035
    public T FormatString { get; set; }
    // 0x17000036
    public T MinSize { get; set; }
  }
}

namespace Cysharp.Text
{
  // token 0x02000038
  public sealed class Utf8PreparedFormat`3
  {
    // 0x040000BD
    string <FormatString>k__BackingField;
    // 0x040000BE
    int <MinSize>k__BackingField;
    // 0x040000BF
    Cysharp.Text.Utf8FormatSegment[] segments;
    // 0x040000C0
    byte[] utf8PreEncodedbuffer;
    // 0x0600018D  slot 65535  no body
    public string get_FormatString();
    // 0x0600018E  slot 65535  no body
    public int get_MinSize();
    // 0x0600018F  slot 65535  no body
    public void .ctor(string format);
    // 0x06000190  slot 65535  no body
    public string Format(T1 arg1, T2 arg2, T3 arg3);
    // 0x06000191  slot 65535  no body
    public void FormatTo(TBufferWriter sb, T1 arg1, T2 arg2, T3 arg3);
    // 0x17000037
    public T FormatString { get; set; }
    // 0x17000038
    public T MinSize { get; set; }
  }
}

namespace Cysharp.Text
{
  // token 0x02000039
  public sealed class Utf8PreparedFormat`4
  {
    // 0x040000C1
    string <FormatString>k__BackingField;
    // 0x040000C2
    int <MinSize>k__BackingField;
    // 0x040000C3
    Cysharp.Text.Utf8FormatSegment[] segments;
    // 0x040000C4
    byte[] utf8PreEncodedbuffer;
    // 0x06000192  slot 65535  no body
    public string get_FormatString();
    // 0x06000193  slot 65535  no body
    public int get_MinSize();
    // 0x06000194  slot 65535  no body
    public void .ctor(string format);
    // 0x06000195  slot 65535  no body
    public string Format(T1 arg1, T2 arg2, T3 arg3, T4 arg4);
    // 0x06000196  slot 65535  no body
    public void FormatTo(TBufferWriter sb, T1 arg1, T2 arg2, T3 arg3, T4 arg4);
    // 0x17000039
    public T FormatString { get; set; }
    // 0x1700003A
    public T MinSize { get; set; }
  }
}

namespace Cysharp.Text
{
  // token 0x0200003A
  public sealed class Utf8PreparedFormat`5
  {
    // 0x040000C5
    string <FormatString>k__BackingField;
    // 0x040000C6
    int <MinSize>k__BackingField;
    // 0x040000C7
    Cysharp.Text.Utf8FormatSegment[] segments;
    // 0x040000C8
    byte[] utf8PreEncodedbuffer;
    // 0x06000197  slot 65535  no body
    public string get_FormatString();
    // 0x06000198  slot 65535  no body
    public int get_MinSize();
    // 0x06000199  slot 65535  no body
    public void .ctor(string format);
    // 0x0600019A  slot 65535  no body
    public string Format(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5);
    // 0x0600019B  slot 65535  no body
    public void FormatTo(TBufferWriter sb, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5);
    // 0x1700003B
    public T FormatString { get; set; }
    // 0x1700003C
    public T MinSize { get; set; }
  }
}

namespace Cysharp.Text
{
  // token 0x0200003B
  public sealed class Utf8PreparedFormat`6
  {
    // 0x040000C9
    string <FormatString>k__BackingField;
    // 0x040000CA
    int <MinSize>k__BackingField;
    // 0x040000CB
    Cysharp.Text.Utf8FormatSegment[] segments;
    // 0x040000CC
    byte[] utf8PreEncodedbuffer;
    // 0x0600019C  slot 65535  no body
    public string get_FormatString();
    // 0x0600019D  slot 65535  no body
    public int get_MinSize();
    // 0x0600019E  slot 65535  no body
    public void .ctor(string format);
    // 0x0600019F  slot 65535  no body
    public string Format(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6);
    // 0x060001A0  slot 65535  no body
    public void FormatTo(TBufferWriter sb, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6);
    // 0x1700003D
    public T FormatString { get; set; }
    // 0x1700003E
    public T MinSize { get; set; }
  }
}

namespace Cysharp.Text
{
  // token 0x0200003C
  public sealed class Utf8PreparedFormat`7
  {
    // 0x040000CD
    string <FormatString>k__BackingField;
    // 0x040000CE
    int <MinSize>k__BackingField;
    // 0x040000CF
    Cysharp.Text.Utf8FormatSegment[] segments;
    // 0x040000D0
    byte[] utf8PreEncodedbuffer;
    // 0x060001A1  slot 65535  no body
    public string get_FormatString();
    // 0x060001A2  slot 65535  no body
    public int get_MinSize();
    // 0x060001A3  slot 65535  no body
    public void .ctor(string format);
    // 0x060001A4  slot 65535  no body
    public string Format(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7);
    // 0x060001A5  slot 65535  no body
    public void FormatTo(TBufferWriter sb, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7);
    // 0x1700003F
    public T FormatString { get; set; }
    // 0x17000040
    public T MinSize { get; set; }
  }
}

namespace Cysharp.Text
{
  // token 0x0200003D
  public sealed class Utf8PreparedFormat`8
  {
    // 0x040000D1
    string <FormatString>k__BackingField;
    // 0x040000D2
    int <MinSize>k__BackingField;
    // 0x040000D3
    Cysharp.Text.Utf8FormatSegment[] segments;
    // 0x040000D4
    byte[] utf8PreEncodedbuffer;
    // 0x060001A6  slot 65535  no body
    public string get_FormatString();
    // 0x060001A7  slot 65535  no body
    public int get_MinSize();
    // 0x060001A8  slot 65535  no body
    public void .ctor(string format);
    // 0x060001A9  slot 65535  no body
    public string Format(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8);
    // 0x060001AA  slot 65535  no body
    public void FormatTo(TBufferWriter sb, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8);
    // 0x17000041
    public T FormatString { get; set; }
    // 0x17000042
    public T MinSize { get; set; }
  }
}

namespace Cysharp.Text
{
  // token 0x0200003E
  public sealed class Utf8PreparedFormat`9
  {
    // 0x040000D5
    string <FormatString>k__BackingField;
    // 0x040000D6
    int <MinSize>k__BackingField;
    // 0x040000D7
    Cysharp.Text.Utf8FormatSegment[] segments;
    // 0x040000D8
    byte[] utf8PreEncodedbuffer;
    // 0x060001AB  slot 65535  no body
    public string get_FormatString();
    // 0x060001AC  slot 65535  no body
    public int get_MinSize();
    // 0x060001AD  slot 65535  no body
    public void .ctor(string format);
    // 0x060001AE  slot 65535  no body
    public string Format(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9);
    // 0x060001AF  slot 65535  no body
    public void FormatTo(TBufferWriter sb, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9);
    // 0x17000043
    public T FormatString { get; set; }
    // 0x17000044
    public T MinSize { get; set; }
  }
}

namespace Cysharp.Text
{
  // token 0x0200003F
  public sealed class Utf8PreparedFormat`10
  {
    // 0x040000D9
    string <FormatString>k__BackingField;
    // 0x040000DA
    int <MinSize>k__BackingField;
    // 0x040000DB
    Cysharp.Text.Utf8FormatSegment[] segments;
    // 0x040000DC
    byte[] utf8PreEncodedbuffer;
    // 0x060001B0  slot 65535  no body
    public string get_FormatString();
    // 0x060001B1  slot 65535  no body
    public int get_MinSize();
    // 0x060001B2  slot 65535  no body
    public void .ctor(string format);
    // 0x060001B3  slot 65535  no body
    public string Format(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10);
    // 0x060001B4  slot 65535  no body
    public void FormatTo(TBufferWriter sb, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10);
    // 0x17000045
    public T FormatString { get; set; }
    // 0x17000046
    public T MinSize { get; set; }
  }
}

namespace Cysharp.Text
{
  // token 0x02000040
  public sealed class Utf8PreparedFormat`11
  {
    // 0x040000DD
    string <FormatString>k__BackingField;
    // 0x040000DE
    int <MinSize>k__BackingField;
    // 0x040000DF
    Cysharp.Text.Utf8FormatSegment[] segments;
    // 0x040000E0
    byte[] utf8PreEncodedbuffer;
    // 0x060001B5  slot 65535  no body
    public string get_FormatString();
    // 0x060001B6  slot 65535  no body
    public int get_MinSize();
    // 0x060001B7  slot 65535  no body
    public void .ctor(string format);
    // 0x060001B8  slot 65535  no body
    public string Format(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11);
    // 0x060001B9  slot 65535  no body
    public void FormatTo(TBufferWriter sb, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11);
    // 0x17000047
    public T FormatString { get; set; }
    // 0x17000048
    public T MinSize { get; set; }
  }
}

namespace Cysharp.Text
{
  // token 0x02000041
  public sealed class Utf8PreparedFormat`12
  {
    // 0x040000E1
    string <FormatString>k__BackingField;
    // 0x040000E2
    int <MinSize>k__BackingField;
    // 0x040000E3
    Cysharp.Text.Utf8FormatSegment[] segments;
    // 0x040000E4
    byte[] utf8PreEncodedbuffer;
    // 0x060001BA  slot 65535  no body
    public string get_FormatString();
    // 0x060001BB  slot 65535  no body
    public int get_MinSize();
    // 0x060001BC  slot 65535  no body
    public void .ctor(string format);
    // 0x060001BD  slot 65535  no body
    public string Format(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12);
    // 0x060001BE  slot 65535  no body
    public void FormatTo(TBufferWriter sb, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12);
    // 0x17000049
    public T FormatString { get; set; }
    // 0x1700004A
    public T MinSize { get; set; }
  }
}

namespace Cysharp.Text
{
  // token 0x02000042
  public sealed class Utf8PreparedFormat`13
  {
    // 0x040000E5
    string <FormatString>k__BackingField;
    // 0x040000E6
    int <MinSize>k__BackingField;
    // 0x040000E7
    Cysharp.Text.Utf8FormatSegment[] segments;
    // 0x040000E8
    byte[] utf8PreEncodedbuffer;
    // 0x060001BF  slot 65535  no body
    public string get_FormatString();
    // 0x060001C0  slot 65535  no body
    public int get_MinSize();
    // 0x060001C1  slot 65535  no body
    public void .ctor(string format);
    // 0x060001C2  slot 65535  no body
    public string Format(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13);
    // 0x060001C3  slot 65535  no body
    public void FormatTo(TBufferWriter sb, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13);
    // 0x1700004B
    public T FormatString { get; set; }
    // 0x1700004C
    public T MinSize { get; set; }
  }
}

namespace Cysharp.Text
{
  // token 0x02000043
  public sealed class Utf8PreparedFormat`14
  {
    // 0x040000E9
    string <FormatString>k__BackingField;
    // 0x040000EA
    int <MinSize>k__BackingField;
    // 0x040000EB
    Cysharp.Text.Utf8FormatSegment[] segments;
    // 0x040000EC
    byte[] utf8PreEncodedbuffer;
    // 0x060001C4  slot 65535  no body
    public string get_FormatString();
    // 0x060001C5  slot 65535  no body
    public int get_MinSize();
    // 0x060001C6  slot 65535  no body
    public void .ctor(string format);
    // 0x060001C7  slot 65535  no body
    public string Format(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14);
    // 0x060001C8  slot 65535  no body
    public void FormatTo(TBufferWriter sb, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14);
    // 0x1700004D
    public T FormatString { get; set; }
    // 0x1700004E
    public T MinSize { get; set; }
  }
}

namespace Cysharp.Text
{
  // token 0x02000044
  public sealed class Utf8PreparedFormat`15
  {
    // 0x040000ED
    string <FormatString>k__BackingField;
    // 0x040000EE
    int <MinSize>k__BackingField;
    // 0x040000EF
    Cysharp.Text.Utf8FormatSegment[] segments;
    // 0x040000F0
    byte[] utf8PreEncodedbuffer;
    // 0x060001C9  slot 65535  no body
    public string get_FormatString();
    // 0x060001CA  slot 65535  no body
    public int get_MinSize();
    // 0x060001CB  slot 65535  no body
    public void .ctor(string format);
    // 0x060001CC  slot 65535  no body
    public string Format(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14, T15 arg15);
    // 0x060001CD  slot 65535  no body
    public void FormatTo(TBufferWriter sb, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14, T15 arg15);
    // 0x1700004F
    public T FormatString { get; set; }
    // 0x17000050
    public T MinSize { get; set; }
  }
}

namespace Cysharp.Text
{
  // token 0x02000045
  public sealed class Utf8PreparedFormat`16
  {
    // 0x040000F1
    string <FormatString>k__BackingField;
    // 0x040000F2
    int <MinSize>k__BackingField;
    // 0x040000F3
    Cysharp.Text.Utf8FormatSegment[] segments;
    // 0x040000F4
    byte[] utf8PreEncodedbuffer;
    // 0x060001CE  slot 65535  no body
    public string get_FormatString();
    // 0x060001CF  slot 65535  no body
    public int get_MinSize();
    // 0x060001D0  slot 65535  no body
    public void .ctor(string format);
    // 0x060001D1  slot 65535  no body
    public string Format(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14, T15 arg15, T16 arg16);
    // 0x060001D2  slot 65535  no body
    public void FormatTo(TBufferWriter sb, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14, T15 arg15, T16 arg16);
    // 0x17000051
    public T FormatString { get; set; }
    // 0x17000052
    public T MinSize { get; set; }
  }
}

namespace Cysharp.Text
{
  // token 0x02000046
  internal sealed interface PreparedFormatHelper
  {
    // 0x060001D3  slot 65535  RVA 0x039F25D0
    internal static Cysharp.Text.Utf16FormatSegment[] Utf16Parse(string format);
    // 0x060001D4  slot 65535  RVA 0x039F2D40
    internal static Cysharp.Text.Utf8FormatSegment[] Utf8Parse(string format, byte[] utf8buffer);
  }
}

namespace Cysharp.Text
{
  // token 0x02000047
  internal sealed struct Utf8FormatSegment
  {
    // 0x040000F5
    int NotFormatIndex;
    // 0x040000F6
    int Offset;
    // 0x040000F7
    int Count;
    // 0x040000F8
    int FormatIndex;
    // 0x040000F9
    System.Buffers.StandardFormat StandardFormat;
    // 0x040000FA
    int Alignment;
    // 0x060001D5  slot 65535  RVA 0x03A036BC
    public bool get_IsFormatArgument();
    // 0x060001D6  slot 65535  RVA 0x039F35A0
    public void .ctor(int offset, int count, int formatIndex, System.Buffers.StandardFormat format, int alignment);
    // 0x17000053
    public T IsFormatArgument { get; set; }
  }
}

namespace Cysharp.Text
{
  // token 0x02000048
  internal sealed struct Utf16FormatSegment
  {
    // 0x040000FB
    int NotFormatIndex;
    // 0x040000FC
    int Offset;
    // 0x040000FD
    int Count;
    // 0x040000FE
    int FormatIndex;
    // 0x040000FF
    int Alignment;
    // 0x060001D7  slot 65535  RVA 0x039F4B74
    public bool get_IsFormatArgument();
    // 0x060001D8  slot 65535  RVA 0x039F2D34
    public void .ctor(int offset, int count, int formatIndex, int alignment);
    // 0x17000054
    public T IsFormatArgument { get; set; }
  }
}

namespace Cysharp.Text
{
  // token 0x02000049
  internal sealed struct ReadOnlyListAdaptor`1
  {
    // 0x04000100
    System.Collections.Generic.IList<T> _list;
    // 0x060001D9  slot 65535  no body
    public void .ctor(System.Collections.Generic.IList<T> list);
    // 0x060001DA  slot 4  no body
    public virtual sealed T get_Item(int index);
    // 0x060001DB  slot 5  no body
    public virtual sealed int get_Count();
    // 0x060001DC  slot 6  no body
    public virtual sealed System.Collections.Generic.IEnumerator<T> GetEnumerator();
    // 0x060001DD  slot 7  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x17000055
    public T Item { get; set; }
    // 0x17000056
    public T Count { get; set; }
  }
}

namespace Cysharp.Text
{
  // token 0x0200004A
  internal sealed interface Int32
  {
    // 0x060001DE  slot 65535  RVA 0x048E4FC0
    public static bool IsNumber(char c);
    // 0x060001DF  slot 65535  RVA 0x048E4FD4
    public static int Parse(System.ReadOnlySpan<char> s);
  }
}

namespace Cysharp.Text
{
  // token 0x0200004B
  internal sealed interface ShimsExtensions
  {
    // 0x060001E0  slot 65535  RVA 0x039F35B4
    public static int GetBytes(System.Text.Encoding encoding, System.ReadOnlySpan<char> span, System.Span<byte> bytes);
    // 0x060001E1  slot 65535  RVA 0x039F3694
    public static bool TryFormat(System.Guid value, System.Span<char> destination, int charsWritten, System.ReadOnlySpan<char> format);
    // 0x060001E2  slot 65535  RVA 0x039F3728
    public static bool TryFormat(System.TimeSpan value, System.Span<char> destination, int charsWritten, System.ReadOnlySpan<char> format);
    // 0x060001E3  slot 65535  RVA 0x039F3934
    public static bool TryFormat(System.DateTime value, System.Span<char> destination, int charsWritten, System.ReadOnlySpan<char> format);
    // 0x060001E4  slot 65535  RVA 0x039F3AD0
    public static bool TryFormat(System.DateTimeOffset value, System.Span<char> destination, int charsWritten, System.ReadOnlySpan<char> format);
    // 0x060001E5  slot 65535  RVA 0x039F3C6C
    public static bool TryFormat(System.Decimal value, System.Span<char> destination, int charsWritten, System.ReadOnlySpan<char> format);
    // 0x060001E6  slot 65535  RVA 0x039F3D64
    public static bool TryFormat(float value, System.Span<char> destination, int charsWritten, System.ReadOnlySpan<char> format);
    // 0x060001E7  slot 65535  RVA 0x039F3E54
    public static bool TryFormat(double value, System.Span<char> destination, int charsWritten, System.ReadOnlySpan<char> format);
    // 0x060001E8  slot 65535  RVA 0x039F3F44
    public static bool TryFormat(sbyte value, System.Span<char> destination, int charsWritten, System.ReadOnlySpan<char> format);
    // 0x060001E9  slot 65535  RVA 0x039F415C
    public static bool TryFormat(short value, System.Span<char> destination, int charsWritten, System.ReadOnlySpan<char> format);
    // 0x060001EA  slot 65535  RVA 0x039F4374
    public static bool TryFormat(int value, System.Span<char> destination, int charsWritten, System.ReadOnlySpan<char> format);
    // 0x060001EB  slot 65535  RVA 0x039F44A0
    public static bool TryFormat(long value, System.Span<char> destination, int charsWritten, System.ReadOnlySpan<char> format);
    // 0x060001EC  slot 65535  RVA 0x039F45CC
    public static bool TryFormat(byte value, System.Span<char> destination, int charsWritten, System.ReadOnlySpan<char> format);
    // 0x060001ED  slot 65535  RVA 0x039F46F8
    public static bool TryFormat(ushort value, System.Span<char> destination, int charsWritten, System.ReadOnlySpan<char> format);
    // 0x060001EE  slot 65535  RVA 0x039F4824
    public static bool TryFormat(uint value, System.Span<char> destination, int charsWritten, System.ReadOnlySpan<char> format);
    // 0x060001EF  slot 65535  RVA 0x039F4950
    public static bool TryFormat(ulong value, System.Span<char> destination, int charsWritten, System.ReadOnlySpan<char> format);
    // 0x060001F0  slot 65535  RVA 0x039F38C4
    private static string GetFormat(System.ReadOnlySpan<char> format);
  }
}

  // token 0x0200004D
  public sealed class TryFormat`1 : System.MulticastDelegate
  {
    // 0x0600027F  slot 65535  no body
    public void .ctor(object object, System.IntPtr method);
    // 0x06000280  slot 13  no body
    public virtual bool Invoke(T value, System.Span<char> destination, int charsWritten, System.ReadOnlySpan<char> format);
    // 0x06000281  slot 14  no body
    public virtual System.IAsyncResult BeginInvoke(T value, System.Span<char> destination, int charsWritten, System.ReadOnlySpan<char> format, System.AsyncCallback callback, object object);
    // 0x06000282  slot 15  no body
    public virtual bool EndInvoke(int charsWritten, System.IAsyncResult result);
  }

  // token 0x0200004E
  private sealed interface ExceptionUtil
  {
    // 0x06000283  slot 65535  RVA 0x04EDE004
    public static void ThrowArgumentOutOfRangeException(string paramName);
  }

  // token 0x0200004F
  public sealed interface FormatterCache`1
  {
    // 0x0400010B
    TryFormat<T> TryFormatDelegate;
    // 0x06000284  slot 65535  no body
    private static void .cctor();
    // 0x06000285  slot 65535  no body
    private static bool TryFormatString(T value, System.Span<char> dest, int written, System.ReadOnlySpan<char> format);
    // 0x06000286  slot 65535  no body
    private static bool TryFormatDefault(T value, System.Span<char> dest, int written, System.ReadOnlySpan<char> format);
  }

  // token 0x02000050
  private sealed class <>c
  {
    // 0x0400010C
    <>c <>9;
    // 0x0400010D
    TryFormat<sbyte> <>9__36_0;
    // 0x0400010E
    TryFormat<short> <>9__36_1;
    // 0x0400010F
    TryFormat<int> <>9__36_2;
    // 0x04000110
    TryFormat<long> <>9__36_3;
    // 0x04000111
    TryFormat<byte> <>9__36_4;
    // 0x04000112
    TryFormat<ushort> <>9__36_5;
    // 0x04000113
    TryFormat<uint> <>9__36_6;
    // 0x04000114
    TryFormat<ulong> <>9__36_7;
    // 0x04000115
    TryFormat<float> <>9__36_8;
    // 0x04000116
    TryFormat<double> <>9__36_9;
    // 0x04000117
    TryFormat<System.TimeSpan> <>9__36_10;
    // 0x04000118
    TryFormat<System.DateTime> <>9__36_11;
    // 0x04000119
    TryFormat<System.DateTimeOffset> <>9__36_12;
    // 0x0400011A
    TryFormat<System.Decimal> <>9__36_13;
    // 0x0400011B
    TryFormat<System.Guid> <>9__36_14;
    // 0x0400011C
    TryFormat<System.IntPtr> <>9__36_15;
    // 0x0400011D
    TryFormat<System.UIntPtr> <>9__36_16;
    // 0x06000287  slot 65535  RVA 0x04EDD514
    private static void .cctor();
    // 0x06000288  slot 65535  RVA 0x04EDD574
    public void .ctor();
    // 0x06000289  slot 65535  RVA 0x04EDD57C
    internal bool <CreateFormatter>b__36_0(sbyte x, System.Span<char> dest, int written, System.ReadOnlySpan<char> format);
    // 0x0600028A  slot 65535  RVA 0x04EDD648
    internal bool <CreateFormatter>b__36_1(short x, System.Span<char> dest, int written, System.ReadOnlySpan<char> format);
    // 0x0600028B  slot 65535  RVA 0x04EDD714
    internal bool <CreateFormatter>b__36_2(int x, System.Span<char> dest, int written, System.ReadOnlySpan<char> format);
    // 0x0600028C  slot 65535  RVA 0x04EDD7E0
    internal bool <CreateFormatter>b__36_3(long x, System.Span<char> dest, int written, System.ReadOnlySpan<char> format);
    // 0x0600028D  slot 65535  RVA 0x04EDD8AC
    internal bool <CreateFormatter>b__36_4(byte x, System.Span<char> dest, int written, System.ReadOnlySpan<char> format);
    // 0x0600028E  slot 65535  RVA 0x04EDD978
    internal bool <CreateFormatter>b__36_5(ushort x, System.Span<char> dest, int written, System.ReadOnlySpan<char> format);
    // 0x0600028F  slot 65535  RVA 0x04EDDA44
    internal bool <CreateFormatter>b__36_6(uint x, System.Span<char> dest, int written, System.ReadOnlySpan<char> format);
    // 0x06000290  slot 65535  RVA 0x04EDDB10
    internal bool <CreateFormatter>b__36_7(ulong x, System.Span<char> dest, int written, System.ReadOnlySpan<char> format);
    // 0x06000291  slot 65535  RVA 0x04EDDBDC
    internal bool <CreateFormatter>b__36_8(float x, System.Span<char> dest, int written, System.ReadOnlySpan<char> format);
    // 0x06000292  slot 65535  RVA 0x04EDDC30
    internal bool <CreateFormatter>b__36_9(double x, System.Span<char> dest, int written, System.ReadOnlySpan<char> format);
    // 0x06000293  slot 65535  RVA 0x04EDDC84
    internal bool <CreateFormatter>b__36_10(System.TimeSpan x, System.Span<char> dest, int written, System.ReadOnlySpan<char> format);
    // 0x06000294  slot 65535  RVA 0x04EDDCDC
    internal bool <CreateFormatter>b__36_11(System.DateTime x, System.Span<char> dest, int written, System.ReadOnlySpan<char> format);
    // 0x06000295  slot 65535  RVA 0x04EDDD34
    internal bool <CreateFormatter>b__36_12(System.DateTimeOffset x, System.Span<char> dest, int written, System.ReadOnlySpan<char> format);
    // 0x06000296  slot 65535  RVA 0x04EDDD94
    internal bool <CreateFormatter>b__36_13(System.Decimal x, System.Span<char> dest, int written, System.ReadOnlySpan<char> format);
    // 0x06000297  slot 65535  RVA 0x04EDDDF4
    internal bool <CreateFormatter>b__36_14(System.Guid x, System.Span<char> dest, int written, System.ReadOnlySpan<char> format);
    // 0x06000298  slot 65535  RVA 0x04EDDE54
    internal bool <CreateFormatter>b__36_15(System.IntPtr x, System.Span<char> dest, int written, System.ReadOnlySpan<char> _);
    // 0x06000299  slot 65535  RVA 0x04EDDF08
    internal bool <CreateFormatter>b__36_16(System.UIntPtr x, System.Span<char> dest, int written, System.ReadOnlySpan<char> _);
  }

  // token 0x02000051
  private sealed class <>c__153`1
  {
    // 0x0400011E
    <T> <>9;
    // 0x0400011F
    TryFormat<System.Nullable<T>> <>9__153_0;
    // 0x0600029A  slot 65535  no body
    private static void .cctor();
    // 0x0600029B  slot 65535  no body
    public void .ctor();
    // 0x0600029C  slot 65535  no body
    internal bool <CreateNullableFormatter>b__153_0(System.Nullable<T> x, System.Span<char> dest, int written, System.ReadOnlySpan<char> format);
  }

namespace Cysharp.Text
{
  // token 0x0200004C
  public sealed struct Utf16ValueStringBuilder
  {
    // 0x04000101
    int ThreadStaticBufferSize;
    // 0x04000102
    int DefaultBufferSize;
    // 0x04000103
    char newLine1;
    // 0x04000104
    char newLine2;
    // 0x04000105
    bool crlf;
    // 0x04000106
    char[] scratchBuffer;
    // 0x04000107
    bool scratchBufferUsed;
    // 0x04000108
    char[] buffer;
    // 0x04000109
    int index;
    // 0x0400010A
    bool disposeImmediately;
    // 0x060001F1  slot 65535  no body
    public void AppendJoin(char separator, T[] values);
    // 0x060001F2  slot 65535  no body
    public void AppendJoin(char separator, System.Collections.Generic.List<T> values);
    // 0x060001F3  slot 65535  no body
    public void AppendJoin(char separator, System.ReadOnlySpan<T> values);
    // 0x060001F4  slot 65535  no body
    public void AppendJoin(char separator, System.Collections.Generic.IEnumerable<T> values);
    // 0x060001F5  slot 65535  no body
    public void AppendJoin(char separator, System.Collections.Generic.ICollection<T> values);
    // 0x060001F6  slot 65535  no body
    public void AppendJoin(char separator, System.Collections.Generic.IList<T> values);
    // 0x060001F7  slot 65535  no body
    public void AppendJoin(char separator, System.Collections.Generic.IReadOnlyList<T> values);
    // 0x060001F8  slot 65535  no body
    public void AppendJoin(char separator, System.Collections.Generic.IReadOnlyCollection<T> values);
    // 0x060001F9  slot 65535  no body
    public void AppendJoin(string separator, T[] values);
    // 0x060001FA  slot 65535  no body
    public void AppendJoin(string separator, System.Collections.Generic.List<T> values);
    // 0x060001FB  slot 65535  no body
    public void AppendJoin(string separator, System.ReadOnlySpan<T> values);
    // 0x060001FC  slot 65535  no body
    public void AppendJoin(string separator, System.Collections.Generic.IEnumerable<T> values);
    // 0x060001FD  slot 65535  no body
    public void AppendJoin(string separator, System.Collections.Generic.ICollection<T> values);
    // 0x060001FE  slot 65535  no body
    public void AppendJoin(string separator, System.Collections.Generic.IList<T> values);
    // 0x060001FF  slot 65535  no body
    public void AppendJoin(string separator, System.Collections.Generic.IReadOnlyList<T> values);
    // 0x06000200  slot 65535  no body
    public void AppendJoin(string separator, System.Collections.Generic.IReadOnlyCollection<T> values);
    // 0x06000201  slot 65535  no body
    internal void AppendJoinInternal(System.ReadOnlySpan<char> separator, System.Collections.Generic.IList<T> values);
    // 0x06000202  slot 65535  no body
    internal void AppendJoinInternal(System.ReadOnlySpan<char> separator, System.Collections.Generic.IReadOnlyList<T> values);
    // 0x06000203  slot 65535  no body
    internal void AppendJoinInternal(System.ReadOnlySpan<char> separator, System.ReadOnlySpan<T> values);
    // 0x06000204  slot 65535  no body
    internal void AppendJoinInternal(System.ReadOnlySpan<char> separator, System.Collections.Generic.IEnumerable<T> values);
    // 0x06000205  slot 65535  no body
    public void AppendFormat(string format, T1 arg1);
    // 0x06000206  slot 65535  no body
    public void AppendFormat(string format, T1 arg1, T2 arg2);
    // 0x06000207  slot 65535  no body
    public void AppendFormat(string format, T1 arg1, T2 arg2, T3 arg3);
    // 0x06000208  slot 65535  no body
    public void AppendFormat(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4);
    // 0x06000209  slot 65535  no body
    public void AppendFormat(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5);
    // 0x0600020A  slot 65535  no body
    public void AppendFormat(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6);
    // 0x0600020B  slot 65535  no body
    public void AppendFormat(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7);
    // 0x0600020C  slot 65535  no body
    public void AppendFormat(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8);
    // 0x0600020D  slot 65535  no body
    public void AppendFormat(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9);
    // 0x0600020E  slot 65535  no body
    public void AppendFormat(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10);
    // 0x0600020F  slot 65535  no body
    public void AppendFormat(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11);
    // 0x06000210  slot 65535  no body
    public void AppendFormat(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12);
    // 0x06000211  slot 65535  no body
    public void AppendFormat(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13);
    // 0x06000212  slot 65535  no body
    public void AppendFormat(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14);
    // 0x06000213  slot 65535  no body
    public void AppendFormat(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14, T15 arg15);
    // 0x06000214  slot 65535  no body
    public void AppendFormat(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14, T15 arg15, T16 arg16);
    // 0x06000215  slot 65535  RVA 0x039F4B84
    private static object CreateFormatter(System.Type type);
    // 0x06000216  slot 65535  RVA 0x039F6678
    public void Append(byte value);
    // 0x06000217  slot 65535  RVA 0x039F6A80
    public void Append(byte value, string format);
    // 0x06000218  slot 65535  RVA 0x039F6D08
    public void AppendLine(byte value);
    // 0x06000219  slot 65535  RVA 0x039F6FE4
    public void AppendLine(byte value, string format);
    // 0x0600021A  slot 65535  RVA 0x039F73D0
    public void Append(System.DateTime value);
    // 0x0600021B  slot 65535  RVA 0x039F7548
    public void Append(System.DateTime value, string format);
    // 0x0600021C  slot 65535  RVA 0x039F77D0
    public void AppendLine(System.DateTime value);
    // 0x0600021D  slot 65535  RVA 0x039F7AAC
    public void AppendLine(System.DateTime value, string format);
    // 0x0600021E  slot 65535  RVA 0x039F7E98
    public void Append(System.DateTimeOffset value);
    // 0x0600021F  slot 65535  RVA 0x039F8024
    public void Append(System.DateTimeOffset value, string format);
    // 0x06000220  slot 65535  RVA 0x039F82C0
    public void AppendLine(System.DateTimeOffset value);
    // 0x06000221  slot 65535  RVA 0x039F85B0
    public void AppendLine(System.DateTimeOffset value, string format);
    // 0x06000222  slot 65535  RVA 0x039F89B0
    public void Append(System.Decimal value);
    // 0x06000223  slot 65535  RVA 0x039F8B3C
    public void Append(System.Decimal value, string format);
    // 0x06000224  slot 65535  RVA 0x039F8DD8
    public void AppendLine(System.Decimal value);
    // 0x06000225  slot 65535  RVA 0x039F90C8
    public void AppendLine(System.Decimal value, string format);
    // 0x06000226  slot 65535  RVA 0x039F94C8
    public void Append(double value);
    // 0x06000227  slot 65535  RVA 0x039F9648
    public void Append(double value, string format);
    // 0x06000228  slot 65535  RVA 0x039F98D8
    public void AppendLine(double value);
    // 0x06000229  slot 65535  RVA 0x039F9BBC
    public void AppendLine(double value, string format);
    // 0x0600022A  slot 65535  RVA 0x039F9FB0
    public void Append(short value);
    // 0x0600022B  slot 65535  RVA 0x039FA128
    public void Append(short value, string format);
    // 0x0600022C  slot 65535  RVA 0x039FA3B0
    public void AppendLine(short value);
    // 0x0600022D  slot 65535  RVA 0x039FA68C
    public void AppendLine(short value, string format);
    // 0x0600022E  slot 65535  RVA 0x039FAA78
    public void Append(int value);
    // 0x0600022F  slot 65535  RVA 0x039FABF0
    public void Append(int value, string format);
    // 0x06000230  slot 65535  RVA 0x039FAE78
    public void AppendLine(int value);
    // 0x06000231  slot 65535  RVA 0x039FB154
    public void AppendLine(int value, string format);
    // 0x06000232  slot 65535  RVA 0x039FB540
    public void Append(long value);
    // 0x06000233  slot 65535  RVA 0x039FB6B8
    public void Append(long value, string format);
    // 0x06000234  slot 65535  RVA 0x039FB940
    public void AppendLine(long value);
    // 0x06000235  slot 65535  RVA 0x039FBC1C
    public void AppendLine(long value, string format);
    // 0x06000236  slot 65535  RVA 0x039FC008
    public void Append(sbyte value);
    // 0x06000237  slot 65535  RVA 0x039FC180
    public void Append(sbyte value, string format);
    // 0x06000238  slot 65535  RVA 0x039FC408
    public void AppendLine(sbyte value);
    // 0x06000239  slot 65535  RVA 0x039FC6E4
    public void AppendLine(sbyte value, string format);
    // 0x0600023A  slot 65535  RVA 0x039FCAD0
    public void Append(float value);
    // 0x0600023B  slot 65535  RVA 0x039FCC50
    public void Append(float value, string format);
    // 0x0600023C  slot 65535  RVA 0x039FCEE0
    public void AppendLine(float value);
    // 0x0600023D  slot 65535  RVA 0x039FD1C4
    public void AppendLine(float value, string format);
    // 0x0600023E  slot 65535  RVA 0x039FD5B8
    public void Append(System.TimeSpan value);
    // 0x0600023F  slot 65535  RVA 0x039FD730
    public void Append(System.TimeSpan value, string format);
    // 0x06000240  slot 65535  RVA 0x039FD9B8
    public void AppendLine(System.TimeSpan value);
    // 0x06000241  slot 65535  RVA 0x039FDC94
    public void AppendLine(System.TimeSpan value, string format);
    // 0x06000242  slot 65535  RVA 0x039FE080
    public void Append(ushort value);
    // 0x06000243  slot 65535  RVA 0x039FE1F8
    public void Append(ushort value, string format);
    // 0x06000244  slot 65535  RVA 0x039FE480
    public void AppendLine(ushort value);
    // 0x06000245  slot 65535  RVA 0x039FE75C
    public void AppendLine(ushort value, string format);
    // 0x06000246  slot 65535  RVA 0x039FEB48
    public void Append(uint value);
    // 0x06000247  slot 65535  RVA 0x039FECC0
    public void Append(uint value, string format);
    // 0x06000248  slot 65535  RVA 0x039FEF48
    public void AppendLine(uint value);
    // 0x06000249  slot 65535  RVA 0x039FF224
    public void AppendLine(uint value, string format);
    // 0x0600024A  slot 65535  RVA 0x039FF610
    public void Append(ulong value);
    // 0x0600024B  slot 65535  RVA 0x039FF788
    public void Append(ulong value, string format);
    // 0x0600024C  slot 65535  RVA 0x039FFA10
    public void AppendLine(ulong value);
    // 0x0600024D  slot 65535  RVA 0x039FFCEC
    public void AppendLine(ulong value, string format);
    // 0x0600024E  slot 65535  RVA 0x03A000D8
    public void Append(System.Guid value);
    // 0x0600024F  slot 65535  RVA 0x03A00264
    public void Append(System.Guid value, string format);
    // 0x06000250  slot 65535  RVA 0x03A00500
    public void AppendLine(System.Guid value);
    // 0x06000251  slot 65535  RVA 0x03A007F0
    public void AppendLine(System.Guid value, string format);
    // 0x06000252  slot 65535  RVA 0x03A00BF0
    private static void .cctor();
    // 0x06000253  slot 65535  RVA 0x03A00CAC
    public int get_Length();
    // 0x06000254  slot 65535  RVA 0x03A00CB4
    public System.ReadOnlySpan<char> AsSpan();
    // 0x06000255  slot 65535  RVA 0x03A00DB8
    public System.ReadOnlyMemory<char> AsMemory();
    // 0x06000256  slot 65535  RVA 0x039F4B08
    public System.ArraySegment<char> AsArraySegment();
    // 0x06000257  slot 65535  RVA 0x03A00E5C
    public void .ctor(bool disposeImmediately);
    // 0x06000258  slot 4  RVA 0x03A010D8
    public virtual sealed void Dispose();
    // 0x06000259  slot 65535  RVA 0x03A0122C
    public void Clear();
    // 0x0600025A  slot 65535  RVA 0x03A01234
    public void TryGrow(int sizeHint);
    // 0x0600025B  slot 65535  RVA 0x039F67F0
    public void Grow(int sizeHint);
    // 0x0600025C  slot 65535  RVA 0x03A01264
    public void AppendLine();
    // 0x0600025D  slot 65535  RVA 0x03A013EC
    public void Append(char value);
    // 0x0600025E  slot 65535  RVA 0x03A01478
    public void Append(char value, int repeatCount);
    // 0x0600025F  slot 65535  RVA 0x03A01648
    public void AppendLine(char value);
    // 0x06000260  slot 65535  RVA 0x03A01830
    public void Append(string value);
    // 0x06000261  slot 65535  RVA 0x03A018B0
    public void AppendLine(string value);
    // 0x06000262  slot 65535  RVA 0x03A01A98
    public void Append(System.ReadOnlySpan<char> value);
    // 0x06000263  slot 65535  RVA 0x03A01BC0
    public void AppendLine(System.ReadOnlySpan<char> value);
    // 0x06000264  slot 65535  no body
    public void Append(T value);
    // 0x06000265  slot 65535  no body
    public void AppendLine(T value);
    // 0x06000266  slot 65535  RVA 0x03A01E54
    public void Insert(int index, string value, int count);
    // 0x06000267  slot 65535  RVA 0x03A02434
    public void Insert(int index, string value);
    // 0x06000268  slot 65535  RVA 0x03A01F64
    public void Insert(int index, System.ReadOnlySpan<char> value, int count);
    // 0x06000269  slot 65535  RVA 0x03A02540
    public void Replace(char oldChar, char newChar);
    // 0x0600026A  slot 65535  RVA 0x03A0254C
    public void Replace(char oldChar, char newChar, int startIndex, int count);
    // 0x0600026B  slot 65535  RVA 0x03A02650
    public void Replace(string oldValue, string newValue);
    // 0x0600026C  slot 65535  RVA 0x03A02840
    public void Replace(System.ReadOnlySpan<char> oldValue, System.ReadOnlySpan<char> newValue);
    // 0x0600026D  slot 65535  RVA 0x03A0265C
    public void Replace(string oldValue, string newValue, int startIndex, int count);
    // 0x0600026E  slot 65535  RVA 0x03A0288C
    public void Replace(System.ReadOnlySpan<char> oldValue, System.ReadOnlySpan<char> newValue, int startIndex, int count);
    // 0x0600026F  slot 65535  RVA 0x03A031C0
    public void Remove(int startIndex, int length);
    // 0x06000270  slot 65535  RVA 0x03A0339C
    public bool TryCopyTo(System.Span<char> destination, int charsWritten);
    // 0x06000271  slot 3  RVA 0x03A034DC
    public virtual string ToString();
    // 0x06000272  slot 8  RVA 0x03A03550
    public virtual sealed System.Memory<char> GetMemory(int sizeHint);
    // 0x06000273  slot 6  RVA 0x03A01554
    public virtual sealed System.Span<char> GetSpan(int sizeHint);
    // 0x06000274  slot 5  RVA 0x03A01638
    public virtual sealed void Advance(int count);
    // 0x06000275  slot 7  RVA 0x03A0360C
    private virtual sealed void Cysharp.Text.IResettableBufferWriter<System.Char>.Reset();
    // 0x06000276  slot 65535  RVA 0x039F6A24
    private void ThrowArgumentException(string paramName);
    // 0x06000277  slot 65535  RVA 0x03A03614
    private static void ThrowFormatException();
    // 0x06000278  slot 65535  RVA 0x03A03668
    private static void FormatError();
    // 0x06000279  slot 65535  no body
    private void AppendFormatInternal(T arg, int width, System.ReadOnlySpan<char> format, string argName);
    // 0x0600027A  slot 65535  RVA 0x03A01070
    private static void ThrowNestedException();
    // 0x0600027B  slot 65535  no body
    private void AppendFormatInternal(T arg1, System.ReadOnlySpan<char> format, string argName);
    // 0x0600027C  slot 65535  no body
    public static void RegisterTryFormat(TryFormat<T> formatMethod);
    // 0x0600027D  slot 65535  no body
    private static TryFormat<System.Nullable<T>> CreateNullableFormatter();
    // 0x0600027E  slot 65535  no body
    public static void EnableNullableFormat();
    // 0x17000057
    public T Length { get; set; }
  }
}

  // token 0x02000053
  public sealed class TryFormat`1 : System.MulticastDelegate
  {
    // 0x06000325  slot 65535  no body
    public void .ctor(object object, System.IntPtr method);
    // 0x06000326  slot 13  no body
    public virtual bool Invoke(T value, System.Span<byte> destination, int written, System.Buffers.StandardFormat format);
    // 0x06000327  slot 14  no body
    public virtual System.IAsyncResult BeginInvoke(T value, System.Span<byte> destination, int written, System.Buffers.StandardFormat format, System.AsyncCallback callback, object object);
    // 0x06000328  slot 15  no body
    public virtual bool EndInvoke(int written, System.IAsyncResult result);
  }

  // token 0x02000054
  public sealed interface FormatterCache`1
  {
    // 0x0400012B
    TryFormat<T> TryFormatDelegate;
    // 0x06000329  slot 65535  no body
    private static void .cctor();
    // 0x0600032A  slot 65535  no body
    private static bool TryFormatDefault(T value, System.Span<byte> dest, int written, System.Buffers.StandardFormat format);
  }

  // token 0x02000055
  private sealed class <>c
  {
    // 0x0400012C
    <>c <>9;
    // 0x0400012D
    TryFormat<byte> <>9__36_0;
    // 0x0400012E
    TryFormat<System.DateTime> <>9__36_1;
    // 0x0400012F
    TryFormat<System.DateTimeOffset> <>9__36_2;
    // 0x04000130
    TryFormat<System.Decimal> <>9__36_3;
    // 0x04000131
    TryFormat<double> <>9__36_4;
    // 0x04000132
    TryFormat<short> <>9__36_5;
    // 0x04000133
    TryFormat<int> <>9__36_6;
    // 0x04000134
    TryFormat<long> <>9__36_7;
    // 0x04000135
    TryFormat<sbyte> <>9__36_8;
    // 0x04000136
    TryFormat<float> <>9__36_9;
    // 0x04000137
    TryFormat<System.TimeSpan> <>9__36_10;
    // 0x04000138
    TryFormat<ushort> <>9__36_11;
    // 0x04000139
    TryFormat<uint> <>9__36_12;
    // 0x0400013A
    TryFormat<ulong> <>9__36_13;
    // 0x0400013B
    TryFormat<System.Guid> <>9__36_14;
    // 0x0400013C
    TryFormat<bool> <>9__36_15;
    // 0x0400013D
    TryFormat<System.IntPtr> <>9__36_16;
    // 0x0400013E
    TryFormat<System.UIntPtr> <>9__36_17;
    // 0x0600032B  slot 65535  RVA 0x04EDE04C
    private static void .cctor();
    // 0x0600032C  slot 65535  RVA 0x04EDE0AC
    public void .ctor();
    // 0x0600032D  slot 65535  RVA 0x04EDE0B4
    internal bool <CreateFormatter>b__36_0(byte x, System.Span<byte> dest, int written, System.Buffers.StandardFormat format);
    // 0x0600032E  slot 65535  RVA 0x04EDE170
    internal bool <CreateFormatter>b__36_1(System.DateTime x, System.Span<byte> dest, int written, System.Buffers.StandardFormat format);
    // 0x0600032F  slot 65535  RVA 0x04EDE22C
    internal bool <CreateFormatter>b__36_2(System.DateTimeOffset x, System.Span<byte> dest, int written, System.Buffers.StandardFormat format);
    // 0x06000330  slot 65535  RVA 0x04EDE2F0
    internal bool <CreateFormatter>b__36_3(System.Decimal x, System.Span<byte> dest, int written, System.Buffers.StandardFormat format);
    // 0x06000331  slot 65535  RVA 0x04EDE3B4
    internal bool <CreateFormatter>b__36_4(double x, System.Span<byte> dest, int written, System.Buffers.StandardFormat format);
    // 0x06000332  slot 65535  RVA 0x04EDE470
    internal bool <CreateFormatter>b__36_5(short x, System.Span<byte> dest, int written, System.Buffers.StandardFormat format);
    // 0x06000333  slot 65535  RVA 0x04EDE52C
    internal bool <CreateFormatter>b__36_6(int x, System.Span<byte> dest, int written, System.Buffers.StandardFormat format);
    // 0x06000334  slot 65535  RVA 0x04EDE5E8
    internal bool <CreateFormatter>b__36_7(long x, System.Span<byte> dest, int written, System.Buffers.StandardFormat format);
    // 0x06000335  slot 65535  RVA 0x04EDE6A4
    internal bool <CreateFormatter>b__36_8(sbyte x, System.Span<byte> dest, int written, System.Buffers.StandardFormat format);
    // 0x06000336  slot 65535  RVA 0x04EDE760
    internal bool <CreateFormatter>b__36_9(float x, System.Span<byte> dest, int written, System.Buffers.StandardFormat format);
    // 0x06000337  slot 65535  RVA 0x04EDE81C
    internal bool <CreateFormatter>b__36_10(System.TimeSpan x, System.Span<byte> dest, int written, System.Buffers.StandardFormat format);
    // 0x06000338  slot 65535  RVA 0x04EDE8D8
    internal bool <CreateFormatter>b__36_11(ushort x, System.Span<byte> dest, int written, System.Buffers.StandardFormat format);
    // 0x06000339  slot 65535  RVA 0x04EDE994
    internal bool <CreateFormatter>b__36_12(uint x, System.Span<byte> dest, int written, System.Buffers.StandardFormat format);
    // 0x0600033A  slot 65535  RVA 0x04EDEA50
    internal bool <CreateFormatter>b__36_13(ulong x, System.Span<byte> dest, int written, System.Buffers.StandardFormat format);
    // 0x0600033B  slot 65535  RVA 0x04EDEB0C
    internal bool <CreateFormatter>b__36_14(System.Guid x, System.Span<byte> dest, int written, System.Buffers.StandardFormat format);
    // 0x0600033C  slot 65535  RVA 0x04EDEBD0
    internal bool <CreateFormatter>b__36_15(bool x, System.Span<byte> dest, int written, System.Buffers.StandardFormat format);
    // 0x0600033D  slot 65535  RVA 0x04EDEC8C
    internal bool <CreateFormatter>b__36_16(System.IntPtr x, System.Span<byte> dest, int written, System.Buffers.StandardFormat _);
    // 0x0600033E  slot 65535  RVA 0x04EDEDD0
    internal bool <CreateFormatter>b__36_17(System.UIntPtr x, System.Span<byte> dest, int written, System.Buffers.StandardFormat _);
  }

  // token 0x02000056
  private sealed class <>c__147`1
  {
    // 0x0400013F
    <T> <>9;
    // 0x04000140
    TryFormat<System.Nullable<T>> <>9__147_0;
    // 0x0600033F  slot 65535  no body
    private static void .cctor();
    // 0x06000340  slot 65535  no body
    public void .ctor();
    // 0x06000341  slot 65535  no body
    internal bool <CreateNullableFormatter>b__147_0(System.Nullable<T> x, System.Span<byte> destination, int written, System.Buffers.StandardFormat format);
  }

namespace Cysharp.Text
{
  // token 0x02000052
  public sealed struct Utf8ValueStringBuilder
  {
    // 0x04000120
    int ThreadStaticBufferSize;
    // 0x04000121
    int DefaultBufferSize;
    // 0x04000122
    System.Text.Encoding UTF8NoBom;
    // 0x04000123
    byte newLine1;
    // 0x04000124
    byte newLine2;
    // 0x04000125
    bool crlf;
    // 0x04000126
    byte[] scratchBuffer;
    // 0x04000127
    bool scratchBufferUsed;
    // 0x04000128
    byte[] buffer;
    // 0x04000129
    int index;
    // 0x0400012A
    bool disposeImmediately;
    // 0x0600029D  slot 65535  no body
    public void AppendJoin(char separator, T[] values);
    // 0x0600029E  slot 65535  no body
    public void AppendJoin(char separator, System.Collections.Generic.List<T> values);
    // 0x0600029F  slot 65535  no body
    public void AppendJoin(char separator, System.ReadOnlySpan<T> values);
    // 0x060002A0  slot 65535  no body
    public void AppendJoin(char separator, System.Collections.Generic.IEnumerable<T> values);
    // 0x060002A1  slot 65535  no body
    public void AppendJoin(char separator, System.Collections.Generic.ICollection<T> values);
    // 0x060002A2  slot 65535  no body
    public void AppendJoin(char separator, System.Collections.Generic.IList<T> values);
    // 0x060002A3  slot 65535  no body
    public void AppendJoin(char separator, System.Collections.Generic.IReadOnlyList<T> values);
    // 0x060002A4  slot 65535  no body
    public void AppendJoin(char separator, System.Collections.Generic.IReadOnlyCollection<T> values);
    // 0x060002A5  slot 65535  no body
    public void AppendJoin(string separator, T[] values);
    // 0x060002A6  slot 65535  no body
    public void AppendJoin(string separator, System.Collections.Generic.List<T> values);
    // 0x060002A7  slot 65535  no body
    public void AppendJoin(string separator, System.ReadOnlySpan<T> values);
    // 0x060002A8  slot 65535  no body
    public void AppendJoin(string separator, System.Collections.Generic.IEnumerable<T> values);
    // 0x060002A9  slot 65535  no body
    public void AppendJoin(string separator, System.Collections.Generic.ICollection<T> values);
    // 0x060002AA  slot 65535  no body
    public void AppendJoin(string separator, System.Collections.Generic.IList<T> values);
    // 0x060002AB  slot 65535  no body
    public void AppendJoin(string separator, System.Collections.Generic.IReadOnlyList<T> values);
    // 0x060002AC  slot 65535  no body
    public void AppendJoin(string separator, System.Collections.Generic.IReadOnlyCollection<T> values);
    // 0x060002AD  slot 65535  no body
    internal void AppendJoinInternal(System.ReadOnlySpan<char> separator, System.Collections.Generic.IList<T> values);
    // 0x060002AE  slot 65535  no body
    internal void AppendJoinInternal(System.ReadOnlySpan<char> separator, System.Collections.Generic.IReadOnlyList<T> values);
    // 0x060002AF  slot 65535  no body
    internal void AppendJoinInternal(System.ReadOnlySpan<char> separator, System.ReadOnlySpan<T> values);
    // 0x060002B0  slot 65535  no body
    internal void AppendJoinInternal(System.ReadOnlySpan<char> separator, System.Collections.Generic.IEnumerable<T> values);
    // 0x060002B1  slot 65535  no body
    public void AppendFormat(string format, T1 arg1);
    // 0x060002B2  slot 65535  no body
    public void AppendFormat(string format, T1 arg1, T2 arg2);
    // 0x060002B3  slot 65535  no body
    public void AppendFormat(string format, T1 arg1, T2 arg2, T3 arg3);
    // 0x060002B4  slot 65535  no body
    public void AppendFormat(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4);
    // 0x060002B5  slot 65535  no body
    public void AppendFormat(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5);
    // 0x060002B6  slot 65535  no body
    public void AppendFormat(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6);
    // 0x060002B7  slot 65535  no body
    public void AppendFormat(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7);
    // 0x060002B8  slot 65535  no body
    public void AppendFormat(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8);
    // 0x060002B9  slot 65535  no body
    public void AppendFormat(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9);
    // 0x060002BA  slot 65535  no body
    public void AppendFormat(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10);
    // 0x060002BB  slot 65535  no body
    public void AppendFormat(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11);
    // 0x060002BC  slot 65535  no body
    public void AppendFormat(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12);
    // 0x060002BD  slot 65535  no body
    public void AppendFormat(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13);
    // 0x060002BE  slot 65535  no body
    public void AppendFormat(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14);
    // 0x060002BF  slot 65535  no body
    public void AppendFormat(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14, T15 arg15);
    // 0x060002C0  slot 65535  no body
    public void AppendFormat(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14, T15 arg15, T16 arg16);
    // 0x060002C1  slot 65535  RVA 0x03A036CC
    private static object CreateFormatter(System.Type type);
    // 0x060002C2  slot 65535  RVA 0x03A052C8
    public void Append(byte value);
    // 0x060002C3  slot 65535  RVA 0x03A05734
    public void Append(byte value, System.Buffers.StandardFormat format);
    // 0x060002C4  slot 65535  RVA 0x03A05918
    public void AppendLine(byte value);
    // 0x060002C5  slot 65535  RVA 0x03A05C5C
    public void AppendLine(byte value, System.Buffers.StandardFormat format);
    // 0x060002C6  slot 65535  RVA 0x03A05FA8
    public void Append(System.DateTime value);
    // 0x060002C7  slot 65535  RVA 0x03A06184
    public void Append(System.DateTime value, System.Buffers.StandardFormat format);
    // 0x060002C8  slot 65535  RVA 0x03A06368
    public void AppendLine(System.DateTime value);
    // 0x060002C9  slot 65535  RVA 0x03A066AC
    public void AppendLine(System.DateTime value, System.Buffers.StandardFormat format);
    // 0x060002CA  slot 65535  RVA 0x03A069F8
    public void Append(System.DateTimeOffset value);
    // 0x060002CB  slot 65535  RVA 0x03A06BE0
    public void Append(System.DateTimeOffset value, System.Buffers.StandardFormat format);
    // 0x060002CC  slot 65535  RVA 0x03A06DD8
    public void AppendLine(System.DateTimeOffset value);
    // 0x060002CD  slot 65535  RVA 0x03A07128
    public void AppendLine(System.DateTimeOffset value, System.Buffers.StandardFormat format);
    // 0x060002CE  slot 65535  RVA 0x03A07488
    public void Append(System.Decimal value);
    // 0x060002CF  slot 65535  RVA 0x03A07670
    public void Append(System.Decimal value, System.Buffers.StandardFormat format);
    // 0x060002D0  slot 65535  RVA 0x03A07868
    public void AppendLine(System.Decimal value);
    // 0x060002D1  slot 65535  RVA 0x03A07BB8
    public void AppendLine(System.Decimal value, System.Buffers.StandardFormat format);
    // 0x060002D2  slot 65535  RVA 0x03A07F18
    public void Append(double value);
    // 0x060002D3  slot 65535  RVA 0x03A080F4
    public void Append(double value, System.Buffers.StandardFormat format);
    // 0x060002D4  slot 65535  RVA 0x03A082E0
    public void AppendLine(double value);
    // 0x060002D5  slot 65535  RVA 0x03A08624
    public void AppendLine(double value, System.Buffers.StandardFormat format);
    // 0x060002D6  slot 65535  RVA 0x03A08978
    public void Append(short value);
    // 0x060002D7  slot 65535  RVA 0x03A08B54
    public void Append(short value, System.Buffers.StandardFormat format);
    // 0x060002D8  slot 65535  RVA 0x03A08D38
    public void AppendLine(short value);
    // 0x060002D9  slot 65535  RVA 0x03A0907C
    public void AppendLine(short value, System.Buffers.StandardFormat format);
    // 0x060002DA  slot 65535  RVA 0x03A093C8
    public void Append(int value);
    // 0x060002DB  slot 65535  RVA 0x03A095A4
    public void Append(int value, System.Buffers.StandardFormat format);
    // 0x060002DC  slot 65535  RVA 0x03A09788
    public void AppendLine(int value);
    // 0x060002DD  slot 65535  RVA 0x03A09ACC
    public void AppendLine(int value, System.Buffers.StandardFormat format);
    // 0x060002DE  slot 65535  RVA 0x03A09E18
    public void Append(long value);
    // 0x060002DF  slot 65535  RVA 0x03A09FF4
    public void Append(long value, System.Buffers.StandardFormat format);
    // 0x060002E0  slot 65535  RVA 0x03A0A1D8
    public void AppendLine(long value);
    // 0x060002E1  slot 65535  RVA 0x03A0A51C
    public void AppendLine(long value, System.Buffers.StandardFormat format);
    // 0x060002E2  slot 65535  RVA 0x03A0A868
    public void Append(sbyte value);
    // 0x060002E3  slot 65535  RVA 0x03A0AA44
    public void Append(sbyte value, System.Buffers.StandardFormat format);
    // 0x060002E4  slot 65535  RVA 0x03A0AC28
    public void AppendLine(sbyte value);
    // 0x060002E5  slot 65535  RVA 0x03A0AF6C
    public void AppendLine(sbyte value, System.Buffers.StandardFormat format);
    // 0x060002E6  slot 65535  RVA 0x03A0B2B8
    public void Append(float value);
    // 0x060002E7  slot 65535  RVA 0x03A0B494
    public void Append(float value, System.Buffers.StandardFormat format);
    // 0x060002E8  slot 65535  RVA 0x03A0B680
    public void AppendLine(float value);
    // 0x060002E9  slot 65535  RVA 0x03A0B9C4
    public void AppendLine(float value, System.Buffers.StandardFormat format);
    // 0x060002EA  slot 65535  RVA 0x03A0BD18
    public void Append(System.TimeSpan value);
    // 0x060002EB  slot 65535  RVA 0x03A0BEF4
    public void Append(System.TimeSpan value, System.Buffers.StandardFormat format);
    // 0x060002EC  slot 65535  RVA 0x03A0C0D8
    public void AppendLine(System.TimeSpan value);
    // 0x060002ED  slot 65535  RVA 0x03A0C41C
    public void AppendLine(System.TimeSpan value, System.Buffers.StandardFormat format);
    // 0x060002EE  slot 65535  RVA 0x03A0C768
    public void Append(ushort value);
    // 0x060002EF  slot 65535  RVA 0x03A0C944
    public void Append(ushort value, System.Buffers.StandardFormat format);
    // 0x060002F0  slot 65535  RVA 0x03A0CB28
    public void AppendLine(ushort value);
    // 0x060002F1  slot 65535  RVA 0x03A0CE6C
    public void AppendLine(ushort value, System.Buffers.StandardFormat format);
    // 0x060002F2  slot 65535  RVA 0x03A0D1B8
    public void Append(uint value);
    // 0x060002F3  slot 65535  RVA 0x03A0D394
    public void Append(uint value, System.Buffers.StandardFormat format);
    // 0x060002F4  slot 65535  RVA 0x03A0D578
    public void AppendLine(uint value);
    // 0x060002F5  slot 65535  RVA 0x03A0D8BC
    public void AppendLine(uint value, System.Buffers.StandardFormat format);
    // 0x060002F6  slot 65535  RVA 0x03A0DC08
    public void Append(ulong value);
    // 0x060002F7  slot 65535  RVA 0x03A0DDE4
    public void Append(ulong value, System.Buffers.StandardFormat format);
    // 0x060002F8  slot 65535  RVA 0x03A0DFC8
    public void AppendLine(ulong value);
    // 0x060002F9  slot 65535  RVA 0x03A0E30C
    public void AppendLine(ulong value, System.Buffers.StandardFormat format);
    // 0x060002FA  slot 65535  RVA 0x03A0E658
    public void Append(System.Guid value);
    // 0x060002FB  slot 65535  RVA 0x03A0E840
    public void Append(System.Guid value, System.Buffers.StandardFormat format);
    // 0x060002FC  slot 65535  RVA 0x03A0EA38
    public void AppendLine(System.Guid value);
    // 0x060002FD  slot 65535  RVA 0x03A0ED88
    public void AppendLine(System.Guid value, System.Buffers.StandardFormat format);
    // 0x060002FE  slot 65535  RVA 0x03A0F0E8
    public void Append(bool value);
    // 0x060002FF  slot 65535  RVA 0x03A0F2C4
    public void Append(bool value, System.Buffers.StandardFormat format);
    // 0x06000300  slot 65535  RVA 0x03A0F4A8
    public void AppendLine(bool value);
    // 0x06000301  slot 65535  RVA 0x03A0F7EC
    public void AppendLine(bool value, System.Buffers.StandardFormat format);
    // 0x06000302  slot 65535  RVA 0x03A0FB38
    private static void .cctor();
    // 0x06000303  slot 65535  RVA 0x03A0FC40
    public int get_Length();
    // 0x06000304  slot 65535  RVA 0x03A0FC48
    public System.ReadOnlySpan<byte> AsSpan();
    // 0x06000305  slot 65535  RVA 0x03A0FD4C
    public System.ReadOnlyMemory<byte> AsMemory();
    // 0x06000306  slot 65535  RVA 0x03A0FDF0
    public System.ArraySegment<byte> AsArraySegment();
    // 0x06000307  slot 65535  RVA 0x03A0FE5C
    public void .ctor(bool disposeImmediately);
    // 0x06000308  slot 4  RVA 0x03A100D8
    public virtual sealed void Dispose();
    // 0x06000309  slot 65535  RVA 0x03A1022C
    public void Clear();
    // 0x0600030A  slot 65535  RVA 0x03A10234
    public void TryGrow(int sizeHint);
    // 0x0600030B  slot 65535  RVA 0x03A054A4
    public void Grow(int sizeHint);
    // 0x0600030C  slot 65535  RVA 0x03A10264
    public void AppendLine();
    // 0x0600030D  slot 65535  RVA 0x03A103F0
    public void Append(char value);
    // 0x0600030E  slot 65535  RVA 0x03A1052C
    public void Append(char value, int repeatCount);
    // 0x0600030F  slot 65535  RVA 0x03A1092C
    public void AppendLine(char value);
    // 0x06000310  slot 65535  RVA 0x03A10BB8
    public void Append(string value);
    // 0x06000311  slot 65535  RVA 0x03A10CCC
    public void AppendLine(string value);
    // 0x06000312  slot 65535  RVA 0x03A10F3C
    public void Append(System.ReadOnlySpan<char> value);
    // 0x06000313  slot 65535  RVA 0x03A110E4
    public void AppendLine(System.ReadOnlySpan<char> value);
    // 0x06000314  slot 65535  no body
    public void Append(T value);
    // 0x06000315  slot 65535  no body
    public void AppendLine(T value);
    // 0x06000316  slot 65535  RVA 0x03A113F0
    public void CopyTo(System.Buffers.IBufferWriter<byte> bufferWriter);
    // 0x06000317  slot 65535  RVA 0x03A11560
    public bool TryCopyTo(System.Span<byte> destination, int bytesWritten);
    // 0x06000318  slot 65535  RVA 0x03A116A0
    public System.Threading.Tasks.Task WriteToAsync(System.IO.Stream stream);
    // 0x06000319  slot 3  RVA 0x03A116CC
    public virtual string ToString();
    // 0x0600031A  slot 8  RVA 0x03A11788
    public virtual sealed System.Memory<byte> GetMemory(int sizeHint);
    // 0x0600031B  slot 6  RVA 0x03A10838
    public virtual sealed System.Span<byte> GetSpan(int sizeHint);
    // 0x0600031C  slot 5  RVA 0x03A1091C
    public virtual sealed void Advance(int count);
    // 0x0600031D  slot 7  RVA 0x03A11844
    private virtual sealed void Cysharp.Text.IResettableBufferWriter<System.Byte>.Reset();
    // 0x0600031E  slot 65535  RVA 0x03A056D8
    private void ThrowArgumentException(string paramName);
    // 0x0600031F  slot 65535  RVA 0x03A1184C
    private void ThrowFormatException();
    // 0x06000320  slot 65535  RVA 0x03A10070
    private static void ThrowNestedException();
    // 0x06000321  slot 65535  no body
    private void AppendFormatInternal(T arg, int width, System.Buffers.StandardFormat format, string argName);
    // 0x06000322  slot 65535  no body
    public static void RegisterTryFormat(TryFormat<T> formatMethod);
    // 0x06000323  slot 65535  no body
    private static TryFormat<System.Nullable<T>> CreateNullableFormatter();
    // 0x06000324  slot 65535  no body
    public static void EnableNullableFormat();
    // 0x17000058
    public T Length { get; set; }
  }
}

namespace Cysharp.Text
{
  // token 0x02000057
  public sealed interface TextMeshProExtensions
  {
    // 0x06000342  slot 65535  RVA 0x039F4A7C
    public static void SetText(TMPro.TMP_Text text, Cysharp.Text.Utf16ValueStringBuilder stringBuilder);
    // 0x06000343  slot 65535  no body
    public static void SetText(TMPro.TMP_Text text, T arg0);
    // 0x06000344  slot 65535  no body
    public static void SetTextFormat(TMPro.TMP_Text text, string format, T0 arg0);
    // 0x06000345  slot 65535  no body
    public static void SetTextFormat(TMPro.TMP_Text text, string format, T0 arg0, T1 arg1);
    // 0x06000346  slot 65535  no body
    public static void SetTextFormat(TMPro.TMP_Text text, string format, T0 arg0, T1 arg1, T2 arg2);
    // 0x06000347  slot 65535  no body
    public static void SetTextFormat(TMPro.TMP_Text text, string format, T0 arg0, T1 arg1, T2 arg2, T3 arg3);
    // 0x06000348  slot 65535  no body
    public static void SetTextFormat(TMPro.TMP_Text text, string format, T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4);
    // 0x06000349  slot 65535  no body
    public static void SetTextFormat(TMPro.TMP_Text text, string format, T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5);
    // 0x0600034A  slot 65535  no body
    public static void SetTextFormat(TMPro.TMP_Text text, string format, T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6);
    // 0x0600034B  slot 65535  no body
    public static void SetTextFormat(TMPro.TMP_Text text, string format, T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7);
    // 0x0600034C  slot 65535  no body
    public static void SetTextFormat(TMPro.TMP_Text text, string format, T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8);
    // 0x0600034D  slot 65535  no body
    public static void SetTextFormat(TMPro.TMP_Text text, string format, T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9);
    // 0x0600034E  slot 65535  no body
    public static void SetTextFormat(TMPro.TMP_Text text, string format, T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10);
    // 0x0600034F  slot 65535  no body
    public static void SetTextFormat(TMPro.TMP_Text text, string format, T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11);
    // 0x06000350  slot 65535  no body
    public static void SetTextFormat(TMPro.TMP_Text text, string format, T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12);
    // 0x06000351  slot 65535  no body
    public static void SetTextFormat(TMPro.TMP_Text text, string format, T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13);
    // 0x06000352  slot 65535  no body
    public static void SetTextFormat(TMPro.TMP_Text text, string format, T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14);
    // 0x06000353  slot 65535  no body
    public static void SetTextFormat(TMPro.TMP_Text text, string format, T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14, T15 arg15);
  }
}

namespace Cysharp.Text
{
  // token 0x02000058
  public sealed interface ZString
  {
    // 0x04000141
    System.Text.Encoding UTF8NoBom;
    // 0x06000354  slot 65535  no body
    public static string Concat(T1 arg1);
    // 0x06000355  slot 65535  no body
    public static string Concat(T1 arg1, T2 arg2);
    // 0x06000356  slot 65535  no body
    public static string Concat(T1 arg1, T2 arg2, T3 arg3);
    // 0x06000357  slot 65535  no body
    public static string Concat(T1 arg1, T2 arg2, T3 arg3, T4 arg4);
    // 0x06000358  slot 65535  no body
    public static string Concat(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5);
    // 0x06000359  slot 65535  no body
    public static string Concat(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6);
    // 0x0600035A  slot 65535  no body
    public static string Concat(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7);
    // 0x0600035B  slot 65535  no body
    public static string Concat(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8);
    // 0x0600035C  slot 65535  no body
    public static string Concat(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9);
    // 0x0600035D  slot 65535  no body
    public static string Concat(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10);
    // 0x0600035E  slot 65535  no body
    public static string Concat(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11);
    // 0x0600035F  slot 65535  no body
    public static string Concat(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12);
    // 0x06000360  slot 65535  no body
    public static string Concat(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13);
    // 0x06000361  slot 65535  no body
    public static string Concat(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14);
    // 0x06000362  slot 65535  no body
    public static string Concat(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14, T15 arg15);
    // 0x06000363  slot 65535  no body
    public static string Concat(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14, T15 arg15, T16 arg16);
    // 0x06000364  slot 65535  no body
    public static string Format(string format, T1 arg1);
    // 0x06000365  slot 65535  no body
    public static string Format(string format, T1 arg1, T2 arg2);
    // 0x06000366  slot 65535  no body
    public static string Format(string format, T1 arg1, T2 arg2, T3 arg3);
    // 0x06000367  slot 65535  no body
    public static string Format(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4);
    // 0x06000368  slot 65535  no body
    public static string Format(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5);
    // 0x06000369  slot 65535  no body
    public static string Format(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6);
    // 0x0600036A  slot 65535  no body
    public static string Format(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7);
    // 0x0600036B  slot 65535  no body
    public static string Format(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8);
    // 0x0600036C  slot 65535  no body
    public static string Format(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9);
    // 0x0600036D  slot 65535  no body
    public static string Format(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10);
    // 0x0600036E  slot 65535  no body
    public static string Format(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11);
    // 0x0600036F  slot 65535  no body
    public static string Format(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12);
    // 0x06000370  slot 65535  no body
    public static string Format(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13);
    // 0x06000371  slot 65535  no body
    public static string Format(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14);
    // 0x06000372  slot 65535  no body
    public static string Format(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14, T15 arg15);
    // 0x06000373  slot 65535  no body
    public static string Format(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14, T15 arg15, T16 arg16);
    // 0x06000374  slot 65535  no body
    public static Cysharp.Text.Utf16PreparedFormat<T1> PrepareUtf16(string format);
    // 0x06000375  slot 65535  no body
    public static Cysharp.Text.Utf8PreparedFormat<T1> PrepareUtf8(string format);
    // 0x06000376  slot 65535  no body
    public static Cysharp.Text.Utf16PreparedFormat<T1, T2> PrepareUtf16(string format);
    // 0x06000377  slot 65535  no body
    public static Cysharp.Text.Utf8PreparedFormat<T1, T2> PrepareUtf8(string format);
    // 0x06000378  slot 65535  no body
    public static Cysharp.Text.Utf16PreparedFormat<T1, T2, T3> PrepareUtf16(string format);
    // 0x06000379  slot 65535  no body
    public static Cysharp.Text.Utf8PreparedFormat<T1, T2, T3> PrepareUtf8(string format);
    // 0x0600037A  slot 65535  no body
    public static Cysharp.Text.Utf16PreparedFormat<T1, T2, T3, T4> PrepareUtf16(string format);
    // 0x0600037B  slot 65535  no body
    public static Cysharp.Text.Utf8PreparedFormat<T1, T2, T3, T4> PrepareUtf8(string format);
    // 0x0600037C  slot 65535  no body
    public static Cysharp.Text.Utf16PreparedFormat<T1, T2, T3, T4, T5> PrepareUtf16(string format);
    // 0x0600037D  slot 65535  no body
    public static Cysharp.Text.Utf8PreparedFormat<T1, T2, T3, T4, T5> PrepareUtf8(string format);
    // 0x0600037E  slot 65535  no body
    public static Cysharp.Text.Utf16PreparedFormat<T1, T2, T3, T4, T5, T6> PrepareUtf16(string format);
    // 0x0600037F  slot 65535  no body
    public static Cysharp.Text.Utf8PreparedFormat<T1, T2, T3, T4, T5, T6> PrepareUtf8(string format);
    // 0x06000380  slot 65535  no body
    public static Cysharp.Text.Utf16PreparedFormat<T1, T2, T3, T4, T5, T6, T7> PrepareUtf16(string format);
    // 0x06000381  slot 65535  no body
    public static Cysharp.Text.Utf8PreparedFormat<T1, T2, T3, T4, T5, T6, T7> PrepareUtf8(string format);
    // 0x06000382  slot 65535  no body
    public static Cysharp.Text.Utf16PreparedFormat<T1, T2, T3, T4, T5, T6, T7, T8> PrepareUtf16(string format);
    // 0x06000383  slot 65535  no body
    public static Cysharp.Text.Utf8PreparedFormat<T1, T2, T3, T4, T5, T6, T7, T8> PrepareUtf8(string format);
    // 0x06000384  slot 65535  no body
    public static Cysharp.Text.Utf16PreparedFormat<T1, T2, T3, T4, T5, T6, T7, T8> PrepareUtf16(string format);
    // 0x06000385  slot 65535  no body
    public static Cysharp.Text.Utf8PreparedFormat<T1, T2, T3, T4, T5, T6, T7, T8> PrepareUtf8(string format);
    // 0x06000386  slot 65535  no body
    public static Cysharp.Text.Utf16PreparedFormat<T1, T2, T3, T4, T5, T6, T7, T8> PrepareUtf16(string format);
    // 0x06000387  slot 65535  no body
    public static Cysharp.Text.Utf8PreparedFormat<T1, T2, T3, T4, T5, T6, T7, T8> PrepareUtf8(string format);
    // 0x06000388  slot 65535  no body
    public static Cysharp.Text.Utf16PreparedFormat<T1, T2, T3, T4, T5, T6, T7, T8> PrepareUtf16(string format);
    // 0x06000389  slot 65535  no body
    public static Cysharp.Text.Utf8PreparedFormat<T1, T2, T3, T4, T5, T6, T7, T8> PrepareUtf8(string format);
    // 0x0600038A  slot 65535  no body
    public static Cysharp.Text.Utf16PreparedFormat<T1, T2, T3, T4, T5, T6, T7, T8> PrepareUtf16(string format);
    // 0x0600038B  slot 65535  no body
    public static Cysharp.Text.Utf8PreparedFormat<T1, T2, T3, T4, T5, T6, T7, T8> PrepareUtf8(string format);
    // 0x0600038C  slot 65535  no body
    public static Cysharp.Text.Utf16PreparedFormat<T1, T2, T3, T4, T5, T6, T7, T8> PrepareUtf16(string format);
    // 0x0600038D  slot 65535  no body
    public static Cysharp.Text.Utf8PreparedFormat<T1, T2, T3, T4, T5, T6, T7, T8> PrepareUtf8(string format);
    // 0x0600038E  slot 65535  no body
    public static Cysharp.Text.Utf16PreparedFormat<T1, T2, T3, T4, T5, T6, T7, T8> PrepareUtf16(string format);
    // 0x0600038F  slot 65535  no body
    public static Cysharp.Text.Utf8PreparedFormat<T1, T2, T3, T4, T5, T6, T7, T8> PrepareUtf8(string format);
    // 0x06000390  slot 65535  no body
    public static Cysharp.Text.Utf16PreparedFormat<T1, T2, T3, T4, T5, T6, T7, T8> PrepareUtf16(string format);
    // 0x06000391  slot 65535  no body
    public static Cysharp.Text.Utf8PreparedFormat<T1, T2, T3, T4, T5, T6, T7, T8> PrepareUtf8(string format);
    // 0x06000392  slot 65535  no body
    public static Cysharp.Text.Utf16PreparedFormat<T1, T2, T3, T4, T5, T6, T7, T8> PrepareUtf16(string format);
    // 0x06000393  slot 65535  no body
    public static Cysharp.Text.Utf8PreparedFormat<T1, T2, T3, T4, T5, T6, T7, T8> PrepareUtf8(string format);
    // 0x06000394  slot 65535  no body
    public static void Utf8Format(System.Buffers.IBufferWriter<byte> bufferWriter, string format, T1 arg1);
    // 0x06000395  slot 65535  no body
    public static void Utf8Format(System.Buffers.IBufferWriter<byte> bufferWriter, string format, T1 arg1, T2 arg2);
    // 0x06000396  slot 65535  no body
    public static void Utf8Format(System.Buffers.IBufferWriter<byte> bufferWriter, string format, T1 arg1, T2 arg2, T3 arg3);
    // 0x06000397  slot 65535  no body
    public static void Utf8Format(System.Buffers.IBufferWriter<byte> bufferWriter, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4);
    // 0x06000398  slot 65535  no body
    public static void Utf8Format(System.Buffers.IBufferWriter<byte> bufferWriter, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5);
    // 0x06000399  slot 65535  no body
    public static void Utf8Format(System.Buffers.IBufferWriter<byte> bufferWriter, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6);
    // 0x0600039A  slot 65535  no body
    public static void Utf8Format(System.Buffers.IBufferWriter<byte> bufferWriter, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7);
    // 0x0600039B  slot 65535  no body
    public static void Utf8Format(System.Buffers.IBufferWriter<byte> bufferWriter, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8);
    // 0x0600039C  slot 65535  no body
    public static void Utf8Format(System.Buffers.IBufferWriter<byte> bufferWriter, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9);
    // 0x0600039D  slot 65535  no body
    public static void Utf8Format(System.Buffers.IBufferWriter<byte> bufferWriter, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10);
    // 0x0600039E  slot 65535  no body
    public static void Utf8Format(System.Buffers.IBufferWriter<byte> bufferWriter, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11);
    // 0x0600039F  slot 65535  no body
    public static void Utf8Format(System.Buffers.IBufferWriter<byte> bufferWriter, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12);
    // 0x060003A0  slot 65535  no body
    public static void Utf8Format(System.Buffers.IBufferWriter<byte> bufferWriter, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13);
    // 0x060003A1  slot 65535  no body
    public static void Utf8Format(System.Buffers.IBufferWriter<byte> bufferWriter, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14);
    // 0x060003A2  slot 65535  no body
    public static void Utf8Format(System.Buffers.IBufferWriter<byte> bufferWriter, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14, T15 arg15);
    // 0x060003A3  slot 65535  no body
    public static void Utf8Format(System.Buffers.IBufferWriter<byte> bufferWriter, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14, T15 arg15, T16 arg16);
    // 0x060003A4  slot 65535  no body
    internal static void AppendChars(TBufferWriter sb, System.ReadOnlySpan<char> chars);
    // 0x060003A5  slot 65535  RVA 0x04F381D0
    public static Cysharp.Text.Utf16ValueStringBuilder CreateStringBuilder();
    // 0x060003A6  slot 65535  RVA 0x04F382D8
    public static Cysharp.Text.Utf8ValueStringBuilder CreateUtf8StringBuilder();
    // 0x060003A7  slot 65535  RVA 0x04F383E0
    public static Cysharp.Text.Utf16ValueStringBuilder CreateStringBuilder(bool notNested);
    // 0x060003A8  slot 65535  RVA 0x04F385E8
    public static Cysharp.Text.Utf8ValueStringBuilder CreateUtf8StringBuilder(bool notNested);
    // 0x060003A9  slot 65535  no body
    public static string Join(char separator, T[] values);
    // 0x060003AA  slot 65535  no body
    public static string Join(char separator, System.Collections.Generic.List<T> values);
    // 0x060003AB  slot 65535  no body
    public static string Join(char separator, System.ReadOnlySpan<T> values);
    // 0x060003AC  slot 65535  no body
    public static string Join(char separator, System.Collections.Generic.IEnumerable<T> values);
    // 0x060003AD  slot 65535  no body
    public static string Join(char separator, System.Collections.Generic.ICollection<T> values);
    // 0x060003AE  slot 65535  no body
    public static string Join(char separator, System.Collections.Generic.IList<T> values);
    // 0x060003AF  slot 65535  no body
    public static string Join(char separator, System.Collections.Generic.IReadOnlyList<T> values);
    // 0x060003B0  slot 65535  no body
    public static string Join(char separator, System.Collections.Generic.IReadOnlyCollection<T> values);
    // 0x060003B1  slot 65535  no body
    public static string Join(string separator, T[] values);
    // 0x060003B2  slot 65535  no body
    public static string Join(string separator, System.Collections.Generic.List<T> values);
    // 0x060003B3  slot 65535  no body
    public static string Join(string separator, System.ReadOnlySpan<T> values);
    // 0x060003B4  slot 65535  no body
    public static string Join(string separator, System.Collections.Generic.ICollection<T> values);
    // 0x060003B5  slot 65535  no body
    public static string Join(string separator, System.Collections.Generic.IList<T> values);
    // 0x060003B6  slot 65535  no body
    public static string Join(string separator, System.Collections.Generic.IReadOnlyList<T> values);
    // 0x060003B7  slot 65535  no body
    public static string Join(string separator, System.Collections.Generic.IReadOnlyCollection<T> values);
    // 0x060003B8  slot 65535  no body
    public static string Join(string separator, System.Collections.Generic.IEnumerable<T> values);
    // 0x060003B9  slot 65535  no body
    public static string Concat(T[] values);
    // 0x060003BA  slot 65535  no body
    public static string Concat(System.Collections.Generic.List<T> values);
    // 0x060003BB  slot 65535  no body
    public static string Concat(System.ReadOnlySpan<T> values);
    // 0x060003BC  slot 65535  no body
    public static string Concat(System.Collections.Generic.ICollection<T> values);
    // 0x060003BD  slot 65535  no body
    public static string Concat(System.Collections.Generic.IList<T> values);
    // 0x060003BE  slot 65535  no body
    public static string Concat(System.Collections.Generic.IReadOnlyList<T> values);
    // 0x060003BF  slot 65535  no body
    public static string Concat(System.Collections.Generic.IReadOnlyCollection<T> values);
    // 0x060003C0  slot 65535  no body
    public static string Concat(System.Collections.Generic.IEnumerable<T> values);
    // 0x060003C1  slot 65535  no body
    private static string JoinInternal(System.ReadOnlySpan<char> separator, System.Collections.Generic.IList<T> values);
    // 0x060003C2  slot 65535  no body
    private static string JoinInternal(System.ReadOnlySpan<char> separator, System.Collections.Generic.IReadOnlyList<T> values);
    // 0x060003C3  slot 65535  no body
    private static string JoinInternal(System.ReadOnlySpan<char> separator, System.ReadOnlySpan<T> values);
    // 0x060003C4  slot 65535  no body
    private static string JoinInternal(System.ReadOnlySpan<char> separator, System.Collections.Generic.IEnumerable<T> values);
    // 0x060003C5  slot 65535  RVA 0x04F387F0
    private static void .cctor();
  }
}

namespace Cysharp.Text
{
  // token 0x02000059
  public sealed class ZStringWriter : System.IO.TextWriter
  {
    // 0x04000142
    Cysharp.Text.Utf16ValueStringBuilder sb;
    // 0x04000143
    bool isOpen;
    // 0x04000144
    System.Text.UnicodeEncoding encoding;
    // 0x060003C6  slot 65535  RVA 0x04ED93A0
    public void .ctor();
    // 0x060003C7  slot 65535  RVA 0x04ED940C
    public void .ctor(System.IFormatProvider formatProvider);
    // 0x060003C8  slot 8  RVA 0x04ED94C4
    public virtual void Close();
    // 0x060003C9  slot 9  RVA 0x04ED94D4
    protected virtual void Dispose(bool disposing);
    // 0x060003CA  slot 11  RVA 0x04ED9644
    public virtual System.Text.Encoding get_Encoding();
    // 0x060003CB  slot 13  RVA 0x04ED96B4
    public virtual void Write(char value);
    // 0x060003CC  slot 15  RVA 0x04ED97A8
    public virtual void Write(char[] buffer, int index, int count);
    // 0x060003CD  slot 19  RVA 0x04ED9A8C
    public virtual void Write(string value);
    // 0x060003CE  slot 27  RVA 0x04ED9B14
    public virtual System.Threading.Tasks.Task WriteAsync(char value);
    // 0x060003CF  slot 28  RVA 0x04ED9B98
    public virtual System.Threading.Tasks.Task WriteAsync(string value);
    // 0x060003D0  slot 29  RVA 0x04ED9C1C
    public virtual System.Threading.Tasks.Task WriteAsync(char[] buffer, int index, int count);
    // 0x060003D1  slot 30  RVA 0x04ED9CB8
    public virtual System.Threading.Tasks.Task WriteLineAsync(char value);
    // 0x060003D2  slot 31  RVA 0x04ED9D3C
    public virtual System.Threading.Tasks.Task WriteLineAsync(string value);
    // 0x060003D3  slot 32  RVA 0x04ED9DC0
    public virtual System.Threading.Tasks.Task WriteLineAsync(char[] buffer, int index, int count);
    // 0x060003D4  slot 16  RVA 0x04ED9E5C
    public virtual void Write(bool value);
    // 0x060003D5  slot 18  RVA 0x04ED9EC0
    public virtual void Write(System.Decimal value);
    // 0x060003D6  slot 33  RVA 0x04EDA068
    public virtual System.Threading.Tasks.Task FlushAsync();
    // 0x060003D7  slot 3  RVA 0x04EDA0C4
    public virtual string ToString();
    // 0x060003D8  slot 65535  RVA 0x04ED9748
    private void AssertNotDisposed();
    // 0x17000059
    public T Encoding { get; set; }
  }
}

  // token 0x0200005B
  private sealed struct __StaticArrayInitTypeSize=32
  {
  }

  // token 0x0200005C
  private sealed struct __StaticArrayInitTypeSize=40
  {
  }

  // token 0x0200005D
  private sealed struct __StaticArrayInitTypeSize=44
  {
  }

  // token 0x0200005E
  private sealed struct __StaticArrayInitTypeSize=103
  {
  }

  // token 0x0200005F
  private sealed struct __StaticArrayInitTypeSize=174
  {
  }

  // token 0x02000060
  private sealed struct __StaticArrayInitTypeSize=184
  {
  }

  // token 0x02000061
  private sealed struct __StaticArrayInitTypeSize=696
  {
  }

  // token 0x02000062
  private sealed struct __StaticArrayInitTypeSize=932
  {
  }

  // token 0x0200005A
  internal sealed class <PrivateImplementationDetails>
  {
    // 0x04000145
    __StaticArrayInitTypeSize=696 02BF302F66F50150BCF5E322DA879E92E417084D14FBE4F5345DDCB68F863E51;
    // 0x04000146
    __StaticArrayInitTypeSize=103 3119C902A2D30870A3FC3661C8D3CC542815988CC258DFA0A4B9396E04855905;
    // 0x04000147
    __StaticArrayInitTypeSize=32 3BF63951626584EB1653F9B8DBB590A5EE1EAE1135A904B9317C3773896DF076;
    // 0x04000148
    __StaticArrayInitTypeSize=32 4BCD43D478B9229AB7A13406353712C7944B60348C36B4D0E6B789D10F697652;
    // 0x04000149
    __StaticArrayInitTypeSize=174 538F052AB907338D0E8980BC5D8AD76919B39F0248ACDFAFAAA0CC76E39948F7;
    // 0x0400014A
    __StaticArrayInitTypeSize=184 54163634AEBD5768E4BE0AF562CC018EB2E45008D13F13F14366BE52C290193D;
    // 0x0400014B
    __StaticArrayInitTypeSize=32 872CF31969B30D16D8B7FD68ABCEBFD7F8F3336BA347CD8712D80E58CB1EB667;
    // 0x0400014C
    __StaticArrayInitTypeSize=40 A516EECB41051151F0183A8B0B6F6693C43F7D9E1815F85CAAAB18E00A5269A2;
    // 0x0400014D
    __StaticArrayInitTypeSize=932 B20F66C1E87747FEB8C0CC42BB95D0598777BC0237D75E567AE09EDFADDB0A60;
    // 0x0400014E
    __StaticArrayInitTypeSize=174 B2DCA9FD613841289369C721661A31B454A090D2146EFE106203F7821567907D;
    // 0x0400014F
    __StaticArrayInitTypeSize=32 C69994AC61B52FBCEA582D6CCCD595C12E00BDB18F0C6F593FB6B393CAEDB08C;
    // 0x04000150
    __StaticArrayInitTypeSize=44 CB81BB1A460E5CE9CF6277B9FEB0A3B860AF6F30ABA098EDB651F338C83A9278;
  }