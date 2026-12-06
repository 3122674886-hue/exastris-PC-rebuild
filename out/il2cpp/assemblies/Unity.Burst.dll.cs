// Unity.Burst.dll (31 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace Unity.Burst
{
  // token 0x02000002
  public sealed enum FloatMode
  {
    // 0x04000001
    int value__;
    // 0x04000002
    Unity.Burst.FloatMode Default;
    // 0x04000003
    Unity.Burst.FloatMode Strict;
    // 0x04000004
    Unity.Burst.FloatMode Deterministic;
    // 0x04000005
    Unity.Burst.FloatMode Fast;
  }
}

namespace Unity.Burst
{
  // token 0x02000003
  public sealed enum FloatPrecision
  {
    // 0x04000006
    int value__;
    // 0x04000007
    Unity.Burst.FloatPrecision Standard;
    // 0x04000008
    Unity.Burst.FloatPrecision High;
    // 0x04000009
    Unity.Burst.FloatPrecision Medium;
    // 0x0400000A
    Unity.Burst.FloatPrecision Low;
  }
}

namespace Unity.Burst
{
  // token 0x02000004
  public class BurstCompileAttribute : System.Attribute
  {
    // 0x0400000B
    Unity.Burst.FloatMode <FloatMode>k__BackingField;
    // 0x0400000C
    Unity.Burst.FloatPrecision <FloatPrecision>k__BackingField;
    // 0x0400000D
    System.Nullable<bool> _compileSynchronously;
    // 0x0400000E
    string[] <Options>k__BackingField;
    // 0x06000001  slot 65535  RVA 0x04F0F750
    public void set_FloatMode(Unity.Burst.FloatMode value);
    // 0x06000002  slot 65535  RVA 0x04F0F758
    public void set_FloatPrecision(Unity.Burst.FloatPrecision value);
    // 0x06000003  slot 65535  RVA 0x04F0F760
    public void set_CompileSynchronously(bool value);
    // 0x06000004  slot 65535  RVA 0x04F0F7CC
    internal string[] get_Options();
    // 0x06000005  slot 65535  RVA 0x04F0F7D4
    internal void set_Options(string[] value);
    // 0x06000006  slot 65535  RVA 0x04F0F7DC
    public void .ctor();
    // 0x06000007  slot 65535  RVA 0x04F0F7E4
    public void .ctor(Unity.Burst.FloatPrecision floatPrecision, Unity.Burst.FloatMode floatMode);
    // 0x17000001
    public void FloatMode { get; set; }
    // 0x17000002
    public void FloatPrecision { get; set; }
    // 0x17000003
    public void CompileSynchronously { get; set; }
    // 0x17000004
    public T Options { get; set; }
  }
}

  // token 0x02000006
  internal class StaticTypeReinitAttribute : System.Attribute
  {
    // 0x04000013
    System.Type reinitType;
    // 0x06000010  slot 65535  RVA 0x04F111A0
    public void .ctor(System.Type toReinit);
  }

  // token 0x02000008
  private sealed class IsBurstEnabledDelegate : System.MulticastDelegate
  {
    // 0x06000015  slot 65535  RVA 0x04F11138
    public void .ctor(object object, System.IntPtr method);
    // 0x06000016  slot 13  RVA 0x04F115E4
    public virtual bool Invoke();
    // 0x06000017  slot 14  RVA 0x04F117FC
    public virtual System.IAsyncResult BeginInvoke(System.AsyncCallback callback, object object);
    // 0x06000018  slot 15  RVA 0x04F11828
    public virtual bool EndInvoke(System.IAsyncResult result);
  }

  // token 0x02000007
  internal sealed interface BurstCompilerHelper
  {
    // 0x04000014
    IsBurstEnabledDelegate IsBurstEnabledImpl;
    // 0x04000015
    bool IsBurstGenerated;
    // 0x06000011  slot 65535  RVA 0x04F10FBC
    private static bool IsBurstEnabled();
    // 0x06000012  slot 65535  RVA 0x04F11018
    private static void DiscardedMethod(bool value);
    // 0x06000013  slot 65535  RVA 0x04F11020
    private static bool IsCompiledByBurst(System.Delegate del);
    // 0x06000014  slot 65535  RVA 0x04F1108C
    private static void .cctor();
  }

  // token 0x02000009
  private class FakeDelegate
  {
    // 0x04000016
    System.Reflection.MethodInfo <Method>k__BackingField;
    // 0x06000019  slot 65535  RVA 0x04F0FB74
    public void .ctor(System.Reflection.MethodInfo method);
    // 0x0600001A  slot 65535  RVA 0x04F11198
    public System.Reflection.MethodInfo get_Method();
    // 0x17000006
    public T Method { get; set; }
  }

  // token 0x0200000A
  private sealed class <>c
  {
    // 0x04000017
    <>c <>9;
    // 0x04000018
    System.Func<System.Attribute, bool> <>9__17_0;
    // 0x0600001B  slot 65535  RVA 0x04F10EE4
    private static void .cctor();
    // 0x0600001C  slot 65535  RVA 0x04F10F44
    public void .ctor();
    // 0x0600001D  slot 65535  RVA 0x04F10F4C
    internal bool <Compile>b__17_0(System.Attribute s);
  }

