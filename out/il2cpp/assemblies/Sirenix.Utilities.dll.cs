// Sirenix.Utilities.dll (137 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace Sirenix.Utilities
{
  // token 0x02000002
  public sealed interface ColorExtensions
  {
    // 0x04000001
    char[] trimRGBStart;
    // 0x06000001  slot 65535  RVA 0x04751264
    public static UnityEngine.Color Lerp(UnityEngine.Color[] colors, float t);
    // 0x06000002  slot 65535  RVA 0x04751338
    public static UnityEngine.Color MoveTowards(UnityEngine.Color from, UnityEngine.Color to, float maxDelta);
    // 0x06000003  slot 65535  RVA 0x047513EC
    public static bool TryParseString(string colorStr, UnityEngine.Color color);
    // 0x06000004  slot 65535  RVA 0x04751834
    public static string ToCSharpColor(UnityEngine.Color color);
    // 0x06000005  slot 65535  RVA 0x04751C18
    public static UnityEngine.Color Pow(UnityEngine.Color color, float factor);
    // 0x06000006  slot 65535  RVA 0x04751C98
    public static UnityEngine.Color NormalizeRGB(UnityEngine.Color color);
    // 0x06000007  slot 65535  RVA 0x04751AE4
    private static string TrimFloat(float value);
    // 0x06000008  slot 65535  RVA 0x04751CD4
    private static void .cctor();
  }
}

  // token 0x02000004
  private sealed class <>c__DisplayClass0_0`1
  {
    // 0x04000002
    bool hasValue;
    // 0x04000003
    TResult value;
    // 0x04000004
    System.Func<TResult> getValue;
    // 0x0600000B  slot 65535  no body
    public void .ctor();
    // 0x0600000C  slot 65535  no body
    internal TResult <Memoize>b__0();
  }

  // token 0x02000005
  private sealed class <>c__DisplayClass1_0`2
  {
    // 0x04000005
    System.Collections.Generic.Dictionary<T, TResult> dic;
    // 0x04000006
    System.Func<T, TResult> func;
    // 0x0600000D  slot 65535  no body
    public void .ctor();
    // 0x0600000E  slot 65535  no body
    internal TResult <Memoize>b__0(T n);
  }

namespace Sirenix.Utilities
{
  // token 0x02000003
  public sealed interface DelegateExtensions
  {
    // 0x06000009  slot 65535  no body
    public static System.Func<TResult> Memoize(System.Func<TResult> getValue);
    // 0x0600000A  slot 65535  no body
    public static System.Func<T, TResult> Memoize(System.Func<T, TResult> func);
  }
}

namespace Sirenix.Utilities
{
  // token 0x02000006
  public sealed interface FieldInfoExtensions
  {
    // 0x0600000F  slot 65535  RVA 0x04756468
    public static bool IsAliasField(System.Reflection.FieldInfo fieldInfo);
    // 0x06000010  slot 65535  RVA 0x04755270
    public static System.Reflection.FieldInfo DeAliasField(System.Reflection.FieldInfo fieldInfo, bool throwOnNotAliased);
  }
}

  // token 0x02000008
  public sealed struct ListIterator`1
  {
    // 0x04000007
    bool isNull;
    // 0x04000008
    System.Collections.Generic.List<T> list;
    // 0x04000009
    Enumerator<T> enumerator;
    // 0x06000015  slot 65535  no body
    public void .ctor(System.Collections.Generic.List<T> list);
    // 0x06000016  slot 65535  no body
    public ListIterator<T> GetEnumerator();
    // 0x06000017  slot 65535  no body
    public T get_Current();
    // 0x06000018  slot 65535  no body
    public bool MoveNext();
    // 0x06000019  slot 4  no body
    public virtual sealed void Dispose();
    // 0x17000001
    public T Current { get; set; }
  }

  // token 0x02000009
  public sealed struct HashsetIterator`1
  {
    // 0x0400000A
    bool isNull;
    // 0x0400000B
    System.Collections.Generic.HashSet<T> hashset;
    // 0x0400000C
    Enumerator<T> enumerator;
    // 0x0600001A  slot 65535  no body
    public void .ctor(System.Collections.Generic.HashSet<T> hashset);
    // 0x0600001B  slot 65535  no body
    public HashsetIterator<T> GetEnumerator();
    // 0x0600001C  slot 65535  no body
    public T get_Current();
    // 0x0600001D  slot 65535  no body
    public bool MoveNext();
    // 0x0600001E  slot 4  no body
    public virtual sealed void Dispose();
    // 0x17000002
    public T Current { get; set; }
  }

  // token 0x0200000A
  public sealed struct DictionaryIterator`2
  {
    // 0x0400000D
    System.Collections.Generic.Dictionary<T1, T2> dictionary;
    // 0x0400000E
    Enumerator<T1, T2> enumerator;
    // 0x0400000F
    bool isNull;
    // 0x0600001F  slot 65535  no body
    public void .ctor(System.Collections.Generic.Dictionary<T1, T2> dictionary);
    // 0x06000020  slot 65535  no body
    public DictionaryIterator<T1, T2> GetEnumerator();
    // 0x06000021  slot 65535  no body
    public System.Collections.Generic.KeyValuePair<T1, T2> get_Current();
    // 0x06000022  slot 65535  no body
    public bool MoveNext();
    // 0x06000023  slot 4  no body
    public virtual sealed void Dispose();
    // 0x17000003
    public T Current { get; set; }
  }

  // token 0x0200000B
  public sealed struct DictionaryValueIterator`2
  {
    // 0x04000010
    System.Collections.Generic.Dictionary<T1, T2> dictionary;
    // 0x04000011
    Enumerator<T1, T2> enumerator;
    // 0x04000012
    bool isNull;
    // 0x06000024  slot 65535  no body
    public void .ctor(System.Collections.Generic.Dictionary<T1, T2> dictionary);
    // 0x06000025  slot 65535  no body
    public DictionaryValueIterator<T1, T2> GetEnumerator();
    // 0x06000026  slot 65535  no body
    public T2 get_Current();
    // 0x06000027  slot 65535  no body
    public bool MoveNext();
    // 0x06000028  slot 4  no body
    public virtual sealed void Dispose();
    // 0x17000004
    public T Current { get; set; }
  }

