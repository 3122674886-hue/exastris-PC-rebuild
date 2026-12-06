// IFix.Core.dll (36 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace IFix.Core
{
  // token 0x02000002
  public class IDTagAttribute : System.Attribute
  {
    // 0x04000001
    int ID;
    // 0x06000001  slot 65535  RVA 0x046AB5D0
    public void .ctor(int id);
  }
}

  // token 0x02000004
  private sealed class <readMethod>c__AnonStorey0
  {
    // 0x04000004
    System.Type[] genericArgInfos;
    // 0x06000008  slot 65535  RVA 0x04F4A374
    public void .ctor();
    // 0x06000009  slot 65535  RVA 0x04F4A37C
    internal string <>m__0(System.Text.RegularExpressions.Match m);
  }

  // token 0x02000005
  private sealed class <Load>c__AnonStorey1
  {
    // 0x04000005
    System.Collections.Generic.List<System.IntPtr> nativePointers;
    // 0x0600000A  slot 65535  RVA 0x04F4A1D8
    public void .ctor();
  }

  // token 0x02000006
  private sealed class <Load>c__AnonStorey2
  {
    // 0x04000006
    IFix.Core.WrappersManager wrapperManager;
    // 0x04000007
    <Load>c__AnonStorey1 <>f__ref$1;
    // 0x0600000B  slot 65535  RVA 0x04F4A1E0
    public void .ctor();
    // 0x0600000C  slot 65535  RVA 0x04F4A1E8
    internal void <>m__0();
    // 0x0600000D  slot 65535  RVA 0x04F4A2C0
    internal void <>m__1();
  }

namespace IFix.Core
{
  // token 0x02000003
  public sealed interface PatchManager
  {
    // 0x04000002
    System.Collections.Generic.Dictionary<System.Reflection.Assembly, System.Action> removers;
    // 0x04000003
    System.Func<System.Reflection.ParameterInfo, System.Type> <>f__am$cache0;
    // 0x06000002  slot 65535  RVA 0x046ABB10
    private static System.Reflection.MethodBase readMethod(System.IO.BinaryReader reader, System.Type[] externTypes);
    // 0x06000003  slot 65535  RVA 0x046AC684
    private static int getMapId(System.Collections.Generic.List<System.Type> idMapArray, System.Reflection.MethodBase method);
    // 0x06000004  slot 65535  RVA 0x046AC97C
    private static int[] readSlotInfo(System.IO.BinaryReader reader, System.Collections.Generic.Dictionary<System.Reflection.MethodInfo, int> itfMethodToId, System.Type[] externTypes, int maxId);
    // 0x06000005  slot 65535  RVA 0x046ACCC8
    public static IFix.Core.VirtualMachine Load(System.IO.Stream stream, bool checkNew);
    // 0x06000006  slot 65535  RVA 0x046AF778
    private static void .cctor();
    // 0x06000007  slot 65535  RVA 0x046AF800
    private static System.Type <readMethod>m__0(System.Reflection.ParameterInfo p);
  }
}

