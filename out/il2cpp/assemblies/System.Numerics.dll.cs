// System.Numerics.dll (12 types)


  // token 0x02000001
  internal class <Module>
  {
  }

  // token 0x02000002
  internal sealed interface SR
  {
    // 0x06000001  slot 65535  RVA 0x04ED3D94
    internal static string Format(string resourceFormat, object p1);
  }

  // token 0x02000004
  private sealed enum GetBytesMode
  {
    // 0x04000008
    int value__;
    // 0x04000009
    GetBytesMode AllocateArray;
    // 0x0400000A
    GetBytesMode Count;
    // 0x0400000B
    GetBytesMode Span;
  }

namespace System.Numerics
{
  // token 0x02000003
  public sealed struct BigInteger
  {
    // 0x04000001
    int _sign;
    // 0x04000002
    uint[] _bits;
    // 0x04000003
    System.Numerics.BigInteger s_bnMinInt;
    // 0x04000004
    System.Numerics.BigInteger s_bnOneInt;
    // 0x04000005
    System.Numerics.BigInteger s_bnZeroInt;
    // 0x04000006
    System.Numerics.BigInteger s_bnMinusOneInt;
    // 0x04000007
    byte[] s_success;
    // 0x06000002  slot 65535  RVA 0x04ECF018
    public void .ctor(int value);
    // 0x06000003  slot 65535  RVA 0x04ECF0A8
    public void .ctor(uint value);
    // 0x06000004  slot 65535  RVA 0x04ECF140
    public void .ctor(long value);
    // 0x06000005  slot 65535  RVA 0x04ECF280
    public void .ctor(ulong value);
    // 0x06000006  slot 65535  RVA 0x04ECF35C
    public void .ctor(float value);
    // 0x06000007  slot 65535  RVA 0x04ECF364
    public void .ctor(double value);
    // 0x06000008  slot 65535  RVA 0x04ECF7A4
    public void .ctor(System.Decimal value);
    // 0x06000009  slot 65535  RVA 0x04ECF9AC
    public void .ctor(byte[] value);
    // 0x0600000A  slot 65535  RVA 0x04ECFA84
    public void .ctor(System.ReadOnlySpan<byte> value);
    // 0x0600000B  slot 65535  RVA 0x04ECFF74
    internal void .ctor(int n, uint[] rgu);
    // 0x0600000C  slot 65535  RVA 0x04ECFF80
    internal void .ctor(uint[] value, bool negative);
    // 0x0600000D  slot 65535  RVA 0x04ED0140
    public static System.Numerics.BigInteger get_Zero();
    // 0x0600000E  slot 65535  RVA 0x04ED01A4
    public bool get_IsZero();
    // 0x0600000F  slot 65535  RVA 0x04ED01B4
    public static System.Numerics.BigInteger Parse(string value, System.IFormatProvider provider);
    // 0x06000010  slot 65535  RVA 0x04ED0248
    public static System.Numerics.BigInteger Parse(string value, System.Globalization.NumberStyles style, System.IFormatProvider provider);
    // 0x06000011  slot 2  RVA 0x04ED031C
    public virtual int GetHashCode();
    // 0x06000012  slot 0  RVA 0x04ED0378
    public virtual bool Equals(object obj);
    // 0x06000013  slot 65535  RVA 0x04ED04C8
    public bool Equals(long other);
    // 0x06000014  slot 7  RVA 0x04ED0400
    public virtual sealed bool Equals(System.Numerics.BigInteger other);
    // 0x06000015  slot 65535  RVA 0x04ED05C4
    public int CompareTo(long other);
    // 0x06000016  slot 6  RVA 0x04ED0668
    public virtual sealed int CompareTo(System.Numerics.BigInteger other);
    // 0x06000017  slot 5  RVA 0x04ED07A4
    public virtual sealed int CompareTo(object obj);
    // 0x06000018  slot 65535  RVA 0x04ED0888
    public byte[] ToByteArray();
    // 0x06000019  slot 65535  RVA 0x04ED08BC
    private byte[] TryGetBytes(GetBytesMode mode, System.Span<byte> destination, int bytesWritten);
    // 0x0600001A  slot 3  RVA 0x04ED0D70
    public virtual string ToString();
    // 0x0600001B  slot 65535  RVA 0x04ED1564
    public string ToString(System.IFormatProvider provider);
    // 0x0600001C  slot 4  RVA 0x04ED159C
    public virtual sealed string ToString(string format, System.IFormatProvider provider);
    // 0x0600001D  slot 65535  RVA 0x04ED15E0
    private static System.Numerics.BigInteger Add(uint[] leftBits, int leftSign, uint[] rightBits, int rightSign);
    // 0x0600001E  slot 65535  RVA 0x04ED19A8
    public static System.Numerics.BigInteger op_Subtraction(System.Numerics.BigInteger left, System.Numerics.BigInteger right);
    // 0x0600001F  slot 65535  RVA 0x04ED1A6C
    private static System.Numerics.BigInteger Subtract(uint[] leftBits, int leftSign, uint[] rightBits, int rightSign);
    // 0x06000020  slot 65535  RVA 0x04ED1EB0
    public static System.Numerics.BigInteger op_Implicit(byte value);
    // 0x06000021  slot 65535  RVA 0x04ED1EDC
    public static System.Numerics.BigInteger op_Implicit(sbyte value);
    // 0x06000022  slot 65535  RVA 0x04ED1F08
    public static System.Numerics.BigInteger op_Implicit(short value);
    // 0x06000023  slot 65535  RVA 0x04ED1F34
    public static System.Numerics.BigInteger op_Implicit(ushort value);
    // 0x06000024  slot 65535  RVA 0x04ED1F60
    public static System.Numerics.BigInteger op_Implicit(int value);
    // 0x06000025  slot 65535  RVA 0x04ED1F8C
    public static System.Numerics.BigInteger op_Implicit(uint value);
    // 0x06000026  slot 65535  RVA 0x04ED1768
    public static System.Numerics.BigInteger op_Implicit(long value);
    // 0x06000027  slot 65535  RVA 0x04ECF778
    public static System.Numerics.BigInteger op_Implicit(ulong value);
    // 0x06000028  slot 65535  RVA 0x04ED1FB8
    public static byte op_Explicit(System.Numerics.BigInteger value);
    // 0x06000029  slot 65535  RVA 0x04ED2144
    public static sbyte op_Explicit(System.Numerics.BigInteger value);
    // 0x0600002A  slot 65535  RVA 0x04ED21E0
    public static short op_Explicit(System.Numerics.BigInteger value);
    // 0x0600002B  slot 65535  RVA 0x04ED227C
    public static ushort op_Explicit(System.Numerics.BigInteger value);
    // 0x0600002C  slot 65535  RVA 0x04ED2054
    public static int op_Explicit(System.Numerics.BigInteger value);
    // 0x0600002D  slot 65535  RVA 0x04ED2318
    public static uint op_Explicit(System.Numerics.BigInteger value);
    // 0x0600002E  slot 65535  RVA 0x04ED23D4
    public static long op_Explicit(System.Numerics.BigInteger value);
    // 0x0600002F  slot 65535  RVA 0x04ED249C
    public static ulong op_Explicit(System.Numerics.BigInteger value);
    // 0x06000030  slot 65535  RVA 0x04ED2568
    public static float op_Explicit(System.Numerics.BigInteger value);
    // 0x06000031  slot 65535  RVA 0x04ED25E0
    public static double op_Explicit(System.Numerics.BigInteger value);
    // 0x06000032  slot 65535  RVA 0x04ED281C
    public static System.Decimal op_Explicit(System.Numerics.BigInteger value);
    // 0x06000033  slot 65535  RVA 0x04ED2974
    public static System.Numerics.BigInteger op_UnaryNegation(System.Numerics.BigInteger value);
    // 0x06000034  slot 65535  RVA 0x04ED297C
    public static System.Numerics.BigInteger op_Addition(System.Numerics.BigInteger left, System.Numerics.BigInteger right);
    // 0x06000035  slot 65535  RVA 0x04ED2A40
    public static System.Numerics.BigInteger op_Multiply(System.Numerics.BigInteger left, System.Numerics.BigInteger right);
    // 0x06000036  slot 65535  RVA 0x04ED2EC0
    public static bool op_LessThanOrEqual(System.Numerics.BigInteger left, System.Numerics.BigInteger right);
    // 0x06000037  slot 65535  RVA 0x04ED2EF4
    public static bool op_Inequality(System.Numerics.BigInteger left, System.Numerics.BigInteger right);
    // 0x06000038  slot 65535  RVA 0x04ED2F28
    public static bool op_LessThan(System.Numerics.BigInteger left, long right);
    // 0x06000039  slot 65535  RVA 0x04ED2F54
    public static bool op_LessThanOrEqual(System.Numerics.BigInteger left, long right);
    // 0x0600003A  slot 65535  RVA 0x04ED2F84
    public static bool op_Equality(System.Numerics.BigInteger left, long right);
    // 0x0600003B  slot 65535  RVA 0x04ED2FB0
    public static bool op_Inequality(System.Numerics.BigInteger left, long right);
    // 0x0600003C  slot 65535  RVA 0x04ED2FE0
    public static bool op_LessThan(long left, System.Numerics.BigInteger right);
    // 0x0600003D  slot 65535  RVA 0x04ED3014
    public static bool op_LessThanOrEqual(long left, System.Numerics.BigInteger right);
    // 0x0600003E  slot 65535  RVA 0x04ED0550
    internal static int GetDiffLength(uint[] rgu1, uint[] rgu2, int cu);
    // 0x0600003F  slot 65535  RVA 0x04ED3048
    private static void .cctor();
    // 0x17000001
    public T Zero { get; set; }
    // 0x17000002
    public TProcessor IsZero { get; set; }
  }
}

