// UniTask.DOTween.dll (6 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace Cysharp.Threading.Tasks
{
  // token 0x02000002
  public sealed enum TweenCancelBehaviour
  {
    // 0x04000001
    int value__;
    // 0x04000002
    Cysharp.Threading.Tasks.TweenCancelBehaviour Kill;
    // 0x04000003
    Cysharp.Threading.Tasks.TweenCancelBehaviour KillWithCompleteCallback;
    // 0x04000004
    Cysharp.Threading.Tasks.TweenCancelBehaviour Complete;
    // 0x04000005
    Cysharp.Threading.Tasks.TweenCancelBehaviour CompleteWithSequenceCallback;
    // 0x04000006
    Cysharp.Threading.Tasks.TweenCancelBehaviour CancelAwait;
    // 0x04000007
    Cysharp.Threading.Tasks.TweenCancelBehaviour KillAndCancelAwait;
    // 0x04000008
    Cysharp.Threading.Tasks.TweenCancelBehaviour KillWithCompleteCallbackAndCancelAwait;
    // 0x04000009
    Cysharp.Threading.Tasks.TweenCancelBehaviour CompleteAndCancelAwait;
    // 0x0400000A
    Cysharp.Threading.Tasks.TweenCancelBehaviour CompleteWithSequenceCallbackAndCancelAwait;
  }
}

  // token 0x02000004
  private sealed enum CallbackType
  {
    // 0x0400000B
    int value__;
    // 0x0400000C
    CallbackType Kill;
    // 0x0400000D
    CallbackType Complete;
    // 0x0400000E
    CallbackType Pause;
    // 0x0400000F
    CallbackType Play;
    // 0x04000010
    CallbackType Rewind;
    // 0x04000011
    CallbackType StepComplete;
  }

  // token 0x02000006
  private sealed class <>c
  {
    // 0x0400001E
    <>c <>9;
    // 0x0600000F  slot 65535  RVA 0x04F336E4
    private static void .cctor();
    // 0x06000010  slot 65535  RVA 0x04F33744
    public void .ctor();
    // 0x06000011  slot 65535  RVA 0x04F3374C
    internal int <.cctor>b__4_0();
  }

  // token 0x02000005
  private sealed class TweenConfiguredSource
  {
    // 0x04000012
    Cysharp.Threading.Tasks.TaskPool<TweenConfiguredSource> pool;
    // 0x04000013
    TweenConfiguredSource nextNode;
    // 0x04000014
    DG.Tweening.TweenCallback onCompleteCallbackDelegate;
    // 0x04000015
    DG.Tweening.TweenCallback onUpdateDelegate;
    // 0x04000016
    DG.Tweening.Tween tween;
    // 0x04000017
    Cysharp.Threading.Tasks.TweenCancelBehaviour cancelBehaviour;
    // 0x04000018
    System.Threading.CancellationToken cancellationToken;
    // 0x04000019
    CallbackType callbackType;
    // 0x0400001A
    bool canceled;
    // 0x0400001B
    DG.Tweening.TweenCallback originalUpdateAction;
    // 0x0400001C
    DG.Tweening.TweenCallback originalCompleteAction;
    // 0x0400001D
    Cysharp.Threading.Tasks.UniTaskCompletionSourceCore<Cysharp.Threading.Tasks.AsyncUnit> core;
    // 0x06000003  slot 8  RVA 0x04F32E7C
    public virtual sealed TweenConfiguredSource get_NextNode();
    // 0x06000004  slot 65535  RVA 0x04F32E84
    private static void .cctor();
    // 0x06000005  slot 65535  RVA 0x04F32FD8
    private void .ctor();
    // 0x06000006  slot 65535  RVA 0x04F32ACC
    public static Cysharp.Threading.Tasks.IUniTaskSource Create(DG.Tweening.Tween tween, Cysharp.Threading.Tasks.TweenCancelBehaviour cancelBehaviour, System.Threading.CancellationToken cancellationToken, CallbackType callbackType, short token);
    // 0x06000007  slot 65535  RVA 0x04F330EC
    private void OnCompleteCallbackDelegate();
    // 0x06000008  slot 65535  RVA 0x04F331C4
    private void OnUpdate();
    // 0x06000009  slot 65535  RVA 0x04F33098
    private static void DoCancelBeforeCreate(DG.Tweening.Tween tween, Cysharp.Threading.Tasks.TweenCancelBehaviour tweenCancelBehaviour);
    // 0x0600000A  slot 6  RVA 0x04F3337C
    public virtual sealed void GetResult(short token);
    // 0x0600000B  slot 4  RVA 0x04F33574
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus GetStatus(short token);
    // 0x0600000C  slot 7  RVA 0x04F335D0
    public virtual sealed Cysharp.Threading.Tasks.UniTaskStatus UnsafeGetStatus();
    // 0x0600000D  slot 5  RVA 0x04F33670
    public virtual sealed void OnCompleted(System.Action<object> continuation, object state, short token);
    // 0x0600000E  slot 65535  RVA 0x04F33420
    private bool TryReturn();
    // 0x17000001
    public T NextNode { get; set; }
  }

namespace Cysharp.Threading.Tasks
{
  // token 0x02000003
  public sealed interface DOTweenAsyncExtensions
  {
    // 0x06000001  slot 65535  RVA 0x04F329C8
    public static Cysharp.Threading.Tasks.UniTask WithCancellation(DG.Tweening.Tween tween, System.Threading.CancellationToken cancellationToken);
    // 0x06000002  slot 65535  RVA 0x04F32D6C
    public static Cysharp.Threading.Tasks.UniTask ToUniTask(DG.Tweening.Tween tween, Cysharp.Threading.Tasks.TweenCancelBehaviour tweenCancelBehaviour, System.Threading.CancellationToken cancellationToken);
  }
}