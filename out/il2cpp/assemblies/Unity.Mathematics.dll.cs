// Unity.Mathematics.dll (40 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace Unity.IL2CPP.CompilerServices
{
  // token 0x02000002
  public class Il2CppEagerStaticClassConstructionAttribute : System.Attribute
  {
    // 0x06000001  slot 65535  RVA 0x04AF1804
    public void .ctor();
  }
}

namespace Unity.Mathematics
{
  // token 0x02000003
  public sealed interface noise
  {
    // 0x06000002  slot 65535  RVA 0x04AFA4E0
    public static float cnoise(Unity.Mathematics.float2 P);
    // 0x06000003  slot 65535  RVA 0x04AFAE80
    private static Unity.Mathematics.float2 mod289(Unity.Mathematics.float2 x);
    // 0x06000004  slot 65535  RVA 0x04AFAF5C
    private static Unity.Mathematics.float3 mod289(Unity.Mathematics.float3 x);
    // 0x06000005  slot 65535  RVA 0x04AFAC4C
    private static Unity.Mathematics.float4 mod289(Unity.Mathematics.float4 x);
    // 0x06000006  slot 65535  RVA 0x04AFB090
    private static Unity.Mathematics.float3 permute(Unity.Mathematics.float3 x);
    // 0x06000007  slot 65535  RVA 0x04AFADD8
    private static Unity.Mathematics.float4 permute(Unity.Mathematics.float4 x);
    // 0x06000008  slot 65535  RVA 0x04AFAE18
    private static Unity.Mathematics.float4 taylorInvSqrt(Unity.Mathematics.float4 r);
    // 0x06000009  slot 65535  RVA 0x04AFAE4C
    private static Unity.Mathematics.float2 fade(Unity.Mathematics.float2 t);
    // 0x0600000A  slot 65535  RVA 0x04AFB0C4
    public static float snoise(Unity.Mathematics.float2 v);
  }
}

  // token 0x02000005
  public sealed enum RotationOrder
  {
    // 0x04000001
    byte value__;
    // 0x04000002
    RotationOrder XYZ;
    // 0x04000003
    RotationOrder XZY;
    // 0x04000004
    RotationOrder YXZ;
    // 0x04000005
    RotationOrder YZX;
    // 0x04000006
    RotationOrder ZXY;
    // 0x04000007
    RotationOrder ZYX;
    // 0x04000008
    RotationOrder Default;
  }

  // token 0x02000006
  public sealed enum ShuffleComponent
  {
    // 0x04000009
    byte value__;
    // 0x0400000A
    ShuffleComponent LeftX;
    // 0x0400000B
    ShuffleComponent LeftY;
    // 0x0400000C
    ShuffleComponent LeftZ;
    // 0x0400000D
    ShuffleComponent LeftW;
    // 0x0400000E
    ShuffleComponent RightX;
    // 0x0400000F
    ShuffleComponent RightY;
    // 0x04000010
    ShuffleComponent RightZ;
    // 0x04000011
    ShuffleComponent RightW;
  }

  // token 0x02000007
  internal sealed struct IntFloatUnion
  {
    // 0x04000012
    int intValue;
    // 0x04000013
    float floatValue;
  }

  // token 0x02000008
  internal sealed struct LongDoubleUnion
  {
    // 0x04000014
    long longValue;
    // 0x04000015
    double doubleValue;
  }

