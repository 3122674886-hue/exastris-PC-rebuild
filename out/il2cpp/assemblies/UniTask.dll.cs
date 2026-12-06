// UniTask.dll (322 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace Microsoft.CodeAnalysis
{
  // token 0x02000002
  internal sealed class EmbeddedAttribute : System.Attribute
  {
    // 0x06000001  slot 65535  RVA 0x026DAFB0
    public void .ctor();
  }
}

namespace System.Runtime.CompilerServices
{
  // token 0x02000003
  internal sealed class IsReadOnlyAttribute : System.Attribute
  {
    // 0x06000002  slot 65535  RVA 0x026DB1B8
    public void .ctor();
  }
}

namespace System.Runtime.CompilerServices
{
  // token 0x02000004
  internal sealed class AsyncMethodBuilderAttribute : System.Attribute
  {
    // 0x04000001
    System.Type <BuilderType>k__BackingField;
    // 0x06000003  slot 65535  RVA 0x026D0B4C
    public void .ctor(System.Type builderType);
  }
}

namespace Cysharp.Threading.Tasks
{
  // token 0x02000005
  public class AsyncLazy
  {
    // 0x04000002
    System.Action<object> continuation;
    // 0x04000003
    System.Func<Cysharp.Threading.Tasks.UniTask> taskFactory;
    // 0x04000004
    Cysharp.Threading.Tasks.UniTaskCompletionSource completionSource;
    // 0x04000005
    Awaiter awaiter;
    // 0x04000006
    object syncLock;
    // 0x04000007
    bool initialized;
    // 0x06000004  slot 65535  RVA 0x026D004C
    internal void .ctor(Cysharp.Threading.Tasks.UniTask task);
    // 0x06000005  slot 65535  RVA 0x026D03D8
    public Cysharp.Threading.Tasks.UniTask get_Task();
    // 0x06000006  slot 65535  RVA 0x026D0418
    private void EnsureInitialized();
    // 0x06000007  slot 65535  RVA 0x026D0450
    private void EnsureInitializedCore();
    // 0x06000008  slot 65535  RVA 0x026D0268
    private void SetCompletionSource(Awaiter awaiter);
    // 0x06000009  slot 65535  RVA 0x026D0830
    private static void SetCompletionSource(object state);
    // 0x0600000A  slot 65535  RVA 0x026D0AA8
    private static void .cctor();
    // 0x17000001
    public T Task { get; set; }
  }
}

namespace Cysharp.Threading.Tasks
{
  // token 0x02000006
  public class AsyncLazy`1
  {
    // 0x04000008
    System.Action<object> continuation;
    // 0x04000009
    System.Func<Cysharp.Threading.Tasks.UniTask<T>> taskFactory;
    // 0x0400000A
    Cysharp.Threading.Tasks.UniTaskCompletionSource<T> completionSource;
    // 0x0400000B
    Awaiter<T> awaiter;
    // 0x0400000C
    object syncLock;
    // 0x0400000D
    bool initialized;
    // 0x0600000B  slot 65535  no body
    public void .ctor(System.Func<Cysharp.Threading.Tasks.UniTask<T>> taskFactory);
    // 0x0600000C  slot 65535  no body
    internal void .ctor(Cysharp.Threading.Tasks.UniTask<T> task);
    // 0x0600000D  slot 65535  no body
    public Cysharp.Threading.Tasks.UniTask<T> get_Task();
    // 0x0600000E  slot 65535  no body
    public Awaiter<T> GetAwaiter();
    // 0x0600000F  slot 65535  no body
    private void EnsureInitialized();
    // 0x06000010  slot 65535  no body
    private void EnsureInitializedCore();
    // 0x06000011  slot 65535  no body
    private void SetCompletionSource(Awaiter<T> awaiter);
    // 0x06000012  slot 65535  no body
    private static void SetCompletionSource(object state);
    // 0x06000013  slot 65535  no body
    private static void .cctor();
    // 0x17000002
    public T Task { get; set; }
  }
}

namespace Cysharp.Threading.Tasks
{
  // token 0x02000007
  public sealed struct AsyncUnit
  {
    // 0x0400000E
    Cysharp.Threading.Tasks.AsyncUnit Default;
    // 0x06000014  slot 2  RVA 0x026D8D78
    public virtual int GetHashCode();
    // 0x06000015  slot 4  RVA 0x026D8D80
    public virtual sealed bool Equals(Cysharp.Threading.Tasks.AsyncUnit other);
    // 0x06000016  slot 3  RVA 0x026D8D88
    public virtual string ToString();
  }
}

namespace Cysharp.Threading.Tasks
{
  // token 0x02000008
  public sealed interface CancellationTokenExtensions
  {
    // 0x0400000F
    System.Action<object> cancellationTokenCallback;
    // 0x04000010
    System.Action<object> disposeCallback;
    // 0x06000017  slot 65535  RVA 0x026DA558
    private static void Callback(object state);
    // 0x06000018  slot 65535  RVA 0x026CCE70
    public static System.Threading.CancellationTokenRegistration RegisterWithoutCaptureExecutionContext(System.Threading.CancellationToken cancellationToken, System.Action<object> callback, object state);
    // 0x06000019  slot 65535  RVA 0x026DA5E0
    private static void DisposeCallback(object state);
    // 0x0600001A  slot 65535  RVA 0x026DA6D4
    private static void .cctor();
  }
}

namespace Cysharp.Threading.Tasks
{
  // token 0x02000009
  public sealed interface Channel
  {
    // 0x0600001B  slot 65535  no body
    public static Cysharp.Threading.Tasks.Channel<T> CreateSingleConsumerUnbounded();
  }
}

namespace Cysharp.Threading.Tasks
{
  // token 0x0200000A
  public interface Channel`2
  {
    // 0x04000011
    Cysharp.Threading.Tasks.ChannelReader<TRead> <Reader>k__BackingField;
    // 0x04000012
    Cysharp.Threading.Tasks.ChannelWriter<TWrite> <Writer>k__BackingField;
    // 0x0600001C  slot 65535  no body
    public Cysharp.Threading.Tasks.ChannelReader<TRead> get_Reader();
    // 0x0600001D  slot 65535  no body
    protected void set_Reader(Cysharp.Threading.Tasks.ChannelReader<TRead> value);
    // 0x0600001E  slot 65535  no body
    public Cysharp.Threading.Tasks.ChannelWriter<TWrite> get_Writer();
    // 0x0600001F  slot 65535  no body
    protected void set_Writer(Cysharp.Threading.Tasks.ChannelWriter<TWrite> value);
    // 0x06000020  slot 65535  no body
    protected void .ctor();
    // 0x17000003
    public T Reader { get; set; }
    // 0x17000004
    public T Writer { get; set; }
  }
}

namespace Cysharp.Threading.Tasks
{
  // token 0x0200000B
  public interface Channel`1 : Cysharp.Threading.Tasks.Channel<T, T>
  {
    // 0x06000021  slot 65535  no body
    protected void .ctor();
  }
}

namespace Cysharp.Threading.Tasks
{
  // token 0x0200000C
  public interface ChannelReader`1
  {
    // 0x06000022  slot 4  no body
    public virtual bool TryRead(T item);
    // 0x06000023  slot 5  no body
    public virtual Cysharp.Threading.Tasks.UniTask<bool> WaitToReadAsync(System.Threading.CancellationToken cancellationToken);
    // 0x06000024  slot 65535  no body
    protected void .ctor();
  }
}

namespace Cysharp.Threading.Tasks
{
  // token 0x0200000D
  public interface ChannelWriter`1
  {
    // 0x06000025  slot 4  no body
    public virtual bool TryWrite(T item);
    // 0x06000026  slot 5  no body
    public virtual bool TryComplete(System.Exception error);
    // 0x06000027  slot 65535  no body
    public void Complete(System.Exception error);
    // 0x06000028  slot 65535  no body
    protected void .ctor();
  }
}

namespace Cysharp.Threading.Tasks
{
  // token 0x0200000E
  public class ChannelClosedException : System.InvalidOperationException
  {
    // 0x06000029  slot 65535  RVA 0x026DA7BC
    public void .ctor();
  }
}

  // token 0x02000010
  private sealed class SingleConsumerUnboundedChannelWriter : Cysharp.Threading.Tasks.ChannelWriter<T>
  {
    // 0x04000019
    Cysharp.Threading.Tasks.SingleConsumerUnboundedChannel<T> parent;
    // 0x0600002B  slot 65535  no body
    public void .ctor(Cysharp.Threading.Tasks.SingleConsumerUnboundedChannel<T> parent);
    // 0x0600002C  slot 4  no body
    public virtual bool TryWrite(T item);
    // 0x0600002D  slot 5  no body
    public virtual bool TryComplete(System.Exception error);
  }

  // token 0x02000011
  private sealed class SingleConsumerUnboundedChannelReader : Cysharp.Threading.Tasks.ChannelReader<T>
  {
    // 0x0400001A
    System.Action<object> CancellationCallbackDelegate;
    // 0x0400001B
    Cysharp.Threading.Tasks.SingleConsumerUnboundedChannel<T> parent;
    // 0x0400001C
    System.Threading.CancellationToken cancellationToken;
    // 0x0400001D
    System.Threading.CancellationTokenRegistration cancellationTokenRegistration;
    // 0x0400001E
    Cysharp.Threading.Tasks.UniTaskCompletionSourceCore<bool> core;
    // 0x0400001F
    bool isWaiting;
    // 0x0600002E  slot 65535  no body
    public void .ctor(Cysharp.Threading.Tasks.SingleConsumerUnboundedChannel<T> parent);
    // 0x0600002F  slot 4  no body
    public virtual bool TryRead(T item);
    // 0x06000030  slot 5  no body
    public virtual Cysharp.Threading.Tasks.UniTask<bool> WaitToReadAsync(System.Threading.CancellationToken cancellationToken);
    // 0x06000031  slot 65535  no body
    public void SingalContinuation();
    // 0x06000032  slot 65535  no body
    public void SingalCancellation(System.Threading.CancellationToken cancellationToken);
    // 0x06000033  slot 65535  no body
    public void SingalCompleted(System.Exception error);
    // 0x06000034  slot 6  no body
    private virtual sealed bool Cysharp.Threading.Tasks.IUniTaskSource<System.Boolean>.GetResult(short token);
    // 0x06000035  slot 9  no body
    private virtual sealed void Cysharp.Threading.Tasks.IUniTaskSource.GetResult(short token);
    // 0x06000036  slot 7  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTaskStatus Cysharp.Threading.Tasks.IUniTaskSource.GetStatus(short token);
    // 0x06000037  slot 8  no body
    private virtual sealed void Cysharp.Threading.Tasks.IUniTaskSource.OnCompleted(System.Action<object> continuation, object state, short token);
    // 0x06000038  slot 10  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTaskStatus Cysharp.Threading.Tasks.IUniTaskSource.UnsafeGetStatus();
    // 0x06000039  slot 65535  no body
    private static void CancellationCallback(object state);
  }

namespace Cysharp.Threading.Tasks
{
  // token 0x0200000F
  internal class SingleConsumerUnboundedChannel`1 : Cysharp.Threading.Tasks.Channel<T>
  {
    // 0x04000013
    System.Collections.Generic.Queue<T> items;
    // 0x04000014
    SingleConsumerUnboundedChannelReader<T> readerSource;
    // 0x04000015
    Cysharp.Threading.Tasks.UniTaskCompletionSource completedTaskSource;
    // 0x04000016
    Cysharp.Threading.Tasks.UniTask completedTask;
    // 0x04000017
    System.Exception completionError;
    // 0x04000018
    bool closed;
    // 0x0600002A  slot 65535  no body
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks
{
  // token 0x02000012
  public interface IUniTaskAsyncEnumerable`1
  {
    // 0x0600003A  slot 0  no body
    public virtual Cysharp.Threading.Tasks.IUniTaskAsyncEnumerator<T> GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken);
  }
}

namespace Cysharp.Threading.Tasks
{
  // token 0x02000013
  public interface IUniTaskAsyncEnumerator`1
  {
    // 0x0600003B  slot 0  no body
    public virtual T get_Current();
    // 0x0600003C  slot 1  no body
    public virtual Cysharp.Threading.Tasks.UniTask<bool> MoveNextAsync();
    // 0x17000005
    public T Current { get; set; }
  }
}

namespace Cysharp.Threading.Tasks
{
  // token 0x02000014
  public interface IUniTaskAsyncDisposable
  {
    // 0x0600003D  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask DisposeAsync();
  }
}

namespace Cysharp.Threading.Tasks
{
  // token 0x02000015
  public sealed enum UniTaskStatus
  {
    // 0x04000020
    int value__;
    // 0x04000021
    Cysharp.Threading.Tasks.UniTaskStatus Pending;
    // 0x04000022
    Cysharp.Threading.Tasks.UniTaskStatus Succeeded;
    // 0x04000023
    Cysharp.Threading.Tasks.UniTaskStatus Faulted;
    // 0x04000024
    Cysharp.Threading.Tasks.UniTaskStatus Canceled;
  }
}

namespace Cysharp.Threading.Tasks
{
  // token 0x02000016
  public interface IUniTaskSource
  {
    // 0x0600003E  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTaskStatus GetStatus(short token);
    // 0x0600003F  slot 1  no body
    public virtual void OnCompleted(System.Action<object> continuation, object state, short token);
    // 0x06000040  slot 2  no body
    public virtual void GetResult(short token);
    // 0x06000041  slot 3  no body
    public virtual Cysharp.Threading.Tasks.UniTaskStatus UnsafeGetStatus();
  }
}

namespace Cysharp.Threading.Tasks
{
  // token 0x02000017
  public interface IUniTaskSource`1
  {
    // 0x06000042  slot 0  no body
    public virtual T GetResult(short token);
  }
}

namespace Cysharp.Threading.Tasks
{
  // token 0x02000018
  public sealed interface UniTaskStatusExtensions
  {
    // 0x06000043  slot 65535  RVA 0x026E1FB0
    public static bool IsCompleted(Cysharp.Threading.Tasks.UniTaskStatus status);
    // 0x06000044  slot 65535  RVA 0x026E1FBC
    public static bool IsCompletedSuccessfully(Cysharp.Threading.Tasks.UniTaskStatus status);
  }
}

namespace Cysharp.Threading.Tasks
{
  // token 0x02000019
  public interface MoveNextSource
  {
    // 0x04000025
    Cysharp.Threading.Tasks.UniTaskCompletionSourceCore<bool> completionSource;
    // 0x06000045  slot 4  RVA 0x026DB1C0
    public virtual sealed bool GetResult(short token);
    // 0x06000046  slot 5  RVA 0x026DB21C
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus GetStatus(short token);
    // 0x06000047  slot 6  RVA 0x026DB278
    public virtual sealed void OnCompleted(System.Action<object> continuation, object state, short token);
    // 0x06000048  slot 8  RVA 0x026DB2EC
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus UnsafeGetStatus();
    // 0x06000049  slot 7  RVA 0x026DB38C
    private virtual sealed void Cysharp.Threading.Tasks.IUniTaskSource.GetResult(short token);
    // 0x0600004A  slot 65535  RVA 0x026DB3E8
    protected void .ctor();
  }
}

  // token 0x0200001B
  public sealed struct UniTaskLoopRunnerInitialization
  {
  }

  // token 0x0200001C
  public sealed struct UniTaskLoopRunnerEarlyUpdate
  {
  }

  // token 0x0200001D
  public sealed struct UniTaskLoopRunnerFixedUpdate
  {
  }

  // token 0x0200001E
  public sealed struct UniTaskLoopRunnerPreUpdate
  {
  }

  // token 0x0200001F
  public sealed struct UniTaskLoopRunnerUpdate
  {
  }

  // token 0x02000020
  public sealed struct UniTaskLoopRunnerPreLateUpdate
  {
  }

  // token 0x02000021
  public sealed struct UniTaskLoopRunnerPostLateUpdate
  {
  }

  // token 0x02000022
  public sealed struct UniTaskLoopRunnerLastInitialization
  {
  }

  // token 0x02000023
  public sealed struct UniTaskLoopRunnerLastEarlyUpdate
  {
  }

  // token 0x02000024
  public sealed struct UniTaskLoopRunnerLastFixedUpdate
  {
  }

  // token 0x02000025
  public sealed struct UniTaskLoopRunnerLastPreUpdate
  {
  }

  // token 0x02000026
  public sealed struct UniTaskLoopRunnerLastUpdate
  {
  }

  // token 0x02000027
  public sealed struct UniTaskLoopRunnerLastPreLateUpdate
  {
  }

  // token 0x02000028
  public sealed struct UniTaskLoopRunnerLastPostLateUpdate
  {
  }

  // token 0x02000029
  public sealed struct UniTaskLoopRunnerYieldInitialization
  {
  }

  // token 0x0200002A
  public sealed struct UniTaskLoopRunnerYieldEarlyUpdate
  {
  }

  // token 0x0200002B
  public sealed struct UniTaskLoopRunnerYieldFixedUpdate
  {
  }

  // token 0x0200002C
  public sealed struct UniTaskLoopRunnerYieldPreUpdate
  {
  }

  // token 0x0200002D
  public sealed struct UniTaskLoopRunnerYieldUpdate
  {
  }

  // token 0x0200002E
  public sealed struct UniTaskLoopRunnerYieldPreLateUpdate
  {
  }

  // token 0x0200002F
  public sealed struct UniTaskLoopRunnerYieldPostLateUpdate
  {
  }

  // token 0x02000030
  public sealed struct UniTaskLoopRunnerLastYieldInitialization
  {
  }

  // token 0x02000031
  public sealed struct UniTaskLoopRunnerLastYieldEarlyUpdate
  {
  }

  // token 0x02000032
  public sealed struct UniTaskLoopRunnerLastYieldFixedUpdate
  {
  }

  // token 0x02000033
  public sealed struct UniTaskLoopRunnerLastYieldPreUpdate
  {
  }

  // token 0x02000034
  public sealed struct UniTaskLoopRunnerLastYieldUpdate
  {
  }

  // token 0x02000035
  public sealed struct UniTaskLoopRunnerLastYieldPreLateUpdate
  {
  }

  // token 0x02000036
  public sealed struct UniTaskLoopRunnerLastYieldPostLateUpdate
  {
  }

  // token 0x02000037
  public sealed struct UniTaskLoopRunnerTimeUpdate
  {
  }

  // token 0x02000038
  public sealed struct UniTaskLoopRunnerLastTimeUpdate
  {
  }

  // token 0x02000039
  public sealed struct UniTaskLoopRunnerYieldTimeUpdate
  {
  }

  // token 0x0200003A
  public sealed struct UniTaskLoopRunnerLastYieldTimeUpdate
  {
  }

namespace Cysharp.Threading.Tasks
{
  // token 0x0200001A
  public sealed interface UniTaskLoopRunners
  {
  }
}

namespace Cysharp.Threading.Tasks
{
  // token 0x0200003B
  public sealed enum PlayerLoopTiming
  {
    // 0x04000026
    int value__;
    // 0x04000027
    Cysharp.Threading.Tasks.PlayerLoopTiming Initialization;
    // 0x04000028
    Cysharp.Threading.Tasks.PlayerLoopTiming LastInitialization;
    // 0x04000029
    Cysharp.Threading.Tasks.PlayerLoopTiming EarlyUpdate;
    // 0x0400002A
    Cysharp.Threading.Tasks.PlayerLoopTiming LastEarlyUpdate;
    // 0x0400002B
    Cysharp.Threading.Tasks.PlayerLoopTiming FixedUpdate;
    // 0x0400002C
    Cysharp.Threading.Tasks.PlayerLoopTiming LastFixedUpdate;
    // 0x0400002D
    Cysharp.Threading.Tasks.PlayerLoopTiming PreUpdate;
    // 0x0400002E
    Cysharp.Threading.Tasks.PlayerLoopTiming LastPreUpdate;
    // 0x0400002F
    Cysharp.Threading.Tasks.PlayerLoopTiming Update;
    // 0x04000030
    Cysharp.Threading.Tasks.PlayerLoopTiming LastUpdate;
    // 0x04000031
    Cysharp.Threading.Tasks.PlayerLoopTiming PreLateUpdate;
    // 0x04000032
    Cysharp.Threading.Tasks.PlayerLoopTiming LastPreLateUpdate;
    // 0x04000033
    Cysharp.Threading.Tasks.PlayerLoopTiming PostLateUpdate;
    // 0x04000034
    Cysharp.Threading.Tasks.PlayerLoopTiming LastPostLateUpdate;
    // 0x04000035
    Cysharp.Threading.Tasks.PlayerLoopTiming TimeUpdate;
    // 0x04000036
    Cysharp.Threading.Tasks.PlayerLoopTiming LastTimeUpdate;
  }
}

namespace Cysharp.Threading.Tasks
{
  // token 0x0200003C
  public sealed enum InjectPlayerLoopTimings
  {
    // 0x04000037
    int value__;
    // 0x04000038
    Cysharp.Threading.Tasks.InjectPlayerLoopTimings All;
    // 0x04000039
    Cysharp.Threading.Tasks.InjectPlayerLoopTimings Standard;
    // 0x0400003A
    Cysharp.Threading.Tasks.InjectPlayerLoopTimings Minimum;
    // 0x0400003B
    Cysharp.Threading.Tasks.InjectPlayerLoopTimings Initialization;
    // 0x0400003C
    Cysharp.Threading.Tasks.InjectPlayerLoopTimings LastInitialization;
    // 0x0400003D
    Cysharp.Threading.Tasks.InjectPlayerLoopTimings EarlyUpdate;
    // 0x0400003E
    Cysharp.Threading.Tasks.InjectPlayerLoopTimings LastEarlyUpdate;
    // 0x0400003F
    Cysharp.Threading.Tasks.InjectPlayerLoopTimings FixedUpdate;
    // 0x04000040
    Cysharp.Threading.Tasks.InjectPlayerLoopTimings LastFixedUpdate;
    // 0x04000041
    Cysharp.Threading.Tasks.InjectPlayerLoopTimings PreUpdate;
    // 0x04000042
    Cysharp.Threading.Tasks.InjectPlayerLoopTimings LastPreUpdate;
    // 0x04000043
    Cysharp.Threading.Tasks.InjectPlayerLoopTimings Update;
    // 0x04000044
    Cysharp.Threading.Tasks.InjectPlayerLoopTimings LastUpdate;
    // 0x04000045
    Cysharp.Threading.Tasks.InjectPlayerLoopTimings PreLateUpdate;
    // 0x04000046
    Cysharp.Threading.Tasks.InjectPlayerLoopTimings LastPreLateUpdate;
    // 0x04000047
    Cysharp.Threading.Tasks.InjectPlayerLoopTimings PostLateUpdate;
    // 0x04000048
    Cysharp.Threading.Tasks.InjectPlayerLoopTimings LastPostLateUpdate;
    // 0x04000049
    Cysharp.Threading.Tasks.InjectPlayerLoopTimings TimeUpdate;
    // 0x0400004A
    Cysharp.Threading.Tasks.InjectPlayerLoopTimings LastTimeUpdate;
  }
}

namespace Cysharp.Threading.Tasks
{
  // token 0x0200003D
  public interface IPlayerLoopItem
  {
    // 0x0600004B  slot 0  no body
    public virtual bool MoveNext();
  }
}

  // token 0x0200003F
  private sealed class <>c__DisplayClass20_0
  {
    // 0x04000053
    System.Type loopRunnerYieldType;
    // 0x04000054
    System.Type loopRunnerType;
    // 0x0600005F  slot 65535  RVA 0x026DB9F4
    public void .ctor();
    // 0x06000060  slot 65535  RVA 0x026E2E04
    internal bool <RemoveRunner>b__0(UnityEngine.LowLevel.PlayerLoopSystem ls);
  }

  // token 0x02000040
  private sealed class <>c
  {
    // 0x04000055
    <>c <>9;
    // 0x04000056
    System.Func<UnityEngine.LowLevel.PlayerLoopSystem, bool> <>9__21_0;
    // 0x04000057
    System.Predicate<UnityEngine.LowLevel.PlayerLoopSystem> <>9__21_1;
    // 0x04000058
    System.Predicate<UnityEngine.LowLevel.PlayerLoopSystem> <>9__21_2;
    // 0x06000061  slot 65535  RVA 0x026E2C44
    private static void .cctor();
    // 0x06000062  slot 65535  RVA 0x026E2CA4
    public void .ctor();
    // 0x06000063  slot 65535  RVA 0x026E2CAC
    internal bool <InsertUniTaskSynchronizationContext>b__21_0(UnityEngine.LowLevel.PlayerLoopSystem ls);
    // 0x06000064  slot 65535  RVA 0x026E2D3C
    internal bool <InsertUniTaskSynchronizationContext>b__21_1(UnityEngine.LowLevel.PlayerLoopSystem x);
    // 0x06000065  slot 65535  RVA 0x026E2DA0
    internal bool <InsertUniTaskSynchronizationContext>b__21_2(UnityEngine.LowLevel.PlayerLoopSystem x);
  }

namespace Cysharp.Threading.Tasks
{
  // token 0x0200003E
  public sealed interface PlayerLoopHelper
  {
    // 0x0400004B
    Cysharp.Threading.Tasks.Internal.ContinuationQueue ThrowMarkerContinuationQueue;
    // 0x0400004C
    Cysharp.Threading.Tasks.Internal.PlayerLoopRunner ThrowMarkerPlayerLoopRunner;
    // 0x0400004D
    int mainThreadId;
    // 0x0400004E
    string applicationDataPath;
    // 0x0400004F
    System.Threading.SynchronizationContext unitySynchronizationContext;
    // 0x04000050
    Cysharp.Threading.Tasks.Internal.ContinuationQueue[] yielders;
    // 0x04000051
    Cysharp.Threading.Tasks.Internal.PlayerLoopRunner[] runners;
    // 0x04000052
    bool <IsEditorApplicationQuitting>k__BackingField;
    // 0x0600004C  slot 65535  RVA 0x026DB3F0
    public static System.Threading.SynchronizationContext get_UnitySynchronizationContext();
    // 0x0600004D  slot 65535  RVA 0x026DB454
    public static int get_MainThreadId();
    // 0x0600004E  slot 65535  RVA 0x026DB4B8
    internal static string get_ApplicationDataPath();
    // 0x0600004F  slot 65535  RVA 0x026DB51C
    public static bool get_IsMainThread();
    // 0x06000050  slot 65535  RVA 0x026DB5A8
    internal static bool get_IsEditorApplicationQuitting();
    // 0x06000051  slot 65535  RVA 0x026DB60C
    private static void set_IsEditorApplicationQuitting(bool value);
    // 0x06000052  slot 65535  RVA 0x026DB678
    private static UnityEngine.LowLevel.PlayerLoopSystem[] InsertRunner(UnityEngine.LowLevel.PlayerLoopSystem loopSystem, bool injectOnFirst, System.Type loopRunnerYieldType, Cysharp.Threading.Tasks.Internal.ContinuationQueue cq, System.Type loopRunnerType, Cysharp.Threading.Tasks.Internal.PlayerLoopRunner runner);
    // 0x06000053  slot 65535  RVA 0x026DB8E8
    private static UnityEngine.LowLevel.PlayerLoopSystem[] RemoveRunner(UnityEngine.LowLevel.PlayerLoopSystem loopSystem, System.Type loopRunnerYieldType, System.Type loopRunnerType);
    // 0x06000054  slot 65535  RVA 0x026DB9FC
    private static UnityEngine.LowLevel.PlayerLoopSystem[] InsertUniTaskSynchronizationContext(UnityEngine.LowLevel.PlayerLoopSystem loopSystem);
    // 0x06000055  slot 65535  RVA 0x026DBE20
    private static void Init();
    // 0x06000056  slot 65535  RVA 0x026DCACC
    private static int FindLoopSystemIndex(UnityEngine.LowLevel.PlayerLoopSystem[] playerLoopList, System.Type systemType);
    // 0x06000057  slot 65535  RVA 0x026DCC14
    private static void InsertLoop(UnityEngine.LowLevel.PlayerLoopSystem[] copyList, Cysharp.Threading.Tasks.InjectPlayerLoopTimings injectTimings, System.Type loopType, Cysharp.Threading.Tasks.InjectPlayerLoopTimings targetTimings, int index, bool injectOnFirst, System.Type loopRunnerYieldType, System.Type loopRunnerType, Cysharp.Threading.Tasks.PlayerLoopTiming playerLoopTiming);
    // 0x06000058  slot 65535  RVA 0x026DBFE0
    public static void Initialize(UnityEngine.LowLevel.PlayerLoopSystem playerLoop, Cysharp.Threading.Tasks.InjectPlayerLoopTimings injectTimings);
    // 0x06000059  slot 65535  RVA 0x026CCB74
    public static void AddAction(Cysharp.Threading.Tasks.PlayerLoopTiming timing, Cysharp.Threading.Tasks.IPlayerLoopItem action);
    // 0x0600005A  slot 65535  RVA 0x026DD070
    private static void ThrowInvalidLoopTiming(Cysharp.Threading.Tasks.PlayerLoopTiming playerLoopTiming);
    // 0x0600005B  slot 65535  RVA 0x026D8754
    public static void AddContinuation(Cysharp.Threading.Tasks.PlayerLoopTiming timing, System.Action continuation);
    // 0x0600005C  slot 65535  RVA 0x026DD45C
    public static void DumpCurrentPlayerLoop();
    // 0x0600005D  slot 65535  RVA 0x026DD6E4
    public static bool IsInjectedUniTaskPlayerLoop();
    // 0x0600005E  slot 65535  RVA 0x026DD83C
    private static void .cctor();
    // 0x17000006
    public T UnitySynchronizationContext { get; set; }
    // 0x17000007
    public T MainThreadId { get; set; }
    // 0x17000008
    public T ApplicationDataPath { get; set; }
    // 0x17000009
    public T IsMainThread { get; set; }
    // 0x1700000A
    public T IsEditorApplicationQuitting { get; set; }
  }
}

namespace Cysharp.Threading.Tasks
{
  // token 0x02000041
  public sealed interface TaskPool
  {
    // 0x04000059
    int MaxPoolSize;
    // 0x0400005A
    System.Collections.Generic.Dictionary<System.Type, System.Func<int>> sizes;
    // 0x06000066  slot 65535  RVA 0x026DE844
    private static void .cctor();
    // 0x06000067  slot 65535  RVA 0x026D9DE0
    public static void RegisterSizeGetter(System.Type type, System.Func<int> getSize);
  }
}

namespace Cysharp.Threading.Tasks
{
  // token 0x02000042
  public interface ITaskPoolNode`1
  {
    // 0x06000068  slot 0  no body
    public virtual T get_NextNode();
    // 0x1700000B
    public T NextNode { get; set; }
  }
}

namespace Cysharp.Threading.Tasks
{
  // token 0x02000043
  public sealed struct TaskPool`1
  {
    // 0x0400005B
    int gate;
    // 0x0400005C
    int size;
    // 0x0400005D
    T root;
    // 0x06000069  slot 65535  no body
    public int get_Size();
    // 0x0600006A  slot 65535  no body
    public bool TryPop(T result);
    // 0x0600006B  slot 65535  no body
    public bool TryPush(T item);
    // 0x1700000C
    public T Size { get; set; }
  }
}

namespace Cysharp.Threading.Tasks
{
  // token 0x02000044
  public interface ITriggerHandler`1
  {
    // 0x0600006C  slot 0  no body
    public virtual void OnNext(T value);
    // 0x0600006D  slot 1  no body
    public virtual void OnCompleted();
    // 0x0600006E  slot 2  no body
    public virtual Cysharp.Threading.Tasks.ITriggerHandler<T> get_Prev();
    // 0x0600006F  slot 3  no body
    public virtual void set_Prev(Cysharp.Threading.Tasks.ITriggerHandler<T> value);
    // 0x06000070  slot 4  no body
    public virtual Cysharp.Threading.Tasks.ITriggerHandler<T> get_Next();
    // 0x06000071  slot 5  no body
    public virtual void set_Next(Cysharp.Threading.Tasks.ITriggerHandler<T> value);
    // 0x1700000D
    public T Prev { get; set; }
    // 0x1700000E
    public T Next { get; set; }
  }
}

namespace Cysharp.Threading.Tasks
{
  // token 0x02000045
  public sealed struct TriggerEvent`1
  {
    // 0x0400005E
    Cysharp.Threading.Tasks.ITriggerHandler<T> head;
    // 0x0400005F
    Cysharp.Threading.Tasks.ITriggerHandler<T> iteratingHead;
    // 0x04000060
    bool preserveRemoveSelf;
    // 0x04000061
    Cysharp.Threading.Tasks.ITriggerHandler<T> iteratingNode;
    // 0x06000072  slot 65535  no body
    private void LogError(System.Exception ex);
    // 0x06000073  slot 65535  no body
    public void SetResult(T value);
    // 0x06000074  slot 65535  no body
    public void SetCompleted();
    // 0x06000075  slot 65535  no body
    public void Add(Cysharp.Threading.Tasks.ITriggerHandler<T> handler);
    // 0x06000076  slot 65535  no body
    public void Remove(Cysharp.Threading.Tasks.ITriggerHandler<T> handler);
  }
}

  // token 0x02000048
  private sealed class <>c
  {
    // 0x0400006A
    <>c <>9;
    // 0x060000A0  slot 65535  RVA 0x026E8F54
    private static void .cctor();
    // 0x060000A1  slot 65535  RVA 0x026E8FB4
    public void .ctor();
    // 0x060000A2  slot 65535  RVA 0x026E8FBC
    internal int <.cctor>b__4_0();
  }

  // token 0x02000047
  private sealed class YieldPromise
  {
    // 0x04000066
    Cysharp.Threading.Tasks.TaskPool<YieldPromise> pool;
    // 0x04000067
    YieldPromise nextNode;
    // 0x04000068
    System.Threading.CancellationToken cancellationToken;
    // 0x04000069
    Cysharp.Threading.Tasks.UniTaskCompletionSourceCore<object> core;
    // 0x06000096  slot 9  RVA 0x026E6B9C
    public virtual sealed YieldPromise get_NextNode();
    // 0x06000097  slot 65535  RVA 0x026E6BA4
    private static void .cctor();
    // 0x06000098  slot 65535  RVA 0x026E6CF4
    private void .ctor();
    // 0x06000099  slot 65535  RVA 0x026DEA28
    public static Cysharp.Threading.Tasks.IUniTaskSource Create(Cysharp.Threading.Tasks.PlayerLoopTiming timing, System.Threading.CancellationToken cancellationToken, short token);
    // 0x0600009A  slot 6  RVA 0x026E6CFC
    public virtual sealed void GetResult(short token);
    // 0x0600009B  slot 4  RVA 0x026E6E44
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus GetStatus(short token);
    // 0x0600009C  slot 7  RVA 0x026E6EA0
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus UnsafeGetStatus();
    // 0x0600009D  slot 5  RVA 0x026E6F40
    public virtual sealed void OnCompleted(System.Action<object> continuation, object state, short token);
    // 0x0600009E  slot 8  RVA 0x026E6FB4
    public virtual sealed bool MoveNext();
    // 0x0600009F  slot 65535  RVA 0x026E6DA0
    private bool TryReturn();
    // 0x17000010
    public T NextNode { get; set; }
  }

  // token 0x0200004A
  private sealed class <>c
  {
    // 0x04000070
    <>c <>9;
    // 0x060000AD  slot 65535  RVA 0x026E8AF0
    private static void .cctor();
    // 0x060000AE  slot 65535  RVA 0x026E8B50
    public void .ctor();
    // 0x060000AF  slot 65535  RVA 0x026E8B58
    internal int <.cctor>b__4_0();
  }

  // token 0x02000049
  private sealed class NextFramePromise
  {
    // 0x0400006B
    Cysharp.Threading.Tasks.TaskPool<NextFramePromise> pool;
    // 0x0400006C
    NextFramePromise nextNode;
    // 0x0400006D
    int frameCount;
    // 0x0400006E
    System.Threading.CancellationToken cancellationToken;
    // 0x0400006F
    Cysharp.Threading.Tasks.UniTaskCompletionSourceCore<Cysharp.Threading.Tasks.AsyncUnit> core;
    // 0x060000A3  slot 9  RVA 0x026E57EC
    public virtual sealed NextFramePromise get_NextNode();
    // 0x060000A4  slot 65535  RVA 0x026E57F4
    private static void .cctor();
    // 0x060000A5  slot 65535  RVA 0x026E5944
    private void .ctor();
    // 0x060000A6  slot 65535  RVA 0x026DECCC
    public static Cysharp.Threading.Tasks.IUniTaskSource Create(Cysharp.Threading.Tasks.PlayerLoopTiming timing, System.Threading.CancellationToken cancellationToken, short token);
    // 0x060000A7  slot 6  RVA 0x026E594C
    public virtual sealed void GetResult(short token);
    // 0x060000A8  slot 4  RVA 0x026E5A94
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus GetStatus(short token);
    // 0x060000A9  slot 7  RVA 0x026E5AF0
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus UnsafeGetStatus();
    // 0x060000AA  slot 5  RVA 0x026E5B90
    public virtual sealed void OnCompleted(System.Action<object> continuation, object state, short token);
    // 0x060000AB  slot 8  RVA 0x026E5C04
    public virtual sealed bool MoveNext();
    // 0x060000AC  slot 65535  RVA 0x026E59F0
    private bool TryReturn();
    // 0x17000011
    public T NextNode { get; set; }
  }

  // token 0x0200004C
  private sealed class <>c
  {
    // 0x04000078
    <>c <>9;
    // 0x060000BA  slot 65535  RVA 0x026E8790
    private static void .cctor();
    // 0x060000BB  slot 65535  RVA 0x026E87F0
    public void .ctor();
    // 0x060000BC  slot 65535  RVA 0x026E87F8
    internal int <.cctor>b__4_0();
  }

  // token 0x0200004B
  private sealed class DelayFramePromise
  {
    // 0x04000071
    Cysharp.Threading.Tasks.TaskPool<DelayFramePromise> pool;
    // 0x04000072
    DelayFramePromise nextNode;
    // 0x04000073
    int initialFrame;
    // 0x04000074
    int delayFrameCount;
    // 0x04000075
    System.Threading.CancellationToken cancellationToken;
    // 0x04000076
    int currentFrameCount;
    // 0x04000077
    Cysharp.Threading.Tasks.UniTaskCompletionSourceCore<Cysharp.Threading.Tasks.AsyncUnit> core;
    // 0x060000B0  slot 9  RVA 0x026E39F8
    public virtual sealed DelayFramePromise get_NextNode();
    // 0x060000B1  slot 65535  RVA 0x026E3A00
    private static void .cctor();
    // 0x060000B2  slot 65535  RVA 0x026E3B50
    private void .ctor();
    // 0x060000B3  slot 65535  RVA 0x026DEF80
    public static Cysharp.Threading.Tasks.IUniTaskSource Create(int delayFrameCount, Cysharp.Threading.Tasks.PlayerLoopTiming timing, System.Threading.CancellationToken cancellationToken, short token);
    // 0x060000B4  slot 6  RVA 0x026E3B58
    public virtual sealed void GetResult(short token);
    // 0x060000B5  slot 4  RVA 0x026E3CA4
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus GetStatus(short token);
    // 0x060000B6  slot 7  RVA 0x026E3D00
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus UnsafeGetStatus();
    // 0x060000B7  slot 5  RVA 0x026E3DA0
    public virtual sealed void OnCompleted(System.Action<object> continuation, object state, short token);
    // 0x060000B8  slot 8  RVA 0x026E3E14
    public virtual sealed bool MoveNext();
    // 0x060000B9  slot 65535  RVA 0x026E3BFC
    private bool TryReturn();
    // 0x17000012
    public T NextNode { get; set; }
  }

  // token 0x0200004E
  private sealed class <>c
  {
    // 0x04000080
    <>c <>9;
    // 0x060000C7  slot 65535  RVA 0x026E8940
    private static void .cctor();
    // 0x060000C8  slot 65535  RVA 0x026E89A0
    public void .ctor();
    // 0x060000C9  slot 65535  RVA 0x026E89A8
    internal int <.cctor>b__4_0();
  }

  // token 0x0200004D
  private sealed class DelayPromise
  {
    // 0x04000079
    Cysharp.Threading.Tasks.TaskPool<DelayPromise> pool;
    // 0x0400007A
    DelayPromise nextNode;
    // 0x0400007B
    int initialFrame;
    // 0x0400007C
    float delayTimeSpan;
    // 0x0400007D
    float elapsed;
    // 0x0400007E
    System.Threading.CancellationToken cancellationToken;
    // 0x0400007F
    Cysharp.Threading.Tasks.UniTaskCompletionSourceCore<object> core;
    // 0x060000BD  slot 9  RVA 0x026E4408
    public virtual sealed DelayPromise get_NextNode();
    // 0x060000BE  slot 65535  RVA 0x026E4410
    private static void .cctor();
    // 0x060000BF  slot 65535  RVA 0x026E4560
    private void .ctor();
    // 0x060000C0  slot 65535  RVA 0x026DF824
    public static Cysharp.Threading.Tasks.IUniTaskSource Create(System.TimeSpan delayTimeSpan, Cysharp.Threading.Tasks.PlayerLoopTiming timing, System.Threading.CancellationToken cancellationToken, short token);
    // 0x060000C1  slot 6  RVA 0x026E4568
    public virtual sealed void GetResult(short token);
    // 0x060000C2  slot 4  RVA 0x026E46B4
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus GetStatus(short token);
    // 0x060000C3  slot 7  RVA 0x026E4710
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus UnsafeGetStatus();
    // 0x060000C4  slot 5  RVA 0x026E47B0
    public virtual sealed void OnCompleted(System.Action<object> continuation, object state, short token);
    // 0x060000C5  slot 8  RVA 0x026E4824
    public virtual sealed bool MoveNext();
    // 0x060000C6  slot 65535  RVA 0x026E460C
    private bool TryReturn();
    // 0x17000013
    public T NextNode { get; set; }
  }

  // token 0x02000050
  private sealed class <>c
  {
    // 0x04000088
    <>c <>9;
    // 0x060000D4  slot 65535  RVA 0x026E8868
    private static void .cctor();
    // 0x060000D5  slot 65535  RVA 0x026E88C8
    public void .ctor();
    // 0x060000D6  slot 65535  RVA 0x026E88D0
    internal int <.cctor>b__4_0();
  }

  // token 0x0200004F
  private sealed class DelayIgnoreTimeScalePromise
  {
    // 0x04000081
    Cysharp.Threading.Tasks.TaskPool<DelayIgnoreTimeScalePromise> pool;
    // 0x04000082
    DelayIgnoreTimeScalePromise nextNode;
    // 0x04000083
    float delayFrameTimeSpan;
    // 0x04000084
    float elapsed;
    // 0x04000085
    int initialFrame;
    // 0x04000086
    System.Threading.CancellationToken cancellationToken;
    // 0x04000087
    Cysharp.Threading.Tasks.UniTaskCompletionSourceCore<object> core;
    // 0x060000CA  slot 9  RVA 0x026E3F0C
    public virtual sealed DelayIgnoreTimeScalePromise get_NextNode();
    // 0x060000CB  slot 65535  RVA 0x026E3F14
    private static void .cctor();
    // 0x060000CC  slot 65535  RVA 0x026E4064
    private void .ctor();
    // 0x060000CD  slot 65535  RVA 0x026DF48C
    public static Cysharp.Threading.Tasks.IUniTaskSource Create(System.TimeSpan delayFrameTimeSpan, Cysharp.Threading.Tasks.PlayerLoopTiming timing, System.Threading.CancellationToken cancellationToken, short token);
    // 0x060000CE  slot 6  RVA 0x026E406C
    public virtual sealed void GetResult(short token);
    // 0x060000CF  slot 4  RVA 0x026E41B8
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus GetStatus(short token);
    // 0x060000D0  slot 7  RVA 0x026E4214
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus UnsafeGetStatus();
    // 0x060000D1  slot 5  RVA 0x026E42B4
    public virtual sealed void OnCompleted(System.Action<object> continuation, object state, short token);
    // 0x060000D2  slot 8  RVA 0x026E4328
    public virtual sealed bool MoveNext();
    // 0x060000D3  slot 65535  RVA 0x026E4110
    private bool TryReturn();
    // 0x17000014
    public T NextNode { get; set; }
  }

  // token 0x02000052
  private sealed class <>c
  {
    // 0x0400008F
    <>c <>9;
    // 0x060000E1  slot 65535  RVA 0x026E8A18
    private static void .cctor();
    // 0x060000E2  slot 65535  RVA 0x026E8A78
    public void .ctor();
    // 0x060000E3  slot 65535  RVA 0x026E8A80
    internal int <.cctor>b__4_0();
  }

  // token 0x02000051
  private sealed class DelayRealtimePromise
  {
    // 0x04000089
    Cysharp.Threading.Tasks.TaskPool<DelayRealtimePromise> pool;
    // 0x0400008A
    DelayRealtimePromise nextNode;
    // 0x0400008B
    long delayTimeSpanTicks;
    // 0x0400008C
    Cysharp.Threading.Tasks.Internal.ValueStopwatch stopwatch;
    // 0x0400008D
    System.Threading.CancellationToken cancellationToken;
    // 0x0400008E
    Cysharp.Threading.Tasks.UniTaskCompletionSourceCore<Cysharp.Threading.Tasks.AsyncUnit> core;
    // 0x060000D7  slot 9  RVA 0x026E4904
    public virtual sealed DelayRealtimePromise get_NextNode();
    // 0x060000D8  slot 65535  RVA 0x026E490C
    private static void .cctor();
    // 0x060000D9  slot 65535  RVA 0x026E4A5C
    private void .ctor();
    // 0x060000DA  slot 65535  RVA 0x026DF668
    public static Cysharp.Threading.Tasks.IUniTaskSource Create(System.TimeSpan delayTimeSpan, Cysharp.Threading.Tasks.PlayerLoopTiming timing, System.Threading.CancellationToken cancellationToken, short token);
    // 0x060000DB  slot 6  RVA 0x026E4A64
    public virtual sealed void GetResult(short token);
    // 0x060000DC  slot 4  RVA 0x026E4BAC
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus GetStatus(short token);
    // 0x060000DD  slot 7  RVA 0x026E4C08
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus UnsafeGetStatus();
    // 0x060000DE  slot 5  RVA 0x026E4CA8
    public virtual sealed void OnCompleted(System.Action<object> continuation, object state, short token);
    // 0x060000DF  slot 8  RVA 0x026E4D1C
    public virtual sealed bool MoveNext();
    // 0x060000E0  slot 65535  RVA 0x026E4B08
    private bool TryReturn();
    // 0x17000015
    public T NextNode { get; set; }
  }

  // token 0x02000053
  private sealed interface CanceledUniTaskCache`1
  {
    // 0x04000090
    Cysharp.Threading.Tasks.UniTask<T> Task;
    // 0x060000E4  slot 65535  no body
    private static void .cctor();
  }

