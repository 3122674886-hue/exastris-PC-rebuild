// System.Runtime.CompilerServices.Unsafe.dll (3 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace System.Runtime.CompilerServices
{
  // token 0x02000002
  public sealed interface Unsafe
  {
    // 0x06000001  slot 65535  no body
    public static T Read(void* source);
    // 0x06000002  slot 65535  no body
    public static T ReadUnaligned(byte source);
    // 0x06000003  slot 65535  no body
    public static void WriteUnaligned(byte destination, T value);
    // 0x06000004  slot 65535  no body
    public static void* AsPointer(T value);
    // 0x06000005  slot 65535  no body
    public static int SizeOf();
    // 0x06000006  slot 65535  RVA 0x04F4C7FC
    public static void CopyBlock(byte destination, byte source, uint byteCount);
    // 0x06000007  slot 65535  RVA 0x04F4C804
    public static void InitBlockUnaligned(void* startAddress, byte value, uint byteCount);
    // 0x06000008  slot 65535  RVA 0x04F4C80C
    public static void InitBlockUnaligned(byte startAddress, byte value, uint byteCount);
    // 0x06000009  slot 65535  no body
    public static T As(object o);
    // 0x0600000A  slot 65535  no body
    public static T AsRef(void* source);
    // 0x0600000B  slot 65535  no body
    public static TTo As(TFrom source);
    // 0x0600000C  slot 65535  no body
    public static T Add(T source, int elementOffset);
    // 0x0600000D  slot 65535  no body
    public static T Add(T source, System.IntPtr elementOffset);
    // 0x0600000E  slot 65535  no body
    public static T AddByteOffset(T source, System.IntPtr byteOffset);
    // 0x0600000F  slot 65535  no body
    public static System.IntPtr ByteOffset(T origin, T target);
    // 0x06000010  slot 65535  no body
    public static bool AreSame(T left, T right);
  }
}

namespace System.Runtime.Versioning
{
  // token 0x02000003
  internal sealed class NonVersionableAttribute : System.Attribute
  {
    // 0x06000011  slot 65535  RVA 0x04F4C7F4
    public void .ctor();
  }
}