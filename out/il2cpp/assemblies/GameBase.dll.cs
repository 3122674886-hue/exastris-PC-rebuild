// GameBase.dll (124 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace Microsoft.CodeAnalysis
{
  // token 0x02000002
  internal sealed class EmbeddedAttribute : System.Attribute
  {
    // 0x06000001  slot 65535  RVA 0x04B3F31C
    public void .ctor();
  }
}

namespace System.Runtime.CompilerServices
{
  // token 0x02000003
  internal sealed class IsReadOnlyAttribute : System.Attribute
  {
    // 0x06000002  slot 65535  RVA 0x04B41278
    public void .ctor();
  }
}

namespace System.Runtime.CompilerServices
{
  // token 0x02000004
  internal sealed class IsUnmanagedAttribute : System.Attribute
  {
    // 0x06000003  slot 65535  RVA 0x04B41280
    public void .ctor();
  }
}

namespace System.Runtime.CompilerServices
{
  // token 0x02000005
  internal sealed class NullableAttribute : System.Attribute
  {
    // 0x04000001
    byte[] NullableFlags;
    // 0x06000004  slot 65535  RVA 0x04B46064
    public void .ctor(byte arg);
    // 0x06000005  slot 65535  RVA 0x04B460F0
    public void .ctor(byte[] arg);
  }
}

  // token 0x02000006
  public interface IMessage
  {
  }

  // token 0x02000007
  public interface IMessageIgnoreDebugLog
  {
  }

  // token 0x02000008
  public interface IAsyncMessage
  {
  }

  // token 0x02000009
  public sealed class MessageDelegate`1 : System.MulticastDelegate
  {
    // 0x06000006  slot 65535  no body
    public void .ctor(object object, System.IntPtr method);
    // 0x06000007  slot 13  no body
    public virtual void Invoke(T msg);
    // 0x06000008  slot 14  no body
    public virtual System.IAsyncResult BeginInvoke(T msg, System.AsyncCallback callback, object object);
    // 0x06000009  slot 15  no body
    public virtual void EndInvoke(T msg, System.IAsyncResult result);
  }

  // token 0x0200000A
  public sealed class MessageDelegate : System.MulticastDelegate
  {
    // 0x0600000A  slot 65535  RVA 0x04B44830
    public void .ctor(object object, System.IntPtr method);
    // 0x0600000B  slot 13  RVA 0x04B44890
    public virtual void Invoke();
    // 0x0600000C  slot 14  RVA 0x04B44A9C
    public virtual System.IAsyncResult BeginInvoke(System.AsyncCallback callback, object object);
    // 0x0600000D  slot 15  RVA 0x04B44AC8
    public virtual void EndInvoke(System.IAsyncResult result);
  }

  // token 0x0200000B
  public sealed class MessageDelegateAsync`1 : System.MulticastDelegate
  {
    // 0x0600000E  slot 65535  no body
    public void .ctor(object object, System.IntPtr method);
    // 0x0600000F  slot 13  no body
    public virtual Cysharp.Threading.Tasks.UniTask Invoke(T message);
    // 0x06000010  slot 14  no body
    public virtual System.IAsyncResult BeginInvoke(T message, System.AsyncCallback callback, object object);
    // 0x06000011  slot 15  no body
    public virtual Cysharp.Threading.Tasks.UniTask EndInvoke(T message, System.IAsyncResult result);
  }

  // token 0x0200000D
  private sealed class <>c__DisplayClass4_0
  {
    // 0x04000004
    System.Delegate callback;
    // 0x0600001E  slot 65535  RVA 0x04B445D4
    public void .ctor();
    // 0x0600001F  slot 65535  RVA 0x04B4A5A8
    internal bool <RemoveListener>b__0(System.Delegate cb);
  }

  // token 0x0200000E
  private sealed struct <SendAsync>d__9`1
  {
    // 0x04000005
    int <>1__state;
    // 0x04000006
    Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder <>t__builder;
    // 0x04000007
    MessageCenter <>4__this;
    // 0x04000008
    T message;
    // 0x04000009
    System.Collections.Generic.List<Cysharp.Threading.Tasks.UniTask> <tempList>5__2;
    // 0x0400000A
    Awaiter <>u__1;
    // 0x06000020  slot 4  no body
    private virtual sealed void MoveNext();
    // 0x06000021  slot 5  no body
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x0200000C
  public class MessageCenter
  {
    // 0x04000002
    System.Collections.Generic.Dictionary<System.Type, Everlasting.Base.ReentrantLinkedList<System.Delegate>> typeHandlers;
    // 0x04000003
    System.Collections.Generic.Dictionary<System.Type, Everlasting.Base.ReentrantLinkedList<System.Delegate>> m_messagesAsync;
    // 0x06000012  slot 65535  no body
    public void AddListener(MessageDelegate<T> callback);
    // 0x06000013  slot 65535  RVA 0x04B4444C
    private void AddListener(System.Type type, System.Delegate callback);
    // 0x06000014  slot 65535  no body
    public void RemoveListener(MessageDelegate<T> callback);
    // 0x06000015  slot 65535  RVA 0x04B4419C
    public void RemoveListener(System.Type type, System.Delegate callback);
    // 0x06000016  slot 65535  no body
    public void SendMessage(T e);
    // 0x06000017  slot 65535  no body
    public void SendLocalAndGlobal(T e);
    // 0x06000018  slot 65535  no body
    private void InvokeMessageHandles(Everlasting.Base.ReentrantLinkedList<System.Delegate> messageHandlers, T e);
    // 0x06000019  slot 65535  no body
    public Cysharp.Threading.Tasks.UniTask SendAsync(T message);
    // 0x0600001A  slot 65535  no body
    public void AddListenerAsync(MessageDelegateAsync<T> action);
    // 0x0600001B  slot 65535  no body
    public void RemoveListenerAsync(MessageDelegateAsync<T> action);
    // 0x0600001C  slot 4  RVA 0x04B445DC
    public virtual sealed void Dispose();
    // 0x0600001D  slot 65535  RVA 0x04B443B4
    public void .ctor();
  }

  // token 0x0200000F
  public sealed interface Message
  {
    // 0x0400000B
    MessageCenter s_golbalMessageCenter;
    // 0x0400000C
    System.Collections.Generic.Dictionary<System.Type, Everlasting.Base.ReentrantLinkedList<System.Delegate>> typeHandlers;
    // 0x06000022  slot 65535  no body
    public static void AddListener(MessageDelegate<T> callback);
    // 0x06000023  slot 65535  no body
    public static void RemoveListener(MessageDelegate<T> callback);
    // 0x06000024  slot 65535  RVA 0x04B44118
    public static void RemoveListener(System.Type type, System.Delegate callback);
    // 0x06000025  slot 65535  no body
    public static void Send(T message);
    // 0x06000026  slot 65535  no body
    public static void AddListenerAsync(MessageDelegateAsync<T> callback);
    // 0x06000027  slot 65535  no body
    public static void RemoveListenerAsync(MessageDelegateAsync<T> callback);
    // 0x06000028  slot 65535  no body
    public static Cysharp.Threading.Tasks.UniTask SendAsync(T message);
    // 0x06000029  slot 65535  RVA 0x04B442FC
    private static void .cctor();
  }

  // token 0x02000010
  public interface IMessageCollection
  {
    // 0x0600002A  slot 0  no body
    public virtual void RemoveAllMsgListener();
  }

  // token 0x02000012
  private sealed class <>c__DisplayClass2_0`1
  {
    // 0x0400000D
    System.Type type;
    // 0x06000030  slot 65535  no body
    public void .ctor();
    // 0x06000031  slot 65535  no body
    internal bool <RemoveMsgListener>b__0(System.ValueTuple<System.Type, System.Delegate, MessageCenter> pair);
  }

  // token 0x02000011
  public class MessageCollection : System.Collections.Generic.List<System.ValueTuple<System.Type, System.Delegate, MessageCenter>>
  {
    // 0x0600002B  slot 65535  no body
    public MessageCollection AddListener(MessageDelegate<T> action);
    // 0x0600002C  slot 65535  no body
    public MessageCollection AddListenerLocal(MessageCenter msgCenter, MessageDelegate<T> action);
    // 0x0600002D  slot 65535  no body
    public MessageCollection RemoveMsgListener();
    // 0x0600002E  slot 35  RVA 0x04B44630
    public virtual sealed void RemoveAllMsgListener();
    // 0x0600002F  slot 65535  RVA 0x04B447B8
    public void .ctor();
  }

namespace Tools
{
  // token 0x02000013
  public sealed interface ReflectionEx
  {
    // 0x06000032  slot 65535  RVA 0x04B4647C
    public static bool IsStruct(System.Type type);
  }
}

namespace Everlasting.Extend
{
  // token 0x02000014
  public sealed interface LinqEx
  {
    // 0x06000033  slot 65535  no body
    public static System.Collections.Generic.HashSet<T> ToHashSet(System.Collections.Generic.IEnumerable<T> enumerable);
    // 0x06000034  slot 65535  no body
    public static System.Collections.Generic.SortedSet<T> ToSortedSet(System.Collections.Generic.IEnumerable<T> enumerable);
    // 0x06000035  slot 65535  no body
    public static System.Collections.Generic.SortedDictionary<K, V> ToSortedDictionary(System.Collections.Generic.IDictionary<K, V> enumerable);
    // 0x06000036  slot 65535  RVA 0x04B41288
    public static string ToStringChildren(System.Collections.IEnumerable list);
    // 0x06000037  slot 65535  no body
    public static string ToStringChildren(System.Collections.Generic.IEnumerable<T> list);
  }
}

namespace Everlasting.Extend
{
  // token 0x02000015
  public sealed interface StringEx
  {
    // 0x06000038  slot 65535  RVA 0x04B48940
    public static string Format(string format, object[] args);
    // 0x06000039  slot 65535  RVA 0x04B48948
    public static string Format(string format, object arg0);
    // 0x0600003A  slot 65535  RVA 0x04B48950
    public static string Format(string format, object arg0, object arg1);
    // 0x0600003B  slot 65535  RVA 0x04B48958
    public static string Format(string format, object arg0, object arg1, object arg2);
    // 0x0600003C  slot 65535  RVA 0x04B48960
    public static string[] Split(string str, char separator, System.StringSplitOptions options);
    // 0x0600003D  slot 65535  RVA 0x04B489F4
    public static string[] Split(string str, string separator, System.StringSplitOptions options);
    // 0x0600003E  slot 65535  RVA 0x04B48AB0
    public static bool Contains(string str, string value, System.StringComparison comparison);
    // 0x0600003F  slot 65535  RVA 0x04B48AD8
    public static bool StartsWithEx(string str, string value, System.StringComparison comparison);
    // 0x06000040  slot 65535  RVA 0x04B48AF0
    public static bool EndsWithEx(string str, string value, System.StringComparison comparison);
    // 0x06000041  slot 65535  RVA 0x04B48B08
    public static bool IsNullOrEmpty(string str);
    // 0x06000042  slot 65535  RVA 0x04B48B10
    public static string CutStartsWith(string str, string value);
    // 0x06000043  slot 65535  RVA 0x04B48B68
    public static string CutEndsWith(string str, string value);
    // 0x06000044  slot 65535  RVA 0x04B48BCC
    public static string SubPreFirstOf(string str, string value);
    // 0x06000045  slot 65535  RVA 0x04B48C20
    public static string SubTailFirstOf(string str, string value);
    // 0x06000046  slot 65535  RVA 0x04B48CCC
    public static string SubPreLastOf(string str, string value);
    // 0x06000047  slot 65535  RVA 0x04B48D20
    public static string SubTailLastOf(string str, string value);
    // 0x06000048  slot 65535  RVA 0x04B48608
    public static string AddTailFileName(string str, string tail);
  }
}

