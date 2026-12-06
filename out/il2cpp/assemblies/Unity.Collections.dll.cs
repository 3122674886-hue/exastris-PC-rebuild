// Unity.Collections.dll (78 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace Microsoft.CodeAnalysis
{
  // token 0x02000002
  internal sealed class EmbeddedAttribute : System.Attribute
  {
    // 0x06000001  slot 65535  RVA 0x04B196F4
    public void .ctor();
  }
}

namespace System.Runtime.CompilerServices
{
  // token 0x02000003
  internal sealed class IsReadOnlyAttribute : System.Attribute
  {
    // 0x06000002  slot 65535  RVA 0x04B1BE38
    public void .ctor();
  }
}

namespace System.Runtime.CompilerServices
{
  // token 0x02000004
  internal sealed class IsUnmanagedAttribute : System.Attribute
  {
    // 0x06000003  slot 65535  RVA 0x04B1BE40
    public void .ctor();
  }
}

  // token 0x02000006
  public sealed class TryFunction : System.MulticastDelegate
  {
    // 0x0600000D  slot 65535  RVA 0x04B1E9A0
    public void .ctor(object object, System.IntPtr method);
    // 0x0600000E  slot 13  RVA 0x04B19364
    public virtual int Invoke(System.IntPtr allocatorState, Block block);
    // 0x0600000F  slot 14  RVA 0x04B1EA00
    public virtual System.IAsyncResult BeginInvoke(System.IntPtr allocatorState, Block block, System.AsyncCallback callback, object object);
    // 0x06000010  slot 15  RVA 0x04B1EAB8
    public virtual int EndInvoke(Block block, System.IAsyncResult result);
  }

  // token 0x02000007
  public sealed struct SmallAllocatorHandle
  {
    // 0x04000007
    ushort Value;
    // 0x06000011  slot 65535  RVA 0x04B18E94
    public static SmallAllocatorHandle op_Implicit(AllocatorHandle a);
    // 0x06000012  slot 65535  RVA 0x04B19320
    public static AllocatorHandle op_Implicit(SmallAllocatorHandle a);
  }

  // token 0x02000008
  public sealed struct AllocatorHandle
  {
    // 0x04000008
    int Value;
    // 0x06000013  slot 65535  RVA 0x04B1C158
    public static AllocatorHandle op_Implicit(Unity.Collections.Allocator a);
  }

  // token 0x02000009
  public sealed struct BlockHandle
  {
    // 0x04000009
    ushort Value;
  }

  // token 0x0200000A
  public sealed struct Range
  {
    // 0x0400000A
    System.IntPtr Pointer;
    // 0x0400000B
    int Items;
    // 0x0400000C
    SmallAllocatorHandle Allocator;
    // 0x0400000D
    BlockHandle Block;
    // 0x06000014  slot 4  RVA 0x04B1E2A4
    public virtual sealed void Dispose();
  }

  // token 0x0200000B
  public sealed struct Block
  {
    // 0x0400000E
    Range Range;
    // 0x0400000F
    int BytesPerItem;
    // 0x04000010
    int AllocatedItems;
    // 0x04000011
    byte Log2Alignment;
    // 0x04000012
    byte Padding0;
    // 0x04000013
    ushort Padding1;
    // 0x04000014
    uint Padding2;
    // 0x06000015  slot 65535  RVA 0x04B192FC
    public long get_Bytes();
    // 0x06000016  slot 65535  RVA 0x04B19310
    public int get_Alignment();
    // 0x06000017  slot 65535  RVA 0x04B18E9C
    public void set_Alignment(int value);
    // 0x06000018  slot 4  RVA 0x04B1E23C
    public virtual sealed void Dispose();
    // 0x06000019  slot 65535  RVA 0x04B1E240
    public int TryFree();
    // 0x17000001
    public T Bytes { get; set; }
    // 0x17000002
    public T Alignment { get; set; }
  }

  // token 0x0200000D
  public sealed class Try_00000C25$PostfixBurstDelegate : System.MulticastDelegate
  {
    // 0x0600001E  slot 65535  RVA 0x04B20798
    public void .ctor(object arg, System.IntPtr arg);
    // 0x0600001F  slot 13  RVA 0x04B207F8
    public virtual int Invoke(System.IntPtr allocatorState, Block block);
    // 0x06000020  slot 14  RVA 0x04B20A40
    public virtual System.IAsyncResult BeginInvoke(System.IntPtr allocatorState, Block block, System.AsyncCallback arg, object arg);
    // 0x06000021  slot 15  RVA 0x04B20AF8
    public virtual int EndInvoke(System.IAsyncResult arg);
  }

  // token 0x0200000E
  internal sealed interface Try_00000C25$BurstDirectCall
  {
    // 0x04000019
    System.IntPtr Pointer;
    // 0x0400001A
    System.IntPtr DeferredCompilation;
    // 0x06000022  slot 65535  RVA 0x04B20530
    private static void GetFunctionPointerDiscard(System.IntPtr arg);
    // 0x06000023  slot 65535  RVA 0x04B20630
    private static System.IntPtr GetFunctionPointer();
    // 0x06000024  slot 65535  RVA 0x04B20698
    public static void Constructor();
    // 0x06000025  slot 65535  RVA 0x04B18D94
    public static void Initialize();
    // 0x06000026  slot 65535  RVA 0x04B20794
    private static void .cctor();
    // 0x06000027  slot 65535  RVA 0x04B1E834
    public static int Invoke(System.IntPtr allocatorState, Block block);
  }

  // token 0x0200000C
  internal sealed struct StackAllocator
  {
    // 0x04000015
    Block m_storage;
    // 0x04000016
    long m_top;
    // 0x04000017
    long budgetInBytes;
    // 0x04000018
    long allocatedBytes;
    // 0x0600001A  slot 5  RVA 0x04B1E664
    public virtual sealed int Try(Block block);
    // 0x0600001B  slot 65535  RVA 0x04B1E7C4
    public static int Try(System.IntPtr allocatorState, Block block);
    // 0x0600001C  slot 4  RVA 0x04B1E908
    public virtual sealed void Dispose();
    // 0x0600001D  slot 65535  RVA 0x04B1E90C
    public static int Try$BurstManaged(System.IntPtr allocatorState, Block block);
  }

  // token 0x02000010
  public sealed class Try_00000C2F$PostfixBurstDelegate : System.MulticastDelegate
  {
    // 0x0600002D  slot 65535  RVA 0x04B201A4
    public void .ctor(object arg, System.IntPtr arg);
    // 0x0600002E  slot 13  RVA 0x04B20204
    public virtual int Invoke(System.IntPtr allocatorState, Block block);
    // 0x0600002F  slot 14  RVA 0x04B2044C
    public virtual System.IAsyncResult BeginInvoke(System.IntPtr allocatorState, Block block, System.AsyncCallback arg, object arg);
    // 0x06000030  slot 15  RVA 0x04B20504
    public virtual int EndInvoke(System.IAsyncResult arg);
  }

  // token 0x02000011
  internal sealed interface Try_00000C2F$BurstDirectCall
  {
    // 0x04000020
    System.IntPtr Pointer;
    // 0x04000021
    System.IntPtr DeferredCompilation;
    // 0x06000031  slot 65535  RVA 0x04B1FF3C
    private static void GetFunctionPointerDiscard(System.IntPtr arg);
    // 0x06000032  slot 65535  RVA 0x04B2003C
    private static System.IntPtr GetFunctionPointer();
    // 0x06000033  slot 65535  RVA 0x04B200A4
    public static void Constructor();
    // 0x06000034  slot 65535  RVA 0x04B18D98
    public static void Initialize();
    // 0x06000035  slot 65535  RVA 0x04B201A0
    private static void .cctor();
    // 0x06000036  slot 65535  RVA 0x04B1E564
    public static int Invoke(System.IntPtr allocatorState, Block block);
  }

  // token 0x0200000F
  internal sealed struct SlabAllocator
  {
    // 0x0400001B
    Block Storage;
    // 0x0400001C
    int Log2SlabSizeInBytes;
    // 0x0400001D
    Unity.Collections.FixedListInt4096 Occupied;
    // 0x0400001E
    long budgetInBytes;
    // 0x0400001F
    long allocatedBytes;
    // 0x06000028  slot 65535  RVA 0x04B1E2E4
    internal int get_SlabSizeInBytes();
    // 0x06000029  slot 5  RVA 0x04B1E2F4
    public virtual sealed int Try(Block block);
    // 0x0600002A  slot 65535  RVA 0x04B1E4F4
    public static int Try(System.IntPtr allocatorState, Block block);
    // 0x0600002B  slot 4  RVA 0x04B1E638
    public virtual sealed void Dispose();
    // 0x0600002C  slot 65535  RVA 0x04B1E63C
    public static int Try$BurstManaged(System.IntPtr allocatorState, Block block);
    // 0x17000003
    public T SlabSizeInBytes { get; set; }
  }

  // token 0x02000012
  private sealed struct TableEntry
  {
    // 0x04000022
    System.IntPtr function;
    // 0x04000023
    System.IntPtr state;
  }

  // token 0x02000013
  private sealed struct TableEntry16
  {
    // 0x04000024
    TableEntry f0;
    // 0x04000025
    TableEntry f1;
    // 0x04000026
    TableEntry f2;
    // 0x04000027
    TableEntry f3;
    // 0x04000028
    TableEntry f4;
    // 0x04000029
    TableEntry f5;
    // 0x0400002A
    TableEntry f6;
    // 0x0400002B
    TableEntry f7;
    // 0x0400002C
    TableEntry f8;
    // 0x0400002D
    TableEntry f9;
    // 0x0400002E
    TableEntry f10;
    // 0x0400002F
    TableEntry f11;
    // 0x04000030
    TableEntry f12;
    // 0x04000031
    TableEntry f13;
    // 0x04000032
    TableEntry f14;
    // 0x04000033
    TableEntry f15;
  }

  // token 0x02000014
  private sealed struct TableEntry256
  {
    // 0x04000034
    TableEntry16 f0;
    // 0x04000035
    TableEntry16 f1;
    // 0x04000036
    TableEntry16 f2;
    // 0x04000037
    TableEntry16 f3;
    // 0x04000038
    TableEntry16 f4;
    // 0x04000039
    TableEntry16 f5;
    // 0x0400003A
    TableEntry16 f6;
    // 0x0400003B
    TableEntry16 f7;
    // 0x0400003C
    TableEntry16 f8;
    // 0x0400003D
    TableEntry16 f9;
    // 0x0400003E
    TableEntry16 f10;
    // 0x0400003F
    TableEntry16 f11;
    // 0x04000040
    TableEntry16 f12;
    // 0x04000041
    TableEntry16 f13;
    // 0x04000042
    TableEntry16 f14;
    // 0x04000043
    TableEntry16 f15;
  }

  // token 0x02000015
  private sealed struct TableEntry4096
  {
    // 0x04000044
    TableEntry256 f0;
    // 0x04000045
    TableEntry256 f1;
    // 0x04000046
    TableEntry256 f2;
    // 0x04000047
    TableEntry256 f3;
    // 0x04000048
    TableEntry256 f4;
    // 0x04000049
    TableEntry256 f5;
    // 0x0400004A
    TableEntry256 f6;
    // 0x0400004B
    TableEntry256 f7;
    // 0x0400004C
    TableEntry256 f8;
    // 0x0400004D
    TableEntry256 f9;
    // 0x0400004E
    TableEntry256 f10;
    // 0x0400004F
    TableEntry256 f11;
    // 0x04000050
    TableEntry256 f12;
    // 0x04000051
    TableEntry256 f13;
    // 0x04000052
    TableEntry256 f14;
    // 0x04000053
    TableEntry256 f15;
  }

  // token 0x02000016
  private sealed struct TableEntry65536
  {
    // 0x04000054
    TableEntry4096 f0;
    // 0x04000055
    TableEntry4096 f1;
    // 0x04000056
    TableEntry4096 f2;
    // 0x04000057
    TableEntry4096 f3;
    // 0x04000058
    TableEntry4096 f4;
    // 0x04000059
    TableEntry4096 f5;
    // 0x0400005A
    TableEntry4096 f6;
    // 0x0400005B
    TableEntry4096 f7;
    // 0x0400005C
    TableEntry4096 f8;
    // 0x0400005D
    TableEntry4096 f9;
    // 0x0400005E
    TableEntry4096 f10;
    // 0x0400005F
    TableEntry4096 f11;
    // 0x04000060
    TableEntry4096 f12;
    // 0x04000061
    TableEntry4096 f13;
    // 0x04000062
    TableEntry4096 f14;
    // 0x04000063
    TableEntry4096 f15;
  }

  // token 0x02000017
  private sealed class StaticFunctionTable
  {
    // 0x04000064
    Unity.Burst.SharedStatic<TableEntry65536> Ref;
    // 0x06000037  slot 65535  RVA 0x04B1E934
    private static void .cctor();
  }