namespace Unity.Mathematics
{
  // token 0x02000004
  public sealed interface math
  {
    // 0x0600000B  slot 65535  RVA 0x04AF6A74
    public static uint hash(Unity.Mathematics.double2 v);
    // 0x0600000C  slot 65535  RVA 0x04AF6AB8
    public static uint hash(Unity.Mathematics.double3 v);
    // 0x0600000D  slot 65535  RVA 0x04AF6B18
    public static uint hash(Unity.Mathematics.double4 v);
    // 0x0600000E  slot 65535  RVA 0x04AF6B98
    public static Unity.Mathematics.float2 float2(float x, float y);
    // 0x0600000F  slot 65535  RVA 0x04AF6B9C
    public static uint hash(Unity.Mathematics.float2 v);
    // 0x06000010  slot 65535  RVA 0x04AF6BD0
    public static Unity.Mathematics.float3 float3(float x, float y, float z);
    // 0x06000011  slot 65535  RVA 0x04AF6BD4
    public static Unity.Mathematics.float3 float3(float x, Unity.Mathematics.float2 yz);
    // 0x06000012  slot 65535  RVA 0x04AF6BD8
    public static uint hash(Unity.Mathematics.float3 v);
    // 0x06000013  slot 65535  RVA 0x04AF6C20
    public static Unity.Mathematics.float3x3 float3x3(Unity.Mathematics.float3 c0, Unity.Mathematics.float3 c1, Unity.Mathematics.float3 c2);
    // 0x06000014  slot 65535  RVA 0x04AF6C40
    public static uint hash(Unity.Mathematics.float3x3 v);
    // 0x06000015  slot 65535  RVA 0x04AF6CFC
    public static uint hash(Unity.Mathematics.float3x4 v);
    // 0x06000016  slot 65535  RVA 0x04AF6DF8
    public static Unity.Mathematics.float4 float4(float x, float y, float z, float w);
    // 0x06000017  slot 65535  RVA 0x04AF6DFC
    public static Unity.Mathematics.float4 float4(Unity.Mathematics.float3 xyz, float w);
    // 0x06000018  slot 65535  RVA 0x04AF6E00
    public static Unity.Mathematics.float4 float4(float v);
    // 0x06000019  slot 65535  RVA 0x04AF6E10
    public static uint hash(Unity.Mathematics.float4 v);
    // 0x0600001A  slot 65535  RVA 0x04AF6E70
    public static Unity.Mathematics.float4 shuffle(Unity.Mathematics.float4 left, Unity.Mathematics.float4 right, ShuffleComponent x, ShuffleComponent y, ShuffleComponent z, ShuffleComponent w);
    // 0x0600001B  slot 65535  RVA 0x04AF7178
    internal static float select_shuffle_component(Unity.Mathematics.float4 a, Unity.Mathematics.float4 b, ShuffleComponent component);
    // 0x0600001C  slot 65535  RVA 0x04AF7288
    public static Unity.Mathematics.float4x4 float4x4(Unity.Mathematics.float4 c0, Unity.Mathematics.float4 c1, Unity.Mathematics.float4 c2, Unity.Mathematics.float4 c3);
    // 0x0600001D  slot 65535  RVA 0x04AF72A4
    public static Unity.Mathematics.float4x4 float4x4(float m00, float m01, float m02, float m03, float m10, float m11, float m12, float m13, float m20, float m21, float m22, float m23, float m30, float m31, float m32, float m33);
    // 0x0600001E  slot 65535  RVA 0x04AF72E8
    public static Unity.Mathematics.float4x4 inverse(Unity.Mathematics.float4x4 m);
    // 0x0600001F  slot 65535  RVA 0x04AF748C
    public static float determinant(Unity.Mathematics.float4x4 m);
    // 0x06000020  slot 65535  RVA 0x04AF7564
    public static uint hash(Unity.Mathematics.float4x4 v);
    // 0x06000021  slot 65535  RVA 0x04AF76C8
    public static uint hash(Unity.Mathematics.half4 v);
    // 0x06000022  slot 65535  RVA 0x04AF772C
    public static uint hash(Unity.Mathematics.int2 v);
    // 0x06000023  slot 65535  RVA 0x04AF775C
    public static Unity.Mathematics.int3 int3(Unity.Mathematics.float3 v);
    // 0x06000024  slot 65535  RVA 0x04AF77A8
    public static uint hash(Unity.Mathematics.int3 v);
    // 0x06000025  slot 65535  RVA 0x04AF77E8
    public static uint hash(Unity.Mathematics.int4 v);
    // 0x06000026  slot 65535  RVA 0x04AF7840
    public static int asint(float x);
    // 0x06000027  slot 65535  RVA 0x04AF7848
    public static Unity.Mathematics.uint2 asuint(Unity.Mathematics.int2 x);
    // 0x06000028  slot 65535  RVA 0x04AF784C
    public static Unity.Mathematics.uint3 asuint(Unity.Mathematics.int3 x);
    // 0x06000029  slot 65535  RVA 0x04AF7854
    public static Unity.Mathematics.uint4 asuint(Unity.Mathematics.int4 x);
    // 0x0600002A  slot 65535  RVA 0x04AF7858
    public static uint asuint(float x);
    // 0x0600002B  slot 65535  RVA 0x04AF7860
    public static Unity.Mathematics.uint2 asuint(Unity.Mathematics.float2 x);
    // 0x0600002C  slot 65535  RVA 0x04AF7870
    public static Unity.Mathematics.uint3 asuint(Unity.Mathematics.float3 x);
    // 0x0600002D  slot 65535  RVA 0x04AF7884
    public static Unity.Mathematics.uint4 asuint(Unity.Mathematics.float4 x);
    // 0x0600002E  slot 65535  RVA 0x04AF78A0
    public static float asfloat(int x);
    // 0x0600002F  slot 65535  RVA 0x04AF78A8
    public static float asfloat(uint x);
    // 0x06000030  slot 65535  RVA 0x04AF78B0
    public static Unity.Mathematics.float3 asfloat(Unity.Mathematics.uint3 x);
    // 0x06000031  slot 65535  RVA 0x04AF78C4
    public static Unity.Mathematics.float4 asfloat(Unity.Mathematics.uint4 x);
    // 0x06000032  slot 65535  RVA 0x04AF78E0
    public static int min(int x, int y);
    // 0x06000033  slot 65535  RVA 0x04AF78EC
    public static uint min(uint x, uint y);
    // 0x06000034  slot 65535  RVA 0x04AF78F8
    public static long min(long x, long y);
    // 0x06000035  slot 65535  RVA 0x04AF7904
    public static float min(float x, float y);
    // 0x06000036  slot 65535  RVA 0x04AF7944
    public static Unity.Mathematics.float2 min(Unity.Mathematics.float2 x, Unity.Mathematics.float2 y);
    // 0x06000037  slot 65535  RVA 0x04AF79B8
    public static Unity.Mathematics.float3 min(Unity.Mathematics.float3 x, Unity.Mathematics.float3 y);
    // 0x06000038  slot 65535  RVA 0x04AF7A60
    public static int max(int x, int y);
    // 0x06000039  slot 65535  RVA 0x04AF7A6C
    public static uint max(uint x, uint y);
    // 0x0600003A  slot 65535  RVA 0x04AF7A78
    public static long max(long x, long y);
    // 0x0600003B  slot 65535  RVA 0x04AF7A84
    public static float max(float x, float y);
    // 0x0600003C  slot 65535  RVA 0x04AF7AC4
    public static Unity.Mathematics.float2 max(Unity.Mathematics.float2 x, Unity.Mathematics.float2 y);
    // 0x0600003D  slot 65535  RVA 0x04AF7B38
    public static Unity.Mathematics.float3 max(Unity.Mathematics.float3 x, Unity.Mathematics.float3 y);
    // 0x0600003E  slot 65535  RVA 0x04AF7BE0
    public static float lerp(float x, float y, float s);
    // 0x0600003F  slot 65535  RVA 0x04AF7BF0
    public static Unity.Mathematics.float2 lerp(Unity.Mathematics.float2 x, Unity.Mathematics.float2 y, float s);
    // 0x06000040  slot 65535  RVA 0x04AF7C0C
    public static Unity.Mathematics.float3 lerp(Unity.Mathematics.float3 x, Unity.Mathematics.float3 y, float s);
    // 0x06000041  slot 65535  RVA 0x04AF7C34
    public static Unity.Mathematics.float4 lerp(Unity.Mathematics.float4 x, Unity.Mathematics.float4 y, float s);
    // 0x06000042  slot 65535  RVA 0x04AF7C6C
    public static float unlerp(float a, float b, float x);
    // 0x06000043  slot 65535  RVA 0x04AF7C7C
    public static float remap(float a, float b, float c, float d, float x);
    // 0x06000044  slot 65535  RVA 0x04AF7C98
    public static float clamp(float x, float a, float b);
    // 0x06000045  slot 65535  RVA 0x04AF7D00
    public static Unity.Mathematics.float2 clamp(Unity.Mathematics.float2 x, Unity.Mathematics.float2 a, Unity.Mathematics.float2 b);
    // 0x06000046  slot 65535  RVA 0x04AF7DC0
    public static Unity.Mathematics.float3 clamp(Unity.Mathematics.float3 x, Unity.Mathematics.float3 a, Unity.Mathematics.float3 b);
    // 0x06000047  slot 65535  RVA 0x04AF7EE0
    public static float saturate(float x);
    // 0x06000048  slot 65535  RVA 0x04AF7F40
    public static Unity.Mathematics.float2 saturate(Unity.Mathematics.float2 x);
    // 0x06000049  slot 65535  RVA 0x04AF7FF0
    public static int abs(int x);
    // 0x0600004A  slot 65535  RVA 0x04AF8000
    public static float abs(float x);
    // 0x0600004B  slot 65535  RVA 0x04AF8008
    public static Unity.Mathematics.float3 abs(Unity.Mathematics.float3 x);
    // 0x0600004C  slot 65535  RVA 0x04AF8018
    public static Unity.Mathematics.float4 abs(Unity.Mathematics.float4 x);
    // 0x0600004D  slot 65535  RVA 0x04AF802C
    public static float dot(Unity.Mathematics.float2 x, Unity.Mathematics.float2 y);
    // 0x0600004E  slot 65535  RVA 0x04AF803C
    public static float dot(Unity.Mathematics.float3 x, Unity.Mathematics.float3 y);
    // 0x0600004F  slot 65535  RVA 0x04AF8054
    public static float dot(Unity.Mathematics.float4 x, Unity.Mathematics.float4 y);
    // 0x06000050  slot 65535  RVA 0x04AF8074
    public static float tan(float x);
    // 0x06000051  slot 65535  RVA 0x04AF80E4
    public static float atan2(float y, float x);
    // 0x06000052  slot 65535  RVA 0x04AF815C
    public static float cos(float x);
    // 0x06000053  slot 65535  RVA 0x04AF81CC
    public static Unity.Mathematics.float3 cos(Unity.Mathematics.float3 x);
    // 0x06000054  slot 65535  RVA 0x04AF82DC
    public static float acos(float x);
    // 0x06000055  slot 65535  RVA 0x04AF834C
    public static float sin(float x);
    // 0x06000056  slot 65535  RVA 0x04AF83BC
    public static Unity.Mathematics.float3 sin(Unity.Mathematics.float3 x);
    // 0x06000057  slot 65535  RVA 0x04AF84CC
    public static float floor(float x);
    // 0x06000058  slot 65535  RVA 0x04AF8534
    public static Unity.Mathematics.float2 floor(Unity.Mathematics.float2 x);
    // 0x06000059  slot 65535  RVA 0x04AF85E4
    public static Unity.Mathematics.float3 floor(Unity.Mathematics.float3 x);
    // 0x0600005A  slot 65535  RVA 0x04AF86E4
    public static Unity.Mathematics.float4 floor(Unity.Mathematics.float4 x);
    // 0x0600005B  slot 65535  RVA 0x04AF882C
    public static float ceil(float x);
    // 0x0600005C  slot 65535  RVA 0x04AF8894
    public static float frac(float x);
    // 0x0600005D  slot 65535  RVA 0x04AF8900
    public static Unity.Mathematics.float2 frac(Unity.Mathematics.float2 x);
    // 0x0600005E  slot 65535  RVA 0x04AF89BC
    public static Unity.Mathematics.float3 frac(Unity.Mathematics.float3 x);
    // 0x0600005F  slot 65535  RVA 0x04AF8AC8
    public static Unity.Mathematics.float4 frac(Unity.Mathematics.float4 x);
    // 0x06000060  slot 65535  RVA 0x04AF8C24
    public static float rcp(float x);
    // 0x06000061  slot 65535  RVA 0x04AF8C30
    public static float sign(float x);
    // 0x06000062  slot 65535  RVA 0x04AF8C4C
    public static Unity.Mathematics.float3 sign(Unity.Mathematics.float3 x);
    // 0x06000063  slot 65535  RVA 0x04AF8C88
    public static float pow(float x, float y);
    // 0x06000064  slot 65535  RVA 0x04AF8D04
    public static float log(float x);
    // 0x06000065  slot 65535  RVA 0x04AF8D74
    public static float log2(float x);
    // 0x06000066  slot 65535  RVA 0x04AF8DEC
    public static float sqrt(float x);
    // 0x06000067  slot 65535  RVA 0x04AF8E70
    public static float rsqrt(float x);
    // 0x06000068  slot 65535  RVA 0x04AF8EF0
    public static Unity.Mathematics.float2 normalize(Unity.Mathematics.float2 x);
    // 0x06000069  slot 65535  RVA 0x04AF8F90
    public static Unity.Mathematics.float3 normalize(Unity.Mathematics.float3 x);
    // 0x0600006A  slot 65535  RVA 0x04AF9048
    public static Unity.Mathematics.float4 normalize(Unity.Mathematics.float4 x);
    // 0x0600006B  slot 65535  RVA 0x04AF9110
    public static float length(Unity.Mathematics.float3 x);
    // 0x0600006C  slot 65535  RVA 0x04AF91A4
    public static float lengthsq(Unity.Mathematics.float3 x);
    // 0x0600006D  slot 65535  RVA 0x04AF91BC
    public static float distance(Unity.Mathematics.float3 x, Unity.Mathematics.float3 y);
    // 0x0600006E  slot 65535  RVA 0x04AF925C
    public static float distancesq(Unity.Mathematics.float3 x, Unity.Mathematics.float3 y);
    // 0x0600006F  slot 65535  RVA 0x04AF9280
    public static Unity.Mathematics.float3 cross(Unity.Mathematics.float3 x, Unity.Mathematics.float3 y);
    // 0x06000070  slot 65535  RVA 0x04AF92A8
    public static float smoothstep(float a, float b, float x);
    // 0x06000071  slot 65535  RVA 0x04AF9328
    public static int select(int a, int b, bool c);
    // 0x06000072  slot 65535  RVA 0x04AF9334
    public static uint select(uint a, uint b, bool c);
    // 0x06000073  slot 65535  RVA 0x04AF9340
    public static float select(float a, float b, bool c);
    // 0x06000074  slot 65535  RVA 0x04AF934C
    public static void sincos(float x, float s, float c);
    // 0x06000075  slot 65535  RVA 0x04AF941C
    public static void sincos(Unity.Mathematics.float3 x, Unity.Mathematics.float3 s, Unity.Mathematics.float3 c);
    // 0x06000076  slot 65535  RVA 0x04AF9624
    public static int lzcnt(int x);
    // 0x06000077  slot 65535  RVA 0x04AF9660
    public static int lzcnt(uint x);
    // 0x06000078  slot 65535  RVA 0x04AF969C
    public static int tzcnt(int x);
    // 0x06000079  slot 65535  RVA 0x04AF96D8
    public static int tzcnt(uint x);
    // 0x0600007A  slot 65535  RVA 0x04AF9714
    public static int ceilpow2(int x);
    // 0x0600007B  slot 65535  RVA 0x04AF9734
    public static float radians(float x);
    // 0x0600007C  slot 65535  RVA 0x04AF9744
    public static float degrees(float x);
    // 0x0600007D  slot 65535  RVA 0x04AF9754
    public static uint csum(Unity.Mathematics.uint2 x);
    // 0x0600007E  slot 65535  RVA 0x04AF9760
    public static uint csum(Unity.Mathematics.uint3 x);
    // 0x0600007F  slot 65535  RVA 0x04AF9770
    public static uint csum(Unity.Mathematics.uint4 x);
    // 0x06000080  slot 65535  RVA 0x04AF9788
    public static float f16tof32(uint x);
    // 0x06000081  slot 65535  RVA 0x04AF97E4
    public static uint f32tof16(float x);
    // 0x06000082  slot 65535  RVA 0x04AF9884
    public static Unity.Mathematics.float3 up();
    // 0x06000083  slot 65535  RVA 0x04AF9894
    internal static Unity.Mathematics.float4 movelh(Unity.Mathematics.float4 a, Unity.Mathematics.float4 b);
    // 0x06000084  slot 65535  RVA 0x04AF98A0
    internal static Unity.Mathematics.float4 movehl(Unity.Mathematics.float4 a, Unity.Mathematics.float4 b);
    // 0x06000085  slot 65535  RVA 0x04AF98AC
    internal static uint fold_to_uint(double x);
    // 0x06000086  slot 65535  RVA 0x04AF98BC
    internal static Unity.Mathematics.uint2 fold_to_uint(Unity.Mathematics.double2 x);
    // 0x06000087  slot 65535  RVA 0x04AF98DC
    internal static Unity.Mathematics.uint3 fold_to_uint(Unity.Mathematics.double3 x);
    // 0x06000088  slot 65535  RVA 0x04AF9908
    internal static Unity.Mathematics.uint4 fold_to_uint(Unity.Mathematics.double4 x);
    // 0x06000089  slot 65535  RVA 0x04AF9944
    public static Unity.Mathematics.float3x3 float3x3(Unity.Mathematics.quaternion rotation);
    // 0x0600008A  slot 65535  RVA 0x04AF9958
    public static Unity.Mathematics.float3 mul(Unity.Mathematics.float3x3 a, Unity.Mathematics.float3 b);
    // 0x0600008B  slot 65535  RVA 0x04AF99A0
    public static Unity.Mathematics.float4 mul(Unity.Mathematics.float4x4 a, Unity.Mathematics.float4 b);
    // 0x0600008C  slot 65535  RVA 0x04AF99D4
    public static Unity.Mathematics.float4x4 mul(Unity.Mathematics.float4x4 a, Unity.Mathematics.float4x4 b);
    // 0x0600008D  slot 65535  RVA 0x04AF9A80
    public static Unity.Mathematics.quaternion quaternion(Unity.Mathematics.float4 value);
    // 0x0600008E  slot 65535  RVA 0x04AF9A84
    public static Unity.Mathematics.quaternion quaternion(Unity.Mathematics.float3x3 m);
    // 0x0600008F  slot 65535  RVA 0x04AF9C9C
    public static Unity.Mathematics.quaternion inverse(Unity.Mathematics.quaternion q);
    // 0x06000090  slot 65535  RVA 0x04AF9CD4
    public static float dot(Unity.Mathematics.quaternion a, Unity.Mathematics.quaternion b);
    // 0x06000091  slot 65535  RVA 0x04AF9CF4
    public static Unity.Mathematics.quaternion normalize(Unity.Mathematics.quaternion q);
    // 0x06000092  slot 65535  RVA 0x04AF9DBC
    public static Unity.Mathematics.quaternion mul(Unity.Mathematics.quaternion a, Unity.Mathematics.quaternion b);
    // 0x06000093  slot 65535  RVA 0x04AF9E30
    public static Unity.Mathematics.float3 mul(Unity.Mathematics.quaternion q, Unity.Mathematics.float3 v);
    // 0x06000094  slot 65535  RVA 0x04AF9EAC
    public static Unity.Mathematics.quaternion nlerp(Unity.Mathematics.quaternion q1, Unity.Mathematics.quaternion q2, float t);
    // 0x06000095  slot 65535  RVA 0x04AF9FCC
    public static Unity.Mathematics.quaternion slerp(Unity.Mathematics.quaternion q1, Unity.Mathematics.quaternion q2, float t);
    // 0x06000096  slot 65535  RVA 0x04AFA2FC
    public static uint hash(Unity.Mathematics.quaternion q);
    // 0x06000097  slot 65535  RVA 0x04AFA35C
    public static Unity.Mathematics.float3 forward(Unity.Mathematics.quaternion q);
    // 0x06000098  slot 65535  RVA 0x04AFA3D4
    public static Unity.Mathematics.uint2 uint2(uint x, uint y);
    // 0x06000099  slot 65535  RVA 0x04AFA3E0
    public static uint hash(Unity.Mathematics.uint2 v);
    // 0x0600009A  slot 65535  RVA 0x04AFA410
    public static Unity.Mathematics.uint3 uint3(uint x, uint y, uint z);
    // 0x0600009B  slot 65535  RVA 0x04AFA420
    public static uint hash(Unity.Mathematics.uint3 v);
    // 0x0600009C  slot 65535  RVA 0x04AFA460
    public static Unity.Mathematics.uint4 uint4(uint x, uint y, uint z, uint w);
    // 0x0600009D  slot 65535  RVA 0x04AFA478
    public static Unity.Mathematics.uint4 uint4(int v);
    // 0x0600009E  slot 65535  RVA 0x04AFA488
    public static uint hash(Unity.Mathematics.uint4 v);
  }
}

  // token 0x0200000A
  internal sealed class DebuggerProxy
  {
  }