namespace Everlasting.Base
{
  // token 0x02000016
  public sealed interface ListPool`1
  {
    // 0x0400000E
    System.Collections.Generic.List<System.Collections.Generic.List<T>> freeList;
    // 0x06000049  slot 65535  no body
    public static System.Collections.Generic.List<T> Fetch();
    // 0x0600004A  slot 65535  no body
    public static void Release(System.Collections.Generic.List<T> list);
    // 0x0600004B  slot 65535  no body
    private static void .cctor();
  }
}

namespace Everlasting.Base
{
  // token 0x02000017
  public class MultiDictionary`2
  {
    // 0x0400000F
    System.Collections.Generic.Dictionary<T, System.Collections.Generic.List<K>> dictionary;
    // 0x04000010
    System.Collections.Generic.Queue<System.Collections.Generic.List<K>> queue;
    // 0x0600004C  slot 65535  no body
    public System.Collections.Generic.Dictionary<T, System.Collections.Generic.List<K>> GetDictionary();
    // 0x0600004D  slot 65535  no body
    public void Add(T t, K k);
    // 0x0600004E  slot 65535  no body
    public void AddIfNotContains(T t, K k);
    // 0x0600004F  slot 65535  no body
    public System.Collections.Generic.KeyValuePair<T, System.Collections.Generic.List<K>> First();
    // 0x06000050  slot 65535  no body
    public int get_Count();
    // 0x06000051  slot 65535  no body
    private System.Collections.Generic.List<K> FetchList();
    // 0x06000052  slot 65535  no body
    private void RecycleList(System.Collections.Generic.List<K> list);
    // 0x06000053  slot 65535  no body
    public bool Remove(T t, K k);
    // 0x06000054  slot 65535  no body
    public bool Remove(T t);
    // 0x06000055  slot 65535  no body
    public K[] GetAll(T t);
    // 0x06000056  slot 65535  no body
    public System.Collections.Generic.List<K> get_Item(T t);
    // 0x06000057  slot 65535  no body
    public bool TryGetValue(T t, System.Collections.Generic.List<K> list);
    // 0x06000058  slot 65535  no body
    public K GetOne(T t);
    // 0x06000059  slot 65535  no body
    public bool Contains(T t, K k);
    // 0x0600005A  slot 65535  no body
    public bool ContainsKey(T t);
    // 0x0600005B  slot 65535  no body
    public void Clear();
    // 0x0600005C  slot 65535  no body
    public KeyCollection<T, System.Collections.Generic.List<K>> get_Keys();
    // 0x0600005D  slot 65535  no body
    public void .ctor();
    // 0x17000001
    public T Count { get; set; }
    // 0x17000002
    public T Item { get; set; }
    // 0x17000003
    public ReturnType Keys { get; set; }
  }
}

  // token 0x02000019
  public sealed struct Enumerator
  {
    // 0x04000015
    Everlasting.Base.ReentrantLinkedList<T> list;
    // 0x04000016
    Everlasting.Base.ReentrantLinkedListNode<T> node;
    // 0x04000017
    T current;
    // 0x06000078  slot 65535  no body
    public void .ctor(Everlasting.Base.ReentrantLinkedList<T> list);
    // 0x06000079  slot 6  no body
    public virtual sealed bool MoveNext();
    // 0x0600007A  slot 8  no body
    public virtual sealed void Reset();
    // 0x0600007B  slot 7  no body
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x0600007C  slot 4  no body
    public virtual sealed T get_Current();
    // 0x0600007D  slot 5  no body
    public virtual sealed void Dispose();
    // 0x1700000A
    public T System.Collections.IEnumerator.Current { get; set; }
    // 0x1700000B
    public T Current { get; set; }
  }

namespace Everlasting.Base
{
  // token 0x02000018
  public class ReentrantLinkedList`1
  {
    // 0x04000011
    Everlasting.Base.ReentrantLinkedListNode<T> dummyHeadNode;
    // 0x04000012
    Everlasting.Base.ReentrantLinkedListNode<T> tailNode;
    // 0x04000013
    int count;
    // 0x04000014
    object _syncRoot;
    // 0x0600005E  slot 65535  no body
    public void .ctor();
    // 0x0600005F  slot 65535  no body
    public Everlasting.Base.ReentrantLinkedListNode<T> AddLast(T value);
    // 0x06000060  slot 65535  no body
    public void AddLast(Everlasting.Base.ReentrantLinkedListNode<T> value);
    // 0x06000061  slot 65535  no body
    public Everlasting.Base.ReentrantLinkedListNode<T> AddFirst(T value);
    // 0x06000062  slot 65535  no body
    public void AddFirst(Everlasting.Base.ReentrantLinkedListNode<T> value);
    // 0x06000063  slot 65535  no body
    public Everlasting.Base.ReentrantLinkedListNode<T> Find(T value);
    // 0x06000064  slot 65535  no body
    public Everlasting.Base.ReentrantLinkedListNode<T> Find(System.Predicate<T> predicate);
    // 0x06000065  slot 65535  no body
    public T get_First();
    // 0x06000066  slot 65535  no body
    public T get_Last();
    // 0x06000067  slot 65535  no body
    public Enumerator<T> GetEnumerator();
    // 0x06000068  slot 11  no body
    private virtual sealed System.Collections.Generic.IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator();
    // 0x06000069  slot 12  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x0600006A  slot 6  no body
    public virtual sealed void Add(T item);
    // 0x0600006B  slot 7  no body
    public virtual sealed void Clear();
    // 0x0600006C  slot 8  no body
    public virtual sealed bool Contains(T item);
    // 0x0600006D  slot 9  no body
    public virtual sealed void CopyTo(T[] array, int arrayIndex);
    // 0x0600006E  slot 10  no body
    public virtual sealed bool Remove(T item);
    // 0x0600006F  slot 65535  no body
    public bool Remove(Everlasting.Base.ReentrantLinkedListNode<T> node);
    // 0x06000070  slot 13  no body
    public virtual sealed void CopyTo(System.Array array, int index);
    // 0x06000071  slot 65535  no body
    private void InternalAppendNode(Everlasting.Base.ReentrantLinkedListNode<T> newNode);
    // 0x06000072  slot 65535  no body
    private void InternalInsertNodeBefore(Everlasting.Base.ReentrantLinkedListNode<T> node, Everlasting.Base.ReentrantLinkedListNode<T> newNode);
    // 0x06000073  slot 65535  no body
    internal void InternalRemoveNode(Everlasting.Base.ReentrantLinkedListNode<T> node);
    // 0x06000074  slot 17  no body
    public virtual sealed int get_Count();
    // 0x06000075  slot 16  no body
    public virtual sealed bool get_IsSynchronized();
    // 0x06000076  slot 15  no body
    public virtual sealed object get_SyncRoot();
    // 0x06000077  slot 5  no body
    public virtual sealed bool get_IsReadOnly();
    // 0x17000004
    public T First { get; set; }
    // 0x17000005
    public T Last { get; set; }
    // 0x17000006
    public ReturnType Count { get; set; }
    // 0x17000007
    public ReturnType IsSynchronized { get; set; }
    // 0x17000008
    public ReturnType SyncRoot { get; set; }
    // 0x17000009
    public ReturnType IsReadOnly { get; set; }
  }
}

namespace Everlasting.Base
{
  // token 0x0200001A
  public sealed class ReentrantLinkedListNode`1
  {
    // 0x04000018
    Everlasting.Base.ReentrantLinkedList<T> list;
    // 0x04000019
    Everlasting.Base.ReentrantLinkedListNode<T> next;
    // 0x0400001A
    Everlasting.Base.ReentrantLinkedListNode<T> prev;
    // 0x0400001B
    T item;
    // 0x0600007E  slot 65535  no body
    public void .ctor(T value);
    // 0x0600007F  slot 65535  no body
    internal void .ctor(Everlasting.Base.ReentrantLinkedList<T> list, T value);
    // 0x06000080  slot 65535  no body
    public Everlasting.Base.ReentrantLinkedList<T> get_List();
    // 0x06000081  slot 65535  no body
    public Everlasting.Base.ReentrantLinkedListNode<T> get_Next();
    // 0x06000082  slot 65535  no body
    public Everlasting.Base.ReentrantLinkedListNode<T> get_Previous();
    // 0x06000083  slot 65535  no body
    public T get_Value();
    // 0x06000084  slot 65535  no body
    public void set_Value(T value);
    // 0x06000085  slot 65535  no body
    internal void Invalidate();
    // 0x1700000C
    public T List { get; set; }
    // 0x1700000D
    public T Next { get; set; }
    // 0x1700000E
    public T Previous { get; set; }
    // 0x1700000F
    public T Value { get; set; }
  }
}

namespace Everlasting.Base
{
  // token 0x0200001B
  public sealed struct TempList`1
  {
    // 0x0400001C
    System.Collections.Generic.List<T> List;
    // 0x06000086  slot 65535  no body
    public static Everlasting.Base.TempList<T> Create();
    // 0x06000087  slot 65535  no body
    public void .ctor(bool init);
    // 0x06000088  slot 8  no body
    public virtual sealed void Dispose();
    // 0x06000089  slot 65535  no body
    public Enumerator<T> GetEnumerator();
    // 0x0600008A  slot 6  no body
    private virtual sealed System.Collections.Generic.IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator();
    // 0x0600008B  slot 7  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x0600008C  slot 5  no body
    public virtual sealed int get_Count();
    // 0x0600008D  slot 4  no body
    public virtual sealed T get_Item(int index);
    // 0x17000010
    public T Count { get; set; }
    // 0x17000011
    public T Item { get; set; }
  }
}

namespace GameBase
{
  // token 0x0200001C
  public sealed struct StructEnumerable`1
  {
    // 0x0400001D
    TEnumerator m_enumerator;
    // 0x0600008E  slot 65535  no body
    public void .ctor(TEnumerator enumerator);
    // 0x0600008F  slot 65535  no body
    public TEnumerator GetEnumerator();
  }
}

