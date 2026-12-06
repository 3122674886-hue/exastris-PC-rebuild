// UnityEngine.UnityWebRequestModule.dll (13 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace UnityEngineInternal
{
  // token 0x02000002
  internal sealed interface WebRequestUtils
  {
    // 0x04000001
    System.Text.RegularExpressions.Regex domainRegex;
    // 0x06000001  slot 65535  RVA 0x04F187B4
    internal static string RedirectTo(string baseUri, string redirectUri);
    // 0x06000002  slot 65535  RVA 0x04F17008
    internal static string MakeInitialUrl(string targetUrl, string localUrl);
    // 0x06000003  slot 65535  RVA 0x04F174C4
    internal static string MakeUriString(System.Uri targetUri, string targetUrl, bool prependProtocol);
    // 0x06000004  slot 65535  RVA 0x04F188B8
    private static string URLDecode(string encoded);
    // 0x06000005  slot 65535  RVA 0x04F18968
    private static void .cctor();
  }
}

namespace UnityEngine
{
  // token 0x02000003
  public class WWWForm
  {
    // 0x06000006  slot 65535  RVA 0x04F18160
    internal static System.Text.Encoding get_DefaultEncoding();
    // 0x17000001
    public T DefaultEncoding { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000004
  internal class WWWTranscoder
  {
    // 0x04000002
    byte[] ucHexChars;
    // 0x04000003
    byte[] lcHexChars;
    // 0x04000004
    byte urlEscapeChar;
    // 0x04000005
    byte[] urlSpace;
    // 0x04000006
    byte[] dataSpace;
    // 0x04000007
    byte[] urlForbidden;
    // 0x04000008
    byte qpEscapeChar;
    // 0x04000009
    byte[] qpSpace;
    // 0x0400000A
    byte[] qpForbidden;
    // 0x06000007  slot 65535  RVA 0x04F18168
    private static byte Hex2Byte(byte[] b, int offset);
    // 0x06000008  slot 65535  RVA 0x04F18098
    public static byte[] URLDecode(byte[] toEncode);
    // 0x06000009  slot 65535  RVA 0x04F18518
    private static bool ByteSubArrayEquals(byte[] array, int index, byte[] comperand);
    // 0x0600000A  slot 65535  RVA 0x04F18228
    public static byte[] Decode(byte[] input, byte escapeChar, byte[] space);
    // 0x0600000B  slot 65535  RVA 0x04F185A0
    private static void .cctor();
  }
}

namespace UnityEngine.Networking
{
  // token 0x02000005
  public class UnityWebRequestAsyncOperation : UnityEngine.AsyncOperation
  {
    // 0x0400000B
    UnityEngine.Networking.UnityWebRequest <webRequest>k__BackingField;
    // 0x0600000C  slot 65535  RVA 0x04F18108
    public UnityEngine.Networking.UnityWebRequest get_webRequest();
    // 0x0600000D  slot 65535  RVA 0x04F18110
    internal void set_webRequest(UnityEngine.Networking.UnityWebRequest value);
    // 0x0600000E  slot 65535  RVA 0x04F18118
    public void .ctor();
    // 0x17000002
    public T webRequest { get; set; }
  }
}

  // token 0x02000007
  internal sealed enum UnityWebRequestMethod
  {
    // 0x0400001A
    int value__;
    // 0x0400001B
    UnityWebRequestMethod Get;
    // 0x0400001C
    UnityWebRequestMethod Post;
    // 0x0400001D
    UnityWebRequestMethod Put;
    // 0x0400001E
    UnityWebRequestMethod Head;
    // 0x0400001F
    UnityWebRequestMethod Custom;
  }