namespace System.Numerics
{
  // token 0x02000005
  internal sealed interface BigIntegerCalculator
  {
    // 0x0400000C
    int ReducerThreshold;
    // 0x0400000D
    int SquareThreshold;
    // 0x0400000E
    int AllocationThreshold;
    // 0x0400000F
    int MultiplyThreshold;
    // 0x06000040  slot 65535  RVA 0x04ED17A0
    public static uint[] Add(uint[] left, uint right);
    // 0x06000041  slot 65535  RVA 0x04ED189C
    public static uint[] Add(uint[] left, uint[] right);
    // 0x06000042  slot 65535  RVA 0x04ED31D4
    private static void Add(uint* left, int leftLength, uint* right, int rightLength, uint* bits, int bitsLength);
    // 0x06000043  slot 65535  RVA 0x04ED3258
    private static void AddSelf(uint* left, int leftLength, uint* right, int rightLength);
    // 0x06000044  slot 65535  RVA 0x04ED1C3C
    public static uint[] Subtract(uint[] left, uint right);
    // 0x06000045  slot 65535  RVA 0x04ED1DA4
    public static uint[] Subtract(uint[] left, uint[] right);
    // 0x06000046  slot 65535  RVA 0x04ED32C4
    private static void Subtract(uint* left, int leftLength, uint* right, int rightLength, uint* bits, int bitsLength);
    // 0x06000047  slot 65535  RVA 0x04ED1D18
    public static int Compare(uint[] left, uint[] right);
    // 0x06000048  slot 65535  RVA 0x04ED2CF4
    public static uint[] Square(uint[] value);
    // 0x06000049  slot 65535  RVA 0x04ED333C
    private static void Square(uint* value, int valueLength, uint* bits, int bitsLength);
    // 0x0600004A  slot 65535  RVA 0x04ED2BFC
    public static uint[] Multiply(uint[] left, uint right);
    // 0x0600004B  slot 65535  RVA 0x04ED2DC4
    public static uint[] Multiply(uint[] left, uint[] right);
    // 0x0600004C  slot 65535  RVA 0x04ED37B4
    private static void Multiply(uint* left, int leftLength, uint* right, int rightLength, uint* bits, int bitsLength);
    // 0x0600004D  slot 65535  RVA 0x04ED36F4
    private static void SubtractCore(uint* left, int leftLength, uint* right, int rightLength, uint* core, int coreLength);
    // 0x0600004E  slot 65535  RVA 0x04ED3C24
    private static void .cctor();
  }
}

  // token 0x02000007
  private sealed struct BigNumberBuffer
  {
    // 0x04000010
    System.Text.StringBuilder digits;
    // 0x04000011
    int precision;
    // 0x04000012
    int scale;
    // 0x04000013
    bool sign;
    // 0x06000059  slot 65535  RVA 0x04ED3F78
    public static BigNumberBuffer Create();
  }