namespace IFix.Core
{
  // token 0x02000007
  public sealed enum Code
  {
    // 0x04000008
    int value__;
    // 0x04000009
    IFix.Core.Code Ldind_R4;
    // 0x0400000A
    IFix.Core.Code Stind_I8;
    // 0x0400000B
    IFix.Core.Code Ldind_U2;
    // 0x0400000C
    IFix.Core.Code Refanyval;
    // 0x0400000D
    IFix.Core.Code Conv_Ovf_U1;
    // 0x0400000E
    IFix.Core.Code Unbox;
    // 0x0400000F
    IFix.Core.Code Ldlen;
    // 0x04000010
    IFix.Core.Code Ldelem_I1;
    // 0x04000011
    IFix.Core.Code Shl;
    // 0x04000012
    IFix.Core.Code Or;
    // 0x04000013
    IFix.Core.Code Ldobj;
    // 0x04000014
    IFix.Core.Code Endfilter;
    // 0x04000015
    IFix.Core.Code Ldftn;
    // 0x04000016
    IFix.Core.Code Break;
    // 0x04000017
    IFix.Core.Code Blt;
    // 0x04000018
    IFix.Core.Code Neg;
    // 0x04000019
    IFix.Core.Code Conv_Ovf_U8_Un;
    // 0x0400001A
    IFix.Core.Code Ckfinite;
    // 0x0400001B
    IFix.Core.Code Stelem_I4;
    // 0x0400001C
    IFix.Core.Code Constrained;
    // 0x0400001D
    IFix.Core.Code Ldelem_I4;
    // 0x0400001E
    IFix.Core.Code Ldsflda;
    // 0x0400001F
    IFix.Core.Code Conv_R8;
    // 0x04000020
    IFix.Core.Code Conv_Ovf_I2_Un;
    // 0x04000021
    IFix.Core.Code Cgt_Un;
    // 0x04000022
    IFix.Core.Code Ldind_R8;
    // 0x04000023
    IFix.Core.Code Bgt_Un;
    // 0x04000024
    IFix.Core.Code Conv_U;
    // 0x04000025
    IFix.Core.Code Ldc_I4;
    // 0x04000026
    IFix.Core.Code Arglist;
    // 0x04000027
    IFix.Core.Code Stind_Ref;
    // 0x04000028
    IFix.Core.Code Refanytype;
    // 0x04000029
    IFix.Core.Code Sub;
    // 0x0400002A
    IFix.Core.Code Stind_I2;
    // 0x0400002B
    IFix.Core.Code Stind_R8;
    // 0x0400002C
    IFix.Core.Code Conv_I2;
    // 0x0400002D
    IFix.Core.Code Br;
    // 0x0400002E
    IFix.Core.Code Conv_U1;
    // 0x0400002F
    IFix.Core.Code Ldsfld;
    // 0x04000030
    IFix.Core.Code Isinst;
    // 0x04000031
    IFix.Core.Code Ldc_I8;
    // 0x04000032
    IFix.Core.Code Ret;
    // 0x04000033
    IFix.Core.Code Callvirt;
    // 0x04000034
    IFix.Core.Code Conv_R_Un;
    // 0x04000035
    IFix.Core.Code Cpobj;
    // 0x04000036
    IFix.Core.Code Ldelem_Ref;
    // 0x04000037
    IFix.Core.Code Add;
    // 0x04000038
    IFix.Core.Code Throw;
    // 0x04000039
    IFix.Core.Code Xor;
    // 0x0400003A
    IFix.Core.Code Ldind_I;
    // 0x0400003B
    IFix.Core.Code Stind_I;
    // 0x0400003C
    IFix.Core.Code Stelem_Any;
    // 0x0400003D
    IFix.Core.Code Newanon;
    // 0x0400003E
    IFix.Core.Code Ldflda;
    // 0x0400003F
    IFix.Core.Code Conv_Ovf_U;
    // 0x04000040
    IFix.Core.Code Ldelem_R8;
    // 0x04000041
    IFix.Core.Code Rem_Un;
    // 0x04000042
    IFix.Core.Code Ble_Un;
    // 0x04000043
    IFix.Core.Code Cpblk;
    // 0x04000044
    IFix.Core.Code Nop;
    // 0x04000045
    IFix.Core.Code Volatile;
    // 0x04000046
    IFix.Core.Code Ceq;
    // 0x04000047
    IFix.Core.Code And;
    // 0x04000048
    IFix.Core.Code Conv_Ovf_I;
    // 0x04000049
    IFix.Core.Code Conv_U8;
    // 0x0400004A
    IFix.Core.Code Conv_Ovf_I1;
    // 0x0400004B
    IFix.Core.Code Conv_Ovf_U_Un;
    // 0x0400004C
    IFix.Core.Code Stloc;
    // 0x0400004D
    IFix.Core.Code Conv_Ovf_I4;
    // 0x0400004E
    IFix.Core.Code Unbox_Any;
    // 0x0400004F
    IFix.Core.Code Conv_I;
    // 0x04000050
    IFix.Core.Code Ldtype;
    // 0x04000051
    IFix.Core.Code Ldvirtftn2;
    // 0x04000052
    IFix.Core.Code Ldloca;
    // 0x04000053
    IFix.Core.Code Ldnull;
    // 0x04000054
    IFix.Core.Code Bne_Un;
    // 0x04000055
    IFix.Core.Code Clt_Un;
    // 0x04000056
    IFix.Core.Code Ble;
    // 0x04000057
    IFix.Core.Code Ldelem_U1;
    // 0x04000058
    IFix.Core.Code Ldind_U4;
    // 0x04000059
    IFix.Core.Code Conv_I1;
    // 0x0400005A
    IFix.Core.Code Newarr;
    // 0x0400005B
    IFix.Core.Code Jmp;
    // 0x0400005C
    IFix.Core.Code Rethrow;
    // 0x0400005D
    IFix.Core.Code Conv_Ovf_U8;
    // 0x0400005E
    IFix.Core.Code Ldvirtftn;
    // 0x0400005F
    IFix.Core.Code Ldelem_U4;
    // 0x04000060
    IFix.Core.Code Bgt;
    // 0x04000061
    IFix.Core.Code Readonly;
    // 0x04000062
    IFix.Core.Code Add_Ovf_Un;
    // 0x04000063
    IFix.Core.Code Sizeof;
    // 0x04000064
    IFix.Core.Code Ldelem_I2;
    // 0x04000065
    IFix.Core.Code Ldarga;
    // 0x04000066
    IFix.Core.Code Conv_Ovf_I8_Un;
    // 0x04000067
    IFix.Core.Code Conv_I4;
    // 0x04000068
    IFix.Core.Code Ldind_I2;
    // 0x04000069
    IFix.Core.Code Conv_Ovf_U1_Un;
    // 0x0400006A
    IFix.Core.Code Ldind_I8;
    // 0x0400006B
    IFix.Core.Code Newobj;
    // 0x0400006C
    IFix.Core.Code Stelem_R8;
    // 0x0400006D
    IFix.Core.Code Ldarg;
    // 0x0400006E
    IFix.Core.Code CallExtern;
    // 0x0400006F
    IFix.Core.Code Div;
    // 0x04000070
    IFix.Core.Code Conv_Ovf_I4_Un;
    // 0x04000071
    IFix.Core.Code Dup;
    // 0x04000072
    IFix.Core.Code Conv_Ovf_U2;
    // 0x04000073
    IFix.Core.Code Box;
    // 0x04000074
    IFix.Core.Code Ldelem_I;
    // 0x04000075
    IFix.Core.Code Stind_I1;
    // 0x04000076
    IFix.Core.Code Ldind_I1;
    // 0x04000077
    IFix.Core.Code Div_Un;
    // 0x04000078
    IFix.Core.Code Stind_I4;
    // 0x04000079
    IFix.Core.Code Initblk;
    // 0x0400007A
    IFix.Core.Code Stelem_I;
    // 0x0400007B
    IFix.Core.Code Stind_R4;
    // 0x0400007C
    IFix.Core.Code Conv_Ovf_I1_Un;
    // 0x0400007D
    IFix.Core.Code Conv_Ovf_I8;
    // 0x0400007E
    IFix.Core.Code Sub_Ovf_Un;
    // 0x0400007F
    IFix.Core.Code Beq;
    // 0x04000080
    IFix.Core.Code Ldelem_I8;
    // 0x04000081
    IFix.Core.Code Switch;
    // 0x04000082
    IFix.Core.Code Conv_U2;
    // 0x04000083
    IFix.Core.Code Bge_Un;
    // 0x04000084
    IFix.Core.Code Bge;
    // 0x04000085
    IFix.Core.Code Stelem_I8;
    // 0x04000086
    IFix.Core.Code Brtrue;
    // 0x04000087
    IFix.Core.Code Not;
    // 0x04000088
    IFix.Core.Code Ldind_Ref;
    // 0x04000089
    IFix.Core.Code Stelem_Ref;
    // 0x0400008A
    IFix.Core.Code Conv_I8;
    // 0x0400008B
    IFix.Core.Code Stfld;
    // 0x0400008C
    IFix.Core.Code Blt_Un;
    // 0x0400008D
    IFix.Core.Code Sub_Ovf;
    // 0x0400008E
    IFix.Core.Code Leave;
    // 0x0400008F
    IFix.Core.Code Tail;
    // 0x04000090
    IFix.Core.Code Unaligned;
    // 0x04000091
    IFix.Core.Code Ldelem_U2;
    // 0x04000092
    IFix.Core.Code Brfalse;
    // 0x04000093
    IFix.Core.Code No;
    // 0x04000094
    IFix.Core.Code Shr;
    // 0x04000095
    IFix.Core.Code Clt;
    // 0x04000096
    IFix.Core.Code Stelem_I2;
    // 0x04000097
    IFix.Core.Code Mul;
    // 0x04000098
    IFix.Core.Code Ldc_R4;
    // 0x04000099
    IFix.Core.Code Ldtoken;
    // 0x0400009A
    IFix.Core.Code Ldloc;
    // 0x0400009B
    IFix.Core.Code Add_Ovf;
    // 0x0400009C
    IFix.Core.Code Ldfld;
    // 0x0400009D
    IFix.Core.Code Ldelem_R4;
    // 0x0400009E
    IFix.Core.Code Ldelema;
    // 0x0400009F
    IFix.Core.Code Mkrefany;
    // 0x040000A0
    IFix.Core.Code Ldstr;
    // 0x040000A1
    IFix.Core.Code Conv_Ovf_I_Un;
    // 0x040000A2
    IFix.Core.Code Stobj;
    // 0x040000A3
    IFix.Core.Code Ldelem_Any;
    // 0x040000A4
    IFix.Core.Code Mul_Ovf_Un;
    // 0x040000A5
    IFix.Core.Code Conv_R4;
    // 0x040000A6
    IFix.Core.Code Initobj;
    // 0x040000A7
    IFix.Core.Code Pop;
    // 0x040000A8
    IFix.Core.Code Localloc;
    // 0x040000A9
    IFix.Core.Code Ldind_U1;
    // 0x040000AA
    IFix.Core.Code StackSpace;
    // 0x040000AB
    IFix.Core.Code Stelem_I1;
    // 0x040000AC
    IFix.Core.Code Conv_Ovf_I2;
    // 0x040000AD
    IFix.Core.Code Shr_Un;
    // 0x040000AE
    IFix.Core.Code Castclass;
    // 0x040000AF
    IFix.Core.Code Callvirtvirt;
    // 0x040000B0
    IFix.Core.Code Cgt;
    // 0x040000B1
    IFix.Core.Code Starg;
    // 0x040000B2
    IFix.Core.Code Ldind_I4;
    // 0x040000B3
    IFix.Core.Code Stsfld;
    // 0x040000B4
    IFix.Core.Code Endfinally;
    // 0x040000B5
    IFix.Core.Code Rem;
    // 0x040000B6
    IFix.Core.Code Mul_Ovf;
    // 0x040000B7
    IFix.Core.Code Conv_Ovf_U2_Un;
    // 0x040000B8
    IFix.Core.Code Ldc_R8;
    // 0x040000B9
    IFix.Core.Code Stelem_R4;
    // 0x040000BA
    IFix.Core.Code Conv_Ovf_U4_Un;
    // 0x040000BB
    IFix.Core.Code Call;
    // 0x040000BC
    IFix.Core.Code Conv_U4;
    // 0x040000BD
    IFix.Core.Code Conv_Ovf_U4;
  }
}