namespace Unity.Collections
{
  // token 0x02000005
  public sealed interface AllocatorManager
  {
    // 0x04000001
    AllocatorHandle Invalid;
    // 0x04000002
    AllocatorHandle None;
    // 0x04000003
    AllocatorHandle Temp;
    // 0x04000004
    AllocatorHandle TempJob;
    // 0x04000005
    AllocatorHandle Persistent;
    // 0x04000006
    AllocatorHandle AudioKernel;
    // 0x06000004  slot 65535  RVA 0x04B18DA4
    public static void* Allocate(AllocatorHandle handle, int itemSizeInBytes, int alignmentInBytes, int items);
    // 0x06000005  slot 65535  no body
    public static T* Allocate(AllocatorHandle handle, int items);
    // 0x06000006  slot 65535  RVA 0x04B1901C
    public static void Free(AllocatorHandle handle, void* pointer, int itemSizeInBytes, int alignmentInBytes, int items);
    // 0x06000007  slot 65535  RVA 0x04B1910C
    public static void Free(AllocatorHandle handle, void* pointer);
    // 0x06000008  slot 65535  no body
    public static void Free(AllocatorHandle handle, T* pointer, int items);
    // 0x06000009  slot 65535  RVA 0x04B19184
    private static Unity.Collections.Allocator LegacyOf(AllocatorHandle handle);
    // 0x0600000A  slot 65535  RVA 0x04B19194
    private static int TryLegacy(Block block);
    // 0x0600000B  slot 65535  RVA 0x04B18EDC
    public static int Try(Block block);
    // 0x0600000C  slot 65535  RVA 0x04B195AC
    private static void .cctor();
  }
}

namespace Unity.Collections
{
  // token 0x02000018
  internal class CreatePropertyAttribute : System.Attribute
  {
    // 0x06000038  slot 65535  RVA 0x04B196EC
    public void .ctor();
  }
}

namespace Unity.Collections
{
  // token 0x02000019
  public class BurstCompatibleAttribute : System.Attribute
  {
    // 0x04000065
    System.Type[] <GenericTypeArguments>k__BackingField;
    // 0x06000039  slot 65535  RVA 0x04B1963C
    public void set_GenericTypeArguments(System.Type[] value);
    // 0x0600003A  slot 65535  RVA 0x04B19644
    public void .ctor();
    // 0x17000004
    public void GenericTypeArguments { get; set; }
  }
}

namespace Unity.Collections
{
  // token 0x0200001A
  public class NotBurstCompatibleAttribute : System.Attribute
  {
    // 0x0600003B  slot 65535  RVA 0x04B1BE48
    public void .ctor();
  }
}

namespace Unity.Collections
{
  // token 0x0200001B
  public sealed interface CollectionHelper
  {
    // 0x0600003C  slot 65535  RVA 0x04B1964C
    public static int Log2Floor(int value);
    // 0x0600003D  slot 65535  RVA 0x04B19684
    public static int Align(int size, int alignmentPowerOfTwo);
    // 0x0600003E  slot 65535  RVA 0x04B1969C
    public static uint Hash(void* ptr, int bytes);
    // 0x0600003F  slot 65535  RVA 0x04B196DC
    internal static bool ShouldDeallocate(AllocatorHandle allocator);
    // 0x06000040  slot 65535  RVA 0x04B196E8
    internal static int AssumePositive(int value);
  }
}

namespace Unity.Collections
{
  // token 0x0200001C
  internal sealed struct FixedList
  {
    // 0x06000041  slot 65535  no body
    internal static int PaddingBytes();
  }
}

namespace Unity.Collections
{
  // token 0x0200001D
  public sealed struct FixedListInt32
  {
    // 0x04000066
    ushort length;
    // 0x04000067
    Unity.Collections.FixedBytes30 buffer;
    // 0x06000042  slot 16  RVA 0x04B1A040
    public virtual sealed int get_Length();
    // 0x06000043  slot 65535  RVA 0x04B1A048
    internal int get_LengthInBytes();
    // 0x06000044  slot 65535  RVA 0x04B1A054
    internal byte* get_Buffer();
    // 0x06000045  slot 17  RVA 0x04B198C4
    public virtual sealed int get_Item(int index);
    // 0x06000046  slot 2  RVA 0x04B1A0A8
    public virtual int GetHashCode();
    // 0x06000047  slot 7  RVA 0x04B1A104
    public virtual sealed int CompareTo(Unity.Collections.FixedListInt32 other);
    // 0x06000048  slot 6  RVA 0x04B1A1A8
    public virtual sealed bool Equals(Unity.Collections.FixedListInt32 other);
    // 0x06000049  slot 9  RVA 0x04B1A1D8
    public virtual sealed int CompareTo(Unity.Collections.FixedListInt64 other);
    // 0x0600004A  slot 8  RVA 0x04B1A27C
    public virtual sealed bool Equals(Unity.Collections.FixedListInt64 other);
    // 0x0600004B  slot 11  RVA 0x04B1A2B4
    public virtual sealed int CompareTo(Unity.Collections.FixedListInt128 other);
    // 0x0600004C  slot 10  RVA 0x04B1A358
    public virtual sealed bool Equals(Unity.Collections.FixedListInt128 other);
    // 0x0600004D  slot 13  RVA 0x04B1A39C
    public virtual sealed int CompareTo(Unity.Collections.FixedListInt512 other);
    // 0x0600004E  slot 12  RVA 0x04B1A440
    public virtual sealed bool Equals(Unity.Collections.FixedListInt512 other);
    // 0x0600004F  slot 15  RVA 0x04B1A484
    public virtual sealed int CompareTo(Unity.Collections.FixedListInt4096 other);
    // 0x06000050  slot 14  RVA 0x04B1A528
    public virtual sealed bool Equals(Unity.Collections.FixedListInt4096 other);
    // 0x06000051  slot 0  RVA 0x04B1A56C
    public virtual bool Equals(object obj);
    // 0x06000052  slot 5  RVA 0x04B1A724
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x06000053  slot 4  RVA 0x04B1A764
    private virtual sealed System.Collections.Generic.IEnumerator<int> System.Collections.Generic.IEnumerable<System.Int32>.GetEnumerator();
    // 0x17000005
    public T Length { get; set; }
    // 0x17000006
    public T LengthInBytes { get; set; }
    // 0x17000007
    public T Buffer { get; set; }
    // 0x17000008
    public T Item { get; set; }
  }
}

namespace Unity.Collections
{
  // token 0x0200001E
  internal sealed class FixedListInt32DebugView
  {
  }
}

namespace Unity.Collections
{
  // token 0x0200001F
  public sealed struct FixedListInt64
  {
    // 0x04000068
    ushort length;
    // 0x04000069
    Unity.Collections.FixedBytes62 buffer;
    // 0x06000054  slot 16  RVA 0x04B1B6D4
    public virtual sealed int get_Length();
    // 0x06000055  slot 65535  RVA 0x04B1B6DC
    internal int get_LengthInBytes();
    // 0x06000056  slot 65535  RVA 0x04B1B6E8
    internal byte* get_Buffer();
    // 0x06000057  slot 17  RVA 0x04B199F8
    public virtual sealed int get_Item(int index);
    // 0x06000058  slot 2  RVA 0x04B1B73C
    public virtual int GetHashCode();
    // 0x06000059  slot 7  RVA 0x04B1B798
    public virtual sealed int CompareTo(Unity.Collections.FixedListInt32 other);
    // 0x0600005A  slot 6  RVA 0x04B1B83C
    public virtual sealed bool Equals(Unity.Collections.FixedListInt32 other);
    // 0x0600005B  slot 9  RVA 0x04B1B86C
    public virtual sealed int CompareTo(Unity.Collections.FixedListInt64 other);
    // 0x0600005C  slot 8  RVA 0x04B1B910
    public virtual sealed bool Equals(Unity.Collections.FixedListInt64 other);
    // 0x0600005D  slot 11  RVA 0x04B1B948
    public virtual sealed int CompareTo(Unity.Collections.FixedListInt128 other);
    // 0x0600005E  slot 10  RVA 0x04B1B9EC
    public virtual sealed bool Equals(Unity.Collections.FixedListInt128 other);
    // 0x0600005F  slot 13  RVA 0x04B1BA30
    public virtual sealed int CompareTo(Unity.Collections.FixedListInt512 other);
    // 0x06000060  slot 12  RVA 0x04B1BAD4
    public virtual sealed bool Equals(Unity.Collections.FixedListInt512 other);
    // 0x06000061  slot 15  RVA 0x04B1BB18
    public virtual sealed int CompareTo(Unity.Collections.FixedListInt4096 other);
    // 0x06000062  slot 14  RVA 0x04B1BBBC
    public virtual sealed bool Equals(Unity.Collections.FixedListInt4096 other);
    // 0x06000063  slot 0  RVA 0x04B1BC00
    public virtual bool Equals(object obj);
    // 0x06000064  slot 5  RVA 0x04B1BDB8
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x06000065  slot 4  RVA 0x04B1BDF8
    private virtual sealed System.Collections.Generic.IEnumerator<int> System.Collections.Generic.IEnumerable<System.Int32>.GetEnumerator();
    // 0x17000009
    public T Length { get; set; }
    // 0x1700000A
    public T LengthInBytes { get; set; }
    // 0x1700000B
    public T Buffer { get; set; }
    // 0x1700000C
    public T Item { get; set; }
  }
}

namespace Unity.Collections
{
  // token 0x02000020
  internal sealed class FixedListInt64DebugView
  {
  }
}

