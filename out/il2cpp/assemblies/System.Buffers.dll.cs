// System.Buffers.dll (9 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace FxResources.System.Buffers
{
  // token 0x02000002
  internal sealed interface SR
  {
  }
}

namespace System
{
  // token 0x02000003
  internal sealed interface SR
  {
    // 0x04000001
    System.Resources.ResourceManager s_resourceManager;
    // 0x06000001  slot 65535  RVA 0x04F47B0C
    private static System.Resources.ResourceManager get_ResourceManager();
    // 0x06000002  slot 65535  RVA 0x04F47C24
    internal static string GetResourceString(string resourceKey, string defaultString);
    // 0x06000003  slot 65535  RVA 0x04F47D18
    internal static string get_ArgumentException_BufferNotFromPool();
    // 0x06000004  slot 65535  RVA 0x04F47BAC
    internal static System.Type get_ResourceType();
    // 0x17000001
    public T ResourceManager { get; set; }
    // 0x17000002
    public T ArgumentException_BufferNotFromPool { get; set; }
    // 0x17000003
    public T ResourceType { get; set; }
  }
}

namespace System.Buffers
{
  // token 0x02000004
  public interface ArrayPool`1
  {
    // 0x04000002
    System.Buffers.ArrayPool<T> s_sharedInstance;
    // 0x06000005  slot 65535  no body
    public static System.Buffers.ArrayPool<T> get_Shared();
    // 0x06000006  slot 65535  no body
    private static System.Buffers.ArrayPool<T> EnsureSharedCreated();
    // 0x06000007  slot 65535  no body
    public static System.Buffers.ArrayPool<T> Create();
    // 0x06000008  slot 4  no body
    public virtual T[] Rent(int minimumLength);
    // 0x06000009  slot 5  no body
    public virtual void Return(T[] array, bool clearArray);
    // 0x0600000A  slot 65535  no body
    protected void .ctor();
    // 0x17000004
    public T Shared { get; set; }
  }
}

  // token 0x02000006
  internal sealed enum BufferAllocatedReason
  {
    // 0x04000004
    int value__;
    // 0x04000005
    BufferAllocatedReason Pooled;
    // 0x04000006
    BufferAllocatedReason OverMaximumSize;
    // 0x04000007
    BufferAllocatedReason PoolExhausted;
  }

namespace System.Buffers
{
  // token 0x02000005
  internal sealed class ArrayPoolEventSource : System.Diagnostics.Tracing.EventSource
  {
    // 0x04000003
    System.Buffers.ArrayPoolEventSource Log;
    // 0x0600000B  slot 65535  RVA 0x04F47A40
    internal void BufferRented(int bufferId, int bufferSize, int poolId, int bucketId);
    // 0x0600000C  slot 65535  RVA 0x04F47A44
    internal void BufferAllocated(int bufferId, int bufferSize, int poolId, int bucketId, BufferAllocatedReason reason);
    // 0x0600000D  slot 65535  RVA 0x04F47A48
    internal void BufferReturned(int bufferId, int bufferSize, int poolId);
    // 0x0600000E  slot 65535  RVA 0x04F47A4C
    public void .ctor();
    // 0x0600000F  slot 65535  RVA 0x04F47AB0
    private static void .cctor();
  }
}

  // token 0x02000008
  private sealed class Bucket
  {
    // 0x0400000A
    int _bufferLength;
    // 0x0400000B
    T[][] _buffers;
    // 0x0400000C
    int _poolId;
    // 0x0400000D
    System.Threading.SpinLock _lock;
    // 0x0400000E
    int _index;
    // 0x06000015  slot 65535  no body
    internal void .ctor(int bufferLength, int numberOfBuffers, int poolId);
    // 0x06000016  slot 65535  no body
    internal int get_Id();
    // 0x06000017  slot 65535  no body
    internal T[] Rent();
    // 0x06000018  slot 65535  no body
    internal void Return(T[] array);
    // 0x17000006
    public T Id { get; set; }
  }

namespace System.Buffers
{
  // token 0x02000007
  internal sealed class DefaultArrayPool`1 : System.Buffers.ArrayPool<T>
  {
    // 0x04000008
    T[] s_emptyArray;
    // 0x04000009
    Bucket<T>[] _buckets;
    // 0x06000010  slot 65535  no body
    internal void .ctor();
    // 0x06000011  slot 65535  no body
    internal void .ctor(int maxArrayLength, int maxArraysPerBucket);
    // 0x06000012  slot 65535  no body
    private int get_Id();
    // 0x06000013  slot 4  no body
    public virtual T[] Rent(int minimumLength);
    // 0x06000014  slot 5  no body
    public virtual void Return(T[] array, bool clearArray);
    // 0x17000005
    public T Id { get; set; }
  }
}

namespace System.Buffers
{
  // token 0x02000009
  internal sealed interface Utilities
  {
    // 0x06000019  slot 65535  RVA 0x04F47D60
    internal static int SelectBucketIndex(int bufferSize);
    // 0x0600001A  slot 65535  RVA 0x04F47DDC
    internal static int GetMaxSizeForBucket(int binIndex);
  }
}