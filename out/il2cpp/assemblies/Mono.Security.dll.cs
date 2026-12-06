// Mono.Security.dll (80 types)


  // token 0x02000001
  internal class <Module>
  {
  }

  // token 0x02000002
  internal sealed class Locale
  {
    // 0x06000001  slot 65535  RVA 0x04715FA8
    public static string GetText(string msg);
  }

namespace Mono.Security
{
  // token 0x02000003
  public class ASN1
  {
    // 0x04000001
    byte m_nTag;
    // 0x04000002
    byte[] m_aValue;
    // 0x04000003
    System.Collections.ArrayList elist;
    // 0x06000002  slot 65535  RVA 0x04716304
    public void .ctor(byte tag);
    // 0x06000003  slot 65535  RVA 0x04716334
    public void .ctor(byte tag, byte[] data);
    // 0x06000004  slot 65535  RVA 0x04716370
    public void .ctor(byte[] data);
    // 0x06000005  slot 65535  RVA 0x04716620
    public int get_Count();
    // 0x06000006  slot 65535  RVA 0x0471663C
    public byte get_Tag();
    // 0x06000007  slot 65535  RVA 0x04716644
    public int get_Length();
    // 0x06000008  slot 65535  RVA 0x0471665C
    public byte[] get_Value();
    // 0x06000009  slot 65535  RVA 0x047166F0
    public void set_Value(byte[] value);
    // 0x0600000A  slot 65535  RVA 0x04716778
    private bool CompareArray(byte[] array1, byte[] array2);
    // 0x0600000B  slot 65535  RVA 0x047167F4
    public bool CompareValue(byte[] value);
    // 0x0600000C  slot 65535  RVA 0x04716804
    public Mono.Security.ASN1 Add(Mono.Security.ASN1 asn1);
    // 0x0600000D  slot 4  RVA 0x0471689C
    public virtual byte[] GetBytes();
    // 0x0600000E  slot 65535  RVA 0x047164F8
    protected void Decode(byte[] asn1, int anPos, int anLength);
    // 0x0600000F  slot 65535  RVA 0x04716F08
    protected void DecodeTLV(byte[] asn1, int pos, byte tag, int length, byte[] content);
    // 0x06000010  slot 65535  RVA 0x04717044
    public Mono.Security.ASN1 get_Item(int index);
    // 0x06000011  slot 65535  RVA 0x04717180
    public Mono.Security.ASN1 Element(int index, byte anTag);
    // 0x06000012  slot 3  RVA 0x047172D8
    public virtual string ToString();
    // 0x17000001
    public T Count { get; set; }
    // 0x17000002
    public T Tag { get; set; }
    // 0x17000003
    public T Length { get; set; }
    // 0x17000004
    public T Value { get; set; }
    // 0x17000005
    public FieldType Item { get; set; }
  }
}

namespace Mono.Security
{
  // token 0x02000004
  public sealed interface ASN1Convert
  {
    // 0x06000013  slot 65535  RVA 0x047175B4
    public static Mono.Security.ASN1 FromInt32(int value);
    // 0x06000014  slot 65535  RVA 0x04717760
    public static Mono.Security.ASN1 FromOid(string oid);
    // 0x06000015  slot 65535  RVA 0x0471781C
    public static Mono.Security.ASN1 FromUnsignedBigInteger(byte[] big);
    // 0x06000016  slot 65535  RVA 0x04717938
    public static int ToInt32(Mono.Security.ASN1 asn1);
    // 0x06000017  slot 65535  RVA 0x04717A54
    public static string ToOid(Mono.Security.ASN1 asn1);
    // 0x06000018  slot 65535  RVA 0x04717CFC
    public static System.DateTime ToDateTime(Mono.Security.ASN1 time);
  }
}

namespace Mono.Security
{
  // token 0x02000005
  internal sealed class BitConverterLE
  {
    // 0x06000019  slot 65535  RVA 0x04719E30
    private static byte[] GetUIntBytes(byte* bytes);
    // 0x0600001A  slot 65535  RVA 0x04719F54
    private static byte[] GetULongBytes(byte* bytes);
    // 0x0600001B  slot 65535  RVA 0x0471773C
    internal static byte[] GetBytes(int value);
    // 0x0600001C  slot 65535  RVA 0x0471A0F8
    internal static byte[] GetBytes(long value);
    // 0x0600001D  slot 65535  RVA 0x0471A11C
    private static void UShortFromBytes(byte* dst, byte[] src, int startIndex);
    // 0x0600001E  slot 65535  RVA 0x0471A20C
    private static void UIntFromBytes(byte* dst, byte[] src, int startIndex);
    // 0x0600001F  slot 65535  RVA 0x0471A36C
    internal static int ToInt32(byte[] value, int startIndex);
    // 0x06000020  slot 65535  RVA 0x0471A39C
    internal static ushort ToUInt16(byte[] value, int startIndex);
    // 0x06000021  slot 65535  RVA 0x0471A3CC
    internal static uint ToUInt32(byte[] value, int startIndex);
  }
}

  // token 0x02000007
  public class ContentInfo
  {
    // 0x04000004
    string contentType;
    // 0x04000005
    Mono.Security.ASN1 content;
    // 0x06000022  slot 65535  RVA 0x04EFDCE0
    public void .ctor();
    // 0x06000023  slot 65535  RVA 0x04EFDD4C
    public void .ctor(string oid);
    // 0x06000024  slot 65535  RVA 0x04EFDD74
    public void .ctor(byte[] data);
    // 0x06000025  slot 65535  RVA 0x04EFDDE4
    public void .ctor(Mono.Security.ASN1 asn1);
    // 0x06000026  slot 65535  RVA 0x04EFDF54
    public Mono.Security.ASN1 get_ASN1();
    // 0x06000027  slot 65535  RVA 0x04EFE004
    public Mono.Security.ASN1 get_Content();
    // 0x06000028  slot 65535  RVA 0x04EFE00C
    public void set_Content(Mono.Security.ASN1 value);
    // 0x06000029  slot 65535  RVA 0x04EFE014
    public string get_ContentType();
    // 0x0600002A  slot 65535  RVA 0x04EFE01C
    public void set_ContentType(string value);
    // 0x0600002B  slot 65535  RVA 0x04EFDF58
    internal Mono.Security.ASN1 GetASN1();
    // 0x17000006
    public T ASN1 { get; set; }
    // 0x17000007
    public T Content { get; set; }
    // 0x17000008
    public T ContentType { get; set; }
  }

  // token 0x02000008
  public class EncryptedData
  {
    // 0x04000006
    byte _version;
    // 0x04000007
    ContentInfo _content;
    // 0x04000008
    ContentInfo _encryptionAlgorithm;
    // 0x04000009
    byte[] _encrypted;
    // 0x0600002C  slot 65535  RVA 0x04EFE024
    public void .ctor();
    // 0x0600002D  slot 65535  RVA 0x04EFE04C
    public void .ctor(Mono.Security.ASN1 asn1);
    // 0x0600002E  slot 65535  RVA 0x04EFE340
    public ContentInfo get_EncryptionAlgorithm();
    // 0x0600002F  slot 65535  RVA 0x04EFE348
    public byte[] get_EncryptedContent();
    // 0x17000009
    public T EncryptionAlgorithm { get; set; }
    // 0x1700000A
    public T EncryptedContent { get; set; }
  }

namespace Mono.Security
{
  // token 0x02000006
  public sealed class PKCS7
  {
  }
}

namespace Mono.Security.X509
{
  // token 0x02000009
  internal class SafeBag
  {
    // 0x0400000A
    string _bagOID;
    // 0x0400000B
    Mono.Security.ASN1 _asn1;
    // 0x06000030  slot 65535  RVA 0x04723468
    public void .ctor(string bagOID, Mono.Security.ASN1 asn1);
    // 0x06000031  slot 65535  RVA 0x04728D38
    public string get_BagOID();
    // 0x06000032  slot 65535  RVA 0x04728D40
    public Mono.Security.ASN1 get_ASN1();
    // 0x1700000B
    public T BagOID { get; set; }
    // 0x1700000C
    public T ASN1 { get; set; }
  }
}

  // token 0x0200000B
  public class DeriveBytes
  {
    // 0x04000017
    byte[] keyDiversifier;
    // 0x04000018
    byte[] ivDiversifier;
    // 0x04000019
    byte[] macDiversifier;
    // 0x0400001A
    string _hashName;
    // 0x0400001B
    int _iterations;
    // 0x0400001C
    byte[] _password;
    // 0x0400001D
    byte[] _salt;
    // 0x06000051  slot 65535  RVA 0x04EFD3DC
    public void .ctor();
    // 0x06000052  slot 65535  RVA 0x04EFD3E4
    public void set_HashName(string value);
    // 0x06000053  slot 65535  RVA 0x04EFD3EC
    public void set_IterationCount(int value);
    // 0x06000054  slot 65535  RVA 0x04EFD3F4
    public void set_Password(byte[] value);
    // 0x06000055  slot 65535  RVA 0x04EFD490
    public void set_Salt(byte[] value);
    // 0x06000056  slot 65535  RVA 0x04EFD520
    private void Adjust(byte[] a, int aOff, byte[] b);
    // 0x06000057  slot 65535  RVA 0x04EFD608
    private byte[] Derive(byte[] diversifier, int n);
    // 0x06000058  slot 65535  RVA 0x04EFDA5C
    public byte[] DeriveKey(int size);
    // 0x06000059  slot 65535  RVA 0x04EFDAD8
    public byte[] DeriveIV(int size);
    // 0x0600005A  slot 65535  RVA 0x04EFDB54
    public byte[] DeriveMAC(int size);
    // 0x0600005B  slot 65535  RVA 0x04EFDBD0
    private static void .cctor();
    // 0x17000013
    public void HashName { get; set; }
    // 0x17000014
    public void IterationCount { get; set; }
    // 0x17000015
    public void Password { get; set; }
    // 0x17000016
    public void Salt { get; set; }
  }

namespace Mono.Security.X509
{
  // token 0x0200000A
  public class PKCS12
  {
    // 0x0400000C
    byte[] _password;
    // 0x0400000D
    System.Collections.ArrayList _keyBags;
    // 0x0400000E
    System.Collections.ArrayList _secretBags;
    // 0x0400000F
    Mono.Security.X509.X509CertificateCollection _certs;
    // 0x04000010
    bool _keyBagsChanged;
    // 0x04000011
    bool _secretBagsChanged;
    // 0x04000012
    bool _certsChanged;
    // 0x04000013
    int _iterations;
    // 0x04000014
    System.Collections.ArrayList _safeBags;
    // 0x04000015
    System.Security.Cryptography.RandomNumberGenerator _rng;
    // 0x04000016
    int password_max_length;
    // 0x06000033  slot 65535  RVA 0x047203E0
    public void .ctor();
    // 0x06000034  slot 65535  RVA 0x047204BC
    public void .ctor(byte[] data);
    // 0x06000035  slot 65535  RVA 0x04720D6C
    public void .ctor(byte[] data, string password);
    // 0x06000036  slot 65535  RVA 0x047206D4
    private void Decode(byte[] data);
    // 0x06000037  slot 1  RVA 0x0472172C
    protected virtual void Finalize();
    // 0x06000038  slot 65535  RVA 0x047204F4
    public void set_Password(string value);
    // 0x06000039  slot 65535  RVA 0x047217AC
    public int get_IterationCount();
    // 0x0600003A  slot 65535  RVA 0x047217B4
    public void set_IterationCount(int value);
    // 0x0600003B  slot 65535  RVA 0x047217BC
    public System.Collections.ArrayList get_Keys();
    // 0x0600003C  slot 65535  RVA 0x04722070
    public Mono.Security.X509.X509CertificateCollection get_Certificates();
    // 0x0600003D  slot 65535  RVA 0x04722640
    internal System.Security.Cryptography.RandomNumberGenerator get_RNG();
    // 0x0600003E  slot 65535  RVA 0x04720F18
    private bool Compare(byte[] expected, byte[] actual);
    // 0x0600003F  slot 65535  RVA 0x0472266C
    private System.Security.Cryptography.SymmetricAlgorithm GetSymmetricAlgorithm(string algorithmOid, byte[] salt, int iterationCount);
    // 0x06000040  slot 65535  RVA 0x04721EB0
    public byte[] Decrypt(string algorithmOid, byte[] salt, int iterationCount, byte[] encryptedData);
    // 0x06000041  slot 65535  RVA 0x0472168C
    public byte[] Decrypt(EncryptedData ed);
    // 0x06000042  slot 65535  RVA 0x04722C00
    public byte[] Encrypt(string algorithmOid, byte[] salt, int iterationCount, byte[] data);
    // 0x06000043  slot 65535  RVA 0x04722E20
    private System.Security.Cryptography.DSAParameters GetExistingParameters(bool found);
    // 0x06000044  slot 65535  RVA 0x047232FC
    private void AddPrivateKey(PrivateKeyInfo pki);
    // 0x06000045  slot 65535  RVA 0x04720F94
    private void ReadSafeBag(Mono.Security.ASN1 safeBag);
    // 0x06000046  slot 65535  RVA 0x047234A0
    private Mono.Security.ASN1 CertificateSafeBag(Mono.Security.X509.X509Certificate x509, System.Collections.IDictionary attributes);
    // 0x06000047  slot 65535  RVA 0x04720DB0
    private byte[] MAC(byte[] password, byte[] salt, int iterations, byte[] data);
    // 0x06000048  slot 65535  RVA 0x0472409C
    public byte[] GetBytes();
    // 0x06000049  slot 65535  RVA 0x04726028
    private ContentInfo EncryptedContentInfo(Mono.Security.ASN1 safeBags, string algorithmOid);
    // 0x0600004A  slot 65535  RVA 0x04726020
    public void AddCertificate(Mono.Security.X509.X509Certificate cert);
    // 0x0600004B  slot 65535  RVA 0x04726334
    public void AddCertificate(Mono.Security.X509.X509Certificate cert, System.Collections.IDictionary attributes);
    // 0x0600004C  slot 65535  RVA 0x04726018
    public void RemoveCertificate(Mono.Security.X509.X509Certificate cert);
    // 0x0600004D  slot 65535  RVA 0x04726588
    public void RemoveCertificate(Mono.Security.X509.X509Certificate cert, System.Collections.IDictionary attrs);
    // 0x0600004E  slot 4  RVA 0x04726A9C
    public virtual sealed object Clone();
    // 0x0600004F  slot 65535  RVA 0x04726B70
    public static int get_MaximumPasswordLength();
    // 0x06000050  slot 65535  RVA 0x04726BD4
    private static void .cctor();
    // 0x1700000D
    public void Password { get; set; }
    // 0x1700000E
    public T IterationCount { get; set; }
    // 0x1700000F
    public T Keys { get; set; }
    // 0x17000010
    public T Certificates { get; set; }
    // 0x17000011
    public T RNG { get; set; }
    // 0x17000012
    public FieldType MaximumPasswordLength { get; set; }
  }
}

namespace Mono.Security.X509
{
  // token 0x0200000C
  public sealed class X501
  {
    // 0x0400001E
    byte[] countryName;
    // 0x0400001F
    byte[] organizationName;
    // 0x04000020
    byte[] organizationalUnitName;
    // 0x04000021
    byte[] commonName;
    // 0x04000022
    byte[] localityName;
    // 0x04000023
    byte[] stateOrProvinceName;
    // 0x04000024
    byte[] streetAddress;
    // 0x04000025
    byte[] domainComponent;
    // 0x04000026
    byte[] userid;
    // 0x04000027
    byte[] email;
    // 0x04000028
    byte[] dnQualifier;
    // 0x04000029
    byte[] title;
    // 0x0400002A
    byte[] surname;
    // 0x0400002B
    byte[] givenName;
    // 0x0400002C
    byte[] initial;
    // 0x0600005C  slot 65535  RVA 0x0472A71C
    public static string ToString(Mono.Security.ASN1 seq);
    // 0x0600005D  slot 65535  RVA 0x0472B048
    public static string ToString(Mono.Security.ASN1 seq, bool reversed, string separator, bool quotes);
    // 0x0600005E  slot 65535  RVA 0x0472A864
    private static void AppendEntry(System.Text.StringBuilder sb, Mono.Security.ASN1 entry, bool quotes);
    // 0x0600005F  slot 65535  RVA 0x0472B220
    private static void .cctor();
  }
}