namespace Unity.Mathematics
{
  // token 0x02000009
  public sealed struct double2
  {
    // 0x04000016
    double x;
    // 0x04000017
    double y;
    // 0x0600009F  slot 65535  RVA 0x04AF1868
    public void .ctor(double x, double y);
    // 0x060000A0  slot 4  RVA 0x04AF1870
    public virtual sealed bool Equals(Unity.Mathematics.double2 rhs);
    // 0x060000A1  slot 0  RVA 0x04AF1894
    public virtual bool Equals(object o);
    // 0x060000A2  slot 2  RVA 0x04AF1928
    public virtual int GetHashCode();
    // 0x060000A3  slot 3  RVA 0x04AF1968
    public virtual string ToString();
    // 0x060000A4  slot 5  RVA 0x04AF1A14
    public virtual sealed string ToString(string format, System.IFormatProvider formatProvider);
  }
}

  // token 0x0200000C
  internal sealed class DebuggerProxy
  {
  }

namespace Unity.Mathematics
{
  // token 0x0200000B
  public sealed struct double3
  {
    // 0x04000018
    double x;
    // 0x04000019
    double y;
    // 0x0400001A
    double z;
    // 0x060000A5  slot 65535  RVA 0x04AF1AA8
    public void .ctor(double x, double y, double z);
    // 0x060000A6  slot 4  RVA 0x04AF1AB4
    public virtual sealed bool Equals(Unity.Mathematics.double3 rhs);
    // 0x060000A7  slot 0  RVA 0x04AF1AE4
    public virtual bool Equals(object o);
    // 0x060000A8  slot 2  RVA 0x04AF1B88
    public virtual int GetHashCode();
    // 0x060000A9  slot 3  RVA 0x04AF1BE0
    public virtual string ToString();
    // 0x060000AA  slot 5  RVA 0x04AF1CA8
    public virtual sealed string ToString(string format, System.IFormatProvider formatProvider);
  }
}

  // token 0x0200000E
  internal sealed class DebuggerProxy
  {
  }

