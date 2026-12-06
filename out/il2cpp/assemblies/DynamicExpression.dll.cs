// DynamicExpression.dll (48 types)


  // token 0x02000001
  internal class <Module>
  {
  }

namespace DynamicExpression
{
  // token 0x02000002
  internal class Detector
  {
    // 0x04000001
    DynamicExpression.Parsing.ParserSettings _settings;
    // 0x04000002
    System.Text.RegularExpressions.Regex IdentifiersDetectionRegex;
    // 0x04000003
    System.Text.RegularExpressions.Regex StringDetectionRegex;
    // 0x04000004
    System.Text.RegularExpressions.Regex CharDetectionRegex;
    // 0x06000001  slot 65535  RVA 0x0460F89C
    public void .ctor(DynamicExpression.Parsing.ParserSettings settings);
    // 0x06000002  slot 65535  RVA 0x0460F8C8
    public DynamicExpression.IdentifiersInfo DetectIdentifiers(string expression);
    // 0x06000003  slot 65535  RVA 0x0460FF40
    private static string PrepareExpression(string expression);
    // 0x06000004  slot 65535  RVA 0x0461012C
    private static string RemoveStringLiterals(string expression);
    // 0x06000005  slot 65535  RVA 0x046101BC
    private static string RemoveCharLiterals(string expression);
    // 0x06000006  slot 65535  RVA 0x0460FFC8
    private bool IsReservedKeyword(string identifier);
    // 0x06000007  slot 65535  RVA 0x0461024C
    private static void .cctor();
  }
}

namespace DynamicExpression
{
  // token 0x02000003
  public class Identifier
  {
    // 0x04000005
    DynamicExpression.Expressions.LiteExpression <Expression>k__BackingField;
    // 0x04000006
    string <Name>k__BackingField;
    // 0x06000008  slot 65535  RVA 0x04611140
    public DynamicExpression.Expressions.LiteExpression get_Expression();
    // 0x06000009  slot 65535  RVA 0x04611148
    private void set_Expression(DynamicExpression.Expressions.LiteExpression value);
    // 0x0600000A  slot 65535  RVA 0x04611150
    public string get_Name();
    // 0x0600000B  slot 65535  RVA 0x04611158
    private void set_Name(string value);
    // 0x0600000C  slot 65535  RVA 0x04611160
    public void .ctor(string name, DynamicExpression.Expressions.LiteExpression expression);
    // 0x17000001
    public T Expression { get; set; }
    // 0x17000002
    public T Name { get; set; }
  }
}

namespace DynamicExpression
{
  // token 0x02000004
  public class IdentifiersInfo
  {
    // 0x04000007
    System.Collections.Generic.IEnumerable<string> <UnknownIdentifiers>k__BackingField;
    // 0x04000008
    System.Collections.Generic.IEnumerable<DynamicExpression.Identifier> <Identifiers>k__BackingField;
    // 0x04000009
    System.Collections.Generic.IEnumerable<DynamicExpression.ReferenceType> <Types>k__BackingField;
    // 0x0600000D  slot 65535  RVA 0x04610068
    public void .ctor(System.Collections.Generic.IEnumerable<string> unknownIdentifiers, System.Collections.Generic.IEnumerable<DynamicExpression.Identifier> identifiers, System.Collections.Generic.IEnumerable<DynamicExpression.ReferenceType> types);
    // 0x0600000E  slot 65535  RVA 0x04611214
    public System.Collections.Generic.IEnumerable<string> get_UnknownIdentifiers();
    // 0x0600000F  slot 65535  RVA 0x0461121C
    private void set_UnknownIdentifiers(System.Collections.Generic.IEnumerable<string> value);
    // 0x06000010  slot 65535  RVA 0x04611224
    public System.Collections.Generic.IEnumerable<DynamicExpression.Identifier> get_Identifiers();
    // 0x06000011  slot 65535  RVA 0x0461122C
    private void set_Identifiers(System.Collections.Generic.IEnumerable<DynamicExpression.Identifier> value);
    // 0x06000012  slot 65535  RVA 0x04611234
    public System.Collections.Generic.IEnumerable<DynamicExpression.ReferenceType> get_Types();
    // 0x06000013  slot 65535  RVA 0x0461123C
    private void set_Types(System.Collections.Generic.IEnumerable<DynamicExpression.ReferenceType> value);
    // 0x17000003
    public T UnknownIdentifiers { get; set; }
    // 0x17000004
    public T Identifiers { get; set; }
    // 0x17000005
    public T Types { get; set; }
  }
}

  // token 0x02000006
  private sealed class <>c
  {
    // 0x0400000B
    <>c <>9;
    // 0x0400000C
    System.Func<System.Collections.Generic.KeyValuePair<string, DynamicExpression.ReferenceType>, DynamicExpression.ReferenceType> <>9__6_0;
    // 0x0400000D
    System.Func<System.Collections.Generic.KeyValuePair<string, DynamicExpression.Identifier>, DynamicExpression.Identifier> <>9__8_0;
    // 0x06000029  slot 65535  RVA 0x04624A04
    private static void .cctor();
    // 0x0600002A  slot 65535  RVA 0x04624A64
    public void .ctor();
    // 0x0600002B  slot 65535  RVA 0x04624A6C
    internal DynamicExpression.ReferenceType <get_ReferencedTypes>b__6_0(System.Collections.Generic.KeyValuePair<string, DynamicExpression.ReferenceType> p);
    // 0x0600002C  slot 65535  RVA 0x04624AAC
    internal DynamicExpression.Identifier <get_Identifiers>b__8_0(System.Collections.Generic.KeyValuePair<string, DynamicExpression.Identifier> p);
  }

namespace DynamicExpression
{
  // token 0x02000005
  public class Interpreter
  {
    // 0x0400000A
    DynamicExpression.Parsing.ParserSettings _settings;
    // 0x06000014  slot 65535  RVA 0x04611244
    public void .ctor();
    // 0x06000015  slot 65535  RVA 0x0461124C
    public void .ctor(DynamicExpression.InterpreterOptions options);
    // 0x06000016  slot 65535  RVA 0x04611B50
    public bool get_CaseInsensitive();
    // 0x06000017  slot 65535  RVA 0x04611B6C
    public System.Collections.Generic.IEnumerable<DynamicExpression.ReferenceType> get_ReferencedTypes();
    // 0x06000018  slot 65535  RVA 0x04611CB0
    public System.Collections.Generic.IEnumerable<DynamicExpression.Identifier> get_Identifiers();
    // 0x06000019  slot 65535  RVA 0x04611DF4
    public DynamicExpression.Interpreter SetFunction(string name, System.Delegate value);
    // 0x0600001A  slot 65535  RVA 0x04611DF8
    public DynamicExpression.Interpreter SetVariable(string name, object value);
    // 0x0600001B  slot 65535  RVA 0x04611EFC
    public DynamicExpression.Interpreter SetExpression(string name, DynamicExpression.Expressions.LiteExpression expression);
    // 0x0600001C  slot 65535  RVA 0x0461159C
    public DynamicExpression.Interpreter SetIdentifiers(System.Collections.Generic.IEnumerable<DynamicExpression.Identifier> identifiers);
    // 0x0600001D  slot 65535  RVA 0x04611F70
    public DynamicExpression.Interpreter SetIdentifier(DynamicExpression.Identifier identifier);
    // 0x0600001E  slot 65535  RVA 0x04612154
    public DynamicExpression.Interpreter Reference(System.Type type);
    // 0x0600001F  slot 65535  RVA 0x04611854
    public DynamicExpression.Interpreter Reference(System.Collections.Generic.IEnumerable<DynamicExpression.ReferenceType> types);
    // 0x06000020  slot 65535  RVA 0x0461223C
    public DynamicExpression.Interpreter Reference(System.Type type, string typeName);
    // 0x06000021  slot 65535  RVA 0x046122B0
    public DynamicExpression.Interpreter Reference(DynamicExpression.ReferenceType type);
    // 0x06000022  slot 65535  RVA 0x04612504
    public DynamicExpression.Expressions.LiteExpression Parse(string expressionText);
    // 0x06000023  slot 65535  RVA 0x0461259C
    public DynamicExpression.Expressions.LiteExpression Parse(string expressionText, System.Type returnType);
    // 0x06000024  slot 65535  RVA 0x04612784
    public object Eval(string expressionText);
    // 0x06000025  slot 65535  RVA 0x0461280C
    public object Eval(string expressionText, System.Type returnType);
    // 0x06000026  slot 65535  RVA 0x046127AC
    public object Eval(DynamicExpression.Expressions.LiteExpression expression);
    // 0x06000027  slot 65535  RVA 0x04617DB0
    public DynamicExpression.IdentifiersInfo DetectIdentifiers(string expression);
    // 0x06000028  slot 65535  RVA 0x04612834
    private DynamicExpression.StackObject Run(DynamicExpression.Expressions.LiteExpression expression);
    // 0x17000006
    public T CaseInsensitive { get; set; }
    // 0x17000007
    public T ReferencedTypes { get; set; }
    // 0x17000008
    public T Identifiers { get; set; }
  }
}

namespace DynamicExpression
{
  // token 0x02000007
  public sealed enum StackObjectType
  {
    // 0x0400000E
    int value__;
    // 0x0400000F
    DynamicExpression.StackObjectType Null;
    // 0x04000010
    DynamicExpression.StackObjectType Object;
    // 0x04000011
    DynamicExpression.StackObjectType Value;
  }
}