  // token 0x02000054
  private sealed class ExceptionResultSource
  {
    // 0x04000091
    System.Runtime.ExceptionServices.ExceptionDispatchInfo exception;
    // 0x04000092
    bool calledGet;
    // 0x060000E5  slot 65535  RVA 0x026DFAE0
    public void .ctor(System.Exception exception);
    // 0x060000E6  slot 6  RVA 0x026E4DEC
    public virtual sealed void GetResult(short token);
    // 0x060000E7  slot 4  RVA 0x026E4E74
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus GetStatus(short token);
    // 0x060000E8  slot 7  RVA 0x026E4E7C
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus UnsafeGetStatus();
    // 0x060000E9  slot 5  RVA 0x026E4E84
    public virtual sealed void OnCompleted(System.Action<object> continuation, object state, short token);
    // 0x060000EA  slot 1  RVA 0x026E4EE8
    protected virtual void Finalize();
  }

  // token 0x02000055
  private sealed class ExceptionResultSource`1
  {
    // 0x04000093
    System.Runtime.ExceptionServices.ExceptionDispatchInfo exception;
    // 0x04000094
    bool calledGet;
    // 0x060000EB  slot 65535  no body
    public void .ctor(System.Exception exception);
    // 0x060000EC  slot 4  no body
    public virtual sealed T GetResult(short token);
    // 0x060000ED  slot 7  no body
    private virtual sealed void Cysharp.Threading.Tasks.IUniTaskSource.GetResult(short token);
    // 0x060000EE  slot 5  no body
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus GetStatus(short token);
    // 0x060000EF  slot 8  no body
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus UnsafeGetStatus();
    // 0x060000F0  slot 6  no body
    public virtual sealed void OnCompleted(System.Action<object> continuation, object state, short token);
    // 0x060000F1  slot 1  no body
    protected virtual void Finalize();
  }

  // token 0x02000056
  private sealed class CanceledResultSource
  {
    // 0x04000095
    System.Threading.CancellationToken cancellationToken;
    // 0x060000F2  slot 65535  RVA 0x026DFB18
    public void .ctor(System.Threading.CancellationToken cancellationToken);
    // 0x060000F3  slot 6  RVA 0x026E393C
    public virtual sealed void GetResult(short token);
    // 0x060000F4  slot 4  RVA 0x026E3984
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus GetStatus(short token);
    // 0x060000F5  slot 7  RVA 0x026E398C
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus UnsafeGetStatus();
    // 0x060000F6  slot 5  RVA 0x026E3994
    public virtual sealed void OnCompleted(System.Action<object> continuation, object state, short token);
  }

  // token 0x02000057
  private sealed class CanceledResultSource`1
  {
    // 0x04000096
    System.Threading.CancellationToken cancellationToken;
    // 0x060000F7  slot 65535  no body
    public void .ctor(System.Threading.CancellationToken cancellationToken);
    // 0x060000F8  slot 4  no body
    public virtual sealed T GetResult(short token);
    // 0x060000F9  slot 7  no body
    private virtual sealed void Cysharp.Threading.Tasks.IUniTaskSource.GetResult(short token);
    // 0x060000FA  slot 5  no body
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus GetStatus(short token);
    // 0x060000FB  slot 8  no body
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus UnsafeGetStatus();
    // 0x060000FC  slot 6  no body
    public virtual sealed void OnCompleted(System.Action<object> continuation, object state, short token);
  }

  // token 0x02000059
  private sealed class <>c
  {
    // 0x0400009C
    <>c <>9;
    // 0x06000107  slot 65535  RVA 0x026E8BC8
    private static void .cctor();
    // 0x06000108  slot 65535  RVA 0x026E8C28
    public void .ctor();
    // 0x06000109  slot 65535  RVA 0x026E8C30
    internal int <.cctor>b__4_0();
  }

  // token 0x02000058
  private sealed class WaitUntilPromise
  {
    // 0x04000097
    Cysharp.Threading.Tasks.TaskPool<WaitUntilPromise> pool;
    // 0x04000098
    WaitUntilPromise nextNode;
    // 0x04000099
    System.Func<bool> predicate;
    // 0x0400009A
    System.Threading.CancellationToken cancellationToken;
    // 0x0400009B
    Cysharp.Threading.Tasks.UniTaskCompletionSourceCore<object> core;
    // 0x060000FD  slot 9  RVA 0x026E5CCC
    public virtual sealed WaitUntilPromise get_NextNode();
    // 0x060000FE  slot 65535  RVA 0x026E5CD4
    private static void .cctor();
    // 0x060000FF  slot 65535  RVA 0x026E5E24
    private void .ctor();
    // 0x06000100  slot 65535  RVA 0x026DFBE8
    public static Cysharp.Threading.Tasks.IUniTaskSource Create(System.Func<bool> predicate, Cysharp.Threading.Tasks.PlayerLoopTiming timing, System.Threading.CancellationToken cancellationToken, short token);
    // 0x06000101  slot 6  RVA 0x026E5E2C
    public virtual sealed void GetResult(short token);
    // 0x06000102  slot 4  RVA 0x026E5F74
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus GetStatus(short token);
    // 0x06000103  slot 7  RVA 0x026E5FD0
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus UnsafeGetStatus();
    // 0x06000104  slot 5  RVA 0x026E6070
    public virtual sealed void OnCompleted(System.Action<object> continuation, object state, short token);
    // 0x06000105  slot 8  RVA 0x026E60E4
    public virtual sealed bool MoveNext();
    // 0x06000106  slot 65535  RVA 0x026E5ED0
    private bool TryReturn();
    // 0x17000016
    public T NextNode { get; set; }
  }

  // token 0x0200005B
  private sealed class <>c
  {
    // 0x040000A2
    <>c <>9;
    // 0x06000114  slot 65535  RVA 0x026E8CA0
    private static void .cctor();
    // 0x06000115  slot 65535  RVA 0x026E8D00
    public void .ctor();
    // 0x06000116  slot 65535  RVA 0x026E8D08
    internal int <.cctor>b__4_0();
  }

  // token 0x0200005A
  private sealed class WaitWhilePromise
  {
    // 0x0400009D
    Cysharp.Threading.Tasks.TaskPool<WaitWhilePromise> pool;
    // 0x0400009E
    WaitWhilePromise nextNode;
    // 0x0400009F
    System.Func<bool> predicate;
    // 0x040000A0
    System.Threading.CancellationToken cancellationToken;
    // 0x040000A1
    Cysharp.Threading.Tasks.UniTaskCompletionSourceCore<object> core;
    // 0x0600010A  slot 9  RVA 0x026E6240
    public virtual sealed WaitWhilePromise get_NextNode();
    // 0x0600010B  slot 65535  RVA 0x026E6248
    private static void .cctor();
    // 0x0600010C  slot 65535  RVA 0x026E6398
    private void .ctor();
    // 0x0600010D  slot 65535  RVA 0x026DFDF8
    public static Cysharp.Threading.Tasks.IUniTaskSource Create(System.Func<bool> predicate, Cysharp.Threading.Tasks.PlayerLoopTiming timing, System.Threading.CancellationToken cancellationToken, short token);
    // 0x0600010E  slot 6  RVA 0x026E63A0
    public virtual sealed void GetResult(short token);
    // 0x0600010F  slot 4  RVA 0x026E64E8
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus GetStatus(short token);
    // 0x06000110  slot 7  RVA 0x026E6544
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus UnsafeGetStatus();
    // 0x06000111  slot 5  RVA 0x026E65E4
    public virtual sealed void OnCompleted(System.Action<object> continuation, object state, short token);
    // 0x06000112  slot 8  RVA 0x026E6658
    public virtual sealed bool MoveNext();
    // 0x06000113  slot 65535  RVA 0x026E6444
    private bool TryReturn();
    // 0x17000017
    public T NextNode { get; set; }
  }

  // token 0x0200005D
  private sealed class <>c
  {
    // 0x040000A7
    <T1, T2> <>9;
    // 0x040000A8
    System.Action<object> <>9__4_0;
    // 0x040000A9
    System.Action<object> <>9__4_1;
    // 0x0600011F  slot 65535  no body
    private static void .cctor();
    // 0x06000120  slot 65535  no body
    public void .ctor();
    // 0x06000121  slot 65535  no body
    internal void <.ctor>b__4_0(object state);
    // 0x06000122  slot 65535  no body
    internal void <.ctor>b__4_1(object state);
  }

  // token 0x0200005C
  private sealed class WhenAllPromise`2
  {
    // 0x040000A3
    T1 t1;
    // 0x040000A4
    T2 t2;
    // 0x040000A5
    int completedCount;
    // 0x040000A6
    Cysharp.Threading.Tasks.UniTaskCompletionSourceCore<System.ValueTuple<T1, T2>> core;
    // 0x06000117  slot 65535  no body
    public void .ctor(Cysharp.Threading.Tasks.UniTask<T1> task1, Cysharp.Threading.Tasks.UniTask<T2> task2);
    // 0x06000118  slot 65535  no body
    private static void TryInvokeContinuationT1(WhenAllPromise<T1, T2> self, Awaiter<T1> awaiter);
    // 0x06000119  slot 65535  no body
    private static void TryInvokeContinuationT2(WhenAllPromise<T1, T2> self, Awaiter<T2> awaiter);
    // 0x0600011A  slot 4  no body
    public virtual sealed System.ValueTuple<T1, T2> GetResult(short token);
    // 0x0600011B  slot 7  no body
    private virtual sealed void Cysharp.Threading.Tasks.IUniTaskSource.GetResult(short token);
    // 0x0600011C  slot 5  no body
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus GetStatus(short token);
    // 0x0600011D  slot 8  no body
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus UnsafeGetStatus();
    // 0x0600011E  slot 6  no body
    public virtual sealed void OnCompleted(System.Action<object> continuation, object state, short token);
  }

  // token 0x0200005F
  private sealed class <>c
  {
    // 0x040000AD
    <T> <>9;
    // 0x040000AE
    System.Action<object> <>9__3_0;
    // 0x0600012A  slot 65535  no body
    private static void .cctor();
    // 0x0600012B  slot 65535  no body
    public void .ctor();
    // 0x0600012C  slot 65535  no body
    internal void <.ctor>b__3_0(object state);
  }

  // token 0x0200005E
  private sealed class WhenAllPromise`1
  {
    // 0x040000AA
    T[] result;
    // 0x040000AB
    int completeCount;
    // 0x040000AC
    Cysharp.Threading.Tasks.UniTaskCompletionSourceCore<T[]> core;
    // 0x06000123  slot 65535  no body
    public void .ctor(Cysharp.Threading.Tasks.UniTask<T>[] tasks, int tasksLength);
    // 0x06000124  slot 65535  no body
    private static void TryInvokeContinuation(WhenAllPromise<T> self, Awaiter<T> awaiter, int i);
    // 0x06000125  slot 4  no body
    public virtual sealed T[] GetResult(short token);
    // 0x06000126  slot 7  no body
    private virtual sealed void Cysharp.Threading.Tasks.IUniTaskSource.GetResult(short token);
    // 0x06000127  slot 5  no body
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus GetStatus(short token);
    // 0x06000128  slot 8  no body
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus UnsafeGetStatus();
    // 0x06000129  slot 6  no body
    public virtual sealed void OnCompleted(System.Action<object> continuation, object state, short token);
  }