namespace Unity.Mathematics
{
  // token 0x0200000D
  public sealed struct double4
  {
    // 0x0400001B
    double x;
    // 0x0400001C
    double y;
    // 0x0400001D
    double z;
    // 0x0400001E
    double w;
    // 0x060000AB  slot 65535  RVA 0x04AF1D60
    public void .ctor(double x, double y, double z, double w);
    // 0x060000AC  slot 4  RVA 0x04AF1D6C
    public virtual sealed bool Equals(Unity.Mathematics.double4 rhs);
    // 0x060000AD  slot 0  RVA 0x04AF1DA8
    public virtual bool Equals(object o);
    // 0x060000AE  slot 2  RVA 0x04AF1E5C
    public virtual int GetHashCode();
    // 0x060000AF  slot 3  RVA 0x04AF1ED4
    public virtual string ToString();
    // 0x060000B0  slot 5  RVA 0x04AF208C
    public virtual sealed string ToString(string format, System.IFormatProvider formatProvider);
  }
}

  // token 0x02000010
  internal sealed class DebuggerProxy
  {
  }

namespace Unity.Mathematics
{
  // token 0x0200000F
  public sealed struct float2
  {
    // 0x0400001F
    float x;
    // 0x04000020
    float y;
    // 0x04000021
    Unity.Mathematics.float2 zero;
    // 0x060000B1  slot 65535  RVA 0x04AF2234
    public void .ctor(float x, float y);
    // 0x060000B2  slot 65535  RVA 0x04AF223C
    public void .ctor(float v);
    // 0x060000B3  slot 65535  RVA 0x04AF2244
    public static Unity.Mathematics.float2 op_Multiply(Unity.Mathematics.float2 lhs, Unity.Mathematics.float2 rhs);
    // 0x060000B4  slot 65535  RVA 0x04AF2250
    public static Unity.Mathematics.float2 op_Multiply(Unity.Mathematics.float2 lhs, float rhs);
    // 0x060000B5  slot 65535  RVA 0x04AF225C
    public static Unity.Mathematics.float2 op_Multiply(float lhs, Unity.Mathematics.float2 rhs);
    // 0x060000B6  slot 65535  RVA 0x04AF226C
    public static Unity.Mathematics.float2 op_Addition(Unity.Mathematics.float2 lhs, Unity.Mathematics.float2 rhs);
    // 0x060000B7  slot 65535  RVA 0x04AF2278
    public static Unity.Mathematics.float2 op_Addition(Unity.Mathematics.float2 lhs, float rhs);
    // 0x060000B8  slot 65535  RVA 0x04AF2284
    public static Unity.Mathematics.float2 op_Subtraction(Unity.Mathematics.float2 lhs, Unity.Mathematics.float2 rhs);
    // 0x060000B9  slot 65535  RVA 0x04AF2290
    public static Unity.Mathematics.float2 op_Subtraction(Unity.Mathematics.float2 lhs, float rhs);
    // 0x060000BA  slot 65535  RVA 0x04AF229C
    public static Unity.Mathematics.float2 op_Division(Unity.Mathematics.float2 lhs, float rhs);
    // 0x060000BB  slot 65535  RVA 0x04AF22A8
    public Unity.Mathematics.float4 get_xyxy();
    // 0x060000BC  slot 65535  RVA 0x04AF22B8
    public Unity.Mathematics.float3 get_xyx();
    // 0x060000BD  slot 65535  RVA 0x04AF22C4
    public Unity.Mathematics.float2 get_xy();
    // 0x060000BE  slot 65535  RVA 0x04AF22CC
    public Unity.Mathematics.float2 get_yx();
    // 0x060000BF  slot 4  RVA 0x04AF22D4
    public virtual sealed bool Equals(Unity.Mathematics.float2 rhs);
    // 0x060000C0  slot 0  RVA 0x04AF22F8
    public virtual bool Equals(object o);
    // 0x060000C1  slot 2  RVA 0x04AF238C
    public virtual int GetHashCode();
    // 0x060000C2  slot 3  RVA 0x04AF23BC
    public virtual string ToString();
    // 0x060000C3  slot 5  RVA 0x04AF2460
    public virtual sealed string ToString(string format, System.IFormatProvider formatProvider);
    // 0x17000001
    public T xyxy { get; set; }
    // 0x17000002
    public T xyx { get; set; }
    // 0x17000003
    public TProcessor xy { get; set; }
    // 0x17000004
    public ArrayType yx { get; set; }
  }
}

  // token 0x02000012
  internal sealed class DebuggerProxy
  {
  }

