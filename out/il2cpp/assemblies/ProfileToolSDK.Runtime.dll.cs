// ProfileToolSDK.Runtime.dll (77 types)


  // token 0x02000001
  internal class <Module>
  {
  }

  // token 0x02000002
  public class Counters : UnityEngine.MonoBehaviour
  {
    // 0x04000001
    string[] mainCarema;
    // 0x04000002
    string[] renderCount;
    // 0x04000003
    string[] renderDynamicCount;
    // 0x04000004
    string[] renderStaticCount;
    // 0x04000005
    string[] renderInstancedCount;
    // 0x04000006
    string[] memory;
    // 0x04000007
    string[] memoryGC;
    // 0x04000008
    string[] cpus;
    // 0x04000009
    string[] gpus;
    // 0x0400000A
    string[] audios;
    // 0x0400000B
    string[] video;
    // 0x0400000C
    string[] physics;
    // 0x0400000D
    string[] physics2d;
    // 0x0400000E
    string[] gi;
    // 0x0400000F
    System.Collections.Generic.Dictionary<string, string[]> countersWithPos;
    // 0x04000010
    System.Collections.Generic.Dictionary<string, string[]> allProfilers;
    // 0x04000011
    System.Collections.Generic.Dictionary<string, string[]> checkedCounters;
    // 0x06000001  slot 65535  RVA 0x03B11268
    public void .ctor();
    // 0x06000002  slot 65535  RVA 0x03B11270
    private static void .cctor();
  }

  // token 0x02000003
  public class ProfileData : UnityEngine.MonoBehaviour
  {
    // 0x04000012
    System.Lazy<ProfileData> _instance;
    // 0x04000013
    UnityEngine.Vector3 offset;
    // 0x04000014
    int curFrame;
    // 0x04000015
    System.Text.StringBuilder datas;
    // 0x04000016
    System.Collections.Generic.List<Unity.Profiling.ProfilerRecorder> recorders;
    // 0x04000017
    int recorderLength;
    // 0x04000018
    WebSocketSharp.Server.WebSocketServer wss;
    // 0x04000019
    int port;
    // 0x0400001A
    string wsPath;
    // 0x0400001B
    WebSocketSharp.Server.WebSocketSessionManager sessions;
    // 0x0400001C
    int frameGap;
    // 0x0400001D
    string TAG;
    // 0x0400001E
    bool getMainCamera;
    // 0x0400001F
    UnityEngine.Vector3 pos;
    // 0x06000003  slot 65535  RVA 0x03B1B158
    public static ProfileData get_Instance();
    // 0x06000004  slot 65535  RVA 0x03B1B1DC
    public void set_WorldOffset(UnityEngine.Vector3 value);
    // 0x06000005  slot 65535  RVA 0x03B1B260
    private void OnEnable();
    // 0x06000006  slot 65535  RVA 0x03B1B84C
    private void Update();
    // 0x06000007  slot 65535  RVA 0x03B1C3A4
    private void OnDisable();
    // 0x06000008  slot 65535  RVA 0x03B1C2E0
    private void BroadcastDatas();
    // 0x06000009  slot 65535  RVA 0x03B1B330
    private void StartProfiler();
    // 0x0600000A  slot 65535  RVA 0x03B1B33C
    private void StartWss();
    // 0x0600000B  slot 65535  RVA 0x03B1C044
    private void StartRecorders();
    // 0x0600000C  slot 65535  RVA 0x03B1BF08
    private void StopRecorders();
    // 0x0600000D  slot 65535  RVA 0x03B1C458
    public void .ctor();
    // 0x0600000E  slot 65535  RVA 0x03B1C550
    private static void .cctor();
    // 0x17000001
    public T Instance { get; set; }
    // 0x17000002
    public void WorldOffset { get; set; }
  }

  // token 0x02000004
  public class ProfileWebSocketBehavior : WebSocketSharp.Server.WebSocketBehavior
  {
    // 0x04000020
    string _name;
    // 0x04000021
    int _number;
    // 0x04000022
    string _prefix;
    // 0x04000023
    string TAG;
    // 0x0600000F  slot 65535  RVA 0x03B1C5E4
    public void .ctor();
    // 0x06000010  slot 65535  RVA 0x03B1C658
    private string GetName();
    // 0x06000011  slot 65535  RVA 0x03B1C740
    private static int GetNumber();
    // 0x06000012  slot 7  RVA 0x03B1C78C
    protected virtual void OnClose(WebSocketSharp.CloseEventArgs e);
    // 0x06000013  slot 10  RVA 0x03B1C830
    protected virtual void OnOpen();
    // 0x06000014  slot 9  RVA 0x03B1C8D0
    protected virtual void OnMessage(WebSocketSharp.MessageEventArgs e);
  }

namespace WebSocketSharp
{
  // token 0x02000005
  public sealed enum ByteOrder
  {
    // 0x04000024
    int value__;
    // 0x04000025
    WebSocketSharp.ByteOrder Little;
    // 0x04000026
    WebSocketSharp.ByteOrder Big;
  }
}

namespace WebSocketSharp
{
  // token 0x02000006
  public class CloseEventArgs : System.EventArgs
  {
    // 0x04000027
    bool _clean;
    // 0x04000028
    WebSocketSharp.PayloadData _payloadData;
    // 0x06000015  slot 65535  RVA 0x03B0D46C
    internal void .ctor(WebSocketSharp.PayloadData payloadData, bool clean);
    // 0x06000016  slot 65535  RVA 0x03B0D4F0
    internal void .ctor(ushort code, string reason, bool clean);
  }
}

namespace WebSocketSharp
{
  // token 0x02000007
  public sealed enum CloseStatusCode
  {
    // 0x04000029
    ushort value__;
    // 0x0400002A
    WebSocketSharp.CloseStatusCode Normal;
    // 0x0400002B
    WebSocketSharp.CloseStatusCode Away;
    // 0x0400002C
    WebSocketSharp.CloseStatusCode ProtocolError;
    // 0x0400002D
    WebSocketSharp.CloseStatusCode UnsupportedData;
    // 0x0400002E
    WebSocketSharp.CloseStatusCode Undefined;
    // 0x0400002F
    WebSocketSharp.CloseStatusCode NoStatus;
    // 0x04000030
    WebSocketSharp.CloseStatusCode Abnormal;
    // 0x04000031
    WebSocketSharp.CloseStatusCode InvalidData;
    // 0x04000032
    WebSocketSharp.CloseStatusCode PolicyViolation;
    // 0x04000033
    WebSocketSharp.CloseStatusCode TooBig;
    // 0x04000034
    WebSocketSharp.CloseStatusCode MandatoryExtension;
    // 0x04000035
    WebSocketSharp.CloseStatusCode ServerError;
    // 0x04000036
    WebSocketSharp.CloseStatusCode TlsHandshakeFailure;
  }
}

namespace WebSocketSharp
{
  // token 0x02000008
  public sealed enum CompressionMethod
  {
    // 0x04000037
    byte value__;
    // 0x04000038
    WebSocketSharp.CompressionMethod None;
    // 0x04000039
    WebSocketSharp.CompressionMethod Deflate;
  }
}