namespace DynamicExpression
{
  // token 0x02000008
  public sealed struct StackObject
  {
    // 0x04000012
    DynamicExpression.StackObject Null;
    // 0x04000013
    long Value;
    // 0x04000014
    object Object;
    // 0x04000015
    DynamicExpression.StackObjectType Type;
    // 0x0600002D  slot 65535  RVA 0x04623EF0
    public bool Equals(DynamicExpression.StackObject other);
    // 0x0600002E  slot 0  RVA 0x04623F4C
    public virtual bool Equals(object obj);
    // 0x0600002F  slot 2  RVA 0x04623FF4
    public virtual int GetHashCode();
    // 0x06000030  slot 65535  RVA 0x04624050
    public static bool op_Equality(DynamicExpression.StackObject a, DynamicExpression.StackObject b);
    // 0x06000031  slot 65535  RVA 0x046240A8
    public static bool op_Inequality(DynamicExpression.StackObject a, DynamicExpression.StackObject b);
    // 0x06000032  slot 65535  RVA 0x04617E3C
    public static DynamicExpression.StackObject op_Implicit(bool value);
    // 0x06000033  slot 65535  RVA 0x04617F4C
    public static DynamicExpression.StackObject op_Implicit(System.Nullable<bool> value);
    // 0x06000034  slot 65535  RVA 0x04618598
    public static DynamicExpression.StackObject op_Implicit(byte value);
    // 0x06000035  slot 65535  RVA 0x04618530
    public static DynamicExpression.StackObject op_Implicit(char value);
    // 0x06000036  slot 65535  RVA 0x04618550
    public static DynamicExpression.StackObject op_Implicit(short value);
    // 0x06000037  slot 65535  RVA 0x04618570
    public static DynamicExpression.StackObject op_Implicit(ushort value);
    // 0x06000038  slot 65535  RVA 0x04617E80
    public static DynamicExpression.StackObject op_Implicit(int value);
    // 0x06000039  slot 65535  RVA 0x04617EA0
    public static DynamicExpression.StackObject op_Implicit(uint value);
    // 0x0600003A  slot 65535  RVA 0x04617E54
    public static DynamicExpression.StackObject op_Implicit(float value);
    // 0x0600003B  slot 65535  RVA 0x04617EE0
    public static DynamicExpression.StackObject op_Implicit(double value);
    // 0x0600003C  slot 65535  RVA 0x04617F38
    public static DynamicExpression.StackObject op_Implicit(string value);
    // 0x0600003D  slot 65535  RVA 0x04618170
    public static DynamicExpression.StackObject FromObject(object obj);
    // 0x0600003E  slot 65535  RVA 0x04617E2C
    public static bool op_Explicit(DynamicExpression.StackObject stackObject);
    // 0x0600003F  slot 65535  RVA 0x0462415C
    public static System.Nullable<bool> op_Explicit(DynamicExpression.StackObject stackObject);
    // 0x06000040  slot 65535  RVA 0x04618590
    public static char op_Explicit(DynamicExpression.StackObject stackObject);
    // 0x06000041  slot 65535  RVA 0x04617EC8
    public static byte op_Explicit(DynamicExpression.StackObject stackObject);
    // 0x06000042  slot 65535  RVA 0x04617EB8
    public static short op_Explicit(DynamicExpression.StackObject stackObject);
    // 0x06000043  slot 65535  RVA 0x04617EC0
    public static ushort op_Explicit(DynamicExpression.StackObject stackObject);
    // 0x06000044  slot 65535  RVA 0x04617E78
    public static int op_Explicit(DynamicExpression.StackObject stackObject);
    // 0x06000045  slot 65535  RVA 0x04617E98
    public static uint op_Explicit(DynamicExpression.StackObject stackObject);
    // 0x06000046  slot 65535  RVA 0x04624208
    public static long op_Explicit(DynamicExpression.StackObject stackObject);
    // 0x06000047  slot 65535  RVA 0x04617E70
    public static ulong op_Explicit(DynamicExpression.StackObject stackObject);
    // 0x06000048  slot 65535  RVA 0x04617ED0
    public static float op_Explicit(DynamicExpression.StackObject stackObject);
    // 0x06000049  slot 65535  RVA 0x04617ED8
    public static double op_Explicit(DynamicExpression.StackObject stackObject);
    // 0x0600004A  slot 65535  RVA 0x04617EF8
    public static string op_Explicit(DynamicExpression.StackObject stackObject);
    // 0x0600004B  slot 65535  no body
    public T GetObject();
    // 0x0600004C  slot 65535  RVA 0x04617D14
    public object Convert(System.Type type);
    // 0x0600004D  slot 65535  RVA 0x04624210
    public static object Convert(DynamicExpression.StackObject stackObject, System.Type type);
    // 0x0600004E  slot 65535  RVA 0x04624750
    private static void .cctor();
  }
}

namespace DynamicExpression
{
  // token 0x02000009
  public sealed enum InterpreterOptions
  {
    // 0x04000016
    int value__;
    // 0x04000017
    DynamicExpression.InterpreterOptions None;
    // 0x04000018
    DynamicExpression.InterpreterOptions PrimitiveTypes;
    // 0x04000019
    DynamicExpression.InterpreterOptions SystemKeywords;
    // 0x0400001A
    DynamicExpression.InterpreterOptions CommonTypes;
    // 0x0400001B
    DynamicExpression.InterpreterOptions CaseInsensitive;
    // 0x0400001C
    DynamicExpression.InterpreterOptions Default;
    // 0x0400001D
    DynamicExpression.InterpreterOptions DefaultCaseInsensitive;
  }
}

namespace DynamicExpression
{
  // token 0x0200000A
  public sealed interface LanguageConstants
  {
    // 0x0400001E
    DynamicExpression.ReferenceType[] PrimitiveTypes;
    // 0x0400001F
    DynamicExpression.ReferenceType[] CSharpPrimitiveTypes;
    // 0x04000020
    DynamicExpression.ReferenceType[] CommonTypes;
    // 0x04000021
    DynamicExpression.Identifier[] Literals;
    // 0x04000022
    string[] ReserverKeywords;
    // 0x04000023
    string[] ReservedKeywords;
    // 0x0600004F  slot 65535  RVA 0x046185BC
    private static void .cctor();
  }
}

namespace DynamicExpression
{
  // token 0x0200000B
  internal class ParserArguments
  {
    // 0x04000024
    System.Collections.Generic.HashSet<DynamicExpression.ReferenceType> _usedTypes;
    // 0x04000025
    System.Collections.Generic.HashSet<DynamicExpression.Identifier> _usedIdentifiers;
    // 0x04000026
    DynamicExpression.Parsing.ParserSettings <Settings>k__BackingField;
    // 0x04000027
    string <ExpressionText>k__BackingField;
    // 0x04000028
    System.Type <ExpressionReturnType>k__BackingField;
    // 0x06000050  slot 65535  RVA 0x04612640
    public void .ctor(string expressionText, DynamicExpression.Parsing.ParserSettings settings, System.Type expressionReturnType);
    // 0x06000051  slot 65535  RVA 0x046232CC
    public DynamicExpression.Parsing.ParserSettings get_Settings();
    // 0x06000052  slot 65535  RVA 0x046232D4
    private void set_Settings(DynamicExpression.Parsing.ParserSettings value);
    // 0x06000053  slot 65535  RVA 0x046232DC
    public string get_ExpressionText();
    // 0x06000054  slot 65535  RVA 0x046232E4
    private void set_ExpressionText(string value);
    // 0x06000055  slot 65535  RVA 0x046232EC
    public System.Type get_ExpressionReturnType();
    // 0x06000056  slot 65535  RVA 0x046232F4
    private void set_ExpressionReturnType(System.Type value);
    // 0x06000057  slot 65535  RVA 0x046232FC
    public System.Collections.Generic.IEnumerable<DynamicExpression.ReferenceType> get_UsedTypes();
    // 0x06000058  slot 65535  RVA 0x04623304
    public System.Collections.Generic.IEnumerable<DynamicExpression.Identifier> get_UsedIdentifiers();
    // 0x06000059  slot 65535  RVA 0x0461F5E0
    public bool TryGetKnownType(string name, System.Type type);
    // 0x0600005A  slot 65535  RVA 0x0461F4B4
    public bool TryGetIdentifier(string name, DynamicExpression.Expressions.LiteExpression expression);
    // 0x17000009
    public T Settings { get; set; }
    // 0x1700000A
    public T ExpressionText { get; set; }
    // 0x1700000B
    public T ExpressionReturnType { get; set; }
    // 0x1700000C
    public T UsedTypes { get; set; }
    // 0x1700000D
    public T UsedIdentifiers { get; set; }
  }
}

namespace DynamicExpression
{
  // token 0x0200000C
  public class Parameter
  {
    // 0x04000029
    string <Name>k__BackingField;
    // 0x0400002A
    System.Type <Type>k__BackingField;
    // 0x0400002B
    object <Value>k__BackingField;
    // 0x0400002C
    System.Linq.Expressions.ParameterExpression <Expression>k__BackingField;
    // 0x0600005B  slot 65535  RVA 0x0461AD68
    public void .ctor(string name, object value);
    // 0x0600005C  slot 65535  RVA 0x0461AE58
    public void .ctor(string name, System.Type type, object value);
    // 0x0600005D  slot 65535  RVA 0x0461AEF8
    public string get_Name();
    // 0x0600005E  slot 65535  RVA 0x0461AF00
    private void set_Name(string value);
    // 0x0600005F  slot 65535  RVA 0x0461AF08
    public System.Type get_Type();
    // 0x06000060  slot 65535  RVA 0x0461AF10
    private void set_Type(System.Type value);
    // 0x06000061  slot 65535  RVA 0x0461AF18
    public object get_Value();
    // 0x06000062  slot 65535  RVA 0x0461AF20
    private void set_Value(object value);
    // 0x06000063  slot 65535  RVA 0x0461AF28
    public System.Linq.Expressions.ParameterExpression get_Expression();
    // 0x06000064  slot 65535  RVA 0x0461AF30
    private void set_Expression(System.Linq.Expressions.ParameterExpression value);
    // 0x1700000E
    public T Name { get; set; }
    // 0x1700000F
    public T Type { get; set; }
    // 0x17000010
    public T Value { get; set; }
    // 0x17000011
    public T Expression { get; set; }
  }
}