namespace Unity.Collections
{
  // token 0x02000021
  public sealed struct FixedListInt128
  {
    // 0x0400006A
    ushort length;
    // 0x0400006B
    Unity.Collections.FixedBytes126 buffer;
    // 0x06000066  slot 16  RVA 0x04B196FC
    public virtual sealed int get_Length();
    // 0x06000067  slot 65535  RVA 0x04B19704
    internal int get_LengthInBytes();
    // 0x06000068  slot 65535  RVA 0x04B19710
    internal byte* get_Buffer();
    // 0x06000069  slot 17  RVA 0x04B19764
    public virtual sealed int get_Item(int index);
    // 0x0600006A  slot 2  RVA 0x04B197C4
    public virtual int GetHashCode();
    // 0x0600006B  slot 7  RVA 0x04B19820
    public virtual sealed int CompareTo(Unity.Collections.FixedListInt32 other);
    // 0x0600006C  slot 6  RVA 0x04B19924
    public virtual sealed bool Equals(Unity.Collections.FixedListInt32 other);
    // 0x0600006D  slot 9  RVA 0x04B19954
    public virtual sealed int CompareTo(Unity.Collections.FixedListInt64 other);
    // 0x0600006E  slot 8  RVA 0x04B19A58
    public virtual sealed bool Equals(Unity.Collections.FixedListInt64 other);
    // 0x0600006F  slot 11  RVA 0x04B19A90
    public virtual sealed int CompareTo(Unity.Collections.FixedListInt128 other);
    // 0x06000070  slot 10  RVA 0x04B19B34
    public virtual sealed bool Equals(Unity.Collections.FixedListInt128 other);
    // 0x06000071  slot 13  RVA 0x04B19B78
    public virtual sealed int CompareTo(Unity.Collections.FixedListInt512 other);
    // 0x06000072  slot 12  RVA 0x04B19C7C
    public virtual sealed bool Equals(Unity.Collections.FixedListInt512 other);
    // 0x06000073  slot 15  RVA 0x04B19CC0
    public virtual sealed int CompareTo(Unity.Collections.FixedListInt4096 other);
    // 0x06000074  slot 14  RVA 0x04B19DC4
    public virtual sealed bool Equals(Unity.Collections.FixedListInt4096 other);
    // 0x06000075  slot 0  RVA 0x04B19E08
    public virtual bool Equals(object obj);
    // 0x06000076  slot 5  RVA 0x04B19FC0
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x06000077  slot 4  RVA 0x04B1A000
    private virtual sealed System.Collections.Generic.IEnumerator<int> System.Collections.Generic.IEnumerable<System.Int32>.GetEnumerator();
    // 0x1700000D
    public T Length { get; set; }
    // 0x1700000E
    public T LengthInBytes { get; set; }
    // 0x1700000F
    public T Buffer { get; set; }
    // 0x17000010
    public T Item { get; set; }
  }
}

namespace Unity.Collections
{
  // token 0x02000022
  internal sealed class FixedListInt128DebugView
  {
  }
}

namespace Unity.Collections
{
  // token 0x02000023
  public sealed struct FixedListInt512
  {
    // 0x0400006C
    ushort length;
    // 0x0400006D
    Unity.Collections.FixedBytes510 buffer;
    // 0x06000078  slot 16  RVA 0x04B1AF70
    public virtual sealed int get_Length();
    // 0x06000079  slot 65535  RVA 0x04B1AF78
    internal int get_LengthInBytes();
    // 0x0600007A  slot 65535  RVA 0x04B1AF84
    internal byte* get_Buffer();
    // 0x0600007B  slot 17  RVA 0x04B19C1C
    public virtual sealed int get_Item(int index);
    // 0x0600007C  slot 2  RVA 0x04B1AFD8
    public virtual int GetHashCode();
    // 0x0600007D  slot 7  RVA 0x04B1B034
    public virtual sealed int CompareTo(Unity.Collections.FixedListInt32 other);
    // 0x0600007E  slot 6  RVA 0x04B1B0D8
    public virtual sealed bool Equals(Unity.Collections.FixedListInt32 other);
    // 0x0600007F  slot 9  RVA 0x04B1B108
    public virtual sealed int CompareTo(Unity.Collections.FixedListInt64 other);
    // 0x06000080  slot 8  RVA 0x04B1B1AC
    public virtual sealed bool Equals(Unity.Collections.FixedListInt64 other);
    // 0x06000081  slot 11  RVA 0x04B1B1E4
    public virtual sealed int CompareTo(Unity.Collections.FixedListInt128 other);
    // 0x06000082  slot 10  RVA 0x04B1B288
    public virtual sealed bool Equals(Unity.Collections.FixedListInt128 other);
    // 0x06000083  slot 13  RVA 0x04B1B2CC
    public virtual sealed int CompareTo(Unity.Collections.FixedListInt512 other);
    // 0x06000084  slot 12  RVA 0x04B1B370
    public virtual sealed bool Equals(Unity.Collections.FixedListInt512 other);
    // 0x06000085  slot 15  RVA 0x04B1B3B4
    public virtual sealed int CompareTo(Unity.Collections.FixedListInt4096 other);
    // 0x06000086  slot 14  RVA 0x04B1B458
    public virtual sealed bool Equals(Unity.Collections.FixedListInt4096 other);
    // 0x06000087  slot 0  RVA 0x04B1B49C
    public virtual bool Equals(object obj);
    // 0x06000088  slot 5  RVA 0x04B1B654
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x06000089  slot 4  RVA 0x04B1B694
    private virtual sealed System.Collections.Generic.IEnumerator<int> System.Collections.Generic.IEnumerable<System.Int32>.GetEnumerator();
    // 0x17000011
    public T Length { get; set; }
    // 0x17000012
    public T LengthInBytes { get; set; }
    // 0x17000013
    public T Buffer { get; set; }
    // 0x17000014
    public T Item { get; set; }
  }
}

namespace Unity.Collections
{
  // token 0x02000024
  internal sealed class FixedListInt512DebugView
  {
  }
}

namespace Unity.Collections
{
  // token 0x02000025
  public sealed struct FixedListInt4096
  {
    // 0x0400006E
    ushort length;
    // 0x0400006F
    Unity.Collections.FixedBytes4094 buffer;
    // 0x0600008A  slot 16  RVA 0x04B1A7A4
    public virtual sealed int get_Length();
    // 0x0600008B  slot 65535  RVA 0x04B1A7AC
    internal int get_LengthInBytes();
    // 0x0600008C  slot 65535  RVA 0x04B1A7B8
    internal byte* get_Buffer();
    // 0x0600008D  slot 17  RVA 0x04B19D64
    public virtual sealed int get_Item(int index);
    // 0x0600008E  slot 18  RVA 0x04B1A80C
    public virtual sealed void set_Item(int index, int value);
    // 0x0600008F  slot 2  RVA 0x04B1A874
    public virtual int GetHashCode();
    // 0x06000090  slot 7  RVA 0x04B1A8D0
    public virtual sealed int CompareTo(Unity.Collections.FixedListInt32 other);
    // 0x06000091  slot 6  RVA 0x04B1A974
    public virtual sealed bool Equals(Unity.Collections.FixedListInt32 other);
    // 0x06000092  slot 9  RVA 0x04B1A9A4
    public virtual sealed int CompareTo(Unity.Collections.FixedListInt64 other);
    // 0x06000093  slot 8  RVA 0x04B1AA48
    public virtual sealed bool Equals(Unity.Collections.FixedListInt64 other);
    // 0x06000094  slot 11  RVA 0x04B1AA80
    public virtual sealed int CompareTo(Unity.Collections.FixedListInt128 other);
    // 0x06000095  slot 10  RVA 0x04B1AB24
    public virtual sealed bool Equals(Unity.Collections.FixedListInt128 other);
    // 0x06000096  slot 13  RVA 0x04B1AB68
    public virtual sealed int CompareTo(Unity.Collections.FixedListInt512 other);
    // 0x06000097  slot 12  RVA 0x04B1AC0C
    public virtual sealed bool Equals(Unity.Collections.FixedListInt512 other);
    // 0x06000098  slot 15  RVA 0x04B1AC50
    public virtual sealed int CompareTo(Unity.Collections.FixedListInt4096 other);
    // 0x06000099  slot 14  RVA 0x04B1ACF4
    public virtual sealed bool Equals(Unity.Collections.FixedListInt4096 other);
    // 0x0600009A  slot 0  RVA 0x04B1AD38
    public virtual bool Equals(object obj);
    // 0x0600009B  slot 5  RVA 0x04B1AEF0
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x0600009C  slot 4  RVA 0x04B1AF30
    private virtual sealed System.Collections.Generic.IEnumerator<int> System.Collections.Generic.IEnumerable<System.Int32>.GetEnumerator();
    // 0x17000015
    public T Length { get; set; }
    // 0x17000016
    public T LengthInBytes { get; set; }
    // 0x17000017
    public T Buffer { get; set; }
    // 0x17000018
    public T Item { get; set; }
  }
}

namespace Unity.Collections
{
  // token 0x02000026
  internal sealed class FixedListInt4096DebugView
  {
  }
}

namespace Unity.Collections
{
  // token 0x02000027
  public sealed struct FixedBytes16
  {
    // 0x04000070
    byte byte0000;
    // 0x04000071
    byte byte0001;
    // 0x04000072
    byte byte0002;
    // 0x04000073
    byte byte0003;
    // 0x04000074
    byte byte0004;
    // 0x04000075
    byte byte0005;
    // 0x04000076
    byte byte0006;
    // 0x04000077
    byte byte0007;
    // 0x04000078
    byte byte0008;
    // 0x04000079
    byte byte0009;
    // 0x0400007A
    byte byte0010;
    // 0x0400007B
    byte byte0011;
    // 0x0400007C
    byte byte0012;
    // 0x0400007D
    byte byte0013;
    // 0x0400007E
    byte byte0014;
    // 0x0400007F
    byte byte0015;
  }
}

namespace Unity.Collections
{
  // token 0x02000028
  public sealed struct FixedBytes30
  {
    // 0x04000080
    Unity.Collections.FixedBytes16 offset0000;
    // 0x04000081
    byte byte0016;
    // 0x04000082
    byte byte0017;
    // 0x04000083
    byte byte0018;
    // 0x04000084
    byte byte0019;
    // 0x04000085
    byte byte0020;
    // 0x04000086
    byte byte0021;
    // 0x04000087
    byte byte0022;
    // 0x04000088
    byte byte0023;
    // 0x04000089
    byte byte0024;
    // 0x0400008A
    byte byte0025;
    // 0x0400008B
    byte byte0026;
    // 0x0400008C
    byte byte0027;
    // 0x0400008D
    byte byte0028;
    // 0x0400008E
    byte byte0029;
  }
}

namespace Unity.Collections
{
  // token 0x02000029
  public sealed struct FixedBytes62
  {
    // 0x0400008F
    Unity.Collections.FixedBytes16 offset0000;
    // 0x04000090
    Unity.Collections.FixedBytes16 offset0016;
    // 0x04000091
    Unity.Collections.FixedBytes16 offset0032;
    // 0x04000092
    byte byte0048;
    // 0x04000093
    byte byte0049;
    // 0x04000094
    byte byte0050;
    // 0x04000095
    byte byte0051;
    // 0x04000096
    byte byte0052;
    // 0x04000097
    byte byte0053;
    // 0x04000098
    byte byte0054;
    // 0x04000099
    byte byte0055;
    // 0x0400009A
    byte byte0056;
    // 0x0400009B
    byte byte0057;
    // 0x0400009C
    byte byte0058;
    // 0x0400009D
    byte byte0059;
    // 0x0400009E
    byte byte0060;
    // 0x0400009F
    byte byte0061;
  }
}

namespace Unity.Collections
{
  // token 0x0200002A
  public sealed struct FixedBytes126
  {
    // 0x040000A0
    Unity.Collections.FixedBytes16 offset0000;
    // 0x040000A1
    Unity.Collections.FixedBytes16 offset0016;
    // 0x040000A2
    Unity.Collections.FixedBytes16 offset0032;
    // 0x040000A3
    Unity.Collections.FixedBytes16 offset0048;
    // 0x040000A4
    Unity.Collections.FixedBytes16 offset0064;
    // 0x040000A5
    Unity.Collections.FixedBytes16 offset0080;
    // 0x040000A6
    Unity.Collections.FixedBytes16 offset0096;
    // 0x040000A7
    byte byte0112;
    // 0x040000A8
    byte byte0113;
    // 0x040000A9
    byte byte0114;
    // 0x040000AA
    byte byte0115;
    // 0x040000AB
    byte byte0116;
    // 0x040000AC
    byte byte0117;
    // 0x040000AD
    byte byte0118;
    // 0x040000AE
    byte byte0119;
    // 0x040000AF
    byte byte0120;
    // 0x040000B0
    byte byte0121;
    // 0x040000B1
    byte byte0122;
    // 0x040000B2
    byte byte0123;
    // 0x040000B3
    byte byte0124;
    // 0x040000B4
    byte byte0125;
  }
}