namespace Unity.Mathematics
{
  // token 0x02000011
  public sealed struct float3
  {
    // 0x04000022
    float x;
    // 0x04000023
    float y;
    // 0x04000024
    float z;
    // 0x04000025
    Unity.Mathematics.float3 zero;
    // 0x060000C4  slot 65535  RVA 0x04AF24F4
    public void .ctor(float x, float y, float z);
    // 0x060000C5  slot 65535  RVA 0x04AF2500
    public void .ctor(float x, Unity.Mathematics.float2 yz);
    // 0x060000C6  slot 65535  RVA 0x04AF250C
    public void .ctor(Unity.Mathematics.float3 xyz);
    // 0x060000C7  slot 65535  RVA 0x04AF2518
    public void .ctor(float v);
    // 0x060000C8  slot 65535  RVA 0x04AF2524
    public void .ctor(int v);
    // 0x060000C9  slot 65535  RVA 0x04AF2534
    public static Unity.Mathematics.float3 op_Implicit(float v);
    // 0x060000CA  slot 65535  RVA 0x04AF2540
    public static Unity.Mathematics.float3 op_Implicit(int v);
    // 0x060000CB  slot 65535  RVA 0x04AF2550
    public static Unity.Mathematics.float3 op_Multiply(Unity.Mathematics.float3 lhs, Unity.Mathematics.float3 rhs);
    // 0x060000CC  slot 65535  RVA 0x04AF2560
    public static Unity.Mathematics.float3 op_Multiply(Unity.Mathematics.float3 lhs, float rhs);
    // 0x060000CD  slot 65535  RVA 0x04AF2570
    public static Unity.Mathematics.float3 op_Multiply(float lhs, Unity.Mathematics.float3 rhs);
    // 0x060000CE  slot 65535  RVA 0x04AF2584
    public static Unity.Mathematics.float3 op_Addition(Unity.Mathematics.float3 lhs, Unity.Mathematics.float3 rhs);
    // 0x060000CF  slot 65535  RVA 0x04AF2594
    public static Unity.Mathematics.float3 op_Addition(Unity.Mathematics.float3 lhs, float rhs);
    // 0x060000D0  slot 65535  RVA 0x04AF25A4
    public static Unity.Mathematics.float3 op_Addition(float lhs, Unity.Mathematics.float3 rhs);
    // 0x060000D1  slot 65535  RVA 0x04AF25B8
    public static Unity.Mathematics.float3 op_Subtraction(Unity.Mathematics.float3 lhs, Unity.Mathematics.float3 rhs);
    // 0x060000D2  slot 65535  RVA 0x04AF25C8
    public static Unity.Mathematics.float3 op_Subtraction(Unity.Mathematics.float3 lhs, float rhs);
    // 0x060000D3  slot 65535  RVA 0x04AF25D8
    public static Unity.Mathematics.float3 op_Subtraction(float lhs, Unity.Mathematics.float3 rhs);
    // 0x060000D4  slot 65535  RVA 0x04AF25EC
    public static Unity.Mathematics.float3 op_Division(Unity.Mathematics.float3 lhs, Unity.Mathematics.float3 rhs);
    // 0x060000D5  slot 65535  RVA 0x04AF25FC
    public static Unity.Mathematics.float3 op_Division(Unity.Mathematics.float3 lhs, float rhs);
    // 0x060000D6  slot 65535  RVA 0x04AF260C
    public static Unity.Mathematics.float3 op_UnaryNegation(Unity.Mathematics.float3 val);
    // 0x060000D7  slot 65535  RVA 0x04AF261C
    public Unity.Mathematics.float4 get_yxxy();
    // 0x060000D8  slot 65535  RVA 0x04AF262C
    public Unity.Mathematics.float4 get_zzyz();
    // 0x060000D9  slot 65535  RVA 0x04AF2640
    public Unity.Mathematics.float3 get_xyz();
    // 0x060000DA  slot 65535  RVA 0x04AF264C
    public Unity.Mathematics.float3 get_yzx();
    // 0x060000DB  slot 65535  RVA 0x04AF2658
    public Unity.Mathematics.float2 get_xx();
    // 0x060000DC  slot 65535  RVA 0x04AF2664
    public Unity.Mathematics.float2 get_xy();
    // 0x060000DD  slot 65535  RVA 0x04AF266C
    public Unity.Mathematics.float2 get_xz();
    // 0x060000DE  slot 65535  RVA 0x04AF2678
    public Unity.Mathematics.float2 get_yz();
    // 0x060000DF  slot 65535  RVA 0x04AF2680
    public Unity.Mathematics.float2 get_zy();
    // 0x060000E0  slot 65535  RVA 0x04AF2688
    public float get_Item(int index);
    // 0x060000E1  slot 4  RVA 0x04AF2690
    public virtual sealed bool Equals(Unity.Mathematics.float3 rhs);
    // 0x060000E2  slot 0  RVA 0x04AF26C0
    public virtual bool Equals(object o);
    // 0x060000E3  slot 2  RVA 0x04AF2764
    public virtual int GetHashCode();
    // 0x060000E4  slot 3  RVA 0x04AF27A8
    public virtual string ToString();
    // 0x060000E5  slot 5  RVA 0x04AF2870
    public virtual sealed string ToString(string format, System.IFormatProvider formatProvider);
    // 0x060000E6  slot 65535  RVA 0x04AF2928
    public static UnityEngine.Vector3 op_Implicit(Unity.Mathematics.float3 v);
    // 0x060000E7  slot 65535  RVA 0x04AF292C
    public static Unity.Mathematics.float3 op_Implicit(UnityEngine.Vector3 v);
    // 0x17000005
    public FieldType yxxy { get; set; }
    // 0x17000006
    public FieldType zzyz { get; set; }
    // 0x17000007
    public ReturnType xyz { get; set; }
    // 0x17000008
    public ReturnType yzx { get; set; }
    // 0x17000009
    public ReturnType xx { get; set; }
    // 0x1700000A
    public ReturnType xy { get; set; }
    // 0x1700000B
    public ReturnType xz { get; set; }
    // 0x1700000C
    public T yz { get; set; }
    // 0x1700000D
    public T zy { get; set; }
    // 0x1700000E
    public FieldType Item { get; set; }
  }
}

namespace Unity.Mathematics
{
  // token 0x02000013
  public sealed struct float3x3
  {
    // 0x04000026
    Unity.Mathematics.float3 c0;
    // 0x04000027
    Unity.Mathematics.float3 c1;
    // 0x04000028
    Unity.Mathematics.float3 c2;
    // 0x04000029
    Unity.Mathematics.float3x3 identity;
    // 0x0400002A
    Unity.Mathematics.float3x3 zero;
    // 0x060000E8  slot 65535  RVA 0x04AF2930
    public void .ctor(Unity.Mathematics.float3 c0, Unity.Mathematics.float3 c1, Unity.Mathematics.float3 c2);
    // 0x060000E9  slot 65535  RVA 0x04AF2950
    public void .ctor(float m00, float m01, float m02, float m10, float m11, float m12, float m20, float m21, float m22);
    // 0x060000EA  slot 65535  RVA 0x04AF296C
    public void .ctor(int v);
    // 0x060000EB  slot 65535  RVA 0x04AF2984
    public static Unity.Mathematics.float3x3 op_Implicit(int v);
    // 0x060000EC  slot 65535  RVA 0x04AF299C
    public Unity.Mathematics.float3 get_Item(int index);
    // 0x060000ED  slot 4  RVA 0x04AF29A8
    public virtual sealed bool Equals(Unity.Mathematics.float3x3 rhs);
    // 0x060000EE  slot 0  RVA 0x04AF2A44
    public virtual bool Equals(object o);
    // 0x060000EF  slot 2  RVA 0x04AF2B48
    public virtual int GetHashCode();
    // 0x060000F0  slot 3  RVA 0x04AF2C04
    public virtual string ToString();
    // 0x060000F1  slot 5  RVA 0x04AF2EFC
    public virtual sealed string ToString(string format, System.IFormatProvider formatProvider);
    // 0x060000F2  slot 65535  RVA 0x04AF31E4
    public void .ctor(Unity.Mathematics.quaternion q);
    // 0x060000F3  slot 65535  RVA 0x04AF32C4
    private static void .cctor();
    // 0x1700000F
    public T Item { get; set; }
  }
}

namespace Unity.Mathematics
{
  // token 0x02000014
  public sealed struct float3x4
  {
    // 0x0400002B
    Unity.Mathematics.float3 c0;
    // 0x0400002C
    Unity.Mathematics.float3 c1;
    // 0x0400002D
    Unity.Mathematics.float3 c2;
    // 0x0400002E
    Unity.Mathematics.float3 c3;
    // 0x0400002F
    Unity.Mathematics.float3x4 zero;
    // 0x060000F4  slot 65535  RVA 0x04AF3320
    public void .ctor(int v);
    // 0x060000F5  slot 65535  RVA 0x04AF3334
    public static Unity.Mathematics.float3x4 op_Implicit(int v);
    // 0x060000F6  slot 65535  RVA 0x04AF3348
    public Unity.Mathematics.float3 get_Item(int index);
    // 0x060000F7  slot 4  RVA 0x04AF3354
    public virtual sealed bool Equals(Unity.Mathematics.float3x4 rhs);
    // 0x060000F8  slot 0  RVA 0x04AF3420
    public virtual bool Equals(object o);
    // 0x060000F9  slot 2  RVA 0x04AF3554
    public virtual int GetHashCode();
    // 0x060000FA  slot 3  RVA 0x04AF3648
    public virtual string ToString();
    // 0x060000FB  slot 5  RVA 0x04AF3A00
    public virtual sealed string ToString(string format, System.IFormatProvider formatProvider);
    // 0x17000010
    public T Item { get; set; }
  }
}

  // token 0x02000016
  internal sealed class DebuggerProxy
  {
  }