namespace DynamicExpression
{
  // token 0x0200000D
  public class ReferenceType
  {
    // 0x0400002D
    System.Type <Type>k__BackingField;
    // 0x0400002E
    string <Name>k__BackingField;
    // 0x0400002F
    System.Collections.Generic.IList<System.Reflection.MethodInfo> <ExtensionMethods>k__BackingField;
    // 0x06000065  slot 65535  RVA 0x046234F8
    public System.Type get_Type();
    // 0x06000066  slot 65535  RVA 0x04623500
    private void set_Type(System.Type value);
    // 0x06000067  slot 65535  RVA 0x04623508
    public string get_Name();
    // 0x06000068  slot 65535  RVA 0x04623510
    private void set_Name(string value);
    // 0x06000069  slot 65535  RVA 0x04623518
    public System.Collections.Generic.IList<System.Reflection.MethodInfo> get_ExtensionMethods();
    // 0x0600006A  slot 65535  RVA 0x04623520
    private void set_ExtensionMethods(System.Collections.Generic.IList<System.Reflection.MethodInfo> value);
    // 0x0600006B  slot 65535  RVA 0x046123D4
    public void .ctor(string name, System.Type type);
    // 0x0600006C  slot 65535  RVA 0x046194EC
    public void .ctor(System.Type type);
    // 0x17000012
    public T Type { get; set; }
    // 0x17000013
    public T Name { get; set; }
    // 0x17000014
    public T ExtensionMethods { get; set; }
  }
}

namespace DynamicExpression.Resources
{
  // token 0x0200000E
  internal class ErrorMessages
  {
    // 0x0600006D  slot 65535  RVA 0x046106DC
    internal static string get_AmbiguousIndexerInvocation();
    // 0x0600006E  slot 65535  RVA 0x04610720
    internal static string get_AmbiguousMethodInvocation();
    // 0x0600006F  slot 65535  RVA 0x04610764
    internal static string get_ArgsIncompatibleWithDelegate();
    // 0x06000070  slot 65535  RVA 0x046107A8
    internal static string get_ArgsIncompatibleWithLambda();
    // 0x06000071  slot 65535  RVA 0x046107EC
    internal static string get_BothTypesConvertToOther();
    // 0x06000072  slot 65535  RVA 0x04610830
    internal static string get_CannotConvertValue();
    // 0x06000073  slot 65535  RVA 0x04610874
    internal static string get_CloseBracketOrCommaExpected();
    // 0x06000074  slot 65535  RVA 0x046108B8
    internal static string get_CloseParenOrCommaExpected();
    // 0x06000075  slot 65535  RVA 0x046108FC
    internal static string get_CloseParenOrOperatorExpected();
    // 0x06000076  slot 65535  RVA 0x04610940
    internal static string get_ColonExpected();
    // 0x06000077  slot 65535  RVA 0x04610984
    internal static string get_DigitExpected();
    // 0x06000078  slot 65535  RVA 0x046109C8
    internal static string get_DotOrOpenParenExpected();
    // 0x06000079  slot 65535  RVA 0x04610A0C
    internal static string get_ExpressionExpected();
    // 0x0600007A  slot 65535  RVA 0x04610A50
    internal static string get_ExpressionMustBeWritable();
    // 0x0600007B  slot 65535  RVA 0x04610A94
    internal static string get_FirstExprMustBeBool();
    // 0x0600007C  slot 65535  RVA 0x04610AD8
    internal static string get_Format();
    // 0x0600007D  slot 65535  RVA 0x04610B1C
    internal static string get_IdentifierExpected();
    // 0x0600007E  slot 65535  RVA 0x04610B60
    internal static string get_IncompatibleOperand();
    // 0x0600007F  slot 65535  RVA 0x04610BA4
    internal static string get_IncompatibleOperands();
    // 0x06000080  slot 65535  RVA 0x04610BE8
    internal static string get_IncorrectNumberOfIndexes();
    // 0x06000081  slot 65535  RVA 0x04610C2C
    internal static string get_InvalidCharacter();
    // 0x06000082  slot 65535  RVA 0x04610C70
    internal static string get_InvalidCharacterLiteral();
    // 0x06000083  slot 65535  RVA 0x04610CB4
    internal static string get_InvalidEscapeSequence();
    // 0x06000084  slot 65535  RVA 0x04610CF8
    internal static string get_InvalidIndex();
    // 0x06000085  slot 65535  RVA 0x04610D3C
    internal static string get_InvalidIntegerLiteral();
    // 0x06000086  slot 65535  RVA 0x04610D80
    internal static string get_InvalidMethodCall();
    // 0x06000087  slot 65535  RVA 0x04610DC4
    internal static string get_InvalidRealLiteral();
    // 0x06000088  slot 65535  RVA 0x04610E08
    internal static string get_NeitherTypeConvertsToOther();
    // 0x06000089  slot 65535  RVA 0x04610E4C
    internal static string get_NoApplicableConstructor();
    // 0x0600008A  slot 65535  RVA 0x04610E90
    internal static string get_NoApplicableIndexer();
    // 0x0600008B  slot 65535  RVA 0x04610ED4
    internal static string get_OpenParenExpected();
    // 0x0600008C  slot 65535  RVA 0x04610F18
    internal static string get_SyntaxError();
    // 0x0600008D  slot 65535  RVA 0x04610F5C
    internal static string get_TypeHasNoNullableForm();
    // 0x0600008E  slot 65535  RVA 0x04610FA0
    internal static string get_TypeIdentifierExpected();
    // 0x0600008F  slot 65535  RVA 0x04610FE4
    internal static string get_TypeofRequiresAType();
    // 0x06000090  slot 65535  RVA 0x04611028
    internal static string get_TypeofRequiresOneArg();
    // 0x06000091  slot 65535  RVA 0x0461106C
    internal static string get_UnknownPropertyOrField();
    // 0x06000092  slot 65535  RVA 0x046110B0
    internal static string get_UnterminatedStringLiteral();
    // 0x06000093  slot 65535  RVA 0x046110F4
    internal static string get_InvalidOperation();
    // 0x06000094  slot 65535  RVA 0x04611138
    public void .ctor();
    // 0x17000015
    public T AmbiguousIndexerInvocation { get; set; }
    // 0x17000016
    public T AmbiguousMethodInvocation { get; set; }
    // 0x17000017
    public T ArgsIncompatibleWithDelegate { get; set; }
    // 0x17000018
    public T ArgsIncompatibleWithLambda { get; set; }
    // 0x17000019
    public T BothTypesConvertToOther { get; set; }
    // 0x1700001A
    public T CannotConvertValue { get; set; }
    // 0x1700001B
    public T CloseBracketOrCommaExpected { get; set; }
    // 0x1700001C
    public T CloseParenOrCommaExpected { get; set; }
    // 0x1700001D
    public T CloseParenOrOperatorExpected { get; set; }
    // 0x1700001E
    public T ColonExpected { get; set; }
    // 0x1700001F
    public T DigitExpected { get; set; }
    // 0x17000020
    public T DotOrOpenParenExpected { get; set; }
    // 0x17000021
    public TProcessor ExpressionExpected { get; set; }
    // 0x17000022
    public ArrayType ExpressionMustBeWritable { get; set; }
    // 0x17000023
    public FieldType FirstExprMustBeBool { get; set; }
    // 0x17000024
    public ReturnType Format { get; set; }
    // 0x17000025
    public ReturnType IdentifierExpected { get; set; }
    // 0x17000026
    public FieldType IncompatibleOperand { get; set; }
    // 0x17000027
    public FieldType IncompatibleOperands { get; set; }
    // 0x17000028
    public FieldType IncorrectNumberOfIndexes { get; set; }
    // 0x17000029
    public FieldType InvalidCharacter { get; set; }
    // 0x1700002A
    public ReturnType InvalidCharacterLiteral { get; set; }
    // 0x1700002B
    public ReturnType InvalidEscapeSequence { get; set; }
    // 0x1700002C
    public ReturnType InvalidIndex { get; set; }
    // 0x1700002D
    public ReturnType InvalidIntegerLiteral { get; set; }
    // 0x1700002E
    public ReturnType InvalidMethodCall { get; set; }
    // 0x1700002F
    public T InvalidRealLiteral { get; set; }
    // 0x17000030
    public T NeitherTypeConvertsToOther { get; set; }
    // 0x17000031
    public FieldType NoApplicableConstructor { get; set; }
    // 0x17000032
    public FieldType NoApplicableIndexer { get; set; }
    // 0x17000033
    public FieldType OpenParenExpected { get; set; }
    // 0x17000034
    public FieldType SyntaxError { get; set; }
    // 0x17000035
    public T TypeHasNoNullableForm { get; set; }
    // 0x17000036
    public U TypeIdentifierExpected { get; set; }
    // 0x17000037
    public T TypeofRequiresAType { get; set; }
    // 0x17000038
    public T TypeofRequiresOneArg { get; set; }
    // 0x17000039
    public T UnknownPropertyOrField { get; set; }
    // 0x1700003A
    public T UnterminatedStringLiteral { get; set; }
    // 0x1700003B
    public T InvalidOperation { get; set; }
  }
}