  // token 0x02000061
  private sealed class <>c
  {
    // 0x040000B2
    <>c <>9;
    // 0x040000B3
    System.Action<object> <>9__3_0;
    // 0x06000133  slot 65535  RVA 0x026E8D78
    private static void .cctor();
    // 0x06000134  slot 65535  RVA 0x026E8DD8
    public void .ctor();
    // 0x06000135  slot 65535  RVA 0x026E8DE0
    internal void <.ctor>b__3_0(object state);
  }

  // token 0x02000060
  private sealed class WhenAllPromise
  {
    // 0x040000AF
    int completeCount;
    // 0x040000B0
    int tasksLength;
    // 0x040000B1
    Cysharp.Threading.Tasks.UniTaskCompletionSourceCore<Cysharp.Threading.Tasks.AsyncUnit> core;
    // 0x0600012D  slot 65535  RVA 0x026E0028
    public void .ctor(Cysharp.Threading.Tasks.UniTask[] tasks, int tasksLength);
    // 0x0600012E  slot 65535  RVA 0x026E67B4
    private static void TryInvokeContinuation(WhenAllPromise self, Awaiter awaiter);
    // 0x0600012F  slot 6  RVA 0x026E6998
    public virtual sealed void GetResult(short token);
    // 0x06000130  slot 4  RVA 0x026E6A2C
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus GetStatus(short token);
    // 0x06000131  slot 7  RVA 0x026E6A88
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus UnsafeGetStatus();
    // 0x06000132  slot 5  RVA 0x026E6B28
    public virtual sealed void OnCompleted(System.Action<object> continuation, object state, short token);
  }

  // token 0x02000063
  private sealed class <>c
  {
    // 0x040000B6
    <T1, T2> <>9;
    // 0x040000B7
    System.Action<object> <>9__2_0;
    // 0x040000B8
    System.Action<object> <>9__2_1;
    // 0x0600013E  slot 65535  no body
    private static void .cctor();
    // 0x0600013F  slot 65535  no body
    public void .ctor();
    // 0x06000140  slot 65535  no body
    internal void <.ctor>b__2_0(object state);
    // 0x06000141  slot 65535  no body
    internal void <.ctor>b__2_1(object state);
  }

  // token 0x02000062
  private sealed class WhenAnyPromise`2
  {
    // 0x040000B4
    int completedCount;
    // 0x040000B5
    Cysharp.Threading.Tasks.UniTaskCompletionSourceCore<System.ValueTuple<int, T1, T2>> core;
    // 0x06000136  slot 65535  no body
    public void .ctor(Cysharp.Threading.Tasks.UniTask<T1> task1, Cysharp.Threading.Tasks.UniTask<T2> task2);
    // 0x06000137  slot 65535  no body
    private static void TryInvokeContinuationT1(WhenAnyPromise<T1, T2> self, Awaiter<T1> awaiter);
    // 0x06000138  slot 65535  no body
    private static void TryInvokeContinuationT2(WhenAnyPromise<T1, T2> self, Awaiter<T2> awaiter);
    // 0x06000139  slot 4  no body
    public virtual sealed System.ValueTuple<int, T1, T2> GetResult(short token);
    // 0x0600013A  slot 5  no body
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus GetStatus(short token);
    // 0x0600013B  slot 6  no body
    public virtual sealed void OnCompleted(System.Action<object> continuation, object state, short token);
    // 0x0600013C  slot 8  no body
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus UnsafeGetStatus();
    // 0x0600013D  slot 7  no body
    private virtual sealed void Cysharp.Threading.Tasks.IUniTaskSource.GetResult(short token);
  }

  // token 0x02000064
  private sealed class IsCanceledSource
  {
    // 0x040000B9
    Cysharp.Threading.Tasks.IUniTaskSource source;
    // 0x06000142  slot 65535  RVA 0x026E07C8
    public void .ctor(Cysharp.Threading.Tasks.IUniTaskSource source);
    // 0x06000143  slot 4  RVA 0x026E4FB0
    public virtual sealed bool GetResult(short token);
    // 0x06000144  slot 7  RVA 0x026E50F4
    private virtual sealed void Cysharp.Threading.Tasks.IUniTaskSource.GetResult(short token);
    // 0x06000145  slot 5  RVA 0x026E50F8
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus GetStatus(short token);
    // 0x06000146  slot 8  RVA 0x026E51B4
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus UnsafeGetStatus();
    // 0x06000147  slot 6  RVA 0x026E5264
    public virtual sealed void OnCompleted(System.Action<object> continuation, object state, short token);
  }

  // token 0x02000065
  private sealed class MemoizeSource
  {
    // 0x040000BA
    Cysharp.Threading.Tasks.IUniTaskSource source;
    // 0x040000BB
    System.Runtime.ExceptionServices.ExceptionDispatchInfo exception;
    // 0x040000BC
    Cysharp.Threading.Tasks.UniTaskStatus status;
    // 0x06000148  slot 65535  RVA 0x026E09DC
    public void .ctor(Cysharp.Threading.Tasks.IUniTaskSource source);
    // 0x06000149  slot 6  RVA 0x026E533C
    public virtual sealed void GetResult(short token);
    // 0x0600014A  slot 4  RVA 0x026E5554
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus GetStatus(short token);
    // 0x0600014B  slot 5  RVA 0x026E5620
    public virtual sealed void OnCompleted(System.Action<object> continuation, object state, short token);
    // 0x0600014C  slot 7  RVA 0x026E5730
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus UnsafeGetStatus();
  }

  // token 0x02000066
  public sealed struct Awaiter
  {
    // 0x040000BD
    Cysharp.Threading.Tasks.UniTask task;
    // 0x0600014D  slot 65535  RVA 0x026E3468
    public void .ctor(Cysharp.Threading.Tasks.UniTask task);
    // 0x0600014E  slot 65535  RVA 0x026E3474
    public bool get_IsCompleted();
    // 0x0600014F  slot 65535  RVA 0x026E3538
    public void GetResult();
    // 0x06000150  slot 5  RVA 0x026E35F8
    public virtual sealed void OnCompleted(System.Action continuation);
    // 0x06000151  slot 4  RVA 0x026E3718
    public virtual sealed void UnsafeOnCompleted(System.Action continuation);
    // 0x06000152  slot 65535  RVA 0x026E3838
    public void SourceOnCompleted(System.Action<object> continuation, object state);
    // 0x17000018
    public T IsCompleted { get; set; }
  }

  // token 0x02000067
  private sealed class <>c
  {
    // 0x040000BE
    <>c <>9;
    // 0x06000153  slot 65535  RVA 0x026E3364
    private static void .cctor();
    // 0x06000154  slot 65535  RVA 0x026E33C4
    public void .ctor();
    // 0x06000155  slot 65535  RVA 0x026E33CC
    internal Cysharp.Threading.Tasks.UniTask <.cctor>b__176_0();
  }

namespace Cysharp.Threading.Tasks
{
  // token 0x02000046
  public sealed struct UniTask
  {
    // 0x04000062
    Cysharp.Threading.Tasks.UniTask CanceledUniTask;
    // 0x04000063
    Cysharp.Threading.Tasks.UniTask CompletedTask;
    // 0x04000064
    Cysharp.Threading.Tasks.IUniTaskSource source;
    // 0x04000065
    short token;
    // 0x06000077  slot 65535  RVA 0x026DE99C
    public static Cysharp.Threading.Tasks.YieldAwaitable Yield();
    // 0x06000078  slot 65535  RVA 0x026DE9A4
    public static Cysharp.Threading.Tasks.YieldAwaitable Yield(Cysharp.Threading.Tasks.PlayerLoopTiming timing);
    // 0x06000079  slot 65535  RVA 0x026DE9AC
    public static Cysharp.Threading.Tasks.UniTask Yield(System.Threading.CancellationToken cancellationToken);
    // 0x0600007A  slot 65535  RVA 0x026DEBA0
    public static Cysharp.Threading.Tasks.UniTask Yield(Cysharp.Threading.Tasks.PlayerLoopTiming timing, System.Threading.CancellationToken cancellationToken);
    // 0x0600007B  slot 65535  RVA 0x026DEC20
    public static Cysharp.Threading.Tasks.UniTask NextFrame();
    // 0x0600007C  slot 65535  RVA 0x026DEE84
    public static Cysharp.Threading.Tasks.UniTask DelayFrame(int delayFrameCount, Cysharp.Threading.Tasks.PlayerLoopTiming delayTiming, System.Threading.CancellationToken cancellationToken);
    // 0x0600007D  slot 65535  RVA 0x026DF13C
    public static Cysharp.Threading.Tasks.UniTask Delay(int millisecondsDelay, bool ignoreTimeScale, Cysharp.Threading.Tasks.PlayerLoopTiming delayTiming, System.Threading.CancellationToken cancellationToken);
    // 0x0600007E  slot 65535  RVA 0x026DF204
    public static Cysharp.Threading.Tasks.UniTask Delay(System.TimeSpan delayTimeSpan, bool ignoreTimeScale, Cysharp.Threading.Tasks.PlayerLoopTiming delayTiming, System.Threading.CancellationToken cancellationToken);
    // 0x0600007F  slot 65535  RVA 0x026DF290
    public static Cysharp.Threading.Tasks.UniTask Delay(System.TimeSpan delayTimeSpan, Cysharp.Threading.Tasks.DelayType delayType, Cysharp.Threading.Tasks.PlayerLoopTiming delayTiming, System.Threading.CancellationToken cancellationToken);
    // 0x06000080  slot 65535  RVA 0x026D8394
    public static Cysharp.Threading.Tasks.UniTask FromException(System.Exception ex);
    // 0x06000081  slot 65535  no body
    public static Cysharp.Threading.Tasks.UniTask<T> FromException(System.Exception ex);
    // 0x06000082  slot 65535  no body
    public static Cysharp.Threading.Tasks.UniTask<T> FromResult(T value);
    // 0x06000083  slot 65535  RVA 0x026DF9F8
    public static Cysharp.Threading.Tasks.UniTask FromCanceled(System.Threading.CancellationToken cancellationToken);
    // 0x06000084  slot 65535  no body
    public static Cysharp.Threading.Tasks.UniTask<T> FromCanceled(System.Threading.CancellationToken cancellationToken);
    // 0x06000085  slot 65535  no body
    public static Cysharp.Threading.Tasks.AsyncLazy<T> Lazy(System.Func<Cysharp.Threading.Tasks.UniTask<T>> factory);
    // 0x06000086  slot 65535  RVA 0x026DFB44
    public static Cysharp.Threading.Tasks.SwitchToMainThreadAwaitable SwitchToMainThread(System.Threading.CancellationToken cancellationToken);
    // 0x06000087  slot 65535  RVA 0x026DFB50
    public static Cysharp.Threading.Tasks.SwitchToThreadPoolAwaitable SwitchToThreadPool();
    // 0x06000088  slot 65535  RVA 0x026DFB58
    public static Cysharp.Threading.Tasks.UniTask WaitUntil(System.Func<bool> predicate, Cysharp.Threading.Tasks.PlayerLoopTiming timing, System.Threading.CancellationToken cancellationToken);
    // 0x06000089  slot 65535  RVA 0x026DFD68
    public static Cysharp.Threading.Tasks.UniTask WaitWhile(System.Func<bool> predicate, Cysharp.Threading.Tasks.PlayerLoopTiming timing, System.Threading.CancellationToken cancellationToken);
    // 0x0600008A  slot 65535  no body
    public static Cysharp.Threading.Tasks.UniTask<System.ValueTuple<T1, T2>> WhenAll(Cysharp.Threading.Tasks.UniTask<T1> task1, Cysharp.Threading.Tasks.UniTask<T2> task2);
    // 0x0600008B  slot 65535  no body
    public static Cysharp.Threading.Tasks.UniTask<T[]> WhenAll(System.Collections.Generic.IEnumerable<Cysharp.Threading.Tasks.UniTask<T>> tasks);
    // 0x0600008C  slot 65535  RVA 0x026DFF78
    public static Cysharp.Threading.Tasks.UniTask WhenAll(Cysharp.Threading.Tasks.UniTask[] tasks);
    // 0x0600008D  slot 65535  RVA 0x026E0448
    public static Cysharp.Threading.Tasks.UniTask WhenAll(System.Collections.Generic.IEnumerable<Cysharp.Threading.Tasks.UniTask> tasks);
    // 0x0600008E  slot 65535  no body
    public static Cysharp.Threading.Tasks.UniTask<System.ValueTuple<int, T1, T2>> WhenAny(Cysharp.Threading.Tasks.UniTask<T1> task1, Cysharp.Threading.Tasks.UniTask<T2> task2);
    // 0x0600008F  slot 65535  RVA 0x026E055C
    public void .ctor(Cysharp.Threading.Tasks.IUniTaskSource source, short token);
    // 0x06000090  slot 65535  RVA 0x026E0568
    public Cysharp.Threading.Tasks.UniTaskStatus get_Status();
    // 0x06000091  slot 65535  RVA 0x026E0628
    public Awaiter GetAwaiter();
    // 0x06000092  slot 65535  RVA 0x026E0634
    public Cysharp.Threading.Tasks.UniTask<bool> SuppressCancellationThrow();
    // 0x06000093  slot 3  RVA 0x026E07F4
    public virtual string ToString();
    // 0x06000094  slot 65535  RVA 0x026E095C
    public Cysharp.Threading.Tasks.UniTask Preserve();
    // 0x06000095  slot 65535  RVA 0x026E0A08
    private static void .cctor();
    // 0x1700000F
    public ReturnType Status { get; set; }
  }
}

namespace Cysharp.Threading.Tasks
{
  // token 0x02000068
  public sealed enum DelayType
  {
    // 0x040000BF
    int value__;
    // 0x040000C0
    Cysharp.Threading.Tasks.DelayType DeltaTime;
    // 0x040000C1
    Cysharp.Threading.Tasks.DelayType UnscaledDeltaTime;
    // 0x040000C2
    Cysharp.Threading.Tasks.DelayType Realtime;
  }
}

  // token 0x0200006A
  public sealed struct Awaiter
  {
    // 0x040000C4
    Cysharp.Threading.Tasks.PlayerLoopTiming timing;
    // 0x06000158  slot 65535  RVA 0x026E8694
    public void .ctor(Cysharp.Threading.Tasks.PlayerLoopTiming timing);
    // 0x06000159  slot 65535  RVA 0x026E869C
    public bool get_IsCompleted();
    // 0x0600015A  slot 65535  RVA 0x026E86A4
    public void GetResult();
    // 0x0600015B  slot 5  RVA 0x026E86A8
    public virtual sealed void OnCompleted(System.Action continuation);
    // 0x0600015C  slot 4  RVA 0x026E871C
    public virtual sealed void UnsafeOnCompleted(System.Action continuation);
    // 0x17000019
    public T IsCompleted { get; set; }
  }

namespace Cysharp.Threading.Tasks
{
  // token 0x02000069
  public sealed struct YieldAwaitable
  {
    // 0x040000C3
    Cysharp.Threading.Tasks.PlayerLoopTiming timing;
    // 0x06000156  slot 65535  RVA 0x026E29D0
    public void .ctor(Cysharp.Threading.Tasks.PlayerLoopTiming timing);
    // 0x06000157  slot 65535  RVA 0x026E29D8
    public Awaiter GetAwaiter();
  }
}

namespace Cysharp.Threading.Tasks
{
  // token 0x0200006B
  internal sealed interface CompletedTasks
  {
    // 0x040000C5
    Cysharp.Threading.Tasks.UniTask<Cysharp.Threading.Tasks.AsyncUnit> AsyncUnit;
    // 0x040000C6
    Cysharp.Threading.Tasks.UniTask<bool> True;
    // 0x040000C7
    Cysharp.Threading.Tasks.UniTask<bool> False;
    // 0x040000C8
    Cysharp.Threading.Tasks.UniTask<int> Zero;
    // 0x040000C9
    Cysharp.Threading.Tasks.UniTask<int> MinusOne;
    // 0x040000CA
    Cysharp.Threading.Tasks.UniTask<int> One;
    // 0x0600015D  slot 65535  RVA 0x026DA80C
    private static void .cctor();
  }
}

  // token 0x0200006D
  public sealed struct Awaiter
  {
    // 0x040000CD
    Cysharp.Threading.Tasks.PlayerLoopTiming playerLoopTiming;
    // 0x040000CE
    System.Threading.CancellationToken cancellationToken;
    // 0x06000160  slot 65535  RVA 0x026DE830
    public void .ctor(Cysharp.Threading.Tasks.PlayerLoopTiming playerLoopTiming, System.Threading.CancellationToken cancellationToken);
    // 0x06000161  slot 65535  RVA 0x026E2FA0
    public bool get_IsCompleted();
    // 0x06000162  slot 65535  RVA 0x026E306C
    public void GetResult();
    // 0x06000163  slot 5  RVA 0x026E3098
    public virtual sealed void OnCompleted(System.Action continuation);
    // 0x06000164  slot 4  RVA 0x026E310C
    public virtual sealed void UnsafeOnCompleted(System.Action continuation);
    // 0x1700001A
    public T IsCompleted { get; set; }
  }

namespace Cysharp.Threading.Tasks
{
  // token 0x0200006C
  public sealed struct SwitchToMainThreadAwaitable
  {
    // 0x040000CB
    Cysharp.Threading.Tasks.PlayerLoopTiming playerLoopTiming;
    // 0x040000CC
    System.Threading.CancellationToken cancellationToken;
    // 0x0600015E  slot 65535  RVA 0x026DE814
    public void .ctor(Cysharp.Threading.Tasks.PlayerLoopTiming playerLoopTiming, System.Threading.CancellationToken cancellationToken);
    // 0x0600015F  slot 65535  RVA 0x026DE820
    public Awaiter GetAwaiter();
  }
}

  // token 0x0200006F
  public sealed struct Awaiter
  {
    // 0x040000CF
    System.Threading.WaitCallback switchToCallback;
    // 0x06000166  slot 65535  RVA 0x026E3180
    public bool get_IsCompleted();
    // 0x06000167  slot 65535  RVA 0x026E3188
    public void GetResult();
    // 0x06000168  slot 5  RVA 0x026E318C
    public virtual sealed void OnCompleted(System.Action continuation);
    // 0x06000169  slot 4  RVA 0x026E31FC
    public virtual sealed void UnsafeOnCompleted(System.Action continuation);
    // 0x0600016A  slot 65535  RVA 0x026E326C
    private static void Callback(object state);
    // 0x0600016B  slot 65535  RVA 0x026E32D4
    private static void .cctor();
    // 0x1700001B
    public T IsCompleted { get; set; }
  }

namespace Cysharp.Threading.Tasks
{
  // token 0x0200006E
  public sealed struct SwitchToThreadPoolAwaitable
  {
    // 0x06000165  slot 65535  RVA 0x026DE83C
    public Awaiter GetAwaiter();
  }
}

namespace Cysharp.Threading.Tasks
{
  // token 0x02000070
  internal sealed interface AwaiterActions
  {
    // 0x040000D0
    System.Action<object> InvokeContinuationDelegate;
    // 0x0600016C  slot 65535  RVA 0x026DA44C
    private static void Continuation(object state);
    // 0x0600016D  slot 65535  RVA 0x026DA4B4
    private static void .cctor();
  }
}

  // token 0x02000072
  private sealed class IsCanceledSource
  {
    // 0x040000D4
    Cysharp.Threading.Tasks.IUniTaskSource<T> source;
    // 0x06000177  slot 65535  no body
    public void .ctor(Cysharp.Threading.Tasks.IUniTaskSource<T> source);
    // 0x06000178  slot 4  no body
    public virtual sealed System.ValueTuple<bool, T> GetResult(short token);
    // 0x06000179  slot 7  no body
    private virtual sealed void Cysharp.Threading.Tasks.IUniTaskSource.GetResult(short token);
    // 0x0600017A  slot 5  no body
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus GetStatus(short token);
    // 0x0600017B  slot 8  no body
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus UnsafeGetStatus();
    // 0x0600017C  slot 6  no body
    public virtual sealed void OnCompleted(System.Action<object> continuation, object state, short token);
  }

  // token 0x02000073
  private sealed class MemoizeSource
  {
    // 0x040000D5
    Cysharp.Threading.Tasks.IUniTaskSource<T> source;
    // 0x040000D6
    T result;
    // 0x040000D7
    System.Runtime.ExceptionServices.ExceptionDispatchInfo exception;
    // 0x040000D8
    Cysharp.Threading.Tasks.UniTaskStatus status;
    // 0x0600017D  slot 65535  no body
    public void .ctor(Cysharp.Threading.Tasks.IUniTaskSource<T> source);
    // 0x0600017E  slot 4  no body
    public virtual sealed T GetResult(short token);
    // 0x0600017F  slot 7  no body
    private virtual sealed void Cysharp.Threading.Tasks.IUniTaskSource.GetResult(short token);
    // 0x06000180  slot 5  no body
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus GetStatus(short token);
    // 0x06000181  slot 6  no body
    public virtual sealed void OnCompleted(System.Action<object> continuation, object state, short token);
    // 0x06000182  slot 8  no body
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus UnsafeGetStatus();
  }

  // token 0x02000074
  public sealed struct Awaiter
  {
    // 0x040000D9
    Cysharp.Threading.Tasks.UniTask<T> task;
    // 0x06000183  slot 65535  no body
    public void .ctor(Cysharp.Threading.Tasks.UniTask<T> task);
    // 0x06000184  slot 65535  no body
    public bool get_IsCompleted();
    // 0x06000185  slot 65535  no body
    public T GetResult();
    // 0x06000186  slot 5  no body
    public virtual sealed void OnCompleted(System.Action continuation);
    // 0x06000187  slot 4  no body
    public virtual sealed void UnsafeOnCompleted(System.Action continuation);
    // 0x06000188  slot 65535  no body
    public void SourceOnCompleted(System.Action<object> continuation, object state);
    // 0x1700001D
    public T IsCompleted { get; set; }
  }

namespace Cysharp.Threading.Tasks
{
  // token 0x02000071
  public sealed struct UniTask`1
  {
    // 0x040000D1
    Cysharp.Threading.Tasks.IUniTaskSource<T> source;
    // 0x040000D2
    T result;
    // 0x040000D3
    short token;
    // 0x0600016E  slot 65535  no body
    public void .ctor(T result);
    // 0x0600016F  slot 65535  no body
    public void .ctor(Cysharp.Threading.Tasks.IUniTaskSource<T> source, short token);
    // 0x06000170  slot 65535  no body
    public Cysharp.Threading.Tasks.UniTaskStatus get_Status();
    // 0x06000171  slot 65535  no body
    public Awaiter<T> GetAwaiter();
    // 0x06000172  slot 65535  no body
    public Cysharp.Threading.Tasks.UniTask<T> Preserve();
    // 0x06000173  slot 65535  no body
    public Cysharp.Threading.Tasks.UniTask AsUniTask();
    // 0x06000174  slot 65535  no body
    public static Cysharp.Threading.Tasks.UniTask op_Implicit(Cysharp.Threading.Tasks.UniTask<T> self);
    // 0x06000175  slot 65535  no body
    public Cysharp.Threading.Tasks.UniTask<System.ValueTuple<bool, T>> SuppressCancellationThrow();
    // 0x06000176  slot 3  no body
    public virtual string ToString();
    // 0x1700001C
    public T Status { get; set; }
  }
}

namespace Cysharp.Threading.Tasks
{
  // token 0x02000075
  internal class ExceptionHolder
  {
    // 0x040000DA
    System.Runtime.ExceptionServices.ExceptionDispatchInfo exception;
    // 0x040000DB
    bool calledGet;
    // 0x06000189  slot 65535  RVA 0x026DB048
    public void .ctor(System.Runtime.ExceptionServices.ExceptionDispatchInfo exception);
    // 0x0600018A  slot 65535  RVA 0x026DB074
    public System.Runtime.ExceptionServices.ExceptionDispatchInfo GetException();
    // 0x0600018B  slot 1  RVA 0x026DB0F0
    protected virtual void Finalize();
  }
}

namespace Cysharp.Threading.Tasks
{
  // token 0x02000076
  public sealed struct UniTaskCompletionSourceCore`1
  {
    // 0x040000DC
    TResult result;
    // 0x040000DD
    object error;
    // 0x040000DE
    short version;
    // 0x040000DF
    bool hasUnhandledError;
    // 0x040000E0
    int completedCount;
    // 0x040000E1
    System.Action<object> continuation;
    // 0x040000E2
    object continuationState;
    // 0x0600018C  slot 65535  no body
    public void Reset();
    // 0x0600018D  slot 65535  no body
    private void ReportUnhandledError();
    // 0x0600018E  slot 65535  no body
    public bool TrySetResult(TResult result);
    // 0x0600018F  slot 65535  no body
    public bool TrySetException(System.Exception error);
    // 0x06000190  slot 65535  no body
    public bool TrySetCanceled(System.Threading.CancellationToken cancellationToken);
    // 0x06000191  slot 65535  no body
    public short get_Version();
    // 0x06000192  slot 65535  no body
    public Cysharp.Threading.Tasks.UniTaskStatus GetStatus(short token);
    // 0x06000193  slot 65535  no body
    public Cysharp.Threading.Tasks.UniTaskStatus UnsafeGetStatus();
    // 0x06000194  slot 65535  no body
    public TResult GetResult(short token);
    // 0x06000195  slot 65535  no body
    public void OnCompleted(System.Action<object> continuation, object state, short token);
    // 0x06000196  slot 65535  no body
    private void ValidateToken(short token);
    // 0x1700001E
    public T Version { get; set; }
  }
}

namespace Cysharp.Threading.Tasks
{
  // token 0x02000077
  internal sealed interface UniTaskCompletionSourceCoreShared
  {
    // 0x040000E3
    System.Action<object> s_sentinel;
    // 0x06000197  slot 65535  RVA 0x026E1378
    private static void CompletionSentinel(object _);
    // 0x06000198  slot 65535  RVA 0x026E13CC
    private static void .cctor();
  }
}

  // token 0x02000079
  private sealed class <>c
  {
    // 0x040000E7
    <>c <>9;
    // 0x060001A6  slot 65535  RVA 0x026E2B6C
    private static void .cctor();
    // 0x060001A7  slot 65535  RVA 0x026E2BCC
    public void .ctor();
    // 0x060001A8  slot 65535  RVA 0x026E2BD4
    internal int <.cctor>b__4_0();
  }

namespace Cysharp.Threading.Tasks
{
  // token 0x02000078
  public class AutoResetUniTaskCompletionSource
  {
    // 0x040000E4
    Cysharp.Threading.Tasks.TaskPool<Cysharp.Threading.Tasks.AutoResetUniTaskCompletionSource> pool;
    // 0x040000E5
    Cysharp.Threading.Tasks.AutoResetUniTaskCompletionSource nextNode;
    // 0x040000E6
    Cysharp.Threading.Tasks.UniTaskCompletionSourceCore<Cysharp.Threading.Tasks.AsyncUnit> core;
    // 0x06000199  slot 8  RVA 0x026D9C88
    public virtual sealed Cysharp.Threading.Tasks.AutoResetUniTaskCompletionSource get_NextNode();
    // 0x0600019A  slot 65535  RVA 0x026D9C90
    private static void .cctor();
    // 0x0600019B  slot 65535  RVA 0x026D9F40
    private void .ctor();
    // 0x0600019C  slot 65535  RVA 0x026D9F48
    public static Cysharp.Threading.Tasks.AutoResetUniTaskCompletionSource Create();
    // 0x0600019D  slot 65535  RVA 0x026D9FF4
    public static Cysharp.Threading.Tasks.AutoResetUniTaskCompletionSource CreateFromCanceled(System.Threading.CancellationToken cancellationToken, short token);
    // 0x0600019E  slot 65535  RVA 0x026DA0E8
    public Cysharp.Threading.Tasks.UniTask get_Task();
    // 0x0600019F  slot 9  RVA 0x026DA12C
    public virtual sealed bool TrySetResult();
    // 0x060001A0  slot 10  RVA 0x026DA08C
    public virtual sealed bool TrySetCanceled(System.Threading.CancellationToken cancellationToken);
    // 0x060001A1  slot 6  RVA 0x026DA198
    public virtual sealed void GetResult(short token);
    // 0x060001A2  slot 4  RVA 0x026DA2DC
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus GetStatus(short token);
    // 0x060001A3  slot 7  RVA 0x026DA338
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus UnsafeGetStatus();
    // 0x060001A4  slot 5  RVA 0x026DA3D8
    public virtual sealed void OnCompleted(System.Action<object> continuation, object state, short token);
    // 0x060001A5  slot 65535  RVA 0x026DA23C
    private bool TryReturn();
    // 0x1700001F
    public T NextNode { get; set; }
    // 0x17000020
    public T Task { get; set; }
  }
}

  // token 0x0200007B
  private sealed class <>c
  {
    // 0x040000EB
    <T> <>9;
    // 0x060001B5  slot 65535  no body
    private static void .cctor();
    // 0x060001B6  slot 65535  no body
    public void .ctor();
    // 0x060001B7  slot 65535  no body
    internal int <.cctor>b__4_0();
  }

namespace Cysharp.Threading.Tasks
{
  // token 0x0200007A
  public class AutoResetUniTaskCompletionSource`1
  {
    // 0x040000E8
    Cysharp.Threading.Tasks.TaskPool<Cysharp.Threading.Tasks.AutoResetUniTaskCompletionSource<T>> pool;
    // 0x040000E9
    Cysharp.Threading.Tasks.AutoResetUniTaskCompletionSource<T> nextNode;
    // 0x040000EA
    Cysharp.Threading.Tasks.UniTaskCompletionSourceCore<T> core;
    // 0x060001A9  slot 9  no body
    public virtual sealed Cysharp.Threading.Tasks.AutoResetUniTaskCompletionSource<T> get_NextNode();
    // 0x060001AA  slot 65535  no body
    private static void .cctor();
    // 0x060001AB  slot 65535  no body
    private void .ctor();
    // 0x060001AC  slot 65535  no body
    public static Cysharp.Threading.Tasks.AutoResetUniTaskCompletionSource<T> Create();
    // 0x060001AD  slot 65535  no body
    public Cysharp.Threading.Tasks.UniTask<T> get_Task();
    // 0x060001AE  slot 10  no body
    public virtual sealed bool TrySetResult(T result);
    // 0x060001AF  slot 4  no body
    public virtual sealed T GetResult(short token);
    // 0x060001B0  slot 7  no body
    private virtual sealed void Cysharp.Threading.Tasks.IUniTaskSource.GetResult(short token);
    // 0x060001B1  slot 5  no body
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus GetStatus(short token);
    // 0x060001B2  slot 8  no body
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus UnsafeGetStatus();
    // 0x060001B3  slot 6  no body
    public virtual sealed void OnCompleted(System.Action<object> continuation, object state, short token);
    // 0x060001B4  slot 65535  no body
    private bool TryReturn();
    // 0x17000021
    public T NextNode { get; set; }
    // 0x17000022
    public T Task { get; set; }
  }
}

namespace Cysharp.Threading.Tasks
{
  // token 0x0200007C
  public class UniTaskCompletionSource
  {
    // 0x040000EC
    System.Threading.CancellationToken cancellationToken;
    // 0x040000ED
    Cysharp.Threading.Tasks.ExceptionHolder exception;
    // 0x040000EE
    object gate;
    // 0x040000EF
    System.Action<object> singleContinuation;
    // 0x040000F0
    object singleState;
    // 0x040000F1
    System.Collections.Generic.List<System.ValueTuple<System.Action<object>, object>> secondaryContinuationList;
    // 0x040000F2
    int intStatus;
    // 0x040000F3
    bool handled;
    // 0x060001B8  slot 65535  RVA 0x026CCE68
    public void .ctor();
    // 0x060001B9  slot 65535  RVA 0x026E0B18
    internal void MarkHandled();
    // 0x060001BA  slot 65535  RVA 0x026CD000
    public Cysharp.Threading.Tasks.UniTask get_Task();
    // 0x060001BB  slot 8  RVA 0x026D0728
    public virtual sealed bool TrySetResult();
    // 0x060001BC  slot 9  RVA 0x026E1030
    public virtual sealed bool TrySetCanceled(System.Threading.CancellationToken cancellationToken);
    // 0x060001BD  slot 10  RVA 0x026D0730
    public virtual sealed bool TrySetException(System.Exception exception);
    // 0x060001BE  slot 6  RVA 0x026E1050
    public virtual sealed void GetResult(short token);
    // 0x060001BF  slot 4  RVA 0x026E113C
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus GetStatus(short token);
    // 0x060001C0  slot 7  RVA 0x026E1144
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus UnsafeGetStatus();
    // 0x060001C1  slot 5  RVA 0x026E114C
    public virtual sealed void OnCompleted(System.Action<object> continuation, object state, short token);
    // 0x060001C2  slot 65535  RVA 0x026E0B30
    private bool TrySignalCompletion(Cysharp.Threading.Tasks.UniTaskStatus status);
    // 0x17000023
    public T Task { get; set; }
  }
}

namespace Cysharp.Threading.Tasks
{
  // token 0x0200007D
  public class UniTaskCompletionSource`1
  {
    // 0x040000F4
    System.Threading.CancellationToken cancellationToken;
    // 0x040000F5
    T result;
    // 0x040000F6
    Cysharp.Threading.Tasks.ExceptionHolder exception;
    // 0x040000F7
    object gate;
    // 0x040000F8
    System.Action<object> singleContinuation;
    // 0x040000F9
    object singleState;
    // 0x040000FA
    System.Collections.Generic.List<System.ValueTuple<System.Action<object>, object>> secondaryContinuationList;
    // 0x040000FB
    int intStatus;
    // 0x040000FC
    bool handled;
    // 0x060001C3  slot 65535  no body
    public void .ctor();
    // 0x060001C4  slot 65535  no body
    internal void MarkHandled();
    // 0x060001C5  slot 65535  no body
    public Cysharp.Threading.Tasks.UniTask<T> get_Task();
    // 0x060001C6  slot 9  no body
    public virtual sealed bool TrySetResult(T result);
    // 0x060001C7  slot 10  no body
    public virtual sealed bool TrySetCanceled(System.Threading.CancellationToken cancellationToken);
    // 0x060001C8  slot 11  no body
    public virtual sealed bool TrySetException(System.Exception exception);
    // 0x060001C9  slot 4  no body
    public virtual sealed T GetResult(short token);
    // 0x060001CA  slot 7  no body
    private virtual sealed void Cysharp.Threading.Tasks.IUniTaskSource.GetResult(short token);
    // 0x060001CB  slot 5  no body
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus GetStatus(short token);
    // 0x060001CC  slot 8  no body
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus UnsafeGetStatus();
    // 0x060001CD  slot 6  no body
    public virtual sealed void OnCompleted(System.Action<object> continuation, object state, short token);
    // 0x060001CE  slot 65535  no body
    private bool TrySignalCompletion(Cysharp.Threading.Tasks.UniTaskStatus status);
    // 0x17000024
    public T Task { get; set; }
  }
}

  // token 0x02000080
  private sealed struct <RunTask>d__5
  {
    // 0x04000101
    int <>1__state;
    // 0x04000102
    Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder <>t__builder;
    // 0x04000103
    Cysharp.Threading.Tasks.UniTask task;
    // 0x04000104
    AttachExternalCancellationSource <>4__this;
    // 0x04000105
    Awaiter <>u__1;
    // 0x060001E3  slot 4  RVA 0x026E902C
    private virtual sealed void MoveNext();
    // 0x060001E4  slot 5  RVA 0x026E969C
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x0200007F
  private sealed class AttachExternalCancellationSource
  {
    // 0x040000FD
    System.Action<object> cancellationCallbackDelegate;
    // 0x040000FE
    System.Threading.CancellationToken cancellationToken;
    // 0x040000FF
    System.Threading.CancellationTokenRegistration tokenRegistration;
    // 0x04000100
    Cysharp.Threading.Tasks.UniTaskCompletionSourceCore<Cysharp.Threading.Tasks.AsyncUnit> core;
    // 0x060001DB  slot 65535  RVA 0x026E1718
    public void .ctor(Cysharp.Threading.Tasks.UniTask task, System.Threading.CancellationToken cancellationToken);
    // 0x060001DC  slot 65535  RVA 0x026E7EB8
    private Cysharp.Threading.Tasks.UniTaskVoid RunTask(Cysharp.Threading.Tasks.UniTask task);
    // 0x060001DD  slot 65535  RVA 0x026E7F50
    private static void CancellationCallback(object state);
    // 0x060001DE  slot 6  RVA 0x026E7FD4
    public virtual sealed void GetResult(short token);
    // 0x060001DF  slot 4  RVA 0x026E8030
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus GetStatus(short token);
    // 0x060001E0  slot 5  RVA 0x026E808C
    public virtual sealed void OnCompleted(System.Action<object> continuation, object state, short token);
    // 0x060001E1  slot 7  RVA 0x026E8100
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus UnsafeGetStatus();
    // 0x060001E2  slot 65535  RVA 0x026E81A0
    private static void .cctor();
  }

  // token 0x02000082
  private sealed struct <RunTask>d__5
  {
    // 0x0400010A
    int <>1__state;
    // 0x0400010B
    Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder <>t__builder;
    // 0x0400010C
    Cysharp.Threading.Tasks.UniTask<T> task;
    // 0x0400010D
    AttachExternalCancellationSource<T> <>4__this;
    // 0x0400010E
    Awaiter<T> <>u__1;
    // 0x060001EE  slot 4  no body
    private virtual sealed void MoveNext();
    // 0x060001EF  slot 5  no body
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x02000081
  private sealed class AttachExternalCancellationSource`1
  {
    // 0x04000106
    System.Action<object> cancellationCallbackDelegate;
    // 0x04000107
    System.Threading.CancellationToken cancellationToken;
    // 0x04000108
    System.Threading.CancellationTokenRegistration tokenRegistration;
    // 0x04000109
    Cysharp.Threading.Tasks.UniTaskCompletionSourceCore<T> core;
    // 0x060001E5  slot 65535  no body
    public void .ctor(Cysharp.Threading.Tasks.UniTask<T> task, System.Threading.CancellationToken cancellationToken);
    // 0x060001E6  slot 65535  no body
    private Cysharp.Threading.Tasks.UniTaskVoid RunTask(Cysharp.Threading.Tasks.UniTask<T> task);
    // 0x060001E7  slot 65535  no body
    private static void CancellationCallback(object state);
    // 0x060001E8  slot 7  no body
    private virtual sealed void Cysharp.Threading.Tasks.IUniTaskSource.GetResult(short token);
    // 0x060001E9  slot 4  no body
    public virtual sealed T GetResult(short token);
    // 0x060001EA  slot 5  no body
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus GetStatus(short token);
    // 0x060001EB  slot 6  no body
    public virtual sealed void OnCompleted(System.Action<object> continuation, object state, short token);
    // 0x060001EC  slot 8  no body
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus UnsafeGetStatus();
    // 0x060001ED  slot 65535  no body
    private static void .cctor();
  }

