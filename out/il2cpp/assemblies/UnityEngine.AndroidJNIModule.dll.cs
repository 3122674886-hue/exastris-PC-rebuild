// UnityEngine.AndroidJNIModule.dll (24 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace UnityEngine
{
  // token 0x02000002
  public sealed struct jvalue
  {
    // 0x04000001
    bool z;
    // 0x04000002
    sbyte b;
    // 0x04000003
    char c;
    // 0x04000004
    short s;
    // 0x04000005
    int i;
    // 0x04000006
    long j;
    // 0x04000007
    float f;
    // 0x04000008
    double d;
    // 0x04000009
    System.IntPtr l;
  }
}

namespace UnityEngine
{
  // token 0x02000003
  public sealed interface AndroidJNIHelper
  {
    // 0x06000001  slot 65535  RVA 0x04EA42CC
    public static bool get_debug();
    // 0x06000002  slot 65535  RVA 0x04EA4300
    public static void set_debug(bool value);
    // 0x06000003  slot 65535  RVA 0x04EA4340
    public static System.IntPtr GetConstructorID(System.IntPtr javaClass);
    // 0x06000004  slot 65535  RVA 0x04EA438C
    public static System.IntPtr GetConstructorID(System.IntPtr javaClass, string signature);
    // 0x06000005  slot 65535  RVA 0x04EA4554
    public static System.IntPtr GetMethodID(System.IntPtr javaClass, string methodName);
    // 0x06000006  slot 65535  RVA 0x04EA45BC
    public static System.IntPtr GetMethodID(System.IntPtr javaClass, string methodName, string signature);
    // 0x06000007  slot 65535  RVA 0x04EA45B4
    public static System.IntPtr GetMethodID(System.IntPtr javaClass, string methodName, string signature, bool isStatic);
    // 0x06000008  slot 65535  RVA 0x04EA4798
    public static System.IntPtr GetFieldID(System.IntPtr javaClass, string fieldName);
    // 0x06000009  slot 65535  RVA 0x04EA4800
    public static System.IntPtr GetFieldID(System.IntPtr javaClass, string fieldName, string signature);
    // 0x0600000A  slot 65535  RVA 0x04EA47F8
    public static System.IntPtr GetFieldID(System.IntPtr javaClass, string fieldName, string signature, bool isStatic);
    // 0x0600000B  slot 65535  RVA 0x04EA4B08
    public static System.IntPtr CreateJavaRunnable(UnityEngine.AndroidJavaRunnable jrunnable);
    // 0x0600000C  slot 65535  RVA 0x04EA4B68
    public static System.IntPtr CreateJavaProxy(UnityEngine.AndroidJavaProxy proxy);
    // 0x0600000D  slot 65535  RVA 0x04EA4CC8
    public static System.IntPtr ConvertToJNIArray(System.Array array);
    // 0x0600000E  slot 65535  RVA 0x04EA5688
    public static UnityEngine.jvalue[] CreateJNIArgArray(object[] args);
    // 0x0600000F  slot 65535  RVA 0x04EA5C70
    public static void DeleteJNIArgArray(object[] args, UnityEngine.jvalue[] jniArgs);
    // 0x06000010  slot 65535  RVA 0x04EA5DE8
    public static System.IntPtr GetConstructorID(System.IntPtr jclass, object[] args);
    // 0x06000011  slot 65535  RVA 0x04EA5E40
    public static System.IntPtr GetMethodID(System.IntPtr jclass, string methodName, object[] args, bool isStatic);
    // 0x06000012  slot 65535  RVA 0x04EA5EC8
    public static string GetSignature(object obj);
    // 0x06000013  slot 65535  RVA 0x04EA6CF4
    public static string GetSignature(object[] args);
    // 0x06000014  slot 65535  no body
    public static ArrayType ConvertFromJNIArray(System.IntPtr array);
    // 0x06000015  slot 65535  no body
    public static System.IntPtr GetMethodID(System.IntPtr jclass, string methodName, object[] args, bool isStatic);
    // 0x06000016  slot 65535  no body
    public static System.IntPtr GetFieldID(System.IntPtr jclass, string fieldName, bool isStatic);
    // 0x06000017  slot 65535  no body
    public static string GetSignature(object[] args);
    // 0x17000001
    public T debug { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000004
  public sealed interface AndroidJNI
  {
    // 0x06000018  slot 65535  RVA 0x04EA1194
    public static int AttachCurrentThread();
    // 0x06000019  slot 65535  RVA 0x04EA11C8
    public static int DetachCurrentThread();
    // 0x0600001A  slot 65535  RVA 0x04EA11FC
    public static int GetVersion();
    // 0x0600001B  slot 65535  RVA 0x04EA1230
    public static System.IntPtr FindClass(string name);
    // 0x0600001C  slot 65535  RVA 0x04EA1270
    public static System.IntPtr FromReflectedMethod(System.IntPtr refMethod);
    // 0x0600001D  slot 65535  RVA 0x04EA12B0
    public static System.IntPtr FromReflectedField(System.IntPtr refField);
    // 0x0600001E  slot 65535  RVA 0x04EA12F0
    public static System.IntPtr ToReflectedMethod(System.IntPtr clazz, System.IntPtr methodID, bool isStatic);
    // 0x0600001F  slot 65535  RVA 0x04EA1348
    public static System.IntPtr ToReflectedField(System.IntPtr clazz, System.IntPtr fieldID, bool isStatic);
    // 0x06000020  slot 65535  RVA 0x04EA13A0
    public static System.IntPtr GetSuperclass(System.IntPtr clazz);
    // 0x06000021  slot 65535  RVA 0x04EA13E0
    public static bool IsAssignableFrom(System.IntPtr clazz1, System.IntPtr clazz2);
    // 0x06000022  slot 65535  RVA 0x04EA1430
    public static int Throw(System.IntPtr obj);
    // 0x06000023  slot 65535  RVA 0x04EA1470
    public static int ThrowNew(System.IntPtr clazz, string message);
    // 0x06000024  slot 65535  RVA 0x04EA14C0
    public static System.IntPtr ExceptionOccurred();
    // 0x06000025  slot 65535  RVA 0x04EA14F4
    public static void ExceptionDescribe();
    // 0x06000026  slot 65535  RVA 0x04EA1528
    public static void ExceptionClear();
    // 0x06000027  slot 65535  RVA 0x04EA155C
    public static void FatalError(string message);
    // 0x06000028  slot 65535  RVA 0x04EA159C
    public static int PushLocalFrame(int capacity);
    // 0x06000029  slot 65535  RVA 0x04EA15DC
    public static System.IntPtr PopLocalFrame(System.IntPtr ptr);
    // 0x0600002A  slot 65535  RVA 0x04EA161C
    public static System.IntPtr NewGlobalRef(System.IntPtr obj);
    // 0x0600002B  slot 65535  RVA 0x04EA165C
    public static void DeleteGlobalRef(System.IntPtr obj);
    // 0x0600002C  slot 65535  RVA 0x04EA169C
    public static System.IntPtr NewWeakGlobalRef(System.IntPtr obj);
    // 0x0600002D  slot 65535  RVA 0x04EA16DC
    public static void DeleteWeakGlobalRef(System.IntPtr obj);
    // 0x0600002E  slot 65535  RVA 0x04EA171C
    public static System.IntPtr NewLocalRef(System.IntPtr obj);
    // 0x0600002F  slot 65535  RVA 0x04EA175C
    public static void DeleteLocalRef(System.IntPtr obj);
    // 0x06000030  slot 65535  RVA 0x04EA179C
    public static bool IsSameObject(System.IntPtr obj1, System.IntPtr obj2);
    // 0x06000031  slot 65535  RVA 0x04EA17EC
    public static int EnsureLocalCapacity(int capacity);
    // 0x06000032  slot 65535  RVA 0x04EA182C
    public static System.IntPtr AllocObject(System.IntPtr clazz);
    // 0x06000033  slot 65535  RVA 0x04EA186C
    public static System.IntPtr NewObject(System.IntPtr clazz, System.IntPtr methodID, UnityEngine.jvalue[] args);
    // 0x06000034  slot 65535  RVA 0x04EA18C4
    public static System.IntPtr GetObjectClass(System.IntPtr obj);
    // 0x06000035  slot 65535  RVA 0x04EA1904
    public static bool IsInstanceOf(System.IntPtr obj, System.IntPtr clazz);
    // 0x06000036  slot 65535  RVA 0x04EA1954
    public static System.IntPtr GetMethodID(System.IntPtr clazz, string name, string sig);
    // 0x06000037  slot 65535  RVA 0x04EA19AC
    public static System.IntPtr GetFieldID(System.IntPtr clazz, string name, string sig);
    // 0x06000038  slot 65535  RVA 0x04EA1A04
    public static System.IntPtr GetStaticMethodID(System.IntPtr clazz, string name, string sig);
    // 0x06000039  slot 65535  RVA 0x04EA1A5C
    public static System.IntPtr GetStaticFieldID(System.IntPtr clazz, string name, string sig);
    // 0x0600003A  slot 65535  RVA 0x04EA1AB4
    public static System.IntPtr NewString(string chars);
    // 0x0600003B  slot 65535  RVA 0x04EA1AF4
    private static System.IntPtr NewStringFromStr(string chars);
    // 0x0600003C  slot 65535  RVA 0x04EA1B34
    public static System.IntPtr NewString(char[] chars);
    // 0x0600003D  slot 65535  RVA 0x04EA1B74
    public static System.IntPtr NewStringUTF(string bytes);
    // 0x0600003E  slot 65535  RVA 0x04EA1BB4
    public static string GetStringChars(System.IntPtr str);
    // 0x0600003F  slot 65535  RVA 0x04EA1BF4
    public static int GetStringLength(System.IntPtr str);
    // 0x06000040  slot 65535  RVA 0x04EA1C34
    public static int GetStringUTFLength(System.IntPtr str);
    // 0x06000041  slot 65535  RVA 0x04EA1C74
    public static string GetStringUTFChars(System.IntPtr str);
    // 0x06000042  slot 65535  RVA 0x04EA1CB4
    public static string CallStringMethod(System.IntPtr obj, System.IntPtr methodID, UnityEngine.jvalue[] args);
    // 0x06000043  slot 65535  RVA 0x04EA1D0C
    public static System.IntPtr CallObjectMethod(System.IntPtr obj, System.IntPtr methodID, UnityEngine.jvalue[] args);
    // 0x06000044  slot 65535  RVA 0x04EA1D64
    public static int CallIntMethod(System.IntPtr obj, System.IntPtr methodID, UnityEngine.jvalue[] args);
    // 0x06000045  slot 65535  RVA 0x04EA1DBC
    public static bool CallBooleanMethod(System.IntPtr obj, System.IntPtr methodID, UnityEngine.jvalue[] args);
    // 0x06000046  slot 65535  RVA 0x04EA1E14
    public static short CallShortMethod(System.IntPtr obj, System.IntPtr methodID, UnityEngine.jvalue[] args);
    // 0x06000047  slot 65535  RVA 0x04EA1E6C
    public static byte CallByteMethod(System.IntPtr obj, System.IntPtr methodID, UnityEngine.jvalue[] args);
    // 0x06000048  slot 65535  RVA 0x04EA1EC4
    public static sbyte CallSByteMethod(System.IntPtr obj, System.IntPtr methodID, UnityEngine.jvalue[] args);
    // 0x06000049  slot 65535  RVA 0x04EA1F1C
    public static char CallCharMethod(System.IntPtr obj, System.IntPtr methodID, UnityEngine.jvalue[] args);
    // 0x0600004A  slot 65535  RVA 0x04EA1F74
    public static float CallFloatMethod(System.IntPtr obj, System.IntPtr methodID, UnityEngine.jvalue[] args);
    // 0x0600004B  slot 65535  RVA 0x04EA1FCC
    public static double CallDoubleMethod(System.IntPtr obj, System.IntPtr methodID, UnityEngine.jvalue[] args);
    // 0x0600004C  slot 65535  RVA 0x04EA2024
    public static long CallLongMethod(System.IntPtr obj, System.IntPtr methodID, UnityEngine.jvalue[] args);
    // 0x0600004D  slot 65535  RVA 0x04EA207C
    public static void CallVoidMethod(System.IntPtr obj, System.IntPtr methodID, UnityEngine.jvalue[] args);
    // 0x0600004E  slot 65535  RVA 0x04EA20D4
    public static string GetStringField(System.IntPtr obj, System.IntPtr fieldID);
    // 0x0600004F  slot 65535  RVA 0x04EA2124
    public static System.IntPtr GetObjectField(System.IntPtr obj, System.IntPtr fieldID);
    // 0x06000050  slot 65535  RVA 0x04EA2174
    public static bool GetBooleanField(System.IntPtr obj, System.IntPtr fieldID);
    // 0x06000051  slot 65535  RVA 0x04EA21C4
    public static byte GetByteField(System.IntPtr obj, System.IntPtr fieldID);
    // 0x06000052  slot 65535  RVA 0x04EA2214
    public static sbyte GetSByteField(System.IntPtr obj, System.IntPtr fieldID);
    // 0x06000053  slot 65535  RVA 0x04EA2264
    public static char GetCharField(System.IntPtr obj, System.IntPtr fieldID);
    // 0x06000054  slot 65535  RVA 0x04EA22B4
    public static short GetShortField(System.IntPtr obj, System.IntPtr fieldID);
    // 0x06000055  slot 65535  RVA 0x04EA2304
    public static int GetIntField(System.IntPtr obj, System.IntPtr fieldID);
    // 0x06000056  slot 65535  RVA 0x04EA2354
    public static long GetLongField(System.IntPtr obj, System.IntPtr fieldID);
    // 0x06000057  slot 65535  RVA 0x04EA23A4
    public static float GetFloatField(System.IntPtr obj, System.IntPtr fieldID);
    // 0x06000058  slot 65535  RVA 0x04EA23F4
    public static double GetDoubleField(System.IntPtr obj, System.IntPtr fieldID);
    // 0x06000059  slot 65535  RVA 0x04EA2444
    public static void SetStringField(System.IntPtr obj, System.IntPtr fieldID, string val);
    // 0x0600005A  slot 65535  RVA 0x04EA249C
    public static void SetObjectField(System.IntPtr obj, System.IntPtr fieldID, System.IntPtr val);
    // 0x0600005B  slot 65535  RVA 0x04EA24F4
    public static void SetBooleanField(System.IntPtr obj, System.IntPtr fieldID, bool val);
    // 0x0600005C  slot 65535  RVA 0x04EA254C
    public static void SetByteField(System.IntPtr obj, System.IntPtr fieldID, byte val);
    // 0x0600005D  slot 65535  RVA 0x04EA25A4
    public static void SetSByteField(System.IntPtr obj, System.IntPtr fieldID, sbyte val);
    // 0x0600005E  slot 65535  RVA 0x04EA25FC
    public static void SetCharField(System.IntPtr obj, System.IntPtr fieldID, char val);
    // 0x0600005F  slot 65535  RVA 0x04EA2654
    public static void SetShortField(System.IntPtr obj, System.IntPtr fieldID, short val);
    // 0x06000060  slot 65535  RVA 0x04EA26AC
    public static void SetIntField(System.IntPtr obj, System.IntPtr fieldID, int val);
    // 0x06000061  slot 65535  RVA 0x04EA2704
    public static void SetLongField(System.IntPtr obj, System.IntPtr fieldID, long val);
    // 0x06000062  slot 65535  RVA 0x04EA275C
    public static void SetFloatField(System.IntPtr obj, System.IntPtr fieldID, float val);
    // 0x06000063  slot 65535  RVA 0x04EA27BC
    public static void SetDoubleField(System.IntPtr obj, System.IntPtr fieldID, double val);
    // 0x06000064  slot 65535  RVA 0x04EA281C
    public static string CallStaticStringMethod(System.IntPtr clazz, System.IntPtr methodID, UnityEngine.jvalue[] args);
    // 0x06000065  slot 65535  RVA 0x04EA2874
    public static System.IntPtr CallStaticObjectMethod(System.IntPtr clazz, System.IntPtr methodID, UnityEngine.jvalue[] args);
    // 0x06000066  slot 65535  RVA 0x04EA28CC
    public static int CallStaticIntMethod(System.IntPtr clazz, System.IntPtr methodID, UnityEngine.jvalue[] args);
    // 0x06000067  slot 65535  RVA 0x04EA2924
    public static bool CallStaticBooleanMethod(System.IntPtr clazz, System.IntPtr methodID, UnityEngine.jvalue[] args);
    // 0x06000068  slot 65535  RVA 0x04EA297C
    public static short CallStaticShortMethod(System.IntPtr clazz, System.IntPtr methodID, UnityEngine.jvalue[] args);
    // 0x06000069  slot 65535  RVA 0x04EA29D4
    public static byte CallStaticByteMethod(System.IntPtr clazz, System.IntPtr methodID, UnityEngine.jvalue[] args);
    // 0x0600006A  slot 65535  RVA 0x04EA2A2C
    public static sbyte CallStaticSByteMethod(System.IntPtr clazz, System.IntPtr methodID, UnityEngine.jvalue[] args);
    // 0x0600006B  slot 65535  RVA 0x04EA2A84
    public static char CallStaticCharMethod(System.IntPtr clazz, System.IntPtr methodID, UnityEngine.jvalue[] args);
    // 0x0600006C  slot 65535  RVA 0x04EA2ADC
    public static float CallStaticFloatMethod(System.IntPtr clazz, System.IntPtr methodID, UnityEngine.jvalue[] args);
    // 0x0600006D  slot 65535  RVA 0x04EA2B34
    public static double CallStaticDoubleMethod(System.IntPtr clazz, System.IntPtr methodID, UnityEngine.jvalue[] args);
    // 0x0600006E  slot 65535  RVA 0x04EA2B8C
    public static long CallStaticLongMethod(System.IntPtr clazz, System.IntPtr methodID, UnityEngine.jvalue[] args);
    // 0x0600006F  slot 65535  RVA 0x04EA2BE4
    public static void CallStaticVoidMethod(System.IntPtr clazz, System.IntPtr methodID, UnityEngine.jvalue[] args);
    // 0x06000070  slot 65535  RVA 0x04EA2C3C
    public static string GetStaticStringField(System.IntPtr clazz, System.IntPtr fieldID);
    // 0x06000071  slot 65535  RVA 0x04EA2C8C
    public static System.IntPtr GetStaticObjectField(System.IntPtr clazz, System.IntPtr fieldID);
    // 0x06000072  slot 65535  RVA 0x04EA2CDC
    public static bool GetStaticBooleanField(System.IntPtr clazz, System.IntPtr fieldID);
    // 0x06000073  slot 65535  RVA 0x04EA2D2C
    public static byte GetStaticByteField(System.IntPtr clazz, System.IntPtr fieldID);
    // 0x06000074  slot 65535  RVA 0x04EA2D7C
    public static sbyte GetStaticSByteField(System.IntPtr clazz, System.IntPtr fieldID);
    // 0x06000075  slot 65535  RVA 0x04EA2DCC
    public static char GetStaticCharField(System.IntPtr clazz, System.IntPtr fieldID);
    // 0x06000076  slot 65535  RVA 0x04EA2E1C
    public static short GetStaticShortField(System.IntPtr clazz, System.IntPtr fieldID);
    // 0x06000077  slot 65535  RVA 0x04EA2E6C
    public static int GetStaticIntField(System.IntPtr clazz, System.IntPtr fieldID);
    // 0x06000078  slot 65535  RVA 0x04EA2EBC
    public static long GetStaticLongField(System.IntPtr clazz, System.IntPtr fieldID);
    // 0x06000079  slot 65535  RVA 0x04EA2F0C
    public static float GetStaticFloatField(System.IntPtr clazz, System.IntPtr fieldID);
    // 0x0600007A  slot 65535  RVA 0x04EA2F5C
    public static double GetStaticDoubleField(System.IntPtr clazz, System.IntPtr fieldID);
    // 0x0600007B  slot 65535  RVA 0x04EA2FAC
    public static void SetStaticStringField(System.IntPtr clazz, System.IntPtr fieldID, string val);
    // 0x0600007C  slot 65535  RVA 0x04EA3004
    public static void SetStaticObjectField(System.IntPtr clazz, System.IntPtr fieldID, System.IntPtr val);
    // 0x0600007D  slot 65535  RVA 0x04EA305C
    public static void SetStaticBooleanField(System.IntPtr clazz, System.IntPtr fieldID, bool val);
    // 0x0600007E  slot 65535  RVA 0x04EA30B4
    public static void SetStaticByteField(System.IntPtr clazz, System.IntPtr fieldID, byte val);
    // 0x0600007F  slot 65535  RVA 0x04EA310C
    public static void SetStaticSByteField(System.IntPtr clazz, System.IntPtr fieldID, sbyte val);
    // 0x06000080  slot 65535  RVA 0x04EA3164
    public static void SetStaticCharField(System.IntPtr clazz, System.IntPtr fieldID, char val);
    // 0x06000081  slot 65535  RVA 0x04EA31BC
    public static void SetStaticShortField(System.IntPtr clazz, System.IntPtr fieldID, short val);
    // 0x06000082  slot 65535  RVA 0x04EA3214
    public static void SetStaticIntField(System.IntPtr clazz, System.IntPtr fieldID, int val);
    // 0x06000083  slot 65535  RVA 0x04EA326C
    public static void SetStaticLongField(System.IntPtr clazz, System.IntPtr fieldID, long val);
    // 0x06000084  slot 65535  RVA 0x04EA32C4
    public static void SetStaticFloatField(System.IntPtr clazz, System.IntPtr fieldID, float val);
    // 0x06000085  slot 65535  RVA 0x04EA3324
    public static void SetStaticDoubleField(System.IntPtr clazz, System.IntPtr fieldID, double val);
    // 0x06000086  slot 65535  RVA 0x04EA3384
    public static System.IntPtr ToBooleanArray(bool[] array);
    // 0x06000087  slot 65535  RVA 0x04EA33C4
    public static System.IntPtr ToByteArray(byte[] array);
    // 0x06000088  slot 65535  RVA 0x04EA3404
    public static System.IntPtr ToSByteArray(sbyte[] array);
    // 0x06000089  slot 65535  RVA 0x04EA3444
    public static System.IntPtr ToCharArray(char[] array);
    // 0x0600008A  slot 65535  RVA 0x04EA3484
    public static System.IntPtr ToShortArray(short[] array);
    // 0x0600008B  slot 65535  RVA 0x04EA34C4
    public static System.IntPtr ToIntArray(int[] array);
    // 0x0600008C  slot 65535  RVA 0x04EA3504
    public static System.IntPtr ToLongArray(long[] array);
    // 0x0600008D  slot 65535  RVA 0x04EA3544
    public static System.IntPtr ToFloatArray(float[] array);
    // 0x0600008E  slot 65535  RVA 0x04EA3584
    public static System.IntPtr ToDoubleArray(double[] array);
    // 0x0600008F  slot 65535  RVA 0x04EA35C4
    public static System.IntPtr ToObjectArray(System.IntPtr[] array, System.IntPtr arrayClass);
    // 0x06000090  slot 65535  RVA 0x04EA3614
    public static System.IntPtr ToObjectArray(System.IntPtr[] array);
    // 0x06000091  slot 65535  RVA 0x04EA3678
    public static bool[] FromBooleanArray(System.IntPtr array);
    // 0x06000092  slot 65535  RVA 0x04EA36B8
    public static byte[] FromByteArray(System.IntPtr array);
    // 0x06000093  slot 65535  RVA 0x04EA36F8
    public static sbyte[] FromSByteArray(System.IntPtr array);
    // 0x06000094  slot 65535  RVA 0x04EA3738
    public static char[] FromCharArray(System.IntPtr array);
    // 0x06000095  slot 65535  RVA 0x04EA3778
    public static short[] FromShortArray(System.IntPtr array);
    // 0x06000096  slot 65535  RVA 0x04EA37B8
    public static int[] FromIntArray(System.IntPtr array);
    // 0x06000097  slot 65535  RVA 0x04EA37F8
    public static long[] FromLongArray(System.IntPtr array);
    // 0x06000098  slot 65535  RVA 0x04EA3838
    public static float[] FromFloatArray(System.IntPtr array);
    // 0x06000099  slot 65535  RVA 0x04EA3878
    public static double[] FromDoubleArray(System.IntPtr array);
    // 0x0600009A  slot 65535  RVA 0x04EA38B8
    public static System.IntPtr[] FromObjectArray(System.IntPtr array);
    // 0x0600009B  slot 65535  RVA 0x04EA38F8
    public static int GetArrayLength(System.IntPtr array);
    // 0x0600009C  slot 65535  RVA 0x04EA3938
    public static System.IntPtr NewBooleanArray(int size);
    // 0x0600009D  slot 65535  RVA 0x04EA3978
    public static System.IntPtr NewByteArray(int size);
    // 0x0600009E  slot 65535  RVA 0x04EA39B8
    public static System.IntPtr NewSByteArray(int size);
    // 0x0600009F  slot 65535  RVA 0x04EA39F8
    public static System.IntPtr NewCharArray(int size);
    // 0x060000A0  slot 65535  RVA 0x04EA3A38
    public static System.IntPtr NewShortArray(int size);
    // 0x060000A1  slot 65535  RVA 0x04EA3A78
    public static System.IntPtr NewIntArray(int size);
    // 0x060000A2  slot 65535  RVA 0x04EA3AB8
    public static System.IntPtr NewLongArray(int size);
    // 0x060000A3  slot 65535  RVA 0x04EA3AF8
    public static System.IntPtr NewFloatArray(int size);
    // 0x060000A4  slot 65535  RVA 0x04EA3B38
    public static System.IntPtr NewDoubleArray(int size);
    // 0x060000A5  slot 65535  RVA 0x04EA3B78
    public static System.IntPtr NewObjectArray(int size, System.IntPtr clazz, System.IntPtr obj);
    // 0x060000A6  slot 65535  RVA 0x04EA3BD0
    public static bool GetBooleanArrayElement(System.IntPtr array, int index);
    // 0x060000A7  slot 65535  RVA 0x04EA3C20
    public static byte GetByteArrayElement(System.IntPtr array, int index);
    // 0x060000A8  slot 65535  RVA 0x04EA3C70
    public static sbyte GetSByteArrayElement(System.IntPtr array, int index);
    // 0x060000A9  slot 65535  RVA 0x04EA3CC0
    public static char GetCharArrayElement(System.IntPtr array, int index);
    // 0x060000AA  slot 65535  RVA 0x04EA3D10
    public static short GetShortArrayElement(System.IntPtr array, int index);
    // 0x060000AB  slot 65535  RVA 0x04EA3D60
    public static int GetIntArrayElement(System.IntPtr array, int index);
    // 0x060000AC  slot 65535  RVA 0x04EA3DB0
    public static long GetLongArrayElement(System.IntPtr array, int index);
    // 0x060000AD  slot 65535  RVA 0x04EA3E00
    public static float GetFloatArrayElement(System.IntPtr array, int index);
    // 0x060000AE  slot 65535  RVA 0x04EA3E50
    public static double GetDoubleArrayElement(System.IntPtr array, int index);
    // 0x060000AF  slot 65535  RVA 0x04EA3EA0
    public static System.IntPtr GetObjectArrayElement(System.IntPtr array, int index);
    // 0x060000B0  slot 65535  RVA 0x04EA3EF0
    public static void SetBooleanArrayElement(System.IntPtr array, int index, byte val);
    // 0x060000B1  slot 65535  RVA 0x04EA3F4C
    public static void SetBooleanArrayElement(System.IntPtr array, int index, bool val);
    // 0x060000B2  slot 65535  RVA 0x04EA3FA4
    public static void SetByteArrayElement(System.IntPtr array, int index, sbyte val);
    // 0x060000B3  slot 65535  RVA 0x04EA3FFC
    public static void SetSByteArrayElement(System.IntPtr array, int index, sbyte val);
    // 0x060000B4  slot 65535  RVA 0x04EA4054
    public static void SetCharArrayElement(System.IntPtr array, int index, char val);
    // 0x060000B5  slot 65535  RVA 0x04EA40AC
    public static void SetShortArrayElement(System.IntPtr array, int index, short val);
    // 0x060000B6  slot 65535  RVA 0x04EA4104
    public static void SetIntArrayElement(System.IntPtr array, int index, int val);
    // 0x060000B7  slot 65535  RVA 0x04EA415C
    public static void SetLongArrayElement(System.IntPtr array, int index, long val);
    // 0x060000B8  slot 65535  RVA 0x04EA41B4
    public static void SetFloatArrayElement(System.IntPtr array, int index, float val);
    // 0x060000B9  slot 65535  RVA 0x04EA4214
    public static void SetDoubleArrayElement(System.IntPtr array, int index, double val);
    // 0x060000BA  slot 65535  RVA 0x04EA4274
    public static void SetObjectArrayElement(System.IntPtr array, int index, System.IntPtr obj);
  }
}

namespace UnityEngine
{
  // token 0x02000005
  internal class AndroidJNISafe
  {
    // 0x060000BB  slot 65535  RVA 0x04EA6DF8
    public static void CheckException();
    // 0x060000BC  slot 65535  RVA 0x04EA720C
    public static void DeleteGlobalRef(System.IntPtr globalref);
    // 0x060000BD  slot 65535  RVA 0x04EA728C
    public static void DeleteWeakGlobalRef(System.IntPtr globalref);
    // 0x060000BE  slot 65535  RVA 0x04EA718C
    public static void DeleteLocalRef(System.IntPtr localref);
    // 0x060000BF  slot 65535  RVA 0x04EA730C
    public static System.IntPtr NewString(string chars);
    // 0x060000C0  slot 65535  RVA 0x04EA7388
    public static string GetStringChars(System.IntPtr str);
    // 0x060000C1  slot 65535  RVA 0x04EA7404
    public static System.IntPtr GetObjectClass(System.IntPtr ptr);
    // 0x060000C2  slot 65535  RVA 0x04EA7480
    public static System.IntPtr GetStaticMethodID(System.IntPtr clazz, string name, string sig);
    // 0x060000C3  slot 65535  RVA 0x04EA7514
    public static System.IntPtr GetMethodID(System.IntPtr obj, string name, string sig);
    // 0x060000C4  slot 65535  RVA 0x04EA75A8
    public static System.IntPtr GetFieldID(System.IntPtr clazz, string name, string sig);
    // 0x060000C5  slot 65535  RVA 0x04EA763C
    public static System.IntPtr GetStaticFieldID(System.IntPtr clazz, string name, string sig);
    // 0x060000C6  slot 65535  RVA 0x04EA76D0
    public static System.IntPtr FromReflectedMethod(System.IntPtr refMethod);
    // 0x060000C7  slot 65535  RVA 0x04EA774C
    public static System.IntPtr FindClass(string name);
    // 0x060000C8  slot 65535  RVA 0x04EA77C8
    public static System.IntPtr NewObject(System.IntPtr clazz, System.IntPtr methodID, UnityEngine.jvalue[] args);
    // 0x060000C9  slot 65535  RVA 0x04EA785C
    public static void SetStaticObjectField(System.IntPtr clazz, System.IntPtr fieldID, System.IntPtr val);
    // 0x060000CA  slot 65535  RVA 0x04EA78F4
    public static void SetStaticStringField(System.IntPtr clazz, System.IntPtr fieldID, string val);
    // 0x060000CB  slot 65535  RVA 0x04EA798C
    public static void SetStaticCharField(System.IntPtr clazz, System.IntPtr fieldID, char val);
    // 0x060000CC  slot 65535  RVA 0x04EA7A24
    public static void SetStaticDoubleField(System.IntPtr clazz, System.IntPtr fieldID, double val);
    // 0x060000CD  slot 65535  RVA 0x04EA7AC8
    public static void SetStaticFloatField(System.IntPtr clazz, System.IntPtr fieldID, float val);
    // 0x060000CE  slot 65535  RVA 0x04EA7B6C
    public static void SetStaticLongField(System.IntPtr clazz, System.IntPtr fieldID, long val);
    // 0x060000CF  slot 65535  RVA 0x04EA7C04
    public static void SetStaticShortField(System.IntPtr clazz, System.IntPtr fieldID, short val);
    // 0x060000D0  slot 65535  RVA 0x04EA7C9C
    public static void SetStaticSByteField(System.IntPtr clazz, System.IntPtr fieldID, sbyte val);
    // 0x060000D1  slot 65535  RVA 0x04EA7D34
    public static void SetStaticBooleanField(System.IntPtr clazz, System.IntPtr fieldID, bool val);
    // 0x060000D2  slot 65535  RVA 0x04EA7DCC
    public static void SetStaticIntField(System.IntPtr clazz, System.IntPtr fieldID, int val);
    // 0x060000D3  slot 65535  RVA 0x04EA7E64
    public static System.IntPtr GetStaticObjectField(System.IntPtr clazz, System.IntPtr fieldID);
    // 0x060000D4  slot 65535  RVA 0x04EA7EF0
    public static string GetStaticStringField(System.IntPtr clazz, System.IntPtr fieldID);
    // 0x060000D5  slot 65535  RVA 0x04EA7F7C
    public static char GetStaticCharField(System.IntPtr clazz, System.IntPtr fieldID);
    // 0x060000D6  slot 65535  RVA 0x04EA8008
    public static double GetStaticDoubleField(System.IntPtr clazz, System.IntPtr fieldID);
    // 0x060000D7  slot 65535  RVA 0x04EA80A0
    public static float GetStaticFloatField(System.IntPtr clazz, System.IntPtr fieldID);
    // 0x060000D8  slot 65535  RVA 0x04EA8138
    public static long GetStaticLongField(System.IntPtr clazz, System.IntPtr fieldID);
    // 0x060000D9  slot 65535  RVA 0x04EA81C4
    public static short GetStaticShortField(System.IntPtr clazz, System.IntPtr fieldID);
    // 0x060000DA  slot 65535  RVA 0x04EA8250
    public static sbyte GetStaticSByteField(System.IntPtr clazz, System.IntPtr fieldID);
    // 0x060000DB  slot 65535  RVA 0x04EA82DC
    public static bool GetStaticBooleanField(System.IntPtr clazz, System.IntPtr fieldID);
    // 0x060000DC  slot 65535  RVA 0x04EA8368
    public static int GetStaticIntField(System.IntPtr clazz, System.IntPtr fieldID);
    // 0x060000DD  slot 65535  RVA 0x04EA83F4
    public static void CallStaticVoidMethod(System.IntPtr clazz, System.IntPtr methodID, UnityEngine.jvalue[] args);
    // 0x060000DE  slot 65535  RVA 0x04EA848C
    public static System.IntPtr CallStaticObjectMethod(System.IntPtr clazz, System.IntPtr methodID, UnityEngine.jvalue[] args);
    // 0x060000DF  slot 65535  RVA 0x04EA8520
    public static string CallStaticStringMethod(System.IntPtr clazz, System.IntPtr methodID, UnityEngine.jvalue[] args);
    // 0x060000E0  slot 65535  RVA 0x04EA85B4
    public static char CallStaticCharMethod(System.IntPtr clazz, System.IntPtr methodID, UnityEngine.jvalue[] args);
    // 0x060000E1  slot 65535  RVA 0x04EA8648
    public static double CallStaticDoubleMethod(System.IntPtr clazz, System.IntPtr methodID, UnityEngine.jvalue[] args);
    // 0x060000E2  slot 65535  RVA 0x04EA86E8
    public static float CallStaticFloatMethod(System.IntPtr clazz, System.IntPtr methodID, UnityEngine.jvalue[] args);
    // 0x060000E3  slot 65535  RVA 0x04EA8788
    public static long CallStaticLongMethod(System.IntPtr clazz, System.IntPtr methodID, UnityEngine.jvalue[] args);
    // 0x060000E4  slot 65535  RVA 0x04EA881C
    public static short CallStaticShortMethod(System.IntPtr clazz, System.IntPtr methodID, UnityEngine.jvalue[] args);
    // 0x060000E5  slot 65535  RVA 0x04EA88B0
    public static sbyte CallStaticSByteMethod(System.IntPtr clazz, System.IntPtr methodID, UnityEngine.jvalue[] args);
    // 0x060000E6  slot 65535  RVA 0x04EA8944
    public static bool CallStaticBooleanMethod(System.IntPtr clazz, System.IntPtr methodID, UnityEngine.jvalue[] args);
    // 0x060000E7  slot 65535  RVA 0x04EA89D8
    public static int CallStaticIntMethod(System.IntPtr clazz, System.IntPtr methodID, UnityEngine.jvalue[] args);
    // 0x060000E8  slot 65535  RVA 0x04EA8A6C
    public static void SetObjectField(System.IntPtr obj, System.IntPtr fieldID, System.IntPtr val);
    // 0x060000E9  slot 65535  RVA 0x04EA8B04
    public static void SetStringField(System.IntPtr obj, System.IntPtr fieldID, string val);
    // 0x060000EA  slot 65535  RVA 0x04EA8B9C
    public static void SetCharField(System.IntPtr obj, System.IntPtr fieldID, char val);
    // 0x060000EB  slot 65535  RVA 0x04EA8C34
    public static void SetDoubleField(System.IntPtr obj, System.IntPtr fieldID, double val);
    // 0x060000EC  slot 65535  RVA 0x04EA8CD8
    public static void SetFloatField(System.IntPtr obj, System.IntPtr fieldID, float val);
    // 0x060000ED  slot 65535  RVA 0x04EA8D7C
    public static void SetLongField(System.IntPtr obj, System.IntPtr fieldID, long val);
    // 0x060000EE  slot 65535  RVA 0x04EA8E14
    public static void SetShortField(System.IntPtr obj, System.IntPtr fieldID, short val);
    // 0x060000EF  slot 65535  RVA 0x04EA8EAC
    public static void SetSByteField(System.IntPtr obj, System.IntPtr fieldID, sbyte val);
    // 0x060000F0  slot 65535  RVA 0x04EA8F44
    public static void SetBooleanField(System.IntPtr obj, System.IntPtr fieldID, bool val);
    // 0x060000F1  slot 65535  RVA 0x04EA8FDC
    public static void SetIntField(System.IntPtr obj, System.IntPtr fieldID, int val);
    // 0x060000F2  slot 65535  RVA 0x04EA9074
    public static System.IntPtr GetObjectField(System.IntPtr obj, System.IntPtr fieldID);
    // 0x060000F3  slot 65535  RVA 0x04EA9100
    public static string GetStringField(System.IntPtr obj, System.IntPtr fieldID);
    // 0x060000F4  slot 65535  RVA 0x04EA918C
    public static char GetCharField(System.IntPtr obj, System.IntPtr fieldID);
    // 0x060000F5  slot 65535  RVA 0x04EA9218
    public static double GetDoubleField(System.IntPtr obj, System.IntPtr fieldID);
    // 0x060000F6  slot 65535  RVA 0x04EA92B0
    public static float GetFloatField(System.IntPtr obj, System.IntPtr fieldID);
    // 0x060000F7  slot 65535  RVA 0x04EA9348
    public static long GetLongField(System.IntPtr obj, System.IntPtr fieldID);
    // 0x060000F8  slot 65535  RVA 0x04EA93D4
    public static short GetShortField(System.IntPtr obj, System.IntPtr fieldID);
    // 0x060000F9  slot 65535  RVA 0x04EA9460
    public static sbyte GetSByteField(System.IntPtr obj, System.IntPtr fieldID);
    // 0x060000FA  slot 65535  RVA 0x04EA94EC
    public static bool GetBooleanField(System.IntPtr obj, System.IntPtr fieldID);
    // 0x060000FB  slot 65535  RVA 0x04EA9578
    public static int GetIntField(System.IntPtr obj, System.IntPtr fieldID);
    // 0x060000FC  slot 65535  RVA 0x04EA9604
    public static void CallVoidMethod(System.IntPtr obj, System.IntPtr methodID, UnityEngine.jvalue[] args);
    // 0x060000FD  slot 65535  RVA 0x04EA969C
    public static System.IntPtr CallObjectMethod(System.IntPtr obj, System.IntPtr methodID, UnityEngine.jvalue[] args);
    // 0x060000FE  slot 65535  RVA 0x04EA9730
    public static string CallStringMethod(System.IntPtr obj, System.IntPtr methodID, UnityEngine.jvalue[] args);
    // 0x060000FF  slot 65535  RVA 0x04EA97C4
    public static char CallCharMethod(System.IntPtr obj, System.IntPtr methodID, UnityEngine.jvalue[] args);
    // 0x06000100  slot 65535  RVA 0x04EA9858
    public static double CallDoubleMethod(System.IntPtr obj, System.IntPtr methodID, UnityEngine.jvalue[] args);
    // 0x06000101  slot 65535  RVA 0x04EA98F8
    public static float CallFloatMethod(System.IntPtr obj, System.IntPtr methodID, UnityEngine.jvalue[] args);
    // 0x06000102  slot 65535  RVA 0x04EA9998
    public static long CallLongMethod(System.IntPtr obj, System.IntPtr methodID, UnityEngine.jvalue[] args);
    // 0x06000103  slot 65535  RVA 0x04EA9A2C
    public static short CallShortMethod(System.IntPtr obj, System.IntPtr methodID, UnityEngine.jvalue[] args);
    // 0x06000104  slot 65535  RVA 0x04EA9AC0
    public static sbyte CallSByteMethod(System.IntPtr obj, System.IntPtr methodID, UnityEngine.jvalue[] args);
    // 0x06000105  slot 65535  RVA 0x04EA9B54
    public static bool CallBooleanMethod(System.IntPtr obj, System.IntPtr methodID, UnityEngine.jvalue[] args);
    // 0x06000106  slot 65535  RVA 0x04EA9BE8
    public static int CallIntMethod(System.IntPtr obj, System.IntPtr methodID, UnityEngine.jvalue[] args);
    // 0x06000107  slot 65535  RVA 0x04EA9C7C
    public static char[] FromCharArray(System.IntPtr array);
    // 0x06000108  slot 65535  RVA 0x04EA9CF8
    public static double[] FromDoubleArray(System.IntPtr array);
    // 0x06000109  slot 65535  RVA 0x04EA9D74
    public static float[] FromFloatArray(System.IntPtr array);
    // 0x0600010A  slot 65535  RVA 0x04EA9DF0
    public static long[] FromLongArray(System.IntPtr array);
    // 0x0600010B  slot 65535  RVA 0x04EA9E6C
    public static short[] FromShortArray(System.IntPtr array);
    // 0x0600010C  slot 65535  RVA 0x04EA9EE8
    public static byte[] FromByteArray(System.IntPtr array);
    // 0x0600010D  slot 65535  RVA 0x04EA9F64
    public static sbyte[] FromSByteArray(System.IntPtr array);
    // 0x0600010E  slot 65535  RVA 0x04EA9FE0
    public static bool[] FromBooleanArray(System.IntPtr array);
    // 0x0600010F  slot 65535  RVA 0x04EAA05C
    public static int[] FromIntArray(System.IntPtr array);
    // 0x06000110  slot 65535  RVA 0x04EAA0D8
    public static System.IntPtr ToObjectArray(System.IntPtr[] array, System.IntPtr type);
    // 0x06000111  slot 65535  RVA 0x04EAA164
    public static System.IntPtr ToCharArray(char[] array);
    // 0x06000112  slot 65535  RVA 0x04EAA1E0
    public static System.IntPtr ToDoubleArray(double[] array);
    // 0x06000113  slot 65535  RVA 0x04EAA25C
    public static System.IntPtr ToFloatArray(float[] array);
    // 0x06000114  slot 65535  RVA 0x04EAA2D8
    public static System.IntPtr ToLongArray(long[] array);
    // 0x06000115  slot 65535  RVA 0x04EAA354
    public static System.IntPtr ToShortArray(short[] array);
    // 0x06000116  slot 65535  RVA 0x04EAA3D0
    public static System.IntPtr ToByteArray(byte[] array);
    // 0x06000117  slot 65535  RVA 0x04EAA44C
    public static System.IntPtr ToSByteArray(sbyte[] array);
    // 0x06000118  slot 65535  RVA 0x04EAA4C8
    public static System.IntPtr ToBooleanArray(bool[] array);
    // 0x06000119  slot 65535  RVA 0x04EAA544
    public static System.IntPtr ToIntArray(int[] array);
    // 0x0600011A  slot 65535  RVA 0x04EAA5C0
    public static System.IntPtr GetObjectArrayElement(System.IntPtr array, int index);
    // 0x0600011B  slot 65535  RVA 0x04EAA64C
    public static int GetArrayLength(System.IntPtr array);
  }
}

namespace UnityEngine
{
  // token 0x02000006
  public sealed class AndroidJavaRunnable : System.MulticastDelegate
  {
    // 0x0600011C  slot 65535  RVA 0x04EADC3C
    public void .ctor(object object, System.IntPtr method);
    // 0x0600011D  slot 13  RVA 0x04EADC9C
    public virtual void Invoke();
    // 0x0600011E  slot 14  RVA 0x04EADEA8
    public virtual System.IAsyncResult BeginInvoke(System.AsyncCallback callback, object object);
    // 0x0600011F  slot 15  RVA 0x04EADED4
    public virtual void EndInvoke(System.IAsyncResult result);
  }
}

namespace UnityEngine
{
  // token 0x02000007
  public sealed class AndroidJavaException : System.Exception
  {
    // 0x0400000A
    string mJavaStackTrace;
    // 0x06000120  slot 65535  RVA 0x04EA710C
    internal void .ctor(string message, string javaStackTrace);
    // 0x06000121  slot 10  RVA 0x04EAAA20
    public virtual string get_StackTrace();
    // 0x17000002
    public T StackTrace { get; set; }
  }
}

namespace UnityEngine
{
  // token 0x02000008
  internal class GlobalJavaObjectRef
  {
    // 0x0400000B
    bool m_disposed;
    // 0x0400000C
    System.IntPtr m_jobject;
    // 0x06000122  slot 65535  RVA 0x04EAA860
    public void .ctor(System.IntPtr jobject);
    // 0x06000123  slot 1  RVA 0x04EAEB30
    protected virtual void Finalize();
    // 0x06000124  slot 65535  RVA 0x04EAB6BC
    public static System.IntPtr op_Implicit(UnityEngine.GlobalJavaObjectRef obj);
    // 0x06000125  slot 65535  RVA 0x04EAB894
    public void Dispose();
  }
}

namespace UnityEngine
{
  // token 0x02000009
  internal class AndroidJavaRunnableProxy : UnityEngine.AndroidJavaProxy
  {
    // 0x0400000D
    UnityEngine.AndroidJavaRunnable mRunnable;
    // 0x06000126  slot 65535  RVA 0x04EADEE0
    public void .ctor(UnityEngine.AndroidJavaRunnable runnable);
    // 0x06000127  slot 65535  RVA 0x04EADF6C
    public void run();
  }
}

namespace UnityEngine
{
  // token 0x0200000A
  public class AndroidJavaProxy
  {
    // 0x0400000E
    UnityEngine.AndroidJavaClass javaInterface;
    // 0x0400000F
    System.IntPtr proxyObject;
    // 0x04000010
    UnityEngine.GlobalJavaObjectRef s_JavaLangSystemClass;
    // 0x04000011
    System.IntPtr s_HashCodeMethodID;
    // 0x06000128  slot 65535  RVA 0x04EABA78
    public void .ctor(string javaInterface);
    // 0x06000129  slot 65535  RVA 0x04EABAE4
    public void .ctor(UnityEngine.AndroidJavaClass javaInterface);
    // 0x0600012A  slot 1  RVA 0x04EABB40
    protected virtual void Finalize();
    // 0x0600012B  slot 4  RVA 0x04EABBAC
    public virtual UnityEngine.AndroidJavaObject Invoke(string methodName, object[] args);
    // 0x0600012C  slot 5  RVA 0x04EACF24
    public virtual UnityEngine.AndroidJavaObject Invoke(string methodName, UnityEngine.AndroidJavaObject[] javaArgs);
    // 0x0600012D  slot 6  RVA 0x04EAD924
    public virtual bool equals(UnityEngine.AndroidJavaObject obj);
    // 0x0600012E  slot 7  RVA 0x04EAD9AC
    public virtual int hashCode();
    // 0x0600012F  slot 8  RVA 0x04EADA70
    public virtual string toString();
    // 0x06000130  slot 65535  RVA 0x04EADAD8
    internal UnityEngine.AndroidJavaObject GetProxyObject();
    // 0x06000131  slot 65535  RVA 0x04EACCE4
    internal System.IntPtr GetRawProxy();
    // 0x06000132  slot 65535  RVA 0x04EADB48
    private static void .cctor();
  }
}

namespace UnityEngine
{
  // token 0x0200000B
  public class AndroidJavaObject
  {
    // 0x04000012
    bool enableDebugPrints;
    // 0x04000013
    UnityEngine.GlobalJavaObjectRef m_jobject;
    // 0x04000014
    UnityEngine.GlobalJavaObjectRef m_jclass;
    // 0x06000133  slot 65535  RVA 0x04EAAA50
    public void .ctor(string className, string[] args);
    // 0x06000134  slot 65535  RVA 0x04EAACDC
    public void .ctor(string className, UnityEngine.AndroidJavaObject[] args);
    // 0x06000135  slot 65535  RVA 0x04EAAD9C
    public void .ctor(string className, UnityEngine.AndroidJavaClass[] args);
    // 0x06000136  slot 65535  RVA 0x04EAAE5C
    public void .ctor(string className, UnityEngine.AndroidJavaProxy[] args);
    // 0x06000137  slot 65535  RVA 0x04EAAF1C
    public void .ctor(string className, UnityEngine.AndroidJavaRunnable[] args);
    // 0x06000138  slot 65535  RVA 0x04EAAFDC
    public void .ctor(string className, object[] args);
    // 0x06000139  slot 4  RVA 0x04EAB01C
    public virtual sealed void Dispose();
    // 0x0600013A  slot 65535  no body
    public void Call(string methodName, T[] args);
    // 0x0600013B  slot 65535  RVA 0x04EAB094
    public void Call(string methodName, object[] args);
    // 0x0600013C  slot 65535  no body
    public void CallStatic(string methodName, T[] args);
    // 0x0600013D  slot 65535  RVA 0x04EAB1A8
    public void CallStatic(string methodName, object[] args);
    // 0x0600013E  slot 65535  no body
    public FieldType Get(string fieldName);
    // 0x0600013F  slot 65535  no body
    public void Set(string fieldName, FieldType val);
    // 0x06000140  slot 65535  no body
    public FieldType GetStatic(string fieldName);
    // 0x06000141  slot 65535  no body
    public void SetStatic(string fieldName, FieldType val);
    // 0x06000142  slot 65535  RVA 0x04EAB2BC
    public System.IntPtr GetRawObject();
    // 0x06000143  slot 65535  RVA 0x04EAB2F4
    public System.IntPtr GetRawClass();
    // 0x06000144  slot 65535  no body
    public ReturnType Call(string methodName, T[] args);
    // 0x06000145  slot 65535  no body
    public ReturnType Call(string methodName, object[] args);
    // 0x06000146  slot 65535  no body
    public ReturnType CallStatic(string methodName, T[] args);
    // 0x06000147  slot 65535  no body
    public ReturnType CallStatic(string methodName, object[] args);
    // 0x06000148  slot 65535  RVA 0x04EAA7B4
    protected void DebugPrint(string msg);
    // 0x06000149  slot 65535  RVA 0x04EAB32C
    protected void DebugPrint(string call, string methodName, string signature, object[] args);
    // 0x0600014A  slot 65535  RVA 0x04EAAB10
    private void _AndroidJavaObject(string className, object[] args);
    // 0x0600014B  slot 65535  RVA 0x04EAB6D4
    internal void .ctor(System.IntPtr jobject);
    // 0x0600014C  slot 65535  RVA 0x04EAA6C8
    internal void .ctor();
    // 0x0600014D  slot 1  RVA 0x04EAB7E4
    protected virtual void Finalize();
    // 0x0600014E  slot 5  RVA 0x04EAB858
    protected virtual void Dispose(bool disposing);
    // 0x0600014F  slot 65535  RVA 0x04EAB098
    protected void _Call(string methodName, object[] args);
    // 0x06000150  slot 65535  no body
    protected ReturnType _Call(string methodName, object[] args);
    // 0x06000151  slot 65535  no body
    protected FieldType _Get(string fieldName);
    // 0x06000152  slot 65535  no body
    protected void _Set(string fieldName, FieldType val);
    // 0x06000153  slot 65535  RVA 0x04EAB1AC
    protected void _CallStatic(string methodName, object[] args);
    // 0x06000154  slot 65535  no body
    protected ReturnType _CallStatic(string methodName, object[] args);
    // 0x06000155  slot 65535  no body
    protected FieldType _GetStatic(string fieldName);
    // 0x06000156  slot 65535  no body
    protected void _SetStatic(string fieldName, FieldType val);
    // 0x06000157  slot 65535  RVA 0x04EAB904
    internal static UnityEngine.AndroidJavaObject AndroidJavaObjectDeleteLocalRef(System.IntPtr jobject);
    // 0x06000158  slot 65535  RVA 0x04EAB998
    internal static UnityEngine.AndroidJavaClass AndroidJavaClassDeleteLocalRef(System.IntPtr jclass);
    // 0x06000159  slot 65535  no body
    internal static ReturnType FromJavaArrayDeleteLocalRef(System.IntPtr jobject);
    // 0x0600015A  slot 65535  RVA 0x04EAB2D8
    protected System.IntPtr _GetRawObject();
    // 0x0600015B  slot 65535  RVA 0x04EAB310
    protected System.IntPtr _GetRawClass();
    // 0x0600015C  slot 65535  RVA 0x04EABA2C
    private static void .cctor();
  }
}

namespace UnityEngine
{
  // token 0x0200000C
  public class AndroidJavaClass : UnityEngine.AndroidJavaObject
  {
    // 0x0600015D  slot 65535  RVA 0x04EA1118
    public void .ctor(string className);
    // 0x0600015E  slot 65535  RVA 0x04EAA6D0
    private void _AndroidJavaClass(string className);
    // 0x0600015F  slot 65535  RVA 0x04EAA900
    internal void .ctor(System.IntPtr jclass);
  }
}

namespace UnityEngine
{
  // token 0x0200000D
  internal class AndroidReflection
  {
    // 0x04000015
    UnityEngine.GlobalJavaObjectRef s_ReflectionHelperClass;
    // 0x04000016
    System.IntPtr s_ReflectionHelperGetConstructorID;
    // 0x04000017
    System.IntPtr s_ReflectionHelperGetMethodID;
    // 0x04000018
    System.IntPtr s_ReflectionHelperGetFieldID;
    // 0x04000019
    System.IntPtr s_ReflectionHelperGetFieldSignature;
    // 0x0400001A
    System.IntPtr s_ReflectionHelperNewProxyInstance;
    // 0x0400001B
    System.IntPtr s_ReflectionHelperSetNativeExceptionOnProxy;
    // 0x0400001C
    System.IntPtr s_FieldGetDeclaringClass;
    // 0x06000160  slot 65535  RVA 0x04EADF84
    public static bool IsPrimitive(System.Type t);
    // 0x06000161  slot 65535  RVA 0x04EADF9C
    public static bool IsAssignableFrom(System.Type t, System.Type from);
    // 0x06000162  slot 65535  RVA 0x04EADFBC
    private static System.IntPtr GetStaticMethodID(string clazz, string methodName, string signature);
    // 0x06000163  slot 65535  RVA 0x04EAE038
    private static System.IntPtr GetMethodID(string clazz, string methodName, string signature);
    // 0x06000164  slot 65535  RVA 0x04EAE0B4
    public static System.IntPtr GetConstructorMember(System.IntPtr jclass, string signature);
    // 0x06000165  slot 65535  RVA 0x04EAE260
    public static System.IntPtr GetMethodMember(System.IntPtr jclass, string methodName, string signature, bool isStatic);
    // 0x06000166  slot 65535  RVA 0x04EAE478
    public static System.IntPtr GetFieldMember(System.IntPtr jclass, string fieldName, string signature, bool isStatic);
    // 0x06000167  slot 65535  RVA 0x04EAE690
    public static System.IntPtr GetFieldClass(System.IntPtr field);
    // 0x06000168  slot 65535  RVA 0x04EAE700
    public static string GetFieldSignature(System.IntPtr field);
    // 0x06000169  slot 65535  RVA 0x04EAE7BC
    public static System.IntPtr NewProxyInstance(System.IntPtr delegateHandle, System.IntPtr interfaze);
    // 0x0600016A  slot 65535  RVA 0x04EACE00
    public static void SetNativeExceptionOnProxy(System.IntPtr proxy, System.Exception e, bool methodNotFound);
    // 0x0600016B  slot 65535  RVA 0x04EAE8A0
    private static void .cctor();
  }
}

namespace UnityEngine
{
  // token 0x0200000E
  internal sealed class _AndroidJNIHelper
  {
    // 0x0600016C  slot 65535  RVA 0x04EA4C3C
    public static System.IntPtr CreateJavaProxy(System.IntPtr delegateHandle, UnityEngine.AndroidJavaProxy proxy);
    // 0x0600016D  slot 65535  RVA 0x04EA4B0C
    public static System.IntPtr CreateJavaRunnable(UnityEngine.AndroidJavaRunnable jrunnable);
    // 0x0600016E  slot 65535  RVA 0x04EAECF0
    public static System.IntPtr InvokeJavaProxyMethod(UnityEngine.AndroidJavaProxy proxy, System.IntPtr jmethodName, System.IntPtr jargs);
    // 0x0600016F  slot 65535  RVA 0x04EA568C
    public static UnityEngine.jvalue[] CreateJNIArgArray(object[] args);
    // 0x06000170  slot 65535  RVA 0x04EAF11C
    public static object UnboxArray(UnityEngine.AndroidJavaObject obj);
    // 0x06000171  slot 65535  RVA 0x04EAD09C
    public static object Unbox(UnityEngine.AndroidJavaObject obj);
    // 0x06000172  slot 65535  RVA 0x04EAC2E4
    public static UnityEngine.AndroidJavaObject Box(object obj);
    // 0x06000173  slot 65535  RVA 0x04EA5C74
    public static void DeleteJNIArgArray(object[] args, UnityEngine.jvalue[] jniArgs);
    // 0x06000174  slot 65535  RVA 0x04EA4CCC
    public static System.IntPtr ConvertToJNIArray(System.Array array);
    // 0x06000175  slot 65535  no body
    public static ArrayType ConvertFromJNIArray(System.IntPtr array);
    // 0x06000176  slot 65535  RVA 0x04EA5E14
    public static System.IntPtr GetConstructorID(System.IntPtr jclass, object[] args);
    // 0x06000177  slot 65535  RVA 0x04EA5E84
    public static System.IntPtr GetMethodID(System.IntPtr jclass, string methodName, object[] args, bool isStatic);
    // 0x06000178  slot 65535  no body
    public static System.IntPtr GetMethodID(System.IntPtr jclass, string methodName, object[] args, bool isStatic);
    // 0x06000179  slot 65535  no body
    public static System.IntPtr GetFieldID(System.IntPtr jclass, string fieldName, bool isStatic);
    // 0x0600017A  slot 65535  RVA 0x04EA4390
    public static System.IntPtr GetConstructorID(System.IntPtr jclass, string signature);
    // 0x0600017B  slot 65535  RVA 0x04EA45C4
    public static System.IntPtr GetMethodID(System.IntPtr jclass, string methodName, string signature, bool isStatic);
    // 0x0600017C  slot 65535  RVA 0x04EAF7C4
    private static System.IntPtr GetMethodIDFallback(System.IntPtr jclass, string methodName, string signature, bool isStatic);
    // 0x0600017D  slot 65535  RVA 0x04EA4808
    public static System.IntPtr GetFieldID(System.IntPtr jclass, string fieldName, string signature, bool isStatic);
    // 0x0600017E  slot 65535  RVA 0x04EA5ECC
    public static string GetSignature(object obj);
    // 0x0600017F  slot 65535  RVA 0x04EA6CF8
    public static string GetSignature(object[] args);
    // 0x06000180  slot 65535  no body
    public static string GetSignature(object[] args);
    // 0x06000181  slot 65535  RVA 0x04EAF8BC
    public void .ctor();
  }
}

namespace UnityEngine.Android
{
  // token 0x0200000F
  public sealed enum AndroidAssetPackStatus
  {
    // 0x0400001D
    int value__;
    // 0x0400001E
    UnityEngine.Android.AndroidAssetPackStatus Unknown;
    // 0x0400001F
    UnityEngine.Android.AndroidAssetPackStatus Pending;
    // 0x04000020
    UnityEngine.Android.AndroidAssetPackStatus Downloading;
    // 0x04000021
    UnityEngine.Android.AndroidAssetPackStatus Transferring;
    // 0x04000022
    UnityEngine.Android.AndroidAssetPackStatus Completed;
    // 0x04000023
    UnityEngine.Android.AndroidAssetPackStatus Failed;
    // 0x04000024
    UnityEngine.Android.AndroidAssetPackStatus Canceled;
    // 0x04000025
    UnityEngine.Android.AndroidAssetPackStatus WaitingForWifi;
    // 0x04000026
    UnityEngine.Android.AndroidAssetPackStatus NotInstalled;
  }
}

namespace UnityEngine.Android
{
  // token 0x02000010
  public sealed enum AndroidAssetPackError
  {
    // 0x04000027
    int value__;
    // 0x04000028
    UnityEngine.Android.AndroidAssetPackError NoError;
    // 0x04000029
    UnityEngine.Android.AndroidAssetPackError AppUnavailable;
    // 0x0400002A
    UnityEngine.Android.AndroidAssetPackError PackUnavailable;
    // 0x0400002B
    UnityEngine.Android.AndroidAssetPackError InvalidRequest;
    // 0x0400002C
    UnityEngine.Android.AndroidAssetPackError DownloadNotFound;
    // 0x0400002D
    UnityEngine.Android.AndroidAssetPackError ApiNotAvailable;
    // 0x0400002E
    UnityEngine.Android.AndroidAssetPackError NetworkError;
    // 0x0400002F
    UnityEngine.Android.AndroidAssetPackError AccessDenied;
    // 0x04000030
    UnityEngine.Android.AndroidAssetPackError InsufficientStorage;
    // 0x04000031
    UnityEngine.Android.AndroidAssetPackError PlayStoreNotFound;
    // 0x04000032
    UnityEngine.Android.AndroidAssetPackError NetworkUnrestricted;
    // 0x04000033
    UnityEngine.Android.AndroidAssetPackError AppNotOwned;
    // 0x04000034
    UnityEngine.Android.AndroidAssetPackError InternalError;
  }
}

namespace UnityEngine.Android
{
  // token 0x02000011
  public class AndroidAssetPackInfo
  {
    // 0x04000035
    string <name>k__BackingField;
    // 0x04000036
    UnityEngine.Android.AndroidAssetPackStatus <status>k__BackingField;
    // 0x04000037
    ulong <size>k__BackingField;
    // 0x04000038
    ulong <bytesDownloaded>k__BackingField;
    // 0x04000039
    float <transferProgress>k__BackingField;
    // 0x0400003A
    UnityEngine.Android.AndroidAssetPackError <error>k__BackingField;
    // 0x06000182  slot 65535  RVA 0x04EA0D80
    internal void .ctor(string name, UnityEngine.Android.AndroidAssetPackStatus status, ulong size, ulong bytesDownloaded, float transferProgress, UnityEngine.Android.AndroidAssetPackError error);
  }
}

namespace UnityEngine.Android
{
  // token 0x02000012
  public class AndroidAssetPackState
  {
    // 0x0400003B
    string <name>k__BackingField;
    // 0x0400003C
    UnityEngine.Android.AndroidAssetPackStatus <status>k__BackingField;
    // 0x0400003D
    UnityEngine.Android.AndroidAssetPackError <error>k__BackingField;
    // 0x06000183  slot 65535  RVA 0x04EA0DE8
    internal void .ctor(string name, UnityEngine.Android.AndroidAssetPackStatus status, UnityEngine.Android.AndroidAssetPackError error);
  }
}

namespace UnityEngine.Android
{
  // token 0x02000013
  public class AndroidAssetPackUseMobileDataRequestResult
  {
    // 0x0400003E
    bool <allowed>k__BackingField;
    // 0x06000184  slot 65535  RVA 0x04EA0E28
    internal void .ctor(bool allowed);
  }
}