namespace Mono.Security.X509
{
  // token 0x0200000D
  public class X509Certificate
  {
    // 0x0400002D
    Mono.Security.ASN1 decoder;
    // 0x0400002E
    byte[] m_encodedcert;
    // 0x0400002F
    System.DateTime m_from;
    // 0x04000030
    System.DateTime m_until;
    // 0x04000031
    Mono.Security.ASN1 issuer;
    // 0x04000032
    string m_issuername;
    // 0x04000033
    string m_keyalgo;
    // 0x04000034
    byte[] m_keyalgoparams;
    // 0x04000035
    Mono.Security.ASN1 subject;
    // 0x04000036
    string m_subject;
    // 0x04000037
    byte[] m_publickey;
    // 0x04000038
    byte[] signature;
    // 0x04000039
    string m_signaturealgo;
    // 0x0400003A
    byte[] m_signaturealgoparams;
    // 0x0400003B
    System.Security.Cryptography.RSA _rsa;
    // 0x0400003C
    System.Security.Cryptography.DSA _dsa;
    // 0x0400003D
    int version;
    // 0x0400003E
    byte[] serialnumber;
    // 0x0400003F
    byte[] issuerUniqueID;
    // 0x04000040
    byte[] subjectUniqueID;
    // 0x04000041
    Mono.Security.X509.X509ExtensionCollection extensions;
    // 0x04000042
    string encoding_error;
    // 0x06000060  slot 65535  RVA 0x0472B600
    private void Parse(byte[] data);
    // 0x06000061  slot 65535  RVA 0x0472246C
    public void .ctor(byte[] data);
    // 0x06000062  slot 65535  RVA 0x0472C098
    private byte[] GetUnsignedBigInteger(byte[] integer);
    // 0x06000063  slot 65535  RVA 0x04723058
    public System.Security.Cryptography.DSA get_DSA();
    // 0x06000064  slot 65535  RVA 0x0472C140
    public void set_DSA(System.Security.Cryptography.DSA value);
    // 0x06000065  slot 5  RVA 0x0472C150
    public virtual string get_IssuerName();
    // 0x06000066  slot 6  RVA 0x0472C158
    public virtual string get_KeyAlgorithm();
    // 0x06000067  slot 7  RVA 0x0472C160
    public virtual byte[] get_KeyAlgorithmParameters();
    // 0x06000068  slot 8  RVA 0x0472C1D8
    public virtual byte[] get_PublicKey();
    // 0x06000069  slot 9  RVA 0x0472C250
    public virtual System.Security.Cryptography.RSA get_RSA();
    // 0x0600006A  slot 10  RVA 0x0472C3FC
    public virtual void set_RSA(System.Security.Cryptography.RSA value);
    // 0x0600006B  slot 11  RVA 0x0472C40C
    public virtual byte[] get_RawData();
    // 0x0600006C  slot 12  RVA 0x0472C484
    public virtual byte[] get_SerialNumber();
    // 0x0600006D  slot 13  RVA 0x0472C4FC
    public virtual string get_SignatureAlgorithm();
    // 0x0600006E  slot 14  RVA 0x0472C504
    public virtual string get_SubjectName();
    // 0x0600006F  slot 15  RVA 0x0472C50C
    public virtual System.DateTime get_ValidFrom();
    // 0x06000070  slot 16  RVA 0x0472C514
    public virtual System.DateTime get_ValidUntil();
    // 0x06000071  slot 65535  RVA 0x0472C51C
    public int get_Version();
    // 0x06000072  slot 65535  RVA 0x0472C524
    public Mono.Security.ASN1 GetIssuerName();
    // 0x06000073  slot 65535  RVA 0x0472C52C
    public Mono.Security.ASN1 GetSubjectName();
    // 0x06000074  slot 17  RVA 0x0472C534
    public virtual void GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x06000075  slot 65535  RVA 0x0472BF58
    private static byte[] PEM(string type, byte[] data);
    // 0x06000076  slot 65535  RVA 0x0472C59C
    private static void .cctor();
    // 0x17000017
    public T DSA { get; set; }
    // 0x17000018
    public T IssuerName { get; set; }
    // 0x17000019
    public T KeyAlgorithm { get; set; }
    // 0x1700001A
    public T KeyAlgorithmParameters { get; set; }
    // 0x1700001B
    public T PublicKey { get; set; }
    // 0x1700001C
    public T RSA { get; set; }
    // 0x1700001D
    public T RawData { get; set; }
    // 0x1700001E
    public TProcessor SerialNumber { get; set; }
    // 0x1700001F
    public ArrayType SignatureAlgorithm { get; set; }
    // 0x17000020
    public FieldType SubjectName { get; set; }
    // 0x17000021
    public ReturnType ValidFrom { get; set; }
    // 0x17000022
    public ReturnType ValidUntil { get; set; }
    // 0x17000023
    public FieldType Version { get; set; }
  }
}

  // token 0x0200000F
  public class X509CertificateEnumerator
  {
    // 0x04000043
    System.Collections.IEnumerator enumerator;
    // 0x0600007D  slot 65535  RVA 0x04EFA6AC
    public void .ctor(Mono.Security.X509.X509CertificateCollection mappings);
    // 0x0600007E  slot 65535  RVA 0x04EFF958
    public Mono.Security.X509.X509Certificate get_Current();
    // 0x0600007F  slot 5  RVA 0x04EFFA54
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x06000080  slot 4  RVA 0x04EFFB04
    private virtual sealed bool System.Collections.IEnumerator.MoveNext();
    // 0x06000081  slot 6  RVA 0x04EFFBB0
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000082  slot 65535  RVA 0x04EFFC60
    public bool MoveNext();
    // 0x17000025
    public T Current { get; set; }
    // 0x17000026
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace Mono.Security.X509
{
  // token 0x0200000E
  public class X509CertificateCollection : System.Collections.CollectionBase
  {
    // 0x06000077  slot 65535  RVA 0x04EFA514
    public void .ctor();
    // 0x06000078  slot 65535  RVA 0x04EFA51C
    public Mono.Security.X509.X509Certificate get_Item(int index);
    // 0x06000079  slot 65535  RVA 0x04EFA5C8
    public int Add(Mono.Security.X509.X509Certificate value);
    // 0x0600007A  slot 65535  RVA 0x04EFA650
    public X509CertificateEnumerator GetEnumerator();
    // 0x0600007B  slot 19  RVA 0x04EFA774
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x0600007C  slot 2  RVA 0x04EFA7A0
    public virtual int GetHashCode();
    // 0x17000024
    public T Item { get; set; }
  }
}

namespace Mono.Security.X509
{
  // token 0x02000010
  public class X509Extension
  {
    // 0x04000044
    string extnOid;
    // 0x04000045
    bool extnCritical;
    // 0x04000046
    Mono.Security.ASN1 extnValue;
    // 0x06000083  slot 65535  RVA 0x04EFA7C8
    public void .ctor(Mono.Security.ASN1 asn1);
    // 0x06000084  slot 4  RVA 0x04EFAA88
    protected virtual void Decode();
    // 0x06000085  slot 0  RVA 0x04EFAA8C
    public virtual bool Equals(object obj);
    // 0x06000086  slot 2  RVA 0x04EFABE8
    public virtual int GetHashCode();
    // 0x06000087  slot 65535  RVA 0x04EFAC08
    private void WriteLine(System.Text.StringBuilder sb, int n, int pos);
    // 0x06000088  slot 3  RVA 0x04EFAE58
    public virtual string ToString();
  }
}

namespace Mono.Security.X509
{
  // token 0x02000011
  public sealed class X509ExtensionCollection : System.Collections.CollectionBase
  {
    // 0x04000047
    bool readOnly;
    // 0x06000089  slot 65535  RVA 0x04EFAF50
    public void .ctor();
    // 0x0600008A  slot 65535  RVA 0x04EFAF58
    public void .ctor(Mono.Security.ASN1 asn1);
    // 0x0600008B  slot 19  RVA 0x04EFB0A0
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
  }
}

namespace Mono.Security.X509
{
  // token 0x02000012
  public class X509Store
  {
  }
}

namespace Mono.Security.Protocol.Ntlm
{
  // token 0x02000013
  public class ChallengeResponse
  {
    // 0x04000048
    byte[] magic;
    // 0x04000049
    byte[] nullEncMagic;
    // 0x0400004A
    bool _disposed;
    // 0x0400004B
    byte[] _challenge;
    // 0x0400004C
    byte[] _lmpwd;
    // 0x0400004D
    byte[] _ntpwd;
    // 0x0600008C  slot 65535  RVA 0x0471A4FC
    public void .ctor();
    // 0x0600008D  slot 65535  RVA 0x0471A570
    public void .ctor(string password, byte[] challenge);
    // 0x0600008E  slot 1  RVA 0x0471AB18
    protected virtual void Finalize();
    // 0x0600008F  slot 65535  RVA 0x0471A5B4
    public void set_Password(string value);
    // 0x06000090  slot 65535  RVA 0x0471AA0C
    public void set_Challenge(byte[] value);
    // 0x06000091  slot 65535  RVA 0x0471ADB0
    public byte[] get_LM();
    // 0x06000092  slot 65535  RVA 0x0471B11C
    public byte[] get_NT();
    // 0x06000093  slot 4  RVA 0x0471AB8C
    public virtual sealed void Dispose();
    // 0x06000094  slot 65535  RVA 0x0471B180
    private void Dispose(bool disposing);
    // 0x06000095  slot 65535  RVA 0x0471AE14
    private byte[] GetResponse(byte[] pwd);
    // 0x06000096  slot 65535  RVA 0x0471B1F8
    private byte[] PrepareDESKey(byte[] key56bits, int position);
    // 0x06000097  slot 65535  RVA 0x0471ABFC
    private byte[] PasswordToKey(string password, int position);
    // 0x06000098  slot 65535  RVA 0x0471B3FC
    private static void .cctor();
    // 0x17000027
    public void Password { get; set; }
    // 0x17000028
    public void Challenge { get; set; }
    // 0x17000029
    public T LM { get; set; }
    // 0x1700002A
    public T NT { get; set; }
  }
}

namespace Mono.Security.Protocol.Ntlm
{
  // token 0x02000014
  public sealed interface ChallengeResponse2
  {
    // 0x0400004E
    byte[] magic;
    // 0x0400004F
    byte[] nullEncMagic;
    // 0x06000099  slot 65535  RVA 0x0471B4D0
    private static byte[] Compute_LM(string password, byte[] challenge);
    // 0x0600009A  slot 65535  RVA 0x0471BD0C
    private static byte[] Compute_NTLM_Password(string password);
    // 0x0600009B  slot 65535  RVA 0x0471BE10
    private static byte[] Compute_NTLM(string password, byte[] challenge);
    // 0x0600009C  slot 65535  RVA 0x0471BE88
    private static void Compute_NTLMv2_Session(string password, byte[] challenge, byte[] lm, byte[] ntlm);
    // 0x0600009D  slot 65535  RVA 0x0471C060
    private static byte[] Compute_NTLMv2(Mono.Security.Protocol.Ntlm.Type2Message type2, string username, string password, string domain);
    // 0x0600009E  slot 65535  RVA 0x0471C5B0
    public static void Compute(Mono.Security.Protocol.Ntlm.Type2Message type2, Mono.Security.Protocol.Ntlm.NtlmAuthLevel level, string username, string password, string domain, byte[] lm, byte[] ntlm);
    // 0x0600009F  slot 65535  RVA 0x0471B9EC
    private static byte[] GetResponse(byte[] challenge, byte[] pwd);
    // 0x060000A0  slot 65535  RVA 0x0471C7C4
    private static byte[] PrepareDESKey(byte[] key56bits, int position);
    // 0x060000A1  slot 65535  RVA 0x0471B860
    private static byte[] PasswordToKey(string password, int position);
    // 0x060000A2  slot 65535  RVA 0x0471C9C8
    private static void .cctor();
  }
}

namespace Mono.Security.Protocol.Ntlm
{
  // token 0x02000015
  public interface MessageBase
  {
    // 0x04000050
    byte[] header;
    // 0x04000051
    int _type;
    // 0x04000052
    Mono.Security.Protocol.Ntlm.NtlmFlags _flags;
    // 0x060000A3  slot 65535  RVA 0x0471EA8C
    protected void .ctor(int messageType);
    // 0x060000A4  slot 65535  RVA 0x0471EAB8
    public Mono.Security.Protocol.Ntlm.NtlmFlags get_Flags();
    // 0x060000A5  slot 65535  RVA 0x0471EAC0
    public void set_Flags(Mono.Security.Protocol.Ntlm.NtlmFlags value);
    // 0x060000A6  slot 65535  RVA 0x0471EAC8
    public int get_Type();
    // 0x060000A7  slot 65535  RVA 0x0471EAD0
    protected byte[] PrepareMessage(int messageSize);
    // 0x060000A8  slot 4  RVA 0x0471EBE4
    protected virtual void Decode(byte[] message);
    // 0x060000A9  slot 65535  RVA 0x0471ED80
    protected bool CheckHeader(byte[] message);
    // 0x060000AA  slot 5  no body
    public virtual byte[] GetBytes();
    // 0x060000AB  slot 65535  RVA 0x0471EEB8
    private static void .cctor();
    // 0x1700002B
    public T Flags { get; set; }
    // 0x1700002C
    public T Type { get; set; }
  }
}

namespace Mono.Security.Protocol.Ntlm
{
  // token 0x02000016
  public sealed enum NtlmAuthLevel
  {
    // 0x04000053
    int value__;
    // 0x04000054
    Mono.Security.Protocol.Ntlm.NtlmAuthLevel LM_and_NTLM;
    // 0x04000055
    Mono.Security.Protocol.Ntlm.NtlmAuthLevel LM_and_NTLM_and_try_NTLMv2_Session;
    // 0x04000056
    Mono.Security.Protocol.Ntlm.NtlmAuthLevel NTLM_only;
    // 0x04000057
    Mono.Security.Protocol.Ntlm.NtlmAuthLevel NTLMv2_only;
  }
}

namespace Mono.Security.Protocol.Ntlm
{
  // token 0x02000017
  public sealed enum NtlmFlags
  {
    // 0x04000058
    int value__;
    // 0x04000059
    Mono.Security.Protocol.Ntlm.NtlmFlags NegotiateUnicode;
    // 0x0400005A
    Mono.Security.Protocol.Ntlm.NtlmFlags NegotiateOem;
    // 0x0400005B
    Mono.Security.Protocol.Ntlm.NtlmFlags RequestTarget;
    // 0x0400005C
    Mono.Security.Protocol.Ntlm.NtlmFlags NegotiateNtlm;
    // 0x0400005D
    Mono.Security.Protocol.Ntlm.NtlmFlags NegotiateDomainSupplied;
    // 0x0400005E
    Mono.Security.Protocol.Ntlm.NtlmFlags NegotiateWorkstationSupplied;
    // 0x0400005F
    Mono.Security.Protocol.Ntlm.NtlmFlags NegotiateAlwaysSign;
    // 0x04000060
    Mono.Security.Protocol.Ntlm.NtlmFlags NegotiateNtlm2Key;
    // 0x04000061
    Mono.Security.Protocol.Ntlm.NtlmFlags Negotiate128;
    // 0x04000062
    Mono.Security.Protocol.Ntlm.NtlmFlags Negotiate56;
  }
}

namespace Mono.Security.Protocol.Ntlm
{
  // token 0x02000018
  public sealed interface NtlmSettings
  {
    // 0x04000063
    Mono.Security.Protocol.Ntlm.NtlmAuthLevel defaultAuthLevel;
    // 0x060000AC  slot 65535  RVA 0x0471FDF0
    public static Mono.Security.Protocol.Ntlm.NtlmAuthLevel get_DefaultAuthLevel();
    // 0x060000AD  slot 65535  RVA 0x0471FE54
    private static void .cctor();
    // 0x1700002D
    public T DefaultAuthLevel { get; set; }
  }
}

namespace Mono.Security.Protocol.Ntlm
{
  // token 0x02000019
  public class Type1Message : Mono.Security.Protocol.Ntlm.MessageBase
  {
    // 0x04000064
    string _host;
    // 0x04000065
    string _domain;
    // 0x060000AE  slot 65535  RVA 0x047291D4
    public void .ctor();
    // 0x060000AF  slot 65535  RVA 0x04729264
    public void set_Domain(string value);
    // 0x060000B0  slot 65535  RVA 0x047292E8
    public void set_Host(string value);
    // 0x060000B1  slot 4  RVA 0x0472936C
    protected virtual void Decode(byte[] message);
    // 0x060000B2  slot 5  RVA 0x04729460
    public virtual byte[] GetBytes();
    // 0x1700002E
    public void Domain { get; set; }
    // 0x1700002F
    public void Host { get; set; }
  }
}

namespace Mono.Security.Protocol.Ntlm
{
  // token 0x0200001A
  public class Type2Message : Mono.Security.Protocol.Ntlm.MessageBase
  {
    // 0x04000066
    byte[] _nonce;
    // 0x04000067
    string _targetName;
    // 0x04000068
    byte[] _targetInfo;
    // 0x060000B3  slot 65535  RVA 0x047296C8
    public void .ctor(byte[] message);
    // 0x060000B4  slot 1  RVA 0x04729778
    protected virtual void Finalize();
    // 0x060000B5  slot 65535  RVA 0x0471C534
    public byte[] get_Nonce();
    // 0x060000B6  slot 65535  RVA 0x047297F4
    public string get_TargetName();
    // 0x060000B7  slot 65535  RVA 0x0471C4B8
    public byte[] get_TargetInfo();
    // 0x060000B8  slot 4  RVA 0x047297FC
    protected virtual void Decode(byte[] message);
    // 0x060000B9  slot 5  RVA 0x04729980
    public virtual byte[] GetBytes();
    // 0x17000030
    public T Nonce { get; set; }
    // 0x17000031
    public T TargetName { get; set; }
    // 0x17000032
    public T TargetInfo { get; set; }
  }
}

namespace Mono.Security.Protocol.Ntlm
{
  // token 0x0200001B
  public class Type3Message : Mono.Security.Protocol.Ntlm.MessageBase
  {
    // 0x04000069
    Mono.Security.Protocol.Ntlm.NtlmAuthLevel _level;
    // 0x0400006A
    byte[] _challenge;
    // 0x0400006B
    string _host;
    // 0x0400006C
    string _domain;
    // 0x0400006D
    string _username;
    // 0x0400006E
    string _password;
    // 0x0400006F
    Mono.Security.Protocol.Ntlm.Type2Message _type2;
    // 0x04000070
    byte[] _lm;
    // 0x04000071
    byte[] _nt;
    // 0x060000BA  slot 65535  RVA 0x04729A44
    public void .ctor(Mono.Security.Protocol.Ntlm.Type2Message type2);
    // 0x060000BB  slot 1  RVA 0x04729C5C
    protected virtual void Finalize();
    // 0x060000BC  slot 65535  RVA 0x04729D10
    public void set_Domain(string value);
    // 0x060000BD  slot 65535  RVA 0x04729D94
    public void set_Password(string value);
    // 0x060000BE  slot 65535  RVA 0x04729D9C
    public void set_Username(string value);
    // 0x060000BF  slot 4  RVA 0x04729DA4
    protected virtual void Decode(byte[] message);
    // 0x060000C0  slot 65535  RVA 0x04729FC8
    private string DecodeString(byte[] buffer, int offset, int len);
    // 0x060000C1  slot 65535  RVA 0x0472A02C
    private byte[] EncodeString(string text);
    // 0x060000C2  slot 5  RVA 0x0472A0CC
    public virtual byte[] GetBytes();
    // 0x17000033
    public void Domain { get; set; }
    // 0x17000034
    public void Password { get; set; }
    // 0x17000035
    public void Username { get; set; }
  }
}

namespace Mono.Security.Interface
{
  // token 0x0200001C
  public sealed enum AlertLevel
  {
    // 0x04000072
    byte value__;
    // 0x04000073
    Mono.Security.Interface.AlertLevel Warning;
    // 0x04000074
    Mono.Security.Interface.AlertLevel Fatal;
  }
}

namespace Mono.Security.Interface
{
  // token 0x0200001D
  public sealed enum AlertDescription
  {
    // 0x04000075
    byte value__;
    // 0x04000076
    Mono.Security.Interface.AlertDescription CloseNotify;
    // 0x04000077
    Mono.Security.Interface.AlertDescription UnexpectedMessage;
    // 0x04000078
    Mono.Security.Interface.AlertDescription BadRecordMAC;
    // 0x04000079
    Mono.Security.Interface.AlertDescription DecryptionFailed_RESERVED;
    // 0x0400007A
    Mono.Security.Interface.AlertDescription RecordOverflow;
    // 0x0400007B
    Mono.Security.Interface.AlertDescription DecompressionFailure;
    // 0x0400007C
    Mono.Security.Interface.AlertDescription HandshakeFailure;
    // 0x0400007D
    Mono.Security.Interface.AlertDescription NoCertificate_RESERVED;
    // 0x0400007E
    Mono.Security.Interface.AlertDescription BadCertificate;
    // 0x0400007F
    Mono.Security.Interface.AlertDescription UnsupportedCertificate;
    // 0x04000080
    Mono.Security.Interface.AlertDescription CertificateRevoked;
    // 0x04000081
    Mono.Security.Interface.AlertDescription CertificateExpired;
    // 0x04000082
    Mono.Security.Interface.AlertDescription CertificateUnknown;
    // 0x04000083
    Mono.Security.Interface.AlertDescription IlegalParameter;
    // 0x04000084
    Mono.Security.Interface.AlertDescription UnknownCA;
    // 0x04000085
    Mono.Security.Interface.AlertDescription AccessDenied;
    // 0x04000086
    Mono.Security.Interface.AlertDescription DecodeError;
    // 0x04000087
    Mono.Security.Interface.AlertDescription DecryptError;
    // 0x04000088
    Mono.Security.Interface.AlertDescription ExportRestriction;
    // 0x04000089
    Mono.Security.Interface.AlertDescription ProtocolVersion;
    // 0x0400008A
    Mono.Security.Interface.AlertDescription InsuficientSecurity;
    // 0x0400008B
    Mono.Security.Interface.AlertDescription InternalError;
    // 0x0400008C
    Mono.Security.Interface.AlertDescription UserCancelled;
    // 0x0400008D
    Mono.Security.Interface.AlertDescription NoRenegotiation;
    // 0x0400008E
    Mono.Security.Interface.AlertDescription UnsupportedExtension;
  }
}

namespace Mono.Security.Interface
{
  // token 0x0200001E
  public class Alert
  {
    // 0x0400008F
    Mono.Security.Interface.AlertLevel level;
    // 0x04000090
    Mono.Security.Interface.AlertDescription description;
    // 0x060000C3  slot 65535  RVA 0x047182B4
    public Mono.Security.Interface.AlertLevel get_Level();
    // 0x060000C4  slot 65535  RVA 0x047182BC
    public Mono.Security.Interface.AlertDescription get_Description();
    // 0x060000C5  slot 65535  RVA 0x047182C4
    public void .ctor(Mono.Security.Interface.AlertDescription description);
    // 0x060000C6  slot 65535  RVA 0x0471833C
    private void inferAlertLevel();
    // 0x060000C7  slot 3  RVA 0x0471837C
    public virtual string ToString();
    // 0x17000036
    public T Level { get; set; }
    // 0x17000037
    public T Description { get; set; }
  }
}

namespace Mono.Security.Interface
{
  // token 0x0200001F
  public class ValidationResult
  {
    // 0x04000091
    bool trusted;
    // 0x04000092
    bool user_denied;
    // 0x04000093
    int error_code;
    // 0x04000094
    System.Nullable<Mono.Security.Interface.MonoSslPolicyErrors> policy_errors;
    // 0x060000C8  slot 65535  RVA 0x0472A6B0
    public void .ctor(bool trusted, bool user_denied, int error_code, System.Nullable<Mono.Security.Interface.MonoSslPolicyErrors> policy_errors);
    // 0x060000C9  slot 65535  RVA 0x0472A70C
    public bool get_Trusted();
    // 0x060000CA  slot 65535  RVA 0x0472A714
    public bool get_UserDenied();
    // 0x17000038
    public T Trusted { get; set; }
    // 0x17000039
    public T UserDenied { get; set; }
  }
}

namespace Mono.Security.Interface
{
  // token 0x02000020
  public interface ICertificateValidator
  {
    // 0x060000CB  slot 0  no body
    public virtual Mono.Security.Interface.MonoTlsSettings get_Settings();
    // 0x060000CC  slot 1  no body
    public virtual bool SelectClientCertificate(string targetHost, System.Security.Cryptography.X509Certificates.X509CertificateCollection localCertificates, System.Security.Cryptography.X509Certificates.X509Certificate remoteCertificate, string[] acceptableIssuers, System.Security.Cryptography.X509Certificates.X509Certificate clientCertificate);
    // 0x1700003A
    public T Settings { get; set; }
  }
}

namespace Mono.Security.Interface
{
  // token 0x02000021
  internal interface ICertificateValidator2
  {
    // 0x060000CD  slot 0  no body
    public virtual Mono.Security.Interface.ValidationResult ValidateCertificate(string targetHost, bool serverMode, System.Security.Cryptography.X509Certificates.X509Certificate leaf, System.Security.Cryptography.X509Certificates.X509Chain chain);
  }
}

namespace Mono.Security.Interface
{
  // token 0x02000022
  public sealed interface CertificateValidationHelper
  {
    // 0x04000095
    bool noX509Chain;
    // 0x04000096
    bool supportsTrustAnchors;
    // 0x060000CE  slot 65535  RVA 0x0471A3FC
    private static void .cctor();
    // 0x060000CF  slot 65535  RVA 0x0471A478
    internal static Mono.Security.Interface.ICertificateValidator2 GetInternalValidator(Mono.Security.Interface.MonoTlsSettings settings, Mono.Security.Interface.MonoTlsProvider provider);
  }
}

namespace Mono.Security.Interface
{
  // token 0x02000023
  public sealed enum CipherSuiteCode
  {
    // 0x04000097
    ushort value__;
    // 0x04000098
    Mono.Security.Interface.CipherSuiteCode TLS_NULL_WITH_NULL_NULL;
    // 0x04000099
    Mono.Security.Interface.CipherSuiteCode TLS_RSA_WITH_NULL_MD5;
    // 0x0400009A
    Mono.Security.Interface.CipherSuiteCode TLS_RSA_WITH_NULL_SHA;
    // 0x0400009B
    Mono.Security.Interface.CipherSuiteCode TLS_RSA_EXPORT_WITH_RC4_40_MD5;
    // 0x0400009C
    Mono.Security.Interface.CipherSuiteCode TLS_RSA_WITH_RC4_128_MD5;
    // 0x0400009D
    Mono.Security.Interface.CipherSuiteCode TLS_RSA_WITH_RC4_128_SHA;
    // 0x0400009E
    Mono.Security.Interface.CipherSuiteCode TLS_RSA_EXPORT_WITH_RC2_CBC_40_MD5;
    // 0x0400009F
    Mono.Security.Interface.CipherSuiteCode TLS_RSA_WITH_IDEA_CBC_SHA;
    // 0x040000A0
    Mono.Security.Interface.CipherSuiteCode TLS_RSA_EXPORT_WITH_DES40_CBC_SHA;
    // 0x040000A1
    Mono.Security.Interface.CipherSuiteCode TLS_RSA_WITH_DES_CBC_SHA;
    // 0x040000A2
    Mono.Security.Interface.CipherSuiteCode TLS_RSA_WITH_3DES_EDE_CBC_SHA;
    // 0x040000A3
    Mono.Security.Interface.CipherSuiteCode TLS_DH_DSS_EXPORT_WITH_DES40_CBC_SHA;
    // 0x040000A4
    Mono.Security.Interface.CipherSuiteCode TLS_DH_DSS_WITH_DES_CBC_SHA;
    // 0x040000A5
    Mono.Security.Interface.CipherSuiteCode TLS_DH_DSS_WITH_3DES_EDE_CBC_SHA;
    // 0x040000A6
    Mono.Security.Interface.CipherSuiteCode TLS_DH_RSA_EXPORT_WITH_DES40_CBC_SHA;
    // 0x040000A7
    Mono.Security.Interface.CipherSuiteCode TLS_DH_RSA_WITH_DES_CBC_SHA;
    // 0x040000A8
    Mono.Security.Interface.CipherSuiteCode TLS_DH_RSA_WITH_3DES_EDE_CBC_SHA;
    // 0x040000A9
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_DSS_EXPORT_WITH_DES40_CBC_SHA;
    // 0x040000AA
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_DSS_WITH_DES_CBC_SHA;
    // 0x040000AB
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_DSS_WITH_3DES_EDE_CBC_SHA;
    // 0x040000AC
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_RSA_EXPORT_WITH_DES40_CBC_SHA;
    // 0x040000AD
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_RSA_WITH_DES_CBC_SHA;
    // 0x040000AE
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_RSA_WITH_3DES_EDE_CBC_SHA;
    // 0x040000AF
    Mono.Security.Interface.CipherSuiteCode TLS_DH_anon_EXPORT_WITH_RC4_40_MD5;
    // 0x040000B0
    Mono.Security.Interface.CipherSuiteCode TLS_DH_anon_WITH_RC4_128_MD5;
    // 0x040000B1
    Mono.Security.Interface.CipherSuiteCode TLS_DH_anon_EXPORT_WITH_DES40_CBC_SHA;
    // 0x040000B2
    Mono.Security.Interface.CipherSuiteCode TLS_DH_anon_WITH_DES_CBC_SHA;
    // 0x040000B3
    Mono.Security.Interface.CipherSuiteCode TLS_DH_anon_WITH_3DES_EDE_CBC_SHA;
    // 0x040000B4
    Mono.Security.Interface.CipherSuiteCode TLS_RSA_WITH_AES_128_CBC_SHA;
    // 0x040000B5
    Mono.Security.Interface.CipherSuiteCode TLS_DH_DSS_WITH_AES_128_CBC_SHA;
    // 0x040000B6
    Mono.Security.Interface.CipherSuiteCode TLS_DH_RSA_WITH_AES_128_CBC_SHA;
    // 0x040000B7
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_DSS_WITH_AES_128_CBC_SHA;
    // 0x040000B8
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_RSA_WITH_AES_128_CBC_SHA;
    // 0x040000B9
    Mono.Security.Interface.CipherSuiteCode TLS_DH_anon_WITH_AES_128_CBC_SHA;
    // 0x040000BA
    Mono.Security.Interface.CipherSuiteCode TLS_RSA_WITH_AES_256_CBC_SHA;
    // 0x040000BB
    Mono.Security.Interface.CipherSuiteCode TLS_DH_DSS_WITH_AES_256_CBC_SHA;
    // 0x040000BC
    Mono.Security.Interface.CipherSuiteCode TLS_DH_RSA_WITH_AES_256_CBC_SHA;
    // 0x040000BD
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_DSS_WITH_AES_256_CBC_SHA;
    // 0x040000BE
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_RSA_WITH_AES_256_CBC_SHA;
    // 0x040000BF
    Mono.Security.Interface.CipherSuiteCode TLS_DH_anon_WITH_AES_256_CBC_SHA;
    // 0x040000C0
    Mono.Security.Interface.CipherSuiteCode TLS_RSA_WITH_CAMELLIA_128_CBC_SHA;
    // 0x040000C1
    Mono.Security.Interface.CipherSuiteCode TLS_DH_DSS_WITH_CAMELLIA_128_CBC_SHA;
    // 0x040000C2
    Mono.Security.Interface.CipherSuiteCode TLS_DH_RSA_WITH_CAMELLIA_128_CBC_SHA;
    // 0x040000C3
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_DSS_WITH_CAMELLIA_128_CBC_SHA;
    // 0x040000C4
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_RSA_WITH_CAMELLIA_128_CBC_SHA;
    // 0x040000C5
    Mono.Security.Interface.CipherSuiteCode TLS_DH_anon_WITH_CAMELLIA_128_CBC_SHA;
    // 0x040000C6
    Mono.Security.Interface.CipherSuiteCode TLS_RSA_WITH_CAMELLIA_256_CBC_SHA;
    // 0x040000C7
    Mono.Security.Interface.CipherSuiteCode TLS_DH_DSS_WITH_CAMELLIA_256_CBC_SHA;
    // 0x040000C8
    Mono.Security.Interface.CipherSuiteCode TLS_DH_RSA_WITH_CAMELLIA_256_CBC_SHA;
    // 0x040000C9
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_DSS_WITH_CAMELLIA_256_CBC_SHA;
    // 0x040000CA
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_RSA_WITH_CAMELLIA_256_CBC_SHA;
    // 0x040000CB
    Mono.Security.Interface.CipherSuiteCode TLS_DH_anon_WITH_CAMELLIA_256_CBC_SHA;
    // 0x040000CC
    Mono.Security.Interface.CipherSuiteCode TLS_RSA_WITH_CAMELLIA_128_CBC_SHA256;
    // 0x040000CD
    Mono.Security.Interface.CipherSuiteCode TLS_DH_DSS_WITH_CAMELLIA_128_CBC_SHA256;
    // 0x040000CE
    Mono.Security.Interface.CipherSuiteCode TLS_DH_RSA_WITH_CAMELLIA_128_CBC_SHA256;
    // 0x040000CF
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_DSS_WITH_CAMELLIA_128_CBC_SHA256;
    // 0x040000D0
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_RSA_WITH_CAMELLIA_128_CBC_SHA256;
    // 0x040000D1
    Mono.Security.Interface.CipherSuiteCode TLS_DH_anon_WITH_CAMELLIA_128_CBC_SHA256;
    // 0x040000D2
    Mono.Security.Interface.CipherSuiteCode TLS_RSA_WITH_CAMELLIA_256_CBC_SHA256;
    // 0x040000D3
    Mono.Security.Interface.CipherSuiteCode TLS_DH_DSS_WITH_CAMELLIA_256_CBC_SHA256;
    // 0x040000D4
    Mono.Security.Interface.CipherSuiteCode TLS_DH_RSA_WITH_CAMELLIA_256_CBC_SHA256;
    // 0x040000D5
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_DSS_WITH_CAMELLIA_256_CBC_SHA256;
    // 0x040000D6
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_RSA_WITH_CAMELLIA_256_CBC_SHA256;
    // 0x040000D7
    Mono.Security.Interface.CipherSuiteCode TLS_DH_anon_WITH_CAMELLIA_256_CBC_SHA256;
    // 0x040000D8
    Mono.Security.Interface.CipherSuiteCode TLS_RSA_WITH_SEED_CBC_SHA;
    // 0x040000D9
    Mono.Security.Interface.CipherSuiteCode TLS_DH_DSS_WITH_SEED_CBC_SHA;
    // 0x040000DA
    Mono.Security.Interface.CipherSuiteCode TLS_DH_RSA_WITH_SEED_CBC_SHA;
    // 0x040000DB
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_DSS_WITH_SEED_CBC_SHA;
    // 0x040000DC
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_RSA_WITH_SEED_CBC_SHA;
    // 0x040000DD
    Mono.Security.Interface.CipherSuiteCode TLS_DH_anon_WITH_SEED_CBC_SHA;
    // 0x040000DE
    Mono.Security.Interface.CipherSuiteCode TLS_PSK_WITH_RC4_128_SHA;
    // 0x040000DF
    Mono.Security.Interface.CipherSuiteCode TLS_PSK_WITH_3DES_EDE_CBC_SHA;
    // 0x040000E0
    Mono.Security.Interface.CipherSuiteCode TLS_PSK_WITH_AES_128_CBC_SHA;
    // 0x040000E1
    Mono.Security.Interface.CipherSuiteCode TLS_PSK_WITH_AES_256_CBC_SHA;
    // 0x040000E2
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_PSK_WITH_RC4_128_SHA;
    // 0x040000E3
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_PSK_WITH_3DES_EDE_CBC_SHA;
    // 0x040000E4
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_PSK_WITH_AES_128_CBC_SHA;
    // 0x040000E5
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_PSK_WITH_AES_256_CBC_SHA;
    // 0x040000E6
    Mono.Security.Interface.CipherSuiteCode TLS_RSA_PSK_WITH_RC4_128_SHA;
    // 0x040000E7
    Mono.Security.Interface.CipherSuiteCode TLS_RSA_PSK_WITH_3DES_EDE_CBC_SHA;
    // 0x040000E8
    Mono.Security.Interface.CipherSuiteCode TLS_RSA_PSK_WITH_AES_128_CBC_SHA;
    // 0x040000E9
    Mono.Security.Interface.CipherSuiteCode TLS_RSA_PSK_WITH_AES_256_CBC_SHA;
    // 0x040000EA
    Mono.Security.Interface.CipherSuiteCode TLS_ECDH_ECDSA_WITH_NULL_SHA;
    // 0x040000EB
    Mono.Security.Interface.CipherSuiteCode TLS_ECDH_ECDSA_WITH_RC4_128_SHA;
    // 0x040000EC
    Mono.Security.Interface.CipherSuiteCode TLS_ECDH_ECDSA_WITH_3DES_EDE_CBC_SHA;
    // 0x040000ED
    Mono.Security.Interface.CipherSuiteCode TLS_ECDH_ECDSA_WITH_AES_128_CBC_SHA;
    // 0x040000EE
    Mono.Security.Interface.CipherSuiteCode TLS_ECDH_ECDSA_WITH_AES_256_CBC_SHA;
    // 0x040000EF
    Mono.Security.Interface.CipherSuiteCode TLS_ECDHE_ECDSA_WITH_NULL_SHA;
    // 0x040000F0
    Mono.Security.Interface.CipherSuiteCode TLS_ECDHE_ECDSA_WITH_RC4_128_SHA;
    // 0x040000F1
    Mono.Security.Interface.CipherSuiteCode TLS_ECDHE_ECDSA_WITH_3DES_EDE_CBC_SHA;
    // 0x040000F2
    Mono.Security.Interface.CipherSuiteCode TLS_ECDHE_ECDSA_WITH_AES_128_CBC_SHA;
    // 0x040000F3
    Mono.Security.Interface.CipherSuiteCode TLS_ECDHE_ECDSA_WITH_AES_256_CBC_SHA;
    // 0x040000F4
    Mono.Security.Interface.CipherSuiteCode TLS_ECDH_RSA_WITH_NULL_SHA;
    // 0x040000F5
    Mono.Security.Interface.CipherSuiteCode TLS_ECDH_RSA_WITH_RC4_128_SHA;
    // 0x040000F6
    Mono.Security.Interface.CipherSuiteCode TLS_ECDH_RSA_WITH_3DES_EDE_CBC_SHA;
    // 0x040000F7
    Mono.Security.Interface.CipherSuiteCode TLS_ECDH_RSA_WITH_AES_128_CBC_SHA;
    // 0x040000F8
    Mono.Security.Interface.CipherSuiteCode TLS_ECDH_RSA_WITH_AES_256_CBC_SHA;
    // 0x040000F9
    Mono.Security.Interface.CipherSuiteCode TLS_ECDHE_RSA_WITH_NULL_SHA;
    // 0x040000FA
    Mono.Security.Interface.CipherSuiteCode TLS_ECDHE_RSA_WITH_RC4_128_SHA;
    // 0x040000FB
    Mono.Security.Interface.CipherSuiteCode TLS_ECDHE_RSA_WITH_3DES_EDE_CBC_SHA;
    // 0x040000FC
    Mono.Security.Interface.CipherSuiteCode TLS_ECDHE_RSA_WITH_AES_128_CBC_SHA;
    // 0x040000FD
    Mono.Security.Interface.CipherSuiteCode TLS_ECDHE_RSA_WITH_AES_256_CBC_SHA;
    // 0x040000FE
    Mono.Security.Interface.CipherSuiteCode TLS_ECDH_anon_WITH_NULL_SHA;
    // 0x040000FF
    Mono.Security.Interface.CipherSuiteCode TLS_ECDH_anon_WITH_RC4_128_SHA;
    // 0x04000100
    Mono.Security.Interface.CipherSuiteCode TLS_ECDH_anon_WITH_3DES_EDE_CBC_SHA;
    // 0x04000101
    Mono.Security.Interface.CipherSuiteCode TLS_ECDH_anon_WITH_AES_128_CBC_SHA;
    // 0x04000102
    Mono.Security.Interface.CipherSuiteCode TLS_ECDH_anon_WITH_AES_256_CBC_SHA;
    // 0x04000103
    Mono.Security.Interface.CipherSuiteCode TLS_PSK_WITH_NULL_SHA;
    // 0x04000104
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_PSK_WITH_NULL_SHA;
    // 0x04000105
    Mono.Security.Interface.CipherSuiteCode TLS_RSA_PSK_WITH_NULL_SHA;
    // 0x04000106
    Mono.Security.Interface.CipherSuiteCode TLS_SRP_SHA_WITH_3DES_EDE_CBC_SHA;
    // 0x04000107
    Mono.Security.Interface.CipherSuiteCode TLS_SRP_SHA_RSA_WITH_3DES_EDE_CBC_SHA;
    // 0x04000108
    Mono.Security.Interface.CipherSuiteCode TLS_SRP_SHA_DSS_WITH_3DES_EDE_CBC_SHA;
    // 0x04000109
    Mono.Security.Interface.CipherSuiteCode TLS_SRP_SHA_WITH_AES_128_CBC_SHA;
    // 0x0400010A
    Mono.Security.Interface.CipherSuiteCode TLS_SRP_SHA_RSA_WITH_AES_128_CBC_SHA;
    // 0x0400010B
    Mono.Security.Interface.CipherSuiteCode TLS_SRP_SHA_DSS_WITH_AES_128_CBC_SHA;
    // 0x0400010C
    Mono.Security.Interface.CipherSuiteCode TLS_SRP_SHA_WITH_AES_256_CBC_SHA;
    // 0x0400010D
    Mono.Security.Interface.CipherSuiteCode TLS_SRP_SHA_RSA_WITH_AES_256_CBC_SHA;
    // 0x0400010E
    Mono.Security.Interface.CipherSuiteCode TLS_SRP_SHA_DSS_WITH_AES_256_CBC_SHA;
    // 0x0400010F
    Mono.Security.Interface.CipherSuiteCode TLS_RSA_WITH_NULL_SHA256;
    // 0x04000110
    Mono.Security.Interface.CipherSuiteCode TLS_RSA_WITH_AES_128_CBC_SHA256;
    // 0x04000111
    Mono.Security.Interface.CipherSuiteCode TLS_RSA_WITH_AES_256_CBC_SHA256;
    // 0x04000112
    Mono.Security.Interface.CipherSuiteCode TLS_DH_DSS_WITH_AES_128_CBC_SHA256;
    // 0x04000113
    Mono.Security.Interface.CipherSuiteCode TLS_DH_RSA_WITH_AES_128_CBC_SHA256;
    // 0x04000114
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_DSS_WITH_AES_128_CBC_SHA256;
    // 0x04000115
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_RSA_WITH_AES_128_CBC_SHA256;
    // 0x04000116
    Mono.Security.Interface.CipherSuiteCode TLS_DH_DSS_WITH_AES_256_CBC_SHA256;
    // 0x04000117
    Mono.Security.Interface.CipherSuiteCode TLS_DH_RSA_WITH_AES_256_CBC_SHA256;
    // 0x04000118
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_DSS_WITH_AES_256_CBC_SHA256;
    // 0x04000119
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_RSA_WITH_AES_256_CBC_SHA256;
    // 0x0400011A
    Mono.Security.Interface.CipherSuiteCode TLS_DH_anon_WITH_AES_128_CBC_SHA256;
    // 0x0400011B
    Mono.Security.Interface.CipherSuiteCode TLS_DH_anon_WITH_AES_256_CBC_SHA256;
    // 0x0400011C
    Mono.Security.Interface.CipherSuiteCode TLS_RSA_WITH_AES_128_GCM_SHA256;
    // 0x0400011D
    Mono.Security.Interface.CipherSuiteCode TLS_RSA_WITH_AES_256_GCM_SHA384;
    // 0x0400011E
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_RSA_WITH_AES_128_GCM_SHA256;
    // 0x0400011F
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_RSA_WITH_AES_256_GCM_SHA384;
    // 0x04000120
    Mono.Security.Interface.CipherSuiteCode TLS_DH_RSA_WITH_AES_128_GCM_SHA256;
    // 0x04000121
    Mono.Security.Interface.CipherSuiteCode TLS_DH_RSA_WITH_AES_256_GCM_SHA384;
    // 0x04000122
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_DSS_WITH_AES_128_GCM_SHA256;
    // 0x04000123
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_DSS_WITH_AES_256_GCM_SHA384;
    // 0x04000124
    Mono.Security.Interface.CipherSuiteCode TLS_DH_DSS_WITH_AES_128_GCM_SHA256;
    // 0x04000125
    Mono.Security.Interface.CipherSuiteCode TLS_DH_DSS_WITH_AES_256_GCM_SHA384;
    // 0x04000126
    Mono.Security.Interface.CipherSuiteCode TLS_DH_anon_WITH_AES_128_GCM_SHA256;
    // 0x04000127
    Mono.Security.Interface.CipherSuiteCode TLS_DH_anon_WITH_AES_256_GCM_SHA384;
    // 0x04000128
    Mono.Security.Interface.CipherSuiteCode TLS_ECDHE_ECDSA_WITH_AES_128_CBC_SHA256;
    // 0x04000129
    Mono.Security.Interface.CipherSuiteCode TLS_ECDHE_ECDSA_WITH_AES_256_CBC_SHA384;
    // 0x0400012A
    Mono.Security.Interface.CipherSuiteCode TLS_ECDH_ECDSA_WITH_AES_128_CBC_SHA256;
    // 0x0400012B
    Mono.Security.Interface.CipherSuiteCode TLS_ECDH_ECDSA_WITH_AES_256_CBC_SHA384;
    // 0x0400012C
    Mono.Security.Interface.CipherSuiteCode TLS_ECDHE_RSA_WITH_AES_128_CBC_SHA256;
    // 0x0400012D
    Mono.Security.Interface.CipherSuiteCode TLS_ECDHE_RSA_WITH_AES_256_CBC_SHA384;
    // 0x0400012E
    Mono.Security.Interface.CipherSuiteCode TLS_ECDH_RSA_WITH_AES_128_CBC_SHA256;
    // 0x0400012F
    Mono.Security.Interface.CipherSuiteCode TLS_ECDH_RSA_WITH_AES_256_CBC_SHA384;
    // 0x04000130
    Mono.Security.Interface.CipherSuiteCode TLS_ECDHE_ECDSA_WITH_AES_128_GCM_SHA256;
    // 0x04000131
    Mono.Security.Interface.CipherSuiteCode TLS_ECDHE_ECDSA_WITH_AES_256_GCM_SHA384;
    // 0x04000132
    Mono.Security.Interface.CipherSuiteCode TLS_ECDH_ECDSA_WITH_AES_128_GCM_SHA256;
    // 0x04000133
    Mono.Security.Interface.CipherSuiteCode TLS_ECDH_ECDSA_WITH_AES_256_GCM_SHA384;
    // 0x04000134
    Mono.Security.Interface.CipherSuiteCode TLS_ECDHE_RSA_WITH_AES_128_GCM_SHA256;
    // 0x04000135
    Mono.Security.Interface.CipherSuiteCode TLS_ECDHE_RSA_WITH_AES_256_GCM_SHA384;
    // 0x04000136
    Mono.Security.Interface.CipherSuiteCode TLS_ECDH_RSA_WITH_AES_128_GCM_SHA256;
    // 0x04000137
    Mono.Security.Interface.CipherSuiteCode TLS_ECDH_RSA_WITH_AES_256_GCM_SHA384;
    // 0x04000138
    Mono.Security.Interface.CipherSuiteCode TLS_PSK_WITH_AES_128_GCM_SHA256;
    // 0x04000139
    Mono.Security.Interface.CipherSuiteCode TLS_PSK_WITH_AES_256_GCM_SHA384;
    // 0x0400013A
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_PSK_WITH_AES_128_GCM_SHA256;
    // 0x0400013B
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_PSK_WITH_AES_256_GCM_SHA384;
    // 0x0400013C
    Mono.Security.Interface.CipherSuiteCode TLS_RSA_PSK_WITH_AES_128_GCM_SHA256;
    // 0x0400013D
    Mono.Security.Interface.CipherSuiteCode TLS_RSA_PSK_WITH_AES_256_GCM_SHA384;
    // 0x0400013E
    Mono.Security.Interface.CipherSuiteCode TLS_PSK_WITH_AES_128_CBC_SHA256;
    // 0x0400013F
    Mono.Security.Interface.CipherSuiteCode TLS_PSK_WITH_AES_256_CBC_SHA384;
    // 0x04000140
    Mono.Security.Interface.CipherSuiteCode TLS_PSK_WITH_NULL_SHA256;
    // 0x04000141
    Mono.Security.Interface.CipherSuiteCode TLS_PSK_WITH_NULL_SHA384;
    // 0x04000142
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_PSK_WITH_AES_128_CBC_SHA256;
    // 0x04000143
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_PSK_WITH_AES_256_CBC_SHA384;
    // 0x04000144
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_PSK_WITH_NULL_SHA256;
    // 0x04000145
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_PSK_WITH_NULL_SHA384;
    // 0x04000146
    Mono.Security.Interface.CipherSuiteCode TLS_RSA_PSK_WITH_AES_128_CBC_SHA256;
    // 0x04000147
    Mono.Security.Interface.CipherSuiteCode TLS_RSA_PSK_WITH_AES_256_CBC_SHA384;
    // 0x04000148
    Mono.Security.Interface.CipherSuiteCode TLS_RSA_PSK_WITH_NULL_SHA256;
    // 0x04000149
    Mono.Security.Interface.CipherSuiteCode TLS_RSA_PSK_WITH_NULL_SHA384;
    // 0x0400014A
    Mono.Security.Interface.CipherSuiteCode TLS_ECDHE_PSK_WITH_RC4_128_SHA;
    // 0x0400014B
    Mono.Security.Interface.CipherSuiteCode TLS_ECDHE_PSK_WITH_3DES_EDE_CBC_SHA;
    // 0x0400014C
    Mono.Security.Interface.CipherSuiteCode TLS_ECDHE_PSK_WITH_AES_128_CBC_SHA;
    // 0x0400014D
    Mono.Security.Interface.CipherSuiteCode TLS_ECDHE_PSK_WITH_AES_256_CBC_SHA;
    // 0x0400014E
    Mono.Security.Interface.CipherSuiteCode TLS_ECDHE_PSK_WITH_AES_128_CBC_SHA256;
    // 0x0400014F
    Mono.Security.Interface.CipherSuiteCode TLS_ECDHE_PSK_WITH_AES_256_CBC_SHA384;
    // 0x04000150
    Mono.Security.Interface.CipherSuiteCode TLS_ECDHE_PSK_WITH_NULL_SHA;
    // 0x04000151
    Mono.Security.Interface.CipherSuiteCode TLS_ECDHE_PSK_WITH_NULL_SHA256;
    // 0x04000152
    Mono.Security.Interface.CipherSuiteCode TLS_ECDHE_PSK_WITH_NULL_SHA384;
    // 0x04000153
    Mono.Security.Interface.CipherSuiteCode TLS_EMPTY_RENEGOTIATION_INFO_SCSV;
    // 0x04000154
    Mono.Security.Interface.CipherSuiteCode TLS_ECDHE_ECDSA_WITH_CAMELLIA_128_CBC_SHA256;
    // 0x04000155
    Mono.Security.Interface.CipherSuiteCode TLS_ECDHE_ECDSA_WITH_CAMELLIA_256_CBC_SHA384;
    // 0x04000156
    Mono.Security.Interface.CipherSuiteCode TLS_ECDH_ECDSA_WITH_CAMELLIA_128_CBC_SHA256;
    // 0x04000157
    Mono.Security.Interface.CipherSuiteCode TLS_ECDH_ECDSA_WITH_CAMELLIA_256_CBC_SHA384;
    // 0x04000158
    Mono.Security.Interface.CipherSuiteCode TLS_ECDHE_RSA_WITH_CAMELLIA_128_CBC_SHA256;
    // 0x04000159
    Mono.Security.Interface.CipherSuiteCode TLS_ECDHE_RSA_WITH_CAMELLIA_256_CBC_SHA384;
    // 0x0400015A
    Mono.Security.Interface.CipherSuiteCode TLS_ECDH_RSA_WITH_CAMELLIA_128_CBC_SHA256;
    // 0x0400015B
    Mono.Security.Interface.CipherSuiteCode TLS_ECDH_RSA_WITH_CAMELLIA_256_CBC_SHA384;
    // 0x0400015C
    Mono.Security.Interface.CipherSuiteCode TLS_RSA_WITH_CAMELLIA_128_GCM_SHA256;
    // 0x0400015D
    Mono.Security.Interface.CipherSuiteCode TLS_RSA_WITH_CAMELLIA_256_GCM_SHA384;
    // 0x0400015E
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_RSA_WITH_CAMELLIA_128_GCM_SHA256;
    // 0x0400015F
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_RSA_WITH_CAMELLIA_256_GCM_SHA384;
    // 0x04000160
    Mono.Security.Interface.CipherSuiteCode TLS_DH_RSA_WITH_CAMELLIA_128_GCM_SHA256;
    // 0x04000161
    Mono.Security.Interface.CipherSuiteCode TLS_DH_RSA_WITH_CAMELLIA_256_GCM_SHA384;
    // 0x04000162
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_DSS_WITH_CAMELLIA_128_GCM_SHA256;
    // 0x04000163
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_DSS_WITH_CAMELLIA_256_GCM_SHA384;
    // 0x04000164
    Mono.Security.Interface.CipherSuiteCode TLS_DH_DSS_WITH_CAMELLIA_128_GCM_SHA256;
    // 0x04000165
    Mono.Security.Interface.CipherSuiteCode TLS_DH_DSS_WITH_CAMELLIA_256_GCM_SHA384;
    // 0x04000166
    Mono.Security.Interface.CipherSuiteCode TLS_DH_anon_WITH_CAMELLIA_128_GCM_SHA256;
    // 0x04000167
    Mono.Security.Interface.CipherSuiteCode TLS_DH_anon_WITH_CAMELLIA_256_GCM_SHA384;
    // 0x04000168
    Mono.Security.Interface.CipherSuiteCode TLS_ECDHE_ECDSA_WITH_CAMELLIA_128_GCM_SHA256;
    // 0x04000169
    Mono.Security.Interface.CipherSuiteCode TLS_ECDHE_ECDSA_WITH_CAMELLIA_256_GCM_SHA384;
    // 0x0400016A
    Mono.Security.Interface.CipherSuiteCode TLS_ECDH_ECDSA_WITH_CAMELLIA_128_GCM_SHA256;
    // 0x0400016B
    Mono.Security.Interface.CipherSuiteCode TLS_ECDH_ECDSA_WITH_CAMELLIA_256_GCM_SHA384;
    // 0x0400016C
    Mono.Security.Interface.CipherSuiteCode TLS_ECDHE_RSA_WITH_CAMELLIA_128_GCM_SHA256;
    // 0x0400016D
    Mono.Security.Interface.CipherSuiteCode TLS_ECDHE_RSA_WITH_CAMELLIA_256_GCM_SHA384;
    // 0x0400016E
    Mono.Security.Interface.CipherSuiteCode TLS_ECDH_RSA_WITH_CAMELLIA_128_GCM_SHA256;
    // 0x0400016F
    Mono.Security.Interface.CipherSuiteCode TLS_ECDH_RSA_WITH_CAMELLIA_256_GCM_SHA384;
    // 0x04000170
    Mono.Security.Interface.CipherSuiteCode TLS_PSK_WITH_CAMELLIA_128_GCM_SHA256;
    // 0x04000171
    Mono.Security.Interface.CipherSuiteCode TLS_PSK_WITH_CAMELLIA_256_GCM_SHA384;
    // 0x04000172
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_PSK_WITH_CAMELLIA_128_GCM_SHA256;
    // 0x04000173
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_PSK_WITH_CAMELLIA_256_GCM_SHA384;
    // 0x04000174
    Mono.Security.Interface.CipherSuiteCode TLS_RSA_PSK_WITH_CAMELLIA_128_GCM_SHA256;
    // 0x04000175
    Mono.Security.Interface.CipherSuiteCode TLS_RSA_PSK_WITH_CAMELLIA_256_GCM_SHA384;
    // 0x04000176
    Mono.Security.Interface.CipherSuiteCode TLS_PSK_WITH_CAMELLIA_128_CBC_SHA256;
    // 0x04000177
    Mono.Security.Interface.CipherSuiteCode TLS_PSK_WITH_CAMELLIA_256_CBC_SHA384;
    // 0x04000178
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_PSK_WITH_CAMELLIA_128_CBC_SHA256;
    // 0x04000179
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_PSK_WITH_CAMELLIA_256_CBC_SHA384;
    // 0x0400017A
    Mono.Security.Interface.CipherSuiteCode TLS_RSA_PSK_WITH_CAMELLIA_128_CBC_SHA256;
    // 0x0400017B
    Mono.Security.Interface.CipherSuiteCode TLS_RSA_PSK_WITH_CAMELLIA_256_CBC_SHA384;
    // 0x0400017C
    Mono.Security.Interface.CipherSuiteCode TLS_ECDHE_PSK_WITH_CAMELLIA_128_CBC_SHA256;
    // 0x0400017D
    Mono.Security.Interface.CipherSuiteCode TLS_ECDHE_PSK_WITH_CAMELLIA_256_CBC_SHA384;
    // 0x0400017E
    Mono.Security.Interface.CipherSuiteCode TLS_RSA_WITH_AES_128_CCM;
    // 0x0400017F
    Mono.Security.Interface.CipherSuiteCode TLS_RSA_WITH_AES_256_CCM;
    // 0x04000180
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_RSA_WITH_AES_128_CCM;
    // 0x04000181
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_RSA_WITH_AES_256_CCM;
    // 0x04000182
    Mono.Security.Interface.CipherSuiteCode TLS_RSA_WITH_AES_128_CCM_8;
    // 0x04000183
    Mono.Security.Interface.CipherSuiteCode TLS_RSA_WITH_AES_256_CCM_8;
    // 0x04000184
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_RSA_WITH_AES_128_CCM_8;
    // 0x04000185
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_RSA_WITH_AES_256_CCM_8;
    // 0x04000186
    Mono.Security.Interface.CipherSuiteCode TLS_PSK_WITH_AES_128_CCM;
    // 0x04000187
    Mono.Security.Interface.CipherSuiteCode TLS_PSK_WITH_AES_256_CCM;
    // 0x04000188
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_PSK_WITH_AES_128_CCM;
    // 0x04000189
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_PSK_WITH_AES_256_CCM;
    // 0x0400018A
    Mono.Security.Interface.CipherSuiteCode TLS_PSK_WITH_AES_128_CCM_8;
    // 0x0400018B
    Mono.Security.Interface.CipherSuiteCode TLS_PSK_WITH_AES_256_CCM_8;
    // 0x0400018C
    Mono.Security.Interface.CipherSuiteCode TLS_PSK_DHE_WITH_AES_128_CCM_8;
    // 0x0400018D
    Mono.Security.Interface.CipherSuiteCode TLS_PSK_DHE_WITH_AES_256_CCM_8;
    // 0x0400018E
    Mono.Security.Interface.CipherSuiteCode TLS_ECDHE_RSA_WITH_CHACHA20_POLY1305_SHA256;
    // 0x0400018F
    Mono.Security.Interface.CipherSuiteCode TLS_ECDHE_ECDSA_WITH_CHACHA20_POLY1305_SHA256;
    // 0x04000190
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_RSA_WITH_CHACHA20_POLY1305_SHA256;
    // 0x04000191
    Mono.Security.Interface.CipherSuiteCode TLS_RSA_WITH_ESTREAM_SALSA20_SHA1;
    // 0x04000192
    Mono.Security.Interface.CipherSuiteCode TLS_RSA_WITH_SALSA20_SHA1;
    // 0x04000193
    Mono.Security.Interface.CipherSuiteCode TLS_ECDHE_RSA_WITH_ESTREAM_SALSA20_SHA1;
    // 0x04000194
    Mono.Security.Interface.CipherSuiteCode TLS_ECDHE_RSA_WITH_SALSA20_SHA1;
    // 0x04000195
    Mono.Security.Interface.CipherSuiteCode TLS_ECDHE_ECDSA_WITH_ESTREAM_SALSA20_SHA1;
    // 0x04000196
    Mono.Security.Interface.CipherSuiteCode TLS_ECDHE_ECDSA_WITH_SALSA20_SHA1;
    // 0x04000197
    Mono.Security.Interface.CipherSuiteCode TLS_PSK_WITH_ESTREAM_SALSA20_SHA1;
    // 0x04000198
    Mono.Security.Interface.CipherSuiteCode TLS_PSK_WITH_SALSA20_SHA1;
    // 0x04000199
    Mono.Security.Interface.CipherSuiteCode TLS_ECDHE_PSK_WITH_ESTREAM_SALSA20_SHA1;
    // 0x0400019A
    Mono.Security.Interface.CipherSuiteCode TLS_ECDHE_PSK_WITH_SALSA20_SHA1;
    // 0x0400019B
    Mono.Security.Interface.CipherSuiteCode TLS_RSA_PSK_WITH_ESTREAM_SALSA20_SHA1;
    // 0x0400019C
    Mono.Security.Interface.CipherSuiteCode TLS_RSA_PSK_WITH_SALSA20_SHA1;
    // 0x0400019D
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_PSK_WITH_ESTREAM_SALSA20_SHA1;
    // 0x0400019E
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_PSK_WITH_SALSA20_SHA1;
    // 0x0400019F
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_RSA_WITH_ESTREAM_SALSA20_SHA1;
    // 0x040001A0
    Mono.Security.Interface.CipherSuiteCode TLS_DHE_RSA_WITH_SALSA20_SHA1;
    // 0x040001A1
    Mono.Security.Interface.CipherSuiteCode TLS_FALLBACK_SCSV;
  }
}

namespace Mono.Security.Interface
{
  // token 0x02000024
  public interface IMonoSslStream
  {
    // 0x060000D0  slot 0  no body
    public virtual void AuthenticateAsClient(string targetHost, System.Security.Cryptography.X509Certificates.X509CertificateCollection clientCertificates, System.Security.Authentication.SslProtocols enabledSslProtocols, bool checkCertificateRevocation);
    // 0x060000D1  slot 1  no body
    public virtual void AuthenticateAsServer(System.Security.Cryptography.X509Certificates.X509Certificate serverCertificate, bool clientCertificateRequired, System.Security.Authentication.SslProtocols enabledSslProtocols, bool checkCertificateRevocation);
    // 0x060000D2  slot 2  no body
    public virtual System.Threading.Tasks.Task AuthenticateAsClientAsync(string targetHost, System.Security.Cryptography.X509Certificates.X509CertificateCollection clientCertificates, System.Security.Authentication.SslProtocols enabledSslProtocols, bool checkCertificateRevocation);
    // 0x060000D3  slot 3  no body
    public virtual int Read(byte[] buffer, int offset, int count);
    // 0x060000D4  slot 4  no body
    public virtual void Write(byte[] buffer, int offset, int count);
    // 0x060000D5  slot 5  no body
    public virtual System.IAsyncResult BeginRead(byte[] buffer, int offset, int count, System.AsyncCallback asyncCallback, object asyncState);
    // 0x060000D6  slot 6  no body
    public virtual int EndRead(System.IAsyncResult asyncResult);
    // 0x060000D7  slot 7  no body
    public virtual System.IAsyncResult BeginWrite(byte[] buffer, int offset, int count, System.AsyncCallback asyncCallback, object asyncState);
    // 0x060000D8  slot 8  no body
    public virtual void EndWrite(System.IAsyncResult asyncResult);
    // 0x060000D9  slot 9  no body
    public virtual System.Threading.Tasks.Task WriteAsync(byte[] buffer, int offset, int count, System.Threading.CancellationToken cancellationToken);
    // 0x060000DA  slot 10  no body
    public virtual bool get_IsAuthenticated();
    // 0x060000DB  slot 11  no body
    public virtual bool get_CanRead();
    // 0x060000DC  slot 12  no body
    public virtual bool get_CanWrite();
    // 0x060000DD  slot 13  no body
    public virtual long get_Length();
    // 0x060000DE  slot 14  no body
    public virtual long get_Position();
    // 0x060000DF  slot 15  no body
    public virtual void SetLength(long value);
    // 0x060000E0  slot 16  no body
    public virtual System.Net.Security.AuthenticatedStream get_AuthenticatedStream();
    // 0x060000E1  slot 17  no body
    public virtual int get_ReadTimeout();
    // 0x060000E2  slot 18  no body
    public virtual void set_ReadTimeout(int value);
    // 0x060000E3  slot 19  no body
    public virtual int get_WriteTimeout();
    // 0x060000E4  slot 20  no body
    public virtual System.Security.Cryptography.X509Certificates.X509Certificate get_InternalLocalCertificate();
    // 0x1700003B
    public T IsAuthenticated { get; set; }
    // 0x1700003C
    public T CanRead { get; set; }
    // 0x1700003D
    public TProcessor CanWrite { get; set; }
    // 0x1700003E
    public ArrayType Length { get; set; }
    // 0x1700003F
    public FieldType Position { get; set; }
    // 0x17000040
    public ReturnType AuthenticatedStream { get; set; }
    // 0x17000041
    public FieldType ReadTimeout { get; set; }
    // 0x17000042
    public FieldType WriteTimeout { get; set; }
    // 0x17000043
    public FieldType InternalLocalCertificate { get; set; }
  }
}

namespace Mono.Security.Interface
{
  // token 0x02000025
  public class MonoTlsConnectionInfo
  {
    // 0x040001A2
    Mono.Security.Interface.CipherSuiteCode <CipherSuiteCode>k__BackingField;
    // 0x040001A3
    Mono.Security.Interface.TlsProtocols <ProtocolVersion>k__BackingField;
    // 0x040001A4
    string <PeerDomainName>k__BackingField;
    // 0x060000E5  slot 65535  RVA 0x0471F8E4
    public Mono.Security.Interface.CipherSuiteCode get_CipherSuiteCode();
    // 0x060000E6  slot 65535  RVA 0x0471F8EC
    public void set_CipherSuiteCode(Mono.Security.Interface.CipherSuiteCode value);
    // 0x060000E7  slot 65535  RVA 0x0471F8F4
    public Mono.Security.Interface.TlsProtocols get_ProtocolVersion();
    // 0x060000E8  slot 65535  RVA 0x0471F8FC
    public void set_ProtocolVersion(Mono.Security.Interface.TlsProtocols value);
    // 0x060000E9  slot 65535  RVA 0x0471F904
    public void set_PeerDomainName(string value);
    // 0x060000EA  slot 3  RVA 0x0471F90C
    public virtual string ToString();
    // 0x060000EB  slot 65535  RVA 0x0471F9C4
    public void .ctor();
    // 0x17000044
    public T CipherSuiteCode { get; set; }
    // 0x17000045
    public T ProtocolVersion { get; set; }
    // 0x17000046
    public void PeerDomainName { get; set; }
  }
}

namespace Mono.Security.Interface
{
  // token 0x02000026
  public sealed enum MonoSslPolicyErrors
  {
    // 0x040001A5
    int value__;
    // 0x040001A6
    Mono.Security.Interface.MonoSslPolicyErrors None;
    // 0x040001A7
    Mono.Security.Interface.MonoSslPolicyErrors RemoteCertificateNotAvailable;
    // 0x040001A8
    Mono.Security.Interface.MonoSslPolicyErrors RemoteCertificateNameMismatch;
    // 0x040001A9
    Mono.Security.Interface.MonoSslPolicyErrors RemoteCertificateChainErrors;
  }
}

namespace Mono.Security.Interface
{
  // token 0x02000027
  public sealed class MonoRemoteCertificateValidationCallback : System.MulticastDelegate
  {
    // 0x060000EC  slot 65535  RVA 0x0471F3C8
    public void .ctor(object object, System.IntPtr method);
    // 0x060000ED  slot 13  RVA 0x0471F428
    public virtual bool Invoke(string targetHost, System.Security.Cryptography.X509Certificates.X509Certificate certificate, System.Security.Cryptography.X509Certificates.X509Chain chain, Mono.Security.Interface.MonoSslPolicyErrors sslPolicyErrors);
    // 0x060000EE  slot 14  RVA 0x0471F80C
    public virtual System.IAsyncResult BeginInvoke(string targetHost, System.Security.Cryptography.X509Certificates.X509Certificate certificate, System.Security.Cryptography.X509Certificates.X509Chain chain, Mono.Security.Interface.MonoSslPolicyErrors sslPolicyErrors, System.AsyncCallback callback, object object);
    // 0x060000EF  slot 15  RVA 0x0471F8B8
    public virtual bool EndInvoke(System.IAsyncResult result);
  }
}

namespace Mono.Security.Interface
{
  // token 0x02000028
  public sealed class MonoLocalCertificateSelectionCallback : System.MulticastDelegate
  {
    // 0x060000F0  slot 65535  RVA 0x0471EF48
    public void .ctor(object object, System.IntPtr method);
    // 0x060000F1  slot 13  RVA 0x0471EFA8
    public virtual System.Security.Cryptography.X509Certificates.X509Certificate Invoke(string targetHost, System.Security.Cryptography.X509Certificates.X509CertificateCollection localCertificates, System.Security.Cryptography.X509Certificates.X509Certificate remoteCertificate, string[] acceptableIssuers);
    // 0x060000F2  slot 14  RVA 0x0471F388
    public virtual System.IAsyncResult BeginInvoke(string targetHost, System.Security.Cryptography.X509Certificates.X509CertificateCollection localCertificates, System.Security.Cryptography.X509Certificates.X509Certificate remoteCertificate, string[] acceptableIssuers, System.AsyncCallback callback, object object);
    // 0x060000F3  slot 15  RVA 0x0471F3BC
    public virtual System.Security.Cryptography.X509Certificates.X509Certificate EndInvoke(System.IAsyncResult result);
  }
}

namespace Mono.Security.Interface
{
  // token 0x02000029
  public interface MonoTlsProvider
  {
    // 0x060000F4  slot 65535  RVA 0x0471F9CC
    internal void .ctor();
    // 0x060000F5  slot 4  no body
    public virtual System.Guid get_ID();
    // 0x060000F6  slot 5  no body
    public virtual string get_Name();
    // 0x060000F7  slot 6  no body
    public virtual bool get_SupportsSslStream();
    // 0x060000F8  slot 7  no body
    public virtual bool get_SupportsConnectionInfo();
    // 0x060000F9  slot 8  no body
    public virtual bool get_SupportsMonoExtensions();
    // 0x060000FA  slot 9  no body
    public virtual System.Security.Authentication.SslProtocols get_SupportedProtocols();
    // 0x060000FB  slot 10  no body
    public virtual Mono.Security.Interface.IMonoSslStream CreateSslStream(System.IO.Stream innerStream, bool leaveInnerStreamOpen, Mono.Security.Interface.MonoTlsSettings settings);
    // 0x060000FC  slot 11  no body
    internal abstract Mono.Security.Interface.IMonoSslStream CreateSslStreamInternal(System.Net.Security.SslStream sslStream, System.IO.Stream innerStream, bool leaveInnerStreamOpen, Mono.Security.Interface.MonoTlsSettings settings);
    // 0x060000FD  slot 12  no body
    internal abstract bool ValidateCertificate(Mono.Security.Interface.ICertificateValidator2 validator, string targetHost, bool serverMode, System.Security.Cryptography.X509Certificates.X509CertificateCollection certificates, bool wantsChain, System.Security.Cryptography.X509Certificates.X509Chain chain, Mono.Security.Interface.MonoSslPolicyErrors errors, int status11);
    // 0x060000FE  slot 13  no body
    internal abstract bool get_SupportsCleanShutdown();
    // 0x17000047
    public T ID { get; set; }
    // 0x17000048
    public T Name { get; set; }
    // 0x17000049
    public T SupportsSslStream { get; set; }
    // 0x1700004A
    public T SupportsConnectionInfo { get; set; }
    // 0x1700004B
    public T SupportsMonoExtensions { get; set; }
    // 0x1700004C
    public T SupportedProtocols { get; set; }
    // 0x1700004D
    public T SupportsCleanShutdown { get; set; }
  }
}

namespace Mono.Security.Interface
{
  // token 0x0200002A
  public sealed interface MonoTlsProviderFactory
  {
    // 0x060000FF  slot 65535  RVA 0x0471F9D4
    public static Mono.Security.Interface.MonoTlsProvider GetProvider();
  }
}

namespace Mono.Security.Interface
{
  // token 0x0200002B
  public sealed class MonoTlsSettings
  {
    // 0x040001AA
    Mono.Security.Interface.MonoRemoteCertificateValidationCallback <RemoteCertificateValidationCallback>k__BackingField;
    // 0x040001AB
    Mono.Security.Interface.MonoLocalCertificateSelectionCallback <ClientCertificateSelectionCallback>k__BackingField;
    // 0x040001AC
    System.Nullable<System.DateTime> <CertificateValidationTime>k__BackingField;
    // 0x040001AD
    System.Security.Cryptography.X509Certificates.X509CertificateCollection <TrustAnchors>k__BackingField;
    // 0x040001AE
    object <UserSettings>k__BackingField;
    // 0x040001AF
    string[] <CertificateSearchPaths>k__BackingField;
    // 0x040001B0
    bool <SendCloseNotify>k__BackingField;
    // 0x040001B1
    System.Nullable<Mono.Security.Interface.TlsProtocols> <EnabledProtocols>k__BackingField;
    // 0x040001B2
    Mono.Security.Interface.CipherSuiteCode[] <EnabledCiphers>k__BackingField;
    // 0x040001B3
    bool cloned;
    // 0x040001B4
    bool checkCertName;
    // 0x040001B5
    bool checkCertRevocationStatus;
    // 0x040001B6
    System.Nullable<bool> useServicePointManagerCallback;
    // 0x040001B7
    bool skipSystemValidators;
    // 0x040001B8
    bool callbackNeedsChain;
    // 0x040001B9
    Mono.Security.Interface.ICertificateValidator certificateValidator;
    // 0x040001BA
    Mono.Security.Interface.MonoTlsSettings defaultSettings;
    // 0x06000100  slot 65535  RVA 0x0471FA50
    public Mono.Security.Interface.MonoRemoteCertificateValidationCallback get_RemoteCertificateValidationCallback();
    // 0x06000101  slot 65535  RVA 0x0471FA58
    public void set_RemoteCertificateValidationCallback(Mono.Security.Interface.MonoRemoteCertificateValidationCallback value);
    // 0x06000102  slot 65535  RVA 0x0471FA60
    public Mono.Security.Interface.MonoLocalCertificateSelectionCallback get_ClientCertificateSelectionCallback();
    // 0x06000103  slot 65535  RVA 0x0471FA68
    public void set_ClientCertificateSelectionCallback(Mono.Security.Interface.MonoLocalCertificateSelectionCallback value);
    // 0x06000104  slot 65535  RVA 0x0471FA70
    public System.Nullable<bool> get_UseServicePointManagerCallback();
    // 0x06000105  slot 65535  RVA 0x0471FA78
    public void set_UseServicePointManagerCallback(System.Nullable<bool> value);
    // 0x06000106  slot 65535  RVA 0x0471FA80
    public bool get_CallbackNeedsCertificateChain();
    // 0x06000107  slot 65535  RVA 0x0471FA88
    public System.Nullable<System.DateTime> get_CertificateValidationTime();
    // 0x06000108  slot 65535  RVA 0x0471FA94
    public void set_CertificateValidationTime(System.Nullable<System.DateTime> value);
    // 0x06000109  slot 65535  RVA 0x0471FA9C
    public System.Security.Cryptography.X509Certificates.X509CertificateCollection get_TrustAnchors();
    // 0x0600010A  slot 65535  RVA 0x0471FAA4
    public void set_TrustAnchors(System.Security.Cryptography.X509Certificates.X509CertificateCollection value);
    // 0x0600010B  slot 65535  RVA 0x0471FAAC
    public object get_UserSettings();
    // 0x0600010C  slot 65535  RVA 0x0471FAB4
    public void set_UserSettings(object value);
    // 0x0600010D  slot 65535  RVA 0x0471FABC
    internal string[] get_CertificateSearchPaths();
    // 0x0600010E  slot 65535  RVA 0x0471FAC4
    internal void set_CertificateSearchPaths(string[] value);
    // 0x0600010F  slot 65535  RVA 0x0471FACC
    internal bool get_SendCloseNotify();
    // 0x06000110  slot 65535  RVA 0x0471FAD4
    internal void set_SendCloseNotify(bool value);
    // 0x06000111  slot 65535  RVA 0x0471FAE0
    public System.Nullable<Mono.Security.Interface.TlsProtocols> get_EnabledProtocols();
    // 0x06000112  slot 65535  RVA 0x0471FAE8
    public void set_EnabledProtocols(System.Nullable<Mono.Security.Interface.TlsProtocols> value);
    // 0x06000113  slot 65535  RVA 0x0471FAF0
    public Mono.Security.Interface.CipherSuiteCode[] get_EnabledCiphers();
    // 0x06000114  slot 65535  RVA 0x0471FAF8
    public void set_EnabledCiphers(Mono.Security.Interface.CipherSuiteCode[] value);
    // 0x06000115  slot 65535  RVA 0x0471FB00
    public void .ctor();
    // 0x06000116  slot 65535  RVA 0x0471FB14
    public static Mono.Security.Interface.MonoTlsSettings get_DefaultSettings();
    // 0x06000117  slot 65535  RVA 0x0471FBA4
    public static Mono.Security.Interface.MonoTlsSettings CopyDefaultSettings();
    // 0x06000118  slot 65535  RVA 0x0471FC1C
    public Mono.Security.Interface.ICertificateValidator get_CertificateValidator();
    // 0x06000119  slot 65535  RVA 0x0471FC24
    public Mono.Security.Interface.MonoTlsSettings CloneWithValidator(Mono.Security.Interface.ICertificateValidator validator);
    // 0x0600011A  slot 65535  RVA 0x0471FBC0
    public Mono.Security.Interface.MonoTlsSettings Clone();
    // 0x0600011B  slot 65535  RVA 0x0471FCB0
    private void .ctor(Mono.Security.Interface.MonoTlsSettings other);
    // 0x1700004E
    public T RemoteCertificateValidationCallback { get; set; }
    // 0x1700004F
    public T ClientCertificateSelectionCallback { get; set; }
    // 0x17000050
    public T UseServicePointManagerCallback { get; set; }
    // 0x17000051
    public T CallbackNeedsCertificateChain { get; set; }
    // 0x17000052
    public T CertificateValidationTime { get; set; }
    // 0x17000053
    public T TrustAnchors { get; set; }
    // 0x17000054
    public T UserSettings { get; set; }
    // 0x17000055
    public ArrayType CertificateSearchPaths { get; set; }
    // 0x17000056
    public ReturnType SendCloseNotify { get; set; }
    // 0x17000057
    public FieldType EnabledProtocols { get; set; }
    // 0x17000058
    public FieldType EnabledCiphers { get; set; }
    // 0x17000059
    public ReturnType DefaultSettings { get; set; }
    // 0x1700005A
    public ReturnType CertificateValidator { get; set; }
  }
}

namespace Mono.Security.Interface
{
  // token 0x0200002C
  public sealed class TlsException : System.Exception
  {
    // 0x040001BB
    Mono.Security.Interface.Alert alert;
    // 0x0600011C  slot 65535  RVA 0x047290E0
    public void .ctor(Mono.Security.Interface.Alert alert, string message);
    // 0x0600011D  slot 65535  RVA 0x04729160
    public void .ctor(Mono.Security.Interface.AlertDescription description, string message);
  }
}

namespace Mono.Security.Interface
{
  // token 0x0200002D
  public sealed enum TlsProtocols
  {
    // 0x040001BC
    int value__;
    // 0x040001BD
    Mono.Security.Interface.TlsProtocols Zero;
    // 0x040001BE
    Mono.Security.Interface.TlsProtocols Tls10Client;
    // 0x040001BF
    Mono.Security.Interface.TlsProtocols Tls10Server;
    // 0x040001C0
    Mono.Security.Interface.TlsProtocols Tls10;
    // 0x040001C1
    Mono.Security.Interface.TlsProtocols Tls11Client;
    // 0x040001C2
    Mono.Security.Interface.TlsProtocols Tls11Server;
    // 0x040001C3
    Mono.Security.Interface.TlsProtocols Tls11;
    // 0x040001C4
    Mono.Security.Interface.TlsProtocols Tls12Client;
    // 0x040001C5
    Mono.Security.Interface.TlsProtocols Tls12Server;
    // 0x040001C6
    Mono.Security.Interface.TlsProtocols Tls12;
    // 0x040001C7
    Mono.Security.Interface.TlsProtocols ClientMask;
    // 0x040001C8
    Mono.Security.Interface.TlsProtocols ServerMask;
  }
}

namespace Mono.Security.Cryptography
{
  // token 0x0200002E
  public class ARC4Managed : Mono.Security.Cryptography.RC4
  {
    // 0x040001C9
    byte[] key;
    // 0x040001CA
    byte[] state;
    // 0x040001CB
    byte x;
    // 0x040001CC
    byte y;
    // 0x040001CD
    bool m_disposed;
    // 0x0600011E  slot 65535  RVA 0x04715834
    public void .ctor();
    // 0x0600011F  slot 1  RVA 0x04715954
    protected virtual void Finalize();
    // 0x06000120  slot 5  RVA 0x047159C8
    protected virtual void Dispose(bool disposing);
    // 0x06000121  slot 11  RVA 0x04715A80
    public virtual byte[] get_Key();
    // 0x06000122  slot 12  RVA 0x04715B18
    public virtual void set_Key(byte[] value);
    // 0x06000123  slot 21  RVA 0x04715CEC
    public virtual System.Security.Cryptography.ICryptoTransform CreateEncryptor(byte[] rgbKey, byte[] rgvIV);
    // 0x06000124  slot 23  RVA 0x04715D18
    public virtual System.Security.Cryptography.ICryptoTransform CreateDecryptor(byte[] rgbKey, byte[] rgvIV);
    // 0x06000125  slot 25  RVA 0x04715D50
    public virtual void GenerateIV();
    // 0x06000126  slot 24  RVA 0x04715DB0
    public virtual void GenerateKey();
    // 0x06000127  slot 28  RVA 0x04715E50
    public virtual sealed bool get_CanTransformMultipleBlocks();
    // 0x06000128  slot 26  RVA 0x04715E58
    public virtual sealed int get_InputBlockSize();
    // 0x06000129  slot 27  RVA 0x04715E60
    public virtual sealed int get_OutputBlockSize();
    // 0x0600012A  slot 65535  RVA 0x04715BF8
    private void KeySetup(byte[] key);
    // 0x0600012B  slot 65535  RVA 0x04715E68
    private void CheckInput(byte[] inputBuffer, int inputOffset, int inputCount);
    // 0x0600012C  slot 29  RVA 0x04715FAC
    public virtual sealed int TransformBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset);
    // 0x0600012D  slot 65535  RVA 0x0471610C
    private int InternalTransformBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset);
    // 0x0600012E  slot 30  RVA 0x04716264
    public virtual sealed byte[] TransformFinalBlock(byte[] inputBuffer, int inputOffset, int inputCount);
    // 0x1700005B
    public T Key { get; set; }
    // 0x1700005C
    public T CanTransformMultipleBlocks { get; set; }
    // 0x1700005D
    public T InputBlockSize { get; set; }
    // 0x1700005E
    public T OutputBlockSize { get; set; }
  }
}