namespace System.Numerics
{
  // token 0x02000006
  internal sealed interface BigNumber
  {
    // 0x0600004F  slot 65535  RVA 0x04ED3C98
    internal static bool TryValidateParseStyleInteger(System.Globalization.NumberStyles style, System.ArgumentException e);
    // 0x06000050  slot 65535  RVA 0x04ED3E10
    internal static bool TryParseBigInteger(System.ReadOnlySpan<char> value, System.Globalization.NumberStyles style, System.Globalization.NumberFormatInfo info, System.Numerics.BigInteger result);
    // 0x06000051  slot 65535  RVA 0x04ED0280
    internal static System.Numerics.BigInteger ParseBigInteger(string value, System.Globalization.NumberStyles style, System.Globalization.NumberFormatInfo info);
    // 0x06000052  slot 65535  RVA 0x04ED4490
    private static System.ReadOnlySpan<char> AsReadOnlySpan(string s);
    // 0x06000053  slot 65535  RVA 0x04ED4508
    internal static System.Numerics.BigInteger ParseBigInteger(System.ReadOnlySpan<char> value, System.Globalization.NumberStyles style, System.Globalization.NumberFormatInfo info);
    // 0x06000054  slot 65535  RVA 0x04ED40F0
    private static bool HexNumberToBigInteger(BigNumberBuffer number, System.Numerics.BigInteger value);
    // 0x06000055  slot 65535  RVA 0x04ED42A0
    private static bool NumberToBigInteger(BigNumberBuffer number, System.Numerics.BigInteger value);
    // 0x06000056  slot 65535  RVA 0x04ED4660
    internal static char ParseFormatSpecifier(string format, int digits);
    // 0x06000057  slot 65535  RVA 0x04ED480C
    private static string FormatBigIntegerToHexString(System.Numerics.BigInteger value, char format, int digits, System.Globalization.NumberFormatInfo info);
    // 0x06000058  slot 65535  RVA 0x04ED0DA4
    internal static string FormatBigInteger(System.Numerics.BigInteger value, string format, System.Globalization.NumberFormatInfo info);
  }
}