namespace WebSocketSharp
{
  // token 0x02000009
  public class ErrorEventArgs : System.EventArgs
  {
    // 0x0400003A
    System.Exception _exception;
    // 0x0400003B
    string _message;
    // 0x06000017  slot 65535  RVA 0x03B12CA4
    internal void .ctor(string message, System.Exception exception);
  }
}

  // token 0x0200000B
  private sealed class <>c__DisplayClass54_0
  {
    // 0x0400003E
    System.IO.Stream stream;
    // 0x0400003F
    int retry;
    // 0x04000040
    byte[] ret;
    // 0x04000041
    int offset;
    // 0x04000042
    int length;
    // 0x04000043
    System.AsyncCallback callback;
    // 0x04000044
    System.Action<byte[]> completed;
    // 0x04000045
    System.Action<System.Exception> error;
    // 0x0600005A  slot 65535  RVA 0x04E5F6AC
    public void .ctor();
    // 0x0600005B  slot 65535  RVA 0x04E5F6B4
    internal void <ReadBytesAsync>b__0(System.IAsyncResult ar);
  }

  // token 0x0200000C
  private sealed class <>c__DisplayClass55_0
  {
    // 0x04000046
    int bufferLength;
    // 0x04000047
    System.IO.Stream stream;
    // 0x04000048
    byte[] buff;
    // 0x04000049
    int retry;
    // 0x0400004A
    System.Action<long> read;
    // 0x0400004B
    System.Action<byte[]> completed;
    // 0x0400004C
    System.IO.MemoryStream dest;
    // 0x0400004D
    System.Action<System.Exception> error;
    // 0x0600005C  slot 65535  RVA 0x04E5F938
    public void .ctor();
    // 0x0600005D  slot 65535  RVA 0x04E5F940
    internal void <ReadBytesAsync>b__0(long len);
  }

  // token 0x0200000D
  private sealed class <>c__DisplayClass55_1
  {
    // 0x0400004E
    long len;
    // 0x0400004F
    <>c__DisplayClass55_0 CS$<>8__locals1;
    // 0x0600005E  slot 65535  RVA 0x04E5FA3C
    public void .ctor();
    // 0x0600005F  slot 65535  RVA 0x04E5FA44
    internal void <ReadBytesAsync>b__1(System.IAsyncResult ar);
  }

  // token 0x0200000E
  private sealed class <SplitHeaderValue>d__57
  {
    // 0x04000050
    int <>1__state;
    // 0x04000051
    string <>2__current;
    // 0x04000052
    int <>l__initialThreadId;
    // 0x04000053
    string value;
    // 0x04000054
    string <>3__value;
    // 0x04000055
    char[] separators;
    // 0x04000056
    char[] <>3__separators;
    // 0x04000057
    int <end>5__2;
    // 0x04000058
    System.Text.StringBuilder <buff>5__3;
    // 0x04000059
    bool <escaped>5__4;
    // 0x0400005A
    bool <quoted>5__5;
    // 0x0400005B
    int <i>5__6;
    // 0x06000060  slot 65535  RVA 0x04E5FE68
    public void .ctor(int <>1__state);
    // 0x06000061  slot 7  RVA 0x04E5FEA0
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000062  slot 8  RVA 0x04E5FEA4
    private virtual sealed bool MoveNext();
    // 0x06000063  slot 6  RVA 0x04E600E4
    private virtual sealed string System.Collections.Generic.IEnumerator<System.String>.get_Current();
    // 0x06000064  slot 10  RVA 0x04E600EC
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000065  slot 9  RVA 0x04E6012C
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x06000066  slot 4  RVA 0x04E60134
    private virtual sealed System.Collections.Generic.IEnumerator<string> System.Collections.Generic.IEnumerable<System.String>.GetEnumerator();
    // 0x06000067  slot 5  RVA 0x04E601E4
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x17000003
    public T System.Collections.Generic.IEnumerator<System.String>.Current { get; set; }
    // 0x17000004
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace WebSocketSharp
{
  // token 0x0200000A
  public sealed interface Ext
  {
    // 0x0400003C
    byte[] _last;
    // 0x0400003D
    int _maxRetry;
    // 0x06000018  slot 65535  RVA 0x03B12D20
    private static byte[] compress(byte[] data);
    // 0x06000019  slot 65535  RVA 0x03B13054
    private static System.IO.MemoryStream compress(System.IO.Stream stream);
    // 0x0600001A  slot 65535  RVA 0x03B12EC0
    private static byte[] compressToArray(System.IO.Stream stream);
    // 0x0600001B  slot 65535  RVA 0x03B132BC
    private static byte[] decompress(byte[] data);
    // 0x0600001C  slot 65535  RVA 0x03B135F0
    private static System.IO.MemoryStream decompress(System.IO.Stream stream);
    // 0x0600001D  slot 65535  RVA 0x03B1345C
    private static byte[] decompressToArray(System.IO.Stream stream);
    // 0x0600001E  slot 65535  RVA 0x03B137E4
    private static bool isPredefinedScheme(string value);
    // 0x0600001F  slot 65535  RVA 0x03B13A00
    internal static byte[] Append(ushort code, string reason);
    // 0x06000020  slot 65535  RVA 0x03B13C04
    internal static byte[] Compress(byte[] data, WebSocketSharp.CompressionMethod method);
    // 0x06000021  slot 65535  RVA 0x03B13C90
    internal static System.IO.Stream Compress(System.IO.Stream stream, WebSocketSharp.CompressionMethod method);
    // 0x06000022  slot 65535  RVA 0x03B0DC10
    internal static bool Contains(string value, char[] anyOf);
    // 0x06000023  slot 65535  RVA 0x03B13D14
    internal static bool Contains(System.Collections.Specialized.NameValueCollection collection, string name, string value, System.StringComparison comparisonTypeForValue);
    // 0x06000024  slot 65535  no body
    internal static bool Contains(System.Collections.Generic.IEnumerable<T> source, System.Func<T, bool> condition);
    // 0x06000025  slot 65535  RVA 0x03B13E38
    internal static byte[] Decompress(byte[] data, WebSocketSharp.CompressionMethod method);
    // 0x06000026  slot 65535  RVA 0x03B13EC4
    internal static byte[] DecompressToArray(System.IO.Stream stream, WebSocketSharp.CompressionMethod method);
    // 0x06000027  slot 65535  RVA 0x03B14120
    internal static void Emit(System.EventHandler eventHandler, object sender, System.EventArgs e);
    // 0x06000028  slot 65535  no body
    internal static void Emit(System.EventHandler<TEventArgs> eventHandler, object sender, TEventArgs e);
    // 0x06000029  slot 65535  RVA 0x03B0EF0C
    internal static string GetAbsolutePath(System.Uri uri);
    // 0x0600002A  slot 65535  RVA 0x03B14130
    internal static WebSocketSharp.Net.CookieCollection GetCookies(System.Collections.Specialized.NameValueCollection headers, bool response);
    // 0x0600002B  slot 65535  RVA 0x03B141F4
    internal static string GetMessage(WebSocketSharp.CloseStatusCode code);
    // 0x0600002C  slot 65535  RVA 0x03B142E0
    internal static byte[] GetUTF8EncodedBytes(string s);
    // 0x0600002D  slot 65535  RVA 0x03B1431C
    internal static string GetValue(string nameAndValue, char separator, bool unquote);
    // 0x0600002E  slot 65535  RVA 0x03B143F4
    internal static bool IsCompressionExtension(string value, WebSocketSharp.CompressionMethod method);
    // 0x0600002F  slot 65535  RVA 0x03B146B0
    internal static bool IsControl(byte opcode);
    // 0x06000030  slot 65535  RVA 0x03B146C0
    internal static bool IsData(byte opcode);
    // 0x06000031  slot 65535  RVA 0x03B146D4
    internal static bool IsData(WebSocketSharp.Opcode opcode);
    // 0x06000032  slot 65535  RVA 0x03B146E8
    internal static bool IsEqualTo(int value, char c, System.Action<int> beforeComparing);
    // 0x06000033  slot 65535  RVA 0x03B14760
    internal static bool IsPortNumber(int value);
    // 0x06000034  slot 65535  RVA 0x03B14774
    internal static bool IsReserved(ushort code);
    // 0x06000035  slot 65535  RVA 0x03B147A4
    internal static bool IsSupported(byte opcode);
    // 0x06000036  slot 65535  RVA 0x03B1489C
    internal static bool IsText(string value);
    // 0x06000037  slot 65535  RVA 0x03B0DB58
    internal static bool IsToken(string value);
    // 0x06000038  slot 65535  RVA 0x03B149C4
    internal static bool MaybeUri(string value);
    // 0x06000039  slot 65535  RVA 0x03B0EA68
    internal static string Quote(string value);
    // 0x0600003A  slot 65535  RVA 0x03B14A74
    internal static byte[] ReadBytes(System.IO.Stream stream, int length);
    // 0x0600003B  slot 65535  RVA 0x03B14BE8
    internal static byte[] ReadBytes(System.IO.Stream stream, long length, int bufferLength);
    // 0x0600003C  slot 65535  RVA 0x03B14E88
    internal static void ReadBytesAsync(System.IO.Stream stream, int length, System.Action<byte[]> completed, System.Action<System.Exception> error);
    // 0x0600003D  slot 65535  RVA 0x03B1505C
    internal static void ReadBytesAsync(System.IO.Stream stream, long length, int bufferLength, System.Action<byte[]> completed, System.Action<System.Exception> error);
    // 0x0600003E  slot 65535  no body
    internal static T[] Reverse(T[] array);
    // 0x0600003F  slot 65535  RVA 0x03B0BB9C
    internal static System.Collections.Generic.IEnumerable<string> SplitHeaderValue(string value, char[] separators);
    // 0x06000040  slot 65535  RVA 0x03B13F60
    internal static byte[] ToByteArray(System.IO.Stream stream);
    // 0x06000041  slot 65535  RVA 0x03B13B40
    internal static byte[] ToByteArray(ushort value, WebSocketSharp.ByteOrder order);
    // 0x06000042  slot 65535  RVA 0x03B152FC
    internal static byte[] ToByteArray(ulong value, WebSocketSharp.ByteOrder order);
    // 0x06000043  slot 65535  RVA 0x03B14518
    internal static string ToExtensionString(WebSocketSharp.CompressionMethod method, string[] parameters);
    // 0x06000044  slot 65535  no body
    internal static System.Collections.Generic.List<TSource> ToList(System.Collections.Generic.IEnumerable<TSource> source);
    // 0x06000045  slot 65535  RVA 0x03B153C0
    internal static ushort ToUInt16(byte[] source, WebSocketSharp.ByteOrder sourceOrder);
    // 0x06000046  slot 65535  RVA 0x03B15588
    internal static ulong ToUInt64(byte[] source, WebSocketSharp.ByteOrder sourceOrder);
    // 0x06000047  slot 65535  RVA 0x03B1563C
    internal static System.Version ToVersion(string versionString);
    // 0x06000048  slot 65535  RVA 0x03B1569C
    internal static string TrimSlashFromEnd(string value);
    // 0x06000049  slot 65535  RVA 0x03B1574C
    internal static bool TryGetUTF8DecodedString(byte[] bytes, string s);
    // 0x0600004A  slot 65535  RVA 0x03B15818
    internal static bool TryGetUTF8EncodedBytes(string s, byte[] bytes);
    // 0x0600004B  slot 65535  RVA 0x03B0FD84
    internal static string Unquote(string value);
    // 0x0600004C  slot 65535  RVA 0x03B158E4
    internal static bool Upgrades(System.Collections.Specialized.NameValueCollection headers, string protocol);
    // 0x0600004D  slot 65535  RVA 0x03B159C8
    internal static string UrlDecode(string value, System.Text.Encoding encoding);
    // 0x0600004E  slot 65535  RVA 0x03B15AB8
    internal static void WriteBytes(System.IO.Stream stream, byte[] bytes, int bufferLength);
    // 0x0600004F  slot 65535  RVA 0x03B15C2C
    public static string GetStatusDescription(int code);
    // 0x06000050  slot 65535  RVA 0x03B0DC4C
    public static bool IsEnclosedIn(string value, char c);
    // 0x06000051  slot 65535  RVA 0x03B15280
    public static bool IsHostOrder(WebSocketSharp.ByteOrder order);
    // 0x06000052  slot 65535  RVA 0x03B16170
    public static bool IsLocal(System.Net.IPAddress address);
    // 0x06000053  slot 65535  RVA 0x03B0E5A8
    public static bool IsNullOrEmpty(string value);
    // 0x06000054  slot 65535  no body
    public static T[] SubArray(T[] array, int startIndex, int length);
    // 0x06000055  slot 65535  no body
    public static T[] SubArray(T[] array, long startIndex, long length);
    // 0x06000056  slot 65535  RVA 0x03B15474
    public static byte[] ToHostOrder(byte[] source, WebSocketSharp.ByteOrder sourceOrder);
    // 0x06000057  slot 65535  no body
    public static string ToString(T[] array, string separator);
    // 0x06000058  slot 65535  RVA 0x03B10A0C
    public static System.Uri ToUri(string value);
    // 0x06000059  slot 65535  RVA 0x03B1639C
    private static void .cctor();
  }
}

namespace WebSocketSharp
{
  // token 0x0200000F
  internal sealed enum Fin
  {
    // 0x0400005C
    byte value__;
    // 0x0400005D
    WebSocketSharp.Fin More;
    // 0x0400005E
    WebSocketSharp.Fin Final;
  }
}

  // token 0x02000011
  private sealed class <>c__DisplayClass26_0
  {
    // 0x04000067
    System.Collections.Generic.List<byte> buff;
    // 0x04000068
    int cnt;
    // 0x06000076  slot 65535  RVA 0x04E601E8
    public void .ctor();
    // 0x06000077  slot 65535  RVA 0x04E601F0
    internal void <readMessageHeaderFrom>b__0(int i);
  }

  // token 0x02000012
  private sealed class <>c__DisplayClass28_0`1
  {
    // 0x04000069
    bool timeout;
    // 0x0400006A
    System.IO.Stream stream;
    // 0x06000078  slot 65535  no body
    public void .ctor();
    // 0x06000079  slot 65535  no body
    internal void <Read>b__0(object state);
  }

namespace WebSocketSharp
{
  // token 0x02000010
  internal interface HttpBase
  {
    // 0x0400005F
    System.Collections.Specialized.NameValueCollection _headers;
    // 0x04000060
    int _maxMessageHeaderLength;
    // 0x04000061
    string _messageBody;
    // 0x04000062
    byte[] _messageBodyData;
    // 0x04000063
    System.Version _version;
    // 0x04000064
    string CrLf;
    // 0x04000065
    string CrLfHt;
    // 0x04000066
    string CrLfSp;
    // 0x06000068  slot 65535  RVA 0x03B16418
    private static void .cctor();
    // 0x06000069  slot 65535  RVA 0x03B164CC
    protected void .ctor(System.Version version, System.Collections.Specialized.NameValueCollection headers);
    // 0x0600006A  slot 65535  RVA 0x03B16508
    protected string get_HeaderSection();
    // 0x0600006B  slot 65535  RVA 0x03B166B4
    public System.Collections.Specialized.NameValueCollection get_Headers();
    // 0x0600006C  slot 65535  RVA 0x03B166BC
    public string get_MessageBody();
    // 0x0600006D  slot 4  no body
    public virtual string get_MessageHeader();
    // 0x0600006E  slot 65535  RVA 0x03B167F0
    public System.Version get_ProtocolVersion();
    // 0x0600006F  slot 65535  RVA 0x03B166EC
    private string getMessageBody();
    // 0x06000070  slot 65535  RVA 0x03B16C08
    private static byte[] readMessageBodyFrom(System.IO.Stream stream, string length);
    // 0x06000071  slot 65535  RVA 0x03B16DA0
    private static string[] readMessageHeaderFrom(System.IO.Stream stream);
    // 0x06000072  slot 65535  RVA 0x03B171C8
    internal void WriteTo(System.IO.Stream stream);
    // 0x06000073  slot 65535  no body
    protected static T Read(System.IO.Stream stream, System.Func<string[], T> parser, int millisecondsTimeout);
    // 0x06000074  slot 65535  RVA 0x03B17210
    public byte[] ToByteArray();
    // 0x06000075  slot 3  RVA 0x03B172C4
    public virtual string ToString();
    // 0x17000005
    public T HeaderSection { get; set; }
    // 0x17000006
    public T Headers { get; set; }
    // 0x17000007
    public T MessageBody { get; set; }
    // 0x17000008
    public T MessageHeader { get; set; }
    // 0x17000009
    public T ProtocolVersion { get; set; }
  }
}

namespace WebSocketSharp
{
  // token 0x02000013
  internal class HttpRequest : WebSocketSharp.HttpBase
  {
    // 0x0400006B
    WebSocketSharp.Net.CookieCollection _cookies;
    // 0x0400006C
    string _method;
    // 0x0400006D
    string _target;
    // 0x0600007A  slot 65535  RVA 0x03B17574
    private void .ctor(string method, string target, System.Version version, System.Collections.Specialized.NameValueCollection headers);
    // 0x0600007B  slot 65535  RVA 0x03B17608
    internal string get_RequestLine();
    // 0x0600007C  slot 65535  RVA 0x03B17784
    public WebSocketSharp.Net.CookieCollection get_Cookies();
    // 0x0600007D  slot 65535  RVA 0x03B177FC
    public string get_HttpMethod();
    // 0x0600007E  slot 65535  RVA 0x03B17804
    public bool get_IsWebSocketRequest();
    // 0x0600007F  slot 4  RVA 0x03B17944
    public virtual string get_MessageHeader();
    // 0x06000080  slot 65535  RVA 0x03B1797C
    public string get_RequestTarget();
    // 0x06000081  slot 65535  RVA 0x03B17984
    internal static WebSocketSharp.HttpRequest Parse(string[] messageHeader);
    // 0x06000082  slot 65535  RVA 0x03B17DA4
    internal static WebSocketSharp.HttpRequest ReadRequest(System.IO.Stream stream, int millisecondsTimeout);
    // 0x1700000A
    public T RequestLine { get; set; }
    // 0x1700000B
    public T Cookies { get; set; }
    // 0x1700000C
    public T HttpMethod { get; set; }
    // 0x1700000D
    public T IsWebSocketRequest { get; set; }
    // 0x1700000E
    public T MessageHeader { get; set; }
    // 0x1700000F
    public T RequestTarget { get; set; }
  }
}

namespace WebSocketSharp
{
  // token 0x02000014
  internal class HttpResponse : WebSocketSharp.HttpBase
  {
    // 0x0400006E
    int _code;
    // 0x0400006F
    string _reason;
    // 0x06000083  slot 65535  RVA 0x03B17E88
    private void .ctor(int code, string reason, System.Version version, System.Collections.Specialized.NameValueCollection headers);
    // 0x06000084  slot 65535  RVA 0x03B17F20
    internal void .ctor(int code);
    // 0x06000085  slot 65535  RVA 0x03B180C8
    internal void .ctor(WebSocketSharp.Net.HttpStatusCode code);
    // 0x06000086  slot 65535  RVA 0x03B17F9C
    internal void .ctor(int code, string reason);
    // 0x06000087  slot 65535  RVA 0x03B180CC
    internal string get_StatusLine();
    // 0x06000088  slot 4  RVA 0x03B182FC
    public virtual string get_MessageHeader();
    // 0x06000089  slot 65535  RVA 0x03B18334
    internal static WebSocketSharp.HttpResponse CreateCloseResponse(WebSocketSharp.Net.HttpStatusCode code);
    // 0x0600008A  slot 65535  RVA 0x03B183D8
    internal static WebSocketSharp.HttpResponse CreateUnauthorizedResponse(string challenge);
    // 0x0600008B  slot 65535  RVA 0x03B18468
    internal static WebSocketSharp.HttpResponse CreateWebSocketHandshakeResponse();
    // 0x0600008C  slot 65535  RVA 0x03B1853C
    public void SetCookies(WebSocketSharp.Net.CookieCollection cookies);
    // 0x17000010
    public T StatusLine { get; set; }
    // 0x17000011
    public T MessageHeader { get; set; }
  }
}

namespace WebSocketSharp
{
  // token 0x02000015
  public class LogData
  {
    // 0x04000070
    System.Diagnostics.StackFrame _caller;
    // 0x04000071
    System.DateTime _date;
    // 0x04000072
    WebSocketSharp.LogLevel _level;
    // 0x04000073
    string _message;
    // 0x0600008D  slot 65535  RVA 0x03B19BDC
    internal void .ctor(WebSocketSharp.LogLevel level, System.Diagnostics.StackFrame caller, string message);
    // 0x0600008E  slot 3  RVA 0x03B19C9C
    public virtual string ToString();
  }
}

namespace WebSocketSharp
{
  // token 0x02000016
  public sealed enum LogLevel
  {
    // 0x04000074
    int value__;
    // 0x04000075
    WebSocketSharp.LogLevel Trace;
    // 0x04000076
    WebSocketSharp.LogLevel Debug;
    // 0x04000077
    WebSocketSharp.LogLevel Info;
    // 0x04000078
    WebSocketSharp.LogLevel Warn;
    // 0x04000079
    WebSocketSharp.LogLevel Error;
    // 0x0400007A
    WebSocketSharp.LogLevel Fatal;
  }
}

namespace WebSocketSharp
{
  // token 0x02000017
  public class Logger
  {
    // 0x0400007B
    string _file;
    // 0x0400007C
    WebSocketSharp.LogLevel _level;
    // 0x0400007D
    System.Action<WebSocketSharp.LogData, string> _output;
    // 0x0400007E
    object _sync;
    // 0x0600008F  slot 65535  RVA 0x03B1A0F8
    public void .ctor();
    // 0x06000090  slot 65535  RVA 0x03B1A108
    public void .ctor(WebSocketSharp.LogLevel level, string file, System.Action<WebSocketSharp.LogData, string> output);
    // 0x06000091  slot 65535  RVA 0x03B1A1FC
    private static void defaultOutput(WebSocketSharp.LogData data, string path);
    // 0x06000092  slot 65535  RVA 0x03B1A514
    private void output(string message, WebSocketSharp.LogLevel level);
    // 0x06000093  slot 65535  RVA 0x03B1A2B8
    private static void writeToFile(string value, string path);
    // 0x06000094  slot 65535  RVA 0x03B1A80C
    public void Debug(string message);
    // 0x06000095  slot 65535  RVA 0x03B1A860
    public void Error(string message);
    // 0x06000096  slot 65535  RVA 0x03B1A8B4
    public void Fatal(string message);
    // 0x06000097  slot 65535  RVA 0x03B1A8BC
    public void Info(string message);
    // 0x06000098  slot 65535  RVA 0x03B1A910
    public void Trace(string message);
    // 0x06000099  slot 65535  RVA 0x03B1A964
    public void Warn(string message);
  }
}

namespace WebSocketSharp
{
  // token 0x02000018
  internal sealed enum Mask
  {
    // 0x0400007F
    byte value__;
    // 0x04000080
    WebSocketSharp.Mask Off;
    // 0x04000081
    WebSocketSharp.Mask On;
  }
}

namespace WebSocketSharp
{
  // token 0x02000019
  public class MessageEventArgs : System.EventArgs
  {
    // 0x04000082
    string _data;
    // 0x04000083
    bool _dataSet;
    // 0x04000084
    WebSocketSharp.Opcode _opcode;
    // 0x04000085
    byte[] _rawData;
    // 0x0600009A  slot 65535  RVA 0x03B1A9B8
    internal void .ctor(WebSocketSharp.WebSocketFrame frame);
    // 0x0600009B  slot 65535  RVA 0x03B1AAF8
    internal void .ctor(WebSocketSharp.Opcode opcode, byte[] rawData);
    // 0x0600009C  slot 65535  RVA 0x03B1ABFC
    public string get_Data();
    // 0x0600009D  slot 65535  RVA 0x03B1AC20
    private void setData();
    // 0x17000012
    public T Data { get; set; }
  }
}

namespace WebSocketSharp
{
  // token 0x0200001A
  internal sealed enum Opcode
  {
    // 0x04000086
    byte value__;
    // 0x04000087
    WebSocketSharp.Opcode Cont;
    // 0x04000088
    WebSocketSharp.Opcode Text;
    // 0x04000089
    WebSocketSharp.Opcode Binary;
    // 0x0400008A
    WebSocketSharp.Opcode Close;
    // 0x0400008B
    WebSocketSharp.Opcode Ping;
    // 0x0400008C
    WebSocketSharp.Opcode Pong;
  }
}

  // token 0x0200001C
  private sealed class <GetEnumerator>d__25
  {
    // 0x04000092
    int <>1__state;
    // 0x04000093
    byte <>2__current;
    // 0x04000094
    WebSocketSharp.PayloadData <>4__this;
    // 0x04000095
    byte[] <>7__wrap1;
    // 0x04000096
    int <>7__wrap2;
    // 0x060000AB  slot 65535  RVA 0x04E602B4
    public void .ctor(int <>1__state);
    // 0x060000AC  slot 5  RVA 0x04E602E0
    private virtual sealed void System.IDisposable.Dispose();
    // 0x060000AD  slot 6  RVA 0x04E602E4
    private virtual sealed bool MoveNext();
    // 0x060000AE  slot 4  RVA 0x04E6039C
    private virtual sealed byte System.Collections.Generic.IEnumerator<System.Byte>.get_Current();
    // 0x060000AF  slot 8  RVA 0x04E603A4
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060000B0  slot 7  RVA 0x04E603E4
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x17000017
    public T System.Collections.Generic.IEnumerator<System.Byte>.Current { get; set; }
    // 0x17000018
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace WebSocketSharp
{
  // token 0x0200001B
  internal class PayloadData
  {
    // 0x0400008D
    byte[] _data;
    // 0x0400008E
    long _extDataLength;
    // 0x0400008F
    long _length;
    // 0x04000090
    WebSocketSharp.PayloadData Empty;
    // 0x04000091
    ulong MaxLength;
    // 0x0600009E  slot 65535  RVA 0x03B1AD2C
    private static void .cctor();
    // 0x0600009F  slot 65535  RVA 0x03B1AE20
    internal void .ctor(byte[] data);
    // 0x060000A0  slot 65535  RVA 0x03B1ADE4
    internal void .ctor(byte[] data, long length);
    // 0x060000A1  slot 65535  RVA 0x03B0D5AC
    internal void .ctor(ushort code, string reason);
    // 0x060000A2  slot 65535  RVA 0x03B1AE64
    internal ushort get_Code();
    // 0x060000A3  slot 65535  RVA 0x03B1AF0C
    internal bool get_HasReservedCode();
    // 0x060000A4  slot 65535  RVA 0x03B1AA4C
    public byte[] get_ApplicationData();
    // 0x060000A5  slot 65535  RVA 0x03B1AFB8
    public ulong get_Length();
    // 0x060000A6  slot 65535  RVA 0x03B1AFC0
    internal void Mask(byte[] key);
    // 0x060000A7  slot 4  RVA 0x03B1B078
    public virtual sealed System.Collections.Generic.IEnumerator<byte> GetEnumerator();
    // 0x060000A8  slot 65535  RVA 0x03B1B0E4
    public byte[] ToArray();
    // 0x060000A9  slot 3  RVA 0x03B1B0EC
    public virtual string ToString();
    // 0x060000AA  slot 5  RVA 0x03B1B154
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x17000013
    public T Code { get; set; }
    // 0x17000014
    public T HasReservedCode { get; set; }
    // 0x17000015
    public T ApplicationData { get; set; }
    // 0x17000016
    public T Length { get; set; }
  }
}

namespace WebSocketSharp
{
  // token 0x0200001D
  internal sealed enum Rsv
  {
    // 0x04000097
    byte value__;
    // 0x04000098
    WebSocketSharp.Rsv Off;
    // 0x04000099
    WebSocketSharp.Rsv On;
  }
}

  // token 0x0200001F
  private sealed class <>c__DisplayClass146_0
  {
    // 0x040000C0
    WebSocketSharp.WebSocket <>4__this;
    // 0x040000C1
    WebSocketSharp.MessageEventArgs e;
    // 0x060000F6  slot 65535  RVA 0x04E606FC
    public void .ctor();
    // 0x060000F7  slot 65535  RVA 0x04E60704
    internal void <messages>b__0(object state);
  }

  // token 0x02000020
  private sealed class <>c__DisplayClass175_0
  {
    // 0x040000C2
    WebSocketSharp.WebSocket <>4__this;
    // 0x040000C3
    System.Action receive;
    // 0x040000C4
    System.Action<WebSocketSharp.WebSocketFrame> <>9__1;
    // 0x040000C5
    System.Action<System.Exception> <>9__2;
    // 0x060000F8  slot 65535  RVA 0x04E60728
    public void .ctor();
    // 0x060000F9  slot 65535  RVA 0x04E60730
    internal void <startReceiving>b__0();
    // 0x060000FA  slot 65535  RVA 0x04E60850
    internal void <startReceiving>b__1(WebSocketSharp.WebSocketFrame frame);
    // 0x060000FB  slot 65535  RVA 0x04E60924
    internal void <startReceiving>b__2(System.Exception ex);
  }

namespace WebSocketSharp
{
  // token 0x0200001E
  public class WebSocket
  {
    // 0x0400009A
    string _base64Key;
    // 0x0400009B
    bool _client;
    // 0x0400009C
    System.Action _closeContext;
    // 0x0400009D
    WebSocketSharp.CompressionMethod _compression;
    // 0x0400009E
    WebSocketSharp.Net.WebSockets.WebSocketContext _context;
    // 0x0400009F
    WebSocketSharp.Net.CookieCollection _cookies;
    // 0x040000A0
    bool _emitOnPing;
    // 0x040000A1
    string _extensions;
    // 0x040000A2
    object _forMessageEventQueue;
    // 0x040000A3
    object _forPing;
    // 0x040000A4
    object _forSend;
    // 0x040000A5
    object _forState;
    // 0x040000A6
    System.IO.MemoryStream _fragmentsBuffer;
    // 0x040000A7
    bool _fragmentsCompressed;
    // 0x040000A8
    WebSocketSharp.Opcode _fragmentsOpcode;
    // 0x040000A9
    System.Func<WebSocketSharp.Net.WebSockets.WebSocketContext, string> _handshakeRequestChecker;
    // 0x040000AA
    bool _ignoreExtensions;
    // 0x040000AB
    bool _inContinuation;
    // 0x040000AC
    bool _inMessage;
    // 0x040000AD
    WebSocketSharp.Logger _logger;
    // 0x040000AE
    int _maxRetryCountForConnect;
    // 0x040000AF
    System.Action<WebSocketSharp.MessageEventArgs> _message;
    // 0x040000B0
    System.Collections.Generic.Queue<WebSocketSharp.MessageEventArgs> _messageEventQueue;
    // 0x040000B1
    System.Threading.ManualResetEvent _pongReceived;
    // 0x040000B2
    string _protocol;
    // 0x040000B3
    WebSocketSharp.WebSocketState _readyState;
    // 0x040000B4
    System.Threading.ManualResetEvent _receivingExited;
    // 0x040000B5
    bool _secure;
    // 0x040000B6
    System.IO.Stream _stream;
    // 0x040000B7
    System.Net.Sockets.TcpClient _tcpClient;
    // 0x040000B8
    System.TimeSpan _waitTime;
    // 0x040000B9
    byte[] EmptyBytes;
    // 0x040000BA
    int FragmentLength;
    // 0x040000BB
    System.Security.Cryptography.RandomNumberGenerator RandomNumber;
    // 0x040000BC
    System.EventHandler<WebSocketSharp.CloseEventArgs> OnClose;
    // 0x040000BD
    System.EventHandler<WebSocketSharp.ErrorEventArgs> OnError;
    // 0x040000BE
    System.EventHandler<WebSocketSharp.MessageEventArgs> OnMessage;
    // 0x040000BF
    System.EventHandler OnOpen;
    // 0x060000B1  slot 65535  RVA 0x03B2019C
    private static void .cctor();
    // 0x060000B2  slot 65535  RVA 0x03B1D34C
    internal void .ctor(WebSocketSharp.Net.WebSockets.TcpListenerWebSocketContext context, string protocol);
    // 0x060000B3  slot 65535  RVA 0x03B203E4
    internal WebSocketSharp.Net.CookieCollection get_CookieCollection();
    // 0x060000B4  slot 65535  RVA 0x03B203EC
    internal void set_CustomHandshakeRequestChecker(System.Func<WebSocketSharp.Net.WebSockets.WebSocketContext, string> value);
    // 0x060000B5  slot 65535  RVA 0x03B203F4
    internal bool get_HasMessage();
    // 0x060000B6  slot 65535  RVA 0x03B204F4
    internal void set_IgnoreExtensions(bool value);
    // 0x060000B7  slot 65535  RVA 0x03B20500
    public void set_EmitOnPing(bool value);
    // 0x060000B8  slot 65535  RVA 0x03B2050C
    internal void set_Protocol(string value);
    // 0x060000B9  slot 65535  RVA 0x03B20514
    public WebSocketSharp.WebSocketState get_ReadyState();
    // 0x060000BA  slot 65535  RVA 0x03B20538
    public System.TimeSpan get_WaitTime();
    // 0x060000BB  slot 65535  RVA 0x03B20540
    public void set_WaitTime(System.TimeSpan value);
    // 0x060000BC  slot 65535  RVA 0x03B207D4
    public void add_OnClose(System.EventHandler<WebSocketSharp.CloseEventArgs> value);
    // 0x060000BD  slot 65535  RVA 0x03B20874
    public void remove_OnClose(System.EventHandler<WebSocketSharp.CloseEventArgs> value);
    // 0x060000BE  slot 65535  RVA 0x03B20914
    public void add_OnError(System.EventHandler<WebSocketSharp.ErrorEventArgs> value);
    // 0x060000BF  slot 65535  RVA 0x03B209B4
    public void remove_OnError(System.EventHandler<WebSocketSharp.ErrorEventArgs> value);
    // 0x060000C0  slot 65535  RVA 0x03B20A54
    public void add_OnMessage(System.EventHandler<WebSocketSharp.MessageEventArgs> value);
    // 0x060000C1  slot 65535  RVA 0x03B20AF4
    public void remove_OnMessage(System.EventHandler<WebSocketSharp.MessageEventArgs> value);
    // 0x060000C2  slot 65535  RVA 0x03B20B94
    public void add_OnOpen(System.EventHandler value);
    // 0x060000C3  slot 65535  RVA 0x03B20C38
    public void remove_OnOpen(System.EventHandler value);
    // 0x060000C4  slot 65535  RVA 0x03B20CDC
    private bool acceptHandshake();
    // 0x060000C5  slot 65535  RVA 0x03B20734
    private bool canSet(string message);
    // 0x060000C6  slot 65535  RVA 0x03B20ED8
    private bool checkHandshakeRequest(WebSocketSharp.Net.WebSockets.WebSocketContext context, string message);
    // 0x060000C7  slot 65535  RVA 0x03B21C00
    private bool checkReceivedFrame(WebSocketSharp.WebSocketFrame frame, string message);
    // 0x060000C8  slot 65535  RVA 0x03B21D5C
    private void close(ushort code, string reason);
    // 0x060000C9  slot 65535  RVA 0x03B21F08
    private void close(WebSocketSharp.PayloadData payloadData, bool send, bool receive, bool received);
    // 0x060000CA  slot 65535  RVA 0x03B222D4
    private bool closeHandshake(WebSocketSharp.PayloadData payloadData, bool send, bool receive, bool received);
    // 0x060000CB  slot 65535  RVA 0x03B225D4
    private WebSocketSharp.HttpResponse createHandshakeFailureResponse(WebSocketSharp.Net.HttpStatusCode code);
    // 0x060000CC  slot 65535  RVA 0x03B21A24
    private WebSocketSharp.HttpResponse createHandshakeResponse();
    // 0x060000CD  slot 65535  RVA 0x03B2133C
    private bool customCheckHandshakeRequest(WebSocketSharp.Net.WebSockets.WebSocketContext context, string message);
    // 0x060000CE  slot 65535  RVA 0x03B227AC
    private void enqueueToMessageEventQueue(WebSocketSharp.MessageEventArgs e);
    // 0x060000CF  slot 65535  RVA 0x03B228B0
    private void error(string message, System.Exception exception);
    // 0x060000D0  slot 65535  RVA 0x03B22A54
    private void fatal(string message, System.Exception exception);
    // 0x060000D1  slot 65535  RVA 0x03B22AEC
    private void fatal(string message, ushort code);
    // 0x060000D2  slot 65535  RVA 0x03B22BC0
    private void fatal(string message, WebSocketSharp.CloseStatusCode code);
    // 0x060000D3  slot 65535  RVA 0x03B20258
    private void init();
    // 0x060000D4  slot 65535  RVA 0x03B22BC4
    private void message();
    // 0x060000D5  slot 65535  RVA 0x03B22D78
    private void messages(WebSocketSharp.MessageEventArgs e);
    // 0x060000D6  slot 65535  RVA 0x03B23080
    private void open();
    // 0x060000D7  slot 65535  RVA 0x03B2351C
    private bool processCloseFrame(WebSocketSharp.WebSocketFrame frame);
    // 0x060000D8  slot 65535  RVA 0x03B23570
    private bool processDataFrame(WebSocketSharp.WebSocketFrame frame);
    // 0x060000D9  slot 65535  RVA 0x03B23680
    private bool processFragmentFrame(WebSocketSharp.WebSocketFrame frame);
    // 0x060000DA  slot 65535  RVA 0x03B23930
    private bool processPingFrame(WebSocketSharp.WebSocketFrame frame);
    // 0x060000DB  slot 65535  RVA 0x03B23B9C
    private bool processPongFrame(WebSocketSharp.WebSocketFrame frame);
    // 0x060000DC  slot 65535  RVA 0x03B23D34
    private bool processReceivedFrame(WebSocketSharp.WebSocketFrame frame);
    // 0x060000DD  slot 65535  RVA 0x03B214A8
    private void processSecWebSocketExtensionsClientHeader(string value);
    // 0x060000DE  slot 65535  RVA 0x03B213BC
    private void processSecWebSocketProtocolClientHeader(System.Collections.Generic.IEnumerable<string> values);
    // 0x060000DF  slot 65535  RVA 0x03B23E74
    private bool processUnsupportedFrame(WebSocketSharp.WebSocketFrame frame);
    // 0x060000E0  slot 65535  RVA 0x03B21158
    private void refuseHandshake(WebSocketSharp.CloseStatusCode code, string reason);
    // 0x060000E1  slot 65535  RVA 0x03B23F6C
    private void releaseClientResources();
    // 0x060000E2  slot 65535  RVA 0x03B23FB0
    private void releaseCommonResources();
    // 0x060000E3  slot 65535  RVA 0x03B22460
    private void releaseResources();
    // 0x060000E4  slot 65535  RVA 0x03B23F34
    private void releaseServerResources();
    // 0x060000E5  slot 65535  RVA 0x03B2401C
    private bool send(WebSocketSharp.Opcode opcode, System.IO.Stream stream);
    // 0x060000E6  slot 65535  RVA 0x03B24384
    private bool send(WebSocketSharp.Opcode opcode, System.IO.Stream stream, bool compressed);
    // 0x060000E7  slot 65535  RVA 0x03B24734
    private bool send(WebSocketSharp.Fin fin, WebSocketSharp.Opcode opcode, byte[] data, bool compressed);
    // 0x060000E8  slot 65535  RVA 0x03B224B0
    private bool sendBytes(byte[] bytes);
    // 0x060000E9  slot 65535  RVA 0x03B21B50
    private bool sendHttpResponse(WebSocketSharp.HttpResponse response);
    // 0x060000EA  slot 65535  RVA 0x03B233D0
    private void startReceiving();
    // 0x060000EB  slot 65535  RVA 0x03B248F8
    internal void Close(WebSocketSharp.PayloadData payloadData, byte[] frameAsBytes);
    // 0x060000EC  slot 65535  RVA 0x03B2265C
    internal static string CreateResponseKey(string base64Key);
    // 0x060000ED  slot 65535  RVA 0x03B24D5C
    internal void InternalAccept();
    // 0x060000EE  slot 65535  RVA 0x03B24E9C
    internal bool Ping(byte[] frameAsBytes, System.TimeSpan timeout);
    // 0x060000EF  slot 65535  RVA 0x03B251AC
    internal void Send(WebSocketSharp.Opcode opcode, byte[] data, System.Collections.Generic.Dictionary<WebSocketSharp.CompressionMethod, byte[]> cache);
    // 0x060000F0  slot 65535  RVA 0x03B25478
    internal void Send(WebSocketSharp.Opcode opcode, System.IO.Stream stream, System.Collections.Generic.Dictionary<WebSocketSharp.CompressionMethod, System.IO.Stream> cache);
    // 0x060000F1  slot 65535  RVA 0x03B25654
    public void Close(WebSocketSharp.CloseStatusCode code);
    // 0x060000F2  slot 65535  RVA 0x03B25754
    public void Send(string data);
    // 0x060000F3  slot 4  RVA 0x03B258E8
    private virtual sealed void System.IDisposable.Dispose();
    // 0x060000F4  slot 65535  RVA 0x03B25940
    private void <open>b__147_0(System.IAsyncResult ar);
    // 0x060000F5  slot 65535  RVA 0x03B259A4
    private bool <processSecWebSocketProtocolClientHeader>b__158_0(string val);
    // 0x17000019
    public T CookieCollection { get; set; }
    // 0x1700001A
    public void CustomHandshakeRequestChecker { get; set; }
    // 0x1700001B
    public T HasMessage { get; set; }
    // 0x1700001C
    public void IgnoreExtensions { get; set; }
    // 0x1700001D
    public void EmitOnPing { get; set; }
    // 0x1700001E
    public void Protocol { get; set; }
    // 0x1700001F
    public T ReadyState { get; set; }
    // 0x17000020
    public T WaitTime { get; set; }
    // 0x14000001
    public event System.EventHandler<WebSocketSharp.CloseEventArgs> OnClose;
    // 0x14000002
    public event System.EventHandler<WebSocketSharp.ErrorEventArgs> OnError;
    // 0x14000003
    public event System.EventHandler<WebSocketSharp.MessageEventArgs> OnMessage;
    // 0x14000004
    public event System.EventHandler OnOpen;
  }
}

namespace WebSocketSharp
{
  // token 0x02000021
  public class WebSocketException : System.Exception
  {
    // 0x040000C6
    WebSocketSharp.CloseStatusCode _code;
    // 0x060000FC  slot 65535  RVA 0x04E5870C
    internal void .ctor(string message);
    // 0x060000FD  slot 65535  RVA 0x04E587FC
    internal void .ctor(WebSocketSharp.CloseStatusCode code);
    // 0x060000FE  slot 65535  RVA 0x04E58808
    internal void .ctor(string message, System.Exception innerException);
    // 0x060000FF  slot 65535  RVA 0x04E58818
    internal void .ctor(WebSocketSharp.CloseStatusCode code, string message);
    // 0x06000100  slot 65535  RVA 0x04E5871C
    internal void .ctor(WebSocketSharp.CloseStatusCode code, string message, System.Exception innerException);
    // 0x06000101  slot 65535  RVA 0x04E58820
    public WebSocketSharp.CloseStatusCode get_Code();
    // 0x17000021
    public T Code { get; set; }
  }
}

  // token 0x02000023
  private sealed class <>c__DisplayClass65_0
  {
    // 0x040000D1
    System.Text.StringBuilder buff;
    // 0x040000D2
    string lineFmt;
    // 0x06000129  slot 65535  RVA 0x04E593B0
    public void .ctor();
    // 0x0600012A  slot 65535  RVA 0x04E609C4
    internal System.Action<string, string, string, string> <dump>b__0();
  }

  // token 0x02000024
  private sealed class <>c__DisplayClass65_1
  {
    // 0x040000D3
    long lineCnt;
    // 0x040000D4
    <>c__DisplayClass65_0 CS$<>8__locals1;
    // 0x0600012B  slot 65535  RVA 0x04E60A84
    public void .ctor();
    // 0x0600012C  slot 65535  RVA 0x04E60A8C
    internal void <dump>b__1(string arg1, string arg2, string arg3, string arg4);
  }

  // token 0x02000025
  private sealed class <>c__DisplayClass69_0
  {
    // 0x040000D5
    int len;
    // 0x040000D6
    WebSocketSharp.WebSocketFrame frame;
    // 0x040000D7
    System.Action<WebSocketSharp.WebSocketFrame> completed;
    // 0x0600012D  slot 65535  RVA 0x04E59FD8
    public void .ctor();
    // 0x0600012E  slot 65535  RVA 0x04E60C4C
    internal void <readExtendedPayloadLengthAsync>b__0(byte[] bytes);
  }

  // token 0x02000026
  private sealed class <>c__DisplayClass71_0
  {
    // 0x040000D8
    System.Action<WebSocketSharp.WebSocketFrame> completed;
    // 0x0600012F  slot 65535  RVA 0x04E5A0EC
    public void .ctor();
    // 0x06000130  slot 65535  RVA 0x04E60D14
    internal void <readHeaderAsync>b__0(byte[] bytes);
  }

  // token 0x02000027
  private sealed class <>c__DisplayClass73_0
  {
    // 0x040000D9
    int len;
    // 0x040000DA
    WebSocketSharp.WebSocketFrame frame;
    // 0x040000DB
    System.Action<WebSocketSharp.WebSocketFrame> completed;
    // 0x06000131  slot 65535  RVA 0x04E5A298
    public void .ctor();
    // 0x06000132  slot 65535  RVA 0x04E60D84
    internal void <readMaskingKeyAsync>b__0(byte[] bytes);
  }

  // token 0x02000028
  private sealed class <>c__DisplayClass75_0
  {
    // 0x040000DC
    long len;
    // 0x040000DD
    WebSocketSharp.WebSocketFrame frame;
    // 0x040000DE
    System.Action<WebSocketSharp.WebSocketFrame> completed;
    // 0x06000133  slot 65535  RVA 0x04E5A528
    public void .ctor();
    // 0x06000134  slot 65535  RVA 0x04E60E4C
    internal void <readPayloadDataAsync>b__0(byte[] bytes);
  }

  // token 0x02000029
  private sealed class <>c__DisplayClass82_0
  {
    // 0x040000DF
    System.IO.Stream stream;
    // 0x040000E0
    bool unmask;
    // 0x040000E1
    System.Action<WebSocketSharp.WebSocketFrame> completed;
    // 0x040000E2
    System.Action<System.Exception> error;
    // 0x040000E3
    System.Action<WebSocketSharp.WebSocketFrame> <>9__3;
    // 0x040000E4
    System.Action<WebSocketSharp.WebSocketFrame> <>9__2;
    // 0x040000E5
    System.Action<WebSocketSharp.WebSocketFrame> <>9__1;
    // 0x06000135  slot 65535  RVA 0x04E5A7BC
    public void .ctor();
    // 0x06000136  slot 65535  RVA 0x04E60F4C
    internal void <ReadFrameAsync>b__0(WebSocketSharp.WebSocketFrame frame);
    // 0x06000137  slot 65535  RVA 0x04E61000
    internal void <ReadFrameAsync>b__1(WebSocketSharp.WebSocketFrame frame1);
    // 0x06000138  slot 65535  RVA 0x04E610B4
    internal void <ReadFrameAsync>b__2(WebSocketSharp.WebSocketFrame frame2);
    // 0x06000139  slot 65535  RVA 0x04E61168
    internal void <ReadFrameAsync>b__3(WebSocketSharp.WebSocketFrame frame3);
  }

  // token 0x0200002A
  private sealed class <GetEnumerator>d__84
  {
    // 0x040000E6
    int <>1__state;
    // 0x040000E7
    byte <>2__current;
    // 0x040000E8
    WebSocketSharp.WebSocketFrame <>4__this;
    // 0x040000E9
    byte[] <>7__wrap1;
    // 0x040000EA
    int <>7__wrap2;
    // 0x0600013A  slot 65535  RVA 0x04E5A8C0
    public void .ctor(int <>1__state);
    // 0x0600013B  slot 5  RVA 0x04E611E0
    private virtual sealed void System.IDisposable.Dispose();
    // 0x0600013C  slot 6  RVA 0x04E611E4
    private virtual sealed bool MoveNext();
    // 0x0600013D  slot 4  RVA 0x04E612A4
    private virtual sealed byte System.Collections.Generic.IEnumerator<System.Byte>.get_Current();
    // 0x0600013E  slot 8  RVA 0x04E612AC
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x0600013F  slot 7  RVA 0x04E612EC
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x17000033
    public T System.Collections.Generic.IEnumerator<System.Byte>.Current { get; set; }
    // 0x17000034
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace WebSocketSharp
{
  // token 0x02000022
  internal class WebSocketFrame
  {
    // 0x040000C7
    byte[] _extPayloadLength;
    // 0x040000C8
    WebSocketSharp.Fin _fin;
    // 0x040000C9
    WebSocketSharp.Mask _mask;
    // 0x040000CA
    byte[] _maskingKey;
    // 0x040000CB
    WebSocketSharp.Opcode _opcode;
    // 0x040000CC
    WebSocketSharp.PayloadData _payloadData;
    // 0x040000CD
    byte _payloadLength;
    // 0x040000CE
    WebSocketSharp.Rsv _rsv1;
    // 0x040000CF
    WebSocketSharp.Rsv _rsv2;
    // 0x040000D0
    WebSocketSharp.Rsv _rsv3;
    // 0x06000102  slot 65535  RVA 0x04E58828
    private void .ctor();
    // 0x06000103  slot 65535  RVA 0x04E58830
    internal void .ctor(WebSocketSharp.Fin fin, WebSocketSharp.Opcode opcode, byte[] data, bool compressed, bool mask);
    // 0x06000104  slot 65535  RVA 0x04E588D0
    internal void .ctor(WebSocketSharp.Fin fin, WebSocketSharp.Opcode opcode, WebSocketSharp.PayloadData payloadData, bool compressed, bool mask);
    // 0x06000105  slot 65535  RVA 0x04E58B58
    internal ulong get_ExactPayloadLength();
    // 0x06000106  slot 65535  RVA 0x04E58C0C
    internal int get_ExtendedPayloadLengthWidth();
    // 0x06000107  slot 65535  RVA 0x04E58C30
    public bool get_IsClose();
    // 0x06000108  slot 65535  RVA 0x04E58C40
    public bool get_IsCompressed();
    // 0x06000109  slot 65535  RVA 0x04E58C50
    public bool get_IsContinuation();
    // 0x0600010A  slot 65535  RVA 0x04E58C60
    public bool get_IsData();
    // 0x0600010B  slot 65535  RVA 0x04E58C74
    public bool get_IsFinal();
    // 0x0600010C  slot 65535  RVA 0x04E58C84
    public bool get_IsFragment();
    // 0x0600010D  slot 65535  RVA 0x04E58CA4
    public bool get_IsMasked();
    // 0x0600010E  slot 65535  RVA 0x04E58CB4
    public bool get_IsPing();
    // 0x0600010F  slot 65535  RVA 0x04E58CC4
    public bool get_IsPong();
    // 0x06000110  slot 65535  RVA 0x04E58CD4
    public bool get_IsText();
    // 0x06000111  slot 65535  RVA 0x04E58CE4
    public ulong get_Length();
    // 0x06000112  slot 65535  RVA 0x04E58D28
    public WebSocketSharp.Opcode get_Opcode();
    // 0x06000113  slot 65535  RVA 0x04E58D30
    public WebSocketSharp.PayloadData get_PayloadData();
    // 0x06000114  slot 65535  RVA 0x04E58D38
    public WebSocketSharp.Rsv get_Rsv2();
    // 0x06000115  slot 65535  RVA 0x04E58D40
    public WebSocketSharp.Rsv get_Rsv3();
    // 0x06000116  slot 65535  RVA 0x04E58AB0
    private static byte[] createMaskingKey();
    // 0x06000117  slot 65535  RVA 0x04E58D48
    private static string dump(WebSocketSharp.WebSocketFrame frame);
    // 0x06000118  slot 65535  RVA 0x04E596D8
    private static string print(WebSocketSharp.WebSocketFrame frame);
    // 0x06000119  slot 65535  RVA 0x04E59C0C
    private static WebSocketSharp.WebSocketFrame processHeader(byte[] header);
    // 0x0600011A  slot 65535  RVA 0x04E59E24
    private static void readExtendedPayloadLengthAsync(System.IO.Stream stream, WebSocketSharp.WebSocketFrame frame, System.Action<WebSocketSharp.WebSocketFrame> completed, System.Action<System.Exception> error);
    // 0x0600011B  slot 65535  RVA 0x04E59FE0
    private static void readHeaderAsync(System.IO.Stream stream, System.Action<WebSocketSharp.WebSocketFrame> completed, System.Action<System.Exception> error);
    // 0x0600011C  slot 65535  RVA 0x04E5A0F4
    private static void readMaskingKeyAsync(System.IO.Stream stream, WebSocketSharp.WebSocketFrame frame, System.Action<WebSocketSharp.WebSocketFrame> completed, System.Action<System.Exception> error);
    // 0x0600011D  slot 65535  RVA 0x04E5A2A0
    private static void readPayloadDataAsync(System.IO.Stream stream, WebSocketSharp.WebSocketFrame frame, System.Action<WebSocketSharp.WebSocketFrame> completed, System.Action<System.Exception> error);
    // 0x0600011E  slot 65535  RVA 0x04E59B50
    private static string utf8Decode(byte[] bytes);
    // 0x0600011F  slot 65535  RVA 0x04E5A530
    internal static WebSocketSharp.WebSocketFrame CreateCloseFrame(WebSocketSharp.PayloadData payloadData, bool mask);
    // 0x06000120  slot 65535  RVA 0x04E5A5A8
    internal static WebSocketSharp.WebSocketFrame CreatePingFrame(bool mask);
    // 0x06000121  slot 65535  RVA 0x04E5A654
    internal static WebSocketSharp.WebSocketFrame CreatePongFrame(WebSocketSharp.PayloadData payloadData, bool mask);
    // 0x06000122  slot 65535  RVA 0x04E5A6CC
    internal static void ReadFrameAsync(System.IO.Stream stream, bool unmask, System.Action<WebSocketSharp.WebSocketFrame> completed, System.Action<System.Exception> error);
    // 0x06000123  slot 65535  RVA 0x04E5A7C4
    internal void Unmask();
    // 0x06000124  slot 4  RVA 0x04E5A854
    public virtual sealed System.Collections.Generic.IEnumerator<byte> GetEnumerator();
    // 0x06000125  slot 65535  RVA 0x04E5A8EC
    public string PrintToString(bool dumped);
    // 0x06000126  slot 65535  RVA 0x04E593B8
    public byte[] ToArray();
    // 0x06000127  slot 3  RVA 0x04E5A8F8
    public virtual string ToString();
    // 0x06000128  slot 5  RVA 0x04E5A96C
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x17000022
    public T ExactPayloadLength { get; set; }
    // 0x17000023
    public T ExtendedPayloadLengthWidth { get; set; }
    // 0x17000024
    public T IsClose { get; set; }
    // 0x17000025
    public T IsCompressed { get; set; }
    // 0x17000026
    public T IsContinuation { get; set; }
    // 0x17000027
    public T IsData { get; set; }
    // 0x17000028
    public T IsFinal { get; set; }
    // 0x17000029
    public T IsFragment { get; set; }
    // 0x1700002A
    public T IsMasked { get; set; }
    // 0x1700002B
    public TProcessor IsPing { get; set; }
    // 0x1700002C
    public ArrayType IsPong { get; set; }
    // 0x1700002D
    public FieldType IsText { get; set; }
    // 0x1700002E
    public ReturnType Length { get; set; }
    // 0x1700002F
    public ReturnType Opcode { get; set; }
    // 0x17000030
    public FieldType PayloadData { get; set; }
    // 0x17000031
    public FieldType Rsv2 { get; set; }
    // 0x17000032
    public FieldType Rsv3 { get; set; }
  }
}

namespace WebSocketSharp
{
  // token 0x0200002B
  public sealed enum WebSocketState
  {
    // 0x040000EB
    ushort value__;
    // 0x040000EC
    WebSocketSharp.WebSocketState Connecting;
    // 0x040000ED
    WebSocketSharp.WebSocketState Open;
    // 0x040000EE
    WebSocketSharp.WebSocketState Closing;
    // 0x040000EF
    WebSocketSharp.WebSocketState Closed;
  }
}

namespace WebSocketSharp.Server
{
  // token 0x0200002C
  public interface IWebSocketSession
  {
    // 0x06000140  slot 0  no body
    public virtual WebSocketSharp.WebSocketState get_ConnectionState();
    // 0x06000141  slot 1  no body
    public virtual WebSocketSharp.Net.WebSockets.WebSocketContext get_Context();
    // 0x06000142  slot 2  no body
    public virtual string get_ID();
    // 0x17000035
    public T ConnectionState { get; set; }
    // 0x17000036
    public T Context { get; set; }
    // 0x17000037
    public T ID { get; set; }
  }
}

namespace WebSocketSharp.Server
{
  // token 0x0200002D
  internal sealed enum ServerState
  {
    // 0x040000F0
    int value__;
    // 0x040000F1
    WebSocketSharp.Server.ServerState Ready;
    // 0x040000F2
    WebSocketSharp.Server.ServerState Start;
    // 0x040000F3
    WebSocketSharp.Server.ServerState ShuttingDown;
    // 0x040000F4
    WebSocketSharp.Server.ServerState Stop;
  }
}

namespace WebSocketSharp.Server
{
  // token 0x0200002E
  public interface WebSocketBehavior
  {
    // 0x040000F5
    WebSocketSharp.Net.WebSockets.WebSocketContext _context;
    // 0x040000F6
    System.Func<WebSocketSharp.Net.CookieCollection, WebSocketSharp.Net.CookieCollection, bool> _cookiesValidator;
    // 0x040000F7
    bool _emitOnPing;
    // 0x040000F8
    string _id;
    // 0x040000F9
    bool _ignoreExtensions;
    // 0x040000FA
    System.Func<string, bool> _originValidator;
    // 0x040000FB
    string _protocol;
    // 0x040000FC
    WebSocketSharp.Server.WebSocketSessionManager _sessions;
    // 0x040000FD
    System.DateTime _startTime;
    // 0x040000FE
    WebSocketSharp.WebSocket _websocket;
    // 0x06000143  slot 65535  RVA 0x04E57DE8
    protected void .ctor();
    // 0x06000144  slot 65535  RVA 0x04E57E60
    protected System.Collections.Specialized.NameValueCollection get_QueryString();
    // 0x06000145  slot 4  RVA 0x04E57E78
    public virtual sealed WebSocketSharp.WebSocketState get_ConnectionState();
    // 0x06000146  slot 5  RVA 0x04E57E8C
    public virtual sealed WebSocketSharp.Net.WebSockets.WebSocketContext get_Context();
    // 0x06000147  slot 6  RVA 0x04E57E94
    public virtual sealed string get_ID();
    // 0x06000148  slot 65535  RVA 0x04E57E9C
    private string checkHandshakeRequest(WebSocketSharp.Net.WebSockets.WebSocketContext context);
    // 0x06000149  slot 65535  RVA 0x04E57FCC
    private void onClose(object sender, WebSocketSharp.CloseEventArgs e);
    // 0x0600014A  slot 65535  RVA 0x04E58134
    private void onError(object sender, WebSocketSharp.ErrorEventArgs e);
    // 0x0600014B  slot 65535  RVA 0x04E58148
    private void onMessage(object sender, WebSocketSharp.MessageEventArgs e);
    // 0x0600014C  slot 65535  RVA 0x04E5815C
    private void onOpen(object sender, System.EventArgs e);
    // 0x0600014D  slot 65535  RVA 0x04E58374
    internal void Start(WebSocketSharp.Net.WebSockets.WebSocketContext context, WebSocketSharp.Server.WebSocketSessionManager sessions);
    // 0x0600014E  slot 7  RVA 0x04E58690
    protected virtual void OnClose(WebSocketSharp.CloseEventArgs e);
    // 0x0600014F  slot 8  RVA 0x04E58694
    protected virtual void OnError(WebSocketSharp.ErrorEventArgs e);
    // 0x06000150  slot 9  RVA 0x04E58698
    protected virtual void OnMessage(WebSocketSharp.MessageEventArgs e);
    // 0x06000151  slot 10  RVA 0x04E5869C
    protected virtual void OnOpen();
    // 0x06000152  slot 65535  RVA 0x04E586A0
    protected void Send(string data);
    // 0x17000038
    public T QueryString { get; set; }
    // 0x17000039
    public T ConnectionState { get; set; }
    // 0x1700003A
    public T Context { get; set; }
    // 0x1700003B
    public T ID { get; set; }
  }
}

  // token 0x02000030
  private sealed class <>c__DisplayClass63_0
  {
    // 0x04000113
    int retry;
    // 0x04000114
    WebSocketSharp.Net.WebSockets.TcpListenerWebSocketContext context;
    // 0x04000115
    WebSocketSharp.Server.WebSocketServer <>4__this;
    // 0x04000116
    string chal;
    // 0x04000117
    System.Func<bool> auth;
    // 0x06000169  slot 65535  RVA 0x04E5B430
    public void .ctor();
    // 0x0600016A  slot 65535  RVA 0x04E6134C
    internal bool <authenticateClient>b__0();
  }

  // token 0x02000031
  private sealed class <>c__DisplayClass70_0
  {
    // 0x04000118
    System.Net.Sockets.TcpClient cl;
    // 0x04000119
    WebSocketSharp.Server.WebSocketServer <>4__this;
    // 0x0600016B  slot 65535  RVA 0x04E5BD9C
    public void .ctor();
    // 0x0600016C  slot 65535  RVA 0x04E61408
    internal void <receiveRequest>b__0(object state);
  }

namespace WebSocketSharp.Server
{
  // token 0x0200002F
  public class WebSocketServer
  {
    // 0x040000FF
    System.Net.IPAddress _address;
    // 0x04000100
    bool _allowForwardedRequest;
    // 0x04000101
    WebSocketSharp.Net.AuthenticationSchemes _authSchemes;
    // 0x04000102
    string _defaultRealm;
    // 0x04000103
    bool _dnsStyle;
    // 0x04000104
    string _hostname;
    // 0x04000105
    System.Net.Sockets.TcpListener _listener;
    // 0x04000106
    WebSocketSharp.Logger _log;
    // 0x04000107
    int _port;
    // 0x04000108
    string _realm;
    // 0x04000109
    string _realmInUse;
    // 0x0400010A
    System.Threading.Thread _receiveThread;
    // 0x0400010B
    bool _reuseAddress;
    // 0x0400010C
    bool _secure;
    // 0x0400010D
    WebSocketSharp.Server.WebSocketServiceManager _services;
    // 0x0400010E
    WebSocketSharp.Net.ServerSslConfiguration _sslConfig;
    // 0x0400010F
    WebSocketSharp.Net.ServerSslConfiguration _sslConfigInUse;
    // 0x04000110
    WebSocketSharp.Server.ServerState _state;
    // 0x04000111
    object _sync;
    // 0x04000112
    System.Func<System.Security.Principal.IIdentity, WebSocketSharp.Net.NetworkCredential> _userCredFinder;
    // 0x06000153  slot 65535  RVA 0x04E5A970
    private static void .cctor();
    // 0x06000154  slot 65535  RVA 0x04E5A9D4
    public void .ctor(System.Net.IPAddress address, int port);
    // 0x06000155  slot 65535  RVA 0x04E5A9E0
    public void .ctor(System.Net.IPAddress address, int port, bool secure);
    // 0x06000156  slot 65535  RVA 0x04E5AD18
    public System.Net.IPAddress get_Address();
    // 0x06000157  slot 65535  RVA 0x04E5AD20
    public bool get_IsListening();
    // 0x06000158  slot 65535  RVA 0x04E5AD48
    public int get_Port();
    // 0x06000159  slot 65535  RVA 0x04E5AD50
    public WebSocketSharp.Server.WebSocketServiceManager get_WebSocketServices();
    // 0x0600015A  slot 65535  RVA 0x04E5AD58
    private void abort();
    // 0x0600015B  slot 65535  RVA 0x04E5B2C4
    private bool authenticateClient(WebSocketSharp.Net.WebSockets.TcpListenerWebSocketContext context);
    // 0x0600015C  slot 65535  RVA 0x04E5B438
    private bool checkHostNameForRequest(string name);
    // 0x0600015D  slot 65535  RVA 0x04E5B4DC
    private string getRealm();
    // 0x0600015E  slot 65535  RVA 0x04E5B558
    private WebSocketSharp.Net.ServerSslConfiguration getSslConfiguration();
    // 0x0600015F  slot 65535  RVA 0x04E5ABB0
    private void init(string hostname, System.Net.IPAddress address, int port, bool secure);
    // 0x06000160  slot 65535  RVA 0x04E5B724
    private void processRequest(WebSocketSharp.Net.WebSockets.TcpListenerWebSocketContext context);
    // 0x06000161  slot 65535  RVA 0x04E5BADC
    private void receiveRequest();
    // 0x06000162  slot 65535  RVA 0x04E5BDA4
    private void start();
    // 0x06000163  slot 65535  RVA 0x04E5C2A8
    private void startReceiving();
    // 0x06000164  slot 65535  RVA 0x04E5C474
    private void stop(ushort code, string reason);
    // 0x06000165  slot 65535  RVA 0x04E5C74C
    private void stopReceiving(int millisecondsTimeout);
    // 0x06000166  slot 65535  no body
    public void AddWebSocketService(string path);
    // 0x06000167  slot 65535  RVA 0x04E5C790
    public void Start();
    // 0x06000168  slot 65535  RVA 0x04E5C7DC
    public void Stop();
    // 0x1700003C
    public T Address { get; set; }
    // 0x1700003D
    public T IsListening { get; set; }
    // 0x1700003E
    public T Port { get; set; }
    // 0x1700003F
    public T WebSocketServices { get; set; }
  }
}

namespace WebSocketSharp.Server
{
  // token 0x02000032
  public interface WebSocketServiceHost
  {
    // 0x0400011A
    WebSocketSharp.Logger _log;
    // 0x0400011B
    string _path;
    // 0x0400011C
    WebSocketSharp.Server.WebSocketSessionManager _sessions;
    // 0x0600016D  slot 65535  RVA 0x04E5C850
    protected void .ctor(string path, WebSocketSharp.Logger log);
    // 0x0600016E  slot 65535  RVA 0x04E5CA68
    public void set_KeepClean(bool value);
    // 0x0600016F  slot 65535  RVA 0x04E5CB88
    public WebSocketSharp.Server.WebSocketSessionManager get_Sessions();
    // 0x06000170  slot 65535  RVA 0x04E5CB90
    public System.TimeSpan get_WaitTime();
    // 0x06000171  slot 65535  RVA 0x04E5CBAC
    public void set_WaitTime(System.TimeSpan value);
    // 0x06000172  slot 65535  RVA 0x04E5CD6C
    internal void Start();
    // 0x06000173  slot 65535  RVA 0x04E5BA9C
    internal void StartSession(WebSocketSharp.Net.WebSockets.WebSocketContext context);
    // 0x06000174  slot 65535  RVA 0x04E5CE74
    internal void Stop(ushort code, string reason);
    // 0x06000175  slot 4  no body
    protected virtual WebSocketSharp.Server.WebSocketBehavior CreateSession();
    // 0x17000040
    public void KeepClean { get; set; }
    // 0x17000041
    public T Sessions { get; set; }
    // 0x17000042
    public T WaitTime { get; set; }
  }
}

  // token 0x02000034
  private sealed class <>c__DisplayClass4_0
  {
    // 0x0400011E
    System.Action<TBehavior> initializer;
    // 0x06000179  slot 65535  no body
    public void .ctor();
    // 0x0600017A  slot 65535  no body
    internal TBehavior <createSessionCreator>b__1();
  }

  // token 0x02000035
  private sealed class <>c
  {
    // 0x0400011F
    <TBehavior> <>9;
    // 0x04000120
    System.Func<TBehavior> <>9__4_0;
    // 0x0600017B  slot 65535  no body
    private static void .cctor();
    // 0x0600017C  slot 65535  no body
    public void .ctor();
    // 0x0600017D  slot 65535  no body
    internal TBehavior <createSessionCreator>b__4_0();
  }

namespace WebSocketSharp.Server
{
  // token 0x02000033
  internal class WebSocketServiceHost`1 : WebSocketSharp.Server.WebSocketServiceHost
  {
    // 0x0400011D
    System.Func<TBehavior> _creator;
    // 0x06000176  slot 65535  no body
    internal void .ctor(string path, System.Action<TBehavior> initializer, WebSocketSharp.Logger log);
    // 0x06000177  slot 65535  no body
    private static System.Func<TBehavior> createSessionCreator(System.Action<TBehavior> initializer);
    // 0x06000178  slot 4  no body
    protected virtual WebSocketSharp.Server.WebSocketBehavior CreateSession();
  }
}