namespace Mono.Security.Cryptography
{
  // token 0x0200002F
  public sealed class CryptoConvert
  {
    // 0x0600012F  slot 65535  RVA 0x0471CA9C
    private static int ToInt32LE(byte[] bytes, int offset);
    // 0x06000130  slot 65535  RVA 0x0471CB1C
    private static uint ToUInt32LE(byte[] bytes, int offset);
    // 0x06000131  slot 65535  RVA 0x0471CB9C
    private static byte[] Trim(byte[] array);
    // 0x06000132  slot 65535  RVA 0x0471CC68
    public static System.Security.Cryptography.RSA FromCapiPrivateKeyBlob(byte[] blob);
    // 0x06000133  slot 65535  RVA 0x0471CC70
    public static System.Security.Cryptography.RSA FromCapiPrivateKeyBlob(byte[] blob, int offset);
    // 0x06000134  slot 65535  RVA 0x0471D3C4
    public static string ToHex(byte[] input);
  }
}

namespace Mono.Security.Cryptography
{
  // token 0x02000030
  public sealed class KeyBuilder
  {
    // 0x040001CE
    System.Security.Cryptography.RandomNumberGenerator rng;
    // 0x06000135  slot 65535  RVA 0x0471D51C
    private static System.Security.Cryptography.RandomNumberGenerator get_Rng();
    // 0x06000136  slot 65535  RVA 0x04715DDC
    public static byte[] Key(int size);
    // 0x1700005F
    public T Rng { get; set; }
  }
}