namespace Unity.Mathematics
{
  // token 0x02000015
  public sealed struct float4
  {
    // 0x04000030
    float x;
    // 0x04000031
    float y;
    // 0x04000032
    float z;
    // 0x04000033
    float w;
    // 0x04000034
    Unity.Mathematics.float4 zero;
    // 0x060000FC  slot 65535  RVA 0x04AF3DA8
    public void .ctor(float x, float y, float z, float w);
    // 0x060000FD  slot 65535  RVA 0x04AF3DB4
    public void .ctor(Unity.Mathematics.float3 xyz, float w);
    // 0x060000FE  slot 65535  RVA 0x04AF3DC0
    public void .ctor(float v);
    // 0x060000FF  slot 65535  RVA 0x04AF3DCC
    public void .ctor(int v);
    // 0x06000100  slot 65535  RVA 0x04AF3DDC
    public static Unity.Mathematics.float4 op_Implicit(int v);
    // 0x06000101  slot 65535  RVA 0x04AF3DF0
    public static Unity.Mathematics.float4 op_Multiply(Unity.Mathematics.float4 lhs, Unity.Mathematics.float4 rhs);
    // 0x06000102  slot 65535  RVA 0x04AF3E04
    public static Unity.Mathematics.float4 op_Multiply(Unity.Mathematics.float4 lhs, float rhs);
    // 0x06000103  slot 65535  RVA 0x04AF3E18
    public static Unity.Mathematics.float4 op_Multiply(float lhs, Unity.Mathematics.float4 rhs);
    // 0x06000104  slot 65535  RVA 0x04AF3E30
    public static Unity.Mathematics.float4 op_Addition(Unity.Mathematics.float4 lhs, Unity.Mathematics.float4 rhs);
    // 0x06000105  slot 65535  RVA 0x04AF3E44
    public static Unity.Mathematics.float4 op_Addition(Unity.Mathematics.float4 lhs, float rhs);
    // 0x06000106  slot 65535  RVA 0x04AF3E58
    public static Unity.Mathematics.float4 op_Subtraction(Unity.Mathematics.float4 lhs, Unity.Mathematics.float4 rhs);
    // 0x06000107  slot 65535  RVA 0x04AF3E6C
    public static Unity.Mathematics.float4 op_Subtraction(Unity.Mathematics.float4 lhs, float rhs);
    // 0x06000108  slot 65535  RVA 0x04AF3E80
    public static Unity.Mathematics.float4 op_Subtraction(float lhs, Unity.Mathematics.float4 rhs);
    // 0x06000109  slot 65535  RVA 0x04AF3E98
    public static Unity.Mathematics.float4 op_Division(Unity.Mathematics.float4 lhs, Unity.Mathematics.float4 rhs);
    // 0x0600010A  slot 65535  RVA 0x04AF3EAC
    public static Unity.Mathematics.float4 op_UnaryNegation(Unity.Mathematics.float4 val);
    // 0x0600010B  slot 65535  RVA 0x04AF3EC0
    public Unity.Mathematics.float4 get_xxzz();
    // 0x0600010C  slot 65535  RVA 0x04AF3ED4
    public Unity.Mathematics.float4 get_xyzx();
    // 0x0600010D  slot 65535  RVA 0x04AF3EE4
    public Unity.Mathematics.float4 get_xzxz();
    // 0x0600010E  slot 65535  RVA 0x04AF3EF8
    public Unity.Mathematics.float4 get_yyww();
    // 0x0600010F  slot 65535  RVA 0x04AF3F0C
    public Unity.Mathematics.float4 get_yzxy();
    // 0x06000110  slot 65535  RVA 0x04AF3F1C
    public Unity.Mathematics.float4 get_yzxz();
    // 0x06000111  slot 65535  RVA 0x04AF3F2C
    public Unity.Mathematics.float4 get_zxyy();
    // 0x06000112  slot 65535  RVA 0x04AF3F3C
    public Unity.Mathematics.float4 get_zxyz();
    // 0x06000113  slot 65535  RVA 0x04AF3F4C
    public Unity.Mathematics.float4 get_zwxy();
    // 0x06000114  slot 65535  RVA 0x04AF3F58
    public Unity.Mathematics.float4 get_wzyx();
    // 0x06000115  slot 65535  RVA 0x04AF3F64
    public Unity.Mathematics.float4 get_wwwx();
    // 0x06000116  slot 65535  RVA 0x04AF3F78
    public Unity.Mathematics.float4 get_wwww();
    // 0x06000117  slot 65535  RVA 0x04AF3F8C
    public Unity.Mathematics.float3 get_xyz();
    // 0x06000118  slot 65535  RVA 0x04AF3F98
    public void set_xyz(Unity.Mathematics.float3 value);
    // 0x06000119  slot 65535  RVA 0x04AF3FA4
    public Unity.Mathematics.float3 get_yxw();
    // 0x0600011A  slot 65535  RVA 0x04AF3FB0
    public Unity.Mathematics.float3 get_zwx();
    // 0x0600011B  slot 65535  RVA 0x04AF3FBC
    public Unity.Mathematics.float3 get_wzy();
    // 0x0600011C  slot 65535  RVA 0x04AF3FC8
    public Unity.Mathematics.float3 get_www();
    // 0x0600011D  slot 65535  RVA 0x04AF3FD8
    public Unity.Mathematics.float2 get_xx();
    // 0x0600011E  slot 65535  RVA 0x04AF3FE4
    public Unity.Mathematics.float2 get_xy();
    // 0x0600011F  slot 65535  RVA 0x04AF3FEC
    public void set_xy(Unity.Mathematics.float2 value);
    // 0x06000120  slot 65535  RVA 0x04AF3FF4
    public Unity.Mathematics.float2 get_xz();
    // 0x06000121  slot 65535  RVA 0x04AF4000
    public Unity.Mathematics.float2 get_yy();
    // 0x06000122  slot 65535  RVA 0x04AF400C
    public Unity.Mathematics.float2 get_yw();
    // 0x06000123  slot 65535  RVA 0x04AF4018
    public Unity.Mathematics.float2 get_zw();
    // 0x06000124  slot 65535  RVA 0x04AF4020
    public float get_Item(int index);
    // 0x06000125  slot 65535  RVA 0x04AF4028
    public void set_Item(int index, float value);
    // 0x06000126  slot 4  RVA 0x04AF4030
    public virtual sealed bool Equals(Unity.Mathematics.float4 rhs);
    // 0x06000127  slot 0  RVA 0x04AF406C
    public virtual bool Equals(object o);
    // 0x06000128  slot 2  RVA 0x04AF4120
    public virtual int GetHashCode();
    // 0x06000129  slot 3  RVA 0x04AF4178
    public virtual string ToString();
    // 0x0600012A  slot 5  RVA 0x04AF4330
    public virtual sealed string ToString(string format, System.IFormatProvider formatProvider);
    // 0x0600012B  slot 65535  RVA 0x04AF44D8
    public static Unity.Mathematics.float4 op_Implicit(UnityEngine.Vector4 v);
    // 0x0600012C  slot 65535  RVA 0x04AF44DC
    public static UnityEngine.Vector4 op_Implicit(Unity.Mathematics.float4 v);
    // 0x17000011
    public ReturnType xxzz { get; set; }
    // 0x17000012
    public ReturnType xyzx { get; set; }
    // 0x17000013
    public FieldType xzxz { get; set; }
    // 0x17000014
    public FieldType yyww { get; set; }
    // 0x17000015
    public FieldType yzxy { get; set; }
    // 0x17000016
    public FieldType yzxz { get; set; }
    // 0x17000017
    public ReturnType zxyy { get; set; }
    // 0x17000018
    public ReturnType zxyz { get; set; }
    // 0x17000019
    public ReturnType zwxy { get; set; }
    // 0x1700001A
    public ReturnType wzyx { get; set; }
    // 0x1700001B
    public ReturnType wwwx { get; set; }
    // 0x1700001C
    public T wwww { get; set; }
    // 0x1700001D
    public T xyz { get; set; }
    // 0x1700001E
    public FieldType yxw { get; set; }
    // 0x1700001F
    public FieldType zwx { get; set; }
    // 0x17000020
    public FieldType wzy { get; set; }
    // 0x17000021
    public T www { get; set; }
    // 0x17000022
    public U xx { get; set; }
    // 0x17000023
    public T xy { get; set; }
    // 0x17000024
    public T xz { get; set; }
    // 0x17000025
    public T yy { get; set; }
    // 0x17000026
    public T yw { get; set; }
    // 0x17000027
    public T zw { get; set; }
    // 0x17000028
    public T Item { get; set; }
  }
}

namespace Unity.Mathematics
{
  // token 0x02000017
  public sealed struct float4x4
  {
    // 0x04000035
    Unity.Mathematics.float4 c0;
    // 0x04000036
    Unity.Mathematics.float4 c1;
    // 0x04000037
    Unity.Mathematics.float4 c2;
    // 0x04000038
    Unity.Mathematics.float4 c3;
    // 0x04000039
    Unity.Mathematics.float4x4 identity;
    // 0x0400003A
    Unity.Mathematics.float4x4 zero;
    // 0x0600012D  slot 65535  RVA 0x04AF450C
    public void .ctor(Unity.Mathematics.float4 c0, Unity.Mathematics.float4 c1, Unity.Mathematics.float4 c2, Unity.Mathematics.float4 c3);
    // 0x0600012E  slot 65535  RVA 0x04AF4528
    public void .ctor(float m00, float m01, float m02, float m03, float m10, float m11, float m12, float m13, float m20, float m21, float m22, float m23, float m30, float m31, float m32, float m33);
    // 0x0600012F  slot 4  RVA 0x04AF456C
    public virtual sealed bool Equals(Unity.Mathematics.float4x4 rhs);
    // 0x06000130  slot 0  RVA 0x04AF4678
    public virtual bool Equals(object o);
    // 0x06000131  slot 2  RVA 0x04AF47EC
    public virtual int GetHashCode();
    // 0x06000132  slot 3  RVA 0x04AF4958
    public virtual string ToString();
    // 0x06000133  slot 5  RVA 0x04AF4E10
    public virtual sealed string ToString(string format, System.IFormatProvider formatProvider);
    // 0x06000134  slot 65535  RVA 0x04AF52B8
    public static Unity.Mathematics.float4x4 op_Implicit(UnityEngine.Matrix4x4 m);
    // 0x06000135  slot 65535  RVA 0x04AF539C
    public static UnityEngine.Matrix4x4 op_Implicit(Unity.Mathematics.float4x4 m);
    // 0x06000136  slot 65535  RVA 0x04AF548C
    public void .ctor(Unity.Mathematics.quaternion rotation, Unity.Mathematics.float3 translation);
    // 0x06000137  slot 65535  RVA 0x04AF5524
    public static Unity.Mathematics.float4x4 Ortho(float width, float height, float near, float far);
    // 0x06000138  slot 65535  RVA 0x04AF5580
    public static Unity.Mathematics.float4x4 TRS(Unity.Mathematics.float3 translation, Unity.Mathematics.quaternion rotation, Unity.Mathematics.float3 scale);
    // 0x06000139  slot 65535  RVA 0x04AF5670
    private static void .cctor();
  }
}