  // token 0x02000083
  private sealed class <>c
  {
    // 0x0400010F
    <>c <>9;
    // 0x04000110
    System.Action<object> <>9__48_0;
    // 0x060001F0  slot 65535  RVA 0x026E7044
    private static void .cctor();
    // 0x060001F1  slot 65535  RVA 0x026E70A4
    public void .ctor();
    // 0x060001F2  slot 65535  RVA 0x026E70AC
    internal void <Forget>b__48_0(object state);
  }

  // token 0x02000084
  private sealed struct <TimeoutWithoutException>d__46
  {
    // 0x04000111
    int <>1__state;
    // 0x04000112
    Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<bool> <>t__builder;
    // 0x04000113
    System.TimeSpan timeout;
    // 0x04000114
    Cysharp.Threading.Tasks.DelayType delayType;
    // 0x04000115
    Cysharp.Threading.Tasks.PlayerLoopTiming timeoutCheckTiming;
    // 0x04000116
    Cysharp.Threading.Tasks.UniTask task;
    // 0x04000117
    System.Threading.CancellationTokenSource taskCancellationTokenSource;
    // 0x04000118
    System.Threading.CancellationTokenSource <delayCancellationTokenSource>5__2;
    // 0x04000119
    Awaiter<System.ValueTuple<int, bool, bool>> <>u__1;
    // 0x060001F3  slot 4  RVA 0x026E774C
    private virtual sealed void MoveNext();
    // 0x060001F4  slot 5  RVA 0x026E7E5C
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x02000085
  private sealed class <>c__51`1
  {
    // 0x0400011A
    <T> <>9;
    // 0x0400011B
    System.Action<object> <>9__51_0;
    // 0x060001F5  slot 65535  no body
    private static void .cctor();
    // 0x060001F6  slot 65535  no body
    public void .ctor();
    // 0x060001F7  slot 65535  no body
    internal void <Forget>b__51_0(object state);
  }

  // token 0x02000086
  private sealed struct <ContinueWith>d__54`1
  {
    // 0x0400011C
    int <>1__state;
    // 0x0400011D
    Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder <>t__builder;
    // 0x0400011E
    System.Action<T> continuationFunction;
    // 0x0400011F
    Cysharp.Threading.Tasks.UniTask<T> task;
    // 0x04000120
    System.Action<T> <>7__wrap1;
    // 0x04000121
    Awaiter<T> <>u__1;
    // 0x060001F8  slot 4  no body
    private virtual sealed void MoveNext();
    // 0x060001F9  slot 5  no body
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x02000087
  private sealed struct <ContinueWith>d__56`2
  {
    // 0x04000122
    int <>1__state;
    // 0x04000123
    Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<TR> <>t__builder;
    // 0x04000124
    System.Func<T, TR> continuationFunction;
    // 0x04000125
    Cysharp.Threading.Tasks.UniTask<T> task;
    // 0x04000126
    System.Func<T, TR> <>7__wrap1;
    // 0x04000127
    Awaiter<T> <>u__1;
    // 0x060001FA  slot 4  no body
    private virtual sealed void MoveNext();
    // 0x060001FB  slot 5  no body
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x02000088
  private sealed struct <ContinueWith>d__58
  {
    // 0x04000128
    int <>1__state;
    // 0x04000129
    Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder <>t__builder;
    // 0x0400012A
    Cysharp.Threading.Tasks.UniTask task;
    // 0x0400012B
    System.Action continuationFunction;
    // 0x0400012C
    Awaiter <>u__1;
    // 0x060001FC  slot 4  RVA 0x026E7388
    private virtual sealed void MoveNext();
    // 0x060001FD  slot 5  RVA 0x026E7748
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

namespace Cysharp.Threading.Tasks
{
  // token 0x0200007E
  public sealed interface UniTaskExtensions
  {
    // 0x060001CF  slot 65535  no body
    public static Awaiter<System.ValueTuple<T1, T2>> GetAwaiter(System.ValueTuple<Cysharp.Threading.Tasks.UniTask<T1>, Cysharp.Threading.Tasks.UniTask<T2>> tasks);
    // 0x060001D0  slot 65535  RVA 0x026E1470
    public static Awaiter GetAwaiter(System.ValueTuple<Cysharp.Threading.Tasks.UniTask, Cysharp.Threading.Tasks.UniTask> tasks);
    // 0x060001D1  slot 65535  RVA 0x026E1528
    public static Cysharp.Threading.Tasks.AsyncLazy ToAsyncLazy(Cysharp.Threading.Tasks.UniTask task);
    // 0x060001D2  slot 65535  no body
    public static Cysharp.Threading.Tasks.AsyncLazy<T> ToAsyncLazy(Cysharp.Threading.Tasks.UniTask<T> task);
    // 0x060001D3  slot 65535  RVA 0x026E1594
    public static Cysharp.Threading.Tasks.UniTask AttachExternalCancellation(Cysharp.Threading.Tasks.UniTask task, System.Threading.CancellationToken cancellationToken);
    // 0x060001D4  slot 65535  no body
    public static Cysharp.Threading.Tasks.UniTask<T> AttachExternalCancellation(Cysharp.Threading.Tasks.UniTask<T> task, System.Threading.CancellationToken cancellationToken);
    // 0x060001D5  slot 65535  RVA 0x026E1810
    public static Cysharp.Threading.Tasks.UniTask<bool> TimeoutWithoutException(Cysharp.Threading.Tasks.UniTask task, System.TimeSpan timeout, Cysharp.Threading.Tasks.DelayType delayType, Cysharp.Threading.Tasks.PlayerLoopTiming timeoutCheckTiming, System.Threading.CancellationTokenSource taskCancellationTokenSource);
    // 0x060001D6  slot 65535  RVA 0x026E18E8
    public static void Forget(Cysharp.Threading.Tasks.UniTask task);
    // 0x060001D7  slot 65535  no body
    public static void Forget(Cysharp.Threading.Tasks.UniTask<T> task);
    // 0x060001D8  slot 65535  no body
    public static Cysharp.Threading.Tasks.UniTask ContinueWith(Cysharp.Threading.Tasks.UniTask<T> task, System.Action<T> continuationFunction);
    // 0x060001D9  slot 65535  no body
    public static Cysharp.Threading.Tasks.UniTask<TR> ContinueWith(Cysharp.Threading.Tasks.UniTask<T> task, System.Func<T, TR> continuationFunction);
    // 0x060001DA  slot 65535  RVA 0x026E1CB8
    public static Cysharp.Threading.Tasks.UniTask ContinueWith(Cysharp.Threading.Tasks.UniTask task, System.Action continuationFunction);
  }
}

namespace Cysharp.Threading.Tasks
{
  // token 0x02000089
  public sealed interface UniTaskScheduler
  {
    // 0x0400012D
    System.Action<System.Exception> UnobservedTaskException;
    // 0x0400012E
    bool PropagateOperationCanceledException;
    // 0x0400012F
    UnityEngine.LogType UnobservedExceptionWriteLogType;
    // 0x04000130
    bool DispatchUnityMainThread;
    // 0x04000131
    System.Threading.SendOrPostCallback handleExceptionInvoke;
    // 0x060001FE  slot 65535  RVA 0x026E1E24
    private static void InvokeUnobservedTaskException(object state);
    // 0x060001FF  slot 65535  RVA 0x026D8818
    internal static void PublishUnobservedTaskException(System.Exception ex);
    // 0x06000200  slot 65535  RVA 0x026E1EFC
    private static void .cctor();
  }
}

  // token 0x0200008B
  private sealed struct Callback
  {
    // 0x04000138
    System.Threading.SendOrPostCallback callback;
    // 0x04000139
    object state;
    // 0x06000203  slot 65535  RVA 0x026E22D8
    public void Invoke();
  }

namespace Cysharp.Threading.Tasks
{
  // token 0x0200008A
  public class UniTaskSynchronizationContext : System.Threading.SynchronizationContext
  {
    // 0x04000132
    System.Threading.SpinLock gate;
    // 0x04000133
    bool dequing;
    // 0x04000134
    int actionListCount;
    // 0x04000135
    Callback[] actionList;
    // 0x04000136
    int waitingListCount;
    // 0x04000137
    Callback[] waitingList;
    // 0x06000201  slot 65535  RVA 0x026E1FC8
    internal static void Run();
    // 0x06000202  slot 65535  RVA 0x026E23C8
    private static void .cctor();
  }
}

namespace Cysharp.Threading.Tasks
{
  // token 0x0200008C
  public sealed struct UniTaskVoid
  {
    // 0x06000204  slot 65535  RVA 0x026E2498
    public void Forget();
  }
}

  // token 0x0200008E
  public sealed struct AssetBundleRequestAwaiter
  {
    // 0x0400013A
    UnityEngine.AssetBundleRequest asyncOperation;
    // 0x0400013B
    System.Action<UnityEngine.AsyncOperation> continuationAction;
    // 0x06000208  slot 65535  RVA 0x026E2500
    public void .ctor(UnityEngine.AssetBundleRequest asyncOperation);
    // 0x06000209  slot 65535  RVA 0x026E839C
    public bool get_IsCompleted();
    // 0x0600020A  slot 65535  RVA 0x026E83B8
    public UnityEngine.Object GetResult();
    // 0x0600020B  slot 5  RVA 0x026E8408
    public virtual sealed void OnCompleted(System.Action continuation);
    // 0x0600020C  slot 4  RVA 0x026E840C
    public virtual sealed void UnsafeOnCompleted(System.Action continuation);
    // 0x17000025
    public T IsCompleted { get; set; }
  }

  // token 0x0200008F
  public sealed struct AssetBundleCreateRequestAwaiter
  {
    // 0x0400013C
    UnityEngine.AssetBundleCreateRequest asyncOperation;
    // 0x0400013D
    System.Action<UnityEngine.AsyncOperation> continuationAction;
    // 0x0600020D  slot 65535  RVA 0x026E256C
    public void .ctor(UnityEngine.AssetBundleCreateRequest asyncOperation);
    // 0x0600020E  slot 65535  RVA 0x026E8244
    public bool get_IsCompleted();
    // 0x0600020F  slot 65535  RVA 0x026E8260
    public UnityEngine.AssetBundle GetResult();
    // 0x06000210  slot 5  RVA 0x026E82B0
    public virtual sealed void OnCompleted(System.Action continuation);
    // 0x06000211  slot 4  RVA 0x026E82B4
    public virtual sealed void UnsafeOnCompleted(System.Action continuation);
    // 0x17000026
    public T IsCompleted { get; set; }
  }

  // token 0x02000090
  public sealed struct UnityWebRequestAsyncOperationAwaiter
  {
    // 0x0400013E
    UnityEngine.Networking.UnityWebRequestAsyncOperation asyncOperation;
    // 0x0400013F
    System.Action<UnityEngine.AsyncOperation> continuationAction;
    // 0x06000212  slot 65535  RVA 0x026E25D8
    public void .ctor(UnityEngine.Networking.UnityWebRequestAsyncOperation asyncOperation);
    // 0x06000213  slot 65535  RVA 0x026E84F4
    public bool get_IsCompleted();
    // 0x06000214  slot 65535  RVA 0x026E8510
    public UnityEngine.Networking.UnityWebRequest GetResult();
    // 0x06000215  slot 5  RVA 0x026E85A8
    public virtual sealed void OnCompleted(System.Action continuation);
    // 0x06000216  slot 4  RVA 0x026E85AC
    public virtual sealed void UnsafeOnCompleted(System.Action continuation);
    // 0x17000027
    public T IsCompleted { get; set; }
  }

namespace Cysharp.Threading.Tasks
{
  // token 0x0200008D
  public sealed interface UnityAsyncExtensions
  {
    // 0x06000205  slot 65535  RVA 0x026E249C
    public static AssetBundleRequestAwaiter GetAwaiter(UnityEngine.AssetBundleRequest asyncOperation);
    // 0x06000206  slot 65535  RVA 0x026E2508
    public static AssetBundleCreateRequestAwaiter GetAwaiter(UnityEngine.AssetBundleCreateRequest asyncOperation);
    // 0x06000207  slot 65535  RVA 0x026E2574
    public static UnityWebRequestAsyncOperationAwaiter GetAwaiter(UnityEngine.Networking.UnityWebRequestAsyncOperation asyncOperation);
  }
}

namespace Cysharp.Threading.Tasks
{
  // token 0x02000091
  public class UnityWebRequestException : System.Exception
  {
    // 0x04000140
    UnityEngine.Networking.UnityWebRequest <UnityWebRequest>k__BackingField;
    // 0x04000141
    Result <Result>k__BackingField;
    // 0x04000142
    string <Error>k__BackingField;
    // 0x04000143
    string <Text>k__BackingField;
    // 0x04000144
    long <ResponseCode>k__BackingField;
    // 0x04000145
    System.Collections.Generic.Dictionary<string, string> <ResponseHeaders>k__BackingField;
    // 0x04000146
    string msg;
    // 0x06000217  slot 65535  RVA 0x026E25E0
    public UnityEngine.Networking.UnityWebRequest get_UnityWebRequest();
    // 0x06000218  slot 65535  RVA 0x026E25E8
    public string get_Error();
    // 0x06000219  slot 65535  RVA 0x026E25F0
    public string get_Text();
    // 0x0600021A  slot 65535  RVA 0x026E25F8
    public void .ctor(UnityEngine.Networking.UnityWebRequest unityWebRequest);
    // 0x0600021B  slot 5  RVA 0x026E2710
    public virtual string get_Message();
    // 0x17000028
    public T UnityWebRequest { get; set; }
    // 0x17000029
    public T Error { get; set; }
    // 0x1700002A
    public T Text { get; set; }
    // 0x1700002B
    public T Message { get; set; }
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x02000092
  public sealed class AsyncAwakeTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<Cysharp.Threading.Tasks.AsyncUnit>
  {
    // 0x0600021C  slot 65535  RVA 0x026C976C
    public Cysharp.Threading.Tasks.UniTask AwakeAsync();
    // 0x0600021D  slot 65535  RVA 0x026C98A0
    public void .ctor();
  }
}

  // token 0x02000094
  private class AwakeMonitor
  {
    // 0x0400014A
    Cysharp.Threading.Tasks.Triggers.AsyncDestroyTrigger trigger;
    // 0x06000223  slot 65535  RVA 0x026CCB48
    public void .ctor(Cysharp.Threading.Tasks.Triggers.AsyncDestroyTrigger trigger);
    // 0x06000224  slot 4  RVA 0x026E2AD0
    public virtual sealed bool MoveNext();
  }

  // token 0x02000095
  private sealed class <>c
  {
    // 0x0400014B
    <>c <>9;
    // 0x0400014C
    System.Action<object> <>9__7_0;
    // 0x06000225  slot 65535  RVA 0x026E29E0
    private static void .cctor();
    // 0x06000226  slot 65535  RVA 0x026E2A40
    public void .ctor();
    // 0x06000227  slot 65535  RVA 0x026E2A48
    internal void <OnDestroyAsync>b__7_0(object state);
  }

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x02000093
  public sealed class AsyncDestroyTrigger : UnityEngine.MonoBehaviour
  {
    // 0x04000147
    bool awakeCalled;
    // 0x04000148
    bool called;
    // 0x04000149
    System.Threading.CancellationTokenSource cancellationTokenSource;
    // 0x0600021E  slot 65535  RVA 0x026CCA64
    public System.Threading.CancellationToken get_CancellationToken();
    // 0x0600021F  slot 65535  RVA 0x026CCC38
    private void Awake();
    // 0x06000220  slot 65535  RVA 0x026CCC44
    private void OnDestroy();
    // 0x06000221  slot 65535  RVA 0x026CCC90
    public Cysharp.Threading.Tasks.UniTask OnDestroyAsync();
    // 0x06000222  slot 65535  RVA 0x026CD008
    public void .ctor();
    // 0x1700002C
    public T CancellationToken { get; set; }
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x02000096
  public sealed class AsyncStartTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<Cysharp.Threading.Tasks.AsyncUnit>
  {
    // 0x0400014D
    bool called;
    // 0x06000228  slot 65535  RVA 0x026D5E38
    private void Start();
    // 0x06000229  slot 65535  RVA 0x026D5EAC
    public Cysharp.Threading.Tasks.UniTask StartAsync();
    // 0x0600022A  slot 65535  RVA 0x026D5FE0
    public void .ctor();
  }
}

  // token 0x02000098
  private sealed class AsyncTriggerEnumerator : Cysharp.Threading.Tasks.MoveNextSource
  {
    // 0x04000151
    System.Action<object> cancellationCallback;
    // 0x04000152
    Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<T> parent;
    // 0x04000153
    System.Threading.CancellationToken cancellationToken;
    // 0x04000154
    System.Threading.CancellationTokenRegistration registration;
    // 0x04000155
    bool called;
    // 0x04000156
    bool isDisposed;
    // 0x04000157
    T <Current>k__BackingField;
    // 0x04000158
    Cysharp.Threading.Tasks.ITriggerHandler<T> <Cysharp.Threading.Tasks.ITriggerHandler<T>.Prev>k__BackingField;
    // 0x04000159
    Cysharp.Threading.Tasks.ITriggerHandler<T> <Cysharp.Threading.Tasks.ITriggerHandler<T>.Next>k__BackingField;
    // 0x06000232  slot 65535  no body
    public void .ctor(Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<T> parent, System.Threading.CancellationToken cancellationToken);
    // 0x06000233  slot 12  no body
    public virtual sealed void OnNext(T value);
    // 0x06000234  slot 13  no body
    public virtual sealed void OnCompleted();
    // 0x06000235  slot 65535  no body
    private static void CancellationCallback(object state);
    // 0x06000236  slot 9  no body
    public virtual sealed T get_Current();
    // 0x06000237  slot 65535  no body
    private void set_Current(T value);
    // 0x06000238  slot 14  no body
    private virtual sealed Cysharp.Threading.Tasks.ITriggerHandler<T> Cysharp.Threading.Tasks.ITriggerHandler<T>.get_Prev();
    // 0x06000239  slot 15  no body
    private virtual sealed void Cysharp.Threading.Tasks.ITriggerHandler<T>.set_Prev(Cysharp.Threading.Tasks.ITriggerHandler<T> value);
    // 0x0600023A  slot 16  no body
    private virtual sealed Cysharp.Threading.Tasks.ITriggerHandler<T> Cysharp.Threading.Tasks.ITriggerHandler<T>.get_Next();
    // 0x0600023B  slot 17  no body
    private virtual sealed void Cysharp.Threading.Tasks.ITriggerHandler<T>.set_Next(Cysharp.Threading.Tasks.ITriggerHandler<T> value);
    // 0x0600023C  slot 10  no body
    public virtual sealed Cysharp.Threading.Tasks.UniTask<bool> MoveNextAsync();
    // 0x0600023D  slot 11  no body
    public virtual sealed Cysharp.Threading.Tasks.UniTask DisposeAsync();
    // 0x0600023E  slot 65535  no body
    private static void .cctor();
    // 0x1700002D
    public T Current { get; set; }
    // 0x1700002E
    public T Cysharp.Threading.Tasks.ITriggerHandler<T>.Prev { get; set; }
    // 0x1700002F
    public T Cysharp.Threading.Tasks.ITriggerHandler<T>.Next { get; set; }
  }

  // token 0x02000099
  private class AwakeMonitor
  {
    // 0x0400015A
    Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<T> trigger;
    // 0x0600023F  slot 65535  no body
    public void .ctor(Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<T> trigger);
    // 0x06000240  slot 4  no body
    public virtual sealed bool MoveNext();
  }

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x02000097
  public interface AsyncTriggerBase`1 : UnityEngine.MonoBehaviour
  {
    // 0x0400014E
    Cysharp.Threading.Tasks.TriggerEvent<T> triggerEvent;
    // 0x0400014F
    bool calledAwake;
    // 0x04000150
    bool calledDestroy;
    // 0x0600022B  slot 65535  no body
    private void Awake();
    // 0x0600022C  slot 65535  no body
    private void OnDestroy();
    // 0x0600022D  slot 65535  no body
    internal void AddHandler(Cysharp.Threading.Tasks.ITriggerHandler<T> handler);
    // 0x0600022E  slot 65535  no body
    internal void RemoveHandler(Cysharp.Threading.Tasks.ITriggerHandler<T> handler);
    // 0x0600022F  slot 65535  no body
    protected void RaiseEvent(T value);
    // 0x06000230  slot 4  no body
    public virtual sealed Cysharp.Threading.Tasks.IUniTaskAsyncEnumerator<T> GetAsyncEnumerator(System.Threading.CancellationToken cancellationToken);
    // 0x06000231  slot 65535  no body
    protected void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x0200009A
  public interface IAsyncOneShotTrigger
  {
    // 0x06000241  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask OneShotAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x0200009B
  public sealed class AsyncTriggerHandler`1
  {
    // 0x0400015B
    System.Action<object> cancellationCallback;
    // 0x0400015C
    Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<T> trigger;
    // 0x0400015D
    System.Threading.CancellationToken cancellationToken;
    // 0x0400015E
    System.Threading.CancellationTokenRegistration registration;
    // 0x0400015F
    bool isDisposed;
    // 0x04000160
    bool callOnce;
    // 0x04000161
    Cysharp.Threading.Tasks.UniTaskCompletionSourceCore<T> core;
    // 0x04000162
    Cysharp.Threading.Tasks.ITriggerHandler<T> <Cysharp.Threading.Tasks.ITriggerHandler<T>.Prev>k__BackingField;
    // 0x04000163
    Cysharp.Threading.Tasks.ITriggerHandler<T> <Cysharp.Threading.Tasks.ITriggerHandler<T>.Next>k__BackingField;
    // 0x06000242  slot 4  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask Cysharp.Threading.Tasks.Triggers.IAsyncOneShotTrigger.OneShotAsync();
    // 0x06000243  slot 12  no body
    private virtual sealed Cysharp.Threading.Tasks.ITriggerHandler<T> Cysharp.Threading.Tasks.ITriggerHandler<T>.get_Prev();
    // 0x06000244  slot 13  no body
    private virtual sealed void Cysharp.Threading.Tasks.ITriggerHandler<T>.set_Prev(Cysharp.Threading.Tasks.ITriggerHandler<T> value);
    // 0x06000245  slot 14  no body
    private virtual sealed Cysharp.Threading.Tasks.ITriggerHandler<T> Cysharp.Threading.Tasks.ITriggerHandler<T>.get_Next();
    // 0x06000246  slot 15  no body
    private virtual sealed void Cysharp.Threading.Tasks.ITriggerHandler<T>.set_Next(Cysharp.Threading.Tasks.ITriggerHandler<T> value);
    // 0x06000247  slot 65535  no body
    internal void .ctor(Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<T> trigger, bool callOnce);
    // 0x06000248  slot 65535  no body
    internal void .ctor(Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<T> trigger, System.Threading.CancellationToken cancellationToken, bool callOnce);
    // 0x06000249  slot 65535  no body
    private static void CancellationCallback(object state);
    // 0x0600024A  slot 16  no body
    public virtual sealed void Dispose();
    // 0x0600024B  slot 5  no body
    private virtual sealed T Cysharp.Threading.Tasks.IUniTaskSource<T>.GetResult(short token);
    // 0x0600024C  slot 10  no body
    private virtual sealed void Cysharp.Threading.Tasks.ITriggerHandler<T>.OnNext(T value);
    // 0x0600024D  slot 11  no body
    private virtual sealed void Cysharp.Threading.Tasks.ITriggerHandler<T>.OnCompleted();
    // 0x0600024E  slot 8  no body
    private virtual sealed void Cysharp.Threading.Tasks.IUniTaskSource.GetResult(short token);
    // 0x0600024F  slot 6  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTaskStatus Cysharp.Threading.Tasks.IUniTaskSource.GetStatus(short token);
    // 0x06000250  slot 9  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTaskStatus Cysharp.Threading.Tasks.IUniTaskSource.UnsafeGetStatus();
    // 0x06000251  slot 7  no body
    private virtual sealed void Cysharp.Threading.Tasks.IUniTaskSource.OnCompleted(System.Action<object> continuation, object state, short token);
    // 0x06000252  slot 17  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask Cysharp.Threading.Tasks.Triggers.IAsyncFixedUpdateHandler.FixedUpdateAsync();
    // 0x06000253  slot 18  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask Cysharp.Threading.Tasks.Triggers.IAsyncLateUpdateHandler.LateUpdateAsync();
    // 0x06000254  slot 19  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask<int> Cysharp.Threading.Tasks.Triggers.IAsyncOnAnimatorIKHandler.OnAnimatorIKAsync();
    // 0x06000255  slot 20  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask Cysharp.Threading.Tasks.Triggers.IAsyncOnAnimatorMoveHandler.OnAnimatorMoveAsync();
    // 0x06000256  slot 21  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask<bool> Cysharp.Threading.Tasks.Triggers.IAsyncOnApplicationFocusHandler.OnApplicationFocusAsync();
    // 0x06000257  slot 22  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask<bool> Cysharp.Threading.Tasks.Triggers.IAsyncOnApplicationPauseHandler.OnApplicationPauseAsync();
    // 0x06000258  slot 23  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask Cysharp.Threading.Tasks.Triggers.IAsyncOnApplicationQuitHandler.OnApplicationQuitAsync();
    // 0x06000259  slot 24  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask<System.ValueTuple<float[], int>> Cysharp.Threading.Tasks.Triggers.IAsyncOnAudioFilterReadHandler.OnAudioFilterReadAsync();
    // 0x0600025A  slot 25  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask Cysharp.Threading.Tasks.Triggers.IAsyncOnBecameInvisibleHandler.OnBecameInvisibleAsync();
    // 0x0600025B  slot 26  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask Cysharp.Threading.Tasks.Triggers.IAsyncOnBecameVisibleHandler.OnBecameVisibleAsync();
    // 0x0600025C  slot 27  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask Cysharp.Threading.Tasks.Triggers.IAsyncOnBeforeTransformParentChangedHandler.OnBeforeTransformParentChangedAsync();
    // 0x0600025D  slot 28  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask Cysharp.Threading.Tasks.Triggers.IAsyncOnCanvasGroupChangedHandler.OnCanvasGroupChangedAsync();
    // 0x0600025E  slot 29  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask<UnityEngine.Collision> Cysharp.Threading.Tasks.Triggers.IAsyncOnCollisionEnterHandler.OnCollisionEnterAsync();
    // 0x0600025F  slot 30  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask<UnityEngine.Collision2D> Cysharp.Threading.Tasks.Triggers.IAsyncOnCollisionEnter2DHandler.OnCollisionEnter2DAsync();
    // 0x06000260  slot 31  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask<UnityEngine.Collision> Cysharp.Threading.Tasks.Triggers.IAsyncOnCollisionExitHandler.OnCollisionExitAsync();
    // 0x06000261  slot 32  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask<UnityEngine.Collision2D> Cysharp.Threading.Tasks.Triggers.IAsyncOnCollisionExit2DHandler.OnCollisionExit2DAsync();
    // 0x06000262  slot 33  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask<UnityEngine.Collision> Cysharp.Threading.Tasks.Triggers.IAsyncOnCollisionStayHandler.OnCollisionStayAsync();
    // 0x06000263  slot 34  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask<UnityEngine.Collision2D> Cysharp.Threading.Tasks.Triggers.IAsyncOnCollisionStay2DHandler.OnCollisionStay2DAsync();
    // 0x06000264  slot 35  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask<UnityEngine.ControllerColliderHit> Cysharp.Threading.Tasks.Triggers.IAsyncOnControllerColliderHitHandler.OnControllerColliderHitAsync();
    // 0x06000265  slot 36  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask Cysharp.Threading.Tasks.Triggers.IAsyncOnDisableHandler.OnDisableAsync();
    // 0x06000266  slot 37  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask Cysharp.Threading.Tasks.Triggers.IAsyncOnDrawGizmosHandler.OnDrawGizmosAsync();
    // 0x06000267  slot 38  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask Cysharp.Threading.Tasks.Triggers.IAsyncOnDrawGizmosSelectedHandler.OnDrawGizmosSelectedAsync();
    // 0x06000268  slot 39  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask Cysharp.Threading.Tasks.Triggers.IAsyncOnEnableHandler.OnEnableAsync();
    // 0x06000269  slot 40  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask Cysharp.Threading.Tasks.Triggers.IAsyncOnGUIHandler.OnGUIAsync();
    // 0x0600026A  slot 41  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask<float> Cysharp.Threading.Tasks.Triggers.IAsyncOnJointBreakHandler.OnJointBreakAsync();
    // 0x0600026B  slot 42  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask<UnityEngine.Joint2D> Cysharp.Threading.Tasks.Triggers.IAsyncOnJointBreak2DHandler.OnJointBreak2DAsync();
    // 0x0600026C  slot 43  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask<UnityEngine.GameObject> Cysharp.Threading.Tasks.Triggers.IAsyncOnParticleCollisionHandler.OnParticleCollisionAsync();
    // 0x0600026D  slot 44  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask Cysharp.Threading.Tasks.Triggers.IAsyncOnParticleSystemStoppedHandler.OnParticleSystemStoppedAsync();
    // 0x0600026E  slot 45  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask Cysharp.Threading.Tasks.Triggers.IAsyncOnParticleTriggerHandler.OnParticleTriggerAsync();
    // 0x0600026F  slot 46  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask<UnityEngine.ParticleSystemJobs.ParticleSystemJobData> Cysharp.Threading.Tasks.Triggers.IAsyncOnParticleUpdateJobScheduledHandler.OnParticleUpdateJobScheduledAsync();
    // 0x06000270  slot 47  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask Cysharp.Threading.Tasks.Triggers.IAsyncOnPostRenderHandler.OnPostRenderAsync();
    // 0x06000271  slot 48  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask Cysharp.Threading.Tasks.Triggers.IAsyncOnPreCullHandler.OnPreCullAsync();
    // 0x06000272  slot 49  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask Cysharp.Threading.Tasks.Triggers.IAsyncOnPreRenderHandler.OnPreRenderAsync();
    // 0x06000273  slot 50  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask Cysharp.Threading.Tasks.Triggers.IAsyncOnRectTransformDimensionsChangeHandler.OnRectTransformDimensionsChangeAsync();
    // 0x06000274  slot 51  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask Cysharp.Threading.Tasks.Triggers.IAsyncOnRectTransformRemovedHandler.OnRectTransformRemovedAsync();
    // 0x06000275  slot 52  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask<System.ValueTuple<UnityEngine.RenderTexture, UnityEngine.RenderTexture>> Cysharp.Threading.Tasks.Triggers.IAsyncOnRenderImageHandler.OnRenderImageAsync();
    // 0x06000276  slot 53  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask Cysharp.Threading.Tasks.Triggers.IAsyncOnRenderObjectHandler.OnRenderObjectAsync();
    // 0x06000277  slot 54  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask Cysharp.Threading.Tasks.Triggers.IAsyncOnServerInitializedHandler.OnServerInitializedAsync();
    // 0x06000278  slot 55  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask Cysharp.Threading.Tasks.Triggers.IAsyncOnTransformChildrenChangedHandler.OnTransformChildrenChangedAsync();
    // 0x06000279  slot 56  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask Cysharp.Threading.Tasks.Triggers.IAsyncOnTransformParentChangedHandler.OnTransformParentChangedAsync();
    // 0x0600027A  slot 57  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask<UnityEngine.Collider> Cysharp.Threading.Tasks.Triggers.IAsyncOnTriggerEnterHandler.OnTriggerEnterAsync();
    // 0x0600027B  slot 58  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask<UnityEngine.Collider2D> Cysharp.Threading.Tasks.Triggers.IAsyncOnTriggerEnter2DHandler.OnTriggerEnter2DAsync();
    // 0x0600027C  slot 59  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask<UnityEngine.Collider> Cysharp.Threading.Tasks.Triggers.IAsyncOnTriggerExitHandler.OnTriggerExitAsync();
    // 0x0600027D  slot 60  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask<UnityEngine.Collider2D> Cysharp.Threading.Tasks.Triggers.IAsyncOnTriggerExit2DHandler.OnTriggerExit2DAsync();
    // 0x0600027E  slot 61  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask<UnityEngine.Collider> Cysharp.Threading.Tasks.Triggers.IAsyncOnTriggerStayHandler.OnTriggerStayAsync();
    // 0x0600027F  slot 62  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask<UnityEngine.Collider2D> Cysharp.Threading.Tasks.Triggers.IAsyncOnTriggerStay2DHandler.OnTriggerStay2DAsync();
    // 0x06000280  slot 63  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask Cysharp.Threading.Tasks.Triggers.IAsyncOnValidateHandler.OnValidateAsync();
    // 0x06000281  slot 64  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask Cysharp.Threading.Tasks.Triggers.IAsyncOnWillRenderObjectHandler.OnWillRenderObjectAsync();
    // 0x06000282  slot 65  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask Cysharp.Threading.Tasks.Triggers.IAsyncResetHandler.ResetAsync();
    // 0x06000283  slot 66  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask Cysharp.Threading.Tasks.Triggers.IAsyncUpdateHandler.UpdateAsync();
    // 0x06000284  slot 67  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.PointerEventData> Cysharp.Threading.Tasks.Triggers.IAsyncOnBeginDragHandler.OnBeginDragAsync();
    // 0x06000285  slot 68  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.BaseEventData> Cysharp.Threading.Tasks.Triggers.IAsyncOnCancelHandler.OnCancelAsync();
    // 0x06000286  slot 69  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.BaseEventData> Cysharp.Threading.Tasks.Triggers.IAsyncOnDeselectHandler.OnDeselectAsync();
    // 0x06000287  slot 70  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.PointerEventData> Cysharp.Threading.Tasks.Triggers.IAsyncOnDragHandler.OnDragAsync();
    // 0x06000288  slot 71  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.PointerEventData> Cysharp.Threading.Tasks.Triggers.IAsyncOnDropHandler.OnDropAsync();
    // 0x06000289  slot 72  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.PointerEventData> Cysharp.Threading.Tasks.Triggers.IAsyncOnEndDragHandler.OnEndDragAsync();
    // 0x0600028A  slot 73  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.PointerEventData> Cysharp.Threading.Tasks.Triggers.IAsyncOnInitializePotentialDragHandler.OnInitializePotentialDragAsync();
    // 0x0600028B  slot 74  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.AxisEventData> Cysharp.Threading.Tasks.Triggers.IAsyncOnMoveHandler.OnMoveAsync();
    // 0x0600028C  slot 75  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.PointerEventData> Cysharp.Threading.Tasks.Triggers.IAsyncOnPointerClickHandler.OnPointerClickAsync();
    // 0x0600028D  slot 76  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.PointerEventData> Cysharp.Threading.Tasks.Triggers.IAsyncOnPointerDownHandler.OnPointerDownAsync();
    // 0x0600028E  slot 77  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.PointerEventData> Cysharp.Threading.Tasks.Triggers.IAsyncOnPointerEnterHandler.OnPointerEnterAsync();
    // 0x0600028F  slot 78  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.PointerEventData> Cysharp.Threading.Tasks.Triggers.IAsyncOnPointerExitHandler.OnPointerExitAsync();
    // 0x06000290  slot 79  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.PointerEventData> Cysharp.Threading.Tasks.Triggers.IAsyncOnPointerUpHandler.OnPointerUpAsync();
    // 0x06000291  slot 80  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.PointerEventData> Cysharp.Threading.Tasks.Triggers.IAsyncOnScrollHandler.OnScrollAsync();
    // 0x06000292  slot 81  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.BaseEventData> Cysharp.Threading.Tasks.Triggers.IAsyncOnSelectHandler.OnSelectAsync();
    // 0x06000293  slot 82  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.BaseEventData> Cysharp.Threading.Tasks.Triggers.IAsyncOnSubmitHandler.OnSubmitAsync();
    // 0x06000294  slot 83  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.BaseEventData> Cysharp.Threading.Tasks.Triggers.IAsyncOnUpdateSelectedHandler.OnUpdateSelectedAsync();
    // 0x06000295  slot 65535  no body
    private static void .cctor();
    // 0x17000030
    public T Cysharp.Threading.Tasks.ITriggerHandler<T>.Prev { get; set; }
    // 0x17000031
    public T Cysharp.Threading.Tasks.ITriggerHandler<T>.Next { get; set; }
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x0200009C
  public interface IAsyncFixedUpdateHandler
  {
    // 0x06000296  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask FixedUpdateAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x0200009D
  public sealed class AsyncFixedUpdateTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<Cysharp.Threading.Tasks.AsyncUnit>
  {
    // 0x06000297  slot 65535  RVA 0x026CEA24
    private void FixedUpdate();
    // 0x06000298  slot 65535  RVA 0x026CEA90
    public Cysharp.Threading.Tasks.Triggers.IAsyncFixedUpdateHandler GetFixedUpdateAsyncHandler();
    // 0x06000299  slot 65535  RVA 0x026CEB08
    public Cysharp.Threading.Tasks.Triggers.IAsyncFixedUpdateHandler GetFixedUpdateAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x0600029A  slot 65535  RVA 0x026CEB90
    public Cysharp.Threading.Tasks.UniTask FixedUpdateAsync();
    // 0x0600029B  slot 65535  RVA 0x026CEC7C
    public Cysharp.Threading.Tasks.UniTask FixedUpdateAsync(System.Threading.CancellationToken cancellationToken);
    // 0x0600029C  slot 65535  RVA 0x026CED78
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x0200009E
  public interface IAsyncLateUpdateHandler
  {
    // 0x0600029D  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask LateUpdateAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x0200009F
  public sealed class AsyncLateUpdateTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<Cysharp.Threading.Tasks.AsyncUnit>
  {
    // 0x0600029E  slot 65535  RVA 0x026CFCAC
    private void LateUpdate();
    // 0x0600029F  slot 65535  RVA 0x026CFD18
    public Cysharp.Threading.Tasks.Triggers.IAsyncLateUpdateHandler GetLateUpdateAsyncHandler();
    // 0x060002A0  slot 65535  RVA 0x026CFD90
    public Cysharp.Threading.Tasks.Triggers.IAsyncLateUpdateHandler GetLateUpdateAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x060002A1  slot 65535  RVA 0x026CFE18
    public Cysharp.Threading.Tasks.UniTask LateUpdateAsync();
    // 0x060002A2  slot 65535  RVA 0x026CFF04
    public Cysharp.Threading.Tasks.UniTask LateUpdateAsync(System.Threading.CancellationToken cancellationToken);
    // 0x060002A3  slot 65535  RVA 0x026D0000
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000A0
  public interface IAsyncOnAnimatorIKHandler
  {
    // 0x060002A4  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask<int> OnAnimatorIKAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000A1
  public sealed class AsyncAnimatorIKTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<int>
  {
    // 0x060002A5  slot 65535  RVA 0x026C8170
    private void OnAnimatorIK(int layerIndex);
    // 0x060002A6  slot 65535  RVA 0x026C81CC
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnAnimatorIKHandler GetOnAnimatorIKAsyncHandler();
    // 0x060002A7  slot 65535  RVA 0x026C8244
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnAnimatorIKHandler GetOnAnimatorIKAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x060002A8  slot 65535  RVA 0x026C82CC
    public Cysharp.Threading.Tasks.UniTask<int> OnAnimatorIKAsync();
    // 0x060002A9  slot 65535  RVA 0x026C83B8
    public Cysharp.Threading.Tasks.UniTask<int> OnAnimatorIKAsync(System.Threading.CancellationToken cancellationToken);
    // 0x060002AA  slot 65535  RVA 0x026C84B4
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000A2
  public interface IAsyncOnAnimatorMoveHandler
  {
    // 0x060002AB  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask OnAnimatorMoveAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000A3
  public sealed class AsyncAnimatorMoveTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<Cysharp.Threading.Tasks.AsyncUnit>
  {
    // 0x060002AC  slot 65535  RVA 0x026C8500
    private void OnAnimatorMove();
    // 0x060002AD  slot 65535  RVA 0x026C856C
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnAnimatorMoveHandler GetOnAnimatorMoveAsyncHandler();
    // 0x060002AE  slot 65535  RVA 0x026C85E4
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnAnimatorMoveHandler GetOnAnimatorMoveAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x060002AF  slot 65535  RVA 0x026C866C
    public Cysharp.Threading.Tasks.UniTask OnAnimatorMoveAsync();
    // 0x060002B0  slot 65535  RVA 0x026C8758
    public Cysharp.Threading.Tasks.UniTask OnAnimatorMoveAsync(System.Threading.CancellationToken cancellationToken);
    // 0x060002B1  slot 65535  RVA 0x026C8854
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000A4
  public interface IAsyncOnApplicationFocusHandler
  {
    // 0x060002B2  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask<bool> OnApplicationFocusAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000A5
  public sealed class AsyncApplicationFocusTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<bool>
  {
    // 0x060002B3  slot 65535  RVA 0x026C88A0
    private void OnApplicationFocus(bool hasFocus);
    // 0x060002B4  slot 65535  RVA 0x026C88FC
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnApplicationFocusHandler GetOnApplicationFocusAsyncHandler();
    // 0x060002B5  slot 65535  RVA 0x026C8974
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnApplicationFocusHandler GetOnApplicationFocusAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x060002B6  slot 65535  RVA 0x026C89FC
    public Cysharp.Threading.Tasks.UniTask<bool> OnApplicationFocusAsync();
    // 0x060002B7  slot 65535  RVA 0x026C8AE8
    public Cysharp.Threading.Tasks.UniTask<bool> OnApplicationFocusAsync(System.Threading.CancellationToken cancellationToken);
    // 0x060002B8  slot 65535  RVA 0x026C8BE4
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000A6
  public interface IAsyncOnApplicationPauseHandler
  {
    // 0x060002B9  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask<bool> OnApplicationPauseAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000A7
  public sealed class AsyncApplicationPauseTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<bool>
  {
    // 0x060002BA  slot 65535  RVA 0x026C8C30
    private void OnApplicationPause(bool pauseStatus);
    // 0x060002BB  slot 65535  RVA 0x026C8C8C
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnApplicationPauseHandler GetOnApplicationPauseAsyncHandler();
    // 0x060002BC  slot 65535  RVA 0x026C8D04
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnApplicationPauseHandler GetOnApplicationPauseAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x060002BD  slot 65535  RVA 0x026C8D8C
    public Cysharp.Threading.Tasks.UniTask<bool> OnApplicationPauseAsync();
    // 0x060002BE  slot 65535  RVA 0x026C8E78
    public Cysharp.Threading.Tasks.UniTask<bool> OnApplicationPauseAsync(System.Threading.CancellationToken cancellationToken);
    // 0x060002BF  slot 65535  RVA 0x026C8F74
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000A8
  public interface IAsyncOnApplicationQuitHandler
  {
    // 0x060002C0  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask OnApplicationQuitAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000A9
  public sealed class AsyncApplicationQuitTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<Cysharp.Threading.Tasks.AsyncUnit>
  {
    // 0x060002C1  slot 65535  RVA 0x026C8FC0
    private void OnApplicationQuit();
    // 0x060002C2  slot 65535  RVA 0x026C902C
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnApplicationQuitHandler GetOnApplicationQuitAsyncHandler();
    // 0x060002C3  slot 65535  RVA 0x026C90A4
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnApplicationQuitHandler GetOnApplicationQuitAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x060002C4  slot 65535  RVA 0x026C912C
    public Cysharp.Threading.Tasks.UniTask OnApplicationQuitAsync();
    // 0x060002C5  slot 65535  RVA 0x026C9218
    public Cysharp.Threading.Tasks.UniTask OnApplicationQuitAsync(System.Threading.CancellationToken cancellationToken);
    // 0x060002C6  slot 65535  RVA 0x026C9314
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000AA
  public interface IAsyncOnAudioFilterReadHandler
  {
    // 0x060002C7  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask<System.ValueTuple<float[], int>> OnAudioFilterReadAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000AB
  public sealed class AsyncAudioFilterReadTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<System.ValueTuple<float[], int>>
  {
    // 0x060002C8  slot 65535  RVA 0x026C9360
    private void OnAudioFilterRead(float[] data, int channels);
    // 0x060002C9  slot 65535  RVA 0x026C93F8
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnAudioFilterReadHandler GetOnAudioFilterReadAsyncHandler();
    // 0x060002CA  slot 65535  RVA 0x026C9470
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnAudioFilterReadHandler GetOnAudioFilterReadAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x060002CB  slot 65535  RVA 0x026C94F8
    public Cysharp.Threading.Tasks.UniTask<System.ValueTuple<float[], int>> OnAudioFilterReadAsync();
    // 0x060002CC  slot 65535  RVA 0x026C9608
    public Cysharp.Threading.Tasks.UniTask<System.ValueTuple<float[], int>> OnAudioFilterReadAsync(System.Threading.CancellationToken cancellationToken);
    // 0x060002CD  slot 65535  RVA 0x026C9720
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000AC
  public interface IAsyncOnBecameInvisibleHandler
  {
    // 0x060002CE  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask OnBecameInvisibleAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000AD
  public sealed class AsyncBecameInvisibleTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<Cysharp.Threading.Tasks.AsyncUnit>
  {
    // 0x060002CF  slot 65535  RVA 0x026C98EC
    private void OnBecameInvisible();
    // 0x060002D0  slot 65535  RVA 0x026C9958
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnBecameInvisibleHandler GetOnBecameInvisibleAsyncHandler();
    // 0x060002D1  slot 65535  RVA 0x026C99D0
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnBecameInvisibleHandler GetOnBecameInvisibleAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x060002D2  slot 65535  RVA 0x026C9A58
    public Cysharp.Threading.Tasks.UniTask OnBecameInvisibleAsync();
    // 0x060002D3  slot 65535  RVA 0x026C9B44
    public Cysharp.Threading.Tasks.UniTask OnBecameInvisibleAsync(System.Threading.CancellationToken cancellationToken);
    // 0x060002D4  slot 65535  RVA 0x026C9C40
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000AE
  public interface IAsyncOnBecameVisibleHandler
  {
    // 0x060002D5  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask OnBecameVisibleAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000AF
  public sealed class AsyncBecameVisibleTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<Cysharp.Threading.Tasks.AsyncUnit>
  {
    // 0x060002D6  slot 65535  RVA 0x026C9C8C
    private void OnBecameVisible();
    // 0x060002D7  slot 65535  RVA 0x026C9CF8
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnBecameVisibleHandler GetOnBecameVisibleAsyncHandler();
    // 0x060002D8  slot 65535  RVA 0x026C9D70
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnBecameVisibleHandler GetOnBecameVisibleAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x060002D9  slot 65535  RVA 0x026C9DF8
    public Cysharp.Threading.Tasks.UniTask OnBecameVisibleAsync();
    // 0x060002DA  slot 65535  RVA 0x026C9EE4
    public Cysharp.Threading.Tasks.UniTask OnBecameVisibleAsync(System.Threading.CancellationToken cancellationToken);
    // 0x060002DB  slot 65535  RVA 0x026C9FE0
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000B0
  public interface IAsyncOnBeforeTransformParentChangedHandler
  {
    // 0x060002DC  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask OnBeforeTransformParentChangedAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000B1
  public sealed class AsyncBeforeTransformParentChangedTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<Cysharp.Threading.Tasks.AsyncUnit>
  {
    // 0x060002DD  slot 65535  RVA 0x026CA02C
    private void OnBeforeTransformParentChanged();
    // 0x060002DE  slot 65535  RVA 0x026CA098
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnBeforeTransformParentChangedHandler GetOnBeforeTransformParentChangedAsyncHandler();
    // 0x060002DF  slot 65535  RVA 0x026CA110
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnBeforeTransformParentChangedHandler GetOnBeforeTransformParentChangedAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x060002E0  slot 65535  RVA 0x026CA198
    public Cysharp.Threading.Tasks.UniTask OnBeforeTransformParentChangedAsync();
    // 0x060002E1  slot 65535  RVA 0x026CA284
    public Cysharp.Threading.Tasks.UniTask OnBeforeTransformParentChangedAsync(System.Threading.CancellationToken cancellationToken);
    // 0x060002E2  slot 65535  RVA 0x026CA380
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000B2
  public interface IAsyncOnCanvasGroupChangedHandler
  {
    // 0x060002E3  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask OnCanvasGroupChangedAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000B3
  public sealed class AsyncOnCanvasGroupChangedTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<Cysharp.Threading.Tasks.AsyncUnit>
  {
    // 0x060002E4  slot 65535  RVA 0x026D0F54
    private void OnCanvasGroupChanged();
    // 0x060002E5  slot 65535  RVA 0x026D0FC0
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnCanvasGroupChangedHandler GetOnCanvasGroupChangedAsyncHandler();
    // 0x060002E6  slot 65535  RVA 0x026D1038
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnCanvasGroupChangedHandler GetOnCanvasGroupChangedAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x060002E7  slot 65535  RVA 0x026D10C0
    public Cysharp.Threading.Tasks.UniTask OnCanvasGroupChangedAsync();
    // 0x060002E8  slot 65535  RVA 0x026D11AC
    public Cysharp.Threading.Tasks.UniTask OnCanvasGroupChangedAsync(System.Threading.CancellationToken cancellationToken);
    // 0x060002E9  slot 65535  RVA 0x026D12A8
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000B4
  public interface IAsyncOnCollisionEnterHandler
  {
    // 0x060002EA  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask<UnityEngine.Collision> OnCollisionEnterAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000B5
  public sealed class AsyncCollisionEnterTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<UnityEngine.Collision>
  {
    // 0x060002EB  slot 65535  RVA 0x026CAF60
    private void OnCollisionEnter(UnityEngine.Collision coll);
    // 0x060002EC  slot 65535  RVA 0x026CAFBC
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnCollisionEnterHandler GetOnCollisionEnterAsyncHandler();
    // 0x060002ED  slot 65535  RVA 0x026CB034
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnCollisionEnterHandler GetOnCollisionEnterAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x060002EE  slot 65535  RVA 0x026CB0BC
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.Collision> OnCollisionEnterAsync();
    // 0x060002EF  slot 65535  RVA 0x026CB1D0
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.Collision> OnCollisionEnterAsync(System.Threading.CancellationToken cancellationToken);
    // 0x060002F0  slot 65535  RVA 0x026CB2F0
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000B6
  public interface IAsyncOnCollisionEnter2DHandler
  {
    // 0x060002F1  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask<UnityEngine.Collision2D> OnCollisionEnter2DAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000B7
  public sealed class AsyncCollisionEnter2DTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<UnityEngine.Collision2D>
  {
    // 0x060002F2  slot 65535  RVA 0x026CAB84
    private void OnCollisionEnter2D(UnityEngine.Collision2D coll);
    // 0x060002F3  slot 65535  RVA 0x026CABE0
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnCollisionEnter2DHandler GetOnCollisionEnter2DAsyncHandler();
    // 0x060002F4  slot 65535  RVA 0x026CAC58
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnCollisionEnter2DHandler GetOnCollisionEnter2DAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x060002F5  slot 65535  RVA 0x026CACE0
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.Collision2D> OnCollisionEnter2DAsync();
    // 0x060002F6  slot 65535  RVA 0x026CADF4
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.Collision2D> OnCollisionEnter2DAsync(System.Threading.CancellationToken cancellationToken);
    // 0x060002F7  slot 65535  RVA 0x026CAF14
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000B8
  public interface IAsyncOnCollisionExitHandler
  {
    // 0x060002F8  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask<UnityEngine.Collision> OnCollisionExitAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000B9
  public sealed class AsyncCollisionExitTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<UnityEngine.Collision>
  {
    // 0x060002F9  slot 65535  RVA 0x026CB718
    private void OnCollisionExit(UnityEngine.Collision coll);
    // 0x060002FA  slot 65535  RVA 0x026CB774
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnCollisionExitHandler GetOnCollisionExitAsyncHandler();
    // 0x060002FB  slot 65535  RVA 0x026CB7EC
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnCollisionExitHandler GetOnCollisionExitAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x060002FC  slot 65535  RVA 0x026CB874
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.Collision> OnCollisionExitAsync();
    // 0x060002FD  slot 65535  RVA 0x026CB988
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.Collision> OnCollisionExitAsync(System.Threading.CancellationToken cancellationToken);
    // 0x060002FE  slot 65535  RVA 0x026CBAA8
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000BA
  public interface IAsyncOnCollisionExit2DHandler
  {
    // 0x060002FF  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask<UnityEngine.Collision2D> OnCollisionExit2DAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000BB
  public sealed class AsyncCollisionExit2DTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<UnityEngine.Collision2D>
  {
    // 0x06000300  slot 65535  RVA 0x026CB33C
    private void OnCollisionExit2D(UnityEngine.Collision2D coll);
    // 0x06000301  slot 65535  RVA 0x026CB398
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnCollisionExit2DHandler GetOnCollisionExit2DAsyncHandler();
    // 0x06000302  slot 65535  RVA 0x026CB410
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnCollisionExit2DHandler GetOnCollisionExit2DAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x06000303  slot 65535  RVA 0x026CB498
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.Collision2D> OnCollisionExit2DAsync();
    // 0x06000304  slot 65535  RVA 0x026CB5AC
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.Collision2D> OnCollisionExit2DAsync(System.Threading.CancellationToken cancellationToken);
    // 0x06000305  slot 65535  RVA 0x026CB6CC
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000BC
  public interface IAsyncOnCollisionStayHandler
  {
    // 0x06000306  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask<UnityEngine.Collision> OnCollisionStayAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000BD
  public sealed class AsyncCollisionStayTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<UnityEngine.Collision>
  {
    // 0x06000307  slot 65535  RVA 0x026CBED0
    private void OnCollisionStay(UnityEngine.Collision coll);
    // 0x06000308  slot 65535  RVA 0x026CBF2C
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnCollisionStayHandler GetOnCollisionStayAsyncHandler();
    // 0x06000309  slot 65535  RVA 0x026CBFA4
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnCollisionStayHandler GetOnCollisionStayAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x0600030A  slot 65535  RVA 0x026CC02C
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.Collision> OnCollisionStayAsync();
    // 0x0600030B  slot 65535  RVA 0x026CC140
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.Collision> OnCollisionStayAsync(System.Threading.CancellationToken cancellationToken);
    // 0x0600030C  slot 65535  RVA 0x026CC260
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000BE
  public interface IAsyncOnCollisionStay2DHandler
  {
    // 0x0600030D  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask<UnityEngine.Collision2D> OnCollisionStay2DAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000BF
  public sealed class AsyncCollisionStay2DTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<UnityEngine.Collision2D>
  {
    // 0x0600030E  slot 65535  RVA 0x026CBAF4
    private void OnCollisionStay2D(UnityEngine.Collision2D coll);
    // 0x0600030F  slot 65535  RVA 0x026CBB50
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnCollisionStay2DHandler GetOnCollisionStay2DAsyncHandler();
    // 0x06000310  slot 65535  RVA 0x026CBBC8
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnCollisionStay2DHandler GetOnCollisionStay2DAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x06000311  slot 65535  RVA 0x026CBC50
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.Collision2D> OnCollisionStay2DAsync();
    // 0x06000312  slot 65535  RVA 0x026CBD64
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.Collision2D> OnCollisionStay2DAsync(System.Threading.CancellationToken cancellationToken);
    // 0x06000313  slot 65535  RVA 0x026CBE84
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000C0
  public interface IAsyncOnControllerColliderHitHandler
  {
    // 0x06000314  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask<UnityEngine.ControllerColliderHit> OnControllerColliderHitAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000C1
  public sealed class AsyncControllerColliderHitTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<UnityEngine.ControllerColliderHit>
  {
    // 0x06000315  slot 65535  RVA 0x026CC2AC
    private void OnControllerColliderHit(UnityEngine.ControllerColliderHit hit);
    // 0x06000316  slot 65535  RVA 0x026CC308
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnControllerColliderHitHandler GetOnControllerColliderHitAsyncHandler();
    // 0x06000317  slot 65535  RVA 0x026CC380
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnControllerColliderHitHandler GetOnControllerColliderHitAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x06000318  slot 65535  RVA 0x026CC408
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.ControllerColliderHit> OnControllerColliderHitAsync();
    // 0x06000319  slot 65535  RVA 0x026CC51C
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.ControllerColliderHit> OnControllerColliderHitAsync(System.Threading.CancellationToken cancellationToken);
    // 0x0600031A  slot 65535  RVA 0x026CC63C
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000C2
  public interface IAsyncOnDisableHandler
  {
    // 0x0600031B  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask OnDisableAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000C3
  public sealed class AsyncDisableTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<Cysharp.Threading.Tasks.AsyncUnit>
  {
    // 0x0600031C  slot 65535  RVA 0x026CD010
    private void OnDisable();
    // 0x0600031D  slot 65535  RVA 0x026CD07C
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnDisableHandler GetOnDisableAsyncHandler();
    // 0x0600031E  slot 65535  RVA 0x026CD0F4
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnDisableHandler GetOnDisableAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x0600031F  slot 65535  RVA 0x026CD17C
    public Cysharp.Threading.Tasks.UniTask OnDisableAsync();
    // 0x06000320  slot 65535  RVA 0x026CD268
    public Cysharp.Threading.Tasks.UniTask OnDisableAsync(System.Threading.CancellationToken cancellationToken);
    // 0x06000321  slot 65535  RVA 0x026CD364
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000C4
  public interface IAsyncOnDrawGizmosHandler
  {
    // 0x06000322  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask OnDrawGizmosAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000C5
  public sealed class AsyncDrawGizmosTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<Cysharp.Threading.Tasks.AsyncUnit>
  {
    // 0x06000323  slot 65535  RVA 0x026CDB2C
    private void OnDrawGizmos();
    // 0x06000324  slot 65535  RVA 0x026CDB98
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnDrawGizmosHandler GetOnDrawGizmosAsyncHandler();
    // 0x06000325  slot 65535  RVA 0x026CDC10
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnDrawGizmosHandler GetOnDrawGizmosAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x06000326  slot 65535  RVA 0x026CDC98
    public Cysharp.Threading.Tasks.UniTask OnDrawGizmosAsync();
    // 0x06000327  slot 65535  RVA 0x026CDD84
    public Cysharp.Threading.Tasks.UniTask OnDrawGizmosAsync(System.Threading.CancellationToken cancellationToken);
    // 0x06000328  slot 65535  RVA 0x026CDE80
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000C6
  public interface IAsyncOnDrawGizmosSelectedHandler
  {
    // 0x06000329  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask OnDrawGizmosSelectedAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000C7
  public sealed class AsyncDrawGizmosSelectedTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<Cysharp.Threading.Tasks.AsyncUnit>
  {
    // 0x0600032A  slot 65535  RVA 0x026CD78C
    private void OnDrawGizmosSelected();
    // 0x0600032B  slot 65535  RVA 0x026CD7F8
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnDrawGizmosSelectedHandler GetOnDrawGizmosSelectedAsyncHandler();
    // 0x0600032C  slot 65535  RVA 0x026CD870
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnDrawGizmosSelectedHandler GetOnDrawGizmosSelectedAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x0600032D  slot 65535  RVA 0x026CD8F8
    public Cysharp.Threading.Tasks.UniTask OnDrawGizmosSelectedAsync();
    // 0x0600032E  slot 65535  RVA 0x026CD9E4
    public Cysharp.Threading.Tasks.UniTask OnDrawGizmosSelectedAsync(System.Threading.CancellationToken cancellationToken);
    // 0x0600032F  slot 65535  RVA 0x026CDAE0
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000C8
  public interface IAsyncOnEnableHandler
  {
    // 0x06000330  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask OnEnableAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000C9
  public sealed class AsyncEnableTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<Cysharp.Threading.Tasks.AsyncUnit>
  {
    // 0x06000331  slot 65535  RVA 0x026CE2A8
    private void OnEnable();
    // 0x06000332  slot 65535  RVA 0x026CE314
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnEnableHandler GetOnEnableAsyncHandler();
    // 0x06000333  slot 65535  RVA 0x026CE38C
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnEnableHandler GetOnEnableAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x06000334  slot 65535  RVA 0x026CE414
    public Cysharp.Threading.Tasks.UniTask OnEnableAsync();
    // 0x06000335  slot 65535  RVA 0x026CE500
    public Cysharp.Threading.Tasks.UniTask OnEnableAsync(System.Threading.CancellationToken cancellationToken);
    // 0x06000336  slot 65535  RVA 0x026CE5FC
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000CA
  public interface IAsyncOnGUIHandler
  {
    // 0x06000337  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask OnGUIAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000CB
  public sealed class AsyncGUITrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<Cysharp.Threading.Tasks.AsyncUnit>
  {
    // 0x06000338  slot 65535  RVA 0x026CEDC4
    private void OnGUI();
    // 0x06000339  slot 65535  RVA 0x026CEE30
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnGUIHandler GetOnGUIAsyncHandler();
    // 0x0600033A  slot 65535  RVA 0x026CEEA8
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnGUIHandler GetOnGUIAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x0600033B  slot 65535  RVA 0x026CEF30
    public Cysharp.Threading.Tasks.UniTask OnGUIAsync();
    // 0x0600033C  slot 65535  RVA 0x026CF01C
    public Cysharp.Threading.Tasks.UniTask OnGUIAsync(System.Threading.CancellationToken cancellationToken);
    // 0x0600033D  slot 65535  RVA 0x026CF118
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000CC
  public interface IAsyncOnJointBreakHandler
  {
    // 0x0600033E  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask<float> OnJointBreakAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000CD
  public sealed class AsyncJointBreakTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<float>
  {
    // 0x0600033F  slot 65535  RVA 0x026CF91C
    private void OnJointBreak(float breakForce);
    // 0x06000340  slot 65535  RVA 0x026CF978
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnJointBreakHandler GetOnJointBreakAsyncHandler();
    // 0x06000341  slot 65535  RVA 0x026CF9F0
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnJointBreakHandler GetOnJointBreakAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x06000342  slot 65535  RVA 0x026CFA78
    public Cysharp.Threading.Tasks.UniTask<float> OnJointBreakAsync();
    // 0x06000343  slot 65535  RVA 0x026CFB64
    public Cysharp.Threading.Tasks.UniTask<float> OnJointBreakAsync(System.Threading.CancellationToken cancellationToken);
    // 0x06000344  slot 65535  RVA 0x026CFC60
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000CE
  public interface IAsyncOnJointBreak2DHandler
  {
    // 0x06000345  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask<UnityEngine.Joint2D> OnJointBreak2DAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000CF
  public sealed class AsyncJointBreak2DTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<UnityEngine.Joint2D>
  {
    // 0x06000346  slot 65535  RVA 0x026CF540
    private void OnJointBreak2D(UnityEngine.Joint2D brokenJoint);
    // 0x06000347  slot 65535  RVA 0x026CF59C
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnJointBreak2DHandler GetOnJointBreak2DAsyncHandler();
    // 0x06000348  slot 65535  RVA 0x026CF614
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnJointBreak2DHandler GetOnJointBreak2DAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x06000349  slot 65535  RVA 0x026CF69C
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.Joint2D> OnJointBreak2DAsync();
    // 0x0600034A  slot 65535  RVA 0x026CF7B0
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.Joint2D> OnJointBreak2DAsync(System.Threading.CancellationToken cancellationToken);
    // 0x0600034B  slot 65535  RVA 0x026CF8D0
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000D0
  public interface IAsyncOnParticleCollisionHandler
  {
    // 0x0600034C  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask<UnityEngine.GameObject> OnParticleCollisionAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000D1
  public sealed class AsyncParticleCollisionTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<UnityEngine.GameObject>
  {
    // 0x0600034D  slot 65535  RVA 0x026D12F4
    private void OnParticleCollision(UnityEngine.GameObject other);
    // 0x0600034E  slot 65535  RVA 0x026D1350
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnParticleCollisionHandler GetOnParticleCollisionAsyncHandler();
    // 0x0600034F  slot 65535  RVA 0x026D13C8
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnParticleCollisionHandler GetOnParticleCollisionAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x06000350  slot 65535  RVA 0x026D1450
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.GameObject> OnParticleCollisionAsync();
    // 0x06000351  slot 65535  RVA 0x026D1564
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.GameObject> OnParticleCollisionAsync(System.Threading.CancellationToken cancellationToken);
    // 0x06000352  slot 65535  RVA 0x026D1684
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000D2
  public interface IAsyncOnParticleSystemStoppedHandler
  {
    // 0x06000353  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask OnParticleSystemStoppedAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000D3
  public sealed class AsyncParticleSystemStoppedTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<Cysharp.Threading.Tasks.AsyncUnit>
  {
    // 0x06000354  slot 65535  RVA 0x026D16D0
    private void OnParticleSystemStopped();
    // 0x06000355  slot 65535  RVA 0x026D173C
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnParticleSystemStoppedHandler GetOnParticleSystemStoppedAsyncHandler();
    // 0x06000356  slot 65535  RVA 0x026D17B4
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnParticleSystemStoppedHandler GetOnParticleSystemStoppedAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x06000357  slot 65535  RVA 0x026D183C
    public Cysharp.Threading.Tasks.UniTask OnParticleSystemStoppedAsync();
    // 0x06000358  slot 65535  RVA 0x026D1928
    public Cysharp.Threading.Tasks.UniTask OnParticleSystemStoppedAsync(System.Threading.CancellationToken cancellationToken);
    // 0x06000359  slot 65535  RVA 0x026D1A24
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000D4
  public interface IAsyncOnParticleTriggerHandler
  {
    // 0x0600035A  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask OnParticleTriggerAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000D5
  public sealed class AsyncParticleTriggerTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<Cysharp.Threading.Tasks.AsyncUnit>
  {
    // 0x0600035B  slot 65535  RVA 0x026D1A70
    private void OnParticleTrigger();
    // 0x0600035C  slot 65535  RVA 0x026D1ADC
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnParticleTriggerHandler GetOnParticleTriggerAsyncHandler();
    // 0x0600035D  slot 65535  RVA 0x026D1B54
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnParticleTriggerHandler GetOnParticleTriggerAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x0600035E  slot 65535  RVA 0x026D1BDC
    public Cysharp.Threading.Tasks.UniTask OnParticleTriggerAsync();
    // 0x0600035F  slot 65535  RVA 0x026D1CC8
    public Cysharp.Threading.Tasks.UniTask OnParticleTriggerAsync(System.Threading.CancellationToken cancellationToken);
    // 0x06000360  slot 65535  RVA 0x026D1DC4
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000D6
  public interface IAsyncOnParticleUpdateJobScheduledHandler
  {
    // 0x06000361  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask<UnityEngine.ParticleSystemJobs.ParticleSystemJobData> OnParticleUpdateJobScheduledAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000D7
  public sealed class AsyncParticleUpdateJobScheduledTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<UnityEngine.ParticleSystemJobs.ParticleSystemJobData>
  {
    // 0x06000362  slot 65535  RVA 0x026D1E10
    private void OnParticleUpdateJobScheduled(UnityEngine.ParticleSystemJobs.ParticleSystemJobData particles);
    // 0x06000363  slot 65535  RVA 0x026D1E9C
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnParticleUpdateJobScheduledHandler GetOnParticleUpdateJobScheduledAsyncHandler();
    // 0x06000364  slot 65535  RVA 0x026D1F14
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnParticleUpdateJobScheduledHandler GetOnParticleUpdateJobScheduledAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x06000365  slot 65535  RVA 0x026D1F9C
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.ParticleSystemJobs.ParticleSystemJobData> OnParticleUpdateJobScheduledAsync();
    // 0x06000366  slot 65535  RVA 0x026D20B4
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.ParticleSystemJobs.ParticleSystemJobData> OnParticleUpdateJobScheduledAsync(System.Threading.CancellationToken cancellationToken);
    // 0x06000367  slot 65535  RVA 0x026D21DC
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000D8
  public interface IAsyncOnPostRenderHandler
  {
    // 0x06000368  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask OnPostRenderAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000D9
  public sealed class AsyncPostRenderTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<Cysharp.Threading.Tasks.AsyncUnit>
  {
    // 0x06000369  slot 65535  RVA 0x026D3574
    private void OnPostRender();
    // 0x0600036A  slot 65535  RVA 0x026D35E0
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnPostRenderHandler GetOnPostRenderAsyncHandler();
    // 0x0600036B  slot 65535  RVA 0x026D3658
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnPostRenderHandler GetOnPostRenderAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x0600036C  slot 65535  RVA 0x026D36E0
    public Cysharp.Threading.Tasks.UniTask OnPostRenderAsync();
    // 0x0600036D  slot 65535  RVA 0x026D37CC
    public Cysharp.Threading.Tasks.UniTask OnPostRenderAsync(System.Threading.CancellationToken cancellationToken);
    // 0x0600036E  slot 65535  RVA 0x026D38C8
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000DA
  public interface IAsyncOnPreCullHandler
  {
    // 0x0600036F  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask OnPreCullAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000DB
  public sealed class AsyncPreCullTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<Cysharp.Threading.Tasks.AsyncUnit>
  {
    // 0x06000370  slot 65535  RVA 0x026D3914
    private void OnPreCull();
    // 0x06000371  slot 65535  RVA 0x026D3980
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnPreCullHandler GetOnPreCullAsyncHandler();
    // 0x06000372  slot 65535  RVA 0x026D39F8
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnPreCullHandler GetOnPreCullAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x06000373  slot 65535  RVA 0x026D3A80
    public Cysharp.Threading.Tasks.UniTask OnPreCullAsync();
    // 0x06000374  slot 65535  RVA 0x026D3B6C
    public Cysharp.Threading.Tasks.UniTask OnPreCullAsync(System.Threading.CancellationToken cancellationToken);
    // 0x06000375  slot 65535  RVA 0x026D3C68
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000DC
  public interface IAsyncOnPreRenderHandler
  {
    // 0x06000376  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask OnPreRenderAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000DD
  public sealed class AsyncPreRenderTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<Cysharp.Threading.Tasks.AsyncUnit>
  {
    // 0x06000377  slot 65535  RVA 0x026D3CB4
    private void OnPreRender();
    // 0x06000378  slot 65535  RVA 0x026D3D20
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnPreRenderHandler GetOnPreRenderAsyncHandler();
    // 0x06000379  slot 65535  RVA 0x026D3D98
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnPreRenderHandler GetOnPreRenderAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x0600037A  slot 65535  RVA 0x026D3E20
    public Cysharp.Threading.Tasks.UniTask OnPreRenderAsync();
    // 0x0600037B  slot 65535  RVA 0x026D3F0C
    public Cysharp.Threading.Tasks.UniTask OnPreRenderAsync(System.Threading.CancellationToken cancellationToken);
    // 0x0600037C  slot 65535  RVA 0x026D4008
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000DE
  public interface IAsyncOnRectTransformDimensionsChangeHandler
  {
    // 0x0600037D  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask OnRectTransformDimensionsChangeAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000DF
  public sealed class AsyncRectTransformDimensionsChangeTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<Cysharp.Threading.Tasks.AsyncUnit>
  {
    // 0x0600037E  slot 65535  RVA 0x026D4054
    private void OnRectTransformDimensionsChange();
    // 0x0600037F  slot 65535  RVA 0x026D40C0
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnRectTransformDimensionsChangeHandler GetOnRectTransformDimensionsChangeAsyncHandler();
    // 0x06000380  slot 65535  RVA 0x026D4138
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnRectTransformDimensionsChangeHandler GetOnRectTransformDimensionsChangeAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x06000381  slot 65535  RVA 0x026D41C0
    public Cysharp.Threading.Tasks.UniTask OnRectTransformDimensionsChangeAsync();
    // 0x06000382  slot 65535  RVA 0x026D42AC
    public Cysharp.Threading.Tasks.UniTask OnRectTransformDimensionsChangeAsync(System.Threading.CancellationToken cancellationToken);
    // 0x06000383  slot 65535  RVA 0x026D43A8
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000E0
  public interface IAsyncOnRectTransformRemovedHandler
  {
    // 0x06000384  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask OnRectTransformRemovedAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000E1
  public sealed class AsyncRectTransformRemovedTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<Cysharp.Threading.Tasks.AsyncUnit>
  {
    // 0x06000385  slot 65535  RVA 0x026D43F4
    private void OnRectTransformRemoved();
    // 0x06000386  slot 65535  RVA 0x026D4460
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnRectTransformRemovedHandler GetOnRectTransformRemovedAsyncHandler();
    // 0x06000387  slot 65535  RVA 0x026D44D8
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnRectTransformRemovedHandler GetOnRectTransformRemovedAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x06000388  slot 65535  RVA 0x026D4560
    public Cysharp.Threading.Tasks.UniTask OnRectTransformRemovedAsync();
    // 0x06000389  slot 65535  RVA 0x026D464C
    public Cysharp.Threading.Tasks.UniTask OnRectTransformRemovedAsync(System.Threading.CancellationToken cancellationToken);
    // 0x0600038A  slot 65535  RVA 0x026D4748
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000E2
  public interface IAsyncOnRenderImageHandler
  {
    // 0x0600038B  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask<System.ValueTuple<UnityEngine.RenderTexture, UnityEngine.RenderTexture>> OnRenderImageAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000E3
  public sealed class AsyncRenderImageTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<System.ValueTuple<UnityEngine.RenderTexture, UnityEngine.RenderTexture>>
  {
    // 0x0600038C  slot 65535  RVA 0x026D4794
    private void OnRenderImage(UnityEngine.RenderTexture source, UnityEngine.RenderTexture destination);
    // 0x0600038D  slot 65535  RVA 0x026D482C
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnRenderImageHandler GetOnRenderImageAsyncHandler();
    // 0x0600038E  slot 65535  RVA 0x026D48A4
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnRenderImageHandler GetOnRenderImageAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x0600038F  slot 65535  RVA 0x026D492C
    public Cysharp.Threading.Tasks.UniTask<System.ValueTuple<UnityEngine.RenderTexture, UnityEngine.RenderTexture>> OnRenderImageAsync();
    // 0x06000390  slot 65535  RVA 0x026D4A3C
    public Cysharp.Threading.Tasks.UniTask<System.ValueTuple<UnityEngine.RenderTexture, UnityEngine.RenderTexture>> OnRenderImageAsync(System.Threading.CancellationToken cancellationToken);
    // 0x06000391  slot 65535  RVA 0x026D4B54
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000E4
  public interface IAsyncOnRenderObjectHandler
  {
    // 0x06000392  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask OnRenderObjectAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000E5
  public sealed class AsyncRenderObjectTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<Cysharp.Threading.Tasks.AsyncUnit>
  {
    // 0x06000393  slot 65535  RVA 0x026D4BA0
    private void OnRenderObject();
    // 0x06000394  slot 65535  RVA 0x026D4C0C
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnRenderObjectHandler GetOnRenderObjectAsyncHandler();
    // 0x06000395  slot 65535  RVA 0x026D4C84
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnRenderObjectHandler GetOnRenderObjectAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x06000396  slot 65535  RVA 0x026D4D0C
    public Cysharp.Threading.Tasks.UniTask OnRenderObjectAsync();
    // 0x06000397  slot 65535  RVA 0x026D4DF8
    public Cysharp.Threading.Tasks.UniTask OnRenderObjectAsync(System.Threading.CancellationToken cancellationToken);
    // 0x06000398  slot 65535  RVA 0x026D4EF4
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000E6
  public interface IAsyncOnServerInitializedHandler
  {
    // 0x06000399  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask OnServerInitializedAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000E7
  public sealed class AsyncServerInitializedTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<Cysharp.Threading.Tasks.AsyncUnit>
  {
    // 0x0600039A  slot 65535  RVA 0x026D5A98
    private void OnServerInitialized();
    // 0x0600039B  slot 65535  RVA 0x026D5B04
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnServerInitializedHandler GetOnServerInitializedAsyncHandler();
    // 0x0600039C  slot 65535  RVA 0x026D5B7C
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnServerInitializedHandler GetOnServerInitializedAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x0600039D  slot 65535  RVA 0x026D5C04
    public Cysharp.Threading.Tasks.UniTask OnServerInitializedAsync();
    // 0x0600039E  slot 65535  RVA 0x026D5CF0
    public Cysharp.Threading.Tasks.UniTask OnServerInitializedAsync(System.Threading.CancellationToken cancellationToken);
    // 0x0600039F  slot 65535  RVA 0x026D5DEC
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000E8
  public interface IAsyncOnTransformChildrenChangedHandler
  {
    // 0x060003A0  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask OnTransformChildrenChangedAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000E9
  public sealed class AsyncTransformChildrenChangedTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<Cysharp.Threading.Tasks.AsyncUnit>
  {
    // 0x060003A1  slot 65535  RVA 0x026D6408
    private void OnTransformChildrenChanged();
    // 0x060003A2  slot 65535  RVA 0x026D6474
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnTransformChildrenChangedHandler GetOnTransformChildrenChangedAsyncHandler();
    // 0x060003A3  slot 65535  RVA 0x026D64EC
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnTransformChildrenChangedHandler GetOnTransformChildrenChangedAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x060003A4  slot 65535  RVA 0x026D6574
    public Cysharp.Threading.Tasks.UniTask OnTransformChildrenChangedAsync();
    // 0x060003A5  slot 65535  RVA 0x026D6660
    public Cysharp.Threading.Tasks.UniTask OnTransformChildrenChangedAsync(System.Threading.CancellationToken cancellationToken);
    // 0x060003A6  slot 65535  RVA 0x026D675C
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000EA
  public interface IAsyncOnTransformParentChangedHandler
  {
    // 0x060003A7  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask OnTransformParentChangedAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000EB
  public sealed class AsyncTransformParentChangedTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<Cysharp.Threading.Tasks.AsyncUnit>
  {
    // 0x060003A8  slot 65535  RVA 0x026D67A8
    private void OnTransformParentChanged();
    // 0x060003A9  slot 65535  RVA 0x026D6814
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnTransformParentChangedHandler GetOnTransformParentChangedAsyncHandler();
    // 0x060003AA  slot 65535  RVA 0x026D688C
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnTransformParentChangedHandler GetOnTransformParentChangedAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x060003AB  slot 65535  RVA 0x026D6914
    public Cysharp.Threading.Tasks.UniTask OnTransformParentChangedAsync();
    // 0x060003AC  slot 65535  RVA 0x026D6A00
    public Cysharp.Threading.Tasks.UniTask OnTransformParentChangedAsync(System.Threading.CancellationToken cancellationToken);
    // 0x060003AD  slot 65535  RVA 0x026D6AFC
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000EC
  public interface IAsyncOnTriggerEnterHandler
  {
    // 0x060003AE  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask<UnityEngine.Collider> OnTriggerEnterAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000ED
  public sealed class AsyncTriggerEnterTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<UnityEngine.Collider>
  {
    // 0x060003AF  slot 65535  RVA 0x026D6F24
    private void OnTriggerEnter(UnityEngine.Collider other);
    // 0x060003B0  slot 65535  RVA 0x026D6F80
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnTriggerEnterHandler GetOnTriggerEnterAsyncHandler();
    // 0x060003B1  slot 65535  RVA 0x026D6FF8
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnTriggerEnterHandler GetOnTriggerEnterAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x060003B2  slot 65535  RVA 0x026D7080
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.Collider> OnTriggerEnterAsync();
    // 0x060003B3  slot 65535  RVA 0x026D7194
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.Collider> OnTriggerEnterAsync(System.Threading.CancellationToken cancellationToken);
    // 0x060003B4  slot 65535  RVA 0x026D72B4
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000EE
  public interface IAsyncOnTriggerEnter2DHandler
  {
    // 0x060003B5  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask<UnityEngine.Collider2D> OnTriggerEnter2DAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000EF
  public sealed class AsyncTriggerEnter2DTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<UnityEngine.Collider2D>
  {
    // 0x060003B6  slot 65535  RVA 0x026D6B48
    private void OnTriggerEnter2D(UnityEngine.Collider2D other);
    // 0x060003B7  slot 65535  RVA 0x026D6BA4
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnTriggerEnter2DHandler GetOnTriggerEnter2DAsyncHandler();
    // 0x060003B8  slot 65535  RVA 0x026D6C1C
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnTriggerEnter2DHandler GetOnTriggerEnter2DAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x060003B9  slot 65535  RVA 0x026D6CA4
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.Collider2D> OnTriggerEnter2DAsync();
    // 0x060003BA  slot 65535  RVA 0x026D6DB8
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.Collider2D> OnTriggerEnter2DAsync(System.Threading.CancellationToken cancellationToken);
    // 0x060003BB  slot 65535  RVA 0x026D6ED8
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000F0
  public interface IAsyncOnTriggerExitHandler
  {
    // 0x060003BC  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask<UnityEngine.Collider> OnTriggerExitAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000F1
  public sealed class AsyncTriggerExitTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<UnityEngine.Collider>
  {
    // 0x060003BD  slot 65535  RVA 0x026D76DC
    private void OnTriggerExit(UnityEngine.Collider other);
    // 0x060003BE  slot 65535  RVA 0x026D7738
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnTriggerExitHandler GetOnTriggerExitAsyncHandler();
    // 0x060003BF  slot 65535  RVA 0x026D77B0
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnTriggerExitHandler GetOnTriggerExitAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x060003C0  slot 65535  RVA 0x026D7838
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.Collider> OnTriggerExitAsync();
    // 0x060003C1  slot 65535  RVA 0x026D794C
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.Collider> OnTriggerExitAsync(System.Threading.CancellationToken cancellationToken);
    // 0x060003C2  slot 65535  RVA 0x026D7A6C
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000F2
  public interface IAsyncOnTriggerExit2DHandler
  {
    // 0x060003C3  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask<UnityEngine.Collider2D> OnTriggerExit2DAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000F3
  public sealed class AsyncTriggerExit2DTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<UnityEngine.Collider2D>
  {
    // 0x060003C4  slot 65535  RVA 0x026D7300
    private void OnTriggerExit2D(UnityEngine.Collider2D other);
    // 0x060003C5  slot 65535  RVA 0x026D735C
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnTriggerExit2DHandler GetOnTriggerExit2DAsyncHandler();
    // 0x060003C6  slot 65535  RVA 0x026D73D4
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnTriggerExit2DHandler GetOnTriggerExit2DAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x060003C7  slot 65535  RVA 0x026D745C
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.Collider2D> OnTriggerExit2DAsync();
    // 0x060003C8  slot 65535  RVA 0x026D7570
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.Collider2D> OnTriggerExit2DAsync(System.Threading.CancellationToken cancellationToken);
    // 0x060003C9  slot 65535  RVA 0x026D7690
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000F4
  public interface IAsyncOnTriggerStayHandler
  {
    // 0x060003CA  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask<UnityEngine.Collider> OnTriggerStayAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000F5
  public sealed class AsyncTriggerStayTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<UnityEngine.Collider>
  {
    // 0x060003CB  slot 65535  RVA 0x026D7E94
    private void OnTriggerStay(UnityEngine.Collider other);
    // 0x060003CC  slot 65535  RVA 0x026D7EF0
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnTriggerStayHandler GetOnTriggerStayAsyncHandler();
    // 0x060003CD  slot 65535  RVA 0x026D7F68
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnTriggerStayHandler GetOnTriggerStayAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x060003CE  slot 65535  RVA 0x026D7FF0
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.Collider> OnTriggerStayAsync();
    // 0x060003CF  slot 65535  RVA 0x026D8104
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.Collider> OnTriggerStayAsync(System.Threading.CancellationToken cancellationToken);
    // 0x060003D0  slot 65535  RVA 0x026D8224
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000F6
  public interface IAsyncOnTriggerStay2DHandler
  {
    // 0x060003D1  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask<UnityEngine.Collider2D> OnTriggerStay2DAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000F7
  public sealed class AsyncTriggerStay2DTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<UnityEngine.Collider2D>
  {
    // 0x060003D2  slot 65535  RVA 0x026D7AB8
    private void OnTriggerStay2D(UnityEngine.Collider2D other);
    // 0x060003D3  slot 65535  RVA 0x026D7B14
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnTriggerStay2DHandler GetOnTriggerStay2DAsyncHandler();
    // 0x060003D4  slot 65535  RVA 0x026D7B8C
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnTriggerStay2DHandler GetOnTriggerStay2DAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x060003D5  slot 65535  RVA 0x026D7C14
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.Collider2D> OnTriggerStay2DAsync();
    // 0x060003D6  slot 65535  RVA 0x026D7D28
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.Collider2D> OnTriggerStay2DAsync(System.Threading.CancellationToken cancellationToken);
    // 0x060003D7  slot 65535  RVA 0x026D7E48
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000F8
  public interface IAsyncOnValidateHandler
  {
    // 0x060003D8  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask OnValidateAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000F9
  public sealed class AsyncValidateTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<Cysharp.Threading.Tasks.AsyncUnit>
  {
    // 0x060003D9  slot 65535  RVA 0x026D9548
    private void OnValidate();
    // 0x060003DA  slot 65535  RVA 0x026D95B4
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnValidateHandler GetOnValidateAsyncHandler();
    // 0x060003DB  slot 65535  RVA 0x026D962C
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnValidateHandler GetOnValidateAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x060003DC  slot 65535  RVA 0x026D96B4
    public Cysharp.Threading.Tasks.UniTask OnValidateAsync();
    // 0x060003DD  slot 65535  RVA 0x026D97A0
    public Cysharp.Threading.Tasks.UniTask OnValidateAsync(System.Threading.CancellationToken cancellationToken);
    // 0x060003DE  slot 65535  RVA 0x026D989C
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000FA
  public interface IAsyncOnWillRenderObjectHandler
  {
    // 0x060003DF  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask OnWillRenderObjectAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000FB
  public sealed class AsyncWillRenderObjectTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<Cysharp.Threading.Tasks.AsyncUnit>
  {
    // 0x060003E0  slot 65535  RVA 0x026D98E8
    private void OnWillRenderObject();
    // 0x060003E1  slot 65535  RVA 0x026D9954
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnWillRenderObjectHandler GetOnWillRenderObjectAsyncHandler();
    // 0x060003E2  slot 65535  RVA 0x026D99CC
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnWillRenderObjectHandler GetOnWillRenderObjectAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x060003E3  slot 65535  RVA 0x026D9A54
    public Cysharp.Threading.Tasks.UniTask OnWillRenderObjectAsync();
    // 0x060003E4  slot 65535  RVA 0x026D9B40
    public Cysharp.Threading.Tasks.UniTask OnWillRenderObjectAsync(System.Threading.CancellationToken cancellationToken);
    // 0x060003E5  slot 65535  RVA 0x026D9C3C
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000FC
  public interface IAsyncResetHandler
  {
    // 0x060003E6  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask ResetAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000FD
  public sealed class AsyncResetTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<Cysharp.Threading.Tasks.AsyncUnit>
  {
    // 0x060003E7  slot 65535  RVA 0x026D4F40
    private void Reset();
    // 0x060003E8  slot 65535  RVA 0x026D4FAC
    public Cysharp.Threading.Tasks.Triggers.IAsyncResetHandler GetResetAsyncHandler();
    // 0x060003E9  slot 65535  RVA 0x026D5024
    public Cysharp.Threading.Tasks.Triggers.IAsyncResetHandler GetResetAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x060003EA  slot 65535  RVA 0x026D50AC
    public Cysharp.Threading.Tasks.UniTask ResetAsync();
    // 0x060003EB  slot 65535  RVA 0x026D5198
    public Cysharp.Threading.Tasks.UniTask ResetAsync(System.Threading.CancellationToken cancellationToken);
    // 0x060003EC  slot 65535  RVA 0x026D5294
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000FE
  public interface IAsyncUpdateHandler
  {
    // 0x060003ED  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask UpdateAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x020000FF
  public sealed class AsyncUpdateTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<Cysharp.Threading.Tasks.AsyncUnit>
  {
    // 0x060003EE  slot 65535  RVA 0x026D91A8
    private void Update();
    // 0x060003EF  slot 65535  RVA 0x026D9214
    public Cysharp.Threading.Tasks.Triggers.IAsyncUpdateHandler GetUpdateAsyncHandler();
    // 0x060003F0  slot 65535  RVA 0x026D928C
    public Cysharp.Threading.Tasks.Triggers.IAsyncUpdateHandler GetUpdateAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x060003F1  slot 65535  RVA 0x026D9314
    public Cysharp.Threading.Tasks.UniTask UpdateAsync();
    // 0x060003F2  slot 65535  RVA 0x026D9400
    public Cysharp.Threading.Tasks.UniTask UpdateAsync(System.Threading.CancellationToken cancellationToken);
    // 0x060003F3  slot 65535  RVA 0x026D94FC
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x02000100
  public interface IAsyncOnBeginDragHandler
  {
    // 0x060003F4  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.PointerEventData> OnBeginDragAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x02000101
  public sealed class AsyncBeginDragTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<UnityEngine.EventSystems.PointerEventData>
  {
    // 0x060003F5  slot 5  RVA 0x026CA3CC
    private virtual sealed void UnityEngine.EventSystems.IBeginDragHandler.OnBeginDrag(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x060003F6  slot 65535  RVA 0x026CA428
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnBeginDragHandler GetOnBeginDragAsyncHandler();
    // 0x060003F7  slot 65535  RVA 0x026CA4A0
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnBeginDragHandler GetOnBeginDragAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x060003F8  slot 65535  RVA 0x026CA528
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.PointerEventData> OnBeginDragAsync();
    // 0x060003F9  slot 65535  RVA 0x026CA63C
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.PointerEventData> OnBeginDragAsync(System.Threading.CancellationToken cancellationToken);
    // 0x060003FA  slot 65535  RVA 0x026CA75C
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x02000102
  public interface IAsyncOnCancelHandler
  {
    // 0x060003FB  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.BaseEventData> OnCancelAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x02000103
  public sealed class AsyncCancelTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<UnityEngine.EventSystems.BaseEventData>
  {
    // 0x060003FC  slot 5  RVA 0x026CA7A8
    private virtual sealed void UnityEngine.EventSystems.ICancelHandler.OnCancel(UnityEngine.EventSystems.BaseEventData eventData);
    // 0x060003FD  slot 65535  RVA 0x026CA804
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnCancelHandler GetOnCancelAsyncHandler();
    // 0x060003FE  slot 65535  RVA 0x026CA87C
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnCancelHandler GetOnCancelAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x060003FF  slot 65535  RVA 0x026CA904
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.BaseEventData> OnCancelAsync();
    // 0x06000400  slot 65535  RVA 0x026CAA18
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.BaseEventData> OnCancelAsync(System.Threading.CancellationToken cancellationToken);
    // 0x06000401  slot 65535  RVA 0x026CAB38
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x02000104
  public interface IAsyncOnDeselectHandler
  {
    // 0x06000402  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.BaseEventData> OnDeselectAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x02000105
  public sealed class AsyncDeselectTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<UnityEngine.EventSystems.BaseEventData>
  {
    // 0x06000403  slot 5  RVA 0x026CC688
    private virtual sealed void UnityEngine.EventSystems.IDeselectHandler.OnDeselect(UnityEngine.EventSystems.BaseEventData eventData);
    // 0x06000404  slot 65535  RVA 0x026CC6E4
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnDeselectHandler GetOnDeselectAsyncHandler();
    // 0x06000405  slot 65535  RVA 0x026CC75C
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnDeselectHandler GetOnDeselectAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x06000406  slot 65535  RVA 0x026CC7E4
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.BaseEventData> OnDeselectAsync();
    // 0x06000407  slot 65535  RVA 0x026CC8F8
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.BaseEventData> OnDeselectAsync(System.Threading.CancellationToken cancellationToken);
    // 0x06000408  slot 65535  RVA 0x026CCA18
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x02000106
  public interface IAsyncOnDragHandler
  {
    // 0x06000409  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.PointerEventData> OnDragAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x02000107
  public sealed class AsyncDragTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<UnityEngine.EventSystems.PointerEventData>
  {
    // 0x0600040A  slot 5  RVA 0x026CD3B0
    private virtual sealed void UnityEngine.EventSystems.IDragHandler.OnDrag(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x0600040B  slot 65535  RVA 0x026CD40C
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnDragHandler GetOnDragAsyncHandler();
    // 0x0600040C  slot 65535  RVA 0x026CD484
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnDragHandler GetOnDragAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x0600040D  slot 65535  RVA 0x026CD50C
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.PointerEventData> OnDragAsync();
    // 0x0600040E  slot 65535  RVA 0x026CD620
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.PointerEventData> OnDragAsync(System.Threading.CancellationToken cancellationToken);
    // 0x0600040F  slot 65535  RVA 0x026CD740
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x02000108
  public interface IAsyncOnDropHandler
  {
    // 0x06000410  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.PointerEventData> OnDropAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x02000109
  public sealed class AsyncDropTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<UnityEngine.EventSystems.PointerEventData>
  {
    // 0x06000411  slot 5  RVA 0x026CDECC
    private virtual sealed void UnityEngine.EventSystems.IDropHandler.OnDrop(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x06000412  slot 65535  RVA 0x026CDF28
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnDropHandler GetOnDropAsyncHandler();
    // 0x06000413  slot 65535  RVA 0x026CDFA0
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnDropHandler GetOnDropAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x06000414  slot 65535  RVA 0x026CE028
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.PointerEventData> OnDropAsync();
    // 0x06000415  slot 65535  RVA 0x026CE13C
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.PointerEventData> OnDropAsync(System.Threading.CancellationToken cancellationToken);
    // 0x06000416  slot 65535  RVA 0x026CE25C
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x0200010A
  public interface IAsyncOnEndDragHandler
  {
    // 0x06000417  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.PointerEventData> OnEndDragAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x0200010B
  public sealed class AsyncEndDragTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<UnityEngine.EventSystems.PointerEventData>
  {
    // 0x06000418  slot 5  RVA 0x026CE648
    private virtual sealed void UnityEngine.EventSystems.IEndDragHandler.OnEndDrag(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x06000419  slot 65535  RVA 0x026CE6A4
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnEndDragHandler GetOnEndDragAsyncHandler();
    // 0x0600041A  slot 65535  RVA 0x026CE71C
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnEndDragHandler GetOnEndDragAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x0600041B  slot 65535  RVA 0x026CE7A4
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.PointerEventData> OnEndDragAsync();
    // 0x0600041C  slot 65535  RVA 0x026CE8B8
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.PointerEventData> OnEndDragAsync(System.Threading.CancellationToken cancellationToken);
    // 0x0600041D  slot 65535  RVA 0x026CE9D8
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x0200010C
  public interface IAsyncOnInitializePotentialDragHandler
  {
    // 0x0600041E  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.PointerEventData> OnInitializePotentialDragAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x0200010D
  public sealed class AsyncInitializePotentialDragTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<UnityEngine.EventSystems.PointerEventData>
  {
    // 0x0600041F  slot 5  RVA 0x026CF164
    private virtual sealed void UnityEngine.EventSystems.IInitializePotentialDragHandler.OnInitializePotentialDrag(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x06000420  slot 65535  RVA 0x026CF1C0
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnInitializePotentialDragHandler GetOnInitializePotentialDragAsyncHandler();
    // 0x06000421  slot 65535  RVA 0x026CF238
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnInitializePotentialDragHandler GetOnInitializePotentialDragAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x06000422  slot 65535  RVA 0x026CF2C0
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.PointerEventData> OnInitializePotentialDragAsync();
    // 0x06000423  slot 65535  RVA 0x026CF3D4
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.PointerEventData> OnInitializePotentialDragAsync(System.Threading.CancellationToken cancellationToken);
    // 0x06000424  slot 65535  RVA 0x026CF4F4
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x0200010E
  public interface IAsyncOnMoveHandler
  {
    // 0x06000425  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.AxisEventData> OnMoveAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x0200010F
  public sealed class AsyncMoveTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<UnityEngine.EventSystems.AxisEventData>
  {
    // 0x06000426  slot 5  RVA 0x026D0B78
    private virtual sealed void UnityEngine.EventSystems.IMoveHandler.OnMove(UnityEngine.EventSystems.AxisEventData eventData);
    // 0x06000427  slot 65535  RVA 0x026D0BD4
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnMoveHandler GetOnMoveAsyncHandler();
    // 0x06000428  slot 65535  RVA 0x026D0C4C
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnMoveHandler GetOnMoveAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x06000429  slot 65535  RVA 0x026D0CD4
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.AxisEventData> OnMoveAsync();
    // 0x0600042A  slot 65535  RVA 0x026D0DE8
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.AxisEventData> OnMoveAsync(System.Threading.CancellationToken cancellationToken);
    // 0x0600042B  slot 65535  RVA 0x026D0F08
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x02000110
  public interface IAsyncOnPointerClickHandler
  {
    // 0x0600042C  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.PointerEventData> OnPointerClickAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x02000111
  public sealed class AsyncPointerClickTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<UnityEngine.EventSystems.PointerEventData>
  {
    // 0x0600042D  slot 5  RVA 0x026D2228
    private virtual sealed void UnityEngine.EventSystems.IPointerClickHandler.OnPointerClick(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x0600042E  slot 65535  RVA 0x026D2284
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnPointerClickHandler GetOnPointerClickAsyncHandler();
    // 0x0600042F  slot 65535  RVA 0x026D22FC
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnPointerClickHandler GetOnPointerClickAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x06000430  slot 65535  RVA 0x026D2384
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.PointerEventData> OnPointerClickAsync();
    // 0x06000431  slot 65535  RVA 0x026D2498
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.PointerEventData> OnPointerClickAsync(System.Threading.CancellationToken cancellationToken);
    // 0x06000432  slot 65535  RVA 0x026D25B8
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x02000112
  public interface IAsyncOnPointerDownHandler
  {
    // 0x06000433  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.PointerEventData> OnPointerDownAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x02000113
  public sealed class AsyncPointerDownTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<UnityEngine.EventSystems.PointerEventData>
  {
    // 0x06000434  slot 5  RVA 0x026D2604
    private virtual sealed void UnityEngine.EventSystems.IPointerDownHandler.OnPointerDown(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x06000435  slot 65535  RVA 0x026D2660
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnPointerDownHandler GetOnPointerDownAsyncHandler();
    // 0x06000436  slot 65535  RVA 0x026D26D8
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnPointerDownHandler GetOnPointerDownAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x06000437  slot 65535  RVA 0x026D2760
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.PointerEventData> OnPointerDownAsync();
    // 0x06000438  slot 65535  RVA 0x026D2874
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.PointerEventData> OnPointerDownAsync(System.Threading.CancellationToken cancellationToken);
    // 0x06000439  slot 65535  RVA 0x026D2994
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x02000114
  public interface IAsyncOnPointerEnterHandler
  {
    // 0x0600043A  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.PointerEventData> OnPointerEnterAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x02000115
  public sealed class AsyncPointerEnterTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<UnityEngine.EventSystems.PointerEventData>
  {
    // 0x0600043B  slot 5  RVA 0x026D29E0
    private virtual sealed void UnityEngine.EventSystems.IPointerEnterHandler.OnPointerEnter(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x0600043C  slot 65535  RVA 0x026D2A3C
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnPointerEnterHandler GetOnPointerEnterAsyncHandler();
    // 0x0600043D  slot 65535  RVA 0x026D2AB4
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnPointerEnterHandler GetOnPointerEnterAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x0600043E  slot 65535  RVA 0x026D2B3C
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.PointerEventData> OnPointerEnterAsync();
    // 0x0600043F  slot 65535  RVA 0x026D2C50
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.PointerEventData> OnPointerEnterAsync(System.Threading.CancellationToken cancellationToken);
    // 0x06000440  slot 65535  RVA 0x026D2D70
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x02000116
  public interface IAsyncOnPointerExitHandler
  {
    // 0x06000441  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.PointerEventData> OnPointerExitAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x02000117
  public sealed class AsyncPointerExitTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<UnityEngine.EventSystems.PointerEventData>
  {
    // 0x06000442  slot 5  RVA 0x026D2DBC
    private virtual sealed void UnityEngine.EventSystems.IPointerExitHandler.OnPointerExit(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x06000443  slot 65535  RVA 0x026D2E18
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnPointerExitHandler GetOnPointerExitAsyncHandler();
    // 0x06000444  slot 65535  RVA 0x026D2E90
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnPointerExitHandler GetOnPointerExitAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x06000445  slot 65535  RVA 0x026D2F18
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.PointerEventData> OnPointerExitAsync();
    // 0x06000446  slot 65535  RVA 0x026D302C
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.PointerEventData> OnPointerExitAsync(System.Threading.CancellationToken cancellationToken);
    // 0x06000447  slot 65535  RVA 0x026D314C
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x02000118
  public interface IAsyncOnPointerUpHandler
  {
    // 0x06000448  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.PointerEventData> OnPointerUpAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x02000119
  public sealed class AsyncPointerUpTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<UnityEngine.EventSystems.PointerEventData>
  {
    // 0x06000449  slot 5  RVA 0x026D3198
    private virtual sealed void UnityEngine.EventSystems.IPointerUpHandler.OnPointerUp(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x0600044A  slot 65535  RVA 0x026D31F4
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnPointerUpHandler GetOnPointerUpAsyncHandler();
    // 0x0600044B  slot 65535  RVA 0x026D326C
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnPointerUpHandler GetOnPointerUpAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x0600044C  slot 65535  RVA 0x026D32F4
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.PointerEventData> OnPointerUpAsync();
    // 0x0600044D  slot 65535  RVA 0x026D3408
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.PointerEventData> OnPointerUpAsync(System.Threading.CancellationToken cancellationToken);
    // 0x0600044E  slot 65535  RVA 0x026D3528
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x0200011A
  public interface IAsyncOnScrollHandler
  {
    // 0x0600044F  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.PointerEventData> OnScrollAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x0200011B
  public sealed class AsyncScrollTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<UnityEngine.EventSystems.PointerEventData>
  {
    // 0x06000450  slot 5  RVA 0x026D52E0
    private virtual sealed void UnityEngine.EventSystems.IScrollHandler.OnScroll(UnityEngine.EventSystems.PointerEventData eventData);
    // 0x06000451  slot 65535  RVA 0x026D533C
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnScrollHandler GetOnScrollAsyncHandler();
    // 0x06000452  slot 65535  RVA 0x026D53B4
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnScrollHandler GetOnScrollAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x06000453  slot 65535  RVA 0x026D543C
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.PointerEventData> OnScrollAsync();
    // 0x06000454  slot 65535  RVA 0x026D5550
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.PointerEventData> OnScrollAsync(System.Threading.CancellationToken cancellationToken);
    // 0x06000455  slot 65535  RVA 0x026D5670
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x0200011C
  public interface IAsyncOnSelectHandler
  {
    // 0x06000456  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.BaseEventData> OnSelectAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x0200011D
  public sealed class AsyncSelectTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<UnityEngine.EventSystems.BaseEventData>
  {
    // 0x06000457  slot 5  RVA 0x026D56BC
    private virtual sealed void UnityEngine.EventSystems.ISelectHandler.OnSelect(UnityEngine.EventSystems.BaseEventData eventData);
    // 0x06000458  slot 65535  RVA 0x026D5718
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnSelectHandler GetOnSelectAsyncHandler();
    // 0x06000459  slot 65535  RVA 0x026D5790
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnSelectHandler GetOnSelectAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x0600045A  slot 65535  RVA 0x026D5818
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.BaseEventData> OnSelectAsync();
    // 0x0600045B  slot 65535  RVA 0x026D592C
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.BaseEventData> OnSelectAsync(System.Threading.CancellationToken cancellationToken);
    // 0x0600045C  slot 65535  RVA 0x026D5A4C
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x0200011E
  public interface IAsyncOnSubmitHandler
  {
    // 0x0600045D  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.BaseEventData> OnSubmitAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x0200011F
  public sealed class AsyncSubmitTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<UnityEngine.EventSystems.BaseEventData>
  {
    // 0x0600045E  slot 5  RVA 0x026D602C
    private virtual sealed void UnityEngine.EventSystems.ISubmitHandler.OnSubmit(UnityEngine.EventSystems.BaseEventData eventData);
    // 0x0600045F  slot 65535  RVA 0x026D6088
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnSubmitHandler GetOnSubmitAsyncHandler();
    // 0x06000460  slot 65535  RVA 0x026D6100
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnSubmitHandler GetOnSubmitAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x06000461  slot 65535  RVA 0x026D6188
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.BaseEventData> OnSubmitAsync();
    // 0x06000462  slot 65535  RVA 0x026D629C
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.BaseEventData> OnSubmitAsync(System.Threading.CancellationToken cancellationToken);
    // 0x06000463  slot 65535  RVA 0x026D63BC
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x02000120
  public interface IAsyncOnUpdateSelectedHandler
  {
    // 0x06000464  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.BaseEventData> OnUpdateSelectedAsync();
  }
}

namespace Cysharp.Threading.Tasks.Triggers
{
  // token 0x02000121
  public sealed class AsyncUpdateSelectedTrigger : Cysharp.Threading.Tasks.Triggers.AsyncTriggerBase<UnityEngine.EventSystems.BaseEventData>
  {
    // 0x06000465  slot 5  RVA 0x026D8DCC
    private virtual sealed void UnityEngine.EventSystems.IUpdateSelectedHandler.OnUpdateSelected(UnityEngine.EventSystems.BaseEventData eventData);
    // 0x06000466  slot 65535  RVA 0x026D8E28
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnUpdateSelectedHandler GetOnUpdateSelectedAsyncHandler();
    // 0x06000467  slot 65535  RVA 0x026D8EA0
    public Cysharp.Threading.Tasks.Triggers.IAsyncOnUpdateSelectedHandler GetOnUpdateSelectedAsyncHandler(System.Threading.CancellationToken cancellationToken);
    // 0x06000468  slot 65535  RVA 0x026D8F28
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.BaseEventData> OnUpdateSelectedAsync();
    // 0x06000469  slot 65535  RVA 0x026D903C
    public Cysharp.Threading.Tasks.UniTask<UnityEngine.EventSystems.BaseEventData> OnUpdateSelectedAsync(System.Threading.CancellationToken cancellationToken);
    // 0x0600046A  slot 65535  RVA 0x026D915C
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Internal
{
  // token 0x02000122
  internal sealed class ArrayPool`1
  {
    // 0x04000164
    T[] EmptyArray;
    // 0x04000165
    Cysharp.Threading.Tasks.Internal.ArrayPool<T> Shared;
    // 0x04000166
    Cysharp.Threading.Tasks.Internal.MinimumQueue<T[]>[] buckets;
    // 0x04000167
    System.Threading.SpinLock[] locks;
    // 0x0600046B  slot 65535  no body
    private void .ctor();
    // 0x0600046C  slot 65535  no body
    public T[] Rent(int minimumLength);
    // 0x0600046D  slot 65535  no body
    public void Return(T[] array, bool clearArray);
    // 0x0600046E  slot 65535  no body
    private static int CalculateSize(int size);
    // 0x0600046F  slot 65535  no body
    private static int GetQueueIndex(int size);
    // 0x06000470  slot 65535  no body
    private static void .cctor();
  }
}