namespace Mono.Security.Cryptography
{
  // token 0x02000031
  public interface MD2 : System.Security.Cryptography.HashAlgorithm
  {
    // 0x06000137  slot 65535  RVA 0x0471D588
    protected void .ctor();
    // 0x06000138  slot 65535  RVA 0x0471D5B4
    public static Mono.Security.Cryptography.MD2 Create();
  }
}

namespace Mono.Security.Cryptography
{
  // token 0x02000032
  public class MD2Managed : Mono.Security.Cryptography.MD2
  {
    // 0x040001CF
    byte[] state;
    // 0x040001D0
    byte[] checksum;
    // 0x040001D1
    byte[] buffer;
    // 0x040001D2
    int count;
    // 0x040001D3
    byte[] x;
    // 0x040001D4
    byte[] PI_SUBST;
    // 0x06000139  slot 65535  RVA 0x0471D6B0
    private byte[] Padding(int nLength);
    // 0x0600013A  slot 65535  RVA 0x0471D608
    public void .ctor();
    // 0x0600013B  slot 16  RVA 0x0471D758
    public virtual void Initialize();
    // 0x0600013C  slot 17  RVA 0x0471D7C4
    protected virtual void HashCore(byte[] array, int ibStart, int cbSize);
    // 0x0600013D  slot 18  RVA 0x0471DB24
    protected virtual byte[] HashFinal();
    // 0x0600013E  slot 65535  RVA 0x0471D898
    private void MD2Transform(byte[] state, byte[] checksum, byte[] block, int index);
    // 0x0600013F  slot 65535  RVA 0x0471DC18
    private static void .cctor();
  }
}