namespace Unity.Collections
{
  // token 0x0200002B
  public sealed struct FixedBytes510
  {
    // 0x040000B5
    Unity.Collections.FixedBytes16 offset0000;
    // 0x040000B6
    Unity.Collections.FixedBytes16 offset0016;
    // 0x040000B7
    Unity.Collections.FixedBytes16 offset0032;
    // 0x040000B8
    Unity.Collections.FixedBytes16 offset0048;
    // 0x040000B9
    Unity.Collections.FixedBytes16 offset0064;
    // 0x040000BA
    Unity.Collections.FixedBytes16 offset0080;
    // 0x040000BB
    Unity.Collections.FixedBytes16 offset0096;
    // 0x040000BC
    Unity.Collections.FixedBytes16 offset0112;
    // 0x040000BD
    Unity.Collections.FixedBytes16 offset0128;
    // 0x040000BE
    Unity.Collections.FixedBytes16 offset0144;
    // 0x040000BF
    Unity.Collections.FixedBytes16 offset0160;
    // 0x040000C0
    Unity.Collections.FixedBytes16 offset0176;
    // 0x040000C1
    Unity.Collections.FixedBytes16 offset0192;
    // 0x040000C2
    Unity.Collections.FixedBytes16 offset0208;
    // 0x040000C3
    Unity.Collections.FixedBytes16 offset0224;
    // 0x040000C4
    Unity.Collections.FixedBytes16 offset0240;
    // 0x040000C5
    Unity.Collections.FixedBytes16 offset0256;
    // 0x040000C6
    Unity.Collections.FixedBytes16 offset0272;
    // 0x040000C7
    Unity.Collections.FixedBytes16 offset0288;
    // 0x040000C8
    Unity.Collections.FixedBytes16 offset0304;
    // 0x040000C9
    Unity.Collections.FixedBytes16 offset0320;
    // 0x040000CA
    Unity.Collections.FixedBytes16 offset0336;
    // 0x040000CB
    Unity.Collections.FixedBytes16 offset0352;
    // 0x040000CC
    Unity.Collections.FixedBytes16 offset0368;
    // 0x040000CD
    Unity.Collections.FixedBytes16 offset0384;
    // 0x040000CE
    Unity.Collections.FixedBytes16 offset0400;
    // 0x040000CF
    Unity.Collections.FixedBytes16 offset0416;
    // 0x040000D0
    Unity.Collections.FixedBytes16 offset0432;
    // 0x040000D1
    Unity.Collections.FixedBytes16 offset0448;
    // 0x040000D2
    Unity.Collections.FixedBytes16 offset0464;
    // 0x040000D3
    Unity.Collections.FixedBytes16 offset0480;
    // 0x040000D4
    byte byte0496;
    // 0x040000D5
    byte byte0497;
    // 0x040000D6
    byte byte0498;
    // 0x040000D7
    byte byte0499;
    // 0x040000D8
    byte byte0500;
    // 0x040000D9
    byte byte0501;
    // 0x040000DA
    byte byte0502;
    // 0x040000DB
    byte byte0503;
    // 0x040000DC
    byte byte0504;
    // 0x040000DD
    byte byte0505;
    // 0x040000DE
    byte byte0506;
    // 0x040000DF
    byte byte0507;
    // 0x040000E0
    byte byte0508;
    // 0x040000E1
    byte byte0509;
  }
}