  // token 0x02000124
  public sealed struct RentArray`1
  {
    // 0x04000168
    T[] Array;
    // 0x04000169
    int Length;
    // 0x0400016A
    Cysharp.Threading.Tasks.Internal.ArrayPool<T> pool;
    // 0x06000474  slot 65535  no body
    public void .ctor(T[] array, int length, Cysharp.Threading.Tasks.Internal.ArrayPool<T> pool);
    // 0x06000475  slot 4  no body
    public virtual sealed void Dispose();
    // 0x06000476  slot 65535  no body
    public void DisposeManually(bool clearArray);
  }

namespace Cysharp.Threading.Tasks.Internal
{
  // token 0x02000123
  internal sealed interface ArrayPoolUtil
  {
    // 0x06000471  slot 65535  no body
    internal static void EnsureCapacity(T[] array, int index, Cysharp.Threading.Tasks.Internal.ArrayPool<T> pool);
    // 0x06000472  slot 65535  no body
    private static void EnsureCapacityCore(T[] array, int index, Cysharp.Threading.Tasks.Internal.ArrayPool<T> pool);
    // 0x06000473  slot 65535  no body
    public static RentArray<T> Materialize(System.Collections.Generic.IEnumerable<T> source);
  }
}

namespace Cysharp.Threading.Tasks.Internal
{
  // token 0x02000125
  internal sealed class ContinuationQueue
  {
    // 0x0400016B
    Cysharp.Threading.Tasks.PlayerLoopTiming timing;
    // 0x0400016C
    System.Threading.SpinLock gate;
    // 0x0400016D
    bool dequing;
    // 0x0400016E
    int actionListCount;
    // 0x0400016F
    System.Action[] actionList;
    // 0x04000170
    int waitingListCount;
    // 0x04000171
    System.Action[] waitingList;
    // 0x06000477  slot 65535  RVA 0x026DA964
    public void .ctor(Cysharp.Threading.Tasks.PlayerLoopTiming timing);
    // 0x06000478  slot 65535  RVA 0x026DAA00
    public void Enqueue(System.Action continuation);
    // 0x06000479  slot 65535  RVA 0x026DAC8C
    public void Run();
    // 0x0600047A  slot 65535  RVA 0x026DAC90
    private void RunCore();
  }
}

namespace Cysharp.Threading.Tasks.Internal
{
  // token 0x02000126
  internal sealed interface Error
  {
    // 0x0600047B  slot 65535  no body
    public static void ThrowArgumentNullException(T value, string paramName);
    // 0x0600047C  slot 65535  RVA 0x026DAFB8
    private static void ThrowArgumentNullExceptionCore(string paramName);
    // 0x0600047D  slot 65535  no body
    public static void ThrowWhenContinuationIsAlreadyRegistered(T continuationField);
    // 0x0600047E  slot 65535  RVA 0x026DB000
    private static void ThrowInvalidOperationExceptionCore(string message);
  }
}

namespace Cysharp.Threading.Tasks.Internal
{
  // token 0x02000127
  internal class MinimumQueue`1
  {
    // 0x04000172
    T[] array;
    // 0x04000173
    int head;
    // 0x04000174
    int tail;
    // 0x04000175
    int size;
    // 0x0600047F  slot 65535  no body
    public void .ctor(int capacity);
    // 0x06000480  slot 65535  no body
    public int get_Count();
    // 0x06000481  slot 65535  no body
    public void Enqueue(T item);
    // 0x06000482  slot 65535  no body
    public T Dequeue();
    // 0x06000483  slot 65535  no body
    private void Grow();
    // 0x06000484  slot 65535  no body
    private void SetCapacity(int capacity);
    // 0x06000485  slot 65535  no body
    private void MoveNext(int index);
    // 0x06000486  slot 65535  no body
    private void ThrowForEmptyQueue();
    // 0x17000032
    public T Count { get; set; }
  }
}