namespace GameBase
{
  // token 0x0200001D
  public sealed struct AsyncStepWaiter`1
  {
    // 0x0400001E
    T m_step;
    // 0x0400001F
    System.Collections.Generic.List<System.ValueTuple<T, Cysharp.Threading.Tasks.AutoResetUniTaskCompletionSource>> waitTasks;
    // 0x04000020
    System.Threading.CancellationTokenSource m_cancellationTokenSource;
    // 0x06000090  slot 65535  no body
    public T get_Step();
    // 0x06000091  slot 65535  no body
    public void .ctor(T defaultValue);
    // 0x06000092  slot 65535  no body
    public void SetStep(T runStep);
    // 0x06000093  slot 65535  no body
    public Cysharp.Threading.Tasks.UniTask Wait(T step);
    // 0x06000094  slot 65535  no body
    public void Reset();
    // 0x06000095  slot 65535  no body
    public void Cancel();
    // 0x06000096  slot 65535  no body
    private static int ToInt32(T enum);
    // 0x17000012
    public T Step { get; set; }
  }
}

  // token 0x0200001F
  private sealed class TaskNode
  {
    // 0x04000026
    Cysharp.Threading.Tasks.AutoResetUniTaskCompletionSource taskSource;
    // 0x04000027
    TaskNode prev;
    // 0x04000028
    TaskNode next;
    // 0x060000A0  slot 65535  RVA 0x04B4AF10
    internal bool get_IsCompleted();
    // 0x060000A1  slot 65535  RVA 0x04B4955C
    internal void Init();
    // 0x060000A2  slot 65535  RVA 0x04B49510
    internal void ExecuteWorkItem();
    // 0x060000A3  slot 65535  RVA 0x04B49534
    internal void TrySetCanceled();
    // 0x060000A4  slot 65535  RVA 0x04B4AF20
    public void .ctor();
    // 0x17000014
    public T IsCompleted { get; set; }
  }

  // token 0x02000020
  public sealed struct Releaser
  {
    // 0x04000029
    GameBase.UniTaskAsyncSemaphore m_toRelease;
    // 0x060000A5  slot 65535  RVA 0x04B4AEF0
    internal void .ctor(GameBase.UniTaskAsyncSemaphore toRelease);
    // 0x060000A6  slot 4  RVA 0x04B4AEF8
    public virtual sealed void Dispose();
  }

  // token 0x02000021
  private sealed struct <WaitAsync_Internal>d__10
  {
    // 0x0400002A
    int <>1__state;
    // 0x0400002B
    Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder <>t__builder;
    // 0x0400002C
    TaskNode taskNode;
    // 0x0400002D
    System.Threading.CancellationToken cancellationToken;
    // 0x0400002E
    GameBase.UniTaskAsyncSemaphore <>4__this;
    // 0x0400002F
    Awaiter<bool> <>u__1;
    // 0x060000A7  slot 4  RVA 0x04B4AA24
    private virtual sealed void MoveNext();
    // 0x060000A8  slot 5  RVA 0x04B4AEE4
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

namespace GameBase
{
  // token 0x0200001E
  public class UniTaskAsyncSemaphore
  {
    // 0x04000021
    TaskNode m_asyncHead;
    // 0x04000022
    TaskNode m_asyncTail;
    // 0x04000023
    Cysharp.Threading.Tasks.UniTask<bool> s_completedTask;
    // 0x04000024
    int m_currentCount;
    // 0x04000025
    int m_maxCount;
    // 0x06000097  slot 65535  RVA 0x04B491DC
    public int get_CurrentCount();
    // 0x06000098  slot 65535  RVA 0x04B48EAC
    public void .ctor(int initCount);
    // 0x06000099  slot 65535  RVA 0x04B48F98
    public Cysharp.Threading.Tasks.UniTask WaitAsync(System.Threading.CancellationToken cancellationToken);
    // 0x0600009A  slot 65535  RVA 0x04B4929C
    private Cysharp.Threading.Tasks.UniTask WaitAsync_Internal(TaskNode taskNode, System.Threading.CancellationToken cancellationToken);
    // 0x0600009B  slot 65535  RVA 0x04B49124
    public void Release();
    // 0x0600009C  slot 65535  RVA 0x04B49194
    public void CancelAll();
    // 0x0600009D  slot 65535  RVA 0x04B491E4
    private TaskNode CreateAndAddAsyncWaiter();
    // 0x0600009E  slot 65535  RVA 0x04B4940C
    private bool RemoveAsyncWaiter(TaskNode task);
    // 0x0600009F  slot 65535  RVA 0x04B495C4
    private static void .cctor();
    // 0x17000013
    public T CurrentCount { get; set; }
  }
}

  // token 0x02000023
  public sealed struct Releaser
  {
    // 0x04000033
    GameBase.UniTaskAsyncLocker m_toRelease;
    // 0x04000034
    bool m_isSemaphoreCanceled;
    // 0x060000B1  slot 65535  RVA 0x04B490FC
    internal void .ctor(GameBase.UniTaskAsyncLocker toRelease, bool isCanceled);
    // 0x060000B2  slot 4  RVA 0x04B4A9F0
    public virtual sealed void Dispose();
  }

namespace GameBase
{
  // token 0x02000022
  public class UniTaskAsyncLocker
  {
    // 0x04000030
    GameBase.UniTaskAsyncSemaphore m_semaphore;
    // 0x04000031
    bool <IsCanceled>k__BackingField;
    // 0x04000032
    System.Func<bool, Releaser> m_semaphoreReleaseCreator;
    // 0x060000A9  slot 65535  RVA 0x04B48DCC
    public bool get_IsCanceled();
    // 0x060000AA  slot 65535  RVA 0x04B48DD4
    private void set_IsCanceled(bool value);
    // 0x060000AB  slot 65535  RVA 0x04B48DE0
    public void .ctor();
    // 0x060000AC  slot 65535  RVA 0x04B48ED8
    public bool get_IsLocked();
    // 0x060000AD  slot 65535  RVA 0x04B48EFC
    public Cysharp.Threading.Tasks.UniTask<Releaser> LockAsync();
    // 0x060000AE  slot 65535  RVA 0x04B490F4
    private Releaser SemaphoreReleaserCreator(bool isSemaphoreCanceled);
    // 0x060000AF  slot 65535  RVA 0x04B4910C
    public void Release();
    // 0x060000B0  slot 65535  RVA 0x04B49170
    public void Cancel();
    // 0x17000015
    public T IsCanceled { get; set; }
    // 0x17000016
    public T IsLocked { get; set; }
  }
}

namespace GameBase.Utils
{
  // token 0x02000024
  public sealed interface ParseEnumCache`1
  {
    // 0x04000035
    System.Collections.Generic.Dictionary<string, T> s_cache;
    // 0x060000B3  slot 65535  no body
    public static T Parse(string str);
  }
}

namespace GameBase.Utils
{
  // token 0x02000025
  public sealed interface ReflectionUtils
  {
    // 0x04000036
    System.Reflection.BindingFlags ALL_BINDING_FLAGS;
    // 0x060000B4  slot 65535  no body
    public static string GetFieldsLog(T target);
    // 0x060000B5  slot 65535  no body
    public static void GetFieldsLog(T target, System.Text.StringBuilder sb);
    // 0x060000B6  slot 65535  RVA 0x04B46B48
    public static object InvokeMethod(object sourceObj, string methodName, System.Reflection.BindingFlags bindingFlags, object[] _params);
    // 0x060000B7  slot 65535  RVA 0x04B46BA8
    public static object GetField(object sourceObj, string fieldName, System.Reflection.BindingFlags bindingFlags);
    // 0x060000B8  slot 65535  RVA 0x04B46C08
    public static void SetField(object sourceObj, string fieldName, object value, System.Reflection.BindingFlags bindingFlags);
    // 0x060000B9  slot 65535  RVA 0x04B46C70
    public static object GetProperty(object sourceObj, string fieldName, System.Reflection.BindingFlags bindingFlags);
    // 0x060000BA  slot 65535  RVA 0x04B46CC0
    public static void SetProperty(object sourceObj, string fieldName, object value, System.Reflection.BindingFlags bindingFlags);
    // 0x060000BB  slot 65535  RVA 0x04B46D20
    public static void SetProperty(object sourceObj, string fieldName, object value, System.Type returnType, System.Reflection.BindingFlags bindingFlags);
  }
}

namespace GameBase.Utils.Extend
{
  // token 0x02000026
  public sealed interface Matrix4x4Ex
  {
    // 0x060000BC  slot 65535  RVA 0x04B43F1C
    public static UnityEngine.Vector3 GetPosition(UnityEngine.Matrix4x4 self);
    // 0x060000BD  slot 65535  RVA 0x04B43F8C
    public static UnityEngine.Vector3 GetEulerAngle(UnityEngine.Matrix4x4 self);
    // 0x060000BE  slot 65535  RVA 0x04B43FC0
    public static UnityEngine.Vector3 GetForward(UnityEngine.Matrix4x4 self);
    // 0x060000BF  slot 65535  RVA 0x04B44050
    public static UnityEngine.Vector3 GetScale(UnityEngine.Matrix4x4 self);
  }
}

namespace GameBase.Utils.Extend
{
  // token 0x02000027
  public sealed interface QuaternionEx
  {
    // 0x060000C0  slot 65535  RVA 0x04B43FD8
    public static UnityEngine.Vector3 ToForward(UnityEngine.Quaternion quaternion);
  }
}

namespace GameBase.Utils.Extend
{
  // token 0x02000028
  public sealed interface Vector3Ex
  {
    // 0x060000C1  slot 65535  RVA 0x04B4975C
    public static UnityEngine.Vector3 EulerToForward(UnityEngine.Vector3 euler);
    // 0x060000C2  slot 65535  RVA 0x04B497DC
    public static UnityEngine.Quaternion EulerToQuaternion(UnityEngine.Vector3 euler);
    // 0x060000C3  slot 65535  RVA 0x04B497E4
    public static UnityEngine.Vector3 ForwardToEuler(UnityEngine.Vector3 euler);
    // 0x060000C4  slot 65535  RVA 0x04B49818
    public static UnityEngine.Quaternion ForwardToQuaternion(UnityEngine.Vector3 euler);
    // 0x060000C5  slot 65535  RVA 0x04B49820
    public static UnityEngine.Vector3 GetWorldOffset2D(UnityEngine.Vector3 offset, UnityEngine.Vector3 forward);
  }
}

  // token 0x0200002A
  private sealed struct StringSplit
  {
    // 0x0400003B
    string text;
    // 0x0400003C
    int start;
    // 0x0400003D
    int length;
    // 0x060000D2  slot 65535  RVA 0x04B46E3C
    public void .ctor(string text);
    // 0x060000D3  slot 65535  RVA 0x04B48188
    public void .ctor(string text, int start, int length);
    // 0x060000D4  slot 65535  RVA 0x04B47208
    public char get_Item(int index);
    // 0x060000D5  slot 65535  RVA 0x04B47830
    public StringSplit Sub(int startIndex);
    // 0x060000D6  slot 65535  RVA 0x04B47248
    public StringSplit Sub(int startIndex, int textLength);
    // 0x060000D7  slot 65535  RVA 0x04B4A800
    public int IndexOf(char value);
    // 0x060000D8  slot 3  RVA 0x04B4780C
    public virtual string ToString();
    // 0x060000D9  slot 2  RVA 0x04B4A824
    public virtual int GetHashCode();
    // 0x060000DA  slot 65535  RVA 0x04B4A8C8
    private static bool Equals(StringSplit x, StringSplit y);
    // 0x060000DB  slot 4  RVA 0x04B4A950
    public virtual sealed bool Equals(StringSplit other);
    // 0x060000DC  slot 0  RVA 0x04B4A968
    public virtual bool Equals(object obj);
    // 0x17000017
    public T Item { get; set; }
  }

  // token 0x0200002B
  public sealed struct RichTextParam
  {
    // 0x0400003E
    ParamType paramType;
    // 0x0400003F
    object value;
    // 0x060000DD  slot 65535  RVA 0x04B47578
    internal void .ctor(ParamType paramType, object value);
  }

  // token 0x0200002C
  public sealed enum ParamValueType
  {
    // 0x04000040
    int value__;
    // 0x04000041
    ParamValueType None;
    // 0x04000042
    ParamValueType Uint;
    // 0x04000043
    ParamValueType Ulong;
    // 0x04000044
    ParamValueType Vector3;
    // 0x04000045
    ParamValueType String;
    // 0x04000046
    ParamValueType Color;
    // 0x04000047
    ParamValueType Float;
  }

  // token 0x0200002D
  public sealed struct ParamType
  {
    // 0x04000048
    int richTextType;
    // 0x04000049
    ParamValueType valueType;
    // 0x060000DE  slot 65535  RVA 0x04B46E60
    public void .ctor(int richTextType, ParamValueType valueType);
    // 0x060000DF  slot 0  RVA 0x04B4A5BC
    public virtual bool Equals(object obj);
    // 0x060000E0  slot 2  RVA 0x04B4A650
    public virtual int GetHashCode();
  }

  // token 0x0200002E
  public sealed class ParseDelegate : System.MulticastDelegate
  {
    // 0x060000E1  slot 65535  RVA 0x04B4A6A4
    public void .ctor(object object, System.IntPtr method);
    // 0x060000E2  slot 13  RVA 0x04B47580
    public virtual void Invoke(RichTextParam main, System.Collections.Generic.List<RichTextParam> subs, Cysharp.Text.Utf16ValueStringBuilder sb, GameBase.UI.RichTextLink link);
    // 0x060000E3  slot 14  RVA 0x04B4A704
    public virtual System.IAsyncResult BeginInvoke(RichTextParam main, System.Collections.Generic.List<RichTextParam> subs, Cysharp.Text.Utf16ValueStringBuilder sb, GameBase.UI.RichTextLink link, System.AsyncCallback callback, object object);
    // 0x060000E4  slot 15  RVA 0x04B4A7D8
    public virtual void EndInvoke(RichTextParam main, System.Collections.Generic.List<RichTextParam> subs, Cysharp.Text.Utf16ValueStringBuilder sb, GameBase.UI.RichTextLink link, System.IAsyncResult result);
  }

