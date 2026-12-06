// System.Data.dll (227 types)


  // token 0x02000001
  internal class <Module>
  {
  }

  // token 0x02000002
  internal sealed interface SR
  {
    // 0x06000001  slot 65535  RVA 0x03BE3274
    internal static string GetString(string name);
    // 0x06000002  slot 65535  RVA 0x03BE3114
    internal static string Format(string resourceFormat, object p1);
    // 0x06000003  slot 65535  RVA 0x03BE3278
    internal static string Format(string resourceFormat, object p1, object p2);
    // 0x06000004  slot 65535  RVA 0x03BE32FC
    internal static string Format(string resourceFormat, object p1, object p2, object p3);
  }

namespace System.Data
{
  // token 0x02000003
  public sealed enum AcceptRejectRule
  {
    // 0x04000001
    int value__;
    // 0x04000002
    System.Data.AcceptRejectRule None;
    // 0x04000003
    System.Data.AcceptRejectRule Cascade;
  }
}

namespace System.Data
{
  // token 0x02000004
  internal sealed enum AggregateType
  {
    // 0x04000004
    int value__;
    // 0x04000005
    System.Data.AggregateType None;
    // 0x04000006
    System.Data.AggregateType Sum;
    // 0x04000007
    System.Data.AggregateType Mean;
    // 0x04000008
    System.Data.AggregateType Min;
    // 0x04000009
    System.Data.AggregateType Max;
    // 0x0400000A
    System.Data.AggregateType First;
    // 0x0400000B
    System.Data.AggregateType Count;
    // 0x0400000C
    System.Data.AggregateType Var;
    // 0x0400000D
    System.Data.AggregateType StDev;
  }
}

namespace System.Data
{
  // token 0x02000005
  public class InternalDataCollectionBase
  {
    // 0x0400000E
    System.ComponentModel.CollectionChangeEventArgs s_refreshEventArgs;
    // 0x06000005  slot 9  RVA 0x03EB7CEC
    public virtual int get_Count();
    // 0x06000006  slot 10  RVA 0x03EB7D1C
    public virtual void CopyTo(System.Array ar, int index);
    // 0x06000007  slot 11  RVA 0x03EB7D68
    public virtual System.Collections.IEnumerator GetEnumerator();
    // 0x06000008  slot 7  RVA 0x03EB7D98
    public virtual sealed bool get_IsSynchronized();
    // 0x06000009  slot 65535  RVA 0x03EB7DA0
    internal int NamesEqual(string s1, string s2, bool fCaseSensitive, System.Globalization.CultureInfo locale);
    // 0x0600000A  slot 6  RVA 0x03EB7E58
    public virtual sealed object get_SyncRoot();
    // 0x0600000B  slot 12  RVA 0x03EB7E5C
    protected virtual System.Collections.ArrayList get_List();
    // 0x0600000C  slot 65535  RVA 0x03EB7E64
    public void .ctor();
    // 0x0600000D  slot 65535  RVA 0x03EB7E6C
    private static void .cctor();
    // 0x17000001
    public T Count { get; set; }
    // 0x17000002
    public T IsSynchronized { get; set; }
    // 0x17000003
    public T SyncRoot { get; set; }
    // 0x17000004
    public T List { get; set; }
  }
}

namespace System.Data
{
  // token 0x02000006
  internal sealed class ColumnTypeConverter : System.ComponentModel.TypeConverter
  {
    // 0x0400000F
    System.Type[] s_types;
    // 0x0600000E  slot 65535  RVA 0x04004C4C
    public void .ctor();
    // 0x0600000F  slot 5  RVA 0x04004C54
    public virtual bool CanConvertTo(System.ComponentModel.ITypeDescriptorContext context, System.Type destinationType);
    // 0x06000010  slot 7  RVA 0x04004D1C
    public virtual object ConvertTo(System.ComponentModel.ITypeDescriptorContext context, System.Globalization.CultureInfo culture, object value, System.Type destinationType);
    // 0x06000011  slot 4  RVA 0x0400527C
    public virtual bool CanConvertFrom(System.ComponentModel.ITypeDescriptorContext context, System.Type sourceType);
    // 0x06000012  slot 6  RVA 0x04005344
    public virtual object ConvertFrom(System.ComponentModel.ITypeDescriptorContext context, System.Globalization.CultureInfo culture, object value);
    // 0x06000013  slot 65535  RVA 0x04005570
    private static void .cctor();
  }
}

namespace System.Data
{
  // token 0x02000007
  internal class DataCommonEventSource : System.Diagnostics.Tracing.EventSource
  {
    // 0x04000010
    System.Data.DataCommonEventSource Log;
    // 0x04000011
    long s_nextScopeId;
    // 0x06000014  slot 65535  RVA 0x03654304
    internal void Trace(string message);
    // 0x06000015  slot 65535  no body
    internal void Trace(string format, T0 arg0);
    // 0x06000016  slot 65535  no body
    internal void Trace(string format, T0 arg0, T1 arg1);
    // 0x06000017  slot 65535  no body
    internal void Trace(string format, T0 arg0, T1 arg1, T2 arg2);
    // 0x06000018  slot 65535  no body
    internal void Trace(string format, T0 arg0, T1 arg1, T2 arg2, T3 arg3);
    // 0x06000019  slot 65535  no body
    internal void Trace(string format, T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4);
    // 0x0600001A  slot 65535  no body
    internal void Trace(string format, T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6);
    // 0x0600001B  slot 65535  RVA 0x03654308
    internal long EnterScope(string message);
    // 0x0600001C  slot 65535  no body
    internal long EnterScope(string format, T1 arg1);
    // 0x0600001D  slot 65535  no body
    internal long EnterScope(string format, T1 arg1, T2 arg2);
    // 0x0600001E  slot 65535  no body
    internal long EnterScope(string format, T1 arg1, T2 arg2, T3 arg3);
    // 0x0600001F  slot 65535  no body
    internal long EnterScope(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4);
    // 0x06000020  slot 65535  RVA 0x0365435C
    internal void ExitScope(long scopeId);
    // 0x06000021  slot 65535  RVA 0x03654360
    public void .ctor();
    // 0x06000022  slot 65535  RVA 0x036543C4
    private static void .cctor();
  }
}

namespace System.Data
{
  // token 0x02000008
  public interface Constraint
  {
    // 0x04000012
    string _schemaName;
    // 0x04000013
    bool _inCollection;
    // 0x04000014
    System.Data.DataSet _dataSet;
    // 0x04000015
    string _name;
    // 0x04000016
    System.Data.PropertyCollection _extendedProperties;
    // 0x06000023  slot 4  RVA 0x04006C44
    public virtual string get_ConstraintName();
    // 0x06000024  slot 5  RVA 0x04006C4C
    public virtual void set_ConstraintName(string value);
    // 0x06000025  slot 65535  RVA 0x040070DC
    internal string get_SchemaName();
    // 0x06000026  slot 65535  RVA 0x04007124
    internal void set_SchemaName(string value);
    // 0x06000027  slot 6  RVA 0x04007158
    internal abstract bool get_InCollection();
    // 0x06000028  slot 7  RVA 0x04007160
    internal abstract void set_InCollection(bool value);
    // 0x06000029  slot 8  no body
    public virtual System.Data.DataTable get_Table();
    // 0x0600002A  slot 65535  RVA 0x040071B0
    public System.Data.PropertyCollection get_ExtendedProperties();
    // 0x0600002B  slot 9  no body
    internal abstract bool ContainsColumn(System.Data.DataColumn column);
    // 0x0600002C  slot 10  no body
    internal abstract bool CanEnableConstraint();
    // 0x0600002D  slot 11  no body
    internal abstract System.Data.Constraint Clone(System.Data.DataSet destination);
    // 0x0600002E  slot 12  no body
    internal abstract System.Data.Constraint Clone(System.Data.DataSet destination, bool ignoreNSforTableLookup);
    // 0x0600002F  slot 65535  RVA 0x04007218
    internal void CheckConstraint();
    // 0x06000030  slot 13  no body
    internal abstract void CheckCanAddToCollection(System.Data.ConstraintCollection constraint);
    // 0x06000031  slot 14  no body
    internal abstract bool CanBeRemovedFromCollection(System.Data.ConstraintCollection constraint, bool fThrowException);
    // 0x06000032  slot 15  no body
    internal abstract void CheckConstraint(System.Data.DataRow row, System.Data.DataRowAction action);
    // 0x06000033  slot 16  no body
    internal abstract void CheckState();
    // 0x06000034  slot 65535  RVA 0x04007278
    protected void CheckStateForProperty();
    // 0x06000035  slot 17  RVA 0x04007390
    protected virtual System.Data.DataSet get__DataSet();
    // 0x06000036  slot 18  no body
    internal abstract bool IsConstraintViolated();
    // 0x06000037  slot 3  RVA 0x04007398
    public virtual string ToString();
    // 0x06000038  slot 65535  RVA 0x040073A4
    protected void .ctor();
    // 0x17000005
    public T ConstraintName { get; set; }
    // 0x17000006
    public T SchemaName { get; set; }
    // 0x17000007
    public T InCollection { get; set; }
    // 0x17000008
    public T Table { get; set; }
    // 0x17000009
    public T ExtendedProperties { get; set; }
    // 0x1700000A
    public FieldType _DataSet { get; set; }
  }
}

namespace System.Data
{
  // token 0x02000009
  public sealed class ConstraintCollection : System.Data.InternalDataCollectionBase
  {
    // 0x04000017
    System.Data.DataTable _table;
    // 0x04000018
    System.Collections.ArrayList _list;
    // 0x04000019
    int _defaultNameIndex;
    // 0x0400001A
    System.ComponentModel.CollectionChangeEventHandler _onCollectionChanged;
    // 0x0400001B
    System.Data.Constraint[] _delayLoadingConstraints;
    // 0x0400001C
    bool _fLoadForeignKeyConstraintsOnly;
    // 0x06000039  slot 65535  RVA 0x0400740C
    internal void .ctor(System.Data.DataTable table);
    // 0x0600003A  slot 12  RVA 0x040074B8
    protected virtual System.Collections.ArrayList get_List();
    // 0x0600003B  slot 65535  RVA 0x040074C0
    public System.Data.Constraint get_Item(int index);
    // 0x0600003C  slot 65535  RVA 0x040075C8
    internal System.Data.DataTable get_Table();
    // 0x0600003D  slot 65535  RVA 0x040075D0
    public System.Data.Constraint get_Item(string name);
    // 0x0600003E  slot 65535  RVA 0x04007838
    public void Add(System.Data.Constraint constraint);
    // 0x0600003F  slot 65535  RVA 0x04007840
    internal void Add(System.Data.Constraint constraint, bool addUniqueWhenAddingForeign);
    // 0x06000040  slot 65535  RVA 0x04008220
    public System.Data.Constraint Add(string name, System.Data.DataColumn[] columns, bool primaryKey);
    // 0x06000041  slot 65535  RVA 0x04007E54
    private void AddUniqueConstraint(System.Data.UniqueConstraint constraint);
    // 0x06000042  slot 65535  RVA 0x0400807C
    private void AddForeignKeyConstraint(System.Data.ForeignKeyConstraint constraint);
    // 0x06000043  slot 65535  RVA 0x04007D80
    private bool AutoGenerated(System.Data.Constraint constraint);
    // 0x06000044  slot 65535  RVA 0x040081BC
    private void ArrayAdd(System.Data.Constraint constraint);
    // 0x06000045  slot 65535  RVA 0x040082CC
    private void ArrayRemove(System.Data.Constraint constraint);
    // 0x06000046  slot 65535  RVA 0x0400804C
    internal string AssignName();
    // 0x06000047  slot 65535  RVA 0x040080F0
    private void BaseAdd(System.Data.Constraint constraint);
    // 0x06000048  slot 65535  RVA 0x040083DC
    private void BaseGroupSwitch(System.Data.Constraint[] oldArray, int oldLength, System.Data.Constraint[] newArray, int newLength);
    // 0x06000049  slot 65535  RVA 0x040085A8
    private void BaseRemove(System.Data.Constraint constraint);
    // 0x0600004A  slot 65535  RVA 0x0400884C
    internal bool CanRemove(System.Data.Constraint constraint, bool fThrowException);
    // 0x0600004B  slot 65535  RVA 0x0400887C
    public void Clear();
    // 0x0600004C  slot 65535  RVA 0x04008C74
    public bool Contains(string name);
    // 0x0600004D  slot 65535  RVA 0x04008C90
    internal bool Contains(string name, bool caseSensitive);
    // 0x0600004E  slot 65535  RVA 0x04007BF0
    internal System.Data.Constraint FindConstraint(System.Data.Constraint constraint);
    // 0x0600004F  slot 65535  RVA 0x04007F3C
    internal System.Data.UniqueConstraint FindKeyConstraint(System.Data.DataColumn[] columns);
    // 0x06000050  slot 65535  RVA 0x04008E44
    internal System.Data.UniqueConstraint FindKeyConstraint(System.Data.DataColumn column);
    // 0x06000051  slot 65535  RVA 0x04008F5C
    internal System.Data.ForeignKeyConstraint FindForeignKeyConstraint(System.Data.DataColumn[] parentColumns, System.Data.DataColumn[] childColumns);
    // 0x06000052  slot 65535  RVA 0x04008DB8
    private static bool CompareArrays(System.Data.DataColumn[] a1, System.Data.DataColumn[] a2);
    // 0x06000053  slot 65535  RVA 0x040076C8
    internal int InternalIndexOf(string constraintName);
    // 0x06000054  slot 65535  RVA 0x04008310
    private string MakeName(int index);
    // 0x06000055  slot 65535  RVA 0x04008200
    private void OnCollectionChanged(System.ComponentModel.CollectionChangeEventArgs ccevent);
    // 0x06000056  slot 65535  RVA 0x04006E34
    internal void RegisterName(string name);
    // 0x06000057  slot 65535  RVA 0x04009098
    public void Remove(System.Data.Constraint constraint);
    // 0x06000058  slot 65535  RVA 0x04007058
    internal void UnregisterName(string name);
    // 0x1700000B
    public T List { get; set; }
    // 0x1700000C
    public T Item { get; set; }
    // 0x1700000D
    public T Table { get; set; }
    // 0x1700000E
    public T Item { get; set; }
  }
}

namespace System.Data
{
  // token 0x0200000A
  internal sealed class ConstraintConverter : System.ComponentModel.ExpandableObjectConverter
  {
    // 0x06000059  slot 65535  RVA 0x040091FC
    public void .ctor();
    // 0x0600005A  slot 5  RVA 0x04009204
    public virtual bool CanConvertTo(System.ComponentModel.ITypeDescriptorContext context, System.Type destinationType);
    // 0x0600005B  slot 7  RVA 0x040092CC
    public virtual object ConvertTo(System.ComponentModel.ITypeDescriptorContext context, System.Globalization.CultureInfo culture, object value, System.Type destinationType);
  }
}

namespace System.Data
{
  // token 0x0200000B
  internal class ConstraintEnumerator
  {
    // 0x0400001D
    System.Collections.IEnumerator _tables;
    // 0x0400001E
    System.Collections.IEnumerator _constraints;
    // 0x0400001F
    System.Data.Constraint _currentObject;
    // 0x0600005C  slot 65535  RVA 0x04009C88
    public void .ctor(System.Data.DataSet dataSet);
    // 0x0600005D  slot 65535  RVA 0x04009CE0
    public bool GetNext();
    // 0x0600005E  slot 65535  RVA 0x04009FE4
    public System.Data.Constraint GetConstraint();
    // 0x0600005F  slot 4  RVA 0x04009FEC
    protected virtual bool IsValidCandidate(System.Data.Constraint constraint);
    // 0x06000060  slot 65535  RVA 0x04009FF4
    protected System.Data.Constraint get_CurrentObject();
    // 0x1700000F
    public T CurrentObject { get; set; }
  }
}

namespace System.Data
{
  // token 0x0200000C
  internal class ForeignKeyConstraintEnumerator : System.Data.ConstraintEnumerator
  {
    // 0x06000061  slot 65535  RVA 0x03EABC38
    public void .ctor(System.Data.DataSet dataSet);
    // 0x06000062  slot 4  RVA 0x03EABC40
    protected virtual bool IsValidCandidate(System.Data.Constraint constraint);
    // 0x06000063  slot 65535  RVA 0x03EABCBC
    public System.Data.ForeignKeyConstraint GetForeignKeyConstraint();
  }
}

namespace System.Data
{
  // token 0x0200000D
  internal sealed class ChildForeignKeyConstraintEnumerator : System.Data.ForeignKeyConstraintEnumerator
  {
    // 0x04000020
    System.Data.DataTable _table;
    // 0x06000064  slot 65535  RVA 0x04004B80
    public void .ctor(System.Data.DataSet dataSet, System.Data.DataTable inTable);
    // 0x06000065  slot 4  RVA 0x04004BAC
    protected virtual bool IsValidCandidate(System.Data.Constraint constraint);
  }
}

namespace System.Data
{
  // token 0x0200000E
  internal sealed class ParentForeignKeyConstraintEnumerator : System.Data.ForeignKeyConstraintEnumerator
  {
    // 0x04000021
    System.Data.DataTable _table;
    // 0x06000066  slot 65535  RVA 0x03EC3278
    public void .ctor(System.Data.DataSet dataSet, System.Data.DataTable inTable);
    // 0x06000067  slot 4  RVA 0x03EC32A4
    protected virtual bool IsValidCandidate(System.Data.Constraint constraint);
  }
}

namespace System.Data
{
  // token 0x0200000F
  public class DataColumn : System.ComponentModel.MarshalByValueComponent
  {
    // 0x04000022
    bool _allowNull;
    // 0x04000023
    string _caption;
    // 0x04000024
    string _columnName;
    // 0x04000025
    System.Type _dataType;
    // 0x04000026
    System.Data.Common.StorageType _storageType;
    // 0x04000027
    object _defaultValue;
    // 0x04000028
    System.Data.DataSetDateTime _dateTimeMode;
    // 0x04000029
    System.Data.DataExpression _expression;
    // 0x0400002A
    int _maxLength;
    // 0x0400002B
    int _ordinal;
    // 0x0400002C
    bool _readOnly;
    // 0x0400002D
    System.Data.Index _sortIndex;
    // 0x0400002E
    System.Data.DataTable _table;
    // 0x0400002F
    bool _unique;
    // 0x04000030
    System.Data.MappingType _columnMapping;
    // 0x04000031
    int _hashCode;
    // 0x04000032
    int _errors;
    // 0x04000033
    bool _isSqlType;
    // 0x04000034
    bool _implementsINullable;
    // 0x04000035
    bool _implementsIChangeTracking;
    // 0x04000036
    bool _implementsIRevertibleChangeTracking;
    // 0x04000037
    bool _implementsIXMLSerializable;
    // 0x04000038
    bool _defaultValueIsNull;
    // 0x04000039
    System.Collections.Generic.List<System.Data.DataColumn> _dependentColumns;
    // 0x0400003A
    System.Data.PropertyCollection _extendedProperties;
    // 0x0400003B
    System.Data.Common.DataStorage _storage;
    // 0x0400003C
    System.Data.AutoIncrementValue _autoInc;
    // 0x0400003D
    string _columnUri;
    // 0x0400003E
    string _columnPrefix;
    // 0x0400003F
    string _encodedColumnName;
    // 0x04000040
    System.Data.SimpleType _simpleType;
    // 0x04000041
    int s_objectTypeCount;
    // 0x04000042
    int _objectID;
    // 0x04000043
    string <XmlDataType>k__BackingField;
    // 0x04000044
    System.ComponentModel.PropertyChangedEventHandler PropertyChanging;
    // 0x06000068  slot 65535  RVA 0x0400A10C
    public void .ctor();
    // 0x06000069  slot 65535  RVA 0x0400A4D0
    public void .ctor(string columnName, System.Type dataType);
    // 0x0600006A  slot 65535  RVA 0x0400A1A0
    public void .ctor(string columnName, System.Type dataType, string expr, System.Data.MappingType type);
    // 0x0600006B  slot 65535  RVA 0x0400A524
    private void UpdateColumnType(System.Type type, System.Data.Common.StorageType typeCode);
    // 0x0600006C  slot 65535  RVA 0x0400AE60
    public bool get_AllowDBNull();
    // 0x0600006D  slot 65535  RVA 0x0400AE68
    public void set_AllowDBNull(bool value);
    // 0x0600006E  slot 65535  RVA 0x0400B41C
    public bool get_AutoIncrement();
    // 0x0600006F  slot 65535  RVA 0x0400B43C
    public void set_AutoIncrement(bool value);
    // 0x06000070  slot 65535  RVA 0x0400C2F8
    internal object get_AutoIncrementCurrent();
    // 0x06000071  slot 65535  RVA 0x0400C38C
    internal void set_AutoIncrementCurrent(object value);
    // 0x06000072  slot 65535  RVA 0x0400C1F0
    internal System.Data.AutoIncrementValue get_AutoInc();
    // 0x06000073  slot 65535  RVA 0x0400C374
    public long get_AutoIncrementSeed();
    // 0x06000074  slot 65535  RVA 0x0400C510
    public void set_AutoIncrementSeed(long value);
    // 0x06000075  slot 65535  RVA 0x0400C60C
    public long get_AutoIncrementStep();
    // 0x06000076  slot 65535  RVA 0x0400C628
    public void set_AutoIncrementStep(long value);
    // 0x06000077  slot 65535  RVA 0x0400C72C
    public string get_Caption();
    // 0x06000078  slot 65535  RVA 0x0400C744
    public void set_Caption(string value);
    // 0x06000079  slot 65535  RVA 0x0400C84C
    public string get_ColumnName();
    // 0x0600007A  slot 65535  RVA 0x0400C854
    public void set_ColumnName(string value);
    // 0x0600007B  slot 65535  RVA 0x0400CC30
    internal string get_EncodedColumnName();
    // 0x0600007C  slot 65535  RVA 0x0400C498
    internal System.IFormatProvider get_FormatProvider();
    // 0x0600007D  slot 65535  RVA 0x0400C7D4
    internal System.Globalization.CultureInfo get_Locale();
    // 0x0600007E  slot 65535  RVA 0x0400CCA8
    internal int get_ObjectID();
    // 0x0600007F  slot 65535  RVA 0x0400CCB0
    public string get_Prefix();
    // 0x06000080  slot 65535  RVA 0x0400CCB8
    public void set_Prefix(string value);
    // 0x06000081  slot 65535  RVA 0x0400CE3C
    internal string GetColumnValueAsString(System.Data.DataRow row, System.Data.DataRowVersion version);
    // 0x06000082  slot 65535  RVA 0x03FF7248
    internal bool get_Computed();
    // 0x06000083  slot 65535  RVA 0x0400CF70
    internal System.Data.DataExpression get_DataExpression();
    // 0x06000084  slot 65535  RVA 0x0400CF78
    public System.Type get_DataType();
    // 0x06000085  slot 65535  RVA 0x0400B940
    public void set_DataType(System.Type value);
    // 0x06000086  slot 65535  RVA 0x0400D534
    public System.Data.DataSetDateTime get_DateTimeMode();
    // 0x06000087  slot 65535  RVA 0x0400D53C
    public void set_DateTimeMode(System.Data.DataSetDateTime value);
    // 0x06000088  slot 65535  RVA 0x0400D0C8
    public object get_DefaultValue();
    // 0x06000089  slot 65535  RVA 0x0400D200
    public void set_DefaultValue(object value);
    // 0x0600008A  slot 65535  RVA 0x0400D680
    internal bool get_DefaultValueIsNull();
    // 0x0600008B  slot 65535  RVA 0x0400D688
    public string get_Expression();
    // 0x0600008C  slot 65535  RVA 0x0400A64C
    public void set_Expression(string value);
    // 0x0600008D  slot 65535  RVA 0x0400D97C
    public System.Data.PropertyCollection get_ExtendedProperties();
    // 0x0600008E  slot 65535  RVA 0x0400B930
    internal bool get_HasData();
    // 0x0600008F  slot 65535  RVA 0x0400D9E4
    internal bool get_ImplementsINullable();
    // 0x06000090  slot 65535  RVA 0x0400D9EC
    internal bool get_ImplementsIChangeTracking();
    // 0x06000091  slot 65535  RVA 0x0400D9F4
    internal bool get_ImplementsIRevertibleChangeTracking();
    // 0x06000092  slot 65535  RVA 0x0400D9FC
    internal bool get_IsValueType();
    // 0x06000093  slot 65535  RVA 0x0400DA18
    internal bool get_IsSqlType();
    // 0x06000094  slot 65535  RVA 0x0400DA20
    private void SetMaxLengthSimpleType();
    // 0x06000095  slot 65535  RVA 0x0400DAB0
    public int get_MaxLength();
    // 0x06000096  slot 65535  RVA 0x0400DAB8
    public void set_MaxLength(int value);
    // 0x06000097  slot 65535  RVA 0x0400E174
    public string get_Namespace();
    // 0x06000098  slot 65535  RVA 0x0400E1F0
    public void set_Namespace(string value);
    // 0x06000099  slot 65535  RVA 0x0400E330
    public int get_Ordinal();
    // 0x0600009A  slot 65535  RVA 0x0400E338
    internal void SetOrdinalInternal(int ordinal);
    // 0x0600009B  slot 65535  RVA 0x0400E470
    public bool get_ReadOnly();
    // 0x0600009C  slot 65535  RVA 0x0400D6E8
    public void set_ReadOnly(bool value);
    // 0x0600009D  slot 65535  RVA 0x0400E478
    private System.Data.Index get_SortIndex();
    // 0x0600009E  slot 65535  RVA 0x0400E548
    public System.Data.DataTable get_Table();
    // 0x0600009F  slot 65535  RVA 0x0400E550
    internal void SetTable(System.Data.DataTable table);
    // 0x060000A0  slot 65535  RVA 0x0400E604
    private System.Data.DataRow GetDataRow(int index);
    // 0x060000A1  slot 65535  RVA 0x0400CF10
    internal object get_Item(int record);
    // 0x060000A2  slot 65535  RVA 0x0400E62C
    internal void set_Item(int record, object value);
    // 0x060000A3  slot 65535  RVA 0x0400D93C
    internal void InitializeRecord(int record);
    // 0x060000A4  slot 65535  RVA 0x0400E7C4
    internal void SetValue(int record, object value);
    // 0x060000A5  slot 65535  RVA 0x0400E8E4
    internal void FreeRecord(int record);
    // 0x060000A6  slot 65535  RVA 0x0400E908
    public bool get_Unique();
    // 0x060000A7  slot 65535  RVA 0x0400E910
    public void set_Unique(bool value);
    // 0x060000A8  slot 65535  RVA 0x0400EDEC
    internal void InternalUnique(bool value);
    // 0x060000A9  slot 65535  RVA 0x0400EDF8
    internal string get_XmlDataType();
    // 0x060000AA  slot 65535  RVA 0x0400EE00
    internal void set_XmlDataType(string value);
    // 0x060000AB  slot 65535  RVA 0x0400EE08
    internal System.Data.SimpleType get_SimpleType();
    // 0x060000AC  slot 65535  RVA 0x0400A4DC
    internal void set_SimpleType(System.Data.SimpleType value);
    // 0x060000AD  slot 10  RVA 0x0400EE10
    public virtual System.Data.MappingType get_ColumnMapping();
    // 0x060000AE  slot 11  RVA 0x0400EE18
    public virtual void set_ColumnMapping(System.Data.MappingType value);
    // 0x060000AF  slot 65535  RVA 0x0400F06C
    internal void CheckColumnConstraint(System.Data.DataRow row, System.Data.DataRowAction action);
    // 0x060000B0  slot 65535  RVA 0x0400DE2C
    internal bool CheckMaxLength();
    // 0x060000B1  slot 65535  RVA 0x0400F144
    internal void CheckMaxLength(System.Data.DataRow dr);
    // 0x060000B2  slot 65535  RVA 0x0400B004
    protected internal void CheckNotAllowNull();
    // 0x060000B3  slot 65535  RVA 0x0400F0C4
    internal void CheckNullable(System.Data.DataRow row);
    // 0x060000B4  slot 65535  RVA 0x0400ED90
    protected void CheckUnique();
    // 0x060000B5  slot 65535  RVA 0x0400F1E8
    internal int Compare(int record1, int record2);
    // 0x060000B6  slot 65535  RVA 0x0400F208
    internal bool CompareValueTo(int record1, object value, bool checkType);
    // 0x060000B7  slot 65535  RVA 0x0400F408
    internal int CompareValueTo(int record1, object value);
    // 0x060000B8  slot 65535  RVA 0x0400F428
    internal object ConvertValue(object value);
    // 0x060000B9  slot 65535  RVA 0x0400F448
    internal void Copy(int srcRecordNo, int dstRecordNo);
    // 0x060000BA  slot 65535  RVA 0x0400F468
    internal System.Data.DataColumn Clone();
    // 0x060000BB  slot 65535  RVA 0x03FF7088
    internal object GetAggregateValue(int[] records, System.Data.AggregateType kind);
    // 0x060000BC  slot 65535  RVA 0x0400F1C8
    private int GetStringLength(int record);
    // 0x060000BD  slot 65535  RVA 0x0400F918
    internal void Init(int record);
    // 0x060000BE  slot 65535  RVA 0x0400B608
    internal static bool IsAutoIncrementType(System.Type dataType);
    // 0x060000BF  slot 65535  RVA 0x0400F9B4
    internal bool get_IsCustomType();
    // 0x060000C0  slot 65535  RVA 0x0400FA34
    internal bool IsValueCustomTypeInstance(object value);
    // 0x060000C1  slot 65535  RVA 0x0400FB0C
    internal bool get_ImplementsIXMLSerializable();
    // 0x060000C2  slot 65535  RVA 0x0400CF80
    internal bool IsInRelation();
    // 0x060000C3  slot 65535  RVA 0x0400FB14
    internal bool IsMaxLengthViolated();
    // 0x060000C4  slot 65535  RVA 0x0401002C
    internal bool IsNotAllowDBNullViolated();
    // 0x060000C5  slot 12  RVA 0x04010174
    protected virtual void OnPropertyChanging(System.ComponentModel.PropertyChangedEventArgs pcevent);
    // 0x060000C6  slot 65535  RVA 0x0400CBB8
    protected internal void RaisePropertyChanging(string name);
    // 0x060000C7  slot 65535  RVA 0x04010194
    private void InsureStorage();
    // 0x060000C8  slot 65535  RVA 0x04010220
    internal void SetCapacity(int capacity);
    // 0x060000C9  slot 65535  RVA 0x04010260
    internal void OnSetDataSet();
    // 0x060000CA  slot 3  RVA 0x04010264
    public virtual string ToString();
    // 0x060000CB  slot 65535  RVA 0x040102DC
    internal object ConvertXmlToObject(string s);
    // 0x060000CC  slot 65535  RVA 0x0401031C
    internal object ConvertXmlToObject(System.Xml.XmlReader xmlReader, System.Xml.Serialization.XmlRootAttribute xmlAttrib);
    // 0x060000CD  slot 65535  RVA 0x0400CF30
    internal string ConvertObjectToXml(object value);
    // 0x060000CE  slot 65535  RVA 0x0401036C
    internal void ConvertObjectToXml(object value, System.Xml.XmlWriter xmlWriter, System.Xml.Serialization.XmlRootAttribute xmlAttrib);
    // 0x060000CF  slot 65535  RVA 0x040103C4
    internal object GetEmptyColumnStore(int recordCount);
    // 0x060000D0  slot 65535  RVA 0x040103FC
    internal void CopyValueIntoStore(int record, object store, System.Collections.BitArray nullbits, int storeIndex);
    // 0x060000D1  slot 65535  RVA 0x04010418
    internal void SetStorage(object store, System.Collections.BitArray nullbits);
    // 0x060000D2  slot 65535  RVA 0x04010460
    internal void AddDependentColumn(System.Data.DataColumn expressionColumn);
    // 0x060000D3  slot 65535  RVA 0x04010520
    internal void RemoveDependentColumn(System.Data.DataColumn expressionColumn);
    // 0x060000D4  slot 65535  RVA 0x0400D7EC
    internal void HandleDependentColumnList(System.Data.DataExpression oldExpression, System.Data.DataExpression newExpression);
    // 0x17000010
    public T AllowDBNull { get; set; }
    // 0x17000011
    public T AutoIncrement { get; set; }
    // 0x17000012
    public T AutoIncrementCurrent { get; set; }
    // 0x17000013
    public T AutoInc { get; set; }
    // 0x17000014
    public T AutoIncrementSeed { get; set; }
    // 0x17000015
    public ArrayType AutoIncrementStep { get; set; }
    // 0x17000016
    public ReturnType Caption { get; set; }
    // 0x17000017
    public FieldType ColumnName { get; set; }
    // 0x17000018
    public FieldType EncodedColumnName { get; set; }
    // 0x17000019
    public FieldType FormatProvider { get; set; }
    // 0x1700001A
    public ReturnType Locale { get; set; }
    // 0x1700001B
    public ReturnType ObjectID { get; set; }
    // 0x1700001C
    public ReturnType Prefix { get; set; }
    // 0x1700001D
    public T Computed { get; set; }
    // 0x1700001E
    public T DataExpression { get; set; }
    // 0x1700001F
    public FieldType DataType { get; set; }
    // 0x17000020
    public FieldType DateTimeMode { get; set; }
    // 0x17000021
    public T DefaultValue { get; set; }
    // 0x17000022
    public T DefaultValueIsNull { get; set; }
    // 0x17000023
    public T Expression { get; set; }
    // 0x17000024
    public T ExtendedProperties { get; set; }
    // 0x17000025
    public T HasData { get; set; }
    // 0x17000026
    public T ImplementsINullable { get; set; }
    // 0x17000027
    public T ImplementsIChangeTracking { get; set; }
    // 0x17000028
    public T ImplementsIRevertibleChangeTracking { get; set; }
    // 0x17000029
    public T IsValueType { get; set; }
    // 0x1700002A
    public T IsSqlType { get; set; }
    // 0x1700002B
    public T MaxLength { get; set; }
    // 0x1700002C
    public T Namespace { get; set; }
    // 0x1700002D
    public T Ordinal { get; set; }
    // 0x1700002E
    public T ReadOnly { get; set; }
    // 0x1700002F
    public T SortIndex { get; set; }
    // 0x17000030
    public T Table { get; set; }
    // 0x17000031
    public T Item { get; set; }
    // 0x17000032
    public T Unique { get; set; }
    // 0x17000033
    public T XmlDataType { get; set; }
    // 0x17000034
    public T SimpleType { get; set; }
    // 0x17000035
    public T ColumnMapping { get; set; }
    // 0x17000036
    public T IsCustomType { get; set; }
    // 0x17000037
    public T ImplementsIXMLSerializable { get; set; }
  }
}

namespace System.Data
{
  // token 0x02000010
  internal interface AutoIncrementValue
  {
    // 0x04000045
    bool <Auto>k__BackingField;
    // 0x060000D5  slot 65535  RVA 0x03FF8864
    internal bool get_Auto();
    // 0x060000D6  slot 65535  RVA 0x03FF886C
    internal void set_Auto(bool value);
    // 0x060000D7  slot 4  no body
    internal abstract object get_Current();
    // 0x060000D8  slot 5  no body
    internal abstract void set_Current(object value);
    // 0x060000D9  slot 6  no body
    internal abstract long get_Seed();
    // 0x060000DA  slot 7  no body
    internal abstract void set_Seed(long value);
    // 0x060000DB  slot 8  no body
    internal abstract long get_Step();
    // 0x060000DC  slot 9  no body
    internal abstract void set_Step(long value);
    // 0x060000DD  slot 10  no body
    internal abstract System.Type get_DataType();
    // 0x060000DE  slot 11  no body
    internal abstract void SetCurrent(object value, System.IFormatProvider formatProvider);
    // 0x060000DF  slot 12  no body
    internal abstract void SetCurrentAndIncrement(object value);
    // 0x060000E0  slot 13  no body
    internal abstract void MoveAfter();
    // 0x060000E1  slot 65535  RVA 0x03FF8878
    internal System.Data.AutoIncrementValue Clone();
    // 0x060000E2  slot 65535  RVA 0x03FF82A8
    protected void .ctor();
    // 0x17000038
    public T Auto { get; set; }
    // 0x17000039
    public T Current { get; set; }
    // 0x1700003A
    public T Seed { get; set; }
    // 0x1700003B
    public T Step { get; set; }
    // 0x1700003C
    public T DataType { get; set; }
  }
}

namespace System.Data
{
  // token 0x02000011
  internal sealed class AutoIncrementInt64 : System.Data.AutoIncrementValue
  {
    // 0x04000046
    long _current;
    // 0x04000047
    long _seed;
    // 0x04000048
    long _step;
    // 0x060000E3  slot 4  RVA 0x03FF82B0
    internal abstract object get_Current();
    // 0x060000E4  slot 5  RVA 0x03FF8310
    internal abstract void set_Current(object value);
    // 0x060000E5  slot 10  RVA 0x03FF8394
    internal abstract System.Type get_DataType();
    // 0x060000E6  slot 6  RVA 0x03FF840C
    internal abstract long get_Seed();
    // 0x060000E7  slot 7  RVA 0x03FF8414
    internal abstract void set_Seed(long value);
    // 0x060000E8  slot 8  RVA 0x03FF85A4
    internal abstract long get_Step();
    // 0x060000E9  slot 9  RVA 0x03FF85AC
    internal abstract void set_Step(long value);
    // 0x060000EA  slot 13  RVA 0x03FF863C
    internal abstract void MoveAfter();
    // 0x060000EB  slot 11  RVA 0x03FF8650
    internal abstract void SetCurrent(object value, System.IFormatProvider formatProvider);
    // 0x060000EC  slot 12  RVA 0x03FF86D0
    internal abstract void SetCurrentAndIncrement(object value);
    // 0x060000ED  slot 65535  RVA 0x03FF84B8
    private bool BoundaryCheck(System.Numerics.BigInteger value);
    // 0x060000EE  slot 65535  RVA 0x03FF8854
    public void .ctor();
    // 0x1700003D
    public T Current { get; set; }
    // 0x1700003E
    public T DataType { get; set; }
    // 0x1700003F
    public T Seed { get; set; }
    // 0x17000040
    public T Step { get; set; }
  }
}

namespace System.Data
{
  // token 0x02000012
  internal sealed class AutoIncrementBigInteger : System.Data.AutoIncrementValue
  {
    // 0x04000049
    System.Numerics.BigInteger _current;
    // 0x0400004A
    long _seed;
    // 0x0400004B
    System.Numerics.BigInteger _step;
    // 0x060000EF  slot 4  RVA 0x03FF725C
    internal abstract object get_Current();
    // 0x060000F0  slot 5  RVA 0x03FF72BC
    internal abstract void set_Current(object value);
    // 0x060000F1  slot 10  RVA 0x03FF7340
    internal abstract System.Type get_DataType();
    // 0x060000F2  slot 6  RVA 0x03FF73B8
    internal abstract long get_Seed();
    // 0x060000F3  slot 7  RVA 0x03FF73C0
    internal abstract void set_Seed(long value);
    // 0x060000F4  slot 8  RVA 0x03FF7608
    internal abstract long get_Step();
    // 0x060000F5  slot 9  RVA 0x03FF7674
    internal abstract void set_Step(long value);
    // 0x060000F6  slot 13  RVA 0x03FF780C
    internal abstract void MoveAfter();
    // 0x060000F7  slot 11  RVA 0x03FF789C
    internal abstract void SetCurrent(object value, System.IFormatProvider formatProvider);
    // 0x060000F8  slot 12  RVA 0x03FF8160
    internal abstract void SetCurrentAndIncrement(object value);
    // 0x060000F9  slot 65535  RVA 0x03FF74BC
    private bool BoundaryCheck(System.Numerics.BigInteger value);
    // 0x060000FA  slot 65535  RVA 0x03FF8234
    public void .ctor();
    // 0x17000041
    public T Current { get; set; }
    // 0x17000042
    public T DataType { get; set; }
    // 0x17000043
    public T Seed { get; set; }
    // 0x17000044
    public T Step { get; set; }
  }
}

namespace System.Data
{
  // token 0x02000013
  public class DataColumnChangeEventArgs : System.EventArgs
  {
    // 0x0400004C
    System.Data.DataColumn _column;
    // 0x0400004D
    System.Data.DataRow <Row>k__BackingField;
    // 0x0400004E
    object <ProposedValue>k__BackingField;
    // 0x060000FB  slot 65535  RVA 0x03650ED8
    internal void .ctor(System.Data.DataRow row);
    // 0x060000FC  slot 65535  RVA 0x03650F50
    public void .ctor(System.Data.DataRow row, System.Data.DataColumn column, object value);
    // 0x060000FD  slot 65535  RVA 0x03650FDC
    public object get_ProposedValue();
    // 0x060000FE  slot 65535  RVA 0x03650FE4
    public void set_ProposedValue(object value);
    // 0x060000FF  slot 65535  RVA 0x03650FEC
    internal void InitializeColumnChangeEvent(System.Data.DataColumn column, object value);
    // 0x17000045
    public T ProposedValue { get; set; }
  }
}

namespace System.Data
{
  // token 0x02000014
  public sealed class DataColumnChangeEventHandler : System.MulticastDelegate
  {
    // 0x06000100  slot 65535  RVA 0x03650FF8
    public void .ctor(object object, System.IntPtr method);
    // 0x06000101  slot 13  RVA 0x03651058
    public virtual void Invoke(object sender, System.Data.DataColumnChangeEventArgs e);
    // 0x06000102  slot 14  RVA 0x036513EC
    public virtual System.IAsyncResult BeginInvoke(object sender, System.Data.DataColumnChangeEventArgs e, System.AsyncCallback callback, object object);
    // 0x06000103  slot 15  RVA 0x0365141C
    public virtual void EndInvoke(System.IAsyncResult result);
  }
}

namespace System.Data
{
  // token 0x02000015
  public sealed class DataColumnCollection : System.Data.InternalDataCollectionBase
  {
    // 0x0400004F
    System.Data.DataTable _table;
    // 0x04000050
    System.Collections.ArrayList _list;
    // 0x04000051
    int _defaultNameIndex;
    // 0x04000052
    System.Data.DataColumn[] _delayedAddRangeColumns;
    // 0x04000053
    System.Collections.Generic.Dictionary<string, System.Data.DataColumn> _columnFromName;
    // 0x04000054
    bool _fInClear;
    // 0x04000055
    System.Data.DataColumn[] _columnsImplementingIChangeTracking;
    // 0x04000056
    int _nColumnsImplementingIChangeTracking;
    // 0x04000057
    int _nColumnsImplementingIRevertibleChangeTracking;
    // 0x04000058
    System.ComponentModel.CollectionChangeEventHandler CollectionChanged;
    // 0x04000059
    System.ComponentModel.CollectionChangeEventHandler CollectionChanging;
    // 0x0400005A
    System.ComponentModel.CollectionChangeEventHandler ColumnPropertyChanged;
    // 0x06000104  slot 65535  RVA 0x03651428
    internal void .ctor(System.Data.DataTable table);
    // 0x06000105  slot 12  RVA 0x036515B0
    protected virtual System.Collections.ArrayList get_List();
    // 0x06000106  slot 65535  RVA 0x036515B8
    internal System.Data.DataColumn[] get_ColumnsImplementingIChangeTracking();
    // 0x06000107  slot 65535  RVA 0x036515C0
    internal int get_ColumnsImplementingIChangeTrackingCount();
    // 0x06000108  slot 65535  RVA 0x036515C8
    internal int get_ColumnsImplementingIRevertibleChangeTrackingCount();
    // 0x06000109  slot 65535  RVA 0x036515D0
    public System.Data.DataColumn get_Item(int index);
    // 0x0600010A  slot 65535  RVA 0x0365170C
    public System.Data.DataColumn get_Item(string name);
    // 0x0600010B  slot 65535  RVA 0x036519C8
    internal System.Data.DataColumn get_Item(string name, string ns);
    // 0x0600010C  slot 65535  RVA 0x03651A78
    public void Add(System.Data.DataColumn column);
    // 0x0600010D  slot 65535  RVA 0x03651A84
    internal void AddAt(int index, System.Data.DataColumn column);
    // 0x0600010E  slot 65535  RVA 0x03652180
    public void add_CollectionChanged(System.ComponentModel.CollectionChangeEventHandler value);
    // 0x0600010F  slot 65535  RVA 0x03652220
    public void remove_CollectionChanged(System.ComponentModel.CollectionChangeEventHandler value);
    // 0x06000110  slot 65535  RVA 0x036522C0
    internal void add_ColumnPropertyChanged(System.ComponentModel.CollectionChangeEventHandler value);
    // 0x06000111  slot 65535  RVA 0x03652360
    internal void remove_ColumnPropertyChanged(System.ComponentModel.CollectionChangeEventHandler value);
    // 0x06000112  slot 65535  RVA 0x03652064
    private void ArrayAdd(System.Data.DataColumn column);
    // 0x06000113  slot 65535  RVA 0x03652020
    private void ArrayAdd(int index, System.Data.DataColumn column);
    // 0x06000114  slot 65535  RVA 0x03652448
    private void ArrayRemove(System.Data.DataColumn column);
    // 0x06000115  slot 65535  RVA 0x03652698
    internal string AssignName();
    // 0x06000116  slot 65535  RVA 0x03651D14
    private void BaseAdd(System.Data.DataColumn column);
    // 0x06000117  slot 65535  RVA 0x03652AB0
    private void BaseGroupSwitch(System.Data.DataColumn[] oldArray, int oldLength, System.Data.DataColumn[] newArray, int newLength);
    // 0x06000118  slot 65535  RVA 0x03652CA8
    private void BaseRemove(System.Data.DataColumn column);
    // 0x06000119  slot 65535  RVA 0x03652D70
    internal bool CanRemove(System.Data.DataColumn column, bool fThrowException);
    // 0x0600011A  slot 65535  RVA 0x03652400
    private void CheckIChangeTracking(System.Data.DataColumn column);
    // 0x0600011B  slot 65535  RVA 0x036535F0
    public void Clear();
    // 0x0600011C  slot 65535  RVA 0x0365392C
    public bool Contains(string name);
    // 0x0600011D  slot 65535  RVA 0x036539C4
    internal bool Contains(string name, bool caseSensitive);
    // 0x0600011E  slot 65535  RVA 0x03653A6C
    public int IndexOf(string columnName);
    // 0x0600011F  slot 65535  RVA 0x03651860
    internal int IndexOfCaseInsensitive(string name);
    // 0x06000120  slot 65535  RVA 0x03652738
    private string MakeName(int index);
    // 0x06000121  slot 65535  RVA 0x036520D4
    private void OnCollectionChanged(System.ComponentModel.CollectionChangeEventArgs ccevent);
    // 0x06000122  slot 65535  RVA 0x03651CF4
    private void OnCollectionChanging(System.ComponentModel.CollectionChangeEventArgs ccevent);
    // 0x06000123  slot 65535  RVA 0x03653B78
    internal void OnColumnPropertyChanged(System.ComponentModel.CollectionChangeEventArgs ccevent);
    // 0x06000124  slot 65535  RVA 0x03652804
    internal void RegisterColumnName(string name, System.Data.DataColumn column);
    // 0x06000125  slot 65535  RVA 0x03653BCC
    internal bool CanRegisterName(string name);
    // 0x06000126  slot 65535  RVA 0x03653C3C
    public void Remove(System.Data.DataColumn column);
    // 0x06000127  slot 65535  RVA 0x036529E8
    internal void UnregisterName(string name);
    // 0x06000128  slot 65535  RVA 0x0365351C
    private void AddColumnsImplementingIChangeTrackingList(System.Data.DataColumn dataColumn);
    // 0x06000129  slot 65535  RVA 0x03652588
    private void RemoveColumnsImplementingIChangeTrackingList(System.Data.DataColumn dataColumn);
    // 0x17000046
    public T List { get; set; }
    // 0x17000047
    public T ColumnsImplementingIChangeTracking { get; set; }
    // 0x17000048
    public T ColumnsImplementingIChangeTrackingCount { get; set; }
    // 0x17000049
    public T ColumnsImplementingIRevertibleChangeTrackingCount { get; set; }
    // 0x1700004A
    public T Item { get; set; }
    // 0x1700004B
    public T Item { get; set; }
    // 0x1700004C
    public T Item { get; set; }
    // 0x14000001
    public event System.ComponentModel.CollectionChangeEventHandler CollectionChanged;
    // 0x14000002
    public event System.ComponentModel.CollectionChangeEventHandler ColumnPropertyChanged;
  }
}

namespace System.Data
{
  // token 0x02000016
  internal sealed class DataColumnPropertyDescriptor : System.ComponentModel.PropertyDescriptor
  {
    // 0x0400005B
    System.Data.DataColumn <Column>k__BackingField;
    // 0x0600012A  slot 65535  RVA 0x03653D44
    internal void .ctor(System.Data.DataColumn dataColumn);
    // 0x0600012B  slot 6  RVA 0x03653D80
    public virtual System.ComponentModel.AttributeCollection get_Attributes();
    // 0x0600012C  slot 65535  RVA 0x03653F58
    internal System.Data.DataColumn get_Column();
    // 0x0600012D  slot 13  RVA 0x03653F60
    public virtual System.Type get_ComponentType();
    // 0x0600012E  slot 15  RVA 0x03653FD8
    public virtual bool get_IsReadOnly();
    // 0x0600012F  slot 16  RVA 0x03653FF4
    public virtual System.Type get_PropertyType();
    // 0x06000130  slot 0  RVA 0x03654010
    public virtual bool Equals(object other);
    // 0x06000131  slot 2  RVA 0x0365408C
    public virtual int GetHashCode();
    // 0x06000132  slot 17  RVA 0x036540AC
    public virtual object GetValue(object component);
    // 0x06000133  slot 19  RVA 0x03654178
    public virtual void SetValue(object component, object value);
    // 0x06000134  slot 20  RVA 0x036542FC
    public virtual bool ShouldSerializeValue(object component);
    // 0x1700004D
    public T Attributes { get; set; }
    // 0x1700004E
    public T Column { get; set; }
    // 0x1700004F
    public T ComponentType { get; set; }
    // 0x17000050
    public T IsReadOnly { get; set; }
    // 0x17000051
    public T PropertyType { get; set; }
  }
}

  // token 0x02000018
  internal sealed struct ColumnError
  {
    // 0x0400005F
    System.Data.DataColumn _column;
    // 0x04000060
    string _error;
  }

namespace System.Data
{
  // token 0x02000017
  internal sealed class DataError
  {
    // 0x0400005C
    string _rowError;
    // 0x0400005D
    int _count;
    // 0x0400005E
    ColumnError[] _errorList;
    // 0x06000135  slot 65535  RVA 0x0365442C
    internal void .ctor();
    // 0x06000136  slot 65535  RVA 0x03654488
    internal void .ctor(string rowError);
    // 0x06000137  slot 65535  RVA 0x0365458C
    internal string get_Text();
    // 0x06000138  slot 65535  RVA 0x03654594
    internal void set_Text(string value);
    // 0x06000139  slot 65535  RVA 0x036545F8
    internal bool get_HasErrors();
    // 0x0600013A  slot 65535  RVA 0x0365462C
    internal void SetColumnError(System.Data.DataColumn column, string error);
    // 0x0600013B  slot 65535  RVA 0x03654960
    internal string GetColumnError(System.Data.DataColumn column);
    // 0x0600013C  slot 65535  RVA 0x03654738
    internal void Clear(System.Data.DataColumn column);
    // 0x0600013D  slot 65535  RVA 0x03654A10
    internal void Clear();
    // 0x0600013E  slot 65535  RVA 0x03654AC8
    internal System.Data.DataColumn[] GetColumnsInError();
    // 0x0600013F  slot 65535  RVA 0x03654528
    private void SetText(string errorText);
    // 0x06000140  slot 65535  RVA 0x03654804
    internal int IndexOf(System.Data.DataColumn column);
    // 0x17000052
    public T Text { get; set; }
    // 0x17000053
    public T HasErrors { get; set; }
  }
}

namespace System.Data
{
  // token 0x02000019
  public class DataException : System.SystemException
  {
    // 0x06000141  slot 65535  RVA 0x03654BBC
    protected void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x06000142  slot 65535  RVA 0x03654C04
    public void .ctor();
    // 0x06000143  slot 65535  RVA 0x03654C64
    public void .ctor(string s);
    // 0x06000144  slot 65535  RVA 0x03654C94
    public void .ctor(string s, System.Exception innerException);
  }
}

namespace System.Data
{
  // token 0x0200001A
  public class ConstraintException : System.Data.DataException
  {
    // 0x06000145  slot 65535  RVA 0x04009FFC
    protected void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x06000146  slot 65535  RVA 0x0400A044
    public void .ctor();
    // 0x06000147  slot 65535  RVA 0x0400A0A4
    public void .ctor(string s);
  }
}

namespace System.Data
{
  // token 0x0200001B
  public class DeletedRowInaccessibleException : System.Data.DataException
  {
    // 0x06000148  slot 65535  RVA 0x03D53150
    protected void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x06000149  slot 65535  RVA 0x03D53198
    public void .ctor();
    // 0x0600014A  slot 65535  RVA 0x03D531F8
    public void .ctor(string s);
  }
}

namespace System.Data
{
  // token 0x0200001C
  public class DuplicateNameException : System.Data.DataException
  {
    // 0x0600014B  slot 65535  RVA 0x03D544A4
    protected void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x0600014C  slot 65535  RVA 0x03D544EC
    public void .ctor();
    // 0x0600014D  slot 65535  RVA 0x03D5454C
    public void .ctor(string s);
  }
}

namespace System.Data
{
  // token 0x0200001D
  public class InRowChangingEventException : System.Data.DataException
  {
    // 0x0600014E  slot 65535  RVA 0x03EB0AC8
    protected void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x0600014F  slot 65535  RVA 0x03EB0B10
    public void .ctor();
    // 0x06000150  slot 65535  RVA 0x03EB0B70
    public void .ctor(string s);
  }
}

namespace System.Data
{
  // token 0x0200001E
  public class InvalidConstraintException : System.Data.DataException
  {
    // 0x06000151  slot 65535  RVA 0x03EB7EE8
    protected void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x06000152  slot 65535  RVA 0x03EB7F30
    public void .ctor();
    // 0x06000153  slot 65535  RVA 0x03EB7F90
    public void .ctor(string s);
  }
}

namespace System.Data
{
  // token 0x0200001F
  public class NoNullAllowedException : System.Data.DataException
  {
    // 0x06000154  slot 65535  RVA 0x03EBE9B0
    protected void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x06000155  slot 65535  RVA 0x03EBE9F8
    public void .ctor();
    // 0x06000156  slot 65535  RVA 0x03EBEA58
    public void .ctor(string s);
  }
}

namespace System.Data
{
  // token 0x02000020
  public class ReadOnlyException : System.Data.DataException
  {
    // 0x06000157  slot 65535  RVA 0x03EC39FC
    protected void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x06000158  slot 65535  RVA 0x03EC3A44
    public void .ctor();
    // 0x06000159  slot 65535  RVA 0x03EC3AA4
    public void .ctor(string s);
  }
}

namespace System.Data
{
  // token 0x02000021
  public class RowNotInTableException : System.Data.DataException
  {
    // 0x0600015A  slot 65535  RVA 0x03BE1920
    protected void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x0600015B  slot 65535  RVA 0x03BE1968
    public void .ctor();
    // 0x0600015C  slot 65535  RVA 0x03BE19C8
    public void .ctor(string s);
  }
}

namespace System.Data
{
  // token 0x02000022
  public class VersionNotFoundException : System.Data.DataException
  {
    // 0x0600015D  slot 65535  RVA 0x03ADB4EC
    protected void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x0600015E  slot 65535  RVA 0x03ADB534
    public void .ctor();
    // 0x0600015F  slot 65535  RVA 0x03ADB594
    public void .ctor(string s);
  }
}

namespace System.Data
{
  // token 0x02000023
  internal sealed interface ExceptionBuilder
  {
    // 0x06000160  slot 65535  RVA 0x03D545D4
    private static void TraceException(string trace, System.Exception e);
    // 0x06000161  slot 65535  RVA 0x03D54684
    internal static System.Exception TraceExceptionAsReturnValue(System.Exception e);
    // 0x06000162  slot 65535  RVA 0x03D546D8
    internal static System.Exception TraceExceptionForCapture(System.Exception e);
    // 0x06000163  slot 65535  RVA 0x03D4CF50
    internal static System.Exception TraceExceptionWithoutRethrow(System.Exception e);
    // 0x06000164  slot 65535  RVA 0x03D5472C
    internal static System.Exception _Argument(string error);
    // 0x06000165  slot 65535  RVA 0x03D5478C
    internal static System.Exception _Argument(string error, System.Exception innerException);
    // 0x06000166  slot 65535  RVA 0x03D547FC
    private static System.Exception _ArgumentNull(string paramName, string msg);
    // 0x06000167  slot 65535  RVA 0x03D5486C
    internal static System.Exception _ArgumentOutOfRange(string paramName, string msg);
    // 0x06000168  slot 65535  RVA 0x03D548DC
    private static System.Exception _IndexOutOfRange(string error);
    // 0x06000169  slot 65535  RVA 0x03D5493C
    private static System.Exception _InvalidOperation(string error);
    // 0x0600016A  slot 65535  RVA 0x03D5499C
    private static System.Exception _InvalidEnumArgumentException(string error);
    // 0x0600016B  slot 65535  no body
    private static System.Exception _InvalidEnumArgumentException(T value);
    // 0x0600016C  slot 65535  RVA 0x03D549FC
    private static void ThrowDataException(string error, System.Exception innerException);
    // 0x0600016D  slot 65535  RVA 0x03D54A58
    private static System.Exception _Data(string error);
    // 0x0600016E  slot 65535  RVA 0x03D54AB8
    private static System.Exception _Constraint(string error);
    // 0x0600016F  slot 65535  RVA 0x03D54B18
    private static System.Exception _InvalidConstraint(string error);
    // 0x06000170  slot 65535  RVA 0x03D54B78
    private static System.Exception _DeletedRowInaccessible(string error);
    // 0x06000171  slot 65535  RVA 0x03D54BE4
    private static System.Exception _DuplicateName(string error);
    // 0x06000172  slot 65535  RVA 0x03D54C50
    private static System.Exception _InRowChangingEvent(string error);
    // 0x06000173  slot 65535  RVA 0x03D54CB0
    private static System.Exception _NoNullAllowed(string error);
    // 0x06000174  slot 65535  RVA 0x03D54D10
    private static System.Exception _ReadOnly(string error);
    // 0x06000175  slot 65535  RVA 0x03D54D70
    private static System.Exception _RowNotInTable(string error);
    // 0x06000176  slot 65535  RVA 0x03D54DD0
    private static System.Exception _VersionNotFound(string error);
    // 0x06000177  slot 65535  RVA 0x03D47A6C
    public static System.Exception ArgumentNull(string paramName);
    // 0x06000178  slot 65535  RVA 0x03D54E30
    public static System.Exception ArgumentOutOfRange(string paramName);
    // 0x06000179  slot 65535  RVA 0x03D54E8C
    public static System.Exception BadObjectPropertyAccess(string error);
    // 0x0600017A  slot 65535  RVA 0x03D478C0
    public static System.Exception CaseInsensitiveNameConflict(string name);
    // 0x0600017B  slot 65535  RVA 0x03D47914
    public static System.Exception NamespaceNameConflict(string name);
    // 0x0600017C  slot 65535  RVA 0x03D54EE0
    public static System.Exception InvalidOffsetLength();
    // 0x0600017D  slot 65535  RVA 0x03D54F24
    public static System.Exception ColumnNotInTheTable(string column, string table);
    // 0x0600017E  slot 65535  RVA 0x03D54F88
    public static System.Exception ColumnNotInAnyTable();
    // 0x0600017F  slot 65535  RVA 0x03D54FCC
    public static System.Exception ColumnOutOfRange(int index);
    // 0x06000180  slot 65535  RVA 0x03D5506C
    public static System.Exception ColumnOutOfRange(string column);
    // 0x06000181  slot 65535  RVA 0x03D550C0
    public static System.Exception CannotAddColumn1(string column);
    // 0x06000182  slot 65535  RVA 0x03D55114
    public static System.Exception CannotAddColumn2(string column);
    // 0x06000183  slot 65535  RVA 0x03D55168
    public static System.Exception CannotAddColumn3();
    // 0x06000184  slot 65535  RVA 0x03D551AC
    public static System.Exception CannotAddColumn4(string column);
    // 0x06000185  slot 65535  RVA 0x03D55200
    public static System.Exception CannotAddDuplicate(string column);
    // 0x06000186  slot 65535  RVA 0x03D55254
    public static System.Exception CannotAddDuplicate2(string table);
    // 0x06000187  slot 65535  RVA 0x03D552A8
    public static System.Exception CannotAddDuplicate3(string table);
    // 0x06000188  slot 65535  RVA 0x03D552FC
    public static System.Exception CannotRemoveColumn();
    // 0x06000189  slot 65535  RVA 0x03D55340
    public static System.Exception CannotRemovePrimaryKey();
    // 0x0600018A  slot 65535  RVA 0x03D55384
    public static System.Exception CannotRemoveChildKey(string relation);
    // 0x0600018B  slot 65535  RVA 0x03D553D8
    public static System.Exception CannotRemoveConstraint(string constraint, string table);
    // 0x0600018C  slot 65535  RVA 0x03D5543C
    public static System.Exception CannotRemoveExpression(string column, string expression);
    // 0x0600018D  slot 65535  RVA 0x03D554A0
    public static System.Exception AddPrimaryKeyConstraint();
    // 0x0600018E  slot 65535  RVA 0x03D554E4
    public static System.Exception NoConstraintName();
    // 0x0600018F  slot 65535  RVA 0x03D55528
    public static System.Exception ConstraintViolation(string constraint);
    // 0x06000190  slot 65535  RVA 0x03D5557C
    public static string KeysToString(object[] keys);
    // 0x06000191  slot 65535  RVA 0x03D556C0
    public static string UniqueConstraintViolationText(System.Data.DataColumn[] columns, object[] values);
    // 0x06000192  slot 65535  RVA 0x03D5584C
    public static System.Exception ConstraintViolation(System.Data.DataColumn[] columns, object[] values);
    // 0x06000193  slot 65535  RVA 0x03D55860
    public static System.Exception ConstraintOutOfRange(int index);
    // 0x06000194  slot 65535  RVA 0x03D55900
    public static System.Exception DuplicateConstraint(string constraint);
    // 0x06000195  slot 65535  RVA 0x03D55954
    public static System.Exception DuplicateConstraintName(string constraint);
    // 0x06000196  slot 65535  RVA 0x03D559A8
    public static System.Exception NeededForForeignKeyConstraint(System.Data.UniqueConstraint key, System.Data.ForeignKeyConstraint fk);
    // 0x06000197  slot 65535  RVA 0x03D55A40
    public static System.Exception UniqueConstraintViolation();
    // 0x06000198  slot 65535  RVA 0x03D55A84
    public static System.Exception ConstraintForeignTable();
    // 0x06000199  slot 65535  RVA 0x03D55AC8
    public static System.Exception ConstraintParentValues();
    // 0x0600019A  slot 65535  RVA 0x03D55B0C
    public static System.Exception ConstraintAddFailed(System.Data.DataTable table);
    // 0x0600019B  slot 65535  RVA 0x03D55B68
    public static System.Exception ConstraintRemoveFailed();
    // 0x0600019C  slot 65535  RVA 0x03D55BAC
    public static System.Exception FailedCascadeDelete(string constraint);
    // 0x0600019D  slot 65535  RVA 0x03D55C00
    public static System.Exception FailedCascadeUpdate(string constraint);
    // 0x0600019E  slot 65535  RVA 0x03D55C54
    public static System.Exception FailedClearParentTable(string table, string constraint, string childTable);
    // 0x0600019F  slot 65535  RVA 0x03D55CC0
    public static System.Exception ForeignKeyViolation(string constraint, object[] keys);
    // 0x060001A0  slot 65535  RVA 0x03D55D30
    public static System.Exception RemoveParentRow(System.Data.ForeignKeyConstraint constraint);
    // 0x060001A1  slot 65535  RVA 0x03D55DA0
    public static string MaxLengthViolationText(string columnName);
    // 0x060001A2  slot 65535  RVA 0x03D55DF0
    public static string NotAllowDBNullViolationText(string columnName);
    // 0x060001A3  slot 65535  RVA 0x03D55E40
    public static System.Exception CantAddConstraintToMultipleNestedTable(string tableName);
    // 0x060001A4  slot 65535  RVA 0x03D55E94
    public static System.Exception AutoIncrementAndExpression();
    // 0x060001A5  slot 65535  RVA 0x03D55ED8
    public static System.Exception AutoIncrementAndDefaultValue();
    // 0x060001A6  slot 65535  RVA 0x03D55F1C
    public static System.Exception AutoIncrementSeed();
    // 0x060001A7  slot 65535  RVA 0x03D55F60
    public static System.Exception CantChangeDataType();
    // 0x060001A8  slot 65535  RVA 0x03D55FA4
    public static System.Exception NullDataType();
    // 0x060001A9  slot 65535  RVA 0x03D55FE8
    public static System.Exception ColumnNameRequired();
    // 0x060001AA  slot 65535  RVA 0x03D5602C
    public static System.Exception DefaultValueAndAutoIncrement();
    // 0x060001AB  slot 65535  RVA 0x03D56070
    public static System.Exception DefaultValueDataType(string column, System.Type defaultType, System.Type columnType, System.Exception inner);
    // 0x060001AC  slot 65535  RVA 0x03D5615C
    public static System.Exception DefaultValueColumnDataType(string column, System.Type defaultType, System.Type columnType, System.Exception inner);
    // 0x060001AD  slot 65535  RVA 0x03D56214
    public static System.Exception ExpressionAndUnique();
    // 0x060001AE  slot 65535  RVA 0x03D56258
    public static System.Exception ExpressionAndReadOnly();
    // 0x060001AF  slot 65535  RVA 0x03D5629C
    public static System.Exception ExpressionAndConstraint(System.Data.DataColumn column, System.Data.Constraint constraint);
    // 0x060001B0  slot 65535  RVA 0x03D56324
    public static System.Exception ExpressionInConstraint(System.Data.DataColumn column);
    // 0x060001B1  slot 65535  RVA 0x03D56380
    public static System.Exception ExpressionCircular();
    // 0x060001B2  slot 65535  RVA 0x03D563C4
    public static System.Exception NonUniqueValues(string column);
    // 0x060001B3  slot 65535  RVA 0x03D56418
    public static System.Exception NullKeyValues(string column);
    // 0x060001B4  slot 65535  RVA 0x03D5646C
    public static System.Exception NullValues(string column);
    // 0x060001B5  slot 65535  RVA 0x03D564C0
    public static System.Exception ReadOnlyAndExpression();
    // 0x060001B6  slot 65535  RVA 0x03D56504
    public static System.Exception ReadOnly(string column);
    // 0x060001B7  slot 65535  RVA 0x03D56558
    public static System.Exception UniqueAndExpression();
    // 0x060001B8  slot 65535  RVA 0x03D5659C
    public static System.Exception SetFailed(object value, System.Data.DataColumn column, System.Type type, System.Exception innerException);
    // 0x060001B9  slot 65535  RVA 0x03D5667C
    public static System.Exception CannotSetToNull(System.Data.DataColumn column);
    // 0x060001BA  slot 65535  RVA 0x03D566D8
    public static System.Exception LongerThanMaxLength(System.Data.DataColumn column);
    // 0x060001BB  slot 65535  RVA 0x03D56734
    public static System.Exception CannotSetMaxLength(System.Data.DataColumn column, int value);
    // 0x060001BC  slot 65535  RVA 0x03D567F0
    public static System.Exception CannotSetMaxLength2(System.Data.DataColumn column);
    // 0x060001BD  slot 65535  RVA 0x03D5684C
    public static System.Exception CannotSetSimpleContentType(string columnName, System.Type type);
    // 0x060001BE  slot 65535  RVA 0x03D568B0
    public static System.Exception CannotSetSimpleContent(string columnName, System.Type type);
    // 0x060001BF  slot 65535  RVA 0x03D56914
    public static System.Exception CannotChangeNamespace(string columnName);
    // 0x060001C0  slot 65535  RVA 0x03D56968
    public static System.Exception HasToBeStringType(System.Data.DataColumn column);
    // 0x060001C1  slot 65535  RVA 0x03D569C4
    public static System.Exception AutoIncrementCannotSetIfHasData(string typeName);
    // 0x060001C2  slot 65535  RVA 0x03D56A18
    public static System.Exception INullableUDTwithoutStaticNull(string typeName);
    // 0x060001C3  slot 65535  RVA 0x03D56A6C
    public static System.Exception IComparableNotImplemented(string typeName);
    // 0x060001C4  slot 65535  RVA 0x03D56AC0
    public static System.Exception UDTImplementsIChangeTrackingButnotIRevertible(string typeName);
    // 0x060001C5  slot 65535  RVA 0x03D56B14
    public static System.Exception InvalidDataColumnMapping(System.Type type);
    // 0x060001C6  slot 65535  RVA 0x03D56B88
    public static System.Exception CannotSetDateTimeModeForNonDateTimeColumns();
    // 0x060001C7  slot 65535  RVA 0x03D50FB4
    public static System.Exception InvalidDateTimeMode(System.Data.DataSetDateTime mode);
    // 0x060001C8  slot 65535  RVA 0x03D56BCC
    public static System.Exception CantChangeDateTimeMode(System.Data.DataSetDateTime oldValue, System.Data.DataSetDateTime newValue);
    // 0x060001C9  slot 65535  RVA 0x03D56CB0
    public static System.Exception ColumnTypeNotSupported();
    // 0x060001CA  slot 65535  RVA 0x03D56D24
    public static System.Exception SetFailed(string name);
    // 0x060001CB  slot 65535  RVA 0x03D4D21C
    public static System.Exception CanNotUse();
    // 0x060001CC  slot 65535  RVA 0x03D4B198
    public static System.Exception SetIListObject();
    // 0x060001CD  slot 65535  RVA 0x03D4B5EC
    public static System.Exception AddNewNotAllowNull();
    // 0x060001CE  slot 65535  RVA 0x03D4B704
    public static System.Exception NotOpen();
    // 0x060001CF  slot 65535  RVA 0x03D56D78
    public static System.Exception CreateChildView();
    // 0x060001D0  slot 65535  RVA 0x03D4BEA0
    public static System.Exception CanNotDelete();
    // 0x060001D1  slot 65535  RVA 0x03D4C578
    public static System.Exception GetElementIndex(int index);
    // 0x060001D2  slot 65535  RVA 0x03D4C008
    public static System.Exception AddExternalObject();
    // 0x060001D3  slot 65535  RVA 0x03D4C078
    public static System.Exception CanNotClear();
    // 0x060001D4  slot 65535  RVA 0x03D4C268
    public static System.Exception InsertExternalObject();
    // 0x060001D5  slot 65535  RVA 0x03D4C3DC
    public static System.Exception RemoveExternalObject();
    // 0x060001D6  slot 65535  RVA 0x03D56DBC
    public static System.Exception KeyTableMismatch();
    // 0x060001D7  slot 65535  RVA 0x03D56E00
    public static System.Exception KeyNoColumns();
    // 0x060001D8  slot 65535  RVA 0x03D56E44
    public static System.Exception KeyTooManyColumns(int cols);
    // 0x060001D9  slot 65535  RVA 0x03D56EE4
    public static System.Exception KeyDuplicateColumns(string columnName);
    // 0x060001DA  slot 65535  RVA 0x03D56F38
    public static System.Exception RelationDataSetMismatch();
    // 0x060001DB  slot 65535  RVA 0x03D56F7C
    public static System.Exception ColumnsTypeMismatch();
    // 0x060001DC  slot 65535  RVA 0x03D56FC0
    public static System.Exception KeyLengthMismatch();
    // 0x060001DD  slot 65535  RVA 0x03D57004
    public static System.Exception KeyLengthZero();
    // 0x060001DE  slot 65535  RVA 0x03D57048
    public static System.Exception ForeignRelation();
    // 0x060001DF  slot 65535  RVA 0x03D5708C
    public static System.Exception KeyColumnsIdentical();
    // 0x060001E0  slot 65535  RVA 0x03D570D0
    public static System.Exception RelationForeignTable(string t1, string t2);
    // 0x060001E1  slot 65535  RVA 0x03D57134
    public static System.Exception GetParentRowTableMismatch(string t1, string t2);
    // 0x060001E2  slot 65535  RVA 0x03D57198
    public static System.Exception SetParentRowTableMismatch(string t1, string t2);
    // 0x060001E3  slot 65535  RVA 0x03D571FC
    public static System.Exception RelationForeignRow();
    // 0x060001E4  slot 65535  RVA 0x03D57240
    public static System.Exception RelationNestedReadOnly();
    // 0x060001E5  slot 65535  RVA 0x03D57284
    public static System.Exception TableCantBeNestedInTwoTables(string tableName);
    // 0x060001E6  slot 65535  RVA 0x03D572D8
    public static System.Exception LoopInNestedRelations(string tableName);
    // 0x060001E7  slot 65535  RVA 0x03D5732C
    public static System.Exception RelationDoesNotExist();
    // 0x060001E8  slot 65535  RVA 0x03D57370
    public static System.Exception ParentOrChildColumnsDoNotHaveDataSet();
    // 0x060001E9  slot 65535  RVA 0x03D573B4
    public static System.Exception InValidNestedRelation(string childTableName);
    // 0x060001EA  slot 65535  RVA 0x03D57408
    public static System.Exception InvalidParentNamespaceinNestedRelation(string childTableName);
    // 0x060001EB  slot 65535  RVA 0x03D5745C
    public static System.Exception RowNotInTheDataSet();
    // 0x060001EC  slot 65535  RVA 0x03D574A0
    public static System.Exception RowNotInTheTable();
    // 0x060001ED  slot 65535  RVA 0x03D574E4
    public static System.Exception EditInRowChanging();
    // 0x060001EE  slot 65535  RVA 0x03D57528
    public static System.Exception EndEditInRowChanging();
    // 0x060001EF  slot 65535  RVA 0x03D5756C
    public static System.Exception BeginEditInRowChanging();
    // 0x060001F0  slot 65535  RVA 0x03D575B0
    public static System.Exception CancelEditInRowChanging();
    // 0x060001F1  slot 65535  RVA 0x03D575F4
    public static System.Exception DeleteInRowDeleting();
    // 0x060001F2  slot 65535  RVA 0x03D57638
    public static System.Exception ValueArrayLength();
    // 0x060001F3  slot 65535  RVA 0x03D5767C
    public static System.Exception NoCurrentData();
    // 0x060001F4  slot 65535  RVA 0x03D576C0
    public static System.Exception NoOriginalData();
    // 0x060001F5  slot 65535  RVA 0x03D57704
    public static System.Exception NoProposedData();
    // 0x060001F6  slot 65535  RVA 0x03D57748
    public static System.Exception RowRemovedFromTheTable();
    // 0x060001F7  slot 65535  RVA 0x03D5778C
    public static System.Exception DeletedRowInaccessible();
    // 0x060001F8  slot 65535  RVA 0x03D577D0
    public static System.Exception RowAlreadyDeleted();
    // 0x060001F9  slot 65535  RVA 0x03D57814
    public static System.Exception RowEmpty();
    // 0x060001FA  slot 65535  RVA 0x03D57858
    public static System.Exception InvalidRowVersion();
    // 0x060001FB  slot 65535  RVA 0x03D4C4D8
    public static System.Exception RowOutOfRange(int index);
    // 0x060001FC  slot 65535  RVA 0x03D5789C
    public static System.Exception RowInsertTwice(int index, string tableName);
    // 0x060001FD  slot 65535  RVA 0x03D5794C
    public static System.Exception RowInsertMissing(string tableName);
    // 0x060001FE  slot 65535  RVA 0x03D579A0
    public static System.Exception RowAlreadyRemoved();
    // 0x060001FF  slot 65535  RVA 0x03D579E4
    public static System.Exception MultipleParents();
    // 0x06000200  slot 65535  RVA 0x03D57A28
    public static System.Exception InvalidRowState(System.Data.DataRowState state);
    // 0x06000201  slot 65535  RVA 0x03D57A74
    public static System.Exception InvalidRowBitPattern();
    // 0x06000202  slot 65535  RVA 0x03D57AB8
    internal static System.Exception SetDataSetNameToEmpty();
    // 0x06000203  slot 65535  RVA 0x03D57AFC
    internal static System.Exception SetDataSetNameConflicting(string name);
    // 0x06000204  slot 65535  RVA 0x03D57B50
    public static System.Exception DataSetUnsupportedSchema(string ns);
    // 0x06000205  slot 65535  RVA 0x03D57BA4
    public static System.Exception MergeMissingDefinition(string obj);
    // 0x06000206  slot 65535  RVA 0x03D57BF8
    public static System.Exception TablesInDifferentSets();
    // 0x06000207  slot 65535  RVA 0x03D57C3C
    public static System.Exception RelationAlreadyExists();
    // 0x06000208  slot 65535  RVA 0x03D57C80
    public static System.Exception RowAlreadyInOtherCollection();
    // 0x06000209  slot 65535  RVA 0x03D57CC4
    public static System.Exception RowAlreadyInTheCollection();
    // 0x0600020A  slot 65535  RVA 0x03D57D08
    public static System.Exception RecordStateRange();
    // 0x0600020B  slot 65535  RVA 0x03D57D4C
    public static System.Exception IndexKeyLength(int length, int keyLength);
    // 0x0600020C  slot 65535  RVA 0x03D57E44
    public static System.Exception RemovePrimaryKey(System.Data.DataTable table);
    // 0x0600020D  slot 65535  RVA 0x03D57EC8
    public static System.Exception RelationAlreadyInOtherDataSet();
    // 0x0600020E  slot 65535  RVA 0x03D57F0C
    public static System.Exception RelationAlreadyInTheDataSet();
    // 0x0600020F  slot 65535  RVA 0x03D57F50
    public static System.Exception RelationNotInTheDataSet(string relation);
    // 0x06000210  slot 65535  RVA 0x03D57FA4
    public static System.Exception RelationOutOfRange(object index);
    // 0x06000211  slot 65535  RVA 0x03D58038
    public static System.Exception DuplicateRelation(string relation);
    // 0x06000212  slot 65535  RVA 0x03D5808C
    public static System.Exception RelationTableNull();
    // 0x06000213  slot 65535  RVA 0x03D580D0
    public static System.Exception RelationDataSetNull();
    // 0x06000214  slot 65535  RVA 0x03D58114
    public static System.Exception RelationTableWasRemoved();
    // 0x06000215  slot 65535  RVA 0x03D58158
    public static System.Exception ParentTableMismatch();
    // 0x06000216  slot 65535  RVA 0x03D5819C
    public static System.Exception ChildTableMismatch();
    // 0x06000217  slot 65535  RVA 0x03D581E0
    public static System.Exception EnforceConstraint();
    // 0x06000218  slot 65535  RVA 0x03D58224
    public static System.Exception CaseLocaleMismatch();
    // 0x06000219  slot 65535  RVA 0x03D58268
    public static System.Exception CannotChangeCaseLocale();
    // 0x0600021A  slot 65535  RVA 0x03D58270
    public static System.Exception CannotChangeCaseLocale(System.Exception innerException);
    // 0x0600021B  slot 65535  RVA 0x03D582BC
    public static System.Exception InvalidRemotingFormat(System.Data.SerializationFormat mode);
    // 0x0600021C  slot 65535  RVA 0x03D58308
    public static System.Exception TableForeignPrimaryKey();
    // 0x0600021D  slot 65535  RVA 0x03D5834C
    public static System.Exception TableCannotAddToSimpleContent();
    // 0x0600021E  slot 65535  RVA 0x03D58390
    public static System.Exception NoTableName();
    // 0x0600021F  slot 65535  RVA 0x03D583D4
    public static System.Exception MultipleTextOnlyColumns();
    // 0x06000220  slot 65535  RVA 0x03D58418
    public static System.Exception InvalidSortString(string sort);
    // 0x06000221  slot 65535  RVA 0x03D498E8
    public static System.Exception DuplicateTableName(string table);
    // 0x06000222  slot 65535  RVA 0x03D5846C
    public static System.Exception DuplicateTableName2(string table, string ns);
    // 0x06000223  slot 65535  RVA 0x03D584D0
    public static System.Exception SelfnestedDatasetConflictingName(string table);
    // 0x06000224  slot 65535  RVA 0x03D48610
    public static System.Exception DatasetConflictingName(string table);
    // 0x06000225  slot 65535  RVA 0x03D485CC
    public static System.Exception TableAlreadyInOtherDataSet();
    // 0x06000226  slot 65535  RVA 0x03D48588
    public static System.Exception TableAlreadyInTheDataSet();
    // 0x06000227  slot 65535  RVA 0x03D47544
    public static System.Exception TableOutOfRange(int index);
    // 0x06000228  slot 65535  RVA 0x03D49074
    public static System.Exception TableNotInTheDataSet(string table);
    // 0x06000229  slot 65535  RVA 0x03D490C8
    public static System.Exception TableInRelation();
    // 0x0600022A  slot 65535  RVA 0x03D4910C
    public static System.Exception TableInConstraint(System.Data.DataTable table, System.Data.Constraint constraint);
    // 0x0600022B  slot 65535  RVA 0x03D58524
    public static System.Exception CanNotSerializeDataTableHierarchy();
    // 0x0600022C  slot 65535  RVA 0x03D58568
    public static System.Exception CanNotRemoteDataTable();
    // 0x0600022D  slot 65535  RVA 0x03D585AC
    public static System.Exception CanNotSetRemotingFormat();
    // 0x0600022E  slot 65535  RVA 0x03D585F0
    public static System.Exception CanNotSerializeDataTableWithEmptyName();
    // 0x0600022F  slot 65535  RVA 0x03D58634
    public static System.Exception TableNotFound(string tableName);
    // 0x06000230  slot 65535  RVA 0x03D4F344
    public static System.Exception AggregateException(System.Data.AggregateType aggregateType, System.Type type);
    // 0x06000231  slot 65535  RVA 0x03D58688
    public static System.Exception InvalidStorageType(System.TypeCode typecode);
    // 0x06000232  slot 65535  RVA 0x03D58734
    public static System.Exception RangeArgument(int min, int max);
    // 0x06000233  slot 65535  RVA 0x03D587F8
    public static System.Exception NullRange();
    // 0x06000234  slot 65535  RVA 0x03D5883C
    public static System.Exception NegativeMinimumCapacity();
    // 0x06000235  slot 65535  RVA 0x03D58880
    public static System.Exception ProblematicChars(char charValue);
    // 0x06000236  slot 65535  RVA 0x03D5896C
    public static System.Exception StorageSetFailed();
    // 0x06000237  slot 65535  RVA 0x03D589B0
    public static System.Exception SimpleTypeNotSupported();
    // 0x06000238  slot 65535  RVA 0x03D589F4
    public static System.Exception MissingAttribute(string attribute);
    // 0x06000239  slot 65535  RVA 0x03D58A48
    public static System.Exception MissingAttribute(string element, string attribute);
    // 0x0600023A  slot 65535  RVA 0x03D58AAC
    public static System.Exception InvalidAttributeValue(string name, string value);
    // 0x0600023B  slot 65535  RVA 0x03D58B10
    public static System.Exception AttributeValues(string name, string value1, string value2);
    // 0x0600023C  slot 65535  RVA 0x03D58B7C
    public static System.Exception ElementTypeNotFound(string name);
    // 0x0600023D  slot 65535  RVA 0x03D58BD0
    public static System.Exception RelationParentNameMissing(string rel);
    // 0x0600023E  slot 65535  RVA 0x03D58C24
    public static System.Exception RelationChildNameMissing(string rel);
    // 0x0600023F  slot 65535  RVA 0x03D58C78
    public static System.Exception RelationTableKeyMissing(string rel);
    // 0x06000240  slot 65535  RVA 0x03D58CCC
    public static System.Exception RelationChildKeyMissing(string rel);
    // 0x06000241  slot 65535  RVA 0x03D58D20
    public static System.Exception UndefinedDatatype(string name);
    // 0x06000242  slot 65535  RVA 0x03D58D74
    public static System.Exception DatatypeNotDefined();
    // 0x06000243  slot 65535  RVA 0x03D58DB8
    public static System.Exception MismatchKeyLength();
    // 0x06000244  slot 65535  RVA 0x03D58DFC
    public static System.Exception InvalidField(string name);
    // 0x06000245  slot 65535  RVA 0x03D58E50
    public static System.Exception InvalidSelector(string name);
    // 0x06000246  slot 65535  RVA 0x03D58EA4
    public static System.Exception CircularComplexType(string name);
    // 0x06000247  slot 65535  RVA 0x03D58EF8
    public static System.Exception CannotInstantiateAbstract(string name);
    // 0x06000248  slot 65535  RVA 0x03D58F4C
    public static System.Exception InvalidKey(string name);
    // 0x06000249  slot 65535  RVA 0x03D58FA0
    public static System.Exception DiffgramMissingTable(string name);
    // 0x0600024A  slot 65535  RVA 0x03D58FF4
    public static System.Exception DiffgramMissingSQL();
    // 0x0600024B  slot 65535  RVA 0x03D59038
    public static System.Exception DuplicateConstraintRead(string str);
    // 0x0600024C  slot 65535  RVA 0x03D5908C
    public static System.Exception ColumnTypeConflict(string name);
    // 0x0600024D  slot 65535  RVA 0x03D590E0
    public static System.Exception CannotConvert(string name, string type);
    // 0x0600024E  slot 65535  RVA 0x03D59144
    public static System.Exception MissingRefer(string name);
    // 0x0600024F  slot 65535  RVA 0x03D591C8
    public static System.Exception InvalidPrefix(string name);
    // 0x06000250  slot 65535  RVA 0x03D5921C
    public static System.Exception CanNotDeserializeObjectType();
    // 0x06000251  slot 65535  RVA 0x03D59260
    public static System.Exception IsDataSetAttributeMissingInSchema();
    // 0x06000252  slot 65535  RVA 0x03D592A4
    public static System.Exception TooManyIsDataSetAtributeInSchema();
    // 0x06000253  slot 65535  RVA 0x03D592E8
    public static System.Exception NestedCircular(string name);
    // 0x06000254  slot 65535  RVA 0x03D5933C
    public static System.Exception MultipleParentRows(string tableQName);
    // 0x06000255  slot 65535  RVA 0x03D59390
    public static System.Exception PolymorphismNotSupported(string typeName);
    // 0x06000256  slot 65535  RVA 0x03D593E4
    public static System.Exception DataTableInferenceNotSupported();
    // 0x06000257  slot 65535  RVA 0x03D59428
    internal static void ThrowMultipleTargetConverter(System.Exception innerException);
    // 0x06000258  slot 65535  RVA 0x03D59488
    public static System.Exception DuplicateDeclaration(string name);
    // 0x06000259  slot 65535  RVA 0x03D594DC
    public static System.Exception FoundEntity();
    // 0x0600025A  slot 65535  RVA 0x03D59520
    public static System.Exception MergeFailed(string name);
    // 0x0600025B  slot 65535  RVA 0x03D59524
    public static System.Exception ConvertFailed(System.Type type1, System.Type type2);
    // 0x0600025C  slot 65535  RVA 0x03D595C4
    internal static System.Exception InvalidDuplicateNamedSimpleTypeDelaration(string stName, string errorStr);
    // 0x0600025D  slot 65535  RVA 0x03D59628
    internal static System.Exception InternalRBTreeError(System.Data.RBTreeError internalError);
    // 0x0600025E  slot 65535  RVA 0x03D596B0
    public static System.Exception EnumeratorModified();
  }
}

namespace System.Data
{
  // token 0x02000024
  internal sealed struct DataKey
  {
    // 0x04000061
    System.Data.DataColumn[] _columns;
    // 0x0600025F  slot 65535  RVA 0x036556A8
    internal void .ctor(System.Data.DataColumn[] columns, bool copyColumns);
    // 0x06000260  slot 65535  RVA 0x0365596C
    internal System.Data.DataColumn[] get_ColumnsReference();
    // 0x06000261  slot 65535  RVA 0x03655974
    internal bool get_HasValue();
    // 0x06000262  slot 65535  RVA 0x03655984
    internal System.Data.DataTable get_Table();
    // 0x06000263  slot 65535  RVA 0x036558C0
    internal void CheckState();
    // 0x06000264  slot 65535  RVA 0x036559C0
    internal bool ColumnsEqual(System.Data.DataKey key);
    // 0x06000265  slot 65535  RVA 0x036559C8
    internal static bool ColumnsEqual(System.Data.DataColumn[] column1, System.Data.DataColumn[] column2);
    // 0x06000266  slot 65535  RVA 0x0365346C
    internal bool ContainsColumn(System.Data.DataColumn column);
    // 0x06000267  slot 2  RVA 0x03655AD4
    public virtual int GetHashCode();
    // 0x06000268  slot 0  RVA 0x03655B44
    public virtual bool Equals(object value);
    // 0x06000269  slot 65535  RVA 0x03655BC8
    internal bool Equals(System.Data.DataKey value);
    // 0x0600026A  slot 65535  RVA 0x03655C8C
    internal string[] GetColumnNames();
    // 0x0600026B  slot 65535  RVA 0x03655D80
    internal System.Data.IndexField[] GetIndexDesc();
    // 0x0600026C  slot 65535  RVA 0x03655E64
    internal object[] GetKeyValues(int record);
    // 0x0600026D  slot 65535  RVA 0x03655F68
    internal System.Data.Index GetSortIndex();
    // 0x0600026E  slot 65535  RVA 0x03655F70
    internal System.Data.Index GetSortIndex(System.Data.DataViewRowState recordStates);
    // 0x0600026F  slot 65535  RVA 0x03655FD4
    internal bool RecordsEqual(int record1, int record2);
    // 0x06000270  slot 65535  RVA 0x03656068
    internal System.Data.DataColumn[] ToArray();
    // 0x17000054
    public T ColumnsReference { get; set; }
    // 0x17000055
    public T HasValue { get; set; }
    // 0x17000056
    public T Table { get; set; }
  }
}

namespace System.Data
{
  // token 0x02000025
  public class DataRelation
  {
    // 0x04000062
    System.Data.DataSet _dataSet;
    // 0x04000063
    System.Data.PropertyCollection _extendedProperties;
    // 0x04000064
    string _relationName;
    // 0x04000065
    System.Data.DataKey _childKey;
    // 0x04000066
    System.Data.DataKey _parentKey;
    // 0x04000067
    System.Data.UniqueConstraint _parentKeyConstraint;
    // 0x04000068
    System.Data.ForeignKeyConstraint _childKeyConstraint;
    // 0x04000069
    string[] _parentColumnNames;
    // 0x0400006A
    string[] _childColumnNames;
    // 0x0400006B
    string _parentTableName;
    // 0x0400006C
    string _childTableName;
    // 0x0400006D
    string _parentTableNamespace;
    // 0x0400006E
    string _childTableNamespace;
    // 0x0400006F
    bool _nested;
    // 0x04000070
    bool _createConstraints;
    // 0x04000071
    bool _checkMultipleNested;
    // 0x04000072
    int s_objectTypeCount;
    // 0x04000073
    int _objectID;
    // 0x04000074
    System.ComponentModel.PropertyChangedEventHandler PropertyChanging;
    // 0x06000271  slot 65535  RVA 0x03656154
    public void .ctor(string relationName, System.Data.DataColumn parentColumn, System.Data.DataColumn childColumn, bool createConstraints);
    // 0x06000272  slot 65535  RVA 0x0365663C
    public void .ctor(string relationName, System.Data.DataColumn[] parentColumns, System.Data.DataColumn[] childColumns);
    // 0x06000273  slot 65535  RVA 0x03656644
    public void .ctor(string relationName, System.Data.DataColumn[] parentColumns, System.Data.DataColumn[] childColumns, bool createConstraints);
    // 0x06000274  slot 65535  RVA 0x03656708
    public void .ctor(string relationName, string parentTableName, string childTableName, string[] parentColumnNames, string[] childColumnNames, bool nested);
    // 0x06000275  slot 65535  RVA 0x036567DC
    public void .ctor(string relationName, string parentTableName, string parentTableNamespace, string childTableName, string childTableNamespace, string[] parentColumnNames, string[] childColumnNames, bool nested);
    // 0x06000276  slot 4  RVA 0x036568C4
    public virtual System.Data.DataColumn[] get_ChildColumns();
    // 0x06000277  slot 65535  RVA 0x036569F8
    internal System.Data.DataColumn[] get_ChildColumnsReference();
    // 0x06000278  slot 65535  RVA 0x036534D4
    internal System.Data.DataKey get_ChildKey();
    // 0x06000279  slot 5  RVA 0x03656A1C
    public virtual System.Data.DataTable get_ChildTable();
    // 0x0600027A  slot 6  RVA 0x03656A40
    public virtual System.Data.DataSet get_DataSet();
    // 0x0600027B  slot 65535  RVA 0x03656A64
    internal string[] get_ParentColumnNames();
    // 0x0600027C  slot 65535  RVA 0x03656A6C
    internal string[] get_ChildColumnNames();
    // 0x0600027D  slot 65535  RVA 0x03656A74
    private static bool IsKeyNull(object[] values);
    // 0x0600027E  slot 65535  RVA 0x03656B44
    internal static System.Data.DataRow[] GetChildRows(System.Data.DataKey parentKey, System.Data.DataKey childKey, System.Data.DataRow parentRow, System.Data.DataRowVersion version);
    // 0x0600027F  slot 65535  RVA 0x03656C14
    internal static System.Data.DataRow[] GetParentRows(System.Data.DataKey parentKey, System.Data.DataKey childKey, System.Data.DataRow childRow, System.Data.DataRowVersion version);
    // 0x06000280  slot 65535  RVA 0x03656CB4
    internal static System.Data.DataRow GetParentRow(System.Data.DataKey parentKey, System.Data.DataKey childKey, System.Data.DataRow childRow, System.Data.DataRowVersion version);
    // 0x06000281  slot 65535  RVA 0x03656EA0
    internal void SetDataSet(System.Data.DataSet dataSet);
    // 0x06000282  slot 7  RVA 0x03656EB4
    public virtual System.Data.DataColumn[] get_ParentColumns();
    // 0x06000283  slot 65535  RVA 0x03656ED8
    internal System.Data.DataColumn[] get_ParentColumnsReference();
    // 0x06000284  slot 65535  RVA 0x036534F8
    internal System.Data.DataKey get_ParentKey();
    // 0x06000285  slot 8  RVA 0x03656EE0
    public virtual System.Data.DataTable get_ParentTable();
    // 0x06000286  slot 9  RVA 0x03656F04
    public virtual string get_RelationName();
    // 0x06000287  slot 65535  RVA 0x03656F28
    internal void CheckNamespaceValidityForNestedRelations(string ns);
    // 0x06000288  slot 65535  RVA 0x03657298
    internal void CheckNestedRelations();
    // 0x06000289  slot 10  RVA 0x0365763C
    public virtual bool get_Nested();
    // 0x0600028A  slot 11  RVA 0x03657660
    public virtual void set_Nested(bool value);
    // 0x0600028B  slot 12  RVA 0x03658C0C
    public virtual System.Data.UniqueConstraint get_ParentKeyConstraint();
    // 0x0600028C  slot 65535  RVA 0x03658C30
    internal void SetParentKeyConstraint(System.Data.UniqueConstraint value);
    // 0x0600028D  slot 13  RVA 0x03658C38
    public virtual System.Data.ForeignKeyConstraint get_ChildKeyConstraint();
    // 0x0600028E  slot 65535  RVA 0x03658C5C
    public System.Data.PropertyCollection get_ExtendedProperties();
    // 0x0600028F  slot 65535  RVA 0x03658CC4
    internal bool get_CheckMultipleNested();
    // 0x06000290  slot 65535  RVA 0x03658CCC
    internal void set_CheckMultipleNested(bool value);
    // 0x06000291  slot 65535  RVA 0x03658CD8
    internal void SetChildKeyConstraint(System.Data.ForeignKeyConstraint value);
    // 0x06000292  slot 65535  RVA 0x03658CE0
    internal void CheckState();
    // 0x06000293  slot 65535  RVA 0x036568E8
    protected void CheckStateForProperty();
    // 0x06000294  slot 65535  RVA 0x03656360
    private void Create(string relationName, System.Data.DataColumn[] parentColumns, System.Data.DataColumn[] childColumns, bool createConstraints);
    // 0x06000295  slot 65535  RVA 0x03658F24
    internal System.Data.DataRelation Clone(System.Data.DataSet destination);
    // 0x06000296  slot 65535  RVA 0x0365954C
    protected internal void OnPropertyChanging(System.ComponentModel.PropertyChangedEventArgs pcevent);
    // 0x06000297  slot 65535  RVA 0x03658ABC
    protected internal void RaisePropertyChanging(string name);
    // 0x06000298  slot 3  RVA 0x0365962C
    public virtual string ToString();
    // 0x06000299  slot 65535  RVA 0x0365862C
    internal void ValidateMultipleNestedRelations();
    // 0x0600029A  slot 65535  RVA 0x03659638
    private bool IsAutoGenerated(System.Data.DataColumn col);
    // 0x0600029B  slot 65535  RVA 0x03659820
    internal int get_ObjectID();
    // 0x17000057
    public T ChildColumns { get; set; }
    // 0x17000058
    public T ChildColumnsReference { get; set; }
    // 0x17000059
    public T ChildKey { get; set; }
    // 0x1700005A
    public T ChildTable { get; set; }
    // 0x1700005B
    public T DataSet { get; set; }
    // 0x1700005C
    public T ParentColumnNames { get; set; }
    // 0x1700005D
    public T ChildColumnNames { get; set; }
    // 0x1700005E
    public FieldType ParentColumns { get; set; }
    // 0x1700005F
    public FieldType ParentColumnsReference { get; set; }
    // 0x17000060
    public FieldType ParentKey { get; set; }
    // 0x17000061
    public FieldType ParentTable { get; set; }
    // 0x17000062
    public ReturnType RelationName { get; set; }
    // 0x17000063
    public ReturnType Nested { get; set; }
    // 0x17000064
    public T ParentKeyConstraint { get; set; }
    // 0x17000065
    public FieldType ChildKeyConstraint { get; set; }
    // 0x17000066
    public FieldType ExtendedProperties { get; set; }
    // 0x17000067
    public FieldType CheckMultipleNested { get; set; }
    // 0x17000068
    public T ObjectID { get; set; }
  }
}

  // token 0x02000027
  internal sealed class DataTableRelationCollection : System.Data.DataRelationCollection
  {
    // 0x0400007B
    System.Data.DataTable _table;
    // 0x0400007C
    System.Collections.ArrayList _relations;
    // 0x0400007D
    bool _fParentCollection;
    // 0x0400007E
    System.ComponentModel.CollectionChangeEventHandler RelationPropertyChanged;
    // 0x060002B1  slot 65535  RVA 0x04F00930
    internal void .ctor(System.Data.DataTable table, bool fParentCollection);
    // 0x060002B2  slot 12  RVA 0x04F009DC
    protected virtual System.Collections.ArrayList get_List();
    // 0x060002B3  slot 65535  RVA 0x04F009E4
    private void EnsureDataSet();
    // 0x060002B4  slot 18  RVA 0x04F00A34
    protected virtual System.Data.DataSet GetDataSet();
    // 0x060002B5  slot 13  RVA 0x04F00A64
    public virtual System.Data.DataRelation get_Item(int index);
    // 0x060002B6  slot 14  RVA 0x04F00B68
    public virtual System.Data.DataRelation get_Item(string name);
    // 0x060002B7  slot 65535  RVA 0x04F00C64
    internal void add_RelationPropertyChanged(System.ComponentModel.CollectionChangeEventHandler value);
    // 0x060002B8  slot 65535  RVA 0x04F00D04
    internal void remove_RelationPropertyChanged(System.ComponentModel.CollectionChangeEventHandler value);
    // 0x060002B9  slot 65535  RVA 0x04F00DA4
    private void AddCache(System.Data.DataRelation relation);
    // 0x060002BA  slot 15  RVA 0x04F00DFC
    protected virtual void AddCore(System.Data.DataRelation relation);
    // 0x060002BB  slot 65535  RVA 0x04F00EC4
    private void RemoveCache(System.Data.DataRelation relation);
    // 0x060002BC  slot 21  RVA 0x04F00FA8
    protected virtual void RemoveCore(System.Data.DataRelation relation);
    // 0x1700006C
    public T List { get; set; }
    // 0x1700006D
    public T Item { get; set; }
    // 0x1700006E
    public T Item { get; set; }
    // 0x14000004
    public event System.ComponentModel.CollectionChangeEventHandler RelationPropertyChanged;
  }

  // token 0x02000028
  internal sealed class DataSetRelationCollection : System.Data.DataRelationCollection
  {
    // 0x0400007F
    System.Data.DataSet _dataSet;
    // 0x04000080
    System.Collections.ArrayList _relations;
    // 0x04000081
    System.Data.DataRelation[] _delayLoadingRelations;
    // 0x060002BD  slot 65535  RVA 0x04EFFE4C
    internal void .ctor(System.Data.DataSet dataSet);
    // 0x060002BE  slot 12  RVA 0x04EFFEEC
    protected virtual System.Collections.ArrayList get_List();
    // 0x060002BF  slot 16  RVA 0x04EFFEF4
    public virtual void Clear();
    // 0x060002C0  slot 18  RVA 0x04EFFF38
    protected virtual System.Data.DataSet GetDataSet();
    // 0x060002C1  slot 13  RVA 0x04EFFF40
    public virtual System.Data.DataRelation get_Item(int index);
    // 0x060002C2  slot 14  RVA 0x04F00044
    public virtual System.Data.DataRelation get_Item(string name);
    // 0x060002C3  slot 15  RVA 0x04F00140
    protected virtual void AddCore(System.Data.DataRelation relation);
    // 0x060002C4  slot 21  RVA 0x04F006E4
    protected virtual void RemoveCore(System.Data.DataRelation relation);
    // 0x1700006F
    public T List { get; set; }
    // 0x17000070
    public T Item { get; set; }
    // 0x17000071
    public T Item { get; set; }
  }

namespace System.Data
{
  // token 0x02000026
  public interface DataRelationCollection : System.Data.InternalDataCollectionBase
  {
    // 0x04000075
    System.Data.DataRelation _inTransition;
    // 0x04000076
    int _defaultNameIndex;
    // 0x04000077
    System.ComponentModel.CollectionChangeEventHandler _onCollectionChangedDelegate;
    // 0x04000078
    System.ComponentModel.CollectionChangeEventHandler _onCollectionChangingDelegate;
    // 0x04000079
    int s_objectTypeCount;
    // 0x0400007A
    int _objectID;
    // 0x0600029C  slot 65535  RVA 0x03659828
    internal int get_ObjectID();
    // 0x0600029D  slot 13  no body
    public virtual System.Data.DataRelation get_Item(int index);
    // 0x0600029E  slot 14  no body
    public virtual System.Data.DataRelation get_Item(string name);
    // 0x0600029F  slot 65535  RVA 0x03659830
    public void Add(System.Data.DataRelation relation);
    // 0x060002A0  slot 15  RVA 0x03659A8C
    protected virtual void AddCore(System.Data.DataRelation relation);
    // 0x060002A1  slot 65535  RVA 0x03659D40
    public void add_CollectionChanged(System.ComponentModel.CollectionChangeEventHandler value);
    // 0x060002A2  slot 65535  RVA 0x03659E34
    public void remove_CollectionChanged(System.ComponentModel.CollectionChangeEventHandler value);
    // 0x060002A3  slot 65535  RVA 0x03659F28
    internal string AssignName();
    // 0x060002A4  slot 16  RVA 0x0365A024
    public virtual void Clear();
    // 0x060002A5  slot 17  RVA 0x0365A25C
    public virtual bool Contains(string name);
    // 0x060002A6  slot 65535  RVA 0x0365A278
    internal int InternalIndexOf(string name);
    // 0x060002A7  slot 18  no body
    protected virtual System.Data.DataSet GetDataSet();
    // 0x060002A8  slot 65535  RVA 0x03659F58
    private string MakeName(int index);
    // 0x060002A9  slot 19  RVA 0x0365A3FC
    protected virtual void OnCollectionChanged(System.ComponentModel.CollectionChangeEventArgs ccevent);
    // 0x060002AA  slot 20  RVA 0x0365A4DC
    protected virtual void OnCollectionChanging(System.ComponentModel.CollectionChangeEventArgs ccevent);
    // 0x060002AB  slot 65535  RVA 0x0365A5BC
    internal void RegisterName(string name);
    // 0x060002AC  slot 65535  RVA 0x0365A794
    public void Remove(System.Data.DataRelation relation);
    // 0x060002AD  slot 65535  RVA 0x0365A934
    public void RemoveAt(int index);
    // 0x060002AE  slot 21  RVA 0x0365A9B4
    protected virtual void RemoveCore(System.Data.DataRelation relation);
    // 0x060002AF  slot 65535  RVA 0x0365ABA8
    internal void UnregisterName(string name);
    // 0x060002B0  slot 65535  RVA 0x0365ACE0
    protected void .ctor();
    // 0x17000069
    public T ObjectID { get; set; }
    // 0x1700006A
    public T Item { get; set; }
    // 0x1700006B
    public T Item { get; set; }
    // 0x14000003
    public event System.ComponentModel.CollectionChangeEventHandler CollectionChanged;
  }
}

namespace System.Data
{
  // token 0x02000029
  internal sealed class DataRelationPropertyDescriptor : System.ComponentModel.PropertyDescriptor
  {
    // 0x04000082
    System.Data.DataRelation <Relation>k__BackingField;
    // 0x060002C5  slot 65535  RVA 0x0365AD74
    internal void .ctor(System.Data.DataRelation dataRelation);
    // 0x060002C6  slot 65535  RVA 0x0365ADC4
    internal System.Data.DataRelation get_Relation();
    // 0x060002C7  slot 13  RVA 0x0365ADCC
    public virtual System.Type get_ComponentType();
    // 0x060002C8  slot 15  RVA 0x0365AE44
    public virtual bool get_IsReadOnly();
    // 0x060002C9  slot 16  RVA 0x0365AE4C
    public virtual System.Type get_PropertyType();
    // 0x060002CA  slot 0  RVA 0x0365AEC4
    public virtual bool Equals(object other);
    // 0x060002CB  slot 2  RVA 0x0365AF40
    public virtual int GetHashCode();
    // 0x060002CC  slot 17  RVA 0x0365AF60
    public virtual object GetValue(object component);
    // 0x060002CD  slot 19  RVA 0x0365B000
    public virtual void SetValue(object component, object value);
    // 0x060002CE  slot 20  RVA 0x0365B004
    public virtual bool ShouldSerializeValue(object component);
    // 0x17000072
    public T Relation { get; set; }
    // 0x17000073
    public T ComponentType { get; set; }
    // 0x17000074
    public T IsReadOnly { get; set; }
    // 0x17000075
    public T PropertyType { get; set; }
  }
}

namespace System.Data
{
  // token 0x0200002A
  public class DataRow
  {
    // 0x04000083
    System.Data.DataTable _table;
    // 0x04000084
    System.Data.DataColumnCollection _columns;
    // 0x04000085
    int _oldRecord;
    // 0x04000086
    int _newRecord;
    // 0x04000087
    int _tempRecord;
    // 0x04000088
    long _rowID;
    // 0x04000089
    System.Data.DataRowAction _action;
    // 0x0400008A
    bool _inChangingEvent;
    // 0x0400008B
    bool _inDeletingEvent;
    // 0x0400008C
    bool _inCascade;
    // 0x0400008D
    System.Data.DataColumn _lastChangedColumn;
    // 0x0400008E
    int _countColumnChange;
    // 0x0400008F
    System.Data.DataError _error;
    // 0x04000090
    int _rbTreeNodeId;
    // 0x04000091
    int s_objectTypeCount;
    // 0x04000092
    int _objectID;
    // 0x060002CF  slot 65535  RVA 0x0365B00C
    protected internal void .ctor(System.Data.DataRowBuilder builder);
    // 0x060002D0  slot 65535  RVA 0x0365B0B0
    internal System.Data.DataColumn get_LastChangedColumn();
    // 0x060002D1  slot 65535  RVA 0x0365B0CC
    internal void set_LastChangedColumn(System.Data.DataColumn value);
    // 0x060002D2  slot 65535  RVA 0x0365B0E0
    internal bool get_HasPropertyChanged();
    // 0x060002D3  slot 65535  RVA 0x0365B0F0
    internal int get_RBTreeNodeId();
    // 0x060002D4  slot 65535  RVA 0x0365B0F8
    internal void set_RBTreeNodeId(int value);
    // 0x060002D5  slot 65535  RVA 0x0365B1B4
    public string get_RowError();
    // 0x060002D6  slot 65535  RVA 0x0365B214
    public void set_RowError(string value);
    // 0x060002D7  slot 65535  RVA 0x0365B380
    private void RowErrorChanged();
    // 0x060002D8  slot 65535  RVA 0x0365B3E0
    internal long get_rowID();
    // 0x060002D9  slot 65535  RVA 0x0365B3E8
    internal void set_rowID(long value);
    // 0x060002DA  slot 65535  RVA 0x0365B404
    public System.Data.DataRowState get_RowState();
    // 0x060002DB  slot 65535  RVA 0x0365B648
    public System.Data.DataTable get_Table();
    // 0x060002DC  slot 65535  RVA 0x03658B2C
    internal void CheckForLoops(System.Data.DataRelation rel);
    // 0x060002DD  slot 65535  RVA 0x0365B650
    internal int GetNestedParentCount();
    // 0x060002DE  slot 65535  RVA 0x0365B724
    public void set_Item(string columnName, object value);
    // 0x060002DF  slot 65535  RVA 0x0365B608
    public object get_Item(System.Data.DataColumn column);
    // 0x060002E0  slot 65535  RVA 0x0365B7C0
    public void set_Item(System.Data.DataColumn column, object value);
    // 0x060002E1  slot 65535  RVA 0x0365BE38
    public object get_Item(System.Data.DataColumn column, System.Data.DataRowVersion version);
    // 0x060002E2  slot 65535  RVA 0x0365BEF0
    public void set_ItemArray(object[] value);
    // 0x060002E3  slot 65535  RVA 0x0365C2CC
    public void AcceptChanges();
    // 0x060002E4  slot 65535  RVA 0x0365C648
    public void BeginEdit();
    // 0x060002E5  slot 65535  RVA 0x0365BBDC
    private bool BeginEditInternal();
    // 0x060002E6  slot 65535  RVA 0x0365BCE8
    public void CancelEdit();
    // 0x060002E7  slot 65535  RVA 0x0365BAE4
    private void CheckColumn(System.Data.DataColumn column);
    // 0x060002E8  slot 65535  RVA 0x0365C64C
    internal void CheckInTable();
    // 0x060002E9  slot 65535  RVA 0x0365C68C
    public void Delete();
    // 0x060002EA  slot 65535  RVA 0x0365BD50
    public void EndEdit();
    // 0x060002EB  slot 65535  RVA 0x0365C6FC
    public void SetColumnError(int columnIndex, string error);
    // 0x060002EC  slot 65535  RVA 0x0365C76C
    public void SetColumnError(System.Data.DataColumn column, string error);
    // 0x060002ED  slot 65535  RVA 0x0365C948
    public string GetColumnError(System.Data.DataColumn column);
    // 0x060002EE  slot 65535  RVA 0x0365C9D0
    public void ClearErrors();
    // 0x060002EF  slot 65535  RVA 0x03653434
    internal void ClearError(System.Data.DataColumn column);
    // 0x060002F0  slot 65535  RVA 0x0365CA08
    public bool get_HasErrors();
    // 0x060002F1  slot 65535  RVA 0x0365CA4C
    public System.Data.DataColumn[] GetColumnsInError();
    // 0x060002F2  slot 65535  RVA 0x0365CB28
    public System.Data.DataRow[] GetChildRows(System.Data.DataRelation relation);
    // 0x060002F3  slot 65535  RVA 0x0365CB30
    public System.Data.DataRow[] GetChildRows(System.Data.DataRelation relation, System.Data.DataRowVersion version);
    // 0x060002F4  slot 65535  RVA 0x0365B754
    internal System.Data.DataColumn GetDataColumn(string columnName);
    // 0x060002F5  slot 65535  RVA 0x03658C04
    public System.Data.DataRow GetParentRow(System.Data.DataRelation relation);
    // 0x060002F6  slot 65535  RVA 0x0365CC58
    public System.Data.DataRow GetParentRow(System.Data.DataRelation relation, System.Data.DataRowVersion version);
    // 0x060002F7  slot 65535  RVA 0x0365CD70
    internal System.Data.DataRow GetNestedParentRow(System.Data.DataRowVersion version);
    // 0x060002F8  slot 65535  RVA 0x0365CE38
    public System.Data.DataRow[] GetParentRows(System.Data.DataRelation relation);
    // 0x060002F9  slot 65535  RVA 0x0365CE40
    public System.Data.DataRow[] GetParentRows(System.Data.DataRelation relation, System.Data.DataRowVersion version);
    // 0x060002FA  slot 65535  RVA 0x0365CF68
    internal object[] GetColumnValues(System.Data.DataColumn[] columns);
    // 0x060002FB  slot 65535  RVA 0x0365CF70
    internal object[] GetColumnValues(System.Data.DataColumn[] columns, System.Data.DataRowVersion version);
    // 0x060002FC  slot 65535  RVA 0x0365CFC8
    internal object[] GetKeyValues(System.Data.DataKey key);
    // 0x060002FD  slot 65535  RVA 0x03656BE4
    internal object[] GetKeyValues(System.Data.DataKey key, System.Data.DataRowVersion version);
    // 0x060002FE  slot 65535  RVA 0x0365CFF4
    internal int GetCurrentRecordNo();
    // 0x060002FF  slot 65535  RVA 0x0365BB74
    internal int GetDefaultRecord();
    // 0x06000300  slot 65535  RVA 0x0365D034
    internal int GetOriginalRecordNo();
    // 0x06000301  slot 65535  RVA 0x0365BCA8
    private int GetProposedRecordNo();
    // 0x06000302  slot 65535  RVA 0x0365BE88
    internal int GetRecordFromVersion(System.Data.DataRowVersion version);
    // 0x06000303  slot 65535  RVA 0x0365D074
    internal System.Data.DataRowVersion GetDefaultRowVersion(System.Data.DataViewRowState viewState);
    // 0x06000304  slot 65535  RVA 0x0365D0B0
    internal System.Data.DataViewRowState GetRecordState(int record);
    // 0x06000305  slot 65535  RVA 0x0365D10C
    internal bool HasKeyChanged(System.Data.DataKey key);
    // 0x06000306  slot 65535  RVA 0x0365D118
    internal bool HasKeyChanged(System.Data.DataKey key, System.Data.DataRowVersion version1, System.Data.DataRowVersion version2);
    // 0x06000307  slot 65535  RVA 0x03656E10
    public bool HasVersion(System.Data.DataRowVersion version);
    // 0x06000308  slot 65535  RVA 0x0365D1A0
    internal bool HaveValuesChanged(System.Data.DataColumn[] columns);
    // 0x06000309  slot 65535  RVA 0x0365D1AC
    internal bool HaveValuesChanged(System.Data.DataColumn[] columns, System.Data.DataRowVersion version1, System.Data.DataRowVersion version2);
    // 0x0600030A  slot 65535  RVA 0x0365D268
    public void RejectChanges();
    // 0x0600030B  slot 65535  RVA 0x0365B3F8
    internal void ResetLastChangedColumn();
    // 0x0600030C  slot 65535  RVA 0x0365D880
    internal void SetKeyValues(System.Data.DataKey key, object[] keyValues);
    // 0x0600030D  slot 65535  RVA 0x0365D9A4
    internal void SetNestedParentRow(System.Data.DataRow parentRow, bool setNonNested);
    // 0x0600030E  slot 65535  RVA 0x0365DD58
    internal void SetParentRowToDBNull();
    // 0x0600030F  slot 65535  RVA 0x0365E000
    internal void SetParentRowToDBNull(System.Data.DataRelation relation);
    // 0x06000310  slot 65535  RVA 0x0365E18C
    internal int CopyValuesIntoStore(System.Collections.ArrayList storeList, System.Collections.ArrayList nullbitList, int storeIndex);
    // 0x17000076
    public T LastChangedColumn { get; set; }
    // 0x17000077
    public T HasPropertyChanged { get; set; }
    // 0x17000078
    public T RBTreeNodeId { get; set; }
    // 0x17000079
    public T RowError { get; set; }
    // 0x1700007A
    public T rowID { get; set; }
    // 0x1700007B
    public T RowState { get; set; }
    // 0x1700007C
    public TProcessor Table { get; set; }
    // 0x1700007D
    public void Item { get; set; }
    // 0x1700007E
    public ReturnType Item { get; set; }
    // 0x1700007F
    public FieldType Item { get; set; }
    // 0x17000080
    public void ItemArray { get; set; }
    // 0x17000081
    public U HasErrors { get; set; }
  }
}

namespace System.Data
{
  // token 0x0200002B
  public sealed class DataRowBuilder
  {
    // 0x04000093
    System.Data.DataTable _table;
    // 0x04000094
    int _record;
    // 0x06000311  slot 65535  RVA 0x0365E48C
    internal void .ctor(System.Data.DataTable table, int record);
  }
}

namespace System.Data
{
  // token 0x0200002C
  public sealed enum DataRowAction
  {
    // 0x04000095
    int value__;
    // 0x04000096
    System.Data.DataRowAction Nothing;
    // 0x04000097
    System.Data.DataRowAction Delete;
    // 0x04000098
    System.Data.DataRowAction Change;
    // 0x04000099
    System.Data.DataRowAction Rollback;
    // 0x0400009A
    System.Data.DataRowAction Commit;
    // 0x0400009B
    System.Data.DataRowAction Add;
    // 0x0400009C
    System.Data.DataRowAction ChangeOriginal;
    // 0x0400009D
    System.Data.DataRowAction ChangeCurrentAndOriginal;
  }
}

namespace System.Data
{
  // token 0x0200002D
  public class DataRowChangeEventArgs : System.EventArgs
  {
    // 0x0400009E
    System.Data.DataRow <Row>k__BackingField;
    // 0x0400009F
    System.Data.DataRowAction <Action>k__BackingField;
    // 0x06000312  slot 65535  RVA 0x0365E4C8
    public void .ctor(System.Data.DataRow row, System.Data.DataRowAction action);
  }
}

namespace System.Data
{
  // token 0x0200002E
  public sealed class DataRowChangeEventHandler : System.MulticastDelegate
  {
    // 0x06000313  slot 65535  RVA 0x0365E548
    public void .ctor(object object, System.IntPtr method);
    // 0x06000314  slot 13  RVA 0x0365E5A8
    public virtual void Invoke(object sender, System.Data.DataRowChangeEventArgs e);
    // 0x06000315  slot 14  RVA 0x0365E93C
    public virtual System.IAsyncResult BeginInvoke(object sender, System.Data.DataRowChangeEventArgs e, System.AsyncCallback callback, object object);
    // 0x06000316  slot 15  RVA 0x0365E96C
    public virtual void EndInvoke(System.IAsyncResult result);
  }
}

  // token 0x02000030
  private sealed class DataRowTree : System.Data.RBTree<System.Data.DataRow>
  {
    // 0x06000325  slot 65535  RVA 0x04F01070
    internal void .ctor();
    // 0x06000326  slot 5  RVA 0x04F010C0
    protected virtual int CompareNode(System.Data.DataRow record1, System.Data.DataRow record2);
    // 0x06000327  slot 6  RVA 0x04F010F4
    protected virtual int CompareSateliteTreeNode(System.Data.DataRow record1, System.Data.DataRow record2);
  }

namespace System.Data
{
  // token 0x0200002F
  public sealed class DataRowCollection : System.Data.InternalDataCollectionBase
  {
    // 0x040000A0
    System.Data.DataTable _table;
    // 0x040000A1
    DataRowTree _list;
    // 0x040000A2
    int _nullInList;
    // 0x06000317  slot 65535  RVA 0x0365E978
    internal void .ctor(System.Data.DataTable table);
    // 0x06000318  slot 9  RVA 0x0365EA1C
    public virtual int get_Count();
    // 0x06000319  slot 65535  RVA 0x036533D0
    public System.Data.DataRow get_Item(int index);
    // 0x0600031A  slot 65535  RVA 0x0365EA70
    public void Add(System.Data.DataRow row);
    // 0x0600031B  slot 65535  RVA 0x0365EA90
    internal void DiffInsertAt(System.Data.DataRow row, int pos);
    // 0x0600031C  slot 65535  RVA 0x0365ECB0
    public int IndexOf(System.Data.DataRow row);
    // 0x0600031D  slot 65535  RVA 0x0365ED58
    internal System.Data.DataRow AddWithColumnEvents(object[] values);
    // 0x0600031E  slot 65535  RVA 0x0365EDC4
    internal void ArrayAdd(System.Data.DataRow row);
    // 0x0600031F  slot 65535  RVA 0x0365EE38
    internal void ArrayInsert(System.Data.DataRow row, int pos);
    // 0x06000320  slot 65535  RVA 0x0365EEB4
    internal void ArrayClear();
    // 0x06000321  slot 65535  RVA 0x0365EF08
    internal void ArrayRemove(System.Data.DataRow row);
    // 0x06000322  slot 10  RVA 0x0365EFA8
    public virtual void CopyTo(System.Array ar, int index);
    // 0x06000323  slot 65535  RVA 0x0365F014
    public void CopyTo(System.Data.DataRow[] array, int index);
    // 0x06000324  slot 11  RVA 0x0365F080
    public virtual System.Collections.IEnumerator GetEnumerator();
    // 0x17000082
    public T Count { get; set; }
    // 0x17000083
    public T Item { get; set; }
  }
}

namespace System.Data
{
  // token 0x02000031
  internal sealed class DataRowCreatedEventHandler : System.MulticastDelegate
  {
    // 0x06000328  slot 65535  RVA 0x0365F0D4
    public void .ctor(object object, System.IntPtr method);
    // 0x06000329  slot 13  RVA 0x0365F134
    public virtual void Invoke(object sender, System.Data.DataRow r);
    // 0x0600032A  slot 14  RVA 0x0365F4C8
    public virtual System.IAsyncResult BeginInvoke(object sender, System.Data.DataRow r, System.AsyncCallback callback, object object);
    // 0x0600032B  slot 15  RVA 0x0365F4F8
    public virtual void EndInvoke(System.IAsyncResult result);
  }
}

namespace System.Data
{
  // token 0x02000032
  internal sealed class DataSetClearEventhandler : System.MulticastDelegate
  {
    // 0x0600032C  slot 65535  RVA 0x03799674
    public void .ctor(object object, System.IntPtr method);
    // 0x0600032D  slot 13  RVA 0x037996D4
    public virtual void Invoke(object sender, System.Data.DataTable table);
    // 0x0600032E  slot 14  RVA 0x03799A68
    public virtual System.IAsyncResult BeginInvoke(object sender, System.Data.DataTable table, System.AsyncCallback callback, object object);
    // 0x0600032F  slot 15  RVA 0x03799A98
    public virtual void EndInvoke(System.IAsyncResult result);
  }
}

namespace System.Data
{
  // token 0x02000033
  public sealed enum DataRowState
  {
    // 0x040000A3
    int value__;
    // 0x040000A4
    System.Data.DataRowState Detached;
    // 0x040000A5
    System.Data.DataRowState Unchanged;
    // 0x040000A6
    System.Data.DataRowState Added;
    // 0x040000A7
    System.Data.DataRowState Deleted;
    // 0x040000A8
    System.Data.DataRowState Modified;
  }
}

namespace System.Data
{
  // token 0x02000034
  public sealed enum DataRowVersion
  {
    // 0x040000A9
    int value__;
    // 0x040000AA
    System.Data.DataRowVersion Original;
    // 0x040000AB
    System.Data.DataRowVersion Current;
    // 0x040000AC
    System.Data.DataRowVersion Proposed;
    // 0x040000AD
    System.Data.DataRowVersion Default;
  }
}

namespace System.Data
{
  // token 0x02000035
  public class DataRowView
  {
    // 0x040000AE
    System.Data.DataView _dataView;
    // 0x040000AF
    System.Data.DataRow _row;
    // 0x040000B0
    bool _delayBeginEdit;
    // 0x040000B1
    System.ComponentModel.PropertyDescriptorCollection s_zeroPropertyDescriptorCollection;
    // 0x040000B2
    System.ComponentModel.PropertyChangedEventHandler PropertyChanged;
    // 0x06000330  slot 65535  RVA 0x0365F504
    internal void .ctor(System.Data.DataView dataView, System.Data.DataRow row);
    // 0x06000331  slot 0  RVA 0x0365F53C
    public virtual bool Equals(object other);
    // 0x06000332  slot 2  RVA 0x0365F548
    public virtual int GetHashCode();
    // 0x06000333  slot 65535  RVA 0x0365F568
    public System.Data.DataView get_DataView();
    // 0x06000334  slot 65535  RVA 0x0365F570
    private System.Data.DataRowVersion get_RowVersionDefault();
    // 0x06000335  slot 65535  RVA 0x0365F5CC
    internal int GetRecord();
    // 0x06000336  slot 65535  RVA 0x0365F5FC
    internal bool HasRecord();
    // 0x06000337  slot 65535  RVA 0x03654140
    internal object GetColumnValue(System.Data.DataColumn column);
    // 0x06000338  slot 65535  RVA 0x03654264
    internal void SetColumnValue(System.Data.DataColumn column, object value);
    // 0x06000339  slot 65535  RVA 0x0365F62C
    public System.Data.DataView CreateChildView(System.Data.DataRelation relation, bool followParent);
    // 0x0600033A  slot 65535  RVA 0x0365AFF8
    public System.Data.DataView CreateChildView(System.Data.DataRelation relation);
    // 0x0600033B  slot 65535  RVA 0x0365F7D8
    public System.Data.DataRow get_Row();
    // 0x0600033C  slot 9  RVA 0x0365F7E0
    public virtual sealed void EndEdit();
    // 0x0600033D  slot 65535  RVA 0x0365F838
    public bool get_IsNew();
    // 0x0600033E  slot 65535  RVA 0x0365F860
    internal void RaisePropertyChangedEvent(string propName);
    // 0x0600033F  slot 4  RVA 0x0365F8F0
    private virtual sealed System.ComponentModel.AttributeCollection System.ComponentModel.ICustomTypeDescriptor.GetAttributes();
    // 0x06000340  slot 5  RVA 0x0365F94C
    private virtual sealed System.ComponentModel.TypeConverter System.ComponentModel.ICustomTypeDescriptor.GetConverter();
    // 0x06000341  slot 6  RVA 0x0365F954
    private virtual sealed System.ComponentModel.PropertyDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetProperties();
    // 0x06000342  slot 7  RVA 0x0365F9FC
    private virtual sealed System.ComponentModel.PropertyDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetProperties(System.Attribute[] attributes);
    // 0x06000343  slot 8  RVA 0x0365FA9C
    private virtual sealed object System.ComponentModel.ICustomTypeDescriptor.GetPropertyOwner(System.ComponentModel.PropertyDescriptor pd);
    // 0x06000344  slot 65535  RVA 0x0365FAA0
    private static void .cctor();
    // 0x17000084
    public T DataView { get; set; }
    // 0x17000085
    public T RowVersionDefault { get; set; }
    // 0x17000086
    public T Row { get; set; }
    // 0x17000087
    public ArrayType IsNew { get; set; }
  }
}

namespace System.Data
{
  // token 0x02000036
  public sealed enum SerializationFormat
  {
    // 0x040000B3
    int value__;
    // 0x040000B4
    System.Data.SerializationFormat Xml;
    // 0x040000B5
    System.Data.SerializationFormat Binary;
  }
}

namespace System.Data
{
  // token 0x02000037
  public class DataSet : System.ComponentModel.MarshalByValueComponent
  {
    // 0x040000B6
    System.Data.DataViewManager _defaultViewManager;
    // 0x040000B7
    System.Data.DataTableCollection _tableCollection;
    // 0x040000B8
    System.Data.DataRelationCollection _relationCollection;
    // 0x040000B9
    System.Data.PropertyCollection _extendedProperties;
    // 0x040000BA
    string _dataSetName;
    // 0x040000BB
    string _datasetPrefix;
    // 0x040000BC
    string _namespaceURI;
    // 0x040000BD
    bool _enforceConstraints;
    // 0x040000BE
    bool _caseSensitive;
    // 0x040000BF
    System.Globalization.CultureInfo _culture;
    // 0x040000C0
    bool _cultureUserSet;
    // 0x040000C1
    bool _fInReadXml;
    // 0x040000C2
    bool _fInLoadDiffgram;
    // 0x040000C3
    bool _fTopLevelTable;
    // 0x040000C4
    bool _fInitInProgress;
    // 0x040000C5
    bool _fEnableCascading;
    // 0x040000C6
    bool _fIsSchemaLoading;
    // 0x040000C7
    string _mainTableName;
    // 0x040000C8
    System.Data.SerializationFormat _remotingFormat;
    // 0x040000C9
    object _defaultViewManagerLock;
    // 0x040000CA
    int s_objectTypeCount;
    // 0x040000CB
    int _objectID;
    // 0x040000CC
    System.Xml.Schema.XmlSchemaComplexType s_schemaTypeForWSDL;
    // 0x040000CD
    bool _useDataSetSchemaOnly;
    // 0x040000CE
    bool _udtIsWrapped;
    // 0x040000CF
    System.ComponentModel.PropertyChangedEventHandler PropertyChanging;
    // 0x040000D0
    System.Data.MergeFailedEventHandler MergeFailed;
    // 0x040000D1
    System.Data.DataRowCreatedEventHandler DataRowCreated;
    // 0x040000D2
    System.Data.DataSetClearEventhandler ClearFunctionCalled;
    // 0x06000345  slot 65535  RVA 0x0365FB18
    public void .ctor();
    // 0x06000346  slot 65535  RVA 0x0365FD80
    public void .ctor(string dataSetName);
    // 0x06000347  slot 65535  RVA 0x0365FF00
    public System.Data.SerializationFormat get_RemotingFormat();
    // 0x06000348  slot 65535  RVA 0x0365FF08
    public void set_RemotingFormat(System.Data.SerializationFormat value);
    // 0x06000349  slot 14  RVA 0x0365FFB8
    public virtual System.Data.SchemaSerializationMode get_SchemaSerializationMode();
    // 0x0600034A  slot 65535  RVA 0x0365FFC0
    protected void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x0600034B  slot 65535  RVA 0x0365FFC8
    protected void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context, bool ConstructSchema);
    // 0x0600034C  slot 15  RVA 0x03660230
    public virtual void GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x0600034D  slot 16  RVA 0x0366086C
    protected virtual void InitializeDerivedDataSet();
    // 0x0600034E  slot 65535  RVA 0x03660238
    private void SerializeDataSet(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context, System.Data.SerializationFormat remotingFormat);
    // 0x0600034F  slot 65535  RVA 0x036601DC
    internal void DeserializeDataSet(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context, System.Data.SerializationFormat remotingFormat, System.Data.SchemaSerializationMode schemaSerializationMode);
    // 0x06000350  slot 65535  RVA 0x03661560
    private void DeserializeDataSetSchema(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context, System.Data.SerializationFormat remotingFormat, System.Data.SchemaSerializationMode schemaSerializationMode);
    // 0x06000351  slot 65535  RVA 0x03661A68
    private void DeserializeDataSetData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context, System.Data.SerializationFormat remotingFormat);
    // 0x06000352  slot 65535  RVA 0x03660870
    private void SerializeDataSetProperties(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x06000353  slot 65535  RVA 0x03661C48
    private void DeserializeDataSetProperties(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x06000354  slot 65535  RVA 0x036609E4
    private void SerializeRelations(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x06000355  slot 65535  RVA 0x03661ED8
    private void DeserializeRelations(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x06000356  slot 65535  RVA 0x0366305C
    internal void FailedEnableConstraints();
    // 0x06000357  slot 65535  RVA 0x03663200
    public bool get_CaseSensitive();
    // 0x06000358  slot 65535  RVA 0x03663208
    public void set_CaseSensitive(bool value);
    // 0x06000359  slot 65535  RVA 0x036638F8
    public bool get_EnforceConstraints();
    // 0x0600035A  slot 65535  RVA 0x03663094
    public void set_EnforceConstraints(bool value);
    // 0x0600035B  slot 65535  RVA 0x03664050
    internal void RestoreEnforceConstraints(bool value);
    // 0x0600035C  slot 65535  RVA 0x03663900
    internal void EnableConstraints();
    // 0x0600035D  slot 65535  RVA 0x0366405C
    public string get_DataSetName();
    // 0x0600035E  slot 65535  RVA 0x0365FDAC
    public void set_DataSetName(string value);
    // 0x0600035F  slot 65535  RVA 0x036640E0
    public string get_Namespace();
    // 0x06000360  slot 65535  RVA 0x036640E8
    public void set_Namespace(string value);
    // 0x06000361  slot 65535  RVA 0x03664558
    public string get_Prefix();
    // 0x06000362  slot 65535  RVA 0x03664560
    public void set_Prefix(string value);
    // 0x06000363  slot 65535  RVA 0x03662FF4
    public System.Data.PropertyCollection get_ExtendedProperties();
    // 0x06000364  slot 65535  RVA 0x0366469C
    public System.Globalization.CultureInfo get_Locale();
    // 0x06000365  slot 65535  RVA 0x036646A4
    public void set_Locale(System.Globalization.CultureInfo value);
    // 0x06000366  slot 65535  RVA 0x03664828
    internal void SetLocaleValue(System.Globalization.CultureInfo value, bool userSet);
    // 0x06000367  slot 65535  RVA 0x036657F0
    internal bool ShouldSerializeLocale();
    // 0x06000368  slot 7  RVA 0x036657F8
    public virtual System.ComponentModel.ISite get_Site();
    // 0x06000369  slot 65535  RVA 0x03665800
    public System.Data.DataRelationCollection get_Relations();
    // 0x0600036A  slot 65535  RVA 0x03665808
    public System.Data.DataTableCollection get_Tables();
    // 0x0600036B  slot 65535  RVA 0x03665810
    public void Clear();
    // 0x0600036C  slot 17  RVA 0x03665A20
    public virtual System.Data.DataSet Clone();
    // 0x0600036D  slot 65535  RVA 0x0366123C
    internal int EstimatedXmlStringSize();
    // 0x0600036E  slot 65535  RVA 0x03666970
    internal string GetRemotingDiffGram(System.Data.DataTable table);
    // 0x0600036F  slot 65535  RVA 0x03661090
    internal string GetXmlSchemaForRemoting(System.Data.DataTable table);
    // 0x06000370  slot 65535  RVA 0x03666AAC
    public void ReadXmlSchema(System.Xml.XmlReader reader);
    // 0x06000371  slot 65535  RVA 0x03662734
    internal void ReadXmlSchema(System.Xml.XmlReader reader, bool denyResolving);
    // 0x06000372  slot 65535  RVA 0x03666ECC
    internal bool MoveToElement(System.Xml.XmlReader reader, int depth);
    // 0x06000373  slot 65535  RVA 0x0366738C
    private static void MoveToElement(System.Xml.XmlReader reader);
    // 0x06000374  slot 65535  RVA 0x03666F84
    internal void ReadEndElement(System.Xml.XmlReader reader);
    // 0x06000375  slot 65535  RVA 0x03666C10
    internal void ReadXSDSchema(System.Xml.XmlReader reader, bool denyResolving);
    // 0x06000376  slot 65535  RVA 0x03666AB4
    internal void ReadXDRSchema(System.Xml.XmlReader reader);
    // 0x06000377  slot 65535  RVA 0x03667410
    private void WriteXmlSchema(System.Xml.XmlWriter writer, System.Data.SchemaFormat schemaFormat, System.Converter<System.Type, string> multipleTargetConverter);
    // 0x06000378  slot 65535  RVA 0x03667638
    public System.Data.XmlReadMode ReadXml(System.Xml.XmlReader reader);
    // 0x06000379  slot 65535  RVA 0x03667640
    internal System.Data.XmlReadMode ReadXml(System.Xml.XmlReader reader, bool denyResolving);
    // 0x0600037A  slot 65535  RVA 0x03667028
    internal void InferSchema(System.Xml.XmlDocument xdoc, string[] excludedNamespaces, System.Data.XmlReadMode mode);
    // 0x0600037B  slot 65535  RVA 0x036699E4
    private bool IsEmpty();
    // 0x0600037C  slot 65535  RVA 0x036687C0
    private void ReadXmlDiffgram(System.Xml.XmlReader reader);
    // 0x0600037D  slot 65535  RVA 0x03662FEC
    public System.Data.XmlReadMode ReadXml(System.Xml.XmlReader reader, System.Data.XmlReadMode mode);
    // 0x0600037E  slot 65535  RVA 0x03669E1C
    internal System.Data.XmlReadMode ReadXml(System.Xml.XmlReader reader, System.Data.XmlReadMode mode, bool denyResolving);
    // 0x0600037F  slot 65535  RVA 0x0366135C
    public void WriteXml(System.Xml.XmlWriter writer, System.Data.XmlWriteMode mode);
    // 0x06000380  slot 65535  RVA 0x03669CB4
    public void Merge(System.Data.DataSet dataSet);
    // 0x06000381  slot 65535  RVA 0x0366AC78
    public void Merge(System.Data.DataSet dataSet, bool preserveChanges, System.Data.MissingSchemaAction missingSchemaAction);
    // 0x06000382  slot 18  RVA 0x0366AF14
    protected virtual void OnPropertyChanging(System.ComponentModel.PropertyChangedEventArgs pcevent);
    // 0x06000383  slot 65535  RVA 0x0366AF34
    internal void OnMergeFailed(System.Data.MergeFailedEventArgs mfevent);
    // 0x06000384  slot 65535  RVA 0x0366AF90
    internal void RaiseMergeFailed(System.Data.DataTable table, string conflict, System.Data.MissingSchemaAction missingSchemaAction);
    // 0x06000385  slot 65535  RVA 0x0366B044
    internal void OnDataRowCreated(System.Data.DataRow row);
    // 0x06000386  slot 65535  RVA 0x03665A00
    internal void OnClearFunctionCalled(System.Data.DataTable table);
    // 0x06000387  slot 19  RVA 0x0366B060
    protected internal virtual void OnRemoveTable(System.Data.DataTable table);
    // 0x06000388  slot 65535  RVA 0x0366B064
    internal void OnRemovedTable(System.Data.DataTable table);
    // 0x06000389  slot 20  RVA 0x0366B08C
    protected virtual void OnRemoveRelation(System.Data.DataRelation relation);
    // 0x0600038A  slot 65535  RVA 0x0366B090
    internal void OnRemoveRelationHack(System.Data.DataRelation relation);
    // 0x0600038B  slot 65535  RVA 0x03664064
    protected internal void RaisePropertyChanging(string name);
    // 0x0600038C  slot 65535  RVA 0x0366B0A0
    internal System.Data.DataTable[] TopLevelTables();
    // 0x0600038D  slot 65535  RVA 0x0366B0A8
    internal System.Data.DataTable[] TopLevelTables(bool forSchema);
    // 0x0600038E  slot 21  RVA 0x0366B334
    public virtual void Reset();
    // 0x0600038F  slot 65535  RVA 0x036634FC
    internal bool ValidateCaseConstraint();
    // 0x06000390  slot 65535  RVA 0x0366539C
    internal bool ValidateLocaleConstraint();
    // 0x06000391  slot 22  RVA 0x0366B5DC
    protected virtual void ReadXmlSerializable(System.Xml.XmlReader reader);
    // 0x06000392  slot 65535  RVA 0x0366B8D8
    public static System.Xml.Schema.XmlSchemaComplexType GetDataSetSchema(System.Xml.Schema.XmlSchemaSet schemaSet);
    // 0x06000393  slot 10  RVA 0x0366BB18
    private virtual sealed System.Xml.Schema.XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema();
    // 0x06000394  slot 11  RVA 0x0366BCFC
    private virtual sealed void System.Xml.Serialization.IXmlSerializable.ReadXml(System.Xml.XmlReader reader);
    // 0x06000395  slot 12  RVA 0x0366BF68
    private virtual sealed void System.Xml.Serialization.IXmlSerializable.WriteXml(System.Xml.XmlWriter writer);
    // 0x06000396  slot 65535  RVA 0x0366BFA0
    internal string get_MainTableName();
    // 0x06000397  slot 65535  RVA 0x0366BFA8
    internal void set_MainTableName(string value);
    // 0x06000398  slot 65535  RVA 0x0366BFB0
    internal int get_ObjectID();
    // 0x17000088
    public T RemotingFormat { get; set; }
    // 0x17000089
    public T SchemaSerializationMode { get; set; }
    // 0x1700008A
    public FieldType CaseSensitive { get; set; }
    // 0x1700008B
    public FieldType EnforceConstraints { get; set; }
    // 0x1700008C
    public ReturnType DataSetName { get; set; }
    // 0x1700008D
    public T Namespace { get; set; }
    // 0x1700008E
    public FieldType Prefix { get; set; }
    // 0x1700008F
    public FieldType ExtendedProperties { get; set; }
    // 0x17000090
    public FieldType Locale { get; set; }
    // 0x17000091
    public T Site { get; set; }
    // 0x17000092
    public T Relations { get; set; }
    // 0x17000093
    public T Tables { get; set; }
    // 0x17000094
    public T MainTableName { get; set; }
    // 0x17000095
    public T ObjectID { get; set; }
  }
}

namespace System.Data
{
  // token 0x02000038
  public sealed enum DataSetDateTime
  {
    // 0x040000D3
    int value__;
    // 0x040000D4
    System.Data.DataSetDateTime Local;
    // 0x040000D5
    System.Data.DataSetDateTime Unspecified;
    // 0x040000D6
    System.Data.DataSetDateTime UnspecifiedLocal;
    // 0x040000D7
    System.Data.DataSetDateTime Utc;
  }
}

  // token 0x0200003A
  internal sealed struct RowDiffIdUsageSection
  {
    // 0x04000121
    System.Data.DataTable _targetTable;
    // 0x06000469  slot 65535  RVA 0x04F01198
    internal void Prepare(System.Data.DataTable table);
  }

  // token 0x0200003B
  internal sealed struct DSRowDiffIdUsageSection
  {
    // 0x04000122
    System.Data.DataSet _targetDS;
    // 0x0600046A  slot 65535  RVA 0x04F01128
    internal void Prepare(System.Data.DataSet ds);
  }

namespace System.Data
{
  // token 0x02000039
  public class DataTable : System.ComponentModel.MarshalByValueComponent
  {
    // 0x040000D8
    System.Data.DataSet _dataSet;
    // 0x040000D9
    System.Data.DataView _defaultView;
    // 0x040000DA
    long _nextRowID;
    // 0x040000DB
    System.Data.DataRowCollection _rowCollection;
    // 0x040000DC
    System.Data.DataColumnCollection _columnCollection;
    // 0x040000DD
    System.Data.ConstraintCollection _constraintCollection;
    // 0x040000DE
    int _elementColumnCount;
    // 0x040000DF
    System.Data.DataRelationCollection _parentRelationsCollection;
    // 0x040000E0
    System.Data.DataRelationCollection _childRelationsCollection;
    // 0x040000E1
    System.Data.RecordManager _recordManager;
    // 0x040000E2
    System.Collections.Generic.List<System.Data.Index> _indexes;
    // 0x040000E3
    System.Collections.Generic.List<System.Data.Index> _shadowIndexes;
    // 0x040000E4
    int _shadowCount;
    // 0x040000E5
    System.Data.PropertyCollection _extendedProperties;
    // 0x040000E6
    string _tableName;
    // 0x040000E7
    string _tableNamespace;
    // 0x040000E8
    string _tablePrefix;
    // 0x040000E9
    System.Data.DataExpression _displayExpression;
    // 0x040000EA
    bool _fNestedInDataset;
    // 0x040000EB
    System.Globalization.CultureInfo _culture;
    // 0x040000EC
    bool _cultureUserSet;
    // 0x040000ED
    System.Globalization.CompareInfo _compareInfo;
    // 0x040000EE
    System.Globalization.CompareOptions _compareFlags;
    // 0x040000EF
    System.IFormatProvider _formatProvider;
    // 0x040000F0
    System.StringComparer _hashCodeProvider;
    // 0x040000F1
    bool _caseSensitive;
    // 0x040000F2
    bool _caseSensitiveUserSet;
    // 0x040000F3
    string _encodedTableName;
    // 0x040000F4
    System.Data.DataColumn _xmlText;
    // 0x040000F5
    System.Data.DataColumn _colUnique;
    // 0x040000F6
    System.Decimal _minOccurs;
    // 0x040000F7
    System.Decimal _maxOccurs;
    // 0x040000F8
    bool _repeatableElement;
    // 0x040000F9
    object _typeName;
    // 0x040000FA
    System.Data.UniqueConstraint _primaryKey;
    // 0x040000FB
    System.Data.IndexField[] _primaryIndex;
    // 0x040000FC
    System.Data.DataColumn[] _delayedSetPrimaryKey;
    // 0x040000FD
    System.Data.Index _loadIndex;
    // 0x040000FE
    System.Data.Index _loadIndexwithOriginalAdded;
    // 0x040000FF
    System.Data.Index _loadIndexwithCurrentDeleted;
    // 0x04000100
    int _suspendIndexEvents;
    // 0x04000101
    bool _inDataLoad;
    // 0x04000102
    bool _schemaLoading;
    // 0x04000103
    bool _enforceConstraints;
    // 0x04000104
    bool _suspendEnforceConstraints;
    // 0x04000105
    bool fInitInProgress;
    // 0x04000106
    bool _inLoad;
    // 0x04000107
    bool _fInLoadDiffgram;
    // 0x04000108
    byte _isTypedDataTable;
    // 0x04000109
    System.Data.DataRow[] _emptyDataRowArray;
    // 0x0400010A
    System.ComponentModel.PropertyDescriptorCollection _propertyDescriptorCollectionCache;
    // 0x0400010B
    System.Data.DataRelation[] _nestedParentRelations;
    // 0x0400010C
    System.Collections.Generic.List<System.Data.DataColumn> _dependentColumns;
    // 0x0400010D
    bool _mergingData;
    // 0x0400010E
    System.Data.DataRowChangeEventHandler _onRowChangedDelegate;
    // 0x0400010F
    System.Data.DataRowChangeEventHandler _onRowChangingDelegate;
    // 0x04000110
    System.Data.DataRowChangeEventHandler _onRowDeletingDelegate;
    // 0x04000111
    System.Data.DataRowChangeEventHandler _onRowDeletedDelegate;
    // 0x04000112
    System.Data.DataColumnChangeEventHandler _onColumnChangedDelegate;
    // 0x04000113
    System.Data.DataColumnChangeEventHandler _onColumnChangingDelegate;
    // 0x04000114
    System.Data.DataTableClearEventHandler _onTableClearingDelegate;
    // 0x04000115
    System.Data.DataTableClearEventHandler _onTableClearedDelegate;
    // 0x04000116
    System.Data.DataTableNewRowEventHandler _onTableNewRowDelegate;
    // 0x04000117
    System.ComponentModel.PropertyChangedEventHandler _onPropertyChangingDelegate;
    // 0x04000118
    System.Data.DataRowBuilder _rowBuilder;
    // 0x04000119
    System.Collections.Generic.List<System.Data.DataView> _delayedViews;
    // 0x0400011A
    System.Collections.Generic.List<System.Data.DataViewListener> _dataViewListeners;
    // 0x0400011B
    System.Collections.Hashtable _rowDiffId;
    // 0x0400011C
    System.Threading.ReaderWriterLockSlim _indexesLock;
    // 0x0400011D
    int _ukColumnPositionForInference;
    // 0x0400011E
    System.Data.SerializationFormat _remotingFormat;
    // 0x0400011F
    int s_objectTypeCount;
    // 0x04000120
    int _objectID;
    // 0x06000399  slot 65535  RVA 0x0379C174
    public void .ctor();
    // 0x0600039A  slot 65535  RVA 0x0379C6B4
    public void .ctor(string tableName);
    // 0x0600039B  slot 65535  RVA 0x0379C724
    protected void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x0600039C  slot 14  RVA 0x0379CC10
    public virtual void GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x0600039D  slot 65535  RVA 0x0379CCFC
    private void SerializeDataTable(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context, bool isSingleTable, System.Data.SerializationFormat remotingFormat);
    // 0x0600039E  slot 65535  RVA 0x0379C8D8
    internal void DeserializeDataTable(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context, bool isSingleTable, System.Data.SerializationFormat remotingFormat);
    // 0x0600039F  slot 65535  RVA 0x0379CFB8
    internal void SerializeTableSchema(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context, bool isSingleTable);
    // 0x060003A0  slot 65535  RVA 0x0379E28C
    internal void DeserializeTableSchema(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context, bool isSingleTable);
    // 0x060003A1  slot 65535  RVA 0x037A1004
    internal void SerializeConstraints(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context, int serIndex, bool allConstraints);
    // 0x060003A2  slot 65535  RVA 0x037A1FB0
    internal void DeserializeConstraints(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context, int serIndex, bool allConstraints);
    // 0x060003A3  slot 65535  RVA 0x037A2CA4
    internal void SerializeExpressionColumns(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context, int serIndex);
    // 0x060003A4  slot 65535  RVA 0x037A2E14
    internal void DeserializeExpressionColumns(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context, int serIndex);
    // 0x060003A5  slot 65535  RVA 0x0379DC30
    internal void SerializeTableData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context, int serIndex);
    // 0x060003A6  slot 65535  RVA 0x0379F11C
    internal void DeserializeTableData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context, int serIndex);
    // 0x060003A7  slot 65535  RVA 0x037A3288
    private System.Data.DataRowState ConvertToRowState(System.Collections.BitArray bitStates, int bitIndex);
    // 0x060003A8  slot 65535  RVA 0x037A2F8C
    internal void GetRowAndColumnErrors(int rowIndex, System.Collections.Hashtable rowErrors, System.Collections.Hashtable colErrors);
    // 0x060003A9  slot 65535  RVA 0x037A333C
    private void ConvertToRowError(int rowIndex, System.Collections.Hashtable rowErrors, System.Collections.Hashtable colErrors);
    // 0x060003AA  slot 65535  RVA 0x037A3624
    public bool get_CaseSensitive();
    // 0x060003AB  slot 65535  RVA 0x037A362C
    public void set_CaseSensitive(bool value);
    // 0x060003AC  slot 65535  RVA 0x037A36D4
    internal bool get_AreIndexEventsSuspended();
    // 0x060003AD  slot 65535  RVA 0x037A36E4
    internal void RestoreIndexEvents(bool forceReset);
    // 0x060003AE  slot 65535  RVA 0x037A3AF4
    internal void SuspendIndexEvents();
    // 0x060003AF  slot 65535  RVA 0x037A3BAC
    private bool get_IsTypedDataTable();
    // 0x060003B0  slot 65535  RVA 0x037A1758
    internal bool SetCaseSensitiveValue(bool isCaseSensitive, bool userSet, bool resetIndexes);
    // 0x060003B1  slot 65535  RVA 0x037A3C80
    internal bool ShouldSerializeCaseSensitive();
    // 0x060003B2  slot 65535  RVA 0x037A3C88
    internal bool get_SelfNested();
    // 0x060003B3  slot 65535  RVA 0x037A4004
    internal System.Collections.Generic.List<System.Data.Index> get_LiveIndexes();
    // 0x060003B4  slot 65535  RVA 0x037A40CC
    public System.Data.SerializationFormat get_RemotingFormat();
    // 0x060003B5  slot 65535  RVA 0x037A40D4
    public void set_RemotingFormat(System.Data.SerializationFormat value);
    // 0x060003B6  slot 65535  RVA 0x037A4140
    internal int get_UKColumnPositionForInference();
    // 0x060003B7  slot 65535  RVA 0x037A4148
    internal void set_UKColumnPositionForInference(int value);
    // 0x060003B8  slot 65535  RVA 0x037A4150
    public System.Data.DataRelationCollection get_ChildRelations();
    // 0x060003B9  slot 65535  RVA 0x037A41C0
    public System.Data.DataColumnCollection get_Columns();
    // 0x060003BA  slot 65535  RVA 0x037A41C8
    private System.Globalization.CompareInfo get_CompareInfo();
    // 0x060003BB  slot 65535  RVA 0x037A4208
    public System.Data.ConstraintCollection get_Constraints();
    // 0x060003BC  slot 65535  RVA 0x037A4210
    private void ResetConstraints();
    // 0x060003BD  slot 65535  RVA 0x037A422C
    public System.Data.DataSet get_DataSet();
    // 0x060003BE  slot 65535  RVA 0x037A4234
    internal void SetDataSet(System.Data.DataSet dataSet);
    // 0x060003BF  slot 65535  RVA 0x037A42E4
    internal string get_DisplayExpressionInternal();
    // 0x060003C0  slot 65535  RVA 0x037A434C
    internal bool get_EnforceConstraints();
    // 0x060003C1  slot 65535  RVA 0x037A437C
    internal void set_EnforceConstraints(bool value);
    // 0x060003C2  slot 65535  RVA 0x037A4940
    internal bool get_SuspendEnforceConstraints();
    // 0x060003C3  slot 65535  RVA 0x037A4948
    internal void set_SuspendEnforceConstraints(bool value);
    // 0x060003C4  slot 65535  RVA 0x037A43CC
    internal void EnableConstraints();
    // 0x060003C5  slot 65535  RVA 0x037A0A9C
    public System.Data.PropertyCollection get_ExtendedProperties();
    // 0x060003C6  slot 65535  RVA 0x03799D14
    internal System.IFormatProvider get_FormatProvider();
    // 0x060003C7  slot 65535  RVA 0x037A4954
    public System.Globalization.CultureInfo get_Locale();
    // 0x060003C8  slot 65535  RVA 0x037A495C
    public void set_Locale(System.Globalization.CultureInfo value);
    // 0x060003C9  slot 65535  RVA 0x037A1A48
    internal bool SetLocaleValue(System.Globalization.CultureInfo culture, bool userSet, bool resetIndexes);
    // 0x060003CA  slot 65535  RVA 0x037A5014
    internal bool ShouldSerializeLocale();
    // 0x060003CB  slot 65535  RVA 0x037A501C
    public int get_MinimumCapacity();
    // 0x060003CC  slot 65535  RVA 0x037A1F84
    public void set_MinimumCapacity(int value);
    // 0x060003CD  slot 65535  RVA 0x037A5038
    internal int get_RecordCapacity();
    // 0x060003CE  slot 65535  RVA 0x037A5054
    internal int get_ElementColumnCount();
    // 0x060003CF  slot 65535  RVA 0x037A505C
    internal void set_ElementColumnCount(int value);
    // 0x060003D0  slot 65535  RVA 0x037A3F94
    public System.Data.DataRelationCollection get_ParentRelations();
    // 0x060003D1  slot 65535  RVA 0x037A50A4
    internal bool get_MergingData();
    // 0x060003D2  slot 65535  RVA 0x037A50AC
    internal void set_MergingData(bool value);
    // 0x060003D3  slot 65535  RVA 0x037A50B8
    internal System.Data.DataRelation[] get_NestedParentRelations();
    // 0x060003D4  slot 65535  RVA 0x037A50C0
    internal bool get_SchemaLoading();
    // 0x060003D5  slot 65535  RVA 0x037A50C8
    internal void CacheNestedParent();
    // 0x060003D6  slot 65535  RVA 0x037A50EC
    private System.Data.DataRelation[] FindNestedParentRelations();
    // 0x060003D7  slot 65535  RVA 0x037A54FC
    internal int get_NestedParentsCount();
    // 0x060003D8  slot 65535  RVA 0x037A57D8
    public System.Data.DataColumn[] get_PrimaryKey();
    // 0x060003D9  slot 65535  RVA 0x037A58CC
    public void set_PrimaryKey(System.Data.DataColumn[] value);
    // 0x060003DA  slot 65535  RVA 0x037A5D10
    public System.Data.DataRowCollection get_Rows();
    // 0x060003DB  slot 65535  RVA 0x037A5D18
    public string get_TableName();
    // 0x060003DC  slot 65535  RVA 0x037A5D20
    public void set_TableName(string value);
    // 0x060003DD  slot 65535  RVA 0x037A62BC
    internal string get_EncodedTableName();
    // 0x060003DE  slot 65535  RVA 0x037A6334
    private string GetInheritedNamespace(System.Collections.Generic.List<System.Data.DataTable> visitedTables);
    // 0x060003DF  slot 65535  RVA 0x0379E204
    public string get_Namespace();
    // 0x060003E0  slot 65535  RVA 0x037A0768
    public void set_Namespace(string value);
    // 0x060003E1  slot 65535  RVA 0x037A7214
    internal bool IsNamespaceInherited();
    // 0x060003E2  slot 65535  RVA 0x037A6540
    internal void CheckCascadingNamespaceConflict(string realNamespace);
    // 0x060003E3  slot 65535  RVA 0x037A68E4
    internal void CheckNamespaceValidityForNestedRelations(string realNamespace);
    // 0x060003E4  slot 65535  RVA 0x037A7224
    internal void CheckNamespaceValidityForNestedParentRelations(string ns, System.Data.DataTable parentTable);
    // 0x060003E5  slot 65535  RVA 0x037A6CA0
    internal void DoRaiseNamespaceChange();
    // 0x060003E6  slot 65535  RVA 0x037A7564
    public string get_Prefix();
    // 0x060003E7  slot 65535  RVA 0x037A756C
    public void set_Prefix(string value);
    // 0x060003E8  slot 65535  RVA 0x037A76F0
    internal System.Data.DataColumn get_XmlText();
    // 0x060003E9  slot 65535  RVA 0x037A76F8
    internal void set_XmlText(System.Data.DataColumn value);
    // 0x060003EA  slot 65535  RVA 0x037A77A4
    internal System.Decimal get_MaxOccurs();
    // 0x060003EB  slot 65535  RVA 0x037A77B0
    internal void set_MaxOccurs(System.Decimal value);
    // 0x060003EC  slot 65535  RVA 0x037A77B8
    internal System.Decimal get_MinOccurs();
    // 0x060003ED  slot 65535  RVA 0x037A77C4
    internal void set_MinOccurs(System.Decimal value);
    // 0x060003EE  slot 65535  RVA 0x037A77CC
    internal void SetKeyValues(System.Data.DataKey key, object[] keyValues, int record);
    // 0x060003EF  slot 65535  RVA 0x037A7868
    internal System.Data.DataRow FindByIndex(System.Data.Index ndx, object[] key);
    // 0x060003F0  slot 65535  RVA 0x037A7904
    internal System.Data.DataRow FindMergeTarget(System.Data.DataRow row, System.Data.DataKey key, System.Data.Index ndx);
    // 0x060003F1  slot 65535  RVA 0x037A7980
    private void SetMergeRecords(System.Data.DataRow row, int newRecord, int oldRecord, System.Data.DataRowAction action);
    // 0x060003F2  slot 65535  RVA 0x037A7D34
    internal System.Data.DataRow MergeRow(System.Data.DataRow row, System.Data.DataRow targetRow, bool preserveChanges, System.Data.Index idxSearch);
    // 0x060003F3  slot 15  RVA 0x037A8724
    protected virtual System.Data.DataTable CreateInstance();
    // 0x060003F4  slot 16  RVA 0x037A87B4
    public virtual System.Data.DataTable Clone();
    // 0x060003F5  slot 65535  RVA 0x037A87BC
    internal System.Data.DataTable Clone(System.Data.DataSet cloneDS);
    // 0x060003F6  slot 65535  RVA 0x037A89B0
    private System.Data.DataTable IncrementalCloneTo(System.Data.DataTable sourceTable, System.Data.DataTable targetTable);
    // 0x060003F7  slot 65535  RVA 0x037A8CBC
    private System.Data.DataTable CloneHierarchy(System.Data.DataTable sourceTable, System.Data.DataSet ds, System.Collections.Hashtable visitedMap);
    // 0x060003F8  slot 65535  RVA 0x0379FAF8
    private System.Data.DataTable CloneTo(System.Data.DataTable clone, System.Data.DataSet cloneDS, bool skipExpressionColumns);
    // 0x060003F9  slot 7  RVA 0x037A9100
    public virtual System.ComponentModel.ISite get_Site();
    // 0x060003FA  slot 65535  RVA 0x037A9108
    internal void AddRow(System.Data.DataRow row, int proposedID);
    // 0x060003FB  slot 65535  RVA 0x037A9118
    internal void InsertRow(System.Data.DataRow row, int proposedID, int pos);
    // 0x060003FC  slot 65535  RVA 0x037A9124
    internal void InsertRow(System.Data.DataRow row, long proposedID, int pos, bool fireEvent);
    // 0x060003FD  slot 65535  RVA 0x037A9CFC
    internal void CheckNotModifying(System.Data.DataRow row);
    // 0x060003FE  slot 65535  RVA 0x037A9D28
    public void Clear();
    // 0x060003FF  slot 65535  RVA 0x037A9D30
    internal void Clear(bool clearAll);
    // 0x06000400  slot 65535  RVA 0x037AA654
    internal void CascadeAll(System.Data.DataRow row, System.Data.DataRowAction action);
    // 0x06000401  slot 65535  RVA 0x037AA718
    internal void CommitRow(System.Data.DataRow row);
    // 0x06000402  slot 65535  RVA 0x037AA8F4
    internal int Compare(string s1, string s2);
    // 0x06000403  slot 65535  RVA 0x037AA8FC
    internal int Compare(string s1, string s2, System.Globalization.CompareInfo comparer);
    // 0x06000404  slot 65535  RVA 0x037AAA64
    internal int IndexOf(string s1, string s2);
    // 0x06000405  slot 65535  RVA 0x037AAAB0
    internal bool IsSuffix(string s1, string s2);
    // 0x06000406  slot 65535  RVA 0x037AAAFC
    internal void DeleteRow(System.Data.DataRow row);
    // 0x06000407  slot 65535  RVA 0x037AAB60
    internal string FormatSortString(System.Data.IndexField[] indexDesc);
    // 0x06000408  slot 65535  RVA 0x037AACA4
    internal void FreeRecord(int record);
    // 0x06000409  slot 65535  RVA 0x037AACC0
    internal System.Data.Index GetIndex(string sort, System.Data.DataViewRowState recordStates, System.Data.IFilter rowFilter);
    // 0x0600040A  slot 65535  RVA 0x037AB0AC
    internal System.Data.Index GetIndex(System.Data.IndexField[] indexDesc, System.Data.DataViewRowState recordStates, System.Data.IFilter rowFilter);
    // 0x0600040B  slot 65535  RVA 0x037AB288
    internal System.Collections.Generic.List<System.Data.DataViewListener> GetListeners();
    // 0x0600040C  slot 65535  RVA 0x037A4F0C
    internal int GetSpecialHashCode(string name);
    // 0x0600040D  slot 65535  RVA 0x037A8260
    internal void InsertRow(System.Data.DataRow row, long proposedID);
    // 0x0600040E  slot 65535  RVA 0x037ABFDC
    internal int NewRecord();
    // 0x0600040F  slot 65535  RVA 0x037AC0D4
    internal int NewUninitializedRecord();
    // 0x06000410  slot 65535  RVA 0x037ABFE4
    internal int NewRecord(int sourceRecord);
    // 0x06000411  slot 65535  RVA 0x037A3224
    internal System.Data.DataRow NewEmptyRow();
    // 0x06000412  slot 65535  RVA 0x037AC0F0
    private System.Data.DataRow NewUninitializedRow();
    // 0x06000413  slot 65535  RVA 0x037AC1C4
    public System.Data.DataRow NewRow();
    // 0x06000414  slot 65535  RVA 0x037AC290
    internal System.Data.DataRow CreateEmptyRow();
    // 0x06000415  slot 65535  RVA 0x037AC1FC
    private void NewRowCreated(System.Data.DataRow row);
    // 0x06000416  slot 65535  RVA 0x037AC128
    internal System.Data.DataRow NewRow(int record);
    // 0x06000417  slot 17  RVA 0x037AC63C
    protected virtual System.Data.DataRow NewRowFromBuilder(System.Data.DataRowBuilder builder);
    // 0x06000418  slot 18  RVA 0x037AC69C
    protected virtual System.Type GetRowType();
    // 0x06000419  slot 65535  RVA 0x037AC714
    protected internal System.Data.DataRow[] NewRowArray(int size);
    // 0x0600041A  slot 65535  RVA 0x037AC8C8
    internal bool get_NeedColumnChangeEvents();
    // 0x0600041B  slot 19  RVA 0x037AC908
    protected internal virtual void OnColumnChanging(System.Data.DataColumnChangeEventArgs e);
    // 0x0600041C  slot 20  RVA 0x037AC9E8
    protected internal virtual void OnColumnChanged(System.Data.DataColumnChangeEventArgs e);
    // 0x0600041D  slot 21  RVA 0x037ACAC8
    protected virtual void OnPropertyChanging(System.ComponentModel.PropertyChangedEventArgs pcevent);
    // 0x0600041E  slot 65535  RVA 0x037ACBA8
    internal void OnRemoveColumnInternal(System.Data.DataColumn column);
    // 0x0600041F  slot 22  RVA 0x037ACBB8
    protected virtual void OnRemoveColumn(System.Data.DataColumn column);
    // 0x06000420  slot 65535  RVA 0x037AA844
    private System.Data.DataRowChangeEventArgs OnRowChanged(System.Data.DataRowChangeEventArgs args, System.Data.DataRow eRow, System.Data.DataRowAction eAction);
    // 0x06000421  slot 65535  RVA 0x037AA794
    private System.Data.DataRowChangeEventArgs OnRowChanging(System.Data.DataRowChangeEventArgs args, System.Data.DataRow eRow, System.Data.DataRowAction eAction);
    // 0x06000422  slot 23  RVA 0x037ACBBC
    protected virtual void OnRowChanged(System.Data.DataRowChangeEventArgs e);
    // 0x06000423  slot 24  RVA 0x037ACC9C
    protected virtual void OnRowChanging(System.Data.DataRowChangeEventArgs e);
    // 0x06000424  slot 25  RVA 0x037ACD7C
    protected virtual void OnRowDeleting(System.Data.DataRowChangeEventArgs e);
    // 0x06000425  slot 26  RVA 0x037ACE5C
    protected virtual void OnRowDeleted(System.Data.DataRowChangeEventArgs e);
    // 0x06000426  slot 27  RVA 0x037ACF3C
    protected virtual void OnTableCleared(System.Data.DataTableClearEventArgs e);
    // 0x06000427  slot 28  RVA 0x037AD01C
    protected virtual void OnTableClearing(System.Data.DataTableClearEventArgs e);
    // 0x06000428  slot 29  RVA 0x037AD0FC
    protected virtual void OnTableNewRow(System.Data.DataTableNewRowEventArgs e);
    // 0x06000429  slot 65535  RVA 0x037AAD00
    internal System.Data.IndexField[] ParseSortString(string sortString);
    // 0x0600042A  slot 65535  RVA 0x037A6240
    internal void RaisePropertyChanging(string name);
    // 0x0600042B  slot 65535  RVA 0x037AD1DC
    internal void RecordChanged(int record);
    // 0x0600042C  slot 65535  RVA 0x037AD368
    internal void RecordChanged(int[] oldIndex, int[] newIndex);
    // 0x0600042D  slot 65535  RVA 0x037AB428
    internal void RecordStateChanged(int record, System.Data.DataViewRowState oldState, System.Data.DataViewRowState newState);
    // 0x0600042E  slot 65535  RVA 0x037AB5CC
    internal void RecordStateChanged(int record1, System.Data.DataViewRowState oldState1, System.Data.DataViewRowState newState1, int record2, System.Data.DataViewRowState oldState2, System.Data.DataViewRowState newState2);
    // 0x0600042F  slot 65535  RVA 0x037AD564
    internal int[] RemoveRecordFromIndexes(System.Data.DataRow row, System.Data.DataRowVersion version);
    // 0x06000430  slot 65535  RVA 0x037AD760
    internal int[] InsertRecordToIndexes(System.Data.DataRow row, System.Data.DataRowVersion version);
    // 0x06000431  slot 65535  RVA 0x037AD904
    internal void SilentlySetValue(System.Data.DataRow dr, System.Data.DataColumn dc, System.Data.DataRowVersion version, object newValue);
    // 0x06000432  slot 65535  RVA 0x037AE278
    internal void RemoveRow(System.Data.DataRow row, bool check);
    // 0x06000433  slot 30  RVA 0x037AE41C
    public virtual void Reset();
    // 0x06000434  slot 65535  RVA 0x0379FAF0
    internal void ResetIndexes();
    // 0x06000435  slot 65535  RVA 0x037AE67C
    internal void ResetInternalIndexes(System.Data.DataColumn column);
    // 0x06000436  slot 65535  RVA 0x037AE874
    internal void RollbackRow(System.Data.DataRow row);
    // 0x06000437  slot 65535  RVA 0x037ABDA0
    private System.Data.DataRowChangeEventArgs RaiseRowChanged(System.Data.DataRowChangeEventArgs args, System.Data.DataRow eRow, System.Data.DataRowAction eAction);
    // 0x06000438  slot 65535  RVA 0x037AE904
    private System.Data.DataRowChangeEventArgs RaiseRowChanging(System.Data.DataRowChangeEventArgs args, System.Data.DataRow eRow, System.Data.DataRowAction eAction);
    // 0x06000439  slot 65535  RVA 0x037AB290
    private System.Data.DataRowChangeEventArgs RaiseRowChanging(System.Data.DataRowChangeEventArgs args, System.Data.DataRow eRow, System.Data.DataRowAction eAction, bool fireEvent);
    // 0x0600043A  slot 65535  RVA 0x037A7A40
    internal void SetNewRecord(System.Data.DataRow row, int proposedRecord, System.Data.DataRowAction action, bool isInMerge, bool fireEvent, bool suppressEnsurePropertyChanged);
    // 0x0600043B  slot 65535  RVA 0x037A94A8
    private void SetNewRecordWorker(System.Data.DataRow row, int proposedRecord, System.Data.DataRowAction action, bool isInMerge, bool suppressEnsurePropertyChanged, int position, bool fireEvent, System.Exception deferredException);
    // 0x0600043C  slot 65535  RVA 0x037A7AA4
    internal void SetOldRecord(System.Data.DataRow row, int proposedRecord);
    // 0x0600043D  slot 65535  RVA 0x037A3AD8
    private void RestoreShadowIndexes();
    // 0x0600043E  slot 65535  RVA 0x037A3A94
    private void SetShadowIndexes();
    // 0x0600043F  slot 65535  RVA 0x037AEADC
    internal void ShadowIndexCopy();
    // 0x06000440  slot 3  RVA 0x037AEB64
    public virtual string ToString();
    // 0x06000441  slot 65535  RVA 0x037AE8C4
    internal bool UpdatingCurrent(System.Data.DataRow row, System.Data.DataRowAction action);
    // 0x06000442  slot 65535  RVA 0x037AEBDC
    internal System.Data.DataColumn AddUniqueKey(int position);
    // 0x06000443  slot 65535  RVA 0x037AEE68
    internal System.Data.DataColumn AddUniqueKey();
    // 0x06000444  slot 65535  RVA 0x037AEE70
    internal System.Data.DataColumn AddForeignKey(System.Data.DataColumn parentKey);
    // 0x06000445  slot 65535  RVA 0x037AEF20
    internal void UpdatePropertyDescriptorCollectionCache();
    // 0x06000446  slot 65535  RVA 0x037AEF28
    internal System.ComponentModel.PropertyDescriptorCollection GetPropertyDescriptorCollection(System.Attribute[] attributes);
    // 0x06000447  slot 65535  RVA 0x037A09FC
    internal System.Xml.XmlQualifiedName get_TypeName();
    // 0x06000448  slot 65535  RVA 0x037AF174
    internal void set_TypeName(System.Xml.XmlQualifiedName value);
    // 0x06000449  slot 65535  RVA 0x037AF17C
    public void Merge(System.Data.DataTable table);
    // 0x0600044A  slot 65535  RVA 0x037AF188
    public void Merge(System.Data.DataTable table, bool preserveChanges, System.Data.MissingSchemaAction missingSchemaAction);
    // 0x0600044B  slot 65535  RVA 0x037AF408
    public void WriteXml(System.Xml.XmlWriter writer, System.Data.XmlWriteMode mode, bool writeHierarchy);
    // 0x0600044C  slot 65535  RVA 0x037AF7AC
    private bool CheckForClosureOnExpressions(System.Data.DataTable dt, bool writeHierarchy);
    // 0x0600044D  slot 65535  RVA 0x037A0B04
    private bool CheckForClosureOnExpressionTables(System.Collections.Generic.List<System.Data.DataTable> tableList);
    // 0x0600044E  slot 65535  RVA 0x037AFBCC
    public void WriteXmlSchema(System.Xml.XmlWriter writer, bool writeHierarchy);
    // 0x0600044F  slot 65535  RVA 0x037AFEF8
    private void RestoreConstraint(bool originalEnforceConstraint);
    // 0x06000450  slot 65535  RVA 0x037AFF5C
    private bool IsEmptyXml(System.Xml.XmlReader reader);
    // 0x06000451  slot 65535  RVA 0x037B0138
    internal System.Data.XmlReadMode ReadXml(System.Xml.XmlReader reader, System.Data.XmlReadMode mode, bool denyResolving);
    // 0x06000452  slot 65535  RVA 0x037B19AC
    internal void ReadEndElement(System.Xml.XmlReader reader);
    // 0x06000453  slot 65535  RVA 0x037B1A50
    internal void ReadXDRSchema(System.Xml.XmlReader reader);
    // 0x06000454  slot 65535  RVA 0x037B2DF0
    internal bool MoveToElement(System.Xml.XmlReader reader, int depth);
    // 0x06000455  slot 65535  RVA 0x037B0FF8
    private void ReadXmlDiffgram(System.Xml.XmlReader reader);
    // 0x06000456  slot 65535  RVA 0x037B2EA8
    internal void ReadXSDSchema(System.Xml.XmlReader reader, bool denyResolving);
    // 0x06000457  slot 65535  RVA 0x037B1AC4
    internal void ReadXmlSchema(System.Xml.XmlReader reader, bool denyResolving);
    // 0x06000458  slot 65535  RVA 0x037AF86C
    private void CreateTableList(System.Data.DataTable currentTable, System.Collections.Generic.List<System.Data.DataTable> tableList);
    // 0x06000459  slot 65535  RVA 0x037B3048
    private void CreateRelationList(System.Collections.Generic.List<System.Data.DataTable> tableList, System.Collections.Generic.List<System.Data.DataRelation> relationList);
    // 0x0600045A  slot 65535  RVA 0x037B3520
    public static System.Xml.Schema.XmlSchemaComplexType GetDataTableSchema(System.Xml.Schema.XmlSchemaSet schemaSet);
    // 0x0600045B  slot 11  RVA 0x037B372C
    private virtual sealed System.Xml.Schema.XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema();
    // 0x0600045C  slot 31  RVA 0x037B373C
    protected virtual System.Xml.Schema.XmlSchema GetSchema();
    // 0x0600045D  slot 12  RVA 0x037B3920
    private virtual sealed void System.Xml.Serialization.IXmlSerializable.ReadXml(System.Xml.XmlReader reader);
    // 0x0600045E  slot 13  RVA 0x037B3AF4
    private virtual sealed void System.Xml.Serialization.IXmlSerializable.WriteXml(System.Xml.XmlWriter writer);
    // 0x0600045F  slot 32  RVA 0x037B3B2C
    protected virtual void ReadXmlSerializable(System.Xml.XmlReader reader);
    // 0x06000460  slot 65535  RVA 0x037B3B38
    internal System.Collections.Hashtable get_RowDiffId();
    // 0x06000461  slot 65535  RVA 0x037B3BA0
    internal int get_ObjectID();
    // 0x06000462  slot 65535  RVA 0x037B3BA8
    internal void AddDependentColumn(System.Data.DataColumn expressionColumn);
    // 0x06000463  slot 65535  RVA 0x037B3C90
    internal void RemoveDependentColumn(System.Data.DataColumn expressionColumn);
    // 0x06000464  slot 65535  RVA 0x037B3D30
    internal void EvaluateExpressions();
    // 0x06000465  slot 65535  RVA 0x037AB804
    internal void EvaluateExpressions(System.Data.DataRow row, System.Data.DataRowAction action, System.Collections.Generic.List<System.Data.DataRow> cachedRows);
    // 0x06000466  slot 65535  RVA 0x037B4068
    internal void EvaluateExpressions(System.Data.DataColumn column);
    // 0x06000467  slot 65535  RVA 0x037AA518
    internal void EvaluateDependentExpressions(System.Data.DataColumn column);
    // 0x06000468  slot 65535  RVA 0x037ADA7C
    internal void EvaluateDependentExpressions(System.Collections.Generic.List<System.Data.DataColumn> columns, System.Data.DataRow row, System.Data.DataRowVersion version, System.Collections.Generic.List<System.Data.DataRow> cachedRows);
    // 0x17000096
    public FieldType CaseSensitive { get; set; }
    // 0x17000097
    public FieldType AreIndexEventsSuspended { get; set; }
    // 0x17000098
    public ReturnType IsTypedDataTable { get; set; }
    // 0x17000099
    public ReturnType SelfNested { get; set; }
    // 0x1700009A
    public T LiveIndexes { get; set; }
    // 0x1700009B
    public T RemotingFormat { get; set; }
    // 0x1700009C
    public FieldType UKColumnPositionForInference { get; set; }
    // 0x1700009D
    public FieldType ChildRelations { get; set; }
    // 0x1700009E
    public T Columns { get; set; }
    // 0x1700009F
    public U CompareInfo { get; set; }
    // 0x170000A0
    public T Constraints { get; set; }
    // 0x170000A1
    public T DataSet { get; set; }
    // 0x170000A2
    public T DisplayExpressionInternal { get; set; }
    // 0x170000A3
    public T EnforceConstraints { get; set; }
    // 0x170000A4
    public T SuspendEnforceConstraints { get; set; }
    // 0x170000A5
    public T ExtendedProperties { get; set; }
    // 0x170000A6
    public T FormatProvider { get; set; }
    // 0x170000A7
    public T Locale { get; set; }
    // 0x170000A8
    public T MinimumCapacity { get; set; }
    // 0x170000A9
    public T RecordCapacity { get; set; }
    // 0x170000AA
    public T ElementColumnCount { get; set; }
    // 0x170000AB
    public T ParentRelations { get; set; }
    // 0x170000AC
    public T MergingData { get; set; }
    // 0x170000AD
    public T NestedParentRelations { get; set; }
    // 0x170000AE
    public T SchemaLoading { get; set; }
    // 0x170000AF
    public T NestedParentsCount { get; set; }
    // 0x170000B0
    public T PrimaryKey { get; set; }
    // 0x170000B1
    public T Rows { get; set; }
    // 0x170000B2
    public T TableName { get; set; }
    // 0x170000B3
    public T EncodedTableName { get; set; }
    // 0x170000B4
    public T Namespace { get; set; }
    // 0x170000B5
    public T Prefix { get; set; }
    // 0x170000B6
    public T XmlText { get; set; }
    // 0x170000B7
    public T MaxOccurs { get; set; }
    // 0x170000B8
    public T MinOccurs { get; set; }
    // 0x170000B9
    public T Site { get; set; }
    // 0x170000BA
    public K NeedColumnChangeEvents { get; set; }
    // 0x170000BB
    public T TypeName { get; set; }
    // 0x170000BC
    public T RowDiffId { get; set; }
    // 0x170000BD
    public T ObjectID { get; set; }
  }
}

namespace System.Data
{
  // token 0x0200003C
  public sealed class DataTableClearEventArgs : System.EventArgs
  {
    // 0x04000123
    System.Data.DataTable <Table>k__BackingField;
    // 0x0600046B  slot 65535  RVA 0x03D46DF8
    public void .ctor(System.Data.DataTable dataTable);
  }
}

namespace System.Data
{
  // token 0x0200003D
  public sealed class DataTableClearEventHandler : System.MulticastDelegate
  {
    // 0x0600046C  slot 65535  RVA 0x03D46E70
    public void .ctor(object object, System.IntPtr method);
    // 0x0600046D  slot 13  RVA 0x03D46ED0
    public virtual void Invoke(object sender, System.Data.DataTableClearEventArgs e);
    // 0x0600046E  slot 14  RVA 0x03D47264
    public virtual System.IAsyncResult BeginInvoke(object sender, System.Data.DataTableClearEventArgs e, System.AsyncCallback callback, object object);
    // 0x0600046F  slot 15  RVA 0x03D47294
    public virtual void EndInvoke(System.IAsyncResult result);
  }
}

namespace System.Data
{
  // token 0x0200003E
  public sealed class DataTableCollection : System.Data.InternalDataCollectionBase
  {
    // 0x04000124
    System.Data.DataSet _dataSet;
    // 0x04000125
    System.Collections.ArrayList _list;
    // 0x04000126
    int _defaultNameIndex;
    // 0x04000127
    System.Data.DataTable[] _delayedAddRangeTables;
    // 0x04000128
    System.ComponentModel.CollectionChangeEventHandler _onCollectionChangedDelegate;
    // 0x04000129
    System.ComponentModel.CollectionChangeEventHandler _onCollectionChangingDelegate;
    // 0x0400012A
    int s_objectTypeCount;
    // 0x0400012B
    int _objectID;
    // 0x06000470  slot 65535  RVA 0x03D472A0
    internal void .ctor(System.Data.DataSet dataSet);
    // 0x06000471  slot 12  RVA 0x03D473FC
    protected virtual System.Collections.ArrayList get_List();
    // 0x06000472  slot 65535  RVA 0x03D47404
    internal int get_ObjectID();
    // 0x06000473  slot 65535  RVA 0x03D4740C
    public System.Data.DataTable get_Item(int index);
    // 0x06000474  slot 65535  RVA 0x03D475E4
    public System.Data.DataTable get_Item(string name);
    // 0x06000475  slot 65535  RVA 0x03D47968
    public System.Data.DataTable get_Item(string name, string tableNamespace);
    // 0x06000476  slot 65535  RVA 0x03D47C68
    internal System.Data.DataTable GetTable(string name, string ns);
    // 0x06000477  slot 65535  RVA 0x03D47D88
    internal System.Data.DataTable GetTableSmart(string name, string ns);
    // 0x06000478  slot 65535  RVA 0x03D47EC8
    public void Add(System.Data.DataTable table);
    // 0x06000479  slot 65535  RVA 0x03D48350
    private void ArrayAdd(System.Data.DataTable table);
    // 0x0600047A  slot 65535  RVA 0x03D48454
    internal string AssignName();
    // 0x0600047B  slot 65535  RVA 0x03D48238
    private void BaseAdd(System.Data.DataTable table);
    // 0x0600047C  slot 65535  RVA 0x03D488D4
    private void BaseGroupSwitch(System.Data.DataTable[] oldArray, int oldLength, System.Data.DataTable[] newArray, int newLength);
    // 0x0600047D  slot 65535  RVA 0x03D48A5C
    private void BaseRemove(System.Data.DataTable table);
    // 0x0600047E  slot 65535  RVA 0x03D48AD8
    internal bool CanRemove(System.Data.DataTable table, bool fThrowException);
    // 0x0600047F  slot 65535  RVA 0x03D49194
    public void Clear();
    // 0x06000480  slot 65535  RVA 0x03D4856C
    public bool Contains(string name);
    // 0x06000481  slot 65535  RVA 0x03D49460
    internal bool Contains(string name, string tableNamespace, bool checkProperty, bool caseSensitive);
    // 0x06000482  slot 65535  RVA 0x03D495E8
    internal bool Contains(string name, bool caseSensitive);
    // 0x06000483  slot 65535  RVA 0x03D49720
    public int IndexOf(System.Data.DataTable table);
    // 0x06000484  slot 65535  RVA 0x03D49810
    public int IndexOf(string tableName);
    // 0x06000485  slot 65535  RVA 0x03D4982C
    internal int IndexOf(string tableName, string tableNamespace, bool chekforNull);
    // 0x06000486  slot 65535  RVA 0x03D49894
    internal void ReplaceFromInference(System.Collections.Generic.List<System.Data.DataTable> tableList);
    // 0x06000487  slot 65535  RVA 0x03D476DC
    internal int InternalIndexOf(string tableName);
    // 0x06000488  slot 65535  RVA 0x03D47AC8
    internal int InternalIndexOf(string tableName, string tableNamespace);
    // 0x06000489  slot 65535  RVA 0x03D484A0
    private string MakeName(int index);
    // 0x0600048A  slot 65535  RVA 0x03D48374
    private void OnCollectionChanged(System.ComponentModel.CollectionChangeEventArgs ccevent);
    // 0x0600048B  slot 65535  RVA 0x03D48158
    private void OnCollectionChanging(System.ComponentModel.CollectionChangeEventArgs ccevent);
    // 0x0600048C  slot 65535  RVA 0x03D48664
    internal void RegisterName(string name, string tbNamespace);
    // 0x0600048D  slot 65535  RVA 0x03D4993C
    public void Remove(System.Data.DataTable table);
    // 0x0600048E  slot 65535  RVA 0x03D48F5C
    internal void UnregisterName(string name);
    // 0x170000BE
    public T List { get; set; }
    // 0x170000BF
    public T ObjectID { get; set; }
    // 0x170000C0
    public T Item { get; set; }
    // 0x170000C1
    public T Item { get; set; }
    // 0x170000C2
    public T Item { get; set; }
  }
}

namespace System.Data
{
  // token 0x0200003F
  public sealed class DataTableNewRowEventArgs : System.EventArgs
  {
    // 0x0400012C
    System.Data.DataRow <Row>k__BackingField;
    // 0x0600048F  slot 65535  RVA 0x03D49B2C
    public void .ctor(System.Data.DataRow dataRow);
  }
}

namespace System.Data
{
  // token 0x02000040
  public sealed class DataTableNewRowEventHandler : System.MulticastDelegate
  {
    // 0x06000490  slot 65535  RVA 0x03D49BA4
    public void .ctor(object object, System.IntPtr method);
    // 0x06000491  slot 13  RVA 0x03D49C04
    public virtual void Invoke(object sender, System.Data.DataTableNewRowEventArgs e);
    // 0x06000492  slot 14  RVA 0x03D49F98
    public virtual System.IAsyncResult BeginInvoke(object sender, System.Data.DataTableNewRowEventArgs e, System.AsyncCallback callback, object object);
    // 0x06000493  slot 15  RVA 0x03D49FC8
    public virtual void EndInvoke(System.IAsyncResult result);
  }
}

namespace System.Data
{
  // token 0x02000041
  internal sealed class DataTableTypeConverter : System.ComponentModel.ReferenceConverter
  {
    // 0x06000494  slot 65535  RVA 0x03D49FD4
    public void .ctor();
  }
}

  // token 0x02000043
  private sealed class DataRowReferenceComparer
  {
    // 0x04000147
    DataRowReferenceComparer s_default;
    // 0x060004D1  slot 65535  RVA 0x04F011B4
    private void .ctor();
    // 0x060004D2  slot 4  RVA 0x04F011BC
    public virtual sealed bool Equals(System.Data.DataRow x, System.Data.DataRow y);
    // 0x060004D3  slot 5  RVA 0x04F011C8
    public virtual sealed int GetHashCode(System.Data.DataRow obj);
    // 0x060004D4  slot 65535  RVA 0x04F011E0
    private static void .cctor();
  }

namespace System.Data
{
  // token 0x02000042
  public class DataView : System.ComponentModel.MarshalByValueComponent
  {
    // 0x0400012D
    System.Data.DataViewManager _dataViewManager;
    // 0x0400012E
    System.Data.DataTable _table;
    // 0x0400012F
    bool _locked;
    // 0x04000130
    System.Data.Index _index;
    // 0x04000131
    System.Collections.Generic.Dictionary<string, System.Data.Index> _findIndexes;
    // 0x04000132
    string _sort;
    // 0x04000133
    System.Comparison<System.Data.DataRow> _comparison;
    // 0x04000134
    System.Data.IFilter _rowFilter;
    // 0x04000135
    System.Data.DataViewRowState _recordStates;
    // 0x04000136
    bool _shouldOpen;
    // 0x04000137
    bool _open;
    // 0x04000138
    bool _allowNew;
    // 0x04000139
    bool _allowEdit;
    // 0x0400013A
    bool _allowDelete;
    // 0x0400013B
    bool _applyDefaultSort;
    // 0x0400013C
    System.Data.DataRow _addNewRow;
    // 0x0400013D
    System.ComponentModel.ListChangedEventArgs _addNewMoved;
    // 0x0400013E
    System.ComponentModel.ListChangedEventHandler _onListChanged;
    // 0x0400013F
    System.ComponentModel.ListChangedEventArgs s_resetEventArgs;
    // 0x04000140
    System.Data.DataViewRowState _delayedRecordStates;
    // 0x04000141
    bool _fEndInitInProgress;
    // 0x04000142
    System.Collections.Generic.Dictionary<System.Data.DataRow, System.Data.DataRowView> _rowViewCache;
    // 0x04000143
    System.Collections.Generic.Dictionary<System.Data.DataRow, System.Data.DataRowView> _rowViewBuffer;
    // 0x04000144
    System.Data.DataViewListener _dvListener;
    // 0x04000145
    int s_objectTypeCount;
    // 0x04000146
    int _objectID;
    // 0x06000495  slot 65535  RVA 0x03D4AAE4
    internal void .ctor(System.Data.DataTable table, bool locked);
    // 0x06000496  slot 65535  RVA 0x03D4B010
    public bool get_AllowDelete();
    // 0x06000497  slot 65535  RVA 0x03D4B018
    public bool get_AllowNew();
    // 0x06000498  slot 22  RVA 0x03D4B020
    public virtual sealed int get_Count();
    // 0x06000499  slot 65535  RVA 0x03D4B074
    private int get_CountFromIndex();
    // 0x0600049A  slot 65535  RVA 0x03D4B090
    public System.Data.DataViewManager get_DataViewManager();
    // 0x0600049B  slot 65535  RVA 0x03D4B098
    protected bool get_IsOpen();
    // 0x0600049C  slot 24  RVA 0x03D4B0A0
    private virtual sealed bool System.Collections.ICollection.get_IsSynchronized();
    // 0x0600049D  slot 65535  RVA 0x03D4B0A8
    public System.Data.DataViewRowState get_RowStateFilter();
    // 0x0600049E  slot 65535  RVA 0x03D4B0B0
    public string get_Sort();
    // 0x0600049F  slot 65535  RVA 0x03D4B108
    internal System.Comparison<System.Data.DataRow> get_SortComparison();
    // 0x060004A0  slot 23  RVA 0x03D4B110
    private virtual sealed object System.Collections.ICollection.get_SyncRoot();
    // 0x060004A1  slot 65535  RVA 0x03D4B114
    public System.Data.DataTable get_Table();
    // 0x060004A2  slot 10  RVA 0x03D4B11C
    private virtual sealed object System.Collections.IList.get_Item(int recordIndex);
    // 0x060004A3  slot 11  RVA 0x03D4B16C
    private virtual sealed void System.Collections.IList.set_Item(int recordIndex, object value);
    // 0x060004A4  slot 65535  RVA 0x03D4B144
    public System.Data.DataRowView get_Item(int recordIndex);
    // 0x060004A5  slot 26  RVA 0x03D4B2E8
    public virtual System.Data.DataRowView AddNew();
    // 0x060004A6  slot 65535  RVA 0x03D4B5B4
    private void CheckOpen();
    // 0x060004A7  slot 65535  RVA 0x03D4B748
    protected void Close();
    // 0x060004A8  slot 21  RVA 0x03D4B7A8
    public virtual sealed void CopyTo(System.Array array, int index);
    // 0x060004A9  slot 65535  RVA 0x03D4B944
    private void CopyTo(System.Data.DataRowView[] array, int index);
    // 0x060004AA  slot 65535  RVA 0x03D4BB04
    public void Delete(int index);
    // 0x060004AB  slot 65535  RVA 0x03D4BB2C
    internal void Delete(System.Data.DataRow row);
    // 0x060004AC  slot 8  RVA 0x03D4BEE4
    protected virtual void Dispose(bool disposing);
    // 0x060004AD  slot 65535  RVA 0x03D4BCEC
    internal void FinishAddNew(bool success);
    // 0x060004AE  slot 25  RVA 0x03D4BF1C
    public virtual sealed System.Collections.IEnumerator GetEnumerator();
    // 0x060004AF  slot 15  RVA 0x03D4BF9C
    private virtual sealed bool System.Collections.IList.get_IsReadOnly();
    // 0x060004B0  slot 16  RVA 0x03D4BFA4
    private virtual sealed bool System.Collections.IList.get_IsFixedSize();
    // 0x060004B1  slot 12  RVA 0x03D4BFAC
    private virtual sealed int System.Collections.IList.Add(object value);
    // 0x060004B2  slot 14  RVA 0x03D4C04C
    private virtual sealed void System.Collections.IList.Clear();
    // 0x060004B3  slot 13  RVA 0x03D4C0BC
    private virtual sealed bool System.Collections.IList.Contains(object value);
    // 0x060004B4  slot 17  RVA 0x03D4C154
    private virtual sealed int System.Collections.IList.IndexOf(object value);
    // 0x060004B5  slot 65535  RVA 0x03D4B630
    internal int IndexOf(System.Data.DataRowView rowview);
    // 0x060004B6  slot 65535  RVA 0x03D4C1E0
    private int IndexOfDataRowView(System.Data.DataRowView rowview);
    // 0x060004B7  slot 18  RVA 0x03D4C23C
    private virtual sealed void System.Collections.IList.Insert(int index, object value);
    // 0x060004B8  slot 19  RVA 0x03D4C2AC
    private virtual sealed void System.Collections.IList.Remove(object value);
    // 0x060004B9  slot 20  RVA 0x03D4C420
    private virtual sealed void System.Collections.IList.RemoveAt(int index);
    // 0x060004BA  slot 27  RVA 0x03D4C448
    internal abstract System.Data.IFilter GetFilter();
    // 0x060004BB  slot 65535  RVA 0x03D4C450
    private int GetRecord(int recordIndex);
    // 0x060004BC  slot 65535  RVA 0x03D4B1DC
    internal System.Data.DataRow GetRow(int index);
    // 0x060004BD  slot 65535  RVA 0x03D4B904
    private System.Data.DataRowView GetRowView(int record);
    // 0x060004BE  slot 65535  RVA 0x03D4B284
    private System.Data.DataRowView GetRowView(System.Data.DataRow dr);
    // 0x060004BF  slot 28  RVA 0x03D4C618
    protected virtual void IndexListChanged(object sender, System.ComponentModel.ListChangedEventArgs e);
    // 0x060004C0  slot 65535  RVA 0x03D4C6AC
    internal void IndexListChangedInternal(System.ComponentModel.ListChangedEventArgs e);
    // 0x060004C1  slot 65535  RVA 0x03D4C768
    internal void MaintainDataView(System.ComponentModel.ListChangedType changedType, System.Data.DataRow row, bool trackAddRemove);
    // 0x060004C2  slot 29  RVA 0x03D4CC18
    protected virtual void OnListChanged(System.ComponentModel.ListChangedEventArgs e);
    // 0x060004C3  slot 65535  RVA 0x03D4CFA4
    protected void Reset();
    // 0x060004C4  slot 65535  RVA 0x03D4C9C4
    internal void ResetRowViewCache();
    // 0x060004C5  slot 65535  RVA 0x03D4CFCC
    internal void SetDataViewManager(System.Data.DataViewManager dataViewManager);
    // 0x060004C6  slot 30  RVA 0x03D4D260
    internal abstract void SetIndex(string newSort, System.Data.DataViewRowState newRowStates, System.Data.IFilter newRowFilter);
    // 0x060004C7  slot 65535  RVA 0x03D4D268
    internal void SetIndex2(string newSort, System.Data.DataViewRowState newRowStates, System.Data.IFilter newRowFilter, bool fireEvent);
    // 0x060004C8  slot 65535  RVA 0x03D4B78C
    protected void UpdateIndex();
    // 0x060004C9  slot 31  RVA 0x03D4D7AC
    protected virtual void UpdateIndex(bool force);
    // 0x060004CA  slot 65535  RVA 0x03D4D478
    internal void UpdateIndex(bool force, bool fireEvent);
    // 0x060004CB  slot 65535  RVA 0x03D4D9A8
    internal void ChildRelationCollectionChanged(object sender, System.ComponentModel.CollectionChangeEventArgs e);
    // 0x060004CC  slot 65535  RVA 0x03D4DBC4
    internal void ParentRelationCollectionChanged(object sender, System.ComponentModel.CollectionChangeEventArgs e);
    // 0x060004CD  slot 32  RVA 0x03D4DDE0
    protected virtual void ColumnCollectionChanged(object sender, System.ComponentModel.CollectionChangeEventArgs e);
    // 0x060004CE  slot 65535  RVA 0x03D4DFFC
    internal void ColumnCollectionChangedInternal(object sender, System.ComponentModel.CollectionChangeEventArgs e);
    // 0x060004CF  slot 65535  RVA 0x03D4E00C
    internal int get_ObjectID();
    // 0x060004D0  slot 65535  RVA 0x03D4E014
    private static void .cctor();
    // 0x170000C3
    public T AllowDelete { get; set; }
    // 0x170000C4
    public T AllowNew { get; set; }
    // 0x170000C5
    public T Count { get; set; }
    // 0x170000C6
    public T CountFromIndex { get; set; }
    // 0x170000C7
    public T DataViewManager { get; set; }
    // 0x170000C8
    public T IsOpen { get; set; }
    // 0x170000C9
    public T System.Collections.ICollection.IsSynchronized { get; set; }
    // 0x170000CA
    public T RowStateFilter { get; set; }
    // 0x170000CB
    public T Sort { get; set; }
    // 0x170000CC
    public T SortComparison { get; set; }
    // 0x170000CD
    public T System.Collections.ICollection.SyncRoot { get; set; }
    // 0x170000CE
    public TProcessor Table { get; set; }
    // 0x170000CF
    public ArrayType System.Collections.IList.Item { get; set; }
    // 0x170000D0
    public ReturnType Item { get; set; }
    // 0x170000D1
    public T System.Collections.IList.IsReadOnly { get; set; }
    // 0x170000D2
    public T System.Collections.IList.IsFixedSize { get; set; }
    // 0x170000D3
    public T ObjectID { get; set; }
  }
}

namespace System.Data
{
  // token 0x02000044
  internal sealed class DataViewListener
  {
    // 0x04000148
    System.WeakReference _dvWeak;
    // 0x04000149
    System.Data.DataTable _table;
    // 0x0400014A
    System.Data.Index _index;
    // 0x0400014B
    int _objectID;
    // 0x060004D5  slot 65535  RVA 0x03D4ADA8
    internal void .ctor(System.Data.DataView dv);
    // 0x060004D6  slot 65535  RVA 0x03D4E090
    private void ChildRelationCollectionChanged(object sender, System.ComponentModel.CollectionChangeEventArgs e);
    // 0x060004D7  slot 65535  RVA 0x03D4E178
    private void ParentRelationCollectionChanged(object sender, System.ComponentModel.CollectionChangeEventArgs e);
    // 0x060004D8  slot 65535  RVA 0x03D4E238
    private void ColumnCollectionChanged(object sender, System.ComponentModel.CollectionChangeEventArgs e);
    // 0x060004D9  slot 65535  RVA 0x03D4E308
    internal void MaintainDataView(System.ComponentModel.ListChangedType changedType, System.Data.DataRow row, bool trackAddRemove);
    // 0x060004DA  slot 65535  RVA 0x03D4E3E4
    internal void IndexListChanged(System.ComponentModel.ListChangedEventArgs e);
    // 0x060004DB  slot 65535  RVA 0x03D4AE30
    internal void RegisterMetaDataEvents(System.Data.DataTable table);
    // 0x060004DC  slot 65535  RVA 0x03D4B7A0
    internal void UnregisterMetaDataEvents();
    // 0x060004DD  slot 65535  RVA 0x03D4E68C
    private void UnregisterMetaDataEvents(bool updateListeners);
    // 0x060004DE  slot 65535  RVA 0x03D4D8BC
    internal void RegisterListChangedEvent(System.Data.Index index);
    // 0x060004DF  slot 65535  RVA 0x03D4D7B8
    internal void UnregisterListChangedEvent();
    // 0x060004E0  slot 65535  RVA 0x03D4E150
    private void CleanUp(bool updateListeners);
    // 0x060004E1  slot 65535  RVA 0x03D4E4A4
    private void RegisterListener(System.Data.DataTable table);
  }
}

namespace System.Data
{
  // token 0x02000045
  public class DataViewManager : System.ComponentModel.MarshalByValueComponent
  {
    // 0x0400014C
    System.Data.DataViewSettingCollection _dataViewSettingsCollection;
    // 0x0400014D
    int _nViews;
    // 0x0400014E
    System.NotSupportedException s_notSupported;
    // 0x060004E2  slot 65535  RVA 0x03D4E928
    public System.Data.DataViewSettingCollection get_DataViewSettings();
    // 0x060004E3  slot 65535  RVA 0x03D4E930
    private static void .cctor();
    // 0x170000D4
    public T DataViewSettings { get; set; }
  }
}

namespace System.Data
{
  // token 0x02000046
  public sealed enum DataViewRowState
  {
    // 0x0400014F
    int value__;
    // 0x04000150
    System.Data.DataViewRowState None;
    // 0x04000151
    System.Data.DataViewRowState Unchanged;
    // 0x04000152
    System.Data.DataViewRowState Added;
    // 0x04000153
    System.Data.DataViewRowState Deleted;
    // 0x04000154
    System.Data.DataViewRowState ModifiedCurrent;
    // 0x04000155
    System.Data.DataViewRowState ModifiedOriginal;
    // 0x04000156
    System.Data.DataViewRowState OriginalRows;
    // 0x04000157
    System.Data.DataViewRowState CurrentRows;
  }
}

namespace System.Data
{
  // token 0x02000047
  public class DataViewSetting
  {
    // 0x04000158
    System.Data.DataViewManager _dataViewManager;
    // 0x04000159
    System.Data.DataTable _table;
    // 0x0400015A
    string _sort;
    // 0x0400015B
    string _rowFilter;
    // 0x0400015C
    System.Data.DataViewRowState _rowStateFilter;
    // 0x0400015D
    bool _applyDefaultSort;
    // 0x060004E4  slot 65535  RVA 0x03D4E9A4
    internal void .ctor();
    // 0x060004E5  slot 65535  RVA 0x03D4EA14
    public bool get_ApplyDefaultSort();
    // 0x060004E6  slot 65535  RVA 0x03D4EA1C
    internal void SetDataViewManager(System.Data.DataViewManager dataViewManager);
    // 0x060004E7  slot 65535  RVA 0x03D4EA30
    internal void SetDataTable(System.Data.DataTable table);
    // 0x060004E8  slot 65535  RVA 0x03D4EA44
    public string get_RowFilter();
    // 0x060004E9  slot 65535  RVA 0x03D4EA4C
    public System.Data.DataViewRowState get_RowStateFilter();
    // 0x060004EA  slot 65535  RVA 0x03D4EA54
    public string get_Sort();
    // 0x170000D5
    public T ApplyDefaultSort { get; set; }
    // 0x170000D6
    public T RowFilter { get; set; }
    // 0x170000D7
    public T RowStateFilter { get; set; }
    // 0x170000D8
    public T Sort { get; set; }
  }
}

namespace System.Data
{
  // token 0x02000048
  public class DataViewSettingCollection
  {
    // 0x0400015E
    System.Data.DataViewManager _dataViewManager;
    // 0x0400015F
    System.Collections.Hashtable _list;
    // 0x060004EB  slot 4  RVA 0x03D4EA5C
    public virtual System.Data.DataViewSetting get_Item(System.Data.DataTable table);
    // 0x060004EC  slot 5  RVA 0x03D4EB64
    public virtual void set_Item(System.Data.DataTable table, System.Data.DataViewSetting value);
    // 0x060004ED  slot 65535  RVA 0x03D4EBEC
    internal void Remove(System.Data.DataTable table);
    // 0x170000D9
    public T Item { get; set; }
  }
}

namespace System.Data
{
  // token 0x02000049
  internal sealed class DefaultValueTypeConverter : System.ComponentModel.StringConverter
  {
    // 0x060004EE  slot 65535  RVA 0x03D52DCC
    public void .ctor();
    // 0x060004EF  slot 7  RVA 0x03D52DD4
    public virtual object ConvertTo(System.ComponentModel.ITypeDescriptorContext context, System.Globalization.CultureInfo culture, object value, System.Type destinationType);
    // 0x060004F0  slot 6  RVA 0x03D52F9C
    public virtual object ConvertFrom(System.ComponentModel.ITypeDescriptorContext context, System.Globalization.CultureInfo culture, object value);
  }
}

namespace System.Data
{
  // token 0x0200004A
  internal sealed enum Aggregate
  {
    // 0x04000160
    int value__;
    // 0x04000161
    System.Data.Aggregate None;
    // 0x04000162
    System.Data.Aggregate Sum;
    // 0x04000163
    System.Data.Aggregate Avg;
    // 0x04000164
    System.Data.Aggregate Min;
    // 0x04000165
    System.Data.Aggregate Max;
    // 0x04000166
    System.Data.Aggregate Count;
    // 0x04000167
    System.Data.Aggregate StDev;
    // 0x04000168
    System.Data.Aggregate Var;
  }
}

namespace System.Data
{
  // token 0x0200004B
  internal sealed class AggregateNode : System.Data.ExpressionNode
  {
    // 0x04000169
    System.Data.AggregateType _type;
    // 0x0400016A
    System.Data.Aggregate _aggregate;
    // 0x0400016B
    bool _local;
    // 0x0400016C
    string _relationName;
    // 0x0400016D
    string _columnName;
    // 0x0400016E
    System.Data.DataTable _childTable;
    // 0x0400016F
    System.Data.DataColumn _column;
    // 0x04000170
    System.Data.DataRelation _relation;
    // 0x060004F1  slot 65535  RVA 0x03FF690C
    internal void .ctor(System.Data.DataTable table, System.Data.FunctionId aggregateType, string columnName);
    // 0x060004F2  slot 65535  RVA 0x03FF6918
    internal void .ctor(System.Data.DataTable table, System.Data.FunctionId aggregateType, string columnName, bool local, string relationName);
    // 0x060004F3  slot 5  RVA 0x03FF6A18
    internal abstract void Bind(System.Data.DataTable table, System.Collections.Generic.List<System.Data.DataColumn> list);
    // 0x060004F4  slot 65535  RVA 0x03FF6C54
    internal static void Bind(System.Data.DataRelation relation, System.Collections.Generic.List<System.Data.DataColumn> list);
    // 0x060004F5  slot 6  RVA 0x03FF6DCC
    internal abstract object Eval();
    // 0x060004F6  slot 7  RVA 0x03FF6DE0
    internal abstract object Eval(System.Data.DataRow row, System.Data.DataRowVersion version);
    // 0x060004F7  slot 8  RVA 0x03FF7164
    internal abstract object Eval(int[] records);
    // 0x060004F8  slot 9  RVA 0x03FF71E8
    internal abstract bool IsConstant();
    // 0x060004F9  slot 10  RVA 0x03FF71F0
    internal abstract bool IsTableConstant();
    // 0x060004FA  slot 11  RVA 0x03FF71F8
    internal abstract bool HasLocalAggregate();
    // 0x060004FB  slot 12  RVA 0x03FF7200
    internal abstract bool HasRemoteAggregate();
    // 0x060004FC  slot 14  RVA 0x03FF7210
    internal abstract bool DependsOn(System.Data.DataColumn column);
    // 0x060004FD  slot 13  RVA 0x03FF7258
    internal abstract System.Data.ExpressionNode Optimize();
  }
}

  // token 0x0200004D
  private sealed enum DataTypePrecedence
  {
    // 0x04000174
    int value__;
    // 0x04000175
    DataTypePrecedence SqlDateTime;
    // 0x04000176
    DataTypePrecedence DateTimeOffset;
    // 0x04000177
    DataTypePrecedence DateTime;
    // 0x04000178
    DataTypePrecedence TimeSpan;
    // 0x04000179
    DataTypePrecedence SqlDouble;
    // 0x0400017A
    DataTypePrecedence Double;
    // 0x0400017B
    DataTypePrecedence SqlSingle;
    // 0x0400017C
    DataTypePrecedence Single;
    // 0x0400017D
    DataTypePrecedence SqlDecimal;
    // 0x0400017E
    DataTypePrecedence Decimal;
    // 0x0400017F
    DataTypePrecedence SqlMoney;
    // 0x04000180
    DataTypePrecedence UInt64;
    // 0x04000181
    DataTypePrecedence SqlInt64;
    // 0x04000182
    DataTypePrecedence Int64;
    // 0x04000183
    DataTypePrecedence UInt32;
    // 0x04000184
    DataTypePrecedence SqlInt32;
    // 0x04000185
    DataTypePrecedence Int32;
    // 0x04000186
    DataTypePrecedence UInt16;
    // 0x04000187
    DataTypePrecedence SqlInt16;
    // 0x04000188
    DataTypePrecedence Int16;
    // 0x04000189
    DataTypePrecedence Byte;
    // 0x0400018A
    DataTypePrecedence SqlByte;
    // 0x0400018B
    DataTypePrecedence SByte;
    // 0x0400018C
    DataTypePrecedence Error;
    // 0x0400018D
    DataTypePrecedence SqlBoolean;
    // 0x0400018E
    DataTypePrecedence Boolean;
    // 0x0400018F
    DataTypePrecedence SqlGuid;
    // 0x04000190
    DataTypePrecedence SqlString;
    // 0x04000191
    DataTypePrecedence String;
    // 0x04000192
    DataTypePrecedence SqlXml;
    // 0x04000193
    DataTypePrecedence SqlChars;
    // 0x04000194
    DataTypePrecedence Char;
    // 0x04000195
    DataTypePrecedence SqlBytes;
    // 0x04000196
    DataTypePrecedence SqlBinary;
  }

namespace System.Data
{
  // token 0x0200004C
  internal class BinaryNode : System.Data.ExpressionNode
  {
    // 0x04000171
    int _op;
    // 0x04000172
    System.Data.ExpressionNode _left;
    // 0x04000173
    System.Data.ExpressionNode _right;
    // 0x060004FE  slot 65535  RVA 0x03FF9D38
    internal void .ctor(System.Data.DataTable table, int op, System.Data.ExpressionNode left, System.Data.ExpressionNode right);
    // 0x060004FF  slot 5  RVA 0x03FF9D78
    internal abstract void Bind(System.Data.DataTable table, System.Collections.Generic.List<System.Data.DataColumn> list);
    // 0x06000500  slot 6  RVA 0x03FF9DD8
    internal abstract object Eval();
    // 0x06000501  slot 7  RVA 0x03FF9DEC
    internal abstract object Eval(System.Data.DataRow row, System.Data.DataRowVersion version);
    // 0x06000502  slot 8  RVA 0x03FFFB78
    internal abstract object Eval(int[] recordNos);
    // 0x06000503  slot 9  RVA 0x03FFFB94
    internal abstract bool IsConstant();
    // 0x06000504  slot 10  RVA 0x03FFFBEC
    internal abstract bool IsTableConstant();
    // 0x06000505  slot 11  RVA 0x03FFFC44
    internal abstract bool HasLocalAggregate();
    // 0x06000506  slot 12  RVA 0x03FFFC9C
    internal abstract bool HasRemoteAggregate();
    // 0x06000507  slot 14  RVA 0x03FFFCF4
    internal abstract bool DependsOn(System.Data.DataColumn column);
    // 0x06000508  slot 13  RVA 0x03FFFD5C
    internal abstract System.Data.ExpressionNode Optimize();
    // 0x06000509  slot 65535  RVA 0x040002B8
    internal void SetTypeMismatchError(int op, System.Type left, System.Type right);
    // 0x0600050A  slot 65535  RVA 0x040002F4
    private static object Eval(System.Data.ExpressionNode expr, System.Data.DataRow row, System.Data.DataRowVersion version, int[] recordNos);
    // 0x0600050B  slot 65535  RVA 0x04000320
    internal int BinaryCompare(object vLeft, object vRight, System.Data.Common.StorageType resultType, int op);
    // 0x0600050C  slot 65535  RVA 0x04000328
    internal int BinaryCompare(object vLeft, object vRight, System.Data.Common.StorageType resultType, int op, System.Globalization.CompareInfo comparer);
    // 0x0600050D  slot 65535  RVA 0x03FF9E08
    private object EvalBinaryOp(int op, System.Data.ExpressionNode left, System.Data.ExpressionNode right, System.Data.DataRow row, System.Data.DataRowVersion version, int[] recordNos);
    // 0x0600050E  slot 65535  RVA 0x04001988
    private DataTypePrecedence GetPrecedence(System.Data.Common.StorageType storageType);
    // 0x0600050F  slot 65535  RVA 0x040019AC
    private static System.Data.Common.StorageType GetPrecedenceType(DataTypePrecedence code);
    // 0x06000510  slot 65535  RVA 0x040019D0
    private bool IsMixed(System.Data.Common.StorageType left, System.Data.Common.StorageType right);
    // 0x06000511  slot 65535  RVA 0x04001A40
    private bool IsMixedSql(System.Data.Common.StorageType left, System.Data.Common.StorageType right);
    // 0x06000512  slot 65535  RVA 0x040015A0
    internal System.Data.Common.StorageType ResultType(System.Data.Common.StorageType left, System.Data.Common.StorageType right, bool lc, bool rc, int op);
    // 0x06000513  slot 65535  RVA 0x0400121C
    internal System.Data.Common.StorageType ResultSqlType(System.Data.Common.StorageType left, System.Data.Common.StorageType right, bool lc, bool rc, int op);
    // 0x06000514  slot 65535  RVA 0x04001AB0
    private int SqlResultType(int typeCode);
  }
}

namespace System.Data
{
  // token 0x0200004E
  internal sealed class LikeNode : System.Data.BinaryNode
  {
    // 0x04000197
    int _kind;
    // 0x04000198
    string _pattern;
    // 0x06000515  slot 65535  RVA 0x03EB8018
    internal void .ctor(System.Data.DataTable table, int op, System.Data.ExpressionNode left, System.Data.ExpressionNode right);
    // 0x06000516  slot 7  RVA 0x03EB8020
    internal abstract object Eval(System.Data.DataRow row, System.Data.DataRowVersion version);
    // 0x06000517  slot 65535  RVA 0x03EB85D8
    internal string AnalyzePattern(string pat);
  }
}

namespace System.Data
{
  // token 0x0200004F
  internal sealed class ConstNode : System.Data.ExpressionNode
  {
    // 0x04000199
    object _val;
    // 0x06000518  slot 65535  RVA 0x040060A0
    internal void .ctor(System.Data.DataTable table, System.Data.ValueType type, object constant);
    // 0x06000519  slot 65535  RVA 0x03FFFFA8
    internal void .ctor(System.Data.DataTable table, System.Data.ValueType type, object constant, bool fParseQuotes);
    // 0x0600051A  slot 5  RVA 0x04006BF8
    internal abstract void Bind(System.Data.DataTable table, System.Collections.Generic.List<System.Data.DataColumn> list);
    // 0x0600051B  slot 6  RVA 0x04006C00
    internal abstract object Eval();
    // 0x0600051C  slot 7  RVA 0x04006C08
    internal abstract object Eval(System.Data.DataRow row, System.Data.DataRowVersion version);
    // 0x0600051D  slot 8  RVA 0x04006C14
    internal abstract object Eval(int[] recordNos);
    // 0x0600051E  slot 9  RVA 0x04006C20
    internal abstract bool IsConstant();
    // 0x0600051F  slot 10  RVA 0x04006C28
    internal abstract bool IsTableConstant();
    // 0x06000520  slot 11  RVA 0x04006C30
    internal abstract bool HasLocalAggregate();
    // 0x06000521  slot 12  RVA 0x04006C38
    internal abstract bool HasRemoteAggregate();
    // 0x06000522  slot 13  RVA 0x04006C40
    internal abstract System.Data.ExpressionNode Optimize();
    // 0x06000523  slot 65535  RVA 0x0400672C
    private object SmallestDecimal(object constant);
    // 0x06000524  slot 65535  RVA 0x040060A8
    private object SmallestNumeric(object constant);
  }
}

namespace System.Data
{
  // token 0x02000050
  internal sealed class DataExpression
  {
    // 0x0400019A
    string _originalExpression;
    // 0x0400019B
    bool _parsed;
    // 0x0400019C
    bool _bound;
    // 0x0400019D
    System.Data.ExpressionNode _expr;
    // 0x0400019E
    System.Data.DataTable _table;
    // 0x0400019F
    System.Data.Common.StorageType _storageType;
    // 0x040001A0
    System.Type _dataType;
    // 0x040001A1
    System.Data.DataColumn[] _dependency;
    // 0x06000525  slot 65535  RVA 0x03654C9C
    internal void .ctor(System.Data.DataTable table, string expression);
    // 0x06000526  slot 65535  RVA 0x03654CA4
    internal void .ctor(System.Data.DataTable table, string expression, System.Type type);
    // 0x06000527  slot 65535  RVA 0x03654F8C
    internal string get_Expression();
    // 0x06000528  slot 65535  RVA 0x03654FE0
    internal bool get_HasValue();
    // 0x06000529  slot 65535  RVA 0x03654E98
    internal void Bind(System.Data.DataTable table);
    // 0x0600052A  slot 65535  RVA 0x036529CC
    internal bool DependsOn(System.Data.DataColumn column);
    // 0x0600052B  slot 65535  RVA 0x03654FF0
    internal object Evaluate();
    // 0x0600052C  slot 65535  RVA 0x03654FFC
    internal object Evaluate(System.Data.DataRow row, System.Data.DataRowVersion version);
    // 0x0600052D  slot 4  RVA 0x0365521C
    public virtual sealed bool Invoke(System.Data.DataRow row, System.Data.DataRowVersion version);
    // 0x0600052E  slot 65535  RVA 0x036555F4
    internal System.Data.DataColumn[] GetDependency();
    // 0x0600052F  slot 65535  RVA 0x036555FC
    internal bool IsTableAggregate();
    // 0x06000530  slot 65535  RVA 0x03655614
    internal static bool IsUnknown(object value);
    // 0x06000531  slot 65535  RVA 0x03655678
    internal bool HasLocalAggregate();
    // 0x06000532  slot 65535  RVA 0x03655690
    internal bool HasRemoteAggregate();
    // 0x06000533  slot 65535  RVA 0x03655304
    internal static bool ToBoolean(object value);
    // 0x170000DA
    public T Expression { get; set; }
    // 0x170000DB
    public T HasValue { get; set; }
  }
}

namespace System.Data
{
  // token 0x02000051
  internal interface ExpressionNode
  {
    // 0x040001A2
    System.Data.DataTable _table;
    // 0x06000534  slot 65535  RVA 0x03D5ABC4
    protected void .ctor(System.Data.DataTable table);
    // 0x06000535  slot 65535  RVA 0x03D5ABF0
    internal System.IFormatProvider get_FormatProvider();
    // 0x06000536  slot 4  RVA 0x03D5AC68
    internal abstract bool get_IsSqlColumn();
    // 0x06000537  slot 65535  RVA 0x03D5AC70
    protected System.Data.DataTable get_table();
    // 0x06000538  slot 65535  RVA 0x03D5AC78
    protected void BindTable(System.Data.DataTable table);
    // 0x06000539  slot 5  no body
    internal abstract void Bind(System.Data.DataTable table, System.Collections.Generic.List<System.Data.DataColumn> list);
    // 0x0600053A  slot 6  no body
    internal abstract object Eval();
    // 0x0600053B  slot 7  no body
    internal abstract object Eval(System.Data.DataRow row, System.Data.DataRowVersion version);
    // 0x0600053C  slot 8  no body
    internal abstract object Eval(int[] recordNos);
    // 0x0600053D  slot 9  no body
    internal abstract bool IsConstant();
    // 0x0600053E  slot 10  no body
    internal abstract bool IsTableConstant();
    // 0x0600053F  slot 11  no body
    internal abstract bool HasLocalAggregate();
    // 0x06000540  slot 12  no body
    internal abstract bool HasRemoteAggregate();
    // 0x06000541  slot 13  no body
    internal abstract System.Data.ExpressionNode Optimize();
    // 0x06000542  slot 14  RVA 0x03D5AC80
    internal abstract bool DependsOn(System.Data.DataColumn column);
    // 0x06000543  slot 65535  RVA 0x03D5AC88
    internal static bool IsInteger(System.Data.Common.StorageType type);
    // 0x06000544  slot 65535  RVA 0x03D5ACAC
    internal static bool IsIntegerSql(System.Data.Common.StorageType type);
    // 0x06000545  slot 65535  RVA 0x03D5ACE4
    internal static bool IsSigned(System.Data.Common.StorageType type);
    // 0x06000546  slot 65535  RVA 0x03D5AD4C
    internal static bool IsSignedSql(System.Data.Common.StorageType type);
    // 0x06000547  slot 65535  RVA 0x03D5ADC4
    internal static bool IsUnsigned(System.Data.Common.StorageType type);
    // 0x06000548  slot 65535  RVA 0x03D5ADF0
    internal static bool IsUnsignedSql(System.Data.Common.StorageType type);
    // 0x06000549  slot 65535  RVA 0x03D5AE2C
    internal static bool IsNumeric(System.Data.Common.StorageType type);
    // 0x0600054A  slot 65535  RVA 0x03D5AE4C
    internal static bool IsNumericSql(System.Data.Common.StorageType type);
    // 0x0600054B  slot 65535  RVA 0x03D5AD2C
    internal static bool IsFloat(System.Data.Common.StorageType type);
    // 0x0600054C  slot 65535  RVA 0x03D5AD88
    internal static bool IsFloatSql(System.Data.Common.StorageType type);
    // 0x170000DC
    public T FormatProvider { get; set; }
    // 0x170000DD
    public T IsSqlColumn { get; set; }
    // 0x170000DE
    public T table { get; set; }
  }
}

namespace System.Data
{
  // token 0x02000052
  internal sealed enum ValueType
  {
    // 0x040001A3
    int value__;
    // 0x040001A4
    System.Data.ValueType Unknown;
    // 0x040001A5
    System.Data.ValueType Null;
    // 0x040001A6
    System.Data.ValueType Bool;
    // 0x040001A7
    System.Data.ValueType Numeric;
    // 0x040001A8
    System.Data.ValueType Str;
    // 0x040001A9
    System.Data.ValueType Float;
    // 0x040001AA
    System.Data.ValueType Decimal;
    // 0x040001AB
    System.Data.ValueType Object;
    // 0x040001AC
    System.Data.ValueType Date;
  }
}

namespace System.Data
{
  // token 0x02000053
  internal sealed enum Nodes
  {
    // 0x040001AD
    int value__;
    // 0x040001AE
    System.Data.Nodes Noop;
    // 0x040001AF
    System.Data.Nodes Unop;
    // 0x040001B0
    System.Data.Nodes UnopSpec;
    // 0x040001B1
    System.Data.Nodes Binop;
    // 0x040001B2
    System.Data.Nodes BinopSpec;
    // 0x040001B3
    System.Data.Nodes Zop;
    // 0x040001B4
    System.Data.Nodes Call;
    // 0x040001B5
    System.Data.Nodes Const;
    // 0x040001B6
    System.Data.Nodes Name;
    // 0x040001B7
    System.Data.Nodes Paren;
    // 0x040001B8
    System.Data.Nodes Conv;
  }
}

  // token 0x02000055
  private sealed struct ReservedWords
  {
    // 0x040001CB
    string _word;
    // 0x040001CC
    System.Data.Tokens _token;
    // 0x040001CD
    int _op;
    // 0x06000566  slot 65535  RVA 0x04F01240
    internal void .ctor(string word, System.Data.Tokens token, int op);
  }

namespace System.Data
{
  // token 0x02000054
  internal sealed class ExpressionParser
  {
    // 0x040001B9
    ReservedWords[] s_reservedwords;
    // 0x040001BA
    char _escape;
    // 0x040001BB
    char _decimalSeparator;
    // 0x040001BC
    char _listSeparator;
    // 0x040001BD
    char _exponentL;
    // 0x040001BE
    char _exponentU;
    // 0x040001BF
    char[] _text;
    // 0x040001C0
    int _pos;
    // 0x040001C1
    int _start;
    // 0x040001C2
    System.Data.Tokens _token;
    // 0x040001C3
    int _op;
    // 0x040001C4
    System.Data.OperatorInfo[] _ops;
    // 0x040001C5
    int _topOperator;
    // 0x040001C6
    int _topNode;
    // 0x040001C7
    System.Data.DataTable _table;
    // 0x040001C8
    System.Data.ExpressionNode[] _nodeStack;
    // 0x040001C9
    int _prevOperand;
    // 0x040001CA
    System.Data.ExpressionNode _expression;
    // 0x0600054D  slot 65535  RVA 0x03D5AECC
    internal void .ctor(System.Data.DataTable table);
    // 0x0600054E  slot 65535  RVA 0x03D5AF74
    internal void LoadExpression(string data);
    // 0x0600054F  slot 65535  RVA 0x03D5B054
    internal void StartScan();
    // 0x06000550  slot 65535  RVA 0x03D5B110
    internal System.Data.ExpressionNode Parse();
    // 0x06000551  slot 65535  RVA 0x03D5C670
    private System.Data.ExpressionNode ParseAggregateArgument(System.Data.FunctionId aggregate);
    // 0x06000552  slot 65535  RVA 0x03D5C628
    private System.Data.ExpressionNode NodePop();
    // 0x06000553  slot 65535  RVA 0x03D5C5D8
    private System.Data.ExpressionNode NodePeek();
    // 0x06000554  slot 65535  RVA 0x03D5C530
    private void NodePush(System.Data.ExpressionNode node);
    // 0x06000555  slot 65535  RVA 0x03D5C280
    private void BuildExpression(int pri);
    // 0x06000556  slot 65535  RVA 0x03D5C4E8
    internal void CheckToken(System.Data.Tokens token);
    // 0x06000557  slot 65535  RVA 0x03D5BED0
    internal System.Data.Tokens Scan();
    // 0x06000558  slot 65535  RVA 0x03D5CC58
    private void ScanNumeric();
    // 0x06000559  slot 65535  RVA 0x03D5D024
    private void ScanName();
    // 0x0600055A  slot 65535  RVA 0x03D5CB34
    private void ScanName(char chEnd, char esc, string charsToEscape);
    // 0x0600055B  slot 65535  RVA 0x03D5C9AC
    private void ScanDate();
    // 0x0600055C  slot 65535  RVA 0x03D5CDA4
    private void ScanBinaryConstant();
    // 0x0600055D  slot 65535  RVA 0x03D5CDBC
    private void ScanReserved();
    // 0x0600055E  slot 65535  RVA 0x03D5CA50
    private void ScanString(char escape);
    // 0x0600055F  slot 65535  RVA 0x03D5C4BC
    internal void ScanToken(System.Data.Tokens token);
    // 0x06000560  slot 65535  RVA 0x03D5C94C
    private void ScanWhite();
    // 0x06000561  slot 65535  RVA 0x03D5D0C0
    private bool IsWhiteSpace(char ch);
    // 0x06000562  slot 65535  RVA 0x03D5CFEC
    private bool IsAlphaNumeric(char ch);
    // 0x06000563  slot 65535  RVA 0x03D5CDA8
    private bool IsDigit(char ch);
    // 0x06000564  slot 65535  RVA 0x03D5D094
    private bool IsAlpha(char ch);
    // 0x06000565  slot 65535  RVA 0x03D5D0D4
    private static void .cctor();
  }
}

namespace System.Data
{
  // token 0x02000056
  internal sealed enum Tokens
  {
    // 0x040001CE
    int value__;
    // 0x040001CF
    System.Data.Tokens None;
    // 0x040001D0
    System.Data.Tokens Name;
    // 0x040001D1
    System.Data.Tokens Numeric;
    // 0x040001D2
    System.Data.Tokens Decimal;
    // 0x040001D3
    System.Data.Tokens Float;
    // 0x040001D4
    System.Data.Tokens BinaryConst;
    // 0x040001D5
    System.Data.Tokens StringConst;
    // 0x040001D6
    System.Data.Tokens Date;
    // 0x040001D7
    System.Data.Tokens ListSeparator;
    // 0x040001D8
    System.Data.Tokens LeftParen;
    // 0x040001D9
    System.Data.Tokens RightParen;
    // 0x040001DA
    System.Data.Tokens ZeroOp;
    // 0x040001DB
    System.Data.Tokens UnaryOp;
    // 0x040001DC
    System.Data.Tokens BinaryOp;
    // 0x040001DD
    System.Data.Tokens Child;
    // 0x040001DE
    System.Data.Tokens Parent;
    // 0x040001DF
    System.Data.Tokens Dot;
    // 0x040001E0
    System.Data.Tokens Unknown;
    // 0x040001E1
    System.Data.Tokens EOS;
  }
}

namespace System.Data
{
  // token 0x02000057
  internal sealed class OperatorInfo
  {
    // 0x040001E2
    System.Data.Nodes _type;
    // 0x040001E3
    int _op;
    // 0x040001E4
    int _priority;
    // 0x06000567  slot 65535  RVA 0x03EC2564
    internal void .ctor(System.Data.Nodes type, int op, int pri);
  }
}

namespace System.Data
{
  // token 0x02000058
  public class InvalidExpressionException : System.Data.DataException
  {
    // 0x06000568  slot 65535  RVA 0x03EB7FC0
    protected void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x06000569  slot 65535  RVA 0x03EB8008
    public void .ctor();
    // 0x0600056A  slot 65535  RVA 0x03EB8010
    public void .ctor(string s);
  }
}

namespace System.Data
{
  // token 0x02000059
  public class EvaluateException : System.Data.InvalidExpressionException
  {
    // 0x0600056B  slot 65535  RVA 0x03D5457C
    protected void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x0600056C  slot 65535  RVA 0x03D545C4
    public void .ctor();
    // 0x0600056D  slot 65535  RVA 0x03D545CC
    public void .ctor(string s);
  }
}

namespace System.Data
{
  // token 0x0200005A
  public class SyntaxErrorException : System.Data.InvalidExpressionException
  {
    // 0x0600056E  slot 65535  RVA 0x03F0C110
    protected void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x0600056F  slot 65535  RVA 0x03F0C158
    public void .ctor();
    // 0x06000570  slot 65535  RVA 0x03F0C160
    public void .ctor(string s);
  }
}

namespace System.Data
{
  // token 0x0200005B
  internal sealed class ExprException
  {
    // 0x06000571  slot 65535  RVA 0x03D596F4
    private static System.OverflowException _Overflow(string error);
    // 0x06000572  slot 65535  RVA 0x03D59754
    private static System.Data.InvalidExpressionException _Expr(string error);
    // 0x06000573  slot 65535  RVA 0x03D597B4
    private static System.Data.SyntaxErrorException _Syntax(string error);
    // 0x06000574  slot 65535  RVA 0x03D59814
    private static System.Data.EvaluateException _Eval(string error);
    // 0x06000575  slot 65535  RVA 0x03D59874
    private static System.Data.EvaluateException _Eval(string error, System.Exception innerException);
    // 0x06000576  slot 65535  RVA 0x03D598D4
    public static System.Exception InvokeArgument();
    // 0x06000577  slot 65535  RVA 0x03D59918
    public static System.Exception NYI(string moreinfo);
    // 0x06000578  slot 65535  RVA 0x03D5996C
    public static System.Exception MissingOperand(System.Data.OperatorInfo before);
    // 0x06000579  slot 65535  RVA 0x03D59A08
    public static System.Exception MissingOperator(string token);
    // 0x0600057A  slot 65535  RVA 0x03D59A5C
    public static System.Exception TypeMismatch(string expr);
    // 0x0600057B  slot 65535  RVA 0x03D59AB0
    public static System.Exception FunctionArgumentOutOfRange(string arg, string func);
    // 0x0600057C  slot 65535  RVA 0x03D59B18
    public static System.Exception ExpressionTooComplex();
    // 0x0600057D  slot 65535  RVA 0x03D59B5C
    public static System.Exception UnboundName(string name);
    // 0x0600057E  slot 65535  RVA 0x03D59BB0
    public static System.Exception InvalidString(string str);
    // 0x0600057F  slot 65535  RVA 0x03D59C04
    public static System.Exception UndefinedFunction(string name);
    // 0x06000580  slot 65535  RVA 0x03D59C58
    public static System.Exception SyntaxError();
    // 0x06000581  slot 65535  RVA 0x03D59C9C
    public static System.Exception FunctionArgumentCount(string name);
    // 0x06000582  slot 65535  RVA 0x03D59CF0
    public static System.Exception MissingRightParen();
    // 0x06000583  slot 65535  RVA 0x03D59D34
    public static System.Exception UnknownToken(string token, int position);
    // 0x06000584  slot 65535  RVA 0x03D59DE4
    public static System.Exception UnknownToken(System.Data.Tokens tokExpected, System.Data.Tokens tokCurr, int position);
    // 0x06000585  slot 65535  RVA 0x03D59F24
    public static System.Exception DatatypeConvertion(System.Type type1, System.Type type2);
    // 0x06000586  slot 65535  RVA 0x03D59FBC
    public static System.Exception DatavalueConvertion(object value, System.Type type, System.Exception innerException);
    // 0x06000587  slot 65535  RVA 0x03D5A054
    public static System.Exception InvalidName(string name);
    // 0x06000588  slot 65535  RVA 0x03D5A0A8
    public static System.Exception InvalidDate(string date);
    // 0x06000589  slot 65535  RVA 0x03D5A0FC
    public static System.Exception NonConstantArgument();
    // 0x0600058A  slot 65535  RVA 0x03D5A140
    public static System.Exception InvalidPattern(string pat);
    // 0x0600058B  slot 65535  RVA 0x03D5A194
    public static System.Exception InWithoutParentheses();
    // 0x0600058C  slot 65535  RVA 0x03D5A1D8
    public static System.Exception InWithoutList();
    // 0x0600058D  slot 65535  RVA 0x03D5A21C
    public static System.Exception InvalidIsSyntax();
    // 0x0600058E  slot 65535  RVA 0x03D4F2D4
    public static System.Exception Overflow(System.Type type);
    // 0x0600058F  slot 65535  RVA 0x03D5A260
    public static System.Exception ArgumentType(string function, int arg, System.Type type);
    // 0x06000590  slot 65535  RVA 0x03D5A334
    public static System.Exception ArgumentTypeInteger(string function, int arg);
    // 0x06000591  slot 65535  RVA 0x03D5A3E4
    public static System.Exception TypeMismatchInBinop(int op, System.Type type1, System.Type type2);
    // 0x06000592  slot 65535  RVA 0x03D5A4C0
    public static System.Exception AmbiguousBinop(int op, System.Type type1, System.Type type2);
    // 0x06000593  slot 65535  RVA 0x03D5A59C
    public static System.Exception UnsupportedOperator(int op);
    // 0x06000594  slot 65535  RVA 0x03D5A62C
    public static System.Exception InvalidNameBracketing(string name);
    // 0x06000595  slot 65535  RVA 0x03D5A680
    public static System.Exception MissingOperandBefore(string op);
    // 0x06000596  slot 65535  RVA 0x03D5A6D4
    public static System.Exception TooManyRightParentheses();
    // 0x06000597  slot 65535  RVA 0x03D5A718
    public static System.Exception UnresolvedRelation(string name, string expr);
    // 0x06000598  slot 65535  RVA 0x03D5A77C
    internal static System.Data.EvaluateException BindFailure(string relationName);
    // 0x06000599  slot 65535  RVA 0x03D5A7D0
    public static System.Exception AggregateArgument();
    // 0x0600059A  slot 65535  RVA 0x03D5A814
    public static System.Exception AggregateUnbound(string expr);
    // 0x0600059B  slot 65535  RVA 0x03D5A868
    public static System.Exception EvalNoContext();
    // 0x0600059C  slot 65535  RVA 0x03D5A8AC
    public static System.Exception ExpressionUnbound(string expr);
    // 0x0600059D  slot 65535  RVA 0x03D5A900
    public static System.Exception ComputeNotAggregate(string expr);
    // 0x0600059E  slot 65535  RVA 0x03D5A954
    public static System.Exception FilterConvertion(string expr);
    // 0x0600059F  slot 65535  RVA 0x03D5A9A8
    public static System.Exception LookupArgument();
    // 0x060005A0  slot 65535  RVA 0x03D5A9EC
    public static System.Exception InvalidType(string typeName);
    // 0x060005A1  slot 65535  RVA 0x03D5AA40
    public static System.Exception InvalidHoursArgument();
    // 0x060005A2  slot 65535  RVA 0x03D5AA84
    public static System.Exception InvalidMinutesArgument();
    // 0x060005A3  slot 65535  RVA 0x03D5AAC8
    public static System.Exception InvalidTimeZoneRange();
    // 0x060005A4  slot 65535  RVA 0x03D5AB0C
    public static System.Exception MismatchKindandTimeSpan();
    // 0x060005A5  slot 65535  RVA 0x03D5AB50
    public static System.Exception UnsupportedDataType(System.Type type);
  }
}

namespace System.Data
{
  // token 0x0200005C
  internal sealed class FunctionNode : System.Data.ExpressionNode
  {
    // 0x040001E5
    string _name;
    // 0x040001E6
    int _info;
    // 0x040001E7
    int _argumentCount;
    // 0x040001E8
    System.Data.ExpressionNode[] _arguments;
    // 0x040001E9
    System.Data.Function[] s_funcs;
    // 0x060005A6  slot 65535  RVA 0x03EAC994
    internal void .ctor(System.Data.DataTable table, string name);
    // 0x060005A7  slot 65535  RVA 0x03EACAE4
    internal void AddArgument(System.Data.ExpressionNode argument);
    // 0x060005A8  slot 5  RVA 0x03EACCF0
    internal abstract void Bind(System.Data.DataTable table, System.Collections.Generic.List<System.Data.DataColumn> list);
    // 0x060005A9  slot 6  RVA 0x03EAD21C
    internal abstract object Eval();
    // 0x060005AA  slot 7  RVA 0x03EAD230
    internal abstract object Eval(System.Data.DataRow row, System.Data.DataRowVersion version);
    // 0x060005AB  slot 8  RVA 0x03EAF824
    internal abstract object Eval(int[] recordNos);
    // 0x060005AC  slot 9  RVA 0x03EAF860
    internal abstract bool IsConstant();
    // 0x060005AD  slot 10  RVA 0x03EAF8FC
    internal abstract bool IsTableConstant();
    // 0x060005AE  slot 11  RVA 0x03EAF984
    internal abstract bool HasLocalAggregate();
    // 0x060005AF  slot 12  RVA 0x03EAFA0C
    internal abstract bool HasRemoteAggregate();
    // 0x060005B0  slot 14  RVA 0x03EAFA94
    internal abstract bool DependsOn(System.Data.DataColumn column);
    // 0x060005B1  slot 13  RVA 0x03EAFB30
    internal abstract System.Data.ExpressionNode Optimize();
    // 0x060005B2  slot 65535  RVA 0x03EADCC4
    private System.Type GetDataType(System.Data.ExpressionNode node);
    // 0x060005B3  slot 65535  RVA 0x03EADFC4
    private object EvalFunction(System.Data.FunctionId id, object[] argumentValues, System.Data.DataRow row, System.Data.DataRowVersion version);
    // 0x060005B4  slot 65535  RVA 0x03EAFD00
    internal System.Data.FunctionId get_Aggregate();
    // 0x060005B5  slot 65535  RVA 0x03EAFDB0
    internal bool get_IsAggregate();
    // 0x060005B6  slot 65535  RVA 0x03EACFE8
    internal void Check();
    // 0x060005B7  slot 65535  RVA 0x03EB0028
    private static void .cctor();
    // 0x170000DF
    public FieldType Aggregate { get; set; }
    // 0x170000E0
    public ReturnType IsAggregate { get; set; }
  }
}

namespace System.Data
{
  // token 0x0200005D
  internal sealed enum FunctionId
  {
    // 0x040001EA
    int value__;
    // 0x040001EB
    System.Data.FunctionId none;
    // 0x040001EC
    System.Data.FunctionId Ascii;
    // 0x040001ED
    System.Data.FunctionId Char;
    // 0x040001EE
    System.Data.FunctionId Charindex;
    // 0x040001EF
    System.Data.FunctionId Difference;
    // 0x040001F0
    System.Data.FunctionId Len;
    // 0x040001F1
    System.Data.FunctionId Lower;
    // 0x040001F2
    System.Data.FunctionId LTrim;
    // 0x040001F3
    System.Data.FunctionId Patindex;
    // 0x040001F4
    System.Data.FunctionId Replicate;
    // 0x040001F5
    System.Data.FunctionId Reverse;
    // 0x040001F6
    System.Data.FunctionId Right;
    // 0x040001F7
    System.Data.FunctionId RTrim;
    // 0x040001F8
    System.Data.FunctionId Soundex;
    // 0x040001F9
    System.Data.FunctionId Space;
    // 0x040001FA
    System.Data.FunctionId Str;
    // 0x040001FB
    System.Data.FunctionId Stuff;
    // 0x040001FC
    System.Data.FunctionId Substring;
    // 0x040001FD
    System.Data.FunctionId Upper;
    // 0x040001FE
    System.Data.FunctionId IsNull;
    // 0x040001FF
    System.Data.FunctionId Iif;
    // 0x04000200
    System.Data.FunctionId Convert;
    // 0x04000201
    System.Data.FunctionId cInt;
    // 0x04000202
    System.Data.FunctionId cBool;
    // 0x04000203
    System.Data.FunctionId cDate;
    // 0x04000204
    System.Data.FunctionId cDbl;
    // 0x04000205
    System.Data.FunctionId cStr;
    // 0x04000206
    System.Data.FunctionId Abs;
    // 0x04000207
    System.Data.FunctionId Acos;
    // 0x04000208
    System.Data.FunctionId In;
    // 0x04000209
    System.Data.FunctionId Trim;
    // 0x0400020A
    System.Data.FunctionId Sum;
    // 0x0400020B
    System.Data.FunctionId Avg;
    // 0x0400020C
    System.Data.FunctionId Min;
    // 0x0400020D
    System.Data.FunctionId Max;
    // 0x0400020E
    System.Data.FunctionId Count;
    // 0x0400020F
    System.Data.FunctionId StDev;
    // 0x04000210
    System.Data.FunctionId Var;
    // 0x04000211
    System.Data.FunctionId DateTimeOffset;
  }
}

namespace System.Data
{
  // token 0x0200005E
  internal sealed class Function
  {
    // 0x04000212
    string _name;
    // 0x04000213
    System.Data.FunctionId _id;
    // 0x04000214
    System.Type _result;
    // 0x04000215
    bool _isValidateArguments;
    // 0x04000216
    bool _isVariantArgumentList;
    // 0x04000217
    int _argumentCount;
    // 0x04000218
    System.Type[] _parameters;
    // 0x04000219
    string[] s_functionName;
    // 0x060005B8  slot 65535  RVA 0x03EABD38
    internal void .ctor(string name, System.Data.FunctionId id, System.Type result, bool IsValidateArguments, bool IsVariantArgumentList, int argumentCount, System.Type a1, System.Type a2, System.Type a3);
    // 0x060005B9  slot 65535  RVA 0x03EABF3C
    private static void .cctor();
  }
}

namespace System.Data
{
  // token 0x0200005F
  internal interface IFilter
  {
    // 0x060005BA  slot 0  no body
    public virtual bool Invoke(System.Data.DataRow row, System.Data.DataRowVersion version);
  }
}

namespace System.Data
{
  // token 0x02000060
  internal sealed class LookupNode : System.Data.ExpressionNode
  {
    // 0x0400021A
    string _relationName;
    // 0x0400021B
    string _columnName;
    // 0x0400021C
    System.Data.DataColumn _column;
    // 0x0400021D
    System.Data.DataRelation _relation;
    // 0x060005BB  slot 65535  RVA 0x03EB88B8
    internal void .ctor(System.Data.DataTable table, string columnName, string relationName);
    // 0x060005BC  slot 5  RVA 0x03EB88F0
    internal abstract void Bind(System.Data.DataTable table, System.Collections.Generic.List<System.Data.DataColumn> list);
    // 0x060005BD  slot 6  RVA 0x03EB8B18
    internal abstract object Eval();
    // 0x060005BE  slot 7  RVA 0x03EB8B48
    internal abstract object Eval(System.Data.DataRow row, System.Data.DataRowVersion version);
    // 0x060005BF  slot 8  RVA 0x03EB8C5C
    internal abstract object Eval(int[] recordNos);
    // 0x060005C0  slot 9  RVA 0x03EB8C98
    internal abstract bool IsConstant();
    // 0x060005C1  slot 10  RVA 0x03EB8CA0
    internal abstract bool IsTableConstant();
    // 0x060005C2  slot 11  RVA 0x03EB8CA8
    internal abstract bool HasLocalAggregate();
    // 0x060005C3  slot 12  RVA 0x03EB8CB0
    internal abstract bool HasRemoteAggregate();
    // 0x060005C4  slot 14  RVA 0x03EB8CB8
    internal abstract bool DependsOn(System.Data.DataColumn column);
    // 0x060005C5  slot 13  RVA 0x03EB8CC8
    internal abstract System.Data.ExpressionNode Optimize();
  }
}

namespace System.Data
{
  // token 0x02000061
  internal sealed class NameNode : System.Data.ExpressionNode
  {
    // 0x0400021E
    string _name;
    // 0x0400021F
    bool _found;
    // 0x04000220
    System.Data.DataColumn _column;
    // 0x060005C6  slot 65535  RVA 0x03EBBEB0
    internal void .ctor(System.Data.DataTable table, char[] text, int start, int pos);
    // 0x060005C7  slot 65535  RVA 0x03EBC118
    internal void .ctor(System.Data.DataTable table, string name);
    // 0x060005C8  slot 4  RVA 0x03EBC144
    internal abstract bool get_IsSqlColumn();
    // 0x060005C9  slot 5  RVA 0x03EBC160
    internal abstract void Bind(System.Data.DataTable table, System.Collections.Generic.List<System.Data.DataColumn> list);
    // 0x060005CA  slot 6  RVA 0x03EBC390
    internal abstract object Eval();
    // 0x060005CB  slot 7  RVA 0x03EBC3C0
    internal abstract object Eval(System.Data.DataRow row, System.Data.DataRowVersion version);
    // 0x060005CC  slot 8  RVA 0x03EBC46C
    internal abstract object Eval(int[] records);
    // 0x060005CD  slot 9  RVA 0x03EBC4A8
    internal abstract bool IsConstant();
    // 0x060005CE  slot 10  RVA 0x03EBC4B0
    internal abstract bool IsTableConstant();
    // 0x060005CF  slot 11  RVA 0x03EBC508
    internal abstract bool HasLocalAggregate();
    // 0x060005D0  slot 12  RVA 0x03EBC560
    internal abstract bool HasRemoteAggregate();
    // 0x060005D1  slot 14  RVA 0x03EBC5B8
    internal abstract bool DependsOn(System.Data.DataColumn column);
    // 0x060005D2  slot 13  RVA 0x03EBC628
    internal abstract System.Data.ExpressionNode Optimize();
    // 0x060005D3  slot 65535  RVA 0x03EBBEFC
    internal static string ParseName(char[] text, int start, int pos);
    // 0x170000E1
    public T IsSqlColumn { get; set; }
  }
}

namespace System.Data
{
  // token 0x02000062
  internal sealed class Operators
  {
    // 0x04000221
    int[] s_priority;
    // 0x04000222
    string[] s_looks;
    // 0x060005D4  slot 65535  RVA 0x03EC25A4
    internal static bool IsArithmetical(int op);
    // 0x060005D5  slot 65535  RVA 0x03EC25D0
    internal static bool IsLogical(int op);
    // 0x060005D6  slot 65535  RVA 0x03EC2610
    internal static bool IsRelational(int op);
    // 0x060005D7  slot 65535  RVA 0x03EC2620
    internal static int Priority(int op);
    // 0x060005D8  slot 65535  RVA 0x03EC26E8
    internal static string ToString(int op);
    // 0x060005D9  slot 65535  RVA 0x03EC27C4
    private static void .cctor();
  }
}

namespace System.Data
{
  // token 0x02000063
  internal sealed class UnaryNode : System.Data.ExpressionNode
  {
    // 0x04000223
    int _op;
    // 0x04000224
    System.Data.ExpressionNode _right;
    // 0x060005DA  slot 65535  RVA 0x03AD9614
    internal void .ctor(System.Data.DataTable table, int op, System.Data.ExpressionNode right);
    // 0x060005DB  slot 5  RVA 0x03AD9650
    internal abstract void Bind(System.Data.DataTable table, System.Collections.Generic.List<System.Data.DataColumn> list);
    // 0x060005DC  slot 6  RVA 0x03AD9678
    internal abstract object Eval();
    // 0x060005DD  slot 7  RVA 0x03AD968C
    internal abstract object Eval(System.Data.DataRow row, System.Data.DataRowVersion version);
    // 0x060005DE  slot 8  RVA 0x03AD9F00
    internal abstract object Eval(int[] recordNos);
    // 0x060005DF  slot 65535  RVA 0x03AD96D0
    private object EvalUnaryOp(int op, object vl);
    // 0x060005E0  slot 9  RVA 0x03AD9F20
    internal abstract bool IsConstant();
    // 0x060005E1  slot 10  RVA 0x03AD9F40
    internal abstract bool IsTableConstant();
    // 0x060005E2  slot 11  RVA 0x03AD9F60
    internal abstract bool HasLocalAggregate();
    // 0x060005E3  slot 12  RVA 0x03AD9F80
    internal abstract bool HasRemoteAggregate();
    // 0x060005E4  slot 14  RVA 0x03AD9FA0
    internal abstract bool DependsOn(System.Data.DataColumn column);
    // 0x060005E5  slot 13  RVA 0x03AD9FC4
    internal abstract System.Data.ExpressionNode Optimize();
  }
}

namespace System.Data
{
  // token 0x02000064
  internal sealed class ZeroOpNode : System.Data.ExpressionNode
  {
    // 0x04000225
    int _op;
    // 0x060005E6  slot 65535  RVA 0x04EFFD0C
    internal void .ctor(int op);
    // 0x060005E7  slot 5  RVA 0x04EFFD3C
    internal abstract void Bind(System.Data.DataTable table, System.Collections.Generic.List<System.Data.DataColumn> list);
    // 0x060005E8  slot 6  RVA 0x04EFFD40
    internal abstract object Eval();
    // 0x060005E9  slot 7  RVA 0x04EFFE10
    internal abstract object Eval(System.Data.DataRow row, System.Data.DataRowVersion version);
    // 0x060005EA  slot 8  RVA 0x04EFFE1C
    internal abstract object Eval(int[] recordNos);
    // 0x060005EB  slot 9  RVA 0x04EFFE28
    internal abstract bool IsConstant();
    // 0x060005EC  slot 10  RVA 0x04EFFE30
    internal abstract bool IsTableConstant();
    // 0x060005ED  slot 11  RVA 0x04EFFE38
    internal abstract bool HasLocalAggregate();
    // 0x060005EE  slot 12  RVA 0x04EFFE40
    internal abstract bool HasRemoteAggregate();
    // 0x060005EF  slot 13  RVA 0x04EFFE48
    internal abstract System.Data.ExpressionNode Optimize();
  }
}

namespace System.Data
{
  // token 0x02000065
  public class ForeignKeyConstraint : System.Data.Constraint
  {
    // 0x04000226
    System.Data.Rule _deleteRule;
    // 0x04000227
    System.Data.Rule _updateRule;
    // 0x04000228
    System.Data.AcceptRejectRule _acceptRejectRule;
    // 0x04000229
    System.Data.DataKey _childKey;
    // 0x0400022A
    System.Data.DataKey _parentKey;
    // 0x0400022B
    string _constraintName;
    // 0x0400022C
    string[] _parentColumnNames;
    // 0x0400022D
    string[] _childColumnNames;
    // 0x0400022E
    string _parentTableName;
    // 0x060005F0  slot 65535  RVA 0x03D5D48C
    public void .ctor(System.Data.DataColumn[] parentColumns, System.Data.DataColumn[] childColumns);
    // 0x060005F1  slot 65535  RVA 0x03D5D4D8
    public void .ctor(string constraintName, System.Data.DataColumn[] parentColumns, System.Data.DataColumn[] childColumns);
    // 0x060005F2  slot 65535  RVA 0x03D5D6A8
    public void .ctor(string constraintName, string parentTableName, string[] parentColumnNames, string[] childColumnNames, System.Data.AcceptRejectRule acceptRejectRule, System.Data.Rule deleteRule, System.Data.Rule updateRule);
    // 0x060005F3  slot 65535  RVA 0x03D5D718
    internal System.Data.DataKey get_ChildKey();
    // 0x060005F4  slot 19  RVA 0x03D5D740
    public virtual System.Data.DataColumn[] get_Columns();
    // 0x060005F5  slot 8  RVA 0x03D5D76C
    public virtual System.Data.DataTable get_Table();
    // 0x060005F6  slot 65535  RVA 0x03D5D798
    internal string[] get_ParentColumnNames();
    // 0x060005F7  slot 65535  RVA 0x03D5D7A4
    internal string[] get_ChildColumnNames();
    // 0x060005F8  slot 13  RVA 0x03D5D7B0
    internal abstract void CheckCanAddToCollection(System.Data.ConstraintCollection constraints);
    // 0x060005F9  slot 14  RVA 0x03D5D8D4
    internal abstract bool CanBeRemovedFromCollection(System.Data.ConstraintCollection constraints, bool fThrowException);
    // 0x060005FA  slot 65535  RVA 0x03D5D8DC
    internal bool IsKeyNull(object[] values);
    // 0x060005FB  slot 18  RVA 0x03D5D9AC
    internal abstract bool IsConstraintViolated();
    // 0x060005FC  slot 10  RVA 0x03D5DBB0
    internal abstract bool CanEnableConstraint();
    // 0x060005FD  slot 65535  RVA 0x03D5DD20
    internal void CascadeCommit(System.Data.DataRow row);
    // 0x060005FE  slot 65535  RVA 0x03D5DE9C
    internal void CascadeDelete(System.Data.DataRow row);
    // 0x060005FF  slot 65535  RVA 0x03D5E390
    internal void CascadeRollback(System.Data.DataRow row);
    // 0x06000600  slot 65535  RVA 0x03D5E5A0
    internal void CascadeUpdate(System.Data.DataRow row);
    // 0x06000601  slot 65535  RVA 0x03D5EA60
    internal void CheckCanClearParentTable(System.Data.DataTable table);
    // 0x06000602  slot 65535  RVA 0x03D5EB44
    internal void CheckCanRemoveParentRow(System.Data.DataRow row);
    // 0x06000603  slot 65535  RVA 0x03D5EC20
    internal void CheckCascade(System.Data.DataRow row, System.Data.DataRowAction action);
    // 0x06000604  slot 15  RVA 0x03D5ED08
    internal abstract void CheckConstraint(System.Data.DataRow childRow, System.Data.DataRowAction action);
    // 0x06000605  slot 65535  RVA 0x03D5EFF0
    private void NonVirtualCheckState();
    // 0x06000606  slot 16  RVA 0x03D5F24C
    internal abstract void CheckState();
    // 0x06000607  slot 20  RVA 0x03D5F250
    public virtual System.Data.AcceptRejectRule get_AcceptRejectRule();
    // 0x06000608  slot 21  RVA 0x03D5F278
    public virtual void set_AcceptRejectRule(System.Data.AcceptRejectRule value);
    // 0x06000609  slot 9  RVA 0x03D5F2F8
    internal abstract bool ContainsColumn(System.Data.DataColumn column);
    // 0x0600060A  slot 11  RVA 0x03D5F344
    internal abstract System.Data.Constraint Clone(System.Data.DataSet destination);
    // 0x0600060B  slot 12  RVA 0x03D5F354
    internal abstract System.Data.Constraint Clone(System.Data.DataSet destination, bool ignorNSforTableLookup);
    // 0x0600060C  slot 65535  RVA 0x03D5FA5C
    internal System.Data.ForeignKeyConstraint Clone(System.Data.DataTable destination);
    // 0x0600060D  slot 65535  RVA 0x03D5D528
    private void Create(string relationName, System.Data.DataColumn[] parentColumns, System.Data.DataColumn[] childColumns);
    // 0x0600060E  slot 22  RVA 0x03D60030
    public virtual System.Data.Rule get_DeleteRule();
    // 0x0600060F  slot 23  RVA 0x03D60058
    public virtual void set_DeleteRule(System.Data.Rule value);
    // 0x06000610  slot 0  RVA 0x03D600D8
    public virtual bool Equals(object key);
    // 0x06000611  slot 2  RVA 0x03D601CC
    public virtual int GetHashCode();
    // 0x06000612  slot 24  RVA 0x03D601D4
    public virtual System.Data.DataColumn[] get_RelatedColumns();
    // 0x06000613  slot 65535  RVA 0x03D5FA34
    internal System.Data.DataColumn[] get_RelatedColumnsReference();
    // 0x06000614  slot 65535  RVA 0x03D5EBF8
    internal System.Data.DataKey get_ParentKey();
    // 0x06000615  slot 65535  RVA 0x03D60200
    internal System.Data.DataRelation FindParentRelation();
    // 0x06000616  slot 25  RVA 0x03D602D8
    public virtual System.Data.DataTable get_RelatedTable();
    // 0x06000617  slot 26  RVA 0x03D60304
    public virtual System.Data.Rule get_UpdateRule();
    // 0x06000618  slot 27  RVA 0x03D6032C
    public virtual void set_UpdateRule(System.Data.Rule value);
    // 0x170000E2
    public T ChildKey { get; set; }
    // 0x170000E3
    public T Columns { get; set; }
    // 0x170000E4
    public T Table { get; set; }
    // 0x170000E5
    public T ParentColumnNames { get; set; }
    // 0x170000E6
    public T ChildColumnNames { get; set; }
    // 0x170000E7
    public ReturnType AcceptRejectRule { get; set; }
    // 0x170000E8
    public FieldType DeleteRule { get; set; }
    // 0x170000E9
    public T RelatedColumns { get; set; }
    // 0x170000EA
    public T RelatedColumnsReference { get; set; }
    // 0x170000EB
    public T ParentKey { get; set; }
    // 0x170000EC
    public T RelatedTable { get; set; }
    // 0x170000ED
    public T UpdateRule { get; set; }
  }
}

namespace System.Data
{
  // token 0x02000066
  public sealed enum MappingType
  {
    // 0x0400022F
    int value__;
    // 0x04000230
    System.Data.MappingType Element;
    // 0x04000231
    System.Data.MappingType Attribute;
    // 0x04000232
    System.Data.MappingType SimpleContent;
    // 0x04000233
    System.Data.MappingType Hidden;
  }
}

namespace System.Data
{
  // token 0x02000067
  public class MergeFailedEventArgs : System.EventArgs
  {
    // 0x04000234
    System.Data.DataTable <Table>k__BackingField;
    // 0x04000235
    string <Conflict>k__BackingField;
    // 0x06000619  slot 65535  RVA 0x03EB8CCC
    public void .ctor(System.Data.DataTable table, string conflict);
    // 0x0600061A  slot 65535  RVA 0x03EB8D48
    public string get_Conflict();
    // 0x170000EE
    public T Conflict { get; set; }
  }
}

namespace System.Data
{
  // token 0x02000068
  public sealed class MergeFailedEventHandler : System.MulticastDelegate
  {
    // 0x0600061B  slot 65535  RVA 0x03EB8D50
    public void .ctor(object object, System.IntPtr method);
    // 0x0600061C  slot 13  RVA 0x03EB8DB0
    public virtual void Invoke(object sender, System.Data.MergeFailedEventArgs e);
    // 0x0600061D  slot 14  RVA 0x03EB9144
    public virtual System.IAsyncResult BeginInvoke(object sender, System.Data.MergeFailedEventArgs e, System.AsyncCallback callback, object object);
    // 0x0600061E  slot 15  RVA 0x03EB9174
    public virtual void EndInvoke(System.IAsyncResult result);
  }
}

namespace System.Data
{
  // token 0x02000069
  internal sealed class Merger
  {
    // 0x04000236
    System.Data.DataSet _dataSet;
    // 0x04000237
    System.Data.DataTable _dataTable;
    // 0x04000238
    bool _preserveChanges;
    // 0x04000239
    System.Data.MissingSchemaAction _missingSchemaAction;
    // 0x0400023A
    bool _isStandAlonetable;
    // 0x0400023B
    bool _IgnoreNSforTableLookup;
    // 0x0600061F  slot 65535  RVA 0x03EB9180
    internal void .ctor(System.Data.DataSet dataSet, bool preserveChanges, System.Data.MissingSchemaAction missingSchemaAction);
    // 0x06000620  slot 65535  RVA 0x03EB91D8
    internal void .ctor(System.Data.DataTable dataTable, bool preserveChanges, System.Data.MissingSchemaAction missingSchemaAction);
    // 0x06000621  slot 65535  RVA 0x03EB9238
    internal void MergeDataSet(System.Data.DataSet source);
    // 0x06000622  slot 65535  RVA 0x03EBACAC
    internal void MergeTable(System.Data.DataTable src);
    // 0x06000623  slot 65535  RVA 0x03EBAF10
    private void MergeTable(System.Data.DataTable src, System.Data.DataTable dst);
    // 0x06000624  slot 65535  RVA 0x03EBB4A0
    private System.Data.DataTable MergeSchema(System.Data.DataTable table);
    // 0x06000625  slot 65535  RVA 0x03EBA178
    private void MergeTableData(System.Data.DataTable src);
    // 0x06000626  slot 65535  RVA 0x03EBA1F4
    private void MergeConstraints(System.Data.DataSet source);
    // 0x06000627  slot 65535  RVA 0x03EBBBC8
    private void MergeConstraints(System.Data.DataTable table);
    // 0x06000628  slot 65535  RVA 0x03EBA270
    private void MergeRelation(System.Data.DataRelation relation);
    // 0x06000629  slot 65535  RVA 0x03EBAA34
    private void MergeExtendedProperties(System.Data.PropertyCollection src, System.Data.PropertyCollection dst);
    // 0x0600062A  slot 65535  RVA 0x03EBB348
    private System.Data.DataKey GetSrcKey(System.Data.DataTable src, System.Data.DataTable dst);
  }
}

namespace System.Data
{
  // token 0x0200006A
  public sealed enum MissingSchemaAction
  {
    // 0x0400023C
    int value__;
    // 0x0400023D
    System.Data.MissingSchemaAction Add;
    // 0x0400023E
    System.Data.MissingSchemaAction Ignore;
    // 0x0400023F
    System.Data.MissingSchemaAction Error;
    // 0x04000240
    System.Data.MissingSchemaAction AddWithKey;
  }
}

namespace System.Data
{
  // token 0x0200006B
  internal sealed class PrimaryKeyTypeConverter : System.ComponentModel.ReferenceConverter
  {
    // 0x0600062B  slot 65535  RVA 0x03EC3348
    public void .ctor();
    // 0x0600062C  slot 5  RVA 0x03EC3408
    public virtual bool CanConvertTo(System.ComponentModel.ITypeDescriptorContext context, System.Type destinationType);
    // 0x0600062D  slot 7  RVA 0x03EC34D0
    public virtual object ConvertTo(System.ComponentModel.ITypeDescriptorContext context, System.Globalization.CultureInfo culture, object value, System.Type destinationType);
  }
}

namespace System.Data
{
  // token 0x0200006C
  public class PropertyCollection : System.Collections.Hashtable
  {
    // 0x0600062E  slot 65535  RVA 0x03EC36D8
    public void .ctor();
    // 0x0600062F  slot 65535  RVA 0x03EC36E0
    protected void .ctor(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x06000630  slot 22  RVA 0x03EC36E8
    public virtual object Clone();
  }
}

namespace System.Data
{
  // token 0x0200006D
  internal sealed struct Range
  {
    // 0x04000241
    int _min;
    // 0x04000242
    int _max;
    // 0x04000243
    bool _isNotNull;
    // 0x06000631  slot 65535  RVA 0x03EB31DC
    public void .ctor(int min, int max);
    // 0x06000632  slot 65535  RVA 0x03EB37E0
    public int get_Count();
    // 0x06000633  slot 65535  RVA 0x03EC39B0
    public bool get_IsNull();
    // 0x06000634  slot 65535  RVA 0x03EB3800
    public int get_Min();
    // 0x06000635  slot 65535  RVA 0x03EC39C0
    internal void CheckNull();
    // 0x170000EF
    public T Count { get; set; }
    // 0x170000F0
    public T IsNull { get; set; }
    // 0x170000F1
    public T Min { get; set; }
  }
}

namespace System.Data
{
  // token 0x0200006E
  internal sealed enum RBTreeError
  {
    // 0x04000244
    int value__;
    // 0x04000245
    System.Data.RBTreeError InvalidPageSize;
    // 0x04000246
    System.Data.RBTreeError PagePositionInSlotInUse;
    // 0x04000247
    System.Data.RBTreeError NoFreeSlots;
    // 0x04000248
    System.Data.RBTreeError InvalidStateinInsert;
    // 0x04000249
    System.Data.RBTreeError InvalidNextSizeInDelete;
    // 0x0400024A
    System.Data.RBTreeError InvalidStateinDelete;
    // 0x0400024B
    System.Data.RBTreeError InvalidNodeSizeinDelete;
    // 0x0400024C
    System.Data.RBTreeError InvalidStateinEndDelete;
    // 0x0400024D
    System.Data.RBTreeError CannotRotateInvalidsuccessorNodeinDelete;
    // 0x0400024E
    System.Data.RBTreeError IndexOutOFRangeinGetNodeByIndex;
    // 0x0400024F
    System.Data.RBTreeError RBDeleteFixup;
    // 0x04000250
    System.Data.RBTreeError UnsupportedAccessMethod1;
    // 0x04000251
    System.Data.RBTreeError UnsupportedAccessMethod2;
    // 0x04000252
    System.Data.RBTreeError UnsupportedAccessMethodInNonNillRootSubtree;
    // 0x04000253
    System.Data.RBTreeError AttachedNodeWithZerorbTreeNodeId;
    // 0x04000254
    System.Data.RBTreeError CompareNodeInDataRowTree;
    // 0x04000255
    System.Data.RBTreeError CompareSateliteTreeNodeInDataRowTree;
    // 0x04000256
    System.Data.RBTreeError NestedSatelliteTreeEnumerator;
  }
}

namespace System.Data
{
  // token 0x0200006F
  internal sealed enum TreeAccessMethod
  {
    // 0x04000257
    int value__;
    // 0x04000258
    System.Data.TreeAccessMethod KEY_SEARCH_AND_INDEX;
    // 0x04000259
    System.Data.TreeAccessMethod INDEX_ONLY;
  }
}

  // token 0x02000071
  private sealed enum NodeColor
  {
    // 0x04000263
    int value__;
    // 0x04000264
    NodeColor<K> red;
    // 0x04000265
    NodeColor<K> black;
  }

  // token 0x02000072
  private sealed struct Node
  {
    // 0x04000266
    int _selfId;
    // 0x04000267
    int _leftId;
    // 0x04000268
    int _rightId;
    // 0x04000269
    int _parentId;
    // 0x0400026A
    int _nextId;
    // 0x0400026B
    int _subTreeSize;
    // 0x0400026C
    K _keyOfNode;
    // 0x0400026D
    NodeColor<K> _nodeColor;
  }

  // token 0x02000073
  private sealed struct NodePath
  {
    // 0x0400026E
    int _nodeID;
    // 0x0400026F
    int _mainTreeNodeID;
    // 0x06000675  slot 65535  no body
    internal void .ctor(int nodeID, int mainTreeNodeID);
  }

  // token 0x02000074
  private sealed class TreePage
  {
    // 0x04000270
    Node<K>[] _slots;
    // 0x04000271
    int[] _slotMap;
    // 0x04000272
    int _inUseCount;
    // 0x04000273
    int _pageId;
    // 0x04000274
    int _nextFreeSlotLine;
    // 0x06000676  slot 65535  no body
    internal void .ctor(int size);
    // 0x06000677  slot 65535  no body
    internal int AllocSlot(System.Data.RBTree<K> tree);
    // 0x06000678  slot 65535  no body
    internal int get_InUseCount();
    // 0x06000679  slot 65535  no body
    internal void set_InUseCount(int value);
    // 0x0600067A  slot 65535  no body
    internal int get_PageId();
    // 0x0600067B  slot 65535  no body
    internal void set_PageId(int value);
    // 0x170000F5
    public T InUseCount { get; set; }
    // 0x170000F6
    public T PageId { get; set; }
  }

  // token 0x02000075
  internal sealed struct RBTreeEnumerator
  {
    // 0x04000275
    System.Data.RBTree<K> _tree;
    // 0x04000276
    int _version;
    // 0x04000277
    int _index;
    // 0x04000278
    int _mainTreeNodeId;
    // 0x04000279
    K _current;
    // 0x0600067C  slot 65535  no body
    internal void .ctor(System.Data.RBTree<K> tree);
    // 0x0600067D  slot 65535  no body
    internal void .ctor(System.Data.RBTree<K> tree, int position);
    // 0x0600067E  slot 5  no body
    public virtual sealed void Dispose();
    // 0x0600067F  slot 6  no body
    public virtual sealed bool MoveNext();
    // 0x06000680  slot 4  no body
    public virtual sealed K get_Current();
    // 0x06000681  slot 7  no body
    private virtual sealed object System.Collections.IEnumerator.get_Current();
    // 0x06000682  slot 8  no body
    private virtual sealed void System.Collections.IEnumerator.Reset();
    // 0x170000F7
    public T Current { get; set; }
    // 0x170000F8
    public T System.Collections.IEnumerator.Current { get; set; }
  }

namespace System.Data
{
  // token 0x02000070
  internal interface RBTree`1
  {
    // 0x0400025A
    TreePage<K>[] _pageTable;
    // 0x0400025B
    int[] _pageTableMap;
    // 0x0400025C
    int _inUsePageCount;
    // 0x0400025D
    int _nextFreePageLine;
    // 0x0400025E
    int root;
    // 0x0400025F
    int _version;
    // 0x04000260
    int _inUseNodeCount;
    // 0x04000261
    int _inUseSatelliteTreeCount;
    // 0x04000262
    System.Data.TreeAccessMethod _accessMethod;
    // 0x06000636  slot 5  no body
    protected virtual int CompareNode(K record1, K record2);
    // 0x06000637  slot 6  no body
    protected virtual int CompareSateliteTreeNode(K record1, K record2);
    // 0x06000638  slot 65535  no body
    protected void .ctor(System.Data.TreeAccessMethod accessMethod);
    // 0x06000639  slot 65535  no body
    private void InitTree();
    // 0x0600063A  slot 65535  no body
    private void FreePage(TreePage<K> page);
    // 0x0600063B  slot 65535  no body
    private TreePage<K> AllocPage(int size);
    // 0x0600063C  slot 65535  no body
    private void MarkPageFull(TreePage<K> page);
    // 0x0600063D  slot 65535  no body
    private void MarkPageFree(TreePage<K> page);
    // 0x0600063E  slot 65535  no body
    private static int GetIntValueFromBitMap(uint bitMap);
    // 0x0600063F  slot 65535  no body
    private void FreeNode(int nodeId);
    // 0x06000640  slot 65535  no body
    private int GetIndexOfPageWithFreeSlot(bool allocatedPage);
    // 0x06000641  slot 65535  no body
    public int get_Count();
    // 0x06000642  slot 65535  no body
    public bool get_HasDuplicates();
    // 0x06000643  slot 65535  no body
    private int GetNewNode(K key);
    // 0x06000644  slot 65535  no body
    private int Successor(int x_id);
    // 0x06000645  slot 65535  no body
    private bool Successor(int nodeId, int mainTreeNodeId);
    // 0x06000646  slot 65535  no body
    private int Minimum(int x_id);
    // 0x06000647  slot 65535  no body
    private int LeftRotate(int root_id, int x_id, int mainTreeNode);
    // 0x06000648  slot 65535  no body
    private int RightRotate(int root_id, int x_id, int mainTreeNode);
    // 0x06000649  slot 65535  no body
    private int RBInsert(int root_id, int x_id, int mainTreeNodeID, int position, bool append);
    // 0x0600064A  slot 65535  no body
    public void UpdateNodeKey(K currentKey, K newKey);
    // 0x0600064B  slot 65535  no body
    public K DeleteByIndex(int i);
    // 0x0600064C  slot 65535  no body
    public int RBDelete(int z_id);
    // 0x0600064D  slot 65535  no body
    private int RBDeleteX(int root_id, int z_id, int mainTreeNodeID);
    // 0x0600064E  slot 65535  no body
    private int RBDeleteFixup(int root_id, int x_id, int px_id, int mainTreeNodeID);
    // 0x0600064F  slot 65535  no body
    private int SearchSubTree(int root_id, K key);
    // 0x06000650  slot 65535  no body
    public K get_Item(int index);
    // 0x06000651  slot 65535  no body
    private NodePath<K> GetNodeByKey(K key);
    // 0x06000652  slot 65535  no body
    public int GetIndexByKey(K key);
    // 0x06000653  slot 65535  no body
    public int GetIndexByNode(int node);
    // 0x06000654  slot 65535  no body
    private int GetIndexByNodePath(NodePath<K> path);
    // 0x06000655  slot 65535  no body
    private int ComputeIndexByNode(int nodeId);
    // 0x06000656  slot 65535  no body
    private int ComputeIndexWithSatelliteByNode(int nodeId);
    // 0x06000657  slot 65535  no body
    private NodePath<K> GetNodeByIndex(int userIndex);
    // 0x06000658  slot 65535  no body
    private int ComputeNodeByIndex(int index, int satelliteRootId);
    // 0x06000659  slot 65535  no body
    private int ComputeNodeByIndex(int x_id, int index);
    // 0x0600065A  slot 65535  no body
    public int Insert(K item);
    // 0x0600065B  slot 65535  no body
    public int Add(K item);
    // 0x0600065C  slot 4  no body
    public virtual sealed System.Collections.IEnumerator GetEnumerator();
    // 0x0600065D  slot 65535  no body
    public int IndexOf(int nodeId, K item);
    // 0x0600065E  slot 65535  no body
    public int Insert(int position, K item);
    // 0x0600065F  slot 65535  no body
    public int InsertAt(int position, K item, bool append);
    // 0x06000660  slot 65535  no body
    public void RemoveAt(int position);
    // 0x06000661  slot 65535  no body
    public void Clear();
    // 0x06000662  slot 65535  no body
    public void CopyTo(System.Array array, int index);
    // 0x06000663  slot 65535  no body
    public void CopyTo(K[] array, int index);
    // 0x06000664  slot 65535  no body
    private void SetRight(int nodeId, int rightNodeId);
    // 0x06000665  slot 65535  no body
    private void SetLeft(int nodeId, int leftNodeId);
    // 0x06000666  slot 65535  no body
    private void SetParent(int nodeId, int parentNodeId);
    // 0x06000667  slot 65535  no body
    private void SetColor(int nodeId, NodeColor<K> color);
    // 0x06000668  slot 65535  no body
    private void SetKey(int nodeId, K key);
    // 0x06000669  slot 65535  no body
    private void SetNext(int nodeId, int nextNodeId);
    // 0x0600066A  slot 65535  no body
    private void SetSubTreeSize(int nodeId, int size);
    // 0x0600066B  slot 65535  no body
    private void IncreaseSize(int nodeId);
    // 0x0600066C  slot 65535  no body
    private void RecomputeSize(int nodeId);
    // 0x0600066D  slot 65535  no body
    private void DecreaseSize(int nodeId);
    // 0x0600066E  slot 65535  no body
    public int Right(int nodeId);
    // 0x0600066F  slot 65535  no body
    public int Left(int nodeId);
    // 0x06000670  slot 65535  no body
    public int Parent(int nodeId);
    // 0x06000671  slot 65535  no body
    private NodeColor<K> color(int nodeId);
    // 0x06000672  slot 65535  no body
    public int Next(int nodeId);
    // 0x06000673  slot 65535  no body
    public int SubTreeSize(int nodeId);
    // 0x06000674  slot 65535  no body
    public K Key(int nodeId);
    // 0x170000F2
    public T Count { get; set; }
    // 0x170000F3
    public TProcessor HasDuplicates { get; set; }
    // 0x170000F4
    public T Item { get; set; }
  }
}

namespace System.Data
{
  // token 0x02000076
  internal sealed class RecordManager
  {
    // 0x0400027A
    System.Data.DataTable _table;
    // 0x0400027B
    int _lastFreeRecord;
    // 0x0400027C
    int _minimumCapacity;
    // 0x0400027D
    int _recordCapacity;
    // 0x0400027E
    System.Collections.Generic.List<int> _freeRecordList;
    // 0x0400027F
    System.Data.DataRow[] _rows;
    // 0x06000683  slot 65535  RVA 0x03EC3AD4
    internal void .ctor(System.Data.DataTable table);
    // 0x06000684  slot 65535  RVA 0x03EC3B9C
    private void GrowRecordCapacity();
    // 0x06000685  slot 65535  RVA 0x03EC3DCC
    internal int get_LastFreeRecord();
    // 0x06000686  slot 65535  RVA 0x03EC3DD4
    internal int get_MinimumCapacity();
    // 0x06000687  slot 65535  RVA 0x03EC3DDC
    internal void set_MinimumCapacity(int value);
    // 0x06000688  slot 65535  RVA 0x03EC3E24
    internal int get_RecordCapacity();
    // 0x06000689  slot 65535  RVA 0x03EC3D30
    internal void set_RecordCapacity(int value);
    // 0x0600068A  slot 65535  RVA 0x03EC3CE4
    internal static int NewCapacity(int capacity);
    // 0x0600068B  slot 65535  RVA 0x03EC3CF8
    private int NormalizedMinimumCapacity(int capacity);
    // 0x0600068C  slot 65535  RVA 0x03EC3E2C
    internal int NewRecordBase();
    // 0x0600068D  slot 65535  RVA 0x03EC3EE0
    internal void FreeRecord(int record);
    // 0x0600068E  slot 65535  RVA 0x03EC4068
    internal void Clear(bool clearAll);
    // 0x0600068F  slot 65535  RVA 0x03EB1784
    internal System.Data.DataRow get_Item(int record);
    // 0x06000690  slot 65535  RVA 0x03EC3FF0
    internal void set_Item(int record, System.Data.DataRow value);
    // 0x06000691  slot 65535  RVA 0x03EC426C
    internal int ImportRecord(System.Data.DataTable src, int record);
    // 0x06000692  slot 65535  RVA 0x03EC4274
    internal int CopyRecord(System.Data.DataTable src, int record, int copy);
    // 0x06000693  slot 65535  RVA 0x03EC45CC
    internal void SetRowCache(System.Data.DataRow[] newRows);
    // 0x170000F9
    public T LastFreeRecord { get; set; }
    // 0x170000FA
    public T MinimumCapacity { get; set; }
    // 0x170000FB
    public T RecordCapacity { get; set; }
    // 0x170000FC
    public TProcessor Item { get; set; }
  }
}

namespace System.Data
{
  // token 0x02000077
  internal sealed class RelatedView : System.Data.DataView
  {
    // 0x04000280
    System.Nullable<System.Data.DataKey> _parentKey;
    // 0x04000281
    System.Data.DataKey _childKey;
    // 0x04000282
    System.Data.DataRowView _parentRowView;
    // 0x04000283
    object[] _filterValues;
    // 0x06000694  slot 65535  RVA 0x03BE082C
    public void .ctor(System.Data.DataColumn[] columns, object[] values);
    // 0x06000695  slot 65535  RVA 0x03BE0960
    public void .ctor(System.Data.DataRowView parentRowView, System.Data.DataKey parentKey, System.Data.DataColumn[] childKeyColumns);
    // 0x06000696  slot 65535  RVA 0x03BE0A7C
    private object[] GetParentValues();
    // 0x06000697  slot 33  RVA 0x03BE0B30
    public virtual sealed bool Invoke(System.Data.DataRow row, System.Data.DataRowVersion version);
    // 0x06000698  slot 27  RVA 0x03BE0CBC
    internal abstract System.Data.IFilter GetFilter();
    // 0x06000699  slot 26  RVA 0x03BE0CC0
    public virtual System.Data.DataRowView AddNew();
    // 0x0600069A  slot 30  RVA 0x03BE0D24
    internal abstract void SetIndex(string newSort, System.Data.DataViewRowState newRowStates, System.Data.IFilter newRowFilter);
  }
}

namespace System.Data
{
  // token 0x02000078
  internal sealed class RelationshipConverter : System.ComponentModel.ExpandableObjectConverter
  {
    // 0x0600069B  slot 65535  RVA 0x03BE0D54
    public void .ctor();
    // 0x0600069C  slot 5  RVA 0x03BE0D5C
    public virtual bool CanConvertTo(System.ComponentModel.ITypeDescriptorContext context, System.Type destinationType);
    // 0x0600069D  slot 7  RVA 0x03BE0E24
    public virtual object ConvertTo(System.ComponentModel.ITypeDescriptorContext context, System.Globalization.CultureInfo culture, object value, System.Type destinationType);
  }
}

namespace System.Data
{
  // token 0x02000079
  public sealed enum Rule
  {
    // 0x04000284
    int value__;
    // 0x04000285
    System.Data.Rule None;
    // 0x04000286
    System.Data.Rule Cascade;
    // 0x04000287
    System.Data.Rule SetNull;
    // 0x04000288
    System.Data.Rule SetDefault;
  }
}

namespace System.Data
{
  // token 0x0200007A
  public sealed enum SchemaSerializationMode
  {
    // 0x04000289
    int value__;
    // 0x0400028A
    System.Data.SchemaSerializationMode IncludeSchema;
    // 0x0400028B
    System.Data.SchemaSerializationMode ExcludeSchema;
  }
}

namespace System.Data
{
  // token 0x0200007B
  internal sealed struct IndexField
  {
    // 0x0400028C
    System.Data.DataColumn Column;
    // 0x0400028D
    bool IsDescending;
    // 0x0600069E  slot 65535  RVA 0x03EB0FD8
    internal void .ctor(System.Data.DataColumn column, bool isDescending);
    // 0x0600069F  slot 65535  RVA 0x03EB4120
    public static bool op_Equality(System.Data.IndexField if1, System.Data.IndexField if2);
    // 0x060006A0  slot 0  RVA 0x03EB4148
    public virtual bool Equals(object obj);
    // 0x060006A1  slot 2  RVA 0x03EB41E4
    public virtual int GetHashCode();
  }
}

  // token 0x0200007D
  private sealed class IndexTree : System.Data.RBTree<int>
  {
    // 0x0400029C
    System.Data.Index _index;
    // 0x060006E1  slot 65535  RVA 0x04F01314
    internal void .ctor(System.Data.Index index);
    // 0x060006E2  slot 5  RVA 0x04F01378
    protected virtual int CompareNode(int record1, int record2);
    // 0x060006E3  slot 6  RVA 0x04F01394
    protected virtual int CompareSateliteTreeNode(int record1, int record2);
  }

  // token 0x0200007E
  private sealed class <>c
  {
    // 0x0400029D
    <>c <>9;
    // 0x0400029E
    Func<System.Data.DataViewListener, System.Data.DataViewListener, bool> <>9__22_0;
    // 0x0400029F
    Action<System.Data.DataViewListener, System.Data.DataViewListener, System.ComponentModel.ListChangedEventArgs, bool, bool> <>9__85_0;
    // 0x060006E4  slot 65535  RVA 0x04F0124C
    private static void .cctor();
    // 0x060006E5  slot 65535  RVA 0x04F012AC
    public void .ctor();
    // 0x060006E6  slot 65535  RVA 0x04F012B4
    internal bool <.ctor>b__22_0(System.Data.DataViewListener listener);
    // 0x060006E7  slot 65535  RVA 0x04F012C0
    internal void <OnListChanged>b__85_0(System.Data.DataViewListener listener, System.ComponentModel.ListChangedEventArgs args, bool arg2, bool arg3);
  }

  // token 0x0200007F
  private sealed class <>c__DisplayClass86_0
  {
    // 0x040002A0
    System.ComponentModel.ListChangedType changedType;
    // 0x060006E8  slot 65535  RVA 0x04F012E0
    public void .ctor();
    // 0x060006E9  slot 65535  RVA 0x04F012E8
    internal void <MaintainDataView>b__0(System.Data.DataViewListener listener, System.ComponentModel.ListChangedType type, System.Data.DataRow row, bool track);
  }

namespace System.Data
{
  // token 0x0200007C
  internal sealed class Index
  {
    // 0x0400028E
    System.Data.DataTable _table;
    // 0x0400028F
    System.Data.IndexField[] _indexFields;
    // 0x04000290
    System.Comparison<System.Data.DataRow> _comparison;
    // 0x04000291
    System.Data.DataViewRowState _recordStates;
    // 0x04000292
    System.WeakReference _rowFilter;
    // 0x04000293
    IndexTree _records;
    // 0x04000294
    int _recordCount;
    // 0x04000295
    int _refCount;
    // 0x04000296
    System.Data.Listeners<System.Data.DataViewListener> _listeners;
    // 0x04000297
    bool _suspendEvents;
    // 0x04000298
    bool _isSharable;
    // 0x04000299
    bool _hasRemoteAggregate;
    // 0x0400029A
    int s_objectTypeCount;
    // 0x0400029B
    int _objectID;
    // 0x060006A2  slot 65535  RVA 0x03EB0BA0
    public void .ctor(System.Data.DataTable table, System.Data.IndexField[] indexFields, System.Data.DataViewRowState recordStates, System.Data.IFilter rowFilter);
    // 0x060006A3  slot 65535  RVA 0x03EB0EA4
    public void .ctor(System.Data.DataTable table, System.Comparison<System.Data.DataRow> comparison, System.Data.DataViewRowState recordStates, System.Data.IFilter rowFilter);
    // 0x060006A4  slot 65535  RVA 0x03EB0F08
    private static System.Data.IndexField[] GetAllFields(System.Data.DataColumnCollection columns);
    // 0x060006A5  slot 65535  RVA 0x03EB0BB0
    private void .ctor(System.Data.DataTable table, System.Data.IndexField[] indexFields, System.Comparison<System.Data.DataRow> comparison, System.Data.DataViewRowState recordStates, System.Data.IFilter rowFilter);
    // 0x060006A6  slot 65535  RVA 0x03EB1390
    public bool Equal(System.Data.IndexField[] indexDesc, System.Data.DataViewRowState recordStates, System.Data.IFilter rowFilter);
    // 0x060006A7  slot 65535  RVA 0x03EB1458
    internal bool get_HasRemoteAggregate();
    // 0x060006A8  slot 65535  RVA 0x03EB1460
    internal int get_ObjectID();
    // 0x060006A9  slot 65535  RVA 0x03EB1468
    public System.Data.DataViewRowState get_RecordStates();
    // 0x060006AA  slot 65535  RVA 0x03EB1470
    public System.Data.IFilter get_RowFilter();
    // 0x060006AB  slot 65535  RVA 0x03EB14EC
    public int GetRecord(int recordIndex);
    // 0x060006AC  slot 65535  RVA 0x03EB1550
    public bool get_HasDuplicates();
    // 0x060006AD  slot 65535  RVA 0x03EB15A4
    public int get_RecordCount();
    // 0x060006AE  slot 65535  RVA 0x03EB15AC
    private bool AcceptRecord(int record);
    // 0x060006AF  slot 65535  RVA 0x03EB15DC
    private bool AcceptRecord(int record, System.Data.IFilter filter);
    // 0x060006B0  slot 65535  RVA 0x03EB17C0
    internal void ListChangedAdd(System.Data.DataViewListener listener);
    // 0x060006B1  slot 65535  RVA 0x03EB1824
    internal void ListChangedRemove(System.Data.DataViewListener listener);
    // 0x060006B2  slot 65535  RVA 0x03EB1888
    public int get_RefCount();
    // 0x060006B3  slot 65535  RVA 0x03EB1890
    public void AddRef();
    // 0x060006B4  slot 65535  RVA 0x03EB1A3C
    public int RemoveRef();
    // 0x060006B5  slot 65535  RVA 0x03EB1BF8
    private void ApplyChangeAction(int record, int action, int changeRecord);
    // 0x060006B6  slot 65535  RVA 0x03EB2058
    public bool CheckUnique();
    // 0x060006B7  slot 65535  RVA 0x03EB2074
    private int CompareRecords(int record1, int record2);
    // 0x060006B8  slot 65535  RVA 0x03EB21D8
    private int CompareDataRows(int record1, int record2);
    // 0x060006B9  slot 65535  RVA 0x03EB227C
    private int CompareDuplicateRecords(int record1, int record2);
    // 0x060006BA  slot 65535  RVA 0x03EB23D0
    private int CompareRecordToKey(int record1, object[] vals);
    // 0x060006BB  slot 65535  RVA 0x03EB24AC
    public void DeleteRecordFromIndex(int recordIndex);
    // 0x060006BC  slot 65535  RVA 0x03EB1FEC
    private void DeleteRecord(int recordIndex);
    // 0x060006BD  slot 65535  RVA 0x03EB24B4
    private void DeleteRecord(int recordIndex, bool fireEvent);
    // 0x060006BE  slot 65535  RVA 0x03EB27AC
    public RBTreeEnumerator<int> GetEnumerator(int startIndex);
    // 0x060006BF  slot 65535  RVA 0x03EB1FF4
    public int GetIndex(int record);
    // 0x060006C0  slot 65535  RVA 0x03EB1EA0
    private int GetIndex(int record, int changeRecord);
    // 0x060006C1  slot 65535  RVA 0x03EB2818
    public object[] GetUniqueKeyValues();
    // 0x060006C2  slot 65535  RVA 0x03EB2B54
    private int FindNodeByKey(object originalKey);
    // 0x060006C3  slot 65535  RVA 0x03EB2D7C
    private int FindNodeByKeys(object[] originalKey);
    // 0x060006C4  slot 65535  RVA 0x03EB2FB8
    private int FindNodeByKeyRecord(int record);
    // 0x060006C5  slot 65535  RVA 0x03EB30B0
    private System.Data.Range GetRangeFromNode(int nodeId);
    // 0x060006C6  slot 65535  RVA 0x03EB322C
    public System.Data.Range FindRecords(object key);
    // 0x060006C7  slot 65535  RVA 0x03EB325C
    public System.Data.Range FindRecords(object[] key);
    // 0x060006C8  slot 65535  RVA 0x03EB328C
    internal void FireResetEvent();
    // 0x060006C9  slot 65535  RVA 0x03EB35BC
    private int GetChangeAction(System.Data.DataViewRowState oldState, System.Data.DataViewRowState newState);
    // 0x060006CA  slot 65535  RVA 0x03EB35D8
    private static int GetReplaceAction(System.Data.DataViewRowState oldState);
    // 0x060006CB  slot 65535  RVA 0x03EB3600
    public System.Data.DataRow GetRow(int i);
    // 0x060006CC  slot 65535  RVA 0x03EB3638
    public System.Data.DataRow[] GetRows(object[] values);
    // 0x060006CD  slot 65535  RVA 0x03EB3670
    public System.Data.DataRow[] GetRows(System.Data.Range range);
    // 0x060006CE  slot 65535  RVA 0x03EB0FE8
    private void InitRecords(System.Data.IFilter filter);
    // 0x060006CF  slot 65535  RVA 0x03EB3824
    public int InsertRecordToIndex(int record);
    // 0x060006D0  slot 65535  RVA 0x03EB1CA0
    private int InsertRecord(int record, bool fireEvent);
    // 0x060006D1  slot 65535  RVA 0x03EB3878
    public bool IsKeyInIndex(object key);
    // 0x060006D2  slot 65535  RVA 0x03EB3894
    public bool IsKeyInIndex(object[] key);
    // 0x060006D3  slot 65535  RVA 0x03EB38B0
    public bool IsKeyRecordInIndex(int record);
    // 0x060006D4  slot 65535  RVA 0x03EB3388
    private bool get_DoListChanged();
    // 0x060006D5  slot 65535  RVA 0x03EB38CC
    private void OnListChanged(System.ComponentModel.ListChangedType changedType, int newIndex, int oldIndex);
    // 0x060006D6  slot 65535  RVA 0x03EB2718
    private void OnListChanged(System.ComponentModel.ListChangedType changedType, int index);
    // 0x060006D7  slot 65535  RVA 0x03EB340C
    private void OnListChanged(System.ComponentModel.ListChangedEventArgs e);
    // 0x060006D8  slot 65535  RVA 0x03EB25E4
    private void MaintainDataView(System.ComponentModel.ListChangedType changedType, int record, bool trackAddRemove);
    // 0x060006D9  slot 65535  RVA 0x03EB3974
    public void Reset();
    // 0x060006DA  slot 65535  RVA 0x03EB3A48
    public void RecordChanged(int record);
    // 0x060006DB  slot 65535  RVA 0x03EB3B38
    public void RecordChanged(int oldIndex, int newIndex);
    // 0x060006DC  slot 65535  RVA 0x03EB3C78
    public void RecordStateChanged(int record, System.Data.DataViewRowState oldState, System.Data.DataViewRowState newState);
    // 0x060006DD  slot 65535  RVA 0x03EB3D8C
    public void RecordStateChanged(int oldRecord, System.Data.DataViewRowState oldOldState, System.Data.DataViewRowState oldNewState, int newRecord, System.Data.DataViewRowState newOldState, System.Data.DataViewRowState newNewState);
    // 0x060006DE  slot 65535  RVA 0x03EB4118
    internal System.Data.DataTable get_Table();
    // 0x060006DF  slot 65535  RVA 0x03EB2974
    private void GetUniqueKeyValues(System.Collections.Generic.List<object[]> list, int curNodeId);
    // 0x060006E0  slot 65535  no body
    internal static int IndexOfReference(System.Collections.Generic.List<T> list, T item);
    // 0x170000FD
    public T HasRemoteAggregate { get; set; }
    // 0x170000FE
    public T ObjectID { get; set; }
    // 0x170000FF
    public T RecordStates { get; set; }
    // 0x17000100
    public T RowFilter { get; set; }
    // 0x17000101
    public T HasDuplicates { get; set; }
    // 0x17000102
    public T RecordCount { get; set; }
    // 0x17000103
    public ReturnType RefCount { get; set; }
    // 0x17000104
    public T DoListChanged { get; set; }
    // 0x17000105
    public T Table { get; set; }
  }
}

  // token 0x02000081
  internal sealed class Action`4 : System.MulticastDelegate
  {
    // 0x060006F1  slot 65535  no body
    public void .ctor(object object, System.IntPtr method);
    // 0x060006F2  slot 13  no body
    public virtual void Invoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4);
    // 0x060006F3  slot 14  no body
    public virtual System.IAsyncResult BeginInvoke(T1 arg1, T2 arg2, T3 arg3, T4 arg4, System.AsyncCallback callback, object object);
    // 0x060006F4  slot 15  no body
    public virtual void EndInvoke(System.IAsyncResult result);
  }

  // token 0x02000082
  internal sealed class Func`2 : System.MulticastDelegate
  {
    // 0x060006F5  slot 65535  no body
    public void .ctor(object object, System.IntPtr method);
    // 0x060006F6  slot 13  no body
    public virtual TResult Invoke(T1 arg1);
    // 0x060006F7  slot 14  no body
    public virtual System.IAsyncResult BeginInvoke(T1 arg1, System.AsyncCallback callback, object object);
    // 0x060006F8  slot 15  no body
    public virtual TResult EndInvoke(System.IAsyncResult result);
  }

namespace System.Data
{
  // token 0x02000080
  internal sealed class Listeners`1
  {
    // 0x040002A1
    System.Collections.Generic.List<TElem> _listeners;
    // 0x040002A2
    Func<TElem, TElem, bool> _filter;
    // 0x040002A3
    int _objectID;
    // 0x040002A4
    int _listenerReaderCount;
    // 0x060006EA  slot 65535  no body
    internal void .ctor(int ObjectID, Func<TElem, TElem, bool> notifyFilter);
    // 0x060006EB  slot 65535  no body
    internal bool get_HasListeners();
    // 0x060006EC  slot 65535  no body
    internal void Add(TElem listener);
    // 0x060006ED  slot 65535  no body
    internal int IndexOfReference(TElem listener);
    // 0x060006EE  slot 65535  no body
    internal void Remove(TElem listener);
    // 0x060006EF  slot 65535  no body
    internal void Notify(T1 arg1, T2 arg2, T3 arg3, Action<TElem, TElem, T1, T2, T3> action);
    // 0x060006F0  slot 65535  no body
    private void RemoveNullListeners(int nullIndex);
    // 0x17000106
    public T HasListeners { get; set; }
  }
}

namespace System.Data
{
  // token 0x02000083
  internal sealed class SimpleType
  {
    // 0x040002A5
    string _baseType;
    // 0x040002A6
    System.Data.SimpleType _baseSimpleType;
    // 0x040002A7
    System.Xml.XmlQualifiedName _xmlBaseType;
    // 0x040002A8
    string _name;
    // 0x040002A9
    int _length;
    // 0x040002AA
    int _minLength;
    // 0x040002AB
    int _maxLength;
    // 0x040002AC
    string _pattern;
    // 0x040002AD
    string _ns;
    // 0x040002AE
    string _maxExclusive;
    // 0x040002AF
    string _maxInclusive;
    // 0x040002B0
    string _minExclusive;
    // 0x040002B1
    string _minInclusive;
    // 0x040002B2
    string _enumeration;
    // 0x060006F9  slot 65535  RVA 0x03BE3390
    internal void .ctor(string baseType);
    // 0x060006FA  slot 65535  RVA 0x03BE3464
    internal void .ctor(System.Xml.Schema.XmlSchemaSimpleType node);
    // 0x060006FB  slot 4  RVA 0x03BE3E20
    private virtual sealed void System.Runtime.Serialization.ISerializable.GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x060006FC  slot 65535  RVA 0x03BE35D4
    internal void LoadTypeValues(System.Xml.Schema.XmlSchemaSimpleType node);
    // 0x060006FD  slot 65535  RVA 0x03BE3E60
    internal bool IsPlainString();
    // 0x060006FE  slot 65535  RVA 0x03BE3FA4
    internal string get_BaseType();
    // 0x060006FF  slot 65535  RVA 0x03BE3FAC
    internal System.Xml.XmlQualifiedName get_XmlBaseType();
    // 0x06000700  slot 65535  RVA 0x03BE3FB4
    internal string get_Name();
    // 0x06000701  slot 65535  RVA 0x03BE3FBC
    internal string get_Namespace();
    // 0x06000702  slot 65535  RVA 0x03BE3FC4
    internal int get_Length();
    // 0x06000703  slot 65535  RVA 0x03BE3FCC
    internal int get_MaxLength();
    // 0x06000704  slot 65535  RVA 0x03BE3FD4
    internal void set_MaxLength(int value);
    // 0x06000705  slot 65535  RVA 0x03BE3FDC
    internal System.Data.SimpleType get_BaseSimpleType();
    // 0x06000706  slot 65535  RVA 0x03BE3FE4
    public string get_SimpleTypeQualifiedName();
    // 0x06000707  slot 65535  RVA 0x03BE4058
    internal string QualifiedName(string name);
    // 0x06000708  slot 65535  RVA 0x03BE40D8
    internal System.Xml.XmlNode ToNode(System.Xml.XmlDocument dc, System.Collections.Hashtable prefixes, bool inRemoting);
    // 0x06000709  slot 65535  RVA 0x03BE4560
    internal static System.Data.SimpleType CreateEnumeratedType(string values);
    // 0x0600070A  slot 65535  RVA 0x03BE45DC
    internal static System.Data.SimpleType CreateByteArrayType(string encoding);
    // 0x0600070B  slot 65535  RVA 0x03BE4648
    internal static System.Data.SimpleType CreateLimitedStringType(int length);
    // 0x0600070C  slot 65535  RVA 0x03BE46C4
    internal static System.Data.SimpleType CreateSimpleType(System.Data.Common.StorageType typeCode, System.Type type);
    // 0x0600070D  slot 65535  RVA 0x03BE47C8
    internal string HasConflictingDefinition(System.Data.SimpleType otherSimpleType);
    // 0x0600070E  slot 65535  RVA 0x03BE48D4
    internal bool CanHaveMaxLength();
    // 0x0600070F  slot 65535  RVA 0x03BE493C
    internal void ConvertToAnnonymousSimpleType();
    // 0x17000107
    public T BaseType { get; set; }
    // 0x17000108
    public T XmlBaseType { get; set; }
    // 0x17000109
    public T Name { get; set; }
    // 0x1700010A
    public T Namespace { get; set; }
    // 0x1700010B
    public T Length { get; set; }
    // 0x1700010C
    public T MaxLength { get; set; }
    // 0x1700010D
    public TProcessor BaseSimpleType { get; set; }
    // 0x1700010E
    public ArrayType SimpleTypeQualifiedName { get; set; }
  }
}

namespace System.Data
{
  // token 0x02000084
  public class UniqueConstraint : System.Data.Constraint
  {
    // 0x040002B3
    System.Data.DataKey _key;
    // 0x040002B4
    System.Data.Index _constraintIndex;
    // 0x040002B5
    bool _bPrimaryKey;
    // 0x040002B6
    string _constraintName;
    // 0x040002B7
    string[] _columnNames;
    // 0x06000710  slot 65535  RVA 0x03ADA088
    public void .ctor(System.Data.DataColumn column);
    // 0x06000711  slot 65535  RVA 0x03ADA24C
    public void .ctor(string name, System.Data.DataColumn[] columns);
    // 0x06000712  slot 65535  RVA 0x03ADA28C
    public void .ctor(System.Data.DataColumn[] columns);
    // 0x06000713  slot 65535  RVA 0x03ADA2C0
    public void .ctor(string name, string[] columnNames, bool isPrimaryKey);
    // 0x06000714  slot 65535  RVA 0x03ADA304
    public void .ctor(string name, System.Data.DataColumn[] columns, bool isPrimaryKey);
    // 0x06000715  slot 65535  RVA 0x03ADA350
    internal string[] get_ColumnNames();
    // 0x06000716  slot 65535  RVA 0x03ADA35C
    internal System.Data.Index get_ConstraintIndex();
    // 0x06000717  slot 65535  RVA 0x03ADA364
    internal void ConstraintIndexClear();
    // 0x06000718  slot 65535  RVA 0x03ADA394
    internal void ConstraintIndexInitialize();
    // 0x06000719  slot 16  RVA 0x03ADA3E0
    internal abstract void CheckState();
    // 0x0600071A  slot 65535  RVA 0x03ADA3EC
    private void NonVirtualCheckState();
    // 0x0600071B  slot 13  RVA 0x03ADA3F8
    internal abstract void CheckCanAddToCollection(System.Data.ConstraintCollection constraints);
    // 0x0600071C  slot 14  RVA 0x03ADA3FC
    internal abstract bool CanBeRemovedFromCollection(System.Data.ConstraintCollection constraints, bool fThrowException);
    // 0x0600071D  slot 10  RVA 0x03ADA56C
    internal abstract bool CanEnableConstraint();
    // 0x0600071E  slot 18  RVA 0x03ADA5C4
    internal abstract bool IsConstraintViolated();
    // 0x0600071F  slot 15  RVA 0x03ADA854
    internal abstract void CheckConstraint(System.Data.DataRow row, System.Data.DataRowAction action);
    // 0x06000720  slot 9  RVA 0x03ADA964
    internal abstract bool ContainsColumn(System.Data.DataColumn column);
    // 0x06000721  slot 11  RVA 0x03ADA970
    internal abstract System.Data.Constraint Clone(System.Data.DataSet destination);
    // 0x06000722  slot 12  RVA 0x03ADA980
    internal abstract System.Data.Constraint Clone(System.Data.DataSet destination, bool ignorNSforTableLookup);
    // 0x06000723  slot 65535  RVA 0x03ADAEA0
    internal System.Data.UniqueConstraint Clone(System.Data.DataTable table);
    // 0x06000724  slot 19  RVA 0x03ADB32C
    public virtual System.Data.DataColumn[] get_Columns();
    // 0x06000725  slot 65535  RVA 0x03ADA95C
    internal System.Data.DataColumn[] get_ColumnsReference();
    // 0x06000726  slot 65535  RVA 0x03ADB338
    public bool get_IsPrimaryKey();
    // 0x06000727  slot 65535  RVA 0x03ADA144
    private void Create(string constraintName, System.Data.DataColumn[] columns);
    // 0x06000728  slot 0  RVA 0x03ADB388
    public virtual bool Equals(object key2);
    // 0x06000729  slot 2  RVA 0x03ADB444
    public virtual int GetHashCode();
    // 0x0600072A  slot 7  RVA 0x03ADB44C
    internal abstract void set_InCollection(bool value);
    // 0x0600072B  slot 65535  RVA 0x03ADB4A0
    internal System.Data.DataKey get_Key();
    // 0x0600072C  slot 8  RVA 0x03ADB4A8
    public virtual System.Data.DataTable get_Table();
    // 0x1700010F
    public T ColumnNames { get; set; }
    // 0x17000110
    public T ConstraintIndex { get; set; }
    // 0x17000111
    public FieldType Columns { get; set; }
    // 0x17000112
    public ReturnType ColumnsReference { get; set; }
    // 0x17000113
    public ReturnType IsPrimaryKey { get; set; }
    // 0x17000114
    public void InCollection { get; set; }
    // 0x17000115
    public T Key { get; set; }
    // 0x17000116
    public FieldType Table { get; set; }
  }
}

  // token 0x02000086
  private sealed class NameType
  {
    // 0x040002BF
    string name;
    // 0x040002C0
    System.Type type;
    // 0x0600073D  slot 65535  RVA 0x04F01600
    public void .ctor(string n, System.Type t);
    // 0x0600073E  slot 4  RVA 0x04F01638
    public virtual sealed int CompareTo(object obj);
  }

namespace System.Data
{
  // token 0x02000085
  internal sealed class XDRSchema : System.Data.XMLSchema
  {
    // 0x040002B8
    string _schemaName;
    // 0x040002B9
    string _schemaUri;
    // 0x040002BA
    System.Xml.XmlElement _schemaRoot;
    // 0x040002BB
    System.Data.DataSet _ds;
    // 0x040002BC
    char[] s_colonArray;
    // 0x040002BD
    NameType[] s_mapNameTypeXdr;
    // 0x040002BE
    NameType s_enumerationNameType;
    // 0x0600072D  slot 65535  RVA 0x03ADB5C4
    internal void .ctor(System.Data.DataSet ds, bool fInline);
    // 0x0600072E  slot 65535  RVA 0x03ADB648
    internal void LoadSchema(System.Xml.XmlElement schemaRoot, System.Data.DataSet ds);
    // 0x0600072F  slot 65535  RVA 0x03ADBAC4
    internal System.Xml.XmlElement FindTypeNode(System.Xml.XmlElement node);
    // 0x06000730  slot 65535  RVA 0x03ADBDF4
    internal bool IsTextOnlyContent(System.Xml.XmlElement node);
    // 0x06000731  slot 65535  RVA 0x03ADBFC8
    internal bool IsXDRField(System.Xml.XmlElement node, System.Xml.XmlElement typeNode);
    // 0x06000732  slot 65535  RVA 0x03ADB8E0
    internal System.Data.DataTable HandleTable(System.Xml.XmlElement node);
    // 0x06000733  slot 65535  RVA 0x03ADC9F4
    private static NameType FindNameType(string name);
    // 0x06000734  slot 65535  RVA 0x03ADCAEC
    private System.Type ParseDataType(string dt, string dtValues);
    // 0x06000735  slot 65535  RVA 0x03ADCC3C
    internal string GetInstanceName(System.Xml.XmlElement node);
    // 0x06000736  slot 65535  RVA 0x03ADCDB0
    internal void HandleColumn(System.Xml.XmlElement node, System.Data.DataTable table);
    // 0x06000737  slot 65535  RVA 0x03ADC120
    internal void GetMinMax(System.Xml.XmlElement elNode, int minOccurs, int maxOccurs);
    // 0x06000738  slot 65535  RVA 0x03ADD7BC
    internal void GetMinMax(System.Xml.XmlElement elNode, bool isAttribute, int minOccurs, int maxOccurs);
    // 0x06000739  slot 65535  RVA 0x03ADDFE0
    internal void HandleTypeNode(System.Xml.XmlElement typeNode, System.Data.DataTable table, System.Collections.ArrayList tableChildren);
    // 0x0600073A  slot 65535  RVA 0x03ADC378
    internal System.Data.DataTable InstantiateTable(System.Data.DataSet dataSet, System.Xml.XmlElement node, System.Xml.XmlElement typeNode);
    // 0x0600073B  slot 65535  RVA 0x03ADC130
    internal System.Data.DataTable InstantiateSimpleTable(System.Data.DataSet dataSet, System.Xml.XmlElement node);
    // 0x0600073C  slot 65535  RVA 0x03ADE1CC
    private static void .cctor();
  }
}

namespace System.Data
{
  // token 0x02000087
  internal sealed class XMLDiffLoader
  {
    // 0x040002C1
    System.Collections.ArrayList _tables;
    // 0x040002C2
    System.Data.DataSet _dataSet;
    // 0x040002C3
    System.Data.DataTable _dataTable;
    // 0x0600073F  slot 65535  RVA 0x03ADF3AC
    internal void LoadDiffGram(System.Data.DataSet ds, System.Xml.XmlReader dataTextReader);
    // 0x06000740  slot 65535  RVA 0x03ADFC04
    private void CreateTablesHierarchy(System.Data.DataTable dt);
    // 0x06000741  slot 65535  RVA 0x03ADFF54
    internal void LoadDiffGram(System.Data.DataTable dt, System.Xml.XmlReader dataTextReader);
    // 0x06000742  slot 65535  RVA 0x03ADF554
    internal void ProcessDiffs(System.Data.DataSet ds, System.Xml.XmlReader ssync);
    // 0x06000743  slot 65535  RVA 0x03AE0150
    internal void ProcessDiffs(System.Collections.ArrayList tableList, System.Xml.XmlReader ssync);
    // 0x06000744  slot 65535  RVA 0x03ADF83C
    internal void ProcessErrors(System.Data.DataSet ds, System.Xml.XmlReader ssync);
    // 0x06000745  slot 65535  RVA 0x03AE042C
    internal void ProcessErrors(System.Collections.ArrayList dt, System.Xml.XmlReader ssync);
    // 0x06000746  slot 65535  RVA 0x03AE1824
    private System.Data.DataTable GetTable(string tableName, string ns);
    // 0x06000747  slot 65535  RVA 0x03AE0968
    private int ReadOldRowData(System.Data.DataSet ds, System.Data.DataTable table, int pos, System.Xml.XmlReader row);
    // 0x06000748  slot 65535  RVA 0x03AE08FC
    internal void SkipWhitespaces(System.Xml.XmlReader reader);
    // 0x06000749  slot 65535  RVA 0x03AE19FC
    public void .ctor();
  }
}

namespace System.Data
{
  // token 0x02000088
  internal class XMLSchema
  {
    // 0x0600074A  slot 65535  RVA 0x03AE1A04
    internal static System.ComponentModel.TypeConverter GetConverter(System.Type type);
    // 0x0600074B  slot 65535  RVA 0x03ADDB60
    internal static void SetProperties(object instance, System.Xml.XmlAttributeCollection attrs);
    // 0x0600074C  slot 65535  RVA 0x03ADB860
    internal static bool FEqualIdentity(System.Xml.XmlNode node, string name, string ns);
    // 0x0600074D  slot 65535  RVA 0x03AE1A68
    internal static bool GetBooleanAttribute(System.Xml.XmlElement element, string attrName, string attrNS, bool defVal);
    // 0x0600074E  slot 65535  RVA 0x03ADD688
    internal static string GenUniqueColumnName(string proposedName, System.Data.DataTable table);
    // 0x0600074F  slot 65535  RVA 0x03ADB640
    public void .ctor();
  }
}

namespace System.Data
{
  // token 0x02000089
  internal sealed class ConstraintTable
  {
    // 0x040002C4
    System.Data.DataTable table;
    // 0x040002C5
    System.Xml.Schema.XmlSchemaIdentityConstraint constraint;
    // 0x06000750  slot 65535  RVA 0x0400A0D4
    public void .ctor(System.Data.DataTable t, System.Xml.Schema.XmlSchemaIdentityConstraint c);
  }
}

  // token 0x0200008B
  private sealed class NameType
  {
    // 0x040002DA
    string name;
    // 0x040002DB
    System.Type type;
    // 0x06000788  slot 65535  RVA 0x04F016B4
    public void .ctor(string n, System.Type t);
    // 0x06000789  slot 4  RVA 0x04F016EC
    public virtual sealed int CompareTo(object obj);
  }

namespace System.Data
{
  // token 0x0200008A
  internal sealed class XSDSchema : System.Data.XMLSchema
  {
    // 0x040002C6
    System.Xml.Schema.XmlSchemaSet _schemaSet;
    // 0x040002C7
    System.Xml.Schema.XmlSchemaElement _dsElement;
    // 0x040002C8
    System.Data.DataSet _ds;
    // 0x040002C9
    string _schemaName;
    // 0x040002CA
    System.Collections.ArrayList _columnExpressions;
    // 0x040002CB
    System.Collections.Hashtable _constraintNodes;
    // 0x040002CC
    System.Collections.ArrayList _refTables;
    // 0x040002CD
    System.Collections.ArrayList _complexTypes;
    // 0x040002CE
    System.Xml.Schema.XmlSchemaObjectCollection _annotations;
    // 0x040002CF
    System.Xml.Schema.XmlSchemaObjectCollection _elements;
    // 0x040002D0
    System.Collections.Hashtable _attributes;
    // 0x040002D1
    System.Collections.Hashtable _elementsTable;
    // 0x040002D2
    System.Collections.Hashtable _attributeGroups;
    // 0x040002D3
    System.Collections.Hashtable _schemaTypes;
    // 0x040002D4
    System.Collections.Hashtable _expressions;
    // 0x040002D5
    System.Collections.Generic.Dictionary<System.Data.DataTable, System.Collections.Generic.List<System.Data.DataTable>> _tableDictionary;
    // 0x040002D6
    System.Collections.Hashtable _udSimpleTypes;
    // 0x040002D7
    System.Collections.Hashtable _existingSimpleTypeMap;
    // 0x040002D8
    bool _fromInference;
    // 0x040002D9
    NameType[] s_mapNameTypeXsd;
    // 0x06000751  slot 65535  RVA 0x03AE1BC4
    internal bool get_FromInference();
    // 0x06000752  slot 65535  RVA 0x03AE1BCC
    internal void set_FromInference(bool value);
    // 0x06000753  slot 65535  RVA 0x03AE1BD8
    private void CollectElementsAnnotations(System.Xml.Schema.XmlSchema schema);
    // 0x06000754  slot 65535  RVA 0x03AE1C64
    private void CollectElementsAnnotations(System.Xml.Schema.XmlSchema schema, System.Collections.ArrayList schemaList);
    // 0x06000755  slot 65535  RVA 0x03AE2690
    internal static string QualifiedName(string name);
    // 0x06000756  slot 65535  RVA 0x03AE2710
    internal static void SetProperties(object instance, System.Xml.XmlAttribute[] attrs);
    // 0x06000757  slot 65535  RVA 0x03AE2C94
    private static void SetExtProperties(object instance, System.Xml.XmlAttribute[] attrs);
    // 0x06000758  slot 65535  RVA 0x03AE3040
    private void HandleColumnExpression(object instance, System.Xml.XmlAttribute[] attrs);
    // 0x06000759  slot 65535  RVA 0x03AE255C
    internal static string GetMsdataAttribute(System.Xml.Schema.XmlSchemaAnnotated node, string ln);
    // 0x0600075A  slot 65535  RVA 0x03AE3248
    private static void SetExtProperties(object instance, System.Xml.XmlAttributeCollection attrs);
    // 0x0600075B  slot 65535  RVA 0x03AE34A0
    internal void HandleRefTableProperties(System.Collections.ArrayList RefTables, System.Xml.Schema.XmlSchemaElement element);
    // 0x0600075C  slot 65535  RVA 0x03AE367C
    internal void HandleRelation(System.Xml.XmlElement node, bool fNested);
    // 0x0600075D  slot 65535  RVA 0x03AE3E9C
    private bool HasAttributes(System.Xml.Schema.XmlSchemaObjectCollection attributes);
    // 0x0600075E  slot 65535  RVA 0x03AE4104
    private bool IsDatasetParticle(System.Xml.Schema.XmlSchemaParticle pt);
    // 0x0600075F  slot 65535  RVA 0x03AE4B04
    private int DatasetElementCount(System.Xml.Schema.XmlSchemaObjectCollection elements);
    // 0x06000760  slot 65535  RVA 0x03AE4E64
    private System.Xml.Schema.XmlSchemaElement FindDatasetElement(System.Xml.Schema.XmlSchemaObjectCollection elements);
    // 0x06000761  slot 65535  RVA 0x03AE5420
    public void LoadSchema(System.Xml.Schema.XmlSchemaSet schemaSet, System.Data.DataTable dt);
    // 0x06000762  slot 65535  RVA 0x03AE5440
    public void LoadSchema(System.Xml.Schema.XmlSchemaSet schemaSet, System.Data.DataSet ds);
    // 0x06000763  slot 65535  RVA 0x03AE88C0
    private void HandleRelations(System.Xml.Schema.XmlSchemaAnnotation ann, bool fNested);
    // 0x06000764  slot 65535  RVA 0x03AE466C
    internal System.Xml.Schema.XmlSchemaObjectCollection GetParticleItems(System.Xml.Schema.XmlSchemaParticle pt);
    // 0x06000765  slot 65535  RVA 0x03AE8BB4
    internal void HandleParticle(System.Xml.Schema.XmlSchemaParticle pt, System.Data.DataTable table, System.Collections.ArrayList tableChildren, bool isBase);
    // 0x06000766  slot 65535  RVA 0x03AEA2D4
    internal void HandleAttributes(System.Xml.Schema.XmlSchemaObjectCollection attributes, System.Data.DataTable table, bool isBase);
    // 0x06000767  slot 65535  RVA 0x03AEAF8C
    private void HandleAttributeGroup(System.Xml.Schema.XmlSchemaAttributeGroup attributeGroup, System.Data.DataTable table, bool isBase);
    // 0x06000768  slot 65535  RVA 0x03AEB318
    internal void HandleComplexType(System.Xml.Schema.XmlSchemaComplexType ct, System.Data.DataTable table, System.Collections.ArrayList tableChildren, bool isNillable);
    // 0x06000769  slot 65535  RVA 0x03AE52D8
    internal System.Xml.Schema.XmlSchemaParticle GetParticle(System.Xml.Schema.XmlSchemaComplexType ct);
    // 0x0600076A  slot 65535  RVA 0x03AECA90
    internal System.Data.DataColumn FindField(System.Data.DataTable table, string field);
    // 0x0600076B  slot 65535  RVA 0x03AECC58
    internal System.Data.DataColumn[] BuildKey(System.Xml.Schema.XmlSchemaIdentityConstraint keyNode, System.Data.DataTable table);
    // 0x0600076C  slot 65535  RVA 0x03AE4D00
    internal bool GetBooleanAttribute(System.Xml.Schema.XmlSchemaAnnotated element, string attrName, bool defVal);
    // 0x0600076D  slot 65535  RVA 0x03AE7260
    internal string GetStringAttribute(System.Xml.Schema.XmlSchemaAnnotated element, string attrName, string defVal);
    // 0x0600076E  slot 65535  RVA 0x03AECEE8
    internal static System.Data.AcceptRejectRule TranslateAcceptRejectRule(string strRule);
    // 0x0600076F  slot 65535  RVA 0x03AECF70
    internal static System.Data.Rule TranslateRule(string strRule);
    // 0x06000770  slot 65535  RVA 0x03AED060
    internal void HandleKeyref(System.Xml.Schema.XmlSchemaKeyref keyref);
    // 0x06000771  slot 65535  RVA 0x03AED948
    internal void HandleConstraint(System.Xml.Schema.XmlSchemaIdentityConstraint keyNode);
    // 0x06000772  slot 65535  RVA 0x03AEDDA8
    internal System.Data.DataTable InstantiateSimpleTable(System.Xml.Schema.XmlSchemaElement node);
    // 0x06000773  slot 65535  RVA 0x03AE35A0
    internal string GetInstanceName(System.Xml.Schema.XmlSchemaAnnotated node);
    // 0x06000774  slot 65535  RVA 0x03AEE8AC
    internal System.Data.DataTable InstantiateTable(System.Xml.Schema.XmlSchemaElement node, System.Xml.Schema.XmlSchemaComplexType typeNode, bool isRef);
    // 0x06000775  slot 65535  RVA 0x03AEFE54
    public static System.Type XsdtoClr(string xsdTypeName);
    // 0x06000776  slot 65535  RVA 0x03AEFF54
    private static NameType FindNameType(string name);
    // 0x06000777  slot 65535  RVA 0x03AF004C
    private System.Type ParseDataType(string dt);
    // 0x06000778  slot 65535  RVA 0x03AF01C8
    internal static bool IsXsdType(string name);
    // 0x06000779  slot 65535  RVA 0x03AE72F0
    internal System.Xml.Schema.XmlSchemaAnnotated FindTypeNode(System.Xml.Schema.XmlSchemaAnnotated node);
    // 0x0600077A  slot 65535  RVA 0x03AEC0D4
    internal void HandleSimpleTypeSimpleContentColumn(System.Xml.Schema.XmlSchemaSimpleType typeNode, string strType, System.Data.DataTable table, bool isBase, System.Xml.XmlAttribute[] attrs, bool isNillable);
    // 0x0600077B  slot 65535  RVA 0x03AEB918
    internal void HandleSimpleContentColumn(string strType, System.Data.DataTable table, bool isBase, System.Xml.XmlAttribute[] attrs, bool isNillable);
    // 0x0600077C  slot 65535  RVA 0x03AEA580
    internal void HandleAttributeColumn(System.Xml.Schema.XmlSchemaAttribute attrib, System.Data.DataTable table, bool isBase);
    // 0x0600077D  slot 65535  RVA 0x03AE9534
    internal void HandleElementColumn(System.Xml.Schema.XmlSchemaElement elem, System.Data.DataTable table, bool isBase);
    // 0x0600077E  slot 65535  RVA 0x03AE77A0
    internal void HandleDataSet(System.Xml.Schema.XmlSchemaElement node, bool isNewDataSet);
    // 0x0600077F  slot 65535  RVA 0x03AF0244
    private void AddTablesToList(System.Collections.Generic.List<System.Data.DataTable> tableList, System.Data.DataTable dt);
    // 0x06000780  slot 65535  RVA 0x03AEE4A4
    private string GetPrefix(string ns);
    // 0x06000781  slot 65535  RVA 0x03AF03D8
    private string GetNamespaceFromPrefix(string prefix);
    // 0x06000782  slot 65535  RVA 0x03AEFC78
    private string GetTableNamespace(System.Xml.Schema.XmlSchemaIdentityConstraint key);
    // 0x06000783  slot 65535  RVA 0x03AED81C
    private string GetTableName(System.Xml.Schema.XmlSchemaIdentityConstraint key);
    // 0x06000784  slot 65535  RVA 0x03AE487C
    internal bool IsTable(System.Xml.Schema.XmlSchemaElement node);
    // 0x06000785  slot 65535  RVA 0x03AE7614
    internal System.Data.DataTable HandleTable(System.Xml.Schema.XmlSchemaElement node);
    // 0x06000786  slot 65535  RVA 0x03AF07E8
    public void .ctor();
    // 0x06000787  slot 65535  RVA 0x03AF07F0
    private static void .cctor();
    // 0x17000117
    public T FromInference { get; set; }
  }
}

namespace System.Data
{
  // token 0x0200008C
  internal sealed class XmlIgnoreNamespaceReader : System.Xml.XmlNodeReader
  {
    // 0x040002DC
    System.Collections.Generic.List<string> _namespacesToIgnore;
    // 0x0600078A  slot 65535  RVA 0x046F1298
    internal void .ctor(System.Xml.XmlDocument xdoc, string[] namespacesToIgnore);
    // 0x0600078B  slot 27  RVA 0x046F132C
    public virtual bool MoveToFirstAttribute();
    // 0x0600078C  slot 28  RVA 0x046F1440
    public virtual bool MoveToNextAttribute();
  }
}

namespace System.Data
{
  // token 0x0200008D
  internal sealed class XmlDataLoader
  {
    // 0x040002DD
    System.Data.DataSet _dataSet;
    // 0x040002DE
    System.Data.XmlToDatasetMap _nodeToSchemaMap;
    // 0x040002DF
    System.Collections.Hashtable _nodeToRowMap;
    // 0x040002E0
    System.Collections.Stack _childRowsStack;
    // 0x040002E1
    System.Collections.Hashtable _htableExcludedNS;
    // 0x040002E2
    bool _fIsXdr;
    // 0x040002E3
    bool _isDiffgram;
    // 0x040002E4
    System.Xml.XmlElement _topMostNode;
    // 0x040002E5
    bool _ignoreSchema;
    // 0x040002E6
    System.Data.DataTable _dataTable;
    // 0x040002E7
    bool _isTableLevel;
    // 0x040002E8
    bool _fromInference;
    // 0x040002E9
    System.Xml.XmlReader _dataReader;
    // 0x040002EA
    object _XSD_XMLNS_NS;
    // 0x040002EB
    object _XDR_SCHEMA;
    // 0x040002EC
    object _XDRNS;
    // 0x040002ED
    object _SQL_SYNC;
    // 0x040002EE
    object _UPDGNS;
    // 0x040002EF
    object _XSD_SCHEMA;
    // 0x040002F0
    object _XSDNS;
    // 0x040002F1
    object _DFFNS;
    // 0x040002F2
    object _MSDNS;
    // 0x040002F3
    object _DIFFID;
    // 0x040002F4
    object _HASCHANGES;
    // 0x040002F5
    object _ROWORDER;
    // 0x0600078D  slot 65535  RVA 0x046E7D18
    internal void .ctor(System.Data.DataSet dataset, bool IsXdr, bool ignoreSchema);
    // 0x0600078E  slot 65535  RVA 0x046E7DB0
    internal void .ctor(System.Data.DataSet dataset, bool IsXdr, System.Xml.XmlElement topNode, bool ignoreSchema);
    // 0x0600078F  slot 65535  RVA 0x046E7E80
    internal void .ctor(System.Data.DataTable datatable, bool IsXdr, bool ignoreSchema);
    // 0x06000790  slot 65535  RVA 0x046E7F24
    internal void .ctor(System.Data.DataTable datatable, bool IsXdr, System.Xml.XmlElement topNode, bool ignoreSchema);
    // 0x06000791  slot 65535  RVA 0x046E8000
    internal bool get_FromInference();
    // 0x06000792  slot 65535  RVA 0x046E8008
    internal void set_FromInference(bool value);
    // 0x06000793  slot 65535  RVA 0x046E8014
    private void AttachRows(System.Data.DataRow parentRow, System.Xml.XmlNode parentElement);
    // 0x06000794  slot 65535  RVA 0x046E8220
    private int CountNonNSAttributes(System.Xml.XmlNode node);
    // 0x06000795  slot 65535  RVA 0x046E83B4
    private string GetValueForTextOnlyColums(System.Xml.XmlNode n);
    // 0x06000796  slot 65535  RVA 0x046E85E4
    private string GetInitialTextFromNodes(System.Xml.XmlNode n);
    // 0x06000797  slot 65535  RVA 0x046E87C4
    private System.Data.DataColumn GetTextOnlyColumn(System.Data.DataRow row);
    // 0x06000798  slot 65535  RVA 0x046E817C
    internal System.Data.DataRow GetRowFromElement(System.Xml.XmlElement e);
    // 0x06000799  slot 65535  RVA 0x046E888C
    internal bool FColumnElement(System.Xml.XmlElement e);
    // 0x0600079A  slot 65535  RVA 0x046E8318
    private bool FExcludedNamespace(string ns);
    // 0x0600079B  slot 65535  RVA 0x046E8980
    private bool FIgnoreNamespace(System.Xml.XmlNode node);
    // 0x0600079C  slot 65535  RVA 0x046E8C58
    private bool FIgnoreNamespace(System.Xml.XmlReader node);
    // 0x0600079D  slot 65535  RVA 0x046E8588
    internal bool IsTextLikeNode(System.Xml.XmlNodeType n);
    // 0x0600079E  slot 65535  RVA 0x046E885C
    internal bool IsTextOnly(System.Data.DataColumn c);
    // 0x0600079F  slot 65535  RVA 0x046E8CEC
    internal void LoadData(System.Xml.XmlDocument xdoc);
    // 0x060007A0  slot 65535  RVA 0x046E9158
    private void LoadRowData(System.Data.DataRow row, System.Xml.XmlElement rowElement);
    // 0x060007A1  slot 65535  RVA 0x046E9D6C
    private void LoadRows(System.Data.DataRow parentRow, System.Xml.XmlNode parentElement);
    // 0x060007A2  slot 65535  RVA 0x046EA0B8
    private void SetRowValueFromXmlText(System.Data.DataRow row, System.Data.DataColumn col, string xmlText);
    // 0x060007A3  slot 65535  RVA 0x046EA130
    private void InitNameTable();
    // 0x060007A4  slot 65535  RVA 0x046EA390
    internal void LoadData(System.Xml.XmlReader reader);
    // 0x060007A5  slot 65535  RVA 0x046EA740
    private void LoadTopMostTable(System.Data.DataTable table);
    // 0x060007A6  slot 65535  RVA 0x046EB31C
    private void LoadTable(System.Data.DataTable table, bool isNested);
    // 0x060007A7  slot 65535  RVA 0x046EC1A0
    private void LoadColumn(System.Data.DataColumn column, object[] foundColumns);
    // 0x060007A8  slot 65535  RVA 0x046EB104
    private bool ProcessXsdSchema();
    // 0x17000118
    public T FromInference { get; set; }
  }
}

namespace System.Data
{
  // token 0x0200008E
  public sealed enum XmlReadMode
  {
    // 0x040002F6
    int value__;
    // 0x040002F7
    System.Data.XmlReadMode Auto;
    // 0x040002F8
    System.Data.XmlReadMode ReadSchema;
    // 0x040002F9
    System.Data.XmlReadMode IgnoreSchema;
    // 0x040002FA
    System.Data.XmlReadMode InferSchema;
    // 0x040002FB
    System.Data.XmlReadMode DiffGram;
    // 0x040002FC
    System.Data.XmlReadMode Fragment;
    // 0x040002FD
    System.Data.XmlReadMode InferTypedSchema;
  }
}

  // token 0x02000090
  private sealed class XmlNodeIdentety
  {
    // 0x04000300
    string LocalName;
    // 0x04000301
    string NamespaceURI;
    // 0x060007BC  slot 65535  RVA 0x04F0189C
    public void .ctor(string localName, string namespaceURI);
    // 0x060007BD  slot 2  RVA 0x04F01AD4
    public virtual int GetHashCode();
    // 0x060007BE  slot 0  RVA 0x04F01AF4
    public virtual bool Equals(object obj);
  }

  // token 0x02000091
  internal sealed class XmlNodeIdHashtable : System.Collections.Hashtable
  {
    // 0x04000302
    XmlNodeIdentety _id;
    // 0x060007BF  slot 65535  RVA 0x04F01804
    public void .ctor(int capacity);
    // 0x060007C0  slot 65535  RVA 0x04F018D4
    public object get_Item(System.Xml.XmlNode node);
    // 0x060007C1  slot 65535  RVA 0x04F01958
    public object get_Item(System.Xml.XmlReader dataReader);
    // 0x060007C2  slot 65535  RVA 0x04F019D4
    public object get_Item(System.Data.DataTable table);
    // 0x060007C3  slot 65535  RVA 0x04F01A48
    public object get_Item(string name);
    // 0x17000119
    public T Item { get; set; }
    // 0x1700011A
    public T Item { get; set; }
    // 0x1700011B
    public T Item { get; set; }
    // 0x1700011C
    public T Item { get; set; }
  }

  // token 0x02000092
  private sealed class TableSchemaInfo
  {
    // 0x04000303
    System.Data.DataTable TableSchema;
    // 0x04000304
    XmlNodeIdHashtable ColumnsSchemaMap;
    // 0x060007C4  slot 65535  RVA 0x04F01768
    public void .ctor(System.Data.DataTable tableSchema);
  }

namespace System.Data
{
  // token 0x0200008F
  internal sealed class XmlToDatasetMap
  {
    // 0x040002FE
    XmlNodeIdHashtable _tableSchemaMap;
    // 0x040002FF
    TableSchemaInfo _lastTableSchemaInfo;
    // 0x060007A9  slot 65535  RVA 0x046E9024
    public void .ctor(System.Data.DataSet dataSet, System.Xml.XmlNameTable nameTable);
    // 0x060007AA  slot 65535  RVA 0x046EA6C0
    public void .ctor(System.Xml.XmlNameTable nameTable, System.Data.DataSet dataSet);
    // 0x060007AB  slot 65535  RVA 0x046E8FE4
    public void .ctor(System.Data.DataTable dataTable, System.Xml.XmlNameTable nameTable);
    // 0x060007AC  slot 65535  RVA 0x046EA700
    public void .ctor(System.Xml.XmlNameTable nameTable, System.Data.DataTable dataTable);
    // 0x060007AD  slot 65535  RVA 0x046EA104
    internal static bool IsMappedColumn(System.Data.DataColumn c);
    // 0x060007AE  slot 65535  RVA 0x046F3474
    private TableSchemaInfo AddTableSchema(System.Data.DataTable table, System.Xml.XmlNameTable nameTable);
    // 0x060007AF  slot 65535  RVA 0x046F35A0
    private TableSchemaInfo AddTableSchema(System.Xml.XmlNameTable nameTable, System.Data.DataTable table);
    // 0x060007B0  slot 65535  RVA 0x046F371C
    private bool AddColumnSchema(System.Data.DataColumn col, System.Xml.XmlNameTable nameTable, XmlNodeIdHashtable columns);
    // 0x060007B1  slot 65535  RVA 0x046F39C4
    private bool AddColumnSchema(System.Xml.XmlNameTable nameTable, System.Data.DataColumn col, XmlNodeIdHashtable columns);
    // 0x060007B2  slot 65535  RVA 0x046F1558
    private void BuildIdentityMap(System.Data.DataSet dataSet, System.Xml.XmlNameTable nameTable);
    // 0x060007B3  slot 65535  RVA 0x046F1B58
    private void BuildIdentityMap(System.Xml.XmlNameTable nameTable, System.Data.DataSet dataSet);
    // 0x060007B4  slot 65535  RVA 0x046F2664
    private void BuildIdentityMap(System.Data.DataTable dataTable, System.Xml.XmlNameTable nameTable);
    // 0x060007B5  slot 65535  RVA 0x046F2988
    private void BuildIdentityMap(System.Xml.XmlNameTable nameTable, System.Data.DataTable dataTable);
    // 0x060007B6  slot 65535  RVA 0x046F3B80
    private System.Collections.ArrayList GetSelfAndDescendants(System.Data.DataTable dt);
    // 0x060007B7  slot 65535  RVA 0x046E8A70
    public object GetColumnSchema(System.Xml.XmlNode node, bool fIgnoreNamespace);
    // 0x060007B8  slot 65535  RVA 0x046EC070
    public object GetColumnSchema(System.Data.DataTable table, System.Xml.XmlReader dataReader, bool fIgnoreNamespace);
    // 0x060007B9  slot 65535  RVA 0x046E9064
    public object GetSchemaForNode(System.Xml.XmlNode node, bool fIgnoreNamespace);
    // 0x060007BA  slot 65535  RVA 0x046EB040
    public System.Data.DataTable GetTableForNode(System.Xml.XmlReader node, bool fIgnoreNamespace);
    // 0x060007BB  slot 65535  RVA 0x046F3858
    private void HandleSpecialColumn(System.Data.DataColumn col, System.Xml.XmlNameTable nameTable, XmlNodeIdHashtable columns);
  }
}

namespace System.Data
{
  // token 0x02000093
  public sealed enum XmlWriteMode
  {
    // 0x04000305
    int value__;
    // 0x04000306
    System.Data.XmlWriteMode WriteSchema;
    // 0x04000307
    System.Data.XmlWriteMode IgnoreSchema;
    // 0x04000308
    System.Data.XmlWriteMode DiffGram;
  }
}

namespace System.Data
{
  // token 0x02000094
  internal sealed enum SchemaFormat
  {
    // 0x04000309
    int value__;
    // 0x0400030A
    System.Data.SchemaFormat Public;
    // 0x0400030B
    System.Data.SchemaFormat Remoting;
    // 0x0400030C
    System.Data.SchemaFormat WebService;
    // 0x0400030D
    System.Data.SchemaFormat RemotingSkipSchema;
    // 0x0400030E
    System.Data.SchemaFormat WebServiceSkipSchema;
  }
}

namespace System.Data
{
  // token 0x02000095
  internal sealed class XmlTreeGen
  {
    // 0x0400030F
    System.Collections.ArrayList _constraintNames;
    // 0x04000310
    System.Collections.Hashtable _namespaces;
    // 0x04000311
    System.Collections.Hashtable _autogenerated;
    // 0x04000312
    System.Collections.Hashtable _prefixes;
    // 0x04000313
    System.Data.DataSet _ds;
    // 0x04000314
    System.Collections.ArrayList _tables;
    // 0x04000315
    System.Collections.ArrayList _relations;
    // 0x04000316
    System.Xml.XmlDocument _dc;
    // 0x04000317
    System.Xml.XmlElement _sRoot;
    // 0x04000318
    int _prefixCount;
    // 0x04000319
    System.Data.SchemaFormat _schFormat;
    // 0x0400031A
    string _filePath;
    // 0x0400031B
    string _fileName;
    // 0x0400031C
    string _fileExt;
    // 0x0400031D
    System.Xml.XmlElement _dsElement;
    // 0x0400031E
    System.Xml.XmlElement _constraintSeparator;
    // 0x0400031F
    System.Converter<System.Type, string> _targetConverter;
    // 0x060007C5  slot 65535  RVA 0x046EFF60
    internal void .ctor(System.Data.SchemaFormat format);
    // 0x060007C6  slot 65535  RVA 0x046F3F94
    internal static void AddExtendedProperties(System.Data.PropertyCollection props, System.Xml.XmlElement node);
    // 0x060007C7  slot 65535  RVA 0x046F3F9C
    internal static void AddExtendedProperties(System.Data.PropertyCollection props, System.Xml.XmlElement node, System.Type type);
    // 0x060007C8  slot 65535  RVA 0x046F4744
    internal void AddXdoProperties(object instance, System.Xml.XmlElement root, System.Xml.XmlDocument xd);
    // 0x060007C9  slot 65535  RVA 0x046F4908
    internal void AddXdoProperty(System.ComponentModel.PropertyDescriptor pd, object instance, System.Xml.XmlElement root, System.Xml.XmlDocument xd);
    // 0x060007CA  slot 65535  RVA 0x046F0480
    internal static string XmlDataTypeName(System.Type type);
    // 0x060007CB  slot 65535  RVA 0x046F54A0
    private void GenerateConstraintNames(System.Data.DataTable table, bool fromTable);
    // 0x060007CC  slot 65535  RVA 0x046F599C
    private void GenerateConstraintNames(System.Collections.ArrayList tables);
    // 0x060007CD  slot 65535  RVA 0x046F5A98
    private void GenerateConstraintNames(System.Data.DataSet ds);
    // 0x060007CE  slot 65535  RVA 0x046F5D40
    private static bool _PropsNotEmpty(System.Data.PropertyCollection props);
    // 0x060007CF  slot 65535  RVA 0x046F5D6C
    private bool HaveExtendedProperties(System.Data.DataSet ds);
    // 0x060007D0  slot 65535  RVA 0x046F5EF4
    internal void WriteSchemaRoot(System.Xml.XmlDocument xd, System.Xml.XmlElement rootSchema, string targetNamespace);
    // 0x060007D1  slot 65535  RVA 0x046F0324
    internal static void ValidateColumnMapping(System.Type columnType);
    // 0x060007D2  slot 65535  RVA 0x046F6150
    internal void SetupAutoGenerated(System.Data.DataSet ds);
    // 0x060007D3  slot 65535  RVA 0x046F6E14
    internal void SetupAutoGenerated(System.Collections.ArrayList dt);
    // 0x060007D4  slot 65535  RVA 0x046F63F4
    internal void SetupAutoGenerated(System.Data.DataTable dt);
    // 0x060007D5  slot 65535  RVA 0x046F7534
    private void CreateTablesHierarchy(System.Data.DataTable dt);
    // 0x060007D6  slot 65535  RVA 0x046F7884
    private void CreateRelations(System.Data.DataTable dt);
    // 0x060007D7  slot 65535  RVA 0x046F7BA0
    private System.Data.DataTable[] CreateToplevelTables();
    // 0x060007D8  slot 65535  RVA 0x046F7EC4
    internal void SchemaTree(System.Xml.XmlDocument xd, System.Xml.XmlWriter xmlWriter, System.Data.DataSet ds, System.Data.DataTable dt, bool writeHierarchy);
    // 0x060007D9  slot 65535  RVA 0x046FB3D4
    internal System.Xml.XmlElement SchemaTree(System.Xml.XmlDocument xd, System.Data.DataTable dt);
    // 0x060007DA  slot 65535  RVA 0x046FA6C4
    internal System.Xml.XmlElement FillDataSetElement(System.Xml.XmlDocument xd, System.Data.DataSet ds, System.Data.DataTable dt);
    // 0x060007DB  slot 65535  RVA 0x046FE304
    internal void SetPath(System.Xml.XmlWriter xw);
    // 0x060007DC  slot 65535  RVA 0x046EFFF8
    internal void Save(System.Data.DataSet ds, System.Xml.XmlWriter xw);
    // 0x060007DD  slot 65535  RVA 0x046FE4F8
    internal void Save(System.Data.DataTable dt, System.Xml.XmlWriter xw);
    // 0x060007DE  slot 65535  RVA 0x046FE4EC
    internal void Save(System.Data.DataSet ds, System.Data.DataTable dt, System.Xml.XmlWriter xw);
    // 0x060007DF  slot 65535  RVA 0x046F000C
    internal void Save(System.Data.DataSet ds, System.Data.DataTable dt, System.Xml.XmlWriter xw, bool writeHierarchy);
    // 0x060007E0  slot 65535  RVA 0x046FE5BC
    internal void Save(System.Data.DataSet ds, System.Data.DataTable dt, System.Xml.XmlWriter xw, bool writeHierarchy, System.Converter<System.Type, string> multipleTargetConverter);
    // 0x060007E1  slot 65535  RVA 0x046FADFC
    internal System.Xml.XmlElement HandleRelation(System.Data.DataRelation rel, System.Xml.XmlDocument dc);
    // 0x060007E2  slot 65535  RVA 0x046FE710
    private static System.Xml.XmlElement FindSimpleType(System.Xml.XmlElement schema, string name);
    // 0x060007E3  slot 65535  RVA 0x046FE808
    internal System.Xml.XmlElement GetSchema(string NamespaceURI);
    // 0x060007E4  slot 65535  RVA 0x046FEAB0
    internal void HandleColumnType(System.Data.DataColumn col, System.Xml.XmlDocument dc, System.Xml.XmlElement root, System.Xml.XmlElement schema);
    // 0x060007E5  slot 65535  RVA 0x046FEF5C
    internal void AddColumnProperties(System.Data.DataColumn col, System.Xml.XmlElement root);
    // 0x060007E6  slot 65535  RVA 0x046FF614
    private string FindTargetNamespace(System.Data.DataTable table);
    // 0x060007E7  slot 65535  RVA 0x046FF730
    internal System.Xml.XmlElement HandleColumn(System.Data.DataColumn col, System.Xml.XmlDocument dc, System.Xml.XmlElement schema, bool fWriteOrdinal);
    // 0x060007E8  slot 65535  RVA 0x04700490
    internal static string TranslateAcceptRejectRule(System.Data.AcceptRejectRule rule);
    // 0x060007E9  slot 65535  RVA 0x04700500
    internal static string TranslateRule(System.Data.Rule rule);
    // 0x060007EA  slot 65535  RVA 0x046FAD40
    internal void AppendChildWithoutRef(System.Xml.XmlElement node, string Namespace, System.Xml.XmlElement el, string refString);
    // 0x060007EB  slot 65535  RVA 0x047002BC
    internal System.Xml.XmlElement FindTypeNode(System.Xml.XmlElement node, string strType);
    // 0x060007EC  slot 65535  RVA 0x046FAD38
    internal System.Xml.XmlElement HandleTable(System.Data.DataTable table, System.Xml.XmlDocument dc, System.Xml.XmlElement schema);
    // 0x060007ED  slot 65535  RVA 0x047005B8
    private bool HasMixedColumns(System.Data.DataTable table);
    // 0x060007EE  slot 65535  RVA 0x046F6F0C
    internal static bool AutoGenerated(System.Data.DataColumn col);
    // 0x060007EF  slot 65535  RVA 0x04700934
    internal static bool AutoGenerated(System.Data.DataRelation rel);
    // 0x060007F0  slot 65535  RVA 0x046F7454
    internal static bool AutoGenerated(System.Data.UniqueConstraint unique);
    // 0x060007F1  slot 65535  RVA 0x046F7448
    private bool AutoGenerated(System.Data.ForeignKeyConstraint fk);
    // 0x060007F2  slot 65535  RVA 0x04700A1C
    internal static bool AutoGenerated(System.Data.ForeignKeyConstraint fk, bool checkRelation);
    // 0x060007F3  slot 65535  RVA 0x04700B74
    private bool IsAutoGenerated(object o);
    // 0x060007F4  slot 65535  RVA 0x046FB824
    internal System.Xml.XmlElement HandleTable(System.Data.DataTable table, System.Xml.XmlDocument dc, System.Xml.XmlElement schema, bool genNested);
    // 0x060007F5  slot 65535  RVA 0x046F5284
    private void SetMSDataAttribute(System.Xml.XmlElement root, System.Type type);
  }
}

namespace System.Data
{
  // token 0x02000096
  internal sealed class NewDiffgramGen
  {
    // 0x04000320
    System.Xml.XmlDocument _doc;
    // 0x04000321
    System.Data.DataSet _ds;
    // 0x04000322
    System.Data.DataTable _dt;
    // 0x04000323
    System.Xml.XmlWriter _xmlw;
    // 0x04000324
    bool _fBefore;
    // 0x04000325
    bool _fErrors;
    // 0x04000326
    System.Collections.Hashtable _rowsOrder;
    // 0x04000327
    System.Collections.ArrayList _tables;
    // 0x04000328
    bool _writeHierarchy;
    // 0x060007F6  slot 65535  RVA 0x03EBC62C
    internal void .ctor(System.Data.DataSet ds);
    // 0x060007F7  slot 65535  RVA 0x03EBC9B8
    internal void .ctor(System.Data.DataTable dt, bool writeHierarchy);
    // 0x060007F8  slot 65535  RVA 0x03EBCAA0
    private void CreateTableHierarchy(System.Data.DataTable dt);
    // 0x060007F9  slot 65535  RVA 0x03EBC740
    private void DoAssignments(System.Collections.ArrayList tables);
    // 0x060007FA  slot 65535  RVA 0x03EBCDF0
    private bool EmptyData();
    // 0x060007FB  slot 65535  RVA 0x03EBCEE8
    internal void Save(System.Xml.XmlWriter xmlw);
    // 0x060007FC  slot 65535  RVA 0x03EBCEF0
    internal void Save(System.Xml.XmlWriter xmlw, System.Data.DataTable table);
    // 0x060007FD  slot 65535  RVA 0x03EBD2F8
    private void GenerateTable(System.Data.DataTable table);
    // 0x060007FE  slot 65535  RVA 0x03EBD378
    private void GenerateTableErrors(System.Data.DataTable table);
    // 0x060007FF  slot 65535  RVA 0x03EBD8F0
    private void GenerateRow(System.Data.DataRow row);
    // 0x06000800  slot 65535  RVA 0x03EBDEAC
    private void GenerateColumn(System.Data.DataRow row, System.Data.DataColumn col, System.Data.DataRowVersion version);
    // 0x06000801  slot 65535  RVA 0x03EBE938
    internal static string QualifiedName(string prefix, string name);
  }
}

namespace System.Data
{
  // token 0x02000097
  internal sealed class XmlDataTreeWriter
  {
    // 0x04000329
    System.Xml.XmlWriter _xmlw;
    // 0x0400032A
    System.Data.DataSet _ds;
    // 0x0400032B
    System.Data.DataTable _dt;
    // 0x0400032C
    System.Collections.ArrayList _dTables;
    // 0x0400032D
    System.Data.DataTable[] _topLevelTables;
    // 0x0400032E
    bool _fFromTable;
    // 0x0400032F
    bool _isDiffgram;
    // 0x04000330
    System.Collections.Hashtable _rowsOrder;
    // 0x04000331
    bool _writeHierarchy;
    // 0x06000802  slot 65535  RVA 0x046ECB5C
    internal void .ctor(System.Data.DataSet ds);
    // 0x06000803  slot 65535  RVA 0x046ECE64
    internal void .ctor(System.Data.DataTable dt, bool writeHierarchy);
    // 0x06000804  slot 65535  RVA 0x046ED310
    private System.Data.DataTable[] CreateToplevelTables();
    // 0x06000805  slot 65535  RVA 0x046ECFC0
    private void CreateTablesHierarchy(System.Data.DataTable dt);
    // 0x06000806  slot 65535  RVA 0x046ED634
    internal static bool RowHasErrors(System.Data.DataRow row);
    // 0x06000807  slot 65535  RVA 0x046ED708
    internal void SaveDiffgramData(System.Xml.XmlWriter xw, System.Collections.Hashtable rowsOrder);
    // 0x06000808  slot 65535  RVA 0x046EF6B0
    internal void Save(System.Xml.XmlWriter xw, bool writeSchema);
    // 0x06000809  slot 65535  RVA 0x046F0018
    private System.Collections.ArrayList GetNestedChildRelations(System.Data.DataRow row);
    // 0x0600080A  slot 65535  RVA 0x046EDD6C
    internal void XmlDataRowWriter(System.Data.DataRow row, string encodedTableName);
    // 0x0600080B  slot 65535  RVA 0x046F03B8
    internal static bool PreserveSpace(object value);
  }
}

namespace System.Data
{
  // token 0x02000098
  internal sealed class DataTextWriter : System.Xml.XmlWriter
  {
    // 0x04000332
    System.Xml.XmlWriter _xmltextWriter;
    // 0x0600080C  slot 65535  RVA 0x03D4A634
    internal static System.Xml.XmlWriter CreateWriter(System.Xml.XmlWriter xw);
    // 0x0600080D  slot 65535  RVA 0x03D4A694
    private void .ctor(System.Xml.XmlWriter w);
    // 0x0600080E  slot 65535  RVA 0x03D4A6C0
    internal System.IO.Stream get_BaseStream();
    // 0x0600080F  slot 5  RVA 0x03D4A758
    public virtual void WriteStartDocument();
    // 0x06000810  slot 6  RVA 0x03D4A778
    public virtual void WriteStartDocument(bool standalone);
    // 0x06000811  slot 7  RVA 0x03D4A79C
    public virtual void WriteEndDocument();
    // 0x06000812  slot 8  RVA 0x03D4A7BC
    public virtual void WriteDocType(string name, string pubid, string sysid, string subset);
    // 0x06000813  slot 9  RVA 0x03D4A7DC
    public virtual void WriteStartElement(string prefix, string localName, string ns);
    // 0x06000814  slot 10  RVA 0x03D4A7FC
    public virtual void WriteEndElement();
    // 0x06000815  slot 11  RVA 0x03D4A81C
    public virtual void WriteFullEndElement();
    // 0x06000816  slot 12  RVA 0x03D4A83C
    public virtual void WriteStartAttribute(string prefix, string localName, string ns);
    // 0x06000817  slot 13  RVA 0x03D4A85C
    public virtual void WriteEndAttribute();
    // 0x06000818  slot 14  RVA 0x03D4A880
    public virtual void WriteCData(string text);
    // 0x06000819  slot 15  RVA 0x03D4A8A4
    public virtual void WriteComment(string text);
    // 0x0600081A  slot 16  RVA 0x03D4A8C8
    public virtual void WriteProcessingInstruction(string name, string text);
    // 0x0600081B  slot 17  RVA 0x03D4A8EC
    public virtual void WriteEntityRef(string name);
    // 0x0600081C  slot 18  RVA 0x03D4A910
    public virtual void WriteCharEntity(char ch);
    // 0x0600081D  slot 19  RVA 0x03D4A934
    public virtual void WriteWhitespace(string ws);
    // 0x0600081E  slot 20  RVA 0x03D4A958
    public virtual void WriteString(string text);
    // 0x0600081F  slot 21  RVA 0x03D4A97C
    public virtual void WriteSurrogateCharEntity(char lowChar, char highChar);
    // 0x06000820  slot 22  RVA 0x03D4A9A0
    public virtual void WriteChars(char[] buffer, int index, int count);
    // 0x06000821  slot 23  RVA 0x03D4A9C4
    public virtual void WriteRaw(char[] buffer, int index, int count);
    // 0x06000822  slot 24  RVA 0x03D4A9E8
    public virtual void WriteRaw(string data);
    // 0x06000823  slot 25  RVA 0x03D4AA0C
    public virtual void WriteBase64(byte[] buffer, int index, int count);
    // 0x06000824  slot 26  RVA 0x03D4AA30
    public virtual void WriteBinHex(byte[] buffer, int index, int count);
    // 0x06000825  slot 27  RVA 0x03D4AA54
    public virtual System.Xml.WriteState get_WriteState();
    // 0x06000826  slot 28  RVA 0x03D4AA78
    public virtual void Close();
    // 0x06000827  slot 29  RVA 0x03D4AA9C
    public virtual void Flush();
    // 0x06000828  slot 30  RVA 0x03D4AAC0
    public virtual string LookupPrefix(string ns);
    // 0x1700011D
    public T BaseStream { get; set; }
    // 0x1700011E
    public ReturnType WriteState { get; set; }
  }
}

namespace System.Data
{
  // token 0x02000099
  internal sealed class DataTextReader : System.Xml.XmlReader
  {
    // 0x04000333
    System.Xml.XmlReader _xmlreader;
    // 0x06000829  slot 65535  RVA 0x03D4A094
    internal static System.Xml.XmlReader CreateReader(System.Xml.XmlReader xr);
    // 0x0600082A  slot 65535  RVA 0x03D4A0F0
    private void .ctor(System.Xml.XmlReader input);
    // 0x0600082B  slot 5  RVA 0x03D4A168
    public virtual System.Xml.XmlReaderSettings get_Settings();
    // 0x0600082C  slot 6  RVA 0x03D4A188
    public virtual System.Xml.XmlNodeType get_NodeType();
    // 0x0600082D  slot 7  RVA 0x03D4A1A8
    public virtual string get_Name();
    // 0x0600082E  slot 8  RVA 0x03D4A1C8
    public virtual string get_LocalName();
    // 0x0600082F  slot 9  RVA 0x03D4A1E8
    public virtual string get_NamespaceURI();
    // 0x06000830  slot 10  RVA 0x03D4A208
    public virtual string get_Prefix();
    // 0x06000831  slot 11  RVA 0x03D4A228
    public virtual string get_Value();
    // 0x06000832  slot 12  RVA 0x03D4A248
    public virtual int get_Depth();
    // 0x06000833  slot 13  RVA 0x03D4A268
    public virtual string get_BaseURI();
    // 0x06000834  slot 14  RVA 0x03D4A28C
    public virtual bool get_IsEmptyElement();
    // 0x06000835  slot 15  RVA 0x03D4A2B0
    public virtual bool get_IsDefault();
    // 0x06000836  slot 16  RVA 0x03D4A2D4
    public virtual char get_QuoteChar();
    // 0x06000837  slot 17  RVA 0x03D4A2F8
    public virtual System.Xml.XmlSpace get_XmlSpace();
    // 0x06000838  slot 18  RVA 0x03D4A31C
    public virtual string get_XmlLang();
    // 0x06000839  slot 21  RVA 0x03D4A340
    public virtual int get_AttributeCount();
    // 0x0600083A  slot 22  RVA 0x03D4A364
    public virtual string GetAttribute(string name);
    // 0x0600083B  slot 23  RVA 0x03D4A388
    public virtual string GetAttribute(string localName, string namespaceURI);
    // 0x0600083C  slot 24  RVA 0x03D4A3AC
    public virtual string GetAttribute(int i);
    // 0x0600083D  slot 25  RVA 0x03D4A3D0
    public virtual bool MoveToAttribute(string name);
    // 0x0600083E  slot 26  RVA 0x03D4A3F4
    public virtual void MoveToAttribute(int i);
    // 0x0600083F  slot 27  RVA 0x03D4A418
    public virtual bool MoveToFirstAttribute();
    // 0x06000840  slot 28  RVA 0x03D4A43C
    public virtual bool MoveToNextAttribute();
    // 0x06000841  slot 29  RVA 0x03D4A460
    public virtual bool MoveToElement();
    // 0x06000842  slot 30  RVA 0x03D4A484
    public virtual bool ReadAttributeValue();
    // 0x06000843  slot 31  RVA 0x03D4A4A8
    public virtual bool Read();
    // 0x06000844  slot 32  RVA 0x03D4A4CC
    public virtual bool get_EOF();
    // 0x06000845  slot 33  RVA 0x03D4A4F0
    public virtual void Close();
    // 0x06000846  slot 34  RVA 0x03D4A514
    public virtual System.Xml.ReadState get_ReadState();
    // 0x06000847  slot 35  RVA 0x03D4A538
    public virtual void Skip();
    // 0x06000848  slot 36  RVA 0x03D4A55C
    public virtual System.Xml.XmlNameTable get_NameTable();
    // 0x06000849  slot 37  RVA 0x03D4A580
    public virtual string LookupNamespace(string prefix);
    // 0x0600084A  slot 38  RVA 0x03D4A5A4
    public virtual bool get_CanResolveEntity();
    // 0x0600084B  slot 39  RVA 0x03D4A5C8
    public virtual void ResolveEntity();
    // 0x0600084C  slot 40  RVA 0x03D4A5EC
    public virtual bool get_CanReadValueChunk();
    // 0x0600084D  slot 42  RVA 0x03D4A610
    public virtual string ReadString();
    // 0x1700011F
    public T Settings { get; set; }
    // 0x17000120
    public T NodeType { get; set; }
    // 0x17000121
    public T Name { get; set; }
    // 0x17000122
    public T LocalName { get; set; }
    // 0x17000123
    public T NamespaceURI { get; set; }
    // 0x17000124
    public T Prefix { get; set; }
    // 0x17000125
    public T Value { get; set; }
    // 0x17000126
    public T Depth { get; set; }
    // 0x17000127
    public T BaseURI { get; set; }
    // 0x17000128
    public T IsEmptyElement { get; set; }
    // 0x17000129
    public TProcessor IsDefault { get; set; }
    // 0x1700012A
    public ArrayType QuoteChar { get; set; }
    // 0x1700012B
    public FieldType XmlSpace { get; set; }
    // 0x1700012C
    public ReturnType XmlLang { get; set; }
    // 0x1700012D
    public ReturnType AttributeCount { get; set; }
    // 0x1700012E
    public T EOF { get; set; }
    // 0x1700012F
    public FieldType ReadState { get; set; }
    // 0x17000130
    public FieldType NameTable { get; set; }
    // 0x17000131
    public U CanResolveEntity { get; set; }
    // 0x17000132
    public T CanReadValueChunk { get; set; }
  }
}

namespace System.Data.SqlTypes
{
  // token 0x0200009A
  internal sealed interface SQLResource
  {
    // 0x0600084E  slot 65535  RVA 0x03BE2D98
    internal static string get_NullString();
    // 0x0600084F  slot 65535  RVA 0x03BE2DDC
    internal static string get_ArithOverflowMessage();
    // 0x06000850  slot 65535  RVA 0x03BE2E20
    internal static string get_DivideByZeroMessage();
    // 0x06000851  slot 65535  RVA 0x03BE2E64
    internal static string get_NullValueMessage();
    // 0x06000852  slot 65535  RVA 0x03BE2EA8
    internal static string get_TruncationMessage();
    // 0x06000853  slot 65535  RVA 0x03BE2EEC
    internal static string get_DateTimeOverflowMessage();
    // 0x06000854  slot 65535  RVA 0x03BE2F30
    internal static string get_ConcatDiffCollationMessage();
    // 0x06000855  slot 65535  RVA 0x03BE2F74
    internal static string get_CompareDiffCollationMessage();
    // 0x06000856  slot 65535  RVA 0x03BE2FB8
    internal static string get_ConversionOverflowMessage();
    // 0x06000857  slot 65535  RVA 0x03BE2FFC
    internal static string get_TimeZoneSpecifiedMessage();
    // 0x06000858  slot 65535  RVA 0x03BE3040
    internal static string get_InvalidPrecScaleMessage();
    // 0x06000859  slot 65535  RVA 0x03BE3084
    internal static string get_FormatMessage();
    // 0x0600085A  slot 65535  RVA 0x03BE30C8
    internal static string InvalidOpStreamClosed(string method);
    // 0x0600085B  slot 65535  RVA 0x03BE3190
    internal static string InvalidOpStreamNonWritable(string method);
    // 0x0600085C  slot 65535  RVA 0x03BE31DC
    internal static string InvalidOpStreamNonReadable(string method);
    // 0x0600085D  slot 65535  RVA 0x03BE3228
    internal static string InvalidOpStreamNonSeekable(string method);
    // 0x17000133
    public T NullString { get; set; }
    // 0x17000134
    public T ArithOverflowMessage { get; set; }
    // 0x17000135
    public T DivideByZeroMessage { get; set; }
    // 0x17000136
    public T NullValueMessage { get; set; }
    // 0x17000137
    public T TruncationMessage { get; set; }
    // 0x17000138
    public T DateTimeOverflowMessage { get; set; }
    // 0x17000139
    public T ConcatDiffCollationMessage { get; set; }
    // 0x1700013A
    public T CompareDiffCollationMessage { get; set; }
    // 0x1700013B
    public T ConversionOverflowMessage { get; set; }
    // 0x1700013C
    public T TimeZoneSpecifiedMessage { get; set; }
    // 0x1700013D
    public T InvalidPrecScaleMessage { get; set; }
    // 0x1700013E
    public T FormatMessage { get; set; }
  }
}

namespace System.Data.SqlTypes
{
  // token 0x0200009B
  public interface INullable
  {
    // 0x0600085E  slot 0  no body
    public virtual bool get_IsNull();
    // 0x1700013F
    public T IsNull { get; set; }
  }
}

namespace System.Data.SqlTypes
{
  // token 0x0200009C
  public sealed struct SqlBinary
  {
    // 0x04000334
    byte[] _value;
    // 0x04000335
    System.Data.SqlTypes.SqlBinary Null;
    // 0x0600085F  slot 65535  RVA 0x03BE5C58
    private void .ctor(bool fNull);
    // 0x06000860  slot 65535  RVA 0x03BE5C60
    public void .ctor(byte[] value);
    // 0x06000861  slot 4  RVA 0x03BE5CE8
    public virtual sealed bool get_IsNull();
    // 0x06000862  slot 65535  RVA 0x03BE5CF8
    public byte[] get_Value();
    // 0x06000863  slot 65535  RVA 0x03BE5DAC
    public static System.Data.SqlTypes.SqlBinary op_Implicit(byte[] x);
    // 0x06000864  slot 3  RVA 0x03BE5DD8
    public virtual string ToString();
    // 0x06000865  slot 65535  RVA 0x03BE5ED8
    private static System.Data.SqlTypes.EComparison PerformCompareByte(byte[] x, byte[] y);
    // 0x06000866  slot 65535  RVA 0x03BE5FE4
    public static System.Data.SqlTypes.SqlBoolean op_Equality(System.Data.SqlTypes.SqlBinary x, System.Data.SqlTypes.SqlBinary y);
    // 0x06000867  slot 65535  RVA 0x03BE60E8
    public static System.Data.SqlTypes.SqlBoolean op_LessThan(System.Data.SqlTypes.SqlBinary x, System.Data.SqlTypes.SqlBinary y);
    // 0x06000868  slot 65535  RVA 0x03BE61D8
    public static System.Data.SqlTypes.SqlBoolean op_GreaterThan(System.Data.SqlTypes.SqlBinary x, System.Data.SqlTypes.SqlBinary y);
    // 0x06000869  slot 5  RVA 0x03BE62C8
    public virtual sealed int CompareTo(object value);
    // 0x0600086A  slot 65535  RVA 0x03BE6408
    public int CompareTo(System.Data.SqlTypes.SqlBinary value);
    // 0x0600086B  slot 0  RVA 0x03BE6550
    public virtual bool Equals(object value);
    // 0x0600086C  slot 65535  RVA 0x03BE667C
    internal static int HashByteArray(byte[] rgbValue, int length);
    // 0x0600086D  slot 2  RVA 0x03BE66F0
    public virtual int GetHashCode();
    // 0x0600086E  slot 6  RVA 0x03BE67A4
    private virtual sealed System.Xml.Schema.XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema();
    // 0x0600086F  slot 7  RVA 0x03BE67AC
    private virtual sealed void System.Xml.Serialization.IXmlSerializable.ReadXml(System.Xml.XmlReader reader);
    // 0x06000870  slot 8  RVA 0x03BE69A0
    private virtual sealed void System.Xml.Serialization.IXmlSerializable.WriteXml(System.Xml.XmlWriter writer);
    // 0x06000871  slot 65535  RVA 0x03BE6AB4
    public static System.Xml.XmlQualifiedName GetXsdType(System.Xml.Schema.XmlSchemaSet schemaSet);
    // 0x06000872  slot 65535  RVA 0x03BE6B3C
    private static void .cctor();
    // 0x17000140
    public T IsNull { get; set; }
    // 0x17000141
    public T Value { get; set; }
  }
}

namespace System.Data.SqlTypes
{
  // token 0x0200009D
  public sealed struct SqlBoolean
  {
    // 0x04000336
    byte m_value;
    // 0x04000337
    System.Data.SqlTypes.SqlBoolean True;
    // 0x04000338
    System.Data.SqlTypes.SqlBoolean False;
    // 0x04000339
    System.Data.SqlTypes.SqlBoolean Null;
    // 0x0400033A
    System.Data.SqlTypes.SqlBoolean Zero;
    // 0x0400033B
    System.Data.SqlTypes.SqlBoolean One;
    // 0x06000873  slot 65535  RVA 0x03BE60D4
    public void .ctor(bool value);
    // 0x06000874  slot 65535  RVA 0x03BE7C3C
    public void .ctor(int value);
    // 0x06000875  slot 65535  RVA 0x03BE7C50
    private void .ctor(int value, bool fNull);
    // 0x06000876  slot 4  RVA 0x03BE7C6C
    public virtual sealed bool get_IsNull();
    // 0x06000877  slot 65535  RVA 0x03BE6618
    public bool get_Value();
    // 0x06000878  slot 65535  RVA 0x03BE7C7C
    public bool get_IsTrue();
    // 0x06000879  slot 65535  RVA 0x03BE7C8C
    public bool get_IsFalse();
    // 0x0600087A  slot 65535  RVA 0x03BE7C9C
    public static System.Data.SqlTypes.SqlBoolean op_Implicit(bool x);
    // 0x0600087B  slot 65535  RVA 0x03BE6540
    public static bool op_True(System.Data.SqlTypes.SqlBoolean x);
    // 0x0600087C  slot 65535  RVA 0x03BE7CAC
    public static System.Data.SqlTypes.SqlBoolean op_BitwiseAnd(System.Data.SqlTypes.SqlBoolean x, System.Data.SqlTypes.SqlBoolean y);
    // 0x0600087D  slot 65535  RVA 0x03BE7DA0
    public static System.Data.SqlTypes.SqlBoolean op_BitwiseOr(System.Data.SqlTypes.SqlBoolean x, System.Data.SqlTypes.SqlBoolean y);
    // 0x0600087E  slot 65535  RVA 0x03BE7E94
    public byte get_ByteValue();
    // 0x0600087F  slot 3  RVA 0x03BE7EE8
    public virtual string ToString();
    // 0x06000880  slot 65535  RVA 0x03BE7F54
    public static System.Data.SqlTypes.SqlBoolean op_Equality(System.Data.SqlTypes.SqlBoolean x, System.Data.SqlTypes.SqlBoolean y);
    // 0x06000881  slot 65535  RVA 0x03BE7FF0
    public static System.Data.SqlTypes.SqlBoolean And(System.Data.SqlTypes.SqlBoolean x, System.Data.SqlTypes.SqlBoolean y);
    // 0x06000882  slot 65535  RVA 0x03BE8068
    public static System.Data.SqlTypes.SqlBoolean Or(System.Data.SqlTypes.SqlBoolean x, System.Data.SqlTypes.SqlBoolean y);
    // 0x06000883  slot 5  RVA 0x03BE80E0
    public virtual sealed int CompareTo(object value);
    // 0x06000884  slot 65535  RVA 0x03BE8220
    public int CompareTo(System.Data.SqlTypes.SqlBoolean value);
    // 0x06000885  slot 0  RVA 0x03BE82A8
    public virtual bool Equals(object value);
    // 0x06000886  slot 2  RVA 0x03BE8370
    public virtual int GetHashCode();
    // 0x06000887  slot 6  RVA 0x03BE83B4
    private virtual sealed System.Xml.Schema.XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema();
    // 0x06000888  slot 7  RVA 0x03BE83BC
    private virtual sealed void System.Xml.Serialization.IXmlSerializable.ReadXml(System.Xml.XmlReader reader);
    // 0x06000889  slot 8  RVA 0x03BE84FC
    private virtual sealed void System.Xml.Serialization.IXmlSerializable.WriteXml(System.Xml.XmlWriter writer);
    // 0x0600088A  slot 65535  RVA 0x03BE85FC
    public static System.Xml.XmlQualifiedName GetXsdType(System.Xml.Schema.XmlSchemaSet schemaSet);
    // 0x0600088B  slot 65535  RVA 0x03BE8684
    private static void .cctor();
    // 0x17000142
    public T IsNull { get; set; }
    // 0x17000143
    public T Value { get; set; }
    // 0x17000144
    public T IsTrue { get; set; }
    // 0x17000145
    public T IsFalse { get; set; }
    // 0x17000146
    public T ByteValue { get; set; }
  }
}

namespace System.Data.SqlTypes
{
  // token 0x0200009E
  public sealed struct SqlByte
  {
    // 0x0400033C
    bool m_fNotNull;
    // 0x0400033D
    byte m_value;
    // 0x0400033E
    int s_iBitNotByteMax;
    // 0x0400033F
    System.Data.SqlTypes.SqlByte Null;
    // 0x04000340
    System.Data.SqlTypes.SqlByte Zero;
    // 0x04000341
    System.Data.SqlTypes.SqlByte MinValue;
    // 0x04000342
    System.Data.SqlTypes.SqlByte MaxValue;
    // 0x0600088C  slot 65535  RVA 0x03BE9A2C
    private void .ctor(bool fNull);
    // 0x0600088D  slot 65535  RVA 0x03BE9A34
    public void .ctor(byte value);
    // 0x0600088E  slot 4  RVA 0x03BE9A44
    public virtual sealed bool get_IsNull();
    // 0x0600088F  slot 65535  RVA 0x03BE9A54
    public byte get_Value();
    // 0x06000890  slot 65535  RVA 0x03BE9AA4
    public static System.Data.SqlTypes.SqlByte op_Implicit(byte x);
    // 0x06000891  slot 3  RVA 0x03BE9AB4
    public virtual string ToString();
    // 0x06000892  slot 65535  RVA 0x03BE9B10
    public static System.Data.SqlTypes.SqlByte op_Addition(System.Data.SqlTypes.SqlByte x, System.Data.SqlTypes.SqlByte y);
    // 0x06000893  slot 65535  RVA 0x03BE9C2C
    public static System.Data.SqlTypes.SqlByte op_Subtraction(System.Data.SqlTypes.SqlByte x, System.Data.SqlTypes.SqlByte y);
    // 0x06000894  slot 65535  RVA 0x03BE9D48
    public static System.Data.SqlTypes.SqlByte op_Multiply(System.Data.SqlTypes.SqlByte x, System.Data.SqlTypes.SqlByte y);
    // 0x06000895  slot 65535  RVA 0x03BE9E64
    public static System.Data.SqlTypes.SqlByte op_Division(System.Data.SqlTypes.SqlByte x, System.Data.SqlTypes.SqlByte y);
    // 0x06000896  slot 65535  RVA 0x03BE9F4C
    public static System.Data.SqlTypes.SqlByte op_Explicit(System.Data.SqlTypes.SqlInt64 x);
    // 0x06000897  slot 65535  RVA 0x03BEA064
    public static System.Data.SqlTypes.SqlBoolean op_Equality(System.Data.SqlTypes.SqlByte x, System.Data.SqlTypes.SqlByte y);
    // 0x06000898  slot 65535  RVA 0x03BEA104
    public static System.Data.SqlTypes.SqlBoolean op_LessThan(System.Data.SqlTypes.SqlByte x, System.Data.SqlTypes.SqlByte y);
    // 0x06000899  slot 65535  RVA 0x03BEA1A4
    public static System.Data.SqlTypes.SqlBoolean op_GreaterThan(System.Data.SqlTypes.SqlByte x, System.Data.SqlTypes.SqlByte y);
    // 0x0600089A  slot 65535  RVA 0x03BEA244
    public static System.Data.SqlTypes.SqlBoolean LessThan(System.Data.SqlTypes.SqlByte x, System.Data.SqlTypes.SqlByte y);
    // 0x0600089B  slot 65535  RVA 0x03BEA2BC
    public static System.Data.SqlTypes.SqlBoolean GreaterThan(System.Data.SqlTypes.SqlByte x, System.Data.SqlTypes.SqlByte y);
    // 0x0600089C  slot 65535  RVA 0x03BEA334
    public System.Data.SqlTypes.SqlDouble ToSqlDouble();
    // 0x0600089D  slot 65535  RVA 0x03BEA39C
    public System.Data.SqlTypes.SqlInt64 ToSqlInt64();
    // 0x0600089E  slot 5  RVA 0x03BEA404
    public virtual sealed int CompareTo(object value);
    // 0x0600089F  slot 65535  RVA 0x03BEA544
    public int CompareTo(System.Data.SqlTypes.SqlByte value);
    // 0x060008A0  slot 0  RVA 0x03BEA688
    public virtual bool Equals(object value);
    // 0x060008A1  slot 2  RVA 0x03BEA758
    public virtual int GetHashCode();
    // 0x060008A2  slot 6  RVA 0x03BEA798
    private virtual sealed System.Xml.Schema.XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema();
    // 0x060008A3  slot 7  RVA 0x03BEA7A0
    private virtual sealed void System.Xml.Serialization.IXmlSerializable.ReadXml(System.Xml.XmlReader reader);
    // 0x060008A4  slot 8  RVA 0x03BEA8DC
    private virtual sealed void System.Xml.Serialization.IXmlSerializable.WriteXml(System.Xml.XmlWriter writer);
    // 0x060008A5  slot 65535  RVA 0x03BEA9F4
    public static System.Xml.XmlQualifiedName GetXsdType(System.Xml.Schema.XmlSchemaSet schemaSet);
    // 0x060008A6  slot 65535  RVA 0x03BEAA7C
    private static void .cctor();
    // 0x17000147
    public T IsNull { get; set; }
    // 0x17000148
    public T Value { get; set; }
  }
}

namespace System.Data.SqlTypes
{
  // token 0x0200009F
  internal sealed enum SqlBytesCharsState
  {
    // 0x04000343
    int value__;
    // 0x04000344
    System.Data.SqlTypes.SqlBytesCharsState Null;
    // 0x04000345
    System.Data.SqlTypes.SqlBytesCharsState Buffer;
    // 0x04000346
    System.Data.SqlTypes.SqlBytesCharsState Stream;
  }
}

namespace System.Data.SqlTypes
{
  // token 0x020000A0
  public sealed class SqlBytes
  {
    // 0x04000347
    byte[] _rgbBuf;
    // 0x04000348
    long _lCurLen;
    // 0x04000349
    System.IO.Stream _stream;
    // 0x0400034A
    System.Data.SqlTypes.SqlBytesCharsState _state;
    // 0x0400034B
    byte[] _rgbWorkBuf;
    // 0x060008A7  slot 65535  RVA 0x03BEC7D4
    public void .ctor();
    // 0x060008A8  slot 65535  RVA 0x03BEC814
    public void .ctor(byte[] buffer);
    // 0x060008A9  slot 65535  RVA 0x03BEC868
    public void .ctor(System.Data.SqlTypes.SqlBinary value);
    // 0x060008AA  slot 4  RVA 0x03BEC8A4
    public virtual sealed bool get_IsNull();
    // 0x060008AB  slot 65535  RVA 0x03BEC8B4
    public byte[] get_Buffer();
    // 0x060008AC  slot 65535  RVA 0x03BECA44
    public long get_Length();
    // 0x060008AD  slot 65535  RVA 0x03BECAC4
    public byte[] get_Value();
    // 0x060008AE  slot 65535  RVA 0x03BEC804
    public void SetNull();
    // 0x060008AF  slot 65535  RVA 0x03BEC8F8
    private void CopyStreamToBuffer();
    // 0x060008B0  slot 65535  RVA 0x03BEC8E8
    internal bool FStream();
    // 0x060008B1  slot 65535  RVA 0x03BECCAC
    private void SetBuffer(byte[] buffer);
    // 0x060008B2  slot 5  RVA 0x03BECCD4
    private virtual sealed System.Xml.Schema.XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema();
    // 0x060008B3  slot 6  RVA 0x03BECCDC
    private virtual sealed void System.Xml.Serialization.IXmlSerializable.ReadXml(System.Xml.XmlReader r);
    // 0x060008B4  slot 7  RVA 0x03BECEFC
    private virtual sealed void System.Xml.Serialization.IXmlSerializable.WriteXml(System.Xml.XmlWriter writer);
    // 0x060008B5  slot 65535  RVA 0x03BED03C
    public static System.Xml.XmlQualifiedName GetXsdType(System.Xml.Schema.XmlSchemaSet schemaSet);
    // 0x060008B6  slot 8  RVA 0x03BED0C4
    private virtual sealed void System.Runtime.Serialization.ISerializable.GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x060008B7  slot 65535  RVA 0x03BED104
    public static System.Data.SqlTypes.SqlBytes get_Null();
    // 0x17000149
    public T IsNull { get; set; }
    // 0x1700014A
    public T Buffer { get; set; }
    // 0x1700014B
    public T Length { get; set; }
    // 0x1700014C
    public T Value { get; set; }
    // 0x1700014D
    public ReturnType Null { get; set; }
  }
}

namespace System.Data.SqlTypes
{
  // token 0x020000A1
  public sealed class SqlChars
  {
    // 0x0400034C
    char[] _rgchBuf;
    // 0x0400034D
    long _lCurLen;
    // 0x0400034E
    System.Data.SqlTypes.SqlStreamChars _stream;
    // 0x0400034F
    System.Data.SqlTypes.SqlBytesCharsState _state;
    // 0x04000350
    char[] _rgchWorkBuf;
    // 0x060008B8  slot 65535  RVA 0x03BEDF38
    public void .ctor();
    // 0x060008B9  slot 65535  RVA 0x03BEDF78
    public void .ctor(char[] buffer);
    // 0x060008BA  slot 65535  RVA 0x03BEDFCC
    public void .ctor(System.Data.SqlTypes.SqlString value);
    // 0x060008BB  slot 4  RVA 0x03BEE028
    public virtual sealed bool get_IsNull();
    // 0x060008BC  slot 65535  RVA 0x03BEE038
    public char[] get_Buffer();
    // 0x060008BD  slot 65535  RVA 0x03BEE1C0
    public long get_Length();
    // 0x060008BE  slot 65535  RVA 0x03BEE240
    public char[] get_Value();
    // 0x060008BF  slot 65535  RVA 0x03BEDF68
    public void SetNull();
    // 0x060008C0  slot 65535  RVA 0x03BEE06C
    internal bool FStream();
    // 0x060008C1  slot 65535  RVA 0x03BEE07C
    private void CopyStreamToBuffer();
    // 0x060008C2  slot 65535  RVA 0x03BEE420
    private void SetBuffer(char[] buffer);
    // 0x060008C3  slot 5  RVA 0x03BEE448
    private virtual sealed System.Xml.Schema.XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema();
    // 0x060008C4  slot 6  RVA 0x03BEE450
    private virtual sealed void System.Xml.Serialization.IXmlSerializable.ReadXml(System.Xml.XmlReader r);
    // 0x060008C5  slot 7  RVA 0x03BEE584
    private virtual sealed void System.Xml.Serialization.IXmlSerializable.WriteXml(System.Xml.XmlWriter writer);
    // 0x060008C6  slot 65535  RVA 0x03BEE694
    public static System.Xml.XmlQualifiedName GetXsdType(System.Xml.Schema.XmlSchemaSet schemaSet);
    // 0x060008C7  slot 8  RVA 0x03BEE71C
    private virtual sealed void System.Runtime.Serialization.ISerializable.GetObjectData(System.Runtime.Serialization.SerializationInfo info, System.Runtime.Serialization.StreamingContext context);
    // 0x060008C8  slot 65535  RVA 0x03BEE75C
    public static System.Data.SqlTypes.SqlChars get_Null();
    // 0x1700014E
    public T IsNull { get; set; }
    // 0x1700014F
    public T Buffer { get; set; }
    // 0x17000150
    public T Length { get; set; }
    // 0x17000151
    public T Value { get; set; }
    // 0x17000152
    public ReturnType Null { get; set; }
  }
}

namespace System.Data.SqlTypes
{
  // token 0x020000A2
  public sealed struct SqlDateTime
  {
    // 0x04000351
    bool m_fNotNull;
    // 0x04000352
    int m_day;
    // 0x04000353
    int m_time;
    // 0x04000354
    double s_SQLTicksPerMillisecond;
    // 0x04000355
    int SQLTicksPerSecond;
    // 0x04000356
    int SQLTicksPerMinute;
    // 0x04000357
    int SQLTicksPerHour;
    // 0x04000358
    int s_SQLTicksPerDay;
    // 0x04000359
    long s_ticksPerSecond;
    // 0x0400035A
    System.DateTime s_SQLBaseDate;
    // 0x0400035B
    long s_SQLBaseDateTicks;
    // 0x0400035C
    int s_minYear;
    // 0x0400035D
    int s_maxYear;
    // 0x0400035E
    int s_minDay;
    // 0x0400035F
    int s_maxDay;
    // 0x04000360
    int s_minTime;
    // 0x04000361
    int s_maxTime;
    // 0x04000362
    int s_dayBase;
    // 0x04000363
    int[] s_daysToMonth365;
    // 0x04000364
    int[] s_daysToMonth366;
    // 0x04000365
    System.DateTime s_minDateTime;
    // 0x04000366
    System.DateTime s_maxDateTime;
    // 0x04000367
    System.TimeSpan s_minTimeSpan;
    // 0x04000368
    System.TimeSpan s_maxTimeSpan;
    // 0x04000369
    string s_ISO8601_DateTimeFormat;
    // 0x0400036A
    string[] s_dateTimeFormats;
    // 0x0400036B
    System.Data.SqlTypes.SqlDateTime MinValue;
    // 0x0400036C
    System.Data.SqlTypes.SqlDateTime MaxValue;
    // 0x0400036D
    System.Data.SqlTypes.SqlDateTime Null;
    // 0x060008C9  slot 65535  RVA 0x03BF6CEC
    private void .ctor(bool fNull);
    // 0x060008CA  slot 65535  RVA 0x03BF6418
    public void .ctor(System.DateTime value);
    // 0x060008CB  slot 65535  RVA 0x03BF6DF4
    public void .ctor(int dayTicks, int timeTicks);
    // 0x060008CC  slot 4  RVA 0x03BF6F3C
    public virtual sealed bool get_IsNull();
    // 0x060008CD  slot 65535  RVA 0x03BF6F4C
    private static System.TimeSpan ToTimeSpan(System.Data.SqlTypes.SqlDateTime value);
    // 0x060008CE  slot 65535  RVA 0x03BF7004
    private static System.DateTime ToDateTime(System.Data.SqlTypes.SqlDateTime value);
    // 0x060008CF  slot 65535  RVA 0x03BF709C
    private static System.Data.SqlTypes.SqlDateTime FromTimeSpan(System.TimeSpan value);
    // 0x060008D0  slot 65535  RVA 0x03BF6CF8
    private static System.Data.SqlTypes.SqlDateTime FromDateTime(System.DateTime value);
    // 0x060008D1  slot 65535  RVA 0x03BF6920
    public System.DateTime get_Value();
    // 0x060008D2  slot 65535  RVA 0x03BF72B8
    public int get_DayTicks();
    // 0x060008D3  slot 65535  RVA 0x03BF7308
    public int get_TimeTicks();
    // 0x060008D4  slot 65535  RVA 0x03BF2624
    public static System.Data.SqlTypes.SqlDateTime op_Implicit(System.DateTime value);
    // 0x060008D5  slot 3  RVA 0x03BF7358
    public virtual string ToString();
    // 0x060008D6  slot 65535  RVA 0x03BF7420
    public static System.Data.SqlTypes.SqlBoolean op_Equality(System.Data.SqlTypes.SqlDateTime x, System.Data.SqlTypes.SqlDateTime y);
    // 0x060008D7  slot 65535  RVA 0x03BF74D4
    public static System.Data.SqlTypes.SqlBoolean op_LessThan(System.Data.SqlTypes.SqlDateTime x, System.Data.SqlTypes.SqlDateTime y);
    // 0x060008D8  slot 65535  RVA 0x03BF7594
    public static System.Data.SqlTypes.SqlBoolean op_GreaterThan(System.Data.SqlTypes.SqlDateTime x, System.Data.SqlTypes.SqlDateTime y);
    // 0x060008D9  slot 65535  RVA 0x03BF7654
    public static System.Data.SqlTypes.SqlBoolean LessThan(System.Data.SqlTypes.SqlDateTime x, System.Data.SqlTypes.SqlDateTime y);
    // 0x060008DA  slot 65535  RVA 0x03BF76E4
    public static System.Data.SqlTypes.SqlBoolean GreaterThan(System.Data.SqlTypes.SqlDateTime x, System.Data.SqlTypes.SqlDateTime y);
    // 0x060008DB  slot 5  RVA 0x03BF7774
    public virtual sealed int CompareTo(object value);
    // 0x060008DC  slot 65535  RVA 0x03BF78B8
    public int CompareTo(System.Data.SqlTypes.SqlDateTime value);
    // 0x060008DD  slot 0  RVA 0x03BF7A18
    public virtual bool Equals(object value);
    // 0x060008DE  slot 2  RVA 0x03BF7B08
    public virtual int GetHashCode();
    // 0x060008DF  slot 6  RVA 0x03BF7B48
    private virtual sealed System.Xml.Schema.XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema();
    // 0x060008E0  slot 7  RVA 0x03BF7B50
    private virtual sealed void System.Xml.Serialization.IXmlSerializable.ReadXml(System.Xml.XmlReader reader);
    // 0x060008E1  slot 8  RVA 0x03BF7D4C
    private virtual sealed void System.Xml.Serialization.IXmlSerializable.WriteXml(System.Xml.XmlWriter writer);
    // 0x060008E2  slot 65535  RVA 0x03BF7EAC
    public static System.Xml.XmlQualifiedName GetXsdType(System.Xml.Schema.XmlSchemaSet schemaSet);
    // 0x060008E3  slot 65535  RVA 0x03BF7F34
    private static void .cctor();
    // 0x17000153
    public T IsNull { get; set; }
    // 0x17000154
    public T Value { get; set; }
    // 0x17000155
    public T DayTicks { get; set; }
    // 0x17000156
    public T TimeTicks { get; set; }
  }
}

namespace System.Data.SqlTypes
{
  // token 0x020000A3
  public sealed struct SqlDecimal
  {
    // 0x0400036E
    byte _bStatus;
    // 0x0400036F
    byte _bLen;
    // 0x04000370
    byte _bPrec;
    // 0x04000371
    byte _bScale;
    // 0x04000372
    uint _data1;
    // 0x04000373
    uint _data2;
    // 0x04000374
    uint _data3;
    // 0x04000375
    uint _data4;
    // 0x04000376
    byte s_NUMERIC_MAX_PRECISION;
    // 0x04000377
    byte MaxPrecision;
    // 0x04000378
    byte MaxScale;
    // 0x04000379
    byte s_bNullMask;
    // 0x0400037A
    byte s_bIsNull;
    // 0x0400037B
    byte s_bNotNull;
    // 0x0400037C
    byte s_bReverseNullMask;
    // 0x0400037D
    byte s_bSignMask;
    // 0x0400037E
    byte s_bPositive;
    // 0x0400037F
    byte s_bNegative;
    // 0x04000380
    byte s_bReverseSignMask;
    // 0x04000381
    uint s_uiZero;
    // 0x04000382
    int s_cNumeMax;
    // 0x04000383
    long s_lInt32Base;
    // 0x04000384
    ulong s_ulInt32Base;
    // 0x04000385
    ulong s_ulInt32BaseForMod;
    // 0x04000386
    ulong s_llMax;
    // 0x04000387
    uint s_ulBase10;
    // 0x04000388
    double s_DUINT_BASE;
    // 0x04000389
    double s_DUINT_BASE2;
    // 0x0400038A
    double s_DUINT_BASE3;
    // 0x0400038B
    double s_DMAX_NUME;
    // 0x0400038C
    uint s_DBL_DIG;
    // 0x0400038D
    byte s_cNumeDivScaleMin;
    // 0x0400038E
    uint[] s_rgulShiftBase;
    // 0x0400038F
    uint[] s_decimalHelpersLo;
    // 0x04000390
    uint[] s_decimalHelpersMid;
    // 0x04000391
    uint[] s_decimalHelpersHi;
    // 0x04000392
    uint[] s_decimalHelpersHiHi;
    // 0x04000393
    byte[] s_rgCLenFromPrec;
    // 0x04000394
    uint s_ulT1;
    // 0x04000395
    uint s_ulT2;
    // 0x04000396
    uint s_ulT3;
    // 0x04000397
    uint s_ulT4;
    // 0x04000398
    uint s_ulT5;
    // 0x04000399
    uint s_ulT6;
    // 0x0400039A
    uint s_ulT7;
    // 0x0400039B
    uint s_ulT8;
    // 0x0400039C
    uint s_ulT9;
    // 0x0400039D
    ulong s_dwlT10;
    // 0x0400039E
    ulong s_dwlT11;
    // 0x0400039F
    ulong s_dwlT12;
    // 0x040003A0
    ulong s_dwlT13;
    // 0x040003A1
    ulong s_dwlT14;
    // 0x040003A2
    ulong s_dwlT15;
    // 0x040003A3
    ulong s_dwlT16;
    // 0x040003A4
    ulong s_dwlT17;
    // 0x040003A5
    ulong s_dwlT18;
    // 0x040003A6
    ulong s_dwlT19;
    // 0x040003A7
    System.Data.SqlTypes.SqlDecimal Null;
    // 0x040003A8
    System.Data.SqlTypes.SqlDecimal MinValue;
    // 0x040003A9
    System.Data.SqlTypes.SqlDecimal MaxValue;
    // 0x060008E4  slot 65535  RVA 0x03BF97A4
    private byte CalculatePrecision();
    // 0x060008E5  slot 65535  RVA 0x03BF9A18
    private bool VerifyPrecision(byte precision);
    // 0x060008E6  slot 65535  RVA 0x03BF9C78
    private void .ctor(bool fNull);
    // 0x060008E7  slot 65535  RVA 0x03BF9CEC
    public void .ctor(System.Decimal value);
    // 0x060008E8  slot 65535  RVA 0x03BF9E88
    public void .ctor(int value);
    // 0x060008E9  slot 65535  RVA 0x03BFA14C
    public void .ctor(long value);
    // 0x060008EA  slot 65535  RVA 0x03BFA5B4
    private void .ctor(uint[] rglData, byte bLen, byte bPrec, byte bScale, bool fPositive);
    // 0x060008EB  slot 4  RVA 0x03BFA8B8
    public virtual sealed bool get_IsNull();
    // 0x060008EC  slot 65535  RVA 0x03BFA934
    public System.Decimal get_Value();
    // 0x060008ED  slot 65535  RVA 0x03BFAA30
    public bool get_IsPositive();
    // 0x060008EE  slot 65535  RVA 0x03BFA83C
    private void SetPositive();
    // 0x060008EF  slot 65535  RVA 0x03BFAAEC
    private void SetSignBit(bool fPositive);
    // 0x060008F0  slot 65535  RVA 0x03BFAB94
    public byte get_Scale();
    // 0x060008F1  slot 65535  RVA 0x03BFABF0
    public int[] get_Data();
    // 0x060008F2  slot 3  RVA 0x03BF69C8
    public virtual string ToString();
    // 0x060008F3  slot 65535  RVA 0x03BF6490
    public static System.Data.SqlTypes.SqlDecimal Parse(string s);
    // 0x060008F4  slot 65535  RVA 0x03BFB214
    public double ToDouble();
    // 0x060008F5  slot 65535  RVA 0x03BFA938
    private System.Decimal ToDecimal();
    // 0x060008F6  slot 65535  RVA 0x03BF11A8
    public static System.Data.SqlTypes.SqlDecimal op_Implicit(System.Decimal x);
    // 0x060008F7  slot 65535  RVA 0x03BF1274
    public static System.Data.SqlTypes.SqlDecimal op_Implicit(long x);
    // 0x060008F8  slot 65535  RVA 0x03BFB354
    public static System.Data.SqlTypes.SqlDecimal op_UnaryNegation(System.Data.SqlTypes.SqlDecimal x);
    // 0x060008F9  slot 65535  RVA 0x03BFB448
    public static System.Data.SqlTypes.SqlDecimal op_Addition(System.Data.SqlTypes.SqlDecimal x, System.Data.SqlTypes.SqlDecimal y);
    // 0x060008FA  slot 65535  RVA 0x03BFBF5C
    public static System.Data.SqlTypes.SqlDecimal op_Subtraction(System.Data.SqlTypes.SqlDecimal x, System.Data.SqlTypes.SqlDecimal y);
    // 0x060008FB  slot 65535  RVA 0x03BFC048
    public static System.Data.SqlTypes.SqlDecimal op_Multiply(System.Data.SqlTypes.SqlDecimal x, System.Data.SqlTypes.SqlDecimal y);
    // 0x060008FC  slot 65535  RVA 0x03BFC9D0
    public static System.Data.SqlTypes.SqlDecimal op_Division(System.Data.SqlTypes.SqlDecimal x, System.Data.SqlTypes.SqlDecimal y);
    // 0x060008FD  slot 65535  RVA 0x03BF1428
    public static System.Data.SqlTypes.SqlDecimal op_Implicit(System.Data.SqlTypes.SqlByte x);
    // 0x060008FE  slot 65535  RVA 0x03BF12C0
    public static System.Data.SqlTypes.SqlDecimal op_Implicit(System.Data.SqlTypes.SqlInt16 x);
    // 0x060008FF  slot 65535  RVA 0x03BF1374
    public static System.Data.SqlTypes.SqlDecimal op_Implicit(System.Data.SqlTypes.SqlInt32 x);
    // 0x06000900  slot 65535  RVA 0x03BF11C0
    public static System.Data.SqlTypes.SqlDecimal op_Implicit(System.Data.SqlTypes.SqlInt64 x);
    // 0x06000901  slot 65535  RVA 0x03BF14DC
    public static System.Data.SqlTypes.SqlDecimal op_Implicit(System.Data.SqlTypes.SqlMoney x);
    // 0x06000902  slot 65535  RVA 0x03BFD700
    private static void ZeroToMaxLen(uint[] rgulData, int cUI4sCur);
    // 0x06000903  slot 65535  RVA 0x03BFA81C
    private bool FZero();
    // 0x06000904  slot 65535  RVA 0x03BFBEE8
    private bool FGt10_38();
    // 0x06000905  slot 65535  RVA 0x03BFD788
    private bool FGt10_38(uint[] rglData);
    // 0x06000906  slot 65535  RVA 0x03BF9F80
    private static byte BGetPrecUI4(uint value);
    // 0x06000907  slot 65535  RVA 0x03BFA23C
    private static byte BGetPrecUI8(ulong dwlVal);
    // 0x06000908  slot 65535  RVA 0x03BFB058
    private void AddULong(uint ulAdd);
    // 0x06000909  slot 65535  RVA 0x03BFAE5C
    private void MultByULong(uint uiMultiplier);
    // 0x0600090A  slot 65535  RVA 0x03BFD88C
    private uint DivByULong(uint iDivisor);
    // 0x0600090B  slot 65535  RVA 0x03BFB9F8
    internal void AdjustScale(int digits, bool fRound);
    // 0x0600090C  slot 65535  RVA 0x03BFBD7C
    private int LAbsCmp(System.Data.SqlTypes.SqlDecimal snumOp);
    // 0x0600090D  slot 65535  RVA 0x03BFDA20
    private static void MpMove(uint[] rgulS, int ciulS, uint[] rgulD, int ciulD);
    // 0x0600090E  slot 65535  RVA 0x03BFDA90
    private static void MpSet(uint[] rgulD, int ciulD, uint iulN);
    // 0x0600090F  slot 65535  RVA 0x03BFDAC8
    private static void MpNormalize(uint[] rgulU, int ciulU);
    // 0x06000910  slot 65535  RVA 0x03BFDB20
    private static void MpMul1(uint[] piulD, int ciulD, uint iulX);
    // 0x06000911  slot 65535  RVA 0x03BFACD4
    private static void MpDiv1(uint[] rgulU, int ciulU, uint iulD, uint iulR);
    // 0x06000912  slot 65535  RVA 0x03BFDC34
    internal static ulong DWL(uint lo, uint hi);
    // 0x06000913  slot 65535  RVA 0x03BFDC28
    private static uint HI(ulong x);
    // 0x06000914  slot 65535  RVA 0x03BFDC30
    private static uint LO(ulong x);
    // 0x06000915  slot 65535  RVA 0x03BFCE08
    private static void MpDiv(uint[] rgulU, int ciulU, uint[] rgulD, int ciulD, uint[] rgulQ, int ciulQ, uint[] rgulR, int ciulR);
    // 0x06000916  slot 65535  RVA 0x03BFDC40
    private System.Data.SqlTypes.EComparison CompareNm(System.Data.SqlTypes.SqlDecimal snumOp);
    // 0x06000917  slot 65535  RVA 0x03BFA724
    private static void CheckValidPrecScale(byte bPrec, byte bScale);
    // 0x06000918  slot 65535  RVA 0x03BFDE30
    public static System.Data.SqlTypes.SqlBoolean op_Equality(System.Data.SqlTypes.SqlDecimal x, System.Data.SqlTypes.SqlDecimal y);
    // 0x06000919  slot 65535  RVA 0x03BFDEF4
    public static System.Data.SqlTypes.SqlBoolean op_LessThan(System.Data.SqlTypes.SqlDecimal x, System.Data.SqlTypes.SqlDecimal y);
    // 0x0600091A  slot 65535  RVA 0x03BFDFB8
    public static System.Data.SqlTypes.SqlBoolean op_GreaterThan(System.Data.SqlTypes.SqlDecimal x, System.Data.SqlTypes.SqlDecimal y);
    // 0x0600091B  slot 65535  RVA 0x03BFE07C
    public static System.Data.SqlTypes.SqlBoolean LessThan(System.Data.SqlTypes.SqlDecimal x, System.Data.SqlTypes.SqlDecimal y);
    // 0x0600091C  slot 65535  RVA 0x03BFE13C
    public static System.Data.SqlTypes.SqlBoolean GreaterThan(System.Data.SqlTypes.SqlDecimal x, System.Data.SqlTypes.SqlDecimal y);
    // 0x0600091D  slot 65535  RVA 0x03BFE1FC
    public System.Data.SqlTypes.SqlDouble ToSqlDouble();
    // 0x0600091E  slot 65535  RVA 0x03BFE28C
    public System.Data.SqlTypes.SqlInt64 ToSqlInt64();
    // 0x0600091F  slot 65535  RVA 0x03BFE31C
    public System.Data.SqlTypes.SqlMoney ToSqlMoney();
    // 0x06000920  slot 65535  RVA 0x03BFADD0
    private static char ChFromDigit(uint uiDigit);
    // 0x06000921  slot 65535  RVA 0x03BFD81C
    private void StoreFromWorkingArray(uint[] rguiData);
    // 0x06000922  slot 65535  RVA 0x03BFADD8
    private void SetToZero();
    // 0x06000923  slot 5  RVA 0x03BFE3AC
    public virtual sealed int CompareTo(object value);
    // 0x06000924  slot 65535  RVA 0x03BFE508
    public int CompareTo(System.Data.SqlTypes.SqlDecimal value);
    // 0x06000925  slot 0  RVA 0x03BFE6D4
    public virtual bool Equals(object value);
    // 0x06000926  slot 2  RVA 0x03BFE810
    public virtual int GetHashCode();
    // 0x06000927  slot 6  RVA 0x03BFE934
    private virtual sealed System.Xml.Schema.XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema();
    // 0x06000928  slot 7  RVA 0x03BFE93C
    private virtual sealed void System.Xml.Serialization.IXmlSerializable.ReadXml(System.Xml.XmlReader reader);
    // 0x06000929  slot 8  RVA 0x03BFEAC4
    private virtual sealed void System.Xml.Serialization.IXmlSerializable.WriteXml(System.Xml.XmlWriter writer);
    // 0x0600092A  slot 65535  RVA 0x03BFEBAC
    public static System.Xml.XmlQualifiedName GetXsdType(System.Xml.Schema.XmlSchemaSet schemaSet);
    // 0x0600092B  slot 65535  RVA 0x03BFEC34
    private static void .cctor();
    // 0x17000157
    public T IsNull { get; set; }
    // 0x17000158
    public T Value { get; set; }
    // 0x17000159
    public T IsPositive { get; set; }
    // 0x1700015A
    public TProcessor Scale { get; set; }
    // 0x1700015B
    public ArrayType Data { get; set; }
  }
}

namespace System.Data.SqlTypes
{
  // token 0x020000A4
  public sealed struct SqlDouble
  {
    // 0x040003AA
    bool m_fNotNull;
    // 0x040003AB
    double m_value;
    // 0x040003AC
    System.Data.SqlTypes.SqlDouble Null;
    // 0x040003AD
    System.Data.SqlTypes.SqlDouble Zero;
    // 0x040003AE
    System.Data.SqlTypes.SqlDouble MinValue;
    // 0x040003AF
    System.Data.SqlTypes.SqlDouble MaxValue;
    // 0x0600092C  slot 65535  RVA 0x03EF1C60
    private void .ctor(bool fNull);
    // 0x0600092D  slot 65535  RVA 0x03EF1C6C
    public void .ctor(double value);
    // 0x0600092E  slot 4  RVA 0x03EF1D7C
    public virtual sealed bool get_IsNull();
    // 0x0600092F  slot 65535  RVA 0x03EF102C
    public double get_Value();
    // 0x06000930  slot 65535  RVA 0x03EF09DC
    public static System.Data.SqlTypes.SqlDouble op_Implicit(double x);
    // 0x06000931  slot 3  RVA 0x03EF1DD0
    public virtual string ToString();
    // 0x06000932  slot 65535  RVA 0x03EF1DF0
    public static System.Data.SqlTypes.SqlDouble op_UnaryNegation(System.Data.SqlTypes.SqlDouble x);
    // 0x06000933  slot 65535  RVA 0x03EF0A04
    public static System.Data.SqlTypes.SqlDouble op_Addition(System.Data.SqlTypes.SqlDouble x, System.Data.SqlTypes.SqlDouble y);
    // 0x06000934  slot 65535  RVA 0x03EF0C9C
    public static System.Data.SqlTypes.SqlDouble op_Subtraction(System.Data.SqlTypes.SqlDouble x, System.Data.SqlTypes.SqlDouble y);
    // 0x06000935  slot 65535  RVA 0x03EF0B50
    public static System.Data.SqlTypes.SqlDouble op_Multiply(System.Data.SqlTypes.SqlDouble x, System.Data.SqlTypes.SqlDouble y);
    // 0x06000936  slot 65535  RVA 0x03EF0DE8
    public static System.Data.SqlTypes.SqlDouble op_Division(System.Data.SqlTypes.SqlDouble x, System.Data.SqlTypes.SqlDouble y);
    // 0x06000937  slot 65535  RVA 0x03EF1E94
    public static System.Data.SqlTypes.SqlDouble op_Implicit(System.Data.SqlTypes.SqlByte x);
    // 0x06000938  slot 65535  RVA 0x03EF1F40
    public static System.Data.SqlTypes.SqlDouble op_Implicit(System.Data.SqlTypes.SqlInt16 x);
    // 0x06000939  slot 65535  RVA 0x03EF2040
    public static System.Data.SqlTypes.SqlDouble op_Implicit(System.Data.SqlTypes.SqlInt32 x);
    // 0x0600093A  slot 65535  RVA 0x03EF213C
    public static System.Data.SqlTypes.SqlDouble op_Implicit(System.Data.SqlTypes.SqlInt64 x);
    // 0x0600093B  slot 65535  RVA 0x03EF2238
    public static System.Data.SqlTypes.SqlDouble op_Implicit(System.Data.SqlTypes.SqlSingle x);
    // 0x0600093C  slot 65535  RVA 0x03EF2334
    public static System.Data.SqlTypes.SqlDouble op_Implicit(System.Data.SqlTypes.SqlMoney x);
    // 0x0600093D  slot 65535  RVA 0x03EF2458
    public static System.Data.SqlTypes.SqlDouble op_Implicit(System.Data.SqlTypes.SqlDecimal x);
    // 0x0600093E  slot 65535  RVA 0x03EF24FC
    public static System.Data.SqlTypes.SqlBoolean op_Equality(System.Data.SqlTypes.SqlDouble x, System.Data.SqlTypes.SqlDouble y);
    // 0x0600093F  slot 65535  RVA 0x03EF0F6C
    public static System.Data.SqlTypes.SqlBoolean op_LessThan(System.Data.SqlTypes.SqlDouble x, System.Data.SqlTypes.SqlDouble y);
    // 0x06000940  slot 65535  RVA 0x03EF25BC
    public static System.Data.SqlTypes.SqlBoolean op_GreaterThan(System.Data.SqlTypes.SqlDouble x, System.Data.SqlTypes.SqlDouble y);
    // 0x06000941  slot 65535  RVA 0x03EF267C
    public static System.Data.SqlTypes.SqlBoolean LessThan(System.Data.SqlTypes.SqlDouble x, System.Data.SqlTypes.SqlDouble y);
    // 0x06000942  slot 65535  RVA 0x03EF270C
    public static System.Data.SqlTypes.SqlBoolean GreaterThan(System.Data.SqlTypes.SqlDouble x, System.Data.SqlTypes.SqlDouble y);
    // 0x06000943  slot 65535  RVA 0x03EF279C
    public System.Data.SqlTypes.SqlSingle ToSqlSingle();
    // 0x06000944  slot 5  RVA 0x03EF28A4
    public virtual sealed int CompareTo(object value);
    // 0x06000945  slot 65535  RVA 0x03EF29E4
    public int CompareTo(System.Data.SqlTypes.SqlDouble value);
    // 0x06000946  slot 0  RVA 0x03EF2B40
    public virtual bool Equals(object value);
    // 0x06000947  slot 2  RVA 0x03EF2C30
    public virtual int GetHashCode();
    // 0x06000948  slot 6  RVA 0x03EF2C70
    private virtual sealed System.Xml.Schema.XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema();
    // 0x06000949  slot 7  RVA 0x03EF2C78
    private virtual sealed void System.Xml.Serialization.IXmlSerializable.ReadXml(System.Xml.XmlReader reader);
    // 0x0600094A  slot 8  RVA 0x03EF2DB4
    private virtual sealed void System.Xml.Serialization.IXmlSerializable.WriteXml(System.Xml.XmlWriter writer);
    // 0x0600094B  slot 65535  RVA 0x03EF2ED8
    public static System.Xml.XmlQualifiedName GetXsdType(System.Xml.Schema.XmlSchemaSet schemaSet);
    // 0x0600094C  slot 65535  RVA 0x03EF2F60
    private static void .cctor();
    // 0x1700015C
    public T IsNull { get; set; }
    // 0x1700015D
    public T Value { get; set; }
  }
}

namespace System.Data.SqlTypes
{
  // token 0x020000A5
  public sealed struct SqlGuid
  {
    // 0x040003B0
    int s_sizeOfGuid;
    // 0x040003B1
    int[] s_rgiGuidOrder;
    // 0x040003B2
    byte[] m_value;
    // 0x040003B3
    System.Data.SqlTypes.SqlGuid Null;
    // 0x0600094D  slot 65535  RVA 0x03EF4A24
    private void .ctor(bool fNull);
    // 0x0600094E  slot 65535  RVA 0x03EF4A2C
    public void .ctor(System.Guid g);
    // 0x0600094F  slot 4  RVA 0x03EF4A64
    public virtual sealed bool get_IsNull();
    // 0x06000950  slot 65535  RVA 0x03EF4A74
    public System.Guid get_Value();
    // 0x06000951  slot 65535  RVA 0x03EF4AE0
    public static System.Data.SqlTypes.SqlGuid op_Implicit(System.Guid x);
    // 0x06000952  slot 3  RVA 0x03EF4B08
    public virtual string ToString();
    // 0x06000953  slot 65535  RVA 0x03EF4B50
    private static System.Data.SqlTypes.EComparison Compare(System.Data.SqlTypes.SqlGuid x, System.Data.SqlTypes.SqlGuid y);
    // 0x06000954  slot 65535  RVA 0x03EF4C64
    public static System.Data.SqlTypes.SqlBoolean op_Equality(System.Data.SqlTypes.SqlGuid x, System.Data.SqlTypes.SqlGuid y);
    // 0x06000955  slot 65535  RVA 0x03EF4D3C
    public static System.Data.SqlTypes.SqlBoolean op_LessThan(System.Data.SqlTypes.SqlGuid x, System.Data.SqlTypes.SqlGuid y);
    // 0x06000956  slot 65535  RVA 0x03EF4E14
    public static System.Data.SqlTypes.SqlBoolean op_GreaterThan(System.Data.SqlTypes.SqlGuid x, System.Data.SqlTypes.SqlGuid y);
    // 0x06000957  slot 5  RVA 0x03EF4EEC
    public virtual sealed int CompareTo(object value);
    // 0x06000958  slot 65535  RVA 0x03EF502C
    public int CompareTo(System.Data.SqlTypes.SqlGuid value);
    // 0x06000959  slot 0  RVA 0x03EF516C
    public virtual bool Equals(object value);
    // 0x0600095A  slot 2  RVA 0x03EF5238
    public virtual int GetHashCode();
    // 0x0600095B  slot 6  RVA 0x03EF5278
    private virtual sealed System.Xml.Schema.XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema();
    // 0x0600095C  slot 7  RVA 0x03EF5280
    private virtual sealed void System.Xml.Serialization.IXmlSerializable.ReadXml(System.Xml.XmlReader reader);
    // 0x0600095D  slot 8  RVA 0x03EF53B4
    private virtual sealed void System.Xml.Serialization.IXmlSerializable.WriteXml(System.Xml.XmlWriter writer);
    // 0x0600095E  slot 65535  RVA 0x03EF54E8
    public static System.Xml.XmlQualifiedName GetXsdType(System.Xml.Schema.XmlSchemaSet schemaSet);
    // 0x0600095F  slot 65535  RVA 0x03EF5570
    private static void .cctor();
    // 0x1700015E
    public T IsNull { get; set; }
    // 0x1700015F
    public T Value { get; set; }
  }
}

namespace System.Data.SqlTypes
{
  // token 0x020000A6
  public sealed struct SqlInt16
  {
    // 0x040003B4
    bool m_fNotNull;
    // 0x040003B5
    short m_value;
    // 0x040003B6
    int s_MASKI2;
    // 0x040003B7
    System.Data.SqlTypes.SqlInt16 Null;
    // 0x040003B8
    System.Data.SqlTypes.SqlInt16 Zero;
    // 0x040003B9
    System.Data.SqlTypes.SqlInt16 MinValue;
    // 0x040003BA
    System.Data.SqlTypes.SqlInt16 MaxValue;
    // 0x06000960  slot 65535  RVA 0x03EF64A0
    private void .ctor(bool fNull);
    // 0x06000961  slot 65535  RVA 0x03EF64AC
    public void .ctor(short value);
    // 0x06000962  slot 4  RVA 0x03EF1FE4
    public virtual sealed bool get_IsNull();
    // 0x06000963  slot 65535  RVA 0x03EF1FF4
    public short get_Value();
    // 0x06000964  slot 65535  RVA 0x03EF64BC
    public static System.Data.SqlTypes.SqlInt16 op_Implicit(short x);
    // 0x06000965  slot 3  RVA 0x03EF64CC
    public virtual string ToString();
    // 0x06000966  slot 65535  RVA 0x03EF64EC
    public static System.Data.SqlTypes.SqlInt16 op_UnaryNegation(System.Data.SqlTypes.SqlInt16 x);
    // 0x06000967  slot 65535  RVA 0x03EF6580
    public static System.Data.SqlTypes.SqlInt16 op_Addition(System.Data.SqlTypes.SqlInt16 x, System.Data.SqlTypes.SqlInt16 y);
    // 0x06000968  slot 65535  RVA 0x03EF667C
    public static System.Data.SqlTypes.SqlInt16 op_Subtraction(System.Data.SqlTypes.SqlInt16 x, System.Data.SqlTypes.SqlInt16 y);
    // 0x06000969  slot 65535  RVA 0x03EF6778
    public static System.Data.SqlTypes.SqlInt16 op_Multiply(System.Data.SqlTypes.SqlInt16 x, System.Data.SqlTypes.SqlInt16 y);
    // 0x0600096A  slot 65535  RVA 0x03EF68C8
    public static System.Data.SqlTypes.SqlInt16 op_Division(System.Data.SqlTypes.SqlInt16 x, System.Data.SqlTypes.SqlInt16 y);
    // 0x0600096B  slot 65535  RVA 0x03EF6A10
    public static System.Data.SqlTypes.SqlInt16 op_Implicit(System.Data.SqlTypes.SqlByte x);
    // 0x0600096C  slot 65535  RVA 0x03EF6AB8
    public static System.Data.SqlTypes.SqlInt16 op_Explicit(System.Data.SqlTypes.SqlInt64 x);
    // 0x0600096D  slot 65535  RVA 0x03EF6BAC
    public static System.Data.SqlTypes.SqlBoolean op_Equality(System.Data.SqlTypes.SqlInt16 x, System.Data.SqlTypes.SqlInt16 y);
    // 0x0600096E  slot 65535  RVA 0x03EF6C58
    public static System.Data.SqlTypes.SqlBoolean op_LessThan(System.Data.SqlTypes.SqlInt16 x, System.Data.SqlTypes.SqlInt16 y);
    // 0x0600096F  slot 65535  RVA 0x03EF6D04
    public static System.Data.SqlTypes.SqlBoolean op_GreaterThan(System.Data.SqlTypes.SqlInt16 x, System.Data.SqlTypes.SqlInt16 y);
    // 0x06000970  slot 65535  RVA 0x03EF6DB0
    public static System.Data.SqlTypes.SqlBoolean LessThan(System.Data.SqlTypes.SqlInt16 x, System.Data.SqlTypes.SqlInt16 y);
    // 0x06000971  slot 65535  RVA 0x03EF6E28
    public static System.Data.SqlTypes.SqlBoolean GreaterThan(System.Data.SqlTypes.SqlInt16 x, System.Data.SqlTypes.SqlInt16 y);
    // 0x06000972  slot 65535  RVA 0x03EF6EA0
    public System.Data.SqlTypes.SqlDouble ToSqlDouble();
    // 0x06000973  slot 65535  RVA 0x03EF6F04
    public System.Data.SqlTypes.SqlInt64 ToSqlInt64();
    // 0x06000974  slot 5  RVA 0x03EF7008
    public virtual sealed int CompareTo(object value);
    // 0x06000975  slot 65535  RVA 0x03EF7148
    public int CompareTo(System.Data.SqlTypes.SqlInt16 value);
    // 0x06000976  slot 0  RVA 0x03EF7294
    public virtual bool Equals(object value);
    // 0x06000977  slot 2  RVA 0x03EF7368
    public virtual int GetHashCode();
    // 0x06000978  slot 6  RVA 0x03EF73A8
    private virtual sealed System.Xml.Schema.XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema();
    // 0x06000979  slot 7  RVA 0x03EF73B0
    private virtual sealed void System.Xml.Serialization.IXmlSerializable.ReadXml(System.Xml.XmlReader reader);
    // 0x0600097A  slot 8  RVA 0x03EF74EC
    private virtual sealed void System.Xml.Serialization.IXmlSerializable.WriteXml(System.Xml.XmlWriter writer);
    // 0x0600097B  slot 65535  RVA 0x03EF7604
    public static System.Xml.XmlQualifiedName GetXsdType(System.Xml.Schema.XmlSchemaSet schemaSet);
    // 0x0600097C  slot 65535  RVA 0x03EF768C
    private static void .cctor();
    // 0x17000160
    public T IsNull { get; set; }
    // 0x17000161
    public T Value { get; set; }
  }
}

namespace System.Data.SqlTypes
{
  // token 0x020000A7
  public sealed struct SqlInt32
  {
    // 0x040003BB
    bool m_fNotNull;
    // 0x040003BC
    int m_value;
    // 0x040003BD
    long s_iIntMin;
    // 0x040003BE
    long s_lBitNotIntMax;
    // 0x040003BF
    System.Data.SqlTypes.SqlInt32 Null;
    // 0x040003C0
    System.Data.SqlTypes.SqlInt32 Zero;
    // 0x040003C1
    System.Data.SqlTypes.SqlInt32 MinValue;
    // 0x040003C2
    System.Data.SqlTypes.SqlInt32 MaxValue;
    // 0x0600097D  slot 65535  RVA 0x03EF94AC
    private void .ctor(bool fNull);
    // 0x0600097E  slot 65535  RVA 0x03EF94B8
    public void .ctor(int value);
    // 0x0600097F  slot 4  RVA 0x03EF20E0
    public virtual sealed bool get_IsNull();
    // 0x06000980  slot 65535  RVA 0x03EF20F0
    public int get_Value();
    // 0x06000981  slot 65535  RVA 0x03EF94C8
    public static System.Data.SqlTypes.SqlInt32 op_Implicit(int x);
    // 0x06000982  slot 3  RVA 0x03EF94D8
    public virtual string ToString();
    // 0x06000983  slot 65535  RVA 0x03EF94F8
    public static System.Data.SqlTypes.SqlInt32 op_UnaryNegation(System.Data.SqlTypes.SqlInt32 x);
    // 0x06000984  slot 65535  RVA 0x03EF958C
    public static System.Data.SqlTypes.SqlInt32 op_Addition(System.Data.SqlTypes.SqlInt32 x, System.Data.SqlTypes.SqlInt32 y);
    // 0x06000985  slot 65535  RVA 0x03EF96D8
    public static System.Data.SqlTypes.SqlInt32 op_Subtraction(System.Data.SqlTypes.SqlInt32 x, System.Data.SqlTypes.SqlInt32 y);
    // 0x06000986  slot 65535  RVA 0x03EF9814
    public static System.Data.SqlTypes.SqlInt32 op_Multiply(System.Data.SqlTypes.SqlInt32 x, System.Data.SqlTypes.SqlInt32 y);
    // 0x06000987  slot 65535  RVA 0x03EF9964
    public static System.Data.SqlTypes.SqlInt32 op_Division(System.Data.SqlTypes.SqlInt32 x, System.Data.SqlTypes.SqlInt32 y);
    // 0x06000988  slot 65535  RVA 0x03EF9ACC
    public static System.Data.SqlTypes.SqlInt32 op_Implicit(System.Data.SqlTypes.SqlByte x);
    // 0x06000989  slot 65535  RVA 0x03EF9B74
    public static System.Data.SqlTypes.SqlInt32 op_Implicit(System.Data.SqlTypes.SqlInt16 x);
    // 0x0600098A  slot 65535  RVA 0x03EF9C1C
    public static System.Data.SqlTypes.SqlInt32 op_Explicit(System.Data.SqlTypes.SqlInt64 x);
    // 0x0600098B  slot 65535  RVA 0x03EF96C8
    private static bool SameSignInt(int x, int y);
    // 0x0600098C  slot 65535  RVA 0x03EF9D10
    public static System.Data.SqlTypes.SqlBoolean op_Equality(System.Data.SqlTypes.SqlInt32 x, System.Data.SqlTypes.SqlInt32 y);
    // 0x0600098D  slot 65535  RVA 0x03EF9DC0
    public static System.Data.SqlTypes.SqlBoolean op_LessThan(System.Data.SqlTypes.SqlInt32 x, System.Data.SqlTypes.SqlInt32 y);
    // 0x0600098E  slot 65535  RVA 0x03EF9E70
    public static System.Data.SqlTypes.SqlBoolean op_GreaterThan(System.Data.SqlTypes.SqlInt32 x, System.Data.SqlTypes.SqlInt32 y);
    // 0x0600098F  slot 65535  RVA 0x03EF9F20
    public static System.Data.SqlTypes.SqlBoolean LessThan(System.Data.SqlTypes.SqlInt32 x, System.Data.SqlTypes.SqlInt32 y);
    // 0x06000990  slot 65535  RVA 0x03EF9F98
    public static System.Data.SqlTypes.SqlBoolean GreaterThan(System.Data.SqlTypes.SqlInt32 x, System.Data.SqlTypes.SqlInt32 y);
    // 0x06000991  slot 65535  RVA 0x03EFA010
    public System.Data.SqlTypes.SqlDouble ToSqlDouble();
    // 0x06000992  slot 65535  RVA 0x03EFA074
    public System.Data.SqlTypes.SqlInt64 ToSqlInt64();
    // 0x06000993  slot 5  RVA 0x03EFA178
    public virtual sealed int CompareTo(object value);
    // 0x06000994  slot 65535  RVA 0x03EFA2B8
    public int CompareTo(System.Data.SqlTypes.SqlInt32 value);
    // 0x06000995  slot 0  RVA 0x03EFA400
    public virtual bool Equals(object value);
    // 0x06000996  slot 2  RVA 0x03EFA4D4
    public virtual int GetHashCode();
    // 0x06000997  slot 6  RVA 0x03EFA514
    private virtual sealed System.Xml.Schema.XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema();
    // 0x06000998  slot 7  RVA 0x03EFA51C
    private virtual sealed void System.Xml.Serialization.IXmlSerializable.ReadXml(System.Xml.XmlReader reader);
    // 0x06000999  slot 8  RVA 0x03EFA658
    private virtual sealed void System.Xml.Serialization.IXmlSerializable.WriteXml(System.Xml.XmlWriter writer);
    // 0x0600099A  slot 65535  RVA 0x03EFA770
    public static System.Xml.XmlQualifiedName GetXsdType(System.Xml.Schema.XmlSchemaSet schemaSet);
    // 0x0600099B  slot 65535  RVA 0x03EFA7F8
    private static void .cctor();
    // 0x17000162
    public T IsNull { get; set; }
    // 0x17000163
    public T Value { get; set; }
  }
}

namespace System.Data.SqlTypes
{
  // token 0x020000A8
  public sealed struct SqlInt64
  {
    // 0x040003C3
    bool m_fNotNull;
    // 0x040003C4
    long m_value;
    // 0x040003C5
    long s_lLowIntMask;
    // 0x040003C6
    long s_lHighIntMask;
    // 0x040003C7
    System.Data.SqlTypes.SqlInt64 Null;
    // 0x040003C8
    System.Data.SqlTypes.SqlInt64 Zero;
    // 0x040003C9
    System.Data.SqlTypes.SqlInt64 MinValue;
    // 0x040003CA
    System.Data.SqlTypes.SqlInt64 MaxValue;
    // 0x0600099C  slot 65535  RVA 0x03EFC364
    private void .ctor(bool fNull);
    // 0x0600099D  slot 65535  RVA 0x03EFC370
    public void .ctor(long value);
    // 0x0600099E  slot 4  RVA 0x03EF21DC
    public virtual sealed bool get_IsNull();
    // 0x0600099F  slot 65535  RVA 0x03EF21EC
    public long get_Value();
    // 0x060009A0  slot 65535  RVA 0x03EF8710
    public static System.Data.SqlTypes.SqlInt64 op_Implicit(long x);
    // 0x060009A1  slot 3  RVA 0x03EFC380
    public virtual string ToString();
    // 0x060009A2  slot 65535  RVA 0x03EFC3A0
    public static System.Data.SqlTypes.SqlInt64 op_UnaryNegation(System.Data.SqlTypes.SqlInt64 x);
    // 0x060009A3  slot 65535  RVA 0x03EF871C
    public static System.Data.SqlTypes.SqlInt64 op_Addition(System.Data.SqlTypes.SqlInt64 x, System.Data.SqlTypes.SqlInt64 y);
    // 0x060009A4  slot 65535  RVA 0x03EFC448
    public static System.Data.SqlTypes.SqlInt64 op_Subtraction(System.Data.SqlTypes.SqlInt64 x, System.Data.SqlTypes.SqlInt64 y);
    // 0x060009A5  slot 65535  RVA 0x03EFC588
    public static System.Data.SqlTypes.SqlInt64 op_Multiply(System.Data.SqlTypes.SqlInt64 x, System.Data.SqlTypes.SqlInt64 y);
    // 0x060009A6  slot 65535  RVA 0x03EF885C
    public static System.Data.SqlTypes.SqlInt64 op_Division(System.Data.SqlTypes.SqlInt64 x, System.Data.SqlTypes.SqlInt64 y);
    // 0x060009A7  slot 65535  RVA 0x03EFC70C
    public static System.Data.SqlTypes.SqlInt64 op_Modulus(System.Data.SqlTypes.SqlInt64 x, System.Data.SqlTypes.SqlInt64 y);
    // 0x060009A8  slot 65535  RVA 0x03EFC84C
    public static System.Data.SqlTypes.SqlInt64 op_Implicit(System.Data.SqlTypes.SqlByte x);
    // 0x060009A9  slot 65535  RVA 0x03EF6F68
    public static System.Data.SqlTypes.SqlInt64 op_Implicit(System.Data.SqlTypes.SqlInt16 x);
    // 0x060009AA  slot 65535  RVA 0x03EFA0D8
    public static System.Data.SqlTypes.SqlInt64 op_Implicit(System.Data.SqlTypes.SqlInt32 x);
    // 0x060009AB  slot 65535  RVA 0x03EFC8EC
    public static System.Data.SqlTypes.SqlInt64 op_Explicit(System.Data.SqlTypes.SqlDecimal x);
    // 0x060009AC  slot 65535  RVA 0x03EFC438
    private static bool SameSignLong(long x, long y);
    // 0x060009AD  slot 65535  RVA 0x03EFCAC4
    public static System.Data.SqlTypes.SqlBoolean op_Equality(System.Data.SqlTypes.SqlInt64 x, System.Data.SqlTypes.SqlInt64 y);
    // 0x060009AE  slot 65535  RVA 0x03EFCB7C
    public static System.Data.SqlTypes.SqlBoolean op_LessThan(System.Data.SqlTypes.SqlInt64 x, System.Data.SqlTypes.SqlInt64 y);
    // 0x060009AF  slot 65535  RVA 0x03EFCC34
    public static System.Data.SqlTypes.SqlBoolean op_GreaterThan(System.Data.SqlTypes.SqlInt64 x, System.Data.SqlTypes.SqlInt64 y);
    // 0x060009B0  slot 65535  RVA 0x03EFCCEC
    public static System.Data.SqlTypes.SqlBoolean LessThan(System.Data.SqlTypes.SqlInt64 x, System.Data.SqlTypes.SqlInt64 y);
    // 0x060009B1  slot 65535  RVA 0x03EFCD7C
    public static System.Data.SqlTypes.SqlBoolean GreaterThan(System.Data.SqlTypes.SqlInt64 x, System.Data.SqlTypes.SqlInt64 y);
    // 0x060009B2  slot 65535  RVA 0x03EFCE0C
    public System.Data.SqlTypes.SqlByte ToSqlByte();
    // 0x060009B3  slot 65535  RVA 0x03EFCE80
    public System.Data.SqlTypes.SqlDouble ToSqlDouble();
    // 0x060009B4  slot 65535  RVA 0x03EF8998
    public System.Data.SqlTypes.SqlInt16 ToSqlInt16();
    // 0x060009B5  slot 65535  RVA 0x03EFB858
    public System.Data.SqlTypes.SqlInt32 ToSqlInt32();
    // 0x060009B6  slot 65535  RVA 0x03EFCEE8
    public System.Data.SqlTypes.SqlDecimal ToSqlDecimal();
    // 0x060009B7  slot 5  RVA 0x03EFCF80
    public virtual sealed int CompareTo(object value);
    // 0x060009B8  slot 65535  RVA 0x03EFD0C0
    public int CompareTo(System.Data.SqlTypes.SqlInt64 value);
    // 0x060009B9  slot 0  RVA 0x03EFD21C
    public virtual bool Equals(object value);
    // 0x060009BA  slot 2  RVA 0x03EFD30C
    public virtual int GetHashCode();
    // 0x060009BB  slot 6  RVA 0x03EFD34C
    private virtual sealed System.Xml.Schema.XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema();
    // 0x060009BC  slot 7  RVA 0x03EFD354
    private virtual sealed void System.Xml.Serialization.IXmlSerializable.ReadXml(System.Xml.XmlReader reader);
    // 0x060009BD  slot 8  RVA 0x03EFD490
    private virtual sealed void System.Xml.Serialization.IXmlSerializable.WriteXml(System.Xml.XmlWriter writer);
    // 0x060009BE  slot 65535  RVA 0x03EFD5A8
    public static System.Xml.XmlQualifiedName GetXsdType(System.Xml.Schema.XmlSchemaSet schemaSet);
    // 0x060009BF  slot 65535  RVA 0x03EFD630
    private static void .cctor();
    // 0x17000164
    public T IsNull { get; set; }
    // 0x17000165
    public T Value { get; set; }
  }
}

namespace System.Data.SqlTypes
{
  // token 0x020000A9
  public sealed struct SqlMoney
  {
    // 0x040003CB
    bool _fNotNull;
    // 0x040003CC
    long _value;
    // 0x040003CD
    int s_iMoneyScale;
    // 0x040003CE
    long s_lTickBase;
    // 0x040003CF
    double s_dTickBase;
    // 0x040003D0
    long s_minLong;
    // 0x040003D1
    long s_maxLong;
    // 0x040003D2
    System.Data.SqlTypes.SqlMoney Null;
    // 0x040003D3
    System.Data.SqlTypes.SqlMoney Zero;
    // 0x040003D4
    System.Data.SqlTypes.SqlMoney MinValue;
    // 0x040003D5
    System.Data.SqlTypes.SqlMoney MaxValue;
    // 0x060009C0  slot 65535  RVA 0x03EFF224
    private void .ctor(bool fNull);
    // 0x060009C1  slot 65535  RVA 0x03EFF230
    internal void .ctor(long value, int ignored);
    // 0x060009C2  slot 65535  RVA 0x03EFF240
    public void .ctor(int value);
    // 0x060009C3  slot 65535  RVA 0x03EFF2C8
    public void .ctor(long value);
    // 0x060009C4  slot 65535  RVA 0x03EFF3E0
    public void .ctor(System.Decimal value);
    // 0x060009C5  slot 4  RVA 0x03EF23D0
    public virtual sealed bool get_IsNull();
    // 0x060009C6  slot 65535  RVA 0x03EFF528
    public System.Decimal get_Value();
    // 0x060009C7  slot 65535  RVA 0x03EFF570
    public System.Decimal ToDecimal();
    // 0x060009C8  slot 65535  RVA 0x03EF23E0
    public double ToDouble();
    // 0x060009C9  slot 65535  RVA 0x03EFF654
    public static System.Data.SqlTypes.SqlMoney op_Implicit(System.Decimal x);
    // 0x060009CA  slot 65535  RVA 0x03EFF684
    public static System.Data.SqlTypes.SqlMoney op_Implicit(long x);
    // 0x060009CB  slot 3  RVA 0x03EFF6C4
    public virtual string ToString();
    // 0x060009CC  slot 65535  RVA 0x03EFF74C
    public static System.Data.SqlTypes.SqlMoney op_UnaryNegation(System.Data.SqlTypes.SqlMoney x);
    // 0x060009CD  slot 65535  RVA 0x03EFF84C
    public static System.Data.SqlTypes.SqlMoney op_Addition(System.Data.SqlTypes.SqlMoney x, System.Data.SqlTypes.SqlMoney y);
    // 0x060009CE  slot 65535  RVA 0x03EFF9E8
    public static System.Data.SqlTypes.SqlMoney op_Subtraction(System.Data.SqlTypes.SqlMoney x, System.Data.SqlTypes.SqlMoney y);
    // 0x060009CF  slot 65535  RVA 0x03EFFB80
    public static System.Data.SqlTypes.SqlMoney op_Multiply(System.Data.SqlTypes.SqlMoney x, System.Data.SqlTypes.SqlMoney y);
    // 0x060009D0  slot 65535  RVA 0x03EFFCA0
    public static System.Data.SqlTypes.SqlMoney op_Division(System.Data.SqlTypes.SqlMoney x, System.Data.SqlTypes.SqlMoney y);
    // 0x060009D1  slot 65535  RVA 0x03EFFDC0
    public static System.Data.SqlTypes.SqlMoney op_Implicit(System.Data.SqlTypes.SqlByte x);
    // 0x060009D2  slot 65535  RVA 0x03EFFE68
    public static System.Data.SqlTypes.SqlMoney op_Implicit(System.Data.SqlTypes.SqlInt16 x);
    // 0x060009D3  slot 65535  RVA 0x03EFFF08
    public static System.Data.SqlTypes.SqlMoney op_Implicit(System.Data.SqlTypes.SqlInt32 x);
    // 0x060009D4  slot 65535  RVA 0x03EFFFA8
    public static System.Data.SqlTypes.SqlMoney op_Implicit(System.Data.SqlTypes.SqlInt64 x);
    // 0x060009D5  slot 65535  RVA 0x03F00048
    public static System.Data.SqlTypes.SqlMoney op_Explicit(System.Data.SqlTypes.SqlDecimal x);
    // 0x060009D6  slot 65535  RVA 0x03F000FC
    public static System.Data.SqlTypes.SqlBoolean op_Equality(System.Data.SqlTypes.SqlMoney x, System.Data.SqlTypes.SqlMoney y);
    // 0x060009D7  slot 65535  RVA 0x03F001B4
    public static System.Data.SqlTypes.SqlBoolean op_LessThan(System.Data.SqlTypes.SqlMoney x, System.Data.SqlTypes.SqlMoney y);
    // 0x060009D8  slot 65535  RVA 0x03F0026C
    public static System.Data.SqlTypes.SqlBoolean op_GreaterThan(System.Data.SqlTypes.SqlMoney x, System.Data.SqlTypes.SqlMoney y);
    // 0x060009D9  slot 65535  RVA 0x03F00324
    public static System.Data.SqlTypes.SqlBoolean LessThan(System.Data.SqlTypes.SqlMoney x, System.Data.SqlTypes.SqlMoney y);
    // 0x060009DA  slot 65535  RVA 0x03F003B4
    public static System.Data.SqlTypes.SqlBoolean GreaterThan(System.Data.SqlTypes.SqlMoney x, System.Data.SqlTypes.SqlMoney y);
    // 0x060009DB  slot 65535  RVA 0x03F00444
    public System.Data.SqlTypes.SqlDouble ToSqlDouble();
    // 0x060009DC  slot 65535  RVA 0x03F004AC
    public System.Data.SqlTypes.SqlDecimal ToSqlDecimal();
    // 0x060009DD  slot 5  RVA 0x03F00544
    public virtual sealed int CompareTo(object value);
    // 0x060009DE  slot 65535  RVA 0x03F00684
    public int CompareTo(System.Data.SqlTypes.SqlMoney value);
    // 0x060009DF  slot 0  RVA 0x03F007E0
    public virtual bool Equals(object value);
    // 0x060009E0  slot 2  RVA 0x03F008D0
    public virtual int GetHashCode();
    // 0x060009E1  slot 6  RVA 0x03F008EC
    private virtual sealed System.Xml.Schema.XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema();
    // 0x060009E2  slot 7  RVA 0x03F008F4
    private virtual sealed void System.Xml.Serialization.IXmlSerializable.ReadXml(System.Xml.XmlReader reader);
    // 0x060009E3  slot 8  RVA 0x03F00A60
    private virtual sealed void System.Xml.Serialization.IXmlSerializable.WriteXml(System.Xml.XmlWriter writer);
    // 0x060009E4  slot 65535  RVA 0x03F00B88
    public static System.Xml.XmlQualifiedName GetXsdType(System.Xml.Schema.XmlSchemaSet schemaSet);
    // 0x060009E5  slot 65535  RVA 0x03F00C10
    private static void .cctor();
    // 0x17000166
    public T IsNull { get; set; }
    // 0x17000167
    public T Value { get; set; }
  }
}

namespace System.Data.SqlTypes
{
  // token 0x020000AA
  public sealed struct SqlSingle
  {
    // 0x040003D6
    bool _fNotNull;
    // 0x040003D7
    float _value;
    // 0x040003D8
    System.Data.SqlTypes.SqlSingle Null;
    // 0x040003D9
    System.Data.SqlTypes.SqlSingle Zero;
    // 0x040003DA
    System.Data.SqlTypes.SqlSingle MinValue;
    // 0x040003DB
    System.Data.SqlTypes.SqlSingle MaxValue;
    // 0x060009E6  slot 65535  RVA 0x03F02928
    private void .ctor(bool fNull);
    // 0x060009E7  slot 65535  RVA 0x03F02934
    public void .ctor(float value);
    // 0x060009E8  slot 65535  RVA 0x03F029A4
    public void .ctor(double value);
    // 0x060009E9  slot 4  RVA 0x03EF22D8
    public virtual sealed bool get_IsNull();
    // 0x060009EA  slot 65535  RVA 0x03EF22E8
    public float get_Value();
    // 0x060009EB  slot 65535  RVA 0x03F029AC
    public static System.Data.SqlTypes.SqlSingle op_Implicit(float x);
    // 0x060009EC  slot 3  RVA 0x03F029D4
    public virtual string ToString();
    // 0x060009ED  slot 65535  RVA 0x03F029F4
    public static System.Data.SqlTypes.SqlSingle op_UnaryNegation(System.Data.SqlTypes.SqlSingle x);
    // 0x060009EE  slot 65535  RVA 0x03F02A90
    public static System.Data.SqlTypes.SqlSingle op_Addition(System.Data.SqlTypes.SqlSingle x, System.Data.SqlTypes.SqlSingle y);
    // 0x060009EF  slot 65535  RVA 0x03F02BA8
    public static System.Data.SqlTypes.SqlSingle op_Subtraction(System.Data.SqlTypes.SqlSingle x, System.Data.SqlTypes.SqlSingle y);
    // 0x060009F0  slot 65535  RVA 0x03F02CC0
    public static System.Data.SqlTypes.SqlSingle op_Multiply(System.Data.SqlTypes.SqlSingle x, System.Data.SqlTypes.SqlSingle y);
    // 0x060009F1  slot 65535  RVA 0x03F02DD8
    public static System.Data.SqlTypes.SqlSingle op_Division(System.Data.SqlTypes.SqlSingle x, System.Data.SqlTypes.SqlSingle y);
    // 0x060009F2  slot 65535  RVA 0x03F02F28
    public static System.Data.SqlTypes.SqlSingle op_Implicit(System.Data.SqlTypes.SqlByte x);
    // 0x060009F3  slot 65535  RVA 0x03F02FD4
    public static System.Data.SqlTypes.SqlSingle op_Implicit(System.Data.SqlTypes.SqlInt16 x);
    // 0x060009F4  slot 65535  RVA 0x03F03078
    public static System.Data.SqlTypes.SqlSingle op_Implicit(System.Data.SqlTypes.SqlInt32 x);
    // 0x060009F5  slot 65535  RVA 0x03F03118
    public static System.Data.SqlTypes.SqlSingle op_Implicit(System.Data.SqlTypes.SqlInt64 x);
    // 0x060009F6  slot 65535  RVA 0x03F031B8
    public static System.Data.SqlTypes.SqlSingle op_Implicit(System.Data.SqlTypes.SqlMoney x);
    // 0x060009F7  slot 65535  RVA 0x03F03258
    public static System.Data.SqlTypes.SqlSingle op_Implicit(System.Data.SqlTypes.SqlDecimal x);
    // 0x060009F8  slot 65535  RVA 0x03EF2804
    public static System.Data.SqlTypes.SqlSingle op_Explicit(System.Data.SqlTypes.SqlDouble x);
    // 0x060009F9  slot 65535  RVA 0x03F03300
    public static System.Data.SqlTypes.SqlBoolean op_Equality(System.Data.SqlTypes.SqlSingle x, System.Data.SqlTypes.SqlSingle y);
    // 0x060009FA  slot 65535  RVA 0x03F033B8
    public static System.Data.SqlTypes.SqlBoolean op_LessThan(System.Data.SqlTypes.SqlSingle x, System.Data.SqlTypes.SqlSingle y);
    // 0x060009FB  slot 65535  RVA 0x03F03470
    public static System.Data.SqlTypes.SqlBoolean op_GreaterThan(System.Data.SqlTypes.SqlSingle x, System.Data.SqlTypes.SqlSingle y);
    // 0x060009FC  slot 65535  RVA 0x03F03528
    public static System.Data.SqlTypes.SqlBoolean LessThan(System.Data.SqlTypes.SqlSingle x, System.Data.SqlTypes.SqlSingle y);
    // 0x060009FD  slot 65535  RVA 0x03F035A0
    public static System.Data.SqlTypes.SqlBoolean GreaterThan(System.Data.SqlTypes.SqlSingle x, System.Data.SqlTypes.SqlSingle y);
    // 0x060009FE  slot 65535  RVA 0x03F03618
    public System.Data.SqlTypes.SqlDouble ToSqlDouble();
    // 0x060009FF  slot 5  RVA 0x03F0367C
    public virtual sealed int CompareTo(object value);
    // 0x06000A00  slot 65535  RVA 0x03F037BC
    public int CompareTo(System.Data.SqlTypes.SqlSingle value);
    // 0x06000A01  slot 0  RVA 0x03F03904
    public virtual bool Equals(object value);
    // 0x06000A02  slot 2  RVA 0x03F039D8
    public virtual int GetHashCode();
    // 0x06000A03  slot 6  RVA 0x03F03A18
    private virtual sealed System.Xml.Schema.XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema();
    // 0x06000A04  slot 7  RVA 0x03F03A20
    private virtual sealed void System.Xml.Serialization.IXmlSerializable.ReadXml(System.Xml.XmlReader reader);
    // 0x06000A05  slot 8  RVA 0x03F03B5C
    private virtual sealed void System.Xml.Serialization.IXmlSerializable.WriteXml(System.Xml.XmlWriter writer);
    // 0x06000A06  slot 65535  RVA 0x03F03C80
    public static System.Xml.XmlQualifiedName GetXsdType(System.Xml.Schema.XmlSchemaSet schemaSet);
    // 0x06000A07  slot 65535  RVA 0x03F03D08
    private static void .cctor();
    // 0x17000168
    public T IsNull { get; set; }
    // 0x17000169
    public T Value { get; set; }
  }
}

namespace System.Data.SqlTypes
{
  // token 0x020000AB
  public sealed enum SqlCompareOptions
  {
    // 0x040003DC
    int value__;
    // 0x040003DD
    System.Data.SqlTypes.SqlCompareOptions None;
    // 0x040003DE
    System.Data.SqlTypes.SqlCompareOptions IgnoreCase;
    // 0x040003DF
    System.Data.SqlTypes.SqlCompareOptions IgnoreNonSpace;
    // 0x040003E0
    System.Data.SqlTypes.SqlCompareOptions IgnoreKanaType;
    // 0x040003E1
    System.Data.SqlTypes.SqlCompareOptions IgnoreWidth;
    // 0x040003E2
    System.Data.SqlTypes.SqlCompareOptions BinarySort;
    // 0x040003E3
    System.Data.SqlTypes.SqlCompareOptions BinarySort2;
  }
}

namespace System.Data.SqlTypes
{
  // token 0x020000AC
  public sealed struct SqlString
  {
    // 0x040003E4
    string m_value;
    // 0x040003E5
    System.Globalization.CompareInfo m_cmpInfo;
    // 0x040003E6
    int m_lcid;
    // 0x040003E7
    System.Data.SqlTypes.SqlCompareOptions m_flag;
    // 0x040003E8
    bool m_fNotNull;
    // 0x040003E9
    System.Data.SqlTypes.SqlString Null;
    // 0x040003EA
    System.Text.UnicodeEncoding s_unicodeEncoding;
    // 0x040003EB
    int IgnoreCase;
    // 0x040003EC
    int IgnoreWidth;
    // 0x040003ED
    int IgnoreNonSpace;
    // 0x040003EE
    int IgnoreKanaType;
    // 0x040003EF
    int BinarySort;
    // 0x040003F0
    int BinarySort2;
    // 0x040003F1
    System.Data.SqlTypes.SqlCompareOptions s_iDefaultFlag;
    // 0x040003F2
    System.Globalization.CompareOptions s_iValidCompareOptionMask;
    // 0x040003F3
    System.Data.SqlTypes.SqlCompareOptions s_iValidSqlCompareOptionMask;
    // 0x040003F4
    int s_lcidUSEnglish;
    // 0x040003F5
    int s_lcidBinary;
    // 0x06000A08  slot 65535  RVA 0x03F057F8
    private void .ctor(bool fNull);
    // 0x06000A09  slot 65535  RVA 0x03F05808
    public void .ctor(string data, int lcid, System.Data.SqlTypes.SqlCompareOptions compareOptions);
    // 0x06000A0A  slot 65535  RVA 0x03F05958
    public void .ctor(string data);
    // 0x06000A0B  slot 65535  RVA 0x03F05A28
    private void .ctor(int lcid, System.Data.SqlTypes.SqlCompareOptions compareOptions, string data, System.Globalization.CompareInfo cmpInfo);
    // 0x06000A0C  slot 4  RVA 0x03F05AC8
    public virtual sealed bool get_IsNull();
    // 0x06000A0D  slot 65535  RVA 0x03F05AD8
    public string get_Value();
    // 0x06000A0E  slot 65535  RVA 0x03F05B24
    private void SetCompareInfo();
    // 0x06000A0F  slot 65535  RVA 0x03F05BB0
    public static System.Data.SqlTypes.SqlString op_Implicit(string x);
    // 0x06000A10  slot 3  RVA 0x03F05BC4
    public virtual string ToString();
    // 0x06000A11  slot 65535  RVA 0x03F05BDC
    public static System.Data.SqlTypes.SqlString op_Addition(System.Data.SqlTypes.SqlString x, System.Data.SqlTypes.SqlString y);
    // 0x06000A12  slot 65535  RVA 0x03F05D4C
    private static int StringCompare(System.Data.SqlTypes.SqlString x, System.Data.SqlTypes.SqlString y);
    // 0x06000A13  slot 65535  RVA 0x03F063C4
    private static System.Data.SqlTypes.SqlBoolean Compare(System.Data.SqlTypes.SqlString x, System.Data.SqlTypes.SqlString y, System.Data.SqlTypes.EComparison ecExpectedResult);
    // 0x06000A14  slot 65535  RVA 0x03F0651C
    public static System.Data.SqlTypes.SqlBoolean op_Equality(System.Data.SqlTypes.SqlString x, System.Data.SqlTypes.SqlString y);
    // 0x06000A15  slot 65535  RVA 0x03F058A0
    private static void ValidateSqlCompareOptions(System.Data.SqlTypes.SqlCompareOptions compareOptions);
    // 0x06000A16  slot 65535  RVA 0x03F062E8
    public static System.Globalization.CompareOptions CompareOptionsFromSqlCompareOptions(System.Data.SqlTypes.SqlCompareOptions compareOptions);
    // 0x06000A17  slot 65535  RVA 0x03F065C0
    private bool FBinarySort();
    // 0x06000A18  slot 65535  RVA 0x03F05F98
    private static int CompareBinary(System.Data.SqlTypes.SqlString x, System.Data.SqlTypes.SqlString y);
    // 0x06000A19  slot 65535  RVA 0x03F0616C
    private static int CompareBinary2(System.Data.SqlTypes.SqlString x, System.Data.SqlTypes.SqlString y);
    // 0x06000A1A  slot 5  RVA 0x03F065E0
    public virtual sealed int CompareTo(object value);
    // 0x06000A1B  slot 65535  RVA 0x03F06734
    public int CompareTo(System.Data.SqlTypes.SqlString value);
    // 0x06000A1C  slot 0  RVA 0x03F06808
    public virtual bool Equals(object value);
    // 0x06000A1D  slot 2  RVA 0x03F0697C
    public virtual int GetHashCode();
    // 0x06000A1E  slot 6  RVA 0x03F06D0C
    private virtual sealed System.Xml.Schema.XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema();
    // 0x06000A1F  slot 7  RVA 0x03F06D14
    private virtual sealed void System.Xml.Serialization.IXmlSerializable.ReadXml(System.Xml.XmlReader reader);
    // 0x06000A20  slot 8  RVA 0x03F06E1C
    private virtual sealed void System.Xml.Serialization.IXmlSerializable.WriteXml(System.Xml.XmlWriter writer);
    // 0x06000A21  slot 65535  RVA 0x03F06EF8
    public static System.Xml.XmlQualifiedName GetXsdType(System.Xml.Schema.XmlSchemaSet schemaSet);
    // 0x06000A22  slot 65535  RVA 0x03F06F80
    private static void .cctor();
    // 0x1700016A
    public T IsNull { get; set; }
    // 0x1700016B
    public T Value { get; set; }
  }
}

namespace System.Data.SqlTypes
{
  // token 0x020000AD
  internal sealed enum EComparison
  {
    // 0x040003F6
    int value__;
    // 0x040003F7
    System.Data.SqlTypes.EComparison LT;
    // 0x040003F8
    System.Data.SqlTypes.EComparison LE;
    // 0x040003F9
    System.Data.SqlTypes.EComparison EQ;
    // 0x040003FA
    System.Data.SqlTypes.EComparison GE;
    // 0x040003FB
    System.Data.SqlTypes.EComparison GT;
    // 0x040003FC
    System.Data.SqlTypes.EComparison NE;
  }
}

namespace System.Data.SqlTypes
{
  // token 0x020000AE
  public class SqlTypeException : System.SystemException
  {
    // 0x06000A23  slot 65535  RVA 0x03F08360
    public void .ctor();
    // 0x06000A24  slot 65535  RVA 0x03F05D18
    public void .ctor(string message);
    // 0x06000A25  slot 65535  RVA 0x03F028F8
    public void .ctor(string message, System.Exception e);
    // 0x06000A26  slot 65535  RVA 0x03F083C4
    protected void .ctor(System.Runtime.Serialization.SerializationInfo si, System.Runtime.Serialization.StreamingContext sc);
    // 0x06000A27  slot 65535  RVA 0x03F08440
    private static System.Runtime.Serialization.SerializationInfo SqlTypeExceptionSerialization(System.Runtime.Serialization.SerializationInfo si, System.Runtime.Serialization.StreamingContext sc);
  }
}

namespace System.Data.SqlTypes
{
  // token 0x020000AF
  public sealed class SqlNullValueException : System.Data.SqlTypes.SqlTypeException
  {
    // 0x06000A28  slot 65535  RVA 0x03EF1D8C
    public void .ctor();
    // 0x06000A29  slot 65535  RVA 0x03F028C8
    public void .ctor(string message, System.Exception e);
  }
}

namespace System.Data.SqlTypes
{
  // token 0x020000B0
  public sealed class SqlTruncateException : System.Data.SqlTypes.SqlTypeException
  {
    // 0x06000A2A  slot 65535  RVA 0x03F082EC
    public void .ctor();
    // 0x06000A2B  slot 65535  RVA 0x03F08330
    public void .ctor(string message, System.Exception e);
  }
}

namespace System.Data.SqlTypes
{
  // token 0x020000B1
  internal interface SqlStreamChars
  {
    // 0x06000A2C  slot 4  no body
    public virtual long get_Length();
    // 0x06000A2D  slot 5  no body
    public virtual long get_Position();
    // 0x06000A2E  slot 6  no body
    public virtual int Read(char[] buffer, int offset, int count);
    // 0x06000A2F  slot 7  no body
    public virtual long Seek(long offset, System.IO.SeekOrigin origin);
    // 0x1700016C
    public T Length { get; set; }
    // 0x1700016D
    public T Position { get; set; }
  }
}

namespace System.Data.SqlTypes
{
  // token 0x020000B2
  public sealed class SqlXml
  {
    // 0x040003FD
    System.Func<System.IO.Stream, System.Xml.XmlReaderSettings, System.Xml.XmlParserContext, System.Xml.XmlReader> s_sqlReaderDelegate;
    // 0x040003FE
    System.Xml.XmlReaderSettings s_defaultXmlReaderSettings;
    // 0x040003FF
    System.Xml.XmlReaderSettings s_defaultXmlReaderSettingsCloseInput;
    // 0x04000400
    System.Reflection.MethodInfo s_createSqlReaderMethodInfo;
    // 0x04000401
    System.Reflection.MethodInfo _createSqlReaderMethodInfo;
    // 0x04000402
    bool _fNotNull;
    // 0x04000403
    System.IO.Stream _stream;
    // 0x04000404
    bool _firstCreateReader;
    // 0x06000A30  slot 65535  RVA 0x03F09E34
    public void .ctor();
    // 0x06000A31  slot 65535  RVA 0x03F09E7C
    public System.Xml.XmlReader CreateReader();
    // 0x06000A32  slot 65535  RVA 0x03F0A1C4
    internal static System.Xml.XmlReader CreateSqlXmlReader(System.IO.Stream stream, bool closeInput, bool throwTargetInvocationExceptions);
    // 0x06000A33  slot 65535  RVA 0x03F0A3C8
    private static System.Func<System.IO.Stream, System.Xml.XmlReaderSettings, System.Xml.XmlParserContext, System.Xml.XmlReader> CreateSqlReaderDelegate();
    // 0x06000A34  slot 65535  RVA 0x03F0A07C
    private static System.Reflection.MethodInfo get_CreateSqlReaderMethodInfo();
    // 0x06000A35  slot 4  RVA 0x03F09FF0
    public virtual sealed bool get_IsNull();
    // 0x06000A36  slot 65535  RVA 0x03F09E68
    private void SetNull();
    // 0x06000A37  slot 5  RVA 0x03F0A4C8
    private virtual sealed System.Xml.Schema.XmlSchema System.Xml.Serialization.IXmlSerializable.GetSchema();
    // 0x06000A38  slot 6  RVA 0x03F0A4D0
    private virtual sealed void System.Xml.Serialization.IXmlSerializable.ReadXml(System.Xml.XmlReader r);
    // 0x06000A39  slot 7  RVA 0x03F0A6AC
    private virtual sealed void System.Xml.Serialization.IXmlSerializable.WriteXml(System.Xml.XmlWriter writer);
    // 0x06000A3A  slot 65535  RVA 0x03F0A808
    public static System.Xml.XmlQualifiedName GetXsdType(System.Xml.Schema.XmlSchemaSet schemaSet);
    // 0x06000A3B  slot 65535  RVA 0x03F0A890
    private static void .cctor();
    // 0x1700016E
    public T CreateSqlReaderMethodInfo { get; set; }
    // 0x1700016F
    public T IsNull { get; set; }
  }
}

namespace System.Data.SqlTypes
{
  // token 0x020000B3
  internal sealed class SqlXmlStreamWrapper : System.IO.Stream
  {
    // 0x04000405
    System.IO.Stream _stream;
    // 0x04000406
    long _lPosition;
    // 0x04000407
    bool _isClosed;
    // 0x06000A3C  slot 65535  RVA 0x03F0A000
    internal void .ctor(System.IO.Stream stream);
    // 0x06000A3D  slot 7  RVA 0x03F0A978
    public virtual bool get_CanRead();
    // 0x06000A3E  slot 8  RVA 0x03F0AA3C
    public virtual bool get_CanSeek();
    // 0x06000A3F  slot 9  RVA 0x03F0AA84
    public virtual bool get_CanWrite();
    // 0x06000A40  slot 10  RVA 0x03F0AACC
    public virtual long get_Length();
    // 0x06000A41  slot 11  RVA 0x03F0AC28
    public virtual long get_Position();
    // 0x06000A42  slot 12  RVA 0x03F0AC88
    public virtual void set_Position(long value);
    // 0x06000A43  slot 28  RVA 0x03F0AD60
    public virtual long Seek(long offset, System.IO.SeekOrigin origin);
    // 0x06000A44  slot 30  RVA 0x03F0AEF4
    public virtual int Read(byte[] buffer, int offset, int count);
    // 0x06000A45  slot 32  RVA 0x03F0B130
    public virtual void Write(byte[] buffer, int offset, int count);
    // 0x06000A46  slot 31  RVA 0x03F0B36C
    public virtual int ReadByte();
    // 0x06000A47  slot 33  RVA 0x03F0B484
    public virtual void WriteByte(byte value);
    // 0x06000A48  slot 29  RVA 0x03F0B56C
    public virtual void SetLength(long value);
    // 0x06000A49  slot 20  RVA 0x03F0B604
    public virtual void Flush();
    // 0x06000A4A  slot 19  RVA 0x03F0B620
    protected virtual void Dispose(bool disposing);
    // 0x06000A4B  slot 65535  RVA 0x03F0ABA8
    private void ThrowIfStreamCannotSeek(string method);
    // 0x06000A4C  slot 65535  RVA 0x03F0B0B0
    private void ThrowIfStreamCannotRead(string method);
    // 0x06000A4D  slot 65535  RVA 0x03F0B2EC
    private void ThrowIfStreamCannotWrite(string method);
    // 0x06000A4E  slot 65535  RVA 0x03F0AB3C
    private void ThrowIfStreamClosed(string method);
    // 0x06000A4F  slot 65535  RVA 0x03F0A9C0
    private bool IsStreamClosed();
    // 0x17000170
    public T CanRead { get; set; }
    // 0x17000171
    public T CanSeek { get; set; }
    // 0x17000172
    public T CanWrite { get; set; }
    // 0x17000173
    public T Length { get; set; }
    // 0x17000174
    public T Position { get; set; }
  }
}

namespace System.Data.Common
{
  // token 0x020000B4
  internal sealed interface ADP
  {
    // 0x04000408
    System.Type s_stackOverflowType;
    // 0x04000409
    System.Type s_outOfMemoryType;
    // 0x0400040A
    System.Type s_threadAbortType;
    // 0x0400040B
    System.Type s_nullReferenceType;
    // 0x0400040C
    System.Type s_accessViolationType;
    // 0x0400040D
    System.Type s_securityType;
    // 0x0400040E
    bool IsWindowsNT;
    // 0x0400040F
    bool IsPlatformNT5;
    // 0x04000410
    string StrEmpty;
    // 0x04000411
    string[] AzureSqlServerEndpoints;
    // 0x04000412
    System.IntPtr PtrZero;
    // 0x04000413
    int PtrSize;
    // 0x06000A50  slot 65535  RVA 0x03FF5798
    private static void TraceException(string trace, System.Exception e);
    // 0x06000A51  slot 65535  RVA 0x03FF5848
    internal static void TraceExceptionAsReturnValue(System.Exception e);
    // 0x06000A52  slot 65535  RVA 0x03FF58C0
    internal static void TraceExceptionWithoutRethrow(System.Exception e);
    // 0x06000A53  slot 65535  RVA 0x03FF5938
    internal static System.ArgumentException Argument(string error);
    // 0x06000A54  slot 65535  RVA 0x03FF59CC
    internal static System.ArgumentOutOfRangeException ArgumentOutOfRange(string parameterName);
    // 0x06000A55  slot 65535  RVA 0x03FF5A60
    internal static System.ArgumentOutOfRangeException ArgumentOutOfRange(string message, string parameterName);
    // 0x06000A56  slot 65535  RVA 0x03FF5B04
    internal static System.InvalidOperationException InvalidOperation(string error);
    // 0x06000A57  slot 65535  RVA 0x03FF5B98
    internal static System.NotSupportedException NotSupported(string error);
    // 0x06000A58  slot 65535  RVA 0x03FF5C2C
    internal static bool IsCatchableExceptionType(System.Exception e);
    // 0x06000A59  slot 65535  RVA 0x03FF5E94
    internal static bool IsCatchableOrSecurityExceptionType(System.Exception e);
    // 0x06000A5A  slot 65535  RVA 0x03FF60BC
    internal static System.ArgumentOutOfRangeException InvalidEnumerationValue(System.Type type, int value);
    // 0x06000A5B  slot 65535  RVA 0x03FF61DC
    internal static System.Exception InvalidSeekOrigin(string parameterName);
    // 0x06000A5C  slot 65535  RVA 0x03FF6254
    internal static System.ArgumentOutOfRangeException InvalidAcceptRejectRule(System.Data.AcceptRejectRule value);
    // 0x06000A5D  slot 65535  RVA 0x03FF6310
    internal static System.ArgumentOutOfRangeException InvalidMissingSchemaAction(System.Data.MissingSchemaAction value);
    // 0x06000A5E  slot 65535  RVA 0x03FF63CC
    internal static System.ArgumentOutOfRangeException InvalidRule(System.Data.Rule value);
    // 0x06000A5F  slot 65535  RVA 0x03FF6488
    internal static System.Exception WrongType(System.Type got, System.Type expected);
    // 0x06000A60  slot 65535  RVA 0x03FF6558
    private static void .cctor();
  }
}

namespace System.Data.Common
{
  // token 0x020000B5
  internal sealed class BigIntegerStorage : System.Data.Common.DataStorage
  {
    // 0x04000414
    System.Numerics.BigInteger[] _values;
    // 0x06000A61  slot 65535  RVA 0x03FF8990
    internal void .ctor(System.Data.DataColumn column);
    // 0x06000A62  slot 4  RVA 0x03FF8B00
    public virtual object Aggregate(int[] records, System.Data.AggregateType kind);
    // 0x06000A63  slot 5  RVA 0x03FF8B38
    public virtual int Compare(int recordNo1, int recordNo2);
    // 0x06000A64  slot 6  RVA 0x03FF8C00
    public virtual int CompareValueTo(int recordNo, object value);
    // 0x06000A65  slot 65535  RVA 0x03FF78C8
    internal static System.Numerics.BigInteger ConvertToBigInteger(object value, System.IFormatProvider formatProvider);
    // 0x06000A66  slot 65535  RVA 0x03FF8D18
    internal static object ConvertFromBigInteger(System.Numerics.BigInteger value, System.Type type, System.IFormatProvider formatProvider);
    // 0x06000A67  slot 7  RVA 0x03FF95B4
    public virtual object ConvertValue(object value);
    // 0x06000A68  slot 8  RVA 0x03FF9658
    public virtual void Copy(int recordNo1, int recordNo2);
    // 0x06000A69  slot 9  RVA 0x03FF96C8
    public virtual object Get(int record);
    // 0x06000A6A  slot 12  RVA 0x03FF978C
    public virtual void Set(int record, object value);
    // 0x06000A6B  slot 13  RVA 0x03FF98D0
    public virtual void SetCapacity(int capacity);
    // 0x06000A6C  slot 14  RVA 0x03FF99A0
    public virtual object ConvertXmlToObject(string s);
    // 0x06000A6D  slot 16  RVA 0x03FF9A6C
    public virtual string ConvertObjectToXml(object value);
    // 0x06000A6E  slot 18  RVA 0x03FF9B4C
    protected virtual object GetEmptyStorage(int recordCount);
    // 0x06000A6F  slot 19  RVA 0x03FF9B98
    protected virtual void CopyValue(int record, object store, System.Collections.BitArray nullbits, int storeIndex);
    // 0x06000A70  slot 20  RVA 0x03FF9CB4
    protected virtual void SetStorage(object store, System.Collections.BitArray nullbits);
  }
}

namespace System.Data.Common
{
  // token 0x020000B6
  internal sealed class BooleanStorage : System.Data.Common.DataStorage
  {
    // 0x04000415
    bool[] _values;
    // 0x06000A71  slot 65535  RVA 0x04001AE4
    internal void .ctor(System.Data.DataColumn column);
    // 0x06000A72  slot 4  RVA 0x04001BF0
    public virtual object Aggregate(int[] records, System.Data.AggregateType kind);
    // 0x06000A73  slot 5  RVA 0x04001FF4
    public virtual int Compare(int recordNo1, int recordNo2);
    // 0x06000A74  slot 6  RVA 0x04002078
    public virtual int CompareValueTo(int recordNo, object value);
    // 0x06000A75  slot 7  RVA 0x04002190
    public virtual object ConvertValue(object value);
    // 0x06000A76  slot 8  RVA 0x040022F0
    public virtual void Copy(int recordNo1, int recordNo2);
    // 0x06000A77  slot 9  RVA 0x0400235C
    public virtual object Get(int record);
    // 0x06000A78  slot 12  RVA 0x04002408
    public virtual void Set(int record, object value);
    // 0x06000A79  slot 13  RVA 0x040025A0
    public virtual void SetCapacity(int capacity);
    // 0x06000A7A  slot 14  RVA 0x04002670
    public virtual object ConvertXmlToObject(string s);
    // 0x06000A7B  slot 16  RVA 0x0400270C
    public virtual string ConvertObjectToXml(object value);
    // 0x06000A7C  slot 18  RVA 0x040027B0
    protected virtual object GetEmptyStorage(int recordCount);
    // 0x06000A7D  slot 19  RVA 0x040027FC
    protected virtual void CopyValue(int record, object store, System.Collections.BitArray nullbits, int storeIndex);
    // 0x06000A7E  slot 20  RVA 0x04002908
    protected virtual void SetStorage(object store, System.Collections.BitArray nullbits);
  }
}

namespace System.Data.Common
{
  // token 0x020000B7
  internal sealed class ByteStorage : System.Data.Common.DataStorage
  {
    // 0x04000416
    byte[] _values;
    // 0x06000A7F  slot 65535  RVA 0x0400298C
    internal void .ctor(System.Data.DataColumn column);
    // 0x06000A80  slot 4  RVA 0x04002A98
    public virtual object Aggregate(int[] records, System.Data.AggregateType kind);
    // 0x06000A81  slot 5  RVA 0x0400331C
    public virtual int Compare(int recordNo1, int recordNo2);
    // 0x06000A82  slot 6  RVA 0x0400339C
    public virtual int CompareValueTo(int recordNo, object value);
    // 0x06000A83  slot 7  RVA 0x040034B4
    public virtual object ConvertValue(object value);
    // 0x06000A84  slot 8  RVA 0x04003610
    public virtual void Copy(int recordNo1, int recordNo2);
    // 0x06000A85  slot 9  RVA 0x0400367C
    public virtual object Get(int record);
    // 0x06000A86  slot 12  RVA 0x04003728
    public virtual void Set(int record, object value);
    // 0x06000A87  slot 13  RVA 0x040038BC
    public virtual void SetCapacity(int capacity);
    // 0x06000A88  slot 14  RVA 0x0400398C
    public virtual object ConvertXmlToObject(string s);
    // 0x06000A89  slot 16  RVA 0x04003A24
    public virtual string ConvertObjectToXml(object value);
    // 0x06000A8A  slot 18  RVA 0x04003AC8
    protected virtual object GetEmptyStorage(int recordCount);
    // 0x06000A8B  slot 19  RVA 0x04003B14
    protected virtual void CopyValue(int record, object store, System.Collections.BitArray nullbits, int storeIndex);
    // 0x06000A8C  slot 20  RVA 0x04003C20
    protected virtual void SetStorage(object store, System.Collections.BitArray nullbits);
  }
}

namespace System.Data.Common
{
  // token 0x020000B8
  internal sealed class CharStorage : System.Data.Common.DataStorage
  {
    // 0x04000417
    char[] _values;
    // 0x06000A8D  slot 65535  RVA 0x04003CA4
    internal void .ctor(System.Data.DataColumn column);
    // 0x06000A8E  slot 4  RVA 0x04003DB0
    public virtual object Aggregate(int[] records, System.Data.AggregateType kind);
    // 0x06000A8F  slot 5  RVA 0x040041A4
    public virtual int Compare(int recordNo1, int recordNo2);
    // 0x06000A90  slot 6  RVA 0x04004224
    public virtual int CompareValueTo(int recordNo, object value);
    // 0x06000A91  slot 7  RVA 0x0400433C
    public virtual object ConvertValue(object value);
    // 0x06000A92  slot 8  RVA 0x04004498
    public virtual void Copy(int recordNo1, int recordNo2);
    // 0x06000A93  slot 9  RVA 0x04004504
    public virtual object Get(int record);
    // 0x06000A94  slot 12  RVA 0x040045B0
    public virtual void Set(int record, object value);
    // 0x06000A95  slot 13  RVA 0x04004798
    public virtual void SetCapacity(int capacity);
    // 0x06000A96  slot 14  RVA 0x04004868
    public virtual object ConvertXmlToObject(string s);
    // 0x06000A97  slot 16  RVA 0x04004900
    public virtual string ConvertObjectToXml(object value);
    // 0x06000A98  slot 18  RVA 0x040049A4
    protected virtual object GetEmptyStorage(int recordCount);
    // 0x06000A99  slot 19  RVA 0x040049F0
    protected virtual void CopyValue(int record, object store, System.Collections.BitArray nullbits, int storeIndex);
    // 0x06000A9A  slot 20  RVA 0x04004AFC
    protected virtual void SetStorage(object store, System.Collections.BitArray nullbits);
  }
}

namespace System.Data.Common
{
  // token 0x020000B9
  internal sealed enum StorageType
  {
    // 0x04000418
    int value__;
    // 0x04000419
    System.Data.Common.StorageType Empty;
    // 0x0400041A
    System.Data.Common.StorageType Object;
    // 0x0400041B
    System.Data.Common.StorageType DBNull;
    // 0x0400041C
    System.Data.Common.StorageType Boolean;
    // 0x0400041D
    System.Data.Common.StorageType Char;
    // 0x0400041E
    System.Data.Common.StorageType SByte;
    // 0x0400041F
    System.Data.Common.StorageType Byte;
    // 0x04000420
    System.Data.Common.StorageType Int16;
    // 0x04000421
    System.Data.Common.StorageType UInt16;
    // 0x04000422
    System.Data.Common.StorageType Int32;
    // 0x04000423
    System.Data.Common.StorageType UInt32;
    // 0x04000424
    System.Data.Common.StorageType Int64;
    // 0x04000425
    System.Data.Common.StorageType UInt64;
    // 0x04000426
    System.Data.Common.StorageType Single;
    // 0x04000427
    System.Data.Common.StorageType Double;
    // 0x04000428
    System.Data.Common.StorageType Decimal;
    // 0x04000429
    System.Data.Common.StorageType DateTime;
    // 0x0400042A
    System.Data.Common.StorageType TimeSpan;
    // 0x0400042B
    System.Data.Common.StorageType String;
    // 0x0400042C
    System.Data.Common.StorageType Guid;
    // 0x0400042D
    System.Data.Common.StorageType ByteArray;
    // 0x0400042E
    System.Data.Common.StorageType CharArray;
    // 0x0400042F
    System.Data.Common.StorageType Type;
    // 0x04000430
    System.Data.Common.StorageType DateTimeOffset;
    // 0x04000431
    System.Data.Common.StorageType BigInteger;
    // 0x04000432
    System.Data.Common.StorageType Uri;
    // 0x04000433
    System.Data.Common.StorageType SqlBinary;
    // 0x04000434
    System.Data.Common.StorageType SqlBoolean;
    // 0x04000435
    System.Data.Common.StorageType SqlByte;
    // 0x04000436
    System.Data.Common.StorageType SqlBytes;
    // 0x04000437
    System.Data.Common.StorageType SqlChars;
    // 0x04000438
    System.Data.Common.StorageType SqlDateTime;
    // 0x04000439
    System.Data.Common.StorageType SqlDecimal;
    // 0x0400043A
    System.Data.Common.StorageType SqlDouble;
    // 0x0400043B
    System.Data.Common.StorageType SqlGuid;
    // 0x0400043C
    System.Data.Common.StorageType SqlInt16;
    // 0x0400043D
    System.Data.Common.StorageType SqlInt32;
    // 0x0400043E
    System.Data.Common.StorageType SqlInt64;
    // 0x0400043F
    System.Data.Common.StorageType SqlMoney;
    // 0x04000440
    System.Data.Common.StorageType SqlSingle;
    // 0x04000441
    System.Data.Common.StorageType SqlString;
  }
}

namespace System.Data.Common
{
  // token 0x020000BA
  internal interface DataStorage
  {
    // 0x04000442
    System.Type[] s_storageClassType;
    // 0x04000443
    System.Data.DataColumn _column;
    // 0x04000444
    System.Data.DataTable _table;
    // 0x04000445
    System.Type _dataType;
    // 0x04000446
    System.Data.Common.StorageType _storageTypeCode;
    // 0x04000447
    System.Collections.BitArray _dbNullBits;
    // 0x04000448
    object _defaultValue;
    // 0x04000449
    object _nullValue;
    // 0x0400044A
    bool _isCloneable;
    // 0x0400044B
    bool _isCustomDefinedType;
    // 0x0400044C
    bool _isStringType;
    // 0x0400044D
    bool _isValueType;
    // 0x0400044E
    System.Func<System.Type, System.Tuple<bool, bool, bool, bool>> s_inspectTypeForInterfaces;
    // 0x0400044F
    System.Collections.Concurrent.ConcurrentDictionary<System.Type, System.Tuple<bool, bool, bool, bool>> s_typeImplementsInterface;
    // 0x06000A9B  slot 65535  RVA 0x03799AA4
    protected void .ctor(System.Data.DataColumn column, System.Type type, object defaultValue, System.Data.Common.StorageType storageType);
    // 0x06000A9C  slot 65535  RVA 0x03799C70
    protected void .ctor(System.Data.DataColumn column, System.Type type, object defaultValue, object nullValue, System.Data.Common.StorageType storageType);
    // 0x06000A9D  slot 65535  RVA 0x03799B44
    protected void .ctor(System.Data.DataColumn column, System.Type type, object defaultValue, object nullValue, bool isICloneable, System.Data.Common.StorageType storageType);
    // 0x06000A9E  slot 65535  RVA 0x03799CE0
    internal System.Data.DataSetDateTime get_DateTimeMode();
    // 0x06000A9F  slot 65535  RVA 0x03799CFC
    internal System.IFormatProvider get_FormatProvider();
    // 0x06000AA0  slot 4  RVA 0x03799DB0
    public virtual object Aggregate(int[] recordNos, System.Data.AggregateType kind);
    // 0x06000AA1  slot 65535  RVA 0x03799DC4
    public object AggregateCount(int[] recordNos);
    // 0x06000AA2  slot 65535  RVA 0x03799E9C
    protected int CompareBits(int recordNo1, int recordNo2);
    // 0x06000AA3  slot 5  no body
    public virtual int Compare(int recordNo1, int recordNo2);
    // 0x06000AA4  slot 6  no body
    public virtual int CompareValueTo(int recordNo1, object value);
    // 0x06000AA5  slot 7  RVA 0x03799F08
    public virtual object ConvertValue(object value);
    // 0x06000AA6  slot 65535  RVA 0x03799F10
    protected void CopyBits(int srcRecordNo, int dstRecordNo);
    // 0x06000AA7  slot 8  no body
    public virtual void Copy(int recordNo1, int recordNo2);
    // 0x06000AA8  slot 9  no body
    public virtual object Get(int recordNo);
    // 0x06000AA9  slot 65535  RVA 0x03799F54
    protected object GetBits(int recordNo);
    // 0x06000AAA  slot 10  RVA 0x03799F98
    public virtual int GetStringLength(int record);
    // 0x06000AAB  slot 65535  RVA 0x03799FA0
    protected bool HasValue(int recordNo);
    // 0x06000AAC  slot 11  RVA 0x03799FCC
    public virtual bool IsNull(int recordNo);
    // 0x06000AAD  slot 12  no body
    public virtual void Set(int recordNo, object value);
    // 0x06000AAE  slot 65535  RVA 0x03799FE8
    protected void SetNullBit(int recordNo, bool flag);
    // 0x06000AAF  slot 13  RVA 0x0379A008
    public virtual void SetCapacity(int capacity);
    // 0x06000AB0  slot 14  no body
    public virtual object ConvertXmlToObject(string s);
    // 0x06000AB1  slot 15  RVA 0x0379A094
    public virtual object ConvertXmlToObject(System.Xml.XmlReader xmlReader, System.Xml.Serialization.XmlRootAttribute xmlAttrib);
    // 0x06000AB2  slot 16  no body
    public virtual string ConvertObjectToXml(object value);
    // 0x06000AB3  slot 17  RVA 0x0379A0E0
    public virtual void ConvertObjectToXml(object value, System.Xml.XmlWriter xmlWriter, System.Xml.Serialization.XmlRootAttribute xmlAttrib);
    // 0x06000AB4  slot 65535  RVA 0x0379A128
    public static System.Data.Common.DataStorage CreateStorage(System.Data.DataColumn column, System.Type dataType, System.Data.Common.StorageType typeCode);
    // 0x06000AB5  slot 65535  RVA 0x0379A8EC
    internal static System.Data.Common.StorageType GetStorageType(System.Type dataType);
    // 0x06000AB6  slot 65535  RVA 0x0379AA3C
    internal static System.Type GetTypeStorage(System.Data.Common.StorageType storageType);
    // 0x06000AB7  slot 65535  RVA 0x0379AACC
    internal static bool IsTypeCustomType(System.Type type);
    // 0x06000AB8  slot 65535  RVA 0x03799C7C
    internal static bool IsTypeCustomType(System.Data.Common.StorageType typeCode);
    // 0x06000AB9  slot 65535  RVA 0x0379AB4C
    internal static bool IsSqlType(System.Data.Common.StorageType storageType);
    // 0x06000ABA  slot 65535  RVA 0x0379AB58
    public static bool IsSqlType(System.Type dataType);
    // 0x06000ABB  slot 65535  RVA 0x03799C9C
    private static bool DetermineIfValueType(System.Data.Common.StorageType typeCode, System.Type dataType);
    // 0x06000ABC  slot 65535  RVA 0x0379AC7C
    internal static void ImplementsInterfaces(System.Data.Common.StorageType typeCode, System.Type dataType, bool sqlType, bool nullable, bool xmlSerializable, bool changeTracking, bool revertibleChangeTracking);
    // 0x06000ABD  slot 65535  RVA 0x0379ADE4
    private static System.Tuple<bool, bool, bool, bool> InspectTypeForInterfaces(System.Type dataType);
    // 0x06000ABE  slot 65535  RVA 0x0379AFA8
    internal static bool ImplementsINullableValue(System.Data.Common.StorageType typeCode, System.Type dataType);
    // 0x06000ABF  slot 65535  RVA 0x0379B094
    public static bool IsObjectNull(object value);
    // 0x06000AC0  slot 65535  RVA 0x0379B148
    public static bool IsObjectSqlNull(object value);
    // 0x06000AC1  slot 65535  RVA 0x0379B208
    internal object GetEmptyStorageInternal(int recordCount);
    // 0x06000AC2  slot 65535  RVA 0x0379B218
    internal void CopyValueInternal(int record, object store, System.Collections.BitArray nullbits, int storeIndex);
    // 0x06000AC3  slot 65535  RVA 0x0379B228
    internal void SetStorageInternal(object store, System.Collections.BitArray nullbits);
    // 0x06000AC4  slot 18  no body
    protected virtual object GetEmptyStorage(int recordCount);
    // 0x06000AC5  slot 19  no body
    protected virtual void CopyValue(int record, object store, System.Collections.BitArray nullbits, int storeIndex);
    // 0x06000AC6  slot 20  no body
    protected virtual void SetStorage(object store, System.Collections.BitArray nullbits);
    // 0x06000AC7  slot 65535  RVA 0x0379B238
    protected void SetNullStorage(System.Collections.BitArray nullbits);
    // 0x06000AC8  slot 65535  RVA 0x0379B240
    internal static System.Type GetType(string value);
    // 0x06000AC9  slot 65535  RVA 0x0379B398
    internal static string GetQualifiedName(System.Type type);
    // 0x06000ACA  slot 65535  RVA 0x0379B418
    private static void .cctor();
    // 0x17000175
    public T DateTimeMode { get; set; }
    // 0x17000176
    public T FormatProvider { get; set; }
  }
}

namespace System.Data.Common
{
  // token 0x020000BB
  internal sealed class DateTimeOffsetStorage : System.Data.Common.DataStorage
  {
    // 0x04000450
    System.DateTimeOffset s_defaultValue;
    // 0x04000451
    System.DateTimeOffset[] _values;
    // 0x06000ACB  slot 65535  RVA 0x03D4EC10
    internal void .ctor(System.Data.DataColumn column);
    // 0x06000ACC  slot 4  RVA 0x03D4ED58
    public virtual object Aggregate(int[] records, System.Data.AggregateType kind);
    // 0x06000ACD  slot 5  RVA 0x03D4F410
    public virtual int Compare(int recordNo1, int recordNo2);
    // 0x06000ACE  slot 6  RVA 0x03D4F5FC
    public virtual int CompareValueTo(int recordNo, object value);
    // 0x06000ACF  slot 7  RVA 0x03D4F7A8
    public virtual object ConvertValue(object value);
    // 0x06000AD0  slot 8  RVA 0x03D4F858
    public virtual void Copy(int recordNo1, int recordNo2);
    // 0x06000AD1  slot 9  RVA 0x03D4F8C8
    public virtual object Get(int record);
    // 0x06000AD2  slot 12  RVA 0x03D4F9FC
    public virtual void Set(int record, object value);
    // 0x06000AD3  slot 13  RVA 0x03D4FB24
    public virtual void SetCapacity(int capacity);
    // 0x06000AD4  slot 14  RVA 0x03D4FBF4
    public virtual object ConvertXmlToObject(string s);
    // 0x06000AD5  slot 16  RVA 0x03D4FC8C
    public virtual string ConvertObjectToXml(object value);
    // 0x06000AD6  slot 18  RVA 0x03D4FD34
    protected virtual object GetEmptyStorage(int recordCount);
    // 0x06000AD7  slot 19  RVA 0x03D4FD80
    protected virtual void CopyValue(int record, object store, System.Collections.BitArray nullbits, int storeIndex);
    // 0x06000AD8  slot 20  RVA 0x03D4FE9C
    protected virtual void SetStorage(object store, System.Collections.BitArray nullbits);
    // 0x06000AD9  slot 65535  RVA 0x03D4FF20
    private static void .cctor();
  }
}

namespace System.Data.Common
{
  // token 0x020000BC
  internal sealed class DateTimeStorage : System.Data.Common.DataStorage
  {
    // 0x04000452
    System.DateTime s_defaultValue;
    // 0x04000453
    System.DateTime[] _values;
    // 0x06000ADA  slot 65535  RVA 0x03D4FFA4
    internal void .ctor(System.Data.DataColumn column);
    // 0x06000ADB  slot 4  RVA 0x03D500EC
    public virtual object Aggregate(int[] records, System.Data.AggregateType kind);
    // 0x06000ADC  slot 5  RVA 0x03D50650
    public virtual int Compare(int recordNo1, int recordNo2);
    // 0x06000ADD  slot 6  RVA 0x03D50800
    public virtual int CompareValueTo(int recordNo, object value);
    // 0x06000ADE  slot 7  RVA 0x03D50990
    public virtual object ConvertValue(object value);
    // 0x06000ADF  slot 8  RVA 0x03D50AEC
    public virtual void Copy(int recordNo1, int recordNo2);
    // 0x06000AE0  slot 9  RVA 0x03D50B58
    public virtual object Get(int record);
    // 0x06000AE1  slot 12  RVA 0x03D50C70
    public virtual void Set(int record, object value);
    // 0x06000AE2  slot 13  RVA 0x03D51000
    public virtual void SetCapacity(int capacity);
    // 0x06000AE3  slot 14  RVA 0x03D510D0
    public virtual object ConvertXmlToObject(string s);
    // 0x06000AE4  slot 16  RVA 0x03D511A4
    public virtual string ConvertObjectToXml(object value);
    // 0x06000AE5  slot 18  RVA 0x03D512B8
    protected virtual object GetEmptyStorage(int recordCount);
    // 0x06000AE6  slot 19  RVA 0x03D51304
    protected virtual void CopyValue(int record, object store, System.Collections.BitArray nullbits, int storeIndex);
    // 0x06000AE7  slot 20  RVA 0x03D51454
    protected virtual void SetStorage(object store, System.Collections.BitArray nullbits);
    // 0x06000AE8  slot 65535  RVA 0x03D51644
    private static void .cctor();
  }
}

namespace System.Data.Common
{
  // token 0x020000BD
  internal sealed class DecimalStorage : System.Data.Common.DataStorage
  {
    // 0x04000454
    System.Decimal s_defaultValue;
    // 0x04000455
    System.Decimal[] _values;
    // 0x06000AE9  slot 65535  RVA 0x03D516C8
    internal void .ctor(System.Data.DataColumn column);
    // 0x06000AEA  slot 4  RVA 0x03D517F4
    public virtual object Aggregate(int[] records, System.Data.AggregateType kind);
    // 0x06000AEB  slot 5  RVA 0x03D52254
    public virtual int Compare(int recordNo1, int recordNo2);
    // 0x06000AEC  slot 6  RVA 0x03D52408
    public virtual int CompareValueTo(int recordNo, object value);
    // 0x06000AED  slot 7  RVA 0x03D52598
    public virtual object ConvertValue(object value);
    // 0x06000AEE  slot 8  RVA 0x03D526F4
    public virtual void Copy(int recordNo1, int recordNo2);
    // 0x06000AEF  slot 9  RVA 0x03D52764
    public virtual object Get(int record);
    // 0x06000AF0  slot 12  RVA 0x03D52818
    public virtual void Set(int record, object value);
    // 0x06000AF1  slot 13  RVA 0x03D529D0
    public virtual void SetCapacity(int capacity);
    // 0x06000AF2  slot 14  RVA 0x03D52AA0
    public virtual object ConvertXmlToObject(string s);
    // 0x06000AF3  slot 16  RVA 0x03D52B38
    public virtual string ConvertObjectToXml(object value);
    // 0x06000AF4  slot 18  RVA 0x03D52BE0
    protected virtual object GetEmptyStorage(int recordCount);
    // 0x06000AF5  slot 19  RVA 0x03D52C2C
    protected virtual void CopyValue(int record, object store, System.Collections.BitArray nullbits, int storeIndex);
    // 0x06000AF6  slot 20  RVA 0x03D52D48
    protected virtual void SetStorage(object store, System.Collections.BitArray nullbits);
  }
}

namespace System.Data.Common
{
  // token 0x020000BE
  internal sealed class DoubleStorage : System.Data.Common.DataStorage
  {
    // 0x04000456
    double[] _values;
    // 0x06000AF7  slot 65535  RVA 0x03D53228
    internal void .ctor(System.Data.DataColumn column);
    // 0x06000AF8  slot 4  RVA 0x03D53334
    public virtual object Aggregate(int[] records, System.Data.AggregateType kind);
    // 0x06000AF9  slot 5  RVA 0x03D53B14
    public virtual int Compare(int recordNo1, int recordNo2);
    // 0x06000AFA  slot 6  RVA 0x03D53B9C
    public virtual int CompareValueTo(int recordNo, object value);
    // 0x06000AFB  slot 7  RVA 0x03D53CB8
    public virtual object ConvertValue(object value);
    // 0x06000AFC  slot 8  RVA 0x03D53E10
    public virtual void Copy(int recordNo1, int recordNo2);
    // 0x06000AFD  slot 9  RVA 0x03D53E7C
    public virtual object Get(int record);
    // 0x06000AFE  slot 12  RVA 0x03D53F2C
    public virtual void Set(int record, object value);
    // 0x06000AFF  slot 13  RVA 0x03D540C0
    public virtual void SetCapacity(int capacity);
    // 0x06000B00  slot 14  RVA 0x03D54190
    public virtual object ConvertXmlToObject(string s);
    // 0x06000B01  slot 16  RVA 0x03D54224
    public virtual string ConvertObjectToXml(object value);
    // 0x06000B02  slot 18  RVA 0x03D542C8
    protected virtual object GetEmptyStorage(int recordCount);
    // 0x06000B03  slot 19  RVA 0x03D54314
    protected virtual void CopyValue(int record, object store, System.Collections.BitArray nullbits, int storeIndex);
    // 0x06000B04  slot 20  RVA 0x03D54420
    protected virtual void SetStorage(object store, System.Collections.BitArray nullbits);
  }
}

namespace System.Data.Common
{
  // token 0x020000BF
  internal sealed class Int16Storage : System.Data.Common.DataStorage
  {
    // 0x04000457
    short[] _values;
    // 0x06000B05  slot 65535  RVA 0x03EB4240
    internal void .ctor(System.Data.DataColumn column);
    // 0x06000B06  slot 4  RVA 0x03EB434C
    public virtual object Aggregate(int[] records, System.Data.AggregateType kind);
    // 0x06000B07  slot 5  RVA 0x03EB4C6C
    public virtual int Compare(int recordNo1, int recordNo2);
    // 0x06000B08  slot 6  RVA 0x03EB4CDC
    public virtual int CompareValueTo(int recordNo, object value);
    // 0x06000B09  slot 7  RVA 0x03EB4DE8
    public virtual object ConvertValue(object value);
    // 0x06000B0A  slot 8  RVA 0x03EB4F44
    public virtual void Copy(int recordNo1, int recordNo2);
    // 0x06000B0B  slot 9  RVA 0x03EB4FB0
    public virtual object Get(int record);
    // 0x06000B0C  slot 12  RVA 0x03EB505C
    public virtual void Set(int record, object value);
    // 0x06000B0D  slot 13  RVA 0x03EB51F0
    public virtual void SetCapacity(int capacity);
    // 0x06000B0E  slot 14  RVA 0x03EB52C0
    public virtual object ConvertXmlToObject(string s);
    // 0x06000B0F  slot 16  RVA 0x03EB5358
    public virtual string ConvertObjectToXml(object value);
    // 0x06000B10  slot 18  RVA 0x03EB53FC
    protected virtual object GetEmptyStorage(int recordCount);
    // 0x06000B11  slot 19  RVA 0x03EB5448
    protected virtual void CopyValue(int record, object store, System.Collections.BitArray nullbits, int storeIndex);
    // 0x06000B12  slot 20  RVA 0x03EB5554
    protected virtual void SetStorage(object store, System.Collections.BitArray nullbits);
  }
}

namespace System.Data.Common
{
  // token 0x020000C0
  internal sealed class Int32Storage : System.Data.Common.DataStorage
  {
    // 0x04000458
    int[] _values;
    // 0x06000B13  slot 65535  RVA 0x03EB55D8
    internal void .ctor(System.Data.DataColumn column);
    // 0x06000B14  slot 4  RVA 0x03EB56E4
    public virtual object Aggregate(int[] records, System.Data.AggregateType kind);
    // 0x06000B15  slot 5  RVA 0x03EB5FFC
    public virtual int Compare(int recordNo1, int recordNo2);
    // 0x06000B16  slot 6  RVA 0x03EB6078
    public virtual int CompareValueTo(int recordNo, object value);
    // 0x06000B17  slot 7  RVA 0x03EB6184
    public virtual object ConvertValue(object value);
    // 0x06000B18  slot 8  RVA 0x03EB62E0
    public virtual void Copy(int recordNo1, int recordNo2);
    // 0x06000B19  slot 9  RVA 0x03EB634C
    public virtual object Get(int record);
    // 0x06000B1A  slot 12  RVA 0x03EB63F8
    public virtual void Set(int record, object value);
    // 0x06000B1B  slot 13  RVA 0x03EB658C
    public virtual void SetCapacity(int capacity);
    // 0x06000B1C  slot 14  RVA 0x03EB665C
    public virtual object ConvertXmlToObject(string s);
    // 0x06000B1D  slot 16  RVA 0x03EB66F4
    public virtual string ConvertObjectToXml(object value);
    // 0x06000B1E  slot 18  RVA 0x03EB6798
    protected virtual object GetEmptyStorage(int recordCount);
    // 0x06000B1F  slot 19  RVA 0x03EB67E4
    protected virtual void CopyValue(int record, object store, System.Collections.BitArray nullbits, int storeIndex);
    // 0x06000B20  slot 20  RVA 0x03EB68F0
    protected virtual void SetStorage(object store, System.Collections.BitArray nullbits);
  }
}

namespace System.Data.Common
{
  // token 0x020000C1
  internal sealed class Int64Storage : System.Data.Common.DataStorage
  {
    // 0x04000459
    long[] _values;
    // 0x06000B21  slot 65535  RVA 0x03EB6974
    internal void .ctor(System.Data.DataColumn column);
    // 0x06000B22  slot 4  RVA 0x03EB6A80
    public virtual object Aggregate(int[] records, System.Data.AggregateType kind);
    // 0x06000B23  slot 5  RVA 0x03EB7374
    public virtual int Compare(int recordNo1, int recordNo2);
    // 0x06000B24  slot 6  RVA 0x03EB73F0
    public virtual int CompareValueTo(int recordNo, object value);
    // 0x06000B25  slot 7  RVA 0x03EB74FC
    public virtual object ConvertValue(object value);
    // 0x06000B26  slot 8  RVA 0x03EB7658
    public virtual void Copy(int recordNo1, int recordNo2);
    // 0x06000B27  slot 9  RVA 0x03EB76C4
    public virtual object Get(int record);
    // 0x06000B28  slot 12  RVA 0x03EB7770
    public virtual void Set(int record, object value);
    // 0x06000B29  slot 13  RVA 0x03EB7904
    public virtual void SetCapacity(int capacity);
    // 0x06000B2A  slot 14  RVA 0x03EB79D4
    public virtual object ConvertXmlToObject(string s);
    // 0x06000B2B  slot 16  RVA 0x03EB7A6C
    public virtual string ConvertObjectToXml(object value);
    // 0x06000B2C  slot 18  RVA 0x03EB7B10
    protected virtual object GetEmptyStorage(int recordCount);
    // 0x06000B2D  slot 19  RVA 0x03EB7B5C
    protected virtual void CopyValue(int record, object store, System.Collections.BitArray nullbits, int storeIndex);
    // 0x06000B2E  slot 20  RVA 0x03EB7C68
    protected virtual void SetStorage(object store, System.Collections.BitArray nullbits);
  }
}

  // token 0x020000C3
  private sealed enum Families
  {
    // 0x04000460
    int value__;
    // 0x04000461
    Families DATETIME;
    // 0x04000462
    Families NUMBER;
    // 0x04000463
    Families STRING;
    // 0x04000464
    Families BOOLEAN;
    // 0x04000465
    Families ARRAY;
  }

  // token 0x020000C4
  private class TempAssemblyComparer
  {
    // 0x04000466
    System.Collections.Generic.IEqualityComparer<System.Collections.Generic.KeyValuePair<System.Type, System.Xml.Serialization.XmlRootAttribute>> s_default;
    // 0x06000B46  slot 65535  RVA 0x04F013B0
    private void .ctor();
    // 0x06000B47  slot 4  RVA 0x04F013B8
    public virtual sealed bool Equals(System.Collections.Generic.KeyValuePair<System.Type, System.Xml.Serialization.XmlRootAttribute> x, System.Collections.Generic.KeyValuePair<System.Type, System.Xml.Serialization.XmlRootAttribute> y);
    // 0x06000B48  slot 5  RVA 0x04F0150C
    public virtual sealed int GetHashCode(System.Collections.Generic.KeyValuePair<System.Type, System.Xml.Serialization.XmlRootAttribute> obj);
    // 0x06000B49  slot 65535  RVA 0x04F015A0
    private static void .cctor();
  }

namespace System.Data.Common
{
  // token 0x020000C2
  internal sealed class ObjectStorage : System.Data.Common.DataStorage
  {
    // 0x0400045A
    object s_defaultValue;
    // 0x0400045B
    object[] _values;
    // 0x0400045C
    bool _implementsIXmlSerializable;
    // 0x0400045D
    object s_tempAssemblyCacheLock;
    // 0x0400045E
    System.Collections.Generic.Dictionary<System.Collections.Generic.KeyValuePair<System.Type, System.Xml.Serialization.XmlRootAttribute>, System.Xml.Serialization.XmlSerializer> s_tempAssemblyCache;
    // 0x0400045F
    System.Xml.Serialization.XmlSerializerFactory s_serializerFactory;
    // 0x06000B2F  slot 65535  RVA 0x03EBEA88
    internal void .ctor(System.Data.DataColumn column, System.Type type);
    // 0x06000B30  slot 4  RVA 0x03EBEC54
    public virtual object Aggregate(int[] records, System.Data.AggregateType kind);
    // 0x06000B31  slot 5  RVA 0x03EBEC8C
    public virtual int Compare(int recordNo1, int recordNo2);
    // 0x06000B32  slot 6  RVA 0x03EBF324
    public virtual int CompareValueTo(int recordNo1, object value);
    // 0x06000B33  slot 65535  RVA 0x03EBF51C
    private int CompareTo(object valueNo1, object valueNo2);
    // 0x06000B34  slot 65535  RVA 0x03EBEE60
    private int CompareWithFamilies(object valueNo1, object valueNo2);
    // 0x06000B35  slot 8  RVA 0x03EBF814
    public virtual void Copy(int recordNo1, int recordNo2);
    // 0x06000B36  slot 9  RVA 0x03EBF89C
    public virtual object Get(int recordNo);
    // 0x06000B37  slot 65535  RVA 0x03EBF70C
    private Families GetFamily(System.Type dataType);
    // 0x06000B38  slot 11  RVA 0x03EBF8E4
    public virtual bool IsNull(int record);
    // 0x06000B39  slot 12  RVA 0x03EBF928
    public virtual void Set(int recordNo, object value);
    // 0x06000B3A  slot 13  RVA 0x03EC0394
    public virtual void SetCapacity(int capacity);
    // 0x06000B3B  slot 14  RVA 0x03EC0458
    public virtual object ConvertXmlToObject(string s);
    // 0x06000B3C  slot 15  RVA 0x03EC0A10
    public virtual object ConvertXmlToObject(System.Xml.XmlReader xmlReader, System.Xml.Serialization.XmlRootAttribute xmlAttrib);
    // 0x06000B3D  slot 16  RVA 0x03EC177C
    public virtual string ConvertObjectToXml(object value);
    // 0x06000B3E  slot 17  RVA 0x03EC1DC8
    public virtual void ConvertObjectToXml(object value, System.Xml.XmlWriter xmlWriter, System.Xml.Serialization.XmlRootAttribute xmlAttrib);
    // 0x06000B3F  slot 18  RVA 0x03EC1F40
    protected virtual object GetEmptyStorage(int recordCount);
    // 0x06000B40  slot 19  RVA 0x03EC1F8C
    protected virtual void CopyValue(int record, object store, System.Collections.BitArray nullbits, int storeIndex);
    // 0x06000B41  slot 20  RVA 0x03EC21A0
    protected virtual void SetStorage(object store, System.Collections.BitArray nullbits);
    // 0x06000B42  slot 65535  RVA 0x03EC2348
    internal static void VerifyIDynamicMetaObjectProvider(System.Type type);
    // 0x06000B43  slot 65535  RVA 0x03EC0990
    internal static System.Xml.Serialization.XmlSerializer GetXmlSerializer(System.Type type);
    // 0x06000B44  slot 65535  RVA 0x03EC118C
    internal static System.Xml.Serialization.XmlSerializer GetXmlSerializer(System.Type type, System.Xml.Serialization.XmlRootAttribute attribute);
    // 0x06000B45  slot 65535  RVA 0x03EC24B0
    private static void .cctor();
  }
}

namespace System.Data.Common
{
  // token 0x020000C5
  internal sealed class SByteStorage : System.Data.Common.DataStorage
  {
    // 0x04000467
    sbyte[] _values;
    // 0x06000B4A  slot 65535  RVA 0x03BE19F8
    public void .ctor(System.Data.DataColumn column);
    // 0x06000B4B  slot 4  RVA 0x03BE1B04
    public virtual object Aggregate(int[] records, System.Data.AggregateType kind);
    // 0x06000B4C  slot 5  RVA 0x03BE23B4
    public virtual int Compare(int recordNo1, int recordNo2);
    // 0x06000B4D  slot 6  RVA 0x03BE247C
    public virtual int CompareValueTo(int recordNo, object value);
    // 0x06000B4E  slot 7  RVA 0x03BE2594
    public virtual object ConvertValue(object value);
    // 0x06000B4F  slot 8  RVA 0x03BE26F0
    public virtual void Copy(int recordNo1, int recordNo2);
    // 0x06000B50  slot 9  RVA 0x03BE275C
    public virtual object Get(int record);
    // 0x06000B51  slot 12  RVA 0x03BE281C
    public virtual void Set(int record, object value);
    // 0x06000B52  slot 13  RVA 0x03BE29B0
    public virtual void SetCapacity(int capacity);
    // 0x06000B53  slot 14  RVA 0x03BE2A80
    public virtual object ConvertXmlToObject(string s);
    // 0x06000B54  slot 16  RVA 0x03BE2B18
    public virtual string ConvertObjectToXml(object value);
    // 0x06000B55  slot 18  RVA 0x03BE2BBC
    protected virtual object GetEmptyStorage(int recordCount);
    // 0x06000B56  slot 19  RVA 0x03BE2C08
    protected virtual void CopyValue(int record, object store, System.Collections.BitArray nullbits, int storeIndex);
    // 0x06000B57  slot 20  RVA 0x03BE2D14
    protected virtual void SetStorage(object store, System.Collections.BitArray nullbits);
  }
}

namespace System.Data.Common
{
  // token 0x020000C6
  internal sealed interface SqlConvert
  {
    // 0x06000B58  slot 65535  RVA 0x03BEBC84
    public static System.Data.SqlTypes.SqlByte ConvertToSqlByte(object value);
    // 0x06000B59  slot 65535  RVA 0x03BEF59C
    public static System.Data.SqlTypes.SqlInt16 ConvertToSqlInt16(object value);
    // 0x06000B5A  slot 65535  RVA 0x03BEF8A0
    public static System.Data.SqlTypes.SqlInt32 ConvertToSqlInt32(object value);
    // 0x06000B5B  slot 65535  RVA 0x03BEFCE0
    public static System.Data.SqlTypes.SqlInt64 ConvertToSqlInt64(object value);
    // 0x06000B5C  slot 65535  RVA 0x03BF0260
    public static System.Data.SqlTypes.SqlDouble ConvertToSqlDouble(object value);
    // 0x06000B5D  slot 65535  RVA 0x03BF0A6C
    public static System.Data.SqlTypes.SqlDecimal ConvertToSqlDecimal(object value);
    // 0x06000B5E  slot 65535  RVA 0x03BF159C
    public static System.Data.SqlTypes.SqlSingle ConvertToSqlSingle(object value);
    // 0x06000B5F  slot 65535  RVA 0x03BF1D18
    public static System.Data.SqlTypes.SqlMoney ConvertToSqlMoney(object value);
    // 0x06000B60  slot 65535  RVA 0x03BF23D4
    public static System.Data.SqlTypes.SqlDateTime ConvertToSqlDateTime(object value);
    // 0x06000B61  slot 65535  RVA 0x03BE8ED8
    public static System.Data.SqlTypes.SqlBoolean ConvertToSqlBoolean(object value);
    // 0x06000B62  slot 65535  RVA 0x03BF2658
    public static System.Data.SqlTypes.SqlGuid ConvertToSqlGuid(object value);
    // 0x06000B63  slot 65535  RVA 0x03BE70E4
    public static System.Data.SqlTypes.SqlBinary ConvertToSqlBinary(object value);
    // 0x06000B64  slot 65535  RVA 0x03BF2884
    public static System.Data.SqlTypes.SqlString ConvertToSqlString(object value);
    // 0x06000B65  slot 65535  RVA 0x03BF2ABC
    public static System.Data.SqlTypes.SqlChars ConvertToSqlChars(object value);
    // 0x06000B66  slot 65535  RVA 0x03BF2C40
    public static System.Data.SqlTypes.SqlBytes ConvertToSqlBytes(object value);
    // 0x06000B67  slot 65535  RVA 0x03BF2DC4
    public static System.DateTimeOffset ConvertStringToDateTimeOffset(string value, System.IFormatProvider formatProvider);
    // 0x06000B68  slot 65535  RVA 0x03BF2E38
    public static object ChangeTypeForDefaultValue(object value, System.Type type, System.IFormatProvider formatProvider);
    // 0x06000B69  slot 65535  RVA 0x03BF3034
    public static object ChangeType2(object value, System.Data.Common.StorageType stype, System.Type type, System.IFormatProvider formatProvider);
    // 0x06000B6A  slot 65535  RVA 0x03BF4648
    public static object ChangeTypeForXML(object value, System.Type type);
  }
}

namespace System.Data.Common
{
  // token 0x020000C7
  internal sealed class SqlBinaryStorage : System.Data.Common.DataStorage
  {
    // 0x04000468
    System.Data.SqlTypes.SqlBinary[] _values;
    // 0x06000B6B  slot 65535  RVA 0x03BE6B88
    public void .ctor(System.Data.DataColumn column);
    // 0x06000B6C  slot 4  RVA 0x03BE6CE4
    public virtual object Aggregate(int[] records, System.Data.AggregateType kind);
    // 0x06000B6D  slot 5  RVA 0x03BE6F6C
    public virtual int Compare(int recordNo1, int recordNo2);
    // 0x06000B6E  slot 6  RVA 0x03BE6FB8
    public virtual int CompareValueTo(int recordNo, object value);
    // 0x06000B6F  slot 7  RVA 0x03BE706C
    public virtual object ConvertValue(object value);
    // 0x06000B70  slot 8  RVA 0x03BE7318
    public virtual void Copy(int recordNo1, int recordNo2);
    // 0x06000B71  slot 9  RVA 0x03BE7360
    public virtual object Get(int record);
    // 0x06000B72  slot 11  RVA 0x03BE73EC
    public virtual bool IsNull(int record);
    // 0x06000B73  slot 12  RVA 0x03BE7430
    public virtual void Set(int record, object value);
    // 0x06000B74  slot 13  RVA 0x03BE7480
    public virtual void SetCapacity(int capacity);
    // 0x06000B75  slot 14  RVA 0x03BE7544
    public virtual object ConvertXmlToObject(string s);
    // 0x06000B76  slot 16  RVA 0x03BE77F8
    public virtual string ConvertObjectToXml(object value);
    // 0x06000B77  slot 18  RVA 0x03BE7A68
    protected virtual object GetEmptyStorage(int recordCount);
    // 0x06000B78  slot 19  RVA 0x03BE7AB4
    protected virtual void CopyValue(int record, object store, System.Collections.BitArray nullbits, int storeIndex);
    // 0x06000B79  slot 20  RVA 0x03BE7BC0
    protected virtual void SetStorage(object store, System.Collections.BitArray nullbits);
  }
}

namespace System.Data.Common
{
  // token 0x020000C8
  internal sealed class SqlByteStorage : System.Data.Common.DataStorage
  {
    // 0x04000469
    System.Data.SqlTypes.SqlByte[] _values;
    // 0x06000B7A  slot 65535  RVA 0x03BEAB00
    public void .ctor(System.Data.DataColumn column);
    // 0x06000B7B  slot 4  RVA 0x03BEAC54
    public virtual object Aggregate(int[] records, System.Data.AggregateType kind);
    // 0x06000B7C  slot 5  RVA 0x03BEBB0C
    public virtual int Compare(int recordNo1, int recordNo2);
    // 0x06000B7D  slot 6  RVA 0x03BEBB58
    public virtual int CompareValueTo(int recordNo, object value);
    // 0x06000B7E  slot 7  RVA 0x03BEBC0C
    public virtual object ConvertValue(object value);
    // 0x06000B7F  slot 8  RVA 0x03BEBEB0
    public virtual void Copy(int recordNo1, int recordNo2);
    // 0x06000B80  slot 9  RVA 0x03BEBEF8
    public virtual object Get(int record);
    // 0x06000B81  slot 11  RVA 0x03BEBF84
    public virtual bool IsNull(int record);
    // 0x06000B82  slot 12  RVA 0x03BEBFC8
    public virtual void Set(int record, object value);
    // 0x06000B83  slot 13  RVA 0x03BEC018
    public virtual void SetCapacity(int capacity);
    // 0x06000B84  slot 14  RVA 0x03BEC0DC
    public virtual object ConvertXmlToObject(string s);
    // 0x06000B85  slot 16  RVA 0x03BEC390
    public virtual string ConvertObjectToXml(object value);
    // 0x06000B86  slot 18  RVA 0x03BEC600
    protected virtual object GetEmptyStorage(int recordCount);
    // 0x06000B87  slot 19  RVA 0x03BEC64C
    protected virtual void CopyValue(int record, object store, System.Collections.BitArray nullbits, int storeIndex);
    // 0x06000B88  slot 20  RVA 0x03BEC758
    protected virtual void SetStorage(object store, System.Collections.BitArray nullbits);
  }
}

namespace System.Data.Common
{
  // token 0x020000C9
  internal sealed class SqlBytesStorage : System.Data.Common.DataStorage
  {
    // 0x0400046A
    System.Data.SqlTypes.SqlBytes[] _values;
    // 0x06000B89  slot 65535  RVA 0x03BED170
    public void .ctor(System.Data.DataColumn column);
    // 0x06000B8A  slot 4  RVA 0x03BED264
    public virtual object Aggregate(int[] records, System.Data.AggregateType kind);
    // 0x06000B8B  slot 5  RVA 0x03BED4BC
    public virtual int Compare(int recordNo1, int recordNo2);
    // 0x06000B8C  slot 6  RVA 0x03BED4C4
    public virtual int CompareValueTo(int recordNo, object value);
    // 0x06000B8D  slot 8  RVA 0x03BED4CC
    public virtual void Copy(int recordNo1, int recordNo2);
    // 0x06000B8E  slot 9  RVA 0x03BED554
    public virtual object Get(int record);
    // 0x06000B8F  slot 11  RVA 0x03BED590
    public virtual bool IsNull(int record);
    // 0x06000B90  slot 12  RVA 0x03BED5DC
    public virtual void Set(int record, object value);
    // 0x06000B91  slot 13  RVA 0x03BED724
    public virtual void SetCapacity(int capacity);
    // 0x06000B92  slot 14  RVA 0x03BED7E8
    public virtual object ConvertXmlToObject(string s);
    // 0x06000B93  slot 16  RVA 0x03BEDABC
    public virtual string ConvertObjectToXml(object value);
    // 0x06000B94  slot 18  RVA 0x03BEDD2C
    protected virtual object GetEmptyStorage(int recordCount);
    // 0x06000B95  slot 19  RVA 0x03BEDD78
    protected virtual void CopyValue(int record, object store, System.Collections.BitArray nullbits, int storeIndex);
    // 0x06000B96  slot 20  RVA 0x03BEDEBC
    protected virtual void SetStorage(object store, System.Collections.BitArray nullbits);
  }
}

namespace System.Data.Common
{
  // token 0x020000CA
  internal sealed class SqlCharsStorage : System.Data.Common.DataStorage
  {
    // 0x0400046B
    System.Data.SqlTypes.SqlChars[] _values;
    // 0x06000B97  slot 65535  RVA 0x03BEE7C8
    public void .ctor(System.Data.DataColumn column);
    // 0x06000B98  slot 4  RVA 0x03BEE8BC
    public virtual object Aggregate(int[] records, System.Data.AggregateType kind);
    // 0x06000B99  slot 5  RVA 0x03BEEB14
    public virtual int Compare(int recordNo1, int recordNo2);
    // 0x06000B9A  slot 6  RVA 0x03BEEB1C
    public virtual int CompareValueTo(int recordNo, object value);
    // 0x06000B9B  slot 8  RVA 0x03BEEB24
    public virtual void Copy(int recordNo1, int recordNo2);
    // 0x06000B9C  slot 9  RVA 0x03BEEBAC
    public virtual object Get(int record);
    // 0x06000B9D  slot 11  RVA 0x03BEEBE8
    public virtual bool IsNull(int record);
    // 0x06000B9E  slot 12  RVA 0x03BEEC34
    public virtual void Set(int record, object value);
    // 0x06000B9F  slot 13  RVA 0x03BEED7C
    public virtual void SetCapacity(int capacity);
    // 0x06000BA0  slot 14  RVA 0x03BEEE40
    public virtual object ConvertXmlToObject(string s);
    // 0x06000BA1  slot 16  RVA 0x03BEF120
    public virtual string ConvertObjectToXml(object value);
    // 0x06000BA2  slot 18  RVA 0x03BEF390
    protected virtual object GetEmptyStorage(int recordCount);
    // 0x06000BA3  slot 19  RVA 0x03BEF3DC
    protected virtual void CopyValue(int record, object store, System.Collections.BitArray nullbits, int storeIndex);
    // 0x06000BA4  slot 20  RVA 0x03BEF520
    protected virtual void SetStorage(object store, System.Collections.BitArray nullbits);
  }
}

namespace System.Data.Common
{
  // token 0x020000CB
  internal sealed class SqlDateTimeStorage : System.Data.Common.DataStorage
  {
    // 0x0400046C
    System.Data.SqlTypes.SqlDateTime[] _values;
    // 0x06000BA5  slot 65535  RVA 0x03BF84B4
    public void .ctor(System.Data.DataColumn column);
    // 0x06000BA6  slot 4  RVA 0x03BF8620
    public virtual object Aggregate(int[] records, System.Data.AggregateType kind);
    // 0x06000BA7  slot 5  RVA 0x03BF8C70
    public virtual int Compare(int recordNo1, int recordNo2);
    // 0x06000BA8  slot 6  RVA 0x03BF8CD0
    public virtual int CompareValueTo(int recordNo, object value);
    // 0x06000BA9  slot 7  RVA 0x03BF8D8C
    public virtual object ConvertValue(object value);
    // 0x06000BAA  slot 8  RVA 0x03BF8E10
    public virtual void Copy(int recordNo1, int recordNo2);
    // 0x06000BAB  slot 9  RVA 0x03BF8E74
    public virtual object Get(int record);
    // 0x06000BAC  slot 11  RVA 0x03BF8F18
    public virtual bool IsNull(int record);
    // 0x06000BAD  slot 12  RVA 0x03BF8F60
    public virtual void Set(int record, object value);
    // 0x06000BAE  slot 13  RVA 0x03BF8FBC
    public virtual void SetCapacity(int capacity);
    // 0x06000BAF  slot 14  RVA 0x03BF9080
    public virtual object ConvertXmlToObject(string s);
    // 0x06000BB0  slot 16  RVA 0x03BF9340
    public virtual string ConvertObjectToXml(object value);
    // 0x06000BB1  slot 18  RVA 0x03BF95B0
    protected virtual object GetEmptyStorage(int recordCount);
    // 0x06000BB2  slot 19  RVA 0x03BF95FC
    protected virtual void CopyValue(int record, object store, System.Collections.BitArray nullbits, int storeIndex);
    // 0x06000BB3  slot 20  RVA 0x03BF9728
    protected virtual void SetStorage(object store, System.Collections.BitArray nullbits);
  }
}

namespace System.Data.Common
{
  // token 0x020000CC
  internal sealed class SqlDecimalStorage : System.Data.Common.DataStorage
  {
    // 0x0400046D
    System.Data.SqlTypes.SqlDecimal[] _values;
    // 0x06000BB4  slot 65535  RVA 0x03EEF838
    public void .ctor(System.Data.DataColumn column);
    // 0x06000BB5  slot 4  RVA 0x03EEF9A4
    public virtual object Aggregate(int[] records, System.Data.AggregateType kind);
    // 0x06000BB6  slot 5  RVA 0x03EF1078
    public virtual int Compare(int recordNo1, int recordNo2);
    // 0x06000BB7  slot 6  RVA 0x03EF10FC
    public virtual int CompareValueTo(int recordNo, object value);
    // 0x06000BB8  slot 7  RVA 0x03EF11D4
    public virtual object ConvertValue(object value);
    // 0x06000BB9  slot 8  RVA 0x03EF1274
    public virtual void Copy(int recordNo1, int recordNo2);
    // 0x06000BBA  slot 9  RVA 0x03EF12E8
    public virtual object Get(int record);
    // 0x06000BBB  slot 11  RVA 0x03EF1388
    public virtual bool IsNull(int record);
    // 0x06000BBC  slot 12  RVA 0x03EF13CC
    public virtual void Set(int record, object value);
    // 0x06000BBD  slot 13  RVA 0x03EF145C
    public virtual void SetCapacity(int capacity);
    // 0x06000BBE  slot 14  RVA 0x03EF1520
    public virtual object ConvertXmlToObject(string s);
    // 0x06000BBF  slot 16  RVA 0x03EF17E0
    public virtual string ConvertObjectToXml(object value);
    // 0x06000BC0  slot 18  RVA 0x03EF1A50
    protected virtual object GetEmptyStorage(int recordCount);
    // 0x06000BC1  slot 19  RVA 0x03EF1A9C
    protected virtual void CopyValue(int record, object store, System.Collections.BitArray nullbits, int storeIndex);
    // 0x06000BC2  slot 20  RVA 0x03EF1BE4
    protected virtual void SetStorage(object store, System.Collections.BitArray nullbits);
  }
}

namespace System.Data.Common
{
  // token 0x020000CD
  internal sealed class SqlDoubleStorage : System.Data.Common.DataStorage
  {
    // 0x0400046E
    System.Data.SqlTypes.SqlDouble[] _values;
    // 0x06000BC3  slot 65535  RVA 0x03EF301C
    public void .ctor(System.Data.DataColumn column);
    // 0x06000BC4  slot 4  RVA 0x03EF3178
    public virtual object Aggregate(int[] records, System.Data.AggregateType kind);
    // 0x06000BC5  slot 5  RVA 0x03EF3F4C
    public virtual int Compare(int recordNo1, int recordNo2);
    // 0x06000BC6  slot 6  RVA 0x03EF3FA0
    public virtual int CompareValueTo(int recordNo, object value);
    // 0x06000BC7  slot 7  RVA 0x03EF4054
    public virtual object ConvertValue(object value);
    // 0x06000BC8  slot 8  RVA 0x03EF40D8
    public virtual void Copy(int recordNo1, int recordNo2);
    // 0x06000BC9  slot 9  RVA 0x03EF4124
    public virtual object Get(int record);
    // 0x06000BCA  slot 11  RVA 0x03EF41BC
    public virtual bool IsNull(int record);
    // 0x06000BCB  slot 12  RVA 0x03EF4200
    public virtual void Set(int record, object value);
    // 0x06000BCC  slot 13  RVA 0x03EF4258
    public virtual void SetCapacity(int capacity);
    // 0x06000BCD  slot 14  RVA 0x03EF431C
    public virtual object ConvertXmlToObject(string s);
    // 0x06000BCE  slot 16  RVA 0x03EF45D0
    public virtual string ConvertObjectToXml(object value);
    // 0x06000BCF  slot 18  RVA 0x03EF4840
    protected virtual object GetEmptyStorage(int recordCount);
    // 0x06000BD0  slot 19  RVA 0x03EF488C
    protected virtual void CopyValue(int record, object store, System.Collections.BitArray nullbits, int storeIndex);
    // 0x06000BD1  slot 20  RVA 0x03EF49A8
    protected virtual void SetStorage(object store, System.Collections.BitArray nullbits);
  }
}

namespace System.Data.Common
{
  // token 0x020000CE
  internal sealed class SqlGuidStorage : System.Data.Common.DataStorage
  {
    // 0x0400046F
    System.Data.SqlTypes.SqlGuid[] _values;
    // 0x06000BD2  slot 65535  RVA 0x03EF5618
    public void .ctor(System.Data.DataColumn column);
    // 0x06000BD3  slot 4  RVA 0x03EF5774
    public virtual object Aggregate(int[] records, System.Data.AggregateType kind);
    // 0x06000BD4  slot 5  RVA 0x03EF59FC
    public virtual int Compare(int recordNo1, int recordNo2);
    // 0x06000BD5  slot 6  RVA 0x03EF5A48
    public virtual int CompareValueTo(int recordNo, object value);
    // 0x06000BD6  slot 7  RVA 0x03EF5AFC
    public virtual object ConvertValue(object value);
    // 0x06000BD7  slot 8  RVA 0x03EF5B78
    public virtual void Copy(int recordNo1, int recordNo2);
    // 0x06000BD8  slot 9  RVA 0x03EF5BC0
    public virtual object Get(int record);
    // 0x06000BD9  slot 11  RVA 0x03EF5C4C
    public virtual bool IsNull(int record);
    // 0x06000BDA  slot 12  RVA 0x03EF5C90
    public virtual void Set(int record, object value);
    // 0x06000BDB  slot 13  RVA 0x03EF5CE4
    public virtual void SetCapacity(int capacity);
    // 0x06000BDC  slot 14  RVA 0x03EF5DA8
    public virtual object ConvertXmlToObject(string s);
    // 0x06000BDD  slot 16  RVA 0x03EF605C
    public virtual string ConvertObjectToXml(object value);
    // 0x06000BDE  slot 18  RVA 0x03EF62CC
    protected virtual object GetEmptyStorage(int recordCount);
    // 0x06000BDF  slot 19  RVA 0x03EF6318
    protected virtual void CopyValue(int record, object store, System.Collections.BitArray nullbits, int storeIndex);
    // 0x06000BE0  slot 20  RVA 0x03EF6424
    protected virtual void SetStorage(object store, System.Collections.BitArray nullbits);
  }
}

namespace System.Data.Common
{
  // token 0x020000CF
  internal sealed class SqlInt16Storage : System.Data.Common.DataStorage
  {
    // 0x04000470
    System.Data.SqlTypes.SqlInt16[] _values;
    // 0x06000BE1  slot 65535  RVA 0x03EF7714
    public void .ctor(System.Data.DataColumn column);
    // 0x06000BE2  slot 4  RVA 0x03EF7868
    public virtual object Aggregate(int[] records, System.Data.AggregateType kind);
    // 0x06000BE3  slot 5  RVA 0x03EF8A08
    public virtual int Compare(int recordNo1, int recordNo2);
    // 0x06000BE4  slot 6  RVA 0x03EF8A54
    public virtual int CompareValueTo(int recordNo, object value);
    // 0x06000BE5  slot 7  RVA 0x03EF8B08
    public virtual object ConvertValue(object value);
    // 0x06000BE6  slot 8  RVA 0x03EF8B84
    public virtual void Copy(int recordNo1, int recordNo2);
    // 0x06000BE7  slot 9  RVA 0x03EF8BCC
    public virtual object Get(int record);
    // 0x06000BE8  slot 11  RVA 0x03EF8C58
    public virtual bool IsNull(int record);
    // 0x06000BE9  slot 12  RVA 0x03EF8C9C
    public virtual void Set(int record, object value);
    // 0x06000BEA  slot 13  RVA 0x03EF8CF0
    public virtual void SetCapacity(int capacity);
    // 0x06000BEB  slot 14  RVA 0x03EF8DB4
    public virtual object ConvertXmlToObject(string s);
    // 0x06000BEC  slot 16  RVA 0x03EF9068
    public virtual string ConvertObjectToXml(object value);
    // 0x06000BED  slot 18  RVA 0x03EF92D8
    protected virtual object GetEmptyStorage(int recordCount);
    // 0x06000BEE  slot 19  RVA 0x03EF9324
    protected virtual void CopyValue(int record, object store, System.Collections.BitArray nullbits, int storeIndex);
    // 0x06000BEF  slot 20  RVA 0x03EF9430
    protected virtual void SetStorage(object store, System.Collections.BitArray nullbits);
  }
}

namespace System.Data.Common
{
  // token 0x020000D0
  internal sealed class SqlInt32Storage : System.Data.Common.DataStorage
  {
    // 0x04000471
    System.Data.SqlTypes.SqlInt32[] _values;
    // 0x06000BF0  slot 65535  RVA 0x03EFA884
    public void .ctor(System.Data.DataColumn column);
    // 0x06000BF1  slot 4  RVA 0x03EFA9E0
    public virtual object Aggregate(int[] records, System.Data.AggregateType kind);
    // 0x06000BF2  slot 5  RVA 0x03EFB8C0
    public virtual int Compare(int recordNo1, int recordNo2);
    // 0x06000BF3  slot 6  RVA 0x03EFB90C
    public virtual int CompareValueTo(int recordNo, object value);
    // 0x06000BF4  slot 7  RVA 0x03EFB9C0
    public virtual object ConvertValue(object value);
    // 0x06000BF5  slot 8  RVA 0x03EFBA3C
    public virtual void Copy(int recordNo1, int recordNo2);
    // 0x06000BF6  slot 9  RVA 0x03EFBA84
    public virtual object Get(int record);
    // 0x06000BF7  slot 11  RVA 0x03EFBB10
    public virtual bool IsNull(int record);
    // 0x06000BF8  slot 12  RVA 0x03EFBB54
    public virtual void Set(int record, object value);
    // 0x06000BF9  slot 13  RVA 0x03EFBBA8
    public virtual void SetCapacity(int capacity);
    // 0x06000BFA  slot 14  RVA 0x03EFBC6C
    public virtual object ConvertXmlToObject(string s);
    // 0x06000BFB  slot 16  RVA 0x03EFBF20
    public virtual string ConvertObjectToXml(object value);
    // 0x06000BFC  slot 18  RVA 0x03EFC190
    protected virtual object GetEmptyStorage(int recordCount);
    // 0x06000BFD  slot 19  RVA 0x03EFC1DC
    protected virtual void CopyValue(int record, object store, System.Collections.BitArray nullbits, int storeIndex);
    // 0x06000BFE  slot 20  RVA 0x03EFC2E8
    protected virtual void SetStorage(object store, System.Collections.BitArray nullbits);
  }
}

namespace System.Data.Common
{
  // token 0x020000D1
  internal sealed class SqlInt64Storage : System.Data.Common.DataStorage
  {
    // 0x04000472
    System.Data.SqlTypes.SqlInt64[] _values;
    // 0x06000BFF  slot 65535  RVA 0x03EFD6C8
    public void .ctor(System.Data.DataColumn column);
    // 0x06000C00  slot 4  RVA 0x03EFD824
    public virtual object Aggregate(int[] records, System.Data.AggregateType kind);
    // 0x06000C01  slot 5  RVA 0x03EFE74C
    public virtual int Compare(int recordNo1, int recordNo2);
    // 0x06000C02  slot 6  RVA 0x03EFE7A0
    public virtual int CompareValueTo(int recordNo, object value);
    // 0x06000C03  slot 7  RVA 0x03EFE854
    public virtual object ConvertValue(object value);
    // 0x06000C04  slot 8  RVA 0x03EFE8D8
    public virtual void Copy(int recordNo1, int recordNo2);
    // 0x06000C05  slot 9  RVA 0x03EFE924
    public virtual object Get(int record);
    // 0x06000C06  slot 11  RVA 0x03EFE9BC
    public virtual bool IsNull(int record);
    // 0x06000C07  slot 12  RVA 0x03EFEA00
    public virtual void Set(int record, object value);
    // 0x06000C08  slot 13  RVA 0x03EFEA58
    public virtual void SetCapacity(int capacity);
    // 0x06000C09  slot 14  RVA 0x03EFEB1C
    public virtual object ConvertXmlToObject(string s);
    // 0x06000C0A  slot 16  RVA 0x03EFEDD0
    public virtual string ConvertObjectToXml(object value);
    // 0x06000C0B  slot 18  RVA 0x03EFF040
    protected virtual object GetEmptyStorage(int recordCount);
    // 0x06000C0C  slot 19  RVA 0x03EFF08C
    protected virtual void CopyValue(int record, object store, System.Collections.BitArray nullbits, int storeIndex);
    // 0x06000C0D  slot 20  RVA 0x03EFF1A8
    protected virtual void SetStorage(object store, System.Collections.BitArray nullbits);
  }
}

namespace System.Data.Common
{
  // token 0x020000D2
  internal sealed class SqlMoneyStorage : System.Data.Common.DataStorage
  {
    // 0x04000473
    System.Data.SqlTypes.SqlMoney[] _values;
    // 0x06000C0E  slot 65535  RVA 0x03F00CF8
    public void .ctor(System.Data.DataColumn column);
    // 0x06000C0F  slot 4  RVA 0x03F00E54
    public virtual object Aggregate(int[] records, System.Data.AggregateType kind);
    // 0x06000C10  slot 5  RVA 0x03F01DF0
    public virtual int Compare(int recordNo1, int recordNo2);
    // 0x06000C11  slot 6  RVA 0x03F01E44
    public virtual int CompareValueTo(int recordNo, object value);
    // 0x06000C12  slot 7  RVA 0x03F01EF8
    public virtual object ConvertValue(object value);
    // 0x06000C13  slot 8  RVA 0x03F01F7C
    public virtual void Copy(int recordNo1, int recordNo2);
    // 0x06000C14  slot 9  RVA 0x03F01FC8
    public virtual object Get(int record);
    // 0x06000C15  slot 11  RVA 0x03F02060
    public virtual bool IsNull(int record);
    // 0x06000C16  slot 12  RVA 0x03F020A4
    public virtual void Set(int record, object value);
    // 0x06000C17  slot 13  RVA 0x03F020FC
    public virtual void SetCapacity(int capacity);
    // 0x06000C18  slot 14  RVA 0x03F021C0
    public virtual object ConvertXmlToObject(string s);
    // 0x06000C19  slot 16  RVA 0x03F02474
    public virtual string ConvertObjectToXml(object value);
    // 0x06000C1A  slot 18  RVA 0x03F026E4
    protected virtual object GetEmptyStorage(int recordCount);
    // 0x06000C1B  slot 19  RVA 0x03F02730
    protected virtual void CopyValue(int record, object store, System.Collections.BitArray nullbits, int storeIndex);
    // 0x06000C1C  slot 20  RVA 0x03F0284C
    protected virtual void SetStorage(object store, System.Collections.BitArray nullbits);
  }
}

namespace System.Data.Common
{
  // token 0x020000D3
  internal sealed class SqlSingleStorage : System.Data.Common.DataStorage
  {
    // 0x04000474
    System.Data.SqlTypes.SqlSingle[] _values;
    // 0x06000C1D  slot 65535  RVA 0x03F03D9C
    public void .ctor(System.Data.DataColumn column);
    // 0x06000C1E  slot 4  RVA 0x03F03EF8
    public virtual object Aggregate(int[] records, System.Data.AggregateType kind);
    // 0x06000C1F  slot 5  RVA 0x03F04D54
    public virtual int Compare(int recordNo1, int recordNo2);
    // 0x06000C20  slot 6  RVA 0x03F04DA0
    public virtual int CompareValueTo(int recordNo, object value);
    // 0x06000C21  slot 7  RVA 0x03F04E54
    public virtual object ConvertValue(object value);
    // 0x06000C22  slot 8  RVA 0x03F04ED0
    public virtual void Copy(int recordNo1, int recordNo2);
    // 0x06000C23  slot 9  RVA 0x03F04F18
    public virtual object Get(int record);
    // 0x06000C24  slot 11  RVA 0x03F04FA4
    public virtual bool IsNull(int record);
    // 0x06000C25  slot 12  RVA 0x03F04FE8
    public virtual void Set(int record, object value);
    // 0x06000C26  slot 13  RVA 0x03F0503C
    public virtual void SetCapacity(int capacity);
    // 0x06000C27  slot 14  RVA 0x03F05100
    public virtual object ConvertXmlToObject(string s);
    // 0x06000C28  slot 16  RVA 0x03F053B4
    public virtual string ConvertObjectToXml(object value);
    // 0x06000C29  slot 18  RVA 0x03F05624
    protected virtual object GetEmptyStorage(int recordCount);
    // 0x06000C2A  slot 19  RVA 0x03F05670
    protected virtual void CopyValue(int record, object store, System.Collections.BitArray nullbits, int storeIndex);
    // 0x06000C2B  slot 20  RVA 0x03F0577C
    protected virtual void SetStorage(object store, System.Collections.BitArray nullbits);
  }
}

namespace System.Data.Common
{
  // token 0x020000D4
  internal sealed class SqlStringStorage : System.Data.Common.DataStorage
  {
    // 0x04000475
    System.Data.SqlTypes.SqlString[] _values;
    // 0x06000C2C  slot 65535  RVA 0x03F07088
    public void .ctor(System.Data.DataColumn column);
    // 0x06000C2D  slot 4  RVA 0x03F071E4
    public virtual object Aggregate(int[] recordNos, System.Data.AggregateType kind);
    // 0x06000C2E  slot 5  RVA 0x03F0767C
    public virtual int Compare(int recordNo1, int recordNo2);
    // 0x06000C2F  slot 65535  RVA 0x03F076F4
    public int Compare(System.Data.SqlTypes.SqlString valueNo1, System.Data.SqlTypes.SqlString valueNo2);
    // 0x06000C30  slot 6  RVA 0x03F07778
    public virtual int CompareValueTo(int recordNo, object value);
    // 0x06000C31  slot 7  RVA 0x03F07848
    public virtual object ConvertValue(object value);
    // 0x06000C32  slot 8  RVA 0x03F078D8
    public virtual void Copy(int recordNo1, int recordNo2);
    // 0x06000C33  slot 9  RVA 0x03F0793C
    public virtual object Get(int record);
    // 0x06000C34  slot 10  RVA 0x03F079D4
    public virtual int GetStringLength(int record);
    // 0x06000C35  slot 11  RVA 0x03F07A48
    public virtual bool IsNull(int record);
    // 0x06000C36  slot 12  RVA 0x03F07A90
    public virtual void Set(int record, object value);
    // 0x06000C37  slot 13  RVA 0x03F07B08
    public virtual void SetCapacity(int capacity);
    // 0x06000C38  slot 14  RVA 0x03F07BCC
    public virtual object ConvertXmlToObject(string s);
    // 0x06000C39  slot 16  RVA 0x03F07E84
    public virtual string ConvertObjectToXml(object value);
    // 0x06000C3A  slot 18  RVA 0x03F080F4
    protected virtual object GetEmptyStorage(int recordCount);
    // 0x06000C3B  slot 19  RVA 0x03F08140
    protected virtual void CopyValue(int record, object store, System.Collections.BitArray nullbits, int storeIndex);
    // 0x06000C3C  slot 20  RVA 0x03F08270
    protected virtual void SetStorage(object store, System.Collections.BitArray nullbits);
  }
}

namespace System.Data.Common
{
  // token 0x020000D5
  internal sealed class SqlBooleanStorage : System.Data.Common.DataStorage
  {
    // 0x04000476
    System.Data.SqlTypes.SqlBoolean[] _values;
    // 0x06000C3D  slot 65535  RVA 0x03BE8708
    public void .ctor(System.Data.DataColumn column);
    // 0x06000C3E  slot 4  RVA 0x03BE8864
    public virtual object Aggregate(int[] records, System.Data.AggregateType kind);
    // 0x06000C3F  slot 5  RVA 0x03BE8D60
    public virtual int Compare(int recordNo1, int recordNo2);
    // 0x06000C40  slot 6  RVA 0x03BE8DAC
    public virtual int CompareValueTo(int recordNo, object value);
    // 0x06000C41  slot 7  RVA 0x03BE8E60
    public virtual object ConvertValue(object value);
    // 0x06000C42  slot 8  RVA 0x03BE9108
    public virtual void Copy(int recordNo1, int recordNo2);
    // 0x06000C43  slot 9  RVA 0x03BE9150
    public virtual object Get(int record);
    // 0x06000C44  slot 11  RVA 0x03BE91DC
    public virtual bool IsNull(int record);
    // 0x06000C45  slot 12  RVA 0x03BE9220
    public virtual void Set(int record, object value);
    // 0x06000C46  slot 13  RVA 0x03BE9270
    public virtual void SetCapacity(int capacity);
    // 0x06000C47  slot 14  RVA 0x03BE9334
    public virtual object ConvertXmlToObject(string s);
    // 0x06000C48  slot 16  RVA 0x03BE95E8
    public virtual string ConvertObjectToXml(object value);
    // 0x06000C49  slot 18  RVA 0x03BE9858
    protected virtual object GetEmptyStorage(int recordCount);
    // 0x06000C4A  slot 19  RVA 0x03BE98A4
    protected virtual void CopyValue(int record, object store, System.Collections.BitArray nullbits, int storeIndex);
    // 0x06000C4B  slot 20  RVA 0x03BE99B0
    protected virtual void SetStorage(object store, System.Collections.BitArray nullbits);
  }
}

namespace System.Data.Common
{
  // token 0x020000D6
  internal sealed class SingleStorage : System.Data.Common.DataStorage
  {
    // 0x04000477
    float[] _values;
    // 0x06000C4C  slot 65535  RVA 0x03BE49BC
    public void .ctor(System.Data.DataColumn column);
    // 0x06000C4D  slot 4  RVA 0x03BE4AC8
    public virtual object Aggregate(int[] records, System.Data.AggregateType kind);
    // 0x06000C4E  slot 5  RVA 0x03BE52C8
    public virtual int Compare(int recordNo1, int recordNo2);
    // 0x06000C4F  slot 6  RVA 0x03BE5350
    public virtual int CompareValueTo(int recordNo, object value);
    // 0x06000C50  slot 7  RVA 0x03BE546C
    public virtual object ConvertValue(object value);
    // 0x06000C51  slot 8  RVA 0x03BE55C4
    public virtual void Copy(int recordNo1, int recordNo2);
    // 0x06000C52  slot 9  RVA 0x03BE5630
    public virtual object Get(int record);
    // 0x06000C53  slot 12  RVA 0x03BE56E0
    public virtual void Set(int record, object value);
    // 0x06000C54  slot 13  RVA 0x03BE5874
    public virtual void SetCapacity(int capacity);
    // 0x06000C55  slot 14  RVA 0x03BE5944
    public virtual object ConvertXmlToObject(string s);
    // 0x06000C56  slot 16  RVA 0x03BE59D8
    public virtual string ConvertObjectToXml(object value);
    // 0x06000C57  slot 18  RVA 0x03BE5A7C
    protected virtual object GetEmptyStorage(int recordCount);
    // 0x06000C58  slot 19  RVA 0x03BE5AC8
    protected virtual void CopyValue(int record, object store, System.Collections.BitArray nullbits, int storeIndex);
    // 0x06000C59  slot 20  RVA 0x03BE5BD4
    protected virtual void SetStorage(object store, System.Collections.BitArray nullbits);
  }
}

namespace System.Data.Common
{
  // token 0x020000D7
  internal sealed class SqlUdtStorage : System.Data.Common.DataStorage
  {
    // 0x04000478
    object[] _values;
    // 0x04000479
    bool _implementsIXmlSerializable;
    // 0x0400047A
    bool _implementsIComparable;
    // 0x0400047B
    System.Collections.Generic.Dictionary<System.Type, object> s_typeToNull;
    // 0x06000C5A  slot 65535  RVA 0x03F08528
    public void .ctor(System.Data.DataColumn column, System.Type type);
    // 0x06000C5B  slot 65535  RVA 0x03F0885C
    private void .ctor(System.Data.DataColumn column, System.Type type, object nullValue);
    // 0x06000C5C  slot 65535  RVA 0x03F085AC
    internal static object GetStaticNullForUdtType(System.Type type);
    // 0x06000C5D  slot 11  RVA 0x03F089F8
    public virtual bool IsNull(int record);
    // 0x06000C5E  slot 4  RVA 0x03F08B18
    public virtual object Aggregate(int[] records, System.Data.AggregateType kind);
    // 0x06000C5F  slot 5  RVA 0x03F08B50
    public virtual int Compare(int recordNo1, int recordNo2);
    // 0x06000C60  slot 6  RVA 0x03F08B94
    public virtual int CompareValueTo(int recordNo1, object value);
    // 0x06000C61  slot 8  RVA 0x03F08E48
    public virtual void Copy(int recordNo1, int recordNo2);
    // 0x06000C62  slot 9  RVA 0x03F08EE0
    public virtual object Get(int recordNo);
    // 0x06000C63  slot 12  RVA 0x03F08F1C
    public virtual void Set(int recordNo, object value);
    // 0x06000C64  slot 13  RVA 0x03F09090
    public virtual void SetCapacity(int capacity);
    // 0x06000C65  slot 14  RVA 0x03F09160
    public virtual object ConvertXmlToObject(string s);
    // 0x06000C66  slot 15  RVA 0x03F09484
    public virtual object ConvertXmlToObject(System.Xml.XmlReader xmlReader, System.Xml.Serialization.XmlRootAttribute xmlAttrib);
    // 0x06000C67  slot 16  RVA 0x03F09744
    public virtual string ConvertObjectToXml(object value);
    // 0x06000C68  slot 17  RVA 0x03F09A28
    public virtual void ConvertObjectToXml(object value, System.Xml.XmlWriter xmlWriter, System.Xml.Serialization.XmlRootAttribute xmlAttrib);
    // 0x06000C69  slot 18  RVA 0x03F09BA0
    protected virtual object GetEmptyStorage(int recordCount);
    // 0x06000C6A  slot 19  RVA 0x03F09BEC
    protected virtual void CopyValue(int record, object store, System.Collections.BitArray nullbits, int storeIndex);
    // 0x06000C6B  slot 20  RVA 0x03F09D30
    protected virtual void SetStorage(object store, System.Collections.BitArray nullbits);
    // 0x06000C6C  slot 65535  RVA 0x03F09DAC
    private static void .cctor();
  }
}

namespace System.Data.Common
{
  // token 0x020000D8
  internal sealed class StringStorage : System.Data.Common.DataStorage
  {
    // 0x0400047C
    string[] _values;
    // 0x06000C6D  slot 65535  RVA 0x03F0B634
    public void .ctor(System.Data.DataColumn column);
    // 0x06000C6E  slot 4  RVA 0x03F0B72C
    public virtual object Aggregate(int[] recordNos, System.Data.AggregateType kind);
    // 0x06000C6F  slot 5  RVA 0x03F0BA28
    public virtual int Compare(int recordNo1, int recordNo2);
    // 0x06000C70  slot 6  RVA 0x03F0BAAC
    public virtual int CompareValueTo(int recordNo, object value);
    // 0x06000C71  slot 7  RVA 0x03F0BB8C
    public virtual object ConvertValue(object value);
    // 0x06000C72  slot 8  RVA 0x03F0BBC4
    public virtual void Copy(int recordNo1, int recordNo2);
    // 0x06000C73  slot 9  RVA 0x03F0BC4C
    public virtual object Get(int recordNo);
    // 0x06000C74  slot 10  RVA 0x03F0BC94
    public virtual int GetStringLength(int record);
    // 0x06000C75  slot 11  RVA 0x03F0BCE0
    public virtual bool IsNull(int record);
    // 0x06000C76  slot 12  RVA 0x03F0BD24
    public virtual void Set(int record, object value);
    // 0x06000C77  slot 13  RVA 0x03F0BDD4
    public virtual void SetCapacity(int capacity);
    // 0x06000C78  slot 14  RVA 0x03F0BE98
    public virtual object ConvertXmlToObject(string s);
    // 0x06000C79  slot 16  RVA 0x03F0BEA0
    public virtual string ConvertObjectToXml(object value);
    // 0x06000C7A  slot 18  RVA 0x03F0BF04
    protected virtual object GetEmptyStorage(int recordCount);
    // 0x06000C7B  slot 19  RVA 0x03F0BF50
    protected virtual void CopyValue(int record, object store, System.Collections.BitArray nullbits, int storeIndex);
    // 0x06000C7C  slot 20  RVA 0x03F0C094
    protected virtual void SetStorage(object store, System.Collections.BitArray nullbits);
  }
}

namespace System.Data.Common
{
  // token 0x020000D9
  internal sealed class TimeSpanStorage : System.Data.Common.DataStorage
  {
    // 0x0400047D
    System.TimeSpan s_defaultValue;
    // 0x0400047E
    System.TimeSpan[] _values;
    // 0x06000C7D  slot 65535  RVA 0x03F0C168
    public void .ctor(System.Data.DataColumn column);
    // 0x06000C7E  slot 4  RVA 0x03F0C2B0
    public virtual object Aggregate(int[] records, System.Data.AggregateType kind);
    // 0x06000C7F  slot 5  RVA 0x03F0CF54
    public virtual int Compare(int recordNo1, int recordNo2);
    // 0x06000C80  slot 6  RVA 0x03F0D104
    public virtual int CompareValueTo(int recordNo, object value);
    // 0x06000C81  slot 65535  RVA 0x03F0D288
    private static System.TimeSpan ConvertToTimeSpan(object value);
    // 0x06000C82  slot 7  RVA 0x03F0D4D0
    public virtual object ConvertValue(object value);
    // 0x06000C83  slot 8  RVA 0x03F0D588
    public virtual void Copy(int recordNo1, int recordNo2);
    // 0x06000C84  slot 9  RVA 0x03F0D5F4
    public virtual object Get(int record);
    // 0x06000C85  slot 12  RVA 0x03F0D710
    public virtual void Set(int record, object value);
    // 0x06000C86  slot 13  RVA 0x03F0D818
    public virtual void SetCapacity(int capacity);
    // 0x06000C87  slot 14  RVA 0x03F0D8E8
    public virtual object ConvertXmlToObject(string s);
    // 0x06000C88  slot 16  RVA 0x03F0D980
    public virtual string ConvertObjectToXml(object value);
    // 0x06000C89  slot 18  RVA 0x03F0DA24
    protected virtual object GetEmptyStorage(int recordCount);
    // 0x06000C8A  slot 19  RVA 0x03F0DA70
    protected virtual void CopyValue(int record, object store, System.Collections.BitArray nullbits, int storeIndex);
    // 0x06000C8B  slot 20  RVA 0x03F0DB7C
    protected virtual void SetStorage(object store, System.Collections.BitArray nullbits);
    // 0x06000C8C  slot 65535  RVA 0x03F0DC00
    private static void .cctor();
  }
}

namespace System.Data.Common
{
  // token 0x020000DA
  internal sealed class UInt16Storage : System.Data.Common.DataStorage
  {
    // 0x0400047F
    ushort s_defaultValue;
    // 0x04000480
    ushort[] _values;
    // 0x06000C8D  slot 65535  RVA 0x03AD5828
    public void .ctor(System.Data.DataColumn column);
    // 0x06000C8E  slot 4  RVA 0x03AD5954
    public virtual object Aggregate(int[] records, System.Data.AggregateType kind);
    // 0x06000C8F  slot 5  RVA 0x03AD626C
    public virtual int Compare(int recordNo1, int recordNo2);
    // 0x06000C90  slot 6  RVA 0x03AD633C
    public virtual int CompareValueTo(int recordNo, object value);
    // 0x06000C91  slot 7  RVA 0x03AD646C
    public virtual object ConvertValue(object value);
    // 0x06000C92  slot 8  RVA 0x03AD65C8
    public virtual void Copy(int recordNo1, int recordNo2);
    // 0x06000C93  slot 9  RVA 0x03AD6634
    public virtual object Get(int record);
    // 0x06000C94  slot 12  RVA 0x03AD6710
    public virtual void Set(int record, object value);
    // 0x06000C95  slot 13  RVA 0x03AD68C4
    public virtual void SetCapacity(int capacity);
    // 0x06000C96  slot 14  RVA 0x03AD6994
    public virtual object ConvertXmlToObject(string s);
    // 0x06000C97  slot 16  RVA 0x03AD6A2C
    public virtual string ConvertObjectToXml(object value);
    // 0x06000C98  slot 18  RVA 0x03AD6AD0
    protected virtual object GetEmptyStorage(int recordCount);
    // 0x06000C99  slot 19  RVA 0x03AD6B1C
    protected virtual void CopyValue(int record, object store, System.Collections.BitArray nullbits, int storeIndex);
    // 0x06000C9A  slot 20  RVA 0x03AD6C28
    protected virtual void SetStorage(object store, System.Collections.BitArray nullbits);
  }
}

namespace System.Data.Common
{
  // token 0x020000DB
  internal sealed class UInt32Storage : System.Data.Common.DataStorage
  {
    // 0x04000481
    uint s_defaultValue;
    // 0x04000482
    uint[] _values;
    // 0x06000C9B  slot 65535  RVA 0x03AD6CAC
    public void .ctor(System.Data.DataColumn column);
    // 0x06000C9C  slot 4  RVA 0x03AD6DD8
    public virtual object Aggregate(int[] records, System.Data.AggregateType kind);
    // 0x06000C9D  slot 5  RVA 0x03AD76F4
    public virtual int Compare(int recordNo1, int recordNo2);
    // 0x06000C9E  slot 6  RVA 0x03AD77D4
    public virtual int CompareValueTo(int recordNo, object value);
    // 0x06000C9F  slot 7  RVA 0x03AD7904
    public virtual object ConvertValue(object value);
    // 0x06000CA0  slot 8  RVA 0x03AD7A60
    public virtual void Copy(int recordNo1, int recordNo2);
    // 0x06000CA1  slot 9  RVA 0x03AD7ACC
    public virtual object Get(int record);
    // 0x06000CA2  slot 12  RVA 0x03AD7BA8
    public virtual void Set(int record, object value);
    // 0x06000CA3  slot 13  RVA 0x03AD7D5C
    public virtual void SetCapacity(int capacity);
    // 0x06000CA4  slot 14  RVA 0x03AD7E2C
    public virtual object ConvertXmlToObject(string s);
    // 0x06000CA5  slot 16  RVA 0x03AD7EC4
    public virtual string ConvertObjectToXml(object value);
    // 0x06000CA6  slot 18  RVA 0x03AD7F68
    protected virtual object GetEmptyStorage(int recordCount);
    // 0x06000CA7  slot 19  RVA 0x03AD7FB4
    protected virtual void CopyValue(int record, object store, System.Collections.BitArray nullbits, int storeIndex);
    // 0x06000CA8  slot 20  RVA 0x03AD80C0
    protected virtual void SetStorage(object store, System.Collections.BitArray nullbits);
  }
}

namespace System.Data.Common
{
  // token 0x020000DC
  internal sealed class UInt64Storage : System.Data.Common.DataStorage
  {
    // 0x04000483
    ulong s_defaultValue;
    // 0x04000484
    ulong[] _values;
    // 0x06000CA9  slot 65535  RVA 0x03AD8144
    public void .ctor(System.Data.DataColumn column);
    // 0x06000CAA  slot 4  RVA 0x03AD8270
    public virtual object Aggregate(int[] records, System.Data.AggregateType kind);
    // 0x06000CAB  slot 5  RVA 0x03AD8B90
    public virtual int Compare(int recordNo1, int recordNo2);
    // 0x06000CAC  slot 6  RVA 0x03AD8C9C
    public virtual int CompareValueTo(int recordNo, object value);
    // 0x06000CAD  slot 7  RVA 0x03AD8DCC
    public virtual object ConvertValue(object value);
    // 0x06000CAE  slot 8  RVA 0x03AD8F28
    public virtual void Copy(int recordNo1, int recordNo2);
    // 0x06000CAF  slot 9  RVA 0x03AD8F94
    public virtual object Get(int record);
    // 0x06000CB0  slot 12  RVA 0x03AD9078
    public virtual void Set(int record, object value);
    // 0x06000CB1  slot 13  RVA 0x03AD922C
    public virtual void SetCapacity(int capacity);
    // 0x06000CB2  slot 14  RVA 0x03AD92FC
    public virtual object ConvertXmlToObject(string s);
    // 0x06000CB3  slot 16  RVA 0x03AD9394
    public virtual string ConvertObjectToXml(object value);
    // 0x06000CB4  slot 18  RVA 0x03AD9438
    protected virtual object GetEmptyStorage(int recordCount);
    // 0x06000CB5  slot 19  RVA 0x03AD9484
    protected virtual void CopyValue(int record, object store, System.Collections.BitArray nullbits, int storeIndex);
    // 0x06000CB6  slot 20  RVA 0x03AD9590
    protected virtual void SetStorage(object store, System.Collections.BitArray nullbits);
  }
}

  // token 0x020000DE
  private sealed struct __StaticArrayInitTypeSize=36
  {
  }

  // token 0x020000DF
  private sealed struct __StaticArrayInitTypeSize=38
  {
  }

  // token 0x020000E0
  private sealed struct __StaticArrayInitTypeSize=52
  {
  }

  // token 0x020000E1
  private sealed struct __StaticArrayInitTypeSize=64
  {
  }

  // token 0x020000E2
  private sealed struct __StaticArrayInitTypeSize=152
  {
  }

  // token 0x020000E3
  private sealed struct __StaticArrayInitTypeSize=176
  {
  }

  // token 0x020000DD
  internal sealed class <PrivateImplementationDetails>
  {
    // 0x04000485
    __StaticArrayInitTypeSize=36 0EE6555EB2C89F29655BD23FAB0573D8D684331A;
    // 0x04000486
    __StaticArrayInitTypeSize=152 229F48C8598232AD9236772DD710E64615D0EE51;
    // 0x04000487
    __StaticArrayInitTypeSize=38 2A4F1BD548EC71F652E24985361CD72F0FE1BE7D;
    // 0x04000488
    __StaticArrayInitTypeSize=152 547FF12759F2EA9866F3E2095113686A6379ABBF;
    // 0x04000489
    __StaticArrayInitTypeSize=176 57F92A12C48A0856350D3C95C4145F2AF4C9DEFF;
    // 0x0400048A
    __StaticArrayInitTypeSize=152 624B37B4C211942F3422DFFEAE9F44901E57339C;
    // 0x0400048B
    __StaticArrayInitTypeSize=52 DD3AEFEADB1CD615F3017763F1568179FEE640B0;
    // 0x0400048C
    __StaticArrayInitTypeSize=52 E92B39D8233061927D9ACDE54665E68E7535635A;
    // 0x0400048D
    __StaticArrayInitTypeSize=64 FA7899481F1198B5A3F90368A998C285FCE19878;
    // 0x0400048E
    __StaticArrayInitTypeSize=152 FF8FD0AC7542FD42A8A7C8D145E120345BA51C56;
  }