  // token 0x02000008
  internal sealed enum UnityWebRequestError
  {
    // 0x04000020
    int value__;
    // 0x04000021
    UnityWebRequestError OK;
    // 0x04000022
    UnityWebRequestError Unknown;
    // 0x04000023
    UnityWebRequestError SDKError;
    // 0x04000024
    UnityWebRequestError UnsupportedProtocol;
    // 0x04000025
    UnityWebRequestError MalformattedUrl;
    // 0x04000026
    UnityWebRequestError CannotResolveProxy;
    // 0x04000027
    UnityWebRequestError CannotResolveHost;
    // 0x04000028
    UnityWebRequestError CannotConnectToHost;
    // 0x04000029
    UnityWebRequestError AccessDenied;
    // 0x0400002A
    UnityWebRequestError GenericHttpError;
    // 0x0400002B
    UnityWebRequestError WriteError;
    // 0x0400002C
    UnityWebRequestError ReadError;
    // 0x0400002D
    UnityWebRequestError OutOfMemory;
    // 0x0400002E
    UnityWebRequestError Timeout;
    // 0x0400002F
    UnityWebRequestError HTTPPostError;
    // 0x04000030
    UnityWebRequestError SSLCannotConnect;
    // 0x04000031
    UnityWebRequestError Aborted;
    // 0x04000032
    UnityWebRequestError TooManyRedirects;
    // 0x04000033
    UnityWebRequestError ReceivedNoData;
    // 0x04000034
    UnityWebRequestError SSLNotSupported;
    // 0x04000035
    UnityWebRequestError FailedToSendData;
    // 0x04000036
    UnityWebRequestError FailedToReceiveData;
    // 0x04000037
    UnityWebRequestError SSLCertificateError;
    // 0x04000038
    UnityWebRequestError SSLCipherNotAvailable;
    // 0x04000039
    UnityWebRequestError SSLCACertError;
    // 0x0400003A
    UnityWebRequestError UnrecognizedContentEncoding;
    // 0x0400003B
    UnityWebRequestError LoginFailed;
    // 0x0400003C
    UnityWebRequestError SSLShutdownFailed;
    // 0x0400003D
    UnityWebRequestError NoInternetConnection;
  }