namespace GameBase.UI
{
  // token 0x02000029
  public sealed interface RichTextStringParser
  {
    // 0x04000037
    System.Collections.Generic.Dictionary<StringSplit, ParamType> mainParamNameToParamType;
    // 0x04000038
    System.Collections.Generic.Dictionary<StringSplit, ParamType> subParamNameToParamType;
    // 0x04000039
    ParseDelegate ParseResultFunc;
    // 0x0400003A
    System.Collections.Generic.List<RichTextParam> subParams;
    // 0x060000C6  slot 65535  RVA 0x04B46D8C
    public static void InitNewMainParamType(string paramName, int paramType, ParamValueType valueTypeType);
    // 0x060000C7  slot 65535  RVA 0x04B46E68
    public static void InitNewSubParamType(string paramName, int paramType, ParamValueType valueTypeType);
    // 0x060000C8  slot 65535  RVA 0x04B46F18
    private static bool TryParseRichTextEntity(StringSplit strSub, Cysharp.Text.Utf16ValueStringBuilder sb, GameBase.UI.RichTextLink link);
    // 0x060000C9  slot 65535  RVA 0x04B47278
    private static bool TryParseParam(StringSplit strSub, bool isMain, int equalIndex, ParamType paramType, object value);
    // 0x060000CA  slot 65535  RVA 0x04B47B28
    private static bool TryParseInt(StringSplit s, int value);
    // 0x060000CB  slot 65535  RVA 0x04B479C0
    private static bool TryParseUint(StringSplit s, uint value);
    // 0x060000CC  slot 65535  RVA 0x04B479F8
    private static bool TryParseUlong(StringSplit s, ulong value);
    // 0x060000CD  slot 65535  RVA 0x04B47B60
    private static bool TryParseDouble(StringSplit s, double value);
    // 0x060000CE  slot 65535  RVA 0x04B4785C
    private static bool TryParseVector3(StringSplit s, UnityEngine.Vector3 pos);
    // 0x060000CF  slot 65535  RVA 0x04B47A30
    private static bool TryParseFloat(StringSplit s, float number);
    // 0x060000D0  slot 65535  RVA 0x04B47BE4
    public static string ParseText(string str, System.Collections.Generic.List<GameBase.UI.RichTextLink> richTextLinkArr);
    // 0x060000D1  slot 65535  RVA 0x04B48194
    private static void .cctor();
  }
}

namespace GameBase.UI
{
  // token 0x0200002F
  public class RichTextLink
  {
    // 0x0400004A
    RichTextParam mainParam;
    // 0x0400004B
    RichTextParam[] subParams;
    // 0x0400004C
    string preText;
    // 0x0400004D
    string showText;
    // 0x060000E5  slot 65535  RVA 0x04B46D84
    public void .ctor();
  }
}

namespace GameBase.Tools
{
  // token 0x02000030
  public class GrowUIntIdGenerator
  {
    // 0x0400004E
    uint m_start;
    // 0x0400004F
    uint m_max;
    // 0x04000050
    uint m_nextId;
    // 0x060000E6  slot 65535  RVA 0x04B41218
    public void .ctor(uint start, uint max);
    // 0x060000E7  slot 4  RVA 0x04B41254
    public virtual sealed uint Generate();
  }
}

namespace GameBase.Tools
{
  // token 0x02000031
  public interface IIDGenerator`1
  {
    // 0x060000E8  slot 0  no body
    public virtual TIDType Generate();
  }
}

namespace GameBase.Tools
{
  // token 0x02000032
  public interface IIDGeneratorRecycle`1
  {
    // 0x060000E9  slot 0  no body
    public virtual void Recycle(TIDType id);
  }
}

namespace GameBase.Tools
{
  // token 0x02000033
  public class RecyclableIDGenerator
  {
    // 0x04000051
    System.Collections.Generic.HashSet<int> m_idStore;
    // 0x04000052
    int m_start;
    // 0x04000053
    int m_max;
    // 0x04000054
    int m_nextId;
    // 0x060000EA  slot 65535  RVA 0x04B461DC
    public void .ctor(int countMax);
    // 0x060000EB  slot 5  RVA 0x04B46270
    public virtual sealed int Generate();
    // 0x060000EC  slot 4  RVA 0x04B46318
    public virtual sealed void Recycle(int id);
    // 0x060000ED  slot 65535  RVA 0x04B4637C
    public int get_GeneratedIdCount();
    // 0x060000EE  slot 65535  RVA 0x04B463C8
    public void Clear();
    // 0x060000EF  slot 65535  RVA 0x04B46428
    public void RecycleAll();
    // 0x17000018
    public T GeneratedIdCount { get; set; }
  }
}

namespace GameBase.Tools
{
  // token 0x02000034
  public class SimpleBitIDGenerator
  {
    // 0x04000055
    long m_mark;
    // 0x04000056
    int m_bitIndex;
    // 0x060000F0  slot 5  RVA 0x04B48728
    public virtual sealed int Generate();
    // 0x060000F1  slot 4  RVA 0x04B4877C
    public virtual sealed void Recycle(int id);
    // 0x060000F2  slot 65535  RVA 0x04B487A0
    public bool get_HasIdGenerated();
    // 0x060000F3  slot 65535  RVA 0x04B487B0
    public void Clear();
    // 0x060000F4  slot 65535  RVA 0x04B487B8
    public void .ctor();
    // 0x17000019
    public T HasIdGenerated { get; set; }
  }
}

namespace GameBase.Tools.Pipeline
{
  // token 0x02000035
  public class AndPipeLine`1
  {
    // 0x04000057
    System.Collections.Generic.List<GameBase.Tools.Pipeline.IPipeLineProcessor<T>> m_list;
    // 0x060000F5  slot 65535  no body
    public GameBase.Tools.Pipeline.AndPipeLine<T> AddProcessor();
    // 0x060000F6  slot 4  no body
    public virtual sealed int Execute(T param);
    // 0x060000F7  slot 65535  no body
    public void .ctor();
  }
}

  // token 0x02000037
  private sealed struct <Execute>d__2
  {
    // 0x04000059
    int <>1__state;
    // 0x0400005A
    Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<System.ValueTuple<int, T>> <>t__builder;
    // 0x0400005B
    GameBase.Tools.Pipeline.AndPipeLineAsync<T> <>4__this;
    // 0x0400005C
    T param;
    // 0x0400005D
    int <i>5__2;
    // 0x0400005E
    Awaiter<System.ValueTuple<int, T>> <>u__1;
    // 0x060000FB  slot 4  no body
    private virtual sealed void MoveNext();
    // 0x060000FC  slot 5  no body
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

namespace GameBase.Tools.Pipeline
{
  // token 0x02000036
  public class AndPipeLineAsync`1
  {
    // 0x04000058
    System.Collections.Generic.List<GameBase.Tools.Pipeline.IPipeLineProcessorAsync<T>> m_list;
    // 0x060000F8  slot 65535  no body
    public GameBase.Tools.Pipeline.AndPipeLineAsync<T> AddProcessor(GameBase.Tools.Pipeline.IPipeLineProcessorAsync<T> processor);
    // 0x060000F9  slot 4  no body
    public virtual sealed Cysharp.Threading.Tasks.UniTask<System.ValueTuple<int, T>> Execute(T param);
    // 0x060000FA  slot 65535  no body
    public void .ctor();
  }
}

namespace GameBase.Tools.Pipeline
{
  // token 0x02000038
  public interface IPipeLineProcessor
  {
  }
}

namespace GameBase.Tools.Pipeline
{
  // token 0x02000039
  public sealed interface PipeLineProcessorErrorCode
  {
    // 0x0400005F
    int Ok;
    // 0x04000060
    int Fail;
    // 0x04000061
    int Cancel;
  }
}

namespace GameBase.Tools.Pipeline
{
  // token 0x0200003A
  public interface IPipeLineProcessor`2
  {
    // 0x060000FD  slot 0  no body
    public virtual int Execute(TInput param, TOutput result);
  }
}

namespace GameBase.Tools.Pipeline
{
  // token 0x0200003B
  public interface IPipeLineProcessor`1
  {
    // 0x060000FE  slot 0  no body
    public virtual int Execute(T param);
  }
}

namespace GameBase.Tools.Pipeline
{
  // token 0x0200003C
  public interface IPipeLineProcessorAsync`2
  {
    // 0x060000FF  slot 0  no body
    public virtual Cysharp.Threading.Tasks.UniTask<System.ValueTuple<int, TOutput>> Execute(TInput param);
  }
}

namespace GameBase.Tools.Pipeline
{
  // token 0x0200003D
  public interface IPipeLineProcessorAsync`1
  {
  }
}

namespace GameBase.Tools.Pipeline
{
  // token 0x0200003E
  public class OrPipeLine`1
  {
    // 0x04000062
    System.Collections.Generic.List<GameBase.Tools.Pipeline.IPipeLineProcessor<T>> m_list;
    // 0x06000100  slot 65535  no body
    public GameBase.Tools.Pipeline.OrPipeLine<T> AddProcessor();
    // 0x06000101  slot 4  no body
    public virtual sealed int Execute(T param);
    // 0x06000102  slot 65535  no body
    public void .ctor();
  }
}

  // token 0x02000040
  private sealed struct <Execute>d__2
  {
    // 0x04000064
    int <>1__state;
    // 0x04000065
    Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<System.ValueTuple<int, T>> <>t__builder;
    // 0x04000066
    GameBase.Tools.Pipeline.OrPipeLineAsync<T> <>4__this;
    // 0x04000067
    T param;
    // 0x04000068
    int <i>5__2;
    // 0x04000069
    Awaiter<System.ValueTuple<int, T>> <>u__1;
    // 0x06000106  slot 4  no body
    private virtual sealed void MoveNext();
    // 0x06000107  slot 5  no body
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

namespace GameBase.Tools.Pipeline
{
  // token 0x0200003F
  public class OrPipeLineAsync`1
  {
    // 0x04000063
    System.Collections.Generic.List<GameBase.Tools.Pipeline.IPipeLineProcessorAsync<T>> m_list;
    // 0x06000103  slot 65535  no body
    public GameBase.Tools.Pipeline.OrPipeLineAsync<T> AddProcessor(GameBase.Tools.Pipeline.IPipeLineProcessorAsync<T> processor);
    // 0x06000104  slot 4  no body
    public virtual sealed Cysharp.Threading.Tasks.UniTask<System.ValueTuple<int, T>> Execute(T param);
    // 0x06000105  slot 65535  no body
    public void .ctor();
  }
}

namespace GameBase.Tools.Pipeline
{
  // token 0x02000041
  public sealed interface PipeLineProcessorCache`1
  {
    // 0x0400006A
    T s_cache;
    // 0x06000108  slot 65535  no body
    public static T get_Cache();
    // 0x1700001A
    public T Cache { get; set; }
  }
}

namespace GameBase.Struct
{
  // token 0x02000042
  public class AssetPathSoftLink`1
  {
    // 0x0400006B
    string pathLink;
    // 0x06000109  slot 65535  no body
    public void .ctor();
  }
}

namespace GameBase.Struct
{
  // token 0x02000043
  public class PrefabPathSoftLink : GameBase.Struct.AssetPathSoftLink<UnityEngine.GameObject>
  {
    // 0x0600010A  slot 65535  RVA 0x04B46190
    public void .ctor();
  }
}

namespace GameBase.Struct
{
  // token 0x02000044
  public class SpritePathSoftLink : GameBase.Struct.AssetPathSoftLink<UnityEngine.Sprite>
  {
    // 0x0600010B  slot 65535  RVA 0x04B487C0
    public void .ctor();
  }
}