namespace IFix.Core
{
  // token 0x02000008
  public sealed struct Instruction
  {
    // 0x040000BE
    IFix.Core.Code Code;
    // 0x040000BF
    int Operand;
  }
}

namespace IFix.Core
{
  // token 0x02000009
  public sealed enum ExceptionHandlerType
  {
    // 0x040000C0
    int value__;
    // 0x040000C1
    IFix.Core.ExceptionHandlerType Catch;
    // 0x040000C2
    IFix.Core.ExceptionHandlerType Filter;
    // 0x040000C3
    IFix.Core.ExceptionHandlerType Finally;
    // 0x040000C4
    IFix.Core.ExceptionHandlerType Fault;
  }
}

namespace IFix.Core
{
  // token 0x0200000A
  public sealed class ExceptionHandler
  {
    // 0x040000C5
    System.Type CatchType;
    // 0x040000C6
    int CatchTypeId;
    // 0x040000C7
    int HandlerEnd;
    // 0x040000C8
    int HandlerStart;
    // 0x040000C9
    IFix.Core.ExceptionHandlerType HandlerType;
    // 0x040000CA
    int TryEnd;
    // 0x040000CB
    int TryStart;
    // 0x0600000E  slot 65535  RVA 0x046A9F24
    public void .ctor();
  }
}