namespace Unity.Burst
{
  // token 0x02000005
  public sealed interface BurstCompiler
  {
    // 0x0400000F
    bool _IsEnabled;
    // 0x04000010
    Unity.Burst.BurstCompilerOptions Options;
    // 0x04000011
    System.Action OnCompileILPPMethod;
    // 0x04000012
    System.Reflection.MethodInfo DummyMethodInfo;
    // 0x06000008  slot 65535  RVA 0x04F0F81C
    public static bool get_IsEnabled();
    // 0x06000009  slot 65535  RVA 0x04F0F8CC
    public static System.IntPtr CompileILPPMethod(System.RuntimeMethodHandle burstMethodHandle, System.RuntimeMethodHandle managedMethodHandle, System.RuntimeTypeHandle delegateTypeHandle);
    // 0x0600000A  slot 65535  RVA 0x04F10040
    public static void* GetILPPMethodFunctionPointer(System.IntPtr ilppMethod);
    // 0x0600000B  slot 65535  no body
    public static Unity.Burst.FunctionPointer<T> CompileFunctionPointer(T delegateMethod);
    // 0x0600000C  slot 65535  RVA 0x04F100DC
    private static void* Compile(object delegateObj, bool isFunctionPointer);
    // 0x0600000D  slot 65535  RVA 0x04F0FBA0
    private static void* Compile(object delegateObj, System.Reflection.MethodInfo methodInfo, bool isFunctionPointer, object managedFallbackDelegateObj);
    // 0x0600000E  slot 65535  RVA 0x04F102E0
    private static void DummyMethod();
    // 0x0600000F  slot 65535  RVA 0x04F102E4
    private static void .cctor();
    // 0x17000005
    public T IsEnabled { get; set; }
  }
}