namespace System.Numerics
{
  // token 0x02000008
  internal sealed struct DoubleUlong
  {
    // 0x04000014
    double dbl;
    // 0x04000015
    ulong uu;
  }
}

namespace System.Numerics
{
  // token 0x02000009
  internal sealed interface NumericsHelpers
  {
    // 0x0600005A  slot 65535  RVA 0x04ECF6FC
    public static void GetDoubleParts(double dbl, int sign, int exp, ulong man, bool fFinite);
    // 0x0600005B  slot 65535  RVA 0x04ED2770
    public static double GetDoubleFromParts(int sign, int exp, ulong man);
    // 0x0600005C  slot 65535  RVA 0x04ECFEAC
    public static void DangerousMakeTwosComplement(uint[] d);
    // 0x0600005D  slot 65535  RVA 0x04ED0540
    public static ulong MakeUlong(uint uHi, uint uLo);
    // 0x0600005E  slot 65535  RVA 0x04ED1794
    public static uint Abs(int a);
    // 0x0600005F  slot 65535  RVA 0x04ED5F34
    public static uint CombineHash(uint u1, uint u2);
    // 0x06000060  slot 65535  RVA 0x04ED0370
    public static int CombineHash(int n1, int n2);
    // 0x06000061  slot 65535  RVA 0x04ED26F4
    public static int CbitHighZero(uint u);
    // 0x06000062  slot 65535  RVA 0x04ED5F0C
    public static int CbitHighZero(ulong uu);
  }
}

  // token 0x0200000C
  internal sealed struct NumberBuffer
  {
    // 0x0400001C
    int precision;
    // 0x0400001D
    int scale;
    // 0x0400001E
    bool sign;
    // 0x0400001F
    char* overrideDigits;
    // 0x0600007A  slot 65535  RVA 0x04ED8398
    public char* get_digits();
    // 0x17000003
    public T digits { get; set; }
  }

  // token 0x0200000B
  private class Number
  {
    // 0x04000016
    string[] s_posCurrencyFormats;
    // 0x04000017
    string[] s_negCurrencyFormats;
    // 0x04000018
    string[] s_posPercentFormats;
    // 0x04000019
    string[] s_negPercentFormats;
    // 0x0400001A
    string[] s_negNumberFormats;
    // 0x0400001B
    string s_posNumberFormat;
    // 0x06000065  slot 65535  RVA 0x04ED5F3C
    private static bool IsWhite(char ch);
    // 0x06000066  slot 65535  RVA 0x04ED5F64
    private static char* MatchChars(char* p, string str);
    // 0x06000067  slot 65535  RVA 0x04ED6020
    private static char* MatchChars(char* p, char* str);
    // 0x06000068  slot 65535  RVA 0x04ED606C
    private static bool ParseNumber(char* str, System.Globalization.NumberStyles options, NumberBuffer number, System.Text.StringBuilder sb, System.Globalization.NumberFormatInfo numfmt, bool parseDecimal);
    // 0x06000069  slot 65535  RVA 0x04ED6720
    private static bool TrailingZeros(System.ReadOnlySpan<char> s, int index);
    // 0x0600006A  slot 65535  RVA 0x04ED5CDC
    internal static bool TryStringToNumber(System.ReadOnlySpan<char> str, System.Globalization.NumberStyles options, NumberBuffer number, System.Text.StringBuilder sb, System.Globalization.NumberFormatInfo numfmt, bool parseDecimal);
    // 0x0600006B  slot 65535  RVA 0x04ED67BC
    internal static void Int32ToDecChars(char* buffer, int index, uint value, int digits);
    // 0x0600006C  slot 65535  RVA 0x04ED4CF8
    internal static char ParseFormatSpecifier(string format, int digits);
    // 0x0600006D  slot 65535  RVA 0x04ED4DB0
    internal static string NumberToString(NumberBuffer number, char format, int nMaxDigits, System.Globalization.NumberFormatInfo info, bool isDecimal);
    // 0x0600006E  slot 65535  RVA 0x04ED68F8
    private static void FormatCurrency(System.Text.StringBuilder sb, NumberBuffer number, int nMinDigits, int nMaxDigits, System.Globalization.NumberFormatInfo info);
    // 0x0600006F  slot 65535  RVA 0x04ED75E4
    private static int wcslen(char* s);
    // 0x06000070  slot 65535  RVA 0x04ED6AF0
    private static void FormatFixed(System.Text.StringBuilder sb, NumberBuffer number, int nMinDigits, int nMaxDigits, System.Globalization.NumberFormatInfo info, int[] groupDigits, string sDecimal, string sGroup);
    // 0x06000071  slot 65535  RVA 0x04ED6F0C
    private static void FormatNumber(System.Text.StringBuilder sb, NumberBuffer number, int nMinDigits, int nMaxDigits, System.Globalization.NumberFormatInfo info);
    // 0x06000072  slot 65535  RVA 0x04ED70F0
    private static void FormatScientific(System.Text.StringBuilder sb, NumberBuffer number, int nMinDigits, int nMaxDigits, System.Globalization.NumberFormatInfo info, char expChar);
    // 0x06000073  slot 65535  RVA 0x04ED7604
    private static void FormatExponent(System.Text.StringBuilder sb, System.Globalization.NumberFormatInfo info, int value, char expChar, int minDigits, bool positiveSign);
    // 0x06000074  slot 65535  RVA 0x04ED722C
    private static void FormatGeneral(System.Text.StringBuilder sb, NumberBuffer number, int nMinDigits, int nMaxDigits, System.Globalization.NumberFormatInfo info, char expChar, bool bSuppressScientific);
    // 0x06000075  slot 65535  RVA 0x04ED73EC
    private static void FormatPercent(System.Text.StringBuilder sb, NumberBuffer number, int nMinDigits, int nMaxDigits, System.Globalization.NumberFormatInfo info);
    // 0x06000076  slot 65535  RVA 0x04ED6814
    private static void RoundNumber(NumberBuffer number, int pos);
    // 0x06000077  slot 65535  RVA 0x04ED7770
    private static int FindSection(string format, int section);
    // 0x06000078  slot 65535  RVA 0x04ED52A0
    internal static string NumberToStringFormat(NumberBuffer number, string format, System.Globalization.NumberFormatInfo info);
    // 0x06000079  slot 65535  RVA 0x04ED7834
    private static void .cctor();
  }

namespace System.Globalization
{
  // token 0x0200000A
  internal class FormatProvider
  {
    // 0x06000063  slot 65535  RVA 0x04ED4B30
    internal static string FormatBigInteger(int precision, int scale, bool sign, string format, System.Globalization.NumberFormatInfo numberFormatInfo, char[] digits, int startIndex);
    // 0x06000064  slot 65535  RVA 0x04ED3FD8
    internal static bool TryStringToBigInteger(System.ReadOnlySpan<char> s, System.Globalization.NumberStyles styles, System.Globalization.NumberFormatInfo numberFormatInfo, System.Text.StringBuilder receiver, int precision, int scale, bool sign);
  }
}