namespace Mono.Security.Cryptography
{
  // token 0x02000033
  public interface MD4 : System.Security.Cryptography.HashAlgorithm
  {
    // 0x06000140  slot 65535  RVA 0x0471DCA8
    protected void .ctor();
    // 0x06000141  slot 65535  RVA 0x0471AD5C
    public static Mono.Security.Cryptography.MD4 Create();
  }
}

namespace Mono.Security.Cryptography
{
  // token 0x02000034
  public class MD4Managed : Mono.Security.Cryptography.MD4
  {
    // 0x040001D5
    uint[] state;
    // 0x040001D6
    byte[] buffer;
    // 0x040001D7
    uint[] count;
    // 0x040001D8
    uint[] x;
    // 0x040001D9
    byte[] digest;
    // 0x06000142  slot 65535  RVA 0x0471DCD4
    public void .ctor();
    // 0x06000143  slot 16  RVA 0x0471DDA8
    public virtual void Initialize();
    // 0x06000144  slot 17  RVA 0x0471DEA0
    protected virtual void HashCore(byte[] array, int ibStart, int cbSize);
    // 0x06000145  slot 18  RVA 0x0471E668
    protected virtual byte[] HashFinal();
    // 0x06000146  slot 65535  RVA 0x0471E87C
    private byte[] Padding(int nLength);
    // 0x06000147  slot 65535  RVA 0x0471E900
    private uint F(uint x, uint y, uint z);
    // 0x06000148  slot 65535  RVA 0x0471E910
    private uint G(uint x, uint y, uint z);
    // 0x06000149  slot 65535  RVA 0x0471E924
    private uint H(uint x, uint y, uint z);
    // 0x0600014A  slot 65535  RVA 0x0471E930
    private uint ROL(uint x, byte n);
    // 0x0600014B  slot 65535  RVA 0x0471E93C
    private void FF(uint a, uint b, uint c, uint d, uint x, byte s);
    // 0x0600014C  slot 65535  RVA 0x0471E964
    private void GG(uint a, uint b, uint c, uint d, uint x, byte s);
    // 0x0600014D  slot 65535  RVA 0x0471E99C
    private void HH(uint a, uint b, uint c, uint d, uint x, byte s);
    // 0x0600014E  slot 65535  RVA 0x0471E778
    private void Encode(byte[] output, uint[] input);
    // 0x0600014F  slot 65535  RVA 0x0471E9CC
    private void Decode(uint[] output, byte[] input, int index);
    // 0x06000150  slot 65535  RVA 0x0471DFE4
    private void MD4Transform(uint[] state, byte[] block, int index);
  }
}