namespace IFix.Core
{
  // token 0x0200000B
  public class AnonymousStorey
  {
    // 0x040000CC
    IFix.Core.Value[] unmanagedFields;
    // 0x040000CD
    object[] managedFields;
    // 0x040000CE
    int typeId;
    // 0x040000CF
    IFix.Core.VirtualMachine virtualMachine;
    // 0x040000D0
    int equalMethodId;
    // 0x040000D1
    int finalizeMethodId;
    // 0x040000D2
    int getHashCodeMethodId;
    // 0x040000D3
    int toStringMethodId;
    // 0x0600000F  slot 65535  RVA 0x046A6768
    public void .ctor(int fieldNum, int[] fieldTypes, int typeID, int[] vTable, IFix.Core.VirtualMachine virtualMachine);
    // 0x06000010  slot 65535  RVA 0x046A69E0
    internal void Ldfld(int fieldIndex, IFix.Core.Value* evaluationStackBase, IFix.Core.Value* evaluationStackPointer, object[] managedStack);
    // 0x06000011  slot 65535  RVA 0x046A6AE8
    internal void Stfld(int fieldIndex, IFix.Core.Value* evaluationStackBase, IFix.Core.Value* evaluationStackPointer, object[] managedStack);
    // 0x06000012  slot 65535  RVA 0x046A6BEC
    internal object Get(int fieldIndex, System.Type type, IFix.Core.VirtualMachine virtualMachine, bool valueTypeClone);
    // 0x06000013  slot 65535  RVA 0x046A78E4
    internal void Set(int fieldIndex, object obj, System.Type type, IFix.Core.VirtualMachine virtualMachine);
    // 0x06000014  slot 65535  RVA 0x046A7C48
    public bool ObjectEquals(object obj);
    // 0x06000015  slot 0  RVA 0x046A7C50
    public virtual bool Equals(object obj);
    // 0x06000016  slot 65535  RVA 0x046A7EDC
    public int ObjectGetHashCode();
    // 0x06000017  slot 2  RVA 0x046A7EE4
    public virtual int GetHashCode();
    // 0x06000018  slot 65535  RVA 0x046A7FA8
    public string ObjectToString();
    // 0x06000019  slot 3  RVA 0x046A7FB0
    public virtual string ToString();
    // 0x0600001A  slot 1  RVA 0x046A8080
    protected virtual void Finalize();
  }
}

namespace IFix.Core
{
  // token 0x0200000C
  public class AnonymousStoreyInfo
  {
    // 0x040000D4
    int FieldNum;
    // 0x040000D5
    int[] FieldTypes;
    // 0x040000D6
    int CtorId;
    // 0x040000D7
    int CtorParamNum;
    // 0x040000D8
    int[] Slots;
    // 0x040000D9
    int[] VTable;
    // 0x0600001B  slot 65535  RVA 0x046A8160
    public void .ctor();
  }
}

namespace IFix.Core
{
  // token 0x0200000D
  public sealed enum ValueType
  {
    // 0x040000DA
    int value__;
    // 0x040000DB
    IFix.Core.ValueType Integer;
    // 0x040000DC
    IFix.Core.ValueType Long;
    // 0x040000DD
    IFix.Core.ValueType Float;
    // 0x040000DE
    IFix.Core.ValueType Double;
    // 0x040000DF
    IFix.Core.ValueType StackReference;
    // 0x040000E0
    IFix.Core.ValueType StaticFieldReference;
    // 0x040000E1
    IFix.Core.ValueType FieldReference;
    // 0x040000E2
    IFix.Core.ValueType ChainFieldReference;
    // 0x040000E3
    IFix.Core.ValueType Object;
    // 0x040000E4
    IFix.Core.ValueType ValueType;
    // 0x040000E5
    IFix.Core.ValueType ArrayReference;
  }
}

namespace IFix.Core
{
  // token 0x0200000E
  public sealed struct Value
  {
    // 0x040000E6
    IFix.Core.ValueType Type;
    // 0x040000E7
    int Value1;
    // 0x040000E8
    int Value2;
  }
}

  // token 0x02000010
  private sealed class <Create>c__AnonStorey0
  {
    // 0x040000F3
    System.Type delegateType;
    // 0x06000026  slot 65535  RVA 0x04F4A170
    public void .ctor();
  }

  // token 0x02000011
  private sealed class <Create>c__AnonStorey1
  {
    // 0x040000F4
    System.Reflection.MethodInfo methodInfo;
    // 0x040000F5
    <Create>c__AnonStorey0 <>f__ref$0;
    // 0x06000027  slot 65535  RVA 0x04F4A178
    public void .ctor();
    // 0x06000028  slot 65535  RVA 0x04F4A180
    internal System.Delegate <>m__0(IFix.Core.GenericDelegate o);
  }

  // token 0x02000012
  private sealed class <Create>c__AnonStorey2
  {
    // 0x040000F6
    System.Reflection.MethodInfo methodInfo;
    // 0x040000F7
    <Create>c__AnonStorey0 <>f__ref$0;
    // 0x06000029  slot 65535  RVA 0x04F4A1A8
    public void .ctor();
    // 0x0600002A  slot 65535  RVA 0x04F4A1B0
    internal System.Delegate <>m__0(IFix.Core.GenericDelegate o);
  }

namespace IFix.Core
{
  // token 0x0200000F
  internal class GenericDelegateFactory
  {
    // 0x040000E9
    System.Reflection.MethodInfo[] genericAction;
    // 0x040000EA
    System.Reflection.MethodInfo[] genericFunc;
    // 0x040000EB
    System.Collections.Generic.Dictionary<System.Type, System.Func<IFix.Core.GenericDelegate, System.Delegate>> genericDelegateCreatorCache;
    // 0x040000EC
    System.Func<System.Reflection.MethodInfo, bool> <>f__am$cache0;
    // 0x040000ED
    System.Func<System.Reflection.MethodInfo, int> <>f__am$cache1;
    // 0x040000EE
    System.Func<System.Reflection.MethodInfo, bool> <>f__am$cache2;
    // 0x040000EF
    System.Func<System.Reflection.MethodInfo, int> <>f__am$cache3;
    // 0x040000F0
    System.Func<System.Reflection.ParameterInfo, bool> <>f__am$cache4;
    // 0x040000F1
    System.Func<IFix.Core.GenericDelegate, System.Delegate> <>f__am$cache5;
    // 0x040000F2
    System.Func<System.Reflection.ParameterInfo, System.Type> <>f__am$cache6;
    // 0x0600001C  slot 65535  RVA 0x046AA518
    private static void PreventStripping(object obj);
    // 0x0600001D  slot 65535  RVA 0x046AA704
    internal static System.Delegate Create(System.Type delegateType, IFix.Core.VirtualMachine virtualMachine, int methodId, object anonObj);
    // 0x0600001E  slot 65535  RVA 0x046AB37C
    private static void .cctor();
    // 0x0600001F  slot 65535  RVA 0x046AB41C
    private static bool <Create>m__0(System.Reflection.MethodInfo m);
    // 0x06000020  slot 65535  RVA 0x046AB480
    private static int <Create>m__1(System.Reflection.MethodInfo m);
    // 0x06000021  slot 65535  RVA 0x046AB4B0
    private static bool <Create>m__2(System.Reflection.MethodInfo m);
    // 0x06000022  slot 65535  RVA 0x046AB514
    private static int <Create>m__3(System.Reflection.MethodInfo m);
    // 0x06000023  slot 65535  RVA 0x046AB544
    private static bool <Create>m__4(System.Reflection.ParameterInfo p);
    // 0x06000024  slot 65535  RVA 0x046AB5AC
    private static System.Delegate <Create>m__5(IFix.Core.GenericDelegate x);
    // 0x06000025  slot 65535  RVA 0x046AB5B4
    private static System.Type <Create>m__6(System.Reflection.ParameterInfo pinfo);
  }
}

