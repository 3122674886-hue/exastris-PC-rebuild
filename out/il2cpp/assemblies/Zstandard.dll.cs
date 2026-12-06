// Zstandard.dll (7 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace Zstandard.Net
{
  // token 0x02000002
  public sealed class ZstandardDictionary
  {
    // 0x04000001
    byte[] dictionary;
    // 0x04000002
    System.IntPtr ddict;
    // 0x04000003
    System.Collections.Generic.Dictionary<int, System.IntPtr> cdicts;
    // 0x04000004
    object lockObject;
    // 0x04000005
    bool isDisposed;
    // 0x06000001  slot 65535  RVA 0x04F26E24
    public void .ctor(byte[] dictionary);
    // 0x06000002  slot 65535  RVA 0x04F26EDC
    public void .ctor(string dictionaryPath);
    // 0x06000003  slot 65535  RVA 0x04F26FA0
    public void .ctor(System.IO.Stream dictionaryStream);
    // 0x06000004  slot 1  RVA 0x04F27198
    protected virtual void Finalize();
    // 0x06000005  slot 4  RVA 0x04F273C4
    public virtual sealed void Dispose();
    // 0x06000006  slot 65535  RVA 0x04F27204
    private void Dispose(bool dispose);
    // 0x06000007  slot 65535  RVA 0x04F27534
    internal System.IntPtr GetCompressionDictionary(int compressionLevel);
    // 0x06000008  slot 65535  RVA 0x04F27830
    internal System.IntPtr GetDecompressionDictionary();
    // 0x06000009  slot 65535  RVA 0x04F276F4
    private System.IntPtr CreateCompressionDictionary(int compressionLevel);
    // 0x0600000A  slot 65535  RVA 0x04F2799C
    private System.IntPtr CreateDecompressionDictionary();
  }
}

  // token 0x02000004
  public sealed struct Buffer
  {
    // 0x04000008
    System.IntPtr Data;
    // 0x04000009
    System.UIntPtr Size;
    // 0x0400000A
    System.UIntPtr Position;
  }

  // token 0x02000005
  public sealed enum ZSTD_format_e
  {
    // 0x0400000B
    int value__;
    // 0x0400000C
    ZSTD_format_e ZSTD_f_zstd1;
    // 0x0400000D
    ZSTD_format_e ZSTD_f_zstd1_magicless;
  }