namespace Mono.Security.Cryptography
{
  // token 0x02000035
  public sealed class PKCS1
  {
    // 0x040001DA
    byte[] emptySHA1;
    // 0x040001DB
    byte[] emptySHA256;
    // 0x040001DC
    byte[] emptySHA384;
    // 0x040001DD
    byte[] emptySHA512;
    // 0x06000151  slot 65535  RVA 0x0471FEA4
    internal static System.Security.Cryptography.HashAlgorithm CreateFromName(string name);
    // 0x06000152  slot 65535  RVA 0x04720294
    private static void .cctor();
  }
}

  // token 0x02000037
  public class PrivateKeyInfo
  {
    // 0x040001DE
    int _version;
    // 0x040001DF
    string _algorithm;
    // 0x040001E0
    byte[] _key;
    // 0x040001E1
    System.Collections.ArrayList _list;
    // 0x06000153  slot 65535  RVA 0x04EFE7F0
    public void .ctor();
    // 0x06000154  slot 65535  RVA 0x04EFE85C
    public void .ctor(byte[] data);
    // 0x06000155  slot 65535  RVA 0x04EFEAEC
    public byte[] get_PrivateKey();
    // 0x06000156  slot 65535  RVA 0x04EFE888
    private void Decode(byte[] data);
    // 0x06000157  slot 65535  RVA 0x04EFEB64
    private static byte[] RemoveLeadingZero(byte[] bigInt);
    // 0x06000158  slot 65535  RVA 0x04EFEC0C
    private static byte[] Normalize(byte[] bigInt, int length);
    // 0x06000159  slot 65535  RVA 0x04EFECBC
    public static System.Security.Cryptography.RSA DecodeRSA(byte[] keypair);
    // 0x0600015A  slot 65535  RVA 0x04EFF084
    public static byte[] Encode(System.Security.Cryptography.RSA rsa);
    // 0x0600015B  slot 65535  RVA 0x04EFF284
    public static System.Security.Cryptography.DSA DecodeDSA(byte[] privateKey, System.Security.Cryptography.DSAParameters dsaParameters);
    // 0x0600015C  slot 65535  RVA 0x04EFF3B0
    public static byte[] Encode(System.Security.Cryptography.DSA dsa);
    // 0x0600015D  slot 65535  RVA 0x04EFF400
    public static byte[] Encode(System.Security.Cryptography.AsymmetricAlgorithm aa);
    // 0x17000060
    public T PrivateKey { get; set; }
  }

  // token 0x02000038
  public class EncryptedPrivateKeyInfo
  {
    // 0x040001E2
    string _algorithm;
    // 0x040001E3
    byte[] _salt;
    // 0x040001E4
    int _iterations;
    // 0x040001E5
    byte[] _data;
    // 0x0600015E  slot 65535  RVA 0x04EFE3C0
    public void .ctor();
    // 0x0600015F  slot 65535  RVA 0x04EFE3C8
    public void .ctor(byte[] data);
    // 0x06000160  slot 65535  RVA 0x04EFE6A8
    public string get_Algorithm();
    // 0x06000161  slot 65535  RVA 0x04EFE6B0
    public byte[] get_EncryptedData();
    // 0x06000162  slot 65535  RVA 0x04EFE728
    public byte[] get_Salt();
    // 0x06000163  slot 65535  RVA 0x04EFE7E8
    public int get_IterationCount();
    // 0x06000164  slot 65535  RVA 0x04EFE3F8
    private void Decode(byte[] data);
    // 0x17000061
    public T Algorithm { get; set; }
    // 0x17000062
    public T EncryptedData { get; set; }
    // 0x17000063
    public T Salt { get; set; }
    // 0x17000064
    public T IterationCount { get; set; }
  }