  // token 0x02000129
  private sealed class <>c
  {
    // 0x0400017E
    <>c <>9;
    // 0x0400017F
    System.Action<System.Exception> <>9__9_0;
    // 0x0600048B  slot 65535  RVA 0x026E2ED4
    private static void .cctor();
    // 0x0600048C  slot 65535  RVA 0x026E2F34
    public void .ctor();
    // 0x0600048D  slot 65535  RVA 0x026E2F3C
    internal void <.ctor>b__9_0(System.Exception ex);
  }

namespace Cysharp.Threading.Tasks.Internal
{
  // token 0x02000128
  internal sealed class PlayerLoopRunner
  {
    // 0x04000176
    Cysharp.Threading.Tasks.PlayerLoopTiming timing;
    // 0x04000177
    object runningAndQueueLock;
    // 0x04000178
    object arrayLock;
    // 0x04000179
    System.Action<System.Exception> unhandledExceptionCallback;
    // 0x0400017A
    int tail;
    // 0x0400017B
    bool running;
    // 0x0400017C
    Cysharp.Threading.Tasks.IPlayerLoopItem[] loopItems;
    // 0x0400017D
    Cysharp.Threading.Tasks.Internal.MinimumQueue<Cysharp.Threading.Tasks.IPlayerLoopItem> waitQueue;
    // 0x06000487  slot 65535  RVA 0x026DCEAC
    public void .ctor(Cysharp.Threading.Tasks.PlayerLoopTiming timing);
    // 0x06000488  slot 65535  RVA 0x026DD118
    public void AddAction(Cysharp.Threading.Tasks.IPlayerLoopItem item);
    // 0x06000489  slot 65535  RVA 0x026DD8E4
    public void Run();
    // 0x0600048A  slot 65535  RVA 0x026DD8E8
    private void RunCore();
  }
}