namespace DynamicExpression.Reflection
{
  // token 0x0200000F
  internal sealed interface ReflectionCache
  {
    // 0x04000030
    System.Collections.Generic.Dictionary<System.Type, System.Reflection.MethodInfo> equalityMethods;
    // 0x04000031
    System.Collections.Generic.Dictionary<System.Type, System.Reflection.PropertyInfo> hasValueProperties;
    // 0x04000032
    System.Collections.Generic.Dictionary<System.Type, System.Reflection.PropertyInfo> valueProperties;
    // 0x06000095  slot 65535  RVA 0x04618048
    internal static System.Reflection.MethodInfo GetEquality(System.Type type);
    // 0x06000096  slot 65535  RVA 0x0462375C
    internal static bool NullableHasValue(object nullable);
    // 0x06000097  slot 65535  RVA 0x046238E8
    internal static object NullableGetValue(object nullable);
    // 0x06000098  slot 65535  RVA 0x04623A38
    private static void .cctor();
  }
}

  // token 0x02000011
  public class DelegateInfo
  {
    // 0x04000033
    System.Type <ReturnType>k__BackingField;
    // 0x04000034
    DynamicExpression.Parameter[] <Parameters>k__BackingField;
    // 0x0600009B  slot 65535  RVA 0x04623E60
    public void .ctor(System.Type returnType, DynamicExpression.Parameter[] parameters);
    // 0x0600009C  slot 65535  RVA 0x046252EC
    public System.Type get_ReturnType();
    // 0x0600009D  slot 65535  RVA 0x046252F4
    private void set_ReturnType(System.Type value);
    // 0x0600009E  slot 65535  RVA 0x046252FC
    public DynamicExpression.Parameter[] get_Parameters();
    // 0x0600009F  slot 65535  RVA 0x04625304
    private void set_Parameters(DynamicExpression.Parameter[] value);
    // 0x1700003C
    public T ReturnType { get; set; }
    // 0x1700003D
    public T Parameters { get; set; }
  }

  // token 0x02000012
  private sealed class <>c
  {
    // 0x04000035
    <>c <>9;
    // 0x04000036
    System.Func<System.Reflection.MethodInfo, bool> <>9__1_0;
    // 0x060000A0  slot 65535  RVA 0x046251E4
    private static void .cctor();
    // 0x060000A1  slot 65535  RVA 0x04625244
    public void .ctor();
    // 0x060000A2  slot 65535  RVA 0x0462524C
    internal bool <GetExtensionMethods>b__1_0(System.Reflection.MethodInfo method);
  }

namespace DynamicExpression.Reflection
{
  // token 0x02000010
  internal sealed interface ReflectionExtensions
  {
    // 0x06000099  slot 65535  RVA 0x04623B30
    public static DelegateInfo GetDelegateInfo(System.Type delegateType, string[] parametersNames);
    // 0x0600009A  slot 65535  RVA 0x04623528
    public static System.Collections.Generic.IEnumerable<System.Reflection.MethodInfo> GetExtensionMethods(System.Type type);
  }
}

  // token 0x02000014
  public interface ILogicalSignatures
  {
    // 0x060000A4  slot 0  no body
    public virtual void F(bool x, bool y);
    // 0x060000A5  slot 1  no body
    public virtual void F(System.Nullable<bool> x, System.Nullable<bool> y);
  }

  // token 0x02000015
  public interface IArithmeticSignatures
  {
    // 0x060000A6  slot 0  no body
    public virtual void F(int x, int y);
    // 0x060000A7  slot 1  no body
    public virtual void F(uint x, uint y);
    // 0x060000A8  slot 2  no body
    public virtual void F(long x, long y);
    // 0x060000A9  slot 3  no body
    public virtual void F(ulong x, ulong y);
    // 0x060000AA  slot 4  no body
    public virtual void F(float x, float y);
    // 0x060000AB  slot 5  no body
    public virtual void F(double x, double y);
    // 0x060000AC  slot 6  no body
    public virtual void F(System.Decimal x, System.Decimal y);
    // 0x060000AD  slot 7  no body
    public virtual void F(System.Nullable<int> x, System.Nullable<int> y);
    // 0x060000AE  slot 8  no body
    public virtual void F(System.Nullable<uint> x, System.Nullable<uint> y);
    // 0x060000AF  slot 9  no body
    public virtual void F(System.Nullable<long> x, System.Nullable<long> y);
    // 0x060000B0  slot 10  no body
    public virtual void F(System.Nullable<ulong> x, System.Nullable<ulong> y);
    // 0x060000B1  slot 11  no body
    public virtual void F(System.Nullable<float> x, System.Nullable<float> y);
    // 0x060000B2  slot 12  no body
    public virtual void F(System.Nullable<double> x, System.Nullable<double> y);
    // 0x060000B3  slot 13  no body
    public virtual void F(System.Nullable<System.Decimal> x, System.Nullable<System.Decimal> y);
  }

  // token 0x02000016
  public interface IRelationalSignatures
  {
    // 0x060000B4  slot 0  no body
    public virtual void F(string x, string y);
    // 0x060000B5  slot 1  no body
    public virtual void F(char x, char y);
    // 0x060000B6  slot 2  no body
    public virtual void F(System.DateTime x, System.DateTime y);
    // 0x060000B7  slot 3  no body
    public virtual void F(System.TimeSpan x, System.TimeSpan y);
    // 0x060000B8  slot 4  no body
    public virtual void F(System.Nullable<char> x, System.Nullable<char> y);
    // 0x060000B9  slot 5  no body
    public virtual void F(System.Nullable<System.DateTime> x, System.Nullable<System.DateTime> y);
    // 0x060000BA  slot 6  no body
    public virtual void F(System.Nullable<System.TimeSpan> x, System.Nullable<System.TimeSpan> y);
  }

  // token 0x02000017
  public interface IEqualitySignatures
  {
    // 0x060000BB  slot 0  no body
    public virtual void F(bool x, bool y);
    // 0x060000BC  slot 1  no body
    public virtual void F(System.Nullable<bool> x, System.Nullable<bool> y);
  }

  // token 0x02000018
  public interface IAddSignatures
  {
    // 0x060000BD  slot 0  no body
    public virtual void F(System.DateTime x, System.TimeSpan y);
    // 0x060000BE  slot 1  no body
    public virtual void F(System.TimeSpan x, System.TimeSpan y);
    // 0x060000BF  slot 2  no body
    public virtual void F(System.Nullable<System.DateTime> x, System.Nullable<System.TimeSpan> y);
    // 0x060000C0  slot 3  no body
    public virtual void F(System.Nullable<System.TimeSpan> x, System.Nullable<System.TimeSpan> y);
  }

  // token 0x02000019
  public interface ISubtractSignatures
  {
    // 0x060000C1  slot 0  no body
    public virtual void F(System.DateTime x, System.DateTime y);
    // 0x060000C2  slot 1  no body
    public virtual void F(System.Nullable<System.DateTime> x, System.Nullable<System.DateTime> y);
  }

  // token 0x0200001A
  public interface INegationSignatures
  {
    // 0x060000C3  slot 0  no body
    public virtual void F(int x);
    // 0x060000C4  slot 1  no body
    public virtual void F(long x);
    // 0x060000C5  slot 2  no body
    public virtual void F(float x);
    // 0x060000C6  slot 3  no body
    public virtual void F(double x);
    // 0x060000C7  slot 4  no body
    public virtual void F(System.Decimal x);
    // 0x060000C8  slot 5  no body
    public virtual void F(System.Nullable<int> x);
    // 0x060000C9  slot 6  no body
    public virtual void F(System.Nullable<long> x);
    // 0x060000CA  slot 7  no body
    public virtual void F(System.Nullable<float> x);
    // 0x060000CB  slot 8  no body
    public virtual void F(System.Nullable<double> x);
    // 0x060000CC  slot 9  no body
    public virtual void F(System.Nullable<System.Decimal> x);
  }

  // token 0x0200001B
  public interface INotSignatures
  {
    // 0x060000CD  slot 0  no body
    public virtual void F(bool x);
    // 0x060000CE  slot 1  no body
    public virtual void F(System.Nullable<bool> x);
  }

namespace DynamicExpression.Parsing
{
  // token 0x02000013
  internal class ParseSignatures
  {
    // 0x060000A3  slot 65535  RVA 0x0461B00C
    public void .ctor();
  }
}

  // token 0x0200001D
  private class MethodData
  {
    // 0x04000043
    System.Reflection.MethodBase MethodBase;
    // 0x04000044
    System.Reflection.ParameterInfo[] Parameters;
    // 0x04000045
    DynamicExpression.Expressions.LiteExpression[] PromotedParameters;
    // 0x04000046
    bool HasParamsArray;
    // 0x06000123  slot 65535  RVA 0x04625160
    public static MethodData Gen(System.Reflection.MethodBase method);
    // 0x06000124  slot 65535  RVA 0x04625158
    public void .ctor();
  }

  // token 0x0200001E
  private class IndexerData : MethodData
  {
    // 0x04000047
    System.Reflection.PropertyInfo Indexer;
    // 0x06000125  slot 65535  RVA 0x04624BB0
    public void .ctor(System.Reflection.PropertyInfo indexer);
    // 0x06000126  slot 65535  no body
    private static T[] RemoveLast(T[] array);
  }

  // token 0x0200001F
  private sealed class <>c
  {
    // 0x04000048
    <>c <>9;
    // 0x04000049
    System.Func<System.Reflection.PropertyInfo, MethodData> <>9__61_0;
    // 0x0400004A
    System.Func<System.Reflection.ParameterInfo, bool> <>9__67_0;
    // 0x0400004B
    System.Func<System.Reflection.ParameterInfo, System.Type> <>9__67_1;
    // 0x0400004C
    System.Func<DynamicExpression.Expressions.LiteExpression, System.Type> <>9__67_2;
    // 0x06000127  slot 65535  RVA 0x04624AEC
    private static void .cctor();
    // 0x06000128  slot 65535  RVA 0x04624B4C
    public void .ctor();
    // 0x06000129  slot 65535  RVA 0x04624B54
    internal MethodData <FindIndexer>b__61_0(System.Reflection.PropertyInfo p);
    // 0x0600012A  slot 65535  RVA 0x04624C80
    internal bool <CheckIfMethodIsApplicableAndPrepareIt>b__67_0(System.Reflection.ParameterInfo y);
    // 0x0600012B  slot 65535  RVA 0x04624CB4
    internal System.Type <CheckIfMethodIsApplicableAndPrepareIt>b__67_1(System.Reflection.ParameterInfo p);
    // 0x0600012C  slot 65535  RVA 0x04624CD4
    internal System.Type <CheckIfMethodIsApplicableAndPrepareIt>b__67_2(DynamicExpression.Expressions.LiteExpression p);
  }

  // token 0x02000020
  private sealed class <SelfAndBaseClasses>d__63
  {
    // 0x0400004D
    int <>1__state;
    // 0x0400004E
    System.Type <>2__current;
    // 0x0400004F
    int <>l__initialThreadId;
    // 0x04000050
    System.Type type;
    // 0x04000051
    System.Type <>3__type;
    // 0x0600012D  slot 65535  RVA 0x04621BC8
    public void .ctor(int <>1__state);
    // 0x0600012E  slot 7  RVA 0x04624F74
    private virtual sealed void System.IDisposable.Dispose();
    // 0x0600012F  slot 8  RVA 0x04624F78
    private virtual sealed bool MoveNext();
    // 0x06000130  slot 6  RVA 0x0462505C
    private virtual sealed System.Type System.Collections.Generic.IEnumerator<System.Type>.get_Current();
    // 0x06000131  slot 10  RVA 0x04625064
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x06000132  slot 9  RVA 0x046250A4
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x06000133  slot 4  RVA 0x046250AC
    private virtual sealed System.Collections.Generic.IEnumerator<System.Type> System.Collections.Generic.IEnumerable<System.Type>.GetEnumerator();
    // 0x06000134  slot 5  RVA 0x04625154
    private virtual sealed System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator();
    // 0x1700003E
    public T System.Collections.Generic.IEnumerator<System.Type>.Current { get; set; }
    // 0x1700003F
    public T System.Collections.IEnumerator.Current { get; set; }
  }

  // token 0x02000021
  private sealed class <>c__DisplayClass66_0
  {
    // 0x04000052
    DynamicExpression.Expressions.LiteExpression[] args;
    // 0x04000053
    MethodData[] applicable;
    // 0x06000135  slot 65535  RVA 0x04621C00
    public void .ctor();
    // 0x06000136  slot 65535  RVA 0x04624CEC
    internal bool <FindBestMethod>b__0(MethodData m);
    // 0x06000137  slot 65535  RVA 0x04624D60
    internal bool <FindBestMethod>b__1(MethodData m);
  }

  // token 0x02000022
  private sealed class <>c__DisplayClass66_1
  {
    // 0x04000054
    MethodData m;
    // 0x04000055
    <>c__DisplayClass66_0 CS$<>8__locals1;
    // 0x06000138  slot 65535  RVA 0x04624E4C
    public void .ctor();
    // 0x06000139  slot 65535  RVA 0x04624E54
    internal bool <FindBestMethod>b__2(MethodData n);
  }

  // token 0x02000023
  private sealed class <>c__DisplayClass67_0
  {
    // 0x04000056
    System.Collections.Generic.Dictionary<string, System.Type> actualGenericArgs;
    // 0x0600013A  slot 65535  RVA 0x046222A0
    public void .ctor();
    // 0x0600013B  slot 65535  RVA 0x04624EF8
    internal System.Type <CheckIfMethodIsApplicableAndPrepareIt>b__3(System.Type p);
  }