  // token 0x02000015
  private class AssetPackManagerDownloadStatusCallback : UnityEngine.AndroidJavaProxy
  {
    // 0x04000041
    System.Action<UnityEngine.Android.AndroidAssetPackInfo> m_Callback;
    // 0x04000042
    string[] m_AssetPacks;
    // 0x06000186  slot 65535  RVA 0x04EAF8C4
    private void onStatusUpdate(string assetPackName, int assetPackStatus, long assetPackSize, long assetPackBytesDownloaded, int assetPackTransferProgress, int assetPackErrorCode);
  }

  // token 0x02000016
  private class AssetPackManagerMobileDataConfirmationCallback : UnityEngine.AndroidJavaProxy
  {
    // 0x04000043
    System.Action<UnityEngine.Android.AndroidAssetPackUseMobileDataRequestResult> m_Callback;
    // 0x06000187  slot 65535  RVA 0x04EAF9E0
    private void onMobileDataConfirmationResult(bool allowed);
  }

  // token 0x02000017
  private class AssetPackManagerStatusQueryCallback : UnityEngine.AndroidJavaProxy
  {
    // 0x04000044
    System.Action<ulong, UnityEngine.Android.AndroidAssetPackState[]> m_Callback;
    // 0x04000045
    System.Collections.Generic.List<string> m_AssetPackNames;
    // 0x04000046
    System.Collections.Generic.List<UnityEngine.Android.AndroidAssetPackState> m_States;
    // 0x04000047
    long m_Size;
    // 0x06000188  slot 65535  RVA 0x04EAFA84
    private void onStatusResult(long totalBytes, string[] assetPackNames, int[] assetPackStatuses, int[] assetPackErrorCodes);
  }

namespace UnityEngine.Android
{
  // token 0x02000014
  public sealed interface AndroidAssetPacks
  {
    // 0x0400003F
    UnityEngine.AndroidJavaObject s_JavaPlayAssetDeliveryWrapper;
    // 0x04000040
    bool s_ApiMissing;
    // 0x06000185  slot 65535  RVA 0x04EA0E58
    private static UnityEngine.AndroidJavaObject GetAssetPackManager();
  }
}

namespace UnityEngine.Android
{
  // token 0x02000018
  public class PermissionCallbacks : UnityEngine.AndroidJavaProxy
  {
    // 0x04000048
    System.Action<string> PermissionGranted;
    // 0x04000049
    System.Action<string> PermissionDenied;
    // 0x0400004A
    System.Action<string> PermissionDeniedAndDontAskAgain;
    // 0x06000189  slot 65535  RVA 0x04EAEB98
    private void onPermissionGranted(string permissionName);
    // 0x0600018A  slot 65535  RVA 0x04EAEC08
    private void onPermissionDenied(string permissionName);
    // 0x0600018B  slot 65535  RVA 0x04EAEC78
    private void onPermissionDeniedAndDontAskAgain(string permissionName);
  }
}