namespace IFix.Core
{
  // token 0x02000013
  internal class GenericDelegate
  {
    // 0x040000F8
    IFix.Core.VirtualMachine virtualMachine;
    // 0x040000F9
    int methodId;
    // 0x040000FA
    object anonObj;
    // 0x040000FB
    bool pushSelf;
    // 0x040000FC
    int extraArgNum;
    // 0x0600002B  slot 65535  RVA 0x046AA43C
    internal void .ctor(IFix.Core.VirtualMachine virtualMachine, int methodId, object anonObj);
    // 0x0600002C  slot 65535  RVA 0x046AA498
    public void Action();
    // 0x0600002D  slot 65535  no body
    public void Action(T1 p1);
    // 0x0600002E  slot 65535  no body
    public void Action(T1 p1, T2 p2);
    // 0x0600002F  slot 65535  no body
    public void Action(T1 p1, T2 p2, T3 p3);
    // 0x06000030  slot 65535  no body
    public void Action(T1 p1, T2 p2, T3 p3, T4 p4);
    // 0x06000031  slot 65535  no body
    public TResult Func();
    // 0x06000032  slot 65535  no body
    public TResult Func(T1 p1);
    // 0x06000033  slot 65535  no body
    public TResult Func(T1 p1, T2 p2);
    // 0x06000034  slot 65535  no body
    public TResult Func(T1 p1, T2 p2, T3 p3);
    // 0x06000035  slot 65535  no body
    public TResult Func(T1 p1, T2 p2, T3 p3, T4 p4);
  }
}

namespace Unity.IL2CPP.CompilerServices
{
  // token 0x02000014
  internal sealed enum Option
  {
    // 0x040000FD
    int value__;
    // 0x040000FE
    Unity.IL2CPP.CompilerServices.Option NullChecks;
    // 0x040000FF
    Unity.IL2CPP.CompilerServices.Option ArrayBoundsChecks;
    // 0x04000100
    Unity.IL2CPP.CompilerServices.Option DivideByZeroChecks;
  }
}

namespace Unity.IL2CPP.CompilerServices
{
  // token 0x02000015
  internal class Il2CppSetOptionAttribute : System.Attribute
  {
    // 0x04000101
    Unity.IL2CPP.CompilerServices.Option <Option>k__BackingField;
    // 0x04000102
    object <Value>k__BackingField;
    // 0x06000036  slot 65535  RVA 0x046AB5FC
    internal void .ctor(Unity.IL2CPP.CompilerServices.Option option, object value);
    // 0x06000037  slot 65535  RVA 0x046AB638
    private void set_Option(Unity.IL2CPP.CompilerServices.Option value);
    // 0x06000038  slot 65535  RVA 0x046AB640
    private void set_Value(object value);
    // 0x17000001
    public void Option { get; set; }
    // 0x17000002
    public void Value { get; set; }
  }
}

namespace IFix.Core
{
  // token 0x02000016
  public class ObjectClone
  {
    // 0x04000103
    System.Reflection.MethodInfo memberwiseClone;
    // 0x06000039  slot 65535  RVA 0x046ABA54
    public void .ctor();
    // 0x0600003A  slot 65535  RVA 0x046A9E04
    public object Clone(object obj);
  }
}

namespace IFix.Core
{
  // token 0x02000017
  internal class ReflectionMethodInvoker
  {
    // 0x04000104
    int paramCount;
    // 0x04000105
    bool hasThis;
    // 0x04000106
    bool hasReturn;
    // 0x04000107
    bool[] refFlags;
    // 0x04000108
    bool[] outFlags;
    // 0x04000109
    System.Type[] rawTypes;
    // 0x0400010A
    System.Reflection.MethodBase method;
    // 0x0400010B
    System.Reflection.ConstructorInfo ctor;
    // 0x0400010C
    System.Type returnType;
    // 0x0400010D
    bool isNullableHasValue;
    // 0x0400010E
    bool isNullableValue;
    // 0x0600003B  slot 65535  RVA 0x046AF81C
    public void .ctor(System.Reflection.MethodBase method);
    // 0x0600003C  slot 65535  RVA 0x046AFD04
    public void Invoke(IFix.Core.VirtualMachine virtualMachine, IFix.Core.Call call, bool isInstantiate);
  }
}

namespace IFix.Core
{
  // token 0x02000018
  internal sealed struct UnmanagedStack
  {
    // 0x0400010F
    IFix.Core.Value* Base;
    // 0x04000110
    IFix.Core.Value* Top;
  }
}