namespace Unity.Mathematics
{
  // token 0x02000018
  public sealed struct half
  {
    // 0x0400003B
    ushort value;
    // 0x0600013A  slot 65535  RVA 0x04AF56E0
    public void .ctor(float v);
    // 0x0600013B  slot 65535  RVA 0x04AF578C
    public static Unity.Mathematics.half op_Explicit(float v);
    // 0x0600013C  slot 65535  RVA 0x04AF582C
    public static float op_Implicit(Unity.Mathematics.half d);
    // 0x0600013D  slot 65535  RVA 0x04AF5888
    public static bool op_Equality(Unity.Mathematics.half lhs, Unity.Mathematics.half rhs);
    // 0x0600013E  slot 4  RVA 0x04AF5898
    public virtual sealed bool Equals(Unity.Mathematics.half rhs);
    // 0x0600013F  slot 0  RVA 0x04AF58A8
    public virtual bool Equals(object o);
    // 0x06000140  slot 2  RVA 0x04AF592C
    public virtual int GetHashCode();
    // 0x06000141  slot 3  RVA 0x04AF5934
    public virtual string ToString();
    // 0x06000142  slot 5  RVA 0x04AF59B4
    public virtual sealed string ToString(string format, System.IFormatProvider formatProvider);
  }
}

  // token 0x0200001A
  internal sealed class DebuggerProxy
  {
  }

namespace Unity.Mathematics
{
  // token 0x02000019
  public sealed struct half4
  {
    // 0x0400003C
    Unity.Mathematics.half x;
    // 0x0400003D
    Unity.Mathematics.half y;
    // 0x0400003E
    Unity.Mathematics.half z;
    // 0x0400003F
    Unity.Mathematics.half w;
    // 0x06000143  slot 4  RVA 0x04AF5A34
    public virtual sealed bool Equals(Unity.Mathematics.half4 rhs);
    // 0x06000144  slot 0  RVA 0x04AF5A78
    public virtual bool Equals(object o);
    // 0x06000145  slot 2  RVA 0x04AF5B28
    public virtual int GetHashCode();
    // 0x06000146  slot 3  RVA 0x04AF5B90
    public virtual string ToString();
    // 0x06000147  slot 5  RVA 0x04AF5D48
    public virtual sealed string ToString(string format, System.IFormatProvider formatProvider);
  }
}

  // token 0x0200001C
  internal sealed class DebuggerProxy
  {
  }

namespace Unity.Mathematics
{
  // token 0x0200001B
  public sealed struct int2
  {
    // 0x04000040
    int x;
    // 0x04000041
    int y;
    // 0x04000042
    Unity.Mathematics.int2 zero;
    // 0x06000148  slot 65535  RVA 0x04AF605C
    public void .ctor(int x, int y);
    // 0x06000149  slot 4  RVA 0x04AF6064
    public virtual sealed bool Equals(Unity.Mathematics.int2 rhs);
    // 0x0600014A  slot 0  RVA 0x04AF608C
    public virtual bool Equals(object o);
    // 0x0600014B  slot 2  RVA 0x04AF6120
    public virtual int GetHashCode();
    // 0x0600014C  slot 3  RVA 0x04AF6154
    public virtual string ToString();
    // 0x0600014D  slot 5  RVA 0x04AF61F8
    public virtual sealed string ToString(string format, System.IFormatProvider formatProvider);
  }
}

  // token 0x0200001E
  internal sealed class DebuggerProxy
  {
  }

namespace Unity.Mathematics
{
  // token 0x0200001D
  public sealed struct int3
  {
    // 0x04000043
    int x;
    // 0x04000044
    int y;
    // 0x04000045
    int z;
    // 0x04000046
    Unity.Mathematics.int3 zero;
    // 0x0600014E  slot 65535  RVA 0x04AF628C
    public void .ctor(int x, int y, int z);
    // 0x0600014F  slot 65535  RVA 0x04AF6298
    public void .ctor(Unity.Mathematics.float3 v);
    // 0x06000150  slot 4  RVA 0x04AF62E8
    public virtual sealed bool Equals(Unity.Mathematics.int3 rhs);
    // 0x06000151  slot 0  RVA 0x04AF631C
    public virtual bool Equals(object o);
    // 0x06000152  slot 2  RVA 0x04AF63C0
    public virtual int GetHashCode();
    // 0x06000153  slot 3  RVA 0x04AF6408
    public virtual string ToString();
    // 0x06000154  slot 5  RVA 0x04AF64D0
    public virtual sealed string ToString(string format, System.IFormatProvider formatProvider);
  }
}

  // token 0x02000020
  internal sealed class DebuggerProxy
  {
  }

namespace Unity.Mathematics
{
  // token 0x0200001F
  public sealed struct int4
  {
    // 0x04000047
    int x;
    // 0x04000048
    int y;
    // 0x04000049
    int z;
    // 0x0400004A
    int w;
    // 0x0400004B
    Unity.Mathematics.int4 zero;
    // 0x06000155  slot 65535  RVA 0x04AF6588
    public void .ctor(int x, int y, int z, int w);
    // 0x06000156  slot 65535  RVA 0x04AF6594
    public void .ctor(int v);
    // 0x06000157  slot 65535  RVA 0x04AF65A0
    public static Unity.Mathematics.int4 op_Implicit(int v);
    // 0x06000158  slot 65535  RVA 0x04AF65B0
    public int get_Item(int index);
    // 0x06000159  slot 65535  RVA 0x04AF65B8
    public void set_Item(int index, int value);
    // 0x0600015A  slot 4  RVA 0x04AF65C0
    public virtual sealed bool Equals(Unity.Mathematics.int4 rhs);
    // 0x0600015B  slot 0  RVA 0x04AF6604
    public virtual bool Equals(object o);
    // 0x0600015C  slot 2  RVA 0x04AF66B8
    public virtual int GetHashCode();
    // 0x0600015D  slot 3  RVA 0x04AF6714
    public virtual string ToString();
    // 0x0600015E  slot 5  RVA 0x04AF68CC
    public virtual sealed string ToString(string format, System.IFormatProvider formatProvider);
    // 0x17000029
    public T Item { get; set; }
  }
}

