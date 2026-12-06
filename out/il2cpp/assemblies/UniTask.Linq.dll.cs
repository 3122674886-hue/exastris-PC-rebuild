// UniTask.Linq.dll (7 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace Cysharp.Threading.Tasks.Linq
{
  // token 0x02000002
  public sealed interface UniTaskAsyncEnumerable
  {
    // 0x06000001  slot 65535  no body
    public static Cysharp.Threading.Tasks.IUniTaskAsyncEnumerable<T> Create(System.Func<Cysharp.Threading.Tasks.Linq.IAsyncWriter<T>, System.Threading.CancellationToken, Cysharp.Threading.Tasks.UniTask> create);
  }
}

namespace Cysharp.Threading.Tasks.Linq
{
  // token 0x02000003
  public interface IAsyncWriter`1
  {
    // 0x06000002  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask YieldAsync(T value);
  }
}

  // token 0x02000006
  private sealed struct <RunWriterTask>d__12
  {
    // 0x04000007
    int <>1__state;
    // 0x04000008
    Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder <>t__builder;
    // 0x04000009
    Cysharp.Threading.Tasks.UniTask task;
    // 0x0400000A
    _Create<T> <>4__this;
    // 0x0400000B
    Awaiter <>u__1;
    // 0x0600000D  slot 4  no body
    private virtual sealed void MoveNext();
    // 0x0600000E  slot 5  no body
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x02000005
  private sealed class _Create : Cysharp.Threading.Tasks.MoveNextSource
  {
    // 0x04000002
    System.Func<Cysharp.Threading.Tasks.Linq.IAsyncWriter<T>, System.Threading.CancellationToken, Cysharp.Threading.Tasks.UniTask> create;
    // 0x04000003
    System.Threading.CancellationToken cancellationToken;
    // 0x04000004
    int state;
    // 0x04000005
    AsyncWriter<T> writer;
    // 0x04000006
    T <Current>k__BackingField;
    // 0x06000005  slot 65535  no body
    public void .ctor(System.Func<Cysharp.Threading.Tasks.Linq.IAsyncWriter<T>, System.Threading.CancellationToken, Cysharp.Threading.Tasks.UniTask> create, System.Threading.CancellationToken cancellationToken);
    // 0x06000006  slot 9  no body
    public virtual sealed T get_Current();
    // 0x06000007  slot 65535  no body
    private void set_Current(T value);
    // 0x06000008  slot 11  no body
    public virtual sealed Cysharp.Threading.Tasks.UniTask DisposeAsync();
    // 0x06000009  slot 10  no body
    public virtual sealed Cysharp.Threading.Tasks.UniTask<bool> MoveNextAsync();
    // 0x0600000A  slot 65535  no body
    private void MoveNext();
    // 0x0600000B  slot 65535  no body
    private Cysharp.Threading.Tasks.UniTaskVoid RunWriterTask(Cysharp.Threading.Tasks.UniTask task);
    // 0x0600000C  slot 65535  no body
    public void SetResult(T value);
    // 0x17000001
    public T Current { get; set; }
  }

  // token 0x02000007
  private sealed class AsyncWriter
  {
    // 0x0400000C
    _Create<T> enumerator;
    // 0x0400000D
    Cysharp.Threading.Tasks.UniTaskCompletionSourceCore<Cysharp.Threading.Tasks.AsyncUnit> core;
    // 0x0600000F  slot 65535  no body
    public void .ctor(_Create<T> enumerator);
    // 0x06000010  slot 6  no body
    public virtual sealed void GetResult(short token);
    // 0x06000011  slot 4  no body
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus GetStatus(short token);
    // 0x06000012  slot 7  no body
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus UnsafeGetStatus();
    // 0x06000013  slot 5  no body
    public virtual sealed void OnCompleted(System.Action<object> continuation, object state, short token);
    // 0x06000014  slot 8  no body
    public virtual sealed Cysharp.Threading.Tasks.UniTask YieldAsync(T value);
    // 0x06000015  slot 65535  no body
    public void SignalWriter();
  }

namespace Cysharp.Threading.Tasks.Linq
{
  // token 0x02000004
  internal sealed class Create`1
  {
    // 0x04000001
    System.Func<Cysharp.Threading.Tasks.Linq.IAsyncWriter<T>, System.Threading.CancellationToken, Cysharp.Threading.Tasks.UniTask> create;
    // 0x06000003  slot 65535  no body
    public void .ctor(System.Func<Cysharp.Threading.Tasks.Linq.IAsyncWriter<T>, System.Threading.CancellationToken, Cysharp.Threading.Tasks.UniTask> create);
    // 0x06000004  slot 4  no body
    public virtual sealed Cysharp.Threading.Tasks.IUniTaskAsyncEnumerator<T> GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken);
  }
}