namespace IFix.Core
{
  // token 0x02000019
  internal class ThreadStackInfo
  {
    // 0x04000111
    IFix.Core.UnmanagedStack* UnmanagedStack;
    // 0x04000112
    object[] ManagedStack;
    // 0x04000113
    System.IntPtr evaluationStackHandler;
    // 0x04000114
    System.IntPtr unmanagedStackHandler;
    // 0x04000115
    System.LocalDataStoreSlot localSlot;
    // 0x0600003D  slot 65535  RVA 0x046AB994
    public void .ctor();
    // 0x0600003E  slot 65535  RVA 0x046A8174
    internal static IFix.Core.ThreadStackInfo get_Stack();
    // 0x0600003F  slot 65535  RVA 0x046B0588
    private static void .cctor();
    // 0x17000003
    public T Stack { get; set; }
  }
}

namespace IFix.Core
{
  // token 0x0200001A
  internal sealed interface EvaluationStackOperation
  {
    // 0x06000040  slot 65535  RVA 0x046A90B8
    internal static void UnboxPrimitive(IFix.Core.Value* evaluationStackPointer, object obj, System.Type type);
    // 0x06000041  slot 65535  RVA 0x046A9644
    internal static object mGet(bool isArray, object root, int layer, int[] fieldIdList, System.Reflection.FieldInfo[] fieldInfos, System.Collections.Generic.Dictionary<int, IFix.Core.NewFieldInfo> newFieldInfos);
    // 0x06000042  slot 65535  RVA 0x046A9974
    internal static void mSet(bool isArray, object root, object val, int layer, int[] fieldIdList, System.Reflection.FieldInfo[] fieldInfos, System.Collections.Generic.Dictionary<int, IFix.Core.NewFieldInfo> newFieldInfos);
    // 0x06000043  slot 65535  RVA 0x046A6C40
    internal static object ToObject(IFix.Core.Value* evaluationStackBase, IFix.Core.Value* evaluationStackPointer, object[] managedStack, System.Type type, IFix.Core.VirtualMachine virtualMachine, bool valueTypeClone);
    // 0x06000044  slot 65535  RVA 0x046A792C
    public static void PushObject(IFix.Core.Value* evaluationStackBase, IFix.Core.Value* evaluationStackPointer, object[] managedStack, object obj, System.Type type);
    // 0x06000045  slot 65535  RVA 0x046A87F0
    public static void UpdateReference(IFix.Core.Value* evaluationStackBase, IFix.Core.Value* evaluationStackPointer, object[] managedStack, object obj, IFix.Core.VirtualMachine virtualMachine, System.Type type);
  }
}

namespace IFix.Core
{
  // token 0x0200001B
  public sealed struct Call
  {
    // 0x04000116
    IFix.Core.Value* argumentBase;
    // 0x04000117
    IFix.Core.Value* evaluationStackBase;
    // 0x04000118
    object[] managedStack;
    // 0x04000119
    IFix.Core.Value* currentTop;
    // 0x0400011A
    IFix.Core.Value** topWriteBack;
    // 0x06000046  slot 65535  RVA 0x046A7D14
    public static IFix.Core.Call Begin();
    // 0x06000047  slot 65535  RVA 0x046A82A0
    internal static IFix.Core.Call BeginForStack(IFix.Core.ThreadStackInfo stack);
    // 0x06000048  slot 65535  RVA 0x046A82E0
    public void PushBoolean(bool b);
    // 0x06000049  slot 65535  RVA 0x046A7EB0
    public bool GetBoolean(int offset);
    // 0x0600004A  slot 65535  RVA 0x046A831C
    public void PushByte(byte b);
    // 0x0600004B  slot 65535  RVA 0x046A835C
    public byte GetByte(int offset);
    // 0x0600004C  slot 65535  RVA 0x046A8380
    public char GetChar(int offset);
    // 0x0600004D  slot 65535  RVA 0x046A83A4
    public void PushUInt16(ushort us);
    // 0x0600004E  slot 65535  RVA 0x046A83AC
    public ushort GetUInt16(int offset);
    // 0x0600004F  slot 65535  RVA 0x046A8324
    public void PushInt32(int i);
    // 0x06000050  slot 65535  RVA 0x046A7F84
    public int GetInt32(int offset);
    // 0x06000051  slot 65535  RVA 0x046A83D0
    public void PushUInt32(uint ui);
    // 0x06000052  slot 65535  RVA 0x046A83D4
    public uint GetUInt32(int offset);
    // 0x06000053  slot 65535  RVA 0x046A83F8
    public void PushInt64(long i);
    // 0x06000054  slot 65535  RVA 0x046A8434
    public long GetInt64(int offset);
    // 0x06000055  slot 65535  RVA 0x046A8458
    public void PushUInt64(ulong i);
    // 0x06000056  slot 65535  RVA 0x046A845C
    public ulong GetUInt64(int offset);
    // 0x06000057  slot 65535  RVA 0x046A8480
    public void PushSingle(float f);
    // 0x06000058  slot 65535  RVA 0x046A84BC
    public float GetSingle(int offset);
    // 0x06000059  slot 65535  RVA 0x046A84E0
    public void PushDouble(double d);
    // 0x0600005A  slot 65535  RVA 0x046A851C
    public double GetDouble(int offset);
    // 0x0600005B  slot 65535  RVA 0x046A7DA4
    public void PushObject(object o);
    // 0x0600005C  slot 65535  RVA 0x046A8540
    public void PushValueType(object o);
    // 0x0600005D  slot 65535  RVA 0x046A8604
    public object GetObject(int offset);
    // 0x0600005E  slot 65535  no body
    public T GetAsType(int offset);
    // 0x0600005F  slot 65535  RVA 0x046A86B8
    public void PushObjectAsResult(object obj, System.Type type);
    // 0x06000060  slot 65535  RVA 0x046A86F8
    public void PushRef(int offset);
    // 0x06000061  slot 65535  RVA 0x046A8740
    public void UpdateReference(int offset, object obj, IFix.Core.VirtualMachine virtualMachine, System.Type type);
  }
}