  // token 0x0200012B
  private sealed class <>c
  {
    // 0x04000184
    <T> <>9;
    // 0x06000493  slot 65535  no body
    private static void .cctor();
    // 0x06000494  slot 65535  no body
    public void .ctor();
    // 0x06000495  slot 65535  no body
    internal int <.cctor>b__4_0();
  }

namespace Cysharp.Threading.Tasks.Internal
{
  // token 0x0200012A
  internal sealed class PooledDelegate`1
  {
    // 0x04000180
    Cysharp.Threading.Tasks.TaskPool<Cysharp.Threading.Tasks.Internal.PooledDelegate<T>> pool;
    // 0x04000181
    Cysharp.Threading.Tasks.Internal.PooledDelegate<T> nextNode;
    // 0x04000182
    System.Action<T> runDelegate;
    // 0x04000183
    System.Action continuation;
    // 0x0600048E  slot 4  no body
    public virtual sealed Cysharp.Threading.Tasks.Internal.PooledDelegate<T> get_NextNode();
    // 0x0600048F  slot 65535  no body
    private static void .cctor();
    // 0x06000490  slot 65535  no body
    private void .ctor();
    // 0x06000491  slot 65535  no body
    public static System.Action<T> Create(System.Action continuation);
    // 0x06000492  slot 65535  no body
    private void Run(T _);
    // 0x17000033
    public T NextNode { get; set; }
  }
}

  // token 0x0200012D
  private sealed interface WellKnownNoReferenceContainsType`1
  {
    // 0x04000185
    bool IsWellKnownType;
    // 0x06000498  slot 65535  no body
    private static void .cctor();
  }

namespace Cysharp.Threading.Tasks.Internal
{
  // token 0x0200012C
  internal sealed interface RuntimeHelpersAbstraction
  {
    // 0x06000496  slot 65535  no body
    public static bool IsWellKnownNoReferenceContainsType();
    // 0x06000497  slot 65535  RVA 0x026DE2B4
    private static bool WellKnownNoReferenceContainsTypeInitialize(System.Type t);
  }
}

namespace Cysharp.Threading.Tasks.Internal
{
  // token 0x0200012E
  internal sealed interface StateTuple
  {
    // 0x06000499  slot 65535  no body
    public static Cysharp.Threading.Tasks.Internal.StateTuple<T1> Create(T1 item1);
    // 0x0600049A  slot 65535  no body
    public static Cysharp.Threading.Tasks.Internal.StateTuple<T1, T2> Create(T1 item1, T2 item2);
    // 0x0600049B  slot 65535  no body
    public static Cysharp.Threading.Tasks.Internal.StateTuple<T1, T2, T3> Create(T1 item1, T2 item2, T3 item3);
  }
}

namespace Cysharp.Threading.Tasks.Internal
{
  // token 0x0200012F
  internal class StateTuple`1
  {
    // 0x04000186
    T1 Item1;
    // 0x0600049C  slot 4  no body
    public virtual sealed void Dispose();
    // 0x0600049D  slot 65535  no body
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Internal
{
  // token 0x02000130
  internal sealed interface StatePool`1
  {
    // 0x04000187
    System.Collections.Concurrent.ConcurrentQueue<Cysharp.Threading.Tasks.Internal.StateTuple<T1>> queue;
    // 0x0600049E  slot 65535  no body
    public static Cysharp.Threading.Tasks.Internal.StateTuple<T1> Create(T1 item1);
    // 0x0600049F  slot 65535  no body
    public static void Return(Cysharp.Threading.Tasks.Internal.StateTuple<T1> tuple);
    // 0x060004A0  slot 65535  no body
    private static void .cctor();
  }
}

namespace Cysharp.Threading.Tasks.Internal
{
  // token 0x02000131
  internal class StateTuple`2
  {
    // 0x04000188
    T1 Item1;
    // 0x04000189
    T2 Item2;
    // 0x060004A1  slot 4  no body
    public virtual sealed void Dispose();
    // 0x060004A2  slot 65535  no body
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Internal
{
  // token 0x02000132
  internal sealed interface StatePool`2
  {
    // 0x0400018A
    System.Collections.Concurrent.ConcurrentQueue<Cysharp.Threading.Tasks.Internal.StateTuple<T1, T2>> queue;
    // 0x060004A3  slot 65535  no body
    public static Cysharp.Threading.Tasks.Internal.StateTuple<T1, T2> Create(T1 item1, T2 item2);
    // 0x060004A4  slot 65535  no body
    public static void Return(Cysharp.Threading.Tasks.Internal.StateTuple<T1, T2> tuple);
    // 0x060004A5  slot 65535  no body
    private static void .cctor();
  }
}

namespace Cysharp.Threading.Tasks.Internal
{
  // token 0x02000133
  internal class StateTuple`3
  {
    // 0x0400018B
    T1 Item1;
    // 0x0400018C
    T2 Item2;
    // 0x0400018D
    T3 Item3;
    // 0x060004A6  slot 4  no body
    public virtual sealed void Dispose();
    // 0x060004A7  slot 65535  no body
    public void .ctor();
  }
}

namespace Cysharp.Threading.Tasks.Internal
{
  // token 0x02000134
  internal sealed interface StatePool`3
  {
    // 0x0400018E
    System.Collections.Concurrent.ConcurrentQueue<Cysharp.Threading.Tasks.Internal.StateTuple<T1, T2, T3>> queue;
    // 0x060004A8  slot 65535  no body
    public static Cysharp.Threading.Tasks.Internal.StateTuple<T1, T2, T3> Create(T1 item1, T2 item2, T3 item3);
    // 0x060004A9  slot 65535  no body
    public static void Return(Cysharp.Threading.Tasks.Internal.StateTuple<T1, T2, T3> tuple);
    // 0x060004AA  slot 65535  no body
    private static void .cctor();
  }
}

namespace Cysharp.Threading.Tasks.Internal
{
  // token 0x02000135
  internal sealed interface UnityWebRequestResultExtensions
  {
    // 0x060004AB  slot 65535  RVA 0x026E2764
    public static bool IsError(UnityEngine.Networking.UnityWebRequest unityWebRequest);
  }
}

namespace Cysharp.Threading.Tasks.Internal
{
  // token 0x02000136
  internal sealed struct ValueStopwatch
  {
    // 0x0400018F
    double TimestampToTicks;
    // 0x04000190
    long startTimestamp;
    // 0x060004AC  slot 65535  RVA 0x026E27A4
    public static Cysharp.Threading.Tasks.Internal.ValueStopwatch StartNew();
    // 0x060004AD  slot 65535  RVA 0x026E2800
    private void .ctor(long startTimestamp);
    // 0x060004AE  slot 65535  RVA 0x026E2808
    public bool get_IsInvalid();
    // 0x060004AF  slot 65535  RVA 0x026E2818
    public long get_ElapsedTicks();
    // 0x060004B0  slot 65535  RVA 0x026E293C
    private static void .cctor();
    // 0x17000034
    public T IsInvalid { get; set; }
    // 0x17000035
    public T ElapsedTicks { get; set; }
  }
}

namespace Cysharp.Threading.Tasks.CompilerServices
{
  // token 0x02000137
  public sealed struct AsyncUniTaskMethodBuilder
  {
    // 0x04000191
    Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise runnerPromise;
    // 0x04000192
    System.Exception ex;
    // 0x060004B1  slot 65535  RVA 0x026D8270
    public static Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder Create();
    // 0x060004B2  slot 65535  RVA 0x026D827C
    public Cysharp.Threading.Tasks.UniTask get_Task();
    // 0x060004B3  slot 65535  RVA 0x026D8488
    public void SetException(System.Exception exception);
    // 0x060004B4  slot 65535  RVA 0x026D8558
    public void SetResult();
    // 0x060004B5  slot 65535  no body
    public void AwaitOnCompleted(TAwaiter awaiter, TStateMachine stateMachine);
    // 0x060004B6  slot 65535  no body
    public void AwaitUnsafeOnCompleted(TAwaiter awaiter, TStateMachine stateMachine);
    // 0x060004B7  slot 65535  no body
    public void Start(TStateMachine stateMachine);
    // 0x060004B8  slot 65535  RVA 0x026D8610
    public void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
    // 0x17000036
    public T Task { get; set; }
  }
}

namespace Cysharp.Threading.Tasks.CompilerServices
{
  // token 0x02000138
  public sealed struct AsyncUniTaskMethodBuilder`1
  {
    // 0x04000193
    Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<T> runnerPromise;
    // 0x04000194
    System.Exception ex;
    // 0x04000195
    T result;
    // 0x060004B9  slot 65535  no body
    public static Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<T> Create();
    // 0x060004BA  slot 65535  no body
    public Cysharp.Threading.Tasks.UniTask<T> get_Task();
    // 0x060004BB  slot 65535  no body
    public void SetException(System.Exception exception);
    // 0x060004BC  slot 65535  no body
    public void SetResult(T result);
    // 0x060004BD  slot 65535  no body
    public void AwaitOnCompleted(TAwaiter awaiter, TStateMachine stateMachine);
    // 0x060004BE  slot 65535  no body
    public void AwaitUnsafeOnCompleted(TAwaiter awaiter, TStateMachine stateMachine);
    // 0x060004BF  slot 65535  no body
    public void Start(TStateMachine stateMachine);
    // 0x060004C0  slot 65535  no body
    public void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
    // 0x17000037
    public T Task { get; set; }
  }
}

namespace Cysharp.Threading.Tasks.CompilerServices
{
  // token 0x02000139
  public sealed struct AsyncUniTaskVoidMethodBuilder
  {
    // 0x04000196
    Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunner runner;
    // 0x060004C1  slot 65535  RVA 0x026D8614
    public static Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder Create();
    // 0x060004C2  slot 65535  RVA 0x026D861C
    public Cysharp.Threading.Tasks.UniTaskVoid get_Task();
    // 0x060004C3  slot 65535  RVA 0x026D8624
    public void SetException(System.Exception exception);
    // 0x060004C4  slot 65535  RVA 0x026D8C80
    public void SetResult();
    // 0x060004C5  slot 65535  no body
    public void AwaitOnCompleted(TAwaiter awaiter, TStateMachine stateMachine);
    // 0x060004C6  slot 65535  no body
    public void AwaitUnsafeOnCompleted(TAwaiter awaiter, TStateMachine stateMachine);
    // 0x060004C7  slot 65535  no body
    public void Start(TStateMachine stateMachine);
    // 0x060004C8  slot 65535  RVA 0x026D8D74
    public void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
    // 0x17000038
    public T Task { get; set; }
  }
}

namespace Cysharp.Threading.Tasks.CompilerServices
{
  // token 0x0200013A
  internal interface IStateMachineRunner
  {
    // 0x060004C9  slot 0  no body
    public virtual System.Action get_MoveNext();
    // 0x060004CA  slot 1  no body
    public virtual System.Action get_ReturnAction();
    // 0x17000039
    public T MoveNext { get; set; }
    // 0x1700003A
    public T ReturnAction { get; set; }
  }
}

namespace Cysharp.Threading.Tasks.CompilerServices
{
  // token 0x0200013B
  internal interface IStateMachineRunnerPromise
  {
    // 0x060004CB  slot 0  no body
    public virtual System.Action get_MoveNext();
    // 0x060004CC  slot 1  no body
    public virtual Cysharp.Threading.Tasks.UniTask get_Task();
    // 0x060004CD  slot 2  no body
    public virtual void SetResult();
    // 0x060004CE  slot 3  no body
    public virtual void SetException(System.Exception exception);
    // 0x1700003B
    public T MoveNext { get; set; }
    // 0x1700003C
    public T Task { get; set; }
  }
}

namespace Cysharp.Threading.Tasks.CompilerServices
{
  // token 0x0200013C
  internal interface IStateMachineRunnerPromise`1
  {
    // 0x060004CF  slot 0  no body
    public virtual System.Action get_MoveNext();
    // 0x060004D0  slot 1  no body
    public virtual Cysharp.Threading.Tasks.UniTask<T> get_Task();
    // 0x060004D1  slot 2  no body
    public virtual void SetResult(T result);
    // 0x060004D2  slot 3  no body
    public virtual void SetException(System.Exception exception);
    // 0x1700003D
    public T MoveNext { get; set; }
    // 0x1700003E
    public T Task { get; set; }
  }
}