namespace GameBase.Struct
{
  // token 0x02000045
  public class DisposableBag
  {
    // 0x0400006C
    System.Collections.Generic.List<System.IDisposable> disposables;
    // 0x0400006D
    bool <IsInPool>k__BackingField;
    // 0x0600010C  slot 65535  RVA 0x04B3EF0C
    public bool get_IsInPool();
    // 0x0600010D  slot 65535  RVA 0x04B3EF14
    private void set_IsInPool(bool value);
    // 0x0600010E  slot 4  RVA 0x04B3EF20
    public virtual sealed void Dispose();
    // 0x0600010F  slot 65535  RVA 0x04B3F110
    public void .ctor(int initCap);
    // 0x06000110  slot 65535  RVA 0x04B3F19C
    public static GameBase.Struct.DisposableBag Create(System.IDisposable[] disposables);
    // 0x06000111  slot 65535  RVA 0x04B3F254
    public void Add(System.IDisposable disposable);
    // 0x06000112  slot 65535  RVA 0x04B3F2B8
    public void Remove(System.IDisposable disposable);
    // 0x1700001B
    public T IsInPool { get; set; }
  }
}

namespace GameBase.Struct
{
  // token 0x02000046
  public class DisposableBag`1
  {
    // 0x0400006E
    System.Collections.Generic.List<T> disposables;
    // 0x0400006F
    bool <IsInPool>k__BackingField;
    // 0x06000113  slot 65535  no body
    public bool get_IsInPool();
    // 0x06000114  slot 65535  no body
    private void set_IsInPool(bool value);
    // 0x06000115  slot 4  no body
    public virtual sealed void Dispose();
    // 0x06000116  slot 65535  no body
    public void .ctor(int initCap);
    // 0x06000117  slot 65535  no body
    public static GameBase.Struct.DisposableBag<T> Create(T[] disposables);
    // 0x06000118  slot 65535  no body
    public void Add(T disposable);
    // 0x06000119  slot 65535  no body
    public void Remove(T disposable);
    // 0x1700001C
    public T IsInPool { get; set; }
  }
}

  // token 0x02000048
  public sealed enum ValueType
  {
    // 0x04000074
    int value__;
    // 0x04000075
    ValueType Null;
    // 0x04000076
    ValueType Object;
    // 0x04000077
    ValueType Bool;
    // 0x04000078
    ValueType Byte;
    // 0x04000079
    ValueType Char;
    // 0x0400007A
    ValueType Short;
    // 0x0400007B
    ValueType UShort;
    // 0x0400007C
    ValueType Int;
    // 0x0400007D
    ValueType UInt;
    // 0x0400007E
    ValueType Long;
    // 0x0400007F
    ValueType ULong;
    // 0x04000080
    ValueType Float;
    // 0x04000081
    ValueType Double;
    // 0x04000082
    ValueType String;
  }

namespace GameBase.Struct
{
  // token 0x02000047
  public sealed struct NonGCObject
  {
    // 0x04000070
    GameBase.Struct.NonGCObject Null;
    // 0x04000071
    ValueType m_valueType;
    // 0x04000072
    object m_obj;
    // 0x04000073
    long m_value;
    // 0x0600011A  slot 65535  RVA 0x04B44B64
    public ValueType get_MyType();
    // 0x0600011B  slot 65535  RVA 0x04B44B6C
    public static bool op_Equality(GameBase.Struct.NonGCObject a, GameBase.Struct.NonGCObject b);
    // 0x0600011C  slot 65535  RVA 0x04B44C20
    public static bool op_Inequality(GameBase.Struct.NonGCObject a, GameBase.Struct.NonGCObject b);
    // 0x0600011D  slot 65535  RVA 0x04B44BC4
    public bool Equals(GameBase.Struct.NonGCObject other);
    // 0x0600011E  slot 0  RVA 0x04B44C78
    public virtual bool Equals(object obj);
    // 0x0600011F  slot 2  RVA 0x04B44D1C
    public virtual int GetHashCode();
    // 0x06000120  slot 65535  no body
    public static GameBase.Struct.NonGCObject FromObject(T obj);
    // 0x06000121  slot 65535  no body
    public static GameBase.Struct.NonGCObject FromStruct(T obj);
    // 0x06000122  slot 65535  RVA 0x04B44D84
    public static GameBase.Struct.NonGCObject op_Implicit(bool value);
    // 0x06000123  slot 65535  RVA 0x04B44DB0
    public static GameBase.Struct.NonGCObject op_Implicit(System.Nullable<bool> value);
    // 0x06000124  slot 65535  RVA 0x04B44EB0
    public static GameBase.Struct.NonGCObject op_Implicit(byte value);
    // 0x06000125  slot 65535  RVA 0x04B44ED4
    public static GameBase.Struct.NonGCObject op_Implicit(char value);
    // 0x06000126  slot 65535  RVA 0x04B44EF4
    public static GameBase.Struct.NonGCObject op_Implicit(short value);
    // 0x06000127  slot 65535  RVA 0x04B44F14
    public static GameBase.Struct.NonGCObject op_Implicit(ushort value);
    // 0x06000128  slot 65535  RVA 0x04B44F34
    public static GameBase.Struct.NonGCObject op_Implicit(int value);
    // 0x06000129  slot 65535  RVA 0x04B44F4C
    public static GameBase.Struct.NonGCObject op_Implicit(uint value);
    // 0x0600012A  slot 65535  RVA 0x04B44F64
    public static GameBase.Struct.NonGCObject op_Implicit(long value);
    // 0x0600012B  slot 65535  RVA 0x04B44F78
    public static GameBase.Struct.NonGCObject op_Implicit(ulong value);
    // 0x0600012C  slot 65535  RVA 0x04B44F8C
    public static GameBase.Struct.NonGCObject op_Implicit(float value);
    // 0x0600012D  slot 65535  RVA 0x04B44FA8
    public static GameBase.Struct.NonGCObject op_Implicit(double value);
    // 0x0600012E  slot 65535  RVA 0x04B44FC0
    public static GameBase.Struct.NonGCObject op_Implicit(string value);
    // 0x0600012F  slot 65535  RVA 0x04B44FD4
    public static bool op_Implicit(GameBase.Struct.NonGCObject container);
    // 0x06000130  slot 65535  RVA 0x04B45094
    public static System.Nullable<bool> op_Implicit(GameBase.Struct.NonGCObject container);
    // 0x06000131  slot 65535  RVA 0x04B451EC
    public static char op_Implicit(GameBase.Struct.NonGCObject container);
    // 0x06000132  slot 65535  RVA 0x04B452A4
    public static byte op_Implicit(GameBase.Struct.NonGCObject container);
    // 0x06000133  slot 65535  RVA 0x04B4535C
    public static short op_Implicit(GameBase.Struct.NonGCObject container);
    // 0x06000134  slot 65535  RVA 0x04B45414
    public static ushort op_Implicit(GameBase.Struct.NonGCObject container);
    // 0x06000135  slot 65535  RVA 0x04B454CC
    public static int op_Implicit(GameBase.Struct.NonGCObject container);
    // 0x06000136  slot 65535  RVA 0x04B45584
    public static uint op_Implicit(GameBase.Struct.NonGCObject container);
    // 0x06000137  slot 65535  RVA 0x04B4563C
    public static long op_Implicit(GameBase.Struct.NonGCObject container);
    // 0x06000138  slot 65535  RVA 0x04B456F4
    public static ulong op_Implicit(GameBase.Struct.NonGCObject container);
    // 0x06000139  slot 65535  RVA 0x04B457AC
    public static float op_Implicit(GameBase.Struct.NonGCObject container);
    // 0x0600013A  slot 65535  RVA 0x04B45864
    public static double op_Implicit(GameBase.Struct.NonGCObject container);
    // 0x0600013B  slot 65535  RVA 0x04B4591C
    public static string op_Implicit(GameBase.Struct.NonGCObject container);
    // 0x0600013C  slot 65535  no body
    public void SetObject(T obj);
    // 0x0600013D  slot 65535  no body
    public T GetObject();
    // 0x0600013E  slot 65535  RVA 0x04B45A04
    public object GetObject();
    // 0x0600013F  slot 65535  no body
    public void SetStruct(T obj);
    // 0x06000140  slot 65535  no body
    public T GetStruct();
    // 0x06000141  slot 65535  RVA 0x04B45ABC
    public object ToObject();
    // 0x06000142  slot 65535  RVA 0x04B46014
    private static void .cctor();
    // 0x1700001D
    public T MyType { get; set; }
  }
}

namespace GameBase.Reflection
{
  // token 0x02000049
  public class BaseAttribute : UnityEngine.Scripting.PreserveAttribute
  {
    // 0x06000143  slot 65535  RVA 0x04B3E388
    public void .ctor();
  }
}

namespace GameBase.Reflection
{
  // token 0x0200004A
  public class EditorFunctionAttribute : System.Attribute
  {
    // 0x06000144  slot 65535  RVA 0x04B3EB48
    public void .ctor();
  }
}

namespace GameBase.Reflection
{
  // token 0x0200004B
  public class CallByEditorMsgAttribute : GameBase.Reflection.EditorFunctionAttribute
  {
    // 0x04000083
    string msgName;
    // 0x06000145  slot 65535  RVA 0x04B3EB1C
    public void .ctor(string msgName);
  }
}

namespace GameBase.Reflection
{
  // token 0x0200004C
  public sealed interface ReflectionManager
  {
    // 0x04000084
    Everlasting.Base.MultiDictionary<System.Type, System.Type> types;
    // 0x06000146  slot 65535  RVA 0x04B464E0
    private static void .cctor();
    // 0x06000147  slot 65535  RVA 0x04B466AC
    private static void Load(string[] assemblyNames);
    // 0x06000148  slot 65535  no body
    public static System.Collections.Generic.List<System.Type> GetTypes();
  }
}

namespace GameBase.ObjectPool
{
  // token 0x0200004D
  public class CustomDestroyFastObjectPool`1 : GameBase.ObjectPool.DefaultFastObjectPool<T>
  {
    // 0x04000085
    bool _isDisposed;
    // 0x04000086
    GameBase.ObjectPool.IPooledObjectPolicyWithDestroy<T> m_policyNew;
    // 0x06000149  slot 65535  no body
    public void .ctor(GameBase.ObjectPool.IPooledObjectPolicyWithDestroy<T> policy, int maximumRetained, int defaultCount);
    // 0x0600014A  slot 4  no body
    public virtual T Get();
    // 0x0600014B  slot 5  no body
    public virtual void Return(T obj);
    // 0x0600014C  slot 7  no body
    public virtual sealed void Dispose();
    // 0x0600014D  slot 65535  no body
    private void DisposeItem(T item);
    // 0x0600014E  slot 65535  no body
    private void <Get>g__ThrowObjectDisposedException|3_0();
  }
}

namespace GameBase.ObjectPool
{
  // token 0x0200004E
  public class PooledGameObjectPolicy
  {
    // 0x0600014F  slot 5  RVA 0x04B4611C
    public virtual sealed UnityEngine.GameObject Create();
    // 0x06000150  slot 6  RVA 0x04B46124
    public virtual sealed bool Return(UnityEngine.GameObject obj);
    // 0x06000151  slot 4  RVA 0x04B4612C
    public virtual sealed void Destroy(UnityEngine.GameObject obj);
    // 0x06000152  slot 65535  RVA 0x04B41210
    public void .ctor();
  }
}

namespace GameBase.ObjectPool
{
  // token 0x0200004F
  public class GameObjectPool : GameBase.ObjectPool.CustomDestroyFastObjectPool<UnityEngine.GameObject>
  {
    // 0x06000153  slot 65535  RVA 0x04B41184
    public void .ctor(int maximumRetained);
  }
}

namespace GameBase.ObjectPool
{
  // token 0x02000050
  public interface IPooledObjectPolicyWithDestroy`1
  {
    // 0x06000154  slot 0  no body
    public virtual void Destroy(T obj);
  }
}

namespace GameBase.ObjectPool
{
  // token 0x02000051
  public class MultipleGameObjectPool`1 : GameBase.ObjectPool.CustomDestroyMultipleObjectPool<K, UnityEngine.GameObject>
  {
    // 0x06000155  slot 65535  no body
    public void .ctor(int maximumRetained);
  }
}

  // token 0x02000053
  private sealed struct <>c__DisplayClass4_0
  {
    // 0x0400008B
    GameBase.ObjectPool.IPooledObjectPolicy<T> policy;
  }