namespace IFix
{
  // token 0x0200001C
  public class CustomBridgeAttribute : System.Attribute
  {
    // 0x06000062  slot 65535  RVA 0x046A90B0
    public void .ctor();
  }
}

namespace IFix.Core
{
  // token 0x0200001D
  public sealed interface Utils
  {
    // 0x0400011B
    System.Collections.Generic.Dictionary<System.Type, System.Reflection.MethodInfo> delegateAdptCache;
    // 0x06000063  slot 65535  RVA 0x046B05DC
    public static bool IsAssignable(System.Reflection.MethodInfo delegateMethod, System.Reflection.MethodInfo method);
    // 0x06000064  slot 65535  RVA 0x046B0814
    public static System.Delegate TryAdapterToDelegate(object obj, System.Type delegateType, string perfix);
    // 0x06000065  slot 65535  RVA 0x046B0A64
    private static void .cctor();
  }
}

namespace IFix.Core
{
  // token 0x0200001E
  internal class RuntimeException : System.Exception
  {
    // 0x0400011C
    System.Exception <Real>k__BackingField;
    // 0x06000066  slot 65535  RVA 0x046B0454
    public void .ctor();
    // 0x06000067  slot 65535  RVA 0x046B04B8
    public System.Exception get_Real();
    // 0x06000068  slot 65535  RVA 0x046B04C0
    public void set_Real(System.Exception value);
    // 0x17000004
    public T Real { get; set; }
  }
}

namespace IFix.Core
{
  // token 0x0200001F
  public sealed class ExternInvoker : System.MulticastDelegate
  {
    // 0x06000069  slot 65535  RVA 0x046A9F2C
    public void .ctor(object object, System.IntPtr method);
    // 0x0600006A  slot 13  RVA 0x046A9F8C
    public virtual void Invoke(IFix.Core.VirtualMachine vm, IFix.Core.Call call, bool isInstantiate);
    // 0x0600006B  slot 14  RVA 0x046AA344
    public virtual System.IAsyncResult BeginInvoke(IFix.Core.VirtualMachine vm, IFix.Core.Call call, bool isInstantiate, System.AsyncCallback callback, object object);
    // 0x0600006C  slot 15  RVA 0x046AA40C
    public virtual void EndInvoke(IFix.Core.Call call, System.IAsyncResult result);
  }
}

namespace IFix.Core
{
  // token 0x02000020
  internal class FieldAddr
  {
    // 0x0400011D
    object Object;
    // 0x0400011E
    int[] FieldIdList;
    // 0x0600006D  slot 65535  RVA 0x046AA434
    public void .ctor();
  }
}

namespace IFix.Core
{
  // token 0x02000021
  public class Cleanner
  {
    // 0x0400011F
    bool start;
    // 0x0600006E  slot 65535  RVA 0x046A8C20
    public void .ctor();
    // 0x0600006F  slot 65535  RVA 0x046A8C28
    public static void Start();
    // 0x06000070  slot 65535  RVA 0x046A8CCC
    public static void Stop();
    // 0x06000071  slot 1  RVA 0x046A8D30
    protected virtual void Finalize();
    // 0x06000072  slot 65535  RVA 0x046A9064
    private static void .cctor();
  }
}

namespace IFix.Core
{
  // token 0x02000022
  public class NewFieldInfo
  {
    // 0x04000120
    string Name;
    // 0x04000121
    System.Type DeclaringType;
    // 0x04000122
    System.Type FieldType;
    // 0x04000123
    int MethodId;
    // 0x04000124
    int staticObjectKey;
    // 0x04000125
    IFix.Core.ThreadStackInfo stack;
    // 0x04000126
    System.Collections.Generic.Dictionary<int, System.Collections.Generic.Dictionary<string, object>> newFieldValues;
    // 0x04000127
    System.Collections.Generic.Dictionary<int, System.WeakReference> objList;
    // 0x06000073  slot 65535  RVA 0x046AB648
    public void .ctor();
    // 0x06000074  slot 65535  RVA 0x046AB650
    private object SetDefaultValue(object obj);
    // 0x06000075  slot 65535  RVA 0x046A8E30
    public static void Sweep();
    // 0x06000076  slot 65535  RVA 0x046A9E24
    public void CheckInit(IFix.Core.VirtualMachine virtualMachine, object obj);
    // 0x06000077  slot 65535  RVA 0x046AB804
    public int ObjectToIndex(object obj);
    // 0x06000078  slot 65535  RVA 0x046AB6CC
    public bool HasInitialize(object obj);
    // 0x06000079  slot 65535  RVA 0x046A986C
    public object GetValue(object obj);
    // 0x0600007A  slot 65535  RVA 0x046A9BC8
    public void SetValue(object obj, object value);
    // 0x0600007B  slot 65535  RVA 0x046AB888
    private static void .cctor();
  }
}