namespace Unity.Collections
{
  // token 0x0200002C
  public sealed struct FixedBytes4094
  {
    // 0x040000E2
    Unity.Collections.FixedBytes16 offset0000;
    // 0x040000E3
    Unity.Collections.FixedBytes16 offset0016;
    // 0x040000E4
    Unity.Collections.FixedBytes16 offset0032;
    // 0x040000E5
    Unity.Collections.FixedBytes16 offset0048;
    // 0x040000E6
    Unity.Collections.FixedBytes16 offset0064;
    // 0x040000E7
    Unity.Collections.FixedBytes16 offset0080;
    // 0x040000E8
    Unity.Collections.FixedBytes16 offset0096;
    // 0x040000E9
    Unity.Collections.FixedBytes16 offset0112;
    // 0x040000EA
    Unity.Collections.FixedBytes16 offset0128;
    // 0x040000EB
    Unity.Collections.FixedBytes16 offset0144;
    // 0x040000EC
    Unity.Collections.FixedBytes16 offset0160;
    // 0x040000ED
    Unity.Collections.FixedBytes16 offset0176;
    // 0x040000EE
    Unity.Collections.FixedBytes16 offset0192;
    // 0x040000EF
    Unity.Collections.FixedBytes16 offset0208;
    // 0x040000F0
    Unity.Collections.FixedBytes16 offset0224;
    // 0x040000F1
    Unity.Collections.FixedBytes16 offset0240;
    // 0x040000F2
    Unity.Collections.FixedBytes16 offset0256;
    // 0x040000F3
    Unity.Collections.FixedBytes16 offset0272;
    // 0x040000F4
    Unity.Collections.FixedBytes16 offset0288;
    // 0x040000F5
    Unity.Collections.FixedBytes16 offset0304;
    // 0x040000F6
    Unity.Collections.FixedBytes16 offset0320;
    // 0x040000F7
    Unity.Collections.FixedBytes16 offset0336;
    // 0x040000F8
    Unity.Collections.FixedBytes16 offset0352;
    // 0x040000F9
    Unity.Collections.FixedBytes16 offset0368;
    // 0x040000FA
    Unity.Collections.FixedBytes16 offset0384;
    // 0x040000FB
    Unity.Collections.FixedBytes16 offset0400;
    // 0x040000FC
    Unity.Collections.FixedBytes16 offset0416;
    // 0x040000FD
    Unity.Collections.FixedBytes16 offset0432;
    // 0x040000FE
    Unity.Collections.FixedBytes16 offset0448;
    // 0x040000FF
    Unity.Collections.FixedBytes16 offset0464;
    // 0x04000100
    Unity.Collections.FixedBytes16 offset0480;
    // 0x04000101
    Unity.Collections.FixedBytes16 offset0496;
    // 0x04000102
    Unity.Collections.FixedBytes16 offset0512;
    // 0x04000103
    Unity.Collections.FixedBytes16 offset0528;
    // 0x04000104
    Unity.Collections.FixedBytes16 offset0544;
    // 0x04000105
    Unity.Collections.FixedBytes16 offset0560;
    // 0x04000106
    Unity.Collections.FixedBytes16 offset0576;
    // 0x04000107
    Unity.Collections.FixedBytes16 offset0592;
    // 0x04000108
    Unity.Collections.FixedBytes16 offset0608;
    // 0x04000109
    Unity.Collections.FixedBytes16 offset0624;
    // 0x0400010A
    Unity.Collections.FixedBytes16 offset0640;
    // 0x0400010B
    Unity.Collections.FixedBytes16 offset0656;
    // 0x0400010C
    Unity.Collections.FixedBytes16 offset0672;
    // 0x0400010D
    Unity.Collections.FixedBytes16 offset0688;
    // 0x0400010E
    Unity.Collections.FixedBytes16 offset0704;
    // 0x0400010F
    Unity.Collections.FixedBytes16 offset0720;
    // 0x04000110
    Unity.Collections.FixedBytes16 offset0736;
    // 0x04000111
    Unity.Collections.FixedBytes16 offset0752;
    // 0x04000112
    Unity.Collections.FixedBytes16 offset0768;
    // 0x04000113
    Unity.Collections.FixedBytes16 offset0784;
    // 0x04000114
    Unity.Collections.FixedBytes16 offset0800;
    // 0x04000115
    Unity.Collections.FixedBytes16 offset0816;
    // 0x04000116
    Unity.Collections.FixedBytes16 offset0832;
    // 0x04000117
    Unity.Collections.FixedBytes16 offset0848;
    // 0x04000118
    Unity.Collections.FixedBytes16 offset0864;
    // 0x04000119
    Unity.Collections.FixedBytes16 offset0880;
    // 0x0400011A
    Unity.Collections.FixedBytes16 offset0896;
    // 0x0400011B
    Unity.Collections.FixedBytes16 offset0912;
    // 0x0400011C
    Unity.Collections.FixedBytes16 offset0928;
    // 0x0400011D
    Unity.Collections.FixedBytes16 offset0944;
    // 0x0400011E
    Unity.Collections.FixedBytes16 offset0960;
    // 0x0400011F
    Unity.Collections.FixedBytes16 offset0976;
    // 0x04000120
    Unity.Collections.FixedBytes16 offset0992;
    // 0x04000121
    Unity.Collections.FixedBytes16 offset1008;
    // 0x04000122
    Unity.Collections.FixedBytes16 offset1024;
    // 0x04000123
    Unity.Collections.FixedBytes16 offset1040;
    // 0x04000124
    Unity.Collections.FixedBytes16 offset1056;
    // 0x04000125
    Unity.Collections.FixedBytes16 offset1072;
    // 0x04000126
    Unity.Collections.FixedBytes16 offset1088;
    // 0x04000127
    Unity.Collections.FixedBytes16 offset1104;
    // 0x04000128
    Unity.Collections.FixedBytes16 offset1120;
    // 0x04000129
    Unity.Collections.FixedBytes16 offset1136;
    // 0x0400012A
    Unity.Collections.FixedBytes16 offset1152;
    // 0x0400012B
    Unity.Collections.FixedBytes16 offset1168;
    // 0x0400012C
    Unity.Collections.FixedBytes16 offset1184;
    // 0x0400012D
    Unity.Collections.FixedBytes16 offset1200;
    // 0x0400012E
    Unity.Collections.FixedBytes16 offset1216;
    // 0x0400012F
    Unity.Collections.FixedBytes16 offset1232;
    // 0x04000130
    Unity.Collections.FixedBytes16 offset1248;
    // 0x04000131
    Unity.Collections.FixedBytes16 offset1264;
    // 0x04000132
    Unity.Collections.FixedBytes16 offset1280;
    // 0x04000133
    Unity.Collections.FixedBytes16 offset1296;
    // 0x04000134
    Unity.Collections.FixedBytes16 offset1312;
    // 0x04000135
    Unity.Collections.FixedBytes16 offset1328;
    // 0x04000136
    Unity.Collections.FixedBytes16 offset1344;
    // 0x04000137
    Unity.Collections.FixedBytes16 offset1360;
    // 0x04000138
    Unity.Collections.FixedBytes16 offset1376;
    // 0x04000139
    Unity.Collections.FixedBytes16 offset1392;
    // 0x0400013A
    Unity.Collections.FixedBytes16 offset1408;
    // 0x0400013B
    Unity.Collections.FixedBytes16 offset1424;
    // 0x0400013C
    Unity.Collections.FixedBytes16 offset1440;
    // 0x0400013D
    Unity.Collections.FixedBytes16 offset1456;
    // 0x0400013E
    Unity.Collections.FixedBytes16 offset1472;
    // 0x0400013F
    Unity.Collections.FixedBytes16 offset1488;
    // 0x04000140
    Unity.Collections.FixedBytes16 offset1504;
    // 0x04000141
    Unity.Collections.FixedBytes16 offset1520;
    // 0x04000142
    Unity.Collections.FixedBytes16 offset1536;
    // 0x04000143
    Unity.Collections.FixedBytes16 offset1552;
    // 0x04000144
    Unity.Collections.FixedBytes16 offset1568;
    // 0x04000145
    Unity.Collections.FixedBytes16 offset1584;
    // 0x04000146
    Unity.Collections.FixedBytes16 offset1600;
    // 0x04000147
    Unity.Collections.FixedBytes16 offset1616;
    // 0x04000148
    Unity.Collections.FixedBytes16 offset1632;
    // 0x04000149
    Unity.Collections.FixedBytes16 offset1648;
    // 0x0400014A
    Unity.Collections.FixedBytes16 offset1664;
    // 0x0400014B
    Unity.Collections.FixedBytes16 offset1680;
    // 0x0400014C
    Unity.Collections.FixedBytes16 offset1696;
    // 0x0400014D
    Unity.Collections.FixedBytes16 offset1712;
    // 0x0400014E
    Unity.Collections.FixedBytes16 offset1728;
    // 0x0400014F
    Unity.Collections.FixedBytes16 offset1744;
    // 0x04000150
    Unity.Collections.FixedBytes16 offset1760;
    // 0x04000151
    Unity.Collections.FixedBytes16 offset1776;
    // 0x04000152
    Unity.Collections.FixedBytes16 offset1792;
    // 0x04000153
    Unity.Collections.FixedBytes16 offset1808;
    // 0x04000154
    Unity.Collections.FixedBytes16 offset1824;
    // 0x04000155
    Unity.Collections.FixedBytes16 offset1840;
    // 0x04000156
    Unity.Collections.FixedBytes16 offset1856;
    // 0x04000157
    Unity.Collections.FixedBytes16 offset1872;
    // 0x04000158
    Unity.Collections.FixedBytes16 offset1888;
    // 0x04000159
    Unity.Collections.FixedBytes16 offset1904;
    // 0x0400015A
    Unity.Collections.FixedBytes16 offset1920;
    // 0x0400015B
    Unity.Collections.FixedBytes16 offset1936;
    // 0x0400015C
    Unity.Collections.FixedBytes16 offset1952;
    // 0x0400015D
    Unity.Collections.FixedBytes16 offset1968;
    // 0x0400015E
    Unity.Collections.FixedBytes16 offset1984;
    // 0x0400015F
    Unity.Collections.FixedBytes16 offset2000;
    // 0x04000160
    Unity.Collections.FixedBytes16 offset2016;
    // 0x04000161
    Unity.Collections.FixedBytes16 offset2032;
    // 0x04000162
    Unity.Collections.FixedBytes16 offset2048;
    // 0x04000163
    Unity.Collections.FixedBytes16 offset2064;
    // 0x04000164
    Unity.Collections.FixedBytes16 offset2080;
    // 0x04000165
    Unity.Collections.FixedBytes16 offset2096;
    // 0x04000166
    Unity.Collections.FixedBytes16 offset2112;
    // 0x04000167
    Unity.Collections.FixedBytes16 offset2128;
    // 0x04000168
    Unity.Collections.FixedBytes16 offset2144;
    // 0x04000169
    Unity.Collections.FixedBytes16 offset2160;
    // 0x0400016A
    Unity.Collections.FixedBytes16 offset2176;
    // 0x0400016B
    Unity.Collections.FixedBytes16 offset2192;
    // 0x0400016C
    Unity.Collections.FixedBytes16 offset2208;
    // 0x0400016D
    Unity.Collections.FixedBytes16 offset2224;
    // 0x0400016E
    Unity.Collections.FixedBytes16 offset2240;
    // 0x0400016F
    Unity.Collections.FixedBytes16 offset2256;
    // 0x04000170
    Unity.Collections.FixedBytes16 offset2272;
    // 0x04000171
    Unity.Collections.FixedBytes16 offset2288;
    // 0x04000172
    Unity.Collections.FixedBytes16 offset2304;
    // 0x04000173
    Unity.Collections.FixedBytes16 offset2320;
    // 0x04000174
    Unity.Collections.FixedBytes16 offset2336;
    // 0x04000175
    Unity.Collections.FixedBytes16 offset2352;
    // 0x04000176
    Unity.Collections.FixedBytes16 offset2368;
    // 0x04000177
    Unity.Collections.FixedBytes16 offset2384;
    // 0x04000178
    Unity.Collections.FixedBytes16 offset2400;
    // 0x04000179
    Unity.Collections.FixedBytes16 offset2416;
    // 0x0400017A
    Unity.Collections.FixedBytes16 offset2432;
    // 0x0400017B
    Unity.Collections.FixedBytes16 offset2448;
    // 0x0400017C
    Unity.Collections.FixedBytes16 offset2464;
    // 0x0400017D
    Unity.Collections.FixedBytes16 offset2480;
    // 0x0400017E
    Unity.Collections.FixedBytes16 offset2496;
    // 0x0400017F
    Unity.Collections.FixedBytes16 offset2512;
    // 0x04000180
    Unity.Collections.FixedBytes16 offset2528;
    // 0x04000181
    Unity.Collections.FixedBytes16 offset2544;
    // 0x04000182
    Unity.Collections.FixedBytes16 offset2560;
    // 0x04000183
    Unity.Collections.FixedBytes16 offset2576;
    // 0x04000184
    Unity.Collections.FixedBytes16 offset2592;
    // 0x04000185
    Unity.Collections.FixedBytes16 offset2608;
    // 0x04000186
    Unity.Collections.FixedBytes16 offset2624;
    // 0x04000187
    Unity.Collections.FixedBytes16 offset2640;
    // 0x04000188
    Unity.Collections.FixedBytes16 offset2656;
    // 0x04000189
    Unity.Collections.FixedBytes16 offset2672;
    // 0x0400018A
    Unity.Collections.FixedBytes16 offset2688;
    // 0x0400018B
    Unity.Collections.FixedBytes16 offset2704;
    // 0x0400018C
    Unity.Collections.FixedBytes16 offset2720;
    // 0x0400018D
    Unity.Collections.FixedBytes16 offset2736;
    // 0x0400018E
    Unity.Collections.FixedBytes16 offset2752;
    // 0x0400018F
    Unity.Collections.FixedBytes16 offset2768;
    // 0x04000190
    Unity.Collections.FixedBytes16 offset2784;
    // 0x04000191
    Unity.Collections.FixedBytes16 offset2800;
    // 0x04000192
    Unity.Collections.FixedBytes16 offset2816;
    // 0x04000193
    Unity.Collections.FixedBytes16 offset2832;
    // 0x04000194
    Unity.Collections.FixedBytes16 offset2848;
    // 0x04000195
    Unity.Collections.FixedBytes16 offset2864;
    // 0x04000196
    Unity.Collections.FixedBytes16 offset2880;
    // 0x04000197
    Unity.Collections.FixedBytes16 offset2896;
    // 0x04000198
    Unity.Collections.FixedBytes16 offset2912;
    // 0x04000199
    Unity.Collections.FixedBytes16 offset2928;
    // 0x0400019A
    Unity.Collections.FixedBytes16 offset2944;
    // 0x0400019B
    Unity.Collections.FixedBytes16 offset2960;
    // 0x0400019C
    Unity.Collections.FixedBytes16 offset2976;
    // 0x0400019D
    Unity.Collections.FixedBytes16 offset2992;
    // 0x0400019E
    Unity.Collections.FixedBytes16 offset3008;
    // 0x0400019F
    Unity.Collections.FixedBytes16 offset3024;
    // 0x040001A0
    Unity.Collections.FixedBytes16 offset3040;
    // 0x040001A1
    Unity.Collections.FixedBytes16 offset3056;
    // 0x040001A2
    Unity.Collections.FixedBytes16 offset3072;
    // 0x040001A3
    Unity.Collections.FixedBytes16 offset3088;
    // 0x040001A4
    Unity.Collections.FixedBytes16 offset3104;
    // 0x040001A5
    Unity.Collections.FixedBytes16 offset3120;
    // 0x040001A6
    Unity.Collections.FixedBytes16 offset3136;
    // 0x040001A7
    Unity.Collections.FixedBytes16 offset3152;
    // 0x040001A8
    Unity.Collections.FixedBytes16 offset3168;
    // 0x040001A9
    Unity.Collections.FixedBytes16 offset3184;
    // 0x040001AA
    Unity.Collections.FixedBytes16 offset3200;
    // 0x040001AB
    Unity.Collections.FixedBytes16 offset3216;
    // 0x040001AC
    Unity.Collections.FixedBytes16 offset3232;
    // 0x040001AD
    Unity.Collections.FixedBytes16 offset3248;
    // 0x040001AE
    Unity.Collections.FixedBytes16 offset3264;
    // 0x040001AF
    Unity.Collections.FixedBytes16 offset3280;
    // 0x040001B0
    Unity.Collections.FixedBytes16 offset3296;
    // 0x040001B1
    Unity.Collections.FixedBytes16 offset3312;
    // 0x040001B2
    Unity.Collections.FixedBytes16 offset3328;
    // 0x040001B3
    Unity.Collections.FixedBytes16 offset3344;
    // 0x040001B4
    Unity.Collections.FixedBytes16 offset3360;
    // 0x040001B5
    Unity.Collections.FixedBytes16 offset3376;
    // 0x040001B6
    Unity.Collections.FixedBytes16 offset3392;
    // 0x040001B7
    Unity.Collections.FixedBytes16 offset3408;
    // 0x040001B8
    Unity.Collections.FixedBytes16 offset3424;
    // 0x040001B9
    Unity.Collections.FixedBytes16 offset3440;
    // 0x040001BA
    Unity.Collections.FixedBytes16 offset3456;
    // 0x040001BB
    Unity.Collections.FixedBytes16 offset3472;
    // 0x040001BC
    Unity.Collections.FixedBytes16 offset3488;
    // 0x040001BD
    Unity.Collections.FixedBytes16 offset3504;
    // 0x040001BE
    Unity.Collections.FixedBytes16 offset3520;
    // 0x040001BF
    Unity.Collections.FixedBytes16 offset3536;
    // 0x040001C0
    Unity.Collections.FixedBytes16 offset3552;
    // 0x040001C1
    Unity.Collections.FixedBytes16 offset3568;
    // 0x040001C2
    Unity.Collections.FixedBytes16 offset3584;
    // 0x040001C3
    Unity.Collections.FixedBytes16 offset3600;
    // 0x040001C4
    Unity.Collections.FixedBytes16 offset3616;
    // 0x040001C5
    Unity.Collections.FixedBytes16 offset3632;
    // 0x040001C6
    Unity.Collections.FixedBytes16 offset3648;
    // 0x040001C7
    Unity.Collections.FixedBytes16 offset3664;
    // 0x040001C8
    Unity.Collections.FixedBytes16 offset3680;
    // 0x040001C9
    Unity.Collections.FixedBytes16 offset3696;
    // 0x040001CA
    Unity.Collections.FixedBytes16 offset3712;
    // 0x040001CB
    Unity.Collections.FixedBytes16 offset3728;
    // 0x040001CC
    Unity.Collections.FixedBytes16 offset3744;
    // 0x040001CD
    Unity.Collections.FixedBytes16 offset3760;
    // 0x040001CE
    Unity.Collections.FixedBytes16 offset3776;
    // 0x040001CF
    Unity.Collections.FixedBytes16 offset3792;
    // 0x040001D0
    Unity.Collections.FixedBytes16 offset3808;
    // 0x040001D1
    Unity.Collections.FixedBytes16 offset3824;
    // 0x040001D2
    Unity.Collections.FixedBytes16 offset3840;
    // 0x040001D3
    Unity.Collections.FixedBytes16 offset3856;
    // 0x040001D4
    Unity.Collections.FixedBytes16 offset3872;
    // 0x040001D5
    Unity.Collections.FixedBytes16 offset3888;
    // 0x040001D6
    Unity.Collections.FixedBytes16 offset3904;
    // 0x040001D7
    Unity.Collections.FixedBytes16 offset3920;
    // 0x040001D8
    Unity.Collections.FixedBytes16 offset3936;
    // 0x040001D9
    Unity.Collections.FixedBytes16 offset3952;
    // 0x040001DA
    Unity.Collections.FixedBytes16 offset3968;
    // 0x040001DB
    Unity.Collections.FixedBytes16 offset3984;
    // 0x040001DC
    Unity.Collections.FixedBytes16 offset4000;
    // 0x040001DD
    Unity.Collections.FixedBytes16 offset4016;
    // 0x040001DE
    Unity.Collections.FixedBytes16 offset4032;
    // 0x040001DF
    Unity.Collections.FixedBytes16 offset4048;
    // 0x040001E0
    Unity.Collections.FixedBytes16 offset4064;
    // 0x040001E1
    byte byte4080;
    // 0x040001E2
    byte byte4081;
    // 0x040001E3
    byte byte4082;
    // 0x040001E4
    byte byte4083;
    // 0x040001E5
    byte byte4084;
    // 0x040001E6
    byte byte4085;
    // 0x040001E7
    byte byte4086;
    // 0x040001E8
    byte byte4087;
    // 0x040001E9
    byte byte4088;
    // 0x040001EA
    byte byte4089;
    // 0x040001EB
    byte byte4090;
    // 0x040001EC
    byte byte4091;
    // 0x040001ED
    byte byte4092;
    // 0x040001EE
    byte byte4093;
  }
}