  // token 0x0200013E
  private sealed class <>c
  {
    // 0x0400019C
    <TStateMachine> <>9;
    // 0x060004DF  slot 65535  no body
    private static void .cctor();
    // 0x060004E0  slot 65535  no body
    public void .ctor();
    // 0x060004E1  slot 65535  no body
    internal int <.cctor>b__10_0();
  }

namespace Cysharp.Threading.Tasks.CompilerServices
{
  // token 0x0200013D
  internal sealed class AsyncUniTaskVoid`1
  {
    // 0x04000197
    Cysharp.Threading.Tasks.TaskPool<Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoid<TStateMachine>> pool;
    // 0x04000198
    System.Action <ReturnAction>k__BackingField;
    // 0x04000199
    TStateMachine stateMachine;
    // 0x0400019A
    System.Action <MoveNext>k__BackingField;
    // 0x0400019B
    Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoid<TStateMachine> nextNode;
    // 0x060004D3  slot 5  no body
    public virtual sealed System.Action get_ReturnAction();
    // 0x060004D4  slot 4  no body
    public virtual sealed System.Action get_MoveNext();
    // 0x060004D5  slot 65535  no body
    public void .ctor();
    // 0x060004D6  slot 65535  no body
    public static void SetStateMachine(TStateMachine stateMachine, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunner runnerFieldRef);
    // 0x060004D7  slot 65535  no body
    private static void .cctor();
    // 0x060004D8  slot 6  no body
    public virtual sealed Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoid<TStateMachine> get_NextNode();
    // 0x060004D9  slot 11  no body
    public virtual sealed void Return();
    // 0x060004DA  slot 65535  no body
    private void Run();
    // 0x060004DB  slot 7  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTaskStatus Cysharp.Threading.Tasks.IUniTaskSource.GetStatus(short token);
    // 0x060004DC  slot 10  no body
    private virtual sealed Cysharp.Threading.Tasks.UniTaskStatus Cysharp.Threading.Tasks.IUniTaskSource.UnsafeGetStatus();
    // 0x060004DD  slot 8  no body
    private virtual sealed void Cysharp.Threading.Tasks.IUniTaskSource.OnCompleted(System.Action<object> continuation, object state, short token);
    // 0x060004DE  slot 9  no body
    private virtual sealed void Cysharp.Threading.Tasks.IUniTaskSource.GetResult(short token);
    // 0x1700003F
    public T ReturnAction { get; set; }
    // 0x17000040
    public T MoveNext { get; set; }
    // 0x17000041
    public T NextNode { get; set; }
  }
}

  // token 0x02000140
  private sealed class <>c
  {
    // 0x040001A3
    <TStateMachine> <>9;
    // 0x060004F0  slot 65535  no body
    private static void .cctor();
    // 0x060004F1  slot 65535  no body
    public void .ctor();
    // 0x060004F2  slot 65535  no body
    internal int <.cctor>b__12_0();
  }

namespace Cysharp.Threading.Tasks.CompilerServices
{
  // token 0x0200013F
  internal sealed class AsyncUniTask`1
  {
    // 0x0400019D
    Cysharp.Threading.Tasks.TaskPool<Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<TStateMachine>> pool;
    // 0x0400019E
    System.Action returnDelegate;
    // 0x0400019F
    System.Action <MoveNext>k__BackingField;
    // 0x040001A0
    TStateMachine stateMachine;
    // 0x040001A1
    Cysharp.Threading.Tasks.UniTaskCompletionSourceCore<Cysharp.Threading.Tasks.AsyncUnit> core;
    // 0x040001A2
    Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<TStateMachine> nextNode;
    // 0x060004E2  slot 4  no body
    public virtual sealed System.Action get_MoveNext();
    // 0x060004E3  slot 65535  no body
    private void .ctor();
    // 0x060004E4  slot 65535  no body
    public static void SetStateMachine(TStateMachine stateMachine, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise runnerPromiseFieldRef);
    // 0x060004E5  slot 12  no body
    public virtual sealed Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<TStateMachine> get_NextNode();
    // 0x060004E6  slot 65535  no body
    private static void .cctor();
    // 0x060004E7  slot 65535  no body
    private void Return();
    // 0x060004E8  slot 65535  no body
    private void Run();
    // 0x060004E9  slot 5  no body
    public virtual sealed Cysharp.Threading.Tasks.UniTask get_Task();
    // 0x060004EA  slot 6  no body
    public virtual sealed void SetResult();
    // 0x060004EB  slot 7  no body
    public virtual sealed void SetException(System.Exception exception);
    // 0x060004EC  slot 10  no body
    public virtual sealed void GetResult(short token);
    // 0x060004ED  slot 8  no body
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus GetStatus(short token);
    // 0x060004EE  slot 11  no body
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus UnsafeGetStatus();
    // 0x060004EF  slot 9  no body
    public virtual sealed void OnCompleted(System.Action<object> continuation, object state, short token);
    // 0x17000042
    public T MoveNext { get; set; }
    // 0x17000043
    public T NextNode { get; set; }
    // 0x17000044
    public T Task { get; set; }
  }
}

  // token 0x02000142
  private sealed class <>c
  {
    // 0x040001AA
    <TStateMachine, T> <>9;
    // 0x06000502  slot 65535  no body
    private static void .cctor();
    // 0x06000503  slot 65535  no body
    public void .ctor();
    // 0x06000504  slot 65535  no body
    internal int <.cctor>b__12_0();
  }

namespace Cysharp.Threading.Tasks.CompilerServices
{
  // token 0x02000141
  internal sealed class AsyncUniTask`2
  {
    // 0x040001A4
    Cysharp.Threading.Tasks.TaskPool<Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<TStateMachine, T>> pool;
    // 0x040001A5
    System.Action returnDelegate;
    // 0x040001A6
    System.Action <MoveNext>k__BackingField;
    // 0x040001A7
    TStateMachine stateMachine;
    // 0x040001A8
    Cysharp.Threading.Tasks.UniTaskCompletionSourceCore<T> core;
    // 0x040001A9
    Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<TStateMachine, T> nextNode;
    // 0x060004F3  slot 4  no body
    public virtual sealed System.Action get_MoveNext();
    // 0x060004F4  slot 65535  no body
    private void .ctor();
    // 0x060004F5  slot 65535  no body
    public static void SetStateMachine(TStateMachine stateMachine, Cysharp.Threading.Tasks.CompilerServices.IStateMachineRunnerPromise<T> runnerPromiseFieldRef);
    // 0x060004F6  slot 13  no body
    public virtual sealed Cysharp.Threading.Tasks.CompilerServices.AsyncUniTask<TStateMachine, T> get_NextNode();
    // 0x060004F7  slot 65535  no body
    private static void .cctor();
    // 0x060004F8  slot 65535  no body
    private void Return();
    // 0x060004F9  slot 65535  no body
    private void Run();
    // 0x060004FA  slot 5  no body
    public virtual sealed Cysharp.Threading.Tasks.UniTask<T> get_Task();
    // 0x060004FB  slot 6  no body
    public virtual sealed void SetResult(T result);
    // 0x060004FC  slot 7  no body
    public virtual sealed void SetException(System.Exception exception);
    // 0x060004FD  slot 8  no body
    public virtual sealed T GetResult(short token);
    // 0x060004FE  slot 11  no body
    private virtual sealed void Cysharp.Threading.Tasks.IUniTaskSource.GetResult(short token);
    // 0x060004FF  slot 9  no body
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus GetStatus(short token);
    // 0x06000500  slot 12  no body
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus UnsafeGetStatus();
    // 0x06000501  slot 10  no body
    public virtual sealed void OnCompleted(System.Action<object> continuation, object state, short token);
    // 0x17000045
    public T MoveNext { get; set; }
    // 0x17000046
    public T NextNode { get; set; }
    // 0x17000047
    public T Task { get; set; }
  }
}