namespace Sirenix.Utilities
{
  // token 0x02000007
  public sealed interface GarbageFreeIterators
  {
    // 0x06000011  slot 65535  no body
    public static ListIterator<T> GFIterator(System.Collections.Generic.List<T> list);
    // 0x06000012  slot 65535  no body
    public static DictionaryIterator<T1, T2> GFIterator(System.Collections.Generic.Dictionary<T1, T2> dictionary);
    // 0x06000013  slot 65535  no body
    public static DictionaryValueIterator<T1, T2> GFValueIterator(System.Collections.Generic.Dictionary<T1, T2> dictionary);
    // 0x06000014  slot 65535  no body
    public static HashsetIterator<T> GFIterator(System.Collections.Generic.HashSet<T> hashset);
  }
}

  // token 0x0200000D
  private sealed class <AppendIf>d__20`1
  {
    // 0x04000013
    int <>1__state;
    // 0x04000014
    T <>2__current;
    // 0x04000015
    int <>l__initialThreadId;
    // 0x04000016
    System.Collections.Generic.IEnumerable<T> source;
    // 0x04000017
    System.Collections.Generic.IEnumerable<T> <>3__source;
    // 0x04000018
    bool condition;
    // 0x04000019
    bool <>3__condition;
    // 0x0400001A
    System.Func<T> append;
    // 0x0400001B
    System.Func<T> <>3__append;
    // 0x0400001C
    System.Collections.Generic.IEnumerator<T> <>7__wrap1;
    // 0x0600004A  slot 65535  no body
    public void .ctor(int <>1__state);
    // 0x0600004B  slot 7  no body
    private virtual sealed void System.IDisposable.Dispose();
    // 0x0600004C  slot 8  no body
    private virtual sealed bool MoveNext();
    // 0x0600004D  slot 65535  no body
    private void <>m__Finally1();
    // 0x0600004E  slot 6  no body
    private virtual sealed T System.Collections.Generic.IEnumerator<T>.get_Current();
    // 0x0600004F  slot 10  no body
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000050  slot 9  no body
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x06000051  slot 4  no body
    private virtual sealed System.Collections.Generic.IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator();
    // 0x06000052  slot 5  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x17000005
    public T System.Collections.Generic.IEnumerator<T>.Current { get; set; }
    // 0x17000006
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x0200000E
  private sealed class <AppendIf>d__21`1
  {
    // 0x0400001D
    int <>1__state;
    // 0x0400001E
    T <>2__current;
    // 0x0400001F
    int <>l__initialThreadId;
    // 0x04000020
    System.Collections.Generic.IEnumerable<T> source;
    // 0x04000021
    System.Collections.Generic.IEnumerable<T> <>3__source;
    // 0x04000022
    bool condition;
    // 0x04000023
    bool <>3__condition;
    // 0x04000024
    T append;
    // 0x04000025
    T <>3__append;
    // 0x04000026
    System.Collections.Generic.IEnumerator<T> <>7__wrap1;
    // 0x06000053  slot 65535  no body
    public void .ctor(int <>1__state);
    // 0x06000054  slot 7  no body
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000055  slot 8  no body
    private virtual sealed bool MoveNext();
    // 0x06000056  slot 65535  no body
    private void <>m__Finally1();
    // 0x06000057  slot 6  no body
    private virtual sealed T System.Collections.Generic.IEnumerator<T>.get_Current();
    // 0x06000058  slot 10  no body
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000059  slot 9  no body
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x0600005A  slot 4  no body
    private virtual sealed System.Collections.Generic.IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator();
    // 0x0600005B  slot 5  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x17000007
    public T System.Collections.Generic.IEnumerator<T>.Current { get; set; }
    // 0x17000008
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x0200000F
  private sealed class <AppendIf>d__22`1
  {
    // 0x04000027
    int <>1__state;
    // 0x04000028
    T <>2__current;
    // 0x04000029
    int <>l__initialThreadId;
    // 0x0400002A
    System.Collections.Generic.IEnumerable<T> source;
    // 0x0400002B
    System.Collections.Generic.IEnumerable<T> <>3__source;
    // 0x0400002C
    bool condition;
    // 0x0400002D
    bool <>3__condition;
    // 0x0400002E
    System.Collections.Generic.IEnumerable<T> append;
    // 0x0400002F
    System.Collections.Generic.IEnumerable<T> <>3__append;
    // 0x04000030
    System.Collections.Generic.IEnumerator<T> <>7__wrap1;
    // 0x0600005C  slot 65535  no body
    public void .ctor(int <>1__state);
    // 0x0600005D  slot 7  no body
    private virtual sealed void System.IDisposable.Dispose();
    // 0x0600005E  slot 8  no body
    private virtual sealed bool MoveNext();
    // 0x0600005F  slot 65535  no body
    private void <>m__Finally1();
    // 0x06000060  slot 65535  no body
    private void <>m__Finally2();
    // 0x06000061  slot 6  no body
    private virtual sealed T System.Collections.Generic.IEnumerator<T>.get_Current();
    // 0x06000062  slot 10  no body
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000063  slot 9  no body
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x06000064  slot 4  no body
    private virtual sealed System.Collections.Generic.IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator();
    // 0x06000065  slot 5  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x17000009
    public T System.Collections.Generic.IEnumerator<T>.Current { get; set; }
    // 0x1700000A
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x02000010
  private sealed class <AppendIf>d__23`1
  {
    // 0x04000031
    int <>1__state;
    // 0x04000032
    T <>2__current;
    // 0x04000033
    int <>l__initialThreadId;
    // 0x04000034
    System.Collections.Generic.IEnumerable<T> source;
    // 0x04000035
    System.Collections.Generic.IEnumerable<T> <>3__source;
    // 0x04000036
    System.Func<bool> condition;
    // 0x04000037
    System.Func<bool> <>3__condition;
    // 0x04000038
    System.Func<T> append;
    // 0x04000039
    System.Func<T> <>3__append;
    // 0x0400003A
    System.Collections.Generic.IEnumerator<T> <>7__wrap1;
    // 0x06000066  slot 65535  no body
    public void .ctor(int <>1__state);
    // 0x06000067  slot 7  no body
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000068  slot 8  no body
    private virtual sealed bool MoveNext();
    // 0x06000069  slot 65535  no body
    private void <>m__Finally1();
    // 0x0600006A  slot 6  no body
    private virtual sealed T System.Collections.Generic.IEnumerator<T>.get_Current();
    // 0x0600006B  slot 10  no body
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x0600006C  slot 9  no body
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x0600006D  slot 4  no body
    private virtual sealed System.Collections.Generic.IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator();
    // 0x0600006E  slot 5  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x1700000B
    public T System.Collections.Generic.IEnumerator<T>.Current { get; set; }
    // 0x1700000C
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x02000011
  private sealed class <AppendIf>d__24`1
  {
    // 0x0400003B
    int <>1__state;
    // 0x0400003C
    T <>2__current;
    // 0x0400003D
    int <>l__initialThreadId;
    // 0x0400003E
    System.Collections.Generic.IEnumerable<T> source;
    // 0x0400003F
    System.Collections.Generic.IEnumerable<T> <>3__source;
    // 0x04000040
    System.Func<bool> condition;
    // 0x04000041
    System.Func<bool> <>3__condition;
    // 0x04000042
    T append;
    // 0x04000043
    T <>3__append;
    // 0x04000044
    System.Collections.Generic.IEnumerator<T> <>7__wrap1;
    // 0x0600006F  slot 65535  no body
    public void .ctor(int <>1__state);
    // 0x06000070  slot 7  no body
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000071  slot 8  no body
    private virtual sealed bool MoveNext();
    // 0x06000072  slot 65535  no body
    private void <>m__Finally1();
    // 0x06000073  slot 6  no body
    private virtual sealed T System.Collections.Generic.IEnumerator<T>.get_Current();
    // 0x06000074  slot 10  no body
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000075  slot 9  no body
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x06000076  slot 4  no body
    private virtual sealed System.Collections.Generic.IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator();
    // 0x06000077  slot 5  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x1700000D
    public T System.Collections.Generic.IEnumerator<T>.Current { get; set; }
    // 0x1700000E
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x02000012
  private sealed class <AppendIf>d__25`1
  {
    // 0x04000045
    int <>1__state;
    // 0x04000046
    T <>2__current;
    // 0x04000047
    int <>l__initialThreadId;
    // 0x04000048
    System.Collections.Generic.IEnumerable<T> source;
    // 0x04000049
    System.Collections.Generic.IEnumerable<T> <>3__source;
    // 0x0400004A
    System.Func<bool> condition;
    // 0x0400004B
    System.Func<bool> <>3__condition;
    // 0x0400004C
    System.Collections.Generic.IEnumerable<T> append;
    // 0x0400004D
    System.Collections.Generic.IEnumerable<T> <>3__append;
    // 0x0400004E
    System.Collections.Generic.IEnumerator<T> <>7__wrap1;
    // 0x06000078  slot 65535  no body
    public void .ctor(int <>1__state);
    // 0x06000079  slot 7  no body
    private virtual sealed void System.IDisposable.Dispose();
    // 0x0600007A  slot 8  no body
    private virtual sealed bool MoveNext();
    // 0x0600007B  slot 65535  no body
    private void <>m__Finally1();
    // 0x0600007C  slot 65535  no body
    private void <>m__Finally2();
    // 0x0600007D  slot 6  no body
    private virtual sealed T System.Collections.Generic.IEnumerator<T>.get_Current();
    // 0x0600007E  slot 10  no body
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x0600007F  slot 9  no body
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x06000080  slot 4  no body
    private virtual sealed System.Collections.Generic.IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator();
    // 0x06000081  slot 5  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x1700000F
    public T System.Collections.Generic.IEnumerator<T>.Current { get; set; }
    // 0x17000010
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x02000013
  private sealed class <AppendWith>d__17`1
  {
    // 0x0400004F
    int <>1__state;
    // 0x04000050
    T <>2__current;
    // 0x04000051
    int <>l__initialThreadId;
    // 0x04000052
    System.Collections.Generic.IEnumerable<T> source;
    // 0x04000053
    System.Collections.Generic.IEnumerable<T> <>3__source;
    // 0x04000054
    System.Func<T> append;
    // 0x04000055
    System.Func<T> <>3__append;
    // 0x04000056
    System.Collections.Generic.IEnumerator<T> <>7__wrap1;
    // 0x06000082  slot 65535  no body
    public void .ctor(int <>1__state);
    // 0x06000083  slot 7  no body
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000084  slot 8  no body
    private virtual sealed bool MoveNext();
    // 0x06000085  slot 65535  no body
    private void <>m__Finally1();
    // 0x06000086  slot 6  no body
    private virtual sealed T System.Collections.Generic.IEnumerator<T>.get_Current();
    // 0x06000087  slot 10  no body
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000088  slot 9  no body
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x06000089  slot 4  no body
    private virtual sealed System.Collections.Generic.IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator();
    // 0x0600008A  slot 5  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x17000011
    public T System.Collections.Generic.IEnumerator<T>.Current { get; set; }
    // 0x17000012
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x02000014
  private sealed class <AppendWith>d__18`1
  {
    // 0x04000057
    int <>1__state;
    // 0x04000058
    T <>2__current;
    // 0x04000059
    int <>l__initialThreadId;
    // 0x0400005A
    System.Collections.Generic.IEnumerable<T> source;
    // 0x0400005B
    System.Collections.Generic.IEnumerable<T> <>3__source;
    // 0x0400005C
    T append;
    // 0x0400005D
    T <>3__append;
    // 0x0400005E
    System.Collections.Generic.IEnumerator<T> <>7__wrap1;
    // 0x0600008B  slot 65535  no body
    public void .ctor(int <>1__state);
    // 0x0600008C  slot 7  no body
    private virtual sealed void System.IDisposable.Dispose();
    // 0x0600008D  slot 8  no body
    private virtual sealed bool MoveNext();
    // 0x0600008E  slot 65535  no body
    private void <>m__Finally1();
    // 0x0600008F  slot 6  no body
    private virtual sealed T System.Collections.Generic.IEnumerator<T>.get_Current();
    // 0x06000090  slot 10  no body
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000091  slot 9  no body
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x06000092  slot 4  no body
    private virtual sealed System.Collections.Generic.IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator();
    // 0x06000093  slot 5  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x17000013
    public T System.Collections.Generic.IEnumerator<T>.Current { get; set; }
    // 0x17000014
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x02000015
  private sealed class <AppendWith>d__19`1
  {
    // 0x0400005F
    int <>1__state;
    // 0x04000060
    T <>2__current;
    // 0x04000061
    int <>l__initialThreadId;
    // 0x04000062
    System.Collections.Generic.IEnumerable<T> source;
    // 0x04000063
    System.Collections.Generic.IEnumerable<T> <>3__source;
    // 0x04000064
    System.Collections.Generic.IEnumerable<T> append;
    // 0x04000065
    System.Collections.Generic.IEnumerable<T> <>3__append;
    // 0x04000066
    System.Collections.Generic.IEnumerator<T> <>7__wrap1;
    // 0x06000094  slot 65535  no body
    public void .ctor(int <>1__state);
    // 0x06000095  slot 7  no body
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000096  slot 8  no body
    private virtual sealed bool MoveNext();
    // 0x06000097  slot 65535  no body
    private void <>m__Finally1();
    // 0x06000098  slot 65535  no body
    private void <>m__Finally2();
    // 0x06000099  slot 6  no body
    private virtual sealed T System.Collections.Generic.IEnumerator<T>.get_Current();
    // 0x0600009A  slot 10  no body
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x0600009B  slot 9  no body
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x0600009C  slot 4  no body
    private virtual sealed System.Collections.Generic.IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator();
    // 0x0600009D  slot 5  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x17000015
    public T System.Collections.Generic.IEnumerator<T>.Current { get; set; }
    // 0x17000016
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x02000016
  private sealed class <Convert>d__3`1
  {
    // 0x04000067
    int <>1__state;
    // 0x04000068
    T <>2__current;
    // 0x04000069
    int <>l__initialThreadId;
    // 0x0400006A
    System.Collections.IEnumerable source;
    // 0x0400006B
    System.Collections.IEnumerable <>3__source;
    // 0x0400006C
    System.Func<object, T> converter;
    // 0x0400006D
    System.Func<object, T> <>3__converter;
    // 0x0400006E
    System.Collections.IEnumerator <>7__wrap1;
    // 0x0600009E  slot 65535  no body
    public void .ctor(int <>1__state);
    // 0x0600009F  slot 7  no body
    private virtual sealed void System.IDisposable.Dispose();
    // 0x060000A0  slot 8  no body
    private virtual sealed bool MoveNext();
    // 0x060000A1  slot 65535  no body
    private void <>m__Finally1();
    // 0x060000A2  slot 6  no body
    private virtual sealed T System.Collections.Generic.IEnumerator<T>.get_Current();
    // 0x060000A3  slot 10  no body
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060000A4  slot 9  no body
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x060000A5  slot 4  no body
    private virtual sealed System.Collections.Generic.IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator();
    // 0x060000A6  slot 5  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x17000017
    public T System.Collections.Generic.IEnumerator<T>.Current { get; set; }
    // 0x17000018
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x02000017
  private sealed class <Examine>d__0`1
  {
    // 0x0400006F
    int <>1__state;
    // 0x04000070
    T <>2__current;
    // 0x04000071
    int <>l__initialThreadId;
    // 0x04000072
    System.Collections.Generic.IEnumerable<T> source;
    // 0x04000073
    System.Collections.Generic.IEnumerable<T> <>3__source;
    // 0x04000074
    System.Action<T> action;
    // 0x04000075
    System.Action<T> <>3__action;
    // 0x04000076
    System.Collections.Generic.IEnumerator<T> <>7__wrap1;
    // 0x060000A7  slot 65535  no body
    public void .ctor(int <>1__state);
    // 0x060000A8  slot 7  no body
    private virtual sealed void System.IDisposable.Dispose();
    // 0x060000A9  slot 8  no body
    private virtual sealed bool MoveNext();
    // 0x060000AA  slot 65535  no body
    private void <>m__Finally1();
    // 0x060000AB  slot 6  no body
    private virtual sealed T System.Collections.Generic.IEnumerator<T>.get_Current();
    // 0x060000AC  slot 10  no body
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060000AD  slot 9  no body
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x060000AE  slot 4  no body
    private virtual sealed System.Collections.Generic.IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator();
    // 0x060000AF  slot 5  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x17000019
    public T System.Collections.Generic.IEnumerator<T>.Current { get; set; }
    // 0x1700001A
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x02000018
  private sealed class <FilterCast>d__26`1
  {
    // 0x04000077
    int <>1__state;
    // 0x04000078
    T <>2__current;
    // 0x04000079
    int <>l__initialThreadId;
    // 0x0400007A
    System.Collections.IEnumerable source;
    // 0x0400007B
    System.Collections.IEnumerable <>3__source;
    // 0x0400007C
    System.Collections.IEnumerator <>7__wrap1;
    // 0x060000B0  slot 65535  no body
    public void .ctor(int <>1__state);
    // 0x060000B1  slot 7  no body
    private virtual sealed void System.IDisposable.Dispose();
    // 0x060000B2  slot 8  no body
    private virtual sealed bool MoveNext();
    // 0x060000B3  slot 65535  no body
    private void <>m__Finally1();
    // 0x060000B4  slot 6  no body
    private virtual sealed T System.Collections.Generic.IEnumerator<T>.get_Current();
    // 0x060000B5  slot 10  no body
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060000B6  slot 9  no body
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x060000B7  slot 4  no body
    private virtual sealed System.Collections.Generic.IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator();
    // 0x060000B8  slot 5  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x1700001B
    public T System.Collections.Generic.IEnumerator<T>.Current { get; set; }
    // 0x1700001C
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x02000019
  private sealed class <PrependIf>d__10`1
  {
    // 0x0400007D
    int <>1__state;
    // 0x0400007E
    T <>2__current;
    // 0x0400007F
    int <>l__initialThreadId;
    // 0x04000080
    bool condition;
    // 0x04000081
    bool <>3__condition;
    // 0x04000082
    System.Collections.Generic.IEnumerable<T> prepend;
    // 0x04000083
    System.Collections.Generic.IEnumerable<T> <>3__prepend;
    // 0x04000084
    System.Collections.Generic.IEnumerable<T> source;
    // 0x04000085
    System.Collections.Generic.IEnumerable<T> <>3__source;
    // 0x04000086
    System.Collections.Generic.IEnumerator<T> <>7__wrap1;
    // 0x060000B9  slot 65535  no body
    public void .ctor(int <>1__state);
    // 0x060000BA  slot 7  no body
    private virtual sealed void System.IDisposable.Dispose();
    // 0x060000BB  slot 8  no body
    private virtual sealed bool MoveNext();
    // 0x060000BC  slot 65535  no body
    private void <>m__Finally1();
    // 0x060000BD  slot 65535  no body
    private void <>m__Finally2();
    // 0x060000BE  slot 6  no body
    private virtual sealed T System.Collections.Generic.IEnumerator<T>.get_Current();
    // 0x060000BF  slot 10  no body
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060000C0  slot 9  no body
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x060000C1  slot 4  no body
    private virtual sealed System.Collections.Generic.IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator();
    // 0x060000C2  slot 5  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x1700001D
    public T System.Collections.Generic.IEnumerator<T>.Current { get; set; }
    // 0x1700001E
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x0200001A
  private sealed class <PrependIf>d__11`1
  {
    // 0x04000087
    int <>1__state;
    // 0x04000088
    T <>2__current;
    // 0x04000089
    int <>l__initialThreadId;
    // 0x0400008A
    System.Func<bool> condition;
    // 0x0400008B
    System.Func<bool> <>3__condition;
    // 0x0400008C
    System.Func<T> prepend;
    // 0x0400008D
    System.Func<T> <>3__prepend;
    // 0x0400008E
    System.Collections.Generic.IEnumerable<T> source;
    // 0x0400008F
    System.Collections.Generic.IEnumerable<T> <>3__source;
    // 0x04000090
    System.Collections.Generic.IEnumerator<T> <>7__wrap1;
    // 0x060000C3  slot 65535  no body
    public void .ctor(int <>1__state);
    // 0x060000C4  slot 7  no body
    private virtual sealed void System.IDisposable.Dispose();
    // 0x060000C5  slot 8  no body
    private virtual sealed bool MoveNext();
    // 0x060000C6  slot 65535  no body
    private void <>m__Finally1();
    // 0x060000C7  slot 6  no body
    private virtual sealed T System.Collections.Generic.IEnumerator<T>.get_Current();
    // 0x060000C8  slot 10  no body
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060000C9  slot 9  no body
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x060000CA  slot 4  no body
    private virtual sealed System.Collections.Generic.IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator();
    // 0x060000CB  slot 5  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x1700001F
    public T System.Collections.Generic.IEnumerator<T>.Current { get; set; }
    // 0x17000020
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x0200001B
  private sealed class <PrependIf>d__12`1
  {
    // 0x04000091
    int <>1__state;
    // 0x04000092
    T <>2__current;
    // 0x04000093
    int <>l__initialThreadId;
    // 0x04000094
    System.Func<bool> condition;
    // 0x04000095
    System.Func<bool> <>3__condition;
    // 0x04000096
    T prepend;
    // 0x04000097
    T <>3__prepend;
    // 0x04000098
    System.Collections.Generic.IEnumerable<T> source;
    // 0x04000099
    System.Collections.Generic.IEnumerable<T> <>3__source;
    // 0x0400009A
    System.Collections.Generic.IEnumerator<T> <>7__wrap1;
    // 0x060000CC  slot 65535  no body
    public void .ctor(int <>1__state);
    // 0x060000CD  slot 7  no body
    private virtual sealed void System.IDisposable.Dispose();
    // 0x060000CE  slot 8  no body
    private virtual sealed bool MoveNext();
    // 0x060000CF  slot 65535  no body
    private void <>m__Finally1();
    // 0x060000D0  slot 6  no body
    private virtual sealed T System.Collections.Generic.IEnumerator<T>.get_Current();
    // 0x060000D1  slot 10  no body
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060000D2  slot 9  no body
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x060000D3  slot 4  no body
    private virtual sealed System.Collections.Generic.IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator();
    // 0x060000D4  slot 5  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x17000021
    public T System.Collections.Generic.IEnumerator<T>.Current { get; set; }
    // 0x17000022
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x0200001C
  private sealed class <PrependIf>d__13`1
  {
    // 0x0400009B
    int <>1__state;
    // 0x0400009C
    T <>2__current;
    // 0x0400009D
    int <>l__initialThreadId;
    // 0x0400009E
    System.Func<bool> condition;
    // 0x0400009F
    System.Func<bool> <>3__condition;
    // 0x040000A0
    System.Collections.Generic.IEnumerable<T> prepend;
    // 0x040000A1
    System.Collections.Generic.IEnumerable<T> <>3__prepend;
    // 0x040000A2
    System.Collections.Generic.IEnumerable<T> source;
    // 0x040000A3
    System.Collections.Generic.IEnumerable<T> <>3__source;
    // 0x040000A4
    System.Collections.Generic.IEnumerator<T> <>7__wrap1;
    // 0x060000D5  slot 65535  no body
    public void .ctor(int <>1__state);
    // 0x060000D6  slot 7  no body
    private virtual sealed void System.IDisposable.Dispose();
    // 0x060000D7  slot 8  no body
    private virtual sealed bool MoveNext();
    // 0x060000D8  slot 65535  no body
    private void <>m__Finally1();
    // 0x060000D9  slot 65535  no body
    private void <>m__Finally2();
    // 0x060000DA  slot 6  no body
    private virtual sealed T System.Collections.Generic.IEnumerator<T>.get_Current();
    // 0x060000DB  slot 10  no body
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060000DC  slot 9  no body
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x060000DD  slot 4  no body
    private virtual sealed System.Collections.Generic.IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator();
    // 0x060000DE  slot 5  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x17000023
    public T System.Collections.Generic.IEnumerator<T>.Current { get; set; }
    // 0x17000024
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x0200001D
  private sealed class <PrependIf>d__14`1
  {
    // 0x040000A5
    int <>1__state;
    // 0x040000A6
    T <>2__current;
    // 0x040000A7
    int <>l__initialThreadId;
    // 0x040000A8
    System.Func<System.Collections.Generic.IEnumerable<T>, bool> condition;
    // 0x040000A9
    System.Func<System.Collections.Generic.IEnumerable<T>, bool> <>3__condition;
    // 0x040000AA
    System.Collections.Generic.IEnumerable<T> source;
    // 0x040000AB
    System.Collections.Generic.IEnumerable<T> <>3__source;
    // 0x040000AC
    System.Func<T> prepend;
    // 0x040000AD
    System.Func<T> <>3__prepend;
    // 0x040000AE
    System.Collections.Generic.IEnumerator<T> <>7__wrap1;
    // 0x060000DF  slot 65535  no body
    public void .ctor(int <>1__state);
    // 0x060000E0  slot 7  no body
    private virtual sealed void System.IDisposable.Dispose();
    // 0x060000E1  slot 8  no body
    private virtual sealed bool MoveNext();
    // 0x060000E2  slot 65535  no body
    private void <>m__Finally1();
    // 0x060000E3  slot 6  no body
    private virtual sealed T System.Collections.Generic.IEnumerator<T>.get_Current();
    // 0x060000E4  slot 10  no body
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060000E5  slot 9  no body
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x060000E6  slot 4  no body
    private virtual sealed System.Collections.Generic.IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator();
    // 0x060000E7  slot 5  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x17000025
    public T System.Collections.Generic.IEnumerator<T>.Current { get; set; }
    // 0x17000026
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x0200001E
  private sealed class <PrependIf>d__15`1
  {
    // 0x040000AF
    int <>1__state;
    // 0x040000B0
    T <>2__current;
    // 0x040000B1
    int <>l__initialThreadId;
    // 0x040000B2
    System.Func<System.Collections.Generic.IEnumerable<T>, bool> condition;
    // 0x040000B3
    System.Func<System.Collections.Generic.IEnumerable<T>, bool> <>3__condition;
    // 0x040000B4
    System.Collections.Generic.IEnumerable<T> source;
    // 0x040000B5
    System.Collections.Generic.IEnumerable<T> <>3__source;
    // 0x040000B6
    T prepend;
    // 0x040000B7
    T <>3__prepend;
    // 0x040000B8
    System.Collections.Generic.IEnumerator<T> <>7__wrap1;
    // 0x060000E8  slot 65535  no body
    public void .ctor(int <>1__state);
    // 0x060000E9  slot 7  no body
    private virtual sealed void System.IDisposable.Dispose();
    // 0x060000EA  slot 8  no body
    private virtual sealed bool MoveNext();
    // 0x060000EB  slot 65535  no body
    private void <>m__Finally1();
    // 0x060000EC  slot 6  no body
    private virtual sealed T System.Collections.Generic.IEnumerator<T>.get_Current();
    // 0x060000ED  slot 10  no body
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060000EE  slot 9  no body
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x060000EF  slot 4  no body
    private virtual sealed System.Collections.Generic.IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator();
    // 0x060000F0  slot 5  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x17000027
    public T System.Collections.Generic.IEnumerator<T>.Current { get; set; }
    // 0x17000028
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x0200001F
  private sealed class <PrependIf>d__16`1
  {
    // 0x040000B9
    int <>1__state;
    // 0x040000BA
    T <>2__current;
    // 0x040000BB
    int <>l__initialThreadId;
    // 0x040000BC
    System.Func<System.Collections.Generic.IEnumerable<T>, bool> condition;
    // 0x040000BD
    System.Func<System.Collections.Generic.IEnumerable<T>, bool> <>3__condition;
    // 0x040000BE
    System.Collections.Generic.IEnumerable<T> source;
    // 0x040000BF
    System.Collections.Generic.IEnumerable<T> <>3__source;
    // 0x040000C0
    System.Collections.Generic.IEnumerable<T> prepend;
    // 0x040000C1
    System.Collections.Generic.IEnumerable<T> <>3__prepend;
    // 0x040000C2
    System.Collections.Generic.IEnumerator<T> <>7__wrap1;
    // 0x060000F1  slot 65535  no body
    public void .ctor(int <>1__state);
    // 0x060000F2  slot 7  no body
    private virtual sealed void System.IDisposable.Dispose();
    // 0x060000F3  slot 8  no body
    private virtual sealed bool MoveNext();
    // 0x060000F4  slot 65535  no body
    private void <>m__Finally1();
    // 0x060000F5  slot 65535  no body
    private void <>m__Finally2();
    // 0x060000F6  slot 6  no body
    private virtual sealed T System.Collections.Generic.IEnumerator<T>.get_Current();
    // 0x060000F7  slot 10  no body
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060000F8  slot 9  no body
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x060000F9  slot 4  no body
    private virtual sealed System.Collections.Generic.IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator();
    // 0x060000FA  slot 5  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x17000029
    public T System.Collections.Generic.IEnumerator<T>.Current { get; set; }
    // 0x1700002A
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x02000020
  private sealed class <PrependIf>d__8`1
  {
    // 0x040000C3
    int <>1__state;
    // 0x040000C4
    T <>2__current;
    // 0x040000C5
    int <>l__initialThreadId;
    // 0x040000C6
    bool condition;
    // 0x040000C7
    bool <>3__condition;
    // 0x040000C8
    System.Func<T> prepend;
    // 0x040000C9
    System.Func<T> <>3__prepend;
    // 0x040000CA
    System.Collections.Generic.IEnumerable<T> source;
    // 0x040000CB
    System.Collections.Generic.IEnumerable<T> <>3__source;
    // 0x040000CC
    System.Collections.Generic.IEnumerator<T> <>7__wrap1;
    // 0x060000FB  slot 65535  no body
    public void .ctor(int <>1__state);
    // 0x060000FC  slot 7  no body
    private virtual sealed void System.IDisposable.Dispose();
    // 0x060000FD  slot 8  no body
    private virtual sealed bool MoveNext();
    // 0x060000FE  slot 65535  no body
    private void <>m__Finally1();
    // 0x060000FF  slot 6  no body
    private virtual sealed T System.Collections.Generic.IEnumerator<T>.get_Current();
    // 0x06000100  slot 10  no body
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000101  slot 9  no body
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x06000102  slot 4  no body
    private virtual sealed System.Collections.Generic.IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator();
    // 0x06000103  slot 5  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x1700002B
    public T System.Collections.Generic.IEnumerator<T>.Current { get; set; }
    // 0x1700002C
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x02000021
  private sealed class <PrependIf>d__9`1
  {
    // 0x040000CD
    int <>1__state;
    // 0x040000CE
    T <>2__current;
    // 0x040000CF
    int <>l__initialThreadId;
    // 0x040000D0
    bool condition;
    // 0x040000D1
    bool <>3__condition;
    // 0x040000D2
    T prepend;
    // 0x040000D3
    T <>3__prepend;
    // 0x040000D4
    System.Collections.Generic.IEnumerable<T> source;
    // 0x040000D5
    System.Collections.Generic.IEnumerable<T> <>3__source;
    // 0x040000D6
    System.Collections.Generic.IEnumerator<T> <>7__wrap1;
    // 0x06000104  slot 65535  no body
    public void .ctor(int <>1__state);
    // 0x06000105  slot 7  no body
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000106  slot 8  no body
    private virtual sealed bool MoveNext();
    // 0x06000107  slot 65535  no body
    private void <>m__Finally1();
    // 0x06000108  slot 6  no body
    private virtual sealed T System.Collections.Generic.IEnumerator<T>.get_Current();
    // 0x06000109  slot 10  no body
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x0600010A  slot 9  no body
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x0600010B  slot 4  no body
    private virtual sealed System.Collections.Generic.IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator();
    // 0x0600010C  slot 5  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x1700002D
    public T System.Collections.Generic.IEnumerator<T>.Current { get; set; }
    // 0x1700002E
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x02000022
  private sealed class <PrependWith>d__5`1
  {
    // 0x040000D7
    int <>1__state;
    // 0x040000D8
    T <>2__current;
    // 0x040000D9
    int <>l__initialThreadId;
    // 0x040000DA
    System.Func<T> prepend;
    // 0x040000DB
    System.Func<T> <>3__prepend;
    // 0x040000DC
    System.Collections.Generic.IEnumerable<T> source;
    // 0x040000DD
    System.Collections.Generic.IEnumerable<T> <>3__source;
    // 0x040000DE
    System.Collections.Generic.IEnumerator<T> <>7__wrap1;
    // 0x0600010D  slot 65535  no body
    public void .ctor(int <>1__state);
    // 0x0600010E  slot 7  no body
    private virtual sealed void System.IDisposable.Dispose();
    // 0x0600010F  slot 8  no body
    private virtual sealed bool MoveNext();
    // 0x06000110  slot 65535  no body
    private void <>m__Finally1();
    // 0x06000111  slot 6  no body
    private virtual sealed T System.Collections.Generic.IEnumerator<T>.get_Current();
    // 0x06000112  slot 10  no body
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000113  slot 9  no body
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x06000114  slot 4  no body
    private virtual sealed System.Collections.Generic.IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator();
    // 0x06000115  slot 5  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x1700002F
    public T System.Collections.Generic.IEnumerator<T>.Current { get; set; }
    // 0x17000030
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x02000023
  private sealed class <PrependWith>d__6`1
  {
    // 0x040000DF
    int <>1__state;
    // 0x040000E0
    T <>2__current;
    // 0x040000E1
    int <>l__initialThreadId;
    // 0x040000E2
    T prepend;
    // 0x040000E3
    T <>3__prepend;
    // 0x040000E4
    System.Collections.Generic.IEnumerable<T> source;
    // 0x040000E5
    System.Collections.Generic.IEnumerable<T> <>3__source;
    // 0x040000E6
    System.Collections.Generic.IEnumerator<T> <>7__wrap1;
    // 0x06000116  slot 65535  no body
    public void .ctor(int <>1__state);
    // 0x06000117  slot 7  no body
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000118  slot 8  no body
    private virtual sealed bool MoveNext();
    // 0x06000119  slot 65535  no body
    private void <>m__Finally1();
    // 0x0600011A  slot 6  no body
    private virtual sealed T System.Collections.Generic.IEnumerator<T>.get_Current();
    // 0x0600011B  slot 10  no body
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x0600011C  slot 9  no body
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x0600011D  slot 4  no body
    private virtual sealed System.Collections.Generic.IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator();
    // 0x0600011E  slot 5  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x17000031
    public T System.Collections.Generic.IEnumerator<T>.Current { get; set; }
    // 0x17000032
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x02000024
  private sealed class <PrependWith>d__7`1
  {
    // 0x040000E7
    int <>1__state;
    // 0x040000E8
    T <>2__current;
    // 0x040000E9
    int <>l__initialThreadId;
    // 0x040000EA
    System.Collections.Generic.IEnumerable<T> prepend;
    // 0x040000EB
    System.Collections.Generic.IEnumerable<T> <>3__prepend;
    // 0x040000EC
    System.Collections.Generic.IEnumerable<T> source;
    // 0x040000ED
    System.Collections.Generic.IEnumerable<T> <>3__source;
    // 0x040000EE
    System.Collections.Generic.IEnumerator<T> <>7__wrap1;
    // 0x0600011F  slot 65535  no body
    public void .ctor(int <>1__state);
    // 0x06000120  slot 7  no body
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000121  slot 8  no body
    private virtual sealed bool MoveNext();
    // 0x06000122  slot 65535  no body
    private void <>m__Finally1();
    // 0x06000123  slot 65535  no body
    private void <>m__Finally2();
    // 0x06000124  slot 6  no body
    private virtual sealed T System.Collections.Generic.IEnumerator<T>.get_Current();
    // 0x06000125  slot 10  no body
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000126  slot 9  no body
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x06000127  slot 4  no body
    private virtual sealed System.Collections.Generic.IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator();
    // 0x06000128  slot 5  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x17000033
    public T System.Collections.Generic.IEnumerator<T>.Current { get; set; }
    // 0x17000034
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace Sirenix.Utilities
{
  // token 0x0200000C
  public sealed interface LinqExtensions
  {
    // 0x06000029  slot 65535  no body
    public static System.Collections.Generic.IEnumerable<T> Examine(System.Collections.Generic.IEnumerable<T> source, System.Action<T> action);
    // 0x0600002A  slot 65535  no body
    public static System.Collections.Generic.IEnumerable<T> ForEach(System.Collections.Generic.IEnumerable<T> source, System.Action<T> action);
    // 0x0600002B  slot 65535  no body
    public static System.Collections.Generic.IEnumerable<T> ForEach(System.Collections.Generic.IEnumerable<T> source, System.Action<T, int> action);
    // 0x0600002C  slot 65535  no body
    public static System.Collections.Generic.IEnumerable<T> Convert(System.Collections.IEnumerable source, System.Func<object, T> converter);
    // 0x0600002D  slot 65535  no body
    public static Sirenix.Utilities.ImmutableList<T> ToImmutableList(System.Collections.Generic.IEnumerable<T> source);
    // 0x0600002E  slot 65535  no body
    public static System.Collections.Generic.IEnumerable<T> PrependWith(System.Collections.Generic.IEnumerable<T> source, System.Func<T> prepend);
    // 0x0600002F  slot 65535  no body
    public static System.Collections.Generic.IEnumerable<T> PrependWith(System.Collections.Generic.IEnumerable<T> source, T prepend);
    // 0x06000030  slot 65535  no body
    public static System.Collections.Generic.IEnumerable<T> PrependWith(System.Collections.Generic.IEnumerable<T> source, System.Collections.Generic.IEnumerable<T> prepend);
    // 0x06000031  slot 65535  no body
    public static System.Collections.Generic.IEnumerable<T> PrependIf(System.Collections.Generic.IEnumerable<T> source, bool condition, System.Func<T> prepend);
    // 0x06000032  slot 65535  no body
    public static System.Collections.Generic.IEnumerable<T> PrependIf(System.Collections.Generic.IEnumerable<T> source, bool condition, T prepend);
    // 0x06000033  slot 65535  no body
    public static System.Collections.Generic.IEnumerable<T> PrependIf(System.Collections.Generic.IEnumerable<T> source, bool condition, System.Collections.Generic.IEnumerable<T> prepend);
    // 0x06000034  slot 65535  no body
    public static System.Collections.Generic.IEnumerable<T> PrependIf(System.Collections.Generic.IEnumerable<T> source, System.Func<bool> condition, System.Func<T> prepend);
    // 0x06000035  slot 65535  no body
    public static System.Collections.Generic.IEnumerable<T> PrependIf(System.Collections.Generic.IEnumerable<T> source, System.Func<bool> condition, T prepend);
    // 0x06000036  slot 65535  no body
    public static System.Collections.Generic.IEnumerable<T> PrependIf(System.Collections.Generic.IEnumerable<T> source, System.Func<bool> condition, System.Collections.Generic.IEnumerable<T> prepend);
    // 0x06000037  slot 65535  no body
    public static System.Collections.Generic.IEnumerable<T> PrependIf(System.Collections.Generic.IEnumerable<T> source, System.Func<System.Collections.Generic.IEnumerable<T>, bool> condition, System.Func<T> prepend);
    // 0x06000038  slot 65535  no body
    public static System.Collections.Generic.IEnumerable<T> PrependIf(System.Collections.Generic.IEnumerable<T> source, System.Func<System.Collections.Generic.IEnumerable<T>, bool> condition, T prepend);
    // 0x06000039  slot 65535  no body
    public static System.Collections.Generic.IEnumerable<T> PrependIf(System.Collections.Generic.IEnumerable<T> source, System.Func<System.Collections.Generic.IEnumerable<T>, bool> condition, System.Collections.Generic.IEnumerable<T> prepend);
    // 0x0600003A  slot 65535  no body
    public static System.Collections.Generic.IEnumerable<T> AppendWith(System.Collections.Generic.IEnumerable<T> source, System.Func<T> append);
    // 0x0600003B  slot 65535  no body
    public static System.Collections.Generic.IEnumerable<T> AppendWith(System.Collections.Generic.IEnumerable<T> source, T append);
    // 0x0600003C  slot 65535  no body
    public static System.Collections.Generic.IEnumerable<T> AppendWith(System.Collections.Generic.IEnumerable<T> source, System.Collections.Generic.IEnumerable<T> append);
    // 0x0600003D  slot 65535  no body
    public static System.Collections.Generic.IEnumerable<T> AppendIf(System.Collections.Generic.IEnumerable<T> source, bool condition, System.Func<T> append);
    // 0x0600003E  slot 65535  no body
    public static System.Collections.Generic.IEnumerable<T> AppendIf(System.Collections.Generic.IEnumerable<T> source, bool condition, T append);
    // 0x0600003F  slot 65535  no body
    public static System.Collections.Generic.IEnumerable<T> AppendIf(System.Collections.Generic.IEnumerable<T> source, bool condition, System.Collections.Generic.IEnumerable<T> append);
    // 0x06000040  slot 65535  no body
    public static System.Collections.Generic.IEnumerable<T> AppendIf(System.Collections.Generic.IEnumerable<T> source, System.Func<bool> condition, System.Func<T> append);
    // 0x06000041  slot 65535  no body
    public static System.Collections.Generic.IEnumerable<T> AppendIf(System.Collections.Generic.IEnumerable<T> source, System.Func<bool> condition, T append);
    // 0x06000042  slot 65535  no body
    public static System.Collections.Generic.IEnumerable<T> AppendIf(System.Collections.Generic.IEnumerable<T> source, System.Func<bool> condition, System.Collections.Generic.IEnumerable<T> append);
    // 0x06000043  slot 65535  no body
    public static System.Collections.Generic.IEnumerable<T> FilterCast(System.Collections.IEnumerable source);
    // 0x06000044  slot 65535  no body
    public static void AddRange(System.Collections.Generic.HashSet<T> hashSet, System.Collections.Generic.IEnumerable<T> range);
    // 0x06000045  slot 65535  no body
    public static bool IsNullOrEmpty(System.Collections.Generic.IList<T> list);
    // 0x06000046  slot 65535  no body
    public static void Populate(System.Collections.Generic.IList<T> list, T item);
    // 0x06000047  slot 65535  no body
    public static void AddRange(System.Collections.Generic.IList<T> list, System.Collections.Generic.IEnumerable<T> collection);
    // 0x06000048  slot 65535  no body
    public static void Sort(System.Collections.Generic.IList<T> list, System.Comparison<T> comparison);
    // 0x06000049  slot 65535  no body
    public static void Sort(System.Collections.Generic.IList<T> list);
  }
}

namespace Sirenix.Utilities
{
  // token 0x02000025
  public sealed interface ListExtensions
  {
    // 0x06000129  slot 65535  no body
    public static void SetLength(System.Collections.Generic.IList<T> list, int length);
    // 0x0600012A  slot 65535  no body
    public static void SetLength(System.Collections.Generic.IList<T> list, int length, System.Func<T> newElement);
    // 0x0600012B  slot 65535  no body
    public static void SetLength(System.Collections.Generic.IList<T> list, int length);
    // 0x0600012C  slot 65535  no body
    public static void SetLength(System.Collections.Generic.IList<T> list, int length, System.Func<T> newElement);
  }
}

namespace Sirenix.Utilities
{
  // token 0x02000026
  public sealed interface MemberInfoExtensions
  {
    // 0x0600012D  slot 65535  no body
    public static bool IsDefined(System.Reflection.ICustomAttributeProvider member, bool inherit);
    // 0x0600012E  slot 65535  no body
    public static bool IsDefined(System.Reflection.ICustomAttributeProvider member);
    // 0x0600012F  slot 65535  no body
    public static T GetAttribute(System.Reflection.ICustomAttributeProvider member, bool inherit);
    // 0x06000130  slot 65535  no body
    public static T GetAttribute(System.Reflection.ICustomAttributeProvider member);
    // 0x06000131  slot 65535  no body
    public static System.Collections.Generic.IEnumerable<T> GetAttributes(System.Reflection.ICustomAttributeProvider member);
    // 0x06000132  slot 65535  no body
    public static System.Collections.Generic.IEnumerable<T> GetAttributes(System.Reflection.ICustomAttributeProvider member, bool inherit);
    // 0x06000133  slot 65535  RVA 0x04759AC0
    public static System.Attribute[] GetAttributes(System.Reflection.ICustomAttributeProvider member);
    // 0x06000134  slot 65535  RVA 0x04759BB4
    public static System.Attribute[] GetAttributes(System.Reflection.ICustomAttributeProvider member, bool inherit);
    // 0x06000135  slot 65535  RVA 0x04754D20
    public static string GetNiceName(System.Reflection.MemberInfo member);
    // 0x06000136  slot 65535  RVA 0x04754660
    public static bool IsStatic(System.Reflection.MemberInfo member);
    // 0x06000137  slot 65535  RVA 0x04759EC4
    public static bool IsAlias(System.Reflection.MemberInfo memberInfo);
    // 0x06000138  slot 65535  RVA 0x04759F68
    public static System.Reflection.MemberInfo DeAlias(System.Reflection.MemberInfo memberInfo, bool throwOnNotAliased);
    // 0x06000139  slot 65535  RVA 0x0475A100
    public static bool SignaturesAreEqual(System.Reflection.MemberInfo a, System.Reflection.MemberInfo b);
  }
}

namespace Sirenix.Utilities
{
  // token 0x02000027
  public sealed interface MethodInfoExtensions
  {
    // 0x0600013A  slot 65535  RVA 0x0475A5B8
    public static string GetFullName(System.Reflection.MethodBase method, string extensionMethodPrefix);
    // 0x0600013B  slot 65535  RVA 0x0475A90C
    public static string GetParamsNames(System.Reflection.MethodBase method);
    // 0x0600013C  slot 65535  RVA 0x04759CB8
    public static string GetFullName(System.Reflection.MethodBase method);
    // 0x0600013D  slot 65535  RVA 0x0475A810
    public static bool IsExtensionMethod(System.Reflection.MethodBase method);
    // 0x0600013E  slot 65535  RVA 0x0475AB20
    public static bool IsAliasMethod(System.Reflection.MethodInfo methodInfo);
    // 0x0600013F  slot 65535  RVA 0x0475606C
    public static System.Reflection.MethodInfo DeAliasMethod(System.Reflection.MethodInfo methodInfo, bool throwOnNotAliased);
  }
}

namespace Sirenix.Utilities
{
  // token 0x02000028
  public sealed enum Operator
  {
    // 0x040000EF
    int value__;
    // 0x040000F0
    Sirenix.Utilities.Operator Equality;
    // 0x040000F1
    Sirenix.Utilities.Operator Inequality;
    // 0x040000F2
    Sirenix.Utilities.Operator Addition;
    // 0x040000F3
    Sirenix.Utilities.Operator Subtraction;
    // 0x040000F4
    Sirenix.Utilities.Operator Multiply;
    // 0x040000F5
    Sirenix.Utilities.Operator Division;
    // 0x040000F6
    Sirenix.Utilities.Operator LessThan;
    // 0x040000F7
    Sirenix.Utilities.Operator GreaterThan;
    // 0x040000F8
    Sirenix.Utilities.Operator LessThanOrEqual;
    // 0x040000F9
    Sirenix.Utilities.Operator GreaterThanOrEqual;
    // 0x040000FA
    Sirenix.Utilities.Operator Modulus;
    // 0x040000FB
    Sirenix.Utilities.Operator RightShift;
    // 0x040000FC
    Sirenix.Utilities.Operator LeftShift;
    // 0x040000FD
    Sirenix.Utilities.Operator BitwiseAnd;
    // 0x040000FE
    Sirenix.Utilities.Operator BitwiseOr;
    // 0x040000FF
    Sirenix.Utilities.Operator ExclusiveOr;
    // 0x04000100
    Sirenix.Utilities.Operator BitwiseComplement;
    // 0x04000101
    Sirenix.Utilities.Operator LogicalAnd;
    // 0x04000102
    Sirenix.Utilities.Operator LogicalOr;
    // 0x04000103
    Sirenix.Utilities.Operator LogicalNot;
  }
}

namespace Sirenix.Utilities
{
  // token 0x02000029
  public sealed interface PathUtilities
  {
    // 0x06000140  slot 65535  RVA 0x0475AB88
    public static string GetDirectoryName(string x);
    // 0x06000141  slot 65535  RVA 0x0475AC40
    public static bool HasSubDirectory(System.IO.DirectoryInfo parentDir, System.IO.DirectoryInfo subDir);
    // 0x06000142  slot 65535  RVA 0x0475ADA0
    public static System.IO.DirectoryInfo FindParentDirectoryWithName(System.IO.DirectoryInfo dir, string folderName);
    // 0x06000143  slot 65535  RVA 0x0475AE18
    public static bool CanMakeRelative(string absoluteParentPath, string absolutePath);
    // 0x06000144  slot 65535  RVA 0x0475AFD0
    public static string MakeRelative(string absoluteParentPath, string absolutePath);
    // 0x06000145  slot 65535  RVA 0x0475B35C
    public static bool TryMakeRelative(string absoluteParentPath, string absolutePath, string relativePath);
    // 0x06000146  slot 65535  RVA 0x0475B3B4
    public static string Combine(string a, string b);
  }
}

namespace Sirenix.Utilities
{
  // token 0x0200002A
  public sealed interface PropertyInfoExtensions
  {
    // 0x06000147  slot 65535  RVA 0x0475B510
    public static bool IsAutoProperty(System.Reflection.PropertyInfo propInfo, bool allowVirtual);
    // 0x06000148  slot 65535  RVA 0x0475B720
    public static bool IsAliasProperty(System.Reflection.PropertyInfo propertyInfo);
    // 0x06000149  slot 65535  RVA 0x04755B08
    public static System.Reflection.PropertyInfo DeAliasProperty(System.Reflection.PropertyInfo propertyInfo, bool throwOnNotAliased);
  }
}

namespace Sirenix.Utilities
{
  // token 0x0200002B
  public sealed enum Direction
  {
    // 0x04000104
    int value__;
    // 0x04000105
    Sirenix.Utilities.Direction Left;
    // 0x04000106
    Sirenix.Utilities.Direction Right;
    // 0x04000107
    Sirenix.Utilities.Direction Top;
    // 0x04000108
    Sirenix.Utilities.Direction Bottom;
  }
}

namespace Sirenix.Utilities
{
  // token 0x0200002C
  public sealed interface RectExtensions
  {
    // 0x0600014A  slot 65535  RVA 0x0475B780
    public static UnityEngine.Rect TakeFromDir(UnityEngine.Rect rect, float width, Sirenix.Utilities.Direction direction);
    // 0x0600014B  slot 65535  RVA 0x0475B86C
    public static UnityEngine.Rect TakeFromLeft(UnityEngine.Rect rect, float width);
    // 0x0600014C  slot 65535  RVA 0x0475B95C
    public static UnityEngine.Rect TakeFromRight(UnityEngine.Rect rect, float width);
    // 0x0600014D  slot 65535  RVA 0x0475BA48
    public static UnityEngine.Rect TakeFromTop(UnityEngine.Rect rect, float height);
    // 0x0600014E  slot 65535  RVA 0x0475BB38
    public static UnityEngine.Rect TakeFromBottom(UnityEngine.Rect rect, float height);
    // 0x0600014F  slot 65535  RVA 0x0475BD0C
    public static UnityEngine.Rect SetWidth(UnityEngine.Rect rect, float width);
    // 0x06000150  slot 65535  RVA 0x0475BD44
    public static UnityEngine.Rect SetHeight(UnityEngine.Rect rect, float height);
    // 0x06000151  slot 65535  RVA 0x0475BD7C
    public static UnityEngine.Rect SetSize(UnityEngine.Rect rect, float width, float height);
    // 0x06000152  slot 65535  RVA 0x0475BDD0
    public static UnityEngine.Rect SetSize(UnityEngine.Rect rect, UnityEngine.Vector2 size);
    // 0x06000153  slot 65535  RVA 0x0475BE0C
    public static UnityEngine.Rect HorizontalPadding(UnityEngine.Rect rect, float padding);
    // 0x06000154  slot 65535  RVA 0x0475BE7C
    public static UnityEngine.Rect HorizontalPadding(UnityEngine.Rect rect, float left, float right);
    // 0x06000155  slot 65535  RVA 0x0475BEF0
    public static UnityEngine.Rect VerticalPadding(UnityEngine.Rect rect, float padding);
    // 0x06000156  slot 65535  RVA 0x0475BF60
    public static UnityEngine.Rect VerticalPadding(UnityEngine.Rect rect, float top, float bottom);
    // 0x06000157  slot 65535  RVA 0x0475BFD4
    public static UnityEngine.Rect Padding(UnityEngine.Rect rect, float padding);
    // 0x06000158  slot 65535  RVA 0x0475C04C
    public static UnityEngine.Rect Padding(UnityEngine.Rect rect, float horizontal, float vertical);
    // 0x06000159  slot 65535  RVA 0x0475C0CC
    public static UnityEngine.Rect Padding(UnityEngine.Rect rect, float left, float right, float top, float bottom);
    // 0x0600015A  slot 65535  RVA 0x0475C15C
    public static UnityEngine.Rect AlignLeft(UnityEngine.Rect rect, float width);
    // 0x0600015B  slot 65535  RVA 0x0475C194
    public static UnityEngine.Rect AlignCenter(UnityEngine.Rect rect, float width);
    // 0x0600015C  slot 65535  RVA 0x0475C214
    public static UnityEngine.Rect AlignCenter(UnityEngine.Rect rect, float width, float height);
    // 0x0600015D  slot 65535  RVA 0x0475BC24
    public static UnityEngine.Rect AlignRight(UnityEngine.Rect rect, float width);
    // 0x0600015E  slot 65535  RVA 0x0475C2E8
    public static UnityEngine.Rect AlignRight(UnityEngine.Rect rect, float width, bool clamp);
    // 0x0600015F  slot 65535  RVA 0x0475C39C
    public static UnityEngine.Rect AlignTop(UnityEngine.Rect rect, float height);
    // 0x06000160  slot 65535  RVA 0x0475C3D4
    public static UnityEngine.Rect AlignMiddle(UnityEngine.Rect rect, float height);
    // 0x06000161  slot 65535  RVA 0x0475BC98
    public static UnityEngine.Rect AlignBottom(UnityEngine.Rect rect, float height);
    // 0x06000162  slot 65535  RVA 0x0475C454
    public static UnityEngine.Rect AlignCenterX(UnityEngine.Rect rect, float width);
    // 0x06000163  slot 65535  RVA 0x0475C4D4
    public static UnityEngine.Rect AlignCenterY(UnityEngine.Rect rect, float height);
    // 0x06000164  slot 65535  RVA 0x0475C554
    public static UnityEngine.Rect AlignCenterXY(UnityEngine.Rect rect, float size);
    // 0x06000165  slot 65535  RVA 0x0475C620
    public static UnityEngine.Rect AlignCenterXY(UnityEngine.Rect rect, float width, float height);
    // 0x06000166  slot 65535  RVA 0x0475C6F4
    public static UnityEngine.Rect Expand(UnityEngine.Rect rect, float expand);
    // 0x06000167  slot 65535  RVA 0x0475C79C
    public static UnityEngine.Rect Expand(UnityEngine.Rect rect, float horizontal, float vertical);
    // 0x06000168  slot 65535  RVA 0x0475C81C
    public static UnityEngine.Rect Expand(UnityEngine.Rect rect, float left, float right, float top, float bottom);
    // 0x06000169  slot 65535  RVA 0x0475C8AC
    public static UnityEngine.Rect Split(UnityEngine.Rect rect, int index, int count);
    // 0x0600016A  slot 65535  RVA 0x0475C934
    public static UnityEngine.Rect SplitVertical(UnityEngine.Rect rect, int index, int count);
    // 0x0600016B  slot 65535  RVA 0x0475C9BC
    public static UnityEngine.Rect SplitGrid(UnityEngine.Rect rect, float width, float height, int index);
    // 0x0600016C  slot 65535  RVA 0x0475CAA4
    public static UnityEngine.Rect SplitTableGrid(UnityEngine.Rect rect, int columnCount, float rowHeight, int index);
    // 0x0600016D  slot 65535  RVA 0x0475CB70
    public static UnityEngine.Rect SetCenterX(UnityEngine.Rect rect, float x);
    // 0x0600016E  slot 65535  RVA 0x0475CBC0
    public static UnityEngine.Rect SetCenterY(UnityEngine.Rect rect, float y);
    // 0x0600016F  slot 65535  RVA 0x0475CC10
    public static UnityEngine.Rect SetCenter(UnityEngine.Rect rect, float x, float y);
    // 0x06000170  slot 65535  RVA 0x0475CC4C
    public static UnityEngine.Rect SetCenter(UnityEngine.Rect rect, UnityEngine.Vector2 center);
    // 0x06000171  slot 65535  RVA 0x0475CC88
    public static UnityEngine.Rect SetPosition(UnityEngine.Rect rect, UnityEngine.Vector2 position);
    // 0x06000172  slot 65535  RVA 0x0475CCC4
    public static UnityEngine.Rect ResetPosition(UnityEngine.Rect rect);
    // 0x06000173  slot 65535  RVA 0x0475CD00
    public static UnityEngine.Rect AddPosition(UnityEngine.Rect rect, UnityEngine.Vector2 move);
    // 0x06000174  slot 65535  RVA 0x0475CD58
    public static UnityEngine.Rect AddPosition(UnityEngine.Rect rect, float x, float y);
    // 0x06000175  slot 65535  RVA 0x0475CDC8
    public static UnityEngine.Rect SetX(UnityEngine.Rect rect, float x);
    // 0x06000176  slot 65535  RVA 0x0475CE00
    public static UnityEngine.Rect AddX(UnityEngine.Rect rect, float x);
    // 0x06000177  slot 65535  RVA 0x0475CE50
    public static UnityEngine.Rect SubX(UnityEngine.Rect rect, float x);
    // 0x06000178  slot 65535  RVA 0x0475CEA0
    public static UnityEngine.Rect SetY(UnityEngine.Rect rect, float y);
    // 0x06000179  slot 65535  RVA 0x0475CED8
    public static UnityEngine.Rect AddY(UnityEngine.Rect rect, float y);
    // 0x0600017A  slot 65535  RVA 0x0475CF28
    public static UnityEngine.Rect SubY(UnityEngine.Rect rect, float y);
    // 0x0600017B  slot 65535  RVA 0x0475CF78
    public static UnityEngine.Rect SetMin(UnityEngine.Rect rect, UnityEngine.Vector2 min);
    // 0x0600017C  slot 65535  RVA 0x0475CFB4
    public static UnityEngine.Rect AddMin(UnityEngine.Rect rect, UnityEngine.Vector2 value);
    // 0x0600017D  slot 65535  RVA 0x0475D00C
    public static UnityEngine.Rect SubMin(UnityEngine.Rect rect, UnityEngine.Vector2 value);
    // 0x0600017E  slot 65535  RVA 0x0475D064
    public static UnityEngine.Rect SetMax(UnityEngine.Rect rect, UnityEngine.Vector2 max);
    // 0x0600017F  slot 65535  RVA 0x0475D0A0
    public static UnityEngine.Rect AddMax(UnityEngine.Rect rect, UnityEngine.Vector2 value);
    // 0x06000180  slot 65535  RVA 0x0475D0F8
    public static UnityEngine.Rect SubMax(UnityEngine.Rect rect, UnityEngine.Vector2 value);
    // 0x06000181  slot 65535  RVA 0x0475D150
    public static UnityEngine.Rect SetXMin(UnityEngine.Rect rect, float xMin);
    // 0x06000182  slot 65535  RVA 0x0475D188
    public static UnityEngine.Rect AddXMin(UnityEngine.Rect rect, float value);
    // 0x06000183  slot 65535  RVA 0x0475D1D8
    public static UnityEngine.Rect SubXMin(UnityEngine.Rect rect, float value);
    // 0x06000184  slot 65535  RVA 0x0475D228
    public static UnityEngine.Rect SetXMax(UnityEngine.Rect rect, float xMax);
    // 0x06000185  slot 65535  RVA 0x0475D260
    public static UnityEngine.Rect AddXMax(UnityEngine.Rect rect, float value);
    // 0x06000186  slot 65535  RVA 0x0475D2B0
    public static UnityEngine.Rect SubXMax(UnityEngine.Rect rect, float value);
    // 0x06000187  slot 65535  RVA 0x0475D300
    public static UnityEngine.Rect SetYMin(UnityEngine.Rect rect, float yMin);
    // 0x06000188  slot 65535  RVA 0x0475D338
    public static UnityEngine.Rect AddYMin(UnityEngine.Rect rect, float value);
    // 0x06000189  slot 65535  RVA 0x0475D388
    public static UnityEngine.Rect SubYMin(UnityEngine.Rect rect, float value);
    // 0x0600018A  slot 65535  RVA 0x0475D3D8
    public static UnityEngine.Rect SetYMax(UnityEngine.Rect rect, float yMax);
    // 0x0600018B  slot 65535  RVA 0x0475D410
    public static UnityEngine.Rect AddYMax(UnityEngine.Rect rect, float value);
    // 0x0600018C  slot 65535  RVA 0x0475D460
    public static UnityEngine.Rect SubYMax(UnityEngine.Rect rect, float value);
    // 0x0600018D  slot 65535  RVA 0x0475D4B0
    public static UnityEngine.Rect MinWidth(UnityEngine.Rect rect, float minWidth);
    // 0x0600018E  slot 65535  RVA 0x0475D508
    public static UnityEngine.Rect MaxWidth(UnityEngine.Rect rect, float maxWidth);
    // 0x0600018F  slot 65535  RVA 0x0475D560
    public static UnityEngine.Rect MinHeight(UnityEngine.Rect rect, float minHeight);
    // 0x06000190  slot 65535  RVA 0x0475D5B8
    public static UnityEngine.Rect MaxHeight(UnityEngine.Rect rect, float maxHeight);
    // 0x06000191  slot 65535  RVA 0x0475D610
    public static UnityEngine.Rect ExpandTo(UnityEngine.Rect rect, UnityEngine.Vector2 pos);
  }
}

namespace Sirenix.Utilities
{
  // token 0x0200002D
  public sealed interface StringExtensions
  {
    // 0x06000192  slot 65535  RVA 0x04759D04
    public static string ToTitleCase(string input);
    // 0x06000193  slot 65535  RVA 0x04757108
    public static bool Contains(string source, string toCheck, System.StringComparison comparisonType);
    // 0x06000194  slot 65535  RVA 0x0475DB04
    public static string SplitPascalCase(string input);
    // 0x06000195  slot 65535  RVA 0x047539FC
    public static bool IsNullOrWhitespace(string str);
  }
}

  // token 0x0200002F
  private sealed class <>c__37`1
  {
    // 0x04000121
    <T> <>9;
    // 0x04000122
    System.Func<T, T, bool> <>9__37_0;
    // 0x04000123
    System.Func<T, T, bool> <>9__37_1;
    // 0x060001D9  slot 65535  no body
    private static void .cctor();
    // 0x060001DA  slot 65535  no body
    public void .ctor();
    // 0x060001DB  slot 65535  no body
    internal bool <GetEqualityComparerDelegate>b__37_0(T a, T b);
    // 0x060001DC  slot 65535  no body
    internal bool <GetEqualityComparerDelegate>b__37_1(T a, T b);
  }

  // token 0x02000030
  private sealed class <>c__DisplayClass31_0
  {
    // 0x04000124
    System.Reflection.MethodInfo method;
    // 0x060001DD  slot 65535  RVA 0x04F1B920
    public void .ctor();
    // 0x060001DE  slot 65535  RVA 0x04F1B928
    internal object <GetCastMethodDelegate>b__0(object obj);
  }

  // token 0x02000031
  private sealed class <>c__DisplayClass47_0
  {
    // 0x04000125
    string methodName;
    // 0x060001DF  slot 65535  RVA 0x04F1B9E4
    public void .ctor();
    // 0x060001E0  slot 65535  RVA 0x04F1B9EC
    internal bool <GetOperatorMethod>b__0(System.Reflection.MethodInfo m);
  }

  // token 0x02000032
  private sealed class <>c__DisplayClass48_0
  {
    // 0x04000126
    string methodName;
    // 0x060001E1  slot 65535  RVA 0x04F1BA2C
    public void .ctor();
    // 0x060001E2  slot 65535  RVA 0x04F1BA34
    internal bool <GetOperatorMethods>b__0(System.Reflection.MethodInfo x);
  }

  // token 0x02000033
  private sealed class <GetAllMembers>d__49
  {
    // 0x04000127
    int <>1__state;
    // 0x04000128
    System.Reflection.MemberInfo <>2__current;
    // 0x04000129
    int <>l__initialThreadId;
    // 0x0400012A
    System.Type type;
    // 0x0400012B
    System.Type <>3__type;
    // 0x0400012C
    System.Reflection.BindingFlags flags;
    // 0x0400012D
    System.Reflection.BindingFlags <>3__flags;
    // 0x0400012E
    System.Type <currentType>5__2;
    // 0x0400012F
    System.Reflection.MemberInfo[] <>7__wrap2;
    // 0x04000130
    int <>7__wrap3;
    // 0x060001E3  slot 65535  RVA 0x04F1BA74
    public void .ctor(int <>1__state);
    // 0x060001E4  slot 7  RVA 0x04F1BAAC
    private virtual sealed void System.IDisposable.Dispose();
    // 0x060001E5  slot 8  RVA 0x04F1BAB0
    private virtual sealed bool MoveNext();
    // 0x060001E6  slot 6  RVA 0x04F1BC8C
    private virtual sealed System.Reflection.MemberInfo System.Collections.Generic.IEnumerator<System.Reflection.MemberInfo>.get_Current();
    // 0x060001E7  slot 10  RVA 0x04F1BC94
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060001E8  slot 9  RVA 0x04F1BCD4
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x060001E9  slot 4  RVA 0x04F1BCDC
    private virtual sealed System.Collections.Generic.IEnumerator<System.Reflection.MemberInfo> System.Collections.Generic.IEnumerable<System.Reflection.MemberInfo>.GetEnumerator();
    // 0x060001EA  slot 5  RVA 0x04F1BD8C
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x17000035
    public T System.Collections.Generic.IEnumerator<System.Reflection.MemberInfo>.Current { get; set; }
    // 0x17000036
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x02000034
  private sealed class <GetAllMembers>d__50
  {
    // 0x04000131
    int <>1__state;
    // 0x04000132
    System.Reflection.MemberInfo <>2__current;
    // 0x04000133
    int <>l__initialThreadId;
    // 0x04000134
    System.Type type;
    // 0x04000135
    System.Type <>3__type;
    // 0x04000136
    System.Reflection.BindingFlags flags;
    // 0x04000137
    System.Reflection.BindingFlags <>3__flags;
    // 0x04000138
    string name;
    // 0x04000139
    string <>3__name;
    // 0x0400013A
    System.Collections.Generic.IEnumerator<System.Reflection.MemberInfo> <>7__wrap1;
    // 0x060001EB  slot 65535  RVA 0x04F1BD90
    public void .ctor(int <>1__state);
    // 0x060001EC  slot 7  RVA 0x04F1BDC8
    private virtual sealed void System.IDisposable.Dispose();
    // 0x060001ED  slot 8  RVA 0x04F1BEA0
    private virtual sealed bool MoveNext();
    // 0x060001EE  slot 65535  RVA 0x04F1BDE4
    private void <>m__Finally1();
    // 0x060001EF  slot 6  RVA 0x04F1C198
    private virtual sealed System.Reflection.MemberInfo System.Collections.Generic.IEnumerator<System.Reflection.MemberInfo>.get_Current();
    // 0x060001F0  slot 10  RVA 0x04F1C1A0
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060001F1  slot 9  RVA 0x04F1C1E0
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x060001F2  slot 4  RVA 0x04F1C1E8
    private virtual sealed System.Collections.Generic.IEnumerator<System.Reflection.MemberInfo> System.Collections.Generic.IEnumerable<System.Reflection.MemberInfo>.GetEnumerator();
    // 0x060001F3  slot 5  RVA 0x04F1C2A0
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x17000037
    public T System.Collections.Generic.IEnumerator<System.Reflection.MemberInfo>.Current { get; set; }
    // 0x17000038
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x02000035
  private sealed class <GetAllMembers>d__51`1
  {
    // 0x0400013B
    int <>1__state;
    // 0x0400013C
    T <>2__current;
    // 0x0400013D
    int <>l__initialThreadId;
    // 0x0400013E
    System.Type type;
    // 0x0400013F
    System.Type <>3__type;
    // 0x04000140
    System.Reflection.BindingFlags flags;
    // 0x04000141
    System.Reflection.BindingFlags <>3__flags;
    // 0x04000142
    System.Type <currentType>5__2;
    // 0x04000143
    System.Reflection.MemberInfo[] <>7__wrap2;
    // 0x04000144
    int <>7__wrap3;
    // 0x060001F4  slot 65535  no body
    public void .ctor(int <>1__state);
    // 0x060001F5  slot 7  no body
    private virtual sealed void System.IDisposable.Dispose();
    // 0x060001F6  slot 8  no body
    private virtual sealed bool MoveNext();
    // 0x060001F7  slot 6  no body
    private virtual sealed T System.Collections.Generic.IEnumerator<T>.get_Current();
    // 0x060001F8  slot 10  no body
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060001F9  slot 9  no body
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x060001FA  slot 4  no body
    private virtual sealed System.Collections.Generic.IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator();
    // 0x060001FB  slot 5  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x17000039
    public T System.Collections.Generic.IEnumerator<T>.Current { get; set; }
    // 0x1700003A
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x02000036
  private sealed class <GetBaseClasses>d__55
  {
    // 0x04000145
    int <>1__state;
    // 0x04000146
    System.Type <>2__current;
    // 0x04000147
    int <>l__initialThreadId;
    // 0x04000148
    System.Type type;
    // 0x04000149
    System.Type <>3__type;
    // 0x0400014A
    bool includeSelf;
    // 0x0400014B
    bool <>3__includeSelf;
    // 0x0400014C
    System.Type <current>5__2;
    // 0x060001FC  slot 65535  RVA 0x04F1C2A4
    public void .ctor(int <>1__state);
    // 0x060001FD  slot 7  RVA 0x04F1C2DC
    private virtual sealed void System.IDisposable.Dispose();
    // 0x060001FE  slot 8  RVA 0x04F1C2E0
    private virtual sealed bool MoveNext();
    // 0x060001FF  slot 6  RVA 0x04F1C498
    private virtual sealed System.Type System.Collections.Generic.IEnumerator<System.Type>.get_Current();
    // 0x06000200  slot 10  RVA 0x04F1C4A0
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000201  slot 9  RVA 0x04F1C4E0
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x06000202  slot 4  RVA 0x04F1C4E8
    private virtual sealed System.Collections.Generic.IEnumerator<System.Type> System.Collections.Generic.IEnumerable<System.Type>.GetEnumerator();
    // 0x06000203  slot 5  RVA 0x04F1C598
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x1700003B
    public T System.Collections.Generic.IEnumerator<System.Type>.Current { get; set; }
    // 0x1700003C
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x02000037
  private sealed class <GetCustomAttributes>d__64`1
  {
    // 0x0400014D
    int <>1__state;
    // 0x0400014E
    T <>2__current;
    // 0x0400014F
    int <>l__initialThreadId;
    // 0x04000150
    System.Type type;
    // 0x04000151
    System.Type <>3__type;
    // 0x04000152
    bool inherit;
    // 0x04000153
    bool <>3__inherit;
    // 0x04000154
    object[] <attrs>5__2;
    // 0x04000155
    int <i>5__3;
    // 0x06000204  slot 65535  no body
    public void .ctor(int <>1__state);
    // 0x06000205  slot 7  no body
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000206  slot 8  no body
    private virtual sealed bool MoveNext();
    // 0x06000207  slot 6  no body
    private virtual sealed T System.Collections.Generic.IEnumerator<T>.get_Current();
    // 0x06000208  slot 10  no body
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000209  slot 9  no body
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x0600020A  slot 4  no body
    private virtual sealed System.Collections.Generic.IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator();
    // 0x0600020B  slot 5  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x1700003D
    public T System.Collections.Generic.IEnumerator<T>.Current { get; set; }
    // 0x1700003E
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace Sirenix.Utilities
{
  // token 0x0200002E
  public sealed interface TypeExtensions
  {
    // 0x04000109
    System.Func<float, float, bool> FloatEqualityComparerFunc;
    // 0x0400010A
    System.Func<double, double, bool> DoubleEqualityComparerFunc;
    // 0x0400010B
    System.Func<UnityEngine.Quaternion, UnityEngine.Quaternion, bool> QuaternionEqualityComparerFunc;
    // 0x0400010C
    object GenericConstraintsSatisfaction_LOCK;
    // 0x0400010D
    System.Collections.Generic.Dictionary<System.Type, System.Type> GenericConstraintsSatisfactionInferredParameters;
    // 0x0400010E
    System.Collections.Generic.Dictionary<System.Type, System.Type> GenericConstraintsSatisfactionResolvedMap;
    // 0x0400010F
    System.Collections.Generic.HashSet<System.Type> GenericConstraintsSatisfactionProcessedParams;
    // 0x04000110
    System.Collections.Generic.HashSet<System.Type> GenericConstraintsSatisfactionTypesToCheck;
    // 0x04000111
    System.Collections.Generic.List<System.Type> GenericConstraintsSatisfactionTypesToCheck_ToAdd;
    // 0x04000112
    System.Type GenericListInterface;
    // 0x04000113
    System.Type GenericCollectionInterface;
    // 0x04000114
    object WeaklyTypedTypeCastDelegates_LOCK;
    // 0x04000115
    object StronglyTypedTypeCastDelegates_LOCK;
    // 0x04000116
    Sirenix.Utilities.DoubleLookupDictionary<System.Type, System.Type, System.Func<object, object>> WeaklyTypedTypeCastDelegates;
    // 0x04000117
    Sirenix.Utilities.DoubleLookupDictionary<System.Type, System.Type, System.Delegate> StronglyTypedTypeCastDelegates;
    // 0x04000118
    System.Type[] TwoLengthTypeArray_Cached;
    // 0x04000119
    System.Collections.Generic.Stack<System.Type> GenericArgumentsContainsTypes_ArgsToCheckCached;
    // 0x0400011A
    System.Collections.Generic.HashSet<string> ReservedCSharpKeywords;
    // 0x0400011B
    System.Collections.Generic.Dictionary<string, string> TypeNameAlternatives;
    // 0x0400011C
    object CachedNiceNames_LOCK;
    // 0x0400011D
    System.Collections.Generic.Dictionary<System.Type, string> CachedNiceNames;
    // 0x0400011E
    System.Type VoidPointerType;
    // 0x0400011F
    System.Collections.Generic.Dictionary<System.Type, System.Collections.Generic.HashSet<System.Type>> PrimitiveImplicitCasts;
    // 0x04000120
    System.Collections.Generic.HashSet<System.Type> ExplicitCastIntegrals;
    // 0x06000196  slot 65535  RVA 0x0475E510
    private static string GetCachedNiceName(System.Type type);
    // 0x06000197  slot 65535  RVA 0x0475E6E0
    private static string CreateNiceName(System.Type type);
    // 0x06000198  slot 65535  RVA 0x0475EE08
    private static bool HasCastDefined(System.Type from, System.Type to, bool requireImplicitCast);
    // 0x06000199  slot 65535  RVA 0x0475FD3C
    public static bool IsValidIdentifier(string identifier);
    // 0x0600019A  slot 65535  RVA 0x0475FF64
    private static bool IsValidIdentifierStartCharacter(char c);
    // 0x0600019B  slot 65535  RVA 0x04760000
    private static bool IsValidIdentifierPartCharacter(char c);
    // 0x0600019C  slot 65535  RVA 0x0475F31C
    public static bool IsCastableTo(System.Type from, System.Type to, bool requireImplicitCast);
    // 0x0600019D  slot 65535  RVA 0x047600B0
    public static System.Func<object, object> GetCastMethodDelegate(System.Type from, System.Type to, bool requireImplicitCast);
    // 0x0600019E  slot 65535  no body
    public static System.Func<TFrom, TTo> GetCastMethodDelegate(bool requireImplicitCast);
    // 0x0600019F  slot 65535  RVA 0x0475F4CC
    public static System.Reflection.MethodInfo GetCastMethod(System.Type from, System.Type to, bool requireImplicitCast);
    // 0x060001A0  slot 65535  RVA 0x0476036C
    private static bool FloatEqualityComparer(float a, float b);
    // 0x060001A1  slot 65535  RVA 0x047603B8
    private static bool DoubleEqualityComparer(double a, double b);
    // 0x060001A2  slot 65535  RVA 0x04760468
    private static bool QuaternionEqualityComparer(UnityEngine.Quaternion a, UnityEngine.Quaternion b);
    // 0x060001A3  slot 65535  no body
    public static System.Func<T, T, bool> GetEqualityComparerDelegate();
    // 0x060001A4  slot 65535  no body
    public static T GetAttribute(System.Type type, bool inherit);
    // 0x060001A5  slot 65535  RVA 0x04760498
    public static bool ImplementsOrInherits(System.Type type, System.Type to);
    // 0x060001A6  slot 65535  RVA 0x047604C4
    public static bool ImplementsOpenGenericType(System.Type candidateType, System.Type openGenericType);
    // 0x060001A7  slot 65535  RVA 0x04753ACC
    public static bool ImplementsOpenGenericInterface(System.Type candidateType, System.Type openGenericInterfaceType);
    // 0x060001A8  slot 65535  RVA 0x0476057C
    public static bool ImplementsOpenGenericClass(System.Type candidateType, System.Type openGenericType);
    // 0x060001A9  slot 65535  RVA 0x047606CC
    public static System.Type[] GetArgumentsOfInheritedOpenGenericType(System.Type candidateType, System.Type openGenericType);
    // 0x060001AA  slot 65535  RVA 0x04760784
    public static System.Type[] GetArgumentsOfInheritedOpenGenericClass(System.Type candidateType, System.Type openGenericType);
    // 0x060001AB  slot 65535  RVA 0x04753C5C
    public static System.Type[] GetArgumentsOfInheritedOpenGenericInterface(System.Type candidateType, System.Type openGenericInterfaceType);
    // 0x060001AC  slot 65535  RVA 0x047608E8
    public static System.Reflection.MethodInfo GetOperatorMethod(System.Type type, Sirenix.Utilities.Operator op, System.Type leftOperand, System.Type rightOperand);
    // 0x060001AD  slot 65535  RVA 0x0476102C
    public static System.Reflection.MethodInfo GetOperatorMethod(System.Type type, Sirenix.Utilities.Operator op);
    // 0x060001AE  slot 65535  RVA 0x047613BC
    public static System.Reflection.MethodInfo[] GetOperatorMethods(System.Type type, Sirenix.Utilities.Operator op);
    // 0x060001AF  slot 65535  RVA 0x04761768
    public static System.Collections.Generic.IEnumerable<System.Reflection.MemberInfo> GetAllMembers(System.Type type, System.Reflection.BindingFlags flags);
    // 0x060001B0  slot 65535  RVA 0x04754C9C
    public static System.Collections.Generic.IEnumerable<System.Reflection.MemberInfo> GetAllMembers(System.Type type, string name, System.Reflection.BindingFlags flags);
    // 0x060001B1  slot 65535  no body
    public static System.Collections.Generic.IEnumerable<T> GetAllMembers(System.Type type, System.Reflection.BindingFlags flags);
    // 0x060001B2  slot 65535  RVA 0x047617E4
    public static System.Type GetGenericBaseType(System.Type type, System.Type baseType);
    // 0x060001B3  slot 65535  RVA 0x04761860
    public static System.Type GetGenericBaseType(System.Type type, System.Type baseType, int depthCount);
    // 0x060001B4  slot 65535  RVA 0x04761D18
    public static System.Collections.Generic.IEnumerable<System.Type> GetBaseTypes(System.Type type, bool includeSelf);
    // 0x060001B5  slot 65535  RVA 0x04761E5C
    public static System.Collections.Generic.IEnumerable<System.Type> GetBaseClasses(System.Type type, bool includeSelf);
    // 0x060001B6  slot 65535  RVA 0x0475ED1C
    private static string TypeNameGauntlet(System.Type type);
    // 0x060001B7  slot 65535  RVA 0x047533B4
    public static string GetNiceName(System.Type type);
    // 0x060001B8  slot 65535  RVA 0x04761EDC
    public static string GetNiceFullName(System.Type type);
    // 0x060001B9  slot 65535  RVA 0x04762030
    public static string GetCompilableNiceName(System.Type type);
    // 0x060001BA  slot 65535  RVA 0x04762118
    public static string GetCompilableNiceFullName(System.Type type);
    // 0x060001BB  slot 65535  no body
    public static T GetCustomAttribute(System.Type type, bool inherit);
    // 0x060001BC  slot 65535  no body
    public static T GetCustomAttribute(System.Type type);
    // 0x060001BD  slot 65535  no body
    public static System.Collections.Generic.IEnumerable<T> GetCustomAttributes(System.Type type);
    // 0x060001BE  slot 65535  no body
    public static System.Collections.Generic.IEnumerable<T> GetCustomAttributes(System.Type type, bool inherit);
    // 0x060001BF  slot 65535  no body
    public static bool IsDefined(System.Type type);
    // 0x060001C0  slot 65535  no body
    public static bool IsDefined(System.Type type, bool inherit);
    // 0x060001C1  slot 65535  no body
    public static bool InheritsFrom(System.Type type);
    // 0x060001C2  slot 65535  RVA 0x0475EB30
    public static bool InheritsFrom(System.Type type, System.Type baseType);
    // 0x060001C3  slot 65535  RVA 0x04762200
    public static int GetInheritanceDistance(System.Type type, System.Type baseType);
    // 0x060001C4  slot 65535  RVA 0x047626B4
    public static bool HasParamaters(System.Reflection.MethodInfo methodInfo, System.Collections.Generic.IList<System.Type> paramTypes, bool inherit);
    // 0x060001C5  slot 65535  RVA 0x04754A84
    public static System.Type GetReturnType(System.Reflection.MemberInfo memberInfo);
    // 0x060001C6  slot 65535  RVA 0x047629A4
    public static object GetMemberValue(System.Reflection.MemberInfo member, object obj);
    // 0x060001C7  slot 65535  RVA 0x04762B28
    public static void SetMemberValue(System.Reflection.MemberInfo member, object obj, object value);
    // 0x060001C8  slot 65535  RVA 0x04762D7C
    public static bool TryInferGenericParameters(System.Type genericTypeDefinition, System.Type[] inferredParams, System.Type[] knownParameters);
    // 0x060001C9  slot 65535  RVA 0x04763F30
    public static bool AreGenericConstraintsSatisfiedBy(System.Type genericType, System.Type[] parameters);
    // 0x060001CA  slot 65535  RVA 0x04764314
    public static bool AreGenericConstraintsSatisfiedBy(System.Reflection.MethodBase genericMethod, System.Type[] parameters);
    // 0x060001CB  slot 65535  RVA 0x047640BC
    public static bool AreGenericConstraintsSatisfiedBy(System.Type[] definitions, System.Type[] parameters);
    // 0x060001CC  slot 65535  RVA 0x04764DC8
    public static bool GenericParameterIsFulfilledBy(System.Type genericParameterDefinition, System.Type parameterType);
    // 0x060001CD  slot 65535  RVA 0x04764474
    private static bool GenericParameterIsFulfilledBy(System.Type genericParameterDefinition, System.Type parameterType, System.Collections.Generic.Dictionary<System.Type, System.Type> resolvedMap, System.Collections.Generic.HashSet<System.Type> processedParams);
    // 0x060001CE  slot 65535  RVA 0x04764F4C
    public static string GetGenericConstraintsString(System.Type type, bool useFullTypeNames);
    // 0x060001CF  slot 65535  RVA 0x0476520C
    public static string GetGenericParameterConstraintsString(System.Type type, bool useFullTypeNames);
    // 0x060001D0  slot 65535  RVA 0x047656D8
    public static bool GenericArgumentsContainsTypes(System.Type type, System.Type[] types);
    // 0x060001D1  slot 65535  RVA 0x04763D0C
    public static bool IsFullyConstructedGenericType(System.Type type);
    // 0x060001D2  slot 65535  RVA 0x04765CAC
    public static bool IsNullableType(System.Type type);
    // 0x060001D3  slot 65535  RVA 0x04765D10
    public static ulong GetEnumBitmask(object value, System.Type enumType);
    // 0x060001D4  slot 65535  RVA 0x04765F34
    public static bool IsCSharpKeyword(string identifier);
    // 0x060001D5  slot 65535  RVA 0x04765FC0
    public static System.Type[] SafeGetTypes(System.Reflection.Assembly assembly);
    // 0x060001D6  slot 65535  RVA 0x047660B0
    public static bool SafeIsDefined(System.Reflection.Assembly assembly, System.Type attribute, bool inherit);
    // 0x060001D7  slot 65535  RVA 0x0476615C
    public static object[] SafeGetCustomAttributes(System.Reflection.Assembly assembly, System.Type type, bool inherit);
    // 0x060001D8  slot 65535  RVA 0x04766218
    private static void .cctor();
  }
}

namespace Sirenix.Utilities
{
  // token 0x02000038
  public sealed interface UnityExtensions
  {
    // 0x04000156
    Sirenix.Utilities.ValueGetter<UnityEngine.Object, System.IntPtr> UnityObjectCachedPtrFieldGetter;
    // 0x0600020C  slot 65535  RVA 0x04F189F4
    private static void .cctor();
    // 0x0600020D  slot 65535  RVA 0x04F18B24
    public static bool SafeIsUnityNull(UnityEngine.Object obj);
  }
}

namespace Sirenix.Utilities
{
  // token 0x02000039
  public sealed interface ArrayUtilities
  {
    // 0x0600020E  slot 65535  no body
    public static T[] CreateNewArrayWithAddedElement(T[] array, T value);
    // 0x0600020F  slot 65535  no body
    public static T[] CreateNewArrayWithInsertedElement(T[] array, int index, T value);
    // 0x06000210  slot 65535  no body
    public static T[] CreateNewArrayWithRemovedElement(T[] array, int index);
  }
}

  // token 0x0200003B
  private sealed enum PathStepType
  {
    // 0x0400015D
    int value__;
    // 0x0400015E
    PathStepType Member;
    // 0x0400015F
    PathStepType WeakListElement;
    // 0x04000160
    PathStepType StrongListElement;
    // 0x04000161
    PathStepType ArrayElement;
  }

  // token 0x0200003C
  private sealed struct PathStep
  {
    // 0x04000162
    PathStepType StepType;
    // 0x04000163
    System.Reflection.MemberInfo Member;
    // 0x04000164
    int ElementIndex;
    // 0x04000165
    System.Type ElementType;
    // 0x04000166
    System.Reflection.MethodInfo StrongListGetItemMethod;
    // 0x06000226  slot 65535  RVA 0x04F1A76C
    public void .ctor(System.Reflection.MemberInfo member);
    // 0x06000227  slot 65535  RVA 0x04F1A784
    public void .ctor(int elementIndex);
    // 0x06000228  slot 65535  RVA 0x04F1A79C
    public void .ctor(int elementIndex, System.Type strongListElementType, bool isArray);
  }

  // token 0x0200003D
  private sealed class <>c__DisplayClass11_0`1
  {
    // 0x04000167
    System.Func<object, object> del;
    // 0x06000229  slot 65535  no body
    public void .ctor();
    // 0x0600022A  slot 65535  no body
    internal TResult <CreateWeakInstanceValueGetter>b__0(object obj);
  }

  // token 0x0200003E
  private sealed class <>c__DisplayClass12_0`1
  {
    // 0x04000168
    System.Func<object> slowDelegate;
    // 0x0600022B  slot 65535  no body
    public void .ctor();
    // 0x0600022C  slot 65535  no body
    internal TResult <CreateValueGetter>b__0();
  }

  // token 0x0200003F
  private sealed class <>c__DisplayClass13_0`2
  {
    // 0x04000169
    System.Func<object, object> slowDelegate;
    // 0x0600022D  slot 65535  no body
    public void .ctor();
    // 0x0600022E  slot 65535  no body
    internal TResult <CreateValueGetter>b__0(TTarget target);
  }

  // token 0x02000040
  private sealed class <>c__DisplayClass14_0`2
  {
    // 0x0400016A
    System.Func<TTarget, TResult> func;
    // 0x0600022F  slot 65535  no body
    public void .ctor();
    // 0x06000230  slot 65535  no body
    internal object <CreateWeakAliasForInstanceGetDelegate1>b__0(object obj);
  }

  // token 0x02000041
  private sealed class <>c__DisplayClass15_0`2
  {
    // 0x0400016B
    System.Func<TTarget, TResult> func;
    // 0x06000231  slot 65535  no body
    public void .ctor();
    // 0x06000232  slot 65535  no body
    internal TResult <CreateWeakAliasForInstanceGetDelegate2>b__0(object obj);
  }

  // token 0x02000042
  private sealed class <>c__DisplayClass16_0`1
  {
    // 0x0400016C
    System.Func<TResult> func;
    // 0x06000233  slot 65535  no body
    public void .ctor();
    // 0x06000234  slot 65535  no body
    internal object <CreateWeakAliasForStaticGetDelegate>b__0();
  }

  // token 0x02000043
  private sealed class <>c__DisplayClass17_0`2
  {
    // 0x0400016D
    System.Action<TTarget, TArg1> func;
    // 0x06000235  slot 65535  no body
    public void .ctor();
    // 0x06000236  slot 65535  no body
    internal void <CreateWeakAliasForInstanceSetDelegate1>b__0(object obj, object arg);
  }

  // token 0x02000044
  private sealed class <>c__DisplayClass18_0`2
  {
    // 0x0400016E
    System.Action<TTarget, TArg1> func;
    // 0x06000237  slot 65535  no body
    public void .ctor();
    // 0x06000238  slot 65535  no body
    internal void <CreateWeakAliasForInstanceSetDelegate2>b__0(object obj, TArg1 arg);
  }

  // token 0x02000045
  private sealed class <>c__DisplayClass19_0`1
  {
    // 0x0400016F
    System.Action<TArg1> func;
    // 0x06000239  slot 65535  no body
    public void .ctor();
    // 0x0600023A  slot 65535  no body
    internal void <CreateWeakAliasForStaticSetDelegate>b__0(object arg);
  }

  // token 0x02000046
  private sealed class <>c__DisplayClass21_0
  {
    // 0x04000170
    System.Collections.Generic.List<PathStep> memberPath;
    // 0x0600023B  slot 65535  RVA 0x04F1A37C
    public void .ctor();
    // 0x0600023C  slot 65535  RVA 0x04F1A384
    internal object <CreateSlowDeepStaticValueGetterDelegate>b__0();
  }

  // token 0x02000047
  private sealed class <>c__DisplayClass22_0
  {
    // 0x04000171
    System.Collections.Generic.List<PathStep> memberPath;
    // 0x0600023D  slot 65535  RVA 0x04F1A498
    public void .ctor();
    // 0x0600023E  slot 65535  RVA 0x04F1A4A0
    internal object <CreateSlowDeepInstanceValueGetterDelegate>b__0(object instance);
  }

  // token 0x02000048
  private sealed class <>c__DisplayClass23_0
  {
    // 0x04000172
    System.Collections.Generic.List<PathStep> memberPath;
    // 0x0600023F  slot 65535  RVA 0x04F1A5B4
    public void .ctor();
    // 0x06000240  slot 65535  RVA 0x04F1A5BC
    internal void <CreateSlowDeepInstanceValueSetterDelegate>b__0(object instance, object arg);
  }

namespace Sirenix.Utilities
{
  // token 0x0200003A
  public sealed interface DeepReflection
  {
    // 0x04000157
    System.Reflection.MethodInfo WeakListGetItem;
    // 0x04000158
    System.Reflection.MethodInfo WeakListSetItem;
    // 0x04000159
    System.Reflection.MethodInfo CreateWeakAliasForInstanceGetDelegate1MethodInfo;
    // 0x0400015A
    System.Reflection.MethodInfo CreateWeakAliasForInstanceGetDelegate2MethodInfo;
    // 0x0400015B
    System.Reflection.MethodInfo CreateWeakAliasForStaticGetDelegateMethodInfo;
    // 0x0400015C
    System.Reflection.MethodInfo CreateWeakAliasForInstanceSetDelegate1MethodInfo;
    // 0x06000211  slot 65535  RVA 0x04751D64
    public static System.Func<object> CreateWeakStaticValueGetter(System.Type rootType, System.Type resultType, string path, bool allowEmit);
    // 0x06000212  slot 65535  RVA 0x04752A30
    public static System.Func<object, object> CreateWeakInstanceValueGetter(System.Type rootType, System.Type resultType, string path, bool allowEmit);
    // 0x06000213  slot 65535  RVA 0x04752C64
    public static System.Action<object, object> CreateWeakInstanceValueSetter(System.Type rootType, System.Type argType, string path, bool allowEmit);
    // 0x06000214  slot 65535  no body
    public static System.Func<object, TResult> CreateWeakInstanceValueGetter(System.Type rootType, string path, bool allowEmit);
    // 0x06000215  slot 65535  no body
    public static System.Func<TResult> CreateValueGetter(System.Type rootType, string path, bool allowEmit);
    // 0x06000216  slot 65535  no body
    public static System.Func<TTarget, TResult> CreateValueGetter(string path, bool allowEmit);
    // 0x06000217  slot 65535  no body
    private static System.Func<object, object> CreateWeakAliasForInstanceGetDelegate1(System.Func<TTarget, TResult> func);
    // 0x06000218  slot 65535  no body
    private static System.Func<object, TResult> CreateWeakAliasForInstanceGetDelegate2(System.Func<TTarget, TResult> func);
    // 0x06000219  slot 65535  no body
    private static System.Func<object> CreateWeakAliasForStaticGetDelegate(System.Func<TResult> func);
    // 0x0600021A  slot 65535  no body
    private static System.Action<object, object> CreateWeakAliasForInstanceSetDelegate1(System.Action<TTarget, TArg1> func);
    // 0x0600021B  slot 65535  no body
    private static System.Action<object, TArg1> CreateWeakAliasForInstanceSetDelegate2(System.Action<TTarget, TArg1> func);
    // 0x0600021C  slot 65535  no body
    private static System.Action<object> CreateWeakAliasForStaticSetDelegate(System.Action<TArg1> func);
    // 0x0600021D  slot 65535  RVA 0x04752E98
    private static System.Delegate CreateEmittedDeepValueGetterDelegate(string path, System.Type rootType, System.Type resultType, System.Collections.Generic.List<PathStep> memberPath, bool rootIsStatic);
    // 0x0600021E  slot 65535  RVA 0x04752970
    private static System.Func<object> CreateSlowDeepStaticValueGetterDelegate(System.Collections.Generic.List<PathStep> memberPath);
    // 0x0600021F  slot 65535  RVA 0x04752BA4
    private static System.Func<object, object> CreateSlowDeepInstanceValueGetterDelegate(System.Collections.Generic.List<PathStep> memberPath);
    // 0x06000220  slot 65535  RVA 0x04752DD8
    private static System.Action<object, object> CreateSlowDeepInstanceValueSetterDelegate(System.Collections.Generic.List<PathStep> memberPath);
    // 0x06000221  slot 65535  RVA 0x04752EEC
    private static object SlowGetMemberValue(PathStep step, object instance);
    // 0x06000222  slot 65535  RVA 0x047534C0
    private static void SlowSetMemberValue(PathStep step, object instance, object value);
    // 0x06000223  slot 65535  RVA 0x04751ED8
    private static System.Collections.Generic.List<PathStep> GetMemberPath(System.Type rootType, System.Type resultType, string path, bool rootIsStatic, bool isSet);
    // 0x06000224  slot 65535  RVA 0x04753F60
    private static System.Reflection.MemberInfo GetStepMember(System.Type owningType, string name, bool expectMethod);
    // 0x06000225  slot 65535  RVA 0x04754DD4
    private static void .cctor();
  }
}

namespace Sirenix.Utilities
{
  // token 0x02000049
  public class DoubleLookupDictionary`3 : System.Collections.Generic.Dictionary<TFirstKey, System.Collections.Generic.Dictionary<TSecondKey, TValue>>
  {
    // 0x04000173
    System.Collections.Generic.IEqualityComparer<TSecondKey> secondKeyComparer;
    // 0x06000241  slot 65535  no body
    public void .ctor();
    // 0x06000242  slot 65535  no body
    public void .ctor(System.Collections.Generic.IEqualityComparer<TFirstKey> firstKeyComparer, System.Collections.Generic.IEqualityComparer<TSecondKey> secondKeyComparer);
    // 0x06000243  slot 65535  no body
    public System.Collections.Generic.Dictionary<TSecondKey, TValue> get_Item(TFirstKey firstKey);
    // 0x06000244  slot 65535  no body
    public int InnerCount(TFirstKey firstKey);
    // 0x06000245  slot 65535  no body
    public int TotalInnerCount();
    // 0x06000246  slot 65535  no body
    public bool ContainsKeys(TFirstKey firstKey, TSecondKey secondKey);
    // 0x06000247  slot 65535  no body
    public bool TryGetInnerValue(TFirstKey firstKey, TSecondKey secondKey, TValue value);
    // 0x06000248  slot 65535  no body
    public TValue AddInner(TFirstKey firstKey, TSecondKey secondKey, TValue value);
    // 0x06000249  slot 65535  no body
    public bool RemoveInner(TFirstKey firstKey, TSecondKey secondKey);
    // 0x0600024A  slot 65535  no body
    public void RemoveWhere(System.Func<TValue, bool> predicate);
    // 0x1700003F
    public T Item { get; set; }
  }
}

namespace Sirenix.Utilities
{
  // token 0x0200004A
  public sealed class WeakValueGetter : System.MulticastDelegate
  {
    // 0x0600024B  slot 65535  RVA 0x04F19D90
    public void .ctor(object object, System.IntPtr method);
    // 0x0600024C  slot 13  RVA 0x04F19DF0
    public virtual object Invoke(object instance);
    // 0x0600024D  slot 14  RVA 0x04F1A028
    public virtual System.IAsyncResult BeginInvoke(object instance, System.AsyncCallback callback, object object);
    // 0x0600024E  slot 15  RVA 0x04F1A050
    public virtual object EndInvoke(object instance, System.IAsyncResult result);
  }
}

namespace Sirenix.Utilities
{
  // token 0x0200004B
  public sealed class WeakValueSetter : System.MulticastDelegate
  {
    // 0x0600024F  slot 65535  RVA 0x04F1A078
    public void .ctor(object object, System.IntPtr method);
    // 0x06000250  slot 13  RVA 0x04F1A0D8
    public virtual void Invoke(object instance, object value);
    // 0x06000251  slot 14  RVA 0x04F1A320
    public virtual System.IAsyncResult BeginInvoke(object instance, object value, System.AsyncCallback callback, object object);
    // 0x06000252  slot 15  RVA 0x04F1A354
    public virtual void EndInvoke(object instance, System.IAsyncResult result);
  }
}

namespace Sirenix.Utilities
{
  // token 0x0200004C
  public sealed class WeakValueGetter`1 : System.MulticastDelegate
  {
    // 0x06000253  slot 65535  no body
    public void .ctor(object object, System.IntPtr method);
    // 0x06000254  slot 13  no body
    public virtual FieldType Invoke(object instance);
    // 0x06000255  slot 14  no body
    public virtual System.IAsyncResult BeginInvoke(object instance, System.AsyncCallback callback, object object);
    // 0x06000256  slot 15  no body
    public virtual FieldType EndInvoke(object instance, System.IAsyncResult result);
  }
}

namespace Sirenix.Utilities
{
  // token 0x0200004D
  public sealed class WeakValueSetter`1 : System.MulticastDelegate
  {
    // 0x06000257  slot 65535  no body
    public void .ctor(object object, System.IntPtr method);
    // 0x06000258  slot 13  no body
    public virtual void Invoke(object instance, FieldType value);
    // 0x06000259  slot 14  no body
    public virtual System.IAsyncResult BeginInvoke(object instance, FieldType value, System.AsyncCallback callback, object object);
    // 0x0600025A  slot 15  no body
    public virtual void EndInvoke(object instance, System.IAsyncResult result);
  }
}

namespace Sirenix.Utilities
{
  // token 0x0200004E
  public sealed class ValueGetter`2 : System.MulticastDelegate
  {
    // 0x0600025B  slot 65535  no body
    public void .ctor(object object, System.IntPtr method);
    // 0x0600025C  slot 13  no body
    public virtual FieldType Invoke(InstanceType instance);
    // 0x0600025D  slot 14  no body
    public virtual System.IAsyncResult BeginInvoke(InstanceType instance, System.AsyncCallback callback, object object);
    // 0x0600025E  slot 15  no body
    public virtual FieldType EndInvoke(InstanceType instance, System.IAsyncResult result);
  }
}

namespace Sirenix.Utilities
{
  // token 0x0200004F
  public sealed class ValueSetter`2 : System.MulticastDelegate
  {
    // 0x0600025F  slot 65535  no body
    public void .ctor(object object, System.IntPtr method);
    // 0x06000260  slot 13  no body
    public virtual void Invoke(InstanceType instance, FieldType value);
    // 0x06000261  slot 14  no body
    public virtual System.IAsyncResult BeginInvoke(InstanceType instance, FieldType value, System.AsyncCallback callback, object object);
    // 0x06000262  slot 15  no body
    public virtual void EndInvoke(InstanceType instance, System.IAsyncResult result);
  }
}

  // token 0x02000051
  private sealed class <>c__DisplayClass10_0
  {
    // 0x04000175
    System.Reflection.FieldInfo fieldInfo;
    // 0x0600027F  slot 65535  RVA 0x04F1A908
    public void .ctor();
    // 0x06000280  slot 65535  RVA 0x04F1A910
    internal object <CreateWeakInstanceFieldGetter>b__0(object classInstance);
  }

  // token 0x02000052
  private sealed class <>c__DisplayClass11_0`2
  {
    // 0x04000176
    System.Reflection.FieldInfo fieldInfo;
    // 0x06000281  slot 65535  no body
    public void .ctor();
    // 0x06000282  slot 65535  no body
    internal void <CreateInstanceFieldSetter>b__0(InstanceType classInstance, FieldType value);
  }

  // token 0x02000053
  private sealed class <>c__DisplayClass12_0`1
  {
    // 0x04000177
    System.Reflection.FieldInfo fieldInfo;
    // 0x06000283  slot 65535  no body
    public void .ctor();
    // 0x06000284  slot 65535  no body
    internal void <CreateWeakInstanceFieldSetter>b__0(object classInstance, FieldType value);
  }

  // token 0x02000054
  private sealed class <>c__DisplayClass13_0
  {
    // 0x04000178
    System.Reflection.FieldInfo fieldInfo;
    // 0x06000285  slot 65535  RVA 0x04F1A938
    public void .ctor();
    // 0x06000286  slot 65535  RVA 0x04F1A940
    internal void <CreateWeakInstanceFieldSetter>b__0(object classInstance, object value);
  }

  // token 0x02000055
  private sealed class <>c__DisplayClass14_0
  {
    // 0x04000179
    System.Reflection.PropertyInfo propertyInfo;
    // 0x06000287  slot 65535  RVA 0x04F1A960
    public void .ctor();
    // 0x06000288  slot 65535  RVA 0x04F1A968
    internal object <CreateWeakInstancePropertyGetter>b__0(object classInstance);
  }

  // token 0x02000056
  private sealed class <>c__DisplayClass15_0
  {
    // 0x0400017A
    System.Reflection.PropertyInfo propertyInfo;
    // 0x06000289  slot 65535  RVA 0x04F1A994
    public void .ctor();
    // 0x0600028A  slot 65535  RVA 0x04F1A99C
    internal void <CreateWeakInstancePropertySetter>b__0(object classInstance, object value);
  }

  // token 0x02000057
  private sealed class <>c__DisplayClass16_0`1
  {
    // 0x0400017B
    System.Reflection.PropertyInfo propertyInfo;
    // 0x0600028B  slot 65535  no body
    public void .ctor();
    // 0x0600028C  slot 65535  no body
    internal void <CreateStaticPropertySetter>b__0(PropType value);
  }

  // token 0x02000058
  private sealed class <>c__DisplayClass17_0`1
  {
    // 0x0400017C
    System.Reflection.PropertyInfo propertyInfo;
    // 0x0600028D  slot 65535  no body
    public void .ctor();
    // 0x0600028E  slot 65535  no body
    internal PropType <CreateStaticPropertyGetter>b__0();
  }

  // token 0x02000059
  private sealed class <>c__DisplayClass18_0`2
  {
    // 0x0400017D
    System.Reflection.PropertyInfo propertyInfo;
    // 0x0600028F  slot 65535  no body
    public void .ctor();
    // 0x06000290  slot 65535  no body
    internal void <CreateInstancePropertySetter>b__0(InstanceType classInstance, PropType value);
  }

  // token 0x0200005A
  private sealed class <>c__DisplayClass19_0`2
  {
    // 0x0400017E
    System.Reflection.PropertyInfo propertyInfo;
    // 0x06000291  slot 65535  no body
    public void .ctor();
    // 0x06000292  slot 65535  no body
    internal PropType <CreateInstancePropertyGetter>b__0(InstanceType classInstance);
  }

  // token 0x0200005B
  private sealed class <>c__DisplayClass22_0`1
  {
    // 0x0400017F
    System.Reflection.MethodInfo methodInfo;
    // 0x06000293  slot 65535  no body
    public void .ctor();
    // 0x06000294  slot 65535  no body
    internal void <CreateWeakInstanceMethodCaller>b__0(object classInstance, TArg1 arg);
  }

  // token 0x0200005C
  private sealed class <>c__DisplayClass23_0
  {
    // 0x04000180
    System.Reflection.MethodInfo methodInfo;
    // 0x06000295  slot 65535  RVA 0x04F1A9C8
    public void .ctor();
    // 0x06000296  slot 65535  RVA 0x04F1A9D0
    internal void <CreateWeakInstanceMethodCaller>b__0(object classInstance);
  }

  // token 0x0200005D
  private sealed class <>c__DisplayClass24_0`2
  {
    // 0x04000181
    System.Reflection.MethodInfo methodInfo;
    // 0x06000297  slot 65535  no body
    public void .ctor();
    // 0x06000298  slot 65535  no body
    internal TResult <CreateWeakInstanceMethodCaller>b__0(object classInstance, TArg1 arg1);
  }

  // token 0x0200005E
  private sealed class <>c__DisplayClass25_0`1
  {
    // 0x04000182
    System.Reflection.MethodInfo methodInfo;
    // 0x06000299  slot 65535  no body
    public void .ctor();
    // 0x0600029A  slot 65535  no body
    internal TResult <CreateWeakInstanceMethodCallerFunc>b__0(object classInstance);
  }

  // token 0x0200005F
  private sealed class <>c__DisplayClass26_0`2
  {
    // 0x04000183
    System.Reflection.MethodInfo methodInfo;
    // 0x0600029B  slot 65535  no body
    public void .ctor();
    // 0x0600029C  slot 65535  no body
    internal TResult <CreateWeakInstanceMethodCallerFunc>b__0(object classInstance, TArg arg);
  }

  // token 0x02000060
  private sealed class <>c__DisplayClass4_0`1
  {
    // 0x04000184
    System.Reflection.FieldInfo fieldInfo;
    // 0x0600029D  slot 65535  no body
    public void .ctor();
    // 0x0600029E  slot 65535  no body
    internal FieldType <CreateStaticFieldGetter>b__0();
  }

  // token 0x02000061
  private sealed class <>c__DisplayClass4_1`1
  {
    // 0x04000185
    FieldType value;
    // 0x0600029F  slot 65535  no body
    public void .ctor();
    // 0x060002A0  slot 65535  no body
    internal FieldType <CreateStaticFieldGetter>b__1();
  }

  // token 0x02000062
  private sealed class <>c__DisplayClass5_0
  {
    // 0x04000186
    System.Reflection.FieldInfo fieldInfo;
    // 0x060002A1  slot 65535  RVA 0x04F1A9F0
    public void .ctor();
    // 0x060002A2  slot 65535  RVA 0x04F1A9F8
    internal object <CreateWeakStaticFieldGetter>b__0();
  }

  // token 0x02000063
  private sealed class <>c__DisplayClass6_0`1
  {
    // 0x04000187
    System.Reflection.FieldInfo fieldInfo;
    // 0x060002A3  slot 65535  no body
    public void .ctor();
    // 0x060002A4  slot 65535  no body
    internal void <CreateStaticFieldSetter>b__0(FieldType value);
  }

  // token 0x02000064
  private sealed class <>c__DisplayClass7_0
  {
    // 0x04000188
    System.Reflection.FieldInfo fieldInfo;
    // 0x060002A5  slot 65535  RVA 0x04F1AA20
    public void .ctor();
    // 0x060002A6  slot 65535  RVA 0x04F1AA28
    internal void <CreateWeakStaticFieldSetter>b__0(object value);
  }

  // token 0x02000065
  private sealed class <>c__DisplayClass8_0`2
  {
    // 0x04000189
    System.Reflection.FieldInfo fieldInfo;
    // 0x060002A7  slot 65535  no body
    public void .ctor();
    // 0x060002A8  slot 65535  no body
    internal FieldType <CreateInstanceFieldGetter>b__0(InstanceType classInstance);
  }

  // token 0x02000066
  private sealed class <>c__DisplayClass9_0`1
  {
    // 0x0400018A
    System.Reflection.FieldInfo fieldInfo;
    // 0x060002A9  slot 65535  no body
    public void .ctor();
    // 0x060002AA  slot 65535  no body
    internal FieldType <CreateWeakInstanceFieldGetter>b__0(object classInstance);
  }

namespace Sirenix.Utilities
{
  // token 0x02000050
  public sealed interface EmitUtilities
  {
    // 0x04000174
    System.Reflection.Assembly EngineAssembly;
    // 0x06000263  slot 65535  RVA 0x04754FE8
    public static bool get_CanEmit();
    // 0x06000264  slot 65535  RVA 0x04754FF0
    private static bool EmitIsIllegalForMember(System.Reflection.MemberInfo member);
    // 0x06000265  slot 65535  no body
    public static System.Func<FieldType> CreateStaticFieldGetter(System.Reflection.FieldInfo fieldInfo);
    // 0x06000266  slot 65535  RVA 0x047550FC
    public static System.Func<object> CreateWeakStaticFieldGetter(System.Reflection.FieldInfo fieldInfo);
    // 0x06000267  slot 65535  no body
    public static System.Action<FieldType> CreateStaticFieldSetter(System.Reflection.FieldInfo fieldInfo);
    // 0x06000268  slot 65535  RVA 0x047553A0
    public static System.Action<object> CreateWeakStaticFieldSetter(System.Reflection.FieldInfo fieldInfo);
    // 0x06000269  slot 65535  no body
    public static Sirenix.Utilities.ValueGetter<InstanceType, FieldType> CreateInstanceFieldGetter(System.Reflection.FieldInfo fieldInfo);
    // 0x0600026A  slot 65535  no body
    public static Sirenix.Utilities.WeakValueGetter<FieldType> CreateWeakInstanceFieldGetter(System.Type instanceType, System.Reflection.FieldInfo fieldInfo);
    // 0x0600026B  slot 65535  RVA 0x04755514
    public static Sirenix.Utilities.WeakValueGetter CreateWeakInstanceFieldGetter(System.Type instanceType, System.Reflection.FieldInfo fieldInfo);
    // 0x0600026C  slot 65535  no body
    public static Sirenix.Utilities.ValueSetter<InstanceType, FieldType> CreateInstanceFieldSetter(System.Reflection.FieldInfo fieldInfo);
    // 0x0600026D  slot 65535  no body
    public static Sirenix.Utilities.WeakValueSetter<FieldType> CreateWeakInstanceFieldSetter(System.Type instanceType, System.Reflection.FieldInfo fieldInfo);
    // 0x0600026E  slot 65535  RVA 0x047556E0
    public static Sirenix.Utilities.WeakValueSetter CreateWeakInstanceFieldSetter(System.Type instanceType, System.Reflection.FieldInfo fieldInfo);
    // 0x0600026F  slot 65535  RVA 0x047558AC
    public static Sirenix.Utilities.WeakValueGetter CreateWeakInstancePropertyGetter(System.Type instanceType, System.Reflection.PropertyInfo propertyInfo);
    // 0x06000270  slot 65535  RVA 0x04755C38
    public static Sirenix.Utilities.WeakValueSetter CreateWeakInstancePropertySetter(System.Type instanceType, System.Reflection.PropertyInfo propertyInfo);
    // 0x06000271  slot 65535  no body
    public static System.Action<PropType> CreateStaticPropertySetter(System.Reflection.PropertyInfo propertyInfo);
    // 0x06000272  slot 65535  no body
    public static System.Func<PropType> CreateStaticPropertyGetter(System.Reflection.PropertyInfo propertyInfo);
    // 0x06000273  slot 65535  no body
    public static Sirenix.Utilities.ValueSetter<InstanceType, PropType> CreateInstancePropertySetter(System.Reflection.PropertyInfo propertyInfo);
    // 0x06000274  slot 65535  no body
    public static Sirenix.Utilities.ValueGetter<InstanceType, PropType> CreateInstancePropertyGetter(System.Reflection.PropertyInfo propertyInfo);
    // 0x06000275  slot 65535  no body
    public static System.Func<InstanceType, ReturnType> CreateMethodReturner(System.Reflection.MethodInfo methodInfo);
    // 0x06000276  slot 65535  RVA 0x04755E5C
    public static System.Action CreateStaticMethodCaller(System.Reflection.MethodInfo methodInfo);
    // 0x06000277  slot 65535  no body
    public static System.Action<object, TArg1> CreateWeakInstanceMethodCaller(System.Reflection.MethodInfo methodInfo);
    // 0x06000278  slot 65535  RVA 0x0475619C
    public static System.Action<object> CreateWeakInstanceMethodCaller(System.Reflection.MethodInfo methodInfo);
    // 0x06000279  slot 65535  no body
    public static System.Func<object, TArg1, TResult> CreateWeakInstanceMethodCaller(System.Reflection.MethodInfo methodInfo);
    // 0x0600027A  slot 65535  no body
    public static System.Func<object, TResult> CreateWeakInstanceMethodCallerFunc(System.Reflection.MethodInfo methodInfo);
    // 0x0600027B  slot 65535  no body
    public static System.Func<object, TArg, TResult> CreateWeakInstanceMethodCallerFunc(System.Reflection.MethodInfo methodInfo);
    // 0x0600027C  slot 65535  no body
    public static System.Action<InstanceType> CreateInstanceMethodCaller(System.Reflection.MethodInfo methodInfo);
    // 0x0600027D  slot 65535  no body
    public static System.Action<InstanceType, Arg1> CreateInstanceMethodCaller(System.Reflection.MethodInfo methodInfo);
    // 0x0600027E  slot 65535  RVA 0x047563B4
    private static void .cctor();
    // 0x17000040
    public T CanEmit { get; set; }
  }
}

namespace Sirenix.Utilities
{
  // token 0x02000067
  public sealed interface Flags
  {
    // 0x0400018B
    System.Reflection.BindingFlags AnyVisibility;
    // 0x0400018C
    System.Reflection.BindingFlags InstancePublic;
    // 0x0400018D
    System.Reflection.BindingFlags InstancePrivate;
    // 0x0400018E
    System.Reflection.BindingFlags InstanceAnyVisibility;
    // 0x0400018F
    System.Reflection.BindingFlags StaticPublic;
    // 0x04000190
    System.Reflection.BindingFlags StaticPrivate;
    // 0x04000191
    System.Reflection.BindingFlags StaticAnyVisibility;
    // 0x04000192
    System.Reflection.BindingFlags InstancePublicDeclaredOnly;
    // 0x04000193
    System.Reflection.BindingFlags InstancePrivateDeclaredOnly;
    // 0x04000194
    System.Reflection.BindingFlags InstanceAnyDeclaredOnly;
    // 0x04000195
    System.Reflection.BindingFlags StaticPublicDeclaredOnly;
    // 0x04000196
    System.Reflection.BindingFlags StaticPrivateDeclaredOnly;
    // 0x04000197
    System.Reflection.BindingFlags StaticAnyDeclaredOnly;
    // 0x04000198
    System.Reflection.BindingFlags StaticInstanceAnyVisibility;
    // 0x04000199
    System.Reflection.BindingFlags AllMembers;
  }
}

namespace Sirenix.Utilities
{
  // token 0x02000068
  public interface IGlobalConfigEvents
  {
    // 0x060002AB  slot 0  no body
    public virtual void OnConfigAutoCreated();
    // 0x060002AC  slot 1  no body
    public virtual void OnConfigInstanceFirstAccessed();
  }
}

namespace Sirenix.Utilities
{
  // token 0x02000069
  public interface GlobalConfig`1 : UnityEngine.ScriptableObject
  {
    // 0x0400019A
    Sirenix.Utilities.GlobalConfigAttribute configAttribute;
    // 0x0400019B
    T instance;
    // 0x060002AD  slot 65535  no body
    private static Sirenix.Utilities.GlobalConfigAttribute get_ConfigAttribute();
    // 0x060002AE  slot 65535  no body
    public static bool get_HasInstanceLoaded();
    // 0x060002AF  slot 65535  no body
    public static T get_Instance();
    // 0x060002B0  slot 65535  no body
    public static void LoadInstanceIfAssetExists();
    // 0x060002B1  slot 65535  no body
    public void OpenInEditor();
    // 0x060002B2  slot 6  no body
    protected virtual void OnConfigInstanceFirstAccessed();
    // 0x060002B3  slot 7  no body
    protected virtual void OnConfigAutoCreated();
    // 0x060002B4  slot 4  no body
    private virtual sealed void Sirenix.Utilities.IGlobalConfigEvents.OnConfigAutoCreated();
    // 0x060002B5  slot 5  no body
    private virtual sealed void Sirenix.Utilities.IGlobalConfigEvents.OnConfigInstanceFirstAccessed();
    // 0x060002B6  slot 65535  no body
    protected void .ctor();
    // 0x17000041
    public T ConfigAttribute { get; set; }
    // 0x17000042
    public T HasInstanceLoaded { get; set; }
    // 0x17000043
    public T Instance { get; set; }
  }
}

namespace Sirenix.Utilities
{
  // token 0x0200006A
  public sealed interface GlobalConfigUtility`1
  {
    // 0x0400019C
    T instance;
    // 0x060002B7  slot 65535  no body
    public static bool get_HasInstanceLoaded();
    // 0x060002B8  slot 65535  no body
    public static T GetInstance(string defaultAssetFolderPath, string defaultFileNameWithoutExtension);
    // 0x060002B9  slot 65535  no body
    internal static void LoadInstanceIfAssetExists(string assetPath, string defaultFileNameWithoutExtension);
    // 0x17000044
    public T HasInstanceLoaded { get; set; }
  }
}

namespace Sirenix.Utilities
{
  // token 0x0200006B
  public class GlobalConfigAttribute : System.Attribute
  {
    // 0x0400019D
    string assetPath;
    // 0x0400019E
    bool <UseAsset>k__BackingField;
    // 0x060002BA  slot 65535  RVA 0x04756D30
    public string get_FullPath();
    // 0x060002BB  slot 65535  RVA 0x04756D98
    public string get_AssetPath();
    // 0x060002BC  slot 65535  RVA 0x04756EC4
    internal string get_AssetPathWithAssetsPrefix();
    // 0x060002BD  slot 65535  RVA 0x04756F48
    internal string get_AssetPathWithoutAssetsPrefix();
    // 0x060002BE  slot 65535  RVA 0x04756FD4
    public string get_ResourcesPath();
    // 0x060002BF  slot 65535  RVA 0x047570F4
    public bool get_UseAsset();
    // 0x060002C0  slot 65535  RVA 0x047570FC
    public void set_UseAsset(bool value);
    // 0x060002C1  slot 65535  RVA 0x04757088
    public bool get_IsInResourcesFolder();
    // 0x060002C2  slot 65535  RVA 0x04757130
    public void .ctor();
    // 0x060002C3  slot 65535  RVA 0x04757188
    public void .ctor(string assetPath);
    // 0x17000045
    public T FullPath { get; set; }
    // 0x17000046
    public T AssetPath { get; set; }
    // 0x17000047
    public T AssetPathWithAssetsPrefix { get; set; }
    // 0x17000048
    public T AssetPathWithoutAssetsPrefix { get; set; }
    // 0x17000049
    public T ResourcesPath { get; set; }
    // 0x1700004A
    public T UseAsset { get; set; }
    // 0x1700004B
    public T IsInResourcesFolder { get; set; }
  }
}

  // token 0x0200006D
  internal sealed enum GUILayoutOptionType
  {
    // 0x040001A3
    int value__;
    // 0x040001A4
    GUILayoutOptionType Width;
    // 0x040001A5
    GUILayoutOptionType Height;
    // 0x040001A6
    GUILayoutOptionType MinWidth;
    // 0x040001A7
    GUILayoutOptionType MaxHeight;
    // 0x040001A8
    GUILayoutOptionType MaxWidth;
    // 0x040001A9
    GUILayoutOptionType MinHeight;
    // 0x040001AA
    GUILayoutOptionType ExpandHeight;
    // 0x040001AB
    GUILayoutOptionType ExpandWidth;
  }

  // token 0x0200006E
  public sealed class GUILayoutOptionsInstance
  {
    // 0x040001AC
    float value;
    // 0x040001AD
    GUILayoutOptionsInstance Parent;
    // 0x040001AE
    GUILayoutOptionType GUILayoutOptionType;
    // 0x060002CD  slot 65535  RVA 0x04F1AA4C
    private UnityEngine.GUILayoutOption[] GetCachedOptions();
    // 0x060002CE  slot 65535  RVA 0x04F1ADD4
    public static UnityEngine.GUILayoutOption[] op_Implicit(GUILayoutOptionsInstance options);
    // 0x060002CF  slot 65535  RVA 0x04F1AC30
    private UnityEngine.GUILayoutOption[] CreateOptionsArary();
    // 0x060002D0  slot 65535  RVA 0x04F1AB68
    private GUILayoutOptionsInstance Clone();
    // 0x060002D1  slot 65535  RVA 0x04F1ADE8
    internal void .ctor();
    // 0x060002D2  slot 65535  RVA 0x04F1ADF0
    public GUILayoutOptionsInstance Width(float width);
    // 0x060002D3  slot 65535  RVA 0x04F1AEAC
    public GUILayoutOptionsInstance Height(float height);
    // 0x060002D4  slot 65535  RVA 0x04F1AF60
    public GUILayoutOptionsInstance MaxHeight(float height);
    // 0x060002D5  slot 65535  RVA 0x04F1B014
    public GUILayoutOptionsInstance MaxWidth(float width);
    // 0x060002D6  slot 65535  RVA 0x04F1B0C8
    public GUILayoutOptionsInstance MinHeight(float height);
    // 0x060002D7  slot 65535  RVA 0x04F1B17C
    public GUILayoutOptionsInstance MinWidth(float width);
    // 0x060002D8  slot 65535  RVA 0x04F1B230
    public GUILayoutOptionsInstance ExpandHeight(bool expand);
    // 0x060002D9  slot 65535  RVA 0x04F1B318
    public GUILayoutOptionsInstance ExpandWidth(bool expand);
    // 0x060002DA  slot 65535  RVA 0x04F1AEA0
    internal void SetValue(GUILayoutOptionType type, float value);
    // 0x060002DB  slot 65535  RVA 0x04F1B2EC
    internal void SetValue(GUILayoutOptionType type, bool value);
    // 0x060002DC  slot 4  RVA 0x04F1B3D4
    public virtual sealed bool Equals(GUILayoutOptionsInstance other);
    // 0x060002DD  slot 2  RVA 0x04F1B434
    public virtual int GetHashCode();
  }

namespace Sirenix.Utilities
{
  // token 0x0200006C
  public sealed interface GUILayoutOptions
  {
    // 0x0400019F
    int CurrentCacheIndex;
    // 0x040001A0
    GUILayoutOptionsInstance[] GUILayoutOptionsInstanceCache;
    // 0x040001A1
    System.Collections.Generic.Dictionary<GUILayoutOptionsInstance, UnityEngine.GUILayoutOption[]> GUILayoutOptionsCache;
    // 0x040001A2
    UnityEngine.GUILayoutOption[] EmptyGUIOptions;
    // 0x060002C4  slot 65535  RVA 0x047564C8
    private static void .cctor();
    // 0x060002C5  slot 65535  RVA 0x047566E0
    public static GUILayoutOptionsInstance Width(float width);
    // 0x060002C6  slot 65535  RVA 0x047567AC
    public static GUILayoutOptionsInstance Height(float height);
    // 0x060002C7  slot 65535  RVA 0x04756878
    public static GUILayoutOptionsInstance MaxHeight(float height);
    // 0x060002C8  slot 65535  RVA 0x04756944
    public static GUILayoutOptionsInstance MaxWidth(float width);
    // 0x060002C9  slot 65535  RVA 0x04756A10
    public static GUILayoutOptionsInstance MinWidth(float width);
    // 0x060002CA  slot 65535  RVA 0x04756ADC
    public static GUILayoutOptionsInstance MinHeight(float height);
    // 0x060002CB  slot 65535  RVA 0x04756BA8
    public static GUILayoutOptionsInstance ExpandHeight(bool expand);
    // 0x060002CC  slot 65535  RVA 0x04756C6C
    public static GUILayoutOptionsInstance ExpandWidth(bool expand);
  }
}

namespace Sirenix.Utilities
{
  // token 0x0200006F
  public class ImmutableHashSet`1
  {
    // 0x040001AF
    System.Collections.Generic.HashSet<T> hashSet;
    // 0x060002DE  slot 65535  no body
    public void .ctor(System.Collections.Generic.HashSet<T> hashSet);
    // 0x060002DF  slot 65535  no body
    public bool Contains(T item);
    // 0x060002E0  slot 4  no body
    public virtual sealed System.Collections.Generic.IEnumerator<T> GetEnumerator();
    // 0x060002E1  slot 5  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
  }
}

namespace Sirenix.Utilities
{
  // token 0x02000070
  public interface IImmutableList
  {
  }
}

namespace Sirenix.Utilities
{
  // token 0x02000071
  public interface IImmutableList`1
  {
    // 0x060002E2  slot 0  no body
    public virtual T get_Item(int index);
    // 0x1700004C
    public T Item { get; set; }
  }
}

  // token 0x02000073
  private sealed class <System-Collections-Generic-IEnumerable<System-Object>-GetEnumerator>d__25
  {
    // 0x040001B1
    int <>1__state;
    // 0x040001B2
    object <>2__current;
    // 0x040001B3
    Sirenix.Utilities.ImmutableList <>4__this;
    // 0x040001B4
    System.Collections.IEnumerator <>7__wrap1;
    // 0x060002FF  slot 65535  RVA 0x04F1B4D8
    public void .ctor(int <>1__state);
    // 0x06000300  slot 5  RVA 0x04F1B504
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000301  slot 6  RVA 0x04F1B5E8
    private virtual sealed bool MoveNext();
    // 0x06000302  slot 65535  RVA 0x04F1B520
    private void <>m__Finally1();
    // 0x06000303  slot 4  RVA 0x04F1B85C
    private virtual sealed object System.Collections.Generic.IEnumerator<System.Object>.get_Current();
    // 0x06000304  slot 8  RVA 0x04F1B864
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000305  slot 7  RVA 0x04F1B8A4
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x17000055
    public T System.Collections.Generic.IEnumerator<System.Object>.Current { get; set; }
    // 0x17000056
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace Sirenix.Utilities
{
  // token 0x02000072
  public sealed class ImmutableList
  {
    // 0x040001B0
    System.Collections.IList innerList;
    // 0x060002E3  slot 65535  RVA 0x047571B4
    public void .ctor(System.Collections.IList innerList);
    // 0x060002E4  slot 26  RVA 0x0475722C
    public virtual sealed int get_Count();
    // 0x060002E5  slot 11  RVA 0x047572DC
    public virtual sealed bool get_IsFixedSize();
    // 0x060002E6  slot 27  RVA 0x047572E4
    public virtual sealed bool get_IsReadOnly();
    // 0x060002E7  slot 19  RVA 0x047572EC
    public virtual sealed bool get_IsSynchronized();
    // 0x060002E8  slot 18  RVA 0x0475739C
    public virtual sealed object get_SyncRoot();
    // 0x060002E9  slot 5  RVA 0x0475744C
    private virtual sealed object System.Collections.IList.get_Item(int index);
    // 0x060002EA  slot 6  RVA 0x04757508
    private virtual sealed void System.Collections.IList.set_Item(int index, object value);
    // 0x060002EB  slot 21  RVA 0x0475755C
    private virtual sealed object System.Collections.Generic.IList<System.Object>.get_Item(int index);
    // 0x060002EC  slot 22  RVA 0x04757618
    private virtual sealed void System.Collections.Generic.IList<System.Object>.set_Item(int index, object value);
    // 0x060002ED  slot 4  RVA 0x0475766C
    public virtual sealed object get_Item(int index);
    // 0x060002EE  slot 30  RVA 0x04757728
    public virtual sealed bool Contains(object value);
    // 0x060002EF  slot 31  RVA 0x047577E8
    public virtual sealed void CopyTo(object[] array, int arrayIndex);
    // 0x060002F0  slot 16  RVA 0x047578AC
    public virtual sealed void CopyTo(System.Array array, int index);
    // 0x060002F1  slot 65535  RVA 0x04757970
    public System.Collections.IEnumerator GetEnumerator();
    // 0x060002F2  slot 20  RVA 0x04757A1C
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x060002F3  slot 33  RVA 0x04757A20
    private virtual sealed System.Collections.Generic.IEnumerator<object> System.Collections.Generic.IEnumerable<System.Object>.GetEnumerator();
    // 0x060002F4  slot 7  RVA 0x04757A8C
    private virtual sealed int System.Collections.IList.Add(object value);
    // 0x060002F5  slot 9  RVA 0x04757AE0
    private virtual sealed void System.Collections.IList.Clear();
    // 0x060002F6  slot 13  RVA 0x04757B34
    private virtual sealed void System.Collections.IList.Insert(int index, object value);
    // 0x060002F7  slot 14  RVA 0x04757B88
    private virtual sealed void System.Collections.IList.Remove(object value);
    // 0x060002F8  slot 15  RVA 0x04757BDC
    private virtual sealed void System.Collections.IList.RemoveAt(int index);
    // 0x060002F9  slot 23  RVA 0x04757C30
    public virtual sealed int IndexOf(object value);
    // 0x060002FA  slot 25  RVA 0x04757CF0
    private virtual sealed void System.Collections.Generic.IList<System.Object>.RemoveAt(int index);
    // 0x060002FB  slot 24  RVA 0x04757D44
    private virtual sealed void System.Collections.Generic.IList<System.Object>.Insert(int index, object item);
    // 0x060002FC  slot 28  RVA 0x04757D98
    private virtual sealed void System.Collections.Generic.ICollection<System.Object>.Add(object item);
    // 0x060002FD  slot 29  RVA 0x04757DEC
    private virtual sealed void System.Collections.Generic.ICollection<System.Object>.Clear();
    // 0x060002FE  slot 32  RVA 0x04757E40
    private virtual sealed bool System.Collections.Generic.ICollection<System.Object>.Remove(object item);
    // 0x1700004D
    public T Count { get; set; }
    // 0x1700004E
    public T IsFixedSize { get; set; }
    // 0x1700004F
    public T IsReadOnly { get; set; }
    // 0x17000050
    public T IsSynchronized { get; set; }
    // 0x17000051
    public T SyncRoot { get; set; }
    // 0x17000052
    public T System.Collections.IList.Item { get; set; }
    // 0x17000053
    public T System.Collections.Generic.IList<System.Object>.Item { get; set; }
    // 0x17000054
    public T Item { get; set; }
  }
}

namespace Sirenix.Utilities
{
  // token 0x02000074
  public sealed class ImmutableList`1
  {
    // 0x040001B5
    System.Collections.Generic.IList<T> innerList;
    // 0x06000306  slot 65535  no body
    public void .ctor(System.Collections.Generic.IList<T> innerList);
    // 0x06000307  slot 26  no body
    public virtual sealed int get_Count();
    // 0x06000308  slot 19  no body
    private virtual sealed bool System.Collections.ICollection.get_IsSynchronized();
    // 0x06000309  slot 18  no body
    private virtual sealed object System.Collections.ICollection.get_SyncRoot();
    // 0x0600030A  slot 11  no body
    private virtual sealed bool System.Collections.IList.get_IsFixedSize();
    // 0x0600030B  slot 10  no body
    private virtual sealed bool System.Collections.IList.get_IsReadOnly();
    // 0x0600030C  slot 27  no body
    public virtual sealed bool get_IsReadOnly();
    // 0x0600030D  slot 5  no body
    private virtual sealed object System.Collections.IList.get_Item(int index);
    // 0x0600030E  slot 6  no body
    private virtual sealed void System.Collections.IList.set_Item(int index, object value);
    // 0x0600030F  slot 21  no body
    private virtual sealed T System.Collections.Generic.IList<T>.get_Item(int index);
    // 0x06000310  slot 22  no body
    private virtual sealed void System.Collections.Generic.IList<T>.set_Item(int index, T value);
    // 0x06000311  slot 4  no body
    public virtual sealed T get_Item(int index);
    // 0x06000312  slot 30  no body
    public virtual sealed bool Contains(T item);
    // 0x06000313  slot 31  no body
    public virtual sealed void CopyTo(T[] array, int arrayIndex);
    // 0x06000314  slot 33  no body
    public virtual sealed System.Collections.Generic.IEnumerator<T> GetEnumerator();
    // 0x06000315  slot 16  no body
    private virtual sealed void System.Collections.ICollection.CopyTo(System.Array array, int index);
    // 0x06000316  slot 28  no body
    private virtual sealed void System.Collections.Generic.ICollection<T>.Add(T item);
    // 0x06000317  slot 29  no body
    private virtual sealed void System.Collections.Generic.ICollection<T>.Clear();
    // 0x06000318  slot 32  no body
    private virtual sealed bool System.Collections.Generic.ICollection<T>.Remove(T item);
    // 0x06000319  slot 20  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x0600031A  slot 7  no body
    private virtual sealed int System.Collections.IList.Add(object value);
    // 0x0600031B  slot 9  no body
    private virtual sealed void System.Collections.IList.Clear();
    // 0x0600031C  slot 8  no body
    private virtual sealed bool System.Collections.IList.Contains(object value);
    // 0x0600031D  slot 12  no body
    private virtual sealed int System.Collections.IList.IndexOf(object value);
    // 0x0600031E  slot 13  no body
    private virtual sealed void System.Collections.IList.Insert(int index, object value);
    // 0x0600031F  slot 14  no body
    private virtual sealed void System.Collections.IList.Remove(object value);
    // 0x06000320  slot 24  no body
    private virtual sealed void System.Collections.Generic.IList<T>.Insert(int index, T item);
    // 0x06000321  slot 15  no body
    private virtual sealed void System.Collections.IList.RemoveAt(int index);
    // 0x06000322  slot 23  no body
    public virtual sealed int IndexOf(T item);
    // 0x06000323  slot 25  no body
    private virtual sealed void System.Collections.Generic.IList<T>.RemoveAt(int index);
    // 0x17000057
    public T Count { get; set; }
    // 0x17000058
    public T System.Collections.ICollection.IsSynchronized { get; set; }
    // 0x17000059
    public T System.Collections.ICollection.SyncRoot { get; set; }
    // 0x1700005A
    public T System.Collections.IList.IsFixedSize { get; set; }
    // 0x1700005B
    public T System.Collections.IList.IsReadOnly { get; set; }
    // 0x1700005C
    public T IsReadOnly { get; set; }
    // 0x1700005D
    public T System.Collections.IList.Item { get; set; }
    // 0x1700005E
    public T System.Collections.Generic.IList<T>.Item { get; set; }
    // 0x1700005F
    public T Item { get; set; }
  }
}

namespace Sirenix.Utilities
{
  // token 0x02000075
  public sealed class ImmutableList`2
  {
    // 0x040001B6
    TList innerList;
    // 0x06000324  slot 65535  no body
    public void .ctor(TList innerList);
    // 0x06000325  slot 26  no body
    public virtual sealed int get_Count();
    // 0x06000326  slot 19  no body
    private virtual sealed bool System.Collections.ICollection.get_IsSynchronized();
    // 0x06000327  slot 18  no body
    private virtual sealed object System.Collections.ICollection.get_SyncRoot();
    // 0x06000328  slot 11  no body
    private virtual sealed bool System.Collections.IList.get_IsFixedSize();
    // 0x06000329  slot 10  no body
    private virtual sealed bool System.Collections.IList.get_IsReadOnly();
    // 0x0600032A  slot 27  no body
    public virtual sealed bool get_IsReadOnly();
    // 0x0600032B  slot 5  no body
    private virtual sealed object System.Collections.IList.get_Item(int index);
    // 0x0600032C  slot 6  no body
    private virtual sealed void System.Collections.IList.set_Item(int index, object value);
    // 0x0600032D  slot 21  no body
    private virtual sealed TElement System.Collections.Generic.IList<TElement>.get_Item(int index);
    // 0x0600032E  slot 22  no body
    private virtual sealed void System.Collections.Generic.IList<TElement>.set_Item(int index, TElement value);
    // 0x0600032F  slot 4  no body
    public virtual sealed TElement get_Item(int index);
    // 0x06000330  slot 30  no body
    public virtual sealed bool Contains(TElement item);
    // 0x06000331  slot 31  no body
    public virtual sealed void CopyTo(TElement[] array, int arrayIndex);
    // 0x06000332  slot 33  no body
    public virtual sealed System.Collections.Generic.IEnumerator<TElement> GetEnumerator();
    // 0x06000333  slot 16  no body
    private virtual sealed void System.Collections.ICollection.CopyTo(System.Array array, int index);
    // 0x06000334  slot 28  no body
    private virtual sealed void System.Collections.Generic.ICollection<TElement>.Add(TElement item);
    // 0x06000335  slot 29  no body
    private virtual sealed void System.Collections.Generic.ICollection<TElement>.Clear();
    // 0x06000336  slot 32  no body
    private virtual sealed bool System.Collections.Generic.ICollection<TElement>.Remove(TElement item);
    // 0x06000337  slot 20  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x06000338  slot 7  no body
    private virtual sealed int System.Collections.IList.Add(object value);
    // 0x06000339  slot 9  no body
    private virtual sealed void System.Collections.IList.Clear();
    // 0x0600033A  slot 8  no body
    private virtual sealed bool System.Collections.IList.Contains(object value);
    // 0x0600033B  slot 12  no body
    private virtual sealed int System.Collections.IList.IndexOf(object value);
    // 0x0600033C  slot 13  no body
    private virtual sealed void System.Collections.IList.Insert(int index, object value);
    // 0x0600033D  slot 14  no body
    private virtual sealed void System.Collections.IList.Remove(object value);
    // 0x0600033E  slot 24  no body
    private virtual sealed void System.Collections.Generic.IList<TElement>.Insert(int index, TElement item);
    // 0x0600033F  slot 15  no body
    private virtual sealed void System.Collections.IList.RemoveAt(int index);
    // 0x06000340  slot 23  no body
    public virtual sealed int IndexOf(TElement item);
    // 0x06000341  slot 25  no body
    private virtual sealed void System.Collections.Generic.IList<TElement>.RemoveAt(int index);
    // 0x17000060
    public T Count { get; set; }
    // 0x17000061
    public T System.Collections.ICollection.IsSynchronized { get; set; }
    // 0x17000062
    public T System.Collections.ICollection.SyncRoot { get; set; }
    // 0x17000063
    public T System.Collections.IList.IsFixedSize { get; set; }
    // 0x17000064
    public T System.Collections.IList.IsReadOnly { get; set; }
    // 0x17000065
    public T IsReadOnly { get; set; }
    // 0x17000066
    public T System.Collections.IList.Item { get; set; }
    // 0x17000067
    public T System.Collections.Generic.IList<TElement>.Item { get; set; }
    // 0x17000068
    public T Item { get; set; }
  }
}

namespace Sirenix.Utilities
{
  // token 0x02000076
  public sealed interface MathUtilities
  {
    // 0x040001B7
    float ZERO_TOLERANCE;
    // 0x06000342  slot 65535  RVA 0x04757E94
    public static float PointDistanceToLine(UnityEngine.Vector3 point, UnityEngine.Vector3 a, UnityEngine.Vector3 b);
    // 0x06000343  slot 65535  RVA 0x04757EF0
    public static float Hermite(float start, float end, float t);
    // 0x06000344  slot 65535  RVA 0x04757F0C
    public static float StackHermite(float start, float end, float t, int count);
    // 0x06000345  slot 65535  RVA 0x04757F7C
    public static float Fract(float value);
    // 0x06000346  slot 65535  RVA 0x04757FF4
    public static UnityEngine.Vector2 Fract(UnityEngine.Vector2 value);
    // 0x06000347  slot 65535  RVA 0x04758028
    public static UnityEngine.Vector3 Fract(UnityEngine.Vector3 value);
    // 0x06000348  slot 65535  RVA 0x04758078
    public static float BounceEaseInFastOut(float t);
    // 0x06000349  slot 65535  RVA 0x047580AC
    public static float Hermite01(float t);
    // 0x0600034A  slot 65535  RVA 0x047580D0
    public static float StackHermite01(float t, int count);
    // 0x0600034B  slot 65535  RVA 0x0475812C
    public static UnityEngine.Vector3 LerpUnclamped(UnityEngine.Vector3 from, UnityEngine.Vector3 to, float amount);
    // 0x0600034C  slot 65535  RVA 0x04758154
    public static UnityEngine.Vector2 LerpUnclamped(UnityEngine.Vector2 from, UnityEngine.Vector2 to, float amount);
    // 0x0600034D  slot 65535  RVA 0x04758170
    public static float Bounce(float value);
    // 0x0600034E  slot 65535  RVA 0x0475819C
    public static float EaseInElastic(float value, float amplitude, float length);
    // 0x0600034F  slot 65535  RVA 0x04758258
    public static UnityEngine.Vector3 Pow(UnityEngine.Vector3 v, float p);
    // 0x06000350  slot 65535  RVA 0x047582B8
    public static UnityEngine.Vector3 Abs(UnityEngine.Vector3 v);
    // 0x06000351  slot 65535  RVA 0x047582C8
    public static UnityEngine.Vector3 Sign(UnityEngine.Vector3 v);
    // 0x06000352  slot 65535  RVA 0x04758324
    public static float EaseOutElastic(float value, float amplitude, float length);
    // 0x06000353  slot 65535  RVA 0x0475834C
    public static float EaseInOut(float t);
    // 0x06000354  slot 65535  RVA 0x04758390
    public static UnityEngine.Vector3 Clamp(UnityEngine.Vector3 value, UnityEngine.Vector3 min, UnityEngine.Vector3 max);
    // 0x06000355  slot 65535  RVA 0x04758420
    public static UnityEngine.Vector2 Clamp(UnityEngine.Vector2 value, UnityEngine.Vector2 min, UnityEngine.Vector2 max);
    // 0x06000356  slot 65535  RVA 0x0475847C
    public static int ComputeByteArrayHash(byte[] data);
    // 0x06000357  slot 65535  RVA 0x04758510
    public static UnityEngine.Vector3 InterpolatePoints(UnityEngine.Vector3[] path, float t);
    // 0x06000358  slot 65535  RVA 0x04758748
    public static bool LineIntersectsLine(UnityEngine.Vector2 a1, UnityEngine.Vector2 a2, UnityEngine.Vector2 b1, UnityEngine.Vector2 b2, UnityEngine.Vector2 intersection);
    // 0x06000359  slot 65535  RVA 0x047588A0
    public static UnityEngine.Vector2 InfiniteLineIntersect(UnityEngine.Vector2 ps1, UnityEngine.Vector2 pe1, UnityEngine.Vector2 ps2, UnityEngine.Vector2 pe2);
    // 0x0600035A  slot 65535  RVA 0x04758954
    public static float LineDistToPlane(UnityEngine.Vector3 planeOrigin, UnityEngine.Vector3 planeNormal, UnityEngine.Vector3 lineOrigin, UnityEngine.Vector3 lineDirectionNormalized);
    // 0x0600035B  slot 65535  RVA 0x047589A8
    public static float RayDistToPlane(UnityEngine.Ray ray, UnityEngine.Plane plane);
    // 0x0600035C  slot 65535  RVA 0x04758A84
    public static UnityEngine.Vector2 RotatePoint(UnityEngine.Vector2 point, float degrees);
    // 0x0600035D  slot 65535  RVA 0x04758AE4
    public static UnityEngine.Vector2 RotatePoint(UnityEngine.Vector2 point, UnityEngine.Vector2 around, float degrees);
    // 0x0600035E  slot 65535  RVA 0x04758B64
    public static float SmoothStep(float a, float b, float t);
    // 0x0600035F  slot 65535  RVA 0x04758B9C
    public static float LinearStep(float a, float b, float t);
    // 0x06000360  slot 65535  RVA 0x04758BB0
    public static double Wrap(double value, double min, double max);
    // 0x06000361  slot 65535  RVA 0x04758C94
    public static float Wrap(float value, float min, float max);
    // 0x06000362  slot 65535  RVA 0x04758D78
    public static int Wrap(int value, int min, int max);
    // 0x06000363  slot 65535  RVA 0x04758E48
    public static double RoundBasedOnMinimumDifference(double valueToRound, double minDifference);
    // 0x06000364  slot 65535  RVA 0x04758EF8
    public static double DiscardLeastSignificantDecimal(double v);
    // 0x06000365  slot 65535  RVA 0x0475906C
    public static float ClampWrapAngle(float angle, float min, float max);
    // 0x06000366  slot 65535  RVA 0x04759038
    private static int GetNumberOfDecimalsForMinimumDifference(double minDifference);
  }
}

namespace Sirenix.Utilities
{
  // token 0x02000077
  public sealed class MemberAliasFieldInfo : System.Reflection.FieldInfo
  {
    // 0x040001B8
    string FAKE_NAME_SEPARATOR_STRING;
    // 0x040001B9
    System.Reflection.FieldInfo aliasedField;
    // 0x040001BA
    string mangledName;
    // 0x06000367  slot 65535  RVA 0x047591A8
    public void .ctor(System.Reflection.FieldInfo field, string namePrefix);
    // 0x06000368  slot 65535  RVA 0x0475923C
    public void .ctor(System.Reflection.FieldInfo field, string namePrefix, string separatorString);
    // 0x06000369  slot 65535  RVA 0x047592A8
    public System.Reflection.FieldInfo get_AliasedField();
    // 0x0600036A  slot 16  RVA 0x047592B0
    public virtual System.Reflection.Module get_Module();
    // 0x0600036B  slot 15  RVA 0x047592D4
    public virtual int get_MetadataToken();
    // 0x0600036C  slot 8  RVA 0x047592F8
    public virtual string get_Name();
    // 0x0600036D  slot 9  RVA 0x04759300
    public virtual System.Type get_DeclaringType();
    // 0x0600036E  slot 10  RVA 0x04759320
    public virtual System.Type get_ReflectedType();
    // 0x0600036F  slot 19  RVA 0x04759340
    public virtual System.Type get_FieldType();
    // 0x06000370  slot 18  RVA 0x04759364
    public virtual System.RuntimeFieldHandle get_FieldHandle();
    // 0x06000371  slot 17  RVA 0x04759388
    public virtual System.Reflection.FieldAttributes get_Attributes();
    // 0x06000372  slot 11  RVA 0x047593AC
    public virtual object[] GetCustomAttributes(bool inherit);
    // 0x06000373  slot 12  RVA 0x047593D0
    public virtual object[] GetCustomAttributes(System.Type attributeType, bool inherit);
    // 0x06000374  slot 13  RVA 0x047593F4
    public virtual bool IsDefined(System.Type attributeType, bool inherit);
    // 0x06000375  slot 20  RVA 0x0475941C
    public virtual object GetValue(object obj);
    // 0x06000376  slot 27  RVA 0x04759440
    public virtual void SetValue(object obj, object value, System.Reflection.BindingFlags invokeAttr, System.Reflection.Binder binder, System.Globalization.CultureInfo culture);
    // 0x17000069
    public T AliasedField { get; set; }
    // 0x1700006A
    public T Module { get; set; }
    // 0x1700006B
    public T MetadataToken { get; set; }
    // 0x1700006C
    public T Name { get; set; }
    // 0x1700006D
    public T DeclaringType { get; set; }
    // 0x1700006E
    public T ReflectedType { get; set; }
    // 0x1700006F
    public T FieldType { get; set; }
    // 0x17000070
    public T FieldHandle { get; set; }
    // 0x17000071
    public T Attributes { get; set; }
  }
}

namespace Sirenix.Utilities
{
  // token 0x02000078
  public sealed class MemberAliasMethodInfo : System.Reflection.MethodInfo
  {
    // 0x040001BB
    string FAKE_NAME_SEPARATOR_STRING;
    // 0x040001BC
    System.Reflection.MethodInfo aliasedMethod;
    // 0x040001BD
    string mangledName;
    // 0x06000377  slot 65535  RVA 0x04759464
    public void .ctor(System.Reflection.MethodInfo method, string namePrefix);
    // 0x06000378  slot 65535  RVA 0x047594F8
    public void .ctor(System.Reflection.MethodInfo method, string namePrefix, string separatorString);
    // 0x06000379  slot 65535  RVA 0x04759564
    public System.Reflection.MethodInfo get_AliasedMethod();
    // 0x0600037A  slot 42  RVA 0x0475956C
    public virtual System.Reflection.ICustomAttributeProvider get_ReturnTypeCustomAttributes();
    // 0x0600037B  slot 20  RVA 0x04759590
    public virtual System.RuntimeMethodHandle get_MethodHandle();
    // 0x0600037C  slot 21  RVA 0x047595B4
    public virtual System.Reflection.MethodAttributes get_Attributes();
    // 0x0600037D  slot 41  RVA 0x047595D8
    public virtual System.Type get_ReturnType();
    // 0x0600037E  slot 9  RVA 0x047595FC
    public virtual System.Type get_DeclaringType();
    // 0x0600037F  slot 8  RVA 0x0475961C
    public virtual string get_Name();
    // 0x06000380  slot 10  RVA 0x04759624
    public virtual System.Type get_ReflectedType();
    // 0x06000381  slot 43  RVA 0x04759644
    public virtual System.Reflection.MethodInfo GetBaseDefinition();
    // 0x06000382  slot 11  RVA 0x04759668
    public virtual object[] GetCustomAttributes(bool inherit);
    // 0x06000383  slot 12  RVA 0x0475968C
    public virtual object[] GetCustomAttributes(System.Type attributeType, bool inherit);
    // 0x06000384  slot 19  RVA 0x047596B0
    public virtual System.Reflection.MethodImplAttributes GetMethodImplementationFlags();
    // 0x06000385  slot 18  RVA 0x047596D4
    public virtual System.Reflection.ParameterInfo[] GetParameters();
    // 0x06000386  slot 22  RVA 0x047596F8
    public virtual object Invoke(object obj, System.Reflection.BindingFlags invokeAttr, System.Reflection.Binder binder, object[] parameters, System.Globalization.CultureInfo culture);
    // 0x06000387  slot 13  RVA 0x0475971C
    public virtual bool IsDefined(System.Type attributeType, bool inherit);
    // 0x17000072
    public T AliasedMethod { get; set; }
    // 0x17000073
    public T ReturnTypeCustomAttributes { get; set; }
    // 0x17000074
    public T MethodHandle { get; set; }
    // 0x17000075
    public T Attributes { get; set; }
    // 0x17000076
    public T ReturnType { get; set; }
    // 0x17000077
    public T DeclaringType { get; set; }
    // 0x17000078
    public T Name { get; set; }
    // 0x17000079
    public T ReflectedType { get; set; }
  }
}

namespace Sirenix.Utilities
{
  // token 0x02000079
  public sealed class MemberAliasPropertyInfo : System.Reflection.PropertyInfo
  {
    // 0x040001BE
    string FakeNameSeparatorString;
    // 0x040001BF
    System.Reflection.PropertyInfo aliasedProperty;
    // 0x040001C0
    string mangledName;
    // 0x06000388  slot 65535  RVA 0x04759744
    public void .ctor(System.Reflection.PropertyInfo prop, string namePrefix);
    // 0x06000389  slot 65535  RVA 0x047597D8
    public void .ctor(System.Reflection.PropertyInfo prop, string namePrefix, string separatorString);
    // 0x0600038A  slot 65535  RVA 0x04759844
    public System.Reflection.PropertyInfo get_AliasedProperty();
    // 0x0600038B  slot 16  RVA 0x0475984C
    public virtual System.Reflection.Module get_Module();
    // 0x0600038C  slot 15  RVA 0x04759870
    public virtual int get_MetadataToken();
    // 0x0600038D  slot 8  RVA 0x04759894
    public virtual string get_Name();
    // 0x0600038E  slot 9  RVA 0x0475989C
    public virtual System.Type get_DeclaringType();
    // 0x0600038F  slot 10  RVA 0x047598BC
    public virtual System.Type get_ReflectedType();
    // 0x06000390  slot 20  RVA 0x047598DC
    public virtual System.Type get_PropertyType();
    // 0x06000391  slot 17  RVA 0x04759900
    public virtual System.Reflection.PropertyAttributes get_Attributes();
    // 0x06000392  slot 18  RVA 0x04759924
    public virtual bool get_CanRead();
    // 0x06000393  slot 19  RVA 0x04759948
    public virtual bool get_CanWrite();
    // 0x06000394  slot 11  RVA 0x0475996C
    public virtual object[] GetCustomAttributes(bool inherit);
    // 0x06000395  slot 12  RVA 0x04759990
    public virtual object[] GetCustomAttributes(System.Type attributeType, bool inherit);
    // 0x06000396  slot 13  RVA 0x047599B4
    public virtual bool IsDefined(System.Type attributeType, bool inherit);
    // 0x06000397  slot 21  RVA 0x047599DC
    public virtual System.Reflection.MethodInfo[] GetAccessors(bool nonPublic);
    // 0x06000398  slot 23  RVA 0x04759A04
    public virtual System.Reflection.MethodInfo GetGetMethod(bool nonPublic);
    // 0x06000399  slot 24  RVA 0x04759A2C
    public virtual System.Reflection.ParameterInfo[] GetIndexParameters();
    // 0x0600039A  slot 26  RVA 0x04759A50
    public virtual System.Reflection.MethodInfo GetSetMethod(bool nonPublic);
    // 0x0600039B  slot 28  RVA 0x04759A78
    public virtual object GetValue(object obj, System.Reflection.BindingFlags invokeAttr, System.Reflection.Binder binder, object[] index, System.Globalization.CultureInfo culture);
    // 0x0600039C  slot 30  RVA 0x04759A9C
    public virtual void SetValue(object obj, object value, System.Reflection.BindingFlags invokeAttr, System.Reflection.Binder binder, object[] index, System.Globalization.CultureInfo culture);
    // 0x1700007A
    public T AliasedProperty { get; set; }
    // 0x1700007B
    public T Module { get; set; }
    // 0x1700007C
    public T MetadataToken { get; set; }
    // 0x1700007D
    public T Name { get; set; }
    // 0x1700007E
    public T DeclaringType { get; set; }
    // 0x1700007F
    public T ReflectedType { get; set; }
    // 0x17000080
    public T PropertyType { get; set; }
    // 0x17000081
    public T Attributes { get; set; }
    // 0x17000082
    public T CanRead { get; set; }
    // 0x17000083
    public T CanWrite { get; set; }
  }
}

namespace Sirenix.Utilities
{
  // token 0x0200007A
  public sealed interface MultiDimArrayUtilities
  {
    // 0x0600039D  slot 65535  no body
    public static TElement[,] InsertOneColumnLeft(TElement[,] array, int columnIndex);
    // 0x0600039E  slot 65535  no body
    public static TElement[,] InsertOneColumnRight(TElement[,] arr, int columnIndex);
    // 0x0600039F  slot 65535  no body
    public static TElement[,] InsertOneRowAbove(TElement[,] array, int rowIndex);
    // 0x060003A0  slot 65535  no body
    public static TElement[,] InsertOneRowBelow(TElement[,] array, int rowIndex);
    // 0x060003A1  slot 65535  no body
    public static TElement[,] DuplicateColumn(TElement[,] array, int columnIndex);
    // 0x060003A2  slot 65535  no body
    public static TElement[,] DuplicateRow(TElement[,] array, int rowIndex);
    // 0x060003A3  slot 65535  no body
    public static TElement[,] MoveColumn(TElement[,] array, int fromColumn, int toColumn);
    // 0x060003A4  slot 65535  no body
    public static TElement[,] MoveRow(TElement[,] array, int fromRow, int toRow);
    // 0x060003A5  slot 65535  no body
    public static TElement[,] DeleteColumn(TElement[,] array, int columnIndex);
    // 0x060003A6  slot 65535  no body
    public static TElement[,] DeleteRow(TElement[,] array, int rowIndex);
  }
}

namespace Sirenix.Utilities
{
  // token 0x0200007B
  public class OdinDefineSymbols
  {
    // 0x040001C1
    bool SIRENIX_INTERNAL;
    // 0x040001C2
    bool ODIN_ASSET_STORE;
    // 0x040001C3
    bool ODIN_TRIAL;
    // 0x040001C4
    bool ODIN_EDUCATIONAL;
    // 0x060003A7  slot 65535  RVA 0x0475AB80
    public void .ctor();
  }
}

namespace Sirenix.Utilities
{
  // token 0x0200007C
  public class PersistentAssemblyAttribute : System.Attribute
  {
    // 0x060003A8  slot 65535  RVA 0x0475B500
    public void .ctor();
  }
}

namespace Sirenix.Utilities
{
  // token 0x0200007D
  internal class ProjectPathFinder : UnityEngine.ScriptableObject
  {
    // 0x060003A9  slot 65535  RVA 0x0475B508
    public void .ctor();
  }
}

namespace Sirenix.Utilities
{
  // token 0x0200007E
  public class ReferenceEqualityComparer`1
  {
    // 0x040001C5
    Sirenix.Utilities.ReferenceEqualityComparer<T> Default;
    // 0x060003AA  slot 4  no body
    public virtual sealed bool Equals(T x, T y);
    // 0x060003AB  slot 5  no body
    public virtual sealed int GetHashCode(T obj);
    // 0x060003AC  slot 65535  no body
    public void .ctor();
    // 0x060003AD  slot 65535  no body
    private static void .cctor();
  }
}

  // token 0x02000080
  private sealed class <>c__DisplayClass12_0
  {
    // 0x040001D1
    char[] invalids;
    // 0x040001D2
    char replace;
    // 0x060003B0  slot 65535  RVA 0x04F1B8AC
    public void .ctor();
    // 0x060003B1  slot 65535  RVA 0x04F1B8B4
    internal char <ToPathSafeString>b__0(char c);
  }

namespace Sirenix.Utilities
{
  // token 0x0200007F
  public sealed interface SirenixAssetPaths
  {
    // 0x040001C6
    string DefaultSirenixPluginPath;
    // 0x040001C7
    string SirenixAssetPathsSOGuid;
    // 0x040001C8
    string LookupAssetName;
    // 0x040001C9
    string OdinPath;
    // 0x040001CA
    string SirenixAssetsPath;
    // 0x040001CB
    string SirenixPluginPath;
    // 0x040001CC
    string SirenixAssembliesPath;
    // 0x040001CD
    string OdinResourcesPath;
    // 0x040001CE
    string OdinEditorConfigsPath;
    // 0x040001CF
    string OdinResourcesConfigsPath;
    // 0x040001D0
    string OdinTempPath;
    // 0x060003AE  slot 65535  RVA 0x0475D6D8
    private static void .cctor();
    // 0x060003AF  slot 65535  RVA 0x0475D850
    private static string ToPathSafeString(string name, char replace);
  }
}

namespace Sirenix.Utilities
{
  // token 0x02000081
  public class SirenixBuildNameAttribute : System.Attribute
  {
    // 0x040001D3
    string <BuildName>k__BackingField;
    // 0x060003B2  slot 65535  RVA 0x0475D99C
    public string get_BuildName();
    // 0x060003B3  slot 65535  RVA 0x0475D9A4
    private void set_BuildName(string value);
    // 0x060003B4  slot 65535  RVA 0x0475D9AC
    public void .ctor(string buildName);
    // 0x17000084
    public T BuildName { get; set; }
  }
}

namespace Sirenix.Utilities
{
  // token 0x02000082
  public class SirenixBuildVersionAttribute : System.Attribute
  {
    // 0x040001D4
    string <Version>k__BackingField;
    // 0x060003B5  slot 65535  RVA 0x0475D9D8
    public string get_Version();
    // 0x060003B6  slot 65535  RVA 0x0475D9E0
    private void set_Version(string value);
    // 0x060003B7  slot 65535  RVA 0x0475D9E8
    public void .ctor(string version);
    // 0x17000085
    public T Version { get; set; }
  }
}

namespace Sirenix.Utilities
{
  // token 0x02000083
  public class SirenixEditorConfigAttribute : Sirenix.Utilities.GlobalConfigAttribute
  {
    // 0x060003B8  slot 65535  RVA 0x0475DA14
    public void .ctor();
  }
}

namespace Sirenix.Utilities
{
  // token 0x02000084
  public class SirenixGlobalConfigAttribute : Sirenix.Utilities.GlobalConfigAttribute
  {
    // 0x060003B9  slot 65535  RVA 0x0475DA8C
    public void .ctor();
  }
}

namespace Sirenix.Utilities
{
  // token 0x02000085
  public sealed interface StringUtilities
  {
    // 0x060003BA  slot 65535  RVA 0x0475DD18
    public static string NicifyByteSize(int bytes, int decimals);
    // 0x060003BB  slot 65535  RVA 0x0475DFF0
    public static bool FastEndsWith(string str, string endsWith);
    // 0x060003BC  slot 65535  RVA 0x0475E0A0
    public static int NumberAwareStringCompare(string a, string b, bool ignoreLeadingZeroes, bool ignoreWhiteSpace, bool ignoreCase);
  }
}

namespace Sirenix.Utilities
{
  // token 0x02000086
  public sealed interface UnityVersion
  {
    // 0x040001D5
    int Major;
    // 0x040001D6
    int Minor;
    // 0x060003BD  slot 65535  RVA 0x04F18C58
    private static void .cctor();
    // 0x060003BE  slot 65535  RVA 0x04F190C4
    private static void EnsureLoaded();
    // 0x060003BF  slot 65535  RVA 0x04F190C8
    public static bool IsVersionOrGreater(int major, int minor);
  }
}

namespace Sirenix.Utilities.Unsafe
{
  // token 0x02000087
  public sealed interface UnsafeUtilities
  {
    // 0x060003C0  slot 65535  no body
    public static T[] StructArrayFromBytes(byte[] bytes, int byteLength);
    // 0x060003C1  slot 65535  no body
    public static T[] StructArrayFromBytes(byte[] bytes, int byteLength, int byteOffset);
    // 0x060003C2  slot 65535  no body
    public static byte[] StructArrayToBytes(T[] array);
    // 0x060003C3  slot 65535  no body
    public static byte[] StructArrayToBytes(T[] array, byte[] bytes, int byteOffset);
    // 0x060003C4  slot 65535  RVA 0x04F191A4
    public static string StringFromBytes(byte[] buffer, int charLength, bool needs16BitSupport);
    // 0x060003C5  slot 65535  RVA 0x04F1967C
    public static int StringToBytes(byte[] buffer, string value, bool needs16BitSupport);
    // 0x060003C6  slot 65535  RVA 0x04F19B28
    public static void MemoryCopy(object from, object to, int byteCount, int fromByteOffset, int toByteOffset);
  }
}

  // token 0x02000089
  private sealed struct __StaticArrayInitTypeSize=18
  {
  }

  // token 0x02000088
  internal sealed class <PrivateImplementationDetails>
  {
    // 0x040001D7
    __StaticArrayInitTypeSize=18 AEAB8CBF0F8D91747CD9D0B9512DF7A2F96DFAEA4D2FFEA89EF2654D47B721AF;
  }