namespace Unity.Burst
{
  // token 0x0200000B
  public sealed class BurstCompilerOptions
  {
    // 0x04000019
    bool ForceDisableBurstCompilation;
    // 0x0400001A
    bool ForceBurstCompilationSynchronously;
    // 0x0400001B
    bool IsSecondaryUnityProcess;
    // 0x0400001C
    bool _enableBurstCompilation;
    // 0x0400001D
    bool _enableBurstSafetyChecks;
    // 0x0400001E
    bool <IsGlobal>k__BackingField;
    // 0x0400001F
    System.Action <OptionsChanged>k__BackingField;
    // 0x0600001E  slot 65535  RVA 0x04F103E0
    internal void .ctor(bool isGlobal);
    // 0x0600001F  slot 65535  RVA 0x04F105A4
    private bool get_IsGlobal();
    // 0x06000020  slot 65535  RVA 0x04F105AC
    public bool get_EnableBurstCompilation();
    // 0x06000021  slot 65535  RVA 0x04F10444
    public void set_EnableBurstCompilation(bool value);
    // 0x06000022  slot 65535  RVA 0x04F10574
    public void set_EnableBurstSafetyChecks(bool value);
    // 0x06000023  slot 65535  RVA 0x04F105D0
    internal System.Action get_OptionsChanged();
    // 0x06000024  slot 65535  RVA 0x04F105D8
    private static bool TryGetAttribute(System.Reflection.MemberInfo member, Unity.Burst.BurstCompileAttribute attribute, bool isForEagerCompilation);
    // 0x06000025  slot 65535  RVA 0x04F106BC
    private static Unity.Burst.BurstCompileAttribute GetBurstCompileAttribute(System.Reflection.MemberInfo memberInfo);
    // 0x06000026  slot 65535  RVA 0x04F10208
    internal static bool HasBurstCompileAttribute(System.Reflection.MemberInfo member);
    // 0x06000027  slot 65535  RVA 0x04F105B8
    private void OnOptionsChanged();
    // 0x06000028  slot 65535  RVA 0x04F105CC
    private void MaybeTriggerRecompilation();
    // 0x06000029  slot 65535  RVA 0x04F105B4
    private void MaybePreventChangingOption();
    // 0x0600002A  slot 65535  RVA 0x04F10BE4
    private static void .cctor();
    // 0x0600002B  slot 65535  RVA 0x04F10D04
    private static bool CheckIsSecondaryUnityProcess();
    // 0x17000007
    public T IsGlobal { get; set; }
    // 0x17000008
    public T EnableBurstCompilation { get; set; }
    // 0x17000009
    public void EnableBurstSafetyChecks { get; set; }
    // 0x1700000A
    public T OptionsChanged { get; set; }
  }
}

  // token 0x0200000D
  private sealed struct HashCode64`1
  {
    // 0x04000020
    long Value;
    // 0x0600002F  slot 65535  no body
    private static void .cctor();
  }

  // token 0x0200000E
  internal class PreserveAttribute : System.Attribute
  {
    // 0x06000030  slot 65535  RVA 0x04F111CC
    public void .ctor();
  }

namespace Unity.Burst
{
  // token 0x0200000C
  public sealed interface BurstRuntime
  {
    // 0x0600002C  slot 65535  no body
    public static long GetHashCode64();
    // 0x0600002D  slot 65535  RVA 0x04F10D0C
    internal static long HashStringWithFNV1A64(string text);
    // 0x0600002E  slot 65535  RVA 0x04F10D9C
    internal static void Log(byte* message, int logType, byte* fileName, int lineNumber);
  }
}

namespace Unity.Burst
{
  // token 0x0200000F
  public sealed struct FunctionPointer`1
  {
    // 0x04000021
    System.IntPtr _ptr;
    // 0x06000031  slot 65535  no body
    public void .ctor(System.IntPtr ptr);
    // 0x06000032  slot 65535  no body
    public T get_Invoke();
    // 0x1700000B
    public T Invoke { get; set; }
  }
}