namespace Mono.Security.Cryptography
{
  // token 0x02000036
  public sealed class PKCS8
  {
  }
}

namespace Mono.Security.Cryptography
{
  // token 0x02000039
  public interface RC4 : System.Security.Cryptography.SymmetricAlgorithm
  {
    // 0x040001E6
    System.Security.Cryptography.KeySizes[] s_legalBlockSizes;
    // 0x040001E7
    System.Security.Cryptography.KeySizes[] s_legalKeySizes;
    // 0x06000165  slot 65535  RVA 0x047158C0
    public void .ctor();
    // 0x06000166  slot 9  RVA 0x04727F6C
    public virtual byte[] get_IV();
    // 0x06000167  slot 10  RVA 0x04727FB4
    public virtual void set_IV(byte[] value);
    // 0x06000168  slot 65535  RVA 0x04727CBC
    public static Mono.Security.Cryptography.RC4 Create();
    // 0x06000169  slot 65535  RVA 0x04727FB8
    private static void .cctor();
    // 0x17000065
    public T IV { get; set; }
  }
}

  // token 0x0200003B
  public sealed class KeyGeneratedEventHandler : System.MulticastDelegate
  {
    // 0x0600016F  slot 65535  RVA 0x04EFF528
    public void .ctor(object object, System.IntPtr method);
    // 0x06000170  slot 13  RVA 0x04EFF588
    public virtual void Invoke(object sender, System.EventArgs e);
    // 0x06000171  slot 14  RVA 0x04EFF91C
    public virtual System.IAsyncResult BeginInvoke(object sender, System.EventArgs e, System.AsyncCallback callback, object object);
    // 0x06000172  slot 15  RVA 0x04EFF94C
    public virtual void EndInvoke(System.IAsyncResult result);
  }

namespace Mono.Security.Cryptography
{
  // token 0x0200003A
  public class RSAManaged : System.Security.Cryptography.RSA
  {
    // 0x040001E8
    bool isCRTpossible;
    // 0x040001E9
    bool keypairGenerated;
    // 0x040001EA
    bool m_disposed;
    // 0x040001EB
    Mono.Math.BigInteger d;
    // 0x040001EC
    Mono.Math.BigInteger p;
    // 0x040001ED
    Mono.Math.BigInteger q;
    // 0x040001EE
    Mono.Math.BigInteger dp;
    // 0x040001EF
    Mono.Math.BigInteger dq;
    // 0x040001F0
    Mono.Math.BigInteger qInv;
    // 0x040001F1
    Mono.Math.BigInteger n;
    // 0x040001F2
    Mono.Math.BigInteger e;
    // 0x040001F3
    KeyGeneratedEventHandler KeyGenerated;
    // 0x0600016A  slot 65535  RVA 0x0472811C
    private void GenerateKeyPair();
    // 0x0600016B  slot 65535  RVA 0x047283D8
    public bool get_PublicOnly();
    // 0x0600016C  slot 10  RVA 0x04728498
    public virtual System.Security.Cryptography.RSAParameters ExportParameters(bool includePrivateParameters);
    // 0x0600016D  slot 11  RVA 0x047288B0
    public virtual void ImportParameters(System.Security.Cryptography.RSAParameters parameters);
    // 0x0600016E  slot 65535  RVA 0x047287F4
    private byte[] GetPaddedValue(Mono.Math.BigInteger value, int length);
    // 0x17000066
    public T PublicOnly { get; set; }
  }
}

namespace Mono.Security.Authenticode
{
  // token 0x0200003C
  public class PrivateKey
  {
    // 0x040001F4
    bool encrypted;
    // 0x040001F5
    System.Security.Cryptography.RSA rsa;
    // 0x040001F6
    bool weak;
    // 0x040001F7
    int keyType;
    // 0x06000173  slot 65535  RVA 0x047275FC
    public void .ctor(byte[] data, string password);
    // 0x06000174  slot 65535  RVA 0x04727B90
    public System.Security.Cryptography.RSA get_RSA();
    // 0x06000175  slot 65535  RVA 0x04727B98
    private byte[] DeriveKey(byte[] salt, string password);
    // 0x06000176  slot 65535  RVA 0x047276D8
    private bool Decode(byte[] pvk, string password);
    // 0x06000177  slot 65535  RVA 0x04727D10
    public static Mono.Security.Authenticode.PrivateKey CreateFromFile(string filename);
    // 0x06000178  slot 65535  RVA 0x04727D18
    public static Mono.Security.Authenticode.PrivateKey CreateFromFile(string filename, string password);
    // 0x17000067
    public T RSA { get; set; }
  }
}

  // token 0x0200003E
  public sealed enum Sign
  {
    // 0x040001FC
    int value__;
    // 0x040001FD
    Sign Negative;
    // 0x040001FE
    Sign Zero;
    // 0x040001FF
    Sign Positive;
  }

  // token 0x0200003F
  public sealed class ModulusRing
  {
    // 0x04000200
    Mono.Math.BigInteger mod;
    // 0x04000201
    Mono.Math.BigInteger constant;
    // 0x060001A2  slot 65535  RVA 0x04EFCA9C
    public void .ctor(Mono.Math.BigInteger modulus);
    // 0x060001A3  slot 65535  RVA 0x04EFCDB4
    public void BarrettReduction(Mono.Math.BigInteger x);
    // 0x060001A4  slot 65535  RVA 0x04EFD050
    public Mono.Math.BigInteger Multiply(Mono.Math.BigInteger a, Mono.Math.BigInteger b);
    // 0x060001A5  slot 65535  RVA 0x04EFCB90
    public Mono.Math.BigInteger Difference(Mono.Math.BigInteger a, Mono.Math.BigInteger b);
    // 0x060001A6  slot 65535  RVA 0x04EFD234
    public Mono.Math.BigInteger Pow(Mono.Math.BigInteger a, Mono.Math.BigInteger k);
    // 0x060001A7  slot 65535  RVA 0x04EFD364
    public Mono.Math.BigInteger Pow(uint b, Mono.Math.BigInteger exp);
  }

  // token 0x02000040
  private sealed class Kernel
  {
    // 0x060001A8  slot 65535  RVA 0x04EFB0CC
    public static Mono.Math.BigInteger Subtract(Mono.Math.BigInteger big, Mono.Math.BigInteger small);
    // 0x060001A9  slot 65535  RVA 0x04EFB298
    public static void MinusEq(Mono.Math.BigInteger big, Mono.Math.BigInteger small);
    // 0x060001AA  slot 65535  RVA 0x04EFB3B8
    public static void PlusEq(Mono.Math.BigInteger bi1, Mono.Math.BigInteger bi2);
    // 0x060001AB  slot 65535  RVA 0x04EFB544
    public static Sign Compare(Mono.Math.BigInteger bi1, Mono.Math.BigInteger bi2);
    // 0x060001AC  slot 65535  RVA 0x04EFB694
    public static uint SingleByteDivideInPlace(Mono.Math.BigInteger n, uint d);
    // 0x060001AD  slot 65535  RVA 0x04EFB730
    public static uint DwordMod(Mono.Math.BigInteger n, uint d);
    // 0x060001AE  slot 65535  RVA 0x04EFB7A8
    public static Mono.Math.BigInteger[] DwordDivMod(Mono.Math.BigInteger n, uint d);
    // 0x060001AF  slot 65535  RVA 0x04EFB96C
    public static Mono.Math.BigInteger[] multiByteDivide(Mono.Math.BigInteger bi1, Mono.Math.BigInteger bi2);
    // 0x060001B0  slot 65535  RVA 0x04EFBE74
    public static Mono.Math.BigInteger LeftShift(Mono.Math.BigInteger bi, int n);
    // 0x060001B1  slot 65535  RVA 0x04EFC070
    public static Mono.Math.BigInteger RightShift(Mono.Math.BigInteger bi, int n);
    // 0x060001B2  slot 65535  RVA 0x04EFC238
    public static void Multiply(uint[] x, uint xOffset, uint xLen, uint[] y, uint yOffset, uint yLen, uint[] d, uint dOffset);
    // 0x060001B3  slot 65535  RVA 0x04EFC334
    public static void MultiplyMod2p32pmod(uint[] x, int xOffset, int xLen, uint[] y, int yOffest, int yLen, uint[] d, int dOffset, int mod);
    // 0x060001B4  slot 65535  RVA 0x04EFC464
    public static uint modInverse(Mono.Math.BigInteger bi, uint modulus);
    // 0x060001B5  slot 65535  RVA 0x04EFC534
    public static Mono.Math.BigInteger modInverse(Mono.Math.BigInteger bi, Mono.Math.BigInteger modulus);
  }