namespace IFix.Core
{
  // token 0x02000023
  public class VirtualMachine
  {
    // 0x04000128
    IFix.Core.ObjectClone objectClone;
    // 0x04000129
    IFix.Core.Instruction** unmanagedCodes;
    // 0x0400012A
    IFix.Core.ExceptionHandler[][] exceptionHandlers;
    // 0x0400012B
    System.Action onDispose;
    // 0x0400012C
    IFix.Core.ExternInvoker[] externInvokers;
    // 0x0400012D
    System.Reflection.MethodBase[] externMethods;
    // 0x0400012E
    System.Type[] externTypes;
    // 0x0400012F
    string[] internStrings;
    // 0x04000130
    System.Reflection.FieldInfo[] fieldInfos;
    // 0x04000131
    System.Collections.Generic.Dictionary<int, IFix.Core.NewFieldInfo> newFieldInfos;
    // 0x04000132
    IFix.Core.AnonymousStoreyInfo[] anonymousStoreyInfos;
    // 0x04000133
    System.Collections.Generic.Dictionary<System.Type, System.Collections.Generic.Dictionary<System.Reflection.MethodInfo, System.Reflection.MethodInfo>> overrideCache;
    // 0x04000134
    System.Type[] staticFieldTypes;
    // 0x04000135
    object[] staticFields;
    // 0x04000136
    int[] cctors;
    // 0x04000137
    IFix.Core.WrappersManager wrappersManager;
    // 0x04000138
    System.Action<string> Info;
    // 0x04000139
    System.Action<string> <>f__mg$cache0;
    // 0x0600007C  slot 65535  RVA 0x046AF5B0
    internal void .ctor(IFix.Core.Instruction** unmanaged_codes, System.Action on_dispose);
    // 0x0600007D  slot 65535  RVA 0x046B0AEC
    public void set_ExceptionHandlers(IFix.Core.ExceptionHandler[][] value);
    // 0x0600007E  slot 65535  RVA 0x046B0AF4
    public System.Type[] get_ExternTypes();
    // 0x0600007F  slot 65535  RVA 0x046B0AFC
    public void set_ExternTypes(System.Type[] value);
    // 0x06000080  slot 65535  RVA 0x046AF698
    public void set_ExternMethods(System.Reflection.MethodBase[] value);
    // 0x06000081  slot 65535  RVA 0x046B0B04
    public void set_InternStrings(string[] value);
    // 0x06000082  slot 65535  RVA 0x046B0B0C
    public void set_FieldInfos(System.Reflection.FieldInfo[] value);
    // 0x06000083  slot 65535  RVA 0x046B0B14
    public void set_NewFieldInfos(System.Collections.Generic.Dictionary<int, IFix.Core.NewFieldInfo> value);
    // 0x06000084  slot 65535  RVA 0x046B0B1C
    public void set_AnonymousStoreyInfos(IFix.Core.AnonymousStoreyInfo[] value);
    // 0x06000085  slot 65535  RVA 0x046AF704
    public void set_StaticFieldTypes(System.Type[] value);
    // 0x06000086  slot 65535  RVA 0x046B0B24
    public void set_Cctors(int[] value);
    // 0x06000087  slot 65535  RVA 0x046B0B2C
    public void set_WrappersManager(IFix.Core.WrappersManager value);
    // 0x06000088  slot 1  RVA 0x046B0B34
    protected virtual void Finalize();
    // 0x06000089  slot 65535  RVA 0x046B0BF4
    private void checkCctorExecute(int fieldId, IFix.Core.Value* argumentBase, object[] managedStack, IFix.Core.Value* evaluationStackBase);
    // 0x0600008A  slot 65535  RVA 0x046B0CCC
    private void store(IFix.Core.Value* stackBase, IFix.Core.Value* dst, IFix.Core.Value* src, object[] managedStack);
    // 0x0600008B  slot 65535  RVA 0x046B0E14
    private void copy(IFix.Core.Value* stackBase, IFix.Core.Value* dst, IFix.Core.Value* src, object[] managedStack);
    // 0x0600008C  slot 65535  RVA 0x046A7E68
    public void Execute(int methodIndex, IFix.Core.Call call, int argsCount, int refCount);
    // 0x0600008D  slot 65535  RVA 0x046B0C9C
    public IFix.Core.Value* Execute(int methodIndex, IFix.Core.Value* argumentBase, object[] managedStack, IFix.Core.Value* evaluationStackBase, int argsCount);
    // 0x0600008E  slot 65535  RVA 0x046BD9A4
    private void throwRuntimeException(System.Exception e, bool bWrap);
    // 0x0600008F  slot 65535  RVA 0x046BDA0C
    private IFix.Core.ExceptionHandler getExceptionHandler(int methodIndex, System.Type exceptionType, int pc);
    // 0x06000090  slot 65535  RVA 0x046BDAF0
    private void arrayGet(object obj, int idx, IFix.Core.Value* val, object[] managedStack, IFix.Core.Value* evaluationStackBase);
    // 0x06000091  slot 65535  RVA 0x046BDE84
    private void arraySet(object obj, int idx, IFix.Core.Value* val, object[] managedStack, IFix.Core.Value* evaluationStackBase);
    // 0x06000092  slot 65535  RVA 0x046B04C8
    public static void _Info(string a);
    // 0x06000093  slot 65535  RVA 0x046B0F58
    public IFix.Core.Value* Execute(IFix.Core.Instruction* pc, IFix.Core.Value* argumentBase, object[] managedStack, IFix.Core.Value* evaluationStackBase, int argsCount, int methodIndex, int refCount, IFix.Core.Value** topWriteBack);
    // 0x06000094  slot 65535  RVA 0x046BE1E8
    private static void .cctor();
    // 0x17000005
    public void ExceptionHandlers { get; set; }
    // 0x17000006
    public T ExternTypes { get; set; }
    // 0x17000007
    public void ExternMethods { get; set; }
    // 0x17000008
    public void InternStrings { get; set; }
    // 0x17000009
    public void FieldInfos { get; set; }
    // 0x1700000A
    public void NewFieldInfos { get; set; }
    // 0x1700000B
    public void AnonymousStoreyInfos { get; set; }
    // 0x1700000C
    public void StaticFieldTypes { get; set; }
    // 0x1700000D
    public void Cctors { get; set; }
    // 0x1700000E
    public void WrappersManager { get; set; }
  }
}

namespace IFix.Core
{
  // token 0x02000024
  public interface WrappersManager
  {
    // 0x06000095  slot 0  no body
    public virtual System.Delegate CreateDelegate(System.Type type, int id, object anon);
    // 0x06000096  slot 1  no body
    public virtual IFix.Core.AnonymousStorey CreateBridge(int fieldNum, int[] fieldTypes, int typeIndex, int[] vTable, int[] slots, IFix.Core.VirtualMachine virtualMachine);
    // 0x06000097  slot 2  no body
    public virtual object CreateWrapper(int id);
    // 0x06000098  slot 3  no body
    public virtual object InitWrapperArray(int len);
  }
}