namespace Zstandard.Net
{
  // token 0x02000003
  internal sealed interface ZstandardInterop
  {
    // 0x04000006
    uint ZSTD_MAGICNUMBER;
    // 0x04000007
    string DllName;
    // 0x0600000B  slot 65535  RVA 0x04F27BEC
    public static void ThrowIfError(System.UIntPtr code);
    // 0x0600000C  slot 65535  RVA 0x04F27DA4
    public static uint ZSTD_versionNumber();
    // 0x0600000D  slot 65535  RVA 0x04F27E18
    public static int ZSTD_maxCLevel();
    // 0x0600000E  slot 65535  RVA 0x04F27E8C
    public static System.IntPtr ZSTD_createCStream();
    // 0x0600000F  slot 65535  RVA 0x04F27F00
    public static System.UIntPtr ZSTD_initCStream(System.IntPtr zcs, int compressionLevel);
    // 0x06000010  slot 65535  RVA 0x04F27F90
    public static System.UIntPtr ZSTD_freeCStream(System.IntPtr zcs);
    // 0x06000011  slot 65535  RVA 0x04F28010
    public static System.UIntPtr ZSTD_CStreamInSize();
    // 0x06000012  slot 65535  RVA 0x04F28084
    public static System.UIntPtr ZSTD_CStreamOutSize();
    // 0x06000013  slot 65535  RVA 0x04F280F8
    public static System.UIntPtr ZSTD_compressStream(System.IntPtr zcs, Buffer outputBuffer, Buffer inputBuffer);
    // 0x06000014  slot 65535  RVA 0x04F27AC8
    public static System.IntPtr ZSTD_createCDict(System.IntPtr dictBuffer, System.UIntPtr dictSize, int compressionLevel);
    // 0x06000015  slot 65535  RVA 0x04F274B4
    public static System.UIntPtr ZSTD_freeCDict(System.IntPtr cdict);
    // 0x06000016  slot 65535  RVA 0x04F28190
    public static System.UIntPtr ZSTD_initCStream_usingCDict(System.IntPtr zcs, System.IntPtr cdict);
    // 0x06000017  slot 65535  RVA 0x04F28220
    public static System.IntPtr ZSTD_createDStream();
    // 0x06000018  slot 65535  RVA 0x04F28294
    public static System.UIntPtr ZSTD_initDStream(System.IntPtr zds);
    // 0x06000019  slot 65535  RVA 0x04F28314
    public static System.UIntPtr ZSTD_freeDStream(System.IntPtr zds);
    // 0x0600001A  slot 65535  RVA 0x04F28394
    public static System.UIntPtr ZSTD_DStreamInSize();
    // 0x0600001B  slot 65535  RVA 0x04F28408
    public static System.UIntPtr ZSTD_DStreamOutSize();
    // 0x0600001C  slot 65535  RVA 0x04F2847C
    public static System.UIntPtr ZSTD_decompressStream(System.IntPtr zds, Buffer outputBuffer, Buffer inputBuffer);
    // 0x0600001D  slot 65535  RVA 0x04F27B60
    public static System.IntPtr ZSTD_createDDict(System.IntPtr dictBuffer, System.UIntPtr dictSize);
    // 0x0600001E  slot 65535  RVA 0x04F27434
    public static System.UIntPtr ZSTD_freeDDict(System.IntPtr ddict);
    // 0x0600001F  slot 65535  RVA 0x04F28514
    public static System.UIntPtr ZSTD_initDStream_usingDDict(System.IntPtr zds, System.IntPtr ddict);
    // 0x06000020  slot 65535  RVA 0x04F285A4
    public static System.UIntPtr ZSTD_flushStream(System.IntPtr zcs, Buffer outputBuffer);
    // 0x06000021  slot 65535  RVA 0x04F28630
    public static System.UIntPtr ZSTD_endStream(System.IntPtr zcs, Buffer outputBuffer);
    // 0x06000022  slot 65535  RVA 0x04F27C9C
    internal static bool ZSTD_isError(System.UIntPtr code);
    // 0x06000023  slot 65535  RVA 0x04F27D24
    private static System.IntPtr ZSTD_getErrorName(System.UIntPtr code);
    // 0x06000024  slot 65535  RVA 0x04F286C0
    public static System.UIntPtr ZSTD_DCtx_setFormat(System.IntPtr zds, ZSTD_format_e format);
  }
}

  // token 0x02000007
  private sealed class ProcessStreamAction : System.MulticastDelegate
  {
    // 0x0600003E  slot 65535  RVA 0x04F28F54
    public void .ctor(object object, System.IntPtr method);
    // 0x0600003F  slot 13  RVA 0x04F29A40
    public virtual System.UIntPtr Invoke(System.IntPtr zstream, Buffer buffer);
    // 0x06000040  slot 14  RVA 0x04F29C88
    public virtual System.IAsyncResult BeginInvoke(System.IntPtr zstream, Buffer buffer, System.AsyncCallback callback, object object);
    // 0x06000041  slot 15  RVA 0x04F29D40
    public virtual System.UIntPtr EndInvoke(Buffer buffer, System.IAsyncResult result);
  }

