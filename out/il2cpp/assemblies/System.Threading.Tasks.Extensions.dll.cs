// System.Threading.Tasks.Extensions.dll (13 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace Microsoft.CodeAnalysis
{
  // token 0x02000002
  internal sealed class EmbeddedAttribute : System.Attribute
  {
    // 0x06000001  slot 65535  RVA 0x04F3B6C0
    public void .ctor();
  }
}

namespace System.Runtime.CompilerServices
{
  // token 0x02000003
  internal sealed class IsReadOnlyAttribute : System.Attribute
  {
    // 0x06000002  slot 65535  RVA 0x04F3B6C8
    public void .ctor();
  }
}

namespace System
{
  // token 0x02000004
  internal sealed interface ThrowHelper
  {
    // 0x06000003  slot 65535  RVA 0x04F3B6D0
    internal static void ThrowArgumentNullException(System.ExceptionArgument argument);
    // 0x06000004  slot 65535  RVA 0x04F3B76C
    internal static void ThrowArgumentOutOfRangeException(System.ExceptionArgument argument);
    // 0x06000005  slot 65535  RVA 0x04F3B6FC
    private static System.ArgumentNullException GetArgumentNullException(System.ExceptionArgument argument);
    // 0x06000006  slot 65535  RVA 0x04F3B798
    private static System.ArgumentOutOfRangeException GetArgumentOutOfRangeException(System.ExceptionArgument argument);
    // 0x06000007  slot 65535  RVA 0x04F3B808
    private static string GetArgumentName(System.ExceptionArgument argument);
  }
}

namespace System
{
  // token 0x02000005
  internal sealed enum ExceptionArgument
  {
    // 0x04000001
    int value__;
    // 0x04000002
    System.ExceptionArgument task;
    // 0x04000003
    System.ExceptionArgument source;
    // 0x04000004
    System.ExceptionArgument state;
  }
}

  // token 0x02000008
  private sealed class <>c
  {
    // 0x0400000D
    <>c <>9;
    // 0x06000012  slot 65535  RVA 0x04F3C0B8
    private static void .cctor();
    // 0x06000013  slot 65535  RVA 0x04F3C118
    public void .ctor();
    // 0x06000014  slot 65535  RVA 0x04F3C120
    internal void <.cctor>b__4_0(object state);
  }

  // token 0x02000007
  private sealed class ValueTaskSourceAsTask : System.Threading.Tasks.TaskCompletionSource<bool>
  {
    // 0x0400000A
    System.Action<object> s_completionAction;
    // 0x0400000B
    System.Threading.Tasks.Sources.IValueTaskSource _source;
    // 0x0400000C
    short _token;
    // 0x06000010  slot 65535  RVA 0x04F3BDFC
    public void .ctor(System.Threading.Tasks.Sources.IValueTaskSource source, short token);
    // 0x06000011  slot 65535  RVA 0x04F3BFDC
    private static void .cctor();
  }

namespace System.Threading.Tasks
{
  // token 0x02000006
  public sealed struct ValueTask
  {
    // 0x04000005
    System.Threading.Tasks.Task s_canceledTask;
    // 0x04000006
    System.Threading.Tasks.Task <CompletedTask>k__BackingField;
    // 0x04000007
    object _obj;
    // 0x04000008
    short _token;
    // 0x04000009
    bool _continueOnCapturedContext;
    // 0x06000008  slot 65535  RVA 0x04F3B888
    internal static System.Threading.Tasks.Task get_CompletedTask();
    // 0x06000009  slot 65535  RVA 0x04F3B8EC
    public void .ctor(System.Threading.Tasks.Task task);
    // 0x0600000A  slot 2  RVA 0x04F3B914
    public virtual int GetHashCode();
    // 0x0600000B  slot 0  RVA 0x04F3B92C
    public virtual bool Equals(object obj);
    // 0x0600000C  slot 4  RVA 0x04F3B9C0
    public virtual sealed bool Equals(System.Threading.Tasks.ValueTask other);
    // 0x0600000D  slot 65535  RVA 0x04F3B9E4
    public System.Threading.Tasks.Task AsTask();
    // 0x0600000E  slot 65535  RVA 0x04F3BAEC
    private System.Threading.Tasks.Task GetTaskForValueTaskSource(System.Threading.Tasks.Sources.IValueTaskSource t);
    // 0x0600000F  slot 65535  RVA 0x04F3BF28
    private static void .cctor();
    // 0x17000001
    public T CompletedTask { get; set; }
  }
}