namespace GameBase.ObjectPool
{
  // token 0x02000052
  public class DefaultFastObjectPool`1 : GameBase.ObjectPool.ObjectPool<T>
  {
    // 0x04000087
    System.Collections.Generic.Queue<T> _objectQueue;
    // 0x04000088
    GameBase.ObjectPool.IPooledObjectPolicy<T> _policy;
    // 0x04000089
    bool _isDefaultPolicy;
    // 0x0400008A
    int _maximumRetained;
    // 0x06000156  slot 65535  no body
    public void .ctor(GameBase.ObjectPool.IPooledObjectPolicy<T> policy, int maximumRetained, int defaultCount);
    // 0x06000157  slot 65535  no body
    private T Create();
    // 0x06000158  slot 4  no body
    public virtual T Get();
    // 0x06000159  slot 5  no body
    public virtual void Return(T obj);
    // 0x0600015A  slot 6  no body
    public virtual void Clear();
    // 0x0600015B  slot 65535  no body
    protected bool ReturnCore(T obj);
    // 0x0600015C  slot 65535  no body
    internal static bool <.ctor>g__IsDefaultPolicy|4_0(<T> arg);
  }
}

  // token 0x02000055
  private sealed struct ObjectWrapper
  {
    // 0x04000091
    T Element;
  }

  // token 0x02000056
  private sealed struct <>c__DisplayClass5_0
  {
    // 0x04000092
    GameBase.ObjectPool.IPooledObjectPolicy<T> policy;
  }

namespace GameBase.ObjectPool
{
  // token 0x02000054
  public class DefaultObjectPool`1 : GameBase.ObjectPool.ObjectPool<T>
  {
    // 0x0400008C
    ObjectWrapper<T>[] _items;
    // 0x0400008D
    GameBase.ObjectPool.IPooledObjectPolicy<T> _policy;
    // 0x0400008E
    bool _isDefaultPolicy;
    // 0x0400008F
    T _firstItem;
    // 0x04000090
    GameBase.ObjectPool.PooledObjectPolicy<T> _fastPolicy;
    // 0x0600015D  slot 65535  no body
    public void .ctor(GameBase.ObjectPool.IPooledObjectPolicy<T> policy, int maximumRetained);
    // 0x0600015E  slot 4  no body
    public virtual T Get();
    // 0x0600015F  slot 65535  no body
    private T Create();
    // 0x06000160  slot 5  no body
    public virtual void Return(T obj);
    // 0x06000161  slot 6  no body
    public virtual void Clear();
    // 0x06000162  slot 65535  no body
    internal static bool <.ctor>g__IsDefaultPolicy|5_0(<T> arg);
  }
}

namespace GameBase.ObjectPool
{
  // token 0x02000057
  public class DefaultPooledObjectPolicy`1 : GameBase.ObjectPool.PooledObjectPolicy<T>
  {
    // 0x06000163  slot 6  no body
    public virtual T Create();
    // 0x06000164  slot 7  no body
    public virtual bool Return(T obj);
    // 0x06000165  slot 65535  no body
    private void ReturnItem(T obj);
    // 0x06000166  slot 65535  no body
    public void .ctor();
  }
}

namespace GameBase.ObjectPool
{
  // token 0x02000058
  public sealed interface DictionaryPool`2
  {
    // 0x04000093
    System.Collections.Generic.Stack<System.Collections.Generic.Dictionary<K, V>> freeList;
    // 0x06000167  slot 65535  no body
    public static System.Collections.Generic.Dictionary<K, V> Fetch();
    // 0x06000168  slot 65535  no body
    public static void Release(System.Collections.Generic.Dictionary<K, V> dic);
    // 0x06000169  slot 65535  no body
    private static void .cctor();
  }
}

namespace GameBase.ObjectPool
{
  // token 0x02000059
  public sealed class DisposableFastObjectPool`1 : GameBase.ObjectPool.DefaultFastObjectPool<T>
  {
    // 0x04000094
    bool _isDisposed;
    // 0x0600016A  slot 65535  no body
    public void .ctor(GameBase.ObjectPool.IPooledObjectPolicy<T> policy, int maximumRetained, int defaultCount);
    // 0x0600016B  slot 4  no body
    public virtual T Get();
    // 0x0600016C  slot 5  no body
    public virtual void Return(T obj);
    // 0x0600016D  slot 7  no body
    public virtual sealed void Dispose();
    // 0x0600016E  slot 65535  no body
    private void DisposeItem(T item);
    // 0x0600016F  slot 65535  no body
    private void <Get>g__ThrowObjectDisposedException|2_0();
  }
}

namespace GameBase.ObjectPool
{
  // token 0x0200005A
  internal sealed class DisposableObjectPool`1 : GameBase.ObjectPool.DefaultObjectPool<T>
  {
    // 0x04000095
    bool _isDisposed;
    // 0x06000170  slot 65535  no body
    public void .ctor(GameBase.ObjectPool.IPooledObjectPolicy<T> policy, int maximumRetained);
    // 0x06000171  slot 4  no body
    public virtual T Get();
    // 0x06000172  slot 5  no body
    public virtual void Return(T obj);
    // 0x06000173  slot 65535  no body
    private bool ReturnCore(T obj);
    // 0x06000174  slot 7  no body
    public virtual sealed void Dispose();
    // 0x06000175  slot 65535  no body
    private void DisposeItem(T item);
    // 0x06000176  slot 65535  no body
    private void <Get>g__ThrowObjectDisposedException|2_0();
  }
}

namespace GameBase.ObjectPool
{
  // token 0x0200005B
  public interface IReturn
  {
    // 0x06000177  slot 0  no body
    public virtual void OnReturn();
  }
}

namespace GameBase.ObjectPool
{
  // token 0x0200005C
  public interface BaseMultipleObjectPool`3
  {
    // 0x04000096
    System.Collections.Generic.Dictionary<K, TPool> m_objectPools;
    // 0x04000097
    GameBase.ObjectPool.IPooledObjectPolicy<V> m_policy;
    // 0x04000098
    int m_maximumRetained;
    // 0x06000178  slot 65535  no body
    public void .ctor(GameBase.ObjectPool.IPooledObjectPolicy<V> policy, int maximumRetained);
    // 0x06000179  slot 4  no body
    protected virtual TPool CreateNewPool(GameBase.ObjectPool.IPooledObjectPolicy<V> policy, int maximumRetained);
    // 0x0600017A  slot 65535  no body
    private TPool GetOrAddObjectPool(K key);
    // 0x0600017B  slot 5  no body
    public virtual void Remove(K key);
    // 0x0600017C  slot 65535  no body
    public V Get(K key);
    // 0x0600017D  slot 65535  no body
    public void Return(K key, V obj);
  }
}

namespace GameBase.ObjectPool
{
  // token 0x0200005D
  public class MultipleObjectPool`2 : GameBase.ObjectPool.BaseMultipleObjectPool<K, V, GameBase.ObjectPool.DefaultFastObjectPool<V>>
  {
    // 0x0600017E  slot 65535  no body
    public void .ctor(GameBase.ObjectPool.PooledObjectPolicy<V> policy, int maximumRetained);
    // 0x0600017F  slot 4  no body
    protected virtual GameBase.ObjectPool.DefaultFastObjectPool<V> CreateNewPool(GameBase.ObjectPool.IPooledObjectPolicy<V> policy, int maximumRetained);
  }
}

namespace GameBase.ObjectPool
{
  // token 0x0200005E
  public class DisposableMultipleObjectPool`2 : GameBase.ObjectPool.BaseMultipleObjectPool<K, V, GameBase.ObjectPool.DisposableFastObjectPool<V>>
  {
    // 0x06000180  slot 65535  no body
    public void .ctor(GameBase.ObjectPool.IPooledObjectPolicy<V> policy, int maximumRetained);
    // 0x06000181  slot 4  no body
    protected virtual GameBase.ObjectPool.DisposableFastObjectPool<V> CreateNewPool(GameBase.ObjectPool.IPooledObjectPolicy<V> policy, int maximumRetained);
    // 0x06000182  slot 5  no body
    public virtual void Remove(K key);
    // 0x06000183  slot 65535  no body
    public void Clear();
    // 0x06000184  slot 6  no body
    public virtual sealed void Dispose();
  }
}

namespace GameBase.ObjectPool
{
  // token 0x0200005F
  public class CustomDestroyMultipleObjectPool`2 : GameBase.ObjectPool.BaseMultipleObjectPool<K, V, GameBase.ObjectPool.CustomDestroyFastObjectPool<V>>
  {
    // 0x06000185  slot 65535  no body
    public void .ctor(GameBase.ObjectPool.IPooledObjectPolicyWithDestroy<V> policy, int maximumRetained);
    // 0x06000186  slot 4  no body
    protected virtual GameBase.ObjectPool.CustomDestroyFastObjectPool<V> CreateNewPool(GameBase.ObjectPool.IPooledObjectPolicy<V> policy, int maximumRetained);
    // 0x06000187  slot 5  no body
    public virtual void Remove(K key);
    // 0x06000188  slot 65535  no body
    public void Clear();
    // 0x06000189  slot 6  no body
    public virtual sealed void Dispose();
  }
}

namespace GameBase.ObjectPool
{
  // token 0x02000060
  public class NonCreatePooledObjectPolicy`1 : GameBase.ObjectPool.PooledObjectPolicy<T>
  {
    // 0x04000099
    bool useInterfaceReturn;
    // 0x0600018A  slot 65535  no body
    public void .ctor();
    // 0x0600018B  slot 6  no body
    public virtual T Create();
    // 0x0600018C  slot 7  no body
    public virtual bool Return(T obj);
    // 0x0600018D  slot 65535  no body
    private void ReturnItem(T obj);
  }
}

namespace GameBase.ObjectPool
{
  // token 0x02000061
  public interface ObjectPool`1
  {
    // 0x0600018E  slot 4  no body
    public virtual T Get();
    // 0x0600018F  slot 5  no body
    public virtual void Return(T obj);
    // 0x06000190  slot 6  no body
    public virtual void Clear();
    // 0x06000191  slot 65535  no body
    protected void .ctor();
  }
}

namespace GameBase.ObjectPool
{
  // token 0x02000062
  public sealed interface ObjectPool
  {
    // 0x06000192  slot 65535  no body
    public static GameBase.ObjectPool.ObjectPool<T> Create(GameBase.ObjectPool.IPooledObjectPolicy<T> policy, int maximumRetained, int defaultCount);
  }
}

namespace GameBase.ObjectPool
{
  // token 0x02000063
  public interface IPooledObjectPolicy`1
  {
    // 0x06000193  slot 0  no body
    public virtual T Create();
    // 0x06000194  slot 1  no body
    public virtual bool Return(T obj);
  }
}

namespace GameBase.ObjectPool
{
  // token 0x02000064
  public interface PooledObjectPolicy`1
  {
    // 0x06000195  slot 6  no body
    public virtual T Create();
    // 0x06000196  slot 7  no body
    public virtual bool Return(T obj);
    // 0x06000197  slot 65535  no body
    protected void .ctor();
  }
}