namespace DynamicExpression.Parsing
{
  // token 0x0200001C
  internal class Parser
  {
    // 0x04000037
    System.Globalization.NumberStyles ParseLiteralNumberStyle;
    // 0x04000038
    System.Globalization.NumberStyles ParseLiteralUnsignedNumberStyle;
    // 0x04000039
    System.Globalization.NumberStyles ParseLiteralDecimalNumberStyle;
    // 0x0400003A
    System.Globalization.CultureInfo ParseCulture;
    // 0x0400003B
    DynamicExpression.ParserArguments _arguments;
    // 0x0400003C
    int _parsePosition;
    // 0x0400003D
    string _expressionText;
    // 0x0400003E
    int _expressionTextLength;
    // 0x0400003F
    char _parseChar;
    // 0x04000040
    DynamicExpression.Parsing.Token _token;
    // 0x04000041
    System.Reflection.BindingFlags _bindingCase;
    // 0x04000042
    System.Reflection.MemberFilter _memberFilterCase;
    // 0x060000CF  slot 65535  RVA 0x04612720
    public static DynamicExpression.Expressions.LiteExpression Parse(DynamicExpression.ParserArguments arguments);
    // 0x060000D0  slot 65535  RVA 0x0461B014
    private void .ctor(DynamicExpression.ParserArguments arguments);
    // 0x060000D1  slot 65535  RVA 0x0461B138
    private DynamicExpression.Expressions.LiteExpression Parse();
    // 0x060000D2  slot 65535  RVA 0x0461BB6C
    private DynamicExpression.Expressions.LiteExpression ParseExpressionSegment(System.Type returnType);
    // 0x060000D3  slot 65535  RVA 0x0461BD5C
    private DynamicExpression.Expressions.LiteExpression ParseExpressionSegment();
    // 0x060000D4  slot 65535  RVA 0x0461C0B0
    private DynamicExpression.Expressions.LiteExpression ParseConditional();
    // 0x060000D5  slot 65535  RVA 0x0461C2A4
    private DynamicExpression.Expressions.LiteExpression ParseConditionalOr();
    // 0x060000D6  slot 65535  RVA 0x0461C938
    private DynamicExpression.Expressions.LiteExpression ParseConditionalAnd();
    // 0x060000D7  slot 65535  RVA 0x0461CB44
    private DynamicExpression.Expressions.LiteExpression ParseLogicalOr();
    // 0x060000D8  slot 65535  RVA 0x0461CC34
    private DynamicExpression.Expressions.LiteExpression ParseLogicalXor();
    // 0x060000D9  slot 65535  RVA 0x0461CD24
    private DynamicExpression.Expressions.LiteExpression ParseLogicalAnd();
    // 0x060000DA  slot 65535  RVA 0x0461CE14
    private DynamicExpression.Expressions.LiteExpression ParseComparison();
    // 0x060000DB  slot 65535  RVA 0x0461D214
    private DynamicExpression.Expressions.LiteExpression ParseTypeTesting();
    // 0x060000DC  slot 65535  RVA 0x0461D218
    private DynamicExpression.Expressions.LiteExpression ParseAdditive();
    // 0x060000DD  slot 65535  RVA 0x0461D754
    private DynamicExpression.Expressions.LiteExpression ParseMultiplicative();
    // 0x060000DE  slot 65535  RVA 0x0461D8A8
    private DynamicExpression.Expressions.LiteExpression ParseUnary();
    // 0x060000DF  slot 65535  RVA 0x0461D9BC
    private DynamicExpression.Expressions.LiteExpression ParsePrimary();
    // 0x060000E0  slot 65535  RVA 0x0461DC2C
    private DynamicExpression.Expressions.LiteExpression ParsePrimaryStart();
    // 0x060000E1  slot 65535  RVA 0x0461E49C
    private DynamicExpression.Expressions.LiteExpression ParseCharLiteral();
    // 0x060000E2  slot 65535  RVA 0x0461E6C8
    private DynamicExpression.Expressions.LiteExpression ParseStringLiteral();
    // 0x060000E3  slot 65535  RVA 0x0461F088
    private string EvalEscapeStringLiteral(string source);
    // 0x060000E4  slot 65535  RVA 0x0461F2A8
    private char EvalEscapeChar(char source);
    // 0x060000E5  slot 65535  RVA 0x0461E76C
    private DynamicExpression.Expressions.LiteExpression ParseIntegerLiteral();
    // 0x060000E6  slot 65535  RVA 0x0461EA2C
    private DynamicExpression.Expressions.LiteExpression ParseRealLiteral();
    // 0x060000E7  slot 65535  RVA 0x0461F2A4
    private static DynamicExpression.Expressions.LiteExpression CreateLiteral(object value);
    // 0x060000E8  slot 65535  RVA 0x0461EDC0
    private DynamicExpression.Expressions.LiteExpression ParseParenExpression();
    // 0x060000E9  slot 65535  RVA 0x0461E3D4
    private DynamicExpression.Expressions.LiteExpression ParseIdentifier();
    // 0x060000EA  slot 65535  RVA 0x0461C398
    private DynamicExpression.Expressions.LiteExpression GenerateConditional(DynamicExpression.Expressions.LiteExpression test, DynamicExpression.Expressions.LiteExpression expr1, DynamicExpression.Expressions.LiteExpression expr2, int errorPos);
    // 0x060000EB  slot 65535  RVA 0x0461F70C
    private DynamicExpression.Expressions.LiteExpression ParseTypeKeyword(System.Type type);
    // 0x060000EC  slot 65535  RVA 0x0461BE88
    private DynamicExpression.Expressions.LiteExpression GenerateConversion(DynamicExpression.Expressions.LiteExpression expr, System.Type type, int errorPos);
    // 0x060000ED  slot 65535  RVA 0x0461DDA0
    private DynamicExpression.Expressions.LiteExpression ParseMemberAccess(System.Type type, DynamicExpression.Expressions.LiteExpression instance);
    // 0x060000EE  slot 65535  RVA 0x0461FF6C
    private DynamicExpression.Expressions.LiteExpression GeneratePropertyOrFieldExpression(System.Type type, DynamicExpression.Expressions.LiteExpression instance, int errorPos, string propertyOrFieldName);
    // 0x060000EF  slot 65535  RVA 0x0461FE8C
    private DynamicExpression.Expressions.LiteExpression ParseMethodInvocation(System.Type type, DynamicExpression.Expressions.LiteExpression instance, int errorPos, string methodName);
    // 0x060000F0  slot 65535  RVA 0x04620644
    private DynamicExpression.Expressions.LiteExpression ParseNormalMethodInvocation(System.Type type, DynamicExpression.Expressions.LiteExpression instance, int errorPos, string id, DynamicExpression.Expressions.LiteExpression[] args);
    // 0x060000F1  slot 65535  RVA 0x0462054C
    private DynamicExpression.Expressions.LiteExpression[] ParseArgumentList();
    // 0x060000F2  slot 65535  RVA 0x04620C6C
    private DynamicExpression.Expressions.LiteExpression[] ParseArguments();
    // 0x060000F3  slot 65535  RVA 0x0461DE30
    private DynamicExpression.Expressions.LiteExpression ParseElementAccess(DynamicExpression.Expressions.LiteExpression expr);
    // 0x060000F4  slot 65535  RVA 0x0461D3F8
    private static bool IsNullableType(System.Type type);
    // 0x060000F5  slot 65535  RVA 0x0461D4D0
    private static System.Type GetNonNullableType(System.Type type);
    // 0x060000F6  slot 65535  RVA 0x0461FCE8
    private static string GetTypeName(System.Type type);
    // 0x060000F7  slot 65535  RVA 0x046212A8
    private static bool IsNumericType(System.Type type);
    // 0x060000F8  slot 65535  RVA 0x046213F0
    private static bool IsSignedIntegralType(System.Type type);
    // 0x060000F9  slot 65535  RVA 0x0462145C
    private static bool IsUnsignedIntegralType(System.Type type);
    // 0x060000FA  slot 65535  RVA 0x04621314
    private static int GetNumericTypeKind(System.Type type);
    // 0x060000FB  slot 65535  RVA 0x046214C8
    private void CheckAndPromoteOperand(System.Type signatures, DynamicExpression.Expressions.LiteExpression expr);
    // 0x060000FC  slot 65535  RVA 0x0461CA28
    private void CheckAndPromoteOperands(System.Type signatures, DynamicExpression.Expressions.LiteExpression left, DynamicExpression.Expressions.LiteExpression right);
    // 0x060000FD  slot 65535  RVA 0x046215A0
    private DynamicExpression.Expressions.LiteExpression[] PrepareOperandArguments(System.Type signatures, DynamicExpression.Expressions.LiteExpression[] args);
    // 0x060000FE  slot 65535  RVA 0x046201AC
    private System.Reflection.MemberInfo FindPropertyOrField(System.Type type, string memberName, bool staticAccess);
    // 0x060000FF  slot 65535  RVA 0x04620874
    private MethodData[] FindMethods(System.Type type, string methodName, bool staticAccess, DynamicExpression.Expressions.LiteExpression[] args);
    // 0x06000100  slot 65535  RVA 0x04620D58
    private MethodData[] FindIndexer(System.Type type, DynamicExpression.Expressions.LiteExpression[] args);
    // 0x06000101  slot 65535  RVA 0x04621630
    private static System.Collections.Generic.IEnumerable<System.Type> SelfAndBaseTypes(System.Type type);
    // 0x06000102  slot 65535  RVA 0x04621B4C
    private static System.Collections.Generic.IEnumerable<System.Type> SelfAndBaseClasses(System.Type type);
    // 0x06000103  slot 65535  RVA 0x04621A1C
    private static void AddInterface(System.Collections.Generic.List<System.Type> types, System.Type type);
    // 0x06000104  slot 65535  RVA 0x04621798
    private static MethodData[] FindBestMethod(System.Collections.Generic.IEnumerable<System.Reflection.MethodBase> methods, DynamicExpression.Expressions.LiteExpression[] args);
    // 0x06000105  slot 65535  RVA 0x0462188C
    private static MethodData[] FindBestMethod(System.Collections.Generic.IEnumerable<MethodData> methods, DynamicExpression.Expressions.LiteExpression[] args);
    // 0x06000106  slot 65535  RVA 0x04621C08
    private static bool CheckIfMethodIsApplicableAndPrepareIt(MethodData method, DynamicExpression.Expressions.LiteExpression[] args);
    // 0x06000107  slot 65535  RVA 0x046222A8
    private static System.Collections.Generic.Dictionary<string, System.Type> ExtractActualGenericArguments(System.Type[] methodGenericParameters, System.Type[] methodActualParameters);
    // 0x06000108  slot 65535  RVA 0x0461FA4C
    private static DynamicExpression.Expressions.LiteExpression PromoteExpression(DynamicExpression.Expressions.LiteExpression expr, System.Type type, bool exact);
    // 0x06000109  slot 65535  RVA 0x046227F4
    private static bool IsCompatibleWith(System.Type source, System.Type target);
    // 0x0600010A  slot 65535  RVA 0x046225E8
    private static System.Type FindAssignableGenericType(System.Type givenType, System.Type genericTypeDefinition);
    // 0x0600010B  slot 65535  RVA 0x04622AF4
    private static bool HasParamsArrayType(System.Reflection.ParameterInfo parameterInfo);
    // 0x0600010C  slot 65535  RVA 0x04622B94
    private static System.Type GetParameterType(System.Reflection.ParameterInfo parameterInfo);
    // 0x0600010D  slot 65535  RVA 0x04622C34
    private static bool MethodHasPriority(DynamicExpression.Expressions.LiteExpression[] args, MethodData method, MethodData otherMethod);
    // 0x0600010E  slot 65535  RVA 0x04622E1C
    private static int CompareConversions(System.Type s, System.Type t1, System.Type t2);
    // 0x0600010F  slot 65535  RVA 0x0461C394
    private static DynamicExpression.Expressions.LiteExpression GenerateEqual(DynamicExpression.Expressions.LiteExpression left, DynamicExpression.Expressions.LiteExpression right);
    // 0x06000110  slot 65535  RVA 0x0461D740
    private static DynamicExpression.Expressions.LiteExpression GenerateNotEqual(DynamicExpression.Expressions.LiteExpression left, DynamicExpression.Expressions.LiteExpression right);
    // 0x06000111  slot 65535  RVA 0x0461D744
    private static DynamicExpression.Expressions.LiteExpression GenerateGreaterThan(DynamicExpression.Expressions.LiteExpression left, DynamicExpression.Expressions.LiteExpression right);
    // 0x06000112  slot 65535  RVA 0x0461D748
    private static DynamicExpression.Expressions.LiteExpression GenerateGreaterThanEqual(DynamicExpression.Expressions.LiteExpression left, DynamicExpression.Expressions.LiteExpression right);
    // 0x06000113  slot 65535  RVA 0x0461D74C
    private static DynamicExpression.Expressions.LiteExpression GenerateLessThan(DynamicExpression.Expressions.LiteExpression left, DynamicExpression.Expressions.LiteExpression right);
    // 0x06000114  slot 65535  RVA 0x0461D750
    private static DynamicExpression.Expressions.LiteExpression GenerateLessThanEqual(DynamicExpression.Expressions.LiteExpression left, DynamicExpression.Expressions.LiteExpression right);
    // 0x06000115  slot 65535  RVA 0x0461D8A0
    private static DynamicExpression.Expressions.LiteExpression GenerateAdd(DynamicExpression.Expressions.LiteExpression left, DynamicExpression.Expressions.LiteExpression right);
    // 0x06000116  slot 65535  RVA 0x0461D8A4
    private static DynamicExpression.Expressions.LiteExpression GenerateSubtract(DynamicExpression.Expressions.LiteExpression left, DynamicExpression.Expressions.LiteExpression right);
    // 0x06000117  slot 65535  RVA 0x0461B1B0
    private void SetTextPos(int pos);
    // 0x06000118  slot 65535  RVA 0x04623048
    private void NextChar();
    // 0x06000119  slot 65535  RVA 0x046230A4
    private void PreviousChar();
    // 0x0600011A  slot 65535  RVA 0x0461B1FC
    private void NextToken();
    // 0x0600011B  slot 65535  RVA 0x0461FDE8
    private string GetIdentifier();
    // 0x0600011C  slot 65535  RVA 0x046230B0
    private void ValidateDigit();
    // 0x0600011D  slot 65535  RVA 0x0461BC40
    private void ValidateToken(DynamicExpression.Parsing.TokenId t, string errorMessage);
    // 0x0600011E  slot 65535  RVA 0x0461EF44
    private void ValidateToken(DynamicExpression.Parsing.TokenId t);
    // 0x0600011F  slot 65535  RVA 0x0461C230
    private static System.Exception WrapWithParseException(int pos, string msg, System.Exception ex);
    // 0x06000120  slot 65535  RVA 0x0461E34C
    private static System.Exception CreateParseException(int pos, string format, object[] args);
    // 0x06000121  slot 65535  RVA 0x0461D574
    private static DynamicExpression.Expressions.LiteExpression GenerateNullableTypeConversion(DynamicExpression.Expressions.LiteExpression expr);
    // 0x06000122  slot 65535  RVA 0x0462324C
    private static void .cctor();
  }
}