namespace Unity.Collections
{
  // token 0x0200002D
  public sealed interface ListExtensions
  {
    // 0x0600009D  slot 65535  no body
    public static bool RemoveSwapBack(System.Collections.Generic.List<T> list, T item);
    // 0x0600009E  slot 65535  no body
    public static void RemoveAtSwapBack(System.Collections.Generic.List<T> list, int index);
    // 0x0600009F  slot 65535  no body
    public static Unity.Collections.NativeArray<T> ToNativeArray(System.Collections.Generic.List<T> list, Unity.Collections.Allocator allocator);
  }
}

  // token 0x02000030
  internal sealed struct Array
  {
    // 0x060000A3  slot 65535  RVA 0x04B20B24
    private static bool IsCustom(Unity.Collections.Allocator allocator);
    // 0x060000A4  slot 65535  RVA 0x04B20B30
    private static void* CustomResize(void* oldPointer, long oldCount, long newCount, Unity.Collections.Allocator allocator, long size, int align);
    // 0x060000A5  slot 65535  RVA 0x04B1EAF0
    internal static void* Resize(void* oldPointer, long oldCount, long newCount, Unity.Collections.Allocator allocator, long size, int align);
    // 0x060000A6  slot 65535  no body
    internal static T* Resize(T* oldPointer, long oldCount, long newCount, Unity.Collections.Allocator allocator);
  }

  // token 0x0200002F
  internal sealed struct Unmanaged
  {
    // 0x060000A0  slot 65535  RVA 0x04B19328
    internal static void* Allocate(long size, int align, Unity.Collections.Allocator allocator);
    // 0x060000A1  slot 65535  RVA 0x04B19344
    internal static void Free(void* pointer, Unity.Collections.Allocator allocator);
    // 0x060000A2  slot 65535  no body
    internal static void Free(T* pointer, Unity.Collections.Allocator allocator);
  }