namespace Unity.Burst
{
  // token 0x02000010
  public sealed struct SharedStatic`1
  {
    // 0x04000022
    void* _buffer;
    // 0x06000033  slot 65535  no body
    private void .ctor(void* buffer);
    // 0x06000034  slot 65535  no body
    public T get_Data();
    // 0x06000035  slot 65535  no body
    public static Unity.Burst.SharedStatic<T> GetOrCreate(uint alignment);
    // 0x1700000C
    public T Data { get; set; }
  }
}

  // token 0x02000012
  internal class PreserveAttribute : System.Attribute
  {
    // 0x06000038  slot 65535  RVA 0x04F111D4
    public void .ctor();
  }

namespace Unity.Burst
{
  // token 0x02000011
  internal sealed interface SharedStatic
  {
    // 0x04000023
    System.Collections.Generic.Dictionary<long, System.Type> HashToType;
    // 0x06000036  slot 65535  RVA 0x04F10DF0
    public static void* GetOrCreateSharedStaticInternal(long getHashCode64, long getSubHashCode64, uint sizeOf, uint alignment);
    // 0x06000037  slot 65535  RVA 0x04F10E44
    private static void .cctor();
  }
}

namespace Unity.Burst.Intrinsics
{
  // token 0x02000013
  public sealed interface Common
  {
    // 0x06000039  slot 65535  RVA 0x04F10DB4
    public static ulong umul128(ulong x, ulong y, ulong high);
  }
}

namespace Unity.Burst.Intrinsics
{
  // token 0x02000014
  internal class V64DebugView
  {
  }
}

namespace Unity.Burst.Intrinsics
{
  // token 0x02000015
  internal class V128DebugView
  {
  }
}

namespace Unity.Burst.Intrinsics
{
  // token 0x02000016
  internal class V256DebugView
  {
  }
}

namespace Unity.Burst.Intrinsics
{
  // token 0x02000017
  public sealed struct v128
  {
    // 0x04000024
    byte Byte0;
    // 0x04000025
    byte Byte1;
    // 0x04000026
    byte Byte2;
    // 0x04000027
    byte Byte3;
    // 0x04000028
    byte Byte4;
    // 0x04000029
    byte Byte5;
    // 0x0400002A
    byte Byte6;
    // 0x0400002B
    byte Byte7;
    // 0x0400002C
    byte Byte8;
    // 0x0400002D
    byte Byte9;
    // 0x0400002E
    byte Byte10;
    // 0x0400002F
    byte Byte11;
    // 0x04000030
    byte Byte12;
    // 0x04000031
    byte Byte13;
    // 0x04000032
    byte Byte14;
    // 0x04000033
    byte Byte15;
    // 0x04000034
    sbyte SByte0;
    // 0x04000035
    sbyte SByte1;
    // 0x04000036
    sbyte SByte2;
    // 0x04000037
    sbyte SByte3;
    // 0x04000038
    sbyte SByte4;
    // 0x04000039
    sbyte SByte5;
    // 0x0400003A
    sbyte SByte6;
    // 0x0400003B
    sbyte SByte7;
    // 0x0400003C
    sbyte SByte8;
    // 0x0400003D
    sbyte SByte9;
    // 0x0400003E
    sbyte SByte10;
    // 0x0400003F
    sbyte SByte11;
    // 0x04000040
    sbyte SByte12;
    // 0x04000041
    sbyte SByte13;
    // 0x04000042
    sbyte SByte14;
    // 0x04000043
    sbyte SByte15;
    // 0x04000044
    ushort UShort0;
    // 0x04000045
    ushort UShort1;
    // 0x04000046
    ushort UShort2;
    // 0x04000047
    ushort UShort3;
    // 0x04000048
    ushort UShort4;
    // 0x04000049
    ushort UShort5;
    // 0x0400004A
    ushort UShort6;
    // 0x0400004B
    ushort UShort7;
    // 0x0400004C
    short SShort0;
    // 0x0400004D
    short SShort1;
    // 0x0400004E
    short SShort2;
    // 0x0400004F
    short SShort3;
    // 0x04000050
    short SShort4;
    // 0x04000051
    short SShort5;
    // 0x04000052
    short SShort6;
    // 0x04000053
    short SShort7;
    // 0x04000054
    uint UInt0;
    // 0x04000055
    uint UInt1;
    // 0x04000056
    uint UInt2;
    // 0x04000057
    uint UInt3;
    // 0x04000058
    int SInt0;
    // 0x04000059
    int SInt1;
    // 0x0400005A
    int SInt2;
    // 0x0400005B
    int SInt3;
    // 0x0400005C
    ulong ULong0;
    // 0x0400005D
    ulong ULong1;
    // 0x0400005E
    long SLong0;
    // 0x0400005F
    long SLong1;
    // 0x04000060
    float Float0;
    // 0x04000061
    float Float1;
    // 0x04000062
    float Float2;
    // 0x04000063
    float Float3;
    // 0x04000064
    double Double0;
    // 0x04000065
    double Double1;
    // 0x04000066
    Unity.Burst.Intrinsics.v64 Lo64;
    // 0x04000067
    Unity.Burst.Intrinsics.v64 Hi64;
  }
}

namespace Unity.Burst.Intrinsics
{
  // token 0x02000018
  public sealed struct v256
  {
    // 0x04000068
    byte Byte0;
    // 0x04000069
    byte Byte1;
    // 0x0400006A
    byte Byte2;
    // 0x0400006B
    byte Byte3;
    // 0x0400006C
    byte Byte4;
    // 0x0400006D
    byte Byte5;
    // 0x0400006E
    byte Byte6;
    // 0x0400006F
    byte Byte7;
    // 0x04000070
    byte Byte8;
    // 0x04000071
    byte Byte9;
    // 0x04000072
    byte Byte10;
    // 0x04000073
    byte Byte11;
    // 0x04000074
    byte Byte12;
    // 0x04000075
    byte Byte13;
    // 0x04000076
    byte Byte14;
    // 0x04000077
    byte Byte15;
    // 0x04000078
    byte Byte16;
    // 0x04000079
    byte Byte17;
    // 0x0400007A
    byte Byte18;
    // 0x0400007B
    byte Byte19;
    // 0x0400007C
    byte Byte20;
    // 0x0400007D
    byte Byte21;
    // 0x0400007E
    byte Byte22;
    // 0x0400007F
    byte Byte23;
    // 0x04000080
    byte Byte24;
    // 0x04000081
    byte Byte25;
    // 0x04000082
    byte Byte26;
    // 0x04000083
    byte Byte27;
    // 0x04000084
    byte Byte28;
    // 0x04000085
    byte Byte29;
    // 0x04000086
    byte Byte30;
    // 0x04000087
    byte Byte31;
    // 0x04000088
    sbyte SByte0;
    // 0x04000089
    sbyte SByte1;
    // 0x0400008A
    sbyte SByte2;
    // 0x0400008B
    sbyte SByte3;
    // 0x0400008C
    sbyte SByte4;
    // 0x0400008D
    sbyte SByte5;
    // 0x0400008E
    sbyte SByte6;
    // 0x0400008F
    sbyte SByte7;
    // 0x04000090
    sbyte SByte8;
    // 0x04000091
    sbyte SByte9;
    // 0x04000092
    sbyte SByte10;
    // 0x04000093
    sbyte SByte11;
    // 0x04000094
    sbyte SByte12;
    // 0x04000095
    sbyte SByte13;
    // 0x04000096
    sbyte SByte14;
    // 0x04000097
    sbyte SByte15;
    // 0x04000098
    sbyte SByte16;
    // 0x04000099
    sbyte SByte17;
    // 0x0400009A
    sbyte SByte18;
    // 0x0400009B
    sbyte SByte19;
    // 0x0400009C
    sbyte SByte20;
    // 0x0400009D
    sbyte SByte21;
    // 0x0400009E
    sbyte SByte22;
    // 0x0400009F
    sbyte SByte23;
    // 0x040000A0
    sbyte SByte24;
    // 0x040000A1
    sbyte SByte25;
    // 0x040000A2
    sbyte SByte26;
    // 0x040000A3
    sbyte SByte27;
    // 0x040000A4
    sbyte SByte28;
    // 0x040000A5
    sbyte SByte29;
    // 0x040000A6
    sbyte SByte30;
    // 0x040000A7
    sbyte SByte31;
    // 0x040000A8
    ushort UShort0;
    // 0x040000A9
    ushort UShort1;
    // 0x040000AA
    ushort UShort2;
    // 0x040000AB
    ushort UShort3;
    // 0x040000AC
    ushort UShort4;
    // 0x040000AD
    ushort UShort5;
    // 0x040000AE
    ushort UShort6;
    // 0x040000AF
    ushort UShort7;
    // 0x040000B0
    ushort UShort8;
    // 0x040000B1
    ushort UShort9;
    // 0x040000B2
    ushort UShort10;
    // 0x040000B3
    ushort UShort11;
    // 0x040000B4
    ushort UShort12;
    // 0x040000B5
    ushort UShort13;
    // 0x040000B6
    ushort UShort14;
    // 0x040000B7
    ushort UShort15;
    // 0x040000B8
    short SShort0;
    // 0x040000B9
    short SShort1;
    // 0x040000BA
    short SShort2;
    // 0x040000BB
    short SShort3;
    // 0x040000BC
    short SShort4;
    // 0x040000BD
    short SShort5;
    // 0x040000BE
    short SShort6;
    // 0x040000BF
    short SShort7;
    // 0x040000C0
    short SShort8;
    // 0x040000C1
    short SShort9;
    // 0x040000C2
    short SShort10;
    // 0x040000C3
    short SShort11;
    // 0x040000C4
    short SShort12;
    // 0x040000C5
    short SShort13;
    // 0x040000C6
    short SShort14;
    // 0x040000C7
    short SShort15;
    // 0x040000C8
    uint UInt0;
    // 0x040000C9
    uint UInt1;
    // 0x040000CA
    uint UInt2;
    // 0x040000CB
    uint UInt3;
    // 0x040000CC
    uint UInt4;
    // 0x040000CD
    uint UInt5;
    // 0x040000CE
    uint UInt6;
    // 0x040000CF
    uint UInt7;
    // 0x040000D0
    int SInt0;
    // 0x040000D1
    int SInt1;
    // 0x040000D2
    int SInt2;
    // 0x040000D3
    int SInt3;
    // 0x040000D4
    int SInt4;
    // 0x040000D5
    int SInt5;
    // 0x040000D6
    int SInt6;
    // 0x040000D7
    int SInt7;
    // 0x040000D8
    ulong ULong0;
    // 0x040000D9
    ulong ULong1;
    // 0x040000DA
    ulong ULong2;
    // 0x040000DB
    ulong ULong3;
    // 0x040000DC
    long SLong0;
    // 0x040000DD
    long SLong1;
    // 0x040000DE
    long SLong2;
    // 0x040000DF
    long SLong3;
    // 0x040000E0
    float Float0;
    // 0x040000E1
    float Float1;
    // 0x040000E2
    float Float2;
    // 0x040000E3
    float Float3;
    // 0x040000E4
    float Float4;
    // 0x040000E5
    float Float5;
    // 0x040000E6
    float Float6;
    // 0x040000E7
    float Float7;
    // 0x040000E8
    double Double0;
    // 0x040000E9
    double Double1;
    // 0x040000EA
    double Double2;
    // 0x040000EB
    double Double3;
    // 0x040000EC
    Unity.Burst.Intrinsics.v128 Lo128;
    // 0x040000ED
    Unity.Burst.Intrinsics.v128 Hi128;
    // 0x0600003A  slot 65535  RVA 0x04F10ECC
    public void .ctor(int v);
    // 0x0600003B  slot 65535  RVA 0x04F10ED8
    public void .ctor(Unity.Burst.Intrinsics.v128 lo, Unity.Burst.Intrinsics.v128 hi);
  }
}

namespace Unity.Burst.Intrinsics
{
  // token 0x02000019
  public sealed struct v64
  {
    // 0x040000EE
    byte Byte0;
    // 0x040000EF
    byte Byte1;
    // 0x040000F0
    byte Byte2;
    // 0x040000F1
    byte Byte3;
    // 0x040000F2
    byte Byte4;
    // 0x040000F3
    byte Byte5;
    // 0x040000F4
    byte Byte6;
    // 0x040000F5
    byte Byte7;
    // 0x040000F6
    sbyte SByte0;
    // 0x040000F7
    sbyte SByte1;
    // 0x040000F8
    sbyte SByte2;
    // 0x040000F9
    sbyte SByte3;
    // 0x040000FA
    sbyte SByte4;
    // 0x040000FB
    sbyte SByte5;
    // 0x040000FC
    sbyte SByte6;
    // 0x040000FD
    sbyte SByte7;
    // 0x040000FE
    ushort UShort0;
    // 0x040000FF
    ushort UShort1;
    // 0x04000100
    ushort UShort2;
    // 0x04000101
    ushort UShort3;
    // 0x04000102
    short SShort0;
    // 0x04000103
    short SShort1;
    // 0x04000104
    short SShort2;
    // 0x04000105
    short SShort3;
    // 0x04000106
    uint UInt0;
    // 0x04000107
    uint UInt1;
    // 0x04000108
    int SInt0;
    // 0x04000109
    int SInt1;
    // 0x0400010A
    ulong ULong0;
    // 0x0400010B
    long SLong0;
    // 0x0400010C
    float Float0;
    // 0x0400010D
    float Float1;
    // 0x0400010E
    double Double0;
  }
}

  // token 0x0200001B
  public sealed interface Avx
  {
    // 0x0600003C  slot 65535  RVA 0x04F111DC
    public static Unity.Burst.Intrinsics.v256 mm256_load_ps(void* ptr);
    // 0x0600003D  slot 65535  RVA 0x04F111E8
    public static void mm256_store_ps(void* ptr, Unity.Burst.Intrinsics.v256 val);
    // 0x0600003E  slot 65535  RVA 0x04F111F4
    public static Unity.Burst.Intrinsics.v256 mm256_loadu_si256(void* ptr);
    // 0x0600003F  slot 65535  RVA 0x04F11200
    public static void mm256_storeu_si256(void* ptr, Unity.Burst.Intrinsics.v256 v);
    // 0x06000040  slot 65535  RVA 0x04F1120C
    public static Unity.Burst.Intrinsics.v256 mm256_set1_epi32(int a);
  }

  // token 0x0200001C
  public sealed interface Avx2
  {
    // 0x06000041  slot 65535  RVA 0x04F11218
    public static bool get_IsAvx2Supported();
    // 0x06000042  slot 65535  RVA 0x04F11220
    public static Unity.Burst.Intrinsics.v256 mm256_xor_si256(Unity.Burst.Intrinsics.v256 a, Unity.Burst.Intrinsics.v256 b);
    // 0x06000043  slot 65535  RVA 0x04F11244
    public static Unity.Burst.Intrinsics.v256 mm256_add_epi64(Unity.Burst.Intrinsics.v256 a, Unity.Burst.Intrinsics.v256 b);
    // 0x06000044  slot 65535  RVA 0x04F11268
    public static Unity.Burst.Intrinsics.v256 mm256_mul_epu32(Unity.Burst.Intrinsics.v256 a, Unity.Burst.Intrinsics.v256 b);
    // 0x06000045  slot 65535  RVA 0x04F112E8
    public static Unity.Burst.Intrinsics.v256 mm256_slli_epi64(Unity.Burst.Intrinsics.v256 a, int imm8);
    // 0x06000046  slot 65535  RVA 0x04F113FC
    public static Unity.Burst.Intrinsics.v256 mm256_srli_epi64(Unity.Burst.Intrinsics.v256 a, int imm8);
    // 0x06000047  slot 65535  RVA 0x04F11520
    public static Unity.Burst.Intrinsics.v256 mm256_shuffle_epi32(Unity.Burst.Intrinsics.v256 a, int imm8);
    // 0x1700000D
    public T IsAvx2Supported { get; set; }
  }

  // token 0x0200001D
  public sealed interface Sse
  {
    // 0x06000048  slot 65535  RVA 0x04F115D0
    public static int SHUFFLE(int d, int c, int b, int a);
  }

  // token 0x0200001E
  public sealed interface Sse2
  {
    // 0x06000049  slot 65535  RVA 0x04F1125C
    public static Unity.Burst.Intrinsics.v128 add_epi64(Unity.Burst.Intrinsics.v128 a, Unity.Burst.Intrinsics.v128 b);
    // 0x0600004A  slot 65535  RVA 0x04F112CC
    public static Unity.Burst.Intrinsics.v128 mul_epu32(Unity.Burst.Intrinsics.v128 a, Unity.Burst.Intrinsics.v128 b);
    // 0x0600004B  slot 65535  RVA 0x04F11344
    public static Unity.Burst.Intrinsics.v128 slli_epi64(Unity.Burst.Intrinsics.v128 a, int imm8);
    // 0x0600004C  slot 65535  RVA 0x04F11458
    public static Unity.Burst.Intrinsics.v128 srli_epi64(Unity.Burst.Intrinsics.v128 a, int imm8);
    // 0x0600004D  slot 65535  RVA 0x04F11238
    public static Unity.Burst.Intrinsics.v128 xor_si128(Unity.Burst.Intrinsics.v128 a, Unity.Burst.Intrinsics.v128 b);
    // 0x0600004E  slot 65535  RVA 0x04F1157C
    public static Unity.Burst.Intrinsics.v128 shuffle_epi32(Unity.Burst.Intrinsics.v128 a, int imm8);
  }

namespace Unity.Burst.Intrinsics
{
  // token 0x0200001A
  public sealed interface X86
  {
  }
}

namespace Unity.Burst.CompilerServices
{
  // token 0x0200001F
  public class AssumeRangeAttribute : System.Attribute
  {
    // 0x0600004F  slot 65535  RVA 0x04F0F748
    public void .ctor(long min, long max);
  }
}