namespace Zstandard.Net
{
  // token 0x02000006
  public class ZstandardStream : System.IO.Stream
  {
    // 0x0400000E
    uint MAGICNUMBER;
    // 0x0400000F
    System.IO.Stream stream;
    // 0x04000010
    System.IO.Compression.CompressionMode mode;
    // 0x04000011
    bool leaveOpen;
    // 0x04000012
    bool isClosed;
    // 0x04000013
    bool isDisposed;
    // 0x04000014
    bool isInitialized;
    // 0x04000015
    System.IntPtr zstream;
    // 0x04000016
    uint zstreamInputSize;
    // 0x04000017
    uint zstreamOutputSize;
    // 0x04000018
    byte[] data;
    // 0x04000019
    bool dataDepleted;
    // 0x0400001A
    bool dataSkipRead;
    // 0x0400001B
    bool magicless;
    // 0x0400001C
    int dataPosition;
    // 0x0400001D
    int dataSize;
    // 0x0400001E
    Buffer outputBuffer;
    // 0x0400001F
    Buffer inputBuffer;
    // 0x04000020
    System.Buffers.ArrayPool<byte> arrayPool;
    // 0x04000021
    int <CompressionLevel>k__BackingField;
    // 0x04000022
    Zstandard.Net.ZstandardDictionary <CompressionDictionary>k__BackingField;
    // 0x06000025  slot 65535  RVA 0x04F28750
    public void .ctor(System.IO.Stream stream, System.IO.Compression.CompressionMode mode, bool leaveOpen);
    // 0x06000026  slot 65535  RVA 0x04F289A4
    public void .ctor(System.IO.Stream stream, int compressionLevel, bool leaveOpen);
    // 0x06000027  slot 65535  RVA 0x04F289D4
    public static System.Version get_Version();
    // 0x06000028  slot 65535  RVA 0x04F28A98
    public static int get_MaxCompressionLevel();
    // 0x06000029  slot 65535  RVA 0x04F28A9C
    public bool get_Magicless();
    // 0x0600002A  slot 65535  RVA 0x04F28AA4
    public void set_Magicless(bool value);
    // 0x0600002B  slot 65535  RVA 0x04F28AFC
    public int get_CompressionLevel();
    // 0x0600002C  slot 65535  RVA 0x04F28B04
    public void set_CompressionLevel(int value);
    // 0x0600002D  slot 65535  RVA 0x04F28B0C
    public Zstandard.Net.ZstandardDictionary get_CompressionDictionary();
    // 0x0600002E  slot 65535  RVA 0x04F28B14
    public void set_CompressionDictionary(Zstandard.Net.ZstandardDictionary value);
    // 0x0600002F  slot 7  RVA 0x04F28B1C
    public virtual bool get_CanRead();
    // 0x06000030  slot 9  RVA 0x04F28B68
    public virtual bool get_CanWrite();
    // 0x06000031  slot 8  RVA 0x04F28BB4
    public virtual bool get_CanSeek();
    // 0x06000032  slot 10  RVA 0x04F28BBC
    public virtual long get_Length();
    // 0x06000033  slot 11  RVA 0x04F28BFC
    public virtual long get_Position();
    // 0x06000034  slot 12  RVA 0x04F28C3C
    public virtual void set_Position(long value);
    // 0x06000035  slot 19  RVA 0x04F28C7C
    protected virtual void Dispose(bool disposing);
    // 0x06000036  slot 18  RVA 0x04F28EA4
    public virtual void Close();
    // 0x06000037  slot 65535  RVA 0x04F28CEC
    private void ReleaseResources(bool flushStream);
    // 0x06000038  slot 20  RVA 0x04F29164
    public virtual void Flush();
    // 0x06000039  slot 30  RVA 0x04F29210
    public virtual int Read(byte[] buffer, int offset, int count);
    // 0x0600003A  slot 32  RVA 0x04F29658
    public virtual void Write(byte[] buffer, int offset, int count);
    // 0x0600003B  slot 28  RVA 0x04F299C0
    public virtual long Seek(long offset, System.IO.SeekOrigin origin);
    // 0x0600003C  slot 29  RVA 0x04F29A00
    public virtual void SetLength(long value);
    // 0x0600003D  slot 65535  RVA 0x04F28FB4
    private void ProcessStream(ProcessStreamAction outputAction);
    // 0x17000001
    public T Version { get; set; }
    // 0x17000002
    public T MaxCompressionLevel { get; set; }
    // 0x17000003
    public T Magicless { get; set; }
    // 0x17000004
    public T CompressionLevel { get; set; }
    // 0x17000005
    public T CompressionDictionary { get; set; }
    // 0x17000006
    public T CanRead { get; set; }
    // 0x17000007
    public T CanWrite { get; set; }
    // 0x17000008
    public TProcessor CanSeek { get; set; }
    // 0x17000009
    public ArrayType Length { get; set; }
    // 0x1700000A
    public FieldType Position { get; set; }
  }
}