namespace Unity.Collections
{
  // token 0x0200002E
  internal sealed struct Memory
  {
  }
}

  // token 0x02000032
  public sealed struct Enumerator
  {
    // 0x040001F0
    Unity.Collections.LowLevel.Unsafe.UnsafeHashMapDataEnumerator m_Enumerator;
    // 0x060000B4  slot 5  no body
    public virtual sealed void Dispose();
    // 0x060000B5  slot 6  no body
    public virtual sealed bool MoveNext();
    // 0x060000B6  slot 8  no body
    public virtual sealed void Reset();
    // 0x060000B7  slot 4  no body
    public virtual sealed Unity.Collections.LowLevel.Unsafe.KeyValue<TKey, TValue> get_Current();
    // 0x060000B8  slot 7  no body
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x1700001A
    public T Current { get; set; }
    // 0x1700001B
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace Unity.Collections
{
  // token 0x02000031
  public sealed struct NativeHashMap`2
  {
    // 0x040001EF
    Unity.Collections.LowLevel.Unsafe.UnsafeHashMap<TKey, TValue> m_HashMapData;
    // 0x060000A7  slot 65535  no body
    public void .ctor(int capacity, Unity.Collections.Allocator allocator);
    // 0x060000A8  slot 65535  no body
    private void .ctor(int capacity, Unity.Collections.Allocator allocator, int disposeSentinelStackDepth);
    // 0x060000A9  slot 65535  no body
    public int Count();
    // 0x060000AA  slot 65535  no body
    public void Clear();
    // 0x060000AB  slot 65535  no body
    public bool TryAdd(TKey key, TValue item);
    // 0x060000AC  slot 65535  no body
    public void Add(TKey key, TValue item);
    // 0x060000AD  slot 65535  no body
    public bool Remove(TKey key);
    // 0x060000AE  slot 65535  no body
    public bool TryGetValue(TKey key, TValue item);
    // 0x060000AF  slot 65535  no body
    public bool get_IsCreated();
    // 0x060000B0  slot 4  no body
    public virtual sealed void Dispose();
    // 0x060000B1  slot 65535  no body
    public Enumerator<TKey, TValue> GetEnumerator();
    // 0x060000B2  slot 5  no body
    private virtual sealed System.Collections.Generic.IEnumerator<Unity.Collections.LowLevel.Unsafe.KeyValue<TKey, TValue>> System.Collections.Generic.IEnumerable<Unity.Collections.LowLevel.Unsafe.KeyValue<TKey,TValue>>.GetEnumerator();
    // 0x060000B3  slot 6  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x17000019
    public T IsCreated { get; set; }
  }
}

namespace Unity.Collections
{
  // token 0x02000033
  internal sealed class NativeHashMapDebuggerTypeProxy`2
  {
  }
}

namespace Unity.Collections
{
  // token 0x02000034
  public sealed struct NativeList`1
  {
    // 0x040001F1
    Unity.Collections.LowLevel.Unsafe.UnsafeList* m_ListData;
    // 0x040001F2
    Unity.Collections.Allocator m_DeprecatedAllocator;
    // 0x060000B9  slot 65535  no body
    public void .ctor(Unity.Collections.Allocator allocator);
    // 0x060000BA  slot 65535  no body
    public void .ctor(int initialCapacity, Unity.Collections.Allocator allocator);
    // 0x060000BB  slot 65535  no body
    private void .ctor(int initialCapacity, Unity.Collections.Allocator allocator, int disposeSentinelStackDepth);
    // 0x060000BC  slot 7  no body
    public virtual sealed T get_Item(int index);
    // 0x060000BD  slot 8  no body
    public virtual sealed void set_Item(int index, T value);
    // 0x060000BE  slot 9  no body
    public virtual sealed int get_Length();
    // 0x060000BF  slot 65535  no body
    public void AddNoResize(T value);
    // 0x060000C0  slot 65535  no body
    public void Add(T value);
    // 0x060000C1  slot 65535  no body
    public void RemoveAt(int index);
    // 0x060000C2  slot 65535  no body
    public bool get_IsCreated();
    // 0x060000C3  slot 4  no body
    public virtual sealed void Dispose();
    // 0x060000C4  slot 10  no body
    public virtual sealed void Clear();
    // 0x060000C5  slot 65535  no body
    public static Unity.Collections.NativeArray<T> op_Implicit(Unity.Collections.NativeList<T> nativeList);
    // 0x060000C6  slot 65535  no body
    public Unity.Collections.NativeArray<T> AsArray();
    // 0x060000C7  slot 65535  no body
    public T[] ToArray();
    // 0x060000C8  slot 6  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x060000C9  slot 5  no body
    private virtual sealed System.Collections.Generic.IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator();
    // 0x1700001C
    public T Item { get; set; }
    // 0x1700001D
    public T Length { get; set; }
    // 0x1700001E
    public T IsCreated { get; set; }
  }
}

namespace Unity.Collections
{
  // token 0x02000035
  internal sealed class NativeListDebugView`1
  {
  }
}

namespace Unity.Collections
{
  // token 0x02000036
  public sealed struct NativeMultiHashMapIterator`1
  {
    // 0x040001F3
    TKey key;
    // 0x040001F4
    int NextEntryIndex;
    // 0x040001F5
    int EntryIndex;
  }
}

  // token 0x02000038
  public sealed struct Enumerator
  {
    // 0x040001F7
    Unity.Collections.NativeMultiHashMap<TKey, TValue> hashmap;
    // 0x040001F8
    TKey key;
    // 0x040001F9
    bool isFirst;
    // 0x040001FA
    TValue value;
    // 0x040001FB
    Unity.Collections.NativeMultiHashMapIterator<TKey> iterator;
    // 0x060000DA  slot 5  no body
    public virtual sealed void Dispose();
    // 0x060000DB  slot 6  no body
    public virtual sealed bool MoveNext();
    // 0x060000DC  slot 8  no body
    public virtual sealed void Reset();
    // 0x060000DD  slot 4  no body
    public virtual sealed TValue get_Current();
    // 0x060000DE  slot 7  no body
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x060000DF  slot 65535  no body
    public Enumerator<TKey, TValue> GetEnumerator();
    // 0x17000020
    public T Current { get; set; }
    // 0x17000021
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace Unity.Collections
{
  // token 0x02000037
  public sealed struct NativeMultiHashMap`2
  {
    // 0x040001F6
    Unity.Collections.LowLevel.Unsafe.UnsafeMultiHashMap<TKey, TValue> m_MultiHashMapData;
    // 0x060000CA  slot 65535  no body
    public void .ctor(int capacity, Unity.Collections.Allocator allocator);
    // 0x060000CB  slot 65535  no body
    private void .ctor(int capacity, Unity.Collections.Allocator allocator, int disposeSentinelStackDepth);
    // 0x060000CC  slot 65535  no body
    public int Count();
    // 0x060000CD  slot 65535  no body
    public void Clear();
    // 0x060000CE  slot 65535  no body
    public void Add(TKey key, TValue item);
    // 0x060000CF  slot 65535  no body
    public int Remove(TKey key);
    // 0x060000D0  slot 65535  no body
    public void Remove(Unity.Collections.NativeMultiHashMapIterator<TKey> it);
    // 0x060000D1  slot 65535  no body
    public bool TryGetFirstValue(TKey key, TValue item, Unity.Collections.NativeMultiHashMapIterator<TKey> it);
    // 0x060000D2  slot 65535  no body
    public bool TryGetNextValue(TValue item, Unity.Collections.NativeMultiHashMapIterator<TKey> it);
    // 0x060000D3  slot 65535  no body
    public int CountValuesForKey(TKey key);
    // 0x060000D4  slot 65535  no body
    public bool SetValue(TValue item, Unity.Collections.NativeMultiHashMapIterator<TKey> it);
    // 0x060000D5  slot 65535  no body
    public bool get_IsCreated();
    // 0x060000D6  slot 4  no body
    public virtual sealed void Dispose();
    // 0x060000D7  slot 65535  no body
    public Enumerator<TKey, TValue> GetValuesForKey(TKey key);
    // 0x060000D8  slot 5  no body
    private virtual sealed System.Collections.Generic.IEnumerator<Unity.Collections.LowLevel.Unsafe.KeyValue<TKey, TValue>> System.Collections.Generic.IEnumerable<Unity.Collections.LowLevel.Unsafe.KeyValue<TKey,TValue>>.GetEnumerator();
    // 0x060000D9  slot 6  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x1700001F
    public T IsCreated { get; set; }
  }
}

namespace Unity.Collections
{
  // token 0x02000039
  internal sealed class NativeMultiHashMapDebuggerTypeProxy`2
  {
  }
}

  // token 0x0200003B
  internal sealed struct DefaultComparer`1
  {
    // 0x060000EA  slot 4  no body
    public virtual sealed int Compare(T x, T y);
  }

namespace Unity.Collections
{
  // token 0x0200003A
  public sealed interface NativeSortExtension
  {
    // 0x060000E0  slot 65535  no body
    public static void Sort(Unity.Collections.NativeList<T> list);
    // 0x060000E1  slot 65535  no body
    public static void Sort(Unity.Collections.NativeList<T> list, U comp);
    // 0x060000E2  slot 65535  no body
    private static void IntroSort(void* array, int length, U comp);
    // 0x060000E3  slot 65535  no body
    private static void IntroSort(void* array, int lo, int hi, int depth, U comp);
    // 0x060000E4  slot 65535  no body
    private static void InsertionSort(void* array, int lo, int hi, U comp);
    // 0x060000E5  slot 65535  no body
    private static int Partition(void* array, int lo, int hi, U comp);
    // 0x060000E6  slot 65535  no body
    private static void HeapSort(void* array, int lo, int hi, U comp);
    // 0x060000E7  slot 65535  no body
    private static void Heapify(void* array, int i, int n, int lo, U comp);
    // 0x060000E8  slot 65535  no body
    private static void Swap(void* array, int lhs, int rhs);
    // 0x060000E9  slot 65535  no body
    private static void SwapIfGreaterWithItems(void* array, int lhs, int rhs, U comp);
  }
}

  // token 0x0200003D
  private sealed class _dlg_Hash64Long : System.MulticastDelegate
  {
    // 0x06000103  slot 65535  RVA 0x04B1D1D8
    public void .ctor(object object, System.IntPtr method);
    // 0x06000104  slot 13  RVA 0x04B1EF4C
    public virtual void Invoke(byte* input, byte* dest, long length, byte* secret, ulong result);
    // 0x06000105  slot 14  RVA 0x04B1F1D8
    public virtual System.IAsyncResult BeginInvoke(byte* input, byte* dest, long length, byte* secret, ulong result, System.AsyncCallback callback, object object);
    // 0x06000106  slot 15  RVA 0x04B1F2AC
    public virtual void EndInvoke(ulong result, System.IAsyncResult __result);
  }

  // token 0x0200003E
  private sealed class _dlg_Hash128Long : System.MulticastDelegate
  {
    // 0x06000107  slot 65535  RVA 0x04B1D238
    public void .ctor(object object, System.IntPtr method);
    // 0x06000108  slot 13  RVA 0x04B1EBC4
    public virtual void Invoke(byte* input, byte* dest, long length, byte* secret, Unity.Mathematics.uint4 result);
    // 0x06000109  slot 14  RVA 0x04B1EE50
    public virtual System.IAsyncResult BeginInvoke(byte* input, byte* dest, long length, byte* secret, Unity.Mathematics.uint4 result, System.AsyncCallback callback, object object);
    // 0x0600010A  slot 15  RVA 0x04B1EF24
    public virtual void EndInvoke(Unity.Mathematics.uint4 result, System.IAsyncResult __result);
  }

namespace Unity.Collections
{
  // token 0x0200003F
  public sealed class _mono_to_burst_Hash64Long_00000A39$PostfixBurstDelegate : System.MulticastDelegate
  {
    // 0x0600010B  slot 65535  RVA 0x04B1FB70
    public void .ctor(object arg, System.IntPtr arg);
    // 0x0600010C  slot 13  RVA 0x04B1FBD0
    public virtual void Invoke(byte* input, byte* dest, long length, byte* secret, ulong result);
    // 0x0600010D  slot 14  RVA 0x04B1FE5C
    public virtual System.IAsyncResult BeginInvoke(byte* input, byte* dest, long length, byte* secret, ulong result, System.AsyncCallback arg, object arg);
    // 0x0600010E  slot 15  RVA 0x04B1FF30
    public virtual void EndInvoke(System.IAsyncResult arg);
  }
}

namespace Unity.Collections
{
  // token 0x02000040
  internal sealed interface _mono_to_burst_Hash64Long_00000A39$BurstDirectCall
  {
    // 0x040001FF
    System.IntPtr Pointer;
    // 0x04000200
    System.IntPtr DeferredCompilation;
    // 0x0600010F  slot 65535  RVA 0x04B1F908
    private static void GetFunctionPointerDiscard(System.IntPtr arg);
    // 0x06000110  slot 65535  RVA 0x04B1FA08
    private static System.IntPtr GetFunctionPointer();
    // 0x06000111  slot 65535  RVA 0x04B1FA70
    public static void Constructor();
    // 0x06000112  slot 65535  RVA 0x04B18D9C
    public static void Initialize();
    // 0x06000113  slot 65535  RVA 0x04B1FB6C
    private static void .cctor();
    // 0x06000114  slot 65535  RVA 0x04B1D298
    public static void Invoke(byte* input, byte* dest, long length, byte* secret, ulong result);
  }
}

namespace Unity.Collections
{
  // token 0x02000041
  public sealed class _mono_to_burst_Hash128Long_00000A3B$PostfixBurstDelegate : System.MulticastDelegate
  {
    // 0x06000115  slot 65535  RVA 0x04B1F53C
    public void .ctor(object arg, System.IntPtr arg);
    // 0x06000116  slot 13  RVA 0x04B1F59C
    public virtual void Invoke(byte* input, byte* dest, long length, byte* secret, Unity.Mathematics.uint4 result);
    // 0x06000117  slot 14  RVA 0x04B1F828
    public virtual System.IAsyncResult BeginInvoke(byte* input, byte* dest, long length, byte* secret, Unity.Mathematics.uint4 result, System.AsyncCallback arg, object arg);
    // 0x06000118  slot 15  RVA 0x04B1F8FC
    public virtual void EndInvoke(System.IAsyncResult arg);
  }
}

namespace Unity.Collections
{
  // token 0x02000042
  internal sealed interface _mono_to_burst_Hash128Long_00000A3B$BurstDirectCall
  {
    // 0x04000201
    System.IntPtr Pointer;
    // 0x04000202
    System.IntPtr DeferredCompilation;
    // 0x06000119  slot 65535  RVA 0x04B1F2D4
    private static void GetFunctionPointerDiscard(System.IntPtr arg);
    // 0x0600011A  slot 65535  RVA 0x04B1F3D4
    private static System.IntPtr GetFunctionPointer();
    // 0x0600011B  slot 65535  RVA 0x04B1F43C
    public static void Constructor();
    // 0x0600011C  slot 65535  RVA 0x04B18DA0
    public static void Initialize();
    // 0x0600011D  slot 65535  RVA 0x04B1F538
    private static void .cctor();
    // 0x0600011E  slot 65535  RVA 0x04B1D404
    public static void Invoke(byte* input, byte* dest, long length, byte* secret, Unity.Mathematics.uint4 result);
  }
}

namespace Unity.Collections
{
  // token 0x0200003C
  public sealed interface xxHash3
  {
    // 0x040001FC
    bool _initialized;
    // 0x040001FD
    _dlg_Hash64Long _bfp_Hash64Long;
    // 0x040001FE
    _dlg_Hash128Long _bfp_Hash128Long;
    // 0x060000EB  slot 65535  RVA 0x04B1C60C
    internal static void Avx2HashLongInternalLoop(ulong* acc, byte* input, byte* dest, long length, byte* secret, int isHash64);
    // 0x060000EC  slot 65535  RVA 0x04B1C8C4
    internal static void Avx2ScrambleAcc(ulong* acc, byte* secret);
    // 0x060000ED  slot 65535  RVA 0x04B1C7E0
    internal static void Avx2Accumulate(ulong* acc, byte* input, byte* dest, byte* secret, long nbStripes, int isHash64);
    // 0x060000EE  slot 65535  RVA 0x04B1CC70
    internal static void Avx2Accumulate512(ulong* acc, byte* input, byte* dest, byte* secret);
    // 0x060000EF  slot 65535  RVA 0x04B1D028
    private static void .cctor();
    // 0x060000F0  slot 65535  RVA 0x04B1C4EC
    private static void _mono_to_burst_Hash64Long(byte* input, byte* dest, long length, byte* secret, ulong result);
    // 0x060000F1  slot 65535  RVA 0x04B1C57C
    private static void _mono_to_burst_Hash128Long(byte* input, byte* dest, long length, byte* secret, Unity.Mathematics.uint4 result);
    // 0x060000F2  slot 65535  RVA 0x04B1D570
    private static void _Hash64Long(byte* input, byte* dest, long length, byte* secret, ulong result);
    // 0x060000F3  slot 65535  RVA 0x04B1DB70
    private static void _Hash128Long(byte* input, byte* dest, long length, byte* secret, Unity.Mathematics.uint4 result);
    // 0x060000F4  slot 65535  RVA 0x04B1DD3C
    internal static Unity.Mathematics.uint4 ToUint4(ulong ul0, ulong ul1);
    // 0x060000F5  slot 65535  RVA 0x04B1DD40
    private static ulong Read64LE(void* addr);
    // 0x060000F6  slot 65535  RVA 0x04B1DD48
    private static void Write64LE(void* addr, ulong value);
    // 0x060000F7  slot 65535  RVA 0x04B1DD50
    private static ulong Mul32To64(uint x, uint y);
    // 0x060000F8  slot 65535  RVA 0x04B1DD58
    private static ulong XorShift64(ulong v64, int shift);
    // 0x060000F9  slot 65535  RVA 0x04B1DD64
    private static ulong Mul128Fold64(ulong lhs, ulong rhs);
    // 0x060000FA  slot 65535  RVA 0x04B1DD94
    private static ulong Avalanche(ulong h64);
    // 0x060000FB  slot 65535  RVA 0x04B1DE0C
    private static ulong Mix2Acc(ulong acc0, ulong acc1, byte* secret);
    // 0x060000FC  slot 65535  RVA 0x04B1D8F0
    internal static ulong MergeAcc(ulong* acc, byte* secret, ulong start);
    // 0x060000FD  slot 65535  RVA 0x04B1D71C
    private static void DefaultHashLongInternalLoop(ulong* acc, byte* input, byte* dest, long length, byte* secret, int isHash64);
    // 0x060000FE  slot 65535  RVA 0x04B1DEA4
    internal static void DefaultAccumulate(ulong* acc, byte* input, byte* dest, byte* secret, long nbStripes, int isHash64);
    // 0x060000FF  slot 65535  RVA 0x04B1E01C
    internal static void DefaultAccumulate512(ulong* acc, byte* input, byte* dest, byte* secret, int isHash64);
    // 0x06000100  slot 65535  RVA 0x04B1DF7C
    internal static void DefaultScrambleAcc(ulong* acc, byte* secret);
    // 0x06000101  slot 65535  RVA 0x04B1E11C
    public static void _mono_to_burst_Hash64Long$BurstManaged(byte* input, byte* dest, long length, byte* secret, ulong result);
    // 0x06000102  slot 65535  RVA 0x04B1E1AC
    public static void _mono_to_burst_Hash128Long$BurstManaged(byte* input, byte* dest, long length, byte* secret, Unity.Mathematics.uint4 result);
  }
}

namespace Unity.Collections.LowLevel.Unsafe
{
  // token 0x02000043
  public sealed interface NativeListUnsafeUtility
  {
    // 0x0600011F  slot 65535  no body
    public static void* GetUnsafePtr(Unity.Collections.NativeList<T> list);
  }
}

  // token 0x02000045
  public sealed struct <firstFreeTLS>e__FixedBuffer
  {
    // 0x0400020C
    int FixedElementField;
  }

namespace Unity.Collections.LowLevel.Unsafe
{
  // token 0x02000044
  internal sealed struct UnsafeHashMapData
  {
    // 0x04000203
    byte* values;
    // 0x04000204
    byte* keys;
    // 0x04000205
    byte* next;
    // 0x04000206
    byte* buckets;
    // 0x04000207
    int keyCapacity;
    // 0x04000208
    int bucketCapacityMask;
    // 0x04000209
    int allocatedIndexLength;
    // 0x0400020A
    <firstFreeTLS>e__FixedBuffer firstFreeTLS;
    // 0x0400020B
    int IntsPerCacheLine;
    // 0x06000120  slot 65535  RVA 0x04B1BE50
    internal static int GetBucketSize(int capacity);
    // 0x06000121  slot 65535  RVA 0x04B1BE58
    internal static int GrowCapacity(int capacity);
    // 0x06000122  slot 65535  no body
    internal static void AllocateHashMap(int length, int bucketLength, Unity.Collections.Allocator label, Unity.Collections.LowLevel.Unsafe.UnsafeHashMapData* outBuf);
    // 0x06000123  slot 65535  no body
    internal static void ReallocateHashMap(Unity.Collections.LowLevel.Unsafe.UnsafeHashMapData* data, int newCapacity, int newBucketCapacity, Unity.Collections.Allocator label);
    // 0x06000124  slot 65535  RVA 0x04B1BE68
    internal static void DeallocateHashMap(Unity.Collections.LowLevel.Unsafe.UnsafeHashMapData* data, Unity.Collections.Allocator allocator);
    // 0x06000125  slot 65535  no body
    internal static int CalculateDataSize(int length, int bucketLength, int keyOffset, int nextOffset, int bucketOffset);
    // 0x06000126  slot 65535  RVA 0x04B1BEF0
    internal static int GetCount(Unity.Collections.LowLevel.Unsafe.UnsafeHashMapData* data);
    // 0x06000127  slot 65535  RVA 0x04B1BF5C
    internal static bool MoveNext(Unity.Collections.LowLevel.Unsafe.UnsafeHashMapData* data, int bucketIndex, int nextIndex, int index);
  }
}

namespace Unity.Collections.LowLevel.Unsafe
{
  // token 0x02000046
  internal sealed struct UnsafeHashMapBase`2
  {
    // 0x06000128  slot 65535  no body
    internal static void Clear(Unity.Collections.LowLevel.Unsafe.UnsafeHashMapData* data);
    // 0x06000129  slot 65535  no body
    internal static bool TryAdd(Unity.Collections.LowLevel.Unsafe.UnsafeHashMapData* data, TKey key, TValue item, bool isMultiHashMap, Unity.Collections.Allocator allocation);
    // 0x0600012A  slot 65535  no body
    internal static int Remove(Unity.Collections.LowLevel.Unsafe.UnsafeHashMapData* data, TKey key, bool isMultiHashMap);
    // 0x0600012B  slot 65535  no body
    internal static void Remove(Unity.Collections.LowLevel.Unsafe.UnsafeHashMapData* data, Unity.Collections.NativeMultiHashMapIterator<TKey> it);
    // 0x0600012C  slot 65535  no body
    internal static bool TryGetFirstValueAtomic(Unity.Collections.LowLevel.Unsafe.UnsafeHashMapData* data, TKey key, TValue item, Unity.Collections.NativeMultiHashMapIterator<TKey> it);
    // 0x0600012D  slot 65535  no body
    internal static bool TryGetNextValueAtomic(Unity.Collections.LowLevel.Unsafe.UnsafeHashMapData* data, TValue item, Unity.Collections.NativeMultiHashMapIterator<TKey> it);
    // 0x0600012E  slot 65535  no body
    internal static bool SetValue(Unity.Collections.LowLevel.Unsafe.UnsafeHashMapData* data, Unity.Collections.NativeMultiHashMapIterator<TKey> it, TValue item);
  }
}

namespace Unity.Collections.LowLevel.Unsafe
{
  // token 0x02000047
  public sealed struct KeyValue`2
  {
    // 0x0400020D
    Unity.Collections.LowLevel.Unsafe.UnsafeHashMapData* m_Buffer;
    // 0x0400020E
    int m_Index;
    // 0x0400020F
    int m_Next;
    // 0x0600012F  slot 65535  no body
    public TValue get_Value();
    // 0x17000022
    public T Value { get; set; }
  }
}

namespace Unity.Collections.LowLevel.Unsafe
{
  // token 0x02000048
  internal sealed struct UnsafeHashMapDataEnumerator
  {
    // 0x04000210
    Unity.Collections.LowLevel.Unsafe.UnsafeHashMapData* m_Buffer;
    // 0x04000211
    int m_Index;
    // 0x04000212
    int m_BucketIndex;
    // 0x04000213
    int m_NextIndex;
    // 0x06000130  slot 65535  RVA 0x04B1BFF4
    internal void .ctor(Unity.Collections.LowLevel.Unsafe.UnsafeHashMapData* data);
    // 0x06000131  slot 65535  RVA 0x04B1C00C
    internal bool MoveNext();
    // 0x06000132  slot 65535  RVA 0x04B1C024
    internal void Reset();
    // 0x06000133  slot 65535  no body
    internal Unity.Collections.LowLevel.Unsafe.KeyValue<TKey, TValue> GetCurrent();
  }
}

namespace Unity.Collections.LowLevel.Unsafe
{
  // token 0x02000049
  public sealed struct UnsafeHashMap`2
  {
    // 0x04000214
    Unity.Collections.LowLevel.Unsafe.UnsafeHashMapData* m_Buffer;
    // 0x04000215
    Unity.Collections.Allocator m_AllocatorLabel;
    // 0x06000134  slot 65535  no body
    public void .ctor(int capacity, Unity.Collections.Allocator allocator);
    // 0x06000135  slot 65535  no body
    public int Count();
    // 0x06000136  slot 65535  no body
    public void Clear();
    // 0x06000137  slot 65535  no body
    public bool TryAdd(TKey key, TValue item);
    // 0x06000138  slot 65535  no body
    public bool Remove(TKey key);
    // 0x06000139  slot 65535  no body
    public bool TryGetValue(TKey key, TValue item);
    // 0x0600013A  slot 65535  no body
    public bool get_IsCreated();
    // 0x0600013B  slot 4  no body
    public virtual sealed void Dispose();
    // 0x0600013C  slot 5  no body
    private virtual sealed System.Collections.Generic.IEnumerator<Unity.Collections.LowLevel.Unsafe.KeyValue<TKey, TValue>> System.Collections.Generic.IEnumerable<Unity.Collections.LowLevel.Unsafe.KeyValue<TKey,TValue>>.GetEnumerator();
    // 0x0600013D  slot 6  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x17000023
    public T IsCreated { get; set; }
  }
}

namespace Unity.Collections.LowLevel.Unsafe
{
  // token 0x0200004A
  internal sealed class UnsafeHashMapDebuggerTypeProxy`2
  {
  }
}

namespace Unity.Collections.LowLevel.Unsafe
{
  // token 0x0200004B
  public sealed struct UnsafeList
  {
    // 0x04000216
    void* Ptr;
    // 0x04000217
    int Length;
    // 0x04000218
    int Capacity;
    // 0x04000219
    AllocatorHandle Allocator;
    // 0x0600013E  slot 65535  RVA 0x04B1C038
    public static Unity.Collections.LowLevel.Unsafe.UnsafeList* Create(int sizeOf, int alignOf, int initialCapacity, Unity.Collections.Allocator allocator, Unity.Collections.NativeArrayOptions options);
    // 0x0600013F  slot 65535  RVA 0x04B1C1A0
    public static void Destroy(Unity.Collections.LowLevel.Unsafe.UnsafeList* listData);
    // 0x06000140  slot 4  RVA 0x04B1C234
    public virtual sealed void Dispose();
    // 0x06000141  slot 65535  RVA 0x04B1C2C8
    public void Clear();
    // 0x06000142  slot 65535  RVA 0x04B1C2D0
    public void Resize(int sizeOf, int alignOf, int length, Unity.Collections.NativeArrayOptions options);
    // 0x06000143  slot 65535  no body
    public void Resize(int length, Unity.Collections.NativeArrayOptions options);
    // 0x06000144  slot 65535  RVA 0x04B1C368
    private void Realloc(int sizeOf, int alignOf, int capacity);
    // 0x06000145  slot 65535  RVA 0x04B1C160
    private void SetCapacity(int sizeOf, int alignOf, int capacity);
    // 0x06000146  slot 65535  no body
    public void AddNoResize(T value);
    // 0x06000147  slot 65535  no body
    public void Add(T value);
    // 0x06000148  slot 65535  RVA 0x04B1C480
    private void RemoveRangeWithBeginEnd(int sizeOf, int begin, int end);
    // 0x06000149  slot 65535  no body
    public void RemoveAt(int index);
    // 0x0600014A  slot 65535  no body
    public void RemoveRangeWithBeginEnd(int begin, int end);
  }
}

namespace Unity.Collections.LowLevel.Unsafe
{
  // token 0x0200004C
  public sealed struct UnsafeMultiHashMap`2
  {
    // 0x0400021A
    Unity.Collections.LowLevel.Unsafe.UnsafeHashMapData* m_Buffer;
    // 0x0400021B
    Unity.Collections.Allocator m_AllocatorLabel;
    // 0x0600014B  slot 65535  no body
    public void .ctor(int capacity, Unity.Collections.Allocator allocator);
    // 0x0600014C  slot 65535  no body
    public int Count();
    // 0x0600014D  slot 65535  no body
    public void Clear();
    // 0x0600014E  slot 65535  no body
    public void Add(TKey key, TValue item);
    // 0x0600014F  slot 65535  no body
    public int Remove(TKey key);
    // 0x06000150  slot 65535  no body
    public void Remove(Unity.Collections.NativeMultiHashMapIterator<TKey> it);
    // 0x06000151  slot 65535  no body
    public bool TryGetFirstValue(TKey key, TValue item, Unity.Collections.NativeMultiHashMapIterator<TKey> it);
    // 0x06000152  slot 65535  no body
    public bool TryGetNextValue(TValue item, Unity.Collections.NativeMultiHashMapIterator<TKey> it);
    // 0x06000153  slot 65535  no body
    public bool SetValue(TValue item, Unity.Collections.NativeMultiHashMapIterator<TKey> it);
    // 0x06000154  slot 65535  no body
    public bool get_IsCreated();
    // 0x06000155  slot 4  no body
    public virtual sealed void Dispose();
    // 0x06000156  slot 5  no body
    private virtual sealed System.Collections.Generic.IEnumerator<Unity.Collections.LowLevel.Unsafe.KeyValue<TKey, TValue>> System.Collections.Generic.IEnumerable<Unity.Collections.LowLevel.Unsafe.KeyValue<TKey,TValue>>.GetEnumerator();
    // 0x06000157  slot 6  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x17000024
    public T IsCreated { get; set; }
  }
}

namespace Unity.Collections.LowLevel.Unsafe
{
  // token 0x0200004D
  internal sealed class UnsafeMultiHashMapDebuggerTypeProxy`2
  {
  }
}

  // token 0x0200004E
  internal sealed interface $BurstDirectCallInitializer
  {
    // 0x06000158  slot 65535  RVA 0x04B18CB0
    private static void Initialize();
  }