namespace Mono.Math
{
  // token 0x0200003D
  public class BigInteger
  {
    // 0x040001F8
    uint length;
    // 0x040001F9
    uint[] data;
    // 0x040001FA
    uint[] smallPrimes;
    // 0x040001FB
    System.Security.Cryptography.RandomNumberGenerator rng;
    // 0x06000179  slot 65535  RVA 0x04718434
    public void .ctor(Sign sign, uint len);
    // 0x0600017A  slot 65535  RVA 0x047184AC
    public void .ctor(Mono.Math.BigInteger bi);
    // 0x0600017B  slot 65535  RVA 0x04718558
    public void .ctor(Mono.Math.BigInteger bi, uint len);
    // 0x0600017C  slot 65535  RVA 0x0471863C
    public void .ctor(byte[] inData);
    // 0x0600017D  slot 65535  RVA 0x04718938
    public void .ctor(uint ui);
    // 0x0600017E  slot 65535  RVA 0x047189CC
    public static Mono.Math.BigInteger op_Implicit(uint value);
    // 0x0600017F  slot 65535  RVA 0x04718A28
    public static Mono.Math.BigInteger op_Implicit(int value);
    // 0x06000180  slot 65535  RVA 0x04718AD0
    public static Mono.Math.BigInteger op_Subtraction(Mono.Math.BigInteger bi1, Mono.Math.BigInteger bi2);
    // 0x06000181  slot 65535  RVA 0x04718CD8
    public static uint op_Modulus(Mono.Math.BigInteger bi, uint ui);
    // 0x06000182  slot 65535  RVA 0x04718CE0
    public static Mono.Math.BigInteger op_Modulus(Mono.Math.BigInteger bi1, Mono.Math.BigInteger bi2);
    // 0x06000183  slot 65535  RVA 0x04718D1C
    public static Mono.Math.BigInteger op_Division(Mono.Math.BigInteger bi1, Mono.Math.BigInteger bi2);
    // 0x06000184  slot 65535  RVA 0x04718D54
    public static Mono.Math.BigInteger op_Multiply(Mono.Math.BigInteger bi1, Mono.Math.BigInteger bi2);
    // 0x06000185  slot 65535  RVA 0x04718F28
    public static Mono.Math.BigInteger op_LeftShift(Mono.Math.BigInteger bi1, int shiftVal);
    // 0x06000186  slot 65535  RVA 0x04718F30
    public static Mono.Math.BigInteger op_RightShift(Mono.Math.BigInteger bi1, int shiftVal);
    // 0x06000187  slot 65535  RVA 0x04718F38
    private static System.Security.Cryptography.RandomNumberGenerator get_Rng();
    // 0x06000188  slot 65535  RVA 0x04718FFC
    public static Mono.Math.BigInteger GenerateRandom(int bits, System.Security.Cryptography.RandomNumberGenerator rng);
    // 0x06000189  slot 65535  RVA 0x0471918C
    public static Mono.Math.BigInteger GenerateRandom(int bits);
    // 0x0600018A  slot 65535  RVA 0x047191F4
    public int BitCount();
    // 0x0600018B  slot 65535  RVA 0x04719274
    public bool TestBit(int bitNum);
    // 0x0600018C  slot 65535  RVA 0x0471931C
    public void SetBit(uint bitNum);
    // 0x0600018D  slot 65535  RVA 0x04719324
    public void SetBit(uint bitNum, bool value);
    // 0x0600018E  slot 65535  RVA 0x0471938C
    public int LowestSetBit();
    // 0x0600018F  slot 65535  RVA 0x04719414
    public byte[] GetBytes();
    // 0x06000190  slot 65535  RVA 0x04718C60
    public static bool op_Equality(Mono.Math.BigInteger bi1, uint ui);
    // 0x06000191  slot 65535  RVA 0x04719558
    public static bool op_Inequality(Mono.Math.BigInteger bi1, uint ui);
    // 0x06000192  slot 65535  RVA 0x047195D0
    public static bool op_Equality(Mono.Math.BigInteger bi1, Mono.Math.BigInteger bi2);
    // 0x06000193  slot 65535  RVA 0x047196A0
    public static bool op_Inequality(Mono.Math.BigInteger bi1, Mono.Math.BigInteger bi2);
    // 0x06000194  slot 65535  RVA 0x04719770
    public static bool op_GreaterThan(Mono.Math.BigInteger bi1, Mono.Math.BigInteger bi2);
    // 0x06000195  slot 65535  RVA 0x04719790
    public static bool op_LessThan(Mono.Math.BigInteger bi1, Mono.Math.BigInteger bi2);
    // 0x06000196  slot 65535  RVA 0x047197AC
    public static bool op_GreaterThanOrEqual(Mono.Math.BigInteger bi1, Mono.Math.BigInteger bi2);
    // 0x06000197  slot 65535  RVA 0x047197CC
    public static bool op_LessThanOrEqual(Mono.Math.BigInteger bi1, Mono.Math.BigInteger bi2);
    // 0x06000198  slot 65535  RVA 0x047197EC
    public string ToString(uint radix);
    // 0x06000199  slot 65535  RVA 0x04719848
    public string ToString(uint radix, string characterSet);
    // 0x0600019A  slot 65535  RVA 0x047188D4
    private void Normalize();
    // 0x0600019B  slot 2  RVA 0x04719A78
    public virtual int GetHashCode();
    // 0x0600019C  slot 3  RVA 0x04719ADC
    public virtual string ToString();
    // 0x0600019D  slot 0  RVA 0x04719AE4
    public virtual bool Equals(object o);
    // 0x0600019E  slot 65535  RVA 0x04719C50
    public Mono.Math.BigInteger ModInverse(Mono.Math.BigInteger modulus);
    // 0x0600019F  slot 65535  RVA 0x04719C58
    public static Mono.Math.BigInteger GeneratePseudoPrime(int bits);
    // 0x060001A0  slot 65535  RVA 0x04719CD0
    public void Incr2();
    // 0x060001A1  slot 65535  RVA 0x04719DA0
    private static void .cctor();
    // 0x17000068
    public FieldType Rng { get; set; }
  }
}

namespace Mono.Math.Prime
{
  // token 0x02000041
  public sealed enum ConfidenceFactor
  {
    // 0x04000202
    int value__;
    // 0x04000203
    Mono.Math.Prime.ConfidenceFactor ExtraLow;
    // 0x04000204
    Mono.Math.Prime.ConfidenceFactor Low;
    // 0x04000205
    Mono.Math.Prime.ConfidenceFactor Medium;
    // 0x04000206
    Mono.Math.Prime.ConfidenceFactor High;
    // 0x04000207
    Mono.Math.Prime.ConfidenceFactor ExtraHigh;
    // 0x04000208
    Mono.Math.Prime.ConfidenceFactor Provable;
  }
}

namespace Mono.Math.Prime
{
  // token 0x02000042
  public sealed class PrimalityTest : System.MulticastDelegate
  {
    // 0x060001B6  slot 65535  RVA 0x04726C24
    public void .ctor(object object, System.IntPtr method);
    // 0x060001B7  slot 13  RVA 0x04726C84
    public virtual bool Invoke(Mono.Math.BigInteger bi, Mono.Math.Prime.ConfidenceFactor confidence);
    // 0x060001B8  slot 14  RVA 0x04727024
    public virtual System.IAsyncResult BeginInvoke(Mono.Math.BigInteger bi, Mono.Math.Prime.ConfidenceFactor confidence, System.AsyncCallback callback, object object);
    // 0x060001B9  slot 15  RVA 0x047270BC
    public virtual bool EndInvoke(System.IAsyncResult result);
  }
}

namespace Mono.Math.Prime
{
  // token 0x02000043
  public sealed class PrimalityTests
  {
    // 0x060001BA  slot 65535  RVA 0x047270E8
    private static int GetSPPRounds(Mono.Math.BigInteger bi, Mono.Math.Prime.ConfidenceFactor confidence);
    // 0x060001BB  slot 65535  RVA 0x0472727C
    public static bool RabinMillerTest(Mono.Math.BigInteger n, Mono.Math.Prime.ConfidenceFactor confidence);
  }
}

namespace Mono.Math.Prime.Generator
{
  // token 0x02000044
  public interface PrimeGeneratorBase
  {
    // 0x060001BC  slot 4  RVA 0x04727574
    public virtual Mono.Math.Prime.ConfidenceFactor get_Confidence();
    // 0x060001BD  slot 5  RVA 0x0472757C
    public virtual Mono.Math.Prime.PrimalityTest get_PrimalityTest();
    // 0x060001BE  slot 6  RVA 0x047275EC
    public virtual int get_TrialDivisionBounds();
    // 0x060001BF  slot 7  no body
    public virtual Mono.Math.BigInteger GenerateNewPrime(int bits);
    // 0x060001C0  slot 65535  RVA 0x047275F4
    protected void .ctor();
    // 0x17000069
    public T Confidence { get; set; }
    // 0x1700006A
    public T PrimalityTest { get; set; }
    // 0x1700006B
    public T TrialDivisionBounds { get; set; }
  }
}

namespace Mono.Math.Prime.Generator
{
  // token 0x02000045
  public class SequentialSearchPrimeGeneratorBase : Mono.Math.Prime.Generator.PrimeGeneratorBase
  {
    // 0x060001C1  slot 8  RVA 0x04728D48
    protected virtual Mono.Math.BigInteger GenerateSearchBase(int bits, object context);
    // 0x060001C2  slot 7  RVA 0x04728DC8
    public virtual Mono.Math.BigInteger GenerateNewPrime(int bits);
    // 0x060001C3  slot 9  RVA 0x04728DD8
    public virtual Mono.Math.BigInteger GenerateNewPrime(int bits, object context);
    // 0x060001C4  slot 10  RVA 0x047290D8
    protected virtual bool IsPrimeAcceptable(Mono.Math.BigInteger bi, object context);
    // 0x060001C5  slot 65535  RVA 0x04719CC8
    public void .ctor();
  }
}

  // token 0x02000047
  private sealed struct __StaticArrayInitTypeSize=3
  {
  }

  // token 0x02000048
  private sealed struct __StaticArrayInitTypeSize=9
  {
  }

  // token 0x02000049
  private sealed struct __StaticArrayInitTypeSize=10
  {
  }

  // token 0x0200004A
  private sealed struct __StaticArrayInitTypeSize=14
  {
  }

  // token 0x0200004B
  private sealed struct __StaticArrayInitTypeSize=20
  {
  }

  // token 0x0200004C
  private sealed struct __StaticArrayInitTypeSize=32
  {
  }

  // token 0x0200004D
  private sealed struct __StaticArrayInitTypeSize=48
  {
  }

  // token 0x0200004E
  private sealed struct __StaticArrayInitTypeSize=64
  {
  }

  // token 0x0200004F
  private sealed struct __StaticArrayInitTypeSize=256
  {
  }

  // token 0x02000050
  private sealed struct __StaticArrayInitTypeSize=3132
  {
  }

  // token 0x02000046
  internal sealed class <PrivateImplementationDetails>
  {
    // 0x04000209
    __StaticArrayInitTypeSize=3 12D04472A8285260EA12FD3813CDFA9F2D2B548C;
    // 0x0400020A
    __StaticArrayInitTypeSize=3 13A35EF1A549297C70E2AD46045BBD2ECA17852D;
    // 0x0400020B
    long 16968835DEF6DD3BB86EABA9DEC53BF41851CD6D;
    // 0x0400020C
    __StaticArrayInitTypeSize=3 1A84029C80CB5518379F199F53FF08A7B764F8FD;
    // 0x0400020D
    __StaticArrayInitTypeSize=3 235D99572263B22ADFEE10FDA0C25E12F4D94FFC;
    // 0x0400020E
    __StaticArrayInitTypeSize=14 2D3CF0F15AC2DDEC2956EA1B7BBE43FB8B923130;
    // 0x0400020F
    __StaticArrayInitTypeSize=64 320B018758ECE3752FFEDBAEB1A6DB67C80B9359;
    // 0x04000210
    __StaticArrayInitTypeSize=3 3E3442C7396F3F2BB4C7348F4A2074C7DC677D68;
    // 0x04000211
    __StaticArrayInitTypeSize=48 4E3B533C39447AAEB59A8E48FABD7E15B5B5D195;
    // 0x04000212
    __StaticArrayInitTypeSize=10 56DFA5053B3131883637F53219E7D88CCEF35949;
    // 0x04000213
    __StaticArrayInitTypeSize=9 6D49C9D487D7AD3491ECE08732D68A593CC2038D;
    // 0x04000214
    __StaticArrayInitTypeSize=3132 6E5DC824F803F8565AF31B42199DAE39FE7F4EA9;
    // 0x04000215
    long 6FA00AC9FFFD87F82A38A7F9ECC8134F4A7052AF;
    // 0x04000216
    __StaticArrayInitTypeSize=3 736D39815215889F11249D9958F6ED12D37B9F57;
    // 0x04000217
    __StaticArrayInitTypeSize=3 86F4F563FA2C61798AE6238D789139739428463A;
    // 0x04000218
    __StaticArrayInitTypeSize=3 97FB30C84FF4A41CD4625B44B2940BFC8DB43003;
    // 0x04000219
    __StaticArrayInitTypeSize=64 9A9C3962CD4753376E3507C8CB5FD8FCC4B4EDB5;
    // 0x0400021A
    __StaticArrayInitTypeSize=3 9BB00D1FCCBAF03165447FC8028E7CA07CA9FE88;
    // 0x0400021B
    __StaticArrayInitTypeSize=3 A323DB0813C4D072957BA6FDA79D9776674CD06B;
    // 0x0400021C
    long AEA5F1CC5CFE1660539EDD691FE017F775F63A0D;
    // 0x0400021D
    __StaticArrayInitTypeSize=20 BE1BDEC0AA74B4DCB079943E70528096CCA985F8;
    // 0x0400021E
    __StaticArrayInitTypeSize=3 BF477463CE2F5EF38FC4C644BBBF4DF109E7670A;
    // 0x0400021F
    __StaticArrayInitTypeSize=64 CF0B42666EF5E37EDEA0AB8E173E42C196D03814;
    // 0x04000220
    __StaticArrayInitTypeSize=32 D28E8ABDBD777A482CE0EE5C24814ACAE52AABFE;
    // 0x04000221
    __StaticArrayInitTypeSize=256 D2C5BAE967587C6F3D9F2C4551911E0575A1101F;
    // 0x04000222
    __StaticArrayInitTypeSize=64 E75835D001C843F156FBA01B001DFE1B8029AC17;
    // 0x04000223
    __StaticArrayInitTypeSize=10 EC5BB4F59D4B9B2E9ECD3904D44A8275F23AFB11;
    // 0x04000224
    __StaticArrayInitTypeSize=3 EC83FB16C20052BEE2B4025159BC2ED45C9C70C3;
    // 0x060001C6  slot 65535  RVA 0x047157B4
    internal static uint ComputeStringHash(string s);
  }