namespace Unity.Mathematics
{
  // token 0x02000021
  public sealed struct quaternion
  {
    // 0x0400004C
    Unity.Mathematics.float4 value;
    // 0x0400004D
    Unity.Mathematics.quaternion identity;
    // 0x0600015F  slot 65535  RVA 0x04AFB620
    public static UnityEngine.Quaternion op_Implicit(Unity.Mathematics.quaternion q);
    // 0x06000160  slot 65535  RVA 0x04AFB650
    public static Unity.Mathematics.quaternion op_Implicit(UnityEngine.Quaternion q);
    // 0x06000161  slot 65535  RVA 0x04AFB654
    public void .ctor(float x, float y, float z, float w);
    // 0x06000162  slot 65535  RVA 0x04AFB660
    public void .ctor(Unity.Mathematics.float4 value);
    // 0x06000163  slot 65535  RVA 0x04AFB66C
    public static Unity.Mathematics.quaternion op_Implicit(Unity.Mathematics.float4 v);
    // 0x06000164  slot 65535  RVA 0x04AF9AC4
    public void .ctor(Unity.Mathematics.float3x3 m);
    // 0x06000165  slot 65535  RVA 0x04AFB670
    public static Unity.Mathematics.quaternion AxisAngle(Unity.Mathematics.float3 axis, float angle);
    // 0x06000166  slot 65535  RVA 0x04AFB75C
    public static Unity.Mathematics.quaternion EulerXYZ(Unity.Mathematics.float3 xyz);
    // 0x06000167  slot 65535  RVA 0x04AFB9AC
    public static Unity.Mathematics.quaternion EulerXZY(Unity.Mathematics.float3 xyz);
    // 0x06000168  slot 65535  RVA 0x04AFBBFC
    public static Unity.Mathematics.quaternion EulerYXZ(Unity.Mathematics.float3 xyz);
    // 0x06000169  slot 65535  RVA 0x04AFBE4C
    public static Unity.Mathematics.quaternion EulerYZX(Unity.Mathematics.float3 xyz);
    // 0x0600016A  slot 65535  RVA 0x04AFC09C
    public static Unity.Mathematics.quaternion EulerZXY(Unity.Mathematics.float3 xyz);
    // 0x0600016B  slot 65535  RVA 0x04AFC2EC
    public static Unity.Mathematics.quaternion EulerZYX(Unity.Mathematics.float3 xyz);
    // 0x0600016C  slot 65535  RVA 0x04AFC53C
    public static Unity.Mathematics.quaternion EulerZXY(float x, float y, float z);
    // 0x0600016D  slot 65535  RVA 0x04AFC78C
    public static Unity.Mathematics.quaternion Euler(Unity.Mathematics.float3 xyz, RotationOrder order);
    // 0x0600016E  slot 65535  RVA 0x04AFD478
    public static Unity.Mathematics.quaternion Euler(float x, float y, float z, RotationOrder order);
    // 0x0600016F  slot 65535  RVA 0x04AFE164
    public static Unity.Mathematics.quaternion LookRotation(Unity.Mathematics.float3 forward, Unity.Mathematics.float3 up);
    // 0x06000170  slot 4  RVA 0x04AFE2A4
    public virtual sealed bool Equals(Unity.Mathematics.quaternion x);
    // 0x06000171  slot 0  RVA 0x04AFE2E0
    public virtual bool Equals(object x);
    // 0x06000172  slot 2  RVA 0x04AFE394
    public virtual int GetHashCode();
    // 0x06000173  slot 3  RVA 0x04AFE3EC
    public virtual string ToString();
    // 0x06000174  slot 5  RVA 0x04AFE5A4
    public virtual sealed string ToString(string format, System.IFormatProvider formatProvider);
    // 0x06000175  slot 65535  RVA 0x04AFE74C
    private static void .cctor();
  }
}

namespace Unity.Mathematics
{
  // token 0x02000022
  public sealed struct Random
  {
    // 0x0400004E
    uint state;
    // 0x06000176  slot 65535  RVA 0x04AF180C
    public void InitState(uint seed);
    // 0x06000177  slot 65535  RVA 0x04AF1820
    public int NextInt(int min, int max);
    // 0x06000178  slot 65535  RVA 0x04AF184C
    private uint NextState();
  }
}

  // token 0x02000024
  internal sealed class DebuggerProxy
  {
  }

namespace Unity.Mathematics
{
  // token 0x02000023
  public sealed struct uint2
  {
    // 0x0400004F
    uint x;
    // 0x04000050
    uint y;
    // 0x06000179  slot 65535  RVA 0x04AFE7A0
    public void .ctor(uint x, uint y);
    // 0x0600017A  slot 65535  RVA 0x04AFE7A8
    public static Unity.Mathematics.uint2 op_Multiply(Unity.Mathematics.uint2 lhs, Unity.Mathematics.uint2 rhs);
    // 0x0600017B  slot 4  RVA 0x04AFE7C0
    public virtual sealed bool Equals(Unity.Mathematics.uint2 rhs);
    // 0x0600017C  slot 0  RVA 0x04AFE7E8
    public virtual bool Equals(object o);
    // 0x0600017D  slot 2  RVA 0x04AFE87C
    public virtual int GetHashCode();
    // 0x0600017E  slot 3  RVA 0x04AFE8B0
    public virtual string ToString();
    // 0x0600017F  slot 5  RVA 0x04AFE954
    public virtual sealed string ToString(string format, System.IFormatProvider formatProvider);
  }
}

  // token 0x02000026
  internal sealed class DebuggerProxy
  {
  }

namespace Unity.Mathematics
{
  // token 0x02000025
  public sealed struct uint3
  {
    // 0x04000051
    uint x;
    // 0x04000052
    uint y;
    // 0x04000053
    uint z;
    // 0x06000180  slot 65535  RVA 0x04AFE9E8
    public void .ctor(uint x, uint y, uint z);
    // 0x06000181  slot 65535  RVA 0x04AFE9F4
    public static Unity.Mathematics.uint3 op_Multiply(Unity.Mathematics.uint3 lhs, Unity.Mathematics.uint3 rhs);
    // 0x06000182  slot 65535  RVA 0x04AFEA10
    public static Unity.Mathematics.uint3 op_Addition(Unity.Mathematics.uint3 lhs, Unity.Mathematics.uint3 rhs);
    // 0x06000183  slot 65535  RVA 0x04AFEA2C
    public static Unity.Mathematics.uint3 op_BitwiseAnd(Unity.Mathematics.uint3 lhs, uint rhs);
    // 0x06000184  slot 65535  RVA 0x04AFEA44
    public static Unity.Mathematics.uint3 op_ExclusiveOr(Unity.Mathematics.uint3 lhs, Unity.Mathematics.uint3 rhs);
    // 0x06000185  slot 4  RVA 0x04AFEA50
    public virtual sealed bool Equals(Unity.Mathematics.uint3 rhs);
    // 0x06000186  slot 0  RVA 0x04AFEA84
    public virtual bool Equals(object o);
    // 0x06000187  slot 2  RVA 0x04AFEB28
    public virtual int GetHashCode();
    // 0x06000188  slot 3  RVA 0x04AFEB70
    public virtual string ToString();
    // 0x06000189  slot 5  RVA 0x04AFEC38
    public virtual sealed string ToString(string format, System.IFormatProvider formatProvider);
  }
}

  // token 0x02000028
  internal sealed class DebuggerProxy
  {
  }

namespace Unity.Mathematics
{
  // token 0x02000027
  public sealed struct uint4
  {
    // 0x04000054
    uint x;
    // 0x04000055
    uint y;
    // 0x04000056
    uint z;
    // 0x04000057
    uint w;
    // 0x0600018A  slot 65535  RVA 0x04AFECF0
    public void .ctor(uint x, uint y, uint z, uint w);
    // 0x0600018B  slot 65535  RVA 0x04AFECFC
    public void .ctor(int v);
    // 0x0600018C  slot 65535  RVA 0x04AFED08
    public static Unity.Mathematics.uint4 op_Multiply(Unity.Mathematics.uint4 lhs, Unity.Mathematics.uint4 rhs);
    // 0x0600018D  slot 65535  RVA 0x04AFED34
    public static Unity.Mathematics.uint4 op_Addition(Unity.Mathematics.uint4 lhs, Unity.Mathematics.uint4 rhs);
    // 0x0600018E  slot 65535  RVA 0x04AFED60
    public static Unity.Mathematics.uint4 op_OnesComplement(Unity.Mathematics.uint4 val);
    // 0x0600018F  slot 65535  RVA 0x04AFED6C
    public static Unity.Mathematics.uint4 op_BitwiseAnd(Unity.Mathematics.uint4 lhs, Unity.Mathematics.uint4 rhs);
    // 0x06000190  slot 65535  RVA 0x04AFED78
    public static Unity.Mathematics.uint4 op_BitwiseAnd(Unity.Mathematics.uint4 lhs, uint rhs);
    // 0x06000191  slot 65535  RVA 0x04AFED9C
    public static Unity.Mathematics.uint4 op_BitwiseOr(Unity.Mathematics.uint4 lhs, Unity.Mathematics.uint4 rhs);
    // 0x06000192  slot 65535  RVA 0x04AFEDA8
    public static Unity.Mathematics.uint4 op_ExclusiveOr(Unity.Mathematics.uint4 lhs, Unity.Mathematics.uint4 rhs);
    // 0x06000193  slot 4  RVA 0x04AFEDB4
    public virtual sealed bool Equals(Unity.Mathematics.uint4 rhs);
    // 0x06000194  slot 0  RVA 0x04AFEDF8
    public virtual bool Equals(object o);
    // 0x06000195  slot 2  RVA 0x04AFEEAC
    public virtual int GetHashCode();
    // 0x06000196  slot 3  RVA 0x04AFEF08
    public virtual string ToString();
    // 0x06000197  slot 5  RVA 0x04AFF0C0
    public virtual sealed string ToString(string format, System.IFormatProvider formatProvider);
  }
}