namespace System.Threading.Tasks.Sources
{
  // token 0x02000009
  public sealed enum ValueTaskSourceOnCompletedFlags
  {
    // 0x0400000E
    int value__;
    // 0x0400000F
    System.Threading.Tasks.Sources.ValueTaskSourceOnCompletedFlags None;
    // 0x04000010
    System.Threading.Tasks.Sources.ValueTaskSourceOnCompletedFlags UseSchedulingContext;
    // 0x04000011
    System.Threading.Tasks.Sources.ValueTaskSourceOnCompletedFlags FlowExecutionContext;
  }
}

namespace System.Threading.Tasks.Sources
{
  // token 0x0200000A
  public sealed enum ValueTaskSourceStatus
  {
    // 0x04000012
    int value__;
    // 0x04000013
    System.Threading.Tasks.Sources.ValueTaskSourceStatus Pending;
    // 0x04000014
    System.Threading.Tasks.Sources.ValueTaskSourceStatus Succeeded;
    // 0x04000015
    System.Threading.Tasks.Sources.ValueTaskSourceStatus Faulted;
    // 0x04000016
    System.Threading.Tasks.Sources.ValueTaskSourceStatus Canceled;
  }
}

namespace System.Threading.Tasks.Sources
{
  // token 0x0200000B
  public interface IValueTaskSource
  {
    // 0x06000015  slot 0  no body
    public virtual System.Threading.Tasks.Sources.ValueTaskSourceStatus GetStatus(short token);
    // 0x06000016  slot 1  no body
    public virtual void OnCompleted(System.Action<object> continuation, object state, short token, System.Threading.Tasks.Sources.ValueTaskSourceOnCompletedFlags flags);
    // 0x06000017  slot 2  no body
    public virtual void GetResult(short token);
  }
}

namespace System.Runtime.CompilerServices
{
  // token 0x0200000C
  public sealed class AsyncMethodBuilderAttribute : System.Attribute
  {
    // 0x04000017
    System.Type <BuilderType>k__BackingField;
    // 0x06000018  slot 65535  RVA 0x04F3B61C
    public void .ctor(System.Type builderType);
  }
}

namespace System.Runtime.CompilerServices
{
  // token 0x0200000D
  public sealed struct AsyncValueTaskMethodBuilder
  {
    // 0x04000018
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder _methodBuilder;
    // 0x04000019
    bool _haveResult;
    // 0x0400001A
    bool _useBuilder;
    // 0x06000019  slot 65535  RVA 0x04F3B648
    public static System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder Create();
    // 0x0600001A  slot 65535  no body
    public void Start(TStateMachine stateMachine);
    // 0x0600001B  slot 65535  RVA 0x04F3B654
    public void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
    // 0x0600001C  slot 65535  RVA 0x04F3B65C
    public void SetResult();
    // 0x0600001D  slot 65535  RVA 0x04F3B678
    public void SetException(System.Exception exception);
    // 0x0600001E  slot 65535  RVA 0x04F3B680
    public System.Threading.Tasks.ValueTask get_Task();
    // 0x0600001F  slot 65535  no body
    public void AwaitUnsafeOnCompleted(TAwaiter awaiter, TStateMachine stateMachine);
    // 0x17000002
    public T Task { get; set; }
  }
}