namespace WebSocketSharp.Server
{
  // token 0x02000036
  public class WebSocketServiceManager
  {
    // 0x04000121
    System.Collections.Generic.Dictionary<string, WebSocketSharp.Server.WebSocketServiceHost> _hosts;
    // 0x04000122
    bool _keepClean;
    // 0x04000123
    WebSocketSharp.Logger _log;
    // 0x04000124
    WebSocketSharp.Server.ServerState _state;
    // 0x04000125
    object _sync;
    // 0x04000126
    System.TimeSpan _waitTime;
    // 0x0600017E  slot 65535  RVA 0x04E5B5C0
    internal void .ctor(WebSocketSharp.Logger log);
    // 0x0600017F  slot 65535  RVA 0x04E5CF7C
    public WebSocketSharp.Server.WebSocketServiceHost get_Item(string path);
    // 0x06000180  slot 65535  RVA 0x04E5B940
    internal bool InternalTryGetServiceHost(string path, WebSocketSharp.Server.WebSocketServiceHost host);
    // 0x06000181  slot 65535  RVA 0x04E5C060
    internal void Start();
    // 0x06000182  slot 65535  RVA 0x04E5B058
    internal void Stop(ushort code, string reason);
    // 0x06000183  slot 65535  no body
    public void AddService(string path, System.Action<TBehavior> initializer);
    // 0x17000043
    public T Item { get; set; }
  }
}

  // token 0x02000038
  private sealed class <get_InactiveIDs>d__21
  {
    // 0x04000131
    int <>1__state;
    // 0x04000132
    string <>2__current;
    // 0x04000133
    int <>l__initialThreadId;
    // 0x04000134
    WebSocketSharp.Server.WebSocketSessionManager <>4__this;
    // 0x04000135
    Enumerator<string, bool> <>7__wrap1;
    // 0x0600019A  slot 65535  RVA 0x04E5D3E4
    public void .ctor(int <>1__state);
    // 0x0600019B  slot 7  RVA 0x04E615B8
    private virtual sealed void System.IDisposable.Dispose();
    // 0x0600019C  slot 8  RVA 0x04E61628
    private virtual sealed bool MoveNext();
    // 0x0600019D  slot 65535  RVA 0x04E615D4
    private void <>m__Finally1();
    // 0x0600019E  slot 6  RVA 0x04E6180C
    private virtual sealed string System.Collections.Generic.IEnumerator<System.String>.get_Current();
    // 0x0600019F  slot 10  RVA 0x04E61814
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060001A0  slot 9  RVA 0x04E61854
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x060001A1  slot 4  RVA 0x04E6185C
    private virtual sealed System.Collections.Generic.IEnumerator<string> System.Collections.Generic.IEnumerable<System.String>.GetEnumerator();
    // 0x060001A2  slot 5  RVA 0x04E61904
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x17000049
    public T System.Collections.Generic.IEnumerator<System.String>.Current { get; set; }
    // 0x1700004A
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace WebSocketSharp.Server
{
  // token 0x02000037
  public class WebSocketSessionManager
  {
    // 0x04000127
    byte[] _emptyPingFrameAsBytes;
    // 0x04000128
    object _forSweep;
    // 0x04000129
    bool _keepClean;
    // 0x0400012A
    WebSocketSharp.Logger _log;
    // 0x0400012B
    System.Collections.Generic.Dictionary<string, WebSocketSharp.Server.IWebSocketSession> _sessions;
    // 0x0400012C
    WebSocketSharp.Server.ServerState _state;
    // 0x0400012D
    bool _sweeping;
    // 0x0400012E
    System.Timers.Timer _sweepTimer;
    // 0x0400012F
    object _sync;
    // 0x04000130
    System.TimeSpan _waitTime;
    // 0x06000184  slot 65535  RVA 0x04E5D130
    private static void .cctor();
    // 0x06000185  slot 65535  RVA 0x04E5C8CC
    internal void .ctor(WebSocketSharp.Logger log);
    // 0x06000186  slot 65535  RVA 0x04E5D25C
    public int get_Count();
    // 0x06000187  slot 65535  RVA 0x04E5D368
    public System.Collections.Generic.IEnumerable<string> get_InactiveIDs();
    // 0x06000188  slot 65535  RVA 0x04E5CA84
    public void set_KeepClean(bool value);
    // 0x06000189  slot 65535  RVA 0x04E5D45C
    public System.Collections.Generic.IEnumerable<WebSocketSharp.Server.IWebSocketSession> get_Sessions();
    // 0x0600018A  slot 65535  RVA 0x04E5D720
    public System.TimeSpan get_WaitTime();
    // 0x0600018B  slot 65535  RVA 0x04E5CBC4
    public void set_WaitTime(System.TimeSpan value);
    // 0x0600018C  slot 65535  RVA 0x04E5D728
    private void broadcast(WebSocketSharp.Opcode opcode, byte[] data, System.Action completed);
    // 0x0600018D  slot 65535  RVA 0x04E5DD4C
    private void broadcast(WebSocketSharp.Opcode opcode, System.IO.Stream stream, System.Action completed);
    // 0x0600018E  slot 65535  RVA 0x04E5E4BC
    private System.Collections.Generic.Dictionary<string, bool> broadping(byte[] frameAsBytes);
    // 0x0600018F  slot 65535  RVA 0x04E5D41C
    private bool canSet();
    // 0x06000190  slot 65535  RVA 0x04E5E984
    private static string createID();
    // 0x06000191  slot 65535  RVA 0x04E5D190
    private void setSweepTimer(double interval);
    // 0x06000192  slot 65535  RVA 0x04E5EA1C
    private void stop(WebSocketSharp.PayloadData payloadData, bool send);
    // 0x06000193  slot 65535  RVA 0x04E58208
    internal string Add(WebSocketSharp.Server.IWebSocketSession session);
    // 0x06000194  slot 65535  RVA 0x04E58020
    internal bool Remove(string id);
    // 0x06000195  slot 65535  RVA 0x04E5CD84
    internal void Start();
    // 0x06000196  slot 65535  RVA 0x04E5CE8C
    internal void Stop(ushort code, string reason);
    // 0x06000197  slot 65535  RVA 0x04E5EDC8
    public void Broadcast(string data);
    // 0x06000198  slot 65535  RVA 0x04E5EFD4
    public void Sweep();
    // 0x06000199  slot 65535  RVA 0x04E5F6A8
    private void <setSweepTimer>b__39_0(object sender, System.Timers.ElapsedEventArgs e);
    // 0x17000044
    public T Count { get; set; }
    // 0x17000045
    public T InactiveIDs { get; set; }
    // 0x17000046
    public void KeepClean { get; set; }
    // 0x17000047
    public T Sessions { get; set; }
    // 0x17000048
    public T WaitTime { get; set; }
  }
}

namespace WebSocketSharp.Net
{
  // token 0x02000039
  internal interface AuthenticationBase
  {
    // 0x04000136
    WebSocketSharp.Net.AuthenticationSchemes _scheme;
    // 0x04000137
    System.Collections.Specialized.NameValueCollection Parameters;
    // 0x060001A3  slot 65535  RVA 0x03B0B4B0
    protected void .ctor(WebSocketSharp.Net.AuthenticationSchemes scheme, System.Collections.Specialized.NameValueCollection parameters);
    // 0x060001A4  slot 65535  RVA 0x03B0B4EC
    public WebSocketSharp.Net.AuthenticationSchemes get_Scheme();
    // 0x060001A5  slot 65535  RVA 0x03B0B4F4
    internal static string CreateNonceValue();
    // 0x060001A6  slot 65535  RVA 0x03B0B660
    internal static System.Collections.Specialized.NameValueCollection ParseParameters(string value);
    // 0x060001A7  slot 4  no body
    internal abstract string ToBasicString();
    // 0x060001A8  slot 5  no body
    internal abstract string ToDigestString();
    // 0x060001A9  slot 3  RVA 0x03B0BC18
    public virtual string ToString();
    // 0x1700004B
    public T Scheme { get; set; }
  }
}

namespace WebSocketSharp.Net
{
  // token 0x0200003A
  internal class AuthenticationChallenge : WebSocketSharp.Net.AuthenticationBase
  {
    // 0x060001AA  slot 65535  RVA 0x03B0BCA0
    internal void .ctor(WebSocketSharp.Net.AuthenticationSchemes scheme, string realm);
    // 0x060001AB  slot 4  RVA 0x03B0BE14
    internal abstract string ToBasicString();
    // 0x060001AC  slot 5  RVA 0x03B0BE94
    internal abstract string ToDigestString();
  }
}

namespace WebSocketSharp.Net
{
  // token 0x0200003B
  internal class AuthenticationResponse : WebSocketSharp.Net.AuthenticationBase
  {
    // 0x060001AD  slot 65535  RVA 0x03B0C148
    private void .ctor(WebSocketSharp.Net.AuthenticationSchemes scheme, System.Collections.Specialized.NameValueCollection parameters);
    // 0x060001AE  slot 65535  RVA 0x03B0C184
    private static string createA1(string username, string password, string realm);
    // 0x060001AF  slot 65535  RVA 0x03B0C1EC
    private static string createA1(string username, string password, string realm, string nonce, string cnonce);
    // 0x060001B0  slot 65535  RVA 0x03B0C3C8
    private static string createA2(string method, string uri);
    // 0x060001B1  slot 65535  RVA 0x03B0C428
    private static string createA2(string method, string uri, string entity);
    // 0x060001B2  slot 65535  RVA 0x03B0C27C
    private static string hash(string value);
    // 0x060001B3  slot 65535  RVA 0x03B0C49C
    internal static string CreateRequestDigest(System.Collections.Specialized.NameValueCollection parameters);
    // 0x060001B4  slot 65535  RVA 0x03B0C910
    internal static WebSocketSharp.Net.AuthenticationResponse Parse(string value);
    // 0x060001B5  slot 65535  RVA 0x03B0CB68
    internal static System.Collections.Specialized.NameValueCollection ParseBasicCredentials(string value);
    // 0x060001B6  slot 4  RVA 0x03B0CD30
    internal abstract string ToBasicString();
    // 0x060001B7  slot 5  RVA 0x03B0CE70
    internal abstract string ToDigestString();
    // 0x060001B8  slot 65535  RVA 0x03B0D254
    public System.Security.Principal.IIdentity ToIdentity();
  }
}

namespace WebSocketSharp.Net
{
  // token 0x0200003C
  public sealed enum AuthenticationSchemes
  {
    // 0x04000138
    int value__;
    // 0x04000139
    WebSocketSharp.Net.AuthenticationSchemes None;
    // 0x0400013A
    WebSocketSharp.Net.AuthenticationSchemes Digest;
    // 0x0400013B
    WebSocketSharp.Net.AuthenticationSchemes Basic;
    // 0x0400013C
    WebSocketSharp.Net.AuthenticationSchemes Anonymous;
  }
}

namespace WebSocketSharp.Net
{
  // token 0x0200003D
  public sealed class Cookie
  {
    // 0x0400013D
    string _comment;
    // 0x0400013E
    System.Uri _commentUri;
    // 0x0400013F
    bool _discard;
    // 0x04000140
    string _domain;
    // 0x04000141
    int[] _emptyPorts;
    // 0x04000142
    System.DateTime _expires;
    // 0x04000143
    bool _httpOnly;
    // 0x04000144
    string _name;
    // 0x04000145
    string _path;
    // 0x04000146
    string _port;
    // 0x04000147
    int[] _ports;
    // 0x04000148
    char[] _reservedCharsForValue;
    // 0x04000149
    string _sameSite;
    // 0x0400014A
    bool _secure;
    // 0x0400014B
    System.DateTime _timeStamp;
    // 0x0400014C
    string _value;
    // 0x0400014D
    int _version;
    // 0x060001B9  slot 65535  RVA 0x03B0D644
    private static void .cctor();
    // 0x060001BA  slot 65535  RVA 0x03B0D710
    internal void .ctor();
    // 0x060001BB  slot 65535  RVA 0x03B0D820
    public void .ctor(string name, string value);
    // 0x060001BC  slot 65535  RVA 0x03B0D890
    public void .ctor(string name, string value, string path, string domain);
    // 0x060001BD  slot 65535  RVA 0x03B0DCC8
    internal int get_MaxAge();
    // 0x060001BE  slot 65535  RVA 0x03B0DE30
    internal void set_MaxAge(int value);
    // 0x060001BF  slot 65535  RVA 0x03B0DEE8
    internal void set_SameSite(string value);
    // 0x060001C0  slot 65535  RVA 0x03B0DEF0
    internal void set_Comment(string value);
    // 0x060001C1  slot 65535  RVA 0x03B0DEF8
    internal void set_CommentUri(System.Uri value);
    // 0x060001C2  slot 65535  RVA 0x03B0DF00
    internal void set_Discard(bool value);
    // 0x060001C3  slot 65535  RVA 0x03B0DF0C
    public void set_Domain(string value);
    // 0x060001C4  slot 65535  RVA 0x03B0DF80
    public System.DateTime get_Expires();
    // 0x060001C5  slot 65535  RVA 0x03B0DF88
    public void set_Expires(System.DateTime value);
    // 0x060001C6  slot 65535  RVA 0x03B0DF90
    public void set_HttpOnly(bool value);
    // 0x060001C7  slot 65535  RVA 0x03B0DF9C
    public string get_Name();
    // 0x060001C8  slot 65535  RVA 0x03B0DFA4
    public string get_Path();
    // 0x060001C9  slot 65535  RVA 0x03B0DFAC
    public void set_Path(string value);
    // 0x060001CA  slot 65535  RVA 0x03B0E020
    internal void set_Port(string value);
    // 0x060001CB  slot 65535  RVA 0x03B0E244
    public void set_Secure(bool value);
    // 0x060001CC  slot 65535  RVA 0x03B0E250
    public int get_Version();
    // 0x060001CD  slot 65535  RVA 0x03B0E258
    internal void set_Version(int value);
    // 0x060001CE  slot 65535  RVA 0x03B0E268
    private static int hash(int i, int j, int k, int l, int m);
    // 0x060001CF  slot 65535  RVA 0x03B0D77C
    private void init(string name, string value, string path, string domain);
    // 0x060001D0  slot 65535  RVA 0x03B0E29C
    private string toResponseStringVersion0();
    // 0x060001D1  slot 65535  RVA 0x03B0E5C4
    private string toResponseStringVersion1();
    // 0x060001D2  slot 65535  RVA 0x03B0E0A4
    private static bool tryCreatePorts(string value, int[] result);
    // 0x060001D3  slot 65535  RVA 0x03B0EB00
    internal bool EqualsWithoutValue(WebSocketSharp.Net.Cookie cookie);
    // 0x060001D4  slot 65535  RVA 0x03B0EB94
    internal string ToRequestString(System.Uri uri);
    // 0x060001D5  slot 65535  RVA 0x03B0F020
    internal string ToResponseString();
    // 0x060001D6  slot 65535  RVA 0x03B0F0AC
    internal static bool TryCreate(string name, string value, WebSocketSharp.Net.Cookie result);
    // 0x060001D7  slot 0  RVA 0x03B0F198
    public virtual bool Equals(object comparand);
    // 0x060001D8  slot 2  RVA 0x03B0F290
    public virtual int GetHashCode();
    // 0x060001D9  slot 3  RVA 0x03B0F450
    public virtual string ToString();
    // 0x1700004C
    public T MaxAge { get; set; }
    // 0x1700004D
    public void SameSite { get; set; }
    // 0x1700004E
    public void Comment { get; set; }
    // 0x1700004F
    public void CommentUri { get; set; }
    // 0x17000050
    public void Discard { get; set; }
    // 0x17000051
    public void Domain { get; set; }
    // 0x17000052
    public T Expires { get; set; }
    // 0x17000053
    public void HttpOnly { get; set; }
    // 0x17000054
    public FieldType Name { get; set; }
    // 0x17000055
    public ReturnType Path { get; set; }
    // 0x17000056
    public void Port { get; set; }
    // 0x17000057
    public void Secure { get; set; }
    // 0x17000058
    public FieldType Version { get; set; }
  }
}

namespace WebSocketSharp.Net
{
  // token 0x0200003E
  public class CookieCollection
  {
    // 0x0400014E
    System.Collections.Generic.List<WebSocketSharp.Net.Cookie> _list;
    // 0x0400014F
    bool _readOnly;
    // 0x04000150
    object _sync;
    // 0x060001DA  slot 65535  RVA 0x03B0F458
    public void .ctor();
    // 0x060001DB  slot 65535  RVA 0x03B0F558
    internal System.Collections.Generic.IEnumerable<WebSocketSharp.Net.Cookie> get_Sorted();
    // 0x060001DC  slot 4  RVA 0x03B0F66C
    public virtual sealed int get_Count();
    // 0x060001DD  slot 5  RVA 0x03B0F6B8
    public virtual sealed bool get_IsReadOnly();
    // 0x060001DE  slot 65535  RVA 0x03B0F6C0
    private void add(WebSocketSharp.Net.Cookie cookie);
    // 0x060001DF  slot 65535  RVA 0x03B0F820
    private static int compareForSorted(WebSocketSharp.Net.Cookie x, WebSocketSharp.Net.Cookie y);
    // 0x060001E0  slot 65535  RVA 0x03B0F890
    private static WebSocketSharp.Net.CookieCollection parseRequest(string value);
    // 0x060001E1  slot 65535  RVA 0x03B0FE78
    private static WebSocketSharp.Net.CookieCollection parseResponse(string value);
    // 0x060001E2  slot 65535  RVA 0x03B0F770
    private int search(WebSocketSharp.Net.Cookie cookie);
    // 0x060001E3  slot 65535  RVA 0x03B108A8
    private static string urlDecode(string s, System.Text.Encoding encoding);
    // 0x060001E4  slot 65535  RVA 0x03B10C18
    internal static WebSocketSharp.Net.CookieCollection Parse(string value, bool response);
    // 0x060001E5  slot 6  RVA 0x03B10D04
    public virtual sealed void Add(WebSocketSharp.Net.Cookie cookie);
    // 0x060001E6  slot 7  RVA 0x03B10DA4
    public virtual sealed void Clear();
    // 0x060001E7  slot 8  RVA 0x03B10E48
    public virtual sealed bool Contains(WebSocketSharp.Net.Cookie cookie);
    // 0x060001E8  slot 9  RVA 0x03B10EB8
    public virtual sealed void CopyTo(WebSocketSharp.Net.Cookie[] array, int index);
    // 0x060001E9  slot 11  RVA 0x03B11010
    public virtual sealed System.Collections.Generic.IEnumerator<WebSocketSharp.Net.Cookie> GetEnumerator();
    // 0x060001EA  slot 10  RVA 0x03B110A4
    public virtual sealed bool Remove(WebSocketSharp.Net.Cookie cookie);
    // 0x060001EB  slot 12  RVA 0x03B111B4
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x17000059
    public T Sorted { get; set; }
    // 0x1700005A
    public T Count { get; set; }
    // 0x1700005B
    public T IsReadOnly { get; set; }
  }
}

namespace WebSocketSharp.Net
{
  // token 0x0200003F
  public class CookieException : System.FormatException
  {
    // 0x060001EC  slot 65535  RVA 0x03B10CFC
    internal void .ctor(string message, System.Exception innerException);
    // 0x060001ED  slot 65535  RVA 0x03B11248
    protected void .ctor(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext);
    // 0x060001EE  slot 65535  RVA 0x03B11250
    public void .ctor();
    // 0x060001EF  slot 12  RVA 0x03B11258
    public virtual void GetObjectData(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext);
    // 0x060001F0  slot 4  RVA 0x03B11260
    private virtual sealed void System.Runtime.Serialization.ISerializable.GetObjectData(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext);
  }
}

namespace WebSocketSharp.Net
{
  // token 0x02000040
  public class HttpBasicIdentity : System.Security.Principal.GenericIdentity
  {
    // 0x04000151
    string _password;
    // 0x060001F1  slot 65535  RVA 0x03B0D400
    internal void .ctor(string username, string password);
    // 0x060001F2  slot 15  RVA 0x03B17334
    public virtual string get_Password();
    // 0x1700005C
    public T Password { get; set; }
  }
}

namespace WebSocketSharp.Net
{
  // token 0x02000041
  public class HttpDigestIdentity : System.Security.Principal.GenericIdentity
  {
    // 0x04000152
    System.Collections.Specialized.NameValueCollection _parameters;
    // 0x060001F3  slot 65535  RVA 0x03B0D36C
    internal void .ctor(System.Collections.Specialized.NameValueCollection parameters);
    // 0x060001F4  slot 65535  RVA 0x03B1733C
    internal bool IsValid(string password, string realm, string method, string entity);
  }
}

namespace WebSocketSharp.Net
{
  // token 0x02000042
  internal class HttpHeaderInfo
  {
    // 0x04000153
    string _headerName;
    // 0x04000154
    WebSocketSharp.Net.HttpHeaderType _headerType;
    // 0x060001F5  slot 65535  RVA 0x03B174AC
    internal void .ctor(string headerName, WebSocketSharp.Net.HttpHeaderType headerType);
    // 0x060001F6  slot 65535  RVA 0x03B174E8
    internal bool get_IsMultiValueInRequest();
    // 0x060001F7  slot 65535  RVA 0x03B174F4
    internal bool get_IsMultiValueInResponse();
    // 0x060001F8  slot 65535  RVA 0x03B17500
    public string get_HeaderName();
    // 0x060001F9  slot 65535  RVA 0x03B17508
    public bool get_IsRequest();
    // 0x060001FA  slot 65535  RVA 0x03B17514
    public bool get_IsResponse();
    // 0x060001FB  slot 65535  RVA 0x03B17520
    public bool IsMultiValue(bool response);
    // 0x060001FC  slot 65535  RVA 0x03B17550
    public bool IsRestricted(bool response);
    // 0x1700005D
    public T IsMultiValueInRequest { get; set; }
    // 0x1700005E
    public T IsMultiValueInResponse { get; set; }
    // 0x1700005F
    public T HeaderName { get; set; }
    // 0x17000060
    public T IsRequest { get; set; }
    // 0x17000061
    public T IsResponse { get; set; }
  }
}

namespace WebSocketSharp.Net
{
  // token 0x02000043
  internal sealed enum HttpHeaderType
  {
    // 0x04000155
    int value__;
    // 0x04000156
    WebSocketSharp.Net.HttpHeaderType Unspecified;
    // 0x04000157
    WebSocketSharp.Net.HttpHeaderType Request;
    // 0x04000158
    WebSocketSharp.Net.HttpHeaderType Response;
    // 0x04000159
    WebSocketSharp.Net.HttpHeaderType Restricted;
    // 0x0400015A
    WebSocketSharp.Net.HttpHeaderType MultiValue;
    // 0x0400015B
    WebSocketSharp.Net.HttpHeaderType MultiValueInRequest;
    // 0x0400015C
    WebSocketSharp.Net.HttpHeaderType MultiValueInResponse;
  }
}

namespace WebSocketSharp.Net
{
  // token 0x02000044
  public sealed enum HttpStatusCode
  {
    // 0x0400015D
    int value__;
    // 0x0400015E
    WebSocketSharp.Net.HttpStatusCode Continue;
    // 0x0400015F
    WebSocketSharp.Net.HttpStatusCode SwitchingProtocols;
    // 0x04000160
    WebSocketSharp.Net.HttpStatusCode OK;
    // 0x04000161
    WebSocketSharp.Net.HttpStatusCode Created;
    // 0x04000162
    WebSocketSharp.Net.HttpStatusCode Accepted;
    // 0x04000163
    WebSocketSharp.Net.HttpStatusCode NonAuthoritativeInformation;
    // 0x04000164
    WebSocketSharp.Net.HttpStatusCode NoContent;
    // 0x04000165
    WebSocketSharp.Net.HttpStatusCode ResetContent;
    // 0x04000166
    WebSocketSharp.Net.HttpStatusCode PartialContent;
    // 0x04000167
    WebSocketSharp.Net.HttpStatusCode MultipleChoices;
    // 0x04000168
    WebSocketSharp.Net.HttpStatusCode Ambiguous;
    // 0x04000169
    WebSocketSharp.Net.HttpStatusCode MovedPermanently;
    // 0x0400016A
    WebSocketSharp.Net.HttpStatusCode Moved;
    // 0x0400016B
    WebSocketSharp.Net.HttpStatusCode Found;
    // 0x0400016C
    WebSocketSharp.Net.HttpStatusCode Redirect;
    // 0x0400016D
    WebSocketSharp.Net.HttpStatusCode SeeOther;
    // 0x0400016E
    WebSocketSharp.Net.HttpStatusCode RedirectMethod;
    // 0x0400016F
    WebSocketSharp.Net.HttpStatusCode NotModified;
    // 0x04000170
    WebSocketSharp.Net.HttpStatusCode UseProxy;
    // 0x04000171
    WebSocketSharp.Net.HttpStatusCode Unused;
    // 0x04000172
    WebSocketSharp.Net.HttpStatusCode TemporaryRedirect;
    // 0x04000173
    WebSocketSharp.Net.HttpStatusCode RedirectKeepVerb;
    // 0x04000174
    WebSocketSharp.Net.HttpStatusCode BadRequest;
    // 0x04000175
    WebSocketSharp.Net.HttpStatusCode Unauthorized;
    // 0x04000176
    WebSocketSharp.Net.HttpStatusCode PaymentRequired;
    // 0x04000177
    WebSocketSharp.Net.HttpStatusCode Forbidden;
    // 0x04000178
    WebSocketSharp.Net.HttpStatusCode NotFound;
    // 0x04000179
    WebSocketSharp.Net.HttpStatusCode MethodNotAllowed;
    // 0x0400017A
    WebSocketSharp.Net.HttpStatusCode NotAcceptable;
    // 0x0400017B
    WebSocketSharp.Net.HttpStatusCode ProxyAuthenticationRequired;
    // 0x0400017C
    WebSocketSharp.Net.HttpStatusCode RequestTimeout;
    // 0x0400017D
    WebSocketSharp.Net.HttpStatusCode Conflict;
    // 0x0400017E
    WebSocketSharp.Net.HttpStatusCode Gone;
    // 0x0400017F
    WebSocketSharp.Net.HttpStatusCode LengthRequired;
    // 0x04000180
    WebSocketSharp.Net.HttpStatusCode PreconditionFailed;
    // 0x04000181
    WebSocketSharp.Net.HttpStatusCode RequestEntityTooLarge;
    // 0x04000182
    WebSocketSharp.Net.HttpStatusCode RequestUriTooLong;
    // 0x04000183
    WebSocketSharp.Net.HttpStatusCode UnsupportedMediaType;
    // 0x04000184
    WebSocketSharp.Net.HttpStatusCode RequestedRangeNotSatisfiable;
    // 0x04000185
    WebSocketSharp.Net.HttpStatusCode ExpectationFailed;
    // 0x04000186
    WebSocketSharp.Net.HttpStatusCode InternalServerError;
    // 0x04000187
    WebSocketSharp.Net.HttpStatusCode NotImplemented;
    // 0x04000188
    WebSocketSharp.Net.HttpStatusCode BadGateway;
    // 0x04000189
    WebSocketSharp.Net.HttpStatusCode ServiceUnavailable;
    // 0x0400018A
    WebSocketSharp.Net.HttpStatusCode GatewayTimeout;
    // 0x0400018B
    WebSocketSharp.Net.HttpStatusCode HttpVersionNotSupported;
  }
}

namespace WebSocketSharp.Net
{
  // token 0x02000045
  internal sealed interface HttpUtility
  {
    // 0x0400018C
    char[] _hexChars;
    // 0x0400018D
    object _sync;
    // 0x060001FD  slot 65535  RVA 0x03B18854
    private static void .cctor();
    // 0x060001FE  slot 65535  RVA 0x03B188FC
    private static int getNumber(char c);
    // 0x060001FF  slot 65535  RVA 0x03B1894C
    private static int getNumber(byte[] bytes, int offset, int count);
    // 0x06000200  slot 65535  RVA 0x03B18A6C
    private static bool isAlphabet(char c);
    // 0x06000201  slot 65535  RVA 0x03B18A98
    private static bool isNumeric(char c);
    // 0x06000202  slot 65535  RVA 0x03B18AAC
    private static bool isUnreserved(char c);
    // 0x06000203  slot 65535  RVA 0x03B18AE4
    private static byte[] urlDecodeToBytes(byte[] bytes, int offset, int count);
    // 0x06000204  slot 65535  RVA 0x03B18DAC
    private static void urlEncode(byte b, System.IO.Stream output);
    // 0x06000205  slot 65535  RVA 0x03B18FDC
    private static byte[] urlEncodeToBytes(byte[] bytes, int offset, int count);
    // 0x06000206  slot 65535  RVA 0x03B191F8
    internal static System.Uri CreateRequestUrl(string requestUri, string host, bool websocketRequest, bool secure);
    // 0x06000207  slot 65535  RVA 0x03B19554
    internal static System.Security.Principal.IPrincipal CreateUser(string response, WebSocketSharp.Net.AuthenticationSchemes scheme, string realm, string method, System.Func<System.Security.Principal.IIdentity, WebSocketSharp.Net.NetworkCredential> credentialsFinder);
    // 0x06000208  slot 65535  RVA 0x03B167F8
    internal static System.Text.Encoding GetEncoding(string contentType);
    // 0x06000209  slot 65535  RVA 0x03B10AE4
    public static string UrlDecode(string s, System.Text.Encoding encoding);
    // 0x0600020A  slot 65535  RVA 0x03B0E9F4
    public static string UrlEncode(string s);
    // 0x0600020B  slot 65535  RVA 0x03B199A4
    public static string UrlEncode(string s, System.Text.Encoding encoding);
  }
}

namespace WebSocketSharp.Net
{
  // token 0x02000046
  public class HttpVersion
  {
    // 0x0400018E
    System.Version Version10;
    // 0x0400018F
    System.Version Version11;
    // 0x0600020C  slot 65535  RVA 0x03B19B30
    private static void .cctor();
  }
}

namespace WebSocketSharp.Net
{
  // token 0x02000047
  public class NetworkCredential
  {
    // 0x04000190
    string _domain;
    // 0x04000191
    string[] _noRoles;
    // 0x04000192
    string _password;
    // 0x04000193
    string[] _roles;
    // 0x04000194
    string _username;
    // 0x0600020D  slot 65535  RVA 0x03B1ACC0
    private static void .cctor();
    // 0x0600020E  slot 65535  RVA 0x03B198DC
    public string get_Password();
    // 0x0600020F  slot 65535  RVA 0x03B19934
    public string[] get_Roles();
    // 0x17000062
    public T Password { get; set; }
    // 0x17000063
    public T Roles { get; set; }
  }
}

namespace WebSocketSharp.Net
{
  // token 0x02000048
  internal sealed class QueryStringCollection : System.Collections.Specialized.NameValueCollection
  {
    // 0x06000210  slot 65535  RVA 0x03B1CBBC
    public void .ctor();
    // 0x06000211  slot 65535  RVA 0x03B1CBC4
    public void .ctor(int capacity);
    // 0x06000212  slot 65535  RVA 0x03B1CBCC
    public static WebSocketSharp.Net.QueryStringCollection Parse(string query, System.Text.Encoding encoding);
    // 0x06000213  slot 3  RVA 0x03B1CF0C
    public virtual string ToString();
  }
}

namespace WebSocketSharp.Net
{
  // token 0x02000049
  public class ServerSslConfiguration
  {
    // 0x04000195
    bool _checkCertRevocation;
    // 0x04000196
    bool _clientCertRequired;
    // 0x04000197
    System.Net.Security.RemoteCertificateValidationCallback _clientCertValidationCallback;
    // 0x04000198
    System.Security.Authentication.SslProtocols _enabledSslProtocols;
    // 0x04000199
    System.Security.Cryptography.X509Certificates.X509Certificate2 _serverCert;
    // 0x06000214  slot 65535  RVA 0x03B1D05C
    public void .ctor();
    // 0x06000215  slot 65535  RVA 0x03B1D084
    public void .ctor(WebSocketSharp.Net.ServerSslConfiguration configuration);
    // 0x06000216  slot 65535  RVA 0x03B1D120
    public bool get_CheckCertificateRevocation();
    // 0x06000217  slot 65535  RVA 0x03B1D128
    public bool get_ClientCertificateRequired();
    // 0x06000218  slot 65535  RVA 0x03B1D130
    public System.Net.Security.RemoteCertificateValidationCallback get_ClientCertificateValidationCallback();
    // 0x06000219  slot 65535  RVA 0x03B1D1B4
    public System.Security.Authentication.SslProtocols get_EnabledSslProtocols();
    // 0x0600021A  slot 65535  RVA 0x03B1D1BC
    public System.Security.Cryptography.X509Certificates.X509Certificate2 get_ServerCertificate();
    // 0x0600021B  slot 65535  RVA 0x03B1D1C4
    private static bool defaultValidateClientCertificate(object sender, System.Security.Cryptography.X509Certificates.X509Certificate certificate, System.Security.Cryptography.X509Certificates.X509Chain chain, System.Net.Security.SslPolicyErrors sslPolicyErrors);
    // 0x17000064
    public T CheckCertificateRevocation { get; set; }
    // 0x17000065
    public T ClientCertificateRequired { get; set; }
    // 0x17000066
    public T ClientCertificateValidationCallback { get; set; }
    // 0x17000067
    public T EnabledSslProtocols { get; set; }
    // 0x17000068
    public T ServerCertificate { get; set; }
  }
}

namespace WebSocketSharp.Net
{
  // token 0x0200004A
  public class WebHeaderCollection : System.Collections.Specialized.NameValueCollection
  {
    // 0x0400019A
    System.Collections.Generic.Dictionary<string, WebSocketSharp.Net.HttpHeaderInfo> _headers;
    // 0x0400019B
    bool _internallyUsed;
    // 0x0400019C
    WebSocketSharp.Net.HttpHeaderType _state;
    // 0x0600021C  slot 65535  RVA 0x03B1DB48
    private static void .cctor();
    // 0x0600021D  slot 65535  RVA 0x03B1F0BC
    protected void .ctor(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext);
    // 0x0600021E  slot 65535  RVA 0x03B17BD0
    public void .ctor();
    // 0x0600021F  slot 23  RVA 0x03B1F348
    public virtual string[] get_AllKeys();
    // 0x06000220  slot 14  RVA 0x03B1F350
    public virtual int get_Count();
    // 0x06000221  slot 65535  RVA 0x03B1F358
    private void add(string name, string value, WebSocketSharp.Net.HttpHeaderType headerType);
    // 0x06000222  slot 65535  RVA 0x03B1F390
    private void checkAllowed(WebSocketSharp.Net.HttpHeaderType headerType);
    // 0x06000223  slot 65535  RVA 0x03B1F3FC
    private static string checkName(string name, string paramName);
    // 0x06000224  slot 65535  RVA 0x03B1F578
    private void checkRestricted(string name, WebSocketSharp.Net.HttpHeaderType headerType);
    // 0x06000225  slot 65535  RVA 0x03B1F6DC
    private static string checkValue(string value, string paramName);
    // 0x06000226  slot 65535  RVA 0x03B1F838
    private static WebSocketSharp.Net.HttpHeaderInfo getHeaderInfo(string name);
    // 0x06000227  slot 65535  RVA 0x03B1F9E8
    private static WebSocketSharp.Net.HttpHeaderType getHeaderType(string name);
    // 0x06000228  slot 65535  RVA 0x03B1FA64
    private static bool isMultiValue(string name, bool response);
    // 0x06000229  slot 65535  RVA 0x03B1F648
    private static bool isRestricted(string name, bool response);
    // 0x0600022A  slot 65535  RVA 0x03B1FB04
    private void set(string name, string value, WebSocketSharp.Net.HttpHeaderType headerType);
    // 0x0600022B  slot 65535  RVA 0x03B17BD8
    internal void InternalSet(string header, bool response);
    // 0x0600022C  slot 15  RVA 0x03B1FB3C
    public virtual void Add(string name, string value);
    // 0x0600022D  slot 20  RVA 0x03B1FC3C
    public virtual string Get(int index);
    // 0x0600022E  slot 16  RVA 0x03B1FC44
    public virtual string Get(string name);
    // 0x0600022F  slot 13  RVA 0x03B1FC4C
    public virtual System.Collections.IEnumerator GetEnumerator();
    // 0x06000230  slot 22  RVA 0x03B1FC54
    public virtual string GetKey(int index);
    // 0x06000231  slot 21  RVA 0x03B1FC5C
    public virtual string[] GetValues(int index);
    // 0x06000232  slot 17  RVA 0x03B1FC84
    public virtual string[] GetValues(string name);
    // 0x06000233  slot 11  RVA 0x03B1FCAC
    public virtual void GetObjectData(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext);
    // 0x06000234  slot 12  RVA 0x03B1FE74
    public virtual void OnDeserialization(object sender);
    // 0x06000235  slot 19  RVA 0x03B1FE78
    public virtual void Remove(string name);
    // 0x06000236  slot 18  RVA 0x03B1FF34
    public virtual void Set(string name, string value);
    // 0x06000237  slot 3  RVA 0x03B20034
    public virtual string ToString();
    // 0x06000238  slot 9  RVA 0x03B20190
    private virtual sealed void System.Runtime.Serialization.ISerializable.GetObjectData(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext);
    // 0x17000069
    public T AllKeys { get; set; }
    // 0x1700006A
    public T Count { get; set; }
  }
}

  // token 0x0200004C
  private sealed class <get_SecWebSocketProtocols>d__39
  {
    // 0x040001A8
    int <>1__state;
    // 0x040001A9
    string <>2__current;
    // 0x040001AA
    int <>l__initialThreadId;
    // 0x040001AB
    WebSocketSharp.Net.WebSockets.TcpListenerWebSocketContext <>4__this;
    // 0x040001AC
    string[] <>7__wrap1;
    // 0x040001AD
    int <>7__wrap2;
    // 0x0600024B  slot 65535  RVA 0x04E60444
    public void .ctor(int <>1__state);
    // 0x0600024C  slot 7  RVA 0x04E6047C
    private virtual sealed void System.IDisposable.Dispose();
    // 0x0600024D  slot 8  RVA 0x04E60480
    private virtual sealed bool MoveNext();
    // 0x0600024E  slot 6  RVA 0x04E60600
    private virtual sealed string System.Collections.Generic.IEnumerator<System.String>.get_Current();
    // 0x0600024F  slot 10  RVA 0x04E60608
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000250  slot 9  RVA 0x04E60648
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x06000251  slot 4  RVA 0x04E60650
    private virtual sealed System.Collections.Generic.IEnumerator<string> System.Collections.Generic.IEnumerable<System.String>.GetEnumerator();
    // 0x06000252  slot 5  RVA 0x04E606F8
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x17000077
    public T System.Collections.Generic.IEnumerator<System.String>.Current { get; set; }
    // 0x17000078
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace WebSocketSharp.Net.WebSockets
{
  // token 0x0200004B
  internal class TcpListenerWebSocketContext : WebSocketSharp.Net.WebSockets.WebSocketContext
  {
    // 0x0400019D
    WebSocketSharp.Logger _log;
    // 0x0400019E
    System.Collections.Specialized.NameValueCollection _queryString;
    // 0x0400019F
    WebSocketSharp.HttpRequest _request;
    // 0x040001A0
    System.Uri _requestUri;
    // 0x040001A1
    bool _secure;
    // 0x040001A2
    System.Net.EndPoint _serverEndPoint;
    // 0x040001A3
    System.IO.Stream _stream;
    // 0x040001A4
    System.Net.Sockets.TcpClient _tcpClient;
    // 0x040001A5
    System.Security.Principal.IPrincipal _user;
    // 0x040001A6
    System.Net.EndPoint _userEndPoint;
    // 0x040001A7
    WebSocketSharp.WebSocket _websocket;
    // 0x06000239  slot 65535  RVA 0x03B1D1CC
    internal void .ctor(System.Net.Sockets.TcpClient tcpClient, string protocol, bool secure, WebSocketSharp.Net.ServerSslConfiguration sslConfig, WebSocketSharp.Logger log);
    // 0x0600023A  slot 65535  RVA 0x03B1D4B8
    internal WebSocketSharp.Logger get_Log();
    // 0x0600023B  slot 65535  RVA 0x03B1D4C0
    internal System.IO.Stream get_Stream();
    // 0x0600023C  slot 4  RVA 0x03B1D4C8
    public virtual WebSocketSharp.Net.CookieCollection get_CookieCollection();
    // 0x0600023D  slot 5  RVA 0x03B1D4E0
    public virtual System.Collections.Specialized.NameValueCollection get_Headers();
    // 0x0600023E  slot 6  RVA 0x03B1D4FC
    public virtual bool get_IsSecureConnection();
    // 0x0600023F  slot 7  RVA 0x03B1D504
    public virtual bool get_IsWebSocketRequest();
    // 0x06000240  slot 8  RVA 0x03B1D51C
    public virtual string get_Origin();
    // 0x06000241  slot 9  RVA 0x03B1D57C
    public virtual System.Collections.Specialized.NameValueCollection get_QueryString();
    // 0x06000242  slot 10  RVA 0x03B1D648
    public virtual System.Uri get_RequestUri();
    // 0x06000243  slot 11  RVA 0x03B1D774
    public virtual System.Collections.Generic.IEnumerable<string> get_SecWebSocketProtocols();
    // 0x06000244  slot 12  RVA 0x03B1D7E0
    public virtual System.Net.IPEndPoint get_UserEndPoint();
    // 0x06000245  slot 13  RVA 0x03B1D85C
    public virtual WebSocketSharp.WebSocket get_WebSocket();
    // 0x06000246  slot 65535  RVA 0x03B1D864
    internal void Close();
    // 0x06000247  slot 65535  RVA 0x03B1D8A8
    internal void Close(WebSocketSharp.Net.HttpStatusCode code);
    // 0x06000248  slot 65535  RVA 0x03B1D900
    internal void SendAuthenticationChallenge(string challenge);
    // 0x06000249  slot 65535  RVA 0x03B1D944
    internal bool SetUser(WebSocketSharp.Net.AuthenticationSchemes scheme, string realm, System.Func<System.Security.Principal.IIdentity, WebSocketSharp.Net.NetworkCredential> credentialsFinder);
    // 0x0600024A  slot 3  RVA 0x03B1DB28
    public virtual string ToString();
    // 0x1700006B
    public T Log { get; set; }
    // 0x1700006C
    public T Stream { get; set; }
    // 0x1700006D
    public T CookieCollection { get; set; }
    // 0x1700006E
    public T Headers { get; set; }
    // 0x1700006F
    public T IsSecureConnection { get; set; }
    // 0x17000070
    public T IsWebSocketRequest { get; set; }
    // 0x17000071
    public T Origin { get; set; }
    // 0x17000072
    public T QueryString { get; set; }
    // 0x17000073
    public T RequestUri { get; set; }
    // 0x17000074
    public T SecWebSocketProtocols { get; set; }
    // 0x17000075
    public T UserEndPoint { get; set; }
    // 0x17000076
    public TProcessor WebSocket { get; set; }
  }
}

namespace WebSocketSharp.Net.WebSockets
{
  // token 0x0200004D
  public interface WebSocketContext
  {
    // 0x06000253  slot 65535  RVA 0x04E58704
    protected void .ctor();
    // 0x06000254  slot 4  no body
    public virtual WebSocketSharp.Net.CookieCollection get_CookieCollection();
    // 0x06000255  slot 5  no body
    public virtual System.Collections.Specialized.NameValueCollection get_Headers();
    // 0x06000256  slot 6  no body
    public virtual bool get_IsSecureConnection();
    // 0x06000257  slot 7  no body
    public virtual bool get_IsWebSocketRequest();
    // 0x06000258  slot 8  no body
    public virtual string get_Origin();
    // 0x06000259  slot 9  no body
    public virtual System.Collections.Specialized.NameValueCollection get_QueryString();
    // 0x0600025A  slot 10  no body
    public virtual System.Uri get_RequestUri();
    // 0x0600025B  slot 11  no body
    public virtual System.Collections.Generic.IEnumerable<string> get_SecWebSocketProtocols();
    // 0x0600025C  slot 12  no body
    public virtual System.Net.IPEndPoint get_UserEndPoint();
    // 0x0600025D  slot 13  no body
    public virtual WebSocketSharp.WebSocket get_WebSocket();
    // 0x17000079
    public T CookieCollection { get; set; }
    // 0x1700007A
    public T Headers { get; set; }
    // 0x1700007B
    public T IsSecureConnection { get; set; }
    // 0x1700007C
    public T IsWebSocketRequest { get; set; }
    // 0x1700007D
    public T Origin { get; set; }
    // 0x1700007E
    public T QueryString { get; set; }
    // 0x1700007F
    public T RequestUri { get; set; }
    // 0x17000080
    public T SecWebSocketProtocols { get; set; }
    // 0x17000081
    public T UserEndPoint { get; set; }
    // 0x17000082
    public T WebSocket { get; set; }
  }
}