namespace DynamicExpression.Parsing
{
  // token 0x02000024
  internal sealed interface ParserConstants
  {
    // 0x04000057
    DynamicExpression.Expressions.LiteExpression NullLiteralExpression;
    // 0x04000058
    string KeywordAs;
    // 0x04000059
    string KeywordIs;
    // 0x0400005A
    string KeywordNew;
    // 0x0400005B
    string KeywordTypeof;
    // 0x0400005C
    string[] ReservedKeywords;
    // 0x0600013C  slot 65535  RVA 0x0462330C
    private static void .cctor();
  }
}

namespace DynamicExpression.Parsing
{
  // token 0x02000025
  internal class ParserSettings
  {
    // 0x0400005D
    System.Collections.Generic.Dictionary<string, DynamicExpression.Identifier> _identifiers;
    // 0x0400005E
    System.Collections.Generic.Dictionary<string, DynamicExpression.ReferenceType> _knownTypes;
    // 0x0400005F
    System.Collections.Generic.HashSet<System.Reflection.MethodInfo> _extensionMethods;
    // 0x04000060
    bool <CaseInsensitive>k__BackingField;
    // 0x04000061
    System.StringComparison <KeyComparison>k__BackingField;
    // 0x04000062
    System.Collections.Generic.IEqualityComparer<string> <KeyComparer>k__BackingField;
    // 0x0600013D  slot 65535  RVA 0x0461139C
    public void .ctor(bool caseInsensitive);
    // 0x0600013E  slot 65535  RVA 0x046234B4
    public System.Collections.Generic.IDictionary<string, DynamicExpression.ReferenceType> get_KnownTypes();
    // 0x0600013F  slot 65535  RVA 0x046234BC
    public System.Collections.Generic.IDictionary<string, DynamicExpression.Identifier> get_Identifiers();
    // 0x06000140  slot 65535  RVA 0x046234C4
    public bool get_CaseInsensitive();
    // 0x06000141  slot 65535  RVA 0x046234CC
    private void set_CaseInsensitive(bool value);
    // 0x06000142  slot 65535  RVA 0x046234D8
    public System.StringComparison get_KeyComparison();
    // 0x06000143  slot 65535  RVA 0x046234E0
    private void set_KeyComparison(System.StringComparison value);
    // 0x06000144  slot 65535  RVA 0x046234E8
    public System.Collections.Generic.IEqualityComparer<string> get_KeyComparer();
    // 0x06000145  slot 65535  RVA 0x046234F0
    private void set_KeyComparer(System.Collections.Generic.IEqualityComparer<string> value);
    // 0x17000040
    public T KnownTypes { get; set; }
    // 0x17000041
    public T Identifiers { get; set; }
    // 0x17000042
    public T CaseInsensitive { get; set; }
    // 0x17000043
    public T KeyComparison { get; set; }
    // 0x17000044
    public T KeyComparer { get; set; }
  }
}