namespace GameBase.ObjectPool
{
  // token 0x02000065
  public sealed interface StaticPool`1
  {
    // 0x0400009A
    GameBase.ObjectPool.ObjectPool<T> s_objectPool;
    // 0x06000198  slot 65535  no body
    private static void .cctor();
    // 0x06000199  slot 65535  no body
    public static T Get();
    // 0x0600019A  slot 65535  no body
    public static void Return(T t);
    // 0x0600019B  slot 65535  no body
    public static void InitPolicy(GameBase.ObjectPool.IPooledObjectPolicy<T> policy, int maximumRetained, int defaultCount);
    // 0x0600019C  slot 65535  no body
    public static void SetNoFullWarn();
    // 0x0600019D  slot 65535  no body
    public static void ClearPool();
  }
}

namespace GameBase.ObjectPool
{
  // token 0x02000066
  public class StringBuilderPooledObjectPolicy : GameBase.ObjectPool.PooledObjectPolicy<System.Text.StringBuilder>
  {
    // 0x0400009B
    int <InitialCapacity>k__BackingField;
    // 0x0400009C
    int <MaximumRetainedCapacity>k__BackingField;
    // 0x0600019E  slot 65535  RVA 0x04B4880C
    public int get_InitialCapacity();
    // 0x0600019F  slot 65535  RVA 0x04B48814
    public void set_InitialCapacity(int value);
    // 0x060001A0  slot 65535  RVA 0x04B4881C
    public int get_MaximumRetainedCapacity();
    // 0x060001A1  slot 65535  RVA 0x04B48824
    public void set_MaximumRetainedCapacity(int value);
    // 0x060001A2  slot 6  RVA 0x04B4882C
    public virtual System.Text.StringBuilder Create();
    // 0x060001A3  slot 7  RVA 0x04B48890
    public virtual bool Return(System.Text.StringBuilder obj);
    // 0x060001A4  slot 65535  RVA 0x04B488E8
    public void .ctor();
    // 0x1700001E
    public T InitialCapacity { get; set; }
    // 0x1700001F
    public T MaximumRetainedCapacity { get; set; }
  }
}

namespace GameBase.Message
{
  // token 0x02000067
  public sealed struct DataBind`1
  {
    // 0x0400009D
    T m_value;
    // 0x0400009E
    System.Collections.Generic.List<System.Action<T>> m_callbacks;
    // 0x060001A5  slot 65535  no body
    public T get_Value();
    // 0x060001A6  slot 65535  no body
    public void set_Value(T value);
    // 0x060001A7  slot 65535  no body
    public void .ctor(T initValue);
    // 0x060001A8  slot 65535  no body
    public System.Action<T> BindHandler(System.Action<T> callback, bool callImmediate);
    // 0x060001A9  slot 65535  no body
    public void UnBindHandler(System.Action<T> callback);
    // 0x060001AA  slot 65535  no body
    private void SendBindEvent();
    // 0x060001AB  slot 65535  no body
    public static T op_Implicit(GameBase.Message.DataBind<T> bind);
    // 0x17000020
    public T Value { get; set; }
  }
}

  // token 0x02000069
  private sealed struct LogEntry
  {
    // 0x040000A7
    string time;
    // 0x040000A8
    object log;
    // 0x040000A9
    LogType logType;
    // 0x060001BB  slot 65535  RVA 0x04B40E88
    public void .ctor(object log, LogType logType, string time);
  }

  // token 0x0200006A
  private sealed struct <WriteLoop>d__22
  {
    // 0x040000AA
    int <>1__state;
    // 0x040000AB
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder <>t__builder;
    // 0x040000AC
    GameBase.Log.FileLogger <>4__this;
    // 0x040000AD
    Cysharp.Threading.Tasks.ChannelReader<LogEntry> <reader>5__2;
    // 0x040000AE
    ConfiguredTaskAwaiter <>u__1;
    // 0x040000AF
    Awaiter<bool> <>u__2;
    // 0x060001BC  slot 4  RVA 0x04B49B50
    private virtual sealed void MoveNext();
    // 0x060001BD  slot 5  RVA 0x04B4A524
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x0200006B
  private sealed struct <DelayDispose>d__25
  {
    // 0x040000B0
    int <>1__state;
    // 0x040000B1
    System.Runtime.CompilerServices.AsyncValueTaskMethodBuilder <>t__builder;
    // 0x040000B2
    GameBase.Log.FileLogger <>4__this;
    // 0x040000B3
    ConfiguredTaskAwaiter <>u__1;
    // 0x060001BE  slot 4  RVA 0x04B49888
    private virtual sealed void MoveNext();
    // 0x060001BF  slot 5  RVA 0x04B49B44
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

namespace GameBase.Log
{
  // token 0x02000068
  internal class FileLogger
  {
    // 0x0400009F
    System.IO.StreamWriter m_sw;
    // 0x040000A0
    string <LogPath>k__BackingField;
    // 0x040000A1
    Cysharp.Threading.Tasks.Channel<LogEntry> channel;
    // 0x040000A2
    System.Threading.Tasks.Task m_writeLoop;
    // 0x040000A3
    System.Threading.CancellationTokenSource m_cancellationTokenSource;
    // 0x040000A4
    long <WriteStringLength>k__BackingField;
    // 0x040000A5
    string m_timeStr;
    // 0x040000A6
    float m_lastBuildTimeStr;
    // 0x060001AC  slot 65535  RVA 0x04B3F324
    public string get_LogPath();
    // 0x060001AD  slot 65535  RVA 0x04B3F32C
    private void set_LogPath(string value);
    // 0x060001AE  slot 65535  RVA 0x04B3F334
    public long get_WriteStringLength();
    // 0x060001AF  slot 65535  RVA 0x04B3F33C
    private void set_WriteStringLength(long value);
    // 0x060001B0  slot 65535  RVA 0x04B3F344
    internal void .ctor();
    // 0x060001B1  slot 65535  RVA 0x04B3FB94
    internal void .ctor(string path);
    // 0x060001B2  slot 65535  RVA 0x04B3F724
    private void Init(string path);
    // 0x060001B3  slot 1  RVA 0x04B3FBCC
    protected virtual void Finalize();
    // 0x060001B4  slot 65535  RVA 0x04B3FC74
    private string BuildTimeStr();
    // 0x060001B5  slot 4  RVA 0x04B40DF8
    public virtual sealed void Print(object log, LogType logType, UnityEngine.Object context);
    // 0x060001B6  slot 5  RVA 0x04B40E94
    public virtual sealed void Assert(string log, UnityEngine.Object context);
    // 0x060001B7  slot 65535  RVA 0x04B40F28
    private System.Threading.Tasks.Task WriteLoop();
    // 0x060001B8  slot 6  RVA 0x04B41038
    public virtual sealed void Dispose();
    // 0x060001B9  slot 65535  RVA 0x04B3FC38
    protected void Dispose(bool disposing);
    // 0x060001BA  slot 65535  RVA 0x04B410A8
    private System.Threading.Tasks.ValueTask DelayDispose();
    // 0x17000021
    public T LogPath { get; set; }
    // 0x17000022
    public T WriteStringLength { get; set; }
  }
}

namespace GameBase.Log
{
  // token 0x0200006C
  public sealed enum LogChannel
  {
    // 0x040000B4
    int value__;
    // 0x040000B5
    GameBase.Log.LogChannel Common;
    // 0x040000B6
    GameBase.Log.LogChannel Battle;
    // 0x040000B7
    GameBase.Log.LogChannel UI;
    // 0x040000B8
    GameBase.Log.LogChannel Load;
    // 0x040000B9
    GameBase.Log.LogChannel GamePlay;
    // 0x040000BA
    GameBase.Log.LogChannel Effect;
    // 0x040000BB
    GameBase.Log.LogChannel RenderPipeline;
    // 0x040000BC
    GameBase.Log.LogChannel Audio;
    // 0x040000BD
    GameBase.Log.LogChannel HotUpdate;
    // 0x040000BE
    GameBase.Log.LogChannel U8SDK;
    // 0x040000BF
    GameBase.Log.LogChannel Message;
    // 0x040000C0
    GameBase.Log.LogChannel AllNoMessage;
  }
}

  // token 0x0200006E
  public sealed enum LogType
  {
    // 0x040000C7
    int value__;
    // 0x040000C8
    LogType None;
    // 0x040000C9
    LogType Trace;
    // 0x040000CA
    LogType Debug;
    // 0x040000CB
    LogType Warning;
    // 0x040000CC
    LogType Assert;
    // 0x040000CD
    LogType Error;
    // 0x040000CE
    LogType Exception;
    // 0x040000CF
    LogType InitShow;
  }

  // token 0x0200006F
  private sealed class <>c
  {
    // 0x040000D0
    <>c <>9;
    // 0x060001D6  slot 65535  RVA 0x04B4A530
    private static void .cctor();
    // 0x060001D7  slot 65535  RVA 0x04B4A590
    public void .ctor();
    // 0x060001D8  slot 65535  RVA 0x04B4A598
    internal void <.cctor>b__21_0(object log, int channel, System.Nullable<UnityEngine.Color> color, UnityEngine.Object context);
    // 0x060001D9  slot 65535  RVA 0x04B4A59C
    internal void <.cctor>b__21_1(object log, int channel, System.Nullable<UnityEngine.Color> color, UnityEngine.Object context);
    // 0x060001DA  slot 65535  RVA 0x04B4A5A0
    internal void <.cctor>b__21_2(object log, int channel, System.Nullable<UnityEngine.Color> color, UnityEngine.Object context);
    // 0x060001DB  slot 65535  RVA 0x04B4A5A4
    internal void <.cctor>b__21_3(object log, int channel, System.Nullable<UnityEngine.Color> color, UnityEngine.Object context);
  }

namespace GameBase.Log
{
  // token 0x0200006D
  public sealed interface LogUtils
  {
    // 0x040000C1
    System.Collections.Generic.List<GameBase.Log.ILogger> loggerList;
    // 0x040000C2
    GameBase.Log.ILogger s_traceRollingFileLogger;
    // 0x040000C3
    LogType s_logTypeEnableFlag;
    // 0x040000C4
    GameBase.Log.LogChannel s_showLogChannel;
    // 0x040000C5
    bool s_printTimeFrame;
    // 0x040000C6
    System.Collections.Generic.Dictionary<GameBase.Log.LogChannel, string> s_logChannel2StrDic;
    // 0x060001C0  slot 65535  RVA 0x04B41678
    public static bool IsLogTypeEnable(LogType type);
    // 0x060001C1  slot 65535  RVA 0x04B416E8
    public static LogType get_LogTypeEnableFlag();
    // 0x060001C2  slot 65535  RVA 0x04B4174C
    public static void set_LogTypeEnableFlag(LogType value);
    // 0x060001C3  slot 65535  RVA 0x04B417B4
    public static bool get_IsLogTraceOn();
    // 0x060001C4  slot 65535  RVA 0x04B41810
    public static void set_IsLogTraceOn(bool value);
    // 0x060001C5  slot 65535  RVA 0x04B418CC
    public static GameBase.Log.LogChannel get_LogChannel();
    // 0x060001C6  slot 65535  RVA 0x04B41930
    public static void set_LogChannel(GameBase.Log.LogChannel value);
    // 0x060001C7  slot 65535  RVA 0x04B419C4
    public static void SetLogChannelEnable(GameBase.Log.LogChannel channel, bool isEnable);
    // 0x060001C8  slot 65535  RVA 0x04B41AD4
    public static bool IsLogChannelEnable(GameBase.Log.LogChannel channel);
    // 0x060001C9  slot 65535  RVA 0x04B41B84
    public static bool get_PrintTimeFrame();
    // 0x060001CA  slot 65535  RVA 0x04B41BE8
    public static void set_PrintTimeFrame(bool value);
    // 0x060001CB  slot 65535  RVA 0x04B41C88
    private static void .cctor();
    // 0x060001CC  slot 65535  RVA 0x04B41F28
    public static void AddFileLogger();
    // 0x060001CD  slot 65535  RVA 0x04B41FD8
    public static void Trace(object log, GameBase.Log.LogChannel channel, System.Nullable<UnityEngine.Color> color, UnityEngine.Object context);
    // 0x060001CE  slot 65535  RVA 0x04B4245C
    public static void Debug(object log, GameBase.Log.LogChannel channel, System.Nullable<UnityEngine.Color> color, UnityEngine.Object context);
    // 0x060001CF  slot 65535  RVA 0x04B42514
    public static void Warning(object log, GameBase.Log.LogChannel channel, System.Nullable<UnityEngine.Color> color, UnityEngine.Object context);
    // 0x060001D0  slot 65535  RVA 0x04B425CC
    public static void Error(object log, GameBase.Log.LogChannel channel, System.Nullable<UnityEngine.Color> color, UnityEngine.Object context);
    // 0x060001D1  slot 65535  RVA 0x04B420CC
    private static void PrintLog(object log, LogType logType, GameBase.Log.LogChannel channel, System.Nullable<UnityEngine.Color> color, UnityEngine.Object context);
    // 0x060001D2  slot 65535  RVA 0x04B43988
    public static void Assert(bool condition, string message, GameBase.Log.LogChannel channel, System.Nullable<UnityEngine.Color> color, UnityEngine.Object context);
    // 0x060001D3  slot 65535  RVA 0x04B43A48
    private static void PrintAssert(bool condition, string message, GameBase.Log.LogChannel channel, System.Nullable<UnityEngine.Color> color, UnityEngine.Object context);
    // 0x060001D4  slot 65535  RVA 0x04B43DC4
    private static string LogChannel2Str(GameBase.Log.LogChannel logChannel);
    // 0x060001D5  slot 65535  RVA 0x04B42684
    private static string BuildLog(object message, LogType logType, System.Nullable<UnityEngine.Color> color, GameBase.Log.LogChannel logChannel);
    // 0x17000023
    public T LogTypeEnableFlag { get; set; }
    // 0x17000024
    public T IsLogTraceOn { get; set; }
    // 0x17000025
    public T LogChannel { get; set; }
    // 0x17000026
    public T PrintTimeFrame { get; set; }
  }
}

namespace GameBase.Log
{
  // token 0x02000070
  public interface ILogger
  {
    // 0x060001DC  slot 0  no body
    public virtual void Print(object log, LogType logType, UnityEngine.Object context);
    // 0x060001DD  slot 1  no body
    public virtual void Assert(string log, UnityEngine.Object context);
  }
}

namespace GameBase.Log
{
  // token 0x02000071
  internal class UnityLogger
  {
    // 0x060001DE  slot 4  RVA 0x04B49624
    public virtual sealed void Print(object log, LogType logType, UnityEngine.Object context);
    // 0x060001DF  slot 5  RVA 0x04B49754
    public virtual sealed void Assert(string log, UnityEngine.Object context);
    // 0x060001E0  slot 6  RVA 0x04B49758
    public virtual sealed void Dispose();
    // 0x060001E1  slot 65535  RVA 0x04B41F20
    public void .ctor();
  }
}

namespace GameBase.Log
{
  // token 0x02000072
  public class RollingFileLogger
  {
    // 0x040000D1
    long m_maxStringLength;
    // 0x040000D2
    GameBase.Log.FileLogger m_fileLogger;
    // 0x040000D3
    string LOGFilePath;
    // 0x060001E2  slot 65535  RVA 0x04B48298
    internal void .ctor(long maxStringLength);
    // 0x060001E3  slot 6  RVA 0x04B48358
    public virtual sealed void Dispose();
    // 0x060001E4  slot 65535  RVA 0x04B483CC
    private void Dispose(bool disposing);
    // 0x060001E5  slot 4  RVA 0x04B483F8
    public virtual sealed void Print(object log, LogType logType, UnityEngine.Object context);
    // 0x060001E6  slot 5  RVA 0x04B485D8
    public virtual sealed void Assert(string log, UnityEngine.Object context);
    // 0x060001E7  slot 65535  RVA 0x04B48428
    private void CheckLogMaxLength();
    // 0x060001E8  slot 65535  RVA 0x04B486B4
    private static void .cctor();
  }
}

namespace GameBase.Composite
{
  // token 0x02000073
  public sealed enum BaseComponentFlag
  {
    // 0x040000D4
    int value__;
  }
}

  // token 0x02000075
  private sealed class <>c__18`1
  {
    // 0x040000D9
    <K> <>9;
    // 0x040000DA
    System.Predicate<GameBase.Composite.BaseComponent> <>9__18_0;
    // 0x06000208  slot 65535  no body
    private static void .cctor();
    // 0x06000209  slot 65535  no body
    public void .ctor();
    // 0x0600020A  slot 65535  no body
    internal bool <GetChild>b__18_0(GameBase.Composite.BaseComponent component);
  }

  // token 0x02000076
  private sealed class <>c__26`1
  {
    // 0x040000DB
    <K> <>9;
    // 0x040000DC
    System.Predicate<GameBase.Composite.BaseComponent> <>9__26_0;
    // 0x0600020B  slot 65535  no body
    private static void .cctor();
    // 0x0600020C  slot 65535  no body
    public void .ctor();
    // 0x0600020D  slot 65535  no body
    internal bool <RemoveComponent>b__26_0(GameBase.Composite.BaseComponent component);
  }

namespace GameBase.Composite
{
  // token 0x02000074
  public interface BaseComponent
  {
    // 0x040000D5
    bool <IsDestroyed>k__BackingField;
    // 0x040000D6
    int m_flag;
    // 0x040000D7
    GameBase.Composite.BaseComponent parent;
    // 0x040000D8
    System.Collections.Generic.List<GameBase.Composite.BaseComponent> children;
    // 0x060001E9  slot 65535  RVA 0x04B3E390
    public bool get_IsDestroyed();
    // 0x060001EA  slot 65535  RVA 0x04B3E398
    protected void set_IsDestroyed(bool value);
    // 0x060001EB  slot 65535  RVA 0x04B3E3A4
    public int get_Flag();
    // 0x060001EC  slot 4  RVA 0x04B3E3AC
    public virtual string get_Name();
    // 0x060001ED  slot 3  RVA 0x04B3E3D4
    public virtual string ToString();
    // 0x060001EE  slot 5  RVA 0x04B3E3E0
    internal abstract void Init();
    // 0x060001EF  slot 6  RVA 0x04B3E3EC
    protected virtual void OnInitialized();
    // 0x060001F0  slot 65535  no body
    internal K AddChild();
    // 0x060001F1  slot 65535  RVA 0x04B3E3F0
    internal GameBase.Composite.BaseComponent AddChild(System.Type type);
    // 0x060001F2  slot 65535  RVA 0x04B3E5D4
    internal GameBase.Composite.BaseComponent AddChild(GameBase.Composite.BaseComponent component);
    // 0x060001F3  slot 65535  RVA 0x04B3E6A0
    internal void RemoveChild(GameBase.Composite.BaseComponent child);
    // 0x060001F4  slot 65535  no body
    internal K GetChild();
    // 0x060001F5  slot 65535  RVA 0x04B3E718
    public void ChangeParent(GameBase.Composite.BaseComponent newParent);
    // 0x060001F6  slot 65535  RVA 0x04B3E76C
    public void DestroySelf();
    // 0x060001F7  slot 65535  RVA 0x04B3E9E0
    internal void Dispose();
    // 0x060001F8  slot 7  RVA 0x04B3E9EC
    protected virtual void OnDispose();
    // 0x060001F9  slot 65535  RVA 0x04B3E9F0
    private bool CheckAvailable();
    // 0x060001FA  slot 65535  no body
    public K AddComponent();
    // 0x060001FB  slot 65535  RVA 0x04B3EAC0
    public GameBase.Composite.BaseComponent AddComponent(System.Type type);
    // 0x060001FC  slot 65535  no body
    public void RemoveComponent();
    // 0x060001FD  slot 65535  no body
    public K GetComponent();
    // 0x060001FE  slot 65535  RVA 0x04B3E8D8
    public static void Destroy(GameBase.Composite.BaseComponent comp);
    // 0x060001FF  slot 65535  RVA 0x04B3EB00
    public static bool op_Implicit(GameBase.Composite.BaseComponent comp);
    // 0x06000200  slot 65535  no body
    public K GetOrAddComponent();
    // 0x06000201  slot 65535  no body
    public void RefreshComponentExist(T comp, bool isActive);
    // 0x06000202  slot 65535  no body
    public void RefreshComponentExist(T comp, bool isActive, bool isCreateNew);
    // 0x06000203  slot 65535  no body
    protected void AddMessage(MessageDelegate<T> action);
    // 0x06000204  slot 65535  no body
    protected void RemoveMessage();
    // 0x06000205  slot 65535  no body
    protected void AddMessageLocal(MessageCenter messageCenter, MessageDelegate<T> action);
    // 0x06000206  slot 65535  no body
    protected void RemoveMessageLocal();
    // 0x06000207  slot 65535  RVA 0x04B3EB14
    protected void .ctor();
    // 0x17000027
    public T IsDestroyed { get; set; }
    // 0x17000028
    public T Flag { get; set; }
    // 0x17000029
    public T Name { get; set; }
  }
}

namespace GameBase.Composite
{
  // token 0x02000077
  public interface BaseComponent`1 : GameBase.Composite.BaseComponent
  {
    // 0x040000DD
    TParent <Parent>k__BackingField;
    // 0x0600020E  slot 65535  no body
    protected TParent get_Parent();
    // 0x0600020F  slot 65535  no body
    private void set_Parent(TParent value);
    // 0x06000210  slot 5  no body
    internal abstract void Init();
    // 0x06000211  slot 65535  no body
    protected void .ctor();
    // 0x1700002A
    public T Parent { get; set; }
  }
}

namespace GameBase.Composite
{
  // token 0x02000078
  public interface BaseComponentInstance`1 : GameBase.Composite.BaseComponent
  {
    // 0x040000DE
    TInterface Instance;
    // 0x06000212  slot 5  no body
    internal abstract void Init();
    // 0x06000213  slot 65535  no body
    protected void .ctor();
  }
}

namespace GameBase.Composite
{
  // token 0x02000079
  public class CompositeConfigAttribute : GameBase.Reflection.BaseAttribute
  {
    // 0x040000DF
    bool <UseObjPool>k__BackingField;
    // 0x040000E0
    int <PoolMaxCapacity>k__BackingField;
    // 0x040000E1
    int <PoolDefaultCount>k__BackingField;
    // 0x06000214  slot 65535  RVA 0x04B3EB58
    public bool get_UseObjPool();
    // 0x06000215  slot 65535  RVA 0x04B3EB60
    public int get_PoolMaxCapacity();
    // 0x06000216  slot 65535  RVA 0x04B3EB68
    public int get_PoolDefaultCount();
    // 0x06000217  slot 65535  RVA 0x04B3EB70
    public void .ctor(bool useObjPool, int poolMaxCapacity, int poolDefaultCount);
    // 0x1700002B
    public T UseObjPool { get; set; }
    // 0x1700002C
    public T PoolMaxCapacity { get; set; }
    // 0x1700002D
    public T PoolDefaultCount { get; set; }
  }
}

namespace GameBase.Composite
{
  // token 0x0200007A
  internal class CompositeClassPoolInfo
  {
    // 0x040000E2
    GameBase.ObjectPool.ObjectPool<GameBase.Composite.BaseComponent> componentPool;
    // 0x040000E3
    bool usePool;
    // 0x06000218  slot 65535  RVA 0x04B3EB50
    public void .ctor();
  }
}

namespace GameBase.Composite
{
  // token 0x0200007B
  public sealed interface CompositeFactory
  {
    // 0x040000E4
    System.Collections.Generic.Dictionary<System.Type, GameBase.Composite.CompositeClassPoolInfo> s_poolInfoTable;
    // 0x06000219  slot 65535  RVA 0x04B3EBB4
    private static void .cctor();
    // 0x0600021A  slot 65535  no body
    public static T CreateComponent(GameBase.Composite.BaseComponent parent);
    // 0x0600021B  slot 65535  RVA 0x04B3E47C
    public static GameBase.Composite.BaseComponent CreateComponent(System.Type type, GameBase.Composite.BaseComponent parent);
    // 0x0600021C  slot 65535  RVA 0x04B3E8EC
    internal static void Destroy(GameBase.Composite.BaseComponent component);
  }
}

namespace GameBase.Composite
{
  // token 0x0200007C
  public class MessageListenerSetComp : GameBase.Composite.BaseComponent
  {
    // 0x040000E5
    MessageCollection messageCollection;
    // 0x0600021D  slot 65535  no body
    internal void Add(MessageDelegate<T> action);
    // 0x0600021E  slot 65535  no body
    internal void Remove();
    // 0x0600021F  slot 8  RVA 0x04B44AD4
    public virtual sealed void OnReturn();
    // 0x06000220  slot 7  RVA 0x04B44AEC
    protected virtual void OnDispose();
    // 0x06000221  slot 65535  RVA 0x04B44B04
    public void .ctor();
  }
}