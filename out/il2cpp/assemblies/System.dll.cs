// System.dll (829 types)


  // token 0x02000001
  internal class <Module>
  {
  }

  // token 0x02000002
  internal sealed interface SR
  {
    // 0x06000001  slot 65535  RVA 0x02FC582C
    internal static string GetString(string name, object[] args);
    // 0x06000002  slot 65535  RVA 0x02FC58A8
    internal static string GetString(System.Globalization.CultureInfo culture, string name, object[] args);
    // 0x06000003  slot 65535  RVA 0x02FC58B0
    internal static string GetString(string name);
    // 0x06000004  slot 65535  RVA 0x02FC58B4
    internal static string Format(string resourceFormat, object[] args);
    // 0x06000005  slot 65535  RVA 0x02FC5948
    internal static string Format(string resourceFormat, object p1);
    // 0x06000006  slot 65535  RVA 0x02FC59C4
    internal static string Format(string resourceFormat, object p1, object p2);
  }

namespace Mono.Util
{
  // token 0x02000003
  internal sealed class MonoPInvokeCallbackAttribute : System.Attribute
  {
    // 0x06000007  slot 65535  RVA 0x030340D0
    public void .ctor(System.Type t);
  }
}

namespace Mono.Unity
{
  // token 0x02000004
  internal sealed interface CertHelper
  {
    // 0x06000008  slot 65535  RVA 0x03907950
    public static void AddCertificatesToNativeChain(unitytls_x509list* nativeCertificateChain, System.Security.Cryptography.X509Certificates.X509CertificateCollection certificates, unitytls_errorstate* errorState);
    // 0x06000009  slot 65535  RVA 0x03907AE0
    public static void AddCertificateToNativeChain(unitytls_x509list* nativeCertificateChain, System.Security.Cryptography.X509Certificates.X509Certificate certificate, unitytls_errorstate* errorState);
  }
}

namespace Mono.Unity
{
  // token 0x02000005
  internal sealed interface Debug
  {
    // 0x0600000A  slot 65535  RVA 0x032A5D54
    public static void CheckAndThrow(unitytls_errorstate errorState, string context, Mono.Security.Interface.AlertDescription defaultAlert);
    // 0x0600000B  slot 65535  RVA 0x032A5DF0
    public static void CheckAndThrow(unitytls_errorstate errorState, unitytls_x509verify_result verifyResult, string context, Mono.Security.Interface.AlertDescription defaultAlert);
  }
}

  // token 0x02000007
  public sealed enum unitytls_error_code
  {
    // 0x04000002
    uint value__;
    // 0x04000003
    unitytls_error_code UNITYTLS_SUCCESS;
    // 0x04000004
    unitytls_error_code UNITYTLS_INVALID_ARGUMENT;
    // 0x04000005
    unitytls_error_code UNITYTLS_INVALID_FORMAT;
    // 0x04000006
    unitytls_error_code UNITYTLS_INVALID_PASSWORD;
    // 0x04000007
    unitytls_error_code UNITYTLS_INVALID_STATE;
    // 0x04000008
    unitytls_error_code UNITYTLS_BUFFER_OVERFLOW;
    // 0x04000009
    unitytls_error_code UNITYTLS_OUT_OF_MEMORY;
    // 0x0400000A
    unitytls_error_code UNITYTLS_INTERNAL_ERROR;
    // 0x0400000B
    unitytls_error_code UNITYTLS_NOT_SUPPORTED;
    // 0x0400000C
    unitytls_error_code UNITYTLS_ENTROPY_SOURCE_FAILED;
    // 0x0400000D
    unitytls_error_code UNITYTLS_STREAM_CLOSED;
    // 0x0400000E
    unitytls_error_code UNITYTLS_USER_CUSTOM_ERROR_START;
    // 0x0400000F
    unitytls_error_code UNITYTLS_USER_WOULD_BLOCK;
    // 0x04000010
    unitytls_error_code UNITYTLS_USER_READ_FAILED;
    // 0x04000011
    unitytls_error_code UNITYTLS_USER_WRITE_FAILED;
    // 0x04000012
    unitytls_error_code UNITYTLS_USER_UNKNOWN_ERROR;
    // 0x04000013
    unitytls_error_code UNITYTLS_USER_CUSTOM_ERROR_END;
  }

  // token 0x02000008
  public sealed struct unitytls_errorstate
  {
    // 0x04000014
    uint magic;
    // 0x04000015
    unitytls_error_code code;
    // 0x04000016
    ulong reserved;
  }

  // token 0x02000009
  public sealed struct unitytls_key
  {
  }

  // token 0x0200000A
  public sealed struct unitytls_key_ref
  {
    // 0x04000017
    ulong handle;
  }

  // token 0x0200000B
  public sealed struct unitytls_x509_ref
  {
    // 0x04000018
    ulong handle;
  }

  // token 0x0200000C
  public sealed struct unitytls_x509list
  {
  }

  // token 0x0200000D
  public sealed struct unitytls_x509list_ref
  {
    // 0x04000019
    ulong handle;
  }

  // token 0x0200000E
  public sealed enum unitytls_x509verify_result
  {
    // 0x0400001A
    uint value__;
    // 0x0400001B
    unitytls_x509verify_result UNITYTLS_X509VERIFY_SUCCESS;
    // 0x0400001C
    unitytls_x509verify_result UNITYTLS_X509VERIFY_NOT_DONE;
    // 0x0400001D
    unitytls_x509verify_result UNITYTLS_X509VERIFY_FATAL_ERROR;
    // 0x0400001E
    unitytls_x509verify_result UNITYTLS_X509VERIFY_FLAG_EXPIRED;
    // 0x0400001F
    unitytls_x509verify_result UNITYTLS_X509VERIFY_FLAG_REVOKED;
    // 0x04000020
    unitytls_x509verify_result UNITYTLS_X509VERIFY_FLAG_CN_MISMATCH;
    // 0x04000021
    unitytls_x509verify_result UNITYTLS_X509VERIFY_FLAG_NOT_TRUSTED;
    // 0x04000022
    unitytls_x509verify_result UNITYTLS_X509VERIFY_FLAG_USER_ERROR1;
    // 0x04000023
    unitytls_x509verify_result UNITYTLS_X509VERIFY_FLAG_USER_ERROR2;
    // 0x04000024
    unitytls_x509verify_result UNITYTLS_X509VERIFY_FLAG_USER_ERROR3;
    // 0x04000025
    unitytls_x509verify_result UNITYTLS_X509VERIFY_FLAG_USER_ERROR4;
    // 0x04000026
    unitytls_x509verify_result UNITYTLS_X509VERIFY_FLAG_USER_ERROR5;
    // 0x04000027
    unitytls_x509verify_result UNITYTLS_X509VERIFY_FLAG_USER_ERROR6;
    // 0x04000028
    unitytls_x509verify_result UNITYTLS_X509VERIFY_FLAG_USER_ERROR7;
    // 0x04000029
    unitytls_x509verify_result UNITYTLS_X509VERIFY_FLAG_USER_ERROR8;
    // 0x0400002A
    unitytls_x509verify_result UNITYTLS_X509VERIFY_FLAG_UNKNOWN_ERROR;
  }

  // token 0x0200000F
  public sealed class unitytls_x509verify_callback : System.MulticastDelegate
  {
    // 0x0600000F  slot 65535  RVA 0x02827624
    public void .ctor(object object, System.IntPtr method);
    // 0x06000010  slot 13  RVA 0x02827684
    public virtual unitytls_x509verify_result Invoke(void* userData, unitytls_x509_ref cert, unitytls_x509verify_result result, unitytls_errorstate* errorState);
    // 0x06000011  slot 14  RVA 0x02827904
    public virtual System.IAsyncResult BeginInvoke(void* userData, unitytls_x509_ref cert, unitytls_x509verify_result result, unitytls_errorstate* errorState, System.AsyncCallback callback, object object);
    // 0x06000012  slot 15  RVA 0x028279CC
    public virtual unitytls_x509verify_result EndInvoke(System.IAsyncResult result);
  }

  // token 0x02000010
  public sealed struct unitytls_tlsctx
  {
  }

  // token 0x02000011
  public sealed struct unitytls_x509name
  {
  }

  // token 0x02000012
  public sealed enum unitytls_ciphersuite
  {
    // 0x0400002B
    uint value__;
    // 0x0400002C
    unitytls_ciphersuite UNITYTLS_CIPHERSUITE_INVALID;
  }

  // token 0x02000013
  public sealed enum unitytls_protocol
  {
    // 0x0400002D
    uint value__;
    // 0x0400002E
    unitytls_protocol UNITYTLS_PROTOCOL_TLS_1_0;
    // 0x0400002F
    unitytls_protocol UNITYTLS_PROTOCOL_TLS_1_1;
    // 0x04000030
    unitytls_protocol UNITYTLS_PROTOCOL_TLS_1_2;
    // 0x04000031
    unitytls_protocol UNITYTLS_PROTOCOL_INVALID;
  }

  // token 0x02000014
  public sealed struct unitytls_tlsctx_protocolrange
  {
    // 0x04000032
    unitytls_protocol min;
    // 0x04000033
    unitytls_protocol max;
  }

  // token 0x02000015
  public sealed class unitytls_tlsctx_write_callback : System.MulticastDelegate
  {
    // 0x06000013  slot 65535  RVA 0x02826EE0
    public void .ctor(object object, System.IntPtr method);
    // 0x06000014  slot 13  RVA 0x02826F40
    public virtual System.IntPtr Invoke(void* userData, byte* data, System.IntPtr bufferLen, unitytls_errorstate* errorState);
    // 0x06000015  slot 14  RVA 0x028271C0
    public virtual System.IAsyncResult BeginInvoke(void* userData, byte* data, System.IntPtr bufferLen, unitytls_errorstate* errorState, System.AsyncCallback callback, object object);
    // 0x06000016  slot 15  RVA 0x02827264
    public virtual System.IntPtr EndInvoke(System.IAsyncResult result);
  }

  // token 0x02000016
  public sealed class unitytls_tlsctx_read_callback : System.MulticastDelegate
  {
    // 0x06000017  slot 65535  RVA 0x028267A4
    public void .ctor(object object, System.IntPtr method);
    // 0x06000018  slot 13  RVA 0x02826804
    public virtual System.IntPtr Invoke(void* userData, byte* buffer, System.IntPtr bufferLen, unitytls_errorstate* errorState);
    // 0x06000019  slot 14  RVA 0x02826A84
    public virtual System.IAsyncResult BeginInvoke(void* userData, byte* buffer, System.IntPtr bufferLen, unitytls_errorstate* errorState, System.AsyncCallback callback, object object);
    // 0x0600001A  slot 15  RVA 0x02826B28
    public virtual System.IntPtr EndInvoke(System.IAsyncResult result);
  }

  // token 0x02000017
  public sealed class unitytls_tlsctx_trace_callback : System.MulticastDelegate
  {
    // 0x0600001B  slot 65535  RVA 0x02826B54
    public void .ctor(object object, System.IntPtr method);
    // 0x0600001C  slot 13  RVA 0x02826BB4
    public virtual void Invoke(void* userData, unitytls_tlsctx* ctx, byte* traceMessage, System.IntPtr traceMessageLen);
    // 0x0600001D  slot 14  RVA 0x02826E2C
    public virtual System.IAsyncResult BeginInvoke(void* userData, unitytls_tlsctx* ctx, byte* traceMessage, System.IntPtr traceMessageLen, System.AsyncCallback callback, object object);
    // 0x0600001E  slot 15  RVA 0x02826ED4
    public virtual void EndInvoke(System.IAsyncResult result);
  }

  // token 0x02000018
  public sealed class unitytls_tlsctx_certificate_callback : System.MulticastDelegate
  {
    // 0x0600001F  slot 65535  RVA 0x028263B8
    public void .ctor(object object, System.IntPtr method);
    // 0x06000020  slot 13  RVA 0x02826418
    public virtual void Invoke(void* userData, unitytls_tlsctx* ctx, byte* cn, System.IntPtr cnLen, unitytls_x509name* caList, System.IntPtr caListLen, unitytls_x509list_ref* chain, unitytls_key_ref* key, unitytls_errorstate* errorState);
    // 0x06000021  slot 14  RVA 0x028266BC
    public virtual System.IAsyncResult BeginInvoke(void* userData, unitytls_tlsctx* ctx, byte* cn, System.IntPtr cnLen, unitytls_x509name* caList, System.IntPtr caListLen, unitytls_x509list_ref* chain, unitytls_key_ref* key, unitytls_errorstate* errorState, System.AsyncCallback callback, object object);
    // 0x06000022  slot 15  RVA 0x02826798
    public virtual void EndInvoke(System.IAsyncResult result);
  }

  // token 0x02000019
  public sealed class unitytls_tlsctx_x509verify_callback : System.MulticastDelegate
  {
    // 0x06000023  slot 65535  RVA 0x02827290
    public void .ctor(object object, System.IntPtr method);
    // 0x06000024  slot 13  RVA 0x028272F0
    public virtual unitytls_x509verify_result Invoke(void* userData, unitytls_x509list_ref chain, unitytls_errorstate* errorState);
    // 0x06000025  slot 14  RVA 0x0282755C
    public virtual System.IAsyncResult BeginInvoke(void* userData, unitytls_x509list_ref chain, unitytls_errorstate* errorState, System.AsyncCallback callback, object object);
    // 0x06000026  slot 15  RVA 0x028275F8
    public virtual unitytls_x509verify_result EndInvoke(System.IAsyncResult result);
  }

  // token 0x0200001A
  public sealed struct unitytls_tlsctx_callbacks
  {
    // 0x04000034
    unitytls_tlsctx_read_callback read;
    // 0x04000035
    unitytls_tlsctx_write_callback write;
    // 0x04000036
    void* data;
  }

  // token 0x0200001C
  public sealed class unitytls_errorstate_create_t : System.MulticastDelegate
  {
    // 0x06000028  slot 65535  RVA 0x028377D0
    public void .ctor(object object, System.IntPtr method);
    // 0x06000029  slot 13  RVA 0x02837830
    public virtual unitytls_errorstate Invoke();
    // 0x0600002A  slot 14  RVA 0x02837A48
    public virtual System.IAsyncResult BeginInvoke(System.AsyncCallback callback, object object);
    // 0x0600002B  slot 15  RVA 0x02837A74
    public virtual unitytls_errorstate EndInvoke(System.IAsyncResult result);
  }

  // token 0x0200001D
  public sealed class unitytls_errorstate_raise_error_t : System.MulticastDelegate
  {
    // 0x0600002C  slot 65535  RVA 0x02837AA4
    public void .ctor(object object, System.IntPtr method);
    // 0x0600002D  slot 13  RVA 0x02837B04
    public virtual void Invoke(unitytls_errorstate* errorState, unitytls_error_code errorCode);
    // 0x0600002E  slot 14  RVA 0x02837D4C
    public virtual System.IAsyncResult BeginInvoke(unitytls_errorstate* errorState, unitytls_error_code errorCode, System.AsyncCallback callback, object object);
    // 0x0600002F  slot 15  RVA 0x02837DE4
    public virtual void EndInvoke(System.IAsyncResult result);
  }

  // token 0x0200001E
  public sealed class unitytls_key_get_ref_t : System.MulticastDelegate
  {
    // 0x06000030  slot 65535  RVA 0x028380B0
    public void .ctor(object object, System.IntPtr method);
    // 0x06000031  slot 13  RVA 0x02838110
    public virtual unitytls_key_ref Invoke(unitytls_key* key, unitytls_errorstate* errorState);
    // 0x06000032  slot 14  RVA 0x02838360
    public virtual System.IAsyncResult BeginInvoke(unitytls_key* key, unitytls_errorstate* errorState, System.AsyncCallback callback, object object);
    // 0x06000033  slot 15  RVA 0x02838390
    public virtual unitytls_key_ref EndInvoke(System.IAsyncResult result);
  }

  // token 0x0200001F
  public sealed class unitytls_key_parse_der_t : System.MulticastDelegate
  {
    // 0x06000034  slot 65535  RVA 0x028383BC
    public void .ctor(object object, System.IntPtr method);
    // 0x06000035  slot 13  RVA 0x0283841C
    public virtual unitytls_key* Invoke(byte* buffer, System.IntPtr bufferLen, byte* password, System.IntPtr passwordLen, unitytls_errorstate* errorState);
    // 0x06000036  slot 14  RVA 0x028386B0
    public virtual System.IAsyncResult BeginInvoke(byte* buffer, System.IntPtr bufferLen, byte* password, System.IntPtr passwordLen, unitytls_errorstate* errorState, System.AsyncCallback callback, object object);
    // 0x06000037  slot 15  RVA 0x0283876C
    public virtual unitytls_key* EndInvoke(System.IAsyncResult result);
  }

  // token 0x02000020
  public sealed class unitytls_key_parse_pem_t : System.MulticastDelegate
  {
    // 0x06000038  slot 65535  RVA 0x02838778
    public void .ctor(object object, System.IntPtr method);
    // 0x06000039  slot 13  RVA 0x028387D8
    public virtual unitytls_key* Invoke(byte* buffer, System.IntPtr bufferLen, byte* password, System.IntPtr passwordLen, unitytls_errorstate* errorState);
    // 0x0600003A  slot 14  RVA 0x02838A6C
    public virtual System.IAsyncResult BeginInvoke(byte* buffer, System.IntPtr bufferLen, byte* password, System.IntPtr passwordLen, unitytls_errorstate* errorState, System.AsyncCallback callback, object object);
    // 0x0600003B  slot 15  RVA 0x02838B28
    public virtual unitytls_key* EndInvoke(System.IAsyncResult result);
  }

  // token 0x02000021
  public sealed class unitytls_key_free_t : System.MulticastDelegate
  {
    // 0x0600003C  slot 65535  RVA 0x02837DF0
    public void .ctor(object object, System.IntPtr method);
    // 0x0600003D  slot 13  RVA 0x02837E50
    public virtual void Invoke(unitytls_key* key);
    // 0x0600003E  slot 14  RVA 0x02838080
    public virtual System.IAsyncResult BeginInvoke(unitytls_key* key, System.AsyncCallback callback, object object);
    // 0x0600003F  slot 15  RVA 0x028380A4
    public virtual void EndInvoke(System.IAsyncResult result);
  }

  // token 0x02000022
  public sealed class unitytls_x509_export_der_t : System.MulticastDelegate
  {
    // 0x06000040  slot 65535  RVA 0x0283BEF8
    public void .ctor(object object, System.IntPtr method);
    // 0x06000041  slot 13  RVA 0x0283BF58
    public virtual System.IntPtr Invoke(unitytls_x509_ref cert, byte* buffer, System.IntPtr bufferLen, unitytls_errorstate* errorState);
    // 0x06000042  slot 14  RVA 0x0283C1F8
    public virtual System.IAsyncResult BeginInvoke(unitytls_x509_ref cert, byte* buffer, System.IntPtr bufferLen, unitytls_errorstate* errorState, System.AsyncCallback callback, object object);
    // 0x06000043  slot 15  RVA 0x0283C2B8
    public virtual System.IntPtr EndInvoke(System.IAsyncResult result);
  }

  // token 0x02000023
  public sealed class unitytls_x509list_get_ref_t : System.MulticastDelegate
  {
    // 0x06000044  slot 65535  RVA 0x0283CF60
    public void .ctor(object object, System.IntPtr method);
    // 0x06000045  slot 13  RVA 0x0283CFC0
    public virtual unitytls_x509list_ref Invoke(unitytls_x509list* list, unitytls_errorstate* errorState);
    // 0x06000046  slot 14  RVA 0x0283D210
    public virtual System.IAsyncResult BeginInvoke(unitytls_x509list* list, unitytls_errorstate* errorState, System.AsyncCallback callback, object object);
    // 0x06000047  slot 15  RVA 0x0283D240
    public virtual unitytls_x509list_ref EndInvoke(System.IAsyncResult result);
  }

  // token 0x02000024
  public sealed class unitytls_x509list_get_x509_t : System.MulticastDelegate
  {
    // 0x06000048  slot 65535  RVA 0x0283D26C
    public void .ctor(object object, System.IntPtr method);
    // 0x06000049  slot 13  RVA 0x0283D2CC
    public virtual unitytls_x509_ref Invoke(unitytls_x509list_ref list, System.IntPtr index, unitytls_errorstate* errorState);
    // 0x0600004A  slot 14  RVA 0x0283D554
    public virtual System.IAsyncResult BeginInvoke(unitytls_x509list_ref list, System.IntPtr index, unitytls_errorstate* errorState, System.AsyncCallback callback, object object);
    // 0x0600004B  slot 15  RVA 0x0283D610
    public virtual unitytls_x509_ref EndInvoke(System.IAsyncResult result);
  }

  // token 0x02000025
  public sealed class unitytls_x509list_create_t : System.MulticastDelegate
  {
    // 0x0600004C  slot 65535  RVA 0x0283C9D8
    public void .ctor(object object, System.IntPtr method);
    // 0x0600004D  slot 13  RVA 0x0283CA38
    public virtual unitytls_x509list* Invoke(unitytls_errorstate* errorState);
    // 0x0600004E  slot 14  RVA 0x0283CC70
    public virtual System.IAsyncResult BeginInvoke(unitytls_errorstate* errorState, System.AsyncCallback callback, object object);
    // 0x0600004F  slot 15  RVA 0x0283CC94
    public virtual unitytls_x509list* EndInvoke(System.IAsyncResult result);
  }

  // token 0x02000026
  public sealed class unitytls_x509list_append_t : System.MulticastDelegate
  {
    // 0x06000050  slot 65535  RVA 0x0283C66C
    public void .ctor(object object, System.IntPtr method);
    // 0x06000051  slot 13  RVA 0x0283C6CC
    public virtual void Invoke(unitytls_x509list* list, unitytls_x509_ref cert, unitytls_errorstate* errorState);
    // 0x06000052  slot 14  RVA 0x0283C930
    public virtual System.IAsyncResult BeginInvoke(unitytls_x509list* list, unitytls_x509_ref cert, unitytls_errorstate* errorState, System.AsyncCallback callback, object object);
    // 0x06000053  slot 15  RVA 0x0283C9CC
    public virtual void EndInvoke(System.IAsyncResult result);
  }

  // token 0x02000027
  public sealed class unitytls_x509list_append_der_t : System.MulticastDelegate
  {
    // 0x06000054  slot 65535  RVA 0x0283C2E4
    public void .ctor(object object, System.IntPtr method);
    // 0x06000055  slot 13  RVA 0x0283C344
    public virtual void Invoke(unitytls_x509list* list, byte* buffer, System.IntPtr bufferLen, unitytls_errorstate* errorState);
    // 0x06000056  slot 14  RVA 0x0283C5BC
    public virtual System.IAsyncResult BeginInvoke(unitytls_x509list* list, byte* buffer, System.IntPtr bufferLen, unitytls_errorstate* errorState, System.AsyncCallback callback, object object);
    // 0x06000057  slot 15  RVA 0x0283C660
    public virtual void EndInvoke(System.IAsyncResult result);
  }

  // token 0x02000028
  public sealed class unitytls_x509list_free_t : System.MulticastDelegate
  {
    // 0x06000058  slot 65535  RVA 0x0283CCA0
    public void .ctor(object object, System.IntPtr method);
    // 0x06000059  slot 13  RVA 0x0283CD00
    public virtual void Invoke(unitytls_x509list* list);
    // 0x0600005A  slot 14  RVA 0x0283CF30
    public virtual System.IAsyncResult BeginInvoke(unitytls_x509list* list, System.AsyncCallback callback, object object);
    // 0x0600005B  slot 15  RVA 0x0283CF54
    public virtual void EndInvoke(System.IAsyncResult result);
  }

  // token 0x02000029
  public sealed class unitytls_x509verify_default_ca_t : System.MulticastDelegate
  {
    // 0x0600005C  slot 65535  RVA 0x0283D63C
    public void .ctor(object object, System.IntPtr method);
    // 0x0600005D  slot 13  RVA 0x0283D69C
    public virtual unitytls_x509verify_result Invoke(unitytls_x509list_ref chain, byte* cn, System.IntPtr cnLen, unitytls_x509verify_callback cb, void* userData, unitytls_errorstate* errorState);
    // 0x0600005E  slot 14  RVA 0x0283D968
    public virtual System.IAsyncResult BeginInvoke(unitytls_x509list_ref chain, byte* cn, System.IntPtr cnLen, unitytls_x509verify_callback cb, void* userData, unitytls_errorstate* errorState, System.AsyncCallback callback, object object);
    // 0x0600005F  slot 15  RVA 0x0283DA3C
    public virtual unitytls_x509verify_result EndInvoke(System.IAsyncResult result);
  }

  // token 0x0200002A
  public sealed class unitytls_x509verify_explicit_ca_t : System.MulticastDelegate
  {
    // 0x06000060  slot 65535  RVA 0x0283DA68
    public void .ctor(object object, System.IntPtr method);
    // 0x06000061  slot 13  RVA 0x0283DAC8
    public virtual unitytls_x509verify_result Invoke(unitytls_x509list_ref chain, unitytls_x509list_ref trustCA, byte* cn, System.IntPtr cnLen, unitytls_x509verify_callback cb, void* userData, unitytls_errorstate* errorState);
    // 0x06000062  slot 14  RVA 0x0283DD98
    public virtual System.IAsyncResult BeginInvoke(unitytls_x509list_ref chain, unitytls_x509list_ref trustCA, byte* cn, System.IntPtr cnLen, unitytls_x509verify_callback cb, void* userData, unitytls_errorstate* errorState, System.AsyncCallback callback, object object);
    // 0x06000063  slot 15  RVA 0x0283DE80
    public virtual unitytls_x509verify_result EndInvoke(System.IAsyncResult result);
  }

  // token 0x0200002B
  public sealed class unitytls_tlsctx_create_server_t : System.MulticastDelegate
  {
    // 0x06000064  slot 65535  RVA 0x02839394
    public void .ctor(object object, System.IntPtr method);
    // 0x06000065  slot 13  RVA 0x028393F4
    public virtual unitytls_tlsctx* Invoke(unitytls_tlsctx_protocolrange supportedProtocols, unitytls_tlsctx_callbacks callbacks, ulong certChain, ulong leafCertificateKey, unitytls_errorstate* errorState);
    // 0x06000066  slot 14  RVA 0x02839788
    public virtual System.IAsyncResult BeginInvoke(unitytls_tlsctx_protocolrange supportedProtocols, unitytls_tlsctx_callbacks callbacks, ulong certChain, ulong leafCertificateKey, unitytls_errorstate* errorState, System.AsyncCallback callback, object object);
    // 0x06000067  slot 15  RVA 0x02839888
    public virtual unitytls_tlsctx* EndInvoke(System.IAsyncResult result);
  }

  // token 0x0200002C
  public sealed class unitytls_tlsctx_create_client_t : System.MulticastDelegate
  {
    // 0x06000068  slot 65535  RVA 0x02838EA0
    public void .ctor(object object, System.IntPtr method);
    // 0x06000069  slot 13  RVA 0x02838F00
    public virtual unitytls_tlsctx* Invoke(unitytls_tlsctx_protocolrange supportedProtocols, unitytls_tlsctx_callbacks callbacks, byte* cn, System.IntPtr cnLen, unitytls_errorstate* errorState);
    // 0x0600006A  slot 14  RVA 0x02839294
    public virtual System.IAsyncResult BeginInvoke(unitytls_tlsctx_protocolrange supportedProtocols, unitytls_tlsctx_callbacks callbacks, byte* cn, System.IntPtr cnLen, unitytls_errorstate* errorState, System.AsyncCallback callback, object object);
    // 0x0600006B  slot 15  RVA 0x02839388
    public virtual unitytls_tlsctx* EndInvoke(System.IAsyncResult result);
  }

  // token 0x0200002D
  public sealed class unitytls_tlsctx_server_require_client_authentication_t : System.MulticastDelegate
  {
    // 0x0600006C  slot 65535  RVA 0x0283AB0C
    public void .ctor(object object, System.IntPtr method);
    // 0x0600006D  slot 13  RVA 0x0283AB6C
    public virtual void Invoke(unitytls_tlsctx* ctx, unitytls_x509list_ref clientAuthCAList, unitytls_errorstate* errorState);
    // 0x0600006E  slot 14  RVA 0x0283ADD0
    public virtual System.IAsyncResult BeginInvoke(unitytls_tlsctx* ctx, unitytls_x509list_ref clientAuthCAList, unitytls_errorstate* errorState, System.AsyncCallback callback, object object);
    // 0x0600006F  slot 15  RVA 0x0283AE6C
    public virtual void EndInvoke(System.IAsyncResult result);
  }

  // token 0x0200002E
  public sealed class unitytls_tlsctx_set_certificate_callback_t : System.MulticastDelegate
  {
    // 0x06000070  slot 65535  RVA 0x0283AE78
    public void .ctor(object object, System.IntPtr method);
    // 0x06000071  slot 13  RVA 0x0283AED8
    public virtual void Invoke(unitytls_tlsctx* ctx, unitytls_tlsctx_certificate_callback cb, void* userData, unitytls_errorstate* errorState);
    // 0x06000072  slot 14  RVA 0x0283B150
    public virtual System.IAsyncResult BeginInvoke(unitytls_tlsctx* ctx, unitytls_tlsctx_certificate_callback cb, void* userData, unitytls_errorstate* errorState, System.AsyncCallback callback, object object);
    // 0x06000073  slot 15  RVA 0x0283B184
    public virtual void EndInvoke(System.IAsyncResult result);
  }

  // token 0x0200002F
  public sealed class unitytls_tlsctx_set_trace_callback_t : System.MulticastDelegate
  {
    // 0x06000074  slot 65535  RVA 0x0283B518
    public void .ctor(object object, System.IntPtr method);
    // 0x06000075  slot 13  RVA 0x0283B578
    public virtual void Invoke(unitytls_tlsctx* ctx, unitytls_tlsctx_trace_callback cb, void* userData, unitytls_errorstate* errorState);
    // 0x06000076  slot 14  RVA 0x0283B7F0
    public virtual System.IAsyncResult BeginInvoke(unitytls_tlsctx* ctx, unitytls_tlsctx_trace_callback cb, void* userData, unitytls_errorstate* errorState, System.AsyncCallback callback, object object);
    // 0x06000077  slot 15  RVA 0x0283B824
    public virtual void EndInvoke(System.IAsyncResult result);
  }

  // token 0x02000030
  public sealed class unitytls_tlsctx_set_x509verify_callback_t : System.MulticastDelegate
  {
    // 0x06000078  slot 65535  RVA 0x0283B830
    public void .ctor(object object, System.IntPtr method);
    // 0x06000079  slot 13  RVA 0x0283B890
    public virtual void Invoke(unitytls_tlsctx* ctx, unitytls_tlsctx_x509verify_callback cb, void* userData, unitytls_errorstate* errorState);
    // 0x0600007A  slot 14  RVA 0x0283BB08
    public virtual System.IAsyncResult BeginInvoke(unitytls_tlsctx* ctx, unitytls_tlsctx_x509verify_callback cb, void* userData, unitytls_errorstate* errorState, System.AsyncCallback callback, object object);
    // 0x0600007B  slot 15  RVA 0x0283BB3C
    public virtual void EndInvoke(System.IAsyncResult result);
  }

  // token 0x02000031
  public sealed class unitytls_tlsctx_set_supported_ciphersuites_t : System.MulticastDelegate
  {
    // 0x0600007C  slot 65535  RVA 0x0283B190
    public void .ctor(object object, System.IntPtr method);
    // 0x0600007D  slot 13  RVA 0x0283B1F0
    public virtual void Invoke(unitytls_tlsctx* ctx, unitytls_ciphersuite* supportedCiphersuites, System.IntPtr supportedCiphersuitesLen, unitytls_errorstate* errorState);
    // 0x0600007E  slot 14  RVA 0x0283B468
    public virtual System.IAsyncResult BeginInvoke(unitytls_tlsctx* ctx, unitytls_ciphersuite* supportedCiphersuites, System.IntPtr supportedCiphersuitesLen, unitytls_errorstate* errorState, System.AsyncCallback callback, object object);
    // 0x0600007F  slot 15  RVA 0x0283B50C
    public virtual void EndInvoke(System.IAsyncResult result);
  }

  // token 0x02000032
  public sealed class unitytls_tlsctx_get_ciphersuite_t : System.MulticastDelegate
  {
    // 0x06000080  slot 65535  RVA 0x02839B54
    public void .ctor(object object, System.IntPtr method);
    // 0x06000081  slot 13  RVA 0x02839BB4
    public virtual unitytls_ciphersuite Invoke(unitytls_tlsctx* ctx, unitytls_errorstate* errorState);
    // 0x06000082  slot 14  RVA 0x02839E04
    public virtual System.IAsyncResult BeginInvoke(unitytls_tlsctx* ctx, unitytls_errorstate* errorState, System.AsyncCallback callback, object object);
    // 0x06000083  slot 15  RVA 0x02839E34
    public virtual unitytls_ciphersuite EndInvoke(System.IAsyncResult result);
  }

  // token 0x02000033
  public sealed class unitytls_tlsctx_get_protocol_t : System.MulticastDelegate
  {
    // 0x06000084  slot 65535  RVA 0x02839E60
    public void .ctor(object object, System.IntPtr method);
    // 0x06000085  slot 13  RVA 0x02839EC0
    public virtual unitytls_protocol Invoke(unitytls_tlsctx* ctx, unitytls_errorstate* errorState);
    // 0x06000086  slot 14  RVA 0x0283A110
    public virtual System.IAsyncResult BeginInvoke(unitytls_tlsctx* ctx, unitytls_errorstate* errorState, System.AsyncCallback callback, object object);
    // 0x06000087  slot 15  RVA 0x0283A140
    public virtual unitytls_protocol EndInvoke(System.IAsyncResult result);
  }

  // token 0x02000034
  public sealed class unitytls_tlsctx_process_handshake_t : System.MulticastDelegate
  {
    // 0x06000088  slot 65535  RVA 0x0283A450
    public void .ctor(object object, System.IntPtr method);
    // 0x06000089  slot 13  RVA 0x0283A4B0
    public virtual unitytls_x509verify_result Invoke(unitytls_tlsctx* ctx, unitytls_errorstate* errorState);
    // 0x0600008A  slot 14  RVA 0x0283A700
    public virtual System.IAsyncResult BeginInvoke(unitytls_tlsctx* ctx, unitytls_errorstate* errorState, System.AsyncCallback callback, object object);
    // 0x0600008B  slot 15  RVA 0x0283A730
    public virtual unitytls_x509verify_result EndInvoke(System.IAsyncResult result);
  }

  // token 0x02000035
  public sealed class unitytls_tlsctx_read_t : System.MulticastDelegate
  {
    // 0x0600008C  slot 65535  RVA 0x0283A75C
    public void .ctor(object object, System.IntPtr method);
    // 0x0600008D  slot 13  RVA 0x0283A7BC
    public virtual System.IntPtr Invoke(unitytls_tlsctx* ctx, byte* buffer, System.IntPtr bufferLen, unitytls_errorstate* errorState);
    // 0x0600008E  slot 14  RVA 0x0283AA3C
    public virtual System.IAsyncResult BeginInvoke(unitytls_tlsctx* ctx, byte* buffer, System.IntPtr bufferLen, unitytls_errorstate* errorState, System.AsyncCallback callback, object object);
    // 0x0600008F  slot 15  RVA 0x0283AAE0
    public virtual System.IntPtr EndInvoke(System.IAsyncResult result);
  }

  // token 0x02000036
  public sealed class unitytls_tlsctx_write_t : System.MulticastDelegate
  {
    // 0x06000090  slot 65535  RVA 0x0283BB48
    public void .ctor(object object, System.IntPtr method);
    // 0x06000091  slot 13  RVA 0x0283BBA8
    public virtual System.IntPtr Invoke(unitytls_tlsctx* ctx, byte* data, System.IntPtr bufferLen, unitytls_errorstate* errorState);
    // 0x06000092  slot 14  RVA 0x0283BE28
    public virtual System.IAsyncResult BeginInvoke(unitytls_tlsctx* ctx, byte* data, System.IntPtr bufferLen, unitytls_errorstate* errorState, System.AsyncCallback callback, object object);
    // 0x06000093  slot 15  RVA 0x0283BECC
    public virtual System.IntPtr EndInvoke(System.IAsyncResult result);
  }

  // token 0x02000037
  public sealed class unitytls_tlsctx_notify_close_t : System.MulticastDelegate
  {
    // 0x06000094  slot 65535  RVA 0x0283A16C
    public void .ctor(object object, System.IntPtr method);
    // 0x06000095  slot 13  RVA 0x0283A1CC
    public virtual void Invoke(unitytls_tlsctx* ctx, unitytls_errorstate* errorState);
    // 0x06000096  slot 14  RVA 0x0283A414
    public virtual System.IAsyncResult BeginInvoke(unitytls_tlsctx* ctx, unitytls_errorstate* errorState, System.AsyncCallback callback, object object);
    // 0x06000097  slot 15  RVA 0x0283A444
    public virtual void EndInvoke(System.IAsyncResult result);
  }

  // token 0x02000038
  public sealed class unitytls_tlsctx_free_t : System.MulticastDelegate
  {
    // 0x06000098  slot 65535  RVA 0x02839894
    public void .ctor(object object, System.IntPtr method);
    // 0x06000099  slot 13  RVA 0x028398F4
    public virtual void Invoke(unitytls_tlsctx* ctx);
    // 0x0600009A  slot 14  RVA 0x02839B24
    public virtual System.IAsyncResult BeginInvoke(unitytls_tlsctx* ctx, System.AsyncCallback callback, object object);
    // 0x0600009B  slot 15  RVA 0x02839B48
    public virtual void EndInvoke(System.IAsyncResult result);
  }

  // token 0x02000039
  public sealed class unitytls_random_generate_bytes_t : System.MulticastDelegate
  {
    // 0x0600009C  slot 65535  RVA 0x02838B34
    public void .ctor(object object, System.IntPtr method);
    // 0x0600009D  slot 13  RVA 0x02838B94
    public virtual void Invoke(byte* buffer, System.IntPtr bufferLen, unitytls_errorstate* errorState);
    // 0x0600009E  slot 14  RVA 0x02838DF8
    public virtual System.IAsyncResult BeginInvoke(byte* buffer, System.IntPtr bufferLen, unitytls_errorstate* errorState, System.AsyncCallback callback, object object);
    // 0x0600009F  slot 15  RVA 0x02838E94
    public virtual void EndInvoke(System.IAsyncResult result);
  }

  // token 0x0200001B
  public class unitytls_interface_struct
  {
    // 0x04000037
    ulong UNITYTLS_INVALID_HANDLE;
    // 0x04000038
    unitytls_tlsctx_protocolrange UNITYTLS_TLSCTX_PROTOCOLRANGE_DEFAULT;
    // 0x04000039
    unitytls_errorstate_create_t unitytls_errorstate_create;
    // 0x0400003A
    unitytls_errorstate_raise_error_t unitytls_errorstate_raise_error;
    // 0x0400003B
    unitytls_key_get_ref_t unitytls_key_get_ref;
    // 0x0400003C
    unitytls_key_parse_der_t unitytls_key_parse_der;
    // 0x0400003D
    unitytls_key_parse_pem_t unitytls_key_parse_pem;
    // 0x0400003E
    unitytls_key_free_t unitytls_key_free;
    // 0x0400003F
    unitytls_x509_export_der_t unitytls_x509_export_der;
    // 0x04000040
    unitytls_x509list_get_ref_t unitytls_x509list_get_ref;
    // 0x04000041
    unitytls_x509list_get_x509_t unitytls_x509list_get_x509;
    // 0x04000042
    unitytls_x509list_create_t unitytls_x509list_create;
    // 0x04000043
    unitytls_x509list_append_t unitytls_x509list_append;
    // 0x04000044
    unitytls_x509list_append_der_t unitytls_x509list_append_der;
    // 0x04000045
    unitytls_x509list_append_der_t unitytls_x509list_append_pem;
    // 0x04000046
    unitytls_x509list_free_t unitytls_x509list_free;
    // 0x04000047
    unitytls_x509verify_default_ca_t unitytls_x509verify_default_ca;
    // 0x04000048
    unitytls_x509verify_explicit_ca_t unitytls_x509verify_explicit_ca;
    // 0x04000049
    unitytls_tlsctx_create_server_t unitytls_tlsctx_create_server;
    // 0x0400004A
    unitytls_tlsctx_create_client_t unitytls_tlsctx_create_client;
    // 0x0400004B
    unitytls_tlsctx_server_require_client_authentication_t unitytls_tlsctx_server_require_client_authentication;
    // 0x0400004C
    unitytls_tlsctx_set_certificate_callback_t unitytls_tlsctx_set_certificate_callback;
    // 0x0400004D
    unitytls_tlsctx_set_trace_callback_t unitytls_tlsctx_set_trace_callback;
    // 0x0400004E
    unitytls_tlsctx_set_x509verify_callback_t unitytls_tlsctx_set_x509verify_callback;
    // 0x0400004F
    unitytls_tlsctx_set_supported_ciphersuites_t unitytls_tlsctx_set_supported_ciphersuites;
    // 0x04000050
    unitytls_tlsctx_get_ciphersuite_t unitytls_tlsctx_get_ciphersuite;
    // 0x04000051
    unitytls_tlsctx_get_protocol_t unitytls_tlsctx_get_protocol;
    // 0x04000052
    unitytls_tlsctx_process_handshake_t unitytls_tlsctx_process_handshake;
    // 0x04000053
    unitytls_tlsctx_read_t unitytls_tlsctx_read;
    // 0x04000054
    unitytls_tlsctx_write_t unitytls_tlsctx_write;
    // 0x04000055
    unitytls_tlsctx_notify_close_t unitytls_tlsctx_notify_close;
    // 0x04000056
    unitytls_tlsctx_free_t unitytls_tlsctx_free;
    // 0x04000057
    unitytls_random_generate_bytes_t unitytls_random_generate_bytes;
    // 0x06000027  slot 65535  RVA 0x028263B0
    public void .ctor();
  }

namespace Mono.Unity
{
  // token 0x02000006
  internal sealed interface UnityTls
  {
    // 0x04000001
    unitytls_interface_struct marshalledInterface;
    // 0x0600000C  slot 65535  RVA 0x045B96C4
    private static System.IntPtr GetUnityTlsInterface();
    // 0x0600000D  slot 65535  RVA 0x045B96C8
    public static bool get_IsSupported();
    // 0x0600000E  slot 65535  RVA 0x045B96E4
    public static unitytls_interface_struct get_NativeInterface();
    // 0x17000001
    public T IsSupported { get; set; }
    // 0x17000002
    public T NativeInterface { get; set; }
  }
}

namespace Mono.Unity
{
  // token 0x0200003A
  internal class UnityTlsContext : Mono.Net.Security.MobileTlsContext
  {
    // 0x04000058
    unitytls_tlsctx* tlsContext;
    // 0x04000059
    unitytls_x509list* requestedClientCertChain;
    // 0x0400005A
    unitytls_key* requestedClientKey;
    // 0x0400005B
    unitytls_tlsctx_read_callback readCallback;
    // 0x0400005C
    unitytls_tlsctx_write_callback writeCallback;
    // 0x0400005D
    unitytls_tlsctx_certificate_callback certificateCallback;
    // 0x0400005E
    unitytls_tlsctx_x509verify_callback verifyCallback;
    // 0x0400005F
    System.Security.Cryptography.X509Certificates.X509Certificate localClientCertificate;
    // 0x04000060
    System.Security.Cryptography.X509Certificates.X509Certificate remoteCertificate;
    // 0x04000061
    Mono.Security.Interface.MonoTlsConnectionInfo connectioninfo;
    // 0x04000062
    bool isAuthenticated;
    // 0x04000063
    bool hasContext;
    // 0x04000064
    bool closedGraceful;
    // 0x04000065
    byte[] writeBuffer;
    // 0x04000066
    byte[] readBuffer;
    // 0x04000067
    System.Runtime.InteropServices.GCHandle handle;
    // 0x04000068
    System.Exception lastException;
    // 0x060000A0  slot 65535  RVA 0x045B9ADC
    public void .ctor(Mono.Net.Security.MobileAuthenticatedStream parent, bool serverMode, string targetHost, System.Security.Authentication.SslProtocols enabledProtocols, System.Security.Cryptography.X509Certificates.X509Certificate serverCertificate, System.Security.Cryptography.X509Certificates.X509CertificateCollection clientCertificates, bool askForClientCert);
    // 0x060000A1  slot 65535  RVA 0x045BA38C
    private static void ExtractNativeKeyAndChainFromManagedCertificate(System.Security.Cryptography.X509Certificates.X509Certificate cert, unitytls_errorstate* errorState, unitytls_x509list* nativeCertChain, unitytls_key* nativeKey);
    // 0x060000A2  slot 5  RVA 0x045BA6C4
    public virtual bool get_IsAuthenticated();
    // 0x060000A3  slot 9  RVA 0x045BA6CC
    internal abstract System.Security.Cryptography.X509Certificates.X509Certificate get_LocalClientCertificate();
    // 0x060000A4  slot 10  RVA 0x045BA6D4
    public virtual System.ValueTuple<int, bool> Read(byte[] buffer, int offset, int count);
    // 0x060000A5  slot 11  RVA 0x045BA88C
    public virtual System.ValueTuple<int, bool> Write(byte[] buffer, int offset, int count);
    // 0x060000A6  slot 12  RVA 0x045BAA3C
    public virtual void Shutdown();
    // 0x060000A7  slot 13  RVA 0x045BAB24
    protected virtual void Dispose(bool disposing);
    // 0x060000A8  slot 6  RVA 0x045BABD0
    public virtual void StartHandshake();
    // 0x060000A9  slot 7  RVA 0x045BAD78
    public virtual bool ProcessHandshake();
    // 0x060000AA  slot 8  RVA 0x045BAEE8
    public virtual void FinishHandshake();
    // 0x060000AB  slot 65535  RVA 0x045B97C4
    private static System.IntPtr WriteCallback(void* userData, byte* data, System.IntPtr bufferLen, unitytls_errorstate* errorState);
    // 0x060000AC  slot 65535  RVA 0x045BB01C
    private System.IntPtr WriteCallback(byte* data, System.IntPtr bufferLen, unitytls_errorstate* errorState);
    // 0x060000AD  slot 65535  RVA 0x045B9890
    private static System.IntPtr ReadCallback(void* userData, byte* buffer, System.IntPtr bufferLen, unitytls_errorstate* errorState);
    // 0x060000AE  slot 65535  RVA 0x045BB27C
    private System.IntPtr ReadCallback(byte* buffer, System.IntPtr bufferLen, unitytls_errorstate* errorState);
    // 0x060000AF  slot 65535  RVA 0x045B995C
    private static unitytls_x509verify_result VerifyCallback(void* userData, unitytls_x509list_ref chain, unitytls_errorstate* errorState);
    // 0x060000B0  slot 65535  RVA 0x045BB56C
    private unitytls_x509verify_result VerifyCallback(unitytls_x509list_ref chain, unitytls_errorstate* errorState);
    // 0x060000B1  slot 65535  RVA 0x045B9A10
    private static void CertificateCallback(void* userData, unitytls_tlsctx* ctx, byte* cn, System.IntPtr cnLen, unitytls_x509name* caList, System.IntPtr caListLen, unitytls_x509list_ref* chain, unitytls_key_ref* key, unitytls_errorstate* errorState);
    // 0x060000B2  slot 65535  RVA 0x045BB8C8
    private void CertificateCallback(unitytls_tlsctx* ctx, byte* cn, System.IntPtr cnLen, unitytls_x509name* caList, System.IntPtr caListLen, unitytls_x509list_ref* chain, unitytls_key_ref* key, unitytls_errorstate* errorState);
    // 0x17000003
    public T IsAuthenticated { get; set; }
    // 0x17000004
    public T LocalClientCertificate { get; set; }
  }
}

namespace Mono.Unity
{
  // token 0x0200003B
  internal sealed interface UnityTlsConversions
  {
    // 0x060000B3  slot 65535  RVA 0x045BA14C
    public static unitytls_protocol GetMinProtocol(System.Security.Authentication.SslProtocols protocols);
    // 0x060000B4  slot 65535  RVA 0x045BA26C
    public static unitytls_protocol GetMaxProtocol(System.Security.Authentication.SslProtocols protocols);
    // 0x060000B5  slot 65535  RVA 0x045BAFFC
    public static Mono.Security.Interface.TlsProtocols ConvertProtocolVersion(unitytls_protocol protocol);
    // 0x060000B6  slot 65535  RVA 0x045BBB70
    public static Mono.Security.Interface.AlertDescription VerifyResultToAlertDescription(unitytls_x509verify_result verifyResult, Mono.Security.Interface.AlertDescription defaultAlert);
    // 0x060000B7  slot 65535  RVA 0x045BBF44
    public static Mono.Security.Interface.MonoSslPolicyErrors VerifyResultToPolicyErrror(unitytls_x509verify_result verifyResult);
    // 0x060000B8  slot 65535  RVA 0x045BC000
    public static System.Security.Cryptography.X509Certificates.X509ChainStatusFlags VerifyResultToChainStatus(unitytls_x509verify_result verifyResult);
  }
}

namespace Mono.Unity
{
  // token 0x0200003C
  internal class UnityTlsProvider : Mono.Security.Interface.MonoTlsProvider
  {
    // 0x060000B9  slot 5  RVA 0x045BC18C
    public virtual string get_Name();
    // 0x060000BA  slot 4  RVA 0x045BC1D0
    public virtual System.Guid get_ID();
    // 0x060000BB  slot 6  RVA 0x045BC234
    public virtual bool get_SupportsSslStream();
    // 0x060000BC  slot 8  RVA 0x045BC23C
    public virtual bool get_SupportsMonoExtensions();
    // 0x060000BD  slot 7  RVA 0x045BC244
    public virtual bool get_SupportsConnectionInfo();
    // 0x060000BE  slot 13  RVA 0x045BC24C
    internal abstract bool get_SupportsCleanShutdown();
    // 0x060000BF  slot 9  RVA 0x045BC254
    public virtual System.Security.Authentication.SslProtocols get_SupportedProtocols();
    // 0x060000C0  slot 10  RVA 0x045BC25C
    public virtual Mono.Security.Interface.IMonoSslStream CreateSslStream(System.IO.Stream innerStream, bool leaveInnerStreamOpen, Mono.Security.Interface.MonoTlsSettings settings);
    // 0x060000C1  slot 11  RVA 0x045BC274
    internal abstract Mono.Security.Interface.IMonoSslStream CreateSslStreamInternal(System.Net.Security.SslStream sslStream, System.IO.Stream innerStream, bool leaveInnerStreamOpen, Mono.Security.Interface.MonoTlsSettings settings);
    // 0x060000C2  slot 12  RVA 0x045BC3A4
    internal abstract bool ValidateCertificate(Mono.Security.Interface.ICertificateValidator2 validator, string targetHost, bool serverMode, System.Security.Cryptography.X509Certificates.X509CertificateCollection certificates, bool wantsChain, System.Security.Cryptography.X509Certificates.X509Chain chain, Mono.Security.Interface.MonoSslPolicyErrors errors, int status11);
    // 0x060000C3  slot 65535  RVA 0x045BCAD8
    public void .ctor();
    // 0x17000005
    public T Name { get; set; }
    // 0x17000006
    public T ID { get; set; }
    // 0x17000007
    public T SupportsSslStream { get; set; }
    // 0x17000008
    public T SupportsMonoExtensions { get; set; }
    // 0x17000009
    public T SupportsConnectionInfo { get; set; }
    // 0x1700000A
    public T SupportsCleanShutdown { get; set; }
    // 0x1700000B
    public T SupportedProtocols { get; set; }
  }
}

namespace Mono.Unity
{
  // token 0x0200003D
  internal class UnityTlsStream : Mono.Net.Security.MobileAuthenticatedStream
  {
    // 0x060000C4  slot 65535  RVA 0x045BC300
    public void .ctor(System.IO.Stream innerStream, bool leaveInnerStreamOpen, System.Net.Security.SslStream owner, Mono.Security.Interface.MonoTlsSettings settings, Mono.Security.Interface.MonoTlsProvider provider);
    // 0x060000C5  slot 57  RVA 0x045BCAE0
    protected virtual Mono.Net.Security.MobileTlsContext CreateContext(bool serverMode, string targetHost, System.Security.Authentication.SslProtocols enabledProtocols, System.Security.Cryptography.X509Certificates.X509Certificate serverCertificate, System.Security.Cryptography.X509Certificates.X509CertificateCollection clientCertificates, bool askForClientCert);
  }
}

namespace Mono.Unity
{
  // token 0x0200003E
  internal class X509ChainImplUnityTls : System.Security.Cryptography.X509Certificates.X509ChainImpl
  {
    // 0x04000069
    System.Security.Cryptography.X509Certificates.X509ChainElementCollection elements;
    // 0x0400006A
    unitytls_x509list_ref nativeCertificateChain;
    // 0x0400006B
    System.Security.Cryptography.X509Certificates.X509ChainPolicy policy;
    // 0x0400006C
    System.Collections.Generic.List<System.Security.Cryptography.X509Certificates.X509ChainStatus> chainStatusList;
    // 0x060000C6  slot 65535  RVA 0x021950D0
    internal void .ctor(unitytls_x509list_ref nativeCertificateChain);
    // 0x060000C7  slot 5  RVA 0x02195150
    public virtual bool get_IsValid();
    // 0x060000C8  slot 65535  RVA 0x02195188
    internal unitytls_x509list_ref get_NativeCertificateChain();
    // 0x060000C9  slot 6  RVA 0x02195190
    public virtual System.Security.Cryptography.X509Certificates.X509ChainElementCollection get_ChainElements();
    // 0x060000CA  slot 7  RVA 0x021953E4
    public virtual void set_ChainPolicy(System.Security.Cryptography.X509Certificates.X509ChainPolicy value);
    // 0x060000CB  slot 65535  RVA 0x021953EC
    public void AddStatus(System.Security.Cryptography.X509Certificates.X509ChainStatusFlags errorCode);
    // 0x060000CC  slot 8  RVA 0x021954DC
    public virtual void Reset();
    // 0x060000CD  slot 9  RVA 0x0219553C
    protected virtual void Dispose(bool disposing);
    // 0x1700000C
    public T IsValid { get; set; }
    // 0x1700000D
    public T NativeCertificateChain { get; set; }
    // 0x1700000E
    public T ChainElements { get; set; }
    // 0x1700000F
    public void ChainPolicy { get; set; }
  }
}

namespace Mono.Net
{
  // token 0x0200003F
  internal class CFObject
  {
    // 0x0400006D
    System.IntPtr <Handle>k__BackingField;
    // 0x060000CE  slot 65535  RVA 0x03902BE0
    public static System.IntPtr dlopen(string path, int mode);
    // 0x060000CF  slot 65535  RVA 0x03904B6C
    private static System.IntPtr dlsym(System.IntPtr handle, string symbol);
    // 0x060000D0  slot 65535  RVA 0x03902C8C
    public static void dlclose(System.IntPtr handle);
    // 0x060000D1  slot 65535  RVA 0x03902C88
    public static System.IntPtr GetIndirect(System.IntPtr handle, string symbol);
    // 0x060000D2  slot 65535  RVA 0x03904C18
    public static System.IntPtr GetCFObjectHandle(System.IntPtr handle, string symbol);
    // 0x060000D3  slot 65535  RVA 0x03902AA4
    public void .ctor(System.IntPtr handle, bool own);
    // 0x060000D4  slot 1  RVA 0x03904CD0
    protected virtual void Finalize();
    // 0x060000D5  slot 5  RVA 0x03904D44
    public virtual sealed System.IntPtr get_Handle();
    // 0x060000D6  slot 65535  RVA 0x03904D4C
    private void set_Handle(System.IntPtr value);
    // 0x060000D7  slot 65535  RVA 0x03904D54
    internal static System.IntPtr CFRetain(System.IntPtr handle);
    // 0x060000D8  slot 65535  RVA 0x03904CC8
    private void Retain();
    // 0x060000D9  slot 65535  RVA 0x03904DD0
    internal static void CFRelease(System.IntPtr handle);
    // 0x060000DA  slot 65535  RVA 0x03904E50
    private void Release();
    // 0x060000DB  slot 6  RVA 0x03904E58
    protected virtual void Dispose(bool disposing);
    // 0x060000DC  slot 4  RVA 0x03903D18
    public virtual sealed void Dispose();
    // 0x17000010
    public T Handle { get; set; }
  }
}

namespace Mono.Net
{
  // token 0x02000040
  internal class CFArray : Mono.Net.CFObject
  {
    // 0x0400006E
    System.IntPtr kCFTypeArrayCallbacks;
    // 0x060000DD  slot 65535  RVA 0x03902A54
    public void .ctor(System.IntPtr handle, bool own);
    // 0x060000DE  slot 65535  RVA 0x03902AF4
    private static void .cctor();
    // 0x060000DF  slot 65535  RVA 0x03902D0C
    private static System.IntPtr CFArrayGetCount(System.IntPtr handle);
    // 0x060000E0  slot 65535  RVA 0x03902D8C
    public int get_Count();
    // 0x060000E1  slot 65535  RVA 0x03902DF8
    private static System.IntPtr CFArrayGetValueAtIndex(System.IntPtr handle, System.IntPtr index);
    // 0x060000E2  slot 65535  RVA 0x03902E88
    public System.IntPtr get_Item(int index);
    // 0x17000011
    public T Count { get; set; }
    // 0x17000012
    public T Item { get; set; }
  }
}

namespace Mono.Net
{
  // token 0x02000041
  internal class CFNumber : Mono.Net.CFObject
  {
    // 0x060000E3  slot 65535  RVA 0x03904A48
    private static bool CFNumberGetValue(System.IntPtr handle, System.IntPtr type, int value);
    // 0x060000E4  slot 65535  RVA 0x03904AE8
    public static int AsInt32(System.IntPtr handle);
  }
}

namespace Mono.Net
{
  // token 0x02000042
  internal sealed struct CFRange
  {
    // 0x0400006F
    System.IntPtr Location;
    // 0x04000070
    System.IntPtr Length;
    // 0x060000E5  slot 65535  RVA 0x03905BA8
    public void .ctor(int loc, int len);
  }
}

namespace Mono.Net
{
  // token 0x02000043
  internal sealed struct CFStreamClientContext
  {
    // 0x04000071
    System.IntPtr Version;
    // 0x04000072
    System.IntPtr Info;
    // 0x04000073
    System.IntPtr Retain;
    // 0x04000074
    System.IntPtr Release;
    // 0x04000075
    System.IntPtr CopyDescription;
  }
}

namespace Mono.Net
{
  // token 0x02000044
  internal class CFString : Mono.Net.CFObject
  {
    // 0x04000076
    string str;
    // 0x060000E6  slot 65535  RVA 0x03905F04
    public void .ctor(System.IntPtr handle, bool own);
    // 0x060000E7  slot 65535  RVA 0x03905F54
    private static System.IntPtr CFStringCreateWithCharacters(System.IntPtr alloc, System.IntPtr chars, System.IntPtr length);
    // 0x060000E8  slot 65535  RVA 0x039041F4
    public static Mono.Net.CFString Create(string value);
    // 0x060000E9  slot 65535  RVA 0x03905FEC
    private static System.IntPtr CFStringGetLength(System.IntPtr handle);
    // 0x060000EA  slot 65535  RVA 0x0390606C
    private static System.IntPtr CFStringGetCharactersPtr(System.IntPtr handle);
    // 0x060000EB  slot 65535  RVA 0x039060EC
    private static System.IntPtr CFStringGetCharacters(System.IntPtr handle, Mono.Net.CFRange range, System.IntPtr buffer);
    // 0x060000EC  slot 65535  RVA 0x0390555C
    public static string AsString(System.IntPtr handle);
    // 0x060000ED  slot 3  RVA 0x03906194
    public virtual string ToString();
  }
}

namespace Mono.Net
{
  // token 0x02000045
  internal class CFDictionary : Mono.Net.CFObject
  {
    // 0x04000077
    System.IntPtr KeyCallbacks;
    // 0x04000078
    System.IntPtr ValueCallbacks;
    // 0x060000EE  slot 65535  RVA 0x03902F10
    private static void .cctor();
    // 0x060000EF  slot 65535  RVA 0x0390302C
    public void .ctor(System.IntPtr handle, bool own);
    // 0x060000F0  slot 65535  RVA 0x0390307C
    private static System.IntPtr CFDictionaryGetValue(System.IntPtr handle, System.IntPtr key);
    // 0x060000F1  slot 65535  RVA 0x0390310C
    public System.IntPtr GetValue(System.IntPtr key);
    // 0x060000F2  slot 65535  RVA 0x03903180
    public System.IntPtr get_Item(System.IntPtr key);
    // 0x17000013
    public T Item { get; set; }
  }
}

namespace Mono.Net
{
  // token 0x02000046
  internal class CFUrl : Mono.Net.CFObject
  {
    // 0x060000F3  slot 65535  RVA 0x039061C4
    public void .ctor(System.IntPtr handle, bool own);
    // 0x060000F4  slot 65535  RVA 0x03906214
    private static System.IntPtr CFURLCreateWithString(System.IntPtr allocator, System.IntPtr str, System.IntPtr baseURL);
    // 0x060000F5  slot 65535  RVA 0x03903F00
    public static Mono.Net.CFUrl Create(string absolute);
  }
}

namespace Mono.Net
{
  // token 0x02000047
  internal class CFRunLoop : Mono.Net.CFObject
  {
    // 0x060000F6  slot 65535  RVA 0x03905BE8
    private static void CFRunLoopAddSource(System.IntPtr rl, System.IntPtr source, System.IntPtr mode);
    // 0x060000F7  slot 65535  RVA 0x03905C80
    private static void CFRunLoopRemoveSource(System.IntPtr rl, System.IntPtr source, System.IntPtr mode);
    // 0x060000F8  slot 65535  RVA 0x03905D18
    private static int CFRunLoopRunInMode(System.IntPtr mode, double seconds, bool returnAfterSourceHandled);
    // 0x060000F9  slot 65535  RVA 0x03905DB8
    private static System.IntPtr CFRunLoopGetCurrent();
    // 0x060000FA  slot 65535  RVA 0x03905E2C
    private static void CFRunLoopStop(System.IntPtr rl);
    // 0x060000FB  slot 65535  RVA 0x03905EAC
    public void .ctor(System.IntPtr handle, bool own);
    // 0x060000FC  slot 65535  RVA 0x03904184
    public static Mono.Net.CFRunLoop get_CurrentRunLoop();
    // 0x060000FD  slot 65535  RVA 0x039042C4
    public void AddSource(System.IntPtr source, Mono.Net.CFString mode);
    // 0x060000FE  slot 65535  RVA 0x039042FC
    public void RemoveSource(System.IntPtr source, Mono.Net.CFString mode);
    // 0x060000FF  slot 65535  RVA 0x039042E0
    public int RunInMode(Mono.Net.CFString mode, double seconds, bool returnAfterSourceHandled);
    // 0x06000100  slot 65535  RVA 0x03905EFC
    public void Stop();
    // 0x17000014
    public T CurrentRunLoop { get; set; }
  }
}

namespace Mono.Net
{
  // token 0x02000048
  internal sealed enum CFProxyType
  {
    // 0x04000079
    int value__;
    // 0x0400007A
    Mono.Net.CFProxyType None;
    // 0x0400007B
    Mono.Net.CFProxyType AutoConfigurationUrl;
    // 0x0400007C
    Mono.Net.CFProxyType AutoConfigurationJavaScript;
    // 0x0400007D
    Mono.Net.CFProxyType FTP;
    // 0x0400007E
    Mono.Net.CFProxyType HTTP;
    // 0x0400007F
    Mono.Net.CFProxyType HTTPS;
    // 0x04000080
    Mono.Net.CFProxyType SOCKS;
  }
}

namespace Mono.Net
{
  // token 0x02000049
  internal class CFProxy
  {
    // 0x04000081
    System.IntPtr kCFProxyAutoConfigurationJavaScriptKey;
    // 0x04000082
    System.IntPtr kCFProxyAutoConfigurationURLKey;
    // 0x04000083
    System.IntPtr kCFProxyHostNameKey;
    // 0x04000084
    System.IntPtr kCFProxyPasswordKey;
    // 0x04000085
    System.IntPtr kCFProxyPortNumberKey;
    // 0x04000086
    System.IntPtr kCFProxyTypeKey;
    // 0x04000087
    System.IntPtr kCFProxyUsernameKey;
    // 0x04000088
    System.IntPtr kCFProxyTypeAutoConfigurationURL;
    // 0x04000089
    System.IntPtr kCFProxyTypeAutoConfigurationJavaScript;
    // 0x0400008A
    System.IntPtr kCFProxyTypeFTP;
    // 0x0400008B
    System.IntPtr kCFProxyTypeHTTP;
    // 0x0400008C
    System.IntPtr kCFProxyTypeHTTPS;
    // 0x0400008D
    System.IntPtr kCFProxyTypeSOCKS;
    // 0x0400008E
    Mono.Net.CFDictionary settings;
    // 0x06000101  slot 65535  RVA 0x03904EB4
    private static void .cctor();
    // 0x06000102  slot 65535  RVA 0x03903CEC
    internal void .ctor(Mono.Net.CFDictionary settings);
    // 0x06000103  slot 65535  RVA 0x03905154
    private static Mono.Net.CFProxyType CFProxyTypeToEnum(System.IntPtr type);
    // 0x06000104  slot 65535  RVA 0x03905300
    public System.IntPtr get_AutoConfigurationJavaScript();
    // 0x06000105  slot 65535  RVA 0x039053C8
    public System.IntPtr get_AutoConfigurationUrl();
    // 0x06000106  slot 65535  RVA 0x03905490
    public string get_HostName();
    // 0x06000107  slot 65535  RVA 0x03905704
    public string get_Password();
    // 0x06000108  slot 65535  RVA 0x039057D0
    public int get_Port();
    // 0x06000109  slot 65535  RVA 0x0390589C
    public Mono.Net.CFProxyType get_ProxyType();
    // 0x0600010A  slot 65535  RVA 0x03905968
    public string get_Username();
    // 0x17000015
    public T AutoConfigurationJavaScript { get; set; }
    // 0x17000016
    public T AutoConfigurationUrl { get; set; }
    // 0x17000017
    public T HostName { get; set; }
    // 0x17000018
    public T Password { get; set; }
    // 0x17000019
    public T Port { get; set; }
    // 0x1700001A
    public T ProxyType { get; set; }
    // 0x1700001B
    public T Username { get; set; }
  }
}

namespace Mono.Net
{
  // token 0x0200004A
  internal class CFProxySettings
  {
    // 0x0400008F
    System.IntPtr kCFNetworkProxiesHTTPEnable;
    // 0x04000090
    System.IntPtr kCFNetworkProxiesHTTPPort;
    // 0x04000091
    System.IntPtr kCFNetworkProxiesHTTPProxy;
    // 0x04000092
    System.IntPtr kCFNetworkProxiesProxyAutoConfigEnable;
    // 0x04000093
    System.IntPtr kCFNetworkProxiesProxyAutoConfigJavaScript;
    // 0x04000094
    System.IntPtr kCFNetworkProxiesProxyAutoConfigURLString;
    // 0x04000095
    Mono.Net.CFDictionary settings;
    // 0x0600010B  slot 65535  RVA 0x03905A34
    private static void .cctor();
    // 0x0600010C  slot 65535  RVA 0x03904950
    public void .ctor(Mono.Net.CFDictionary settings);
    // 0x0600010D  slot 65535  RVA 0x03905BA0
    public Mono.Net.CFDictionary get_Dictionary();
    // 0x1700001C
    public T Dictionary { get; set; }
  }
}

  // token 0x0200004C
  private class GetProxyData
  {
    // 0x04000099
    System.IntPtr script;
    // 0x0400009A
    System.IntPtr targetUri;
    // 0x0400009B
    System.IntPtr error;
    // 0x0400009C
    System.IntPtr result;
    // 0x0400009D
    System.Threading.ManualResetEvent evt;
    // 0x0600011E  slot 4  RVA 0x02199E30
    public virtual sealed void Dispose();
    // 0x0600011F  slot 65535  RVA 0x02199E54
    public void .ctor();
  }

  // token 0x0200004D
  private sealed class CFProxyAutoConfigurationResultCallback : System.MulticastDelegate
  {
    // 0x06000120  slot 65535  RVA 0x02199284
    public void .ctor(object object, System.IntPtr method);
    // 0x06000121  slot 13  RVA 0x021992E4
    public virtual void Invoke(System.IntPtr client, System.IntPtr proxyList, System.IntPtr error);
    // 0x06000122  slot 14  RVA 0x02199540
    public virtual System.IAsyncResult BeginInvoke(System.IntPtr client, System.IntPtr proxyList, System.IntPtr error, System.AsyncCallback callback, object object);
    // 0x06000123  slot 15  RVA 0x021995F4
    public virtual void EndInvoke(System.IAsyncResult result);
  }

  // token 0x0200004E
  private class CFWebProxy
  {
    // 0x0400009E
    System.Net.ICredentials credentials;
    // 0x0400009F
    bool userSpecified;
    // 0x06000124  slot 65535  RVA 0x02199600
    public void .ctor();
    // 0x06000125  slot 6  RVA 0x02199608
    public virtual sealed System.Net.ICredentials get_Credentials();
    // 0x06000126  slot 65535  RVA 0x02199610
    private static System.Uri GetProxyUri(Mono.Net.CFProxy proxy, System.Net.NetworkCredential credentials);
    // 0x06000127  slot 65535  RVA 0x021997F4
    private static System.Uri GetProxyUriFromScript(System.IntPtr script, System.Uri targetUri, System.Net.NetworkCredential credentials);
    // 0x06000128  slot 65535  RVA 0x02199944
    private static System.Uri ExecuteProxyAutoConfigurationURL(System.IntPtr proxyAutoConfigURL, System.Uri targetUri, System.Net.NetworkCredential credentials);
    // 0x06000129  slot 65535  RVA 0x02199878
    private static System.Uri SelectProxy(Mono.Net.CFProxy[] proxies, System.Uri targetUri, System.Net.NetworkCredential credentials);
    // 0x0600012A  slot 4  RVA 0x021999C8
    public virtual sealed System.Uri GetProxy(System.Uri targetUri);
    // 0x0600012B  slot 5  RVA 0x02199D34
    public virtual sealed bool IsBypassed(System.Uri targetUri);
    // 0x1700001D
    public T Credentials { get; set; }
  }

  // token 0x0200004F
  private sealed class <>c__DisplayClass13_0
  {
    // 0x040000A0
    Mono.Net.CFProxy[] proxies;
    // 0x040000A1
    Mono.Net.CFRunLoop runLoop;
    // 0x0600012C  slot 65535  RVA 0x021990AC
    public void .ctor();
    // 0x0600012D  slot 65535  RVA 0x021990B4
    internal void <ExecuteProxyAutoConfigurationURL>b__0(System.IntPtr client, System.IntPtr proxyList, System.IntPtr error);
  }

namespace Mono.Net
{
  // token 0x0200004B
  internal sealed interface CFNetwork
  {
    // 0x04000096
    object lock_obj;
    // 0x04000097
    System.Collections.Generic.Queue<GetProxyData> get_proxy_queue;
    // 0x04000098
    System.Threading.AutoResetEvent proxy_event;
    // 0x0600010E  slot 65535  RVA 0x03903184
    private static System.IntPtr CFNetworkCopyProxiesForAutoConfigurationScriptSequential(System.IntPtr proxyAutoConfigurationScript, System.IntPtr targetURL, System.IntPtr error);
    // 0x0600010F  slot 65535  RVA 0x0390321C
    private static System.IntPtr CFNetworkExecuteProxyAutoConfigurationURL(System.IntPtr proxyAutoConfigURL, System.IntPtr targetURL, CFProxyAutoConfigurationResultCallback cb, Mono.Net.CFStreamClientContext clientContext);
    // 0x06000110  slot 65535  RVA 0x039032CC
    private static void CFNetworkCopyProxiesForAutoConfigurationScriptThread();
    // 0x06000111  slot 65535  RVA 0x03903580
    private static System.IntPtr CFNetworkCopyProxiesForAutoConfigurationScript(System.IntPtr proxyAutoConfigurationScript, System.IntPtr targetURL, System.IntPtr error);
    // 0x06000112  slot 65535  RVA 0x039039DC
    private static Mono.Net.CFArray CopyProxiesForAutoConfigurationScript(System.IntPtr proxyAutoConfigurationScript, Mono.Net.CFUrl targetURL);
    // 0x06000113  slot 65535  RVA 0x03903AB8
    public static Mono.Net.CFProxy[] GetProxiesForAutoConfigurationScript(System.IntPtr proxyAutoConfigurationScript, Mono.Net.CFUrl targetURL);
    // 0x06000114  slot 65535  RVA 0x03903D90
    public static Mono.Net.CFProxy[] GetProxiesForAutoConfigurationScript(System.IntPtr proxyAutoConfigurationScript, System.Uri targetUri);
    // 0x06000115  slot 65535  RVA 0x03903FC8
    public static Mono.Net.CFProxy[] ExecuteProxyAutoConfigurationURL(System.IntPtr proxyAutoConfigURL, System.Uri targetURL);
    // 0x06000116  slot 65535  RVA 0x03904318
    private static System.IntPtr CFNetworkCopyProxiesForURL(System.IntPtr url, System.IntPtr proxySettings);
    // 0x06000117  slot 65535  RVA 0x039043A8
    private static Mono.Net.CFArray CopyProxiesForURL(Mono.Net.CFUrl url, Mono.Net.CFDictionary proxySettings);
    // 0x06000118  slot 65535  RVA 0x03904484
    public static Mono.Net.CFProxy[] GetProxiesForURL(Mono.Net.CFUrl url, Mono.Net.CFProxySettings proxySettings);
    // 0x06000119  slot 65535  RVA 0x039047B0
    public static Mono.Net.CFProxy[] GetProxiesForUri(System.Uri uri, Mono.Net.CFProxySettings proxySettings);
    // 0x0600011A  slot 65535  RVA 0x039048DC
    private static System.IntPtr CFNetworkCopySystemProxySettings();
    // 0x0600011B  slot 65535  RVA 0x039046CC
    public static Mono.Net.CFProxySettings GetSystemProxySettings();
    // 0x0600011C  slot 65535  RVA 0x0390497C
    public static System.Net.IWebProxy GetDefaultProxy();
    // 0x0600011D  slot 65535  RVA 0x039049D4
    private static void .cctor();
  }
}

namespace Mono.Net.Security
{
  // token 0x02000050
  internal class BufferOffsetSize
  {
    // 0x040000A2
    byte[] Buffer;
    // 0x040000A3
    int Offset;
    // 0x040000A4
    int Size;
    // 0x040000A5
    int TotalBytes;
    // 0x040000A6
    bool Complete;
    // 0x0600012E  slot 65535  RVA 0x03900DF0
    public int get_EndOffset();
    // 0x0600012F  slot 65535  RVA 0x03900DFC
    public int get_Remaining();
    // 0x06000130  slot 65535  RVA 0x038FCA68
    public void .ctor(byte[] buffer, int offset, int size);
    // 0x06000131  slot 3  RVA 0x03900E24
    public virtual string ToString();
    // 0x1700001E
    public T EndOffset { get; set; }
    // 0x1700001F
    public T Remaining { get; set; }
  }
}

namespace Mono.Net.Security
{
  // token 0x02000051
  internal class BufferOffsetSize2 : Mono.Net.Security.BufferOffsetSize
  {
    // 0x040000A7
    int InitialSize;
    // 0x06000132  slot 65535  RVA 0x03900F98
    public void .ctor(int size);
    // 0x06000133  slot 65535  RVA 0x0390100C
    public void Reset();
    // 0x06000134  slot 65535  RVA 0x03901094
    public void MakeRoom(int size);
    // 0x06000135  slot 65535  RVA 0x03901154
    public void AppendData(byte[] buffer, int offset, int size);
  }
}

namespace Mono.Net.Security
{
  // token 0x02000052
  internal sealed enum AsyncOperationStatus
  {
    // 0x040000A8
    int value__;
    // 0x040000A9
    Mono.Net.Security.AsyncOperationStatus Initialize;
    // 0x040000AA
    Mono.Net.Security.AsyncOperationStatus Continue;
    // 0x040000AB
    Mono.Net.Security.AsyncOperationStatus ReadDone;
    // 0x040000AC
    Mono.Net.Security.AsyncOperationStatus Complete;
  }
}

namespace Mono.Net.Security
{
  // token 0x02000053
  internal class AsyncProtocolResult
  {
    // 0x040000AD
    int <UserResult>k__BackingField;
    // 0x040000AE
    System.Runtime.ExceptionServices.ExceptionDispatchInfo <Error>k__BackingField;
    // 0x06000136  slot 65535  RVA 0x038FC948
    public int get_UserResult();
    // 0x06000137  slot 65535  RVA 0x038FC950
    public System.Runtime.ExceptionServices.ExceptionDispatchInfo get_Error();
    // 0x06000138  slot 65535  RVA 0x038FC958
    public void .ctor(int result);
    // 0x06000139  slot 65535  RVA 0x038FC984
    public void .ctor(System.Runtime.ExceptionServices.ExceptionDispatchInfo error);
    // 0x17000020
    public T UserResult { get; set; }
    // 0x17000021
    public T Error { get; set; }
  }
}

  // token 0x02000055
  private sealed struct <StartOperation>d__23
  {
    // 0x040000B6
    int <>1__state;
    // 0x040000B7
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder<Mono.Net.Security.AsyncProtocolResult> <>t__builder;
    // 0x040000B8
    Mono.Net.Security.AsyncProtocolRequest <>4__this;
    // 0x040000B9
    System.Threading.CancellationToken cancellationToken;
    // 0x040000BA
    ConfiguredTaskAwaiter <>u__1;
    // 0x06000147  slot 4  RVA 0x02198C98
    private virtual sealed void MoveNext();
    // 0x06000148  slot 5  RVA 0x02199050
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x02000056
  private sealed struct <ProcessOperation>d__24
  {
    // 0x040000BB
    int <>1__state;
    // 0x040000BC
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder <>t__builder;
    // 0x040000BD
    System.Threading.CancellationToken cancellationToken;
    // 0x040000BE
    Mono.Net.Security.AsyncProtocolRequest <>4__this;
    // 0x040000BF
    Mono.Net.Security.AsyncOperationStatus <status>5__1;
    // 0x040000C0
    Mono.Net.Security.AsyncOperationStatus <newStatus>5__2;
    // 0x040000C1
    ConfiguredTaskAwaiter<System.Nullable<int>> <>u__1;
    // 0x040000C2
    ConfiguredTaskAwaiter <>u__2;
    // 0x06000149  slot 4  RVA 0x0219888C
    private virtual sealed void MoveNext();
    // 0x0600014A  slot 5  RVA 0x02198C8C
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x02000057
  private sealed struct <InnerRead>d__25
  {
    // 0x040000C3
    int <>1__state;
    // 0x040000C4
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Nullable<int>> <>t__builder;
    // 0x040000C5
    Mono.Net.Security.AsyncProtocolRequest <>4__this;
    // 0x040000C6
    System.Threading.CancellationToken cancellationToken;
    // 0x040000C7
    int <requestedSize>5__1;
    // 0x040000C8
    System.Nullable<int> <totalRead>5__2;
    // 0x040000C9
    ConfiguredTaskAwaiter<int> <>u__1;
    // 0x0600014B  slot 4  RVA 0x021984D8
    private virtual sealed void MoveNext();
    // 0x0600014C  slot 5  RVA 0x02198830
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

namespace Mono.Net.Security
{
  // token 0x02000054
  internal interface AsyncProtocolRequest
  {
    // 0x040000AF
    Mono.Net.Security.MobileAuthenticatedStream <Parent>k__BackingField;
    // 0x040000B0
    bool <RunSynchronously>k__BackingField;
    // 0x040000B1
    int <UserResult>k__BackingField;
    // 0x040000B2
    int Started;
    // 0x040000B3
    int RequestedSize;
    // 0x040000B4
    int WriteRequested;
    // 0x040000B5
    object locker;
    // 0x0600013A  slot 65535  RVA 0x038FC450
    public Mono.Net.Security.MobileAuthenticatedStream get_Parent();
    // 0x0600013B  slot 65535  RVA 0x038FC458
    public bool get_RunSynchronously();
    // 0x0600013C  slot 65535  RVA 0x038FC460
    public string get_Name();
    // 0x0600013D  slot 65535  RVA 0x038FC488
    public int get_UserResult();
    // 0x0600013E  slot 65535  RVA 0x038FC490
    protected void set_UserResult(int value);
    // 0x0600013F  slot 65535  RVA 0x038FC3B0
    public void .ctor(Mono.Net.Security.MobileAuthenticatedStream parent, bool sync);
    // 0x06000140  slot 65535  RVA 0x038FC498
    internal void RequestRead(int size);
    // 0x06000141  slot 65535  RVA 0x038FC564
    internal void RequestWrite();
    // 0x06000142  slot 65535  RVA 0x038FC570
    internal System.Threading.Tasks.Task<Mono.Net.Security.AsyncProtocolResult> StartOperation(System.Threading.CancellationToken cancellationToken);
    // 0x06000143  slot 65535  RVA 0x038FC69C
    private System.Threading.Tasks.Task ProcessOperation(System.Threading.CancellationToken cancellationToken);
    // 0x06000144  slot 65535  RVA 0x038FC7B0
    private System.Threading.Tasks.Task<System.Nullable<int>> InnerRead(System.Threading.CancellationToken cancellationToken);
    // 0x06000145  slot 4  no body
    protected virtual Mono.Net.Security.AsyncOperationStatus Run(Mono.Net.Security.AsyncOperationStatus status);
    // 0x06000146  slot 3  RVA 0x038FC8EC
    public virtual string ToString();
    // 0x17000022
    public T Parent { get; set; }
    // 0x17000023
    public T RunSynchronously { get; set; }
    // 0x17000024
    public T Name { get; set; }
    // 0x17000025
    public T UserResult { get; set; }
  }
}

namespace Mono.Net.Security
{
  // token 0x02000058
  internal class AsyncHandshakeRequest : Mono.Net.Security.AsyncProtocolRequest
  {
    // 0x0600014D  slot 65535  RVA 0x038FC3A8
    public void .ctor(Mono.Net.Security.MobileAuthenticatedStream parent, bool sync);
    // 0x0600014E  slot 4  RVA 0x038FC434
    protected virtual Mono.Net.Security.AsyncOperationStatus Run(Mono.Net.Security.AsyncOperationStatus status);
  }
}

namespace Mono.Net.Security
{
  // token 0x02000059
  internal interface AsyncReadOrWriteRequest : Mono.Net.Security.AsyncProtocolRequest
  {
    // 0x040000CA
    Mono.Net.Security.BufferOffsetSize <UserBuffer>k__BackingField;
    // 0x040000CB
    int <CurrentSize>k__BackingField;
    // 0x0600014F  slot 65535  RVA 0x038FC9B0
    protected Mono.Net.Security.BufferOffsetSize get_UserBuffer();
    // 0x06000150  slot 65535  RVA 0x038FC9B8
    protected int get_CurrentSize();
    // 0x06000151  slot 65535  RVA 0x038FC9C0
    protected void set_CurrentSize(int value);
    // 0x06000152  slot 65535  RVA 0x038FC9C8
    public void .ctor(Mono.Net.Security.MobileAuthenticatedStream parent, bool sync, byte[] buffer, int offset, int size);
    // 0x06000153  slot 3  RVA 0x038FCB64
    public virtual string ToString();
    // 0x17000026
    public T UserBuffer { get; set; }
    // 0x17000027
    public T CurrentSize { get; set; }
  }
}

namespace Mono.Net.Security
{
  // token 0x0200005A
  internal class AsyncReadRequest : Mono.Net.Security.AsyncReadOrWriteRequest
  {
    // 0x06000154  slot 65535  RVA 0x038FCBC4
    public void .ctor(Mono.Net.Security.MobileAuthenticatedStream parent, bool sync, byte[] buffer, int offset, int size);
    // 0x06000155  slot 4  RVA 0x038FCBCC
    protected virtual Mono.Net.Security.AsyncOperationStatus Run(Mono.Net.Security.AsyncOperationStatus status);
  }
}

namespace Mono.Net.Security
{
  // token 0x0200005B
  internal class AsyncWriteRequest : Mono.Net.Security.AsyncReadOrWriteRequest
  {
    // 0x06000156  slot 65535  RVA 0x038FCD8C
    public void .ctor(Mono.Net.Security.MobileAuthenticatedStream parent, bool sync, byte[] buffer, int offset, int size);
    // 0x06000157  slot 4  RVA 0x038FCD94
    protected virtual Mono.Net.Security.AsyncOperationStatus Run(Mono.Net.Security.AsyncOperationStatus status);
  }
}

namespace Mono.Net.Security
{
  // token 0x0200005C
  internal sealed class ServerCertValidationCallbackWrapper : System.MulticastDelegate
  {
    // 0x06000158  slot 65535  RVA 0x02FC6ECC
    public void .ctor(object object, System.IntPtr method);
    // 0x06000159  slot 13  RVA 0x02FC6F2C
    public virtual bool Invoke(System.Net.ServerCertValidationCallback callback, System.Security.Cryptography.X509Certificates.X509Certificate certificate, System.Security.Cryptography.X509Certificates.X509Chain chain, Mono.Security.Interface.MonoSslPolicyErrors sslPolicyErrors);
    // 0x0600015A  slot 14  RVA 0x02FC7310
    public virtual System.IAsyncResult BeginInvoke(System.Net.ServerCertValidationCallback callback, System.Security.Cryptography.X509Certificates.X509Certificate certificate, System.Security.Cryptography.X509Certificates.X509Chain chain, Mono.Security.Interface.MonoSslPolicyErrors sslPolicyErrors, System.AsyncCallback __callback, object object);
    // 0x0600015B  slot 15  RVA 0x02FC73BC
    public virtual bool EndInvoke(System.IAsyncResult result);
  }
}

namespace Mono.Net.Security
{
  // token 0x0200005D
  internal class ChainValidationHelper
  {
    // 0x040000CC
    object sender;
    // 0x040000CD
    Mono.Security.Interface.MonoTlsSettings settings;
    // 0x040000CE
    Mono.Security.Interface.MonoTlsProvider provider;
    // 0x040000CF
    System.Net.ServerCertValidationCallback certValidationCallback;
    // 0x040000D0
    System.Net.Security.LocalCertSelectionCallback certSelectionCallback;
    // 0x040000D1
    Mono.Net.Security.ServerCertValidationCallbackWrapper callbackWrapper;
    // 0x040000D2
    Mono.Net.Security.MonoTlsStream tlsStream;
    // 0x040000D3
    System.Net.HttpWebRequest request;
    // 0x0600015C  slot 65535  RVA 0x03907CB0
    internal static Mono.Security.Interface.ICertificateValidator GetInternalValidator(Mono.Security.Interface.MonoTlsProvider provider, Mono.Security.Interface.MonoTlsSettings settings);
    // 0x0600015D  slot 65535  RVA 0x03907FDC
    internal static Mono.Net.Security.ChainValidationHelper Create(Mono.Security.Interface.MonoTlsProvider provider, Mono.Security.Interface.MonoTlsSettings settings, Mono.Net.Security.MonoTlsStream stream);
    // 0x0600015E  slot 65535  RVA 0x03907D54
    private void .ctor(Mono.Security.Interface.MonoTlsProvider provider, Mono.Security.Interface.MonoTlsSettings settings, bool cloneSettings, Mono.Net.Security.MonoTlsStream stream, Mono.Net.Security.ServerCertValidationCallbackWrapper callbackWrapper);
    // 0x0600015F  slot 65535  RVA 0x03908074
    private static System.Security.Cryptography.X509Certificates.X509Certificate DefaultSelectionCallback(string targetHost, System.Security.Cryptography.X509Certificates.X509CertificateCollection localCertificates, System.Security.Cryptography.X509Certificates.X509Certificate remoteCertificate, string[] acceptableIssuers);
    // 0x06000160  slot 5  RVA 0x039080C0
    public virtual sealed Mono.Security.Interface.MonoTlsSettings get_Settings();
    // 0x06000161  slot 6  RVA 0x039080C8
    public virtual sealed bool SelectClientCertificate(string targetHost, System.Security.Cryptography.X509Certificates.X509CertificateCollection localCertificates, System.Security.Cryptography.X509Certificates.X509Certificate remoteCertificate, string[] acceptableIssuers, System.Security.Cryptography.X509Certificates.X509Certificate clientCertificate);
    // 0x06000162  slot 4  RVA 0x03908108
    public virtual sealed Mono.Security.Interface.ValidationResult ValidateCertificate(string host, bool serverMode, System.Security.Cryptography.X509Certificates.X509Certificate leaf, System.Security.Cryptography.X509Certificates.X509Chain chain);
    // 0x06000163  slot 65535  RVA 0x039081F0
    private Mono.Security.Interface.ValidationResult ValidateChain(string host, bool server, System.Security.Cryptography.X509Certificates.X509Certificate leaf, System.Security.Cryptography.X509Certificates.X509Chain chain, System.Security.Cryptography.X509Certificates.X509CertificateCollection certs, System.Net.Security.SslPolicyErrors errors);
    // 0x06000164  slot 65535  RVA 0x039082D4
    private Mono.Security.Interface.ValidationResult ValidateChain(string host, bool server, System.Security.Cryptography.X509Certificates.X509Certificate leaf, System.Security.Cryptography.X509Certificates.X509Chain chain, System.Security.Cryptography.X509Certificates.X509CertificateCollection certs, System.Net.Security.SslPolicyErrors errors);
    // 0x17000028
    public T Settings { get; set; }
  }
}

  // token 0x0200005F
  private sealed enum OperationType
  {
    // 0x040000E4
    int value__;
    // 0x040000E5
    OperationType Read;
    // 0x040000E6
    OperationType Write;
    // 0x040000E7
    OperationType Shutdown;
  }

  // token 0x02000060
  private sealed struct <ProcessAuthentication>d__47
  {
    // 0x040000E8
    int <>1__state;
    // 0x040000E9
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder <>t__builder;
    // 0x040000EA
    bool serverMode;
    // 0x040000EB
    System.Security.Cryptography.X509Certificates.X509Certificate serverCertificate;
    // 0x040000EC
    string targetHost;
    // 0x040000ED
    Mono.Net.Security.MobileAuthenticatedStream <>4__this;
    // 0x040000EE
    bool runSynchronously;
    // 0x040000EF
    System.Security.Authentication.SslProtocols enabledProtocols;
    // 0x040000F0
    System.Security.Cryptography.X509Certificates.X509CertificateCollection clientCertificates;
    // 0x040000F1
    bool clientCertRequired;
    // 0x040000F2
    ConfiguredTaskAwaiter<Mono.Net.Security.AsyncProtocolResult> <>u__1;
    // 0x06000195  slot 4  RVA 0x021A272C
    private virtual sealed void MoveNext();
    // 0x06000196  slot 5  RVA 0x021A30E0
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x02000061
  private sealed struct <StartOperation>d__58
  {
    // 0x040000F3
    int <>1__state;
    // 0x040000F4
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder<int> <>t__builder;
    // 0x040000F5
    Mono.Net.Security.MobileAuthenticatedStream <>4__this;
    // 0x040000F6
    OperationType type;
    // 0x040000F7
    Mono.Net.Security.AsyncProtocolRequest asyncRequest;
    // 0x040000F8
    System.Threading.CancellationToken cancellationToken;
    // 0x040000F9
    ConfiguredTaskAwaiter<Mono.Net.Security.AsyncProtocolResult> <>u__1;
    // 0x06000197  slot 4  RVA 0x021A30EC
    private virtual sealed void MoveNext();
    // 0x06000198  slot 5  RVA 0x021A38D0
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x02000062
  private sealed class <>c__DisplayClass66_0
  {
    // 0x040000FA
    Mono.Net.Security.MobileAuthenticatedStream <>4__this;
    // 0x040000FB
    int len;
    // 0x06000199  slot 65535  RVA 0x021A1F18
    public void .ctor();
    // 0x0600019A  slot 65535  RVA 0x021A1F20
    internal int <InnerRead>b__0();
  }

  // token 0x02000063
  private sealed struct <InnerRead>d__66
  {
    // 0x040000FC
    int <>1__state;
    // 0x040000FD
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder<int> <>t__builder;
    // 0x040000FE
    Mono.Net.Security.MobileAuthenticatedStream <>4__this;
    // 0x040000FF
    System.Threading.CancellationToken cancellationToken;
    // 0x04000100
    int requestedSize;
    // 0x04000101
    bool sync;
    // 0x04000102
    ConfiguredTaskAwaiter<int> <>u__1;
    // 0x0600019B  slot 4  RVA 0x021A1F88
    private virtual sealed void MoveNext();
    // 0x0600019C  slot 5  RVA 0x021A241C
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x02000064
  private sealed struct <InnerWrite>d__67
  {
    // 0x04000103
    int <>1__state;
    // 0x04000104
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder <>t__builder;
    // 0x04000105
    System.Threading.CancellationToken cancellationToken;
    // 0x04000106
    Mono.Net.Security.MobileAuthenticatedStream <>4__this;
    // 0x04000107
    bool sync;
    // 0x04000108
    ConfiguredTaskAwaiter <>u__1;
    // 0x0600019D  slot 4  RVA 0x021A2478
    private virtual sealed void MoveNext();
    // 0x0600019E  slot 5  RVA 0x021A2720
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

namespace Mono.Net.Security
{
  // token 0x0200005E
  internal interface MobileAuthenticatedStream : System.Net.Security.AuthenticatedStream
  {
    // 0x040000D4
    Mono.Net.Security.MobileTlsContext xobileTlsContext;
    // 0x040000D5
    System.Runtime.ExceptionServices.ExceptionDispatchInfo lastException;
    // 0x040000D6
    Mono.Net.Security.AsyncProtocolRequest asyncHandshakeRequest;
    // 0x040000D7
    Mono.Net.Security.AsyncProtocolRequest asyncReadRequest;
    // 0x040000D8
    Mono.Net.Security.AsyncProtocolRequest asyncWriteRequest;
    // 0x040000D9
    Mono.Net.Security.BufferOffsetSize2 readBuffer;
    // 0x040000DA
    Mono.Net.Security.BufferOffsetSize2 writeBuffer;
    // 0x040000DB
    object ioLock;
    // 0x040000DC
    int closeRequested;
    // 0x040000DD
    bool shutdown;
    // 0x040000DE
    int uniqueNameInteger;
    // 0x040000DF
    System.Net.Security.SslStream <SslStream>k__BackingField;
    // 0x040000E0
    Mono.Security.Interface.MonoTlsSettings <Settings>k__BackingField;
    // 0x040000E1
    Mono.Security.Interface.MonoTlsProvider <Provider>k__BackingField;
    // 0x040000E2
    int nextId;
    // 0x040000E3
    int ID;
    // 0x06000165  slot 65535  RVA 0x03030AF0
    public void .ctor(System.IO.Stream innerStream, bool leaveInnerStreamOpen, System.Net.Security.SslStream owner, Mono.Security.Interface.MonoTlsSettings settings, Mono.Security.Interface.MonoTlsProvider provider);
    // 0x06000166  slot 65535  RVA 0x03030C24
    public Mono.Security.Interface.MonoTlsSettings get_Settings();
    // 0x06000167  slot 56  RVA 0x03030C2C
    public virtual sealed Mono.Security.Interface.MonoTlsProvider get_Provider();
    // 0x06000168  slot 65535  RVA 0x03030C34
    internal void CheckThrow(bool authSuccessCheck, bool shutdownCheck);
    // 0x06000169  slot 65535  RVA 0x03030D00
    internal static System.Exception GetSSPIException(System.Exception e);
    // 0x0600016A  slot 65535  RVA 0x03030E60
    internal static System.Exception GetIOException(System.Exception e, string message);
    // 0x0600016B  slot 65535  RVA 0x03030FB8
    internal System.Runtime.ExceptionServices.ExceptionDispatchInfo SetException(System.Exception e);
    // 0x0600016C  slot 35  RVA 0x03030FFC
    public virtual sealed void AuthenticateAsClient(string targetHost, System.Security.Cryptography.X509Certificates.X509CertificateCollection clientCertificates, System.Security.Authentication.SslProtocols enabledSslProtocols, bool checkCertificateRevocation);
    // 0x0600016D  slot 36  RVA 0x030311AC
    public virtual sealed void AuthenticateAsServer(System.Security.Cryptography.X509Certificates.X509Certificate serverCertificate, bool clientCertificateRequired, System.Security.Authentication.SslProtocols enabledSslProtocols, bool checkCertificateRevocation);
    // 0x0600016E  slot 37  RVA 0x0303124C
    public virtual sealed System.Threading.Tasks.Task AuthenticateAsClientAsync(string targetHost, System.Security.Cryptography.X509Certificates.X509CertificateCollection clientCertificates, System.Security.Authentication.SslProtocols enabledSslProtocols, bool checkCertificateRevocation);
    // 0x0600016F  slot 51  RVA 0x03031284
    public virtual sealed System.Net.Security.AuthenticatedStream get_AuthenticatedStream();
    // 0x06000170  slot 65535  RVA 0x03031040
    private System.Threading.Tasks.Task ProcessAuthentication(bool runSynchronously, bool serverMode, string targetHost, System.Security.Authentication.SslProtocols enabledProtocols, System.Security.Cryptography.X509Certificates.X509Certificate serverCertificate, System.Security.Cryptography.X509Certificates.X509CertificateCollection clientCertificates, bool clientCertRequired);
    // 0x06000171  slot 57  no body
    protected virtual Mono.Net.Security.MobileTlsContext CreateContext(bool serverMode, string targetHost, System.Security.Authentication.SslProtocols enabledProtocols, System.Security.Cryptography.X509Certificates.X509Certificate serverCertificate, System.Security.Cryptography.X509Certificates.X509CertificateCollection clientCertificates, bool askForClientCert);
    // 0x06000172  slot 22  RVA 0x03031288
    public virtual System.IAsyncResult BeginRead(byte[] buffer, int offset, int count, System.AsyncCallback asyncCallback, object asyncState);
    // 0x06000173  slot 23  RVA 0x030314C8
    public virtual int EndRead(System.IAsyncResult asyncResult);
    // 0x06000174  slot 25  RVA 0x03031514
    public virtual System.IAsyncResult BeginWrite(byte[] buffer, int offset, int count, System.AsyncCallback asyncCallback, object asyncState);
    // 0x06000175  slot 26  RVA 0x03031600
    public virtual void EndWrite(System.IAsyncResult asyncResult);
    // 0x06000176  slot 30  RVA 0x0303160C
    public virtual int Read(byte[] buffer, int offset, int count);
    // 0x06000177  slot 32  RVA 0x030316FC
    public virtual void Write(byte[] buffer, int offset, int count);
    // 0x06000178  slot 24  RVA 0x030317D8
    public virtual System.Threading.Tasks.Task<int> ReadAsync(byte[] buffer, int offset, int count, System.Threading.CancellationToken cancellationToken);
    // 0x06000179  slot 27  RVA 0x03031874
    public virtual System.Threading.Tasks.Task WriteAsync(byte[] buffer, int offset, int count, System.Threading.CancellationToken cancellationToken);
    // 0x0600017A  slot 65535  RVA 0x03031374
    private System.Threading.Tasks.Task<int> StartOperation(OperationType type, Mono.Net.Security.AsyncProtocolRequest asyncRequest, System.Threading.CancellationToken cancellationToken);
    // 0x0600017B  slot 65535  RVA 0x03031910
    internal int InternalRead(byte[] buffer, int offset, int size, bool outWantMore);
    // 0x0600017C  slot 65535  RVA 0x03031A4C
    private System.ValueTuple<int, bool> InternalRead(Mono.Net.Security.AsyncProtocolRequest asyncRequest, Mono.Net.Security.BufferOffsetSize internalBuffer, byte[] buffer, int offset, int size);
    // 0x0600017D  slot 65535  RVA 0x03031BDC
    internal bool InternalWrite(byte[] buffer, int offset, int size);
    // 0x0600017E  slot 65535  RVA 0x03031D04
    private bool InternalWrite(Mono.Net.Security.AsyncProtocolRequest asyncRequest, Mono.Net.Security.BufferOffsetSize2 internalBuffer, byte[] buffer, int offset, int size);
    // 0x0600017F  slot 65535  RVA 0x03031E08
    internal System.Threading.Tasks.Task<int> InnerRead(bool sync, int requestedSize, System.Threading.CancellationToken cancellationToken);
    // 0x06000180  slot 65535  RVA 0x03031F64
    internal System.Threading.Tasks.Task InnerWrite(bool sync, System.Threading.CancellationToken cancellationToken);
    // 0x06000181  slot 65535  RVA 0x03032090
    internal Mono.Net.Security.AsyncOperationStatus ProcessHandshake(Mono.Net.Security.AsyncOperationStatus status);
    // 0x06000182  slot 65535  RVA 0x03032288
    internal System.ValueTuple<int, bool> ProcessRead(Mono.Net.Security.BufferOffsetSize userBuffer);
    // 0x06000183  slot 65535  RVA 0x0303239C
    internal System.ValueTuple<int, bool> ProcessWrite(Mono.Net.Security.BufferOffsetSize userBuffer);
    // 0x06000184  slot 34  RVA 0x030324B0
    public virtual bool get_IsAuthenticated();
    // 0x06000185  slot 19  RVA 0x030325A0
    protected virtual void Dispose(bool disposing);
    // 0x06000186  slot 20  RVA 0x030327B8
    public virtual void Flush();
    // 0x06000187  slot 55  RVA 0x030327DC
    public virtual sealed System.Security.Cryptography.X509Certificates.X509Certificate get_InternalLocalCertificate();
    // 0x06000188  slot 28  RVA 0x030328E8
    public virtual long Seek(long offset, System.IO.SeekOrigin origin);
    // 0x06000189  slot 29  RVA 0x03032928
    public virtual void SetLength(long value);
    // 0x0600018A  slot 7  RVA 0x0303294C
    public virtual bool get_CanRead();
    // 0x0600018B  slot 9  RVA 0x030329A0
    public virtual bool get_CanWrite();
    // 0x0600018C  slot 8  RVA 0x03032A08
    public virtual bool get_CanSeek();
    // 0x0600018D  slot 10  RVA 0x03032A10
    public virtual long get_Length();
    // 0x0600018E  slot 11  RVA 0x03032A30
    public virtual long get_Position();
    // 0x0600018F  slot 12  RVA 0x03032A50
    public virtual void set_Position(long value);
    // 0x06000190  slot 13  RVA 0x03032A90
    public virtual int get_ReadTimeout();
    // 0x06000191  slot 14  RVA 0x03032AB4
    public virtual void set_ReadTimeout(int value);
    // 0x06000192  slot 15  RVA 0x03032AD8
    public virtual int get_WriteTimeout();
    // 0x06000193  slot 65535  RVA 0x03032AFC
    private static void .cctor();
    // 0x06000194  slot 65535  RVA 0x03032B4C
    private void <InnerWrite>b__67_0();
    // 0x17000029
    public T Settings { get; set; }
    // 0x1700002A
    public T Provider { get; set; }
    // 0x1700002B
    public T AuthenticatedStream { get; set; }
    // 0x1700002C
    public FieldType IsAuthenticated { get; set; }
    // 0x1700002D
    public T InternalLocalCertificate { get; set; }
    // 0x1700002E
    public T CanRead { get; set; }
    // 0x1700002F
    public T CanWrite { get; set; }
    // 0x17000030
    public T CanSeek { get; set; }
    // 0x17000031
    public T Length { get; set; }
    // 0x17000032
    public T Position { get; set; }
    // 0x17000033
    public T ReadTimeout { get; set; }
    // 0x17000034
    public T WriteTimeout { get; set; }
  }
}

namespace Mono.Net.Security
{
  // token 0x02000065
  internal interface MobileTlsContext
  {
    // 0x04000109
    Mono.Net.Security.MobileAuthenticatedStream parent;
    // 0x0400010A
    bool serverMode;
    // 0x0400010B
    string targetHost;
    // 0x0400010C
    string serverName;
    // 0x0400010D
    System.Security.Authentication.SslProtocols enabledProtocols;
    // 0x0400010E
    System.Security.Cryptography.X509Certificates.X509Certificate serverCertificate;
    // 0x0400010F
    System.Security.Cryptography.X509Certificates.X509CertificateCollection clientCertificates;
    // 0x04000110
    bool askForClientCert;
    // 0x04000111
    Mono.Security.Interface.ICertificateValidator2 certificateValidator;
    // 0x0600019F  slot 65535  RVA 0x03032B84
    public void .ctor(Mono.Net.Security.MobileAuthenticatedStream parent, bool serverMode, string targetHost, System.Security.Authentication.SslProtocols enabledProtocols, System.Security.Cryptography.X509Certificates.X509Certificate serverCertificate, System.Security.Cryptography.X509Certificates.X509CertificateCollection clientCertificates, bool askForClientCert);
    // 0x060001A0  slot 65535  RVA 0x03032CB0
    internal Mono.Net.Security.MobileAuthenticatedStream get_Parent();
    // 0x060001A1  slot 65535  RVA 0x03032CB8
    public Mono.Security.Interface.MonoTlsSettings get_Settings();
    // 0x060001A2  slot 5  no body
    public virtual bool get_IsAuthenticated();
    // 0x060001A3  slot 65535  RVA 0x03032CD4
    public bool get_IsServer();
    // 0x060001A4  slot 65535  RVA 0x03032CDC
    protected string get_TargetHost();
    // 0x060001A5  slot 65535  RVA 0x03032CE4
    protected string get_ServerName();
    // 0x060001A6  slot 65535  RVA 0x03032CEC
    protected System.Security.Cryptography.X509Certificates.X509CertificateCollection get_ClientCertificates();
    // 0x060001A7  slot 6  no body
    public virtual void StartHandshake();
    // 0x060001A8  slot 7  no body
    public virtual bool ProcessHandshake();
    // 0x060001A9  slot 8  no body
    public virtual void FinishHandshake();
    // 0x060001AA  slot 65535  RVA 0x03032CF4
    internal System.Security.Cryptography.X509Certificates.X509Certificate get_LocalServerCertificate();
    // 0x060001AB  slot 9  no body
    internal abstract System.Security.Cryptography.X509Certificates.X509Certificate get_LocalClientCertificate();
    // 0x060001AC  slot 10  no body
    public virtual System.ValueTuple<int, bool> Read(byte[] buffer, int offset, int count);
    // 0x060001AD  slot 11  no body
    public virtual System.ValueTuple<int, bool> Write(byte[] buffer, int offset, int count);
    // 0x060001AE  slot 12  no body
    public virtual void Shutdown();
    // 0x060001AF  slot 65535  RVA 0x03032CFC
    protected bool ValidateCertificate(System.Security.Cryptography.X509Certificates.X509Certificate leaf, System.Security.Cryptography.X509Certificates.X509Chain chain);
    // 0x060001B0  slot 65535  RVA 0x03032E00
    protected System.Security.Cryptography.X509Certificates.X509Certificate SelectClientCertificate(System.Security.Cryptography.X509Certificates.X509Certificate serverCertificate, string[] acceptableIssuers);
    // 0x060001B1  slot 4  RVA 0x0303273C
    public virtual sealed void Dispose();
    // 0x060001B2  slot 13  RVA 0x03032F7C
    protected virtual void Dispose(bool disposing);
    // 0x060001B3  slot 1  RVA 0x03032F80
    protected virtual void Finalize();
    // 0x17000035
    public T Parent { get; set; }
    // 0x17000036
    public T Settings { get; set; }
    // 0x17000037
    public T IsAuthenticated { get; set; }
    // 0x17000038
    public T IsServer { get; set; }
    // 0x17000039
    public T TargetHost { get; set; }
    // 0x1700003A
    public T ServerName { get; set; }
    // 0x1700003B
    public T ClientCertificates { get; set; }
    // 0x1700003C
    public T LocalServerCertificate { get; set; }
    // 0x1700003D
    public TProcessor LocalClientCertificate { get; set; }
  }
}

namespace Mono.Net.Security
{
  // token 0x02000066
  internal sealed interface MonoTlsProviderFactory
  {
    // 0x04000112
    object locker;
    // 0x04000113
    bool initialized;
    // 0x04000114
    Mono.Security.Interface.MonoTlsProvider defaultProvider;
    // 0x04000115
    System.Collections.Generic.Dictionary<string, System.Tuple<System.Guid, string>> providerRegistration;
    // 0x04000116
    System.Collections.Generic.Dictionary<System.Guid, Mono.Security.Interface.MonoTlsProvider> providerCache;
    // 0x04000117
    System.Guid UnityTlsId;
    // 0x04000118
    System.Guid AppleTlsId;
    // 0x04000119
    System.Guid BtlsId;
    // 0x0400011A
    System.Guid LegacyId;
    // 0x060001B4  slot 65535  RVA 0x030340D8
    internal static Mono.Security.Interface.MonoTlsProvider GetProviderInternal();
    // 0x060001B5  slot 65535  RVA 0x0303420C
    internal static void InitializeInternal();
    // 0x060001B6  slot 65535  RVA 0x03034B2C
    private static Mono.Security.Interface.MonoTlsProvider LookupProvider(string name, bool throwOnError);
    // 0x060001B7  slot 65535  RVA 0x030345DC
    private static void InitializeProviderRegistration();
    // 0x060001B8  slot 65535  RVA 0x03034A7C
    private static Mono.Security.Interface.MonoTlsProvider CreateDefaultProviderImpl();
    // 0x060001B9  slot 65535  RVA 0x030350D8
    internal static Mono.Security.Interface.MonoTlsProvider GetProvider();
    // 0x060001BA  slot 65535  RVA 0x03035180
    private static void .cctor();
  }
}

  // token 0x02000068
  private sealed struct <CreateStream>d__17
  {
    // 0x04000122
    int <>1__state;
    // 0x04000123
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.IO.Stream> <>t__builder;
    // 0x04000124
    Mono.Net.Security.MonoTlsStream <>4__this;
    // 0x04000125
    System.Net.Sockets.Socket <socket>5__1;
    // 0x04000126
    System.Net.WebConnectionTunnel tunnel;
    // 0x04000127
    System.Threading.CancellationToken cancellationToken;
    // 0x04000128
    ConfiguredTaskAwaiter <>u__1;
    // 0x060001C1  slot 4  RVA 0x021A39BC
    private virtual sealed void MoveNext();
    // 0x060001C2  slot 5  RVA 0x021A4368
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

namespace Mono.Net.Security
{
  // token 0x02000067
  internal class MonoTlsStream
  {
    // 0x0400011B
    Mono.Security.Interface.MonoTlsProvider provider;
    // 0x0400011C
    System.Net.Sockets.NetworkStream networkStream;
    // 0x0400011D
    System.Net.HttpWebRequest request;
    // 0x0400011E
    Mono.Security.Interface.MonoTlsSettings settings;
    // 0x0400011F
    Mono.Security.Interface.IMonoSslStream sslStream;
    // 0x04000120
    System.Net.WebExceptionStatus status;
    // 0x04000121
    bool <CertificateValidationFailed>k__BackingField;
    // 0x060001BB  slot 65535  RVA 0x030352DC
    internal System.Net.HttpWebRequest get_Request();
    // 0x060001BC  slot 65535  RVA 0x030352E4
    internal System.Net.WebExceptionStatus get_ExceptionStatus();
    // 0x060001BD  slot 65535  RVA 0x030352EC
    internal bool get_CertificateValidationFailed();
    // 0x060001BE  slot 65535  RVA 0x030352F4
    internal void set_CertificateValidationFailed(bool value);
    // 0x060001BF  slot 65535  RVA 0x03035300
    public void .ctor(System.Net.HttpWebRequest request, System.Net.Sockets.NetworkStream networkStream);
    // 0x060001C0  slot 65535  RVA 0x030353B4
    internal System.Threading.Tasks.Task<System.IO.Stream> CreateStream(System.Net.WebConnectionTunnel tunnel, System.Threading.CancellationToken cancellationToken);
    // 0x1700003E
    public T Request { get; set; }
    // 0x1700003F
    public T ExceptionStatus { get; set; }
    // 0x17000040
    public T CertificateValidationFailed { get; set; }
  }
}

namespace Mono.Net.Security
{
  // token 0x02000069
  internal sealed interface NoReflectionHelper
  {
    // 0x060001C3  slot 65535  RVA 0x0303BE28
    internal static object GetInternalValidator(object provider, object settings);
    // 0x060001C4  slot 65535  RVA 0x0303BEEC
    internal static object GetProvider();
  }
}

namespace Mono.Net.Security
{
  // token 0x0200006A
  internal sealed interface SystemCertificateValidator
  {
    // 0x04000129
    bool is_macosx;
    // 0x0400012A
    System.Security.Cryptography.X509Certificates.X509KeyUsageFlags s_flags;
    // 0x060001C5  slot 65535  RVA 0x02FD6174
    private static void .cctor();
    // 0x060001C6  slot 65535  RVA 0x02FD6218
    public static System.Security.Cryptography.X509Certificates.X509Chain CreateX509Chain(System.Security.Cryptography.X509Certificates.X509CertificateCollection certs);
    // 0x060001C7  slot 65535  RVA 0x02FD6310
    internal static bool NeedsChain(Mono.Security.Interface.MonoTlsSettings settings);
  }
}

  // token 0x0200006C
  private sealed class <>c__DisplayClass0_0
  {
    // 0x0400012B
    System.Net.Security.RemoteCertificateValidationCallback callback;
    // 0x060001CC  slot 65535  RVA 0x02199EBC
    public void .ctor();
    // 0x060001CD  slot 65535  RVA 0x02199EC4
    internal bool <PublicToMono>b__0(string h, System.Security.Cryptography.X509Certificates.X509Certificate c, System.Security.Cryptography.X509Certificates.X509Chain ch, Mono.Security.Interface.MonoSslPolicyErrors e);
  }

  // token 0x0200006D
  private sealed class <>c__DisplayClass1_0
  {
    // 0x0400012C
    System.Net.Security.LocalCertificateSelectionCallback callback;
    // 0x060001CE  slot 65535  RVA 0x02199EE0
    public void .ctor();
    // 0x060001CF  slot 65535  RVA 0x02199EE8
    internal System.Security.Cryptography.X509Certificates.X509Certificate <PublicToMono>b__0(string t, System.Security.Cryptography.X509Certificates.X509CertificateCollection lc, System.Security.Cryptography.X509Certificates.X509Certificate rc, string[] ai);
  }

  // token 0x0200006E
  private sealed class <>c__DisplayClass5_0
  {
    // 0x0400012D
    Mono.Security.Interface.MonoRemoteCertificateValidationCallback callback;
    // 0x060001D0  slot 65535  RVA 0x02199F18
    public void .ctor();
    // 0x060001D1  slot 65535  RVA 0x02199F20
    internal bool <MonoToPublic>b__0(object t, System.Security.Cryptography.X509Certificates.X509Certificate c, System.Security.Cryptography.X509Certificates.X509Chain ch, System.Net.Security.SslPolicyErrors e);
  }

  // token 0x0200006F
  private sealed class <>c__DisplayClass8_0
  {
    // 0x0400012E
    Mono.Security.Interface.MonoLocalCertificateSelectionCallback callback;
    // 0x060001D2  slot 65535  RVA 0x02199F40
    public void .ctor();
    // 0x060001D3  slot 65535  RVA 0x02199F48
    internal System.Security.Cryptography.X509Certificates.X509Certificate <MonoToInternal>b__0(string t, System.Security.Cryptography.X509Certificates.X509CertificateCollection lc, System.Security.Cryptography.X509Certificates.X509Certificate rc, string[] ai);
  }

namespace Mono.Net.Security.Private
{
  // token 0x0200006B
  internal sealed interface CallbackHelpers
  {
    // 0x060001C8  slot 65535  RVA 0x03906324
    internal static Mono.Security.Interface.MonoRemoteCertificateValidationCallback PublicToMono(System.Net.Security.RemoteCertificateValidationCallback callback);
    // 0x060001C9  slot 65535  RVA 0x039063D4
    internal static Mono.Security.Interface.MonoLocalCertificateSelectionCallback PublicToMono(System.Net.Security.LocalCertificateSelectionCallback callback);
    // 0x060001CA  slot 65535  RVA 0x03906484
    internal static System.Net.Security.RemoteCertificateValidationCallback MonoToPublic(Mono.Security.Interface.MonoRemoteCertificateValidationCallback callback);
    // 0x060001CB  slot 65535  RVA 0x03906534
    internal static System.Net.Security.LocalCertSelectionCallback MonoToInternal(Mono.Security.Interface.MonoLocalCertificateSelectionCallback callback);
  }
}

namespace Mono.Http
{
  // token 0x02000070
  internal class NtlmSession
  {
    // 0x0400012F
    Mono.Security.Protocol.Ntlm.MessageBase message;
    // 0x060001D4  slot 65535  RVA 0x0303D934
    public void .ctor();
    // 0x060001D5  slot 65535  RVA 0x0303D22C
    public System.Net.Authorization Authenticate(string challenge, System.Net.WebRequest webRequest, System.Net.ICredentials credentials);
  }
}

  // token 0x02000072
  private sealed class <>c
  {
    // 0x04000131
    <>c <>9;
    // 0x04000132
    CreateValueCallback<System.Net.HttpWebRequest, Mono.Http.NtlmSession> <>9__1_0;
    // 0x060001DB  slot 65535  RVA 0x021A6214
    private static void .cctor();
    // 0x060001DC  slot 65535  RVA 0x021A6274
    public void .ctor();
    // 0x060001DD  slot 65535  RVA 0x021A627C
    internal Mono.Http.NtlmSession <Authenticate>b__1_0(System.Net.HttpWebRequest x);
  }

namespace Mono.Http
{
  // token 0x02000071
  internal class NtlmClient
  {
    // 0x04000130
    System.Runtime.CompilerServices.ConditionalWeakTable<System.Net.HttpWebRequest, Mono.Http.NtlmSession> cache;
    // 0x060001D6  slot 4  RVA 0x0303CE70
    public virtual sealed System.Net.Authorization Authenticate(string challenge, System.Net.WebRequest webRequest, System.Net.ICredentials credentials);
    // 0x060001D7  slot 5  RVA 0x0303D6BC
    public virtual sealed System.Net.Authorization PreAuthenticate(System.Net.WebRequest webRequest, System.Net.ICredentials credentials);
    // 0x060001D8  slot 6  RVA 0x0303D6C4
    public virtual sealed string get_AuthenticationType();
    // 0x060001D9  slot 65535  RVA 0x0303D708
    public void .ctor();
    // 0x060001DA  slot 65535  RVA 0x0303D710
    private static void .cctor();
    // 0x17000041
    public T AuthenticationType { get; set; }
  }
}

namespace Microsoft.Win32
{
  // token 0x02000073
  internal sealed interface NativeMethods
  {
    // 0x060001DE  slot 65535  RVA 0x03037E08
    public static bool DuplicateHandle(System.Runtime.InteropServices.HandleRef hSourceProcessHandle, System.Runtime.InteropServices.SafeHandle hSourceHandle, System.Runtime.InteropServices.HandleRef hTargetProcess, Microsoft.Win32.SafeHandles.SafeWaitHandle targetHandle, int dwDesiredAccess, bool bInheritHandle, int dwOptions);
    // 0x060001DF  slot 65535  RVA 0x03038028
    public static bool DuplicateHandle(System.Runtime.InteropServices.HandleRef hSourceProcessHandle, System.Runtime.InteropServices.HandleRef hSourceHandle, System.Runtime.InteropServices.HandleRef hTargetProcess, Microsoft.Win32.SafeHandles.SafeProcessHandle targetHandle, int dwDesiredAccess, bool bInheritHandle, int dwOptions);
    // 0x060001E0  slot 65535  RVA 0x03038198
    public static System.IntPtr GetCurrentProcess();
    // 0x060001E1  slot 65535  RVA 0x0303819C
    public static bool GetExitCodeProcess(System.IntPtr processHandle, int exitCode);
    // 0x060001E2  slot 65535  RVA 0x030381A0
    public static bool GetExitCodeProcess(Microsoft.Win32.SafeHandles.SafeProcessHandle processHandle, int exitCode);
    // 0x060001E3  slot 65535  RVA 0x03038288
    public static bool TerminateProcess(System.IntPtr processHandle, int exitCode);
    // 0x060001E4  slot 65535  RVA 0x0303828C
    public static bool TerminateProcess(Microsoft.Win32.SafeHandles.SafeProcessHandle processHandle, int exitCode);
    // 0x060001E5  slot 65535  RVA 0x03038374
    public static int GetCurrentProcessId();
    // 0x060001E6  slot 65535  RVA 0x03038378
    public static bool CloseProcess(System.IntPtr handle);
  }
}

namespace Microsoft.Win32.SafeHandles
{
  // token 0x02000074
  public sealed class SafeProcessHandle : Microsoft.Win32.SafeHandles.SafeHandleZeroOrMinusOneIsInvalid
  {
    // 0x04000133
    Microsoft.Win32.SafeHandles.SafeProcessHandle InvalidHandle;
    // 0x060001E7  slot 65535  RVA 0x02FC5A48
    internal void .ctor(System.IntPtr handle);
    // 0x060001E8  slot 65535  RVA 0x02FC5A78
    public void .ctor(System.IntPtr existingHandle, bool ownsHandle);
    // 0x060001E9  slot 7  RVA 0x02FC5AA8
    protected virtual bool ReleaseHandle();
    // 0x060001EA  slot 65535  RVA 0x02FC5AB4
    private static void .cctor();
  }
}

namespace System
{
  // token 0x02000075
  internal sealed interface StringExtensions
  {
    // 0x060001EB  slot 65535  RVA 0x02FD5708
    internal static string SubstringTrim(string value, int startIndex);
    // 0x060001EC  slot 65535  RVA 0x02FD5724
    internal static string SubstringTrim(string value, int startIndex, int length);
  }
}

namespace System
{
  // token 0x02000076
  public class UriBuilder
  {
    // 0x04000134
    bool _changed;
    // 0x04000135
    string _fragment;
    // 0x04000136
    string _host;
    // 0x04000137
    string _password;
    // 0x04000138
    string _path;
    // 0x04000139
    int _port;
    // 0x0400013A
    string _query;
    // 0x0400013B
    string _scheme;
    // 0x0400013C
    string _schemeDelimiter;
    // 0x0400013D
    System.Uri _uri;
    // 0x0400013E
    string _username;
    // 0x060001ED  slot 65535  RVA 0x027E30A8
    public void .ctor();
    // 0x060001EE  slot 65535  RVA 0x027E31D8
    public void set_Host(string value);
    // 0x060001EF  slot 65535  RVA 0x027E32D0
    public void set_Path(string value);
    // 0x060001F0  slot 65535  RVA 0x027E3398
    public void set_Scheme(string value);
    // 0x060001F1  slot 65535  RVA 0x027E34F0
    public System.Uri get_Uri();
    // 0x060001F2  slot 0  RVA 0x027E3710
    public virtual bool Equals(object rparam);
    // 0x060001F3  slot 2  RVA 0x027E3770
    public virtual int GetHashCode();
    // 0x060001F4  slot 65535  RVA 0x027E3598
    private void SetFieldsFromUri(System.Uri uri);
    // 0x060001F5  slot 3  RVA 0x027E3794
    public virtual string ToString();
    // 0x17000042
    public void Host { get; set; }
    // 0x17000043
    public void Path { get; set; }
    // 0x17000044
    public void Scheme { get; set; }
    // 0x17000045
    public T Uri { get; set; }
  }
}

namespace System
{
  // token 0x02000077
  internal sealed interface SecurityUtils
  {
    // 0x060001F6  slot 65535  RVA 0x02FC67B0
    private static void DemandReflectionAccess(System.Type type);
    // 0x060001F7  slot 65535  RVA 0x02FC67B4
    private static void DemandGrantSet(System.Reflection.Assembly assembly);
    // 0x060001F8  slot 65535  RVA 0x02FC67B8
    private static bool HasReflectionPermission(System.Type type);
    // 0x060001F9  slot 65535  RVA 0x02FC67C0
    internal static object SecureCreateInstance(System.Type type);
    // 0x060001FA  slot 65535  RVA 0x02FC67CC
    internal static object SecureCreateInstance(System.Type type, object[] args, bool allowNonPublic);
    // 0x060001FB  slot 65535  RVA 0x02FC68CC
    internal static object SecureCreateInstance(System.Type type, object[] args);
    // 0x060001FC  slot 65535  RVA 0x02FC68D4
    internal static object SecureConstructorInvoke(System.Type type, System.Type[] argTypes, object[] args, bool allowNonPublic);
    // 0x060001FD  slot 65535  RVA 0x02FC68E0
    internal static object SecureConstructorInvoke(System.Type type, System.Type[] argTypes, object[] args, bool allowNonPublic, System.Reflection.BindingFlags extraFlags);
    // 0x060001FE  slot 65535  RVA 0x02FC6A68
    private static bool GenericArgumentsAreVisible(System.Reflection.MethodInfo method);
    // 0x060001FF  slot 65535  RVA 0x02FC6B14
    internal static object MethodInfoInvoke(System.Reflection.MethodInfo method, object target, object[] args);
  }
}

namespace System
{
  // token 0x02000078
  internal sealed interface IriHelper
  {
    // 0x06000200  slot 65535  RVA 0x03024B4C
    internal static bool CheckIriUnicodeRange(char unicode, bool isQuery);
    // 0x06000201  slot 65535  RVA 0x03024BA4
    internal static bool CheckIriUnicodeRange(char highSurr, char lowSurr, bool surrogatePair, bool isQuery);
    // 0x06000202  slot 65535  RVA 0x030251E8
    internal static bool CheckIsReserved(char ch, System.UriComponents component);
    // 0x06000203  slot 65535  RVA 0x03025348
    internal static string EscapeUnescapeIri(char* pInput, int start, int end, System.UriComponents component);
  }
}

  // token 0x0200007A
  private sealed enum Flags
  {
    // 0x04000163
    ulong value__;
    // 0x04000164
    Flags Zero;
    // 0x04000165
    Flags SchemeNotCanonical;
    // 0x04000166
    Flags UserNotCanonical;
    // 0x04000167
    Flags HostNotCanonical;
    // 0x04000168
    Flags PortNotCanonical;
    // 0x04000169
    Flags PathNotCanonical;
    // 0x0400016A
    Flags QueryNotCanonical;
    // 0x0400016B
    Flags FragmentNotCanonical;
    // 0x0400016C
    Flags CannotDisplayCanonical;
    // 0x0400016D
    Flags E_UserNotCanonical;
    // 0x0400016E
    Flags E_HostNotCanonical;
    // 0x0400016F
    Flags E_PortNotCanonical;
    // 0x04000170
    Flags E_PathNotCanonical;
    // 0x04000171
    Flags E_QueryNotCanonical;
    // 0x04000172
    Flags E_FragmentNotCanonical;
    // 0x04000173
    Flags E_CannotDisplayCanonical;
    // 0x04000174
    Flags ShouldBeCompressed;
    // 0x04000175
    Flags FirstSlashAbsent;
    // 0x04000176
    Flags BackslashInPath;
    // 0x04000177
    Flags IndexMask;
    // 0x04000178
    Flags HostTypeMask;
    // 0x04000179
    Flags HostNotParsed;
    // 0x0400017A
    Flags IPv6HostType;
    // 0x0400017B
    Flags IPv4HostType;
    // 0x0400017C
    Flags DnsHostType;
    // 0x0400017D
    Flags UncHostType;
    // 0x0400017E
    Flags BasicHostType;
    // 0x0400017F
    Flags UnusedHostType;
    // 0x04000180
    Flags UnknownHostType;
    // 0x04000181
    Flags UserEscaped;
    // 0x04000182
    Flags AuthorityFound;
    // 0x04000183
    Flags HasUserInfo;
    // 0x04000184
    Flags LoopbackHost;
    // 0x04000185
    Flags NotDefaultPort;
    // 0x04000186
    Flags UserDrivenParsing;
    // 0x04000187
    Flags CanonicalDnsHost;
    // 0x04000188
    Flags ErrorOrParsingRecursion;
    // 0x04000189
    Flags DosPath;
    // 0x0400018A
    Flags UncPath;
    // 0x0400018B
    Flags ImplicitFile;
    // 0x0400018C
    Flags MinimalUriInfoSet;
    // 0x0400018D
    Flags AllUriInfoSet;
    // 0x0400018E
    Flags IdnHost;
    // 0x0400018F
    Flags HasUnicode;
    // 0x04000190
    Flags HostUnicodeNormalized;
    // 0x04000191
    Flags RestUnicodeNormalized;
    // 0x04000192
    Flags UnicodeHost;
    // 0x04000193
    Flags IntranetUri;
    // 0x04000194
    Flags UseOrigUncdStrOffset;
    // 0x04000195
    Flags UserIriCanonical;
    // 0x04000196
    Flags PathIriCanonical;
    // 0x04000197
    Flags QueryIriCanonical;
    // 0x04000198
    Flags FragmentIriCanonical;
    // 0x04000199
    Flags IriCanonical;
    // 0x0400019A
    Flags CompressedSlashes;
  }

  // token 0x0200007B
  private class UriInfo
  {
    // 0x0400019B
    string Host;
    // 0x0400019C
    string ScopeId;
    // 0x0400019D
    string String;
    // 0x0400019E
    Offset Offset;
    // 0x0400019F
    string DnsSafeHost;
    // 0x040001A0
    MoreInfo MoreInfo;
    // 0x0600027B  slot 65535  RVA 0x02828440
    public void .ctor();
  }

  // token 0x0200007C
  private sealed struct Offset
  {
    // 0x040001A1
    ushort Scheme;
    // 0x040001A2
    ushort User;
    // 0x040001A3
    ushort Host;
    // 0x040001A4
    ushort PortValue;
    // 0x040001A5
    ushort Path;
    // 0x040001A6
    ushort Query;
    // 0x040001A7
    ushort Fragment;
    // 0x040001A8
    ushort End;
  }

  // token 0x0200007D
  private class MoreInfo
  {
    // 0x040001A9
    string Path;
    // 0x040001AA
    string Query;
    // 0x040001AB
    string Fragment;
    // 0x040001AC
    string AbsoluteUri;
    // 0x040001AD
    int Hash;
    // 0x040001AE
    string RemoteUrl;
    // 0x0600027C  slot 65535  RVA 0x02828438
    public void .ctor();
  }

  // token 0x0200007E
  private sealed enum Check
  {
    // 0x040001AF
    int value__;
    // 0x040001B0
    Check None;
    // 0x040001B1
    Check EscapedCanonical;
    // 0x040001B2
    Check DisplayCanonical;
    // 0x040001B3
    Check DotSlashAttn;
    // 0x040001B4
    Check DotSlashEscaped;
    // 0x040001B5
    Check BackslashInPath;
    // 0x040001B6
    Check ReservedFound;
    // 0x040001B7
    Check NotIriCanonical;
    // 0x040001B8
    Check FoundNonAscii;
  }

namespace System
{
  // token 0x02000079
  public class Uri
  {
    // 0x0400013F
    string UriSchemeFile;
    // 0x04000140
    string UriSchemeFtp;
    // 0x04000141
    string UriSchemeGopher;
    // 0x04000142
    string UriSchemeHttp;
    // 0x04000143
    string UriSchemeHttps;
    // 0x04000144
    string UriSchemeWs;
    // 0x04000145
    string UriSchemeWss;
    // 0x04000146
    string UriSchemeMailto;
    // 0x04000147
    string UriSchemeNews;
    // 0x04000148
    string UriSchemeNntp;
    // 0x04000149
    string UriSchemeNetTcp;
    // 0x0400014A
    string UriSchemeNetPipe;
    // 0x0400014B
    string SchemeDelimiter;
    // 0x0400014C
    int c_Max16BitUtf8SequenceLength;
    // 0x0400014D
    int c_MaxUriBufferSize;
    // 0x0400014E
    int c_MaxUriSchemeName;
    // 0x0400014F
    string m_String;
    // 0x04000150
    string m_originalUnicodeString;
    // 0x04000151
    System.UriParser m_Syntax;
    // 0x04000152
    string m_DnsSafeHost;
    // 0x04000153
    Flags m_Flags;
    // 0x04000154
    UriInfo m_Info;
    // 0x04000155
    bool m_iriParsing;
    // 0x04000156
    bool s_ConfigInitialized;
    // 0x04000157
    bool s_ConfigInitializing;
    // 0x04000158
    System.UriIdnScope s_IdnScope;
    // 0x04000159
    bool s_IriParsing;
    // 0x0400015A
    bool useDotNetRelativeOrAbsolute;
    // 0x0400015B
    System.UriKind DotNetRelativeOrAbsolute;
    // 0x0400015C
    bool IsWindowsFileSystem;
    // 0x0400015D
    object s_initLock;
    // 0x0400015E
    System.UriFormat V1ToStringUnescape;
    // 0x0400015F
    char c_DummyChar;
    // 0x04000160
    char c_EOL;
    // 0x04000161
    char[] HexLowerChars;
    // 0x04000162
    char[] _WSchars;
    // 0x06000204  slot 65535  RVA 0x045BD030
    private bool get_IsImplicitFile();
    // 0x06000205  slot 65535  RVA 0x045BD03C
    private bool get_IsUncOrDosPath();
    // 0x06000206  slot 65535  RVA 0x045BD04C
    private bool get_IsDosPath();
    // 0x06000207  slot 65535  RVA 0x045BD058
    private bool get_IsUncPath();
    // 0x06000208  slot 65535  RVA 0x045BD064
    private Flags get_HostType();
    // 0x06000209  slot 65535  RVA 0x045BD070
    private System.UriParser get_Syntax();
    // 0x0600020A  slot 65535  RVA 0x045BD078
    private bool get_IsNotAbsoluteUri();
    // 0x0600020B  slot 65535  RVA 0x045BD088
    internal static bool IriParsingStatic(System.UriParser syntax);
    // 0x0600020C  slot 65535  RVA 0x045BD120
    private bool get_AllowIdn();
    // 0x0600020D  slot 65535  RVA 0x045BD208
    private bool AllowIdnStatic(System.UriParser syntax, Flags flags);
    // 0x0600020E  slot 65535  RVA 0x045BD300
    private bool IsIntranet(string schemeHost);
    // 0x0600020F  slot 65535  RVA 0x045BD308
    internal bool get_UserDrivenParsing();
    // 0x06000210  slot 65535  RVA 0x045BD314
    private void SetUserDrivenParsing();
    // 0x06000211  slot 65535  RVA 0x045BD328
    private ushort get_SecuredPathIndex();
    // 0x06000212  slot 65535  RVA 0x045BD1F8
    private bool NotAny(Flags flags);
    // 0x06000213  slot 65535  RVA 0x045BD388
    private bool InFact(Flags flags);
    // 0x06000214  slot 65535  RVA 0x045BD2F4
    private static bool StaticNotAny(Flags allFlags, Flags checkFlags);
    // 0x06000215  slot 65535  RVA 0x045BD398
    private static bool StaticInFact(Flags allFlags, Flags checkFlags);
    // 0x06000216  slot 65535  RVA 0x045BD3A4
    private UriInfo EnsureUriInfo();
    // 0x06000217  slot 65535  RVA 0x045BD980
    private void EnsureParseRemaining();
    // 0x06000218  slot 65535  RVA 0x045BE5C0
    private void EnsureHostString(bool allowDnsOptimization);
    // 0x06000219  slot 65535  RVA 0x045BEA50
    public void .ctor(string uriString);
    // 0x0600021A  slot 65535  RVA 0x045BECA0
    public void .ctor(string uriString, System.UriKind uriKind);
    // 0x0600021B  slot 65535  RVA 0x045BED30
    public void .ctor(System.Uri baseUri, string relativeUri);
    // 0x0600021C  slot 65535  RVA 0x045BEE0C
    private void CreateUri(System.Uri baseUri, string relativeUri, bool dontEscape);
    // 0x0600021D  slot 65535  RVA 0x045BF624
    public void .ctor(System.Uri baseUri, System.Uri relativeUri);
    // 0x0600021E  slot 65535  RVA 0x045BF850
    private static System.ParsingError GetCombinedString(System.Uri baseUri, string relativeStr, bool dontEscape, string result);
    // 0x0600021F  slot 65535  RVA 0x045C06CC
    private static System.UriFormatException GetException(System.ParsingError err);
    // 0x06000220  slot 65535  RVA 0x045C0868
    protected void .ctor(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext);
    // 0x06000221  slot 4  RVA 0x045C0974
    private virtual sealed void System.Runtime.Serialization.ISerializable.GetObjectData(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext);
    // 0x06000222  slot 65535  RVA 0x045C0978
    protected void GetObjectData(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext);
    // 0x06000223  slot 65535  RVA 0x045C0A60
    public string get_AbsolutePath();
    // 0x06000224  slot 65535  RVA 0x045C0B24
    private string get_PrivateAbsolutePath();
    // 0x06000225  slot 65535  RVA 0x045C0BD8
    public string get_AbsoluteUri();
    // 0x06000226  slot 65535  RVA 0x045C0CE0
    public string get_LocalPath();
    // 0x06000227  slot 65535  RVA 0x045C1388
    public string get_Authority();
    // 0x06000228  slot 65535  RVA 0x045C13F8
    public System.UriHostNameType get_HostNameType();
    // 0x06000229  slot 65535  RVA 0x045C14FC
    public bool get_IsDefaultPort();
    // 0x0600022A  slot 65535  RVA 0x045C15B0
    public bool get_IsFile();
    // 0x0600022B  slot 65535  RVA 0x045C167C
    public bool get_IsLoopback();
    // 0x0600022C  slot 65535  RVA 0x045C1700
    public string get_PathAndQuery();
    // 0x0600022D  slot 65535  RVA 0x045C17CC
    public bool get_IsUnc();
    // 0x0600022E  slot 65535  RVA 0x045C183C
    public string get_Host();
    // 0x0600022F  slot 65535  RVA 0x045C18AC
    private static bool StaticIsFile(System.UriParser syntax);
    // 0x06000230  slot 65535  RVA 0x045C18C8
    private static object get_InitializeLock();
    // 0x06000231  slot 65535  RVA 0x045C19B0
    private static void InitializeUriConfig();
    // 0x06000232  slot 65535  RVA 0x045C0D48
    private string GetLocalPath();
    // 0x06000233  slot 65535  RVA 0x045C2138
    public int get_Port();
    // 0x06000234  slot 65535  RVA 0x045C2208
    public string get_Query();
    // 0x06000235  slot 65535  RVA 0x045C2314
    public string get_Fragment();
    // 0x06000236  slot 65535  RVA 0x045C2420
    public string get_Scheme();
    // 0x06000237  slot 65535  RVA 0x045C248C
    private bool get_OriginalStringSwitched();
    // 0x06000238  slot 65535  RVA 0x045BFBF8
    public string get_OriginalString();
    // 0x06000239  slot 65535  RVA 0x045C24E0
    public string get_DnsSafeHost();
    // 0x0600023A  slot 65535  RVA 0x045C2740
    public string get_IdnHost();
    // 0x0600023B  slot 65535  RVA 0x045BEDFC
    public bool get_IsAbsoluteUri();
    // 0x0600023C  slot 65535  RVA 0x045C2780
    public bool get_UserEscaped();
    // 0x0600023D  slot 65535  RVA 0x045C278C
    public string get_UserInfo();
    // 0x0600023E  slot 65535  RVA 0x045C27FC
    public static System.UriHostNameType CheckHostName(string name);
    // 0x0600023F  slot 65535  RVA 0x045C2A2C
    internal static bool IsGenDelim(char ch);
    // 0x06000240  slot 65535  RVA 0x045C2A78
    public static bool CheckSchemeName(string schemeName);
    // 0x06000241  slot 65535  RVA 0x045C2C80
    public static bool IsHexDigit(char character);
    // 0x06000242  slot 65535  RVA 0x045C2CBC
    public static int FromHex(char digit);
    // 0x06000243  slot 2  RVA 0x045C2D70
    public virtual int GetHashCode();
    // 0x06000244  slot 3  RVA 0x045C2F80
    public virtual string ToString();
    // 0x06000245  slot 65535  RVA 0x045C3270
    public static bool op_Equality(System.Uri uri1, System.Uri uri2);
    // 0x06000246  slot 65535  RVA 0x045BF4AC
    public static bool op_Inequality(System.Uri uri1, System.Uri uri2);
    // 0x06000247  slot 0  RVA 0x045C32A8
    public virtual bool Equals(object comparand);
    // 0x06000248  slot 65535  RVA 0x045C38FC
    internal static string InternalEscapeString(string rawString);
    // 0x06000249  slot 65535  RVA 0x045C39E8
    private static System.ParsingError ParseScheme(string uriString, Flags flags, System.UriParser syntax);
    // 0x0600024A  slot 65535  RVA 0x045C4034
    internal System.UriFormatException ParseMinimal();
    // 0x0600024B  slot 65535  RVA 0x045C40C0
    private System.ParsingError PrivateParseMinimal();
    // 0x0600024C  slot 65535  RVA 0x045C56B8
    private void PrivateParseMinimalIri(string newHost, ushort idx);
    // 0x0600024D  slot 65535  RVA 0x045BD3D4
    private void CreateUriInfo(Flags cF);
    // 0x0600024E  slot 65535  RVA 0x045BE624
    private void CreateHostString();
    // 0x0600024F  slot 65535  RVA 0x045C5C14
    private static string CreateHostStringHelper(string str, ushort idx, ushort end, Flags flags, string scopeId);
    // 0x06000250  slot 65535  RVA 0x045C5798
    private void GetHostViaCustomSyntax();
    // 0x06000251  slot 65535  RVA 0x045C0A5C
    internal string GetParts(System.UriComponents uriParts, System.UriFormat formatAs);
    // 0x06000252  slot 65535  RVA 0x045C6410
    private string GetEscapedParts(System.UriComponents uriParts);
    // 0x06000253  slot 65535  RVA 0x045C2064
    private string GetUnescapedParts(System.UriComponents uriParts, System.UriFormat formatAs);
    // 0x06000254  slot 65535  RVA 0x045C6A9C
    private string ReCreateParts(System.UriComponents parts, ushort nonCanonical, System.UriFormat formatAs);
    // 0x06000255  slot 65535  RVA 0x045C64E8
    private string GetUriPartsFromUserString(System.UriComponents uriParts);
    // 0x06000256  slot 65535  RVA 0x045BD990
    private void ParseRemaining();
    // 0x06000257  slot 65535  RVA 0x045C3AD4
    private static ushort ParseSchemeCheckImplicitFile(char* uriString, ushort length, System.ParsingError err, Flags flags, System.UriParser syntax);
    // 0x06000258  slot 65535  RVA 0x045C80D4
    private static bool CheckKnownSchemes(long* lptr, ushort nChars, System.UriParser syntax);
    // 0x06000259  slot 65535  RVA 0x045BFAB4
    private static System.ParsingError CheckSchemeSyntax(char* ptr, ushort length, System.UriParser syntax);
    // 0x0600025A  slot 65535  RVA 0x045C47DC
    private ushort CheckAuthorityHelper(char* pString, ushort idx, ushort length, System.ParsingError err, Flags flags, System.UriParser syntax, string newHost);
    // 0x0600025B  slot 65535  RVA 0x045C86C0
    private void CheckAuthorityHelperHandleDnsIri(char* pString, ushort start, int end, int startInput, bool iriParsing, bool hasUnicode, System.UriParser syntax, string userInfoString, Flags flags, bool justNormalized, string newHost, System.ParsingError err);
    // 0x0600025C  slot 65535  RVA 0x045C8A44
    private void CheckAuthorityHelperHandleAnyHostIri(char* pString, int startInput, int end, bool iriParsing, bool hasUnicode, System.UriParser syntax, Flags flags, string newHost, System.ParsingError err);
    // 0x0600025D  slot 65535  RVA 0x045C8020
    private void FindEndOfComponent(string input, ushort idx, ushort end, char delim);
    // 0x0600025E  slot 65535  RVA 0x045C8EB0
    private void FindEndOfComponent(char* str, ushort idx, ushort end, char delim);
    // 0x0600025F  slot 65535  RVA 0x045C5E24
    private Check CheckCanonical(char* str, ushort idx, ushort end, char delim);
    // 0x06000260  slot 65535  RVA 0x045C7964
    private char[] GetCanonicalPath(char[] dest, int pos, System.UriFormat formatAs);
    // 0x06000261  slot 65535  RVA 0x045C8F48
    private static void UnescapeOnly(char* pch, int start, int end, char ch1, char ch2, char ch3);
    // 0x06000262  slot 65535  RVA 0x045C1B7C
    private static char[] Compress(char[] dest, ushort start, int destLength, System.UriParser syntax);
    // 0x06000263  slot 65535  RVA 0x045C2EC4
    internal static int CalculateCaseInsensitiveHashCode(string text);
    // 0x06000264  slot 65535  RVA 0x045BFC2C
    private static string CombineUri(System.Uri basePart, string relativePart, System.UriFormat uriFormat);
    // 0x06000265  slot 65535  RVA 0x045C9184
    internal bool get_HasAuthority();
    // 0x06000266  slot 65535  RVA 0x045C479C
    private static bool IsLWS(char ch);
    // 0x06000267  slot 65535  RVA 0x045C2BCC
    private static bool IsAsciiLetter(char character);
    // 0x06000268  slot 65535  RVA 0x045C2BF8
    internal static bool IsAsciiLetterOrDigit(char character);
    // 0x06000269  slot 65535  RVA 0x045C9190
    internal static bool IsBidiControlCharacter(char ch);
    // 0x0600026A  slot 65535  RVA 0x045C8D14
    internal static string StripBidiControlCharacter(char* strToClean, int start, int length);
    // 0x0600026B  slot 65535  RVA 0x045BEAD4
    private void CreateThis(string uri, bool dontEscape, System.UriKind uriKind);
    // 0x0600026C  slot 65535  RVA 0x045C91D8
    private void InitializeUri(System.ParsingError err, System.UriKind uriKind, System.UriFormatException e);
    // 0x0600026D  slot 65535  RVA 0x045C9738
    private bool CheckForConfigLoad(string data);
    // 0x0600026E  slot 65535  RVA 0x045C97EC
    private bool CheckForUnicode(string data);
    // 0x0600026F  slot 65535  RVA 0x045C9920
    private bool CheckForEscapedUnreserved(string data);
    // 0x06000270  slot 65535  RVA 0x045C3828
    public static bool TryCreate(string uriString, System.UriKind uriKind, System.Uri result);
    // 0x06000271  slot 65535  RVA 0x045C6240
    public string GetComponents(System.UriComponents components, System.UriFormat format);
    // 0x06000272  slot 65535  RVA 0x045C9FC0
    public static string UnescapeDataString(string stringToUnescape);
    // 0x06000273  slot 65535  RVA 0x045C8080
    internal string EscapeUnescapeIri(string input, int start, int end, System.UriComponents component);
    // 0x06000274  slot 65535  RVA 0x045CA178
    private void .ctor(Flags flags, System.UriParser uriParser, string uri);
    // 0x06000275  slot 65535  RVA 0x045C9AF8
    internal static System.Uri CreateHelper(string uriString, bool dontEscape, System.UriKind uriKind, System.UriFormatException e);
    // 0x06000276  slot 65535  RVA 0x045BEFAC
    internal static System.Uri ResolveHelper(System.Uri baseUri, System.Uri relativeUri, string newUriString, bool userEscaped, System.UriFormatException e);
    // 0x06000277  slot 65535  RVA 0x045C9D80
    private string GetRelativeSerializationString(System.UriFormat format);
    // 0x06000278  slot 65535  RVA 0x045C3050
    internal string GetComponentsHelper(System.UriComponents uriComponents, System.UriFormat uriFormat);
    // 0x06000279  slot 65535  RVA 0x045BF4F8
    private void CreateThisFromUri(System.Uri otherUri);
    // 0x0600027A  slot 65535  RVA 0x045CA1BC
    private static void .cctor();
    // 0x17000046
    public T IsImplicitFile { get; set; }
    // 0x17000047
    public T IsUncOrDosPath { get; set; }
    // 0x17000048
    public T IsDosPath { get; set; }
    // 0x17000049
    public T IsUncPath { get; set; }
    // 0x1700004A
    public T HostType { get; set; }
    // 0x1700004B
    public T Syntax { get; set; }
    // 0x1700004C
    public T IsNotAbsoluteUri { get; set; }
    // 0x1700004D
    public T AllowIdn { get; set; }
    // 0x1700004E
    public T UserDrivenParsing { get; set; }
    // 0x1700004F
    public ArrayType SecuredPathIndex { get; set; }
    // 0x17000050
    public FieldType AbsolutePath { get; set; }
    // 0x17000051
    public T PrivateAbsolutePath { get; set; }
    // 0x17000052
    public U AbsoluteUri { get; set; }
    // 0x17000053
    public T LocalPath { get; set; }
    // 0x17000054
    public T Authority { get; set; }
    // 0x17000055
    public T HostNameType { get; set; }
    // 0x17000056
    public T IsDefaultPort { get; set; }
    // 0x17000057
    public T IsFile { get; set; }
    // 0x17000058
    public T IsLoopback { get; set; }
    // 0x17000059
    public T PathAndQuery { get; set; }
    // 0x1700005A
    public T IsUnc { get; set; }
    // 0x1700005B
    public T Host { get; set; }
    // 0x1700005C
    public T InitializeLock { get; set; }
    // 0x1700005D
    public T Port { get; set; }
    // 0x1700005E
    public T Query { get; set; }
    // 0x1700005F
    public T Fragment { get; set; }
    // 0x17000060
    public T Scheme { get; set; }
    // 0x17000061
    public T OriginalStringSwitched { get; set; }
    // 0x17000062
    public T OriginalString { get; set; }
    // 0x17000063
    public T DnsSafeHost { get; set; }
    // 0x17000064
    public T IdnHost { get; set; }
    // 0x17000065
    public T IsAbsoluteUri { get; set; }
    // 0x17000066
    public T UserEscaped { get; set; }
    // 0x17000067
    public T UserInfo { get; set; }
    // 0x17000068
    public T HasAuthority { get; set; }
  }
}

namespace System
{
  // token 0x0200007F
  public class UriFormatException : System.FormatException
  {
    // 0x0600027D  slot 65535  RVA 0x027E3DB4
    public void .ctor();
    // 0x0600027E  slot 65535  RVA 0x027E3CA0
    public void .ctor(string textString);
    // 0x0600027F  slot 65535  RVA 0x027E3DBC
    protected void .ctor(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext);
    // 0x06000280  slot 4  RVA 0x027E3DC4
    private virtual sealed void System.Runtime.Serialization.ISerializable.GetObjectData(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext);
  }
}

namespace System
{
  // token 0x02000080
  public sealed enum UriKind
  {
    // 0x040001B9
    int value__;
    // 0x040001BA
    System.UriKind RelativeOrAbsolute;
    // 0x040001BB
    System.UriKind Absolute;
    // 0x040001BC
    System.UriKind Relative;
  }
}

namespace System
{
  // token 0x02000081
  public sealed enum UriComponents
  {
    // 0x040001BD
    int value__;
    // 0x040001BE
    System.UriComponents Scheme;
    // 0x040001BF
    System.UriComponents UserInfo;
    // 0x040001C0
    System.UriComponents Host;
    // 0x040001C1
    System.UriComponents Port;
    // 0x040001C2
    System.UriComponents Path;
    // 0x040001C3
    System.UriComponents Query;
    // 0x040001C4
    System.UriComponents Fragment;
    // 0x040001C5
    System.UriComponents StrongPort;
    // 0x040001C6
    System.UriComponents NormalizedHost;
    // 0x040001C7
    System.UriComponents KeepDelimiter;
    // 0x040001C8
    System.UriComponents SerializationInfoString;
    // 0x040001C9
    System.UriComponents AbsoluteUri;
    // 0x040001CA
    System.UriComponents HostAndPort;
    // 0x040001CB
    System.UriComponents StrongAuthority;
    // 0x040001CC
    System.UriComponents SchemeAndServer;
    // 0x040001CD
    System.UriComponents HttpRequestUrl;
    // 0x040001CE
    System.UriComponents PathAndQuery;
  }
}

namespace System
{
  // token 0x02000082
  public sealed enum UriFormat
  {
    // 0x040001CF
    int value__;
    // 0x040001D0
    System.UriFormat UriEscaped;
    // 0x040001D1
    System.UriFormat Unescaped;
    // 0x040001D2
    System.UriFormat SafeUnescaped;
  }
}

namespace System
{
  // token 0x02000083
  public sealed enum UriIdnScope
  {
    // 0x040001D3
    int value__;
    // 0x040001D4
    System.UriIdnScope None;
    // 0x040001D5
    System.UriIdnScope AllExceptIntranet;
    // 0x040001D6
    System.UriIdnScope All;
  }
}

namespace System
{
  // token 0x02000084
  internal sealed enum ParsingError
  {
    // 0x040001D7
    int value__;
    // 0x040001D8
    System.ParsingError None;
    // 0x040001D9
    System.ParsingError BadFormat;
    // 0x040001DA
    System.ParsingError BadScheme;
    // 0x040001DB
    System.ParsingError BadAuthority;
    // 0x040001DC
    System.ParsingError EmptyUriString;
    // 0x040001DD
    System.ParsingError LastRelativeUriOkErrIndex;
    // 0x040001DE
    System.ParsingError SchemeLimit;
    // 0x040001DF
    System.ParsingError SizeLimit;
    // 0x040001E0
    System.ParsingError MustRootedPath;
    // 0x040001E1
    System.ParsingError BadHostName;
    // 0x040001E2
    System.ParsingError NonEmptyHost;
    // 0x040001E3
    System.ParsingError BadPort;
    // 0x040001E4
    System.ParsingError BadAuthorityTerminator;
    // 0x040001E5
    System.ParsingError CannotCreateRelative;
  }
}

namespace System
{
  // token 0x02000085
  internal sealed enum UnescapeMode
  {
    // 0x040001E6
    int value__;
    // 0x040001E7
    System.UnescapeMode CopyOnly;
    // 0x040001E8
    System.UnescapeMode Escape;
    // 0x040001E9
    System.UnescapeMode Unescape;
    // 0x040001EA
    System.UnescapeMode EscapeUnescape;
    // 0x040001EB
    System.UnescapeMode V1ToStringFlag;
    // 0x040001EC
    System.UnescapeMode UnescapeAll;
    // 0x040001ED
    System.UnescapeMode UnescapeAllOrThrow;
  }
}

namespace System
{
  // token 0x02000086
  internal sealed interface UriHelper
  {
    // 0x040001EE
    char[] HexUpperChars;
    // 0x06000281  slot 65535  RVA 0x027E3DCC
    internal static char[] EscapeString(string input, int start, int end, char[] dest, int destPos, bool isUriString, char force1, char force2, char rsvd);
    // 0x06000282  slot 65535  RVA 0x027E4348
    private static char[] EnsureDestinationSize(char* pStr, char[] dest, int currentInputPos, short charsToAdd, short minReallocateChars, int destPos, int prevInputPos);
    // 0x06000283  slot 65535  RVA 0x027E4880
    internal static char[] UnescapeString(string input, int start, int end, char[] dest, int destPosition, char rsvd1, char rsvd2, char rsvd3, System.UnescapeMode unescapeMode, System.UriParser syntax, bool isQuery);
    // 0x06000284  slot 65535  RVA 0x027E4964
    internal static char[] UnescapeString(char* pStr, int start, int end, char[] dest, int destPosition, char rsvd1, char rsvd2, char rsvd3, System.UnescapeMode unescapeMode, System.UriParser syntax, bool isQuery);
    // 0x06000285  slot 65535  RVA 0x027E53FC
    internal static void MatchUTF8Sequence(char* pDest, char[] dest, int destOffset, char[] unescapedChars, int charCount, byte[] bytes, int byteCount, bool isQuery, bool iriParsing);
    // 0x06000286  slot 65535  RVA 0x027E4470
    internal static void EscapeAsciiChar(char ch, char[] to, int pos);
    // 0x06000287  slot 65535  RVA 0x027E45B0
    internal static char EscapedAscii(char digit, char next);
    // 0x06000288  slot 65535  RVA 0x027E5370
    internal static bool IsNotSafeForUnescape(char ch);
    // 0x06000289  slot 65535  RVA 0x027E4764
    private static bool IsReservedUnreservedOrHash(char c);
    // 0x0600028A  slot 65535  RVA 0x027E4670
    internal static bool IsUnreserved(char c);
    // 0x0600028B  slot 65535  RVA 0x027E5958
    internal static bool Is3986Unreserved(char c);
    // 0x0600028C  slot 65535  RVA 0x027E5A00
    private static void .cctor();
  }
}

namespace System
{
  // token 0x02000087
  public sealed enum UriHostNameType
  {
    // 0x040001EF
    int value__;
    // 0x040001F0
    System.UriHostNameType Unknown;
    // 0x040001F1
    System.UriHostNameType Basic;
    // 0x040001F2
    System.UriHostNameType Dns;
    // 0x040001F3
    System.UriHostNameType IPv4;
    // 0x040001F4
    System.UriHostNameType IPv6;
  }
}

  // token 0x02000089
  private sealed enum UriQuirksVersion
  {
    // 0x0400021F
    int value__;
    // 0x04000220
    UriQuirksVersion V2;
    // 0x04000221
    UriQuirksVersion V3;
  }

  // token 0x0200008A
  private class BuiltInUriParser : System.UriParser
  {
    // 0x060002A2  slot 65535  RVA 0x02828448
    internal void .ctor(string lwrCaseScheme, int defaultPort, System.UriSyntaxFlags syntaxFlags);
  }

namespace System
{
  // token 0x02000088
  public interface UriParser
  {
    // 0x040001F5
    System.UriSyntaxFlags SchemeOnlyFlags;
    // 0x040001F6
    System.Collections.Generic.Dictionary<string, System.UriParser> m_Table;
    // 0x040001F7
    System.Collections.Generic.Dictionary<string, System.UriParser> m_TempTable;
    // 0x040001F8
    System.UriSyntaxFlags m_Flags;
    // 0x040001F9
    System.UriSyntaxFlags m_UpdatableFlags;
    // 0x040001FA
    bool m_UpdatableFlagsUsed;
    // 0x040001FB
    System.UriSyntaxFlags c_UpdatableFlags;
    // 0x040001FC
    int m_Port;
    // 0x040001FD
    string m_Scheme;
    // 0x040001FE
    int NoDefaultPort;
    // 0x040001FF
    int c_InitialTableSize;
    // 0x04000200
    System.UriParser HttpUri;
    // 0x04000201
    System.UriParser HttpsUri;
    // 0x04000202
    System.UriParser WsUri;
    // 0x04000203
    System.UriParser WssUri;
    // 0x04000204
    System.UriParser FtpUri;
    // 0x04000205
    System.UriParser FileUri;
    // 0x04000206
    System.UriParser GopherUri;
    // 0x04000207
    System.UriParser NntpUri;
    // 0x04000208
    System.UriParser NewsUri;
    // 0x04000209
    System.UriParser MailToUri;
    // 0x0400020A
    System.UriParser UuidUri;
    // 0x0400020B
    System.UriParser TelnetUri;
    // 0x0400020C
    System.UriParser LdapUri;
    // 0x0400020D
    System.UriParser NetTcpUri;
    // 0x0400020E
    System.UriParser NetPipeUri;
    // 0x0400020F
    System.UriParser VsMacrosUri;
    // 0x04000210
    UriQuirksVersion s_QuirksVersion;
    // 0x04000211
    int c_MaxCapacity;
    // 0x04000212
    System.UriSyntaxFlags UnknownV1SyntaxFlags;
    // 0x04000213
    System.UriSyntaxFlags HttpSyntaxFlags;
    // 0x04000214
    System.UriSyntaxFlags FtpSyntaxFlags;
    // 0x04000215
    System.UriSyntaxFlags FileSyntaxFlags;
    // 0x04000216
    System.UriSyntaxFlags VsmacrosSyntaxFlags;
    // 0x04000217
    System.UriSyntaxFlags GopherSyntaxFlags;
    // 0x04000218
    System.UriSyntaxFlags NewsSyntaxFlags;
    // 0x04000219
    System.UriSyntaxFlags NntpSyntaxFlags;
    // 0x0400021A
    System.UriSyntaxFlags TelnetSyntaxFlags;
    // 0x0400021B
    System.UriSyntaxFlags LdapSyntaxFlags;
    // 0x0400021C
    System.UriSyntaxFlags MailtoSyntaxFlags;
    // 0x0400021D
    System.UriSyntaxFlags NetPipeSyntaxFlags;
    // 0x0400021E
    System.UriSyntaxFlags NetTcpSyntaxFlags;
    // 0x0600028D  slot 65535  RVA 0x027E5A90
    internal string get_SchemeName();
    // 0x0600028E  slot 65535  RVA 0x027E5A98
    internal int get_DefaultPort();
    // 0x0600028F  slot 4  RVA 0x027E5AA0
    protected virtual System.UriParser OnNewUri();
    // 0x06000290  slot 5  RVA 0x027E5AA4
    protected virtual void InitializeAndValidate(System.Uri uri, System.UriFormatException parsingError);
    // 0x06000291  slot 6  RVA 0x027E5AD8
    protected virtual string Resolve(System.Uri baseUri, System.Uri relativeUri, System.UriFormatException parsingError);
    // 0x06000292  slot 7  RVA 0x027E5CD4
    protected virtual string GetComponents(System.Uri uri, System.UriComponents components, System.UriFormat format);
    // 0x06000293  slot 65535  RVA 0x027E58EC
    internal static bool get_ShouldUseLegacyV2Quirks();
    // 0x06000294  slot 65535  RVA 0x027E5EFC
    private static void .cctor();
    // 0x06000295  slot 65535  RVA 0x027E670C
    internal System.UriSyntaxFlags get_Flags();
    // 0x06000296  slot 65535  RVA 0x027E3DAC
    internal bool NotAny(System.UriSyntaxFlags flags);
    // 0x06000297  slot 65535  RVA 0x027E3D8C
    internal bool InFact(System.UriSyntaxFlags flags);
    // 0x06000298  slot 65535  RVA 0x027E6774
    internal bool IsAllSet(System.UriSyntaxFlags flags);
    // 0x06000299  slot 65535  RVA 0x027E6714
    private bool IsFullMatch(System.UriSyntaxFlags flags, System.UriSyntaxFlags expected);
    // 0x0600029A  slot 65535  RVA 0x027E677C
    internal void .ctor(System.UriSyntaxFlags flags);
    // 0x0600029B  slot 65535  RVA 0x027E67EC
    internal static System.UriParser FindOrFetchAsUnknownV1Syntax(string lwrCaseScheme);
    // 0x0600029C  slot 65535  RVA 0x027E3CA8
    internal static System.UriParser GetSyntax(string lwrCaseScheme);
    // 0x0600029D  slot 65535  RVA 0x027E6AF4
    internal bool get_IsSimple();
    // 0x0600029E  slot 65535  RVA 0x027E6B00
    internal System.UriParser InternalOnNewUri();
    // 0x0600029F  slot 65535  RVA 0x027E6B50
    internal void InternalValidate(System.Uri thisUri, System.UriFormatException parsingError);
    // 0x060002A0  slot 65535  RVA 0x027E6B5C
    internal string InternalResolve(System.Uri thisBaseUri, System.Uri uriLink, System.UriFormatException parsingError);
    // 0x060002A1  slot 65535  RVA 0x027E6B68
    internal string InternalGetComponents(System.Uri thisUri, System.UriComponents uriComponents, System.UriFormat uriFormat);
    // 0x17000069
    public T SchemeName { get; set; }
    // 0x1700006A
    public T DefaultPort { get; set; }
    // 0x1700006B
    public T ShouldUseLegacyV2Quirks { get; set; }
    // 0x1700006C
    public T Flags { get; set; }
    // 0x1700006D
    public ReturnType IsSimple { get; set; }
  }
}

namespace System
{
  // token 0x0200008B
  internal class DomainNameHelper
  {
    // 0x060002A3  slot 65535  RVA 0x032AD0FC
    internal static string ParseCanonicalName(string str, int start, int end, bool loopback);
    // 0x060002A4  slot 65535  RVA 0x032AD2A8
    internal static bool IsValid(char* name, ushort pos, int returnedEnd, bool notCanonical, bool notImplicitFile);
    // 0x060002A5  slot 65535  RVA 0x032AD4D4
    internal static bool IsValidByIri(char* name, ushort pos, int returnedEnd, bool notCanonical, bool notImplicitFile);
    // 0x060002A6  slot 65535  RVA 0x032AD6BC
    internal static string IdnEquivalent(string hostname);
    // 0x060002A7  slot 65535  RVA 0x032AD70C
    internal static string IdnEquivalent(char* hostname, int start, int end, bool allAscii, bool atLeastOneValidIdn);
    // 0x060002A8  slot 65535  RVA 0x032AD9B0
    internal static string IdnEquivalent(char* hostname, int start, int end, bool allAscii, string bidiStrippedHost);
    // 0x060002A9  slot 65535  RVA 0x032ADC04
    private static bool IsIdnAce(string input, int index);
    // 0x060002AA  slot 65535  RVA 0x032ADBB8
    private static bool IsIdnAce(char* input, int index);
    // 0x060002AB  slot 65535  RVA 0x032ADCA0
    internal static string UnicodeEquivalent(string idnHost, char* hostname, int start, int end);
    // 0x060002AC  slot 65535  RVA 0x032ADDC4
    internal static string UnicodeEquivalent(char* hostname, int start, int end, bool allAscii, bool atLeastOneValidIdn);
    // 0x060002AD  slot 65535  RVA 0x032AD424
    private static bool IsASCIILetterOrDigit(char character, bool notCanonical);
    // 0x060002AE  slot 65535  RVA 0x032AD470
    private static bool IsValidDomainLabelCharacter(char character, bool notCanonical);
  }
}

namespace System
{
  // token 0x0200008C
  internal sealed interface IPv4AddressHelper
  {
    // 0x060002AF  slot 65535  RVA 0x03C666A0
    internal static string ParseCanonicalName(string str, int start, int end, bool isLoopback);
    // 0x060002B0  slot 65535  RVA 0x03C669B4
    internal static int ParseHostNumber(string str, int start, int end);
    // 0x060002B1  slot 65535  RVA 0x03C66AA4
    internal static bool IsValid(char* name, int start, int end, bool allowIPv6, bool notImplicitFile, bool unknownScheme);
    // 0x060002B2  slot 65535  RVA 0x03C66AD8
    internal static bool IsValidCanonical(char* name, int start, int end, bool allowIPv6, bool notImplicitFile);
    // 0x060002B3  slot 65535  RVA 0x03C64D20
    internal static long ParseNonCanonical(char* name, int start, int end, bool notImplicitFile);
    // 0x060002B4  slot 65535  RVA 0x03C66924
    private static bool Parse(string name, byte* numbers, int start, int end);
    // 0x060002B5  slot 65535  RVA 0x03C669E8
    private static bool ParseCanonical(string name, byte* numbers, int start, int end);
  }
}

namespace System
{
  // token 0x0200008D
  internal sealed interface IPv6AddressHelper
  {
    // 0x060002B6  slot 65535  RVA 0x03C66D68
    internal static string ParseCanonicalName(string str, int start, bool isLoopback, string scopeId);
    // 0x060002B7  slot 65535  RVA 0x03C66E34
    internal static string CreateCanonicalName(ushort* numbers);
    // 0x060002B8  slot 65535  RVA 0x03C674C0
    private static System.Collections.Generic.KeyValuePair<int, int> FindCompressionRange(ushort* numbers);
    // 0x060002B9  slot 65535  RVA 0x03C67594
    private static bool ShouldHaveIpv4Embedded(ushort* numbers);
    // 0x060002BA  slot 65535  RVA 0x03C67624
    private static bool InternalIsValid(char* name, int start, int end, bool validateStrictAddress);
    // 0x060002BB  slot 65535  RVA 0x03C678F4
    internal static bool IsValid(char* name, int start, int end);
    // 0x060002BC  slot 65535  RVA 0x03C64830
    internal static bool IsValidStrict(char* name, int start, int end);
    // 0x060002BD  slot 65535  RVA 0x03C64838
    internal static bool Parse(string address, ushort* numbers, int start, string scopeId);
  }
}

namespace System
{
  // token 0x0200008E
  internal class UncNameHelper
  {
    // 0x060002BE  slot 65535  RVA 0x045B903C
    internal static string ParseCanonicalName(string str, int start, int end, bool loopback);
    // 0x060002BF  slot 65535  RVA 0x045B9044
    internal static bool IsValid(char* name, ushort start, int returnedEnd, bool notImplicitFile);
  }
}

namespace System
{
  // token 0x0200008F
  internal sealed enum UriSyntaxFlags
  {
    // 0x04000222
    int value__;
    // 0x04000223
    System.UriSyntaxFlags None;
    // 0x04000224
    System.UriSyntaxFlags MustHaveAuthority;
    // 0x04000225
    System.UriSyntaxFlags OptionalAuthority;
    // 0x04000226
    System.UriSyntaxFlags MayHaveUserInfo;
    // 0x04000227
    System.UriSyntaxFlags MayHavePort;
    // 0x04000228
    System.UriSyntaxFlags MayHavePath;
    // 0x04000229
    System.UriSyntaxFlags MayHaveQuery;
    // 0x0400022A
    System.UriSyntaxFlags MayHaveFragment;
    // 0x0400022B
    System.UriSyntaxFlags AllowEmptyHost;
    // 0x0400022C
    System.UriSyntaxFlags AllowUncHost;
    // 0x0400022D
    System.UriSyntaxFlags AllowDnsHost;
    // 0x0400022E
    System.UriSyntaxFlags AllowIPv4Host;
    // 0x0400022F
    System.UriSyntaxFlags AllowIPv6Host;
    // 0x04000230
    System.UriSyntaxFlags AllowAnInternetHost;
    // 0x04000231
    System.UriSyntaxFlags AllowAnyOtherHost;
    // 0x04000232
    System.UriSyntaxFlags FileLikeUri;
    // 0x04000233
    System.UriSyntaxFlags MailToLikeUri;
    // 0x04000234
    System.UriSyntaxFlags V1_UnknownUri;
    // 0x04000235
    System.UriSyntaxFlags SimpleUserSyntax;
    // 0x04000236
    System.UriSyntaxFlags BuiltInSyntax;
    // 0x04000237
    System.UriSyntaxFlags ParserSchemeOnly;
    // 0x04000238
    System.UriSyntaxFlags AllowDOSPath;
    // 0x04000239
    System.UriSyntaxFlags PathIsRooted;
    // 0x0400023A
    System.UriSyntaxFlags ConvertPathSlashes;
    // 0x0400023B
    System.UriSyntaxFlags CompressPath;
    // 0x0400023C
    System.UriSyntaxFlags CanonicalizeAsFilePath;
    // 0x0400023D
    System.UriSyntaxFlags UnEscapeDotsAndSlashes;
    // 0x0400023E
    System.UriSyntaxFlags AllowIdn;
    // 0x0400023F
    System.UriSyntaxFlags AllowIriParsing;
  }
}

namespace System
{
  // token 0x02000090
  internal sealed interface LocalAppContextSwitches
  {
    // 0x04000240
    bool MemberDescriptorEqualsReturnsFalseIfEquivalent;
  }
}

namespace System
{
  // token 0x02000091
  internal sealed enum IOOperation
  {
    // 0x04000241
    int value__;
    // 0x04000242
    System.IOOperation Read;
    // 0x04000243
    System.IOOperation Write;
  }
}

namespace System
{
  // token 0x02000092
  internal sealed class IOAsyncCallback : System.MulticastDelegate
  {
    // 0x060002C0  slot 65535  RVA 0x03C63724
    public void .ctor(object object, System.IntPtr method);
    // 0x060002C1  slot 13  RVA 0x03C63784
    public virtual void Invoke(System.IOAsyncResult ioares);
    // 0x060002C2  slot 14  RVA 0x03C63AFC
    public virtual System.IAsyncResult BeginInvoke(System.IOAsyncResult ioares, System.AsyncCallback callback, object object);
    // 0x060002C3  slot 15  RVA 0x03C63B20
    public virtual void EndInvoke(System.IAsyncResult result);
  }
}

namespace System
{
  // token 0x02000093
  internal interface IOAsyncResult
  {
    // 0x04000244
    System.AsyncCallback async_callback;
    // 0x04000245
    object async_state;
    // 0x04000246
    System.Threading.ManualResetEvent wait_handle;
    // 0x04000247
    bool completed_synchronously;
    // 0x04000248
    bool completed;
    // 0x060002C4  slot 65535  RVA 0x03C63B2C
    protected void .ctor();
    // 0x060002C5  slot 65535  RVA 0x03C63B34
    protected void Init(System.AsyncCallback async_callback, object async_state);
    // 0x060002C6  slot 65535  RVA 0x03C63B54
    protected void .ctor(System.AsyncCallback async_callback, object async_state);
    // 0x060002C7  slot 65535  RVA 0x03C63B8C
    public System.AsyncCallback get_AsyncCallback();
    // 0x060002C8  slot 6  RVA 0x03C63B94
    public virtual sealed object get_AsyncState();
    // 0x060002C9  slot 5  RVA 0x03C63B9C
    public virtual sealed System.Threading.WaitHandle get_AsyncWaitHandle();
    // 0x060002CA  slot 7  RVA 0x03C63CB4
    public virtual sealed bool get_CompletedSynchronously();
    // 0x060002CB  slot 65535  RVA 0x03C63CBC
    protected void set_CompletedSynchronously(bool value);
    // 0x060002CC  slot 4  RVA 0x03C63CC8
    public virtual sealed bool get_IsCompleted();
    // 0x060002CD  slot 65535  RVA 0x03C63CD0
    protected void set_IsCompleted(bool value);
    // 0x060002CE  slot 8  no body
    internal abstract void CompleteDisposed();
    // 0x1700006E
    public T AsyncCallback { get; set; }
    // 0x1700006F
    public T AsyncState { get; set; }
    // 0x17000070
    public T AsyncWaitHandle { get; set; }
    // 0x17000071
    public T CompletedSynchronously { get; set; }
    // 0x17000072
    public T IsCompleted { get; set; }
  }
}

namespace System
{
  // token 0x02000094
  internal class IOSelectorJob
  {
    // 0x04000249
    System.IOOperation operation;
    // 0x0400024A
    System.IOAsyncCallback callback;
    // 0x0400024B
    System.IOAsyncResult state;
    // 0x060002CF  slot 65535  RVA 0x03C63DAC
    public void .ctor(System.IOOperation operation, System.IOAsyncCallback callback, System.IOAsyncResult state);
    // 0x060002D0  slot 4  RVA 0x03C63DEC
    private virtual sealed void System.Threading.IThreadPoolWorkItem.ExecuteWorkItem();
    // 0x060002D1  slot 5  RVA 0x03C63E0C
    private virtual sealed void System.Threading.IThreadPoolWorkItem.MarkAborted(System.Threading.ThreadAbortException tae);
    // 0x060002D2  slot 65535  RVA 0x03C63E10
    public void MarkDisposed();
  }
}

namespace System
{
  // token 0x02000095
  internal sealed interface IOSelector
  {
    // 0x060002D3  slot 65535  RVA 0x03C63DA8
    public static void Add(System.IntPtr handle, System.IOSelectorJob job);
  }
}

namespace System
{
  // token 0x02000096
  internal sealed interface Platform
  {
    // 0x0400024C
    bool checkedOS;
    // 0x0400024D
    bool isMacOS;
    // 0x0400024E
    bool isFreeBSD;
    // 0x060002D4  slot 65535  RVA 0x03A14040
    private static int uname(System.IntPtr buf);
    // 0x060002D5  slot 65535  RVA 0x03A140C0
    private static void CheckOS();
    // 0x060002D6  slot 65535  RVA 0x03A142EC
    public static bool get_IsMacOS();
    // 0x060002D7  slot 65535  RVA 0x03A143D8
    public static bool get_IsFreeBSD();
    // 0x17000073
    public T IsMacOS { get; set; }
    // 0x17000074
    public T IsFreeBSD { get; set; }
  }
}

namespace System
{
  // token 0x02000097
  public class UriTypeConverter : System.ComponentModel.TypeConverter
  {
    // 0x060002D8  slot 65535  RVA 0x027E6B74
    public void .ctor();
    // 0x060002D9  slot 65535  RVA 0x027E6B7C
    private bool CanConvert(System.Type type);
    // 0x060002DA  slot 4  RVA 0x027E6C74
    public virtual bool CanConvertFrom(System.ComponentModel.ITypeDescriptorContext context, System.Type sourceType);
    // 0x060002DB  slot 5  RVA 0x027E6D30
    public virtual bool CanConvertTo(System.ComponentModel.ITypeDescriptorContext context, System.Type destinationType);
    // 0x060002DC  slot 6  RVA 0x027E6DB4
    public virtual object ConvertFrom(System.ComponentModel.ITypeDescriptorContext context, System.Globalization.CultureInfo culture, object value);
    // 0x060002DD  slot 7  RVA 0x027E6F54
    public virtual object ConvertTo(System.ComponentModel.ITypeDescriptorContext context, System.Globalization.CultureInfo culture, object value, System.Type destinationType);
  }
}

namespace System.Timers
{
  // token 0x02000098
  public sealed class ElapsedEventHandler : System.MulticastDelegate
  {
    // 0x060002DE  slot 65535  RVA 0x032AE7B0
    public void .ctor(object object, System.IntPtr method);
    // 0x060002DF  slot 13  RVA 0x032AE810
    public virtual void Invoke(object sender, System.Timers.ElapsedEventArgs e);
    // 0x060002E0  slot 14  RVA 0x032AEBA4
    public virtual System.IAsyncResult BeginInvoke(object sender, System.Timers.ElapsedEventArgs e, System.AsyncCallback callback, object object);
    // 0x060002E1  slot 15  RVA 0x032AEBD4
    public virtual void EndInvoke(System.IAsyncResult result);
  }
}

namespace System.Timers
{
  // token 0x02000099
  public class Timer : System.ComponentModel.Component
  {
    // 0x0400024F
    double interval;
    // 0x04000250
    bool enabled;
    // 0x04000251
    bool initializing;
    // 0x04000252
    bool delayedEnable;
    // 0x04000253
    System.Timers.ElapsedEventHandler onIntervalElapsed;
    // 0x04000254
    bool autoReset;
    // 0x04000255
    System.ComponentModel.ISynchronizeInvoke synchronizingObject;
    // 0x04000256
    bool disposed;
    // 0x04000257
    System.Threading.Timer timer;
    // 0x04000258
    System.Threading.TimerCallback callback;
    // 0x04000259
    object cookie;
    // 0x060002E2  slot 65535  RVA 0x02FD837C
    public void .ctor();
    // 0x060002E3  slot 65535  RVA 0x02FD8444
    public void .ctor(double interval);
    // 0x060002E4  slot 65535  RVA 0x02FD878C
    public void set_Enabled(bool value);
    // 0x060002E5  slot 65535  RVA 0x02FD856C
    private static int CalculateRoundedInterval(double interval, bool argumentCheck);
    // 0x060002E6  slot 65535  RVA 0x02FD8958
    private void UpdateTimer();
    // 0x060002E7  slot 65535  RVA 0x02FD89A4
    public void add_Elapsed(System.Timers.ElapsedEventHandler value);
    // 0x060002E8  slot 65535  RVA 0x02FD8A20
    public void remove_Elapsed(System.Timers.ElapsedEventHandler value);
    // 0x060002E9  slot 9  RVA 0x02FD8A9C
    public virtual System.ComponentModel.ISite get_Site();
    // 0x060002EA  slot 65535  RVA 0x02FD8AA4
    public System.ComponentModel.ISynchronizeInvoke get_SynchronizingObject();
    // 0x060002EB  slot 65535  RVA 0x02FD8C4C
    public void Close();
    // 0x060002EC  slot 10  RVA 0x02FD8C84
    protected virtual void Dispose(bool disposing);
    // 0x060002ED  slot 65535  RVA 0x02FD8CD4
    private void MyTimerCallback(object state);
    // 0x17000075
    public void Enabled { get; set; }
    // 0x17000076
    public T Site { get; set; }
    // 0x17000077
    public T SynchronizingObject { get; set; }
    // 0x14000001
    public event System.Timers.ElapsedEventHandler Elapsed;
  }
}

namespace System.Timers
{
  // token 0x0200009A
  public class TimersDescriptionAttribute : System.ComponentModel.DescriptionAttribute
  {
    // 0x0400025A
    bool replaced;
    // 0x060002EE  slot 65535  RVA 0x02FD9624
    public void .ctor(string description);
    // 0x060002EF  slot 7  RVA 0x02FD9698
    public virtual string get_Description();
    // 0x17000078
    public T Description { get; set; }
  }
}

namespace System.Timers
{
  // token 0x0200009B
  public class ElapsedEventArgs : System.EventArgs
  {
    // 0x0400025B
    System.DateTime time;
    // 0x060002F0  slot 65535  RVA 0x032AE738
    internal void .ctor(System.DateTime time);
  }
}

namespace System.Text.RegularExpressions
{
  // token 0x0200009C
  public class Regex
  {
    // 0x0400025C
    string pattern;
    // 0x0400025D
    System.Text.RegularExpressions.RegexRunnerFactory factory;
    // 0x0400025E
    System.Text.RegularExpressions.RegexOptions roptions;
    // 0x0400025F
    System.TimeSpan MaximumMatchTimeout;
    // 0x04000260
    System.TimeSpan InfiniteMatchTimeout;
    // 0x04000261
    System.TimeSpan internalMatchTimeout;
    // 0x04000262
    string DefaultMatchTimeout_ConfigKeyName;
    // 0x04000263
    System.TimeSpan FallbackDefaultMatchTimeout;
    // 0x04000264
    System.TimeSpan DefaultMatchTimeout;
    // 0x04000265
    System.Collections.Hashtable caps;
    // 0x04000266
    System.Collections.Hashtable capnames;
    // 0x04000267
    string[] capslist;
    // 0x04000268
    int capsize;
    // 0x04000269
    System.Text.RegularExpressions.ExclusiveReference runnerref;
    // 0x0400026A
    System.Text.RegularExpressions.SharedReference replref;
    // 0x0400026B
    System.Text.RegularExpressions.RegexCode code;
    // 0x0400026C
    bool refsInitialized;
    // 0x0400026D
    System.Collections.Generic.LinkedList<System.Text.RegularExpressions.CachedCodeEntry> livecode;
    // 0x0400026E
    int cacheSize;
    // 0x0400026F
    int MaxOptionShift;
    // 0x060002F1  slot 65535  RVA 0x03A26E38
    protected void .ctor();
    // 0x060002F2  slot 65535  RVA 0x03A26EB0
    public void .ctor(string pattern);
    // 0x060002F3  slot 65535  RVA 0x03A27334
    public void .ctor(string pattern, System.Text.RegularExpressions.RegexOptions options);
    // 0x060002F4  slot 65535  RVA 0x03A26F34
    private void .ctor(string pattern, System.Text.RegularExpressions.RegexOptions options, System.TimeSpan matchTimeout, bool useCache);
    // 0x060002F5  slot 65535  RVA 0x03A27CF0
    protected void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x060002F6  slot 4  RVA 0x03A27E6C
    private virtual sealed void System.Runtime.Serialization.ISerializable.GetObjectData(System.Runtime.Serialization.SerializationInfo si, System.Runtime.Serialization.StreamingContext context);
    // 0x060002F7  slot 65535  RVA 0x03A273BC
    protected internal static void ValidateMatchTimeout(System.TimeSpan matchTimeout);
    // 0x060002F8  slot 65535  RVA 0x03A27F60
    private static System.TimeSpan InitDefaultMatchTimeout();
    // 0x060002F9  slot 65535  RVA 0x03A281F8
    public System.Text.RegularExpressions.RegexOptions get_Options();
    // 0x060002FA  slot 65535  RVA 0x03A28200
    public System.TimeSpan get_MatchTimeout();
    // 0x060002FB  slot 65535  RVA 0x03A28208
    public bool get_RightToLeft();
    // 0x060002FC  slot 3  RVA 0x03A28220
    public virtual string ToString();
    // 0x060002FD  slot 65535  RVA 0x03A28228
    public string GroupNameFromNumber(int i);
    // 0x060002FE  slot 65535  RVA 0x03A28398
    public int GroupNumberFromName(string name);
    // 0x060002FF  slot 65535  RVA 0x03A284F8
    public static bool IsMatch(string input, string pattern);
    // 0x06000300  slot 65535  RVA 0x03A28608
    public static bool IsMatch(string input, string pattern, System.Text.RegularExpressions.RegexOptions options);
    // 0x06000301  slot 65535  RVA 0x03A28578
    public static bool IsMatch(string input, string pattern, System.Text.RegularExpressions.RegexOptions options, System.TimeSpan matchTimeout);
    // 0x06000302  slot 65535  RVA 0x03A2868C
    public bool IsMatch(string input);
    // 0x06000303  slot 65535  RVA 0x03A286FC
    public bool IsMatch(string input, int startat);
    // 0x06000304  slot 65535  RVA 0x03A28A84
    public static System.Text.RegularExpressions.Match Match(string input, string pattern);
    // 0x06000305  slot 65535  RVA 0x03A28B94
    public static System.Text.RegularExpressions.Match Match(string input, string pattern, System.Text.RegularExpressions.RegexOptions options);
    // 0x06000306  slot 65535  RVA 0x03A28B04
    public static System.Text.RegularExpressions.Match Match(string input, string pattern, System.Text.RegularExpressions.RegexOptions options, System.TimeSpan matchTimeout);
    // 0x06000307  slot 65535  RVA 0x03A28C18
    public System.Text.RegularExpressions.Match Match(string input);
    // 0x06000308  slot 65535  RVA 0x03A28C88
    public System.Text.RegularExpressions.Match Match(string input, int startat);
    // 0x06000309  slot 65535  RVA 0x03A28CFC
    public static System.Text.RegularExpressions.MatchCollection Matches(string input, string pattern);
    // 0x0600030A  slot 65535  RVA 0x03A28D7C
    public static System.Text.RegularExpressions.MatchCollection Matches(string input, string pattern, System.Text.RegularExpressions.RegexOptions options, System.TimeSpan matchTimeout);
    // 0x0600030B  slot 65535  RVA 0x03A28E0C
    public System.Text.RegularExpressions.MatchCollection Matches(string input);
    // 0x0600030C  slot 65535  RVA 0x03A28E7C
    public System.Text.RegularExpressions.MatchCollection Matches(string input, int startat);
    // 0x0600030D  slot 65535  RVA 0x03A28F54
    public static string Replace(string input, string pattern, string replacement);
    // 0x0600030E  slot 65535  RVA 0x03A28FDC
    public static string Replace(string input, string pattern, string replacement, System.Text.RegularExpressions.RegexOptions options, System.TimeSpan matchTimeout);
    // 0x0600030F  slot 65535  RVA 0x03A29074
    public string Replace(string input, string replacement);
    // 0x06000310  slot 65535  RVA 0x03A290E8
    public string Replace(string input, string replacement, int count, int startat);
    // 0x06000311  slot 65535  RVA 0x03A292A4
    public static string Replace(string input, string pattern, System.Text.RegularExpressions.MatchEvaluator evaluator);
    // 0x06000312  slot 65535  RVA 0x03A2932C
    public static string Replace(string input, string pattern, System.Text.RegularExpressions.MatchEvaluator evaluator, System.Text.RegularExpressions.RegexOptions options, System.TimeSpan matchTimeout);
    // 0x06000313  slot 65535  RVA 0x03A293C4
    public string Replace(string input, System.Text.RegularExpressions.MatchEvaluator evaluator);
    // 0x06000314  slot 65535  RVA 0x03A29438
    public string Replace(string input, System.Text.RegularExpressions.MatchEvaluator evaluator, int count, int startat);
    // 0x06000315  slot 65535  RVA 0x03A277B8
    protected void InitializeReferences();
    // 0x06000316  slot 65535  RVA 0x03A28784
    internal System.Text.RegularExpressions.Match Run(bool quick, int prevlen, string input, int beginning, int length, int startat);
    // 0x06000317  slot 65535  RVA 0x03A27540
    private static System.Text.RegularExpressions.CachedCodeEntry LookupCachedAndUpdate(string key);
    // 0x06000318  slot 65535  RVA 0x03A278A0
    private System.Text.RegularExpressions.CachedCodeEntry CacheCode(string key);
    // 0x06000319  slot 65535  RVA 0x03A28214
    protected bool UseOptionR();
    // 0x0600031A  slot 65535  RVA 0x03A294A8
    internal bool UseOptionInvariant();
    // 0x0600031B  slot 65535  RVA 0x03A294B4
    private static void .cctor();
    // 0x17000079
    public T Options { get; set; }
    // 0x1700007A
    public T MatchTimeout { get; set; }
    // 0x1700007B
    public T RightToLeft { get; set; }
  }
}

namespace System.Text.RegularExpressions
{
  // token 0x0200009D
  public sealed class MatchEvaluator : System.MulticastDelegate
  {
    // 0x0600031C  slot 65535  RVA 0x0302EB6C
    public void .ctor(object object, System.IntPtr method);
    // 0x0600031D  slot 13  RVA 0x0302EBCC
    public virtual string Invoke(System.Text.RegularExpressions.Match match);
    // 0x0600031E  slot 14  RVA 0x0302EF4C
    public virtual System.IAsyncResult BeginInvoke(System.Text.RegularExpressions.Match match, System.AsyncCallback callback, object object);
    // 0x0600031F  slot 15  RVA 0x0302EF70
    public virtual string EndInvoke(System.IAsyncResult result);
  }
}

namespace System.Text.RegularExpressions
{
  // token 0x0200009E
  internal sealed class CachedCodeEntry
  {
    // 0x04000270
    string _key;
    // 0x04000271
    System.Text.RegularExpressions.RegexCode _code;
    // 0x04000272
    System.Collections.Hashtable _caps;
    // 0x04000273
    System.Collections.Hashtable _capnames;
    // 0x04000274
    string[] _capslist;
    // 0x04000275
    int _capsize;
    // 0x04000276
    System.Text.RegularExpressions.RegexRunnerFactory _factory;
    // 0x04000277
    System.Text.RegularExpressions.ExclusiveReference _runnerref;
    // 0x04000278
    System.Text.RegularExpressions.SharedReference _replref;
    // 0x06000320  slot 65535  RVA 0x039062AC
    internal void .ctor(string key, System.Collections.Hashtable capnames, string[] capslist, System.Text.RegularExpressions.RegexCode code, System.Collections.Hashtable caps, int capsize, System.Text.RegularExpressions.ExclusiveReference runner, System.Text.RegularExpressions.SharedReference repl);
  }
}

namespace System.Text.RegularExpressions
{
  // token 0x0200009F
  internal sealed class ExclusiveReference
  {
    // 0x04000279
    System.Text.RegularExpressions.RegexRunner _ref;
    // 0x0400027A
    object _obj;
    // 0x0400027B
    int _locked;
    // 0x06000321  slot 65535  RVA 0x032B4A28
    internal object Get();
    // 0x06000322  slot 65535  RVA 0x032B4A78
    internal void Release(object obj);
    // 0x06000323  slot 65535  RVA 0x032B4B8C
    public void .ctor();
  }
}

namespace System.Text.RegularExpressions
{
  // token 0x020000A0
  internal sealed class SharedReference
  {
    // 0x0400027C
    System.WeakReference _ref;
    // 0x0400027D
    int _locked;
    // 0x06000324  slot 65535  RVA 0x02FC9FD0
    internal object Get();
    // 0x06000325  slot 65535  RVA 0x02FCA028
    internal void Cache(object obj);
    // 0x06000326  slot 65535  RVA 0x02FCA088
    public void .ctor();
  }
}

namespace System.Text.RegularExpressions
{
  // token 0x020000A1
  internal sealed class RegexBoyerMoore
  {
    // 0x0400027E
    int[] _positive;
    // 0x0400027F
    int[] _negativeASCII;
    // 0x04000280
    int[][] _negativeUnicode;
    // 0x04000281
    string _pattern;
    // 0x04000282
    int _lowASCII;
    // 0x04000283
    int _highASCII;
    // 0x04000284
    bool _rightToLeft;
    // 0x04000285
    bool _caseInsensitive;
    // 0x04000286
    System.Globalization.CultureInfo _culture;
    // 0x04000287
    int infinite;
    // 0x06000327  slot 65535  RVA 0x03A295F0
    internal void .ctor(string pattern, bool caseInsensitive, bool rightToLeft, System.Globalization.CultureInfo culture);
    // 0x06000328  slot 65535  RVA 0x03A29AE4
    private bool MatchPattern(string text, int index);
    // 0x06000329  slot 65535  RVA 0x03A29C0C
    internal bool IsMatch(string text, int index, int beglimit, int endlimit);
    // 0x0600032A  slot 65535  RVA 0x03A29C7C
    internal int Scan(string text, int index, int beglimit, int endlimit);
    // 0x0600032B  slot 3  RVA 0x03A29FBC
    public virtual string ToString();
  }
}

namespace System.Text.RegularExpressions
{
  // token 0x020000A2
  public class Capture
  {
    // 0x04000288
    string _text;
    // 0x04000289
    int _index;
    // 0x0400028A
    int _length;
    // 0x0600032C  slot 65535  RVA 0x039065E4
    internal void .ctor(string text, int i, int l);
    // 0x0600032D  slot 65535  RVA 0x03906624
    public int get_Index();
    // 0x0600032E  slot 65535  RVA 0x0390662C
    public int get_Length();
    // 0x0600032F  slot 65535  RVA 0x03906634
    public string get_Value();
    // 0x06000330  slot 3  RVA 0x03906658
    public virtual string ToString();
    // 0x06000331  slot 65535  RVA 0x0390665C
    internal string GetOriginalString();
    // 0x06000332  slot 65535  RVA 0x03906664
    internal string GetLeftSubstring();
    // 0x06000333  slot 65535  RVA 0x0390668C
    internal string GetRightSubstring();
    // 0x06000334  slot 65535  RVA 0x039066BC
    internal void .ctor();
    // 0x1700007C
    public T Index { get; set; }
    // 0x1700007D
    public T Length { get; set; }
    // 0x1700007E
    public T Value { get; set; }
  }
}

namespace System.Text.RegularExpressions
{
  // token 0x020000A3
  public class CaptureCollection
  {
    // 0x0400028B
    System.Text.RegularExpressions.Group _group;
    // 0x0400028C
    int _capcount;
    // 0x0400028D
    System.Text.RegularExpressions.Capture[] _captures;
    // 0x06000335  slot 6  RVA 0x039066F8
    public virtual sealed object get_SyncRoot();
    // 0x06000336  slot 7  RVA 0x03906700
    public virtual sealed bool get_IsSynchronized();
    // 0x06000337  slot 5  RVA 0x03906708
    public virtual sealed int get_Count();
    // 0x06000338  slot 65535  RVA 0x03906710
    public System.Text.RegularExpressions.Capture get_Item(int i);
    // 0x06000339  slot 4  RVA 0x03906908
    public virtual sealed void CopyTo(System.Array array, int arrayIndex);
    // 0x0600033A  slot 8  RVA 0x039069CC
    public virtual sealed System.Collections.IEnumerator GetEnumerator();
    // 0x0600033B  slot 65535  RVA 0x03906714
    internal System.Text.RegularExpressions.Capture GetCapture(int i);
    // 0x0600033C  slot 65535  RVA 0x03906A68
    internal void .ctor();
    // 0x1700007F
    public T SyncRoot { get; set; }
    // 0x17000080
    public T IsSynchronized { get; set; }
    // 0x17000081
    public T Count { get; set; }
    // 0x17000082
    public T Item { get; set; }
  }
}

namespace System.Text.RegularExpressions
{
  // token 0x020000A4
  internal class CaptureEnumerator
  {
    // 0x0400028E
    System.Text.RegularExpressions.CaptureCollection _rcc;
    // 0x0400028F
    int _curindex;
    // 0x0600033D  slot 65535  RVA 0x03906A34
    internal void .ctor(System.Text.RegularExpressions.CaptureCollection rcc);
    // 0x0600033E  slot 4  RVA 0x03906AA4
    public virtual sealed bool MoveNext();
    // 0x0600033F  slot 5  RVA 0x03906AE4
    public virtual sealed object get_Current();
    // 0x06000340  slot 65535  RVA 0x03906AE8
    public System.Text.RegularExpressions.Capture get_Capture();
    // 0x06000341  slot 6  RVA 0x03906B70
    public virtual sealed void Reset();
    // 0x17000083
    public T Current { get; set; }
    // 0x17000084
    public T Capture { get; set; }
  }
}

  // token 0x020000A6
  private sealed struct LowerCaseMapping
  {
    // 0x040002A3
    char _chMin;
    // 0x040002A4
    char _chMax;
    // 0x040002A5
    int _lcOp;
    // 0x040002A6
    int _data;
    // 0x06000369  slot 65535  RVA 0x021A8210
    internal void .ctor(char chMin, char chMax, int lcOp, int data);
  }

  // token 0x020000A7
  private sealed class SingleRangeComparer
  {
    // 0x0600036A  slot 4  RVA 0x021A825C
    public virtual sealed int Compare(SingleRange x, SingleRange y);
    // 0x0600036B  slot 65535  RVA 0x021A8298
    public void .ctor();
  }

  // token 0x020000A8
  private sealed class SingleRange
  {
    // 0x040002A7
    char _first;
    // 0x040002A8
    char _last;
    // 0x0600036C  slot 65535  RVA 0x021A8220
    internal void .ctor(char first, char last);
  }

namespace System.Text.RegularExpressions
{
  // token 0x020000A5
  internal sealed class RegexCharClass
  {
    // 0x04000290
    System.Collections.Generic.List<SingleRange> _rangelist;
    // 0x04000291
    System.Text.StringBuilder _categories;
    // 0x04000292
    bool _canonical;
    // 0x04000293
    bool _negate;
    // 0x04000294
    System.Text.RegularExpressions.RegexCharClass _subtractor;
    // 0x04000295
    string InternalRegexIgnoreCase;
    // 0x04000296
    string Space;
    // 0x04000297
    string NotSpace;
    // 0x04000298
    string Word;
    // 0x04000299
    string NotWord;
    // 0x0400029A
    string SpaceClass;
    // 0x0400029B
    string NotSpaceClass;
    // 0x0400029C
    string WordClass;
    // 0x0400029D
    string NotWordClass;
    // 0x0400029E
    string DigitClass;
    // 0x0400029F
    string NotDigitClass;
    // 0x040002A0
    System.Collections.Generic.Dictionary<string, string> _definedCategories;
    // 0x040002A1
    string[,] _propTable;
    // 0x040002A2
    LowerCaseMapping[] _lcTable;
    // 0x06000342  slot 65535  RVA 0x03A29FC4
    private static void .cctor();
    // 0x06000343  slot 65535  RVA 0x03A30058
    internal void .ctor();
    // 0x06000344  slot 65535  RVA 0x03A3010C
    private void .ctor(bool negate, System.Collections.Generic.List<SingleRange> ranges, System.Text.StringBuilder categories, System.Text.RegularExpressions.RegexCharClass subtraction);
    // 0x06000345  slot 65535  RVA 0x03A30168
    internal bool get_CanMerge();
    // 0x06000346  slot 65535  RVA 0x03A30188
    internal void set_Negate(bool value);
    // 0x06000347  slot 65535  RVA 0x03A30194
    internal void AddChar(char c);
    // 0x06000348  slot 65535  RVA 0x03A30298
    internal void AddCharClass(System.Text.RegularExpressions.RegexCharClass cc);
    // 0x06000349  slot 65535  RVA 0x03A30498
    private void AddSet(string set);
    // 0x0600034A  slot 65535  RVA 0x03A3069C
    internal void AddSubtraction(System.Text.RegularExpressions.RegexCharClass sub);
    // 0x0600034B  slot 65535  RVA 0x03A3019C
    internal void AddRange(char first, char last);
    // 0x0600034C  slot 65535  RVA 0x03A306A4
    internal void AddCategoryFromName(string categoryName, bool invert, bool caseInsensitive, string pattern);
    // 0x0600034D  slot 65535  RVA 0x03A30C00
    private void AddCategory(string category);
    // 0x0600034E  slot 65535  RVA 0x03A30C1C
    internal void AddLowercase(System.Globalization.CultureInfo culture);
    // 0x0600034F  slot 65535  RVA 0x03A30D3C
    private void AddLowercaseRange(char chMin, char chMax, System.Globalization.CultureInfo culture);
    // 0x06000350  slot 65535  RVA 0x03A30F98
    internal void AddWord(bool ecma, bool negate);
    // 0x06000351  slot 65535  RVA 0x03A310A8
    internal void AddSpace(bool ecma, bool negate);
    // 0x06000352  slot 65535  RVA 0x03A311B8
    internal void AddDigit(bool ecma, bool negate, string pattern);
    // 0x06000353  slot 65535  RVA 0x03A3127C
    internal static char SingletonChar(string set);
    // 0x06000354  slot 65535  RVA 0x03A31298
    internal static bool IsMergeable(string charClass);
    // 0x06000355  slot 65535  RVA 0x03A313D8
    internal static bool IsEmpty(string charClass);
    // 0x06000356  slot 65535  RVA 0x03A3149C
    internal static bool IsSingleton(string set);
    // 0x06000357  slot 65535  RVA 0x03A315B4
    internal static bool IsSingletonInverse(string set);
    // 0x06000358  slot 65535  RVA 0x03A31374
    private static bool IsSubtraction(string charClass);
    // 0x06000359  slot 65535  RVA 0x03A31348
    internal static bool IsNegated(string set);
    // 0x0600035A  slot 65535  RVA 0x03A316D0
    internal static bool IsECMAWordChar(char ch);
    // 0x0600035B  slot 65535  RVA 0x03A317BC
    internal static bool IsWordChar(char ch);
    // 0x0600035C  slot 65535  RVA 0x03A31748
    internal static bool CharInClass(char ch, string set);
    // 0x0600035D  slot 65535  RVA 0x03A3184C
    internal static bool CharInClassRecursive(char ch, string set, int start);
    // 0x0600035E  slot 65535  RVA 0x03A31990
    private static bool CharInClassInternal(char ch, string set, int start, int mySetLength, int myCategoryLength);
    // 0x0600035F  slot 65535  RVA 0x03A31AAC
    private static bool CharInCategory(char ch, string set, int start, int mySetLength, int myCategoryLength);
    // 0x06000360  slot 65535  RVA 0x03A31C6C
    private static bool CharInCategoryGroup(char ch, System.Globalization.UnicodeCategory chcategory, string category, int i);
    // 0x06000361  slot 65535  RVA 0x03A2FF7C
    private static string NegateCategory(string category);
    // 0x06000362  slot 65535  RVA 0x03A31D40
    internal static System.Text.RegularExpressions.RegexCharClass Parse(string charClass);
    // 0x06000363  slot 65535  RVA 0x03A31DA4
    private static System.Text.RegularExpressions.RegexCharClass ParseRecursive(string charClass, int start);
    // 0x06000364  slot 65535  RVA 0x03A303D8
    private int RangeCount();
    // 0x06000365  slot 65535  RVA 0x03A32014
    internal string ToStringClass();
    // 0x06000366  slot 65535  RVA 0x03A30424
    private SingleRange GetRangeAt(int i);
    // 0x06000367  slot 65535  RVA 0x03A321E8
    private void Canonicalize();
    // 0x06000368  slot 65535  RVA 0x03A308E4
    private static string SetFromProperty(string capname, bool invert, string pattern);
    // 0x17000085
    public T CanMerge { get; set; }
    // 0x17000086
    public void Negate { get; set; }
  }
}

namespace System.Text.RegularExpressions
{
  // token 0x020000A9
  internal sealed class RegexCode
  {
    // 0x040002A9
    int Onerep;
    // 0x040002AA
    int Notonerep;
    // 0x040002AB
    int Setrep;
    // 0x040002AC
    int Oneloop;
    // 0x040002AD
    int Notoneloop;
    // 0x040002AE
    int Setloop;
    // 0x040002AF
    int Onelazy;
    // 0x040002B0
    int Notonelazy;
    // 0x040002B1
    int Setlazy;
    // 0x040002B2
    int One;
    // 0x040002B3
    int Notone;
    // 0x040002B4
    int Set;
    // 0x040002B5
    int Multi;
    // 0x040002B6
    int Ref;
    // 0x040002B7
    int Bol;
    // 0x040002B8
    int Eol;
    // 0x040002B9
    int Boundary;
    // 0x040002BA
    int Nonboundary;
    // 0x040002BB
    int Beginning;
    // 0x040002BC
    int Start;
    // 0x040002BD
    int EndZ;
    // 0x040002BE
    int End;
    // 0x040002BF
    int Nothing;
    // 0x040002C0
    int Lazybranch;
    // 0x040002C1
    int Branchmark;
    // 0x040002C2
    int Lazybranchmark;
    // 0x040002C3
    int Nullcount;
    // 0x040002C4
    int Setcount;
    // 0x040002C5
    int Branchcount;
    // 0x040002C6
    int Lazybranchcount;
    // 0x040002C7
    int Nullmark;
    // 0x040002C8
    int Setmark;
    // 0x040002C9
    int Capturemark;
    // 0x040002CA
    int Getmark;
    // 0x040002CB
    int Setjump;
    // 0x040002CC
    int Backjump;
    // 0x040002CD
    int Forejump;
    // 0x040002CE
    int Testref;
    // 0x040002CF
    int Goto;
    // 0x040002D0
    int Prune;
    // 0x040002D1
    int Stop;
    // 0x040002D2
    int ECMABoundary;
    // 0x040002D3
    int NonECMABoundary;
    // 0x040002D4
    int Mask;
    // 0x040002D5
    int Rtl;
    // 0x040002D6
    int Back;
    // 0x040002D7
    int Back2;
    // 0x040002D8
    int Ci;
    // 0x040002D9
    int[] _codes;
    // 0x040002DA
    string[] _strings;
    // 0x040002DB
    int _trackcount;
    // 0x040002DC
    System.Collections.Hashtable _caps;
    // 0x040002DD
    int _capsize;
    // 0x040002DE
    System.Text.RegularExpressions.RegexPrefix _fcPrefix;
    // 0x040002DF
    System.Text.RegularExpressions.RegexBoyerMoore _bmPrefix;
    // 0x040002E0
    int _anchors;
    // 0x040002E1
    bool _rightToLeft;
    // 0x0600036D  slot 65535  RVA 0x04E40980
    internal void .ctor(int[] codes, System.Collections.Generic.List<string> stringlist, int trackcount, System.Collections.Hashtable caps, int capsize, System.Text.RegularExpressions.RegexBoyerMoore bmPrefix, System.Text.RegularExpressions.RegexPrefix fcPrefix, int anchors, bool rightToLeft);
    // 0x0600036E  slot 65535  RVA 0x04E40A90
    internal static bool OpcodeBacktracks(int Op);
  }
}

namespace System.Text.RegularExpressions
{
  // token 0x020000AA
  internal sealed class RegexFCD
  {
    // 0x040002E2
    int[] _intStack;
    // 0x040002E3
    int _intDepth;
    // 0x040002E4
    System.Text.RegularExpressions.RegexFC[] _fcStack;
    // 0x040002E5
    int _fcDepth;
    // 0x040002E6
    bool _skipAllChildren;
    // 0x040002E7
    bool _skipchild;
    // 0x040002E8
    bool _failed;
    // 0x0600036F  slot 65535  RVA 0x04E40DD0
    internal static System.Text.RegularExpressions.RegexPrefix FirstChars(System.Text.RegularExpressions.RegexTree t);
    // 0x06000370  slot 65535  RVA 0x04E41138
    internal static System.Text.RegularExpressions.RegexPrefix Prefix(System.Text.RegularExpressions.RegexTree tree);
    // 0x06000371  slot 65535  RVA 0x04E41478
    internal static int Anchors(System.Text.RegularExpressions.RegexTree tree);
    // 0x06000372  slot 65535  RVA 0x04E415A8
    private static int AnchorFromType(int type);
    // 0x06000373  slot 65535  RVA 0x04E40F00
    private void .ctor();
    // 0x06000374  slot 65535  RVA 0x04E41614
    private void PushInt(int I);
    // 0x06000375  slot 65535  RVA 0x04E416F0
    private bool IntIsEmpty();
    // 0x06000376  slot 65535  RVA 0x04E41700
    private int PopInt();
    // 0x06000377  slot 65535  RVA 0x04E41748
    private void PushFC(System.Text.RegularExpressions.RegexFC fc);
    // 0x06000378  slot 65535  RVA 0x04E4184C
    private bool FCIsEmpty();
    // 0x06000379  slot 65535  RVA 0x04E4185C
    private System.Text.RegularExpressions.RegexFC PopFC();
    // 0x0600037A  slot 65535  RVA 0x04E418A4
    private System.Text.RegularExpressions.RegexFC TopFC();
    // 0x0600037B  slot 65535  RVA 0x04E40F84
    private System.Text.RegularExpressions.RegexFC RegexFCFromRegexTree(System.Text.RegularExpressions.RegexTree tree);
    // 0x0600037C  slot 65535  RVA 0x04E41D70
    private void SkipChild();
    // 0x0600037D  slot 65535  RVA 0x04E418E8
    private void CalculateFC(int NodeType, System.Text.RegularExpressions.RegexNode node, int CurIndex);
  }
}

namespace System.Text.RegularExpressions
{
  // token 0x020000AB
  internal sealed class RegexFC
  {
    // 0x040002E9
    System.Text.RegularExpressions.RegexCharClass _cc;
    // 0x040002EA
    bool _nullable;
    // 0x040002EB
    bool _caseInsensitive;
    // 0x0600037E  slot 65535  RVA 0x04E40AB0
    internal void .ctor(bool nullable);
    // 0x0600037F  slot 65535  RVA 0x04E40B2C
    internal void .ctor(char ch, bool not, bool nullable, bool caseInsensitive);
    // 0x06000380  slot 65535  RVA 0x04E40C28
    internal void .ctor(string charClass, bool nullable, bool caseInsensitive);
    // 0x06000381  slot 65535  RVA 0x04E40CCC
    internal bool AddFC(System.Text.RegularExpressions.RegexFC fc, bool concatenate);
    // 0x06000382  slot 65535  RVA 0x04E40D84
    internal string GetFirstChars(System.Globalization.CultureInfo culture);
    // 0x06000383  slot 65535  RVA 0x04E40DC8
    internal bool IsCaseInsensitive();
  }
}

namespace System.Text.RegularExpressions
{
  // token 0x020000AC
  internal sealed class RegexPrefix
  {
    // 0x040002EC
    string _prefix;
    // 0x040002ED
    bool _caseInsensitive;
    // 0x040002EE
    System.Text.RegularExpressions.RegexPrefix _empty;
    // 0x06000384  slot 65535  RVA 0x04E410F8
    internal void .ctor(string prefix, bool ci);
    // 0x06000385  slot 65535  RVA 0x04E4B808
    internal string get_Prefix();
    // 0x06000386  slot 65535  RVA 0x04E4B810
    internal bool get_CaseInsensitive();
    // 0x06000387  slot 65535  RVA 0x04E4B818
    internal static System.Text.RegularExpressions.RegexPrefix get_Empty();
    // 0x06000388  slot 65535  RVA 0x04E4B87C
    private static void .cctor();
    // 0x17000087
    public T Prefix { get; set; }
    // 0x17000088
    public T CaseInsensitive { get; set; }
    // 0x17000089
    public T Empty { get; set; }
  }
}

namespace System.Text.RegularExpressions
{
  // token 0x020000AD
  public class Group : System.Text.RegularExpressions.Capture
  {
    // 0x040002EF
    System.Text.RegularExpressions.Group _emptygroup;
    // 0x040002F0
    int[] _caps;
    // 0x040002F1
    int _capcount;
    // 0x040002F2
    System.Text.RegularExpressions.CaptureCollection _capcoll;
    // 0x040002F3
    string _name;
    // 0x06000389  slot 65535  RVA 0x032BF5AC
    internal void .ctor(string text, int[] caps, int capcount, string name);
    // 0x0600038A  slot 65535  RVA 0x032BF644
    public bool get_Success();
    // 0x0600038B  slot 65535  RVA 0x032BF654
    private static void .cctor();
    // 0x0600038C  slot 65535  RVA 0x032BF724
    internal void .ctor();
    // 0x1700008A
    public T Success { get; set; }
  }
}

namespace System.Text.RegularExpressions
{
  // token 0x020000AE
  public class GroupCollection
  {
    // 0x040002F4
    System.Text.RegularExpressions.Match _match;
    // 0x040002F5
    System.Collections.Hashtable _captureMap;
    // 0x040002F6
    System.Text.RegularExpressions.Group[] _groups;
    // 0x0600038D  slot 65535  RVA 0x032BF760
    internal void .ctor(System.Text.RegularExpressions.Match match, System.Collections.Hashtable caps);
    // 0x0600038E  slot 6  RVA 0x032BF798
    public virtual sealed object get_SyncRoot();
    // 0x0600038F  slot 7  RVA 0x032BF7A0
    public virtual sealed bool get_IsSynchronized();
    // 0x06000390  slot 5  RVA 0x032BF7A8
    public virtual sealed int get_Count();
    // 0x06000391  slot 65535  RVA 0x032BF7D0
    public System.Text.RegularExpressions.Group get_Item(int groupnum);
    // 0x06000392  slot 65535  RVA 0x032BF908
    public System.Text.RegularExpressions.Group get_Item(string groupname);
    // 0x06000393  slot 65535  RVA 0x032BF7D4
    internal System.Text.RegularExpressions.Group GetGroup(int groupnum);
    // 0x06000394  slot 65535  RVA 0x032BF9B4
    internal System.Text.RegularExpressions.Group GetGroupImpl(int groupnum);
    // 0x06000395  slot 4  RVA 0x032BFBA0
    public virtual sealed void CopyTo(System.Array array, int arrayIndex);
    // 0x06000396  slot 8  RVA 0x032BFC68
    public virtual sealed System.Collections.IEnumerator GetEnumerator();
    // 0x06000397  slot 65535  RVA 0x032BFD04
    internal void .ctor();
    // 0x1700008B
    public T SyncRoot { get; set; }
    // 0x1700008C
    public T IsSynchronized { get; set; }
    // 0x1700008D
    public T Count { get; set; }
    // 0x1700008E
    public T Item { get; set; }
    // 0x1700008F
    public T Item { get; set; }
  }
}

namespace System.Text.RegularExpressions
{
  // token 0x020000AF
  internal class GroupEnumerator
  {
    // 0x040002F7
    System.Text.RegularExpressions.GroupCollection _rgc;
    // 0x040002F8
    int _curindex;
    // 0x06000398  slot 65535  RVA 0x032BFCD0
    internal void .ctor(System.Text.RegularExpressions.GroupCollection rgc);
    // 0x06000399  slot 4  RVA 0x032BFD40
    public virtual sealed bool MoveNext();
    // 0x0600039A  slot 5  RVA 0x032BFD90
    public virtual sealed object get_Current();
    // 0x0600039B  slot 65535  RVA 0x032BFD94
    public System.Text.RegularExpressions.Capture get_Capture();
    // 0x0600039C  slot 6  RVA 0x032BFE2C
    public virtual sealed void Reset();
    // 0x17000090
    public T Current { get; set; }
    // 0x17000091
    public T Capture { get; set; }
  }
}

namespace System.Text.RegularExpressions
{
  // token 0x020000B0
  internal sealed class RegexInterpreter : System.Text.RegularExpressions.RegexRunner
  {
    // 0x040002F9
    int runoperator;
    // 0x040002FA
    int[] runcodes;
    // 0x040002FB
    int runcodepos;
    // 0x040002FC
    string[] runstrings;
    // 0x040002FD
    System.Text.RegularExpressions.RegexCode runcode;
    // 0x040002FE
    System.Text.RegularExpressions.RegexPrefix runfcPrefix;
    // 0x040002FF
    System.Text.RegularExpressions.RegexBoyerMoore runbmPrefix;
    // 0x04000300
    int runanchors;
    // 0x04000301
    bool runrtl;
    // 0x04000302
    bool runci;
    // 0x04000303
    System.Globalization.CultureInfo runculture;
    // 0x0600039D  slot 65535  RVA 0x04E41D7C
    internal void .ctor(System.Text.RegularExpressions.RegexCode code, System.Globalization.CultureInfo culture);
    // 0x0600039E  slot 6  RVA 0x04E41DF0
    protected virtual void InitTrackCount();
    // 0x0600039F  slot 65535  RVA 0x04E41E10
    private void Advance();
    // 0x060003A0  slot 65535  RVA 0x04E41E18
    private void Advance(int i);
    // 0x060003A1  slot 65535  RVA 0x04E41EA0
    private void Goto(int newpos);
    // 0x060003A2  slot 65535  RVA 0x04E41F78
    private void Textto(int newpos);
    // 0x060003A3  slot 65535  RVA 0x04E41F80
    private void Trackto(int newpos);
    // 0x060003A4  slot 65535  RVA 0x04E41FA4
    private int Textstart();
    // 0x060003A5  slot 65535  RVA 0x04E41FAC
    private int Textpos();
    // 0x060003A6  slot 65535  RVA 0x04E41FB4
    private int Trackpos();
    // 0x060003A7  slot 65535  RVA 0x04E41FD8
    private void TrackPush();
    // 0x060003A8  slot 65535  RVA 0x04E42024
    private void TrackPush(int I1);
    // 0x060003A9  slot 65535  RVA 0x04E42098
    private void TrackPush(int I1, int I2);
    // 0x060003AA  slot 65535  RVA 0x04E42134
    private void TrackPush(int I1, int I2, int I3);
    // 0x060003AB  slot 65535  RVA 0x04E421F8
    private void TrackPush2(int I1);
    // 0x060003AC  slot 65535  RVA 0x04E42270
    private void TrackPush2(int I1, int I2);
    // 0x060003AD  slot 65535  RVA 0x04E42310
    private void Backtrack();
    // 0x060003AE  slot 65535  RVA 0x04E41E80
    private void SetOperator(int op);
    // 0x060003AF  slot 65535  RVA 0x04E42404
    private void TrackPop();
    // 0x060003B0  slot 65535  RVA 0x04E42414
    private void TrackPop(int framesize);
    // 0x060003B1  slot 65535  RVA 0x04E42424
    private int TrackPeek();
    // 0x060003B2  slot 65535  RVA 0x04E42468
    private int TrackPeek(int i);
    // 0x060003B3  slot 65535  RVA 0x04E424B0
    private void StackPush(int I1);
    // 0x060003B4  slot 65535  RVA 0x04E424F8
    private void StackPush(int I1, int I2);
    // 0x060003B5  slot 65535  RVA 0x04E42568
    private void StackPop();
    // 0x060003B6  slot 65535  RVA 0x04E42578
    private void StackPop(int framesize);
    // 0x060003B7  slot 65535  RVA 0x04E42588
    private int StackPeek();
    // 0x060003B8  slot 65535  RVA 0x04E425CC
    private int StackPeek(int i);
    // 0x060003B9  slot 65535  RVA 0x04E42614
    private int Operator();
    // 0x060003BA  slot 65535  RVA 0x04E4261C
    private int Operand(int i);
    // 0x060003BB  slot 65535  RVA 0x04E42664
    private int Leftchars();
    // 0x060003BC  slot 65535  RVA 0x04E42674
    private int Rightchars();
    // 0x060003BD  slot 65535  RVA 0x04E42684
    private int Bump();
    // 0x060003BE  slot 65535  RVA 0x04E42698
    private int Forwardchars();
    // 0x060003BF  slot 65535  RVA 0x04E426C4
    private char Forwardcharnext();
    // 0x060003C0  slot 65535  RVA 0x04E42780
    private bool Stringmatch(string str);
    // 0x060003C1  slot 65535  RVA 0x04E42920
    private bool Refmatch(int index, int len);
    // 0x060003C2  slot 65535  RVA 0x04E42ACC
    private void Backwardnext();
    // 0x060003C3  slot 65535  RVA 0x04E42AFC
    private char CharAt(int j);
    // 0x060003C4  slot 5  RVA 0x04E42B18
    protected virtual bool FindFirstChar();
    // 0x060003C5  slot 4  RVA 0x04E42E8C
    protected virtual void Go();
  }
}

namespace System.Text.RegularExpressions
{
  // token 0x020000B1
  public class Match : System.Text.RegularExpressions.Group
  {
    // 0x04000304
    System.Text.RegularExpressions.Match _empty;
    // 0x04000305
    System.Text.RegularExpressions.GroupCollection _groupcoll;
    // 0x04000306
    System.Text.RegularExpressions.Regex _regex;
    // 0x04000307
    int _textbeg;
    // 0x04000308
    int _textpos;
    // 0x04000309
    int _textend;
    // 0x0400030A
    int _textstart;
    // 0x0400030B
    int[][] _matches;
    // 0x0400030C
    int[] _matchcount;
    // 0x0400030D
    bool _balancing;
    // 0x060003C6  slot 65535  RVA 0x0302D884
    public static System.Text.RegularExpressions.Match get_Empty();
    // 0x060003C7  slot 65535  RVA 0x0302D8E8
    internal void .ctor(System.Text.RegularExpressions.Regex regex, int capcount, string text, int begpos, int len, int startpos);
    // 0x060003C8  slot 4  RVA 0x0302DA68
    internal abstract void Reset(System.Text.RegularExpressions.Regex regex, string text, int textbeg, int textend, int textstart);
    // 0x060003C9  slot 5  RVA 0x0302DAD0
    public virtual System.Text.RegularExpressions.GroupCollection get_Groups();
    // 0x060003CA  slot 65535  RVA 0x0302DB40
    public System.Text.RegularExpressions.Match NextMatch();
    // 0x060003CB  slot 6  RVA 0x0302DB74
    internal abstract string GroupToStringImpl(int groupnum);
    // 0x060003CC  slot 65535  RVA 0x0302DC70
    internal string LastGroupToStringImpl();
    // 0x060003CD  slot 7  RVA 0x0302DC98
    internal abstract void AddMatch(int cap, int start, int len);
    // 0x060003CE  slot 8  RVA 0x0302DEF4
    internal abstract void BalanceMatch(int cap);
    // 0x060003CF  slot 9  RVA 0x0302DFD8
    internal abstract void RemoveMatch(int cap);
    // 0x060003D0  slot 10  RVA 0x0302E01C
    internal abstract bool IsMatched(int cap);
    // 0x060003D1  slot 11  RVA 0x0302E0B8
    internal abstract int MatchIndex(int cap);
    // 0x060003D2  slot 12  RVA 0x0302E150
    internal abstract int MatchLength(int cap);
    // 0x060003D3  slot 13  RVA 0x0302E1E8
    internal abstract void Tidy(int textpos);
    // 0x060003D4  slot 65535  RVA 0x0302E37C
    private static void .cctor();
    // 0x060003D5  slot 65535  RVA 0x0302E418
    internal void .ctor();
    // 0x17000092
    public T Empty { get; set; }
    // 0x17000093
    public T Groups { get; set; }
  }
}

namespace System.Text.RegularExpressions
{
  // token 0x020000B2
  internal class MatchSparse : System.Text.RegularExpressions.Match
  {
    // 0x0400030E
    System.Collections.Hashtable _caps;
    // 0x060003D6  slot 65535  RVA 0x0302EF7C
    internal void .ctor(System.Text.RegularExpressions.Regex regex, System.Collections.Hashtable caps, int capcount, string text, int begpos, int len, int startpos);
    // 0x060003D7  slot 5  RVA 0x0302F038
    public virtual System.Text.RegularExpressions.GroupCollection get_Groups();
    // 0x17000094
    public T Groups { get; set; }
  }
}

namespace System.Text.RegularExpressions
{
  // token 0x020000B3
  public class MatchCollection
  {
    // 0x0400030F
    System.Text.RegularExpressions.Regex _regex;
    // 0x04000310
    System.Collections.ArrayList _matches;
    // 0x04000311
    bool _done;
    // 0x04000312
    string _input;
    // 0x04000313
    int _beginning;
    // 0x04000314
    int _length;
    // 0x04000315
    int _startat;
    // 0x04000316
    int _prevlen;
    // 0x04000317
    int infinite;
    // 0x060003D8  slot 65535  RVA 0x0302E454
    internal void .ctor(System.Text.RegularExpressions.Regex regex, string input, int beginning, int length, int startat);
    // 0x060003D9  slot 65535  RVA 0x0302E57C
    internal System.Text.RegularExpressions.Match GetMatch(int i);
    // 0x060003DA  slot 5  RVA 0x0302E6F0
    public virtual sealed int get_Count();
    // 0x060003DB  slot 6  RVA 0x0302E780
    public virtual sealed object get_SyncRoot();
    // 0x060003DC  slot 7  RVA 0x0302E784
    public virtual sealed bool get_IsSynchronized();
    // 0x060003DD  slot 9  RVA 0x0302E78C
    public virtual System.Text.RegularExpressions.Match get_Item(int i);
    // 0x060003DE  slot 4  RVA 0x0302E7F4
    public virtual sealed void CopyTo(System.Array array, int arrayIndex);
    // 0x060003DF  slot 8  RVA 0x0302E978
    public virtual sealed System.Collections.IEnumerator GetEnumerator();
    // 0x060003E0  slot 65535  RVA 0x0302EA04
    private static void .cctor();
    // 0x060003E1  slot 65535  RVA 0x0302EA54
    internal void .ctor();
    // 0x17000095
    public T Count { get; set; }
    // 0x17000096
    public T SyncRoot { get; set; }
    // 0x17000097
    public T IsSynchronized { get; set; }
    // 0x17000098
    public T Item { get; set; }
  }
}

namespace System.Text.RegularExpressions
{
  // token 0x020000B4
  internal class MatchEnumerator
  {
    // 0x04000318
    System.Text.RegularExpressions.MatchCollection _matchcoll;
    // 0x04000319
    System.Text.RegularExpressions.Match _match;
    // 0x0400031A
    int _curindex;
    // 0x0400031B
    bool _done;
    // 0x060003E2  slot 65535  RVA 0x0302E9D8
    internal void .ctor(System.Text.RegularExpressions.MatchCollection matchcoll);
    // 0x060003E3  slot 4  RVA 0x0302EA90
    public virtual sealed bool MoveNext();
    // 0x060003E4  slot 5  RVA 0x0302EAF4
    public virtual sealed object get_Current();
    // 0x060003E5  slot 6  RVA 0x0302EB5C
    public virtual sealed void Reset();
    // 0x17000099
    public T Current { get; set; }
  }
}

namespace System.Text.RegularExpressions
{
  // token 0x020000B5
  public class RegexMatchTimeoutException : System.TimeoutException
  {
    // 0x0400031C
    string regexInput;
    // 0x0400031D
    string regexPattern;
    // 0x0400031E
    System.TimeSpan matchTimeout;
    // 0x060003E6  slot 65535  RVA 0x04E444F0
    public void .ctor(string regexInput, string regexPattern, System.TimeSpan matchTimeout);
    // 0x060003E7  slot 65535  RVA 0x04E445BC
    public void .ctor();
    // 0x060003E8  slot 65535  RVA 0x04E446C0
    protected void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x060003E9  slot 4  RVA 0x04E447EC
    private virtual sealed void System.Runtime.Serialization.ISerializable.GetObjectData(System.Runtime.Serialization.SerializationInfo si, System.Runtime.Serialization.StreamingContext context);
    // 0x060003EA  slot 65535  RVA 0x04E44638
    private void Init();
    // 0x060003EB  slot 65535  RVA 0x04E445B0
    private void Init(string input, string pattern, System.TimeSpan timeout);
  }
}

namespace System.Text.RegularExpressions
{
  // token 0x020000B6
  internal sealed class RegexNode
  {
    // 0x0400031F
    int _type;
    // 0x04000320
    System.Collections.Generic.List<System.Text.RegularExpressions.RegexNode> _children;
    // 0x04000321
    string _str;
    // 0x04000322
    char _ch;
    // 0x04000323
    int _m;
    // 0x04000324
    int _n;
    // 0x04000325
    System.Text.RegularExpressions.RegexOptions _options;
    // 0x04000326
    System.Text.RegularExpressions.RegexNode _next;
    // 0x060003EC  slot 65535  RVA 0x04E448CC
    internal void .ctor(int type, System.Text.RegularExpressions.RegexOptions options);
    // 0x060003ED  slot 65535  RVA 0x04E44908
    internal void .ctor(int type, System.Text.RegularExpressions.RegexOptions options, char ch);
    // 0x060003EE  slot 65535  RVA 0x04E4494C
    internal void .ctor(int type, System.Text.RegularExpressions.RegexOptions options, string str);
    // 0x060003EF  slot 65535  RVA 0x04E44990
    internal void .ctor(int type, System.Text.RegularExpressions.RegexOptions options, int m);
    // 0x060003F0  slot 65535  RVA 0x04E449D4
    internal void .ctor(int type, System.Text.RegularExpressions.RegexOptions options, int m, int n);
    // 0x060003F1  slot 65535  RVA 0x04E44A24
    internal bool UseOptionR();
    // 0x060003F2  slot 65535  RVA 0x04E44A30
    internal System.Text.RegularExpressions.RegexNode ReverseLeft();
    // 0x060003F3  slot 65535  RVA 0x04E44AB0
    internal void MakeRep(int type, int min, int max);
    // 0x060003F4  slot 65535  RVA 0x04E44AC8
    internal System.Text.RegularExpressions.RegexNode Reduce();
    // 0x060003F5  slot 65535  RVA 0x04E455B8
    internal System.Text.RegularExpressions.RegexNode StripEnation(int emptyType);
    // 0x060003F6  slot 65535  RVA 0x04E45430
    internal System.Text.RegularExpressions.RegexNode ReduceGroup();
    // 0x060003F7  slot 65535  RVA 0x04E452A4
    internal System.Text.RegularExpressions.RegexNode ReduceRep();
    // 0x060003F8  slot 65535  RVA 0x04E45460
    internal System.Text.RegularExpressions.RegexNode ReduceSet();
    // 0x060003F9  slot 65535  RVA 0x04E44B14
    internal System.Text.RegularExpressions.RegexNode ReduceAlternation();
    // 0x060003FA  slot 65535  RVA 0x04E44F0C
    internal System.Text.RegularExpressions.RegexNode ReduceConcatenation();
    // 0x060003FB  slot 65535  RVA 0x04E4567C
    internal System.Text.RegularExpressions.RegexNode MakeQuantifier(bool lazy, int min, int max);
    // 0x060003FC  slot 65535  RVA 0x04E457A0
    internal void AddChild(System.Text.RegularExpressions.RegexNode newChild);
    // 0x060003FD  slot 65535  RVA 0x04E41404
    internal System.Text.RegularExpressions.RegexNode Child(int i);
    // 0x060003FE  slot 65535  RVA 0x04E413B4
    internal int ChildCount();
    // 0x060003FF  slot 65535  RVA 0x04E45870
    internal int Type();
  }
}

namespace System.Text.RegularExpressions
{
  // token 0x020000B7
  public sealed enum RegexOptions
  {
    // 0x04000327
    int value__;
    // 0x04000328
    System.Text.RegularExpressions.RegexOptions None;
    // 0x04000329
    System.Text.RegularExpressions.RegexOptions IgnoreCase;
    // 0x0400032A
    System.Text.RegularExpressions.RegexOptions Multiline;
    // 0x0400032B
    System.Text.RegularExpressions.RegexOptions ExplicitCapture;
    // 0x0400032C
    System.Text.RegularExpressions.RegexOptions Compiled;
    // 0x0400032D
    System.Text.RegularExpressions.RegexOptions Singleline;
    // 0x0400032E
    System.Text.RegularExpressions.RegexOptions IgnorePatternWhitespace;
    // 0x0400032F
    System.Text.RegularExpressions.RegexOptions RightToLeft;
    // 0x04000330
    System.Text.RegularExpressions.RegexOptions ECMAScript;
    // 0x04000331
    System.Text.RegularExpressions.RegexOptions CultureInvariant;
  }
}

namespace System.Text.RegularExpressions
{
  // token 0x020000B8
  internal sealed class RegexParser
  {
    // 0x04000332
    System.Text.RegularExpressions.RegexNode _stack;
    // 0x04000333
    System.Text.RegularExpressions.RegexNode _group;
    // 0x04000334
    System.Text.RegularExpressions.RegexNode _alternation;
    // 0x04000335
    System.Text.RegularExpressions.RegexNode _concatenation;
    // 0x04000336
    System.Text.RegularExpressions.RegexNode _unit;
    // 0x04000337
    string _pattern;
    // 0x04000338
    int _currentPos;
    // 0x04000339
    System.Globalization.CultureInfo _culture;
    // 0x0400033A
    int _autocap;
    // 0x0400033B
    int _capcount;
    // 0x0400033C
    int _captop;
    // 0x0400033D
    int _capsize;
    // 0x0400033E
    System.Collections.Hashtable _caps;
    // 0x0400033F
    System.Collections.Hashtable _capnames;
    // 0x04000340
    int[] _capnumlist;
    // 0x04000341
    System.Collections.Generic.List<string> _capnamelist;
    // 0x04000342
    System.Text.RegularExpressions.RegexOptions _options;
    // 0x04000343
    System.Collections.Generic.List<System.Text.RegularExpressions.RegexOptions> _optionsStack;
    // 0x04000344
    bool _ignoreNextParen;
    // 0x04000345
    byte[] _category;
    // 0x06000400  slot 65535  RVA 0x04E45878
    internal static System.Text.RegularExpressions.RegexTree Parse(string re, System.Text.RegularExpressions.RegexOptions op);
    // 0x06000401  slot 65535  RVA 0x04E46764
    internal static System.Text.RegularExpressions.RegexReplacement ParseReplacement(string rep, System.Collections.Hashtable caps, int capsize, System.Collections.Hashtable capnames, System.Text.RegularExpressions.RegexOptions op);
    // 0x06000402  slot 65535  RVA 0x04E45A2C
    private void .ctor(System.Globalization.CultureInfo culture);
    // 0x06000403  slot 65535  RVA 0x04E45AE4
    internal void SetPattern(string Re);
    // 0x06000404  slot 65535  RVA 0x04E45E9C
    internal void Reset(System.Text.RegularExpressions.RegexOptions topopts);
    // 0x06000405  slot 65535  RVA 0x04E45F34
    internal System.Text.RegularExpressions.RegexNode ScanRegex();
    // 0x06000406  slot 65535  RVA 0x04E468E4
    internal System.Text.RegularExpressions.RegexNode ScanReplacement();
    // 0x06000407  slot 65535  RVA 0x04E478D8
    internal System.Text.RegularExpressions.RegexCharClass ScanCharClass(bool caseInsensitive);
    // 0x06000408  slot 65535  RVA 0x04E49600
    internal System.Text.RegularExpressions.RegexCharClass ScanCharClass(bool caseInsensitive, bool scanOnly);
    // 0x06000409  slot 65535  RVA 0x04E479B8
    internal System.Text.RegularExpressions.RegexNode ScanGroupOpen();
    // 0x0600040A  slot 65535  RVA 0x04E46E64
    internal void ScanBlank();
    // 0x0600040B  slot 65535  RVA 0x04E489A8
    internal System.Text.RegularExpressions.RegexNode ScanBackslash();
    // 0x0600040C  slot 65535  RVA 0x04E4A460
    internal System.Text.RegularExpressions.RegexNode ScanBasicBackslash();
    // 0x0600040D  slot 65535  RVA 0x04E491E8
    internal System.Text.RegularExpressions.RegexNode ScanDollar();
    // 0x0600040E  slot 65535  RVA 0x04E49FB0
    internal string ScanCapname();
    // 0x0600040F  slot 65535  RVA 0x04E4AAE4
    internal char ScanOctal();
    // 0x06000410  slot 65535  RVA 0x04E490C8
    internal int ScanDecimal();
    // 0x06000411  slot 65535  RVA 0x04E4ABA4
    internal char ScanHex(int c);
    // 0x06000412  slot 65535  RVA 0x04E4ACF8
    internal static int HexDigit(char ch);
    // 0x06000413  slot 65535  RVA 0x04E4AD30
    internal char ScanControl();
    // 0x06000414  slot 65535  RVA 0x04E4ADE0
    internal bool IsOnlyTopOption(System.Text.RegularExpressions.RegexOptions option);
    // 0x06000415  slot 65535  RVA 0x04E4A210
    internal void ScanOptions();
    // 0x06000416  slot 65535  RVA 0x04E49DEC
    internal char ScanCharEscape();
    // 0x06000417  slot 65535  RVA 0x04E49C68
    internal string ParseProperty();
    // 0x06000418  slot 65535  RVA 0x04E4A3CC
    internal int TypeFromCode(char ch);
    // 0x06000419  slot 65535  RVA 0x04E4AE08
    internal static System.Text.RegularExpressions.RegexOptions OptionFromCode(char ch);
    // 0x0600041A  slot 65535  RVA 0x04E45B4C
    internal void CountCaptures();
    // 0x0600041B  slot 65535  RVA 0x04E4AE68
    internal void NoteCaptureSlot(int i, int pos);
    // 0x0600041C  slot 65535  RVA 0x04E4AFC8
    internal void NoteCaptureName(string name, int pos);
    // 0x0600041D  slot 65535  RVA 0x04E468D8
    internal void NoteCaptures(System.Collections.Hashtable caps, int capsize, System.Collections.Hashtable capnames);
    // 0x0600041E  slot 65535  RVA 0x04E4B118
    internal void AssignNameSlots();
    // 0x0600041F  slot 65535  RVA 0x04E4A178
    internal int CaptureSlotFromName(string capname);
    // 0x06000420  slot 65535  RVA 0x04E4A0BC
    internal bool IsCaptureSlot(int i);
    // 0x06000421  slot 65535  RVA 0x04E4A15C
    internal bool IsCaptureName(string capname);
    // 0x06000422  slot 65535  RVA 0x04E4A0B0
    internal bool UseOptionN();
    // 0x06000423  slot 65535  RVA 0x04E478CC
    internal bool UseOptionI();
    // 0x06000424  slot 65535  RVA 0x04E48F04
    internal bool UseOptionM();
    // 0x06000425  slot 65535  RVA 0x04E48F84
    internal bool UseOptionS();
    // 0x06000426  slot 65535  RVA 0x04E47168
    internal bool UseOptionX();
    // 0x06000427  slot 65535  RVA 0x04E49C5C
    internal bool UseOptionE();
    // 0x06000428  slot 65535  RVA 0x04E4743C
    internal static bool IsSpecial(char ch);
    // 0x06000429  slot 65535  RVA 0x04E471CC
    internal static bool IsStopperX(char ch);
    // 0x0600042A  slot 65535  RVA 0x04E474EC
    internal static bool IsQuantifier(char ch);
    // 0x0600042B  slot 65535  RVA 0x04E4727C
    internal bool IsTrueQuantifier();
    // 0x0600042C  slot 65535  RVA 0x04E4A31C
    internal static bool IsSpace(char ch);
    // 0x0600042D  slot 65535  RVA 0x04E4759C
    internal void AddConcatenate(int pos, int cch, bool isReplacement);
    // 0x0600042E  slot 65535  RVA 0x04E48464
    internal void PushGroup();
    // 0x0600042F  slot 65535  RVA 0x04E48818
    internal void PopGroup();
    // 0x06000430  slot 65535  RVA 0x04E48584
    internal bool EmptyStack();
    // 0x06000431  slot 65535  RVA 0x04E46DC0
    internal void StartGroup(System.Text.RegularExpressions.RegexNode openGroup);
    // 0x06000432  slot 65535  RVA 0x04E484B0
    internal void AddAlternate();
    // 0x06000433  slot 65535  RVA 0x04E49068
    internal void AddConcatenate();
    // 0x06000434  slot 65535  RVA 0x04E491A0
    internal void AddConcatenate(bool lazy, int min, int max);
    // 0x06000435  slot 65535  RVA 0x04E4B758
    internal System.Text.RegularExpressions.RegexNode Unit();
    // 0x06000436  slot 65535  RVA 0x04E47804
    internal void AddUnitOne(char ch);
    // 0x06000437  slot 65535  RVA 0x04E48F90
    internal void AddUnitNotone(char ch);
    // 0x06000438  slot 65535  RVA 0x04E478E4
    internal void AddUnitSet(string cc);
    // 0x06000439  slot 65535  RVA 0x04E4B760
    internal void AddUnitNode(System.Text.RegularExpressions.RegexNode node);
    // 0x0600043A  slot 65535  RVA 0x04E48F10
    internal void AddUnitType(int type);
    // 0x0600043B  slot 65535  RVA 0x04E486C0
    internal void AddGroup();
    // 0x0600043C  slot 65535  RVA 0x04E47960
    internal void PushOptions();
    // 0x0600043D  slot 65535  RVA 0x04E488FC
    internal void PopOptions();
    // 0x0600043E  slot 65535  RVA 0x04E4AF74
    internal bool EmptyOptionsStack();
    // 0x0600043F  slot 65535  RVA 0x04E483FC
    internal void PopKeepOptions();
    // 0x06000440  slot 65535  RVA 0x04E48594
    internal System.ArgumentException MakeException(string message);
    // 0x06000441  slot 65535  RVA 0x04E4B768
    internal int Textpos();
    // 0x06000442  slot 65535  RVA 0x04E4B770
    internal void Textto(int pos);
    // 0x06000443  slot 65535  RVA 0x04E4909C
    internal char MoveRightGetChar();
    // 0x06000444  slot 65535  RVA 0x04E47174
    internal void MoveRight();
    // 0x06000445  slot 65535  RVA 0x04E4A0A0
    internal void MoveRight(int i);
    // 0x06000446  slot 65535  RVA 0x04E49058
    internal void MoveLeft();
    // 0x06000447  slot 65535  RVA 0x04E477E8
    internal char CharAt(int i);
    // 0x06000448  slot 65535  RVA 0x04E471A8
    internal char RightChar();
    // 0x06000449  slot 65535  RVA 0x04E4A078
    internal char RightChar(int i);
    // 0x0600044A  slot 65535  RVA 0x04E47184
    internal int CharsRight();
    // 0x0600044B  slot 65535  RVA 0x04E4B778
    private static void .cctor();
  }
}

namespace System.Text.RegularExpressions
{
  // token 0x020000B9
  internal sealed class RegexReplacement
  {
    // 0x04000346
    string _rep;
    // 0x04000347
    System.Collections.Generic.List<string> _strings;
    // 0x04000348
    System.Collections.Generic.List<int> _rules;
    // 0x0600044C  slot 65535  RVA 0x04E46A14
    internal void .ctor(string rep, System.Text.RegularExpressions.RegexNode concat, System.Collections.Hashtable _caps);
    // 0x0600044D  slot 65535  RVA 0x04E4B90C
    private void ReplacementImpl(System.Text.StringBuilder sb, System.Text.RegularExpressions.Match match);
    // 0x0600044E  slot 65535  RVA 0x04E4BAAC
    private void ReplacementImplRTL(System.Collections.Generic.List<string> al, System.Text.RegularExpressions.Match match);
    // 0x0600044F  slot 65535  RVA 0x04E4BC6C
    internal string get_Pattern();
    // 0x06000450  slot 65535  RVA 0x04E4BC74
    internal string Replace(System.Text.RegularExpressions.Regex regex, string input, int count, int startat);
    // 0x06000451  slot 65535  RVA 0x04E4C02C
    internal static string Replace(System.Text.RegularExpressions.MatchEvaluator evaluator, System.Text.RegularExpressions.Regex regex, string input, int count, int startat);
    // 0x1700009A
    public T Pattern { get; set; }
  }
}

namespace System.Text.RegularExpressions
{
  // token 0x020000BA
  public interface RegexRunner
  {
    // 0x04000349
    int runtextbeg;
    // 0x0400034A
    int runtextend;
    // 0x0400034B
    int runtextstart;
    // 0x0400034C
    string runtext;
    // 0x0400034D
    int runtextpos;
    // 0x0400034E
    int[] runtrack;
    // 0x0400034F
    int runtrackpos;
    // 0x04000350
    int[] runstack;
    // 0x04000351
    int runstackpos;
    // 0x04000352
    int[] runcrawl;
    // 0x04000353
    int runcrawlpos;
    // 0x04000354
    int runtrackcount;
    // 0x04000355
    System.Text.RegularExpressions.Match runmatch;
    // 0x04000356
    System.Text.RegularExpressions.Regex runregex;
    // 0x04000357
    int timeout;
    // 0x04000358
    bool ignoreTimeout;
    // 0x04000359
    int timeoutOccursAt;
    // 0x0400035A
    int TimeoutCheckFrequency;
    // 0x0400035B
    int timeoutChecksToSkip;
    // 0x06000452  slot 65535  RVA 0x04E41DE8
    protected internal void .ctor();
    // 0x06000453  slot 65535  RVA 0x04E4C468
    protected internal System.Text.RegularExpressions.Match Scan(System.Text.RegularExpressions.Regex regex, string text, int textbeg, int textend, int textstart, int prevlen, bool quick, System.TimeSpan timeout);
    // 0x06000454  slot 65535  RVA 0x04E4C7D0
    private void StartTimeoutWatch();
    // 0x06000455  slot 65535  RVA 0x04E44040
    protected void CheckTimeout();
    // 0x06000456  slot 65535  RVA 0x04E4CA44
    private void DoCheckTimeout();
    // 0x06000457  slot 4  no body
    protected virtual void Go();
    // 0x06000458  slot 5  no body
    protected virtual bool FindFirstChar();
    // 0x06000459  slot 6  no body
    protected virtual void InitTrackCount();
    // 0x0600045A  slot 65535  RVA 0x04E4C814
    private void InitMatch();
    // 0x0600045B  slot 65535  RVA 0x04E4C9F4
    private System.Text.RegularExpressions.Match TidyMatch(bool quick);
    // 0x0600045C  slot 65535  RVA 0x04E41F20
    protected void EnsureStorage();
    // 0x0600045D  slot 65535  RVA 0x04E44278
    protected bool IsBoundary(int index, int startpos, int endpos);
    // 0x0600045E  slot 65535  RVA 0x04E44394
    protected bool IsECMABoundary(int index, int startpos, int endpos);
    // 0x0600045F  slot 65535  RVA 0x04E4CBCC
    protected void DoubleTrack();
    // 0x06000460  slot 65535  RVA 0x04E4CB28
    protected void DoubleStack();
    // 0x06000461  slot 65535  RVA 0x04E4CC70
    protected void DoubleCrawl();
    // 0x06000462  slot 65535  RVA 0x04E4CD14
    protected void Crawl(int i);
    // 0x06000463  slot 65535  RVA 0x04E4CD7C
    protected int Popcrawl();
    // 0x06000464  slot 65535  RVA 0x04E44254
    protected int Crawlpos();
    // 0x06000465  slot 65535  RVA 0x04E441AC
    protected void Capture(int capnum, int start, int end);
    // 0x06000466  slot 65535  RVA 0x04E44088
    protected void TransferCapture(int capnum, int uncapnum, int start, int end);
    // 0x06000467  slot 65535  RVA 0x04E44218
    protected void Uncapture();
    // 0x06000468  slot 65535  RVA 0x04E44068
    protected bool IsMatched(int cap);
    // 0x06000469  slot 65535  RVA 0x04E444B0
    protected int MatchIndex(int cap);
    // 0x0600046A  slot 65535  RVA 0x04E444D0
    protected int MatchLength(int cap);
  }
}

namespace System.Text.RegularExpressions
{
  // token 0x020000BB
  public interface RegexRunnerFactory
  {
    // 0x0600046B  slot 4  no body
    protected internal virtual System.Text.RegularExpressions.RegexRunner CreateInstance();
  }
}

namespace System.Text.RegularExpressions
{
  // token 0x020000BC
  internal sealed class RegexTree
  {
    // 0x0400035C
    System.Text.RegularExpressions.RegexNode _root;
    // 0x0400035D
    System.Collections.Hashtable _caps;
    // 0x0400035E
    int[] _capnumlist;
    // 0x0400035F
    System.Collections.Hashtable _capnames;
    // 0x04000360
    string[] _capslist;
    // 0x04000361
    System.Text.RegularExpressions.RegexOptions _options;
    // 0x04000362
    int _captop;
    // 0x0600046C  slot 65535  RVA 0x04E466FC
    internal void .ctor(System.Text.RegularExpressions.RegexNode root, System.Collections.Hashtable caps, int[] capnumlist, int captop, System.Collections.Hashtable capnames, string[] capslist, System.Text.RegularExpressions.RegexOptions opts);
  }
}

namespace System.Text.RegularExpressions
{
  // token 0x020000BD
  internal sealed class RegexWriter
  {
    // 0x04000363
    int[] _intStack;
    // 0x04000364
    int _depth;
    // 0x04000365
    int[] _emitted;
    // 0x04000366
    int _curpos;
    // 0x04000367
    System.Collections.Generic.Dictionary<string, int> _stringhash;
    // 0x04000368
    System.Collections.Generic.List<string> _stringtable;
    // 0x04000369
    bool _counting;
    // 0x0400036A
    int _count;
    // 0x0400036B
    int _trackcount;
    // 0x0400036C
    System.Collections.Hashtable _caps;
    // 0x0600046D  slot 65535  RVA 0x04E4CDC4
    internal static System.Text.RegularExpressions.RegexCode Write(System.Text.RegularExpressions.RegexTree t);
    // 0x0600046E  slot 65535  RVA 0x04E4CE28
    private void .ctor();
    // 0x0600046F  slot 65535  RVA 0x04E4D2F0
    internal void PushInt(int I);
    // 0x06000470  slot 65535  RVA 0x04E4D3CC
    internal bool EmptyStack();
    // 0x06000471  slot 65535  RVA 0x04E4D3DC
    internal int PopInt();
    // 0x06000472  slot 65535  RVA 0x04E4D424
    internal int CurPos();
    // 0x06000473  slot 65535  RVA 0x04E4D42C
    internal void PatchJump(int Offset, int jumpDest);
    // 0x06000474  slot 65535  RVA 0x04E4D46C
    internal void Emit(int op);
    // 0x06000475  slot 65535  RVA 0x04E4D504
    internal void Emit(int op, int opd1);
    // 0x06000476  slot 65535  RVA 0x04E4D5C4
    internal void Emit(int op, int opd1, int opd2);
    // 0x06000477  slot 65535  RVA 0x04E4D6AC
    internal int StringCode(string str);
    // 0x06000478  slot 65535  RVA 0x04E4D7F0
    internal System.ArgumentException MakeException(string message);
    // 0x06000479  slot 65535  RVA 0x04E4D850
    internal int MapCapnum(int capnum);
    // 0x0600047A  slot 65535  RVA 0x04E4CF18
    internal System.Text.RegularExpressions.RegexCode RegexCodeFromRegexTree(System.Text.RegularExpressions.RegexTree tree);
    // 0x0600047B  slot 65535  RVA 0x04E4D908
    internal void EmitFragment(int nodetype, System.Text.RegularExpressions.RegexNode node, int CurIndex);
  }
}

namespace System.Diagnostics
{
  // token 0x020000BE
  public class BooleanSwitch : System.Diagnostics.Switch
  {
    // 0x0600047C  slot 65535  RVA 0x03900B68
    public void .ctor(string displayName, string description);
  }
}

namespace System.Diagnostics
{
  // token 0x020000BF
  public interface Switch
  {
    // 0x0400036D
    string description;
    // 0x0400036E
    string displayName;
    // 0x0400036F
    string switchValueString;
    // 0x04000370
    string defaultValue;
    // 0x04000371
    System.Collections.Generic.List<System.WeakReference> switches;
    // 0x04000372
    int s_LastCollectionCount;
    // 0x0600047D  slot 65535  RVA 0x02FD58A8
    protected void .ctor(string displayName, string description);
    // 0x0600047E  slot 65535  RVA 0x02FD590C
    protected void .ctor(string displayName, string description, string defaultSwitchValue);
    // 0x0600047F  slot 65535  RVA 0x02FD5AF8
    private static void _pruneCachedSwitches();
    // 0x06000480  slot 65535  RVA 0x02FD5FF4
    private static void .cctor();
  }
}

namespace System.Diagnostics
{
  // token 0x020000C0
  public sealed class SwitchLevelAttribute : System.Attribute
  {
    // 0x04000373
    System.Type type;
    // 0x06000481  slot 65535  RVA 0x02FD607C
    public void .ctor(System.Type switchLevelType);
    // 0x06000482  slot 65535  RVA 0x02FD60AC
    public void set_SwitchLevelType(System.Type value);
    // 0x1700009B
    public void SwitchLevelType { get; set; }
  }
}

namespace System.Diagnostics
{
  // token 0x020000C1
  public sealed enum TraceLevel
  {
    // 0x04000374
    int value__;
    // 0x04000375
    System.Diagnostics.TraceLevel Off;
    // 0x04000376
    System.Diagnostics.TraceLevel Error;
    // 0x04000377
    System.Diagnostics.TraceLevel Warning;
    // 0x04000378
    System.Diagnostics.TraceLevel Info;
    // 0x04000379
    System.Diagnostics.TraceLevel Verbose;
  }
}

namespace System.Diagnostics
{
  // token 0x020000C2
  public class TraceSwitch : System.Diagnostics.Switch
  {
    // 0x06000483  slot 65535  RVA 0x02FD9A98
    public void .ctor(string displayName, string description);
  }
}

namespace System.Diagnostics
{
  // token 0x020000C3
  internal class AsyncStreamReader
  {
    // 0x0400037A
    System.IO.Stream stream;
    // 0x0400037B
    System.Text.Encoding encoding;
    // 0x0400037C
    System.Text.Decoder decoder;
    // 0x0400037D
    byte[] byteBuffer;
    // 0x0400037E
    char[] charBuffer;
    // 0x0400037F
    bool cancelOperation;
    // 0x04000380
    System.Threading.ManualResetEvent eofEvent;
    // 0x04000381
    object syncObject;
    // 0x06000484  slot 4  RVA 0x038FCC5C
    public virtual void Close();
    // 0x06000485  slot 5  RVA 0x038FCC6C
    protected virtual void Dispose(bool disposing);
    // 0x06000486  slot 65535  RVA 0x038FCD80
    internal void CancelOperation();
  }
}

  // token 0x020000C5
  private sealed enum StreamReadMode
  {
    // 0x040003A3
    int value__;
    // 0x040003A4
    StreamReadMode undefined;
    // 0x040003A5
    StreamReadMode syncMode;
    // 0x040003A6
    StreamReadMode asyncMode;
  }

  // token 0x020000C6
  private sealed enum State
  {
    // 0x040003A7
    int value__;
    // 0x040003A8
    State HaveId;
    // 0x040003A9
    State IsLocal;
    // 0x040003AA
    State IsNt;
    // 0x040003AB
    State HaveProcessInfo;
    // 0x040003AC
    State Exited;
    // 0x040003AD
    State Associated;
    // 0x040003AE
    State IsWin2k;
    // 0x040003AF
    State HaveNtProcessInfo;
  }

  // token 0x020000C7
  private sealed struct ProcInfo
  {
    // 0x040003B0
    System.IntPtr process_handle;
    // 0x040003B1
    int pid;
    // 0x040003B2
    string[] envVariables;
    // 0x040003B3
    string UserName;
    // 0x040003B4
    string Domain;
    // 0x040003B5
    System.IntPtr Password;
    // 0x040003B6
    bool LoadUserProfile;
  }

namespace System.Diagnostics
{
  // token 0x020000C4
  public class Process : System.ComponentModel.Component
  {
    // 0x04000382
    bool haveProcessId;
    // 0x04000383
    int processId;
    // 0x04000384
    bool haveProcessHandle;
    // 0x04000385
    Microsoft.Win32.SafeHandles.SafeProcessHandle m_processHandle;
    // 0x04000386
    bool isRemoteMachine;
    // 0x04000387
    string machineName;
    // 0x04000388
    int m_processAccess;
    // 0x04000389
    System.Diagnostics.ProcessThreadCollection threads;
    // 0x0400038A
    System.Diagnostics.ProcessModuleCollection modules;
    // 0x0400038B
    bool haveWorkingSetLimits;
    // 0x0400038C
    bool havePriorityClass;
    // 0x0400038D
    System.Diagnostics.ProcessStartInfo startInfo;
    // 0x0400038E
    bool watchForExit;
    // 0x0400038F
    bool watchingForExit;
    // 0x04000390
    System.EventHandler onExited;
    // 0x04000391
    bool exited;
    // 0x04000392
    int exitCode;
    // 0x04000393
    bool signaled;
    // 0x04000394
    bool haveExitTime;
    // 0x04000395
    bool raisedOnExited;
    // 0x04000396
    System.Threading.RegisteredWaitHandle registeredWaitHandle;
    // 0x04000397
    System.Threading.WaitHandle waitHandle;
    // 0x04000398
    System.ComponentModel.ISynchronizeInvoke synchronizingObject;
    // 0x04000399
    System.IO.StreamReader standardOutput;
    // 0x0400039A
    System.IO.StreamWriter standardInput;
    // 0x0400039B
    System.IO.StreamReader standardError;
    // 0x0400039C
    bool disposed;
    // 0x0400039D
    StreamReadMode outputStreamReadMode;
    // 0x0400039E
    StreamReadMode errorStreamReadMode;
    // 0x0400039F
    StreamReadMode inputStreamReadMode;
    // 0x040003A0
    System.Diagnostics.AsyncStreamReader output;
    // 0x040003A1
    System.Diagnostics.AsyncStreamReader error;
    // 0x040003A2
    string process_name;
    // 0x06000487  slot 65535  RVA 0x03A14438
    public void .ctor();
    // 0x06000488  slot 65535  RVA 0x03A144CC
    private void .ctor(string machineName, bool isRemoteMachine, int processId, System.Diagnostics.ProcessInfo processInfo);
    // 0x06000489  slot 65535  RVA 0x03A14578
    private bool get_Associated();
    // 0x0600048A  slot 65535  RVA 0x03A14598
    public bool get_HasExited();
    // 0x0600048B  slot 65535  RVA 0x03A1513C
    public System.IntPtr get_Handle();
    // 0x0600048C  slot 65535  RVA 0x03A15244
    public System.Diagnostics.ProcessStartInfo get_StartInfo();
    // 0x0600048D  slot 65535  RVA 0x03A1532C
    public void set_StartInfo(System.Diagnostics.ProcessStartInfo value);
    // 0x0600048E  slot 65535  RVA 0x03A1538C
    public System.ComponentModel.ISynchronizeInvoke get_SynchronizingObject();
    // 0x0600048F  slot 65535  RVA 0x03A15534
    public System.IO.StreamReader get_StandardOutput();
    // 0x06000490  slot 65535  RVA 0x03A15028
    private void ReleaseProcessHandle(Microsoft.Win32.SafeHandles.SafeProcessHandle handle);
    // 0x06000491  slot 65535  RVA 0x03A155CC
    private void CompletionCallback(object context, bool wasSignaled);
    // 0x06000492  slot 10  RVA 0x03A15704
    protected virtual void Dispose(bool disposing);
    // 0x06000493  slot 65535  RVA 0x03A15750
    public void Close();
    // 0x06000494  slot 65535  RVA 0x03A148B8
    private void EnsureState(State state);
    // 0x06000495  slot 65535  RVA 0x03A158D0
    private void EnsureWatchingForExit();
    // 0x06000496  slot 65535  RVA 0x03A15B1C
    public static System.Diagnostics.Process GetCurrentProcess();
    // 0x06000497  slot 65535  RVA 0x03A15BA0
    protected void OnExited();
    // 0x06000498  slot 65535  RVA 0x03A149E4
    private Microsoft.Win32.SafeHandles.SafeProcessHandle GetProcessHandle(int access, bool throwIfExited);
    // 0x06000499  slot 65535  RVA 0x03A15E20
    private Microsoft.Win32.SafeHandles.SafeProcessHandle GetProcessHandle(int access);
    // 0x0600049A  slot 65535  RVA 0x03A15178
    private Microsoft.Win32.SafeHandles.SafeProcessHandle OpenProcessHandle(int access);
    // 0x0600049B  slot 65535  RVA 0x03A158BC
    public void Refresh();
    // 0x0600049C  slot 65535  RVA 0x03A15E28
    private void SetProcessHandle(Microsoft.Win32.SafeHandles.SafeProcessHandle processHandle);
    // 0x0600049D  slot 65535  RVA 0x03A15E44
    private void SetProcessId(int processId);
    // 0x0600049E  slot 65535  RVA 0x03A15E54
    public bool Start();
    // 0x0600049F  slot 65535  RVA 0x03A17524
    public static System.Diagnostics.Process Start(string fileName);
    // 0x060004A0  slot 65535  RVA 0x03A175C0
    public static System.Diagnostics.Process Start(System.Diagnostics.ProcessStartInfo startInfo);
    // 0x060004A1  slot 65535  RVA 0x03A17684
    public void Kill();
    // 0x060004A2  slot 65535  RVA 0x03A155F0
    private void StopWatchingForExit();
    // 0x060004A3  slot 3  RVA 0x03A1779C
    public virtual string ToString();
    // 0x060004A4  slot 65535  RVA 0x03A17B28
    private static string ProcessName_internal(System.IntPtr handle);
    // 0x060004A5  slot 65535  RVA 0x03A17B2C
    private static string ProcessName_internal(Microsoft.Win32.SafeHandles.SafeProcessHandle handle);
    // 0x060004A6  slot 65535  RVA 0x03A17914
    public string get_ProcessName();
    // 0x060004A7  slot 65535  RVA 0x03A17C0C
    private static bool ShellExecuteEx_internal(System.Diagnostics.ProcessStartInfo startInfo, ProcInfo procInfo);
    // 0x060004A8  slot 65535  RVA 0x03A17C10
    private static bool CreateProcess_internal(System.Diagnostics.ProcessStartInfo startInfo, System.IntPtr stdin, System.IntPtr stdout, System.IntPtr stderr, ProcInfo procInfo);
    // 0x060004A9  slot 65535  RVA 0x03A15FB0
    private bool StartWithShellExecuteEx(System.Diagnostics.ProcessStartInfo startInfo);
    // 0x060004AA  slot 65535  RVA 0x03A17DB8
    private static void CreatePipe(System.IntPtr read, System.IntPtr write, bool writeDirection);
    // 0x060004AB  slot 65535  RVA 0x03A17FAC
    private static bool get_IsWindows();
    // 0x060004AC  slot 65535  RVA 0x03A16304
    private bool StartWithCreateProcess(System.Diagnostics.ProcessStartInfo startInfo);
    // 0x060004AD  slot 65535  RVA 0x03A17C6C
    private static void FillUserInfo(System.Diagnostics.ProcessStartInfo startInfo, ProcInfo procInfo);
    // 0x060004AE  slot 65535  RVA 0x03A15050
    private void RaiseOnExited();
    // 0x1700009C
    public T Associated { get; set; }
    // 0x1700009D
    public T HasExited { get; set; }
    // 0x1700009E
    public T Handle { get; set; }
    // 0x1700009F
    public T StartInfo { get; set; }
    // 0x170000A0
    public T SynchronizingObject { get; set; }
    // 0x170000A1
    public T StandardOutput { get; set; }
    // 0x170000A2
    public FieldType ProcessName { get; set; }
    // 0x170000A3
    public T IsWindows { get; set; }
  }
}

namespace System.Diagnostics
{
  // token 0x020000C8
  internal class ProcessInfo
  {
  }
}

namespace System.Diagnostics
{
  // token 0x020000C9
  public class ProcessModuleCollection : System.Collections.ReadOnlyCollectionBase
  {
  }
}

namespace System.Diagnostics
{
  // token 0x020000CA
  public sealed class ProcessStartInfo
  {
    // 0x040003B7
    string fileName;
    // 0x040003B8
    string arguments;
    // 0x040003B9
    string directory;
    // 0x040003BA
    string verb;
    // 0x040003BB
    System.Diagnostics.ProcessWindowStyle windowStyle;
    // 0x040003BC
    bool errorDialog;
    // 0x040003BD
    System.IntPtr errorDialogParentHandle;
    // 0x040003BE
    bool useShellExecute;
    // 0x040003BF
    string userName;
    // 0x040003C0
    string domain;
    // 0x040003C1
    System.Security.SecureString password;
    // 0x040003C2
    string passwordInClearText;
    // 0x040003C3
    bool loadUserProfile;
    // 0x040003C4
    bool redirectStandardInput;
    // 0x040003C5
    bool redirectStandardOutput;
    // 0x040003C6
    bool redirectStandardError;
    // 0x040003C7
    System.Text.Encoding standardOutputEncoding;
    // 0x040003C8
    System.Text.Encoding standardErrorEncoding;
    // 0x040003C9
    bool createNoWindow;
    // 0x040003CA
    System.WeakReference weakParentProcess;
    // 0x040003CB
    System.Collections.Specialized.StringDictionary environmentVariables;
    // 0x040003CC
    System.Collections.Generic.IDictionary<string, string> environment;
    // 0x040003CD
    string[] empty;
    // 0x060004AF  slot 65535  RVA 0x03A152AC
    internal void .ctor(System.Diagnostics.Process parent);
    // 0x060004B0  slot 65535  RVA 0x03A1758C
    public void .ctor(string fileName);
    // 0x060004B1  slot 65535  RVA 0x03A18538
    public string get_Arguments();
    // 0x060004B2  slot 65535  RVA 0x03A18640
    public void set_Arguments(string value);
    // 0x060004B3  slot 65535  RVA 0x03A18648
    public void set_CreateNoWindow(bool value);
    // 0x060004B4  slot 65535  RVA 0x03A17FF8
    public System.Collections.Specialized.StringDictionary get_EnvironmentVariables();
    // 0x060004B5  slot 65535  RVA 0x03A18654
    public bool get_RedirectStandardInput();
    // 0x060004B6  slot 65535  RVA 0x03A1865C
    public bool get_RedirectStandardOutput();
    // 0x060004B7  slot 65535  RVA 0x03A18664
    public void set_RedirectStandardOutput(bool value);
    // 0x060004B8  slot 65535  RVA 0x03A18670
    public bool get_RedirectStandardError();
    // 0x060004B9  slot 65535  RVA 0x03A18678
    public System.Text.Encoding get_StandardErrorEncoding();
    // 0x060004BA  slot 65535  RVA 0x03A18680
    public System.Text.Encoding get_StandardOutputEncoding();
    // 0x060004BB  slot 65535  RVA 0x03A18688
    public bool get_UseShellExecute();
    // 0x060004BC  slot 65535  RVA 0x03A18690
    public void set_UseShellExecute(bool value);
    // 0x060004BD  slot 65535  RVA 0x03A17C14
    public string get_UserName();
    // 0x060004BE  slot 65535  RVA 0x03A1869C
    public System.Security.SecureString get_Password();
    // 0x060004BF  slot 65535  RVA 0x03A185E8
    public string get_Domain();
    // 0x060004C0  slot 65535  RVA 0x03A186A4
    public bool get_LoadUserProfile();
    // 0x060004C1  slot 65535  RVA 0x03A15F58
    public string get_FileName();
    // 0x060004C2  slot 65535  RVA 0x03A186AC
    public void set_FileName(string value);
    // 0x060004C3  slot 65535  RVA 0x03A18590
    public string get_WorkingDirectory();
    // 0x060004C4  slot 65535  RVA 0x03A17FE8
    internal bool get_HaveEnvVars();
    // 0x060004C5  slot 65535  RVA 0x03A186B4
    private static void .cctor();
    // 0x170000A4
    public T Arguments { get; set; }
    // 0x170000A5
    public void CreateNoWindow { get; set; }
    // 0x170000A6
    public T EnvironmentVariables { get; set; }
    // 0x170000A7
    public T RedirectStandardInput { get; set; }
    // 0x170000A8
    public T RedirectStandardOutput { get; set; }
    // 0x170000A9
    public T RedirectStandardError { get; set; }
    // 0x170000AA
    public T StandardErrorEncoding { get; set; }
    // 0x170000AB
    public T StandardOutputEncoding { get; set; }
    // 0x170000AC
    public TProcessor UseShellExecute { get; set; }
    // 0x170000AD
    public FieldType UserName { get; set; }
    // 0x170000AE
    public ReturnType Password { get; set; }
    // 0x170000AF
    public ReturnType Domain { get; set; }
    // 0x170000B0
    public FieldType LoadUserProfile { get; set; }
    // 0x170000B1
    public FieldType FileName { get; set; }
    // 0x170000B2
    public FieldType WorkingDirectory { get; set; }
    // 0x170000B3
    public ReturnType HaveEnvVars { get; set; }
  }
}

namespace System.Diagnostics
{
  // token 0x020000CB
  public class ProcessThreadCollection : System.Collections.ReadOnlyCollectionBase
  {
  }
}

namespace System.Diagnostics
{
  // token 0x020000CC
  internal class ProcessWaitHandle : System.Threading.WaitHandle
  {
    // 0x060004C6  slot 65535  RVA 0x03A14EC4
    internal void .ctor(Microsoft.Win32.SafeHandles.SafeProcessHandle processHandle);
  }
}

namespace System.Diagnostics
{
  // token 0x020000CD
  public class MonitoringDescriptionAttribute : System.ComponentModel.DescriptionAttribute
  {
    // 0x060004C7  slot 65535  RVA 0x03032FF8
    public void .ctor(string description);
    // 0x060004C8  slot 7  RVA 0x0303306C
    public virtual string get_Description();
    // 0x170000B4
    public T Description { get; set; }
  }
}

namespace System.Diagnostics
{
  // token 0x020000CE
  public sealed enum ProcessWindowStyle
  {
    // 0x040003CE
    int value__;
    // 0x040003CF
    System.Diagnostics.ProcessWindowStyle Hidden;
    // 0x040003D0
    System.Diagnostics.ProcessWindowStyle Maximized;
    // 0x040003D1
    System.Diagnostics.ProcessWindowStyle Minimized;
    // 0x040003D2
    System.Diagnostics.ProcessWindowStyle Normal;
  }
}

namespace System.Diagnostics
{
  // token 0x020000CF
  public class Stopwatch
  {
    // 0x040003D3
    long Frequency;
    // 0x040003D4
    bool IsHighResolution;
    // 0x040003D5
    long elapsed;
    // 0x040003D6
    long started;
    // 0x040003D7
    bool is_running;
    // 0x060004C9  slot 65535  RVA 0x02FD48E4
    public static long GetTimestamp();
    // 0x060004CA  slot 65535  RVA 0x02FD48E8
    public void .ctor();
    // 0x060004CB  slot 65535  RVA 0x02FD48F0
    public System.TimeSpan get_Elapsed();
    // 0x060004CC  slot 65535  RVA 0x02FD4A90
    public long get_ElapsedMilliseconds();
    // 0x060004CD  slot 65535  RVA 0x02FD4A14
    public long get_ElapsedTicks();
    // 0x060004CE  slot 65535  RVA 0x02FD4BC0
    public void Start();
    // 0x060004CF  slot 65535  RVA 0x02FD4C34
    public void Stop();
    // 0x060004D0  slot 65535  RVA 0x02FD4CB8
    private static void .cctor();
    // 0x170000B5
    public T Elapsed { get; set; }
    // 0x170000B6
    public T ElapsedMilliseconds { get; set; }
    // 0x170000B7
    public T ElapsedTicks { get; set; }
  }
}

namespace System.Diagnostics.CodeAnalysis
{
  // token 0x020000D0
  public sealed class ExcludeFromCodeCoverageAttribute : System.Attribute
  {
    // 0x060004D1  slot 65535  RVA 0x032B4A20
    public void .ctor();
  }
}

namespace System.ComponentModel
{
  // token 0x020000D1
  public class ArrayConverter : System.ComponentModel.CollectionConverter
  {
    // 0x060004D2  slot 7  RVA 0x038FAC84
    public virtual object ConvertTo(System.ComponentModel.ITypeDescriptorContext context, System.Globalization.CultureInfo culture, object value, System.Type destinationType);
    // 0x060004D3  slot 65535  RVA 0x038FB054
    public void .ctor();
  }
}

namespace System.ComponentModel
{
  // token 0x020000D2
  internal class ArraySubsetEnumerator
  {
    // 0x040003D8
    System.Array array;
    // 0x040003D9
    int total;
    // 0x040003DA
    int current;
    // 0x060004D4  slot 65535  RVA 0x038FB130
    public void .ctor(System.Array array, int count);
    // 0x060004D5  slot 4  RVA 0x038FB170
    public virtual sealed bool MoveNext();
    // 0x060004D6  slot 6  RVA 0x038FB198
    public virtual sealed void Reset();
    // 0x060004D7  slot 5  RVA 0x038FB1A4
    public virtual sealed object get_Current();
    // 0x170000B8
    public T Current { get; set; }
  }
}

  // token 0x020000D4
  private sealed struct AttributeEntry
  {
    // 0x040003E1
    System.Type type;
    // 0x040003E2
    int index;
  }

namespace System.ComponentModel
{
  // token 0x020000D3
  public class AttributeCollection
  {
    // 0x040003DB
    System.ComponentModel.AttributeCollection Empty;
    // 0x040003DC
    System.Collections.Hashtable _defaultAttributes;
    // 0x040003DD
    System.Attribute[] _attributes;
    // 0x040003DE
    object internalSyncObject;
    // 0x040003DF
    AttributeEntry[] _foundAttributeTypes;
    // 0x040003E0
    int _index;
    // 0x060004D8  slot 65535  RVA 0x038FCE38
    public void .ctor(System.Attribute[] attributes);
    // 0x060004D9  slot 9  RVA 0x038FCF40
    protected virtual System.Attribute[] get_Attributes();
    // 0x060004DA  slot 65535  RVA 0x038FCF48
    public int get_Count();
    // 0x060004DB  slot 10  RVA 0x038FCF70
    public virtual System.Attribute get_Item(System.Type attributeType);
    // 0x060004DC  slot 65535  RVA 0x038FDA28
    public bool Contains(System.Attribute attribute);
    // 0x060004DD  slot 65535  RVA 0x038FD4F8
    protected System.Attribute GetDefaultAttribute(System.Type attributeType);
    // 0x060004DE  slot 65535  RVA 0x038FDA94
    public System.Collections.IEnumerator GetEnumerator();
    // 0x060004DF  slot 5  RVA 0x038FDABC
    private virtual sealed int System.Collections.ICollection.get_Count();
    // 0x060004E0  slot 7  RVA 0x038FDAE4
    private virtual sealed bool System.Collections.ICollection.get_IsSynchronized();
    // 0x060004E1  slot 6  RVA 0x038FDAEC
    private virtual sealed object System.Collections.ICollection.get_SyncRoot();
    // 0x060004E2  slot 4  RVA 0x038FDAF4
    public virtual sealed void CopyTo(System.Array array, int index);
    // 0x060004E3  slot 8  RVA 0x038FDB64
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x060004E4  slot 65535  RVA 0x038FDB68
    private static void .cctor();
    // 0x170000B9
    public T Attributes { get; set; }
    // 0x170000BA
    public T Count { get; set; }
    // 0x170000BB
    public T Item { get; set; }
    // 0x170000BC
    public T System.Collections.ICollection.Count { get; set; }
    // 0x170000BD
    public T System.Collections.ICollection.IsSynchronized { get; set; }
    // 0x170000BE
    public T System.Collections.ICollection.SyncRoot { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x020000D5
  public class AttributeProviderAttribute : System.Attribute
  {
    // 0x040003E3
    string _typeName;
    // 0x040003E4
    string _propertyName;
    // 0x060004E5  slot 65535  RVA 0x038FDBFC
    public string get_TypeName();
    // 0x060004E6  slot 65535  RVA 0x038FDC04
    public string get_PropertyName();
    // 0x170000BF
    public T TypeName { get; set; }
    // 0x170000C0
    public T PropertyName { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x020000D6
  public class BooleanConverter : System.ComponentModel.TypeConverter
  {
    // 0x040003E5
    StandardValuesCollection values;
    // 0x060004E7  slot 4  RVA 0x03900824
    public virtual bool CanConvertFrom(System.ComponentModel.ITypeDescriptorContext context, System.Type sourceType);
    // 0x060004E8  slot 6  RVA 0x039008EC
    public virtual object ConvertFrom(System.ComponentModel.ITypeDescriptorContext context, System.Globalization.CultureInfo culture, object value);
    // 0x060004E9  slot 65535  RVA 0x03900B60
    public void .ctor();
  }
}

namespace System.ComponentModel
{
  // token 0x020000D7
  public sealed class BrowsableAttribute : System.Attribute
  {
    // 0x040003E6
    System.ComponentModel.BrowsableAttribute Yes;
    // 0x040003E7
    System.ComponentModel.BrowsableAttribute No;
    // 0x040003E8
    System.ComponentModel.BrowsableAttribute Default;
    // 0x040003E9
    bool browsable;
    // 0x060004EA  slot 65535  RVA 0x03900BE4
    public void .ctor(bool browsable);
    // 0x060004EB  slot 65535  RVA 0x03900C1C
    public bool get_Browsable();
    // 0x060004EC  slot 0  RVA 0x03900C24
    public virtual bool Equals(object obj);
    // 0x060004ED  slot 2  RVA 0x03900CC8
    public virtual int GetHashCode();
    // 0x060004EE  slot 6  RVA 0x03900CD4
    public virtual bool IsDefaultAttribute();
    // 0x060004EF  slot 65535  RVA 0x03900D48
    private static void .cctor();
    // 0x170000C1
    public T Browsable { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x020000D8
  public class ByteConverter : System.ComponentModel.BaseNumberConverter
  {
    // 0x060004F0  slot 9  RVA 0x039011F4
    internal abstract System.Type get_TargetType();
    // 0x060004F1  slot 10  RVA 0x0390126C
    internal abstract object FromString(string value, int radix);
    // 0x060004F2  slot 11  RVA 0x0390130C
    internal abstract object FromString(string value, System.Globalization.NumberFormatInfo formatInfo);
    // 0x060004F3  slot 13  RVA 0x03901384
    internal abstract string ToString(object value, System.Globalization.NumberFormatInfo formatInfo);
    // 0x170000C2
    public T TargetType { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x020000D9
  public class CategoryAttribute : System.Attribute
  {
    // 0x040003EA
    System.ComponentModel.CategoryAttribute defAttr;
    // 0x040003EB
    bool localized;
    // 0x040003EC
    string categoryValue;
    // 0x060004F4  slot 65535  RVA 0x03907208
    public static System.ComponentModel.CategoryAttribute get_Default();
    // 0x060004F5  slot 65535  RVA 0x03907290
    public void .ctor();
    // 0x060004F6  slot 65535  RVA 0x039072EC
    public void .ctor(string category);
    // 0x060004F7  slot 65535  RVA 0x0390731C
    public string get_Category();
    // 0x060004F8  slot 0  RVA 0x0390736C
    public virtual bool Equals(object obj);
    // 0x060004F9  slot 2  RVA 0x039074D0
    public virtual int GetHashCode();
    // 0x060004FA  slot 7  RVA 0x0390752C
    protected virtual string GetLocalizedString(string value);
    // 0x060004FB  slot 6  RVA 0x039078A8
    public virtual bool IsDefaultAttribute();
    // 0x170000C3
    public T Default { get; set; }
    // 0x170000C4
    public T Category { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x020000DA
  public class CharConverter : System.ComponentModel.TypeConverter
  {
  }
}

namespace System.ComponentModel
{
  // token 0x020000DB
  public sealed enum CollectionChangeAction
  {
    // 0x040003ED
    int value__;
    // 0x040003EE
    System.ComponentModel.CollectionChangeAction Add;
    // 0x040003EF
    System.ComponentModel.CollectionChangeAction Remove;
    // 0x040003F0
    System.ComponentModel.CollectionChangeAction Refresh;
  }
}

namespace System.ComponentModel
{
  // token 0x020000DC
  public class CollectionChangeEventArgs : System.EventArgs
  {
    // 0x040003F1
    System.ComponentModel.CollectionChangeAction action;
    // 0x040003F2
    object element;
    // 0x060004FC  slot 65535  RVA 0x03909DA0
    public void .ctor(System.ComponentModel.CollectionChangeAction action, object element);
    // 0x060004FD  slot 4  RVA 0x03909E20
    public virtual System.ComponentModel.CollectionChangeAction get_Action();
    // 0x060004FE  slot 5  RVA 0x03909E28
    public virtual object get_Element();
    // 0x170000C5
    public T Action { get; set; }
    // 0x170000C6
    public T Element { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x020000DD
  public sealed class CollectionChangeEventHandler : System.MulticastDelegate
  {
    // 0x060004FF  slot 65535  RVA 0x03909E30
    public void .ctor(object object, System.IntPtr method);
    // 0x06000500  slot 13  RVA 0x03909E90
    public virtual void Invoke(object sender, System.ComponentModel.CollectionChangeEventArgs e);
    // 0x06000501  slot 14  RVA 0x0390A224
    public virtual System.IAsyncResult BeginInvoke(object sender, System.ComponentModel.CollectionChangeEventArgs e, System.AsyncCallback callback, object object);
    // 0x06000502  slot 15  RVA 0x0390A254
    public virtual void EndInvoke(System.IAsyncResult result);
  }
}

namespace System.ComponentModel
{
  // token 0x020000DE
  public class CollectionConverter : System.ComponentModel.TypeConverter
  {
    // 0x06000503  slot 7  RVA 0x038FAEC0
    public virtual object ConvertTo(System.ComponentModel.ITypeDescriptorContext context, System.Globalization.CultureInfo culture, object value, System.Type destinationType);
    // 0x06000504  slot 65535  RVA 0x038FB05C
    public void .ctor();
  }
}

namespace System.ComponentModel
{
  // token 0x020000DF
  public class Component : System.MarshalByRefObject
  {
    // 0x040003F3
    object EventDisposed;
    // 0x040003F4
    System.ComponentModel.ISite site;
    // 0x040003F5
    System.ComponentModel.EventHandlerList events;
    // 0x06000505  slot 1  RVA 0x0390AAB4
    protected virtual void Finalize();
    // 0x06000506  slot 8  RVA 0x0390AB28
    protected virtual bool get_CanRaiseEvents();
    // 0x06000507  slot 65535  RVA 0x0390AB30
    internal bool get_CanRaiseEventsInternal();
    // 0x06000508  slot 9  RVA 0x0390AB3C
    public virtual System.ComponentModel.ISite get_Site();
    // 0x06000509  slot 7  RVA 0x0390AB44
    public virtual sealed void Dispose();
    // 0x0600050A  slot 10  RVA 0x0390ABBC
    protected virtual void Dispose(bool disposing);
    // 0x0600050B  slot 11  RVA 0x0390AEEC
    protected virtual object GetService(System.Type service);
    // 0x0600050C  slot 65535  RVA 0x0390AFB8
    protected bool get_DesignMode();
    // 0x0600050D  slot 3  RVA 0x0390B074
    public virtual string ToString();
    // 0x0600050E  slot 65535  RVA 0x0390B1B0
    public void .ctor();
    // 0x0600050F  slot 65535  RVA 0x0390B1B8
    private static void .cctor();
    // 0x170000C7
    public T CanRaiseEvents { get; set; }
    // 0x170000C8
    public T CanRaiseEventsInternal { get; set; }
    // 0x170000C9
    public T Site { get; set; }
    // 0x170000CA
    public T DesignMode { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x020000E0
  public class ComponentCollection : System.Collections.ReadOnlyCollectionBase
  {
    // 0x06000510  slot 11  RVA 0x0390B22C
    public virtual System.ComponentModel.IComponent get_Item(string name);
    // 0x170000CB
    public T Item { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x020000E1
  public class ComponentConverter : System.ComponentModel.ReferenceConverter
  {
    // 0x06000511  slot 65535  RVA 0x0390B7AC
    public void .ctor(System.Type type);
  }
}

namespace System.ComponentModel
{
  // token 0x020000E2
  public class CultureInfoConverter : System.ComponentModel.TypeConverter
  {
  }
}

namespace System.ComponentModel
{
  // token 0x020000E3
  public interface CustomTypeDescriptor
  {
    // 0x040003F6
    System.ComponentModel.ICustomTypeDescriptor _parent;
    // 0x06000512  slot 65535  RVA 0x032A588C
    protected void .ctor();
    // 0x06000513  slot 65535  RVA 0x032A5894
    protected void .ctor(System.ComponentModel.ICustomTypeDescriptor parent);
    // 0x06000514  slot 9  RVA 0x032A58C0
    public virtual System.ComponentModel.AttributeCollection GetAttributes();
    // 0x06000515  slot 10  RVA 0x032A59AC
    public virtual System.ComponentModel.TypeConverter GetConverter();
    // 0x06000516  slot 11  RVA 0x032A5A90
    public virtual System.ComponentModel.PropertyDescriptorCollection GetProperties();
    // 0x06000517  slot 12  RVA 0x032A5B80
    public virtual System.ComponentModel.PropertyDescriptorCollection GetProperties(System.Attribute[] attributes);
    // 0x06000518  slot 13  RVA 0x032A5C84
    public virtual object GetPropertyOwner(System.ComponentModel.PropertyDescriptor pd);
  }
}

namespace System.ComponentModel
{
  // token 0x020000E4
  public class DateTimeConverter : System.ComponentModel.TypeConverter
  {
  }
}

namespace System.ComponentModel
{
  // token 0x020000E5
  public class DateTimeOffsetConverter : System.ComponentModel.TypeConverter
  {
  }
}

namespace System.ComponentModel
{
  // token 0x020000E6
  public class DecimalConverter : System.ComponentModel.BaseNumberConverter
  {
    // 0x06000519  slot 8  RVA 0x032A5ED0
    internal abstract bool get_AllowHex();
    // 0x0600051A  slot 9  RVA 0x032A5ED8
    internal abstract System.Type get_TargetType();
    // 0x0600051B  slot 5  RVA 0x032A5F50
    public virtual bool CanConvertTo(System.ComponentModel.ITypeDescriptorContext context, System.Type destinationType);
    // 0x0600051C  slot 7  RVA 0x032A6018
    public virtual object ConvertTo(System.ComponentModel.ITypeDescriptorContext context, System.Globalization.CultureInfo culture, object value, System.Type destinationType);
    // 0x0600051D  slot 10  RVA 0x032A6374
    internal abstract object FromString(string value, int radix);
    // 0x0600051E  slot 11  RVA 0x032A644C
    internal abstract object FromString(string value, System.Globalization.NumberFormatInfo formatInfo);
    // 0x0600051F  slot 13  RVA 0x032A64E4
    internal abstract string ToString(object value, System.Globalization.NumberFormatInfo formatInfo);
    // 0x06000520  slot 65535  RVA 0x032A659C
    public void .ctor();
    // 0x170000CC
    public T AllowHex { get; set; }
    // 0x170000CD
    public T TargetType { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x020000E7
  public sealed class DefaultEventAttribute : System.Attribute
  {
    // 0x040003F7
    string name;
    // 0x040003F8
    System.ComponentModel.DefaultEventAttribute Default;
    // 0x06000521  slot 65535  RVA 0x032A65A4
    public void .ctor(string name);
    // 0x06000522  slot 65535  RVA 0x032A65D0
    public string get_Name();
    // 0x06000523  slot 0  RVA 0x032A65D8
    public virtual bool Equals(object obj);
    // 0x06000524  slot 2  RVA 0x032A6668
    public virtual int GetHashCode();
    // 0x06000525  slot 65535  RVA 0x032A6670
    private static void .cctor();
    // 0x170000CE
    public T Name { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x020000E8
  public sealed class DefaultPropertyAttribute : System.Attribute
  {
    // 0x040003F9
    string name;
    // 0x040003FA
    System.ComponentModel.DefaultPropertyAttribute Default;
    // 0x06000526  slot 65535  RVA 0x032A66D4
    public void .ctor(string name);
    // 0x06000527  slot 65535  RVA 0x032A6700
    public string get_Name();
    // 0x06000528  slot 0  RVA 0x032A6708
    public virtual bool Equals(object obj);
    // 0x06000529  slot 2  RVA 0x032A6798
    public virtual int GetHashCode();
    // 0x0600052A  slot 65535  RVA 0x032A67A0
    private static void .cctor();
    // 0x170000CF
    public T Name { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x020000E9
  public class DefaultValueAttribute : System.Attribute
  {
    // 0x040003FB
    object value;
    // 0x0600052B  slot 65535  RVA 0x032A6A8C
    public void .ctor(int value);
    // 0x0600052C  slot 65535  RVA 0x032A6AFC
    public void .ctor(long value);
    // 0x0600052D  slot 65535  RVA 0x032A6B6C
    public void .ctor(bool value);
    // 0x0600052E  slot 65535  RVA 0x032A6BDC
    public void .ctor(string value);
    // 0x0600052F  slot 65535  RVA 0x032A6C08
    public void .ctor(object value);
    // 0x06000530  slot 7  RVA 0x032A6C34
    public virtual object get_Value();
    // 0x06000531  slot 0  RVA 0x032A6C3C
    public virtual bool Equals(object obj);
    // 0x06000532  slot 2  RVA 0x032A6D58
    public virtual int GetHashCode();
    // 0x170000D0
    public T Value { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x020000EA
  internal sealed class DelegatingTypeDescriptionProvider : System.ComponentModel.TypeDescriptionProvider
  {
    // 0x040003FC
    System.Type _type;
    // 0x06000533  slot 65535  RVA 0x032A8884
    internal void .ctor(System.Type type);
    // 0x06000534  slot 65535  RVA 0x032A88B0
    internal System.ComponentModel.TypeDescriptionProvider get_Provider();
    // 0x06000535  slot 4  RVA 0x032A8918
    public virtual object CreateInstance(System.IServiceProvider provider, System.Type objectType, System.Type[] argTypes, object[] args);
    // 0x06000536  slot 5  RVA 0x032A896C
    public virtual System.Collections.IDictionary GetCache(object instance);
    // 0x06000537  slot 6  RVA 0x032A89A0
    public virtual System.ComponentModel.ICustomTypeDescriptor GetExtendedTypeDescriptor(object instance);
    // 0x06000538  slot 7  RVA 0x032A89D4
    protected internal virtual System.ComponentModel.IExtenderProvider[] GetExtenderProviders(object instance);
    // 0x06000539  slot 8  RVA 0x032A8A08
    public virtual System.Type GetReflectionType(System.Type objectType, object instance);
    // 0x0600053A  slot 9  RVA 0x032A8A44
    public virtual System.ComponentModel.ICustomTypeDescriptor GetTypeDescriptor(System.Type objectType, object instance);
    // 0x170000D1
    public T Provider { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x020000EB
  public class DescriptionAttribute : System.Attribute
  {
    // 0x040003FD
    System.ComponentModel.DescriptionAttribute Default;
    // 0x040003FE
    string description;
    // 0x0600053B  slot 65535  RVA 0x032A8A80
    public void .ctor();
    // 0x0600053C  slot 65535  RVA 0x032A8AE0
    public void .ctor(string description);
    // 0x0600053D  slot 7  RVA 0x032A8B0C
    public virtual string get_Description();
    // 0x0600053E  slot 65535  RVA 0x032A8B14
    protected string get_DescriptionValue();
    // 0x0600053F  slot 65535  RVA 0x032A8B1C
    protected void set_DescriptionValue(string value);
    // 0x06000540  slot 0  RVA 0x032A8B24
    public virtual bool Equals(object obj);
    // 0x06000541  slot 2  RVA 0x032A8C00
    public virtual int GetHashCode();
    // 0x06000542  slot 6  RVA 0x032A8C2C
    public virtual bool IsDefaultAttribute();
    // 0x06000543  slot 65535  RVA 0x032A8CA0
    private static void .cctor();
    // 0x170000D2
    public T Description { get; set; }
    // 0x170000D3
    public T DescriptionValue { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x020000EC
  public sealed class DesignOnlyAttribute : System.Attribute
  {
    // 0x040003FF
    bool isDesignOnly;
    // 0x04000400
    System.ComponentModel.DesignOnlyAttribute Yes;
    // 0x04000401
    System.ComponentModel.DesignOnlyAttribute No;
    // 0x04000402
    System.ComponentModel.DesignOnlyAttribute Default;
    // 0x06000544  slot 65535  RVA 0x032A8CFC
    public void .ctor(bool isDesignOnly);
    // 0x06000545  slot 65535  RVA 0x032A8D2C
    public bool get_IsDesignOnly();
    // 0x06000546  slot 6  RVA 0x032A8D34
    public virtual bool IsDefaultAttribute();
    // 0x06000547  slot 0  RVA 0x032A8DC0
    public virtual bool Equals(object obj);
    // 0x06000548  slot 2  RVA 0x032A8E64
    public virtual int GetHashCode();
    // 0x06000549  slot 65535  RVA 0x032A8E70
    private static void .cctor();
    // 0x170000D4
    public T IsDesignOnly { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x020000ED
  public sealed class DesignTimeVisibleAttribute : System.Attribute
  {
    // 0x04000403
    bool visible;
    // 0x04000404
    System.ComponentModel.DesignTimeVisibleAttribute Yes;
    // 0x04000405
    System.ComponentModel.DesignTimeVisibleAttribute No;
    // 0x04000406
    System.ComponentModel.DesignTimeVisibleAttribute Default;
    // 0x0600054A  slot 65535  RVA 0x032A8F08
    public void .ctor(bool visible);
    // 0x0600054B  slot 65535  RVA 0x032A8F38
    public bool get_Visible();
    // 0x0600054C  slot 0  RVA 0x032A8F40
    public virtual bool Equals(object obj);
    // 0x0600054D  slot 2  RVA 0x032A8FE4
    public virtual int GetHashCode();
    // 0x0600054E  slot 6  RVA 0x032A9084
    public virtual bool IsDefaultAttribute();
    // 0x0600054F  slot 65535  RVA 0x032A9110
    private static void .cctor();
    // 0x170000D5
    public T Visible { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x020000EE
  public sealed class DesignerAttribute : System.Attribute
  {
    // 0x04000407
    string designerTypeName;
    // 0x04000408
    string designerBaseTypeName;
    // 0x04000409
    string typeId;
    // 0x06000550  slot 65535  RVA 0x032A91A8
    public void .ctor(string designerTypeName);
    // 0x06000551  slot 65535  RVA 0x032A92A8
    public void .ctor(string designerTypeName, System.Type designerBaseType);
    // 0x06000552  slot 4  RVA 0x032A9360
    public virtual object get_TypeId();
    // 0x06000553  slot 0  RVA 0x032A93F0
    public virtual bool Equals(object obj);
    // 0x06000554  slot 2  RVA 0x032A94A4
    public virtual int GetHashCode();
    // 0x170000D6
    public T TypeId { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x020000EF
  public sealed class DesignerCategoryAttribute : System.Attribute
  {
    // 0x0400040A
    string category;
    // 0x0400040B
    string typeId;
    // 0x0400040C
    System.ComponentModel.DesignerCategoryAttribute Component;
    // 0x0400040D
    System.ComponentModel.DesignerCategoryAttribute Default;
    // 0x0400040E
    System.ComponentModel.DesignerCategoryAttribute Form;
    // 0x0400040F
    System.ComponentModel.DesignerCategoryAttribute Generic;
    // 0x06000555  slot 65535  RVA 0x032A94F8
    public void .ctor();
    // 0x06000556  slot 65535  RVA 0x032A9558
    public void .ctor(string category);
    // 0x06000557  slot 65535  RVA 0x032A9584
    public string get_Category();
    // 0x06000558  slot 4  RVA 0x032A958C
    public virtual object get_TypeId();
    // 0x06000559  slot 0  RVA 0x032A95E4
    public virtual bool Equals(object obj);
    // 0x0600055A  slot 2  RVA 0x032A9684
    public virtual int GetHashCode();
    // 0x0600055B  slot 6  RVA 0x032A96A4
    public virtual bool IsDefaultAttribute();
    // 0x0600055C  slot 65535  RVA 0x032A9728
    private static void .cctor();
    // 0x170000D7
    public T Category { get; set; }
    // 0x170000D8
    public T TypeId { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x020000F0
  public sealed enum DesignerSerializationVisibility
  {
    // 0x04000410
    int value__;
    // 0x04000411
    System.ComponentModel.DesignerSerializationVisibility Hidden;
    // 0x04000412
    System.ComponentModel.DesignerSerializationVisibility Visible;
    // 0x04000413
    System.ComponentModel.DesignerSerializationVisibility Content;
  }
}

namespace System.ComponentModel
{
  // token 0x020000F1
  public sealed class DesignerSerializationVisibilityAttribute : System.Attribute
  {
    // 0x04000414
    System.ComponentModel.DesignerSerializationVisibilityAttribute Content;
    // 0x04000415
    System.ComponentModel.DesignerSerializationVisibilityAttribute Hidden;
    // 0x04000416
    System.ComponentModel.DesignerSerializationVisibilityAttribute Visible;
    // 0x04000417
    System.ComponentModel.DesignerSerializationVisibilityAttribute Default;
    // 0x04000418
    System.ComponentModel.DesignerSerializationVisibility visibility;
    // 0x0600055D  slot 65535  RVA 0x032A9838
    public void .ctor(System.ComponentModel.DesignerSerializationVisibility visibility);
    // 0x0600055E  slot 65535  RVA 0x032A9864
    public System.ComponentModel.DesignerSerializationVisibility get_Visibility();
    // 0x0600055F  slot 0  RVA 0x032A986C
    public virtual bool Equals(object obj);
    // 0x06000560  slot 2  RVA 0x032A9904
    public virtual int GetHashCode();
    // 0x06000561  slot 6  RVA 0x032A990C
    public virtual bool IsDefaultAttribute();
    // 0x06000562  slot 65535  RVA 0x032A9980
    private static void .cctor();
    // 0x170000D9
    public T Visibility { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x020000F2
  public class DisplayNameAttribute : System.Attribute
  {
    // 0x04000419
    System.ComponentModel.DisplayNameAttribute Default;
    // 0x0400041A
    string _displayName;
    // 0x06000563  slot 65535  RVA 0x032AC070
    public void .ctor();
    // 0x06000564  slot 65535  RVA 0x032AC0D0
    public void .ctor(string displayName);
    // 0x06000565  slot 7  RVA 0x032AC0FC
    public virtual string get_DisplayName();
    // 0x06000566  slot 65535  RVA 0x032AC104
    protected string get_DisplayNameValue();
    // 0x06000567  slot 0  RVA 0x032AC10C
    public virtual bool Equals(object obj);
    // 0x06000568  slot 2  RVA 0x032AC1E8
    public virtual int GetHashCode();
    // 0x06000569  slot 6  RVA 0x032AC214
    public virtual bool IsDefaultAttribute();
    // 0x0600056A  slot 65535  RVA 0x032AC288
    private static void .cctor();
    // 0x170000DA
    public T DisplayName { get; set; }
    // 0x170000DB
    public T DisplayNameValue { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x020000F3
  public class DoubleConverter : System.ComponentModel.BaseNumberConverter
  {
    // 0x0600056B  slot 8  RVA 0x032AE23C
    internal abstract bool get_AllowHex();
    // 0x0600056C  slot 9  RVA 0x032AE244
    internal abstract System.Type get_TargetType();
    // 0x0600056D  slot 10  RVA 0x032AE2BC
    internal abstract object FromString(string value, int radix);
    // 0x0600056E  slot 11  RVA 0x032AE390
    internal abstract object FromString(string value, System.Globalization.NumberFormatInfo formatInfo);
    // 0x0600056F  slot 13  RVA 0x032AE41C
    internal abstract string ToString(object value, System.Globalization.NumberFormatInfo formatInfo);
    // 0x06000570  slot 65535  RVA 0x032AE4CC
    public void .ctor();
    // 0x170000DC
    public T AllowHex { get; set; }
    // 0x170000DD
    public T TargetType { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x020000F4
  public sealed class EditorAttribute : System.Attribute
  {
    // 0x0400041B
    string baseTypeName;
    // 0x0400041C
    string typeName;
    // 0x0400041D
    string typeId;
    // 0x06000571  slot 65535  RVA 0x032AE4D4
    public void .ctor(string typeName, string baseTypeName);
    // 0x06000572  slot 4  RVA 0x032AE520
    public virtual object get_TypeId();
    // 0x06000573  slot 0  RVA 0x032AE5B0
    public virtual bool Equals(object obj);
    // 0x06000574  slot 2  RVA 0x032AE664
    public virtual int GetHashCode();
    // 0x170000DE
    public T TypeId { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x020000F5
  public sealed class EditorBrowsableAttribute : System.Attribute
  {
    // 0x0400041E
    System.ComponentModel.EditorBrowsableState browsableState;
    // 0x06000575  slot 65535  RVA 0x032AE66C
    public void .ctor(System.ComponentModel.EditorBrowsableState state);
    // 0x06000576  slot 0  RVA 0x032AE698
    public virtual bool Equals(object obj);
    // 0x06000577  slot 2  RVA 0x032AE730
    public virtual int GetHashCode();
  }
}

namespace System.ComponentModel
{
  // token 0x020000F6
  public sealed enum EditorBrowsableState
  {
    // 0x0400041F
    int value__;
    // 0x04000420
    System.ComponentModel.EditorBrowsableState Always;
    // 0x04000421
    System.ComponentModel.EditorBrowsableState Never;
    // 0x04000422
    System.ComponentModel.EditorBrowsableState Advanced;
  }
}

namespace System.ComponentModel
{
  // token 0x020000F7
  public class EnumConverter : System.ComponentModel.TypeConverter
  {
    // 0x04000423
    StandardValuesCollection values;
    // 0x04000424
    System.Type type;
    // 0x06000578  slot 65535  RVA 0x032B223C
    public void .ctor(System.Type type);
    // 0x06000579  slot 4  RVA 0x032B2268
    public virtual bool CanConvertFrom(System.ComponentModel.ITypeDescriptorContext context, System.Type sourceType);
    // 0x0600057A  slot 5  RVA 0x032B238C
    public virtual bool CanConvertTo(System.ComponentModel.ITypeDescriptorContext context, System.Type destinationType);
    // 0x0600057B  slot 6  RVA 0x032B24B0
    public virtual object ConvertFrom(System.ComponentModel.ITypeDescriptorContext context, System.Globalization.CultureInfo culture, object value);
    // 0x0600057C  slot 7  RVA 0x032B2A44
    public virtual object ConvertTo(System.ComponentModel.ITypeDescriptorContext context, System.Globalization.CultureInfo culture, object value, System.Type destinationType);
  }
}

namespace System.ComponentModel
{
  // token 0x020000F8
  public interface EventDescriptor : System.ComponentModel.MemberDescriptor
  {
  }
}

namespace System.ComponentModel
{
  // token 0x020000F9
  public class EventDescriptorCollection
  {
    // 0x04000425
    System.ComponentModel.EventDescriptor[] events;
    // 0x04000426
    string[] namedSort;
    // 0x04000427
    System.Collections.IComparer comparer;
    // 0x04000428
    bool eventsOwned;
    // 0x04000429
    bool needSort;
    // 0x0400042A
    int eventCount;
    // 0x0400042B
    bool readOnly;
    // 0x0400042C
    System.ComponentModel.EventDescriptorCollection Empty;
    // 0x0600057D  slot 65535  RVA 0x032B3824
    public void .ctor(System.ComponentModel.EventDescriptor[] events);
    // 0x0600057E  slot 65535  RVA 0x032B38B8
    public void .ctor(System.ComponentModel.EventDescriptor[] events, bool readOnly);
    // 0x0600057F  slot 65535  RVA 0x032B38E4
    public int get_Count();
    // 0x06000580  slot 20  RVA 0x032B38EC
    public virtual System.ComponentModel.EventDescriptor get_Item(int index);
    // 0x06000581  slot 65535  RVA 0x032B3A2C
    public int Add(System.ComponentModel.EventDescriptor value);
    // 0x06000582  slot 65535  RVA 0x032B3C14
    public void Clear();
    // 0x06000583  slot 65535  RVA 0x032B3C64
    public bool Contains(System.ComponentModel.EventDescriptor value);
    // 0x06000584  slot 4  RVA 0x032B3CE4
    private virtual sealed void System.Collections.ICollection.CopyTo(System.Array array, int index);
    // 0x06000585  slot 65535  RVA 0x032B397C
    private void EnsureEventsOwned();
    // 0x06000586  slot 65535  RVA 0x032B3B00
    private void EnsureSize(int sizeNeeded);
    // 0x06000587  slot 65535  RVA 0x032B3C80
    public int IndexOf(System.ComponentModel.EventDescriptor value);
    // 0x06000588  slot 65535  RVA 0x032B402C
    public void Insert(int index, System.ComponentModel.EventDescriptor value);
    // 0x06000589  slot 65535  RVA 0x032B4120
    public void Remove(System.ComponentModel.EventDescriptor value);
    // 0x0600058A  slot 65535  RVA 0x032B4198
    public void RemoveAt(int index);
    // 0x0600058B  slot 65535  RVA 0x032B4260
    public System.Collections.IEnumerator GetEnumerator();
    // 0x0600058C  slot 65535  RVA 0x032B3D2C
    protected void InternalSort(string[] names);
    // 0x0600058D  slot 65535  RVA 0x032B4300
    protected void InternalSort(System.Collections.IComparer sorter);
    // 0x0600058E  slot 5  RVA 0x032B4390
    private virtual sealed int System.Collections.ICollection.get_Count();
    // 0x0600058F  slot 7  RVA 0x032B4398
    private virtual sealed bool System.Collections.ICollection.get_IsSynchronized();
    // 0x06000590  slot 6  RVA 0x032B43A0
    private virtual sealed object System.Collections.ICollection.get_SyncRoot();
    // 0x06000591  slot 8  RVA 0x032B43A8
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x06000592  slot 9  RVA 0x032B43AC
    private virtual sealed object System.Collections.IList.get_Item(int index);
    // 0x06000593  slot 10  RVA 0x032B43BC
    private virtual sealed void System.Collections.IList.set_Item(int index, object value);
    // 0x06000594  slot 11  RVA 0x032B4530
    private virtual sealed int System.Collections.IList.Add(object value);
    // 0x06000595  slot 13  RVA 0x032B45C0
    private virtual sealed void System.Collections.IList.Clear();
    // 0x06000596  slot 12  RVA 0x032B45C4
    private virtual sealed bool System.Collections.IList.Contains(object value);
    // 0x06000597  slot 16  RVA 0x032B4660
    private virtual sealed int System.Collections.IList.IndexOf(object value);
    // 0x06000598  slot 17  RVA 0x032B46F0
    private virtual sealed void System.Collections.IList.Insert(int index, object value);
    // 0x06000599  slot 18  RVA 0x032B4788
    private virtual sealed void System.Collections.IList.Remove(object value);
    // 0x0600059A  slot 19  RVA 0x032B4818
    private virtual sealed void System.Collections.IList.RemoveAt(int index);
    // 0x0600059B  slot 14  RVA 0x032B481C
    private virtual sealed bool System.Collections.IList.get_IsReadOnly();
    // 0x0600059C  slot 15  RVA 0x032B4824
    private virtual sealed bool System.Collections.IList.get_IsFixedSize();
    // 0x0600059D  slot 65535  RVA 0x032B482C
    private static void .cctor();
    // 0x170000DF
    public T Count { get; set; }
    // 0x170000E0
    public T Item { get; set; }
    // 0x170000E1
    public FieldType System.Collections.ICollection.Count { get; set; }
    // 0x170000E2
    public FieldType System.Collections.ICollection.IsSynchronized { get; set; }
    // 0x170000E3
    public FieldType System.Collections.ICollection.SyncRoot { get; set; }
    // 0x170000E4
    public ReturnType System.Collections.IList.Item { get; set; }
    // 0x170000E5
    public FieldType System.Collections.IList.IsReadOnly { get; set; }
    // 0x170000E6
    public FieldType System.Collections.IList.IsFixedSize { get; set; }
  }
}

  // token 0x020000FB
  private sealed class ListEntry
  {
    // 0x0400042F
    ListEntry next;
    // 0x04000430
    object key;
    // 0x04000431
    System.Delegate handler;
  }

namespace System.ComponentModel
{
  // token 0x020000FA
  public sealed class EventHandlerList
  {
    // 0x0400042D
    ListEntry head;
    // 0x0400042E
    System.ComponentModel.Component parent;
    // 0x0600059E  slot 65535  RVA 0x032B4894
    public System.Delegate get_Item(object key);
    // 0x0600059F  slot 65535  RVA 0x032B48F8
    private ListEntry Find(object key);
    // 0x170000E7
    public T Item { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x020000FC
  public class ExpandableObjectConverter : System.ComponentModel.TypeConverter
  {
    // 0x060005A0  slot 65535  RVA 0x032B4B94
    public void .ctor();
  }
}

namespace System.ComponentModel
{
  // token 0x020000FD
  internal sealed class ExtendedPropertyDescriptor : System.ComponentModel.PropertyDescriptor
  {
    // 0x04000432
    System.ComponentModel.ReflectPropertyDescriptor extenderInfo;
    // 0x04000433
    System.ComponentModel.IExtenderProvider provider;
    // 0x060005A1  slot 65535  RVA 0x032B4B9C
    public void .ctor(System.ComponentModel.ReflectPropertyDescriptor extenderInfo, System.Type receiverType, System.ComponentModel.IExtenderProvider provider, System.Attribute[] attributes);
    // 0x060005A2  slot 13  RVA 0x032B4DC8
    public virtual System.Type get_ComponentType();
    // 0x060005A3  slot 15  RVA 0x032B4DEC
    public virtual bool get_IsReadOnly();
    // 0x060005A4  slot 16  RVA 0x032B4EF0
    public virtual System.Type get_PropertyType();
    // 0x060005A5  slot 9  RVA 0x032B4F14
    public virtual string get_DisplayName();
    // 0x060005A6  slot 17  RVA 0x032B518C
    public virtual object GetValue(object comp);
    // 0x060005A7  slot 19  RVA 0x032B51B4
    public virtual void SetValue(object component, object value);
    // 0x060005A8  slot 20  RVA 0x032B51E0
    public virtual bool ShouldSerializeValue(object comp);
    // 0x170000E8
    public T ComponentType { get; set; }
    // 0x170000E9
    public T IsReadOnly { get; set; }
    // 0x170000EA
    public T PropertyType { get; set; }
    // 0x170000EB
    public T DisplayName { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x020000FE
  public sealed class ExtenderProvidedPropertyAttribute : System.Attribute
  {
    // 0x04000434
    System.ComponentModel.PropertyDescriptor extenderProperty;
    // 0x04000435
    System.ComponentModel.IExtenderProvider provider;
    // 0x04000436
    System.Type receiverType;
    // 0x060005A9  slot 65535  RVA 0x032B4D4C
    internal static System.ComponentModel.ExtenderProvidedPropertyAttribute Create(System.ComponentModel.PropertyDescriptor extenderProperty, System.Type receiverType, System.ComponentModel.IExtenderProvider provider);
    // 0x060005AA  slot 65535  RVA 0x032B5328
    public void .ctor();
    // 0x060005AB  slot 65535  RVA 0x032B5330
    public System.ComponentModel.IExtenderProvider get_Provider();
    // 0x060005AC  slot 65535  RVA 0x032B5338
    public System.Type get_ReceiverType();
    // 0x060005AD  slot 0  RVA 0x032B5340
    public virtual bool Equals(object obj);
    // 0x060005AE  slot 2  RVA 0x032B5424
    public virtual int GetHashCode();
    // 0x060005AF  slot 6  RVA 0x032B542C
    public virtual bool IsDefaultAttribute();
    // 0x170000EC
    public T Provider { get; set; }
    // 0x170000ED
    public T ReceiverType { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x020000FF
  public class GuidConverter : System.ComponentModel.TypeConverter
  {
  }
}

namespace System.ComponentModel
{
  // token 0x02000100
  public interface IBindingList
  {
  }
}

namespace System.ComponentModel
{
  // token 0x02000101
  public interface IChangeTracking
  {
    // 0x060005B0  slot 0  no body
    public virtual bool get_IsChanged();
    // 0x060005B1  slot 1  no body
    public virtual void AcceptChanges();
    // 0x170000EE
    public T IsChanged { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x02000102
  public interface IComponent
  {
    // 0x060005B2  slot 0  no body
    public virtual System.ComponentModel.ISite get_Site();
    // 0x170000EF
    public T Site { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x02000103
  public interface IContainer
  {
    // 0x060005B3  slot 0  no body
    public virtual System.ComponentModel.ComponentCollection get_Components();
    // 0x060005B4  slot 1  no body
    public virtual void Remove(System.ComponentModel.IComponent component);
    // 0x170000F0
    public T Components { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x02000104
  public interface ICustomTypeDescriptor
  {
    // 0x060005B5  slot 0  no body
    public virtual System.ComponentModel.AttributeCollection GetAttributes();
    // 0x060005B6  slot 1  no body
    public virtual System.ComponentModel.TypeConverter GetConverter();
    // 0x060005B7  slot 2  no body
    public virtual System.ComponentModel.PropertyDescriptorCollection GetProperties();
    // 0x060005B8  slot 3  no body
    public virtual System.ComponentModel.PropertyDescriptorCollection GetProperties(System.Attribute[] attributes);
    // 0x060005B9  slot 4  no body
    public virtual object GetPropertyOwner(System.ComponentModel.PropertyDescriptor pd);
  }
}

namespace System.ComponentModel
{
  // token 0x02000105
  public interface IExtenderProvider
  {
    // 0x060005BA  slot 0  no body
    public virtual bool CanExtend(object extendee);
  }
}

namespace System.ComponentModel
{
  // token 0x02000106
  public interface IRevertibleChangeTracking
  {
    // 0x060005BB  slot 0  no body
    public virtual void RejectChanges();
  }
}

namespace System.ComponentModel
{
  // token 0x02000107
  public interface ISite
  {
    // 0x060005BC  slot 0  no body
    public virtual System.ComponentModel.IContainer get_Container();
    // 0x060005BD  slot 1  no body
    public virtual bool get_DesignMode();
    // 0x060005BE  slot 2  no body
    public virtual string get_Name();
    // 0x170000F1
    public T Container { get; set; }
    // 0x170000F2
    public T DesignMode { get; set; }
    // 0x170000F3
    public T Name { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x02000108
  public interface ISynchronizeInvoke
  {
    // 0x060005BF  slot 0  no body
    public virtual bool get_InvokeRequired();
    // 0x060005C0  slot 1  no body
    public virtual System.IAsyncResult BeginInvoke(System.Delegate method, object[] args);
    // 0x170000F4
    public T InvokeRequired { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x02000109
  public interface ITypeDescriptorContext
  {
    // 0x060005C1  slot 0  no body
    public virtual System.ComponentModel.IContainer get_Container();
    // 0x170000F5
    public T Container { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x0200010A
  public class Int16Converter : System.ComponentModel.BaseNumberConverter
  {
    // 0x060005C2  slot 9  RVA 0x03024364
    internal abstract System.Type get_TargetType();
    // 0x060005C3  slot 10  RVA 0x030243DC
    internal abstract object FromString(string value, int radix);
    // 0x060005C4  slot 11  RVA 0x0302447C
    internal abstract object FromString(string value, System.Globalization.NumberFormatInfo formatInfo);
    // 0x060005C5  slot 13  RVA 0x030244F4
    internal abstract string ToString(object value, System.Globalization.NumberFormatInfo formatInfo);
    // 0x060005C6  slot 65535  RVA 0x030245A4
    public void .ctor();
    // 0x170000F6
    public T TargetType { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x0200010B
  public class Int32Converter : System.ComponentModel.BaseNumberConverter
  {
    // 0x060005C7  slot 9  RVA 0x030245AC
    internal abstract System.Type get_TargetType();
    // 0x060005C8  slot 10  RVA 0x03024624
    internal abstract object FromString(string value, int radix);
    // 0x060005C9  slot 11  RVA 0x030246C4
    internal abstract object FromString(string value, System.Globalization.NumberFormatInfo formatInfo);
    // 0x060005CA  slot 13  RVA 0x0302473C
    internal abstract string ToString(object value, System.Globalization.NumberFormatInfo formatInfo);
    // 0x060005CB  slot 65535  RVA 0x030247EC
    public void .ctor();
    // 0x170000F7
    public T TargetType { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x0200010C
  public class Int64Converter : System.ComponentModel.BaseNumberConverter
  {
    // 0x060005CC  slot 9  RVA 0x030247F4
    internal abstract System.Type get_TargetType();
    // 0x060005CD  slot 10  RVA 0x0302486C
    internal abstract object FromString(string value, int radix);
    // 0x060005CE  slot 11  RVA 0x0302490C
    internal abstract object FromString(string value, System.Globalization.NumberFormatInfo formatInfo);
    // 0x060005CF  slot 13  RVA 0x03024984
    internal abstract string ToString(object value, System.Globalization.NumberFormatInfo formatInfo);
    // 0x060005D0  slot 65535  RVA 0x03024A34
    public void .ctor();
    // 0x170000F8
    public T TargetType { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x0200010D
  public class InvalidEnumArgumentException : System.ArgumentException
  {
    // 0x060005D1  slot 65535  RVA 0x03024AB8
    public void .ctor();
    // 0x060005D2  slot 65535  RVA 0x03024AC4
    public void .ctor(string message);
    // 0x060005D3  slot 65535  RVA 0x03024ACC
    protected void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
  }
}

namespace System.ComponentModel
{
  // token 0x0200010E
  public sealed class ListBindableAttribute : System.Attribute
  {
    // 0x04000437
    System.ComponentModel.ListBindableAttribute Yes;
    // 0x04000438
    System.ComponentModel.ListBindableAttribute No;
    // 0x04000439
    System.ComponentModel.ListBindableAttribute Default;
    // 0x0400043A
    bool listBindable;
    // 0x0400043B
    bool isDefault;
    // 0x060005D4  slot 65535  RVA 0x03026E34
    public void .ctor(bool listBindable);
    // 0x060005D5  slot 65535  RVA 0x03026E64
    public bool get_ListBindable();
    // 0x060005D6  slot 0  RVA 0x03026E6C
    public virtual bool Equals(object obj);
    // 0x060005D7  slot 2  RVA 0x03026F10
    public virtual int GetHashCode();
    // 0x060005D8  slot 6  RVA 0x03026F18
    public virtual bool IsDefaultAttribute();
    // 0x060005D9  slot 65535  RVA 0x03026FA8
    private static void .cctor();
    // 0x170000F9
    public T ListBindable { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x0200010F
  public class ListChangedEventArgs : System.EventArgs
  {
    // 0x0400043C
    System.ComponentModel.ListChangedType listChangedType;
    // 0x0400043D
    int newIndex;
    // 0x0400043E
    int oldIndex;
    // 0x0400043F
    System.ComponentModel.PropertyDescriptor propDesc;
    // 0x060005DA  slot 65535  RVA 0x03027040
    public void .ctor(System.ComponentModel.ListChangedType listChangedType, int newIndex);
    // 0x060005DB  slot 65535  RVA 0x030270D4
    public void .ctor(System.ComponentModel.ListChangedType listChangedType, int newIndex, System.ComponentModel.PropertyDescriptor propDesc);
    // 0x060005DC  slot 65535  RVA 0x03027110
    public void .ctor(System.ComponentModel.ListChangedType listChangedType, System.ComponentModel.PropertyDescriptor propDesc);
    // 0x060005DD  slot 65535  RVA 0x03027048
    public void .ctor(System.ComponentModel.ListChangedType listChangedType, int newIndex, int oldIndex);
    // 0x060005DE  slot 65535  RVA 0x03027190
    public System.ComponentModel.ListChangedType get_ListChangedType();
    // 0x060005DF  slot 65535  RVA 0x03027198
    public int get_NewIndex();
    // 0x060005E0  slot 65535  RVA 0x030271A0
    public int get_OldIndex();
    // 0x170000FA
    public T ListChangedType { get; set; }
    // 0x170000FB
    public T NewIndex { get; set; }
    // 0x170000FC
    public T OldIndex { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x02000110
  public sealed class ListChangedEventHandler : System.MulticastDelegate
  {
    // 0x060005E1  slot 65535  RVA 0x030271A8
    public void .ctor(object object, System.IntPtr method);
    // 0x060005E2  slot 13  RVA 0x03027208
    public virtual void Invoke(object sender, System.ComponentModel.ListChangedEventArgs e);
    // 0x060005E3  slot 14  RVA 0x0302759C
    public virtual System.IAsyncResult BeginInvoke(object sender, System.ComponentModel.ListChangedEventArgs e, System.AsyncCallback callback, object object);
    // 0x060005E4  slot 15  RVA 0x030275CC
    public virtual void EndInvoke(System.IAsyncResult result);
  }
}

namespace System.ComponentModel
{
  // token 0x02000111
  public sealed enum ListChangedType
  {
    // 0x04000440
    int value__;
    // 0x04000441
    System.ComponentModel.ListChangedType Reset;
    // 0x04000442
    System.ComponentModel.ListChangedType ItemAdded;
    // 0x04000443
    System.ComponentModel.ListChangedType ItemDeleted;
    // 0x04000444
    System.ComponentModel.ListChangedType ItemMoved;
    // 0x04000445
    System.ComponentModel.ListChangedType ItemChanged;
    // 0x04000446
    System.ComponentModel.ListChangedType PropertyDescriptorAdded;
    // 0x04000447
    System.ComponentModel.ListChangedType PropertyDescriptorDeleted;
    // 0x04000448
    System.ComponentModel.ListChangedType PropertyDescriptorChanged;
  }
}

namespace System.ComponentModel
{
  // token 0x02000112
  public class MarshalByValueComponent
  {
    // 0x04000449
    object EventDisposed;
    // 0x0400044A
    System.ComponentModel.ISite site;
    // 0x0400044B
    System.ComponentModel.EventHandlerList events;
    // 0x060005E5  slot 65535  RVA 0x0302D1DC
    public void .ctor();
    // 0x060005E6  slot 1  RVA 0x0302D1E4
    protected virtual void Finalize();
    // 0x060005E7  slot 7  RVA 0x0302D258
    public virtual System.ComponentModel.ISite get_Site();
    // 0x060005E8  slot 5  RVA 0x0302D260
    public virtual sealed void Dispose();
    // 0x060005E9  slot 8  RVA 0x0302D2D8
    protected virtual void Dispose(bool disposing);
    // 0x060005EA  slot 9  RVA 0x0302D608
    public virtual object GetService(System.Type service);
    // 0x060005EB  slot 3  RVA 0x0302D6D4
    public virtual string ToString();
    // 0x060005EC  slot 65535  RVA 0x0302D810
    private static void .cctor();
    // 0x170000FD
    public T Site { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x02000113
  public interface MemberDescriptor
  {
    // 0x0400044C
    string name;
    // 0x0400044D
    string displayName;
    // 0x0400044E
    int nameHash;
    // 0x0400044F
    System.ComponentModel.AttributeCollection attributeCollection;
    // 0x04000450
    System.Attribute[] attributes;
    // 0x04000451
    System.Attribute[] originalAttributes;
    // 0x04000452
    bool attributesFiltered;
    // 0x04000453
    bool attributesFilled;
    // 0x04000454
    int metadataVersion;
    // 0x04000455
    string category;
    // 0x04000456
    string description;
    // 0x04000457
    object lockCookie;
    // 0x060005ED  slot 65535  RVA 0x0302F0B4
    protected void .ctor(string name, System.Attribute[] attributes);
    // 0x060005EE  slot 65535  RVA 0x0302F248
    protected void .ctor(System.ComponentModel.MemberDescriptor oldMemberDescriptor, System.Attribute[] newAttributes);
    // 0x060005EF  slot 4  RVA 0x0302F650
    protected virtual System.Attribute[] get_AttributeArray();
    // 0x060005F0  slot 5  RVA 0x0302FEB0
    protected virtual void set_AttributeArray(System.Attribute[] value);
    // 0x060005F1  slot 6  RVA 0x0302FF7C
    public virtual System.ComponentModel.AttributeCollection get_Attributes();
    // 0x060005F2  slot 7  RVA 0x03030070
    public virtual string get_Name();
    // 0x060005F3  slot 8  RVA 0x030300C4
    protected virtual int get_NameHashCode();
    // 0x060005F4  slot 9  RVA 0x030300CC
    public virtual string get_DisplayName();
    // 0x060005F5  slot 65535  RVA 0x0302F67C
    private void CheckAttributesValid();
    // 0x060005F6  slot 10  RVA 0x03030200
    protected virtual System.ComponentModel.AttributeCollection CreateAttributeCollection();
    // 0x060005F7  slot 0  RVA 0x03030278
    public virtual bool Equals(object obj);
    // 0x060005F8  slot 11  RVA 0x030304F0
    protected virtual void FillAttributes(System.Collections.IList attributeList);
    // 0x060005F9  slot 65535  RVA 0x0302F740
    private void FilterAttributesIfNeeded();
    // 0x060005FA  slot 65535  RVA 0x03030600
    protected static System.Reflection.MethodInfo FindMethod(System.Type componentClass, string name, System.Type[] args, System.Type returnType);
    // 0x060005FB  slot 65535  RVA 0x03030608
    protected static System.Reflection.MethodInfo FindMethod(System.Type componentClass, string name, System.Type[] args, System.Type returnType, bool publicOnly);
    // 0x060005FC  slot 2  RVA 0x030306B0
    public virtual int GetHashCode();
    // 0x060005FD  slot 12  RVA 0x030306B8
    protected virtual object GetInvocationTarget(System.Type type, object instance);
    // 0x060005FE  slot 65535  RVA 0x030307D8
    protected static System.ComponentModel.ISite GetSite(object component);
    // 0x170000FE
    public T AttributeArray { get; set; }
    // 0x170000FF
    public T Attributes { get; set; }
    // 0x17000100
    public T Name { get; set; }
    // 0x17000101
    public T NameHashCode { get; set; }
    // 0x17000102
    public T DisplayName { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x02000114
  public class NullableConverter : System.ComponentModel.TypeConverter
  {
  }
}

namespace System.ComponentModel
{
  // token 0x02000115
  public class PropertyChangedEventArgs : System.EventArgs
  {
    // 0x04000458
    string propertyName;
    // 0x060005FF  slot 65535  RVA 0x03A18720
    public void .ctor(string propertyName);
  }
}

namespace System.ComponentModel
{
  // token 0x02000116
  public sealed class PropertyChangedEventHandler : System.MulticastDelegate
  {
    // 0x06000600  slot 65535  RVA 0x03A18798
    public void .ctor(object object, System.IntPtr method);
    // 0x06000601  slot 13  RVA 0x03A187F8
    public virtual void Invoke(object sender, System.ComponentModel.PropertyChangedEventArgs e);
    // 0x06000602  slot 14  RVA 0x03A18B8C
    public virtual System.IAsyncResult BeginInvoke(object sender, System.ComponentModel.PropertyChangedEventArgs e, System.AsyncCallback callback, object object);
    // 0x06000603  slot 15  RVA 0x03A18BBC
    public virtual void EndInvoke(System.IAsyncResult result);
  }
}

namespace System.ComponentModel
{
  // token 0x02000117
  public class PropertyChangingEventArgs : System.EventArgs
  {
    // 0x04000459
    string propertyName;
    // 0x06000604  slot 65535  RVA 0x03A18BC8
    public void .ctor(string propertyName);
  }
}

namespace System.ComponentModel
{
  // token 0x02000118
  public sealed class PropertyChangingEventHandler : System.MulticastDelegate
  {
    // 0x06000605  slot 65535  RVA 0x03A18C40
    public void .ctor(object object, System.IntPtr method);
    // 0x06000606  slot 13  RVA 0x03A18CA0
    public virtual void Invoke(object sender, System.ComponentModel.PropertyChangingEventArgs e);
    // 0x06000607  slot 14  RVA 0x03A19034
    public virtual System.IAsyncResult BeginInvoke(object sender, System.ComponentModel.PropertyChangingEventArgs e, System.AsyncCallback callback, object object);
    // 0x06000608  slot 15  RVA 0x03A19064
    public virtual void EndInvoke(System.IAsyncResult result);
  }
}

namespace System.ComponentModel
{
  // token 0x02000119
  public interface PropertyDescriptor : System.ComponentModel.MemberDescriptor
  {
    // 0x0400045A
    System.ComponentModel.TypeConverter converter;
    // 0x0400045B
    System.Collections.Hashtable valueChangedHandlers;
    // 0x0400045C
    object[] editors;
    // 0x0400045D
    System.Type[] editorTypes;
    // 0x0400045E
    int editorCount;
    // 0x06000609  slot 65535  RVA 0x03A19070
    protected void .ctor(string name, System.Attribute[] attrs);
    // 0x0600060A  slot 65535  RVA 0x03A19078
    protected void .ctor(System.ComponentModel.MemberDescriptor descr, System.Attribute[] attrs);
    // 0x0600060B  slot 13  no body
    public virtual System.Type get_ComponentType();
    // 0x0600060C  slot 14  RVA 0x03A19080
    public virtual System.ComponentModel.TypeConverter get_Converter();
    // 0x0600060D  slot 15  no body
    public virtual bool get_IsReadOnly();
    // 0x0600060E  slot 16  no body
    public virtual System.Type get_PropertyType();
    // 0x0600060F  slot 0  RVA 0x03A19720
    public virtual bool Equals(object obj);
    // 0x06000610  slot 65535  RVA 0x03A194F0
    protected object CreateInstance(System.Type type);
    // 0x06000611  slot 11  RVA 0x03A1992C
    protected virtual void FillAttributes(System.Collections.IList attributeList);
    // 0x06000612  slot 2  RVA 0x03A19940
    public virtual int GetHashCode();
    // 0x06000613  slot 12  RVA 0x03A19998
    protected virtual object GetInvocationTarget(System.Type type, object instance);
    // 0x06000614  slot 65535  RVA 0x03A192E0
    protected System.Type GetTypeFromName(string typeName);
    // 0x06000615  slot 17  no body
    public virtual object GetValue(object component);
    // 0x06000616  slot 18  RVA 0x03A19A8C
    protected virtual void OnValueChanged(object component, System.EventArgs e);
    // 0x06000617  slot 19  no body
    public virtual void SetValue(object component, object value);
    // 0x06000618  slot 20  no body
    public virtual bool ShouldSerializeValue(object component);
    // 0x17000103
    public T ComponentType { get; set; }
    // 0x17000104
    public T Converter { get; set; }
    // 0x17000105
    public T IsReadOnly { get; set; }
    // 0x17000106
    public T PropertyType { get; set; }
  }
}

  // token 0x0200011B
  private class PropertyDescriptorEnumerator
  {
    // 0x04000469
    System.ComponentModel.PropertyDescriptorCollection owner;
    // 0x0400046A
    int index;
    // 0x06000644  slot 65535  RVA 0x021A704C
    public void .ctor(System.ComponentModel.PropertyDescriptorCollection owner);
    // 0x06000645  slot 8  RVA 0x021A7080
    public virtual sealed object get_Current();
    // 0x06000646  slot 6  RVA 0x021A70E8
    public virtual sealed System.Collections.DictionaryEntry get_Entry();
    // 0x06000647  slot 4  RVA 0x021A715C
    public virtual sealed object get_Key();
    // 0x06000648  slot 5  RVA 0x021A719C
    public virtual sealed object get_Value();
    // 0x06000649  slot 7  RVA 0x021A71DC
    public virtual sealed bool MoveNext();
    // 0x0600064A  slot 9  RVA 0x021A721C
    public virtual sealed void Reset();
    // 0x17000112
    public T Current { get; set; }
    // 0x17000113
    public T Entry { get; set; }
    // 0x17000114
    public T Key { get; set; }
    // 0x17000115
    public T Value { get; set; }
  }

namespace System.ComponentModel
{
  // token 0x0200011A
  public class PropertyDescriptorCollection
  {
    // 0x0400045F
    System.ComponentModel.PropertyDescriptorCollection Empty;
    // 0x04000460
    System.Collections.IDictionary cachedFoundProperties;
    // 0x04000461
    bool cachedIgnoreCase;
    // 0x04000462
    System.ComponentModel.PropertyDescriptor[] properties;
    // 0x04000463
    int propCount;
    // 0x04000464
    string[] namedSort;
    // 0x04000465
    System.Collections.IComparer comparer;
    // 0x04000466
    bool propsOwned;
    // 0x04000467
    bool needSort;
    // 0x04000468
    bool readOnly;
    // 0x06000619  slot 65535  RVA 0x03A19B34
    public void .ctor(System.ComponentModel.PropertyDescriptor[] properties);
    // 0x0600061A  slot 65535  RVA 0x03A19BC8
    public void .ctor(System.ComponentModel.PropertyDescriptor[] properties, bool readOnly);
    // 0x0600061B  slot 65535  RVA 0x03A19BF4
    public int get_Count();
    // 0x0600061C  slot 28  RVA 0x03A19BFC
    public virtual System.ComponentModel.PropertyDescriptor get_Item(int index);
    // 0x0600061D  slot 29  RVA 0x03A19D3C
    public virtual System.ComponentModel.PropertyDescriptor get_Item(string name);
    // 0x0600061E  slot 65535  RVA 0x03A19D50
    public int Add(System.ComponentModel.PropertyDescriptor value);
    // 0x0600061F  slot 65535  RVA 0x03A19F38
    public void Clear();
    // 0x06000620  slot 65535  RVA 0x03A19F8C
    public bool Contains(System.ComponentModel.PropertyDescriptor value);
    // 0x06000621  slot 4  RVA 0x03A1A00C
    public virtual sealed void CopyTo(System.Array array, int index);
    // 0x06000622  slot 65535  RVA 0x03A19C8C
    private void EnsurePropsOwned();
    // 0x06000623  slot 65535  RVA 0x03A19E24
    private void EnsureSize(int sizeNeeded);
    // 0x06000624  slot 30  RVA 0x03A1A354
    public virtual System.ComponentModel.PropertyDescriptor Find(string name, bool ignoreCase);
    // 0x06000625  slot 65535  RVA 0x03A19FA8
    public int IndexOf(System.ComponentModel.PropertyDescriptor value);
    // 0x06000626  slot 65535  RVA 0x03A1A81C
    public void Insert(int index, System.ComponentModel.PropertyDescriptor value);
    // 0x06000627  slot 65535  RVA 0x03A1A910
    public void Remove(System.ComponentModel.PropertyDescriptor value);
    // 0x06000628  slot 65535  RVA 0x03A1A988
    public void RemoveAt(int index);
    // 0x06000629  slot 65535  RVA 0x03A1A054
    protected void InternalSort(string[] names);
    // 0x0600062A  slot 65535  RVA 0x03A1AA50
    protected void InternalSort(System.Collections.IComparer sorter);
    // 0x0600062B  slot 31  RVA 0x03A1AAE0
    public virtual System.Collections.IEnumerator GetEnumerator();
    // 0x0600062C  slot 5  RVA 0x03A1AB80
    private virtual sealed int System.Collections.ICollection.get_Count();
    // 0x0600062D  slot 7  RVA 0x03A1AB88
    private virtual sealed bool System.Collections.ICollection.get_IsSynchronized();
    // 0x0600062E  slot 6  RVA 0x03A1AB90
    private virtual sealed object System.Collections.ICollection.get_SyncRoot();
    // 0x0600062F  slot 24  RVA 0x03A1AB98
    private virtual sealed void System.Collections.IDictionary.Add(object key, object value);
    // 0x06000630  slot 25  RVA 0x03A1AC68
    private virtual sealed void System.Collections.IDictionary.Clear();
    // 0x06000631  slot 23  RVA 0x03A1AC6C
    private virtual sealed bool System.Collections.IDictionary.Contains(object key);
    // 0x06000632  slot 26  RVA 0x03A1ACF8
    private virtual sealed System.Collections.IDictionaryEnumerator System.Collections.IDictionary.GetEnumerator();
    // 0x06000633  slot 20  RVA 0x03A1AD58
    private virtual sealed object System.Collections.IDictionary.get_Item(object key);
    // 0x06000634  slot 21  RVA 0x03A1ADDC
    private virtual sealed void System.Collections.IDictionary.set_Item(object key, object value);
    // 0x06000635  slot 22  RVA 0x03A1B1B8
    private virtual sealed System.Collections.ICollection System.Collections.IDictionary.get_Values();
    // 0x06000636  slot 27  RVA 0x03A1B29C
    private virtual sealed void System.Collections.IDictionary.Remove(object key);
    // 0x06000637  slot 8  RVA 0x03A1B3A8
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x06000638  slot 11  RVA 0x03A1B3B8
    private virtual sealed int System.Collections.IList.Add(object value);
    // 0x06000639  slot 13  RVA 0x03A1B448
    private virtual sealed void System.Collections.IList.Clear();
    // 0x0600063A  slot 12  RVA 0x03A1B44C
    private virtual sealed bool System.Collections.IList.Contains(object value);
    // 0x0600063B  slot 16  RVA 0x03A1B4E8
    private virtual sealed int System.Collections.IList.IndexOf(object value);
    // 0x0600063C  slot 17  RVA 0x03A1B578
    private virtual sealed void System.Collections.IList.Insert(int index, object value);
    // 0x0600063D  slot 14  RVA 0x03A1B610
    private virtual sealed bool System.Collections.IList.get_IsReadOnly();
    // 0x0600063E  slot 15  RVA 0x03A1B618
    private virtual sealed bool System.Collections.IList.get_IsFixedSize();
    // 0x0600063F  slot 18  RVA 0x03A1B620
    private virtual sealed void System.Collections.IList.Remove(object value);
    // 0x06000640  slot 19  RVA 0x03A1B6B0
    private virtual sealed void System.Collections.IList.RemoveAt(int index);
    // 0x06000641  slot 9  RVA 0x03A1B6B4
    private virtual sealed object System.Collections.IList.get_Item(int index);
    // 0x06000642  slot 10  RVA 0x03A1B6C4
    private virtual sealed void System.Collections.IList.set_Item(int index, object value);
    // 0x06000643  slot 65535  RVA 0x03A1B8A4
    private static void .cctor();
    // 0x17000107
    public T Count { get; set; }
    // 0x17000108
    public T Item { get; set; }
    // 0x17000109
    public T Item { get; set; }
    // 0x1700010A
    public FieldType System.Collections.ICollection.Count { get; set; }
    // 0x1700010B
    public FieldType System.Collections.ICollection.IsSynchronized { get; set; }
    // 0x1700010C
    public ReturnType System.Collections.ICollection.SyncRoot { get; set; }
    // 0x1700010D
    public T System.Collections.IDictionary.Item { get; set; }
    // 0x1700010E
    public FieldType System.Collections.IDictionary.Values { get; set; }
    // 0x1700010F
    public T System.Collections.IList.IsReadOnly { get; set; }
    // 0x17000110
    public T System.Collections.IList.IsFixedSize { get; set; }
    // 0x17000111
    public T System.Collections.IList.Item { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x0200011C
  public sealed class ProvidePropertyAttribute : System.Attribute
  {
    // 0x0400046B
    string propertyName;
    // 0x0400046C
    string receiverTypeName;
    // 0x0600064B  slot 65535  RVA 0x03A1B934
    public string get_PropertyName();
    // 0x0600064C  slot 65535  RVA 0x03A1B93C
    public string get_ReceiverTypeName();
    // 0x17000116
    public T PropertyName { get; set; }
    // 0x17000117
    public T ReceiverTypeName { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x0200011D
  public sealed class ReadOnlyAttribute : System.Attribute
  {
    // 0x0400046D
    bool isReadOnly;
    // 0x0400046E
    System.ComponentModel.ReadOnlyAttribute Yes;
    // 0x0400046F
    System.ComponentModel.ReadOnlyAttribute No;
    // 0x04000470
    System.ComponentModel.ReadOnlyAttribute Default;
    // 0x0600064D  slot 65535  RVA 0x03A1C8F4
    public void .ctor(bool isReadOnly);
    // 0x0600064E  slot 65535  RVA 0x03A1C924
    public bool get_IsReadOnly();
    // 0x0600064F  slot 0  RVA 0x03A1C92C
    public virtual bool Equals(object value);
    // 0x06000650  slot 2  RVA 0x03A1C9D0
    public virtual int GetHashCode();
    // 0x06000651  slot 6  RVA 0x03A1C9D8
    public virtual bool IsDefaultAttribute();
    // 0x06000652  slot 65535  RVA 0x03A1CA64
    private static void .cctor();
    // 0x17000118
    public T IsReadOnly { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x0200011E
  public class ReferenceConverter : System.ComponentModel.TypeConverter
  {
    // 0x04000471
    string none;
    // 0x04000472
    System.Type type;
    // 0x06000653  slot 65535  RVA 0x03A1CAFC
    public void .ctor(System.Type type);
    // 0x06000654  slot 4  RVA 0x03A1CB28
    public virtual bool CanConvertFrom(System.ComponentModel.ITypeDescriptorContext context, System.Type sourceType);
    // 0x06000655  slot 6  RVA 0x03A1CBF4
    public virtual object ConvertFrom(System.ComponentModel.ITypeDescriptorContext context, System.Globalization.CultureInfo culture, object value);
    // 0x06000656  slot 7  RVA 0x03A1CF70
    public virtual object ConvertTo(System.ComponentModel.ITypeDescriptorContext context, System.Globalization.CultureInfo culture, object value, System.Type destinationType);
    // 0x06000657  slot 65535  RVA 0x03A1D270
    private static void .cctor();
  }
}

namespace System.ComponentModel
{
  // token 0x0200011F
  internal sealed class ReflectPropertyDescriptor : System.ComponentModel.PropertyDescriptor
  {
    // 0x04000473
    System.Type[] argsNone;
    // 0x04000474
    object noValue;
    // 0x04000475
    System.Diagnostics.TraceSwitch PropDescCreateSwitch;
    // 0x04000476
    System.Diagnostics.TraceSwitch PropDescUsageSwitch;
    // 0x04000477
    int BitDefaultValueQueried;
    // 0x04000478
    int BitGetQueried;
    // 0x04000479
    int BitSetQueried;
    // 0x0400047A
    int BitShouldSerializeQueried;
    // 0x0400047B
    int BitResetQueried;
    // 0x0400047C
    int BitChangedQueried;
    // 0x0400047D
    int BitIPropChangedQueried;
    // 0x0400047E
    int BitReadOnlyChecked;
    // 0x0400047F
    int BitAmbientValueQueried;
    // 0x04000480
    int BitSetOnDemand;
    // 0x04000481
    System.Collections.Specialized.BitVector32 state;
    // 0x04000482
    System.Type componentClass;
    // 0x04000483
    System.Type type;
    // 0x04000484
    object defaultValue;
    // 0x04000485
    System.Reflection.PropertyInfo propInfo;
    // 0x04000486
    System.Reflection.MethodInfo getMethod;
    // 0x04000487
    System.Reflection.MethodInfo setMethod;
    // 0x04000488
    System.Reflection.MethodInfo shouldSerializeMethod;
    // 0x04000489
    System.ComponentModel.EventDescriptor realChangedEvent;
    // 0x0400048A
    System.Type receiverType;
    // 0x06000658  slot 65535  RVA 0x03A1D2DC
    public void .ctor(System.Type componentClass, string name, System.Type type, System.Attribute[] attributes);
    // 0x06000659  slot 65535  RVA 0x03A1D5D8
    public void .ctor(System.Type componentClass, string name, System.Type type, System.Reflection.PropertyInfo propInfo, System.Reflection.MethodInfo getMethod, System.Reflection.MethodInfo setMethod, System.Attribute[] attrs);
    // 0x0600065A  slot 65535  RVA 0x03A1D728
    public void .ctor(System.Type componentClass, string name, System.Type type, System.Type receiverType, System.Reflection.MethodInfo getMethod, System.Reflection.MethodInfo setMethod, System.Attribute[] attrs);
    // 0x0600065B  slot 13  RVA 0x03A1D804
    public virtual System.Type get_ComponentType();
    // 0x0600065C  slot 65535  RVA 0x03A1D80C
    private object get_DefaultValue();
    // 0x0600065D  slot 65535  RVA 0x03A1DAE8
    private System.Reflection.MethodInfo get_GetMethodValue();
    // 0x0600065E  slot 65535  RVA 0x03A1DF58
    private bool get_IsExtender();
    // 0x0600065F  slot 15  RVA 0x03A1DFC4
    public virtual bool get_IsReadOnly();
    // 0x06000660  slot 16  RVA 0x03A1E658
    public virtual System.Type get_PropertyType();
    // 0x06000661  slot 65535  RVA 0x03A1E0D0
    private System.Reflection.MethodInfo get_SetMethodValue();
    // 0x06000662  slot 65535  RVA 0x03A1E660
    private System.Reflection.MethodInfo get_ShouldSerializeMethodValue();
    // 0x06000663  slot 65535  RVA 0x03A1E8A0
    internal System.Type ExtenderGetReceiverType();
    // 0x06000664  slot 65535  RVA 0x03A1E8A8
    internal System.Type ExtenderGetType(System.ComponentModel.IExtenderProvider provider);
    // 0x06000665  slot 65535  RVA 0x03A1E8B8
    internal object ExtenderGetValue(System.ComponentModel.IExtenderProvider provider, object component);
    // 0x06000666  slot 65535  RVA 0x03A1EA00
    internal void ExtenderSetValue(System.ComponentModel.IExtenderProvider provider, object component, object value, System.ComponentModel.PropertyDescriptor notifyDesc);
    // 0x06000667  slot 65535  RVA 0x03A1EEBC
    internal bool ExtenderShouldSerializeValue(System.ComponentModel.IExtenderProvider provider, object component);
    // 0x06000668  slot 11  RVA 0x03A1F320
    protected virtual void FillAttributes(System.Collections.IList attributes);
    // 0x06000669  slot 17  RVA 0x03A202B8
    public virtual object GetValue(object component);
    // 0x0600066A  slot 18  RVA 0x03A206A4
    protected virtual void OnValueChanged(object component, System.EventArgs e);
    // 0x0600066B  slot 19  RVA 0x03A20760
    public virtual void SetValue(object component, object value);
    // 0x0600066C  slot 20  RVA 0x03A20D60
    public virtual bool ShouldSerializeValue(object component);
    // 0x0600066D  slot 65535  RVA 0x03A210A4
    private static void .cctor();
    // 0x17000119
    public T ComponentType { get; set; }
    // 0x1700011A
    public T DefaultValue { get; set; }
    // 0x1700011B
    public T GetMethodValue { get; set; }
    // 0x1700011C
    public T IsExtender { get; set; }
    // 0x1700011D
    public T IsReadOnly { get; set; }
    // 0x1700011E
    public T PropertyType { get; set; }
    // 0x1700011F
    public T SetMethodValue { get; set; }
    // 0x17000120
    public T ShouldSerializeMethodValue { get; set; }
  }
}

  // token 0x02000121
  private class ReflectedTypeData
  {
    // 0x04000499
    System.Type _type;
    // 0x0400049A
    System.ComponentModel.AttributeCollection _attributes;
    // 0x0400049B
    System.ComponentModel.EventDescriptorCollection _events;
    // 0x0400049C
    System.ComponentModel.PropertyDescriptorCollection _properties;
    // 0x0400049D
    System.ComponentModel.TypeConverter _converter;
    // 0x0400049E
    object[] _editors;
    // 0x0400049F
    System.Type[] _editorTypes;
    // 0x040004A0
    int _editorCount;
    // 0x0600068A  slot 65535  RVA 0x021A7228
    internal void .ctor(System.Type type);
    // 0x0600068B  slot 65535  RVA 0x021A7254
    internal bool get_IsPopulated();
    // 0x0600068C  slot 65535  RVA 0x021A7270
    internal System.ComponentModel.AttributeCollection GetAttributes();
    // 0x0600068D  slot 65535  RVA 0x021A7808
    internal System.ComponentModel.TypeConverter GetConverter(object instance);
    // 0x0600068E  slot 65535  RVA 0x021A7EBC
    internal System.ComponentModel.PropertyDescriptorCollection GetProperties();
    // 0x0600068F  slot 65535  RVA 0x021A7CEC
    private System.Type GetTypeFromName(string typeName);
    // 0x06000690  slot 65535  RVA 0x021A81F8
    internal void Refresh();
    // 0x17000122
    public T IsPopulated { get; set; }
  }

namespace System.ComponentModel
{
  // token 0x02000120
  internal sealed class ReflectTypeDescriptionProvider : System.ComponentModel.TypeDescriptionProvider
  {
    // 0x0400048B
    System.Collections.Hashtable _typeData;
    // 0x0400048C
    System.Type[] _typeConstructor;
    // 0x0400048D
    System.Collections.Hashtable _intrinsicTypeConverters;
    // 0x0400048E
    object _intrinsicReferenceKey;
    // 0x0400048F
    object _intrinsicNullableKey;
    // 0x04000490
    object _dictionaryKey;
    // 0x04000491
    System.Collections.Hashtable _propertyCache;
    // 0x04000492
    System.Collections.Hashtable _attributeCache;
    // 0x04000493
    System.Collections.Hashtable _extendedPropertyCache;
    // 0x04000494
    System.Guid _extenderProviderKey;
    // 0x04000495
    System.Guid _extenderPropertiesKey;
    // 0x04000496
    System.Guid _extenderProviderPropertiesKey;
    // 0x04000497
    System.Type[] _skipInterfaceAttributeList;
    // 0x04000498
    object _internalSyncObject;
    // 0x0600066E  slot 65535  RVA 0x03A21310
    internal void .ctor();
    // 0x0600066F  slot 65535  RVA 0x03A21318
    private static System.Collections.Hashtable get_IntrinsicTypeConverters();
    // 0x06000670  slot 4  RVA 0x03A21E20
    public virtual object CreateInstance(System.IServiceProvider provider, System.Type objectType, System.Type[] argTypes, object[] args);
    // 0x06000671  slot 65535  RVA 0x03A22000
    private static object CreateInstance(System.Type objectType, System.Type callingType);
    // 0x06000672  slot 65535  RVA 0x03A22110
    internal System.ComponentModel.AttributeCollection GetAttributes(System.Type type);
    // 0x06000673  slot 5  RVA 0x03A223BC
    public virtual System.Collections.IDictionary GetCache(object instance);
    // 0x06000674  slot 65535  RVA 0x03A22764
    internal System.ComponentModel.TypeConverter GetConverter(System.Type type, object instance);
    // 0x06000675  slot 65535  RVA 0x03A22798
    internal System.ComponentModel.AttributeCollection GetExtendedAttributes(object instance);
    // 0x06000676  slot 65535  RVA 0x03A227FC
    internal System.ComponentModel.TypeConverter GetExtendedConverter(object instance);
    // 0x06000677  slot 65535  RVA 0x03A2283C
    internal System.ComponentModel.PropertyDescriptorCollection GetExtendedProperties(object instance);
    // 0x06000678  slot 7  RVA 0x03A23D70
    protected internal virtual System.ComponentModel.IExtenderProvider[] GetExtenderProviders(object instance);
    // 0x06000679  slot 65535  RVA 0x03A24250
    private static System.ComponentModel.IExtenderProvider[] GetExtenders(System.Collections.ICollection components, object instance, System.Collections.IDictionary cache);
    // 0x0600067A  slot 65535  RVA 0x03A24DB4
    internal object GetExtendedPropertyOwner(object instance, System.ComponentModel.PropertyDescriptor pd);
    // 0x0600067B  slot 6  RVA 0x03A24E60
    public virtual System.ComponentModel.ICustomTypeDescriptor GetExtendedTypeDescriptor(object instance);
    // 0x0600067C  slot 65535  RVA 0x03A24E68
    internal System.ComponentModel.PropertyDescriptorCollection GetProperties(System.Type type);
    // 0x0600067D  slot 65535  RVA 0x03A24DEC
    internal object GetPropertyOwner(System.Type type, object instance, System.ComponentModel.PropertyDescriptor pd);
    // 0x0600067E  slot 8  RVA 0x03A24E8C
    public virtual System.Type GetReflectionType(System.Type objectType, object instance);
    // 0x0600067F  slot 65535  RVA 0x03A22134
    private ReflectedTypeData GetTypeData(System.Type type, bool createIfNeeded);
    // 0x06000680  slot 9  RVA 0x03A24E94
    public virtual System.ComponentModel.ICustomTypeDescriptor GetTypeDescriptor(System.Type objectType, object instance);
    // 0x06000681  slot 65535  RVA 0x03A24E9C
    private static System.Type GetTypeFromName(string typeName);
    // 0x06000682  slot 65535  RVA 0x03A24FCC
    internal bool IsPopulated(System.Type type);
    // 0x06000683  slot 65535  RVA 0x03A24FF4
    private static System.Attribute[] ReflectGetAttributes(System.Type type);
    // 0x06000684  slot 65535  RVA 0x03A1FE10
    internal static System.Attribute[] ReflectGetAttributes(System.Reflection.MemberInfo member);
    // 0x06000685  slot 65535  RVA 0x03A22DF0
    private static System.ComponentModel.PropertyDescriptor[] ReflectGetExtendedProperties(System.ComponentModel.IExtenderProvider provider);
    // 0x06000686  slot 65535  RVA 0x03A2549C
    private static System.ComponentModel.PropertyDescriptor[] ReflectGetProperties(System.Type type);
    // 0x06000687  slot 65535  RVA 0x03A25B24
    internal void Refresh(System.Type type);
    // 0x06000688  slot 65535  RVA 0x03A25B4C
    private static object SearchIntrinsicTable(System.Collections.Hashtable table, System.Type callingType);
    // 0x06000689  slot 65535  RVA 0x03A264C0
    private static void .cctor();
    // 0x17000121
    public T IntrinsicTypeConverters { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x02000122
  public class RefreshEventArgs : System.EventArgs
  {
    // 0x040004A1
    System.Type typeChanged;
    // 0x06000691  slot 65535  RVA 0x03A267DC
    public void .ctor(System.Type typeChanged);
  }
}

namespace System.ComponentModel
{
  // token 0x02000123
  public sealed class RefreshEventHandler : System.MulticastDelegate
  {
    // 0x06000692  slot 65535  RVA 0x03A26854
    public void .ctor(object object, System.IntPtr method);
    // 0x06000693  slot 13  RVA 0x03A268B4
    public virtual void Invoke(System.ComponentModel.RefreshEventArgs e);
    // 0x06000694  slot 14  RVA 0x03A26C2C
    public virtual System.IAsyncResult BeginInvoke(System.ComponentModel.RefreshEventArgs e, System.AsyncCallback callback, object object);
    // 0x06000695  slot 15  RVA 0x03A26C50
    public virtual void EndInvoke(System.IAsyncResult result);
  }
}

namespace System.ComponentModel
{
  // token 0x02000124
  public class SByteConverter : System.ComponentModel.BaseNumberConverter
  {
    // 0x06000696  slot 9  RVA 0x02FC55EC
    internal abstract System.Type get_TargetType();
    // 0x06000697  slot 10  RVA 0x02FC5664
    internal abstract object FromString(string value, int radix);
    // 0x06000698  slot 11  RVA 0x02FC5704
    internal abstract object FromString(string value, System.Globalization.NumberFormatInfo formatInfo);
    // 0x06000699  slot 13  RVA 0x02FC577C
    internal abstract string ToString(object value, System.Globalization.NumberFormatInfo formatInfo);
    // 0x17000123
    public T TargetType { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x02000125
  public sealed class SettingsBindableAttribute : System.Attribute
  {
    // 0x040004A2
    System.ComponentModel.SettingsBindableAttribute Yes;
    // 0x040004A3
    System.ComponentModel.SettingsBindableAttribute No;
    // 0x040004A4
    bool _bindable;
    // 0x0600069A  slot 65535  RVA 0x02FC9CFC
    public void .ctor(bool bindable);
    // 0x0600069B  slot 65535  RVA 0x02FC9D2C
    public bool get_Bindable();
    // 0x0600069C  slot 0  RVA 0x02FC9D34
    public virtual bool Equals(object obj);
    // 0x0600069D  slot 2  RVA 0x02FC9DCC
    public virtual int GetHashCode();
    // 0x0600069E  slot 65535  RVA 0x02FC9DD8
    private static void .cctor();
    // 0x17000124
    public T Bindable { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x02000126
  public class SingleConverter : System.ComponentModel.BaseNumberConverter
  {
    // 0x0600069F  slot 8  RVA 0x02FCA0F0
    internal abstract bool get_AllowHex();
    // 0x060006A0  slot 9  RVA 0x02FCA0F8
    internal abstract System.Type get_TargetType();
    // 0x060006A1  slot 10  RVA 0x02FCA170
    internal abstract object FromString(string value, int radix);
    // 0x060006A2  slot 11  RVA 0x02FCA244
    internal abstract object FromString(string value, System.Globalization.NumberFormatInfo formatInfo);
    // 0x060006A3  slot 13  RVA 0x02FCA2B8
    internal abstract string ToString(object value, System.Globalization.NumberFormatInfo formatInfo);
    // 0x060006A4  slot 65535  RVA 0x02FCA368
    public void .ctor();
    // 0x17000125
    public T AllowHex { get; set; }
    // 0x17000126
    public T TargetType { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x02000127
  public class StringConverter : System.ComponentModel.TypeConverter
  {
    // 0x060006A5  slot 4  RVA 0x02FD5338
    public virtual bool CanConvertFrom(System.ComponentModel.ITypeDescriptorContext context, System.Type sourceType);
    // 0x060006A6  slot 6  RVA 0x02FD546C
    public virtual object ConvertFrom(System.ComponentModel.ITypeDescriptorContext context, System.Globalization.CultureInfo culture, object value);
    // 0x060006A7  slot 65535  RVA 0x02FD557C
    public void .ctor();
  }
}

namespace System.ComponentModel
{
  // token 0x02000128
  public class TimeSpanConverter : System.ComponentModel.TypeConverter
  {
    // 0x060006A8  slot 4  RVA 0x02FD79BC
    public virtual bool CanConvertFrom(System.ComponentModel.ITypeDescriptorContext context, System.Type sourceType);
    // 0x060006A9  slot 5  RVA 0x02FD7A64
    public virtual bool CanConvertTo(System.ComponentModel.ITypeDescriptorContext context, System.Type destinationType);
    // 0x060006AA  slot 6  RVA 0x02FD7B98
    public virtual object ConvertFrom(System.ComponentModel.ITypeDescriptorContext context, System.Globalization.CultureInfo culture, object value);
    // 0x060006AB  slot 7  RVA 0x02FD7DF8
    public virtual object ConvertTo(System.ComponentModel.ITypeDescriptorContext context, System.Globalization.CultureInfo culture, object value, System.Type destinationType);
    // 0x060006AC  slot 65535  RVA 0x02FD8374
    public void .ctor();
  }
}

  // token 0x0200012A
  public class StandardValuesCollection
  {
  }

namespace System.ComponentModel
{
  // token 0x02000129
  public class TypeConverter
  {
    // 0x040004A5
    string s_UseCompatibleTypeConverterBehavior;
    // 0x040004A6
    bool useCompatibleTypeConversion;
    // 0x060006AD  slot 65535  RVA 0x02FD9B10
    public bool CanConvertFrom(System.Type sourceType);
    // 0x060006AE  slot 4  RVA 0x02FD53E0
    public virtual bool CanConvertFrom(System.ComponentModel.ITypeDescriptorContext context, System.Type sourceType);
    // 0x060006AF  slot 65535  RVA 0x02FD9B24
    public bool CanConvertTo(System.Type destinationType);
    // 0x060006B0  slot 5  RVA 0x02FD7B0C
    public virtual bool CanConvertTo(System.ComponentModel.ITypeDescriptorContext context, System.Type destinationType);
    // 0x060006B1  slot 6  RVA 0x02FD5504
    public virtual object ConvertFrom(System.ComponentModel.ITypeDescriptorContext context, System.Globalization.CultureInfo culture, object value);
    // 0x060006B2  slot 65535  RVA 0x02FD9C60
    public object ConvertFromString(string text);
    // 0x060006B3  slot 7  RVA 0x02FD811C
    public virtual object ConvertTo(System.ComponentModel.ITypeDescriptorContext context, System.Globalization.CultureInfo culture, object value, System.Type destinationType);
    // 0x060006B4  slot 65535  RVA 0x02FD9DE8
    public string ConvertToInvariantString(object value);
    // 0x060006B5  slot 65535  RVA 0x02FD9F50
    public string ConvertToInvariantString(System.ComponentModel.ITypeDescriptorContext context, object value);
    // 0x060006B6  slot 65535  RVA 0x02FD9FD4
    public string ConvertToString(object value);
    // 0x060006B7  slot 65535  RVA 0x02FD9E68
    public string ConvertToString(System.ComponentModel.ITypeDescriptorContext context, System.Globalization.CultureInfo culture, object value);
    // 0x060006B8  slot 65535  RVA 0x02FD9B38
    protected System.Exception GetConvertFromException(object value);
    // 0x060006B9  slot 65535  RVA 0x02FD9C78
    protected System.Exception GetConvertToException(object value, System.Type destinationType);
    // 0x060006BA  slot 65535  RVA 0x02FD5584
    public void .ctor();
  }
}

namespace System.ComponentModel
{
  // token 0x0200012B
  public sealed class TypeConverterAttribute : System.Attribute
  {
    // 0x040004A7
    string typeName;
    // 0x040004A8
    System.ComponentModel.TypeConverterAttribute Default;
    // 0x060006BB  slot 65535  RVA 0x02FDA0E8
    public void .ctor();
    // 0x060006BC  slot 65535  RVA 0x02FDA148
    public void .ctor(System.Type type);
    // 0x060006BD  slot 65535  RVA 0x02FDA190
    public void .ctor(string typeName);
    // 0x060006BE  slot 65535  RVA 0x02FDA228
    public string get_ConverterTypeName();
    // 0x060006BF  slot 0  RVA 0x02FDA230
    public virtual bool Equals(object obj);
    // 0x060006C0  slot 2  RVA 0x02FDA2C0
    public virtual int GetHashCode();
    // 0x060006C1  slot 65535  RVA 0x02FDA2E0
    private static void .cctor();
    // 0x17000127
    public T ConverterTypeName { get; set; }
  }
}

  // token 0x0200012D
  private sealed class EmptyCustomTypeDescriptor : System.ComponentModel.CustomTypeDescriptor
  {
    // 0x060006CD  slot 65535  RVA 0x028254C0
    public void .ctor();
  }

namespace System.ComponentModel
{
  // token 0x0200012C
  public interface TypeDescriptionProvider
  {
    // 0x040004A9
    System.ComponentModel.TypeDescriptionProvider _parent;
    // 0x040004AA
    EmptyCustomTypeDescriptor _emptyDescriptor;
    // 0x060006C2  slot 65535  RVA 0x02FDA33C
    protected void .ctor();
    // 0x060006C3  slot 65535  RVA 0x02FDA344
    protected void .ctor(System.ComponentModel.TypeDescriptionProvider parent);
    // 0x060006C4  slot 4  RVA 0x02FDA370
    public virtual object CreateInstance(System.IServiceProvider provider, System.Type objectType, System.Type[] argTypes, object[] args);
    // 0x060006C5  slot 5  RVA 0x02FDA488
    public virtual System.Collections.IDictionary GetCache(object instance);
    // 0x060006C6  slot 6  RVA 0x02FDA4A0
    public virtual System.ComponentModel.ICustomTypeDescriptor GetExtendedTypeDescriptor(object instance);
    // 0x060006C7  slot 7  RVA 0x02FDA538
    protected internal virtual System.ComponentModel.IExtenderProvider[] GetExtenderProviders(object instance);
    // 0x060006C8  slot 65535  RVA 0x02FDA600
    public System.Type GetReflectionType(System.Type objectType);
    // 0x060006C9  slot 8  RVA 0x02FDA610
    public virtual System.Type GetReflectionType(System.Type objectType, object instance);
    // 0x060006CA  slot 65535  RVA 0x02FDA62C
    public System.ComponentModel.ICustomTypeDescriptor GetTypeDescriptor(System.Type objectType);
    // 0x060006CB  slot 65535  RVA 0x02FDA63C
    public System.ComponentModel.ICustomTypeDescriptor GetTypeDescriptor(object instance);
    // 0x060006CC  slot 9  RVA 0x02FDA6C8
    public virtual System.ComponentModel.ICustomTypeDescriptor GetTypeDescriptor(System.Type objectType, object instance);
  }
}

namespace System.ComponentModel
{
  // token 0x0200012E
  public sealed class TypeDescriptionProviderAttribute : System.Attribute
  {
    // 0x040004AB
    string _typeName;
    // 0x060006CE  slot 65535  RVA 0x02FDA768
    public void .ctor(string typeName);
    // 0x060006CF  slot 65535  RVA 0x02FDA7E0
    public void .ctor(System.Type type);
    // 0x060006D0  slot 65535  RVA 0x02FDA8D0
    public string get_TypeName();
    // 0x17000128
    public T TypeName { get; set; }
  }
}

  // token 0x02000130
  private sealed class AttributeFilterCacheItem
  {
    // 0x040004B9
    System.Attribute[] _filter;
    // 0x040004BA
    System.Collections.ICollection FilteredMembers;
    // 0x060006F6  slot 65535  RVA 0x028254C8
    internal void .ctor(System.Attribute[] filter, System.Collections.ICollection filteredMembers);
    // 0x060006F7  slot 65535  RVA 0x02825500
    internal bool IsValid(System.Attribute[] filter);
  }

  // token 0x02000131
  private sealed class FilterCacheItem
  {
    // 0x040004BB
    System.ComponentModel.Design.ITypeDescriptorFilterService _filterService;
    // 0x040004BC
    System.Collections.ICollection FilteredMembers;
    // 0x060006F8  slot 65535  RVA 0x02825580
    internal void .ctor(System.ComponentModel.Design.ITypeDescriptorFilterService filterService, System.Collections.ICollection filteredMembers);
    // 0x060006F9  slot 65535  RVA 0x028255B8
    internal bool IsValid(System.ComponentModel.Design.ITypeDescriptorFilterService filterService);
  }

  // token 0x02000132
  private interface IUnimplemented
  {
  }

  // token 0x02000133
  private sealed class MemberDescriptorComparer
  {
    // 0x040004BD
    MemberDescriptorComparer Instance;
    // 0x060006FA  slot 4  RVA 0x028255C8
    public virtual sealed int Compare(object left, object right);
    // 0x060006FB  slot 65535  RVA 0x02825748
    public void .ctor();
    // 0x060006FC  slot 65535  RVA 0x02825750
    private static void .cctor();
  }

  // token 0x02000134
  private sealed class MergedTypeDescriptor
  {
    // 0x040004BE
    System.ComponentModel.ICustomTypeDescriptor _primary;
    // 0x040004BF
    System.ComponentModel.ICustomTypeDescriptor _secondary;
    // 0x060006FD  slot 65535  RVA 0x028257B0
    internal void .ctor(System.ComponentModel.ICustomTypeDescriptor primary, System.ComponentModel.ICustomTypeDescriptor secondary);
    // 0x060006FE  slot 4  RVA 0x028257E8
    private virtual sealed System.ComponentModel.AttributeCollection System.ComponentModel.ICustomTypeDescriptor.GetAttributes();
    // 0x060006FF  slot 5  RVA 0x02825918
    private virtual sealed System.ComponentModel.TypeConverter System.ComponentModel.ICustomTypeDescriptor.GetConverter();
    // 0x06000700  slot 6  RVA 0x02825A50
    private virtual sealed System.ComponentModel.PropertyDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetProperties();
    // 0x06000701  slot 7  RVA 0x02825B88
    private virtual sealed System.ComponentModel.PropertyDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetProperties(System.Attribute[] attributes);
    // 0x06000702  slot 8  RVA 0x02825CCC
    private virtual sealed object System.ComponentModel.ICustomTypeDescriptor.GetPropertyOwner(System.ComponentModel.PropertyDescriptor pd);
  }

  // token 0x02000136
  private sealed struct DefaultExtendedTypeDescriptor
  {
    // 0x040004C2
    TypeDescriptionNode _node;
    // 0x040004C3
    object _instance;
    // 0x0600070A  slot 65535  RVA 0x028260EC
    internal void .ctor(TypeDescriptionNode node, object instance);
    // 0x0600070B  slot 4  RVA 0x02835D94
    private virtual sealed System.ComponentModel.AttributeCollection System.ComponentModel.ICustomTypeDescriptor.GetAttributes();
    // 0x0600070C  slot 5  RVA 0x0283607C
    private virtual sealed System.ComponentModel.TypeConverter System.ComponentModel.ICustomTypeDescriptor.GetConverter();
    // 0x0600070D  slot 6  RVA 0x02836328
    private virtual sealed System.ComponentModel.PropertyDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetProperties();
    // 0x0600070E  slot 7  RVA 0x028365D4
    private virtual sealed System.ComponentModel.PropertyDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetProperties(System.Attribute[] attributes);
    // 0x0600070F  slot 8  RVA 0x02836894
    private virtual sealed object System.ComponentModel.ICustomTypeDescriptor.GetPropertyOwner(System.ComponentModel.PropertyDescriptor pd);
  }

  // token 0x02000137
  private sealed struct DefaultTypeDescriptor
  {
    // 0x040004C4
    TypeDescriptionNode _node;
    // 0x040004C5
    System.Type _objectType;
    // 0x040004C6
    object _instance;
    // 0x06000710  slot 65535  RVA 0x028263A4
    internal void .ctor(TypeDescriptionNode node, System.Type objectType, object instance);
    // 0x06000711  slot 4  RVA 0x02836ACC
    private virtual sealed System.ComponentModel.AttributeCollection System.ComponentModel.ICustomTypeDescriptor.GetAttributes();
    // 0x06000712  slot 5  RVA 0x02836D78
    private virtual sealed System.ComponentModel.TypeConverter System.ComponentModel.ICustomTypeDescriptor.GetConverter();
    // 0x06000713  slot 6  RVA 0x02837024
    private virtual sealed System.ComponentModel.PropertyDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetProperties();
    // 0x06000714  slot 7  RVA 0x028372D4
    private virtual sealed System.ComponentModel.PropertyDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetProperties(System.Attribute[] attributes);
    // 0x06000715  slot 8  RVA 0x02837598
    private virtual sealed object System.ComponentModel.ICustomTypeDescriptor.GetPropertyOwner(System.ComponentModel.PropertyDescriptor pd);
  }

  // token 0x02000135
  private sealed class TypeDescriptionNode : System.ComponentModel.TypeDescriptionProvider
  {
    // 0x040004C0
    TypeDescriptionNode Next;
    // 0x040004C1
    System.ComponentModel.TypeDescriptionProvider Provider;
    // 0x06000703  slot 65535  RVA 0x02825E10
    internal void .ctor(System.ComponentModel.TypeDescriptionProvider provider);
    // 0x06000704  slot 4  RVA 0x02825E3C
    public virtual object CreateInstance(System.IServiceProvider provider, System.Type objectType, System.Type[] argTypes, object[] args);
    // 0x06000705  slot 5  RVA 0x02825FC0
    public virtual System.Collections.IDictionary GetCache(object instance);
    // 0x06000706  slot 6  RVA 0x02826038
    public virtual System.ComponentModel.ICustomTypeDescriptor GetExtendedTypeDescriptor(object instance);
    // 0x06000707  slot 7  RVA 0x028260F4
    protected internal virtual System.ComponentModel.IExtenderProvider[] GetExtenderProviders(object instance);
    // 0x06000708  slot 8  RVA 0x0282616C
    public virtual System.Type GetReflectionType(System.Type objectType, object instance);
    // 0x06000709  slot 9  RVA 0x02826250
    public virtual System.ComponentModel.ICustomTypeDescriptor GetTypeDescriptor(System.Type objectType, object instance);
  }

  // token 0x02000138
  private sealed class TypeDescriptorComObject
  {
  }

  // token 0x02000139
  private sealed class TypeDescriptorInterface
  {
  }

namespace System.ComponentModel
{
  // token 0x0200012F
  public sealed class TypeDescriptor
  {
    // 0x040004AC
    System.ComponentModel.WeakHashtable _providerTable;
    // 0x040004AD
    System.Collections.Hashtable _providerTypeTable;
    // 0x040004AE
    System.Collections.Hashtable _defaultProviders;
    // 0x040004AF
    System.ComponentModel.WeakHashtable _associationTable;
    // 0x040004B0
    int _metadataVersion;
    // 0x040004B1
    int _collisionIndex;
    // 0x040004B2
    System.Diagnostics.BooleanSwitch TraceDescriptor;
    // 0x040004B3
    System.Guid[] _pipelineInitializeKeys;
    // 0x040004B4
    System.Guid[] _pipelineMergeKeys;
    // 0x040004B5
    System.Guid[] _pipelineFilterKeys;
    // 0x040004B6
    System.Guid[] _pipelineAttributeFilterKeys;
    // 0x040004B7
    object _internalSyncObject;
    // 0x040004B8
    System.ComponentModel.RefreshEventHandler Refreshed;
    // 0x060006D1  slot 65535  RVA 0x02FDA8D8
    public static System.Type get_ComObjectType();
    // 0x060006D2  slot 65535  RVA 0x02FDA950
    public static System.Type get_InterfaceType();
    // 0x060006D3  slot 65535  RVA 0x02FDA9C8
    internal static int get_MetadataVersion();
    // 0x060006D4  slot 65535  RVA 0x02FDAA2C
    public static void AddProvider(System.ComponentModel.TypeDescriptionProvider provider, System.Type type);
    // 0x060006D5  slot 65535  RVA 0x02FDB83C
    private static void CheckDefaultProvider(System.Type type);
    // 0x060006D6  slot 65535  RVA 0x02FDBED0
    public static object CreateInstance(System.IServiceProvider provider, System.Type objectType, System.Type[] argTypes, object[] args);
    // 0x060006D7  slot 65535  RVA 0x02FDC20C
    private static System.Collections.ArrayList FilterMembers(System.Collections.IList members, System.Attribute[] attributes);
    // 0x060006D8  slot 65535  RVA 0x02FDC63C
    public static object GetAssociation(System.Type type, object primary);
    // 0x060006D9  slot 65535  RVA 0x02FDCD3C
    public static System.ComponentModel.AttributeCollection GetAttributes(System.Type componentType);
    // 0x060006DA  slot 65535  RVA 0x02FDCFB0
    public static System.ComponentModel.AttributeCollection GetAttributes(object component);
    // 0x060006DB  slot 65535  RVA 0x02FDD014
    public static System.ComponentModel.AttributeCollection GetAttributes(object component, bool noCustomTypeDesc);
    // 0x060006DC  slot 65535  RVA 0x02FE01DC
    internal static System.Collections.IDictionary GetCache(object instance);
    // 0x060006DD  slot 65535  RVA 0x02FE0A58
    public static System.ComponentModel.TypeConverter GetConverter(System.Type type);
    // 0x060006DE  slot 65535  RVA 0x02FDCEB0
    internal static System.ComponentModel.ICustomTypeDescriptor GetDescriptor(System.Type type, string typeName);
    // 0x060006DF  slot 65535  RVA 0x02FDD4A8
    internal static System.ComponentModel.ICustomTypeDescriptor GetDescriptor(object component, bool noCustomTypeDesc);
    // 0x060006E0  slot 65535  RVA 0x02FDD6C0
    internal static System.ComponentModel.ICustomTypeDescriptor GetExtendedDescriptor(object component);
    // 0x060006E1  slot 65535  RVA 0x02FE0B54
    private static string GetExtenderCollisionSuffix(System.ComponentModel.MemberDescriptor member);
    // 0x060006E2  slot 65535  RVA 0x02FE0EB0
    private static System.Type GetNodeForBaseType(System.Type searchType);
    // 0x060006E3  slot 65535  RVA 0x02FE0FB4
    public static System.ComponentModel.PropertyDescriptorCollection GetProperties(object component);
    // 0x060006E4  slot 65535  RVA 0x02FE1018
    public static System.ComponentModel.PropertyDescriptorCollection GetProperties(object component, bool noCustomTypeDesc);
    // 0x060006E5  slot 65535  RVA 0x02FE1090
    private static System.ComponentModel.PropertyDescriptorCollection GetPropertiesImpl(object component, System.Attribute[] attributes, bool noCustomTypeDesc, bool noAttributes);
    // 0x060006E6  slot 65535  RVA 0x02FE1E44
    public static System.ComponentModel.TypeDescriptionProvider GetProvider(System.Type type);
    // 0x060006E7  slot 65535  RVA 0x02FE1F30
    internal static System.ComponentModel.TypeDescriptionProvider GetProviderRecursive(System.Type type);
    // 0x060006E8  slot 65535  RVA 0x02FE1F94
    public static System.Type GetReflectionType(System.Type type);
    // 0x060006E9  slot 65535  RVA 0x02FDC1A8
    private static TypeDescriptionNode NodeFor(System.Type type);
    // 0x060006EA  slot 65535  RVA 0x02FDACD4
    private static TypeDescriptionNode NodeFor(System.Type type, bool createDelegator);
    // 0x060006EB  slot 65535  RVA 0x02FE09F4
    private static TypeDescriptionNode NodeFor(object instance);
    // 0x060006EC  slot 65535  RVA 0x02FE2098
    private static TypeDescriptionNode NodeFor(object instance, bool createDelegator);
    // 0x060006ED  slot 65535  RVA 0x02FE1778
    private static System.Collections.ICollection PipelineAttributeFilter(int pipelineType, System.Collections.ICollection members, System.Attribute[] filter, object instance, System.Collections.IDictionary cache);
    // 0x060006EE  slot 65535  RVA 0x02FDE908
    private static System.Collections.ICollection PipelineFilter(int pipelineType, System.Collections.ICollection members, object instance, System.Collections.IDictionary cache);
    // 0x060006EF  slot 65535  RVA 0x02FE0254
    private static System.Collections.ICollection PipelineInitialize(int pipelineType, System.Collections.ICollection members, System.Collections.IDictionary cache);
    // 0x060006F0  slot 65535  RVA 0x02FDD784
    private static System.Collections.ICollection PipelineMerge(int pipelineType, System.Collections.ICollection primary, System.Collections.ICollection secondary, object instance, System.Collections.IDictionary cache);
    // 0x060006F1  slot 65535  RVA 0x02FE2224
    private static void RaiseRefresh(System.Type type);
    // 0x060006F2  slot 65535  RVA 0x02FDB2A8
    public static void Refresh(System.Type type);
    // 0x060006F3  slot 65535  RVA 0x02FDC5A8
    private static bool ShouldHideMember(System.ComponentModel.MemberDescriptor member, System.Attribute attribute);
    // 0x060006F4  slot 65535  RVA 0x02FE22E4
    public static void SortDescriptorArray(System.Collections.IList infos);
    // 0x060006F5  slot 65535  RVA 0x02FE23F0
    private static void .cctor();
    // 0x17000129
    public T ComObjectType { get; set; }
    // 0x1700012A
    public T InterfaceType { get; set; }
    // 0x1700012B
    public T MetadataVersion { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x0200013A
  public class UInt16Converter : System.ComponentModel.BaseNumberConverter
  {
    // 0x06000716  slot 9  RVA 0x045B7D08
    internal abstract System.Type get_TargetType();
    // 0x06000717  slot 10  RVA 0x045B7D80
    internal abstract object FromString(string value, int radix);
    // 0x06000718  slot 11  RVA 0x045B7E20
    internal abstract object FromString(string value, System.Globalization.NumberFormatInfo formatInfo);
    // 0x06000719  slot 13  RVA 0x045B7E98
    internal abstract string ToString(object value, System.Globalization.NumberFormatInfo formatInfo);
    // 0x1700012C
    public T TargetType { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x0200013B
  public class UInt32Converter : System.ComponentModel.BaseNumberConverter
  {
    // 0x0600071A  slot 9  RVA 0x045B7F48
    internal abstract System.Type get_TargetType();
    // 0x0600071B  slot 10  RVA 0x045B7FC0
    internal abstract object FromString(string value, int radix);
    // 0x0600071C  slot 11  RVA 0x045B8060
    internal abstract object FromString(string value, System.Globalization.NumberFormatInfo formatInfo);
    // 0x0600071D  slot 13  RVA 0x045B80D8
    internal abstract string ToString(object value, System.Globalization.NumberFormatInfo formatInfo);
    // 0x1700012D
    public T TargetType { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x0200013C
  public class UInt64Converter : System.ComponentModel.BaseNumberConverter
  {
    // 0x0600071E  slot 9  RVA 0x045B8188
    internal abstract System.Type get_TargetType();
    // 0x0600071F  slot 10  RVA 0x045B8200
    internal abstract object FromString(string value, int radix);
    // 0x06000720  slot 11  RVA 0x045B82A0
    internal abstract object FromString(string value, System.Globalization.NumberFormatInfo formatInfo);
    // 0x06000721  slot 13  RVA 0x045B8318
    internal abstract string ToString(object value, System.Globalization.NumberFormatInfo formatInfo);
    // 0x1700012E
    public T TargetType { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x0200013D
  public class Win32Exception : System.Runtime.InteropServices.ExternalException
  {
    // 0x040004C7
    int nativeErrorCode;
    // 0x040004C8
    bool s_ErrorMessagesInitialized;
    // 0x040004C9
    System.Collections.Generic.Dictionary<int, string> s_ErrorMessage;
    // 0x06000722  slot 65535  RVA 0x027F6EA4
    public void .ctor();
    // 0x06000723  slot 65535  RVA 0x027F4838
    public void .ctor(int error);
    // 0x06000724  slot 65535  RVA 0x027F7048
    public void .ctor(int error, string message);
    // 0x06000725  slot 65535  RVA 0x027F4654
    public void .ctor(string message);
    // 0x06000726  slot 65535  RVA 0x027F47AC
    public void .ctor(string message, System.Exception innerException);
    // 0x06000727  slot 65535  RVA 0x027F7078
    protected void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x06000728  slot 65535  RVA 0x027F710C
    public int get_NativeErrorCode();
    // 0x06000729  slot 12  RVA 0x027F49C4
    public virtual void GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x0600072A  slot 65535  RVA 0x027F6F10
    internal static string GetErrorMessage(int error);
    // 0x0600072B  slot 65535  RVA 0x027F7114
    private static void InitializeErrorMessages();
    // 0x0600072C  slot 65535  RVA 0x027F72A4
    public static void InitializeErrorMessages1();
    // 0x0600072D  slot 65535  RVA 0x027F7DD4
    private static void .cctor();
    // 0x1700012F
    public T NativeErrorCode { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x0200013E
  public interface BaseNumberConverter : System.ComponentModel.TypeConverter
  {
    // 0x0600072E  slot 8  RVA 0x038FF1DC
    internal abstract bool get_AllowHex();
    // 0x0600072F  slot 9  no body
    internal abstract System.Type get_TargetType();
    // 0x06000730  slot 10  no body
    internal abstract object FromString(string value, int radix);
    // 0x06000731  slot 11  no body
    internal abstract object FromString(string value, System.Globalization.NumberFormatInfo formatInfo);
    // 0x06000732  slot 12  RVA 0x038FF1E4
    internal abstract System.Exception FromStringError(string failedText, System.Exception innerException);
    // 0x06000733  slot 13  no body
    internal abstract string ToString(object value, System.Globalization.NumberFormatInfo formatInfo);
    // 0x06000734  slot 4  RVA 0x038FF338
    public virtual bool CanConvertFrom(System.ComponentModel.ITypeDescriptorContext context, System.Type sourceType);
    // 0x06000735  slot 6  RVA 0x038FF400
    public virtual object ConvertFrom(System.ComponentModel.ITypeDescriptorContext context, System.Globalization.CultureInfo culture, object value);
    // 0x06000736  slot 7  RVA 0x038FF7E8
    public virtual object ConvertTo(System.ComponentModel.ITypeDescriptorContext context, System.Globalization.CultureInfo culture, object value, System.Type destinationType);
    // 0x06000737  slot 5  RVA 0x038FFAC0
    public virtual bool CanConvertTo(System.ComponentModel.ITypeDescriptorContext context, System.Type t);
    // 0x06000738  slot 65535  RVA 0x038FFB08
    protected void .ctor();
    // 0x17000130
    public T AllowHex { get; set; }
    // 0x17000131
    public T TargetType { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x0200013F
  public sealed class NotifyParentPropertyAttribute : System.Attribute
  {
    // 0x040004CA
    System.ComponentModel.NotifyParentPropertyAttribute Yes;
    // 0x040004CB
    System.ComponentModel.NotifyParentPropertyAttribute No;
    // 0x040004CC
    System.ComponentModel.NotifyParentPropertyAttribute Default;
    // 0x040004CD
    bool notifyParent;
    // 0x06000739  slot 65535  RVA 0x0303CC8C
    public void .ctor(bool notifyParent);
    // 0x0600073A  slot 65535  RVA 0x0303CCBC
    public bool get_NotifyParent();
    // 0x0600073B  slot 0  RVA 0x0303CCC4
    public virtual bool Equals(object obj);
    // 0x0600073C  slot 2  RVA 0x0303CD5C
    public virtual int GetHashCode();
    // 0x0600073D  slot 6  RVA 0x0303CD64
    public virtual bool IsDefaultAttribute();
    // 0x0600073E  slot 65535  RVA 0x0303CDD8
    private static void .cctor();
    // 0x17000132
    public T NotifyParent { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x02000140
  public sealed enum RefreshProperties
  {
    // 0x040004CE
    int value__;
    // 0x040004CF
    System.ComponentModel.RefreshProperties None;
    // 0x040004D0
    System.ComponentModel.RefreshProperties All;
    // 0x040004D1
    System.ComponentModel.RefreshProperties Repaint;
  }
}

namespace System.ComponentModel
{
  // token 0x02000141
  public sealed class RefreshPropertiesAttribute : System.Attribute
  {
    // 0x040004D2
    System.ComponentModel.RefreshPropertiesAttribute All;
    // 0x040004D3
    System.ComponentModel.RefreshPropertiesAttribute Repaint;
    // 0x040004D4
    System.ComponentModel.RefreshPropertiesAttribute Default;
    // 0x040004D5
    System.ComponentModel.RefreshProperties refresh;
    // 0x0600073F  slot 65535  RVA 0x03A26C5C
    public void .ctor(System.ComponentModel.RefreshProperties refresh);
    // 0x06000740  slot 65535  RVA 0x03A26C88
    public System.ComponentModel.RefreshProperties get_RefreshProperties();
    // 0x06000741  slot 0  RVA 0x03A26C90
    public virtual bool Equals(object value);
    // 0x06000742  slot 2  RVA 0x03A26D0C
    public virtual int GetHashCode();
    // 0x06000743  slot 6  RVA 0x03A26D14
    public virtual bool IsDefaultAttribute();
    // 0x06000744  slot 65535  RVA 0x03A26D88
    private static void .cctor();
    // 0x17000133
    public T RefreshProperties { get; set; }
  }
}

namespace System.ComponentModel
{
  // token 0x02000142
  public class ToolboxItemAttribute : System.Attribute
  {
    // 0x040004D6
    string toolboxItemTypeName;
    // 0x040004D7
    System.ComponentModel.ToolboxItemAttribute Default;
    // 0x040004D8
    System.ComponentModel.ToolboxItemAttribute None;
    // 0x06000745  slot 6  RVA 0x02FD96DC
    public virtual bool IsDefaultAttribute();
    // 0x06000746  slot 65535  RVA 0x02FD9750
    public void .ctor(bool defaultType);
    // 0x06000747  slot 65535  RVA 0x02FD97B8
    public void .ctor(string toolboxItemTypeName);
    // 0x06000748  slot 65535  RVA 0x02FD9850
    public string get_ToolboxItemTypeName();
    // 0x06000749  slot 0  RVA 0x02FD98A8
    public virtual bool Equals(object obj);
    // 0x0600074A  slot 2  RVA 0x02FD99B4
    public virtual int GetHashCode();
    // 0x0600074B  slot 65535  RVA 0x02FD99D8
    private static void .cctor();
    // 0x17000134
    public T ToolboxItemTypeName { get; set; }
  }
}

  // token 0x02000144
  private class WeakKeyComparer
  {
    // 0x06000750  slot 4  RVA 0x028284D8
    private virtual sealed bool System.Collections.IEqualityComparer.Equals(object x, object y);
    // 0x06000751  slot 5  RVA 0x02828638
    private virtual sealed int System.Collections.IEqualityComparer.GetHashCode(object obj);
    // 0x06000752  slot 65535  RVA 0x02828658
    public void .ctor();
  }

namespace System.ComponentModel
{
  // token 0x02000143
  internal sealed class WeakHashtable : System.Collections.Hashtable
  {
    // 0x040004D9
    System.Collections.IEqualityComparer _comparer;
    // 0x0600074C  slot 65535  RVA 0x027E731C
    internal void .ctor();
    // 0x0600074D  slot 21  RVA 0x027E738C
    public virtual void Clear();
    // 0x0600074E  slot 34  RVA 0x027E7394
    public virtual void Remove(object key);
    // 0x0600074F  slot 65535  RVA 0x027E739C
    private static void .cctor();
  }
}

namespace System.ComponentModel.Design
{
  // token 0x02000145
  public class CheckoutException : System.Runtime.InteropServices.ExternalException
  {
    // 0x040004DA
    System.ComponentModel.Design.CheckoutException Canceled;
    // 0x06000753  slot 65535  RVA 0x039087A4
    public void .ctor();
    // 0x06000754  slot 65535  RVA 0x039087AC
    public void .ctor(string message, int errorCode);
    // 0x06000755  slot 65535  RVA 0x039087B4
    protected void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x06000756  slot 65535  RVA 0x039087BC
    private static void .cctor();
  }
}

namespace System.ComponentModel.Design
{
  // token 0x02000146
  public interface IComponentChangeService
  {
    // 0x06000757  slot 0  no body
    public virtual void OnComponentChanged(object component, System.ComponentModel.MemberDescriptor member, object oldValue, object newValue);
    // 0x06000758  slot 1  no body
    public virtual void OnComponentChanging(object component, System.ComponentModel.MemberDescriptor member);
  }
}

namespace System.ComponentModel.Design
{
  // token 0x02000147
  public interface IDesigner
  {
  }
}

namespace System.ComponentModel.Design
{
  // token 0x02000148
  public interface IDesignerHost
  {
    // 0x06000759  slot 0  no body
    public virtual System.ComponentModel.IComponent get_RootComponent();
    // 0x0600075A  slot 1  no body
    public virtual System.ComponentModel.Design.IDesigner GetDesigner(System.ComponentModel.IComponent component);
    // 0x17000135
    public T RootComponent { get; set; }
  }
}

namespace System.ComponentModel.Design
{
  // token 0x02000149
  public interface IDictionaryService
  {
    // 0x0600075B  slot 0  no body
    public virtual object GetValue(object key);
    // 0x0600075C  slot 1  no body
    public virtual void SetValue(object key, object value);
  }
}

namespace System.ComponentModel.Design
{
  // token 0x0200014A
  public interface IExtenderListService
  {
    // 0x0600075D  slot 0  no body
    public virtual System.ComponentModel.IExtenderProvider[] GetExtenderProviders();
  }
}

namespace System.ComponentModel.Design
{
  // token 0x0200014B
  public interface IReferenceService
  {
    // 0x0600075E  slot 0  no body
    public virtual object GetReference(string name);
    // 0x0600075F  slot 1  no body
    public virtual string GetName(object reference);
  }
}

namespace System.ComponentModel.Design
{
  // token 0x0200014C
  public interface IRootDesigner
  {
  }
}

namespace System.ComponentModel.Design
{
  // token 0x0200014D
  public interface ITypeDescriptorFilterService
  {
    // 0x06000760  slot 0  no body
    public virtual bool FilterAttributes(System.ComponentModel.IComponent component, System.Collections.IDictionary attributes);
    // 0x06000761  slot 1  no body
    public virtual bool FilterEvents(System.ComponentModel.IComponent component, System.Collections.IDictionary events);
    // 0x06000762  slot 2  no body
    public virtual bool FilterProperties(System.ComponentModel.IComponent component, System.Collections.IDictionary properties);
  }
}

namespace System.ComponentModel.Design.Serialization
{
  // token 0x0200014E
  public sealed class DesignerSerializerAttribute : System.Attribute
  {
    // 0x040004DB
    string serializerTypeName;
    // 0x040004DC
    string serializerBaseTypeName;
    // 0x040004DD
    string typeId;
    // 0x06000763  slot 65535  RVA 0x032A9A3C
    public void .ctor(string serializerTypeName, string baseSerializerTypeName);
    // 0x06000764  slot 4  RVA 0x032A9A74
    public virtual object get_TypeId();
    // 0x17000136
    public T TypeId { get; set; }
  }
}

namespace System.ComponentModel.Design.Serialization
{
  // token 0x0200014F
  public sealed class InstanceDescriptor
  {
    // 0x040004DE
    System.Reflection.MemberInfo member;
    // 0x040004DF
    System.Collections.ICollection arguments;
    // 0x040004E0
    bool isComplete;
    // 0x06000765  slot 65535  RVA 0x03C678FC
    public void .ctor(System.Reflection.MemberInfo member, System.Collections.ICollection arguments);
    // 0x06000766  slot 65535  RVA 0x03C67904
    public void .ctor(System.Reflection.MemberInfo member, System.Collections.ICollection arguments, bool isComplete);
    // 0x06000767  slot 65535  RVA 0x03C67DE0
    public object Invoke();
  }
}

namespace System.ComponentModel.Design.Serialization
{
  // token 0x02000150
  public sealed class RootDesignerSerializerAttribute : System.Attribute
  {
    // 0x040004E1
    bool reloadable;
    // 0x040004E2
    string serializerTypeName;
    // 0x040004E3
    string serializerBaseTypeName;
    // 0x040004E4
    string typeId;
    // 0x06000768  slot 65535  RVA 0x02FC5518
    public void .ctor(string serializerTypeName, string baseSerializerTypeName, bool reloadable);
    // 0x06000769  slot 4  RVA 0x02FC555C
    public virtual object get_TypeId();
    // 0x17000137
    public T TypeId { get; set; }
  }
}

namespace System.Security.Authentication
{
  // token 0x02000151
  public class AuthenticationException : System.SystemException
  {
    // 0x0600076A  slot 65535  RVA 0x038FDE80
    public void .ctor();
    // 0x0600076B  slot 65535  RVA 0x038FDEDC
    public void .ctor(string message, System.Exception innerException);
    // 0x0600076C  slot 65535  RVA 0x038FDEE4
    protected void .ctor(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext);
  }
}

namespace System.Security.Authentication
{
  // token 0x02000152
  public sealed enum SslProtocols
  {
    // 0x040004E5
    int value__;
    // 0x040004E6
    System.Security.Authentication.SslProtocols None;
    // 0x040004E7
    System.Security.Authentication.SslProtocols Ssl2;
    // 0x040004E8
    System.Security.Authentication.SslProtocols Ssl3;
    // 0x040004E9
    System.Security.Authentication.SslProtocols Tls;
    // 0x040004EA
    System.Security.Authentication.SslProtocols Tls11;
    // 0x040004EB
    System.Security.Authentication.SslProtocols Tls12;
    // 0x040004EC
    System.Security.Authentication.SslProtocols Default;
  }
}

namespace System.Security.Authentication.ExtendedProtection
{
  // token 0x02000153
  public class ServiceNameCollection : System.Collections.ReadOnlyCollectionBase
  {
  }
}

namespace System.Security.Authentication.ExtendedProtection
{
  // token 0x02000154
  public class ExtendedProtectionPolicy
  {
    // 0x0600076D  slot 65535  RVA 0x032B5208
    public void .ctor(System.Security.Authentication.ExtendedProtection.PolicyEnforcement policyEnforcement);
    // 0x0600076E  slot 65535  RVA 0x032B5210
    protected void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x0600076F  slot 3  RVA 0x032B5258
    public virtual string ToString();
    // 0x06000770  slot 4  RVA 0x032B5260
    private virtual sealed void System.Runtime.Serialization.ISerializable.GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
  }
}

namespace System.Security.Authentication.ExtendedProtection
{
  // token 0x02000155
  public class ExtendedProtectionPolicyTypeConverter : System.ComponentModel.TypeConverter
  {
    // 0x06000771  slot 5  RVA 0x032B52A0
    public virtual bool CanConvertTo(System.ComponentModel.ITypeDescriptorContext context, System.Type destinationType);
    // 0x06000772  slot 7  RVA 0x032B52E0
    public virtual object ConvertTo(System.ComponentModel.ITypeDescriptorContext context, System.Globalization.CultureInfo culture, object value, System.Type destinationType);
    // 0x06000773  slot 65535  RVA 0x032B5320
    public void .ctor();
  }
}

namespace System.Security.Authentication.ExtendedProtection
{
  // token 0x02000156
  public sealed enum PolicyEnforcement
  {
    // 0x040004ED
    int value__;
    // 0x040004EE
    System.Security.Authentication.ExtendedProtection.PolicyEnforcement Never;
    // 0x040004EF
    System.Security.Authentication.ExtendedProtection.PolicyEnforcement WhenSupported;
    // 0x040004F0
    System.Security.Authentication.ExtendedProtection.PolicyEnforcement Always;
  }
}

namespace System.Security.Cryptography
{
  // token 0x02000157
  public sealed enum OidGroup
  {
    // 0x040004F1
    int value__;
    // 0x040004F2
    System.Security.Cryptography.OidGroup All;
    // 0x040004F3
    System.Security.Cryptography.OidGroup HashAlgorithm;
    // 0x040004F4
    System.Security.Cryptography.OidGroup EncryptionAlgorithm;
    // 0x040004F5
    System.Security.Cryptography.OidGroup PublicKeyAlgorithm;
    // 0x040004F6
    System.Security.Cryptography.OidGroup SignatureAlgorithm;
    // 0x040004F7
    System.Security.Cryptography.OidGroup Attribute;
    // 0x040004F8
    System.Security.Cryptography.OidGroup ExtensionOrAttribute;
    // 0x040004F9
    System.Security.Cryptography.OidGroup EnhancedKeyUsage;
    // 0x040004FA
    System.Security.Cryptography.OidGroup Policy;
    // 0x040004FB
    System.Security.Cryptography.OidGroup Template;
    // 0x040004FC
    System.Security.Cryptography.OidGroup KeyDerivationFunction;
  }
}

namespace System.Security.Cryptography
{
  // token 0x02000158
  public sealed class Oid
  {
    // 0x040004FD
    string m_value;
    // 0x040004FE
    string m_friendlyName;
    // 0x040004FF
    System.Security.Cryptography.OidGroup m_group;
    // 0x06000774  slot 65535  RVA 0x0303D93C
    public void .ctor(string oid);
    // 0x06000775  slot 65535  RVA 0x0303D988
    internal void .ctor(string oid, System.Security.Cryptography.OidGroup group, bool lookupFriendlyName);
    // 0x06000776  slot 65535  RVA 0x0303D9E8
    public void .ctor(string value, string friendlyName);
    // 0x06000777  slot 65535  RVA 0x0303DA20
    public void .ctor(System.Security.Cryptography.Oid oid);
    // 0x06000778  slot 65535  RVA 0x0303DAAC
    public string get_Value();
    // 0x06000779  slot 65535  RVA 0x0303DAB4
    public void set_Value(string value);
    // 0x0600077A  slot 65535  RVA 0x0303DABC
    public string get_FriendlyName();
    // 0x17000138
    public T Value { get; set; }
    // 0x17000139
    public T FriendlyName { get; set; }
  }
}

namespace System.Security.Cryptography
{
  // token 0x02000159
  public sealed class OidCollection
  {
    // 0x04000500
    System.Collections.ArrayList m_list;
    // 0x0600077B  slot 65535  RVA 0x0303DB04
    public void .ctor();
    // 0x0600077C  slot 65535  RVA 0x0303DB6C
    public int Add(System.Security.Cryptography.Oid oid);
    // 0x0600077D  slot 65535  RVA 0x0303DB90
    public System.Security.Cryptography.Oid get_Item(int index);
    // 0x0600077E  slot 5  RVA 0x0303DC14
    public virtual sealed int get_Count();
    // 0x0600077F  slot 8  RVA 0x0303DC38
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x06000780  slot 4  RVA 0x0303DC98
    private virtual sealed void System.Collections.ICollection.CopyTo(System.Array array, int index);
    // 0x06000781  slot 7  RVA 0x0303DE7C
    public virtual sealed bool get_IsSynchronized();
    // 0x06000782  slot 6  RVA 0x0303DE84
    public virtual sealed object get_SyncRoot();
    // 0x1700013A
    public T Item { get; set; }
    // 0x1700013B
    public T Count { get; set; }
    // 0x1700013C
    public T IsSynchronized { get; set; }
    // 0x1700013D
    public T SyncRoot { get; set; }
  }
}

namespace System.Security.Cryptography
{
  // token 0x0200015A
  public sealed class OidEnumerator
  {
    // 0x04000501
    System.Security.Cryptography.OidCollection m_oids;
    // 0x04000502
    int m_current;
    // 0x06000783  slot 65535  RVA 0x03A128A0
    internal void .ctor(System.Security.Cryptography.OidCollection oids);
    // 0x06000784  slot 5  RVA 0x03A128D4
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x06000785  slot 4  RVA 0x03A128F8
    public virtual sealed bool MoveNext();
    // 0x06000786  slot 6  RVA 0x03A12950
    public virtual sealed void Reset();
    // 0x1700013E
    public T System.Collections.IEnumerator.Current { get; set; }
  }
}

namespace System.Security.Cryptography
{
  // token 0x0200015B
  internal sealed interface CAPI
  {
    // 0x06000787  slot 65535  RVA 0x03901434
    public static string CryptFindOIDInfoNameFromKey(string key, System.Security.Cryptography.OidGroup oidGroup);
    // 0x06000788  slot 65535  RVA 0x03901F9C
    public static string CryptFindOIDInfoKeyFromName(string name, System.Security.Cryptography.OidGroup oidGroup);
  }
}

namespace System.Security.Cryptography
{
  // token 0x0200015C
  internal sealed enum AsnDecodeStatus
  {
    // 0x04000503
    int value__;
    // 0x04000504
    System.Security.Cryptography.AsnDecodeStatus NotDecoded;
    // 0x04000505
    System.Security.Cryptography.AsnDecodeStatus Ok;
    // 0x04000506
    System.Security.Cryptography.AsnDecodeStatus BadAsn;
    // 0x04000507
    System.Security.Cryptography.AsnDecodeStatus BadTag;
    // 0x04000508
    System.Security.Cryptography.AsnDecodeStatus BadLength;
    // 0x04000509
    System.Security.Cryptography.AsnDecodeStatus InformationNotAvailable;
  }
}

namespace System.Security.Cryptography
{
  // token 0x0200015D
  public class AsnEncodedData
  {
    // 0x0400050A
    System.Security.Cryptography.Oid _oid;
    // 0x0400050B
    byte[] _raw;
    // 0x06000789  slot 65535  RVA 0x038FB20C
    protected void .ctor();
    // 0x0600078A  slot 65535  RVA 0x038FB214
    public void .ctor(System.Security.Cryptography.Oid oid, byte[] rawData);
    // 0x0600078B  slot 65535  RVA 0x038FB25C
    public void set_Oid(System.Security.Cryptography.Oid value);
    // 0x0600078C  slot 65535  RVA 0x038FB3A4
    public byte[] get_RawData();
    // 0x0600078D  slot 65535  RVA 0x038FB2D4
    public void set_RawData(byte[] value);
    // 0x0600078E  slot 4  RVA 0x038FB3AC
    public virtual void CopyFrom(System.Security.Cryptography.AsnEncodedData asnEncodedData);
    // 0x0600078F  slot 5  RVA 0x038FB4A4
    internal abstract string ToString(bool multiLine);
    // 0x06000790  slot 65535  RVA 0x038FC27C
    internal string Default(bool multiLine);
    // 0x06000791  slot 65535  RVA 0x038FB678
    internal string BasicConstraintsExtension(bool multiLine);
    // 0x06000792  slot 65535  RVA 0x038FB78C
    internal string EnhancedKeyUsageExtension(bool multiLine);
    // 0x06000793  slot 65535  RVA 0x038FB8A0
    internal string KeyUsageExtension(bool multiLine);
    // 0x06000794  slot 65535  RVA 0x038FB9B4
    internal string SubjectKeyIdentifierExtension(bool multiLine);
    // 0x06000795  slot 65535  RVA 0x038FBAC8
    internal string SubjectAltName(bool multiLine);
    // 0x06000796  slot 65535  RVA 0x038FBE98
    internal string NetscapeCertType(bool multiLine);
    // 0x1700013F
    public void Oid { get; set; }
    // 0x17000140
    public T RawData { get; set; }
  }
}

namespace System.Security.Cryptography.X509Certificates
{
  // token 0x0200015E
  public sealed enum StoreLocation
  {
    // 0x0400050C
    int value__;
    // 0x0400050D
    System.Security.Cryptography.X509Certificates.StoreLocation CurrentUser;
    // 0x0400050E
    System.Security.Cryptography.X509Certificates.StoreLocation LocalMachine;
  }
}

namespace System.Security.Cryptography.X509Certificates
{
  // token 0x0200015F
  public sealed enum X509ChainStatusFlags
  {
    // 0x0400050F
    int value__;
    // 0x04000510
    System.Security.Cryptography.X509Certificates.X509ChainStatusFlags NoError;
    // 0x04000511
    System.Security.Cryptography.X509Certificates.X509ChainStatusFlags NotTimeValid;
    // 0x04000512
    System.Security.Cryptography.X509Certificates.X509ChainStatusFlags NotTimeNested;
    // 0x04000513
    System.Security.Cryptography.X509Certificates.X509ChainStatusFlags Revoked;
    // 0x04000514
    System.Security.Cryptography.X509Certificates.X509ChainStatusFlags NotSignatureValid;
    // 0x04000515
    System.Security.Cryptography.X509Certificates.X509ChainStatusFlags NotValidForUsage;
    // 0x04000516
    System.Security.Cryptography.X509Certificates.X509ChainStatusFlags UntrustedRoot;
    // 0x04000517
    System.Security.Cryptography.X509Certificates.X509ChainStatusFlags RevocationStatusUnknown;
    // 0x04000518
    System.Security.Cryptography.X509Certificates.X509ChainStatusFlags Cyclic;
    // 0x04000519
    System.Security.Cryptography.X509Certificates.X509ChainStatusFlags InvalidExtension;
    // 0x0400051A
    System.Security.Cryptography.X509Certificates.X509ChainStatusFlags InvalidPolicyConstraints;
    // 0x0400051B
    System.Security.Cryptography.X509Certificates.X509ChainStatusFlags InvalidBasicConstraints;
    // 0x0400051C
    System.Security.Cryptography.X509Certificates.X509ChainStatusFlags InvalidNameConstraints;
    // 0x0400051D
    System.Security.Cryptography.X509Certificates.X509ChainStatusFlags HasNotSupportedNameConstraint;
    // 0x0400051E
    System.Security.Cryptography.X509Certificates.X509ChainStatusFlags HasNotDefinedNameConstraint;
    // 0x0400051F
    System.Security.Cryptography.X509Certificates.X509ChainStatusFlags HasNotPermittedNameConstraint;
    // 0x04000520
    System.Security.Cryptography.X509Certificates.X509ChainStatusFlags HasExcludedNameConstraint;
    // 0x04000521
    System.Security.Cryptography.X509Certificates.X509ChainStatusFlags PartialChain;
    // 0x04000522
    System.Security.Cryptography.X509Certificates.X509ChainStatusFlags CtlNotTimeValid;
    // 0x04000523
    System.Security.Cryptography.X509Certificates.X509ChainStatusFlags CtlNotSignatureValid;
    // 0x04000524
    System.Security.Cryptography.X509Certificates.X509ChainStatusFlags CtlNotValidForUsage;
    // 0x04000525
    System.Security.Cryptography.X509Certificates.X509ChainStatusFlags OfflineRevocation;
    // 0x04000526
    System.Security.Cryptography.X509Certificates.X509ChainStatusFlags NoIssuanceChainPolicy;
    // 0x04000527
    System.Security.Cryptography.X509Certificates.X509ChainStatusFlags ExplicitDistrust;
    // 0x04000528
    System.Security.Cryptography.X509Certificates.X509ChainStatusFlags HasNotSupportedCriticalExtension;
    // 0x04000529
    System.Security.Cryptography.X509Certificates.X509ChainStatusFlags HasWeakSignature;
  }
}

namespace System.Security.Cryptography.X509Certificates
{
  // token 0x02000160
  public sealed enum X509KeyUsageFlags
  {
    // 0x0400052A
    int value__;
    // 0x0400052B
    System.Security.Cryptography.X509Certificates.X509KeyUsageFlags None;
    // 0x0400052C
    System.Security.Cryptography.X509Certificates.X509KeyUsageFlags EncipherOnly;
    // 0x0400052D
    System.Security.Cryptography.X509Certificates.X509KeyUsageFlags CrlSign;
    // 0x0400052E
    System.Security.Cryptography.X509Certificates.X509KeyUsageFlags KeyCertSign;
    // 0x0400052F
    System.Security.Cryptography.X509Certificates.X509KeyUsageFlags KeyAgreement;
    // 0x04000530
    System.Security.Cryptography.X509Certificates.X509KeyUsageFlags DataEncipherment;
    // 0x04000531
    System.Security.Cryptography.X509Certificates.X509KeyUsageFlags KeyEncipherment;
    // 0x04000532
    System.Security.Cryptography.X509Certificates.X509KeyUsageFlags NonRepudiation;
    // 0x04000533
    System.Security.Cryptography.X509Certificates.X509KeyUsageFlags DigitalSignature;
    // 0x04000534
    System.Security.Cryptography.X509Certificates.X509KeyUsageFlags DecipherOnly;
  }
}

namespace System.Security.Cryptography.X509Certificates
{
  // token 0x02000161
  public sealed enum X509RevocationFlag
  {
    // 0x04000535
    int value__;
    // 0x04000536
    System.Security.Cryptography.X509Certificates.X509RevocationFlag EndCertificateOnly;
    // 0x04000537
    System.Security.Cryptography.X509Certificates.X509RevocationFlag EntireChain;
    // 0x04000538
    System.Security.Cryptography.X509Certificates.X509RevocationFlag ExcludeRoot;
  }
}

namespace System.Security.Cryptography.X509Certificates
{
  // token 0x02000162
  public sealed enum X509RevocationMode
  {
    // 0x04000539
    int value__;
    // 0x0400053A
    System.Security.Cryptography.X509Certificates.X509RevocationMode NoCheck;
    // 0x0400053B
    System.Security.Cryptography.X509Certificates.X509RevocationMode Online;
    // 0x0400053C
    System.Security.Cryptography.X509Certificates.X509RevocationMode Offline;
  }
}

namespace System.Security.Cryptography.X509Certificates
{
  // token 0x02000163
  public sealed enum X509SubjectKeyIdentifierHashAlgorithm
  {
    // 0x0400053D
    int value__;
    // 0x0400053E
    System.Security.Cryptography.X509Certificates.X509SubjectKeyIdentifierHashAlgorithm Sha1;
    // 0x0400053F
    System.Security.Cryptography.X509Certificates.X509SubjectKeyIdentifierHashAlgorithm ShortSha1;
    // 0x04000540
    System.Security.Cryptography.X509Certificates.X509SubjectKeyIdentifierHashAlgorithm CapiSha1;
  }
}

namespace System.Security.Cryptography.X509Certificates
{
  // token 0x02000164
  public sealed enum X509VerificationFlags
  {
    // 0x04000541
    int value__;
    // 0x04000542
    System.Security.Cryptography.X509Certificates.X509VerificationFlags NoFlag;
    // 0x04000543
    System.Security.Cryptography.X509Certificates.X509VerificationFlags IgnoreNotTimeValid;
    // 0x04000544
    System.Security.Cryptography.X509Certificates.X509VerificationFlags IgnoreCtlNotTimeValid;
    // 0x04000545
    System.Security.Cryptography.X509Certificates.X509VerificationFlags IgnoreNotTimeNested;
    // 0x04000546
    System.Security.Cryptography.X509Certificates.X509VerificationFlags IgnoreInvalidBasicConstraints;
    // 0x04000547
    System.Security.Cryptography.X509Certificates.X509VerificationFlags AllowUnknownCertificateAuthority;
    // 0x04000548
    System.Security.Cryptography.X509Certificates.X509VerificationFlags IgnoreWrongUsage;
    // 0x04000549
    System.Security.Cryptography.X509Certificates.X509VerificationFlags IgnoreInvalidName;
    // 0x0400054A
    System.Security.Cryptography.X509Certificates.X509VerificationFlags IgnoreInvalidPolicy;
    // 0x0400054B
    System.Security.Cryptography.X509Certificates.X509VerificationFlags IgnoreEndRevocationUnknown;
    // 0x0400054C
    System.Security.Cryptography.X509Certificates.X509VerificationFlags IgnoreCtlSignerRevocationUnknown;
    // 0x0400054D
    System.Security.Cryptography.X509Certificates.X509VerificationFlags IgnoreCertificateAuthorityRevocationUnknown;
    // 0x0400054E
    System.Security.Cryptography.X509Certificates.X509VerificationFlags IgnoreRootRevocationUnknown;
    // 0x0400054F
    System.Security.Cryptography.X509Certificates.X509VerificationFlags AllFlags;
  }
}

namespace System.Security.Cryptography.X509Certificates
{
  // token 0x02000165
  internal class X509Utils
  {
    // 0x06000797  slot 65535  RVA 0x021981CC
    internal static string FindOidInfo(uint keyType, string keyValue, System.Security.Cryptography.OidGroup oidGroup);
    // 0x06000798  slot 65535  RVA 0x021982D8
    internal static string FindOidInfoWithFallback(uint key, string value, System.Security.Cryptography.OidGroup group);
  }
}

namespace System.Security.Cryptography.X509Certificates
{
  // token 0x02000166
  public sealed class PublicKey
  {
    // 0x04000550
    System.Security.Cryptography.AsymmetricAlgorithm _key;
    // 0x04000551
    System.Security.Cryptography.AsnEncodedData _keyValue;
    // 0x04000552
    System.Security.Cryptography.AsnEncodedData _params;
    // 0x04000553
    System.Security.Cryptography.Oid _oid;
    // 0x04000554
    byte[] Empty;
    // 0x06000799  slot 65535  RVA 0x03A1B9BC
    internal void .ctor(Mono.Security.X509.X509Certificate certificate);
    // 0x0600079A  slot 65535  RVA 0x03A1BDA4
    public System.Security.Cryptography.AsnEncodedData get_EncodedKeyValue();
    // 0x0600079B  slot 65535  RVA 0x03A1BDAC
    public System.Security.Cryptography.AsnEncodedData get_EncodedParameters();
    // 0x0600079C  slot 65535  RVA 0x03A1BDB4
    public System.Security.Cryptography.AsymmetricAlgorithm get_Key();
    // 0x0600079D  slot 65535  RVA 0x03A1C7D8
    public System.Security.Cryptography.Oid get_Oid();
    // 0x0600079E  slot 65535  RVA 0x03A1C7E0
    private static byte[] GetUnsignedBigInteger(byte[] integer);
    // 0x0600079F  slot 65535  RVA 0x03A1C33C
    internal static System.Security.Cryptography.DSA DecodeDSA(byte[] rawPublicKey, byte[] rawParameters);
    // 0x060007A0  slot 65535  RVA 0x03A1BF80
    internal static System.Security.Cryptography.RSA DecodeRSA(byte[] rawPublicKey);
    // 0x060007A1  slot 65535  RVA 0x03A1C888
    private static void .cctor();
    // 0x17000141
    public T EncodedKeyValue { get; set; }
    // 0x17000142
    public T EncodedParameters { get; set; }
    // 0x17000143
    public T Key { get; set; }
    // 0x17000144
    public T Oid { get; set; }
  }
}

namespace System.Security.Cryptography.X509Certificates
{
  // token 0x02000167
  public sealed class X500DistinguishedName : System.Security.Cryptography.AsnEncodedData
  {
  }
}

namespace System.Security.Cryptography.X509Certificates
{
  // token 0x02000168
  public sealed class X509BasicConstraintsExtension : System.Security.Cryptography.X509Certificates.X509Extension
  {
    // 0x04000555
    string oid;
    // 0x04000556
    string friendlyName;
    // 0x04000557
    bool _certificateAuthority;
    // 0x04000558
    bool _hasPathLengthConstraint;
    // 0x04000559
    int _pathLengthConstraint;
    // 0x0400055A
    System.Security.Cryptography.AsnDecodeStatus _status;
    // 0x060007A2  slot 65535  RVA 0x027F8938
    public void .ctor();
    // 0x060007A3  slot 65535  RVA 0x027F89D0
    public void .ctor(System.Security.Cryptography.AsnEncodedData encodedBasicConstraints, bool critical);
    // 0x060007A4  slot 65535  RVA 0x027F8C7C
    public void .ctor(bool certificateAuthority, bool hasPathLengthConstraint, int pathLengthConstraint, bool critical);
    // 0x060007A5  slot 65535  RVA 0x027F8F28
    public bool get_CertificateAuthority();
    // 0x060007A6  slot 65535  RVA 0x027F8F94
    public bool get_HasPathLengthConstraint();
    // 0x060007A7  slot 65535  RVA 0x027F9000
    public int get_PathLengthConstraint();
    // 0x060007A8  slot 4  RVA 0x027F906C
    public virtual void CopyFrom(System.Security.Cryptography.AsnEncodedData asnEncodedData);
    // 0x060007A9  slot 65535  RVA 0x027F8A9C
    internal System.Security.Cryptography.AsnDecodeStatus Decode(byte[] extension);
    // 0x060007AA  slot 65535  RVA 0x027F8DB4
    internal byte[] Encode();
    // 0x060007AB  slot 5  RVA 0x027F923C
    internal abstract string ToString(bool multiLine);
    // 0x17000145
    public T CertificateAuthority { get; set; }
    // 0x17000146
    public T HasPathLengthConstraint { get; set; }
    // 0x17000147
    public T PathLengthConstraint { get; set; }
  }
}

namespace System.Security.Cryptography.X509Certificates
{
  // token 0x02000169
  public class X509Certificate2 : System.Security.Cryptography.X509Certificates.X509Certificate
  {
    // 0x0400055B
    string friendlyName;
    // 0x0400055C
    byte[] signedData;
    // 0x060007AC  slot 65535  RVA 0x027F94C4
    internal System.Security.Cryptography.X509Certificates.X509Certificate2Impl get_Impl();
    // 0x060007AD  slot 65535  RVA 0x027F955C
    public void .ctor();
    // 0x060007AE  slot 65535  RVA 0x027F95B8
    public void .ctor(byte[] rawData);
    // 0x060007AF  slot 65535  RVA 0x027F9640
    public void .ctor(string fileName);
    // 0x060007B0  slot 65535  RVA 0x027F96D0
    protected void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x060007B1  slot 65535  RVA 0x027F9754
    public System.DateTime get_NotAfter();
    // 0x060007B2  slot 65535  RVA 0x027F9798
    public System.DateTime get_NotBefore();
    // 0x060007B3  slot 65535  RVA 0x027F97DC
    public System.Security.Cryptography.AsymmetricAlgorithm get_PrivateKey();
    // 0x060007B4  slot 65535  RVA 0x027F9804
    public void set_PrivateKey(System.Security.Cryptography.AsymmetricAlgorithm value);
    // 0x060007B5  slot 65535  RVA 0x027F983C
    public System.Security.Cryptography.X509Certificates.PublicKey get_PublicKey();
    // 0x060007B6  slot 65535  RVA 0x027F9864
    public string get_SerialNumber();
    // 0x060007B7  slot 65535  RVA 0x027F9870
    public System.Security.Cryptography.Oid get_SignatureAlgorithm();
    // 0x060007B8  slot 65535  RVA 0x027F9898
    public string get_Thumbprint();
    // 0x060007B9  slot 65535  RVA 0x027F98A4
    public int get_Version();
    // 0x060007BA  slot 14  RVA 0x027F98CC
    public virtual void Import(byte[] rawData, string password, System.Security.Cryptography.X509Certificates.X509KeyStorageFlags keyStorageFlags);
    // 0x060007BB  slot 15  RVA 0x027F990C
    public virtual void Import(string fileName, string password, System.Security.Cryptography.X509Certificates.X509KeyStorageFlags keyStorageFlags);
    // 0x060007BC  slot 17  RVA 0x027F9960
    public virtual void Reset();
    // 0x060007BD  slot 3  RVA 0x027F99BC
    public virtual string ToString();
    // 0x060007BE  slot 13  RVA 0x027F9A2C
    public virtual string ToString(bool verbose);
    // 0x060007BF  slot 65535  RVA 0x027F9F68
    private static void AppendBuffer(System.Text.StringBuilder sb, byte[] buffer);
    // 0x060007C0  slot 65535  RVA 0x027FA068
    private static void .cctor();
    // 0x17000148
    public T Impl { get; set; }
    // 0x17000149
    public T NotAfter { get; set; }
    // 0x1700014A
    public T NotBefore { get; set; }
    // 0x1700014B
    public T PrivateKey { get; set; }
    // 0x1700014C
    public T PublicKey { get; set; }
    // 0x1700014D
    public T SerialNumber { get; set; }
    // 0x1700014E
    public T SignatureAlgorithm { get; set; }
    // 0x1700014F
    public TProcessor Thumbprint { get; set; }
    // 0x17000150
    public ArrayType Version { get; set; }
  }
}

namespace System.Security.Cryptography.X509Certificates
{
  // token 0x0200016A
  public class X509Certificate2Collection : System.Security.Cryptography.X509Certificates.X509CertificateCollection
  {
    // 0x0400055D
    string[] newline_split;
    // 0x060007C1  slot 65535  RVA 0x027FA0F8
    private static void .cctor();
  }
}

namespace System.Security.Cryptography.X509Certificates
{
  // token 0x0200016B
  internal interface X509Certificate2Impl : System.Security.Cryptography.X509Certificates.X509CertificateImpl
  {
    // 0x060007C2  slot 17  no body
    public virtual System.Security.Cryptography.AsymmetricAlgorithm get_PrivateKey();
    // 0x060007C3  slot 18  no body
    public virtual void set_PrivateKey(System.Security.Cryptography.AsymmetricAlgorithm value);
    // 0x060007C4  slot 19  no body
    public virtual System.Security.Cryptography.X509Certificates.PublicKey get_PublicKey();
    // 0x060007C5  slot 20  no body
    public virtual System.Security.Cryptography.Oid get_SignatureAlgorithm();
    // 0x060007C6  slot 21  no body
    public virtual int get_Version();
    // 0x060007C7  slot 22  no body
    internal abstract System.Security.Cryptography.X509Certificates.X509CertificateImplCollection get_IntermediateCertificates();
    // 0x060007C8  slot 23  no body
    public virtual void Import(byte[] rawData, string password, System.Security.Cryptography.X509Certificates.X509KeyStorageFlags keyStorageFlags);
    // 0x060007C9  slot 24  no body
    public virtual void Reset();
    // 0x060007CA  slot 65535  RVA 0x027FA1B8
    protected void .ctor();
    // 0x17000151
    public T PrivateKey { get; set; }
    // 0x17000152
    public T PublicKey { get; set; }
    // 0x17000153
    public T SignatureAlgorithm { get; set; }
    // 0x17000154
    public T Version { get; set; }
    // 0x17000155
    public T IntermediateCertificates { get; set; }
  }
}

namespace System.Security.Cryptography.X509Certificates
{
  // token 0x0200016C
  internal class X509Certificate2ImplMono : System.Security.Cryptography.X509Certificates.X509Certificate2Impl
  {
    // 0x0400055E
    bool _archived;
    // 0x0400055F
    System.Security.Cryptography.X509Certificates.X509ExtensionCollection _extensions;
    // 0x04000560
    System.Security.Cryptography.X509Certificates.PublicKey _publicKey;
    // 0x04000561
    System.Security.Cryptography.X509Certificates.X500DistinguishedName issuer_name;
    // 0x04000562
    System.Security.Cryptography.X509Certificates.X500DistinguishedName subject_name;
    // 0x04000563
    System.Security.Cryptography.Oid signature_algorithm;
    // 0x04000564
    System.Security.Cryptography.X509Certificates.X509CertificateImplCollection intermediateCerts;
    // 0x04000565
    Mono.Security.X509.X509Certificate _cert;
    // 0x04000566
    string empty_error;
    // 0x04000567
    byte[] commonName;
    // 0x04000568
    byte[] email;
    // 0x04000569
    byte[] signedData;
    // 0x060007CB  slot 5  RVA 0x027FA1C0
    public virtual bool get_IsValid();
    // 0x060007CC  slot 65535  RVA 0x027FA1D0
    private void .ctor(Mono.Security.X509.X509Certificate cert);
    // 0x060007CD  slot 65535  RVA 0x027FA1FC
    private void .ctor(System.Security.Cryptography.X509Certificates.X509Certificate2ImplMono other);
    // 0x060007CE  slot 6  RVA 0x027FA248
    public virtual System.Security.Cryptography.X509Certificates.X509CertificateImpl Clone();
    // 0x060007CF  slot 7  RVA 0x027FA2B0
    public virtual string GetIssuerName(bool legacyV1Mode);
    // 0x060007D0  slot 8  RVA 0x027FA37C
    public virtual string GetSubjectName(bool legacyV1Mode);
    // 0x060007D1  slot 9  RVA 0x027FA44C
    public virtual byte[] GetRawCertData();
    // 0x060007D2  slot 12  RVA 0x027FA484
    protected virtual byte[] GetCertHash(bool lazy);
    // 0x060007D3  slot 10  RVA 0x027FA4E0
    public virtual System.DateTime GetValidFrom();
    // 0x060007D4  slot 11  RVA 0x027FA51C
    public virtual System.DateTime GetValidUntil();
    // 0x060007D5  slot 13  RVA 0x027FA558
    public virtual bool Equals(System.Security.Cryptography.X509Certificates.X509CertificateImpl other, bool result);
    // 0x060007D6  slot 14  RVA 0x027FA564
    public virtual byte[] GetSerialNumber();
    // 0x060007D7  slot 65535  RVA 0x027FA59C
    public void .ctor();
    // 0x060007D8  slot 17  RVA 0x027FA5C4
    public virtual System.Security.Cryptography.AsymmetricAlgorithm get_PrivateKey();
    // 0x060007D9  slot 18  RVA 0x027FA928
    public virtual void set_PrivateKey(System.Security.Cryptography.AsymmetricAlgorithm value);
    // 0x060007DA  slot 19  RVA 0x027FAAE8
    public virtual System.Security.Cryptography.X509Certificates.PublicKey get_PublicKey();
    // 0x060007DB  slot 20  RVA 0x027FACAC
    public virtual System.Security.Cryptography.Oid get_SignatureAlgorithm();
    // 0x060007DC  slot 21  RVA 0x027FADC4
    public virtual int get_Version();
    // 0x060007DD  slot 65535  RVA 0x027FAE64
    private Mono.Security.X509.X509Certificate ImportPkcs12(byte[] rawData, string password);
    // 0x060007DE  slot 23  RVA 0x027FB570
    public virtual void Import(byte[] rawData, string password, System.Security.Cryptography.X509Certificates.X509KeyStorageFlags keyStorageFlags);
    // 0x060007DF  slot 24  RVA 0x027FB7E8
    public virtual void Reset();
    // 0x060007E0  slot 3  RVA 0x027FB82C
    public virtual string ToString();
    // 0x060007E1  slot 15  RVA 0x027FB89C
    public virtual string ToString(bool verbose);
    // 0x060007E2  slot 65535  RVA 0x027FBF90
    private static void AppendBuffer(System.Text.StringBuilder sb, byte[] buffer);
    // 0x060007E3  slot 22  RVA 0x027FC090
    internal abstract System.Security.Cryptography.X509Certificates.X509CertificateImplCollection get_IntermediateCertificates();
    // 0x060007E4  slot 65535  RVA 0x027FC098
    private static void .cctor();
    // 0x17000156
    public T IsValid { get; set; }
    // 0x17000157
    public ArrayType PrivateKey { get; set; }
    // 0x17000158
    public ReturnType PublicKey { get; set; }
    // 0x17000159
    public ReturnType SignatureAlgorithm { get; set; }
    // 0x1700015A
    public FieldType Version { get; set; }
    // 0x1700015B
    public ReturnType IntermediateCertificates { get; set; }
  }
}

  // token 0x0200016E
  public class X509CertificateEnumerator
  {
    // 0x0400056A
    System.Collections.IEnumerator enumerator;
    // 0x060007EB  slot 65535  RVA 0x0283525C
    public void .ctor(System.Security.Cryptography.X509Certificates.X509CertificateCollection mappings);
    // 0x060007EC  slot 65535  RVA 0x02835324
    public System.Security.Cryptography.X509Certificates.X509Certificate get_Current();
    // 0x060007ED  slot 5  RVA 0x02835420
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x060007EE  slot 4  RVA 0x028354D0
    private virtual sealed bool System.Collections.IEnumerator.MoveNext();
    // 0x060007EF  slot 6  RVA 0x0283557C
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060007F0  slot 65535  RVA 0x0283562C
    public bool MoveNext();
    // 0x1700015D
    public T Current { get; set; }
    // 0x1700015E
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace System.Security.Cryptography.X509Certificates
{
  // token 0x0200016D
  public class X509CertificateCollection : System.Collections.CollectionBase
  {
    // 0x060007E5  slot 65535  RVA 0x02193A54
    public void .ctor();
    // 0x060007E6  slot 65535  RVA 0x02193A5C
    public void .ctor(System.Security.Cryptography.X509Certificates.X509CertificateCollection value);
    // 0x060007E7  slot 65535  RVA 0x02193B7C
    public System.Security.Cryptography.X509Certificates.X509Certificate get_Item(int index);
    // 0x060007E8  slot 65535  RVA 0x02193A8C
    public void AddRange(System.Security.Cryptography.X509Certificates.X509CertificateCollection value);
    // 0x060007E9  slot 65535  RVA 0x02193C28
    public X509CertificateEnumerator GetEnumerator();
    // 0x060007EA  slot 2  RVA 0x02193C88
    public virtual int GetHashCode();
    // 0x1700015C
    public T Item { get; set; }
  }
}

namespace System.Security.Cryptography.X509Certificates
{
  // token 0x0200016F
  internal class X509CertificateImplCollection
  {
    // 0x0400056B
    System.Collections.Generic.List<System.Security.Cryptography.X509Certificates.X509CertificateImpl> list;
    // 0x060007F1  slot 65535  RVA 0x02193CB0
    public void .ctor();
    // 0x060007F2  slot 65535  RVA 0x02193D2C
    private void .ctor(System.Security.Cryptography.X509Certificates.X509CertificateImplCollection other);
    // 0x060007F3  slot 65535  RVA 0x02193ED8
    public int get_Count();
    // 0x060007F4  slot 65535  RVA 0x02193F24
    public System.Security.Cryptography.X509Certificates.X509CertificateImpl get_Item(int index);
    // 0x060007F5  slot 65535  RVA 0x02193F98
    public void Add(System.Security.Cryptography.X509Certificates.X509CertificateImpl impl, bool takeOwnership);
    // 0x060007F6  slot 65535  RVA 0x0219401C
    public System.Security.Cryptography.X509Certificates.X509CertificateImplCollection Clone();
    // 0x060007F7  slot 4  RVA 0x02194078
    public virtual sealed void Dispose();
    // 0x060007F8  slot 5  RVA 0x021940F0
    protected virtual void Dispose(bool disposing);
    // 0x060007F9  slot 1  RVA 0x02194324
    protected virtual void Finalize();
    // 0x1700015F
    public T Count { get; set; }
    // 0x17000160
    public T Item { get; set; }
  }
}

namespace System.Security.Cryptography.X509Certificates
{
  // token 0x02000170
  public class X509Chain
  {
    // 0x0400056C
    System.Security.Cryptography.X509Certificates.X509ChainImpl impl;
    // 0x060007FA  slot 65535  RVA 0x02194398
    internal System.Security.Cryptography.X509Certificates.X509ChainImpl get_Impl();
    // 0x060007FB  slot 65535  RVA 0x0219440C
    public void .ctor();
    // 0x060007FC  slot 65535  RVA 0x0219443C
    public void .ctor(bool useMachineContext);
    // 0x060007FD  slot 65535  RVA 0x021944CC
    internal void .ctor(System.Security.Cryptography.X509Certificates.X509ChainImpl impl);
    // 0x060007FE  slot 65535  RVA 0x02194500
    public System.Security.Cryptography.X509Certificates.X509ChainElementCollection get_ChainElements();
    // 0x060007FF  slot 65535  RVA 0x02194538
    public void set_ChainPolicy(System.Security.Cryptography.X509Certificates.X509ChainPolicy value);
    // 0x06000800  slot 4  RVA 0x02194578
    public virtual sealed void Dispose();
    // 0x06000801  slot 5  RVA 0x021945F0
    protected virtual void Dispose(bool disposing);
    // 0x06000802  slot 1  RVA 0x02194694
    protected virtual void Finalize();
    // 0x17000161
    public T Impl { get; set; }
    // 0x17000162
    public T ChainElements { get; set; }
    // 0x17000163
    public void ChainPolicy { get; set; }
  }
}

namespace System.Security.Cryptography.X509Certificates
{
  // token 0x02000171
  public class X509ChainElement
  {
    // 0x0400056D
    System.Security.Cryptography.X509Certificates.X509Certificate2 certificate;
    // 0x0400056E
    string info;
    // 0x06000803  slot 65535  RVA 0x02194708
    internal void .ctor(System.Security.Cryptography.X509Certificates.X509Certificate2 certificate);
    // 0x06000804  slot 65535  RVA 0x02194778
    public System.Security.Cryptography.X509Certificates.X509Certificate2 get_Certificate();
    // 0x17000164
    public T Certificate { get; set; }
  }
}

namespace System.Security.Cryptography.X509Certificates
{
  // token 0x02000172
  public sealed class X509ChainElementCollection
  {
    // 0x0400056F
    System.Collections.ArrayList _list;
    // 0x06000805  slot 65535  RVA 0x02194780
    internal void .ctor();
    // 0x06000806  slot 5  RVA 0x021947E8
    public virtual sealed int get_Count();
    // 0x06000807  slot 7  RVA 0x0219480C
    public virtual sealed bool get_IsSynchronized();
    // 0x06000808  slot 65535  RVA 0x02194830
    public System.Security.Cryptography.X509Certificates.X509ChainElement get_Item(int index);
    // 0x06000809  slot 6  RVA 0x021948D4
    public virtual sealed object get_SyncRoot();
    // 0x0600080A  slot 4  RVA 0x021948F8
    private virtual sealed void System.Collections.ICollection.CopyTo(System.Array array, int index);
    // 0x0600080B  slot 8  RVA 0x0219491C
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x0600080C  slot 65535  RVA 0x02194A44
    internal void Add(System.Security.Cryptography.X509Certificates.X509Certificate2 certificate);
    // 0x0600080D  slot 65535  RVA 0x02194AC8
    internal void Clear();
    // 0x17000165
    public T Count { get; set; }
    // 0x17000166
    public T IsSynchronized { get; set; }
    // 0x17000167
    public T Item { get; set; }
    // 0x17000168
    public T SyncRoot { get; set; }
  }
}

namespace System.Security.Cryptography.X509Certificates
{
  // token 0x02000173
  public sealed class X509ChainElementEnumerator
  {
    // 0x04000570
    System.Collections.IEnumerator enumerator;
    // 0x0600080E  slot 65535  RVA 0x0219497C
    internal void .ctor(System.Collections.IEnumerable enumerable);
    // 0x0600080F  slot 5  RVA 0x02194AEC
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x06000810  slot 4  RVA 0x02194B9C
    public virtual sealed bool MoveNext();
    // 0x06000811  slot 6  RVA 0x02194C48
    public virtual sealed void Reset();
    // 0x17000169
    public T System.Collections.IEnumerator.Current { get; set; }
  }
}

namespace System.Security.Cryptography.X509Certificates
{
  // token 0x02000174
  internal interface X509ChainImpl
  {
    // 0x06000812  slot 5  no body
    public virtual bool get_IsValid();
    // 0x06000813  slot 65535  RVA 0x02194CF8
    protected void ThrowIfContextInvalid();
    // 0x06000814  slot 6  no body
    public virtual System.Security.Cryptography.X509Certificates.X509ChainElementCollection get_ChainElements();
    // 0x06000815  slot 7  no body
    public virtual void set_ChainPolicy(System.Security.Cryptography.X509Certificates.X509ChainPolicy value);
    // 0x06000816  slot 8  no body
    public virtual void Reset();
    // 0x06000817  slot 4  RVA 0x0219461C
    public virtual sealed void Dispose();
    // 0x06000818  slot 9  RVA 0x02194DC4
    protected virtual void Dispose(bool disposing);
    // 0x06000819  slot 1  RVA 0x02194DC8
    protected virtual void Finalize();
    // 0x0600081A  slot 65535  RVA 0x02194E3C
    protected void .ctor();
    // 0x1700016A
    public T IsValid { get; set; }
    // 0x1700016B
    public T ChainElements { get; set; }
    // 0x1700016C
    public void ChainPolicy { get; set; }
  }
}

namespace System.Security.Cryptography.X509Certificates
{
  // token 0x02000175
  internal class X509ChainImplMono : System.Security.Cryptography.X509Certificates.X509ChainImpl
  {
    // 0x04000571
    System.Security.Cryptography.X509Certificates.StoreLocation location;
    // 0x04000572
    System.Security.Cryptography.X509Certificates.X509ChainElementCollection elements;
    // 0x04000573
    System.Security.Cryptography.X509Certificates.X509ChainPolicy policy;
    // 0x04000574
    System.Security.Cryptography.X509Certificates.X509ChainStatus[] status;
    // 0x04000575
    System.Security.Cryptography.X509Certificates.X509ChainStatus[] Empty;
    // 0x04000576
    System.Security.Cryptography.AsymmetricAlgorithm working_public_key;
    // 0x04000577
    System.Security.Cryptography.X509Certificates.X509ChainElement bce_restriction;
    // 0x04000578
    System.Security.Cryptography.X509Certificates.X509Certificate2Collection roots;
    // 0x04000579
    System.Security.Cryptography.X509Certificates.X509Certificate2Collection cas;
    // 0x0400057A
    System.Security.Cryptography.X509Certificates.X509Store root_store;
    // 0x0400057B
    System.Security.Cryptography.X509Certificates.X509Store ca_store;
    // 0x0400057C
    System.Security.Cryptography.X509Certificates.X509Store user_root_store;
    // 0x0400057D
    System.Security.Cryptography.X509Certificates.X509Store user_ca_store;
    // 0x0400057E
    System.Security.Cryptography.X509Certificates.X509Certificate2Collection collection;
    // 0x0600081B  slot 65535  RVA 0x02194E44
    public void .ctor(bool useMachineContext);
    // 0x0600081C  slot 5  RVA 0x02194F28
    public virtual bool get_IsValid();
    // 0x0600081D  slot 6  RVA 0x02194F30
    public virtual System.Security.Cryptography.X509Certificates.X509ChainElementCollection get_ChainElements();
    // 0x0600081E  slot 7  RVA 0x02194F38
    public virtual void set_ChainPolicy(System.Security.Cryptography.X509Certificates.X509ChainPolicy value);
    // 0x0600081F  slot 8  RVA 0x02194F40
    public virtual void Reset();
    // 0x06000820  slot 65535  RVA 0x02195064
    private static void .cctor();
    // 0x1700016D
    public T IsValid { get; set; }
    // 0x1700016E
    public T ChainElements { get; set; }
    // 0x1700016F
    public void ChainPolicy { get; set; }
  }
}

namespace System.Security.Cryptography.X509Certificates
{
  // token 0x02000176
  public sealed class X509ChainPolicy
  {
    // 0x0400057F
    System.Security.Cryptography.OidCollection apps;
    // 0x04000580
    System.Security.Cryptography.OidCollection cert;
    // 0x04000581
    System.Security.Cryptography.X509Certificates.X509CertificateCollection store;
    // 0x04000582
    System.Security.Cryptography.X509Certificates.X509Certificate2Collection store2;
    // 0x04000583
    System.Security.Cryptography.X509Certificates.X509RevocationFlag rflag;
    // 0x04000584
    System.Security.Cryptography.X509Certificates.X509RevocationMode mode;
    // 0x04000585
    System.TimeSpan timeout;
    // 0x04000586
    System.Security.Cryptography.X509Certificates.X509VerificationFlags vflags;
    // 0x04000587
    System.DateTime vtime;
    // 0x06000821  slot 65535  RVA 0x02194F00
    public void .ctor();
    // 0x06000822  slot 65535  RVA 0x0219564C
    internal void .ctor(System.Security.Cryptography.X509Certificates.X509CertificateCollection store);
    // 0x06000823  slot 65535  RVA 0x02195548
    public void Reset();
  }
}

namespace System.Security.Cryptography.X509Certificates
{
  // token 0x02000177
  public sealed struct X509ChainStatus
  {
    // 0x04000588
    System.Security.Cryptography.X509Certificates.X509ChainStatusFlags status;
    // 0x04000589
    string info;
    // 0x06000824  slot 65535  RVA 0x021954B0
    internal void .ctor(System.Security.Cryptography.X509Certificates.X509ChainStatusFlags flag);
    // 0x06000825  slot 65535  RVA 0x0219567C
    internal static string GetInformation(System.Security.Cryptography.X509Certificates.X509ChainStatusFlags flags);
  }
}

namespace System.Security.Cryptography.X509Certificates
{
  // token 0x02000178
  public sealed class X509EnhancedKeyUsageExtension : System.Security.Cryptography.X509Certificates.X509Extension
  {
    // 0x0400058A
    System.Security.Cryptography.OidCollection _enhKeyUsage;
    // 0x0400058B
    System.Security.Cryptography.AsnDecodeStatus _status;
    // 0x06000826  slot 65535  RVA 0x0219583C
    public void .ctor(System.Security.Cryptography.AsnEncodedData encodedEnhancedKeyUsages, bool critical);
    // 0x06000827  slot 4  RVA 0x02195B70
    public virtual void CopyFrom(System.Security.Cryptography.AsnEncodedData asnEncodedData);
    // 0x06000828  slot 65535  RVA 0x02195910
    internal System.Security.Cryptography.AsnDecodeStatus Decode(byte[] extension);
    // 0x06000829  slot 5  RVA 0x02195D40
    internal abstract string ToString(bool multiLine);
  }
}

namespace System.Security.Cryptography.X509Certificates
{
  // token 0x02000179
  public class X509Extension : System.Security.Cryptography.AsnEncodedData
  {
    // 0x0400058C
    bool _critical;
    // 0x0600082A  slot 65535  RVA 0x02195908
    protected void .ctor();
    // 0x0600082B  slot 65535  RVA 0x0219615C
    public bool get_Critical();
    // 0x0600082C  slot 65535  RVA 0x02196164
    public void set_Critical(bool value);
    // 0x0600082D  slot 4  RVA 0x02196170
    public virtual void CopyFrom(System.Security.Cryptography.AsnEncodedData asnEncodedData);
    // 0x0600082E  slot 65535  RVA 0x02196028
    internal string FormatUnkownData(byte[] data);
    // 0x17000170
    public T Critical { get; set; }
  }
}

namespace System.Security.Cryptography.X509Certificates
{
  // token 0x0200017A
  public sealed class X509ExtensionCollection
  {
    // 0x0400058D
    byte[] Empty;
    // 0x0600082F  slot 65535  RVA 0x021962A0
    private static void .cctor();
  }
}

  // token 0x0200017C
  private class MyNativeHelper
  {
    // 0x06000837  slot 65535  RVA 0x028356D8
    public void .ctor();
  }

namespace System.Security.Cryptography.X509Certificates
{
  // token 0x0200017B
  internal sealed interface X509Helper2
  {
    // 0x06000830  slot 65535  RVA 0x0219630C
    internal static void Initialize();
    // 0x06000831  slot 65535  RVA 0x02196368
    internal static void ThrowIfContextInvalid(System.Security.Cryptography.X509Certificates.X509CertificateImpl impl);
    // 0x06000832  slot 65535  RVA 0x02196370
    internal static System.Security.Cryptography.X509Certificates.X509Certificate2Impl Import(byte[] rawData, string password, System.Security.Cryptography.X509Certificates.X509KeyStorageFlags keyStorageFlags, bool disableProvider);
    // 0x06000833  slot 65535  RVA 0x02194470
    internal static System.Security.Cryptography.X509Certificates.X509ChainImpl CreateChainImpl(bool useMachineContext);
    // 0x06000834  slot 65535  RVA 0x02196404
    public static bool IsValid(System.Security.Cryptography.X509Certificates.X509ChainImpl impl);
    // 0x06000835  slot 65535  RVA 0x021943C0
    internal static void ThrowIfContextInvalid(System.Security.Cryptography.X509Certificates.X509ChainImpl impl);
    // 0x06000836  slot 65535  RVA 0x02194D40
    internal static System.Exception GetInvalidChainContextException();
  }
}

namespace System.Security.Cryptography.X509Certificates
{
  // token 0x0200017D
  public sealed class X509KeyUsageExtension : System.Security.Cryptography.X509Certificates.X509Extension
  {
    // 0x0400058E
    string oid;
    // 0x0400058F
    string friendlyName;
    // 0x04000590
    System.Security.Cryptography.X509Certificates.X509KeyUsageFlags all;
    // 0x04000591
    System.Security.Cryptography.X509Certificates.X509KeyUsageFlags _keyUsages;
    // 0x04000592
    System.Security.Cryptography.AsnDecodeStatus _status;
    // 0x06000838  slot 65535  RVA 0x02196418
    public void .ctor();
    // 0x06000839  slot 65535  RVA 0x021964B0
    public void .ctor(System.Security.Cryptography.AsnEncodedData encodedKeyUsage, bool critical);
    // 0x0600083A  slot 65535  RVA 0x0219674C
    public void .ctor(System.Security.Cryptography.X509Certificates.X509KeyUsageFlags keyUsages, bool critical);
    // 0x0600083B  slot 65535  RVA 0x021969A8
    public System.Security.Cryptography.X509Certificates.X509KeyUsageFlags get_KeyUsages();
    // 0x0600083C  slot 4  RVA 0x02196A14
    public virtual void CopyFrom(System.Security.Cryptography.AsnEncodedData asnEncodedData);
    // 0x0600083D  slot 65535  RVA 0x02196820
    internal System.Security.Cryptography.X509Certificates.X509KeyUsageFlags GetValidFlags(System.Security.Cryptography.X509Certificates.X509KeyUsageFlags flags);
    // 0x0600083E  slot 65535  RVA 0x0219657C
    internal System.Security.Cryptography.AsnDecodeStatus Decode(byte[] extension);
    // 0x0600083F  slot 65535  RVA 0x02196830
    internal byte[] Encode();
    // 0x06000840  slot 5  RVA 0x02196BE4
    internal abstract string ToString(bool multiLine);
    // 0x17000171
    public T KeyUsages { get; set; }
  }
}

namespace System.Security.Cryptography.X509Certificates
{
  // token 0x0200017E
  public sealed class X509Store
  {
    // 0x04000593
    System.Security.Cryptography.X509Certificates.X509Certificate2Collection list;
    // 0x04000594
    Mono.Security.X509.X509Store store;
    // 0x06000841  slot 65535  RVA 0x02195048
    public void Close();
  }
}

namespace System.Security.Cryptography.X509Certificates
{
  // token 0x0200017F
  public sealed class X509SubjectKeyIdentifierExtension : System.Security.Cryptography.X509Certificates.X509Extension
  {
    // 0x04000595
    string oid;
    // 0x04000596
    string friendlyName;
    // 0x04000597
    byte[] _subjectKeyIdentifier;
    // 0x04000598
    string _ski;
    // 0x04000599
    System.Security.Cryptography.AsnDecodeStatus _status;
    // 0x06000842  slot 65535  RVA 0x02197150
    public void .ctor();
    // 0x06000843  slot 65535  RVA 0x021971E8
    public void .ctor(System.Security.Cryptography.AsnEncodedData encodedSubjectKeyIdentifier, bool critical);
    // 0x06000844  slot 65535  RVA 0x02197430
    public void .ctor(byte[] subjectKeyIdentifier, bool critical);
    // 0x06000845  slot 65535  RVA 0x0219763C
    public void .ctor(string subjectKeyIdentifier, bool critical);
    // 0x06000846  slot 65535  RVA 0x0219789C
    public void .ctor(System.Security.Cryptography.X509Certificates.PublicKey key, bool critical);
    // 0x06000847  slot 65535  RVA 0x021978A8
    public void .ctor(System.Security.Cryptography.X509Certificates.PublicKey key, System.Security.Cryptography.X509Certificates.X509SubjectKeyIdentifierHashAlgorithm algorithm, bool critical);
    // 0x06000848  slot 65535  RVA 0x02197C44
    public string get_SubjectKeyIdentifier();
    // 0x06000849  slot 4  RVA 0x02197CD4
    public virtual void CopyFrom(System.Security.Cryptography.AsnEncodedData asnEncodedData);
    // 0x0600084A  slot 65535  RVA 0x02197EA4
    internal static byte FromHexChar(char c);
    // 0x0600084B  slot 65535  RVA 0x02197EEC
    internal static byte FromHexChars(char c1, char c2);
    // 0x0600084C  slot 65535  RVA 0x02197798
    internal static byte[] FromHex(string hex);
    // 0x0600084D  slot 65535  RVA 0x021972B4
    internal System.Security.Cryptography.AsnDecodeStatus Decode(byte[] extension);
    // 0x0600084E  slot 65535  RVA 0x021975C4
    internal byte[] Encode();
    // 0x0600084F  slot 5  RVA 0x02197F88
    internal abstract string ToString(bool multiLine);
    // 0x17000172
    public T SubjectKeyIdentifier { get; set; }
  }
}

namespace System.IO
{
  // token 0x02000180
  public sealed class InvalidDataException : System.SystemException
  {
    // 0x06000850  slot 65535  RVA 0x03024A44
    public void .ctor();
    // 0x06000851  slot 65535  RVA 0x03024AB0
    private void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
  }
}

namespace System.IO.Compression
{
  // token 0x02000181
  public sealed enum CompressionMode
  {
    // 0x0400059A
    int value__;
    // 0x0400059B
    System.IO.Compression.CompressionMode Decompress;
    // 0x0400059C
    System.IO.Compression.CompressionMode Compress;
  }
}

namespace System.IO.Compression
{
  // token 0x02000182
  public class GZipStream : System.IO.Stream
  {
    // 0x0400059D
    System.IO.Compression.DeflateStream _deflateStream;
    // 0x06000852  slot 65535  RVA 0x032BEE90
    public void .ctor(System.IO.Stream stream, System.IO.Compression.CompressionMode mode);
    // 0x06000853  slot 65535  RVA 0x032BEE98
    public void .ctor(System.IO.Stream stream, System.IO.Compression.CompressionMode mode, bool leaveOpen);
    // 0x06000854  slot 7  RVA 0x032BEF54
    public virtual bool get_CanRead();
    // 0x06000855  slot 9  RVA 0x032BEF6C
    public virtual bool get_CanWrite();
    // 0x06000856  slot 8  RVA 0x032BEF84
    public virtual bool get_CanSeek();
    // 0x06000857  slot 10  RVA 0x032BEF9C
    public virtual long get_Length();
    // 0x06000858  slot 11  RVA 0x032BEFF0
    public virtual long get_Position();
    // 0x06000859  slot 12  RVA 0x032BF044
    public virtual void set_Position(long value);
    // 0x0600085A  slot 20  RVA 0x032BF098
    public virtual void Flush();
    // 0x0600085B  slot 28  RVA 0x032BF0D4
    public virtual long Seek(long offset, System.IO.SeekOrigin origin);
    // 0x0600085C  slot 29  RVA 0x032BF128
    public virtual void SetLength(long value);
    // 0x0600085D  slot 31  RVA 0x032BF17C
    public virtual int ReadByte();
    // 0x0600085E  slot 22  RVA 0x032BF1A0
    public virtual System.IAsyncResult BeginRead(byte[] array, int offset, int count, System.AsyncCallback asyncCallback, object asyncState);
    // 0x0600085F  slot 23  RVA 0x032BF260
    public virtual int EndRead(System.IAsyncResult asyncResult);
    // 0x06000860  slot 30  RVA 0x032BF2AC
    public virtual int Read(byte[] array, int offset, int count);
    // 0x06000861  slot 25  RVA 0x032BF2D0
    public virtual System.IAsyncResult BeginWrite(byte[] array, int offset, int count, System.AsyncCallback asyncCallback, object asyncState);
    // 0x06000862  slot 26  RVA 0x032BF390
    public virtual void EndWrite(System.IAsyncResult asyncResult);
    // 0x06000863  slot 32  RVA 0x032BF39C
    public virtual void Write(byte[] array, int offset, int count);
    // 0x06000864  slot 17  RVA 0x032BF3C0
    public virtual void CopyTo(System.IO.Stream destination, int bufferSize);
    // 0x06000865  slot 19  RVA 0x032BF3E4
    protected virtual void Dispose(bool disposing);
    // 0x06000866  slot 24  RVA 0x032BF46C
    public virtual System.Threading.Tasks.Task<int> ReadAsync(byte[] array, int offset, int count, System.Threading.CancellationToken cancellationToken);
    // 0x06000867  slot 27  RVA 0x032BF490
    public virtual System.Threading.Tasks.Task WriteAsync(byte[] array, int offset, int count, System.Threading.CancellationToken cancellationToken);
    // 0x06000868  slot 21  RVA 0x032BF4B4
    public virtual System.Threading.Tasks.Task FlushAsync(System.Threading.CancellationToken cancellationToken);
    // 0x06000869  slot 16  RVA 0x032BF4D8
    public virtual System.Threading.Tasks.Task CopyToAsync(System.IO.Stream destination, int bufferSize, System.Threading.CancellationToken cancellationToken);
    // 0x0600086A  slot 65535  RVA 0x032BF0BC
    private void CheckDeflateStream();
    // 0x0600086B  slot 65535  RVA 0x032BF4FC
    private static void ThrowStreamClosedException();
    // 0x17000173
    public T CanRead { get; set; }
    // 0x17000174
    public T CanWrite { get; set; }
    // 0x17000175
    public T CanSeek { get; set; }
    // 0x17000176
    public T Length { get; set; }
    // 0x17000177
    public T Position { get; set; }
  }
}

  // token 0x02000184
  private sealed class ReadMethod : System.MulticastDelegate
  {
    // 0x06000882  slot 65535  RVA 0x0219A59C
    public void .ctor(object object, System.IntPtr method);
    // 0x06000883  slot 13  RVA 0x0219A5FC
    public virtual int Invoke(byte[] array, int offset, int count);
    // 0x06000884  slot 14  RVA 0x0219A9BC
    public virtual System.IAsyncResult BeginInvoke(byte[] array, int offset, int count, System.AsyncCallback callback, object object);
    // 0x06000885  slot 15  RVA 0x0219AA6C
    public virtual int EndInvoke(System.IAsyncResult result);
  }

  // token 0x02000185
  private sealed class WriteMethod : System.MulticastDelegate
  {
    // 0x06000886  slot 65535  RVA 0x0219AA98
    public void .ctor(object object, System.IntPtr method);
    // 0x06000887  slot 13  RVA 0x0219AAF8
    public virtual void Invoke(byte[] array, int offset, int count);
    // 0x06000888  slot 14  RVA 0x0219AEB0
    public virtual System.IAsyncResult BeginInvoke(byte[] array, int offset, int count, System.AsyncCallback callback, object object);
    // 0x06000889  slot 15  RVA 0x0219AF60
    public virtual void EndInvoke(System.IAsyncResult result);
  }

namespace System.IO.Compression
{
  // token 0x02000183
  public class DeflateStream : System.IO.Stream
  {
    // 0x0400059E
    System.IO.Stream base_stream;
    // 0x0400059F
    System.IO.Compression.CompressionMode mode;
    // 0x040005A0
    bool leaveOpen;
    // 0x040005A1
    bool disposed;
    // 0x040005A2
    System.IO.Compression.DeflateStreamNative native;
    // 0x0600086C  slot 65535  RVA 0x032A6D60
    public void .ctor(System.IO.Stream stream, System.IO.Compression.CompressionMode mode);
    // 0x0600086D  slot 65535  RVA 0x032A6ED8
    public void .ctor(System.IO.Stream stream, System.IO.Compression.CompressionMode mode, bool leaveOpen);
    // 0x0600086E  slot 65535  RVA 0x032A6EE4
    internal void .ctor(System.IO.Stream stream, System.IO.Compression.CompressionMode mode, bool leaveOpen, int windowsBits);
    // 0x0600086F  slot 65535  RVA 0x032A6D6C
    internal void .ctor(System.IO.Stream compressedStream, System.IO.Compression.CompressionMode mode, bool leaveOpen, bool gzip);
    // 0x06000870  slot 19  RVA 0x032A7038
    protected virtual void Dispose(bool disposing);
    // 0x06000871  slot 65535  RVA 0x032A7188
    private int ReadInternal(byte[] array, int offset, int count);
    // 0x06000872  slot 30  RVA 0x032A7240
    public virtual int Read(byte[] array, int offset, int count);
    // 0x06000873  slot 65535  RVA 0x032A7414
    private void WriteInternal(byte[] array, int offset, int count);
    // 0x06000874  slot 32  RVA 0x032A74BC
    public virtual void Write(byte[] array, int offset, int count);
    // 0x06000875  slot 20  RVA 0x032A769C
    public virtual void Flush();
    // 0x06000876  slot 22  RVA 0x032A77A0
    public virtual System.IAsyncResult BeginRead(byte[] array, int offset, int count, System.AsyncCallback asyncCallback, object asyncState);
    // 0x06000877  slot 25  RVA 0x032A7A18
    public virtual System.IAsyncResult BeginWrite(byte[] array, int offset, int count, System.AsyncCallback asyncCallback, object asyncState);
    // 0x06000878  slot 23  RVA 0x032A7C90
    public virtual int EndRead(System.IAsyncResult asyncResult);
    // 0x06000879  slot 26  RVA 0x032A7DD4
    public virtual void EndWrite(System.IAsyncResult asyncResult);
    // 0x0600087A  slot 28  RVA 0x032A7F18
    public virtual long Seek(long offset, System.IO.SeekOrigin origin);
    // 0x0600087B  slot 29  RVA 0x032A7F58
    public virtual void SetLength(long value);
    // 0x0600087C  slot 7  RVA 0x032A7F98
    public virtual bool get_CanRead();
    // 0x0600087D  slot 8  RVA 0x032A7FD0
    public virtual bool get_CanSeek();
    // 0x0600087E  slot 9  RVA 0x032A7FD8
    public virtual bool get_CanWrite();
    // 0x0600087F  slot 10  RVA 0x032A8014
    public virtual long get_Length();
    // 0x06000880  slot 11  RVA 0x032A8054
    public virtual long get_Position();
    // 0x06000881  slot 12  RVA 0x032A8094
    public virtual void set_Position(long value);
    // 0x17000178
    public ReturnType CanRead { get; set; }
    // 0x17000179
    public FieldType CanSeek { get; set; }
    // 0x1700017A
    public FieldType CanWrite { get; set; }
    // 0x1700017B
    public FieldType Length { get; set; }
    // 0x1700017C
    public FieldType Position { get; set; }
  }
}

  // token 0x02000187
  private sealed class UnmanagedReadOrWrite : System.MulticastDelegate
  {
    // 0x0600089B  slot 65535  RVA 0x0219B020
    public void .ctor(object object, System.IntPtr method);
    // 0x0600089C  slot 13  RVA 0x0219B080
    public virtual int Invoke(System.IntPtr buffer, int length, System.IntPtr data);
    // 0x0600089D  slot 14  RVA 0x0219B2E4
    public virtual System.IAsyncResult BeginInvoke(System.IntPtr buffer, int length, System.IntPtr data, System.AsyncCallback callback, object object);
    // 0x0600089E  slot 15  RVA 0x0219B3B0
    public virtual int EndInvoke(System.IAsyncResult result);
  }

  // token 0x02000188
  private sealed class SafeDeflateStreamHandle : System.Runtime.InteropServices.SafeHandle
  {
    // 0x0600089F  slot 5  RVA 0x0219AF6C
    public virtual bool get_IsInvalid();
    // 0x060008A0  slot 65535  RVA 0x0219AFB4
    private void .ctor();
    // 0x060008A1  slot 7  RVA 0x0219B000
    protected virtual bool ReleaseHandle();
    // 0x1700017D
    public T IsInvalid { get; set; }
  }

namespace System.IO.Compression
{
  // token 0x02000186
  internal class DeflateStreamNative
  {
    // 0x040005A3
    UnmanagedReadOrWrite feeder;
    // 0x040005A4
    System.IO.Stream base_stream;
    // 0x040005A5
    SafeDeflateStreamHandle z_stream;
    // 0x040005A6
    System.Runtime.InteropServices.GCHandle data;
    // 0x040005A7
    bool disposed;
    // 0x040005A8
    byte[] io_buffer;
    // 0x0600088A  slot 65535  RVA 0x032A8264
    private void .ctor();
    // 0x0600088B  slot 65535  RVA 0x032A6EF0
    public static System.IO.Compression.DeflateStreamNative Create(System.IO.Stream compressedStream, System.IO.Compression.CompressionMode mode, bool gzip);
    // 0x0600088C  slot 1  RVA 0x032A830C
    protected virtual void Finalize();
    // 0x0600088D  slot 65535  RVA 0x032A70BC
    public void Dispose(bool disposing);
    // 0x0600088E  slot 65535  RVA 0x032A7750
    public void Flush();
    // 0x0600088F  slot 65535  RVA 0x032A71CC
    public int ReadZStream(System.IntPtr buffer, int length);
    // 0x06000890  slot 65535  RVA 0x032A7454
    public void WriteZStream(System.IntPtr buffer, int length);
    // 0x06000891  slot 65535  RVA 0x032A80D4
    private static int UnmanagedRead(System.IntPtr buffer, int length, System.IntPtr data);
    // 0x06000892  slot 65535  RVA 0x032A85E0
    private int UnmanagedRead(System.IntPtr buffer, int length);
    // 0x06000893  slot 65535  RVA 0x032A819C
    private static int UnmanagedWrite(System.IntPtr buffer, int length, System.IntPtr data);
    // 0x06000894  slot 65535  RVA 0x032A8714
    private int UnmanagedWrite(System.IntPtr buffer, int length);
    // 0x06000895  slot 65535  RVA 0x032A83E8
    private static void CheckResult(int result, string where);
    // 0x06000896  slot 65535  RVA 0x032A826C
    private static SafeDeflateStreamHandle CreateZStream(System.IO.Compression.CompressionMode compress, bool gzip, UnmanagedReadOrWrite feeder, System.IntPtr data);
    // 0x06000897  slot 65535  RVA 0x032A8880
    private static int CloseZStream(System.IntPtr stream);
    // 0x06000898  slot 65535  RVA 0x032A8378
    private static int Flush(SafeDeflateStreamHandle stream);
    // 0x06000899  slot 65535  RVA 0x032A84E0
    private static int ReadZStream(SafeDeflateStreamHandle stream, System.IntPtr buffer, int length);
    // 0x0600089A  slot 65535  RVA 0x032A8560
    private static int WriteZStream(SafeDeflateStreamHandle stream, System.IntPtr buffer, int length);
  }
}

namespace System.Buffers
{
  // token 0x02000189
  internal interface ArrayPool`1
  {
    // 0x040005A9
    System.Buffers.ArrayPool<T> s_sharedInstance;
    // 0x060008A2  slot 65535  no body
    public static System.Buffers.ArrayPool<T> get_Shared();
    // 0x060008A3  slot 65535  no body
    private static System.Buffers.ArrayPool<T> EnsureSharedCreated();
    // 0x060008A4  slot 65535  no body
    public static System.Buffers.ArrayPool<T> Create();
    // 0x060008A5  slot 4  no body
    public virtual T[] Rent(int minimumLength);
    // 0x060008A6  slot 5  no body
    public virtual void Return(T[] array, bool clearArray);
    // 0x060008A7  slot 65535  no body
    protected void .ctor();
    // 0x1700017E
    public T Shared { get; set; }
  }
}

  // token 0x0200018B
  internal sealed enum BufferAllocatedReason
  {
    // 0x040005AB
    int value__;
    // 0x040005AC
    BufferAllocatedReason Pooled;
    // 0x040005AD
    BufferAllocatedReason OverMaximumSize;
    // 0x040005AE
    BufferAllocatedReason PoolExhausted;
  }

namespace System.Buffers
{
  // token 0x0200018A
  internal sealed class ArrayPoolEventSource : System.Diagnostics.Tracing.EventSource
  {
    // 0x040005AA
    System.Buffers.ArrayPoolEventSource Log;
    // 0x060008A8  slot 65535  RVA 0x038FB064
    internal void BufferRented(int bufferId, int bufferSize, int poolId, int bucketId);
    // 0x060008A9  slot 65535  RVA 0x038FB068
    internal void BufferAllocated(int bufferId, int bufferSize, int poolId, int bucketId, BufferAllocatedReason reason);
    // 0x060008AA  slot 65535  RVA 0x038FB06C
    internal void BufferReturned(int bufferId, int bufferSize, int poolId);
    // 0x060008AB  slot 65535  RVA 0x038FB070
    public void .ctor();
    // 0x060008AC  slot 65535  RVA 0x038FB0D4
    private static void .cctor();
  }
}

  // token 0x0200018D
  private sealed class Bucket
  {
    // 0x040005B1
    int _bufferLength;
    // 0x040005B2
    T[][] _buffers;
    // 0x040005B3
    int _poolId;
    // 0x040005B4
    System.Threading.SpinLock _lock;
    // 0x040005B5
    int _index;
    // 0x060008B2  slot 65535  no body
    internal void .ctor(int bufferLength, int numberOfBuffers, int poolId);
    // 0x060008B3  slot 65535  no body
    internal int get_Id();
    // 0x060008B4  slot 65535  no body
    internal T[] Rent();
    // 0x060008B5  slot 65535  no body
    internal void Return(T[] array);
    // 0x17000180
    public T Id { get; set; }
  }

namespace System.Buffers
{
  // token 0x0200018C
  internal sealed class DefaultArrayPool`1 : System.Buffers.ArrayPool<T>
  {
    // 0x040005AF
    T[] s_emptyArray;
    // 0x040005B0
    Bucket<T>[] _buckets;
    // 0x060008AD  slot 65535  no body
    internal void .ctor();
    // 0x060008AE  slot 65535  no body
    internal void .ctor(int maxArrayLength, int maxArraysPerBucket);
    // 0x060008AF  slot 65535  no body
    private int get_Id();
    // 0x060008B0  slot 4  no body
    public virtual T[] Rent(int minimumLength);
    // 0x060008B1  slot 5  no body
    public virtual void Return(T[] array, bool clearArray);
    // 0x1700017F
    public T Id { get; set; }
  }
}

namespace System.Buffers
{
  // token 0x0200018E
  internal sealed interface Utilities
  {
    // 0x060008B6  slot 65535  RVA 0x027E7158
    internal static int SelectBucketIndex(int bufferSize);
    // 0x060008B7  slot 65535  RVA 0x027E71D4
    internal static int GetMaxSizeForBucket(int binIndex);
  }
}

namespace System.Collections.Specialized
{
  // token 0x0200018F
  public sealed struct BitVector32
  {
    // 0x040005B6
    uint data;
    // 0x060008B8  slot 65535  RVA 0x03900554
    public bool get_Item(int bit);
    // 0x060008B9  slot 65535  RVA 0x0390056C
    public void set_Item(int bit, bool value);
    // 0x060008BA  slot 65535  RVA 0x03900588
    public static int CreateMask();
    // 0x060008BB  slot 65535  RVA 0x03900590
    public static int CreateMask(int previous);
    // 0x060008BC  slot 0  RVA 0x0390060C
    public virtual bool Equals(object o);
    // 0x060008BD  slot 2  RVA 0x03900690
    public virtual int GetHashCode();
    // 0x060008BE  slot 65535  RVA 0x03900700
    public static string ToString(System.Collections.Specialized.BitVector32 value);
    // 0x060008BF  slot 3  RVA 0x0390081C
    public virtual string ToString();
    // 0x17000181
    public T Item { get; set; }
  }
}

namespace System.Collections.Specialized
{
  // token 0x02000190
  internal class CaseSensitiveStringDictionary : System.Collections.Specialized.StringDictionary
  {
    // 0x060008C0  slot 65535  RVA 0x03907184
    public void .ctor();
    // 0x060008C1  slot 5  RVA 0x0390718C
    public virtual void Add(string key, string value);
  }
}

namespace System.Collections.Specialized
{
  // token 0x02000191
  public class HybridDictionary
  {
    // 0x040005B7
    System.Collections.Specialized.ListDictionary list;
    // 0x040005B8
    System.Collections.Hashtable hashtable;
    // 0x040005B9
    bool caseInsensitive;
    // 0x060008C2  slot 65535  RVA 0x03C62B00
    public void .ctor();
    // 0x060008C3  slot 65535  RVA 0x03C62B08
    public void .ctor(bool caseInsensitive);
    // 0x060008C4  slot 4  RVA 0x03C62B38
    public virtual sealed object get_Item(object key);
    // 0x060008C5  slot 5  RVA 0x03C62BE0
    public virtual sealed void set_Item(object key, object value);
    // 0x060008C6  slot 65535  RVA 0x03C62FF0
    private System.Collections.Specialized.ListDictionary get_List();
    // 0x060008C7  slot 65535  RVA 0x03C62D48
    private void ChangeOver();
    // 0x060008C8  slot 13  RVA 0x03C630E4
    public virtual sealed int get_Count();
    // 0x060008C9  slot 15  RVA 0x03C63118
    public virtual sealed bool get_IsSynchronized();
    // 0x060008CA  slot 14  RVA 0x03C63120
    public virtual sealed object get_SyncRoot();
    // 0x060008CB  slot 6  RVA 0x03C63124
    public virtual sealed System.Collections.ICollection get_Values();
    // 0x060008CC  slot 8  RVA 0x03C63168
    public virtual sealed void Add(object key, object value);
    // 0x060008CD  slot 9  RVA 0x03C632D4
    public virtual sealed void Clear();
    // 0x060008CE  slot 7  RVA 0x03C63328
    public virtual sealed bool Contains(object key);
    // 0x060008CF  slot 12  RVA 0x03C633D0
    public virtual sealed void CopyTo(System.Array array, int index);
    // 0x060008D0  slot 10  RVA 0x03C63438
    public virtual sealed System.Collections.IDictionaryEnumerator GetEnumerator();
    // 0x060008D1  slot 16  RVA 0x03C6355C
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x060008D2  slot 11  RVA 0x03C63680
    public virtual sealed void Remove(object key);
    // 0x17000182
    public T Item { get; set; }
    // 0x17000183
    public T List { get; set; }
    // 0x17000184
    public T Count { get; set; }
    // 0x17000185
    public T IsSynchronized { get; set; }
    // 0x17000186
    public T SyncRoot { get; set; }
    // 0x17000187
    public T Values { get; set; }
  }
}

  // token 0x02000193
  private class NodeEnumerator
  {
    // 0x040005BF
    System.Collections.Specialized.ListDictionary list;
    // 0x040005C0
    DictionaryNode current;
    // 0x040005C1
    int version;
    // 0x040005C2
    bool start;
    // 0x060008E2  slot 65535  RVA 0x0219E694
    public void .ctor(System.Collections.Specialized.ListDictionary list);
    // 0x060008E3  slot 8  RVA 0x0219E6DC
    public virtual sealed object get_Current();
    // 0x060008E4  slot 6  RVA 0x0219E744
    public virtual sealed System.Collections.DictionaryEntry get_Entry();
    // 0x060008E5  slot 4  RVA 0x0219E7D4
    public virtual sealed object get_Key();
    // 0x060008E6  slot 5  RVA 0x0219E840
    public virtual sealed object get_Value();
    // 0x060008E7  slot 7  RVA 0x0219E8AC
    public virtual sealed bool MoveNext();
    // 0x060008E8  slot 9  RVA 0x0219E95C
    public virtual sealed void Reset();
    // 0x1700018D
    public T Current { get; set; }
    // 0x1700018E
    public T Entry { get; set; }
    // 0x1700018F
    public T Key { get; set; }
    // 0x17000190
    public T Value { get; set; }
  }

  // token 0x02000195
  private class NodeKeyValueEnumerator
  {
    // 0x040005C5
    System.Collections.Specialized.ListDictionary list;
    // 0x040005C6
    DictionaryNode current;
    // 0x040005C7
    int version;
    // 0x040005C8
    bool isKeys;
    // 0x040005C9
    bool start;
    // 0x060008EF  slot 65535  RVA 0x028356E0
    public void .ctor(System.Collections.Specialized.ListDictionary list, bool isKeys);
    // 0x060008F0  slot 5  RVA 0x0283573C
    public virtual sealed object get_Current();
    // 0x060008F1  slot 4  RVA 0x028357BC
    public virtual sealed bool MoveNext();
    // 0x060008F2  slot 6  RVA 0x0283586C
    public virtual sealed void Reset();
    // 0x17000194
    public T Current { get; set; }
  }

  // token 0x02000194
  private class NodeKeyValueCollection
  {
    // 0x040005C3
    System.Collections.Specialized.ListDictionary list;
    // 0x040005C4
    bool isKeys;
    // 0x060008E9  slot 65535  RVA 0x0219E9EC
    public void .ctor(System.Collections.Specialized.ListDictionary list, bool isKeys);
    // 0x060008EA  slot 4  RVA 0x0219EA2C
    private virtual sealed void System.Collections.ICollection.CopyTo(System.Array array, int index);
    // 0x060008EB  slot 5  RVA 0x0219EB5C
    private virtual sealed int System.Collections.ICollection.get_Count();
    // 0x060008EC  slot 7  RVA 0x0219EB94
    private virtual sealed bool System.Collections.ICollection.get_IsSynchronized();
    // 0x060008ED  slot 6  RVA 0x0219EB9C
    private virtual sealed object System.Collections.ICollection.get_SyncRoot();
    // 0x060008EE  slot 8  RVA 0x0219EBB8
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x17000191
    public T System.Collections.ICollection.Count { get; set; }
    // 0x17000192
    public T System.Collections.ICollection.IsSynchronized { get; set; }
    // 0x17000193
    public T System.Collections.ICollection.SyncRoot { get; set; }
  }

  // token 0x02000196
  private class DictionaryNode
  {
    // 0x040005CA
    object key;
    // 0x040005CB
    object value;
    // 0x040005CC
    DictionaryNode next;
    // 0x060008F3  slot 65535  RVA 0x0219E68C
    public void .ctor();
  }

namespace System.Collections.Specialized
{
  // token 0x02000192
  public class ListDictionary
  {
    // 0x040005BA
    DictionaryNode head;
    // 0x040005BB
    int version;
    // 0x040005BC
    int count;
    // 0x040005BD
    System.Collections.IComparer comparer;
    // 0x040005BE
    object _syncRoot;
    // 0x060008D3  slot 65535  RVA 0x030275D8
    public void .ctor();
    // 0x060008D4  slot 65535  RVA 0x030275E0
    public void .ctor(System.Collections.IComparer comparer);
    // 0x060008D5  slot 4  RVA 0x0302760C
    public virtual sealed object get_Item(object key);
    // 0x060008D6  slot 5  RVA 0x03027798
    public virtual sealed void set_Item(object key, object value);
    // 0x060008D7  slot 13  RVA 0x03027980
    public virtual sealed int get_Count();
    // 0x060008D8  slot 15  RVA 0x03027988
    public virtual sealed bool get_IsSynchronized();
    // 0x060008D9  slot 14  RVA 0x03027990
    public virtual sealed object get_SyncRoot();
    // 0x060008DA  slot 6  RVA 0x03027A08
    public virtual sealed System.Collections.ICollection get_Values();
    // 0x060008DB  slot 8  RVA 0x03027A6C
    public virtual sealed void Add(object key, object value);
    // 0x060008DC  slot 9  RVA 0x03027C88
    public virtual sealed void Clear();
    // 0x060008DD  slot 7  RVA 0x03027C9C
    public virtual sealed bool Contains(object key);
    // 0x060008DE  slot 12  RVA 0x03027E14
    public virtual sealed void CopyTo(System.Array array, int index);
    // 0x060008DF  slot 10  RVA 0x03027FCC
    public virtual sealed System.Collections.IDictionaryEnumerator GetEnumerator();
    // 0x060008E0  slot 16  RVA 0x0302802C
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x060008E1  slot 11  RVA 0x0302808C
    public virtual sealed void Remove(object key);
    // 0x17000188
    public T Item { get; set; }
    // 0x17000189
    public T Count { get; set; }
    // 0x1700018A
    public T IsSynchronized { get; set; }
    // 0x1700018B
    public T SyncRoot { get; set; }
    // 0x1700018C
    public T Values { get; set; }
  }
}

  // token 0x02000198
  internal class NameObjectEntry
  {
    // 0x040005D6
    string Key;
    // 0x040005D7
    object Value;
    // 0x0600090E  slot 65535  RVA 0x021A43C4
    internal void .ctor(string name, object value);
  }

  // token 0x02000199
  internal class NameObjectKeysEnumerator
  {
    // 0x040005D8
    int _pos;
    // 0x040005D9
    System.Collections.Specialized.NameObjectCollectionBase _coll;
    // 0x040005DA
    int _version;
    // 0x0600090F  slot 65535  RVA 0x021A43FC
    internal void .ctor(System.Collections.Specialized.NameObjectCollectionBase coll);
    // 0x06000910  slot 4  RVA 0x021A4440
    public virtual sealed bool MoveNext();
    // 0x06000911  slot 6  RVA 0x021A451C
    public virtual sealed void Reset();
    // 0x06000912  slot 5  RVA 0x021A45A8
    public virtual sealed object get_Current();
    // 0x1700019A
    public T Current { get; set; }
  }

namespace System.Collections.Specialized
{
  // token 0x02000197
  public interface NameObjectCollectionBase
  {
    // 0x040005CD
    bool _readOnly;
    // 0x040005CE
    System.Collections.ArrayList _entriesArray;
    // 0x040005CF
    System.Collections.IEqualityComparer _keyComparer;
    // 0x040005D0
    System.Collections.Hashtable _entriesTable;
    // 0x040005D1
    NameObjectEntry _nullKeyEntry;
    // 0x040005D2
    System.Runtime.Serialization.SerializationInfo _serializationInfo;
    // 0x040005D3
    int _version;
    // 0x040005D4
    object _syncRoot;
    // 0x040005D5
    System.StringComparer defaultComparer;
    // 0x060008F4  slot 65535  RVA 0x030354F4
    protected void .ctor();
    // 0x060008F5  slot 65535  RVA 0x03035560
    protected void .ctor(System.Collections.IEqualityComparer equalityComparer);
    // 0x060008F6  slot 65535  RVA 0x030356A4
    protected void .ctor(int capacity, System.Collections.IEqualityComparer equalityComparer);
    // 0x060008F7  slot 65535  RVA 0x03035790
    protected void .ctor(int capacity);
    // 0x060008F8  slot 65535  RVA 0x03035854
    internal void .ctor(System.DBNull dummy);
    // 0x060008F9  slot 65535  RVA 0x0303585C
    protected void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x060008FA  slot 11  RVA 0x03035888
    public virtual void GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x060008FB  slot 12  RVA 0x03035EA4
    public virtual void OnDeserialization(object sender);
    // 0x060008FC  slot 65535  RVA 0x030355F4
    private void Reset();
    // 0x060008FD  slot 65535  RVA 0x030356D4
    private void Reset(int capacity);
    // 0x060008FE  slot 65535  RVA 0x0303673C
    private NameObjectEntry FindEntry(string key);
    // 0x060008FF  slot 65535  RVA 0x03036800
    internal System.Collections.IEqualityComparer get_Comparer();
    // 0x06000900  slot 65535  RVA 0x03036808
    protected bool get_IsReadOnly();
    // 0x06000901  slot 65535  RVA 0x030365DC
    protected void BaseAdd(string name, object value);
    // 0x06000902  slot 65535  RVA 0x03036810
    protected void BaseRemove(string name);
    // 0x06000903  slot 65535  RVA 0x03036AC8
    protected object BaseGet(string name);
    // 0x06000904  slot 65535  RVA 0x03036AE4
    protected void BaseSet(string name, object value);
    // 0x06000905  slot 65535  RVA 0x03036B9C
    protected object BaseGet(int index);
    // 0x06000906  slot 65535  RVA 0x03036A20
    protected string BaseGetKey(int index);
    // 0x06000907  slot 13  RVA 0x03036C44
    public virtual System.Collections.IEnumerator GetEnumerator();
    // 0x06000908  slot 14  RVA 0x03036CA4
    public virtual int get_Count();
    // 0x06000909  slot 4  RVA 0x03036CC8
    private virtual sealed void System.Collections.ICollection.CopyTo(System.Array array, int index);
    // 0x0600090A  slot 6  RVA 0x03037010
    private virtual sealed object System.Collections.ICollection.get_SyncRoot();
    // 0x0600090B  slot 7  RVA 0x03037088
    private virtual sealed bool System.Collections.ICollection.get_IsSynchronized();
    // 0x0600090C  slot 65535  RVA 0x03037090
    protected string[] BaseGetAllKeys();
    // 0x0600090D  slot 65535  RVA 0x03037190
    private static void .cctor();
    // 0x17000195
    public T Comparer { get; set; }
    // 0x17000196
    public TProcessor IsReadOnly { get; set; }
    // 0x17000197
    public FieldType Count { get; set; }
    // 0x17000198
    public ReturnType System.Collections.ICollection.SyncRoot { get; set; }
    // 0x17000199
    public ReturnType System.Collections.ICollection.IsSynchronized { get; set; }
  }
}

namespace System.Collections.Specialized
{
  // token 0x0200019A
  internal class CompatibleComparer
  {
    // 0x040005DB
    System.Collections.IComparer _comparer;
    // 0x040005DC
    System.Collections.IComparer defaultComparer;
    // 0x040005DD
    System.Collections.IHashCodeProvider _hcp;
    // 0x040005DE
    System.Collections.IHashCodeProvider defaultHashProvider;
    // 0x06000913  slot 65535  RVA 0x0390A560
    internal void .ctor(System.Collections.IComparer comparer, System.Collections.IHashCodeProvider hashCodeProvider);
    // 0x06000914  slot 4  RVA 0x0390A598
    public virtual sealed bool Equals(object a, object b);
    // 0x06000915  slot 5  RVA 0x0390A7AC
    public virtual sealed int GetHashCode(object obj);
    // 0x06000916  slot 65535  RVA 0x0390A8CC
    public System.Collections.IComparer get_Comparer();
    // 0x06000917  slot 65535  RVA 0x0390A8D4
    public System.Collections.IHashCodeProvider get_HashCodeProvider();
    // 0x06000918  slot 65535  RVA 0x0390A8DC
    public static System.Collections.IComparer get_DefaultComparer();
    // 0x06000919  slot 65535  RVA 0x0390A9C4
    public static System.Collections.IHashCodeProvider get_DefaultHashCodeProvider();
    // 0x1700019B
    public T Comparer { get; set; }
    // 0x1700019C
    public T HashCodeProvider { get; set; }
    // 0x1700019D
    public T DefaultComparer { get; set; }
    // 0x1700019E
    public T DefaultHashCodeProvider { get; set; }
  }
}

namespace System.Collections.Specialized
{
  // token 0x0200019B
  public class NameValueCollection : System.Collections.Specialized.NameObjectCollectionBase
  {
    // 0x040005DF
    string[] _all;
    // 0x040005E0
    string[] _allKeys;
    // 0x0600091A  slot 65535  RVA 0x0303724C
    public void .ctor();
    // 0x0600091B  slot 65535  RVA 0x030372AC
    public void .ctor(System.Collections.Specialized.NameValueCollection col);
    // 0x0600091C  slot 65535  RVA 0x030374CC
    public void .ctor(int capacity);
    // 0x0600091D  slot 65535  RVA 0x0303753C
    public void .ctor(int capacity, System.Collections.IEqualityComparer equalityComparer);
    // 0x0600091E  slot 65535  RVA 0x030375BC
    internal void .ctor(System.DBNull dummy);
    // 0x0600091F  slot 65535  RVA 0x03037620
    protected void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x06000920  slot 65535  RVA 0x03037698
    protected void InvalidateCachedArrays();
    // 0x06000921  slot 65535  RVA 0x030376A0
    private static string GetAsOneString(System.Collections.ArrayList list);
    // 0x06000922  slot 65535  RVA 0x03037860
    private static string[] GetAsStringArray(System.Collections.ArrayList list);
    // 0x06000923  slot 65535  RVA 0x03037360
    public void Add(System.Collections.Specialized.NameValueCollection c);
    // 0x06000924  slot 15  RVA 0x0303790C
    public virtual void Add(string name, string value);
    // 0x06000925  slot 16  RVA 0x03037A88
    public virtual string Get(string name);
    // 0x06000926  slot 17  RVA 0x03037B20
    public virtual string[] GetValues(string name);
    // 0x06000927  slot 18  RVA 0x03037BB8
    public virtual void Set(string name, string value);
    // 0x06000928  slot 19  RVA 0x03037CAC
    public virtual void Remove(string name);
    // 0x06000929  slot 65535  RVA 0x03028C6C
    public string get_Item(string name);
    // 0x0600092A  slot 65535  RVA 0x03028C7C
    public void set_Item(string name, string value);
    // 0x0600092B  slot 20  RVA 0x03037CB4
    public virtual string Get(int index);
    // 0x0600092C  slot 21  RVA 0x03037D44
    public virtual string[] GetValues(int index);
    // 0x0600092D  slot 22  RVA 0x03037DD4
    public virtual string GetKey(int index);
    // 0x0600092E  slot 23  RVA 0x03037DD8
    public virtual string[] get_AllKeys();
    // 0x1700019F
    public ReturnType Item { get; set; }
    // 0x170001A0
    public FieldType AllKeys { get; set; }
  }
}

namespace System.Collections.Specialized
{
  // token 0x0200019C
  public sealed enum NotifyCollectionChangedAction
  {
    // 0x040005E1
    int value__;
    // 0x040005E2
    System.Collections.Specialized.NotifyCollectionChangedAction Add;
    // 0x040005E3
    System.Collections.Specialized.NotifyCollectionChangedAction Remove;
    // 0x040005E4
    System.Collections.Specialized.NotifyCollectionChangedAction Replace;
    // 0x040005E5
    System.Collections.Specialized.NotifyCollectionChangedAction Move;
    // 0x040005E6
    System.Collections.Specialized.NotifyCollectionChangedAction Reset;
  }
}

namespace System.Collections.Specialized
{
  // token 0x0200019D
  public class NotifyCollectionChangedEventArgs : System.EventArgs
  {
    // 0x040005E7
    System.Collections.Specialized.NotifyCollectionChangedAction _action;
    // 0x040005E8
    System.Collections.IList _newItems;
    // 0x040005E9
    System.Collections.IList _oldItems;
    // 0x040005EA
    int _newStartingIndex;
    // 0x040005EB
    int _oldStartingIndex;
    // 0x0600092F  slot 65535  RVA 0x0303BF44
    public void .ctor(System.Collections.Specialized.NotifyCollectionChangedAction action);
    // 0x06000930  slot 65535  RVA 0x0303C15C
    public void .ctor(System.Collections.Specialized.NotifyCollectionChangedAction action, object changedItem, int index);
    // 0x06000931  slot 65535  RVA 0x0303C358
    public void .ctor(System.Collections.Specialized.NotifyCollectionChangedAction action, object newItem, object oldItem, int index);
    // 0x06000932  slot 65535  RVA 0x0303C5C8
    public void .ctor(System.Collections.Specialized.NotifyCollectionChangedAction action, System.Collections.IList newItems, System.Collections.IList oldItems, int startingIndex);
    // 0x06000933  slot 65535  RVA 0x0303C340
    private void InitializeAddOrRemove(System.Collections.Specialized.NotifyCollectionChangedAction action, System.Collections.IList changedItems, int startingIndex);
    // 0x06000934  slot 65535  RVA 0x0303C0C0
    private void InitializeAdd(System.Collections.Specialized.NotifyCollectionChangedAction action, System.Collections.IList newItems, int newStartingIndex);
    // 0x06000935  slot 65535  RVA 0x0303C7C0
    private void InitializeRemove(System.Collections.Specialized.NotifyCollectionChangedAction action, System.Collections.IList oldItems, int oldStartingIndex);
    // 0x06000936  slot 65535  RVA 0x0303C580
    private void InitializeMoveOrReplace(System.Collections.Specialized.NotifyCollectionChangedAction action, System.Collections.IList newItems, System.Collections.IList oldItems, int startingIndex, int oldStartingIndex);
  }
}

namespace System.Collections.Specialized
{
  // token 0x0200019E
  public sealed class NotifyCollectionChangedEventHandler : System.MulticastDelegate
  {
    // 0x06000937  slot 65535  RVA 0x0303C85C
    public void .ctor(object object, System.IntPtr method);
    // 0x06000938  slot 13  RVA 0x0303C8BC
    public virtual void Invoke(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e);
    // 0x06000939  slot 14  RVA 0x0303CC50
    public virtual System.IAsyncResult BeginInvoke(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e, System.AsyncCallback callback, object object);
    // 0x0600093A  slot 15  RVA 0x0303CC80
    public virtual void EndInvoke(System.IAsyncResult result);
  }
}

  // token 0x020001A0
  private class OrderedDictionaryEnumerator
  {
    // 0x040005F3
    int _objectReturnType;
    // 0x040005F4
    System.Collections.IEnumerator arrayEnumerator;
    // 0x06000952  slot 65535  RVA 0x021A62D4
    internal void .ctor(System.Collections.ArrayList array, int objectReturnType);
    // 0x06000953  slot 8  RVA 0x021A632C
    public virtual sealed object get_Current();
    // 0x06000954  slot 6  RVA 0x021A6504
    public virtual sealed System.Collections.DictionaryEntry get_Entry();
    // 0x06000955  slot 4  RVA 0x021A66AC
    public virtual sealed object get_Key();
    // 0x06000956  slot 5  RVA 0x021A679C
    public virtual sealed object get_Value();
    // 0x06000957  slot 7  RVA 0x021A688C
    public virtual sealed bool MoveNext();
    // 0x06000958  slot 9  RVA 0x021A6938
    public virtual sealed void Reset();
    // 0x170001A8
    public T Current { get; set; }
    // 0x170001A9
    public T Entry { get; set; }
    // 0x170001AA
    public T Key { get; set; }
    // 0x170001AB
    public T Value { get; set; }
  }

  // token 0x020001A1
  private class OrderedDictionaryKeyValueCollection
  {
    // 0x040005F5
    System.Collections.ArrayList _objects;
    // 0x040005F6
    bool isKeys;
    // 0x06000959  slot 65535  RVA 0x021A69E8
    public void .ctor(System.Collections.ArrayList array, bool isKeys);
    // 0x0600095A  slot 4  RVA 0x021A6A28
    private virtual sealed void System.Collections.ICollection.CopyTo(System.Array array, int index);
    // 0x0600095B  slot 5  RVA 0x021A6D94
    private virtual sealed int System.Collections.ICollection.get_Count();
    // 0x0600095C  slot 7  RVA 0x021A6DB8
    private virtual sealed bool System.Collections.ICollection.get_IsSynchronized();
    // 0x0600095D  slot 6  RVA 0x021A6DC0
    private virtual sealed object System.Collections.ICollection.get_SyncRoot();
    // 0x0600095E  slot 8  RVA 0x021A6DE4
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x170001AC
    public T System.Collections.ICollection.Count { get; set; }
    // 0x170001AD
    public T System.Collections.ICollection.IsSynchronized { get; set; }
    // 0x170001AE
    public T System.Collections.ICollection.SyncRoot { get; set; }
  }

namespace System.Collections.Specialized
{
  // token 0x0200019F
  public class OrderedDictionary
  {
    // 0x040005EC
    System.Collections.ArrayList _objectsArray;
    // 0x040005ED
    System.Collections.Hashtable _objectsTable;
    // 0x040005EE
    int _initialCapacity;
    // 0x040005EF
    System.Collections.IEqualityComparer _comparer;
    // 0x040005F0
    bool _readOnly;
    // 0x040005F1
    object _syncRoot;
    // 0x040005F2
    System.Runtime.Serialization.SerializationInfo _siInfo;
    // 0x0600093B  slot 65535  RVA 0x03A1295C
    public void .ctor();
    // 0x0600093C  slot 65535  RVA 0x03A12988
    public void .ctor(int capacity);
    // 0x0600093D  slot 65535  RVA 0x03A129B8
    public void .ctor(int capacity, System.Collections.IEqualityComparer comparer);
    // 0x0600093E  slot 65535  RVA 0x03A129F4
    protected void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x0600093F  slot 13  RVA 0x03A12A20
    public virtual sealed int get_Count();
    // 0x06000940  slot 15  RVA 0x03A12AC0
    private virtual sealed bool System.Collections.ICollection.get_IsSynchronized();
    // 0x06000941  slot 65535  RVA 0x03A12A48
    private System.Collections.ArrayList get_objectsArray();
    // 0x06000942  slot 65535  RVA 0x03A12AC8
    private System.Collections.Hashtable get_objectsTable();
    // 0x06000943  slot 14  RVA 0x03A12B48
    private virtual sealed object System.Collections.ICollection.get_SyncRoot();
    // 0x06000944  slot 4  RVA 0x03A12BC0
    public virtual sealed object get_Item(object key);
    // 0x06000945  slot 5  RVA 0x03A12BF8
    public virtual sealed void set_Item(object key, object value);
    // 0x06000946  slot 6  RVA 0x03A13044
    public virtual sealed System.Collections.ICollection get_Values();
    // 0x06000947  slot 8  RVA 0x03A12F14
    public virtual sealed void Add(object key, object value);
    // 0x06000948  slot 9  RVA 0x03A130B8
    public virtual sealed void Clear();
    // 0x06000949  slot 7  RVA 0x03A13160
    public virtual sealed bool Contains(object key);
    // 0x0600094A  slot 12  RVA 0x03A13198
    public virtual sealed void CopyTo(System.Array array, int index);
    // 0x0600094B  slot 65535  RVA 0x03A12D80
    private int IndexOfKey(object key);
    // 0x0600094C  slot 19  RVA 0x03A131D8
    protected virtual void OnDeserialization(object sender);
    // 0x0600094D  slot 11  RVA 0x03A1357C
    public virtual sealed void Remove(object key);
    // 0x0600094E  slot 20  RVA 0x03A136A8
    public virtual System.Collections.IDictionaryEnumerator GetEnumerator();
    // 0x0600094F  slot 16  RVA 0x03A1371C
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x06000950  slot 21  RVA 0x03A13790
    public virtual void GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x06000951  slot 18  RVA 0x03A13960
    private virtual sealed void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender);
    // 0x170001A1
    public T Count { get; set; }
    // 0x170001A2
    public T System.Collections.ICollection.IsSynchronized { get; set; }
    // 0x170001A3
    public T objectsArray { get; set; }
    // 0x170001A4
    public T objectsTable { get; set; }
    // 0x170001A5
    public T System.Collections.ICollection.SyncRoot { get; set; }
    // 0x170001A6
    public T Item { get; set; }
    // 0x170001A7
    public T Values { get; set; }
  }
}

namespace System.Collections.Specialized
{
  // token 0x020001A2
  public class StringCollection
  {
    // 0x040005F7
    System.Collections.ArrayList data;
    // 0x0600095F  slot 65535  RVA 0x02FD4D1C
    public string get_Item(int index);
    // 0x06000960  slot 65535  RVA 0x02FD4DA4
    public void set_Item(int index, string value);
    // 0x06000961  slot 16  RVA 0x02FD4DC8
    public virtual sealed int get_Count();
    // 0x06000962  slot 9  RVA 0x02FD4DEC
    private virtual sealed bool System.Collections.IList.get_IsReadOnly();
    // 0x06000963  slot 10  RVA 0x02FD4DF4
    private virtual sealed bool System.Collections.IList.get_IsFixedSize();
    // 0x06000964  slot 65535  RVA 0x02FD4DFC
    public int Add(string value);
    // 0x06000965  slot 8  RVA 0x02FD4E20
    public virtual sealed void Clear();
    // 0x06000966  slot 65535  RVA 0x02FD4E44
    public bool Contains(string value);
    // 0x06000967  slot 65535  RVA 0x02FD4E68
    public void CopyTo(string[] array, int index);
    // 0x06000968  slot 65535  RVA 0x02FD4E8C
    public int IndexOf(string value);
    // 0x06000969  slot 65535  RVA 0x02FD4EB0
    public void Insert(int index, string value);
    // 0x0600096A  slot 18  RVA 0x02FD4ED4
    public virtual sealed bool get_IsSynchronized();
    // 0x0600096B  slot 65535  RVA 0x02FD4EDC
    public void Remove(string value);
    // 0x0600096C  slot 14  RVA 0x02FD4F00
    public virtual sealed void RemoveAt(int index);
    // 0x0600096D  slot 17  RVA 0x02FD4F24
    public virtual sealed object get_SyncRoot();
    // 0x0600096E  slot 4  RVA 0x02FD4F48
    private virtual sealed object System.Collections.IList.get_Item(int index);
    // 0x0600096F  slot 5  RVA 0x02FD4F4C
    private virtual sealed void System.Collections.IList.set_Item(int index, object value);
    // 0x06000970  slot 6  RVA 0x02FD4FDC
    private virtual sealed int System.Collections.IList.Add(object value);
    // 0x06000971  slot 7  RVA 0x02FD5064
    private virtual sealed bool System.Collections.IList.Contains(object value);
    // 0x06000972  slot 11  RVA 0x02FD50EC
    private virtual sealed int System.Collections.IList.IndexOf(object value);
    // 0x06000973  slot 12  RVA 0x02FD5174
    private virtual sealed void System.Collections.IList.Insert(int index, object value);
    // 0x06000974  slot 13  RVA 0x02FD5204
    private virtual sealed void System.Collections.IList.Remove(object value);
    // 0x06000975  slot 15  RVA 0x02FD528C
    private virtual sealed void System.Collections.ICollection.CopyTo(System.Array array, int index);
    // 0x06000976  slot 19  RVA 0x02FD52B0
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x06000977  slot 65535  RVA 0x02FD52D4
    public void .ctor();
    // 0x170001AF
    public T Item { get; set; }
    // 0x170001B0
    public T Count { get; set; }
    // 0x170001B1
    public T System.Collections.IList.IsReadOnly { get; set; }
    // 0x170001B2
    public T System.Collections.IList.IsFixedSize { get; set; }
    // 0x170001B3
    public T IsSynchronized { get; set; }
    // 0x170001B4
    public FieldType SyncRoot { get; set; }
    // 0x170001B5
    public ReturnType System.Collections.IList.Item { get; set; }
  }
}

namespace System.Collections.Specialized
{
  // token 0x020001A3
  public class StringDictionary
  {
    // 0x040005F8
    System.Collections.Hashtable contents;
    // 0x06000978  slot 65535  RVA 0x02FD558C
    public void .ctor();
    // 0x06000979  slot 5  RVA 0x02FD55F0
    public virtual void Add(string key, string value);
    // 0x0600097A  slot 6  RVA 0x02FD56E4
    public virtual System.Collections.IEnumerator GetEnumerator();
  }
}

namespace System.Collections.Generic
{
  // token 0x020001A4
  internal sealed interface EnumerableHelpers
  {
    // 0x0600097B  slot 65535  no body
    internal static T[] ToArray(System.Collections.Generic.IEnumerable<T> source, int length);
  }
}

namespace System.Collections.Generic
{
  // token 0x020001A5
  internal sealed class ICollectionDebugView`1
  {
  }
}

namespace System.Collections.Generic
{
  // token 0x020001A6
  internal sealed class IDictionaryDebugView`2
  {
  }
}

namespace System.Collections.Generic
{
  // token 0x020001A7
  internal sealed class DictionaryKeyCollectionDebugView`2
  {
  }
}

namespace System.Collections.Generic
{
  // token 0x020001A8
  internal sealed class DictionaryValueCollectionDebugView`2
  {
  }
}

  // token 0x020001AA
  public sealed struct Enumerator
  {
    // 0x04000601
    System.Collections.Generic.LinkedList<T> _list;
    // 0x04000602
    System.Collections.Generic.LinkedListNode<T> _node;
    // 0x04000603
    int _version;
    // 0x04000604
    T _current;
    // 0x04000605
    int _index;
    // 0x0600099F  slot 65535  no body
    internal void .ctor(System.Collections.Generic.LinkedList<T> list);
    // 0x060009A0  slot 65535  no body
    private void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x060009A1  slot 4  no body
    public virtual sealed T get_Current();
    // 0x060009A2  slot 7  no body
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x060009A3  slot 6  no body
    public virtual sealed bool MoveNext();
    // 0x060009A4  slot 8  no body
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060009A5  slot 5  no body
    public virtual sealed void Dispose();
    // 0x060009A6  slot 9  no body
    private virtual sealed void System.Runtime.Serialization.ISerializable.GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x060009A7  slot 10  no body
    private virtual sealed void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender);
    // 0x170001BC
    public T Current { get; set; }
    // 0x170001BD
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace System.Collections.Generic
{
  // token 0x020001A9
  public class LinkedList`1
  {
    // 0x040005F9
    System.Collections.Generic.LinkedListNode<T> head;
    // 0x040005FA
    int count;
    // 0x040005FB
    int version;
    // 0x040005FC
    object _syncRoot;
    // 0x040005FD
    System.Runtime.Serialization.SerializationInfo _siInfo;
    // 0x040005FE
    string VersionName;
    // 0x040005FF
    string CountName;
    // 0x04000600
    string ValuesName;
    // 0x0600097C  slot 65535  no body
    public void .ctor();
    // 0x0600097D  slot 65535  no body
    protected void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x0600097E  slot 17  no body
    public virtual sealed int get_Count();
    // 0x0600097F  slot 65535  no body
    public System.Collections.Generic.LinkedListNode<T> get_First();
    // 0x06000980  slot 65535  no body
    public System.Collections.Generic.LinkedListNode<T> get_Last();
    // 0x06000981  slot 5  no body
    private virtual sealed bool System.Collections.Generic.ICollection<T>.get_IsReadOnly();
    // 0x06000982  slot 6  no body
    private virtual sealed void System.Collections.Generic.ICollection<T>.Add(T value);
    // 0x06000983  slot 65535  no body
    public System.Collections.Generic.LinkedListNode<T> AddAfter(System.Collections.Generic.LinkedListNode<T> node, T value);
    // 0x06000984  slot 65535  no body
    public System.Collections.Generic.LinkedListNode<T> AddBefore(System.Collections.Generic.LinkedListNode<T> node, T value);
    // 0x06000985  slot 65535  no body
    public void AddBefore(System.Collections.Generic.LinkedListNode<T> node, System.Collections.Generic.LinkedListNode<T> newNode);
    // 0x06000986  slot 65535  no body
    public System.Collections.Generic.LinkedListNode<T> AddFirst(T value);
    // 0x06000987  slot 65535  no body
    public void AddFirst(System.Collections.Generic.LinkedListNode<T> node);
    // 0x06000988  slot 65535  no body
    public System.Collections.Generic.LinkedListNode<T> AddLast(T value);
    // 0x06000989  slot 65535  no body
    public void AddLast(System.Collections.Generic.LinkedListNode<T> node);
    // 0x0600098A  slot 7  no body
    public virtual sealed void Clear();
    // 0x0600098B  slot 8  no body
    public virtual sealed bool Contains(T value);
    // 0x0600098C  slot 9  no body
    public virtual sealed void CopyTo(T[] array, int index);
    // 0x0600098D  slot 65535  no body
    public System.Collections.Generic.LinkedListNode<T> Find(T value);
    // 0x0600098E  slot 65535  no body
    public Enumerator<T> GetEnumerator();
    // 0x0600098F  slot 11  no body
    private virtual sealed System.Collections.Generic.IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator();
    // 0x06000990  slot 10  no body
    public virtual sealed bool Remove(T value);
    // 0x06000991  slot 65535  no body
    public void Remove(System.Collections.Generic.LinkedListNode<T> node);
    // 0x06000992  slot 65535  no body
    public void RemoveFirst();
    // 0x06000993  slot 65535  no body
    public void RemoveLast();
    // 0x06000994  slot 20  no body
    public virtual void GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x06000995  slot 21  no body
    public virtual void OnDeserialization(object sender);
    // 0x06000996  slot 65535  no body
    private void InternalInsertNodeBefore(System.Collections.Generic.LinkedListNode<T> node, System.Collections.Generic.LinkedListNode<T> newNode);
    // 0x06000997  slot 65535  no body
    private void InternalInsertNodeToEmptyList(System.Collections.Generic.LinkedListNode<T> newNode);
    // 0x06000998  slot 65535  no body
    internal void InternalRemoveNode(System.Collections.Generic.LinkedListNode<T> node);
    // 0x06000999  slot 65535  no body
    internal void ValidateNewNode(System.Collections.Generic.LinkedListNode<T> node);
    // 0x0600099A  slot 65535  no body
    internal void ValidateNode(System.Collections.Generic.LinkedListNode<T> node);
    // 0x0600099B  slot 16  no body
    private virtual sealed bool System.Collections.ICollection.get_IsSynchronized();
    // 0x0600099C  slot 15  no body
    private virtual sealed object System.Collections.ICollection.get_SyncRoot();
    // 0x0600099D  slot 13  no body
    private virtual sealed void System.Collections.ICollection.CopyTo(System.Array array, int index);
    // 0x0600099E  slot 12  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x170001B6
    public T Count { get; set; }
    // 0x170001B7
    public T First { get; set; }
    // 0x170001B8
    public T Last { get; set; }
    // 0x170001B9
    public T System.Collections.Generic.ICollection<T>.IsReadOnly { get; set; }
    // 0x170001BA
    public FieldType System.Collections.ICollection.IsSynchronized { get; set; }
    // 0x170001BB
    public T System.Collections.ICollection.SyncRoot { get; set; }
  }
}

namespace System.Collections.Generic
{
  // token 0x020001AB
  public sealed class LinkedListNode`1
  {
    // 0x04000606
    System.Collections.Generic.LinkedList<T> list;
    // 0x04000607
    System.Collections.Generic.LinkedListNode<T> next;
    // 0x04000608
    System.Collections.Generic.LinkedListNode<T> prev;
    // 0x04000609
    T item;
    // 0x060009A8  slot 65535  no body
    internal void .ctor(System.Collections.Generic.LinkedList<T> list, T value);
    // 0x060009A9  slot 65535  no body
    public System.Collections.Generic.LinkedList<T> get_List();
    // 0x060009AA  slot 65535  no body
    public System.Collections.Generic.LinkedListNode<T> get_Next();
    // 0x060009AB  slot 65535  no body
    public System.Collections.Generic.LinkedListNode<T> get_Previous();
    // 0x060009AC  slot 65535  no body
    public T get_Value();
    // 0x060009AD  slot 65535  no body
    internal void Invalidate();
    // 0x170001BE
    public T List { get; set; }
    // 0x170001BF
    public T Next { get; set; }
    // 0x170001C0
    public T Previous { get; set; }
    // 0x170001C1
    public T Value { get; set; }
  }
}

  // token 0x020001AD
  public sealed struct Enumerator
  {
    // 0x04000612
    System.Collections.Generic.Queue<T> _q;
    // 0x04000613
    int _version;
    // 0x04000614
    int _index;
    // 0x04000615
    T _currentElement;
    // 0x060009BF  slot 65535  no body
    internal void .ctor(System.Collections.Generic.Queue<T> q);
    // 0x060009C0  slot 5  no body
    public virtual sealed void Dispose();
    // 0x060009C1  slot 6  no body
    public virtual sealed bool MoveNext();
    // 0x060009C2  slot 4  no body
    public virtual sealed T get_Current();
    // 0x060009C3  slot 65535  no body
    private void ThrowEnumerationNotStartedOrEnded();
    // 0x060009C4  slot 7  no body
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x060009C5  slot 8  no body
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x170001C5
    public T Current { get; set; }
    // 0x170001C6
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace System.Collections.Generic
{
  // token 0x020001AC
  public class Queue`1
  {
    // 0x0400060A
    T[] _array;
    // 0x0400060B
    int _head;
    // 0x0400060C
    int _tail;
    // 0x0400060D
    int _size;
    // 0x0400060E
    int _version;
    // 0x0400060F
    object _syncRoot;
    // 0x04000610
    int MinimumGrow;
    // 0x04000611
    int GrowFactor;
    // 0x060009AE  slot 65535  no body
    public void .ctor();
    // 0x060009AF  slot 65535  no body
    public void .ctor(int capacity);
    // 0x060009B0  slot 10  no body
    public virtual sealed int get_Count();
    // 0x060009B1  slot 9  no body
    private virtual sealed bool System.Collections.ICollection.get_IsSynchronized();
    // 0x060009B2  slot 8  no body
    private virtual sealed object System.Collections.ICollection.get_SyncRoot();
    // 0x060009B3  slot 65535  no body
    public void Clear();
    // 0x060009B4  slot 6  no body
    private virtual sealed void System.Collections.ICollection.CopyTo(System.Array array, int index);
    // 0x060009B5  slot 65535  no body
    public void Enqueue(T item);
    // 0x060009B6  slot 65535  no body
    public Enumerator<T> GetEnumerator();
    // 0x060009B7  slot 4  no body
    private virtual sealed System.Collections.Generic.IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator();
    // 0x060009B8  slot 5  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x060009B9  slot 65535  no body
    public T Dequeue();
    // 0x060009BA  slot 65535  no body
    public T Peek();
    // 0x060009BB  slot 65535  no body
    public bool Contains(T item);
    // 0x060009BC  slot 65535  no body
    private void SetCapacity(int capacity);
    // 0x060009BD  slot 65535  no body
    private void MoveNext(int index);
    // 0x060009BE  slot 65535  no body
    private void ThrowForEmptyQueue();
    // 0x170001C2
    public T Count { get; set; }
    // 0x170001C3
    public T System.Collections.ICollection.IsSynchronized { get; set; }
    // 0x170001C4
    public T System.Collections.ICollection.SyncRoot { get; set; }
  }
}

namespace System.Collections.Generic
{
  // token 0x020001AE
  internal sealed class QueueDebugView`1
  {
  }
}

  // token 0x020001B0
  public sealed struct Enumerator
  {
    // 0x04000619
    Enumerator<System.Collections.Generic.KeyValuePair<TKey, TValue>> _treeEnum;
    // 0x0400061A
    int _getEnumeratorRetType;
    // 0x060009EA  slot 65535  no body
    internal void .ctor(System.Collections.Generic.SortedDictionary<TKey, TValue> dictionary, int getEnumeratorRetType);
    // 0x060009EB  slot 6  no body
    public virtual sealed bool MoveNext();
    // 0x060009EC  slot 5  no body
    public virtual sealed void Dispose();
    // 0x060009ED  slot 4  no body
    public virtual sealed System.Collections.Generic.KeyValuePair<TKey, TValue> get_Current();
    // 0x060009EE  slot 65535  no body
    internal bool get_NotStartedOrEnded();
    // 0x060009EF  slot 65535  no body
    internal void Reset();
    // 0x060009F0  slot 8  no body
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x060009F1  slot 7  no body
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x060009F2  slot 9  no body
    private virtual sealed object System.Collections.IDictionaryEnumerator.get_Key();
    // 0x060009F3  slot 10  no body
    private virtual sealed object System.Collections.IDictionaryEnumerator.get_Value();
    // 0x060009F4  slot 11  no body
    private virtual sealed System.Collections.DictionaryEntry System.Collections.IDictionaryEnumerator.get_Entry();
    // 0x170001D2
    public T Current { get; set; }
    // 0x170001D3
    public T NotStartedOrEnded { get; set; }
    // 0x170001D4
    public T System.Collections.IEnumerator.Current { get; set; }
    // 0x170001D5
    public T System.Collections.IDictionaryEnumerator.Key { get; set; }
    // 0x170001D6
    public T System.Collections.IDictionaryEnumerator.Value { get; set; }
    // 0x170001D7
    public T System.Collections.IDictionaryEnumerator.Entry { get; set; }
  }

  // token 0x020001B2
  public sealed struct Enumerator
  {
    // 0x0400061C
    Enumerator<TKey, TValue> _dictEnum;
    // 0x06000A02  slot 65535  no body
    internal void .ctor(System.Collections.Generic.SortedDictionary<TKey, TValue> dictionary);
    // 0x06000A03  slot 5  no body
    public virtual sealed void Dispose();
    // 0x06000A04  slot 6  no body
    public virtual sealed bool MoveNext();
    // 0x06000A05  slot 4  no body
    public virtual sealed TKey get_Current();
    // 0x06000A06  slot 7  no body
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x06000A07  slot 8  no body
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x170001DC
    public T Current { get; set; }
    // 0x170001DD
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x020001B3
  private sealed class <>c__DisplayClass5_0
  {
    // 0x0400061D
    TKey[] array;
    // 0x0400061E
    int index;
    // 0x06000A08  slot 65535  no body
    public void .ctor();
    // 0x06000A09  slot 65535  no body
    internal bool <CopyTo>b__0(Node<System.Collections.Generic.KeyValuePair<TKey, TValue>> node);
  }

  // token 0x020001B4
  private sealed class <>c__DisplayClass6_0
  {
    // 0x0400061F
    int index;
    // 0x06000A0A  slot 65535  no body
    public void .ctor();
  }

  // token 0x020001B5
  private sealed class <>c__DisplayClass6_1
  {
    // 0x04000620
    object[] objects;
    // 0x04000621
    <TKey, TValue> CS$<>8__locals1;
    // 0x06000A0B  slot 65535  no body
    public void .ctor();
    // 0x06000A0C  slot 65535  no body
    internal bool <System.Collections.ICollection.CopyTo>b__0(Node<System.Collections.Generic.KeyValuePair<TKey, TValue>> node);
  }

  // token 0x020001B1
  public sealed class KeyCollection
  {
    // 0x0400061B
    System.Collections.Generic.SortedDictionary<TKey, TValue> _dictionary;
    // 0x060009F5  slot 65535  no body
    public void .ctor(System.Collections.Generic.SortedDictionary<TKey, TValue> dictionary);
    // 0x060009F6  slot 11  no body
    private virtual sealed System.Collections.Generic.IEnumerator<TKey> System.Collections.Generic.IEnumerable<TKey>.GetEnumerator();
    // 0x060009F7  slot 12  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x060009F8  slot 9  no body
    public virtual sealed void CopyTo(TKey[] array, int index);
    // 0x060009F9  slot 13  no body
    private virtual sealed void System.Collections.ICollection.CopyTo(System.Array array, int index);
    // 0x060009FA  slot 17  no body
    public virtual sealed int get_Count();
    // 0x060009FB  slot 5  no body
    private virtual sealed bool System.Collections.Generic.ICollection<TKey>.get_IsReadOnly();
    // 0x060009FC  slot 6  no body
    private virtual sealed void System.Collections.Generic.ICollection<TKey>.Add(TKey item);
    // 0x060009FD  slot 7  no body
    private virtual sealed void System.Collections.Generic.ICollection<TKey>.Clear();
    // 0x060009FE  slot 8  no body
    private virtual sealed bool System.Collections.Generic.ICollection<TKey>.Contains(TKey item);
    // 0x060009FF  slot 10  no body
    private virtual sealed bool System.Collections.Generic.ICollection<TKey>.Remove(TKey item);
    // 0x06000A00  slot 16  no body
    private virtual sealed bool System.Collections.ICollection.get_IsSynchronized();
    // 0x06000A01  slot 15  no body
    private virtual sealed object System.Collections.ICollection.get_SyncRoot();
    // 0x170001D8
    public T Count { get; set; }
    // 0x170001D9
    public T System.Collections.Generic.ICollection<TKey>.IsReadOnly { get; set; }
    // 0x170001DA
    public T System.Collections.ICollection.IsSynchronized { get; set; }
    // 0x170001DB
    public TProcessor System.Collections.ICollection.SyncRoot { get; set; }
  }

  // token 0x020001B7
  public sealed struct Enumerator
  {
    // 0x04000623
    Enumerator<TKey, TValue> _dictEnum;
    // 0x06000A1A  slot 65535  no body
    internal void .ctor(System.Collections.Generic.SortedDictionary<TKey, TValue> dictionary);
    // 0x06000A1B  slot 5  no body
    public virtual sealed void Dispose();
    // 0x06000A1C  slot 6  no body
    public virtual sealed bool MoveNext();
    // 0x06000A1D  slot 4  no body
    public virtual sealed TValue get_Current();
    // 0x06000A1E  slot 7  no body
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x06000A1F  slot 8  no body
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x170001E2
    public T Current { get; set; }
    // 0x170001E3
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x020001B8
  private sealed class <>c__DisplayClass5_0
  {
    // 0x04000624
    TValue[] array;
    // 0x04000625
    int index;
    // 0x06000A20  slot 65535  no body
    public void .ctor();
    // 0x06000A21  slot 65535  no body
    internal bool <CopyTo>b__0(Node<System.Collections.Generic.KeyValuePair<TKey, TValue>> node);
  }

  // token 0x020001B9
  private sealed class <>c__DisplayClass6_0
  {
    // 0x04000626
    int index;
    // 0x06000A22  slot 65535  no body
    public void .ctor();
  }

  // token 0x020001BA
  private sealed class <>c__DisplayClass6_1
  {
    // 0x04000627
    object[] objects;
    // 0x04000628
    <TKey, TValue> CS$<>8__locals1;
    // 0x06000A23  slot 65535  no body
    public void .ctor();
    // 0x06000A24  slot 65535  no body
    internal bool <System.Collections.ICollection.CopyTo>b__0(Node<System.Collections.Generic.KeyValuePair<TKey, TValue>> node);
  }

  // token 0x020001B6
  public sealed class ValueCollection
  {
    // 0x04000622
    System.Collections.Generic.SortedDictionary<TKey, TValue> _dictionary;
    // 0x06000A0D  slot 65535  no body
    public void .ctor(System.Collections.Generic.SortedDictionary<TKey, TValue> dictionary);
    // 0x06000A0E  slot 11  no body
    private virtual sealed System.Collections.Generic.IEnumerator<TValue> System.Collections.Generic.IEnumerable<TValue>.GetEnumerator();
    // 0x06000A0F  slot 12  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x06000A10  slot 9  no body
    public virtual sealed void CopyTo(TValue[] array, int index);
    // 0x06000A11  slot 13  no body
    private virtual sealed void System.Collections.ICollection.CopyTo(System.Array array, int index);
    // 0x06000A12  slot 17  no body
    public virtual sealed int get_Count();
    // 0x06000A13  slot 5  no body
    private virtual sealed bool System.Collections.Generic.ICollection<TValue>.get_IsReadOnly();
    // 0x06000A14  slot 6  no body
    private virtual sealed void System.Collections.Generic.ICollection<TValue>.Add(TValue item);
    // 0x06000A15  slot 7  no body
    private virtual sealed void System.Collections.Generic.ICollection<TValue>.Clear();
    // 0x06000A16  slot 8  no body
    private virtual sealed bool System.Collections.Generic.ICollection<TValue>.Contains(TValue item);
    // 0x06000A17  slot 10  no body
    private virtual sealed bool System.Collections.Generic.ICollection<TValue>.Remove(TValue item);
    // 0x06000A18  slot 16  no body
    private virtual sealed bool System.Collections.ICollection.get_IsSynchronized();
    // 0x06000A19  slot 15  no body
    private virtual sealed object System.Collections.ICollection.get_SyncRoot();
    // 0x170001DE
    public T Count { get; set; }
    // 0x170001DF
    public T System.Collections.Generic.ICollection<TValue>.IsReadOnly { get; set; }
    // 0x170001E0
    public T System.Collections.ICollection.IsSynchronized { get; set; }
    // 0x170001E1
    public TProcessor System.Collections.ICollection.SyncRoot { get; set; }
  }

  // token 0x020001BB
  internal sealed class KeyValuePairComparer : System.Collections.Generic.Comparer<System.Collections.Generic.KeyValuePair<TKey, TValue>>
  {
    // 0x04000629
    System.Collections.Generic.IComparer<TKey> keyComparer;
    // 0x06000A25  slot 65535  no body
    public void .ctor(System.Collections.Generic.IComparer<TKey> keyComparer);
    // 0x06000A26  slot 6  no body
    public virtual int Compare(System.Collections.Generic.KeyValuePair<TKey, TValue> x, System.Collections.Generic.KeyValuePair<TKey, TValue> y);
  }

  // token 0x020001BC
  private sealed class <>c__DisplayClass34_0
  {
    // 0x0400062A
    bool found;
    // 0x0400062B
    TValue value;
    // 0x06000A27  slot 65535  no body
    public void .ctor();
    // 0x06000A28  slot 65535  no body
    internal bool <ContainsValue>b__0(Node<System.Collections.Generic.KeyValuePair<TKey, TValue>> node);
  }

  // token 0x020001BD
  private sealed class <>c__DisplayClass34_1
  {
    // 0x0400062C
    System.Collections.Generic.EqualityComparer<TValue> valueComparer;
    // 0x0400062D
    <TKey, TValue> CS$<>8__locals1;
    // 0x06000A29  slot 65535  no body
    public void .ctor();
    // 0x06000A2A  slot 65535  no body
    internal bool <ContainsValue>b__1(Node<System.Collections.Generic.KeyValuePair<TKey, TValue>> node);
  }

namespace System.Collections.Generic
{
  // token 0x020001AF
  public class SortedDictionary`2
  {
    // 0x04000616
    KeyCollection<TKey, TValue> _keys;
    // 0x04000617
    ValueCollection<TKey, TValue> _values;
    // 0x04000618
    System.Collections.Generic.TreeSet<System.Collections.Generic.KeyValuePair<TKey, TValue>> _set;
    // 0x060009C6  slot 65535  no body
    public void .ctor();
    // 0x060009C7  slot 65535  no body
    public void .ctor(System.Collections.Generic.IDictionary<TKey, TValue> dictionary);
    // 0x060009C8  slot 65535  no body
    public void .ctor(System.Collections.Generic.IDictionary<TKey, TValue> dictionary, System.Collections.Generic.IComparer<TKey> comparer);
    // 0x060009C9  slot 65535  no body
    public void .ctor(System.Collections.Generic.IComparer<TKey> comparer);
    // 0x060009CA  slot 14  no body
    private virtual sealed void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Add(System.Collections.Generic.KeyValuePair<TKey, TValue> keyValuePair);
    // 0x060009CB  slot 16  no body
    private virtual sealed bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Contains(System.Collections.Generic.KeyValuePair<TKey, TValue> keyValuePair);
    // 0x060009CC  slot 18  no body
    private virtual sealed bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Remove(System.Collections.Generic.KeyValuePair<TKey, TValue> keyValuePair);
    // 0x060009CD  slot 13  no body
    private virtual sealed bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_IsReadOnly();
    // 0x060009CE  slot 4  no body
    public virtual sealed TValue get_Item(TKey key);
    // 0x060009CF  slot 5  no body
    public virtual sealed void set_Item(TKey key, TValue value);
    // 0x060009D0  slot 34  no body
    public virtual sealed int get_Count();
    // 0x060009D1  slot 65535  no body
    public KeyCollection<TKey, TValue> get_Keys();
    // 0x060009D2  slot 6  no body
    private virtual sealed System.Collections.Generic.ICollection<TKey> System.Collections.Generic.IDictionary<TKey,TValue>.get_Keys();
    // 0x060009D3  slot 65535  no body
    public ValueCollection<TKey, TValue> get_Values();
    // 0x060009D4  slot 7  no body
    private virtual sealed System.Collections.Generic.ICollection<TValue> System.Collections.Generic.IDictionary<TKey,TValue>.get_Values();
    // 0x060009D5  slot 9  no body
    public virtual sealed void Add(TKey key, TValue value);
    // 0x060009D6  slot 26  no body
    public virtual sealed void Clear();
    // 0x060009D7  slot 8  no body
    public virtual sealed bool ContainsKey(TKey key);
    // 0x060009D8  slot 65535  no body
    public bool ContainsValue(TValue value);
    // 0x060009D9  slot 17  no body
    public virtual sealed void CopyTo(System.Collections.Generic.KeyValuePair<TKey, TValue>[] array, int index);
    // 0x060009DA  slot 65535  no body
    public Enumerator<TKey, TValue> GetEnumerator();
    // 0x060009DB  slot 19  no body
    private virtual sealed System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<TKey, TValue>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator();
    // 0x060009DC  slot 10  no body
    public virtual sealed bool Remove(TKey key);
    // 0x060009DD  slot 33  no body
    public virtual sealed bool TryGetValue(TKey key, TValue value);
    // 0x060009DE  slot 29  no body
    private virtual sealed void System.Collections.ICollection.CopyTo(System.Array array, int index);
    // 0x060009DF  slot 23  no body
    private virtual sealed System.Collections.ICollection System.Collections.IDictionary.get_Values();
    // 0x060009E0  slot 21  no body
    private virtual sealed object System.Collections.IDictionary.get_Item(object key);
    // 0x060009E1  slot 22  no body
    private virtual sealed void System.Collections.IDictionary.set_Item(object key, object value);
    // 0x060009E2  slot 25  no body
    private virtual sealed void System.Collections.IDictionary.Add(object key, object value);
    // 0x060009E3  slot 24  no body
    private virtual sealed bool System.Collections.IDictionary.Contains(object key);
    // 0x060009E4  slot 65535  no body
    private static bool IsCompatibleKey(object key);
    // 0x060009E5  slot 27  no body
    private virtual sealed System.Collections.IDictionaryEnumerator System.Collections.IDictionary.GetEnumerator();
    // 0x060009E6  slot 28  no body
    private virtual sealed void System.Collections.IDictionary.Remove(object key);
    // 0x060009E7  slot 32  no body
    private virtual sealed bool System.Collections.ICollection.get_IsSynchronized();
    // 0x060009E8  slot 31  no body
    private virtual sealed object System.Collections.ICollection.get_SyncRoot();
    // 0x060009E9  slot 20  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x170001C7
    public T System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<TKey,TValue>>.IsReadOnly { get; set; }
    // 0x170001C8
    public T Item { get; set; }
    // 0x170001C9
    public T Count { get; set; }
    // 0x170001CA
    public T Keys { get; set; }
    // 0x170001CB
    public TProcessor System.Collections.Generic.IDictionary<TKey,TValue>.Keys { get; set; }
    // 0x170001CC
    public ArrayType Values { get; set; }
    // 0x170001CD
    public FieldType System.Collections.Generic.IDictionary<TKey,TValue>.Values { get; set; }
    // 0x170001CE
    public ReturnType System.Collections.IDictionary.Values { get; set; }
    // 0x170001CF
    public T System.Collections.IDictionary.Item { get; set; }
    // 0x170001D0
    public U System.Collections.ICollection.IsSynchronized { get; set; }
    // 0x170001D1
    public T System.Collections.ICollection.SyncRoot { get; set; }
  }
}

namespace System.Collections.Generic
{
  // token 0x020001BE
  internal sealed class TreeSet`1 : System.Collections.Generic.SortedSet<T>
  {
    // 0x06000A2B  slot 65535  no body
    public void .ctor();
    // 0x06000A2C  slot 65535  no body
    public void .ctor(System.Collections.Generic.IComparer<T> comparer);
    // 0x06000A2D  slot 65535  no body
    public void .ctor(System.Runtime.Serialization.SerializationInfo siInfo, System.Runtime.Serialization.StreamingContext context);
    // 0x06000A2E  slot 24  no body
    internal abstract bool AddIfNotPresent(T item);
  }
}

  // token 0x020001C0
  internal sealed class TreeSubSet : System.Collections.Generic.SortedSet<T>
  {
  }

  // token 0x020001C1
  internal sealed class Node
  {
    // 0x04000634
    T <Item>k__BackingField;
    // 0x04000635
    Node<T> <Left>k__BackingField;
    // 0x04000636
    Node<T> <Right>k__BackingField;
    // 0x04000637
    System.Collections.Generic.NodeColor <Color>k__BackingField;
    // 0x06000A55  slot 65535  no body
    public void .ctor(T item, System.Collections.Generic.NodeColor color);
    // 0x06000A56  slot 65535  no body
    public static bool IsNonNullRed(Node<T> node);
    // 0x06000A57  slot 65535  no body
    public static bool IsNullOrBlack(Node<T> node);
    // 0x06000A58  slot 65535  no body
    public T get_Item();
    // 0x06000A59  slot 65535  no body
    public void set_Item(T value);
    // 0x06000A5A  slot 65535  no body
    public Node<T> get_Left();
    // 0x06000A5B  slot 65535  no body
    public void set_Left(Node<T> value);
    // 0x06000A5C  slot 65535  no body
    public Node<T> get_Right();
    // 0x06000A5D  slot 65535  no body
    public void set_Right(Node<T> value);
    // 0x06000A5E  slot 65535  no body
    public System.Collections.Generic.NodeColor get_Color();
    // 0x06000A5F  slot 65535  no body
    public void set_Color(System.Collections.Generic.NodeColor value);
    // 0x06000A60  slot 65535  no body
    public bool get_IsBlack();
    // 0x06000A61  slot 65535  no body
    public bool get_IsRed();
    // 0x06000A62  slot 65535  no body
    public bool get_Is2Node();
    // 0x06000A63  slot 65535  no body
    public bool get_Is4Node();
    // 0x06000A64  slot 65535  no body
    public void ColorBlack();
    // 0x06000A65  slot 65535  no body
    public void ColorRed();
    // 0x06000A66  slot 65535  no body
    public Node<T> DeepClone(int count);
    // 0x06000A67  slot 65535  no body
    public System.Collections.Generic.TreeRotation GetRotation(Node<T> current, Node<T> sibling);
    // 0x06000A68  slot 65535  no body
    public Node<T> GetSibling(Node<T> node);
    // 0x06000A69  slot 65535  no body
    public Node<T> ShallowClone();
    // 0x06000A6A  slot 65535  no body
    public void Split4Node();
    // 0x06000A6B  slot 65535  no body
    public Node<T> Rotate(System.Collections.Generic.TreeRotation rotation);
    // 0x06000A6C  slot 65535  no body
    public Node<T> RotateLeft();
    // 0x06000A6D  slot 65535  no body
    public Node<T> RotateLeftRight();
    // 0x06000A6E  slot 65535  no body
    public Node<T> RotateRight();
    // 0x06000A6F  slot 65535  no body
    public Node<T> RotateRightLeft();
    // 0x06000A70  slot 65535  no body
    public void Merge2Nodes();
    // 0x06000A71  slot 65535  no body
    public void ReplaceChild(Node<T> child, Node<T> newChild);
    // 0x170001E9
    public T Item { get; set; }
    // 0x170001EA
    public T Left { get; set; }
    // 0x170001EB
    public T Right { get; set; }
    // 0x170001EC
    public T Color { get; set; }
    // 0x170001ED
    public T IsBlack { get; set; }
    // 0x170001EE
    public TProcessor IsRed { get; set; }
    // 0x170001EF
    public ArrayType Is2Node { get; set; }
    // 0x170001F0
    public FieldType Is4Node { get; set; }
  }

  // token 0x020001C2
  public sealed struct Enumerator
  {
    // 0x04000638
    Node<T> s_dummyNode;
    // 0x04000639
    System.Collections.Generic.SortedSet<T> _tree;
    // 0x0400063A
    int _version;
    // 0x0400063B
    System.Collections.Generic.Stack<Node<T>> _stack;
    // 0x0400063C
    Node<T> _current;
    // 0x0400063D
    bool _reverse;
    // 0x06000A72  slot 65535  no body
    internal void .ctor(System.Collections.Generic.SortedSet<T> set);
    // 0x06000A73  slot 65535  no body
    internal void .ctor(System.Collections.Generic.SortedSet<T> set, bool reverse);
    // 0x06000A74  slot 9  no body
    private virtual sealed void System.Runtime.Serialization.ISerializable.GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x06000A75  slot 10  no body
    private virtual sealed void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender);
    // 0x06000A76  slot 65535  no body
    private void Initialize();
    // 0x06000A77  slot 6  no body
    public virtual sealed bool MoveNext();
    // 0x06000A78  slot 5  no body
    public virtual sealed void Dispose();
    // 0x06000A79  slot 4  no body
    public virtual sealed T get_Current();
    // 0x06000A7A  slot 7  no body
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x06000A7B  slot 65535  no body
    internal bool get_NotStartedOrEnded();
    // 0x06000A7C  slot 65535  no body
    internal void Reset();
    // 0x06000A7D  slot 8  no body
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000A7E  slot 65535  no body
    private static void .cctor();
    // 0x170001F1
    public T Current { get; set; }
    // 0x170001F2
    public T System.Collections.IEnumerator.Current { get; set; }
    // 0x170001F3
    public T NotStartedOrEnded { get; set; }
  }

  // token 0x020001C3
  private sealed class <>c__DisplayClass52_0
  {
    // 0x0400063E
    int index;
    // 0x0400063F
    int count;
    // 0x04000640
    T[] array;
    // 0x06000A7F  slot 65535  no body
    public void .ctor();
    // 0x06000A80  slot 65535  no body
    internal bool <CopyTo>b__0(Node<T> node);
  }

  // token 0x020001C4
  private sealed class <>c__DisplayClass53_0
  {
    // 0x04000641
    int index;
    // 0x06000A81  slot 65535  no body
    public void .ctor();
  }

  // token 0x020001C5
  private sealed class <>c__DisplayClass53_1
  {
    // 0x04000642
    object[] objects;
    // 0x04000643
    <T> CS$<>8__locals1;
    // 0x06000A82  slot 65535  no body
    public void .ctor();
    // 0x06000A83  slot 65535  no body
    internal bool <System.Collections.ICollection.CopyTo>b__0(Node<T> node);
  }

namespace System.Collections.Generic
{
  // token 0x020001BF
  public class SortedSet`1
  {
    // 0x0400062E
    Node<T> root;
    // 0x0400062F
    System.Collections.Generic.IComparer<T> comparer;
    // 0x04000630
    int count;
    // 0x04000631
    int version;
    // 0x04000632
    object _syncRoot;
    // 0x04000633
    System.Runtime.Serialization.SerializationInfo siInfo;
    // 0x06000A2F  slot 65535  no body
    public void .ctor();
    // 0x06000A30  slot 65535  no body
    public void .ctor(System.Collections.Generic.IComparer<T> comparer);
    // 0x06000A31  slot 65535  no body
    public void .ctor(System.Collections.Generic.IEnumerable<T> collection);
    // 0x06000A32  slot 65535  no body
    public void .ctor(System.Collections.Generic.IEnumerable<T> collection, System.Collections.Generic.IComparer<T> comparer);
    // 0x06000A33  slot 65535  no body
    protected void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x06000A34  slot 20  no body
    internal abstract bool InOrderTreeWalk(System.Collections.Generic.TreeWalkPredicate<T> action);
    // 0x06000A35  slot 17  no body
    public virtual sealed int get_Count();
    // 0x06000A36  slot 65535  no body
    public System.Collections.Generic.IComparer<T> get_Comparer();
    // 0x06000A37  slot 5  no body
    private virtual sealed bool System.Collections.Generic.ICollection<T>.get_IsReadOnly();
    // 0x06000A38  slot 16  no body
    private virtual sealed bool System.Collections.ICollection.get_IsSynchronized();
    // 0x06000A39  slot 15  no body
    private virtual sealed object System.Collections.ICollection.get_SyncRoot();
    // 0x06000A3A  slot 21  no body
    internal abstract void VersionCheck();
    // 0x06000A3B  slot 22  no body
    internal abstract bool IsWithinRange(T item);
    // 0x06000A3C  slot 23  no body
    public virtual sealed bool Add(T item);
    // 0x06000A3D  slot 6  no body
    private virtual sealed void System.Collections.Generic.ICollection<T>.Add(T item);
    // 0x06000A3E  slot 24  no body
    internal abstract bool AddIfNotPresent(T item);
    // 0x06000A3F  slot 10  no body
    public virtual sealed bool Remove(T item);
    // 0x06000A40  slot 25  no body
    internal abstract bool DoRemove(T item);
    // 0x06000A41  slot 26  no body
    public virtual void Clear();
    // 0x06000A42  slot 27  no body
    public virtual bool Contains(T item);
    // 0x06000A43  slot 9  no body
    public virtual sealed void CopyTo(T[] array, int index);
    // 0x06000A44  slot 65535  no body
    public void CopyTo(T[] array, int index, int count);
    // 0x06000A45  slot 13  no body
    private virtual sealed void System.Collections.ICollection.CopyTo(System.Array array, int index);
    // 0x06000A46  slot 65535  no body
    public Enumerator<T> GetEnumerator();
    // 0x06000A47  slot 11  no body
    private virtual sealed System.Collections.Generic.IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator();
    // 0x06000A48  slot 12  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x06000A49  slot 65535  no body
    private void InsertionBalance(Node<T> current, Node<T> parent, Node<T> grandParent, Node<T> greatGrandParent);
    // 0x06000A4A  slot 65535  no body
    private void ReplaceChildOrRoot(Node<T> parent, Node<T> child, Node<T> newChild);
    // 0x06000A4B  slot 65535  no body
    private void ReplaceNode(Node<T> match, Node<T> parentOfMatch, Node<T> successor, Node<T> parentOfSuccessor);
    // 0x06000A4C  slot 28  no body
    internal abstract Node<T> FindNode(T item);
    // 0x06000A4D  slot 65535  no body
    internal void UpdateVersion();
    // 0x06000A4E  slot 65535  no body
    private bool HasEqualComparer(System.Collections.Generic.SortedSet<T> other);
    // 0x06000A4F  slot 65535  no body
    private static Node<T> ConstructRootFromSortedArray(T[] arr, int startIndex, int endIndex, Node<T> redNode);
    // 0x06000A50  slot 18  no body
    private virtual sealed void System.Runtime.Serialization.ISerializable.GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x06000A51  slot 29  no body
    protected virtual void GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x06000A52  slot 19  no body
    private virtual sealed void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender);
    // 0x06000A53  slot 30  no body
    protected virtual void OnDeserialization(object sender);
    // 0x06000A54  slot 65535  no body
    private static int Log2(int value);
    // 0x170001E4
    public T Count { get; set; }
    // 0x170001E5
    public T Comparer { get; set; }
    // 0x170001E6
    public T System.Collections.Generic.ICollection<T>.IsReadOnly { get; set; }
    // 0x170001E7
    public T System.Collections.ICollection.IsSynchronized { get; set; }
    // 0x170001E8
    public T System.Collections.ICollection.SyncRoot { get; set; }
  }
}

namespace System.Collections.Generic
{
  // token 0x020001C6
  internal sealed enum NodeColor
  {
    // 0x04000644
    byte value__;
    // 0x04000645
    System.Collections.Generic.NodeColor Black;
    // 0x04000646
    System.Collections.Generic.NodeColor Red;
  }
}

namespace System.Collections.Generic
{
  // token 0x020001C7
  internal sealed class TreeWalkPredicate`1 : System.MulticastDelegate
  {
    // 0x06000A84  slot 65535  no body
    public void .ctor(object object, System.IntPtr method);
    // 0x06000A85  slot 13  no body
    public virtual bool Invoke(Node<T> node);
    // 0x06000A86  slot 14  no body
    public virtual System.IAsyncResult BeginInvoke(Node<T> node, System.AsyncCallback callback, object object);
    // 0x06000A87  slot 15  no body
    public virtual bool EndInvoke(System.IAsyncResult result);
  }
}

namespace System.Collections.Generic
{
  // token 0x020001C8
  internal sealed enum TreeRotation
  {
    // 0x04000647
    byte value__;
    // 0x04000648
    System.Collections.Generic.TreeRotation Left;
    // 0x04000649
    System.Collections.Generic.TreeRotation LeftRight;
    // 0x0400064A
    System.Collections.Generic.TreeRotation Right;
    // 0x0400064B
    System.Collections.Generic.TreeRotation RightLeft;
  }
}

  // token 0x020001CA
  public sealed struct Enumerator
  {
    // 0x04000651
    System.Collections.Generic.Stack<T> _stack;
    // 0x04000652
    int _version;
    // 0x04000653
    int _index;
    // 0x04000654
    T _currentElement;
    // 0x06000A98  slot 65535  no body
    internal void .ctor(System.Collections.Generic.Stack<T> stack);
    // 0x06000A99  slot 5  no body
    public virtual sealed void Dispose();
    // 0x06000A9A  slot 6  no body
    public virtual sealed bool MoveNext();
    // 0x06000A9B  slot 4  no body
    public virtual sealed T get_Current();
    // 0x06000A9C  slot 65535  no body
    private void ThrowEnumerationNotStartedOrEnded();
    // 0x06000A9D  slot 7  no body
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x06000A9E  slot 8  no body
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x170001F7
    public T Current { get; set; }
    // 0x170001F8
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace System.Collections.Generic
{
  // token 0x020001C9
  public class Stack`1
  {
    // 0x0400064C
    T[] _array;
    // 0x0400064D
    int _size;
    // 0x0400064E
    int _version;
    // 0x0400064F
    object _syncRoot;
    // 0x04000650
    int DefaultCapacity;
    // 0x06000A88  slot 65535  no body
    public void .ctor();
    // 0x06000A89  slot 65535  no body
    public void .ctor(int capacity);
    // 0x06000A8A  slot 10  no body
    public virtual sealed int get_Count();
    // 0x06000A8B  slot 9  no body
    private virtual sealed bool System.Collections.ICollection.get_IsSynchronized();
    // 0x06000A8C  slot 8  no body
    private virtual sealed object System.Collections.ICollection.get_SyncRoot();
    // 0x06000A8D  slot 65535  no body
    public void Clear();
    // 0x06000A8E  slot 65535  no body
    public bool Contains(T item);
    // 0x06000A8F  slot 6  no body
    private virtual sealed void System.Collections.ICollection.CopyTo(System.Array array, int arrayIndex);
    // 0x06000A90  slot 65535  no body
    public Enumerator<T> GetEnumerator();
    // 0x06000A91  slot 4  no body
    private virtual sealed System.Collections.Generic.IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator();
    // 0x06000A92  slot 5  no body
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x06000A93  slot 65535  no body
    public T Peek();
    // 0x06000A94  slot 65535  no body
    public T Pop();
    // 0x06000A95  slot 65535  no body
    public void Push(T item);
    // 0x06000A96  slot 65535  no body
    public T[] ToArray();
    // 0x06000A97  slot 65535  no body
    private void ThrowForEmptyStack();
    // 0x170001F4
    public T Count { get; set; }
    // 0x170001F5
    public T System.Collections.ICollection.IsSynchronized { get; set; }
    // 0x170001F6
    public T System.Collections.ICollection.SyncRoot { get; set; }
  }
}

namespace System.Collections.Generic
{
  // token 0x020001CB
  internal sealed class StackDebugView`1
  {
  }
}

namespace System.Collections.Generic
{
  // token 0x020001CC
  public interface ISet`1
  {
  }
}

namespace System.Net
{
  // token 0x020001CD
  internal sealed interface HttpStatusDescription
  {
    // 0x06000A9F  slot 65535  RVA 0x03C5DBD8
    internal static string Get(System.Net.HttpStatusCode code);
    // 0x06000AA0  slot 65535  RVA 0x03C566E8
    internal static string Get(int code);
  }
}

namespace System.Net
{
  // token 0x020001CE
  internal sealed class NetEventSource : System.Diagnostics.Tracing.EventSource
  {
    // 0x04000655
    System.Net.NetEventSource Log;
    // 0x06000AA1  slot 65535  RVA 0x030389C4
    public static void Enter(object thisOrContextObject, System.FormattableString formattableString, string memberName);
    // 0x06000AA2  slot 65535  RVA 0x03038F94
    private void Enter(string thisOrContextObject, string memberName, string parameters);
    // 0x06000AA3  slot 65535  RVA 0x03038F98
    public static void Exit(object thisOrContextObject, System.FormattableString formattableString, string memberName);
    // 0x06000AA4  slot 65535  RVA 0x0303906C
    private void Exit(string thisOrContextObject, string memberName, string result);
    // 0x06000AA5  slot 65535  RVA 0x03039070
    public static void Error(object thisOrContextObject, object message, string memberName);
    // 0x06000AA6  slot 65535  RVA 0x0303951C
    private void ErrorMessage(string thisOrContextObject, string memberName, string message);
    // 0x06000AA7  slot 65535  RVA 0x03038A98
    public static bool get_IsEnabled();
    // 0x06000AA8  slot 65535  RVA 0x03038B08
    public static string IdOf(object value);
    // 0x06000AA9  slot 65535  RVA 0x03039520
    public static int GetHashCode(object value);
    // 0x06000AAA  slot 65535  RVA 0x0303912C
    public static object Format(object value);
    // 0x06000AAB  slot 65535  RVA 0x03038C14
    private static string Format(System.FormattableString s);
    // 0x06000AAC  slot 65535  RVA 0x03039534
    public void .ctor();
    // 0x06000AAD  slot 65535  RVA 0x03039598
    private static void .cctor();
    // 0x170001F9
    public T IsEnabled { get; set; }
  }
}

namespace System.Net
{
  // token 0x020001CF
  public sealed enum SecurityProtocolType
  {
    // 0x04000656
    int value__;
    // 0x04000657
    System.Net.SecurityProtocolType SystemDefault;
    // 0x04000658
    System.Net.SecurityProtocolType Ssl3;
    // 0x04000659
    System.Net.SecurityProtocolType Tls;
    // 0x0400065A
    System.Net.SecurityProtocolType Tls11;
    // 0x0400065B
    System.Net.SecurityProtocolType Tls12;
  }
}

namespace System.Net
{
  // token 0x020001D0
  public sealed enum AuthenticationSchemes
  {
    // 0x0400065C
    int value__;
    // 0x0400065D
    System.Net.AuthenticationSchemes None;
    // 0x0400065E
    System.Net.AuthenticationSchemes Digest;
    // 0x0400065F
    System.Net.AuthenticationSchemes Negotiate;
    // 0x04000660
    System.Net.AuthenticationSchemes Ntlm;
    // 0x04000661
    System.Net.AuthenticationSchemes Basic;
    // 0x04000662
    System.Net.AuthenticationSchemes Anonymous;
    // 0x04000663
    System.Net.AuthenticationSchemes IntegratedWindowsAuthentication;
  }
}

namespace System.Net
{
  // token 0x020001D1
  public sealed class AuthenticationSchemeSelector : System.MulticastDelegate
  {
    // 0x06000AAE  slot 65535  RVA 0x038FEC68
    public void .ctor(object object, System.IntPtr method);
    // 0x06000AAF  slot 13  RVA 0x038FECC8
    public virtual System.Net.AuthenticationSchemes Invoke(System.Net.HttpListenerRequest httpRequest);
    // 0x06000AB0  slot 14  RVA 0x038FF048
    public virtual System.IAsyncResult BeginInvoke(System.Net.HttpListenerRequest httpRequest, System.AsyncCallback callback, object object);
    // 0x06000AB1  slot 15  RVA 0x038FF06C
    public virtual System.Net.AuthenticationSchemes EndInvoke(System.IAsyncResult result);
  }
}

namespace System.Net
{
  // token 0x020001D2
  public class Authorization
  {
    // 0x04000664
    string m_Message;
    // 0x04000665
    bool m_Complete;
    // 0x04000666
    string ModuleAuthenticationType;
    // 0x06000AB2  slot 65535  RVA 0x038FF098
    public void .ctor(string token);
    // 0x06000AB3  slot 65535  RVA 0x038FF124
    public void .ctor(string token, bool finished);
    // 0x06000AB4  slot 65535  RVA 0x038FF1B4
    public string get_Message();
    // 0x06000AB5  slot 65535  RVA 0x038FF1BC
    public bool get_Complete();
    // 0x170001FA
    public T Message { get; set; }
    // 0x170001FB
    public T Complete { get; set; }
  }
}

namespace System.Net
{
  // token 0x020001D3
  public class CredentialCache
  {
    // 0x06000AB6  slot 65535  RVA 0x032A5828
    public static System.Net.ICredentials get_DefaultCredentials();
    // 0x170001FC
    public T DefaultCredentials { get; set; }
  }
}

namespace System.Net
{
  // token 0x020001D4
  internal class SystemNetworkCredential : System.Net.NetworkCredential
  {
    // 0x04000667
    System.Net.SystemNetworkCredential defaultCredential;
    // 0x06000AB7  slot 65535  RVA 0x02FD6318
    private void .ctor();
    // 0x06000AB8  slot 65535  RVA 0x02FD6378
    private static void .cctor();
  }
}

namespace System.Net
{
  // token 0x020001D5
  public interface EndPoint
  {
    // 0x06000AB9  slot 4  RVA 0x032AEC00
    public virtual System.Net.Sockets.AddressFamily get_AddressFamily();
    // 0x06000ABA  slot 5  RVA 0x032AECB0
    public virtual System.Net.SocketAddress Serialize();
    // 0x06000ABB  slot 6  RVA 0x032AED60
    public virtual System.Net.EndPoint Create(System.Net.SocketAddress socketAddress);
    // 0x06000ABC  slot 65535  RVA 0x032AED8C
    protected void .ctor();
    // 0x170001FD
    public T AddressFamily { get; set; }
  }
}

namespace System.Net
{
  // token 0x020001D6
  public sealed enum FtpStatusCode
  {
    // 0x04000668
    int value__;
    // 0x04000669
    System.Net.FtpStatusCode Undefined;
    // 0x0400066A
    System.Net.FtpStatusCode RestartMarker;
    // 0x0400066B
    System.Net.FtpStatusCode ServiceTemporarilyNotAvailable;
    // 0x0400066C
    System.Net.FtpStatusCode DataAlreadyOpen;
    // 0x0400066D
    System.Net.FtpStatusCode OpeningData;
    // 0x0400066E
    System.Net.FtpStatusCode CommandOK;
    // 0x0400066F
    System.Net.FtpStatusCode CommandExtraneous;
    // 0x04000670
    System.Net.FtpStatusCode DirectoryStatus;
    // 0x04000671
    System.Net.FtpStatusCode FileStatus;
    // 0x04000672
    System.Net.FtpStatusCode SystemType;
    // 0x04000673
    System.Net.FtpStatusCode SendUserCommand;
    // 0x04000674
    System.Net.FtpStatusCode ClosingControl;
    // 0x04000675
    System.Net.FtpStatusCode ClosingData;
    // 0x04000676
    System.Net.FtpStatusCode EnteringPassive;
    // 0x04000677
    System.Net.FtpStatusCode LoggedInProceed;
    // 0x04000678
    System.Net.FtpStatusCode ServerWantsSecureSession;
    // 0x04000679
    System.Net.FtpStatusCode FileActionOK;
    // 0x0400067A
    System.Net.FtpStatusCode PathnameCreated;
    // 0x0400067B
    System.Net.FtpStatusCode SendPasswordCommand;
    // 0x0400067C
    System.Net.FtpStatusCode NeedLoginAccount;
    // 0x0400067D
    System.Net.FtpStatusCode FileCommandPending;
    // 0x0400067E
    System.Net.FtpStatusCode ServiceNotAvailable;
    // 0x0400067F
    System.Net.FtpStatusCode CantOpenData;
    // 0x04000680
    System.Net.FtpStatusCode ConnectionClosed;
    // 0x04000681
    System.Net.FtpStatusCode ActionNotTakenFileUnavailableOrBusy;
    // 0x04000682
    System.Net.FtpStatusCode ActionAbortedLocalProcessingError;
    // 0x04000683
    System.Net.FtpStatusCode ActionNotTakenInsufficientSpace;
    // 0x04000684
    System.Net.FtpStatusCode CommandSyntaxError;
    // 0x04000685
    System.Net.FtpStatusCode ArgumentSyntaxError;
    // 0x04000686
    System.Net.FtpStatusCode CommandNotImplemented;
    // 0x04000687
    System.Net.FtpStatusCode BadCommandSequence;
    // 0x04000688
    System.Net.FtpStatusCode NotLoggedIn;
    // 0x04000689
    System.Net.FtpStatusCode AccountNeeded;
    // 0x0400068A
    System.Net.FtpStatusCode ActionNotTakenFileUnavailable;
    // 0x0400068B
    System.Net.FtpStatusCode ActionAbortedUnknownPageType;
    // 0x0400068C
    System.Net.FtpStatusCode FileActionAborted;
    // 0x0400068D
    System.Net.FtpStatusCode ActionNotTakenFilenameNotAllowed;
  }
}

namespace System.Net
{
  // token 0x020001D7
  public class GlobalProxySelection
  {
    // 0x06000ABD  slot 65535  RVA 0x032B9B64
    public static System.Net.IWebProxy get_Select();
    // 0x06000ABE  slot 65535  RVA 0x032BF554
    public static System.Net.IWebProxy GetEmptyWebProxy();
    // 0x170001FE
    public T Select { get; set; }
  }
}

namespace System.Net
{
  // token 0x020001D8
  public class HttpListenerException : System.ComponentModel.Win32Exception
  {
    // 0x06000ABF  slot 65535  RVA 0x03C596E8
    public void .ctor();
    // 0x06000AC0  slot 65535  RVA 0x03C5978C
    public void .ctor(int errorCode, string message);
    // 0x06000AC1  slot 65535  RVA 0x03C59808
    protected void .ctor(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext);
  }
}

  // token 0x020001DA
  private sealed enum ParsingResult
  {
    // 0x0400069A
    int value__;
    // 0x0400069B
    ParsingResult Success;
    // 0x0400069C
    ParsingResult InvalidString;
    // 0x0400069D
    ParsingResult EncodingError;
  }

  // token 0x020001DB
  private sealed enum EncodingType
  {
    // 0x0400069E
    int value__;
    // 0x0400069F
    EncodingType Primary;
    // 0x040006A0
    EncodingType Secondary;
  }

namespace System.Net
{
  // token 0x020001D9
  internal sealed class HttpListenerRequestUriBuilder
  {
    // 0x0400068E
    bool useCookedRequestUrl;
    // 0x0400068F
    System.Text.Encoding utf8Encoding;
    // 0x04000690
    System.Text.Encoding ansiEncoding;
    // 0x04000691
    string rawUri;
    // 0x04000692
    string cookedUriScheme;
    // 0x04000693
    string cookedUriHost;
    // 0x04000694
    string cookedUriPath;
    // 0x04000695
    string cookedUriQuery;
    // 0x04000696
    System.Text.StringBuilder requestUriString;
    // 0x04000697
    System.Collections.Generic.List<byte> rawOctets;
    // 0x04000698
    string rawPath;
    // 0x04000699
    System.Uri requestUri;
    // 0x06000AC2  slot 65535  RVA 0x03C5A664
    private static void .cctor();
    // 0x06000AC3  slot 65535  RVA 0x03C5A7E0
    private void .ctor(string rawUri, string cookedUriScheme, string cookedUriHost, string cookedUriPath, string cookedUriQuery);
    // 0x06000AC4  slot 65535  RVA 0x03C5A3A4
    public static System.Uri GetRequestUri(string rawUri, string cookedUriScheme, string cookedUriHost, string cookedUriPath, string cookedUriQuery);
    // 0x06000AC5  slot 65535  RVA 0x03C5A938
    private System.Uri Build();
    // 0x06000AC6  slot 65535  RVA 0x03C5AA58
    private void BuildRequestUriUsingCookedPath();
    // 0x06000AC7  slot 65535  RVA 0x03C5AD0C
    private void BuildRequestUriUsingRawPath();
    // 0x06000AC8  slot 65535  RVA 0x03C5B280
    private static System.Text.Encoding GetEncoding(EncodingType type);
    // 0x06000AC9  slot 65535  RVA 0x03C5B314
    private ParsingResult BuildRequestUriUsingRawPath(System.Text.Encoding encoding);
    // 0x06000ACA  slot 65535  RVA 0x03C5B594
    private ParsingResult ParseRawPath(System.Text.Encoding encoding);
    // 0x06000ACB  slot 65535  RVA 0x03C5BAF4
    private bool AppendUnicodeCodePointValuePercentEncoded(string codePoint);
    // 0x06000ACC  slot 65535  RVA 0x03C5BE4C
    private bool AddPercentEncodedOctetToRawOctetsList(System.Text.Encoding encoding, string escapedCharacter);
    // 0x06000ACD  slot 65535  RVA 0x03C5B6E8
    private bool EmptyDecodeAndAppendRawOctetsList(System.Text.Encoding encoding);
    // 0x06000ACE  slot 65535  RVA 0x03C5BF84
    private static void AppendOctetsPercentEncoded(System.Text.StringBuilder target, System.Collections.Generic.IEnumerable<byte> octets);
    // 0x06000ACF  slot 65535  RVA 0x03C5C2D4
    private static string GetOctetsAsString(System.Collections.Generic.IEnumerable<byte> octets);
    // 0x06000AD0  slot 65535  RVA 0x03C5B104
    private static string GetPath(string uriString);
    // 0x06000AD1  slot 65535  RVA 0x03C5A8B8
    private static string AddSlashToAsteriskOnlyPath(string path);
    // 0x06000AD2  slot 65535  RVA 0x03C5B0CC
    private void LogWarning(string methodName, string message, object[] args);
  }
}

namespace System.Net
{
  // token 0x020001DC
  public sealed enum HttpRequestHeader
  {
    // 0x040006A1
    int value__;
    // 0x040006A2
    System.Net.HttpRequestHeader CacheControl;
    // 0x040006A3
    System.Net.HttpRequestHeader Connection;
    // 0x040006A4
    System.Net.HttpRequestHeader Date;
    // 0x040006A5
    System.Net.HttpRequestHeader KeepAlive;
    // 0x040006A6
    System.Net.HttpRequestHeader Pragma;
    // 0x040006A7
    System.Net.HttpRequestHeader Trailer;
    // 0x040006A8
    System.Net.HttpRequestHeader TransferEncoding;
    // 0x040006A9
    System.Net.HttpRequestHeader Upgrade;
    // 0x040006AA
    System.Net.HttpRequestHeader Via;
    // 0x040006AB
    System.Net.HttpRequestHeader Warning;
    // 0x040006AC
    System.Net.HttpRequestHeader Allow;
    // 0x040006AD
    System.Net.HttpRequestHeader ContentLength;
    // 0x040006AE
    System.Net.HttpRequestHeader ContentType;
    // 0x040006AF
    System.Net.HttpRequestHeader ContentEncoding;
    // 0x040006B0
    System.Net.HttpRequestHeader ContentLanguage;
    // 0x040006B1
    System.Net.HttpRequestHeader ContentLocation;
    // 0x040006B2
    System.Net.HttpRequestHeader ContentMd5;
    // 0x040006B3
    System.Net.HttpRequestHeader ContentRange;
    // 0x040006B4
    System.Net.HttpRequestHeader Expires;
    // 0x040006B5
    System.Net.HttpRequestHeader LastModified;
    // 0x040006B6
    System.Net.HttpRequestHeader Accept;
    // 0x040006B7
    System.Net.HttpRequestHeader AcceptCharset;
    // 0x040006B8
    System.Net.HttpRequestHeader AcceptEncoding;
    // 0x040006B9
    System.Net.HttpRequestHeader AcceptLanguage;
    // 0x040006BA
    System.Net.HttpRequestHeader Authorization;
    // 0x040006BB
    System.Net.HttpRequestHeader Cookie;
    // 0x040006BC
    System.Net.HttpRequestHeader Expect;
    // 0x040006BD
    System.Net.HttpRequestHeader From;
    // 0x040006BE
    System.Net.HttpRequestHeader Host;
    // 0x040006BF
    System.Net.HttpRequestHeader IfMatch;
    // 0x040006C0
    System.Net.HttpRequestHeader IfModifiedSince;
    // 0x040006C1
    System.Net.HttpRequestHeader IfNoneMatch;
    // 0x040006C2
    System.Net.HttpRequestHeader IfRange;
    // 0x040006C3
    System.Net.HttpRequestHeader IfUnmodifiedSince;
    // 0x040006C4
    System.Net.HttpRequestHeader MaxForwards;
    // 0x040006C5
    System.Net.HttpRequestHeader ProxyAuthorization;
    // 0x040006C6
    System.Net.HttpRequestHeader Referer;
    // 0x040006C7
    System.Net.HttpRequestHeader Range;
    // 0x040006C8
    System.Net.HttpRequestHeader Te;
    // 0x040006C9
    System.Net.HttpRequestHeader Translate;
    // 0x040006CA
    System.Net.HttpRequestHeader UserAgent;
  }
}

namespace System.Net
{
  // token 0x020001DD
  public sealed enum HttpStatusCode
  {
    // 0x040006CB
    int value__;
    // 0x040006CC
    System.Net.HttpStatusCode Continue;
    // 0x040006CD
    System.Net.HttpStatusCode SwitchingProtocols;
    // 0x040006CE
    System.Net.HttpStatusCode OK;
    // 0x040006CF
    System.Net.HttpStatusCode Created;
    // 0x040006D0
    System.Net.HttpStatusCode Accepted;
    // 0x040006D1
    System.Net.HttpStatusCode NonAuthoritativeInformation;
    // 0x040006D2
    System.Net.HttpStatusCode NoContent;
    // 0x040006D3
    System.Net.HttpStatusCode ResetContent;
    // 0x040006D4
    System.Net.HttpStatusCode PartialContent;
    // 0x040006D5
    System.Net.HttpStatusCode MultipleChoices;
    // 0x040006D6
    System.Net.HttpStatusCode Ambiguous;
    // 0x040006D7
    System.Net.HttpStatusCode MovedPermanently;
    // 0x040006D8
    System.Net.HttpStatusCode Moved;
    // 0x040006D9
    System.Net.HttpStatusCode Found;
    // 0x040006DA
    System.Net.HttpStatusCode Redirect;
    // 0x040006DB
    System.Net.HttpStatusCode SeeOther;
    // 0x040006DC
    System.Net.HttpStatusCode RedirectMethod;
    // 0x040006DD
    System.Net.HttpStatusCode NotModified;
    // 0x040006DE
    System.Net.HttpStatusCode UseProxy;
    // 0x040006DF
    System.Net.HttpStatusCode Unused;
    // 0x040006E0
    System.Net.HttpStatusCode TemporaryRedirect;
    // 0x040006E1
    System.Net.HttpStatusCode RedirectKeepVerb;
    // 0x040006E2
    System.Net.HttpStatusCode BadRequest;
    // 0x040006E3
    System.Net.HttpStatusCode Unauthorized;
    // 0x040006E4
    System.Net.HttpStatusCode PaymentRequired;
    // 0x040006E5
    System.Net.HttpStatusCode Forbidden;
    // 0x040006E6
    System.Net.HttpStatusCode NotFound;
    // 0x040006E7
    System.Net.HttpStatusCode MethodNotAllowed;
    // 0x040006E8
    System.Net.HttpStatusCode NotAcceptable;
    // 0x040006E9
    System.Net.HttpStatusCode ProxyAuthenticationRequired;
    // 0x040006EA
    System.Net.HttpStatusCode RequestTimeout;
    // 0x040006EB
    System.Net.HttpStatusCode Conflict;
    // 0x040006EC
    System.Net.HttpStatusCode Gone;
    // 0x040006ED
    System.Net.HttpStatusCode LengthRequired;
    // 0x040006EE
    System.Net.HttpStatusCode PreconditionFailed;
    // 0x040006EF
    System.Net.HttpStatusCode RequestEntityTooLarge;
    // 0x040006F0
    System.Net.HttpStatusCode RequestUriTooLong;
    // 0x040006F1
    System.Net.HttpStatusCode UnsupportedMediaType;
    // 0x040006F2
    System.Net.HttpStatusCode RequestedRangeNotSatisfiable;
    // 0x040006F3
    System.Net.HttpStatusCode ExpectationFailed;
    // 0x040006F4
    System.Net.HttpStatusCode UpgradeRequired;
    // 0x040006F5
    System.Net.HttpStatusCode InternalServerError;
    // 0x040006F6
    System.Net.HttpStatusCode NotImplemented;
    // 0x040006F7
    System.Net.HttpStatusCode BadGateway;
    // 0x040006F8
    System.Net.HttpStatusCode ServiceUnavailable;
    // 0x040006F9
    System.Net.HttpStatusCode GatewayTimeout;
    // 0x040006FA
    System.Net.HttpStatusCode HttpVersionNotSupported;
  }
}

namespace System.Net
{
  // token 0x020001DE
  public class HttpVersion
  {
    // 0x040006FB
    System.Version Version10;
    // 0x040006FC
    System.Version Version11;
    // 0x06000AD3  slot 65535  RVA 0x03C5DF4C
    private static void .cctor();
  }
}

namespace System.Net
{
  // token 0x020001DF
  public interface IAuthenticationModule
  {
    // 0x06000AD4  slot 0  no body
    public virtual System.Net.Authorization Authenticate(string challenge, System.Net.WebRequest request, System.Net.ICredentials credentials);
    // 0x06000AD5  slot 1  no body
    public virtual System.Net.Authorization PreAuthenticate(System.Net.WebRequest request, System.Net.ICredentials credentials);
    // 0x06000AD6  slot 2  no body
    public virtual string get_AuthenticationType();
    // 0x170001FF
    public T AuthenticationType { get; set; }
  }
}

namespace System.Net
{
  // token 0x020001E0
  public interface ICertificatePolicy
  {
    // 0x06000AD7  slot 0  no body
    public virtual bool CheckValidationResult(System.Net.ServicePoint srvPoint, System.Security.Cryptography.X509Certificates.X509Certificate certificate, System.Net.WebRequest request, int certificateProblem);
  }
}

namespace System.Net
{
  // token 0x020001E1
  public interface ICredentials
  {
    // 0x06000AD8  slot 0  no body
    public virtual System.Net.NetworkCredential GetCredential(System.Uri uri, string authType);
  }
}

namespace System.Net
{
  // token 0x020001E2
  public class IPAddress
  {
    // 0x040006FD
    System.Net.IPAddress Any;
    // 0x040006FE
    System.Net.IPAddress Loopback;
    // 0x040006FF
    System.Net.IPAddress Broadcast;
    // 0x04000700
    System.Net.IPAddress None;
    // 0x04000701
    long LoopbackMask;
    // 0x04000702
    long m_Address;
    // 0x04000703
    string m_ToString;
    // 0x04000704
    System.Net.IPAddress IPv6Any;
    // 0x04000705
    System.Net.IPAddress IPv6Loopback;
    // 0x04000706
    System.Net.IPAddress IPv6None;
    // 0x04000707
    System.Net.Sockets.AddressFamily m_Family;
    // 0x04000708
    ushort[] m_Numbers;
    // 0x04000709
    long m_ScopeId;
    // 0x0400070A
    int m_HashCode;
    // 0x0400070B
    int IPv4AddressBytes;
    // 0x0400070C
    int IPv6AddressBytes;
    // 0x0400070D
    int NumberOfLabels;
    // 0x06000AD9  slot 65535  RVA 0x03C63E30
    public void .ctor(long newAddress);
    // 0x06000ADA  slot 65535  RVA 0x03C63EF8
    public void .ctor(byte[] address, long scopeid);
    // 0x06000ADB  slot 65535  RVA 0x03C640E8
    private void .ctor(ushort[] address, uint scopeid);
    // 0x06000ADC  slot 65535  RVA 0x03C64170
    public void .ctor(byte[] address);
    // 0x06000ADD  slot 65535  RVA 0x03C64360
    internal void .ctor(int newAddress);
    // 0x06000ADE  slot 65535  RVA 0x03C643DC
    public static bool TryParse(string ipString, System.Net.IPAddress address);
    // 0x06000ADF  slot 65535  RVA 0x03C647CC
    public static System.Net.IPAddress Parse(string ipString);
    // 0x06000AE0  slot 65535  RVA 0x03C64460
    private static System.Net.IPAddress InternalParse(string ipString, bool tryParse);
    // 0x06000AE1  slot 65535  RVA 0x03C65068
    public byte[] GetAddressBytes();
    // 0x06000AE2  slot 65535  RVA 0x03C651AC
    public System.Net.Sockets.AddressFamily get_AddressFamily();
    // 0x06000AE3  slot 65535  RVA 0x03C651B4
    public long get_ScopeId();
    // 0x06000AE4  slot 3  RVA 0x03C6520C
    public virtual string ToString();
    // 0x06000AE5  slot 65535  RVA 0x03C65700
    public static bool IsLoopback(System.Net.IPAddress address);
    // 0x06000AE6  slot 65535  RVA 0x03C65818
    internal bool get_IsBroadcast();
    // 0x06000AE7  slot 65535  RVA 0x03C658AC
    public bool get_IsIPv6Multicast();
    // 0x06000AE8  slot 65535  RVA 0x03C658FC
    internal bool Equals(object comparandObj, bool compareScopeId);
    // 0x06000AE9  slot 0  RVA 0x03C65A38
    public virtual bool Equals(object comparand);
    // 0x06000AEA  slot 2  RVA 0x03C65A40
    public virtual int GetHashCode();
    // 0x06000AEB  slot 65535  RVA 0x03C65B34
    public System.Net.IPAddress MapToIPv6();
    // 0x06000AEC  slot 65535  RVA 0x03C65C20
    private static void .cctor();
    // 0x17000200
    public T AddressFamily { get; set; }
    // 0x17000201
    public T ScopeId { get; set; }
    // 0x17000202
    public ArrayType IsBroadcast { get; set; }
    // 0x17000203
    public FieldType IsIPv6Multicast { get; set; }
  }
}

namespace System.Net
{
  // token 0x020001E3
  public class IPEndPoint : System.Net.EndPoint
  {
    // 0x0400070E
    int MinPort;
    // 0x0400070F
    int MaxPort;
    // 0x04000710
    System.Net.IPAddress m_Address;
    // 0x04000711
    int m_Port;
    // 0x04000712
    int AnyPort;
    // 0x04000713
    System.Net.IPEndPoint Any;
    // 0x04000714
    System.Net.IPEndPoint IPv6Any;
    // 0x06000AED  slot 4  RVA 0x03C65DBC
    public virtual System.Net.Sockets.AddressFamily get_AddressFamily();
    // 0x06000AEE  slot 65535  RVA 0x03C65DD8
    public void .ctor(System.Net.IPAddress address, int port);
    // 0x06000AEF  slot 65535  RVA 0x03C65EE8
    public System.Net.IPAddress get_Address();
    // 0x06000AF0  slot 65535  RVA 0x03C65EF0
    public int get_Port();
    // 0x06000AF1  slot 3  RVA 0x03C65EF8
    public virtual string ToString();
    // 0x06000AF2  slot 5  RVA 0x03C65FBC
    public virtual System.Net.SocketAddress Serialize();
    // 0x06000AF3  slot 6  RVA 0x03C66030
    public virtual System.Net.EndPoint Create(System.Net.SocketAddress socketAddress);
    // 0x06000AF4  slot 0  RVA 0x03C6633C
    public virtual bool Equals(object comparand);
    // 0x06000AF5  slot 2  RVA 0x03C66428
    public virtual int GetHashCode();
    // 0x06000AF6  slot 65535  RVA 0x03C66464
    private static void .cctor();
    // 0x17000204
    public T AddressFamily { get; set; }
    // 0x17000205
    public T Address { get; set; }
    // 0x17000206
    public T Port { get; set; }
  }
}

namespace System.Net
{
  // token 0x020001E4
  public class IPHostEntry
  {
    // 0x04000715
    string hostName;
    // 0x04000716
    string[] aliases;
    // 0x04000717
    System.Net.IPAddress[] addressList;
    // 0x04000718
    bool isTrustedHost;
    // 0x06000AF7  slot 65535  RVA 0x03C66660
    public string get_HostName();
    // 0x06000AF8  slot 65535  RVA 0x03C66668
    public void set_HostName(string value);
    // 0x06000AF9  slot 65535  RVA 0x03C66670
    public void set_Aliases(string[] value);
    // 0x06000AFA  slot 65535  RVA 0x03C66678
    public System.Net.IPAddress[] get_AddressList();
    // 0x06000AFB  slot 65535  RVA 0x03C66680
    public void set_AddressList(System.Net.IPAddress[] value);
    // 0x06000AFC  slot 65535  RVA 0x03C66688
    public void .ctor();
    // 0x17000207
    public T HostName { get; set; }
    // 0x17000208
    public void Aliases { get; set; }
    // 0x17000209
    public T AddressList { get; set; }
  }
}

namespace System.Net
{
  // token 0x020001E5
  public interface IWebRequestCreate
  {
    // 0x06000AFD  slot 0  no body
    public virtual System.Net.WebRequest Create(System.Uri uri);
  }
}

namespace System.Net
{
  // token 0x020001E6
  internal class InternalException : System.SystemException
  {
    // 0x06000AFE  slot 65535  RVA 0x03024A3C
    internal void .ctor();
  }
}

namespace System.Net
{
  // token 0x020001E7
  internal sealed interface NclUtilities
  {
    // 0x04000719
    System.Net.IPAddress[] _LocalAddresses;
    // 0x0400071A
    object _LocalAddressesLock;
    // 0x0400071B
    string _LocalDomainName;
    // 0x06000AFF  slot 65535  RVA 0x0303837C
    internal static bool IsAddressLocal(System.Net.IPAddress ipAddress);
    // 0x06000B00  slot 65535  RVA 0x03038908
    private static System.Net.IPHostEntry GetLocalHost();
    // 0x06000B01  slot 65535  RVA 0x03038414
    internal static System.Net.IPAddress[] get_LocalAddresses();
    // 0x06000B02  slot 65535  RVA 0x03038924
    private static object get_LocalAddressesLock();
    // 0x1700020A
    public T LocalAddresses { get; set; }
    // 0x1700020B
    public T LocalAddressesLock { get; set; }
  }
}

namespace System.Net
{
  // token 0x020001E8
  internal sealed interface ValidationHelper
  {
    // 0x0400071C
    string[] EmptyArray;
    // 0x0400071D
    char[] InvalidMethodChars;
    // 0x0400071E
    char[] InvalidParamChars;
    // 0x06000B03  slot 65535  RVA 0x027E71E0
    public static string MakeStringNull(string stringValue);
    // 0x06000B04  slot 65535  RVA 0x027E71F4
    public static bool IsBlankString(string stringValue);
    // 0x06000B05  slot 65535  RVA 0x027E7210
    public static bool ValidateTcpPort(int port);
    // 0x06000B06  slot 65535  RVA 0x027E721C
    private static void .cctor();
  }
}

namespace System.Net
{
  // token 0x020001E9
  internal sealed interface ExceptionHelper
  {
    // 0x06000B07  slot 65535  RVA 0x032AECDC
    internal static System.NotImplementedException get_MethodNotImplementedException();
    // 0x06000B08  slot 65535  RVA 0x032AEC2C
    internal static System.NotImplementedException get_PropertyNotImplementedException();
    // 0x06000B09  slot 65535  RVA 0x032B4910
    internal static System.NotSupportedException get_PropertyNotSupportedException();
    // 0x06000B0A  slot 65535  RVA 0x032B4994
    internal static System.Net.WebException get_RequestAbortedException();
    // 0x1700020C
    public T MethodNotImplementedException { get; set; }
    // 0x1700020D
    public T PropertyNotImplementedException { get; set; }
    // 0x1700020E
    public T PropertyNotSupportedException { get; set; }
    // 0x1700020F
    public T RequestAbortedException { get; set; }
  }
}

namespace System.Net
{
  // token 0x020001EA
  internal class WebRequestPrefixElement
  {
    // 0x0400071F
    string Prefix;
    // 0x04000720
    System.Net.IWebRequestCreate creator;
    // 0x04000721
    System.Type creatorType;
    // 0x06000B0B  slot 65535  RVA 0x027EFFE0
    public System.Net.IWebRequestCreate get_Creator();
    // 0x06000B0C  slot 65535  RVA 0x027F1204
    public void set_Creator(System.Net.IWebRequestCreate value);
    // 0x06000B0D  slot 65535  RVA 0x027F05B4
    public void .ctor(string P, System.Net.IWebRequestCreate C);
    // 0x17000210
    public T Creator { get; set; }
  }
}

namespace System.Net
{
  // token 0x020001EB
  public sealed class HttpContinueDelegate : System.MulticastDelegate
  {
    // 0x06000B0E  slot 65535  RVA 0x03C57334
    public void .ctor(object object, System.IntPtr method);
    // 0x06000B0F  slot 13  RVA 0x03C57394
    public virtual void Invoke(int StatusCode, System.Net.WebHeaderCollection httpHeaders);
    // 0x06000B10  slot 14  RVA 0x03C575D4
    public virtual System.IAsyncResult BeginInvoke(int StatusCode, System.Net.WebHeaderCollection httpHeaders, System.AsyncCallback callback, object object);
    // 0x06000B11  slot 15  RVA 0x03C57668
    public virtual void EndInvoke(System.IAsyncResult result);
  }
}

namespace System.Net
{
  // token 0x020001EC
  public class NetworkCredential
  {
    // 0x04000722
    string m_domain;
    // 0x04000723
    string m_userName;
    // 0x04000724
    System.Security.SecureString m_password;
    // 0x06000B12  slot 65535  RVA 0x03039770
    public void .ctor(string userName, string password);
    // 0x06000B13  slot 65535  RVA 0x030397DC
    public void .ctor(string userName, string password, string domain);
    // 0x06000B14  slot 65535  RVA 0x030399B8
    public string get_UserName();
    // 0x06000B15  slot 65535  RVA 0x030398B4
    public void set_UserName(string value);
    // 0x06000B16  slot 65535  RVA 0x030399C0
    public string get_Password();
    // 0x06000B17  slot 65535  RVA 0x03039920
    public void set_Password(string value);
    // 0x06000B18  slot 65535  RVA 0x030399D8
    public string get_Domain();
    // 0x06000B19  slot 65535  RVA 0x0303994C
    public void set_Domain(string value);
    // 0x06000B1A  slot 65535  RVA 0x030399E0
    internal string InternalGetUserName();
    // 0x06000B1B  slot 65535  RVA 0x030399CC
    internal string InternalGetPassword();
    // 0x06000B1C  slot 65535  RVA 0x030399E8
    internal string InternalGetDomain();
    // 0x06000B1D  slot 4  RVA 0x030399F0
    public virtual sealed System.Net.NetworkCredential GetCredential(System.Uri uri, string authType);
    // 0x17000211
    public T UserName { get; set; }
    // 0x17000212
    public T Password { get; set; }
    // 0x17000213
    public T Domain { get; set; }
  }
}

namespace System.Net
{
  // token 0x020001ED
  public class ProtocolViolationException : System.InvalidOperationException
  {
    // 0x06000B1E  slot 65535  RVA 0x03A1B90C
    public void .ctor();
    // 0x06000B1F  slot 65535  RVA 0x03A1B914
    public void .ctor(string message);
    // 0x06000B20  slot 65535  RVA 0x03A1B91C
    protected void .ctor(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext);
    // 0x06000B21  slot 4  RVA 0x03A1B924
    private virtual sealed void System.Runtime.Serialization.ISerializable.GetObjectData(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext);
    // 0x06000B22  slot 12  RVA 0x03A1B92C
    public virtual void GetObjectData(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext);
  }
}

namespace System.Net
{
  // token 0x020001EE
  public class SocketAddress
  {
    // 0x04000725
    int m_Size;
    // 0x04000726
    byte[] m_Buffer;
    // 0x04000727
    bool m_changed;
    // 0x04000728
    int m_hash;
    // 0x06000B23  slot 65535  RVA 0x02FD1D70
    public System.Net.Sockets.AddressFamily get_Family();
    // 0x06000B24  slot 65535  RVA 0x02FD1DB4
    public int get_Size();
    // 0x06000B25  slot 65535  RVA 0x02FD1DBC
    public byte get_Item(int offset);
    // 0x06000B26  slot 65535  RVA 0x02FD1E44
    public void .ctor(System.Net.Sockets.AddressFamily family, int size);
    // 0x06000B27  slot 65535  RVA 0x02FD1F6C
    internal void .ctor(System.Net.IPAddress ipAddress);
    // 0x06000B28  slot 65535  RVA 0x02FD21C0
    internal void .ctor(System.Net.IPAddress ipaddress, int port);
    // 0x06000B29  slot 65535  RVA 0x02FD2228
    internal System.Net.IPAddress GetIPAddress();
    // 0x06000B2A  slot 65535  RVA 0x02FD2420
    internal System.Net.IPEndPoint GetIPEndPoint();
    // 0x06000B2B  slot 0  RVA 0x02FD24D0
    public virtual bool Equals(object comparand);
    // 0x06000B2C  slot 2  RVA 0x02FD25C0
    public virtual int GetHashCode();
    // 0x06000B2D  slot 3  RVA 0x02FD270C
    public virtual string ToString();
    // 0x17000214
    public T Family { get; set; }
    // 0x17000215
    public T Size { get; set; }
    // 0x17000216
    public T Item { get; set; }
  }
}

namespace System.Net
{
  // token 0x020001EF
  public class WebException : System.InvalidOperationException
  {
    // 0x04000729
    System.Net.WebExceptionStatus m_Status;
    // 0x0400072A
    System.Net.WebResponse m_Response;
    // 0x0400072B
    System.Net.WebExceptionInternalStatus m_InternalStatus;
    // 0x06000B2E  slot 65535  RVA 0x027EA6C4
    public void .ctor();
    // 0x06000B2F  slot 65535  RVA 0x027EA6D4
    public void .ctor(string message);
    // 0x06000B30  slot 65535  RVA 0x027EA6E8
    public void .ctor(string message, System.Exception innerException);
    // 0x06000B31  slot 65535  RVA 0x027E7F3C
    public void .ctor(string message, System.Net.WebExceptionStatus status);
    // 0x06000B32  slot 65535  RVA 0x027E7F50
    internal void .ctor(string message, System.Net.WebExceptionStatus status, System.Net.WebExceptionInternalStatus internalStatus, System.Exception innerException);
    // 0x06000B33  slot 65535  RVA 0x027EA6F8
    public void .ctor(string message, System.Exception innerException, System.Net.WebExceptionStatus status, System.Net.WebResponse response);
    // 0x06000B34  slot 65535  RVA 0x027EA724
    internal void .ctor(string message, string data, System.Exception innerException, System.Net.WebExceptionStatus status, System.Net.WebResponse response);
    // 0x06000B35  slot 65535  RVA 0x027EA70C
    internal void .ctor(string message, System.Exception innerException, System.Net.WebExceptionStatus status, System.Net.WebResponse response, System.Net.WebExceptionInternalStatus internalStatus);
    // 0x06000B36  slot 65535  RVA 0x027EA810
    internal void .ctor(string message, string data, System.Exception innerException, System.Net.WebExceptionStatus status, System.Net.WebResponse response, System.Net.WebExceptionInternalStatus internalStatus);
    // 0x06000B37  slot 65535  RVA 0x027EA904
    protected void .ctor(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext);
    // 0x06000B38  slot 4  RVA 0x027EA914
    private virtual sealed void System.Runtime.Serialization.ISerializable.GetObjectData(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext);
    // 0x06000B39  slot 12  RVA 0x027EA920
    public virtual void GetObjectData(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext);
    // 0x06000B3A  slot 65535  RVA 0x027EA928
    public System.Net.WebExceptionStatus get_Status();
    // 0x17000217
    public TProcessor Status { get; set; }
  }
}

namespace System.Net
{
  // token 0x020001F0
  internal sealed enum WebExceptionInternalStatus
  {
    // 0x0400072C
    int value__;
    // 0x0400072D
    System.Net.WebExceptionInternalStatus RequestFatal;
    // 0x0400072E
    System.Net.WebExceptionInternalStatus ServicePointFatal;
    // 0x0400072F
    System.Net.WebExceptionInternalStatus Recoverable;
    // 0x04000730
    System.Net.WebExceptionInternalStatus Isolated;
  }
}

namespace System.Net
{
  // token 0x020001F1
  public sealed enum WebExceptionStatus
  {
    // 0x04000731
    int value__;
    // 0x04000732
    System.Net.WebExceptionStatus Success;
    // 0x04000733
    System.Net.WebExceptionStatus NameResolutionFailure;
    // 0x04000734
    System.Net.WebExceptionStatus ConnectFailure;
    // 0x04000735
    System.Net.WebExceptionStatus ReceiveFailure;
    // 0x04000736
    System.Net.WebExceptionStatus SendFailure;
    // 0x04000737
    System.Net.WebExceptionStatus PipelineFailure;
    // 0x04000738
    System.Net.WebExceptionStatus RequestCanceled;
    // 0x04000739
    System.Net.WebExceptionStatus ProtocolError;
    // 0x0400073A
    System.Net.WebExceptionStatus ConnectionClosed;
    // 0x0400073B
    System.Net.WebExceptionStatus TrustFailure;
    // 0x0400073C
    System.Net.WebExceptionStatus SecureChannelFailure;
    // 0x0400073D
    System.Net.WebExceptionStatus ServerProtocolViolation;
    // 0x0400073E
    System.Net.WebExceptionStatus KeepAliveFailure;
    // 0x0400073F
    System.Net.WebExceptionStatus Pending;
    // 0x04000740
    System.Net.WebExceptionStatus Timeout;
    // 0x04000741
    System.Net.WebExceptionStatus ProxyNameResolutionFailure;
    // 0x04000742
    System.Net.WebExceptionStatus UnknownError;
    // 0x04000743
    System.Net.WebExceptionStatus MessageLengthLimitExceeded;
    // 0x04000744
    System.Net.WebExceptionStatus CacheEntryNotFound;
    // 0x04000745
    System.Net.WebExceptionStatus RequestProhibitedByCachePolicy;
    // 0x04000746
    System.Net.WebExceptionStatus RequestProhibitedByProxy;
  }
}

namespace System.Net
{
  // token 0x020001F2
  internal sealed interface WebExceptionMapping
  {
    // 0x04000747
    string[] s_Mapping;
    // 0x06000B3B  slot 65535  RVA 0x027EA930
    internal static string GetWebStatusString(System.Net.WebExceptionStatus status);
    // 0x06000B3C  slot 65535  RVA 0x027EAB00
    private static void .cctor();
  }
}

namespace System.Net
{
  // token 0x020001F3
  internal sealed enum WebHeaderCollectionType
  {
    // 0x04000748
    ushort value__;
    // 0x04000749
    System.Net.WebHeaderCollectionType Unknown;
    // 0x0400074A
    System.Net.WebHeaderCollectionType WebRequest;
    // 0x0400074B
    System.Net.WebHeaderCollectionType WebResponse;
    // 0x0400074C
    System.Net.WebHeaderCollectionType HttpWebRequest;
    // 0x0400074D
    System.Net.WebHeaderCollectionType HttpWebResponse;
    // 0x0400074E
    System.Net.WebHeaderCollectionType HttpListenerRequest;
    // 0x0400074F
    System.Net.WebHeaderCollectionType HttpListenerResponse;
    // 0x04000750
    System.Net.WebHeaderCollectionType FtpWebRequest;
    // 0x04000751
    System.Net.WebHeaderCollectionType FtpWebResponse;
    // 0x04000752
    System.Net.WebHeaderCollectionType FileWebRequest;
    // 0x04000753
    System.Net.WebHeaderCollectionType FileWebResponse;
  }
}

  // token 0x020001F5
  private sealed enum RfcChar
  {
    // 0x0400075D
    byte value__;
    // 0x0400075E
    RfcChar High;
    // 0x0400075F
    RfcChar Reg;
    // 0x04000760
    RfcChar Ctl;
    // 0x04000761
    RfcChar CR;
    // 0x04000762
    RfcChar LF;
    // 0x04000763
    RfcChar WS;
    // 0x04000764
    RfcChar Colon;
    // 0x04000765
    RfcChar Delim;
  }

namespace System.Net
{
  // token 0x020001F4
  public class WebHeaderCollection : System.Collections.Specialized.NameValueCollection
  {
    // 0x04000754
    System.Net.HeaderInfoTable HInfo;
    // 0x04000755
    string[] m_CommonHeaders;
    // 0x04000756
    int m_NumCommonHeaders;
    // 0x04000757
    string[] s_CommonHeaderNames;
    // 0x04000758
    sbyte[] s_CommonHeaderHints;
    // 0x04000759
    System.Collections.Specialized.NameValueCollection m_InnerCollection;
    // 0x0400075A
    System.Net.WebHeaderCollectionType m_Type;
    // 0x0400075B
    char[] HttpTrimCharacters;
    // 0x0400075C
    RfcChar[] RfcCharMap;
    // 0x06000B3D  slot 65535  RVA 0x027EAB6C
    private void NormalizeCommonHeaders();
    // 0x06000B3E  slot 65535  RVA 0x027EAC88
    private System.Collections.Specialized.NameValueCollection get_InnerCollection();
    // 0x06000B3F  slot 65535  RVA 0x027EAD38
    internal static bool AllowMultiValues(string name);
    // 0x06000B40  slot 65535  RVA 0x027EADF0
    private bool get_AllowHttpRequestHeader();
    // 0x06000B41  slot 65535  RVA 0x027EAE28
    public void Remove(System.Net.HttpRequestHeader header);
    // 0x06000B42  slot 65535  RVA 0x027EAF28
    internal void AddInternal(string name, string value);
    // 0x06000B43  slot 65535  RVA 0x027EAF88
    internal void ChangeInternal(string name, string value);
    // 0x06000B44  slot 65535  RVA 0x027EAFE8
    internal void RemoveInternal(string name);
    // 0x06000B45  slot 65535  RVA 0x027EB048
    internal static string CheckBadChars(string name, bool isHeaderValue);
    // 0x06000B46  slot 65535  RVA 0x027EB400
    internal static bool ContainsNonAsciiChars(string token);
    // 0x06000B47  slot 65535  RVA 0x027EB488
    internal void ThrowOnRestrictedHeader(string headerName);
    // 0x06000B48  slot 15  RVA 0x027EB618
    public virtual void Add(string name, string value);
    // 0x06000B49  slot 65535  RVA 0x027EB7D4
    public void Add(string header);
    // 0x06000B4A  slot 18  RVA 0x027EBAB8
    public virtual void Set(string name, string value);
    // 0x06000B4B  slot 65535  RVA 0x027EBCF4
    internal void SetInternal(string name, string value);
    // 0x06000B4C  slot 19  RVA 0x027EBF24
    public virtual void Remove(string name);
    // 0x06000B4D  slot 17  RVA 0x027EC070
    public virtual string[] GetValues(string header);
    // 0x06000B4E  slot 3  RVA 0x027EC288
    public virtual string ToString();
    // 0x06000B4F  slot 65535  RVA 0x027EC2F0
    internal static string GetAsString(System.Collections.Specialized.NameValueCollection cc, bool winInetCompat, bool forTrace);
    // 0x06000B50  slot 65535  RVA 0x027EC5D0
    public void .ctor();
    // 0x06000B51  slot 65535  RVA 0x027EC640
    internal void .ctor(System.Net.WebHeaderCollectionType type);
    // 0x06000B52  slot 65535  RVA 0x027EC738
    protected void .ctor(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext);
    // 0x06000B53  slot 12  RVA 0x027EC90C
    public virtual void OnDeserialization(object sender);
    // 0x06000B54  slot 11  RVA 0x027EC910
    public virtual void GetObjectData(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext);
    // 0x06000B55  slot 9  RVA 0x027ECA94
    private virtual sealed void System.Runtime.Serialization.ISerializable.GetObjectData(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext);
    // 0x06000B56  slot 16  RVA 0x027ECAA0
    public virtual string Get(string name);
    // 0x06000B57  slot 13  RVA 0x027ECE0C
    public virtual System.Collections.IEnumerator GetEnumerator();
    // 0x06000B58  slot 14  RVA 0x027ECE84
    public virtual int get_Count();
    // 0x06000B59  slot 20  RVA 0x027ECEC0
    public virtual string Get(int index);
    // 0x06000B5A  slot 21  RVA 0x027ECF04
    public virtual string[] GetValues(int index);
    // 0x06000B5B  slot 22  RVA 0x027ECF48
    public virtual string GetKey(int index);
    // 0x06000B5C  slot 23  RVA 0x027ECF8C
    public virtual string[] get_AllKeys();
    // 0x06000B5D  slot 65535  RVA 0x027ECFC8
    private static void .cctor();
    // 0x17000218
    public T InnerCollection { get; set; }
    // 0x17000219
    public T AllowHttpRequestHeader { get; set; }
    // 0x1700021A
    public T Count { get; set; }
    // 0x1700021B
    public FieldType AllKeys { get; set; }
  }
}

namespace System.Net
{
  // token 0x020001F6
  internal class CaseInsensitiveAscii
  {
    // 0x04000766
    System.Net.CaseInsensitiveAscii StaticInstance;
    // 0x04000767
    byte[] AsciiToLower;
    // 0x06000B5E  slot 5  RVA 0x03906B7C
    public virtual sealed int GetHashCode(object myObject);
    // 0x06000B5F  slot 6  RVA 0x03906CA8
    public virtual sealed int Compare(object firstObject, object secondObject);
    // 0x06000B60  slot 65535  RVA 0x03906E34
    private int FastGetHashCode(string myString);
    // 0x06000B61  slot 4  RVA 0x03906F38
    public virtual sealed bool Equals(object firstObject, object secondObject);
    // 0x06000B62  slot 65535  RVA 0x039070CC
    public void .ctor();
    // 0x06000B63  slot 65535  RVA 0x039070D4
    private static void .cctor();
  }
}

  // token 0x020001F8
  internal class DesignerWebRequestCreate
  {
    // 0x06000B87  slot 4  RVA 0x0282C6F0
    public virtual sealed System.Net.WebRequest Create(System.Uri uri);
    // 0x06000B88  slot 65535  RVA 0x0282C754
    public void .ctor();
  }

  // token 0x020001F9
  internal class WebProxyWrapperOpaque
  {
    // 0x04000773
    System.Net.WebProxy webProxy;
    // 0x06000B89  slot 4  RVA 0x0282C764
    public virtual sealed System.Uri GetProxy(System.Uri destination);
    // 0x06000B8A  slot 5  RVA 0x0282C780
    public virtual sealed bool IsBypassed(System.Uri host);
    // 0x06000B8B  slot 6  RVA 0x0282C79C
    public virtual sealed System.Net.ICredentials get_Credentials();
    // 0x1700022A
    public T Credentials { get; set; }
  }

  // token 0x020001FA
  internal class WebProxyWrapper : WebProxyWrapperOpaque
  {
    // 0x06000B8C  slot 65535  RVA 0x0282C75C
    internal System.Net.WebProxy get_WebProxy();
    // 0x1700022B
    public T WebProxy { get; set; }
  }

  // token 0x020001FB
  private sealed class <>c__DisplayClass79_0
  {
    // 0x04000774
    System.Security.Principal.WindowsIdentity currentUser;
    // 0x04000775
    System.Net.WebRequest <>4__this;
    // 0x06000B8D  slot 65535  RVA 0x0282C3A4
    public void .ctor();
    // 0x06000B8E  slot 65535  RVA 0x0282C3AC
    internal System.Threading.Tasks.Task<System.Net.WebResponse> <GetResponseAsync>b__1();
  }

namespace System.Net
{
  // token 0x020001F7
  public interface WebRequest : System.MarshalByRefObject
  {
    // 0x04000768
    System.Collections.ArrayList s_PrefixList;
    // 0x04000769
    object s_InternalSyncObject;
    // 0x0400076A
    Queue s_DefaultTimerQueue;
    // 0x0400076B
    System.Net.Security.AuthenticationLevel m_AuthenticationLevel;
    // 0x0400076C
    System.Security.Principal.TokenImpersonationLevel m_ImpersonationLevel;
    // 0x0400076D
    System.Net.Cache.RequestCachePolicy m_CachePolicy;
    // 0x0400076E
    System.Net.Cache.RequestCacheProtocol m_CacheProtocol;
    // 0x0400076F
    System.Net.Cache.RequestCacheBinding m_CacheBinding;
    // 0x04000770
    DesignerWebRequestCreate webRequestCreate;
    // 0x04000771
    System.Net.IWebProxy s_DefaultWebProxy;
    // 0x04000772
    bool s_DefaultWebProxyInitialized;
    // 0x06000B64  slot 65535  RVA 0x027EFAA8
    private static object get_InternalSyncObject();
    // 0x06000B65  slot 65535  RVA 0x027EFB90
    private static System.Net.WebRequest Create(System.Uri requestUri, bool useUriBase);
    // 0x06000B66  slot 65535  RVA 0x027F01D0
    public static System.Net.WebRequest Create(string requestUriString);
    // 0x06000B67  slot 65535  RVA 0x027F02AC
    public static System.Net.WebRequest Create(System.Uri requestUri);
    // 0x06000B68  slot 65535  RVA 0x027EFE20
    internal static System.Collections.ArrayList get_PrefixList();
    // 0x06000B69  slot 65535  RVA 0x027F0398
    private static System.Collections.ArrayList PopulatePrefixList();
    // 0x06000B6A  slot 65535  RVA 0x027F05EC
    protected void .ctor();
    // 0x06000B6B  slot 65535  RVA 0x027F061C
    protected void .ctor(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext);
    // 0x06000B6C  slot 6  RVA 0x027F0624
    private virtual sealed void System.Runtime.Serialization.ISerializable.GetObjectData(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext);
    // 0x06000B6D  slot 7  RVA 0x027F0630
    protected virtual void GetObjectData(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext);
    // 0x06000B6E  slot 8  RVA 0x027F0634
    public virtual void set_CachePolicy(System.Net.Cache.RequestCachePolicy value);
    // 0x06000B6F  slot 65535  RVA 0x027F0638
    private void InternalSetCachePolicy(System.Net.Cache.RequestCachePolicy policy);
    // 0x06000B70  slot 9  RVA 0x027F06F4
    public virtual string get_Method();
    // 0x06000B71  slot 10  RVA 0x027F0724
    public virtual void set_Method(string value);
    // 0x06000B72  slot 11  RVA 0x027F0754
    public virtual System.Uri get_RequestUri();
    // 0x06000B73  slot 12  RVA 0x027F0784
    public virtual System.Net.WebHeaderCollection get_Headers();
    // 0x06000B74  slot 13  RVA 0x027F07B4
    public virtual long get_ContentLength();
    // 0x06000B75  slot 14  RVA 0x027F07E4
    public virtual System.Net.ICredentials get_Credentials();
    // 0x06000B76  slot 15  RVA 0x027F0814
    public virtual void set_Credentials(System.Net.ICredentials value);
    // 0x06000B77  slot 16  RVA 0x027F0844
    public virtual bool get_UseDefaultCredentials();
    // 0x06000B78  slot 17  RVA 0x027F0874
    public virtual System.Net.IWebProxy get_Proxy();
    // 0x06000B79  slot 18  RVA 0x027F08A4
    public virtual void set_Proxy(System.Net.IWebProxy value);
    // 0x06000B7A  slot 19  RVA 0x027F08D4
    public virtual int get_Timeout();
    // 0x06000B7B  slot 20  RVA 0x027F0904
    public virtual System.Net.WebResponse GetResponse();
    // 0x06000B7C  slot 21  RVA 0x027F0934
    public virtual System.IAsyncResult BeginGetResponse(System.AsyncCallback callback, object state);
    // 0x06000B7D  slot 22  RVA 0x027F0964
    public virtual System.Net.WebResponse EndGetResponse(System.IAsyncResult asyncResult);
    // 0x06000B7E  slot 23  RVA 0x027F0994
    public virtual System.Threading.Tasks.Task<System.Net.WebResponse> GetResponseAsync();
    // 0x06000B7F  slot 65535  RVA 0x027F0C54
    private System.Security.Principal.WindowsIdentity SafeCaptureIdenity();
    // 0x06000B80  slot 24  RVA 0x027F0CB0
    public virtual void Abort();
    // 0x06000B81  slot 65535  RVA 0x027F0CE0
    internal System.Net.Cache.RequestCacheProtocol get_CacheProtocol();
    // 0x06000B82  slot 65535  RVA 0x027F0CE8
    internal void set_CacheProtocol(System.Net.Cache.RequestCacheProtocol value);
    // 0x06000B83  slot 65535  RVA 0x027F0CF0
    internal static System.Net.IWebProxy get_InternalDefaultWebProxy();
    // 0x06000B84  slot 65535  RVA 0x027F0EF0
    public static System.Net.IWebProxy get_DefaultWebProxy();
    // 0x06000B85  slot 65535  RVA 0x027F0F48
    private static void .cctor();
    // 0x06000B86  slot 65535  RVA 0x027F1004
    private System.Threading.Tasks.Task<System.Net.WebResponse> <GetResponseAsync>b__79_0();
    // 0x1700021C
    public T InternalSyncObject { get; set; }
    // 0x1700021D
    public T PrefixList { get; set; }
    // 0x1700021E
    public void CachePolicy { get; set; }
    // 0x1700021F
    public TProcessor Method { get; set; }
    // 0x17000220
    public FieldType RequestUri { get; set; }
    // 0x17000221
    public ReturnType Headers { get; set; }
    // 0x17000222
    public ReturnType ContentLength { get; set; }
    // 0x17000223
    public FieldType Credentials { get; set; }
    // 0x17000224
    public FieldType UseDefaultCredentials { get; set; }
    // 0x17000225
    public FieldType Proxy { get; set; }
    // 0x17000226
    public ReturnType Timeout { get; set; }
    // 0x17000227
    public FieldType CacheProtocol { get; set; }
    // 0x17000228
    public FieldType InternalDefaultWebProxy { get; set; }
    // 0x17000229
    public T DefaultWebProxy { get; set; }
  }
}

namespace System.Net
{
  // token 0x020001FC
  public interface WebResponse : System.MarshalByRefObject
  {
    // 0x06000B8F  slot 65535  RVA 0x027F220C
    protected void .ctor();
    // 0x06000B90  slot 65535  RVA 0x027F2214
    protected void .ctor(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext);
    // 0x06000B91  slot 6  RVA 0x027F221C
    private virtual sealed void System.Runtime.Serialization.ISerializable.GetObjectData(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext);
    // 0x06000B92  slot 8  RVA 0x027F2228
    protected virtual void GetObjectData(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext);
    // 0x06000B93  slot 9  RVA 0x027F222C
    public virtual void Close();
    // 0x06000B94  slot 7  RVA 0x027F2230
    public virtual sealed void Dispose();
    // 0x06000B95  slot 10  RVA 0x027F22A8
    protected virtual void Dispose(bool disposing);
    // 0x06000B96  slot 11  RVA 0x027F2344
    public virtual System.IO.Stream GetResponseStream();
    // 0x06000B97  slot 12  RVA 0x027F2374
    public virtual System.Uri get_ResponseUri();
    // 0x06000B98  slot 13  RVA 0x027F23A4
    public virtual System.Net.WebHeaderCollection get_Headers();
    // 0x1700022C
    public T ResponseUri { get; set; }
    // 0x1700022D
    public T Headers { get; set; }
  }
}

  // token 0x020001FE
  private class UrlDecoder
  {
    // 0x04000779
    int _bufferSize;
    // 0x0400077A
    int _numChars;
    // 0x0400077B
    char[] _charBuffer;
    // 0x0400077C
    int _numBytes;
    // 0x0400077D
    byte[] _byteBuffer;
    // 0x0400077E
    System.Text.Encoding _encoding;
    // 0x06000BA2  slot 65535  RVA 0x02834FDC
    private void FlushBytes();
    // 0x06000BA3  slot 65535  RVA 0x02835040
    internal void .ctor(int bufferSize, System.Text.Encoding encoding);
    // 0x06000BA4  slot 65535  RVA 0x028350B8
    internal void AddChar(char ch);
    // 0x06000BA5  slot 65535  RVA 0x02835124
    internal void AddByte(byte b);
    // 0x06000BA6  slot 65535  RVA 0x028351D0
    internal string GetString();
  }

namespace System.Net
{
  // token 0x020001FD
  public sealed interface WebUtility
  {
    // 0x04000776
    char[] _htmlEntityEndingChars;
    // 0x04000777
    System.Net.Configuration.UnicodeDecodingConformance _htmlDecodeConformance;
    // 0x04000778
    System.Net.Configuration.UnicodeEncodingConformance _htmlEncodeConformance;
    // 0x06000B99  slot 65535  RVA 0x027F628C
    public static string HtmlEncode(string value);
    // 0x06000B9A  slot 65535  RVA 0x027F6524
    public static void HtmlEncode(string value, System.IO.TextWriter output);
    // 0x06000B9B  slot 65535  RVA 0x027F63C8
    private static int IndexOfHtmlEncodingChars(string s, int startPos);
    // 0x06000B9C  slot 65535  RVA 0x027F68FC
    private static System.Net.Configuration.UnicodeEncodingConformance get_HtmlEncodeConformance();
    // 0x06000B9D  slot 65535  RVA 0x027F6ACC
    private static string UrlDecodeInternal(string value, System.Text.Encoding encoding);
    // 0x06000B9E  slot 65535  RVA 0x027F6D60
    public static string UrlDecode(string encodedValue);
    // 0x06000B9F  slot 65535  RVA 0x027F6A08
    private static int GetNextUnicodeScalarValueFromUtf16Surrogate(char* pch, int charsRemaining);
    // 0x06000BA0  slot 65535  RVA 0x027F6D10
    private static int HexToInt(char h);
    // 0x06000BA1  slot 65535  RVA 0x027F6DE4
    private static void .cctor();
    // 0x1700022E
    public T HtmlEncodeConformance { get; set; }
  }
}

namespace System.Net
{
  // token 0x020001FF
  internal class BufferOffsetSize
  {
    // 0x0400077F
    byte[] Buffer;
    // 0x04000780
    int Offset;
    // 0x04000781
    int Size;
    // 0x06000BA7  slot 65535  RVA 0x03900EC8
    internal void .ctor(byte[] buffer, int offset, int size, bool copyBuffer);
    // 0x06000BA8  slot 65535  RVA 0x03900F78
    internal void .ctor(byte[] buffer, bool copyBuffer);
  }
}

namespace System.Net
{
  // token 0x02000200
  internal sealed class HeaderParser : System.MulticastDelegate
  {
    // 0x06000BA9  slot 65535  RVA 0x03C53048
    public void .ctor(object object, System.IntPtr method);
    // 0x06000BAA  slot 13  RVA 0x03C530A8
    public virtual string[] Invoke(string value);
    // 0x06000BAB  slot 14  RVA 0x03C53428
    public virtual System.IAsyncResult BeginInvoke(string value, System.AsyncCallback callback, object object);
    // 0x06000BAC  slot 15  RVA 0x03C5344C
    public virtual string[] EndInvoke(System.IAsyncResult result);
  }
}

namespace System.Net
{
  // token 0x02000201
  internal class HeaderInfo
  {
    // 0x04000782
    bool IsRequestRestricted;
    // 0x04000783
    bool IsResponseRestricted;
    // 0x04000784
    System.Net.HeaderParser Parser;
    // 0x04000785
    string HeaderName;
    // 0x04000786
    bool AllowMultiValues;
    // 0x06000BAD  slot 65535  RVA 0x032BFE38
    internal void .ctor(string name, bool requestRestricted, bool responseRestricted, bool multi, System.Net.HeaderParser p);
  }
}

namespace System.Net
{
  // token 0x02000202
  internal class HeaderInfoTable
  {
    // 0x04000787
    System.Collections.Hashtable HeaderHashTable;
    // 0x04000788
    System.Net.HeaderInfo UnknownHeaderInfo;
    // 0x04000789
    System.Net.HeaderParser SingleParser;
    // 0x0400078A
    System.Net.HeaderParser MultiParser;
    // 0x06000BAE  slot 65535  RVA 0x032BFE9C
    private static string[] ParseSingleValue(string value);
    // 0x06000BAF  slot 65535  RVA 0x032BFF38
    private static string[] ParseMultiValue(string value);
    // 0x06000BB0  slot 65535  RVA 0x032C0148
    private static void .cctor();
    // 0x06000BB1  slot 65535  RVA 0x032C1A40
    internal System.Net.HeaderInfo get_Item(string name);
    // 0x06000BB2  slot 65535  RVA 0x032C1B30
    public void .ctor();
    // 0x1700022F
    public T Item { get; set; }
  }
}

namespace System.Net
{
  // token 0x02000203
  internal sealed enum CloseExState
  {
    // 0x0400078B
    int value__;
    // 0x0400078C
    System.Net.CloseExState Normal;
    // 0x0400078D
    System.Net.CloseExState Abort;
    // 0x0400078E
    System.Net.CloseExState Silent;
  }
}

namespace System.Net
{
  // token 0x02000204
  internal interface ICloseEx
  {
    // 0x06000BB3  slot 0  no body
    public virtual void CloseEx(System.Net.CloseExState closeState);
  }
}

  // token 0x02000206
  private class ThreadContext
  {
    // 0x04000797
    int m_NestedIOCount;
    // 0x06000BC4  slot 65535  RVA 0x0219E684
    public void .ctor();
  }

namespace System.Net
{
  // token 0x02000205
  internal class LazyAsyncResult
  {
    // 0x0400078F
    ThreadContext t_ThreadContext;
    // 0x04000790
    object m_AsyncObject;
    // 0x04000791
    object m_AsyncState;
    // 0x04000792
    System.AsyncCallback m_AsyncCallback;
    // 0x04000793
    object m_Result;
    // 0x04000794
    int m_IntCompleted;
    // 0x04000795
    bool m_UserEvent;
    // 0x04000796
    object m_Event;
    // 0x06000BB4  slot 65535  RVA 0x03025BA4
    private static ThreadContext get_CurrentThreadContext();
    // 0x06000BB5  slot 65535  RVA 0x03025C2C
    internal void .ctor(object myObject, object myState, System.AsyncCallback myCallBack);
    // 0x06000BB6  slot 65535  RVA 0x03025CC8
    internal object get_AsyncObject();
    // 0x06000BB7  slot 6  RVA 0x03025CD0
    public virtual sealed object get_AsyncState();
    // 0x06000BB8  slot 5  RVA 0x03025CD8
    public virtual sealed System.Threading.WaitHandle get_AsyncWaitHandle();
    // 0x06000BB9  slot 65535  RVA 0x03025D88
    private bool LazilyCreateEvent(System.Threading.ManualResetEvent waitHandle);
    // 0x06000BBA  slot 7  RVA 0x03025F60
    public virtual sealed bool get_CompletedSynchronously();
    // 0x06000BBB  slot 4  RVA 0x03025F94
    public virtual sealed bool get_IsCompleted();
    // 0x06000BBC  slot 65535  RVA 0x03025F50
    internal bool get_InternalPeekCompleted();
    // 0x06000BBD  slot 65535  RVA 0x03025FC8
    protected void ProtectedInvokeCallback(object result, System.IntPtr userToken);
    // 0x06000BBE  slot 65535  RVA 0x030261BC
    internal void InvokeCallback(object result);
    // 0x06000BBF  slot 8  RVA 0x03026210
    protected virtual void Complete(System.IntPtr userToken);
    // 0x06000BC0  slot 65535  RVA 0x03026398
    private void WorkerThreadComplete(object state);
    // 0x06000BC1  slot 9  RVA 0x03026448
    protected virtual void Cleanup();
    // 0x06000BC2  slot 65535  RVA 0x0302644C
    internal object InternalWaitForCompletion();
    // 0x06000BC3  slot 65535  RVA 0x03026454
    private object WaitForCompletion(bool snap);
    // 0x17000230
    public T CurrentThreadContext { get; set; }
    // 0x17000231
    public T AsyncObject { get; set; }
    // 0x17000232
    public T AsyncState { get; set; }
    // 0x17000233
    public T AsyncWaitHandle { get; set; }
    // 0x17000234
    public T CompletedSynchronously { get; set; }
    // 0x17000235
    public T IsCompleted { get; set; }
    // 0x17000236
    public T InternalPeekCompleted { get; set; }
  }
}

namespace System.Net
{
  // token 0x02000207
  internal class NetRes
  {
    // 0x06000BC5  slot 65535  RVA 0x030395F4
    public static string GetWebStatusString(string Res, System.Net.WebExceptionStatus Status);
    // 0x06000BC6  slot 65535  RVA 0x030396C8
    public static string GetWebStatusString(System.Net.WebExceptionStatus Status);
  }
}

namespace System.Net
{
  // token 0x02000208
  internal class ServiceNameStore
  {
    // 0x04000798
    System.Collections.Generic.List<string> serviceNames;
    // 0x04000799
    System.Security.Authentication.ExtendedProtection.ServiceNameCollection serviceNameCollection;
    // 0x06000BC7  slot 65535  RVA 0x02FC73E8
    public void .ctor();
  }
}

  // token 0x0200020A
  internal interface Queue
  {
    // 0x040007A1
    int m_DurationMilliseconds;
    // 0x06000BCC  slot 65535  RVA 0x028251F0
    internal void .ctor(int durationMilliseconds);
  }

  // token 0x0200020B
  internal interface Timer
  {
    // 0x040007A2
    int m_StartTimeMilliseconds;
    // 0x040007A3
    int m_DurationMilliseconds;
    // 0x06000BCD  slot 65535  RVA 0x0282521C
    internal void .ctor(int durationMilliseconds);
    // 0x06000BCE  slot 5  no body
    internal abstract bool Cancel();
    // 0x06000BCF  slot 4  RVA 0x02825254
    public virtual sealed void Dispose();
  }

  // token 0x0200020C
  internal sealed class Callback : System.MulticastDelegate
  {
    // 0x06000BD0  slot 65535  RVA 0x02824D04
    public void .ctor(object object, System.IntPtr method);
    // 0x06000BD1  slot 13  RVA 0x02824D64
    public virtual void Invoke(Timer timer, int timeNoticed, object context);
    // 0x06000BD2  slot 14  RVA 0x0282511C
    public virtual System.IAsyncResult BeginInvoke(Timer timer, int timeNoticed, object context, System.AsyncCallback callback, object object);
    // 0x06000BD3  slot 15  RVA 0x028251B8
    public virtual void EndInvoke(System.IAsyncResult result);
  }

  // token 0x0200020D
  private class TimerQueue : Queue
  {
    // 0x040007A4
    TimerNode m_Timers;
    // 0x06000BD4  slot 65535  RVA 0x02825418
    internal void .ctor(int durationMilliseconds);
  }

  // token 0x0200020E
  private class InfiniteTimerQueue : Queue
  {
    // 0x06000BD5  slot 65535  RVA 0x028251C4
    internal void .ctor();
  }

  // token 0x02000210
  private sealed enum TimerState
  {
    // 0x040007AB
    int value__;
    // 0x040007AC
    TimerState Ready;
    // 0x040007AD
    TimerState Fired;
    // 0x040007AE
    TimerState Cancelled;
    // 0x040007AF
    TimerState Sentinel;
  }

  // token 0x0200020F
  private class TimerNode : Timer
  {
    // 0x040007A5
    TimerState m_TimerState;
    // 0x040007A6
    Callback m_Callback;
    // 0x040007A7
    object m_Context;
    // 0x040007A8
    object m_QueueLock;
    // 0x040007A9
    TimerNode next;
    // 0x040007AA
    TimerNode prev;
    // 0x06000BD6  slot 65535  RVA 0x02825260
    internal void .ctor();
    // 0x06000BD7  slot 65535  RVA 0x0282529C
    internal TimerNode get_Next();
    // 0x06000BD8  slot 65535  RVA 0x028252A4
    internal void set_Next(TimerNode value);
    // 0x06000BD9  slot 65535  RVA 0x028252AC
    internal TimerNode get_Prev();
    // 0x06000BDA  slot 65535  RVA 0x028252B4
    internal void set_Prev(TimerNode value);
    // 0x06000BDB  slot 5  RVA 0x028252BC
    internal abstract bool Cancel();
    // 0x17000237
    public T Next { get; set; }
    // 0x17000238
    public T Prev { get; set; }
  }

namespace System.Net
{
  // token 0x02000209
  internal sealed interface TimerThread
  {
    // 0x0400079A
    System.Collections.Generic.LinkedList<System.WeakReference> s_Queues;
    // 0x0400079B
    System.Collections.Generic.LinkedList<System.WeakReference> s_NewQueues;
    // 0x0400079C
    int s_ThreadState;
    // 0x0400079D
    System.Threading.AutoResetEvent s_ThreadReadyEvent;
    // 0x0400079E
    System.Threading.ManualResetEvent s_ThreadShutdownEvent;
    // 0x0400079F
    System.Threading.WaitHandle[] s_ThreadEvents;
    // 0x040007A0
    System.Collections.Hashtable s_QueuesCache;
    // 0x06000BC8  slot 65535  RVA 0x02FD9014
    private static void .cctor();
    // 0x06000BC9  slot 65535  RVA 0x02FD9288
    internal static Queue CreateQueue(int durationMilliseconds);
    // 0x06000BCA  slot 65535  RVA 0x02FD94CC
    private static void StopTimerThread();
    // 0x06000BCB  slot 65535  RVA 0x02FD9554
    private static void OnDomainUnload(object sender, System.EventArgs e);
  }
}

namespace System.Net
{
  // token 0x02000211
  internal sealed class EmptyWebProxy
  {
    // 0x040007B0
    System.Net.ICredentials m_credentials;
    // 0x06000BDC  slot 65535  RVA 0x032AEBE0
    public void .ctor();
    // 0x06000BDD  slot 4  RVA 0x032AEBE8
    public virtual sealed System.Uri GetProxy(System.Uri uri);
    // 0x06000BDE  slot 5  RVA 0x032AEBF0
    public virtual sealed bool IsBypassed(System.Uri uri);
    // 0x06000BDF  slot 6  RVA 0x032AEBF8
    public virtual sealed System.Net.ICredentials get_Credentials();
    // 0x17000239
    public T Credentials { get; set; }
  }
}

namespace System.Net
{
  // token 0x02000212
  internal sealed enum CookieVariant
  {
    // 0x040007B1
    int value__;
    // 0x040007B2
    System.Net.CookieVariant Unknown;
    // 0x040007B3
    System.Net.CookieVariant Plain;
    // 0x040007B4
    System.Net.CookieVariant Rfc2109;
    // 0x040007B5
    System.Net.CookieVariant Rfc2965;
    // 0x040007B6
    System.Net.CookieVariant Default;
  }
}

namespace System.Net
{
  // token 0x02000213
  public sealed class Cookie
  {
    // 0x040007B7
    char[] PortSplitDelimiters;
    // 0x040007B8
    char[] Reserved2Name;
    // 0x040007B9
    char[] Reserved2Value;
    // 0x040007BA
    System.Net.Comparer staticComparer;
    // 0x040007BB
    string m_comment;
    // 0x040007BC
    System.Uri m_commentUri;
    // 0x040007BD
    System.Net.CookieVariant m_cookieVariant;
    // 0x040007BE
    bool m_discard;
    // 0x040007BF
    string m_domain;
    // 0x040007C0
    bool m_domain_implicit;
    // 0x040007C1
    System.DateTime m_expires;
    // 0x040007C2
    string m_name;
    // 0x040007C3
    string m_path;
    // 0x040007C4
    bool m_path_implicit;
    // 0x040007C5
    string m_port;
    // 0x040007C6
    bool m_port_implicit;
    // 0x040007C7
    int[] m_port_list;
    // 0x040007C8
    bool m_secure;
    // 0x040007C9
    bool m_httpOnly;
    // 0x040007CA
    System.DateTime m_timeStamp;
    // 0x040007CB
    string m_value;
    // 0x040007CC
    int m_version;
    // 0x040007CD
    string m_domainKey;
    // 0x040007CE
    bool IsQuotedVersion;
    // 0x040007CF
    bool IsQuotedDomain;
    // 0x06000BE0  slot 65535  RVA 0x0390B8D4
    public void .ctor();
    // 0x06000BE1  slot 65535  RVA 0x0390B9E8
    public string get_Comment();
    // 0x06000BE2  slot 65535  RVA 0x0390B9F0
    public void set_Comment(string value);
    // 0x06000BE3  slot 65535  RVA 0x0390BA54
    public void set_CommentUri(System.Uri value);
    // 0x06000BE4  slot 65535  RVA 0x0390BA5C
    public void set_HttpOnly(bool value);
    // 0x06000BE5  slot 65535  RVA 0x0390BA68
    public void set_Discard(bool value);
    // 0x06000BE6  slot 65535  RVA 0x0390BA74
    public string get_Domain();
    // 0x06000BE7  slot 65535  RVA 0x0390BA7C
    public void set_Domain(string value);
    // 0x06000BE8  slot 65535  RVA 0x0390BB0C
    private string get__Domain();
    // 0x06000BE9  slot 65535  RVA 0x0390BBF4
    public bool get_Expired();
    // 0x06000BEA  slot 65535  RVA 0x0390BCCC
    public void set_Expires(System.DateTime value);
    // 0x06000BEB  slot 65535  RVA 0x0390BCD4
    public string get_Name();
    // 0x06000BEC  slot 65535  RVA 0x0390BCDC
    public void set_Name(string value);
    // 0x06000BED  slot 65535  RVA 0x0390BE78
    internal bool InternalSetName(string value);
    // 0x06000BEE  slot 65535  RVA 0x0390BF9C
    public string get_Path();
    // 0x06000BEF  slot 65535  RVA 0x0390BFA4
    public void set_Path(string value);
    // 0x06000BF0  slot 65535  RVA 0x0390C01C
    private string get__Path();
    // 0x06000BF1  slot 65535  RVA 0x0390BBE4
    internal bool get_Plain();
    // 0x06000BF2  slot 65535  RVA 0x0390C0BC
    private static bool IsDomainEqualToHost(string domain, string host);
    // 0x06000BF3  slot 65535  RVA 0x0390C120
    internal bool VerifySetDefaults(System.Net.CookieVariant variant, System.Uri uri, bool isLocalDomain, string localDomain, bool set_default, bool isThrow);
    // 0x06000BF4  slot 65535  RVA 0x0390CBC0
    private static bool DomainCharsTest(string name);
    // 0x06000BF5  slot 65535  RVA 0x0390CD28
    public string get_Port();
    // 0x06000BF6  slot 65535  RVA 0x0390CD30
    public void set_Port(string value);
    // 0x06000BF7  slot 65535  RVA 0x0390D03C
    internal int[] get_PortList();
    // 0x06000BF8  slot 65535  RVA 0x0390D044
    private string get__Port();
    // 0x06000BF9  slot 65535  RVA 0x0390D118
    public bool get_Secure();
    // 0x06000BFA  slot 65535  RVA 0x0390D120
    public void set_Secure(bool value);
    // 0x06000BFB  slot 65535  RVA 0x0390D12C
    public string get_Value();
    // 0x06000BFC  slot 65535  RVA 0x0390D134
    public void set_Value(string value);
    // 0x06000BFD  slot 65535  RVA 0x0390D1A8
    internal System.Net.CookieVariant get_Variant();
    // 0x06000BFE  slot 65535  RVA 0x0390D1B0
    internal string get_DomainKey();
    // 0x06000BFF  slot 65535  RVA 0x0390D1CC
    public int get_Version();
    // 0x06000C00  slot 65535  RVA 0x0390D1D4
    public void set_Version(int value);
    // 0x06000C01  slot 65535  RVA 0x0390D24C
    private string get__Version();
    // 0x06000C02  slot 65535  RVA 0x0390D35C
    internal static System.Collections.IComparer GetComparer();
    // 0x06000C03  slot 0  RVA 0x0390D3C0
    public virtual bool Equals(object comparand);
    // 0x06000C04  slot 2  RVA 0x0390D49C
    public virtual int GetHashCode();
    // 0x06000C05  slot 3  RVA 0x0390D728
    public virtual string ToString();
    // 0x06000C06  slot 65535  RVA 0x0390DA74
    private static void .cctor();
    // 0x1700023A
    public T Comment { get; set; }
    // 0x1700023B
    public void CommentUri { get; set; }
    // 0x1700023C
    public void HttpOnly { get; set; }
    // 0x1700023D
    public void Discard { get; set; }
    // 0x1700023E
    public T Domain { get; set; }
    // 0x1700023F
    public T _Domain { get; set; }
    // 0x17000240
    public T Expired { get; set; }
    // 0x17000241
    public void Expires { get; set; }
    // 0x17000242
    public T Name { get; set; }
    // 0x17000243
    public FieldType Path { get; set; }
    // 0x17000244
    public ReturnType _Path { get; set; }
    // 0x17000245
    public FieldType Plain { get; set; }
    // 0x17000246
    public ReturnType Port { get; set; }
    // 0x17000247
    public ReturnType PortList { get; set; }
    // 0x17000248
    public ReturnType _Port { get; set; }
    // 0x17000249
    public ReturnType Secure { get; set; }
    // 0x1700024A
    public T Value { get; set; }
    // 0x1700024B
    public FieldType Variant { get; set; }
    // 0x1700024C
    public FieldType DomainKey { get; set; }
    // 0x1700024D
    public FieldType Version { get; set; }
    // 0x1700024E
    public U _Version { get; set; }
  }
}

namespace System.Net
{
  // token 0x02000214
  internal sealed enum CookieToken
  {
    // 0x040007D0
    int value__;
    // 0x040007D1
    System.Net.CookieToken Nothing;
    // 0x040007D2
    System.Net.CookieToken NameValuePair;
    // 0x040007D3
    System.Net.CookieToken Attribute;
    // 0x040007D4
    System.Net.CookieToken EndToken;
    // 0x040007D5
    System.Net.CookieToken EndCookie;
    // 0x040007D6
    System.Net.CookieToken End;
    // 0x040007D7
    System.Net.CookieToken Equals;
    // 0x040007D8
    System.Net.CookieToken Comment;
    // 0x040007D9
    System.Net.CookieToken CommentUrl;
    // 0x040007DA
    System.Net.CookieToken CookieName;
    // 0x040007DB
    System.Net.CookieToken Discard;
    // 0x040007DC
    System.Net.CookieToken Domain;
    // 0x040007DD
    System.Net.CookieToken Expires;
    // 0x040007DE
    System.Net.CookieToken MaxAge;
    // 0x040007DF
    System.Net.CookieToken Path;
    // 0x040007E0
    System.Net.CookieToken Port;
    // 0x040007E1
    System.Net.CookieToken Secure;
    // 0x040007E2
    System.Net.CookieToken HttpOnly;
    // 0x040007E3
    System.Net.CookieToken Unknown;
    // 0x040007E4
    System.Net.CookieToken Version;
  }
}

  // token 0x02000216
  private sealed struct RecognizedAttribute
  {
    // 0x040007F1
    string m_name;
    // 0x040007F2
    System.Net.CookieToken m_token;
    // 0x06000C19  slot 65535  RVA 0x0219A560
    internal void .ctor(string name, System.Net.CookieToken token);
    // 0x06000C1A  slot 65535  RVA 0x0219A56C
    internal System.Net.CookieToken get_Token();
    // 0x06000C1B  slot 65535  RVA 0x0219A574
    internal bool IsEqualTo(string value);
    // 0x17000255
    public T Token { get; set; }
  }

namespace System.Net
{
  // token 0x02000215
  internal class CookieTokenizer
  {
    // 0x040007E5
    bool m_eofCookie;
    // 0x040007E6
    int m_index;
    // 0x040007E7
    int m_length;
    // 0x040007E8
    string m_name;
    // 0x040007E9
    bool m_quoted;
    // 0x040007EA
    int m_start;
    // 0x040007EB
    System.Net.CookieToken m_token;
    // 0x040007EC
    int m_tokenLength;
    // 0x040007ED
    string m_tokenStream;
    // 0x040007EE
    string m_value;
    // 0x040007EF
    RecognizedAttribute[] RecognizedAttributes;
    // 0x040007F0
    RecognizedAttribute[] RecognizedServerAttributes;
    // 0x06000C07  slot 65535  RVA 0x03912C78
    internal void .ctor(string tokenStream);
    // 0x06000C08  slot 65535  RVA 0x03912DC8
    internal bool get_EndOfCookie();
    // 0x06000C09  slot 65535  RVA 0x03912DD0
    internal void set_EndOfCookie(bool value);
    // 0x06000C0A  slot 65535  RVA 0x03912DB8
    internal bool get_Eof();
    // 0x06000C0B  slot 65535  RVA 0x03912DDC
    internal string get_Name();
    // 0x06000C0C  slot 65535  RVA 0x03912DE4
    internal void set_Name(string value);
    // 0x06000C0D  slot 65535  RVA 0x03912DEC
    internal bool get_Quoted();
    // 0x06000C0E  slot 65535  RVA 0x03912DF4
    internal void set_Quoted(bool value);
    // 0x06000C0F  slot 65535  RVA 0x03912E00
    internal System.Net.CookieToken get_Token();
    // 0x06000C10  slot 65535  RVA 0x03912E08
    internal void set_Token(System.Net.CookieToken value);
    // 0x06000C11  slot 65535  RVA 0x03912E10
    internal string get_Value();
    // 0x06000C12  slot 65535  RVA 0x03912E18
    internal void set_Value(string value);
    // 0x06000C13  slot 65535  RVA 0x03912E20
    internal string Extract();
    // 0x06000C14  slot 65535  RVA 0x03912EAC
    internal System.Net.CookieToken FindNext(bool ignoreComma, bool ignoreEquals);
    // 0x06000C15  slot 65535  RVA 0x03912CB4
    internal System.Net.CookieToken Next(bool first, bool parseResponseCookies);
    // 0x06000C16  slot 65535  RVA 0x03913164
    internal void Reset();
    // 0x06000C17  slot 65535  RVA 0x039131D8
    internal System.Net.CookieToken TokenFromName(bool parseResponseCookies);
    // 0x06000C18  slot 65535  RVA 0x039133CC
    private static void .cctor();
    // 0x1700024F
    public T EndOfCookie { get; set; }
    // 0x17000250
    public T Eof { get; set; }
    // 0x17000251
    public T Name { get; set; }
    // 0x17000252
    public T Quoted { get; set; }
    // 0x17000253
    public T Token { get; set; }
    // 0x17000254
    public T Value { get; set; }
  }
}

namespace System.Net
{
  // token 0x02000217
  internal class CookieParser
  {
    // 0x040007F3
    System.Net.CookieTokenizer m_tokenizer;
    // 0x06000C1C  slot 65535  RVA 0x039113FC
    internal void .ctor(string cookieString);
    // 0x06000C1D  slot 65535  RVA 0x03911470
    internal System.Net.Cookie Get();
    // 0x06000C1E  slot 65535  RVA 0x0390CC60
    internal static string CheckQuoted(string value);
  }
}

namespace System.Net
{
  // token 0x02000218
  internal class Comparer
  {
    // 0x06000C1F  slot 4  RVA 0x0390A478
    private virtual sealed int System.Collections.IComparer.Compare(object ol, object or);
    // 0x06000C20  slot 65535  RVA 0x0390A558
    public void .ctor();
  }
}

  // token 0x0200021A
  internal sealed enum Stamp
  {
    // 0x040007F9
    int value__;
    // 0x040007FA
    Stamp Check;
    // 0x040007FB
    Stamp Set;
    // 0x040007FC
    Stamp SetToUnused;
    // 0x040007FD
    Stamp SetToMaxUsed;
  }

  // token 0x0200021B
  private class CookieCollectionEnumerator
  {
    // 0x040007FE
    System.Net.CookieCollection m_cookies;
    // 0x040007FF
    int m_count;
    // 0x04000800
    int m_index;
    // 0x04000801
    int m_version;
    // 0x06000C2F  slot 65535  RVA 0x0219A3B4
    internal void .ctor(System.Net.CookieCollection cookies);
    // 0x06000C30  slot 5  RVA 0x0219A408
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x06000C31  slot 4  RVA 0x0219A4B4
    private virtual sealed bool System.Collections.IEnumerator.MoveNext();
    // 0x06000C32  slot 6  RVA 0x0219A554
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x1700025B
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace System.Net
{
  // token 0x02000219
  public class CookieCollection
  {
    // 0x040007F4
    int m_version;
    // 0x040007F5
    System.Collections.ArrayList m_list;
    // 0x040007F6
    System.DateTime m_TimeStamp;
    // 0x040007F7
    bool m_has_other_versions;
    // 0x040007F8
    bool m_IsReadOnly;
    // 0x06000C21  slot 65535  RVA 0x0390DBC8
    public void .ctor();
    // 0x06000C22  slot 65535  RVA 0x0390DC74
    public System.Net.Cookie get_Item(int index);
    // 0x06000C23  slot 65535  RVA 0x0390DD68
    public void Add(System.Net.Cookie cookie);
    // 0x06000C24  slot 65535  RVA 0x0390E1D8
    public void Add(System.Net.CookieCollection cookies);
    // 0x06000C25  slot 5  RVA 0x0390E4F8
    public virtual sealed int get_Count();
    // 0x06000C26  slot 7  RVA 0x0390E51C
    public virtual sealed bool get_IsSynchronized();
    // 0x06000C27  slot 6  RVA 0x0390E524
    public virtual sealed object get_SyncRoot();
    // 0x06000C28  slot 4  RVA 0x0390E528
    public virtual sealed void CopyTo(System.Array array, int index);
    // 0x06000C29  slot 65535  RVA 0x0390E54C
    internal System.DateTime TimeStamp(Stamp how);
    // 0x06000C2A  slot 65535  RVA 0x0390E640
    internal bool get_IsOtherVersionSeen();
    // 0x06000C2B  slot 65535  RVA 0x0390E648
    internal int InternalAdd(System.Net.Cookie cookie, bool isStrict);
    // 0x06000C2C  slot 65535  RVA 0x0390DE2C
    internal int IndexOf(System.Net.Cookie cookie);
    // 0x06000C2D  slot 65535  RVA 0x0390EAD4
    internal void RemoveAt(int idx);
    // 0x06000C2E  slot 8  RVA 0x0390E498
    public virtual sealed System.Collections.IEnumerator GetEnumerator();
    // 0x17000256
    public T Item { get; set; }
    // 0x17000257
    public T Count { get; set; }
    // 0x17000258
    public T IsSynchronized { get; set; }
    // 0x17000259
    public T SyncRoot { get; set; }
    // 0x1700025A
    public T IsOtherVersionSeen { get; set; }
  }
}

namespace System.Net
{
  // token 0x0200021C
  internal sealed struct HeaderVariantInfo
  {
    // 0x04000802
    string m_name;
    // 0x04000803
    System.Net.CookieVariant m_variant;
    // 0x06000C33  slot 65535  RVA 0x03C53458
    internal void .ctor(string name, System.Net.CookieVariant variant);
    // 0x06000C34  slot 65535  RVA 0x03C53464
    internal string get_Name();
    // 0x06000C35  slot 65535  RVA 0x03C5346C
    internal System.Net.CookieVariant get_Variant();
    // 0x1700025C
    public T Name { get; set; }
    // 0x1700025D
    public T Variant { get; set; }
  }
}

namespace System.Net
{
  // token 0x0200021D
  public class CookieContainer
  {
    // 0x04000804
    System.Net.HeaderVariantInfo[] HeaderInfo;
    // 0x04000805
    System.Collections.Hashtable m_domainTable;
    // 0x04000806
    int m_maxCookieSize;
    // 0x04000807
    int m_maxCookies;
    // 0x04000808
    int m_maxCookiesPerDomain;
    // 0x04000809
    int m_count;
    // 0x0400080A
    string m_fqdnMyDomain;
    // 0x06000C36  slot 65535  RVA 0x0390EAF8
    public void .ctor();
    // 0x06000C37  slot 65535  RVA 0x0390EBEC
    private void AddRemoveDomain(string key, System.Net.PathList value);
    // 0x06000C38  slot 65535  RVA 0x0390ED1C
    internal void Add(System.Net.Cookie cookie, bool throwOnError);
    // 0x06000C39  slot 65535  RVA 0x0390F50C
    private bool AgeCookies(string domain);
    // 0x06000C3A  slot 65535  RVA 0x039108A8
    private int ExpireCollection(System.Net.CookieCollection cc);
    // 0x06000C3B  slot 65535  RVA 0x03910A1C
    internal bool IsLocalDomain(string host);
    // 0x06000C3C  slot 65535  RVA 0x03910D10
    internal System.Net.CookieCollection CookieCutter(System.Uri uri, string headerName, string setCookieHeader, bool isThrow);
    // 0x06000C3D  slot 65535  RVA 0x03911A70
    internal System.Net.CookieCollection InternalGetCookies(System.Uri uri);
    // 0x06000C3E  slot 65535  RVA 0x03911D90
    private void BuildCookieCollectionFromDomainMatches(System.Uri uri, bool isSecure, int port, System.Net.CookieCollection cookies, System.Collections.Generic.List<string> domainAttribute, bool matchOnlyPlainCookie);
    // 0x06000C3F  slot 65535  RVA 0x039124F8
    private void MergeUpdateCollections(System.Net.CookieCollection destination, System.Net.CookieCollection source, int port, bool isSecure, bool isPlainOnly);
    // 0x06000C40  slot 65535  RVA 0x03912714
    public string GetCookieHeader(System.Uri uri);
    // 0x06000C41  slot 65535  RVA 0x039127EC
    internal string GetCookieHeader(System.Uri uri, string optCookie2);
    // 0x06000C42  slot 65535  RVA 0x03912B50
    private static void .cctor();
  }
}

  // token 0x0200021F
  private class PathListComparer
  {
    // 0x0400080C
    PathListComparer StaticInstance;
    // 0x06000C4B  slot 4  RVA 0x021A6E60
    private virtual sealed int System.Collections.IComparer.Compare(object ol, object or);
    // 0x06000C4C  slot 65535  RVA 0x021A6FE4
    public void .ctor();
    // 0x06000C4D  slot 65535  RVA 0x021A6FEC
    private static void .cctor();
  }

namespace System.Net
{
  // token 0x0200021E
  internal class PathList
  {
    // 0x0400080B
    System.Collections.SortedList m_list;
    // 0x06000C43  slot 65535  RVA 0x03A13970
    public void .ctor();
    // 0x06000C44  slot 65535  RVA 0x03A13A3C
    public int get_Count();
    // 0x06000C45  slot 65535  RVA 0x03A13A60
    public int GetCookiesCount();
    // 0x06000C46  slot 65535  RVA 0x03A13E54
    public System.Collections.ICollection get_Values();
    // 0x06000C47  slot 65535  RVA 0x03A13E78
    public object get_Item(string s);
    // 0x06000C48  slot 65535  RVA 0x03A13E9C
    public void set_Item(string s, object value);
    // 0x06000C49  slot 65535  RVA 0x03A13FA4
    public System.Collections.IEnumerator GetEnumerator();
    // 0x06000C4A  slot 65535  RVA 0x03A13E30
    public object get_SyncRoot();
    // 0x1700025E
    public T Count { get; set; }
    // 0x1700025F
    public T Values { get; set; }
    // 0x17000260
    public T Item { get; set; }
    // 0x17000261
    public T SyncRoot { get; set; }
  }
}

namespace System.Net
{
  // token 0x02000220
  public class CookieException : System.FormatException
  {
    // 0x06000C4E  slot 65535  RVA 0x03912C58
    public void .ctor();
    // 0x06000C4F  slot 65535  RVA 0x0390BF94
    internal void .ctor(string message);
    // 0x06000C50  slot 65535  RVA 0x039108A0
    internal void .ctor(string message, System.Exception inner);
    // 0x06000C51  slot 65535  RVA 0x03912C60
    protected void .ctor(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext);
    // 0x06000C52  slot 4  RVA 0x03912C68
    private virtual sealed void System.Runtime.Serialization.ISerializable.GetObjectData(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext);
    // 0x06000C53  slot 12  RVA 0x03912C70
    public virtual void GetObjectData(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext);
  }
}

namespace System.Net
{
  // token 0x02000221
  public class FileWebRequest : System.Net.WebRequest
  {
    // 0x0400080D
    System.Threading.WaitCallback s_GetRequestStreamCallback;
    // 0x0400080E
    System.Threading.WaitCallback s_GetResponseCallback;
    // 0x0400080F
    string m_connectionGroupName;
    // 0x04000810
    long m_contentLength;
    // 0x04000811
    System.Net.ICredentials m_credentials;
    // 0x04000812
    System.IO.FileAccess m_fileAccess;
    // 0x04000813
    System.Net.WebHeaderCollection m_headers;
    // 0x04000814
    string m_method;
    // 0x04000815
    System.Net.IWebProxy m_proxy;
    // 0x04000816
    System.Threading.ManualResetEvent m_readerEvent;
    // 0x04000817
    bool m_readPending;
    // 0x04000818
    System.Net.WebResponse m_response;
    // 0x04000819
    System.IO.Stream m_stream;
    // 0x0400081A
    bool m_syncHint;
    // 0x0400081B
    int m_timeout;
    // 0x0400081C
    System.Uri m_uri;
    // 0x0400081D
    bool m_writePending;
    // 0x0400081E
    bool m_writing;
    // 0x0400081F
    System.Net.LazyAsyncResult m_WriteAResult;
    // 0x04000820
    System.Net.LazyAsyncResult m_ReadAResult;
    // 0x04000821
    int m_Aborted;
    // 0x06000C54  slot 65535  RVA 0x032B5498
    internal void .ctor(System.Uri uri);
    // 0x06000C55  slot 65535  RVA 0x032B5614
    protected void .ctor(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext);
    // 0x06000C56  slot 6  RVA 0x032B5974
    private virtual sealed void System.Runtime.Serialization.ISerializable.GetObjectData(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext);
    // 0x06000C57  slot 7  RVA 0x032B5980
    protected virtual void GetObjectData(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext);
    // 0x06000C58  slot 65535  RVA 0x032B5C2C
    internal bool get_Aborted();
    // 0x06000C59  slot 13  RVA 0x032B5C3C
    public virtual long get_ContentLength();
    // 0x06000C5A  slot 14  RVA 0x032B5C44
    public virtual System.Net.ICredentials get_Credentials();
    // 0x06000C5B  slot 15  RVA 0x032B5C4C
    public virtual void set_Credentials(System.Net.ICredentials value);
    // 0x06000C5C  slot 12  RVA 0x032B5C54
    public virtual System.Net.WebHeaderCollection get_Headers();
    // 0x06000C5D  slot 9  RVA 0x032B5C5C
    public virtual string get_Method();
    // 0x06000C5E  slot 10  RVA 0x032B5C64
    public virtual void set_Method(string value);
    // 0x06000C5F  slot 17  RVA 0x032B5D44
    public virtual System.Net.IWebProxy get_Proxy();
    // 0x06000C60  slot 18  RVA 0x032B5D4C
    public virtual void set_Proxy(System.Net.IWebProxy value);
    // 0x06000C61  slot 19  RVA 0x032B5D54
    public virtual int get_Timeout();
    // 0x06000C62  slot 11  RVA 0x032B5D5C
    public virtual System.Uri get_RequestUri();
    // 0x06000C63  slot 21  RVA 0x032B5D64
    public virtual System.IAsyncResult BeginGetResponse(System.AsyncCallback callback, object state);
    // 0x06000C64  slot 22  RVA 0x032B60A0
    public virtual System.Net.WebResponse EndGetResponse(System.IAsyncResult asyncResult);
    // 0x06000C65  slot 20  RVA 0x032B639C
    public virtual System.Net.WebResponse GetResponse();
    // 0x06000C66  slot 65535  RVA 0x032B671C
    private static void GetRequestStreamCallback(object state);
    // 0x06000C67  slot 65535  RVA 0x032B69E4
    private static void GetResponseCallback(object state);
    // 0x06000C68  slot 65535  RVA 0x032B6FBC
    internal void UnblockReader();
    // 0x06000C69  slot 16  RVA 0x032B7088
    public virtual bool get_UseDefaultCredentials();
    // 0x06000C6A  slot 24  RVA 0x032B70B4
    public virtual void Abort();
    // 0x06000C6B  slot 65535  RVA 0x032B745C
    private static void .cctor();
    // 0x17000262
    public T Aborted { get; set; }
    // 0x17000263
    public T ContentLength { get; set; }
    // 0x17000264
    public T Credentials { get; set; }
    // 0x17000265
    public T Headers { get; set; }
    // 0x17000266
    public T Method { get; set; }
    // 0x17000267
    public T Proxy { get; set; }
    // 0x17000268
    public ArrayType Timeout { get; set; }
    // 0x17000269
    public FieldType RequestUri { get; set; }
    // 0x1700026A
    public ReturnType UseDefaultCredentials { get; set; }
  }
}

namespace System.Net
{
  // token 0x02000222
  internal class FileWebRequestCreator
  {
    // 0x06000C6C  slot 65535  RVA 0x032B7530
    internal void .ctor();
    // 0x06000C6D  slot 4  RVA 0x032B7538
    public virtual sealed System.Net.WebRequest Create(System.Uri uri);
  }
}

namespace System.Net
{
  // token 0x02000223
  internal sealed class FileWebStream : System.IO.FileStream
  {
    // 0x04000822
    System.Net.FileWebRequest m_request;
    // 0x06000C6E  slot 65535  RVA 0x032B693C
    public void .ctor(System.Net.FileWebRequest request, string path, System.IO.FileMode mode, System.IO.FileAccess access, System.IO.FileShare sharing);
    // 0x06000C6F  slot 65535  RVA 0x032B7594
    public void .ctor(System.Net.FileWebRequest request, string path, System.IO.FileMode mode, System.IO.FileAccess access, System.IO.FileShare sharing, int length, bool async);
    // 0x06000C70  slot 19  RVA 0x032B7D50
    protected virtual void Dispose(bool disposing);
    // 0x06000C71  slot 35  RVA 0x032B7DD0
    private virtual sealed void System.Net.ICloseEx.CloseEx(System.Net.CloseExState closeState);
    // 0x06000C72  slot 30  RVA 0x032B7E10
    public virtual int Read(byte[] buffer, int offset, int size);
    // 0x06000C73  slot 32  RVA 0x032B7F70
    public virtual void Write(byte[] buffer, int offset, int size);
    // 0x06000C74  slot 22  RVA 0x032B804C
    public virtual System.IAsyncResult BeginRead(byte[] buffer, int offset, int size, System.AsyncCallback callback, object state);
    // 0x06000C75  slot 23  RVA 0x032B8140
    public virtual int EndRead(System.IAsyncResult ar);
    // 0x06000C76  slot 25  RVA 0x032B81F4
    public virtual System.IAsyncResult BeginWrite(byte[] buffer, int offset, int size, System.AsyncCallback callback, object state);
    // 0x06000C77  slot 26  RVA 0x032B82E8
    public virtual void EndWrite(System.IAsyncResult ar);
    // 0x06000C78  slot 65535  RVA 0x032B7EEC
    private void CheckError();
  }
}

namespace System.Net
{
  // token 0x02000224
  public class FileWebResponse : System.Net.WebResponse
  {
    // 0x04000823
    bool m_closed;
    // 0x04000824
    long m_contentLength;
    // 0x04000825
    System.IO.FileAccess m_fileAccess;
    // 0x04000826
    System.Net.WebHeaderCollection m_headers;
    // 0x04000827
    System.IO.Stream m_stream;
    // 0x04000828
    System.Uri m_uri;
    // 0x06000C79  slot 65535  RVA 0x032B6CE0
    internal void .ctor(System.Net.FileWebRequest request, System.Uri uri, System.IO.FileAccess access, bool asyncHint);
    // 0x06000C7A  slot 65535  RVA 0x032B7654
    protected void .ctor(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext);
    // 0x06000C7B  slot 6  RVA 0x032B7864
    private virtual sealed void System.Runtime.Serialization.ISerializable.GetObjectData(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext);
    // 0x06000C7C  slot 8  RVA 0x032B7870
    protected virtual void GetObjectData(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext);
    // 0x06000C7D  slot 13  RVA 0x032B7A2C
    public virtual System.Net.WebHeaderCollection get_Headers();
    // 0x06000C7E  slot 12  RVA 0x032B7AC8
    public virtual System.Uri get_ResponseUri();
    // 0x06000C7F  slot 65535  RVA 0x032B7A50
    private void CheckDisposed();
    // 0x06000C80  slot 9  RVA 0x032B7AEC
    public virtual void Close();
    // 0x06000C81  slot 14  RVA 0x032B7B90
    private virtual sealed void System.Net.ICloseEx.CloseEx(System.Net.CloseExState closeState);
    // 0x06000C82  slot 11  RVA 0x032B7D04
    public virtual System.IO.Stream GetResponseStream();
    // 0x1700026B
    public T Headers { get; set; }
    // 0x1700026C
    public T ResponseUri { get; set; }
  }
}

namespace System.Net
{
  // token 0x02000225
  public interface IWebProxy
  {
    // 0x06000C83  slot 0  no body
    public virtual System.Uri GetProxy(System.Uri destination);
    // 0x06000C84  slot 1  no body
    public virtual bool IsBypassed(System.Uri host);
    // 0x06000C85  slot 2  no body
    public virtual System.Net.ICredentials get_Credentials();
    // 0x1700026D
    public T Credentials { get; set; }
  }
}

namespace System.Net
{
  // token 0x02000226
  public class WebProxy
  {
    // 0x04000829
    bool _UseRegistry;
    // 0x0400082A
    bool _BypassOnLocal;
    // 0x0400082B
    bool m_EnableAutoproxy;
    // 0x0400082C
    System.Uri _ProxyAddress;
    // 0x0400082D
    System.Collections.ArrayList _BypassList;
    // 0x0400082E
    System.Net.ICredentials _Credentials;
    // 0x0400082F
    System.Text.RegularExpressions.Regex[] _RegExBypassList;
    // 0x04000830
    System.Collections.Hashtable _ProxyHostAddresses;
    // 0x04000831
    System.Net.AutoWebProxyScriptEngine m_ScriptEngine;
    // 0x06000C86  slot 65535  RVA 0x027EE300
    public void .ctor();
    // 0x06000C87  slot 65535  RVA 0x027EE314
    public void .ctor(System.Uri Address, bool BypassOnLocal, string[] BypassList, System.Net.ICredentials Credentials);
    // 0x06000C88  slot 6  RVA 0x027EE61C
    public virtual sealed System.Net.ICredentials get_Credentials();
    // 0x06000C89  slot 65535  RVA 0x027EE624
    public bool get_UseDefaultCredentials();
    // 0x06000C8A  slot 65535  RVA 0x027EE6A4
    public void set_UseDefaultCredentials(bool value);
    // 0x06000C8B  slot 4  RVA 0x027EE728
    public virtual sealed System.Uri GetProxy(System.Uri destination);
    // 0x06000C8C  slot 65535  RVA 0x027EE3C8
    private void UpdateRegExList(bool canThrow);
    // 0x06000C8D  slot 65535  RVA 0x027EEB54
    private bool IsMatchInBypassList(System.Uri input);
    // 0x06000C8E  slot 65535  RVA 0x027EED0C
    private bool IsLocal(System.Uri host);
    // 0x06000C8F  slot 65535  RVA 0x027EEE84
    private bool IsLocalInProxyHash(System.Uri host);
    // 0x06000C90  slot 5  RVA 0x027EEF88
    public virtual sealed bool IsBypassed(System.Uri host);
    // 0x06000C91  slot 65535  RVA 0x027EEA74
    private bool IsBypassedManual(System.Uri host);
    // 0x06000C92  slot 65535  RVA 0x027EF1A0
    protected void .ctor(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext);
    // 0x06000C93  slot 7  RVA 0x027EF4CC
    private virtual sealed void System.Runtime.Serialization.ISerializable.GetObjectData(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext);
    // 0x06000C94  slot 8  RVA 0x027EF4D8
    protected virtual void GetObjectData(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext);
    // 0x06000C95  slot 65535  RVA 0x027EF600
    internal System.Net.AutoWebProxyScriptEngine get_ScriptEngine();
    // 0x06000C96  slot 65535  RVA 0x027EF608
    public static System.Net.IWebProxy CreateDefaultProxy();
    // 0x06000C97  slot 65535  RVA 0x027EF678
    internal void .ctor(bool enableAutoproxy);
    // 0x06000C98  slot 65535  RVA 0x027EF4C0
    internal void UnsafeUpdateFromRegistry();
    // 0x06000C99  slot 65535  RVA 0x027EE8D0
    private bool GetProxyAuto(System.Uri destination, System.Uri proxyUri);
    // 0x06000C9A  slot 65535  RVA 0x027EF084
    private bool IsBypassedAuto(System.Uri destination, bool isBypassed);
    // 0x06000C9B  slot 65535  RVA 0x027EF6B0
    private static bool AreAllBypassed(System.Collections.Generic.IEnumerable<string> proxies, bool checkFirstOnly);
    // 0x06000C9C  slot 65535  RVA 0x027EF990
    private static System.Uri ProxyUri(string proxyName);
    // 0x1700026E
    public T Credentials { get; set; }
    // 0x1700026F
    public T UseDefaultCredentials { get; set; }
    // 0x17000270
    public ReturnType ScriptEngine { get; set; }
  }
}

namespace System.Net
{
  // token 0x02000227
  internal class AutoWebProxyScriptEngine
  {
    // 0x06000C9D  slot 65535  RVA 0x038FF1C4
    public bool GetProxies(System.Uri destination, System.Collections.Generic.IList<string> proxyList);
    // 0x06000C9E  slot 65535  RVA 0x038FF1D0
    public bool GetProxies(System.Uri destination, System.Collections.Generic.IList<string> proxyList, int syncStatus);
  }
}

  // token 0x0200022A
  internal sealed interface HTTP_REQUEST_HEADER_ID
  {
    // 0x04000833
    string[] m_Strings;
    // 0x06000CA0  slot 65535  RVA 0x0283DEAC
    internal static string ToString(int position);
    // 0x06000CA1  slot 65535  RVA 0x0283DF3C
    private static void .cctor();
  }

  // token 0x02000229
  internal sealed interface HttpApi
  {
    // 0x04000832
    string[] m_Strings;
    // 0x06000C9F  slot 65535  RVA 0x028279F8
    private static void .cctor();
  }

  // token 0x0200022B
  internal sealed interface SecureStringHelper
  {
    // 0x06000CA2  slot 65535  RVA 0x02828210
    internal static string CreateString(System.Security.SecureString secureString);
    // 0x06000CA3  slot 65535  RVA 0x0282838C
    internal static System.Security.SecureString CreateSecureString(string plainString);
  }

namespace System.Net
{
  // token 0x02000228
  internal sealed interface UnsafeNclNativeMethods
  {
  }
}

namespace System.Net
{
  // token 0x0200022C
  internal sealed interface Logging
  {
    // 0x04000834
    bool On;
  }
}

  // token 0x0200022E
  private class CallbackContext
  {
    // 0x04000837
    object request;
    // 0x04000838
    System.Security.Cryptography.X509Certificates.X509Certificate certificate;
    // 0x04000839
    System.Security.Cryptography.X509Certificates.X509Chain chain;
    // 0x0400083A
    System.Net.Security.SslPolicyErrors sslPolicyErrors;
    // 0x0400083B
    bool result;
    // 0x06000CA7  slot 65535  RVA 0x021A82A0
    internal void .ctor(object request, System.Security.Cryptography.X509Certificates.X509Certificate certificate, System.Security.Cryptography.X509Certificates.X509Chain chain, System.Net.Security.SslPolicyErrors sslPolicyErrors);
  }

namespace System.Net
{
  // token 0x0200022D
  internal class ServerCertValidationCallback
  {
    // 0x04000835
    System.Net.Security.RemoteCertificateValidationCallback m_ValidationCallback;
    // 0x04000836
    System.Threading.ExecutionContext m_Context;
    // 0x06000CA4  slot 65535  RVA 0x02FC6C34
    internal void .ctor(System.Net.Security.RemoteCertificateValidationCallback validationCallback);
    // 0x06000CA5  slot 65535  RVA 0x02FC6CB8
    internal void Callback(object state);
    // 0x06000CA6  slot 65535  RVA 0x02FC6D64
    internal bool Invoke(object request, System.Security.Cryptography.X509Certificates.X509Certificate certificate, System.Security.Cryptography.X509Certificates.X509Chain chain, System.Net.Security.SslPolicyErrors sslPolicyErrors);
  }
}

namespace System.Net
{
  // token 0x0200022F
  public class AuthenticationManager
  {
    // 0x0400083C
    System.Collections.ArrayList modules;
    // 0x0400083D
    object locker;
    // 0x0400083E
    System.Net.ICredentialPolicy credential_policy;
    // 0x06000CA8  slot 65535  RVA 0x038FDEEC
    private static void EnsureModules();
    // 0x06000CA9  slot 65535  RVA 0x038FE184
    public static System.Net.Authorization Authenticate(string challenge, System.Net.WebRequest request, System.Net.ICredentials credentials);
    // 0x06000CAA  slot 65535  RVA 0x038FE290
    private static System.Net.Authorization DoAuthenticate(string challenge, System.Net.WebRequest request, System.Net.ICredentials credentials);
    // 0x06000CAB  slot 65535  RVA 0x038FE718
    public static System.Net.Authorization PreAuthenticate(System.Net.WebRequest request, System.Net.ICredentials credentials);
    // 0x06000CAC  slot 65535  RVA 0x038FEBEC
    private static void .cctor();
  }
}

namespace System.Net
{
  // token 0x02000230
  internal class BasicClient
  {
    // 0x06000CAD  slot 4  RVA 0x038FFB10
    public virtual sealed System.Net.Authorization Authenticate(string challenge, System.Net.WebRequest webRequest, System.Net.ICredentials credentials);
    // 0x06000CAE  slot 65535  RVA 0x038FFF88
    private static byte[] GetBytes(string str);
    // 0x06000CAF  slot 65535  RVA 0x038FFBC0
    private static System.Net.Authorization InternalAuthenticate(System.Net.WebRequest webRequest, System.Net.ICredentials credentials);
    // 0x06000CB0  slot 5  RVA 0x0390003C
    public virtual sealed System.Net.Authorization PreAuthenticate(System.Net.WebRequest webRequest, System.Net.ICredentials credentials);
    // 0x06000CB1  slot 6  RVA 0x03900048
    public virtual sealed string get_AuthenticationType();
    // 0x06000CB2  slot 65535  RVA 0x038FE17C
    public void .ctor();
    // 0x17000271
    public T AuthenticationType { get; set; }
  }
}

namespace System.Net
{
  // token 0x02000231
  public sealed class BindIPEndPoint : System.MulticastDelegate
  {
    // 0x06000CB3  slot 65535  RVA 0x0390008C
    public void .ctor(object object, System.IntPtr method);
    // 0x06000CB4  slot 13  RVA 0x039000EC
    public virtual System.Net.IPEndPoint Invoke(System.Net.ServicePoint servicePoint, System.Net.IPEndPoint remoteEndPoint, int retryCount);
    // 0x06000CB5  slot 14  RVA 0x039004AC
    public virtual System.IAsyncResult BeginInvoke(System.Net.ServicePoint servicePoint, System.Net.IPEndPoint remoteEndPoint, int retryCount, System.AsyncCallback callback, object object);
    // 0x06000CB6  slot 15  RVA 0x03900548
    public virtual System.Net.IPEndPoint EndInvoke(System.IAsyncResult result);
  }
}

  // token 0x02000233
  private class ReadBufferState
  {
    // 0x04000843
    byte[] Buffer;
    // 0x04000844
    int Offset;
    // 0x04000845
    int Count;
    // 0x04000846
    int InitialCount;
    // 0x04000847
    System.Net.HttpStreamAsyncResult Ares;
    // 0x06000CBD  slot 65535  RVA 0x02199F64
    public void .ctor(byte[] buffer, int offset, int count, System.Net.HttpStreamAsyncResult ares);
  }

namespace System.Net
{
  // token 0x02000232
  internal class ChunkedInputStream : System.Net.RequestStream
  {
    // 0x0400083F
    bool disposed;
    // 0x04000840
    System.Net.MonoChunkStream decoder;
    // 0x04000841
    System.Net.HttpListenerContext context;
    // 0x04000842
    bool no_more_data;
    // 0x06000CB7  slot 65535  RVA 0x03908858
    public void .ctor(System.Net.HttpListenerContext context, System.IO.Stream stream, byte[] buffer, int offset, int length);
    // 0x06000CB8  slot 30  RVA 0x03908964
    public virtual int Read(byte[] buffer, int offset, int count);
    // 0x06000CB9  slot 22  RVA 0x039089AC
    public virtual System.IAsyncResult BeginRead(byte[] buffer, int offset, int count, System.AsyncCallback cback, object state);
    // 0x06000CBA  slot 65535  RVA 0x03908CB4
    private void OnRead(System.IAsyncResult base_ares);
    // 0x06000CBB  slot 23  RVA 0x03909078
    public virtual int EndRead(System.IAsyncResult ares);
    // 0x06000CBC  slot 18  RVA 0x03909320
    public virtual void Close();
  }
}

namespace System.Net
{
  // token 0x02000234
  public sealed enum DecompressionMethods
  {
    // 0x04000848
    int value__;
    // 0x04000849
    System.Net.DecompressionMethods None;
    // 0x0400084A
    System.Net.DecompressionMethods GZip;
    // 0x0400084B
    System.Net.DecompressionMethods Deflate;
  }
}

namespace System.Net
{
  // token 0x02000235
  internal class DefaultCertificatePolicy
  {
  }
}

namespace System.Net
{
  // token 0x02000236
  internal class DigestHeaderParser
  {
    // 0x0400084C
    string header;
    // 0x0400084D
    int length;
    // 0x0400084E
    int pos;
    // 0x0400084F
    string[] keywords;
    // 0x04000850
    string[] values;
    // 0x06000CBE  slot 65535  RVA 0x032AB184
    public void .ctor(string header);
    // 0x06000CBF  slot 65535  RVA 0x032AB244
    public string get_Realm();
    // 0x06000CC0  slot 65535  RVA 0x032AB278
    public string get_Opaque();
    // 0x06000CC1  slot 65535  RVA 0x032AB2B0
    public string get_Nonce();
    // 0x06000CC2  slot 65535  RVA 0x032AB2E8
    public string get_Algorithm();
    // 0x06000CC3  slot 65535  RVA 0x032AB320
    public string get_QOP();
    // 0x06000CC4  slot 65535  RVA 0x032AB358
    public bool Parse();
    // 0x06000CC5  slot 65535  RVA 0x032AB6F0
    private void SkipWhitespace();
    // 0x06000CC6  slot 65535  RVA 0x032AB77C
    private string GetKey();
    // 0x06000CC7  slot 65535  RVA 0x032AB554
    private bool GetKeywordAndValue(string key, string value);
    // 0x06000CC8  slot 65535  RVA 0x032AB810
    private static void .cctor();
    // 0x17000272
    public T Realm { get; set; }
    // 0x17000273
    public T Opaque { get; set; }
    // 0x17000274
    public T Nonce { get; set; }
    // 0x17000275
    public T Algorithm { get; set; }
    // 0x17000276
    public T QOP { get; set; }
  }
}

namespace System.Net
{
  // token 0x02000237
  internal class DigestSession
  {
    // 0x04000851
    System.Security.Cryptography.RandomNumberGenerator rng;
    // 0x04000852
    System.DateTime lastUse;
    // 0x04000853
    int _nc;
    // 0x04000854
    System.Security.Cryptography.HashAlgorithm hash;
    // 0x04000855
    System.Net.DigestHeaderParser parser;
    // 0x04000856
    string _cnonce;
    // 0x06000CC9  slot 65535  RVA 0x032AB9DC
    private static void .cctor();
    // 0x06000CCA  slot 65535  RVA 0x032AA7D4
    public void .ctor();
    // 0x06000CCB  slot 65535  RVA 0x032ABA30
    public string get_Algorithm();
    // 0x06000CCC  slot 65535  RVA 0x032ABA48
    public string get_Realm();
    // 0x06000CCD  slot 65535  RVA 0x032AA934
    public string get_Nonce();
    // 0x06000CCE  slot 65535  RVA 0x032ABA60
    public string get_Opaque();
    // 0x06000CCF  slot 65535  RVA 0x032ABA78
    public string get_QOP();
    // 0x06000CD0  slot 65535  RVA 0x032ABA90
    public string get_CNonce();
    // 0x06000CD1  slot 65535  RVA 0x032AA850
    public bool Parse(string challenge);
    // 0x06000CD2  slot 65535  RVA 0x032ABBA0
    private string HashToHexString(string toBeHashed);
    // 0x06000CD3  slot 65535  RVA 0x032ABD00
    private string HA1(string username, string password);
    // 0x06000CD4  slot 65535  RVA 0x032ABE28
    private string HA2(System.Net.HttpWebRequest webRequest);
    // 0x06000CD5  slot 65535  RVA 0x032ABF04
    private string Response(string username, string password, System.Net.HttpWebRequest webRequest);
    // 0x06000CD6  slot 65535  RVA 0x032AA94C
    public System.Net.Authorization Authenticate(System.Net.WebRequest webRequest, System.Net.ICredentials credentials);
    // 0x06000CD7  slot 65535  RVA 0x032AC068
    public System.DateTime get_LastUse();
    // 0x17000277
    public T Algorithm { get; set; }
    // 0x17000278
    public T Realm { get; set; }
    // 0x17000279
    public T Nonce { get; set; }
    // 0x1700027A
    public T Opaque { get; set; }
    // 0x1700027B
    public T QOP { get; set; }
    // 0x1700027C
    public T CNonce { get; set; }
    // 0x1700027D
    public FieldType LastUse { get; set; }
  }
}

namespace System.Net
{
  // token 0x02000238
  internal class DigestClient
  {
    // 0x04000857
    System.Collections.Hashtable cache;
    // 0x06000CD8  slot 65535  RVA 0x032A9B7C
    private static System.Collections.Hashtable get_Cache();
    // 0x06000CD9  slot 65535  RVA 0x032A9D04
    private static void CheckExpired(int count);
    // 0x06000CDA  slot 4  RVA 0x032AA518
    public virtual sealed System.Net.Authorization Authenticate(string challenge, System.Net.WebRequest webRequest, System.Net.ICredentials credentials);
    // 0x06000CDB  slot 5  RVA 0x032AAF18
    public virtual sealed System.Net.Authorization PreAuthenticate(System.Net.WebRequest webRequest, System.Net.ICredentials credentials);
    // 0x06000CDC  slot 6  RVA 0x032AB0B8
    public virtual sealed string get_AuthenticationType();
    // 0x06000CDD  slot 65535  RVA 0x032AB0FC
    public void .ctor();
    // 0x06000CDE  slot 65535  RVA 0x032AB104
    private static void .cctor();
    // 0x1700027E
    public T Cache { get; set; }
    // 0x1700027F
    public T AuthenticationType { get; set; }
  }
}

  // token 0x0200023A
  private sealed class GetHostAddressesCallback : System.MulticastDelegate
  {
    // 0x06000CED  slot 65535  RVA 0x0219B3DC
    public void .ctor(object object, System.IntPtr method);
    // 0x06000CEE  slot 13  RVA 0x0219B43C
    public virtual System.Net.IPAddress[] Invoke(string hostName);
    // 0x06000CEF  slot 14  RVA 0x0219B7BC
    public virtual System.IAsyncResult BeginInvoke(string hostName, System.AsyncCallback callback, object object);
    // 0x06000CF0  slot 15  RVA 0x0219B7E0
    public virtual System.Net.IPAddress[] EndInvoke(System.IAsyncResult result);
  }

namespace System.Net
{
  // token 0x02000239
  public sealed interface Dns
  {
    // 0x06000CDF  slot 65535  RVA 0x032AC2E4
    public static System.IAsyncResult BeginGetHostAddresses(string hostNameOrAddress, System.AsyncCallback requestCallback, object state);
    // 0x06000CE0  slot 65535  RVA 0x032AC468
    public static System.Net.IPAddress[] EndGetHostAddresses(System.IAsyncResult asyncResult);
    // 0x06000CE1  slot 65535  RVA 0x032AC574
    private static bool GetHostByName_internal(string host, string h_name, string[] h_aliases, string[] h_addr_list, int hint);
    // 0x06000CE2  slot 65535  RVA 0x032AC578
    private static bool GetHostByAddr_internal(string addr, string h_name, string[] h_aliases, string[] h_addr_list, int hint);
    // 0x06000CE3  slot 65535  RVA 0x032AC57C
    private static bool GetHostName_internal(string h_name);
    // 0x06000CE4  slot 65535  RVA 0x032AC580
    private static void Error_11001(string hostName);
    // 0x06000CE5  slot 65535  RVA 0x032AC5E8
    private static System.Net.IPHostEntry hostent_to_IPHostEntry(string originalHostName, string h_name, string[] h_aliases, string[] h_addrlist);
    // 0x06000CE6  slot 65535  RVA 0x032AC940
    private static System.Net.IPHostEntry GetHostByAddressFromString(string address, bool parse);
    // 0x06000CE7  slot 65535  RVA 0x032ACA80
    public static System.Net.IPHostEntry GetHostEntry(string hostNameOrAddress);
    // 0x06000CE8  slot 65535  RVA 0x032ACC00
    public static System.Net.IPHostEntry GetHostEntry(System.Net.IPAddress address);
    // 0x06000CE9  slot 65535  RVA 0x032ACD68
    public static System.Net.IPAddress[] GetHostAddresses(string hostNameOrAddress);
    // 0x06000CEA  slot 65535  RVA 0x032ACC74
    public static System.Net.IPHostEntry GetHostByName(string hostName);
    // 0x06000CEB  slot 65535  RVA 0x032ACF58
    public static string GetHostName();
    // 0x06000CEC  slot 65535  RVA 0x032ACF90
    public static System.Threading.Tasks.Task<System.Net.IPAddress[]> GetHostAddressesAsync(string hostNameOrAddress);
  }
}

namespace System.Net
{
  // token 0x0200023B
  internal sealed class EndPointListener
  {
    // 0x04000858
    System.Net.HttpListener listener;
    // 0x04000859
    System.Net.IPEndPoint endpoint;
    // 0x0400085A
    System.Net.Sockets.Socket sock;
    // 0x0400085B
    System.Collections.Hashtable prefixes;
    // 0x0400085C
    System.Collections.ArrayList unhandled;
    // 0x0400085D
    System.Collections.ArrayList all;
    // 0x0400085E
    System.Security.Cryptography.X509Certificates.X509Certificate cert;
    // 0x0400085F
    bool secure;
    // 0x04000860
    System.Collections.Generic.Dictionary<System.Net.HttpConnection, System.Net.HttpConnection> unregistered;
    // 0x06000CF1  slot 65535  RVA 0x032AED94
    public void .ctor(System.Net.HttpListener listener, System.Net.IPAddress addr, int port, bool secure);
    // 0x06000CF2  slot 65535  RVA 0x032AF138
    internal System.Net.HttpListener get_Listener();
    // 0x06000CF3  slot 65535  RVA 0x032AEFE0
    private static void Accept(System.Net.Sockets.Socket socket, System.Net.Sockets.SocketAsyncEventArgs e, System.Net.Sockets.Socket accepted);
    // 0x06000CF4  slot 65535  RVA 0x032AF140
    private static void ProcessAccept(System.Net.Sockets.SocketAsyncEventArgs args);
    // 0x06000CF5  slot 65535  RVA 0x032AF398
    private static void OnAccept(object sender, System.Net.Sockets.SocketAsyncEventArgs e);
    // 0x06000CF6  slot 65535  RVA 0x032AF3A0
    internal void RemoveConnection(System.Net.HttpConnection conn);
    // 0x06000CF7  slot 65535  RVA 0x032AF4A8
    public bool BindContext(System.Net.HttpListenerContext context);
    // 0x06000CF8  slot 65535  RVA 0x032AFAE8
    public void UnbindContext(System.Net.HttpListenerContext context);
    // 0x06000CF9  slot 65535  RVA 0x032AF500
    private System.Net.HttpListener SearchListener(System.Uri uri, System.Net.ListenerPrefix prefix);
    // 0x06000CFA  slot 65535  RVA 0x032AFB14
    private System.Net.HttpListener MatchFromList(string host, string path, System.Collections.ArrayList list, System.Net.ListenerPrefix prefix);
    // 0x06000CFB  slot 65535  RVA 0x032AFE04
    private void AddSpecial(System.Collections.ArrayList coll, System.Net.ListenerPrefix prefix);
    // 0x06000CFC  slot 65535  RVA 0x032B0104
    private bool RemoveSpecial(System.Collections.ArrayList coll, System.Net.ListenerPrefix prefix);
    // 0x06000CFD  slot 65535  RVA 0x032B0200
    private void CheckIfRemove();
    // 0x06000CFE  slot 65535  RVA 0x032B055C
    public void Close();
    // 0x06000CFF  slot 65535  RVA 0x032B0824
    public void AddPrefix(System.Net.ListenerPrefix prefix, System.Net.HttpListener listener);
    // 0x06000D00  slot 65535  RVA 0x032B0B84
    public void RemovePrefix(System.Net.ListenerPrefix prefix, System.Net.HttpListener listener);
    // 0x17000280
    public T Listener { get; set; }
  }
}

namespace System.Net
{
  // token 0x0200023C
  internal sealed class EndPointManager
  {
    // 0x04000861
    System.Collections.Hashtable ip_to_endpoints;
    // 0x06000D01  slot 65535  RVA 0x032B0E28
    public static void AddListener(System.Net.HttpListener listener);
    // 0x06000D02  slot 65535  RVA 0x032B17EC
    public static void AddPrefix(string prefix, System.Net.HttpListener listener);
    // 0x06000D03  slot 65535  RVA 0x032B1548
    private static void AddPrefixInternal(string p, System.Net.HttpListener listener);
    // 0x06000D04  slot 65535  RVA 0x032B1920
    private static System.Net.EndPointListener GetEPListener(string host, int port, System.Net.HttpListener listener, bool secure);
    // 0x06000D05  slot 65535  RVA 0x032B02D8
    public static void RemoveEndPoint(System.Net.EndPointListener epl, System.Net.IPEndPoint ep);
    // 0x06000D06  slot 65535  RVA 0x032B1D64
    public static void RemoveListener(System.Net.HttpListener listener);
    // 0x06000D07  slot 65535  RVA 0x032B16B8
    public static void RemovePrefix(string prefix, System.Net.HttpListener listener);
    // 0x06000D08  slot 65535  RVA 0x032B2094
    private static void RemovePrefixInternal(string prefix, System.Net.HttpListener listener);
    // 0x06000D09  slot 65535  RVA 0x032B21C8
    private static void .cctor();
  }
}

namespace System.Net
{
  // token 0x0200023D
  internal class FtpAsyncResult
  {
    // 0x04000862
    System.Net.FtpWebResponse response;
    // 0x04000863
    System.Threading.ManualResetEvent waitHandle;
    // 0x04000864
    System.Exception exception;
    // 0x04000865
    System.AsyncCallback callback;
    // 0x04000866
    System.IO.Stream stream;
    // 0x04000867
    object state;
    // 0x04000868
    bool completed;
    // 0x04000869
    bool synch;
    // 0x0400086A
    object locker;
    // 0x06000D0A  slot 65535  RVA 0x032B839C
    public void .ctor(System.AsyncCallback callback, object state);
    // 0x06000D0B  slot 6  RVA 0x032B841C
    public virtual sealed object get_AsyncState();
    // 0x06000D0C  slot 5  RVA 0x032B8424
    public virtual sealed System.Threading.WaitHandle get_AsyncWaitHandle();
    // 0x06000D0D  slot 7  RVA 0x032B8534
    public virtual sealed bool get_CompletedSynchronously();
    // 0x06000D0E  slot 4  RVA 0x032B853C
    public virtual sealed bool get_IsCompleted();
    // 0x06000D0F  slot 65535  RVA 0x032B860C
    internal bool get_GotException();
    // 0x06000D10  slot 65535  RVA 0x032B861C
    internal System.Exception get_Exception();
    // 0x06000D11  slot 65535  RVA 0x032B8624
    internal System.Net.FtpWebResponse get_Response();
    // 0x06000D12  slot 65535  RVA 0x032B862C
    internal void set_Stream(System.IO.Stream value);
    // 0x06000D13  slot 65535  RVA 0x032B8634
    internal bool WaitUntilComplete(int timeout, bool exitContext);
    // 0x06000D14  slot 65535  RVA 0x032B869C
    internal void SetCompleted(bool synch, System.Exception exc, System.Net.FtpWebResponse response);
    // 0x06000D15  slot 65535  RVA 0x032B882C
    internal void SetCompleted(bool synch, System.Net.FtpWebResponse response);
    // 0x06000D16  slot 65535  RVA 0x032B883C
    internal void SetCompleted(bool synch, System.Exception exc);
    // 0x06000D17  slot 65535  RVA 0x032B878C
    internal void DoCallback();
    // 0x17000281
    public T AsyncState { get; set; }
    // 0x17000282
    public T AsyncWaitHandle { get; set; }
    // 0x17000283
    public T CompletedSynchronously { get; set; }
    // 0x17000284
    public T IsCompleted { get; set; }
    // 0x17000285
    public T GotException { get; set; }
    // 0x17000286
    public T Exception { get; set; }
    // 0x17000287
    public T Response { get; set; }
    // 0x17000288
    public void Stream { get; set; }
  }
}

  // token 0x0200023F
  private sealed class WriteDelegate : System.MulticastDelegate
  {
    // 0x06000D2F  slot 65535  RVA 0x0219BCE8
    public void .ctor(object object, System.IntPtr method);
    // 0x06000D30  slot 13  RVA 0x0219BD48
    public virtual void Invoke(byte[] buffer, int offset, int size);
    // 0x06000D31  slot 14  RVA 0x0219C100
    public virtual System.IAsyncResult BeginInvoke(byte[] buffer, int offset, int size, System.AsyncCallback callback, object object);
    // 0x06000D32  slot 15  RVA 0x0219C1B0
    public virtual void EndInvoke(System.IAsyncResult result);
  }

  // token 0x02000240
  private sealed class ReadDelegate : System.MulticastDelegate
  {
    // 0x06000D33  slot 65535  RVA 0x0219B7EC
    public void .ctor(object object, System.IntPtr method);
    // 0x06000D34  slot 13  RVA 0x0219B84C
    public virtual int Invoke(byte[] buffer, int offset, int size);
    // 0x06000D35  slot 14  RVA 0x0219BC0C
    public virtual System.IAsyncResult BeginInvoke(byte[] buffer, int offset, int size, System.AsyncCallback callback, object object);
    // 0x06000D36  slot 15  RVA 0x0219BCBC
    public virtual int EndInvoke(System.IAsyncResult result);
  }

namespace System.Net
{
  // token 0x0200023E
  internal class FtpDataStream : System.IO.Stream
  {
    // 0x0400086B
    System.Net.FtpWebRequest request;
    // 0x0400086C
    System.IO.Stream networkStream;
    // 0x0400086D
    bool disposed;
    // 0x0400086E
    bool isRead;
    // 0x0400086F
    int totalRead;
    // 0x06000D18  slot 65535  RVA 0x032B8848
    internal void .ctor(System.Net.FtpWebRequest request, System.IO.Stream stream, bool isRead);
    // 0x06000D19  slot 7  RVA 0x032B8924
    public virtual bool get_CanRead();
    // 0x06000D1A  slot 9  RVA 0x032B892C
    public virtual bool get_CanWrite();
    // 0x06000D1B  slot 8  RVA 0x032B893C
    public virtual bool get_CanSeek();
    // 0x06000D1C  slot 10  RVA 0x032B8944
    public virtual long get_Length();
    // 0x06000D1D  slot 11  RVA 0x032B8984
    public virtual long get_Position();
    // 0x06000D1E  slot 12  RVA 0x032B89C4
    public virtual void set_Position(long value);
    // 0x06000D1F  slot 18  RVA 0x032B8A04
    public virtual void Close();
    // 0x06000D20  slot 20  RVA 0x032B8A18
    public virtual void Flush();
    // 0x06000D21  slot 28  RVA 0x032B8A1C
    public virtual long Seek(long offset, System.IO.SeekOrigin origin);
    // 0x06000D22  slot 29  RVA 0x032B8A5C
    public virtual void SetLength(long value);
    // 0x06000D23  slot 65535  RVA 0x032B8A9C
    private int ReadInternal(byte[] buffer, int offset, int size);
    // 0x06000D24  slot 22  RVA 0x032B8D24
    public virtual System.IAsyncResult BeginRead(byte[] buffer, int offset, int size, System.AsyncCallback cb, object state);
    // 0x06000D25  slot 23  RVA 0x032B8F4C
    public virtual int EndRead(System.IAsyncResult asyncResult);
    // 0x06000D26  slot 30  RVA 0x032B9090
    public virtual int Read(byte[] buffer, int offset, int size);
    // 0x06000D27  slot 65535  RVA 0x032B927C
    private void WriteInternal(byte[] buffer, int offset, int size);
    // 0x06000D28  slot 25  RVA 0x032B9384
    public virtual System.IAsyncResult BeginWrite(byte[] buffer, int offset, int size, System.AsyncCallback cb, object state);
    // 0x06000D29  slot 26  RVA 0x032B9534
    public virtual void EndWrite(System.IAsyncResult asyncResult);
    // 0x06000D2A  slot 32  RVA 0x032B9678
    public virtual void Write(byte[] buffer, int offset, int size);
    // 0x06000D2B  slot 1  RVA 0x032B9864
    protected virtual void Finalize();
    // 0x06000D2C  slot 6  RVA 0x032B98DC
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000D2D  slot 19  RVA 0x032B9958
    protected virtual void Dispose(bool disposing);
    // 0x06000D2E  slot 65535  RVA 0x032B8ED4
    private void CheckDisposed();
    // 0x17000289
    public T CanRead { get; set; }
    // 0x1700028A
    public T CanWrite { get; set; }
    // 0x1700028B
    public T CanSeek { get; set; }
    // 0x1700028C
    public T Length { get; set; }
    // 0x1700028D
    public T Position { get; set; }
  }
}

namespace System.Net
{
  // token 0x02000241
  internal class FtpRequestCreator
  {
    // 0x06000D37  slot 4  RVA 0x032B99C8
    public virtual sealed System.Net.WebRequest Create(System.Uri uri);
    // 0x06000D38  slot 65535  RVA 0x032B9B10
    public void .ctor();
  }
}

namespace System.Net
{
  // token 0x02000242
  internal class FtpStatus
  {
    // 0x04000870
    System.Net.FtpStatusCode statusCode;
    // 0x04000871
    string statusDescription;
    // 0x06000D39  slot 65535  RVA 0x032B9B18
    public void .ctor(System.Net.FtpStatusCode statusCode, string statusDescription);
    // 0x06000D3A  slot 65535  RVA 0x032B9B54
    public System.Net.FtpStatusCode get_StatusCode();
    // 0x06000D3B  slot 65535  RVA 0x032B9B5C
    public string get_StatusDescription();
    // 0x1700028E
    public T StatusCode { get; set; }
    // 0x1700028F
    public T StatusDescription { get; set; }
  }
}

  // token 0x02000244
  private sealed enum RequestState
  {
    // 0x0400088F
    int value__;
    // 0x04000890
    RequestState Before;
    // 0x04000891
    RequestState Scheduled;
    // 0x04000892
    RequestState Connecting;
    // 0x04000893
    RequestState Authenticating;
    // 0x04000894
    RequestState OpeningData;
    // 0x04000895
    RequestState TransferInProgress;
    // 0x04000896
    RequestState Finished;
    // 0x04000897
    RequestState Aborted;
    // 0x04000898
    RequestState Error;
  }

namespace System.Net
{
  // token 0x02000243
  public sealed class FtpWebRequest : System.Net.WebRequest
  {
    // 0x04000872
    System.Uri requestUri;
    // 0x04000873
    string file_name;
    // 0x04000874
    System.Net.ServicePoint servicePoint;
    // 0x04000875
    System.IO.Stream origDataStream;
    // 0x04000876
    System.IO.Stream dataStream;
    // 0x04000877
    System.IO.Stream controlStream;
    // 0x04000878
    System.IO.StreamReader controlReader;
    // 0x04000879
    System.Net.NetworkCredential credentials;
    // 0x0400087A
    System.Net.IPHostEntry hostEntry;
    // 0x0400087B
    System.Net.IPEndPoint localEndPoint;
    // 0x0400087C
    System.Net.IPEndPoint remoteEndPoint;
    // 0x0400087D
    System.Net.IWebProxy proxy;
    // 0x0400087E
    int timeout;
    // 0x0400087F
    int rwTimeout;
    // 0x04000880
    long offset;
    // 0x04000881
    bool binary;
    // 0x04000882
    bool enableSsl;
    // 0x04000883
    bool usePassive;
    // 0x04000884
    bool keepAlive;
    // 0x04000885
    string method;
    // 0x04000886
    string renameTo;
    // 0x04000887
    object locker;
    // 0x04000888
    RequestState requestState;
    // 0x04000889
    System.Net.FtpAsyncResult asyncResult;
    // 0x0400088A
    System.Net.FtpWebResponse ftpResponse;
    // 0x0400088B
    System.IO.Stream requestStream;
    // 0x0400088C
    string initial_path;
    // 0x0400088D
    string[] supportedCommands;
    // 0x0400088E
    System.Text.Encoding dataEncoding;
    // 0x06000D3C  slot 65535  RVA 0x032B9A24
    internal void .ctor(System.Uri uri);
    // 0x06000D3D  slot 65535  RVA 0x032B9C24
    private static System.Exception GetMustImplement();
    // 0x06000D3E  slot 13  RVA 0x032B9C7C
    public virtual long get_ContentLength();
    // 0x06000D3F  slot 14  RVA 0x032B9C84
    public virtual System.Net.ICredentials get_Credentials();
    // 0x06000D40  slot 15  RVA 0x032B9C8C
    public virtual void set_Credentials(System.Net.ICredentials value);
    // 0x06000D41  slot 65535  RVA 0x032B9DD4
    public bool get_EnableSsl();
    // 0x06000D42  slot 12  RVA 0x032B9DDC
    public virtual System.Net.WebHeaderCollection get_Headers();
    // 0x06000D43  slot 9  RVA 0x032B9E40
    public virtual string get_Method();
    // 0x06000D44  slot 10  RVA 0x032B9E48
    public virtual void set_Method(string value);
    // 0x06000D45  slot 17  RVA 0x032B9F88
    public virtual System.Net.IWebProxy get_Proxy();
    // 0x06000D46  slot 18  RVA 0x032B9F90
    public virtual void set_Proxy(System.Net.IWebProxy value);
    // 0x06000D47  slot 65535  RVA 0x032B9FB8
    public int get_ReadWriteTimeout();
    // 0x06000D48  slot 11  RVA 0x032B9FC0
    public virtual System.Uri get_RequestUri();
    // 0x06000D49  slot 65535  RVA 0x032B9FC8
    public System.Net.ServicePoint get_ServicePoint();
    // 0x06000D4A  slot 16  RVA 0x032BA054
    public virtual bool get_UseDefaultCredentials();
    // 0x06000D4B  slot 19  RVA 0x032BA0B8
    public virtual int get_Timeout();
    // 0x06000D4C  slot 65535  RVA 0x032BA0C0
    private string get_DataType();
    // 0x06000D4D  slot 65535  RVA 0x032BA128
    private RequestState get_State();
    // 0x06000D4E  slot 65535  RVA 0x032BA1F0
    private void set_State(RequestState value);
    // 0x06000D4F  slot 24  RVA 0x032BA32C
    public virtual void Abort();
    // 0x06000D50  slot 21  RVA 0x032BA890
    public virtual System.IAsyncResult BeginGetResponse(System.AsyncCallback callback, object state);
    // 0x06000D51  slot 22  RVA 0x032BAB00
    public virtual System.Net.WebResponse EndGetResponse(System.IAsyncResult asyncResult);
    // 0x06000D52  slot 20  RVA 0x032BAC94
    public virtual System.Net.WebResponse GetResponse();
    // 0x06000D53  slot 65535  RVA 0x032B9FCC
    private System.Net.ServicePoint GetServicePoint();
    // 0x06000D54  slot 65535  RVA 0x032BACDC
    private void ResolveHost();
    // 0x06000D55  slot 65535  RVA 0x032BADF8
    private void ProcessRequest();
    // 0x06000D56  slot 65535  RVA 0x032BB8F8
    private void SetType();
    // 0x06000D57  slot 65535  RVA 0x032BBB10
    private string GetRemoteFolderPath(System.Uri uri);
    // 0x06000D58  slot 65535  RVA 0x032BBD10
    private void CWDAndSetFileName(System.Uri uri);
    // 0x06000D59  slot 65535  RVA 0x032BB0AC
    private void ProcessMethod();
    // 0x06000D5A  slot 65535  RVA 0x032BCB8C
    private void CloseControlConnection();
    // 0x06000D5B  slot 65535  RVA 0x032B8C7C
    internal void CloseDataConnection();
    // 0x06000D5C  slot 65535  RVA 0x032BCCA8
    private void CloseConnection();
    // 0x06000D5D  slot 65535  RVA 0x032BC560
    private void ProcessSimpleMethod();
    // 0x06000D5E  slot 65535  RVA 0x032BC4C0
    private void UploadData();
    // 0x06000D5F  slot 65535  RVA 0x032BC424
    private void DownloadData();
    // 0x06000D60  slot 65535  RVA 0x032B9D6C
    private void CheckRequestStarted();
    // 0x06000D61  slot 65535  RVA 0x032BBEB0
    private void OpenControlConnection();
    // 0x06000D62  slot 65535  RVA 0x032BD5CC
    private static string GetInitialPath(System.Net.FtpStatus status);
    // 0x06000D63  slot 65535  RVA 0x032BD754
    private System.Net.Sockets.Socket SetupPassiveConnection(string statusDescription, bool ipv6);
    // 0x06000D64  slot 65535  RVA 0x032BD938
    private int GetPortV4(string responseString);
    // 0x06000D65  slot 65535  RVA 0x032BDBA0
    private int GetPortV6(string responseString);
    // 0x06000D66  slot 65535  RVA 0x032BDD90
    private string FormatAddress(System.Net.IPAddress address, int Port);
    // 0x06000D67  slot 65535  RVA 0x032BDED0
    private string FormatAddressV6(System.Net.IPAddress address, int port);
    // 0x06000D68  slot 65535  RVA 0x032BBA20
    private System.Exception CreateExceptionFromResponse(System.Net.FtpStatus status);
    // 0x06000D69  slot 65535  RVA 0x032B8CB4
    internal void SetTransferCompleted();
    // 0x06000D6A  slot 65535  RVA 0x032BE004
    internal void OperationCompleted();
    // 0x06000D6B  slot 65535  RVA 0x032BB5FC
    private void SetCompleteWithError(System.Exception exc);
    // 0x06000D6C  slot 65535  RVA 0x032BE014
    private System.Net.Sockets.Socket InitDataConnection();
    // 0x06000D6D  slot 65535  RVA 0x032BCCE4
    private void OpenDataConnection();
    // 0x06000D6E  slot 65535  RVA 0x032BD144
    private void Authenticate();
    // 0x06000D6F  slot 65535  RVA 0x032BBA10
    private System.Net.FtpStatus SendCommand(string command, string[] parameters);
    // 0x06000D70  slot 65535  RVA 0x032BA558
    private System.Net.FtpStatus SendCommand(bool waitResponse, string command, string[] parameters);
    // 0x06000D71  slot 65535  RVA 0x032BE7A8
    internal static System.Net.FtpStatus ServiceNotAvailable();
    // 0x06000D72  slot 65535  RVA 0x032BB654
    internal System.Net.FtpStatus GetResponseStatus();
    // 0x06000D73  slot 65535  RVA 0x032BE688
    private void InitiateSecureConnection(System.IO.Stream stream);
    // 0x06000D74  slot 65535  RVA 0x032BE494
    internal bool ChangeToSSLSocket(System.IO.Stream stream);
    // 0x06000D75  slot 65535  RVA 0x032BA748
    private bool InFinalState();
    // 0x06000D76  slot 65535  RVA 0x032BB618
    private bool InProgress();
    // 0x06000D77  slot 65535  RVA 0x032B8C0C
    internal void CheckIfAborted();
    // 0x06000D78  slot 65535  RVA 0x032BA2C4
    private void CheckFinalState();
    // 0x06000D79  slot 65535  RVA 0x032BE834
    private static void .cctor();
    // 0x17000290
    public T ContentLength { get; set; }
    // 0x17000291
    public T Credentials { get; set; }
    // 0x17000292
    public T EnableSsl { get; set; }
    // 0x17000293
    public T Headers { get; set; }
    // 0x17000294
    public T Method { get; set; }
    // 0x17000295
    public T Proxy { get; set; }
    // 0x17000296
    public T ReadWriteTimeout { get; set; }
    // 0x17000297
    public TProcessor RequestUri { get; set; }
    // 0x17000298
    public ArrayType ServicePoint { get; set; }
    // 0x17000299
    public FieldType UseDefaultCredentials { get; set; }
    // 0x1700029A
    public ReturnType Timeout { get; set; }
    // 0x1700029B
    public ReturnType DataType { get; set; }
    // 0x1700029C
    public FieldType State { get; set; }
  }
}

namespace System.Net
{
  // token 0x02000245
  public class FtpWebResponse : System.Net.WebResponse
  {
    // 0x04000899
    System.IO.Stream stream;
    // 0x0400089A
    System.Uri uri;
    // 0x0400089B
    System.Net.FtpStatusCode statusCode;
    // 0x0400089C
    System.DateTime lastModified;
    // 0x0400089D
    string bannerMessage;
    // 0x0400089E
    string welcomeMessage;
    // 0x0400089F
    string exitMessage;
    // 0x040008A0
    string statusDescription;
    // 0x040008A1
    string method;
    // 0x040008A2
    bool disposed;
    // 0x040008A3
    System.Net.FtpWebRequest request;
    // 0x040008A4
    long contentLength;
    // 0x06000D7A  slot 65535  RVA 0x032BAFC8
    internal void .ctor(System.Net.FtpWebRequest request, System.Uri uri, string method, bool keepAlive);
    // 0x06000D7B  slot 65535  RVA 0x032BA798
    internal void .ctor(System.Net.FtpWebRequest request, System.Uri uri, string method, System.Net.FtpStatusCode statusCode, string statusDescription);
    // 0x06000D7C  slot 65535  RVA 0x032BDFE4
    internal void .ctor(System.Net.FtpWebRequest request, System.Uri uri, string method, System.Net.FtpStatus status);
    // 0x06000D7D  slot 13  RVA 0x032BEC00
    public virtual System.Net.WebHeaderCollection get_Headers();
    // 0x06000D7E  slot 12  RVA 0x032BEC58
    public virtual System.Uri get_ResponseUri();
    // 0x06000D7F  slot 65535  RVA 0x032BEC60
    internal void set_LastModified(System.DateTime value);
    // 0x06000D80  slot 65535  RVA 0x032BEC68
    internal void set_BannerMessage(string value);
    // 0x06000D81  slot 65535  RVA 0x032BEC70
    internal void set_WelcomeMessage(string value);
    // 0x06000D82  slot 65535  RVA 0x032BEC78
    internal void set_StatusCode(System.Net.FtpStatusCode value);
    // 0x06000D83  slot 9  RVA 0x032BEC80
    public virtual void Close();
    // 0x06000D84  slot 11  RVA 0x032BED40
    public virtual System.IO.Stream GetResponseStream();
    // 0x06000D85  slot 65535  RVA 0x032BEE88
    internal void set_Stream(System.IO.Stream value);
    // 0x06000D86  slot 65535  RVA 0x032BADD4
    internal void UpdateStatus(System.Net.FtpStatus status);
    // 0x06000D87  slot 65535  RVA 0x032BEE10
    private void CheckDisposed();
    // 0x06000D88  slot 65535  RVA 0x032BB8E8
    internal bool IsFinal();
    // 0x1700029D
    public T Headers { get; set; }
    // 0x1700029E
    public T ResponseUri { get; set; }
    // 0x1700029F
    public void LastModified { get; set; }
    // 0x170002A0
    public void BannerMessage { get; set; }
    // 0x170002A1
    public void WelcomeMessage { get; set; }
    // 0x170002A2
    public void StatusCode { get; set; }
    // 0x170002A3
    public void Stream { get; set; }
  }
}

  // token 0x02000247
  private sealed enum InputState
  {
    // 0x040008BF
    int value__;
    // 0x040008C0
    InputState RequestLine;
    // 0x040008C1
    InputState Headers;
  }

  // token 0x02000248
  private sealed enum LineState
  {
    // 0x040008C2
    int value__;
    // 0x040008C3
    LineState None;
    // 0x040008C4
    LineState CR;
    // 0x040008C5
    LineState LF;
  }

namespace System.Net
{
  // token 0x02000246
  internal sealed class HttpConnection
  {
    // 0x040008A5
    System.AsyncCallback onread_cb;
    // 0x040008A6
    System.Net.Sockets.Socket sock;
    // 0x040008A7
    System.IO.Stream stream;
    // 0x040008A8
    System.Net.EndPointListener epl;
    // 0x040008A9
    System.IO.MemoryStream ms;
    // 0x040008AA
    byte[] buffer;
    // 0x040008AB
    System.Net.HttpListenerContext context;
    // 0x040008AC
    System.Text.StringBuilder current_line;
    // 0x040008AD
    System.Net.ListenerPrefix prefix;
    // 0x040008AE
    System.Net.RequestStream i_stream;
    // 0x040008AF
    System.Net.ResponseStream o_stream;
    // 0x040008B0
    bool chunked;
    // 0x040008B1
    int reuses;
    // 0x040008B2
    bool context_bound;
    // 0x040008B3
    bool secure;
    // 0x040008B4
    System.Security.Cryptography.X509Certificates.X509Certificate cert;
    // 0x040008B5
    int s_timeout;
    // 0x040008B6
    System.Threading.Timer timer;
    // 0x040008B7
    System.Net.IPEndPoint local_ep;
    // 0x040008B8
    System.Net.HttpListener last_listener;
    // 0x040008B9
    int[] client_cert_errors;
    // 0x040008BA
    System.Security.Cryptography.X509Certificates.X509Certificate2 client_cert;
    // 0x040008BB
    System.Net.Security.SslStream ssl_stream;
    // 0x040008BC
    InputState input_state;
    // 0x040008BD
    LineState line_state;
    // 0x040008BE
    int position;
    // 0x06000D89  slot 65535  RVA 0x03C53474
    public void .ctor(System.Net.Sockets.Socket sock, System.Net.EndPointListener epl, bool secure, System.Security.Cryptography.X509Certificates.X509Certificate cert);
    // 0x06000D8A  slot 65535  RVA 0x03C53868
    private void Init();
    // 0x06000D8B  slot 65535  RVA 0x03C539B4
    public int get_Reuses();
    // 0x06000D8C  slot 65535  RVA 0x03C539BC
    public System.Net.IPEndPoint get_LocalEndPoint();
    // 0x06000D8D  slot 65535  RVA 0x03C53A54
    public bool get_IsSecure();
    // 0x06000D8E  slot 65535  RVA 0x03C53A5C
    public void set_Prefix(System.Net.ListenerPrefix value);
    // 0x06000D8F  slot 65535  RVA 0x03C53A64
    private void OnTimeout(object unused);
    // 0x06000D90  slot 65535  RVA 0x03C53BC4
    public void BeginReadRequest();
    // 0x06000D91  slot 65535  RVA 0x03C53D78
    public System.Net.RequestStream GetRequestStream(bool chunked, long contentlength);
    // 0x06000D92  slot 65535  RVA 0x03C53FA0
    public System.Net.ResponseStream GetResponseStream();
    // 0x06000D93  slot 65535  RVA 0x03C54070
    private static void OnRead(System.IAsyncResult ares);
    // 0x06000D94  slot 65535  RVA 0x03C54150
    private void OnReadInternal(System.IAsyncResult ares);
    // 0x06000D95  slot 65535  RVA 0x03C5529C
    private void RemoveConnection();
    // 0x06000D96  slot 65535  RVA 0x03C54900
    private bool ProcessInput(System.IO.MemoryStream ms);
    // 0x06000D97  slot 65535  RVA 0x03C55680
    private string ReadLine(byte[] buffer, int offset, int len, int used);
    // 0x06000D98  slot 65535  RVA 0x03C54494
    public void SendError(string msg, int status);
    // 0x06000D99  slot 65535  RVA 0x03C548E0
    public void SendError();
    // 0x06000D9A  slot 65535  RVA 0x03C53B84
    private void Unbind();
    // 0x06000D9B  slot 65535  RVA 0x03C53A88
    private void CloseSocket();
    // 0x06000D9C  slot 65535  RVA 0x03C5466C
    internal void Close(bool force_close);
    // 0x06000D9D  slot 65535  RVA 0x03C571A8
    private static void .cctor();
    // 0x06000D9E  slot 65535  RVA 0x03C57238
    private bool <.ctor>b__24_0(object t, System.Security.Cryptography.X509Certificates.X509Certificate c, System.Security.Cryptography.X509Certificates.X509Chain ch, System.Net.Security.SslPolicyErrors e);
    // 0x170002A4
    public T Reuses { get; set; }
    // 0x170002A5
    public T LocalEndPoint { get; set; }
    // 0x170002A6
    public T IsSecure { get; set; }
    // 0x170002A7
    public void Prefix { get; set; }
  }
}

  // token 0x0200024A
  public sealed class ExtendedProtectionSelector : System.MulticastDelegate
  {
    // 0x06000DB6  slot 65535  RVA 0x0219C1BC
    public void .ctor(object object, System.IntPtr method);
    // 0x06000DB7  slot 13  RVA 0x0219C21C
    public virtual System.Security.Authentication.ExtendedProtection.ExtendedProtectionPolicy Invoke(System.Net.HttpListenerRequest request);
    // 0x06000DB8  slot 14  RVA 0x0219C59C
    public virtual System.IAsyncResult BeginInvoke(System.Net.HttpListenerRequest request, System.AsyncCallback callback, object object);
    // 0x06000DB9  slot 15  RVA 0x0219C5C0
    public virtual System.Security.Authentication.ExtendedProtection.ExtendedProtectionPolicy EndInvoke(System.IAsyncResult result);
  }

namespace System.Net
{
  // token 0x02000249
  public sealed class HttpListener
  {
    // 0x040008C6
    Mono.Security.Interface.MonoTlsProvider tlsProvider;
    // 0x040008C7
    Mono.Security.Interface.MonoTlsSettings tlsSettings;
    // 0x040008C8
    System.Security.Cryptography.X509Certificates.X509Certificate certificate;
    // 0x040008C9
    System.Net.AuthenticationSchemes auth_schemes;
    // 0x040008CA
    System.Net.HttpListenerPrefixCollection prefixes;
    // 0x040008CB
    System.Net.AuthenticationSchemeSelector auth_selector;
    // 0x040008CC
    string realm;
    // 0x040008CD
    bool ignore_write_exceptions;
    // 0x040008CE
    bool unsafe_ntlm_auth;
    // 0x040008CF
    bool listening;
    // 0x040008D0
    bool disposed;
    // 0x040008D1
    object _internalLock;
    // 0x040008D2
    System.Collections.Hashtable registry;
    // 0x040008D3
    System.Collections.ArrayList ctx_queue;
    // 0x040008D4
    System.Collections.ArrayList wait_queue;
    // 0x040008D5
    System.Collections.Hashtable connections;
    // 0x040008D6
    System.Net.ServiceNameStore defaultServiceNames;
    // 0x040008D7
    System.Security.Authentication.ExtendedProtection.ExtendedProtectionPolicy extendedProtectionPolicy;
    // 0x040008D8
    ExtendedProtectionSelector extendedProtectionSelectorDelegate;
    // 0x06000D9F  slot 65535  RVA 0x03C57674
    internal System.Security.Cryptography.X509Certificates.X509Certificate LoadCertificateAndKey(System.Net.IPAddress addr, int port);
    // 0x06000DA0  slot 65535  RVA 0x03C536DC
    internal System.Net.Security.SslStream CreateSslStream(System.IO.Stream innerStream, bool ownsStream, System.Net.Security.RemoteCertificateValidationCallback callback);
    // 0x06000DA1  slot 65535  RVA 0x03C57A08
    public void .ctor();
    // 0x06000DA2  slot 65535  RVA 0x03C57C28
    public System.Net.AuthenticationSchemes get_AuthenticationSchemes();
    // 0x06000DA3  slot 65535  RVA 0x03C57C30
    public System.Net.AuthenticationSchemeSelector get_AuthenticationSchemeSelectorDelegate();
    // 0x06000DA4  slot 65535  RVA 0x03C57C38
    public bool get_IgnoreWriteExceptions();
    // 0x06000DA5  slot 65535  RVA 0x03C57C40
    public bool get_IsListening();
    // 0x06000DA6  slot 65535  RVA 0x03C57C48
    public System.Net.HttpListenerPrefixCollection get_Prefixes();
    // 0x06000DA7  slot 65535  RVA 0x03C57CE0
    public string get_Realm();
    // 0x06000DA8  slot 65535  RVA 0x03C57CE8
    public void Close();
    // 0x06000DA9  slot 65535  RVA 0x03C57D2C
    private void Close(bool force);
    // 0x06000DAA  slot 65535  RVA 0x03C57DB0
    private void Cleanup(bool close_existing);
    // 0x06000DAB  slot 65535  RVA 0x03C58800
    public System.IAsyncResult BeginGetContext(System.AsyncCallback callback, object state);
    // 0x06000DAC  slot 65535  RVA 0x03C58B90
    public System.Net.HttpListenerContext EndGetContext(System.IAsyncResult asyncResult);
    // 0x06000DAD  slot 65535  RVA 0x03C58E40
    internal System.Net.AuthenticationSchemes SelectAuthenticationScheme(System.Net.HttpListenerContext context);
    // 0x06000DAE  slot 65535  RVA 0x03C58FA4
    public void Start();
    // 0x06000DAF  slot 4  RVA 0x03C59024
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000DB0  slot 65535  RVA 0x03C57C6C
    internal void CheckDisposed();
    // 0x06000DB1  slot 65535  RVA 0x03C58AC8
    private System.Net.HttpListenerContext GetContextFromQueue();
    // 0x06000DB2  slot 65535  RVA 0x03C5530C
    internal void RegisterContext(System.Net.HttpListenerContext context);
    // 0x06000DB3  slot 65535  RVA 0x03C5905C
    internal void UnregisterContext(System.Net.HttpListenerContext context);
    // 0x06000DB4  slot 65535  RVA 0x03C552E4
    internal void AddConnection(System.Net.HttpConnection cnc);
    // 0x06000DB5  slot 65535  RVA 0x03C5565C
    internal void RemoveConnection(System.Net.HttpConnection cnc);
    // 0x170002A8
    public T AuthenticationSchemes { get; set; }
    // 0x170002A9
    public T AuthenticationSchemeSelectorDelegate { get; set; }
    // 0x170002AA
    public T IgnoreWriteExceptions { get; set; }
    // 0x170002AB
    public T IsListening { get; set; }
    // 0x170002AC
    public T Prefixes { get; set; }
    // 0x170002AD
    public T Realm { get; set; }
  }
}

namespace System.Net
{
  // token 0x0200024B
  public class HttpListenerBasicIdentity : System.Security.Principal.GenericIdentity
  {
    // 0x040008D9
    string password;
    // 0x06000DBA  slot 65535  RVA 0x03C5923C
    public void .ctor(string username, string password);
  }
}

namespace System.Net
{
  // token 0x0200024C
  public sealed class HttpListenerContext
  {
    // 0x040008DA
    System.Net.HttpListenerRequest request;
    // 0x040008DB
    System.Net.HttpListenerResponse response;
    // 0x040008DC
    System.Security.Principal.IPrincipal user;
    // 0x040008DD
    System.Net.HttpConnection cnc;
    // 0x040008DE
    string error;
    // 0x040008DF
    int err_status;
    // 0x040008E0
    System.Net.HttpListener Listener;
    // 0x06000DBB  slot 65535  RVA 0x03C53908
    internal void .ctor(System.Net.HttpConnection cnc);
    // 0x06000DBC  slot 65535  RVA 0x03C59468
    internal int get_ErrorStatus();
    // 0x06000DBD  slot 65535  RVA 0x03C59470
    internal void set_ErrorStatus(int value);
    // 0x06000DBE  slot 65535  RVA 0x03C59478
    internal string get_ErrorMessage();
    // 0x06000DBF  slot 65535  RVA 0x03C59480
    internal void set_ErrorMessage(string value);
    // 0x06000DC0  slot 65535  RVA 0x03C54BC8
    internal bool get_HaveError();
    // 0x06000DC1  slot 65535  RVA 0x03C59488
    internal System.Net.HttpConnection get_Connection();
    // 0x06000DC2  slot 65535  RVA 0x03C59490
    public System.Net.HttpListenerRequest get_Request();
    // 0x06000DC3  slot 65535  RVA 0x03C59498
    public System.Net.HttpListenerResponse get_Response();
    // 0x06000DC4  slot 65535  RVA 0x03C58E70
    internal void ParseAuthentication(System.Net.AuthenticationSchemes expectedSchemes);
    // 0x06000DC5  slot 65535  RVA 0x03C594A0
    internal System.Security.Principal.IPrincipal ParseBasicAuthentication(string authData);
    // 0x170002AE
    public T ErrorStatus { get; set; }
    // 0x170002AF
    public T ErrorMessage { get; set; }
    // 0x170002B0
    public T HaveError { get; set; }
    // 0x170002B1
    public T Connection { get; set; }
    // 0x170002B2
    public T Request { get; set; }
    // 0x170002B3
    public T Response { get; set; }
  }
}

namespace System.Net
{
  // token 0x0200024D
  public class HttpListenerPrefixCollection
  {
    // 0x040008E1
    System.Collections.Generic.List<string> prefixes;
    // 0x040008E2
    System.Net.HttpListener listener;
    // 0x06000DC6  slot 65535  RVA 0x03C57B9C
    internal void .ctor(System.Net.HttpListener listener);
    // 0x06000DC7  slot 4  RVA 0x03C59894
    public virtual sealed int get_Count();
    // 0x06000DC8  slot 5  RVA 0x03C598E0
    public virtual sealed bool get_IsReadOnly();
    // 0x06000DC9  slot 6  RVA 0x03C598E8
    public virtual sealed void Add(string uriPrefix);
    // 0x06000DCA  slot 7  RVA 0x03C599EC
    public virtual sealed void Clear();
    // 0x06000DCB  slot 8  RVA 0x03C59AA0
    public virtual sealed bool Contains(string uriPrefix);
    // 0x06000DCC  slot 9  RVA 0x03C59B10
    public virtual sealed void CopyTo(string[] array, int offset);
    // 0x06000DCD  slot 11  RVA 0x03C59B88
    public virtual sealed System.Collections.Generic.IEnumerator<string> GetEnumerator();
    // 0x06000DCE  slot 12  RVA 0x03C59C1C
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x06000DCF  slot 10  RVA 0x03C59CB0
    public virtual sealed bool Remove(string uriPrefix);
    // 0x170002B4
    public T Count { get; set; }
    // 0x170002B5
    public T IsReadOnly { get; set; }
  }
}

namespace System.Net
{
  // token 0x0200024E
  public sealed class HttpListenerRequest
  {
    // 0x040008E3
    string[] accept_types;
    // 0x040008E4
    long content_length;
    // 0x040008E5
    bool cl_set;
    // 0x040008E6
    System.Net.CookieCollection cookies;
    // 0x040008E7
    System.Net.WebHeaderCollection headers;
    // 0x040008E8
    string method;
    // 0x040008E9
    System.IO.Stream input_stream;
    // 0x040008EA
    System.Version version;
    // 0x040008EB
    System.Collections.Specialized.NameValueCollection query_string;
    // 0x040008EC
    string raw_url;
    // 0x040008ED
    System.Uri url;
    // 0x040008EE
    System.Uri referrer;
    // 0x040008EF
    string[] user_languages;
    // 0x040008F0
    System.Net.HttpListenerContext context;
    // 0x040008F1
    bool is_chunked;
    // 0x040008F2
    bool ka_set;
    // 0x040008F3
    bool keep_alive;
    // 0x040008F4
    byte[] _100continue;
    // 0x040008F5
    char[] separators;
    // 0x06000DD0  slot 65535  RVA 0x03C592A8
    internal void .ctor(System.Net.HttpListenerContext context);
    // 0x06000DD1  slot 65535  RVA 0x03C55800
    internal void SetRequestLine(string req);
    // 0x06000DD2  slot 65535  RVA 0x03C59DCC
    private void CreateQueryString(string query);
    // 0x06000DD3  slot 65535  RVA 0x03C5A038
    private static bool MaybeUri(string s);
    // 0x06000DD4  slot 65535  RVA 0x03C5A0EC
    private static bool IsPredefinedScheme(string scheme);
    // 0x06000DD5  slot 65535  RVA 0x03C54BD8
    internal void FinishInitialization();
    // 0x06000DD6  slot 65535  RVA 0x03C5A438
    internal static string Unquote(string str);
    // 0x06000DD7  slot 65535  RVA 0x03C55B5C
    internal void AddHeader(string header);
    // 0x06000DD8  slot 65535  RVA 0x03C56EBC
    internal bool FlushInput();
    // 0x06000DD9  slot 65535  RVA 0x03C5A4A8
    public bool get_HasEntityBody();
    // 0x06000DDA  slot 65535  RVA 0x03C5A57C
    public System.Collections.Specialized.NameValueCollection get_Headers();
    // 0x06000DDB  slot 65535  RVA 0x03C5A4CC
    public System.IO.Stream get_InputStream();
    // 0x06000DDC  slot 65535  RVA 0x03C5A358
    public bool get_IsSecureConnection();
    // 0x06000DDD  slot 65535  RVA 0x03C56D18
    public bool get_KeepAlive();
    // 0x06000DDE  slot 65535  RVA 0x03C5A380
    public System.Net.IPEndPoint get_LocalEndPoint();
    // 0x06000DDF  slot 65535  RVA 0x03C5A584
    public System.Version get_ProtocolVersion();
    // 0x06000DE0  slot 65535  RVA 0x03C5A58C
    public System.Uri get_Url();
    // 0x06000DE1  slot 65535  RVA 0x03C5A334
    public string get_UserHostAddress();
    // 0x06000DE2  slot 65535  RVA 0x03C5A2DC
    public string get_UserHostName();
    // 0x06000DE3  slot 65535  RVA 0x03C5A594
    private static void .cctor();
    // 0x170002B6
    public T HasEntityBody { get; set; }
    // 0x170002B7
    public T Headers { get; set; }
    // 0x170002B8
    public T InputStream { get; set; }
    // 0x170002B9
    public TProcessor IsSecureConnection { get; set; }
    // 0x170002BA
    public ArrayType KeepAlive { get; set; }
    // 0x170002BB
    public FieldType LocalEndPoint { get; set; }
    // 0x170002BC
    public ReturnType ProtocolVersion { get; set; }
    // 0x170002BD
    public ReturnType Url { get; set; }
    // 0x170002BE
    public FieldType UserHostAddress { get; set; }
    // 0x170002BF
    public FieldType UserHostName { get; set; }
  }
}

namespace System.Net
{
  // token 0x0200024F
  public sealed class HttpListenerResponse
  {
    // 0x040008F6
    bool disposed;
    // 0x040008F7
    System.Text.Encoding content_encoding;
    // 0x040008F8
    long content_length;
    // 0x040008F9
    bool cl_set;
    // 0x040008FA
    string content_type;
    // 0x040008FB
    System.Net.CookieCollection cookies;
    // 0x040008FC
    System.Net.WebHeaderCollection headers;
    // 0x040008FD
    bool keep_alive;
    // 0x040008FE
    System.Net.ResponseStream output_stream;
    // 0x040008FF
    System.Version version;
    // 0x04000900
    string location;
    // 0x04000901
    int status_code;
    // 0x04000902
    string status_description;
    // 0x04000903
    bool chunked;
    // 0x04000904
    System.Net.HttpListenerContext context;
    // 0x04000905
    bool HeadersSent;
    // 0x04000906
    object headers_lock;
    // 0x04000907
    bool force_close_chunked;
    // 0x04000908
    string tspecials;
    // 0x06000DE4  slot 65535  RVA 0x03C5935C
    internal void .ctor(System.Net.HttpListenerContext context);
    // 0x06000DE5  slot 65535  RVA 0x03C5C690
    internal bool get_ForceCloseChunked();
    // 0x06000DE6  slot 65535  RVA 0x03C56C30
    public System.Text.Encoding get_ContentEncoding();
    // 0x06000DE7  slot 65535  RVA 0x03C5C698
    public void set_ContentLength64(long value);
    // 0x06000DE8  slot 65535  RVA 0x03C56618
    public void set_ContentType(string value);
    // 0x06000DE9  slot 65535  RVA 0x03C5C7BC
    public System.Net.WebHeaderCollection get_Headers();
    // 0x06000DEA  slot 65535  RVA 0x03C5C7C4
    public System.IO.Stream get_OutputStream();
    // 0x06000DEB  slot 65535  RVA 0x03C5C804
    public bool get_SendChunked();
    // 0x06000DEC  slot 65535  RVA 0x03C53ECC
    public void set_SendChunked(bool value);
    // 0x06000DED  slot 65535  RVA 0x03C564F4
    public void set_StatusCode(int value);
    // 0x06000DEE  slot 4  RVA 0x03C5C80C
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000DEF  slot 65535  RVA 0x03C5C814
    private void Close(bool force);
    // 0x06000DF0  slot 65535  RVA 0x03C5C844
    public void Close();
    // 0x06000DF1  slot 65535  RVA 0x03C56C5C
    public void Close(byte[] responseEntity, bool willBlock);
    // 0x06000DF2  slot 65535  RVA 0x03C5C858
    internal void SendHeaders(bool closing, System.IO.MemoryStream ms);
    // 0x06000DF3  slot 65535  RVA 0x03C5D528
    private static string FormatHeaders(System.Net.WebHeaderCollection headers);
    // 0x06000DF4  slot 65535  RVA 0x03C5D26C
    private static string CookieToClientString(System.Net.Cookie cookie);
    // 0x06000DF5  slot 65535  RVA 0x03C5D7A0
    private static string QuotedString(System.Net.Cookie cookie, string value);
    // 0x06000DF6  slot 65535  RVA 0x03C5D888
    private static bool IsToken(string value);
    // 0x06000DF7  slot 65535  RVA 0x03C5D96C
    private static void .cctor();
    // 0x170002C0
    public T ForceCloseChunked { get; set; }
    // 0x170002C1
    public T ContentEncoding { get; set; }
    // 0x170002C2
    public void ContentLength64 { get; set; }
    // 0x170002C3
    public void ContentType { get; set; }
    // 0x170002C4
    public T Headers { get; set; }
    // 0x170002C5
    public T OutputStream { get; set; }
    // 0x170002C6
    public T SendChunked { get; set; }
    // 0x170002C7
    public void StatusCode { get; set; }
  }
}

namespace System.Net
{
  // token 0x02000250
  internal class HttpRequestCreator
  {
    // 0x06000DF8  slot 65535  RVA 0x03C5D9D0
    internal void .ctor();
    // 0x06000DF9  slot 4  RVA 0x03C5D9D8
    public virtual sealed System.Net.WebRequest Create(System.Uri uri);
  }
}

namespace System.Net
{
  // token 0x02000251
  internal class HttpStreamAsyncResult
  {
    // 0x04000909
    object locker;
    // 0x0400090A
    System.Threading.ManualResetEvent handle;
    // 0x0400090B
    bool completed;
    // 0x0400090C
    byte[] Buffer;
    // 0x0400090D
    int Offset;
    // 0x0400090E
    int Count;
    // 0x0400090F
    System.AsyncCallback Callback;
    // 0x04000910
    object State;
    // 0x04000911
    int SynchRead;
    // 0x04000912
    System.Exception Error;
    // 0x06000DFA  slot 65535  RVA 0x03C5DBDC
    public void Complete(System.Exception e);
    // 0x06000DFB  slot 65535  RVA 0x03C5DBE4
    public void Complete();
    // 0x06000DFC  slot 6  RVA 0x03C5DCE4
    public virtual sealed object get_AsyncState();
    // 0x06000DFD  slot 5  RVA 0x03C5DCEC
    public virtual sealed System.Threading.WaitHandle get_AsyncWaitHandle();
    // 0x06000DFE  slot 7  RVA 0x03C5DE04
    public virtual sealed bool get_CompletedSynchronously();
    // 0x06000DFF  slot 4  RVA 0x03C5DE18
    public virtual sealed bool get_IsCompleted();
    // 0x06000E00  slot 65535  RVA 0x03C5DEE8
    public void .ctor();
    // 0x170002C8
    public T AsyncState { get; set; }
    // 0x170002C9
    public T AsyncWaitHandle { get; set; }
    // 0x170002CA
    public T CompletedSynchronously { get; set; }
    // 0x170002CB
    public T IsCompleted { get; set; }
  }
}

  // token 0x02000253
  private sealed enum NtlmAuthState
  {
    // 0x04000948
    int value__;
    // 0x04000949
    NtlmAuthState None;
    // 0x0400094A
    NtlmAuthState Challenge;
    // 0x0400094B
    NtlmAuthState Response;
  }

  // token 0x02000254
  private sealed struct AuthorizationState
  {
    // 0x0400094C
    System.Net.HttpWebRequest request;
    // 0x0400094D
    bool isProxy;
    // 0x0400094E
    bool isCompleted;
    // 0x0400094F
    NtlmAuthState ntlm_auth_state;
    // 0x06000E48  slot 65535  RVA 0x0219E190
    public bool get_IsCompleted();
    // 0x06000E49  slot 65535  RVA 0x0219E198
    public NtlmAuthState get_NtlmAuthState();
    // 0x06000E4A  slot 65535  RVA 0x0219D170
    public bool get_IsNtlmAuthenticated();
    // 0x06000E4B  slot 65535  RVA 0x0219E1A0
    public void .ctor(System.Net.HttpWebRequest request, bool isProxy);
    // 0x06000E4C  slot 65535  RVA 0x0219E1B8
    public bool CheckAuthorization(System.Net.WebResponse response, System.Net.HttpStatusCode code);
    // 0x06000E4D  slot 65535  RVA 0x0219E500
    public void Reset();
    // 0x06000E4E  slot 3  RVA 0x0219E588
    public virtual string ToString();
    // 0x170002ED
    public T IsCompleted { get; set; }
    // 0x170002EE
    public T NtlmAuthState { get; set; }
    // 0x170002EF
    public T IsNtlmAuthenticated { get; set; }
  }

  // token 0x02000255
  private sealed class <>c__234`1
  {
    // 0x04000950
    <T> <>9;
    // 0x04000951
    System.Func<System.Threading.Tasks.Task<T>, System.Nullable<int>> <>9__234_0;
    // 0x06000E4F  slot 65535  no body
    private static void .cctor();
    // 0x06000E50  slot 65535  no body
    public void .ctor();
    // 0x06000E51  slot 65535  no body
    internal System.Nullable<int> <RunWithTimeout>b__234_0(System.Threading.Tasks.Task<T> t);
  }

  // token 0x02000256
  private sealed struct <RunWithTimeout>d__234`1
  {
    // 0x04000952
    int <>1__state;
    // 0x04000953
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder<T> <>t__builder;
    // 0x04000954
    int timeout;
    // 0x04000955
    System.Func<System.Threading.CancellationToken, System.Threading.Tasks.Task<T>> func;
    // 0x04000956
    System.Threading.Tasks.Task <timeoutTask>5__1;
    // 0x04000957
    System.Threading.CancellationTokenSource <cts>5__2;
    // 0x04000958
    System.Action abort;
    // 0x04000959
    System.Threading.Tasks.Task<T> <workerTask>5__3;
    // 0x0400095A
    ConfiguredTaskAwaiter<System.Threading.Tasks.Task> <>u__1;
    // 0x06000E52  slot 4  no body
    private virtual sealed void MoveNext();
    // 0x06000E53  slot 5  no body
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x02000257
  private sealed struct <MyGetResponseAsync>d__236
  {
    // 0x0400095B
    int <>1__state;
    // 0x0400095C
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Net.HttpWebResponse> <>t__builder;
    // 0x0400095D
    System.Net.HttpWebRequest <>4__this;
    // 0x0400095E
    System.Threading.CancellationToken cancellationToken;
    // 0x0400095F
    System.Net.WebOperation <operation>5__1;
    // 0x04000960
    System.Net.WebException <throwMe>5__2;
    // 0x04000961
    System.Net.WebCompletionSource <completion>5__3;
    // 0x04000962
    bool <redirect>5__4;
    // 0x04000963
    System.Net.HttpWebResponse <response>5__5;
    // 0x04000964
    System.Net.WebOperation <ntlm>5__6;
    // 0x04000965
    bool <mustReadAll>5__7;
    // 0x04000966
    System.Net.WebResponseStream <stream>5__8;
    // 0x04000967
    System.Net.BufferOffsetSize <writeBuffer>5__9;
    // 0x04000968
    System.Runtime.CompilerServices.TaskAwaiter<System.Net.WebRequestStream> <>u__1;
    // 0x04000969
    ConfiguredTaskAwaiter <>u__2;
    // 0x0400096A
    System.Runtime.CompilerServices.TaskAwaiter<System.Net.WebResponseStream> <>u__3;
    // 0x0400096B
    ConfiguredTaskAwaiter<System.ValueTuple<System.Net.HttpWebResponse, bool, bool, System.Net.BufferOffsetSize, System.Net.WebOperation>> <>u__4;
    // 0x06000E54  slot 4  RVA 0x0219D1EC
    private virtual sealed void MoveNext();
    // 0x06000E55  slot 5  RVA 0x0219E134
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x02000258
  private sealed struct <GetResponseFromData>d__237
  {
    // 0x0400096C
    int <>1__state;
    // 0x0400096D
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.ValueTuple<System.Net.HttpWebResponse, bool, bool, System.Net.BufferOffsetSize, System.Net.WebOperation>> <>t__builder;
    // 0x0400096E
    System.Net.HttpWebRequest <>4__this;
    // 0x0400096F
    System.Net.WebResponseStream stream;
    // 0x04000970
    System.Threading.CancellationToken cancellationToken;
    // 0x04000971
    System.Net.WebException <throwMe>5__1;
    // 0x04000972
    System.Threading.Tasks.Task<System.Net.BufferOffsetSize> <rewriteHandler>5__2;
    // 0x04000973
    bool <redirect>5__3;
    // 0x04000974
    System.Net.HttpWebResponse <response>5__4;
    // 0x04000975
    System.Net.BufferOffsetSize <writeBuffer>5__5;
    // 0x04000976
    bool <mustReadAll>5__6;
    // 0x04000977
    ConfiguredTaskAwaiter <>u__1;
    // 0x04000978
    ConfiguredTaskAwaiter<System.Net.BufferOffsetSize> <>u__2;
    // 0x06000E56  slot 4  RVA 0x0219CA00
    private virtual sealed void MoveNext();
    // 0x06000E57  slot 5  RVA 0x0219D190
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x02000259
  private sealed struct <<GetRewriteHandler>b__263_0>d
  {
    // 0x04000979
    int <>1__state;
    // 0x0400097A
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Net.BufferOffsetSize> <>t__builder;
    // 0x0400097B
    System.Net.HttpWebRequest <>4__this;
    // 0x0400097C
    System.IO.MemoryStream <ms>5__1;
    // 0x0400097D
    ConfiguredTaskAwaiter <>u__1;
    // 0x06000E58  slot 4  RVA 0x0219C5CC
    private virtual sealed void MoveNext();
    // 0x06000E59  slot 5  RVA 0x0219C9A4
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

namespace System.Net
{
  // token 0x02000252
  public class HttpWebRequest : System.Net.WebRequest
  {
    // 0x04000913
    System.Uri requestUri;
    // 0x04000914
    System.Uri actualUri;
    // 0x04000915
    bool hostChanged;
    // 0x04000916
    bool allowAutoRedirect;
    // 0x04000917
    bool allowBuffering;
    // 0x04000918
    System.Security.Cryptography.X509Certificates.X509CertificateCollection certificates;
    // 0x04000919
    string connectionGroup;
    // 0x0400091A
    bool haveContentLength;
    // 0x0400091B
    long contentLength;
    // 0x0400091C
    System.Net.HttpContinueDelegate continueDelegate;
    // 0x0400091D
    System.Net.CookieContainer cookieContainer;
    // 0x0400091E
    System.Net.ICredentials credentials;
    // 0x0400091F
    bool haveResponse;
    // 0x04000920
    bool requestSent;
    // 0x04000921
    System.Net.WebHeaderCollection webHeaders;
    // 0x04000922
    bool keepAlive;
    // 0x04000923
    int maxAutoRedirect;
    // 0x04000924
    string mediaType;
    // 0x04000925
    string method;
    // 0x04000926
    string initialMethod;
    // 0x04000927
    bool pipelined;
    // 0x04000928
    bool preAuthenticate;
    // 0x04000929
    bool usedPreAuth;
    // 0x0400092A
    System.Version version;
    // 0x0400092B
    bool force_version;
    // 0x0400092C
    System.Version actualVersion;
    // 0x0400092D
    System.Net.IWebProxy proxy;
    // 0x0400092E
    bool sendChunked;
    // 0x0400092F
    System.Net.ServicePoint servicePoint;
    // 0x04000930
    int timeout;
    // 0x04000931
    System.Net.WebRequestStream writeStream;
    // 0x04000932
    System.Net.HttpWebResponse webResponse;
    // 0x04000933
    System.Net.WebCompletionSource responseTask;
    // 0x04000934
    System.Net.WebOperation currentOperation;
    // 0x04000935
    int aborted;
    // 0x04000936
    bool gotRequestStream;
    // 0x04000937
    int redirects;
    // 0x04000938
    bool expectContinue;
    // 0x04000939
    bool getResponseCalled;
    // 0x0400093A
    object locker;
    // 0x0400093B
    bool finished_reading;
    // 0x0400093C
    System.Net.DecompressionMethods auto_decomp;
    // 0x0400093D
    int defaultMaxResponseHeadersLength;
    // 0x0400093E
    int readWriteTimeout;
    // 0x0400093F
    Mono.Security.Interface.MonoTlsProvider tlsProvider;
    // 0x04000940
    Mono.Security.Interface.MonoTlsSettings tlsSettings;
    // 0x04000941
    System.Net.ServerCertValidationCallback certValidationCallback;
    // 0x04000942
    AuthorizationState auth_state;
    // 0x04000943
    AuthorizationState proxy_auth_state;
    // 0x04000944
    string host;
    // 0x04000945
    System.Func<System.IO.Stream, System.Threading.Tasks.Task> ResendContentFactory;
    // 0x04000946
    bool <ThrowOnError>k__BackingField;
    // 0x04000947
    bool unsafe_auth_blah;
    // 0x06000E01  slot 65535  RVA 0x03C5DFF8
    private static void .cctor();
    // 0x06000E02  slot 65535  RVA 0x03C5DA34
    public void .ctor(System.Uri uri);
    // 0x06000E03  slot 65535  RVA 0x03C5E0B4
    protected void .ctor(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext);
    // 0x06000E04  slot 65535  RVA 0x03C5E048
    private void ResetAuthorization();
    // 0x06000E05  slot 65535  RVA 0x03C5E7A0
    public System.Uri get_Address();
    // 0x06000E06  slot 65535  RVA 0x03C5E7A8
    internal void set_Address(System.Uri value);
    // 0x06000E07  slot 25  RVA 0x03C5E7B0
    public virtual bool get_AllowWriteStreamBuffering();
    // 0x06000E08  slot 65535  RVA 0x03C5E7B8
    public System.Net.DecompressionMethods get_AutomaticDecompression();
    // 0x06000E09  slot 65535  RVA 0x03C5E7C0
    internal bool get_InternalAllowBuffering();
    // 0x06000E0A  slot 65535  RVA 0x03C5E7D4
    private bool get_MethodWithBuffer();
    // 0x06000E0B  slot 65535  RVA 0x03C5E8D4
    internal Mono.Security.Interface.MonoTlsProvider get_TlsProvider();
    // 0x06000E0C  slot 65535  RVA 0x03C5E8DC
    internal Mono.Security.Interface.MonoTlsSettings get_TlsSettings();
    // 0x06000E0D  slot 65535  RVA 0x03C5E8E4
    public System.Security.Cryptography.X509Certificates.X509CertificateCollection get_ClientCertificates();
    // 0x06000E0E  slot 13  RVA 0x03C5E94C
    public virtual long get_ContentLength();
    // 0x06000E0F  slot 65535  RVA 0x03C5E954
    internal void set_InternalContentLength(long value);
    // 0x06000E10  slot 65535  RVA 0x03C5E95C
    internal bool get_ThrowOnError();
    // 0x06000E11  slot 65535  RVA 0x03C5E964
    internal void set_ThrowOnError(bool value);
    // 0x06000E12  slot 14  RVA 0x03C5E970
    public virtual System.Net.ICredentials get_Credentials();
    // 0x06000E13  slot 15  RVA 0x03C5E978
    public virtual void set_Credentials(System.Net.ICredentials value);
    // 0x06000E14  slot 12  RVA 0x03C5E980
    public virtual System.Net.WebHeaderCollection get_Headers();
    // 0x06000E15  slot 65535  RVA 0x03C5E988
    public string get_Host();
    // 0x06000E16  slot 65535  RVA 0x03C5E9B4
    public bool get_KeepAlive();
    // 0x06000E17  slot 65535  RVA 0x03C5E9BC
    public int get_ReadWriteTimeout();
    // 0x06000E18  slot 9  RVA 0x03C5E9C4
    public virtual string get_Method();
    // 0x06000E19  slot 10  RVA 0x03C5E9CC
    public virtual void set_Method(string value);
    // 0x06000E1A  slot 65535  RVA 0x03C5EBD4
    public System.Version get_ProtocolVersion();
    // 0x06000E1B  slot 17  RVA 0x03C5EBDC
    public virtual System.Net.IWebProxy get_Proxy();
    // 0x06000E1C  slot 18  RVA 0x03C5EBE4
    public virtual void set_Proxy(System.Net.IWebProxy value);
    // 0x06000E1D  slot 11  RVA 0x03C5EDB0
    public virtual System.Uri get_RequestUri();
    // 0x06000E1E  slot 65535  RVA 0x03C5EDB8
    public bool get_SendChunked();
    // 0x06000E1F  slot 65535  RVA 0x03C5EDC0
    public System.Net.ServicePoint get_ServicePoint();
    // 0x06000E20  slot 65535  RVA 0x03C5EDC4
    internal System.Net.ServicePoint get_ServicePointNoLock();
    // 0x06000E21  slot 19  RVA 0x03C5EDCC
    public virtual int get_Timeout();
    // 0x06000E22  slot 65535  RVA 0x03C5EDD4
    public string get_TransferEncoding();
    // 0x06000E23  slot 16  RVA 0x03C5EE2C
    public virtual bool get_UseDefaultCredentials();
    // 0x06000E24  slot 65535  RVA 0x03C5EEB0
    public bool get_UnsafeAuthenticatedConnectionSharing();
    // 0x06000E25  slot 65535  RVA 0x03C5EEB8
    internal bool get_ExpectContinue();
    // 0x06000E26  slot 65535  RVA 0x03C5EEC0
    internal void set_ExpectContinue(bool value);
    // 0x06000E27  slot 65535  RVA 0x03C5EECC
    internal System.Uri get_AuthUri();
    // 0x06000E28  slot 65535  RVA 0x03C5EED4
    internal bool get_ProxyQuery();
    // 0x06000E29  slot 65535  RVA 0x03C5EF08
    internal System.Net.ServerCertValidationCallback get_ServerCertValidationCallback();
    // 0x06000E2A  slot 65535  RVA 0x03C5EC74
    internal System.Net.ServicePoint GetServicePoint();
    // 0x06000E2B  slot 65535  RVA 0x03C5EF10
    private System.Net.WebOperation SendRequest(bool redirecting, System.Net.BufferOffsetSize writeBuffer, System.Threading.CancellationToken cancellationToken);
    // 0x06000E2C  slot 65535  no body
    internal static System.Threading.Tasks.Task<T> RunWithTimeout(System.Func<System.Threading.CancellationToken, System.Threading.Tasks.Task<T>> func, int timeout, System.Action abort);
    // 0x06000E2D  slot 65535  no body
    private System.Threading.Tasks.Task<T> RunWithTimeout(System.Func<System.Threading.CancellationToken, System.Threading.Tasks.Task<T>> func);
    // 0x06000E2E  slot 65535  RVA 0x03C5F138
    private System.Threading.Tasks.Task<System.Net.HttpWebResponse> MyGetResponseAsync(System.Threading.CancellationToken cancellationToken);
    // 0x06000E2F  slot 65535  RVA 0x03C5F274
    private System.Threading.Tasks.Task<System.ValueTuple<System.Net.HttpWebResponse, bool, bool, System.Net.BufferOffsetSize, System.Net.WebOperation>> GetResponseFromData(System.Net.WebResponseStream stream, System.Threading.CancellationToken cancellationToken);
    // 0x06000E30  slot 65535  RVA 0x03C5F3B8
    internal static System.Exception FlattenException(System.Exception e);
    // 0x06000E31  slot 65535  RVA 0x03C5F47C
    private System.Net.WebException GetWebException(System.Exception e);
    // 0x06000E32  slot 65535  RVA 0x03C5F698
    internal static System.Net.WebException CreateRequestAbortedException();
    // 0x06000E33  slot 21  RVA 0x03C5F758
    public virtual System.IAsyncResult BeginGetResponse(System.AsyncCallback callback, object state);
    // 0x06000E34  slot 22  RVA 0x03C5F894
    public virtual System.Net.WebResponse EndGetResponse(System.IAsyncResult asyncResult);
    // 0x06000E35  slot 20  RVA 0x03C5F9E8
    public virtual System.Net.WebResponse GetResponse();
    // 0x06000E36  slot 65535  RVA 0x03C5FB20
    internal void set_FinishedReading(bool value);
    // 0x06000E37  slot 65535  RVA 0x03C5F66C
    internal bool get_Aborted();
    // 0x06000E38  slot 24  RVA 0x03C5FB2C
    public virtual void Abort();
    // 0x06000E39  slot 6  RVA 0x03C5FC18
    private virtual sealed void System.Runtime.Serialization.ISerializable.GetObjectData(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext);
    // 0x06000E3A  slot 7  RVA 0x03C5FC24
    protected virtual void GetObjectData(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext);
    // 0x06000E3B  slot 65535  RVA 0x03C5EC14
    private void CheckRequestStarted();
    // 0x06000E3C  slot 65535  RVA 0x03C60098
    internal void DoContinueDelegate(int statusCode, System.Net.WebHeaderCollection headers);
    // 0x06000E3D  slot 65535  RVA 0x03C600A8
    private void RewriteRedirectToGet();
    // 0x06000E3E  slot 65535  RVA 0x03C60124
    private bool Redirect(System.Net.HttpStatusCode code, System.Net.WebResponse response);
    // 0x06000E3F  slot 65535  RVA 0x03C605FC
    private string GetHeaders();
    // 0x06000E40  slot 65535  RVA 0x03C60D00
    private void DoPreAuthenticate();
    // 0x06000E41  slot 65535  RVA 0x03C60F24
    internal byte[] GetRequestHeaders();
    // 0x06000E42  slot 65535  RVA 0x03C612A8
    private System.ValueTuple<System.Net.WebOperation, bool> HandleNtlmAuth(System.Net.WebResponseStream stream, System.Net.HttpWebResponse response, System.Net.BufferOffsetSize writeBuffer, System.Threading.CancellationToken cancellationToken);
    // 0x06000E43  slot 65535  RVA 0x03C61550
    private bool CheckAuthorization(System.Net.WebResponse response, System.Net.HttpStatusCode code);
    // 0x06000E44  slot 65535  RVA 0x03C61570
    private System.ValueTuple<System.Threading.Tasks.Task<System.Net.BufferOffsetSize>, System.Net.WebException> GetRewriteHandler(System.Net.HttpWebResponse response, bool redirect);
    // 0x06000E45  slot 65535  RVA 0x03C617A0
    private System.ValueTuple<bool, bool, System.Threading.Tasks.Task<System.Net.BufferOffsetSize>, System.Net.WebException> CheckFinalStatus(System.Net.HttpWebResponse response);
    // 0x06000E46  slot 65535  RVA 0x03C61C70
    private System.Threading.Tasks.Task<System.Net.BufferOffsetSize> <GetRewriteHandler>b__263_0();
    // 0x06000E47  slot 65535  RVA 0x03C61D90
    public void .ctor();
    // 0x170002CC
    public T Address { get; set; }
    // 0x170002CD
    public T AllowWriteStreamBuffering { get; set; }
    // 0x170002CE
    public T AutomaticDecompression { get; set; }
    // 0x170002CF
    public T InternalAllowBuffering { get; set; }
    // 0x170002D0
    public T MethodWithBuffer { get; set; }
    // 0x170002D1
    public T TlsProvider { get; set; }
    // 0x170002D2
    public T TlsSettings { get; set; }
    // 0x170002D3
    public TProcessor ClientCertificates { get; set; }
    // 0x170002D4
    public ArrayType ContentLength { get; set; }
    // 0x170002D5
    public void InternalContentLength { get; set; }
    // 0x170002D6
    public ReturnType ThrowOnError { get; set; }
    // 0x170002D7
    public FieldType Credentials { get; set; }
    // 0x170002D8
    public FieldType Headers { get; set; }
    // 0x170002D9
    public FieldType Host { get; set; }
    // 0x170002DA
    public ReturnType KeepAlive { get; set; }
    // 0x170002DB
    public ReturnType ReadWriteTimeout { get; set; }
    // 0x170002DC
    public ReturnType Method { get; set; }
    // 0x170002DD
    public ReturnType ProtocolVersion { get; set; }
    // 0x170002DE
    public T Proxy { get; set; }
    // 0x170002DF
    public FieldType RequestUri { get; set; }
    // 0x170002E0
    public FieldType SendChunked { get; set; }
    // 0x170002E1
    public FieldType ServicePoint { get; set; }
    // 0x170002E2
    public FieldType ServicePointNoLock { get; set; }
    // 0x170002E3
    public T Timeout { get; set; }
    // 0x170002E4
    public U TransferEncoding { get; set; }
    // 0x170002E5
    public T UseDefaultCredentials { get; set; }
    // 0x170002E6
    public T UnsafeAuthenticatedConnectionSharing { get; set; }
    // 0x170002E7
    public T ExpectContinue { get; set; }
    // 0x170002E8
    public T AuthUri { get; set; }
    // 0x170002E9
    public T ProxyQuery { get; set; }
    // 0x170002EA
    public T ServerCertValidationCallback { get; set; }
    // 0x170002EB
    public void FinishedReading { get; set; }
    // 0x170002EC
    public T Aborted { get; set; }
  }
}

namespace System.Net
{
  // token 0x0200025A
  public class HttpWebResponse : System.Net.WebResponse
  {
    // 0x0400097E
    System.Uri uri;
    // 0x0400097F
    System.Net.WebHeaderCollection webHeaders;
    // 0x04000980
    System.Net.CookieCollection cookieCollection;
    // 0x04000981
    string method;
    // 0x04000982
    System.Version version;
    // 0x04000983
    System.Net.HttpStatusCode statusCode;
    // 0x04000984
    string statusDescription;
    // 0x04000985
    long contentLength;
    // 0x04000986
    string contentType;
    // 0x04000987
    System.Net.CookieContainer cookie_container;
    // 0x04000988
    bool disposed;
    // 0x04000989
    System.IO.Stream stream;
    // 0x06000E5A  slot 65535  RVA 0x03C61E44
    internal void .ctor(System.Uri uri, string method, System.Net.HttpStatusCode status, System.Net.WebHeaderCollection headers);
    // 0x06000E5B  slot 65535  RVA 0x03C61F00
    internal void .ctor(System.Uri uri, string method, System.Net.WebResponseStream stream, System.Net.CookieContainer container);
    // 0x06000E5C  slot 65535  RVA 0x03C62400
    protected void .ctor(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext);
    // 0x06000E5D  slot 13  RVA 0x03C6273C
    public virtual System.Net.WebHeaderCollection get_Headers();
    // 0x06000E5E  slot 12  RVA 0x03C62744
    public virtual System.Uri get_ResponseUri();
    // 0x06000E5F  slot 14  RVA 0x03C627E0
    public virtual System.Net.HttpStatusCode get_StatusCode();
    // 0x06000E60  slot 15  RVA 0x03C627E8
    public virtual string get_StatusDescription();
    // 0x06000E61  slot 11  RVA 0x03C6280C
    public virtual System.IO.Stream GetResponseStream();
    // 0x06000E62  slot 6  RVA 0x03C628B4
    private virtual sealed void System.Runtime.Serialization.ISerializable.GetObjectData(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext);
    // 0x06000E63  slot 8  RVA 0x03C628C0
    protected virtual void GetObjectData(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext);
    // 0x06000E64  slot 9  RVA 0x03C62A6C
    public virtual void Close();
    // 0x06000E65  slot 7  RVA 0x03C62AA0
    private virtual sealed void System.IDisposable.Dispose();
    // 0x06000E66  slot 10  RVA 0x03C62AB0
    protected virtual void Dispose(bool disposing);
    // 0x06000E67  slot 65535  RVA 0x03C62768
    private void CheckDisposed();
    // 0x06000E68  slot 65535  RVA 0x03C621E0
    private void FillCookies();
    // 0x06000E69  slot 65535  RVA 0x03C62AC4
    public void .ctor();
    // 0x170002F0
    public T Headers { get; set; }
    // 0x170002F1
    public T ResponseUri { get; set; }
    // 0x170002F2
    public T StatusCode { get; set; }
    // 0x170002F3
    public T StatusDescription { get; set; }
  }
}

namespace System.Net
{
  // token 0x0200025B
  public interface ICredentialPolicy
  {
  }
}

namespace System.Net
{
  // token 0x0200025C
  internal sealed struct IPv6AddressFormatter
  {
    // 0x0400098A
    ushort[] address;
    // 0x0400098B
    long scopeId;
    // 0x06000E6A  slot 65535  RVA 0x03C653BC
    public void .ctor(ushort[] addr, long scopeId);
    // 0x06000E6B  slot 65535  RVA 0x03C66C20
    private static ushort SwapUShort(ushort number);
    // 0x06000E6C  slot 65535  RVA 0x03C66C2C
    private uint AsIPv4Int();
    // 0x06000E6D  slot 65535  RVA 0x03C66C78
    private bool IsIPv4Compatible();
    // 0x06000E6E  slot 65535  RVA 0x03C66CF0
    private bool IsIPv4Mapped();
    // 0x06000E6F  slot 3  RVA 0x03C653C4
    public virtual string ToString();
  }
}

namespace System.Net
{
  // token 0x0200025D
  internal class ListenerAsyncResult
  {
    // 0x0400098C
    System.Threading.ManualResetEvent handle;
    // 0x0400098D
    bool synch;
    // 0x0400098E
    bool completed;
    // 0x0400098F
    System.AsyncCallback cb;
    // 0x04000990
    object state;
    // 0x04000991
    System.Exception exception;
    // 0x04000992
    System.Net.HttpListenerContext context;
    // 0x04000993
    object locker;
    // 0x04000994
    System.Net.ListenerAsyncResult forward;
    // 0x04000995
    bool EndCalled;
    // 0x04000996
    bool InGet;
    // 0x04000997
    System.Threading.WaitCallback InvokeCB;
    // 0x06000E70  slot 65535  RVA 0x03028248
    public void .ctor(System.AsyncCallback cb, object state);
    // 0x06000E71  slot 65535  RVA 0x030282C4
    internal void Complete(System.Exception exc);
    // 0x06000E72  slot 65535  RVA 0x030284B8
    private static void InvokeCallback(object o);
    // 0x06000E73  slot 65535  RVA 0x030285F4
    internal void Complete(System.Net.HttpListenerContext context);
    // 0x06000E74  slot 65535  RVA 0x030285FC
    internal void Complete(System.Net.HttpListenerContext context, bool synch);
    // 0x06000E75  slot 65535  RVA 0x03028C8C
    internal System.Net.HttpListenerContext GetContext();
    // 0x06000E76  slot 6  RVA 0x03028CD4
    public virtual sealed object get_AsyncState();
    // 0x06000E77  slot 5  RVA 0x03028CE8
    public virtual sealed System.Threading.WaitHandle get_AsyncWaitHandle();
    // 0x06000E78  slot 7  RVA 0x03028E14
    public virtual sealed bool get_CompletedSynchronously();
    // 0x06000E79  slot 4  RVA 0x03028E28
    public virtual sealed bool get_IsCompleted();
    // 0x06000E7A  slot 65535  RVA 0x03028F10
    private static void .cctor();
    // 0x170002F4
    public T AsyncState { get; set; }
    // 0x170002F5
    public T AsyncWaitHandle { get; set; }
    // 0x170002F6
    public T CompletedSynchronously { get; set; }
    // 0x170002F7
    public T IsCompleted { get; set; }
  }
}

namespace System.Net
{
  // token 0x0200025E
  internal sealed class ListenerPrefix
  {
    // 0x04000998
    string original;
    // 0x04000999
    string host;
    // 0x0400099A
    ushort port;
    // 0x0400099B
    string path;
    // 0x0400099C
    bool secure;
    // 0x0400099D
    System.Net.HttpListener Listener;
    // 0x06000E7B  slot 65535  RVA 0x03028FA0
    public void .ctor(string prefix);
    // 0x06000E7C  slot 3  RVA 0x030292D0
    public virtual string ToString();
    // 0x06000E7D  slot 65535  RVA 0x030292D8
    public bool get_Secure();
    // 0x06000E7E  slot 65535  RVA 0x030292E0
    public string get_Host();
    // 0x06000E7F  slot 65535  RVA 0x030292E8
    public int get_Port();
    // 0x06000E80  slot 65535  RVA 0x030292F0
    public string get_Path();
    // 0x06000E81  slot 0  RVA 0x030292F8
    public virtual bool Equals(object o);
    // 0x06000E82  slot 2  RVA 0x03029388
    public virtual int GetHashCode();
    // 0x06000E83  slot 65535  RVA 0x03028FD4
    private void Parse(string uri);
    // 0x06000E84  slot 65535  RVA 0x030293A8
    public static void CheckUri(string uri);
    // 0x170002F8
    public T Secure { get; set; }
    // 0x170002F9
    public T Host { get; set; }
    // 0x170002FA
    public T Port { get; set; }
    // 0x170002FB
    public T Path { get; set; }
  }
}

  // token 0x02000260
  private sealed enum State
  {
    // 0x040009A8
    int value__;
    // 0x040009A9
    State None;
    // 0x040009AA
    State PartialSize;
    // 0x040009AB
    State Body;
    // 0x040009AC
    State BodyFinished;
    // 0x040009AD
    State Trailer;
  }

  // token 0x02000261
  private class Chunk
  {
    // 0x040009AE
    byte[] Bytes;
    // 0x040009AF
    int Offset;
    // 0x06000E96  slot 65535  RVA 0x021A392C
    public void .ctor(byte[] chunk);
    // 0x06000E97  slot 65535  RVA 0x021A3958
    public int Read(byte[] buffer, int offset, int size);
  }

namespace System.Net
{
  // token 0x0200025F
  internal class MonoChunkStream
  {
    // 0x0400099E
    System.Net.WebHeaderCollection headers;
    // 0x0400099F
    int chunkSize;
    // 0x040009A0
    int chunkRead;
    // 0x040009A1
    int totalWritten;
    // 0x040009A2
    State state;
    // 0x040009A3
    System.Text.StringBuilder saved;
    // 0x040009A4
    bool sawCR;
    // 0x040009A5
    bool gotit;
    // 0x040009A6
    int trailerState;
    // 0x040009A7
    System.Collections.ArrayList chunks;
    // 0x06000E85  slot 65535  RVA 0x03033074
    public void .ctor(byte[] buffer, int offset, int size, System.Net.WebHeaderCollection headers);
    // 0x06000E86  slot 65535  RVA 0x030330D4
    public void .ctor(System.Net.WebHeaderCollection headers);
    // 0x06000E87  slot 65535  RVA 0x030331B0
    public void ResetBuffer();
    // 0x06000E88  slot 65535  RVA 0x030331E4
    public void WriteAndReadBack(byte[] buffer, int offset, int size, int read);
    // 0x06000E89  slot 65535  RVA 0x03033264
    public int Read(byte[] buffer, int offset, int size);
    // 0x06000E8A  slot 65535  RVA 0x03033268
    private int ReadFromChunks(byte[] buffer, int offset, int size);
    // 0x06000E8B  slot 65535  RVA 0x03033184
    public void Write(byte[] buffer, int offset, int size);
    // 0x06000E8C  slot 65535  RVA 0x03033520
    private void InternalWrite(byte[] buffer, int offset, int size);
    // 0x06000E8D  slot 65535  RVA 0x03033EEC
    public bool get_WantMore();
    // 0x06000E8E  slot 65535  RVA 0x03033F14
    public bool get_DataAvailable();
    // 0x06000E8F  slot 65535  RVA 0x03034018
    public int get_ChunkLeft();
    // 0x06000E90  slot 65535  RVA 0x0303396C
    private State ReadBody(byte[] buffer, int offset, int size);
    // 0x06000E91  slot 65535  RVA 0x03033660
    private State GetChunkSize(byte[] buffer, int offset, int size);
    // 0x06000E92  slot 65535  RVA 0x03034078
    private static string RemoveChunkExtension(string input);
    // 0x06000E93  slot 65535  RVA 0x03033AA4
    private State ReadCRLF(byte[] buffer, int offset, int size);
    // 0x06000E94  slot 65535  RVA 0x03033BBC
    private State ReadTrailer(byte[] buffer, int offset, int size);
    // 0x06000E95  slot 65535  RVA 0x03034024
    private static void ThrowProtocolViolation(string message);
    // 0x170002FC
    public T WantMore { get; set; }
    // 0x170002FD
    public T DataAvailable { get; set; }
    // 0x170002FE
    public T ChunkLeft { get; set; }
  }
}

namespace System.Net
{
  // token 0x02000262
  internal class NtlmClient
  {
    // 0x040009B0
    System.Net.IAuthenticationModule authObject;
    // 0x06000E98  slot 65535  RVA 0x0303D798
    public void .ctor();
    // 0x06000E99  slot 4  RVA 0x0303D800
    public virtual sealed System.Net.Authorization Authenticate(string challenge, System.Net.WebRequest webRequest, System.Net.ICredentials credentials);
    // 0x06000E9A  slot 5  RVA 0x0303D8E8
    public virtual sealed System.Net.Authorization PreAuthenticate(System.Net.WebRequest webRequest, System.Net.ICredentials credentials);
    // 0x06000E9B  slot 6  RVA 0x0303D8F0
    public virtual sealed string get_AuthenticationType();
    // 0x170002FF
    public T AuthenticationType { get; set; }
  }
}

namespace System.Net
{
  // token 0x02000263
  internal class RequestStream : System.IO.Stream
  {
    // 0x040009B1
    byte[] buffer;
    // 0x040009B2
    int offset;
    // 0x040009B3
    int length;
    // 0x040009B4
    long remaining_body;
    // 0x040009B5
    bool disposed;
    // 0x040009B6
    System.IO.Stream stream;
    // 0x06000E9C  slot 65535  RVA 0x02FC38A0
    internal void .ctor(System.IO.Stream stream, byte[] buffer, int offset, int length);
    // 0x06000E9D  slot 65535  RVA 0x02FC38A8
    internal void .ctor(System.IO.Stream stream, byte[] buffer, int offset, int length, long contentlength);
    // 0x06000E9E  slot 7  RVA 0x02FC394C
    public virtual bool get_CanRead();
    // 0x06000E9F  slot 8  RVA 0x02FC3954
    public virtual bool get_CanSeek();
    // 0x06000EA0  slot 9  RVA 0x02FC395C
    public virtual bool get_CanWrite();
    // 0x06000EA1  slot 10  RVA 0x02FC3964
    public virtual long get_Length();
    // 0x06000EA2  slot 11  RVA 0x02FC39A4
    public virtual long get_Position();
    // 0x06000EA3  slot 12  RVA 0x02FC39E4
    public virtual void set_Position(long value);
    // 0x06000EA4  slot 18  RVA 0x02FC3A24
    public virtual void Close();
    // 0x06000EA5  slot 20  RVA 0x02FC3A30
    public virtual void Flush();
    // 0x06000EA6  slot 65535  RVA 0x02FC3A34
    private int FillFromBuffer(byte[] buffer, int off, int count);
    // 0x06000EA7  slot 30  RVA 0x02FC3CE0
    public virtual int Read(byte[] buffer, int offset, int count);
    // 0x06000EA8  slot 22  RVA 0x02FC3E20
    public virtual System.IAsyncResult BeginRead(byte[] buffer, int offset, int count, System.AsyncCallback cback, object state);
    // 0x06000EA9  slot 23  RVA 0x02FC4068
    public virtual int EndRead(System.IAsyncResult ares);
    // 0x06000EAA  slot 28  RVA 0x02FC433C
    public virtual long Seek(long offset, System.IO.SeekOrigin origin);
    // 0x06000EAB  slot 29  RVA 0x02FC437C
    public virtual void SetLength(long value);
    // 0x06000EAC  slot 32  RVA 0x02FC43BC
    public virtual void Write(byte[] buffer, int offset, int count);
    // 0x06000EAD  slot 25  RVA 0x02FC43FC
    public virtual System.IAsyncResult BeginWrite(byte[] buffer, int offset, int count, System.AsyncCallback cback, object state);
    // 0x06000EAE  slot 26  RVA 0x02FC443C
    public virtual void EndWrite(System.IAsyncResult async_result);
    // 0x17000300
    public T CanRead { get; set; }
    // 0x17000301
    public T CanSeek { get; set; }
    // 0x17000302
    public T CanWrite { get; set; }
    // 0x17000303
    public T Length { get; set; }
    // 0x17000304
    public T Position { get; set; }
  }
}

namespace System.Net
{
  // token 0x02000264
  internal class ResponseStream : System.IO.Stream
  {
    // 0x040009B7
    System.Net.HttpListenerResponse response;
    // 0x040009B8
    bool ignore_errors;
    // 0x040009B9
    bool disposed;
    // 0x040009BA
    bool trailer_sent;
    // 0x040009BB
    System.IO.Stream stream;
    // 0x040009BC
    byte[] crlf;
    // 0x06000EAF  slot 65535  RVA 0x02FC447C
    internal void .ctor(System.IO.Stream stream, System.Net.HttpListenerResponse response, bool ignore_errors);
    // 0x06000EB0  slot 7  RVA 0x02FC4510
    public virtual bool get_CanRead();
    // 0x06000EB1  slot 8  RVA 0x02FC4518
    public virtual bool get_CanSeek();
    // 0x06000EB2  slot 9  RVA 0x02FC4520
    public virtual bool get_CanWrite();
    // 0x06000EB3  slot 10  RVA 0x02FC4528
    public virtual long get_Length();
    // 0x06000EB4  slot 11  RVA 0x02FC4568
    public virtual long get_Position();
    // 0x06000EB5  slot 12  RVA 0x02FC45A8
    public virtual void set_Position(long value);
    // 0x06000EB6  slot 18  RVA 0x02FC45E8
    public virtual void Close();
    // 0x06000EB7  slot 65535  RVA 0x02FC4860
    private System.IO.MemoryStream GetHeaders(bool closing);
    // 0x06000EB8  slot 20  RVA 0x02FC4B70
    public virtual void Flush();
    // 0x06000EB9  slot 65535  RVA 0x02FC49BC
    private static byte[] GetChunkSizeBytes(int size, bool final);
    // 0x06000EBA  slot 65535  RVA 0x02FC4AA0
    internal void InternalWrite(byte[] buffer, int offset, int count);
    // 0x06000EBB  slot 32  RVA 0x02FC4B74
    public virtual void Write(byte[] buffer, int offset, int count);
    // 0x06000EBC  slot 25  RVA 0x02FC4E9C
    public virtual System.IAsyncResult BeginWrite(byte[] buffer, int offset, int count, System.AsyncCallback cback, object state);
    // 0x06000EBD  slot 26  RVA 0x02FC50E8
    public virtual void EndWrite(System.IAsyncResult ares);
    // 0x06000EBE  slot 30  RVA 0x02FC5338
    public virtual int Read(byte[] buffer, int offset, int count);
    // 0x06000EBF  slot 22  RVA 0x02FC5378
    public virtual System.IAsyncResult BeginRead(byte[] buffer, int offset, int count, System.AsyncCallback cback, object state);
    // 0x06000EC0  slot 23  RVA 0x02FC53B8
    public virtual int EndRead(System.IAsyncResult ares);
    // 0x06000EC1  slot 28  RVA 0x02FC53F8
    public virtual long Seek(long offset, System.IO.SeekOrigin origin);
    // 0x06000EC2  slot 29  RVA 0x02FC5438
    public virtual void SetLength(long value);
    // 0x06000EC3  slot 65535  RVA 0x02FC5478
    private static void .cctor();
    // 0x17000305
    public T CanRead { get; set; }
    // 0x17000306
    public T CanSeek { get; set; }
    // 0x17000307
    public T CanWrite { get; set; }
    // 0x17000308
    public T Length { get; set; }
    // 0x17000309
    public T Position { get; set; }
  }
}

namespace System.Net
{
  // token 0x02000265
  public class ServicePoint
  {
    // 0x040009BD
    System.Uri uri;
    // 0x040009BE
    System.DateTime lastDnsResolve;
    // 0x040009BF
    System.Version protocolVersion;
    // 0x040009C0
    System.Net.IPHostEntry host;
    // 0x040009C1
    bool usesProxy;
    // 0x040009C2
    bool sendContinue;
    // 0x040009C3
    bool useConnect;
    // 0x040009C4
    object hostE;
    // 0x040009C5
    bool useNagle;
    // 0x040009C6
    System.Net.BindIPEndPoint endPointCallback;
    // 0x040009C7
    bool tcp_keepalive;
    // 0x040009C8
    int tcp_keepalive_time;
    // 0x040009C9
    int tcp_keepalive_interval;
    // 0x040009CA
    System.Net.ServicePointScheduler <Scheduler>k__BackingField;
    // 0x040009CB
    object m_ServerCertificateOrBytes;
    // 0x040009CC
    object m_ClientCertificateOrBytes;
    // 0x06000EC4  slot 65535  RVA 0x02FC7464
    internal void .ctor(System.Uri uri, int connectionLimit, int maxIdleTime);
    // 0x06000EC5  slot 65535  RVA 0x02FC7700
    internal System.Net.ServicePointScheduler get_Scheduler();
    // 0x06000EC6  slot 65535  RVA 0x02FC7708
    public System.Uri get_Address();
    // 0x06000EC7  slot 65535  RVA 0x02FC7710
    public int get_ConnectionLimit();
    // 0x06000EC8  slot 4  RVA 0x02FC772C
    public virtual System.Version get_ProtocolVersion();
    // 0x06000EC9  slot 65535  RVA 0x02FC7734
    public void set_Expect100Continue(bool value);
    // 0x06000ECA  slot 65535  RVA 0x02FC7740
    public bool get_UseNagleAlgorithm();
    // 0x06000ECB  slot 65535  RVA 0x02FC7748
    public void set_UseNagleAlgorithm(bool value);
    // 0x06000ECC  slot 65535  RVA 0x02FC7754
    internal bool get_SendContinue();
    // 0x06000ECD  slot 65535  RVA 0x02FC7858
    internal void set_SendContinue(bool value);
    // 0x06000ECE  slot 65535  RVA 0x02FC7864
    public void SetTcpKeepAlive(bool enabled, int keepAliveTime, int keepAliveInterval);
    // 0x06000ECF  slot 65535  RVA 0x02FC7918
    internal void KeepAliveSetup(System.Net.Sockets.Socket socket);
    // 0x06000ED0  slot 65535  RVA 0x02FC79D8
    private static void PutBytes(byte[] bytes, uint v, int offset);
    // 0x06000ED1  slot 65535  RVA 0x02FC7B34
    internal bool get_UsesProxy();
    // 0x06000ED2  slot 65535  RVA 0x02FC7B3C
    internal void set_UsesProxy(bool value);
    // 0x06000ED3  slot 65535  RVA 0x02FC7B48
    internal bool get_UseConnect();
    // 0x06000ED4  slot 65535  RVA 0x02FC7B50
    internal void set_UseConnect(bool value);
    // 0x06000ED5  slot 65535  RVA 0x02FC7B5C
    private bool get_HasTimedOut();
    // 0x06000ED6  slot 65535  RVA 0x02FC7CB8
    internal System.Net.IPHostEntry get_HostEntry();
    // 0x06000ED7  slot 65535  RVA 0x02FC8074
    internal void SetVersion(System.Version version);
    // 0x06000ED8  slot 65535  RVA 0x02FC807C
    internal void SendRequest(System.Net.WebOperation operation, string groupName);
    // 0x06000ED9  slot 65535  RVA 0x02FC8248
    internal void UpdateServerCertificate(System.Security.Cryptography.X509Certificates.X509Certificate certificate);
    // 0x06000EDA  slot 65535  RVA 0x02FC8288
    internal void UpdateClientCertificate(System.Security.Cryptography.X509Certificates.X509Certificate certificate);
    // 0x06000EDB  slot 65535  RVA 0x02FC82C8
    internal bool CallEndPointDelegate(System.Net.Sockets.Socket sock, System.Net.IPEndPoint remote);
    // 0x1700030A
    public T Scheduler { get; set; }
    // 0x1700030B
    public T Address { get; set; }
    // 0x1700030C
    public T ConnectionLimit { get; set; }
    // 0x1700030D
    public T ProtocolVersion { get; set; }
    // 0x1700030E
    public void Expect100Continue { get; set; }
    // 0x1700030F
    public T UseNagleAlgorithm { get; set; }
    // 0x17000310
    public T SendContinue { get; set; }
    // 0x17000311
    public ArrayType UsesProxy { get; set; }
    // 0x17000312
    public ReturnType UseConnect { get; set; }
    // 0x17000313
    public FieldType HasTimedOut { get; set; }
    // 0x17000314
    public FieldType HostEntry { get; set; }
  }
}

  // token 0x02000267
  private class SPKey
  {
    // 0x040009DB
    System.Uri uri;
    // 0x040009DC
    System.Uri proxy;
    // 0x040009DD
    bool use_connect;
    // 0x06000EE3  slot 65535  RVA 0x021A82F0
    public void .ctor(System.Uri uri, System.Uri proxy, bool use_connect);
    // 0x06000EE4  slot 65535  RVA 0x021A8334
    public bool get_UsesProxy();
    // 0x06000EE5  slot 2  RVA 0x021A83A0
    public virtual int GetHashCode();
    // 0x06000EE6  slot 0  RVA 0x021A8480
    public virtual bool Equals(object obj);
    // 0x17000319
    public T UsesProxy { get; set; }
  }

namespace System.Net
{
  // token 0x02000266
  public class ServicePointManager
  {
    // 0x040009CD
    System.Collections.Specialized.HybridDictionary servicePoints;
    // 0x040009CE
    System.Net.ICertificatePolicy policy;
    // 0x040009CF
    int defaultConnectionLimit;
    // 0x040009D0
    int maxServicePointIdleTime;
    // 0x040009D1
    int maxServicePoints;
    // 0x040009D2
    int dnsRefreshTimeout;
    // 0x040009D3
    bool _checkCRL;
    // 0x040009D4
    System.Net.SecurityProtocolType _securityProtocol;
    // 0x040009D5
    bool expectContinue;
    // 0x040009D6
    bool useNagle;
    // 0x040009D7
    System.Net.ServerCertValidationCallback server_cert_cb;
    // 0x040009D8
    bool tcp_keepalive;
    // 0x040009D9
    int tcp_keepalive_time;
    // 0x040009DA
    int tcp_keepalive_interval;
    // 0x06000EDC  slot 65535  RVA 0x02FC863C
    private static void .cctor();
    // 0x06000EDD  slot 65535  RVA 0x02FC8708
    internal static System.Net.ICertificatePolicy GetLegacyCertificatePolicy();
    // 0x06000EDE  slot 65535  RVA 0x02FC876C
    public static bool get_CheckCertificateRevocationList();
    // 0x06000EDF  slot 65535  RVA 0x02FC87D0
    public static int get_DnsRefreshTimeout();
    // 0x06000EE0  slot 65535  RVA 0x02FC8834
    public static System.Net.SecurityProtocolType get_SecurityProtocol();
    // 0x06000EE1  slot 65535  RVA 0x02FC8898
    internal static System.Net.ServerCertValidationCallback get_ServerCertValidationCallback();
    // 0x06000EE2  slot 65535  RVA 0x02FC88FC
    public static System.Net.ServicePoint FindServicePoint(System.Uri address, System.Net.IWebProxy proxy);
    // 0x17000315
    public T CheckCertificateRevocationList { get; set; }
    // 0x17000316
    public T DnsRefreshTimeout { get; set; }
    // 0x17000317
    public T SecurityProtocol { get; set; }
    // 0x17000318
    public T ServerCertValidationCallback { get; set; }
  }
}

  // token 0x02000269
  private class ConnectionGroup
  {
    // 0x040009EB
    System.Net.ServicePointScheduler <Scheduler>k__BackingField;
    // 0x040009EC
    string <Name>k__BackingField;
    // 0x040009ED
    int nextId;
    // 0x040009EE
    int ID;
    // 0x040009EF
    System.Collections.Generic.LinkedList<System.Net.WebConnection> connections;
    // 0x040009F0
    System.Collections.Generic.LinkedList<System.Net.WebOperation> queue;
    // 0x06000EF8  slot 65535  RVA 0x021A95E0
    public System.Net.ServicePointScheduler get_Scheduler();
    // 0x06000EF9  slot 65535  RVA 0x021A95E8
    public void .ctor(System.Net.ServicePointScheduler scheduler, string name);
    // 0x06000EFA  slot 65535  RVA 0x021A9030
    public bool IsEmpty();
    // 0x06000EFB  slot 65535  RVA 0x021A96E4
    public void RemoveConnection(System.Net.WebConnection connection);
    // 0x06000EFC  slot 65535  RVA 0x021A976C
    public void Cleanup();
    // 0x06000EFD  slot 65535  RVA 0x021A985C
    public void EnqueueOperation(System.Net.WebOperation operation);
    // 0x06000EFE  slot 65535  RVA 0x021A98C0
    public System.Net.WebOperation GetNextOperation();
    // 0x06000EFF  slot 65535  RVA 0x021A99B8
    public System.Net.WebConnection FindIdleConnection(System.Net.WebOperation operation);
    // 0x06000F00  slot 65535  RVA 0x021A9D0C
    public System.ValueTuple<System.Net.WebConnection, bool> CreateOrReuseConnection(System.Net.WebOperation operation, bool force);
    // 0x1700031D
    public T Scheduler { get; set; }
  }

  // token 0x0200026B
  private sealed struct <WaitAsync>d__3
  {
    // 0x040009F2
    int <>1__state;
    // 0x040009F3
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder<bool> <>t__builder;
    // 0x040009F4
    int millisecondTimeout;
    // 0x040009F5
    AsyncManualResetEvent <>4__this;
    // 0x040009F6
    System.Threading.Tasks.Task <timeoutTask>5__1;
    // 0x040009F7
    ConfiguredTaskAwaiter<System.Threading.Tasks.Task> <>u__1;
    // 0x06000F05  slot 4  RVA 0x02835A04
    private virtual sealed void MoveNext();
    // 0x06000F06  slot 5  RVA 0x02835D38
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x0200026C
  private sealed class <>c
  {
    // 0x040009F8
    <>c <>9;
    // 0x040009F9
    System.Func<object, bool> <>9__4_0;
    // 0x06000F07  slot 65535  RVA 0x028358FC
    private static void .cctor();
    // 0x06000F08  slot 65535  RVA 0x0283595C
    public void .ctor();
    // 0x06000F09  slot 65535  RVA 0x02835964
    internal bool <Set>b__4_0(object s);
  }

  // token 0x0200026A
  private class AsyncManualResetEvent
  {
    // 0x040009F1
    System.Threading.Tasks.TaskCompletionSource<bool> m_tcs;
    // 0x06000F01  slot 65535  RVA 0x021A9174
    public System.Threading.Tasks.Task<bool> WaitAsync(int millisecondTimeout);
    // 0x06000F02  slot 65535  RVA 0x021A92C0
    public void Set();
    // 0x06000F03  slot 65535  RVA 0x021A90A8
    public void Reset();
    // 0x06000F04  slot 65535  RVA 0x021A953C
    public void .ctor(bool state);
  }

  // token 0x0200026D
  private sealed struct <StartScheduler>d__32
  {
    // 0x040009FA
    int <>1__state;
    // 0x040009FB
    System.Runtime.CompilerServices.AsyncVoidMethodBuilder <>t__builder;
    // 0x040009FC
    System.Net.ServicePointScheduler <>4__this;
    // 0x040009FD
    System.Collections.Generic.List<System.Threading.Tasks.Task> <taskList>5__1;
    // 0x040009FE
    System.ValueTuple<ConnectionGroup, System.Net.WebOperation>[] <operationArray>5__2;
    // 0x040009FF
    System.ValueTuple<ConnectionGroup, System.Net.WebConnection, System.Threading.Tasks.Task>[] <idleArray>5__3;
    // 0x04000A00
    ConfiguredTaskAwaiter<System.Threading.Tasks.Task> <>u__1;
    // 0x06000F0A  slot 4  RVA 0x021A8590
    private virtual sealed void MoveNext();
    // 0x06000F0B  slot 5  RVA 0x021A92B4
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

namespace System.Net
{
  // token 0x02000268
  internal class ServicePointScheduler
  {
    // 0x040009DE
    System.Net.ServicePoint <ServicePoint>k__BackingField;
    // 0x040009DF
    int running;
    // 0x040009E0
    int maxIdleTime;
    // 0x040009E1
    AsyncManualResetEvent schedulerEvent;
    // 0x040009E2
    ConnectionGroup defaultGroup;
    // 0x040009E3
    System.Collections.Generic.Dictionary<string, ConnectionGroup> groups;
    // 0x040009E4
    System.Collections.Generic.LinkedList<System.ValueTuple<ConnectionGroup, System.Net.WebOperation>> operations;
    // 0x040009E5
    System.Collections.Generic.LinkedList<System.ValueTuple<ConnectionGroup, System.Net.WebConnection, System.Threading.Tasks.Task>> idleConnections;
    // 0x040009E6
    int currentConnections;
    // 0x040009E7
    int connectionLimit;
    // 0x040009E8
    System.DateTime idleSince;
    // 0x040009E9
    int nextId;
    // 0x040009EA
    int ID;
    // 0x06000EE7  slot 65535  RVA 0x02FC9020
    public System.Net.ServicePoint get_ServicePoint();
    // 0x06000EE8  slot 65535  RVA 0x02FC9028
    public int get_MaxIdleTime();
    // 0x06000EE9  slot 65535  RVA 0x02FC9030
    public int get_ConnectionLimit();
    // 0x06000EEA  slot 65535  RVA 0x02FC7528
    public void .ctor(System.Net.ServicePoint servicePoint, int connectionLimit, int maxIdleTime);
    // 0x06000EEB  slot 65535  RVA 0x02FC9038
    public void Run();
    // 0x06000EEC  slot 65535  RVA 0x02FC9134
    private void StartScheduler();
    // 0x06000EED  slot 65535  RVA 0x02FC91F4
    private void Cleanup();
    // 0x06000EEE  slot 65535  RVA 0x02FC93CC
    private void RunSchedulerIteration();
    // 0x06000EEF  slot 65535  RVA 0x02FC9694
    private bool OperationCompleted(ConnectionGroup group, System.Net.WebOperation operation, System.Threading.Tasks.Task<System.ValueTuple<bool, System.Net.WebOperation>> task);
    // 0x06000EF0  slot 65535  RVA 0x02FC99C4
    private void CloseIdleConnection(ConnectionGroup group, System.Net.WebConnection connection);
    // 0x06000EF1  slot 65535  RVA 0x02FC959C
    private bool SchedulerIteration(ConnectionGroup group);
    // 0x06000EF2  slot 65535  RVA 0x02FC9A04
    private void RemoveOperation(System.Net.WebOperation operation);
    // 0x06000EF3  slot 65535  RVA 0x02FC98F4
    private void RemoveIdleConnection(System.Net.WebConnection connection);
    // 0x06000EF4  slot 65535  RVA 0x02FC8154
    public void SendRequest(System.Net.WebOperation operation, string groupName);
    // 0x06000EF5  slot 65535  RVA 0x02FC9AD4
    private ConnectionGroup GetConnectionGroup(string name);
    // 0x06000EF6  slot 65535  RVA 0x02FC9CC8
    private void OnConnectionCreated(System.Net.WebConnection connection);
    // 0x06000EF7  slot 65535  RVA 0x02FC9CD4
    private void OnConnectionClosed(System.Net.WebConnection connection);
    // 0x1700031A
    public T ServicePoint { get; set; }
    // 0x1700031B
    public T MaxIdleTime { get; set; }
    // 0x1700031C
    public T ConnectionLimit { get; set; }
  }
}

  // token 0x0200026F
  private sealed enum State
  {
    // 0x04000A02
    int value__;
    // 0x04000A03
    State Running;
    // 0x04000A04
    State Completed;
    // 0x04000A05
    State Canceled;
    // 0x04000A06
    State Faulted;
  }

  // token 0x02000270
  private class Result
  {
    // 0x04000A07
    State <State>k__BackingField;
    // 0x04000A08
    System.Runtime.ExceptionServices.ExceptionDispatchInfo <Error>k__BackingField;
    // 0x06000F13  slot 65535  RVA 0x02828910
    public State get_State();
    // 0x06000F14  slot 65535  RVA 0x02828918
    public System.Runtime.ExceptionServices.ExceptionDispatchInfo get_Error();
    // 0x06000F15  slot 65535  RVA 0x02828920
    public void .ctor(State state, System.Runtime.ExceptionServices.ExceptionDispatchInfo error);
    // 0x1700031F
    public T State { get; set; }
    // 0x17000320
    public T Error { get; set; }
  }

  // token 0x02000271
  private sealed struct <WaitForCompletion>d__8
  {
    // 0x04000A09
    int <>1__state;
    // 0x04000A0A
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder<bool> <>t__builder;
    // 0x04000A0B
    System.Net.WebCompletionSource <>4__this;
    // 0x04000A0C
    bool throwOnError;
    // 0x04000A0D
    ConfiguredTaskAwaiter<Result> <>u__1;
    // 0x06000F16  slot 4  RVA 0x02828660
    private virtual sealed void MoveNext();
    // 0x06000F17  slot 5  RVA 0x028288B4
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

namespace System.Net
{
  // token 0x0200026E
  internal class WebCompletionSource
  {
    // 0x04000A01
    System.Threading.Tasks.TaskCompletionSource<Result> completion;
    // 0x06000F0C  slot 65535  RVA 0x027E7410
    public void .ctor();
    // 0x06000F0D  slot 65535  RVA 0x027E748C
    public bool TrySetCompleted();
    // 0x06000F0E  slot 65535  RVA 0x027E7518
    public bool TrySetCanceled();
    // 0x06000F0F  slot 65535  RVA 0x027E75E4
    public bool TrySetException(System.Exception error);
    // 0x06000F10  slot 65535  RVA 0x027E768C
    public bool get_IsCompleted();
    // 0x06000F11  slot 65535  RVA 0x027E76E0
    public void ThrowOnError();
    // 0x06000F12  slot 65535  RVA 0x027E7784
    public System.Threading.Tasks.Task<bool> WaitForCompletion(bool throwOnError);
    // 0x1700031E
    public T IsCompleted { get; set; }
  }
}

namespace System.Net
{
  // token 0x02000272
  internal sealed enum ReadState
  {
    // 0x04000A0E
    int value__;
    // 0x04000A0F
    System.Net.ReadState None;
    // 0x04000A10
    System.Net.ReadState Status;
    // 0x04000A11
    System.Net.ReadState Headers;
    // 0x04000A12
    System.Net.ReadState Content;
    // 0x04000A13
    System.Net.ReadState Aborted;
  }
}

  // token 0x02000274
  private sealed struct <Connect>d__16
  {
    // 0x04000A1F
    int <>1__state;
    // 0x04000A20
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder <>t__builder;
    // 0x04000A21
    System.Net.WebConnection <>4__this;
    // 0x04000A22
    System.Net.WebOperation operation;
    // 0x04000A23
    System.Threading.CancellationToken cancellationToken;
    // 0x04000A24
    System.Exception <connectException>5__1;
    // 0x04000A25
    System.Net.IPAddress[] <>7__wrap1;
    // 0x04000A26
    int <>7__wrap2;
    // 0x04000A27
    ConfiguredTaskAwaiter <>u__1;
    // 0x06000F33  slot 4  RVA 0x0282895C
    private virtual sealed void MoveNext();
    // 0x06000F34  slot 5  RVA 0x02829108
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x02000275
  private sealed struct <CreateStream>d__18
  {
    // 0x04000A28
    int <>1__state;
    // 0x04000A29
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder<bool> <>t__builder;
    // 0x04000A2A
    System.Net.WebConnection <>4__this;
    // 0x04000A2B
    System.Net.WebOperation operation;
    // 0x04000A2C
    bool reused;
    // 0x04000A2D
    System.Threading.CancellationToken cancellationToken;
    // 0x04000A2E
    System.Net.Sockets.NetworkStream <stream>5__1;
    // 0x04000A2F
    ConfiguredTaskAwaiter <>u__1;
    // 0x04000A30
    ConfiguredTaskAwaiter<System.IO.Stream> <>u__2;
    // 0x06000F35  slot 4  RVA 0x02829114
    private virtual sealed void MoveNext();
    // 0x06000F36  slot 5  RVA 0x028297E0
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x02000276
  private sealed struct <InitConnection>d__19
  {
    // 0x04000A31
    int <>1__state;
    // 0x04000A32
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Net.WebRequestStream> <>t__builder;
    // 0x04000A33
    System.Net.WebOperation operation;
    // 0x04000A34
    System.Threading.CancellationToken cancellationToken;
    // 0x04000A35
    System.Net.WebConnection <>4__this;
    // 0x04000A36
    bool <reused>5__1;
    // 0x04000A37
    ConfiguredTaskAwaiter <>u__1;
    // 0x04000A38
    ConfiguredTaskAwaiter<bool> <>u__2;
    // 0x06000F37  slot 4  RVA 0x0282983C
    private virtual sealed void MoveNext();
    // 0x06000F38  slot 5  RVA 0x02829D3C
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

namespace System.Net
{
  // token 0x02000273
  internal class WebConnection
  {
    // 0x04000A14
    System.Net.NetworkCredential ntlm_credentials;
    // 0x04000A15
    bool ntlm_authenticated;
    // 0x04000A16
    bool unsafe_sharing;
    // 0x04000A17
    System.IO.Stream networkStream;
    // 0x04000A18
    System.Net.Sockets.Socket socket;
    // 0x04000A19
    Mono.Net.Security.MonoTlsStream monoTlsStream;
    // 0x04000A1A
    System.Net.WebConnectionTunnel tunnel;
    // 0x04000A1B
    int disposed;
    // 0x04000A1C
    System.Net.ServicePoint <ServicePoint>k__BackingField;
    // 0x04000A1D
    System.DateTime idleSince;
    // 0x04000A1E
    System.Net.WebOperation currentOperation;
    // 0x06000F18  slot 65535  RVA 0x027E78C4
    public System.Net.ServicePoint get_ServicePoint();
    // 0x06000F19  slot 65535  RVA 0x027E78CC
    public void .ctor(System.Net.ServicePoint sPoint);
    // 0x06000F1A  slot 65535  RVA 0x027E78F8
    private bool CanReuse();
    // 0x06000F1B  slot 65535  RVA 0x027E792C
    private bool CheckReusable();
    // 0x06000F1C  slot 65535  RVA 0x027E79D4
    private System.Threading.Tasks.Task Connect(System.Net.WebOperation operation, System.Threading.CancellationToken cancellationToken);
    // 0x06000F1D  slot 65535  RVA 0x027E7AF8
    private System.Threading.Tasks.Task<bool> CreateStream(System.Net.WebOperation operation, bool reused, System.Threading.CancellationToken cancellationToken);
    // 0x06000F1E  slot 65535  RVA 0x027E7C5C
    internal System.Threading.Tasks.Task<System.Net.WebRequestStream> InitConnection(System.Net.WebOperation operation, System.Threading.CancellationToken cancellationToken);
    // 0x06000F1F  slot 65535  RVA 0x027E7D9C
    internal static System.Net.WebException GetException(System.Net.WebExceptionStatus status, System.Exception error);
    // 0x06000F20  slot 65535  RVA 0x027E7F6C
    internal static bool ReadLine(byte[] buffer, int start, int max, string output);
    // 0x06000F21  slot 65535  RVA 0x027E8170
    internal bool CanReuseConnection(System.Net.WebOperation operation);
    // 0x06000F22  slot 65535  RVA 0x027E85E4
    private bool PrepareSharingNtlm(System.Net.WebOperation operation);
    // 0x06000F23  slot 65535  RVA 0x027E891C
    private void Reset();
    // 0x06000F24  slot 65535  RVA 0x027E89E8
    private void Close(bool reset);
    // 0x06000F25  slot 65535  RVA 0x027E8AB8
    private void CloseSocket();
    // 0x06000F26  slot 65535  RVA 0x027E85D4
    public bool get_Closed();
    // 0x06000F27  slot 65535  RVA 0x027E8CD8
    public System.DateTime get_IdleSince();
    // 0x06000F28  slot 65535  RVA 0x027E8CE0
    public bool StartOperation(System.Net.WebOperation operation, bool reused);
    // 0x06000F29  slot 65535  RVA 0x027E91D0
    public bool Continue(System.Net.WebOperation next);
    // 0x06000F2A  slot 65535  RVA 0x027E9358
    private void Dispose(bool disposing);
    // 0x06000F2B  slot 4  RVA 0x027E93A0
    public virtual sealed void Dispose();
    // 0x06000F2C  slot 65535  RVA 0x027E89DC
    private void ResetNtlm();
    // 0x06000F2D  slot 65535  RVA 0x027E93A8
    internal bool get_NtlmAuthenticated();
    // 0x06000F2E  slot 65535  RVA 0x027E93B0
    internal void set_NtlmAuthenticated(bool value);
    // 0x06000F2F  slot 65535  RVA 0x027E93BC
    internal System.Net.NetworkCredential get_NtlmCredential();
    // 0x06000F30  slot 65535  RVA 0x027E93C4
    internal void set_NtlmCredential(System.Net.NetworkCredential value);
    // 0x06000F31  slot 65535  RVA 0x027E93CC
    internal bool get_UnsafeAuthenticatedConnectionSharing();
    // 0x06000F32  slot 65535  RVA 0x027E93D4
    internal void set_UnsafeAuthenticatedConnectionSharing(bool value);
    // 0x17000321
    public T ServicePoint { get; set; }
    // 0x17000322
    public FieldType Closed { get; set; }
    // 0x17000323
    public ReturnType IdleSince { get; set; }
    // 0x17000324
    public ReturnType NtlmAuthenticated { get; set; }
    // 0x17000325
    public ReturnType NtlmCredential { get; set; }
    // 0x17000326
    public ReturnType UnsafeAuthenticatedConnectionSharing { get; set; }
  }
}

namespace System.Net
{
  // token 0x02000277
  internal interface WebConnectionStream : System.IO.Stream
  {
    // 0x04000A39
    bool closed;
    // 0x04000A3A
    bool disposed;
    // 0x04000A3B
    object locker;
    // 0x04000A3C
    int read_timeout;
    // 0x04000A3D
    int write_timeout;
    // 0x04000A3E
    bool IgnoreIOErrors;
    // 0x04000A3F
    System.Net.HttpWebRequest <Request>k__BackingField;
    // 0x04000A40
    System.Net.WebConnection <Connection>k__BackingField;
    // 0x04000A41
    System.Net.WebOperation <Operation>k__BackingField;
    // 0x04000A42
    System.IO.Stream <InnerStream>k__BackingField;
    // 0x06000F39  slot 65535  RVA 0x027E93E0
    protected void .ctor(System.Net.WebConnection cnc, System.Net.WebOperation operation, System.IO.Stream stream);
    // 0x06000F3A  slot 65535  RVA 0x027E94B4
    internal System.Net.HttpWebRequest get_Request();
    // 0x06000F3B  slot 65535  RVA 0x027E94BC
    internal System.Net.WebConnection get_Connection();
    // 0x06000F3C  slot 65535  RVA 0x027E94C4
    internal System.Net.WebOperation get_Operation();
    // 0x06000F3D  slot 65535  RVA 0x027E94CC
    internal System.Net.ServicePoint get_ServicePoint();
    // 0x06000F3E  slot 65535  RVA 0x027E94E8
    internal System.IO.Stream get_InnerStream();
    // 0x06000F3F  slot 13  RVA 0x027E94F0
    public virtual int get_ReadTimeout();
    // 0x06000F40  slot 14  RVA 0x027E94F8
    public virtual void set_ReadTimeout(int value);
    // 0x06000F41  slot 15  RVA 0x027E955C
    public virtual int get_WriteTimeout();
    // 0x06000F42  slot 65535  RVA 0x027E9564
    protected System.Exception GetException(System.Exception e);
    // 0x06000F43  slot 30  RVA 0x027E9738
    public virtual int Read(byte[] buffer, int offset, int size);
    // 0x06000F44  slot 22  RVA 0x027E9A10
    public virtual System.IAsyncResult BeginRead(byte[] buffer, int offset, int size, System.AsyncCallback cb, object state);
    // 0x06000F45  slot 23  RVA 0x027E9BE4
    public virtual int EndRead(System.IAsyncResult r);
    // 0x06000F46  slot 25  RVA 0x027E9D10
    public virtual System.IAsyncResult BeginWrite(byte[] buffer, int offset, int size, System.AsyncCallback cb, object state);
    // 0x06000F47  slot 26  RVA 0x027E9EE4
    public virtual void EndWrite(System.IAsyncResult r);
    // 0x06000F48  slot 32  RVA 0x027E9FDC
    public virtual void Write(byte[] buffer, int offset, int size);
    // 0x06000F49  slot 20  RVA 0x027EA1CC
    public virtual void Flush();
    // 0x06000F4A  slot 65535  RVA 0x027EA1D0
    internal void InternalClose();
    // 0x06000F4B  slot 34  no body
    protected virtual void Close_internal(bool disposed);
    // 0x06000F4C  slot 18  RVA 0x027EA1DC
    public virtual void Close();
    // 0x06000F4D  slot 28  RVA 0x027EA1F0
    public virtual long Seek(long a, System.IO.SeekOrigin b);
    // 0x06000F4E  slot 29  RVA 0x027EA230
    public virtual void SetLength(long a);
    // 0x06000F4F  slot 8  RVA 0x027EA270
    public virtual bool get_CanSeek();
    // 0x06000F50  slot 11  RVA 0x027EA278
    public virtual long get_Position();
    // 0x06000F51  slot 12  RVA 0x027EA2B8
    public virtual void set_Position(long value);
    // 0x17000327
    public T Request { get; set; }
    // 0x17000328
    public T Connection { get; set; }
    // 0x17000329
    public T Operation { get; set; }
    // 0x1700032A
    public T ServicePoint { get; set; }
    // 0x1700032B
    public T InnerStream { get; set; }
    // 0x1700032C
    public T ReadTimeout { get; set; }
    // 0x1700032D
    public T WriteTimeout { get; set; }
    // 0x1700032E
    public ReturnType CanSeek { get; set; }
    // 0x1700032F
    public ReturnType Position { get; set; }
  }
}

  // token 0x02000279
  private sealed enum NtlmAuthState
  {
    // 0x04000A4F
    int value__;
    // 0x04000A50
    NtlmAuthState None;
    // 0x04000A51
    NtlmAuthState Challenge;
    // 0x04000A52
    NtlmAuthState Response;
  }

  // token 0x0200027A
  private sealed struct <Initialize>d__42
  {
    // 0x04000A53
    int <>1__state;
    // 0x04000A54
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder <>t__builder;
    // 0x04000A55
    System.Net.WebConnectionTunnel <>4__this;
    // 0x04000A56
    System.IO.Stream stream;
    // 0x04000A57
    System.Threading.CancellationToken cancellationToken;
    // 0x04000A58
    bool <have_auth>5__1;
    // 0x04000A59
    ConfiguredTaskAwaiter <>u__1;
    // 0x04000A5A
    ConfiguredTaskAwaiter<System.ValueTuple<System.Net.WebHeaderCollection, byte[], int>> <>u__2;
    // 0x06000F67  slot 4  RVA 0x02829D98
    private virtual sealed void MoveNext();
    // 0x06000F68  slot 5  RVA 0x0282ABE4
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x0200027B
  private sealed struct <ReadHeaders>d__43
  {
    // 0x04000A5B
    int <>1__state;
    // 0x04000A5C
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.ValueTuple<System.Net.WebHeaderCollection, byte[], int>> <>t__builder;
    // 0x04000A5D
    System.Threading.CancellationToken cancellationToken;
    // 0x04000A5E
    System.IO.Stream stream;
    // 0x04000A5F
    byte[] <buffer>5__1;
    // 0x04000A60
    System.IO.MemoryStream <ms>5__2;
    // 0x04000A61
    System.Net.WebConnectionTunnel <>4__this;
    // 0x04000A62
    byte[] <retBuffer>5__3;
    // 0x04000A63
    int <status>5__4;
    // 0x04000A64
    ConfiguredTaskAwaiter<int> <>u__1;
    // 0x06000F69  slot 4  RVA 0x0282ABF0
    private virtual sealed void MoveNext();
    // 0x06000F6A  slot 5  RVA 0x0282B428
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

namespace System.Net
{
  // token 0x02000278
  internal class WebConnectionTunnel
  {
    // 0x04000A43
    System.Net.HttpWebRequest <Request>k__BackingField;
    // 0x04000A44
    System.Uri <ConnectUri>k__BackingField;
    // 0x04000A45
    System.Net.HttpWebRequest connectRequest;
    // 0x04000A46
    NtlmAuthState ntlmAuthState;
    // 0x04000A47
    bool <Success>k__BackingField;
    // 0x04000A48
    bool <CloseConnection>k__BackingField;
    // 0x04000A49
    int <StatusCode>k__BackingField;
    // 0x04000A4A
    string <StatusDescription>k__BackingField;
    // 0x04000A4B
    string[] <Challenge>k__BackingField;
    // 0x04000A4C
    System.Net.WebHeaderCollection <Headers>k__BackingField;
    // 0x04000A4D
    System.Version <ProxyVersion>k__BackingField;
    // 0x04000A4E
    byte[] <Data>k__BackingField;
    // 0x06000F52  slot 65535  RVA 0x027EA2F8
    public System.Net.HttpWebRequest get_Request();
    // 0x06000F53  slot 65535  RVA 0x027EA300
    public System.Uri get_ConnectUri();
    // 0x06000F54  slot 65535  RVA 0x027EA308
    public void .ctor(System.Net.HttpWebRequest request, System.Uri connectUri);
    // 0x06000F55  slot 65535  RVA 0x027EA340
    public bool get_Success();
    // 0x06000F56  slot 65535  RVA 0x027EA348
    private void set_Success(bool value);
    // 0x06000F57  slot 65535  RVA 0x027EA354
    public bool get_CloseConnection();
    // 0x06000F58  slot 65535  RVA 0x027EA35C
    private void set_CloseConnection(bool value);
    // 0x06000F59  slot 65535  RVA 0x027EA368
    public int get_StatusCode();
    // 0x06000F5A  slot 65535  RVA 0x027EA370
    private void set_StatusCode(int value);
    // 0x06000F5B  slot 65535  RVA 0x027EA378
    private void set_StatusDescription(string value);
    // 0x06000F5C  slot 65535  RVA 0x027EA380
    public string[] get_Challenge();
    // 0x06000F5D  slot 65535  RVA 0x027EA388
    private void set_Challenge(string[] value);
    // 0x06000F5E  slot 65535  RVA 0x027EA390
    public System.Net.WebHeaderCollection get_Headers();
    // 0x06000F5F  slot 65535  RVA 0x027EA398
    private void set_Headers(System.Net.WebHeaderCollection value);
    // 0x06000F60  slot 65535  RVA 0x027EA3A0
    public System.Version get_ProxyVersion();
    // 0x06000F61  slot 65535  RVA 0x027EA3A8
    private void set_ProxyVersion(System.Version value);
    // 0x06000F62  slot 65535  RVA 0x027EA3B0
    public byte[] get_Data();
    // 0x06000F63  slot 65535  RVA 0x027EA3B8
    private void set_Data(byte[] value);
    // 0x06000F64  slot 65535  RVA 0x027EA3C0
    internal System.Threading.Tasks.Task Initialize(System.IO.Stream stream, System.Threading.CancellationToken cancellationToken);
    // 0x06000F65  slot 65535  RVA 0x027EA4E4
    private System.Threading.Tasks.Task<System.ValueTuple<System.Net.WebHeaderCollection, byte[], int>> ReadHeaders(System.IO.Stream stream, System.Threading.CancellationToken cancellationToken);
    // 0x06000F66  slot 65535  RVA 0x027EA624
    private void FlushContents(System.IO.Stream stream, int contentLength);
    // 0x17000330
    public T Request { get; set; }
    // 0x17000331
    public T ConnectUri { get; set; }
    // 0x17000332
    public T Success { get; set; }
    // 0x17000333
    public T CloseConnection { get; set; }
    // 0x17000334
    public T StatusCode { get; set; }
    // 0x17000335
    public void StatusDescription { get; set; }
    // 0x17000336
    public T Challenge { get; set; }
    // 0x17000337
    public TProcessor Headers { get; set; }
    // 0x17000338
    public FieldType ProxyVersion { get; set; }
    // 0x17000339
    public ReturnType Data { get; set; }
  }
}

  // token 0x0200027D
  private sealed struct <WaitForCompletion>d__53
  {
    // 0x04000A77
    int <>1__state;
    // 0x04000A78
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.ValueTuple<bool, System.Net.WebOperation>> <>t__builder;
    // 0x04000A79
    System.Net.WebOperation <>4__this;
    // 0x04000A7A
    bool ignoreErrors;
    // 0x04000A7B
    ConfiguredTaskAwaiter<System.ValueTuple<bool, System.Net.WebOperation>> <>u__1;
    // 0x06000F8A  slot 4  RVA 0x0282C01C
    private virtual sealed void MoveNext();
    // 0x06000F8B  slot 5  RVA 0x0282C348
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x0200027E
  private sealed struct <Run>d__54
  {
    // 0x04000A7C
    int <>1__state;
    // 0x04000A7D
    System.Runtime.CompilerServices.AsyncVoidMethodBuilder <>t__builder;
    // 0x04000A7E
    System.Net.WebOperation <>4__this;
    // 0x04000A7F
    System.Net.WebRequestStream <requestStream>5__1;
    // 0x04000A80
    System.Net.WebResponseStream <stream>5__2;
    // 0x04000A81
    ConfiguredTaskAwaiter<System.Net.WebRequestStream> <>u__1;
    // 0x04000A82
    ConfiguredTaskAwaiter <>u__2;
    // 0x06000F8C  slot 4  RVA 0x0282BA0C
    private virtual sealed void MoveNext();
    // 0x06000F8D  slot 5  RVA 0x0282C010
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x0200027F
  private sealed struct <FinishReading>d__55
  {
    // 0x04000A83
    int <>1__state;
    // 0x04000A84
    System.Runtime.CompilerServices.AsyncVoidMethodBuilder <>t__builder;
    // 0x04000A85
    System.Net.WebOperation <>4__this;
    // 0x04000A86
    System.Exception <error>5__1;
    // 0x04000A87
    bool <ok>5__2;
    // 0x04000A88
    ConfiguredTaskAwaiter<bool> <>u__1;
    // 0x06000F8E  slot 4  RVA 0x0282B484
    private virtual sealed void MoveNext();
    // 0x06000F8F  slot 5  RVA 0x0282BA00
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

namespace System.Net
{
  // token 0x0200027C
  internal class WebOperation
  {
    // 0x04000A65
    System.Net.HttpWebRequest <Request>k__BackingField;
    // 0x04000A66
    System.Net.WebConnection <Connection>k__BackingField;
    // 0x04000A67
    System.Net.ServicePoint <ServicePoint>k__BackingField;
    // 0x04000A68
    System.Net.BufferOffsetSize <WriteBuffer>k__BackingField;
    // 0x04000A69
    bool <IsNtlmChallenge>k__BackingField;
    // 0x04000A6A
    System.Threading.CancellationTokenSource cts;
    // 0x04000A6B
    System.Threading.Tasks.TaskCompletionSource<System.Net.WebRequestStream> requestTask;
    // 0x04000A6C
    System.Threading.Tasks.TaskCompletionSource<System.Net.WebRequestStream> requestWrittenTask;
    // 0x04000A6D
    System.Threading.Tasks.TaskCompletionSource<System.Net.WebResponseStream> responseTask;
    // 0x04000A6E
    System.Threading.Tasks.TaskCompletionSource<bool> completeResponseReadTask;
    // 0x04000A6F
    System.Threading.Tasks.TaskCompletionSource<System.ValueTuple<bool, System.Net.WebOperation>> finishedTask;
    // 0x04000A70
    System.Net.WebRequestStream writeStream;
    // 0x04000A71
    System.Net.WebResponseStream responseStream;
    // 0x04000A72
    System.Runtime.ExceptionServices.ExceptionDispatchInfo disposedInfo;
    // 0x04000A73
    System.Runtime.ExceptionServices.ExceptionDispatchInfo closedInfo;
    // 0x04000A74
    System.Net.WebOperation priorityRequest;
    // 0x04000A75
    bool finishedReading;
    // 0x04000A76
    int requestSent;
    // 0x06000F6B  slot 65535  RVA 0x027ED640
    public System.Net.HttpWebRequest get_Request();
    // 0x06000F6C  slot 65535  RVA 0x027ED648
    public System.Net.WebConnection get_Connection();
    // 0x06000F6D  slot 65535  RVA 0x027ED650
    private void set_Connection(System.Net.WebConnection value);
    // 0x06000F6E  slot 65535  RVA 0x027ED658
    public System.Net.ServicePoint get_ServicePoint();
    // 0x06000F6F  slot 65535  RVA 0x027ED660
    private void set_ServicePoint(System.Net.ServicePoint value);
    // 0x06000F70  slot 65535  RVA 0x027ED668
    public System.Net.BufferOffsetSize get_WriteBuffer();
    // 0x06000F71  slot 65535  RVA 0x027ED670
    public bool get_IsNtlmChallenge();
    // 0x06000F72  slot 65535  RVA 0x027ED678
    public void .ctor(System.Net.HttpWebRequest request, System.Net.BufferOffsetSize writeBuffer, bool isNtlmChallenge, System.Threading.CancellationToken cancellationToken);
    // 0x06000F73  slot 65535  RVA 0x027E96DC
    public bool get_Aborted();
    // 0x06000F74  slot 65535  RVA 0x027ED87C
    public bool get_Closed();
    // 0x06000F75  slot 65535  RVA 0x027ED8B4
    public void Abort();
    // 0x06000F76  slot 65535  RVA 0x027EDAA8
    public void Close();
    // 0x06000F77  slot 65535  RVA 0x027ED9FC
    private void SetCanceled();
    // 0x06000F78  slot 65535  RVA 0x027EDB68
    private void SetError(System.Exception error);
    // 0x06000F79  slot 65535  RVA 0x027ED908
    private System.ValueTuple<System.Runtime.ExceptionServices.ExceptionDispatchInfo, bool> SetDisposed(System.Runtime.ExceptionServices.ExceptionDispatchInfo field);
    // 0x06000F7A  slot 65535  RVA 0x027EDC30
    internal void ThrowIfDisposed();
    // 0x06000F7B  slot 65535  RVA 0x027EDC9C
    internal void ThrowIfDisposed(System.Threading.CancellationToken cancellationToken);
    // 0x06000F7C  slot 65535  RVA 0x027E99A4
    internal void ThrowIfClosedOrDisposed();
    // 0x06000F7D  slot 65535  RVA 0x027EDD2C
    internal void ThrowIfClosedOrDisposed(System.Threading.CancellationToken cancellationToken);
    // 0x06000F7E  slot 65535  RVA 0x027EDCE0
    private void ThrowDisposed(System.Runtime.ExceptionServices.ExceptionDispatchInfo field);
    // 0x06000F7F  slot 65535  RVA 0x027E8EE4
    internal void RegisterRequest(System.Net.ServicePoint servicePoint, System.Net.WebConnection connection);
    // 0x06000F80  slot 65535  RVA 0x027EDD84
    public void SetPriorityRequest(System.Net.WebOperation operation);
    // 0x06000F81  slot 65535  RVA 0x027EDF10
    public System.Threading.Tasks.Task<System.Net.WebRequestStream> GetRequestStream();
    // 0x06000F82  slot 65535  RVA 0x027EDF5C
    public System.Net.WebRequestStream get_WriteStream();
    // 0x06000F83  slot 65535  RVA 0x027EDF80
    public System.Threading.Tasks.Task<System.Net.WebResponseStream> GetResponseStream();
    // 0x06000F84  slot 65535  RVA 0x027EDFCC
    internal System.Threading.Tasks.Task<System.ValueTuple<bool, System.Net.WebOperation>> WaitForCompletion(bool ignoreErrors);
    // 0x06000F85  slot 65535  RVA 0x027E9110
    internal void Run();
    // 0x06000F86  slot 65535  RVA 0x027EE100
    private void FinishReading();
    // 0x06000F87  slot 65535  RVA 0x027EE1C0
    internal void CompleteRequestWritten(System.Net.WebRequestStream stream, System.Exception error);
    // 0x06000F88  slot 65535  RVA 0x027EE244
    internal void CompleteResponseRead(bool ok, System.Exception error);
    // 0x06000F89  slot 65535  RVA 0x027EE2DC
    private void <RegisterRequest>b__46_0();
    // 0x1700033A
    public T Request { get; set; }
    // 0x1700033B
    public T Connection { get; set; }
    // 0x1700033C
    public T ServicePoint { get; set; }
    // 0x1700033D
    public T WriteBuffer { get; set; }
    // 0x1700033E
    public T IsNtlmChallenge { get; set; }
    // 0x1700033F
    public T Aborted { get; set; }
    // 0x17000340
    public T Closed { get; set; }
    // 0x17000341
    public ReturnType WriteStream { get; set; }
  }
}

  // token 0x02000281
  private sealed struct <FinishWriting>d__30
  {
    // 0x04000A95
    int <>1__state;
    // 0x04000A96
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder <>t__builder;
    // 0x04000A97
    System.Net.WebRequestStream <>4__this;
    // 0x04000A98
    System.Threading.CancellationToken cancellationToken;
    // 0x04000A99
    ConfiguredTaskAwaiter <>u__1;
    // 0x06000FA5  slot 4  RVA 0x0282C7B8
    private virtual sealed void MoveNext();
    // 0x06000FA6  slot 5  RVA 0x0282CB20
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x02000282
  private sealed struct <WriteAsync>d__31
  {
    // 0x04000A9A
    int <>1__state;
    // 0x04000A9B
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder <>t__builder;
    // 0x04000A9C
    System.Net.WebRequestStream <>4__this;
    // 0x04000A9D
    System.Threading.CancellationToken cancellationToken;
    // 0x04000A9E
    byte[] buffer;
    // 0x04000A9F
    int offset;
    // 0x04000AA0
    int size;
    // 0x04000AA1
    System.Net.WebCompletionSource <completion>5__1;
    // 0x04000AA2
    ConfiguredTaskAwaiter <>u__1;
    // 0x04000AA3
    System.Runtime.CompilerServices.TaskAwaiter <>u__2;
    // 0x06000FA7  slot 4  RVA 0x0282DB88
    private virtual sealed void MoveNext();
    // 0x06000FA8  slot 5  RVA 0x0282E254
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x02000283
  private sealed struct <ProcessWrite>d__32
  {
    // 0x04000AA4
    int <>1__state;
    // 0x04000AA5
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder <>t__builder;
    // 0x04000AA6
    System.Net.WebRequestStream <>4__this;
    // 0x04000AA7
    System.Threading.CancellationToken cancellationToken;
    // 0x04000AA8
    int size;
    // 0x04000AA9
    byte[] buffer;
    // 0x04000AAA
    int offset;
    // 0x04000AAB
    ConfiguredTaskAwaiter <>u__1;
    // 0x06000FA9  slot 4  RVA 0x0282CE54
    private virtual sealed void MoveNext();
    // 0x06000FAA  slot 5  RVA 0x0282D488
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x02000284
  private sealed struct <Initialize>d__34
  {
    // 0x04000AAC
    int <>1__state;
    // 0x04000AAD
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder <>t__builder;
    // 0x04000AAE
    System.Net.WebRequestStream <>4__this;
    // 0x04000AAF
    System.Threading.CancellationToken cancellationToken;
    // 0x04000AB0
    ConfiguredTaskAwaiter <>u__1;
    // 0x04000AB1
    System.Runtime.CompilerServices.TaskAwaiter <>u__2;
    // 0x06000FAB  slot 4  RVA 0x0282CB2C
    private virtual sealed void MoveNext();
    // 0x06000FAC  slot 5  RVA 0x0282CE48
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x02000285
  private sealed struct <SetHeadersAsync>d__35
  {
    // 0x04000AB2
    int <>1__state;
    // 0x04000AB3
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder <>t__builder;
    // 0x04000AB4
    System.Net.WebRequestStream <>4__this;
    // 0x04000AB5
    System.Threading.CancellationToken cancellationToken;
    // 0x04000AB6
    bool setInternalLength;
    // 0x04000AB7
    ConfiguredTaskAwaiter <>u__1;
    // 0x06000FAD  slot 4  RVA 0x0282D494
    private virtual sealed void MoveNext();
    // 0x06000FAE  slot 5  RVA 0x0282DB7C
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x02000286
  private sealed struct <WriteRequestAsync>d__36
  {
    // 0x04000AB8
    int <>1__state;
    // 0x04000AB9
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder <>t__builder;
    // 0x04000ABA
    System.Net.WebRequestStream <>4__this;
    // 0x04000ABB
    System.Threading.CancellationToken cancellationToken;
    // 0x04000ABC
    System.Net.BufferOffsetSize <buffer>5__1;
    // 0x04000ABD
    ConfiguredTaskAwaiter <>u__1;
    // 0x04000ABE
    System.Runtime.CompilerServices.TaskAwaiter <>u__2;
    // 0x06000FAF  slot 4  RVA 0x0282ECB8
    private virtual sealed void MoveNext();
    // 0x06000FB0  slot 5  RVA 0x0282F174
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x02000287
  private sealed struct <WriteChunkTrailer_inner>d__37
  {
    // 0x04000ABF
    int <>1__state;
    // 0x04000AC0
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder <>t__builder;
    // 0x04000AC1
    System.Net.WebRequestStream <>4__this;
    // 0x04000AC2
    System.Threading.CancellationToken cancellationToken;
    // 0x04000AC3
    ConfiguredTaskAwaiter <>u__1;
    // 0x06000FB1  slot 4  RVA 0x0282EA74
    private virtual sealed void MoveNext();
    // 0x06000FB2  slot 5  RVA 0x0282ECAC
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x02000288
  private sealed struct <WriteChunkTrailer>d__38
  {
    // 0x04000AC4
    int <>1__state;
    // 0x04000AC5
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder <>t__builder;
    // 0x04000AC6
    System.Net.WebRequestStream <>4__this;
    // 0x04000AC7
    System.Threading.Tasks.Task <timeoutTask>5__1;
    // 0x04000AC8
    System.Threading.CancellationTokenSource <cts>5__2;
    // 0x04000AC9
    ConfiguredTaskAwaiter<System.Threading.Tasks.Task> <>u__1;
    // 0x04000ACA
    ConfiguredTaskAwaiter <>u__2;
    // 0x06000FB3  slot 4  RVA 0x0282E260
    private virtual sealed void MoveNext();
    // 0x06000FB4  slot 5  RVA 0x0282EA68
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

namespace System.Net
{
  // token 0x02000280
  internal class WebRequestStream : System.Net.WebConnectionStream
  {
    // 0x04000A89
    byte[] crlf;
    // 0x04000A8A
    System.IO.MemoryStream writeBuffer;
    // 0x04000A8B
    bool requestWritten;
    // 0x04000A8C
    bool allowBuffering;
    // 0x04000A8D
    bool sendChunked;
    // 0x04000A8E
    System.Net.WebCompletionSource pendingWrite;
    // 0x04000A8F
    long totalWritten;
    // 0x04000A90
    byte[] headers;
    // 0x04000A91
    bool headersSent;
    // 0x04000A92
    int completeRequestWritten;
    // 0x04000A93
    int chunkTrailerWritten;
    // 0x04000A94
    bool <KeepAlive>k__BackingField;
    // 0x06000F90  slot 65535  RVA 0x027F120C
    public void .ctor(System.Net.WebConnection connection, System.Net.WebOperation operation, System.IO.Stream stream, System.Net.WebConnectionTunnel tunnel);
    // 0x06000F91  slot 65535  RVA 0x027F13D0
    public bool get_KeepAlive();
    // 0x06000F92  slot 10  RVA 0x027F13D8
    public virtual long get_Length();
    // 0x06000F93  slot 7  RVA 0x027F1418
    public virtual bool get_CanRead();
    // 0x06000F94  slot 9  RVA 0x027F1420
    public virtual bool get_CanWrite();
    // 0x06000F95  slot 65535  RVA 0x027F1428
    internal bool get_HasWriteBuffer();
    // 0x06000F96  slot 65535  RVA 0x027F145C
    internal int get_WriteBufferLength();
    // 0x06000F97  slot 65535  RVA 0x027F14A4
    internal System.Net.BufferOffsetSize GetWriteBuffer();
    // 0x06000F98  slot 65535  RVA 0x027F1588
    private System.Threading.Tasks.Task FinishWriting(System.Threading.CancellationToken cancellationToken);
    // 0x06000F99  slot 27  RVA 0x027F1698
    public virtual System.Threading.Tasks.Task WriteAsync(byte[] buffer, int offset, int size, System.Threading.CancellationToken cancellationToken);
    // 0x06000F9A  slot 65535  RVA 0x027F17D4
    private System.Threading.Tasks.Task ProcessWrite(byte[] buffer, int offset, int size, System.Threading.CancellationToken cancellationToken);
    // 0x06000F9B  slot 65535  RVA 0x027F1914
    private void CheckWriteOverflow(long contentLength, long totalWritten, long size);
    // 0x06000F9C  slot 65535  RVA 0x027F19BC
    internal System.Threading.Tasks.Task Initialize(System.Threading.CancellationToken cancellationToken);
    // 0x06000F9D  slot 65535  RVA 0x027F1AD0
    private System.Threading.Tasks.Task SetHeadersAsync(bool setInternalLength, System.Threading.CancellationToken cancellationToken);
    // 0x06000F9E  slot 65535  RVA 0x027F1BFC
    internal System.Threading.Tasks.Task WriteRequestAsync(System.Threading.CancellationToken cancellationToken);
    // 0x06000F9F  slot 65535  RVA 0x027F1D10
    private System.Threading.Tasks.Task WriteChunkTrailer_inner(System.Threading.CancellationToken cancellationToken);
    // 0x06000FA0  slot 65535  RVA 0x027F1E20
    private System.Threading.Tasks.Task WriteChunkTrailer();
    // 0x06000FA1  slot 65535  RVA 0x027F19B4
    internal void KillBuffer();
    // 0x06000FA2  slot 24  RVA 0x027F1F30
    public virtual System.Threading.Tasks.Task<int> ReadAsync(byte[] buffer, int offset, int size, System.Threading.CancellationToken cancellationToken);
    // 0x06000FA3  slot 34  RVA 0x027F1FE4
    protected virtual void Close_internal(bool disposed);
    // 0x06000FA4  slot 65535  RVA 0x027F216C
    private static void .cctor();
    // 0x17000342
    public T KeepAlive { get; set; }
    // 0x17000343
    public T Length { get; set; }
    // 0x17000344
    public T CanRead { get; set; }
    // 0x17000345
    public T CanWrite { get; set; }
    // 0x17000346
    public T HasWriteBuffer { get; set; }
    // 0x17000347
    public T WriteBufferLength { get; set; }
  }
}

  // token 0x0200028A
  private sealed class <>c__DisplayClass48_0
  {
    // 0x04000ADC
    System.Net.WebResponseStream <>4__this;
    // 0x04000ADD
    byte[] buffer;
    // 0x04000ADE
    int offset;
    // 0x04000ADF
    int size;
    // 0x06000FD6  slot 65535  RVA 0x0282F180
    public void .ctor();
    // 0x06000FD7  slot 65535  RVA 0x0282F188
    internal System.Threading.Tasks.Task<System.ValueTuple<int, int>> <ReadAsync>b__0(System.Threading.CancellationToken ct);
    // 0x06000FD8  slot 65535  RVA 0x0282F1B4
    internal void <ReadAsync>b__1();
  }

  // token 0x0200028B
  private sealed struct <ReadAsync>d__48
  {
    // 0x04000AE0
    int <>1__state;
    // 0x04000AE1
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder<int> <>t__builder;
    // 0x04000AE2
    System.Net.WebResponseStream <>4__this;
    // 0x04000AE3
    byte[] buffer;
    // 0x04000AE4
    int offset;
    // 0x04000AE5
    int size;
    // 0x04000AE6
    System.Threading.CancellationToken cancellationToken;
    // 0x04000AE7
    System.Net.WebCompletionSource <completion>5__1;
    // 0x04000AE8
    <>c__DisplayClass48_0 <>8__2;
    // 0x04000AE9
    System.Exception <throwMe>5__3;
    // 0x04000AEA
    int <oldBytes>5__4;
    // 0x04000AEB
    int <nbytes>5__5;
    // 0x04000AEC
    ConfiguredTaskAwaiter<bool> <>u__1;
    // 0x04000AED
    ConfiguredTaskAwaiter<System.ValueTuple<int, int>> <>u__2;
    // 0x06000FD9  slot 4  RVA 0x02831DC0
    private virtual sealed void MoveNext();
    // 0x06000FDA  slot 5  RVA 0x028327FC
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x0200028C
  private sealed struct <ProcessRead>d__49
  {
    // 0x04000AEE
    int <>1__state;
    // 0x04000AEF
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.ValueTuple<int, int>> <>t__builder;
    // 0x04000AF0
    System.Threading.CancellationToken cancellationToken;
    // 0x04000AF1
    System.Net.WebResponseStream <>4__this;
    // 0x04000AF2
    int size;
    // 0x04000AF3
    byte[] buffer;
    // 0x04000AF4
    int offset;
    // 0x04000AF5
    int <oldBytes>5__1;
    // 0x04000AF6
    ConfiguredTaskAwaiter<int> <>u__1;
    // 0x06000FDB  slot 4  RVA 0x02830CF0
    private virtual sealed void MoveNext();
    // 0x06000FDC  slot 5  RVA 0x02831140
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x0200028D
  private sealed struct <InnerReadAsync>d__50
  {
    // 0x04000AF7
    int <>1__state;
    // 0x04000AF8
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder<int> <>t__builder;
    // 0x04000AF9
    System.Net.WebResponseStream <>4__this;
    // 0x04000AFA
    System.Threading.CancellationToken cancellationToken;
    // 0x04000AFB
    byte[] buffer;
    // 0x04000AFC
    int offset;
    // 0x04000AFD
    int size;
    // 0x04000AFE
    bool <done>5__1;
    // 0x04000AFF
    int <nbytes>5__2;
    // 0x04000B00
    ConfiguredTaskAwaiter<int> <>u__1;
    // 0x06000FDD  slot 4  RVA 0x02830674
    private virtual sealed void MoveNext();
    // 0x06000FDE  slot 5  RVA 0x02830C94
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x0200028E
  private sealed struct <EnsureReadAsync>d__51
  {
    // 0x04000B01
    int <>1__state;
    // 0x04000B02
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder<int> <>t__builder;
    // 0x04000B03
    System.Net.WebResponseStream <>4__this;
    // 0x04000B04
    byte[] <morebytes>5__1;
    // 0x04000B05
    System.Threading.CancellationToken cancellationToken;
    // 0x04000B06
    int <nbytes>5__2;
    // 0x04000B07
    byte[] buffer;
    // 0x04000B08
    int offset;
    // 0x04000B09
    int size;
    // 0x04000B0A
    ConfiguredTaskAwaiter<int> <>u__1;
    // 0x06000FDF  slot 4  RVA 0x0282F200
    private virtual sealed void MoveNext();
    // 0x06000FE0  slot 5  RVA 0x0282F560
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x0200028F
  private sealed struct <Initialize>d__56
  {
    // 0x04000B0B
    int <>1__state;
    // 0x04000B0C
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder <>t__builder;
    // 0x04000B0D
    System.Net.WebResponseStream <>4__this;
    // 0x04000B0E
    System.Net.BufferOffsetSize buffer;
    // 0x04000B0F
    System.Threading.CancellationToken cancellationToken;
    // 0x04000B10
    string <me>5__1;
    // 0x04000B11
    ConfiguredTaskAwaiter <>u__1;
    // 0x06000FE1  slot 4  RVA 0x0282FDC4
    private virtual sealed void MoveNext();
    // 0x06000FE2  slot 5  RVA 0x02830668
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x02000290
  private sealed struct <ReadAllAsync>d__57
  {
    // 0x04000B12
    int <>1__state;
    // 0x04000B13
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder <>t__builder;
    // 0x04000B14
    System.Net.WebResponseStream <>4__this;
    // 0x04000B15
    System.Threading.CancellationToken cancellationToken;
    // 0x04000B16
    System.Net.WebCompletionSource <completion>5__1;
    // 0x04000B17
    System.Threading.Tasks.Task <timeoutTask>5__2;
    // 0x04000B18
    bool resending;
    // 0x04000B19
    System.IO.MemoryStream <ms>5__3;
    // 0x04000B1A
    System.Net.BufferOffsetSize <buffer>5__4;
    // 0x04000B1B
    int <read>5__5;
    // 0x04000B1C
    byte[] <b>5__6;
    // 0x04000B1D
    int <remaining>5__7;
    // 0x04000B1E
    int <readSize>5__8;
    // 0x04000B1F
    int <new_size>5__9;
    // 0x04000B20
    ConfiguredTaskAwaiter<System.Threading.Tasks.Task> <>u__1;
    // 0x04000B21
    System.Runtime.CompilerServices.TaskAwaiter<int> <>u__2;
    // 0x06000FE3  slot 4  RVA 0x0283119C
    private virtual sealed void MoveNext();
    // 0x06000FE4  slot 5  RVA 0x02831DB4
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x02000291
  private sealed struct <InitReadAsync>d__61
  {
    // 0x04000B22
    int <>1__state;
    // 0x04000B23
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder <>t__builder;
    // 0x04000B24
    System.Net.WebResponseStream <>4__this;
    // 0x04000B25
    System.Threading.CancellationToken cancellationToken;
    // 0x04000B26
    System.Net.BufferOffsetSize <buffer>5__1;
    // 0x04000B27
    System.Net.ReadState <state>5__2;
    // 0x04000B28
    int <position>5__3;
    // 0x04000B29
    ConfiguredTaskAwaiter<int> <>u__1;
    // 0x04000B2A
    ConfiguredTaskAwaiter <>u__2;
    // 0x06000FE5  slot 4  RVA 0x0282F5BC
    private virtual sealed void MoveNext();
    // 0x06000FE6  slot 5  RVA 0x0282FDB8
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

namespace System.Net
{
  // token 0x02000289
  internal class WebResponseStream : System.Net.WebConnectionStream
  {
    // 0x04000ACB
    System.Net.BufferOffsetSize readBuffer;
    // 0x04000ACC
    long contentLength;
    // 0x04000ACD
    long totalRead;
    // 0x04000ACE
    bool nextReadCalled;
    // 0x04000ACF
    int stream_length;
    // 0x04000AD0
    System.Net.WebCompletionSource pendingRead;
    // 0x04000AD1
    object locker;
    // 0x04000AD2
    int nestedRead;
    // 0x04000AD3
    bool read_eof;
    // 0x04000AD4
    System.Net.WebRequestStream <RequestStream>k__BackingField;
    // 0x04000AD5
    System.Net.WebHeaderCollection <Headers>k__BackingField;
    // 0x04000AD6
    System.Net.HttpStatusCode <StatusCode>k__BackingField;
    // 0x04000AD7
    string <StatusDescription>k__BackingField;
    // 0x04000AD8
    System.Version <Version>k__BackingField;
    // 0x04000AD9
    bool <KeepAlive>k__BackingField;
    // 0x04000ADA
    bool <ChunkedRead>k__BackingField;
    // 0x04000ADB
    System.Net.MonoChunkStream <ChunkStream>k__BackingField;
    // 0x06000FB5  slot 65535  RVA 0x027F23D4
    public System.Net.WebRequestStream get_RequestStream();
    // 0x06000FB6  slot 65535  RVA 0x027F23DC
    public System.Net.WebHeaderCollection get_Headers();
    // 0x06000FB7  slot 65535  RVA 0x027F23E4
    private void set_Headers(System.Net.WebHeaderCollection value);
    // 0x06000FB8  slot 65535  RVA 0x027F23EC
    public System.Net.HttpStatusCode get_StatusCode();
    // 0x06000FB9  slot 65535  RVA 0x027F23F4
    private void set_StatusCode(System.Net.HttpStatusCode value);
    // 0x06000FBA  slot 65535  RVA 0x027F23FC
    public string get_StatusDescription();
    // 0x06000FBB  slot 65535  RVA 0x027F2404
    private void set_StatusDescription(string value);
    // 0x06000FBC  slot 65535  RVA 0x027F240C
    public System.Version get_Version();
    // 0x06000FBD  slot 65535  RVA 0x027F2414
    private void set_Version(System.Version value);
    // 0x06000FBE  slot 65535  RVA 0x027F241C
    public bool get_KeepAlive();
    // 0x06000FBF  slot 65535  RVA 0x027F2424
    private void set_KeepAlive(bool value);
    // 0x06000FC0  slot 65535  RVA 0x027F2430
    public void .ctor(System.Net.WebRequestStream request);
    // 0x06000FC1  slot 10  RVA 0x027F24E4
    public virtual long get_Length();
    // 0x06000FC2  slot 7  RVA 0x027F24EC
    public virtual bool get_CanRead();
    // 0x06000FC3  slot 9  RVA 0x027F24F4
    public virtual bool get_CanWrite();
    // 0x06000FC4  slot 65535  RVA 0x027F24FC
    protected bool get_ChunkedRead();
    // 0x06000FC5  slot 65535  RVA 0x027F2504
    private void set_ChunkedRead(bool value);
    // 0x06000FC6  slot 65535  RVA 0x027F2510
    protected System.Net.MonoChunkStream get_ChunkStream();
    // 0x06000FC7  slot 65535  RVA 0x027F2518
    private void set_ChunkStream(System.Net.MonoChunkStream value);
    // 0x06000FC8  slot 24  RVA 0x027F2520
    public virtual System.Threading.Tasks.Task<int> ReadAsync(byte[] buffer, int offset, int size, System.Threading.CancellationToken cancellationToken);
    // 0x06000FC9  slot 65535  RVA 0x027F2680
    private System.Threading.Tasks.Task<System.ValueTuple<int, int>> ProcessRead(byte[] buffer, int offset, int size, System.Threading.CancellationToken cancellationToken);
    // 0x06000FCA  slot 65535  RVA 0x027F27E8
    internal System.Threading.Tasks.Task<int> InnerReadAsync(byte[] buffer, int offset, int size, System.Threading.CancellationToken cancellationToken);
    // 0x06000FCB  slot 65535  RVA 0x027F294C
    private System.Threading.Tasks.Task<int> EnsureReadAsync(byte[] buffer, int offset, int size, System.Threading.CancellationToken cancellationToken);
    // 0x06000FCC  slot 65535  RVA 0x027F2AB0
    private bool CheckAuthHeader(string headerName);
    // 0x06000FCD  slot 65535  RVA 0x027F2B34
    private bool IsNtlmAuth();
    // 0x06000FCE  slot 65535  RVA 0x027F2C8C
    private bool get_ExpectContent();
    // 0x06000FCF  slot 65535  RVA 0x027F2D20
    private System.Threading.Tasks.Task Initialize(System.Net.BufferOffsetSize buffer, System.Threading.CancellationToken cancellationToken);
    // 0x06000FD0  slot 65535  RVA 0x027F2E44
    internal System.Threading.Tasks.Task ReadAllAsync(bool resending, System.Threading.CancellationToken cancellationToken);
    // 0x06000FD1  slot 27  RVA 0x027F2F70
    public virtual System.Threading.Tasks.Task WriteAsync(byte[] buffer, int offset, int size, System.Threading.CancellationToken cancellationToken);
    // 0x06000FD2  slot 34  RVA 0x027F3010
    protected virtual void Close_internal(bool disposed);
    // 0x06000FD3  slot 65535  RVA 0x027F307C
    private System.Net.WebException GetReadException(System.Net.WebExceptionStatus status, System.Exception error, string where);
    // 0x06000FD4  slot 65535  RVA 0x027F332C
    internal System.Threading.Tasks.Task InitReadAsync(System.Threading.CancellationToken cancellationToken);
    // 0x06000FD5  slot 65535  RVA 0x027F3440
    private bool GetResponse(System.Net.BufferOffsetSize buffer, int pos, System.Net.ReadState state);
    // 0x17000348
    public T RequestStream { get; set; }
    // 0x17000349
    public T Headers { get; set; }
    // 0x1700034A
    public T StatusCode { get; set; }
    // 0x1700034B
    public T StatusDescription { get; set; }
    // 0x1700034C
    public T Version { get; set; }
    // 0x1700034D
    public T KeepAlive { get; set; }
    // 0x1700034E
    public TProcessor Length { get; set; }
    // 0x1700034F
    public ArrayType CanRead { get; set; }
    // 0x17000350
    public FieldType CanWrite { get; set; }
    // 0x17000351
    public ReturnType ChunkedRead { get; set; }
    // 0x17000352
    public FieldType ChunkStream { get; set; }
    // 0x17000353
    public ReturnType ExpectContent { get; set; }
  }
}

namespace System.Net.Sockets
{
  // token 0x02000292
  public class SocketException : System.ComponentModel.Win32Exception
  {
    // 0x04000B2B
    System.Net.EndPoint m_EndPoint;
    // 0x06000FE7  slot 65535  RVA 0x02FD2FF8
    private static int WSAGetLastError_internal();
    // 0x06000FE8  slot 65535  RVA 0x02FCA890
    public void .ctor();
    // 0x06000FE9  slot 65535  RVA 0x02FD2FFC
    internal void .ctor(int error, string message);
    // 0x06000FEA  slot 65535  RVA 0x02FC64B0
    public void .ctor(int errorCode);
    // 0x06000FEB  slot 65535  RVA 0x02FCB858
    internal void .ctor(System.Net.Sockets.SocketError socketError);
    // 0x06000FEC  slot 65535  RVA 0x02FD3078
    protected void .ctor(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext);
    // 0x06000FED  slot 5  RVA 0x02FD3104
    public virtual string get_Message();
    // 0x06000FEE  slot 65535  RVA 0x02FD2D74
    public System.Net.Sockets.SocketError get_SocketErrorCode();
    // 0x17000354
    public T Message { get; set; }
    // 0x17000355
    public T SocketErrorCode { get; set; }
  }
}

namespace System.Net.Sockets
{
  // token 0x02000293
  public sealed enum AddressFamily
  {
    // 0x04000B2C
    int value__;
    // 0x04000B2D
    System.Net.Sockets.AddressFamily Unknown;
    // 0x04000B2E
    System.Net.Sockets.AddressFamily Unspecified;
    // 0x04000B2F
    System.Net.Sockets.AddressFamily Unix;
    // 0x04000B30
    System.Net.Sockets.AddressFamily InterNetwork;
    // 0x04000B31
    System.Net.Sockets.AddressFamily ImpLink;
    // 0x04000B32
    System.Net.Sockets.AddressFamily Pup;
    // 0x04000B33
    System.Net.Sockets.AddressFamily Chaos;
    // 0x04000B34
    System.Net.Sockets.AddressFamily NS;
    // 0x04000B35
    System.Net.Sockets.AddressFamily Ipx;
    // 0x04000B36
    System.Net.Sockets.AddressFamily Iso;
    // 0x04000B37
    System.Net.Sockets.AddressFamily Osi;
    // 0x04000B38
    System.Net.Sockets.AddressFamily Ecma;
    // 0x04000B39
    System.Net.Sockets.AddressFamily DataKit;
    // 0x04000B3A
    System.Net.Sockets.AddressFamily Ccitt;
    // 0x04000B3B
    System.Net.Sockets.AddressFamily Sna;
    // 0x04000B3C
    System.Net.Sockets.AddressFamily DecNet;
    // 0x04000B3D
    System.Net.Sockets.AddressFamily DataLink;
    // 0x04000B3E
    System.Net.Sockets.AddressFamily Lat;
    // 0x04000B3F
    System.Net.Sockets.AddressFamily HyperChannel;
    // 0x04000B40
    System.Net.Sockets.AddressFamily AppleTalk;
    // 0x04000B41
    System.Net.Sockets.AddressFamily NetBios;
    // 0x04000B42
    System.Net.Sockets.AddressFamily VoiceView;
    // 0x04000B43
    System.Net.Sockets.AddressFamily FireFox;
    // 0x04000B44
    System.Net.Sockets.AddressFamily Banyan;
    // 0x04000B45
    System.Net.Sockets.AddressFamily Atm;
    // 0x04000B46
    System.Net.Sockets.AddressFamily InterNetworkV6;
    // 0x04000B47
    System.Net.Sockets.AddressFamily Cluster;
    // 0x04000B48
    System.Net.Sockets.AddressFamily Ieee12844;
    // 0x04000B49
    System.Net.Sockets.AddressFamily Irda;
    // 0x04000B4A
    System.Net.Sockets.AddressFamily NetworkDesigners;
    // 0x04000B4B
    System.Net.Sockets.AddressFamily Max;
  }
}

namespace System.Net.Sockets
{
  // token 0x02000294
  public sealed enum IOControlCode
  {
    // 0x04000B4C
    long value__;
    // 0x04000B4D
    System.Net.Sockets.IOControlCode AsyncIO;
    // 0x04000B4E
    System.Net.Sockets.IOControlCode NonBlockingIO;
    // 0x04000B4F
    System.Net.Sockets.IOControlCode DataToRead;
    // 0x04000B50
    System.Net.Sockets.IOControlCode OobDataRead;
    // 0x04000B51
    System.Net.Sockets.IOControlCode AssociateHandle;
    // 0x04000B52
    System.Net.Sockets.IOControlCode EnableCircularQueuing;
    // 0x04000B53
    System.Net.Sockets.IOControlCode Flush;
    // 0x04000B54
    System.Net.Sockets.IOControlCode GetBroadcastAddress;
    // 0x04000B55
    System.Net.Sockets.IOControlCode GetExtensionFunctionPointer;
    // 0x04000B56
    System.Net.Sockets.IOControlCode GetQos;
    // 0x04000B57
    System.Net.Sockets.IOControlCode GetGroupQos;
    // 0x04000B58
    System.Net.Sockets.IOControlCode MultipointLoopback;
    // 0x04000B59
    System.Net.Sockets.IOControlCode MulticastScope;
    // 0x04000B5A
    System.Net.Sockets.IOControlCode SetQos;
    // 0x04000B5B
    System.Net.Sockets.IOControlCode SetGroupQos;
    // 0x04000B5C
    System.Net.Sockets.IOControlCode TranslateHandle;
    // 0x04000B5D
    System.Net.Sockets.IOControlCode RoutingInterfaceQuery;
    // 0x04000B5E
    System.Net.Sockets.IOControlCode RoutingInterfaceChange;
    // 0x04000B5F
    System.Net.Sockets.IOControlCode AddressListQuery;
    // 0x04000B60
    System.Net.Sockets.IOControlCode AddressListChange;
    // 0x04000B61
    System.Net.Sockets.IOControlCode QueryTargetPnpHandle;
    // 0x04000B62
    System.Net.Sockets.IOControlCode NamespaceChange;
    // 0x04000B63
    System.Net.Sockets.IOControlCode AddressListSort;
    // 0x04000B64
    System.Net.Sockets.IOControlCode ReceiveAll;
    // 0x04000B65
    System.Net.Sockets.IOControlCode ReceiveAllMulticast;
    // 0x04000B66
    System.Net.Sockets.IOControlCode ReceiveAllIgmpMulticast;
    // 0x04000B67
    System.Net.Sockets.IOControlCode KeepAliveValues;
    // 0x04000B68
    System.Net.Sockets.IOControlCode AbsorbRouterAlert;
    // 0x04000B69
    System.Net.Sockets.IOControlCode UnicastInterface;
    // 0x04000B6A
    System.Net.Sockets.IOControlCode LimitBroadcasts;
    // 0x04000B6B
    System.Net.Sockets.IOControlCode BindToInterface;
    // 0x04000B6C
    System.Net.Sockets.IOControlCode MulticastInterface;
    // 0x04000B6D
    System.Net.Sockets.IOControlCode AddMulticastGroupOnInterface;
    // 0x04000B6E
    System.Net.Sockets.IOControlCode DeleteMulticastGroupFromInterface;
  }
}

namespace System.Net.Sockets
{
  // token 0x02000295
  public sealed enum IPProtectionLevel
  {
    // 0x04000B6F
    int value__;
    // 0x04000B70
    System.Net.Sockets.IPProtectionLevel Unspecified;
    // 0x04000B71
    System.Net.Sockets.IPProtectionLevel Unrestricted;
    // 0x04000B72
    System.Net.Sockets.IPProtectionLevel EdgeRestricted;
    // 0x04000B73
    System.Net.Sockets.IPProtectionLevel Restricted;
  }
}

namespace System.Net.Sockets
{
  // token 0x02000296
  public class LingerOption
  {
    // 0x04000B74
    bool enabled;
    // 0x04000B75
    int lingerTime;
    // 0x06000FEF  slot 65535  RVA 0x030266E0
    public void .ctor(bool enable, int seconds);
    // 0x06000FF0  slot 65535  RVA 0x03026720
    public void set_Enabled(bool value);
    // 0x06000FF1  slot 65535  RVA 0x0302672C
    public void set_LingerTime(int value);
    // 0x17000356
    public void Enabled { get; set; }
    // 0x17000357
    public void LingerTime { get; set; }
  }
}

namespace System.Net.Sockets
{
  // token 0x02000297
  public class MulticastOption
  {
  }
}

namespace System.Net.Sockets
{
  // token 0x02000298
  public class NetworkStream : System.IO.Stream
  {
    // 0x04000B76
    System.Net.Sockets.Socket m_StreamSocket;
    // 0x04000B77
    bool m_Readable;
    // 0x04000B78
    bool m_Writeable;
    // 0x04000B79
    bool m_OwnsSocket;
    // 0x04000B7A
    int m_CloseTimeout;
    // 0x04000B7B
    bool m_CleanedUp;
    // 0x04000B7C
    int m_CurrentReadTimeout;
    // 0x04000B7D
    int m_CurrentWriteTimeout;
    // 0x06000FF2  slot 65535  RVA 0x03039E14
    public void .ctor(System.Net.Sockets.Socket socket);
    // 0x06000FF3  slot 65535  RVA 0x03039FC8
    public void .ctor(System.Net.Sockets.Socket socket, bool ownsSocket);
    // 0x06000FF4  slot 65535  RVA 0x0303A0B4
    internal System.Net.Sockets.Socket get_InternalSocket();
    // 0x06000FF5  slot 7  RVA 0x0303A154
    public virtual bool get_CanRead();
    // 0x06000FF6  slot 8  RVA 0x0303A15C
    public virtual bool get_CanSeek();
    // 0x06000FF7  slot 9  RVA 0x0303A164
    public virtual bool get_CanWrite();
    // 0x06000FF8  slot 13  RVA 0x0303A16C
    public virtual int get_ReadTimeout();
    // 0x06000FF9  slot 14  RVA 0x0303A1FC
    public virtual void set_ReadTimeout(int value);
    // 0x06000FFA  slot 15  RVA 0x0303A340
    public virtual int get_WriteTimeout();
    // 0x06000FFB  slot 10  RVA 0x0303A3D0
    public virtual long get_Length();
    // 0x06000FFC  slot 11  RVA 0x0303A42C
    public virtual long get_Position();
    // 0x06000FFD  slot 12  RVA 0x0303A488
    public virtual void set_Position(long value);
    // 0x06000FFE  slot 28  RVA 0x0303A4E4
    public virtual long Seek(long offset, System.IO.SeekOrigin origin);
    // 0x06000FFF  slot 65535  RVA 0x03039EF0
    internal void InitNetworkStream(System.Net.Sockets.Socket socket, System.IO.FileAccess Access);
    // 0x06001000  slot 30  RVA 0x0303A540
    public virtual int Read(byte[] buffer, int offset, int size);
    // 0x06001001  slot 32  RVA 0x0303A960
    public virtual void Write(byte[] buffer, int offset, int size);
    // 0x06001002  slot 19  RVA 0x0303AD80
    protected virtual void Dispose(bool disposing);
    // 0x06001003  slot 1  RVA 0x0303AE04
    protected virtual void Finalize();
    // 0x06001004  slot 22  RVA 0x0303AE7C
    public virtual System.IAsyncResult BeginRead(byte[] buffer, int offset, int size, System.AsyncCallback callback, object state);
    // 0x06001005  slot 23  RVA 0x0303B2B4
    public virtual int EndRead(System.IAsyncResult asyncResult);
    // 0x06001006  slot 25  RVA 0x0303B5F4
    public virtual System.IAsyncResult BeginWrite(byte[] buffer, int offset, int size, System.AsyncCallback callback, object state);
    // 0x06001007  slot 26  RVA 0x0303BA2C
    public virtual void EndWrite(System.IAsyncResult asyncResult);
    // 0x06001008  slot 20  RVA 0x0303BD6C
    public virtual void Flush();
    // 0x06001009  slot 21  RVA 0x0303BD70
    public virtual System.Threading.Tasks.Task FlushAsync(System.Threading.CancellationToken cancellationToken);
    // 0x0600100A  slot 29  RVA 0x0303BDCC
    public virtual void SetLength(long value);
    // 0x0600100B  slot 65535  RVA 0x0303A28C
    internal void SetSocketTimeoutOption(System.Net.Sockets.SocketShutdown mode, int timeout, bool silent);
    // 0x17000358
    public T InternalSocket { get; set; }
    // 0x17000359
    public T CanRead { get; set; }
    // 0x1700035A
    public T CanSeek { get; set; }
    // 0x1700035B
    public T CanWrite { get; set; }
    // 0x1700035C
    public T ReadTimeout { get; set; }
    // 0x1700035D
    public T WriteTimeout { get; set; }
    // 0x1700035E
    public T Length { get; set; }
    // 0x1700035F
    public T Position { get; set; }
  }
}

namespace System.Net.Sockets
{
  // token 0x02000299
  public sealed enum ProtocolType
  {
    // 0x04000B7E
    int value__;
    // 0x04000B7F
    System.Net.Sockets.ProtocolType IP;
    // 0x04000B80
    System.Net.Sockets.ProtocolType IPv6HopByHopOptions;
    // 0x04000B81
    System.Net.Sockets.ProtocolType Icmp;
    // 0x04000B82
    System.Net.Sockets.ProtocolType Igmp;
    // 0x04000B83
    System.Net.Sockets.ProtocolType Ggp;
    // 0x04000B84
    System.Net.Sockets.ProtocolType IPv4;
    // 0x04000B85
    System.Net.Sockets.ProtocolType Tcp;
    // 0x04000B86
    System.Net.Sockets.ProtocolType Pup;
    // 0x04000B87
    System.Net.Sockets.ProtocolType Udp;
    // 0x04000B88
    System.Net.Sockets.ProtocolType Idp;
    // 0x04000B89
    System.Net.Sockets.ProtocolType IPv6;
    // 0x04000B8A
    System.Net.Sockets.ProtocolType IPv6RoutingHeader;
    // 0x04000B8B
    System.Net.Sockets.ProtocolType IPv6FragmentHeader;
    // 0x04000B8C
    System.Net.Sockets.ProtocolType IPSecEncapsulatingSecurityPayload;
    // 0x04000B8D
    System.Net.Sockets.ProtocolType IPSecAuthenticationHeader;
    // 0x04000B8E
    System.Net.Sockets.ProtocolType IcmpV6;
    // 0x04000B8F
    System.Net.Sockets.ProtocolType IPv6NoNextHeader;
    // 0x04000B90
    System.Net.Sockets.ProtocolType IPv6DestinationOptions;
    // 0x04000B91
    System.Net.Sockets.ProtocolType ND;
    // 0x04000B92
    System.Net.Sockets.ProtocolType Raw;
    // 0x04000B93
    System.Net.Sockets.ProtocolType Unspecified;
    // 0x04000B94
    System.Net.Sockets.ProtocolType Ipx;
    // 0x04000B95
    System.Net.Sockets.ProtocolType Spx;
    // 0x04000B96
    System.Net.Sockets.ProtocolType SpxII;
    // 0x04000B97
    System.Net.Sockets.ProtocolType Unknown;
  }
}

namespace System.Net.Sockets
{
  // token 0x0200029A
  public sealed enum SelectMode
  {
    // 0x04000B98
    int value__;
    // 0x04000B99
    System.Net.Sockets.SelectMode SelectRead;
    // 0x04000B9A
    System.Net.Sockets.SelectMode SelectWrite;
    // 0x04000B9B
    System.Net.Sockets.SelectMode SelectError;
  }
}

  // token 0x0200029C
  private sealed struct WSABUF
  {
    // 0x04000BC6
    int len;
    // 0x04000BC7
    System.IntPtr buf;
  }

  // token 0x0200029D
  private sealed class <>c
  {
    // 0x04000BC8
    <>c <>9;
    // 0x04000BC9
    System.IOAsyncCallback <>9__242_0;
    // 0x06001093  slot 65535  RVA 0x021A9EC4
    private static void .cctor();
    // 0x06001094  slot 65535  RVA 0x021A9F24
    public void .ctor();
    // 0x06001095  slot 65535  RVA 0x021A9F2C
    internal void <BeginSend>b__242_0(System.IOAsyncResult s);
    // 0x06001096  slot 65535  RVA 0x021A9FCC
    internal void <.cctor>b__310_0(System.IAsyncResult ares);
    // 0x06001097  slot 65535  RVA 0x021AA2EC
    internal void <.cctor>b__310_1(System.IOAsyncResult ares);
    // 0x06001098  slot 65535  RVA 0x021AA430
    internal void <.cctor>b__310_2(System.IOAsyncResult ares);
    // 0x06001099  slot 65535  RVA 0x021AA678
    internal void <.cctor>b__310_3(System.IAsyncResult ares);
    // 0x0600109A  slot 65535  RVA 0x021AA8EC
    internal void <.cctor>b__310_4(System.IOAsyncResult ares);
    // 0x0600109B  slot 65535  RVA 0x021AABD4
    internal void <.cctor>b__310_5(System.IAsyncResult ares);
    // 0x0600109C  slot 65535  RVA 0x021AAE48
    internal void <.cctor>b__310_6(System.IOAsyncResult ares);
    // 0x0600109D  slot 65535  RVA 0x021AAF60
    internal void <.cctor>b__310_7(System.IAsyncResult ares);
    // 0x0600109E  slot 65535  RVA 0x021AB1E0
    internal void <.cctor>b__310_8(System.IOAsyncResult ares);
    // 0x0600109F  slot 65535  RVA 0x021AB3DC
    internal void <.cctor>b__310_9(System.IOAsyncResult ares);
    // 0x060010A0  slot 65535  RVA 0x021AB500
    internal void <.cctor>b__310_10(System.IAsyncResult ares);
    // 0x060010A1  slot 65535  RVA 0x021AB784
    internal void <.cctor>b__310_11(System.IOAsyncResult ares);
    // 0x060010A2  slot 65535  RVA 0x021AB90C
    internal void <.cctor>b__310_12(System.IAsyncResult ares);
    // 0x060010A3  slot 65535  RVA 0x021ABB8C
    internal void <.cctor>b__310_13(System.IOAsyncResult ares);
    // 0x060010A4  slot 65535  RVA 0x021ABCB0
    internal void <.cctor>b__310_14(System.IAsyncResult ares);
  }

  // token 0x0200029E
  private sealed class <>c__DisplayClass243_0
  {
    // 0x04000BCA
    int sent_so_far;
    // 0x060010A5  slot 65535  RVA 0x02824754
    public void .ctor();
    // 0x060010A6  slot 65535  RVA 0x0282475C
    internal void <BeginSendCallback>b__0(System.IOAsyncResult s);
  }

  // token 0x0200029F
  private sealed class <>c__DisplayClass299_0
  {
    // 0x04000BCB
    System.Net.Sockets.Socket <>4__this;
    // 0x04000BCC
    System.IOSelectorJob job;
    // 0x04000BCD
    System.IntPtr handle;
    // 0x060010A7  slot 65535  RVA 0x0282480C
    public void .ctor();
    // 0x060010A8  slot 65535  RVA 0x02824814
    internal void <QueueIOSelectorJob>b__0(System.Threading.Tasks.Task t);
  }

namespace System.Net.Sockets
{
  // token 0x0200029B
  public class Socket
  {
    // 0x04000B9C
    object s_InternalSyncObject;
    // 0x04000B9D
    bool s_SupportsIPv4;
    // 0x04000B9E
    bool s_SupportsIPv6;
    // 0x04000B9F
    bool s_OSSupportsIPv6;
    // 0x04000BA0
    bool s_Initialized;
    // 0x04000BA1
    bool s_LoggingEnabled;
    // 0x04000BA2
    bool s_PerfCountersEnabled;
    // 0x04000BA3
    int DefaultCloseTimeout;
    // 0x04000BA4
    int SOCKET_CLOSED_CODE;
    // 0x04000BA5
    string TIMEOUT_EXCEPTION_MSG;
    // 0x04000BA6
    bool is_closed;
    // 0x04000BA7
    bool is_listening;
    // 0x04000BA8
    bool useOverlappedIO;
    // 0x04000BA9
    int linger_timeout;
    // 0x04000BAA
    System.Net.Sockets.AddressFamily addressFamily;
    // 0x04000BAB
    System.Net.Sockets.SocketType socketType;
    // 0x04000BAC
    System.Net.Sockets.ProtocolType protocolType;
    // 0x04000BAD
    System.Net.Sockets.SafeSocketHandle m_Handle;
    // 0x04000BAE
    System.Net.EndPoint seed_endpoint;
    // 0x04000BAF
    System.Threading.SemaphoreSlim ReadSem;
    // 0x04000BB0
    System.Threading.SemaphoreSlim WriteSem;
    // 0x04000BB1
    bool is_blocking;
    // 0x04000BB2
    bool is_bound;
    // 0x04000BB3
    bool is_connected;
    // 0x04000BB4
    int m_IntCleanedUp;
    // 0x04000BB5
    bool connect_in_progress;
    // 0x04000BB6
    int ID;
    // 0x04000BB7
    System.AsyncCallback AcceptAsyncCallback;
    // 0x04000BB8
    System.IOAsyncCallback BeginAcceptCallback;
    // 0x04000BB9
    System.IOAsyncCallback BeginAcceptReceiveCallback;
    // 0x04000BBA
    System.AsyncCallback ConnectAsyncCallback;
    // 0x04000BBB
    System.IOAsyncCallback BeginConnectCallback;
    // 0x04000BBC
    System.AsyncCallback DisconnectAsyncCallback;
    // 0x04000BBD
    System.IOAsyncCallback BeginDisconnectCallback;
    // 0x04000BBE
    System.AsyncCallback ReceiveAsyncCallback;
    // 0x04000BBF
    System.IOAsyncCallback BeginReceiveCallback;
    // 0x04000BC0
    System.IOAsyncCallback BeginReceiveGenericCallback;
    // 0x04000BC1
    System.AsyncCallback ReceiveFromAsyncCallback;
    // 0x04000BC2
    System.IOAsyncCallback BeginReceiveFromCallback;
    // 0x04000BC3
    System.AsyncCallback SendAsyncCallback;
    // 0x04000BC4
    System.IOAsyncCallback BeginSendGenericCallback;
    // 0x04000BC5
    System.AsyncCallback SendToAsyncCallback;
    // 0x0600100C  slot 65535  RVA 0x02FCA370
    public void .ctor(System.Net.Sockets.AddressFamily addressFamily, System.Net.Sockets.SocketType socketType, System.Net.Sockets.ProtocolType protocolType);
    // 0x0600100D  slot 65535  RVA 0x02FCAAB8
    public static bool get_SupportsIPv4();
    // 0x0600100E  slot 65535  RVA 0x02FCAB28
    public static bool get_OSSupportsIPv4();
    // 0x0600100F  slot 65535  RVA 0x02FCAB98
    public static bool get_SupportsIPv6();
    // 0x06001010  slot 65535  RVA 0x02FCAC08
    public static bool get_OSSupportsIPv6();
    // 0x06001011  slot 65535  RVA 0x02FCAC78
    public System.IntPtr get_Handle();
    // 0x06001012  slot 65535  RVA 0x02FCAC94
    public System.Net.Sockets.AddressFamily get_AddressFamily();
    // 0x06001013  slot 65535  RVA 0x02FCAC9C
    public System.Net.Sockets.SocketType get_SocketType();
    // 0x06001014  slot 65535  RVA 0x02FCACA4
    public System.Net.Sockets.ProtocolType get_ProtocolType();
    // 0x06001015  slot 65535  RVA 0x02FCACAC
    public void set_ExclusiveAddressUse(bool value);
    // 0x06001016  slot 65535  RVA 0x02FCAE3C
    public void set_DontFragment(bool value);
    // 0x06001017  slot 65535  RVA 0x02FCAEAC
    public bool get_DualMode();
    // 0x06001018  slot 65535  RVA 0x02FCB12C
    public void set_DualMode(bool value);
    // 0x06001019  slot 65535  RVA 0x02FCB1A0
    private bool get_IsDualMode();
    // 0x0600101A  slot 65535  RVA 0x02FCB1B8
    internal bool CanTryAddressFamily(System.Net.Sockets.AddressFamily family);
    // 0x0600101B  slot 65535  RVA 0x02FCB1F0
    public int Send(System.Collections.Generic.IList<System.ArraySegment<byte>> buffers, System.Net.Sockets.SocketFlags socketFlags);
    // 0x0600101C  slot 65535  RVA 0x02FCB8CC
    public int Send(byte[] buffer, int offset, int size, System.Net.Sockets.SocketFlags socketFlags);
    // 0x0600101D  slot 65535  RVA 0x02FCBA8C
    public int Receive(byte[] buffer, int offset, int size, System.Net.Sockets.SocketFlags socketFlags);
    // 0x0600101E  slot 65535  RVA 0x02FCBC14
    public int Receive(System.Collections.Generic.IList<System.ArraySegment<byte>> buffers, System.Net.Sockets.SocketFlags socketFlags);
    // 0x0600101F  slot 65535  RVA 0x02FC7B30
    public int IOControl(System.Net.Sockets.IOControlCode ioControlCode, byte[] optionInValue, byte[] optionOutValue);
    // 0x06001020  slot 65535  RVA 0x02FCA904
    public void SetIPProtectionLevel(System.Net.Sockets.IPProtectionLevel level);
    // 0x06001021  slot 65535  RVA 0x02FCC3B8
    public System.IAsyncResult BeginConnect(System.Net.IPAddress address, int port, System.AsyncCallback requestCallback, object state);
    // 0x06001022  slot 65535  RVA 0x02FCC790
    public System.IAsyncResult BeginSend(byte[] buffer, int offset, int size, System.Net.Sockets.SocketFlags socketFlags, System.AsyncCallback callback, object state);
    // 0x06001023  slot 65535  RVA 0x02FCCA10
    public int EndSend(System.IAsyncResult asyncResult);
    // 0x06001024  slot 65535  RVA 0x02FCCB60
    public System.IAsyncResult BeginReceive(byte[] buffer, int offset, int size, System.Net.Sockets.SocketFlags socketFlags, System.AsyncCallback callback, object state);
    // 0x06001025  slot 65535  RVA 0x02FCCD50
    public int EndReceive(System.IAsyncResult asyncResult);
    // 0x06001026  slot 65535  RVA 0x02FCCEA0
    private static object get_InternalSyncObject();
    // 0x06001027  slot 65535  RVA 0x02FCC638
    internal bool get_CleanedUp();
    // 0x06001028  slot 65535  RVA 0x02FCA5E4
    internal static void InitializeSockets();
    // 0x06001029  slot 4  RVA 0x02FCCFE4
    public virtual sealed void Dispose();
    // 0x0600102A  slot 1  RVA 0x02FCD05C
    protected virtual void Finalize();
    // 0x0600102B  slot 65535  RVA 0x02FCD0D0
    internal void InternalShutdown(System.Net.Sockets.SocketShutdown how);
    // 0x0600102C  slot 65535  RVA 0x02FCD28C
    internal void SetSocketOption(System.Net.Sockets.SocketOptionLevel optionLevel, System.Net.Sockets.SocketOptionName optionName, int optionValue, bool silent);
    // 0x0600102D  slot 65535  RVA 0x02FCD534
    internal void .ctor(System.Net.Sockets.AddressFamily family, System.Net.Sockets.SocketType type, System.Net.Sockets.ProtocolType proto, System.Net.Sockets.SafeSocketHandle safe_handle);
    // 0x0600102E  slot 65535  RVA 0x02FCA9E0
    private void SocketDefaults();
    // 0x0600102F  slot 65535  RVA 0x02FCA88C
    private System.IntPtr Socket_internal(System.Net.Sockets.AddressFamily family, System.Net.Sockets.SocketType type, System.Net.Sockets.ProtocolType proto, int error);
    // 0x06001030  slot 65535  RVA 0x02FCD674
    public bool get_IsBound();
    // 0x06001031  slot 65535  RVA 0x02FCD67C
    public System.Net.EndPoint get_LocalEndPoint();
    // 0x06001032  slot 65535  RVA 0x02FCD7EC
    private static System.Net.SocketAddress LocalEndPoint_internal(System.Net.Sockets.SafeSocketHandle safeHandle, int family, int error);
    // 0x06001033  slot 65535  RVA 0x02FCD924
    private static System.Net.SocketAddress LocalEndPoint_internal(System.IntPtr socket, int family, int error);
    // 0x06001034  slot 65535  RVA 0x02FCD928
    public bool get_Blocking();
    // 0x06001035  slot 65535  RVA 0x02FCD930
    public void set_Blocking(bool value);
    // 0x06001036  slot 65535  RVA 0x02FCDA04
    private static void Blocking_internal(System.Net.Sockets.SafeSocketHandle safeHandle, bool block, int error);
    // 0x06001037  slot 65535  RVA 0x02FC61B0
    internal static void Blocking_internal(System.IntPtr socket, bool block, int error);
    // 0x06001038  slot 65535  RVA 0x02FCDB2C
    public bool get_Connected();
    // 0x06001039  slot 65535  RVA 0x02FCD630
    public void set_NoDelay(bool value);
    // 0x0600103A  slot 65535  RVA 0x02FCDB84
    public System.Net.EndPoint get_RemoteEndPoint();
    // 0x0600103B  slot 65535  RVA 0x02FCDC7C
    private static System.Net.SocketAddress RemoteEndPoint_internal(System.Net.Sockets.SafeSocketHandle safeHandle, int family, int error);
    // 0x0600103C  slot 65535  RVA 0x02FCDDB4
    private static System.Net.SocketAddress RemoteEndPoint_internal(System.IntPtr socket, int family, int error);
    // 0x0600103D  slot 65535  RVA 0x02FCDDB8
    public bool Poll(int microSeconds, System.Net.Sockets.SelectMode mode);
    // 0x0600103E  slot 65535  RVA 0x02FCDF44
    private static bool Poll_internal(System.Net.Sockets.SafeSocketHandle safeHandle, System.Net.Sockets.SelectMode mode, int timeout, int error);
    // 0x0600103F  slot 65535  RVA 0x02FCE08C
    private static bool Poll_internal(System.IntPtr socket, System.Net.Sockets.SelectMode mode, int timeout, int error);
    // 0x06001040  slot 65535  RVA 0x02FCE090
    public System.Net.Sockets.Socket Accept();
    // 0x06001041  slot 65535  RVA 0x02FCE2DC
    internal void Accept(System.Net.Sockets.Socket acceptSocket);
    // 0x06001042  slot 65535  RVA 0x02FCE408
    public bool AcceptAsync(System.Net.Sockets.SocketAsyncEventArgs e);
    // 0x06001043  slot 65535  RVA 0x02FCE8A8
    public System.Net.Sockets.Socket EndAccept(System.IAsyncResult asyncResult);
    // 0x06001044  slot 65535  RVA 0x02FCE8D8
    public System.Net.Sockets.Socket EndAccept(byte[] buffer, int bytesTransferred, System.IAsyncResult asyncResult);
    // 0x06001045  slot 65535  RVA 0x02FCE1CC
    private static System.Net.Sockets.SafeSocketHandle Accept_internal(System.Net.Sockets.SafeSocketHandle safeHandle, int error, bool blocking);
    // 0x06001046  slot 65535  RVA 0x02FCEB94
    private static System.IntPtr Accept_internal(System.IntPtr sock, int error, bool blocking);
    // 0x06001047  slot 65535  RVA 0x02FC84BC
    public void Bind(System.Net.EndPoint localEP);
    // 0x06001048  slot 65535  RVA 0x02FCEC60
    private static void Bind_internal(System.Net.Sockets.SafeSocketHandle safeHandle, System.Net.SocketAddress sa, int error);
    // 0x06001049  slot 65535  RVA 0x02FCED88
    private static void Bind_internal(System.IntPtr sock, System.Net.SocketAddress sa, int error);
    // 0x0600104A  slot 65535  RVA 0x02FCED8C
    public void Listen(int backlog);
    // 0x0600104B  slot 65535  RVA 0x02FCEE7C
    private static void Listen_internal(System.Net.Sockets.SafeSocketHandle safeHandle, int backlog, int error);
    // 0x0600104C  slot 65535  RVA 0x02FCEFA4
    private static void Listen_internal(System.IntPtr sock, int backlog, int error);
    // 0x0600104D  slot 65535  RVA 0x02FCEFA8
    public void Connect(System.Net.IPAddress address, int port);
    // 0x0600104E  slot 65535  RVA 0x02FCF020
    public void Connect(System.Net.EndPoint remoteEP);
    // 0x0600104F  slot 65535  RVA 0x02FCC648
    public System.IAsyncResult BeginConnect(System.Net.EndPoint remoteEP, System.AsyncCallback callback, object state);
    // 0x06001050  slot 65535  RVA 0x02FCF8B4
    private static void BeginMConnect(System.Net.Sockets.SocketAsyncResult sockares);
    // 0x06001051  slot 65535  RVA 0x02FCF4D0
    private static void BeginSConnect(System.Net.Sockets.SocketAsyncResult sockares);
    // 0x06001052  slot 65535  RVA 0x02FCFAC4
    public void EndConnect(System.IAsyncResult asyncResult);
    // 0x06001053  slot 65535  RVA 0x02FCF398
    private static void Connect_internal(System.Net.Sockets.SafeSocketHandle safeHandle, System.Net.SocketAddress sa, int error, bool blocking);
    // 0x06001054  slot 65535  RVA 0x02FCFB74
    private static void Connect_internal(System.IntPtr sock, System.Net.SocketAddress sa, int error, bool blocking);
    // 0x06001055  slot 65535  RVA 0x02FCFB7C
    public void Disconnect(bool reuseSocket);
    // 0x06001056  slot 65535  RVA 0x02FCFD94
    public void EndDisconnect(System.IAsyncResult asyncResult);
    // 0x06001057  slot 65535  RVA 0x02FCFC6C
    private static void Disconnect_internal(System.Net.Sockets.SafeSocketHandle safeHandle, bool reuse, int error);
    // 0x06001058  slot 65535  RVA 0x02FCFE44
    private static void Disconnect_internal(System.IntPtr sock, bool reuse, int error);
    // 0x06001059  slot 65535  RVA 0x02FCBAF4
    public int Receive(byte[] buffer, int offset, int size, System.Net.Sockets.SocketFlags socketFlags, System.Net.Sockets.SocketError errorCode);
    // 0x0600105A  slot 65535  RVA 0x02FCBC7C
    public int Receive(System.Collections.Generic.IList<System.ArraySegment<byte>> buffers, System.Net.Sockets.SocketFlags socketFlags, System.Net.Sockets.SocketError errorCode);
    // 0x0600105B  slot 65535  RVA 0x02FCCBD8
    public System.IAsyncResult BeginReceive(byte[] buffer, int offset, int size, System.Net.Sockets.SocketFlags socketFlags, System.Net.Sockets.SocketError errorCode, System.AsyncCallback callback, object state);
    // 0x0600105C  slot 65535  RVA 0x02FCCDB8
    public int EndReceive(System.IAsyncResult asyncResult, System.Net.Sockets.SocketError errorCode);
    // 0x0600105D  slot 65535  RVA 0x02FD00D8
    private static int Receive_internal(System.Net.Sockets.SafeSocketHandle safeHandle, WSABUF* bufarray, int count, System.Net.Sockets.SocketFlags flags, int error, bool blocking);
    // 0x0600105E  slot 65535  RVA 0x02FD0264
    private static int Receive_internal(System.IntPtr sock, WSABUF* bufarray, int count, System.Net.Sockets.SocketFlags flags, int error, bool blocking);
    // 0x0600105F  slot 65535  RVA 0x02FCFFD0
    private static int Receive_internal(System.Net.Sockets.SafeSocketHandle safeHandle, byte* buffer, int count, System.Net.Sockets.SocketFlags flags, int error, bool blocking);
    // 0x06001060  slot 65535  RVA 0x02FD026C
    private static int Receive_internal(System.IntPtr sock, byte* buffer, int count, System.Net.Sockets.SocketFlags flags, int error, bool blocking);
    // 0x06001061  slot 65535  RVA 0x02FD0274
    internal int ReceiveFrom(byte[] buffer, int offset, int size, System.Net.Sockets.SocketFlags socketFlags, System.Net.EndPoint remoteEP, System.Net.Sockets.SocketError errorCode);
    // 0x06001062  slot 65535  RVA 0x02FD0514
    public System.IAsyncResult BeginReceiveFrom(byte[] buffer, int offset, int size, System.Net.Sockets.SocketFlags socketFlags, System.Net.EndPoint remoteEP, System.AsyncCallback callback, object state);
    // 0x06001063  slot 65535  RVA 0x02FD06E0
    public int EndReceiveFrom(System.IAsyncResult asyncResult, System.Net.EndPoint endPoint);
    // 0x06001064  slot 65535  RVA 0x02FD0404
    private static int ReceiveFrom_internal(System.Net.Sockets.SafeSocketHandle safeHandle, byte* buffer, int count, System.Net.Sockets.SocketFlags flags, System.Net.SocketAddress sockaddr, int error, bool blocking);
    // 0x06001065  slot 65535  RVA 0x02FD07F4
    private static int ReceiveFrom_internal(System.IntPtr sock, byte* buffer, int count, System.Net.Sockets.SocketFlags flags, System.Net.SocketAddress sockaddr, int error, bool blocking);
    // 0x06001066  slot 65535  RVA 0x02FCB934
    public int Send(byte[] buffer, int offset, int size, System.Net.Sockets.SocketFlags socketFlags, System.Net.Sockets.SocketError errorCode);
    // 0x06001067  slot 65535  RVA 0x02FCB258
    public int Send(System.Collections.Generic.IList<System.ArraySegment<byte>> buffers, System.Net.Sockets.SocketFlags socketFlags, System.Net.Sockets.SocketError errorCode);
    // 0x06001068  slot 65535  RVA 0x02FCC808
    public System.IAsyncResult BeginSend(byte[] buffer, int offset, int size, System.Net.Sockets.SocketFlags socketFlags, System.Net.Sockets.SocketError errorCode, System.AsyncCallback callback, object state);
    // 0x06001069  slot 65535  RVA 0x02FD0A0C
    private static void BeginSendCallback(System.Net.Sockets.SocketAsyncResult sockares, int sent_so_far);
    // 0x0600106A  slot 65535  RVA 0x02FCCA78
    public int EndSend(System.IAsyncResult asyncResult, System.Net.Sockets.SocketError errorCode);
    // 0x0600106B  slot 65535  RVA 0x02FD0904
    private static int Send_internal(System.Net.Sockets.SafeSocketHandle safeHandle, WSABUF* bufarray, int count, System.Net.Sockets.SocketFlags flags, int error, bool blocking);
    // 0x0600106C  slot 65535  RVA 0x02FD0CF0
    private static int Send_internal(System.IntPtr sock, WSABUF* bufarray, int count, System.Net.Sockets.SocketFlags flags, int error, bool blocking);
    // 0x0600106D  slot 65535  RVA 0x02FD07FC
    private static int Send_internal(System.Net.Sockets.SafeSocketHandle safeHandle, byte* buffer, int count, System.Net.Sockets.SocketFlags flags, int error, bool blocking);
    // 0x0600106E  slot 65535  RVA 0x02FD0CF8
    private static int Send_internal(System.IntPtr sock, byte* buffer, int count, System.Net.Sockets.SocketFlags flags, int error, bool blocking);
    // 0x0600106F  slot 65535  RVA 0x02FD0D00
    public int SendTo(byte[] buffer, int offset, int size, System.Net.Sockets.SocketFlags socketFlags, System.Net.EndPoint remoteEP);
    // 0x06001070  slot 65535  RVA 0x02FD0FB4
    public int EndSendTo(System.IAsyncResult asyncResult);
    // 0x06001071  slot 65535  RVA 0x02FD0EA4
    private static int SendTo_internal(System.Net.Sockets.SafeSocketHandle safeHandle, byte* buffer, int count, System.Net.Sockets.SocketFlags flags, System.Net.SocketAddress sa, int error, bool blocking);
    // 0x06001072  slot 65535  RVA 0x02FD106C
    private static int SendTo_internal(System.IntPtr sock, byte* buffer, int count, System.Net.Sockets.SocketFlags flags, System.Net.SocketAddress sa, int error, bool blocking);
    // 0x06001073  slot 65535  RVA 0x02FCAF88
    public object GetSocketOption(System.Net.Sockets.SocketOptionLevel optionLevel, System.Net.Sockets.SocketOptionName optionName);
    // 0x06001074  slot 65535  RVA 0x02FD1074
    private static void GetSocketOption_obj_internal(System.Net.Sockets.SafeSocketHandle safeHandle, System.Net.Sockets.SocketOptionLevel level, System.Net.Sockets.SocketOptionName name, object obj_val, int error);
    // 0x06001075  slot 65535  RVA 0x02FD11B4
    private static void GetSocketOption_obj_internal(System.IntPtr socket, System.Net.Sockets.SocketOptionLevel level, System.Net.Sockets.SocketOptionName name, object obj_val, int error);
    // 0x06001076  slot 65535  RVA 0x02FD11B8
    public void SetSocketOption(System.Net.Sockets.SocketOptionLevel optionLevel, System.Net.Sockets.SocketOptionName optionName, bool optionValue);
    // 0x06001077  slot 65535  RVA 0x02FCAD18
    public void SetSocketOption(System.Net.Sockets.SocketOptionLevel optionLevel, System.Net.Sockets.SocketOptionName optionName, int optionValue);
    // 0x06001078  slot 65535  RVA 0x02FCD3DC
    private static void SetSocketOption_internal(System.Net.Sockets.SafeSocketHandle safeHandle, System.Net.Sockets.SocketOptionLevel level, System.Net.Sockets.SocketOptionName name, object obj_val, byte[] byte_val, int int_val, int error);
    // 0x06001079  slot 65535  RVA 0x02FD11C0
    private static void SetSocketOption_internal(System.IntPtr socket, System.Net.Sockets.SocketOptionLevel level, System.Net.Sockets.SocketOptionName name, object obj_val, byte[] byte_val, int int_val, int error);
    // 0x0600107A  slot 65535  RVA 0x02FCC234
    public int IOControl(int ioControlCode, byte[] optionInValue, byte[] optionOutValue);
    // 0x0600107B  slot 65535  RVA 0x02FD11C4
    private static int IOControl_internal(System.Net.Sockets.SafeSocketHandle safeHandle, int ioctl_code, byte[] input, byte[] output, int error);
    // 0x0600107C  slot 65535  RVA 0x02FD1314
    private static int IOControl_internal(System.IntPtr sock, int ioctl_code, byte[] input, byte[] output, int error);
    // 0x0600107D  slot 65535  RVA 0x02FD1318
    public void Close();
    // 0x0600107E  slot 65535  RVA 0x02FD1320
    public void Close(int timeout);
    // 0x0600107F  slot 65535  RVA 0x02FC61C0
    internal static void Close_internal(System.IntPtr socket, int error);
    // 0x06001080  slot 65535  RVA 0x02FD1328
    public void Shutdown(System.Net.Sockets.SocketShutdown how);
    // 0x06001081  slot 65535  RVA 0x02FCD164
    private static void Shutdown_internal(System.Net.Sockets.SafeSocketHandle safeHandle, System.Net.Sockets.SocketShutdown how, int error);
    // 0x06001082  slot 65535  RVA 0x02FC61B8
    internal static void Shutdown_internal(System.IntPtr socket, System.Net.Sockets.SocketShutdown how, int error);
    // 0x06001083  slot 5  RVA 0x02FD1428
    protected virtual void Dispose(bool disposing);
    // 0x06001084  slot 65535  RVA 0x02FD1498
    private void Linger(System.IntPtr handle);
    // 0x06001085  slot 65535  RVA 0x02FCD76C
    private void ThrowIfDisposedAndClosed();
    // 0x06001086  slot 65535  RVA 0x02FCFE4C
    private void ThrowIfBufferNull(byte[] buffer);
    // 0x06001087  slot 65535  RVA 0x02FCFEA8
    private void ThrowIfBufferOutOfRange(byte[] buffer, int offset, int size);
    // 0x06001088  slot 65535  RVA 0x02FCDB34
    private void ThrowIfUdp();
    // 0x06001089  slot 65535  RVA 0x02FCE9B0
    private System.Net.Sockets.SocketAsyncResult ValidateEndIAsyncResult(System.IAsyncResult ares, string methodName, string argName);
    // 0x0600108A  slot 65535  RVA 0x02FCE754
    private void QueueIOSelectorJob(System.Threading.SemaphoreSlim sem, System.IntPtr handle, System.IOSelectorJob job);
    // 0x0600108B  slot 65535  RVA 0x02FCE644
    private void InitSocketAsyncEventArgs(System.Net.Sockets.SocketAsyncEventArgs e, System.AsyncCallback callback, object state, System.Net.Sockets.SocketOperation operation);
    // 0x0600108C  slot 65535  RVA 0x02FD1684
    private System.Net.Sockets.SocketAsyncOperation SocketOperationToSocketAsyncOperation(System.Net.Sockets.SocketOperation op);
    // 0x0600108D  slot 65535  RVA 0x02FCEB9C
    private System.Net.IPEndPoint RemapIPEndPoint(System.Net.IPEndPoint input);
    // 0x0600108E  slot 65535  RVA 0x02FC61BC
    internal static void cancel_blocking_socket_operation(System.Threading.Thread thread);
    // 0x0600108F  slot 65535  RVA 0x02FD17F4
    internal static int get_FamilyHint();
    // 0x06001090  slot 65535  RVA 0x02FD1890
    private static bool IsProtocolSupported_internal(System.Net.NetworkInformation.NetworkInterfaceComponent networkInterface);
    // 0x06001091  slot 65535  RVA 0x02FCCF84
    private static bool IsProtocolSupported(System.Net.NetworkInformation.NetworkInterfaceComponent networkInterface);
    // 0x06001092  slot 65535  RVA 0x02FD1894
    private static void .cctor();
    // 0x17000360
    public T SupportsIPv4 { get; set; }
    // 0x17000361
    public T OSSupportsIPv4 { get; set; }
    // 0x17000362
    public T SupportsIPv6 { get; set; }
    // 0x17000363
    public T OSSupportsIPv6 { get; set; }
    // 0x17000364
    public T Handle { get; set; }
    // 0x17000365
    public T AddressFamily { get; set; }
    // 0x17000366
    public T SocketType { get; set; }
    // 0x17000367
    public T ProtocolType { get; set; }
    // 0x17000368
    public void ExclusiveAddressUse { get; set; }
    // 0x17000369
    public void DontFragment { get; set; }
    // 0x1700036A
    public T DualMode { get; set; }
    // 0x1700036B
    public ArrayType IsDualMode { get; set; }
    // 0x1700036C
    public T InternalSyncObject { get; set; }
    // 0x1700036D
    public T CleanedUp { get; set; }
    // 0x1700036E
    public T IsBound { get; set; }
    // 0x1700036F
    public T LocalEndPoint { get; set; }
    // 0x17000370
    public T Blocking { get; set; }
    // 0x17000371
    public T Connected { get; set; }
    // 0x17000372
    public void NoDelay { get; set; }
    // 0x17000373
    public T RemoteEndPoint { get; set; }
    // 0x17000374
    public T FamilyHint { get; set; }
  }
}

namespace System.Net.Sockets
{
  // token 0x020002A0
  public sealed enum SocketAsyncOperation
  {
    // 0x04000BCE
    int value__;
    // 0x04000BCF
    System.Net.Sockets.SocketAsyncOperation None;
    // 0x04000BD0
    System.Net.Sockets.SocketAsyncOperation Accept;
    // 0x04000BD1
    System.Net.Sockets.SocketAsyncOperation Connect;
    // 0x04000BD2
    System.Net.Sockets.SocketAsyncOperation Disconnect;
    // 0x04000BD3
    System.Net.Sockets.SocketAsyncOperation Receive;
    // 0x04000BD4
    System.Net.Sockets.SocketAsyncOperation ReceiveFrom;
    // 0x04000BD5
    System.Net.Sockets.SocketAsyncOperation ReceiveMessageFrom;
    // 0x04000BD6
    System.Net.Sockets.SocketAsyncOperation Send;
    // 0x04000BD7
    System.Net.Sockets.SocketAsyncOperation SendPackets;
    // 0x04000BD8
    System.Net.Sockets.SocketAsyncOperation SendTo;
  }
}

namespace System.Net.Sockets
{
  // token 0x020002A1
  public sealed enum SocketError
  {
    // 0x04000BD9
    int value__;
    // 0x04000BDA
    System.Net.Sockets.SocketError Success;
    // 0x04000BDB
    System.Net.Sockets.SocketError SocketError;
    // 0x04000BDC
    System.Net.Sockets.SocketError Interrupted;
    // 0x04000BDD
    System.Net.Sockets.SocketError AccessDenied;
    // 0x04000BDE
    System.Net.Sockets.SocketError Fault;
    // 0x04000BDF
    System.Net.Sockets.SocketError InvalidArgument;
    // 0x04000BE0
    System.Net.Sockets.SocketError TooManyOpenSockets;
    // 0x04000BE1
    System.Net.Sockets.SocketError WouldBlock;
    // 0x04000BE2
    System.Net.Sockets.SocketError InProgress;
    // 0x04000BE3
    System.Net.Sockets.SocketError AlreadyInProgress;
    // 0x04000BE4
    System.Net.Sockets.SocketError NotSocket;
    // 0x04000BE5
    System.Net.Sockets.SocketError DestinationAddressRequired;
    // 0x04000BE6
    System.Net.Sockets.SocketError MessageSize;
    // 0x04000BE7
    System.Net.Sockets.SocketError ProtocolType;
    // 0x04000BE8
    System.Net.Sockets.SocketError ProtocolOption;
    // 0x04000BE9
    System.Net.Sockets.SocketError ProtocolNotSupported;
    // 0x04000BEA
    System.Net.Sockets.SocketError SocketNotSupported;
    // 0x04000BEB
    System.Net.Sockets.SocketError OperationNotSupported;
    // 0x04000BEC
    System.Net.Sockets.SocketError ProtocolFamilyNotSupported;
    // 0x04000BED
    System.Net.Sockets.SocketError AddressFamilyNotSupported;
    // 0x04000BEE
    System.Net.Sockets.SocketError AddressAlreadyInUse;
    // 0x04000BEF
    System.Net.Sockets.SocketError AddressNotAvailable;
    // 0x04000BF0
    System.Net.Sockets.SocketError NetworkDown;
    // 0x04000BF1
    System.Net.Sockets.SocketError NetworkUnreachable;
    // 0x04000BF2
    System.Net.Sockets.SocketError NetworkReset;
    // 0x04000BF3
    System.Net.Sockets.SocketError ConnectionAborted;
    // 0x04000BF4
    System.Net.Sockets.SocketError ConnectionReset;
    // 0x04000BF5
    System.Net.Sockets.SocketError NoBufferSpaceAvailable;
    // 0x04000BF6
    System.Net.Sockets.SocketError IsConnected;
    // 0x04000BF7
    System.Net.Sockets.SocketError NotConnected;
    // 0x04000BF8
    System.Net.Sockets.SocketError Shutdown;
    // 0x04000BF9
    System.Net.Sockets.SocketError TimedOut;
    // 0x04000BFA
    System.Net.Sockets.SocketError ConnectionRefused;
    // 0x04000BFB
    System.Net.Sockets.SocketError HostDown;
    // 0x04000BFC
    System.Net.Sockets.SocketError HostUnreachable;
    // 0x04000BFD
    System.Net.Sockets.SocketError ProcessLimit;
    // 0x04000BFE
    System.Net.Sockets.SocketError SystemNotReady;
    // 0x04000BFF
    System.Net.Sockets.SocketError VersionNotSupported;
    // 0x04000C00
    System.Net.Sockets.SocketError NotInitialized;
    // 0x04000C01
    System.Net.Sockets.SocketError Disconnecting;
    // 0x04000C02
    System.Net.Sockets.SocketError TypeNotFound;
    // 0x04000C03
    System.Net.Sockets.SocketError HostNotFound;
    // 0x04000C04
    System.Net.Sockets.SocketError TryAgain;
    // 0x04000C05
    System.Net.Sockets.SocketError NoRecovery;
    // 0x04000C06
    System.Net.Sockets.SocketError NoData;
    // 0x04000C07
    System.Net.Sockets.SocketError IOPending;
    // 0x04000C08
    System.Net.Sockets.SocketError OperationAborted;
  }
}

namespace System.Net.Sockets
{
  // token 0x020002A2
  public sealed enum SocketFlags
  {
    // 0x04000C09
    int value__;
    // 0x04000C0A
    System.Net.Sockets.SocketFlags None;
    // 0x04000C0B
    System.Net.Sockets.SocketFlags OutOfBand;
    // 0x04000C0C
    System.Net.Sockets.SocketFlags Peek;
    // 0x04000C0D
    System.Net.Sockets.SocketFlags DontRoute;
    // 0x04000C0E
    System.Net.Sockets.SocketFlags MaxIOVectorLength;
    // 0x04000C0F
    System.Net.Sockets.SocketFlags Truncated;
    // 0x04000C10
    System.Net.Sockets.SocketFlags ControlDataTruncated;
    // 0x04000C11
    System.Net.Sockets.SocketFlags Broadcast;
    // 0x04000C12
    System.Net.Sockets.SocketFlags Multicast;
    // 0x04000C13
    System.Net.Sockets.SocketFlags Partial;
  }
}

namespace System.Net.Sockets
{
  // token 0x020002A3
  public sealed enum SocketOptionLevel
  {
    // 0x04000C14
    int value__;
    // 0x04000C15
    System.Net.Sockets.SocketOptionLevel Socket;
    // 0x04000C16
    System.Net.Sockets.SocketOptionLevel IP;
    // 0x04000C17
    System.Net.Sockets.SocketOptionLevel IPv6;
    // 0x04000C18
    System.Net.Sockets.SocketOptionLevel Tcp;
    // 0x04000C19
    System.Net.Sockets.SocketOptionLevel Udp;
  }
}

namespace System.Net.Sockets
{
  // token 0x020002A4
  public sealed enum SocketOptionName
  {
    // 0x04000C1A
    int value__;
    // 0x04000C1B
    System.Net.Sockets.SocketOptionName Debug;
    // 0x04000C1C
    System.Net.Sockets.SocketOptionName AcceptConnection;
    // 0x04000C1D
    System.Net.Sockets.SocketOptionName ReuseAddress;
    // 0x04000C1E
    System.Net.Sockets.SocketOptionName KeepAlive;
    // 0x04000C1F
    System.Net.Sockets.SocketOptionName DontRoute;
    // 0x04000C20
    System.Net.Sockets.SocketOptionName Broadcast;
    // 0x04000C21
    System.Net.Sockets.SocketOptionName UseLoopback;
    // 0x04000C22
    System.Net.Sockets.SocketOptionName Linger;
    // 0x04000C23
    System.Net.Sockets.SocketOptionName OutOfBandInline;
    // 0x04000C24
    System.Net.Sockets.SocketOptionName DontLinger;
    // 0x04000C25
    System.Net.Sockets.SocketOptionName ExclusiveAddressUse;
    // 0x04000C26
    System.Net.Sockets.SocketOptionName SendBuffer;
    // 0x04000C27
    System.Net.Sockets.SocketOptionName ReceiveBuffer;
    // 0x04000C28
    System.Net.Sockets.SocketOptionName SendLowWater;
    // 0x04000C29
    System.Net.Sockets.SocketOptionName ReceiveLowWater;
    // 0x04000C2A
    System.Net.Sockets.SocketOptionName SendTimeout;
    // 0x04000C2B
    System.Net.Sockets.SocketOptionName ReceiveTimeout;
    // 0x04000C2C
    System.Net.Sockets.SocketOptionName Error;
    // 0x04000C2D
    System.Net.Sockets.SocketOptionName Type;
    // 0x04000C2E
    System.Net.Sockets.SocketOptionName ReuseUnicastPort;
    // 0x04000C2F
    System.Net.Sockets.SocketOptionName MaxConnections;
    // 0x04000C30
    System.Net.Sockets.SocketOptionName IPOptions;
    // 0x04000C31
    System.Net.Sockets.SocketOptionName HeaderIncluded;
    // 0x04000C32
    System.Net.Sockets.SocketOptionName TypeOfService;
    // 0x04000C33
    System.Net.Sockets.SocketOptionName IpTimeToLive;
    // 0x04000C34
    System.Net.Sockets.SocketOptionName MulticastInterface;
    // 0x04000C35
    System.Net.Sockets.SocketOptionName MulticastTimeToLive;
    // 0x04000C36
    System.Net.Sockets.SocketOptionName MulticastLoopback;
    // 0x04000C37
    System.Net.Sockets.SocketOptionName AddMembership;
    // 0x04000C38
    System.Net.Sockets.SocketOptionName DropMembership;
    // 0x04000C39
    System.Net.Sockets.SocketOptionName DontFragment;
    // 0x04000C3A
    System.Net.Sockets.SocketOptionName AddSourceMembership;
    // 0x04000C3B
    System.Net.Sockets.SocketOptionName DropSourceMembership;
    // 0x04000C3C
    System.Net.Sockets.SocketOptionName BlockSource;
    // 0x04000C3D
    System.Net.Sockets.SocketOptionName UnblockSource;
    // 0x04000C3E
    System.Net.Sockets.SocketOptionName PacketInformation;
    // 0x04000C3F
    System.Net.Sockets.SocketOptionName HopLimit;
    // 0x04000C40
    System.Net.Sockets.SocketOptionName IPProtectionLevel;
    // 0x04000C41
    System.Net.Sockets.SocketOptionName IPv6Only;
    // 0x04000C42
    System.Net.Sockets.SocketOptionName NoDelay;
    // 0x04000C43
    System.Net.Sockets.SocketOptionName BsdUrgent;
    // 0x04000C44
    System.Net.Sockets.SocketOptionName Expedited;
    // 0x04000C45
    System.Net.Sockets.SocketOptionName NoChecksum;
    // 0x04000C46
    System.Net.Sockets.SocketOptionName ChecksumCoverage;
    // 0x04000C47
    System.Net.Sockets.SocketOptionName UpdateAcceptContext;
    // 0x04000C48
    System.Net.Sockets.SocketOptionName UpdateConnectContext;
  }
}

namespace System.Net.Sockets
{
  // token 0x020002A5
  public sealed enum SocketShutdown
  {
    // 0x04000C49
    int value__;
    // 0x04000C4A
    System.Net.Sockets.SocketShutdown Receive;
    // 0x04000C4B
    System.Net.Sockets.SocketShutdown Send;
    // 0x04000C4C
    System.Net.Sockets.SocketShutdown Both;
  }
}

namespace System.Net.Sockets
{
  // token 0x020002A6
  public sealed enum SocketType
  {
    // 0x04000C4D
    int value__;
    // 0x04000C4E
    System.Net.Sockets.SocketType Stream;
    // 0x04000C4F
    System.Net.Sockets.SocketType Dgram;
    // 0x04000C50
    System.Net.Sockets.SocketType Raw;
    // 0x04000C51
    System.Net.Sockets.SocketType Rdm;
    // 0x04000C52
    System.Net.Sockets.SocketType Seqpacket;
    // 0x04000C53
    System.Net.Sockets.SocketType Unknown;
  }
}

namespace System.Net.Sockets
{
  // token 0x020002A7
  public class TcpClient
  {
    // 0x04000C54
    System.Net.Sockets.Socket m_ClientSocket;
    // 0x04000C55
    bool m_Active;
    // 0x04000C56
    System.Net.Sockets.NetworkStream m_DataStream;
    // 0x04000C57
    System.Net.Sockets.AddressFamily m_Family;
    // 0x04000C58
    bool m_CleanedUp;
    // 0x060010A9  slot 65535  RVA 0x02FD652C
    public void .ctor();
    // 0x060010AA  slot 65535  RVA 0x02FD6570
    public void .ctor(System.Net.Sockets.AddressFamily family);
    // 0x060010AB  slot 65535  RVA 0x02FD670C
    internal void .ctor(System.Net.Sockets.Socket acceptedSocket);
    // 0x060010AC  slot 65535  RVA 0x02FD6774
    public System.Net.Sockets.Socket get_Client();
    // 0x060010AD  slot 65535  RVA 0x02FD677C
    public void set_Client(System.Net.Sockets.Socket value);
    // 0x060010AE  slot 65535  RVA 0x02FD6784
    public void Connect(string hostname, int port);
    // 0x060010AF  slot 65535  RVA 0x02FD6F78
    public void Connect(System.Net.IPEndPoint remoteEP);
    // 0x060010B0  slot 65535  RVA 0x02FD7094
    public System.Net.Sockets.NetworkStream GetStream();
    // 0x060010B1  slot 65535  RVA 0x02FD71CC
    public void Close();
    // 0x060010B2  slot 5  RVA 0x02FD7278
    protected virtual void Dispose(bool disposing);
    // 0x060010B3  slot 4  RVA 0x02FD741C
    public virtual sealed void Dispose();
    // 0x060010B4  slot 1  RVA 0x02FD742C
    protected virtual void Finalize();
    // 0x060010B5  slot 65535  RVA 0x02FD6698
    private void initialize();
    // 0x17000375
    public T Client { get; set; }
  }
}

namespace System.Net.Sockets
{
  // token 0x020002A8
  public class TcpListener
  {
    // 0x04000C59
    System.Net.IPEndPoint m_ServerSocketEP;
    // 0x04000C5A
    System.Net.Sockets.Socket m_ServerSocket;
    // 0x04000C5B
    bool m_Active;
    // 0x04000C5C
    bool m_ExclusiveAddressUse;
    // 0x060010B6  slot 65535  RVA 0x02FD74A0
    public void .ctor(System.Net.IPAddress localaddr, int port);
    // 0x060010B7  slot 65535  RVA 0x02FD763C
    public System.Net.Sockets.Socket get_Server();
    // 0x060010B8  slot 65535  RVA 0x02FD7644
    public void Start();
    // 0x060010B9  slot 65535  RVA 0x02FD764C
    public void Start(int backlog);
    // 0x060010BA  slot 65535  RVA 0x02FD77D8
    public void Stop();
    // 0x060010BB  slot 65535  RVA 0x02FD78AC
    public System.Net.Sockets.TcpClient AcceptTcpClient();
    // 0x17000376
    public T Server { get; set; }
  }
}

namespace System.Net.Sockets
{
  // token 0x020002A9
  public class UdpClient
  {
    // 0x04000C5D
    System.Net.Sockets.Socket m_ClientSocket;
    // 0x04000C5E
    bool m_Active;
    // 0x04000C5F
    byte[] m_Buffer;
    // 0x04000C60
    System.Net.Sockets.AddressFamily m_Family;
    // 0x04000C61
    bool m_CleanedUp;
    // 0x04000C62
    bool m_IsBroadcast;
    // 0x060010BC  slot 65535  RVA 0x045B83C8
    public void .ctor(int port);
    // 0x060010BD  slot 65535  RVA 0x045B83D0
    public void .ctor(int port, System.Net.Sockets.AddressFamily family);
    // 0x060010BE  slot 65535  RVA 0x045B866C
    public System.Net.Sockets.Socket get_Client();
    // 0x060010BF  slot 65535  RVA 0x045B8674
    public void set_Client(System.Net.Sockets.Socket value);
    // 0x060010C0  slot 65535  RVA 0x045B867C
    public void Close();
    // 0x060010C1  slot 65535  RVA 0x045B868C
    private void FreeResources();
    // 0x060010C2  slot 4  RVA 0x045B86E4
    public virtual sealed void Dispose();
    // 0x060010C3  slot 5  RVA 0x045B86F4
    protected virtual void Dispose(bool disposing);
    // 0x060010C4  slot 65535  RVA 0x045B8780
    private void CheckForBroadcast(System.Net.IPAddress ipAddress);
    // 0x060010C5  slot 65535  RVA 0x045B87F0
    public int Send(byte[] dgram, int bytes, System.Net.IPEndPoint endPoint);
    // 0x060010C6  slot 65535  RVA 0x045B8980
    public System.IAsyncResult BeginReceive(System.AsyncCallback requestCallback, object state);
    // 0x060010C7  slot 65535  RVA 0x045B8AD0
    public byte[] EndReceive(System.IAsyncResult asyncResult, System.Net.IPEndPoint remoteEP);
    // 0x060010C8  slot 65535  RVA 0x045B8CD8
    public System.Threading.Tasks.Task<System.Net.Sockets.UdpReceiveResult> ReceiveAsync();
    // 0x060010C9  slot 65535  RVA 0x045B85F8
    private void createClientSocket();
    // 0x060010CA  slot 65535  RVA 0x045B8E40
    private System.IAsyncResult <ReceiveAsync>b__64_0(System.AsyncCallback callback, object state);
    // 0x060010CB  slot 65535  RVA 0x045B8E44
    private System.Net.Sockets.UdpReceiveResult <ReceiveAsync>b__64_1(System.IAsyncResult ar);
    // 0x17000377
    public T Client { get; set; }
  }
}

namespace System.Net.Sockets
{
  // token 0x020002AA
  public sealed struct UdpReceiveResult
  {
    // 0x04000C63
    byte[] m_buffer;
    // 0x04000C64
    System.Net.IPEndPoint m_remoteEndPoint;
    // 0x060010CC  slot 65535  RVA 0x045B8E80
    public void .ctor(byte[] buffer, System.Net.IPEndPoint remoteEndPoint);
    // 0x060010CD  slot 65535  RVA 0x045B8F0C
    public byte[] get_Buffer();
    // 0x060010CE  slot 2  RVA 0x045B8F14
    public virtual int GetHashCode();
    // 0x060010CF  slot 0  RVA 0x045B8F68
    public virtual bool Equals(object obj);
    // 0x060010D0  slot 4  RVA 0x045B8FF0
    public virtual sealed bool Equals(System.Net.Sockets.UdpReceiveResult other);
    // 0x17000378
    public T Buffer { get; set; }
  }
}

namespace System.Net.Sockets
{
  // token 0x020002AB
  internal sealed class SafeSocketHandle : Microsoft.Win32.SafeHandles.SafeHandleMinusOneIsInvalid
  {
    // 0x04000C65
    System.Collections.Generic.List<System.Threading.Thread> blocking_threads;
    // 0x04000C66
    System.Collections.Generic.Dictionary<System.Threading.Thread, System.Diagnostics.StackTrace> threads_stacktraces;
    // 0x04000C67
    bool in_cleanup;
    // 0x04000C68
    int SOCKET_CLOSED;
    // 0x04000C69
    int ABORT_RETRIES;
    // 0x04000C6A
    bool THROW_ON_ABORT_RETRIES;
    // 0x060010D1  slot 65535  RVA 0x02FC5B28
    public void .ctor(System.IntPtr preexistingHandle, bool ownsHandle);
    // 0x060010D2  slot 7  RVA 0x02FC5BF8
    protected virtual bool ReleaseHandle();
    // 0x060010D3  slot 65535  RVA 0x02FC61C4
    public void RegisterForBlockingSyscall();
    // 0x060010D4  slot 65535  RVA 0x02FC6524
    public void UnRegisterForBlockingSyscall();
    // 0x060010D5  slot 65535  RVA 0x02FC6720
    private static void .cctor();
  }
}

namespace System.Net.Sockets
{
  // token 0x020002AC
  public class SocketAsyncEventArgs : System.EventArgs
  {
    // 0x04000C6B
    bool disposed;
    // 0x04000C6C
    int in_progress;
    // 0x04000C6D
    System.Net.EndPoint remote_ep;
    // 0x04000C6E
    System.Net.Sockets.Socket current_socket;
    // 0x04000C6F
    System.Net.Sockets.SocketAsyncResult socket_async_result;
    // 0x04000C70
    System.Net.Sockets.Socket <AcceptSocket>k__BackingField;
    // 0x04000C71
    System.Collections.Generic.IList<System.ArraySegment<byte>> m_BufferList;
    // 0x04000C72
    int <BytesTransferred>k__BackingField;
    // 0x04000C73
    int <Count>k__BackingField;
    // 0x04000C74
    System.Net.Sockets.SocketAsyncOperation <LastOperation>k__BackingField;
    // 0x04000C75
    int <SendPacketsSendSize>k__BackingField;
    // 0x04000C76
    System.Net.Sockets.SocketError <SocketError>k__BackingField;
    // 0x04000C77
    object <UserToken>k__BackingField;
    // 0x04000C78
    System.EventHandler<System.Net.Sockets.SocketAsyncEventArgs> Completed;
    // 0x060010D6  slot 65535  RVA 0x02FD2A2C
    public System.Net.Sockets.Socket get_AcceptSocket();
    // 0x060010D7  slot 65535  RVA 0x02FD2A34
    public void set_AcceptSocket(System.Net.Sockets.Socket value);
    // 0x060010D8  slot 65535  RVA 0x02FD2A3C
    public System.Collections.Generic.IList<System.ArraySegment<byte>> get_BufferList();
    // 0x060010D9  slot 65535  RVA 0x02FD2A44
    internal void set_BytesTransferred(int value);
    // 0x060010DA  slot 65535  RVA 0x02FD2A4C
    public int get_Count();
    // 0x060010DB  slot 65535  RVA 0x02FD2A54
    private void set_LastOperation(System.Net.Sockets.SocketAsyncOperation value);
    // 0x060010DC  slot 65535  RVA 0x02FD2A5C
    public void set_SendPacketsSendSize(int value);
    // 0x060010DD  slot 65535  RVA 0x02FD2A64
    public System.Net.Sockets.SocketError get_SocketError();
    // 0x060010DE  slot 65535  RVA 0x02FD2A6C
    public void set_SocketError(System.Net.Sockets.SocketError value);
    // 0x060010DF  slot 65535  RVA 0x02FD2A74
    public object get_UserToken();
    // 0x060010E0  slot 65535  RVA 0x02FD2A7C
    public void set_UserToken(object value);
    // 0x060010E1  slot 65535  RVA 0x02FD2A84
    public void add_Completed(System.EventHandler<System.Net.Sockets.SocketAsyncEventArgs> value);
    // 0x060010E2  slot 65535  RVA 0x02FD2B24
    public void remove_Completed(System.EventHandler<System.Net.Sockets.SocketAsyncEventArgs> value);
    // 0x060010E3  slot 65535  RVA 0x02FD2BC4
    public void .ctor();
    // 0x060010E4  slot 1  RVA 0x02FD2C68
    protected virtual void Finalize();
    // 0x060010E5  slot 65535  RVA 0x02FD2C78
    private void Dispose(bool disposing);
    // 0x060010E6  slot 4  RVA 0x02FD2C8C
    public virtual sealed void Dispose();
    // 0x060010E7  slot 65535  RVA 0x02FD1728
    internal void SetLastOperation(System.Net.Sockets.SocketAsyncOperation op);
    // 0x060010E8  slot 65535  RVA 0x02FD2CFC
    internal void Complete();
    // 0x060010E9  slot 5  RVA 0x02FD2D0C
    protected virtual void OnCompleted(System.Net.Sockets.SocketAsyncEventArgs e);
    // 0x17000379
    public T AcceptSocket { get; set; }
    // 0x1700037A
    public T BufferList { get; set; }
    // 0x1700037B
    public void BytesTransferred { get; set; }
    // 0x1700037C
    public T Count { get; set; }
    // 0x1700037D
    public void LastOperation { get; set; }
    // 0x1700037E
    public void SendPacketsSendSize { get; set; }
    // 0x1700037F
    public T SocketError { get; set; }
    // 0x17000380
    public T UserToken { get; set; }
    // 0x14000002
    public event System.EventHandler<System.Net.Sockets.SocketAsyncEventArgs> Completed;
  }
}

  // token 0x020002AE
  private sealed class <>c
  {
    // 0x04000C8B
    <>c <>9;
    // 0x04000C8C
    System.Threading.WaitCallback <>9__27_0;
    // 0x060010F8  slot 65535  RVA 0x02824868
    private static void .cctor();
    // 0x060010F9  slot 65535  RVA 0x028248C8
    public void .ctor();
    // 0x060010FA  slot 65535  RVA 0x028248D0
    internal void <Complete>b__27_0(object state);
  }

namespace System.Net.Sockets
{
  // token 0x020002AD
  internal sealed class SocketAsyncResult : System.IOAsyncResult
  {
    // 0x04000C79
    System.Net.Sockets.Socket socket;
    // 0x04000C7A
    System.Net.Sockets.SocketOperation operation;
    // 0x04000C7B
    System.Exception DelayedException;
    // 0x04000C7C
    System.Net.EndPoint EndPoint;
    // 0x04000C7D
    byte[] Buffer;
    // 0x04000C7E
    int Offset;
    // 0x04000C7F
    int Size;
    // 0x04000C80
    System.Net.Sockets.SocketFlags SockFlags;
    // 0x04000C81
    System.Net.Sockets.Socket AcceptSocket;
    // 0x04000C82
    System.Net.IPAddress[] Addresses;
    // 0x04000C83
    int Port;
    // 0x04000C84
    System.Collections.Generic.IList<System.ArraySegment<byte>> Buffers;
    // 0x04000C85
    bool ReuseSocket;
    // 0x04000C86
    int CurrentAddress;
    // 0x04000C87
    System.Net.Sockets.Socket AcceptedSocket;
    // 0x04000C88
    int Total;
    // 0x04000C89
    int error;
    // 0x04000C8A
    int EndCalled;
    // 0x060010EA  slot 65535  RVA 0x02FCE6F8
    public System.IntPtr get_Handle();
    // 0x060010EB  slot 65535  RVA 0x02FD2C60
    public void .ctor();
    // 0x060010EC  slot 65535  RVA 0x02FD1618
    public void Init(System.Net.Sockets.Socket socket, System.AsyncCallback callback, object state, System.Net.Sockets.SocketOperation operation);
    // 0x060010ED  slot 65535  RVA 0x02FCF48C
    public void .ctor(System.Net.Sockets.Socket socket, System.AsyncCallback callback, object state, System.Net.Sockets.SocketOperation operation);
    // 0x060010EE  slot 65535  RVA 0x02FD01E0
    public System.Net.Sockets.SocketError get_ErrorCode();
    // 0x060010EF  slot 65535  RVA 0x02FCEAF0
    public void CheckIfThrowDelayedException();
    // 0x060010F0  slot 8  RVA 0x02FD2D7C
    internal abstract void CompleteDisposed();
    // 0x060010F1  slot 65535  RVA 0x02FD2D80
    public void Complete();
    // 0x060010F2  slot 65535  RVA 0x02FCFAB8
    public void Complete(bool synch);
    // 0x060010F3  slot 65535  RVA 0x02FD0CE8
    public void Complete(int total);
    // 0x060010F4  slot 65535  RVA 0x02FCFAA8
    public void Complete(System.Exception e, bool synch);
    // 0x060010F5  slot 65535  RVA 0x02FD0CE0
    public void Complete(System.Exception e);
    // 0x060010F6  slot 65535  RVA 0x02FD2F6C
    public void Complete(System.Net.Sockets.Socket s);
    // 0x060010F7  slot 65535  RVA 0x02FD2F74
    public void Complete(System.Net.Sockets.Socket s, int total);
    // 0x17000381
    public T Handle { get; set; }
    // 0x17000382
    public T ErrorCode { get; set; }
  }
}

namespace System.Net.Sockets
{
  // token 0x020002AF
  internal sealed enum SocketOperation
  {
    // 0x04000C8D
    int value__;
    // 0x04000C8E
    System.Net.Sockets.SocketOperation Accept;
    // 0x04000C8F
    System.Net.Sockets.SocketOperation Connect;
    // 0x04000C90
    System.Net.Sockets.SocketOperation Receive;
    // 0x04000C91
    System.Net.Sockets.SocketOperation ReceiveFrom;
    // 0x04000C92
    System.Net.Sockets.SocketOperation Send;
    // 0x04000C93
    System.Net.Sockets.SocketOperation SendTo;
    // 0x04000C94
    System.Net.Sockets.SocketOperation RecvJustCallback;
    // 0x04000C95
    System.Net.Sockets.SocketOperation SendJustCallback;
    // 0x04000C96
    System.Net.Sockets.SocketOperation Disconnect;
    // 0x04000C97
    System.Net.Sockets.SocketOperation AcceptReceive;
    // 0x04000C98
    System.Net.Sockets.SocketOperation ReceiveGeneric;
    // 0x04000C99
    System.Net.Sockets.SocketOperation SendGeneric;
  }
}

  // token 0x020002B1
  private sealed class <>c
  {
    // 0x04000C9A
    <>c <>9;
    // 0x04000C9B
    System.Func<System.Net.EndPoint, System.AsyncCallback, object, System.IAsyncResult> <>9__2_0;
    // 0x04000C9C
    System.Action<System.IAsyncResult> <>9__2_1;
    // 0x04000C9D
    System.Func<System.Net.IPAddress, int, System.AsyncCallback, object, System.IAsyncResult> <>9__3_0;
    // 0x04000C9E
    System.Action<System.IAsyncResult> <>9__3_1;
    // 0x060010FD  slot 65535  RVA 0x02824944
    private static void .cctor();
    // 0x060010FE  slot 65535  RVA 0x028249A4
    public void .ctor();
    // 0x060010FF  slot 65535  RVA 0x028249AC
    internal System.IAsyncResult <ConnectAsync>b__2_0(System.Net.EndPoint targetEndPoint, System.AsyncCallback callback, object state);
    // 0x06001100  slot 65535  RVA 0x02824A50
    internal void <ConnectAsync>b__2_1(System.IAsyncResult asyncResult);
    // 0x06001101  slot 65535  RVA 0x02824B50
    internal System.IAsyncResult <ConnectAsync>b__3_0(System.Net.IPAddress targetAddress, int targetPort, System.AsyncCallback callback, object state);
    // 0x06001102  slot 65535  RVA 0x02824C04
    internal void <ConnectAsync>b__3_1(System.IAsyncResult asyncResult);
  }

namespace System.Net.Sockets
{
  // token 0x020002B0
  public sealed interface SocketTaskExtensions
  {
    // 0x060010FB  slot 65535  RVA 0x02FD31A4
    public static System.Threading.Tasks.Task ConnectAsync(System.Net.Sockets.Socket socket, System.Net.EndPoint remoteEP);
    // 0x060010FC  slot 65535  RVA 0x02FD3400
    public static System.Threading.Tasks.Task ConnectAsync(System.Net.Sockets.Socket socket, System.Net.IPAddress address, int port);
  }
}

namespace System.Net.Security
{
  // token 0x020002B2
  public interface AuthenticatedStream : System.IO.Stream
  {
    // 0x04000C9F
    System.IO.Stream _InnerStream;
    // 0x04000CA0
    bool _LeaveStreamOpen;
    // 0x06001103  slot 65535  RVA 0x038FDC0C
    protected void .ctor(System.IO.Stream innerStream, bool leaveInnerStreamOpen);
    // 0x06001104  slot 65535  RVA 0x038FDDC0
    protected System.IO.Stream get_InnerStream();
    // 0x06001105  slot 19  RVA 0x038FDDC8
    protected virtual void Dispose(bool disposing);
    // 0x06001106  slot 34  no body
    public virtual bool get_IsAuthenticated();
    // 0x17000383
    public T InnerStream { get; set; }
    // 0x17000384
    public T IsAuthenticated { get; set; }
  }
}

namespace System.Net.Security
{
  // token 0x020002B3
  public sealed enum AuthenticationLevel
  {
    // 0x04000CA1
    int value__;
    // 0x04000CA2
    System.Net.Security.AuthenticationLevel None;
    // 0x04000CA3
    System.Net.Security.AuthenticationLevel MutualAuthRequested;
    // 0x04000CA4
    System.Net.Security.AuthenticationLevel MutualAuthRequired;
  }
}

namespace System.Net.Security
{
  // token 0x020002B4
  public sealed class LocalCertificateSelectionCallback : System.MulticastDelegate
  {
    // 0x06001107  slot 65535  RVA 0x03029B58
    public void .ctor(object object, System.IntPtr method);
    // 0x06001108  slot 13  RVA 0x03029BB8
    public virtual System.Security.Cryptography.X509Certificates.X509Certificate Invoke(object sender, string targetHost, System.Security.Cryptography.X509Certificates.X509CertificateCollection localCertificates, System.Security.Cryptography.X509Certificates.X509Certificate remoteCertificate, string[] acceptableIssuers);
    // 0x06001109  slot 14  RVA 0x03029FB4
    public virtual System.IAsyncResult BeginInvoke(object sender, string targetHost, System.Security.Cryptography.X509Certificates.X509CertificateCollection localCertificates, System.Security.Cryptography.X509Certificates.X509Certificate remoteCertificate, string[] acceptableIssuers, System.AsyncCallback callback, object object);
    // 0x0600110A  slot 15  RVA 0x03029FE8
    public virtual System.Security.Cryptography.X509Certificates.X509Certificate EndInvoke(System.IAsyncResult result);
  }
}

namespace System.Net.Security
{
  // token 0x020002B5
  public sealed class RemoteCertificateValidationCallback : System.MulticastDelegate
  {
    // 0x0600110B  slot 65535  RVA 0x02FC3244
    public void .ctor(object object, System.IntPtr method);
    // 0x0600110C  slot 13  RVA 0x02FC32A4
    public virtual bool Invoke(object sender, System.Security.Cryptography.X509Certificates.X509Certificate certificate, System.Security.Cryptography.X509Certificates.X509Chain chain, System.Net.Security.SslPolicyErrors sslPolicyErrors);
    // 0x0600110D  slot 14  RVA 0x02FC3688
    public virtual System.IAsyncResult BeginInvoke(object sender, System.Security.Cryptography.X509Certificates.X509Certificate certificate, System.Security.Cryptography.X509Certificates.X509Chain chain, System.Net.Security.SslPolicyErrors sslPolicyErrors, System.AsyncCallback callback, object object);
    // 0x0600110E  slot 15  RVA 0x02FC3734
    public virtual bool EndInvoke(System.IAsyncResult result);
  }
}

namespace System.Net.Security
{
  // token 0x020002B6
  public sealed enum SslPolicyErrors
  {
    // 0x04000CA5
    int value__;
    // 0x04000CA6
    System.Net.Security.SslPolicyErrors None;
    // 0x04000CA7
    System.Net.Security.SslPolicyErrors RemoteCertificateNotAvailable;
    // 0x04000CA8
    System.Net.Security.SslPolicyErrors RemoteCertificateNameMismatch;
    // 0x04000CA9
    System.Net.Security.SslPolicyErrors RemoteCertificateChainErrors;
  }
}

namespace System.Net.Security
{
  // token 0x020002B7
  internal sealed class LocalCertSelectionCallback : System.MulticastDelegate
  {
    // 0x0600110F  slot 65535  RVA 0x030296D8
    public void .ctor(object object, System.IntPtr method);
    // 0x06001110  slot 13  RVA 0x03029738
    public virtual System.Security.Cryptography.X509Certificates.X509Certificate Invoke(string targetHost, System.Security.Cryptography.X509Certificates.X509CertificateCollection localCertificates, System.Security.Cryptography.X509Certificates.X509Certificate remoteCertificate, string[] acceptableIssuers);
    // 0x06001111  slot 14  RVA 0x03029B18
    public virtual System.IAsyncResult BeginInvoke(string targetHost, System.Security.Cryptography.X509Certificates.X509CertificateCollection localCertificates, System.Security.Cryptography.X509Certificates.X509Certificate remoteCertificate, string[] acceptableIssuers, System.AsyncCallback callback, object object);
    // 0x06001112  slot 15  RVA 0x03029B4C
    public virtual System.Security.Cryptography.X509Certificates.X509Certificate EndInvoke(System.IAsyncResult result);
  }
}

namespace System.Net.Security
{
  // token 0x020002B8
  public class SslStream : System.Net.Security.AuthenticatedStream
  {
    // 0x04000CAA
    Mono.Security.Interface.MonoTlsProvider provider;
    // 0x04000CAB
    Mono.Security.Interface.IMonoSslStream impl;
    // 0x06001113  slot 65535  RVA 0x02FD3664
    internal Mono.Security.Interface.IMonoSslStream get_Impl();
    // 0x06001114  slot 65535  RVA 0x02FD36E8
    private static Mono.Security.Interface.MonoTlsProvider GetProvider();
    // 0x06001115  slot 65535  RVA 0x02FD36F0
    public void .ctor(System.IO.Stream innerStream);
    // 0x06001116  slot 65535  RVA 0x02FD36F8
    public void .ctor(System.IO.Stream innerStream, bool leaveInnerStreamOpen);
    // 0x06001117  slot 65535  RVA 0x02FD3764
    public void .ctor(System.IO.Stream innerStream, bool leaveInnerStreamOpen, System.Net.Security.RemoteCertificateValidationCallback userCertificateValidationCallback);
    // 0x06001118  slot 65535  RVA 0x02FD3770
    public void .ctor(System.IO.Stream innerStream, bool leaveInnerStreamOpen, System.Net.Security.RemoteCertificateValidationCallback userCertificateValidationCallback, System.Net.Security.LocalCertificateSelectionCallback userCertificateSelectionCallback);
    // 0x06001119  slot 65535  RVA 0x02FD381C
    internal void .ctor(System.IO.Stream innerStream, bool leaveInnerStreamOpen, Mono.Security.Interface.MonoTlsProvider provider, Mono.Security.Interface.MonoTlsSettings settings);
    // 0x0600111A  slot 65535  RVA 0x02FD3894
    internal static Mono.Security.Interface.IMonoSslStream CreateMonoSslStream(System.IO.Stream innerStream, bool leaveInnerStreamOpen, Mono.Security.Interface.MonoTlsProvider provider, Mono.Security.Interface.MonoTlsSettings settings);
    // 0x0600111B  slot 35  RVA 0x02FD3928
    public virtual void AuthenticateAsServer(System.Security.Cryptography.X509Certificates.X509Certificate serverCertificate, bool clientCertificateRequired, System.Security.Authentication.SslProtocols enabledSslProtocols, bool checkCertificateRevocation);
    // 0x0600111C  slot 36  RVA 0x02FD3A10
    public virtual System.Threading.Tasks.Task AuthenticateAsClientAsync(string targetHost, System.Security.Cryptography.X509Certificates.X509CertificateCollection clientCertificates, System.Security.Authentication.SslProtocols enabledSslProtocols, bool checkCertificateRevocation);
    // 0x0600111D  slot 34  RVA 0x02FD3AF8
    public virtual bool get_IsAuthenticated();
    // 0x0600111E  slot 8  RVA 0x02FD3BB0
    public virtual bool get_CanSeek();
    // 0x0600111F  slot 7  RVA 0x02FD3BB8
    public virtual bool get_CanRead();
    // 0x06001120  slot 9  RVA 0x02FD3C74
    public virtual bool get_CanWrite();
    // 0x06001121  slot 13  RVA 0x02FD3D30
    public virtual int get_ReadTimeout();
    // 0x06001122  slot 14  RVA 0x02FD3DE8
    public virtual void set_ReadTimeout(int value);
    // 0x06001123  slot 15  RVA 0x02FD3EB0
    public virtual int get_WriteTimeout();
    // 0x06001124  slot 10  RVA 0x02FD3F68
    public virtual long get_Length();
    // 0x06001125  slot 11  RVA 0x02FD4020
    public virtual long get_Position();
    // 0x06001126  slot 12  RVA 0x02FD40D8
    public virtual void set_Position(long value);
    // 0x06001127  slot 29  RVA 0x02FD412C
    public virtual void SetLength(long value);
    // 0x06001128  slot 28  RVA 0x02FD41F4
    public virtual long Seek(long offset, System.IO.SeekOrigin origin);
    // 0x06001129  slot 21  RVA 0x02FD4248
    public virtual System.Threading.Tasks.Task FlushAsync(System.Threading.CancellationToken cancellationToken);
    // 0x0600112A  slot 20  RVA 0x02FD426C
    public virtual void Flush();
    // 0x0600112B  slot 65535  RVA 0x02FD3688
    private void CheckDisposed();
    // 0x0600112C  slot 19  RVA 0x02FD4290
    protected virtual void Dispose(bool disposing);
    // 0x0600112D  slot 30  RVA 0x02FD43A4
    public virtual int Read(byte[] buffer, int offset, int count);
    // 0x0600112E  slot 32  RVA 0x02FD4484
    public virtual void Write(byte[] buffer, int offset, int count);
    // 0x0600112F  slot 22  RVA 0x02FD4564
    public virtual System.IAsyncResult BeginRead(byte[] buffer, int offset, int count, System.AsyncCallback asyncCallback, object asyncState);
    // 0x06001130  slot 23  RVA 0x02FD465C
    public virtual int EndRead(System.IAsyncResult asyncResult);
    // 0x06001131  slot 25  RVA 0x02FD4724
    public virtual System.IAsyncResult BeginWrite(byte[] buffer, int offset, int count, System.AsyncCallback asyncCallback, object asyncState);
    // 0x06001132  slot 26  RVA 0x02FD481C
    public virtual void EndWrite(System.IAsyncResult asyncResult);
    // 0x17000385
    public T Impl { get; set; }
    // 0x17000386
    public T IsAuthenticated { get; set; }
    // 0x17000387
    public T CanSeek { get; set; }
    // 0x17000388
    public TProcessor CanRead { get; set; }
    // 0x17000389
    public ArrayType CanWrite { get; set; }
    // 0x1700038A
    public FieldType ReadTimeout { get; set; }
    // 0x1700038B
    public ReturnType WriteTimeout { get; set; }
    // 0x1700038C
    public FieldType Length { get; set; }
    // 0x1700038D
    public FieldType Position { get; set; }
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002B9
  public sealed enum DuplicateAddressDetectionState
  {
    // 0x04000CAC
    int value__;
    // 0x04000CAD
    System.Net.NetworkInformation.DuplicateAddressDetectionState Invalid;
    // 0x04000CAE
    System.Net.NetworkInformation.DuplicateAddressDetectionState Tentative;
    // 0x04000CAF
    System.Net.NetworkInformation.DuplicateAddressDetectionState Duplicate;
    // 0x04000CB0
    System.Net.NetworkInformation.DuplicateAddressDetectionState Deprecated;
    // 0x04000CB1
    System.Net.NetworkInformation.DuplicateAddressDetectionState Preferred;
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002BA
  public interface IPAddressInformation
  {
    // 0x06001133  slot 4  no body
    public virtual System.Net.IPAddress get_Address();
    // 0x06001134  slot 65535  RVA 0x03C65DB4
    protected void .ctor();
    // 0x1700038E
    public T Address { get; set; }
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002BB
  public interface IPGlobalProperties
  {
    // 0x04000CB2
    bool <PlatformNeedsLibCWorkaround>k__BackingField;
    // 0x06001135  slot 65535  RVA 0x03C66538
    private static bool get_PlatformNeedsLibCWorkaround();
    // 0x06001136  slot 65535  RVA 0x03C66584
    public static System.Net.NetworkInformation.IPGlobalProperties GetIPGlobalProperties();
    // 0x06001137  slot 65535  RVA 0x03C66654
    internal static System.Net.NetworkInformation.IPGlobalProperties InternalGetIPGlobalProperties();
    // 0x06001138  slot 4  no body
    public virtual string get_DomainName();
    // 0x06001139  slot 65535  RVA 0x03C66658
    protected void .ctor();
    // 0x1700038F
    public T PlatformNeedsLibCWorkaround { get; set; }
    // 0x17000390
    public T DomainName { get; set; }
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002BC
  public interface IPInterfaceProperties
  {
    // 0x0600113A  slot 4  no body
    public virtual System.Net.NetworkInformation.UnicastIPAddressInformationCollection get_UnicastAddresses();
    // 0x0600113B  slot 65535  RVA 0x03C66698
    protected void .ctor();
    // 0x17000391
    public T UnicastAddresses { get; set; }
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002BD
  public interface IPv4InterfaceStatistics
  {
    // 0x0600113C  slot 65535  RVA 0x03C66C18
    protected void .ctor();
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002BE
  public class NetworkInformationException : System.ComponentModel.Win32Exception
  {
    // 0x0600113D  slot 65535  RVA 0x030399F4
    public void .ctor();
    // 0x0600113E  slot 65535  RVA 0x03039A98
    public void .ctor(int errorCode);
    // 0x0600113F  slot 65535  RVA 0x03039B0C
    protected void .ctor(System.Runtime.Serialization.SerializationInfo serializationInfo, System.Runtime.Serialization.StreamingContext streamingContext);
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002BF
  public interface NetworkInterface
  {
    // 0x06001140  slot 65535  RVA 0x03039B98
    public static System.Net.NetworkInformation.NetworkInterface[] GetAllNetworkInterfaces();
    // 0x06001141  slot 4  RVA 0x03039BF4
    public virtual System.Net.NetworkInformation.IPInterfaceProperties GetIPProperties();
    // 0x06001142  slot 5  RVA 0x03039C34
    public virtual System.Net.NetworkInformation.OperationalStatus get_OperationalStatus();
    // 0x06001143  slot 6  RVA 0x03039C74
    public virtual System.Net.NetworkInformation.NetworkInterfaceType get_NetworkInterfaceType();
    // 0x06001144  slot 65535  RVA 0x03039CB4
    protected void .ctor();
    // 0x17000392
    public T OperationalStatus { get; set; }
    // 0x17000393
    public T NetworkInterfaceType { get; set; }
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002C0
  public sealed enum NetworkInterfaceComponent
  {
    // 0x04000CB3
    int value__;
    // 0x04000CB4
    System.Net.NetworkInformation.NetworkInterfaceComponent IPv4;
    // 0x04000CB5
    System.Net.NetworkInformation.NetworkInterfaceComponent IPv6;
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002C1
  public sealed enum OperationalStatus
  {
    // 0x04000CB6
    int value__;
    // 0x04000CB7
    System.Net.NetworkInformation.OperationalStatus Up;
    // 0x04000CB8
    System.Net.NetworkInformation.OperationalStatus Down;
    // 0x04000CB9
    System.Net.NetworkInformation.OperationalStatus Testing;
    // 0x04000CBA
    System.Net.NetworkInformation.OperationalStatus Unknown;
    // 0x04000CBB
    System.Net.NetworkInformation.OperationalStatus Dormant;
    // 0x04000CBC
    System.Net.NetworkInformation.OperationalStatus NotPresent;
    // 0x04000CBD
    System.Net.NetworkInformation.OperationalStatus LowerLayerDown;
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002C2
  public sealed enum PrefixOrigin
  {
    // 0x04000CBE
    int value__;
    // 0x04000CBF
    System.Net.NetworkInformation.PrefixOrigin Other;
    // 0x04000CC0
    System.Net.NetworkInformation.PrefixOrigin Manual;
    // 0x04000CC1
    System.Net.NetworkInformation.PrefixOrigin WellKnown;
    // 0x04000CC2
    System.Net.NetworkInformation.PrefixOrigin Dhcp;
    // 0x04000CC3
    System.Net.NetworkInformation.PrefixOrigin RouterAdvertisement;
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002C3
  public sealed enum SuffixOrigin
  {
    // 0x04000CC4
    int value__;
    // 0x04000CC5
    System.Net.NetworkInformation.SuffixOrigin Other;
    // 0x04000CC6
    System.Net.NetworkInformation.SuffixOrigin Manual;
    // 0x04000CC7
    System.Net.NetworkInformation.SuffixOrigin WellKnown;
    // 0x04000CC8
    System.Net.NetworkInformation.SuffixOrigin OriginDhcp;
    // 0x04000CC9
    System.Net.NetworkInformation.SuffixOrigin LinkLayerAddress;
    // 0x04000CCA
    System.Net.NetworkInformation.SuffixOrigin Random;
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002C4
  public interface UnicastIPAddressInformation : System.Net.NetworkInformation.IPAddressInformation
  {
    // 0x06001145  slot 65535  RVA 0x045B933C
    protected void .ctor();
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002C5
  public class UnicastIPAddressInformationCollection
  {
    // 0x04000CCB
    System.Collections.ObjectModel.Collection<System.Net.NetworkInformation.UnicastIPAddressInformation> addresses;
    // 0x06001146  slot 65535  RVA 0x045B9344
    protected internal void .ctor();
    // 0x06001147  slot 13  RVA 0x045B93BC
    public virtual void CopyTo(System.Net.NetworkInformation.UnicastIPAddressInformation[] array, int offset);
    // 0x06001148  slot 14  RVA 0x045B9428
    public virtual int get_Count();
    // 0x06001149  slot 15  RVA 0x045B947C
    public virtual bool get_IsReadOnly();
    // 0x0600114A  slot 16  RVA 0x045B9484
    public virtual void Add(System.Net.NetworkInformation.UnicastIPAddressInformation address);
    // 0x0600114B  slot 65535  RVA 0x045B94E0
    internal void InternalAdd(System.Net.NetworkInformation.UnicastIPAddressInformation address);
    // 0x0600114C  slot 17  RVA 0x045B9544
    public virtual bool Contains(System.Net.NetworkInformation.UnicastIPAddressInformation address);
    // 0x0600114D  slot 12  RVA 0x045B95A8
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x0600114E  slot 18  RVA 0x045B95B8
    public virtual System.Collections.Generic.IEnumerator<System.Net.NetworkInformation.UnicastIPAddressInformation> GetEnumerator();
    // 0x0600114F  slot 19  RVA 0x045B960C
    public virtual bool Remove(System.Net.NetworkInformation.UnicastIPAddressInformation address);
    // 0x06001150  slot 20  RVA 0x045B9668
    public virtual void Clear();
    // 0x17000394
    public T Count { get; set; }
    // 0x17000395
    public T IsReadOnly { get; set; }
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002C6
  public sealed enum NetworkInterfaceType
  {
    // 0x04000CCC
    int value__;
    // 0x04000CCD
    System.Net.NetworkInformation.NetworkInterfaceType Unknown;
    // 0x04000CCE
    System.Net.NetworkInformation.NetworkInterfaceType Ethernet;
    // 0x04000CCF
    System.Net.NetworkInformation.NetworkInterfaceType TokenRing;
    // 0x04000CD0
    System.Net.NetworkInformation.NetworkInterfaceType Fddi;
    // 0x04000CD1
    System.Net.NetworkInformation.NetworkInterfaceType BasicIsdn;
    // 0x04000CD2
    System.Net.NetworkInformation.NetworkInterfaceType PrimaryIsdn;
    // 0x04000CD3
    System.Net.NetworkInformation.NetworkInterfaceType Ppp;
    // 0x04000CD4
    System.Net.NetworkInformation.NetworkInterfaceType Loopback;
    // 0x04000CD5
    System.Net.NetworkInformation.NetworkInterfaceType Ethernet3Megabit;
    // 0x04000CD6
    System.Net.NetworkInformation.NetworkInterfaceType Slip;
    // 0x04000CD7
    System.Net.NetworkInformation.NetworkInterfaceType Atm;
    // 0x04000CD8
    System.Net.NetworkInformation.NetworkInterfaceType GenericModem;
    // 0x04000CD9
    System.Net.NetworkInformation.NetworkInterfaceType FastEthernetT;
    // 0x04000CDA
    System.Net.NetworkInformation.NetworkInterfaceType Isdn;
    // 0x04000CDB
    System.Net.NetworkInformation.NetworkInterfaceType FastEthernetFx;
    // 0x04000CDC
    System.Net.NetworkInformation.NetworkInterfaceType Wireless80211;
    // 0x04000CDD
    System.Net.NetworkInformation.NetworkInterfaceType AsymmetricDsl;
    // 0x04000CDE
    System.Net.NetworkInformation.NetworkInterfaceType RateAdaptDsl;
    // 0x04000CDF
    System.Net.NetworkInformation.NetworkInterfaceType SymmetricDsl;
    // 0x04000CE0
    System.Net.NetworkInformation.NetworkInterfaceType VeryHighSpeedDsl;
    // 0x04000CE1
    System.Net.NetworkInformation.NetworkInterfaceType IPOverAtm;
    // 0x04000CE2
    System.Net.NetworkInformation.NetworkInterfaceType GigabitEthernet;
    // 0x04000CE3
    System.Net.NetworkInformation.NetworkInterfaceType Tunnel;
    // 0x04000CE4
    System.Net.NetworkInformation.NetworkInterfaceType MultiRateSymmetricDsl;
    // 0x04000CE5
    System.Net.NetworkInformation.NetworkInterfaceType HighPerformanceSerialBus;
    // 0x04000CE6
    System.Net.NetworkInformation.NetworkInterfaceType Wman;
    // 0x04000CE7
    System.Net.NetworkInformation.NetworkInterfaceType Wwanpp;
    // 0x04000CE8
    System.Net.NetworkInformation.NetworkInterfaceType Wwanpp2;
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002C7
  public sealed enum NetBiosNodeType
  {
    // 0x04000CE9
    int value__;
    // 0x04000CEA
    System.Net.NetworkInformation.NetBiosNodeType Unknown;
    // 0x04000CEB
    System.Net.NetworkInformation.NetBiosNodeType Broadcast;
    // 0x04000CEC
    System.Net.NetworkInformation.NetBiosNodeType Peer2Peer;
    // 0x04000CED
    System.Net.NetworkInformation.NetBiosNodeType Mixed;
    // 0x04000CEE
    System.Net.NetworkInformation.NetBiosNodeType Hybrid;
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002C8
  internal interface CommonUnixIPGlobalProperties : System.Net.NetworkInformation.IPGlobalProperties
  {
    // 0x06001151  slot 65535  RVA 0x0390A260
    private static int getdomainname(byte[] name, int len);
    // 0x06001152  slot 4  RVA 0x0390A2F8
    public virtual string get_DomainName();
    // 0x06001153  slot 65535  RVA 0x0390A470
    protected void .ctor();
    // 0x17000396
    public T DomainName { get; set; }
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002C9
  internal class UnixIPGlobalProperties : System.Net.NetworkInformation.CommonUnixIPGlobalProperties
  {
    // 0x06001154  slot 65535  RVA 0x045BCB8C
    public void .ctor();
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002CA
  internal sealed class UnixNoLibCIPGlobalProperties : System.Net.NetworkInformation.UnixIPGlobalProperties
  {
    // 0x06001155  slot 4  RVA 0x045BCFDC
    public virtual string get_DomainName();
    // 0x06001156  slot 65535  RVA 0x045BD028
    public void .ctor();
    // 0x17000397
    public T DomainName { get; set; }
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002CB
  internal class MibIPGlobalProperties : System.Net.NetworkInformation.UnixIPGlobalProperties
  {
    // 0x04000CEF
    string StatisticsFile;
    // 0x04000CF0
    string StatisticsFileIPv6;
    // 0x04000CF1
    string TcpFile;
    // 0x04000CF2
    string Tcp6File;
    // 0x04000CF3
    string UdpFile;
    // 0x04000CF4
    string Udp6File;
    // 0x04000CF5
    char[] wsChars;
    // 0x06001157  slot 65535  RVA 0x030308EC
    public void .ctor(string procDir);
    // 0x06001158  slot 65535  RVA 0x03030A50
    private static void .cctor();
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002CC
  internal class Win32IPGlobalProperties : System.Net.NetworkInformation.IPGlobalProperties
  {
    // 0x06001159  slot 4  RVA 0x027F7E68
    public virtual string get_DomainName();
    // 0x0600115A  slot 65535  RVA 0x027F7FC0
    public void .ctor();
    // 0x17000398
    public T DomainName { get; set; }
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002CD
  internal interface UnixIPInterfaceProperties : System.Net.NetworkInformation.IPInterfaceProperties
  {
    // 0x04000CF6
    System.Net.NetworkInformation.UnixNetworkInterface iface;
    // 0x04000CF7
    System.Collections.Generic.List<System.Net.IPAddress> addresses;
    // 0x04000CF8
    System.Text.RegularExpressions.Regex ns;
    // 0x04000CF9
    System.Text.RegularExpressions.Regex search;
    // 0x0600115B  slot 65535  RVA 0x045BCB94
    public void .ctor(System.Net.NetworkInformation.UnixNetworkInterface iface, System.Collections.Generic.List<System.Net.IPAddress> addresses);
    // 0x0600115C  slot 4  RVA 0x045BCBCC
    public virtual System.Net.NetworkInformation.UnicastIPAddressInformationCollection get_UnicastAddresses();
    // 0x0600115D  slot 65535  RVA 0x045BCE0C
    private static void .cctor();
    // 0x17000399
    public T UnicastAddresses { get; set; }
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002CE
  internal class LinuxIPInterfaceProperties : System.Net.NetworkInformation.UnixIPInterfaceProperties
  {
    // 0x0600115E  slot 65535  RVA 0x03026734
    public void .ctor(System.Net.NetworkInformation.LinuxNetworkInterface iface, System.Collections.Generic.List<System.Net.IPAddress> addresses);
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002CF
  internal class MacOsIPInterfaceProperties : System.Net.NetworkInformation.UnixIPInterfaceProperties
  {
    // 0x0600115F  slot 65535  RVA 0x03029FF4
    public void .ctor(System.Net.NetworkInformation.MacOsNetworkInterface iface, System.Collections.Generic.List<System.Net.IPAddress> addresses);
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002D0
  internal class Win32IPInterfaceProperties2 : System.Net.NetworkInformation.IPInterfaceProperties
  {
    // 0x04000CFA
    System.Net.NetworkInformation.Win32_IP_ADAPTER_ADDRESSES addr;
    // 0x04000CFB
    System.Net.NetworkInformation.Win32_MIB_IFROW mib4;
    // 0x04000CFC
    System.Net.NetworkInformation.Win32_MIB_IFROW mib6;
    // 0x06001160  slot 65535  RVA 0x027F7FC8
    public void .ctor(System.Net.NetworkInformation.Win32_IP_ADAPTER_ADDRESSES addr, System.Net.NetworkInformation.Win32_MIB_IFROW mib4, System.Net.NetworkInformation.Win32_MIB_IFROW mib6);
    // 0x06001161  slot 4  RVA 0x027F8030
    public virtual System.Net.NetworkInformation.UnicastIPAddressInformationCollection get_UnicastAddresses();
    // 0x06001162  slot 65535  RVA 0x027F80E4
    private static System.Net.NetworkInformation.UnicastIPAddressInformationCollection Win32FromUnicast(System.IntPtr ptr);
    // 0x1700039A
    public T UnicastAddresses { get; set; }
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002D1
  internal class Win32IPv4InterfaceStatistics : System.Net.NetworkInformation.IPv4InterfaceStatistics
  {
    // 0x04000CFD
    System.Net.NetworkInformation.Win32_MIB_IFROW info;
    // 0x06001163  slot 65535  RVA 0x027F833C
    public void .ctor(System.Net.NetworkInformation.Win32_MIB_IFROW info);
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002D2
  internal sealed struct ifa_ifu
  {
    // 0x04000CFE
    System.IntPtr ifu_broadaddr;
    // 0x04000CFF
    System.IntPtr ifu_dstaddr;
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002D3
  internal sealed struct ifaddrs
  {
    // 0x04000D00
    System.IntPtr ifa_next;
    // 0x04000D01
    string ifa_name;
    // 0x04000D02
    uint ifa_flags;
    // 0x04000D03
    System.IntPtr ifa_addr;
    // 0x04000D04
    System.IntPtr ifa_netmask;
    // 0x04000D05
    System.Net.NetworkInformation.ifa_ifu ifa_ifu;
    // 0x04000D06
    System.IntPtr ifa_data;
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002D4
  internal sealed struct sockaddr_in
  {
    // 0x04000D07
    ushort sin_family;
    // 0x04000D08
    ushort sin_port;
    // 0x04000D09
    uint sin_addr;
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002D5
  internal sealed struct sockaddr_in6
  {
    // 0x04000D0A
    ushort sin6_family;
    // 0x04000D0B
    ushort sin6_port;
    // 0x04000D0C
    uint sin6_flowinfo;
    // 0x04000D0D
    System.Net.NetworkInformation.in6_addr sin6_addr;
    // 0x04000D0E
    uint sin6_scope_id;
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002D6
  internal sealed struct in6_addr
  {
    // 0x04000D0F
    byte[] u6_addr8;
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002D7
  internal sealed struct sockaddr_ll
  {
    // 0x04000D10
    ushort sll_family;
    // 0x04000D11
    ushort sll_protocol;
    // 0x04000D12
    int sll_ifindex;
    // 0x04000D13
    ushort sll_hatype;
    // 0x04000D14
    byte sll_pkttype;
    // 0x04000D15
    byte sll_halen;
    // 0x04000D16
    byte[] sll_addr;
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002D8
  internal sealed enum LinuxArpHardware
  {
    // 0x04000D17
    int value__;
    // 0x04000D18
    System.Net.NetworkInformation.LinuxArpHardware ETHER;
    // 0x04000D19
    System.Net.NetworkInformation.LinuxArpHardware EETHER;
    // 0x04000D1A
    System.Net.NetworkInformation.LinuxArpHardware PRONET;
    // 0x04000D1B
    System.Net.NetworkInformation.LinuxArpHardware ATM;
    // 0x04000D1C
    System.Net.NetworkInformation.LinuxArpHardware SLIP;
    // 0x04000D1D
    System.Net.NetworkInformation.LinuxArpHardware CSLIP;
    // 0x04000D1E
    System.Net.NetworkInformation.LinuxArpHardware SLIP6;
    // 0x04000D1F
    System.Net.NetworkInformation.LinuxArpHardware CSLIP6;
    // 0x04000D20
    System.Net.NetworkInformation.LinuxArpHardware PPP;
    // 0x04000D21
    System.Net.NetworkInformation.LinuxArpHardware LOOPBACK;
    // 0x04000D22
    System.Net.NetworkInformation.LinuxArpHardware FDDI;
    // 0x04000D23
    System.Net.NetworkInformation.LinuxArpHardware TUNNEL;
    // 0x04000D24
    System.Net.NetworkInformation.LinuxArpHardware TUNNEL6;
    // 0x04000D25
    System.Net.NetworkInformation.LinuxArpHardware SIT;
    // 0x04000D26
    System.Net.NetworkInformation.LinuxArpHardware IPDDP;
    // 0x04000D27
    System.Net.NetworkInformation.LinuxArpHardware IPGRE;
    // 0x04000D28
    System.Net.NetworkInformation.LinuxArpHardware IP6GRE;
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002D9
  internal sealed enum MacOsArpHardware
  {
    // 0x04000D29
    int value__;
    // 0x04000D2A
    System.Net.NetworkInformation.MacOsArpHardware ETHER;
    // 0x04000D2B
    System.Net.NetworkInformation.MacOsArpHardware ATM;
    // 0x04000D2C
    System.Net.NetworkInformation.MacOsArpHardware SLIP;
    // 0x04000D2D
    System.Net.NetworkInformation.MacOsArpHardware PPP;
    // 0x04000D2E
    System.Net.NetworkInformation.MacOsArpHardware LOOPBACK;
    // 0x04000D2F
    System.Net.NetworkInformation.MacOsArpHardware FDDI;
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002DA
  internal sealed interface SystemNetworkInterface
  {
    // 0x04000D30
    System.Net.NetworkInformation.NetworkInterfaceFactory nif;
    // 0x06001164  slot 65535  RVA 0x02FD63D4
    public static System.Net.NetworkInformation.NetworkInterface[] GetNetworkInterfaces();
    // 0x06001165  slot 65535  RVA 0x02FD64D8
    private static void .cctor();
  }
}

  // token 0x020002DC
  internal interface UnixNetworkInterfaceAPI : System.Net.NetworkInformation.NetworkInterfaceFactory
  {
    // 0x06001169  slot 65535  RVA 0x021A46D8
    protected static int getifaddrs(System.IntPtr ifap);
    // 0x0600116A  slot 65535  RVA 0x021A4654
    protected static void freeifaddrs(System.IntPtr ifap);
    // 0x0600116B  slot 65535  RVA 0x021A5278
    protected void .ctor();
  }

  // token 0x020002DD
  private class MacOsNetworkInterfaceAPI : UnixNetworkInterfaceAPI
  {
    // 0x0600116C  slot 4  RVA 0x021A5280
    public virtual System.Net.NetworkInformation.NetworkInterface[] GetAllNetworkInterfaces();
    // 0x0600116D  slot 65535  RVA 0x021A5CFC
    public void .ctor();
  }

  // token 0x020002DE
  private class LinuxNetworkInterfaceAPI : UnixNetworkInterfaceAPI
  {
    // 0x0600116E  slot 65535  RVA 0x021A4650
    private static void FreeInterfaceAddresses(System.IntPtr ifap);
    // 0x0600116F  slot 65535  RVA 0x021A46D4
    private static int GetInterfaceAddresses(System.IntPtr ifap);
    // 0x06001170  slot 4  RVA 0x021A4758
    public virtual System.Net.NetworkInformation.NetworkInterface[] GetAllNetworkInterfaces();
    // 0x06001171  slot 65535  RVA 0x021A5270
    public void .ctor();
  }

  // token 0x020002DF
  private class Win32NetworkInterfaceAPI : System.Net.NetworkInformation.NetworkInterfaceFactory
  {
    // 0x06001172  slot 65535  RVA 0x021A5D04
    private static int GetAdaptersAddresses(uint family, uint flags, System.IntPtr reserved, System.IntPtr info, int size);
    // 0x06001173  slot 65535  RVA 0x021A5DC0
    private static System.Net.NetworkInformation.Win32_IP_ADAPTER_ADDRESSES[] GetAdaptersAddresses();
    // 0x06001174  slot 4  RVA 0x021A60C0
    public virtual System.Net.NetworkInformation.NetworkInterface[] GetAllNetworkInterfaces();
    // 0x06001175  slot 65535  RVA 0x021A620C
    public void .ctor();
  }

namespace System.Net.NetworkInformation
{
  // token 0x020002DB
  internal interface NetworkInterfaceFactory
  {
    // 0x06001166  slot 4  no body
    public virtual System.Net.NetworkInformation.NetworkInterface[] GetAllNetworkInterfaces();
    // 0x06001167  slot 65535  RVA 0x03039CBC
    public static System.Net.NetworkInformation.NetworkInterfaceFactory Create();
    // 0x06001168  slot 65535  RVA 0x03039E0C
    protected void .ctor();
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002E0
  internal interface UnixNetworkInterface : System.Net.NetworkInformation.NetworkInterface
  {
    // 0x04000D31
    System.Net.NetworkInformation.IPInterfaceProperties ipproperties;
    // 0x04000D32
    string name;
    // 0x04000D33
    System.Collections.Generic.List<System.Net.IPAddress> addresses;
    // 0x04000D34
    byte[] macAddress;
    // 0x04000D35
    System.Net.NetworkInformation.NetworkInterfaceType type;
    // 0x06001176  slot 65535  RVA 0x045BCED8
    internal void .ctor(string name);
    // 0x06001177  slot 65535  RVA 0x045BCF64
    internal void AddAddress(System.Net.IPAddress address);
    // 0x06001178  slot 65535  RVA 0x045BCFC8
    internal void SetLinkLayerInfo(int index, byte[] macAddress, System.Net.NetworkInformation.NetworkInterfaceType type);
    // 0x06001179  slot 6  RVA 0x045BCFD4
    public virtual System.Net.NetworkInformation.NetworkInterfaceType get_NetworkInterfaceType();
    // 0x1700039B
    public T NetworkInterfaceType { get; set; }
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002E1
  internal sealed class LinuxNetworkInterface : System.Net.NetworkInformation.UnixNetworkInterface
  {
    // 0x04000D36
    string iface_path;
    // 0x04000D37
    string iface_operstate_path;
    // 0x04000D38
    string iface_flags_path;
    // 0x0600117A  slot 65535  RVA 0x030267B0
    internal string get_IfacePath();
    // 0x0600117B  slot 65535  RVA 0x030267B8
    internal void .ctor(string name);
    // 0x0600117C  slot 4  RVA 0x03026890
    public virtual System.Net.NetworkInformation.IPInterfaceProperties GetIPProperties();
    // 0x0600117D  slot 5  RVA 0x03026908
    public virtual System.Net.NetworkInformation.OperationalStatus get_OperationalStatus();
    // 0x0600117E  slot 65535  RVA 0x03026BC8
    internal static string ReadLine(string path);
    // 0x1700039C
    public T IfacePath { get; set; }
    // 0x1700039D
    public T OperationalStatus { get; set; }
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002E2
  internal sealed class MacOsNetworkInterface : System.Net.NetworkInformation.UnixNetworkInterface
  {
    // 0x04000D39
    uint _ifa_flags;
    // 0x0600117F  slot 65535  RVA 0x0302A070
    internal void .ctor(string name, uint ifa_flags);
    // 0x06001180  slot 4  RVA 0x0302A09C
    public virtual System.Net.NetworkInformation.IPInterfaceProperties GetIPProperties();
    // 0x06001181  slot 5  RVA 0x0302A114
    public virtual System.Net.NetworkInformation.OperationalStatus get_OperationalStatus();
    // 0x1700039E
    public T OperationalStatus { get; set; }
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002E3
  internal class Win32NetworkInterface2 : System.Net.NetworkInformation.NetworkInterface
  {
    // 0x04000D3A
    System.Net.NetworkInformation.Win32_IP_ADAPTER_ADDRESSES addr;
    // 0x04000D3B
    System.Net.NetworkInformation.Win32_MIB_IFROW mib4;
    // 0x04000D3C
    System.Net.NetworkInformation.Win32_MIB_IFROW mib6;
    // 0x04000D3D
    System.Net.NetworkInformation.Win32IPv4InterfaceStatistics ip4stats;
    // 0x04000D3E
    System.Net.NetworkInformation.IPInterfaceProperties ip_if_props;
    // 0x06001182  slot 65535  RVA 0x027F840C
    private static int GetIfEntry(System.Net.NetworkInformation.Win32_MIB_IFROW row);
    // 0x06001183  slot 65535  RVA 0x027F84E8
    internal void .ctor(System.Net.NetworkInformation.Win32_IP_ADAPTER_ADDRESSES addr);
    // 0x06001184  slot 4  RVA 0x027F8688
    public virtual System.Net.NetworkInformation.IPInterfaceProperties GetIPProperties();
    // 0x06001185  slot 6  RVA 0x027F8690
    public virtual System.Net.NetworkInformation.NetworkInterfaceType get_NetworkInterfaceType();
    // 0x06001186  slot 5  RVA 0x027F8698
    public virtual System.Net.NetworkInformation.OperationalStatus get_OperationalStatus();
    // 0x1700039F
    public T NetworkInterfaceType { get; set; }
    // 0x170003A0
    public T OperationalStatus { get; set; }
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002E4
  internal class Win32UnicastIPAddressInformation : System.Net.NetworkInformation.UnicastIPAddressInformation
  {
    // 0x04000D3F
    System.Net.NetworkInformation.Win32_IP_ADAPTER_UNICAST_ADDRESS info;
    // 0x04000D40
    System.Net.IPAddress ipv4Mask;
    // 0x06001187  slot 65535  RVA 0x027F82D8
    public void .ctor(System.Net.NetworkInformation.Win32_IP_ADAPTER_UNICAST_ADDRESS info);
    // 0x06001188  slot 4  RVA 0x027F8930
    public virtual System.Net.IPAddress get_Address();
    // 0x06001189  slot 65535  RVA 0x027F883C
    private static System.Net.IPAddress PrefixLengthToSubnetMask(byte prefixLength, System.Net.Sockets.AddressFamily family);
    // 0x170003A1
    public T Address { get; set; }
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002E5
  internal class LinuxUnicastIPAddressInformation : System.Net.NetworkInformation.UnicastIPAddressInformation
  {
    // 0x04000D41
    System.Net.IPAddress address;
    // 0x0600118A  slot 65535  RVA 0x03026E00
    public void .ctor(System.Net.IPAddress address);
    // 0x0600118B  slot 4  RVA 0x03026E2C
    public virtual System.Net.IPAddress get_Address();
    // 0x170003A2
    public T Address { get; set; }
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002E6
  internal class Win32NetworkInterface
  {
    // 0x04000D42
    System.Net.NetworkInformation.Win32_FIXED_INFO fixedInfo;
    // 0x04000D43
    bool initialized;
    // 0x0600118C  slot 65535  RVA 0x027F8374
    private static int GetNetworkParams(System.IntPtr ptr, int size);
    // 0x0600118D  slot 65535  RVA 0x027F7E8C
    public static System.Net.NetworkInformation.Win32_FIXED_INFO get_FixedInfo();
    // 0x170003A3
    public T FixedInfo { get; set; }
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002E7
  internal sealed struct Win32_FIXED_INFO
  {
    // 0x04000D44
    string HostName;
    // 0x04000D45
    string DomainName;
    // 0x04000D46
    System.IntPtr CurrentDnsServer;
    // 0x04000D47
    System.Net.NetworkInformation.Win32_IP_ADDR_STRING DnsServerList;
    // 0x04000D48
    System.Net.NetworkInformation.NetBiosNodeType NodeType;
    // 0x04000D49
    string ScopeId;
    // 0x04000D4A
    uint EnableRouting;
    // 0x04000D4B
    uint EnableProxy;
    // 0x04000D4C
    uint EnableDns;
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002E8
  internal sealed struct AlignmentUnion
  {
    // 0x04000D4D
    ulong Alignment;
    // 0x04000D4E
    int Length;
    // 0x04000D4F
    int IfIndex;
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002E9
  internal sealed struct Win32_IP_ADAPTER_ADDRESSES
  {
    // 0x04000D50
    System.Net.NetworkInformation.AlignmentUnion Alignment;
    // 0x04000D51
    System.IntPtr Next;
    // 0x04000D52
    string AdapterName;
    // 0x04000D53
    System.IntPtr FirstUnicastAddress;
    // 0x04000D54
    System.IntPtr FirstAnycastAddress;
    // 0x04000D55
    System.IntPtr FirstMulticastAddress;
    // 0x04000D56
    System.IntPtr FirstDnsServerAddress;
    // 0x04000D57
    string DnsSuffix;
    // 0x04000D58
    string Description;
    // 0x04000D59
    string FriendlyName;
    // 0x04000D5A
    byte[] PhysicalAddress;
    // 0x04000D5B
    uint PhysicalAddressLength;
    // 0x04000D5C
    uint Flags;
    // 0x04000D5D
    uint Mtu;
    // 0x04000D5E
    System.Net.NetworkInformation.NetworkInterfaceType IfType;
    // 0x04000D5F
    System.Net.NetworkInformation.OperationalStatus OperStatus;
    // 0x04000D60
    int Ipv6IfIndex;
    // 0x04000D61
    uint[] ZoneIndices;
    // 0x04000D62
    System.IntPtr FirstPrefix;
    // 0x04000D63
    ulong TransmitLinkSpeed;
    // 0x04000D64
    ulong ReceiveLinkSpeed;
    // 0x04000D65
    System.IntPtr FirstWinsServerAddress;
    // 0x04000D66
    System.IntPtr FirstGatewayAddress;
    // 0x04000D67
    uint Ipv4Metric;
    // 0x04000D68
    uint Ipv6Metric;
    // 0x04000D69
    ulong Luid;
    // 0x04000D6A
    System.Net.NetworkInformation.Win32_SOCKET_ADDRESS Dhcpv4Server;
    // 0x04000D6B
    uint CompartmentId;
    // 0x04000D6C
    ulong NetworkGuid;
    // 0x04000D6D
    int ConnectionType;
    // 0x04000D6E
    int TunnelType;
    // 0x04000D6F
    System.Net.NetworkInformation.Win32_SOCKET_ADDRESS Dhcpv6Server;
    // 0x04000D70
    byte[] Dhcpv6ClientDuid;
    // 0x04000D71
    ulong Dhcpv6ClientDuidLength;
    // 0x04000D72
    ulong Dhcpv6Iaid;
    // 0x04000D73
    System.IntPtr FirstDnsSuffix;
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002EA
  internal sealed struct Win32_MIB_IFROW
  {
    // 0x04000D74
    char[] Name;
    // 0x04000D75
    int Index;
    // 0x04000D76
    System.Net.NetworkInformation.NetworkInterfaceType Type;
    // 0x04000D77
    int Mtu;
    // 0x04000D78
    uint Speed;
    // 0x04000D79
    int PhysAddrLen;
    // 0x04000D7A
    byte[] PhysAddr;
    // 0x04000D7B
    uint AdminStatus;
    // 0x04000D7C
    uint OperStatus;
    // 0x04000D7D
    uint LastChange;
    // 0x04000D7E
    int InOctets;
    // 0x04000D7F
    int InUcastPkts;
    // 0x04000D80
    int InNUcastPkts;
    // 0x04000D81
    int InDiscards;
    // 0x04000D82
    int InErrors;
    // 0x04000D83
    int InUnknownProtos;
    // 0x04000D84
    int OutOctets;
    // 0x04000D85
    int OutUcastPkts;
    // 0x04000D86
    int OutNUcastPkts;
    // 0x04000D87
    int OutDiscards;
    // 0x04000D88
    int OutErrors;
    // 0x04000D89
    int OutQLen;
    // 0x04000D8A
    int DescrLen;
    // 0x04000D8B
    byte[] Descr;
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002EB
  internal sealed struct Win32_IP_ADDR_STRING
  {
    // 0x04000D8C
    System.IntPtr Next;
    // 0x04000D8D
    string IpAddress;
    // 0x04000D8E
    string IpMask;
    // 0x04000D8F
    uint Context;
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002EC
  internal sealed struct Win32LengthFlagsUnion
  {
    // 0x04000D90
    uint Length;
    // 0x04000D91
    uint Flags;
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002ED
  internal sealed struct Win32_IP_ADAPTER_UNICAST_ADDRESS
  {
    // 0x04000D92
    System.Net.NetworkInformation.Win32LengthFlagsUnion LengthFlags;
    // 0x04000D93
    System.IntPtr Next;
    // 0x04000D94
    System.Net.NetworkInformation.Win32_SOCKET_ADDRESS Address;
    // 0x04000D95
    System.Net.NetworkInformation.PrefixOrigin PrefixOrigin;
    // 0x04000D96
    System.Net.NetworkInformation.SuffixOrigin SuffixOrigin;
    // 0x04000D97
    System.Net.NetworkInformation.DuplicateAddressDetectionState DadState;
    // 0x04000D98
    uint ValidLifetime;
    // 0x04000D99
    uint PreferredLifetime;
    // 0x04000D9A
    uint LeaseLifetime;
    // 0x04000D9B
    byte OnLinkPrefixLength;
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002EE
  internal sealed struct Win32_SOCKADDR
  {
    // 0x04000D9C
    ushort AddressFamily;
    // 0x04000D9D
    byte[] AddressData;
  }
}

namespace System.Net.NetworkInformation
{
  // token 0x020002EF
  internal sealed struct Win32_SOCKET_ADDRESS
  {
    // 0x04000D9E
    System.IntPtr Sockaddr;
    // 0x04000D9F
    int SockaddrLength;
    // 0x0600118E  slot 65535  RVA 0x027F86A0
    public System.Net.IPAddress GetIPAddress();
  }
}

namespace System.Net.NetworkInformation.MacOsStructs
{
  // token 0x020002F0
  internal sealed struct ifaddrs
  {
    // 0x04000DA0
    System.IntPtr ifa_next;
    // 0x04000DA1
    string ifa_name;
    // 0x04000DA2
    uint ifa_flags;
    // 0x04000DA3
    System.IntPtr ifa_addr;
    // 0x04000DA4
    System.IntPtr ifa_netmask;
    // 0x04000DA5
    System.IntPtr ifa_dstaddr;
    // 0x04000DA6
    System.IntPtr ifa_data;
  }
}

namespace System.Net.NetworkInformation.MacOsStructs
{
  // token 0x020002F1
  internal sealed struct sockaddr
  {
    // 0x04000DA7
    byte sa_len;
    // 0x04000DA8
    byte sa_family;
  }
}

namespace System.Net.NetworkInformation.MacOsStructs
{
  // token 0x020002F2
  internal sealed struct sockaddr_in
  {
    // 0x04000DA9
    byte sin_len;
    // 0x04000DAA
    byte sin_family;
    // 0x04000DAB
    ushort sin_port;
    // 0x04000DAC
    uint sin_addr;
  }
}

namespace System.Net.NetworkInformation.MacOsStructs
{
  // token 0x020002F3
  internal sealed struct in6_addr
  {
    // 0x04000DAD
    byte[] u6_addr8;
  }
}

namespace System.Net.NetworkInformation.MacOsStructs
{
  // token 0x020002F4
  internal sealed struct sockaddr_in6
  {
    // 0x04000DAE
    byte sin6_len;
    // 0x04000DAF
    byte sin6_family;
    // 0x04000DB0
    ushort sin6_port;
    // 0x04000DB1
    uint sin6_flowinfo;
    // 0x04000DB2
    System.Net.NetworkInformation.MacOsStructs.in6_addr sin6_addr;
    // 0x04000DB3
    uint sin6_scope_id;
  }
}

namespace System.Net.NetworkInformation.MacOsStructs
{
  // token 0x020002F5
  internal sealed struct sockaddr_dl
  {
    // 0x04000DB4
    byte sdl_len;
    // 0x04000DB5
    byte sdl_family;
    // 0x04000DB6
    ushort sdl_index;
    // 0x04000DB7
    byte sdl_type;
    // 0x04000DB8
    byte sdl_nlen;
    // 0x04000DB9
    byte sdl_alen;
    // 0x04000DBA
    byte sdl_slen;
    // 0x04000DBB
    byte[] sdl_data;
    // 0x0600118F  slot 65535  RVA 0x02198334
    internal void Read(System.IntPtr ptr);
  }
}

namespace System.Net.Configuration
{
  // token 0x020002F6
  internal sealed class DefaultProxySectionInternal
  {
    // 0x04000DBC
    System.Net.IWebProxy webProxy;
    // 0x04000DBD
    object classSyncObject;
    // 0x06001190  slot 65535  RVA 0x032A68B8
    private static System.Net.IWebProxy GetDefaultProxy_UsingOldMonoCode();
    // 0x06001191  slot 65535  RVA 0x032A68C0
    private static System.Net.IWebProxy GetSystemWebProxy();
    // 0x06001192  slot 65535  RVA 0x032A68C8
    internal static object get_ClassSyncObject();
    // 0x06001193  slot 65535  RVA 0x032A6964
    internal static System.Net.Configuration.DefaultProxySectionInternal GetSection();
    // 0x06001194  slot 65535  RVA 0x032A6A84
    internal System.Net.IWebProxy get_WebProxy();
    // 0x06001195  slot 65535  RVA 0x032A6A7C
    public void .ctor();
    // 0x170003A4
    public T ClassSyncObject { get; set; }
    // 0x170003A5
    public T WebProxy { get; set; }
  }
}

namespace System.Net.Configuration
{
  // token 0x020002F7
  public sealed enum UnicodeDecodingConformance
  {
    // 0x04000DBE
    int value__;
    // 0x04000DBF
    System.Net.Configuration.UnicodeDecodingConformance Auto;
    // 0x04000DC0
    System.Net.Configuration.UnicodeDecodingConformance Strict;
    // 0x04000DC1
    System.Net.Configuration.UnicodeDecodingConformance Compat;
    // 0x04000DC2
    System.Net.Configuration.UnicodeDecodingConformance Loose;
  }
}

namespace System.Net.Configuration
{
  // token 0x020002F8
  public sealed enum UnicodeEncodingConformance
  {
    // 0x04000DC3
    int value__;
    // 0x04000DC4
    System.Net.Configuration.UnicodeEncodingConformance Auto;
    // 0x04000DC5
    System.Net.Configuration.UnicodeEncodingConformance Strict;
    // 0x04000DC6
    System.Net.Configuration.UnicodeEncodingConformance Compat;
  }
}

namespace System.Net.Configuration
{
  // token 0x020002F9
  internal sealed class SettingsSectionInternal
  {
    // 0x04000DC7
    System.Net.Configuration.SettingsSectionInternal instance;
    // 0x04000DC8
    bool HttpListenerUnescapeRequestUrl;
    // 0x04000DC9
    System.Net.Sockets.IPProtectionLevel IPProtectionLevel;
    // 0x06001196  slot 65535  RVA 0x02FC9EDC
    internal static System.Net.Configuration.SettingsSectionInternal get_Section();
    // 0x06001197  slot 65535  RVA 0x02FC9F40
    internal bool get_Ipv6Enabled();
    // 0x06001198  slot 65535  RVA 0x02FC9F48
    public void .ctor();
    // 0x06001199  slot 65535  RVA 0x02FC9F60
    private static void .cctor();
    // 0x170003A6
    public T Section { get; set; }
    // 0x170003A7
    public T Ipv6Enabled { get; set; }
  }
}

namespace System.Net.Cache
{
  // token 0x020002FA
  internal interface RequestCache
  {
    // 0x04000DCA
    char[] LineSplits;
    // 0x0600119A  slot 65535  RVA 0x02FC3760
    private static void .cctor();
  }
}

namespace System.Net.Cache
{
  // token 0x020002FB
  internal class RequestCacheValidator
  {
    // 0x0600119B  slot 65535  RVA 0x02FC3860
    public object CreateValidator();
  }
}

namespace System.Net.Cache
{
  // token 0x020002FC
  internal class RequestCacheBinding
  {
    // 0x04000DCB
    System.Net.Cache.RequestCache m_RequestCache;
    // 0x04000DCC
    System.Net.Cache.RequestCacheValidator m_CacheValidator;
    // 0x0600119C  slot 65535  RVA 0x02FC3800
    internal System.Net.Cache.RequestCache get_Cache();
    // 0x0600119D  slot 65535  RVA 0x02FC3808
    internal System.Net.Cache.RequestCacheValidator get_Validator();
    // 0x170003A8
    public T Cache { get; set; }
    // 0x170003A9
    public T Validator { get; set; }
  }
}

namespace System.Net.Cache
{
  // token 0x020002FD
  public sealed enum RequestCacheLevel
  {
    // 0x04000DCD
    int value__;
    // 0x04000DCE
    System.Net.Cache.RequestCacheLevel Default;
    // 0x04000DCF
    System.Net.Cache.RequestCacheLevel BypassCache;
    // 0x04000DD0
    System.Net.Cache.RequestCacheLevel CacheOnly;
    // 0x04000DD1
    System.Net.Cache.RequestCacheLevel CacheIfAvailable;
    // 0x04000DD2
    System.Net.Cache.RequestCacheLevel Revalidate;
    // 0x04000DD3
    System.Net.Cache.RequestCacheLevel Reload;
    // 0x04000DD4
    System.Net.Cache.RequestCacheLevel NoCacheNoStore;
  }
}

namespace System.Net.Cache
{
  // token 0x020002FE
  public class RequestCachePolicy
  {
    // 0x04000DD5
    System.Net.Cache.RequestCacheLevel m_Level;
    // 0x0600119E  slot 65535  RVA 0x02FC3810
    public System.Net.Cache.RequestCacheLevel get_Level();
    // 0x170003AA
    public T Level { get; set; }
  }
}

namespace System.Net.Cache
{
  // token 0x020002FF
  internal class RequestCacheProtocol
  {
    // 0x0600119F  slot 65535  RVA 0x02FC3818
    public void .ctor(object arg1, object arg2);
  }
}

  // token 0x02000301
  private sealed class Utf8MessageState
  {
    // 0x04000DF3
    bool SequenceInProgress;
    // 0x04000DF4
    int AdditionalBytesExpected;
    // 0x04000DF5
    int ExpectedValueMin;
    // 0x04000DF6
    int CurrentDecodeBits;
    // 0x060011C4  slot 65535  RVA 0x021A1F10
    public void .ctor();
  }

  // token 0x02000302
  private sealed enum MessageOpcode
  {
    // 0x04000DF7
    byte value__;
    // 0x04000DF8
    MessageOpcode Continuation;
    // 0x04000DF9
    MessageOpcode Text;
    // 0x04000DFA
    MessageOpcode Binary;
    // 0x04000DFB
    MessageOpcode Close;
    // 0x04000DFC
    MessageOpcode Ping;
    // 0x04000DFD
    MessageOpcode Pong;
  }

  // token 0x02000303
  private sealed struct MessageHeader
  {
    // 0x04000DFE
    MessageOpcode Opcode;
    // 0x04000DFF
    bool Fin;
    // 0x04000E00
    long PayloadLength;
    // 0x04000E01
    int Mask;
  }

  // token 0x02000304
  private sealed class <>c
  {
    // 0x04000E02
    <>c <>9;
    // 0x04000E03
    System.Action<object> <>9__37_0;
    // 0x04000E04
    System.Threading.TimerCallback <>9__37_1;
    // 0x04000E05
    System.Action<System.Threading.Tasks.Task, object> <>9__54_0;
    // 0x04000E06
    System.Action<object> <>9__55_0;
    // 0x04000E07
    System.Action<System.Threading.Tasks.Task> <>9__57_0;
    // 0x04000E08
    System.Action<object> <>9__60_0;
    // 0x060011C5  slot 65535  RVA 0x0219EC2C
    private static void .cctor();
    // 0x060011C6  slot 65535  RVA 0x0219EC8C
    public void .ctor();
    // 0x060011C7  slot 65535  RVA 0x0219EC94
    internal void <.ctor>b__37_0(object s);
    // 0x060011C8  slot 65535  RVA 0x0219EDBC
    internal void <.ctor>b__37_1(object s);
    // 0x060011C9  slot 65535  RVA 0x0219EE24
    internal void <SendFrameLockAcquiredNonCancelableAsync>b__54_0(System.Threading.Tasks.Task t, object s);
    // 0x060011CA  slot 65535  RVA 0x0219EFE8
    internal void <SendFrameFallbackAsync>b__55_0(object s);
    // 0x060011CB  slot 65535  RVA 0x0219F060
    internal void <SendKeepAliveFrameAsync>b__57_0(System.Threading.Tasks.Task p);
    // 0x060011CC  slot 65535  RVA 0x0219F07C
    internal void <ReceiveAsyncPrivate>b__60_0(object s);
  }

  // token 0x02000305
  private sealed struct <SendFrameFallbackAsync>d__55
  {
    // 0x04000E09
    int <>1__state;
    // 0x04000E0A
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder <>t__builder;
    // 0x04000E0B
    System.Net.WebSockets.ManagedWebSocket <>4__this;
    // 0x04000E0C
    MessageOpcode opcode;
    // 0x04000E0D
    bool endOfMessage;
    // 0x04000E0E
    System.ArraySegment<byte> payloadBuffer;
    // 0x04000E0F
    System.Threading.CancellationToken cancellationToken;
    // 0x04000E10
    ConfiguredTaskAwaiter <>u__1;
    // 0x04000E11
    System.Threading.CancellationTokenRegistration <>7__wrap1;
    // 0x060011CD  slot 4  RVA 0x021A1844
    private virtual sealed void MoveNext();
    // 0x060011CE  slot 5  RVA 0x021A1F04
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x02000306
  private sealed struct <ReceiveAsyncPrivate>d__60
  {
    // 0x04000E12
    int <>1__state;
    // 0x04000E13
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Net.WebSockets.WebSocketReceiveResult> <>t__builder;
    // 0x04000E14
    System.Threading.CancellationToken cancellationToken;
    // 0x04000E15
    System.Net.WebSockets.ManagedWebSocket <>4__this;
    // 0x04000E16
    MessageHeader <header>5__1;
    // 0x04000E17
    System.ArraySegment<byte> payloadBuffer;
    // 0x04000E18
    int <bytesToRead>5__2;
    // 0x04000E19
    int <bytesToCopy>5__3;
    // 0x04000E1A
    System.Threading.CancellationTokenRegistration <registration>5__4;
    // 0x04000E1B
    ConfiguredTaskAwaiter <>u__1;
    // 0x04000E1C
    ConfiguredTaskAwaiter<System.Net.WebSockets.WebSocketReceiveResult> <>u__2;
    // 0x060011CF  slot 4  RVA 0x021A0238
    private virtual sealed void MoveNext();
    // 0x060011D0  slot 5  RVA 0x021A10CC
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x02000307
  private sealed struct <HandleReceivedCloseAsync>d__61
  {
    // 0x04000E1D
    int <>1__state;
    // 0x04000E1E
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Net.WebSockets.WebSocketReceiveResult> <>t__builder;
    // 0x04000E1F
    System.Net.WebSockets.ManagedWebSocket <>4__this;
    // 0x04000E20
    MessageHeader header;
    // 0x04000E21
    System.Threading.CancellationToken cancellationToken;
    // 0x04000E22
    System.Net.WebSockets.WebSocketCloseStatus <closeStatus>5__1;
    // 0x04000E23
    string <closeStatusDescription>5__2;
    // 0x04000E24
    ConfiguredTaskAwaiter <>u__1;
    // 0x060011D1  slot 4  RVA 0x0219F63C
    private virtual sealed void MoveNext();
    // 0x060011D2  slot 5  RVA 0x0219FE70
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x02000308
  private sealed struct <HandleReceivedPingPongAsync>d__62
  {
    // 0x04000E25
    int <>1__state;
    // 0x04000E26
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder <>t__builder;
    // 0x04000E27
    MessageHeader header;
    // 0x04000E28
    System.Net.WebSockets.ManagedWebSocket <>4__this;
    // 0x04000E29
    System.Threading.CancellationToken cancellationToken;
    // 0x04000E2A
    ConfiguredTaskAwaiter <>u__1;
    // 0x060011D3  slot 4  RVA 0x0219FECC
    private virtual sealed void MoveNext();
    // 0x060011D4  slot 5  RVA 0x021A022C
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x02000309
  private sealed struct <CloseWithReceiveErrorAndThrowAsync>d__64
  {
    // 0x04000E2B
    int <>1__state;
    // 0x04000E2C
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder <>t__builder;
    // 0x04000E2D
    System.Net.WebSockets.ManagedWebSocket <>4__this;
    // 0x04000E2E
    System.Net.WebSockets.WebSocketCloseStatus closeStatus;
    // 0x04000E2F
    System.Threading.CancellationToken cancellationToken;
    // 0x04000E30
    System.Net.WebSockets.WebSocketError error;
    // 0x04000E31
    System.Exception innerException;
    // 0x04000E32
    ConfiguredTaskAwaiter <>u__1;
    // 0x060011D5  slot 4  RVA 0x0219F0F4
    private virtual sealed void MoveNext();
    // 0x060011D6  slot 5  RVA 0x0219F300
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x0200030A
  private sealed struct <SendCloseFrameAsync>d__67
  {
    // 0x04000E33
    int <>1__state;
    // 0x04000E34
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder <>t__builder;
    // 0x04000E35
    string closeStatusDescription;
    // 0x04000E36
    System.Net.WebSockets.WebSocketCloseStatus closeStatus;
    // 0x04000E37
    System.Net.WebSockets.ManagedWebSocket <>4__this;
    // 0x04000E38
    System.Threading.CancellationToken cancellationToken;
    // 0x04000E39
    byte[] <buffer>5__1;
    // 0x04000E3A
    ConfiguredTaskAwaiter <>u__1;
    // 0x060011D7  slot 4  RVA 0x021A1128
    private virtual sealed void MoveNext();
    // 0x060011D8  slot 5  RVA 0x021A1838
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x0200030B
  private sealed struct <EnsureBufferContainsAsync>d__69
  {
    // 0x04000E3B
    int <>1__state;
    // 0x04000E3C
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder <>t__builder;
    // 0x04000E3D
    System.Net.WebSockets.ManagedWebSocket <>4__this;
    // 0x04000E3E
    int minimumRequiredBytes;
    // 0x04000E3F
    System.Threading.CancellationToken cancellationToken;
    // 0x04000E40
    bool throwOnPrematureClosure;
    // 0x04000E41
    ConfiguredTaskAwaiter<int> <>u__1;
    // 0x060011D9  slot 4  RVA 0x0219F30C
    private virtual sealed void MoveNext();
    // 0x060011DA  slot 5  RVA 0x0219F630
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

namespace System.Net.WebSockets
{
  // token 0x02000300
  internal sealed class ManagedWebSocket : System.Net.WebSockets.WebSocket
  {
    // 0x04000DD6
    System.Security.Cryptography.RandomNumberGenerator s_random;
    // 0x04000DD7
    System.Text.UTF8Encoding s_textEncoding;
    // 0x04000DD8
    System.Net.WebSockets.WebSocketState[] s_validSendStates;
    // 0x04000DD9
    System.Net.WebSockets.WebSocketState[] s_validReceiveStates;
    // 0x04000DDA
    System.Net.WebSockets.WebSocketState[] s_validCloseOutputStates;
    // 0x04000DDB
    System.Net.WebSockets.WebSocketState[] s_validCloseStates;
    // 0x04000DDC
    System.IO.Stream _stream;
    // 0x04000DDD
    bool _isServer;
    // 0x04000DDE
    string _subprotocol;
    // 0x04000DDF
    System.Threading.Timer _keepAliveTimer;
    // 0x04000DE0
    System.Threading.CancellationTokenSource _abortSource;
    // 0x04000DE1
    byte[] _receiveBuffer;
    // 0x04000DE2
    bool _receiveBufferFromPool;
    // 0x04000DE3
    Utf8MessageState _utf8TextState;
    // 0x04000DE4
    System.Threading.SemaphoreSlim _sendFrameAsyncLock;
    // 0x04000DE5
    System.Net.WebSockets.WebSocketState _state;
    // 0x04000DE6
    bool _disposed;
    // 0x04000DE7
    bool _sentCloseFrame;
    // 0x04000DE8
    bool _receivedCloseFrame;
    // 0x04000DE9
    System.Nullable<System.Net.WebSockets.WebSocketCloseStatus> _closeStatus;
    // 0x04000DEA
    string _closeStatusDescription;
    // 0x04000DEB
    MessageHeader _lastReceiveHeader;
    // 0x04000DEC
    int _receiveBufferOffset;
    // 0x04000DED
    int _receiveBufferCount;
    // 0x04000DEE
    int _receivedMaskOffsetOffset;
    // 0x04000DEF
    byte[] _sendBuffer;
    // 0x04000DF0
    bool _lastSendWasFragment;
    // 0x04000DF1
    System.Threading.Tasks.Task _lastSendAsync;
    // 0x04000DF2
    System.Threading.Tasks.Task<System.Net.WebSockets.WebSocketReceiveResult> _lastReceiveAsync;
    // 0x060011A0  slot 65535  RVA 0x0302A128
    public static System.Net.WebSockets.ManagedWebSocket CreateFromConnectedStream(System.IO.Stream stream, bool isServer, string subprotocol, System.TimeSpan keepAliveInterval, int receiveBufferSize, System.Nullable<System.ArraySegment<byte>> receiveBuffer);
    // 0x060011A1  slot 65535  RVA 0x0302A6B8
    private object get_StateUpdateLock();
    // 0x060011A2  slot 65535  RVA 0x0302A6C0
    private object get_ReceiveAsyncLock();
    // 0x060011A3  slot 65535  RVA 0x0302A1DC
    private void .ctor(System.IO.Stream stream, bool isServer, string subprotocol, System.TimeSpan keepAliveInterval, int receiveBufferSize, System.Nullable<System.ArraySegment<byte>> receiveBuffer);
    // 0x060011A4  slot 8  RVA 0x0302A6C8
    public virtual void Dispose();
    // 0x060011A5  slot 65535  RVA 0x0302A78C
    private void DisposeCore();
    // 0x060011A6  slot 5  RVA 0x0302A8DC
    public virtual System.Net.WebSockets.WebSocketState get_State();
    // 0x060011A7  slot 10  RVA 0x0302A8E4
    public virtual System.Threading.Tasks.Task SendAsync(System.ArraySegment<byte> buffer, System.Net.WebSockets.WebSocketMessageType messageType, bool endOfMessage, System.Threading.CancellationToken cancellationToken);
    // 0x060011A8  slot 9  RVA 0x0302ADE8
    public virtual System.Threading.Tasks.Task<System.Net.WebSockets.WebSocketReceiveResult> ReceiveAsync(System.ArraySegment<byte> buffer, System.Threading.CancellationToken cancellationToken);
    // 0x060011A9  slot 7  RVA 0x0302B1FC
    public virtual System.Threading.Tasks.Task CloseOutputAsync(System.Net.WebSockets.WebSocketCloseStatus closeStatus, string statusDescription, System.Threading.CancellationToken cancellationToken);
    // 0x060011AA  slot 6  RVA 0x0302B4C0
    public virtual void Abort();
    // 0x060011AB  slot 65535  RVA 0x0302AD44
    private System.Threading.Tasks.Task SendFrameAsync(MessageOpcode opcode, bool endOfMessage, System.ArraySegment<byte> payloadBuffer, System.Threading.CancellationToken cancellationToken);
    // 0x060011AC  slot 65535  RVA 0x0302B4FC
    private System.Threading.Tasks.Task SendFrameLockAcquiredNonCancelableAsync(MessageOpcode opcode, bool endOfMessage, System.ArraySegment<byte> payloadBuffer);
    // 0x060011AD  slot 65535  RVA 0x0302B9BC
    private System.Threading.Tasks.Task SendFrameFallbackAsync(MessageOpcode opcode, bool endOfMessage, System.ArraySegment<byte> payloadBuffer, System.Threading.CancellationToken cancellationToken);
    // 0x060011AE  slot 65535  RVA 0x0302BB04
    private int WriteFrameToSendBuffer(MessageOpcode opcode, bool endOfMessage, System.ArraySegment<byte> payloadBuffer);
    // 0x060011AF  slot 65535  RVA 0x0302C1EC
    private void SendKeepAliveFrameAsync();
    // 0x060011B0  slot 65535  RVA 0x0302BFAC
    private static int WriteHeader(MessageOpcode opcode, byte[] sendBuffer, System.ArraySegment<byte> payload, bool endOfMessage, bool useMask);
    // 0x060011B1  slot 65535  RVA 0x0302C4B8
    private static void WriteRandomMask(byte[] buffer, int offset);
    // 0x060011B2  slot 65535  RVA 0x0302B0A8
    private System.Threading.Tasks.Task<System.Net.WebSockets.WebSocketReceiveResult> ReceiveAsyncPrivate(System.ArraySegment<byte> payloadBuffer, System.Threading.CancellationToken cancellationToken);
    // 0x060011B3  slot 65535  RVA 0x0302C548
    private System.Threading.Tasks.Task<System.Net.WebSockets.WebSocketReceiveResult> HandleReceivedCloseAsync(MessageHeader header, System.Threading.CancellationToken cancellationToken);
    // 0x060011B4  slot 65535  RVA 0x0302C698
    private System.Threading.Tasks.Task HandleReceivedPingPongAsync(MessageHeader header, System.Threading.CancellationToken cancellationToken);
    // 0x060011B5  slot 65535  RVA 0x0302C7CC
    private static bool IsValidCloseStatus(System.Net.WebSockets.WebSocketCloseStatus closeStatus);
    // 0x060011B6  slot 65535  RVA 0x0302C810
    private System.Threading.Tasks.Task CloseWithReceiveErrorAndThrowAsync(System.Net.WebSockets.WebSocketCloseStatus closeStatus, System.Net.WebSockets.WebSocketError error, System.Threading.CancellationToken cancellationToken, System.Exception innerException);
    // 0x060011B7  slot 65535  RVA 0x0302C950
    private bool TryParseMessageHeaderFromReceiveBuffer(MessageHeader resultHeader);
    // 0x060011B8  slot 65535  RVA 0x0302B390
    private System.Threading.Tasks.Task SendCloseFrameAsync(System.Net.WebSockets.WebSocketCloseStatus closeStatus, string closeStatusDescription, System.Threading.CancellationToken cancellationToken);
    // 0x060011B9  slot 65535  RVA 0x0302CBA0
    private void ConsumeFromBuffer(int count);
    // 0x060011BA  slot 65535  RVA 0x0302CC28
    private System.Threading.Tasks.Task EnsureBufferContainsAsync(int minimumRequiredBytes, System.Threading.CancellationToken cancellationToken, bool throwOnPrematureClosure);
    // 0x060011BB  slot 65535  RVA 0x0302BEAC
    private void AllocateSendBuffer(int minLength);
    // 0x060011BC  slot 65535  RVA 0x0302BDA0
    private void ReleaseSendBuffer();
    // 0x060011BD  slot 65535  RVA 0x0302CBB4
    private static int CombineMaskBytes(byte[] buffer, int maskOffset);
    // 0x060011BE  slot 65535  RVA 0x0302C144
    private static int ApplyMask(byte[] toMask, int toMaskOffset, byte[] mask, int maskOffset, int maskOffsetIndex, long count);
    // 0x060011BF  slot 65535  RVA 0x0302CD5C
    private static int ApplyMask(byte[] toMask, int toMaskOffset, int mask, int maskIndex, long count);
    // 0x060011C0  slot 65535  RVA 0x0302ACAC
    private void ThrowIfOperationInProgress(System.Threading.Tasks.Task operationTask, string methodName);
    // 0x060011C1  slot 65535  RVA 0x0302BCF8
    private static System.Exception CreateOperationCanceledException(System.Exception innerException, System.Threading.CancellationToken cancellationToken);
    // 0x060011C2  slot 65535  RVA 0x0302CE0C
    private static bool TryValidateUtf8(System.ArraySegment<byte> arraySegment, bool endOfMessage, Utf8MessageState state);
    // 0x060011C3  slot 65535  RVA 0x0302D038
    private static void .cctor();
    // 0x170003AB
    public T StateUpdateLock { get; set; }
    // 0x170003AC
    public T ReceiveAsyncLock { get; set; }
    // 0x170003AD
    public T State { get; set; }
  }
}

namespace System.Net.WebSockets
{
  // token 0x0200030C
  internal sealed interface WebSocketValidate
  {
    // 0x060011DB  slot 65535  RVA 0x027F5E30
    internal static void ThrowIfInvalidState(System.Net.WebSockets.WebSocketState currentState, bool isDisposed, System.Net.WebSockets.WebSocketState[] validStates);
    // 0x060011DC  slot 65535  RVA 0x027F4054
    internal static void ValidateSubprotocol(string subProtocol);
    // 0x060011DD  slot 65535  RVA 0x027F5FC0
    internal static void ValidateCloseStatus(System.Net.WebSockets.WebSocketCloseStatus closeStatus, string statusDescription);
    // 0x060011DE  slot 65535  RVA 0x027F615C
    internal static void ValidateArraySegment(System.ArraySegment<byte> arraySegment, string parameterName);
  }
}

  // token 0x0200030E
  private sealed enum InternalState
  {
    // 0x04000E45
    int value__;
    // 0x04000E46
    InternalState Created;
    // 0x04000E47
    InternalState Connecting;
    // 0x04000E48
    InternalState Connected;
    // 0x04000E49
    InternalState Disposed;
  }

  // token 0x0200030F
  private sealed struct <ConnectAsyncCore>d__16
  {
    // 0x04000E4A
    int <>1__state;
    // 0x04000E4B
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder <>t__builder;
    // 0x04000E4C
    System.Net.WebSockets.ClientWebSocket <>4__this;
    // 0x04000E4D
    System.Uri uri;
    // 0x04000E4E
    System.Threading.CancellationToken cancellationToken;
    // 0x04000E4F
    ConfiguredTaskAwaiter <>u__1;
    // 0x060011E9  slot 4  RVA 0x02199FB8
    private virtual sealed void MoveNext();
    // 0x060011EA  slot 5  RVA 0x0219A3A8
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

namespace System.Net.WebSockets
{
  // token 0x0200030D
  public sealed class ClientWebSocket : System.Net.WebSockets.WebSocket
  {
    // 0x04000E42
    System.Net.WebSockets.ClientWebSocketOptions _options;
    // 0x04000E43
    System.Net.WebSockets.WebSocketHandle _innerWebSocket;
    // 0x04000E44
    int _state;
    // 0x060011DF  slot 65535  RVA 0x0390933C
    public void .ctor();
    // 0x060011E0  slot 5  RVA 0x03909578
    public virtual System.Net.WebSockets.WebSocketState get_State();
    // 0x060011E1  slot 65535  RVA 0x03909620
    public System.Threading.Tasks.Task ConnectAsync(System.Uri uri, System.Threading.CancellationToken cancellationToken);
    // 0x060011E2  slot 65535  RVA 0x039098A8
    private System.Threading.Tasks.Task ConnectAsyncCore(System.Uri uri, System.Threading.CancellationToken cancellationToken);
    // 0x060011E3  slot 10  RVA 0x039099CC
    public virtual System.Threading.Tasks.Task SendAsync(System.ArraySegment<byte> buffer, System.Net.WebSockets.WebSocketMessageType messageType, bool endOfMessage, System.Threading.CancellationToken cancellationToken);
    // 0x060011E4  slot 9  RVA 0x03909B08
    public virtual System.Threading.Tasks.Task<System.Net.WebSockets.WebSocketReceiveResult> ReceiveAsync(System.ArraySegment<byte> buffer, System.Threading.CancellationToken cancellationToken);
    // 0x060011E5  slot 7  RVA 0x03909B58
    public virtual System.Threading.Tasks.Task CloseOutputAsync(System.Net.WebSockets.WebSocketCloseStatus closeStatus, string statusDescription, System.Threading.CancellationToken cancellationToken);
    // 0x060011E6  slot 6  RVA 0x03909BA8
    public virtual void Abort();
    // 0x060011E7  slot 8  RVA 0x03909C50
    public virtual void Dispose();
    // 0x060011E8  slot 65535  RVA 0x03909A34
    private void ThrowIfNotConnected();
    // 0x170003AE
    public T State { get; set; }
  }
}

namespace System.Net.WebSockets
{
  // token 0x02000310
  public sealed class ClientWebSocketOptions
  {
    // 0x04000E50
    bool _isReadOnly;
    // 0x04000E51
    System.Collections.Generic.List<string> _requestedSubProtocols;
    // 0x04000E52
    System.Net.WebHeaderCollection _requestHeaders;
    // 0x04000E53
    System.TimeSpan _keepAliveInterval;
    // 0x04000E54
    System.Security.Cryptography.X509Certificates.X509CertificateCollection _clientCertificates;
    // 0x04000E55
    System.Net.CookieContainer _cookies;
    // 0x04000E56
    int _receiveBufferSize;
    // 0x04000E57
    int _sendBufferSize;
    // 0x04000E58
    System.Nullable<System.ArraySegment<byte>> _buffer;
    // 0x060011EB  slot 65535  RVA 0x039094BC
    internal void .ctor();
    // 0x060011EC  slot 65535  RVA 0x03909CF4
    internal System.Net.WebHeaderCollection get_RequestHeaders();
    // 0x060011ED  slot 65535  RVA 0x03909CFC
    internal System.Collections.Generic.List<string> get_RequestedSubProtocols();
    // 0x060011EE  slot 65535  RVA 0x03909D04
    public System.Security.Cryptography.X509Certificates.X509CertificateCollection get_ClientCertificates();
    // 0x060011EF  slot 65535  RVA 0x03909D6C
    public System.Net.CookieContainer get_Cookies();
    // 0x060011F0  slot 65535  RVA 0x03909D74
    public System.TimeSpan get_KeepAliveInterval();
    // 0x060011F1  slot 65535  RVA 0x03909D7C
    internal int get_ReceiveBufferSize();
    // 0x060011F2  slot 65535  RVA 0x03909D84
    internal int get_SendBufferSize();
    // 0x060011F3  slot 65535  RVA 0x03909D8C
    internal System.Nullable<System.ArraySegment<byte>> get_Buffer();
    // 0x060011F4  slot 65535  RVA 0x0390989C
    internal void SetToReadOnly();
    // 0x170003AF
    public T RequestHeaders { get; set; }
    // 0x170003B0
    public T RequestedSubProtocols { get; set; }
    // 0x170003B1
    public T ClientCertificates { get; set; }
    // 0x170003B2
    public T Cookies { get; set; }
    // 0x170003B3
    public T KeepAliveInterval { get; set; }
    // 0x170003B4
    public T ReceiveBufferSize { get; set; }
    // 0x170003B5
    public T SendBufferSize { get; set; }
    // 0x170003B6
    public T Buffer { get; set; }
  }
}

  // token 0x02000312
  private sealed class <>c
  {
    // 0x04000E5E
    <>c <>9;
    // 0x04000E5F
    System.Action<object> <>9__24_0;
    // 0x04000E60
    System.Action<object> <>9__25_0;
    // 0x04000E61
    System.Action<object> <>9__25_1;
    // 0x06001207  slot 65535  RVA 0x02832858
    private static void .cctor();
    // 0x06001208  slot 65535  RVA 0x028328B8
    public void .ctor();
    // 0x06001209  slot 65535  RVA 0x028328C0
    internal void <ConnectAsyncCore>b__24_0(object s);
    // 0x0600120A  slot 65535  RVA 0x02832928
    internal void <ConnectSocketAsync>b__25_0(object s);
    // 0x0600120B  slot 65535  RVA 0x028329B0
    internal void <ConnectSocketAsync>b__25_1(object s);
  }

  // token 0x02000313
  private sealed struct <ConnectAsyncCore>d__24
  {
    // 0x04000E62
    int <>1__state;
    // 0x04000E63
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder <>t__builder;
    // 0x04000E64
    System.Threading.CancellationToken cancellationToken;
    // 0x04000E65
    System.Net.WebSockets.WebSocketHandle <>4__this;
    // 0x04000E66
    System.Uri uri;
    // 0x04000E67
    System.Net.WebSockets.ClientWebSocketOptions options;
    // 0x04000E68
    System.Net.Security.SslStream <sslStream>5__1;
    // 0x04000E69
    System.IO.Stream <stream>5__2;
    // 0x04000E6A
    System.Collections.Generic.KeyValuePair<string, string> <secKeyAndSecWebSocketAccept>5__3;
    // 0x04000E6B
    System.Threading.CancellationTokenRegistration <registration>5__4;
    // 0x04000E6C
    ConfiguredTaskAwaiter<System.Net.Sockets.Socket> <>u__1;
    // 0x04000E6D
    ConfiguredTaskAwaiter <>u__2;
    // 0x04000E6E
    ConfiguredTaskAwaiter<string> <>u__3;
    // 0x0600120C  slot 4  RVA 0x02832A58
    private virtual sealed void MoveNext();
    // 0x0600120D  slot 5  RVA 0x028334C4
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x02000314
  private sealed struct <ConnectSocketAsync>d__25
  {
    // 0x04000E6F
    int <>1__state;
    // 0x04000E70
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder<System.Net.Sockets.Socket> <>t__builder;
    // 0x04000E71
    string host;
    // 0x04000E72
    System.Threading.CancellationToken cancellationToken;
    // 0x04000E73
    System.Net.WebSockets.WebSocketHandle <>4__this;
    // 0x04000E74
    int port;
    // 0x04000E75
    System.Net.Sockets.Socket <socket>5__1;
    // 0x04000E76
    System.Runtime.ExceptionServices.ExceptionDispatchInfo <lastException>5__2;
    // 0x04000E77
    ConfiguredTaskAwaiter<System.Net.IPAddress[]> <>u__1;
    // 0x04000E78
    System.Net.IPAddress[] <>7__wrap1;
    // 0x04000E79
    int <>7__wrap2;
    // 0x04000E7A
    System.Threading.CancellationTokenRegistration <>7__wrap3;
    // 0x04000E7B
    System.Threading.CancellationTokenRegistration <>7__wrap4;
    // 0x04000E7C
    ConfiguredTaskAwaiter <>u__2;
    // 0x0600120E  slot 4  RVA 0x028334D0
    private virtual sealed void MoveNext();
    // 0x0600120F  slot 5  RVA 0x02834020
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x02000315
  private sealed class <>c__DisplayClass28_0
  {
    // 0x04000E7D
    string headerValue;
    // 0x06001210  slot 65535  RVA 0x02832A38
    public void .ctor();
    // 0x06001211  slot 65535  RVA 0x02832A40
    internal bool <ParseAndValidateConnectResponseAsync>b__0(string requested);
  }

  // token 0x02000316
  private sealed struct <ParseAndValidateConnectResponseAsync>d__28
  {
    // 0x04000E7E
    int <>1__state;
    // 0x04000E7F
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder<string> <>t__builder;
    // 0x04000E80
    System.IO.Stream stream;
    // 0x04000E81
    System.Threading.CancellationToken cancellationToken;
    // 0x04000E82
    string <line>5__1;
    // 0x04000E83
    bool <foundConnection>5__2;
    // 0x04000E84
    bool <foundUpgrade>5__3;
    // 0x04000E85
    string expectedSecWebSocketAccept;
    // 0x04000E86
    bool <foundSecWebSocketAccept>5__4;
    // 0x04000E87
    System.Net.WebSockets.ClientWebSocketOptions options;
    // 0x04000E88
    string <subprotocol>5__5;
    // 0x04000E89
    ConfiguredTaskAwaiter<string> <>u__1;
    // 0x06001212  slot 4  RVA 0x0283407C
    private virtual sealed void MoveNext();
    // 0x06001213  slot 5  RVA 0x028349F0
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

  // token 0x02000317
  private sealed struct <ReadResponseHeaderLineAsync>d__30
  {
    // 0x04000E8A
    int <>1__state;
    // 0x04000E8B
    System.Runtime.CompilerServices.AsyncTaskMethodBuilder<string> <>t__builder;
    // 0x04000E8C
    byte[] <arr>5__1;
    // 0x04000E8D
    char <prevChar>5__2;
    // 0x04000E8E
    System.Text.StringBuilder <sb>5__3;
    // 0x04000E8F
    System.IO.Stream stream;
    // 0x04000E90
    System.Threading.CancellationToken cancellationToken;
    // 0x04000E91
    ConfiguredTaskAwaiter<int> <>u__1;
    // 0x06001214  slot 4  RVA 0x02834A4C
    private virtual sealed void MoveNext();
    // 0x06001215  slot 5  RVA 0x02834F80
    private virtual sealed void SetStateMachine(System.Runtime.CompilerServices.IAsyncStateMachine stateMachine);
  }

namespace System.Net.WebSockets
{
  // token 0x02000311
  internal sealed class WebSocketHandle
  {
    // 0x04000E59
    System.Text.StringBuilder t_cachedStringBuilder;
    // 0x04000E5A
    System.Text.Encoding s_defaultHttpEncoding;
    // 0x04000E5B
    System.Threading.CancellationTokenSource _abortSource;
    // 0x04000E5C
    System.Net.WebSockets.WebSocketState _state;
    // 0x04000E5D
    System.Net.WebSockets.WebSocket _webSocket;
    // 0x060011F5  slot 65535  RVA 0x027F4AA0
    public static System.Net.WebSockets.WebSocketHandle Create();
    // 0x060011F6  slot 65535  RVA 0x027F4B60
    public static bool IsValid(System.Net.WebSockets.WebSocketHandle handle);
    // 0x060011F7  slot 65535  RVA 0x027F4B6C
    public System.Net.WebSockets.WebSocketState get_State();
    // 0x060011F8  slot 65535  RVA 0x027F4B8C
    public static void CheckPlatformSupport();
    // 0x060011F9  slot 65535  RVA 0x027F4B90
    public void Dispose();
    // 0x060011FA  slot 65535  RVA 0x027F4BB4
    public void Abort();
    // 0x060011FB  slot 65535  RVA 0x027F4C00
    public System.Threading.Tasks.Task SendAsync(System.ArraySegment<byte> buffer, System.Net.WebSockets.WebSocketMessageType messageType, bool endOfMessage, System.Threading.CancellationToken cancellationToken);
    // 0x060011FC  slot 65535  RVA 0x027F4C24
    public System.Threading.Tasks.Task<System.Net.WebSockets.WebSocketReceiveResult> ReceiveAsync(System.ArraySegment<byte> buffer, System.Threading.CancellationToken cancellationToken);
    // 0x060011FD  slot 65535  RVA 0x027F4C44
    public System.Threading.Tasks.Task CloseOutputAsync(System.Net.WebSockets.WebSocketCloseStatus closeStatus, string statusDescription, System.Threading.CancellationToken cancellationToken);
    // 0x060011FE  slot 65535  RVA 0x027F4C64
    public System.Threading.Tasks.Task ConnectAsyncCore(System.Uri uri, System.Threading.CancellationToken cancellationToken, System.Net.WebSockets.ClientWebSocketOptions options);
    // 0x060011FF  slot 65535  RVA 0x027F4DA0
    private System.Threading.Tasks.Task<System.Net.Sockets.Socket> ConnectSocketAsync(string host, int port, System.Threading.CancellationToken cancellationToken);
    // 0x06001200  slot 65535  RVA 0x027F4EF4
    private static byte[] BuildRequestHeader(System.Uri uri, System.Net.WebSockets.ClientWebSocketOptions options, string secKey);
    // 0x06001201  slot 65535  RVA 0x027F56F0
    private static System.Collections.Generic.KeyValuePair<string, string> CreateSecKeyAndSecWebSocketAccept();
    // 0x06001202  slot 65535  RVA 0x027F598C
    private System.Threading.Tasks.Task<string> ParseAndValidateConnectResponseAsync(System.IO.Stream stream, System.Net.WebSockets.ClientWebSocketOptions options, string expectedSecWebSocketAccept, System.Threading.CancellationToken cancellationToken);
    // 0x06001203  slot 65535  RVA 0x027F5AE4
    private static void ValidateAndTrackHeader(string targetHeaderName, string targetHeaderValue, string foundHeaderName, string foundHeaderValue, bool foundHeader);
    // 0x06001204  slot 65535  RVA 0x027F5BDC
    private static System.Threading.Tasks.Task<string> ReadResponseHeaderLineAsync(System.IO.Stream stream, System.Threading.CancellationToken cancellationToken);
    // 0x06001205  slot 65535  RVA 0x027F4AF4
    public void .ctor();
    // 0x06001206  slot 65535  RVA 0x027F5D0C
    private static void .cctor();
    // 0x170003B7
    public T State { get; set; }
  }
}

namespace System.Net.WebSockets
{
  // token 0x02000318
  public interface WebSocket
  {
    // 0x06001216  slot 5  no body
    public virtual System.Net.WebSockets.WebSocketState get_State();
    // 0x06001217  slot 6  no body
    public virtual void Abort();
    // 0x06001218  slot 7  no body
    public virtual System.Threading.Tasks.Task CloseOutputAsync(System.Net.WebSockets.WebSocketCloseStatus closeStatus, string statusDescription, System.Threading.CancellationToken cancellationToken);
    // 0x06001219  slot 8  no body
    public virtual void Dispose();
    // 0x0600121A  slot 9  no body
    public virtual System.Threading.Tasks.Task<System.Net.WebSockets.WebSocketReceiveResult> ReceiveAsync(System.ArraySegment<byte> buffer, System.Threading.CancellationToken cancellationToken);
    // 0x0600121B  slot 10  no body
    public virtual System.Threading.Tasks.Task SendAsync(System.ArraySegment<byte> buffer, System.Net.WebSockets.WebSocketMessageType messageType, bool endOfMessage, System.Threading.CancellationToken cancellationToken);
    // 0x0600121C  slot 65535  RVA 0x027F3BE0
    public static System.TimeSpan get_DefaultKeepAliveInterval();
    // 0x0600121D  slot 65535  RVA 0x027F3C40
    public static System.Net.WebSockets.WebSocket CreateClientWebSocket(System.IO.Stream innerStream, string subProtocol, int receiveBufferSize, int sendBufferSize, System.TimeSpan keepAliveInterval, bool useZeroMaskingKey, System.ArraySegment<byte> internalBuffer);
    // 0x0600121E  slot 65535  RVA 0x027F42D8
    protected void .ctor();
    // 0x170003B8
    public T State { get; set; }
    // 0x170003B9
    public T DefaultKeepAliveInterval { get; set; }
  }
}

namespace System.Net.WebSockets
{
  // token 0x02000319
  public sealed enum WebSocketCloseStatus
  {
    // 0x04000E92
    int value__;
    // 0x04000E93
    System.Net.WebSockets.WebSocketCloseStatus NormalClosure;
    // 0x04000E94
    System.Net.WebSockets.WebSocketCloseStatus EndpointUnavailable;
    // 0x04000E95
    System.Net.WebSockets.WebSocketCloseStatus ProtocolError;
    // 0x04000E96
    System.Net.WebSockets.WebSocketCloseStatus InvalidMessageType;
    // 0x04000E97
    System.Net.WebSockets.WebSocketCloseStatus Empty;
    // 0x04000E98
    System.Net.WebSockets.WebSocketCloseStatus InvalidPayloadData;
    // 0x04000E99
    System.Net.WebSockets.WebSocketCloseStatus PolicyViolation;
    // 0x04000E9A
    System.Net.WebSockets.WebSocketCloseStatus MessageTooBig;
    // 0x04000E9B
    System.Net.WebSockets.WebSocketCloseStatus MandatoryExtension;
    // 0x04000E9C
    System.Net.WebSockets.WebSocketCloseStatus InternalServerError;
  }
}

namespace System.Net.WebSockets
{
  // token 0x0200031A
  public sealed enum WebSocketError
  {
    // 0x04000E9D
    int value__;
    // 0x04000E9E
    System.Net.WebSockets.WebSocketError Success;
    // 0x04000E9F
    System.Net.WebSockets.WebSocketError InvalidMessageType;
    // 0x04000EA0
    System.Net.WebSockets.WebSocketError Faulted;
    // 0x04000EA1
    System.Net.WebSockets.WebSocketError NativeError;
    // 0x04000EA2
    System.Net.WebSockets.WebSocketError NotAWebSocket;
    // 0x04000EA3
    System.Net.WebSockets.WebSocketError UnsupportedVersion;
    // 0x04000EA4
    System.Net.WebSockets.WebSocketError UnsupportedProtocol;
    // 0x04000EA5
    System.Net.WebSockets.WebSocketError HeaderError;
    // 0x04000EA6
    System.Net.WebSockets.WebSocketError ConnectionClosedPrematurely;
    // 0x04000EA7
    System.Net.WebSockets.WebSocketError InvalidState;
  }
}

namespace System.Net.WebSockets
{
  // token 0x0200031B
  public sealed class WebSocketException : System.ComponentModel.Win32Exception
  {
    // 0x04000EA8
    System.Net.WebSockets.WebSocketError _webSocketErrorCode;
    // 0x0600121F  slot 65535  RVA 0x027F42E0
    public void .ctor();
    // 0x06001220  slot 65535  RVA 0x027F43E0
    public void .ctor(System.Net.WebSockets.WebSocketError error);
    // 0x06001221  slot 65535  RVA 0x027F45D8
    public void .ctor(System.Net.WebSockets.WebSocketError error, string message);
    // 0x06001222  slot 65535  RVA 0x027F46DC
    public void .ctor(System.Net.WebSockets.WebSocketError error, System.Exception innerException);
    // 0x06001223  slot 65535  RVA 0x027F4720
    public void .ctor(System.Net.WebSockets.WebSocketError error, string message, System.Exception innerException);
    // 0x06001224  slot 65535  RVA 0x027F434C
    public void .ctor(int nativeError);
    // 0x06001225  slot 65535  RVA 0x027F48D8
    public void .ctor(string message);
    // 0x06001226  slot 65535  RVA 0x027F4948
    public void .ctor(string message, System.Exception innerException);
    // 0x06001227  slot 12  RVA 0x027F49C0
    public virtual void GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x06001228  slot 65535  RVA 0x027F4A98
    public System.Net.WebSockets.WebSocketError get_WebSocketErrorCode();
    // 0x06001229  slot 65535  RVA 0x027F4414
    private static string GetErrorMessage(System.Net.WebSockets.WebSocketError error);
    // 0x0600122A  slot 65535  RVA 0x027F48C8
    private void SetErrorCodeOnError(int nativeError);
    // 0x0600122B  slot 65535  RVA 0x027F48BC
    private static bool Succeeded(int hr);
    // 0x170003BA
    public T WebSocketErrorCode { get; set; }
  }
}

namespace System.Net.WebSockets
{
  // token 0x0200031C
  public sealed enum WebSocketMessageType
  {
    // 0x04000EA9
    int value__;
    // 0x04000EAA
    System.Net.WebSockets.WebSocketMessageType Text;
    // 0x04000EAB
    System.Net.WebSockets.WebSocketMessageType Binary;
    // 0x04000EAC
    System.Net.WebSockets.WebSocketMessageType Close;
  }
}

namespace System.Net.WebSockets
{
  // token 0x0200031D
  public class WebSocketReceiveResult
  {
    // 0x04000EAD
    int <Count>k__BackingField;
    // 0x04000EAE
    bool <EndOfMessage>k__BackingField;
    // 0x04000EAF
    System.Net.WebSockets.WebSocketMessageType <MessageType>k__BackingField;
    // 0x04000EB0
    System.Nullable<System.Net.WebSockets.WebSocketCloseStatus> <CloseStatus>k__BackingField;
    // 0x04000EB1
    string <CloseStatusDescription>k__BackingField;
    // 0x0600122C  slot 65535  RVA 0x027F5D64
    public void .ctor(int count, System.Net.WebSockets.WebSocketMessageType messageType, bool endOfMessage);
    // 0x0600122D  slot 65535  RVA 0x027F5D74
    public void .ctor(int count, System.Net.WebSockets.WebSocketMessageType messageType, bool endOfMessage, System.Nullable<System.Net.WebSockets.WebSocketCloseStatus> closeStatus, string closeStatusDescription);
    // 0x0600122E  slot 65535  RVA 0x027F5E20
    public int get_Count();
    // 0x0600122F  slot 65535  RVA 0x027F5E28
    public bool get_EndOfMessage();
    // 0x170003BB
    public T Count { get; set; }
    // 0x170003BC
    public T EndOfMessage { get; set; }
  }
}

namespace System.Net.WebSockets
{
  // token 0x0200031E
  public sealed enum WebSocketState
  {
    // 0x04000EB2
    int value__;
    // 0x04000EB3
    System.Net.WebSockets.WebSocketState None;
    // 0x04000EB4
    System.Net.WebSockets.WebSocketState Connecting;
    // 0x04000EB5
    System.Net.WebSockets.WebSocketState Open;
    // 0x04000EB6
    System.Net.WebSockets.WebSocketState CloseSent;
    // 0x04000EB7
    System.Net.WebSockets.WebSocketState CloseReceived;
    // 0x04000EB8
    System.Net.WebSockets.WebSocketState Closed;
    // 0x04000EB9
    System.Net.WebSockets.WebSocketState Aborted;
  }
}

  // token 0x02000320
  private sealed struct __StaticArrayInitTypeSize=3
  {
  }

  // token 0x02000321
  private sealed struct __StaticArrayInitTypeSize=6
  {
  }

  // token 0x02000322
  private sealed struct __StaticArrayInitTypeSize=9
  {
  }

  // token 0x02000323
  private sealed struct __StaticArrayInitTypeSize=12
  {
  }

  // token 0x02000324
  private sealed struct __StaticArrayInitTypeSize=14
  {
  }

  // token 0x02000325
  private sealed struct __StaticArrayInitTypeSize=32
  {
  }

  // token 0x02000326
  private sealed struct __StaticArrayInitTypeSize=44
  {
  }

  // token 0x02000327
  private sealed struct __StaticArrayInitTypeSize=128
  {
  }

  // token 0x02000328
  private sealed struct __StaticArrayInitTypeSize=256
  {
  }

  // token 0x0200031F
  internal sealed class <PrivateImplementationDetails>
  {
    // 0x04000EBA
    __StaticArrayInitTypeSize=14 0283A6AF88802AB45989B29549915BEA0F6CD515;
    // 0x04000EBB
    long 03F4297FCC30D0FD5E420E5D26E7FA711167C7EF;
    // 0x04000EBC
    __StaticArrayInitTypeSize=9 1A39764B112685485A5BA7B2880D878B858C1A7A;
    // 0x04000EBD
    __StaticArrayInitTypeSize=3 1A84029C80CB5518379F199F53FF08A7B764F8FD;
    // 0x04000EBE
    __StaticArrayInitTypeSize=12 3AF058944BC1070D164143C7635654884348D0E1;
    // 0x04000EBF
    __StaticArrayInitTypeSize=12 3BE77BF818331C2D8400FFFFF9FADD3F16AD89AC;
    // 0x04000EC0
    __StaticArrayInitTypeSize=32 59F5BD34B6C013DEACC784F69C67E95150033A84;
    // 0x04000EC1
    __StaticArrayInitTypeSize=6 5BC3486B05BA8CF4689C7BDB198B3F477BB4E20C;
    // 0x04000EC2
    __StaticArrayInitTypeSize=9 6D49C9D487D7AD3491ECE08732D68A593CC2038D;
    // 0x04000EC3
    __StaticArrayInitTypeSize=128 6F3AD3DC3AF8047587C4C9D696EB68A01FEF796E;
    // 0x04000EC4
    __StaticArrayInitTypeSize=44 8E0EF3D67A3EB1863224EE3CACB424BC2F8CFBA3;
    // 0x04000EC5
    long 98A44A6F8606AE6F23FE230286C1D6FBCC407226;
    // 0x04000EC6
    __StaticArrayInitTypeSize=32 C02C28AFEBE998F767E4AF43E3BE8F5E9FA11536;
    // 0x04000EC7
    __StaticArrayInitTypeSize=128 CCEEADA43268372341F81AE0C9208C6856441C04;
    // 0x04000EC8
    long E5BC1BAFADE1862DD6E0B9FB632BFAA6C3873A78;
    // 0x04000EC9
    __StaticArrayInitTypeSize=32 EC5842B3154E1AF94500B57220EB9F684BCCC42A;
    // 0x04000ECA
    __StaticArrayInitTypeSize=256 EEAFE8C6E1AB017237567305EE925C976CDB6458;
    // 0x06001230  slot 65535  RVA 0x038FAC04
    internal static uint ComputeStringHash(string s);
  }

namespace System.Configuration
{
  // token 0x02000329
  public interface IConfigurationSectionHandler
  {
  }
}

namespace System.Net.Configuration
{
  // token 0x0200032A
  public sealed class BypassElement : System.Configuration.ConfigurationElement
  {
  }
}

namespace System.Net.Configuration
{
  // token 0x0200032B
  public sealed class BypassElementCollection : System.Configuration.ConfigurationElementCollection
  {
    // 0x06001231  slot 65535  RVA 0x039011B8
    public void .ctor();
  }
}

namespace System.Net.Configuration
{
  // token 0x0200032C
  public sealed class ConnectionManagementElement : System.Configuration.ConfigurationElement
  {
  }
}

namespace System.Net.Configuration
{
  // token 0x0200032D
  public sealed class ConnectionManagementElementCollection : System.Configuration.ConfigurationElementCollection
  {
    // 0x06001232  slot 65535  RVA 0x0390B820
    public void .ctor();
  }
}

namespace System.Net.Configuration
{
  // token 0x0200032E
  public sealed class ConnectionManagementSection : System.Configuration.ConfigurationSection
  {
    // 0x06001233  slot 65535  RVA 0x0390B85C
    public void .ctor();
    // 0x06001234  slot 4  RVA 0x0390B898
    protected virtual System.Configuration.ConfigurationPropertyCollection get_Properties();
    // 0x170003BD
    public T Properties { get; set; }
  }
}

namespace System.Net.Configuration
{
  // token 0x0200032F
  public sealed class DefaultProxySection : System.Configuration.ConfigurationSection
  {
    // 0x06001235  slot 65535  RVA 0x032A6804
    public void .ctor();
    // 0x06001236  slot 4  RVA 0x032A6840
    protected virtual System.Configuration.ConfigurationPropertyCollection get_Properties();
    // 0x06001237  slot 6  RVA 0x032A687C
    protected virtual void Reset(System.Configuration.ConfigurationElement parentElement);
    // 0x170003BE
    public T Properties { get; set; }
  }
}

namespace System.Net.Configuration
{
  // token 0x02000330
  public sealed class ProxyElement : System.Configuration.ConfigurationElement
  {
    // 0x06001238  slot 65535  RVA 0x03A1B944
    public void .ctor();
    // 0x06001239  slot 4  RVA 0x03A1B980
    protected virtual System.Configuration.ConfigurationPropertyCollection get_Properties();
    // 0x170003BF
    public T Properties { get; set; }
  }
}

namespace System.Net.Configuration
{
  // token 0x02000331
  public sealed class HttpWebRequestElement : System.Configuration.ConfigurationElement
  {
    // 0x0600123A  slot 65535  RVA 0x03C61DCC
    public void .ctor();
    // 0x0600123B  slot 4  RVA 0x03C61E08
    protected virtual System.Configuration.ConfigurationPropertyCollection get_Properties();
    // 0x170003C0
    public T Properties { get; set; }
  }
}

namespace System.Net.Configuration
{
  // token 0x02000332
  public sealed class Ipv6Element : System.Configuration.ConfigurationElement
  {
    // 0x0600123C  slot 65535  RVA 0x03024AD4
    public void .ctor();
    // 0x0600123D  slot 4  RVA 0x03024B10
    protected virtual System.Configuration.ConfigurationPropertyCollection get_Properties();
    // 0x170003C1
    public T Properties { get; set; }
  }
}

namespace System.Net.Configuration
{
  // token 0x02000333
  public sealed class NetSectionGroup : System.Configuration.ConfigurationSectionGroup
  {
    // 0x0600123E  slot 65535  RVA 0x03039734
    public void .ctor();
  }
}

namespace System.Net.Configuration
{
  // token 0x02000334
  public sealed class SettingsSection : System.Configuration.ConfigurationSection
  {
    // 0x0600123F  slot 65535  RVA 0x02FC9E64
    public void .ctor();
    // 0x06001240  slot 4  RVA 0x02FC9EA0
    protected virtual System.Configuration.ConfigurationPropertyCollection get_Properties();
    // 0x170003C2
    public T Properties { get; set; }
  }
}

namespace System.Net.Configuration
{
  // token 0x02000335
  public sealed class PerformanceCountersElement : System.Configuration.ConfigurationElement
  {
    // 0x06001241  slot 65535  RVA 0x03A13FC8
    public void .ctor();
    // 0x06001242  slot 4  RVA 0x03A14004
    protected virtual System.Configuration.ConfigurationPropertyCollection get_Properties();
    // 0x170003C3
    public T Properties { get; set; }
  }
}

namespace System.Net.Configuration
{
  // token 0x02000336
  public sealed class ServicePointManagerElement : System.Configuration.ConfigurationElement
  {
    // 0x06001243  slot 65535  RVA 0x02FC8FA8
    public void .ctor();
    // 0x06001244  slot 4  RVA 0x02FC8FE4
    protected virtual System.Configuration.ConfigurationPropertyCollection get_Properties();
    // 0x170003C4
    public T Properties { get; set; }
  }
}

namespace System.Net.Configuration
{
  // token 0x02000337
  public sealed class SocketElement : System.Configuration.ConfigurationElement
  {
    // 0x06001245  slot 65535  RVA 0x02FD2F80
    public void .ctor();
    // 0x06001246  slot 4  RVA 0x02FD2FBC
    protected virtual System.Configuration.ConfigurationPropertyCollection get_Properties();
    // 0x170003C5
    public T Properties { get; set; }
  }
}

namespace System.Net.Configuration
{
  // token 0x02000338
  public sealed class WebProxyScriptElement : System.Configuration.ConfigurationElement
  {
    // 0x06001247  slot 65535  RVA 0x027EFA30
    public void .ctor();
    // 0x06001248  slot 4  RVA 0x027EFA6C
    protected virtual System.Configuration.ConfigurationPropertyCollection get_Properties();
    // 0x170003C6
    public T Properties { get; set; }
  }
}

namespace System.Net.Configuration
{
  // token 0x02000339
  public sealed class WebRequestModulesSection : System.Configuration.ConfigurationSection
  {
    // 0x06001249  slot 65535  RVA 0x027F118C
    public void .ctor();
    // 0x0600124A  slot 4  RVA 0x027F11C8
    protected virtual System.Configuration.ConfigurationPropertyCollection get_Properties();
    // 0x170003C7
    public T Properties { get; set; }
  }
}

namespace System.Net.Configuration
{
  // token 0x0200033A
  public sealed class WebRequestModuleElementCollection : System.Configuration.ConfigurationElementCollection
  {
    // 0x0600124B  slot 65535  RVA 0x027F1150
    public void .ctor();
  }
}

namespace System.Net.Configuration
{
  // token 0x0200033B
  public sealed class WebRequestModuleElement : System.Configuration.ConfigurationElement
  {
  }
}

namespace System.Diagnostics
{
  // token 0x0200033C
  public class DiagnosticsConfigurationHandler
  {
    // 0x0600124C  slot 65535  RVA 0x032A9B04
    public void .ctor();
    // 0x0600124D  slot 4  RVA 0x032A9B40
    public virtual object Create(object parent, object configContext, System.Xml.XmlNode section);
  }
}

namespace Unity
{
  // token 0x0200033D
  internal sealed class ThrowStub : System.ObjectDisposedException
  {
    // 0x0600124E  slot 65535  RVA 0x02FD797C
    public static void ThrowNotSupportedException();
  }
}