namespace DynamicExpression.Parsing
{
  // token 0x02000026
  internal sealed struct Token
  {
    // 0x04000063
    DynamicExpression.Parsing.TokenId id;
    // 0x04000064
    string text;
    // 0x04000065
    int pos;
  }
}

namespace DynamicExpression.Parsing
{
  // token 0x02000027
  internal sealed enum TokenId
  {
    // 0x04000066
    int value__;
    // 0x04000067
    DynamicExpression.Parsing.TokenId Unknown;
    // 0x04000068
    DynamicExpression.Parsing.TokenId End;
    // 0x04000069
    DynamicExpression.Parsing.TokenId Identifier;
    // 0x0400006A
    DynamicExpression.Parsing.TokenId CharLiteral;
    // 0x0400006B
    DynamicExpression.Parsing.TokenId StringLiteral;
    // 0x0400006C
    DynamicExpression.Parsing.TokenId IntegerLiteral;
    // 0x0400006D
    DynamicExpression.Parsing.TokenId RealLiteral;
    // 0x0400006E
    DynamicExpression.Parsing.TokenId Exclamation;
    // 0x0400006F
    DynamicExpression.Parsing.TokenId Percent;
    // 0x04000070
    DynamicExpression.Parsing.TokenId OpenParen;
    // 0x04000071
    DynamicExpression.Parsing.TokenId CloseParen;
    // 0x04000072
    DynamicExpression.Parsing.TokenId Asterisk;
    // 0x04000073
    DynamicExpression.Parsing.TokenId Plus;
    // 0x04000074
    DynamicExpression.Parsing.TokenId Comma;
    // 0x04000075
    DynamicExpression.Parsing.TokenId Minus;
    // 0x04000076
    DynamicExpression.Parsing.TokenId Dot;
    // 0x04000077
    DynamicExpression.Parsing.TokenId QuestionDot;
    // 0x04000078
    DynamicExpression.Parsing.TokenId QuestionQuestion;
    // 0x04000079
    DynamicExpression.Parsing.TokenId Slash;
    // 0x0400007A
    DynamicExpression.Parsing.TokenId Colon;
    // 0x0400007B
    DynamicExpression.Parsing.TokenId LessThan;
    // 0x0400007C
    DynamicExpression.Parsing.TokenId GreaterThan;
    // 0x0400007D
    DynamicExpression.Parsing.TokenId Question;
    // 0x0400007E
    DynamicExpression.Parsing.TokenId OpenBracket;
    // 0x0400007F
    DynamicExpression.Parsing.TokenId CloseBracket;
    // 0x04000080
    DynamicExpression.Parsing.TokenId ExclamationEqual;
    // 0x04000081
    DynamicExpression.Parsing.TokenId Amphersand;
    // 0x04000082
    DynamicExpression.Parsing.TokenId DoubleAmphersand;
    // 0x04000083
    DynamicExpression.Parsing.TokenId LessThanEqual;
    // 0x04000084
    DynamicExpression.Parsing.TokenId DoubleEqual;
    // 0x04000085
    DynamicExpression.Parsing.TokenId GreaterThanEqual;
    // 0x04000086
    DynamicExpression.Parsing.TokenId Bar;
    // 0x04000087
    DynamicExpression.Parsing.TokenId DoubleBar;
    // 0x04000088
    DynamicExpression.Parsing.TokenId Equal;
    // 0x04000089
    DynamicExpression.Parsing.TokenId Caret;
  }
}

namespace DynamicExpression.Expressions
{
  // token 0x02000028
  public class LiteExpression
  {
    // 0x0400008A
    DynamicExpression.Expressions.LiteExpression _left;
    // 0x0400008B
    DynamicExpression.Expressions.LiteExpression _right;
    // 0x0400008C
    System.Linq.Expressions.ExpressionType _expressionType;
    // 0x0400008D
    DynamicExpression.Expressions.LiteExpression[] _extra;
    // 0x0400008E
    object _value;
    // 0x0400008F
    System.Type _type;
    // 0x06000146  slot 65535  RVA 0x04619604
    internal void .ctor(object value);
    // 0x06000147  slot 65535  RVA 0x0461963C
    internal void .ctor(DynamicExpression.Expressions.LiteExpression left, object value, System.Linq.Expressions.ExpressionType expressionType);
    // 0x06000148  slot 65535  RVA 0x04619680
    internal void .ctor(DynamicExpression.Expressions.LiteExpression left, object value, System.Linq.Expressions.ExpressionType expressionType, System.Type type);
    // 0x06000149  slot 65535  RVA 0x046196D0
    internal void .ctor(DynamicExpression.Expressions.LiteExpression left, DynamicExpression.Expressions.LiteExpression right, System.Linq.Expressions.ExpressionType expressionType);
    // 0x0600014A  slot 65535  RVA 0x04619710
    internal void .ctor(DynamicExpression.Expressions.LiteExpression left, DynamicExpression.Expressions.LiteExpression right, object value, System.Linq.Expressions.ExpressionType expressionType);
    // 0x0600014B  slot 65535  RVA 0x04619760
    internal void .ctor(DynamicExpression.Expressions.LiteExpression left, DynamicExpression.Expressions.LiteExpression right, object value, DynamicExpression.Expressions.LiteExpression[] extra, System.Linq.Expressions.ExpressionType expressionType);
    // 0x0600014C  slot 65535  RVA 0x046197B4
    public object get_Value();
    // 0x0600014D  slot 65535  RVA 0x046197BC
    public System.Linq.Expressions.ExpressionType get_ExpressionType();
    // 0x0600014E  slot 65535  RVA 0x046197C4
    public DynamicExpression.Expressions.LiteExpression get_Right();
    // 0x0600014F  slot 65535  RVA 0x046197CC
    public DynamicExpression.Expressions.LiteExpression get_Left();
    // 0x06000150  slot 65535  RVA 0x046197D4
    public DynamicExpression.Expressions.LiteExpression[] get_Extra();
    // 0x06000151  slot 65535  RVA 0x046179B0
    public System.Type get_Type();
    // 0x06000152  slot 65535  RVA 0x046197DC
    public static DynamicExpression.Expressions.LiteExpression OrElse(DynamicExpression.Expressions.LiteExpression left, DynamicExpression.Expressions.LiteExpression right);
    // 0x06000153  slot 65535  RVA 0x04619900
    public static DynamicExpression.Expressions.LiteExpression AndAlso(DynamicExpression.Expressions.LiteExpression left, DynamicExpression.Expressions.LiteExpression right);
    // 0x06000154  slot 65535  RVA 0x04619A24
    public static DynamicExpression.Expressions.LiteExpression Or(DynamicExpression.Expressions.LiteExpression left, DynamicExpression.Expressions.LiteExpression right);
    // 0x06000155  slot 65535  RVA 0x04619BF4
    public static DynamicExpression.Expressions.LiteExpression And(DynamicExpression.Expressions.LiteExpression left, DynamicExpression.Expressions.LiteExpression right);
    // 0x06000156  slot 65535  RVA 0x04619D14
    public static DynamicExpression.Expressions.LiteExpression ExclusiveOr(DynamicExpression.Expressions.LiteExpression left, DynamicExpression.Expressions.LiteExpression right);
    // 0x06000157  slot 65535  RVA 0x04619E34
    public static DynamicExpression.Expressions.LiteExpression Equal(DynamicExpression.Expressions.LiteExpression left, DynamicExpression.Expressions.LiteExpression right);
    // 0x06000158  slot 65535  RVA 0x04619EA8
    public static DynamicExpression.Expressions.LiteExpression NotEqual(DynamicExpression.Expressions.LiteExpression left, DynamicExpression.Expressions.LiteExpression right);
    // 0x06000159  slot 65535  RVA 0x04619F1C
    public static DynamicExpression.Expressions.LiteExpression GreaterThan(DynamicExpression.Expressions.LiteExpression left, DynamicExpression.Expressions.LiteExpression right);
    // 0x0600015A  slot 65535  RVA 0x04619F90
    public static DynamicExpression.Expressions.LiteExpression GreaterThanOrEqual(DynamicExpression.Expressions.LiteExpression left, DynamicExpression.Expressions.LiteExpression right);
    // 0x0600015B  slot 65535  RVA 0x0461A004
    public static DynamicExpression.Expressions.LiteExpression LessThan(DynamicExpression.Expressions.LiteExpression left, DynamicExpression.Expressions.LiteExpression right);
    // 0x0600015C  slot 65535  RVA 0x0461A078
    public static DynamicExpression.Expressions.LiteExpression LessThanOrEqual(DynamicExpression.Expressions.LiteExpression left, DynamicExpression.Expressions.LiteExpression right);
    // 0x0600015D  slot 65535  RVA 0x0461A0EC
    public static DynamicExpression.Expressions.LiteExpression Add(DynamicExpression.Expressions.LiteExpression left, DynamicExpression.Expressions.LiteExpression right);
    // 0x0600015E  slot 65535  RVA 0x0461A15C
    public static DynamicExpression.Expressions.LiteExpression Subtract(DynamicExpression.Expressions.LiteExpression left, DynamicExpression.Expressions.LiteExpression right);
    // 0x0600015F  slot 65535  RVA 0x0461A1D0
    public static DynamicExpression.Expressions.LiteExpression Multiply(DynamicExpression.Expressions.LiteExpression left, DynamicExpression.Expressions.LiteExpression right);
    // 0x06000160  slot 65535  RVA 0x0461A244
    public static DynamicExpression.Expressions.LiteExpression Divide(DynamicExpression.Expressions.LiteExpression left, DynamicExpression.Expressions.LiteExpression right);
    // 0x06000161  slot 65535  RVA 0x0461A2B8
    public static DynamicExpression.Expressions.LiteExpression Modulo(DynamicExpression.Expressions.LiteExpression left, DynamicExpression.Expressions.LiteExpression right);
    // 0x06000162  slot 65535  RVA 0x0461A32C
    public static DynamicExpression.Expressions.LiteExpression Negate(DynamicExpression.Expressions.LiteExpression left);
    // 0x06000163  slot 65535  RVA 0x0461A394
    public static DynamicExpression.Expressions.LiteExpression Not(DynamicExpression.Expressions.LiteExpression left);
    // 0x06000164  slot 65535  RVA 0x0461A514
    public static DynamicExpression.Expressions.LiteExpression Empty();
    // 0x06000165  slot 65535  RVA 0x04611E90
    public static DynamicExpression.Expressions.LiteExpression Constant(object value);
    // 0x06000166  slot 65535  RVA 0x0461A578
    public static DynamicExpression.Expressions.LiteExpression Convert(DynamicExpression.Expressions.LiteExpression left, System.Type type);
    // 0x06000167  slot 65535  RVA 0x0461A5F0
    public static DynamicExpression.Expressions.LiteExpression ConvertChecked(DynamicExpression.Expressions.LiteExpression left, System.Type type);
    // 0x06000168  slot 65535  RVA 0x0461A668
    public static DynamicExpression.Expressions.LiteExpression Condition(DynamicExpression.Expressions.LiteExpression test, DynamicExpression.Expressions.LiteExpression ifTrue, DynamicExpression.Expressions.LiteExpression ifFalse);
    // 0x06000169  slot 65535  RVA 0x0461A878
    public static DynamicExpression.Expressions.LiteExpression Property(DynamicExpression.Expressions.LiteExpression instance, System.Reflection.PropertyInfo propertyInfo);
    // 0x0600016A  slot 65535  RVA 0x0461A8F0
    public static DynamicExpression.Expressions.LiteExpression Field(DynamicExpression.Expressions.LiteExpression instance, System.Reflection.FieldInfo fieldInfo);
    // 0x0600016B  slot 65535  RVA 0x0461A968
    public static DynamicExpression.Expressions.LiteExpression ArrayAccess(DynamicExpression.Expressions.LiteExpression instance, DynamicExpression.Expressions.LiteExpression[] param);
    // 0x0600016C  slot 65535  RVA 0x0461A9E0
    public static DynamicExpression.Expressions.LiteExpression Property(DynamicExpression.Expressions.LiteExpression instance, System.Reflection.PropertyInfo indexProperty, DynamicExpression.Expressions.LiteExpression[] param);
    // 0x0600016D  slot 65535  RVA 0x0461AA5C
    public static DynamicExpression.Expressions.LiteExpression Call(DynamicExpression.Expressions.LiteExpression instance, System.Reflection.MethodInfo methodInfo, DynamicExpression.Expressions.LiteExpression[] param);
    // 0x0600016E  slot 65535  no body
    public static DynamicExpression.Expressions.LiteExpression Property(DynamicExpression.Expressions.LiteExpression instance, System.Func<T> getter);
    // 0x0600016F  slot 65535  RVA 0x0461AAD8
    public static DynamicExpression.Expressions.LiteExpression Property(DynamicExpression.Expressions.LiteExpression instance, System.Func<object> getter, System.Type type);
    // 0x17000045
    public T Value { get; set; }
    // 0x17000046
    public T ExpressionType { get; set; }
    // 0x17000047
    public T Right { get; set; }
    // 0x17000048
    public T Left { get; set; }
    // 0x17000049
    public T Extra { get; set; }
    // 0x1700004A
    public T Type { get; set; }
  }
}