  // token 0x02000009
  public sealed enum Result
  {
    // 0x0400003E
    int value__;
    // 0x0400003F
    Result InProgress;
    // 0x04000040
    Result Success;
    // 0x04000041
    Result ConnectionError;
    // 0x04000042
    Result ProtocolError;
    // 0x04000043
    Result DataProcessingError;
  }

namespace UnityEngine.Networking
{
  // token 0x02000006
  public class UnityWebRequest
  {
    // 0x0400000C
    System.IntPtr m_Ptr;
    // 0x0400000D
    UnityEngine.Networking.DownloadHandler m_DownloadHandler;
    // 0x0400000E
    UnityEngine.Networking.UploadHandler m_UploadHandler;
    // 0x0400000F
    UnityEngine.Networking.CertificateHandler m_CertificateHandler;
    // 0x04000010
    System.Uri m_Uri;
    // 0x04000011
    string kHttpVerbGET;
    // 0x04000012
    string kHttpVerbHEAD;
    // 0x04000013
    string kHttpVerbPOST;
    // 0x04000014
    string kHttpVerbPUT;
    // 0x04000015
    string kHttpVerbCREATE;
    // 0x04000016
    string kHttpVerbDELETE;
    // 0x04000017
    bool <disposeCertificateHandlerOnDispose>k__BackingField;
    // 0x04000018
    bool <disposeDownloadHandlerOnDispose>k__BackingField;
    // 0x04000019
    bool <disposeUploadHandlerOnDispose>k__BackingField;
    // 0x0600000F  slot 65535  RVA 0x04F15FC0
    private static string GetWebErrorString(UnityWebRequestError err);
    // 0x06000010  slot 65535  RVA 0x04F16000
    internal static string GetHTTPStatusString(long responseCode);
    // 0x06000011  slot 65535  RVA 0x04F16040
    public bool get_disposeCertificateHandlerOnDispose();
    // 0x06000012  slot 65535  RVA 0x04F16048
    public void set_disposeCertificateHandlerOnDispose(bool value);
    // 0x06000013  slot 65535  RVA 0x04F16054
    public bool get_disposeDownloadHandlerOnDispose();
    // 0x06000014  slot 65535  RVA 0x04F1605C
    public void set_disposeDownloadHandlerOnDispose(bool value);
    // 0x06000015  slot 65535  RVA 0x04F16068
    public bool get_disposeUploadHandlerOnDispose();
    // 0x06000016  slot 65535  RVA 0x04F16070
    public void set_disposeUploadHandlerOnDispose(bool value);
    // 0x06000017  slot 65535  RVA 0x04F1607C
    internal static System.IntPtr Create();
    // 0x06000018  slot 65535  RVA 0x04F160B0
    private void Release();
    // 0x06000019  slot 65535  RVA 0x04F160F0
    internal void InternalDestroy();
    // 0x0600001A  slot 65535  RVA 0x04F161D4
    private void InternalSetDefaults();
    // 0x0600001B  slot 65535  RVA 0x04F161E8
    public void .ctor(System.Uri uri);
    // 0x0600001C  slot 65535  RVA 0x04F16354
    public void .ctor(string url, string method, UnityEngine.Networking.DownloadHandler downloadHandler, UnityEngine.Networking.UploadHandler uploadHandler);
    // 0x0600001D  slot 1  RVA 0x04F16844
    protected virtual void Finalize();
    // 0x0600001E  slot 4  RVA 0x04F16914
    public virtual sealed void Dispose();
    // 0x0600001F  slot 65535  RVA 0x04F168B4
    private void DisposeHandlers();
    // 0x06000020  slot 65535  RVA 0x04F16A1C
    internal UnityEngine.Networking.UnityWebRequestAsyncOperation BeginWebRequest();
    // 0x06000021  slot 65535  RVA 0x04F16A5C
    public UnityEngine.Networking.UnityWebRequestAsyncOperation SendWebRequest();
    // 0x06000022  slot 65535  RVA 0x04F16194
    public void Abort();
    // 0x06000023  slot 65535  RVA 0x04F16AA8
    private UnityWebRequestError SetMethod(UnityWebRequestMethod methodType);
    // 0x06000024  slot 65535  RVA 0x04F16AF8
    internal void InternalSetMethod(UnityWebRequestMethod methodType);
    // 0x06000025  slot 65535  RVA 0x04F16C44
    private UnityWebRequestError SetCustomMethod(string customMethodName);
    // 0x06000026  slot 65535  RVA 0x04F16C94
    internal void InternalSetCustomMethod(string customMethodName);
    // 0x06000027  slot 65535  RVA 0x04F16490
    public void set_method(string value);
    // 0x06000028  slot 65535  RVA 0x04F16DA0
    private UnityWebRequestError GetError();
    // 0x06000029  slot 65535  RVA 0x04F16DE0
    public string get_error();
    // 0x0600002A  slot 65535  RVA 0x04F163FC
    public void set_url(string value);
    // 0x0600002B  slot 65535  RVA 0x04F16258
    public void set_uri(System.Uri value);
    // 0x0600002C  slot 65535  RVA 0x04F1795C
    private UnityWebRequestError SetUrl(string url);
    // 0x0600002D  slot 65535  RVA 0x04F173B8
    private void InternalSetUrl(string url);
    // 0x0600002E  slot 65535  RVA 0x04F16FC8
    public long get_responseCode();
    // 0x0600002F  slot 65535  RVA 0x04F16C04
    public bool get_isModifiable();
    // 0x06000030  slot 65535  RVA 0x04F179AC
    public bool get_isDone();
    // 0x06000031  slot 65535  RVA 0x04F16F88
    public Result get_result();
    // 0x06000032  slot 65535  RVA 0x04F179F8
    public string GetResponseHeader(string name);
    // 0x06000033  slot 65535  RVA 0x04F17A48
    internal string[] GetResponseHeaderKeys();
    // 0x06000034  slot 65535  RVA 0x04F17A88
    public System.Collections.Generic.Dictionary<string, string> GetResponseHeaders();
    // 0x06000035  slot 65535  RVA 0x04F17C7C
    private UnityWebRequestError SetUploadHandler(UnityEngine.Networking.UploadHandler uh);
    // 0x06000036  slot 65535  RVA 0x04F16990
    public UnityEngine.Networking.UploadHandler get_uploadHandler();
    // 0x06000037  slot 65535  RVA 0x04F16734
    public void set_uploadHandler(UnityEngine.Networking.UploadHandler value);
    // 0x06000038  slot 65535  RVA 0x04F17CCC
    private UnityWebRequestError SetDownloadHandler(UnityEngine.Networking.DownloadHandler dh);
    // 0x06000039  slot 65535  RVA 0x04F16988
    public UnityEngine.Networking.DownloadHandler get_downloadHandler();
    // 0x0600003A  slot 65535  RVA 0x04F16624
    public void set_downloadHandler(UnityEngine.Networking.DownloadHandler value);
    // 0x0600003B  slot 65535  RVA 0x04F16A14
    public UnityEngine.Networking.CertificateHandler get_certificateHandler();
    // 0x0600003C  slot 65535  RVA 0x04F17D1C
    private UnityWebRequestError SetTimeoutMsec(int timeout);
    // 0x0600003D  slot 65535  RVA 0x04F17D6C
    public void set_timeout(int value);
    // 0x0600003E  slot 65535  RVA 0x04F17ED0
    public static UnityEngine.Networking.UnityWebRequest Get(string uri);
    // 0x0600003F  slot 65535  RVA 0x04F17F78
    public static string UnEscapeURL(string s);
    // 0x06000040  slot 65535  RVA 0x04F17FA4
    public static string UnEscapeURL(string s, System.Text.Encoding e);
    // 0x17000003
    public T disposeCertificateHandlerOnDispose { get; set; }
    // 0x17000004
    public T disposeDownloadHandlerOnDispose { get; set; }
    // 0x17000005
    public T disposeUploadHandlerOnDispose { get; set; }
    // 0x17000006
    public void method { get; set; }
    // 0x17000007
    public T error { get; set; }
    // 0x17000008
    public void url { get; set; }
    // 0x17000009
    public void uri { get; set; }
    // 0x1700000A
    public FieldType responseCode { get; set; }
    // 0x1700000B
    public T isModifiable { get; set; }
    // 0x1700000C
    public U isDone { get; set; }
    // 0x1700000D
    public T result { get; set; }
    // 0x1700000E
    public T uploadHandler { get; set; }
    // 0x1700000F
    public T downloadHandler { get; set; }
    // 0x17000010
    public T certificateHandler { get; set; }
    // 0x17000011
    public void timeout { get; set; }
  }
}

namespace UnityEngine.Networking
{
  // token 0x0200000A
  public class CertificateHandler
  {
    // 0x04000044
    System.IntPtr m_Ptr;
    // 0x06000041  slot 65535  RVA 0x04F1586C
    private void Release();
    // 0x06000042  slot 4  RVA 0x04F158AC
    protected virtual bool ValidateCertificate(byte[] certificateData);
    // 0x06000043  slot 65535  RVA 0x04F158B4
    internal bool ValidateCertificateNative(byte[] certificateData);
    // 0x06000044  slot 5  RVA 0x04F158C0
    public virtual sealed void Dispose();
  }
}

namespace UnityEngine.Networking
{
  // token 0x0200000B
  public class DownloadHandler
  {
    // 0x04000045
    System.IntPtr m_Ptr;
    // 0x06000045  slot 65535  RVA 0x04F1593C
    private void Release();
    // 0x06000046  slot 65535  RVA 0x04F1597C
    internal void .ctor();
    // 0x06000047  slot 1  RVA 0x04F15984
    protected virtual void Finalize();
    // 0x06000048  slot 4  RVA 0x04F159EC
    public virtual sealed void Dispose();
    // 0x06000049  slot 65535  RVA 0x04F15A68
    public byte[] get_data();
    // 0x0600004A  slot 65535  RVA 0x04F15A74
    public string get_text();
    // 0x0600004B  slot 5  RVA 0x04F15A80
    protected virtual byte[] GetData();
    // 0x0600004C  slot 6  RVA 0x04F15A88
    protected virtual string GetText();
    // 0x0600004D  slot 65535  RVA 0x04F15B24
    private System.Text.Encoding GetTextEncoder();
    // 0x0600004E  slot 65535  RVA 0x04F15DD8
    private string GetContentType();
    // 0x0600004F  slot 7  RVA 0x04F15E18
    protected virtual void ReceiveContentLengthHeader(ulong contentLength);
    // 0x06000050  slot 8  RVA 0x04F15E24
    protected virtual void ReceiveContentLength(int contentLength);
    // 0x06000051  slot 65535  RVA 0x04F15E28
    internal static byte[] InternalGetByteArray(UnityEngine.Networking.DownloadHandler dh);
    // 0x17000012
    public T data { get; set; }
    // 0x17000013
    public T text { get; set; }
  }
}

namespace UnityEngine.Networking
{
  // token 0x0200000C
  public sealed class DownloadHandlerBuffer : UnityEngine.Networking.DownloadHandler
  {
    // 0x06000052  slot 65535  RVA 0x04F15E68
    private static System.IntPtr Create(UnityEngine.Networking.DownloadHandlerBuffer obj);
    // 0x06000053  slot 65535  RVA 0x04F15EA8
    private void InternalCreateBuffer();
    // 0x06000054  slot 65535  RVA 0x04F15EF0
    public void .ctor();
    // 0x06000055  slot 5  RVA 0x04F15F40
    protected virtual byte[] GetData();
    // 0x06000056  slot 65535  RVA 0x04F15F80
    private byte[] InternalGetData();
  }
}

namespace UnityEngine.Networking
{
  // token 0x0200000D
  public class UploadHandler
  {
    // 0x04000046
    System.IntPtr m_Ptr;
    // 0x06000057  slot 65535  RVA 0x04F18120
    private void Release();
    // 0x06000058  slot 4  RVA 0x04F16998
    public virtual sealed void Dispose();
  }
}