namespace DynamicExpression.Expressions
{
  // token 0x02000029
  public sealed interface TypeUtils
  {
    // 0x06000170  slot 65535  RVA 0x046247A0
    internal static bool IsNullableType(System.Type type);
    // 0x06000171  slot 65535  RVA 0x04624878
    internal static System.Type GetNonNullableType(System.Type type);
    // 0x06000172  slot 65535  RVA 0x04619B44
    internal static bool IsIntegerOrBool(System.Type type);
  }
}

namespace DynamicExpression.Exceptions
{
  // token 0x0200002A
  public class AssignmentOperatorDisabledException : DynamicExpression.Exceptions.ParseException
  {
    // 0x04000090
    string <OperatorString>k__BackingField;
    // 0x06000173  slot 65535  RVA 0x0460F51C
    public void .ctor(string operatorString, int position);
    // 0x06000174  slot 65535  RVA 0x0460F650
    public string get_OperatorString();
    // 0x06000175  slot 65535  RVA 0x0460F658
    private void set_OperatorString(string value);
    // 0x06000176  slot 65535  RVA 0x0460F660
    protected void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x06000177  slot 12  RVA 0x0460F780
    public virtual void GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x1700004B
    public T OperatorString { get; set; }
  }
}

namespace DynamicExpression.Exceptions
{
  // token 0x0200002B
  public class DuplicateParameterException : DynamicExpression.Exceptions.DynamicExpressoException
  {
    // 0x04000091
    string <Identifier>k__BackingField;
    // 0x06000178  slot 65535  RVA 0x0461035C
    public void .ctor(string identifier);
    // 0x06000179  slot 65535  RVA 0x04610440
    public string get_Identifier();
    // 0x0600017A  slot 65535  RVA 0x04610448
    private void set_Identifier(string value);
    // 0x0600017B  slot 65535  RVA 0x04610450
    protected void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x0600017C  slot 12  RVA 0x0461056C
    public virtual void GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x1700004C
    public T Identifier { get; set; }
  }
}

namespace DynamicExpression.Exceptions
{
  // token 0x0200002C
  public class DynamicExpressoException : System.Exception
  {
    // 0x0600017D  slot 65535  RVA 0x046105FC
    public void .ctor();
    // 0x0600017E  slot 65535  RVA 0x046103CC
    public void .ctor(string message);
    // 0x0600017F  slot 65535  RVA 0x04610660
    public void .ctor(string message, System.Exception inner);
    // 0x06000180  slot 65535  RVA 0x046104E0
    protected void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
  }
}

namespace DynamicExpression.Exceptions
{
  // token 0x0200002D
  public class NoApplicableMethodException : DynamicExpression.Exceptions.ParseException
  {
    // 0x04000092
    string <MethodTypeName>k__BackingField;
    // 0x04000093
    string <MethodName>k__BackingField;
    // 0x06000181  slot 65535  RVA 0x0461AB54
    public void .ctor(string methodName, string methodTypeName, int position);
    // 0x06000182  slot 65535  RVA 0x0461ABDC
    public string get_MethodTypeName();
    // 0x06000183  slot 65535  RVA 0x0461ABE4
    private void set_MethodTypeName(string value);
    // 0x06000184  slot 65535  RVA 0x0461ABEC
    public string get_MethodName();
    // 0x06000185  slot 65535  RVA 0x0461ABF4
    private void set_MethodName(string value);
    // 0x06000186  slot 65535  RVA 0x0461ABFC
    protected void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x06000187  slot 12  RVA 0x0461ACB4
    public virtual void GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x1700004D
    public T MethodTypeName { get; set; }
    // 0x1700004E
    public T MethodName { get; set; }
  }
}

namespace DynamicExpression.Exceptions
{
  // token 0x0200002E
  public class ParseException : DynamicExpression.Exceptions.DynamicExpressoException
  {
    // 0x04000094
    int <Position>k__BackingField;
    // 0x06000188  slot 65535  RVA 0x0460F594
    public void .ctor(string message, int position);
    // 0x06000189  slot 65535  RVA 0x0461AF38
    public void .ctor(string message, int position, System.Exception innerException);
    // 0x0600018A  slot 65535  RVA 0x0461AFFC
    public int get_Position();
    // 0x0600018B  slot 65535  RVA 0x0461B004
    private void set_Position(int value);
    // 0x0600018C  slot 65535  RVA 0x0460F6F0
    protected void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x0600018D  slot 12  RVA 0x0460F80C
    public virtual void GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x1700004F
    public T Position { get; set; }
  }
}

namespace DynamicExpression.Exceptions
{
  // token 0x0200002F
  public class ReflectionNotAllowedException : DynamicExpression.Exceptions.ParseException
  {
    // 0x0600018E  slot 65535  RVA 0x04623E98
    public void .ctor();
    // 0x0600018F  slot 65535  RVA 0x04623EE8
    protected void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x06000190  slot 12  RVA 0x04623EEC
    public virtual void GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
  }
}

namespace DynamicExpression.Exceptions
{
  // token 0x02000030
  public class UnknownIdentifierException : DynamicExpression.Exceptions.ParseException
  {
    // 0x04000095
    string <Identifier>k__BackingField;
    // 0x06000191  slot 65535  RVA 0x0461F9D4
    public void .ctor(string identifier, int position);
    // 0x06000192  slot 65535  RVA 0x046248D8
    public string get_Identifier();
    // 0x06000193  slot 65535  RVA 0x046248E0
    private void set_Identifier(string value);
    // 0x06000194  slot 65535  RVA 0x046248E8
    protected void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x06000195  slot 12  RVA 0x04624978
    public virtual void GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x17000050
    public T Identifier { get; set; }
  }
}